# Day 6 benchmark report

BenchmarkDotNet 0.15.8 measured all six variants on the supplied input without
including its contents, anchors, or answers. The input has 21,060 bytes and 1,571
lines describing 1,681 lights (a 41 by 41 grid) joined by 3,280 wires.

## Measured code

The benchmarked Git blob IDs (`git hash-object`) are:

| File | Blob |
|---|---|
| `Solver/AnswerWriter.cs` | `5e89e83cd3f876a1abeab1fd80e01a810947d557` |
| `Solver/GridShape.cs` | `6d1a81e1e16a1691505f93971f5f478a34b4b76b` |
| `Solver/HashGraph.cs` | `509c77ddc105928f359d09befc5a6df33648b6a7` |
| `Solver/LightGraph.cs` | `6d42e2eaad6f834601aeb0469a0a1044bae096c1` |
| `Solver/LightGridSolver.cs` | `493eb1b032a43324c1dc9d4abdcc6a16f8936155` |
| `Solver/Orientation.cs` | `f83bc887e8c0b674b16c3b6ba683bc937c560f9a` |
| `Solver/Point.cs` | `6eb97153ef2a17f2c9e74855370c48e046d27e55` |
| `Solver/Program.cs` | `cc43a4352496453ac16791b9263f744f6d4668be` |
| `Solver/WireReader.cs` | `284b1ee6e7cf8c70e57a8dd6e15a75f99b9734b1` |
| `Benchmarks/LightGridBenchmarks.cs` | `97778f28806977cc0baf9b30e0850bbdedd81933` |
| `Benchmarks/Program.cs` | `90b4131e82893fcec5356fa079d21785e8bebb59` |

## Environment and command

- .NET SDK 10.0.404; .NET runtime 10.0.15; x64 RyuJIT (`x86-64-v3`).
- The measured assemblies were built in Release with the `Directory.Build.props`
  settings, which include checked arithmetic (`CheckForOverflowUnderflow`).
- Arch Linux under WSL2; Intel Core Ultra 7 165H at 3.07 GHz. BenchmarkDotNet
  reported one available CPU (22 logical / 11 physical host cores); results
  may be affected by virtualization and shared-host contention. One benchmark
  process ran at a time, outside the debugger, with the default job, and no
  other build, test, or benchmark ran concurrently.
- Command, from `2026/coauthored/Day06` after a Release build:

  ```sh
  AOC_INPUT=/path/to/input.txt AOC_ANCHORS='1=X1,Y1 2=X2,Y2 3=X3,Y3' AOC_FIND=ID \
    dotnet run --project Benchmarks -c Release --no-build -- --filter '*' \
    --artifacts /path/outside/the/checkout
  ```

- `AOC_ANCHORS` and `AOC_FIND` take the part 2 parameters; their values are
  omitted here. The global setup verifies that all variants agree.
- The input file is read once in setup and file I/O is outside every timed
  method. Parse+solve groups start from the input text; solve-only groups start
  from the representation each variant uses, parsed once in setup (`HashGraph`
  for the baselines, `LightGraph` for the flat-array variants). Compare rows
  only within one group.

## Results

| Parse only | Mean | Error | StdDev | Ratio | Gen0 | Gen1 | Allocated |
|---|---:|---:|---:|---:|---:|---:|---:|
| HashGraph.Parse (baseline) | 291.029 us | 7.8060 us | 23.0161 us | 1.01 | 46.8750 | 37.1094 | 578.31 KB |
| LightGraph.Parse | 94.409 us | 2.8241 us | 8.0116 us | 0.33 | 9.3994 | 3.0518 | 116.11 KB |

| Part 1 parse+solve | Mean | Error | StdDev | Ratio | Gen0 | Gen1 | Allocated |
|---|---:|---:|---:|---:|---:|---:|---:|
| HashLayers (baseline) | 658.412 us | 18.8793 us | 54.4711 us | 1.01 | 49.8047 | 36.1328 | 610.88 KB |
| BoundaryBfs | 123.371 us | 3.5447 us | 10.3961 us | 0.19 | 10.0098 | 2.4414 | 124.38 KB |
| CornerDistances | 145.247 us | 4.0162 us | 11.7155 us | 0.22 | 10.9863 | 3.4180 | 135.89 KB |

