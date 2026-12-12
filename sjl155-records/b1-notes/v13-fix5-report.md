######## fix
Fix 5 is in and the whole self-test passed for the new list: 633 passed, 0 failed. **New B1_LIST_SHA256 = `b35620e6b3db1804ef22e3472fd3d0ed9a7fd7c90d1ab53f5d1470b322b31dbc`** (26 entries), replacing `0e8f4607`. Nothing gated ran and nothing was pushed. The self-test's own fake-mode calls of `launch-v13.sh` and `run-v13.sh` ran under reading (xix). I did not touch the cont list: listing the dated text and its companion list before RB-4's retake is still yours.

**1. The 105a dated text and its list**
- The text is `b1/notes/dated/dated-2026-12-12-b1probes-reference.md`, in the same form as the 93a text.
  - It quotes 105a and 99a word for word from the records (L975, L941).
  - It names both probes with their first-taking answers, read from `ref-list62c97c31-20261212/d/probes-b1.txt` (393ae692, L54 and L76), and their manifest answers (`expected.tsv` L53 and L75):
    - `ff2-arrow-destructured`: reference `undefined`, manifest `5`.
    - `blockargs-arrow-non-simple-after`: reference `THROWS TypeError: undefined is not a function`, manifest `"function|fn"`.
  - It records ff2 as a base-engine residual, with the design citations (design-1-1c L605, design-2 L391, design-3a L655 and L929-934).
  - It says the first-taking answers are records only. Commits are compared with the retaken `$REF/d`.
- The list is `b1/notes/dated/b1probe-ref-2026-12-12.tsv`, at the new config constant `B1REF_LIST`. It has three rows:
  - `ff2-arrow-destructured 1 * reference`
  - `blockargs-arrow-non-simple-after 1 2 reference`
  - `blockargs-arrow-non-simple-after 3a * manifest`

**2. v13 changes**
- **`config-v13.sh`** gains three constants:
  - `B1REF_LIST`, the list's path (also rebased in self-test mode).
  - `B1REF_PROBES`, the two probes 105a names; only these may have a `reference` row.
  - `B1REF_COMMIT_ORDER="1 1a 1b 1c 2 3a 3b 3c 3d 3e 3f 3g"`, the order the ranges are read in. The 3c to 3g ids come from b1-replan-draft L47; that ordering is my reading, for you to confirm.
- **`check-step-v13.py`** gains `b1ref-check` and the `--b1ref-list/-order/-probes` options. At a commit's step d:
  - A listed probe inside a reference row is compared with the answer in this run's reference `rows.tsv`. A match writes `INFO ... read against the reference (105a)`; a move is a STOP, even if the new answer matches the manifest.
  - A listed probe with no reference answer, or with no reading, is also a STOP.
  - Outside the range, 99a's manifest rule applies, and the line names the list row.
  - The reference run is unchanged (REFDIFF/FLAG); the list is noted in the header but not read.
  - A commit id outside the order, a missing `--commit-id`, the `strict` probe rule, or any step other than d is refused (rc 2).
- **`prestart-v13.sh`** refuses (91) any launch whose commit is not `REF_BASE` while the list is missing, not in the cont list, or malformed.
- **`run-step-v13.sh`**, at a commit's step d:
  - refuses (rc 2) a commit id outside the order;
  - refuses (91) a list that is missing, not in the cont list, malformed, or not in a recorded cont list by the first launch of any commit (my mechanical form of "written before commit 1");
  - otherwise passes the list to check-step.
- **Self-test section 23** has 67 cases covering every branch:
  - check-step's reference, move, manifest-range and refusal branches;
  - `b1ref-check` on the fixture list, on the real list, and on 11 malformed lists;
  - prestart's and run-step's refusals end to end.
- **On real data:** a copy of the first-taking ref-d, read as a commit's step d, gives 11 STOPs without the list. With it, commits 1 and 2 give 9 (the probes commit 1's design moves) and commit 3a gives 10, with blockargs back under 99a.
- **Docs:** the spec has a revision note, a new paragraph in 2.6 item 3, 4.4, self-test item 23, N-33, and the section 8 and 9 rows. The README has a fix-5 section, the table rows and R-31.

