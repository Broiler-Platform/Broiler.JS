# The judged runs of bundle SJL-15-001's rule: what is run, how, and where it goes

Written 2026-12-23, before any judged run. The rule is [`decision-rule.md`](decision-rule.md) as revised last by
[`decision-rule-revised-2026-12-23b.md`](decision-rule-revised-2026-12-23b.md); where this file and the rule differ, the rule holds. The plan, with the
owner's answers, is Broiler.VM's `docs/javascript-shared-libraries/milestones/sjl-15-judged-runs-plan.md`.

| | Commit |
|---|---|
| Base | `18345e2b1dfc08a4d6ed91c8bd1c130a15fc783d` |
| After, first | `eaf3b12e60d3f448b0d7e8e9d8a41a59abf26ee2` |
| After, second | `2e1c8ea9c66755170876636c436607248f0029fb`, the merge of Broiler-Platform/Broiler.JS#1242 from `claude/sjl-15-arrow-function-global` *(id written before the first run at it)* |

**What every run keeps to.** It starts only after the change that files this page is merged. Every run is finished before any finding is acted on (the owner's
answer to Q-R-3). Each finished run is committed and pushed before the next begins, unchanged, with its digests. A run that breaks off is kept, named as
broken off, and taken again whole.

## The second after commit (noted 2026-12-23, after the first runs)

The first runs gave part A one regression, and [`decision-rule-revised-2026-12-23c.md`](decision-rule-revised-2026-12-23c.md) names a new after commit that holds its fix. Every
after run and every control is taken again as this page says, with these changes:

- `AFTER=<the second after commit>` is set for `run.sh`, and the test262 run's `commit` input is that commit;
- the runs go to `after-2/` and `controls-2/`, and the comparison to `comparison-2/`. The base's runs are compared as they stand;
- `attribute.py` takes `--after <the second after commit>`;
- part J's collector takes `--after-commit <the second after commit>`.

## Parts that are not run again

Parts B, F and G are judged at the model commits, the last of them `159fd811`, and their runs are in [`part-b-159fd811/`](part-b-159fd811/README.md),
[`library-runs-159fd811/`](library-runs-159fd811/README.md) and the folders of the merges before. The tree of `Broiler.ECMAScript/Broiler.ECMAScript.Frontend/` is the same
at `159fd811`, at the base and at the after commit, so `159fd811` is still the last model commit before the base. This is checked once more, and written down,
when the parts are read:

```sh
for c in 159fd811 18345e2b eaf3b12e; do git rev-parse $c:Broiler.ECMAScript/Broiler.ECMAScript.Frontend; done
```

## Part A, on GitHub

Two runs of `.github/workflows/test262-evidence.yml`, dispatched on `main` with the commit to test as an input. The workflow, `.github/actions/` and
`scripts/compliance/` are the same files at both commits and must be so at the dispatched head of `main`, which is checked first:

```sh
for c in 18345e2b eaf3b12e origin/main; do git rev-parse $c:.github/workflows/test262-evidence.yml $c:.github/actions $c:scripts/compliance; done
```

```sh
gh api -X POST repos/Broiler-Platform/Broiler.JS/actions/workflows/test262-evidence.yml/dispatches --input - <<'JSON'
{"ref": "main", "inputs": {"commit": "18345e2b1dfc08a4d6ed91c8bd1c130a15fc783d", "suite_ref": "ccaac100ff49d81e9ff47a75ff4c60e0bd3f262e",
 "max_workers": "4", "test_timeout_seconds": "30", "rerun_timeouts": "true", "time_zone": "", "include_negative": "true"}}
JSON
```

The after run is the same with `eaf3b12e60d3f448b0d7e8e9d8a41a59abf26ee2`. The rule names the runs by the commit tested. That `run.txt` names `main` as the
dispatched ref is no departure: the workflow builds and tests the input's commit alone.

Each artifact goes unchanged to `base/part-a/` and `after/part-a/`, with the zip's digest. The comparison:

