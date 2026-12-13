# SJL-15.5 B-1 redo: v13 fix 7, the two review lenses' notes (as received by the closer)

Written 2026-12-13 (machine clock about 18:40Z) by the closer of v13 fix 7. The two texts below are the reviews of the
fixer's round (report `s155/v13-fix7-report.md` as the fixer left it, kept as
`s155/v13/work/fix7-close/v13-fix7-report.fixer.md` c70dec3a), copied as the closer received them in its brief (JSON strings,
with their escaped line breaks written out as line breaks). Neither text is otherwise edited. The outcome of each finding is in the report's section 10, "Review
and close". Review 1's own working files are `s155/v13/work/fix7-review-patterns/` (vecrows.tsv, vecids.txt,
mydiff-{a,b,c,c-35c,d}.txt), listed with this text. Review 2 wrote no files.

---

## Review 1 (patterns lens)

No blocking findings. Every pattern check the fixer reported holds up, and I re-derived all five dry readings myself with the same results. There is one should-fix and two nits.

**What I confirmed independently:**
- **The writer.** `VectorRun.cs` at 783e5759: `Report` (L174-181) writes `Name(verdict)` and then `" (divergence no longer holds)"` when `DivergenceNoLongerHolds` holds (L56-57: the verdict is Match and the vector has a `divergence.<engine>` field). `Compare` (L118) gives ClassifiedDivergence only when that same field is present. So every vector that reads classified-divergence at $REF takes the suffix when it moves to match.
- **o1 and later commits.** `git diff 783e5759 b5e6096c` is empty for the conformance library, the vector tests, `conformance/` and the parse-corpus tools; none of o1's 18 paths matches vector, conformance, prelude, run_probes, parse-corpus or classify. The declared file lists of design-2 2.1, 3a 3.1 and 3b 3.0 hold no `conformance/vectors` path, so the divergence fields stay at every commit and the suffix form holds at commits 2, 3a and 3b.
- **The matcher.** `vectors_rows` (L285-310) builds `<verdict>|<rendered>`; the answers are escaped (`esc`) before `admitted()`; `cell_ok` uses `fnmatchcase`, where parentheses are literal.
- **The real rows.**
  - $REF/d has 79 classified-divergence rows and 250 suffixed matches; b1/c1/d has 47 and 282.
  - All 37 listed vectors are classified-divergence at $REF. 32 move at c1, all in the suffixed form.
  - The 5 that do not move are ee0097, ee0111 and ee0147 (commit 2) and ff4/0002 and ff5/0004 (commit 3), as design-1-1c 8.1 d predicts.
  - 79 - 47 = 32, so no unlisted vector moved.
- **admit-v13.tsv.**
  - Compared with the pre-fix-7 copy: 2304 lines each, 37 differing lines (L2138-2174), column 4 only, `glob:match|*` -> `glob:match (divergence no longer holds)|*`.
  - Every literal key exists in $REF's rows, except the two `b|unclassified|K` keys, which come from classify_c's output and are not in rows.tsv, as expected. No key contains a stray glob character.
  - The v13 list passes `sha256 -c` (`e93d85b0`).
- **The (xxxvii) table, row by row.** Families that only appear later, checked against the code at 18345e2b:
  - **classify_c 6477d52f.** The 12-05 K moves (refused -> accepted) go to `unclassified.tsv` as `refused Broiler.JavaScript.Runtime.JSException:SyntaxError` -> `accepted -`. `partc_rows_check` skips unclassified rows. `--rev-pass-absent` is passed by run-step L328.
  - **DumpOne.** L216 writes `accepted|<h>|absent|-`, which matches `=PASSABSENT`.
  - **Probes.** V010/V015/V039/V041/V042 read `"2,2"`, `2` and `""` at $REF, the same forms as their `exact:` answers.
  - **Dry d NOTEs.** They split 32 part-e.tsv, 84 probes.tsv and 29 probe-msgs.tsv.
  - **Report text.** No v13 script parses NOTE lines, so the parentheses in the answer cannot break anything downstream.