**3. Folder renames and the retake plan**
- Done at 09:09:36Z, after the DEPARTURE line for 09:09:28Z:
  - `$S/ref` → `$S/ref-list62c97c31-20261212`
  - `$S/ref-verify` → `$S/ref-verify-list62c97c31-20261212`
- Both file lists (in `b1/work-rb4/`) check after the move. Each kept tree has a `KEPT-NOTE.txt`, and `RB-4-actions.log` has a path-map line. These folders are records: no script reads them.
- `RB-4-retake-plan.md` is rewritten:
  - **Smoke:** yes, smoke-3 under the new list, using smoke-2's command form. Reasons: reading (xviii), and the container restarted since smoke-2.
  - **Order:** smoke-3, ref-a to ref-e-class-neg, check-ref facts, then refv-a to refv-e-class-neg with refv-b included.
  - **Fallback per (xxi):** if ref-b (or smoke-3) ends with any rc other than 0, RB-4 stops before launching anything more.

**4. Lists and copies**
- The old list is kept as `v13/work/list-0e8f4607.txt`; pre-fix copies are in `v13/work/pre-fix-5/`.
- The new MANIFEST covers the same 44 paths; 7 sums changed.

**Decisions for you**
- **How many `refv-*` steps.** Reading (xxii) says "six refv-*, refv-b included", but taking every reference step again gives seven. I recommend all seven. Please confirm before refv-a; if you meant six, the one left out needs a DEPARTURE line.
- **Development checks will fail on these two probes.** `devcheck-v13.py` still needs every B-1 probe to MATCH for CLEAN, so commit 1's development checks will report ff2 and blockargs as NOT CLEAN. I left devcheck alone because the brief limited fix 5 to step d. This needs either a further v13 fix or a session reading before commit 1's first development check.
- **If the retaken ref-d answers either probe differently** from the first taking, the scripts will compare commits with the new answer. That should come to you before commit 1.

**Checks:** the scratchpad scan for secret values (outside `dl/`) found nothing. No file I wrote holds a model identifier or an address, apart from the self-test's 5 old example placeholders. `gated.txt` and running-stages both read `none`. broiler.js is at 18345e2b and Broiler.VM at 731c0afc, both with no uncommitted changes.

**Sums**
| File | sha256 |
|---|---|
| `scripts-sha256-v13.txt` | `b35620e6b3db1804ef22e3472fd3d0ed9a7fd7c90d1ab53f5d1470b322b31dbc` |
| `MANIFEST.sha256` | `16ff4d67767322712579fd6810e451089f4dccf04626da8604b60a7eb1c4295d` |
| `spec-v13.md` | `6b1fbcf41c2b5c72b27c0486a83b70161fc137e18b3f5674e843abd6f0fbc04c` |
| `README.md` | `d979f5301f88566532217b7a33297cd420bf224a7888672a8d7032446d1d2bae` |
| `config-v13.sh` | `a06742e76c956c895b4e213a2ceb73718ac07fd6135f1f44b8d3567d01f4ea41` |
| `check-step-v13.py` | `5b17a0b7b089b7e029ef0af8eeb506ed70c49917e8c097aad1e8896d803ae9e8` |
| `prestart-v13.sh` | `defe91dc0ee1e630b6104d4b4bc51f3872b275dbcc82cb5df6b9a8ad97f53ad3` |
| `run-step-v13.sh` | `128f03b2a87af1e6372d007c2bbcbb501bd0f93d9357cb333d87597296850070` |
| `selftest-v13.sh` | `d72ab4327e7060565cb9bd94dbf9f71703edf99933d2d18859d99605483d2607` |
| dated text | `0a3374c55589fbb0cf9bb484f333262d4a8f2968bfbecc9a395a4bcec2b52e73` |
| `b1probe-ref-2026-12-12.tsv` | `adc48e8769393a4b1e67b66462d103413685fdaad4fd345b7724320c040f0096` |
| `RB-4-retake-plan.md` | `b95ea18bbb91010e7a0f7781a8e4e67d05b838061c0eae3746bcca28bd375579` |
| `selftest-v13-b35620e6.out` (633/0) | `8a629b77102d49f5c0b3ca2f1215b2deec47be047475a0122309b39db52740f5` |
| `ref-list62c97c31-files.sha256` | `1e80a5650ea5f0de593548ec9834fecf04f209f4005f3597702efdc3208303b6` |
| `ref-verify-list62c97c31-files.sha256` | `ec69f5b6fb90074bd39dcfcd61bf5764f15f68b13beadb006742f3ded91c16f0` |
| `v13-fix5-actions.log` | `273ac1b75b596fa08f95d663adcce86ee24668d9541e749545cf53e0a109e124` |
| cont list (unchanged) | `6eb1929f1c136fa8d94fa3c47cf97d920c35d551c09e8ee1ee833471cf466f21` |

