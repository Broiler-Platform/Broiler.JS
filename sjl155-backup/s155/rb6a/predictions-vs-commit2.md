# SJL-15.5 B-1 redo, stage RB-6a (paper only): commit 3a's predictions and allow file against commit 2

## 0. What this text is [S]

- **Written 2026-12-14 (from about 12:45Z)** at stage RB-6a, B1_STAGE RB-6. This is the stage's predictions part:
  design-3a sections 7 and 8, drafted 2026-12-11 against `783e5759` and against a commit 2 that did not yet exist, are
  re-read against commit 2 as made (`5999dca4`, recorded in `b1/c2r`).
- **Paper only.** Nothing was built, launched, run or committed. No dotnet, node or v13 script ran. Nothing was fetched
  or pushed.
  - Commands used: reads of recorded files under `s155/`.
  - Two read-only `git show` calls with `GIT_OPTIONAL_LOCKS=0` in `/home/user/js-sjl155` at R1 `c1874347`, for the
    two corpus inputs J000072 and J001979.
  - `python3 -I` heredocs over recorded files. As in RB-5-2c's paper check (`b1/c2r/paper-check-116a.md` 329587df),
    v13's `load_allow`, `cell_ok` and `admitted` logic was re-typed inline. No v13 script was called.
  - `/home/user/broiler.js` was not needed.
- **Written:** this file and `rb6a/allow-prev-3a.tsv` (the draft). A scratch table was used to build section 4.4. It
  is embedded there and the scratch file was removed.
- **Not edited:** `rb2b/design-3a.md`. Its MANIFEST (`rb2b/MANIFEST.sha256`) checks OK for every rb2b file it lists.
  design-3a.md is at `1777c696`.
- **Paths** are relative to `s155/` unless absolute. "c2r" means commit 2's gated records `b1/c2r/<step>`.
- **Tags:** [code] read in a script or source; [run] a recorded run's output; [inference] not traced to the end;
  [S] a session point, given with the alternative not taken; **[OWNER]** an owner-reserved point. Owner-reserved
  points are drafted only. Nothing here is asked or decided.
- **Sibling texts of this stage, cited and not repeated:**
  - `rb6a/design-to-code.md` (6ee56027 when read; items I-xx);
  - `rb6a/commits-to-design.md` (3918de87 when read; items CD-xx, CR-xx).

**Files read, with sums (first 8 hex):**

| What | File | Sum |
|---|---|---|
| Records | `../common-rules-1118-reconstructed.md` (74a, 76a, 77a, 87a-116a; (xl)-(xlviii)) | ebf9555f |
| Design | `rb2b/design-3a.md` (sections 3.1-3.2, 5, 6, 7, 8, 10) | 1777c696 |
| Draft allow file | `rb2b/allow-prev-3a.draft.tsv` | 970634a8 |
| Snippet predictions | `rb2b/snippets-3a/expected-rows.tsv`, `expected.tsv` (in rb2b's MANIFEST) | 0a32f0bc, b7dcf920 |
| B-1 probes | `rb2b/b1probes-3a/*`; the step's set `b1/inputs/b1probes-86/MANIFEST.sha256` | (rb2b MANIFEST); 2de1de63 |
| 105a's list | `b1/notes/dated/b1probe-ref-2026-12-12.tsv` | adc48e87 |
| 110a | `b1/notes/dated/dated-2026-12-12-snippets-diag-110a.md` | - |
| 3b's snippet predictions | `rb2c/snippets-3b/expected-rows.tsv` (the 27 3b snippets that also run at 3a's step d) | 6b8fa846 |
| Snippet set | `b1/inputs/snippets-d-82/MANIFEST.sha256` | 6810b6f8 |
| v13 (list 424423fb, `sha256sum -c` all OK) | `check-step-v13.py` | 5b17a0b7 |
| | `run-step-v13.sh` | 128f03b2 |
| | `config-v13.sh` | b80deee2 |
| | `lib-v13.sh` | e241fd1c |
| | `admit-v13.tsv` | 95a4e21b |
| Commit 2's records: rows | `b1/c2r/a/rows.tsv` | f3242ad8 |
| | `b/rows.tsv` | 11ca1730 |
| | `c/rows.tsv` | 94df923a |
| | `d/rows.tsv` | 8132854a |
| | `e-eval-neg/rows.tsv` | 5321421e |
| | `e-annexb-neg/rows.tsv` | b4c9c12e |
| | `e-class-neg/rows.tsv` | da520194 |
| Commit 2's records: other | `d/probes-b1.txt` | b86fc6ec |
| | `d/engine-vectors.tsv` | b6be6796 |
| | `b/classify-{ref,ref-k,prev,prev-k}/unclassified.tsv` (all four equal) | ae9c6325 |
| | `b/codes-*.tsv`, `*/check-step.txt`, `readings/*` | - |
| | `allow-prev.txt` | ee331cb6 |
| | `commit-id.txt` | a7918f7c |
| | `label-map.txt` | ec12c563 |
| | `paper-check-116a.md` | 329587df |
| Commit 2's design | `rb2a/design-2.md`; amendment `design-2-amendment-2026-12-14-113a.md` with notes 2 and 3; `b1/c2/scan-114a/m3-115a.md` | (listed in the cont list) |
| The reference | `ref/d/rows.tsv` and `ref/e-*/rows.tsv` (compared only; byte-equal where stated) | - |

## 1. Result

1. **Allow file: two rows, both at step d** (`rb6a/allow-prev-3a.tsv`):
   - `d|probe|V015-FF5`, `2` -> `1`;
   - `d|vec|semantics/scopes/ff5/0004`, `classified-divergence|value: f64:0x4000000000000000` ->
     `match (divergence no longer holds)|value: f64:0x3FF0000000000000`.

   For each row:
   - The previous answer is copied by line from c2r: `d/rows.tsv` L218 and L38178. It is byte-equal to `$REF/d`'s.
   - The new answer is admitted against `$REF` by `admit-v13.tsv:2259` and `:2149`.
   - The form passes `load_allow` (re-typed).

   The draft's second row carried a placeholder previous answer ("<commit 2's row ...>"). Section 5 replaces it with the
   recorded one, and it differs in form from the draft's words.
2. **Steps a, b, c and e: no row.** No 3a move is predicted under any key form v13 judges against the previous commit.
   - Step b includes part C. At 3a the two 116a rows `b|unclassified|K|J000072|sloppy` and `...J001979|sloppy` give
     reference NOTEs only (classify-ref-k, admitted 2135 and 2137). classify-prev-k is predicted empty, so prev_judge
     is never reached for them.
   - The codes files are not judged.
   - Section 4 shows this step by step.
3. **101a applies at step d.** No snippet row is drafted.
   - 3a's designed snippet moves against commit 2 are 28 of the 51 `3a-*` snippets plus RB-1b's `s12-blockargs`, the
     same 29 the design counted.
   - Each would give two STOP lines: one against `$REF` ("not in the list": `admit-v13.tsv` has no `d|snippet` row) and
     one against commit 2.
   - So **3a's first taking is predicted to stop at step d** (rc 10), as 101a directs: "3a runs, stops at step d, and
     Q-155-7 carries the observed answers by name, then a dated text and a retake". Steps e are not taken in that
     taking.
   - The two allow rows still matter. Without them V015 and `ff5/0004` would be two more STOPs in the same step
     ("no allow-file row names it").
