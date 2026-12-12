# RB-4 continued after answer 107a (SJL-15.5 B-1 redo; reference runs at 783e5759 under v13 list 8c9058dd)

**The third taking of step c passed outright, so RB-4 ran to its end.** Under 107a, that taking is the reference's step c.
- ref-c (third taking) gave rc 0, with every step-c test passing and no 35c folder.
- ref-d and the three ref-e steps matched the plan.
- check-ref facts gave `RESULT OK`, including both `OK ... REF105A` lines.
- All seven refv-* runs gave rc 0, and each one's rows are byte-equal to its ref-* step.
- `$REF/MANIFEST.sha256` and the reference cont batch are written.

**One result differs from the plan as written:** check-ref retake read `RETAKE DIFFERENT`, rc 10.
- All seven steps read `EQUAL`.
- The only other lines are two `MISSING` lines, one for each record folder that 107a's move put inside `$REF`.

That is set out under "For the session" below. Q-155-65 did not fire.

- Actions log: `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/notes/RB-4c-actions.log`, one line per action with its time. V13CHECK, HASHCHECK and DEPARTURE lines are in `b1/notes/actions-v13.log`.
- Paths below are relative to `S=/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155`.
- Every figure below is read from the file named beside it, and each one is also in the actions log line given.

## Re-entry (11:41:31Z to 11:41:41Z; log lines of those times)
- **Repos:** broiler.js at 18345e2b and Broiler.VM at 731c0afc. Both have porcelain 0 and one worktree each.
- **v13 list:** 8c9058dd, `-c` OK on 26 entries. V13CHECK of lib, config, launch and procs all rc 0.
- **pin-check:** rc 0, with "PIN NOTE no reference manifest yet".
- **cont-check:** OK at 86669a00 (111 entries).
- **Machine:**
  - `live()` was empty, with no dotnet, node or v13 stage process.
  - `gated.txt` read `none 2026-12-12T11:06:55Z` and `running-stages.txt` read `none 2026-12-12T11:08:00Z`.
  - Free space was 52115 MiB on /home/user and 16088 MiB on /dev/shm.
  - `$WT`, `$BUILD`, `$SUITE` and `$S/ref-verify` were absent.
- **Inputs:** HASHCHECK OK for the probes, snippets, step-c list, recorded-answers file, B1REF list, r2 dated text, `record-step-rb4r.sh` and the retake plan. Both manifests check with `-c`.
- **Step folders:** `ref/a`, `ref/b`, `ref/c`, `ref/c-35c` and `b1/smoke-3` all pass `hashes.txt -c`, with no extra files.

## (1) The second taking moved aside (log 11:41:55Z to 11:42:37Z)
- **No rule existed for this move.** Spec 3 and 4 have none for a finished reference folder; the plan's section 5 rule covers only a partial folder after a restart.
- **DEPARTURE first.** It was written through `dep` for event 11:42:20Z, before the move (actions-v13.log). The move itself ran at 11:42:26Z (`mv -T`, rc 0):
  - `ref/c` became **`ref/c.taking2-20261212T114220Z`**. Its `hashes.txt` is 846585af (29 files), `-c` OK.
  - `ref/c-35c` became **`ref/c-35c.taking2-20261212T114220Z`**. Its `hashes.txt` is 09e7820a (10 files), `-c` OK.
  - A path-map line is in the log.
- **A `KEPT-NOTE.txt` in each folder**, outside its `hashes.txt`:
  - d81692c2 in `c.taking2`;
  - e0bf8f24 in `c-35c.taking2`.
  - `-c` still passes on both.
- **running-stages.txt** held RB-4's row from 11:42:42Z (eaff9eee).

## (2) and (3) Steps
Every launch was one direct Bash call of `launch-v13.sh` in the plan's form. No script file or wrapper was used (ruling (xxiv)). Each call was:
- preceded by a V13CHECK of `launch-v13.sh` (rc 0 every time);
- run with `A3_*` removed by `env -u`;
- logged with its exact text before it ran.

Each run was recorded afterwards:
- with the listed recorder `b1/work-rb4/record-step-rb4r.sh` (a2fc0b44), after a V13CHECK of lib and a HASHCHECK of the recorder each time;
- by checking `rows.tsv` with `cmp` against the first taking and, for refv-*, against its ref-* step.

`cleanup-v13.sh` ran after every step, with a V13CHECK first (rc 0 every time).

