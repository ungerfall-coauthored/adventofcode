using Xunit;

namespace Day03.Tests;

// Brute-force references that share no code or geometry shortcuts with the solver variants.
internal static class SquareOracle
{
    public static string ToText(IReadOnlyList<string> rows) => string.Join('\n', rows) + "\n";

    // Classifies every 4-subset of trees by its six squared pairwise distances: four equal sides
    // and two diagonals of twice that length. Axis-aligned squares use exactly two rows and two columns.
    public static (long AxisAligned, long Any) CountFourSubsets(IReadOnlyList<string> rows)
    {
        List<(int Row, int Column)> trees = Trees(rows);
        long axisAligned = 0;
        long any = 0;
        for (int a = 0; a < trees.Count; a++)
        {
            for (int b = a + 1; b < trees.Count; b++)
            {
                for (int c = b + 1; c < trees.Count; c++)
                {
                    for (int d = c + 1; d < trees.Count; d++)
                    {
                        (int Row, int Column)[] points = [trees[a], trees[b], trees[c], trees[d]];
                        if (!IsSquare(points))
                        {
                            continue;
                        }

                        any++;
                        if (points.Select(point => point.Row).Distinct().Count() == 2 &&
                            points.Select(point => point.Column).Distinct().Count() == 2)
                        {
                            axisAligned++;
                        }
                    }
                }
            }
        }

        return (axisAligned, any);
    }

    // Treats every ordered pair of trees as a directed edge and turns it a quarter turn to find the
    // other two corners in a hash set. Each square is found once per directed edge, so four times.
    public static (long AxisAligned, long Any) CountDirectedEdges(IReadOnlyList<string> rows)
    {
        List<(int Row, int Column)> trees = Trees(rows);
        HashSet<(int Row, int Column)> set = [.. trees];
        long axisAligned = 0;
        long any = 0;
        foreach ((int Row, int Column) start in trees)
        {
            foreach ((int Row, int Column) end in trees)
            {
                if (start == end)
                {
                    continue;
                }

                int deltaRow = end.Row - start.Row;
                int deltaColumn = end.Column - start.Column;
                if (set.Contains((end.Row - deltaColumn, end.Column + deltaRow)) &&
                    set.Contains((start.Row - deltaColumn, start.Column + deltaRow)))
                {
                    any++;
                    if (deltaRow == 0 || deltaColumn == 0)
                    {
                        axisAligned++;
                    }
                }
            }
        }

        Assert.Equal(0, any % 4);
        Assert.Equal(0, axisAligned % 4);
        return (axisAligned / 4, any / 4);
    }

    // In a map made only of trees, a bounding box of side s fits (rows - s)(columns - s) times and holds
    // one axis-aligned square plus s - 1 tilted ones (s squares in total, one per corner offset).
    public static long FullAxisAligned(int rows, int columns)
    {
        long total = 0;
        for (int side = 1; side < Math.Min(rows, columns); side++)
        {
            total += (long)(rows - side) * (columns - side);
        }

        return total;
    }

    public static long FullAnyRotation(int rows, int columns)
    {
        long total = 0;
        for (int extent = 1; extent < Math.Min(rows, columns); extent++)
        {
            total += (long)extent * (rows - extent) * (columns - extent);
        }

        return total;
    }

    public static string[] RandomMap(Random random, int rows, int columns, double density)
    {
        string[] map = new string[rows];
        for (int row = 0; row < rows; row++)
        {
            char[] line = new char[columns];
            for (int column = 0; column < columns; column++)
            {
                line[column] = random.NextDouble() < density ? '#' : '.';
            }

            map[row] = new string(line);
        }

        return map;
    }

    public static string[] WithTrees(string[] map, IEnumerable<(int Row, int Column)> trees)
    {
        char[][] grid = map.Select(row => row.ToCharArray()).ToArray();
        foreach ((int row, int column) in trees)
        {
            grid[row][column] = '#';
        }

        return grid.Select(row => new string(row)).ToArray();
    }

    private static List<(int Row, int Column)> Trees(IReadOnlyList<string> rows)
    {
        List<(int Row, int Column)> trees = [];
        for (int row = 0; row < rows.Count; row++)
        {
            for (int column = 0; column < rows[row].Length; column++)
            {
                if (rows[row][column] == '#')
                {
                    trees.Add((row, column));
                }
            }
        }

        return trees;
    }

    private static bool IsSquare((int Row, int Column)[] points)
    {
        List<long> distances = [];
        for (int first = 0; first < points.Length; first++)
        {
            for (int second = first + 1; second < points.Length; second++)
            {
                long deltaRow = points[first].Row - points[second].Row;
                long deltaColumn = points[first].Column - points[second].Column;
                distances.Add(deltaRow * deltaRow + deltaColumn * deltaColumn);
            }
        }

        distances.Sort();
        return distances[0] > 0 &&
               distances[0] == distances[3] &&
               distances[4] == distances[5] &&
               distances[4] == 2 * distances[0];
    }
}