| Part 1 solve only | Mean | Error | StdDev | Ratio | Gen0 | Gen1 | Allocated |
|---|---:|---:|---:|---:|---:|---:|---:|
| HashLayers (baseline) | 314.270 us | 9.8286 us | 28.9799 us | 1.01 | 2.4414 | - | 32.55 KB |
| BoundaryBfs | 7.347 us | 0.2140 us | 0.6277 us | 0.02 | 0.6714 | - | 8.27 KB |
| CornerDistances | 20.594 us | 0.7327 us | 2.1375 us | 0.07 | 1.5869 | 0.0305 | 19.78 KB |

| Part 2 parse+solve | Mean | Error | StdDev | Ratio | Gen0 | Gen1 | Allocated |
|---|---:|---:|---:|---:|---:|---:|---:|
| HashBfs (baseline) | 544.653 us | 35.4723 us | 104.5909 us | 1.03 | 53.2227 | 37.1094 | 655.33 KB |
| CornerBfs | 200.225 us | 12.3040 us | 36.0855 us | 0.38 | 10.9863 | 2.6855 | 135.98 KB |
| RowSweep | 211.334 us | 15.8484 us | 46.7293 us | 0.40 | 9.7656 | 1.9531 | 124.84 KB |

| Part 2 solve only | Mean | Error | StdDev | Ratio | Gen0 | Gen1 | Allocated |
|---|---:|---:|---:|---:|---:|---:|---:|
| HashBfs (baseline) | 140.775 us | 7.7951 us | 21.9861 us | 1.02 | 6.1035 | 0.9766 | 77.02 KB |
| CornerBfs | 27.569 us | 1.2702 us | 3.5617 us | 0.20 | 1.5869 | 0.0610 | 19.87 KB |
| RowSweep | 28.630 us | 1.8759 us | 5.5311 us | 0.21 | 0.7019 | - | 8.73 KB |

Ratio is BenchmarkDotNet's value against each group's baseline, so a noisy
baseline row can differ slightly from 1.00. Gen counts are collections per 1,000
operations; `-` means none were observed.

## Reading the results

- The flat-array parse took about a third of the hash-graph parse time and
  allocated about a fifth of the memory. In Part 1, parsing (94 us in the
  parse-only group) is most of the flat-array parse+solve time of 123-145 us.
- The Part 2 parse+solve means for the flat-array variants (200-211 us, standard
  deviations 36-47 us) are higher than the sum of the parse-only and solve-only
  means (about 122-123 us) although they run the same code. This is probably
  measurement noise, a hypothesis that was not tested, so take absolute Part 2
  parse+solve times as rough.
- In Part 1, `BoundaryBfs` had the lowest mean and allocation in both groups.
  `HashLayers` repeats a scan over the remaining lights for each of the
  `(N - 1) / 2` rings, so its solve-only time is far larger.
- In Part 2, `CornerBfs` and `RowSweep` differ by less than their errors in both
  groups, so their latency is unclear and should be treated as tied. `RowSweep`
  allocated less when solving pre-parsed data and is the only part 2 variant
  that verifies every wire.
- The Part 2 `HashBfs` distribution was reported as bimodal and the
  `RowSweep` solve-only distribution as multimodal. The measurements are
  input-specific, from shared virtualized hardware, and are directional rather
  than portable performance guarantees.
- Recommended: `BoundaryBfs` for part 1, chosen for the lowest measured time
  and memory; `RowSweep` for part 2, chosen on statistically tied measured time,
  lower allocation, and complete wire verification.

## Validation commands

```sh
dotnet restore Day06.slnx
dotnet build Day06.slnx -c Release --no-restore
dotnet test Tests/Tests.csproj -c Release --no-build
dotnet format Day06.slnx --verify-no-changes --no-restore
dotnet run --project Solver -c Release --no-build -- /path/to/input.txt \
  --anchor ID=X,Y --anchor ID=X,Y --anchor ID=X,Y --find ID --expect PART1 X,Y
```

The measured code passed the Release build, formatting verification, and all 103
tests: the public example for both parts, a placement of every example light,
seeded generated grids under all eight orientations with an independent
minimum-eccentricity oracle, malformed and non-grid inputs, anchor handling, ID
table boundaries, and output-file safety. The executable ran on the supplied
input with the expected answers for both parts, and all six variants agreed. The
answer values are intentionally omitted from this report.