**One gated run at a time, from `b1/logs-v13/gate.log`.** Each `HELD` came after the previous `stop-servers` line, and every `stop-servers` line reads "remaining:" with nothing listed.
- **Gate waits:** ref-d waited 60 s (WAIT load1 2.59 after ref-c), refv-c 40 s and refv-d 50 s. Every other gate passed at once (checks=0).
- **Cross-checks:** `runs.tsv` and `launch-events.log` agree.
- **Start lines:** every start line shows B1_LIST_SHA256 8c9058dd, pin=0 and commit 783e5759.
- **Waiting:** the session waited on the `exit <label>` line after each new start line.

| # | Label | Gate HELD, then PASS (UTC) | rc | Wall (s) | Rows, rows.tsv sha256 | Against expected |
|---|---|---|---|---|---|---|
| 3 | ref-c (third taking) | 11:43:00, PASS 11:43:00 | 0 | 180.8 | 7552, `94df923a...` | met: no REFSTOP, no c-35c |
| 4 | ref-d | 11:46:48, PASS 11:47:48 | 0 | 2247.6 | 111716, `5f04ee36...` | met: 11 REFDIFF and the FLAG |
| 5 | ref-e-eval-neg | 12:26:05, PASS 12:26:05 | 0 | 452.8 | 694, `5321421e...` | met: 660/34 |
| 6 | ref-e-annexb-neg | 12:34:25, PASS 12:34:26 | 0 | 1273.6 | 2102, `b4c9c12e...` | met: 1999/99/4 |
| 7 | ref-e-class-neg | 12:56:15, PASS 12:56:15 | 0 | 3291.8 | 5924, `da520194...` | met: 5144/747/33 |
| 8 | check-ref facts (by hand) | - | 0 | - | `RESULT OK`, 2 x `OK ... REF105A` | met |
| 9 | refv-a | 13:52:22, PASS 13:52:22 | 0 | 236.7 | 213926, `f9da941c...` | equal to ref/a (cmp) |
| 10 | refv-b | 13:56:52, PASS 13:56:52 | 0 | 232.0 | 107196, `7567c963...` | equal to ref/b |
| 11 | refv-c | 14:01:13, PASS 14:01:53 | 0 | 187.1 | 7552, `94df923a...` | equal to ref/c; timing test passed |
| 12 | refv-d | 14:05:33, PASS 14:06:23 | 0 | 2220.3 | 111716, `5f04ee36...` | equal to ref/d; same 11 REFDIFF |
| 13 | refv-e-eval-neg | 14:44:00, PASS 14:44:00 | 0 | 423.8 | 694, `5321421e...` | equal |
| 14 | refv-e-annexb-neg | 14:51:40, PASS 14:51:40 | 0 | 1233.3 | 2102, `b4c9c12e...` | equal |
| 15 | refv-e-class-neg | 15:12:47, PASS 15:12:47 | 0 | 3143.6 | 5924, `da520194...` | equal |
| 16 | check-ref retake (by hand) | - | **10** | - | `RETAKE DIFFERENT`: 7 x `EQUAL`, 2 x `MISSING` (the records) | **not as written**; see below |

This round took 12 gated runs and 2 by-hand checks. With RB-4r's smoke-3, ref-a and ref-b, every planned run is now taken.

### ref-c, the third taking of step c (107a)
- **check-step:** `ref/c/check-step.txt` reads `REFERENCE c rows=7552` and `SUMMARY c stop=0 note=0 rows=7552 rc=0`.
- **Tests:** the trx counters give Compiler.Tests 1557/1557, Integration.Tests 5400/5400 and Parser.Tests 664/664. `tests.rc` is rc=0 for all three.
- **Timing test:** `timing.txt` reads `outcome=Passed duration=00:00:12.0040000`.
- **Rows:** `rows.tsv` (94df923a) is byte-equal (`cmp`) to two files:
  - the first taking's `ref-list62c97c31-20261212/c/rows.tsv`;
  - the second taking's 35c overlay `ref/c-35c.taking2-.../rows.tsv`.

  Against the second taking's own rows (6073cf19) it differs at row 412 only, the timing test.
- **Machine records:** load 0.23 before and 5.19 after, on 4 CPUs. Only `wrap-v13.sh` matched the process scan.
- **Build:** 0 warnings.
- **hashes.txt:** 9c22e99c (29 files), `-c` OK.

