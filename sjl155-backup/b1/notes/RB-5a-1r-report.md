# SJL-15.5 B-1 redo, stage RB-5a, commit 1 resumed (RB-5a-1r): implementer's report (2026-12-12 to 2026-12-13)

**Result: STOP at commit 1's step d (Q-155-7's family). The cause is outside commit 1's declared paths, in v13's hashed
admission list, so ruling (xxxii) applies.** The question is drafted below as **Q-155-68**. It is not asked and not
decided.

- Steps a, b and c are done. Step c read under 90a's fail-then-pass, so its label map would be c -> c-35c.
- Step d stopped on 32 vector rows. These are exactly the 32 vector moves that design 8.1 d predicts, and each has its
  own row in `admit-v13.tsv`. They stop because the list writes the answer as `glob:match|*`, but the vector report
  writes such a move as `match (divergence no longer holds)|...`. The reference has 250 rows in that form.
- Everything else at step d is as predicted.
- e-eval-neg, e-annexb-neg and e-class-neg were not launched. There was no commit-candidate.
- `sjl-15-5` is still at 783e5759, and o1 `b5e6096c` is still dangling.
- The stop was backed up (ruling (xxxi)); section 7 has the details.

Every figure below comes from the file named beside it. All paths are relative to `s155/` unless they are absolute.
- The stage log is `b1/notes/RB-5a-1r-actions.log`. Lines 1-21 are the first session (2026-12-12). The rest are this
  session (2026-12-13).
- The V13CHECK and HASHCHECK lines are in `b1/notes/actions-v13.log`.

## 1. The first session (2026-12-12, from log lines 1-21; stopped by the account's usage limit)

| Time (Z) | What | Record |
|---|---|---|
| 18:52-18:53 | Re-entry checks, all OK: list 8c9058dd, 26 entries; pin-check rc 0; cont list 11938353 (125 entries); running-stages row written 18:53:12Z | log L2-L5 |
| 18:53-18:54 | **Backup of the RB-5a-1 stop** (ruling (xxxi)): 57 files staged; hygiene `--no-push` OK; ls-remote before = 59095ece. Pushed **bcfd8479f9fec04317d6184bb0278ccdb473a7e2** (tree d049ddcb; parents 59095ece and 783e5759), a fast-forward; ls-remote after is equal | log L6-L11; `b1/notes/RB-5a-1r-backup-stop/` (backup-push.txt, files.txt f7119bf5, staged-sha256.txt 422806ab); `b1/notes/plan.md` |
| 18:55:24 | **109a amendment** to design-1-1c (3.1, 3.2, 3.3, 8.1 d). The design file itself is not edited | `b1/notes/dated/design-1-1c-amendment-2026-12-12-109a.md` 8d08d4e4 |
| 18:55:24 | **110a dated text** (four rows DIAG) and the corrected expected file. The new file has 71 rows: 13 DECISIVE, 47 EXPECT, 11 DIAG. The original 24a74b51 is not edited | `b1/notes/dated/dated-2026-12-12-snippets-diag-110a.md` f433c972; `b1/notes/dated/expected-snippets-1-2-110a-2026-12-12.tsv` 12922642 |
| 18:55:33 | Form check of the corrected file with devcheck's own reader, on c1-dev3: CLEAN. This was a reading only, not a check | `b1/notes/RB-5a-1r-formcheck/expected-110a-formcheck-on-c1-dev3.txt` c92a8deb |
| 18:55:42 | Cont batch with the three files; cont list bb8fad28 (128 entries); HASHCHECK OK | log L15 |
| 18:55:56-18:59:57 | **dev-c1-dev4** on o1: gate PASS load1=0.08; rc 0; wall 241.2 s; hashes 8d18eaae `-c` OK; 0 build warnings | log L16-L18; `b1/logs-v13/runs.tsv` |
| 19:00 | **devcheck: Result: CLEAN.** The four 110a rows read as DIAG. B-1 probes: 84 MATCH and 2 EQUAL (105a). **devcmp against c1-dev3: DEVCMP EQUAL**. The first devcmp call passed bare labels and was refused (rc 2, no output); it was retaken with absolute folders | `b1/dev/c1-dev4-devcheck.txt` c1118040; `b1/dev/c1-dev4-devcmp.txt` e9facf70; log L19-L21 |

