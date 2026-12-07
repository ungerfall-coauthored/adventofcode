using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;

namespace Day04.Benchmarks;

[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class BarcodeBenchmarks
{
    private string input = string.Empty;

    [GlobalSetup]
    public void Setup()
    {
        string? path = Environment.GetEnvironmentVariable("AOC_INPUT");
        if (string.IsNullOrWhiteSpace(path))
        {
            throw new InvalidOperationException("Set AOC_INPUT to the puzzle-input file path.");
        }

        input = File.ReadAllText(path);
        long part1 = BarcodeSolver.Part1PeriodScan(input);
        int part2 = BarcodeSolver.Part2PeriodScan(input);
        if (BarcodeSolver.Part1ConflictSieve(input) != part1 ||
            BarcodeSolver.Part2ConflictSieve(input) != part2)
        {
            throw new InvalidOperationException("Solver variants disagree.");
        }
    }

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Part 1 parse+solve")]
    public long Part1PeriodScan() => BarcodeSolver.Part1PeriodScan(input);

    [Benchmark]
    [BenchmarkCategory("Part 1 parse+solve")]
    public long Part1ConflictSieve() => BarcodeSolver.Part1ConflictSieve(input);

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Part 2 parse+solve")]
    public int Part2PeriodScan() => BarcodeSolver.Part2PeriodScan(input);

    [Benchmark]
    [BenchmarkCategory("Part 2 parse+solve")]
    public int Part2ConflictSieve() => BarcodeSolver.Part2ConflictSieve(input);
}