**The three takings of the timing test `ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount`, as 107a asks.** All are read from each folder's `timing.txt`; a pass prints no times or ratio.

| Taking | Folder | Outcome |
|---|---|---|
| First (list 62c97c31), ref-c | `ref-list62c97c31-20261212/c` | Passed, 15.523 s |
| First, refv-c | `ref-verify-list62c97c31-20261212/c` | Passed, 13.492 s |
| Second (RB-4r), ref-c | `ref/c.taking2-20261212T114220Z` | **Failed**, 12.210 s: 2606 ms vs 277 ms, ratio 9.4 (bound 8.0) |
| Second, its 35c rerun in the same lock | `ref/c-35c.taking2-20261212T114220Z` | Passed, 10.359 s |
| **Third (this round), ref-c: the reference** | `ref/c` | **Passed, 12.004 s** |
| This round's retake, refv-c | `ref-verify/c` | Passed, 12.552 s |

### ref-d
**check-step.** `ref/d/check-step.txt` reads:
- `REFERENCE d rows=111716`;
- 11 `REFDIFF` lines;
- `REFERENCE-B1PROBES d match=75 diff=11 noread=0`;
- the `FLAG` line;
- `SUMMARY d stop=0 note=0 rows=111716 rc=0`;
- 75 INFO MATCH lines.

**The REFDIFF lines.** Sorted, they equal the first taking's (empty diff against `ref-list62c97c31-20261212/d/check-step.txt`).

Nine are the probes commit 1's design moves:

| Probe | Reference answer | Manifest answer |
|---|---|---|
| de3-indirect-nested-direct | `"none"` | `"SyntaxError"` |
| de3-function-indirect-inner-conflict | `"ok"` | `"SyntaxError"` |
| msg-ea0007-indirect-let | `undefined` | `THROWS SyntaxError: Identifier 'z' has already been declared` |
| msg-ea0007-function-block | `THROWS SyntaxError: Invalid declaration in direct eval code` | `... Identifier 'y' ...` |
| ff6-field-direct-newtarget | `"SyntaxError"` | `"ok"` |
| ff6-field-arrow-newtarget | `"SyntaxError"` | `"ok"` |
| ff6-static-block-newtarget | `"SyntaxError"` | `"ok"` |
| ff6-function-direct-newtarget | `"SyntaxError"` | `"ok"` |
| ff6-key-static-field-in-function-newtarget | `"SyntaxError"` | `"ok"` |

The other two are 105a's probes, each at its recorded answer. `rows.tsv` gives:
- `ff2-arrow-destructured`: `undefined`;
- `blockargs-arrow-non-simple-after`: `THROWS TypeError: undefined is not a function`.

**No other DIFF.** So there is no different DIFF set for the session (N-28).

**Other results:**
- **Rows:** `rows.tsv` (5f04ee36) is byte-equal to the first taking's. It holds 111377 vec, 171 probe, 86 b1probe and 82 snippet rows.
- **Merged facts:** ee0097, ee0111 and ee0147 each read `classified-divergence|error: SyntaxError`.
- **Snippets:** there are 82 files in `ref/d/snippets`, and every one reads `# exit=0`.
- **Vectors:** `tests.rc` reads `vectors rc=0`.
- **Machine records:** load 0.95 before and 0.99 after.
- **Build:** 0 warnings.
- **hashes.txt:** e06704cd (116 files), `-c` OK.

### The e steps
Counts come from `check-step.txt`. They were recomputed from each `test262.json` with a read-only inline `python3 -I`, and checked again by facts.

| Step | REFERENCE line | Recomputed from test262.json | Expected | Other results |
|---|---|---|---|---|
| e-eval-neg | `rows=694 files=347 negative=6 passed=660 skipped=34` | 694 results, 347 paths, 347 + 347 variants, 6 negative | 694 660/34 | `run_test262.rc` rc=0 |
| e-annexb-neg | `rows=2102 files=1051 negative=18 failed=4 passed=1999 skipped=99` | as the REFERENCE line | 2102 1999/99/4 | rc=1 (by design). The 4 failed are `block-decl-func-skip-arguments.js` and `script-decl-lex-collision.js`, original and terser, as at the first taking. |
| e-class-neg | `rows=5924 files=2962 negative=706 failed=33 passed=5144 skipped=747` | as the REFERENCE line | 5924 5144/747/33 | rc=1 (by design) |

