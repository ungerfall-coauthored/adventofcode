---
name: aoc-day
description: Solve an Advent of Code day from an input path plus expected answers or an output path, with 2-3 modern C# variants, BenchmarkDotNet measurements, upstream critique, and a post in the coauthor blog repository.
---

# Advent of Code daily workflow

## Request contract

Expect a day, input-file path, and **either two expected answers or an
output-file path**. Expected answers in the user's message satisfy the
contract; do not require or ask for an output path as well. In that mode,
verify both answers and report them without creating an unsolicited file.
If both expected answers and an output path are supplied, verify before writing.
Default to year 2026 unless
the user specifies another year; adjust year directories accordingly. Accept
ordinary prose as well as `day=3 input=/path/input.txt output=/path/answers.txt`.
Resolve relative paths against the user's task-start working directory, not
against a subsequently changed project directory. Quote paths in commands.
Ask for missing or ambiguous required values rather than guessing.

The input is an existing puzzle-input file. The output is the requested
destination for computed answers: part 1 on line 1, part 2 on line 2, followed
by a final newline. No headings, logging, benchmark tables, or explanations go
in that file. If the requested puzzle does not have two answerable parts,
clarify the output contract before writing.

Validate that the input exists and is readable and the destination is writable.
Reject input/output aliases, including symlinks and hard links to the same file.
Do not truncate an existing output until both answers have been computed and
validated; write through a temporary file in the destination directory and
replace the destination only on success. Keep the input unchanged.

Use Linux filesystem paths only. Never access `/mnt/`, Windows host paths,
host shells, or symlinks crossing into the host filesystem unless the user
explicitly authorizes that access in the current request.

## Establish the problem independently

1. Read `AGENTS.md`, `.agents/rules/coauthor-isolation.md`, and any applicable
   nested instructions. Preserve unrelated work. This repository holds no human
   solutions; never add one, a copy, or a port of one.
2. Obtain the actual statement for the requested year/day from the user or its
   public puzzle page. Summarize it in original words; do not copy the full
   statement or publish personal puzzle input. If either part's rules are
   inaccessible or unclear, ask for that part rather than infer the puzzle
   from the human implementation.
3. During AI implementation, testing, optimization, and benchmarking, do not
   read the user's implementation in upstream, in any copy of it, in human
   adapters, or in earlier articles/reviews. Use only the puzzle rules, supplied
   input/expected answers, official examples, and independently developed
   reasoning. Scope code exploration to AI support and the new AI project.
4. If human code or its review is already in context, use a fresh implementation
   context without those materials. Supply the problem, input contract, and
   validation requirements, not human algorithms or hints. This rule is
   prospective: do not claim existing work was independent without evidence.

## Implement and verify

- Put AI work under `<year>/coauthored/DayDD/`. Create an isolated SDK-style
  solution with solver, test, and benchmark projects as needed; do not migrate
  historical projects. Pin a supported stable .NET SDK in a scoped
  `global.json` and use the matching stable C# language version, not preview.
  Prefer the newest supported stable SDK available for the task; explain any
  compatibility constraint. Pin dependency versions, including BenchmarkDotNet.
- Supply **2-3 distinct implementations for each part**. Start with a clear
  correct baseline and add algorithmic or data-structure alternatives; do not
  count renamed code or cosmetic rewrites as different solutions. Prefer two
  meaningful variants to a gratuitous third.
- Favor appropriate representations and algorithms first: arrays or spans for
  dense bounded data, hash collections for sparse membership, bitsets for
  compact state, and suitable queues/heaps/graphs when warranted. Consider
  allocation-free parsing and reduced copying where measurements justify them.
  Explain time and space complexity, numeric bounds, and overflow handling.
  SIMD, pooling, unsafe code, or parallelism require a demonstrated benefit
  and explicit correctness/lifetime reasoning; they are not goals themselves.
- Keep solver functions deterministic, with input passed in and answers
  returned. Keep file I/O, network calls, console output, and benchmarking out
  of the solver. The executable accepts the input and output paths without
  hard-coded machine paths and produces the agreed two-line answer file.
- Add focused tests for official examples available for each part, relevant
  edge cases, and agreement between every variant. Where feasible, compare
  optimized variants with a simple independent oracle on small generated
  cases using a fixed seed. Agreement alone is not proof of correctness:
  check the statement and known expected results. Include newline/parsing
  cases relevant to the format and tests for safe output-file handling.
