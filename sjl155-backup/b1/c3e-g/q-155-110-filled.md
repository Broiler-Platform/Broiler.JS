# Q-155-110, filled at RB-22 part B (commit 3e's step c stopped on the timing test alone; fail-then-pass form)

Filled by the RB-22 part-B implementer from the held draft in `s155/rb20/design-3e.md` dbd571f5 L934-948 (section 12's
Q-155-110 block, its on-stop form; held so by ruling (lxxxiii) decision 15). The draft's words are kept and only the
placeholders are replaced, each by its value as the named file prints it. The session asks it; nothing is decided
here. Its write time is recorded by stat in `b1/notes/RB-22-actions.log`.

## Trigger (as the draft names it), met

- Step c of commit 3e (label `c3e-c`, out `b1/c3e-g/c`) stopped on the timing test alone:
  `SUMMARY c stop=2 note=0 rows=7552 rc=10` (`b1/c3e-g/c/check-step.txt` 1e1d95a9). Both STOP lines are the key
  `c|Broiler.JavaScript.Compiler.Tests|Broiler.JavaScript.Compiler.Tests.DeclarationDenseSourceTests.ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount`,
  one against `$REF` (`ref=['Passed'] now=['Failed']`) and one against the previous commit `b1/c3d-g/c`
  (`prev=['Passed'] now=['Failed']`). run-step.log: `step c: timing-only` (2026-12-16T17:47:55Z).
- The STEPC line: `STEPC fail-then-pass first=9.2 (5068/554) rerun=passed (00:00:17.5100000) outside 90a's scope
  (commit 3e): the 35c/73a stop` (`c/check-step.txt`; `c-35c/STEPC.txt` f64bd67c). `c/STEPC.txt` a11c3d91 reads
  `stop`; the run ended rc 10 (launch-events.log `2026-12-16T17:48:17Z exit c3e-c rc=10`). Form: fail-then-pass.

## Placeholder values

| Placeholder | Value | From |
|---|---|---|
| `<ratio>` | 9.2 | the STEPC line `first=9.2`; `c/timing.txt` 2afa8512 `ratio=9.2` |
| `<wide>`, `<base>` | 5068, 554 | the STEPC line `(5068/554)`; `c/timing.txt` `times wide=2000 wideMs=5068 baselineMs=554 baseline=500 ratio=9.2` |
| `<duration>` | 00:00:17.5100000 | `c-35c/timing.txt` 8346759d `timing ... outcome=Passed duration=00:00:17.5100000` |

Other facts the text states, re-read at the fill:

- First taking: `outcome=Failed duration=00:00:24.0340000` (`c/timing.txt`). The rerun ran on the same binaries inside
  the c3e-c run (`c-35c/check-step.txt` 32afa293: `rerun-keys=1 overlay=<abs>/b1/c3e-g/c`,
  `SUMMARY c-35c stop=0 note=0 rows=7552 rc=0`); its rows `c-35c/rows.tsv` 94df923a are equal in sum to
  `b1/c3d-g/c/rows.tsv` and `$REF/c/rows.tsv`.
- "Your answer 136a was for 3c only ('3d-3g keep 90a's end')": unchanged; `STEPC_OWNER_IDS="3c"` (lib-v13.sh 96862b7c);
  c3e-c's env.txt records `STEPC_90A_COMMITS=1 1a 1b 1c 2 3a 3b`, which does not hold 3e.
- "3e removes two per-function scans and adds no per-declaration work": design-3e section 6 (L600-610) on o3e 9c7a5dda,
  the candidate the stage ran; no remake since (ruling (lxxxvi): o3e stays as made), so the sentence stands.
- "History: 3 of 10 first takings of the redo's commits failed (8.1x to 9.4x) and passed their rerun": re-counted from
  the redo commit folders' `c/timing.txt` at 2026-12-16T17:48:44Z, before this taking: c1-taking1-111a (Failed,
  ratio=8.1, c-35c), c3a-r (Failed, ratio=8.3, c-35c), c3c-g (Failed, ratio=9.4, c-35c); c1, c1a, c2r, c3a, c3b-g,
  c3b-r, c3d-g Passed. Unchanged; this 3e taking is the one asked about (with it, 4 of 11).
- "Every other step-c test passed as at 3d": `c/rows.tsv` a44c6413 differs from `b1/c3d-g/c/rows.tsv` 94df923a in line
  412 only (the timing key); `c/tests.rc` Compiler rc=1 (that test), Parser rc=0, Integration rc=0; NOTE 0, INFO 0;
  WARNINGS c new=0. The second timing test, `Issue966InertEvalTimingTests`, passed (no row moved).

## The question as asked (fail-then-pass form)

> Q-155-110 (SJL-15.5, commit 3e, step c). The timing test (2,000 vs 500 top-level functions, bound 8.0x) failed at
> 3e's step c, 9.2x (5068 ms vs 554 ms); its same-binary 35c rerun passed in 00:00:17.5100000. Your answer 136a was
> for 3c only ('3d-3g keep 90a's end'), so the stage stopped. 3e removes two per-function scans and adds no
> per-declaration work. History: 3 of 10 first takings of the redo's commits failed (8.1x to 9.4x) and passed their
> rerun. Every other step-c test passed as at 3d. How should this taking be read?

**Options** (recommended first; labels at most five words):

1. **"Host timing, continue (Recommended)"**: For 3e only: both takings are reported and c maps to c-35c. Before d, a
   v13 fix stage makes the owner route per commit (answer, text, prior list), carries 3e's a-c and changes its
   self-tests. Both failing still stops.
2. **"Host timing, 3e to 3g"**: The same for 3e, 3f and 3g, with one v13 change.
3. **"Measure first"**: A locked measurement (72a's form) before reading the taking.

**Blocks:** 3e's step d, and so every later gated step of 3e, 3e's commit and everything after it.

**Costs (the session's note, not part of the draft's words):**
- Options 1 and 2 need a v13 fix stage before d (design-3e 6 L619-623): the owner route per commit (one answer, text
  and prior list per id, the record form naming 3e's answer, self-tests 9n/9w and new cases, a new list), and a carry of
  3e's a-c (RB-16/16b's size). Today commit-candidate refuses step c for 3e: `stepc_owner` takes only ids in
  STEPC_OWNER_IDS="3c" (paper check rb22 section 6), and a commit takes `c -> c-35c` only through that route.
- Option 3 is a measurement run outside 3e's step budgets (diag 0 and modules 0 left; compile 5 and development 2,
  none spent at RB-22).
- Any option keeps `b1/c3e-g` as it is: steps a, b, c and c-35c only.

## Where the stage stands

- Steps taken in `b1/c3e-g`: a (rc 0, `SUMMARY a stop=0 note=1374 rows=213926 rc=0`, as predicted), b (rc 0,
  `SUMMARY b stop=0 note=700 rows=107196 rc=0`, as predicted; tests.rc rc=0 x4), c (rc 10, this stop; c-35c rc 0).
- Not taken: d, e-eval-neg, e-annexb-neg, e-class-neg; no commit-candidate. sjl-15-5 stays o3d 34e40da4; o3e 9c7a5dda
  stays dangling; the bundle stays 7b40d73a (head 34e40da4).
- The allow file `b1/c3e-g/allow-prev.txt` 26912362 is filed and listed; its seven step-d rows were not read by any
  step taken (no step d).
- Q-155-106 stays reserved. No question from Q-155-115 was drafted (no other unpredicted result).