The listed `selftest-v13.out` is back at `8e162b49`, and the self-test run folder is kept as `run-20261212T091902Z-3425`.

Files are in /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155:
- b1/notes/dated/dated-2026-12-12-b1probes-reference.md
- b1/notes/dated/b1probe-ref-2026-12-12.tsv
- b1/notes/RB-4-retake-plan.md
- b1/notes/v13-fix5-actions.log
- v13/scripts-sha256-v13.txt
- v13/MANIFEST.sha256
- v13/spec-v13.md
- v13/scripts/README.md
- v13/scripts/config-v13.sh
- v13/scripts/check-step-v13.py
- v13/scripts/prestart-v13.sh
- v13/scripts/run-step-v13.sh
- v13/scripts/selftest-v13.sh
- v13/selftest/selftest-v13-b35620e6.out
- v13/work/list-0e8f4607.txt
- v13/work/pre-fix-5/
- v13/work/fix5-edit/
- v13/work/fix5-harness/demo-realdata.out
- ref-list62c97c31-20261212/
- ref-verify-list62c97c31-20261212/

######## st
The self-test passed for the new list: **633 passed, 0 failed, rc 0** under `B1_LIST_SHA256=b35620e6b3db1804ef22e3472fd3d0ed9a7fd7c90d1ab53f5d1470b322b31dbc`. Nothing gated ran and nothing was pushed. The transcript, the 105a dated text and its companion list are now in the cont list as one batch.

**Nothing gated**
- Before the run and again after it:
  - `gated.txt` read `none 2026-12-12T08:10:52Z` and `running-stages` read `none 2026-12-12T08:12:00Z`.
  - No file in `logs-v13` is newer than `gated.txt`.
  - There was no dotnet, MSBuild, VBCSCompiler, node, npm or run_test262 process, and no launch/run/wrap/run-step/selftest/procs-v13/flock process.
  - The real `gate.lock` was free. `$BUILD`, `$SUITE` and `$WT` are absent.
- broiler.js is at 18345e2b and Broiler.VM at 731c0afc, both with no uncommitted changes.
- The self-test's own fake-mode calls of `launch-v13.sh` and `run-v13.sh` ran under reading (xix), so I wrote no DEPARTURE line for them.

**V13CHECK and the by-hand check**
- V13CHECK passed against b35620e6 for `lib-v13.sh`, `config-v13.sh`, `selftest-v13.sh` and `check-step-v13.py` (lines in `actions-v13.log`, 09:23:44Z).
- `b1ref-check` on the real list gave `B1REF OK ... adc48e87... rows=3`, before the list was put in the cont list.

**Self-test run (09:23:58Z to 09:25:12Z)**
- No FAIL lines. Section 23 gave 67 PASS.
- The `SELFTEST-LIST` start and end lines both read `b35620e6... 26 OK`.
- Every call in `planted.log` reads `absent`; the three control calls read `present`.
- The run folder is kept as `v13/selftest/run-20261212T092358Z-5865`.
- **Transcript name:** `selftest-v13-b35620e6.out` was already taken by the fix-5 run, which is not in the cont list and which I did not touch. So the transcript has a new name, `selftest-v13-b35620e6-step6.out`. It is byte-identical to the console output.
- The listed `selftest-v13.out` is restored to 8e162b49.
- The transcript has no model-identifier, address or trailer lines.

**Cont list**
- One batch, `# batch 2026-12-12T09:25:29Z`, with three lines (none of these paths was listed before):
  - the transcript;
  - the dated text;
  - the companion list.
