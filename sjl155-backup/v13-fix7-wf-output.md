## fix

Fix 7 is in place. Run against the recorded outputs, the 32 step-d STOPs now come out as admitted NOTEs and nothing else changes. I have not run the full self-test (the Close phase does that), and the cont list is unchanged (`aea5179d`, 131 entries, cont-check rc 0, no batch made).

**New B1_LIST_SHA256 = `e93d85b0231d6d0c31013a07645abe4d017b421e3f89cc0d5f757578e9573f74`** (26 entries). It replaces 8c9058dd, kept at `v13/work/list-8c9058dd.txt`. The new MANIFEST is `d3a03167c03bfe323dd937c743d6278840c176eb77eeab81f86d0d6084ee1503` (44 paths). Two intermediate lists from this round (30c2e7a3, a67d0cb6) are not the round's list.

**112a text:** `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/notes/dated/design-1-1c-amendment-2026-12-13-112a.md`, sha256 `0cd2f6f8c64c23e1f9a9d9cc790203629a3ee35d8b6e544cc4cf75a6676c66f2`.
- It follows the 109a form and adds the one P message move `a|P|T041624|module` (EE0168 -> EE0170) to 8.1 a's P prediction. Nothing else changes; all citations were checked.
- It is not yet in the cont list. 112a requires it listed before any retake of step a.
- Its "Written" line says "about 18:10Z"; the file was actually written at 18:08:06Z.

**Changes:**
- **`mk-admit-v13.py`** (`08122701`): the 12-06 rows and the part-e.tsv rows now write `glob:match (divergence no longer holds)|*`.
  - That is the text `VectorRun.Report` writes at 783e5759 (L174-181, unchanged at o1). check-step's `admitted()` matches it with `fnmatchcase` on `<verdict>|<rendered>`.
  - The real rows agree: 282 in `b1/c1/d/rows.tsv` and 250 in `$REF/d/rows.tsv`.
- **`admit-v13.tsv`**: regenerated with README step 1's command, run in the cleared environment (`clean-env -`), 34820515 -> `95a4e21b`.
  - The diff is exactly 37 lines (L2138-2174), column 4 only, all `d|vec|` rows, `glob:match|*` -> the new pattern. It is saved at `v13/work/fix7-edit/admit-diff.txt`.
- **`selftest-v13.sh`** (`88f1caec`): new section 25, 24 checks, built from the 32 real rows held to their sums.
  - Under the old pattern it reproduces exactly the 32 real STOP lines; under the new list it gives 32 NOTEs.
  - The plain `match|*` control row is a NOTE, as before.
  - Moves to another error, to `difference`, or to a plain match still STOP.
  - I ran section 25 alone in a throwaway folder: 24 passed, 0 failed.
- **README L240 and spec 2.6 item 1 (L600):** one dated note line each, nothing else.
- **Pre-fix copies:** under `v13/work/pre-fix-7/`.

**(xxxvii) result:** I checked 27 pattern families against real rows (or against the writer code at 783e5759 where no real move exists yet). This was a mechanical cross-check using check-step's own matcher.
- Covered: step a P/K moves, step b dump, the 12-04b, 12-05 and 41c rows, the part C row limits, vectors, probes.tsv, probe-msgs.tsv.
- All 27 match under the new list.
- Under the old list only the two vector families failed.
- None of o1's 18 changed paths writes a report.
- mk-admit writes no rows for snippets, tests or step e.
- There are no further mismatches, so there are no owner question drafts and NEXT_Q stays Q-155-70.

**Dry readings:** check-step refuses to write under `v13/work`, so I recorded a DEPARTURE (18:18:12Z). It ran on copies in `v13/selftest/fix7-dry-run`, the outputs were moved to `v13/work/fix7-dry/<step>/`, and that folder was removed. Nothing was written into `b1/c1`; every file there and `commit-id.txt` are unchanged.

| Step | Recorded | Dry, new list | What differs |
|---|---|---|---|
| a | stop=0, note=1372 | same | only the header lines (folder path, admit sum) |
| b | stop=0, note=698 | same | only the header lines |
| c | stop=1, note=1, rc 10 | same | only the header lines; the recorded file's extra "STEPC fail-then-pass" line comes from run-step, not check-step |
| c-35c | stop=0 | same | only the header lines |
| d | stop=32, note=113, rc 10 | stop=0, note=145, rc 0 | the 32 STOP lines become NOTEs with the same key and answers, each by its part-e.tsv row (`admit-v13.tsv:2141-2174`); `rows.tsv` is identical |

Each step's diff is in `check-step.diff` in its folder.

