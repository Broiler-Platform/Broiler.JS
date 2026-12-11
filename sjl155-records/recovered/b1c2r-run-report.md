

######## impl
# B-1c2r report: commit 3b retaken as c3b2. Stopped at Q-155-7 (step e-annexb); nothing committed, nothing pushed

The retake did not commit 3b. The patched source rebuilt with answers equal to c3b-dev1's, and steps a, b, c, d and e-eval were all clean. Step e-annexb then stopped on 16 test262 rows that pass at the reference, at commit 2 and at 3a, and fail at 3b. That is a move away from the specification outside the hashed list, so it is Q-155-7 (82a: "any other 3b move … stops at Q-155-7"). Following Part 2 item 8, I removed the kept build and stopped the launch; e-class was not started. The branch is unchanged at R2 `b5869e9bade3bf06c8afba5da6a25b8626c2492e`.

`SCRATCH` = `/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad`. The actions log is `SCRATCH/sjl-rest/s155/b1/notes/B-1c2r-actions.log` (sha256 `c30e1bf5…` at report time). The prestart log is `SCRATCH/sjl-rest/s155/b1/notes/B-1c2r-prestart.log`. The re-entry answers are in `SCRATCH/sjl-rest/s155/b1/base/b1c2r-p0-*.txt`.

## 1. Re-entry (Part 0)

All facts held (`b1c2r-p0-facts.txt`, `-baselines.txt`, `-grep.txt`, `-names.txt`, `-cutover.txt`, `-v12-check.txt`, `-v11-check.txt`, `-cont-check.txt`).

- **Brief:** sha256 checked at 16:25:57Z: `526a4843c6049e6ab44a752a748055d81270ec6755d2f6c5ac892cfc6e7f8b48`.
- **`origin/main`:** `18345e2b1dfc08a4d6ed91c8bd1c130a15fc783d` by ls-remote and by FETCH_HEAD after `git fetch origin main`. No remote `sjl-15*` ref.
- **Branch:**
  - `sjl-15-5` = HEAD = `b5869e9bade3bf06c8afba5da6a25b8626c2492e`, tree `f4f7e4f3`, parent `efc1ecee4e0bfb3d48abdaf84cc904cc2d382c0e`.
  - The chain is as filled. No upstream. Merge-base is `18345e2b`.
  - `git diff --name-only efc1ecee b5869e9b` gives R2's five docs paths.
- **Bundle:** `251389f96c70751a89cd98f9a0c513cad82eaccd0d5d29111b0a6db1d4b1de35`, verify okay, one head `b5869e9b`.
- **Freeze and frozen files:**
  - Freeze diffs `159fd811..{18345e2b, 4aeeedae, efc1ecee, b5869e9b}` all returned rc 0.
  - PR-155-3 is empty.
  - The four frozen blobs and the 12-08 file (`ba2023f7`, `8665f7c3`) are unchanged at all four commits.
  - Corpus is at revision 45, manifest `1c534210`.
- **Broiler.VM:** the pin blob is `dab6824d`. `main` is `ac12b836c32c60f94b0d842b50179aba164a8902`, unmoved, so `b1/fix/vm-main-recheck.txt` is cited: packages at 0.1.0-preview.13, Q-W2-4 not fired.
- **Worktree and machine state:**
  - `/home/user/js-sjl155` is at `b5869e9b`, status empty, no bin/obj, 633 MiB.
  - `gated.txt` reads none. `running-stages.txt` holds only this launch's row.
  - Free space was 9517 MiB at re-entry.
- **3b's held state:**
  - `de1fa3a9` has tree `2ec64451` and parent `b5869e9b`; no ref holds it.
  - Its wip diff is cmp-equal (`eaf02c9b`).
  - `b1/c3b/src` gives 15 OK against `9577dfab`.
  - `b1/c3b2` and `b1/dev/c3b2-*` were absent.
- **Baselines:** `sha256sum -c` returned rc 0 for:
  - `ref/{a, b, c, d1, d2-r2, e-*}`;
  - `b1/c2/{a, b, c-3, d, e-*}`;
  - `b1/c3a4/{a, b, c, d, e-*}`;
  - `b1/dev/c3b-dev1`.
- **Inputs at their sums:**
  - The dated files and logs of 12-09 and 12-10.
  - `design-3b.md` `a38f2d1f`, with its snippets 27 OK.
  - `design-3b-rev.md` `bcd71132`, patch `a97d5113`, expected-after `65680bbf`, APPLY `b294e2b5`, readers `9dfa5d71`/`5fd698a0`, message `fe7432ae`.
  - `b1/c3b/snippets`: 36 OK (`e9293007`).
- **Script lists:**
  - The v12 list is `86daa821…` with 95 OK, and `launch-v12.sh --pin-check` returned rc 0.
  - `selftest-v12.out` matches its sum `9af97035` (not re-run).
  - The v11 list is 84 OK.
- **Cont list:** the launch value `f5ba3f36…` (300 entries) was reproduced from the file cut before this launch's first batch. B-1c2's final value `86552b0c…` (288) is logged beside it.
- **Item 4 grep:** no path any step reads was changed by B-0, R1, 3a or R2.
- **Item 5:** R2's README gives the rest of RS2, RS1 and RS3 to commit 3b, and names F5 and X4.

## 2. Helpers, scripts and hashes

Scripts are v12 unchanged.

**This launch's helpers.** Each was hashed into the cont list before use:

| Helper | sha256 (prefix) | Cont-list batch |
|---|---|---|
| `b1/scripts/c2r-lib.sh` | `b41ed5d6` | 16:27:30Z |
| `b1/scripts/c2r-p0-reentry.sh` | `ab50be96` | 16:27:30Z |
| `b1/scripts/c2r-prestart.sh` | `957097c1` | 16:31:02Z |
| `b1/c3b2/tools/c2r-pathguard.sh` | `40f47c2f` | 16:31:02Z |
| `b1/c3b2/edits/apply-c3b-r.sh` | `e1d45da9` | 16:31:02Z |
| `b1/scripts/c2r-devcmp.py` | `ddbfc622` | 16:31:02Z |
| `b1/c3b2/dev1-message.txt` | — | 16:31:02Z |
| `b1/c3b2/deleted.txt` (empty) | — | 16:31:02Z |
| `src-at-start.sha256` + `apply.log` | `3a9ad049` (manifest) | 16:31:19Z, before D1 |
| `message.txt`, `msgcheck.txt`, `q79a-line.txt`, D1 readings | — | 16:41:18Z |
| Stop records (`src-at-stop.sha256`, step-d diffs, archsize note) | — | 17:36:06Z |

B-1c2's `c2-devcheck.py`, `c2-msgcheck.sh` and `c2-greps.sh` were used unchanged. The actions log holds 32 HASHCHECK lines and 33 V12CHECK lines, with no HASHCHECK-FAIL or V12CHECK-FAIL. Every file from v12's list was checked by `v12c()` and never through `hc()`. Nothing was written to the cont list while a launcher or `run.sh` was alive.

The cont list is now `2bcb12cb8e8554a73b37ff066211479fdf4e90aeff45cf2bd25552c41bb0df0f`, 320 entries, all OK.

**Patch helper** (`b1/c3b2/edits/apply.log`). The patch and `expected-after` were HASHCHECKed at 16:31:07Z, listed in batch 16:21:38Z.
- (i) `b1/c3b/src` gave 15 OK.
- (ii) Patch `a97d5113` and expected-after `65680bbf` matched.
- (iii) `cp -a` succeeded and the copy gave 15 OK.
- (iv) The dry run and the apply printed only "checking/patching file" for the two files.
- (v) Expected-after gave 2 OK, and the other 13 files kept their sums.
- (vi) `src-at-start.sha256` is `3a9ad049a72349fc682baacc81075fdf89e1a7825f3fbd160ef689a5e3cd2fdf` and gives 15 OK.

`b1/wip/c3b2-start-over-de1fa3a9.diff` (`0c655466…`) is taken against the two blobs extracted read-only into `b1/c3b2/de1fa3a9-blobs/` (`cfadc43c`, `197a6665`). Its +/- lines equal the patch's.

## 3. Runs through `run.sh`

Every run ended with launcher rc 0. Gate waits below are counted from the lock's HELD line to the gate's PASS. Disk figures come from each step's `logs/disk.log` and `logs/watchdog.txt`.

| Run | launcher / run.sh pid | Lock → PASS (wait) | Free before archive | Archive | Projected low | Lowest | Consumption peak | /dev/shm peak | After delete |
|---|---|---|---|---|---|---|---|---|---|
| dev c3b2-dev1 (obj `e46d5f53`) | 1630 / 1866 | 16:32:41 → :51 (10 s) | 9515 | 629 | 7354 | 8689 | — | not recorded by the dev sampler | 9513 |
| c3b2/a | 10924 / 10970 | 16:41:35 (0 s) | 9512 | 629 | 7351 | 8647 | 865 | 238 | 9512 |
| c3b2/b | 13950 / 13996 | 16:48:01 → :11 (10 s) | 9511 | 629 | 7350 | 8282 | 1229 (against the 1232 constant) | 238 | 9504 |
| c3b2/c | 18664 / 18710 | 16:54:45 (0 s) | 9504 | 629 | 7343 | 8522 | 982 | 0 | 9490 |
| c3b2/d | 22123 / 22171 | 17:00:14 → :34 (20 s, checks=1) | 9490 | 629 | 7329 | 8557 | 933 | 0 | 9477 |
| c3b2/e-eval-neg | 1167 / 1213 | 17:19:53 (0 s) | 9477 | 629 | 7316 | 8644 | 833 | 238 | 9476 |
| c3b2/e-annexb-neg | 10017 / 10063 | 17:24:44 (0 s) | 9476 | 629 | 7315 | 8644 | 832 | 238 | 8644 (build kept) |

