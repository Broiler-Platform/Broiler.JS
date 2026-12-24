# The judged runs at the second after commit, compared (2026-12-24)

The base's runs (`18345e2b`, in `base/`) against the runs at `2e1c8ea9c66755170876636c436607248f0029fb` (in `after-2/`, with `controls-2/`), under the rule as revised last by
[`decision-rule-revised-2026-12-23c.md`](../decision-rule-revised-2026-12-23c.md), which was written after the first runs were seen. The readings are the session's.

| Part | Reading |
|---|---|
| A | **MET.** 106,058 rows, 36 changed, all from fail to pass, each listed in `part-a/listing.tsv`: 6 in C1, 28 by a listed merge (item 4), 2 by a recorded move (item 5). No regression. Both runs are complete, with one suite and one zone record |
| C | **MET.** 1,374 differences of outcome or message: 683 E, 662 M, 23 C1, 4 T, and the 2 rows the revision of 2026-12-08 admits. 97,516 dump differences, all admitted by the revision of 2026-12-03. The base's control was reported |
| D | **MET.** 227 tests at the base and 222 after, all passing. The 11 cases gone are the admitted test's, and its 11 sources give no difference |
| E | **MET.** 34 vectors changed, each from a recorded divergence to a match. The control was reported |
| H | **MET.** 22 compiles past the bound, all of V000002, which the revision of 2026-12-03 admits; `after-2/part-h/first/findings.tsv` lists each. The control was reported |
| I | **MET.** No finding. Both controls were reported |
| J | Not run. Its arms are `18345e2b` and `2e1c8ea9` |

Parts B, F and G keep the runs at the last model commit. The tree of `Broiler.ECMAScript.Frontend` is `2eabe040` at `159fd811`, at the base and at this after commit.

**Against the first runs** ([`../comparison/`](../comparison/README.md)). Part A's one regression is gone, and the other 36 rows are the same. Part C's rows and part E's report are the
same, byte for byte but for their headers. Part D's list is the same, and part I's search has the same hits at moved lines. Part H has 22 compiles past the bound where the first had 23.

**The merges** in `part-a/listing.tsv` are those the attribution tool found in the first comparison, `../comparison/part-a/attribution.tsv`. It was not run again: the rows are the same, and every merge
stands before the first after commit.

**The changelog.** The rule asks that a C1 row stand in the changelog, and those of SJL-15.5's commits 1 to 3 and 6 did not. The entry "Early errors and variables from the shared semantic model" was
written on 2026-12-24, after the runs, with this record. It changes no code.

**Files.** As in the first comparison. `part-c/`'s codes are the first comparison's, since the after rows are the same. `part-e/listing.tsv` is the first comparison's too.
