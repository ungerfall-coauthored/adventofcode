# Day 5 benchmark report

## Corrected solver, supplied input

BenchmarkDotNet 0.15.8 measured the corrected solver on the supplied 50-byte
input, without including its contents or answers. The benchmarked Git blob
IDs are `94cd447776fabc638012493d8f6d3975bf342afd` for
`Solver/MicrowaveSolver.cs` and `93fefd68b105378adf1ebcf23bc08137ad8c652d`
for `Benchmarks/MicrowaveBenchmarks.cs`. The environment is the same as in the
historical run below; parsing is included and file I/O is not. The command was
`AOC_INPUT=/path/to/input.txt dotnet run --project Benchmarks -c Release -- --filter '*MicrowaveBenchmarks*' --artifacts .test-work/final-artifacts`.

| Method | Mean | Error | StdDev | Ratio | Allocated | Gen0 | Gen1 |
|---|---:|---:|---:|---:|---:|---:|---:|
| Part1Queue | 9.694 us | 0.7751 us | 2.285 us | 1.06 | 11.74 KB | 0.9460 | 0.0153 |
| Part1HashSet | 10.399 us | 0.8284 us | 2.443 us | 1.13 | 11.5 KB | 0.9308 | 0.0153 |
| Part2DenseQueue | 1,146.176 us | 78.3320 us | 230.964 us | 1.04 | 49.91 KB | 3.9063 | - |
| Part2BitsetFrontier | 1,495.286 us | 77.9549 us | 229.852 us | 1.36 | 4.79 KB | - | - |

Ratios are relative to the queue within each part; GC counts are per 1,000
operations. Measurements are noisy, with bimodal part 1 distributions and
substantial variability, so the latency differences are not reliable
performance guarantees. Both variants per part agreed in benchmark setup.

The corrected code passed the Release build, all 24 tests, formatting
verification, and the supplied-input expected-answer check. Answer values are
intentionally omitted.

## Historical supplied-input run

The measured source is solution commit
[`d9e467f`](https://github.com/ungerfall-coauthored/adventofcode/commit/d9e467f84b452c21f7c410ce84e9384cfa9e358d).
BenchmarkDotNet 0.15.8 ran outside the debugger on the supplied 50-byte input.
No input contents or answer values are included.
This historical implementation incorrectly applied the part 2 screen limit to
part 1. These measurements do not represent the corrected solver and must not
be used to choose between its implementations.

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
collections per 1,000 operations; `-` means none were observed. HashSetFrontiers was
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

The historical test run passed all 15 tests, including both official examples, seeded
oracle comparisons, parser cases, screen-limit behavior, and output-file
checks. The executable was also run with the supplied input and its two
expected answers; the answer values are intentionally omitted from this
report.
