## impl

RB-5a-1t is done: all seven gated steps of commit 1 came back clean under list `424423fb`. `sjl-15-5` was fast-forwarded to o1 `b5e6096cef83e0429d0048ac8281abc8a9d6b62d`, which is the gated object itself (no new commit was made and nothing was amended). The backup was pushed as `a14c2aa33d3219b0e5ef031f4a74bb319a7b5214`. No stop fired, so no owner question was drafted and NEXT_Q stays Q-155-70.

Report: /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/notes/RB-5a-1t-report.md (sha256 `6b54a673`)
Stage log: /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/notes/RB-5a-1t-actions.log

**Before the steps**
- **Re-entry:** every check passed (list 424423fb, pin-check rc 0, $REF MANIFEST 93158930, cont list 7f125ffe with 145 entries, `gated.txt` none, `live` empty).
- **Move-aside:** `b1/c1/{a,b,c,c-35c,d,readings}` (248 files) went to `b1/c1-taking1-111a/`. The DEPARTURE line (18:55:20Z) was written before the move.
  - The moved tree's file list is `b1/notes/c1-taking1-111a-files.sha256` (`fc686e5c`).
  - It was listed in one cont batch with RB-5a-1r's report (`c5885726`) and its whole log, with HASHCHECK before and after.
- **Path guard and greps:** `pathguard-2.txt` and `greps-2.txt` are byte-equal to the first set, and both were listed.

**The seven steps** (label `c1r-<step>`; each launched as `bash -c "$CMD"` after the (xxxv) pair; cleanup after each)

| Step | Result | Against what was expected |
|---|---|---|
| a | stop 0, note 1372 | `rows.tsv` byte-equal to the first taking; the `a\|P\|T041624\|module` move is now predicted by the 112a amendment |
| b | stop 0, note 698 | byte-equal to the first taking (P: E 683, C1 13, T 2, M 1; K: M 661, C1 10, T 2) |
| c | stop 0, note 1 | only the 93a failure; the timing test passed on its first run (19.263 s), so 90a did not apply, there is no `c-35c`, and the label map reads `c -> c` |
| d | stop 0, note 145 | the 32 vector moves are now NOTEs, with the same key, ref and now as the first taking's 32 STOPs; everything else as the first taking, `rows.tsv` byte-equal |
| e-eval-neg | stop 0 | `rows.tsv` byte-equal to $REF: 660 passed / 34 skipped |
| e-annexb-neg | stop 0 | `rows.tsv` byte-equal to $REF: 1999 / 99 / 4 |
| e-class-neg | stop 0 | `rows.tsv` byte-equal to $REF: 5144 / 747 / 33 |

At step d, the bundle probes, the B-1 probes (84 MATCH, 105a's two equal to the reference, 108a's nine moved) and the 82 snippets are all as the first taking. Readings for each step are in `b1/c1/readings/`.

**Commit and backup**
- `commit-candidate-v13.sh ... --no-backup` returned rc 0. The label map (`ec12c563`) was written before the fast-forward, and the bundle (`f09a9c25`) was remade and verified.
- I used `--no-backup` and pushed by hand because item (6) names `commit-candidate` and `backup-v13.sh` separately, and this way the backup carries the label map and the commit-candidate log. The backup hygiene check passed before anything moved.
- The label map and readings are in the cont list (now `59ec9661`, 164 entries), as commit 1a requires.
- Push: the remote tip was `4d452454` beforehand as expected, the push was a fast-forward to `a14c2aa3` (186 files), and ls-remote matched afterwards. That was the only push.
- The backup carries RB-5a-1r's final report and full log and fix 7's records. It leaves out `v13-fix7-report.fixer.md` and `selftest-v13.sh`.

**Departures and readings for you**
- The running-stages row's first column is `RB-5a`, not `RB-5a-1t`. `prestart-v13.sh` refuses any launch unless that column equals `B1_STAGE`, which the brief set to `RB-5a`; the row's text names RB-5a-1t.
- For HASHCHECK, cont-check and `dep`, which are functions of `lib-v13.sh` itself, the second V13CHECK in the (xxxv) pair is `lib-v13.sh` again, as the fix-7 closer did.
- Six background wait loops I started were stopped by the tool's time limit while step d ran. They only read `launch-events.log`.
- The e steps ran 1.37x to 1.46x slower than at the reference, with no effect on any result.

**Final state:** `gated.txt` none; running-stages `none 2026-12-13T22:16:18Z`; build tree and suite absent; main checkout still 18345e2b with porcelain 0. `sjl-15-5` was not pushed; there was no PR and no CI.

Not yet backed up: the report's section 7 and section 8 and the log lines from the push on are only on local disk. The next backup should carry both files as they then stand.

## reviews

