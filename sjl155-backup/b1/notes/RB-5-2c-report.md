# SJL-15.5 B-1 redo, stage RB-5-2c (B1_STAGE=RB-5): commit 2 retaken under answer 116a and made

Implementer's report. Written 2026-12-14 (UTC). Every figure below names the file it comes from. Paths are relative to
`s155/` unless absolute. The stage log is `b1/notes/RB-5-2c-actions.log`. V13CHECK, HASHCHECK and DEPARTURE lines are
in `b1/notes/actions-v13.log` from L3778.

## 0. Result

- **COMMIT 2 MADE.** `sjl-15-5` was fast-forwarded from commit 1a `153e42e8` to o2r
  `5999dca4912f16ff1699e121a04c36545a2f4c4d` (tree `0081301c391ce170c63f4205a7501f6616e82765`, parent `153e42e8`).
  This is the gated object; it was never amended and no new commit object was made. It was not pushed.
  Source: `b1/c2r/commit-candidate.txt` 523e5f39, 'COMMIT-CANDIDATE OK'.
- **All seven gated steps are clean** under v13 list `424423fb`. Each has rc 0, check-step.rc 0 and STOP 0. Every
  move against commit 1a is an allow-file row, and every move is admitted against the reference.
- **No stop.** Q-155-74 was not drafted. NEXT_Q stays Q-155-74.
- **Checks left for commit 2:** compile 4, development 1. None was spent here.
- **Next by plan:** RB-5-3 (the merge of main after commit 2 per 97a, then R1).

## 1. Re-entry (log line 2)

All checks were taken 08:15:03Z-08:15:19Z with B1_LIST_SHA256 exported.

- **main checkout:** broiler.js main `18345e2b`, porcelain 0, 2 worktrees.
- **worktree:** `/home/user/js-sjl155` on [sjl-15-5] at `153e42e8`; `status --porcelain --ignored` 0 lines.
- **o2r:** a commit, tree `0081301c`, one parent `153e42e8`, in no branch. Its message is cmp-equal to
  `b1/c2/message-2.txt` 4c7f6204, and `b1/c2/src` -c OK against `src-sums-o2r.txt`.
- **lists:**
  - v13 list `424423fb` -c OK (26 entries);
  - v13 MANIFEST 4dcf46da -c OK;
  - `$REF/MANIFEST.sha256` 93158930 -c OK;
  - cont list c60225fd (338) OK.
- **v13 checks:**
  - live empty;
  - pin-check rc 0, output `b1/notes/RB-5-2c-pin-check-20261214.txt` 8c2971c0, byte-equal to RB-5-2b's.
- **machine:**
  - gated.txt 'none 2026-12-14T07:42:09Z'; running-stages 'none 2026-12-14T07:59:14Z' (7b568f6d);
  - no dotnet, MSBuild, VBCSCompiler, node, flock or tail process; no v13 script process;
  - build tree and suite absent; v13/tmp empty.
- **backup tip:** ls-remote gave `d719b1f25d185bc0fca3f990e41151bf06064677`, as expected.
- **paper check:** `b1/c2r` held only `paper-check-116a.md` (329587df, mtime 08:13:13Z).
- **Not yet reached:** commit 2's timing test (step c, 90a) had not been reached at o2r before this stage (RB-5-2b SI-3).

## 2. Records written and listed before the first launch (log lines 3-5)

**S-7.** These were copied by `cp -p` before running-stages.txt was rewritten:
- running-stages as found: `b1/notes/RB-5-2c-running-stages-7b568f6d.txt`;
- `sjl-rest2/plan.md`: `b1/notes/RB-5-2c-plan-69b6f7b5.md`;
- the cont list: `b1/notes/RB-5-2c-cont-list-c60225fd.txt`.

**Note-3.** `rb2a/design-2-amendment-2026-12-14-113a-note-3.md`, sha256 30331b00 (48 lines), a new file.
- It edits none of design-2 047d7d8d, the amendment 9d99fb8f or note-2 7a4f5196.
- Section 1 is answer 116a verbatim. Its L22 is cmp-equal to common-rules L1031.
- Section 2 holds the two step-b rows. They close design-2 4.1's open step-b note; nothing else changes.

