# RB-30 part A report: commit 3g candidate o3g (SJL-15.5 B-1 redo)

Stage RB-30 (B1_STAGE=RB-30), part A, under ruling (c) and the owner answers 156a-159a. Written by the RB-30
implementer after the source writer (b1/notes/RB-30-actions.log lines 1-16) and the pre-build review (holds; 4 nits).
Every figure below is backed by the file named beside it; the log of record is b1/notes/RB-30-actions.log (log lines
cited as "log line N"); the v13 action lines are b1/notes/actions-v13.log (cited as AL L<n>).

## 0. Outcome

- **No stop.** Part A is ready for part B (the gated steps). No owner question; Q-155-129 unused; Q-155-127 stays
  drafted for a step-c timing-only stop (design-3g section 12).
- Candidate **o3g 0d4460883911a0fed2708ecb2187071aa5168d23**, tree 788173acf89c6eb3f9dee20442cf55b77a904d2c, single
  parent o3f f95342dc1617ad0c111dfcd3beb34be798c9c817, dangling (in no branch); sjl-15-5 still = o3f, worktree clean.
- c3g-compile-1: 0 warnings, 0 errors (log line 32).
- c3g-dev1: Result CLEAN; devcmp against c3f-dev1 **DEVCMP EQUAL** (89 of 89 files EQUAL) (log line 40).
- c3g-diag-1 (158a): 52 of 52 rows Passed, 0 missing, 0 extra, equal to b1/c3f-g/c/rows.tsv (log line 47).
- Budgets spent for 3g: compile 1/6, development 1/3, diag 1/1 (no retake), modules 0/0.

## 1. Re-entry, departures, first batch (log lines 17-23)

- Re-entry (log line 18): records 7b2c28a3, plan.md 891d1ca2, running-stages 1c81607d, v13 list a325089e (all entries
  but config-v13.sh check OK; config hashed only, b80deee2), MANIFEST a14f1e78, lib b2ef6fe9, admit 57368f73,
  trailers 46abfaae, design-3g 1226563b, D1 file d35b286c, label map ec12c563, rows.tsv 94df923a, c3f-dev1 hashes
  04fe0fc7, modules-1 command 474553bf, bundle 939bcd17; cont list 0d03556a (10310); gated none 2026-12-17T14:08:23Z;
  launch-events 377 lines; worktree at o3f clean; broiler.js 18345e2b and Broiler.VM 731c0afc clean; no dotnet or
  node; backup tip cc8c5fab (ls-remote). The b1/c3g records equal the source writer's figures.
- Late DEPARTURE AL L42271: the pre-build reviewer's own reported slips (two reads before an existence check, a
  standalone cd call, harness spills). Own DEPARTUREs AL L42274, L42358, L42374, L42588 (section 7).
- S-7 copy b1/notes/RB-30-impl-running-stages-1c81607d.txt; running-stages rewritten with the RB-30 implementer row,
  6f6a1d22 (log line 23). It is **kept for part B** (no stop).
- Cont batch before mk-tree (log line 21): the S-7 copy and every final source record of b1/c3g (paths fbdd0e69,
  deleted e3b0c442, src sums 667ad0f7, src diff 77e18cb7, added lines ab223f34, line ends d25110ef, message-3g.txt
  6adedbf3, design check 931e2a54, rescan 675cca9f, comment rule 31b04109, five work files, 4 src files, 4 o3f
  copies); cont L10570-L10594; cont list 7feb8fbb (10334); HASHCHECK 24 of 24.

## 2. mk-tree and guards (log lines 24-29)

- PREDICTION log line 24; CANDIDATE log line 25 (AS PREDICTED; its cite of the prediction line corrected by log line 28).
- mk-tree-v13.py (index-free) from b1/c3g/src with message-3g.txt: "mk-tree-v13.py: 4 OK", o3g 0d446088, tree 788173ac
  (b1/c3g/mk-tree-o3g.txt 890dc7c5).
- One parent o3f; branch --contains 0; message cmp-equal to message-3g.txt; 4 blobs equal to src; modes 100644.
- b1/c3g/o3g.diff 6de9bb57 (554 lines); name-status 4 M = paths.txt; numstat CreateFunction +67/-30, FastCompiler.cs
  +8/-1, ModelFacts +100/-13, Resolutions +35/-37, total +210/-81 (= src-vs-o3f.diff); FreeNameScan, DeferredBody,
  VisitProgram and CreateClass unchanged.
