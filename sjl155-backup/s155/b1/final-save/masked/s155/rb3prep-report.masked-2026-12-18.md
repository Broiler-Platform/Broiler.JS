######## close
RB-2 close-out: items (1) and (2) are done and their hash lists check OK. Item (3) was not done: `fixer-rb2c/` holds 11 files that exist nowhere else, so I did not remove it.

Only paper work ran: `python3 -I`, node v22.23.5, and read-only `git show`/`cat-file`/`ls-tree` at 783e5759 and VM 731c0afc. There was no dotnet, no build, no gated step and no `run-step`/`launch`/`wrap`/`run-v13` call, and `/home/user/js-sjl155` was not touched. All writes are under `s155/`. I created `s155/b1/notes/`, which did not exist before.

No cont list or v13 list exists yet, so I made no `hc`/`v13c` call; a HASHCHECK now would only write FAIL lines. Every sum was computed by `sha256sum` or by my scripts, none typed. Log times are the container clock, which read 15:02Z at the start (the task text says 18:20Z).

**(1) rb2c fixes** (pre-edit copies in `rb2c/work/pre-closeout/`, edit script `rb2c/work/closeout/edit-closeout.py`)
- **e-annexb count:** my own scan of the pinned tar (sha `f58ce791`, VM blob `dab6824d`) gives:
  - 96 files (192 rows) where the direct-eval string contains `undefined` (12 families of 8).
  - 32 files (64 rows) where it is an identifier in eval code: func `no-skip-try`, global `existing-block-fn-no-init`, `init`, `no-skip-try`.
  - 64 files where it appears only inside a string literal. The old "72" is 64 plus the 8 `global init` files that have both.
  - I corrected design 3.2 and 9.5 (both places) and response decision 8. The prediction (unmoved) is unchanged.
  - Scan files: `rb2c/work/closeout/{tar2json.py,scan-undefined.js,scan-undefined-rows.tsv,scan-undefined-summary.json}`.
- **Line slips:** each checked at 783e5759 and corrected:
  - `TryGetStaticIdentifierVariable` is L263-288, its body L265-287.
  - `BridgeRequestFor` is L126-146.
  - `VisitCallExpression` starts at L178 (to L191).
- **`gen_snippets3b.py` header:** the citations now read transcript L1493 (report line 261, partial L235) and partial L120-131 (report lines 146-157). Regenerated on a copy, it gives all 27 snippets byte for byte.
- **Change notes:** design §0 and §14 and the response header now record these corrections.
- **Sums:**
  - `design-3b.md` b78c9cae66c95b20aaf242306acf2fb1e99918cf04015fa9f412b9629bbe4528
  - `SESSION-RESPONSE-rb2c-draft.md` b7ed4fce9cffab2f651c6b7b650f4c5931f9b966b7a7d4fb0357c75ce85ebde3
  - `work/gen_snippets3b.py` 606bbb9e5e4aab901632178591ecec0cc29a8101cba199c43350ac3a1a9440d9
  - `rb2c/MANIFEST.sha256` dfc8648989b670748cf3ac90b51c862007e9d3c970d394316d3e0aebeb1eacea (53 entries, OK; was b92e3415 with 48). It follows the old rule, with `work/closeout/` added and `work/pre-closeout/` left out.

**(2) rb2b y04 merge (102a)** (pre-edit copies in `rb2b/work/pre-closeout/`; scripts `rb2b/work/closeout/edit-closeout-rb2b.py` and `merge-y04.py`)
- `3a-01-y04.js`'s comment now reads "In the step-d snippet set by answer 102a (Q-155-59)." I made the change in `work/design3a/gen_snippets.py` and regenerated. Only 3a-01 changed, and only in that comment line.
- `snippets-3a/MANIFEST.sha256` now names all 51 snippets.
- I removed `MANIFEST-y04-conditional.sha256`. Its last copy is in `rb2b/work/pre-closeout/snippets-3a/`.
- I updated `rows3a.py` so that a rerun writes the merged form.
- I did not rerun `rows3a.py` in place. On a copy, the unedited script does not reproduce `expected-rows.tsv`: rows 3a-46, 3a-47 and 3a-50 differ. That was already so before this round. `merge-y04.py` writes the two sum files with `rows3a.py`'s own logic.
- **Sums:**
  - `3a-01-y04.js` b487267180533f6e2b5c26957cd99bc9214f8d42325d154350113b79a1f47074 (was 55e730e9)
  - `snippets-3a/MANIFEST.sha256` 5e5c7f857700105a555625450c720a904b73828b24314f7eddc3e42913bb6998 (51 entries)
  - `snippets-3a/SHA256SUMS` 7d2ba221f01409c3ab3c8f478aabd253a631ec24bcc9b2b4d06a1342c3ffd2d9 (53 entries)
  - `rb2b/MANIFEST.sha256` 6c06f1a681496831cb643835154c1fd396c40fb35042dad60c4f2a34fcf9a428 (66 entries, OK; was 0a244a9e with 67)

