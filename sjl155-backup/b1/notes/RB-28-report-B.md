# SJL-15.5 B-1 redo, stage RB-28: report (part A0 summary, then part A, the candidate)

Stage RB-28 (B1_STAGE=RB-28), commit 3f resumed under 154a and 155a (ruling (xcvii)). Every figure below is read from
the file named beside it; the step-by-step record is `b1/notes/RB-28-actions.log` (lines 1-33 part A0, lines 34 on
part A, the implementer). Paths are relative to `s155/` unless they start with `/`.

## 0. Result

- **Part A0 verified** (no stop, no owner question): addendum c5 `rb26/design-3f-addendum-2026-12-17-c5.md`
  (4ee94516, 823 lines), `b1/c3f/message-3f-c4.txt` (973117f8), `b1/c3f/design-check-o3f-c4.md` (33dc5e9c);
  src-c1 (`b1/c3f/src-sums-o3f-c1.txt` 7d3f1b88) and `rb26/predictions-3f-c1.tsv` (8f8cb7fe) unchanged.
- **Part A ran clean, every result as predicted; no stop, no owner question, Q-155-124 unused.**
  - Candidate **o3f f95342dc1617ad0c111dfcd3beb34be798c9c817** (tree f739ad6ef60b8a8cbb6a70aed02a21f7b9acffcb), single
    parent o3e 9c7a5dda, dangling; 5 M, +230/-41, every blob equal to src-c1.
  - c3f-compile-1: 0 warnings, 0 errors.
  - c3f-dev1: CLEAN; devcmp against c3e-dev1 differs only on V039 `"f"`, V041 `"a"`, V042 `"x"`.
  - c3f-diag-2: 17 of 17 rows at `predictions-3f-c1.tsv` column 6.
- **ready for part B** (the gated steps), subject to the stage review, fix and verify.
- Budgets for 3f after part A: compile 1 of 6, development 1 of 3, diag 2 of 2 (none left), modules 0.

## 1. Part A0 (summary; lines 1-33 of the log)

| Item | Record |
|---|---|
| Addendum c4 (154a): L9 toward; A1 restated; R-3f-7 corrected; c3's A.3 and G edits declared | `rb26/design-3f-addendum-2026-12-17-c4.md` c3e56458 (619 lines); log lines 8-9 |
| Message -c3, design check -c3 | `b1/c3f/message-3f-c3.txt` 72221cc1; `design-check-o3f-c3.md` 37a5149b; log lines 10-11 |
| Three addendum lenses (sites-and-reach 5, texts 6, procedure-and-records 4 findings); all hold, all reach 0, no code | log line 20 |
| Addendum c5 (155a listings I.1-I.9) | `rb26/design-3f-addendum-2026-12-17-c5.md` 4ee94516; log line 23 |
| Message -c4, design check -c4 | `message-3f-c4.txt` 973117f8; `design-check-o3f-c4.md` 33dc5e9c; log lines 21-22 |
| Backup (fixer) | ad86af631d05a9b6be380aac11a455d44d865b4f, fast-forward from 4bb1a1b0; log line 30 |
| Verifier | ok; c5 final; three further reach-0 items carried as session items for a dated c6 (section 6) |

## 2. Part A: re-entry and records before mk-tree (log lines 34-40)

- Re-entry (log line 35): every hash as the brief and the part A0 verifier give. The cont list was
  380412716ed49f8bab2613506c2cde305a34da5ff0897fd254efdc87300d387e (10143 entries). gated.txt was `none 2026-12-17T06:22:39Z`
  and launch-events.log had 351 lines. sjl-15-5 = o3e 9c7a5dda with porcelain --ignored 0 lines. ls-remote gave the
  backup at ad86af63. pgrep showed 0 dotnet and 0 node.
- Late DEPARTUREs (log line 36): actions-v13.log L40932, L40935, L40938 and L40941 are the part A0 verifier's five
  problems, and L40944 is my own.
- S-7 copy `b1/notes/RB-28-impl-running-stages-4424a876.txt` and dated plan copy
  `b1/notes/RB-28-impl-notes-plan-df3d44ba.md`. Both went in the cont batch of 2026-12-17T09:43:56Z (cont L10388-L10390;
  list c91de529).
- **Cont-listed before mk-tree (brief item (1)):** the final source folder `b1/c3f/src-c1` (5 files) and its sums
  7d3f1b88, `message-3f-c4.txt`, `design-check-o3f-c4.md` and `rescan-o3f-c1.md`. All were listed before this step
  (grep -cF 1 each; log line 35). **None missing.**
- running-stages.txt was rewritten with the implementer row at 2026-12-17T09:44:16Z (85479ea4; first column RB-28;
  log line 40). It is kept for part B: this part did not stop.

## 3. mk-tree and guards (log lines 41-42)

| Check | Result | File |
|---|---|---|
| mk-tree-v13.py (index-free, env -C b1/c3f, clean-env) | rc 0, `5 OK`, o3f f95342dc, tree f739ad6e | `b1/c3f/mk-tree-o3f.txt` 00ede114 |
| parent / branch / message | 1 parent o3e; `branch -a --contains` 0; body cmp-equal to message-3f-c4.txt | log line 42 |
| blobs | 0 mismatches against src-c1 (hash-object --no-filters); modes 100644 kept | log line 42 |
| diff o3e..o3f | 5 M, names = paths.txt, 0 outside the compiler folder; +230/-41 equal to src-c1-vs-o3e.diff file by file | `b1/c3f/o3f.diff` c4af2fd2 |
| inferredFunctionName | 0 added lines; git grep counts equal at o3e and o3f | log line 42 |
| pathguard (--folder Broiler.JS/Broiler.JavaScript.Compiler/) | rc 0, `5 changed, 5 declared (incl. 0 deleted)` | `pathguard-o3f.txt` 016c59bc |
| greps (comment rule included) | rc 0, all five none | `greps-o3f.txt` d37857b3 |
| msgcheck (message -c4, trailers 46abfaae) | rc 0, (1)-(5) OK, labels none | `msgcheck-o3f.txt` e1302130 |
| line ends | blobs equal src-c1, so `line-ends-o3f-c1.txt` (RESULT OK) holds | 4a1810c3 |
| worktree | HEAD o3e, porcelain --ignored 0 before and after | log lines 41-42 |
| commit id | `3f<TAB>f95342dc...` | `commit-id-o3f.txt` 685661bc |

