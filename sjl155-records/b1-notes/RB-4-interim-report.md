# RB-4 interim report: recovery after the restart, and every RB-4 result so far

SJL-15.5 B-1 redo, stage RB-4: the reference runs at `783e57592d09ac4410a169de6300fb8b7c9e7400` and their retakes.
Written 2026-12-12T08:12Z (machine clock). Sources:
- `b1/notes/RB-4-actions.log` (294 lines)
- `b1/notes/RB-4-recovery-actions.log` (this recovery)
- the step folders under `s155/ref` and `s155/ref-verify`, each checked with `sha256sum -c hashes.txt`
- `b1/logs-v13`
- `spec-v13.md` sections 3, 4 and 8, and `v13/scripts/README.md`.

## 1. Recovery (done)

### Timing
The machine's clock read 2026-12-12T08:09Z when this recovery started. The brief says "today 01:00:00Z", but the log
uses the machine's clock.

The brief puts the interruption at "about 00:2xZ". The files show it was later:
- `logs/disk.log` of refv-d sampled until **2026-12-12T00:54:07Z**.
- The vectors had finished by then (`tests.rc` reads `vectors rc=0`, and vstest reported "Passed 1, 38 m 6 s").
- The bundle probes were writing at 00:53-00:54Z.
- The container came back up at 2026-12-12T08:08:22Z, which is the start time of every process.

### Steps taken, in spec order

The spec's recovery order is 4.6, N-17 and PR-155-27. It applies between runs only.

1. **No live run.** The process list was checked by name:
   - `dotnet`, `MSBuild`, `VBCSCompiler`, `node`, `run_test262`, `python3`: 0 processes.
   - `launch-v13`, `run-v13`, `wrap-v13`, `run-step-v13`, `procs-v13`, `flock`: 0 processes.
   - refv-d's pids 29290 and 29314 are absent.
   - `lib-v13.sh live` returned rc 0 with empty output.
   - Nothing was killed.
2. **V13CHECK.**
   - The first `v13c` call failed with `B1_LIST_SHA256-unset`, because the restart cleared the shell. The file's sum matches its listed sum.
   - Retaken with the recorded list sum `62c97c31...`: OK.
   - pin-check rc 0, with "PIN NOTE no reference manifest yet".
   - cont-check rc 0: `efcdd15d...` with 101 entries. This is the same value recorded at refv-d's launch.
   - **Note:** `launch-v13.sh --pin-check` launches nothing (spec 4.1), but it is a call of `launch-v13.sh`. The brief said "no launch/run-v13 call". This is recorded in the log, and no other such call was made.
3. **`cleanup-v13.sh --plan`** would remove `/home/user/js-sjl155-build` (1708 MiB, holding `refv-d` and `.tmp-refv-d`) and `/dev/shm/js-sjl155-suite` (absent). It printed recovery steps 1 to 4.
4. **Stale `gated.txt`.**
   - The spec does not say how to handle a run that a restart ended. Spec 4.3 says only `run-v13.sh` writes `gated.txt`. `cleanup-v13.sh` and every later prestart refuse while it is not `none`.
   - A **DEPARTURE** was written before the event, for event time 08:10:44Z, through `dep` in `actions-v13.log` and copied into the recovery log.
   - `gated.txt` changed from `refv-d 29314 2026-12-12T00:14:17Z` (sha256 `5ba64265...`) to `none 2026-12-12T08:10:52Z`.
   - `gate.lock` was not held: `flock -n` took it at once. It was left as it was.
   - `gate.log`, `launch-events.log`, `runs.tsv` and `commands.log` were left as they were written. They hold no exit, stop-servers or runs row for refv-d.
   - The leftover `logs-v13/.measure-refv-d.ZXPcrC` (0 bytes) was left in place.
5. **`cleanup-v13.sh`** (recovery step 1) returned rc 0. It removed `/home/user/js-sjl155-build` (1708 MiB), and free space is now 52239 MiB. `$SUITE` was already absent. Steps 2 to 4 were not needed: the kept-build folders were removed with `$BUILD`, and no floor is short.
6. **Partial `ref-verify/d`.**
   - The spec says nothing about this case. `wrap-v13.sh` refuses a non-empty `<out>`, and N-17 forbids removing anything under `$S`.
   - A **DEPARTURE** was written before the event, for event time 08:11:29Z.
   - The folder's 22 files were listed first in `b1/work-rb4/refv-d-interrupted-files.sha256` (sha256 `62296488...`).
   - The folder was moved unchanged to `s155/ref-verify/d.interrupted-20261212T081129Z/`. `sha256sum -c` passed after the move.
   - `INTERRUPTED-NOTE.txt` was added inside it, and is the only file added. It has no `hashes.txt`, `check-step.txt` or `rows.tsv`, so it is not a retake answer.
   - `check-ref-v13.py retake` reads only `$REF`'s labels, so it will not read this folder.