**For the session:**
- The Close phase needs to make a cont batch with the 112a text and the new self-test transcript.
- Accept or reject the dry-reading DEPARTURE.
- Spec section 7, the README's "items 1-24" table row and the README's fix history do not yet name section 25 or fix 7, because the brief limited README and spec edits to the generator rows.

Files are in `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/`:
- `v13-fix7-report.md`
- `b1/notes/v13-fix7-actions.log`
- `b1/notes/dated/design-1-1c-amendment-2026-12-13-112a.md`
- `v13/scripts/mk-admit-v13.py`
- `v13/scripts/admit-v13.tsv`
- `v13/scripts/selftest-v13.sh`
- `v13/scripts-sha256-v13.txt`
- `v13/MANIFEST.sha256`
- `v13/work/fix7-edit/xxxvii-table.tsv`
- `v13/work/fix7-dry/`

## reviews

[
 "No blocking findings. Every pattern check the fixer reported holds up, and I re-derived all five dry readings myself with the same results. There is one should-fix and two nits.\n\n**What I confirmed independently:**\n- **The writer.** `VectorRun.cs` at 783e5759: `Report` (L174-181) writes `Name(verdict)` and then `\" (divergence no longer holds)\"` when `DivergenceNoLongerHolds` holds (L56-57: the verdict is Match and the vector has a `divergence.<engine>` field). `Compare` (L118) gives ClassifiedDivergence only when that same field is present. So every vector that reads classified-divergence at $REF takes the suffix when it moves to match.\n- **o1 and later commits.** `git diff 783e5759 b5e6096c` is empty for the conformance library, the vector tests, `conformance/` and the parse-corpus tools; none of o1's 18 paths matches vector, conformance, prelude, run_probes, parse-corpus or classify. The declared file lists of design-2 2.1, 3a 3.1 and 3b 3.0 hold no `conformance/vectors` path, so the divergence fields stay at every commit and the suffix form holds at commits 2, 3a and 3b.\n- **The matcher.** `vectors_rows` (L285-310) builds `<verdict>|<rendered>`; the answers are escaped (`esc`) before `admitted()`; `cell_ok` uses `fnmatchcase`, where parentheses are literal.\n- **The real rows.**\n  - $REF/d has 79 classified-divergence rows and 250 suffixed matches; b1/c1/d has 47 and 282.\n  - All 37 listed vectors are classified-divergence at $REF. 32 move at c1, all in the suffixed form.\n  - The 5 that do not move are ee0097, ee0111 and ee0147 (commit 2) and ff4/0002 and ff5/0004 (commit 3), as design-1-1c 8.1 d predicts.\n  - 79 - 47 = 32, so no unlisted vector moved.\n- **admit-v13.tsv.**\n  - Compared with the pre-fix-7 copy: 2304 lines each, 37 differing lines (L2138-2174), column 4 only, `glob:match|*` -> `glob:match (divergence no longer holds)|*`.\n  - Every literal key exists in $REF's rows, except the two `b|unclassified|K` keys, which come from classify_c's output and are not in rows.tsv, as expected. No key contains a stray glob character.\n  - The v13 list passes `sha256 -c` (`e93d85b0`).\n- **The (xxxvii) table, row by row.** Families that only appear later, checked against the code at 18345e2b:\n  - **classify_c 6477d52f.** The 12-05 K moves (refused -> accepted) go to `unclassified.tsv` as `refused Broiler.JavaScript.Runtime.JSException:SyntaxError` -> `accepted -`. `partc_rows_check` skips unclassified rows. `--rev-pass-absent` is passed by run-step L328.\n  - **DumpOne.** L216 writes `accepted|<h>|absent|-`, which matches `=PASSABSENT`.\n  - **Probes.** V010/V015/V039/V041/V042 read `\"2,2\"`, `2` and `\"\"` at $REF, the same forms as their `exact:` answers.\n  - **Dry d NOTEs.** They split 32 part-e.tsv, 84 probes.tsv and 29 probe-msgs.tsv.\n  - **Report text.** No v13 script parses NOTE lines, so the parentheses in the answer cannot break anything downstream.\n- **Dry readings.** I diffed each recorded `check-step.txt` against `v13/work/fix7-dry/<step>/check-step.txt`; each diff is byte-identical to the fixer's `check-step.diff`.\n  - **a, b, c-35c:** only the `dir=` and `admit=` header lines differ (c-35c also the `overlay=` path). rows.tsv, check-stops.tsv, rc and rerun-rows.tsv are identical.\n  - **c:** the same, plus the recorded file's `STEPC fail-then-pass` line, which run-step writes (L608), not check-step.\n  - **d:** rows.tsv is identical. Lines 119-150 are 32 `STOP ... (not in the list)` lines that become NOTEs with the same key, ref and now. Each NOTE cites `admit-v13.tsv:<n>: part-e.tsv:<m>`, and I checked that line n holds that key and source. SUMMARY goes from stop=32 note=113 rc 10 to stop=0 note=145 rc 0.\n\n**Findings:**\n\n1. **should-fix: the allow-file rows for vector moves at commits 2 and 3a will hit the same form problem as fix 7. Neither the (xxxvii) table nor the Close items cover them.**\n   - Files: `rb2a/design-2.md` 4.1 (L404-416) and `rb2b/allow-prev-3a.draft.tsv` (the `d|vec|semantics/scopes/ff5/0004` row). Both are under `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/`.\n   - Evidence:\n     - `prev_judge` looks up allow rows by exact text (`allow.get((step,key,a,b))`). `allow-check` (L1066-1073) checks only the row's form.\n     - Design-2 4.1 gives the new vector answer only as \"match, the expected value\", and the 3a draft's new answer is a placeholder, `<the row of a matching vector, value 1>`.\n     - If either is written as `match|\u2026`, commit 2's step d (against 1a) or 3a's (against 2) stops, even though the move against $REF is now a NOTE.\n   - Fix: before RB-5 writes these files, record the exact rows in the Close-phase or RB-5 brief (a session note; no v13 change needed). The texts come from $REF/d/engine-vectors.tsv's expected column; hex digits are uppercase, as ff5/0002 renders them:\n     - ee0097/0001: `classified-divergence|error: SyntaxError` -> `match (divergence no longer holds)|value: f64:0x4000000000000000`\n     - ee0111/0001 and ee0147/0001: `classified-divergence|error: SyntaxError` -> `match (divergence no longer holds)|value: str:\"function\"`\n     - ff5/0004 (3a): `classified-divergence|value: f64:0x4000000000000000` -> `match (divergence no longer holds)|value: f64:0x3FF0000000000000`\n     - The \"[open]\" step-b rows of design-2 4.1: key `b|unclassified|K|J000072|sloppy` (and J001979), `refused Broiler.JavaScript.Runtime.JSException:SyntaxError` -> `accepted -`.\n   - Option: a by-hand check that each allow row's new answer is admitted against $REF by `admitted()`.\n\n2. **nit: the (xxxvii) table's 12-04b row (\"J000916 strict (c1/a), the 12-04b row alone\") misstates what actually admits those moves.**\n   - File: `v13/work/fix7-edit/xxxvii-table.tsv` row 3, and \u00a73 of `v13-fix7-report.md`.\n   - Evidence:\n     - `admitted()` returns the first row that matches. In the real reading, `b1/c1/a/check-step.txt` admits all four 12-04b keys by the part-c-p-moves rows `admit-v13.tsv:2073/2076/2085/2088` (`glob:refused|*`), never by L2114/2117/2120/2123.\n     - At step b, the partc-row rules are a union (spec 2.4, L488: \"or\"). So the 12-04b message pattern and its `rows:EE0162`-only limit are never the deciding row.\n     - `xxxvii-check.py` tests `pair_ok` on one chosen row, not `admitted()` over the whole list, so it cannot show this.\n   - The form itself is right; there is no mismatch. Fix: reword the table and report to say these rows are shadowed by the part-c-p-moves rows. If the session wants 12-04b item 2's narrowing to take effect, that is a spec or owner point outside fix 7.\n\n3. **nit: self-test 6m generates `admit-merged.tsv` from the real lists but never compares it with the listed `admit-v13.tsv`.**\n   - File: `v13/scripts/selftest-v13.sh` L1061-1064.\n   - Evidence: only the probe-msgs count line is checked. Nothing proves the hashed table is the generator's output, which is fix 7's whole claim, beyond the fixer's own regeneration.\n   - Fix: at the Close phase, compare the self-test's `$ROOT/admit-merged.tsv` with `v13/scripts/admit-v13.tsv` (expect identical, `95a4e21b`) and record it in the transcript. A future v13 change could add this as a 6m check.\n\nI wrote only to `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/work/fix7-review-patterns/`: `vecrows.tsv`, `vecids.txt` and `mydiff-{a,b,c,c-35c,d}.txt`. I ran no v13 scripts and edited nothing else.",
 "**Fix 7 review, records and scope lens: no blocking findings, 5 should-fix, 4 nits**\n\n**Checked and clean**\n- **admit-v13.tsv:** I compared it with `pre-fix-7/scripts/admit-v13.tsv` cell by cell.\n  - Both files are 2304 lines. Exactly 37 lines differ (L2138-2174), and only column 4 changes.\n  - Every one is a `d\\td|vec|` row going `glob:match|*` -> `glob:match (divergence no longer holds)|*`: 34 from part-e.tsv and 3 from `predeclared-addendum-2026-12-06.tsv` (53a).\n  - No `glob:match|*` cell is left. `fix7-edit/admit-diff.txt` (f69fea08) reproduces byte for byte.\n  - The new form matches `VectorRun.cs` at 783e5759 (the `DivergenceNoLongerHolds` suffix), and that file is unchanged at o1.\n- **Scope of the diff against pre-fix-7:**\n  - Four listed files changed: mk-admit-v13.py (constants, 2 call sites, 1 docstring line), admit-v13.tsv, selftest-v13.sh (3 header lines and section 25 only), README.md (1 line, L240).\n  - Outside the list, spec-v13.md changed (L600-603 only). OWNER-QUESTIONS-v13.md is unchanged.\n  - The pre-fix copies all match list 8c9058dd (`sha256sum -c` OK).\n- **List and MANIFEST:**\n  - The list is e93d85b0 (26 entries) and `-c` is OK. Against 8c9058dd only README, admit, mk-admit and selftest changed.\n  - The MANIFEST is d3a03167 (44 paths) and `-c` is OK; it adds spec to those four changes. `work/list-8c9058dd.txt` is 8c9058dd.\n- **112a text (0cd2f6f8):**\n  - The quote is byte-exact with the records file L1003.\n  - Every cited sum matches: 6f9cd11a, 8d08d4e4, e342a584, 1fe93f38, e5002470, 0cde59d3, c24cc5fc, c5885726.\n  - The cited lines say what the text says they say: check-step L994/L318, predeclared L93-95/L201, facts L327, admit L2099 (the same in old and new), o1 SyntaxValidation.cs L343 and SyntaxMessages.cs L121, test262-paths.tsv:2066 = T041624.\n  - It amends 8.1 a's P prediction only and follows the 109a form. It adds nothing beyond 112a; the cause is marked [inference].\n- **Records untouched:**\n  - `b1/c1/{a,b,c,c-35c,d}`: `hashes.txt -c` is OK and no file is newer than 17:20Z. `commit-id.txt` is bdf71c8a.\n  - `$REF`: MANIFEST 93158930 `-c` OK, every step's `hashes.txt` OK, nothing newer than 2026-12-12 18:00 in ref or ref-verify.\n  - The cont list (aea5179d, 131 entries) checks OK in full, which covers the hashed dated texts.\n  - In both checkouts, no working file is newer than 17:37:57Z and neither index changed.\n  - The only new file under `b1/notes/dated` is the 112a text.\n- **Dry outputs:**\n  - Each `check-step.diff` reproduces.\n  - Every `rows.tsv`, `check-stops.tsv`, `.rc` and `rerun-rows.tsv` is byte-equal to the recorded one, except d's stops and rc.\n  - At d, the 32 STOP lines become 32 NOTE lines with the same key, ref and now, by admit L2141-2174.\n- **Section 25 fixtures:** refv25, nowv25, rows25 and stop25 equal the real lines (stop25 matches check-step.txt 3b0d8b71). They are embedded in the script, so moving b1/c1 aside will not break them.\n- **Secrets:**\n  - I ran a value scan (values not printed) over 53 new or changed files: 0 hits.\n  - No model identifier or address is in a new file. The only email-like strings are pre-existing fixture lines in selftest-v13.sh.\n  - The fix7-review-patterns folder at 18:21:59Z is another review lens's, not the fixer's.\n\n**Findings**\n\n1. **should-fix \u2014 V13CHECK gaps against ruling (xxxv).** File: `b1/notes/actions-v13.log`, `v13/work/fix7-edit/run-dry.sh`, `v13/work/fix7-harness/mk.sh`.\n   - **Evidence:**\n     - The `lib-v13.sh dep` call (DEPARTURE 18:18:12Z) had no V13CHECK of its own. The last lib check, at 18:17:44Z, served the CONFINE attempt.\n     - `run-dry.sh` `cs()` makes 5 check-step calls through `lib clean-env` after one V13CHECK set (18:18:17Z), with no check inside `cs()`.\n     - `mk.sh` makes all of section 25's check-step calls after one set (18:15:58Z).\n     - Integrity is not affected: lib is e241fd1c and check-step 5b17a0b7 in every V13CHECK line from 18:14:22Z to 18:19:10Z, and both are in e93d85b0.\n   - **Fix:** the session records these as a departure of fix 7, as (xxxiv) and (xxxv) did (no backdated DEPARTURE). Any later driver puts the two-line `v13c` form inside its per-call function.\n\n2. **should-fix \u2014 (xxxvii) reread is logged only after the list was hashed.** File: `b1/notes/v13-fix7-actions.log` L8, L11, L13, L14.\n   - **Evidence:** the lists were written at 18:14:22Z (30c2e7a3), 18:15:29Z (a67d0cb6) and 18:16:07Z (e93d85b0). The only (xxxvii) record is the XXXVII line at 18:17:11Z, with its V13CHECKs at 18:16:44Z and 18:16:53Z against e93d85b0. (xxxvii) says \"before the list is hashed\", and no line shows the on-paper reread before that.\n   - **Fix:** a session reading records the order as a departure. The result was \"no mismatch\", so e93d85b0 would be unchanged and nothing needs re-hashing.\n\n3. **should-fix \u2014 112a text unlisted; 111a's move-aside still pending.** File: `b1/notes/dated/design-1-1c-amendment-2026-12-13-112a.md`, cont list.\n   - **Evidence:** 0cd2f6f8 is not in the cont list (aea5179d, 131 entries). 112a requires \"written and listed before any retake of step a\". `b1/c1/{a,...,d}` are not moved (rightly, not fix 7's step).\n   - **Fix:** the Close phase's cont batch lists the text at 0cd2f6f8 with the e93d85b0 self-test transcript, with HASHCHECK before and after. The retake stage then does 111a's move-aside, with file lists, under a DEPARTURE.\n\n4. **should-fix \u2014 docs left stale under the new list.** File: `v13/spec-v13.md` L1398 (section 7 ends at item 24) and the N-table; `v13/scripts/README.md` L397 (\"7 self-test items 1-24\"), L261-267 (list history ends at fix 6 / b35620e6) and the fix-history paragraphs (L205 is the last, fix 6).\n   - **Evidence:** e93d85b0 hashes a spec and README that describe 24 sections while `selftest-v13.sh` has section 25. Fix 6 updated the matching lines.\n   - **Fix:** no self-test transcript exists for e93d85b0 yet. So either add these records-only lines now and re-list (new list and MANIFEST; pre-fix-7 stays), or have the session record a reading that accepts the gap until the next v13 change. Adding the lines now is better.\n\n5. **should-fix \u2014 action log incomplete.** File: `b1/notes/v13-fix7-actions.log`.\n   - **Evidence:**\n     - No timed line for the pre-fix (xxxvii) table run (V13CHECK at 18:16:53Z).\n     - The cont-check (V13CHECK at 18:19:10Z) appears only inside the END line.\n     - The selftest re-edit after harness run 1 (mtime 18:15:53Z) and the harness ROOT removals are folded into the 18:16:07Z line.\n     - The mk-admit EDIT is logged at 18:14:22Z, but the file's mtime is 18:11:05Z.\n   - **Fix:** append lines marked \"recorded late at <now>\" naming each action and its time, not backdated.\n\n6. **nit \u2014 the 112a text's \"Written\" time.** File: the 112a text, L3.\n   - **Evidence:** it says \"about 18:10Z\"; the mtime is 18:08:06Z and the WROTE line says 18:08:24Z.\n   - **Fix:** do not edit the text. Put the exact time in the cont batch's comment line.\n\n7. **nit \u2014 report wording on the README and spec notes.** File: `v13-fix7-report.md` \u00a74.\n   - **Evidence:** the spec note is 4 lines (L600-603), not \"one dated note line\". The README note says \"regenerated with this command\", but the run was inside `clean-env -` (log L9).\n   - **Fix:** correct the report's wording.\n\n8. **nit \u2014 wrong old value for mk-admit.** File: `v13-fix7-report.md` L60.\n   - **Evidence:** \"14536 -> 0812...\" gives the old file's byte size, not its sha.\n   - **Fix:** the old sha256 is 2b9976c11411c3d590e49976d53417aa3013d7bf93174742c75584f585591453.\n\n9. **nit \u2014 intermediate lists not kept.** File: `b1/notes/actions-v13.log` (V13CHECK lines against 30c2e7a3 and a67d0cb6).\n   - **Evidence:** neither list text is kept, and neither is the selftest b3e2ac43 that harness run 1 used. Only the console output (`harness-dev1.out`) is kept.\n   - **Fix:** say in the report that they are not kept and cannot be rebuilt. The script sums in the V13CHECK lines are the record.\n\nI wrote no files; nothing was written under `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/work/fix7-review-records/`."
]

