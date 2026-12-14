# SJL-15.5 B-1 redo, stage RB-5a, commit 1 retaken under answer 111a (RB-5a-1t): implementer's report (2026-12-13)

**Result: commit 1 is made.** All seven gated steps of the candidate o1 `b5e6096cef83e0429d0048ac8281abc8a9d6b62d`
were retaken under the v13 list `424423fb` and are clean (every `check-step.rc` 0, no STOP line). `commit-candidate-v13.sh`
fast-forwarded `sjl-15-5` from 783e5759 to o1 (the gated object; tree d5a9b28d; never amended, no new commit object),
wrote the label map first and remade the bundle. The backup was then pushed (section 7). No owner question was drafted;
NEXT_Q stays **Q-155-70**.

- Steps a and b: as the first taking (rows.tsv byte-equal), with 112a's predicted P message move.
- Step c: only 93a's admitted failure. The timing test **passed outright** at this taking (19.263 s), so 90a was not
  invoked, there is no `c-35c`, and the label map reads `c -> c`.
- Step d: the 32 predicted vector moves are now NOTEs by their `part-e.tsv` rows (111a, v13 fix 7). Everything else is
  as the first taking (rows.tsv byte-equal).
- e-eval-neg, e-annexb-neg, e-class-neg: rows.tsv byte-equal to `$REF`'s (694 = 660/34; 2102 = 1999/99/4; 5924 =
  5144/747/33).

Every figure below comes from the file named beside it. Paths are relative to `s155/` unless absolute. The stage log is
`b1/notes/RB-5a-1t-actions.log`; the V13CHECK, HASHCHECK and DEPARTURE lines are in `b1/notes/actions-v13.log`.

## 1. Re-entry (log 18:54:33Z-18:54:57Z)

| Check | Result |
|---|---|
| broiler.js | main 18345e2b, porcelain 0, worktrees 2 |
| Worktree `/home/user/js-sjl155` | [sjl-15-5] 783e5759, `status --porcelain --ignored` 0 lines |
| o1 | a commit, tree d5a9b28d, parent 783e5759, in no branch |
| Broiler.VM | 731c0afc, porcelain 0 |
| v13 list | 424423fb, `-c` OK, 26 entries; v13 MANIFEST 4dcf46da `-c` OK |
| (xxxv) pairs lib+lib, lib+config, lib+launch, lib+procs | rc 0 |
| pin-check | rc 0, 12 PIN OK (`b1/notes/RB-5a-1t-pin-check-20261213.txt` 8c2971c0) |
| `$REF/MANIFEST.sha256` | 93158930, `-c` OK |
| cont-check | OK, 7f125ffe (145 entries) |
| live / gated.txt | empty / `none 2026-12-13T16:56:46Z` |
| Load, free | load1 0.00; /home/user 50388 MiB, /dev/shm 16088 MiB; build tree and suite absent; sdk 10.0.405 |

**running-stages.txt** (18:54:57Z): one row for this stage, `RB-5a | ... yes: RB-5a-1t, commit 1 retaken under 111a ...`.
Its first column is `RB-5a`, not `RB-5a-1t`: `prestart-v13.sh` refuses a launch unless the single row's first column
equals `B1_STAGE`, and the brief sets `B1_STAGE=RB-5a` as at the first taking. The row names RB-5a-1t in its text.
This is a reading of the brief's "an RB-5a-1t row", recorded in the log line itself.

## 2. The first taking moved aside (111a; log 18:55:15Z-18:55:35Z)

- Before the move: `b1/c1/{a,b,c,c-35c,d}/hashes.txt` `-c` OK (541fdd7c, 9c47311d, f866b02f, a06fbfcc, e9d5ab14), and the
  fix-7 closer's `v13/work/fix7-close/c1-before.sha256` `-c` OK.
- **DEPARTURE 2026-12-13T18:55:20Z**, written by `lib-v13.sh dep` at 18:55:15Z after the (xxxv) pair, before the move
  (`actions-v13.log`): what, why (111a; launch and run-step refuse an existing out folder), alternative not taken.
- `mv` at 18:55:20Z of `a`, `b`, `c`, `c-35c`, `d` and `readings` to `b1/c1-taking1-111a/` (names kept; 248 files).
- File list `b1/notes/c1-taking1-111a-files.sha256` **fc686e5c** (248 lines, `-c` OK; c1-before's 248 entries for these
  folders also `-c` OK in the new place).
