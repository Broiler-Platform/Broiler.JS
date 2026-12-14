# SJL-15.5 B-1 redo, stage RB-5-2b (B1_STAGE=RB-5), commit 2's gated steps: implementer's report (2026-12-14)

**Result: STOP at step b. Commit 2 is not made.** Step a (c2-a) was clean, as predicted. Step b (c2-b) ended rc 10
with two STOP rows that the allow file does not hold. Under ruling (xliv)(11) a step-b move for J000072 or J001979 is
a stop to the owner, and no allow row may be added after a run is seen. Owner question **Q-155-73** is drafted (section
5) and is not decided here.

- **Candidate:** o2r `5999dca4912f16ff1699e121a04c36545a2f4c4d` (tree `0081301c`, parent 153e42e8). It is unchanged
  and still dangling.
- **Branch:** `sjl-15-5` stays at commit 1a, `153e42e839986edf8baab686a89ad783b28e78cd`. No commit-candidate ran, and
  the branch was never pushed.
- **Steps taken:** c2-a (rc 0) and c2-b (rc 10). Steps c, d, e-eval-neg, e-annexb-neg and e-class-neg were **not
  launched**.
- **Checks left for commit 2:** unchanged at compile 4 and development 1 (the last). None was spent.
- **NEXT_Q:** Q-155-73, drafted. The next number after it is Q-155-74.

Paths are relative to `s155/` unless absolute. The stage log is `b1/notes/RB-5-2b-actions.log`. V13CHECK and
HASHCHECK lines are in `b1/notes/actions-v13.log` from line 3493 (07:27:24Z). Up to the report's writing they hold 151
V13CHECK OK and 39 HASHCHECK OK, with 0 FAIL, 0 REFUSED and no DEPARTURE line. lib-v13.sh read e241fd1c at every
check.

## 1. Re-entry (log line 2; 07:27:15Z-07:27:35Z)

| Check | Result |
|---|---|
| broiler.js | main 18345e2b, porcelain 0, worktrees 2 |
| Worktree `/home/user/js-sjl155` | [sjl-15-5] 153e42e8 (= sjl-15-5), `status --porcelain --ignored` 0 lines |
| o2r | a commit; tree 0081301c; one parent 153e42e8; in no branch; raw message `cmp`-equal to `b1/c2/message-2.txt` (4c7f6204); `b1/c2/src` -c OK against `src-sums-o2r.txt` (10) |
| Broiler.VM | 731c0afc, porcelain 0 |
| v13 list / MANIFEST / `$REF` MANIFEST | 424423fb -c OK (26) / 4dcf46da -c OK / 93158930 -c OK |
| (xl) checks | lib, lib, then cont-check OK 985126c1 (296); lib+config; lib, procs-v13.py, lib, then `live` rc 0 and empty; lib+launch, then `launch-v13.sh --pin-check` rc 0 |
| pin-check output | `b1/notes/RB-5-2b-pin-check-20261214.txt` 8c2971c0, byte-equal to RB-5-2a3's |
| gated.txt / running-stages | `none 2026-12-14T06:51:54Z` / `none 2026-12-14T07:16:20Z` |
| Processes, load, disk | no dotnet, MSBuild, VBCSCompiler, node, flock, tail or v13 process; load1 0.02; build tree and suite absent; /home/user 49234 MiB free, /dev/shm 16088 MiB; v13/tmp empty; no NuGet or telemetry files |
| Backup branch (ls-remote) | f346570d393299f1c456b3bcda8dc3d08aadc90d, as expected |

No by-hand dotnet or node was run. The SDK, 10.0.405, is read from `b1/c2/b/logs/machine-before.txt`.

## 2. S-7, the allow file and the first cont batch (log lines 3-5)

**S-7.** Two copies were made by `cp -p` before anything was rewritten:
- `running-stages.txt` as found, to `b1/notes/RB-5-2b-running-stages-8b7706c5.txt` (8b7706c5);
- `sjl-rest2/plan.md` as it stands, to `b1/notes/RB-5-2b-plan-8238eb21.md` (8238eb21).

The cont list as it stood was copied the same way to `b1/notes/RB-5-2b-cont-list-985126c1.txt` (985126c1).

