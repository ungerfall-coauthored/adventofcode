using BenchmarkDotNet.Running;
using Day06.Benchmarks;

BenchmarkSwitcher.FromAssembly(typeof(LightGridBenchmarks).Assembly).Run(args);
