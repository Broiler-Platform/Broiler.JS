# SJL-15.5 B-1 redo: v13 fix 7 (answers 111a and 112a; ruling (xxxvii)), fixer's report

Written 2026-12-13 (machine clock 18:07Z to 18:25Z) by the fixer. Nothing gated ran: no launch, run-step, wrap, build
or dotnet, and no push. The main checkouts were read only: `git show`, `cat-file`, `ls-tree`, `diff` and `grep` only.
`/home/user/broiler.js` stays at 18345e2b and `/home/user/js-sjl155` at 783e5759, both with porcelain 0. o1 b5e6096c is
still dangling and unchanged. `b1/c1` and `commit-id.txt` (bdf71c8a) are unchanged: every file's sha256 is the same
before and after, and each step's `hashes.txt -c` is OK. Nothing was moved aside. The action log is
`b1/notes/v13-fix7-actions.log`. Its V13CHECK and DEPARTURE lines are in `b1/notes/actions-v13.log`.

**New B1_LIST_SHA256 = `e93d85b0231d6d0c31013a07645abe4d017b421e3f89cc0d5f757578e9573f74`** (26 entries, -c OK). It
replaces 8c9058dd, which is kept as `v13/work/list-8c9058dd.txt`. The self-test has not been taken for it: the Close
phase takes it.

**[Close] Superseded at the close: B1_LIST_SHA256 = `424423fbed604c2e1a24c3040d85f17654c0d66e4bfb0082e644a3ae7df6d686`**
(26 entries; only README.md changed, for review 2's finding 4; MANIFEST `4dcf46da`). Self-test 713 passed, 0 failed.
e93d85b0 is kept as `v13/work/list-e93d85b0.txt`. See section 10, "Review and close". Corrections the close made in
sections 2 to 4 are marked **[Close]**; the fixer's text is kept unchanged as
`v13/work/fix7-close/v13-fix7-report.fixer.md` (c70dec3a).

Paths below are relative to `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/` unless absolute.

## 1. The 112a dated text

- **Path:** `b1/notes/dated/design-1-1c-amendment-2026-12-13-112a.md`, sha256
  `0cd2f6f8c64c23e1f9a9d9cc790203629a3ee35d8b6e544cc4cf75a6676c66f2`, 73 lines.
- **Builder:** `v13/work/fix7-edit/mk-dated-112a.py`. It quotes 112a byte for byte from the records file's L1003, asserts
  it, and refuses to overwrite an existing file.
- **Form:** that of the 109a amendment (8d08d4e4): Written, Seen before writing, Whose decision (the quote), not-edited
  clause, then §1 the move, §2 8.1 row a amended, §3 what it does not do.
- **What it adds:** the one P refused->refused message move to 8.1 a's P prediction, as an omission of the design's
  text: `a|P|T041624|module`, `Identifier 'f' has already been declared` -> `Duplicate export name 'f'`, first diagnostic
  EE0168 -> EE0170. Nothing else changes, and it admits nothing new: the class-M row `admit-v13.tsv` L2099 is unchanged.
- **Citations, each checked:**
  - `rb2a/work/merged/cut__a0__list__predeclared.md` (0cde59d3) L93-95 and L201;
  - `rb2a/facts-1-2.md` (c24cc5fc) L327 (MR1);
  - `b1/c1/a/check-step.txt` (e342a584) L994 and its K twin L318;
  - `b1/c1/readings/b-reading.txt` (e5002470) L26 and L39 (P message M 1);
  - at o1, `SyntaxValidation.cs` L343 and `SyntaxMessages.cs` L121, by `git show`;
  - T041624 = `test/language/module-code/early-dup-export-decl.js`, from `git grep` at 18345e2b,
    `docs/evidence/sjl-14-001/corrections/test262-paths.tsv:2066`.
- **Not yet in the cont list.** 112a says "written and listed before any retake of step a", so this is a batch for the
  session or the Close phase.
- **Written-time slip:** its "Written" line says "about 18:10Z"; the file's mtime is 18:08:06Z.

## 2. The vector pattern (111a)

**The form, confirmed against the code at 783e5759** (`git show`):
- `Broiler.ECMAScript/Broiler.ECMAScript.Conformance/VectorRun.cs` `Report` (L174-181) writes
  `Name(verdict)`, which is `match` (L192-198). It then appends `" (divergence no longer holds)"` when
  `DivergenceNoLongerHolds` holds (L56-57): the verdict is Match and the vector has a `divergence.<engine>` field.
- The report is written by `Broiler.JS/Broiler.JavaScript.Vectors.Tests/EngineRunTests.cs` L271-280, to
  `BROILER_VECTORS_REPORT`.
- Neither file changes at o1: `git diff 783e5759 b5e6096c` gives 0 lines for both.

**What check-step compares** (`check-step-v13.py`):
- `vectors_rows` (L307) gives the answer `<verdict>|<rendered>`.
- `admitted()` -> `pair_ok` -> `cell_ok` (L538-571) uses `fnmatchcase` on the escaped answer.
- So the exact pattern is `glob:match (divergence no longer holds)|*`. Parentheses are literal in fnmatch.

**Real rows:**
- `b1/c1/d/rows.tsv` has 282 `d|vec` rows in that form and `$REF/d/rows.tsv` has 250. Their headers read
  `# divergence no longer holds: 282` and 250.
- All 37 listed vectors read `classified-divergence` at `$REF`, so each carries a divergence field and a move to match
  always takes the suffix. This includes the three D42 vectors.

**The change** (`v13/scripts/mk-admit-v13.py`, 2b9976c11411c3d590e49976d53417aa3013d7bf93174742c75584f585591453 (14536 bytes) -> 0812270162979e25fa82c53fa5e3be7f4fc2277268673c0fb525a327c61472e2; **[Close]** the fixer's text gave the old file's byte size, 14536, in place of its sha256):
- New constants `VEC_REF`/`VEC_NOW` with their reason (L64-70).
- These are used at the 12-06 rows (L196) and the part-e.tsv rows (L199), which before wrote `glob:match|*`.
- One docstring line (L32).

**Regeneration:**
- README step 1's command, run in `lib-v13.sh clean-env -` after the ruling (xxxv) V13CHECK against the intermediate
  list 30c2e7a3: `python3 -I mk-admit-v13.py --repo /home/user/broiler.js --commit 18345e2b1dfc08a4d6ed91c8bd1c130a15fc783d --out <scripts>/admit-v13.tsv`.
- rc 0, 2292 admissions.
- `admit-v13.tsv` 3482051543ec183483fd93a220500ff32d48b275d466aa6cf8f2af0f7c949196 ->
  **95a4e21be90c164111881099bc38d598fcb5340508d55f596ec408ca20c2f4c2**.

**Diff to the old file** (`v13/work/fix7-edit/admit-diff.txt`, f69fea08):
- Exactly 37 lines, L2138-2174, both files 2304 lines.
- Field by field, only column 4 differs, on 37 `d|vec` rows, `glob:match|*` -> `glob:match (divergence no longer
  holds)|*`. Nothing else differs; the source column and header are unchanged.
- For example:

```
< d	d|vec|semantics/arguments/ee0130/0005	glob:classified-divergence|*	glob:match|*	part-e.tsv:5 (predeclared.md 5)
> d	d|vec|semantics/arguments/ee0130/0005	glob:classified-divergence|*	glob:match (divergence no longer holds)|*	part-e.tsv:5 (predeclared.md 5)
```

(L2138-2140 are 12-06's three rows, `(53a)`; L2141-2174 are part-e.tsv's 34.)

**Pre-fix copies:** `v13/work/pre-fix-7/` holds scripts/ (26), spec-v13.md, OWNER-QUESTIONS-v13.md, MANIFEST.sha256 and
scripts-sha256-v13.txt, each equal to 8c9058dd's sums.

## 3. Ruling (xxxvii): every pattern family mk-admit-v13.py writes, against the real report forms

**The writers:**
- step a/b: the parse-corpus tool `docs/evidence/sjl-12-001/tools/parse-corpus` (`Entries.cs` accepted/refused/crashed
  with type and message; `Program.cs` `DumpOne` L205-237: refused `-|-|-`, `absent|-`, `prepared|<h>`);
- part C: `classify_c.py` at 18345e2b (6477d52f) L279-336;
- step d: `VectorRun.cs`, and the bundle probes' `run_probes.sh` with `prelude.js` (`show`/`q`: strings quoted, numbers
  bare, `THROWS [(template) ]<Name>: <message>`).