Nothing was running at the stop: gated.txt read `none 2026-12-12T18:59:57Z`. The build tree `/home/user/js-sjl155-build`
was left behind (1613 MiB).

## 2. Re-entry, cleanup, commit id (2026-12-13; log 15:39:14Z-15:40:01Z)

**Container.** It had been up about 100 s, so it restarted after the stop. `/root/.dotnet` holds SDK 10.0.405.

**Re-entry checks:**

| Check | Result |
|---|---|
| broiler.js | main 18345e2b, porcelain 0, worktrees 2 |
| Worktree `/home/user/js-sjl155` | [sjl-15-5] 783e5759, `status --porcelain --ignored` 0 lines |
| o1 | tree d5a9b28d, parent 783e5759 |
| Broiler.VM | 731c0afc, porcelain 0 |
| v13 list | 8c9058dd, `-c` OK, 26 entries |
| V13CHECK lib/config/launch/procs | rc 0 |
| pin-check | rc 0, 12 PIN OK (`b1/notes/RB-5a-1r-pin-check-20261213.txt`) |
| `$REF/MANIFEST.sha256` | 93158930, `-c` OK |
| cont-check | OK, bb8fad28 (128) |
| live | empty |
| gated.txt | `none 2026-12-12T18:59:57Z` |
| running-stages | RB-5a's row from 18:53:12Z, kept as it was |
| Load | 0.02 |
| Free | /home/user 48943 MiB; /dev/shm 16088 MiB |

The c1-dev4 records were re-read as listed above.

**Cleanup per README.** V13CHECK `cleanup-v13.sh`, then `--plan`, then cleanup: rc 0. It removed
`/home/user/js-sjl155-build` (1613 MiB), leaving 50555 MiB free.

**First path guard and greps** (spec 5.6, before the first gated step). Each script was V13CHECKed first.
- `pathguard-v13.sh` with no `--folder` (commit 1 is not limited to the compiler folder: design 3.1 and 96a): rc 0,
  "18 changed, 18 declared (incl. 0 deleted)". Output `b1/c1/pathguard-1.txt` cd41628a.
- `greps-v13.sh`: rc 0, all five checks `none`. Output `b1/c1/greps-1.txt` d37857b3.
- o1's message is cmp-equal to `b1/c1/message-1.txt` (44908c7a).

**commit-id.txt.** `b1/c1/commit-id.txt` holds `1<TAB>b5e6096cef83e0429d0048ac8281abc8a9d6b62d` (bdf71c8a).

**Allow file: none.** Design 8.4 gives commit 1 none (A3_PREV=ref), spec 2.2 says a commit with no predicted
previous-commit move needs none, and the 109a amendment's section 7 agrees. A3_ALLOW was unset at every step.

**Cont batch 2026-12-13T15:40:01Z:** commit-id.txt, pathguard-1.txt and greps-1.txt. Cont list aea5179d (131 entries);
HASHCHECK OK for all three. The first launch's `cont_record` recorded it at 15:40:46Z (`b1/logs-v13/cont-recorded.txt`).

## 3. The gated steps (one at a time; cleanup after each; each launch line exact in the log)

**Launch form.** Each step was launched with this command, with `<s>` replaced by the step name:

```
cd /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155 && env -u A3_PREV_LABEL -u A3_A_LABEL -u A3_ALLOW -u B1_LABEL -u B1_DEV_SNIPPETS B1_LIST_SHA256=8c9058ddcbef490a57ff367387e7a5033ca0a3f4ac942888e09483e8d1d5f51c B1_STAGE=RB-5a A3_PREV=ref B1_COMMIT_ID=1 B1_PROBES=/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/inputs/b1probes-86 B1_SNIPPETS=/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/inputs/snippets-d-82 bash /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/scripts/launch-v13.sh c1-<s> <s> b5e6096cef83e0429d0048ac8281abc8a9d6b62d /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/c1/<s>
```

