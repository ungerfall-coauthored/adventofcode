using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;

namespace Day02.Benchmarks;

[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class RobotBenchmarks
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
        _ = RobotSolver.Part1Direct(input);
        _ = RobotSolver.Part2GreedyScan(input);
    }

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Part 1")]
    public long Part1Direct() => RobotSolver.Part1Direct(input);

    [Benchmark]
    [BenchmarkCategory("Part 1")]
    public long Part1Lookup() => RobotSolver.Part1Lookup(input);

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Part 2")]
    public long Part2GreedyScan() => RobotSolver.Part2GreedyScan(input);

    [Benchmark]
    [BenchmarkCategory("Part 2")]
    public long Part2CyclicMask() => RobotSolver.Part2CyclicMask(input);
}