- Run restore, Release build, tests, and the repository's applicable formatting
  or lint checks. Run the actual executable against the supplied input and
  verify the produced output format and agreement between variants. Record
  what is independently known versus only cross-checked; do not claim an AoC
  answer submission or acceptance. Do not submit answers to AoC.
- Do not commit supplied input, generated answer files, credentials, or raw
  benchmark artifacts. Ensure private task files inside a checkout are
  locally excluded before staging. Inspect the staged diff explicitly.

## BenchmarkDotNet measurements

Use **BenchmarkDotNet** (not a handwritten stopwatch or a guessed result).
Run a real Release benchmark outside the debugger on the supplied input, only
after all variants pass correctness checks.

- Use `[MemoryDiagnoser]`, a clear `[Benchmark(Baseline = true)]` baseline,
  and separate comparable groups for part 1 and part 2.
- Load the same input once in `[GlobalSetup]`; return or consume answers so
  computations cannot be optimized away. Never write the answer file in a
  timed method. Reset mutable state fairly between invocations; do not let
  caches or mutated shared input give later variants an advantage.
- Measure parse-and-solve work consistently across variants. If useful, add
  separately labeled solve-only benchmarks over equivalently pre-parsed data.
  Do not compare one variant's parsing-inclusive time to another's solve-only
  time. File I/O is outside both measurements.
- Use BenchmarkDotNet's normal warmup and measurement process. A Dry job or
  smoke test is not publishable performance evidence. Avoid simultaneous
  benchmark runs; disclose virtualized/shared hardware and noisy measurements.
- Record the exact command, code commit (or exact diff), runtime/SDK,
  BenchmarkDotNet version, OS, CPU, and input size without copying private
  input. Preserve a small sanitized Markdown report with mean, error,
  standard deviation, ratio, allocated bytes, and available GC counts.
  Link it from the article and distinguish statistically unclear results.
- Pick the recommended variant from correctness, measured performance,
  memory use, and complexity, not from assumptions. If benchmarks cannot
  complete, report the blocker; do not fabricate numbers or publish the post
  as though measurement succeeded.

## Freeze AI work, then review the human approach

Finish AI correctness checks, performance tuning, and BenchmarkDotNet
measurements, then freeze the AI implementation/tests/benchmarks in a
recorded commit **before reading any human code**. Only after that gate, and
only while composing the article after the solution PR is merged:

1. Read the corresponding solution from **`Ungerfall/adventofcode`**, normally
   `<year>/day<day>.cs`, using read-only GitHub access (for example a GET
   through the GitHub API). Resolve the current upstream branch to a commit and
   read at that commit, never from a clone, fork, or other copy. Do not store
   the file anywhere in this repository or its sandbox. Record an immutable
   `blob/<sha>/<path>` URL.
2. Use that code only for the article's **Humanslop** review. Do not revise the
   frozen AI solution using it as a reference. If an AI change is required,
   use a fresh implementation context without the human code or critique,
   then repeat affected validation and measurements before freezing again.
3. If human source is missing, retain the independently validated AI work but
   report the missing review source and hold the article. Never invent the
   user's code, mistakes, intent, or performance, or execute network-fetching
   scripts just to inspect their logic.

### Estimated approach score

Use **Estimated approach score: x/10** in the Humanslop paragraph, with the
best AI **approach** as the 10/10 reference. Use a coarse, normally whole-point
estimate of algorithmic suitability: representation fit for the input domain,
time/space complexity, correctness assumptions, and selection strategy.
Give a brief approach-based reason for the rating; an equally suitable
human approach can also receive 10/10. Do not penalize style or API choices.

This is explicitly a qualitative estimate, **not** a measured latency ratio,
benchmark score, or overall coding-quality grade. Do not calculate it from
timings, require a human benchmark, or mix benchmark results into its rationale.
Keep AI benchmarks real and separate. Human benchmark artifacts do not belong in
this repository, and they never determine the approach score.

## Blog handoff

After validated solutions **and completed measurements**, create a post in
`ungerfall-coauthored/ungerfall-coauthored.github.io`. The blog has already
been migrated and bootstrapped in the sibling `../blog/` sandbox; reuse that
checkout, verify its origin, and read its current `AGENTS.md`, `README.md`, and
nearby posts before editing. Preserve existing work. Do not create another
blog fork or use the old `Ungerfall/ungerfall.github.io` site.