- The first 20971 bytes still hash to 6eb1929f, so the list is still append-only.
- HASHCHECK passed for all three entries and `cont-check` returned 0.

**Secret-value scan**
- I used fix 3's scanner (8a93c595), read in full before use and unchanged. It covered the scratchpad except `dl/`. Values were held in memory only: 14 names, 137327 files, 0 read errors, **no hits**. No name or value was written to the log.
- No model-identifier or address pattern appears in `v13-fix5-actions.log`, `actions-v13.log` or the cont list.

**Log times:** the RESULT and TRANSCRIPT lines in `v13-fix5-actions.log` show event times (09:25:20Z and 09:25:25Z) but were written a little later, at about 09:25:40Z. The START line's 09:23:05Z is approximate.

The temporary work folder `v13/work/st-b35620e6-run` was removed after the run. The commands I ran are logged in `v13-fix5-actions.log`.

**Sums**
| File | sha256 |
|---|---|
| `scripts-sha256-v13.txt` (`B1_LIST_SHA256`) | `b35620e6b3db1804ef22e3472fd3d0ed9a7fd7c90d1ab53f5d1470b322b31dbc` |
| `MANIFEST.sha256` | `16ff4d67767322712579fd6810e451089f4dccf04626da8604b60a7eb1c4295d` |
| `selftest-v13-b35620e6-step6.out` (633/0, 663 lines, 45164 bytes) | `1501e39001ed336417fc0fcb61362fb4514a463a008b512b346df0048d03155d` |
| `dated-2026-12-12-b1probes-reference.md` | `0a3374c55589fbb0cf9bb484f333262d4a8f2968bfbecc9a395a4bcec2b52e73` |
| `b1probe-ref-2026-12-12.tsv` | `adc48e8769393a4b1e67b66462d103413685fdaad4fd345b7724320c040f0096` |
| cont list (105 entries, 22074 bytes) | `0dc1fb195ae122c3d1dbb2558024c627eaf528863be534e051eabd7be1b03dd9` |
| `selftest-v13.out` (restored) | `8e162b4943f758a1fc9d09bae25e647d623a776d2837224649856221d16c016b` |
| `v13-fix5-actions.log` | `10bff2e3c9d047bd2e98b7e7f4b643a6bbfb4523b882258340e4d5076708243a` |
| `actions-v13.log` | `29c97eb1d47b00bbda28fcac7cc45ea7f5c4a58a780192b7ff038cea9916f5f3` |

The decisions from fix 5's report are still yours and are unchanged by this step:
- **`refv-*` count:** whether RB-4 takes seven `refv-*` steps or six.
- **devcheck:** devcheck will report ff2 and blockargs as NOT CLEAN at commit 1.
- **Retaken ref-d:** what happens if the retaken ref-d answers either probe differently.

Files are in /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155:
- v13/selftest/selftest-v13-b35620e6-step6.out
- v13/selftest/run-20261212T092358Z-5865
- b1/scripts/scripts-sha256-cont.txt
- b1/notes/v13-fix5-actions.log
- b1/notes/actions-v13.log
- b1/notes/dated/dated-2026-12-12-b1probes-reference.md
- b1/notes/dated/b1probe-ref-2026-12-12.tsv

######## review
**Fix 5 review (read only): 0 blocking, 5 should-fix, 6 nits**

No finding blocks RB-4's retake. The 105a reading is implemented correctly, it cannot be widened, and prestart enforces it. The self-test passed. Should-fix items 1 and 2 need fixing first: the plan names a transcript that was never listed, and the dated text renders badly.

**What checks out**
- **Quotes:** the dated text holds rules L975 (105a) and L941 (99a) byte for byte, each between `~~~~~text` fences. The L975 line hash `620d22ed` and the records-file hash `0ca767a1` both match.
- **Citations:**
  - `probes-b1.txt` (`393ae692`) L54 and L76 are correct.
  - `check-step.txt` L57 and L79 are the two REFDIFF lines.
  - `rows.tsv` (`5f04ee36`) has both `d|b1probe` rows, and `hashes.txt` (`50c053ff`) lists both files.
  - `expected.tsv` L53 and L75, `probes-b1.js` L60 and L82, `design-1-1c` L605, `design-2` L391 and `design-3a` L655, L929-934 and L1026 all match.