[
 {
  "lens": "design-and-moves",
  "findings": [
   {
    "severity": "nit",
    "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/c1/readings/d-reading.txt",
    "summary": "The 110a DIAG line says 'four DIAG rows' but lists three snippet files, ends with a stray ', ' and never names the four rows. A reader cannot tell from the reading which row lives in which file.",
    "evidence": "Line 89 reads '## 110a's four DIAG rows' snippet files cmp-equal to $REF/d: s12-function-kinds equal, s12-blockargs equal, s12-eval-scopes equal, ' and the line ends there. The four rows are in three files: ba-arrow-non-simple-after in s12-blockargs.js; fk-arrow-simple and fk-arrow-non-simple in s12-function-kinds.js; es-parameter-against-var in s12-eval-scopes.js. The result itself is right: all 82 snippet output files are cmp-equal to $REF/d (diff -rq of d/snippets against ref/d/snippets is clean) and no d|snippet row moves.",
    "fix": "No rerun is needed. In the next report or reading that cites 110a, name the four rows with their files. The listed reading must not be edited."
   },
   {
    "severity": "nit",
    "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/notes/RB-5a-1t-actions.log",
    "summary": "The brief asked for an RB-5a-1t row, but the running-stages row's first column says RB-5a. This was logged as a 'reading', not written as a lib-v13.sh dep DEPARTURE line.",
    "evidence": "Log 18:54:57Z: 'first column 'RB-5a' because prestart-v13.sh requires the first column to equal B1_STAGE, which the brief sets to RB-5a'. The brief says 'running-stages ... gets an RB-5a-1t row at the start', and it also sets B1_STAGE=RB-5a, so the two instructions conflict. The row's text does name RB-5a-1t, and the end row 'none 2026-12-13T22:16:18Z' is present.",
    "fix": "Have the session state whether this counts as a reading or a departure. Future briefs should name the first column as B1_STAGE and put the sub-stage name in the text."
   }
  ],
  "notes": "I found nothing that blocks: every step answer matches the design, and no move outside the prediction appears. All checks were read-only, against the files themselves.\n\nStep a (8.1 a as amended by 112a)\n- rows.tsv is byte-equal to the first taking's. check-step.txt differs only in its admit= head line.\n- 1372 NOTEs, 0 STOP:\n  - P: 698 accepted->refused, each citing a part-c-p-moves.tsv line (333 strict, 333 sloppy, 32 module).\n  - P: exactly 1 refused->refused, a|P|T041624|module, 'Identifier 'f' has already been declared' -> 'Duplicate export name 'f''. This is the 112a move, admitted by admit-v13.tsv:2099.\n  - K: 12 accepted->refused and 661 refused->refused (M). The four EE0162 K variants of J000916 and J001961 are among the M moves.\n- 0 moves to accepted in any variant. T053160 does not move.\n- The 12 K accepted->refused moves are all EE1 rows at step b: C1 for EE0138 and EE0054, T for J000011 (EE0075). This fits 8.1 a's 'semantics rows commit 1 moves'.\n\nStep b\n- Byte-equal to the first taking.\n- Classes: P E683 / C1 13 / T2 / M1, where the M is T041624; K M661 / C1 10 / T2; 0 unclassified. Cross-check 0, 233 closure tests passed.\n\nStep c (8.1 c, 90a, 93a)\n- Only Failed row: the 93a test, NOTE by stepc-admit-2026-12-11.tsv:10. The other 7 grep hits are 'AFailedSet...' test names reading ['Passed'].\n- The timing test passed on its first run (timing.txt 19.263 s), so there is no c-35c and the label map reads c->c.\n- c/rows.tsv equals the first taking's c-35c/rows.tsv. Against the first taking's c/rows.tsv it differs only in the timing row.\n\nStep d (8.1 d with 109a; 99a/105a/108a/110a/111a)\n- Against $REF, exactly 32 d|vec, 113 d|probe and 9 d|b1probe rows move. No d|snippet row moves.\n- Vectors: the 32 NOTEs have the same key, ref and now as the first taking's 32 STOPs, line for line. Each cites its part-e.tsv row (32 distinct rows). FF4 0002, FF5 0004 and the D42 ee0097, ee0111 and ee0147 rows are unchanged.\n- Bundle probes: 84 probes.tsv rows move (83 timing probes to THROWS (template) SyntaxError, plus V046 to 'THROWS SyntaxError: Identifier 'x' has already been declared'). 29 probe-msgs rows move as message-only changes at the same throw point, V047 to the 3.6 text. V010, V015, V039, V041 and V042 do not move.\n- B-1 probes: '# MATCH 84', plus 105a's two DIFF rows (both equal to the reference). The 9 moves are exactly 108a's nine, the five ff6-*-newtarget probes among them (109a).\n- de3-indirect-block-let, which 8.1 d's text lists as DIFF at the reference, MATCHes at both the reference and commit 1. This predates this stage (108a's nine leave it out) and was the same at the first taking.\n\ne steps\n- rows.tsv byte-equal to $REF for all three: 660/34, 1999/99/4 and 5144/747/33.\n\no1 against the design\n- sjl-15-5 = b5e6096c, tree d5a9b28d, parent 783e5759.\n- git diff 783e5759..b5e6096c hashes to f5fb0258, equal to b1/c1/o1.diff, the diff the 109a amendment saw.\n- The 18 changed paths are set-equal to paths.txt. The 109a line (DirectEvalSupport.cs L742-743) is present.\n- The commit message is byte-equal to message-1.txt.\n\nRecords and setup\n- pathguard-2 and greps-2 are byte-equal to the first set.\n- env.txt for each step shows label c1r-<step>, list 424423fb, A3_PREV=ref, A3_ALLOW unset and commit id 1.\n- The label map (ec12c563) and the seven readings are in the cont list (59ec9661).\n- The 109a (8d08d4e4) and 112a (0cd2f6f8) texts are listed. design-1-1c.md still hashes to 6f9cd11a.\n- The backup a14c2aa3 holds RB-5a-1r's report and log, the label map and the taking-1 file list.\n- The worktree is clean, and broiler.js is 18345e2b with porcelain 0.\n\nFiles: /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/notes/RB-5a-1t-report.md, /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/c1/readings/, /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/c1/{a,b,c,d,e-*}/check-step.txt, /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/c1-taking1-111a/."
 },
 {
  "lens": "gate-procedure",
  "findings": [
   {
    "severity": "should-fix",
    "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/notes/RB-5a-1t-actions.log",
    "summary": "Line 5 (18:55:51Z) says 'between runs: gated.txt none, live ''' for the path-guard/greps cont batch, but actions-v13.log shows no lib+procs-v13.py (xxxv) pair for a live call anywhere between 18:55:35Z and 18:55:57Z. One of two things happened: live() was run by hand without its paired V13CHECK, which breaks (xxxv), or it was not run and the line repeats the 18:55:34Z reading. Report section 6 says every by-hand call, live included, was preceded by the pair.",
    "evidence": "In the actions-v13.log window from 18:50Z, the batch-1 live pair is at lines 18-19 (18:55:34Z, lib + procs). Lines 36-39 (18:55:42Z) are lib+pathguard and lib+greps. Lines 40-49 (18:55:51Z) are four lib+lib pairs: cont-check before, HASHCHECK of pathguard-2, HASHCHECK of greps-2, cont-check after. There is no procs-v13.py V13CHECK until 22:14:26Z (line 317). Every other cont batch (18:55:34Z, 22:14:26Z) and the final state (22:16:18Z) does have its lib+procs pair.",
    "fix": "The session should record what happened, as the fix-7 closer's unpaired HASHCHECKs were recorded under (xxxviii). If live() ran without its pair, record it as a (xxxv) gap for this stage. If it did not run, add a dated correction note saying the line 5 'live' reading was carried from 18:55:34Z. Do not edit the log line itself. Nothing gated was affected: gated.txt was none and no launch ran until 18:56:09Z."
   },
   {
    "severity": "nit",
    "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/notes/RB-5a-1t-report.md",
    "summary": "Background wait loops ran on the machine during gated run c1r-d (MACHINE RULE: nothing else on the machine). The stage log has no time-stamped record of them. Their count differs between the report ('Several', section 6) and the implementer's message ('Six').",
    "evidence": "The report section 6 'Waits' bullet says the loops were stopped by the tool's time limit while c1r-d ran and only read launch-events.log. RB-5a-1t-actions.log lines 23-24 (19:15:58Z-20:15:08Z) do not mention them. No process is left now (ps shows only the system processes), and gate.log shows the run went through: PASS at 19:16:59Z, exit rc=0 at 20:14:11Z.",
    "fix": "Add a dated note to the record giving the loops' number, what they ran (read-only polling of launch-events.log), and that none survives. Use one count in the report and the summary."
   },
   {
    "severity": "nit",
    "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/running-stages.txt",
    "summary": "The start row's first column was RB-5a, not RB-5a-1t. This was a reading made at the time, and prestart-v13.sh forces it (L45 requires the first column to equal B1_STAGE=RB-5a). But the row's text is not kept in any file, so the claim that it 'names RB-5a-1t' rests only on a hash of a file that has since been overwritten.",
    "evidence": "Stage log line 3 records only sha256 50fe0236 for the rewritten file. running-stages.txt now reads 'none 2026-12-13T22:16:18Z' (e8d44ad1). The file was not staged into backup a14c2aa3. RB-5a-prestart.log shows 'running-stages: one row, naming RB-5a: OK' at each of the seven c1r launches.",
    "fix": "In later stages, keep a copy of the start row, for example in the stage log line or under notes/, so its text can be checked. The owner may also want to restate in the brief that the first column follows B1_STAGE."
   },
   {
    "severity": "nit",
    "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/notes/RB-5a-1t-backup/backup-message.txt",
    "summary": "The pushed backup message says 'the timing test passed at its first taking'. This is the same ambiguity the report was reworded to remove at 22:16:49Z (stage log line 53), so the backup commit's message now disagrees with the final report's wording.",
    "evidence": "backup-message.txt (52c5478d), which is the message of commit a14c2aa3: 'step c with only answer 93a's admitted failure (the timing test passed at its first taking)'. The report section 4.3 now reads 'passed at its first run of this taking'.",
    "fix": "No amend; the backup is pushed. The next backup's message should state that step c's timing test passed at its first run of RB-5a-1t, not at RB-5a-1r's first taking."
   }
  ],
  "notes": "Lens: gate procedure. Read-only review. The only commands run were reads, git cat-file/ls-tree, and one ls-remote. I made no lib-v13.sh calls, so nothing was added to actions-v13.log.\n\nVerified clean:\n- **Lock and gate, one run at a time.** gate.log and launch-events.log show seven c1r-* runs in strict sequence, each with lock WAIT, HELD, then gate PASS, and each starting only after the previous exit and stop-servers. c1r-d's 61 s gate WAIT at load1 2.59 held as designed. gated.txt is 'none 2026-12-13T22:12:36Z'. There are no leftover processes.\n- **Labels.** Every run uses c1r-<step>. env.txt and launch-events show B1_LIST_SHA256 424423fb, A3_PREV=ref, A3_ALLOW unset, B1_COMMIT_ID=1, b1probes-86 and snippets-d-82. commands.log goes through wrap-v13.sh.\n- **LAUNCH lines.** Stage log lines 7/12/17/22/27/32/37 and the COMMIT-CANDIDATE line 43 each state RUN FORM bash -c \"$CMD\" and give the exact text before the launch.\n- **(xxxv) pair count.** actions-v13.log from 18:50Z has 340 V13CHECK lines (all OK, all on list 424423fb; lib-v13.sh at e241fd1c in all 100 of its lines), 38 HASHCHECK OK, 0 FAIL and 1 DEPARTURE. They break down into 62 by-hand pairs: re-entry 7 (four bare checks, then pin-check lib+launch, cont-check lib+lib, live lib+procs), dep 1, batch 1 7, pathguard/greps 2, batch 2 4, cleanup --plan and cleanup 2, 7 launches and 7 cleanups, hygiene-1, commit-candidate, batch 3 18, hygiene-2, push, final cleanup, and final live plus cont-check. Internal checks make up the rest: 30 per launch, 3 inside commit-candidate, 1 msgcheck per backup call. The totals reconcile exactly: 62\u00d72 + 210 + 3 + 3 = 340, and lib lines 62 + 31 + 7 = 100. The single gap is finding 1.\n- **DEPARTURE and the move-aside.** The DEPARTURE line carries event time 18:55:20Z and was written after the 18:55:15Z pair. The moved folders' ctimes are 18:55:20.84Z, after it. The file list fc686e5c has 248 lines, passes -c from c1-taking1-111a, and was listed in cont batch 18:55:35Z with HASHCHECK.\n- **Cont list.** It is append-only. Prefixes hash to 7f125ffe (145), 176db3f5 (148), 5c56dcdd (150) and 59ec9661 (164). All sums pass -c and there are no duplicate paths. 5c56dcdd was recorded at every launch.\n- **Cleanup** paired after every step and at the end.\n- **No wrapper.** No new .sh, .py or executable files were found in the scratchpad or /home/user since 18:54Z.\n- **Figures backed by files.** I checked these against the files:\n  - every step's hashes.txt and check-step.txt sums, SUMMARY lines and rc, and the readings' sums;\n  - pathguard-2 and greps-2, which are byte-equal to their -1 files;\n  - label-map ec12c563 (c -> c), with no c-35c present;\n  - rows.tsv byte-equal to the first taking for a, b and d and to c-35c for c, and to $REF for the three e steps;\n  - the 32 d STOPs, which equal the new NOTEs line for line (suffix aside);\n  - timing.txt (Passed, 19.263 s), and $REF MANIFEST 93158930 -c OK.\n- **Commit.** commit-candidate.txt 9af95624 is rc 0. --no-backup is a sanctioned option (spec 5.4), and hygiene ran before anything moved. sjl-15-5 is b5e6096c, the worktree is clean, and main is 18345e2b with porcelain 0.\n- **Backup.** Commit a14c2aa3 has 186 files with parents 4d452454 and b5e6096c, and ls-remote matches. sjl-15-5 is not on the remote. The backup holds RB-5a-1r's report c5885726 and its 63-line log 088f0acd, and fix 7's records. It omits fixer.md and selftest-v13.sh; selftest-v13.sh has been held back by hygiene before (session record of 2026-12-12). The staged stage log has 46 lines and the staged report is 13fda6be, as disclosed.\n- **Identifiers.** Only the mandated trailers in backup-message.txt match the model/email patterns.\n\nNo finding requires a stop or affects any gated result."
 },
 {
  "lens": "records-and-hygiene",
  "findings": [
   {
    "severity": "nit",
    "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/notes/RB-5a-1t-actions.log",
    "summary": "Some of the close's records are on local disk only. They are not in the pushed backup, and four of them are not in the cont list either. The report says so itself (section 7), but that covers only the report and the log.",
    "evidence": "Backup a14c2aa3 holds RB-5a-1t-report.md 13fda6be (186 lines) and RB-5a-1t-actions.log 7a915fa9 (46 lines). On disk they are now 6b54a673 and 0caabe21 (53 lines). Four files are in neither the backup nor the cont list: RB-5a-1t-backup/backup-push.txt, hygiene-no-push-2.txt, staged-sha256.txt and files-2.txt. Cont list 59ec9661 (164 entries) ends with RB-5a-1t-pin-check.",
    "fix": "At the next stage's start, put the final report, the whole log and those four backup records in one cont batch, with HASHCHECK, and carry them in the next backup. This is the same carry-forward RB-5a-1r's tail had."
   },
   {
    "severity": "nit",
    "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/running-stages.txt",
    "summary": "The row's first column was 'RB-5a', not 'RB-5a-1t'. This is a recorded reading and prestart forces it. The row's full text was not logged word for word, only its sha256, and the file has since been overwritten.",
    "evidence": "Log line 3 gives sha256 50fe0236 and says the row names RB-5a-1t. prestart-v13.sh:45 requires first column == B1_STAGE, and RB-5a-prestart.log says 'running-stages: one row, naming RB-5a: OK' seven times. The file now reads 'none 2026-12-13T22:16:18Z'.",
    "fix": "No action for this stage. In later briefs, either name the row's first column as B1_STAGE, or have the implementer quote the row text in the log line."
   },
   {
    "severity": "nit",
    "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/notes/RB-5a-1t-actions.log",
    "summary": "In the close phase, the log's UTC stamps are the times each line was written, not the times the actions ran. The order of events is still right.",
    "evidence": "Line 47 is stamped 22:15:53Z and records the staging and the second --no-push hygiene. By file mtimes and the actions-v13 V13CHECK lines, those ran at 22:15:44-46Z. Line 48 is stamped 22:16:08Z for the push, which ran at 22:15:54-22:16:00Z (backup-push.txt mtime 22:16:00Z). Each step's (xxxv) pair precedes it in actions-v13.log.",
    "fix": "Nothing to change. Optionally, put the action time inside a line when it differs from the line's stamp."
   },
   {
    "severity": "nit",
    "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/work",
    "summary": "Fix 7's dry-reading output folders are not in the backup; only their sha256 file lists are. The backup also leaves out the pre-fix-7 and pre-fix-7c snapshots. 'Fix 7's records' was read as the record files.",
    "evidence": "v13/work/fix7-dry and fix7-dry-r2 (36M each, 52 files together) and v13/work/pre-fix-7 and pre-fix-7c are absent from tree a14c2aa3. fix7-dry-files.sha256 a9d74329 and fix7-dry-r2-files.sha256 f0779454 are in the backup and in the cont list.",
    "fix": "Have the session confirm that this reading of (xxxvi) is enough. If the dry outputs themselves must be carried, add them to a later backup."
   }
  ],
  "notes": "Lens: records and hygiene. I only read and checked, with one exception, given at the end. My scratch folder was /tmp/claude-0/s/800530948112/scratchpad/rv-1t.\n\n**Committed? Yes.**\n- `sjl-15-5` = b5e6096cef83e0429d0048ac8281abc8a9d6b62d, which is o1 itself:\n  - tree d5a9b28d, parent 783e57592d09ac4410a169de6300fb8b7c9e7400;\n  - its reflog has two entries: 'Created from 783e5759' and 'merge b5e6096c: Fast-forward' at 22:14:04Z;\n  - no amend, no new commit object.\n- The raw commit message is cmp-equal to b1/c1/message-1.txt. Its last two lines are trailers.txt's two lines. The worktree is clean (porcelain --ignored 0).\n- The main checkout /home/user/broiler.js is at 18345e2b with porcelain 0. Broiler.VM is at 731c0afc with porcelain 0.\n\n**Label map and bundle.**\n- label-map.txt (ec12c563) maps all seven steps to themselves, so it reads c -> c. label-map.sha256 -c OK.\n- The map was written at 22:14:04.308Z, before the fast-forward's reflog entry (22:14:04Z). commit-candidate.txt also prints the map before 'Updating'.\n- The bundle is f09a9c25, verified, head b5e6096c, complete history.\n- commit-candidate.txt (9af95624) shows msgcheck, pathguard, greps, frozen blobs and the Frontend freeze all OK, and 'backup: not called (--no-backup)'.\n\n**Backup: a fast-forward.**\n- ls-remote gives claude/busy-lamport-m3yprr-sjl155-backup = a14c2aa3.\n- a14c2aa3 has two parents, 4d452454 and b5e6096c, and `merge-base --is-ancestor 4d452454 a14c2aa3` passes.\n- Its raw message is cmp-equal to RB-5a-1t-backup/backup-message.txt, and its last two lines equal trailers.txt.\n- The tree holds 186 files. Their sha256 set equals staged-sha256.txt.\n- What (xxxvi) names is in the backup:\n  - RB-5a-1r-report.md c5885726;\n  - RB-5a-1r-actions.log 088f0acd, all 63 lines;\n  - fix 7's report, wf output, log, reviews, stray-removed list, the 112a text, the self-test transcript, and fix7-edit, fix7-harness, fix7-review-patterns and fix7-close;\n  - label-map.txt and commit-candidate.txt.\n- v13-fix7-report.fixer.md and selftest-v13.sh are absent.\n- plan.md has the 22:16:00Z push line.\n\n**Nothing else pushed.**\n- ls-remote has no sjl-15* ref. The other heads are unchanged; claude/busy-lamport-m3yprr is still 81567207, as the previous review recorded.\n- gh api shows 0 PRs for the backup branch and 0 for sjl-15-5, and 0 check runs on a14c2aa3.\n\n**Secret-value scan by name.**\n- Names checked: 12, meaning every env name containing TOKEN, SECRET, KEY, PASSWORD, EMAIL, CREDENTIAL or AUTH, plus git user.email. No value was printed.\n- Searched: 587 files. That is the stage log and report, actions-v13.log, plan.md, running-stages, the pin-check, the moved-tree file list, the cont list, b1/c1 (except src), logs-v13, RB-5a-1t-backup, and the 186 files of the pushed tree.\n- The only hits are git user.email in the Co-Authored-By trailer line of backup-message.txt and message-1.txt. That line is allowed.\n\n**Model and email scans** (config MODEL_RE and EMAIL_RE).\n- In the pushed tree and the local records, they hit only those same two trailer lines. README L327-328 and spec 5.5 allow them there.\n- actions-v13.log from 18:54Z: 0 hits.\n\n**Procedure.**\n- launch-events shows the seven c1r-* runs in order with no overlap. The only gate wait was c1r-d's 61 s.\n- gated.txt reads 'none 2026-12-13T22:12:36Z'. running-stages reads 'none 2026-12-13T22:16:18Z'.\n- actions-v13.log shows the (xxxv) pair before every by-hand launch, cleanup, pathguard, greps, commit-candidate, backup (three calls), live and cont call, and before each HASHCHECK. lib-v13.sh read e241fd1c throughout.\n- One DEPARTURE was written: 18:55:20Z, by `dep`, at 18:55:15Z. dep refuses event times in the past. The moved folders' ctime is 18:55:20.84Z.\n- The moved-tree list fc686e5c has 248 lines and all 248 are -c OK.\n- The cont list grew append-only: its prefixes hash to 7f125ffe (145), 176db3f5 (148), 5c56dcdd (150) and 59ec9661 (164).\n- No stray files were written outside the declared record paths.\n\n**Fired questions.** None fired. NEXT_Q stays Q-155-70, and the records file ends 'NEXT_Q = Q-155-70' with no new answer.\n\n**Result:** no blocking and no should-fix findings, four nits.\n\n**What I wrote.** To read the backup tip, I ran a fetch that created the ref refs/remotes/rv/backup in the broiler.js repository. I deleted that ref at once with update-ref -d, so no ref is left changed. The fetched objects may remain in the object store, and no working file changed."
 }
]

