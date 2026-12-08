# Day 5: Rhythmic Factory

The microwave begins at zero and offers append, arithmetic, number-sequence replacement,
octal conversion, and backspace buttons. Part 1 sums distinct values reachable
within three presses without a display limit; part 2 sums distinct values
reachable with any number of presses. In part 2, an attempted value above
9,999 leaves the display unchanged.

See the [puzzle statement](https://adventofcode.com/2026/day/5).

## Run and validate

Use the stable .NET 10 SDK 10.0.404 and C# 14 pinned in `global.json`.
Dependencies, including BenchmarkDotNet, are version-pinned.

```sh
dotnet restore Day05.slnx
dotnet build Day05.slnx -c Release --no-restore
dotnet test Tests/Tests.csproj -c Release --no-build
dotnet format Day05.slnx --verify-no-changes --no-restore
dotnet run --project Solver -c Release --no-build -- /path/to/input.txt
```

The executable checks agreement between variants and prints the two answers.
`--expect PART1 PART2` verifies known answers.
`--output PATH` writes newline-terminated answers using a same-directory
temporary file and atomic replacement. Input/output aliases and symbolic-link
destinations are rejected; output directories are not created implicitly.
Keep personal input and generated answer files outside the checkout.

## Approaches

For `b` buttons and `R` reachable values, excluding the cost of arithmetic
on arbitrarily large integers in part 1:

- `HashSetFrontiers` uses sparse hash sets per press depth and filters against
  a global reached set. It takes `O(b * R)` time and `O(R)` space.
- `Queue` uses a hash set and a breadth-first queue for the unbounded,
  depth-limited part 1. It takes `O(b * R)` time and `O(R)` space.
- `DenseQueue` uses a fixed-size visited array and integer queue for part 2.
  It takes `O(b * R)` time and `O(10,000)` space.
- `BitsetFrontier` stores visited values and each BFS frontier in packed bits.
  It takes `O(b * R + W * D)` time and `O(W)` space, where `W=ceil(10,000/64)`
  words and `D` is the maximum shortest-path depth. It avoids per-state
  collection allocation while enumerating only the active frontier.

The variants are checked against the public examples and independent
small-input oracles. For supplied-input measurements and their limitations,
see [BENCHMARKS.md](BENCHMARKS.md).