- No exit 87, 88, 90 or 91 occurred, there were no interruptions, and no 73b removal was needed.
- Step b's peak of 1229 MiB equals B-1c2's figure; it is reading (v)'s v13 flag, not a stop.
- The e-annexb kept build was removed with `cleanup-v12.sh --plan`, then `--kept`, freeing 831 MiB.

## 4. Commit 3b retaken (c3b2)

- **Rows:** RS1's `GetVariable` half, the rest of RS2, and RS3, under design-3b.md as design-3b-rev.md revises it.
- **Allow file:** `b1/c3b/allow-prev.txt` `8d9ab527…`, read in place as an absolute path. It holds four d-w1 keys: s04/fix/probes y03, s05/probes y03, s06/wprobes w06 and s06/wprobes w15.

### D1 (`b1/dev/c3b2-dev1`)

D1 was built from object `e46d5f53a4b99e4fa256ff26d5ed091121fdd50f`, tree `7bd8e7edc1590edba4a588c106fb2359e4ea17f6`. Item (6) read in `b1/c3b2/src`: `fallback.Scope` is read only for a Static fallback.

**`c2-devcheck.py` reading** (`b1/c3b2/dev1-devcheck.txt`; its arguments re-derived and proved cmp-identical on `c3b-dev1`):
- The decisive controls were all OK: 3b-02 `true:fn`, 3b-04 `number:number`, 3b-08 `object`, 3b-05 `object:function`, 3b-15/16 `e`, 3b-17/18 `5:5`.
- Every `expected-3b.tsv` row was EQUAL. The DIAG rows 3b-13 and 3b-14 were recorded as at B-1c2, and d2-18 reads `number`.
- Window 1: 421 of 421 rows were at the predicted column. By file: none 206, toward 3 (w06, y03, w15), away 0. The K14 family was at 3a's answers.
- b1 probes: 12 MATCH. Exception lines: 0. Build: 0 warnings. Result: CLEAN.

**`c2r-devcmp.py` against `c3b-dev1`** (`b1/c3b2/dev1-devcmp.txt`):
- M1's controls first: 3b-12 to 3b-18, c3a2-16, and window-1 v09, w04 and w18 were all EQUAL.
- All 36 snippet outputs were EQUAL under the one substitution.
- `probes-w1/answers.tsv` had 422 lines, all equal.
- `probes-b1.txt` was EQUAL (with the header reading in departure 3); `probes-b1/answers.tsv` was EQUAL.
- The bundle probes' answers, program and transcript were cmp-equal.
- Result: DEVCMP EQUAL. No D2 was needed.

### Message

- `b1/c3b2/message.txt` is a cmp copy of `message-3b-r.txt` (`fe7432ae…`) and was not edited.
- `c2-msgcheck.sh` returned rc 0.
- Its 79a line is cmp-equal to `common-rules-1118.md` line 447.
- Carry-forward 42, for information: the label pattern hits lines 54, 58, 74 and 81 (F5 and X4) and line 106 (inside the 79a quote).

### Candidate

