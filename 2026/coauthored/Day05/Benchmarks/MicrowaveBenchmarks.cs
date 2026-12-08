using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using System.Numerics;

namespace Day05.Benchmarks;

[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class MicrowaveBenchmarks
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
        BigInteger part1 = MicrowaveSolver.Part1Queue(input);
        long part2 = MicrowaveSolver.Part2DenseQueue(input);
        if (MicrowaveSolver.Part1HashSet(input) != part1 ||
            MicrowaveSolver.Part2BitsetFrontier(input) != part2)
        {
            throw new InvalidOperationException("Solver variants disagree.");
        }
    }

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Part 1 parse+solve")]
    public BigInteger Part1Queue() => MicrowaveSolver.Part1Queue(input);

    [Benchmark]
    [BenchmarkCategory("Part 1 parse+solve")]
    public BigInteger Part1HashSet() => MicrowaveSolver.Part1HashSet(input);

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Part 2 parse+solve")]
    public long Part2DenseQueue() => MicrowaveSolver.Part2DenseQueue(input);

    [Benchmark]
    [BenchmarkCategory("Part 2 parse+solve")]
    public long Part2BitsetFrontier() => MicrowaveSolver.Part2BitsetFrontier(input);
}
