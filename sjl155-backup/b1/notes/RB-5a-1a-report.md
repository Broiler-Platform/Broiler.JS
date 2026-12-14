# SJL-15.5 B-1 redo, stage RB-5a, commit 1a (RB-5a-1a): implementer's report (2026-12-13/14)

**Result: commit 1a is made.** The candidate o1a `153e42e839986edf8baab686a89ad783b28e78cd` (tree `d4c20efe`, parent
commit 1 `b5e6096c`) carries design-1-1c section 4's diff exactly, in one file. Its one development check was clean
and equal to commit 1's last. All seven gated steps were taken under the v13 list `424423fb` and are clean (every
`check-step.rc` 0, no STOP line). `commit-candidate-v13.sh` fast-forwarded `sjl-15-5` from b5e6096c to o1a (the gated
object; never amended, no new commit object). It wrote the label map first and remade the bundle. The backup was then
pushed (section 9). No stop fired and no owner question was drafted, so NEXT_Q stays **Q-155-70**.

- Steps a, b, d, e-eval-neg, e-annexb-neg and e-class-neg match commit 1's, as 8.2 predicts. Each `rows.tsv` is
  byte-equal to commit 1's, and no row moves against commit 1.
- Step c has exactly one move against commit 1. The revised test goes `['Failed']` -> `['Passed']`, allowed by the
  allow file's one row (8.4). Nothing else moves. `c/rows.tsv` is now byte-equal to `$REF/c/rows.tsv`.
- The timing test passed at its first run (16.008 s). So 90a was not invoked and the label map reads `c -> c`.

Every figure below comes from the file named beside it. Paths are relative to `s155/` unless absolute. The stage log is
`b1/notes/RB-5a-1a-actions.log`. The V13CHECK, HASHCHECK and launch records are in `b1/notes/actions-v13.log` and
`b1/logs-v13/`.

## 1. Re-entry and running-stages (log 22:32Z-22:33:34Z)

| Check | Result |
|---|---|
| broiler.js | main 18345e2b, porcelain 0, worktrees 2 |
| Worktree `/home/user/js-sjl155` | [sjl-15-5] b5e6096c (commit 1), `status --porcelain --ignored` 0 lines |
| b5e6096c | a commit, tree d5a9b28d, parent 783e5759 |
| Broiler.VM | 731c0afc, porcelain 0 |
| v13 list | 424423fb, `-c` OK, 26 entries; v13 MANIFEST 4dcf46da `-c` OK |
| (xxxv) pairs | lib+lib, lib+config, lib+procs, lib+launch: rc 0 |
| pin-check | rc 0, 12 PIN OK (`b1/notes/RB-5a-1a-pin-check-20261213.txt` 8c2971c0) |
| `$REF/MANIFEST.sha256` | 93158930, `-c` OK |
| cont-check | OK, 59ec9661 (164 entries) |
| live / gated.txt / running-stages | `''` / `none 2026-12-13T22:12:36Z` / `none 2026-12-13T22:16:18Z` |
| Load, disk | load1 0.01; /home/user 49830 MiB, /dev/shm 16088 MiB; build tree and suite absent |
| RB-5a-1t's close records | report 9088249d, log 02115b7a (60 lines), backup-push.txt ea9d6d2c, hygiene-no-push-2.txt afdf42a9, staged-sha256.txt 2254b593, files-2.txt f0f067b5 |

The sdk version (10.0.405) was read by `/root/.dotnet/dotnet --version` run directly in the session's shell, outside
`dotnet_env`. Afterwards `/root/.dotnet/TelemetryStorageService` was empty, no file under `/root/.dotnet` was newer than
20:57Z, and there was no `/tmp/NuGet*`. The call was recorded in the log line at the time and not repeated (section 8).

**running-stages.txt** (22:33:34Z): one row whose first column is `RB-5a` (= `B1_STAGE`, ruling (xxxix)(3)). Its text
names RB-5a-1a, and the log line quotes the whole row (sha256 in that line).

## 2. First cont batch: RB-5a-1t's close records (log 22:33:50Z)

The batch was taken under ruling (xxxix)(4) and RB-5a-1t's CORRECTION 6. It lists six records:

- `b1/notes/RB-5a-1t-backup/backup-push.txt` ea9d6d2c
- `hygiene-no-push-2.txt` afdf42a9
- `staged-sha256.txt` 2254b593
- `files-2.txt` f0f067b5
- `b1/notes/RB-5a-1t-report.md` 9088249d
- `b1/notes/RB-5a-1t-actions.log` 02115b7a (whole, 60 lines)