7. **`running-stages.txt`** changed from RB-4's row (sha256 `3b11b02d...`) to the header plus `none 2026-12-12T08:12:00Z`.

### End state
- `gated.txt` reads `none`.
- `/home/user/js-sjl155-build`, `/dev/shm/js-sjl155-suite` and `/home/user/js-sjl155` are absent.
- Free space: 52239 MiB on home and 16088 MiB on `/dev/shm`.
- The main checkouts were not edited: broiler.js is at `18345e2b`, Broiler.VM at `731c0afc`, both with porcelain 0.
- No push was made and no run was launched.

## 2. Per-step results

All folders listed below check at their `hashes.txt` (re-checked 2026-12-12T08:11Z).

| Label | rc | wall | check-step summary | Rows (sha256 of rows.tsv) | Build warnings | Consumption peak / shm (MiB) |
|---|---|---|---|---|---|---|
| smoke-2 (RB-3's smoke for list 62c97c31) | 0 | 85.9 s | n/a; script-check 26/0 | n/a | 0 | 1611 / 0 |
| ref-a | 0 | 252.0 s | `REFERENCE a rows=213926`; `SUMMARY a stop=0 note=0 rows=213926 rc=0` | 213926 (`f9da941c...`) | 0 | 1662 / 237 |
| ref-b | **5** | 209.2 s | none (`END rc=5: the build failed twice (35c)`) | none | n/a (failed) | 2196 / 237 |
| ref-c | **10** | 231.9 s | `REFERENCE c rows=7552`; 45 REFSTOP; `SUMMARY c stop=45 note=0 rows=7552 rc=10`; `REFERENCE-35C c ... rerun check rc 10; RB-4 stops to the owner (conditional NEXT_Q, reference step c)` | 7552 (`94df923a...`); c-35c 7566 (`d39eb928...`) | 0 | 1769 / 0 |
| ref-d | 0 | 2863.1 s | `REFERENCE d rows=111716`; 11 REFDIFF; `REFERENCE-B1PROBES d match=75 diff=11 noread=0`; FLAG; `SUMMARY d stop=0 note=0 rows=111716 rc=0`; 75 INFO MATCH | 111716 (`5f04ee36...`) | 0 | 1728 / 0 |
| ref-e-eval-neg | 0 | 516.1 s | `REFERENCE e-eval-neg rows=694 files=347 negative=6 passed=660 skipped=34`; stop=0, rc 0 | 694 (`5321421e...`) | 0 | 1612 / 237 |
| ref-e-annexb-neg | 0 | 1515.8 s | `REFERENCE e-annexb-neg rows=2102 files=1051 negative=18 failed=4 passed=1999 skipped=99`; stop=0, rc 0 | 2102 (`b4c9c12e...`) | 0 | 1613 / 237 |
| ref-e-class-neg | 0 | 4007.8 s | `REFERENCE e-class-neg rows=5924 files=2962 negative=706 failed=33 passed=5144 skipped=747`; stop=0, rc 0 | 5924 (`da520194...`) | 0 | 1616 / 237 |
| check-ref facts (by hand) | 0 | n/a | `RESULT OK` (`RB-4-check-ref-facts.txt`, `3cd8c4c3...`) | n/a | n/a | n/a |
| refv-a | 0 | 278.1 s | `REFERENCE a rows=213926`; `SUMMARY a stop=0 ... rc=0` | 213926 (`f9da941c...`) | 0 | 1662 / 237 |
| refv-c | **10** | 225.6 s | the same 45 REFSTOP; `SUMMARY c stop=45 ... rc=10`; REFERENCE-35C (rc 10) | 7552 (`94df923a...`); c-35c 7566 (`d39eb928...`) | 0 | 1769 / 0 |
| refv-d | **interrupted** | n/a (killed by the restart about 00:54:07Z) | none | none (partial; moved) | 0 (`build-warnings.txt` empty) | n/a |

### Notes per step
- **ref-a:** reproduced the merged answers.
  - EE0162's J000916 and J001961 are accepted at P, strict and sloppy.
  - J000072 and J001979 are refused at K (sloppy) with `JSException:SyntaxError`, "Duplicate parameter name not allowed in this context".
- **ref-b:** a v13 defect, not an answer of the reference.
  - Both builds fail with `NU1015` on `.partc/codes-aid/codes-aid.csproj`, because the codes aid is built inside the archived tree and inherits a `Microsoft.Net.Compilers.Toolset` reference with no version from the root `Directory.Build.props`.
  - The other projects build with 0 errors.
  - It would fail the same way at every commit's step b.
  - DEPARTURE 21:25:48Z: RB-4 went on with c, d and e.
- **ref-c:** no test failed.
  - The trx counters show Compiler 1557/1557, Integration 5400/5400 and Parser 664/664 (7621 results passed). c-35c shows 13/13 and 195/195.
  - Each of the 45 REFSTOP keys holds 2 to 5 results, all `Passed`: 31 keys hold 2, 7 hold 3, 4 hold 4 and 3 hold 5. These are xunit theory cases whose cut display names share one key. `check-step-v13.py` L688 reads a test as passing only when its outcome list is exactly `['Passed']`. This is a v13 reading defect.
  - **Second v13 defect:** keys are not escaped in `now_e` (L655), but they are escaped in `rows.tsv` (L382, L398-410). 608 of the 7552 keys hold a backslash. As a result the c-35c overlay adds 14 twin keys (7552 becomes 7566). At commit steps c, it would give 1216 false STOPs.
  - The timing test passed: 15.523 s, and 13.492 s at refv-c.
  - DEPARTURE 21:31:28Z: RB-4 went on with d and e.
- **ref-d:**
  - Vectors: 111377 in total, of which 111048 match, 79 are classified-divergence, and 250 are "match (divergence no longer holds)".
  - The 3 syntax vectors `ee0097`, `ee0111` and `ee0147` give `classified-divergence|error: SyntaxError`, as 12-06 states.
  - There are 171 bundle-probe rows, 86 B-1 probe rows, and 82 snippet rows, all with `# exit=0`.
  - maxrss was 5344 MB.
- **e steps:** each equals its recorded population (`E_POP_*`). `infrastructure` is 0 in each.
  - annexb's 4 failed rows are `block-decl-func-skip-arguments.js` and `script-decl-lex-collision.js`, each counted once for the original and once for the terser variant.
- **check-ref facts:**
  - The EE0162, J000072/J001979, syntax-vector and e-population facts all hold.
  - For information only: the 89 listed probes against `probes/answers.tsv` (recorded at `6fda6ca4`) give 65 MATCH and 24 DIFF. The DIFFs are the T022-T027, T043-T048, T058-T063 and T100-T105 timing probes and EE0076/77/104/105/119/120/152/153, each `THROWS (template) Error: System.ArgumentNullException ...` at `783e5759`.
  - The conditional questions "reference" and "e-step populations" do not fire.

## 3. The 11 ref-d REFDIFF probes

Each row gives the reference answer at `783e5759`, the manifest answer (node v22), and the design that moves the probe, if any.

| # | Probe | Reference answer | Manifest answer | Design that moves it |
|---|---|---|---|---|
| 1 | `de3-indirect-nested-direct` | `"none"` | `"SyntaxError"` | **commit 1** (design-1-1c 3.3, V046 kind via TryGetNestedDirectEvalText; 8.1 names it a reference DIFF, MATCH from commit 1) |
| 2 | `de3-function-indirect-inner-conflict` | `"ok"` | `"SyntaxError"` | **commit 1** (design-1-1c 3.3, V046 kind; named in 8.1) |
| 3 | `msg-ea0007-indirect-let` | `undefined` | `THROWS SyntaxError: Identifier 'z' has already been declared` | **commit 1** (design-1-1c 3.3 and 3.6, V046 and the moved text; named in 8.1) |
| 4 | `msg-ea0007-function-block` | `THROWS SyntaxError: Invalid declaration in direct eval code` | `THROWS SyntaxError: Identifier 'y' has already been declared` | **commit 1** (design-1-1c 3.6, the moved EA0007 text; 8.1 says "MATCH from commit 1 on" but does not name it as a reference DIFF) |
| 5 | `ff6-field-direct-newtarget` | `"SyntaxError"` | `"ok"` | **commit 1** (design-1-1c 3.3 row FF6, InFunction for FieldInitializer; implied by 8.1, not named there as a reference DIFF) |
| 6 | `ff6-field-arrow-newtarget` | `"SyntaxError"` | `"ok"` | **commit 1** (FF6; as #5) |
| 7 | `ff6-static-block-newtarget` | `"SyntaxError"` | `"ok"` | **commit 1** (FF6, StaticBlock InFunction; as #5) |
| 8 | `ff6-function-direct-newtarget` | `"SyntaxError"` | `"ok"` | **commit 1** (FF6, InFunction; as #5) |
| 9 | `ff6-key-static-field-in-function-newtarget` | `"SyntaxError"` | `"ok"` | **commit 1** (FF6, static field's key; as #5) |
| 10 | `ff2-arrow-destructured` | `undefined` | `5` | **none.** It is a guard probe for design-2 2.3 risks 1 and 2 (commit 2's FunctionFacts refactor), which should not move it, and no redo design moves it. It would DIFF, and so STOP under 99a, at every commit's step d. |
| 11 | `blockargs-arrow-non-simple-after` | `THROWS TypeError: undefined is not a function` | `"function\|fn"` | **3a** (rb2b `design-3a.md` L655, L929-934, L1026: "a DIFF at the reference and commits 1 to 2, a MATCH at 3a"; K14, answer 95a, reading (x)). Commits 1, 1a and 2 do not move it, so it would STOP their step d under 99a. |

**Correction to `RB-4-actions.log` L153.** That line says `blockargs-arrow-non-simple-after` is a probe "no redo design moves". In fact design-3a moves it at 3a. Only `ff2-arrow-destructured` is moved by no design.

Both probes still fire the conditional question "a B-1 probe that DIFFs at the reference". It is drafted as NEXT_Q Q-155-62 and is asked before RB-5a. It blocks commit 1's step d, not the rest of RB-4.

**Prediction notes.**
- `de3-indirect-block-let` was predicted by design-1-1c 8.1 to DIFF at the reference. It **MATCHes** (`"SyntaxError"`).
- The 100a probe `de3-param-initialiser-var-arguments` MATCHes `"SyntaxError"`, as predicted.

## 4. Do the retakes equal the reference?

| Pair | rows.tsv | check-step.txt (paths aside) | 35c folder |
|---|---|---|---|
| ref-a vs refv-a | **equal**: `cmp` identical, both 213926 rows, sha256 `f9da941c2658e1d73a9f3662edab440219cde6962b2309bc40a1b4200a05419b` | identical | n/a |
| ref-c vs refv-c | **equal**: `cmp` identical, both 7552 rows, sha256 `94df923a6f4b35795aa5f7bd189b8d4fa2a994143291a8f79e45e7c47a5ecd8b`; the same 45 REFSTOP keys | identical | c-35c `rows.tsv` equal (7566 rows, `d39eb928...`); c-35c `check-step.txt` identical |

The timing figures differ, as spec 3 allows: 15.523 s against 13.492 s. `check-ref-v13.py retake` has not been run yet; it is due once every retake exists.

## 5. What RB-4 still has to do (not done here)

1. **refv-d:** retake it fresh into an empty `ref-verify/d`. That path is now free and every precondition is restored. It runs for about 48 minutes.
2. **refv-e-eval-neg, refv-e-annexb-neg and refv-e-class-neg:** none has been taken yet.
3. **refv-b:** not taken, under DEPARTURE 2026-12-12T00:03:32Z.
4. **`check-ref-v13.py retake`**, then `$REF/MANIFEST.sha256` and the cont batch (spec 3). The pin-check still notes "no reference manifest yet".
5. **`CONSUMPTION_MIB` (spec 4.6)** is the session's decision. The largest measured peak is 2196 MiB, at ref-b's failed double build, which gives 2752 by spec 4.6's formula (×1.25, rounded up to a multiple of 64). Among the steps that completed, the largest is 1769 (ref-c and refv-c), which gives 2240.

Owner and session items open from RB-4:
- **v13 fix round.** It covers ref-b's codes-aid placement (`NU1015`) and ref-c's multi-result-key and key-escaping defects.
- **The reference step-c conditional NEXT_Q.** REFSTOP fired from the v13 reading, not from a failing test.
- **Q-155-62.** It covers the B-1 probes that DIFF at the reference: `ff2-arrow-destructured`, which no design moves, and `blockargs-arrow-non-simple-after`, which design-3a moves at 3a.

## 6. Departures and records written by this recovery

| Time / kind | What |
|---|---|
| DEPARTURE 2026-12-12T08:10:44Z | `gated.txt` rewritten to `none` by hand |
| DEPARTURE 2026-12-12T08:11:29Z | `ref-verify/d` moved to `d.interrupted-20261212T081129Z` with a note |
| Procedural (logged) | V13CHECK FAIL `B1_LIST_SHA256-unset` before the retaken OK |
| Procedural (logged) | `launch-v13.sh --pin-check` called, a check that launches nothing |

Files written or changed:
- `b1/notes/RB-4-recovery-actions.log`
- `b1/notes/actions-v13.log` (V13CHECK and DEPARTURE lines)
- `b1/work-rb4/refv-d-interrupted-files.sha256`
- `ref-verify/d.interrupted-20261212T081129Z/INTERRUPTED-NOTE.txt`
- `b1/logs-v13/gated.txt`
- `running-stages.txt`
- this report.