- One cont batch (18:55:35Z): the file list, `RB-5a-1r-report.md` (c5885726) and `RB-5a-1r-actions.log` (088f0acd, the
  whole 63-line log). Before: (xxxv) pairs, cont-check OK, HASHCHECK of `commit-id.txt` OK. After: HASHCHECK OK for all
  three, cont-check OK 176db3f5 (148).
- `commit-id.txt` (bdf71c8a), `message-1.txt` (44908c7a), `pathguard-1.txt` and `greps-1.txt` stayed in `b1/c1`.

## 3. Path guard, greps, cleanup (log 18:55:45Z-18:56:00Z)

- `pathguard-v13.sh` (no `--folder`, design 3.1 and 96a): rc 0, "18 changed, 18 declared (incl. 0 deleted)" ->
  `b1/c1/pathguard-2.txt` cd41628a, byte-equal to pathguard-1.txt.
- `greps-v13.sh`: rc 0, all five `none` -> `b1/c1/greps-2.txt` d37857b3, byte-equal to greps-1.txt.
- o1's message `cmp`-equal to `b1/c1/message-1.txt` (44908c7a).
- Both listed in a cont batch, HASHCHECK OK; cont list 5c56dcdd (150). This list was recorded by every launch's
  `cont_record` (`b1/logs-v13/cont-recorded.txt`).
- `cleanup-v13.sh --plan` then `cleanup-v13.sh`: rc 0, nothing present.

## 4. The seven gated steps (one at a time; cleanup after each)

**Launch form.** Each step was launched with this text, `<s>` the step, held in a shell variable and run as
`bash -c "$CMD"` in the same Bash call right after the LAUNCH line that states this run form and quotes the exact text
(ruling (xxxvi)); the (xxxv) pair `lib-v13.sh v13c lib-v13.sh && lib-v13.sh v13c launch-v13.sh` came first in the same call:

```
cd /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155 && env -u A3_PREV_LABEL -u A3_A_LABEL -u A3_ALLOW -u B1_LABEL -u B1_DEV_SNIPPETS B1_LIST_SHA256=424423fbed604c2e1a24c3040d85f17654c0d66e4bfb0082e644a3ae7df6d686 B1_STAGE=RB-5a A3_PREV=ref B1_COMMIT_ID=1 B1_PROBES=/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/inputs/b1probes-86 B1_SNIPPETS=/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/inputs/snippets-d-82 bash /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/scripts/launch-v13.sh c1r-<s> <s> b5e6096cef83e0429d0048ac8281abc8a9d6b62d /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/c1/<s>
```

| Step | gate PASS (`gate.log`) / exit (`launch-events.log`) | runs.tsv | hashes.txt (`-c` OK) | check-step.txt | SUMMARY |
|---|---|---|---|---|---|
| a | 18:56:16 load1=0.08 / 19:02:13 rc 0 | wall 356.3 s, maxrss 1447 MB | 5c21b80f | c7e5e648 | `stop=0 note=1372 rows=213926 rc=0` |
| b | 19:03:06 load1=0.69 / 19:09:32 rc 0 | wall 386.4 s, maxrss 962 MB | 0971e691 | 25fe2781 | `stop=0 note=698 rows=107196 rc=0` |
| c | 19:10:28 load1=0.95 / 19:15:05 rc 0 | wall 276.6 s, maxrss 1460 MB | 60fe1f9f | 2d5254b3 | `stop=0 note=1 rows=7552 rc=0` |
| d | 19:16:59 load1=1.00 checks=6 (WAIT load1=2.59 at 19:15:58) / 20:14:11 rc 0 | wall 3431.7 s, maxrss 818 MB | 12405e8f | 9e0fe44f | `stop=0 note=145 rows=111716 rc=0` |
| e-eval-neg | 20:15:24 load1=0.45 / 20:26:24 rc 0 | wall 659.6 s, maxrss 1042 MB | 69d6d281 | 074f065e | `stop=0 note=0 rows=694 rc=0` |
| e-annexb-neg | 20:27:07 load1=0.66 / 20:56:32 rc 0 | wall 1764.2 s, maxrss 818 MB | 8827c5b5 | 7628725f | `stop=0 note=0 rows=2102 rc=0` |
| e-class-neg | 20:57:16 load1=0.62 / 22:12:36 rc 0 | wall 4519.2 s, maxrss 818 MB | 0709a774 | 76776814 | `stop=0 note=0 rows=5924 rc=0` |

