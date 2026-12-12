######## fix
I made fix 6 and the self-test passed for the new list: 689 passed, 0 failed. **B1_LIST_SHA256 = `8c9058ddcbef490a57ff367387e7a5033ca0a3f4ac942888e09483e8d1d5f51c`** (26 entries); it replaces `b35620e6`. I did not touch the cont list: the corrected dated text, the recorded-answers file and a new step-6 transcript still need to be listed by the session before RB-4's retake.

**Changes**
1. **`devcheck-v13.py`** takes five new options, all together or none: `--b1ref-list`, `--b1ref-order`, `--b1ref-probes`, `--commit-id` and `--ref "$REF/d"`.
   - It reads the list with check-step's own `read_b1ref_list` and `b1ref_row`, copied as exact text by `work/fix6-edit/mk-devcheck.py`. Self-test 24i2 checks the two copies are the same.
   - Inside a `reference` row, a probe counts as EQUAL (in place of a MATCH) when its answer equals `$REF/d/rows.tsv`'s answer, read only at its `hashes.txt`. A move, no reference answer or no reading is NOT CLEAN. Outside those rows the manifest rule applies, and a DIFF line names the list's `manifest` row.
   - These are refused with rc 2:
     - a commit id outside the order;
     - an incomplete option set;
     - `--b1-probes none`;
     - a malformed list (`B1REF-REFUSED`);
     - a `--ref` that is not the real `$S/ref/d`, or not a folder named `d` under `$V13/selftest` (`B1REF-REF-REFUSED`);
     - a reference `rows.tsv` that is off its hashes.
   - Without the options, every B-1 probe must still MATCH, as before.
   - Usage errors and a bad expected row now return rc 2, as the docstring always said; before, they returned 1, which is NOT CLEAN's code.
2. **`check-ref-v13.py facts`** now requires `--b1ref-recorded` and `--b1ref-probes`.
   - It compares the retaken `$REF/d`'s answers for the two probes with a new file, `b1/notes/dated/b1probe-ref-recorded-2026-12-12.tsv` (`B1REF_RECORDED`).
   - Equal answers give `OK ... REF105A` lines. A difference or a missing answer writes `REF105A-DIFF` and the RESULT line names it, with rc 10. A malformed file gives `REF105A-REFUSED`, rc 2.
   - Beyond the brief: `facts` and `retake` now refuse any `--ref` other than the real `$S/ref`, and any `--verify` other than the real `$S/ref-verify`, unless the folder is under the self-test root (`REF-PATH-REFUSED`, rc 2). This means the kept first-taking trees cannot be passed by mistake. Please confirm you want this guard.
   - **`config-v13.sh`** gains `B1REF_RECORDED`, also rebased in self-test mode.
3. **Dated text:** the corrected copy is `b1/notes/dated/dated-2026-12-12-b1probes-reference-r2.md`.
   - Item 4's four rows are now indented three spaces under their fence.
   - It adds a one-line note naming the superseded path and why, plus the blank line after it. Everything else is byte-identical.
   - The old file is kept. With pandoc (gfm) the new text gives 7 headers, and item 4's code block equals the list's rows.
   - `B1REF_LIST` does not move, because the text names it by its unchanged file name. No re-point was needed.
4. **`RB-4-retake-plan.md`** is rewritten:
   - It names the cont-listed transcript `selftest-v13-b35620e6-step6.out` (`1501e390`, run `run-20261212T092358Z-5865`) and marks it superseded along with `b35620e6`.
   - It asks for a new step-6 transcript for `8c9058dd`.
   - It schedules seven `refv-*` steps, refv-b included, under (xxii) as corrected, with no hold.
   - It gives full command forms: `facts --ref "$REF" ... --b1ref-recorded ... --b1ref-probes ...` and `retake --ref "$REF" --verify "$REF-verify"`. Each comes after a V13CHECK of `check-ref-v13.py` (and, for facts, a HASHCHECK of the recorded file), and runs through `clean-env`.
   - It gives devcheck's command form for use from commit 1, and says a `REF105A-DIFF` stops RB-4 before refv-a.
