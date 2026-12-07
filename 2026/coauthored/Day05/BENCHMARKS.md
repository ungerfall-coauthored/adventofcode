# Day 5 benchmark report

The measured source is solution commit
[`d9e467f`](https://github.com/ungerfall-coauthored/adventofcode/commit/d9e467f84b452c21f7c410ce84e9384cfa9e358d).
BenchmarkDotNet 0.15.8 ran outside the debugger on the supplied 50-byte input.
No input contents or answer values are included.

## Environment and command

- .NET SDK 10.0.404; .NET runtime 10.0.15; x64 RyuJIT.
- Arch Linux under WSL2; Intel Core Ultra 7 165H at 3.07 GHz. BenchmarkDotNet
  reported one available CPU (22 logical / 11 physical host cores); results
  may be affected by virtualization and shared-host contention.
- Command: `AOC_INPUT=/path/to/input.txt dotnet run --project Benchmarks -c Release -- --filter '*MicrowaveBenchmarks*'`
- The global setup verifies agreement between both variants in each part.
  File I/O is outside the timed methods; button parsing is included.

## Results

| Part 1 method | Mean | Error | StdDev | Ratio | Allocated | Gen0 | Gen1 | Gen2 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| DenseQueue | 2.988 us | 0.0921 us | 0.2701 us | 1.01 | 59.3 KB | 4.8294 | - | - |
| HashSetFrontiers | 2.518 us | 0.0489 us | 0.1020 us | 0.85 | 7.06 KB | 0.5760 | 0.0076 | - |

| Part 2 method | Mean | Error | StdDev | Ratio | Allocated | Gen0 | Gen1 | Gen2 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| DenseQueue | 483.885 us | 9.6239 us | 27.1445 us | 1.00 | 49.51 KB | 3.9063 | - | - |
| BitsetFrontier | 442.698 us | 8.8278 us | 19.7446 us | 0.92 | 4.38 KB | - | - | - |

Ratios use DenseQueue as the baseline within each part. Gen counts are
collections per operation; `-` means none were observed. HashSetFrontiers was
the faster measured Part 1 variant, while BitsetFrontier was faster and
allocated less in Part 2. The Part 2 DenseQueue distribution was bimodal, so
latency differences should be treated as directional rather than portable
performance guarantees.

## Validation commands

```sh
dotnet restore Day05.slnx
dotnet build Day05.slnx -c Release --no-restore
dotnet test Tests/Tests.csproj -c Release --no-build
dotnet format Day05.slnx --verify-no-changes --no-restore
dotnet run --project Solver -c Release --no-build -- /path/to/input.txt
```

The test run passed all 15 tests, including both official examples, seeded
oracle comparisons, parser cases, screen-limit behavior, and output-file
checks. The executable was also run with the supplied input and its two
expected answers; the answer values are intentionally omitted from this
report.
