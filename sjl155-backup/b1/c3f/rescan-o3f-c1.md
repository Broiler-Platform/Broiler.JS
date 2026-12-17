# CI-11..CI-14 rescan of commit 3f's remade source c1 (b1/c3f/src-c1) against its diff from o3e

Written 2026-12-17 at RB-26 by the addendum writer and source remaker, under ruling (lxxiii)(7) ("every 3x paper check
rescans all four"), design-3f 5.4 and answer 152a ("the remade source needs ... the source checks redone (design
check, comment rule, rescan)"). Paper only: no build, no run, no node; the code read is src-c1 and o3e's blobs
(`b1/c3f/read/o3e`, each `git hash-object --no-filters` equal to o3e's blob), the diff is `b1/c3f/src-c1-vs-o3e.diff`
(`bfa41263`, 536 lines, +230/-41 counted as RB-25 counted `src-vs-o3e.diff`'s +226/-39: every `+`/`-` line but the
file headers). Abbreviations as `design-check-o3f-c1.md`.

## 1. The four shapes against the changed code

The remake changes two places only (`b1/c3f/src-c1-vs-src.diff`, `8491d780`, 36 lines): VD's declarator arm (src-c1
L85-L94: the comment and `else if (d.Init is not AstClassExpression)`) and one comment sentence in VA's lexical `=`
arm (src-c1 L248-L249). src-c1's hunks against o3e (o3e lines) are RB-25's, with VD's second hunk two lines longer
(o3e L77-L84 -> src-c1 L82-L97): VA L190-L195, L198-L210, L218-L246, L279-L291, L311-L316, L376-L383, L393-L400,
L423-L435, L536-L542, L547-L559, L565-L571, L574-L580; VO L53-L64, L80-L86, L224-L231, L271-L278, L368-L375,
L416-L423; FC L104-L109, L231-L236; VD L57-L67, L77-L84; MF L2-L7, L238-L249, L299-L304, L349-L355, L392-L403,
L406-L411, L728-L733. No other file.

| Shape | Mechanism (o3e) | What src-c1's diff does to it |
|---|---|---|
| **CI-11** `delete arguments` in a holder arrow at program scope or eval code's top level | VisitUnaryExpression L67-L80 | not touched (not a declared file) |
| **CI-12** a block-level or switch-case non-lexical `function arguments` at Script or global-eval top level | Resolutions L626-L700; MF L685-L697; VisitProgram | not touched: no MF hunk between o3e L412 and L727; Resolutions and VisitProgram not declared |
| **CI-13** a holder or SloppyDirectEval-first eval arrow in an arrow's parameters, its direct eval in the body only | CreateFunction L357-L363; VisitIdentifier L33ff | untouched (neither declared); the eval shadow's write (`ShadowAssign`, src-c1 VA L405-L466, as src) gets a value wrapper only where the model passes a name; the route test unchanged (src-c1 VA L213) |
| **CI-14** a chain ending Partial at an existing arrow eval shadow of `arguments` | `ArgumentsChain`; VisitBlock L43; VisitCallExpression L793 | not touched; the arguments route's write (src-c1 VA L205-L208) passes the model's name, the route test unchanged |

The remake's own change reads no CI mechanism: it tests the declarator's initializer node type only.

## 2. The population cross (`rb26/work/rescan-o3f-c1-cross.txt`)

Design 5.4's own script `rb24/work/design/cross_ci_3f.py` (`3ede25bf`, frozen, run read only at
2026-12-17T07:26:24Z: `python3 -I -B` with cwd `rb26/work`, args `rb20/work/read-tests-and-moves` and
`rb20/work/fix/scan`, stdout by `2>&1 | tee`): the output `e0bc9d8a` (6 lines) is byte-equal (cmp, no output) to the
design's `rb24/work/design/scan-out/cross-ci-3f.txt` and to RB-25's `b1/c3f/rescan-o3f-cross.txt`; nothing under
`rb24` is newer than `src-sums-o3f-c1.txt` after the run (find: 0).

| Population | CI11 | CI12 | CI13 | CI13A | CI14 | 3f reach inputs | Overlap |
|---|---|---|---|---|---|---|---|
| snippets-d-82 | 0 | 0 | 0 | 0 | 9 | 1 (`3b-15-outer-with-function-eval-arguments`, WITH_VAR) | 0 |
| b1probes-86 | 0 | 0 | 0 | 0 | 0 | 1 (`rs2-arrow-param-eval-arguments`, EVI_VAR) | 0 |
| bundle | 0 | 0 | 0 | 0 | 0 | 3 (V039-NE1, V041-NE1, V042-NE1) | 0 |
| vectors | 0 | 0 | 0 | 0 | 0 | 4 (`ne1/0019`-`0021`, `syntax/lexical/asi/0005`; EVDG, the new L8 form) | 0 |
| e (three populations) | 0 | 0 | 0 | 0 | 0 | 0 | 0 |

Overlap total 0, as design 5.4 and RB-25's rescan. The EVDG class (scan3f.js L18-L19: a `var` declarator or logical
assignment of an anonymous definition at the top level of a direct eval's code whose call is outside every function)
is exactly the addendum's new line L8's form; its 4 vector inputs are named at o3e and at 3f alike (addendum A.2), so
L8's gated answer reach is 0. STATICNAME (the only class the remake moves back to o3e's behaviour) is 0 on every gated
population (design 3.9 A1 row). The remake adds no reach and removes none of the gated rows.
