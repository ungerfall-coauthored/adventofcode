# Day 4 benchmark report

## Setup

- Solver source commit: `069d863f07bcc7186f81006aa8f2b484e330afe8`
- Command: `AOC_INPUT=/path/to/input.txt dotnet run --project Benchmarks -c Release --no-build -- --filter '*BarcodeBenchmarks*' --exporters markdown`
- BenchmarkDotNet 0.15.8, .NET SDK 10.0.404, .NET runtime 10.0.15
- Arch Linux on an Intel Core Ultra 7 165H; the benchmark process had a one-CPU allocation on a shared host
- Input size: 24,002 bytes across 4,002 lines
- Four parse-and-solve benchmarks completed with normal warmup and measurement jobs. Global setup loaded the same input and verified variant agreement. File I/O is excluded from timed methods.

The solver was also run against the supplied input and both expected answers
matched. The test suite passed 17 tests with no skips. Commands:

```sh
dotnet restore Day04.slnx --verbosity quiet
dotnet build Day04.slnx -c Release --no-restore --verbosity quiet
dotnet test Tests/Tests.csproj -c Release --no-build --verbosity quiet
dotnet format Day04.slnx --verify-no-changes --no-restore
dotnet run --project Solver -c Release --no-build -- INPUT --expect PART1 PART2
```

The input path and answer arguments are placeholders here; the actual run used
the supplied file and its expected values.

## Results

| Group | Variant | Mean | Error | StdDev | Ratio | Allocated | Gen0 | Gen1 |
|---|---|---:|---:|---:|---:|---:|---:|---:|
| Part 1 parse+solve | PeriodScan | 556.9 us | 11.92 us | 34.97 us | 1.00 | 359.01 KB | 28.3203 | 11.7188 |
| Part 1 parse+solve | ConflictSieve | 1,457.9 us | 30.40 us | 87.70 us | 2.63 | 645.24 KB | 50.7813 | 23.4375 |
| Part 2 parse+solve | PeriodScan | 1,818.5 us | 44.00 us | 127.65 us | 1.00 | 292.59 KB | 23.4375 | 7.8125 |
| Part 2 parse+solve | ConflictSieve | 7,149.5 us | 146.37 us | 424.66 us | 3.95 | 307.29 KB | 23.4375 | - |

The residue scan was the faster and lower-allocation choice for both parts on
this input. The conflict sieve is a distinct bitset-based alternative, but its
all-distances pass costs more than early rejection of candidate periods here.
Timing is indicative: the shared environment exposed only one CPU to the
benchmark process.