**`b1/c2r/commit-id.txt`.** a7918f7c: '2 TAB 5999dca4...', 43 bytes, cmp-equal to `b1/c2/commit-id.txt`.

**`b1/c2r/allow-prev.txt`.** ee331cb660a609975da17e982f6b6b01cb7af02fc3a1150c01063bb9af83cfd2, 11 lines.
- Lines 1-9 are cmp-equal to `b1/c2/allow-prev.txt` 748a710d.
- Lines 10-11 are the 116a rows, in part C's two-field form:
  `b TAB b|unclassified|K|J000072|sloppy TAB refused Broiler.JavaScript.Runtime.JSException:SyntaxError TAB accepted - TAB design-2 4.1 step b; 50a; 59a (116a)`.
  The J001979 row is the same with its own id.
- The sum equals the paper check's informational sum.

**Checks of the allow file:**
- **`b1/c2r/allow-rows-check.txt`** ce4a7e56, RESULT OK.
  - Rows 1-9 read the same as RB-5-2b's check.
  - Rows 10-11: the previous answer is EQUAL to commit 1a's step-a parse corpus K row (outcome SPACE type). It also
    equals the first two fields of `b1/c1a/a/rows.tsv` L141 and L3933, `$REF/a`'s parse corpus, and
    `b1/c2/b/check-stops.tsv`'s prev column. The new answer equals that file's now column.
  - Both rows are admitted against the reference by admit-v13.tsv 2135 and 2137.
- **`b1/c2r/allow-check-1.txt`** 5ab24e51: v13's `allow-check` gave 'ALLOW OK ... rows=11'.

**First cont batch** (2026-12-14T08:17:35Z): 12 files, d28b5d33 (350). They are:
- RB-5-2b's closed log daf695d9 and its report 0042ec6f, at their own paths;
- the three S-7 copies and the pin-check;
- the paper check 329587df and note-3;
- commit-id.txt, allow-prev.txt and its two checks.

Every file was HASHCHECK OK. The first launch followed at 08:18:31Z. Run-step's env.txt then records
'A3_ALLOW listed by 2026-12-14T08:18:31Z (cont-recorded), the commit's first launch 2026-12-14T08:18:31Z'.

**running-stages.txt** was rewritten at 08:17:50Z. Its first column is RB-5 and its text names RB-5-2c.

## 3. The seven gated steps (log lines 8-35; readings in `b1/c2r/readings/`)

One gated run at a time. Each launch followed the (xl) pair lib+launch and a LAUNCH line that states its run form.
Each wait was one or more foreground `timeout 590 tail --pid=<launcher pid>` calls, each followed by one tail of
launch-events.log. A cleanup came after each step, its line written after the step's end line.

| Step | gate PASS / exit | wall | SUMMARY (check-step.txt) | hashes.txt | Moves against commit 1a | Allow rows used | Reading |
|---|---|---|---|---|---|---|---|
| a | 08:18:31Z / 08:24:04Z | 332.9 s | `stop=0 note=1376 rows=213926 rc=0` (b849d1a7) | 891c2260 | 2: L141, L3933, K J000072/J001979 sloppy, refused -> `accepted\|-\|-` | 1, 2 | a-reading f017c6c9 |
| b | 08:24:51Z / 08:31:18Z | 386.3 s | `stop=0 note=702 rows=107196 rc=0` (91dfc979) | aa836e25 | rows.tsv cmp-equal; part C: the 2 K unclassified rows | 10, 11 | b-reading af9d0079 |
| c | 08:32:06Z / 08:36:50Z | 283.3 s | `stop=0 note=0 rows=7552 rc=0` (81ea8469) | 1d233ba9 | none (rows = c1a = `$REF/c`, 94df923a) | none | c-reading 9f9db047 |
| d | 08:38:42Z / 09:35:46Z | 3424.3 s | `stop=0 note=159 rows=111716 rc=0` (1c197046) | 4cd2ef8c | 7: probes T112, T113, T114, T117 (message only); vectors ee0097, ee0111, ee0147 | 3-9 | d-reading 40fbf7f5 |
| e-eval-neg | 09:36:49Z / 09:48:11Z | 681.6 s | `stop=0 note=0 rows=694 rc=0` (37e37c3d) | 0e688e72 | none (660/34; = c1a = `$REF`) | none | be1e7a74 |
| e-annexb-neg | 09:48:45Z / 10:21:21Z | 1955.8 s | `stop=0 note=0 rows=2102 rc=0` (4e7a84ea) | 549c4d68 | none (1999/99/4; = c1a = `$REF`) | none | d53d2bbe |
| e-class-neg | 10:21:55Z / 11:41:07Z | 4751.4 s | `stop=0 note=0 rows=5924 rc=0` (559fa5e4) | 926fe5f5 | none (5144/747/33; = c1a = `$REF`) | none | 23c191c1 |

