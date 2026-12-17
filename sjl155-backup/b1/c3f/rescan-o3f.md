# CI-11..CI-14 rescan of commit 3f's candidate source (b1/c3f/src) against its diff from o3e

Written 2026-12-17 at RB-25 by the source writer, under ruling (lxxiii)(7) ("every 3x paper check rescans all four")
and design-3f 5.4 ("the gated stage's paper check repeats the rescan against the candidate's diff"). Paper only: no
build, no run, no node; the code read is src and o3e's blobs (`b1/c3f/read/o3e`), the diff is `b1/c3f/src-vs-o3e.diff`
(`55f899ec`, 532 lines, +226/-39). The population cross (section 2) is design 5.4's own script,
`rb24/work/design/cross_ci_3f.py` (`3ede25bf`, in the rb24 MANIFEST, frozen, run read only: `python3 -I -B` with cwd
`b1/c3f/work`, stdout only, by tee into `b1/c3f/rescan-o3f-cross.txt`), over the RB-20 tests reader's and fixer's
per-input class files (`rb20/work/read-tests-and-moves/out-*-hits.tsv`, `rb20/work/fix/scan/*-fix-hits.tsv`;
design-3e 5.4's CI definition) and the RB-24 designer's 3f reach files (`rb24/work/design/scan-out/*-hits.tsv`); the
sum of each file read is printed in the output. Abbreviations as `design-check-o3f.md`.

## 1. The four shapes against the changed code (diff hunks by o3e line)

The diff's hunks (o3e lines): VA L190-L195, L198-L210, L218-L246, L279-L291, L311-L316, L376-L383, L393-L400,
L423-L435, L536-L542, L547-L559, L565-L571, L574-L580; VO L53-L64, L80-L86, L224-L231, L271-L278, L368-L375,
L416-L423; FC L104-L109, L231-L236; VD L57-L67, L77-L84; MF L2-L7, L238-L249, L299-L304, L349-L355, L392-L403,
L406-L411, L728-L733. No other file.

| Shape | Mechanism (o3e) | What 3f's diff does to it |
|---|---|---|
| **CI-11**: `delete arguments` in a holder arrow at program scope or eval code's top level | VisitUnaryExpression L67-L80 | not touched (not a declared file) |
| **CI-12**: a block-level or switch-case non-lexical `function arguments` at Script or global-eval top level | Resolutions L626-L700; MF L685-L697 (`IsScriptAnnexBAliasName`, the Script's alias list); VisitProgram | not touched: no hunk in MF L685-L697 (no MF hunk between o3e L412 and L727); Resolutions and VisitProgram are not declared |
| **CI-13**: a holder or SloppyDirectEval-first eval arrow in the parameter expressions of an arrow whose direct eval is in its body only | CreateFunction L357-L363 (the eval-shadow boundary); VisitIdentifier L33ff (`TryResolveEvalShadow`) | the boundary and the name test are untouched (neither file declared); the eval shadow's write (`ShadowAssign`, VA o3e L380-L448) gets a value wrapper only where the model passes a name (src VA L421-L426, L455-L466); the route test at VA o3e L206 is unchanged (src L213) |
| **CI-14**: a chain ending Partial at an existing arrow eval shadow of `arguments` | `ArgumentsChain` (Resolutions); VisitBlock L43; VisitCallExpression L793 | not touched (none declared); the arguments route's write (VA o3e L198-L201 -> `ShadowAssign`, src L205-L208) passes the model's name in place of the suppress flag, the route test unchanged |

## 2. The population cross (rescan-o3f-cross.txt)

The output is byte-equal to the design's `rb24/work/design/scan-out/cross-ci-3f.txt` (cmp, 0 bytes differ), the
inputs read at the same sums:

| Population | CI11 | CI12 | CI13 | CI13A | CI14 | 3f reach inputs | Overlap |
|---|---|---|---|---|---|---|---|
| snippets-d-82 | 0 | 0 | 0 | 0 | 9 | 1 (`3b-15-outer-with-function-eval-arguments`, WITH_VAR) | 0 |
| b1probes-86 | 0 | 0 | 0 | 0 | 0 | 1 (`rs2-arrow-param-eval-arguments`, EVI_VAR) | 0 |
| bundle | 0 | 0 | 0 | 0 | 0 | 3 (V039-NE1, V041-NE1, V042-NE1) | 0 |
| vectors | 0 | 0 | 0 | 0 | 0 | 4 (`ne1/0019`-`0021`, `syntax/lexical/asi/0005`; Script-level direct eval) | 0 |
| e (three populations) | 0 | 0 | 0 | 0 | 0 | 0 | 0 |

Overlap total 0, as design 5.4. The review's classes of design 3.9 (FORCONST, FORHEAD, STATICNAME, the scalar-local
classes, a direct eval in a function: `work/fix/evfn-superset.txt` `cccb3f4a` and the review scans design 7.3 cites)
reach no name-reading gated input and are not CI classes; the source adds no site beyond 3.9's lines (design-check
section 7), so they stand as the design read them.

## 3. Result

3f's diff touches none of CI-11's, CI-12's or CI-14's mechanisms and neither of CI-13's boundary and name test; on the
eval-shadow and arguments-route write paths it changes only the written value, by the model's name where one is
passed (design 5.2, 5.4). The population cross equals the design's: no input holds both a CI shape and a 3f reach class.
Nothing here is a stop, a design deviation or a 6th path.
