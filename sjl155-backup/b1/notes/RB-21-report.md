# RB-21 report: commit 3e's candidate o3e (SJL-15.5 B-1 redo)

Stage RB-21, B1_STAGE=RB-21. Source writer: log lines 1-17. Its correction-1: lines 18-23. Implementer step (this
report): log lines 24 on. Log: `b1/notes/RB-21-actions.log`. Records: `b1/c3e`, `b1/dev/c3e-dev1*`. Paths are relative
to `s155/`. No gated step a-e ran. No allow file was filed. Nothing was committed, no branch moved, and nothing was
pushed except the closing backup (section 11).

## 0. Outcome

- **Candidate o3e** = `9c7a5ddaacead9d2ae993404b62abda1e0d6ac7a`, tree `92225fbdff0ee304d7328689e3f443a1ae07bece`,
  single parent o3d `34e40da4a6091e5935650fb0a2aa585e0d5e4225`, dangling. Made by mk-tree-v13.py, index-free, from
  `b1/c3e/src` (14 files, sums `src-sums-o3e-c1.txt` 2bf4345e). Message `b1/c3e/message-3e-c1.txt` a103d0bd. Source:
  log line 42; `b1/c3e/mk-tree-o3e.txt` 8d4afe08; `b1/c3e/commit-id-o3e.txt` 92910c1c.
- **Every check came out as predicted.** No stop and no owner question.
  - c3e-diag-1 (o3d, the base) ran clean. 23 of 29 rows gave the design's inferred o3d answer. Four did not (3e-02,
    3e-08, 3e-09, 3e-22) and two were open (3e-23, 3e-29). All six were recorded and read under the rule the PREDICTION
    stated (section 2). None changed a relation the design states for 3e, so none is a design revision.
  - mk-tree and the guards: as predicted; the path guard ran with `--allow-prefix scripts/performance/tests/` and no
    `--folder` (143a; section 3).
  - c3e-compile-1: 0 warnings, 0 errors.
  - c3e-dev1: CLEAN. devcmp against c3d-dev1 shows exactly the design's predicted differences: the seven snippet moves
    of design 7.3 and the ff2-arrow-destructured probe move, all toward node.
  - The architecture test passes at o3e (5 of 5).
  - c3e-diag-2 (o3e): 29 of 29 rows at the predicted answer; the 12 predicted to move moved toward node, and the 17
    predicted byte-equal to c3e-diag-1 are byte-equal.
- **Checks spent for 3e:** compile 1 of 6, development 1 of 3, diag 2 of 2, modules 0.

## 1. Re-entry, S-7, the batch before mk-tree, running-stages (log lines 24-31)

- **READING** first (line 24), then **RE-ENTRY** (line 25; 2026-12-16T15:31:45Z-15:31:52Z). Every sum was as the brief
  states: records 64de6470; design dbd571f5; response d8e7df6c; rb20 MANIFEST 5f49d3f7 (-c 0 not OK); snippets-3e
  MANIFEST 0c51ca18 (-c 0 not OK); node answers de8bfbd0; D1 file d35b286c; staged allow file 26912362; B1REF list
  d4a690f4; trailers 46abfaae; v13 list ce7bddb5 (-c 0 not OK); MANIFEST 69a6ef19; src -c against 2bf4345e 0 not OK.
  Cont list 0360771f, 5066 entries, cont-check OK (actions-v13.log L23775-L23776).
- **State.** Worktree sjl-15-5 = o3d, status 0 lines; broiler.js 18345e2b and Broiler.VM 731c0afc clean; gated.txt
  'none 2026-12-16T10:57:51Z'; free 46779 MiB. ls-remote (no fetch): backup 1bdda7eb (= the fix-12 tip), main
  18345e2b, no sjl-15 ref.
- **S-7** (line 27): running-stages.txt ffeaee45 copied to `b1/c3e/read/RB-21-impl-running-stages-ffeaee45.txt`.
- **Batch 2026-12-16T15:33:10Z** (line 28; sums corrected by line 30): 60 files, the S-7 copy, the 14 src files, the
  source writer's and correction-1's records, the 14 o3d read copies and the work scripts with their outputs. Cont list
  after: 3978bcc5, 5126 entries. HASHCHECK OK 60 of 60 (L23797-L23976).
