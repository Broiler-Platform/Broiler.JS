# RB-6e report: commit 3a retaken under 125a and made (SJL-15.5 B-1 redo, B1_STAGE=RB-6)

Written 2026-12-15 by the RB-6e implementer, after commit-candidate and before the push. Paths are relative to
`/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/` unless absolute. Every figure below names the file it comes
from. The stage log is `b1/notes/RB-6e-actions.log` (cited as "log L<n>"). The v13 check lines it cites are in
`b1/notes/actions-v13.log`, from L6071 on.

## 0. Result

- **COMMIT 3a MADE.** `sjl-15-5` was fast-forwarded from R1 `c18743475f697970f1c541e594e15f14213eb58b` to the gated
  object o3a-r4 `5f29310febd6af69c74d0ea2c8cd5879475a066f` (tree `f469f444b3ae88fa1ce5445724cd71c1b1f8afc3`, parent R1).
  It was made by `commit-candidate-v13.sh --no-backup`, which printed `COMMIT-CANDIDATE OK`
  (`b1/c3a-r/commit-candidate.txt` 0bde294f; log L45-46). It was not pushed.
- **All seven gated steps** were taken on o3a-r4 in the new commit folder `b1/c3a-r` (labels `c3a-r-<step>`), under list
  4fc1838b, with A3_PREV `b1/c2r`, A3_ALLOW `b1/c3a-r/allow-prev.txt` (71e25913, 31 rows) and B1_COMMIT_ID 3a.
  - a, b, d and the three e steps were each exactly as predicted.
  - c took answer 90a's fail-then-pass form, which the PREDICTION line named as the allowed second form (section 4).
  - Step d: 3a-24 and 3a-37 are at their admitted RangeError outputs (no drift), so Q-155-85 is not drafted.
- **Label map** `b1/c3a-r/label-map.txt` c9f5ff20: `a=a b=b c=c-35c d=d e-*=e-*`. Step c maps to its 90a rerun.
- **Bundle** `b1/bundle/sjl-15-5.bundle` ab6e1502 (498013511 bytes), head 5f29310f, verified "okay".
- **No owner question.** There was no stop: Q-155-85 (a 3a-24/3a-37 drift) did not arise, and Q-155-86 is not drafted.
  NEXT_Q stays Q-155-85 (reserved), with Q-155-78, -81, -84 drafted and unasked.