- **Dry readings.** I diffed each recorded `check-step.txt` against `v13/work/fix7-dry/<step>/check-step.txt`; each diff is byte-identical to the fixer's `check-step.diff`.
  - **a, b, c-35c:** only the `dir=` and `admit=` header lines differ (c-35c also the `overlay=` path). rows.tsv, check-stops.tsv, rc and rerun-rows.tsv are identical.
  - **c:** the same, plus the recorded file's `STEPC fail-then-pass` line, which run-step writes (L608), not check-step.
  - **d:** rows.tsv is identical. Lines 119-150 are 32 `STOP ... (not in the list)` lines that become NOTEs with the same key, ref and now. Each NOTE cites `admit-v13.tsv:<n>: part-e.tsv:<m>`, and I checked that line n holds that key and source. SUMMARY goes from stop=32 note=113 rc 10 to stop=0 note=145 rc 0.

**Findings:**

1. **should-fix: the allow-file rows for vector moves at commits 2 and 3a will hit the same form problem as fix 7. Neither the (xxxvii) table nor the Close items cover them.**
   - Files: `rb2a/design-2.md` 4.1 (L404-416) and `rb2b/allow-prev-3a.draft.tsv` (the `d|vec|semantics/scopes/ff5/0004` row). Both are under `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/`.
   - Evidence:
     - `prev_judge` looks up allow rows by exact text (`allow.get((step,key,a,b))`). `allow-check` (L1066-1073) checks only the row's form.
     - Design-2 4.1 gives the new vector answer only as "match, the expected value", and the 3a draft's new answer is a placeholder, `<the row of a matching vector, value 1>`.
     - If either is written as `match|…`, commit 2's step d (against 1a) or 3a's (against 2) stops, even though the move against $REF is now a NOTE.
   - Fix: before RB-5 writes these files, record the exact rows in the Close-phase or RB-5 brief (a session note; no v13 change needed). The texts come from $REF/d/engine-vectors.tsv's expected column; hex digits are uppercase, as ff5/0002 renders them:
     - ee0097/0001: `classified-divergence|error: SyntaxError` -> `match (divergence no longer holds)|value: f64:0x4000000000000000`
     - ee0111/0001 and ee0147/0001: `classified-divergence|error: SyntaxError` -> `match (divergence no longer holds)|value: str:"function"`
     - ff5/0004 (3a): `classified-divergence|value: f64:0x4000000000000000` -> `match (divergence no longer holds)|value: f64:0x3FF0000000000000`
     - The "[open]" step-b rows of design-2 4.1: key `b|unclassified|K|J000072|sloppy` (and J001979), `refused Broiler.JavaScript.Runtime.JSException:SyntaxError` -> `accepted -`.
   - Option: a by-hand check that each allow row's new answer is admitted against $REF by `admitted()`.

2. **nit: the (xxxvii) table's 12-04b row ("J000916 strict (c1/a), the 12-04b row alone") misstates what actually admits those moves.**
   - File: `v13/work/fix7-edit/xxxvii-table.tsv` row 3, and §3 of `v13-fix7-report.md`.
   - Evidence:
     - `admitted()` returns the first row that matches. In the real reading, `b1/c1/a/check-step.txt` admits all four 12-04b keys by the part-c-p-moves rows `admit-v13.tsv:2073/2076/2085/2088` (`glob:refused|*`), never by L2114/2117/2120/2123.
     - At step b, the partc-row rules are a union (spec 2.4, L488: "or"). So the 12-04b message pattern and its `rows:EE0162`-only limit are never the deciding row.
     - `xxxvii-check.py` tests `pair_ok` on one chosen row, not `admitted()` over the whole list, so it cannot show this.
   - The form itself is right; there is no mismatch. Fix: reword the table and report to say these rows are shadowed by the part-c-p-moves rows. If the session wants 12-04b item 2's narrowing to take effect, that is a spec or owner point outside fix 7.

3. **nit: self-test 6m generates `admit-merged.tsv` from the real lists but never compares it with the listed `admit-v13.tsv`.**
   - File: `v13/scripts/selftest-v13.sh` L1061-1064.
   - Evidence: only the probe-msgs count line is checked. Nothing proves the hashed table is the generator's output, which is fix 7's whole claim, beyond the fixer's own regeneration.
   - Fix: at the Close phase, compare the self-test's `$ROOT/admit-merged.tsv` with `v13/scripts/admit-v13.tsv` (expect identical, `95a4e21b`) and record it in the transcript. A future v13 change could add this as a 6m check.

I wrote only to `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/work/fix7-review-patterns/`: `vecrows.tsv`, `vecids.txt` and `mydiff-{a,b,c,c-35c,d}.txt`. I ran no v13 scripts and edited nothing else.

---

## Review 2 (records and scope lens)

**Fix 7 review, records and scope lens: no blocking findings, 5 should-fix, 4 nits**

