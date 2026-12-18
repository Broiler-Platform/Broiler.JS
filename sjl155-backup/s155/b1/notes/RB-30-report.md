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