**Common to all seven:** `WARNINGS ... new=0`; freeze OK (12-08 file `absent-before-the-merge`, 97a; Frontend freeze
OK); `env.txt` names label `c1r-<step>`, `B1_LIST_SHA256=424423fb...` and `commit id 1`; run-step `END rc=0`; cleanup rc
0 after each. Watchdog `FLAG near-constant` at every step (peaks 1664, 2032, 1769, 1728, 1613, 1613, 1617 MiB against
1600): recorded only, ruling (xxviii). The e steps ran slower than the reference's (e-class-neg 4519 s against 3292 s);
no gate or watchdog line marks it, and it decides nothing.

### 4.1 Step a against 8.1 a as amended by 112a (`b1/c1/readings/a-reading.txt` 654a2663)

- P: 698 accepted -> refused, each by a `part-c-p-moves.tsv` line (333 strict, 333 sloppy, 32 module); J000916 and
  J001961 (strict, sloppy) refused with `'super' keyword unexpected here` (EE0162, 48a).
- P: one refused -> refused message move, `a|P|T041624|module` (`Identifier 'f' has already been declared` ->
  `Duplicate export name 'f'`), admitted by the list's class-M row and **now predicted by the 112a amendment**.
- K: 12 accepted -> refused (J000011, T047157, T048863, T048869, T049556, T049562, strict and sloppy); 661 refused ->
  refused (M), the four EE0162 variants among them. No move to accepted. T053160 unmoved in all four variants.
- Against the first taking: rows.tsv byte-equal (81672020), check-stops.tsv equal, check-step.txt differs only in its
  head's `admit=` line (34820515 -> 95a4e21b).

### 4.2 Step b against 8.1 b (`b1/c1/readings/b-reading.txt` d4939fd4)

- 698 dump moves, all accepted -> refused; 97516 entries accepted here, all `prepared`; classify_c cross-check 0.
- Classes P: E 683, C1 13, T 2, M 1 (the M is `P|T041624|module`, from `classify-ref/differences.tsv.gz`); K: M 661, C1 10,
  T 2; 0 unclassified in both runs; 699 + 673 classified moves held to the list's rows.
- Closure-suite tests: 233 keys, all Passed; tests.rc 0 for the four projects.
- Against the first taking: rows.tsv (11ca1730), check-stops, classify-ref(-k).txt, the codes files, tests.rc,
  warnings and freeze all byte-equal; check-step.txt differs only in the head's `admit=` line.

### 4.3 Step c against 8.1 c, 90a and 93a (`b1/c1/readings/c-reading.txt` 38de2cae)

- Exactly one failure: `PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype` `['Passed'] ->
  ['Failed']`, a NOTE by 93a's list (`stepc-admit-2026-12-11.tsv:10`; run-step `STEPC-ADMIT OK ... 2489a7e7`).
- Parser tests rc 0; integration tests rc 0.
- **The timing test passed at its first run of this taking** (`c/timing.txt`: `outcome=Passed duration=00:00:19.2630000`), as 8.1 c
  infers. So there was no 35c rerun, no `b1/c1/c-35c` and no `c/STEPC.txt`; 90a was not invoked.
- `c/rows.tsv` is byte-equal to the first taking's overlaid `c-35c/rows.tsv` (a9ce3026). Against the first taking's
  `c/rows.tsv` it differs only in the timing test's row (`['Failed']` then, `['Passed']` now).
- Both takings of the timing test, for the record: first taking (RB-5a-1r) Failed 8.1x (4039/499 ms, 19.648 s), its 35c
  rerun Passed (15.212 s); this taking Passed (19.263 s).

### 4.4 Step d against 8.1 d as amended by 109a, with 99a, 105a, 108a, 110a and 111a (`b1/c1/readings/d-reading.txt` ecfb97fd)

