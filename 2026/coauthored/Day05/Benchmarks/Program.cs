using BenchmarkDotNet.Running;
using Day05.Benchmarks;

BenchmarkSwitcher.FromAssembly(typeof(MicrowaveBenchmarks).Assembly).Run(args);