## close

Fix 7 is closed. The final v13 list is `424423fb`, the self-test passed (713 passed, 0 failed, rc 0), and one cont batch of 14 entries is appended. Nothing gated ran and nothing was pushed. One new gap of mine is described under R2-1 and is not in the listed report.

**Final B1_LIST_SHA256 = `424423fbed604c2e1a24c3040d85f17654c0d66e4bfb0082e644a3ae7df6d686`** (26 entries).
- The list changed because of review 2's finding 4: `README.md` is now f45f05b6. `spec-v13.md` (ecb1a7c0) also changed but is not in the list.
- MANIFEST is `4dcf46da78a681957a3a45c6b319405aa066686af62141823ebd070f80aca65c` (44 paths).
- It replaces `8c9058dd` and the fixer's `e93d85b0`, kept as `v13/work/list-e93d85b0.txt`. Copies of the files before my edits are in `v13/work/pre-fix-7c/`.
- `admit-v13.tsv` (95a4e21b), `mk-admit-v13.py` and `selftest-v13.sh` are as the fixer left them.

**Cont list:** `7f125ffee28fa2037535430e92d5687b12355ade71a45105ea9998093d6745ec`, 145 entries, 32319 bytes.
- The batch `# batch 2026-12-13T18:41:54Z` adds 14 entries: the 112a text (0cd2f6f8), the transcript, the report, the reviews' notes, two file lists of the dry readings, the allow-row check, and review 1's seven files.
- Before the batch, cont-check returned 0 (aea5179d, 131 entries). After it, cont-check returned 0, every entry passed HASHCHECK, and the first 29189 bytes still hash to aea5179d.