**Allow file** `b1/c2/allow-prev.txt` (748a710d, nine lines). It holds exactly the brief's nine rows (ruling
(xliv)(11)) and is `cmp`-equal to amendment 9d99fb8f 5.3's nine tab rows. Three checks were made before it was listed:
- **Previous answers.** Each one equals commit 1a's `rows.tsv`: a L141 and L3933; d L38389, L38407, L38451, L198-200
  and L203. Each also equals `$REF`'s answer on the same line.
- **New answers.** Each one is admitted against `$REF` by the `admit-v13.tsv` row that names its key: L2134, L2136,
  L2138-2140, L2292-2294 and L2297. The row check is in `b1/c2/allow-rows-check.txt` (678b24d8, `RESULT OK`).
- **Form.** `check-step-v13.py allow-check` returned rc 0, `ALLOW OK ... rows=9` (`b1/c2/allow-check-1.txt`
  95f3e364).

The four probe rows' new answers also equal `b1/dev/c2-dev2/probes-bundle/answers.tsv` L113-115 and L118.

**Step b.** `b1/c1a/b/rows.tsv` L141 and L3933 already read `accepted` (the `b|dump` rows), so no b row was written,
as V-3 directs.

**First cont batch** (2026-12-14T07:28:43Z, 23 files, none listed before; V-2):
- RB-5-2a3's close files: its log 09eb531f (70 lines) and report 4d7c01eb (339 lines);
- the cont-list copy 985126c1, the plan copy 8238eb21 and the running-stages copy 8b7706c5;
- this stage's pin-check output;
- `b1/c2/commit-id.txt` a7918f7c, `paths.txt` a119e4cc, `deleted.txt` 43766a48 and `message-2.txt` 4c7f6204;
- the 10 `b1/c2/src` files;
- the allow file, its allow-check output and the row check.

Cont list after: **93bd2437** (319). HASHCHECK OK 23 of 23, each after its pair lib+lib.

`running-stages.txt` was then rewritten (07:29:04Z) with the first column `RB-5` and the text naming RB-5-2b; its sum is
a333bceb. A scratch path list, `b1/c2/batch1-files.tmp`, was written while the batch was prepared and removed before
it (log line 4).

## 3. c2-a: as predicted (log lines 7-9)

- **Launch.** Pair lib+launch-v13.sh at 07:29:2xZ, with the LAUNCH line written first (it states the run form and the
  exact text). `A3_PREV=b1/c1a`, `A3_ALLOW=b1/c2/allow-prev.txt`, `B1_COMMIT_ID=2`, b1probes-86, snippets-d-82,
  `B1_STAGE=RB-5`. launch-v13.sh's own stdout line: `launched c2-a (detached launcher pid 4574)`.
- **Wait.** One foreground `timeout 590 tail --pid=4574 -f /dev/null` returned rc 0 at 07:34:59Z, followed by one
  tail of launch-events.log.
- **Run** (launch-events.log L156-158; `runs.tsv`):
  - Start and gate PASS at 07:29:29Z (load1 0.16); exit rc=0 at 07:34:58Z. Wall 328.1 s, maxrss 1675 MB.
  - `b1/c2/a/hashes.txt` e260bbd1 -c OK (27). check-step.rc 0; `SUMMARY a stop=0 note=1376 rows=213926 rc=0`.
  - WARNINGS new=0; freeze OK, with the 12-08 file absent-before-the-merge.
  - env.txt: `A3_ALLOW listed by 2026-12-14T07:29:29Z (cont-recorded), the commit's first launch 2026-12-14T07:29:29Z`.
- **Reading** (`b1/c2/readings/a-reading.txt` 955aa50e):
  - `rows.tsv` (f3242ad8) differs from commit 1a's (81672020) in exactly two lines: L141 `a|K|J000072|sloppy` and
    L3933 `a|K|J001979|sloppy`, each `refused|...|Duplicate parameter name not allowed in this context` ->
    `accepted|-|-`.
  - check-step.txt adds four NOTEs to commit 1a's 1372: two against the reference (`admit-v13.tsv:2134`, `:2136`) and
    two against the previous commit (`allowed (allow-prev.txt:1)`, `:2`).
  - `check-stops.tsv` is byte-equal (empty).
  - This is design-2 4 step a exactly. **No stop.**
