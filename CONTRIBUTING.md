# Contributing to Broiler.JS

Thank you for considering contributing to Broiler.JS! This document explains
how to run the repository's conformance workflow and the same checks locally.

## CI workflow — test262

The repository uses a unified `test262` workflow
(`.github/workflows/test262.yml`). It is intentionally started manually from
GitHub Actions; it does not run automatically for pull requests or pushes.

A dispatch can select the entire supported script-host suite, one assembly,
semicolon-separated path/glob subsets, Test262 feature metadata, one shard, or
the saved failures. Timeout, memory, worker, shuffle, negative-test, and
fragile-first controls are also exposed by the dispatch form. By default each
eligible test runs twice: once unchanged and once through the workflow's
lockfile-pinned Terser using the `test262-safe-mangle-v2` syntax-minification and
identifier-mangling profile (compression is disabled, and an identifier the test itself
quotes is held back from mangling so a name the test asserts still exists).
Select `minifier: closure` to run the second variant through the lockfile-pinned Google
Closure Compiler instead, at `ADVANCED_OPTIMIZATIONS` against the ES2026 standard — that
profile also renames properties and removes code it proves unreachable, so expect many
more cases to be attributed to the transformation rather than to the engine, and expect a
markedly longer run. Before its first compile the runner asks the engine to list its own
globals and hands them to Closure as externs, so ADVANCED does not rename the host API out
of the program it is compiling. Select `minifier: none` for an original-only diagnostic
run. Only the default Terser profile may rewrite the canonical failure manifest; the other
two are reported but cannot.

For an untargeted run, the workflow can follow a two-phase approach:

1. **Rerun previously failed paths** — paths recorded in
   `scripts/compliance/test262-failures.txt` are executed first.
2. **Run the selected suite** — proceeds only when the saved failures pass.
3. **Retry abnormal shards** — a shard that produces no conclusive report is
   rerun once; ordinary test failures are not retried.
4. **Merge and report** — retry-aware JSON and Markdown artifacts are produced,
   with separate common-failure, highest-impact, and timeout reports.
5. **Persist failures** — only conclusively executed paths are refreshed in the
   tracked failure list, so a subset, single shard, or infrastructure failure
   cannot erase out-of-scope entries. Persistence is serialized and skipped if
   the branch contains source changes newer than the tested commit.
6. **Set the verdict** — a terminal job passes only when the requested full
   phase ran and its authoritative latest-attempt merge is completely green.

### A run that only measures — test262 evidence

`.github/workflows/test262-evidence.yml` runs the whole pinned suite and writes
nothing: no issue, no commit, no change to the failure list. Use it to compare
two commits, as the shared libraries programme's evidence bundles do. Its token
can only read the repository and the Actions artifacts. It runs no saved-failure
preflight, so the known failures cannot stop the full run, and it succeeds when
the run is complete, whatever the tests' verdicts.

It runs eight shards in parallel through the same shard action as `test262`, in
the bundles' configuration: every script-host-verifiable path, original plus
pinned Terser, 30 s per test, no memory cap, four workers per shard. Every shard
must run the same shell, checked by the hashes of its binaries. Every timed-out
path runs again alone with one worker. Given `base_run_id` (an earlier evidence
run) or `base_results` (a committed merged report), it compares the two runs
path by path with `scripts/compliance/compare_test262_paths.py` and reports the
comparison's verdict without enforcing it. `commit` tests a commit other than
the dispatched ref's head. Everything is in the artifact `test262-evidence`:
the merged report, the shards' logs and statuses, the shell's hashes, the
re-run, the comparison and `run.txt`, which records what was run.

## Assembly manifest

The mapping from assembly names to test262 path prefixes lives in
`scripts/compliance/test262-assemblies.json`.  When adding a new assembly or
changing responsibilities, update this file and the workflow's assembly input.

## The shared libraries

`Broiler.ECMAScript/` is a git submodule, the repository
[Broiler.ECMAScript](https://github.com/Broiler-Platform/Broiler.ECMAScript): the shared libraries, their data and the
conformance vectors. Fetch it with `git submodule update --init --recursive`. A change to them is merged there first; a
pull request here then moves the submodule to the merged commit, with the engine's side of the change:

```bash
git -C Broiler.ECMAScript fetch origin
git -C Broiler.ECMAScript checkout <merged commit>
git add Broiler.ECMAScript
```

Their packages' version, `Broiler.ECMAScript/Broiler.ECMAScript/Directory.Build.props` at that commit, is what this engine's
packages depend on, so the libraries are published before the engine is.

## Running tests locally

```bash
# Full .NET test suite
dotnet test Broiler.JS.slnx

# test262 for a single assembly (e.g. parser)
python scripts/compliance/list_test262_assemblies.py \
  --manifest scripts/compliance/test262-assemblies.json \
  --paths-for parser --output /tmp/parser-paths.txt

python scripts/compliance/run_test262.py \
  --suite-root <path-to-test262> \
  --broiler-dll <path-to-BroilerJS.dll> \
  --path-file /tmp/parser-paths.txt \
  --shard-count 1 --shard-index 0
```