- **0 STOP.** The 32 vector moves 8.1 d predicts (part-e.tsv's EE1 31 and DE3 `semantics/scopes/ea0007/0005`) are NOTEs,
  each by its `admit-v13.tsv` part-e.tsv row; their key, ref and now are equal, line for line, to the first taking's 32
  STOP lines. FF4 `0002` and FF5 `0004` are unmoved, as 8.1 d says. 32 vector rows move against `$REF/d`, no other.
- D42 `ee0097`, `ee0111`, `ee0147` stay `classified-divergence|error: SyntaxError`.
- Bundle probes: 113 NOTEs (84 `probes.tsv`, 29 `probe-msgs.tsv`); V046 `undefined` -> `THROWS SyntaxError: Identifier
  'x' has already been declared`; V010, V015, V039, V041, V042 unmoved.
- B-1 probes: 84 MATCH; 105a's two (`ff2-arrow-destructured`, `blockargs-arrow-non-simple-after`) equal to the reference;
  108a's nine move to their manifest answers (INFO under 99a), the five `ff6-*-newtarget` among them (109a).
- Snippets: 82 of 82 rows and files equal to `$REF/d`; 110a's DIAG rows unmoved (`s12-function-kinds`, `s12-blockargs`,
  `s12-eval-scopes` cmp-equal) (94a).
- Against the first taking: rows.tsv byte-equal (2495338a); check-step.txt equal except the head, the SUMMARY and the
  32 STOP -> NOTE lines; equal, except the head, to fix 7's dry reading `v13/work/fix7-dry-r2/d/check-step.txt`.

### 4.5 The e steps against 8.1 e (`b1/c1/readings/e-*-reading.txt`)

| Step | Reading | Statuses here = `$REF` | rows.tsv against `$REF` |
|---|---|---|---|
| e-eval-neg | f7b207e9 | 660 passed / 34 skipped / 0 failed (694) | byte-equal (5321421e); 0 moved |
| e-annexb-neg | c564f004 | 1999 / 99 / 4 (2102); the same 4 failed keys | byte-equal (b4c9c12e); 0 moved |
| e-class-neg | b23abd97 | 5144 / 747 / 33 (5924); the same 33 failed keys | byte-equal (da520194); 0 moved |

0 STOP, 0 NOTE, 0 INFO in each. run_test262 rc 1 at e-annexb-neg and e-class-neg means failures among the verdicts,
which are the reference's.

## 5. Commit 1 (log 22:13:15Z-22:15Z)

- **Order chosen:** the brief's item 6 names `commit-candidate-v13.sh` for the fast-forward, label map and bundle, and
  `backup-v13.sh` for the push. So commit-candidate ran with `--no-backup`, after the backup's hygiene had passed on the
  staged records (`backup-v13.sh --no-push` rc 0, `b1/notes/RB-5a-1t-backup/hygiene-no-push-1.txt`), so that nothing
  moved if hygiene failed; the push followed by hand, carrying the label map and the commit-candidate log.
- `commit-candidate-v13.sh b1/c1 b5e6096c... 783e5759... d5a9b28d... b1/c1/message-1.txt b1/c1/paths.txt
  b1/c1/deleted.txt --no-backup` (exact text in the log), after the (xxxv) pair: **rc 0, `COMMIT-CANDIDATE OK`**
  (`b1/c1/commit-candidate.txt` 9af95624).
  - Every step rc 0, hashes, env (424423fb, commit id 1, one `A3_PREV`, no allow file) and the last exit lines OK.
  - Path guard, greps, msgcheck, frozen blobs and Frontend freeze OK.
  - **Label map** written and hashed before the fast-forward: `b1/c1/label-map.txt` ec12c563, every step to itself,
    **`c -> c`** (90a did not apply); `label-map.sha256` 53a61768, `-c` OK.
  - `git merge --ff-only`: `sjl-15-5` = **b5e6096cef83e0429d0048ac8281abc8a9d6b62d**; worktree `status --porcelain
    --ignored` 0 lines; `/home/user/broiler.js` main still 18345e2b, porcelain 0.
  - Bundle `b1/bundle/sjl-15-5.bundle` **f09a9c25** (497796621 bytes), verified, head b5e6096c.