**(3) `/tmp/claude-0/s/800530948112/scratchpad/fixer-rb2c/` was not removed.** It holds 146 files: 135 are byte copies of files elsewhere, but 11 are not. They are the fixer's edit scripts `edits/{design_a,design_b,design_c,lib,resp}.py`, `design-after-ab.md`, `gen.out`, `rb2c-files.txt`, `rb2c-man.txt`, and two `.pyc` files. The removal depended on the folder holding only copies, so I stopped. The full listing, with a matching copy for each of the 135, is in the log.

**Left for you to decide:**
- **Dated-text sum:** `rb2a/dated-2026-12-11-window1-lost.md` L256 still lists `3a-01-y04.js` at 55e730e9; after the comment change it is b4872671. You can either amend the dated text or keep the old comment.
- **"Conditional" wording:** `rb2b/design-3a.md` (L810, L1181, L1196), `SESSION-RESPONSE-rb2b-draft.md` and `allow-prev-3a.draft.tsv` still describe the eight y04 snippets as conditional on Q-155-59.
- **`fixer-rb2c/`:** keep it, or copy the 11 unique files into `rb2c/work/` and then remove it.

Action log (sha256 5430ebc650e42277db12a11482a18ea460b2651bff028bf97618472bc6cf8a04): /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/notes/RB-3prep-actions.log

######## asm
I finished README "Before RB-3" steps 1 to 5, assembled the step-d inputs and wrote one cont-list batch. All 90 entries HASHCHECK OK. Three decisions need your confirmation before RB-4. The one that matters most is that I put the old version of `3a-01-y04.js` into the snippet set (see decision 2).

No self-test, dotnet, build, launch, gated step or `run-step`/`wrap`/`run-v13` call ran, and `/home/user/js-sjl155` was not touched. I used `python3 -I -B` (`-B` so no `__pycache__` is written). The repos are unchanged: broiler.js 18345e2b and Broiler.VM 731c0afc, both clean. The container clock read about 15:12Z to 15:16Z; the task text says 18:20Z.

**B1_LIST_SHA256 = f47884eb66786f30b02b959c7240fbfc3b3d691112a53907c757f02929f9c576**

**Cont list:** `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/scripts/scripts-sha256-cont.txt`, sha256 f81e7d86606706836f19168e11d943a4499971bef721a73fd61204cbfecb5651. It holds **90 entries**, 16056 bytes, in one batch at `2026-12-11T15:15:24Z`. No path is listed twice and `sha256sum -c` passes. I did not call `cont_record`; `cont-recorded.txt` is written by launch, so `b1/logs-v13` does not exist yet.

**Steps 1 to 5**

| Step | Path | sha256 | Result |
|---|---|---|---|
| 1 | `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/scripts/admit-v13.tsv` | 3482051543ec183483fd93a220500ff32d48b275d466aa6cf8f2af0f7c949196 | `mk-admit` gave 2292 admissions, rc 0. A V13CHECK before it was impossible because the v13 list only exists at step 5. After step 5 I ran `v13c mk-admit` (OK) and re-ran it to `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/notes/admit-recheck/admit-v13.tsv`, which is byte-equal. |
| 2 | Terser in `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/tools/terser` (`$S/tools/terser`) | lock ef5f027c… (matches the pin; same blob at 18345e2b) | `npm ci --ignore-scripts` installed 11 packages, terser 5.50.0. Cache and git copies are at `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/tools/npm-cache` and `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/tools/lock-783e5759`, outside the digested tree. |
| 2 | `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/scripts/terser-digest-v13.txt` | fc36776e605f627018818d6c6abc6073a512a8580385c833f7ca1209173f7376 | Tree digest 8406d649e61fa8f3d8d3a5a97e64e34b167f33f08e1cb1aaf77fa0d416f04b81. |
| 3 | `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/notes/trailers.txt` | 46abfaaee8ecfca38b788a4da150378f2cba4414454d79ab31e40c5930ff8c93 | The two exact trailer lines. |
| 4a | `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/notes/dated/stepc-admit-2026-12-11.tsv` | 2489a7e7acdbe44d8f1e3751f140261dfd0d4cde924e3697281718896b4b673d | Copy of rb2a's 93a list. `stepc-admit-check` gives STEPC-ADMIT OK, rc 0, both before and after a `v13c` of `check-step` (OK). |
| 4a | `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/notes/dated/dated-2026-12-11-commit1-stepc.md` | b97e8787577c542fbdabee58ce09f085b64a2e268a447456cf08dfa36518759b | 93a's dated text. |
| 5 | `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/scripts-sha256-v13.txt` | = B1_LIST_SHA256 | 26 entries: the 24 scripts plus `admit-v13.tsv` and `terser-digest-v13.txt`. `-c` OK, and it names exactly the folder's files. |