**Against the prediction** (paper check 329587df, section 1 table): all seven SUMMARY lines equal the predicted
`stop`, `note` and `rows`, and rc 0. Each step's moves are exactly the predicted ones.

**Step a.** rows.tsv f3242ad8 is cmp-equal to c2-a's.
- Notes: commit 1a's 1372, plus 2 admitted against the reference (admit 2134, 2136), plus 2 allowed against 1a
  (`b1/c2r/allow-prev.txt:1`, `:2`), giving note=1376.

**Step b.**
- rows.tsv 11ca1730 is cmp-equal to commit 1a's and to c2-b's.
- tests.rc is 0 for Compiler, Integration, Modules and Portable (part D holds); build warnings are equal.
- Part C's held rows are 699 and 673, as at 1a.
- The four `unclassified.tsv` files each hold exactly the two K rows, cmp-equal to c2-b's.
- classify-ref-k gives 2 NOTEs (admit 2135, 2137). classify-prev-k gives 2 NOTEs 'allowed (b1/c2r/allow-prev.txt:10)'
  and ':11'. These are where c2-b had its two STOPs.
- sdk 10.0.405 (logs/machine-before.txt).

**Step c.**
- The timing test `ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount` passed at its first taking: 20.285 s,
  against commit 1a's 16.008 s (`timing.txt`). No c-35c and no STEPC.txt, so 90a was not invoked. The label map gives
  c -> c.
- The two revised tests are ['Passed'] under unchanged keys.

**Step d.**
- Vector moves: L38389, L38407 and L38451, `classified-divergence|error: SyntaxError` -> `match (divergence no longer
  holds)|<expected>`.
- Probe moves: L198-200 and L203, "Private name is not declared in an enclosing class" -> "Private field '#y'
  (T117: '#x') must be declared in an enclosing class".
- note=159: commit 1a's 145, plus 7 against the reference (admit 2138-2140, 2292-2294, 2297), plus 7 allowed (rows 3-9).
- The 82 snippet rows and 86 b1probe rows equal commit 1a's.
- The INFO lines are 95, as at 1a:
  - 84 MATCH;
  - the 9 recorded B-1 probe moves against the reference, as at 1a;
  - the two 105a probes, each EQUAL to the reference.
- `semantics/scopes/ea0007/0005` is unchanged (paper check reading 2).

**Step e.** In all three subsets, rows.tsv is cmp-equal to commit 1a's and to `$REF`'s. There is no INFO line.

**Gates outside the allow file:**
- WARNINGS new=0 at every step.
- Freeze OK at every step: the 12-08 file is absent-before-the-merge (97a), and the Frontend freeze is OK.
- The watchdog FLAG near-constant peaks were 1664, 2031, 1769, 1727, 1612, 1613 and 1616 MiB. They are recorded
  only, under (xxviii).

## 4. The commit (log lines 36-39)

**Order of the close.** As RB-5a-1a: backup hygiene on the staged records first, then `commit-candidate-v13.sh
b1/c2r 5999dca4... 153e42e8... 0081301c... b1/c2/message-2.txt b1/c2/paths.txt b1/c2/deleted.txt --no-backup`, run
11:42:30Z between runs, with gated none and live empty. The result was rc 0, 'COMMIT-CANDIDATE OK'
(`b1/c2r/commit-candidate.txt` 523e5f39).