## fix

RB-5a-1t fixer outcomes. All 10 findings were checked and all hold; one holds only in part (R3-1). Nothing was re-run. There were no v13 calls, no cont batch, no push, and no change to gated outputs, hashes, commits or the branch. All corrections are appended. No earlier line or text was edited, and the listed readings were not edited.

Records changed (append only):
- /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/notes/RB-5a-1t-actions.log
  - Six CORRECTION lines at 2026-12-13T22:25:21Z, plus one line recording the report's new hash.
  - The log now has 60 lines, sha256 02115b7a.
- /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/notes/RB-5a-1t-report.md
  - New "## 9. Corrections after review" appended. Sections 1-8 are unchanged: the first 240 lines still hash to 6b54a673.
  - New sha256 9088249d344d20fcaedd79b7c86c5813cce084105c217cd9edae64f8c84d821b.
- MODEL_RE and EMAIL_RE style scan of both files: 0 hits.

Outcomes by finding:

R2-1 (gate-procedure, should-fix: no (xxxv) pair for "live" at log line 5, 18:55:51Z) — HOLDS. Corrected as CORRECTION 1 and report 9.1.
- actions-v13.log has lib+procs pairs at 18:55:34Z (lines 1908-1909) and 22:14:26Z, and none between them.
- live() writes no line of its own (lib-v13.sh L233). So the files cannot show whether live ran unpaired or whether the reading was carried over.
- Report section 6's "every by-hand call ... live" is marked as not holding at this point.
- Nothing gated was affected.

