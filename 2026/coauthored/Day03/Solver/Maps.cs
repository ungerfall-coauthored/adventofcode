using System.Buffers;

namespace Day03;

/// <summary>Validated geometry of a rectangular text map of '.' (ground) and '#' (tree) rows.</summary>
public readonly struct MapShape
{
    private static readonly SearchValues<char> MapCharacters = SearchValues.Create(".#");

    private readonly int stride;

    private MapShape(int rows, int columns, int stride)
    {
        Rows = rows;
        Columns = columns;
        this.stride = stride;
    }

    public int Rows { get; }

    public int Columns { get; }

    public ReadOnlySpan<char> Row(string text, int row) => text.AsSpan(row * stride, Columns);

    // Accepts LF or CRLF line breaks (not mixed) with an optional final break. Blank, ragged,
    // and non-map rows are rejected so parsers can slice rows without further checks.
    public static MapShape Measure(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        ReadOnlySpan<char> span = text;
        int newline = span.IndexOf('\n');
        int terminator = newline < 0 ? 0 : newline > 0 && span[newline - 1] == '\r' ? 2 : 1;
        int columns = newline < 0 ? span.Length : newline - (terminator - 1);
        if (columns == 0)
        {
            throw new FormatException("The map must start with a non-empty row.");
        }

        int stride = columns + terminator;
        int rows;
        if (terminator == 0)
        {
            rows = 1;
        }
        else if (span.Length % stride == 0)
        {
            rows = span.Length / stride;
        }
        else if ((span.Length + terminator) % stride == 0)
        {
            rows = (span.Length + terminator) / stride;
        }
        else
        {
            throw new FormatException("All map rows must have the same length.");
        }

        ReadOnlySpan<char> lineBreak = terminator == 2 ? "\r\n" : "\n";
        for (int row = 0; row < rows; row++)
        {
            int end = row * stride + columns;
            if (end < span.Length && !span.Slice(end, terminator).SequenceEqual(lineBreak))
            {
                throw new FormatException($"Map row {row + 1} must end with the same line break as row 1.");
            }

            int invalid = span.Slice(row * stride, columns).IndexOfAnyExcept(MapCharacters);
            if (invalid >= 0)
            {
                throw new FormatException($"Map row {row + 1}, column {invalid + 1} must be '.' or '#'.");
            }
        }

        return new MapShape(rows, columns, stride);
    }
}

/// <summary>One byte per cell in row-major order; 1 marks a tree. O(rows * columns) space.</summary>
public sealed class DenseGrid
{
    private readonly byte[] cells;

    private DenseGrid(int rows, int columns, byte[] cells)
    {
        Rows = rows;
        Columns = columns;
        this.cells = cells;
    }

    public int Rows { get; }

    public int Columns { get; }

    public ReadOnlySpan<byte> Cells => cells;

    public static DenseGrid Parse(string text)
    {
        MapShape shape = MapShape.Measure(text);
        byte[] cells = new byte[shape.Rows * shape.Columns];
        for (int row = 0; row < shape.Rows; row++)
        {
            ReadOnlySpan<char> line = shape.Row(text, row);
            Span<byte> target = cells.AsSpan(row * shape.Columns, shape.Columns);
            for (int column = 0; column < line.Length; column++)
            {
                target[column] = line[column] == '#' ? (byte)1 : (byte)0;
            }
        }

        return new DenseGrid(shape.Rows, shape.Columns, cells);
    }
}

/// <summary>Each row packed into 64-bit words, bit <c>column % 64</c> of word <c>column / 64</c>. O(rows * columns / 64) space.</summary>
public sealed class BitGrid
{
    private readonly ulong[] words;

    internal BitGrid(int rows, int columns, ulong[] words)
    {
        Rows = rows;
        Columns = columns;
        WordsPerRow = WordCount(columns);
        this.words = words;
    }

    public int Rows { get; }

    public int Columns { get; }

    public int WordsPerRow { get; }

    public ReadOnlySpan<ulong> Words => words;

    public bool Contains(int row, int column) =>
        ((words[row * WordsPerRow + (column >> 6)] >> (column & 63)) & 1UL) != 0;

    public static BitGrid Parse(string text)
    {
        MapShape shape = MapShape.Measure(text);
        int wordsPerRow = WordCount(shape.Columns);
        ulong[] words = new ulong[shape.Rows * wordsPerRow];
        for (int row = 0; row < shape.Rows; row++)
        {
            ReadOnlySpan<char> line = shape.Row(text, row);
            Span<ulong> target = words.AsSpan(row * wordsPerRow, wordsPerRow);
            for (int column = 0; column < line.Length; column++)
            {
                if (line[column] == '#')
                {
                    target[column >> 6] |= 1UL << (column & 63);
                }
            }
        }

        return new BitGrid(shape.Rows, shape.Columns, words);
    }

    internal static int WordCount(int columns) => (columns + 63) >> 6;
}

/// <summary>
/// Trees in row-major order as per-row ascending column lists (row <c>r</c> owns
/// <c>TreeColumns[RowStarts[r]..RowStarts[r + 1]]</c>), plus a bit grid for O(1) membership tests.
/// O(trees + rows + rows * columns / 64) space.
/// </summary>
public sealed class TreeList
{
    private readonly int[] rowStarts;
    private readonly int[] treeColumns;

    private TreeList(BitGrid bits, int[] rowStarts, int[] treeColumns)
    {
        Bits = bits;
        this.rowStarts = rowStarts;
        this.treeColumns = treeColumns;
    }

    public BitGrid Bits { get; }

    public int Rows => Bits.Rows;

    public int Columns => Bits.Columns;

    public ReadOnlySpan<int> RowStarts => rowStarts;

    public ReadOnlySpan<int> TreeColumns => treeColumns;

    public static TreeList Parse(string text)
    {
        MapShape shape = MapShape.Measure(text);
        int wordsPerRow = BitGrid.WordCount(shape.Columns);
        ulong[] words = new ulong[shape.Rows * wordsPerRow];
        int[] rowStarts = new int[shape.Rows + 1];
        int[] treeColumns = new int[text.AsSpan().Count('#')];
        int tree = 0;
        for (int row = 0; row < shape.Rows; row++)
        {
            rowStarts[row] = tree;
            ReadOnlySpan<char> line = shape.Row(text, row);
            Span<ulong> target = words.AsSpan(row * wordsPerRow, wordsPerRow);
            for (int column = 0; column < line.Length; column++)
            {
                if (line[column] == '#')
                {
                    treeColumns[tree++] = column;
                    target[column >> 6] |= 1UL << (column & 63);
                }
            }
        }

        rowStarts[shape.Rows] = tree;
        return new TreeList(new BitGrid(shape.Rows, shape.Columns, words), rowStarts, treeColumns);
    }
}