## 4. c3f-compile-1 and c3f-dev1 (log lines 43-56)

- **Compile command:** `b1/c3f/compile-1-command.txt` (4ecfc504) is c3e's file (ded94dc1) with three changes: the
  commit, the label (8 places) and the out folder. Segment view `work/c1-c3e-segments.txt`.
- **c3f-compile-1 result** (log lines 46-48): rc 0, wall 134.0 s. All four projects built with rc 0, `warnings=0
  errors=0`, and diagnostics.txt has 0 lines. Records: `compile-1/hashes.txt` 4686abbe and cleanup
  `cleanup-after-compile-1.txt` 1ff1ec85. **As predicted** (log line 45).
- **c3f-dev1 run** (log lines 51-56): dev-c3f-dev1 rc=0, wall 331.5 s. check-step gave
  `SUMMARY dev stop=0 note=0 rows=0 rc=0`, and build warnings are 0. Folder hashes `b1/dev/c3f-dev1/hashes.txt`
  04fe0fc7.
- **B1REF route:** `b1ref-ext-check 3f` gave OK with answer 140a's list d4a690f4, by 2026-12-16T15:46:57Z
  (`b1/c3f/b1ref-ext-check-3f.txt` 2278f8bc).
- **devcheck** (`b1/dev/c3f-dev1-devcheck.txt` 9462cbed): **CLEAN**.
  - 26 DECISIVE and 106 EXPECT rows are EQUAL.
  - The 17 DIAG lines are byte-equal to c3e-dev1's.
  - b1 probes: 86 MATCH, 0 DIFF.
  - Exception lines 0, build warnings 0.
  - All 82 snippet outputs end `# exit=0`.
- **devcmp** against c3e-dev1 (`b1/dev/c3f-dev1-devcmp-c3e-dev1.txt` 78ecc3bb): DIFFERENT on exactly
  `probes-bundle/answers.tsv` and `probes-bundle/transcript.txt`; the other 87 files are EQUAL. The differences, line
  by line:
  - V039-NE1 `""` -> `"f"`;
  - V041-NE1 `""` -> `"a"`;
  - V042-NE1 `""` -> `"x"`.
- **As predicted** (log line 51; design 7.4, addendum c5 F). Cleanup record: `cleanup-after-dev1.txt` f95b5da1.

## 5. c3f-diag-2 (log lines 58-66)

- **Command file:** `b1/c3f/diag-2-command.txt` (2506cdeb) is diag-1-command.txt (557fee8b) verbatim, with three
  changes, each asserted:
  - C: o3e -> o3f;
  - the label c3f-diag-1 -> c3f-diag-2 (9 places, among them T and the dotnet-env label and TMPDIR);
  - the out folder O -> b1/c3f/diag-2.

  Segment diff `work/d2-d1-segments.txt` (22 changed lines in 11 segments).
- **Run:** rc 0, wall 99.2 s; `c3f-diag-2 build=0 snippets=17 shutdown=0 warnings=0 errors=0`. snippets-sha256-check
  gave 17 OK. Folder hashes `b1/c3f/diag-2/hashes.txt` 303b8018.
- **Reading** `b1/c3f/diag-2-reading.md` (ed0fd7f1; its maker `work/make_diag2_reading.py` asserts every row):
  - 17 of 17 rows are at column 6 of `predictions-3f-c1.tsv`.
  - 8 rows differ from c3f-diag-1, as predicted: 3f-01, -02, -03, -04, -13, -14 and -15 move toward node, and 3f-17
    `["a18",""]|2|object` moves away under A1.
  - 9 rows are byte-equal to diag-1.
  - o3f is at node's answer on 13 rows (o3e: 6).
- **No unpredicted difference, so no design revision and no stop.**
- **Count slip:** the PREDICTION line's totals sentence (log line 61) said 14 rows at node and 3 away. Its own per-row
  prediction for 3f-10 (`|a11|`, which is not node's `||`) makes it 13 and 4. This is recorded by CORRECTION log line
  64; no row and no relation changes. The reading maker's first run stopped on that totals assertion before writing
  (`work/make_diag2_reading.out` 6bfe8e07); the second run wrote `-2.out` (92af9870).
- **Cleanup:** `cleanup-after-diag-2.txt` 1db4b0e8.

## 6. Session items (no stop; for the reviewers and the session)

1. **Reach-0 items to list in a dated c6.** The part A0 verifier found three reach-0, no-code items, to be listed in
   a dated c6 under 155a. None changes a gated input or a prediction, and part A's runs confirm the predictions:
   - L6 at a for-head name literally `native`;
   - the re-entry flag's reach beyond naming tests;
   - the pending flag cleared by a static element's own code.

   Not written here: the brief gives this step no c6 writer role, and 155a puts each listing through review.
2. **Departures recorded by lib dep:**
   - actions-v13.log L40932, L40935, L40938 and L40941: the part A0 verifier's problems.
   - L40944, L41048 and L41136: my own. They are separator prints, a cd inside a subshell (twice), test -e calls
     that printed nothing, a process substitution and harness spills outside sjl-rest2. All were read only and all
     were redone cleanly.
   - Not recorded by dep: one more typed time form (`09:57:0xZ-bounds`), corrected at log line 59.
3. **Launch form:** the launch and run forms took `env -C <s155>` in place of RB-21's `cd <s155> &&` (the
   no-cd-in-compound rule). mk-tree passed `GIT_OPTIONAL_LOCKS=0` through clean-env. After eval, PIPESTATUS holds
   only eval's status, so each run's rc was read from its exit file and from runs.tsv (log lines 47 and 63).