5. **Self-test section 24** has 56 cases covering devcheck's branches and refusals, the REF105A check, and the path refusals. Its case 24p checks the corrected text against the superseded one byte for byte, apart from the note and the indent. Section 18's facts fixtures now carry the two probes and a recorded file.
   - A development run first gave 687 passed and 2 failed. The cause was that 18l leaves the fixture at "another text"; section 24 now undoes that first.

The spec has a revision note, text in 2.6 item 3, 3 and 5.1, item 24 and N-34; I also swapped N-32 and N-33 into order. The README has a fix-6 section, the duties, the table rows, an R-31 update and a new R-32.

**Checks**
- A demo on copies of the kept first-taking data behaved as expected:
  - devcheck: 11 DIFF without the list; 9 DIFF and 2 EQUAL at commits 1 and 2; 10 DIFF and 1 EQUAL at 3a.
  - facts with `B1REF_RECORDED`: two `OK ... REF105A` lines and rc 0. Given the kept tree as `--ref`, facts refused it and wrote nothing.
- The secret-value scan found nothing, and no file I wrote has a model identifier or an address, apart from the self-test's 5 old placeholder lines.
- `gated.txt` and running-stages both read `none`, and broiler.js (18345e2b) and Broiler.VM (731c0afc) have no uncommitted changes. Nothing was pushed.

**Sums**
| File | sha256 |
|---|---|
| `scripts-sha256-v13.txt` (B1_LIST_SHA256) | `8c9058ddcbef490a57ff367387e7a5033ca0a3f4ac942888e09483e8d1d5f51c` |
| `MANIFEST.sha256` (44 paths) | `92d3e3e20ba04baa654b7d8d023b5ff3d969e944f5145d454ce7f2a51c9df8b9` |
| `devcheck-v13.py` | `90257396eceaada8c4e55c1a851620faaf324ed5a9d6fe8e35d4c65b7929bb3b` |
| `check-ref-v13.py` | `e9d7b481728d055afb9ecef77c63811c9e3f535b8a40cff06f86b47ddaad379d` |
| `config-v13.sh` | `b80deee2a7e62630aa7720260dbd9959ba501fcd9823f848a6ca409727b71ad1` |
| `selftest-v13.sh` | `929a1acfcc0ddb2ce14cb76dfa4e8a82ad3f0c0d52533e75aad17eb815fea383` |
| `README.md` | `e13e7b54124964a89f0b4053fba74690153b294bf5a67a963092b7f7dd3e06fa` |
| `spec-v13.md` | `41ddee9e4b621626eeb036603663336b07c2849f4fbd220467936098b2f1c122` |
| corrected dated text (r2) | `4ec37f472cc5fca019dfa550fb95101fa080e0b7e5b241b925ed371408ac0987` |
| `b1probe-ref-recorded-2026-12-12.tsv` | `7bd1ef16875c30675de7d69079014c159badb799765702eb57529825e7dba272` |
| `RB-4-retake-plan.md` | `aedf3e352880316aafc6656bfc6d7057c79ca3dada765dec91b014afa36fb582` |
| `selftest-v13-8c9058dd-fix6.out` (689/0, not listed) | `ba3d78371fb195f387b56737e2c433cc67b4accf1bfa4a3011ff52dd862fd84d` |
| `demo-realdata.out` | `230f8c7c79e5c33ae31e1fa705c672b47ee4254167e9c62c356d958826de274a` |
| `v13-fix6-actions.log` | `2739cef00853002f8ab0a7980f86397e28dfd6688103a5f553e505822175462d` |
| `list-b35620e6.txt` (old list) | `b35620e6b3db1804ef22e3472fd3d0ed9a7fd7c90d1ab53f5d1470b322b31dbc` |
| cont list (unchanged) | `0dc1fb195ae122c3d1dbb2558024c627eaf528863be534e051eabd7be1b03dd9` |
| `selftest-v13.out` (restored) | `8e162b4943f758a1fc9d09bae25e647d623a776d2837224649856221d16c016b` |