**What commit-candidate checked:**
- every step: rc 0, hashes, env (one A3_PREV b1/c1a, one A3_ALLOW sum ee331cb6, commit id 2) and the exit line;
- msgcheck rc 0;
- path guard '12 changed, 12 declared (incl. 2 deleted)';
- greps rc 0;
- 4 frozen blobs OK and the 12-08 file absent-before-the-merge;
- Frontend freeze OK.

**What it wrote:**
- the label map, written before the fast-forward: `b1/c2r/label-map.txt` ec12c563, each step to itself, byte-equal
  to commit 1a's; `label-map.sha256` fffdbc9b;
- the fast-forward 'Updating 153e42e8..5999dca4 Fast-forward';
- bundle `b1/bundle/sjl-15-5.bundle` 4312f80b (497799689 bytes), 'is okay', head 5999dca4.

**State after.** The worktree on sjl-15-5 is at 5999dca4 with status 0 lines. The main checkout is 18345e2b, porcelain 0.

**Cont batch** 2026-12-14T11:42:53Z: 21 files, f3473786 (371), each HASHCHECK OK. They are:
- the label map and its sum file, and the commit-candidate log;
- the seven step hashes.txt and the seven readings;
- the backup message, file list, first staged sums and first hygiene output.

## 5. Departures and slips of this stage

1. **08:18:03Z, a V13CHECK FAIL for lib-v13.sh with reason B1_LIST_SHA256-unset** (actions-v13.log, at 08:18:03Z).
   - The first launch call for c2r-a ran its (xl) pair in a shell where B1_LIST_SHA256 was not exported. The list sum
     was only inside the launch text.
   - The call stopped at `|| exit 1` before the LAUNCH line. launch-v13.sh was neither checked nor run, and nothing
     was launched.
   - It was recorded at once (log line 7, RECORD) and the call was retaken with the variable exported. c2r-a then ran
     at 08:18:31Z.
   - No DEPARTURE line was written: the event had already passed when it was found, and `dep` refuses a backdated line.
   - lib-v13.sh's sum in the FAIL line is its listed e241fd1c. No result depends on it.
   - For the session.
2. **The paper check's header says 'about 08:10-08:40Z'.** The file's mtime is 08:13:13Z and it was listed at
   08:17:35Z. The header time is read as the paper checker's estimate. It was not edited.
3. **No hand sourcing of config-v13.sh** and no by-hand dotnet or node. No background process, loop or poll. No
   wrapper script file and no `.tmp` scratch file: the path lists were held inline in each shell call. Read-only
   copies: none was needed.

## 6. The backup (log lines 40-45)

**Staging.**
- 138 files in `$S/sjl155-backup`: `b1/notes/RB-5-2c-backup/files.txt` 1c5962f4 (130) plus `files-2.txt` 75976c65.
- The staged files' sums are in `staged-sha256.txt` 3178ff2b.
- Hygiene with `--no-push` passed twice: `hygiene-no-push-1.txt` and `-2.txt`, each afdf42a9.

**Message.** `backup-message.txt` 1e4c8baf, with subject 'SJL-15: '. Its last two lines are `trailers.txt` 46abfaae.

**Push.**
- ls-remote before the push gave `d719b1f2`, as expected.
- `backup-v13.sh` pushed rc 0 (`backup-push.txt` f1cb1690). The backup commit is
  `40c1d37b99a3846e56379b6e386caba382a62390` (tree `1051de0c`), with parents `d719b1f2` and `5999dca4`.
- The push `d719b1f2..40c1d37b` was a fast-forward. ls-remote after the push equals the local tip.
- The tree holds 138 files, all under `sjl155-backup/`, each blob equal to `staged-sha256.txt` (bad 0). The raw
  message is cmp-equal to the message file.
- The backed-up copy of this report is 128a2165 (sections 0-5), and the backed-up log is lines 1-40.

**After the push.** The staging folder was removed. The close cont batch 2026-12-14T11:44:48Z (5 files) gave
0f3d4922 (376). It lists:
- `backup-push.txt`, `hygiene-no-push-2.txt`, `staged-sha256.txt` and `files-2.txt`;
- the in-stage running-stages copy `b1/notes/RB-5-2c-running-stages-656d5682.txt`.