Before the batch: the (xxxv) pairs, cont-check OK 59ec9661, and live `''`. After it: cont-check OK **ae791ae0** (170),
and HASHCHECK OK 6 of 6, each after its own pair. The backup carries all six (section 9).

## 3. Candidate o1a (log 22:35Z-22:36Z)

**How it was built.** It was built as o1 was, with `mk-tree-v13.py` (index-free, no worktree write; spec 5.3).

1. **Source file.** `b1/c1a/src/Broiler.JS/Broiler.JavaScript.Compiler.Tests/PropertyStoreCacheTests.cs` (29da2ba8) was
   made from `git show b5e6096c:<path>` (blob 42918221, unchanged since 783e5759). An inline `python3 -I` heredoc (no
   script file) took design-1-1c.md (6f9cd11a) lines 464-475, the section 4 diff body as it stands, with
   `<date of the candidate>` read as **2026-12-13** (the candidate's UTC date). It replaced the 7 old lines with the 11
   new ones; the old block was found exactly once.
2. **Line ends.** Design 4 says "The file's line ends are LF". That holds for lines 1-391, which contain the hunk
   (L313-326). Lines 392-1068 of the file end in CRLF (677 lines) at 783e5759 and at b5e6096c. The 5 new lines are LF,
   like their neighbours, and the 677 CRLF lines are unchanged. This is recorded as a reading at the time: the change is
   section 4's diff exactly, not a deviation.
3. **Records.**
   - `b1/c1a/message-1a.txt` 194a5da5 is design 5.2's lines 524-530, a blank line, then `trailers.txt`'s two lines
     appended by `cat`.
   - `paths.txt` d74433ed (the one declared path); `deleted.txt` empty; `src-sums-o1a.txt` 79262e44.
4. **The call.** The (xxxv) pairs lib+lib and lib+mk-tree came first, and `sha256sum -c` gave "1 OK" in the same second.
   The call was `bash lib-v13.sh clean-env - python3 -I mk-tree-v13.py --repo /home/user/js-sjl155 --parent b5e6096c...
   --src ... --sums ... --paths ... --deleted ... --message b1/c1a/message-1a.txt`. It returned rc 0 at 22:35:03Z, with
   output `b1/c1a/mk-tree-o1a.txt` 2fad3387.

**Result.** o1a = **153e42e839986edf8baab686a89ad783b28e78cd**, tree **d4c20efec811f1aef64fc2ea81841cd0a9fe577f**, one
parent b5e6096c, dangling until the commit.

- Its message is `cmp`-equal to `message-1a.txt`.
- `b1/c1a/o1a.diff` 13e8e0ea (20 lines): 1 file `M`, 5+ 1-, mode 100644. Its lines 8-19 are `cmp`-equal to design lines
  464-475 with the date put in.

**Guards (log 22:36Z).**
- `pathguard-v13.sh` (no `--folder`, as at commit 1): rc 0, "1 changed, 1 declared (incl. 0 deleted)". Output
  `b1/c1a/pathguard-1.txt` 50a2e9f8.
- `greps-v13.sh` (default folder): rc 0, all five `none`. Output `greps-1.txt` d37857b3; the test file's added lines are
  in the three added-line greps.
- `msgcheck-v13.sh`: rc 0. Output `msgcheck-1.txt` e1302130.

`sjl-15-5` and the worktree stayed at b5e6096c until the commit. Object writes went to the shared store, as ruling (xxx)
allows.

## 4. Development check (spec 5.1; log 22:36Z-22:42Z)

`B1_LABEL=c1a-dev1` follows ruling (xxxvi)'s `c1a-dev<n>`. The **launch label is `dev-c1a-dev1`** because
`run-step-v13.sh` L62 requires `dev-<B1_LABEL>` for step `dev`, as with `dev-c1-dev1..4`. The out folder was
`b1/dev/c1a-dev1`, with `B1_DEV_SNIPPETS` snippets-d-82 and `B1_PROBES` b1probes-86 as at c1-dev4. Cleanup came first
(`--plan`, then rc 0). The run form was stated in the LAUNCH line.

- **Run.** Gate PASS 22:36:20Z load1=0.08; exit rc=0 22:41:07Z; runs.tsv wall 286.4 s, maxrss 818 MB.
  `hashes.txt` 34e9e5f9 `-c` OK; build warnings 0.
- **devcheck** (each with its pair, `clean-env`, the 110a corrected expected file 12922642 and B1REF_LIST at HASHCHECK OK,
  the 105a options and `--commit-id 1a`): rc 0 **`Result: CLEAN`** (`b1/dev/c1a-dev1-devcheck.txt` d1c62495).
  - 13 DECISIVE and 47 EXPECT rows EQUAL; 11 DIAG rows recorded, 110a's four among them.
  - B-1 probes: 84 MATCH, 0 DIFF, and 2 EQUAL to the reference (105a).
  - Its body is equal line for line to c1-dev4's (c1118040), apart from the three head lines.
- **devcmp** `--this b1/dev/c1a-dev1 --earlier b1/dev/c1-dev4`: rc 0 **`DEVCMP EQUAL`**. 89 files are EQUAL with
  substitutions 1 and 2 only (`c1a-dev1-devcmp.txt` c78db838). c1-dev4 is commit 1's last development check.
- One clean check; spec 5.1 needs no second. Cleanup rc 0 afterwards.

## 5. Allow file, commit id, cont batch (log 22:42Z)

- **`b1/c1a/commit-id.txt`** 70b84082: `1a<TAB>153e42e8...` (one line).
- **`b1/c1a/allow-prev.txt`** ca069810 (spec 2.2's place): design 8.4's one row, written before the first gated step:
  `c TAB c|Broiler.JavaScript.Compiler.Tests|Broiler.JavaScript.Compiler.Tests.PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype TAB ['Failed'] TAB ['Passed'] TAB design-1-1c.md 8.2 (48d; 93a)`.
  - The previous answer was copied by `awk` from `b1/c1/c/rows.tsv` (a9ce3026, at its hashes; label map c -> c). It reads
    `['Failed']`, as 8.4 predicts.
  - The file is `cmp`-equal to 8.4's row text read mechanically: `\|` read as `|`, backticks dropped, `TAB` as a tab.
  - `check-step-v13.py allow-check`: rc 0, `ALLOW OK ... rows=1` (`allow-check-1.txt` 0d84af05).
- **Cont batch** 22:42:29Z (17 files): commit-id, allow file and check, o1a's build records, guards, c1a-dev1's
  `hashes.txt`, devcheck and devcmp, and the pin-check output. Result: cont-check OK **03a66fa2** (187), and HASHCHECK OK
  18 of 18, commit 1's `label-map.txt` (ec12c563, listed 22:14:26Z) included.
- c1a-a's `env.txt` reads "A3_ALLOW listed by 2026-12-13T22:43:04Z (cont-recorded), the commit's first launch
  2026-12-13T22:43:04Z".

## 6. The seven gated steps (one at a time; cleanup after each)

**Launch form.** Each step was launched with the text below, `<s>` being the step. The text was held in a shell variable
and run as `bash -c "$CMD"` in the same Bash call, right after the LAUNCH line that states this run form and quotes the
exact text (ruling (xxxvi)). The (xxxv) pair `lib-v13.sh v13c lib-v13.sh && lib-v13.sh v13c launch-v13.sh` came first in
the same call.

```
cd /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155 && env -u A3_PREV_LABEL -u A3_A_LABEL -u B1_LABEL -u B1_DEV_SNIPPETS B1_LIST_SHA256=424423fbed604c2e1a24c3040d85f17654c0d66e4bfb0082e644a3ae7df6d686 B1_STAGE=RB-5a A3_PREV=/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/c1 A3_ALLOW=/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/c1a/allow-prev.txt B1_COMMIT_ID=1a B1_PROBES=/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/inputs/b1probes-86 B1_SNIPPETS=/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/inputs/snippets-d-82 bash /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/scripts/launch-v13.sh c1a-<s> <s> 153e42e839986edf8baab686a89ad783b28e78cd /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/c1a/<s>
```

**Waits (ruling (xxxix)).** Each run was waited on in the foreground with
`timeout 590 tail --pid=<the detached launcher's pid> -f /dev/null`. When a run took longer, the same command was
issued again, one call after another. There was no loop, no poll and no background process. The calls per step were
1 (dev, a, b, c, e-eval-neg), 5 (d), 3 (e-annexb-neg) and 7 (e-class-neg); every time is in the log.

| Step | gate PASS (`gate.log`) / exit (`launch-events.log`) | runs.tsv | hashes.txt (`-c` OK) | check-step.txt | SUMMARY | rows.tsv |
|---|---|---|---|---|---|---|
| a | 22:43:04 load1=0.26 / 22:48:01 rc 0 | wall 296.1 s, maxrss 1460 MB | c8e82eac | 6ff75e66 | `stop=0 note=1372 rows=213926 rc=0` | 81672020 = commit 1 |
| b | 22:48:56 load1=0.65 / 22:54:12 rc 0 | wall 315.4 s, maxrss 818 MB | ed9229a6 | 37723097 | `stop=0 note=698 rows=107196 rc=0` | 11ca1730 = commit 1 |
| c | 22:55:13 load1=0.81 / 22:58:47 rc 0 | wall 212.9 s, maxrss 1276 MB | e55a9a8c | a9531345 | `stop=0 note=1 rows=7552 rc=0` | 94df923a = `$REF/c` |
| d | 23:00:47 load1=0.92 checks=7 (HELD 22:59:36, WAIT load1=2.97) / 23:46:40 rc 0 | wall 2753.4 s, maxrss 818 MB | e25b403a | 19001a29 | `stop=0 note=145 rows=111716 rc=0` | 2495338a = commit 1 |
| e-eval-neg | 23:47:29 load1=0.58 / 23:56:25 rc 0 | wall 535.2 s, maxrss 992 MB | d8e6054a | 6baff1ee | `stop=0 note=0 rows=694 rc=0` | 5321421e = commit 1 = `$REF` |
| e-annexb-neg | 23:57:03 load1=0.71 / 12-14 00:23:39 rc 0 | wall 1595.9 s, maxrss 926 MB | 122ccabf | 36731040 | `stop=0 note=0 rows=2102 rc=0` | b4c9c12e = commit 1 = `$REF` |
| e-class-neg | 12-14 00:24:19 load1=0.75 / 01:32:13 rc 0 | wall 4073.8 s, maxrss 818 MB | 9ecb2f92 | 3a0b3b8e | `stop=0 note=0 rows=5924 rc=0` | da520194 = commit 1 = `$REF` |

**Common to all seven:**
- `WARNINGS ... new=0`.
- Freeze OK: 4 frozen blobs OK, the 12-08 file `absent-before-the-merge` (97a), Frontend freeze OK.
- `env.txt` names label `c1a-<step>`, `B1_LIST_SHA256=424423fb...`, `commit id 1a` (commit-id.txt 70b84082), `A3_PREV`
  b1/c1, `A3_ALLOW sha256 ca069810`, and parent b5e6096c = the previous folders' commit.
- run-step `END rc=0`; cleanup rc 0 after each.
- Watchdog `FLAG near-constant` at every step (peaks 1664, 2032, 1769, 1728, 1612, 1613, 1616 MiB against 1600): recorded
  only, ruling (xxviii).

### 6.1 Step a (`b1/c1a/readings/a-reading.txt` 6fc86ed7)

- `rows.tsv` and `check-stops.tsv` are byte-equal to commit 1's.
- `check-step.txt` is equal line for line apart from its `#` head (prev = b1/c1/a, the allow file). Its 1372 NOTEs are
  commit 1's own moves against the reference.
- 0 lines against the previous commit.

### 6.2 Step b (`b1/c1a/readings/b-reading.txt` 9d96f12a)

- Byte-equal to commit 1's: `rows.tsv`, `check-stops.tsv`, `classify-ref(-k).txt`, the four codes files, `tests.rc` (the
  four projects rc 0) and `build-warnings.txt`.
- `check-step.txt` is equal apart from its head.
- New at 1a: `classify-prev(-k)` against commit 1, with 0 unclassified.
- `parse-corpus-d1.tsv.gz` differs only in its 5 `#% assembly` build-id lines, as between commit 1's two takings.

### 6.3 Step c against 8.2 and 8.4 (`b1/c1a/readings/c-reading.txt` 5e6a2c2d)

- **Exactly one line besides SUMMARY:** `NOTE c c|...PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype
  prev=['Failed'] now=['Passed'] (against the previous commit, allowed (.../b1/c1a/allow-prev.txt:1))`.
- `rows.tsv` (94df923a) differs from commit 1's (a9ce3026) in exactly that row (line 1226). It is byte-equal to
  `$REF/c/rows.tsv`, so nothing moves against the reference, and 93a's admission is no longer used.
- tests.rc: Compiler 0, Parser 0, Integration 0.
- The timing test `ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount` **passed at its first run** (`c/timing.txt`:
  `outcome=Passed duration=00:00:16.0080000`). So there was no 35c rerun, no `b1/c1a/c-35c` and no `c/STEPC.txt`; 90a
  was not invoked.

### 6.4 Step d (`b1/c1a/readings/d-reading.txt` 7d89a1d4)

- `rows.tsv` (2495338a) and `check-stops.tsv` are byte-equal to commit 1's.
- `check-step.txt` is equal apart from its head and the two 105a INFO lines (`ff2-arrow-destructured`,
  `blockargs-arrow-non-simple-after`). Their only change is `; commit 1)` -> `; commit 1a)`; both are still EQUAL to the
  reference.
- The 145 NOTEs (32 `d|vec`, 113 `d|probe`) are commit 1's moves against the reference.
- All 82 snippet output files are equal to `$REF/d`'s.
- 0 lines against the previous commit.
- c1a-d's gate waited 71 s (WAIT load1=2.97 at 22:59:36Z, right after c1a-c's cleanup and its reading) and held as
  designed.

