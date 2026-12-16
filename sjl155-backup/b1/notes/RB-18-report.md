# RB-18 report: commit 3d's candidate o3d (SJL-15.5 B-1 redo)

Stage RB-18, B1_STAGE=RB-18. Source writer step: log lines 1-21. Implementer step (this report): log lines 22 on.
Log: `b1/notes/RB-18-actions.log`. Records: `b1/c3d`, `b1/dev/c3d-dev1*`. Paths are relative to `s155/`.
No gated step a-e ran. No allow file was filed. Nothing was committed, no branch moved, and nothing was pushed except the
closing backup (section 11).

## 0. Outcome

- **Candidate o3d** = `34e40da4a6091e5935650fb0a2aa585e0d5e4225`, tree `c88c150bb11c6c28c4760e966231369f84d4684d`,
  single parent o3c `d34e52793775c712051de3f35d6d5c58d8543108`, dangling. Made by mk-tree-v13.py, index-free, from
  `b1/c3d/src` (13 files, sums `src-sums-o3d.txt` ce1b55bc). Message `b1/c3d/message-3d.txt` 2917f8f8. Source: log
  line 38; `b1/c3d/mk-tree-o3d.txt` 18a416d3; `b1/c3d/commit-id-o3d.txt` 6a025b03.
- **Every check as predicted.** No stop and no owner question.
  - c3d-diag-1 (o3c, base) ran clean. 29 of 31 rows gave the design's predicted value. 3d-06 and 3d-30 (both DIAG,
    both inference rows) did not: they gave o3c's own answers. These are recorded, not a stop (section 2).
  - c3d-compile-1: 0 warnings, 0 errors.
  - c3d-dev1: CLEAN, and devcmp against c3c-dev1 is EQUAL.
  - c3d-diag-2 (o3d): 31 of 31 out files are byte-equal to c3d-diag-1's. 3d changes no answer.
- **Checks spent for 3d:** compile 1 of 6, development 1 of 3, diag 2 of 2, modules 0.

## 1. Re-entry, S-7, the batch before mk-tree, running-stages (log lines 22-27)

- **Re-entry** (log line 23; 2026-12-16T06:11:13Z-06:11:16Z). Every record sum was as the brief states:
  - records a653c595; design bc7601af; response 561a694b; rb17 MANIFEST 04dc413f (-c 0 not OK); allow draft c33adf9d;
  - snippets-3d MANIFEST 70ef0f8a (-c 0 not OK), expected.tsv 97551c39, expected-rows.tsv 4235281f;
  - node-answers-r2.tsv f84fea79; expected-snippets-3b-dev.tsv 43e835d5; trailers.txt 46abfaae;
  - v13 list 512ac15c (-c 0 not OK).
- **Cont list.** Its prefix up to the RB-18 batch header hashes to e6fab153 (4482 entries, as the brief says). The whole
  list was c9576e7e with 4486 entries after the source writer's batch of 4; cont-check OK (actions-v13.log
  L20904-L20905 its pair).
- **State.** Worktree sjl-15-5 = o3c, status 0 lines. broiler.js 18345e2b and Broiler.VM 731c0afc both clean. gated.txt
  'none 2026-12-15T23:43:26Z'. Free 47297 MiB.
- **ls-remote** (no fetch): backup 89ec96a5, main 18345e2b, no sjl-15 ref.
- **S-7** (log line 24): running-stages.txt 782054fd copied to `b1/c3d/read/RB-18-impl-running-stages-782054fd.txt`.
- **Batch 2026-12-16T06:12:05Z** (log line 25), 41 files:
  - the S-7 copy; the 13 src files; src-sums, paths, deleted, message-3d, design-check, rescan, rescan-cross,
    line-ends, src-vs-o3c.diff, added-lines, keyform, comment-rule;
  - the 13 o3c read copies, dw.cs.txt and ast-visitor.cs.txt.
  - Cont list after: 1e89c519, 4527 entries. HASHCHECK OK 41 of 41 (L20913-L21035).
- **READING** (line 26), then running-stages.txt rewritten with first column RB-18: 82e7c105 (line 27).

## 2. c3d-diag-1: the 31 drafts on o3c's build (138a, the base) (log lines 28-36)

