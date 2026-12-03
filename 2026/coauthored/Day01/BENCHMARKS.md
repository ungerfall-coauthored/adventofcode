# Day 1 measurements

Measured on 2026-12-03 using BenchmarkDotNet **0.15.8 DefaultJob** (normal
pilot, warmup, and measurement iterations, not a Dry job). All **6**
benchmarks completed; total time was 458.28 seconds. No concurrent benchmark
or build was started by this task during the measurements.

The measured solver and benchmark source is commit
[`d69f81b99733caad6e56252740fb54ada4c70110`](https://github.com/ungerfall-coauthored/adventofcode/tree/d69f81b99733caad6e56252740fb54ada4c70110/2026/coauthored/Day01).
The following documentation commit changes only the CLI's recommended
selection from histogram to dictionary and clarifies a file-identity comment;
the measured `FrequencySolver.cs` and benchmark code are unchanged.

## Reproduce

From `2026/coauthored/Day01`, with the pinned SDK on PATH:

```sh
dotnet restore Day01.slnx
dotnet test Tests/Tests.csproj -c Release
dotnet run --project Solver -c Release -- \
  /path/to/input.txt --expect 136963232 482478000
AOC_INPUT=/path/to/input.txt dotnet run --project Benchmarks -c Release -- \
  --filter '*FrequencyBenchmarks*' --exporters markdown
```

The executed command used the supplied local file
`/home/ungerfall/adventofcode-day1.txt` for `AOC_INPUT`. Its 7,952 bytes
contain 1,988 IDs, 500 distinct, in the range 100-997 (898 histogram slots).
No input contents or raw artifacts are committed. The counts at the
most-common cutoff are 7, 6, 6 (next: 5); at the least-common cutoff they
are 1, 1, 2 (next: 3), so ties do not change the selected triples.
All three variants match the requester's expected answers:
Part 1 **136963232**, Part 2 **482478000**.

Each method includes parsing and solving **one part** from the same
immutable input string. `GlobalSetup` reads the file and checks agreement;
neither this setup nor I/O/answer printing is timed. Each category has its
own sorted baseline. `MemoryDiagnoser` reports managed allocations.

## Environment and exported results

```text
BenchmarkDotNet v0.15.8, Linux Arch Linux (WSL2, shared environment)
Intel Core Ultra 7 165H 3.07GHz
BDN reported: 1 CPU, 22 logical and 11 physical cores
.NET SDK 10.0.404; .NET 10.0.15 (10.0.15, 10.0.1526.53008)
X64 RyuJIT x86-64-v3; Concurrent Workstation GC
DefaultJob
```

| Method | Part | Mean | Error | StdDev | Median | Ratio | RatioSD | Gen0 | Gen1 | Allocated | Alloc Ratio |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Sorted | 1 | 48.52 us | 3.511 us | 10.351 us | 46.32 us | 1.04 | 0.31 | 4.2725 | 0.3052 | 53,808 B | 1.00 |
| DictionaryTopThree | 1 | 38.33 us | 3.090 us | 9.112 us | 35.62 us | 0.82 | 0.26 | 3.2349 | 0.3052 | 41,328 B | 0.77 |
| AdaptiveHistogram | 1 | 62.33 us | 3.433 us | 10.121 us | 61.70 us | 1.34 | 0.35 | - | - | 0 B | 0.00 |
| Sorted | 2 | 55.28 us | 3.131 us | 9.232 us | 53.16 us | 1.03 | 0.24 | 4.2725 | 0.2441 | 53,808 B | 1.00 |
| DictionaryTopThree | 2 | 32.53 us | 2.099 us | 5.955 us | 29.68 us | 0.60 | 0.15 | 3.2349 | 0.3052 | 41,328 B | 0.77 |
| AdaptiveHistogram | 2 | 46.30 us | 0.921 us | 2.292 us | 47.33 us | 0.86 | 0.14 | - | - | 0 B | 0.00 |

Error is the half-width of the 99.9% confidence interval. GC columns are
collections per 1,000 operations; `-` means no collections observed.
BDN's ratio-distribution values are retained as exported, including noisy
baseline ratios slightly above 1; they are not manually normalized quotients
of the rounded means.

## Interpretation and limitations

**Recommend DictionaryTopThree for latency on this input**, provisionally:
it had the lowest mean for both parts and avoids ordering buffers. The CLI
uses it and still checks the other two implementations. The sorted baseline
is a useful readable reference. The histogram wins managed allocation
(zero on the 898-slot stack path), **not elapsed time** here.
It parses twice, maintains two bounded spans, and scans the range. Those
extra passes are a plausible source of overhead, not a profiled causal proof.
Its zero-allocation result does not apply to the larger heap/fallback paths.

These are shared WSL2 measurements, not controlled bare-metal claims.
The benchmark processes could not obtain high priority (permission denied).
BDN warned that Part1Sorted was multimodal and Part2Sorted was bimodal;
seven high Part2Dictionary outliers were removed by the default policy.
The wide variation and RatioSD values make small speed differences
unreliable, particularly Part2Histogram versus Part2Sorted. Repeat on a
quiet dedicated machine before treating speed ratios as general conclusions.
The allocation contrast is more robust than the timing ranking.

Only the three AI implementations were timed. The original upstream script
was reviewed at
[`cf776e8`](https://github.com/Ungerfall/adventofcode/blob/cf776e85f8a6b0c89154451b466cac2cd39c3cb7/2026/day1.cs),
not executed or benchmarked. No human-versus-AI speedup is claimed.