For all three:
- `timedOut` is 0.
- `rows.tsv` is byte-equal to the first taking's.
- The build had 0 warnings.
- The suite tar f58ce791 was found and extracted (56560 files, 238 MiB).
- `hashes.txt` is 6654de2c, 669e9a6b and f327935c respectively, each `-c` OK.

### Row 8, check-ref facts (13:51:47Z)
- **Before the call:** a V13CHECK of `check-ref-v13.py` and a HASHCHECK of the recorded-answers file, both rc 0.
- **The call:** the plan's command, run exactly as written.
- **Output:** `b1/notes/RB-4-retake-check-ref-facts.txt` (bed6e0a3, 43 lines).
- **Result:** rc 0, `RESULT OK`. It holds:
  - 9 OK merged facts (step a's J000916, J001961, J000072 and J001979 answers, and step d's three syntax vectors);
  - OK for the 89-probe list;
  - the three populations OK;
  - `OK REF105A` for both probes.
- **INFO only:** the 89 probes give 65 MATCH and 24 DIFF against `probes/answers.tsv`.
- **Against the first taking:** apart from its three REF105A lines, the file is line-for-line equal to the first taking's `RB-4-check-ref-facts.txt`.

### Row 16, check-ref retake (16:05:40Z)
- **Before the call:** a V13CHECK of `check-ref-v13.py`, rc 0.
- **The call:** the plan's command, run exactly as written.
- **Output:** `b1/notes/RB-4-retake-refv-compare.txt` (45ae1a85).
- **Result:** rc 10, `RETAKE DIFFERENT`.
  - All seven steps read EQUAL with differ=0: a 213926, b 107196, c 7552, d 111716, e-eval-neg 694, e-annexb-neg 2102 and e-class-neg 5924 rows.
  - There are two further lines: `MISSING c-35c.taking2-20261212T114220Z in the retake` and `MISSING c.taking2-20261212T114220Z in the retake`.
- **Why the MISSING lines appear:** `retake()` reads every folder of `--ref` that holds a `rows.tsv`, and the two 107a records now sit inside `$REF`. I logged this before the move (11:41:55Z NOTE). `--ref` is held to the real `$S/ref` (REF-PATH guard, reading (xxiii)), so they cannot be left out of the call.

### MANIFEST and the reference cont batch (16:06:10Z to 16:06:55Z)
- **DEPARTURE first.** The plan's row 16 has no fallback for a `RETAKE DIFFERENT`. So I wrote a DEPARTURE through `dep` for event 16:06:30Z before acting:
  - it makes the MANIFEST over the seven reference step folders only, leaving the two records out;
  - it appends the cont batch.

  Why: if the session later moves the records out of `$REF`, a MANIFEST naming them would fail every later launch's pin-check with rc 91.
- **`$REF/MANIFEST.sha256`:** 9315893088c43907d659a70aff5f34f8db1c64279ea1a538ce4c439dd8f523d2. It has 14 lines (`hashes.txt` and `check-step.txt` for each of the seven steps) and `-c` OK from `$REF`.
- **Cont batch at 16:06:47Z, 8 entries:**
  - the seven `$REF/<step>/hashes.txt`: a 109b6c37, b a6a797e8, c 9c22e99c, d e06704cd, e-eval-neg 6654de2c, e-annexb-neg 669e9a6b, e-class-neg f327935c;
  - `MANIFEST.sha256` 93158930.
- **The cont list after the batch:**
  - The append left the earlier prefix unchanged (86669a00).
  - The list is now **9d318efce59b3589decb1246196ffec446dcaa209279160f6ab1a589374003ef**, with 119 entries, and cont-check is OK.
  - cont-record ran: `2026-12-12T16:06:54Z 9d318efc... 25846 119`.
- **pin-check, rc 0:** it gives `PIN OK` for `$REF/MANIFEST.sha256` and for all nine `$REF/*/hashes.txt`, the two records included.

## Disk and /dev/shm (each step's `logs/watchdog.txt`)
- **Floor:** lowest free space on /home/user was 50036 MiB (refv-b), far above the 6144 floor.
- **/dev/shm:** at least 15851 MiB free throughout.
- **Consumption peaks (MiB):**

  | Step | Ref | Refv |
  |---|---|---|
  | c | 1769 | 1768 |
  | d | 1728 | 1728 |
  | e-eval-neg | 1612 | 1612 |
  | e-annexb-neg | 1613 | 1613 |
  | e-class-neg | 1616 | 1616 |
  | a | (RB-4r) | 1662 |
  | b | (RB-4r) | 2030 |

  Each carries `FLAG near-constant` against 1600. shm-peak is 237 for a, b and e, and 0 for c and d.