**Self-test:**
- **Run:** `B1_LIST_SHA256=424423fb… bash selftest-v13.sh`. Section 25 (the new case) gave 24 PASS. The SELFTEST-LIST start and end lines both read `424423fb … 26 OK`, and every planted-value call reads absent.
- **Transcript:** `v13/selftest/selftest-v13-424423fb-close.out` (4cd63848). The run folder is kept as `v13/selftest/run-20261213T183525Z-5117`, and the listed `selftest-v13.out` is restored to 8e162b49.

**Finding outcomes:**
- **R1-1 (should-fix), fixed as a session note:** the exact allow-file rows for commits 2 and 3a are in report §10.4. I checked all 8 with check-step's own `admitted()`: each is admitted against `$REF`, and the two controls are not.
- **R1-2 (nit), reworded:** §3 now says the 12-04b rows are shadowed by the part-c-p-moves rows. This is not an owner point: 48a's text admits the four variants alongside the list rather than narrowing it.
- **R1-3 (nit), answered:** I reran README step 1's generator by hand; its output is byte-identical to the listed `admit-v13.tsv`. I did not add a self-test check, because 6m only runs with `--read-merged-lists`, which README step 6 does not pass.
- **R2-1 (should-fix), for the session to record as a departure:**
  - **Fixer's gaps:** their V13CHECK gaps are recorded as asked.
  - **My redo:** it runs the two-line check inside each call.
  - **My own gap:** my 14 post-batch HASHCHECKs ran without their own V13CHECK pairs. I logged this, not backdated, and repeated all 14 with pairs (14 OK). The listed report does not name this gap; it is only in the action log.
