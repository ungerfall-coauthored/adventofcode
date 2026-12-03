using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Running;
using Day01;

BenchmarkSwitcher.FromAssembly(typeof(FrequencyBenchmarks).Assembly).Run(args);

[MemoryDiagnoser]
[CategoriesColumn]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
public class FrequencyBenchmarks
{
    private string input = "";

    [GlobalSetup]
    public void Setup()
    {
        string path = Environment.GetEnvironmentVariable("AOC_INPUT")
            ?? throw new InvalidOperationException("Set AOC_INPUT to the input-file path.");
        input = File.ReadAllText(path);
        foreach (bool least in new[] { false, true })
        {
            long expected = FrequencySolver.Sorted(input, least);
            if (FrequencySolver.DictionaryTopThree(input, least) != expected ||
                FrequencySolver.AdaptiveHistogram(input, least) != expected)
            {
                throw new InvalidOperationException("Solver variants disagree.");
            }
        }
    }

    [Benchmark(Baseline = true), BenchmarkCategory("Part1")]
    public long Part1Sorted() => FrequencySolver.Sorted(input, leastCommon: false);

    [Benchmark, BenchmarkCategory("Part1")]
    public long Part1Dictionary() => FrequencySolver.DictionaryTopThree(input, leastCommon: false);

    [Benchmark, BenchmarkCategory("Part1")]
    public long Part1Histogram() => FrequencySolver.AdaptiveHistogram(input, leastCommon: false);

    [Benchmark(Baseline = true), BenchmarkCategory("Part2")]
    public long Part2Sorted() => FrequencySolver.Sorted(input, leastCommon: true);

    [Benchmark, BenchmarkCategory("Part2")]
    public long Part2Dictionary() => FrequencySolver.DictionaryTopThree(input, leastCommon: true);

    [Benchmark, BenchmarkCategory("Part2")]
    public long Part2Histogram() => FrequencySolver.AdaptiveHistogram(input, leastCommon: true);
}