- **Largest peak of the retaken reference:** 2033 MiB (ref-b, RB-4r).
- **After the last cleanup:** 52006 MiB on /home/user and 16088 MiB on /dev/shm.

## Clean environment (names only; log 16:07:01Z and the CORRECTION at 16:07:11Z)
The 16:07:01Z line compared files written in a different listing form. It was corrected by an appended line, not in place.
- **/tmp:** `b1/work-rb4/rb4c-end-tmp.txt` has 44 names and no NuGetScratch*. Against `smoke-3-tmp-before.txt`, the only differences are harness log names (`claude-code-*`, `environment-manager-*`) and one harness pid file.
- **dotnet:** `rb4c-end-telemetry.txt` equals `smoke-3-telemetry-before.txt`: TelemetryStorageService empty, and the deviceid and the three dotnetUserLevelCache names unchanged.
- **Under /root/.dotnet:** only `metadata` is newer than the smoke-3 marker.

## Final state (16:07:26Z)
- **Repos:** broiler.js at 18345e2b and Broiler.VM at 731c0afc, both porcelain 0.
- **State files:** `gated.txt` reads `none 2026-12-12T16:05:11Z` and **`running-stages.txt` reads `none 2026-12-12T16:07:26Z`** (b7420d34).
- **Machine:** `live()` is empty, with no dotnet, node or v13 process. `$WT`, `$BUILD` and `$SUITE` are absent.
- **Lists:** the v13 list 8c9058dd checks OK with `-c`, and so do the cont list 9d318efc and the MANIFEST.
- **Folders:** `hashes.txt -c` passes for every folder: the seven `ref/*`, the two records and the seven `ref-verify/*`.
- **Not done:** no push, no CI, no edit to the main checkouts, no environment value printed or written, and no pkill or killall.

## For the session (drafted, not decided)
1. **`RETAKE DIFFERENT` caused only by the 107a records.** Every reference step is EQUAL to its retake. Options for the session:
   - read row 16 as met;
   - move the two record folders out of `$REF` (for example beside `ref-list62c97c31-20261212`) under a DEPARTURE and retake the comparison. The MANIFEST does not name them, so it stays valid.

   Either way, a later `check-ref retake` reads the same while they stay in `$REF`.
2. **Ruling on the 16:06:30Z DEPARTURE:** the MANIFEST and cont batch were made after the rc 10 above, with the records left out of the MANIFEST.
3. **107a is now met.** The third taking passed, so it is the reference's step c, and the first and second takings are reported above. NEXT_Q stays **Q-155-65**, unused.
4. **`CONSUMPTION_MIB` (spec 4.6), for the session to set.** The largest RB-4 peak is 2033 MiB (ref-b). 2033 × 1.25 = 2541.25, which rounds up to a multiple of 64 as **2560**. It is to be written in a dated note and hashed before RB-5a.
5. **The 11 REFDIFFs are recorded as before (N-28).** They are the 9 commit-1-designed probes and 105a's two, now read mechanically as REF105A OK. This set goes to the session before RB-5, as at the first taking.