### 6.5 The e steps (`b1/c1a/readings/e-*-reading.txt`)

| Step | Reading | Statuses | rows.tsv |
|---|---|---|---|
| e-eval-neg | a6309651 | 660 passed / 34 skipped / 0 failed (694) | byte-equal to commit 1's and `$REF`'s (5321421e) |
| e-annexb-neg | 1b46379f | 1999 / 99 / 4 (2102); the reference's same 4 failed keys | byte-equal (b4c9c12e) |
| e-class-neg | 908b4236 | 5144 / 747 / 33 (5924); the reference's same 33 failed keys | byte-equal (da520194) |

Each has 0 STOP, 0 NOTE and 0 INFO.

## 7. Commit 1a (log 01:33Z-01:34Z)

- **Order**, as RB-5a-1t's:
  1. Backup message and staging.
  2. `backup-v13.sh --no-push` hygiene: rc 0 `hygiene OK`, 143 files (`b1/notes/RB-5a-1a-backup/hygiene-no-push-1.txt`).
  3. `commit-candidate-v13.sh` with `--no-backup`.
  4. The push by hand.
- **The call**, after its pair: `commit-candidate-v13.sh b1/c1a 153e42e8... b5e6096c... d4c20efe... b1/c1a/message-1a.txt
  b1/c1a/paths.txt b1/c1a/deleted.txt --no-backup` (exact text in the log). It returned **rc 0, `COMMIT-CANDIDATE OK`**
  (`b1/c1a/commit-candidate.txt` b8fc189e).
  - Every step rc 0, hashes, env and exit lines OK, with one `A3_PREV` and one allow-file sum (ca069810, the file still
    at it).
  - Path guard ("1 changed, 1 declared"), greps, msgcheck, frozen blobs and Frontend freeze OK.
  - **Label map** written and hashed before the fast-forward: `b1/c1a/label-map.txt` ec12c563, every step to itself,
    **`c -> c`**; `label-map.sha256` c88ee46e, `-c` OK.
  - `git merge --ff-only` ("Updating b5e6096c..153e42e8 Fast-forward"): `sjl-15-5` =
    **153e42e839986edf8baab686a89ad783b28e78cd**. Worktree `status --porcelain --ignored` 0 lines; main 18345e2b,
    porcelain 0.
  - Bundle `b1/bundle/sjl-15-5.bundle` **bdb8f568** (497793423 bytes), verified, one ref `refs/heads/sjl-15-5` 153e42e8.