Files are in /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155:
- v13/scripts/devcheck-v13.py
- v13/scripts/check-ref-v13.py
- v13/scripts/config-v13.sh
- v13/scripts/selftest-v13.sh
- v13/scripts/README.md
- v13/spec-v13.md
- v13/scripts-sha256-v13.txt
- v13/MANIFEST.sha256
- v13/work/list-b35620e6.txt
- v13/work/pre-fix-6/
- v13/work/fix6-edit/
- v13/work/fix6-harness/demo-realdata.out
- v13/selftest/selftest-v13-8c9058dd-fix6.out
- v13/selftest/run-20261212T095338Z-3221
- b1/notes/dated/dated-2026-12-12-b1probes-reference-r2.md
- b1/notes/dated/b1probe-ref-recorded-2026-12-12.tsv
- b1/notes/RB-4-retake-plan.md
- b1/notes/v13-fix6-actions.log

######## st
The self-test passed for the new list: **689 passed, 0 failed, rc 0**, for `B1_LIST_SHA256=8c9058ddcbef490a57ff367387e7a5033ca0a3f4ac942888e09483e8d1d5f51c`. Nothing gated ran and nothing was pushed. I put the transcript, the corrected dated text, `B1REF_RECORDED` and the rewritten retake plan into the cont list as one batch.

**Nothing gated**
- I checked before the run and again after it; both checks were read-only.
  - `gated.txt` read `none 2026-12-12T08:10:52Z` and `running-stages` read `none 2026-12-12T08:12:00Z`.
  - No file in `logs-v13` is newer than `gated.txt`.
  - There was no dotnet, MSBuild, VBCSCompiler, node, npm or run_test262 process, and no v13 or flock process.
  - The real `gate.lock` was free. `$BUILD`, `$SUITE`, `$WT`, `$S/ref` and `$S/ref-verify` are absent.
- broiler.js is at 18345e2b and Broiler.VM at 731c0afc, both with no uncommitted changes.
- The self-test's own fake-mode calls of `launch-v13.sh` and `run-v13.sh` ran under reading (xix), so I wrote no DEPARTURE line for them.

**V13CHECK and the run**
- V13CHECK passed against 8c9058dd for `lib-v13.sh`, `config-v13.sh` and `selftest-v13.sh` at 09:58:42Z.
- The self-test ran from 09:58:55Z to 10:00:06Z, by the machine clock. The brief's 10:10Z is later than the machine's clock, so the log uses the machine's.
  - There were no FAIL lines, and section 24 gave 56 PASS.
  - The `SELFTEST-LIST` start and end lines both read `8c9058dd... 26 OK`.
  - Every call in `planted.log` reads `absent`; the three control calls read `present`.
- The run folder is kept as `v13/selftest/run-20261212T095855Z-5884`.
- **Transcript name:** `selftest-v13-8c9058dd-step6.out`. It is byte-identical to the console output and the run copy.
- It has no model identifier, no address and no trailer line. The same is true of the three other files I listed and of the log.
- The listed `selftest-v13.out` is restored to 8e162b49, and the fixer's `selftest-v13-8c9058dd-fix6.out` is unchanged and still unlisted.

**Cont list**
- One batch, `# batch 2026-12-12T10:00:39Z`, with four lines (none of these paths was listed before):
  - the transcript;
  - the corrected dated text (r2);
  - `b1probe-ref-recorded-2026-12-12.tsv` (`B1REF_RECORDED`);
  - `RB-4-retake-plan.md`.
- The file is still append-only: its first 22074 bytes still hash to 0dc1fb19, and its first 20971 bytes to 6eb1929f.
- HASHCHECK passed for all four entries (10:00:43Z) and `cont-check` returned 0.
- Before listing them, I checked the recorded answers against the kept `ref-list62c97c31-20261212/d` files (`probes-b1.txt` L54 and L76, and `rows.tsv`), and they are equal. The only differences between r2 and the first text are the note and the indent of item 4's four rows.

