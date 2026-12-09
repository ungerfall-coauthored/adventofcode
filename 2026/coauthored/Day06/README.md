# Day 6: Obscured Airfield

The airfield lights form a square grid. Each manual line names a light and some
of the lights it is wired to; wires are undirected and may be listed from either
end. Part 1 asks for the ID of the middle light. Part 2 asks to rotate and flip
the grid so that three named lights land on required coordinates, then report
where another named light ends up. Neighboring lights are one coordinate unit
apart.

The [public statement](https://adventofcode.com/2026/day/6) supplies Part 1;
the requester supplied Part 2's rule and parameters and both full-input expected
answers. No authenticated puzzle download or answer submission is performed.
The input, the three anchor coordinates, the light to find, and the expected
answers are passed at run time and are not stored in this repository.

## Run and validate

Use the stable .NET 10 SDK 10.0.404 pinned in `global.json` and C# 14 set in
`Directory.Build.props`. A .NET 11 SDK is also installed on the measurement
machine, but BenchmarkDotNet 0.15.8, the latest stable release, cannot benchmark
`net11.0` targets (it fails with
`GetRuntimeVersion not implemented for NotRecognized`), so .NET 10 is kept.
Dependencies, including BenchmarkDotNet, are version-pinned.

```sh
dotnet restore Day06.slnx
dotnet build Day06.slnx -c Release --no-restore
dotnet test Tests/Tests.csproj -c Release --no-build
dotnet format Day06.slnx --verify-no-changes --no-restore
dotnet run --project Solver -c Release --no-build -- /path/to/input.txt \
  --anchor ID=X,Y --anchor ID=X,Y --anchor ID=X,Y --find ID
```

`--anchor ID=X,Y` places a light at a required coordinate (the puzzle gives
three) and `--find ID` names the light whose coordinates part 2 reports.
The executable checks agreement between all six variants and prints the two
answers; part 2 is written as `X,Y`. `--expect PART1 X,Y` verifies known
answers, and a mismatch exits unsuccessfully before anything is written.
`--output PATH` writes the two newline-terminated answers using a same-directory
temporary file and atomic replacement. Input/output aliases, including hard
links and symbolic links, and symbolic-link destinations are rejected; output
directories are not created implicitly. Replacing an existing destination uses
Linux `statx` identity checks and is unsupported elsewhere. Keep personal input
and generated answer files outside the checkout.

## Approaches

For `V` lights on a square grid of side `N = sqrt(V)`, there are `2N(N-1) < 2V`
wires, so linear bounds in `V` are linear in the input size. Every variant
parses the input once. The four flat-array variants (two per part) share
`LightGraph`, which numbers lights by first appearance and keeps four neighbor
slots per light.

Part 1, the middle light:

- `HashLayers` (baseline) keeps `Dictionary<int, HashSet<int>>` and repeatedly
  removes every light with fewer than four remaining neighbors until one is
  left. It takes `O(V * N) = O(V^1.5)` expected time and `O(V)` space.
- `BoundaryBfs` runs one multi-source breadth-first search inward from the
  lights with fewer than four wires; the final level holds the middle light
  alone. It takes `O(V)` time and space.
- `CornerDistances` runs two breadth-first searches from corners that share a
  side; the middle is the only light `N - 1` steps from both. It takes `O(V)`
  time and space.

Part 2, the anchored coordinates:

- `HashBfs` (baseline) uses the hash graph and dictionaries for the two corner
  searches. A light's distances to the two corners fix its position. It takes
  `O(V)` expected time and `O(V)` space.
- `CornerBfs` does the same on flat arrays. It takes `O(V)` time and space.
- `RowSweep` walks one side from a corner, then derives each next row from the
  one unplaced neighbor of the light above it, with no queue or distance arrays.
  It verifies that every wire joins cells one step apart. It takes `O(V)` time
  and space.

All part 2 variants then map the requested light with `Orientation.Resolve`:
it tries the eight rotations and reflections of the lattice, each followed by
the translation that fits the first anchor, and checks the other `k - 1` anchors
in `O(k)` time per candidate.
It fails when none fits (inconsistent anchors) or several fit (for example
anchors on one horizontal, vertical, or diagonal line), rather than guessing.
Three non-collinear anchors always determine the orientation uniquely.

The variants are checked against the public example, seeded generated grids with
shuffled, partly duplicated listings and random IDs (including `0` and
`int.MaxValue`) under all eight orientations, and an independent
minimum-eccentricity oracle for part 1. For supplied-input measurements and
their limitations, see [BENCHMARKS.md](BENCHMARKS.md).

## Input handling and bounds

- Surrounding whitespace and LF or CRLF line endings are accepted. Blank
  interior lines, missing or empty IDs, non-digits, signs, IDs above
  `int.MaxValue`, self-wires, and lights with more than four wires are
  rejected. A wire listed from both ends, or repeated, is merged.
- IDs are non-negative `int` values, parsed digit by digit into a `long` before
  the range check. `LightGraph` finds lights through a direct-address table for
  IDs below 2^20 (at most 4 MB) and a dictionary above that, so sparse or
  very large IDs are accepted without extra memory.
- The light count must be a perfect square and the wire count and degree
  profile must fit a grid (four corners of degree 2, `4(N-2)` edge lights of
  degree 3, `(N-2)^2` inner lights of degree 4). Hence `N <= 46,340`, and row
  and column positions fit 16 bits each.
- Part 1 requires an odd side; a grid with an even side has no single middle.
- Coordinate arithmetic is checked, so overflowing anchor coordinates fail
  instead of wrapping.
- Those shape checks are necessary, not sufficient. The search-based variants
  also require every light to be reachable and `RowSweep` verifies every wire,
  yet some malformed non-grids that keep a grid's degree profile are accepted by
  individual variants, with the two breadth-first part 2 variants answering with
  a wrong position. The executable therefore runs every variant and rejects any
  disagreement or failure.