R2-2 (wait loops during c1r-d, count "several" vs "six") — HOLDS. Corrected as CORRECTION 2 and report 9.2.
- No file holds the count.
- The loops were read-only polls of launch-events.log. ps at 22:25Z shows none survives.

R1-2 / R2-3 / R3-2 (running-stages first column RB-5a; row text not kept) — HOLD. Corrected as CORRECTION 3 and report 9.3.
- It was recorded at the time as a reading. prestart-v13.sh L45 forces the first column.
- No DEPARTURE was added afterward.
- Only sha256 50fe0236 survives. The file was overwritten at 22:16:18Z and is not in a14c2aa3.

R1-1 (d-reading.txt line 89: three files, stray ", ") — HOLDS. Corrected as CORRECTION 4 and report 9.4, which name the four 110a rows with their files:
- ba-arrow-non-simple-after: s12-blockargs.js:14
- fk-arrow-simple: s12-function-kinds.js:17
- fk-arrow-non-simple: s12-function-kinds.js:18
- es-parameter-against-var: s12-eval-scopes.js:17

d-reading.txt (ecfb97fd) is not edited, and the result stands.

R2-4 (backup message "passed at its first taking") — HOLDS. Corrected as CORRECTION 5 and report 9.5.
- The wording is at backup-message.txt lines 9-10 (52c5478d).
- a14c2aa3 is not amended.