**None of them changes at o1:** o1's 18 paths (`git diff --name-only 783e5759 b5e6096c`) include no writer, and
classify_c is read at 18345e2b.

**The cross-check.** The reading was done on paper and cross-checked mechanically by `v13/work/fix7-edit/xxxvii-check.py`
(d960afc5). It imports check-step's own `load_admit`, `pair_ok`, `partc_limits` and `partc_spec_ok` from the listed file,
after a V13CHECK. Its outputs:
- `xxxvii-table.tsv` (686fd53e): the new list;
- `xxxvii-table-prefix.tsv` (f6e197a7): the pre-fix list, with the same examples.

| family (rows) | pattern (ref -> answer) | real form | real example (ref -> now) | match |
|---|---|---|---|---|
| a P accepted->refused, part-c-p-moves (698) | `glob:accepted\|*` -> `glob:refused\|*` | `outcome\|type\|message` | `a\|P\|J000916\|strict` `accepted\|-\|-` -> `refused\|...FastParseException\|'super' keyword unexpected here` (ref/a, c1/a) | yes |
| b dump accepted->refused, part-c-p-moves (698) | same | `parse\|psha\|pass\|passsha` | `b\|dump\|J000916\|strict` `accepted\|2571..\|prepared\|2571..` -> `refused\|-\|-\|-` | yes |
| a P 12-04b with type and message (4) | `glob:accepted\|*` -> `glob:refused\|Broiler.JavaScript.Ast.Misc.FastParseException\|*'super' keyword unexpected here*` | as above | J000916 strict (c1/a); **[Close]** pair_ok on the 12-04b row alone: in the real reading `admitted()` takes the first matching row, the part-c-p-moves rows (`glob:refused\|*`, admit L2073/2076/2085/2088), so the 12-04b rows (L2114/2117/2120/2123) are shadowed and never the deciding row; at step b part C's rows are a union (spec 2.4 L488 "or") | yes (form); shadowed |
| b dump 12-04b (4) | as part-c-p-moves | as above | J000916 strict | yes |
| a P/K refused =M (3+3) | `glob:refused\|*` -> `=M` | same type, other message | `a\|P\|T041624\|module`; `a\|K\|J000916\|strict` | yes |
| a K accepted->refused (3) | `glob:accepted\|*` -> `glob:refused\|*` | as above | `a\|K\|J000011\|strict` | yes |
| a K crashed->refused (3) | `glob:crashed\|*` -> `glob:refused\|*` | `crashed\|<type>\|<msg>` | ref real (`crashed\|...JSException:ReferenceError\|import.meta ...`); now in code form | yes |
| a K refused->accepted, 12-05 (2) | `glob:refused\|*` -> `glob:accepted\|*` | as above | ref real (`Duplicate parameter name ...`); now `accepted\|-\|-` | yes |
| b unclassified K, 12-05 (2) | `glob:refused*` -> `glob:accepted*` | classify_c `' '.join(x[:2])` | code form `refused Broiler...SyntaxError` -> `accepted -` | yes |
| b dump =PASSABSENT, 41c (1) | `glob:accepted\|*\|prepared\|*` -> `=PASSABSENT` | DumpOne `absent`,`-` | ref real; now in code form | yes |
| d vec part-e.tsv (34) | `glob:classified-divergence\|*` -> **`glob:match (divergence no longer holds)\|*`** | `<verdict>\|<rendered>` | `ee0130/0005` `classified-divergence\|value: undefined` -> `match (divergence no longer holds)\|error: SyntaxError` | **yes (was NO)** |
| d vec 12-06, 53a (3) | same | same | ee0097 ref real; now in code form (commit 2) | **yes (was NO)** |
| d probe THROWS (template) SyntaxError*, probes.tsv (83) | `*` -> `glob:THROWS (template) SyntaxError*` | prelude `tt` | a c1/d timing probe `object` -> `THROWS (template) SyntaxError: 'super' keyword unexpected here` | yes |
| d probe THROWS SyntaxError*, probes.tsv (1) | `*` -> `glob:THROWS SyntaxError*` | same | V046 `undefined` -> `THROWS SyntaxError: Identifier 'x' ...` | yes |
| d probe exact, probes.tsv (5) | `*` -> `exact:"2,1"`, `exact:1`, `exact:"f"`/`"a"`/`"x"` | strings quoted, numbers bare | ref real `"2,2"`, `2`, `""`; now the spec's answer in that form (commit 3) | yes |
| d probe =MSG, probe-msgs.tsv (39) | `glob:THROWS*` -> `=MSG` | `THROWS <Name>: <msg>` | V047 (c1/d) | yes |
| partc-row P rows: (698 + 4) | `accepted->refused`, `rows:` | differences.tsv `base after ... class basis` | `P\|T030387\|strict` E row EE0162; J000916 (c1/b classify-ref) | yes |
| partc-row K C1/T (1) and crashed C1 (1) | `C1:...;T:*`, `C1:<another-error rows>` | same | `K\|T047157` C1 EE0138, `K\|J000011` T (classify-ref-k); crashed in code form | yes |
| partc-row raw/json none (2) | `*` -> `none` | key `entry\|id\|variant` | 0 raw/json lines in both real files | yes |

