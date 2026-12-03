# Day 3: Foggy Forest

The map marks trees with `#` and bare ground with `.`. Part 1 counts squares
whose four corners are trees and whose sides are grid-aligned; Part 2 counts
squares at any rotation. See the [puzzle statement](https://adventofcode.com/2026/day/3);
Part 2 is visible only to logged-in users who have solved Part 1.

## Run and validate

Use the stable .NET 10 SDK 10.0.404 and C# 14 pinned in `global.json`.
Dependencies, including BenchmarkDotNet, are version-pinned.

```sh
dotnet restore Day03.slnx
dotnet build Day03.slnx -c Release --no-restore
dotnet test Tests/Tests.csproj -c Release --no-build
dotnet format Day03.slnx --verify-no-changes --no-restore
dotnet run --project Solver -c Release --no-build -- /path/to/input.txt
```

The executable checks that all six implementations agree and writes the two
answers to standard output. `--expect PART1 PART2` verifies known answers.
`--output PATH` writes two newline-terminated answers using a same-directory
temporary file and atomic replacement. Input/output aliases and symbolic-link
destinations are rejected; output directories are not created implicitly.
Keep personal input and generated answer files outside the checkout.

## Approaches

A map has `R` rows, `C` columns, and `T` trees. Rows end in LF or CRLF with an
optional final line break; ragged, blank, and non-map rows are rejected.

Part 1 (axis-aligned squares):

- `Part1GridScan`: a dense byte grid; every tree is a top-left corner and every
  side length that fits is tested with three lookups. `O(R * C + T * min(R, C))`
  time, `O(R * C)` space.
- `Part1RowBitsets`: rows packed into 64-bit words. For rows `side` apart,
  `common = upper AND lower`, and `popcount(common AND (common >> side))` counts
  the column pairs `side` apart. `O(min(R, C) * R * C / 64)` time,
  `O(R * C / 64)` space, independent of `T`.
- `Part1TreePairs`: per-row ascending tree columns plus a bit grid for membership.
  Two trees on one row fix the side length; the row that many rows below is
  checked at both columns. `O(R + sum of t_r^2)` time for `t_r` trees in row `r`,
  `O(T + R * C / 64)` space.

Part 2 (any rotation) counts each square once through its canonical edge vector
`(down, right)` with `down >= 1` and `right >= 0`: from a corner `P`, the corners
are `P`, `P + (down, right)`, `P + (-right, down)`, and `P + (down - right, down + right)`.
`right = 0` gives the Part 1 squares. A vector fits when `down + right < min(R, C)`.

- `Part2GridScan`: the dense grid; every tree `P` and every vector that fits.
  `O(R * C + T * min(R, C)^2)` time, `O(R * C)` space.
- `Part2VectorBitsets`: for each vector, `edge[r] = row[r] AND (row[r + down] >> right)`
  marks columns where an edge starts; a square is two equal edges, so
  `popcount(edge[r] AND (edge[r - right] >> down))` counts them 64 columns at a time.
  `O(min(R, C)^2 * R * C / 64)` time, `O(R * C / 64)` space, independent of `T`.
- `Part2TreePairs`: for two rows `down` apart, a pointer into the sorted lower row
  that only moves right finds each upper tree's candidate partners; every
  candidate pair defines the vector and the other two corners are looked up in the
  bit grid. `O(R^2 + R * T + candidate pairs)` time, with at most `T^2 / 2` candidate
  pairs, and `O(T + R * C / 64)` space.

Indices stay below `R * C`, which is bounded by the input length (a .NET string
holds fewer than 2^30 characters). A square is fixed by two of its corners, so a
count stays below `(R * C)^2 < 2^60` and fits in `long`; project-wide overflow
checking turns any unexpected overflow into an exception instead of a wrapped
value.

Tests cover every example in the public Part 1 statement, the Part 2 examples
supplied with the task (including a full 7x7 map and a 3x3 lattice), hand-built
rotated maps, two independent brute-force oracles (four-point subsets and
quarter-turned directed edges), closed forms for fully planted maps, squares that
straddle 64-column words, seeded random maps, line-ending and malformed-input
cases, the command line, and safe answer-file handling.

## Benchmarks

BenchmarkDotNet 0.15.8 uses its normal Release warmup and measurement jobs,
`MemoryDiagnoser`, and a baseline in each group. Global setup loads the same
input once and checks that every implementation agrees. The parse-and-solve
groups include building each variant's representation but exclude file I/O and
output. Separate solve-only groups reuse equivalent pre-parsed data and are
labeled; compare variants only within a group. Use the same input for every
implementation:

```sh
AOC_INPUT=/path/to/input.txt dotnet run --project Benchmarks -c Release --no-build -- \
  --filter '*SquareBenchmarks*' --exporters markdown
```

See `BENCHMARKS.md` for measured results, the environment, command, code
revision, and recommendation. Raw artifacts are ignored.