- **R2-2 (should-fix), for the session to record as a departure:** the file times confirm the (xxxvii) reread ran after the list was hashed.
- **R2-3 (should-fix), fixed:** the 112a text is now listed. Moving `b1/c1` aside is the retake stage's job.
- **R2-4 (should-fix), fixed:**
  - **README and spec:** a fix-7 paragraph, the list history, the "items 1-25" row, spec section 7 item 25 and N-35.
  - **Redone because the list changed:** the list and MANIFEST, and the dry readings, under a DEPARTURE written at 18:33:49Z. The readings give the same results; step d reads stop=0 note=145 rc 0.
- **R2-5 (should-fix), fixed:** five "recorded late" lines appended to the action log.
- **R2-6 (nit), not edited:** the 112a text keeps 0cd2f6f8; its exact written time (18:08:06Z) is in the batch's comment line.
- **R2-7, R2-8, R2-9 (nits), corrected:** the report's wording, the old `mk-admit` sha (2b9976c1…), and a note that the intermediate lists were not kept.
- **Extra:** the fixer's §8 quoted a placeholder address that matches config's address pattern. I reworded it before listing.

**Secret-value scan:** checked by variable name only, no values printed: 2231 new files plus a second pass after the final writes, no hits. The model-identifier, address and trailer counts are 0 in the files I wrote, the 112a text, the transcript and the batch files.