**Checked and clean**
- **admit-v13.tsv:** I compared it with `pre-fix-7/scripts/admit-v13.tsv` cell by cell.
  - Both files are 2304 lines. Exactly 37 lines differ (L2138-2174), and only column 4 changes.
  - Every one is a `d\td|vec|` row going `glob:match|*` -> `glob:match (divergence no longer holds)|*`: 34 from part-e.tsv and 3 from `predeclared-addendum-2026-12-06.tsv` (53a).
  - No `glob:match|*` cell is left. `fix7-edit/admit-diff.txt` (f69fea08) reproduces byte for byte.
  - The new form matches `VectorRun.cs` at 783e5759 (the `DivergenceNoLongerHolds` suffix), and that file is unchanged at o1.
- **Scope of the diff against pre-fix-7:**
  - Four listed files changed: mk-admit-v13.py (constants, 2 call sites, 1 docstring line), admit-v13.tsv, selftest-v13.sh (3 header lines and section 25 only), README.md (1 line, L240).
  - Outside the list, spec-v13.md changed (L600-603 only). OWNER-QUESTIONS-v13.md is unchanged.
  - The pre-fix copies all match list 8c9058dd (`sha256sum -c` OK).
- **List and MANIFEST:**
  - The list is e93d85b0 (26 entries) and `-c` is OK. Against 8c9058dd only README, admit, mk-admit and selftest changed.
  - The MANIFEST is d3a03167 (44 paths) and `-c` is OK; it adds spec to those four changes. `work/list-8c9058dd.txt` is 8c9058dd.
- **112a text (0cd2f6f8):**
  - The quote is byte-exact with the records file L1003.
  - Every cited sum matches: 6f9cd11a, 8d08d4e4, e342a584, 1fe93f38, e5002470, 0cde59d3, c24cc5fc, c5885726.
  - The cited lines say what the text says they say: check-step L994/L318, predeclared L93-95/L201, facts L327, admit L2099 (the same in old and new), o1 SyntaxValidation.cs L343 and SyntaxMessages.cs L121, test262-paths.tsv:2066 = T041624.
  - It amends 8.1 a's P prediction only and follows the 109a form. It adds nothing beyond 112a; the cause is marked [inference].
- **Records untouched:**
  - `b1/c1/{a,b,c,c-35c,d}`: `hashes.txt -c` is OK and no file is newer than 17:20Z. `commit-id.txt` is bdf71c8a.
  - `$REF`: MANIFEST 93158930 `-c` OK, every step's `hashes.txt` OK, nothing newer than 2026-12-12 18:00 in ref or ref-verify.
  - The cont list (aea5179d, 131 entries) checks OK in full, which covers the hashed dated texts.
  - In both checkouts, no working file is newer than 17:37:57Z and neither index changed.
  - The only new file under `b1/notes/dated` is the 112a text.
- **Dry outputs:**
  - Each `check-step.diff` reproduces.
  - Every `rows.tsv`, `check-stops.tsv`, `.rc` and `rerun-rows.tsv` is byte-equal to the recorded one, except d's stops and rc.
  - At d, the 32 STOP lines become 32 NOTE lines with the same key, ref and now, by admit L2141-2174.
- **Section 25 fixtures:** refv25, nowv25, rows25 and stop25 equal the real lines (stop25 matches check-step.txt 3b0d8b71). They are embedded in the script, so moving b1/c1 aside will not break them.
- **Secrets:**
  - I ran a value scan (values not printed) over 53 new or changed files: 0 hits.
  - No model identifier or address is in a new file. The only email-like strings are pre-existing fixture lines in selftest-v13.sh.
  - The fix7-review-patterns folder at 18:21:59Z is another review lens's, not the fixer's.

**Findings**

1. **should-fix — V13CHECK gaps against ruling (xxxv).** File: `b1/notes/actions-v13.log`, `v13/work/fix7-edit/run-dry.sh`, `v13/work/fix7-harness/mk.sh`.
   - **Evidence:**
     - The `lib-v13.sh dep` call (DEPARTURE 18:18:12Z) had no V13CHECK of its own. The last lib check, at 18:17:44Z, served the CONFINE attempt.
     - `run-dry.sh` `cs()` makes 5 check-step calls through `lib clean-env` after one V13CHECK set (18:18:17Z), with no check inside `cs()`.
     - `mk.sh` makes all of section 25's check-step calls after one set (18:15:58Z).
     - Integrity is not affected: lib is e241fd1c and check-step 5b17a0b7 in every V13CHECK line from 18:14:22Z to 18:19:10Z, and both are in e93d85b0.
   - **Fix:** the session records these as a departure of fix 7, as (xxxiv) and (xxxv) did (no backdated DEPARTURE). Any later driver puts the two-line `v13c` form inside its per-call function.

