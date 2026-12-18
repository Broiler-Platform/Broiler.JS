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