- Cleanup rc 0 afterwards (removed 1654 MiB and 238 MiB).

## 4. c2-b: STOP (log lines 10-14)

- **Launch.** As c2-a, with the label c2-b. launch-v13.sh's own stdout line: `launched c2-b (detached launcher pid
  6889)`.
- **Wait.** One foreground `timeout 590 tail --pid=6889 -f /dev/null` returned rc 0 at 07:42:11Z, followed by one tail.
- **Run** (launch-events.log L159-161; `runs.tsv`):
  - Start and gate PASS at 07:35:52Z (load1 0.79); exit rc=10 at 07:42:09Z. Wall 377.2 s, maxrss 818 MB.
  - `b1/c2/b/hashes.txt` -c OK (62). check-step.rc 10; `SUMMARY b stop=2 note=700 rows=107196 rc=10`.
  - tests.rc 0 for Compiler, Integration, Modules and Portable. WARNINGS new=0; freeze OK. Watchdog peak 2031 (FLAG,
    recorded only).
- **Reading** (`b1/c2/readings/b-reading.txt` 028d5010), against commit 1a's `b1/c1a/b`:
  - **Unchanged:** `rows.tsv` is byte-equal (so parser-sha256 is unchanged, as predicted). `tests.rc` and
    `build-warnings.txt` are byte-equal. The `# part C rows` lines are equal (699 P/dump, 673 K).
  - **Part C:** `classify-prev-k/unclassified.tsv` and `classify-ref-k/unclassified.tsv` each hold exactly two rows,
    `K J000072 sloppy` and `K J001979 sloppy`. Each reads base `refused Broiler.JavaScript.Runtime.JSException:SyntaxError`,
    after `accepted -`, with the reason "refused at the base, accepted after: no class admits it". At commit 1a both
    files had 0 rows.
  - **check-step.txt:** against the reference, two NOTEs admitted by `admit-v13.tsv:2135` and `:2137` (50a; 59a).
    Against commit 1a, two STOPs (`check-stops.tsv`, two rows):
    ```text
    STOP b b|unclassified|K|J000072|sloppy prev=refused Broiler.JavaScript.Runtime.JSException:SyntaxError now=accepted - (against the previous commit, not allowed; PREV_RULE admitted-and-predicted; no allow-file row names it with both answers)
    STOP b b|unclassified|K|J001979|sloppy prev=refused Broiler.JavaScript.Runtime.JSException:SyntaxError now=accepted - (against the previous commit, not allowed; PREV_RULE admitted-and-predicted; no allow-file row names it with both answers)
    ```
  - **The codes files:** `codes-K.tsv`, `codes-P.tsv` and `codes-ids.tsv` each lose exactly the two input variants
    (9718 -> 9716 lines). `b.dump.txt` differs only in its parse-corpus timing line.
- **Cause.** These are the same two K moves that step a showed and allowed, re-read by part C at step b.
  `check-step-v13.py` L940-973 keys each `unclassified.tsv` row as `b|unclassified|<entry>|<id>|<variant>` and judges
  it against the previous commit with the allow file. Ruling (xliv)(11) (V-3) predicted no b row from commit 1a's
  `b|dump` rows, but those are not part C's unclassified K rows. Design-2 4.1 had left the step-b key form open ("the
  key form is v13's"). There is no code cause, and nothing moved outside the two predicted inputs.
- **Stop.** This follows (xliv)(11), 98a and (xxxii)/(xxxiii). No allow row was added. Steps c-e were not launched,
  and there was no commit-candidate. Cleanup rc 0 afterwards (removed 2010 MiB and 238 MiB).

## 5. Owner question Q-155-73 (drafted; not decided; log lines 15-19)

**Seen.** Commit 2's step b (c2-b) ended rc 10 with exactly two STOPs, on o2r 5999dca4 under list 424423fb and the
nine-row allow file 748a710d:
- the keys are `b|unclassified|K|J000072|sloppy` and `b|unclassified|K|J001979|sloppy`;
- the previous answer (commit 1a) is `refused Broiler.JavaScript.Runtime.JSException:SyntaxError` and the new answer is
  `accepted -`;
