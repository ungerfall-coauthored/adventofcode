using System.Numerics;
using System.Runtime.CompilerServices;

namespace Day03;

// Counts squares whose four corners are all trees on a map of '.' and '#'.
//
// Part 2 (any rotation) counts every square exactly once through one canonical edge vector. Walking a
// square's corners in a fixed turn direction gives four edge vectors, one per quadrant, so exactly one
// has down >= 1 and right >= 0. From a corner P=(row, column) with that vector the corners are
//   P, Q = P + (down, right), S = P + (-right, down), R = Q + (-right, down).
// right = 0 gives the axis-aligned squares of Part 1. A square fits only when down + right < min(rows, columns).
//
// Indices stay below rows * columns, which is bounded by the input length (a .NET string holds fewer than 2^30
// characters). A square is fixed by two of its corners, so counts stay below (rows * columns)^2 < 2^60 and fit in
// long; overflow checking turns any unexpected overflow into an exception.
public static class SquareSolver
{
    public static long Part1GridScan(string input) => CountAxisAligned(DenseGrid.Parse(input));

    public static long Part1RowBitsets(string input) => CountAxisAligned(BitGrid.Parse(input));

    public static long Part1TreePairs(string input) => CountAxisAligned(TreeList.Parse(input));

    public static long Part2GridScan(string input) => CountAnyRotation(DenseGrid.Parse(input));

    public static long Part2VectorBitsets(string input) => CountAnyRotation(BitGrid.Parse(input));

    public static long Part2TreePairs(string input) => CountAnyRotation(TreeList.Parse(input));