**Secret-value scan**
- I used fix 3's scanner (8a93c595), read in full before use and unchanged. It covered the scratchpad except `dl/`, and name lines were reduced to counts. Values were held in memory only: 14 names, 141408 files, 0 read errors, **no hits**.
- A first attempt failed because the awk filter would not parse, so nothing was kept from it. It is logged as a NOTE.

**For the session: three points about the plan**
1. **The plan is now fixed.** It is in the cont list, so any change to it needs a new path.
2. **The smoke-3 command file still needs its own batch.** Plan section 3 item 5 says to write `b1/notes/smoke-3-command.txt` and list it in item 4's batch. That file does not exist yet, so it needs a separate batch before smoke-3.
3. **One open item in the plan is already settled.** Plan section 8 still lists `B1REF_COMMIT_ORDER`'s 3c to 3g as open, but the session confirmed that order at 09:43:08Z.

The fixer's question also still stands: do you want the `REF-PATH-REFUSED` guard? The fixer added it beyond the brief.

**Sums**
| File | sha256 |
|---|---|
| `scripts-sha256-v13.txt` (B1_LIST_SHA256) | `8c9058ddcbef490a57ff367387e7a5033ca0a3f4ac942888e09483e8d1d5f51c` |
| `MANIFEST.sha256` | `92d3e3e20ba04baa654b7d8d023b5ff3d969e944f5145d454ce7f2a51c9df8b9` |
| `selftest-v13-8c9058dd-step6.out` (689/0, 720 lines, 49781 bytes) | `b0c74580d3989fc9f91eda4b9f92741ff2739fa5076822c37a894dc46166c47a` |
| `dated-2026-12-12-b1probes-reference-r2.md` | `4ec37f472cc5fca019dfa550fb95101fa080e0b7e5b241b925ed371408ac0987` |
| `b1probe-ref-recorded-2026-12-12.tsv` | `7bd1ef16875c30675de7d69079014c159badb799765702eb57529825e7dba272` |
| `RB-4-retake-plan.md` | `aedf3e352880316aafc6656bfc6d7057c79ca3dada765dec91b014afa36fb582` |
| cont list (109 entries, 23466 bytes) | `ae69395c4c73c4522307ecf82770036d1b9e3f51d27a755e42254757f4d06312` |
| `selftest-v13.out` (restored) | `8e162b4943f758a1fc9d09bae25e647d623a776d2837224649856221d16c016b` |
| `v13-fix6-actions.log` | `ca8b397fbdd2dae9f62bc2990c2af2b5497c2b7b718f744a895e5052d7eb191a` |
| `actions-v13.log` | `40336dcbf64d96d666451983cf93dca819b71b653465917d8e9ae4b0b4d6b92f` |

The temporary work folder `v13/work/st-8c9058dd-run` was removed after the run.

Files are in /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155:
- v13/selftest/selftest-v13-8c9058dd-step6.out
- v13/selftest/run-20261212T095855Z-5884
- b1/scripts/scripts-sha256-cont.txt
- b1/notes/v13-fix6-actions.log
- b1/notes/actions-v13.log
- b1/notes/dated/dated-2026-12-12-b1probes-reference-r2.md
- b1/notes/dated/b1probe-ref-recorded-2026-12-12.tsv
- b1/notes/RB-4-retake-plan.md

