# (xlv) key-form note of commit 3e (seven allow rows; A3_ALLOW set at 3e's gated stage)

Written 2026-12-16 at RB-21 by the source writer. Paper only: check-step-v13.py is not run (never by hand); its
`load_allow` (L574-602) and `prev_judge` (L1000-1018) and run-step-v13.sh L62, L70-71, L177-184, L512 are read as text
(config-v13.sh is not read). One inline `python3 -I -B` run (no script file; cwd `b1/c3e`; at 2026-12-16T14:50:15Z by
the date -u printed before and after it) restated `load_allow`'s form rules over the staged allow file and compared
each data row with 3d's step-d rows, the reference's and the admit list; its output is `b1/c3e/keyform-o3e.txt`.
Nothing is filed here: filing is the gated stage's (fix 12 session item 3).

| Input | sha256 (8) |
|---|---|
| `v13/work/fix12-allow/allow-prev-3e-140a-141a.tsv` (fix 12's staged allow file: 4 comment lines, 7 data rows) | 26912362 |
| `b1/c3d-g/d/rows.tsv` (3d's step-d rows; A3_PREV `b1/c3d-g`, identity label map `ec12c563`) | 52e1205b |
| `ref/d/rows.tsv` (`$REF`'s step-d rows) | 5f04ee36 |
| `v13/scripts/admit-v13.tsv` (B1_LIST_SHA256 `ce7bddb5`; fix 12's six rows L2337-L2342) | 57368f73 |

## The seven rows (all `d`, snippet keys, 3d's form)

| Row | Key | Previous = c3d-g rows.tsv field 2 | Now (node's full output) | Against the reference |
|---|---|---|---|---|
| 1 | `d\|snippet\|s12-function-kinds` | L338 `9a59c784` | `42ca4934` | admit L2337 (140a) |
| 2 | `d\|snippet\|3a-38-param-named-arguments` | L295 `770d06a5` | `a4c247b0` | admit L2338 (140a) |
| 3 | `d\|snippet\|3a-10-arrow-at-program` | L267 `73044121` | `459260f6` | admit L2339 (141a) |
| 4 | `d\|snippet\|3a-21-arrow-param-eval` | L278 `139f8e39` | `8cecb1e0` | admit L2340 (141a) |
| 5 | `d\|snippet\|3a-41-nonsimple-var-arguments` | L298 `62e6d259` | `88af83a2` | admit L2341 (141a) |
| 6 | `d\|snippet\|s12-offset-key` | L339 `5f5ba20a` | `1a08351a` | admit L2342 (141a) |
| 7 | `d\|snippet\|3b-17-bridge-only-alias-global-eval` | L325 `a7787e43` | `f976bca2` | equal to `$REF`'s L325 (ref_ok by equality; no admit row, N-39; 129a's away row L2336 stays, unused) |

`load_allow`'s form holds for each row: five tab-separated fields; step `d`; a step-d key (`d|`); previous and now
different; a design reference; each (step, key, previous) once. Each key and previous answer is byte-equal to 3d's
step-d row, and `prev_judge` under `admitted-and-predicted` matches an allow row by (step, key, previous, now)
exactly, so each row meets its predicted move exactly if 3e prints node's output for that snippet (design 7.3;
`rb20/work/design/predicted-outputs/`). RESULT OK (`keyform-o3e.txt`).

## How the gated stage uses it

- **A3_ALLOW is set** for every gated step of 3e (design 10: "3e is launched with A3_ALLOW set under every option",
  3b-17's row): at 3e's gated stage, before c3e-a, the staged file is copied by `cp -p` to `b1/c3e-g/allow-prev.txt`,
  checked `cmp`-equal (`26912362`), listed in a cont batch with its V13CHECK/HASHCHECK pairs, and `A3_ALLOW` is that
  copy's absolute path (fix 12 session item 3). run-step-v13.sh then HASHCHECKs it (L179), runs `allow-check` (L180)
  and proves it listed in a cont list recorded by the commit's first launch into `b1/c3e-g` (L181-L184; development and
  diag launches do not count); prestart (L68-L76) logs it with its sum.
- **This stage's development checks** (D1 `c3e-dev1` and later) run `snippets-d-82` against fix 12's D1 expected file
  (`b1/c3e/expected-snippets-3e-dev.tsv` `d35b286c`), not against the allow file; the allow file is read only by the
  gated steps' check-step.
- **A predicted move that does not happen** leaves its row unused (an INFO line, not a stop; design 9, the
  feasibility lens); **any unpredicted move** at step d, or any row whose new answer differs from its row's, stops
  (prev_judge's STOP; an allow row after a run is seen is the owner's, (xliv)(11)/(xlv)).
- Steps a, b, c and the three e steps have no row (design 9 predicts each equal to 3d row for row); their no-row
  predictions are checked against v13's key forms by the gated stage's paper check ((xlv) SI-2) before its first
  launch. The B-1 probe `ff2-arrow-destructured` needs no row (`--b1probe-rule manifest`; 140a's B1REF list from 3e,
  fix 12's lib route, whose `b1ref-ext-check 3e` the stage runs after 3e's first commit launch, session item 2).