    // Every tree is a top-left corner; every side length that fits is tested with three lookups.
    // O(rows * columns + trees * min(rows, columns)) time.
    public static long CountAxisAligned(DenseGrid grid)
    {
        int rows = grid.Rows;
        int columns = grid.Columns;
        ReadOnlySpan<byte> cells = grid.Cells;
        long squares = 0;
        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                if (cells[row * columns + column] == 0)
                {
                    continue;
                }

                int maxSide = Math.Min(rows - 1 - row, columns - 1 - column);
                for (int side = 1; side <= maxSide; side++)
                {
                    if (cells[row * columns + column + side] != 0 &&
                        cells[(row + side) * columns + column] != 0 &&
                        cells[(row + side) * columns + column + side] != 0)
                    {
                        squares++;
                    }
                }
            }
        }

        return squares;
    }

    // Rows `top` and `top + side` share trees in common = upper AND lower. A square needs two such
    // columns exactly `side` apart, so popcount(common AND (common >> side)) counts them 64 at a time.
    // O(min(rows, columns) * rows * columns / 64) time, independent of tree count.
    public static long CountAxisAligned(BitGrid grid)
    {
        int rows = grid.Rows;
        int wordsPerRow = grid.WordsPerRow;
        ReadOnlySpan<ulong> bits = grid.Words;
        Span<ulong> common = new ulong[wordsPerRow];
        long squares = 0;
        for (int side = 1; side < Math.Min(rows, grid.Columns); side++)
        {
            int wordShift = side >> 6;
            int bitShift = side & 63;
            for (int top = 0; top + side < rows; top++)
            {
                ReadOnlySpan<ulong> upper = bits.Slice(top * wordsPerRow, wordsPerRow);
                ReadOnlySpan<ulong> lower = bits.Slice((top + side) * wordsPerRow, wordsPerRow);
                for (int word = 0; word < wordsPerRow; word++)
                {
                    common[word] = upper[word] & lower[word];
                }

                for (int word = 0; word < wordsPerRow; word++)
                {
                    squares += BitOperations.PopCount(common[word] & ShiftedDown(common, word, wordShift, bitShift));
                }
            }
        }

        return squares;
    }

    // Two trees on one row fix the side length (their column distance); the other two corners
    // lie on the row that many rows below. O(rows + sum over rows of trees-in-row squared) time.
    public static long CountAxisAligned(TreeList trees)
    {
        int rows = trees.Rows;
        int wordsPerRow = trees.Bits.WordsPerRow;
        ReadOnlySpan<ulong> bits = trees.Bits.Words;
        ReadOnlySpan<int> rowStarts = trees.RowStarts;
        ReadOnlySpan<int> treeColumns = trees.TreeColumns;
        long squares = 0;
        for (int row = 0; row < rows; row++)
        {
            int end = rowStarts[row + 1];
            for (int left = rowStarts[row]; left < end; left++)
            {
                int leftColumn = treeColumns[left];
                for (int right = left + 1; right < end; right++)
                {
                    int rightColumn = treeColumns[right];
                    int lowerRow = row + (rightColumn - leftColumn);
                    if (lowerRow >= rows)
                    {
                        break;
                    }

                    if (Has(bits, wordsPerRow, lowerRow, leftColumn) && Has(bits, wordsPerRow, lowerRow, rightColumn))
                    {
                        squares++;
                    }
                }
            }
        }

        return squares;
    }

    // Every tree P and every edge vector that fits is tested with three lookups.
    // O(rows * columns + trees * min(rows, columns)^2) time.
    public static long CountAnyRotation(DenseGrid grid)
    {
        int rows = grid.Rows;
        int columns = grid.Columns;
        ReadOnlySpan<byte> cells = grid.Cells;
        long squares = 0;
        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                if (cells[row * columns + column] == 0)
                {
                    continue;
                }

                int maxDown = Math.Min(rows - 1 - row, columns - 1 - column);
                for (int down = 1; down <= maxDown; down++)
                {
                    // right <= row keeps S inside the map; right <= columns - 1 - column - down keeps R inside.
                    int maxRight = Math.Min(row, columns - 1 - column - down);
                    for (int right = 0; right <= maxRight; right++)
                    {
                        if (cells[(row + down) * columns + column + right] != 0 &&
                            cells[(row - right) * columns + column + down] != 0 &&
                            cells[(row + down - right) * columns + column + down + right] != 0)
                        {
                            squares++;
                        }
                    }
                }
            }
        }

        return squares;
    }

    // For one vector (down, right), edges[r] has bit c set when trees stand at (r, c) and
    // (r + down, c + right). A square is two such edges, the second starting at
    // (r - right, c + down), so popcount(edges[r] AND (edges[r - right] >> down)) counts them.
    // O(min(rows, columns)^2 * rows * columns / 64) time, independent of tree count.
    public static long CountAnyRotation(BitGrid grid)
    {
        int rows = grid.Rows;
        int wordsPerRow = grid.WordsPerRow;
        int limit = Math.Min(rows, grid.Columns);
        ReadOnlySpan<ulong> bits = grid.Words;
        Span<ulong> edges = new ulong[rows * wordsPerRow];
        long squares = 0;
        for (int down = 1; down < limit; down++)
        {
            int downWord = down >> 6;
            int downBit = down & 63;
            for (int right = 0; down + right < limit; right++)
            {
                int rightWord = right >> 6;
                int rightBit = right & 63;
                for (int row = 0; row + down < rows; row++)
                {
                    ReadOnlySpan<ulong> upper = bits.Slice(row * wordsPerRow, wordsPerRow);
                    ReadOnlySpan<ulong> lower = bits.Slice((row + down) * wordsPerRow, wordsPerRow);
                    Span<ulong> edge = edges.Slice(row * wordsPerRow, wordsPerRow);
                    for (int word = 0; word < wordsPerRow; word++)
                    {
                        edge[word] = upper[word] & ShiftedDown(lower, word, rightWord, rightBit);
                    }
                }

                for (int row = right; row + down < rows; row++)
                {
                    ReadOnlySpan<ulong> first = edges.Slice(row * wordsPerRow, wordsPerRow);
                    ReadOnlySpan<ulong> second = edges.Slice((row - right) * wordsPerRow, wordsPerRow);
                    for (int word = 0; word < wordsPerRow; word++)
                    {
                        squares += BitOperations.PopCount(first[word] & ShiftedDown(second, word, downWord, downBit));
                    }
                }
            }
        }

        return squares;
    }

    // For two rows `down` apart, the trees of both rows are sorted by column, so a pointer into the lower
    // row that only moves right finds the first Q with Q.column >= P.column. P and Q define the edge
    // vector (down, right) and the other two corners are looked up directly.
    // O(rows^2 + rows * trees + candidate pairs) time, where candidate pairs <= trees^2 / 2.
    public static long CountAnyRotation(TreeList trees)
    {
        int rows = trees.Rows;
        int columns = trees.Columns;
        int wordsPerRow = trees.Bits.WordsPerRow;
        ReadOnlySpan<ulong> bits = trees.Bits.Words;
        ReadOnlySpan<int> rowStarts = trees.RowStarts;
        ReadOnlySpan<int> treeColumns = trees.TreeColumns;
        long squares = 0;
        for (int row = 0; row < rows; row++)
        {
            int upperStart = rowStarts[row];
            int upperEnd = rowStarts[row + 1];
            for (int down = 1; row + down < rows; down++)
            {
                int lowerRow = row + down;
                int lowerEnd = rowStarts[lowerRow + 1];
                int lower = rowStarts[lowerRow];
                for (int upper = upperStart; upper < upperEnd; upper++)
                {
                    int column = treeColumns[upper];
                    if (column + down >= columns)
                    {
                        // This and every later tree in the row is too close to the right edge for an edge of this height.
                        break;
                    }

                    while (lower < lowerEnd && treeColumns[lower] < column)
                    {
                        lower++;
                    }

                    // right <= row keeps S inside the map; right <= columns - 1 - column - down keeps R inside.
                    int maxRight = Math.Min(row, columns - 1 - column - down);
                    for (int other = lower; other < lowerEnd; other++)
                    {
                        int right = treeColumns[other] - column;
                        if (right > maxRight)
                        {
                            break;
                        }

                        if (Has(bits, wordsPerRow, row - right, column + down) &&
                            Has(bits, wordsPerRow, lowerRow - right, column + down + right))
                        {
                            squares++;
                        }
                    }
                }
            }
        }

        return squares;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool Has(ReadOnlySpan<ulong> bits, int wordsPerRow, int row, int column) =>
        ((bits[row * wordsPerRow + (column >> 6)] >> (column & 63)) & 1UL) != 0;

    // Word `word` of the bit vector `row` moved toward bit 0 by 64 * wordShift + bitShift positions.
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static ulong ShiftedDown(ReadOnlySpan<ulong> row, int word, int wordShift, int bitShift)
    {
        int source = word + wordShift;
        if ((uint)source >= (uint)row.Length)
        {
            return 0;
        }

        ulong value = row[source] >> bitShift;
        if (bitShift != 0 && source + 1 < row.Length)
        {
            value |= row[source + 1] << (64 - bitShift);
        }

        return value;
    }
}
