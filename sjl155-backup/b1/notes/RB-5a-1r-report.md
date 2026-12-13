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

**Not in 8.1 a's text (corrected by the fixer: drafted as Q-155-69, section 4; not a session reading only):** one P
refused -> refused message move.
- The row is `a|P|T041624|module`: `Identifier 'f' has already been declared` -> `Duplicate export name 'f'`
  (`b1/c1/a/check-step.txt` L994; its K twin, L318, is covered by 8.1 a's K M moves). Step b repeats it as class P: M 1.
- The hashed list admits it by class M (`admit-v13.tsv:2099`; predeclared.md 1, 3.2, 3.3).
- predeclared.md 3.2 names exactly this move: "T041624 module: check 3b's one refused-both line whose digest moved,
  first diagnostic EE0168 (`scope.lexical.duplicate`) member off and EE0170 (`module.export.duplicate`) member on ...
  Class M at P" (`rb2a/work/merged/cut__a0__list__predeclared.md` L93-95); so does correspondence row MR1 ("M for
  T041624 module at P (first diagnostic EE0168 -> EE0170)", `rb2a/facts-1-2.md` L327).
- 8.1 a names P's accepted-to-refused moves only and rules out refused-to-accepted. It names M for K only, and ends
  "Any other move stops (Q-155-7)". It does not cite predeclared.md 3.2.
- The implementer read the move as inside 8.1 a's "Any other move stops", taken as the list's stop, which did not fire.
  That reading is not settled: under ruling (xxxiii)'s "any deviation from the design" a stricter reading takes it as a
  stop at step a. Earlier failed or missing design predictions went to the owner (105a, 110a). A retake under Q-155-68
  options 1 to 3 takes step a again and will show this move again, so it is drafted as Q-155-69, to be settled before
  any retake.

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
   - **The reference under the new list (added by the fixer).** Proposed as a session reading for the owner to confirm:
     **`$REF` stays the reference.** Fix 7 changes `mk-admit-v13.py` and `admit-v13.tsv` only. check-step reads no
     list in reference mode (`check-step-v13.py`'s usage: "In reference mode the list is not read"; `ref/d/check-step.txt`
     names the admit file in its header, but its lines are reference-mode lines only, REFERENCE, REFDIFF, FLAG and INFO,
     none citing a list row), so the fix changes no reference row. No
     script compares `$REF`'s `env.txt` list (8c9058dd) with `B1_LIST_SHA256`: `commit-candidate-v13.sh` L84 checks the
     commit's own step folders, and run-step's `verify_folder` checks the reference's commit and `hashes.txt` [scan].
     Reading (xxii) retook RB-4 whole after fix 4, which changed how reference steps ran (ref-b's codes aid, ref-c's
     repeated names); fix 7 does not. If RB-4 is instead retaken under the new list, as (xxii) did, add about 4.3 h of
     locked runs (seven `ref-*` about 2.2 h and seven `refv-*` about 2.1 h by the RB-4 retake's `runs.tsv` walls) and
     a check-ref retake comparison, and weigh the Recommended label again.
   - **Cost.** About 3 h of locked runs for commit 1 alone, with `$REF` kept (a, b, c and d took about 1.2 h at this
     taking; the three e steps took about 1.4 h at the reference). Step c's timing test is taken again under 90a.
   - **Step a's P message move.** The retake shows Q-155-69's move again; Q-155-69 is settled first.
2. **"Fix the pattern, retake step d onward only".**
   - The same v13 fix. Steps a, b and c are kept under list 8c9058dd.
   - This needs one more v13 change: `commit-candidate-v13.sh` would accept the steps of one commit under two named lists, which spec 5.4 does not allow today. It also needs a session reading of which list governs the commit.
   - Saves about 20 minutes of locked runs. It means more v13 change and review.
   - The reference: as option 1 (`$REF` kept as a reading to confirm, or RB-4 retaken at about 4.3 h more).
3. **"Admit the 32 by row, dated".**
   - Q-155-7's "Admit by row, dated" option: a dated list, written after the run was seen, admits the 32 observed answers by row.
   - v13 reads no such list at step d with `A3_PREV=ref`; the allow file covers previous-commit moves only. So this still needs a v13 change and a retake. The list's pattern stays wrong for commit 2's D42 moves.
   - The reference: the v13 change gives a new list, so as option 1.
4. **"Hold commit 1".**
   - RB-5a stays stopped until v13's other `glob:` answer patterns are reread against the real report forms on paper. Then decide.

**Blocks:** commit 1's e steps, commit-candidate (fast-forward, label map, bundle, backup) and commit 1a onward. o1,
the worktree and the four step folders are kept as they are.

**Numbering (added by the fixer).** Q-155-68 is the records' NEXT_Q. Q-155-69 below is its companion, to be asked with
it. If both are asked, NEXT_Q becomes **Q-155-70** (if Q-155-68 alone is asked, Q-155-69).

### Q-155-69 (companion to Q-155-68; Q-155-7's family). Drafted by the fixer, not asked, not decided

**Seen before writing:** `b1/c1/a/check-step.txt` L994 (P) and L318 (its K twin); `b1/c1/b/check-step.txt` and
`b1/c1/readings/b-reading.txt` (class P: M 1); `admit-v13.tsv` L2099; design-1-1c 8.1 a and 8.4; predeclared.md 3.2
(`rb2a/work/merged/cut__a0__list__predeclared.md` L93-95, merged from 18345e2b) and its part C table ("1 P message
move (T041624 module)", L201); correspondence row MR1 (`rb2a/facts-1-2.md` L327); `SyntaxValidation.cs` L343 and
`SyntaxMessages.cs` L121 at o1 (`Duplicate export name '{0}'`); answers 105a and 110a; rulings (xxxii) and (xxxiii).

**Question:** At commit 1's step a, one P input moved refused -> refused with a new message: T041624 (module,
`test/language/module-code/early-dup-export-decl.js`), `Identifier 'f' has already been declared` -> `Duplicate export
name 'f'`. The hashed list admits it as class M (`admit-v13.tsv:2099`), and predeclared.md 3.2 and correspondence row
MR1 name exactly this move. Design 8.1 a does not: it gives P accepted-to-refused moves only, names M moves for K only,
and ends "Any other move stops (Q-155-7)". Cause [inference, consistent with predeclared.md 3.2]: the facade now parses
with the model on, so the model's MR1 diagnostic EE0170 (`module.export.duplicate`) is reported before EE0168
(`scope.lexical.duplicate`). The step did not stop (the list admits the move); the implementer read 8.1 a's "any other
move stops" as the list's stop. Any retake of commit 1 under Q-155-68 takes step a again and will show the move again.
How should it be read?

**Options:**
1. **"Admit it as predeclared.md 3.2 predicts, by a dated text (Recommended)".** A dated text amending 8.1 a, written
   before any retake of step a, adds this one P M move (T041624 module; predeclared.md 3.2, MR1) to 8.1 a's P
   prediction as an omission of the design's text. The move at c1-a stands as admitted; nothing else changes.
2. **"Confirm the implementer's reading, no text".** 8.1 a's "Any other move stops" is read as the hashed list's stop;
   a move the list admits is inside the design. No dated text. (This reading would then apply to every step-a move the
   list admits.)
3. **"Read it as a stop at step a".** The move is outside 8.1 a, so commit 1 also stopped at step a (ruling (xxxiii));
   a dated amendment as in option 1 is needed before any retake in any case.

**Blocks:** any retake of commit 1's step a (Q-155-68 options 1 to 3). It does not change Q-155-68's cause.

**Also for the session (drafted, not decided; not owner points):**
- **(a)** The P M move `a|P|T041624|module` at step a (section 3.1) was read as within 8.1 a's list stop. The fixer
  drafted it as Q-155-69 (above) instead of a session reading alone; the session may still settle it by a reading if it
  takes Q-155-69 as not the owner's.
- **(b)** The launch label `c1-<step>` is a choice; the spec names no commit-step launch label. Fix one in the brief for the retake.
- **(c)** The c1-d gate waited 51 s at load1 2.07 just after the previous cleanup and the session's own reading of step c's records. The gate held, as designed.
- **(d)** (fixer) The `lib-v13.sh` V13CHECK gaps of section 5, under the brief's "V13CHECK (lib included)": record them
  as a departure of the stage, as ruling (xxxiv) did for RB-5a-1's (a DEPARTURE line cannot be written afterwards:
  spec 6.4, `lib-v13.sh` `dep`). For the retake, the brief can require the form `bash <abs>/lib-v13.sh v13c
  <abs>/lib-v13.sh && bash <abs>/lib-v13.sh v13c <abs>/<script>` immediately before each by-hand call, cleanup included.
- **(e)** (fixer) For the retake, each LAUNCH line states its run form (direct, or `bash -c "$CMD"` from a shell
  variable) in the line itself, before the launch.
- **(f)** (fixer) The next backup carries this report and the stage log as they now stand (section 7); nothing is
  pushed by the fixer.

## 5. Departures and procedure points of this session

- **No DEPARTURE was written.** No unhashed run took place. **Corrected by the fixer:** one rule of the brief was not
  met, "V13CHECK (lib included) before every by-hand v13 call" (next item). It is recorded as a departure for the
  session (item (d) of section 4); spec 6.4 allows no DEPARTURE line after the event.
- **Readings files.** The by-hand comparisons behind sections 3.1-3.4 used standard tools only (grep, sed, awk, comm, cmp, join), run in the session's shell between runs. Their outputs are saved under `b1/c1/readings/`, so every figure in section 3 is backed by a file. These are records, not v13 inputs.
- **Log corrections.** Two appended lines fix earlier entries:
  - the `bash -c "$CMD"` form of the launches from c1-b on;
  - c1-d's start time: the start was 16:00:24Z, and the gate passed at 16:01:15Z.
- **V13CHECK (corrected by the fixer).** A V13CHECK of `lib-v13.sh` preceded the by-hand lib calls (cont-check, hc),
  and a V13CHECK of each called script preceded every by-hand v13 call: launch, cleanup, pathguard, greps and backup
  (`actions-v13.log`). **But `lib-v13.sh`, which `launch-v13.sh` (L17) and `cleanup-v13.sh` (L14) source, was not
  V13CHECKed by hand with them:**
  - after a gated run, with no by-hand lib check since: cleanup at 15:47:54Z, 15:54:41Z, 16:00:08Z and 16:58:36Z, and
    the launches of c1-b (15:48:04Z), c1-c (15:54:54Z) and c1-d (16:00:19Z) (`actions-v13.log` L1659, L1660, L1693,
    L1694, L1728, L1729, L1763). The last by-hand lib check before them was 15:40:01Z; lib was checked after that only
    inside wrap's whole-list check in the lock (15:40:46Z, 15:48:10Z, 15:55:00Z, 16:01:15Z);
  - lesser cases with no run in between, resting on a lib check made shortly before: the first cleanup at 15:39:17Z
    (lib 15:38:52Z), c1-a's launch at 15:40:26Z (lib 15:40:01Z), the backup push at 17:00:50Z (lib 17:00:39Z), and on
    2026-12-12 the devcmp retake at 19:00:22Z (lib 19:00:12Z).
  `lib-v13.sh` read e241fd1c at every check, by hand and in the lock, through 17:01:04Z, so nothing changed; the breach is
  procedural. It is the pattern of RB-5a-1's item (h) and ruling (xxxiv), which the brief's "(lib included)" was to close.
- **Launch-line exactness (fixer).** c1-b's LAUNCH line (log L35, 15:48:04Z) says "a direct Bash call"; the note 11 s
  later (L37) says the logged text was run as `bash -c "$CMD"` from a shell variable. The line was inexact when written
  (RB-5a-1's item (g) class); no file was used. c1-a's run form is stated only by L30 ("a direct Bash call") and by L37's
  "Later launches the same way". Item (e) of section 4.
- **Launch label (fixer).** Log L30 says the label `c1-<step>` and the out folder are "per spec 1.1/1.4"; spec 1.1 names
  the step labels only and 1.4 the folder. The label was the implementer's choice, as section 3 and item (b) say; an
  appended CORRECTION line in the log records this.
- **110a dated text (fixer).** `dated-2026-12-12-snippets-diag-110a.md` (f433c972) section 2 gives the original file's
  counts as "before: 14, 49, 7", which sums to 70. The original `b1probes/snippets-1-2/expected.tsv` (24a74b51) has 14
  DECISIVE, **50** EXPECT and 7 DIAG (71 rows). The text is hashed and listed and is not edited; the corrected file's
  figures (13, 47, 11) are right.

## 6. Final state

(log, after the backup; see section 7)

| Item | State |
|---|---|
| gated.txt | `none 2026-12-13T16:56:46Z` |
| running-stages.txt | `none 2026-12-13T17:01:04Z` (sha256 525551b6) |
| live and processes | `live` empty; no dotnet, MSBuild, VBCSCompiler, node, npm or flock process |
| /tmp and telemetry | /tmp NuGet* entries 0; TelemetryStorageService entries 0 |
| disk | /home/user 50488 MiB free |
| backup branch | `claude/busy-lamport-m3yprr-sjl155-backup` = 4d452454 |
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

**The backup, in order:**
1. **Message.** `b1/notes/RB-5a-1r-backup-d-stop/backup-message.txt` (88f344a7): subject `SJL-15: `, then the body, then
   trailers.txt's two lines appended by `cat`.
2. **Staging.** 95 files staged to `BACKUP_SRC` by `cp -p` (an inline loop, no script file); list `files.txt`
   (ba7ab0aa), sums `staged-sha256.txt` (28700303):
   - commit-id, path guard and greps outputs;
   - each step folder's `hashes.txt`, `check-step.*`, `env.txt`, `archive.txt`, `freeze.txt`, `warnings-check.txt`, the
     step-c files, the classifier summaries, `probes-b1.txt`, and the logs' run-step, watchdog, gate and script-check files;
   - the readings;
   - c1-dev4's devcheck, devcmp and hashes;
   - the 109a and 110a dated files;
   - the form check;
   - the first stop's backup records;
   - the pin-check output;
   - this report and the stage log as they stood;
   - the prestart log, plan.md and the cont list.

   Machine records and disk logs were left out.
3. **Hygiene.** V13CHECK `lib-v13.sh` and `backup-v13.sh` OK; `backup-v13.sh --no-push` rc 0, `hygiene OK`
   (`hygiene-no-push.txt`).
4. **ls-remote before the push:** bcfd8479f9fec04317d6184bb0278ccdb473a7e2, as expected.
5. **Push.** V13CHECK `backup-v13.sh` OK, then `backup-v13.sh <message>` rc 0. It pushed **4d452454c424c8afdbe2d37eff88c00f50007548**
   (tree 70dbfc0a; parents bcfd8479 and 783e5759), a fast-forward bcfd8479..4d452454 (`backup-push.txt`).
6. **After the push.**
   - ls-remote after: 4d452454.
   - `b1/notes/plan.md` gained the line `2026-12-13T17:00:55Z backup pushed: ...`.
   - The staged files were unchanged at the push: their sums equal `staged-sha256.txt`.
   - The staging folder was removed.

This was the only push. `sjl-15-5` was not pushed.

**Not in the backup (added by the fixer).** Backup 4d452454 holds the report as c650c2bd and the stage log's first 53
lines. The report's final text (0b0b1ef7 before the fixer; the fixer's text, whose sum the log records) and log lines
54 onward exist only on local disk. The next backup must carry `RB-5a-1r-report.md` and the whole
`RB-5a-1r-actions.log` as they then stand; a line in `b1/notes/plan.md` records this. The fixer pushed nothing.

## 8. Fixer's corrections (2026-12-13, after the three review lenses)

The fixer read each finding against the files. No gated run, build, launch, devcheck, devcmp or v13 script was run. No
gated output, `hashes.txt`, commit, branch, cont list, running-stages row or dated (hashed) text was written, and
nothing was pushed. State re-read at 17:10Z: `sjl-15-5` and the worktree at 783e5759 with `status --porcelain --ignored`
0 lines; gated.txt `none 2026-12-13T16:56:46Z`; running-stages `none 2026-12-13T17:01:04Z`; cont list aea5179d. The
report and the stage log are not cont-listed.

| Finding | Held? | What was done |
|---|---|---|
| Step a's P message move `a\|P\|T041624\|module` is outside 8.1 a's text and set down only as a session reading (design lens, should-fix) | yes, in part: 8.1 a does not name it, but predeclared.md 3.2 and correspondence row MR1 name exactly this move and its cause (EE0168 -> EE0170), so it is an omission of the design's text, not an unforeseen move | Section 3.1 corrected; drafted as companion owner question **Q-155-69** (section 4), Recommended "admit by a dated text amending 8.1 a", to be settled before any retake; Q-155-68 option 1 names it |
| Q-155-68's options do not say what happens to `$REF` under a new list; cost may be too low (design lens, should-fix) | yes | Options 1 to 3 now say: `$REF` stays, as a session reading for the owner to confirm (reference mode reads no list; no script checks `$REF`'s list), or RB-4 is retaken as (xxii) did, about 4.3 h more, with the Recommended label weighed again. The 3 h figure is stated for commit 1 alone |
| `lib-v13.sh` not V13CHECKed by hand with the launches and cleanups (gate lens, should-fix; records lens, nit) | yes (`actions-v13.log` L1659, L1660, L1693, L1694, L1728, L1729, L1763; lesser cases L1618, L1626, L1767 and the 2026-12-12 devcmp retake at 19:00:22Z, L1613) | Section 5 corrected (the "no rule was set aside" and V13CHECK claims); not written as a DEPARTURE line, because spec 6.4 and `lib-v13.sh` `dep` refuse a DEPARTURE after the event: an appended CORRECTION line in the stage log records it, and item (d) drafts it for the session as ruling (xxxiv) did, with the single pattern for the retake |
| c1-b's LAUNCH line inexact when written (gate lens, nit) | yes; already corrected by log L37 | Section 5 procedure point; item (e) for the retake brief |
| Final report and log lines 54-59 are in no backup (gate lens and records lens, nit) | yes | Section 7 note; one line appended to `plan.md`; item (f). Nothing pushed |
| The 110a dated text's "before: 14, 49, 7" (design lens, nit) | yes (original: DECISIVE 14, EXPECT 50, DIAG 7) | Recorded in section 5; the hashed text is not edited |
| Log L30 says the launch label is "per spec 1.1/1.4" (design lens, nit) | yes | Appended CORRECTION line in the stage log; section 5 note; item (b) kept |
| Section 4 does not say what NEXT_Q becomes (records lens, nit) | yes | Numbering line added: Q-155-70 if Q-155-68 and Q-155-69 are both asked (Q-155-69 if only Q-155-68 is) |