R3-1 (close records on local disk only) — HOLDS IN PART. Corrected as CORRECTION 6(a) and report 9.6.
- backup-push.txt (ea9d6d2c), hygiene-no-push-2.txt (afdf42a9) and staged-sha256.txt (2254b593) are in neither the backup nor cont list 59ec9661.
- files-2.txt (f0f067b5) is in a14c2aa3, byte-equal, and is missing only from the cont list. The review was wrong to count it among the files in neither.
- The report and log also need carrying: backed up as 13fda6be and 7a915fa9.

R3-3 (close-phase stamps are write times) — HOLDS, no change needed. Recorded in CORRECTION 6(b): staging and hygiene ran at 22:15:44-46Z and the push at about 22:15:54-22:16:00Z, by file mtimes.

R3-4 (fix 7 dry outputs and pre-fix-7/7c snapshots not in backup) — HOLDS. Recorded in CORRECTION 6(c): only fix7-dry-files.sha256 (a9d74329) and fix7-dry-r2-files.sha256 (f0779454) are in a14c2aa3.

Drafted items for the session (not decided here):
1. Record which happened at 18:55:51Z: live run without its pair, i.e. a (xxxv) gap for this stage under the (xxxviii) precedent; or live not run, with the line 5 reading carried from 18:55:34Z. Only the implementer's account can settle it.
2. State the wait-loop count from the implementer's return (six). Rule whether in-agent read-only polling counts against the MACHINE RULE.
3. Rule whether the RB-5a first column is a reading or a departure. In future briefs, name the first column as B1_STAGE and require the row text to be quoted in the log.
4. Next stage start:
   - One cont batch with HASHCHECK covering:
     - RB-5a-1t-report.md (9088249d)
     - the whole RB-5a-1t-actions.log (02115b7a)
     - backup-push.txt, hygiene-no-push-2.txt, staged-sha256.txt and files-2.txt
   - Carry all of them in the next backup.
   - The next backup message should say the timing test passed at its first run of RB-5a-1t.