- **Both probes and their ranges** are implemented as 105a reads:
  - The list's three rows are tab-exact, and the same rows appear in the dated text.
  - In a reference row, the answer is compared with `$REF/d/rows.tsv`, read through `load_rows`, which checks `hashes.txt`. run-step passes `--ref $REF/$base` (run-step L497-499).
  - Equal gives an INFO line. Any move is a STOP, even when the new answer matches the manifest (check-step L894-912).
  - No reference answer, or no reading, is also a STOP (L899, L914-919).
  - Outside the reference rows, 99a applies.
  - The reference run itself is not judged by the list.
- **It cannot be widened:**
  - Only a probe in `B1REF_PROBES` may have a `reference` row (check-step L686-687), and that constant sits in the v13-listed config.
  - `B1REF_LIST` is a fixed config path. `cont_check` allows each path to be listed only once (lib L168-171), and `hc` needs the listed sum. `listed_by` needs the current sum in a cont list recorded by the first commit launch.
  - So the ranges are frozen at `adc48e87` unless a new v13 list is made.
- **Prestart enforces it:** `launch-v13.sh` L84-86 always runs prestart. Prestart refuses with 91 any launch whose commit is not `REF_BASE` while the list is missing, unlisted or malformed (L79-87).
- **Self-test:**
  - `selftest-v13-b35620e6-step6.out` (`1501e390`): 633 PASS, 0 FAIL.
  - Section 23 has 67 PASS, covering the reference, move, manifest-range, unanswered, no-reference-answer and refusal branches, and prestart and run-step end to end.
  - The demo on real data gives 11 STOPs without the list, then 9, 9 and 10 at commits 1, 2 and 3a.
- **Sums:** every reported sum matches, the v13 list has 26 entries and checks, and the cont list holds 105 entries.
- **Kept folders:**
  - `$S/ref` and `$S/ref-verify` are absent.
  - The kept trees check against their file lists (280 and 91 files, plus the two `KEPT-NOTE.txt`).
  - Both copies of `confine` use `root + "/"`, so the dated folder names fall outside `CONFINE_ROOTS`, and `fix5-demo` was removed.
  - No file I checked holds a model identifier or an address.

**Should-fix**
1. **The retake plan names a transcript that is not in the cont list.**
   - Plan L90 and section 3 item 4 name `selftest-v13-b35620e6.out` (`8a629b77`) and `run-20261212T091902Z-3425`.
   - The cont batch of 09:25:29Z lists `selftest-v13-b35620e6-step6.out` (`1501e390`, run `run-20261212T092358Z-5865`). Its header marks the `8a629b77` file "not listed".
   - The plan was written at 09:21:59Z, before the self-test step, so it is stale.
2. **The dated text renders wrongly in Markdown.**
   - In item 4, the fence opens at an indent of 3, but the rows sit at column 0. That ends the list item, and the indented closing `~~~~~` then opens a fence that never closes.
   - Checked with pandoc (gfm): item 4's code block comes out empty, and "What it does not admit", "How it reads" and "What it decides" all render as code. Only 4 headers are left.
   - The file is to be filed byte-identical, so the fix means a new text, a new path and new cont listing before commit 1.
3. **The `refv-*` count.**
   - Reading (xxii) says "six refv-*, refv-b included". The plan's table (rows 9-15) schedules seven, and spec 3 (N-13) supports seven.
   - The first taking's DEPARTURE (`actions-v13.log` L617) shows six without b, so the reading's text is self-inconsistent.
   - The plan defers this to the session "before refv-a", but row 9 should be marked as a hold so the default cannot go ahead.
4. **devcheck contradicts 105a's "at every commit".**
   - `devcheck-v13.py` L94-107 and spec 5.1 need every B-1 probe to MATCH.
   - So ff2 makes every commit NOT CLEAN, and blockargs does the same until 3a. After a third check that would be a certain DEVSTOP (Q-155-39) at commit 1.
   - The plan's section 7 states this. It does not block RB-4, but it must be settled before commit 1's first development check.