**Families mk-admit writes none of:**
- snippets: 94a compares by sha256, and any move stops;
- step c and closure-suite tests: 93a's list is a separate dated file, and its `glob:*'super' keyword unexpected here*`
  matched the real trx at c1-c (NOTE `stepc-admit-2026-12-11.tsv:10`);
- step e;
- B-1 probes (99a manifest).

**Result:**
- The only mismatches are the two vector families, both now fixed. Under the pre-fix list the same examples give exactly
  those 2 NO and 25 yes.
- No other mismatch was found, so there is no owner question from (xxxvii). NEXT_Q stays Q-155-70.

## 4. The new v13 list and MANIFEST

- **Built by** `v13/work/fix7-edit/mk-list.sh` (437acec3), fix 6's builder pointed at pre-fix-7.
- **List:** `v13/scripts-sha256-v13.txt` e93d85b0..., the same 26 paths as 8c9058dd, with 4 sums changed:

| file | sha256 |
|---|---|
| `v13/scripts/mk-admit-v13.py` | `0812270162979e25fa82c53fa5e3be7f4fc2277268673c0fb525a327c61472e2` |
| `v13/scripts/admit-v13.tsv` | `95a4e21be90c164111881099bc38d598fcb5340508d55f596ec408ca20c2f4c2` |
| `v13/scripts/selftest-v13.sh` | `88f1caeca3b8d2c1bec94c7d8b6bdc6ffc5b4fb62a11121fd33999c2258f5dd8` |
| `v13/scripts/README.md` | `a4a47f6516c140e88554839b15c1e7acba53de2aa4386d702835c6b069fe430b` |
| `v13/scripts-sha256-v13.txt` (B1_LIST_SHA256) | `e93d85b0231d6d0c31013a07645abe4d017b421e3f89cc0d5f757578e9573f74` |
| `v13/MANIFEST.sha256` (44 paths, -c OK; 5 sums changed: the four and spec) | `d3a03167c03bfe323dd937c743d6278840c176eb77eeab81f86d0d6084ee1503` |
| `v13/spec-v13.md` | `bb5d3aa9149fded1f1cdd6cce1783412ae4f5695cde8eabbe1f3c7d0a915d0d3` |
| `v13/work/list-8c9058dd.txt` (old list) | `8c9058ddcbef490a57ff367387e7a5033ca0a3f4ac942888e09483e8d1d5f51c` |

