# Day 2 BenchmarkDotNet report

## Setup

- Solver source commit: `033c7881b3efd7546c10183930072b2e2e40a07a`
- Command: `AOC_INPUT=/path/to/puzzle-input.txt dotnet run --project Benchmarks -c Release --no-build -- --filter '*RobotBenchmarks*' --exporters markdown`
- Executed benchmarks: 4 of 4; all completed in one BenchmarkDotNet run.
- Input size: 995 bytes. Input content is not included.
- BenchmarkDotNet: 0.15.8; .NET SDK: 10.0.404; runtime: .NET 10.0.15.
- OS: Arch Linux on WSL2, x64; CPU: Intel Core Ultra 7 165H, 22 logical / 11 physical cores.
- `MemoryDiagnoser` reported no managed allocation or GC activity for the timed methods. File loading and correctness prechecks run in `GlobalSetup`; each timed method includes input validation/parsing and solving.

The host is virtualized and may be shared. Part 1 confidence intervals overlap, so the small measured difference is not a clear winner. Part 2's cyclic-mask variant was faster in this run; the greedy scan reported multiple outliers, so treat its ratio as indicative rather than universal.

## Results

Means, errors, and standard deviations are in microseconds. Error is the half-width of BenchmarkDotNet's 99.9% confidence interval. Ratios compare only within each part's baseline group.

| Part | Variant | Mean | Error | StdDev | Ratio | Allocated |
| --- | --- | ---: | ---: | ---: | ---: | ---: |
| 1 | Direct | 5.347 | 0.0523 | 0.0490 | 1.00 | 0 B |
| 1 | Lookup | 5.095 | 0.1009 | 0.1347 | 0.95 (+/- 0.03) | 0 B |
| 2 | GreedyScan | 11.852 | 0.2361 | 0.5182 | 1.00 | 0 B |
| 2 | CyclicMask | 8.127 | 0.1056 | 0.0936 | 0.69 (+/- 0.03) | 0 B |

Part 1's direct and lookup implementations have identical asymptotic complexity; the lookup table does not show a reliable advantage here. For Part 2, the cyclic-mask search avoids evaluating all six colors at every instruction and is the measured recommendation for this input.

## Validation

For code commit `033c7881b3efd7546c10183930072b2e2e40a07a`:

- `dotnet restore Day02.slnx` - succeeded.
- `dotnet build Day02.slnx -c Release --no-restore` - succeeded with 0 warnings and 0 errors.
- `dotnet test Tests/Tests.csproj -c Release --no-build` - 22 passed, 0 failed, 0 skipped.
- `dotnet format Day02.slnx --verify-no-changes --no-restore` - succeeded.
- The executable checked the supplied expected answers against the input; both matched.