5. **A different retaken answer is guarded only on paper.**
   - The dated text says it is "not read as admitting the new answer by itself" if the retaken ref-d answers either probe differently.
   - The scripts would compare commits with whatever the retaken `$REF/d` holds; only plan section 6 and README R-31 guard this.
   - A mechanical check is worth adding: for example, `check-ref facts`, or run-step at commit 1, comparing `$REF/d`'s two answers with `undefined` and `THROWS TypeError: undefined is not a function`.
   - Related point: `check-ref-v13.py facts` and `retake` take `--ref` and `--verify` as free arguments, and the kept trees still pass their `hashes.txt`. Plan rows 8 and 16 give no command form, so they should spell out `--ref "$REF"` and `--verify "$REF-verify"`. The scripted path (run-step) reads only `$REF`.

**Nits**
- Dated text item 2's "At commits 1, 1a and 2" and the bullet "a commit's step d with either probe unanswered stops" are the session's reading but are not labelled at those points. Item 4 does label the order.
- The dated text's table drops `__reached = true; ` from the programmes it cites at L60 and L82.
- Spec section 8 lists N-33 (L1444) before N-32 (L1445).
- Test 23k checks only that the real list passes `b1ref-check` (rc 0). No test asserts its three rows equal 105a's. The single cont listing pins them, so this is defence in depth only.
- 3c to 3g are inferred from `b1-replan-draft.md`'s "B-1c2b (3c-3g …)", which says those commits are "not re-planned". The order should be confirmed. Commits after 3g are refused at step d (rc 2) rather than read; R-31 says so, and the refusal fails closed.
- If `launch-events.log` has no `start` line for a commit, run-step falls back to the current time (L104-105). That is safe only because a run-step call by hand outside launch would also skip the "before commit 1" proof.

Files reviewed are in /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155:
- b1/notes/dated/dated-2026-12-12-b1probes-reference.md
- b1/notes/dated/b1probe-ref-2026-12-12.tsv
- b1/notes/RB-4-retake-plan.md
- v13/scripts/check-step-v13.py
- v13/scripts/run-step-v13.sh
- v13/scripts/prestart-v13.sh
- v13/scripts/config-v13.sh
- v13/scripts/check-ref-v13.py
- v13/scripts/devcheck-v13.py
- v13/spec-v13.md
- v13/selftest/selftest-v13-b35620e6-step6.out