**Step-d inputs** (copies under `b1/inputs/`, since config names no place for them)
- **B1_PROBES**: `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/inputs/b1probes-79`, 79 probes (9 `dynfn-`, the 100a probe included).
  - `MANIFEST.sha256` 5f89a27d22d1ed2bf95de641e9e7514216af1cc17633a82145b706d585beea43
  - `probes-b1.js` 2ba9fd9ff6ecbe2846ecf483577cdd8f8795a9e60ae7af71544c414a9673f711
  - `expected.tsv` 159407fc4aec76eeaf091fae018f4044062b9a1d86fd380be51844dac8b0dae3
- **B1_SNIPPETS and B1_DEV_SNIPPETS** (the same folder): `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/inputs/snippets-d-82`, 82 snippets: 4 from snippets-1-2, 51 from 3a including the y04 eight, 27 from 3b.
  - `MANIFEST.sha256` 6810b6f895d7cb4bb0ab30a458b6c89b0e7e8c9b5e9b54de06270992d9bc5f3c (83 entries: the 82 `.js` plus `SOURCES.tsv`)
  - `SOURCES.tsv` c6a0679ff2dbe470519e985ece4e5309d20cef4d5ceaf3b37ad1a89a7cd11e23
- **89a dated text**: `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/notes/dated/dated-2026-12-11-window1-lost.md`, e2cfb0d2714146fbc58a8b5d033cd5e5a0ca10e743c033df8010530c42f121b7.
- **Cont batch contents**: both manifests, the 3 probe files, `SOURCES.tsv`, the 82 snippets, the step-c list and both dated texts. No v13-list file is in it.

**Decisions for you to confirm**
1. **One combined snippet folder, not one per commit.** v13 reads one `B1_SNIPPETS` folder at every step d. Under 94a each snippet is compared against the reference and the previous commit, so a per-commit folder would leave rows missing and stop. Designs 3a §5.3 and 3b §7.4 also name a merged folder.
2. **`3a-01-y04.js` is the old version (55e730e9), taken from `rb2b/work/pre-closeout/`.** That is the sum the 89a dated text, as amended, lists at L256 ("as named" under 102a). The close-out version (b4872671) differs only in a comment line, which no snippet output reads. If you want b4872671 instead, amend the dated text and list a new folder path before RB-4.
3. **B1_PROBES has 79 probes, as the task named.** Designs 3a §6 and 3b §8, and rb2c response F-6, ask for 86 (adding the 4 from `rb2b/b1probes-3a` and the 3 from `rb2c/b1probes-3b`). Those 7 are not merged. If you want 86, it would go in a new folder listed before RB-4's first HELD.

**Logs**
- Action log: `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/notes/RB-3prep-actions.log`, sha256 a74c870b38c024ff90c778a5b2d2d5e2cbda57b9e30fd515e844237bbed16104. It includes two appended correction lines: the install has two npm `.bin` symlinks, which the digest leaves out; and older `__pycache__` folders sit in other stages' `work/` and `verify/` folders, none from this round.
- `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/notes/actions-v13.log`, sha256 aa4dade746b92b7588126a080ccd3475ff34d18f25d5c8f99c4a1f39bc20c539: 2 V13CHECK OK and 90 HASHCHECK OK lines.
- The model-identifier and email patterns from `config-v13.sh` find nothing in any file I wrote except `trailers.txt`.

######## st
The self-test passed: 469 checks passed, 0 failed, rc 0. No script was edited.

**Result lines from the transcript**
```
SELFTEST-LIST start /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/scripts-sha256-v13.txt f47884eb66786f30b02b959c7240fbfc3b3d691112a53907c757f02929f9c576 26 OK
SELFTEST-LIST end /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/scripts-sha256-v13.txt f47884eb66786f30b02b959c7240fbfc3b3d691112a53907c757f02929f9c576 26 OK
# selftest-v13.sh: 469 passed, 0 failed, at 2026-12-11T15:18:31Z
```
Item 14g also passed, so no exact trailer line was left in the run folder.

**Transcript**
- Path: /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/selftest/selftest-v13.out (495 lines, 31771 bytes).
- **sha256 8e162b4943f758a1fc9d09bae25e647d623a776d2837224649856221d16c016b**
- The run folder's own copy is byte-equal: /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/selftest/run-20261211T151713Z-15750/selftest-v13.out