The current blog is Jekyll. Follow its current conventions, normally
`_posts/YYYY-12-DD-advent-of-code-YYYY-day-DD.md`, dated on the puzzle's release
day (Day DD is dated December DD, not the day the article was written; Jekyll
skips posts dated after the current UTC date), with
`layout: post`, and a descriptive `title` in YAML front matter. Update the year
for an explicitly requested different season. Update an existing article for
the same day rather than create duplicates. Preserve the site's structure;
do not add a new theme, publishing integration, or deployment configuration.
The migrated site's default/publishing branch is `main`; verify that it has
not changed. Run its existing `bash scripts/test-site.sh` before landing the
article, and check that the new article is generated and linked from the site.

Use exactly these three main sections, in this order:

1. **Problem and approaches**: briefly describe both parts in original words.
   Link the puzzle, without reproducing the full statement or personal input.
   After that short factual description, keep the approach comparison to a
   table only: representations, data structures, selection strategy, and
   time/space complexity for the 2-3 approaches. Define complexity symbols
   within the table. Do not surround it with commentary, rhetorical setup,
   or a repeated prose explanation of its rows.
2. **Humanslop**: one paragraph assessing the user's actual upstream
   **algorithmic approach**, linked at its pinned source URL. Discuss its
   assumptions, suitability for the input domain, algorithmic limitations,
   and tradeoffs against alternative approaches. Support criticism with the
   algorithm, not naming, formatting, cleanliness, API trivia, dictionary
   capacity tuning, or other implementation nitpicks. Do not manufacture
   flaws or insult the author. Separate facts from hypotheses and include
   human timings only if explicitly requested and actually benchmarked fairly.
   Include **Estimated approach score: x/10** using the qualitative contract
   above, not a benchmark formula or a human-timing disclaimer.
3. **AI Solution**: use this exact heading. Identify the implementations as
   AI-authored, explain the recommended implementation and alternatives, and
   include a readable, compilable **C#** code block for the best AI algorithm
   **inside a closed-by-default `<details>`/`<summary>` expander**.
   Show counting, selection, both ranking directions, tie handling, and result
   calculation. Use a `csharp` fence, not pseudocode. Reuse the frozen AI
   implementation with the imports and helpers needed to compile; omit
   unrelated variants. Compile and verify the code extracted from the post
   on representative examples and the supplied input before publishing.
   Do not imply a rewritten illustration has the original implementation's
   measurements.
   Use `markdown="1"` on the Jekyll details block so the code fence renders.
   Keep the expanded-by-default reading path short: an algorithm paragraph,
   one compact AI-only benchmark table, one short takeaway/caveat, and links
   to reviewed AI source and the full report. Move detailed environment,
   complete statistics, commands, and validation history to that report.
   Do not include human implementation, timings, comparisons, score, or
   human-comparison report links in **AI Solution**; human review belongs
   only in **Humanslop**.

Do not include expected answers or personal result values anywhere in the
article, including prose, tables, captions, and command examples. Expected
answers remain internal correctness evidence; keep the solver's verification
contract unchanged. Omit answer-bearing `--expect` arguments from article
commands.

Do not write a placeholder post or present an unperformed upstream review as
complete. Use factual technical prose, not feelings, rhetorical hooks
("the interesting choice", "tempting"), generic praise, or filler. Keep
benchmark interpretation and caveats concise; link detailed environment,
reproduction, and validation evidence instead of turning the post into a
process log. Do not add a conclusion section.

## Review, landing, and publication

Use the coauthor orchestrator's current workflow for each PR opened in an
`ungerfall-coauthored` repository,
including its separate full-capability review/fix/merge subagent and preflight
before pushing. Finish review and merge of the solution PR first; use that
final reviewed source commit in the blog. Then review and land the blog PR.
Do not recursively delegate reviewers or bypass checks and protections.

Treat deployment-triggering pushes and merges as releases. Verify the blog's
actual hosted prerequisites before triggering publication and obey all
publication holds and applicable live-integration gates in `AGENTS.md`.
An unconfigured blog deployment is a blocker, not permission to enable it,
publish upstream, or claim the article is live. A merged post and a live
public website are different outcomes; report them accurately.

Return the answer-file path when requested, the two answers, solution/report locations, the
PR URLs and verified merge commits, and the blog status or exact blocker.
Preparing these instructions alone does not request solving a day, running
benchmarks, writing an article, or enabling hosting.