######## verify
{
 "ok": false,
 "b1_list_sha256": "b35620e6b3db1804ef22e3472fd3d0ed9a7fd7c90d1ab53f5d1470b322b31dbc",
 "cont_sha256": "0dc1fb195ae122c3d1dbb2558024c627eaf528863be534e051eabd7be1b03dd9",
 "checks": [
  {
   "name": "diff vs pre-fix-5 limited",
   "result": "I checked the pre-fix-5 copies against work/list-0e8f4607.txt (0e8f4607) and every copy matches. Only six scripts changed: README.md, check-step-v13.py, config-v13.sh, prestart-v13.sh, run-step-v13.sh and selftest-v13.sh. spec-v13.md also changed; OWNER-QUESTIONS did not. The script changes are all additions for 105a: config adds B1REF_LIST, B1REF_PROBES and B1REF_COMMIT_ORDER (16 lines, none removed); prestart adds the 91 refusal for a commit that is not REF_BASE (12 lines); run-step adds the step-d B1REF block and passes B1REF_ARGS to check-step (22 added, 2 removed); check-step has 132 added and 3 removed. The list still has the same 26 paths, with 6 sums changed. MANIFEST has 7 sums changed (those 6 plus the spec).",
   "pass": true
  },
  {
   "name": "self-test passed for new list",
   "result": "selftest-v13-b35620e6-step6.out (1501e390): 633 PASS, 0 FAIL. The 11 lines that mention FAIL are all PASS lines. Section 23 has 67 PASS. SELFTEST-LIST start and end both read b35620e6 26 OK, and the last line says '633 passed, 0 failed'. The listed selftest-v13.out is back at 8e162b49.",
   "pass": true
  },
  {
   "name": "cont list append-only, holds dated text and companion list",
   "result": "The first 20971 bytes still hash to 6eb1929f, the value fix 4 recorded. One batch was appended (09:25:29Z) with 3 lines: the step6 transcript (1501e390), the dated text (0a3374c5) and the companion list (adc48e87). The file now has 105 entries and 22074 bytes, its sum is 0dc1fb19, there are no duplicate paths, and every entry passes sha256sum -c.",
   "pass": true
  },
  {
   "name": "MANIFEST -c OK",
   "result": "MANIFEST.sha256 (16ff4d67, 44 paths) passes -c with rc 0. scripts-sha256-v13.txt (b35620e6, 26 entries) passes -c with rc 0.",
   "pass": true
  },
  {
   "name": "secrets scan clean",
   "result": "I re-ran fix 3's scanner (8a93c595, read in full first) with python3 -I -B over the scratchpad, leaving out dl/. Name lines were suppressed and nothing was printed or written. It read 137322 files with 0 read errors and found no hits. The fix-5 files have 0 model-identifier hits and 0 address-pattern hits.",
   "pass": true
  },
  {
   "name": "machine state clean",
   "result": "gated.txt reads 'none 2026-12-12T08:10:52Z' and running-stages.txt reads 'none 2026-12-12T08:12:00Z'. Nothing in logs-v13 is newer than gated.txt; the last gate.log line is refv-d at 00:14:17Z. $BUILD, $SUITE, $WT, $S/ref and $S/ref-verify are all absent. No dotnet, MSBuild, VBCSCompiler, node, npm or flock process is running, and no v13 script process is running.",
   "pass": true
  },
  {
   "name": "reviewer blocking/should-fix fixed or listed",
   "result": "The review had 0 blocking and 5 should-fix findings. No file has changed since 09:26:50Z, when fix 5 and the self-test step ended, so none of the 5 is fixed. I confirmed them independently: (1) the plan still names selftest-v13-b35620e6.out (8a629b77) and run-20261212T091902Z-3425 at L90; (2) pandoc gfm gives item 4 an empty code block and leaves only 4 headers; (3) plan rows 9-15 do not mark refv-b, or the count, as a hold; (4) devcheck is unchanged; (5) there is no mechanical check of the retaken ref-d answers, and plan rows 8 and 16 give no --ref/--verify forms. No round file lists them as problems; they are listed below.",
   "pass": false
  }
 ],
 "problems": [
  "Should-fix 1 is not fixed. b1/notes/RB-4-retake-plan.md (b95ea18b, mtime 09:21) still names transcript selftest-v13-b35620e6.out (8a629b77) and run folder run-20261212T091902Z-3425 at L90 (section 3 item 3, and item 4 by reference). The cont batch of 09:25:29Z lists selftest-v13-b35620e6-step6.out (1501e390) from run-20261212T092358Z-5865 instead. The plan is stale and must be updated before RB-4's retake.",
  "Should-fix 2 is not fixed. In b1/notes/dated/dated-2026-12-12-b1probes-reference.md (0a3374c5, already in the cont list), item 4's ~~~~~text fence is indented 3 spaces but its rows (L115-118) sit at column 0. pandoc -f gfm renders an empty code block at item 4, and the later sections (What it does not admit, How it reads, What it decides) render as code; only 4 headers come out. A corrected text is needed at a new path with a new cont listing before commit 1, and the companion-list reference must be re-pointed if needed.",
  "Should-fix 3 is not fixed. The retake plan's table rows 9-15 schedule seven refv-* steps with no hold marker, while reading (xxii) says six. Row 9 (refv-a) should be marked as a hold pending the session's confirmation of the count.",
  "Should-fix 4 is open. devcheck-v13.py (unchanged, needs every B-1 probe MATCH) contradicts 105a: commit 1's development checks will be NOT CLEAN on ff2-arrow-destructured at every commit, and on blockargs-arrow-non-simple-after until 3a, which risks a DEVSTOP. The plan's section 7 notes it, but it is not fixed and must be settled before commit 1's first development check.",
  "Should-fix 5 is not fixed. Nothing checks mechanically that the retaken $REF/d answers the two 105a probes as the dated text records ('undefined'; 'THROWS TypeError: undefined is not a function'); only plan section 6 and README R-31 guard it on paper. Plan rows 8 and 16 also do not give the command forms with --ref \"$REF\" and --verify \"$REF-verify\" for check-ref-v13.py facts and retake, so the kept first-taking trees could be passed by mistake."
 ]
}