using System.Globalization;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;

namespace Day06.Benchmarks;

/// <summary>
/// Parse-and-solve benchmarks start from the input text. Solve-only benchmarks start from the graph each
/// variant uses, parsed once in setup, so they must only be compared within their own category.
/// </summary>
[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class LightGridBenchmarks
{
    private string input = string.Empty;
    private Anchor[] anchors = [];
    private int lightId;
    private LightGraph graph = null!;
    private HashGraph hashGraph = null!;

    [GlobalSetup]
    public void Setup()
    {
        string? path = Environment.GetEnvironmentVariable("AOC_INPUT");
        string? anchorText = Environment.GetEnvironmentVariable("AOC_ANCHORS");
        string? findText = Environment.GetEnvironmentVariable("AOC_FIND");
        if (string.IsNullOrWhiteSpace(path) || string.IsNullOrWhiteSpace(anchorText) || string.IsNullOrWhiteSpace(findText))
        {
            throw new InvalidOperationException(
                "Set AOC_INPUT to the puzzle-input file, AOC_ANCHORS to space-separated ID=X,Y anchors, and AOC_FIND to the light to locate.");
        }

        input = File.ReadAllText(path);
        anchors = [.. anchorText.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(Anchor.Parse)];
        lightId = int.Parse(findText, NumberStyles.None, CultureInfo.InvariantCulture);
        graph = LightGraph.Parse(input);
        hashGraph = HashGraph.Parse(input);

        int part1 = LightGridSolver.Part1HashLayers(hashGraph);
        Point part2 = LightGridSolver.Part2HashBfs(hashGraph, anchors, lightId);
        if (LightGridSolver.Part1BoundaryBfs(graph) != part1 ||
            LightGridSolver.Part1CornerDistances(graph) != part1 ||
            LightGridSolver.Part2CornerBfs(graph, anchors, lightId) != part2 ||
            LightGridSolver.Part2RowSweep(graph, anchors, lightId) != part2)
        {
            throw new InvalidOperationException("Solver variants disagree.");
        }
    }

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Parse only")]
    public HashGraph ParseHashGraph() => HashGraph.Parse(input);

    [Benchmark]
    [BenchmarkCategory("Parse only")]
    public LightGraph ParseLightGraph() => LightGraph.Parse(input);

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Part 1 parse+solve")]
    public int Part1HashLayers() => LightGridSolver.Part1HashLayers(input);

    [Benchmark]
    [BenchmarkCategory("Part 1 parse+solve")]
    public int Part1BoundaryBfs() => LightGridSolver.Part1BoundaryBfs(input);

    [Benchmark]
    [BenchmarkCategory("Part 1 parse+solve")]
    public int Part1CornerDistances() => LightGridSolver.Part1CornerDistances(input);

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Part 1 solve only")]
    public int Part1HashLayersSolveOnly() => LightGridSolver.Part1HashLayers(hashGraph);

    [Benchmark]
    [BenchmarkCategory("Part 1 solve only")]
    public int Part1BoundaryBfsSolveOnly() => LightGridSolver.Part1BoundaryBfs(graph);

    [Benchmark]
    [BenchmarkCategory("Part 1 solve only")]
    public int Part1CornerDistancesSolveOnly() => LightGridSolver.Part1CornerDistances(graph);

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Part 2 parse+solve")]
    public Point Part2HashBfs() => LightGridSolver.Part2HashBfs(input, anchors, lightId);

    [Benchmark]
    [BenchmarkCategory("Part 2 parse+solve")]
    public Point Part2CornerBfs() => LightGridSolver.Part2CornerBfs(input, anchors, lightId);

    [Benchmark]
    [BenchmarkCategory("Part 2 parse+solve")]
    public Point Part2RowSweep() => LightGridSolver.Part2RowSweep(input, anchors, lightId);

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Part 2 solve only")]
    public Point Part2HashBfsSolveOnly() => LightGridSolver.Part2HashBfs(hashGraph, anchors, lightId);

    [Benchmark]
    [BenchmarkCategory("Part 2 solve only")]
    public Point Part2CornerBfsSolveOnly() => LightGridSolver.Part2CornerBfs(graph, anchors, lightId);

    [Benchmark]
    [BenchmarkCategory("Part 2 solve only")]
    public Point Part2RowSweepSolveOnly() => LightGridSolver.Part2RowSweep(graph, anchors, lightId);
}