**Before the run**
- No dotnet, launch, run-step, run-v13, wrap or MSBuild process was running. Load was 0.03.
- `b1/logs-v13` does not exist, so there is no `gated.txt` (the self-test reads that as "none") and no `gate.lock`. `running-stages.txt` and `/home/user/js-sjl155` do not exist either.
- `v13c` on `selftest-v13.sh` gave V13CHECK OK (sum c8a2a274…, list f47884eb…).
- I then ran exactly: `B1_LIST_SHA256=f47884eb66786f30b02b959c7240fbfc3b3d691112a53907c757f02929f9c576 bash /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/scripts/selftest-v13.sh`. It took about 80 s by the container clock, 15:17:13Z to 15:18:31Z. The task text says 18:20Z.

**Cont list**
- I appended one batch, `# batch 2026-12-11T15:19:11Z RB-3 self-test transcript ...`, with one `sha256sum` line for the transcript. The first 16056 bytes are unchanged.
- `hc` on the transcript gave HASHCHECK OK, listed 2026-12-11T15:19:11Z.
- The list now has 91 entries and is 16445 bytes, sha256 135b10cddcd51d65e15d5c65272385d1a526052dafe63dc55e6acc8edb87fd25. `sha256sum -c` passes and no path is listed twice.

**After the run**
- No self-test or fake dotnet process is left. The real `b1/logs-v13`, `running-stages.txt` and `/home/user/js-sjl155` are still absent.
- broiler.js 18345e2b and Broiler.VM 731c0afc are unchanged and clean.
- The transcript has no model-identifier or address match. Nothing in `v13/selftest`, files or git objects, holds the exact trailer lines or the session's git address.
- The run folder does hold text those patterns match, all written by the self-test as fixtures:
  - `m3.txt` and `m3v0.txt` to `m3v4.txt` are the made-up model identifiers for items 12d/12d3.
  - The fixture repositories' reflogs hold the self-test's own committer address, at `example.invalid`.
  - Item 15's compile check left a `pyc/__pycache__` folder there.

  I left these in place. If the no-model-identifier rule applies to self-test fixtures, those `m3*` files are the ones in question.
- One fix to my own log: I had written that fixture address in full in `RB-3prep-actions.log` line 223. I reworded that line and added a correction line, and the patterns now find nothing in either log or the cont list.

**Not done**
- The README also says to put the transcript in the backup; I did not run `backup-v13.sh`.
- The dotnet smoke (spec 7.1) is a gated item, so it was not run.
- I did not call `cont_record` or `cont_check`, because `b1/logs-v13` is created only by a launch.

**Logs**
- /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/notes/RB-3prep-actions.log (sha256 41aa6b556f9f5a0f9981176971798804ea575c238be0dd9f06dced13d3ea9860)
- /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/notes/actions-v13.log (sha256 17fc01ab83c1d1f2d284e69cc561fd9b70d7af5a46dd5f76624890f7b14df632)
- /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/scripts/scripts-sha256-cont.txt

######## review
RB-3 prep review (read-only). My scratch folder `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/review-rb3prep/` has been removed. I made no v13 or `hc` call and wrote nothing else.

Verdict: the mechanics are sound. README steps 1-4a and 5 are done, the cont list is well formed, the step-c list matches 93a, the trailers file is exact, and the self-test passed on the current list. One blocking item about the probe set must be settled before RB-4's first HELD, because after that the B-1 probe set cannot change.

**BLOCKING (before RB-4)**

B-1. **Open issue F-2: one of the 79 probes is predicted to stop commit 1's step d.**
- `b1/inputs/b1probes-79/expected.tsv` L75 holds `blockargs-arrow-non-simple-after "function|fn"`.
- `rb2b/SESSION-RESPONSE-rb2b-draft.md` F-2 and `rb2b/design-3a.md` §6 find from code at 783e5759 (rated "high"):
  - The probe throws a TypeError at the reference and at commits 1, 1a and 2.
  - It is "a DIFF at commit 1's step d [that] stops it under 99a".
- `rb2a/design-1-1c.md` 8.1 instead predicts every probe MATCHes "from commit 1 on".
- No record (answers up to 104a) settles F-2. The set is listed in the cont list unchanged.
- Fix: the session decides F-2 (keep it as a known stop, or drop or hold the probe) before RB-4. A changed set needs a new folder path and a new cont batch before the first HELD.

**SHOULD-FIX**