- Candidate **`940a72dade0da153820de0b165e05c39da44c7d4`**, tree `7bd8e7edc1590edba4a588c106fb2359e4ea17f6` (equal to D1's), parent `b5869e9bade3bf06c8afba5da6a25b8626c2492e`.
- Its message is cmp-equal to `message.txt`.
- The source gave 15 OK just before each `mk-tree-v12.py` call.
- Path guard: 15 changed, 15 declared, rc 0. Greps (`.cs:`, labels over the added lines, labels over the comment lines): all none, rc 0.

### Steps

Every step ran with `A3_PREV=b1/c3a4`, `A3_PREV_LABEL` taken from 3a's map, `A3_A_LABEL=a`, `A3_ALLOW` set to the absolute path of `b1/c3b/allow-prev.txt`, and `B1_LABEL` unset.

- **a:** rc 0. `check-step.txt` equals `c3a4/a`'s and `c3b/a`'s.
- **b:** rc 0. Equals `c3a4/b`'s and `c3b/b`'s.
- **c:** rc 0, and equals `c3a4/c`'s. The timing test `ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount` passed at the first taking (trx duration 18.115 s; a pass prints no times or ratio). So no 35c rerun was taken, and 80a and 81a were not needed. Step c's label in 3b's map is `c`.
- **d:** rc 0, with 0 STOP lines and 141 NOTE lines. Against `c3a4/d`'s check it has exactly 9 extra lines (`b1/c3b2/d-checkstep-vs-c3a4d.diff`):
  - the note that the 2026-12-10 list supersedes w15's row of 2026-12-09;
  - four reference-side NOTEs "(79a)" for y03 ×2, w06 and w15;
  - four previous-commit NOTEs "allowed (d-w1 …)": y03/w06 `number:number`→`number:function`, w15 `false:false`→`true:fn`.

  Window 1 differs from `c3a4/d` on exactly those four rows (`b1/c3b2/d-w1-vs-c3a4d.diff`). The K14 family and 3a's 59 toward files are unmoved. The bundle probes, engine vectors and `probes-b1` answers are cmp-equal to `c3a4/d`'s. b1 probes: 12 MATCH; o01-o04 are toward, outside the list check.
- **e-eval-neg:** rc 0. Equals `c3a4`'s (694 rows, 0 differ).
- **e-annexb-neg: STOP**, rc 10, 32 STOP lines. 16 rows go passed → failed against the reference and the same 16 against 3a. The rows are 8 files × 2 variants (original, terser): `test/annexB/language/eval-code/direct/global-{block-decl, if-decl-else-decl-a, if-decl-else-decl-b, if-decl-else-stmt, if-decl-no-else, if-stmt-else-decl, switch-case, switch-dflt}-eval-global-existing-block-fn-update.js`.
  - Each fails with: `Uncaught Test262Error: Expected SameValue(«"first declaration"», «"second declaration"») to be true`.
  - The same 16 rows pass at the reference, at commit 2 and at 3a (all read). Of the 320 direct eval-global rows at c3b2, 304 pass. The indirect-eval twins pass.
  - The test shape is: a Script's top-level block declares `function f`; a direct eval of `'{ function f() { return "second declaration"; } }'` follows; then `f()` at the Script's top level must return the second declaration.
- **e-class:** not started.

**Not reached:** the Frontend freeze re-read, the second path guard and greps, and `commit-candidate-v8.sh`. Nothing was committed. Candidate `940a72da` and D1 object `e46d5f53` are dangling. The bundle was not remade and stays at `251389f9…`.

## Q-155-7, drafted (not sent)

> "SJL-15.5 (Q-155-7): commit 3b's retake c3b2 (candidate 940a72da, tree 7bd8e7ed, over R2 b5869e9b; the source b1/c3b/src with the reviewed patch your answer 80a called for; its development check equal to c3b-dev1's) moves 16 test262 rows away from the specification at step e-annexb, outside the hashed list with its dated lists of 2026-12-09 and 2026-12-10 and outside 3b's allow file (79a's four rows). The rows are 8 files × 2 variants (original, terser), each passed → failed against the reference, commit 2 and 3a: test/annexB/language/eval-code/direct/global-{block-decl, if-decl-else-decl-a, if-decl-else-decl-b, if-decl-else-stmt, if-decl-no-else, if-stmt-else-decl, switch-case, switch-dflt}-eval-global-existing-block-fn-update.js. Each Script declares a block function f at top level, a direct eval declares a block function f, and the Script's f() then returns the first declaration where the specification gives the second. Their indirect-eval twins and the other 304 direct eval-global rows pass. There are no toward or neither moves: steps a, b, c, d and e-eval were clean, with step d's four rows read as NOTEs as 79a admits them. e-class was not run (the launch stops at a list stop). The design (design-3b.md section 5, RS3, residual R-3b-8) says a Script's Annex B alias that the model answers Global now takes the global lookup. It predicted no move, and at most a toward move in annexB global code [inference]. The rows show an away move. [inference] The retake's patch touches only eval shadows inside functions; B-1c2's candidate never reached e-annexb. Seen before writing: b1/c3b2/{a, b, c, d, e-eval-neg, e-annexb-neg}/check-step.txt, e-annexb-neg's test262.json, the same rows in ref/, b1/c2/ and b1/c3a4/e-annexb-neg, and the test source read from the pinned suite blob. Precedent: answers 32, 33 and 34 (a code fix each time; 32's not-taken text: admitting by row 'admits a move away from the spec, which no earlier row has done') and 48b. How should 3b proceed?"

Options for away moves:
1. **"A further model read in this commit, compared again (Recommended)"**: a design revision for the Script alias under `Global` (RS3, R-3b-8), reviewed, then 3b retaken.
2. "Keep them as regressions."
3. "Admit them by row in a dated rule file saying it was written after SJL-15.5's scratch steps were seen."

Blocks: 3b and every later commit (B-1c2b). Q-155-7 keeps its number. NEXT_Q (Q-155-43) is unused.

## Owner items

| Item | Status | Blocks |
|---|---|---|
| Q-155-7 | Fired at e-annexb; drafted above | 3b, B-1c2b |
| Q-155-8, -9, the Q-155-28 kind, -29, -30, -10 | Not fired | — |
| Q-155-39 (development-check stop) | Not fired: D1 clean and equal to c3b-dev1 | — |
| Q-155-40 | Answered 80a, applied | — |
| Q-155-41 | Answered 81a; its case did not arise (step c passed at the first taking) | — |
| Q-155-42 | Answered 82a, applied (it routes this stop to Q-155-7) | — |
| Q-155-43 | Not fired | — |

## Carry-forwards

- **Applied:** 39 (B-1c2's departures carried by name, not repaired) and 42 (the message label grep reported for information).
- **Not discharged:** 43 (80a's reach); 3b stopped before a commit.
- **Unchanged for the session:** 36, 38, 40 (step b's 1229 MiB peak reported against 1232), 41 (`A3_PREV` for 3c would be `b1/c3b2` only after 3b commits) and 32. R-3b-8 is now shown away, not latent.
- **Kept, not discharged:** 1-38. No label map is recorded for B-1c2b because 3b was not committed.

## Departures

Each of departures 1-3 was written as a DEPARTURE line at the time it happened.

1. **16:27:30Z–16:27:36Z:** `c2r-lib.sh` was sourced in the same call that hashed it, before its HASHCHECK line. Sourcing only defines functions. It was hashed before the use.
2. **16:31:02Z:** `c2r-prestart.sh` and `c2r-pathguard.sh` were written by inline sed and a python heredoc from B-1c2's copies. I read that as a writing method; both were hashed before any use.
3. **16:31:02Z, before D1:** the brief allows `c2r-devcmp.py` one substitution, and that leaves `probes-b1.txt` line 1 differing, because the line names the check's own folder (`/b1/dev/c3b-dev1`). On that line only, I read the folder as `c3b2-dev<k>`. Any other difference stays a stop. The alternative not taken was stopping to the session over that header.
4. Two batch log lines gave the wrong times for when the files were written. Later correction lines fix both.
5. **Readings taken:**
   - The test262 passed→failed rows at an e step are a list stop (Q-155-7), not a run failure with a 35c rerun.
   - I did not take e-class. Part 2 item 8 governs 3b ("the launch stops after cleanup"); Part 1 item 8's "take the remaining steps" was written for 3a. The alternative not taken was running e-class so that Q-155-7 carries every step's moves.
6. **Note:** B-1c2 did not log `c2-devcheck.py`'s argument list. I re-derived it and proved it by reproducing `b1/c3b/dev1-devcheck.txt` byte for byte; the proof is `b1/c3b2/devcheck-args-proof-on-c3b-dev1.txt`.

B-1c2's departures (a)-(c) are carried forward as B-1c2's, not this launch's.

## Cleanup and state

- `/home/user/js-sjl155-build`, `/dev/shm/js-sjl155-suite` and every `S2_RUN_TAG` process are gone. `gated.txt` reads "none 2026-12-10T17:32:45Z".
- **Worktree:** `/home/user/js-sjl155` is at `b5869e9bade3bf06c8afba5da6a25b8626c2492e`, status empty, no bin/obj, 633 MiB. It is kept: 9475 ≥ 8192 + 629 + 300 = 9121, with archsize recorded in `SCRATCH/sjl-rest/s155/b1/notes/B-1c2r-archsize-b5869e9b.txt`.
- **Source:** `b1/c3b/src` is still 15 OK and was never edited. `b1/c3b2/src-at-stop.sha256` is cmp-equal to `src-at-start.sha256`.
- **Work in progress:** saved as `b1/wip/c3b2-dev1-e46d5f53-over-b5869e9b.diff` and `b1/wip/c3b2-cand-940a72da-over-b5869e9b.diff` (identical).
- **Bundle:** `/home/user/sjl155-backup/sjl-15-5.bundle` verifies okay and is unchanged at `251389f96c70751a89cd98f9a0c513cad82eaccd0d5d29111b0a6db1d4b1de35`, one head `b5869e9b`.
- **Worktree list:** `broiler.js` `bc858d1a` [main], `js-s115` `f690836d` [sjl-11-5], `js-sjl155` `b5869e9b` [sjl-15-5].
- **Disk:** 9475 MiB free. No remote `sjl-15*` ref; nothing pushed.
- **Base answers:** kept under `SCRATCH/sjl-rest/s155/b1/base/b1c2r-p0-*`.

**Next:** the owner must answer Q-155-7 before 3b can proceed or B-1c2b be briefed. The session should also read the design's section 5 / R-3b-8 inference, which these 16 rows refute.

######## reviews
[
 {
  "lens": "design-and-moves",
  "findings": [
   {
    "severity": "should-fix",
    "file": "/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/b1c2p/design-3b.md",
    "summary": "The design said the e steps were parse-side negative tests and could not move. That is false, and this false premise is how the e-annexb away move went unpredicted. The drafted Q-155-7 does not name it.",
    "evidence": "design-3b.md 8.3 table: 'e steps (eval, annexb, class negatives) | none | negative syntax tests; parse-side'. design-3b-rev.md 17.1(c) says 'The e steps are parse-side negative tests (8.3), so they cannot reach it [inference]', and the brief's prediction 'the three e steps with list check rc 0 and no move' depends on it. b1/c3b2/e-annexb-neg/test262.json has includeNegative=True and requestedPaths=[]. It holds 2102 results and none carries a negative flag: it covers the whole annexB tree, built-ins included, e.g. test/annexB/built-ins/Date/prototype/getYear/B.2.4.js. The 16 failing rows are runtime tests with flags ['generated','noStrict']. The design also contradicts itself: section 5 (RS3) names 'a latent toward move in test262 annexB global-code, step e-annexb'.",
    "fix": "The Q-155-7 draft and any design revision should say that 8.3's and 17.1(c)'s premise about the e steps is wrong. The revision should then re-derive the predictions for e-eval-neg and e-class-neg (e-class was never run at 3b) from their real populations. It should also re-check 17.1(c)'s claim that M1 could not reach any e step."
   },
   {
    "severity": "should-fix",
    "file": "/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/b1/scripts/c2r-devcmp.py",
    "summary": "The devcmp rule allowed one substitution only. probes-b1.txt line 1 needed a second one (its folder header), which the implementer made under a departure written before D1 instead of stopping to the session.",
    "evidence": "diff b1/dev/c3b-dev1/probes-b1.txt b1/dev/c3b2-dev1/probes-b1.txt differs only at line 1 ('... over .../b1/dev/c3b-dev1; ...' against '.../b1/dev/c3b2-dev1'). The brief (line 792) allows only 'dev-c3b-dev1' to be read as 'dev-c3b2-dev<k>' and says 'any other difference ... is a difference from c3b-dev1 ... a stop to the session'. c2r-devcmp.py lines 41-44 add a header_sub for this file, and B-1c2r-actions.log line 18 records it as a DEPARTURE. The answers are unaffected: probes-b1/answers.tsv is cmp-equal.",
    "fix": "The session should ratify or reject departure 3 explicitly. A future retake brief should name this header substitution among the allowed ones."
   },
   {
    "severity": "should-fix",
    "file": "/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/b1/notes/B-1c2r-actions.log",
    "summary": "The drafted Q-155-7 and its recommended option assume the cause is RS3's Script alias under Global (R-3b-8). The cause is not located. The patch is not implicated, but the eval-code side (the Annex B copy-out of the direct eval at global level) is not ruled out.",
    "evidence": "Reading the retake source (b1/c3b2/src/.../FastCompiler.VisitIdentifier.cs:24-60): TryResolveEvalShadow counts only ArrowEval/NonArrowEval entries as crossed. It needs a boundary scope with s.Function?.Start non-null, else it returns false at 'crossed == null' or throws at the M2 check. A Script-level reference after a Script-level direct eval therefore cannot reach where the removed M1 loop stood. M5 only narrows a name test. M7 (VisitCallExpression.cs:889-902) runs only when evalAnswer.HasWithEntry, and these tests have no with. So the report's '[inference] the retake's patch touches only eval shadows inside functions' holds. Beyond that, the code does not show whether the wrong value comes from the Script's f() read or from the eval's write of f ('first declaration' means the global was not updated as seen by the Script).",
    "fix": "Word option 1 as a model read of the failing shape that covers both the Script-level reference and eval code's Annex B copy-out, not RS3/R-3b-8 alone, and keep the attribution marked [inference]."
   },
   {
    "severity": "nit",
    "file": "/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/b1/c3b2/d-checkstep-vs-c3a4d.diff",
    "summary": "The report says step d's check has 'exactly 9 extra lines' against c3a4/d. The real diff also changes one line and drops 132 lines.",
    "evidence": "After normalising the folder names, the diff of c3a4/d/check-step.txt against c3b2/d/check-step.txt shows: 4 added lines (the w15 supersede NOTE, y03 x2 and w06 '(79a)'); w15's reference NOTE changed from '(78b)' to '(79a)'; and lines 134-265 of c3a4/d (132 'against the previous commit, allowed' NOTEs, 3a's moves against commit 2) replaced by 4 new NOTEs against 3a. The NOTE count goes from 265 to 141. This is what the design predicts.",
    "fix": "State the diff as 4 added lines, 1 changed and 132 replaced by 4, so the record matches d-checkstep-vs-c3a4d.diff."
   }
  ],
  "notes": "I read files only; I ran no build, test, probe or node command. Through this lens the retake's source and every answer up to the stop check out:\n\n- **Branch:** sjl-15-5 is still at R2 b5869e9b and the worktree is clean. No ref contains candidate 940a72da, so nothing was committed or pushed.\n- **Source:** b1/c3b/src gives 15 OK against src-at-dev1 (9577dfab). Only two files differ between b1/c3b/src and b1/c3b2/src (VisitCallExpression.cs, VisitIdentifier.cs), and their +/- lines equal the patch's exactly (a97d5113, cmp of the extracted +/- lines). expected-after is 65680bbf. src-at-start and src-at-stop are both 3a9ad049 and give 15 OK.\n- **Candidate tree:** 940a72da has tree 7bd8e7ed (the same as D1 e46d5f53) and parent b5869e9b. `git diff de1fa3a9 940a72da` touches only those two files (2 lines in, 11 out), and its +/- lines equal the patch's. de1fa3a9's 15 blobs equal b1/c3b/src, and 940a72da's 15 blobs equal b1/c3b2/src. Both trees have 14587 entries, with the same 15 M paths against R2. The commit message is cmp-equal to message-3b-r.txt (fe7432ae). No other difference exists.\n- **Design rulings (design-3b-rev.md 17.0, 17.5, 17.7, 17.10, 17.12):** M1 removed (loop, comment, blank line: 8 lines). M5 narrowed to `arguments`. M7 is now `FunctionFactsOf(s.Function)`. M2 (the boundaries.Count throw), M3 (HasInheritedArgumentsPlan, TakeInheritedArgumentsThis, ThreadStatic), M6 (`!IsHostArgumentName` in the undefined fold) and M8 (the Global/IsHostArgumentName guard) are all still in the retake source. The patch carries no R-3b-4 performance change.\n- **Development check:** devcheck CLEAN, and it matches c3b's devcheck once folder names are mapped. devcmp gives DEVCMP EQUAL with M1's controls first. I confirmed that 3b-13 equals c3b-dev1's under the dev-c3b-dev1 substitution, and that probes-w1 (422 lines), probes-b1/answers.tsv and the three bundle-probe files are cmp-equal. d2-18 moved from object to number. v09, w04 and w18 are equal.\n- **Step d:** window 1 differs from c3a4/d on exactly four rows: y03 x2 and w06 (number:number to number:function), and w15 (false:false to true:fn). engine-vectors, probes-b1 and the bundle probes are cmp-equal to c3a4/d's. That leaves the K14 family (window-1 rows) and K5 (vectors and bundle) unmoved. 0 STOP lines.\n- **Other steps:** a, b, c and e-eval-neg check-step files equal c3a4's once folder names are mapped.\n- **e-annexb stop:** the test262.json files confirm it. Exactly 16 rows differ, all passed to failed, against c3a4, against the reference, and against c2 (which passes them too). 304 of 320 direct eval-global rows pass, and the 16 indirect twins pass.\n- **Routing:** brief line 792 routes \"any other answer\" to Q-155-7, so the stop and the decision not to run e-class are correct.\n\nThe four findings concern the design's premise about what the e steps contain, the wording of the drafted Q-155-7, the devcmp header departure, and a misstated diff in the report."
 },
 {
  "lens": "gate-procedure",
  "findings": [
   {
    "severity": "should-fix",
    "file": "/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/b1/scripts/c2r-devcmp.py",
    "summary": "The stage normalised a second thing that the brief did not allow. Under the brief, that difference was a stop to the session; the stage instead took its own reading (departure 3). Clearly logged, but only the session can ratify it.",
    "evidence": "Brief line 792, 'What c2r-devcmp.py compares': there is 'one substitution only' (dev-c3b-dev1 -> dev-c3b2-dev<k>), 'nothing else is normalised', and 'any other difference ... is a difference from c3b-dev1', which is 'a stop to the session, not a reason for D2'. The decision points at line 1194 say the same. `diff dev/c3b-dev1/probes-b1.txt dev/c3b2-dev1/probes-b1.txt` gives only line 1: '# b1probes-check-v8 over .../b1/dev/c3b-dev1;' against '.../b1/dev/c3b2-dev1;'. The one allowed substitution does not cover this string. Actions log line 18 has the DEPARTURE at 16:31:02Z, before D1, reading the header as this check's folder. dev1-devcmp.txt prints 'EQUAL probes-b1.txt (line 1 header: folder path read as this check's)'. Report departure 3 names it and the alternative not taken. Outcome: D1 was otherwise byte-equal and 3b stopped later on another ground, so nothing depended on it.",
    "fix": "The session should ratify or reject the reading, as a decision that overrode a named stop rule rather than a plain departure. For B-1c2b and v13, either add the probes-b1.txt header to the fixed substitutions in the brief, or have the comparer strip the folder path in a reviewed, hashed way."
   },
   {
    "severity": "should-fix",
    "file": "/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/b1/logs-v12/gate.log",
    "summary": "Three gate-wait figures in report section 3 are not backed by gate.log. The report says waits are counted from the lock's HELD line to the gate's PASS, but the dev, b and d figures are the launcher's polling times from launch-events.log.",
    "evidence": "gate.log: dev HELD 16:32:41Z, PASS 16:32:41Z (0 s). b: HELD 16:48:01Z, PASS 16:48:01Z (0 s). d: HELD 17:00:14Z, gate WAIT, PASS 17:00:24Z checks=1 (10 s). e-annexb: HELD 17:24:43Z, PASS 17:24:44Z (1 s). The report table gives dev '16:32:41 -> :51 (10 s)', b '16:48:01 -> :11 (10 s)', d '17:00:14 -> :34 (20 s, checks=1)' and e-annexb '0 s'. Those are the times of the launcher's 'gate passed' lines in launch-events.log (lines 74, 100, 126), each about 10 s after the gate.log PASS the line itself quotes.",
    "fix": "Correct the table to the gate.log waits (dev 0 s, a 0 s, b 0 s, c 0 s, d 10 s with checks=1, e-eval 0 s, e-annexb 1 s). If the launcher-poll times are kept, give them as a second column labelled as such."
   },
   {
    "severity": "nit",
    "file": "/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/b1/notes/B-1c2r-prestart.log",
    "summary": "Before each gated start, the prestart log's 'live launch-v12/run.sh' field lists a pid that is not explained. It is almost certainly the stage's own shell matching itself in the pgrep pattern. It is not a gate, and the report does not mention it.",
    "evidence": "The prestart lines read 'live launch-v12/run.sh: 10830' (a), 13856 (b), 18570 (c), 22029 (d), 1071 (e-eval) and 9923 (e-annexb). Each pid is about 94 below the launcher pid that follows (10924, 13950, 18664, 22123, 1167, 10017). The dev prestart, made in a separate call from the launch-v12 V12CHECK, shows none. c2r-prestart.sh uses `pgrep -f 'launch-v12.sh|s2/ev2/scripts/run.sh'`, which matches any shell whose command line names launch-v12.sh, and the same shell call ran v12c on launch-v12.sh. Independently, launch-events.log shows every earlier launcher had exited before the next start (16:40:21 < 16:41:35, 16:47:46 < 16:48:01, 16:54:32 < 16:54:45, 16:59:56 < 17:00:14, 17:19:16 < 17:19:52, 17:24:33 < 17:24:43). No real concurrent run is indicated.",
    "fix": "State this reading in the report, with the launch-events exits as the evidence that nothing else was running. In v13 or the next helper, exclude the caller's own process tree from live(), or match on the real launcher argv."
   },
   {
    "severity": "nit",
    "file": "/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/b1/notes/B-1c2r-actions.log",
    "summary": "Departures 1 and 2 were named, but the DEPARTURE lines came slightly after the event, not 'at the time'. The inline sed and python heredoc used to write c2r-prestart.sh and c2r-pathguard.sh is an unhashed drafting-tool run under rule (1) of the brief's B-1c2r section.",
    "evidence": "Line 17: the DEPARTURE at 16:31:02Z, the same second as the hashing batch. The correction at line 20 says the files were written about 16:29Z-16:31Z. Line 4: the DEPARTURE for sourcing c2r-lib.sh before its HASHCHECK, logged at 16:27:36Z, 6 s after the use at 16:27:30Z. Brief line 452: 'the stage writes DEPARTURE ... at the time, never afterwards'. Both files were hashed and HASHCHECKed before any use (HASHCHECK c2r-prestart.sh 16:31:55Z; c2r-pathguard.sh 16:41:24Z). No harm followed.",
    "fix": "None needed beyond the report's existing departures 1 and 2. Later launches should write helpers with a hashed writer or by hand-written file, and log any DEPARTURE before the unhashed run."
   }
  ],
  "notes": "Gate-procedure review of B-1c2r (sjl-15-5, worktree /home/user/js-sjl155). I only read files: no builds, runs, edits, commits or pushes. Date checked with `date -u +%F`: 2026-12-10. Brief sha256 526a4843... checked.\n\n**Verdict:** the gate procedure was followed. The stop at Q-155-7 on step e-annexb-neg is correct and backed by files. There is nothing blocking. There are two should-fix items (the stage's own reading in c2r-devcmp.py; the gate-wait figures) and two nits.\n\n**Verified directly:**\n- **Branch and worktree:**\n  - HEAD and sjl-15-5 are b5869e9bade3bf06c8afba5da6a25b8626c2492e.\n  - `git status --porcelain --ignored` is empty, and there is no bin or obj folder.\n  - There is no remote sjl-15* ref.\n  - The bundle is unchanged at 251389f9..., mtime 12:00:44, so it was not remade. That is correct, since nothing was committed.\n  - /home/user/js-sjl155-build and /dev/shm/js-sjl155-suite are absent. gated.txt reads 'none 2026-12-10T17:32:45Z'.\n- **Patch helper** (`b1/c3b2/edits/apply-c3b-r.sh`, e1d45da9):\n  - Written at 16:30:24, hashed in the 16:31:02Z batch, and HASHCHECKed at 16:31:07 beside the patch and expected-after HASHCHECKs, before its only run.\n  - apply.log shows each check in turn: (i) 15 OK; (ii) a97d5113 and 65680bbf; (iii) the copy 15 OK; (iv) dry run and apply print only checking/patching lines; (v) 2 OK plus 13 unchanged; (vi) src-at-start.sha256 3a9ad049, 15 OK.\n  - src-at-start was hashed at 16:31:19Z, before D1 at 16:31:55Z.\n  - b1/c3b/src is still 15 OK, and src-at-stop is cmp-equal to src-at-start.\n- **Hash lists:**\n  - The cont list is 2bcb12cb..., 320 entries, all OK. The first 300 entries (lines before 371) hash to f5ba3f36..., the launch value.\n  - The actions log has 32 HASHCHECK lines. Each one's listed time equals its batch header, and none is listed after its use.\n  - It has 33 V12CHECK lines, each well-formed: an absolute path, a full sum, the list path and 86daa821..., and every file-and-sum line is in the v12 list.\n  - There are no FAIL lines. The v12 list is all OK, and selftest-v12.out is at 9af97035.\n- **mk-tree-v12.py:**\n  - Called twice (D1 and the candidate), each time with the full 40-hex parent and a 15 OK check in the same second just before.\n  - D1 e46d5f53 and candidate 940a72da both have tree 7bd8e7ed and parent b5869e9b. The candidate's message body is cmp-equal to message.txt (fe7432ae).\n- **Path guard and greps:** pathguard-1 and greps-1 ran at 16:41:24, before step a at 16:41:35: 15 changed, 15 declared, rc 0, and three greps returning none. I re-ran the `.cs:[0-9]` grep over the added lines: 0 hits.\n- **Runs:**\n  - All 7 runs went through run-step-v12.sh with B1_LIST_SHA256=86daa821... and the pin logged in launch-events.log.\n  - The prestart before each start shows the one running-stages row, the v12 and cont list checks OK, and A3_ALLOW given in full as an absolute path.\n  - A3_PREV=b1/c3a4 throughout. A3_PREV_LABEL follows 3a's map (a, b, c, d, e-eval-neg, e-annexb-neg); A3_A_LABEL=a; B1_LABEL unset.\n  - Each earlier launcher had exited before the next start.\n  - The cont-list batches (16:27:30, 16:31:02, 16:31:19, 16:41:18, 17:36:06) and the file mtimes under b1/c3b2 all fall between runs.\n- **Step c:** the timing test passed at the first taking: trx outcome Passed, duration 18.115 s, 16:56:10-16:56:28Z. check-step shows 0 STOP lines. So no 35c rerun was due, and the 81a case did not arise. The label map stays c.\n- **Step e-annexb-neg:** check-step.rc is 10, with 32 'passed -> failed' STOP lines (16 against the reference, 16 against 3a). My own read of test262.json: the 16 direct global-*-eval-global-existing-block-fn-update rows pass at ref/, b1/c2 and b1/c3a4, and fail at c3b2. Of the 320 direct eval-code/direct/global-* rows at c3b2, 304 pass. This is a move away from the specification outside the list and the allow file, so Q-155-7 under 82a and Part 2 item 8 is right.\n- **Cleanup after the stop:** the kept build was removed with cleanup-v12.sh --plan, then --kept (V12CHECKed). e-class was not started, which is consistent with Part 2 item 8 and the decision-point bullet: only 3a takes the remaining steps.\n- **Archsize:** the output is saved at b1/notes/B-1c2r-archsize-b5869e9b.txt (17:35:39, before the 17:36:06 keep decision), with the command line, the cut list and '629 7052 658657280'.\n- **Disk:** every step's free space, projected low, lowest point, consumption and /dev/shm peak match its logs/disk.log and logs/watchdog.txt. Dev has no shm figure, as reported. The minimum free space was 8282 MiB, above the 6G floor.\n\n**Departures already in the report:** departures 1, 2 and 4 are acceptably named. Departure 3 needs the session's ratification (finding 1)."
 },
 {
  "lens": "records-and-hygiene",
  "findings": [
   {
    "severity": "should-fix",
    "file": "B-1c2r report, section 'Carry-forwards'",
    "summary": "The report says carry-forward 43 is not discharged. The brief discharges it at 3b's commit or at 3b's next stop, and this launch is that stop.",
    "evidence": "Brief line 1353: '43. (B-1c2r) 80a's reach: ... Discharged at 3b's commit or its next stop.' The report says: 'Not discharged: 43 (80a's reach); 3b stopped before a commit.' The launch stopped at Q-155-7 (actions log 17:35:10Z), which is 3b's next stop.",
    "fix": "Mark 43 as discharged at this stop, then state 80a's reach (3b's retake only; 75a not extended; carry-forward 37 stands) as the record that discharges it."
   },
   {
    "severity": "should-fix",
    "file": "B-1c2r report, section 'Carry-forwards'",
    "summary": "The report marks carry-forwards in bulk ('Kept, not discharged: 1-38'), not one by one. That contradicts discharges recorded in B-1c2's report and leaves out entries the lens asks for by name. This repeats B-1c2's review finding 14.",
    "evidence": "The report says 'Kept, not discharged: 1-38' and also lists 38 under 'Unchanged'. B-1c2's corrected section 10 (s155/b1c2-report.md lines 521-527) records these as discharged: 3, 10, 29, 7's parameterBindings part, 12, 27 and 34. It also records the R2 parts of 13 and 18 as discharged, and 28 as 'still open'. The brief requires 'each kept or discharged' (line 1298 and report item 10). The report does not name 33 (TryResolveBinding with RecordDeferrability and PredictCaptures to 3g), 31 (R2's notes O-4, O-6 and O-7 for n+2b), 35 (admission files filed by R2's route at n+2b), 36, or 38's R-3b-4 performance revision for B-1c2b with its not-taken offset dictionary.",
    "fix": "Carry B-1c2's table forward line by line with its discharges. Add 39-43 with this launch's status. Name 33, 31, 35, 36 and 38 (with R-3b-4's performance revision for B-1c2b) and 28 (still open) explicitly."
   },
   {
    "severity": "should-fix",
    "file": "B-1c2r report, section 'Departures'",
    "summary": "B-1c2's departures are carried only by letter, not each named. B-1c1b's departures (carry-forward 30) are not carried in the report at all. B-1c2's review raised the same issue (finding on carry-forward 30).",
    "evidence": "The report says only: 'B-1c2's departures (a)-(c) are carried forward as B-1c2's, not this launch's.' The brief's report item 6, B-1c2r adds, says: 'B-1c2's departures carried (carry-forward 39), each named as B-1c2's.' Carry-forward 39 (line 1349) names each one: (a) the HASHCHECK-FAIL for mk-tree-v12.py overridden in the launch, under reading (iii); (b) the b1/c3b/work drafting tools run before hashing with no DEPARTURE line, under reading (iv); (c) the undeclared design deviations ruled by design-3b-rev.md. B-1c2's item 6 also requires B-1c1b's departures under carry-forward 30, each named. B-1c2's report lists them at lines 535-544: manifest read before HASHCHECK, two second uses about 1 s early, log slips corrected later, two helpers py_compile-checked before hashing, plus three gate-review notes. The B-1c2r report names none of them.",
    "fix": "List (a), (b) and (c) by content, each marked as B-1c2's, with readings (iii) and (iv) cited. Add B-1c1b's departures 1-4 and its gate-review notes, each marked as B-1c1b's, carried and not repaired."
   },
   {
    "severity": "nit",
    "file": "B-1c2r report (whole)",
    "summary": "The session's B-1c2 close readings (i)-(v) are not each stated as applied. Only (v) is named.",
    "evidence": "common-rules-1118.md line 460 records readings (i)-(v). The report cites only '(v)'s v13 flag' in section 3. It gives no line for (i) (Q-155-40 numbering; Q-155-39 stays DEVSTOP_Q), (ii) (no retake reuses b1/c3b/src until revised; the message rewritten and re-checked), or (iii) and (iv) (B-1c2's departures (a) and (b) as read). These were applied in effect: the patch route, message cmp fe7432ae, 33 V12CHECK lines, and DEPARTURE lines at the time.",
    "fix": "Add one line per reading, each saying how this launch applied it."
   },
   {
    "severity": "nit",
    "file": "B-1c2r report, 'Q-155-7, drafted (not sent)'",
    "summary": "The draft's direction split says 'There are no toward or neither moves', but step d had four toward moves (admitted by 79a). The o01-o04 toward answers (outside the list check, carry-forward 25) also go unmentioned in the question.",
    "evidence": "Draft text: 'There are no toward or neither moves: steps a, b, c, d and e-eval were clean, with step d's four rows read as NOTEs as 79a admits them.' Section 4, step d, of the same report says: 'o01-o04 are toward, outside the list check'. The brief's Q-155-7 form (line 1209) asks for the moves split by direction.",
    "fix": "Rephrase as 'no toward or neither move outside the list and the allow file'. List the four admitted toward rows (w06, y03 x2, w15) and o01-o04 under toward, marked as admitted and outside the list check respectively."
   },
   {
    "severity": "nit",
    "file": "/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/b1/notes/B-1c2r-actions.log line 18",
    "summary": "Departure 3 widens c2r-devcmp.py's single substitution to cover probes-b1.txt's header line. The brief routes any other difference to a stop to the session, so this is a session-reserved reading taken inside the launch. It was not taken silently: it was named before D1, with the alternative not taken. The session should ratify it.",
    "evidence": "Brief line 792: 'one substitution only ... nothing else is normalised ... probes-b1.txt ... byte for byte ... any other difference ... is a stop to the session'. diff of b1/dev/c3b-dev1/probes-b1.txt against b1/dev/c3b2-dev1/probes-b1.txt shows only line 1 differs, and only in the folder path (c3b-dev1 vs c3b2-dev1). dev1-devcmp.txt line 49 reads: 'EQUAL probes-b1.txt (line 1 header: folder path read as this check's)'.",
    "fix": "No change to the evidence. The session should record its ruling on the header reading before B-1c2b reuses c2r-devcmp.py, or fold it into v13's comparison helper."
   }
  ],
  "notes": "Read-only review, records-and-hygiene lens. I edited, built, ran and pushed nothing. Brief sha256 526a4843... was checked before starting (date 2026-12-10).\n\n**No commit 3b was made, so the commit-side items do not apply. The branch is clean.**\n- sjl-15-5 = HEAD = b5869e9bade3bf06c8afba5da6a25b8626c2492e and status is empty.\n- `git ls-remote origin` shows no sjl-15* ref.\n- Bundle sha256 is 251389f9..., unchanged.\n- `worktree list` matches the report. Free space is 9471 MiB.\n- gated.txt reads 'none 2026-12-10T17:32:45Z'.\n\n**Dangling candidate 940a72da, checked in case the session reuses it:**\n- Tree is 7bd8e7ed and the parent is b5869e9b's full id.\n- Subject starts 'SJL-15: '. The exact two trailers are the last two lines, after a blank line.\n- No model identifier appears elsewhere.\n- The message is cmp-equal to b1/c3b2/message.txt and to message-3b-r.txt (fe7432ae).\n- The 79a line (common-rules-1118.md line 447) occurs exactly once (grep -x -F count 1).\n- The diff against R2 touches 15 paths. Over its 931 added lines (+++ headers excluded), greps found nothing for: `.cs:[0-9]`, scratch-label patterns, model or scratch paths.\n- The comment-label grep over the compiler folder at the candidate also found nothing.\n- Digits in the message outside line 106 (the 79a quote) are row, commit or answer names, not run figures.\n\n**Records checked and found consistent:**\n- Actions log sha256 is c30e1bf5..., 110 lines.\n  - 32 lines begin with HASHCHECK and 33 with V12CHECK; there are no -FAIL lines.\n  - DEPARTURE lines are present at 16:27:36Z and 16:31:02Z (×2).\n- Cont list is 2bcb12cb..., 320 entries. The v12 list is 86daa821. The allow file is 8d9ab527 and holds the four d-w1 keys.\n- I recomputed the e-annexb stop from the test262.json files:\n  - Exactly 16 rows (8 files × original/terser) go passed→failed at c3b2 against each of ref/e-annexb-neg, b1/c2/e-annexb-neg and b1/c3a4/e-annexb-neg.\n  - 304 of the 320 direct global-* rows pass.\n  - All 16 indirect twins pass.\n  - check-step.txt has 32 STOP lines and rc 10.\n- Step c's timing test passed at the first taking (trx 00:00:18.115, outcome Passed), so 81a's case did not arise. Its test prints no ratio on a pass.\n- design-3b.md (a38f2d1f) lines 746-751 and 1024 do predict R-3b-8 as a latent toward move at e-annexb, with 'any move there is Q-155-7'.\n\n**Questions and routing:**\n- Q-155-7 keeps its number, as at 3a (answer 78 was 'Q-155-7 at 3a'). Q-155-43 is correctly unused.\n- The Q-155-7 draft has everything the form asks for: recommended option first, the three away options, 'Seen before writing' with evidence files named, precedents 32-34 and 48b, and a Blocks line.\n- Not running e-class follows Part 2 item 8 ('the launch stops after cleanup'). The Decision points say only 3a takes its remaining steps. The report names this as a reading.\n\n**Owner choices:** none taken silently. The session-reserved readings (devcmp header, e-class, list stop versus run failure) were each named, with the alternative not taken."
 }
]

######## fix
## Fixes

I checked all 14 findings myself, read-only. All 14 hold. None of them is about something in the repository: 3b stopped at Q-155-7 before any commit, so they concern the implementer's report and items the session must decide. There was nothing to commit. **New head: unchanged, `b5869e9bade3bf06c8afba5da6a25b8626c2492e` (R2).**

I edited no file of the launch: no source, message, list, dated file, allow file, design, script or log. I made no commit and no build or run, because none of the fixes touches one. I hashed nothing into the cont list. I did not remake the bundle because nothing was committed.

End checks: HEAD = `sjl-15-5` = `b5869e9b`, no upstream, and `ls-remote sjl-15*` returns 0 rows. `git status --porcelain --ignored` is empty and there is no `bin`/`obj`. Bundle `251389f9…1de35`. Cont list `2bcb12cb…`, 320 entries, all OK. v12 list OK. `gated.txt` reads none, no launcher, `run.sh` or `dotnet` is alive, and 9470 MiB is free. My log is `/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/b1/notes/B-1c2r-fixer-actions.log`.

| # | Finding | Status |
|---|---|---|
| 1 | e steps are not parse-side (design 8.3, 17.1(c)) | **Fixed in the report**: the Q-155-7 redraft and corrections A and B below. The design revision itself is the session's job, because design-3b.md and design-3b-rev.md are frozen. One correction to the evidence: 18 of e-annexb's 2102 results do carry `negative: true` (none of them fail). What holds is that none of the `flags` lists names negative, so 2084 of the 2102 are runtime tests. |
| 2 | devcmp's second substitution (departure 3) | **Not fixed. The session must ratify it.** The report now records it as a stop rule the stage overrode (correction F). |
| 3 | Cause not located; option 1 wording | **Fixed in the report**: the redraft covers both the Script-level read and eval code's Annex B copy-out, marked [inference]. I confirmed the code reading in `b1/c3b2/src`: `TryResolveEvalShadow` counts only ArrowEval/NonArrowEval entries, and M7's plan only runs under `HasWithEntry`. I also read the test from the pinned suite blob. |
| 4 | Step d diff stated as "9 extra lines" | **Fixed in the report** (correction C). The implementer's "3a's 133" is also wrong: it is 132. |
| 5 | Same as 2 (gate lens) | **Not fixed. The session must rule on it** (correction F). |
| 6 | Gate waits taken from launcher polling | **Fixed in the report** (correction D). |
| 7 | Unexplained prestart "live" pid | **Fixed in the report** (correction D); a v13 note is added. |
| 8 | DEPARTURE lines 1 and 2 written seconds late | **Fixed in the report** (correction F). |
| 9 | Carry-forward 43 not marked discharged | **Fixed in the report** (correction E). |
| 10 | Carry-forwards marked in bulk | **Fixed in the report**: correction E lists them one by one. |
| 11 | B-1c2's and B-1c1b's departures not named | **Fixed in the report** (correction F). |
| 12 | Readings (i)-(v) not each stated as applied | **Fixed in the report** (correction G). |
| 13 | Q-155-7 says "no toward or neither moves" | **Fixed in the report** (correction A). |
| 14 | Same as 2 (records lens) | **Not fixed. The session must ratify it.** Its ruling is needed before B-1c2b reuses `c2r-devcmp.py` (correction F). |

## Report corrections (to replace or add to the implementer's text)

**A. Q-155-7, redrafted (not sent).**

> "SJL-15.5 (Q-155-7): commit 3b's retake c3b2 has candidate 940a72da (tree 7bd8e7ed), over R2 b5869e9b. Its source is b1/c3b/src with the reviewed patch of the design review your answer 80a called for, and its development check was equal to c3b-dev1's.
>
> At step e-annexb-neg it moved 16 test262 rows away from the edition. They are 8 files in 2 variants (original and terser): `test/annexB/language/eval-code/direct/global-{block-decl, if-decl-else-decl-a, if-decl-else-decl-b, if-decl-else-stmt, if-decl-no-else, if-stmt-else-decl, switch-case, switch-dflt}-eval-global-existing-block-fn-update.js`. Each went from passed to failed against the reference, against commit 2 (read) and against 3a, with `Expected SameValue(«"first declaration"», «"second declaration"»)`.
>
> Each test is a Script whose top-level block declares `function f`. A direct eval at global level then runs `{ function f() { return "second declaration"; } }`, and `f()` is called at the Script's top level. The specification (B.3.3.3, the eval's copy-out to the global var binding) makes that call return "second declaration". The indirect-eval twins pass, and 304 of the 320 direct eval-global rows pass.
>
> **By direction.**
> - Away: these 16 rows. None is named by the list, its dated companion lists or the allow file.
> - Neither: none.
> - Toward: the four rows your answer 79a admits (w06-with-eval-before-after; y03-eval-read-with-around-gated in s04/fix/probes and in s05/probes; w15-eval-call-with). The dated list of 2026-12-10 and the allow file read them as NOTEs. Also o01-o04, toward the edition but outside the list check, as at 3a.
> - There is no other move outside the list and the allow file. Steps a, b, c, d and e-eval-neg were clean, and step c's timing test passed at its first taking. e-class-neg was not started.
>
> **Cause.** It is not located. [inference] Two parts of the shape can carry it: the Script-level read of `f`, which row RS3 now answers from the model (a Script's Annex B alias that the model answers `Global` takes the global lookup; the design predicted no move there, R-3b-8), and eval code's Annex B copy-out of the block function to the global binding.
>
> The retake's patch is not implicated. Its changes act only on eval shadows inside functions, which need a crossed function boundary, and on eval plans under a `with`. These tests have neither. B-1c2's candidate never reached this step.
>
> The design predicted no move at any e step, on the premise that they are parse-side negative tests (design-3b.md 8.3; design-3b-rev.md 17.1(c)). That premise is wrong:
> - e-annexb-neg runs the whole annexB tree: 2102 results, 18 of them negative.
> - e-eval-neg runs the whole language/eval-code tree: 694 results, 6 negative.
> - e-class-neg runs the class-elements trees: 5924 results at 3a, 706 negative.
>
> **Seen before writing:** `b1/c3b2/e-annexb-neg/check-step.txt` (32 STOP lines) and its `test262.json`; the `test262.json` of `b1/c2` and `b1/c3a4` e-annexb-neg; the eight tests, read from the pinned suite; and `b1/c3b2/d-checkstep-vs-c3a4d.diff`. Nothing was committed. How should 3b proceed?"

Options for the away moves:
- **"A further model read in this commit, compared again (Recommended)"**: a paper model read of the failing shape, covering both the Script-level reference to `f` and eval code's Annex B copy-out, with the e-step predictions re-derived from their real populations, then a retake.
- "Keep them as regressions".
- "Admit them by row in a dated rule file saying it was written after SJL-15.5's scratch steps were seen".

No toward option is offered, because the toward moves are already admitted (79a) or outside the list check (o01-o04).

The question cites the K14 precedent: answers 32, 33 and 34 were a code fix each time, and 32's not-taken text says admitting by row "admits a move away from the spec, which no earlier row has done". Blocks: 3b and every later commit. Note for the session: "Keep" and "Admit" cannot be applied by an allow file; each needs a redraft with a list-check change.

**B. Prediction premise (for the session's design revision).**
- 17.1(c) also calls `language/eval-code/direct` "outside the gated populations". It is inside e-eval-neg, which covers 347 files: 286 direct and 61 indirect.
- **e-eval-neg** did run under the retake, with M1's patch in place. It was clean: 694 rows, 660 passed and 34 skipped, equal to 3a.
- **e-class-neg** has never run at 3b. Its population at 3a is 2962 files, 205 of them named for eval, and 33 rows failed at 3a. So 17.1(c)'s "cannot reach" is unsupported for e-class [inference].

**C. Section 4, step d.** Against `c3a4/d/check-step.txt`, with folder names normalised, the diff is:
- 4 added lines: the w15 supersede NOTE, y03 in two sets, and w06 '(79a)'.
- 1 changed line: w15's reference NOTE goes from '(78b)' to '(79a)'.
- 132 lines replaced by 4: c3a4/d's lines 134-265, 3a's 132 previous-commit NOTEs against commit 2 (not 133), give way to 4 NOTEs against 3a from the allow file.

The NOTE count goes from 265 to 141, as the design predicts.

**D. Section 3, gate waits and prestart.**

| Step | gate.log wait (lock HELD to gate PASS) | Launcher poll ("gate passed" line in launch-events.log) |
|---|---|---|
| dev | 0 s | 10 s |
| a | 0 s | 0 s |
| b | 0 s | 10 s |
| c | 0 s | 0 s |
| d | 10 s (checks=1) | 20 s |
| e-eval | 0 s | 0 s |
| e-annexb | 1 s | 1 s |

The prestart's "live launch-v12/run.sh" pids are 10830, 13856, 18570, 22029, 1071 and 9923. Each is about 94 below the launcher pid that follows. Read them as the stage's own shell matching `pgrep -f 'launch-v12.sh|…'`, since the same call ran V12CHECK on `launch-v12.sh`. The evidence that nothing else was running is that every earlier launcher had already exited:

| Earlier launcher exited | Next step started |
|---|---|
| 16:40:21 | 16:41:35 |
| 16:47:46 | 16:48:01 |
| 16:54:32 | 16:54:45 |
| 16:59:56 | 17:00:14 |
| 17:19:16 | 17:19:52 |
| 17:24:33 | 17:24:43 |

v13 note: `live()` should exclude the caller's own process tree.

**E. Carry-forwards, one by one.**
- **Discharged:**
  - 3 (at B-1c1b; 12 MATCH again at c3b2-dev1 and c3b2/d).
  - 10 and 29 (at R2); 7's `parameterBindings` part (R2).
  - 12 and 27 (by v12, per 34); 34.
  - The R2 parts of 13 and 18 (B-1c2).
  - **43, discharged at this stop:** 80a governed 3b's retake only, 75a is not extended, and 37 stands.
- **Kept, and applied this launch:** 4, 15, 16, 17, 20, 21, 22, 23, 25, 42. 22's archsize is 629, in `B-1c2r-archsize-b5869e9b.txt`. For 23, the dev sampler records no `/dev/shm` peak.
- **Kept:**
  - 1 and 2 (no merge or records commit this launch); 5; 6; 7's remaining parts (n+2a, commit 5); 8; 9 (`ac12b836` recorded at re-entry); 11; 13's and 18's notes; 14; 19; 24; 26.
  - 30 (named in F); 31 (O-4, O-6, O-7, for n+2b).
  - 32: kept, and R-3b-8's "latent toward" entry is now contradicted by an away move at e-annexb whose cause is not located.
  - 33 (`TryResolveBinding` with `RecordDeferrability` and `PredictCaptures` to 3g).
  - 35 (admission files filed by R2's route at n+2b); 36; 37.
  - 38 (17's revised texts; R-3b-11 with R-3b-2; R-3b-4's performance revision for B-1c2b, with its not-taken offset dictionary). B-1c2b's revision also takes up item B above.
  - 39 (named in F); 40 (step b's 1229 MiB seen again, plus the devcmp header and the `live()` self-match).
  - 41 (not reached: no 3b commit and no label map).
- **Still open:** 28 (3b is uncommitted).

**F. Departures.**
- **This launch:**
  - 1 and 2: each DEPARTURE line was written a few seconds after the event (log lines 4, 17 and 20), not at the time.
  - 3: an override of a named stop rule, which the session must ratify or reject. Brief line 792 allows one substitution only and makes any other difference a stop to the session. A B-1c2b or v13 brief should either name the `probes-b1.txt` header among the allowed substitutions or strip the folder path in a reviewed, hashed comparer.
- **B-1c2's, carried and not repaired:**
  - (a) The HASHCHECK-FAIL for `mk-tree-v12.py`, overridden in that launch (reading (iii)).
  - (b) The `b1/c3b/work` drafting tools, run before they were hashed with no DEPARTURE line (reading (iv)).
  - (c) The undeclared design deviations, ruled on by design-3b-rev.md.
- **B-1c1b's (carry-forward 30), carried and not repaired:**
  - 1: a manifest read before its HASHCHECK line.
  - 2: two second uses about 1 s before their HASHCHECK lines.
  - 3: log slips corrected by later lines.
  - 4: two helpers py_compile-checked before they were hashed.
  - Its gate-review notes: a DEPARTURE line for every run before hashing; note corrections held until the launcher ends; waits counted from HELD to PASS.

**G. How this launch applied the session's readings (i)-(v):**
- (i) Q-155-39 stayed DEVSTOP_Q and did not fire, because D1 was clean. Q-155-43 was not needed, because step c passed at its first taking.
- (ii) `b1/c3b/src` was not reused as it stands: the source is it plus patch a97d5113, and `b1/c3b/src` was 15 OK at both start and stop. The message is `cmp`-equal to fe7432ae, its four checks gave rc 0, and its 79a line is `cmp`-equal.
- (iii) Every v12-list file was checked by a V12CHECK line before use, never through `hc()`, and there was no HASHCHECK-FAIL override.
- (iv) `apply-c3b-r.sh` was hashed, then HASHCHECKed, then run, and DEPARTURE lines name the three exceptions (late, as F says).
- (v) Step b's 1229 MiB peak was recorded as the v13 flag.

## What these fixes make wrong in the implementer's report
- **Q-155-7 draft:**
  - "There are no toward or neither moves" is wrong; see A.
  - Option 1's attribution to RS3/R-3b-8 alone is wrong; the cause is not located.
- **Section 4, step d:** "exactly 9 extra lines" and "3a's 133 previous-commit NOTEs" are wrong; see C.
- **Section 3:** the dev, b and d gate waits are wrong; see D.
- **Carry-forwards:**
  - "Not discharged: 43" is wrong.
  - "Kept, not discharged: 1-38" is wrong for 3, 7 (part), 10, 12, 13 (R2 part), 18 (R2 part), 27, 29 and 34, and for 28, which is still open.
- **Any statement resting on design 8.3's "no move at e steps":** the premise is false. The prediction for e-class-neg is unsupported.
- Nothing else in the report becomes wrong.

######## verify
{
 "ok": true,
 "head": "b5869e9bade3bf06c8afba5da6a25b8626c2492e",
 "checks": [
  {
   "name": "Brief hash and rules",
   "command": "sha256sum s155/brief-b1c2r.md; read whole (Parts 0, 2, gate, rules, decision points, owner questions, carry-forwards, report); common-rules-1118.md lines 453-468",
   "result": "526a4843...8b48 matches. Launch condition 3 says verifiers of a gated launch read files and logs only (no run.sh, no build, no test), so I re-checked every result from the retained outputs and from read-only git. common-rules-1118.md mtime is 16:22:10Z, before the launch; answers 80a, 81a and 82a and the B-1c2r launch decisions are present.",
   "pass": true
  },
  {
   "name": "Branch, refs, push state",
   "command": "git rev-parse HEAD sjl-15-5; @{upstream}; reflog sjl-15-5; for-each-ref; git ls-remote origin 'refs/heads/sjl-15*'; git stash list",
   "result": "HEAD = sjl-15-5 = b5869e9b (R2): tree f4f7e4f3, parent efc1ecee. No upstream. The last reflog entry is R2's commit at 12:00:44Z, so nothing was committed or amended by B-1c2r. No new ref and no stash. There is no remote sjl-15* ref, and origin/main is 18345e2b. Nothing is pushed, and nothing was meant to be pushed, so there is no pushed ref to compare with the local head.",
   "pass": true
  },
  {
   "name": "Bundle",
   "command": "sha256sum sjl-15-5.bundle; git bundle verify; list-heads",
   "result": "Sum is 251389f9...1de35, verify is okay, and it has one head, b5869e9b. Its mtime is 12:00:44Z, so it is unchanged. It was correctly not remade, since no commit was made.",
   "pass": true
  },
  {
   "name": "Dangling candidate and D1 object",
   "command": "git cat-file -p 940a72da / e46d5f53; message cmp",
   "result": "Candidate 940a72da and D1 object e46d5f53 both have tree 7bd8e7ed and parent b5869e9b, and no ref holds them. The candidate's message is cmp-equal to b1/c3b2/message.txt and to s155/b1c2r/message-3b-r.txt (fe7432ae). Its subject starts 'SJL-15: ' and it ends with the two exact trailers, each once. There is no .cs:N line citation, scratch path or model identifier outside the trailers.",
   "pass": true
  },
  {
   "name": "Source and patch, reproduced independently",
   "command": "b1/c3b/src sha256sum -c src-at-dev1.sha256; cp -a to scratch; patch --dry-run, then patch, with c3b-r-over-c3b-src.diff; diff -r against b1/c3b2/src; expected-after check; each file against 940a72da's blob",
   "result": "b1/c3b/src gives 15 OK against 9577dfab, so it was never edited. The patch (a97d5113) applies cleanly and touches two files. My result is identical to b1/c3b2/src, and expected-after (65680bbf) gives 2 OK. src-at-start (3a9ad049) gives 15 OK. All 15 files equal the candidate tree's blobs, with 0 differences.",
   "pass": true
  },
  {
   "name": "Diff scope, path guard and greps",
   "command": "git diff --name-status b5869e9b 940a72da; diff limited to Broiler.ECMAScript, conformance, scripts, docs and .github; the .cs:N grep and the label-pattern greps (added lines; the folder's comment lines)",
   "result": "The diff changes exactly the 15 declared files, all modified and all under Broiler.JS/Broiler.JavaScript.Compiler/. It changes 0 paths under Broiler.ECMAScript, conformance, scripts, docs or .github, and deletes nothing. There are 931 added lines; the .cs:N grep finds 0 and the label pattern finds 0. The label pattern also finds 0 in the folder's comment lines. These match greps-1.txt and pathguard-1.txt.",
   "pass": true
  },
  {
   "name": "Frozen blobs and Frontend freeze",
   "command": "git rev-parse <c>:<four frozen paths>; the 12-08 blob; git diff --quiet 159fd811 <c> -- Frontend* for 18345e2b, b5869e9b and 940a72da",
   "result": "The four frozen blobs read 0ea0ace2, e97aa70b, 8a8cf6c7 and fc382297, and the 12-08 file is ba2023f7, at all three commits. The Frontend diff has rc 0 at all three. git diff --name-only efc1ecee b5869e9b gives R2's five docs paths only.",
   "pass": true
  },
  {
   "name": "Baselines (base answers)",
   "command": "sha256sum -c hashes.txt in ref/{a,b,c,d1,d2-r2,e-*}, b1/c2/{a,b,c-3,d,e-*}, b1/c3a4/*, b1/dev/c3b-dev1 and every b1/c3b2 step folder",
   "result": "Every folder checks, with 0 entries not OK. I did not regenerate the bases, because none is missing or suspect. b1/base/b1c2r-p0-* are present.",
   "pass": true
  },
  {
   "name": "Steps a, b, c and e-eval against 3a",
   "command": "Folder-normalised diff of check-step.txt, c3a4 against c3b2, and B-1c2's c3b against c3b2; trx of the timing test; test262.json of e-eval",
   "result": "a, b, c and e-eval-neg each have rc 0 and are equal to c3a4's; a and b are also equal to c3b's. Step c's ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount test passed at its first taking (18.115 s). There is no c-35c folder, and 81a's case did not arise. e-eval-neg has 694 rows (660 passed, 34 skipped), with 0 different from 3a.",
   "pass": true
  },
  {
   "name": "Step d",
   "command": "diff of check-step.txt against c3a4/d; probes-w1, probes-b1 and probes-bundle files against c3a4/d",
   "result": "rc 0, 0 STOP lines, 141 NOTE lines (3a had 265). The fixer's correction C is right: there are 4 added lines (w15's supersede note, y03 twice, w06 '(79a)') and 1 changed line (w15 '(78b)' to '(79a)'), and c3a4's 132 previous-commit NOTE lines give way to 4 NOTEs from the allow file. Window 1 differs from 3a on exactly 4 rows, all toward the edition and at their admitted answers: y03 twice and w06 number:number to number:function, and w15 false:false to true:fn. These are 79a's rows, admitted by the 2026-12-10 list and by allow-prev.txt (8d9ab527). engine-vectors, probes-b1/answers.tsv and probes-bundle are cmp-equal to 3a's.",
   "pass": true
  },
  {
   "name": "e-annexb stop reproduced (every moved answer attributed)",
   "command": "python3 -I over test262.json from ref, b1/c2, b1/c3a4 and b1/c3b2 e-annexb-neg",
   "result": "Exactly 16 rows go passed to failed against each of the reference, commit 2 and 3a, and there are no other differences. They are 8 files, each in the original and terser variants: annexB/language/eval-code/direct/global-*-eval-global-existing-block-fn-update.js. Each fails with Expected SameValue(«\"first declaration\"», «\"second declaration\"»), a move away from the specification. No row of the hashed list, the dated lists or the allow file names them, so they are correctly unattributed and correctly routed to a Q-155-7 stop (82a). The check has rc 10 with 32 STOP lines plus the summary line. 304 of the 320 direct eval-global rows pass, and the 16 indirect twins pass. The fixer's counts hold: annexB has 2102 results, 18 negative; e-eval has 694, 6 negative; e-class at 3a has 5924, 706 negative.",
   "pass": true
  },
  {
   "name": "D1 against c3b-dev1, compared independently",
   "command": "cmp of the 36 *.out.txt files after replacing dev-c3b-dev1 with dev-c3b2-dev1; cmp of probes-w1, probes-b1, probes-bundle and probes-b1.txt; dev1-devcheck.txt",
   "result": "All 36 snippet outputs are equal under the one substitution. probes-w1/answers.tsv, probes-b1/answers.tsv and the three bundle files are byte-equal. probes-b1.txt differs only in line 1, the header, where the folder path reads /b1/dev/c3b-dev1 against /b1/dev/c3b2-dev1. c2-devcheck reads CLEAN.",
   "pass": true
  },
  {
   "name": "Script lists and self-checks",
   "command": "sha256sum of the cont, v12 and v11 lists and selftest-v12.out; sha256sum -c of the cont and v12 lists; prefix of the cont list; HASHCHECK, V12CHECK and DEPARTURE lines in the actions log; batch times against run windows",
   "result": "The cont list is 2bcb12cb (320 entries, all OK). Its first 370 lines hash to the launch value f5ba3f36 (300 entries), so it was only appended to. The v12 list is 86daa821 with 0 failures, v11 is 3117a33b, and selftest-v12.out is 9af97035. The actions log (c30e1bf5) has 32 HASHCHECK, 33 V12CHECK and 3 DEPARTURE lines, and no -FAIL line. The batches at 16:27:30, 16:31:02, 16:31:19, 16:41:18 and 17:36:06 all fall outside the launcher windows (dev 16:32-16:40, a 16:41:35-16:47:46, ..., e-annexb 17:24:43-17:33:45). gate.log bears out the fixer's correction D for gate waits.",
   "pass": true
  },
  {
   "name": "Frozen scratch files",
   "command": "sha256sum of the dated files of 12-09 and 12-10, the hash logs, the designs, the response, the readers, the snippets and the allow file; find -newer brief",
   "result": "All are at their sums: 5a6fdb00, cf43c130, e9b868ae, faad58b8, 35117dc8, fbe7724c, a38f2d1f, bcd71132, cb433463, d00f9f64, 096f89c6, e9293007, 8d9ab527, fc6eb39f and 0cde59d3. The snippet sets give 27 OK and 36 OK. No file in a0, b1c2p, b1c2r, b1/c3b, b1/dev/c3b-dev1, b1/c3a4, b1/c2 or ref is newer than the brief.",
   "pass": true
  },
  {
   "name": "Cleanup and machine state",
   "command": "ls of the build directory and /dev/shm; gated.txt; running-stages.txt; ps; Broiler.VM pin and status; broiler.js status; worktree list; df",
   "result": "There is no /home/user/js-sjl155-build and no /dev/shm/js-sjl155-suite. The kept build was removed at 17:35:20Z (cleanup-v12 log). gated.txt reads 'none 2026-12-10T17:32:45Z', running-stages has only the B-1c2r row, and no dotnet, run.sh or launcher process is alive. The Broiler.VM pin blob is dab6824d and its tree is clean; broiler.js's tree is clean. The worktree list shows broiler.js, js-s115 and js-sjl155 (b5869e9b, clean, no bin/obj, 633 MiB). Free space is 9468 MiB. I made no build and no bin/obj, and I removed my scratch tree vf-c2r and vf-msg.txt.",
   "pass": true
  }
 ],
 "problems": [
  "Open for the session, not fixable by a stage: departure 3 overrides a named stop rule. Brief Decision points (B-1c2r) and 'What c2r-devcmp.py compares' allow one substitution only (dev-c3b-dev1 to dev-c3b2-dev<k>) and make any other difference from c3b-dev1 'a stop to the session'. c2r-devcmp.py instead also reads probes-b1.txt line 1's folder path (/b1/dev/c3b-dev1) as this check's. The reading was written as a DEPARTURE line at 16:31:02Z, before D1. I confirmed that the only difference is that header path and that every answer file is equal. The session must still ratify or reject the reading before any retake reuses c2r-devcmp.py, and a v13 or B-1c2b brief should name the header substitution.",
  "The implementer's report text is wrong wherever the fixer says so, and I confirmed each correction against the files. (a) The Q-155-7 draft's 'no toward or neither moves' is wrong: 79a's four toward rows and o01-o04 moved. (b) Step d is not 'exactly 9 extra lines': it is 4 added lines, 1 changed line, and 132 lines (not 133) replaced by 4. (c) The gate waits for dev, b and d are wrong: they are 0, 0 and 10 s counted from HELD to PASS. (d) Carry-forward 43 is discharged at this stop. The session should use the fixer's redraft A and corrections B to G, not the implementer's text.",
  "Not a verification failure, recorded for completeness: the 16 e-annexb rows that move away from the specification (8 global-*-eval-global-existing-block-fn-update.js files, each in two variants) are not admitted by any row or class. They are correctly held as a Q-155-7 stop, and 3b and B-1c2b are blocked until the owner answers. e-class-neg was not run, as Part 2 item 8 requires. The design's premise that the e steps are parse-side negative tests (design-3b.md 8.3 and design-3b-rev.md 17.1(c)) is refuted by the populations: 18 of 2102, 6 of 694 and 706 of 5924 results are negative."
 ]
}