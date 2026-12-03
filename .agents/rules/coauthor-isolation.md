# Coauthor upstream isolation

This repository is GenAI-owned work under `ungerfall-coauthored`. It is a standalone repository, not a GitHub fork. The upstream account **`Ungerfall` must never receive AI-driven git changes**, and its human-written solutions must never enter this repository.

## Forbidden

- Opening pull requests into `Ungerfall/*`
- `git push` to any remote URL containing `github.com/Ungerfall/`
- Adding any `Ungerfall/*` repository as a remote (fetch or push), or forking, cloning, subtree-merging, vendoring, or copying its content into this repository, its history, or its sandbox
- `gh pr create` with base repo `Ungerfall/*`
- Opening the human implementation of a day at any time other than while composing that day's article (see `AGENTS.md`)

## Allowed

- Reading the single upstream file needed for an article through read-only GitHub access (API or web) at a pinned commit, only while composing that article
- Push branches to `ungerfall-coauthored/<this-repository>`
- Commits on branches named `coauthor/*`

Human promotion to `Ungerfall` is manual and outside this pipeline.
