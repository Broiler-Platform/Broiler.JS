# CI-11..CI-14 rescan of commit 3e's candidate source (b1/c3e/src) against its diff from o3d, correction-1

Correction-1 (2026-12-16, RB-21, after the pre-build review): this file is `rescan-o3e.md` (`3f8af301`, kept as
written) restated for correction-1's source, whose only change is `ArgumentsChain`'s program-root guard kept at a
root given host argument names (src RS L651-L655) with its comments; the diff is now `b1/c3e/src-vs-o3d-c1.diff`
(`73b942f9`), whose hunks keep the same o3d line ranges. The population cross (section 2) reads only the class
files, which have not changed, so `rescan-o3e-cross.txt` (`7393e2d5`) stands and was not rerun.

Written 2026-12-16 at RB-21 by the source writer, under ruling (lxxiii)(7) ("every 3x paper check rescans all four")
and design-3e 5.4 ("the gated stage's paper check repeats the rescan against the candidate's diff"). Paper only: no
build, no run, no node; the code read is src and o3d's blobs (`b1/c3e/read/o3d`), the diff is
`b1/c3e/src-vs-o3d.diff` (`d86dd98f`); the population cross is one inline `python3 -I -B` run (no script file; cwd
`b1/c3e`; output by tee into `b1/c3e/rescan-o3e-cross.txt`) over the per-input class files the design stages made, read
only: the RB-20 tests reader's and fixer's (`rb20/work/read-tests-and-moves/*-hits.tsv`, `rb20/work/fix/scan/*-hits.tsv`;
design-3e 5.4's definition) and, for the R-3d-1 screen's class ASV, RB-18's (`rb14/work/design/scan-out-r3`,
`rb17/work/read-tests-and-moves/out`, `rb17/work/design/scan-out-3d`; design-3d 5.4's definition). The sum of each file
read is printed in the cross output.

## 1. The four shapes against the changed code (diff hunks by o3d line)

| Shape | Mechanism (o3d) | What 3e's diff does to it |
|---|---|---|
| **CI-11**: `delete arguments` in a holder arrow at program scope or eval code's top level | VisitUnaryExpression L67-80 | One hunk, L65-71: the Kind read at L68 reads the model's (`IsArrowOf`), value-equal (the facts' `IsArrow` is the walk's copy of the same `FunctionNode.IsArrow` the bridge copies; a root scope's function is never an arrow). The `with` and non-deletable answers are unchanged. |
| **CI-12**: a block-level or switch-case non-lexical `function arguments` at Script or global-eval top level | Resolutions L360-372 (the Script list), L605-612 (`ArgumentsChain`'s program-root guard); ModelFacts L626-648 (`programAnnexBAliasNames`, `IsScriptAnnexBAliasName`); VisitProgram L285-300 (the alias bindings) | The list's content is unchanged: `MapAnnexBAlias` (src RS L315-L401) adds every Script `BlockFunctionAlias` name, `arguments` included, as `MapScriptAnnexBAlias` did (src RS L377-L380). VisitProgram now enumerates that list in place of the bridge's (src VP L285-L302; the bridge's Script list and the model's differ only on K1's later-lexical shape, 3b-17's move). As design 3.1 item 1 and decision 21 take it, the guard (o3d L605-608) is deleted for a Script's root, so an arrow's eval-shadow chain forwards to a Script's alias binding of `arguments`; a Script root no longer holds a materialised object (src VI L389-L396). At a root given host argument names, whose object decision 20 keeps, the guard stays (src RS L651-L655, correction-1): o3d's path, no module input. |
| **CI-13**: a holder or SloppyDirectEval-first eval arrow in the parameter expressions of an arrow whose direct eval is in its body only | CreateFunction L356-362 (the eval-shadow boundary); VisitIdentifier L33-156 (`TryResolveEvalShadow`, its name test L40-41); Resolutions L272-300, L442-466 | Unchanged: no CreateFunction hunk lies in L352-362 (its hunks are L100-111, L126-132, L142-152, L199-205, L273-279, L410-418, L427-442, L491-497, L596-612, L632-646, L991-1007, L1089-1098, L1139-1173, L1235-1256), VisitIdentifier's first hunk starts after L157 (the scans), and Resolutions' hunks are L118-123, L126-132, L147-157, L300-374, L572-579, L602-612, L614-620, L657-663, L671-681. The R-3d-1 screen (src MF L539-L543) removes body bindings named like a parameter from single-environment arrows (class ASV), which CI-13's walk could meet: section 2 finds no CI input holding ASV. |
| **CI-14**: a chain ending Partial at an existing arrow eval shadow of `arguments` | Resolutions L586-646 (`ArgumentsChain`), L517-550 (`CheckHolderChain`), L657-669 (`CreateHolderArguments`); VisitBlock L126-130; VisitCallExpression L793-830 | `ArgumentsChain`: the guard's deletion at every root but one given host argument names (CI-12 above; kept there by correction-1) and the Kind read at L617 (value-equal); the guard fired only at a function-less root holding its own `arguments`, which at o3d was a Script's materialised object, a Script `var arguments` or alias (class SVAE: 0 in every population, design 5.4), or a host-argument root's object (no step input is a module); so a chain in a CI-14 input ends where it ended. `CheckHolderChain` unchanged; `CreateHolderArguments` L660 a value-equal Kind read; VisitBlock's hunk is L108-114 (a Kind read) and L126-130 are unchanged; VisitCallExpression L807 a value-equal Kind read in `InheritedArgumentsPlanWithCount`, whose body list for an arrow is now screened by R-3d-1 (ASV: no CI input, section 2). |

## 2. The population cross (rescan-o3e-cross.txt)

**A. Design-3e 5.4's definition** (scan3e.js and scan-fix.js classes), the CI shapes crossed with the classes 3e moves
(BFXA, BFXLL, ARGS, ARGAT, DX3, DX4, DX3F, MAPS, ARGARV, ARGARR, ARGARRN, ARGNULLEV, SVAE):

| Population | CI11 | CI12 | CI13 | CI13A | CI14 | CI and a moving class |
|---|---|---|---|---|---|---|
| snippets-d-82 | 0 | 0 | 0 | 0 | 9 | 1: `3a-38-param-named-arguments` (CI14 with BFXA) |
| b1probes-86 | 0 | 0 | 0 | 0 | 0 | 0 |
| bundle | 0 | 0 | 0 | 0 | 0 | 0 |
| vectors | 0 | 0 | 0 | 0 | 0 | 0 |
| e (three populations) | 0 | 0 | 0 | 0 | 0 | 0 |
| corpus (steps a, b) | 0 | 0 | 0 | 0 | 0 | 0 |
| snippets-3e drafts (29) | 1 | 1 | 0 | 0 | 2 | 2: 3e-10 (CI11 with ARGAT), 3e-20 (CI12 with ARGAT, ARGS) |

These equal design 5.4's figures and its `cross-ci-3e-r2.txt` (snippets-d-82 CI14 9; snippets-3e CI11 1, CI12 1, CI14 2;
one overlap on a gated input, `3a-38`). `3a-38` moves by the entry list (K1, an arrow parameter's block function gets
no alias), not by the chain: admitted and allowed under 140a (fix 12's admit and allow rows), predicted `number`.
3e-10 and 3e-20 are diag drafts (144a), predicted unchanged (design 7.2: `true:true`, `function|function|fa`).

**B. Design-3d 5.4's definition** (RB-18's files), the CI shapes crossed with ASV (the R-3d-1 screen's reach):

| Population | CI inputs (by distinct input) | ASV inputs | CI and ASV |
|---|---|---|---|
| snippets-d-82 | 20 (CI12 2, CI13 1, CI13A 2, CI14 16) | 0 | 0 |
| b1probes-86 | 0 | 1 (`ff2-arrow-destructured`) | 0 |
| bundle | 0 | 0 | 0 |
| vectors | 0 | 0 | 0 |
| e (three populations) | 2 (CI12) | 0 | 0 |
| snippets-3d drafts | 1 (CI14) | 1 (3d-01) | 0 |

No input holds both a CI shape and ASV, as design 3.6 (CI-13 row) states. ASV's one gated input is the probe
`ff2-arrow-destructured`, whose move (`undefined` -> `5`) 140a lists (fix 12's B1REF list from 3e). RB-18's cross
(`b1/c3d/rescan-o3d-cross.txt` `f41f00b9`) printed `ci-inputs 21 {'CI12': 3, ...}` for snippets-d-82 over the same two
files at the same sums (`dc4b6c77`, `4a171918`); counted here by distinct input, the CI12 rows are 2 (`3a-10`, `3a-31`)
and the inputs 20. The difference is in that count, not in the files; it changes no crossing (CI and ASV 0 either way).
Of the CI12 inputs, `3a-10` is one of 3e's listed moves (field 2 `object` -> `undefined`, R-3a-5, 141a) and `3a-31` is
predicted at its 3d answer (design 7.3: 75 of snippets-d-82 unchanged); the two e-eval-neg CI12 tests are predicted
equal row for row (design 9).

## 3. Result

The diff changes CI-12's and CI-14's shared mechanism only where design 3.1 item 1 and decision 21 say (the
program-root guard, with the Script's materialised object gone; kept at a root given host argument names, whose
object stays, correction-1), and CI-11's, CI-13's and CI-14's other sites only by
value-equal Kind reads; CI-13's boundary and name test are untouched (design 3.6: closed for the series as a scan shape,
rescanned at every later 3x paper check). No CI input holds ASV, and the one CI input that holds a class 3e moves
(`3a-38`) moves by the entry list, listed under 140a. Nothing here is a stop, a design deviation or a 15th path; the
pre-build review's finding on observation O-1 (a host-argument root's object and the chain) is fixed by
correction-1 (`design-check-o3e-c1.md` section 9).
