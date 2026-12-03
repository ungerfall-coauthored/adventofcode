# AGENTS.md

GenAI sandbox repository (a standalone repository, not a GitHub fork). Read [.agents/rules/coauthor-isolation.md](.agents/rules/coauthor-isolation.md) first (upstream isolation: never PR or push to `Ungerfall/*`).

## Repository

AI-authored Advent of Code solutions. The human-written solutions live only in
the read-only `Ungerfall/adventofcode` upstream. This repository deliberately
contains none of them, so they cannot influence the AI work: never fork, clone,
fetch, subtree, copy, vendor, or port upstream content into this repository, its
git history, or its sandbox, and never add an `Ungerfall/*` remote.

## Layout

- Put AI implementations, tests, and benchmarks under
  `2026/coauthored/DayDD/` (for another year, `<year>/coauthored/DayDD/`).
- The blog is `ungerfall-coauthored/ungerfall-coauthored.github.io`,
  checked out in the sibling `../blog/` sandbox. Reuse it; do not post to the
  old `Ungerfall/ungerfall.github.io` site.

## Human solutions

Read the human implementation only while composing the article: after the AI
work is frozen and its solution PR is merged, fetch the single upstream file for
that day (normally `<year>/day<day>.cs`) through read-only GitHub access at a
pinned commit, use it only for the article's Humanslop review, and never write
it, a copy, or a port of it into this repository.

## Daily task

When the user supplies a day, input-file path, and either expected answers or
an output-file path, follow
[the aoc-day skill](.agents/skills/aoc-day/SKILL.md) in full. Default year: 2026.

Example task message (not a shell command):

```text
day=3 input=/home/user/aoc/2026/day03.txt output=/home/user/aoc/2026/day03.answers.txt
```

The output path is a **destination**, not an expected-answer fixture. Write the
part 1 answer and part 2 answer there, one per line, with no labels or timings.
Alternatively, accept the two expected answers directly in the request, verify
the computed answers against them, and report them without requiring an output
path. Do not ask for an output path when expected answers were supplied.
Produce 2-3 genuinely different, high-performance modern C# solutions per part,
verify correctness, benchmark them with **BenchmarkDotNet**, and then create a
post in the migrated blog. Do not invent benchmark results or an upstream review.

Implement, verify, optimize, and benchmark the AI solutions from the puzzle
statement and supplied input **before reading the human implementation**.
Do not inspect upstream code, copies of it, human benchmark adapters, or prior
human reviews during this phase. Freeze the AI work in a recorded commit
before opening human code for the article's review. If human code is already
in context, use a fresh implementation context without it; never claim prior
work was independent retroactively.

The post has exactly three main sections:

1. **Problem and approaches**: a short factual problem description and an
   approach-comparison table focused on data structures and complexity.
   Keep the comparison table-only, without introductory or follow-up commentary.
2. **Humanslop**: one paragraph assessing the actual upstream algorithm,
   its assumptions, suitability, and tradeoffs, linked at the reviewed commit.
   Criticize the approach, not code style, cleanliness, or implementation trivia.
   Include an **Estimated approach score: x/10**, justified by algorithmic
   suitability and time/space tradeoffs, with the best AI approach as 10/10.
   This is a qualitative estimate, not a benchmark-derived latency score.
3. **AI Solution**: only the AI algorithm, a compact AI-only benchmark summary,
   and a short takeaway. Put readable, compilable best-AI **C#**, not
   pseudocode, inside a closed-by-default `<details>`/`<summary>` expander.
   Use a `csharp` code fence and include needed imports/helpers; compile and
   verify the displayed code before publishing. Keep human code,
   timings, comparisons, and scores out of this section.

Do not publish expected answers or personal result values in the article,
including command examples. Keep verification in the solution workflow.
Use factual technical prose: no feelings, rhetorical hooks, generic praise,
or filler such as "the interesting choice".
Write for a human reader: link full benchmark reports, environment details,
and reproduction commands instead of copying them into the post.

No day has been requested merely by preparing these instructions. Do not solve
an arbitrary day or publish a placeholder article.

## Commands

For each daily task, create or reuse an isolated SDK-style solution and record
its exact restore, build, test, formatting, run, and BenchmarkDotNet commands.
Use Release builds for measurements. Do not build every historical project or
reuse the legacy 2022 .NET 6 benchmark dependencies for new work.

## Workflow

- Work on branch `coauthor/<short-task-slug>`.
- Push only to `ungerfall-coauthored` remotes.
- Do not open PRs to upstream `Ungerfall`.

## Validation and release gates

- Before pushing, opening a PR, or merging external-service behavior changes,
  run automated, non-interactive live integration tests against the intended
  service through the actual application client, including serialization,
  authentication, response parsing, and the configured timeout. Tests must not
  require a person to send messages, press buttons, or approve prompts.
- A dedicated test account or deployment may be used when it exercises the
  same service contract and changed application path. Do not require production
  credentials or production test messages solely because the test account is
  separate. Accept a user's direct confirmation of their external registration
  or setup as evidence of that prerequisite; do not demand credentials solely
  to reconfirm it.
- Offline tests, mocks, green CI that excludes integration tests, and skipped
  tests are not substitutes. Missing credentials, provisioning, configuration,
  or service access block publication: keep work local and report the blocker.
  Do not substitute human-interactive tests; never request secret values in chat.
- Record commands, executed/passed counts, and the tested commit or exact local
  diff. Reviewers must verify evidence for the final integration code and
  require affected tests to be rerun after behavior/configuration changes.
- Treat deployment-triggering pushes/merges as releases; verify the hosted
  settings and prerequisites required by the change, not just local settings.
  Existing deployment and health checks may provide that evidence; do not
  request unrelated settings or secrets. A user publication/deployment hold
  blocks pushes, merges, release workflow runs, and re-enabling automatic
  deployment until explicit release approval. Passing tests or receiving
  credentials is not approval.