- **Command file** `b1/c3d/diag-1-command.txt` 8ee789b3 (line 30). It is c3c's `diag-1-command.txt` 1f967e44 with 13 of
  its 50 segments changed: the label, the out folder, the snippet folder `rb17/snippets-3d`, the 31 names in MANIFEST
  order and the count 31. The commit stays o3c. READING at line 28.
- **Batch** 2026-12-16T06:13:20Z (line 30). Cont list after: 3daf2f10, 4528 entries.
- **PREDICTION** at line 31, naming each row's expected o3c answer from expected.tsv. The run (launch at line 32) gave
  rc 0:
  - gate PASS 06:14:05Z; wall 136.2 s;
  - 'c3d-diag-1 build=0 snippets=31 shutdown=0 warnings=0 errors=0'; diagnostics 0 lines; sums 31 OK;
  - hashes.txt 95f34bc1, -c OK (line 34).
- **Reading:** `b1/c3d/diag-1-reading.md` 40883ca4 (92 lines; line 34).
  - Every out file holds two lines and ends '# exit=0'. No abort or System exception line appears.
  - All 24 EXPECT rows gave the predicted answer, and each one is node's.
  - Five DIAG rows gave the predicted answer: 3d-01 `undefined:undefined:function` (node `5:6:function`; R-3c-1, kept
    under 137a), 3d-20, 3d-23, 3d-24, and 3d-25 `9|1,1` (node `1|1,1`; R-3c-2).
  - **Two DIAG rows did not give the design's predicted value:**
    - **3d-06** gave `td06a,td06b,td06c`, which is the edition's answer. The design predicted
      `td06b,td06a,td06c`, which is node's answer; its basis was "inference, medium". o3c's VisitProgram L106
      collects the top-level functions apart from the list it walks. I did not trace this further.
    - **3d-30** gave `undefined,2,undefined`, which is node's answer and the edition's. The design predicted
      `undefined,2,number`; its basis was "inference, low (open)". I did not trace the mechanism.
  - Out-file sums equal expected-rows.tsv's predicted-3d sums for 29 of 31 rows; the other two are exactly 3d-06 and
    3d-30.
- **Read under 138a and brief item (2):** these two are recorded and read, not a stop. The decisive comparison is diag-1
  against diag-2 (section 6).
- **Cleanup and batch.** Cleanup by `cleanup-after-diag-1.txt` e0a06999. Batch 2026-12-16T06:18:02Z (line 36); cont list
  after: ca704d86, 4531 entries.

## 3. The candidate o3d: mk-tree and guards (log lines 37-38)

- **PREDICTION** (line 37). It re-read the src diff counts (+432/-95) and o3c's tree in the call before it.
- **mk-tree** used R2's chain: lib, lib, the pair lib+mk-tree-v13.py, lib (L21145-L21149, all OK). One spelling slip:
  DEPARTURE L21161. Then clean-env python3 -I -B mk-tree-v13.py, with output to `mk-tree-o3d.txt`: rc 0, '13 OK'.
- **Checks on the object:**
  - one parent, o3c; dangling (branch --contains 0);
  - message body cmp-equal to message-3d.txt;
  - 0 blob mismatches against src (hash-object --no-filters);
  - worktree HEAD and status unchanged before and after.
- **`o3d.diff`** 17c5c662 (904 lines): 13 M, all under the compiler folder. The sorted names cmp-equal paths.txt, and
  VisitVariableDeclaration.cs is not among them.
  - git numstat is +430/-93. ForLoopPreparation reads +145/-32 under git and +147/-34 under diff -u. Every blob equals
    src, so this is a count difference only, as the PREDICTION allowed.
- **git grep on o3d:**
  - ParameterNamesOf: 0 hits (o3c: 1);
  - HoistingScope in the compiler folder: only ForLoopPreparation L1093 and L1095, the copy 139a keeps.