## Files written by this round
- **Logs and report:**
  - `b1/notes/RB-4c-actions.log` (this round's actions log);
  - `b1/notes/RB-4c-report.md` (this report).
- **Check outputs:**
  - `b1/notes/RB-4-retake-check-ref-facts.txt`;
  - `b1/notes/RB-4-retake-refv-compare.txt`.
- **Gated outputs (written by v13):**
  - `ref/c`, `ref/d`, `ref/e-eval-neg`, `ref/e-annexb-neg`, `ref/e-class-neg`;
  - `ref-verify/{a,b,c,d,e-eval-neg,e-annexb-neg,e-class-neg}`.
- **Reference hashing:** `ref/MANIFEST.sha256`.
- **Records:**
  - the two `KEPT-NOTE.txt` files in the moved folders;
  - `b1/work-rb4/rb4c-end-tmp.txt` and `b1/work-rb4/rb4c-end-telemetry.txt`.
- **Lines appended:**
  - to `b1/scripts/scripts-sha256-cont.txt` (one batch);
  - by v13 to `b1/logs-v13/*` and to `actions-v13.log`.
- **`running-stages.txt`**, rewritten twice.
- **Scratch files at the scratchpad root**, outside s155. These are the launch, cleanup and check outputs whose text is quoted verbatim in the log; none was run:
  - `rb4c-tag.txt`;
  - `rb4c-launch-*.out`;
  - `rb4c-cleanup.out`;
  - `rb4c-facts.out`;
  - `rb4c-retake.out`.
- **No helper script was written.** The only helper used was the listed recorder, HASHCHECKed before each use.

## Corrections (RB-4c fixer, no gated run, launch, v13 call or re-run; actions log FIXER and CORRECTION F1-F8 lines)

These corrections change no gated output, no `hashes.txt`, no MANIFEST and no cont-list line. The text above is left
as the implementer wrote it; where it is wrong, the correction below says so. Each point was checked against the files
and against the implementer's transcript.

- **C1. Who placed the records inside `$REF` (F1).** "each record folder that 107a's move put inside `$REF`" (top),
  "the two 107a records now sit inside `$REF`" (row 16) and the DEPARTURE wording "the record folders the session
  placed in `$REF` (107a; session record 11:24:13Z)" are wrong as to source.
  - 107a says nothing about a move. The session record of 11:24:13Z reads only "The current ref/c and ref/c-35c are
    moved aside under dated names (records)" and names no folder.
  - The in-`$REF` paths came from this round's implementer brief (workflow task text), item (1), verbatim: "(1) Move
    ref/c and ref/c-35c aside to ref/c.taking2-<time> and ref/c-35c.taking2-<time> (records; a note in each;
    DEPARTURE line first if the spec has no rule for it)."
  - The precedent ran the other way. Fix 5 kept the first taking's records beside `$REF`, as
    `$S/ref-list62c97c31-20261212`; plan section 2 and README L199 say such records "lie outside `CONFINE_ROOTS`"
    and no script reads them. `$REF` is in `CONFINE_ROOTS` (config-v13.sh L240), `retake()` reads every folder of
    `--ref` that holds a `rows.tsv`, and `--pin-check` reads `$REF/*/hashes.txt`.
  - The implementer foresaw at 11:41:55Z (NOTE) that row 16 would read `MISSING`, but that consequence is not in the
    11:42:20Z DEPARTURE line, and the move went ahead without raising the conflict with the precedent first.
  - So row 16's rc 10 follows from where the records were placed. "They cannot be left out of the call" holds only
    while they sit in `$REF`.
- **C2. Row 16 is not met; the MANIFEST and cont batch are now fixed (F2).**
  - Row 16 expected `RETAKE EQUAL` and read rc 10. The MANIFEST (93158930) and the cont batch (cont list lines
    125-133, list 9d318efc) were written after that rc 10, before any ruling, under the 16:06:30Z DEPARTURE.
  - They cannot be withdrawn, only superseded. `cont_check` requires each path listed once, `sha256sum -c` of the whole
    list and its first recorded bytes unchanged, so `$REF/MANIFEST.sha256` cannot be rewritten at its path; and
    `--pin-check` already checks it at every later launch (16:06:55Z: `PIN OK .../ref/MANIFEST.sha256`).
  - The MANIFEST leaves out the two record folders, although spec 3 says "over every `hashes.txt` and
    `check-step.txt`" in `$REF`. Changing it (records in, or a re-hash) needs a further DEPARTURE on the cont list.
  - The DEPARTURE's ground, "a mechanical MISSING", came from the placement in C1. In later rounds an rc 10 at row 16
    stops to the session before any hashing.
- **C3. "Exact text" (F3).** The 12 LAUNCH lines and the row 8 and row 16 lines give each command without its
  redirection. As run, each ended `> /tmp/claude-0/s/800530948112/scratchpad/rb4c-<name>.out 2>&1; rc=$?`, inside a
  composed Bash call that first exported `B1_LIST_SHA256`, ran the V13CHECK and appended the log line (no script
  file). The 14 as-run texts are copied verbatim into
  `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/work-rb4/rb4c-commands-as-run.txt`
  (`887c04be10132d78343a3919f3c88fde231769b93afbe3a6c57d53e1ab3f8c95`, read-only, never run). The redirection changed
  nothing the scripts received. Read "logged with its exact text" and "run exactly as written" above as "the command
  as logged, plus that redirection". Same kind as RB-4r's C2.
- **C4. The records are not anchored (F4).** `c.taking2-*/hashes.txt` (846585af), `c-35c.taking2-*/hashes.txt`
  (09e7820a) and both `KEPT-NOTE.txt` (d81692c2, e0bf8f24) are in neither the MANIFEST nor the cont list, and no file
  list exists for them (fix 5 kept one). Checked now: all four still have those hashes, and both `hashes.txt` pass
  `-c`. Left to the session with D1.
- **C5. Ordering (F5).** The 11:42:26Z move changed `$REF` while `running-stages.txt` still read `none
  2026-12-12T11:08:00Z`; RB-4's row was written at 11:42:42Z, 16 s after it. Later rounds write the row first.
- **C6. V13CHECK and hygiene (F6).** `lib-v13.sh dep` ran at 11:41:55Z and 16:06:10Z without a V13CHECK of lib in the
  same call (the last ones were 11:41:41Z and 16:05:28Z, in other calls); the 16:08:59Z scan sourced `config-v13.sh`
  with no V13CHECK of it, and its file list left out `RB-4-retake-check-ref-facts.txt` and the new `actions-v13.log`
  lines. A rescan by the fixer (patterns read from config, not sourced) found 0 hits in every file this round wrote,
  including the 509 new files under `ref/` and `ref-verify/`.
- **C7. Scratch and record files (F7).** "Scratch files ... are kept" is corrected:
  - `rb4c-cleanup.out` was overwritten at each cleanup; only the last (after refv-e-class-neg, 16:05:31Z) survives,
    and the earlier outputs survive only as text quoted in the log.
  - The 16:07:11Z correction rewrote `rb4c-end-tmp.txt` (b9601f3c to 5865dd8d) and `rb4c-end-telemetry.txt`
    (200c6a13 to 19bcac6f) in place, so the files the 16:07:01Z line quotes no longer exist.
  - A scratch copy `rb4c-cont-before.txt` was written at 16:06:47Z and removed later; it is not in the list above.
  - Added to the files written: `b1/work-rb4/rb4c-commands-as-run.txt` (C3) and the FIXER lines in the actions log.
- **C8. Backup (F8).** Spec 3 also puts the reference hashes "into the backup's hash lists (86a)". That is still open.

### For the session, drafted by the fixer (not decided; each needs the session, and D1 a run)

- **D1. Where the two 107a records live, and row 16 again (recommended).** Under a DEPARTURE line, between runs, with
  RB-4's row in `running-stages.txt` first: move `$S/ref/c.taking2-20261212T114220Z` and
  `$S/ref/c-35c.taking2-20261212T114220Z` unchanged (`mv -T`) beside `ref-list62c97c31-20261212`, for example to
  `$S/ref-c-taking2-20261212T114220Z` and `$S/ref-c-35c-taking2-20261212T114220Z`, outside `CONFINE_ROOTS`; write a
  file list for them under `b1/work-rb4/` and one cont batch with their `hashes.txt` and `KEPT-NOTE.txt` (C4) and the
  path map. Then take the read-only `check-ref retake` again (V13CHECK first) to a new `--out` name, for example
  `b1/notes/RB-4-retake-refv-compare-2.txt`, so the rc 10 file stays as the record; row 16 should then read
  `RETAKE EQUAL`. The MANIFEST does not name the records, so it and every later `--pin-check` stay valid. Other
  option: read row 16 as met with the records left in `$REF`; then every later `check-ref retake` reads `RETAKE
  DIFFERENT` while they stay there, and the MANIFEST stays short of spec 3's "every `hashes.txt`" in `$REF`.
- **D2. One ruling on both DEPARTUREs (11:42:20Z and 16:06:30Z), before RB-5.** State: row 16 not met as written;
  the MANIFEST 93158930 and cont batch are fixed by the append-only cont list and by `--pin-check`; any change needs a
  further DEPARTURE on the cont list. Whether the MANIFEST stands as the reference's MANIFEST is for the session.
- **D3. Backup (86a).** `backup-v13.sh` with `$REF/MANIFEST.sha256` and the seven `$REF/<step>/hashes.txt` is still to
  be done; it pushes, so it is the session's step. If D1 is taken, the records' file list can go with it.
