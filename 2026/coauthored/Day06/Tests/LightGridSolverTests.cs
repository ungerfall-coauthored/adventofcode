using Xunit;

namespace Day06.Tests;

public class LightGridSolverTests
{
    // The statement's 3x3 example; it unfolds into rows 4 9 2 / 1 6 5 / 3 8 7.
    private const string Example = "7-8\n6-9,8\n1-4,6\n5-7,6,2\n9-2,4\n3-1\n8-3";

    private static readonly Anchor[] ExampleAnchors = [new(1, new(11, 20)), new(2, new(10, 22)), new(3, new(12, 20))];

    [Fact]
    public void Part1MatchesTheOfficialExample() => Variants.AssertPart1(6, Example);

    [Fact]
    public void Part2MatchesTheOfficialExample() =>
        Variants.AssertPart2(new Point(12, 22), Example, ExampleAnchors, 7);

    // The rules fix every light once the anchors are placed: this reflected placement maps column x, row y to (10 + y, 20 + x).
    [Theory]
    [InlineData(4, 10, 20)]
    [InlineData(9, 10, 21)]
    [InlineData(2, 10, 22)]
    [InlineData(1, 11, 20)]
    [InlineData(6, 11, 21)]
    [InlineData(5, 11, 22)]
    [InlineData(3, 12, 20)]
    [InlineData(8, 12, 21)]
    [InlineData(7, 12, 22)]
    public void Part2PlacesEveryLightOfTheExample(int id, int x, int y) =>
        Variants.AssertPart2(new Point(x, y), Example, ExampleAnchors, id);

    [Fact]
    public void PreParsedOverloadsMatchTheInputOverloads()
    {
        LightGraph graph = LightGraph.Parse(Example);
        HashGraph hashGraph = HashGraph.Parse(Example);

        Assert.Equal(6, LightGridSolver.Part1BoundaryBfs(graph));
        Assert.Equal(6, LightGridSolver.Part1CornerDistances(graph));
        Assert.Equal(6, LightGridSolver.Part1HashLayers(hashGraph));
        Assert.Equal(new Point(12, 22), LightGridSolver.Part2CornerBfs(graph, ExampleAnchors, 7));
        Assert.Equal(new Point(12, 22), LightGridSolver.Part2RowSweep(graph, ExampleAnchors, 7));
        Assert.Equal(new Point(12, 22), LightGridSolver.Part2HashBfs(hashGraph, ExampleAnchors, 7));
    }

    [Theory]
    [InlineData(IdStyle.Dense)]
    [InlineData(IdStyle.Sparse)]
    [InlineData(IdStyle.Wide)]
    public void Part1FindsTheMiddleOfGeneratedGrids(IdStyle style)
    {
        Random random = new(20260601 + (int)style);
        foreach (int side in new[] { 3, 5, 7, 9, 13 })
        {
            for (int trial = 0; trial < 4; trial++)
            {
                GridFixture grid = GridFixture.Create(
                    random,
                    side,
                    style,
                    listBothEnds: trial % 2 == 1,
                    newline: trial % 3 == 0 ? "\r\n" : "\n",
                    trailingNewline: trial % 2 == 0);

                Assert.Equal(grid.MiddleId, grid.MiddleByEccentricity());
                Variants.AssertPart1(grid.MiddleId, grid.Input);
            }
        }
    }

    [Theory]
    [InlineData(IdStyle.Dense)]
    [InlineData(IdStyle.Sparse)]
    [InlineData(IdStyle.Wide)]
    public void Part2LocatesLightsOfGeneratedGridsUnderEverySymmetry(IdStyle style)
    {
        Random random = new(20260602 + (int)style);
        foreach (int side in new[] { 2, 3, 4, 5, 8, 9, 12 })
        {
            for (int trial = 0; trial < 8; trial++)
            {
                GridFixture grid = GridFixture.Create(
                    random,
                    side,
                    style,
                    listBothEnds: trial % 2 == 1,
                    newline: trial % 3 == 0 ? "\r\n" : "\n",
                    trailingNewline: trial % 2 == 0);
                Placement placement = grid.Place(random, trial);

                Variants.AssertPart2(placement.Expected, grid.Input, placement.Anchors, placement.LightId);
            }
        }
    }

    [Fact]
    public void ScalesToLargeGrids()
    {
        Random random = new(20260603);
        GridFixture grid = GridFixture.Create(random, 301, IdStyle.Sparse);
        Placement placement = grid.Place(random, 5);

        Variants.AssertPart1(grid.MiddleId, grid.Input);
        Variants.AssertPart2(placement.Expected, grid.Input, placement.Anchors, placement.LightId);
    }

    [Fact]
    public void LooksUpIdsOnBothSidesOfTheDirectTableBound()
    {
        // 1,048,575 is the last directly indexed ID; 1,048,576 and int.MaxValue take the dictionary fallback.
        const string input = "1048575-1048576,0\n1048576-2147483647\n0-2147483647";
        Anchor[] anchors = [new(1048575, new(0, 0)), new(1048576, new(1, 0)), new(0, new(0, 1))];

        Variants.AssertPart2(new Point(1, 1), input, anchors, int.MaxValue);
    }