- A3_PREV, B1_COMMIT_ID and A3_ALLOW are set as design 8.4 says.
- B1_PROBES and B1_SNIPPETS are the reference's.
- The launch label `c1-<step>` is my choice: the spec names no launch label for a commit's step. The folder is `b1/c1/<step>` (spec 1.4).
- From c1-b on, the logged text was held in a shell variable and run as `bash -c "$CMD"` in the same call (log note after c1-b's launch). No script file was used.

| Step | start / gate PASS / exit (`launch-events.log`, `gate.log`) | runs.tsv | hashes.txt (`-c` OK) | check-step |
|---|---|---|---|---|
| a | 15:40:46 / 15:40:46 load1=0.53 / 15:46:53 rc 0 | wall 366.5 s, maxrss 1448 MB | 541fdd7c | `SUMMARY a stop=0 note=1372 rows=213926 rc=0` |
| b | 15:48:10 / 15:48:10 load1=0.44 / 15:54:08 rc 0 | wall 357.8 s, maxrss 938 MB | 9c47311d | `SUMMARY b stop=0 note=698 rows=107196 rc=0` |
| c | 15:55:00 / 15:55:00 load1=1.00 / 15:59:38 rc 0 | wall 277.5 s, maxrss 1322 MB | c f866b02f; c-35c a06fbfcc | c: `stop=1 note=1 rc=10` (timing only); c-35c: `stop=0 rc=0`; 90a fail-then-pass |
| d | 16:00:24 / 16:01:15 load1=0.90, checks=5 (WAIT load1=2.07 at HELD) / 16:56:46 **rc 10** | wall 3330.9 s, maxrss 818 MB | e9d5ab14 | `SUMMARY d stop=32 note=113 rows=111716 rc=10` |
| e-eval-neg, e-annexb-neg, e-class-neg | not launched (stop at d) | - | - | - |

**Common to all four steps:**
- **Build warnings:** 0 at every step. The `WARNINGS` line reads `new=0`.
- **Freeze:** OK at every step. The 12-08 file is `absent-before-the-merge` (97a).
- **env.txt:** names `commit id 1` and parent 783e5759.
- **Watchdog FLAG near-constant:** at every step. Consumption peaks were 1664, 2032, 1768 and 1728 MiB against 1600. Ruling (xxviii) makes this a flag, not a stop.
- **Cleanup:** after each step, rc 0.

### 3.1 Step a against 8.1 a (`b1/c1/readings/a-reading.txt` 1fe93f38)

**As predicted:**
- **P moves.** 698 accepted -> refused, each admitted by a `part-c-p-moves.tsv` line (333 strict, 333 sloppy, 32 module). J000916 and J001961 (strict and sloppy) are among them, refused with `'super' keyword unexpected here` (EE0162, 48a).
- **K moves.**
  - 12 accepted -> refused: J000011, T047157, T048863, T048869, T049556 and T049562, strict and sloppy. These are predeclared.md 3.3 C1/T by row; the row is checked at step b.
  - 661 refused -> refused message moves. They include the four EE0162 variants, which move to `'super' keyword unexpected here` (12-04b item 2).
- **No move to accepted** in any variant.
- **T053160** is unmoved in all four variants.

**Recorded for the session (a reading, not a stop):** one P refused -> refused message move.
- The row is `a|P|T041624|module`: `Identifier 'f' has already been declared` -> `Duplicate export name 'f'`.
- The hashed list admits it by class M (`admit-v13.tsv:2099`; predeclared.md 1, 3.2, 3.3).
- 8.1 a names P's accepted-to-refused moves and rules out refused-to-accepted. It names M for K only.
- I read it as inside 8.1 a's "Any other move stops", which is the list's stop. That stop did not fire.

### 3.2 Step b against 8.1 b (`b1/c1/readings/b-reading.txt` e5002470)

As predicted:
- All 698 dump moves are accepted -> refused, on the inputs that P now refuses.
- Every entry accepted here carries `prepared` (97516 entries).
- classify_c's cross-check finds 0 variants accepted at both commits whose parser-sha256 or pass column differs.
- Classes:
  - P: E 683, C1 13, T 2, M 1.
  - K: M 661, C1 10, T 2.
- 0 differences are unclassified, against either base. The 699 + 673 classified moves are held to the list's rows.
- Closure-suite tests: 233 keys, all Passed. tests.rc is 0 for all four projects.

### 3.3 Step c against 8.1 c, 90a and 93a (`b1/c1/readings/c-reading.txt` 33ad426a)

- **The one admitted failure.** Exactly one non-timing failure: `PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype` `['Passed'] -> ['Failed']`. Its message is `Broiler.JavaScript.Runtime.JSException : 'super' keyword unexpected here`, and it is a NOTE by 93a's list (`stepc-admit-2026-12-11.tsv:10`).
- **Other projects.** Parser tests rc 0 (no failure); integration tests rc 0.
- **The timing test, `ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount`, took two takings:**
  - **First taking:** Failed, 8.1x (wideMs 4039 against baselineMs 499), duration 19.648 s.
  - **35c rerun:** on the same binaries, inside the lock, into `b1/c1/c-35c`. It Passed in 15.212 s.
  - **Run-step's reading:** `STEPC fail-then-pass first=8.1 (4039/499) rerun=passed (00:00:15.2120000): the stage continues (90a)`.
  - **Label map:** `c/STEPC.txt` reads `fail-then-pass-90a c -> c-35c`.
- **Reading.** Under 90a, a fail-then-pass at commit 1 reads as host timing. 8.1 c's inference that the test passes outright did not hold at the first taking; 8.1 c itself names 90a.

### 3.4 Step d against 8.1 d as amended (`b1/c1/readings/d-reading.txt` 89e8af39) — the stop

**The 32 STOP lines.** Each has this form:

```
STOP d d|vec|<id> ref=classified-divergence|<value> now=match (divergence no longer holds)|error: SyntaxError (not in the list)
```

- They are exactly 8.1 d's predicted vector moves: part-e.tsv's rows for EE1 (31) and DE3 `semantics/scopes/ea0007/0005`.
- Compared with `admit-v13.tsv`'s 34 part-e rows, the only rows not stopped are FF4 `0002` and FF5 `0004`. 8.1 d says those two do not move, and they did not.

**Why each one stops** (`b1/c1/readings/d-vec-admit-all.tsv`):
- Every one of the 32 has its row, for example `d  d|vec|semantics/arguments/ee0130/0005  glob:classified-divergence|*  glob:match|*  part-e.tsv:5 (predeclared.md 5)`.
- `mk-admit-v13.py` writes that answer pattern at L188 (the 53a addendum rows) and L191 (part-e.tsv).
- The vector report at 783e5759 (`Broiler.ECMAScript/Broiler.ECMAScript.Conformance/VectorRun.cs`, the report loop) writes a vector whose classified divergence no longer holds as `match (divergence no longer holds)`.
- The reference's own `$REF/d/rows.tsv` has 250 rows in that form; here there are 282 (250 + the 32).
- check-step's `admitted()` matches with `fnmatchcase`, so `match|*` never matches `match (divergence no longer holds)|...`.
- So every vector move of part-e.tsv or 53a's addendum is unadmittable under the current list.
- This is a v13 translation defect, outside commit 1's declared paths.

**Everything else at d is as predicted:**
- **D42 vectors.** ee0097, ee0111 and ee0147 stay `classified-divergence|error: SyntaxError`.
- **Bundle probes.** 113 moves, all admitted: 84 by `probes.tsv` rows and 29 by `probe-msgs.tsv` rows. V046 moves `undefined` -> `THROWS SyntaxError: Identifier 'x' has already been declared`. V010, V015, V039, V041 and V042 are unmoved.
- **B-1 probes.**
  - 84 MATCH.
  - 105a's two are EQUAL to the reference.
  - 108a's nine move to their manifest answers (INFO under 99a). The five `ff6-*-newtarget` among them move, as the 109a amendment says.
- **Snippets.** 82 of 82 rows and files are byte-equal to `$REF/d`. 110a's four DIAG rows are unmoved: `s12-function-kinds`, `s12-blockargs` and `s12-eval-scopes` are cmp-equal.

**Stop.** Under ruling (xxxii), the stage stops at the first check whose cause lies outside the declared paths. Spec
2.1 also makes rc 10 a stop. Nothing more was launched.

## 4. Q-155-68 (NEXT_Q; Q-155-7's family). Drafted, not asked, not decided

**Seen before writing:**
- **This stage's records:**
  - `b1/c1/d/check-step.txt` (3b0d8b71), `b1/c1/d/rows.tsv` and `engine-vectors.tsv`.
  - `$REF/d/rows.tsv` and `engine-vectors.tsv`.
  - The readings: `b1/c1/readings/d-reading.txt`, `d-vec-stops.txt`, `d-vec-admit-part-e.txt` and `d-vec-admit-all.tsv`.
- **v13's list and scripts:**
  - `v13/scripts/admit-v13.tsv` (34820515; 37 `d|vec|` rows: 34 from part-e.tsv, 3 from the 53a addendum).
  - `mk-admit-v13.py` L188 and L191.
  - `check-step-v13.py` `admitted()` and `vectors_rows`.
- **Sources at the pinned commits:**
  - part-e.tsv at 18345e2b, whose header reads "expected classified-divergence at the base and match after".
  - `VectorRun.cs` at 783e5759 (the report loop).
- **Design:** design-1-1c 8.1 d with the 109a amendment.
- **Spec and records:** spec-v13 1.3, 2.1, 2.2, 5.4; answers 90a, 93a, 98a, 105a, 108a-110a; rulings (xxi), (xxiv)-(xxxiv).
- **Steps a to c:** the records of section 3.

**Question:** Commit 1's step d stopped on 32 vector rows. These are exactly the 32 that design 8.1 d predicts move from
classified-divergence to match: EE1's 31 and DE3's `ea0007/0005`. Each has its own row in v13's hashed list. The list
writes the new answer as `glob:match|*`. The vector report writes such a move as
`match (divergence no longer holds)|error: SyntaxError`, a form the reference already holds 250 times. So no row can
admit it.

Everything else is as predicted:
- Steps a and b are clean.
- Step c is 90a's fail-then-pass on the timing test (8.1x, then a pass), with label map c -> c-35c.
- At step d, the bundle probes, the B-1 probes and the snippets are as predicted, and 110a's four DIAG rows are unmoved.

The three e steps are not taken. The same pattern would also stop the three D42 vectors (53a's addendum) when commit 2
moves them. How should commit 1 proceed?

**Options:**

1. **"Fix the list's pattern, retake commit 1's steps (Recommended)".**
   - **The fix (v13 fix 7).** `mk-admit-v13.py` writes the vector rows' answer as the form the report writes for this move, `glob:match (divergence no longer holds)|*`, for part-e.tsv's rows and 53a's three addendum rows. [inference from code: `VectorRun.cs` appends the suffix to every match of a vector the corpus classifies as a divergence, and part-e.tsv lists only such vectors.]
   - **Around the fix.** A new `admit-v13.tsv` and v13 list, a self-test case built from these 32 real rows (and a control row in plain `match|*` form), review, and a cont batch.
   - **The retake.** Commit 1's seven steps are retaken under the new list. `commit-candidate-v13.sh` requires every step under one `B1_LIST_SHA256`, so a, b and c are retaken too.
   - **The records.** `b1/c1/{a,b,c,c-35c,d}` are moved aside as records under a DEPARTURE, with file lists in the cont list, as 107a's takings were.
   - **What stays.** o1 stays, and commit-id.txt stays.
   - **Cost.** About 3 h of locked runs. Step c's timing test is taken again under 90a.
2. **"Fix the pattern, retake step d onward only".**
   - The same v13 fix. Steps a, b and c are kept under list 8c9058dd.
   - This needs one more v13 change: `commit-candidate-v13.sh` would accept the steps of one commit under two named lists, which spec 5.4 does not allow today. It also needs a session reading of which list governs the commit.
   - Saves about 20 minutes of locked runs. It means more v13 change and review.
3. **"Admit the 32 by row, dated".**
   - Q-155-7's "Admit by row, dated" option: a dated list, written after the run was seen, admits the 32 observed answers by row.
   - v13 reads no such list at step d with `A3_PREV=ref`; the allow file covers previous-commit moves only. So this still needs a v13 change and a retake. The list's pattern stays wrong for commit 2's D42 moves.
4. **"Hold commit 1".**
   - RB-5a stays stopped until v13's other `glob:` answer patterns are reread against the real report forms on paper. Then decide.

**Blocks:** commit 1's e steps, commit-candidate (fast-forward, label map, bundle, backup) and commit 1a onward. o1,
the worktree and the four step folders are kept as they are.

**Also for the session (drafted, not decided; not owner points):**
- **(a)** The P M move `a|P|T041624|module` at step a (section 3.1) was read as within 8.1 a's list stop. Confirm or overturn that reading.
- **(b)** The launch label `c1-<step>` is a choice; the spec names no commit-step launch label. Fix one in the brief for the retake.
- **(c)** The c1-d gate waited 51 s at load1 2.07 just after the previous cleanup and the session's own reading of step c's records. The gate held, as designed.

## 5. Departures and procedure points of this session

- **No DEPARTURE was written.** No unhashed run took place, and no rule was set aside.
- **Readings files.** The by-hand comparisons behind sections 3.1-3.4 used standard tools only (grep, sed, awk, comm, cmp, join), run in the session's shell between runs. Their outputs are saved under `b1/c1/readings/`, so every figure in section 3 is backed by a file. These are records, not v13 inputs.
- **Log corrections.** Two appended lines fix earlier entries:
  - the `bash -c "$CMD"` form of the launches from c1-b on;
  - c1-d's start time: the start was 16:00:24Z, and the gate passed at 16:01:15Z.
- **V13CHECK.** A V13CHECK of `lib-v13.sh` preceded the by-hand lib calls (cont-check, hc), and a V13CHECK of each script preceded every by-hand v13 call: launch, cleanup, pathguard, greps and backup (`actions-v13.log`).

## 6. Final state

(log, after the backup; see section 7)

| Item | State |
|---|---|
| gated.txt | `none 2026-12-13T16:56:46Z` |
| running-stages.txt | `none <time>` (log) |
| live and processes | `live` empty |
| build and suite | `/home/user/js-sjl155-build` and `/dev/shm/js-sjl155-suite` absent |
| main checkout | 18345e2b, porcelain 0 |
| worktree | `/home/user/js-sjl155` [sjl-15-5] at 783e5759, clean |
| o1 | b5e6096c, dangling |
| cont list | aea5179d (131 entries) |
| commit-candidate | none: no fast-forward, no label map, no bundle |

There was no PR and no CI, and `sjl-15-5` was never pushed. No working file of `/home/user/broiler.js` was edited. No
environment value was printed or written.

## 7. Backup of the stop (ruling (xxxi))

See the log's backup lines for the staged file list, the hygiene result, ls-remote before and after, and the pushed tip.
This report was staged in the form it had before section 7 was filled in. The final text adds only the backup's
outcome, below.