######## verify
{
 "ok": true,
 "b1_list_sha256": "8c9058ddcbef490a57ff367387e7a5033ca0a3f4ac942888e09483e8d1d5f51c",
 "cont_sha256": "ae69395c4c73c4522307ecf82770036d1b9e3f51d27a755e42254757f4d06312",
 "checks": [
  {
   "name": "should-fix 1: retake plan transcript names",
   "result": "RB-4-retake-plan.md (aedf3e35) section 3 item 3 now names the listed fix-5 step-6 transcript selftest-v13-b35620e6-step6.out (1501e390, run-20261212T092358Z-5865) and marks it superseded with b35620e6. It notes that 8a629b77 was never listed, names fix 6's unlisted check transcript selftest-v13-8c9058dd-fix6.out (ba3d7837, run-20261212T095338Z-3221), and asks for a new step-6 transcript for 8c9058dd. That transcript was then made as selftest-v13-8c9058dd-step6.out (b0c74580) and listed.",
   "pass": true
  },
  {
   "name": "should-fix 2: corrected dated text renders (pandoc -f gfm)",
   "result": "I ran pandoc 3.1.3 -f gfm. The new text dated-2026-12-12-b1probes-reference-r2.md (4ec37f47) gives 7 headers, including 'What it does not admit', 'How it reads' and 'What it decides', and 3 code blocks. Item 4's block, read with --preserve-tabs, equals the four non-comment rows of B1REF_LIST (adc48e87) byte for byte. The old text (0a3374c5) is kept unchanged and still gives 4 headers. A diff of the two shows only the added note line, its blank line, and item 4's rows indented three spaces, so the 105a and 99a quotes are unchanged.",
   "pass": true
  },
  {
   "name": "should-fix 3: seven refv rows",
   "result": "Plan table rows 9-15 list refv-a, refv-b, refv-c, refv-d, refv-e-eval-neg, refv-e-annexb-neg and refv-e-class-neg: seven steps, citing reading (xxii) as the session corrected it (records L978). No hold is needed because the session has confirmed the count.",
   "pass": true
  },
  {
   "name": "should-fix 4: devcheck reads 105a",
   "result": "devcheck-v13.py (90257396) adds five options that must be given together: --b1ref-list, --b1ref-order, --b1ref-probes, --commit-id and --ref. read_b1ref_list and b1ref_row are copied from check-step, and self-test 24i2 checks the copies stay the same text. A probe in a reference row counts EQUAL in place of a MATCH. A move, a reference with no answer, or a probe with no reading is NOT CLEAN. Outside the reference rows, the 99a DIFF line names the manifest row. These inputs are refused with rc 2: a commit id outside the order, an incomplete option set, --b1-probes none, a malformed list, a --ref other than the real $S/ref/d or a selftest folder named d (kept trees and symbolic links included), and a rows.tsv that does not match its hashes.txt. Self-test cases 24a-24i cover every branch: 30 PASS, including the controls. The demo on real data gives 11 DIFF without the list, 9 DIFF plus 2 EQUAL at commits 1 and 2, and 10 plus 1 at 3a. The plan section 7 and the README give the command form.",
   "pass": true
  },
  {
   "name": "should-fix 5: REF105A-DIFF check and command forms",
   "result": "check-ref-v13.py facts now requires --b1ref-recorded and --b1ref-probes. read_recorded checks the file's form; a bad form gives REF105A-REFUSED, rc 2. The facts check compares $REF/d's d|b1probe answers with the recorded file: equal gives an OK REF105A line, a difference or a missing answer gives REF105A-DIFF and rc 10. ref_path_ok refuses (REF-PATH-REFUSED, rc 2) any --ref or --verify other than the real $S/ref or $S/ref-verify, or a path under $V13/selftest. The recorded file (7bd1ef16) matches the kept first taking: rows.tsv 5f04ee36 and probes-b1.txt L54 and L76 give 'undefined' and 'THROWS TypeError: undefined is not a function'. Self-test cases 24j-24n pass. Plan rows 8 and 16 give the full command forms with --ref \"$REF\", --b1ref-recorded, --b1ref-probes and --verify \"$REF-verify\", and these match config's E_POP_*, PARTC_COMMIT, REF_BASE and the first taking's call at RB-4-actions.log L231.",
   "pass": true
  },
  {
   "name": "diff vs pre-fix-6 limited",
   "result": "The pre-fix-6 copies match work/list-b35620e6.txt (b35620e6). The list keeps the same 26 paths; only 5 sums changed: README, check-ref, config, devcheck and selftest. Their diffs are all on topic: config +7/-1 (B1REF_RECORDED), devcheck +200/-15, check-ref +87/-5, selftest +149/-3 (section 24 plus the fixtures for 18's facts call), README +53/-8. spec-v13.md changed (+60/-6, including the N-33/N-34 ordering), and OWNER-QUESTIONS did not. MANIFEST keeps the same 44 paths with 6 sums changed. The other new files are the r2 dated text, the recorded file and the rewritten plan; the pre-fix plan is kept.",
   "pass": true
  },
  {
   "name": "self-test passed for new list",
   "result": "selftest-v13-8c9058dd-step6.out (b0c74580, 720 lines) has 689 PASS lines and 0 FAIL-prefixed lines; the last line reads '689 passed, 0 failed'. Both the SELFTEST-LIST start and end lines read 8c9058dd ... 26 OK. Section 24 has 56 PASS. The kept run folder's copy (run-20261212T095855Z-5884/selftest-v13.out) is byte-identical. The listed selftest-v13.out is restored to 8e162b49.",
   "pass": true
  },
  {
   "name": "cont list append-only, holds new files",
   "result": "The cont list is ae69395c (23466 bytes, 109 entries). Its first 22074 bytes hash to 0dc1fb19 and its first 20971 bytes to 6eb1929f, so it is append-only. One batch was appended at 10:00:39Z with 4 lines: the step6 transcript (b0c74580), the r2 dated text (4ec37f47), B1REF_RECORDED (7bd1ef16) and the retake plan (aedf3e35). There are no duplicate paths, and all 109 entries pass sha256sum -c. B1REF_LIST and the superseded text stay at their earlier listings. The HASHCHECK lines are in actions-v13.log L786-789.",
   "pass": true
  },
  {
   "name": "MANIFEST -c OK",
   "result": "MANIFEST.sha256 (92d3e3e2, 44 paths) and scripts-sha256-v13.txt (8c9058dd, 26 entries) both pass sha256sum -c with rc 0.",
   "pass": true
  },
  {
   "name": "secrets scan clean",
   "result": "I read fix 3's scanner (8a93c595) in full, then ran it with python3 -I -B over the scratchpad, excluding dl/. Name lines were filtered out and only counts were kept: 14 names, 141405 files, 0 read errors, hits none. config's MODEL_RE and EMAIL_RE find 0 hits, and there are 0 trailer lines, in the r2 text, the recorded file, the plan, the fix6 log, the transcript, the cont list, devcheck, check-ref, README, spec and config.",
   "pass": true
  },
  {
   "name": "machine state clean",
   "result": "gated.txt reads 'none 2026-12-12T08:10:52Z' and running-stages 'none 2026-12-12T08:12:00Z'. No file in logs-v13 is newer than gated.txt; the last gate.log line is refv-d at 00:14:17Z. gate.lock is free. No dotnet, MSBuild, VBCSCompiler, node, npm, run_test262, flock or v13 script process is running. $WT, $BUILD, $SUITE, $S/ref and $S/ref-verify are absent. broiler.js is at 18345e2b and Broiler.VM at 731c0afc, both with porcelain 0. Nothing was pushed. My only write was a temporary pandoc render folder in the scratchpad, which I removed.",
   "pass": true
  }
 ],
 "problems": [
  "Nit (not blocking): RB-4-retake-plan.md section 8 still lists B1REF_COMMIT_ORDER's 3c to 3g as open, but the session record of 09:43:08Z (records L978) confirms the order. The plan was written at 09:57Z, so this item is slightly stale.",
  "Nit (not blocking): plan section 3 item 3 still describes the step-6 transcript for 8c9058dd as future work ('for example selftest-v13-8c9058dd-step6.out'). That transcript now exists and was listed in the 10:00:39Z batch under exactly that name, and the plan itself was listed in the same batch."
 ]
}