## 7. Facts for part B (the gated steps)

- **Candidate:** o3f f95342dc1617ad0c111dfcd3beb34be798c9c817, tree f739ad6e, parent o3e 9c7a5dda, dangling
  (`b1/c3f/commit-id-o3f.txt`).
  - Message: `b1/c3f/message-3f-c4.txt` 973117f8; its trailers are cmp-equal to `b1/notes/trailers.txt` 46abfaae.
  - Paths: `b1/c3f/paths.txt` efa84fd6 (5 files); deleted.txt is empty.
  - pathguard form: `--folder Broiler.JS/Broiler.JavaScript.Compiler/`.
- **List:** B1_LIST_SHA256 a325089e7e7966b0e2bcd7fcdc468951ad61a3a2ab0550a15457a6a9b3e51ec6 (26), MANIFEST a14f1e78,
  lib b2ef6fe9, admit-v13.tsv 57368f73. V039, V041 and V042 are admitted at L2260-L2262 as `exact:"f"`, `exact:"a"`
  and `exact:"x"`.
- **A3_PREV:** `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/c3e-g` (exact, no trailing slash).
  - Label map `b1/c3e-g/label-map.txt` c9f5ff20 reads `c -> c-35c`; every other step maps to itself.
  - Its d rows L242, L244 and L245 (V039, V041, V042) are each `""`; rows.tsv has 111716 lines.
- **Allow file to file before c3f-a**, by fix 12's route:
  - Source: `rb24/allow-prev-3f.draft.tsv` f728a177 (3 data rows, d32ceeb7).
  - Write `b1/c3f-g/allow-prev.txt` with fields 1-4 of the three data rows byte-equal to the draft (compare
    `cut -f1-4` of both with cmp).
  - HASHCHECK-list the copy, and set A3_ALLOW to that copy.
  - b1/c3f-g does not exist yet (checked absent at log line 35).
- **Step predictions** (design 9, as addendum c5 E and I.8 confirm), against 3e and against `$REF`:
  - a: equal row for row; `stop=0 note=1374 rows=213926`.
  - b: equal row for row; `stop=0 note=700 rows=107196`; prepared hash unchanged.
  - c: equal to 3e's c-35c row for row; `stop=0 note=0 rows=7552` if the timing test passes its first taking.
  - d: 3 probe moves, V039 `"f"`, V041 `"a"` and V042 `"x"`, each allowed. Totals `stop=0 note=200 rows=111716`
    (NOTE 194 as at 3e, +3 admitted, +3 against 3e); INFO 97.
    - Vectors `ne1/0001`-`0021` match; `ne1/0019`-`0021` are `"f"`, `"a"`, `"x"`, named at o3e already.
    - `syntax/lexical/asi/0005` matches (value 2).
    - V040 `""`, V043 `""`, V044 `"#m"` and V045 `"k"` are unchanged.
    - The 82 snippets and 86 B-1 probes are unchanged; c3f-dev1 confirms the snippet and probe answers and the three
      bundle moves.
  - e-eval-neg: `stop=0 note=0 rows=694`.
  - e-annexb-neg: `stop=0 note=0 rows=2102`.
  - e-class-neg: `stop=0 note=0 rows=5924`; `class-name-static-initializer-default-export.js|original` stays failed.
  - Any other move stops (131a, 98a). A predicted move that does not happen leaves an unused allow row and is not a
    stop.