- they are not allowed against the previous commit, because the allow file has no step-b row.

They are part C's classifier reading of the same two K moves that step a showed and allowed (c2-a: exactly these two,
allow rows 1 and 2, nothing else). Against the reference both are admitted (`admit-v13.tsv:2135`, `:2137`; 50a, 59a).
Everything else at step b equals commit 1a: `rows.tsv` byte-equal, the four test projects rc 0, no build warning, and
part C's classified rows held.

Design-2 4 step b predicted "part C reads the two K moves as admitted by row (59a)", and 4.1 left the step-b row open.
Ruling (xliv)(11) read commit 1a's `b|dump` rows and predicted no b row. Steps c, d and e were not taken, and nothing
was committed.

**Question.** How should commit 2's step-b reading of the two predicted K moves (J000072 and J001979, sloppy) be
admitted against commit 1a?

**Options:**

1. **"Admit by row, retake in a new folder (Recommended)".**
   - A dated text (a third note to design-2's amendment) closes 4.1's open note with the two step-b rows exactly as
     `check-stops.tsv` gives them. Each row is admitted against the reference by `admit-v13.tsv:2135` or `:2137`.
   - Commit 2's allow file is written anew at a new path with eleven rows, allow-checked, and listed before the
     retake's first launch.
   - The seven steps are taken again on the same o2r in a new commit folder (for example `b1/c2r`, labels
     `c2r-<step>`). A new folder is needed for two reasons:
     - `run-step-v13.sh` L161-168 proves the allow file listed before its folder's first launch, and `b1/c2`'s first
       launch was 07:29:29Z;
     - `commit-candidate-v13.sh` L78-111 requires all seven steps of one folder under one allow-file sum.
   - `b1/c2/a` and `b1/c2/b` stay as records.
   - **Cost:**
     - steps a and b again (about 12 minutes of gated time), beside the five steps not yet taken;
     - no code change and no v13 change (this rests on reading the two scripts and is to be confirmed on paper before
       the launch);
     - no compile or development check spent; the merge and R1 follow as planned.
2. **"v13 reads step b from step a's rows".**
   - v13 fix 8 lets check-step allow a step-b `b|unclassified|K` move against the previous commit when the allow file
     holds the same input's step-a K row with the same move.
   - The fix gets a review, a self-test and a new v13 list. Then all seven steps are retaken under the new list in a
     new folder, because commit-candidate requires every step under the current `B1_LIST_SHA256`.
   - **Cost:** a v13 change cycle plus the whole retake. It gains a general rule for later commits instead of a row
     each.
3. **"Hold commit 2".**
   - No further gated run of commit 2. The redo rests at commit 1a for a re-plan.
   - **Cost:** commit 2, the merge and R1 all wait. c2-a and c2-b are kept as records.

**Blocks.** It blocks commit 2's steps c, d, e-eval-neg, e-annexb-neg and e-class-neg, and its commit-candidate. After
those comes RB-5-3 (the merge of main after commit 2, and R1). NEXT_Q after this question: Q-155-74.

## 6. Cont batches of this stage

| Batch | Contents | cont list after |
|---|---|---|
| 07:28:43Z | the first batch (section 2), 23 files | 93bd2437 (319) |
| 07:45:38Z (log line 20) | `b1/c2/a/hashes.txt`, `b1/c2/b/hashes.txt`, the two readings | 95a2eeea (323) |
| close | the backup records and the in-stage running-stages copy a333bceb (section 8) | see section 8 |

Each batch ran between runs: `gated.txt` read `none`, and `live` was empty after lib, procs-v13.py, lib. Each file was
HASHCHECKed OK after its pair lib+lib.

## 7. Records and points for the session

1. **(xliv)(11)'s V-3 reading did not hold.** The step-b row it ruled out comes from part C's `unclassified.tsv`, not
   from `rows.tsv`'s `b|dump` rows. This is the stop itself, which is the owner's (section 5).
2. **A scratch file.** `b1/c2/batch1-files.tmp` was written at about 07:28:35Z and removed by `rm -f` before the first
   batch (log line 4). It was a list of the 23 paths, and nothing of it remains.
3. **The cleanup plan's wording.** The plan said "would remove ... (0 MiB)" for absent targets, and the cleanup itself
   reported them absent (log line 6). This is the script's wording, recorded only.
4. **No DEPARTURE line** was needed or written. No by-hand dotnet or node ran. No background process, loop or poll ran.
5. **One prestart run per launch**, with `PRESTART OK` each time (`b1/notes/RB-5-prestart.log` L25-38 for c2-a and
   L39-52 for c2-b).
6. **Log order.** Line 12 (the cleanup after c2-b, 07:44:00Z) comes before line 13 (c2-b's end line, 07:45:14Z). The
   end line was written after the reading, and the cleanup ran between the two. No run was live (`gated.txt` read
   `none 2026-12-14T07:42:09Z`).

## 8. Backup and final state

See section 9, written after the push.

## 9. Backup and final state (written after the push; sections 0-8 are not rewritten)

**The backup** was this stage's one push, at the stop's close. Its records are in `b1/notes/RB-5-2b-backup/`.
- **Message and files:** `backup-message.txt` 4be716b0 (subject `SJL-15: `, body, a blank line, then trailers.txt's
  two lines by `cat`) and `files.txt` de3aee40 (54 files). The files were staged by `cp -p` into `s155/sjl155-backup`;
  their sums are in `staged-sha256.txt` fa65c896 (54).
- **Hygiene:** `backup-v13.sh --no-push` rc 0, `hygiene OK` (`hygiene-no-push-1.txt` afdf42a9).
- **ls-remote before the push:** `f346570d393299f1c456b3bcda8dc3d08aadc90d`, as expected.
- **Push:** `backup-v13.sh <message>` rc 0 (`backup-push.txt` 153cbded).
  - Backup commit **030bbd88a0c4788fc14e342ae7f3a68489dc7b34**: tree 7b9953c4, parents f346570d and 153e42e8.
  - It was a fast-forward, `f346570d..030bbd88` (`merge-base --is-ancestor` OK). ls-remote after: equal. The remote
    printed a moved-repository notice and nothing else.
  - The tree holds 54 files, all under `sjl155-backup/`, and each blob's sha256 equals `staged-sha256.txt` (bad 0).
  - The staged files were unchanged before and after the push. `b1/notes/plan.md` gained its 07:47:39Z line. The
    staging folder was removed.
- **Carried in the backup:** this report's sections 0-8 (46621188, 211 lines) and the log's lines 1-21
  (`git show 030bbd88:sjl155-backup/b1/notes/RB-5-2b-actions.log`: 21 lines). This section and the log's closing lines
  exist only on local disk, for the next stage's first batch.
- **Close cont batch:** the five backup records and the in-stage running-stages copy
  `b1/notes/RB-5-2b-running-stages-a333bceb.txt` (S-7, listed before `none`). HASHCHECK OK 6 of 6; cont list OK
  **60855125** (329 entries).
- **actions-v13.log from L3493 to L3720:** 183 V13CHECK OK, 45 HASHCHECK OK, 0 DEPARTURE, and 0 FAIL or REFUSED.

**Final state** (07:48:18Z):

| Item | State |
|---|---|
| `sjl-15-5` | 153e42e839986edf8baab686a89ad783b28e78cd (commit 1a, unchanged, never pushed); worktree `--ignored` 0 lines |
| Candidate | o2r 5999dca4912f16ff1699e121a04c36545a2f4c4d, dangling; `b1/c2/src` -c OK against `src-sums-o2r.txt` |
| Step folders | `b1/c2/a` (rc 0, as predicted) and `b1/c2/b` (rc 10, STOP); no c, d or e folder |
| Allow file | `b1/c2/allow-prev.txt` 748a710d (nine rows), listed 07:28:43Z, frozen |
| main checkout / Broiler.VM | 18345e2b, porcelain 0 / porcelain 0 |
| gated.txt | `none 2026-12-14T07:42:09Z` |
| running-stages.txt | `none 2026-12-14T07:48:09Z` |
| live and processes | `live` empty; no dotnet, MSBuild, VBCSCompiler, node, flock, tail or v13 process |
| build, suite, staging | absent; v13/tmp empty; no NuGet or telemetry files; nothing written at the scratchpad root; /home/user 49199 MiB free |
| cont list | 608551254c5b5669b30ff4db3b826993832fa0057159c57784ac3eac67ad1007 (329 entries) |
| backup branch | 030bbd88a0c4788fc14e342ae7f3a68489dc7b34 |
| checks left for commit 2 | compile 4 of 6; development 1 of 3 (the last) |
| NEXT_Q | **Q-155-73**, drafted (section 5), undecided |
| Next | the owner's answer to Q-155-73; the next stage lists this log and report (as they stand after this section) in its first batch |

There was no PR and no CI. No working file of `/home/user/broiler.js`, `/home/user/Broiler.VM` or the worktree was
edited. No environment value was printed or written, and no file outside `sjl-rest2` was written.

## 10. A slip found after section 9 (appended; sections 0-9 are not rewritten)

At about 07:48:5xZ, `config-v13.sh` was sourced by hand inside a `bash -c` without the (xl) lib+config pair before it.
The purpose was a count-only hygiene self-check of this report and the stage log (model 0 and e-mail 0 in both). This
is a (xl)(3) slip of the (xl)(1) pattern.
- No DEPARTURE line could be written, because the event had passed.
- The pair lib+config taken afterwards reads `config-v13.sh` OK at its listed sum (actions-v13.log).
- No gated run, record or result depends on it.

It is recorded in the stage log's RECORD line and is for the session.

## 11. Review fixer (appended 2026-12-14; sections 0-10 are not rewritten)

Three reviews (moves-and-allow, gate-procedure, records-and-hygiene) found no blocking issue. They agree that the stop
at c2-b was correct under (xliv)(11). Their findings are 2 should-fix, which are one finding, and 7 nits. The fixer
checked each against the files, and every one holds. No gated run, build, launch, code or v13 change was made, and no
gated output, hash, commit or the branch was changed. The stage log's lines 33 onward hold the fixer's record.

**Corrections** (stage log lines 36-41, with lines 42 and 55 correcting stamps):

1. **Config sourcing slip** (both should-fix findings). Section 7 item 4 ("No DEPARTURE line was needed") reads
   together with section 10. config-v13.sh was sourced by hand without the lib+config pair between 07:48:19Z and
   07:48:54Z. No DEPARTURE line exists, and none can be written now. config was unchanged at b80deee2.
   - The closed log (6b1cce33) and this report as closed (6677b5a6) were listed as copies at 07:56:06Z, and the
     fixer's backup carries them.
2. **Section 9's tally.** The stage's final figures are L3493-3722: 185 V13CHECK OK and 45 HASHCHECK OK, with 0
   DEPARTURE and 0 FAIL or REFUSED.
3. **Timing test.** The timing test (design-2 4 step c, under 90a) was **not reached** at commit 2, and 90a was not
   invoked.
4. **Option 1's previous answer.** It is commit 1a's own record:
   - classify-prev-k reads it from `b1/c1a/a/parse-corpus-c.tsv.gz`;
   - it is the first two fields of `b1/c1a/a/rows.tsv` L141 and L3933;
   - it equals `check-stops.tsv`'s prev column.
5. **Option 1's new folder** needs its own `commit-id.txt` (run-step L82-87; commit-candidate L70-73). The file is
   listed with the new allow file before the retake's first launch.
6. **Records only:**
   - log line 12 comes before line 13;
   - the scratch list `batch1-files.tmp` was written and removed;
   - the V-3 premise could have been checked on paper before c2-a.

**Session items SI-1 to SI-5** are in log lines 44-49 and are not decided here:
- SI-1: the config slip as a departure;
- SI-2: check a no-row prediction against v13's key form before the first launch;
- SI-3: the tally and the timing-test statement for the next re-entry;
- SI-4: line order and scratch lists;
- SI-5: the reviewers' and the fixer's own temporary files and stamps.

**Q-155-73** is redrafted completely in log lines 50-54 and is not asked. Lines 15-19 and section 5 stay as written.
Option 1 (Recommended) now names the commit-1a source of the step-b rows' previous answer and the new folder's
`commit-id.txt`. Options 2 and 3, the blocks and NEXT_Q (Q-155-74) are unchanged in substance.