    [Fact]
    public void AnAnchoredLightIsPlacedWhereItWasAnchored()
    {
        Variants.AssertPart2(new Point(10, 22), Example, ExampleAnchors, 2);
    }

    [Fact]
    public void AnchorsOnALineThatIsNotAMirrorLineStillDetermineTheOrientation()
    {
        Random random = new(20260604);
        GridFixture grid = GridFixture.Create(random, 7, IdStyle.Sparse);
        int At(int x, int y) => grid.Positions.Single(entry => entry.Value == new Point(x, y)).Key;

        // (0,0), (1,2) and (2,4) are collinear with slope 2, which is not a mirror line of the lattice, so only
        // one symmetry fits. Here the grid is transposed (x, y) -> (y, x) and shifted by (10, 20).
        Anchor[] anchors = [new(At(0, 0), new(10, 20)), new(At(1, 2), new(12, 21)), new(At(2, 4), new(14, 22))];

        Variants.AssertPart2(new Point(13, 25), grid.Input, anchors, At(5, 3));
    }

    [Theory]
    [InlineData(new[] { 4, 9, 2 }, 3)]
    [InlineData(new[] { 4, 6, 7 }, 3)]
    [InlineData(new[] { 3, 8, 7 }, 4)]
    public void AnchorsOnOneAxisOrDiagonalLeaveTheOrientationAmbiguous(int[] anchored, int lightId)
    {
        // Light positions from the example's drawing, before any rotation or reflection.
        Dictionary<int, Point> layout = new()
        {
            [4] = new(0, 0),
            [9] = new(1, 0),
            [2] = new(2, 0),
            [1] = new(0, 1),
            [6] = new(1, 1),
            [5] = new(2, 1),
            [3] = new(0, 2),
            [8] = new(1, 2),
            [7] = new(2, 2),
        };
        Anchor[] anchors = [.. anchored.Select(id => new Anchor(id, layout[id]))];

        foreach ((string name, Func<string, Anchor[], int, Point> solve) in Variants.Part2)
        {
            Variants.AssertThrows<InvalidOperationException>(name, () => solve(Example, anchors, lightId));
        }
    }

    [Fact]
    public void TwoAnchorsSufficeWhenTheirOffsetIsNotOnAMirrorLine()
    {
        Random random = new(20260605);
        GridFixture grid = GridFixture.Create(random, 6, IdStyle.Dense);
        int At(int x, int y) => grid.Positions.Single(entry => entry.Value == new Point(x, y)).Key;

        // The offset (1,2) is mapped to (-2,1) only by the quarter turn (x, y) -> (-y, x); the shift is (10, 4).
        Anchor[] anchors = [new(At(0, 0), new(10, 4)), new(At(1, 2), new(8, 5))];

        Variants.AssertPart2(new Point(5, 7), grid.Input, anchors, At(3, 5));
    }

    [Fact]
    public void RejectsAnchorsNoSymmetryCanSatisfy()
    {
        // Lights 1 and 2 are three steps apart in the example, but these coordinates are five apart.
        Anchor[] anchors = [new(1, new(0, 0)), new(2, new(5, 0)), new(3, new(0, 1))];

        foreach ((string name, Func<string, Anchor[], int, Point> solve) in Variants.Part2)
        {
            Variants.AssertThrows<InvalidOperationException>(name, () => solve(Example, anchors, 7));
        }
    }

    [Fact]
    public void RejectsUnknownAndRepeatedAnchorsAndLights()
    {
        Anchor[] unknown = [new(1, new(11, 20)), new(99, new(10, 22)), new(3, new(12, 20))];
        Anchor[] repeated = [new(1, new(11, 20)), new(1, new(11, 20)), new(3, new(12, 20))];
        Anchor[] single = [new(1, new(11, 20))];

        foreach ((string name, Func<string, Anchor[], int, Point> solve) in Variants.Part2)
        {
            Variants.AssertThrows<ArgumentException>(name, () => solve(Example, unknown, 7));
            Variants.AssertThrows<ArgumentException>(name, () => solve(Example, ExampleAnchors, 99));
            Variants.AssertThrows<ArgumentException>(name, () => solve(Example, repeated, 7));
            Variants.AssertThrows<ArgumentException>(name, () => solve(Example, single, 7));
        }
    }

    [Fact]
    public void AcceptsSurroundingWhitespaceAndBothLineEndings()
    {
        string[] inputs =
        [
            Example + "\n",
            "\n\n" + Example + "\r\n\r\n",
            Example.Replace("\n", "\r\n"),
            "  " + Example + "  ",
        ];

        foreach (string input in inputs)
        {
            Variants.AssertPart1(6, input);
            Variants.AssertPart2(new Point(12, 22), input, ExampleAnchors, 7);
        }
    }