- **Q-155-115 on-stop form** (design-3f section 12, pre-drafted; 90a's end applies to 3f; no owner route for 3f):
  - Header: `3f step c`. Blocks: 3f's step d. Fill the `<...>` fields from check-step.txt and timing.txt.
  - Question text: "The timing test (2,000 vs 500 top-level functions, bound 8.0x) failed at 3f's step c, <ratio>x
    (<wide> ms vs <base> ms); its same-binary 35c rerun passed in <duration>. Your answers 136a and 147a were for 3c
    and 3e only ...".
  - Options:
    1. "Host timing, continue (Recommended)": a v13 fix adds a 3f row to the per-commit owner table and carries 3f's
       a-c; both failing still stops.
    2. "Host timing, 3f and 3g".
    3. "Measure first".
  - The both-failed form asks the same facts with "Measure first (Recommended)", "Retake step c once" and "Hold 3f".
  - NEXT_Q is Q-155-124; Q-155-115 stays held for this on-stop case, and Q-155-106 stays reserved.
- **Budgets left for 3f:** compile 5 and development 2 remain; diag has none left; modules 0. If part B's gated steps
  find any unpredicted move, the stage stops.

## 8. Backup and close

Appended after the backup (section 9).

## 9. Backup and close (log lines 69-77)

- **First staging (not pushed).** It used `b1/notes/RB-28-impl-backup/files.txt` (c25c4658, 189 paths, the whole
  c3f-dev1 folder). Its hygiene passed, but backup-v13.sh printed a null-byte warning from the binary
  `build.log.gz` (`hygiene-no-push-1.txt`). It was removed and restaged with RB-21's dev subset.
- **Second staging.** `files-2.txt` (e1045011) lists 171 paths, all under sjl155-backup/ and 0 wf-output.
  `staged-sha256-2.txt` (dbc49004) records the staged sums. `hygiene-no-push-2.txt` gave hygiene OK.
- **Push:** backup commit **099940340d41740bd7ec1268f8fa2c18bdfddb19** (tree 9ce99dee), parents ad86af63 and
  9c7a5dda, a fast-forward ad86af63..09994034 (`backup-push.txt` eb691df9).
  - Checked afterwards by ls-remote, merge-base and the sorted blob sums, which equal the staged sums (0f85f37e).
  - The message is cmp-equal to `backup-message.txt` (4edaf626).
  - The staging folder was removed. `b1/notes/plan.md` gained backup-v13.sh's line and is now 6f804a38.
- **Own departures:** actions-v13.log L41279 (a /dev/stdin redirect into a head -0 filler, which blocked and was
  stopped by its task id) and L41288 (a status print and a mis-formed cat-file call). Both were read only.
- **running-stages.txt** keeps the RB-28 implementer row (85479ea4) for part B: part A did not stop, so it is not
  set to none.
- **Not cont-listed:** this report and the backup records are listed in the close batch that follows (log line 79).
  The log and `b1/notes/plan.md` (6f804a38) are not listed; the next part makes dated copies of them.

## 10. Part B: the gated steps and commit 3f (the part B implementer)

Written by the part B implementer. Sections 0-9 above are `RB-28-report.md` e812bd5b byte for byte (that file is
cont-listed, so this report is a new path: DEPARTURE actions-v13.log L41899, planned). Stage log lines 99 onward
(`b1/notes/RB-28-actions.log`, cited as "log Ln"); the shared v13 log is cited as "AL Ln". Sections 10.0-10.7 were
written before the closing backup push, 10.8-10.9 after it.

### 10.0 Result

- **COMMIT 3f MADE.** `commit-candidate-v13.sh` fast-forwarded `sjl-15-5` from o3e
  `9c7a5ddaacead9d2ae993404b62abda1e0d6ac7a` to o3f `f95342dc1617ad0c111dfcd3beb34be798c9c817` (tree f739ad6e, one
  parent o3e): the gated object itself, never amended; 5 files changed, 230 insertions, 41 deletions. Not pushed.
  Record `b1/c3f-g/commit-candidate.txt` 49cca054 (log L146).
- **All seven gated steps ran under list a325089e and came out exactly as predicted.** The timing test passed its
  first taking at step c, so there was no c-35c rerun and no stop; Q-155-115 was not needed and Q-155-124 is unused.
- **Label map** `b1/c3f-g/label-map.txt` ec12c563 (the identity: a=a b=b c=c d=d, each e step to itself) and
  `label-map.sha256` dd7b327d, written before the merge.
- **Bundle** `b1/bundle/sjl-15-5.bundle` 939bcd17810874cefcb6d371f515dafde379978f76ed04520f2445a32df585cf
  (498062268 bytes), head f95342dc refs/heads/sjl-15-5, by commit-candidate's own create, verify and mv step.
- No compile, development, diag or modules check was spent. Budgets left for 3f: compile 5, development 2, diag 0,
  modules 0.

| step | runs.tsv | SUMMARY (check-step.txt) | rows.tsv | vs b1/c3e-g | reading |
|---|---|---|---|---|---|
| a | rc=0 wall=348.2s | `SUMMARY a stop=0 note=1374 rows=213926 rc=0` (0416825e) | f3242ad8 | cmp-equal | readings/a-reading.txt f0ed9938 |
| b | rc=0 wall=392.9s | `SUMMARY b stop=0 note=700 rows=107196 rc=0` (453bcee9) | 11ca1730 | cmp-equal | readings/b-reading.txt f6876932 |
| c | rc=0 wall=269.7s | `SUMMARY c stop=0 note=0 rows=7552 rc=0` (e00e323e) | 94df923a | = c-35c and `$REF/c` | readings/c-reading.txt 15b52e7d |
| d | rc=0 wall=3106.4s | `SUMMARY d stop=0 note=200 rows=111716 rc=0` (1482a36f) | 8537cb72 | the 3 predicted lines | readings/d-reading.txt 7e8cefff |
| e-eval-neg | rc=0 wall=665.9s | `SUMMARY e-eval-neg stop=0 note=0 rows=694 rc=0` (c96f0596) | 5321421e | equal; = `$REF` | readings/e-eval-neg-reading.txt 0661d036 |
| e-annexb-neg | rc=0 wall=1966.9s | `SUMMARY e-annexb-neg stop=0 note=0 rows=2102 rc=0` (b1d4002a) | b4c9c12e | equal; = `$REF` | readings/e-annexb-neg-reading.txt d3efaf3e |
| e-class-neg | rc=0 wall=4775.9s | `SUMMARY e-class-neg stop=0 note=0 rows=5924 rc=0` (bd04709e) | da520194 | equal; = `$REF` | readings/e-class-neg-reading.txt 4597a9ba |

### 10.1 Re-entry, departures, S-7 and filing (log L99-L107)

- **Re-entry** (log L100; read 2026-12-17T10:44:28Z to 10:44:49Z). Every value matched the brief: records 7f775497;
  list a325089e (26; `-c` 0 lines but config-v13.sh, hashed only); MANIFEST a14f1e78 (`-c` 0); admit 57368f73;
  `$REF` and the eight b1/c3e-g folders' hashes.txt 0 lines each; c6 bfa7a81c; message-3f-c4.txt 973117f8; o3f a
  commit with the single parent o3e, tree f739ad6e, 0 branches and 0 refs containing it, body cmp-equal to the message,
  diff names cmp-equal to paths.txt; cont-check `5a45bbfd… 10200 entries` (pair AL L41436-L41437); live empty (AL
  L41433-L41435); gated.txt `none 2026-12-17T09:59:59Z`; launch-events.log 356 lines; worktree HEAD o3e, porcelain 0;
  no dotnet, node or v13 process; ls-remote backup 01373c65, main 18345e2b.
- **Late and own DEPARTUREs** (log L101): AL L41440 (the part A verifier's five slips, its problems items 1-5), AL L41443
  (the paper check's two), AL L41448 (my own early read slips; see 10.6).
- **Filing** (log L102-L103, at 2026-12-17T10:46:45Z): HASHCHECK of `b1/c3f/commit-id-o3f.txt` (AL L41451) and of the
  allow draft (AL L41454) first; then `b1/c3f-g` and `b1/c3f-g/read` made;
  - `b1/c3f-g/commit-id.txt` 685661bc, a byte copy (`3f^If95342dc…$`, 44 bytes);
  - `b1/c3f-g/allow-prev.txt` 1c6445e69024fa928e24f54b90b83199367ca0a4dac2409e9f61c96db4c7262d (0444, 845 bytes):
    a 3-line comment header and the draft's three data rows copied whole. Fields 1-4 of the data rows hash to 68613363
    on both sides, and the whole data rows to d32ceeb7 on both sides (= the draft's);
  - read/ copies (0444): the S-7 copy `RB-28-B-running-stages-85479ea4.txt`, `RB-28-B-notes-plan-c4a4dda4.md`, and
    the log as it stood, `RB-28-B-actions-5f9537ac.log`.
  - No copies of message, paths or deleted (RB-22 made none).
- **First cont batch** at 2026-12-17T10:47:06Z (log L105), before the running-stages rewrite and c3f-a: the five filed
  files and `b1/c3f-paper/paper-check-rb28.md` 8fc112ef. Cont list 2faed4eb (10206); HASHCHECK OK 6 of 6.
- **running-stages.txt** rewritten at 2026-12-17T10:47:35Z with the RB-28 part B row (fddab631; log L107), after a
  cmp -s against the listed S-7 copy.
- **Cleanup before a** `b1/c3f-g/cleanup-before-a.txt` 32f42bde (both trees absent; log L108).

### 10.2 The gated steps (log L109-L143)

Each step had a PREDICTION line in an earlier second than its launch call's first V13CHECK, a RUN FORM line holding
the exact text (`bash -c "$CMD"`, no script file; `env -C <s155>` in place of RB-22's `cd <s155> &&`), the pair
lib+launch-v13.sh, launch-v13.sh's own stdout line (teed into `b1/notes/RB-28-B-launch-c3f-<step>.txt`), one-at-a-time
foreground waits `timeout 590 tail --pid=<launcher> -n 0 -f b1/notes/trailers.txt | wc -c` each with one tail of
launch-events.log, then the end line, a reading under `b1/c3f-g/readings/`, the pair lib+cleanup-v13.sh and the cleanup.

Launch form (step a; the others differ only in label, step and out):
`env -C $S -u A3_PREV_LABEL -u A3_A_LABEL -u B1_LABEL -u B1_DEV_SNIPPETS
B1_LIST_SHA256=a325089e7e7966b0e2bcd7fcdc468951ad61a3a2ab0550a15457a6a9b3e51ec6 B1_STAGE=RB-28 A3_PREV=$S/b1/c3e-g
A3_ALLOW=$S/b1/c3f-g/allow-prev.txt B1_COMMIT_ID=3f B1_PROBES=$S/b1/inputs/b1probes-86
B1_SNIPPETS=$S/b1/inputs/snippets-d-82 bash $V/launch-v13.sh c3f-a a f95342dc1617ad0c111dfcd3beb34be798c9c817
$S/b1/c3f-g/a`.

| step | PREDICTION (log line) | launch pair | pid | start -> exit | hashes.txt | cleanup after |
|---|---|---|---|---|---|---|
| a | 10:48:11Z (L109) | AL L41484-L41485, 10:48:21Z | 29354 | 10:48:29Z -> 10:54:18Z rc 0 | a89b71e4 (27) | 67f79643 (1657 + 238 MiB) |
| b | 10:55:27Z (L114) | AL L41524-L41525, 10:55:34Z | 31882 | 10:55:41Z -> 11:02:14Z rc 0 | 1917b16f (62) | b7528d1a (2013 + 238 MiB) |
| c | 11:03:11Z (L119) | AL L41564-L41565, 11:03:19Z | 3885 | 11:03:25Z -> 11:07:56Z rc 0 | 0f41a026 (30) | c5a15b45 (1745 MiB) |
| d | 11:08:51Z (L124) | AL L41605-L41606, 11:08:58Z | 6912 | 11:09:05Z -> 12:01:42Z rc 0 | 12647f1e (117) | 3d0c28d6 (1712 MiB) |
| e-eval-neg | 12:02:59Z (L129) | AL L41650-L41651, 12:03:08Z | 21033 | 12:03:14Z -> 12:14:20Z rc 0 | dfa1ae3f (26) | 5b472a2a (1615 + 238 MiB) |
| e-annexb-neg | 12:14:55Z (L134) | AL L41690-L41691, 12:15:03Z | 29973 | 12:15:10Z -> 12:47:57Z rc 0 | 8ac99962 (26) | fd0984c6 (1615 + 238 MiB) |
| e-class-neg | 12:48:34Z (L139) | AL L41730-L41731, 12:48:40Z | 23220 | 12:48:47Z -> 14:08:23Z rc 0 | 68572066 (26) | b70fbabe (1615 + 238 MiB) |

**Every step:** the check-step.txt header reads prev=`<abs>/b1/c3e-g/<step>` (c: `<abs>/b1/c3e-g/c-35c`, through the
label map c9f5ff20), admit 57368f73 and allow `<abs>/b1/c3f-g/allow-prev.txt` 1c6445e6. env.txt names
B1_LIST_SHA256=a325089e, `A3_PREV=<abs>/b1/c3e-g`, `A3_ALLOW sha256 1c6445e6…`, `A3_ALLOW listed by
2026-12-17T10:48:29Z (cont-recorded), the commit's first launch 2026-12-17T10:48:29Z`, commit id 3f from commit-id.txt
685661bc and `parent 9c7a5dda…; previous folders taken at 9c7a5dda…` (no docs hop). Archive commit f95342dc; frozen 5
and Frontend freeze OK; WARNINGS new=0; check-stops empty. Each run's launch and run-step lines carry 0 FAIL or
REFUSED.

**The steps:**
- **a:** NOTE 1374 (a|K 675, a|P 699), 0 against 3e; NOTE lines fa269b11 = c3e-g/a's; INFO 0; rows.tsv cmp-equal to
  c3e-g/a's; 0 InvalidOperationException rows.
- **b:** NOTE 700 (b|dump 698, b|unclassified 2), lines c44646cf = c3e-g/b's; INFO 0; rows.tsv cmp-equal (233 b|test
  rows), so the prepared hashes are unchanged; tests.rc 0 for the four projects; classify-ref(-k) 05a958f6,
  classify-prev(-k) d9d1ae81, codes-K 4fdc1c51, codes-P ba1161e7, codes-aid d9278f76, codes-ids 809f9e24, each equal
  to c3e-g/b's.
- **c:** the timing test passed its first taking (`outcome=Passed duration=00:00:17.6729999`); STOP 0 NOTE 0 INFO 0;
  rows.tsv 94df923a cmp-equal to `b1/c3e-g/c-35c` and to `$REF/c`, so its one difference from `b1/c3e-g/c` (L412, the
  timing key) is no move; tests.rc 0 for Compiler, Parser and Integration; no STEPC.txt and no c-35c folder;
  Issue966 84 rows passed.
- **d:** STOP 0; rows.tsv 8537cb72 differs from `b1/c3e-g/d/rows.tsv` in exactly three lines: L242
  `d|probe|V039-NE1` `""` -> `"f"`, L244 `V041-NE1` `""` -> `"a"`, L245 `V042-NE1` `""` -> `"x"`. Each is a NOTE
  `against the previous commit, allowed (b1/c3f-g/allow-prev.txt:4|5|6)` and is admitted against `$REF` by
  admit-v13.tsv:2260-2262.
  - NOTE 200 = d|probe 125, d|snippet 38, d|vec 37; 3 with prev=. The other 197 are 3e's 194 non-prev lines plus the
    three admit lines (a sorted comparison).
  - INFO 97, all d|b1probe MATCH, 0 prev=: 3e's 98 less ff2's prev line; the two 140a-list MATCH lines now name
    commit 3f (one awk over both files). 0 unused-allow lines.
  - Vectors `ne1/0019`-`0021` match `"f"`, `"a"`, `"x"`; `syntax/lexical/asi/0005` matches (f64 2). V040 `""`, V043
    `""`, V044 `"#m"`, V045 `"k"`. The 82 snippet rows and 86 b1probe rows equal 3e's. 208 lines differ from `$REF/d`
    (3e: 205).
  - check-step header `b1ref-list=v13/docs/b1probe-ref-2026-12-16-140a.tsv d4a690f4 … this commit 3f`; env.txt
    `B1REF-140A b1ref-ext OK commit 3f`.
- **The e steps:** each STOP 0, NOTE 0, INFO 0, rows.tsv cmp-equal to b1/c3e-g's and `$REF`'s.

| step | passed | failed | skipped | run_test262 |
|---|---|---|---|---|
| e-eval-neg | 660 | 0 | 34 | rc=0, as 3e |
| e-annexb-neg | 1999 | 4 | 99 | rc=1, as 3e (block-decl-func-skip-arguments.js and script-decl-lex-collision.js, original and terser) |
| e-class-neg | 5144 | 33 | 747 | rc=1, as 3e (failed key list c611893b; class-name-static-initializer-default-export.js original failed, -anonymous/-decl/-expr passed) |

Walls: a 348.2s (3e 341.4s), b 392.9s (399.2s), c 269.7s (3e's first taking with its rerun 320.1s), d 3106.4s
(3252.4s), e-eval-neg 665.9s (675.1s), e-annexb-neg 1966.9s (1811.8s), e-class-neg 4775.9s (4873.2s). Wall is not
a gated figure; recorded only.

### 10.3 commit-candidate, label map, bundle (log L144-L147)

- **Before it** (log L144): message-3f-c4.txt 973117f8, paths.txt efa84fd6, deleted.txt e3b0c442, commit-id.txt
  685661bc and allow-prev.txt 1c6445e6 HASHCHECK OK (AL L41770-L41784); live empty (AL L41785-L41787); gated.txt
  `none 2026-12-17T14:08:23Z`; each step's last exit line rc=0. The PREDICTION line (log L145) came first.
- **The call** (RB-23's form with part A's path guard form): `commit-candidate-v13.sh <abs>/b1/c3f-g f95342dc…
  9c7a5dda… f739ad6e… <abs>/b1/c3f/message-3f-c4.txt <abs>/b1/c3f/paths.txt <abs>/b1/c3f/deleted.txt --folder
  Broiler.JS/Broiler.JavaScript.Compiler/ --no-backup`, with B1_LIST_SHA256=a325089e, after the pair
  lib+commit-candidate (AL L41788-L41789). rc 0, `COMMIT-CANDIDATE OK` (14:09:28Z to 14:09:40Z).
  - `step <s>: <s> rc 0, hashes, env and exit line OK` for all seven steps; no carry and no owner route.
  - msgcheck rc=0; `pathguard 9c7a5dda..f95342dc: 5 changed, 5 declared (incl. 0 deleted)` rc=0; greps rc=0; frozen
    OK 5; Frontend freeze OK.
  - Label map ec12c563 and its sum dd7b327d written before `git merge --ff-only`: `Updating 9c7a5dda..f95342dc`,
    `Fast-forward`, `5 files changed, 230 insertions(+), 41 deletions(-)`.
  - Bundle `.new is okay`, then 939bcd17, head f95342dc. b1/bundle holds only that file.
- **After it:** worktree on sjl-15-5 = HEAD = f95342dc, porcelain --ignored 0; main checkout 18345e2b, porcelain 0.
- **Cont batch** at 2026-12-17T14:10:09Z (log L147), 32 files: the cleanup record before a; per step its hashes.txt,
  reading and cleanup record; commit-candidate.txt, label-map.txt and label-map.sha256; the seven launch outputs.
  Cont list fc879a26 (10238). HASHCHECK OK 32 of 32. The label map is listed before 3g's first step.

### 10.4 Not taken

- No step retaken; no c-35c rerun (none was needed); no allow row added or changed; no admit change; no hashed or
  frozen file edited (RB-28-report.md e812bd5b is unchanged; this report is a new path).
- No by-hand dotnet or node; no by-hand read of config-v13.sh (hashed only); no fetch (ls-remote only); no background
  loop or poll; no wrapper script file; no check-step by hand; no by-hand v13 call during a live gated run.
- No push of sjl-15-5, no PR and no CI. The only worktree move was commit-candidate's own `git merge --ff-only`.
- No owner question: Q-155-115 not needed, Q-155-124 unused, Q-155-106 reserved.

### 10.5 Departures and slips of part B

Each was recorded by `lib dep` (pair lib+lib first), between runs.

1. **AL L41440** (late): the part A verifier's five slips (its problems items 1-5).
2. **AL L41443** (late): the paper check's two read-only slips (a harness spill; an `ABSENT <path>` echo).
3. **AL L41448** (own, before the first write): a `; echo` separator between two reads of harness meta files; a
   present/ABSENT printf loop; a process substitution `<(true)` typed by mistake (it read nothing); a MANIFEST `-c`
   run outside its folder (relative paths failed; redone under `env -C`); two harness spills not read; reads of the
   part A verifier and paper check transcripts in the harness folder (to name the verifier's slips). The first try of
   this dep was refused by dep itself (a one-second stamp crossing), leaving its pair AL L41444-L41445 with no
   DEPARTURE line.
4. **AL L41647** (own, after c3f-d's exit line and before its cleanup): a read call wrote a transient file
   `b1/c3f-g/readings/d-note-ref-now.txt` (removed by rm -f of its literal path before any listing; find 0) and used a
   process substitution in an INFO diff; the comparison was redone by one awk.
5. **AL L41899** (planned): this report's new path (above).

Slips recorded in the log without DEPARTURE lines (none wrote a gated file or touched a gated input):
- **Log L104-L106:** one printf with a two-field format and three texts put the CONT BATCH and READING entries on one
  line 105 without a stamp in front; CORRECTION log L106. Log L103's garbled `1c6445e6a short sum` is corrected by
  log L104.
- **Log L107:** an earlier `cmp -s` in the running-stages call named an unset variable and compared nothing (its rc
  was not used); the rewrite rested on the second, correct cmp.
- **Log L108:** the cleanup `--plan` output was counted by wc -l, not read whole.

No gated result depends on any item above, and no retake is proposed.

### 10.6 Session points (none decided here)

- **SP-1:** accept AL L41440, L41443, L41448, L41647 and L41899, with the log-only slips above, as departures with no
  retake.
- **SP-2:** take commit-candidate's own bundle step as the bundle anew (939bcd17, head f95342dc), as for 3d and 3e.
- **SP-3:** the report of record for RB-28 is `b1/notes/RB-28-report-B.md` (sections 0-9 = RB-28-report.md e812bd5b,
  then section 10). The next stage's first batch lists it and this stage log as they finally stand, a dated copy of
  `b1/notes/plan.md` (backup-v13.sh appends to it) and its own S-7 copy.
- **SP-4:** 3g's gated steps take `A3_PREV=b1/c3f-g`; its label map ec12c563 is the identity (c -> c), and
  `c/rows.tsv` 94df923a is the whole 7552-row population. 3g still stops on a timing-only step-c fail (147a was 3e
  only); 3g inherits 3e-09 and the arrow `var arguments` family (146a), R-3e-9 and the 3f carried nits (the
  AssignIdentifier double compile, the eval-shadow parenthesised clear, the VA width nit).
- **NEXT_Q:** none pending; Q-155-124 is the next new number; Q-155-115 stays the held on-stop form; Q-155-106 reserved.

### 10.7 Backup and close (log L148-L156)

- **Close order ((liv) SI-2):** the pair lib+lib, then HASHCHECK of `trailers.txt` OK 46abfaae (AL L41900-L41902,
  14:12:26Z), then the message `b1/notes/RB-28-B-backup/backup-message.txt` 30c53ea4 (18 lines; its last two lines
  cmp-equal to trailers.txt; 0 body lines matching `b1/`, an at-sign, `c-35c`, `dev-` or `c3f-`).
- **Step-file names compared with commit 3e's backup list before staging ((liv) SI-3):**
  `b1/notes/RB-28-B-backup/stepfile-compare.txt`. 3e had 226 step-folder files; this list has 212. Absent here: 3e's
  nine c-35c records, c/STEPC.txt, q-155-110-filled.md, stepc-owner.txt and its five read/ copies (none exist for 3f).
  Here only: this stage's three read/ copies. Per step the counts equal 3e's (a 14, b 21, d 97, each e step 14,
  readings 7) except c (15 = 16 less STEPC.txt).
- **File list:** `files.txt`, 227 paths, 0 wf-output paths. Staged sums `staged-sha256.txt` a0c38346 (227). Every staged
  file was cmp-equal to its source, and the staged path set equals files.txt.
- **Hygiene and remote check:** `backup-v13.sh --no-push` gave hygiene OK (`hygiene-no-push-1.txt` afdf42a9).
  ls-remote before the push gave 01373c65 (`lsremote-before-push.txt` 0194667e).
- **Push:** `backup-v13.sh`, rc 0 (`backup-push.txt`; stderr `backup-push-stderr.txt`: the remote's moved-repository
  notice and the push line `01373c65..dd123aa5`).
  - Backup commit **dd123aa5dd121d3551eb947379fbdf10dd9603e8**, tree 18cad9e0. Its parents are 01373c65 and o3f
    f95342dc (sjl-15-5's head).
  - A fast-forward 01373c65..dd123aa5 (merge-base --is-ancestor OK); ls-remote afterwards was equal.
  - The tree holds 227 files, all under `sjl155-backup/`, with 0 wf-output paths. Every blob equals staged-sha256.txt
    (`tree-sha256-check.txt`), and the message is cmp-equal to backup-message.txt.
  - The staging folder was removed after the checks.
  - backup-v13.sh appended its line (14:13:58Z) to `b1/notes/plan.md`, which now reads 2a259551 (70 lines).
- **What the backup carries:** the stage log's lines 1-150 (staged 6439e91e); this report's sections 0-10.6 (staged
  a4d8a304); `b1/notes/plan.md` as c4a4dda4, before backup-v13.sh's append; the commit folder's records in 3e's
  selection with this stage's read/ copies; the seven launch outputs; the paper check; the cont list fc879a26.
- **Close cont batch** at 2026-12-17T14:14:56Z: the nine RB-28-B-backup records and the in-stage S-7 copy
  `b1/notes/RB-28-B-close-running-stages-fddab631.txt`.
  - Cont list **a2c636ec1e418c38114e4cd57ca51de68b060df51c05974f28db3f55a591191a** (10248 entries).
  - HASHCHECK OK 10 of 10 (AL L41927-L41954).
- **running-stages.txt** reads `none 2026-12-17T14:15:08Z` (ba3eaa74).
- **Left for the next stage's first batch:** this report (`RB-28-report-B.md`) and the stage log as they finally
  stand, and a dated copy of `b1/notes/plan.md` (2a259551).
- **Departures of the close:** AL L41905 (a helper file written and removed in the step-file compare call), AL L41908
  (a process substitution in the first staged-set compare, redone by a pipe), AL L41917 (a status-only rc print in the
  push call); log L155 corrects a malformed time form in log L154. None touched a gated file, the commit or the backup.

### 10.8 Final state (log L157)

- **sjl-15-5 = f95342dc1617ad0c111dfcd3beb34be798c9c817 (commit 3f)** in `/home/user/js-sjl155`. The worktree is clean,
  and the branch has never been pushed.
- **Main checkout:** 18345e2b, porcelain 0. Broiler.VM: 731c0afc, porcelain 0.
- **Backup branch** `claude/busy-lamport-m3yprr-sjl155-backup` = dd123aa5. Bundle `b1/bundle/sjl-15-5.bundle`
  939bcd17, head f95342dc.
- **Machine:** gated.txt `none 2026-12-17T14:08:23Z`; launch-events.log 377 lines. Nothing is live: no build tree,
  suite, staging folder or stray file.
- **actions-v13.log for part B:** L41433-L41959 hold 417 V13CHECK, 102 HASHCHECK and 8 DEPARTURE (L41440, L41443,
  L41448, L41647, L41899, L41905, L41908, L41917), with 0 FAIL or REFUSED.
- **Commit folder `b1/c3f-g`** is the commit's record: all seven steps, commit-id.txt, allow-prev.txt,
  commit-candidate.txt and the identity label map ec12c563 (listed); seven readings and the cleanup records. It is
  ready to be commit 3g's A3_PREV.
- **Owner questions:** none pending, none drafted. Q-155-124 is the next new number; Q-155-115 stays the held on-stop
  form; Q-155-106 stays reserved.

## 10.9 Part B review fixer (appended after 10.8; the sections above are not edited)

Three review lenses read part B: moves, gate-procedure and commit-and-hygiene. They found no unpredicted result and
nothing that needs a code change, a changed prediction, a gated input or a re-run. There is no stop and no owner
question; Q-155-124 is still unused. Every finding holds and is handled by appended lines only:

- **CORRECTION to the e-class-neg row of the launch table (line 289, not edited):** the AL pair L41730-L41731 is
  stamped 2026-12-17T12:48:41Z, not 12:48:40Z (12:48:40Z is the RUN FORM stamp). Stage log line 141 gets the same
  correction.
- **CORRECTION, late departures in part B:** besides the 8 DEPARTURE lines of 10.8 (L41440-L41917), part B made 17
  status-only prints of PIPESTATUS (the 7 launches, the 8 cleanups, commit-candidate and the --no-push hygiene call),
  one `== <step>` separator loop during the live c3f-e-class-neg run (13:18:49Z, read only, no v13 call) and one cmp -s
  on an unset variable (line 107). All are recorded late as DEPARTURE actions-v13.log L41962. Each rc stands, since it
  is also read from the tee outputs, launch-events, runs.tsv and check-step.rc. "No departure seen during the run" for
  e-class-neg reads "one departure of form, recorded late".
- **Reviewers' own slips:** DEPARTURE L41965 (moves), L41968 (commit-and-hygiene; its transient file sjl-rest2/x was
  removed at 14:19:37Z and is absent) and L41971 (gate-procedure). The fixer's own slip is L41974, and its planned
  departure L41977 (running-stages.txt stays none through the fixer).
- **Backup coverage:** backup dd123aa5 holds earlier byte-prefixes of this report, the stage log, b1/notes/plan.md and
  the cont list. No backup was made by the fixer. The next stage's first cont batch and first backup carry this report
  and the stage log as they finally stand, the cont list a2c636ec and a dated copy of b1/notes/plan.md 2a259551 (SI-1).
