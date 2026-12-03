using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;

namespace Day03.Benchmarks;

[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class SquareBenchmarks
{
    private string input = string.Empty;
    private DenseGrid dense = null!;
    private BitGrid bits = null!;
    private TreeList trees = null!;

    [GlobalSetup]
    public void Setup()
    {
        string? path = Environment.GetEnvironmentVariable("AOC_INPUT");
        if (string.IsNullOrWhiteSpace(path))
        {
            throw new InvalidOperationException("Set AOC_INPUT to the puzzle-input file path.");
        }

        input = File.ReadAllText(path);
        dense = DenseGrid.Parse(input);
        bits = BitGrid.Parse(input);
        trees = TreeList.Parse(input);

        long part1 = SquareSolver.Part1GridScan(input);
        long part2 = SquareSolver.Part2GridScan(input);
        if (SquareSolver.Part1RowBitsets(input) != part1 ||
            SquareSolver.Part1TreePairs(input) != part1 ||
            SquareSolver.Part2VectorBitsets(input) != part2 ||
            SquareSolver.Part2TreePairs(input) != part2 ||
            SquareSolver.CountAxisAligned(dense) != part1 ||
            SquareSolver.CountAxisAligned(bits) != part1 ||
            SquareSolver.CountAxisAligned(trees) != part1 ||
            SquareSolver.CountAnyRotation(dense) != part2 ||
            SquareSolver.CountAnyRotation(bits) != part2 ||
            SquareSolver.CountAnyRotation(trees) != part2)
        {
            throw new InvalidOperationException("Solver variants disagree.");
        }
    }

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Part 1 parse+solve")]
    public long Part1GridScan() => SquareSolver.Part1GridScan(input);

    [Benchmark]
    [BenchmarkCategory("Part 1 parse+solve")]
    public long Part1RowBitsets() => SquareSolver.Part1RowBitsets(input);

    [Benchmark]
    [BenchmarkCategory("Part 1 parse+solve")]
    public long Part1TreePairs() => SquareSolver.Part1TreePairs(input);

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Part 2 parse+solve")]
    public long Part2GridScan() => SquareSolver.Part2GridScan(input);

    [Benchmark]
    [BenchmarkCategory("Part 2 parse+solve")]
    public long Part2VectorBitsets() => SquareSolver.Part2VectorBitsets(input);

    [Benchmark]
    [BenchmarkCategory("Part 2 parse+solve")]
    public long Part2TreePairs() => SquareSolver.Part2TreePairs(input);

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Part 1 solve-only")]
    public long Part1GridScanSolveOnly() => SquareSolver.CountAxisAligned(dense);

    [Benchmark]
    [BenchmarkCategory("Part 1 solve-only")]
    public long Part1RowBitsetsSolveOnly() => SquareSolver.CountAxisAligned(bits);

    [Benchmark]
    [BenchmarkCategory("Part 1 solve-only")]
    public long Part1TreePairsSolveOnly() => SquareSolver.CountAxisAligned(trees);

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Part 2 solve-only")]
    public long Part2GridScanSolveOnly() => SquareSolver.CountAnyRotation(dense);

    [Benchmark]
    [BenchmarkCategory("Part 2 solve-only")]
    public long Part2VectorBitsetsSolveOnly() => SquareSolver.CountAnyRotation(bits);

    [Benchmark]
    [BenchmarkCategory("Part 2 solve-only")]
    public long Part2TreePairsSolveOnly() => SquareSolver.CountAnyRotation(trees);
}