```sh
python3 scripts/compliance/compare_test262_paths.py --base <base results> --after <after results> --base-rerun <base re-run> \
    --after-rerun <after re-run> --classifications classifications.json --output comparison.json
```

That script knows no class T, and no difference by a merge. So its first run is made with no classification file and lists every change. The classes are then
read by hand from that list, and its exit code decides nothing.

## Parts C, D, E, H and I, here

[`tools/judged-runs/run.sh`](tools/judged-runs/run.sh)` <part> <base|after|control> <folder>` takes a `git archive` of the commit, builds it in Release and runs the part with
`TZ=UTC` and no `LANG`. One run at a time, in this order:

| Runs | Folders | Read by |
|---|---|---|
| I control, I after | `controls/part-i`, `after/part-i` | The search's own kinds; no `FINDING` |
| C base, with its control; C after | `base/part-c`, `after/part-c` | `compare_parse_corpus.py acceptance`, then `tools/part-c/` with its reading aid, built outside the repository |
| D base, D after | `base/part-d`, `after/part-d` | `tools/judged-runs/compare.py D`; `revised-tests.diff` by eye; `tools/part-d/`'s log |
| E control, E base, E after | `controls/part-e`, `base/part-e`, `after/part-e` | `tools/judged-runs/compare.py E`, with the control's folder |
| H control, H after | `controls/part-h`, `after/part-h` | `findings.tsv` of both sessions: some in the control, none after but what the revision of 2026-12-03 admits of V000002 |

The edits of the controls are in [`controls-edits/`](controls-edits/README.md). Each is made in a copy that is deleted after its run, and every other run starts from an archive of its
own, so nothing has to be put back. The control of H shows where a seed holds a generator.

Part C's reading by class takes the base commit's correction tables, as its script says:

```sh
python3 tools/part-c/classify_c.py <archive of the base commit> <manifest> <base c> <after c> <base d1> <after d1> <out> --codes <the reading aid's output> \
    --rev-pass-absent decision-rule-revised-2026-12-03.md fc6eb39f1c15592de6df5cb52bcf215813e23ed882c01ffafc9fd88f141d1d33 --acceptance <acceptance.json>
```

## Which merge made a difference

Most changes will be in no class of the tables: SJL-15.5 took fixes by row, and 19 other merges stand between the commits. Items 4 and 5 of the revision of 2026-12-23
read them, and [`tools/attribute/attribute.py`](tools/attribute/attribute.py) finds the merge, for parts A and C:

```sh
python3 -I tools/attribute/attribute.py --kind test262 --rows rows.tsv --test262 <suite> --work <scratch> --out attribution.tsv --terser-module <terser>
```

It was tried before this was filed, and not on a part's population: on six scripts of its own, where it named the merges of commits 5e, 8c and 11a; on two of
them after terser; and on input J000072, whose change the revision of 2026-12-08 names, where it named the merge of commits 1 to 3. It sees a row whose
answer differs at the two ends. An answer that was lost and came back between them is no difference between the commits, and is not looked for.

A difference is then read so:

| Difference | Reading |
|---|---|
| A row of the correction tables or of a dated revision explains it | Its class |
| Toward the pinned text's answer, by a merge of the revision's second table, or by a move this bundle's README records for its commit | Listed, with the merge and the changelog entry |
| Toward it, and nothing names it | A finding, to the owner by row |
| Away from it | A regression |

Parts D and E have few enough differences to be read by hand.

## Part J, on the lane

The owner's runs, on `win-x64-r7-5800x`, by the protocol in this bundle's [`README.md`](README.md) ("Part J's protocol, filed before any part J run"):

```sh
python -X utf8 docs/evidence/sjl-15-001/collect-part-j.py --lane win-x64-r7-5800x --base-tree <base> --after-tree <after> --after-commit <the second after commit> --octane <octane> --out docs/evidence/sjl-15-001
```

The protocol does not name the column it reads. It is `endToEndMs` (the session's reading, filed before any part J run): the rule's quantity is "the time from
source text to the compiled delegate", and that is the one column that times a whole compile.