- **Cont batch** 01:34:06Z: `label-map.txt` (listed before the next commit's first step), `label-map.sha256`,
  `commit-candidate.txt`, the seven readings, the backup message, its file list, the first staged sums and the first
  hygiene output. HASHCHECK OK 14 of 14; cont-check OK **325ab2f4** (201).

## 8. Procedure points (not owner points)

- **DEPARTURE lines:** none were written; no `lib-v13.sh dep` call was needed.
- **(xxxv):** every by-hand v13 call was preceded in the same shell call by
  `bash <abs>/lib-v13.sh v13c <abs>/lib-v13.sh && bash <abs>/lib-v13.sh v13c <abs>/<script>`. This covers launch,
  cleanup, pathguard, greps, msgcheck, mk-tree, devcheck, devcmp, check-step allow-check, commit-candidate, backup, and
  `--pin-check` (with launch). For lib's own functions (HASHCHECK, cont-check, live, clean-env) the second check was
  lib again; for `live`, procs-v13.py was checked as well. `actions-v13.log` from this stage's first line (L2270) shows
  0 FAIL, 0 REFUSED and 0 DEPARTURE lines, and `lib-v13.sh` read e241fd1c at every check.
- **(xxxvi):** labels `c1a-<step>`, and `dev-c1a-dev1` for the development check (run-step's rule, section 4). Each
  LAUNCH line states its run form before the launch. One LAUNCH result line (22:36:20Z) quoted the old last
  launch-events line, read before the detached launcher wrote its start line; a CORRECTION line follows it in the log.
- **(xxxix):** waits in the foreground only (section 6). running-stages first column `RB-5a`, with the text naming
  RB-5a-1a. The first cont batch held RB-5a-1t's close records.
- **MACHINE RULE:** one gated run at a time. Between a launch and its exit, only the foreground `tail --pid` wait ran.
  Readings, cleanups and cont batches ran between runs.
- **By-hand dotnet call (section 1):** one `/root/.dotnet/dotnet --version` in the session's shell, at re-entry, outside
  `dotnet_env`. It wrote no telemetry or NuGet file that the checks found. It was recorded at the time and not repeated;
  it is noted here for the session.
- **Design reading (section 3):** design 4's "The file's line ends are LF" holds for the hunk's region only; the file is
  mixed (L392-1068 CRLF). The change keeps every other byte, so it was not a deviation.
- **commit-candidate `--no-backup`:** an option of the script, used as at RB-5a-1t. The hygiene check ran before
  anything moved.

## 9. Backup and final state (log 01:34Z-01:37Z)

**The backup** (records in `b1/notes/RB-5a-1a-backup/`):
1. Message `backup-message.txt` a7077a8e: subject `SJL-15: `, body, blank line, then `trailers.txt`'s two lines appended
   by `cat`. It also says that the previous message's "passed at its first taking" meant the first run of RB-5a-1t
   (RB-5a-1t CORRECTION 5).
2. Staging: 151 files were staged to `BACKUP_SRC` by `cp -p` (inline loop, no script file), from `files.txt` (143) and
   `files-2.txt` (10, two of them copied again as they then stood). The sums are in `staged-sha256.txt`
   cd66c1e9. The files are:
   - commit 1a's folder records: commit id, allow file and its check, message, declared lists, source sums and file,
     mk-tree output, `o1a.diff`, path guard, greps, msgcheck, `commit-candidate.txt`, `label-map.txt`, `label-map.sha256`;
   - each step's `hashes.txt`, `check-step.*`, `env.txt`, `archive.txt`, `freeze.txt`, `warnings-check.txt`, its own result
     files, and its run-step, watchdog, gate and script-check logs;
   - the seven readings, and c1a-dev1's records with its devcheck and devcmp;
   - **RB-5a-1t's close records** (`backup-push.txt`, `hygiene-no-push-2.txt`, `staged-sha256.txt`, `files-2.txt`, final
     report 9088249d, whole log 02115b7a), as ruling (xxxix)(4) requires;
   - this stage's pin-check output, the prestart log, `plan.md`, the cont list (325ab2f4), and this log and report as they
     stood at 01:35Z.
3. Hygiene: `backup-v13.sh --no-push` returned rc 0 `hygiene OK` twice: before commit-candidate (143 files,
   `hygiene-no-push-1.txt`) and before the push (151 files, `hygiene-no-push-2.txt`).
4. ls-remote before the push: **a14c2aa33d3219b0e5ef031f4a74bb319a7b5214**, as expected.
5. Push: `backup-v13.sh <message>` rc 0 (`backup-push.txt` 922e5e40).
   - Backup commit **6bd270c351fe258d65189f0d869fbfb330e1c3cb**: tree 5e06bfd3 (151 files under `sjl155-backup/`, each blob's
     sha256 equal to `staged-sha256.txt`), parents a14c2aa3 and **153e42e8** (the new `sjl-15-5` head).
   - Fast-forward a14c2aa3..6bd270c3; ls-remote after: 6bd270c3.
   - `plan.md` gained the line `2026-12-14T01:36:13Z backup pushed: ...`.
   - The staged files were unchanged before and after the push, and the staging folder was removed. This was the only
     push.
6. Cont batch (01:36Z): `backup-push.txt`, `hygiene-no-push-2.txt`, `staged-sha256.txt` and `files-2.txt`. HASHCHECK OK 4 of
   4; cont-check OK **4bdcc409** (205).

**Not in the backup or the cont list:** this report's sections 9-10 and the stage log's lines from 01:35Z on exist only
on local disk. The next stage's first cont batch and backup should carry this report and the whole
`RB-5a-1a-actions.log` as they then stand, as ruling (xxxix)(4) did for RB-5a-1t.

**Final state (log 01:37Z):**

| Item | State |
|---|---|
| `sjl-15-5` | **153e42e839986edf8baab686a89ad783b28e78cd** (commit 1a; parent b5e6096c, commit 1); worktree clean (`--ignored` 0 lines) |
| main checkout | 18345e2b, porcelain 0 |
| gated.txt | `none 2026-12-14T01:32:13Z` |
| running-stages.txt | `none 2026-12-14T01:36:43Z` |
| live and processes | `live` rc 0 `''`; no dotnet, MSBuild, VBCSCompiler, run_test262, v13 or wait process |
| /tmp and telemetry | NuGet* 0; TelemetryStorageService entries 0 |
| build and suite | absent; /home/user 49755 MiB free |
| cont list | 4bdcc409 (205 entries), cont-check OK |
| backup branch | 6bd270c3 |
| bundle | `b1/bundle/sjl-15-5.bundle` bdb8f568, head 153e42e8 |

There was no PR and no CI, and `sjl-15-5` was never pushed. No working file of `/home/user/broiler.js` was edited. No
environment value was printed or written.

## 10. For the session (not owner points)

1. **Commit 2's preconditions:** `b1/c1a/label-map.txt` (ec12c563; every step to itself, `c -> c`) is listed in the
   cont list (01:34:06Z) before any later commit's first step. Commit 2's `A3_PREV` is `b1/c1a`. Commit 1a's
   `c/rows.tsv` equals the reference's (94df923a).
2. **The by-hand `dotnet --version`** at re-entry (sections 1 and 8) ran outside `dotnet_env`, in the session's shell.
   No file was found written. Whether to record it as a departure is for the session; later stages can read the sdk
   from a step's `logs/machine-before.txt` instead.
3. **Design 4's line-end sentence** holds for the hunk only; the file has 677 CRLF lines (L392-1068) at 783e5759. No
   change resulted; noted for any later edit of this file.
4. **Dev check label:** ruling (xxxvi)'s `c1a-dev<n>` is `B1_LABEL`. The launch label must be `dev-c1a-dev1`
   (run-step L62), as at commit 1.

## 11. Corrections (appended 2026-12-14T01:45:45Z, after review; sections 1-10 are not rewritten)

1. **Section 8, (xxxv):** the claim that every by-hand v13 call had its pair does not hold for two by-hand sourcings of
   `config-v13.sh` (01:35:46Z and 01:37:15Z, for the hygiene counts). Neither had the pair lib+config, and
   `actions-v13.log` has no V13CHECK in either second. config read b80deee2 at 22:33:06Z, and every later launch
   checked the whole list, so no gated result depends on them. No DEPARTURE line exists, and none can be added now.
   Whether they count as departures of RB-5a-1a is for the session to decide.
2. **Section 8, DEPARTURE lines and the by-hand dotnet call:** the sentence "no `lib-v13.sh dep` call was needed" is
   withdrawn. The `/root/.dotnet/dotnet --version` at 22:33:05Z ran in the session's shell, not in `dotnet_env`
   (spec-v13.md 1.2 item 4), and the shell had no telemetry opt-out set. An empty `TelemetryStorageService` shows only
   that no failed send was cached, not that nothing was sent. This is the session's ruling to make (section 10 item 2).
   No gated result depends on it.
3. **Section 8 and the log, `live`:** "pairs lib+procs-v13.py and lib+lib" means three checks: lib, procs-v13.py, lib.
   That is why the V13CHECK counts are one short of literal pairs.
4. **Section 8, MACHINE RULE:** besides the foreground `tail --pid` wait, each wait call also read
   `launch-events.log` once with a single `tail`. On a timed-out wait (rc 124), that read happened while the run was
   live. There was no loop, poll or background call.
5. **Close sums:** this section and the log's appended CORRECTION lines change both files' sums from 7c5f5f9a and
   5797fce9. The next stage lists the current versions.