4. **Commit 2's changes add no row and move no predicted 3a answer** (section 6). They change:
   - the **basis** of the step-a, b, c and e predictions: two more accepted K inputs; the library's errors in place of
     the deleted compiler checks; message moves;
   - the **reference-side** counts (commit 2's seven step-d moves become reference NOTEs that 3a carries).
5. **Found beyond commit 2's changes: readings made after runs were seen [OWNER].**
   - **(a)** Seven of the 51 `3a-*` snippets have a commit-2 answer that is not the one design-3a inferred: `3a-10`,
     `-21`, `-38`, `-41`, `-44`, `-48`, `-49`.
     - In each case c2r equals `$REF`, so the base answer was mis-inferred and commit 2 changed nothing.
     - This is the sibling text's I-39.
     - It changes the previous answer of one designed move (`3a-44`).
     - It leaves six "unmoved" predictions undetermined.
     - It would make 3a's **development check** NOT CLEAN on five EXPECT rows if 3a leaves those answers at the base
       (section 7).
   - **(b)** design-3b's 3a column for `3b-10` (`5:number:false:number:number`) is contradicted by the observed base
     and commit-2 answer `6:function:true:function:function`. `c3b3-09`'s two unpredicted fields read `2:1` there.
     Both run at 3a's step d (section 4.4.4).
6. **Predicted SUMMARY lines for 3a's first taking**, from c2r's counts and the rows above (derivation in section 8):
   - `a stop=0 note=1374 rows=213926 rc=0`;
   - `b stop=0 note=700 rows=107196 rc=0`;
   - `c stop=0 note=0 rows=7552 rc=0`, with the timing test under 90a;
   - `d stop=58 note=156 rows=111716 rc=10`. This holds if exactly the 29 designed snippets move. Each further snippet
     move adds 2. A B-1 probe DIFF adds 1.
   - e: not taken. At the retake, `stop=0 note=0` with rows 694, 2102 and 5924.

## 2. What changed in the rules and records since design-3a 7 and 8 were drafted (2026-12-11)

| Change | What it does to 7 and 8 |
|---|---|
| **101a** (Q-155-58, option 1 "Ask at the stop") | Section 8's conditional snippet rows (22 toward, 6 away and `s12-blockargs`) are **not filed**. Step d stops on them, and Q-155-7 carries them. 7.4's "Under 98a the two listed moves are allowed by allow-file rows" stands. |
| **102a** (Q-155-59, option 1) | `3a-01` to `3a-08` are in the step-d set (`snippets-d-82`). 7.4 and 8's "only if Q-155-59 keeps the y04 snippets" is resolved: they run. The set holds `3a-01-y04.js` at 55e730e9 under (xiii), which differs from rb2b's b4872671 only in a comment. The output row is the same: c2r L258 equals the draft's previous sha. |
| **103a** (Q-155-60, "No, as 77a") | No escape fix. The six away moves (`3a-15`, `-18`, `-24`, `-25`, `-27`, `-37`) remain predicted. |
| **105a** and its list (adc48e87) | 7.4's B-1 probe line ("blockargs-arrow-non-simple-after DIFF at commit 2 ... it stops commit 1 first unless RB-1b's set changes") is superseded. That probe was read against `$REF` at commits 1 to 2 (an INFO at c2r), and **from 3a against its manifest**: `"function\|fn"` must MATCH, or step d stops. `ff2-arrow-destructured` is read against `$REF` at **every** commit, so 3a must keep `undefined`. design-3a does not name it. |
| **110a** | `ba-arrow-non-simple-after` (inside `s12-blockargs`) is EXPECT again from 3a in the **development** expected file. `fk-arrow-simple`, `fk-arrow-non-simple` and `es-parameter-against-var` stay DIAG. Step d still judges the whole `s12-*` output by its sha, so any move of these rows moves the snippet key. |
| **116a, (xlv) SI-2** | Commit 2's records are **`b1/c2r`**. design-3a 8's "copied from commit 2's `b1/c2/d` rows" cannot be met literally: `b1/c2` stopped at step b and has no `d` folder. Read it as `b1/c2r/d` [S] (section 9, S-3). (xlv) requires this paper check of every no-row prediction against v13's key forms. |
| **97a, RB-5-3** | 3a's parent is R1 `c1874347`. The previous gated commit is `5999dca4`, two docs-only hops back (R1 and the merge `09a1ed65`). `docs_hops ... 3a` returned rc 0 at RB-5-3 [run]. DOCS_HOP_IDS holds `3a` (config L81). |

## 3. The key forms v13 judges against commit 2 at 3a

**Set-up at 3a** [code: run-step L118-158, check-step L840-1018; config L76-165]:
- `A3_PREV=b1/c2r`. Its label map is `ec12c563` (identity), so the previous folders are `b1/c2r/<step>`.
- `PREVC` is `5999dca4`, from `b1/c2r/commit-id.txt` a7918f7c.
- `PREV_RULE=admitted-and-predicted`, `B1PROBE_RULE=manifest`, `SNIPPETS_RULE=dev-and-d`.
- The commit id `3a` is in:
  - STEPC_90A_COMMITS;
  - B1REF_COMMIT_ORDER;
  - DOCS_HOP_IDS.
- `records_root` gives part C two sets of records:
  - classify-prev reads the corrections records at `5999dca4`;
  - classify-ref reads them at `783e5759`.
  - The docs hops change no STEP_INPUT_PATHS, so the records at `5999dca4` equal those at R1.

| Step | Key form | Answer | Judged against commit 2? |
|---|---|---|---|
| a | `a\|P\|<id>\|<variant>` and `a\|K\|<id>\|<variant>` (106963 each) | `outcome\|type\|message` | yes, by rows |
| b | `b\|dump\|<id>\|<variant>` (106963) | `parse\|parser-sha256\|pass\|pass-sha256` | yes |
| b | `b\|test\|<project>\|<test>` (233) | outcome multiset; part D: every result passes | yes, and part D |
| b | `b\|unclassified\|<entry>\|<id>\|<variant>`, from each classify run's `unclassified.tsv` | `outcome type` (two fields, space-joined) | classify-prev and classify-prev-k only (prev_judge, L973). The classify-ref runs are judged by the list. Entries are filtered per run (L957): P/dump from the P runs, K from the K runs. |
| b | `b\|partc` (the list's partc-row lines) | the classified moves | against the reference only (`partc_rows_check`) |
| b | codes-ids/codes-K/codes-P | - | **not compared** (derived from this commit's refused step-a rows; (xlvi)(5)) |
| c | `c\|<project>\|<test>` (7552) | outcome multiset | yes; the timing test under 90a; the warnings check against `$REF` |
| d | `d\|vec\|<id>` (111377) | `verdict\|rendered` | yes |
| d | `d\|probe\|<id>` (171) | the answer | yes |
| d | `d\|snippet\|<name>` (82) | sha256 of the normalised output | yes (`dev-and-d`) |
| d | `d\|b1probe\|<id>` (86) | the answer | **no**: skipped in both loops (L850, L981). Read from `probes-b1.txt`: MATCH/DIFF against the manifest, or against `$REF` for 105a's ranges. A DIFF stops, and no allow row can meet it. |
| e-* | `e\|<path>\|<variant>` (694, 2102, 5924) | the status only | yes. A message move with the status unchanged is an INFO line (L883). |

Neither allow row can meet the gates outside the allow file:
- the warnings check against `$REF`'s same step;
- part D;
- the B-1 probe readings;
- the timing rule.

The SUMMARY `rows=`, step e's counts, `timing.txt` and `acceptance-vs-ref.json` decide nothing.

## 4. Per step: design-3a's prediction, re-derived against commit 2's records

### 4.1 Step a: no row

- **design-3a 7.1:** no move against commit 2. P is the library's parse, and 3a changes no parser. K is the compiler's
  acceptance. 3a's new throws (a walk gap, a key collision, M2's consistency check, clause 1 outside clause 2, the
  reason check) are predicted never to fire. Any one of them would be a K refusal of an input commit 2 accepts, and
  so a STOP.
- **Commit 2's records:**
  - `b1/c2r/a/rows.tsv` (f3242ad8) is equal to c2-a's.
  - It differs from c1a's in exactly L141 (`a|K|J000072|sloppy`) and L3933 (`a|K|J001979|sloppy`), both
    `refused|Broiler.JavaScript.Runtime.JSException:SyntaxError|Duplicate parameter name not allowed in this context`
    -> `accepted|-|-` (allow rows 1 and 2 of ee331cb6).
- **What commit 2 changes here.** Those two rows are now accepted K inputs, so 3a's walk and maps run at their compile.
  - The inputs are `async function f(a, a) {}` and `function* g(a, a) {}` (`git show c1874347:conformance/parse/inputs/broiler-js/08747a98....js` and `e4bd9afc....js`) [code].
  - Neither has an eval, a `with`, an arrow or an `arguments`, so the model gives no Dynamic answer. The offset map
    holds Dynamic answers only (3.2), so it is empty.
  - The two parameter identifiers sit at different offsets. There is no key collision.
  - The per-function facts map keys by the function's offset. Its `ParameterNames` holding `a` twice is commit 2's
    own record, already read at c2r-a without a throw [run].
  - Both are sloppy Script rows of the corpus manifest (script; strict,sloppy). So they were inside design-3a 7.1's
    reason-check trace of the 53,893 sloppy Script rows. That trace was a model simulation over acorn's parse and
    independent of the compiler's acceptance [inference: acorn accepts both in sloppy code].
  - **Predicted: `accepted|-|-` at 3a** [inference].
- **Previous answers judged** (by rows; 3a predicted equal to each):
  - every `a|P|...` row of c2r/a: unchanged by 3a, since 3a declares no parser file (3.1);
  - every `a|K|...` row, including L141 and L3933 above.
- **A regression would stop.** If 3a refused either again, the row would equal `$REF` (no reference NOTE), but against
  commit 2 it would be `accepted|-|-` -> `refused|...`, and no row names that.
- **Reference side:** c2r-a's 1376 NOTEs are 1374 against `$REF` plus 2 against 1a. At 3a the 1374 remain (commit 2's
  two K moves are among them), and nothing is judged against commit 2.

### 4.2 Step b: no row (part C included)

- **design-3a 7.2:**
  - `parser-sha256` is unchanged: no bridged node gains a field.
  - The pass column is unchanged: `ForLoopPreparation` does not move.
  - Every closure-sensitive suite passes.
- **b|dump:** c2r/b/rows.tsv L1-L106963. 3a changes no Parser or Frontend file (3.1; design-to-code section 1: no `F/`
  or `P/` file is declared). Predicted equal [inference].
- **b|test** (part D and the comparison), at c2r/b/rows.tsv, all `['Passed']` [run]. Predicted equal and passing at 3a
  (design 7.2) [inference]. design-3a names these classes:
  - `Issue912ArgumentsShadowTests` L107164-L107172;
  - `Issue914ArgumentsParamVarEnvTests` L107181-L107185;
  - `DirectEvalClosureScopeTests` L107061-L107076;
  - `Issue828WithClosureUnscopablesTests` L107161-L107163;
  - `Issue921EvalWithOrderingTests` L107186-L107190.

  The rest of `closure-suites.txt`'s classes also run, among them `CapturedScopeCallbackTests` L107038-L107060,
  `FreeNameScanTests` L107077-L107099 (K6) and `Issue814DerivedConstructorEvalSuperTests` L107130-L107139.
- **b|unclassified (part C), ruling (xlv)'s case:**
  - At c2r all four `unclassified.tsv` hold the header and the two K rows (ae9c6325). At c2r, classify-prev and
    classify-prev-k compared 1a (refused) with 2 (accepted).
  - At 3a:
    - **classify-ref-k** compares `$REF/a` with 3a's step a. It lists the same two rows, `refused
      Broiler.JavaScript.Runtime.JSException:SyntaxError` -> `accepted -`. They are admitted by `admit-v13.tsv:2135`
      and `:2137` (`glob:refused*` / `glob:accepted*`), so they give two NOTEs and `ref_ok`.
    - **classify-prev-k** compares `b1/c2r/a` (accepted) with 3a (accepted, 4.1). It is **predicted to list no row**,
      so `prev_judge` is not called for any part C key.
    - **classify-ref and classify-prev** (P/dump runs) skip the K rows (L957), and P does not move.
  - **No allow row is needed.**
  - **If 3a refused J000072 or J001979 again:**
    - classify-prev-k would list `accepted -` -> `refused ...`, with no allow row: a STOP.
    - classify-ref-k would list nothing for them.
    - The 4.1 STOP would come with it.
- **b|partc** (reference only): c2r's `# part C rows` read 699 (P/dump) and 673 (K). They are predicted equal at 3a, held
  to the same partc-row lines of the list.
- **codes-* (derived, not judged):**
  - c2r's `codes-ids.tsv` has 9716 ids against c1a's 9718. The `J000072 sloppy` and `J001979 sloppy` lines are gone;
    the strict ones remain, as L9005 and L9637 (`JSE1580`, `JSE1530 scope.parameter.duplicate`).
  - The files derive from this commit's refused step-a rows. With 4.1's prediction they are equal at 3a to c2r's
    [inference].
- **Reference side:** c2r-b's 702 NOTEs are 700 against `$REF` (the 2 part C reference NOTEs among them) plus 2 against
  1a. At 3a, `note=700`.

### 4.3 Step c: no row

- **design-3a 7.3:** no test moves.
- **Previous answers judged:** the tests design-3a names, at c2r/c/rows.tsv, all `['Passed']` [run]:
  - `Issue912P3Char` L6009-L6016 (`ArrowBlockArgumentsStillHoists` L6010);
  - `Issue971Tests` L6310-L6341 (`ArgumentsCopyOutRespectsParameterNames` L6310-L6312, `BlockLevelArgumentsFunctionCopiesOut` L6313-L6316);
  - `Issue640Tests` L2018-L2029;
  - `Issue814DerivedConstructorEvalSuperTests` L4873-L4882;
  - `Issue966InertEvalTests` L6134-L6172;
  - `CompilerTests` L126-L409;
  - `Issue828WithClosureUnscopablesTests` L5024-L5026;
  - `Issue859Tests` L5843-L5913;
  - `DirectEvalClosureScopeTests` L458-L473;
  - the timing test `DeclarationDenseSourceTests.ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount` L412.
- **What commit 2 changes here:**
  - **The two revised tests** `CompilerTests.Duplicate_Params_Rejected_In_Async_Functions` (L293) and
    `..._In_Generators` (L294) keep their keys and pass at c2r. Their strict programs are refused at the parse, which
    3a does not touch. **Unmoved.**
  - **The deleted compiler checks** are SyntaxValidation, FastCompiler.EarlyErrors, the SuperCall check in
    VisitCallExpression, the class-field `arguments` check in VisitIdentifier, and VisitMemberExpression's
    super-property check (commits-to-design CD-08, CD-09).
    - design-3a 7.3's class-code readings rest on "class code is strict: no Dynamic answer". Examples are
      `Issue814...`'s arrows with `eval('super()')` and `Issue859Tests` L366.
    - Those readings do not depend on which component refuses: the library now refuses where the compiler did, and the
      tests' outcomes are equal at c2r and `$REF` [run].
    - **Unmoved.**
- **Timing:** c2r passed at the first taking, 20.285 s (`c/timing.txt`). Under 90a (3a is in STEPC_90A_COMMITS), a
  fail-then-pass is host timing and both failing stops. design-3a 7.3's reading stands: one linear walk, and the map
  holds Dynamic answers only.
- **Counts:** c2r `stop=0 note=0 rows=7552`. At 3a: `stop=0 note=0` [inference].

### 4.4 Step d: two rows; 101a applies to every snippet move

#### 4.4.1 d|vec (111377 keys): one row

| Key | c2r/d/rows.tsv | commit 2's answer | design-3a at 3a | Row |
|---|---|---|---|---|
| `semantics/scopes/ff5/0004` | L38178 | `classified-divergence\|value: f64:0x4000000000000000` | `match (divergence no longer holds)\|value: f64:0x3FF0000000000000` | **allow line 11** |
| `semantics/scopes/ff5/0005` | L38179 | `match\|value: f64:0x4000000000000000` | unmoved | none |
| `semantics/scopes/ff5/0006` | L38180 | `match\|value: f64:0x4008000000000000` | unmoved (no holder; not held under M5, 3.6) | none |
| `semantics/scopes/ff5/0001-0003, 0007, 0008` | L38175-L38177, L38181-L38182 | `match\|...` | unmoved | none |
| `semantics/arguments/ff3/0003` | L38081 | `match\|value: f64:0x4000000000000000` | unmoved (a direct eval in tail position runs inline) | none |
| `semantics/super/ea0003/0003` | L38188 | `match\|error: SyntaxError` | unmoved | none |
| `semantics/scopes/ea0007/0005` | L38170 | `match (divergence no longer holds)\|error: SyntaxError` | unmoved [inference: a direct eval's own compile; no arrow, no `arguments`] | none |
| every other vector | - | c2r's row | unmoved (7.4's scan) | none |

**The new answer's form** [run, code]. In `engine-vectors.tsv` (L37839 at c2r and `$REF`), `ff5/0004`'s expected column
is `value: f64:0x3FF0000000000000` (1).
- When a classified divergence's run value equals its expected value, the harness writes the verdict
  `match (divergence no longer holds)` and renders the run's value. Commit 2's `ee0097/0001` shows this: L38059
  expected `value: f64:0x4000000000000000`, rendered the same, verdict as above; rows.tsv L38389.
- `vectors_rows` keys the row as `verdict|rendered` (check-step L285-310).
- So V015-FF5's `1` gives exactly the row's new answer.

**Commit 2's three vector moves** (`ee0097`, `ee0111`, `ee0147`; c2r L38389, L38407, L38451) stay as they are at 3a:
- against commit 2 they are equal;
- against `$REF` they are NOTEs admitted by 2138-2140.

#### 4.4.2 d|probe (bundle, 171 keys): one row

| Key | c2r/d/rows.tsv | commit 2 | 3a | Row |
|---|---|---|---|---|
| `V015-FF5` | L218 | `2` | `1` (design 7.4; admitted `exact:1`, admit 2259) | **allow line 10** |
| `V003-FF3`, `V004-FF3` | L206, L207 | `2`, `9` | unmoved | none |
| `V012-FF5`, `V013-FF5`, `V014-FF5`, `V016-FF5`, `V017-FF5` | L215-L217, L219, L220 | `"inner"`, `1`, `1`, `2`, `"undefined"` | unmoved (V016 is a non-arrow function's body eval: no holder, 3.2) | none |
| `V018-RS2` | L221 | `"o"` | unmoved (`with` stays the run-time lookup, 3.7) | none |
| `V028-AB1` | L231 | `"function"` | unmoved | none |
| `V047-EA0007` | L250 | `THROWS SyntaxError: Identifier 'x' has already been declared` | unmoved | none |
| `T112-EE0167-top`, `T113`, `T114`, `T117` (commit 2's message moves) | L198-L200, L203 | `THROWS (template) SyntaxError: Private field '#y'/'#x' must be declared in an enclosing class` | unmoved: 3a touches no private-name check | none |
| every other probe | - | c2r's row | unmoved | none |

#### 4.4.3 d|b1probe (86 keys): not judged against commit 2; read against the manifest (99a) or `$REF` (105a)

These keys are never an allow-row matter. Each is predicted as a reading at 3a. The rows are c2r/d/rows.tsv, and
the readings are `probes-b1.txt`:

| Probe | rows L / readings L | commit 2 | 3a reading |
|---|---|---|---|
| `blockargs-arrow-non-simple-after` | L1 / L76 | `THROWS TypeError: undefined is not a function` (read against `$REF` at 1-2: INFO) | **against its manifest from 3a (105a)**: predicted `"function\|fn"`, so MATCH (design 7.4 [code, high]; M4 with K1's non-simple arrow). A DIFF is a STOP, and no row can meet it. |
| `ff2-arrow-destructured` | L36 / L54 | `undefined` (DIFF against the manifest `5`; read against `$REF`) | against `$REF` at every commit: predicted `undefined`, so INFO. **Not in design-3a** [S, section 9 S-4]. `(({ a }) => { var a; return a; })({ a: 5 })` has no eval, no `with` and no `arguments`, so no 3a mechanism reaches it [inference]. |
| `rs2-function-block-arguments-eval`, `rs2-strict-arrow-eval-var`, `rs2-arrow-param-eval-arguments`, `rs2-with-direct-eval` (design-3a section 6) | L83, L84, L82, L86 / L82-L85 | MATCH | MATCH (each expected not to move) |
| `rs2-with-closure-reads-with-object` (3b's) | L85 / L87 | MATCH `9010` | MATCH [inference: `with` unchanged at 3a] |
| `de3-param-initialiser-var-arguments` (100a) | L17 / L9 | MATCH `"SyntaxError"` (the library's EA0007 since commit 2, 115a) | MATCH: rule (b) changes the frame a declaration is registered on, not the eval's validating parse [inference] |
| the other 78 | - | MATCH | MATCH |

#### 4.4.4 d|snippet (82 keys): 29 designed moves, none admitted (101a)

There is no `d|snippet` row in `admit-v13.tsv` (it has a, b, d|vec and d|probe rows only).
- A snippet that moves therefore STOPs against `$REF` ("not in the list") with `ref_ok` false.
- It then STOPs against commit 2 ("the new answer is not admitted against the reference").
- All 82 snippet rows at c2r are byte-equal to `$REF/d`'s [run], so design 7.4's "commits 1 to 2 move none" is
  confirmed.

**3a's own 51** (c2r/d/rows.tsv L258-L308). The table gives:
- the observed commit-2 output (`b1/c2r/d/snippets/*.out.txt`) and the row's sha (first 8);
- design-3a's inferred commit-2 answer and its 3a answer (`snippets-3a/expected-rows.tsv`);
- whether the inference held (row sha against the inferred sha).

| Snippet | c2r/d L | commit 2 (observed) | sha256 | design: commit 2 (inferred) | design: 3a | direction | inference held? |
|---|---|---|---|---|---|---|---|
| `3a-01-y04` | 258 | `undefined:function` | `787e0b36` | `undefined:function` | `function:function` | toward | yes |
| `3a-02-y04-indirect` | 259 | `undefined:function` | `9045c7e5` | `undefined:function` | `function:function` | toward | yes |
| `3a-03-y04-direct-top` | 260 | `undefined:function` | `226f66e7` | `undefined:function` | `function:function` | toward | yes |
| `3a-04-y04-args` | 261 | `undefined:function` | `fd8ed2d6` | `undefined:function` | `function:function` | toward | yes |
| `3a-05-y04-outer-reads` | 262 | `undefined\|undefined:function` | `defb07dd` | `undefined\|undefined:function` | `object\|function:function` | toward | yes |
| `3a-06-y04-h-plain` | 263 | `function:function` | `dbf9d99a` | `function:function` | `function:function` | unmoved | yes |
| `3a-07-y04-eval-in-h` | 264 | `undefined:function` | `c130c4d7` | `undefined:function` | `function:function` | toward | yes |
| `3a-08-y04-g-no-eval` | 265 | `undefined:function` | `83f0feb4` | `undefined:function` | `function:function` | toward | yes |
| `3a-09-arrow-keeps-enclosing` | 266 | `function\|object` | `c499be12` | `function\|object` | `function\|object` | unmoved | yes |
| `3a-10-arrow-at-program` | 267 | `function\|object` | `73044121` | `function\|undefined` | `function\|undefined` | unmoved | **no** |
| `3a-11-arrow-write-before` | 268 | `function\|object` | `95fed0b0` | `function\|object` | `function\|number` | toward | yes |
| `3a-12-nonsimple-param-closure` | 269 | `function\|function` | `87303504` | `function\|function` | `object\|function` | toward | yes |
| `3a-13-arrow-before-after` | 270 | `undefined\|function` | `a0037be6` | `undefined\|function` | `object\|function` | toward | yes |
| `3a-14-function-copy-out` | 271 | `object\|function\|function` | `4b58f5dc` | `object\|function\|function` | `object\|function\|function` | unmoved | yes |
| `3a-15-escape-closure` | 272 | `function` | `4cab9b7e` | `function` | `object` | away | yes |
| `3a-16-arrow-eval-var-local` | 273 | `2:2` | `5872b6d2` | `2:2` | `2:1` | toward | yes |
| `3a-17-arrow-eval-arguments` | 274 | `number:number` | `3a874c5a` | `number:number` | `number:object` | toward | yes |
| `3a-18-arrow-eval-closure` | 275 | `3:number` | `1bf1dc33` | `3:number` | `ReferenceError:undefined` | away | yes |
| `3a-19-function-eval-var` | 276 | `inner\|outer` | `408c3e29` | `inner\|outer` | `inner\|outer` | unmoved | yes |
| `3a-20-strict-arrow-eval` | 277 | `undefined` | `b4b703cb` | `undefined` | `undefined` | unmoved | yes |
| `3a-21-arrow-param-eval` | 278 | `param\|object` | `139f8e39` | `param\|undefined` | `param\|undefined` | unmoved | **no** |
| `3a-22-with-eval` | 279 | `o` | `67ef7d52` | `o` | `o` | unmoved | yes |
| `3a-23-eval-shadow-param` | 280 | `param\|param\|outer` | `3cb5dba4` | `param\|param\|outer` | `param\|param\|outer` | unmoved | yes |
| `3a-24-tail-depth` | 281 | `function` | `cf0e9e8a` | `function` | `RangeError` | away | yes |
| `3a-25-program-walk` | 282 | `undefined` | `88cd5616` | `undefined` | `function` | away | yes |
| `3a-26-program-walk-base` | 283 | `number` | `5b8c2970` | `number` | `number` | unmoved | yes |
| `3a-27-program-walk-tail` | 284 | `undefined` | `00ca6765` | `undefined` | `function` | away | yes |
| `3a-28-walk-forms` | 285 | `2,1,3,5,,6,7,8,1,x1,true,TypeError,fin,true,function` | `71cdb91d` | (the same) | (the same) | unmoved | yes |
| `3a-29-for-let-eval` | 286 | `0,1,2` | `f251a35a` | `0,1,2` | `0,1,2` | unmoved | yes |
| `3a-30-async-arrow-eval` | 287 | `4:number` | `547d2109` | `4:number` | `4:number` | unmoved | yes |
| `3a-31-async-arrow-holder` | 288 | `function\|undefined` | `9f6daf74` | `function\|undefined` | `function\|undefined` | unmoved | yes |
| `3a-32-arrow-eval-shadowed` | 289 | `2:2` | `aee86fb7` | `2:2` | `2:1` | toward | yes |
| `3a-33-holder-own-eval` | 290 | `undefined\|function` | `dfaa7b83` | `undefined\|function` | `object\|function` | toward | yes |
| `3a-34-arrow-param-closure` | 291 | `object\|undefined` | `045fd37a` | `object\|undefined` | `object\|function` | toward | yes |
| `3a-35-param-arrow-body-eval` | 292 | `1:undefined` | `9adc564a` | `1:undefined` | `1:undefined` | unmoved | yes |
| `3a-36-tail-frame-eval-var` | 293 | `2` | `8dba2abc` | `2` | `2` | unmoved | yes |
| `3a-37-arrow-tail-depth` | 294 | `0` | `fdc6d93f` | `0` | `RangeError` | away | yes |
| `3a-38-param-named-arguments` | 295 | `undefined` | `770d06a5` | `number` | `number` | unmoved | **no** |
| `3a-39-arrow-var-arguments` | 296 | `undefined\|function` | `a065c8a2` | `undefined\|function` | `undefined\|function` | unmoved | yes |
| `3a-40-arrow-top-function-arguments` | 297 | `function\|function` | `fb5eb4e7` | `function\|function` | `function\|function` | unmoved | yes |
| `3a-41-nonsimple-var-arguments` | 298 | `object\|object` | `62e6d259` | `object\|function` | `object\|function` | unmoved | **no** |
| `3a-42-holder-under-arrow-eval` | 299 | `undefined\|function` | `cff85eae` | `undefined\|function` | `number\|function` | toward | yes |
| `3a-43-arrow-eval-reads-past-holder` | 300 | `undefined\|number` | `7a6f88f2` | `undefined\|number` | `number\|number` | toward | yes |
| `3a-44-holder-param-eval` | 301 | `undefined\|undefined` | `dd93e6f7` | `undefined\|function` | `number\|function` | toward | **no** |
| `3a-45-arrow-eval-arguments-with` | 302 | `number\|number` | `88688240` | `number\|number` | `number\|object` | toward | yes |
| `3a-46-holder-with-read` | 303 | `object` | `8b1ff986` | `object` | `function` | toward | yes |
| `3a-47-arrow-eval-var-with` | 304 | `1\|1` | `ec11b50f` | `1\|1` | `1\|0` | toward | yes |
| `3a-48-arrow-param-expr-own-param` | 305 | `1:1` | `51e53e90` | `2:2` | `2:2` | unmoved | **no** |
| `3a-49-function-param-expr-own-param` | 306 | `1:1` | `2770bc10` | `2:2` | `2:2` | unmoved | **no** |
| `3a-50-eval-code-holder` | 307 | `undefined\|function` | `0b6259ef` | `undefined\|function` | `undefined\|function` | unmoved | yes |
| `3a-51-eval-arrow-in-holder` | 308 | `undefined\|function` | `87831fc5` | `undefined\|function` | `object\|function` | toward | yes |

**The tally:**
- **28 designed moves:** 22 toward and 6 away.
  - For 27 of them the draft's previous sha equals c2r's row exactly (`python3 -I` comparison of
    `allow-prev-3a.draft.tsv`'s third column with c2r/d/rows.tsv).
  - The 28th is `3a-44`. Its previous answer is `undefined|undefined` (`dd93e6f7`), not the inferred
    `undefined|function` (`72ad3473`). It is still a designed move to `number|function`, from another previous answer.
- **23 designed unmoved:**
  - 17 have their inferred commit-2 answer confirmed.
  - 6 are not: `3a-10`, `-21`, `-38`, `-41`, `-48`, `-49`. The design predicts 3a gives the inferred value, which is
    now **not** the commit-2 value. design-3a's text does not settle whether 3a moves them (to the design's value) or
    leaves them (at the observed base). **[OWNER]**, section 7.

**RB-1b's four** (c2r L336-L339):
- `s12-blockargs` (L336, `3ef0e9f6`; output row `ba-arrow-non-simple-after => THROWS TypeError`) is a **designed move**:
  that row goes to `function|fn` (design 7.4; K1, K14). The draft's previous sha equals c2r's.
- `s12-eval-scopes` (L337), `s12-function-kinds` (L338) and `s12-offset-key` (L339) are predicted unmoved [inference].
  The three 110a DIAG rows inside them are `es-parameter-against-var => 1`, `fk-arrow-simple => undefined,undefined`
  and `fk-arrow-non-simple => undefined,undefined`.
  - `fk-arrow-*` hold a block function named `a`, not `arguments`, so M4 does not reach them.
  - `es-parameter-against-var` is a function's own SloppyDirectEval entry for a parameter name, which keeps the base's
    lowering (3.3).

**3b's 27** (c2r L309-L335) also run at 3a's step d. design-3a predates them and names none.
- design-3b's "predicted 3a (previous)" column equals c2r's row for 25 of the 27 [run comparison].
- **`3b-10-alias-update-delete-under-function-eval`** (L318) observes `6:function:true:function:function` at c2r and
  `$REF`. design-3b's 3a column reads `5:number:false:number:number`, based on "inference (B-1c2s review CS4: 3a and
  c3b3)". design-3a names no mechanism for `f++` or `delete f` of a Script alias in a function whose own direct eval
  declares `var f`. Its M2 changes the boundary decision for arrows and parameter/body mixes, and a function with a
  body eval is a boundary at the base too. So **3a is predicted to leave it at commit 2's answer** [inference]. The
  contradiction lies in design-3b's base reading; it goes to 3b's reconciliation [OWNER], section 9 O-2.
- **`c3b3-09-alias-read-in-later-eval-diag`** (L334) observes `2:2:1`. design-3b left fields 2 and 3 unpredicted
  (R-3b-12, open). At 3a it is predicted unmoved [inference].
- The other 25 are predicted unmoved at their c2r rows.

**101a.**
- **The 29 designed moves** (the 28 above and `s12-blockargs`) **are not admitted. 3a runs and stops at step d, and
  Q-155-7 carries the observed answers by name.**
- Any of the six undetermined snippets, or any 3b snippet, that moves at 3a also stops. It joins Q-155-7, with no
  difference of rule.
- **Nothing in the allow file names a snippet.**

### 4.5 Steps e-eval-neg, e-annexb-neg, e-class-neg: no row (not taken in 3a's first taking)

- **Key form:** status only. c2r's three rows.tsv are byte-equal to `$REF`'s [run, cmp]:

  | Step | c2r rows | passed | skipped | failed |
  |---|---|---|---|---|
  | e-eval-neg | 694 | 660 | 34 | - |
  | e-annexb-neg | 2102 | 1999 | 99 | 4 |
  | e-class-neg | 5924 | 5144 | 747 | 33 |

  These are design-3a 7.5's recorded counts exactly. design-3a 7.5's "equal to whatever RB-4 and RB-5 observe" is now
  met by `$REF` and c2r.
- **design-3a 7.5's reach:**
  - e-eval-neg's 12 `arrow-fn-*`, 3 tail-position arrows and 120 non-arrow forms;
  - e-annexb-neg's `block-decl-func-skip-arguments.js`;
  - e-class-neg none (strict).

  All are predicted equal.
- **What commit 2 changes here.** The `var arguments` parameter-initialiser forms (m3-115a counts 192 e-eval-neg files,
  180 non-arrow and 12 arrow; design-3a counted 120 + 12 by its own pattern) are now refused by the library's EA0007
  at the eval's validating parse (`ParseEvalCode`). The compiler's deleted `disallowArgumentsDeclaration` path no
  longer refuses them.
  - The statuses are unchanged at c2r [run].
  - 3a's rule (b) and M2 act after that parse (the frame the eval's declarations are registered on; the shadow
    boundary), so a refused eval never reaches them. design-3a 7.5's reason ("no body reference runs") holds with the
    library as the refuser [inference].
  - 115a's newly accepted lexical forms (`let`/`const`/`class`/`catch` named `arguments` in a parameter-initialiser
    eval) reach no step-e file (m3-115a 2), so no row reaches 3a's paths through them.
- **101a's stop at d** means steps e are not taken in 3a's first taking. At the retake after Q-155-7's dated text they
  are predicted `stop=0 note=0`, rows 694, 2102 and 5924, equal to c2r and `$REF`.

## 5. The allow file (`rb6a/allow-prev-3a.tsv`, draft)

The file is a comment header (`#` lines, which `load_allow` skips) and two data lines:

```text
d	d|probe|V015-FF5	2	1	design-3a.md 7.4 and 8 (FF5, V015 2 -> 1); previous b1/c2r/d/rows.tsv L218; admit-v13.tsv:2259
d	d|vec|semantics/scopes/ff5/0004	classified-divergence|value: f64:0x4000000000000000	match (divergence no longer holds)|value: f64:0x3FF0000000000000	design-3a.md 7.4 and 8 (FF5, part E); previous b1/c2r/d/rows.tsv L38178; admit-v13.tsv:2149
```

**Checks, on the re-typed logic** (`python3 -I`; check-step L519-603):
- **Form (`load_allow`): `ALLOW-FORM OK rows=2`.**
  - five tab fields;
  - step `d` is in STEP_LABELS;
  - the key starts `d|`;
  - previous differs from new;
  - the design reference is not blank;
  - `(step, key, previous)` is unique.
- **Previous answers:** equal byte for byte to c2r/d/rows.tsv L218 and L38178, and to `$REF/d/rows.tsv`'s same keys.
- **Admission against `$REF`** (`admitted`, `pair_ok`, `cell_ok`):
  - line 10: `admit-v13.tsv:2259` (`d|probe|V015-FF5`, ref `*`, new `exact:1`);
  - line 11: `:2149` (`d|vec|semantics/scopes/ff5/0004`, `glob:classified-divergence|*` / `glob:match (divergence no
    longer holds)|*`; source part-e.tsv:13, predeclared.md 5).
  - So `ref_ok` is set at 3a's reference loop before the commit-2 loop looks up the row.
- **Lookup:** `prev_judge` looks up `("d", key, prev, now)` (L1010). Neither answer holds a backslash, tab or CR, so
  the stored and looked-up forms are equal.

**Differences from the 2026-12-11 draft** (`allow-prev-3a.draft.tsv`):
- **Row 1 (V015):** unchanged. Its previous `2` was the design's inference, and c2r L218 confirms it.
- **Row 2 (`ff5/0004`):** the draft held placeholders (`<commit 2's row: classified divergence, value 2>`,
  `<the row of a matching vector, value 1>`). They are replaced by the recorded previous answer and the derived new
  one. The design's statement is the same.
- **The 29 CONDITIONAL snippet rows:** **dropped** under 101a (Q-155-58 answered option 1). Their previous shas are
  correct except `3a-44`'s, which reads `dd93e6f7...` at c2r (section 4.4.4). This matters only to a later dated text,
  never to this file.

**Sums:**
- the draft file with its header: e0d478c3;
- the two data lines alone, LF-ended (the form recommended for filing, section 9 S-1): `fce74394c51a3db378323cf580326a8844346ce44129221c7dc972d8c920f0bf`
  (361 bytes; informational: the session's listed file is the one that counts).

**Unused rows** would give an INFO line at step d only. Both rows are predicted used.

## 6. What commit 2's changes alter in 3a's predictions

None of them adds or removes an allow row, and none moves a value design-3a predicts for 3a. These items change only a
basis, a previous answer, or a reference-side count:

| Commit 2 change | Where it touches 3a's predictions | Effect |
|---|---|---|
| **Duplicate-parameter acceptance** (deleted ValidateFunctionEarlyErrors/SyntaxValidation path; 50a, 59a; 116a's step-b rows) | 7.1 (K), 7.2 (part C), 7.3 (two revised tests) | Two more accepted K rows reach 3a's walk at compile. They are predicted accepted (4.1). Part C moves from a commit-2 judgement to a reference NOTE only (4.2). The codes files are equal to c2r's (derived, not judged). The revised tests are unmoved (4.3). No row. |
| **Message moves** (T112-T117 =MSG, 113a; M1/M2 EA0009/EA0007 under 114a, message only, no gated input; SI-5) | 7.4's "plus commits 1 to 2's" against the reference | Four probe rows and three vector rows are commit 2's moves. At 3a they are equal against commit 2 and NOTEs against `$REF` (152 reference NOTEs at c2r-d carried, section 8). Step e: a message-only move is an INFO line. No row. |
| **Deleted compiler checks** (SyntaxValidation, FastCompiler.EarlyErrors, VisitCallExpression's SuperCall check, VisitIdentifier's class-field `arguments` check, VisitMemberExpression's super-property check, the Module export guard; DirectEvalSupport's `DirectEvalEarlyErrorValidator`, `IsRestrictedDeclaration`, `disallowArgumentsDeclaration`) | 7.1 ("3a changes no early error"), 7.3 (class-code tests), 7.5 (the 120/12 e-eval-neg forms) | The refusals now come from the library. The outcomes and statuses are equal at c2r and `$REF` [run]. 3a's walk throws are now among the few compiler-side refusals left, so 7.1's "predicted none" carries more weight. Any throw is a K STOP, and no row can meet it. The VisitIdentifier anchor's change (CD-08) is a code-placement matter (design-to-code), not a prediction. |
| **115a's lexical `arguments` forms in a parameter-initialiser eval, accepted from commit 2** | 3.4/3.5 run-time paths (rule (b), M4's cell) | They now reach 3a's run-time code. No gated input holds them (m3-115a: no step-e file; no snippet, probe or vector of that shape [inference from c2-dev2's devcmp]). No prediction changes. Recorded as a reading (S-2). |
| **`FunctionFactsOf` read for every compiled function, a miss throws** (CD-05, CD-06) | 7.1 risk 1 (the map) | The map 3a extends already runs at every K compile at c2r without a throw [run: c2r-a `stop=0`]. 3a's additions (`DirectEvalIn*`, `CreatesArguments`) remain new throws to watch. No row. |
| **114a's empty defaults for RUN compiles; carried M4, SI-3, SI-4, S-3, S-4, `CompileEvalRequestFor`** | none of 7's steps | M4's reach is `dynamic-import/usage-from-eval.js` alone, which no gated input holds (amendment 3.3). SI-4's code-cache goal mix reaches no step-e file. S-3 and `CompileEvalRequestFor` are dead code. S-4 and SI-3 are text. Whatever 3a's design reconciliation does with them, **no prediction or row changes**, provided it adds no behaviour a gated input reaches. A change there needs its own row check before mk-tree (ruling (xxxiii)). S-4's files outside the compiler folder are the owner's (commits-to-design CR-06). |

## 7. The run-seen inferences (outside commit 2's changes) [OWNER]

Commit 2 changed none of these. Each is a base answer that design-3a inferred on paper and that RB-4's reference run
first showed, and c1, c1a and c2r confirmed (all equal to `$REF/d`). **Re-deriving 3a's prediction for any of them is a
reading made after runs were seen: owner-reserved.**

1. **`3a-10`, `3a-21`:** the program's own top-level `typeof arguments` reads a materialised arguments object
   (`object`), not `undefined`. This is design-to-code I-38: `MaterializeArgumentsBinding` on the program's root
   scope.
2. **`3a-38`:** the arrow parameter named `arguments` with the block function and `eval("typeof arguments")` gives
   `undefined`, not `number`.
3. **`3a-41`:** the non-simple function's `var arguments` with the block function gives `object|object`, not
   `object|function`.
4. **`3a-44`:** the second field is `undefined`, not `function`. The predicted 3a answer `number|function` and the
   designed move are unchanged; only the previous answer differs.
5. **`3a-48`, `3a-49`:** `1:1`, not `2:2`. The eval's `var a` does not reach the body's `a` at the base. 3.3's
   "reuses the parameter" premise and 7.4's "2:2 unmoved, a base answer" fall.
6. **Development-check consequence** (new here). `snippets-3a/expected.tsv` (the file 3a's development checks would
   read) has `3a-10`, `-21`, `-38`, `-41` and `-48` as **EXPECT** at the design's value, and `3a-49` as DIAG.
   - If 3a leaves any of the five at its observed base answer, the development check is NOT CLEAN on that row, and the
     stage stops at Q-155-39 before any gated step.
   - If 3a moves it to the design's value, step d stops on it (101a).
   - Either way it reaches the owner. The paper cannot say which.
7. **`3b-10`** (design-3b's 3a column; 4.4.4) is the same kind of reading, for 3b's design.

## 8. Predicted SUMMARY lines for 3a's first taking

| Step | Derivation from c2r | Predicted |
|---|---|---|
| a | 1376 NOTEs = 1374 against `$REF` + 2 against 1a. At 3a: the 1374, with none against commit 2. | `stop=0 note=1374 rows=213926 rc=0` |
| b | 702 = 700 against `$REF` (the 2 part C reference NOTEs among them) + 2 part C against 1a. At 3a classify-prev-k is empty. | `stop=0 note=700 rows=107196 rc=0`; tests.rc 0 (part D) |
| c | 0 | `stop=0 note=0 rows=7552 rc=0`; the timing test under 90a |
| d | 159 = 152 against `$REF` + 7 against 1a. At 3a: 152 + 2 (V015, `ff5/0004` against `$REF`) + 2 (the same against commit 2, allow lines 10 and 11) = 156. STOPs: 2 for each moved snippet, so 58 for the 29 designed moves. | `stop=58 note=156 rows=111716 rc=10` if exactly the designed 29 move. Each further snippet move (the six of section 7, or a 3b snippet) adds 2. A B-1 probe DIFF (`blockargs-arrow-non-simple-after` not reaching `"function\|fn"`) adds 1. An `ff2-arrow-destructured` move against `$REF` adds 1. |
| e-eval-neg, e-annexb-neg, e-class-neg | not taken (101a stop at d) | at the retake: `stop=0 note=0`, rows 694, 2102 and 5924 |

## 9. Owner-reserved points (drafted from NEXT_Q Q-155-74; nothing asked) and session points

**O-1 [OWNER] (a reading after runs were seen; the same finding as design-to-code I-39, with the development-check
consequence of section 7.6):**
- **Draft question:** "Seven of design-3a's snippet inferences (3a-10, -21, -38, -41, -44, -48, -49) are contradicted by
  the reference's and commit 2's recorded answers. Commit 2 changed none of them. Five are EXPECT rows that 3a's
  development check would read. How should 3a's predictions for them be set before its development check?"
- **Recommended:** "Amend design-3a by a dated text, re-derived and hashed before any 3a check."
  - The text records the seven as failed paper inferences of design-3a's commit-2 column (110a's pattern).
  - It re-derives their 3a answers with I-38 traced.
  - It writes a corrected development expected file at a new path, with the original unedited.
  - Step d is unchanged: any snippet move still stops under 101a, and Q-155-7 carries it.
  - The allow file is unchanged.
- **Not taken:**
  - "Keep design-3a as it is". The development check then stops at Q-155-39 on the EXPECT rows 3a leaves at the base,
    spending a development check.
  - "Mark the seven DIAG for 3a's development checks without re-deriving". They are then recorded only, and step d
    still judges them.
- One question is recommended for I-39 and O-1 together. It should not be asked twice.

**O-2 [OWNER] (a reading after runs were seen, for 3b's design):**
- design-3b's 3a column for `3b-10` is contradicted by the observed base answer.
- **Recommended:**
  - Record it as a failed inference of design-3b. 3a's prediction is "unmoved at commit 2's answer" [inference], with
    no row.
  - Carry the correction to 3b's own reconciliation.
- **Not taken:** reading design-3b's column as a 3a prediction, which would be an undesigned away move at 3a.
- A move at 3a stops at step d either way.

**No other point here is owner-reserved.** The checks:
- The two allow rows are design-predicted, admitted and copied by line (98a's own procedure; design-3a 8 says the
  previous answers are replaced by commit 2's observed rows).
- No rule, frozen file or step comparison changes.
- No fix outside the compiler folder is proposed.

**Session points [S] (each with the alternative not taken):**
- **S-1.** File the allow copy as the two data lines alone, LF-ended (fce74394), at a new commit folder
  `b1/c3a/allow-prev.txt`.
  - It goes beside `b1/c3a/commit-id.txt` (`3a TAB <3a's 40-hex>`).
  - It is cont-listed before c3a-a's launch, since run-step's listing proof reads the first `start` line under
    `b1/c3a/`.
  - Alternative not taken: file this draft with its comment header (valid for `load_allow`, but it carries "DRAFT"
    into a listed file).
- **S-2.** 115a's lexical forms reaching 3a's run-time paths are recorded as a reading. No new snippet or probe is
  written: a new step-d input would change what a step compares, which is the owner's.
  - Alternative not taken: draft such snippets for the owner now.
- **S-3.** design-3a 8's "`b1/c2/d`" reads `b1/c2r/d` (116a's retake folder; c2 stopped at step b). RB-6a's dated
  reconciliation records this.
  - Alternative not taken: leave the text as it is (it names a folder that does not exist).
- **S-4.** Add to the reconciliation a no-move prediction for `ff2-arrow-destructured` at 3a (105a reads it against
  `$REF` at every commit). The basis is no eval, no `with` and no `arguments` [inference].
  - Alternative not taken: leave it unpredicted (a move would stop at d with no design statement).
- **S-5.** For the retake after Q-155-7 (101a's "a dated text and a retake"), write a new allow file at a new commit
  folder (116a's pattern), carrying these two rows and the rows the owner's dated text admits.
  - Alternative not taken: append rows to `b1/c3a/allow-prev.txt` after its runs are seen. An allow row added after a
    run is seen is the owner's, and the listed file would change.
- **S-6.** The predicted `d` SUMMARY (58 STOPs for 29 moves) is stated so that the session can check Q-155-7's draft
  against it. Any count above it names an undesigned move: section 7's six, a 3b snippet, or a B-1 probe DIFF.
  - Alternative not taken: no count.

**NEXT_Q** stays `Q-155-74` until the session drafts O-1 (with I-39) and O-2.