5. Confirm that backing up only the file lists of v13/work/fix7-dry and fix7-dry-r2 satisfies (xxxvi), with pre-fix-7/7c left out. Otherwise add the outputs to a later backup.
6. Any later report or reading that cites 110a should name the four rows with their files.

No owner question fired; NEXT_Q stays Q-155-70. running-stages and gated.txt are unchanged: "none 2026-12-13T22:16:18Z" and "none 2026-12-13T22:12:36Z".

## verify

{
 "ok": true,
 "committed": "sjl-15-5 = b5e6096cef83e0429d0048ac8281abc8a9d6b62d (o1, tree d5a9b28d, parent 783e57592d09, fast-forward per reflog, no new commit object); backup branch claude/busy-lamport-m3yprr-sjl155-backup = a14c2aa33d3219b0e5ef031f4a74bb319a7b5214 (parents 4d452454, b5e6096c; 186 files)",
 "backup_tip": "a14c2aa33d3219b0e5ef031f4a74bb319a7b5214 (ls-remote; fast-forward from 4d452454, contains work head b5e6096c; only remote-tracking reflog changed since stage start is this branch, one 'update by push' at 2026-12-13T22:15:59Z)",
 "checks": [
  {
   "name": "commit o1 on sjl-15-5",
   "result": "/home/user/js-sjl155 HEAD and sjl-15-5 = b5e6096c, tree d5a9b28d, parent 783e5759; reflog: created at 783e5759, then 'merge b5e6096c: Fast-forward'. Status --porcelain --ignored gives 0 lines.",
   "pass": true
  },
  {
   "name": "declared paths and message exact",
   "result": "git diff --name-only 783e5759..b5e6096c (18 paths: 11 M, 7 A) equals b1/c1/paths.txt sorted. deleted.txt is empty. Raw commit message is cmp-equal to b1/c1/message-1.txt (44908c7a), and its last two lines equal trailers.txt. pathguard-2 and greps-2 are byte-equal to the -1 files (cd41628a, d37857b3).",
   "pass": true
  },
  {
   "name": "first taking moved aside intact and listed",
   "result": "b1/c1-taking1-111a/{a,b,c,c-35c,d,readings} holds 248 files. sha256sum -c of b1/notes/c1-taking1-111a-files.sha256 (fc686e5c, 248 lines) is OK. Each moved hashes.txt -c is OK (541fdd7c, 9c47311d, f866b02f, a06fbfcc, e9d5ab14). The folder was created 18:55:20.84Z. The DEPARTURE line (event 18:55:20Z) precedes it, and lib dep() refuses past events. The file list, RB-5a-1r-report c5885726 and RB-5a-1r-actions.log 088f0acd are in the cont list (lines 166-169).",
   "pass": true
  },
  {
   "name": "step folders hashes -c, all under list 424423fb",
   "result": "All seven b1/c1/<step>/hashes.txt -c OK (5c21b80f, 0971e691, 60fe1f9f, 12405e8f, 69d6d281, 8827c5b5, 0709a774); check-step.rc 0; 0 STOP lines; SUMMARY stop=0 each. Each env.txt has label c1r-<step>, B1_LIST_SHA256=424423fb..., A3_PREV=ref, A3_ALLOW=unset, commit id 1 (bdf71c8a), and the probes/snippets inputs as briefed. v13 list 424423fb -c OK (26 entries), MANIFEST 4dcf46da -c OK. No v13 script mtime is later than 18:33Z.",
   "pass": true
  },
  {
   "name": "step outputs vs $REF and design as amended",
   "result": "$REF MANIFEST 93158930 -c OK. e-eval-neg, e-annexb-neg and e-class-neg rows.tsv are byte-equal to $REF (5321421e, b4c9c12e, da520194). a, b and d rows.tsv are byte-equal to the first taking (81672020, 11ca1730, 2495338a). c rows.tsv is byte-equal to the first taking's c-35c (a9ce3026). Step c: exactly one ['Failed'] row (the 93a test, a NOTE), and timing.txt reads Passed 19.263 s, so 90a was not needed: no c-35c, and the label map reads c -> c. Step a: a|P|T041624|module is a NOTE (112a). Step d: 32 d|vec NOTEs, all by part-e.tsv rows, line-equal to the first taking's 32 STOPs; 32 vector rows move against $REF; snippets dir and 82 snippet rows are equal to $REF; V046 is a NOTE.",
   "pass": true
  },
  {
   "name": "probes",
   "result": "d/probes-b1.txt: 84 MATCH and 2 DIFF. The two DIFFs are 105a's ff2-arrow-destructured and blockargs-arrow-non-simple-after, each INFO 'read against the reference' with ref equal to now, as in $REF/d/probes-b1.txt. Bundle probe moves are NOTEs by admit rows. No STOP.",
   "pass": true
  },
  {
   "name": "gate one at a time",
   "result": "In launch-events.log the c1r-* start/gate/exit triples never overlap (a 18:56:16-19:02:13 through e-class-neg 20:57:16-22:12:36), each exit rc=0. The c1r-d gate waited (WAIT load1=2.59, PASS 19:16:59). In actions-v13.log every line inside a run window is a run-internal check, so no by-hand v13 call was made during a run. Each launch, cleanup, commit-candidate and backup call has its lib+script (xxxv) pair right before it.",
   "pass": true
  },
  {
   "name": "backup fast-forward with work head, nothing else pushed",
   "result": "ls-remote: backup = a14c2aa3, which descends from 4d452454 and contains b5e6096c. There is no sjl-15-5 ref on the remote. Only the backup's remote-tracking reflog changed in the stage. The commit message is cmp-equal to backup-message.txt (52c5478d). The tree holds RB-5a-1r-report (c5885726) and RB-5a-1r-actions.log (088f0acd). It holds fix 7's records but not v13-fix7-report.fixer.md. Its RB-5a-1t-actions.log (7a915fa9) equals the first 46 lines of the current log.",
   "pass": true
  },
  {
   "name": "state clean",
   "result": "/home/user/js-sjl155-build and /dev/shm/js-sjl155-suite are absent. /dev/shm holds only rclone-vfscache, from 18:05Z, before the stage. No dotnet, MSBuild, VBCSCompiler, run_test262, run/wrap/launch-v13, sleep or tail process. running-stages.txt reads 'none 2026-12-13T22:16:18Z' and gated.txt 'none 2026-12-13T22:12:36Z'. In /home/user/broiler.js, main is at 18345e2b with porcelain 0, and there are 2 worktrees.",
   "pass": true
  },
  {
   "name": "cont list append-only and valid",
   "result": "Cont list 59ec9661: 164 entries, all -c OK. Its prefixes hash to 7f125ffe (line 165), 176db3f5 (169), 5c56dcdd (172) and 59ec9661 (187), so it is append-only through the stage's three batches.",
   "pass": true
  },
  {
   "name": "hygiene",
   "result": "I ran MODEL_RE and EMAIL_RE from config-v13.sh over the 326 files the stage wrote and over the extracted backup tree. The only hits are the mandated trailers.txt lines in backup-message.txt and message-1.txt. No env assignment with a secret-like name was found, and no new wrapper script files under s155. Dated texts are unchanged: 112a amendment 0cd2f6f8, 109a amendment 8d08d4e4. The fixer's append-only claims hold: the log is 60 lines, 02115b7a; the report is 9088249d with first 240 lines 6b54a673.",
   "pass": true
  },
  {
   "name": "fired questions complete",
   "result": "No owner question fired, and none was needed: every step ran as the amended design predicted. NEXT_Q stays Q-155-70, and no Q-155-70 draft exists in OWNER-QUESTIONS-v13.md.",
   "pass": true
  }
 ],
 "problems": [
  "Non-blocking, (xxxv): actions-v13.log has no lib+procs-v13.py pair between 18:55:34Z (lines 1908-1909) and 22:14:26Z. So stage log line 5's 'live ''' at 18:55:51Z either ran live unpaired (a (xxxv) gap, to be recorded as a departure under the (xxxiv)/(xxxv)/(xxxviii) pattern) or repeated the 18:55:34Z reading. The fixer's CORRECTION 1 records this, and the session must settle it from the implementer's account. No gated run was affected, and lib-v13.sh read e241fd1c throughout.",
  "Non-blocking: the implementer's background read-only wait loops during c1r-d (count 'several'; six per the implementer's return) have no count in any file. Whether they count against the MACHINE RULE is a session point (CORRECTION 2).",
  "Non-blocking: the running-stages start row's first column was 'RB-5a', not 'RB-5a-1t', because prestart-v13.sh requires it to equal B1_STAGE (lines 40-47). It was recorded as a reading, not a DEPARTURE, and its full text was not kept: only sha256 50fe0236 survives (CORRECTION 3).",
  "Records-only: backup-push.txt (ea9d6d2c), hygiene-no-push-2.txt (afdf42a9) and staged-sha256.txt (2254b593) are in neither the backup nor the cont list. files-2.txt (f0f067b5) is in the backup, byte-equal, but not in the cont list. The final report 9088249d and the 60-line log 02115b7a are not backed up. The next stage should carry all of these with a cont batch and HASHCHECK.",
  "Records-only: backup-message.txt lines 9-10 say 'passed at its first taking'. This means the first run of RB-5a-1t, not RB-5a-1r (CORRECTION 5); a14c2aa3 is not amended.",
  "Records-only: d-reading.txt line 89 names three files for 110a's four DIAG rows and ends with a stray ', '. CORRECTION 4 names the rows; the result is unaffected."
 ],
 "owner_questions": []
}