S-1. **79 or 86 probes is still undecided (assembler's decision 3).**
- The 79 matches the task text.
- `rb2c/SESSION-RESPONSE-rb2c-draft.md` F-6 says "86 probes once the session merges the 7 … before RB-4". `rb2b/design-3a.md` §6 says "to be added to the probe manifest before RB-4", and `rb2a/design-2.md`'s step-d row says "one set with any snippets and probes RB-2b's and RB-2c's designs add".
- The 7 probes are in `rb2b/b1probes-3a/` and `rb2c/b1probes-3b/`. They are not in B1_PROBES.
- After RB-4's first HELD they can never be added, so this needs an explicit decision, recorded, before RB-4.

S-2. **100a's node answer is not hashed before RB-4.**
- 100a says "node's answer beside it in the manifest, hashed before RB-4".
- That answer (`"2"`) is only in `s155/b1probes/manifest.tsv` (6400069a). This file is not in the cont list, and B1_PROBES' `MANIFEST.sha256` lists only `probes-b1.js` and `expected.tsv`.
- `expected.tsv` L8 holds only the edition's `"SyntaxError"`.
- Fix: list `manifest.tsv` (at its own path) in a cont batch before RB-4.

S-3. **The step-d `3a-01-y04.js` and the rb2b package disagree (assembler's decision 2).**
- The step-d copy is 55e730e9. It still says "CONDITIONAL on Q-155-59", which rb2c F-1(ii) asked to remove before RB-4.
- `rb2b/snippets-3a/MANIFEST.sha256` (5e5c7f85) lists b4872671.
- The dated text (e2cfb0d2, L256) names 55e730e9, so the step-d set agrees with the dated text, not with the rb2b package.
- `SOURCES.tsv` takes 3a-01 from `rb2b/work/pre-closeout/`, which no package manifest covers.
- Fix, either way: keep 55e730e9 and record that 102a's "as named" governs; or amend the dated text, take b4872671 and use a new folder path. Separately, `rb2b/design-3a.md` 5.1 (L818: "43 unconditional", "MANIFEST-y04-conditional"), L884, `allow-prev-3a.draft.tsv` and the rb2b response are stale (disclosed).

S-4. **README steps 5 and 6 are only partly done; RB-3 is not complete.**
- Step 5: "Record it in the records and the backup." B1_LIST_SHA256 f47884eb is in neither (records are outside this round's write scope).
- Step 6: "hash it into the cont list and the backup." The cont list is done (16445 bytes, 135b10cd, entry `v13/selftest/selftest-v13.out` 8e162b49); the backup is not (`backup-v13.sh` was not run).
- Spec 7.1's dotnet smoke is "a gated item of RB-3" and has not run.
- 87a also requires a backup push after every stage close.
- The session owes the records lines, the backup, and the 7.1 smoke before RB-4.

S-5. **Hygiene, from this round.**
- The self-test run folder `v13/selftest/run-20261211T151713Z-15750/` contains `m3.txt` ("<model>-9") and `m3v0.txt` to `m3v4.txt` (<model>, <model>, <model>, <model>, "<model>"), all MODEL_RE hits.
- The task's "no model identifier in any file except the trailers file" makes no exception for self-test fixtures.
- Fix: remove these fixture files, or record a departure, and keep the `run-*` folder out of the backup.
- The fixture reflogs only contain `<redacted-1>` (42 hits). That address is not the user's.

S-6. **Hygiene, older than this round.**
- The exact trailer line `Claude-Session: https://claude.ai/code/session_01Evyn…` appears in:
  - `rb2a/work/pre-fix/design-1-1c.md`, `rb2a/work/pre-fix/design-2.md`
  - `rb2a/work/drafts/design-1-1c.src.md`, `rb2a/work/drafts/design-2.src.md`
  - `rb2a/work/fix/d2-a.py`, `rb2a/work/fix/d11-b.py` (all mtime 08:33Z)
  - `questions-48/verify/hyg/run-cases.sh` (10:14Z)
- These fail the 5.5 hygiene check if they are ever staged under the backup.

**NIT**

N-1. Three v13 scripts ran without their V13CHECK, and no DEPARTURE line was written for it:
- The first `mk-admit` and the first `stepc-admit-check` ran before any V13CHECK was possible, because README orders the list at step 5. This is disclosed in RB-3prep-actions.log L181. They were V13CHECKed and re-run after step 5; the admit re-run is byte-equal.
- `selftest-v13.sh` was V13CHECKed, but `lib-v13.sh` (`hc`/`v13c`) was called by hand without one. The README duties do not list lib.
- The departure should go into the records. `dep()` cannot be backdated.

N-2. Two departures from the README's literal wording, both harmless here:
- `npm ci --ignore-scripts` instead of `npm ci`. No package in the lock has an install script, so the result is the same.
- The digest leaves out the two `.bin` symlinks, as `launch-v13.sh`'s `terser_digest` does. A tampered symlink would go undetected; `run_test262` reads `node_modules/terser` directly.

N-3. Spec 6.3 says "Edit scripts and helpers are hashed and HASHCHECKed before they run". The close-out's `edit-closeout*.py`, `merge-y04.py`, `tar2json.py` and `scan-undefined.js` were not. No cont list existed then, and earlier paper rounds did the same.

N-4. `3b-14-arrow-eval-arguments-captured-with.js` names `d2-18` in its comment and "takes d2-18's inferred role". `d2-18` is in the window-1 name set of `b1probes/work/window1-check.py` (explicit entry) and is 79a's fifth item. It is a lost D2 snippet, not a window-1 program, and it is not one of 104a's w06, y03 or w15, so the rule is not broken. But no window-1 name check was run over the 82-snippet union, and the session may want to confirm this one.

N-5. Smaller record-keeping points:
- RB-3prep-actions.log L223 was reworded in place; correction line L225 discloses it.
- The container clock reads about 15:20Z against the task text's 18:20Z. Records and batches use the container clock consistently.
- Rows 3a-46, 3a-47 and 3a-50 of `rb2b/snippets-3a/expected-rows.tsv` (a pre-existing problem, disclosed): the unedited `rows3a.py` does not reproduce them.
- `fixer-rb2c/` keeps 11 unique files; the session decides.

**VERIFIED OK**
- **Step 1:** `admit-v13.tsv` 34820515…, 2292 rows, byte-equal to `b1/notes/admit-recheck/`.
- **Step 2, Terser:**
  - `$S/tools/terser`, the path `config-v13.sh` names.
  - Lock and `package.json` equal 783e5759's (ef5f027c / 258bfa5f).
  - 11 packages, all at their lock versions.
  - My recomputed digest is 8406d649… with and without `LC_ALL`, equal to `terser-digest-v13.txt` (one 64-hex line).
- **Step 3:** `trailers.txt` equals the two required lines byte for byte (LF-terminated, 128 bytes).
- **Step 4a:** `stepc-admit-2026-12-11.tsv` re-checked by my own re-implementation: header exact, one row of 7 fields, commit 1, step c, key equal to `STEPC_ADMIT_KEY`, `exact:['Passed']`, `exact:['Failed']`, message equal to `STEPC_ADMIT_MSG`, source cites 93a and the dated text. Both files are byte-equal to the rb2a copies.
- **Step 5:** v13 list f47884eb, 26 entries, names exactly the 26 files of `v13/scripts`, `-c` OK. `v13/MANIFEST.sha256` gives 42/42 OK, and the spec sha is 2369037e.
- **Cont list:**
  - 2 batches, 91 entries, the first 16056 bytes hash to f81e7d86, `-c` OK.
  - No path is listed twice and no v13-list path is in it. `actions-v13.log` has 91 HASHCHECK OK and 3 V13CHECK.
- **Prestart's RB-4 checks, re-implemented:**
  - B1_PROBES' manifest checks, lists `probes-b1.js` and `expected.tsv`, and holds 79 probes. 9 are `dynfn-`, and `de3-param-initialiser-var-arguments` is at `"SyntaxError"`.
  - B1_SNIPPETS' manifest checks (83 entries) and names all 82 `.js`. `run_snippets` takes only `*.js`, so `SOURCES.tsv` is harmless.
  - All three manifests and the step-c list are listed.
- **Snippet sets:**
  - 4 from s12, 51 from 3a, 27 from 3b, each byte-equal to its source as `SOURCES.tsv` records.
  - The pre-close-out 3a manifests (43 + y04 8) check against the folder.
  - The y04 eight equal the dated text's L256-263 sums.
  - Every snippet named in design-3a and design-3b is present; the rb2a designs name only the `snippets-1-2` set.
  - No window-1 name other than y04 (and `d2-18`, N-4) appears, and no w06, y03 or w15 counterpart.
  - The union folder matches design-2, design-3a 5.3 and design-3b 7.4.
- **Self-test:**
  - Transcript 8e162b49, 495 lines, equal to the run-folder copy.
  - SELFTEST-LIST start and end name f47884eb with 26 entries, OK.
  - 469 PASS and 0 FAIL, covering items 1-19; 14g passed.
  - The scripts are unchanged since the run.
- **Close-out:** rb2c MANIFEST dfc86489 (53), rb2b 6c06f1a6 (66), `snippets-3a` 5e5c7f85 (51), b1probes d7d0bf7f (52) and rb2a 43a887de (9) all check OK. The 32/96/64 corrections are in `design-3b.md` L233, L680-685 and L814.
- **Hygiene:** No MODEL_RE or EMAIL_RE hit in `b1/` outside `trailers.txt`, in `tools/lock-783e5759`, `tools/npm-cache/_logs`, the closeout folders, `admit-v13.tsv`, the digest or the list. The session's git address appears only in `trailers.txt` among this round's files. The only emails under `node_modules` are third-party package authors' (38 files).
- **Machine state:** broiler.js 18345e2b and Broiler.VM 731c0afc are clean. `/home/user/js-sjl155`, the build folder, the suite, `running-stages.txt` and `b1/logs-v13` are absent. No gated or self-test process is running. There is no `__pycache__` in `v13/scripts`, `b1` or `tools`.

Files: the inputs are in `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/inputs/` (`b1probes-79`, `snippets-d-82`); the cont list is `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/scripts/scripts-sha256-cont.txt`.

######## verify
{
 "ok": false,
 "b1_list_sha256": "f47884eb66786f30b02b959c7240fbfc3b3d691112a53907c757f02929f9c576",
 "cont_list_sha256": "135b10cddcd51d65e15d5c65272385d1a526052dafe63dc55e6acc8edb87fd25",
 "selftest": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/selftest/selftest-v13.out sha256 8e162b4943f758a1fc9d09bae25e647d623a776d2837224649856221d16c016b, 495 lines. SELFTEST-LIST start and end both name f47884eb (26 entries, OK). The summary reads '469 passed, 0 failed' at 15:18:31Z, and items 1-19 are covered. The transcript is byte-equal to the run-folder copy and listed in the cont list's second batch. No v13 script is newer than the transcript.",
 "checks": [
  {
   "name": "v13 list sha and every entry OK",
   "pass": true,
   "result": "scripts-sha256-v13.txt sha256 f47884eb...; 26 entries; sha256sum -c all OK. The names equal the 26 files of v13/scripts exactly: no __pycache__, no subfolder, no link. terser-digest-v13.txt is one line (8406d649...). v13/MANIFEST.sha256 -c OK; spec-v13.md 2369037e."
  },
  {
   "name": "cont list OK and holds every pre-RB-4 input",
   "pass": false,
   "result": "scripts-sha256-cont.txt sha256 135b10cd..., 16445 bytes. It has 2 batches and 91 entries, all -c OK, with no duplicate path and no v13-list path. The first 16056 bytes hash to f81e7d86. It holds B1_PROBES (b1inputs/b1probes-79: probes-b1.js, expected.tsv, MANIFEST), all 84 files of snippets-d-82 (82 .js, MANIFEST, SOURCES.tsv), the step-c list, both dated texts and the self-test transcript. actions-v13.log has 91 HASHCHECK OK, 0 FAIL and 3 V13CHECK. The list is well formed but not yet final: the probe set is unsettled (F-2; 79 vs 86 probes), and 100a's node answer (s155/b1probes/manifest.tsv, 6400069a) is not listed."
  },
  {
   "name": "self-test transcript shows all cases passed for this list",
   "pass": true,
   "result": "469 PASS, 0 FAIL, SELFTEST-LIST start/end f47884eb 26 OK; the scripts are unchanged since the run."
  },
  {
   "name": "RB-2c fixes made",
   "pass": true,
   "result": "Every problem the RB-2c verifier raised is fixed. No __pycache__ remains in v13/scripts. design-3b.md now gives 32 files/64 rows as identifier and 96/192 anywhere, with the 72 explained (L233, L680-685, L814). The line slips now read L263-288, L265-287, L126-146 and L178. The gen_snippets3b.py header now cites transcript L1493 and partial L120-131 / report lines 146-157. rb2c MANIFEST dfc86489 (53 entries) checks OK. The fixer-rb2c/ folder outside s155 still exists (N-5, older round)."
  },
  {
   "name": "manifests -c OK",
   "pass": true,
   "result": "All check OK: rb2b 6c06f1a6 (66), rb2b/snippets-3a 5e5c7f85 (51), b1probes d7d0bf7f (52), rb2a 43a887de (9), rb2c dfc86489 (53), rb2c/snippets-3b 2f178349 (27), b1probes/probes 5f89a27d (2), b1inputs/b1probes-79 (2), b1inputs/snippets-d-82 (83), v13/MANIFEST (42)."
  },
  {
   "name": "step-c list and admit table",
   "pass": true,
   "result": "stepc-admit-2026-12-11.tsv is byte-equal to the rb2a .tsv. Its header is exact and it has one 7-field row: commit 1, step c, STEPC_ADMIT_KEY, exact:['Passed'], exact:['Failed'], STEPC_ADMIT_MSG, citing 93a. admit-v13.tsv is 34820515... with 2292 rows, byte-equal to b1/notes/admit-recheck/."
  },
  {
   "name": "trailers file exact",
   "pass": true,
   "result": "b1/notes/trailers.txt is cmp-equal to the two required lines (LF, 128 bytes)."
  },
  {
   "name": "nothing written outside allowed places",
   "pass": false,
   "result": "/tmp/node-compile-cache/ (554 files, v22.23.5-x64-9de703df-0) was created 2026-12-11T15:12:25Z-15:13:08Z, inside this round's npm/Terser step 2. It is outside s155/ and the tool folder, and RB-3prep-actions.log does not disclose it. Inside s155 there are model-identifier fixture files in the v13/selftest/run-20261211T151713Z-15750/ folder (m3*.txt). Older exact-trailer copies remain in rb2a/work and questions-48/verify/hyg/run-cases.sh. sjl-rest2/plan.md (15:02:02Z) predates the round's first log line."
  },
  {
   "name": "no gated process ran",
   "pass": true,
   "result": "There is no dotnet, launch, run-step, run-v13, wrap, selftest, MSBuild or VBCS process, and load is 0.00. b1/logs-v13, running-stages.txt, ref/, sjl155-backup, /home/user/js-sjl155, js-sjl155-build and /dev/shm/js-sjl155-suite are all absent."
  },
  {
   "name": "repos unchanged",
   "pass": true,
   "result": "broiler.js HEAD 18345e2b and Broiler.VM HEAD 731c0afc, both with empty porcelain status."
  },
  {
   "name": "reviewer findings settled in records",
   "pass": false,
   "result": "The records (common-rules-1118-reconstructed.md, 956 lines, mtime 15:01:20Z) end at 104a plus one correction record. Nothing after them settles F-2, 79 vs 86, 100a's hash, or 3a-01-y04, and nothing records B1_LIST_SHA256 f47884eb."
  }
 ],
 "problems": [
  "BLOCKING B-1 (open): F-2 is unsettled. b1/inputs/b1probes-79/expected.tsv L75 'blockargs-arrow-non-simple-after \"function|fn\"' is predicted by rb2b/design-3a.md (L655, L929, L1026) and SESSION-RESPONSE-rb2b-draft.md L256 to DIFF and stop commit 1's step d under 99a. rb2a/design-1-1c.md 8.1 predicts MATCH. No record up to 104a decides it, and the set is cont-listed unchanged. The session must decide before RB-4's first HELD; a changed set needs a new folder path and a new cont batch.",
  "SHOULD-FIX S-1 (open): 79 vs 86 probes is not decided. rb2b/b1probes-3a (4) and rb2c/b1probes-3b (3) are not in B1_PROBES, while the rb2b and rb2c designs and responses say they are added before RB-4. No record decides it.",
  "SHOULD-FIX S-2 (open): 100a's node answer ('2') is only in s155/b1probes/manifest.tsv (6400069a). That file is not in the cont list, B1_PROBES' MANIFEST lists only probes-b1.js and expected.tsv, and 100a says 'hashed before RB-4'.",
  "SHOULD-FIX S-3 (open): the step-d 3a-01-y04.js is 55e730e9 and still contains 'CONDITIONAL on Q-155-59'. rb2b/snippets-3a has b4872671. The dated text (e2cfb0d2, L256) names 55e730e9. The choice is not recorded, and rb2b's design-3a.md 5.1 and related files are stale.",
  "SHOULD-FIX S-4 (open): RB-3 is not complete. B1_LIST_SHA256 f47884eb is in neither the records nor the backup (README step 5). backup-v13.sh has not been run, so the transcript is not in the backup (step 6). The spec 7.1 dotnet smoke (gated) has not run, and no 87a backup push has been made.",
  "SHOULD-FIX S-5 (open): v13/selftest/run-20261211T151713Z-15750/m3.txt and m3v0.txt-m3v4.txt hold MODEL_RE hits (self-test fixtures), against the task's 'no model identifier in any file except the trailers file'. They are not removed and no departure is recorded.",
  "SHOULD-FIX S-6 (open): the exact Claude-Session trailer remains in rb2a/work/pre-fix/design-1-1c.md, rb2a/work/pre-fix/design-2.md, rb2a/work/drafts/design-1-1c.src.md, rb2a/work/drafts/design-2.src.md, rb2a/work/fix/d2-a.py and rb2a/work/fix/d11-b.py. questions-48/verify/hyg/run-cases.sh holds it composed from a variable (L9). Any of these staged under the backup fails the 5.5 hygiene check.",
  "New (verifier): this round's npm/node use (step 2, 15:12:25Z-15:13:08Z) created /tmp/node-compile-cache/v22.23.5-x64-9de703df-0/ (554 files). That is outside s155/ and the tool folder config names, and RB-3prep-actions.log does not disclose it.",
  "NIT (open, from the review): N-1 has no DEPARTURE recorded for mk-admit and stepc-admit-check running before any V13CHECK was possible, nor for lib-v13.sh called by hand. N-2: npm ci ran with --ignore-scripts, and the digest leaves out the .bin symlinks. N-3: the close-out edit scripts were not HASHCHECKed. N-4: a window-1 name check of d2-18 in 3b-14 is unconfirmed. N-5: an in-place reword of the actions log (disclosed), rb2b expected-rows 3a-46/47/50 not reproducible, and fixer-rb2c/ with 11 unique files outside s155."
 ]
}