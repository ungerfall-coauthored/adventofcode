using BenchmarkDotNet.Running;
using Day04.Benchmarks;

BenchmarkSwitcher.FromAssembly(typeof(BarcodeBenchmarks).Assembly).Run(args);
