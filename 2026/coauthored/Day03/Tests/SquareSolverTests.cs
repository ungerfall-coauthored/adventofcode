using Xunit;

namespace Day03.Tests;

public class SquareSolverTests
{
    private static readonly Func<string, long>[] Part1Variants =
        [SquareSolver.Part1GridScan, SquareSolver.Part1RowBitsets, SquareSolver.Part1TreePairs];

    private static readonly Func<string, long>[] Part2Variants =
        [SquareSolver.Part2GridScan, SquareSolver.Part2VectorBitsets, SquareSolver.Part2TreePairs];

    public static TheoryData<string, string[], long> Part1Examples => new()
    {
        { "one: side 4", ["#...#", ".....", ".....", ".....", "#...#"], 1 },
        { "one: side 3", [".#..#", ".....", ".....", ".#..#", "....."], 1 },
        { "one: side 1", [".....", ".....", ".##..", ".##..", "....."], 1 },
        { "one: among extra trees", ["#.###", ".##.#", "##.##", ".#.#.", ".##.#"], 1 },
        { "two: nested", ["#..#", ".##.", ".##.", "#..#"], 2 },
        { "two: sides 4 and 2", ["#...#", ".....", "..#.#", ".....", "#.#.#"], 2 },
        { "two: sides 4 and 2, wide", ["#...#..", ".......", "..#...#", ".......", "#...#..", ".......", "..#...#"], 2 },
        { "two: sides 1 and 1", [".##..", ".##.#", ".....", "#.##.", "..##."], 2 },
        { "five: four small, one large", ["#.#.#", ".....", "#.#.#", ".....", "#.#.#"], 5 },
        { "thirty: full 5x5", Enumerable.Repeat("#####", 5).ToArray(), 30 },
    };

    public static TheoryData<string, string[], long> Part2Examples => new()
    {
        { "one: aligned", ["#...#", ".....", ".....", ".....", "#...#"], 1 },
        { "one: slightly rotated", [".#...", "....#", ".....", "#....", "...#."], 1 },
        { "one: diamond", ["..#..", ".....", "#...#", ".....", "..#.."], 1 },
        { "one: rotated, wide", ["....#..", ".......", "#......", ".......", "......#", ".......", "..#...."], 1 },
        { "six: aligned lattice", ["#..#..#", ".......", ".......", "#..#..#", ".......", ".......", "#..#..#"], 6 },
        { "six: rotated lattice", ["..#....", "....#..", ".#....#", "...#...", "#....#.", "..#....", "....#.."], 6 },
        { "five: aligned and rotated", ["#.###", ".##.#", "##.##", ".#.#.", ".##.#"], 5 },
        { "196: full 7x7", Enumerable.Repeat("#######", 7).ToArray(), 196 },
    };

    [Theory]
    [MemberData(nameof(Part1Examples))]
    public void Part1MatchesPublicExamples(string name, string[] map, long expected) =>
        AssertAll(Part1Variants, SquareOracle.ToText(map), expected, name);

    [Theory]
    [MemberData(nameof(Part2Examples))]
    public void Part2MatchesExamples(string name, string[] map, long expected) =>
        AssertAll(Part2Variants, SquareOracle.ToText(map), expected, name);

    [Fact]
    public void OraclesReproduceTheExamples()
    {
        foreach (object[] example in Part1Examples)
        {
            string[] map = (string[])example[1];
            long expected = (long)example[2];
            Assert.Equal(expected, SquareOracle.CountFourSubsets(map).AxisAligned);
            Assert.Equal(expected, SquareOracle.CountDirectedEdges(map).AxisAligned);
        }

        foreach (object[] example in Part2Examples)
        {
            string[] map = (string[])example[1];
            long expected = (long)example[2];
            Assert.Equal(expected, SquareOracle.CountFourSubsets(map).Any);
            Assert.Equal(expected, SquareOracle.CountDirectedEdges(map).Any);
        }
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(1, 12)]
    [InlineData(12, 1)]
    [InlineData(2, 2)]
    [InlineData(9, 70)]
    public void MapsWithoutSquaresReturnZero(int rows, int columns)
    {
        string[] ground = Enumerable.Repeat(new string('.', columns), rows).ToArray();
        AssertAll(Part1Variants, SquareOracle.ToText(ground), 0, "ground");
        AssertAll(Part2Variants, SquareOracle.ToText(ground), 0, "ground");

        string[] oneTree = SquareOracle.WithTrees(ground, [(rows / 2, columns / 2)]);
        AssertAll(Part1Variants, SquareOracle.ToText(oneTree), 0, "one tree");
        AssertAll(Part2Variants, SquareOracle.ToText(oneTree), 0, "one tree");
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(1, 9)]
    [InlineData(9, 1)]
    [InlineData(2, 2)]
    [InlineData(3, 5)]
    [InlineData(5, 3)]
    [InlineData(63, 63)]
    [InlineData(64, 64)]
    [InlineData(65, 65)]
    [InlineData(66, 130)]
    [InlineData(130, 66)]
    public void FullMapsMatchClosedForm(int rows, int columns)
    {
        string text = SquareOracle.ToText(Enumerable.Repeat(new string('#', columns), rows).ToArray());
        AssertAll(Part1Variants, text, SquareOracle.FullAxisAligned(rows, columns), $"full {rows}x{columns}");
        AssertAll(Part2Variants, text, SquareOracle.FullAnyRotation(rows, columns), $"full {rows}x{columns}");
    }