    [Fact]
    public void MergesWiresListedFromBothEndsOrRepeated()
    {
        const string repeated = Example + "\n9-6,2,2\n1-3\n3-1,8\n6-5";

        Variants.AssertPart1(6, repeated);
        Variants.AssertPart2(new Point(12, 22), repeated, ExampleAnchors, 7);

        LightGraph graph = LightGraph.Parse(repeated);
        HashGraph hashGraph = HashGraph.Parse(repeated);
        Assert.Equal(9, graph.Count);
        Assert.Equal(9, hashGraph.Adjacency.Count);
        Assert.Equal(12, Enumerable.Range(0, graph.Count).Sum(index => graph.Degree(index)) / 2);
        Assert.Equal(12, hashGraph.Adjacency.Values.Sum(neighbors => neighbors.Count) / 2);
    }

    [Fact]
    public void BuildsTheSameGraphFromBothRepresentations()
    {
        LightGraph graph = LightGraph.Parse(Example);
        HashGraph hashGraph = HashGraph.Parse(Example);

        Assert.Equal(3, graph.Side);
        Assert.Equal(3, hashGraph.Side);
        Assert.Equal(-1, graph.IndexOf(99));
        foreach (int id in new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 })
        {
            int index = graph.IndexOf(id);
            Assert.Equal(id, graph.IdOf(index));
            Assert.Equal(
                hashGraph.Adjacency[id].Order(),
                graph.Neighbors(index).ToArray().Select(graph.IdOf).Order());
        }
    }

    [Theory]
    [InlineData("")]
    [InlineData(" \n ")]
    [InlineData("1")]
    [InlineData("1-")]
    [InlineData("-1")]
    [InlineData("1-2,")]
    [InlineData("1-,2")]
    [InlineData("1-2,,3")]
    [InlineData("a-1")]
    [InlineData("1-b")]
    [InlineData("1-:")]
    [InlineData("1-/")]
    [InlineData("1--2")]
    [InlineData("1-2-3")]
    [InlineData("+1-2")]
    [InlineData("1- 2")]
    [InlineData("1-2\n\n3-4")]
    [InlineData("1-2\n 3-4")]
    [InlineData("1-1")]
    [InlineData("1-2147483648")]
    [InlineData("1-99999999999")]
    [InlineData("1-00000000000000000002")]
    public void RejectsMalformedWires(string input) =>
        Variants.AssertAllThrow<FormatException>(input, ExampleAnchors, 7);

    [Theory]
    [InlineData("1-2\n2-3")]
    [InlineData("1-2,3\n2-4,5\n3-4,6\n5-6")]
    [InlineData("1-2\n3-4")]
    [InlineData(Example + "\n4-6")]
    [InlineData("1-2,3,4,5,6")]
    [InlineData("1-2,3\n2-4\n3-4,5")]
    public void RejectsWiresThatAreNotASquareGrid(string input) =>
        Variants.AssertAllThrow<InvalidOperationException>(input, [new(1, new(0, 0)), new(2, new(1, 0))], 3);

    [Theory]
    [InlineData(2)]
    [InlineData(4)]
    [InlineData(8)]
    public void Part1RejectsGridsWithoutASingleMiddleLight(int side)
    {
        GridFixture grid = GridFixture.Create(new Random(20260606 + side), side, IdStyle.Dense);

        foreach ((string name, Func<string, int> solve) in Variants.Part1)
        {
            Variants.AssertThrows<InvalidOperationException>(name, () => solve(grid.Input), "even side");
        }
    }

    [Fact]
    public void ReversingTheLineOrderKeepsTheAnswers()
    {
        // Lights are numbered by first appearance internally, so this reorders every internal index.
        string reversed = string.Join('\n', Example.Split('\n').Reverse());

        Variants.AssertPart1(6, reversed);
        Variants.AssertPart2(new Point(12, 22), reversed, ExampleAnchors, 7);
    }

    [Fact]
    public void RowSweepVerifiesEveryWireBeyondTheDegreeProfile()
    {
        Anchor[] anchors = [new(1, new(0, 0)), new(2, new(1, 0)), new(6, new(0, 1))];

        Assert.Throws<InvalidOperationException>(
            () => LightGridSolver.Part2RowSweep(GridFixture.RewiredFiveByFive(), anchors, 25));
    }

    // Four corners of degree 2, four edge lights of degree 3 and one of degree 4 fit a 3x3 grid's counts,
    // yet this is a 4-cycle plus a nearly complete graph on five lights, which no search from a corner can span.
    [Fact]
    public void ConnectivityIsCheckedWhenTheDegreeProfileLooksLikeAGrid()
    {
        const string lookalike = "1-2\n2-3\n3-4\n4-1\n5-7,8,9\n6-7,8,9\n7-9\n8-9";
        Anchor[] anchors = [new(1, new(0, 0)), new(2, new(1, 0)), new(5, new(0, 5))];

        foreach ((string name, Func<string, Anchor[], int, Point> solve) in Variants.Part2)
        {
            Variants.AssertThrows<InvalidOperationException>(name, () => solve(lookalike, anchors, 9));
        }

        Assert.Throws<InvalidOperationException>(() => LightGridSolver.Part1CornerDistances(lookalike));
    }
}