- **running-stages.txt** rewritten with first column RB-21, naming the implementer step: 66ad443b (line 31).

## 2. c3e-diag-1: the 29 drafts on o3d's build (144a, the base) (log lines 32-40)

- **Command file** `b1/c3e/diag-1-command.txt` c3e154bf (line 33). It is c3d's `diag-1-command.txt` 8ee789b3 with 14 of
  its 50 segments changed: the label, the out folder, the commit (o3c -> o3d), the snippet folder `rb20/snippets-3e`,
  the 29 names in MANIFEST order and the count 29.
- **PREDICTION** at line 34, naming each row's inferred o3d answer from expected-rows.tsv column 5. Line 35 corrects a
  typed time in it (the prediction is unchanged).
- **Run** (launch at line 36): rc 0; gate PASS 15:35:21Z; wall 123.1 s; 'c3e-diag-1 build=0 snippets=29 shutdown=0
  warnings=0 errors=0'; diagnostics 0 lines; sums 29 OK; hashes.txt 5d390ccc, -c OK.
- **Reading:** `b1/c3e/diag-1-reading.md` b4340fce (107 lines; line 38).
  - Every out file holds two lines and ends '# exit=0'. No abort or System exception line appears.
  - 23 rows gave the inferred o3d answer.
  - **Four rows did not give the inferred o3d answer:**
    - **3e-02** gave `object|object|[object Arguments]`; the design inferred `undefined` for field 1. 3e is predicted
      at node on all three fields, so what diag-2 must show is unchanged.
    - **3e-08** gave `TypeError:object|function`. outer() prints one error-name field: the inferred
      `undefined|TypeError` could not be printed by this draft. outer2() gives `object|function`: the edition's and the
      model's first field (design L575-580); the design inferred node's `undefined`. 3e moves outer() only (row "toward
      (first part)"; design 3.4) and none of the node-not-edition shapes (L575-580 names this field). So diag-2 must
      show `function|fe:object|function`.
    - **3e-09** gave `1,2|number,3`; node and the inferred answer are `1,2|undefined,3`. The design predicts 3e
      unchanged against 3d (7.2; L685: "moved" against `$REF` only), so diag-2 must show o3d's `number`.
    - **3e-22** gave `ReferenceError`, node's answer; the design inferred `undefined`. 3e is predicted at node, the same
      value, so this row does not move against diag-1.
  - **Two open rows:** 3e-23 gave `function` (node `undefined`); 3e-29 gave `e|top|set|set` (node's).
  - o3d is at node's answer on 16 rows and away on 13.
- **Read under 144a and the brief:** these are recorded and read, not a stop. None changes a relation the design states
  for 3e. Two predicted values (3e-08's outer2 field, 3e-09's g field) follow the base, each by the design's own
  statements. The diag-2 table was fixed in diag-1-reading.md before its PREDICTION (section 6).
- **Cleanup and batch.** Cleanup by `cleanup-after-diag-1.txt` 24ac1f3b. Batch 2026-12-16T15:40:38Z (line 40); cont
  list after: 43be5113, 5134 entries.

## 3. The candidate o3e: mk-tree and guards (log lines 41-42)

- **PREDICTION** (line 41). It re-read the src diff counts (+344/-288), o3d's tree and git grep counts at o3d in the
  call before it.
- **mk-tree** used R2's chain: lib, lib, the pair lib+mk-tree-v13.py, lib (L24096-L24100, all OK). Then clean-env
  python3 -I -B mk-tree-v13.py with its seven options, output to `mk-tree-o3e.txt`: rc 0, '14 OK'.
  - mk-tree-v13.py takes exactly seven options (L101-103), so 143a's `--allow-prefix` belongs to the path guard.
- **Checks on the object:**
  - one parent, o3d; dangling (branch --contains 0);
  - message body cmp-equal to message-3e-c1.txt;
  - 0 blob mismatches against src (hash-object --no-filters); the test keeps mode 100644;
  - worktree HEAD and status unchanged before and after.
- **`o3e.diff`** 67672e9d (1225 lines): 14 M; the sorted names cmp-equal paths.txt; 13 under the compiler folder and
  `scripts/performance/tests/test_phase3_architecture.py`. git numstat +344/-288, equal file by file to
  src-vs-o3d-c1.diff's diff -u counts.
- **git grep at o3e** over Broiler.JS and scripts: ParametersContainDirectEval 0, BodyContainsDirectEval 0,
  MentionsArguments 0 (o3d: 4, 4 and 6 hits). Under docs/ they keep 1, 1 and 6 files: evidence records, unchanged.
  DirectEvalOrWithWithin: CreateFunction 5, ModelFacts 3, Resolutions 1, the test 1 (its new assertion).
- **Guards** (L24101-L24109, all OK):
  - pathguard `--allow-prefix scripts/performance/tests/`, no `--folder`: '14 changed, 14 declared (incl. 0 deleted)'
    rc 0 (`pathguard-o3e.txt` 5cc66583). `--folder Broiler.JS/Broiler.JavaScript.Compiler/` would report the 14th path
    OUTSIDE-FOLDER (pathguard L46); under 143a the commit is no longer limited to that folder.
  - greps: all five none, rc 0 (`greps-o3e.txt` d37857b3, cmp-equal to o3d's);
  - msgcheck: (1)-(5) OK, labels none, rc 0 (`msgcheck-o3e.txt` e1302130).
- **Line ends:** `line-ends-o3e-c1.txt` (RESULT OK) holds for the blobs, since the blobs equal src.

## 4. c3e-compile-1 (log lines 43-50)

- **Command file** `compile-1-command.txt` ded94dc1: c3d's 100a2133 with the commit, the label (8 places) and the out
  folder changed, 10 of 44 segments.
- **Batch** 2026-12-16T15:42:44Z (line 44). Cont list after: 815118f6, 5141 entries.
- **PREDICTION** at line 45, launch at line 46. Result: rc 0, wall 121.3 s.
  - 'c3e-compile-1 rcs: Broiler.JavaScript=0 Broiler.JavaScript.Compiler.Tests=0 Broiler.JavaScript.Parser.Tests=0
    Broiler.JavaScript.Integration.Tests=0 shutdown=0 warnings=0 errors=0';
  - diagnostics 0 lines; hashes.txt 351ff339. As predicted.
- **Cleanup and batch.** Cleanup by `cleanup-after-compile-1.txt` 38cea1ea. Batch 2026-12-16T15:45:33Z (line 50); cont
  list after: fbcad534, 5144 entries. That batch also HASHCHECKed the dev inputs: the D1 file d35b286c, answer 140a's
  B1REF list d4a690f4, c3d-dev1 hashes, its devcheck 3fd39595, and the snippets-d-82 and b1probes-86 MANIFESTs.

## 5. c3e-dev1 and the architecture test (log lines 51-60)

- **PREDICTION** at line 51.
- **Launch** at line 52: launch-v13.sh dev-c3e-dev1, B1_STAGE=RB-21, snippets-d-82, b1probes-86, out `b1/dev/c3e-dev1`.
- **Wait** in (lxxv)'s form (lines 54-55). Exit rc=0 at 15:52:09Z; wall 312.0 s; no gate wait.
  - hashes.txt 1215fef4 -c OK; check-step 'SUMMARY dev stop=0 note=0 rows=0 rc=0'; build warnings 0; sdk 10.0.405.
- **B1REF route** (fix 12 session item 2; line 56): after the exit line, pair lib+lib then `b1ref-ext-check 3e`:
  'b1ref-ext OK commit 3e: answer 140a's list ... d4a690f4... (pinned) ...; in the cont list recorded at
  2026-12-16T15:46:57Z, by 2026-12-16T15:46:57Z (the first launch of a commit after 34e40da4...)', not 'now'
  (`b1/c3e/b1ref-ext-check-3e.txt` 48f2355d). The devcheck read `--b1ref-list "$(lib-v13.sh b1ref-list-for 3e)"`.
- **devcheck** (`b1/dev/c3e-dev1-devcheck.txt` 837c74e0), with the D1 file d35b286c and --commit-id 3e: **Result:
  CLEAN.**
  - 26 DECISIVE and 106 EXPECT EQUAL, among them 3a-10 `function|undefined`, 3a-21 `param|undefined`, 3a-38 `number`
    and 3a-41 `object|function`.
  - 17 DIAG: fk-arrow-simple, fk-arrow-non-simple and fk-async-arrow `1,number`; key-in-heritage `heritage`; 3b-17
    `function:2`; the other 12 as at c3d-dev1.
  - b1 probes: 86 MATCH, 0 DIFF, 0 read against the reference (ff2-arrow-destructured reads 5 against its manifest).
  - Exception lines 0; build warnings 0.
- **V-1:** all 82 snippet outputs end '# exit=0'. 3b-17 no longer throws.
- **devcmp** against c3d-dev1 (`b1/dev/c3e-dev1-devcmp-c3d-dev1.txt` 7388ecca): rc 1, DEVCMP DIFFERENT with exactly
  ten DIFFERENT lines:
  - the seven predicted snippet outputs: s12-function-kinds, 3a-38, 3a-10, 3a-21, 3a-41, s12-offset-key, 3b-17;
  - probes-b1.txt, probes-b1/answers.tsv and probes-b1/transcript.txt.
  - 75 snippet outputs, probes-b1/program.js and probes-bundle/* (3) are EQUAL.
- **Read by hand:**
  - each moved output's sha256 equals its allow row's new sum (42ca4934, a4c247b0, 459260f6, 8cecb1e0, 88af83a2,
    1a08351a, f976bca2); the first six are cmp-equal to the design's predicted outputs.
  - answers.tsv and transcript.txt differ only on the ff2-arrow-destructured line (undefined -> 5).
  - probes-b1.txt differs on that line and on its count line ('# MATCH 85' -> '# MATCH 86'). The count follows from
    the same move; the PREDICTION named the ff2 line only.
- **Architecture test** (lines 59-60; not a budgeted check): the 7 files it reads were extracted from o3e under
  `b1/c3e/work/arch-o3e` (git archive, the worktree untouched). `python3 -I -B ... test_phase3_architecture.py -v` gave
  rc 0, 5 tests ok, 'OK' (`work/arch-test-o3e.txt` 91ef8157).
- **Cleanup** by `cleanup-after-dev1.txt` dbbbbb05.

## 6. c3e-diag-2 on the final candidate, and the row-by-row compare (log lines 61-68)

- **Command file** `diag-2-command.txt` 277b7524: diag-1's file with only the commit (o3d -> o3e), the label and the
  out folder changed, 11 of 50 segments.
- **Batch** 2026-12-16T15:54:07Z (line 62). It also listed the dev records, the launch record, the b1ref-ext-check
  output and the architecture test with its 7 inputs. Cont list after: dfa16309, 5159 entries.
- **PREDICTION** at line 63, from diag-1-reading.md's table: 12 rows differ from diag-1, each toward node; 17 rows are
  byte-equal.
- **Run** (launch at line 64): rc 0, wall 100.9 s; 'c3e-diag-2 build=0 snippets=29 shutdown=0 warnings=0 errors=0';
  diagnostics 0 lines; sums 29 OK; hashes.txt ff56b070.
- **Compare:** cmp -s of each out file gave 12 differ and 17 same. `b1/c3e/diag-2-reading.md` 76ad3315 (55 lines)
  asserts every answer and every cmp result against the prediction.
  - Rows that moved toward node: 3e-01, -02, -05, -08 (outer() only), -15, -16, -17, -21, -23, -25, -26, -27.
  - o3e is at node's answer on 27 rows (o3d: 16). It is away from node on 2: 3e-08's outer2 field `object` (the
    edition's) and 3e-09's g field `number` (as at o3d).
- **No unpredicted difference**, so under 144a there is no design revision and no stop.
- **Cleanup and batch.** Cleanup by `cleanup-after-diag-2.txt` 16986762. Batch 2026-12-16T15:57:04Z (line 68); cont
  list after: 517283d5, 5165 entries.

## 7. Departures and corrections (this step's own)

Each DEPARTURE was recorded by lib dep at the time it was seen, after its pair lib+lib, and outside any live run. Each
was read-only and wrote nothing.

| actions-v13.log | Stamp | What | Log line |
|---|---|---|---|
| L23781 | 15:32:15Z | `test -e <path>; echo "build $?"` (an echo-filler shape) in the re-entry absence read | 26 |
| L23789 | 15:33:00Z | `mapfile -t ALL < <(find ...)` (a process substitution) in the pre-batch file selection | 28 |

A first dep call for the first slip was refused by dep at 15:32:06Z (its second had passed) and wrote nothing.

CORRECTIONS: line 30 (paired sums in the batch line), line 35 (a typed time in diag-1's PREDICTION), line 57 (a log
line number), line 69 (a log line number).

## 8. State at the close of the runs

- **Repositories.** sjl-15-5 = o3d 34e40da4 (never pushed), worktree clean. o3e dangling. broiler.js and Broiler.VM
  clean.
- **Run state.** gated.txt 'none 2026-12-16T15:56:17Z'; no build tree.
- **Cont list** 517283d5814589eb5c8292ac47e043ce1696dbf5e718e8126d0060e711a79e53, 5165 entries (append-only from
  0360771f).
- **Budgets left for 3e:** compile 5, development 2, diag 0, modules 0.
- **actions-v13.log L23775-L24405** (this step's, to the last batch): 512 V13CHECK, 117 HASHCHECK, 2 DEPARTURE, 0 FAIL
  or REFUSED.

## 9. Facts for RB-22, 3e's gated stage (steps a-e, then commit-candidate)

- **Candidate and inputs.**
  - Candidate: o3e `9c7a5ddaacead9d2ae993404b62abda1e0d6ac7a`, tree `92225fbd`, parent o3d. Commit id 3e
    (`b1/c3e/commit-id-o3e.txt` 92910c1c; RB-22's commit folder files its own commit-id.txt).
  - Message `b1/c3e/message-3e-c1.txt` a103d0bd (not message-3e.txt). Paths `b1/c3e/paths.txt` 2e269cd7 (14).
    `deleted.txt` empty.
  - **Path guard form:** `--allow-prefix scripts/performance/tests/` and no `--folder`, for the paper check's path
    guard and for commit-candidate-v13.sh (which passes `--folder`/`--allow-prefix` to pathguard as given, L38, L163).
    `--folder` refuses the 14th path. greps keep their default compiler folder.
  - Re-run pathguard, greps and the freeze before the commit.
- **Previous commit and allow file.**
  - **A3_PREV** = `b1/c3d-g`, with label map `label-map.txt` ec12c563 (identity).
  - **A3_ALLOW:** fix 12's staged allow file `v13/work/fix12-allow/allow-prev-3e-140a-141a.tsv` 26912362 (7 rows),
    filed by `cp -p` to `b1/c3e-g/allow-prev.txt` before c3e-a, checked cmp-equal, listed with HASHCHECK pairs; then
    A3_ALLOW is that copy (fix 12 session item 3). The dev check shows each allowed row's new sum exactly (section 5).
- **v13.** B1_LIST_SHA256 ce7bddb5eb0c72d02c10631b6e7e4325b0c71aea6d160720e925df9c9f81f1bc, MANIFEST 69a6ef19, D1 file
  d35b286c. The B1REF ext route is proven: b1ref-ext-check 3e OK by 2026-12-16T15:46:57Z (the first launch of a commit
  after o3d). STEPC_OWNER_IDS stays "3c", so 3e has no owner route at step c.
- **Step predictions** (design-3e section 9 under 140a/141a, as they stand). Against 3d, every step is equal row for
  row except d. Against `$REF`:

| Step | Predicted SUMMARY against $REF | Note |
|---|---|---|
| a | stop=0 note=1374 rows=213926 | |
| b | stop=0 note=700 rows=107196 | prepared hash unchanged (139a) |
| c | stop=0 note=0 rows=7552 | if the timing test passes its first taking |
| d | stop=0 note=201 rows=111716 | 7 snippet moves, all allowed; ff2-arrow-destructured probe an INFO line |
| e-eval-neg | stop=0 note=0 rows=694 | |
| e-annexb-neg | stop=0 note=0 rows=2102 | its 4 failing rows as at $REF and 3d |
| e-class-neg | stop=0 note=0 rows=5924 | its 33 failing rows as at 3d |

  Any other move, at any step, stops. The seven moves at d are s12-function-kinds, 3a-38, 3a-10, 3a-21, 3a-41,
  s12-offset-key and 3b-17. 3b-17's new answer (`function:2`, f976bca2) equals `$REF`'s, which the dev check confirmed.
- **Step c timing.** The design puts the chance that the first taking fails at about 1 in 3 (section 6). A timing-only
  fail-then-pass stops after the 35c rerun, and so does a failure at both takings.
- **Q-155-110** (held; on-stop form, design-3e L936-948; RB-22's paper check refills it from that stage's
  `check-step.txt` and `timing.txt`). It blocks 3e's step d.
  > Q-155-110 (SJL-15.5, commit 3e, step c). The timing test (2,000 vs 500 top-level functions, bound 8.0x) failed at
  > 3e's step c, <ratio>x (<wide> ms vs <base> ms); its same-binary 35c rerun passed in <duration>. Your answer 136a was
  > for 3c only ('3d-3g keep 90a's end'), so the stage stopped. 3e removes two per-function scans and adds no
  > per-declaration work. History: 3 of 10 first takings of the redo's commits failed (8.1x to 9.4x) and passed their
  > rerun. Every other step-c test passed as at 3d. How should this taking be read?
  - Options:
    1. "Host timing, continue (Recommended)": for 3e only, both takings are reported and c maps to c-35c. Before d, a v13
       fix stage makes the owner route per commit (answer, text, prior list), carries 3e's a-c and changes its
       self-tests. Both failing still stops.
    2. "Host timing, 3e to 3g": the same for 3e, 3f and 3g, with one v13 change.
    3. "Measure first": a locked measurement (72a's form) before reading the taking.
  - The both-failed form asks the same facts with "Measure first (Recommended)", "Retake step c once" and "Hold 3e".

## 10. Session items (drafted for the session; none decided here)

- **SI-1.** Accept the two own DEPARTUREs of section 7 (L23781, L23789) as departures with no retake. Each was
  read-only and wrote nothing, and no result depends on either. The step's four CORRECTION lines stand as the record.
- **SI-2.** A records reading for design-3e 7.2, with the frozen design left unedited:
  - The design's inferred o3d answers did not hold on 3e-02 (field 1), 3e-08, 3e-09 and 3e-22. The two open rows read
    3e-23 `function` and 3e-29 `e|top|set|set` at o3d.
  - Two of diag-2's predicted values follow the base rather than the design's value column. 3e-08's outer2 field is
    `object`, which 3e does not move (L575-580). 3e-09's g field is `number` (unchanged against 3d). diag-2 confirmed
    both.
  - 3e-09 is a non-node row at 3d and 3e (`1,2|number,3`, node `1,2|undefined,3`). It joins 3d-06 on R4's list and
    goes to 3g's design for placement. 3e-08's outer2 field is node-not-edition, as the design records.
  - *Alternative not taken:* tracing either mechanism now. That would be a reading after runs were seen, beyond what
    144a directs.
- **SI-3.** Take the path guard form of section 9 for RB-22: `--allow-prefix scripts/performance/tests/` with no
  `--folder`. Spec 5.6's "limited to the compiler folder" is then read for 3e as 143a widens it.
- **SI-4.** The round-2 pre-build review's two nits are carried to the cleanup, with no change to o3e: the VisitIdentifier
  L409-418 comment and the unread AnnexBAliasKinds map.
- **SI-5.** RB-22's first cont batch lists RB-21-actions.log and RB-21-report.md as they finally stand, a dated copy of
  `b1/notes/plan.md` (backup-v13.sh appends to it), RB-22's own S-7 copy of running-stages.txt, and
  `s155/rb21-wf-output*.md` if it exists (out of backups).
- **NEXT_Q.** No owner question is drafted. Q-155-110 is held (on-stop). Q-155-106 is reserved. The next new number is
  Q-155-113.

## 11. Backup and close (appended after the push; log lines 71-78)

- **Backup:** `backup-v13.sh`, a fast-forward from 1bdda7eb to
  **93d51619cbf181a8ab2b7a691de96b4990efd5c7** (tree 5c5d2445; parents 1bdda7eb and o3d 34e40da4).
  - Message: `b1/notes/RB-21-backup/backup-message.txt` fc6c192e.
  - Contents: 300 files under `sjl155-backup/` only (list `files.txt` 709701b4; staged sums `staged-sha256.txt`
    7cb82892), with 0 wf-output files. Every blob equals its staged sum.
  - Hygiene: OK with --no-push first (`hygiene-no-push-1.txt` afdf42a9), then the push (`backup-push.txt` 57ef2bab).
  - ls-remote before the push: 1bdda7eb (`lsremote-before-push.txt` 33001bbd). ls-remote after: equal to 93d51619.
  - backup-v13.sh appended its line to `b1/notes/plan.md` (now 43816482).
  - The staging folder was removed.
  - The staged log is this log's lines 1-71, and the staged report is sections 0-10 (522e29a2).
- **Close batch** 2026-12-16T16:01:19Z: the six RB-21-backup records and the close S-7 copy
  `b1/c3e/read/RB-21-close-running-stages-66ad443b.txt`. Cont list after:
  **fb663c03bdb1c37a0511c0e116741ad98a6bfae21b518c09511f35c704979bd8, 5172 entries**. HASHCHECK OK 7 of 7.
- **running-stages.txt** is 'none 2026-12-16T16:01:29Z' (e8d7d0d0).
- **Final state** (log line 77):
  - sjl-15-5 = o3d, clean, never pushed; o3e dangling;
  - broiler.js and Broiler.VM clean; no process left; no transient file.
- **actions-v13.log L23775-L24447:** 546 V13CHECK, 125 HASHCHECK, 2 DEPARTURE, 0 FAIL or REFUSED.
- **Not cont-listed:** this report and RB-21-actions.log as they finally stand, and plan.md 43816482. RB-22's first
  batch lists them (SI-5).

## 12. Review fixer (appended; log lines 80-110)

The three review lenses were checked against the files, git (read only) and the agent transcripts. No output, hash,
object, commit or branch changed: o3e `9c7a5dda` stands as made (dangling), sjl-15-5 = o3d (never pushed). The text
above stays as written; where it no longer holds, the CORRECTION lines in the log govern. The log's line 98 lists every
finding with its outcome.

**Corrections** (log lines 88-96, and line 97 for the fixer's own slip):

- **1. The stage's close is a stop in effect.** c3e-diag-1 missed the design's predicted o3d answer on four rows:
  3e-02 (field 1), 3e-08, 3e-09 and 3e-22. c3e-diag-2 missed the design's 3e answer on two rows:
  - 3e-08's outer2 field reads `object` (the design and node read `undefined`);
  - 3e-09's g field reads `number` (node reads `undefined`).

  Design 7.2's relations also fail on 3e-22: it was predicted to move toward node, but 3d was already at node's
  `ReferenceError`. By line 34's own rule, 3e-08 and 3e-09 were design revisions, and line 63's predictions were fixed
  after diag-1 was read. Under 144a and (lxxxiv), the stage's close is therefore a stop (sections 0, 2 and 6 and SI-2
  above). Q-155-113 is drafted for the owner. The runs stand as made, and no row moved away from node.
- **2. Headline.** Every check came out as predicted except four rows of c3e-diag-1 and two rows of c3e-diag-2 measured
  against the design's 3e column. c3e-diag-2 matched the predictions revised after diag-1 on 29 of 29 rows, and the
  design's expected.tsv on 27 of 29.
- **3. Unlisted answer change (131a), by inference, not run.** An arrow's own `var arguments` with no block function
  still builds the enclosing function's object, and at 3e that object is unmapped. Two shapes change answer, with node
  throwing a TypeError on both:
  - the F2 shape: o3d 2, o3e 1;
  - the code-soundness shape: o3d 9, o3e 1.

  Design 3.1 item 3 calls such an object 'unobservable', and design 5 keeps R-3e-9 'kept at 3e'; neither covers this.
  The reach is 0 in every gated population (RB-20's ARGARV scan, a superset; the only hit is 3a-39, which has the block
  function and is EQUAL at c3e-dev1). Q-155-114 is drafted for the owner.
- **4.** The ArgumentsChain guard reading (correction-1 F1) is now an item: fix SI-3.
- **5.** The cleanup nits are widened: fix SI-4.
- **6.** Section 7 and SI-1 missed many slips. They are now recorded late by lib dep at actions-v13.log L24465-L24495
  (fix SI-5).
- **7.** Lines 33 and 44 should say the command files were written in the READING line's own call, after one sleep 1.
  Line 62 omits its sleep. Line 75's 'in the next call' should read 'the same call'.
- **8.** Line 5's '14:27Z' is replaced by bounds: after 2026-12-16T14:26:55Z and before 2026-12-16T14:27:30Z.
- **9.** RB-22's step a waits for the owner's answers. NEXT_Q now has two drafted questions.

**Late DEPARTUREs** (actions-v13.log, 10 lines). All of them were read-only or record slips; nothing was written
except the records that report them.

| Line | Who | What |
|---|---|---|
| L24465 | source writer | echo separators |
| L24468 | correction-1 | echo separators, a `head -0` filler |
| L24471 | implementer | echo separators, a `head -0` filler |
| L24474 | implementer | three unlogged sleeps; wording |
| L24477 | pre-build review 1 | echo forms |
| L24480 | pre-build review 2 | echo forms |
| L24483 | checks-and-procedure lens | self-report: the denied IGNORE redirect never ran |
| L24486 | code-soundness and design-fidelity lenses | self-reports |
| L24489, L24492 | the fixer | own slips |

L24495 records the fixer's two partial times, which line 97 corrects.

**Session items** (log lines 100-106; none decided here):

- **fix SI-1** (replaces SI-2): treat the diag misses as 144a's stop and send Q-155-113. Recommended option: "Dated
  addendum, keep 3e": no code change and no run.
- **fix SI-2:** send Q-155-114. Recommended option: "List it, place at 3g". No new scan is needed: ARGARV is a superset
  with 0 gated hits.
- **fix SI-3:** ratify the guard reading. It is kept only where the root keeps its object (risk 16, design L1029).
- **fix SI-4** (widens SI-4): the nits go to the cleanup and to R4's performance list. o3e is not changed.
- **fix SI-5** (widens SI-1): accept the late departures, with no retake.
- **fix SI-6** (replaces SI-5): what the next stage's first cont batch lists.
- **fix SI-7:** RB-22's step a waits for the owner's answers and any addendum they call for. Budgets left: compile 5,
  development 2, diag 0, modules 0.

**Owner questions drafted, not asked** (log lines 107-108):

- **Q-155-113** (144a's compare). Options:
  1. "Dated addendum, keep 3e (Recommended)"
  2. "Trace first, then addendum"
  3. "Fix 3e-09 at 3e"
- **Q-155-114** (131a's unlisted change). Options:
  1. "List it, place at 3g (Recommended)"
  2. "Keep 3d's answer at 3e"
  3. "Give the arrow its own binding at 3e"

**NEXT_Q:** Q-155-113 and Q-155-114 are drafted. Q-155-110 is held, Q-155-106 is reserved, and the next new number is
Q-155-115.