2. **should-fix — (xxxvii) reread is logged only after the list was hashed.** File: `b1/notes/v13-fix7-actions.log` L8, L11, L13, L14.
   - **Evidence:** the lists were written at 18:14:22Z (30c2e7a3), 18:15:29Z (a67d0cb6) and 18:16:07Z (e93d85b0). The only (xxxvii) record is the XXXVII line at 18:17:11Z, with its V13CHECKs at 18:16:44Z and 18:16:53Z against e93d85b0. (xxxvii) says "before the list is hashed", and no line shows the on-paper reread before that.
   - **Fix:** a session reading records the order as a departure. The result was "no mismatch", so e93d85b0 would be unchanged and nothing needs re-hashing.

3. **should-fix — 112a text unlisted; 111a's move-aside still pending.** File: `b1/notes/dated/design-1-1c-amendment-2026-12-13-112a.md`, cont list.
   - **Evidence:** 0cd2f6f8 is not in the cont list (aea5179d, 131 entries). 112a requires "written and listed before any retake of step a". `b1/c1/{a,...,d}` are not moved (rightly, not fix 7's step).
   - **Fix:** the Close phase's cont batch lists the text at 0cd2f6f8 with the e93d85b0 self-test transcript, with HASHCHECK before and after. The retake stage then does 111a's move-aside, with file lists, under a DEPARTURE.

4. **should-fix — docs left stale under the new list.** File: `v13/spec-v13.md` L1398 (section 7 ends at item 24) and the N-table; `v13/scripts/README.md` L397 ("7 self-test items 1-24"), L261-267 (list history ends at fix 6 / b35620e6) and the fix-history paragraphs (L205 is the last, fix 6).
   - **Evidence:** e93d85b0 hashes a spec and README that describe 24 sections while `selftest-v13.sh` has section 25. Fix 6 updated the matching lines.
   - **Fix:** no self-test transcript exists for e93d85b0 yet. So either add these records-only lines now and re-list (new list and MANIFEST; pre-fix-7 stays), or have the session record a reading that accepts the gap until the next v13 change. Adding the lines now is better.

5. **should-fix — action log incomplete.** File: `b1/notes/v13-fix7-actions.log`.
   - **Evidence:**
     - No timed line for the pre-fix (xxxvii) table run (V13CHECK at 18:16:53Z).
     - The cont-check (V13CHECK at 18:19:10Z) appears only inside the END line.
     - The selftest re-edit after harness run 1 (mtime 18:15:53Z) and the harness ROOT removals are folded into the 18:16:07Z line.
     - The mk-admit EDIT is logged at 18:14:22Z, but the file's mtime is 18:11:05Z.
   - **Fix:** append lines marked "recorded late at <now>" naming each action and its time, not backdated.

6. **nit — the 112a text's "Written" time.** File: the 112a text, L3.
   - **Evidence:** it says "about 18:10Z"; the mtime is 18:08:06Z and the WROTE line says 18:08:24Z.
   - **Fix:** do not edit the text. Put the exact time in the cont batch's comment line.

7. **nit — report wording on the README and spec notes.** File: `v13-fix7-report.md` §4.
   - **Evidence:** the spec note is 4 lines (L600-603), not "one dated note line". The README note says "regenerated with this command", but the run was inside `clean-env -` (log L9).
   - **Fix:** correct the report's wording.

8. **nit — wrong old value for mk-admit.** File: `v13-fix7-report.md` L60.
   - **Evidence:** "14536 -> 0812..." gives the old file's byte size, not its sha.
   - **Fix:** the old sha256 is 2b9976c11411c3d590e49976d53417aa3013d7bf93174742c75584f585591453.

9. **nit — intermediate lists not kept.** File: `b1/notes/actions-v13.log` (V13CHECK lines against 30c2e7a3 and a67d0cb6).
   - **Evidence:** neither list text is kept, and neither is the selftest b3e2ac43 that harness run 1 used. Only the console output (`harness-dev1.out`) is kept.
   - **Fix:** say in the report that they are not kept and cannot be rebuilt. The script sums in the V13CHECK lines are the record.

I wrote no files; nothing was written under `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/work/fix7-review-records/`.