- **Checks spent:** no compile or development check (3a's budget unchanged: compile 3 of 6, development 3 of 3).
- **Backup:** see section 8 (appended after the push).

## 1. Re-entry (log L2; checks 21:49:32Z-21:49:48Z)

- **broiler.js:** main 18345e2b, porcelain 0.
- **Worktree** `/home/user/js-sjl155` [sjl-15-5]: at R1 c1874347, `status --porcelain --ignored` 0 lines.
- **o3a-r4 5f29310f:**
  - a commit, tree f469f444, one parent R1, dangling (`branch -a --contains` 0);
  - its message body cmp-equal to `b1/c3a/message-3a.txt` e124644c;
  - `diff --name-only R1..o3a-r4` cmp-equal to `b1/c3a/paths.txt` 2e4131b3.
- **Lists:** v13 list 4fc1838b -c OK (26); MANIFEST 193e2cba -c OK (44); `$REF/MANIFEST.sha256` 93158930 -c OK (14);
  cont list b1aa6910 (655) cont-check OK.
- **Gates:** live empty; `launch-v13.sh --pin-check` rc 0 (`b1/notes/RB-6e-pin-check-20261214.txt` 3e0b87ae);
  gated.txt `none 2026-12-14T20:24:29Z`.
- **Machine:** no dotnet, MSBuild, VBCSCompiler, node, flock, tail or v13 run process; build tree and suite absent.
- **Remote:** ls-remote (no fetch) read the backup branch at `9727a811c34e539f38975b007d9fcbe39527f53f`, as expected; the
  object is in the local store.
- **launch-events.log:** 0 lines naming `c3a-r`.

## 2. Records and filing before the first launch (log L3-L6)

- **S-7 copies** (cp -p):
  - `b1/notes/RB-6e-running-stages-053d1e24.txt` (as found: `none 2026-12-14T21:30:25Z`);
  - `RB-6e-plan-bb56bc79.md`;
  - `RB-6e-records-c128a9ba.md`;
  - `RB-6e-notes-plan-464b76ea.md`, a copy of `b1/notes/plan.md`.

  **Reading:** `b1/notes/plan.md` is backup-v13.sh's own plan file. This stage's backup appends to it, so listing it
  in place would make the cont list's `sha256sum -c` fail afterwards. The copy at a new path is listed instead (section 7, item 2).
- **New folder `b1/c3a-r`** (mkdir; `b1/c3a` not written):
  - `commit-id.txt` is a byte copy of `b1/c3a/commit-id.txt` (cmp; e0cb9676, `3a TAB 5f29310f... LF`).
  - `allow-prev.txt` is a byte copy of `v13/work/fix8-dry/allow-prev-3a-retake-draft.txt`: cmp equal, 71e25913, 31 lines
    of 5 TAB fields, no CR, 7648 bytes. Its lines 1-2 are cmp-equal to `b1/c3a/allow-prev.txt` fce74394.
  - No copies of message, paths or deleted were made: commit-candidate took the listed originals in `b1/c3a`, as commit
    2's retake took `b1/c2` (P-3).
- **allow-check:** after lib, lib, lib and check-step-v13.py (actions-v13.log L6078-6081), it read `ALLOW OK ... rows=31
  sha256=71e25913...` (`b1/c3a-r/allow-check-1.txt` d5e58bd2).
- **Row check** (`b1/c3a-r/allow-rows-check.txt` 4dacdb77): python3 -I -B on stdin, re-typed, with no v13 import. It
  read `RESULT OK (31 rows)`.
  - Each prev equals `b1/c2r/d/rows.tsv` and `$REF/d/rows.tsv`, and each new equals `b1/c3a/d/rows.tsv`.
  - Each new is admitted against `$REF`: rows 1-2 by admit-v13.tsv:2259 and :2149, rows 3-31 by :2304..:2332 in order.
- **First cont batch** 2026-12-14T21:51:20Z, before c3a-r-a:
  - **22 files:** v13-fix8-actions.log 826a6c44 and the ten `v13-fix8-backup/` records; the four S-7 copies;
    `s155/v13fix8-wf-output.md` 4b25b8b4, cont-listed and kept out of the backup; the pin-check; the paper check
    `b1/c3a-r-paper/paper-check-rb6e.md` 3f753de5, re-hashed at listing and equal; commit-id.txt; allow-prev.txt and its
    two checks.
  - **Result:** cont list fc2eba0c (677); HASHCHECK OK 22 of 22.
- **running-stages.txt** was then rewritten in place (`RB-6 | ... RB-6e ...`), then the cleanup before a was run
  (`b1/c3a-r/cleanup-before-a.txt`: both absent).

## 3. The seven steps (each launch in RB-6c's form, log L5-L41)

Every launch used the same text, varying only the label, step and out:

```
cd $S && env -u A3_PREV_LABEL -u A3_A_LABEL -u B1_LABEL -u B1_DEV_SNIPPETS B1_LIST_SHA256=4fc1838b... B1_STAGE=RB-6 \
  A3_PREV=$S/b1/c2r A3_ALLOW=$S/b1/c3a-r/allow-prev.txt B1_COMMIT_ID=3a B1_PROBES=$S/b1/inputs/b1probes-86 \
  B1_SNIPPETS=$S/b1/inputs/snippets-d-82 bash $S/v13/scripts/launch-v13.sh c3a-r-<step> <step> 5f29310f... $S/b1/c3a-r/<step>
```

How each step was run:

- Before each launch, a PREDICTION line was written in an earlier shell call (an earlier second).
- The (xl) pair lib+launch-v13.sh ran in the launch call itself.
- The LAUNCH result line is launch-v13.sh's own stdout.
- Each wait was a foreground `timeout 590 tail --pid=<launcher>`, followed by one tail of launch-events.log per call.
- The end line was written before the cleanup line, in an earlier second.

Results (wall times from `b1/logs-v13/runs.tsv`, SUMMARY lines from each `check-step.txt`):

| step | run (UTC) | wall | SUMMARY | against c2r / first taking | reading |
|---|---|---|---|---|---|
| a | 21:52:06-21:56:48 | 281.5 s | `a stop=0 note=1374 rows=213926 rc=0` | rows.tsv f3242ad8 = c2r = c3a | `readings/a-reading.txt` b47f8b56 |
| b | 21:57:45-22:03:12 | 325.7 s | `b stop=0 note=700 rows=107196 rc=0`; tests.rc all 0 (143, 91, 5, 1 passed) | rows.tsv 11ca1730 = c2r = c3a; part C files = c3a-b | `readings/b-reading.txt` 03b26242 |
| c | 22:04:15-22:08:38 | 263.4 s | `c stop=2 note=0 rows=7552 rc=10` + `STEPC fail-then-pass first=8.3 (3755/450) rerun=passed (00:00:13.3410000)`; c-35c `stop=0 note=0 rows=7552 rc=0` | one line (the timing key) differs; c-35c/rows.tsv 94df923a = c2r = c3a = $REF | `readings/c-reading.txt` 562ad443 |
| d | 22:10:03 (gate 22:10:23)-23:02:22 | 3118.7 s | `d stop=0 note=214 rows=111716 rc=0` | rows.tsv d64562be = c3a; 32 lines differ from c2r (as c3a-d) | `readings/d-reading.txt` bc9df859 |
| e-eval-neg | 23:03:33-23:13:02 | 568.7 s | `e-eval-neg stop=0 note=0 rows=694 rc=0` | rows.tsv 5321421e = c2r = $REF (660 passed, 34 skipped) | `readings/e-eval-neg-reading.txt` a66ee831 |
| e-annexb-neg | 23:13:45-23:41:01 | 1635.9 s | `e-annexb-neg stop=0 note=0 rows=2102 rc=0` | rows.tsv b4c9c12e = c2r = $REF (1999 passed, 99 skipped, 4 failed) | `readings/e-annexb-neg-reading.txt` cb2ee77c |
| e-class-neg | 23:41:40-00:53:46 | 4325.8 s | `e-class-neg stop=0 note=0 rows=5924 rc=0` | rows.tsv da520194 = c2r = $REF (5144 passed, 747 skipped, 33 failed) | `readings/e-class-neg-reading.txt` 71fd8057 |

Common to every step:

- hashes.txt -c OK: a 1bb16520, b dcc2f3a0, c 5483fd2f, c-35c 572214fb, d 94864cae, e-eval-neg 85b4204a,
  e-annexb-neg 8821db05, e-class-neg 6f40b4b1.
- `WARNINGS ... new=0`; frontend freeze OK.
- env.txt names B1_LIST_SHA256 4fc1838b, commit id 3a from `b1/c3a-r/commit-id.txt`, A3_PREV `b1/c2r` and A3_ALLOW
  sha256 71e25913.
- Step a's env.txt also reads "listed by 2026-12-14T21:52:06Z (cont-recorded), the commit's first launch".
- The watchdog's near-constant FLAG was recorded only ((xxviii)).
- A cleanup record follows each step (`b1/c3a-r/cleanup-after-<step>.txt`).
- The e steps are 3a's first observation of the test262 subsets. They match the paper check's inference.

## 4. Step c under answer 90a (log L17-L21; `b1/c3a-r/readings/c-reading.txt`)

- **First taking:** the timing test `DeclarationDenseSourceTests.ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount`
  Failed in 18.911 s. Wide was 3755 ms against a 450 ms baseline, ratio 8.3, over the scaling bound (`c/timing.txt`).
  - Compiler tests: 1556/1557.
  - Parser 664/664 and Integration 5400/5400.
- **Stops:** `check-stops.tsv` holds that one key only, once against `$REF` and once against commit 2. Every other line of
  rows.tsv equals c3a-c's.
- **run-step's decision:** run-step.log reads `step c: timing-only`, then a rerun on the same binaries into
  `b1/c3a-r/c-35c`. The rerun Passed in 13.341 s (`c-35c/timing.txt`), giving `SUMMARY c-35c stop=0 note=0 rows=7552
  rc=0`. The log then reads `STEPC fail-then-pass ... the stage continues (90a)`, and run-step ended rc 0.
- **Records:** `c/STEPC.txt` reads `fail-then-pass-90a c -> c-35c`. `c-35c/STEPC.txt` names answer 90a, commit 3a.
- **commit-candidate** confirmed it: `step c: answer 90a's fail-then-pass (commit 3a), label c -> c-35c`.
- **For comparison:**
  - c3a-c (the first taking of the same object) passed at its first run in 14.965 s;
  - c2r-c in 20.285 s;
  - c1's first taking showed the same form, ratio 8.1, rerun passed in 15.212 s (`b1/c1-taking1-111a/c/check-step.txt`).
- **Against the prediction:** the PREDICTION line (log L17) named this as the allowed second form (paper check P-1;
  answer 90a covers 3a). One wording detail differs:
  - P-1 and the PREDICTION line wrote `SUMMARY c stop=1 ... rc=10`; the run reads `stop=2`. The one timing key stopped
    twice, once against `$REF` and once against commit 2. c1's precedent had no previous-commit loop, hence stop=1 there.
  - The stopped key set is the timing key alone, as 90a requires, and run-step's own `stepc-class` read it as
    timing-only.
  - Read as 90a's host timing, the stage continued. This is recorded for the session in section 7, item 1.

## 5. Step d by key (log L22-L26; `b1/c3a-r/readings/d-reading.txt`)

- **rows.tsv** d64562be is cmp-equal to the first taking's `b1/c3a/d/rows.tsv`. All 82 snippet outputs are byte-equal to
  c3a-d's and to c3a-dev3's.
- **3a-24** `sha256:6c83c99aa857522b6080ae36659ff566f56fd39ea793ebf236daa5fb70be75e3` (`=> RangeError`, `# exit=0`) and
  **3a-37** `sha256:713cad8108cb17e688aa9d0f73c27c650972026321090139ed40f8ae72075864` (`=> RangeError`, `# exit=0`) are
  equal to 125a's admitted outputs (admit-v13.tsv L2318, L2324). There is no drift.
- **NOTE 214:**
  - 183 against `$REF`: the 29 snippets by admit-v13.tsv:2304..:2332, one each, plus 152 probe and vector rows and the
    V015-FF5 and ff5/0004 rows.
  - 31 `allowed (b1/c3a-r/allow-prev.txt:1..:31)`, each row once.
  - No unused-allow line, STOP 0, and check-stops empty.
  - INFO 97, byte-equal to c3a-d's.
  - All 156 of c3a-d's NOTE lines are present. c3a-d's 58 STOP rows (29 keys) are now NOTEs.
- **Against commit 2:** the lines that differ from `b1/c2r/d/rows.tsv` are exactly c3a-d's 32:
  - the 29 designed snippets;
  - V015-FF5 (2 -> 1);
  - ff5/0004;
  - `d|b1probe|blockargs-arrow-non-simple-after`, which the row loops leave out.
- **probes-b1.txt:** 85 MATCH and 1 DIFF. The DIFF is ff2-arrow-destructured, read against the reference by 105a's row
  (INFO, equal). The file equals c3a-d's but for its build-folder header line.

## 6. Commit-candidate (log L43-L47)

- **Before it ran:**
  - backup staging part 1: the trailers HASHCHECK, then the message, the file list, staging and hygiene;
  - gated.txt `none 2026-12-15T00:53:46Z`;
  - live empty (lib, procs-v13.py, lib);
  - the (xl) pair lib+commit-candidate-v13.sh.
- **Call** (RB-5-2c's route):

  ```
  commit-candidate-v13.sh $S/b1/c3a-r 5f29310f... c1874347... f469f444... b1/c3a/message-3a.txt b1/c3a/paths.txt b1/c3a/deleted.txt --no-backup
  ```

- **Result:** rc 0, `COMMIT-CANDIDATE OK`. It reported:
  - every step's rc, hashes, env and exit line OK, with c through c-35c;
  - one A3_PREV and one allow sum 71e25913, the file still at it;
  - msgcheck rc=0;
  - pathguard `12 changed, 12 declared (incl. 0 deleted)`;
  - greps rc=0;
  - 5 frozen blobs OK and the Frontend freeze OK;
  - the label map written and hashed before `git merge --ff-only`, which read `Updating c1874347..5f29310f
    Fast-forward, 12 files changed, 1239 insertions(+), 72 deletions(-)`;
  - the bundle remade and verified.
- **After it:**
  - HEAD = sjl-15-5 = 5f29310f, and the worktree `status --porcelain --ignored` is 0 lines;
  - the main checkout is unchanged at 18345e2b;
  - no `.candidate-message` or `.new` file is left.
- **Cont batch** 2026-12-15T00:56:13Z: the label map and its sum, commit-candidate.txt, the eight hashes.txt, the seven
  readings, the eight cleanup records and the backup's first records (31 files). Cont list 9ceacf2b (708); HASHCHECK
  OK 31 of 31.

## 7. For the session (readings, slips, departures)

1. **Step c's stop count (a reading, not decided as a rule).**
   - **What happened:** the 90a fail-then-pass at 3a reads `SUMMARY c stop=2`. Paper check P-1 and the PREDICTION line
     wrote `stop=1`.
   - **Why:** both STOP rows are the one timing key, against `$REF` and against commit 2.
   - **Who decided:** run-step's `stepc-class` read them as timing-only, and run-step and commit-candidate applied 90a.
   - **For the session:** whether this counts as within the brief's "with the timing test under 90a" (the implementer
     read it so; the stopped key set is exactly 90a's) or as a prediction miss of the wording.
   - **Not taken:** stopping the stage on the count alone, which would be a stop on a form 90a admits.
2. **`b1/notes/plan.md` listed by copy.** The brief's first batch names `b1/notes/plan.md` (464b76ea). It was listed as
   the copy `b1/notes/RB-6e-notes-plan-464b76ea.md`, because backup-v13.sh appends to the original at every push (log
   L3). Not taken: listing the original in place, which would break the cont list's `sha256sum -c` after this stage's
   push.
3. **Slip: a mistyped redirect** (log L42, recorded when found).
   - **What:** the shell call at 2026-12-15T00:54:39Z that started `b1/notes/RB-6e-backup/stepfile-compare.txt` held a
     mistyped redirect `> /dev/stdout.c2r`, followed by `rm -f /dev/stdout.c2r` in the same call.
   - **Not shown:** whether a file was created under /dev for under a second (stderr was discarded).
   - **Read afterwards:** no such file and no /dev entry naming c2r.
   - **If it occurred:** a by-hand write outside sjl-rest2 (107 path names, no secret), removed in the same call.
   - Not a gated input.
4. **Reading corrections inside reading files, before listing:**
   - the b reading's test-row tally (log L16);
   - the d reading's probe tally (its own correction line, 23:02:59Z);
   - the step-file compare file's count wording ("ten" to "nine" c-35c records), fixed by sed before it was listed.
5. **Departures:** none. No DEPARTURE line was owed.
   - The by-hand v13 calls each had their pairs.
   - There was no by-hand dotnet or node.
   - config-v13.sh was not read: only hashed, by the list's -c.
   - There was no fetch (ls-remote only), no background loop or poll, no wrapper file, and no .tmp or .new file written
     by hand.
   - running-stages.txt was written in place.
   - Nothing was written at the scratchpad root or in /dev/shm by hand.
6. **Point carried:** the c-step paper form P-1's figure (stop=1) should read stop=2 for any commit with a
   previous-commit loop, for 3b's paper check.
7. **Slip: prediction and LAUNCH lines sharing a second** (SI-8's rule). Three PREDICTION lines share their UTC second
   with the LAUNCH line that follows:
   - d: L22/L23, 22:09:57Z;
   - e-eval-neg: L27/L28, 23:03:27Z;
   - e-annexb-neg: L32/L33, 23:13:39Z.

   In each case the prediction was written in a separate, earlier shell call. The launch's own start line came 5-6 s
   later (22:10:03Z, 23:03:33Z, 23:13:45Z), so each prediction was written before its run started, but not in an earlier
   second than the LAUNCH line. The other four (a, b, c, e-class-neg) are in earlier seconds. No result depends on this.

## 8. Backup

(Appended after the push.)

The text below was added after the push. Lines 1-241 of this file are the backed-up copy, f75d19fd.

**Message.** First `trailers.txt` was HASHCHECKed (46abfaae, after its pair lib+lib, 00:55:16Z). Then the message
`b1/notes/RB-6e-backup/backup-message.txt` 048fdd0c was written: subject `SJL-15: `, body, a blank line, then
trailers.txt's two lines by cat (log L43).

**Comparison with commit 2's backup list, before staging** ((liv) SI-3; `b1/notes/RB-6e-backup/stepfile-compare.txt`
f96b5255):
- All 107 of commit 2's step-file names (`b1/c2r/<step>/...`, read as `b1/c3a-r/`) are in this list.
- This list adds 92: `c/STEPC.txt`, nine c-35c records and the 82 `d/snippets` outputs.
- There are seven readings, as in commit 2's backup.

**Staging.**

| Part | Files | List | Staged sums |
|---|---|---|---|
| 1, before commit-candidate | 240 | `files.txt` b477b475 | `staged-sha256-1.txt` 84147f79 |
| 2, after it | 247 in total | `files-2.txt` 3105d3b8 | `staged-sha256.txt` fda248ff |

- Part 2 adds commit-candidate.txt, the label map and its sum, the report and the backup records, and re-copies the log
  (lines 1-49) and the cont list (9ceacf2b).
- Every staged file was cmp-equal to its source.

**Hygiene.** `backup-v13.sh --no-push` ran twice, each giving `hygiene OK` (`hygiene-no-push-1.txt` and
`hygiene-no-push-2.txt`, afdf42a9 both).

**Push** (log L50; `b1/notes/RB-6e-backup/backup-push.txt` 31ea533e):
- **ls-remote before:** `9727a811c34e539f38975b007d9fcbe39527f53f`. The object was in the local store, so the fetch at
  backup-v13.sh L74 was not reached.
- **Commit:** `backup-v13.sh <message>` made backup commit `d97649246045464a10a4dee743e349b5b68a796d`, tree
  664479a1, parents 9727a811 and 5f29310f.
- **Push:** `9727a811..d9764924`, a fast-forward (`merge-base --is-ancestor` OK). The remote printed a moved-repository
  notice and nothing else.
- **ls-remote after:** d9764924, equal.
- **Tree:** 247 files, all under `sjl155-backup/`. Each blob's sha256 equals staged-sha256.txt (bad 0), and there are 0
  wf-output paths.
- **Message:** cmp-equal to backup-message.txt.
- **Plan file:** `b1/notes/plan.md` was appended by backup-v13.sh (00:58:36Z).
- This was the stage's only push. sjl-15-5 was not pushed; there was no PR and no CI.

**After the push** (log L51-L54):
- The staging folder was removed.
- **Cont batch** 2026-12-15T00:59:00Z listed 5 files: backup-push.txt, hygiene-no-push-2.txt, staged-sha256.txt,
  files-2.txt and the S-7 copy `b1/notes/RB-6e-running-stages-6c346b5b.txt`. Result: cont list 9d5f50a9 (713), HASHCHECK
  OK 5 of 5.
- **Final cleanup:** `b1/c3a-r/cleanup-final.txt`, both absent. Not listed.
- **running-stages.txt** was rewritten to `none 2026-12-15T00:59:10Z` (50fa69fb).

## 9. Final state (log L55; read 00:59:19Z-00:59:20Z)

- **Repositories:**
  - broiler.js main 18345e2b, porcelain 0.
  - Worktree [sjl-15-5] at `5f29310febd6af69c74d0ea2c8cd5879475a066f`, `status --porcelain --ignored` 0 lines. This is
    **commit 3a** (o3a-r4, parent R1). It was never pushed.
  - Broiler.VM 731c0afc, porcelain 0.
- **Gate and stages:**
  - gated.txt `none 2026-12-15T00:53:46Z`;
  - running-stages `none 2026-12-15T00:59:10Z`;
  - live empty;
  - no dotnet, MSBuild, VBCSCompiler, node, flock, tail or v13 run process;
  - build tree, suite and staging absent; v13/tmp empty.
- **Cont list:** 9d5f50a9b5eeba01e16237a9374dc6fd5113483932abba6d28011bedb1c245a2 (713 entries).
- **Backup branch:** `d97649246045464a10a4dee743e349b5b68a796d` (ls-remote). No sjl-15-5 on the remote.
- **actions-v13.log L6071-L6597:** 416 V13CHECK, 111 HASHCHECK, 0 FAIL, REFUSED or DEPARTURE.
- **Not listed** (the next stage's first batch lists them and its backup carries them):
  - this report as it now stands;
  - the stage log as it finally stands;
  - `b1/c3a-r/cleanup-final.txt`.
- **Checks for 3a:** compile 3 of 6 and development 3 of 3, unchanged. No check is spent by this stage.
- **NEXT_Q:**
  - Q-155-85 stays reserved and is not drafted, since there was no 3a-24/3a-37 drift.
  - Q-155-86 is not drafted, since there was no stop.
  - Q-155-78, -81 and -84 are drafted and unasked.
- **For the next stage:** b1/c3a-r is commit 3a's record.
  - Its label map (c9f5ff20, `c -> c-35c`) is listed.
  - A3_PREV for 3b is `b1/c3a-r`, with step c read through `c-35c` by the map.

## 10. Review fixer (appended 2026-12-15 from 01:10Z; sections 0-9 unchanged)

The fixer ran no gated run, build, launch or check. No output, hash, commit or branch was changed: sjl-15-5 stays
`5f29310febd6af69c74d0ea2c8cd5879475a066f` (commit 3a, never pushed), and b1/c3a-r stands as written. Its records are
`RB-6e-actions.log` from line 57: the corrections are lines 60-64, the findings line 65 and the session items 66-71.

| lens | finding | outcome |
|---|---|---|
| all three | should-fix: step c read `stop=2`, line 17 predicted `stop=1`; the stage continued without a ruling | holds; CORRECTION 1; SI-1 |
| moves-and-allow | nit: P-1 copied the c1 precedent, not cmd_stepc_class | holds; CORRECTION 2; SI-1 |
| gate-procedure / commit-and-hygiene | should-fix / nit: `/dev/stdout.c2r`, and section 7 item 5 says "Departures: none" | holds; CORRECTION 3; SI-2 |
| gate-procedure / commit-and-hygiene | nit: e-class-neg missing from the SI-8 slip record; its V13CHECK pairs unnamed | holds; CORRECTION 4; SI-3 |
| gate-procedure | nit: e-eval-neg start is 23:03:32Z, not 23:03:33Z | holds; CORRECTION 5 |
| commit-and-hygiene | nit: report, log and cleanup-final.txt not cont-listed | holds; cleanup-final.txt listed at 01:11:08Z; this report and the log go to the next stage's first batch |

**Corrections to sections 0-9** (each also a log line; the backed-up copies are not edited):

- **Sections 4 and 7 item 1 (CORRECTION 1).** Log line 17's other allowed form, `SUMMARY c stop=1 ... rc=10`, was
  wrong for a commit with A3_PREV set. check-stops.tsv holds the timing key twice, once `ref` and once `prev`.
  check-step-v13.py L1032-1041 (cmd_stepc_class) classes exactly that shape as timing-only, so the frozen scripts
  expect `stop=2`. Every earlier fail-then-pass under s155 read `stop=1` because none had a previous-commit loop. The
  result met answer 90a's text (records L927) and the brief's "with the timing test under 90a", but not line 17's
  literal count. The continue rests on the implementer's reading; the session rules it (SI-1).
- **Section 7 item 6 and paper check P-1 (CORRECTION 2).** P-1 (3f753de5 L239-241, not edited) should have derived the
  count from cmd_stepc_class: `stop=1 or 2, the timing key only (ref, and prev where A3_PREV is set)`.
- **Section 7 item 5 (CORRECTION 3)** reads: "Departures: one probable by-hand write outside sjl-rest2 (item 3),
  transient and not a gated input. No DEPARTURE line was made: it was not foreseen, and dep() refuses a backdated event
  (lib-v13.sh L224-229, spec 6.4). It stands as a slip in log line 42 and this correction." The other sentences of
  item 5 stand. `/dev/stdout.c2r` is absent now (ls at 01:10:34Z).
- **Section 7 item 7 (CORRECTION 4).** e-class-neg belongs in the list too: its PREDICTION (line 37, 23:41:34Z) shares
  its second with its launch call's first V13CHECK (actions-v13.log L6407, lib-v13.sh 23:41:34Z; launch-v13.sh L6408
  23:41:35Z). The three listed cases share their second with their pairs as well: L6283-L6284 (22:09:57Z), L6325-L6326
  (23:03:27Z), L6366-L6367 (23:13:39Z). Only a, b and c are in earlier seconds: 21:51:48Z vs L6159-L6160
  (21:51:58Z-21:51:59Z), 21:57:39Z vs L6200-L6201 (21:57:40Z), 22:04:02Z vs L6241-L6242 (22:04:09Z).
- **Section 3 table and section 7 item 7 (CORRECTION 5).** e-eval-neg started at 23:03:32Z and its gate passed at
  23:03:33Z (launch-events.log L219-L220). The table row reads `23:03:32 (gate 23:03:33)-23:13:02`.

**Session items (drafted, not decided; recommendation first, then the alternative not taken):**

- **SI-1** (CORRECTIONS 1-2). Recommended: rule that a 90a fail-then-pass whose stop rows are the timing key alone,
  against `$REF` and, where A3_PREV is set, the previous commit (stop=1 or 2; stepc-class `timing-only`), is 90a's
  predicted form, so RB-6e's continue and commit 3a stand. Later PREDICTION lines and paper checks (3b's first) derive
  the count from cmd_stepc_class. Not taken: rule it a missed stop; then Q-155-86 is drafted after the fact and commit
  3a (sjl-15-5 5f29310f, a parent of backup d9764924) goes to the owner. No allow row or rerun is needed either way.
- **SI-2** (CORRECTION 3). Recommended: record the probable `/dev/stdout.c2r` write as a departure with no DEPARTURE
  line, no retake; later briefs say a redirect names only a path under sjl-rest2 and screen output is piped. Not
  taken: none needed.
- **SI-3** (CORRECTION 4). Recommended: later briefs stamp a PREDICTION in an earlier second than its launch call's
  first V13CHECK, naming that actions-v13.log line. Not taken: none needed.
- **SI-4** (section 7 item 2). Recommended: rule that a file a v13 script appends to (b1/notes/plan.md, now ca1bb644)
  is listed by a dated copy, never in place. Not taken: list it in place, which breaks the cont list's check after the
  next push.

**No owner question.** 90a's text covers the step c form, so SI-1 is the session's ruling. Q-155-85 stays reserved and
is not drafted (3a-24 and 3a-37 at their exact sums). Q-155-86 is not drafted. Q-155-78, -81 and -84 are drafted and
unasked.