**Owner question drafts:** none. NEXT_Q stays Q-155-70.

**For the session:**
- Accept or reject the two dry-reading DEPARTUREs (18:18:12Z and 18:33:49Z).
- Four stray files written this round sit at the scratchpad root: `admvec.txt`, `c1-before.sha`, `q112a.txt`, `stopkeys.txt`. They are clean and I left them in place.

Files are in `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/`:
- `v13-fix7-report.md` (section 10, "Review and close")
- `b1/notes/v13-fix7-actions.log`
- `b1/notes/v13-fix7-reviews.md`
- `v13/selftest/selftest-v13-424423fb-close.out`
- `v13/scripts-sha256-v13.txt`
- `v13/MANIFEST.sha256`
- `v13/scripts/README.md`
- `v13/spec-v13.md`
- `v13/work/fix7-close/`
- `v13/work/fix7-dry-r2/`

## verify

{
 "ok": true,
 "b1_list_sha256": "424423fbed604c2e1a24c3040d85f17654c0d66e4bfb0082e644a3ae7df6d686",
 "cont_sha256": "7f125ffee28fa2037535430e92d5687b12355ade71a45105ea9998093d6745ec",
 "dated_112a": "0cd2f6f8c64c23e1f9a9d9cc790203629a3ee35d8b6e544cc4cf75a6676c66f2",
 "checks": [
  {
   "name": "v13 list -c",
   "result": "scripts-sha256-v13.txt hashes to 424423fb, has 26 entries, and -c is all OK. It has the same 26 paths as 8c9058dd. Against 8c9058dd, 4 sums changed (README, admit-v13.tsv, mk-admit-v13.py, selftest-v13.sh). Against e93d85b0, only README changed (f45f05b6).",
   "pass": true
  },
  {
   "name": "MANIFEST -c",
   "result": "MANIFEST.sha256 hashes to 4dcf46da and has 44 paths. -c run from v13/ gives rc 0. Against pre-fix-7, only the sums of README, admit, mk-admit, selftest and spec-v13.md (ecb1a7c0) changed. pre-fix-7 matches list-8c9058dd and pre-fix-7c matches list-e93d85b0 (0 failures each).",
   "pass": true
  },
  {
   "name": "admit-v13.tsv diff vs 34820515",
   "result": "Both files have 2304 lines. Exactly 37 cells differ, on 37 lines (L2138-2174), all in column 4 and all d|vec rows: 'glob:match|*' became 'glob:match (divergence no longer holds)|*'. The rows are 3 from the 12-06 addendum (53a) and 34 from part-e.tsv. No other field differs. mk-admit diff: the VEC_REF/VEC_NOW constants, their use at L196 and L199, and one docstring line. admit-regen.tsv is also 95a4e21b.",
   "pass": true
  },
  {
   "name": "pattern vs real rows; fnmatchcase by hand over b1/c1/d/rows.tsv",
   "result": "I re-implemented check-step's admitted/pair_ok/cell_ok and ran them over all 111716 keys of $REF/d and c1/d (154 moved: 113 probe, 32 vec, 9 b1probe). Exactly 32 keys change admission between the old and new lists, all from not admitted to admitted (part-e rows 2141+). They are exactly the 32 real STOP keys of c1/d/check-step.txt (3b0d8b71). All 32 'now' values match the new pattern and all 32 ref values match classified-divergence|*. $REF has 250 rows in this form and c1/d has 282 (282-250 = the 32). No other row is newly admitted. The 9 b1probe moves are unadmitted under both lists, as before (99a manifest rule).",
   "pass": true
  },
  {
   "name": "dry readings (fix7-dry-r2 and fix7-dry)",
   "result": "a, b, c and c-35c: rows, check-stops and rerun-rows are byte-equal to b1/c1. SUMMARY and rc are unchanged (0/1372 rc 0; 0/698 rc 0; stop=1 note=1 rc 10; 0/0 rc 0). check-step.txt differs only in the dir/admit head lines, plus c's run-step STEPC line. d: rows equal; check-stops 32 lines -> empty; rc 0; SUMMARY stop=0 note=145. All 32 STOP lines became NOTE with the same key, ref and now; nothing else changed. fix7-dry and fix7-dry-r2 are equal apart from the heads, and both file lists pass -c.",
   "pass": true
  },
  {
   "name": "self-test transcript",
   "result": "selftest-v13-424423fb-close.out hashes to 4cd63848 and has 745 lines: 713 PASS, 0 FAIL, '713 passed, 0 failed'. The SELFTEST-LIST start and end lines both read 424423fb 26 OK. Section 25 has 24 PASS lines (25a-25f, including the plain match|* control). It equals the run copy in run-20261213T183525Z-5117. planted.log has 229 absent and 3 present (the control, compare-control and classify-control calls). The listed selftest-v13.out is 8e162b49. selftest-v13.sh differs from pre-fix only by additions (header lines and section 25).",
   "pass": true
  },
  {
   "name": "112a dated text",
   "result": "The file hashes to 0cd2f6f8. It contains records-file L1003 (112a) byte for byte. It follows the 109a form (Written, Seen before writing, Whose decision, sections 1-3). These citations check out: predeclared L93-95/L201 (0cde59d3), facts-1-2 L327 MR1 (c24cc5fc), c1/a/check-step L994/L318 (e342a584), admit L2099, b-reading L26/L39, a-reading L17, and o1's SyntaxMessages L121 and SyntaxValidation L343. It is in the cont list's 18:41:54Z batch as the first entry. No retake of step a has happened.",
   "pass": true
  },
  {
   "name": "cont list append-only and HASHCHECK",
   "result": "The list hashes to 7f125ffe: 32319 bytes, 145 entries. The first 29189 bytes end at a newline, hash to aea5179d and hold 131 entries; aea5179d/131 matches the RB-5a-1r log. One new batch was added with 14 entries. sha256sum -c over all 145 entries gives rc 0. No path is duplicated.",
   "pass": true
  },
  {
   "name": "b1/c1, $REF, dated texts, frozen files untouched",
   "result": "b1/c1: 290 files, all OK against c1-before.sha256 (run from b1/c1). The newest mtime is 16:58:22Z. Every step's hashes.txt -c is OK. commit-id.txt is bdf71c8a and the readings keep their cited sums. $REF: MANIFEST is 93158930 with -c OK, every step's hashes.txt -c is OK, and the newest file is from 2026-12-12. Dated texts: only the new 112a file is dated 12-13, and the listed dated texts pass HASHCHECK. The five FROZEN blobs match config at HEAD and in the working tree. The RB-5a-1r report is still c5885726.",
   "pass": true
  },
  {
   "name": "checkouts",
   "result": "js-sjl155: sjl-15-5 at 783e5759, porcelain --ignored 0. broiler.js: main at 18345e2b, porcelain --ignored 0. o1 b5e6096c is still a commit object, on no branch.",
   "pass": true
  },
  {
   "name": "no gated run",
   "result": "gated.txt reads 'none 2026-12-13T16:56:46Z' with mtime 16:56:46. gate.log's mtime is 16:56:46 and gate.lock's is 2026-12-11. No logs-v13 file is newer than 16:57Z. running-stages reads 'none 17:01:04Z'. No dotnet, MSBuild, VBCSCompiler, run_test262 or v13 process is running. The last launch-v13 V13CHECK in actions-v13.log is at 16:01:15Z.",
   "pass": true
  },
  {
   "name": "secret/model/email scans",
   "result": "Secrets were checked by variable name only, with no values printed: 11 names over 2238 files (new since 18:06Z, plus the fix7 and pre-fix-7 dirs), 0 hits. The model pattern has 0 hits outside the self-test's own m3*.txt fixtures, which give the same 6 hits as earlier runs. The email pattern found placeholder domains only (example.com/example.invalid) and no user address. Trailers: 0 hits.",
   "pass": true
  },
  {
   "name": "every (xxxvii) family accounted for",
   "result": "I grouped admit-v13.tsv by (stage, key form, ref pattern, answer pattern, source). Every group maps to a row of report section 3's table: a P 698, b dump 698, 12-04b 4+4, =M 3+3, K acc->ref 3, K crashed 3, 12-05 2+2, =PASSABSENT 1, vec 34+3, probe THROWS (template) 83, THROWS SyntaxError 1, exact 5, =MSG 39, partc-row P 698+4, K 1+1, raw/json 2. They total 2292, the generator's count. xxxvii-table.tsv has 27 yes; the pre-fix table has 25 yes and 2 NO (the vector families).",
   "pass": true
  }
 ],
 "problems": [
  "Minor: the close says the address pattern gives 0 hits in every file it wrote. But v13/work/fix7-close/v13-fix7-report.fixer.md (c70dec3a, the close's verbatim copy of the fixer's text) has 1 EMAIL_RE hit: the self-test's example.com placeholder, which section 10.3 item 6 reworded out of the listed report only. It is not a user address and is not in the cont list, but it would fail backup hygiene if copied into a backup source.",
  "For the session, not a verification failure: two dry-reading DEPARTUREs (18:18:12Z, 18:33:49Z) are waiting to be accepted or rejected. R2-1 (the fixer's V13CHECK gaps) and R2-2 (the (xxxvii) reread, whose tables are dated 18:16:45Z, after list e93d85b0 at 18:15:58Z) are to be recorded as departures. The closer's own gap is that the 14 post-batch HASHCHECKs at 18:41:54Z ran without their own V13CHECK pairs. It is logged at 18:42:12Z in v13-fix7-actions.log, and all 14 were repeated with pairs (actions-v13.log L1849-1890). The listed report does not name this gap.",
  "Housekeeping: four stray files from this round sit at the scratchpad root: admvec.txt, c1-before.sha, q112a.txt and stopkeys.txt. They are clean and unlisted."
 ],
 "owner_questions": []
}