- **Guards** (L21150-L21158, all OK):
  - pathguard: '13 changed, 13 declared (incl. 0 deleted)' rc 0 (`pathguard-o3d.txt` 28fae877);
  - greps: all five none, rc 0 (`greps-o3d.txt` d37857b3, cmp-equal to o3c's);
  - msgcheck: (1)-(5) OK, labels none, rc 0 (`msgcheck-o3d.txt` e1302130, cmp-equal to o3c's).
- **Line ends:** `line-ends-o3d.txt` (RESULT OK) holds for the blobs, since the blobs equal src.

## 4. c3d-compile-1 (log lines 39-46)

- **Command file** `compile-1-command.txt` 100a2133: c3c's cbf431e5 with the commit, the label (8 places) and the out
  folder changed, 10 of 44 segments.
- **Batch** 2026-12-16T06:19:49Z (line 40). Cont list after: e43a71c2, 4538 entries.
- **PREDICTION** at line 41, launch at line 42. Result: rc 0, wall 149.8 s.
  - 'c3d-compile-1 rcs: Broiler.JavaScript=0 Broiler.JavaScript.Compiler.Tests=0 Broiler.JavaScript.Parser.Tests=0
    Broiler.JavaScript.Integration.Tests=0 shutdown=0 warnings=0 errors=0';
  - diagnostics 0 lines; hashes.txt bb2d1b8c (line 44). As predicted.
- **Cleanup and batch.** Cleanup by `cleanup-after-compile-1.txt` 169140e0. Batch 2026-12-16T06:23:09Z (line 46); cont
  list after: 9df54f5a, 4540 entries. That batch also HASHCHECKed the dev inputs: 43e835d5, the B1REF list adc48e87,
  c3c-dev1 hashes 9181b5ee, and the snippets-d-82 and b1probes-86 MANIFESTs.

## 5. c3d-dev1 (log lines 47-55)

- **PREDICTION** at line 47. One cited sum was corrected at line 48: it was cited, not read, and was then read equal.
- **Launch** at line 49: launch-v13.sh dev-c3d-dev1, B1_STAGE=RB-18, snippets-d-82, b1probes-86, out `b1/dev/c3d-dev1`.
- **Wait** in (lxxv)'s form (lines 51-52). Exit rc=0 at 06:29:56Z; wall 337.4 s; gate wait 21 s.
  - hashes.txt f074977b -c OK; check-step 'SUMMARY dev stop=0 note=0 rows=0 rc=0'; build warnings 0; sdk 10.0.405.
- **devcheck** (`b1/dev/c3d-dev1-devcheck.txt` 3fd39595), with --commit-id 3d and 105a's five options: **Result:
  CLEAN.**
  - 26 DECISIVE and 106 EXPECT EQUAL; 17 DIAG at c3c-dev1's answers.
  - b1 probes: 85 MATCH, 0 DIFF, and 1 EQUAL to the reference (ff2-arrow-destructured, undefined).
  - Exception lines 0; build warnings 0.
  - Its 155 non-comment lines equal c3c-dev1's, except that the b1-probe line reads 'commit 3d'.
- **V-1:** every output ends '# exit=0' except 3b-17 (`Uncaught TypeError`, exit 1; 126a), which is a JS exception, not
  an abort.
- **devcmp** against c3c-dev1 (`b1/dev/c3d-dev1-devcmp-c3c-dev1.txt` d1117660): **DEVCMP EQUAL**, rc 0, with 89 EQUAL
  lines (82 snippets, probes-b1.txt, probes-b1/* 3, probes-bundle/* 3). This is the brief's required "no difference".
- **Cleanup** by `cleanup-after-dev1.txt` ec2269dd.

## 6. c3d-diag-2 on the final candidate, and the row-by-row compare (log lines 56-63)

- **Command file** `diag-2-command.txt` b7df3fb8: diag-1's file with only the commit (o3c -> o3d), the label and the out
  folder changed, 11 of 50 segments.
- **Batch** 2026-12-16T06:31:13Z (line 57). It also listed the dev records and the launch record. Cont list after:
  9522f451, 4546 entries.
- **PREDICTION** at line 58: all 31 out files byte-equal to diag-1's. It fixed diag-1's figures before its line.
- **Run** (launch at line 59): rc 0, wall 107.8 s; 'c3d-diag-2 build=0 snippets=31 shutdown=0 warnings=0 errors=0';
  diagnostics 0 lines; sums 31 OK; hashes.txt e14421cc.
- **Compare:** cmp -s of each out file gave 31 same and 0 differ. `b1/c3d/diag-2-reading.md` e503d561 (68 lines) holds
  the row table and asserts 31 of 31 byte-equal.
- **No row differs**, so under 138a there is no design revision and no stop. 3d-06 and 3d-30 give o3c's answers on o3d
  too.
- **Cleanup and batch.** Cleanup by `cleanup-after-diag-2.txt` 9229db32. Batch 2026-12-16T06:34:26Z (line 63); cont list
  after: 6d66433b, 4549 entries.

## 7. Departures and corrections (this step's own)

Each DEPARTURE was recorded by lib dep at the time it was seen, after its pair lib+lib, and outside any live run. Each
was read-only and wrote nothing.

| actions-v13.log | Stamp | What | Log lines |
|---|---|---|---|
| L21038 | 06:13:01Z | `diff <(true) <(true) 2>&1 \| head -0` at the end of the 06:12:54Z call | 29 |
| L21161 | 06:19:18Z | R2's chain: the fourth check spelled with a `..` path segment (the same lib file) | 38, 64 |
| L21293 | after dev-c3d-dev1's exit | `2>/dev/null` on a read-only grep of the dev folder | 53 |
| L21397 | 06:33:47Z | `ls ... \| cmp -s - <(true)` at the end of the diag-2 compare call | 61, 64 |

CORRECTION at log line 48 (the cited sum 736cb8fc, read equal before the launch).

## 8. State at the close of the runs

- **Repositories.** sjl-15-5 = o3c d34e5279 (never pushed), worktree clean. o3d dangling. broiler.js and Broiler.VM
  clean.
- **Run state.** gated.txt 'none 2026-12-16T06:33:33Z'; no build tree.
- **Cont list** 6d66433bad50c9eeb76b0f94c2ecf58f82c5f006f51f5b9a0a6f0899165eb5e3, 4549 entries (append-only from
  e6fab153).
- **Budgets left for 3d:** compile 5, development 2, diag 0, modules 0.

## 9. Facts for RB-19, 3d's gated stage (steps a-e, then commit-candidate)

- **Candidate and inputs.**
  - Candidate: o3d `34e40da4a6091e5935650fb0a2aa585e0d5e4225`, tree `c88c150b`, parent o3c. Commit id 3d
    (`b1/c3d/commit-id-o3d.txt`; RB-19's commit folder files its own commit-id.txt).
  - Message `b1/c3d/message-3d.txt` 2917f8f8. Paths `b1/c3d/paths.txt` afe5a1bf (13). `deleted.txt` empty.
  - Re-run pathguard, greps and the freeze before the commit.
- **Previous commit and allow file.**
  - **A3_PREV** = `b1/c3c-g`. Its label map `label-map.txt` c9f5ff20 reads 'c c-35c', the other steps by their own
    names. Its steps' SUMMARYs (`b1/c3c-g/*/check-step.txt`): a stop=0 note=1374 rows=213926; b stop=0 note=700
    rows=107196; c stop=2 rc=10 (taking 1); c-35c stop=0 rows=7552; d stop=0 note=191 rows=111716; e-eval-neg 694;
    e-annexb-neg 2102; e-class-neg 5924 rows, all stop=0.
  - **No allow file; A3_ALLOW unset.** spec-v13.md 2.2 L487-488: "A commit with no predicted previous-commit move needs
    no allow file (every such move then stops)". The allow draft `rb17/allow-prev-3d.draft.tsv` c33adf9d has 0 data
    rows, and `b1/c3d/keyform-o3d.md` 32869715 says the same.
- **v13.** B1_LIST_SHA256 512ac15c. No v13 change before 3d ((lxxx)). STEPC_OWNER_IDS stays "3c", so 3d has no owner
  route at step c (136a: "3d-3g keep 90a's end").
- **Step predictions** (design-3d section 9, as they stand). Against 3c, every step is equal row for row. Against $REF:

| Step | Predicted SUMMARY against $REF | Note |
|---|---|---|
| a | stop=0 note=1374 rows=213926 | |
| b | stop=0 note=700 rows=107196 | prepared hash unchanged (139a) |
| c | stop=0 note=0 rows=7552 | if the timing test passes its first taking |
| d | stop=0 note=189 rows=111716 | 0 allow rows; 3c's two allow notes drop |
| e-eval-neg | stop=0 note=0 rows=694 | |
| e-annexb-neg | stop=0 note=0 rows=2102 | its 4 failing rows as at $REF and 3c |
| e-class-neg | stop=0 note=0 rows=5924 | its 33 failing rows as at 3c |

  Any other move, at any step, stops.
- **Step c timing.** The design puts the chance that the first taking fails at about 1 in 3 (section 6). The recorded
  history is 4 of 12 first takings failed and passed their rerun: 8.1x, 8.3x, 9.4x, and the reference's 9.4x. A
  timing-only fail-then-pass stops after the 35c rerun, and so does a failure at both takings.
- **Q-155-104** (held; on-stop form, design-3d L864-883; RB-19's paper check refills it from that stage's
  `check-step.txt` and `timing.txt`). Blocks 3d's step d.
  > Q-155-104 (SJL-15.5, commit 3d, step c). The timing test (2,000 vs 500 top-level functions, bound 8.0x) failed at
  > 3d's step c, <ratio>x (<wide> ms vs <base> ms); its same-binary 35c rerun passed in <duration>. Your answer 136a was
  > for 3c only: '3d-3g keep 90a's end (no leniency)', so the stage stopped. 3d adds one linear pass per compile and no
  > per-declaration lookup beyond the bridge's. History: 4 of 12 first takings of the commits and the reference failed
  > (8.1x to 9.4x) and passed their rerun, 3c's among them. Every other step-c test passed as at 3c. How should this
  > taking be read?
  - Options:
    1. "Host timing, continue (Recommended)": for 3d only, both takings are reported and c maps to c-35c. Before d, a
       v13 fix stage makes the owner route per commit (answer, text, prior list), carries 3d's a-c and changes its
       self-tests. Then d, the e steps and the commit. Both failing still stops.
    2. "Host timing, 3d to 3g": the same for the rest of the series, with one v13 change.
    3. "Measure first": a locked measurement (72a's form) before reading the taking.
  - The both-failed form asks the same facts with "Measure first (Recommended)", "Retake step c once" and "Hold 3d".
  - Cost (design 6 and 10): a v13 fix stage of RB-16's size, with a per-id owner route, selftests 9n and 9w plus new
    cases, a new B1_LIST_SHA256, and a carry of a, b and c.

## 10. Session items (drafted for the session; none decided here)

- **SI-1.** Accept the four own DEPARTUREs of section 7 as late departures, with no retake. Each was read-only and wrote
  nothing, and no result depends on any of them.
  - *Alternative not taken:* retaking mk-tree for the spelling slip. It would make the same object.
- **SI-2.** A records reading for design-3d 7.2. The frozen design stays unedited.
  - The predicted values of DIAG rows 3d-06 (`td06b,td06a,td06c`) and 3d-30 (`undefined,2,number`) did not hold at 3c.
    o3c and o3d both give `td06a,td06b,td06c` (the edition's answer) and `undefined,2,undefined` (node's).
  - 3d's identity with 3c holds on all 31 rows (`diag-2-reading.md`).
  - *Alternative not taken:* tracing either mechanism now. That would be a reading after runs were seen, beyond what
    138a directs.
- **SI-3.** RB-19's first cont batch lists RB-18-actions.log and RB-18-report.md as they stand at this close, a dated
  copy of `b1/notes/plan.md` (backup-v13.sh appends to it), RB-19's own S-7 copy of running-stages.txt, and the RB-18
  workflow output file (out of backups).
- **NEXT_Q.** No owner question is drafted. Q-155-104 is held (on-stop). Q-155-106 is reserved. The next new number is
  Q-155-107.

## 11. Backup and close (appended after the push; log lines 66-74)

- **Backup:** `backup-v13.sh`, a fast-forward from 89ec96a5 to
  **2ebf4f8fd236d24663702810a7f1de9eda2f4cfd** (tree a97cd025; parents 89ec96a5 and o3c d34e5279).
  - Message: `b1/notes/RB-18-backup/backup-message.txt` 0bd2fbf9.
  - Contents: 264 files under `sjl155-backup/` only (list `files.txt` da92dbbe; staged sums `staged-sha256.txt`
    97721ed1), with 0 wf-output files. Every blob equals its staged sum.
  - Hygiene: OK with --no-push first (`hygiene-no-push-1.txt` afdf42a9), then the push (`backup-push.txt` cd750a3b).
  - ls-remote before the push: 89ec96a5 (`lsremote-before-push.txt` e1c3f417). ls-remote after: equal to 2ebf4f8f.
  - backup-v13.sh appended its line to `b1/notes/plan.md` (now f344c48c).
  - The staging folder was removed.
  - The staged log is this log's lines 1-66, and the staged report is sections 0-10 (22a99fbd).
- **Close batch** 2026-12-16T06:38:16Z: the six RB-18-backup records and the close S-7 copy
  `b1/c3d/read/RB-18-close-running-stages-82e7c105.txt`. Cont list after: **fef5d0270b213ba68ebfd53b8e825423f4523cb6c480e5d7a6a78a404fab98b0,
  4556 entries**. HASHCHECK OK 7 of 7.
- **running-stages.txt** is 'none 2026-12-16T06:38:26Z' (3ae864f4).
- **Final state** (log line 73):
  - sjl-15-5 = o3c, clean, never pushed; o3d dangling;
  - broiler.js and Broiler.VM clean; no process left; no transient file.
- **actions-v13.log L20904-L21457:** 465 V13CHECK, 85 HASHCHECK, 4 DEPARTURE, 0 FAIL or REFUSED.
- **Not cont-listed:** this report and RB-18-actions.log as they finally stand, and plan.md f344c48c. RB-19's first batch
  lists them (SI-3).
- **Late correction** (log line 69): the BACKUP line's sum for lsremote-before-push.txt reads e1c3f417.

## 12. Review fixer (appended after the review; log lines 76 on)

The fixer checked every finding of the three lenses against the files, git (read only) and this run's agent
transcripts. No output, hash, object, commit or branch changed. o3d `34e40da4` stands as made (dangling, single parent
o3c). No gated run, build, launch, mk-tree or check ran.

- **Findings** (all hold; log line 92 lists them):
  - design-fidelity should-fix 1, 3d-30 against R-3d-8 and Q-155-106: CORRECTION 2; fix SI-2.
  - design-fidelity should-fix 2, readings d4-d6 not in this report: CORRECTION 3; fix SI-3.
  - design-fidelity nit 1, public-api carry: CORRECTION 4; fix SI-4.
  - design-fidelity nit 2, the always-true null test (o3d FastCompiler.cs L327, not L325): fix SI-5 (i).
  - code-soundness nits 1-3: fix SI-2 (d) and fix SI-5 (ii), (iii).
  - checks-and-procedure should-fix 1, the headline: CORRECTION 1.
  - checks-and-procedure should-fix 2 and 3, nits 1 and 2: late DEPARTUREs L21478, L21483, L21486 and L21489;
    CORRECTIONS 5 and 6.
  - The checks-and-procedure lens's own slips: L21492. One more slip found by the fixer (the source writer's
    'wc -l ... 2>&1' not into a pipe): L21495.
- **Corrections to this report** (the log's CORRECTION lines govern):
  - Section 0, "Every check as predicted": every check came out as predicted except two c3d-diag-1 base rows.
    3d-06 and 3d-30 (DIAG, inference) did not match the PREDICTION. Both are recorded under the reading rule that
    PREDICTION stated before the launch (CORRECTION 1).
  - Section 2 and SI-2: o3c's observed 3d-30 answer is node's. R-3d-8's stated answer and Q-155-106's premise are
    therefore shown on no input. No run tells whether the rebuilt-node record is needed (CORRECTION 2; fix SI-2).
  - Section 7: the slip at L21293 happened at 2026-12-16T06:30:03Z (the call's own date -u, log line 52's stamp).
    L21038's fragment also holds a '2>&1 | head -0' filler (CORRECTION 5). The stage had six more slips than the four
    listed (CORRECTION 6).
  - Section 9: R4 adds a docs/public-api.md row for FastFunctionScope's two new constructor parameters and two
    properties (design-3d 3.2 L439-441; CORRECTION 4).
  - Section 10: SI-1 is widened by fix SI-1 and SI-2 by fix SI-2. Fix SI-3 is new. SI-3 is replaced by fix SI-6,
    because the S-7 copy 3ae864f4 and the plan.md copy f344c48c are now listed (batch 2026-12-16T06:54:05Z).
- **Session items (drafted; full text in log lines 93-99; none decided here):**
  - **fix SI-1.** Accept the six late departures with no retake.
  - **fix SI-2.** Records reading on 3d-30, R-3d-8 and Q-155-106. There is no trace now. Add a candidate
    rebuilt-list input once a snippet change is allowed. The outcome wording follows CORRECTION 1.
  - **fix SI-3.** Confirm the readings d4, d5 and d6 (d6: the brief against the design, resolved for the design).
  - **fix SI-4.** Carry the public-api row to R4.
  - **fix SI-5.** Three code notes; no change to o3d.
  - **fix SI-6.** RB-19's first cont batch.
- **NEXT_Q.** No owner question is drafted. Q-155-104 is held. Q-155-106 is reserved, and its premise must be
  redrafted before it could be asked. The next new number is Q-155-107.
