# Day 1: Dusty Shed

Count container IDs. Part 1 multiplies the three most frequent IDs; Part 2
multiplies the three least frequent **present** IDs, not their frequencies.
The [public statement](https://adventofcode.com/2026/day/1) supplies Part 1;
the requester confirmed Part 2's rule and both full-input expected answers.
No authenticated puzzle download or answer submission is performed.

## Run

Use the existing stable .NET 10 LTS SDK 10.0.404 / C# 14. The scoped SDK pin
avoids changing older projects. .NET 11 is newer, but is not installed on the
measurement machine; these implementations do not require it. Dependencies
are pinned in their project files.

From this directory, with `dotnet` on PATH:

```sh
dotnet restore Day01.slnx
dotnet build Day01.slnx -c Release --no-restore
dotnet test Tests/Tests.csproj -c Release --no-build
dotnet format Day01.slnx --verify-no-changes --no-restore
dotnet run --project Solver -c Release --no-build -- \
  /path/to/input.txt --expect 136963232 482478000
```

The CLI checks agreement between all three variants before printing the two
answers, one per line. `--expect PART1 PART2` verifies supplied answers;
a mismatch exits unsuccessfully before writing anything. An output path is
not required when expected answers are supplied.

To additionally write an answer file, append `--output /path/to/answers.txt`.
The writer uses a same-directory temporary file and atomic replacement.
Input/output aliases, including Linux hard links and symbolic links, are
rejected. Existing-output identity checks use Linux `statx`; replacement of an
existing destination is deliberately unsupported on other platforms. No
output-directory creation is implicit. This is a local CLI for trusted paths,
not a race-resistant filesystem security boundary against concurrent renames.

Keep personal input and generated answer files outside the checkout.

## Three implementations

All variants parse the same string, without allocating per-line strings.
IDs must be nonnegative `Int32` values, one per line, with at least three
distinct IDs. Surrounding whitespace and LF/CRLF are accepted; internal
blank or malformed lines are rejected. Products use checked `Int64`
arithmetic. Frequency ties use **first appearance** as a deterministic
extension matching the human solution's stable LINQ ordering; the supplied
input has no ambiguous third-place cutoff in either part.

| Variant | Representation and selection | Time / auxiliary space |
| --- | --- | --- |
| Sorted | Hash table with frequency and first-seen ordinal; LINQ ordering and take-three | Conservative ordering bound `O(n + u log u)` / `O(u)` |
| DictionaryTopThree | Same hash table; three candidate slots maintained in one scan | Expected `O(n + u)` / `O(u)` |
| AdaptiveHistogram | Two parsing passes; offset-indexed count/order spans and three slots | `O(n + r)` / `O(r)` when dense; dictionary fallback otherwise |

`n` is the number of records, `u` the number of distinct IDs, and `r` the
inclusive ID range. Dictionary operations have their usual expected-time
qualification. LINQ can partially select a `Take(3)` range instead of sorting
the entire table; the sorted baseline is not a claim about a particular
runtime's internal selection strategy.

The histogram scans for the minimum and maximum, then uses two cleared or
initialized-on-first-use spans. At ranges up to 1,024 both spans are on the
stack; at ranges up to 65,536 they are arrays. Larger/sparse ranges fall back
to the hash-table/top-three implementation, avoiding unbounded allocation.
Zero-frequency slots are never candidates for Part 2. First-seen ordinals
prevent numeric array traversal from changing tie behavior.

Tests cover the public example, independently calculated least-common result
for that example (not an official Part 2 example), ties, newline handling,
sparse/large IDs, checked overflow, invalid input, 200 seeded generated
comparisons against an independent counting/sorting oracle, and CLI/file
handling. The supplied full input is verified separately, not committed.

## Measurements

```sh
AOC_INPUT=/path/to/input.txt dotnet run --project Benchmarks -c Release -- \
  --filter '*FrequencyBenchmarks*' --exporters markdown
```

BenchmarkDotNet 0.15.8 uses its default warmup/measurement job,
`MemoryDiagnoser`, and independent Part 1 / Part 2 baseline groups.
File loading and correctness prechecks happen in `GlobalSetup`.
Each measured method parses and solves one part; none measures file I/O,
answer printing, or cached pre-parsed data. Returned results are consumed by
BenchmarkDotNet. Inputs and solver state are not mutated.

See `BENCHMARKS.md` for measured results, environment, exact command, code
revision, and the resulting recommendation. Raw artifacts stay ignored.

## Human baseline

Reviewed [the actual upstream Day 1 source at
cf776e8](https://github.com/Ungerfall/adventofcode/blob/cf776e85f8a6b0c89154451b466cac2cd39c3cb7/2026/day1.cs).
It already uses `CollectionsMarshal.GetValueRefOrAddDefault` for efficient
updates. It counts/parses separately for each part, sizes its hash table to
the number of records, and requests frequency ordering through LINQ.
The benchmarks here measure the three AI implementations, **not** that
network-capable upstream script; no human-versus-AI timing claim is made.