That was the only push. sjl-15-5 is not pushed. No PR, no CI.

## 7. Final state (log lines 45-47)

- **Branches:** the worktree is on [sjl-15-5] at `5999dca4`, status 0 lines. main is `18345e2b`, porcelain 0.
  Broiler.VM is `731c0afc`, porcelain 0.
- **Gate and stages:** gated.txt is 'none 2026-12-14T11:41:07Z'. running-stages is 'none 2026-12-14T11:44:56Z'
  (4a22b98e), written after the in-stage state 656d5682 was copied and listed.
- **Processes:** live is empty. No dotnet, node or v13 process is running.
- **Disk:** the build tree, suite and staging are absent. Free space on /home/user is 49118 MiB.
- **Cont list:** 0f3d4922 (376 entries).
- **Backup branch:** `40c1d37b`.
- **actions-v13.log, this stage (L3778-4236):**
  - 375 V13CHECK OK;
  - 1 V13CHECK FAIL, the section 5 item 1 slip;
  - 83 HASHCHECK OK and 0 FAIL;
  - 0 DEPARTURE.
- **Hygiene:** model-family tokens are 0 in this report, note-3 and the readings. The stage log holds such tokens
  only inside the `/tmp/claude-0/...` path and the `claude/busy-lamport-...` branch name, as earlier logs do. No
  e-mail-shaped text anywhere.

## 8. For the session

1. **Record or rule on the 08:18:03Z V13CHECK FAIL** (section 5 item 1). Nothing was run.
2. **Earlier records:**
   - `b1/c2/a` and `b1/c2/b` (the first taking) stay as records, unedited.
   - `b1/c2/allow-prev.txt` 748a710d stays as written.
3. **The next stage's first cont batch and backup should list** this report and `b1/notes/RB-5-2c-actions.log` as
   they finally stand. The backup 40c1d37b carries the report's sections 0-5 and log lines 1-40.
4. **Next by plan:** RB-5-3 (97a: main merged after commit 2, then R1). The previous commit's records for any later
   step are `b1/c2r`: `commit-id.txt` a7918f7c, and `label-map.txt` ec12c563 listed at 11:42:53Z.
5. **Commit 2's checks left** (compile 4, development 1) were not spent.

## 9. Review fixer corrections (2026-12-14T11:52:35Z, appended; sections 0-8 unchanged)

Three reviews (moves-and-allow, gate-procedure, records-and-hygiene) gave five nits and nothing blocking or
should-fix. Each was checked against the files. The corrections are log lines 50-56.

1. **Section 5 item 2 (paper check time) is not a slip.** The header window 'about 08:10-08:40Z' contains the
   file's mtime 08:13:13Z. The file was written by 08:13:13Z, before the stage started (08:14:55Z), and was listed
   at 08:17:35Z, before c2r-a (08:18:31Z), as (xlv) SI-2 requires. Its step-c rows predict the rule ('as at 1a
   under 90a'), not c2r-c's 20.285 s result. The file stays as written.
2. **Log line 3's '(xl) lib, lib, lib+check-step-v13.py'** names four checks. actions-v13.log L3787-3789 holds
   three: lib, lib, check-step. The second lib serves both 'lib twice' for clean-env and the (xl) pair. Rules met.
3. **Section 6's heading** reads 'The backup (log lines 40-44)'. Line 45 is the final cleanup (section 7).
4. **Log line 48** was already superseded by line 49; both are superseded by log line 56 (final sums).
5. **The paper check's writing time** (moves-and-allow nit): by 08:13:13Z, recorded here; no change to the file.

**For the session (drafted, not done).**
- **SI-1.** The next stage's first cont batch lists this report and `b1/notes/RB-5-2c-actions.log` at the sums
  given in log line 56 and carries them in its backup. This fixer made no v13 call, no listing, no S-7 rewrite
  (nothing ran on the machine) and no push.
- **SI-2.** Item 1 of section 8 (the 08:18:03Z V13CHECK FAIL) stays for the session's ruling.

No stop arose, so no owner question was drafted; NEXT_Q stays Q-155-74.
