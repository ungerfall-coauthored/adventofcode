# Day 4: Perilous Pier

Each barcode is a sequence of six color symbols and `?` wildcards. The printer
repeats a chosen instruction sequence and truncates it at the barcode's length.
Part 1 sums the minimum instruction lengths for each input line. Part 2 removes
the line breaks and treats the entire input as one barcode. See the
[puzzle statement](https://adventofcode.com/2026/day/4).

## Run and validate

Use the stable .NET 10 SDK 10.0.404 and C# 14 pinned in `global.json`.
Dependencies, including BenchmarkDotNet, are version-pinned.

```sh
dotnet restore Day04.slnx
dotnet build Day04.slnx -c Release --no-restore
dotnet test Tests/Tests.csproj -c Release --no-build
dotnet format Day04.slnx --verify-no-changes --no-restore
dotnet run --project Solver -c Release --no-build -- /path/to/input.txt
```

The executable checks that both implementations agree and writes the two
answers to standard output. `--expect PART1 PART2` verifies known answers.
`--output PATH` writes the two newline-terminated answers using a same-directory
temporary file and atomic replacement. Input/output aliases and symbolic-link
destinations are rejected; output directories are not created implicitly.
Keep personal input and generated answer files outside the checkout.

## Approaches

For a barcode of length `n`, period `p` is compatible exactly when each
remainder class modulo `p` contains at most one known color; `?` imposes no
constraint.

- `PeriodScan` tests periods in ascending order and records the known color for
  each remainder. It takes `O(n * p)` time for the first valid period `p`,
  `O(n^2)` worst-case time, and `O(n)` scratch space per barcode. Part 1 applies
  this separately to each line and uses `O(N)` total space for the parsed
  input, where `N` is the total number of barcode characters; Part 2 applies it
  to the concatenated barcode and uses `O(n)` space.
- `ConflictSieve` uses six bitsets of known-color positions. A pair of
  different colors at distance `d` forbids every period dividing `d`; bitset
  shifts find all such distances, then a divisor sieve selects the first
  allowed period. It takes `O(n^2 / 64 + n * sqrt(n))` time and `O(n)` space,
  with a constant factor for the six colors. Part 1 runs it per line and uses
  `O(N)` total space for parsed input; Part 2 runs it once on the concatenated
  barcode.

Both variants are checked against the public examples and an independent
small-input oracle. The benchmark report records the measured implementation
choice for the supplied input.