- pathguard rc 0 "4 changed, 4 declared (incl. 0 deleted)" with --folder Broiler.JS/Broiler.JavaScript.Compiler/
  (pathguard-o3g.txt 2f6b8dba); greps rc 0 all five none (greps-o3g.txt d37857b3, cmp-equal to 3f's); msgcheck rc 0
  (1)-(5) OK, INFO labels none (msgcheck-o3g.txt e1302130, cmp-equal to 3f's); commit-id-o3g.txt 23f031b6.

## 3. c3g-compile-1 (log lines 26-32)

- Command b1/c3g/compile-1-command.txt 2b6b5b17 = the 3f file with only commit, label (8) and out folder changed
  (segment hunks as 3f's against 3e).
- run-v13.sh rc 0, wall 143.9 s; rcs Broiler.JavaScript=0 Compiler.Tests=0 Parser.Tests=0 Integration.Tests=0
  shutdown=0 warnings=0 errors=0; diagnostics 0 lines; archive o3g/788173ac; compile-1/hashes.txt 509d7d63.
- Cleanup 8bbd4011.

## 4. c3g-dev1 (log lines 35-40)

- PREDICTION log line 35; launch log line 36 (dev-c3g-dev1, B1_STAGE=RB-30, snippets-d-82, b1probes-86); exit rc=0
  at 2026-12-17T16:43:52Z (wall 321.0 s); check-step SUMMARY dev stop=0 note=0 rows=0 rc=0; build warnings 0;
  b1/dev/c3g-dev1/hashes.txt ccaa709d.
- b1ref-ext-check 3g OK (b1/c3g/b1ref-ext-check-3g.txt a65c2735): 140a's list d4a690f4, listed by 2026-12-16T15:46:57Z.
- devcheck (D1 file d35b286c, --b1ref-list from b1ref-list-for 3g, --commit-id 3g) Result CLEAN
  (b1/dev/c3g-dev1-devcheck.txt a1d9bd63): 26 DECISIVE + 106 EXPECT EQUAL, 17 DIAG byte-equal to c3f-dev1's
  (9d3eb178), 86 MATCH 0 DIFF, required OK, exception lines 0, build warnings 0; all 82 snippet outputs end
  "# exit=0"; no exception line.
- devcmp --this c3g-dev1 --earlier c3f-dev1: DEVCMP EQUAL, 89 EQUAL lines, 0 others
  (b1/dev/c3g-dev1-devcmp-c3f-dev1.txt e3b0f46b); V039-NE1 "f", V041-NE1 "a", V042-NE1 "x" unchanged.
- Cleanup a3e9447d.

## 5. c3g-diag-1 under 158a (log lines 41-49)

- Command b1/c3g/diag-1-command.txt 26345a2e: b1/c3b/modules-1-command.txt's form with commit, out folder, label
  and project changed, and the test segment gaining mkdir of the trx folder and
  `--filter "FullyQualifiedName~Broiler.JavaScript.Compiler.Tests.DeferralPopulationTests.|FullyQualifiedName~Broiler.JavaScript.Compiler.Tests.CaptureLayoutTests.|FullyQualifiedName~Broiler.JavaScript.Compiler.Tests.FreeNameScanTests." --results-directory "$O/trx" --logger "trx;LogFileName=Broiler.JavaScript.Compiler.Tests.trx"`
  (segment diff hunks in log line 43). The first maker run stopped on its own count assertion before writing
  (work/make_diag1_command.out ba62a9df); the second wrote the file (make_diag1_command-2.out 84abd7da).
- One gated run of its own (run-v13.sh + wrap-v13.sh), rc 0, wall 84.6 s: build=0 test=0 shutdown=0 warnings=0
  errors=0, "Passed! - Failed: 0, Passed: 52, Skipped: 0, Total: 52"; trx 57509f71; diag-1/hashes.txt 0a155fb3.
- Reading by b1/c3g/work/read_diag1_o3g.py a9d46ffd (read_trx / trx_rows form of check-step-v13.py) into
  b1/c3g/diag-1-reading.md 73084230: 52 results (counters total 52); the 52 keys of rows.tsv 94df923a (18 + 11 + 23)
  all present with ['Passed']; 0 missing, 0 extra, 0 differing. AS PREDICTED (log line 45). No design revision.
- Cleanup 952f967c. Cont batches after each run: log lines 29, 34, 44, 49; cont list now e139dc1e (10362).

## 6. Design and answers held

- design-3g 1226563b unedited; src as reviewed (667ad0f7); the 4 declared paths only; no fifth path; no change outside
  them; no program-answer or gated move seen; the instrument rows the run covers (29) and FreeNameScanTests (23) all
  pass as at 3f.
- 157a: the instrument-count changes named by design 3.6 are not observable in part A (switches off at D1; the 29
  instrument tests assert only counts that 9.1/9.2 predict unchanged) and none moved a test.

## 7. Session items (for the review, fixer and verifier)

1. The pre-build review's four nits are carried, unfixed (no code or record change in part A; they need no run):
   (a) two Resolutions comments keep the 3b "sorted by offset" sentence above code that no longer sorts (reword in
   the past tense at a later remake or R4); (b) the PredictCaptures remarks still say "exactly the set" despite 157a's
   const/using loop-head miss (record with R-3g-7 for commit 10, or one clause at a later remake); (c) R-3g-4
   (design 3.2 (ii), reach 0) is not in the message's list: carried to R4 with 157a's list, the message stays design
   section 11's text; (d) rescan-o3g.md section 4 "no sixth path" reads "no fifth path" (cosmetic; the record is
   hashed and listed, not edited).
2. Own DEPARTUREs, each recorded at the time by lib dep, all read only, no retake:
   AL L42274 (a null-device redirect with a filler echo, a test -e loop printing an exists word, harness spills);
   AL L42358 (a process substitution in a header comparison after the running-stages write; one dep refused by its
   own clock rule, AL L42354-L42355 a pair with no DEPARTURE line; an attempt to give dep an event time ahead of the
   clock was blocked by the permission system before it ran and was not retried in that form);
   AL L42374 (a printf of PIPESTATUS in the mk-tree call);
   AL L42588 (the HASHCHECK FAIL at AL L42579 for b1/c3f-g/c/rows.tsv, which the cont list holds only through
   b1/c3f-g/c/hashes.txt, cont L10468; that hashes file HASHCHECKed OK at AL L42585 and its rows.tsv entry
   sha256sum -c OK).
3. Count/cite slips corrected by CORRECTION lines in the stage log: log line 28 (line 25's prediction cite).
4. The harness saved long read outputs outside sjl-rest2 (tool-results); read there, not written by the agent.

## 8. Facts for part B (the gated steps)

- Candidate: o3g 0d4460883911a0fed2708ecb2187071aa5168d23 (tree 788173ac), parent o3f f95342dc; b1/c3g/commit-id-o3g.txt
  23f031b6 ("3g<TAB>0d446088..."); message b1/c3g/message-3g.txt 6adedbf3; src sums 667ad0f7; paths fbdd0e69;
  deleted e3b0c442 (empty); no docs hop.
- B1_LIST_SHA256 a325089e7e7966b0e2bcd7fcdc468951ad61a3a2ab0550a15457a6a9b3e51ec6; admit-v13.tsv 57368f73 (no 3g row
  needed); records folder for the steps b1/c3g-g (absent now).
- A3_PREV = b1/c3f-g with the identity label map b1/c3f-g/label-map.txt ec12c563 (a..e-class-neg to themselves);
  **A3_ALLOW unset** (design-3g 10: 3d's form; no allow file filed; rb29/allow-prev-3g.draft.tsv header only stays a
  record). Commit id 3g (B1_COMMIT_ID=3g); B1_SNIPPETS snippets-d-82, B1_PROBES b1probes-86 at step d as at 3f.
- Step predictions (design-3g 9; any move against 3f stops, 98a and 131a):
  - a: equal to 3f row for row (f3242ad8); against $REF stop=0 note=1374 rows=213926.
  - b: equal (11ca1730), prepared hash unchanged; stop=0 note=700 rows=107196 (CaptureLayoutTests 11 and
    FreeNameScanTests 23 Passed, as c3g-diag-1 showed).
  - c: equal to 3f's c (94df923a, 7552); stop=0 note=0 rows=7552 if the timing test passes its first taking.
  - d: 0 moves against 3f (8537cb72; V039 "f", V041 "a", V042 "x" unchanged); stop=0 note=197 rows=111716; INFO 97.
  - e-eval-neg: equal (5321421e); stop=0 note=0 rows=694.
  - e-annexb-neg: equal (b4c9c12e); stop=0 note=0 rows=2102 (4 failed as at 3f).
  - e-class-neg: equal (da520194); stop=0 note=0 rows=5924 (33 failed as at 3f).
- Step c timing: no owner route for 3g (STEPC_OWNER_IDS 3c and 3e only); a timing-only fail-then-pass (or both
  failing) stops after the 35c rerun with **Q-155-127 in its on-stop form** (design-3g section 12): header "3g step c";
  blocks 3g's step d; text filled from check-step.txt and timing.txt (<ratio>x, <wide> ms vs <base> ms, the rerun
  duration); options "Host timing, continue (Recommended)", "Measure first", "Hold 3g"; the both-failed form puts
  "Measure first (Recommended)", "Retake step c once", "Hold 3g". Continuing after option 1 needs a v13 fix adding a
  3g stepc_owner row (drafted, never decided).
- After all seven are clean: commit-candidate o3f -> o3g (ff-only), bundle, backup (from the part A tip below).

## 9. Backup and close

(appended after the backup)

- Backup (part A close, not a stop): b1/notes/RB-30-impl-backup/ holds backup-message.txt efaffaf5, files.txt
  6e154c0f (178 paths), staged-sha256.txt 0aea960a, hygiene-no-push-1.txt afdf42a9 (hygiene OK), lsremote-before-push.txt
  42872b25 (tip cc8c5fab), backup-push.txt. Backup commit **062c42d07914bb1499314a0ca780eadea9e8bc7c** (tree 98503cb6,
  parents cc8c5fab and o3f f95342dc), pushed cc8c5fab..062c42d0 as a fast-forward; ls-remote equal; 178 files under
  sjl155-backup/, 0 wf-output; staging folder removed. b1/notes/plan.md gained backup-v13.sh line (now 44dff0b5).
- Close: a cont batch of the report, the backup records and the message body (log line after the BACKUP pushed line);
  running-stages.txt **keeps the RB-30 implementer row** (6f6a1d22) for part B (no stop); build tree and suite
  absent; gated.txt none; o3g 0d446088 dangling; sjl-15-5 = o3f f95342dc, never pushed.
- Not listed in the cont list: this report's later readers should hash it from the close batch; b1/notes/plan.md
  (changed by backup-v13.sh) and this log (changes until the stage ends) as before.

## 10. Part B: the gated steps and commit 3g (the part B implementer, with the recovery after the restart)

Written by the part B implementer. Sections 0-9 above are `b1/notes/RB-30-report.md` d421979a byte for byte (that file
is cont-listed at cont L10628, so this report is a new path: the planned DEPARTURE AL L43183). Stage log lines 69
onward (`b1/notes/RB-30-actions.log`, cited as "log Ln"); the shared v13 log is cited as "AL Ln". A first taking of
this task ran log L69-L105 (steps a to e-eval-neg, and the launch of e-annexb-neg); a container restart ended it, and
the recovery taking (ruling (ci), records e7dea9d2) ran log L106 onward. Sections 10.0-10.7 were written before the
closing backup push, 10.8-10.9 after it.

### 10.0 Result

- **COMMIT 3g MADE.** `commit-candidate-v13.sh` fast-forwarded `sjl-15-5` from o3f
  `f95342dc1617ad0c111dfcd3beb34be798c9c817` to o3g `0d4460883911a0fed2708ecb2187071aa5168d23` (tree 788173ac, one
  parent o3f): the gated object itself, never amended; 4 files changed, 210 insertions, 81 deletions. Not pushed.
  Record `b1/c3g-g/commit-candidate.txt` 054ea6b6 (log L126). 3g is the last 3x commit.
- **All seven gated steps ran under list a325089e with A3_ALLOW unset and came out exactly as predicted**, each equal
  row for row to commit 3f (cmp of rows.tsv: 0 bytes at every step). Step c passed its timing test at its first
  taking (14.779 s, timing.txt), so there was no c-35c rerun and no stop; Q-155-127 was not needed.
- **The restart:** c3g-e-annexb-neg's first launch (run 13830, 2026-12-17T18:41:58Z) was ended by a container restart
  with no exit line. The recovery (10.3) took it once in full afterwards, as predicted; nothing else was retaken.
- **Label map** `b1/c3g-g/label-map.txt` ec12c563 (the identity) and `label-map.sha256` f14c792a, written before the
  merge.
- **Bundle** `b1/bundle/sjl-15-5.bundle` 8d8ccfb3623018bde40fc17e4e1a55a42cc362bfc0be5bbcc86d4777073697e7
  (498067956 bytes), head 0d446088 refs/heads/sjl-15-5, by commit-candidate's own create, verify and mv step.
- No compile, development, diag or modules check was spent in part B. Budgets left for 3g: compile 5, development 2,
  diag 0, modules 0.

| step | runs.tsv | SUMMARY (check-step.txt) | rows.tsv | vs b1/c3f-g | reading |
|---|---|---|---|---|---|
| a | rc=0 wall=313.9s | `SUMMARY a stop=0 note=1374 rows=213926 rc=0` (4e6017bc) | f3242ad8 | cmp-equal | readings/a-reading.txt c9d33322 |
| b | rc=0 wall=330.1s | `SUMMARY b stop=0 note=700 rows=107196 rc=0` (ed3c68c1) | 11ca1730 | cmp-equal | readings/b-reading.txt e9ce0822 |
| c | rc=0 wall=231.0s | `SUMMARY c stop=0 note=0 rows=7552 rc=0` (fca3bc38) | 94df923a | cmp-equal | readings/c-reading.txt 625a373a |
| d | rc=0 wall=3045.8s | `SUMMARY d stop=0 note=197 rows=111716 rc=0` (5e388dd5) | 8537cb72 | cmp-equal (0 moves) | readings/d-reading.txt e879cf96 |
| e-eval-neg | rc=0 wall=516.1s | `SUMMARY e-eval-neg stop=0 note=0 rows=694 rc=0` (671dfdf2) | 5321421e | cmp-equal; = `$REF` | readings/e-eval-neg-reading.txt 7c6992b6 |
| e-annexb-neg | rc=0 wall=1563.8s | `SUMMARY e-annexb-neg stop=0 note=0 rows=2102 rc=0` (99627904) | b4c9c12e | cmp-equal; = `$REF` | readings/e-annexb-neg-reading.txt 5c97a254 |
| e-class-neg | rc=0 wall=3781.5s | `SUMMARY e-class-neg stop=0 note=0 rows=5924 rc=0` (d1897983) | da520194 | cmp-equal; = `$REF` | readings/e-class-neg-reading.txt bac835ea |

Each step's hashes.txt checks (`sha256sum -c --quiet`: 0 lines): a a0acdc01, b d6b7c527, c 1e509aea, d 9b9f1694,
e-eval-neg 0ec7948f, e-annexb-neg 59788f9b, e-class-neg b3c883c0.

### 10.1 Re-entry, departures, S-7 and filing (first taking, log L69-L77)

- Re-entry (log L70): every value matched the brief (cont 2a24b0b6 10370; backup tip 062c42d0 by ls-remote; sjl-15-5 =
  o3f, clean; o3g dangling with its message, paths and tree; gated.txt none 2026-12-17T16:48:41Z; launch-events.log
  382 lines; actions-v13.log 42708 lines).
- Late and own departures AL L42716, L42719, L42722; the stray `b1/c3g/work/zz` (e711ef82, unlisted) removed after its
  sum was tested (SI-V1; log L71).
- READING (log L72): A3_ALLOW unset (design-3g 10), no allow file filed; rb29/allow-prev-3g.draft.tsv stays a
  header-only record.
- Filing (log L73): `b1/c3g-g/commit-id.txt` 23f031b6 (a byte copy of b1/c3g/commit-id-o3g.txt), the S-7 copy
  6f6a1d22, dated copies of b1/notes/plan.md and the stage log, and a no-at-sign copy of actions-v13.log L1-L42708.
- First cont batch (log L74, SI-1) before running-stages was rewritten and before the first launch: cont 82b46b41
  10377. running-stages.txt then held the RB-30 part B row (log L76, e8b61a6f).

### 10.2 The gated steps (log L78-L105 and L115-L124)

- Launch form (log L79): `env -C <abs>/s155 -u A3_PREV_LABEL -u A3_A_LABEL -u A3_ALLOW -u B1_LABEL -u B1_DEV_SNIPPETS
  B1_LIST_SHA256=a325089e... B1_STAGE=RB-30 A3_PREV=<abs>/b1/c3f-g B1_COMMIT_ID=3g B1_PROBES=<abs>/b1/inputs/b1probes-86
  B1_SNIPPETS=<abs>/b1/inputs/snippets-d-82 bash <abs>/v13/scripts/launch-v13.sh c3g-<step> <step> 0d446088...
  <abs>/b1/c3g-g/<step>`, after the pair lib+launch-v13.sh; a PREDICTION line before each launch; one foreground
  wait at a time ((lxxv)); cleanup-v13.sh after each.
- **a** (log L78-L82): 1374 NOTE lines against `$REF` only (equal to 3f's), 0 prev= lines.
- **b** (log L83-L87): 700 NOTE lines against `$REF` only; CaptureLayoutTests 11 and FreeNameScanTests 23 Passed.
- **c** (log L88-L92): the timing test passed its first taking; rows equal to 3f's c (94df923a, 7552).
- **d** (log L93-L97): 0 moves against 3f; NOTE 197 (3f's 197 ref= lines; 3f's 3 prev= lines are gone); INFO 97 (all
  d|b1probe lines, 0 prev=), the two 140a-list MATCH lines naming commit 3g; V039 'f', V041 'a', V042 'x' unchanged.
- **e-eval-neg** (log L98-L102): 660 passed, 34 skipped, equal to 3f and `$REF`.
- **e-annexb-neg**: the first launch (log L103-L105) was lost to the restart (10.3). Its full taking (log L115-L120):
  4 failed (block-decl-func-skip-arguments.js and script-decl-lex-collision.js, original and terser), 1999 passed,
  99 skipped; run_test262 rc=1 as at 3f.
- **e-class-neg** (log L121-L124): 33 failed (the same keys as 3f, c611893b; class-name-static-initializer-default-
  export.js original failed, R-3f-2), 5144 passed, 747 skipped; run_test262 rc=1 as at 3f.
- Every step: check-stops.tsv 0 bytes; WARNINGS new=0; build-warnings.txt 0 bytes; frozen 5 OK; Frontend freeze OK;
  archive 0d446088 tree 788173ac; env.txt with A3_ALLOW=unset, A3_PREV=<abs>/b1/c3f-g, commit id 3g from
  b1/c3g-g/commit-id.txt 23f031b6, parent f95342dc.

### 10.3 Recovery after the container restart (ruling (ci); log L106-L118)

Each step under a DEPARTURE written at the time, in spec order (the RB-4 precedent, record L971):

1. **No live run** (log L107): B1_LIST_SHA256 exported again; lib, procs-v13.py, lib then live, 0 bytes (AL
   L42990-L42992); pgrep -xc of dotnet, node, MSBuild, VBCSCompiler, python3, run_test262, flock, timeout 0 each;
   cont-check OK 82b46b41 10377 (equal to the part B first batch). Nothing killed.
2. **cleanup plan** (log L108): `cleanup-v13.sh --plan` (b1/c3g/work/recovery-cleanup-plan.txt 30215f63): would
   remove the build tree (1615 MiB) and the absent suite.
3. **Stale gated.txt** (log L109; DEPARTURE AL L43002): from `c3g-e-annexb-neg 13830 2026-12-17T18:41:58Z`
   (95c32d27) to `none 2026-12-17T18:48:23Z` (eedfada4); gate.lock free by flock -n.
4. **cleanup** (log L110; DEPARTURE AL L43005): removed /home/user/js-sjl155-build (1615 MiB); suite absent
   (b1/c3g-g/cleanup-recovery-e-annexb-neg.txt 482ea310).
5. **The partial folder** (log L111; DEPARTURE AL L43010): b1/c3g-g/e-annexb-neg (16 files, no rows.tsv,
   check-step.txt or hashes.txt; its last records run-step.log 'run e-annexb-neg' 18:43:09Z and disk.log to
   18:44:53Z) moved unchanged to `b1/c3g-lost/e-annexb-neg.interrupted-20261217T184852Z`, its files listed first in
   b1/c3g/work/e-annexb-neg-interrupted-files.sha256 5dabd927 (-c 0 failures after the move); INTERRUPTED-NOTE.txt
   80c8936f is the only file added.
6. **The folder set** (log L112): commit-candidate reads only <commit folder>/<step> for each step and the last exit
   line per label; check-step reads its own folder and A3_PREV's; so b1/c3g-lost is never read.
7. **Recovery cont batch** (log L113): the plan, the cleanup record, the file list, the 17 files of the lost folder
   and a dated copy of this log (lines 1-112): cont 807e8efb 10398.
8. Then c3g-e-annexb-neg was taken once in full (its first full taking; launcher 3683, run 3704, 18:51:26Z to
   19:17:30Z), then c3g-e-class-neg. v13 refused no recovery step.

### 10.4 commit-candidate, label map, bundle (log L124-L129)

- **Before it** (log L124): message-3g.txt 6adedbf3, paths.txt fbdd0e69, deleted.txt e3b0c442 and
  b1/c3g-g/commit-id.txt 23f031b6 HASHCHECK OK (AL L43160-L43171); live empty (AL L43172-L43174); gated.txt
  `none 2026-12-17T20:21:40Z`; each step's last exit line rc=0. The PREDICTION line (log L125) came first.
- **The call** (RB-28's form): `commit-candidate-v13.sh <abs>/b1/c3g-g 0d446088... f95342dc... 788173ac...
  <abs>/b1/c3g/message-3g.txt <abs>/b1/c3g/paths.txt <abs>/b1/c3g/deleted.txt --folder
  Broiler.JS/Broiler.JavaScript.Compiler/ --no-backup`, with B1_LIST_SHA256=a325089e, after the pair
  lib+commit-candidate (AL L43175-L43176). `COMMIT-CANDIDATE OK` (20:22:42Z to 20:22:46Z).
  - `step <s>: <s> rc 0, hashes, env and exit line OK` for all seven steps; no carry and no owner route.
  - msgcheck rc=0; `pathguard f95342dc..0d446088: 4 changed, 4 declared (incl. 0 deleted)` rc=0; greps rc=0; frozen
    OK 5; Frontend freeze OK.
  - Label map ec12c563 and its sum f14c792a written before `git merge --ff-only`: `Updating f95342dc..0d446088`,
    `Fast-forward`, `4 files changed, 210 insertions(+), 81 deletions(-)`.
  - Bundle `.new is okay`, then 8d8ccfb3, head 0d446088. b1/bundle holds only that file.
- **After it:** worktree on sjl-15-5 = HEAD = 0d446088, rev-list --parents 0d446088 f95342dc, porcelain --ignored 0;
  main checkout 18345e2b, porcelain 0.
- **Cont batch** at 2026-12-17T20:23:28Z (log L129), 33 files: the cleanup record before a; per step its hashes.txt,
  reading and cleanup record; commit-candidate.txt, label-map.txt and label-map.sha256; the eight launch outputs.
  Cont list 00f272a2 (10431). HASHCHECK OK 33 of 33.

### 10.5 Not taken

- No step retaken but the lost e-annexb-neg run (ruling (ci)); no c-35c rerun (none was needed); no allow file; no
  admit change; no hashed or frozen file edited (RB-30-report.md d421979a is unchanged; this report is a new path).
- No by-hand dotnet or node; no by-hand read of config-v13.sh; no fetch (ls-remote only); no background loop or poll;
  no wrapper script file; no check-step by hand; no by-hand v13 call during a live gated run.
- No push of sjl-15-5, no PR and no CI. The only worktree move was commit-candidate's own `git merge --ff-only`.
- No owner question: Q-155-127 not needed, Q-155-129 unused (NEXT_Q stays Q-155-129), Q-155-106 reserved.

### 10.6 Departures and slips of part B

Each was recorded by `lib dep` (pair lib+lib first), between runs.

1. **AL L42716, L42719, L42722** (first taking; late and own): the part A verifier's slips (SI-V1), the paper check's
   three read-only slips, and the first taking's own slips (two bare echo separators, early reads, harness spills).
2. **AL L42997** (recovery, late): a pgrep -c -f by full command line, where the brief says by name only (read only).
3. **AL L43002, L43005, L43010** (recovery, at the time): the gated.txt reset, the cleanup after a run with no exit
   line, and the move of the partial folder (10.3).
4. **AL L43083** (recovery, late): a printf of a lone newline as a separator; a malformed time form in log L112
   (corrected by log L114); an unused shell variable.
5. **AL L43183** (recovery, late and planned): an echo of PIPESTATUS after the commit-candidate pipe (a status-only
   print); and this report's new path.

Slips recorded in the log without DEPARTURE lines: log L100's malformed time form (corrected in log L101); log L115's
truncated time form for the `$REF` read (corrected by log L116); readings/e-annexb-neg-reading.txt doubles the words of
its run_test262 line (the rc file holds the whole sentence; the value is rc=1, as its RESULT line says).

No gated result depends on any item above, and no retake is proposed.

### 10.7 Session points (none decided here)

- **SP-1:** accept the part B departures above (10.6) with no retake, and the recovery (10.3) under ruling (ci).
- **SP-2:** take commit-candidate's own bundle step as the bundle anew (8d8ccfb3, head 0d446088), as for 3d to 3f.
- **SP-3:** the report of record for RB-30 is `b1/notes/RB-30-report-B.md` (sections 0-9 = RB-30-report.md d421979a,
  then section 10). The next stage's first batch lists it and the stage log as they finally stand, and a dated copy
  of `b1/notes/plan.md` (backup-v13.sh appends to it).
- **SP-4:** b1/c3g-g is commit 3g's record and the A3_PREV of the next commit; its label map ec12c563 is the identity.
  The lost folder b1/c3g-lost/e-annexb-neg.interrupted-20261217T184852Z stays a listed record and is not a step answer.
- **SP-5:** the items 156a-159a send on (114a-M4 to the first commit that changes the parse goal; the R-3d-4 group,
  the two unsafe instrument-count residuals of 157a and the eval-chain items to commit 10; R-3e-9's family to commits
  4-9) stay open; 3g took none of them.
- **NEXT_Q:** none pending; Q-155-129 is the next new number; Q-155-127 stays the drafted on-stop form for 3g's step c
  (not needed); Q-155-106 reserved.

### 10.8 Backup and close (log L130-L142)

- **Close order ((liv) SI-2):** the pair lib+lib, then HASHCHECK of `trailers.txt` OK 46abfaae (AL L43290-L43292,
  20:25:44Z), then the message `b1/notes/RB-30-B-backup/backup-message.txt` 77018528 (19 lines; its last two lines
  cmp-equal to trailers.txt; 0 body lines matching `b1/`, an at-sign, `c-35c`, `dev-` or `c3g-`).
- **Step-file names compared with commit 3f's backup list before staging ((liv) SI-3):**
  `b1/notes/RB-30-B-backup/stepfile-compare.txt` 95ea9656. 3f had 212 step-folder files; this list has 214. Absent
  here: allow-prev.txt (no allow file at 3g) and 3f's three read/ copies. Here only: cleanup-recovery-e-annexb-neg.txt
  and this stage's five read/ copies. Per step the counts equal 3f's (a 14, b 21, c 15, d 97, each e step 14,
  readings 7).
- **File list:** `files.txt` 7f05bc63, 250 paths, 0 wf-output paths: b1/c3g-g's 214, the paper check, 16 files of the
  lost folder, four b1/c3g/work records, the eight launch outputs, this report, the stage log, plan.md, the cont list
  and three backup records.
- **Restaged once** (PLANNED DEPARTURE AL L43301): the first hygiene run (`hygiene-no-push-1.txt` 0c23610a) passed
  with the warning `command substitution: ignored null byte in input`, from the lost folder's `build.log.gz` (the
  only binary file of the first list, c43b858a, 251 paths), whose content the scan cannot read. That file was taken
  out of the list (commit 3f's selection leaves build.log.gz out of every step folder) and the staging folder was
  made again. The second run `hygiene-no-push-2.txt` afdf42a9 gave hygiene OK with no warning.
- **Staged:** 250 files, each cmp-equal to its source, the path set equal to files.txt; `staged-sha256.txt` aca77d89.
  The staged log is the stage log's lines 1-134 (3fdd0829); the staged report is 58a058a6 (sections 0-10.7); the
  cont list 00f272a2 (10431 entries); plan.md 44dff0b5.
- **Push:** ls-remote before it gave 062c42d0 (`lsremote-before-push.txt` a347e89b). `backup-v13.sh` rc 0
  (`backup-push.txt`; stderr `backup-push-stderr.txt`: the remote's moved-repository notice and the push line
  `062c42d0..b1b2c538`).
  - Backup commit **b1b2c5385a0e819b85edd3194f5896ba9c69ae9d**, tree d18808b7. Its parents are 062c42d0 and o3g
    0d446088 (sjl-15-5's head).
  - A fast-forward 062c42d0..b1b2c538 (merge-base --is-ancestor OK); ls-remote afterwards was equal.
  - The tree holds 250 files, all under `sjl155-backup/`, with 0 wf-output paths. Every blob equals staged-sha256.txt
    (`tree-sha256-check.txt`, cmp 0 bytes), and the message is cmp-equal to backup-message.txt.
  - The staging folder was removed after the checks.
  - backup-v13.sh appended its line (20:28:00Z) to `b1/notes/plan.md`, which now reads 019a23f7 (73 lines).
- **Close cont batch** at 2026-12-17T20:29:03Z: the ten RB-30-B-backup records, the three step-file helper lists and
  the in-stage S-7 copy `b1/notes/RB-30-B-close-running-stages-e8b61a6f.txt`.
  - Cont list **aa6d29c37294c4ce2e8e9d9f32343d746360c6a6675d080e028d6bf87fc5664c** (10445 entries).
  - HASHCHECK OK 14 of 14 (AL L43311-L43359).
- **running-stages.txt** reads `none 2026-12-17T20:29:20Z` (4f2fb731).
- **Left for the next stage's first batch:** this report (`RB-30-report-B.md`) and the stage log as they finally
  stand, and a dated copy of `b1/notes/plan.md` (019a23f7).
- **Departures of the close:** AL L43295 and L43307 (two python3 calls run without a cwd under sjl-rest2; malformed
  time forms in log L130, corrected by log L131), AL L43301 (the planned restage). The first close-batch call stopped
  at its own count loop (a grep -c of 0 gave rc 1) after only the S-7 copy; redone (log L140). Log L136's L43305 reads
  L43307 (corrected by log L140). None touched a gated file, the commit or the backup.

### 10.9 Final state (log L143)

- **sjl-15-5 = 0d4460883911a0fed2708ecb2187071aa5168d23 (commit 3g)** in `/home/user/js-sjl155`. The worktree is
  clean, and the branch has never been pushed.
- **Main checkout:** 18345e2b, porcelain 0. Broiler.VM: 731c0afc, porcelain 0.
- **Backup branch** `claude/busy-lamport-m3yprr-sjl155-backup` = b1b2c538. Bundle `b1/bundle/sjl-15-5.bundle`
  8d8ccfb3, head 0d446088.
- **Machine:** gated.txt `none 2026-12-17T20:21:40Z`; launch-events.log 405 lines. Nothing is live: no build tree,
  suite, staging folder or process. One leftover: `b1/logs-v13/.measure-c3g-e-annexb-neg.opUeYL` (0 bytes, the lost
  run's measure file from 18:41:58Z), left in place as RB-4 left its `.measure-refv-d` file.
- **actions-v13.log for part B (both takings):** L42709-L43364 hold 526 V13CHECK, 118 HASHCHECK and 12 DEPARTURE
  (L42716, L42719, L42722, L42997, L43002, L43005, L43010, L43083, L43183, L43295, L43301, L43307), with 0 FAIL or
  REFUSED.
- **Commit folder `b1/c3g-g`** is the commit's record: all seven steps, commit-id.txt, commit-candidate.txt and the
  identity label map ec12c563 (listed); seven readings and the cleanup records. It is ready to be the next commit's
  A3_PREV. The lost run's folder is `b1/c3g-lost/e-annexb-neg.interrupted-20261217T184852Z` (listed, not an answer).
- **Owner questions:** none pending, none drafted. Q-155-129 is the next new number; Q-155-127 was not needed;
  Q-155-106 stays reserved.

### 10.10 Part B review fixer (corrections, late departures)

The part B review had three lenses (moves, gate-procedure, commit-and-hygiene). Every finding holds. None moves a
result: there is no stop, no re-run, no code change and no owner question. The text above is not edited; this section
corrects it.

- **Corrections to this report (finding G4: line citations off by two).** In the stage log, line 126 is the check
  before commit-candidate, line 127 its PREDICTION and line 128 COMMIT 3g MADE. So:
  - 10.0's "`b1/c3g-g/commit-candidate.txt` 054ea6b6 (log L126)" reads (log L128).
  - The heading "10.4 commit-candidate, label map, bundle (log L124-L129)" reads (log L126-L129).
  - "Before it (log L124)" reads (log L126).
  - "The PREDICTION line (log L125)" reads (log L127).
  - The stage log's own line 128 ("AS PREDICTED (line 125)") is corrected by a CORRECTION line in that log.
- **Correction to 10.6 (finding G1).** The slip list of 10.6 and 10.8 is not complete. These slips of the recovery
  taking are now recorded late as DEPARTURE AL L43367:
  1. 2>&1 inside a command substitution in four calls. Two of them wrote the readings
     `readings/e-annexb-neg-reading.txt` 5c97a254 and `e-class-neg-reading.txt` bac835ea. The other two are the
     folder-set reading (log L112) and the rows.tsv comparison behind 10.2.
  2. A double-bar true filler in the count loop of the redone close cont batch (log L141).
  3. The transient file `files-2.txt` in the restage (log L136), which AL L43301 does not name.
  4. The first close call, which stopped mid-chain after the S-7 copy and had no DEPARTURE.
  5. The python cwd slips L43295 and L43307, recorded only after further by-hand v13 calls.
- **No value changes.** The fixer re-read every count with no stderr redirect: at all seven steps, hashes.txt -c
  gives 0 lines and rows.tsv cmp against b1/c3f-g gives 0 bytes. The close batch's HASHCHECKs are 14 of 14 OK.
- **Reviewers' own slips** (read-only roles; nothing written; two calls refused by the permission system ran
  nothing) are recorded late as AL L43370 (moves), L43373 (gate-procedure) and L43376 (commit-and-hygiene). The
  fixer's own slips are AL L43379. AL L43382 (planned) keeps running-stages.txt at `none 2026-12-17T20:29:20Z`
  through the fixer.
- **AL L43365-L43382:** 12 V13CHECK OK and 6 DEPARTURE, with 0 FAIL or REFUSED.
- **Other nits, unchanged here:**
  - The doubled run_test262 words of readings/e-annexb-neg-reading.txt line 24 (already in 10.6; its value is rc=1).
  - The lost run's measure dot-file `b1/logs-v13/.measure-c3g-e-annexb-neg.opUeYL` (0 bytes; made by the v13
    launcher; left in place).
  - This report and the stage log are not yet in the cont list at their final state (10.8).
- **SP-1** now also covers the late departures AL L43367-L43382, with no retake.