    [Fact]
    public void CountsLargeSquaresAcrossWordBoundaries()
    {
        // (row, column, down, right): axis-aligned sides 99, 64, 63, 65, 128, then tilted edge vectors
        // that straddle 64-column words in one or both directions.
        (int Row, int Column, int Down, int Right)[] planted =
        [
            (0, 0, 99, 0), (5, 20, 64, 0), (10, 80, 63, 0), (30, 100, 65, 0), (10, 40, 128, 0),
            (1, 3, 64, 1), (64, 3, 1, 64), (65, 5, 70, 65), (40, 10, 33, 31), (64, 30, 64, 64),
        ];
        string[] map = SquareOracle.WithTrees(
            SquareOracle.RandomMap(new Random(7), 150, 200, 0.02),
            planted.SelectMany(square => Corners(square.Row, square.Column, square.Down, square.Right)));
        (long axisAligned, long any) = SquareOracle.CountDirectedEdges(map);

        Assert.True(axisAligned >= 5 && any >= 10, "The planted squares must all be counted by the oracle.");
        string text = SquareOracle.ToText(map);
        AssertAll(Part1Variants, text, axisAligned, "planted");
        AssertAll(Part2Variants, text, any, "planted");
    }

    [Fact]
    public void AcceptsCrLfAndMissingFinalLineBreak()
    {
        string[] map = ["#...#", ".....", "..#.#", ".....", "#.#.#"];
        (long axisAligned, long any) = SquareOracle.CountDirectedEdges(map);
        string lf = SquareOracle.ToText(map);
        string crlf = lf.Replace("\n", "\r\n", StringComparison.Ordinal);

        foreach (string text in new[] { lf, lf.TrimEnd('\n'), crlf, crlf.TrimEnd('\r', '\n') })
        {
            AssertAll(Part1Variants, text, axisAligned, "line endings");
            AssertAll(Part2Variants, text, any, "line endings");
        }
    }

    [Theory]
    [InlineData("")]
    [InlineData("\n")]
    [InlineData("\r\n")]
    [InlineData("#.\n\n")]
    [InlineData("\n#.\n")]
    [InlineData("#.\n#\n")]
    [InlineData("#.\n#..\n")]
    [InlineData("#.\r\n#.\n")]
    [InlineData("#.\n#.\r\n")]
    [InlineData("#.\r")]
    [InlineData("#x\n")]
    [InlineData("# .\n")]
    // The total length fits the first row's stride, so only the per-row line-break check rejects these.
    [InlineData("#.\n#.#..")]
    [InlineData("#.\n#.\r#.")]
    [InlineData("#.\r\n#.\n\n")]
    public void RejectsMalformedMaps(string text)
    {
        foreach (Func<string, long> solve in Part1Variants.Concat(Part2Variants))
        {
            Assert.Throws<FormatException>(() => solve(text));
        }
    }

    [Fact]
    public void VariantsMatchBothOraclesOnSeededSmallMaps()
    {
        Random random = new(20261203);
        double[] densities = [0.0, 0.15, 0.35, 0.6, 1.0];
        for (int trial = 0; trial < 150; trial++)
        {
            string[] map = SquareOracle.RandomMap(random, random.Next(1, 8), random.Next(1, 8), densities[trial % densities.Length]);
            (long axisAligned, long any) = SquareOracle.CountFourSubsets(map);
            Assert.Equal((axisAligned, any), SquareOracle.CountDirectedEdges(map));

            string text = SquareOracle.ToText(map);
            AssertAll(Part1Variants, text, axisAligned, $"trial {trial}");
            AssertAll(Part2Variants, text, any, $"trial {trial}");
        }
    }

    [Theory]
    [InlineData(67, 63)]
    [InlineData(67, 64)]
    [InlineData(67, 65)]
    [InlineData(67, 127)]
    [InlineData(67, 128)]
    [InlineData(67, 129)]
    [InlineData(129, 65)]
    [InlineData(130, 64)]
    public void VariantsMatchDirectedEdgeOracleAroundWordBoundaries(int rows, int columns)
    {
        Random random = new(rows * 1000 + columns);
        string[] map = SquareOracle.RandomMap(random, rows, columns, 0.12);
        (long axisAligned, long any) = SquareOracle.CountDirectedEdges(map);

        string text = SquareOracle.ToText(map);
        AssertAll(Part1Variants, text, axisAligned, $"{rows}x{columns}");
        AssertAll(Part2Variants, text, any, $"{rows}x{columns}");
    }

    private static IEnumerable<(int Row, int Column)> Corners(int row, int column, int down, int right) =>
    [
        (row, column),
        (row + down, column + right),
        (row - right, column + down),
        (row + down - right, column + down + right),
    ];

    private static void AssertAll(Func<string, long>[] variants, string text, long expected, string label)
    {
        foreach (Func<string, long> solve in variants)
        {
            long actual = solve(text);
            Assert.True(expected == actual, $"{label}: {solve.Method.Name} returned {actual}, expected {expected}.");
        }
    }
}