- **Intermediate lists of this round** (not the round's list; V13CHECK lines against them are in actions-v13.log):
  - 30c2e7a3: mk-admit and the self-test edited, before regeneration;
  - a67d0cb6: before the harness fix of section 25.
  - **[Close]** Neither list's text is kept, nor the selftest b3e2ac43 that harness run 1 used; they cannot be rebuilt.
    The record is the script sums in their V13CHECK lines (actions-v13.log, 18:14:22Z and 18:15:29Z) and harness run 1's
    console `harness-dev1.out`.
- **README and spec:** one dated note each, where they describe the changed generator rows:
  - README L240, under step 1 "Admission table" (one line);
  - spec 2.6 item 1, L600-603 (**[Close]** four lines, not one).
  - Nothing else in either. **[Close]** README L240 said "regenerated with this command"; the run was inside
    `bash lib-v13.sh clean-env -`, and the close's README edit says so.
- **Checks:** `bash -n` on every .sh and `py_compile` on copies of every .py are clean.

## 5. Self-test section 25 (not run whole here)

`selftest-v13.sh` L1795-2034 has 24 checks, plus three header comment lines. Builder:
`v13/work/fix7-edit/edit-selftest.py` (aee324b9) from `sec25.sh.in` (e3d28936).

**Fixtures** (`REFV25`, `NOWV25`, `ROWS25`, `STOP25`), each held to its sum in the script:

| fixture | what it is | sha256 |
|---|---|---|
| `refv25.tsv` | `$REF/d/engine-vectors.tsv`'s 32 lines | b776f1cf |
| `nowv25.tsv` | b1/c1/d's 32 lines | 2c5f2b2a |
| `rows25.tsv` | their 64 real rows.tsv lines | 69df90f4 |
| `stop25.txt` | the 32 STOP lines of `b1/c1/d/check-step.txt` | 16319d5f |

**The cases:**
- **25b:** the fixture's own rows equal the real rows.tsv lines.
- **25c:** the real list holds 37 `d|vec` rows in the new form and none in the old. The same list with only those
  cells set back gives rc 10 and exactly the 32 real STOP lines, byte for byte.
- **25d:** the real `admit-v13.tsv` gives rc 0, `stop=0 note=32`. Each NOTE is by its part-e.tsv row and carries the
  report form. An unmoved normative plain `match` gives no line.
- **25e, the control:** a vector moving classified-divergence -> plain `match|value: 2` under a fixture row in the
  plain `glob:match|*` form is a NOTE, as before: `stop=0 note=33`.
- **25f:** rows the new pattern does not match still STOP under the real list:
  - classified-divergence -> another error (`classified-divergence|error: TypeError`);
  - classified-divergence -> `difference|value: 1`;
  - a plain `match|error: SyntaxError` for a part-E vector.
  - Result: `stop=3 note=29`.

**Fixer's check only:** section 25 alone, from the real script text, with the helpers restated
(`v13/work/fix7-harness/mk.sh` fe7f84d3), in a ROOT under `v13/selftest` that was removed afterwards.
- Run 1 under a67d0cb6: 23/1 (`harness-dev1.out` 20d99854). 25d's form check assumed every reference answer was
  `value: undefined`, and a stray `37` was printed. Both were fixed.
- Run 2 under e93d85b0: **24 passed, 0 failed** (`harness.out` 8337edb7).

The whole self-test is the Close phase's.

## 6. Dry readings (records, not checks)

**Where they ran (recorded departure):**
- check-step's `confine()` refused `--dir v13/work/fix7-dry/a` (CONFINE-REFUSED, rc 2, nothing written). It confines
  writes to `$S/b1`, `$REF`, `$REF-verify` and `$V13/selftest`.
- A DEPARTURE was written at the time (2026-12-13T18:18:12Z, `lib-v13.sh dep`). The readings ran on copies of each
  step's inputs in `v13/selftest/fix7-dry-run/<step>/`, the confinement root fix 5's demo used. Their outputs were moved
  to `v13/work/fix7-dry/<step>/` and the copy folder was removed.
- Alternative not taken: not running them.

**How they ran:**
- Driver: `v13/work/fix7-edit/run-dry.sh` (a49c605f); console `run-dry.out` (19156888).
- run-step's `check()` arguments with each step's `env.txt` values:
  - `--norm` tree `$BUILD/c1-<step>`;
  - `--ref`/`--prev $REF/<step>` and `--prev-is-ref` (A3_PREV=ref);
  - no allow file;
  - 93a's list at c and c-35c, and 105a's list at d;
  - `--classify-ref/-k` at b;
  - at c-35c, `--rerun-keys-only --overlay-base` the dry c.
- The new admit file, in `clean-env -`, after V13CHECK of lib-v13.sh, check-step-v13.py and admit-v13.tsv against
  e93d85b0.
- No B1_*/A3_* variable was needed: check-step reads only arguments.

| step | recorded | dry (new list) | rows.tsv, check-stops.tsv, rc | check-step.txt diff (`v13/work/fix7-dry/<step>/check-step.diff`) |
|---|---|---|---|---|
| a | stop=0 note=1372 rc 0 | the same | identical | head `dir=` and `admit=` only |
| b | stop=0 note=698 rc 0 | the same | identical | head only |
| c | stop=1 note=1 rc 10 | the same | identical | head only; the recorded file's extra `STEPC fail-then-pass ...` line is appended by run-step, not check-step |
| c-35c | stop=0 rc 0 | the same | identical (rerun-rows.tsv too) | head only (also the overlay path) |
| d | stop=32 note=113 rc 10 | **stop=0 note=145 rc 0** | rows.tsv identical; check-stops.tsv 32 lines -> empty; rc 10 -> 0 | head, SUMMARY, and L119-150: the 32 `STOP ... (not in the list)` lines -> `NOTE` with the same key, ref and now, each `(admit-v13.tsv:2141-2174: part-e.tsv:<n> (predeclared.md 5))`; nothing else |

An example at L119:

```
< STOP d d|vec|semantics/arguments/ee0130/0005 ref=classified-divergence|value: undefined now=match (divergence no longer holds)|error: SyntaxError (not in the list)
> NOTE d d|vec|semantics/arguments/ee0130/0005 ref=classified-divergence|value: undefined now=match (divergence no longer holds)|error: SyntaxError (admit-v13.tsv:2141: part-e.tsv:5 (predeclared.md 5))
```

**Sums of the dry outputs:**

| step | check-step.txt | rows.tsv | check-step.diff |
|---|---|---|---|
| a | 81d4c2e4 | 81672020 | bd42198b |
| b | 5f38ba1a | 11ca1730 | e3463fde |
| c | df76f710 | 5b118acc | fdaf3323 |
| c-35c | 924b6ece | a9ce3026 | 2fd69ebf |
| d | ee75e436 | 2495338a | ced529cc |

## 7. Owner question drafts

None. Ruling (xxxvii) found no further mismatch; NEXT_Q stays **Q-155-70**.

## 8. For the session (not owner points)

1. **Cont batch.** The cont list is unchanged at `aea5179dbec0fcab2b22b03e3b4d00432ba6769a4fb8d10441e338ce8a6c9fdd`
   (131 entries; `cont-check` rc 0). No batch was made. The Close phase lists:
   - the 112a dated text (before any retake of step a, per 112a);
   - the new self-test transcript for e93d85b0.
2. **Departure.** The dry-reading location departure (§6, 18:18:12Z) is for the session to accept or not.
3. **Not updated (the brief limited README and spec to the generator rows):**
   - spec section 7's item list and README's "7 self-test items 1-24" table row do not name section 25;
   - README's per-fix history paragraphs and step 5's list history do not name fix 7.
   - The Close phase may want them.
4. **mk-admit's environment.** mk-admit ran as README step 1's command inside `lib-v13.sh clean-env -` (cleared
   environment), not bare.
5. **Pre-existing placeholder.** `selftest-v13.sh` still holds a pre-existing placeholder-address hygiene fixture line (**[Close]** the address itself is no longer quoted here, so this report passes the backup's address pattern)
   (L1009, unchanged from 8c9058dd). No file this round wrote has a model identifier or an address.

## 9. Every other file of this round, with sha256

| file | sha256 |
|---|---|
| `v13/work/fix7-edit/mk-dated-112a.py` | ce2fba982c96eeb35cf98f93b1b10e66c43dfb87942ebcb0442649788b48ee45 |
| `v13/work/fix7-edit/edit-selftest.py` | aee324b96554ef2a47db8d9cfdf686a914bc670002293a8800b44f620f626298 |
| `v13/work/fix7-edit/sec25.sh.in` | e3d289369da351a34bcd64166aa139eec01872b557e94c537782842f01eb1619 |
| `v13/work/fix7-edit/{refv25,nowv25,rows25}.tsv`, `stop25.txt` | b776f1cf..., 2c5f2b2a..., 69df90f4..., 16319d5f... |
| `v13/work/fix7-edit/ids32.txt` | 8e999f9a7364580cf375770087cc87e0f58812e51a2bd20d10868df0be5d49a7 |
| `v13/work/fix7-edit/mk-list.sh` | 437acec372d647eb14305727f3762331eeb85611c7e038d4538ee3bb9f1977e6 |
| `v13/work/fix7-edit/admit-diff.txt` | f69fea082f5937d49ab39f8309400f7f0f1a4733425447e5ebefd3e31e68737d |
| `v13/work/fix7-edit/xxxvii-check.py` | d960afc55b8ed80edfe916fa628ba53e96622a46b35930348e1eb968c91668de |
| `v13/work/fix7-edit/xxxvii-table.tsv` | 686fd53e4b8e7f7264ce8e19b0aeef3cc97b97d6b50fb42815fb012598729c0a |
| `v13/work/fix7-edit/xxxvii-table-prefix.tsv` | f6e197a7418661d468067e16d252a3581ef70986eaf39b9ba83d4c4ee5916e63 |
| `v13/work/fix7-edit/run-dry.sh` | a49c605f8f514d0a18aa6e6c983ac02eccfb88a04607ab585fbd44e149cce743 |
| `v13/work/fix7-edit/run-dry.out` | 191568887b910532d983a970014c1a2296e14e9868729cb08eed3547e0fc0e5f |
| `v13/work/fix7-harness/mk.sh` | fe7f84d3eb573b5a76f3ed12a01ad9988a54b88b86dd4837898fac27647caec4 |
| `v13/work/fix7-harness/harness.out` | 8337edb7ca7af4b189e1f8312f2710c16ebf5247d4c14d1a93afb8abb06a59de |
| `v13/work/fix7-harness/harness-dev1.out` | 20d99854b1652b3642b3e681c173cdca71634f617c374f1300d8a4c472e927b4 |

**Machine state at the end:**
- `gated.txt` reads `none 2026-12-13T16:56:46Z`.
- There is no dotnet, run-step, launch, wrap or run-v13 process.
- `v13/selftest` holds no fix7 folder.
- Nothing was pushed.

## 10. Review and close

Written 2026-12-13 (machine clock 18:31Z to about 18:45Z) by the closer. The closer read the two reviews (kept verbatim
as `b1/notes/v13-fix7-reviews.md`), fixed every finding within fix 7's scope, and answered the nits. Each action has a
UTC line in `b1/notes/v13-fix7-actions.log` (from 18:31:31Z). The V13CHECK, HASHCHECK and DEPARTURE lines are in
`b1/notes/actions-v13.log`.

**Nothing gated ran.** There was no launch-v13, run-step, wrap, build or dotnet by hand. The self-test's own fake-mode
calls of launch-v13.sh and run-v13.sh are README step 6's procedure (reading (xix)). Before and after: `gated.txt` read
`none 2026-12-13T16:56:46Z`; running-stages read `none 2026-12-13T17:01:04Z`; no logs-v13 file was newer than
`gated.txt`; there was no dotnet, MSBuild, VBCSCompiler, run_test262 or v13 process; the real `gate.lock` was free.
Both checkouts stayed at 18345e2b and 783e5759 with porcelain 0. Nothing was pushed. `b1/c1` was not moved or written:
all 290 files had the same sum before and after, each `hashes.txt -c` was OK, and `commit-id.txt` is bdf71c8a.

### 10.1 Result

- **Final B1_LIST_SHA256 = `424423fbed604c2e1a24c3040d85f17654c0d66e4bfb0082e644a3ae7df6d686`** (26 entries, -c OK).
  - It has the same 26 paths as e93d85b0, and only README.md changed (f45f05b6).
  - MANIFEST is `4dcf46da78a681957a3a45c6b319405aa066686af62141823ebd070f80aca65c` (44 paths, -c OK). README and spec
    changed against d3a03167.
  - e93d85b0 is kept as `v13/work/list-e93d85b0.txt`, and its files are kept under `v13/work/pre-fix-7c/` (-c OK).
- **Self-test (README step 6):** `B1_LIST_SHA256=424423fb... bash v13/scripts/selftest-v13.sh` gave **rc 0, 713 passed,
  0 failed** (18:35:25Z to 18:37:04Z).
  - It ran after the two-line V13CHECK of lib-v13.sh with config-v13.sh and with selftest-v13.sh.
  - Section 25 gave 24 PASS, including the new case.
  - The SELFTEST-LIST start and end lines both read `424423fb... 26 OK`.
  - In planted.log every call reads `absent`, and the three controls read `present`.
  - The transcript is `v13/selftest/selftest-v13-424423fb-close.out` (`4cd638483658f4a2505d845bf4660c3725698698ecee20223fa8c5681f6bb755`,
    745 lines). It is byte-identical to the console and to the run copy (`v13/selftest/run-20261213T183525Z-5117`, kept).
  - The listed `v13/selftest/selftest-v13.out` was restored to 8e162b49.
- **Dry readings redone under 424423fb** (the fixer's item 6, because the list changed again):
  - Driver `v13/work/fix7-close/run-dry-r2.sh` (b5bd9369). It is the fixer's driver with the two-line V13CHECK, and
    admit-v13.tsv's, inside its per-call function.
  - Outputs are in `v13/work/fix7-dry-r2/<step>/`. They ran on copies under `v13/selftest/fix7-dry-run-r2/`, which
    was removed afterwards, under a DEPARTURE written at the time (18:33:49Z).
  - The results are the same as the fixer's: a 0/1372, b 0/698, c stop=1 rc 10, c-35c 0, d **stop=0 note=145 rc 0**.
    Every rc, check-stops, rows and rerun-rows file is byte-equal to the fixer's, and check-step.txt differs only in the
    folder path in its head.
- **Generator check (review 1, nit 3):** README step 1's command was rerun by hand in `clean-env -`, after V13CHECK, to
  a confined scratch path. Its output is **byte-identical to the listed admit-v13.tsv (95a4e21b)**. It is kept as
  `v13/work/fix7-close/admit-regen.tsv`.
- **Secret-value scan:** names only, values held in memory, nothing printed. `v13/work/fix7-close/scan-files.py` uses
  fix 3's scanner's logic (8a93c595) over a file list. It covered 2231 files: every file under the scratchpad newer
  than 18:06Z, and every file of `pre-fix-7`, `pre-fix-7c`, `fix7-edit`, `fix7-harness`, `fix7-dry`, `fix7-dry-r2`,
  `fix7-close` and `fix7-review-patterns`. 14 names were scanned and **there were no hits**. This report and the cont
  list were scanned again after their final writes (see the action log's SCAN lines).
  - config's `MODEL_RE` and `EMAIL_RE` give 0 hits, and the trailers give 0 lines, in the transcript and in every file
    the close wrote.
- **Cont batch:** one batch of 14 entries, listed in 10.6. The cont list's sum and entry count after the batch are in
  the action log's CONT line; this report is itself in the batch, so it cannot carry them.

### 10.2 Findings and outcomes

| # | Finding (severity) | Outcome |
|---|---|---|
| R1-1 | Allow-file rows for vector moves at commits 2 and 3a will need the report's form; design-2 4.1 says only "match, the expected value" and the 3a draft has a placeholder (should-fix) | **Fixed as a session note** (no v13 change; the designs and drafts are not edited). The exact rows are in 10.4. Each was checked by hand with check-step's own `admitted()` against the listed admit-v13.tsv (`v13/work/fix7-close/allow-rows-check.py` 673cfff0, output `allow-rows-check.tsv` 990a6da9). All 8 rows are admitted, each d and a reference answer equals `$REF`'s rows.tsv text, and the controls (the pre-fix plain `match\|…`, a `difference`) are NOT ADMITTED. The step-a K rows of design-2 4.1 were added to the check. The RB-5 brief must copy these texts. |
| R1-2 | (xxxvii) table's 12-04b row misstates what admits those moves: the rows are shadowed by the part-c-p-moves rows (nit) | **Reworded** in section 3's table (**[Close]** mark). `xxxvii-table.tsv` is the generator's output and is kept as written; this report's wording supersedes its description column. **Not an owner point:** 12-04b item 2 (answer 48a) admits the four variants *beside* the list with row EE0162 ("Answer 48a admits them to the list; it changes no class of the rule"). It does not narrow line 705/709's candidates, so the union of spec 2.4 L488 is what 48a's text reads. No question is drafted. |
| R1-3 | Self-test 6m never compares its generated table with the listed one (nit) | **Answered at the close.** The generator was rerun by hand and is byte-identical to the listed 95a4e21b (10.1). The self-test is not changed: 6m runs only with `--read-merged-lists`, which README step 6 does not pass, so a 6m check there would not run in the listed procedure. A 6m comparison is left for a later v13 change. |
| R2-1 | V13CHECK gaps against ruling (xxxv): the `dep` call had no check of its own; `run-dry.sh` and `mk.sh` checked once for several calls (should-fix) | **For the session** to record as a departure of fix 7, as (xxxiv) and (xxxv) did. Integrity is not affected: lib e241fd1c and check-step 5b17a0b7 in every line. No backdated DEPARTURE was written. **The close's own driver** `run-dry-r2.sh` runs the two-line form (plus admit-v13.tsv's) inside `cs()` before each call: 15 lines, 18:33:49Z to 18:33:53Z. Every other by-hand call of the close was preceded by its own pair. |
| R2-2 | The (xxxvii) reread is logged only after the list was hashed (should-fix) | **For the session** to record as an order departure. Confirmed from mtimes: the list e93d85b0 was written at 18:15:58Z, and `xxxvii-table.tsv` at 18:16:45Z and `-prefix.tsv` at 18:16:54Z. The result was "no mismatch", so no list text depended on it. The close's list 424423fb comes after the reread. Late lines were added to the action log (R2-5). |
| R2-3 | 112a text unlisted; 111a's move-aside still pending (should-fix) | **Fixed:** the close's cont batch lists the 112a text at 0cd2f6f8, with the 424423fb transcript, under a cont-check before and after and HASHCHECK of every entry. The move-aside of `b1/c1/{a,b,c,c-35c,d}` with file lists under a DEPARTURE is the retake stage's (111a), and is not done here. |
| R2-4 | Docs stale under the new list: spec 7 ends at item 24, no N row; README "items 1-24", list history and fix-history end at fix 6 (should-fix) | **Fixed, so the list changed again.** README got a fix-7 paragraph, step 5's list history, the "items 1-25" row naming section 25, and L240's clean-env wording. spec got a fix-7 header paragraph, section 7 item 25 and N-35. Nothing else changed. Pre-fix copies are in `pre-fix-7c/`. The fixer's items 4 (list, MANIFEST) and 6 (dry readings) were redone. |
| R2-5 | Action log incomplete (should-fix) | **Fixed:** five `RECORDED-LATE at 2026-12-13T18:32:01Z` lines were appended, from mtimes and actions-v13.log, not backdated. They cover the mk-admit write time (18:11:05Z), the fixtures and builders, the selftest re-edit (18:15:53Z) and list/harness times, the harness ROOT removals (times not recorded), the pre-fix (xxxvii) run (18:16:53Z/18:16:54Z), and the fixer's cont-check (18:19:10Z). |
| R2-6 | The 112a text's "Written" time says "about 18:10Z" (nit) | **Not edited**, as the reviewer advised. The text keeps 0cd2f6f8, which both reviews verified. The exact time (mtime 18:08:06Z, WROTE line 18:08:24Z) is in the cont batch's comment line. |
| R2-7 | Report wording: spec note is 4 lines; README says "regenerated with this command" though the run was in `clean-env -` (nit) | **Corrected** in section 4 (**[Close]**). README L240 now names `clean-env -`. |
| R2-8 | Wrong old value for mk-admit (byte size, not sha) (nit) | **Corrected** in section 2: 2b9976c11411c3d590e49976d53417aa3013d7bf93174742c75584f585591453 (verified on `pre-fix-7/scripts/mk-admit-v13.py`). |
| R2-9 | Intermediate lists not kept (nit) | **Stated** in section 4 (**[Close]**): 30c2e7a3, a67d0cb6 and selftest b3e2ac43 are not kept and cannot be rebuilt. The record is their V13CHECK sums and `harness-dev1.out`. |

### 10.3 For the session (not owner points)

1. **Two DEPARTUREs to accept or not.** The fixer's dry-reading location (18:18:12Z) and the close's redo (18:33:49Z),
   for the same reason: check-step confines `--dir`, and `b1/c1` is records.
2. **R2-1 and R2-2** are departures of the fixer's round, recorded here; no DEPARTURE line was backdated.
3. **Stray files at the scratchpad root**, written during this round by the fixer or the review lenses, not by the close:
   `admvec.txt`, `c1-before.sha`, `q112a.txt`, `stopkeys.txt`. They are in the scan (no hits). They were left in place
   because the close did not write them.
4. **Pre-existing, not changed:** `selftest-v13.sh`'s header comment still says "items 1-18". It is the script's own
   text, and changing it would only change a listed file's sum.
5. **For the retake (111a, (xxxvi)):** the move-aside of `b1/c1/{a,b,c,c-35c,d}` under a DEPARTURE with file lists,
   then `c1r-<step>` launches under 424423fb. The 112a text is now listed, as 112a requires before step a. The listed
   `admit-v13.tsv` is unchanged since the fixer (95a4e21b).
6. **Found by the close's pattern count:** section 8 item 5 of the fixer's text quoted the self-test's placeholder
   address, which config's `EMAIL_RE` matches (1 line). It was reworded (**[Close]**) before the report was listed, so
   the listed report has 0 hits. It is a placeholder, not a user's address.

### 10.4 Exact allow-file rows for RB-5 (review 1, finding 1; a session note, not a v13 change)

Each row is checked by `allow-rows-check.tsv`. Each new answer is admitted against `$REF` by the listed admit-v13.tsv,
at the line shown. "Previous" is copied at RB-5 from the previous commit's `rows.tsv` (design 8.4): the texts below are
the predicted ones, and are equal to `$REF`'s.

| commit | step | key | previous answer | new answer | admit line |
|---|---|---|---|---|---|
| 2 | a | `a\|K\|J000072\|sloppy` | `refused\|Broiler.JavaScript.Runtime.JSException:SyntaxError\|Duplicate parameter name not allowed in this context` | `accepted\|-\|-` | 2134 |
| 2 | a | `a\|K\|J001979\|sloppy` | as J000072 | `accepted\|-\|-` | 2136 |
| 2 | b | `b\|unclassified\|K\|J000072\|sloppy` | `refused Broiler.JavaScript.Runtime.JSException:SyntaxError` (classify_c's code form; no real row yet) | `accepted -` | 2135 |
| 2 | b | `b\|unclassified\|K\|J001979\|sloppy` | as J000072 | `accepted -` | 2137 |
| 2 | d | `d\|vec\|syntax/functions-and-classes/ee0097/0001` | `classified-divergence\|error: SyntaxError` | `match (divergence no longer holds)\|value: f64:0x4000000000000000` | 2138 |
| 2 | d | `d\|vec\|syntax/functions-and-classes/ee0111/0001` | `classified-divergence\|error: SyntaxError` | `match (divergence no longer holds)\|value: str:"function"` | 2139 |
| 2 | d | `d\|vec\|syntax/functions-and-classes/ee0147/0001` | `classified-divergence\|error: SyntaxError` | `match (divergence no longer holds)\|value: str:"function"` | 2140 |
| 3a | d | `d\|vec\|semantics/scopes/ff5/0004` | `classified-divergence\|value: f64:0x4000000000000000` | `match (divergence no longer holds)\|value: f64:0x3FF0000000000000` | 2149 |

Hex digits are uppercase, as `ff5/0002` renders them at `$REF`. A plain `match|…` row, as the pre-fix form had it,
would not be admitted, and the step would stop against the previous commit.

### 10.5 Owner question drafts

**None.** No finding needs an owner decision. R1-2's 12-04b point is the 12-04b text's own reading (10.2). Every other
finding is a fix, a session note or a departure for the session. NEXT_Q stays **Q-155-70**.

### 10.6 The cont batch

The batch was preceded by a cont-check (rc 0, aea5179d, 131 entries) and HASHCHECK, and followed by HASHCHECK of every
entry and a cont-check. It has one comment line and 14 entries, none listed before:
1. `b1/notes/dated/design-1-1c-amendment-2026-12-13-112a.md` (0cd2f6f8);
2. `v13/selftest/selftest-v13-424423fb-close.out` (4cd63848);
3. this report, `v13-fix7-report.md` (as finally written);
4. `b1/notes/v13-fix7-reviews.md`, the two reviews' notes;
5. `v13/work/fix7-close/fix7-dry-files.sha256` (a9d74329), the file list of the fixer's dry readings: 26 outputs, the
   driver and the console;
6. `v13/work/fix7-close/fix7-dry-r2-files.sha256` (f0779454), the same for the close's redo;
7. `v13/work/fix7-close/allow-rows-check.tsv` (990a6da9), R1-1's outcome;
8. to 14. review 1's working files: `v13/work/fix7-review-patterns/{vecrows.tsv,vecids.txt,mydiff-a.txt,mydiff-b.txt,mydiff-c.txt,mydiff-c-35c.txt,mydiff-d.txt}`.

### 10.7 Files of the close, with sha256

| file | sha256 |
|---|---|
| `v13/scripts-sha256-v13.txt` (B1_LIST_SHA256) | `424423fbed604c2e1a24c3040d85f17654c0d66e4bfb0082e644a3ae7df6d686` |
| `v13/MANIFEST.sha256` | `4dcf46da78a681957a3a45c6b319405aa066686af62141823ebd070f80aca65c` |
| `v13/scripts/README.md` | `f45f05b682924644797cf2e3d271262882db1717eaee4b5c789c75a7e7e29e3c` |
| `v13/spec-v13.md` | `ecb1a7c06cfdb64db4dfb2081e9cc14166ed35d11e101f92936462f4cf2ae927` |
| `v13/work/list-e93d85b0.txt` | `e93d85b0231d6d0c31013a07645abe4d017b421e3f89cc0d5f757578e9573f74` |
| `v13/selftest/selftest-v13-424423fb-close.out` (713/0) | `4cd638483658f4a2505d845bf4660c3725698698ecee20223fa8c5681f6bb755` |
| `v13/selftest/selftest-v13.out` (listed, restored) | `8e162b4943f758a1fc9d09bae25e647d623a776d2837224649856221d16c016b` |
| `v13/work/fix7-close/mk-list-close.sh` | `950191df76d6cd387a9a6ddb905391d7c752a4d87f992952aa34e5f6f813e097` |
| `v13/work/fix7-close/run-dry-r2.sh` | `b5bd9369827a3a21494134b50539fde136d91cc85579943d63c05db0dfbd960a` |
| `v13/work/fix7-close/run-dry-r2.out` (equal to the fixer's run-dry.out) | `191568887b910532d983a970014c1a2296e14e9868729cb08eed3547e0fc0e5f` |
| `v13/work/fix7-close/fix7-dry-files.sha256` | `a9d743299be057df7324d6cf0a5d3061fca115e69ab12d163646377ffdf92f17` |
| `v13/work/fix7-close/fix7-dry-r2-files.sha256` | `f077945453bc36f444f5c3c06f9bc379aa094b0e839a819d139b7674babcb791` |
| `v13/work/fix7-close/allow-rows-check.py` | `673cfff02959b68863bc7872f95fd376c951b29270131bc8a3ae48dfff1fe04f` |
| `v13/work/fix7-close/allow-rows-check.tsv` | `990a6da96d2e1d65153e0fd252283f12005e5d706e65468a491c5977be12892b` |
| `v13/work/fix7-close/admit-regen.tsv` (= admit-v13.tsv) | `95a4e21be90c164111881099bc38d598fcb5340508d55f596ec408ca20c2f4c2` |
| `v13/work/fix7-close/c1-before.sha256` (b1/c1's 290 files before the redo) | `a09b68468c9471cf2a1ec6f8efb71d523992d3b7a5feb29abb7f117bb3a3f653` |
| `v13/work/fix7-close/v13-fix7-report.fixer.md` (the fixer's text) | `c70dec3ae26e6b9b9577a8901661b8cf9e64ee83f14a14dcd8136cdebf4cf4d6` |
| `v13/work/fix7-close/scan-files.py` | `7a8af115357489fa389cca5f52fe525d9dd82d4cb8a55e315f26841b74798402` |
| `v13/work/fix7-close/regen.out` | `5d1862cf82447400b5dfb62a23039f210934860075d8ba53742328f5da3568ec` |
| `b1/notes/v13-fix7-reviews.md` | `04098258977ded6731b81d2e9f161bf72e43875da6f6ec43040db2c77afb7ac5` |
