# Day 2: Fulminating Farmland

The robot follows a six-color repeating ring. Part 1 applies the given
instructions in order; Part 2 rearranges the same multiset of instructions,
greedily choosing the color that yields the greatest next movement.
See the [public puzzle statement](https://adventofcode.com/2026/day/2).

## Run and validate

Use the stable .NET 10 SDK 10.0.404 and C# 14 pinned in `global.json`.
Dependencies, including BenchmarkDotNet, are version-pinned.

```sh
dotnet restore Day02.slnx
dotnet build Day02.slnx -c Release --no-restore
dotnet test Tests/Tests.csproj -c Release --no-build
dotnet format Day02.slnx --verify-no-changes --no-restore
dotnet run --project Solver -c Release --no-build -- /path/to/input.txt
```

The executable checks both implementations agree and writes the two answers
to standard output. `--expect PART1 PART2` verifies known answers.
`--output PATH` writes two newline-terminated answers using a same-directory
temporary file and atomic replacement. Input/output aliases and symbolic-link
destinations are rejected; output directories are not created implicitly.
Keep personal input and generated answer files outside the checkout.

## Approaches

For Part 1, `Part1Direct` computes each forward ring distance arithmetically;
`Part1Lookup` uses a precomputed 6-by-6 transition table. Both run in `O(n)`
time and `O(1)` auxiliary space.

For Part 2, both count the six instruction types, then choose the farthest
available color after every move. `Part2GreedyScan` evaluates all available
colors; `Part2CyclicMask` walks the occupied-color bitmask backwards from the
current position, where the first available color is the farthest. With six
fixed colors, each runs in `O(n)` time and `O(1)` auxiliary space. Distances
for different colors are unique at each position, so selection has no
cross-color ties.

Tests cover all public examples, edge positions, malformed programs,
agreement with an exhaustive rearrangement oracle on seeded short inputs,
and safe answer-file handling.

## Benchmarks

BenchmarkDotNet 0.15.8 uses its normal Release warmup and measurement jobs,
`MemoryDiagnoser`, and separate Part 1 / Part 2 baseline groups. Global setup
loads the same input once and checks solver preconditions. Each timed method
includes parsing and solving, but excludes file I/O and output. Use the same
input for every implementation:

```sh
AOC_INPUT=/path/to/input.txt dotnet run --project Benchmarks -c Release -- \
  --filter '*RobotBenchmarks*' --exporters markdown
```

See `BENCHMARKS.md` for measured results, the environment, command, code
revision, and recommendation. Raw artifacts are ignored.
