# Q-155-101, filled at RB-16 (commit 3c's step c stopped on the timing test alone; fail-then-pass form)

Filled by the RB-16 implementer from the held draft `b1/c3c/q-155-101-draft.md` (15b14399; design-3c.md a7e2a1fa
section 12's Q-155-101 block, its words kept). Only the placeholders are replaced, each by its value as the named file
prints it. The session asks it; nothing is decided here. Its write time is recorded by stat in
`b1/notes/RB-16-actions.log`.

## Trigger (as the draft names it), met

- Step c of commit 3c (label `c3c-c`, out `b1/c3c-g/c`) stopped on the timing test alone:
  `SUMMARY c stop=2 note=0 rows=7552 rc=10` (`b1/c3c-g/c/check-step.txt`), both STOP lines the key
  `c|Broiler.JavaScript.Compiler.Tests|Broiler.JavaScript.Compiler.Tests.DeclarationDenseSourceTests.ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount`
  (against `$REF` and against the previous commit `b1/c3b-r`); run-step.log `step c: timing-only`.
- The STEPC line: `STEPC fail-then-pass first=9.4 (2956/315) rerun=passed (00:00:11.2530000) outside 90a's scope
  (commit 3c): the 35c/73a stop` (`b1/c3c-g/c/check-step.txt`, `c/STEPC.txt` reads `stop`). Form: fail-then-pass.

## Placeholder values

| Placeholder | Value | From |
|---|---|---|
| `<ratio>` | 9.4 | the STEPC line `first=9.4`; `c/timing.txt` `ratio=9.4` |
| `<wide>`, `<base>` | 2956, 315 | the STEPC line `(2956/315)`; `c/timing.txt` `times wide=2000 wideMs=2956 baselineMs=315 baseline=500 ratio=9.4` |
| `<duration>` | 00:00:11.2530000 | `c-35c/timing.txt` `timing ... outcome=Passed duration=00:00:11.2530000` |
| `<ratio2>`, `<wide2>`, `<base2>` | not used (the rerun passed; `c-35c/timing.txt`: `times: a pass prints no times or ratio`) | |
| `<steps-before>` | a `SUMMARY a stop=0 note=1374 rows=213926 rc=0`; b `SUMMARY b stop=0 note=700 rows=107196 rc=0` (tests.rc rc=0 x4) | `b1/c3c-g/a/check-step.txt`, `b1/c3c-g/b/check-step.txt` |

Other facts the text states, re-read at the fill:

- First taking: `outcome=Failed duration=00:00:15.5980000` (`c/timing.txt`); the rerun: `SUMMARY c-35c stop=0 note=0
  rows=7552 rc=0` (`c-35c/check-step.txt`), its rows cmp-equal to `$REF/c` and `b1/c3b-r/c` (94df923a).
- "Every other step-c test passed as at 3b": `c/rows.tsv` differs from `b1/c3b-r/c/rows.tsv` in line 412 only (the
  timing key); Parser.Tests rc=0, Integration.Tests rc=0; WARNINGS c new=0.
- "History: 2 of 8 redo takings failed once and passed (8.1x, 8.3x)": re-counted from the redo commit folders' step-c
  files before this taking: c1-taking1-111a (Failed, ratio=8.1, then passed), c1, c1a, c2r, c3a (Passed), c3a-r
  (Failed, ratio=8.3, then passed), c3b-g, c3b-r (Passed). Unchanged; this 3c taking is the one asked about.
- "3c adds no per-declaration work": o3c d34e5279 is the candidate the design check read (design-check-o3c.md
  section 3); no remake since, so the sentence stands.

## The question as asked (fail-then-pass form)

> Q-155-101 (SJL-15.5, commit 3c, step c). The timing test (2,000 vs 500 top-level functions, bound 8.0x) failed at 3c's
> step c, 9.4x (2956 ms vs 315 ms), and its same-binary 35c rerun passed in 00:00:11.2530000. Your answer 131a
> said: 'The timing step has no leniency from 3c on, so at least one timing stop is likely.' From 3c the 35c/73a stop
> applies (90a), so the stage stopped. 3c adds no per-declaration work (one facts lookup per function, as before).
> History: 2 of 8 redo takings failed once and passed (8.1x, 8.3x); of the reference's three takings one failed once
> (9.4x) and passed. Every other step-c test passed as at 3b. How should this taking be read?

**Options** (recommended first; labels at most five words):

1. **"Host timing, continue (Recommended)"**: both takings reported with times and ratio, the stage goes on to d and the
   e steps, the label map takes c -> c-35c; this commit only; both failing still stops.
2. **"Host timing, 3c to 3g"**: the same for the rest of the series (reads 90a and 131a wider).
3. **"Measure first"**: a locked measurement (72a's form) before reading it.

**Blocks:** 3c's step d and every later gated step of 3c, and so 3c's commit and everything after it.

**Costs (the session's note, not part of the draft's words):** option 1 and 2 need a route for the label map's
`c -> c-35c` at 3c, which v13 gives only for commits in STEPC_90A_COMMITS (`1 1a 1b 1c 2 3a 3b`; commit-candidate takes
`c -> c-35c` only on `fail-then-pass-90a` in c/STEPC.txt, which run-step writes only for continue-90a); the folder
`b1/c3c-g` holds steps a, b, c and c-35c only. Option 3 is a measurement run outside the step budgets of 3c (diag 0).

## Where the stage stands

- Steps taken in `b1/c3c-g`: a (rc 0, as predicted), b (rc 0, as predicted), c (rc 10, this stop; c-35c rc 0).
- Not taken: d, e-eval-neg, e-annexb-neg, e-class-neg; no commit-candidate; sjl-15-5 stays R3 f711a2b0; o3c d34e5279
  stays dangling; no new bundle.
