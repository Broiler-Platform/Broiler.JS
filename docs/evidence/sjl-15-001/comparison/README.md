# The judged runs, compared (2026-12-23)

The comparisons of the runs of `base/`, `after/` and `controls/`, made after every run here and both test262 runs had finished. **They are the session's readings, and
nothing is declared by them:** the verdicts are written once the owner has answered on the finding below, and part J has not been run.

| Part | Reading under the rule as revised |
|---|---|
| A | **Would be NOT MET, by one row.** 106,058 rows, 37 changed: 36 from fail to pass, each with its class or its record, and one from pass to fail |
| C | Would be MET. 1,374 differences of outcome or message: 683 E, 662 M, 23 C1, 4 T, and the 2 rows the revision of 2026-12-08 admits. 97,516 dump differences, all of the pass column, which the revision of 2026-12-03 admits. The control was reported |
| D | Would be MET. 227 tests at the base and 222 after, all passing. The 11 cases gone are those of the one test the revision of 2026-12-23b admits, and its 11 sources give no difference at either commit |
| E | Would be MET. 34 vectors changed, each from a recorded divergence to a match, and they are all the divergences the semantics area records. The control was reported |
| H | Would be MET. 23 compiles past the bound, all of V000002, which the revision of 2026-12-03 admits. The control was reported |
| I | Would be MET. No finding; both controls were reported |

Parts B, F and G keep the runs at the last model commit: the tree of `Broiler.ECMAScript.Frontend` is `2eabe040` at `159fd811`, at the base and at the after commit.

## The finding: part A's one regression

`test/staging/sm/eval/redeclared-arguments-in-param-expression-eval.js` passes at the base and fails after. The merge is `fa2988368` (Broiler-Platform/Broiler.JS#1158, SJL-15.5's
commits 1 to 3). The test's last line asks that no global `arguments` was made, and one was, with the value `undefined`.

The cause is wider and older than the row. An arrow function at a script's top level that declares a function in its body leaves a global of that function's name:

| Source | Base | After |
|---|---|---|
| `(() => { function foo() {} })(); 'foo' in globalThis` | `true` | `true` |
| `(() => { function arguments() {} })(); 'arguments' in globalThis` | `true` | `true` |
| `((p = 1) => { function arguments() {} })(); 'arguments' in globalThis` | `false` | `true` |

The specification's answer is `false` for each. At the base the name `arguments` alone escaped it, and only where the arrow had parameters. No record named the defect. It needs no
eval, and it is not answer 216a's. `part-a/regression/` has the sources and their answers.

## Files

- `part-a/`: the script's report and log, `listing.tsv` with each row's reading and basis, and the attribution tool's `attribution.tsv`.
- `part-c/`: the acceptance comparison, the reading aid's codes at P and at K, and `classify_c.py`'s output with the codes at P. With the codes at K the unclassified rows are the same two.
- `part-d/differences.tsv`: every test only one commit has. The revised files are in `after/part-d/revised-tests.diff`: `CaptureLayoutTests` gained a theory and changed two comments, and
  `FreeNameScanTests` lost the admitted test with its helpers, gained three tests and changed its heading.
- `part-e/listing.tsv`: each changed vector with its row of the correspondence.

`tools/judged-runs/compare.py E` counted those 34 vectors as "not good", since it did not know the verdict "match (divergence no longer holds)". The tool is unchanged.