- Cont batch (22:15Z): `label-map.txt` (listed before commit 1a's first step, as README requires), `label-map.sha256`,
  `commit-candidate.txt`, the seven readings, the backup message, its file list, the first hygiene output and the
  pin-check output; HASHCHECK OK 14 of 14; cont-check OK 59ec9661 (164).

## 6. Procedure points and departures

- **One DEPARTURE** was written, at the time: 18:55:20Z, the move-aside (section 2).
- **(xxxv):** every by-hand v13 call (launch, cleanup, pathguard, greps, commit-candidate, backup, live, cont-check,
  dep, every HASHCHECK) was preceded in the same shell call by `bash <abs>/lib-v13.sh v13c <abs>/lib-v13.sh && bash
  <abs>/lib-v13.sh v13c <abs>/<script>`. For lib's own functions (HASHCHECK, cont-check, dep) the second check is
  `lib-v13.sh` again, as the fix-7 closer did; for `live` it is `procs-v13.py`. `lib-v13.sh` read e241fd1c at every
  check (`actions-v13.log`).
- **(xxxvi):** label `c1r-<step>`; each LAUNCH line states its run form (`bash -c "$CMD"`) before the launch.
- **running-stages first column** `RB-5a` (section 1): a reading, forced by prestart's check of `B1_STAGE`.
- **commit-candidate `--no-backup`** (section 5): an option of the script; the hygiene check ran before anything moved.
- **Waits.** Several background wait loops of my own were stopped by the tool's time limit while c1r-d ran; they only
  read `launch-events.log` (no v13 call, no write). No process was killed by hand.
- **The c1r-d gate** waited 61 s at load1 2.59, right after c1r-c's cleanup and my reading of step c; it held as designed.

## 7. Backup and final state

**The backup (log 22:15Z-22:16:18Z; records in `b1/notes/RB-5a-1t-backup/`):**
1. Message `backup-message.txt` (subject `SJL-15: `, body, blank line, `trailers.txt`'s two lines appended by `cat`).
2. 186 files staged to `BACKUP_SRC` by `cp -p` (inline loop, no script file): `files.txt` (177) and `files-2.txt` (9);
   sums `staged-sha256.txt`. They hold:
   - this stage's commit-folder records (commit id, message, declared lists, `pathguard-2.txt`, `greps-2.txt`,
     `commit-candidate.txt`, `label-map.txt`, `label-map.sha256`);
   - each of the seven steps' `hashes.txt`, `check-step.*`, `env.txt`, `archive.txt`, `freeze.txt`,
     `warnings-check.txt`, the step's own result files, and its run-step, watchdog, gate and script-check logs;
   - the seven readings and the first taking's file list;
   - **RB-5a-1r's final report (c5885726) and its whole stage log (63 lines, 088f0acd)** (item (f));
   - **fix 7's records**: `v13-fix7-report.md`, `v13-fix7-wf-output.md`, `v13-fix7-actions.log`, `v13-fix7-reviews.md`,
     `fix7-stray-removed-20261213.sha256`, the 112a text, the v13 list, MANIFEST, spec, README, `mk-admit-v13.py`,
     `admit-v13.tsv`, the 424423fb self-test transcript, the kept lists 8c9058dd and e93d85b0, and `v13/work/fix7-edit`,
     `fix7-harness`, `fix7-review-patterns` and `fix7-close`. **Not** `v13/work/fix7-close/v13-fix7-report.fixer.md`
     (ruling (xxxviii)); `selftest-v13.sh` is not staged either (its placeholder fixture line);
   - this stage's log and this report as they stood at 22:15Z, the pin-check output, the prestart log, `plan.md` and
     the cont list (59ec9661).
3. Hygiene: `backup-v13.sh --no-push` rc 0 `hygiene OK`, before commit-candidate (`hygiene-no-push-1.txt`, 177 files) and
   again before the push (`hygiene-no-push-2.txt`, 186 files).
4. ls-remote before the push: **4d452454c424c8afdbe2d37eff88c00f50007548**, as expected.
5. Push: `backup-v13.sh <message>` rc 0 (`backup-push.txt`): backup commit **a14c2aa33d3219b0e5ef031f4a74bb319a7b5214**
   (tree a97c7fb1, 186 files; parents 4d452454 and **b5e6096c**, the new `sjl-15-5` head), fast-forward
   4d452454..a14c2aa3. ls-remote after: a14c2aa3. `plan.md` gained the line `2026-12-13T22:16:00Z backup pushed: ...`.
   The staged files were unchanged at the push; the staging folder was removed. This was the only push.

**Not in the backup:** this report's section 7 and the stage log's lines from the push on (22:16Z) exist only on local
disk; the next backup should carry this report and the whole `RB-5a-1t-actions.log` as they then stand.

**Final state (log 22:16:18Z):**

| Item | State |
|---|---|
| `sjl-15-5` | **b5e6096cef83e0429d0048ac8281abc8a9d6b62d** (commit 1), worktree clean (`--ignored` 0 lines) |
| main checkout | 18345e2b, porcelain 0 |
| gated.txt | `none 2026-12-13T22:12:36Z` |
| running-stages.txt | `none 2026-12-13T22:16:18Z` |
| live and processes | `live` rc 0; no dotnet, MSBuild, VBCSCompiler, run_test262 or v13 process |
| /tmp and telemetry | NuGet* 0; TelemetryStorageService entries 0 |
| build and suite | absent; /home/user 49840 MiB free (the bundle, 475 MiB, is new) |
| cont list | 59ec9661 (164 entries), cont-check OK |
| backup branch | a14c2aa3 |
| bundle | `b1/bundle/sjl-15-5.bundle` f09a9c25, head b5e6096c |

No PR, no CI; `sjl-15-5` was never pushed. No working file of `/home/user/broiler.js` was edited. No environment value
was printed or written.

## 8. For the session (not owner points)

1. **Commit 1a's preconditions now stand:** `label-map.txt` (ec12c563) is listed in the cont list; commit 1a's allow file
   (design 8.4, one step-c row `['Failed']` -> `['Passed']`) copies its previous answer from `b1/c1/c/rows.tsv` (the label
   map's `c`), which reads `['Failed']` for the 93a test.
2. **The timing test's three takings at commit 1** (first taking Failed 8.1x, its 35c rerun Passed, this taking Passed):
   recorded for 90a's scope; no reading was needed here.
3. **The first taking's records** are kept in `b1/c1-taking1-111a/` and read by no script.
4. **The e steps ran 1.37x to 1.46x slower than at the reference** (runs.tsv), with no effect on any result.

## 9. Corrections after review (fixer, 2026-12-13T22:25Z; sections 1-8 above are not edited)

Three read-only reviews found no blocking point and nothing that affects a gated result. These hold, and the stage log
carries them as CORRECTION lines 1-6 at 22:25:21Z:

1. **Section 6, (xxxv):** the claim that every by-hand call was paired, `live` included, is not borne out at log line 5
   (18:55:51Z). `actions-v13.log` has no lib+procs-v13.py pair between 18:55:34Z and 22:14:26Z, and `live()` writes no
   line of its own. So either `live` ran there without its pair (a (xxxv) gap), or line 5's `live ''` repeats the
   18:55:34Z reading. The session must record which. No gated run was affected.
2. **Section 6, Waits:** "Several" has no count in any file. The implementer's return message gave six. All were
   read-only polls of `launch-events.log` during c1r-d, and none survives (ps at 22:25Z). Whether they count against the
   MACHINE RULE is for the session to decide.
3. **Sections 1 and 6, running-stages:** the first column `RB-5a` was recorded at the time as a reading, not as a
   DEPARTURE. The row's full text was not kept, only the file's sha256 50fe0236, and that file has since been
   overwritten. The quotation in section 1 is elided.
4. **Section 4.4, snippets:** 110a's four DIAG rows are `ba-arrow-non-simple-after` (s12-blockargs.js),
   `fk-arrow-simple` and `fk-arrow-non-simple` (s12-function-kinds.js), and `es-parameter-against-var`
   (s12-eval-scopes.js). Line 89 of `d-reading.txt` names only the three files and is left unedited. The result stands.
5. **Backup message** (a14c2aa3, not amended): "passed at its first taking" means the first run of RB-5a-1t, as in
   section 4.3.
6. **Section 7, "Not in the backup":** besides this report and the log, four files are not in cont list 59ec9661:
   `RB-5a-1t-backup/backup-push.txt`, `hygiene-no-push-2.txt` and `staged-sha256.txt`, which are not in the backup
   either, and `files-2.txt`, which is in the backup. The next stage should list them with HASHCHECK and back them up.
   Log lines 47-48 carry the times they were written; the actions ran at 22:15:44Z-22:16:00Z. Of fix 7's records, the
   dry-reading outputs and the pre-fix-7/7c snapshots are not in the backup; only their file lists are.
