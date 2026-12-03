# Day 3 BenchmarkDotNet report

## Setup

- Solver source commit: `4e57ac9e9bd0065d884f4532d4e248e376e5a565` (later commits change only comments, tests, and documentation; the executable solver and benchmark code is unchanged since)
- Command: `AOC_INPUT=/path/to/puzzle-input.txt dotnet run --project Benchmarks -c Release --no-build -- --filter '*SquareBenchmarks*' --exporters markdown`
- Executed benchmarks: 12 of 12; all completed in one BenchmarkDotNet run (default job, normal warmup and measurement, 3 min 37 s).
- Input size: 141 rows by 141 columns, 20,022 bytes with line breaks, 1,455 trees (7.3% of cells). Input content is not included.
- BenchmarkDotNet: 0.15.8; .NET SDK: 10.0.404; runtime: .NET 10.0.15 (x86-64-v3, RyuJIT).
- OS: Arch Linux on WSL2 (kernel 6.6.87.2-microsoft-standard-WSL2), x64; CPU: Intel Core Ultra 7 165H, 22 logical / 11 physical cores as reported by BenchmarkDotNet.
- `MemoryDiagnoser` reported Gen0 collections only for the three Part 1 parse-and-solve benchmarks and none for the other nine; no Gen1 or Gen2 collections were reported. File loading and the agreement check run in `GlobalSetup`.
- Parse-and-solve benchmarks build each variant's own representation (dense bytes, bit-packed rows, or sparse per-row tree lists) from the loaded text inside the timed method. Solve-only benchmarks reuse equivalent pre-parsed data. Ratios compare only within a group's baseline.

The host is virtualized and may be shared. BenchmarkDotNet's default outlier handling removed between one and six measurements in seven of the twelve benchmarks. Every error is at most 2.0% of its mean and every within-group difference is much larger than the standard deviations, so the orderings below are clear in this run.

## Results

Means, errors, and standard deviations are in microseconds. Error is the half-width of BenchmarkDotNet's 99.9% confidence interval. Gen0 is collections per 1000 operations.

| Part | Scope | Variant | Mean | Error | StdDev | Ratio | Allocated | Gen0 |
| --- | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |
| 1 | parse+solve | GridScan | 132.972 | 1.8753 | 1.7542 | 1.00 | 19,944 B | 1.4648 |
| 1 | parse+solve | RowBitsets | 74.334 | 1.4008 | 1.3103 | 0.56 | 3,496 B | 0.2441 |
| 1 | parse+solve | TreePairs | 33.423 | 0.6300 | 0.5893 | 0.25 | 9,928 B | 0.7324 |
| 1 | solve-only | GridScan | 117.860 | 1.3498 | 1.0538 | 1.00 | 0 B | 0 |
| 1 | solve-only | RowBitsets | 65.258 | 1.2432 | 1.1021 | 0.55 | 48 B | 0 |
| 1 | solve-only | TreePairs | 9.613 | 0.1451 | 0.1835 | 0.08 | 0 B | 0 |
| 2 | parse+solve | GridScan | 4,015.909 | 39.3121 | 34.8492 | 1.00 | 19,944 B | 0 |
| 2 | parse+solve | VectorBitsets | 8,826.541 | 80.8166 | 71.6418 | 2.20 | 6,856 B | 0 |
| 2 | parse+solve | TreePairs | 1,486.171 | 27.3819 | 24.2733 | 0.37 | 9,928 B | 0 |
| 2 | solve-only | GridScan | 4,142.007 | 57.7949 | 54.0614 | 1.00 | 0 B | 0 |
| 2 | solve-only | VectorBitsets | 8,361.760 | 163.4300 | 152.8725 | 2.02 | 3,408 B | 0 |
| 2 | solve-only | TreePairs | 1,462.971 | 24.9320 | 23.3214 | 0.35 | 0 B | 0 |

On this map, sparse tree-pair enumeration (`TreePairs`) is the measured winner for both parts: 0.25 and 0.37 times the dense-grid baseline when parsing is included, and 0.08 and 0.35 times when only solving. Part 1 `TreePairs` spends about 70% of its parse-and-solve time outside the solve loop (9.6 μs solving of 33.4 μs total), so further Part 1 gains would come from parsing rather than the algorithm.

The bit-parallel Part 2 variant takes 2.20 times (parse and solve) and 2.02 times (solve only) the baseline's time here. Its cost depends on the map size and not on the tree count, so it examines every edge vector over every row even though only 7.3% of cells are trees. Dense maps were not benchmarked, so this report makes no claim about them. `RowBitsets` allocates the least memory (3.5 KB) but is slower than `TreePairs`.

The recommendation for this input is `Part1TreePairs` and `Part2TreePairs`: the lowest measured time in all four groups at 9.9 KB per parse-and-solve call, half the baseline's allocation.

## Validation

For code commit `4e57ac9e9bd0065d884f4532d4e248e376e5a565`:

- `dotnet restore Day03.slnx` - succeeded.
- `dotnet build Day03.slnx -c Release --no-restore` - succeeded with 0 warnings and 0 errors.
- `dotnet test Tests/Tests.csproj -c Release --no-build` - 84 passed, 0 failed, 0 skipped.
- `dotnet format Day03.slnx --verify-no-changes --no-restore` - succeeded.
- The executable checked that all six implementations agree and that both user-supplied expected answers match the input.

The puzzle examples (public for Part 1; the Part 2 examples were supplied with the task) and the user-supplied expected answers are independent references. Agreement between variants, the two brute-force oracles, and the closed forms for fully planted maps are cross-checks. No answer was submitted to Advent of Code.
