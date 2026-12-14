# SJL-15.5 B-1 redo, RB-6c: paper check of commit 3a's gated steps on o3a-r4 (scan and (xlv) key forms)

Written 2026-12-14 (UTC; `date -u` read 18:54:13Z at the start, 19:05:39Z before this text) by the stage's paper checker,
B1_STAGE=RB-6, stage RB-6c, before c3a-a's launch.

**This was a read-only check.** No build, run, launch, dotnet, node or v13 call was made, and config-v13.sh was not read
in any form. The v13 functions that matter (`load_allow`, `cell_ok`, `pair_ok`, `admitted`, the step-d snippet hashing,
the `prev_judge` lookup) were re-typed inline in `python3 -I` heredocs and run only on existing records. Git use was
read-only (`git show`/`cat-file`/`diff --name-only`/`rev-list`) in `/home/user/broiler.js` and `/home/user/js-sjl155`
(R1 c1874347, 0 porcelain lines). The pinned test262 tar was read in memory by `tarfile`; nothing was extracted from it.
Written: this file, and one scan extract `b1/c3a/scan-rb6c/scan-output.txt` (section 2). Paths are relative to `s155/`
unless absolute.

**Read, with sums (first 8 hex):**
- records `common-rules-1118-reconstructed.md` bf0cae70 (90a, 101a-103a, 110a, 116a-124a, rulings (xl)-(liii)); `plan.md`
  c32f1d62; `rb6b2-wf-output.md` 1651d731 (verifier's rb6c_facts).
- design package: `rb2b/design-3a.md` 1777c696; `rb6a/predictions-vs-commit2.md` cedc805a (sections 3, 4, 8);
  `rb6a/design-3a-corrections-2026-12-14-rb6b2.md` 50358184 (C-1, C-2); `rb6a/allow-prev-3a.tsv` e0d478c3;
  `rb6a/scan-sp33.md` (SP-33's populations and method); `b1/notes/RB-6b-actions.log` L61, L63 (SI-4, SI-6 as worded).
- v13 at list 424423fb: `check-step-v13.py` 5b17a0b7, `run-step-v13.sh` 128f03b2, `commit-candidate-v13.sh` 374d92a7,
  `lib-v13.sh` e241fd1c, `admit-v13.tsv` 95a4e21b (each at its listed line of `v13/scripts-sha256-v13.txt`). Cont list
  `b1/scripts/scripts-sha256-cont.txt` 95d1e33e.
- o3a-r4 as built: `b1/c3a/src-r4` (`sha256sum -c src-sums-o3a-r4.txt` 3ad69466 OK, and each of the 12 files equal to
  `git cat-file -p 5f29310f:<path>`), `design-check-o3a-r4.md`.
- commit 2's folder `b1/c2r` (commit-id a7918f7c, label map ec12c563, `d/rows.tsv` 8132854a, each step's
  `check-step.txt`); `$REF/d/rows.tsv` 5f04ee36; c3a-dev3's outputs (`b1/dev/c3a-dev3`: `probes-bundle/answers.tsv`
  9eb8da0d, `probes-b1.txt` 6a27f225, 82 snippet outputs; devcheck a7dbf825).

## 1. Result

**stop_needed: false.** On paper, against o3a-r4 as built:

- **Scan (section 2):** no population holds an SI-4, SI-6, C-2 or SI-3 shape. The C-2 boundary itself (a sloppy
  function or arrow with parameter expressions and a direct eval in its own body only) occurs in exactly one test262
  file and two snippets, and none of the three has a SloppyDirectEval scope or a holder in or around its parameter
  expressions that a reference there could reach. No K refusal from CheckCrossedBoundaries or CheckHolderChain is
  predicted at step a.
- **Key forms (section 3):** at a, b and c no key of any form v13 judges against `b1/c2r` is predicted to move. At d
  exactly the 29 designed snippet keys move (each a STOP twice: against `$REF` and against c2r, so 58), plus the two
  allowed rows (V015-FF5 probe, ff5/0004 vec), each a NOTE twice. `d|b1probe` is never a STOP:
  blockargs-arrow-non-simple-after is read against its manifest from 3a and MATCHes (c3a-dev3), ff2-arrow-destructured
  is read against `$REF` and is equal.
- **Allow file and commit-id (section 4):** the two data lines (sum fce74394, 361 bytes) pass `load_allow`. Each
  previous answer equals `b1/c2r/d/rows.tsv` L218 and L38178 and `$REF`'s. Each new answer is admitted against `$REF`
  (admit-v13.tsv:2259 and :2149), and the `prev_judge` lookup meets each row. `b1/c3a/commit-id.txt` (e0cb9676) is in
  the form run-step and commit-candidate read.

The predicted SUMMARY lines therefore stand as rb6c_facts states them:

| Step | Predicted SUMMARY | Where the counts come from |
|---|---|---|
| a | `stop=0 note=1374 rows=213926 rc=0` | c2r-a's 1374 `$REF` NOTEs (its 2 prev NOTEs go: 3a equals commit 2 there) |
| b | `stop=0 note=700 rows=107196 rc=0`, tests.rc 0 | c2r-b's 700 `$REF` NOTEs (part C's 2 classify-ref-k NOTEs among them); classify-prev-k lists no row |
| c | `stop=0 note=0 rows=7552 rc=0` | as c2r-c; the timing test under 90a (3a is in STEPC_90A_COMMITS, c2r env.txt) |
| d | `stop=58 note=156 rows=111716 rc=10` | 152 `$REF` NOTEs at c2r (117 probe + 35 vec) + 2 for the allowed rows against `$REF` + 2 against c2r = 156; 29 snippet keys x 2 = 58 STOP rows |

Under 101a step d's stop is EXPECTED and closes the stage; e-eval-neg, e-annexb-neg and e-class-neg are not taken. No
Q-155-85 draft is needed from this paper check (section 6).

## 2. The scan (STEP-e SCAN LIST shapes, all gated populations)

### 2.1 What was read

| Population (step) | Source | Analysed |
|---|---|---|
| test262 (a, b, e) | pinned tar `/home/user/Broiler.VM/src/tests/conformance/pins/test262-ccaac100ff49d81e9ff47a75ff4c60e0bd3f262e.tar.gz`, sha256 f58ce79141529c9fa33592e22ff3ff0d83b83830ac8e372ecd32e1623db1c040 (= the manifest's `pin-test262-archive` line) | 53,510 `.js` under `test/` and `harness/`; 52,024 analysed as sloppy code: manifest rows (`conformance/parse/corpus.manifest` 1c534210) with goal script and a `sloppy` or `raw` variant, plus any file whose frontmatter flags carry neither onlyStrict nor module (step e), plus the 42 harness files. List of analysed paths, tar order, one per line: sha256 91e229b736a0d90645884024b694e5ace3119b0ba7a3ac52890bab5cf32ef32f |
| broiler-js / broiler-vm manifest inputs (a, b) | `/home/user/js-sjl155/conformance/parse/inputs/...` at R1 | 2,239 script rows with a sloppy variant |
| vec corpus (d) | `conformance/vectors/**/*.vectors` at R1, every `script:` line, and `prelude.js` | 111,409 script lines |
| probes (d) | `$REF/d/probes-bundle/program.js` (171 probes, each a string compiled as global eval code by `tt`) | whole file plus every string literal |
| B-1 probes (d) | `$REF/d/probes-b1/program.js` (86; = B1_PROBES `b1/inputs/b1probes-86`) | whole file plus every string literal |
| snippets (d) | B1_SNIPPETS `b1/inputs/snippets-d-82/*.js` | 82 |
| step c (and step b's tests) | test sources at R1 of `Broiler.JavaScript.Compiler.Tests`, `.Integration.Tests`, `.Parser.Tests` (step c) and `.Modules.Tests`, `.Portable.Tests` (step b's other projects): every `.js` file and every C# string literal (regular, verbatim, raw) holding `eval` or `arguments` | 291 files, 666 literals |

**Method.** One inline `python3 -I` pass: a JS tokenizer (strings, templates with `${}` nesting, comments, regex
literals by the previous token), bracket matching, and a function table (function declarations and expressions,
arrows with parenthesised or bare parameters and block or concise bodies, object and class methods). For each function
it records sloppiness (file or body directive, class body, enclosing), whether its parameter list holds `=` (parameter
expressions), and its own direct `eval(` calls in params and body (a nested function's or arrow's eval belongs to that
function, as the model's facts are per function). Block functions named `arguments` are placed by their innermost
enclosing brace (a function body or not). Every string literal holding `eval` or `arguments` was decoded and scanned
again as a program (to depth 2), so eval code and probe sources are covered. The scan's own test (four synthetic
sources) found each shape once. The output is `b1/c3a/scan-rb6c/scan-output.txt`, sha256
bcb004176a311a91e89691f7b6dfafc8a060d913218da81b70d4b010dd4bc4d9 (161 lines); nothing else was written there.

**Cross-check.** A second, independent regex pass over the tar (a `function`/arrow head with `=` in its parentheses
and a direct `eval(` in its brace-matched body but not in its parameters) found the same single test262 file.

### 2.2 The shapes as read in src-r4

- **C-2 (and its wider reach).** CreateFunction.cs L348-352 marks a sloppy function or arrow an eval-shadow boundary
  when `DirectEvalInParameters || DirectEvalInBody`, before its parameters are compiled (L354 on). `EntryReason`
  (Resolutions.cs L144-172, L157-158) names a function's Parameters scope SloppyDirectEval only for `DirectEvalInParameters ||
  (DirectEvalInBody && !HasParameterExpressions)`. So a reference R compiled in the parameter expressions of a
  boundary A whose eval is in its body only, and whose walk crosses A, finds A in `crossed` but not in the model's
  entries: CheckCrossedBoundaries throws (L307-311), and so does CheckHolderChain for a holder there (L390-395, via
  CreateHolderArguments L509-519).
  - **Read here, beyond C-2's wording:** the same check runs in M2's walk for every other name (VisitIdentifier.cs
    L29-109, `TryResolveEvalShadow`, which counts every boundary, non-arrow functions included). The exposure is
    therefore any sloppy **function or arrow** A with parameter expressions and a body-only eval. In A's parameter
    expressions, a reference must meet two conditions. First, its model answer must be Dynamic with a SloppyDirectEval
    entry: from an eval function or arrow nested in A's parameters, or from an enclosing one. Second, its binding must
    be found outside A. For `arguments` only arrow boundaries count (Resolutions.cs L468-469), and a walk that reaches a
    Script root returns null before any check (L458-459, L471-478).
  - The scan therefore lists **every** such A, of either kind, with what lies inside its parameters and around it.
- **SI-3.** ArgumentsChain breaks at an own eval shadow of `arguments` before adding that scope to `crossed`
  (L449-454; the add is L468-469), and for a Partial end only `crossed ⊆ expected` is checked. The ending boundary S goes uncompared.
  - Within one compile, S is missing from R's entries only when R sits in S's parameter expressions while S's eval is
    in its body only, which is the C-2 relation. For R in S's body, S's Function or Parameters entry is
    SloppyDirectEval whenever S is a boundary.
  - The SI-3 candidates are therefore a subset of the C-2 list: the C-2 boundaries with `arguments` in or under their
    parameter expressions [code reading].
- **SI-4.** `delete arguments` (an identifier delete) inside a holder arrow at program scope, or at eval code's top
  level (RB-6b-actions.log L61).
- **SI-6.** A block-level or switch-case `function arguments` declaration at Script or global-eval top level, with an
  arrow eval boundary or holder before it (RB-6b-actions.log L63). ArgumentsChain L462-464 classes such a block-scope
  binding (Function null, Parent not null) as global-backed.

### 2.3 Hits and their reading

| Shape | Population | Hits (scan-output.txt) | Reading | Predicted effect |
|---|---|---|---|---|
| C-2 boundary A (all kinds) | test262 | 1: T052239 `test/staging/sm/Function/function-name-method.js` (strict,sloppy), L15 `function testMethod(prefix, classPrefix="", prototype=false)` with a body eval | Its parameter expressions are the literals `""` and `false`. There is no reference there, no nested function and no enclosing function with an eval, so no Dynamic answer reaches the parameters and neither walk runs [code reading] | none: a\|K `accepted` as at c2r; b unchanged |
| C-2 boundary A | snippets | 2: `3a-48` L3 (arrow `(a = 1, g = () => a) => { eval("var a = 2"); ... }`) and `3a-49` L3 (the same as a function) | `g`'s `a` binds A's own parameter (static, no Dynamic answer). There is no eval or holder inside the parameters and no enclosing function. Both ran at c3a-dev3 without an exception (`1:1`, unmoved, `# exit=0`) [run] | none (both unmoved at d) |
| C-2 boundary A | inputs, vec, probes, B-1 probes, test projects | 0 | - | - |
| C-2 inner holder / inner eval function / outer eval scope | all | 0 (the scan's `inner` count for an arrow includes A itself; every C-2 line was read by hand) | - | no CheckCrossedBoundaries or CheckHolderChain throw: no a\|K, b\|unclassified or step-d/e exception |
| SI-3 | all | 0: none of the three C-2 boundaries has `arguments` in or under its parameters (`args-in-params=0`) | - | - |
| SI-4 (`delete arguments`) | test262 52, inputs 2, test projects 9 | Every line has `holder-in-chain=False`. They are identifier deletes inside non-arrow functions, top-level Script or eval-code `delete arguments` with no holder (regress-551763-1/-2, 11.4.1-4.a-16's eval string, staging sm/strict/10.6's eval strings), one strict arrow (T028301), and member deletes `delete arguments[i]` (Issue914Tests L56-64) | no holder arrow in any chain | none |
| SI-6 (`function arguments` at Script/eval top level, not at a function's top) | test262 5, test projects 1 | test262 5 are function **expressions** named `arguments` (`(function arguments() ...)`; prev token `(`: name-arguments-non-strict.js, name-arguments-strict-body.js, staging sm/strict/13.1.js eval strings). Issue912P3Char.cs L69 is an artifact of the scan: the C# source splits the program around `" + head + @"`, and in the real program the block sits inside `function()` | no top-level block or switch-case declaration exists; none has an eval arrow or holder (`eval-arrows=0 holders=0`) | none |

**Holders found (for the record, none in a C-2, SI-4 or SI-6 relation):**
- test262: three in `annexB/.../block-decl-func-skip-arguments.js` and one each in staging `block-scoped-functions-annex-b-arguments.js` and `regress-602621.js`. All are non-arrow functions, whose block `arguments` aliases the Arguments binding.
- vec: `semantics/annex-b/ab1/0005`.
- probes: one string, L201.
- B-1 probes: the ten `blockargs-*`/`rs2-function-block-arguments-eval` strings, L132-141. All MATCH at c3a-dev3, including `blockargs-parameter-named-arguments` and `blockargs-non-simple-parameter-named-arguments`, so MapArgumentsAlias does not throw for a parameter named `arguments`.
- snippets: 48.
- test projects: 15, among them the program-level holder arrows Issue912P3Char.cs L85 `ArrowBlockArgumentsStillHoists` and Issue971Tests.cs L52.
  - Their shape is snippet 3a-10's, which reads `function` inside the arrow at c3a-dev3, the tests' expected answer.
  - Both tests are named in predictions-vs-commit2 4.3 and pass at c2r.
  - SharedSyntaxBridgeTests.cs L79 is a Parser.Tests parse-only case. That project references no compiler assembly (csproj L24, L27).

### 2.4 Limits [inference]

- The scan is a tokenizer and a function table, not the library's parser. A program built at run time (an eval source
  passed through a variable, or a C# program built by concatenation, as Issue912P3Char L66-78 shows) is read only in
  its literal pieces.
- `HasParameterExpressions` was approximated by an `=` in the parameter list. A computed key in a destructuring
  parameter without a default is not counted. The second regex pass has the same limit.
- Terser forms (step e) are made at run time. They are read as their `original` shapes, as SP-33 did.

## 3. (xlv) key-form check, per step, against o3a-r4 as built

Set-up (run-step-v13.sh), read from records and code, not from config:
- `A3_PREV=b1/c2r`. Its label map ec12c563 is the identity, so the previous folders are `b1/c2r/<step>`.
- PREVC 5999dca4 comes from `b1/c2r/commit-id.txt` (cont line 395). o3a-r4's parent is R1. `docs_hops` (lib L287-321)
  walks R1 (docs only: `docs/evidence/sjl-15-001/...` and `docs/public-api.md`) and the merge 09a1ed65 (parents
  5999dca4 and 18345e2b; 258 paths, all under `docs/`; `b1/merge/merge-id.txt` d25d3e75 names it, cont line 437).
  Neither touches a STEP_INPUT_PATHS entry (as quoted by `b1/merge/paper-check-rb5-3.md` L63; `git diff --name-only`
  checked here).
- `freeze_at` at o3a-r4 finds all five frozen blobs, the 12-08 file included, and the Frontend unchanged
  (`b1/dev/c3a-dev3/freeze.txt`).
- PREV_RULE admitted-and-predicted, B1PROBE_RULE manifest and SNIPPETS_RULE dev-and-d (c2r `*/env.txt`).
  `STEPC_90A_COMMITS=1 1a 1b 1c 2 3a 3b` (c2r env.txt).
- 3a is in B1REF_COMMIT_ORDER: the 105a list's row `blockargs-arrow-non-simple-after 3a * manifest` passed
  `read_b1ref_list` at c2r-d, and devcheck's own call lists the order `1 1a 1b 1c 2 3a ...`.
- The comparisons are in check-step-v13.py: against `$REF` by `admitted()` (L565-571, loop L864-884); against c2r by
  `prev_judge` (L1000-1018; loop L978-989). Under admitted-and-predicted, a move against c2r is a NOTE only when its
  new answer was admitted against `$REF` and an allow row names (step, key, prev, now).

| Step | Key forms (extract L367-400) | 3a's code reaches it? | Predicted moves vs c2r | Status |
|---|---|---|---|---|
| a | `a\|P\|<id>\|<variant>`, `a\|K\|<id>\|<variant>`, answer `outcome\|type\|message` (L370-375) | P: the parse-corpus tool's P entry is `FastParser`/`ParseModule` alone (R1 `docs/evidence/sjl-12-001/tools/parse-corpus/Entries.cs` L46-63). No parser file is among the 12 paths: **no move**. K: `CoreScript.Compile` (Entries.cs L73-99). A new InvalidOperationException would read `crashed\|System.InvalidOperationException\|...`, a move from c2r's answer and a STOP. Section 2 finds no C-2/SI-3 shape. The other new throws (Resolutions.cs L128, L134, L162, L169, L218, L223, L251, L285, L418; SharedTreeWalk L55, L383) are design-3a 7.1's "predicted never to fire". The static kind guard (L50-57) already passed at every c3a-dev compile, and c3a-dev3 ran 82 snippets, 171 probes and 86 B-1 probes (eval code included) with 0 exception lines [run]. | 0 | as predicted |
| b | `b\|dump\|<id>\|<variant>` (parse, parser-sha256, pass, pass-sha256; L376-383); `b\|test\|<project>\|<test>` (L384; part D L934-938); `b\|unclassified\|<entry>\|<id>\|<variant>` two-field `outcome type` (L940-973); `b\|partc` (`$REF` only) | dump: FastParser plus `ForLoopPreparation.Prepare`. That file is not among the 12 paths and names FastCompiler only in comments (L18, L48, L786). **No move.** test: Compiler, Integration, Modules and Portable closure suites. Modules/Portable reference no changed internal (grep 0). The scan finds no shape. design-named holder tests as above. **No move** [inference]. unclassified: classify-ref-k lists J000072/J001979 sloppy (2 `$REF` NOTEs, admit 2135/2137, inside the 700). classify-prev-k compares c2r/a with c3a/a, equal at K, so **0 rows** and no `prev_judge` call. Classify-ref/classify-prev read P/dump only (L957). | 0 | as predicted |
| c | `c\|<project>\|<test>` outcome multiset (L386-387) | Compiler.Tests, Integration.Tests and Parser.Tests. Parser.Tests references no compiler. The scan of 666 literals finds no C-2/SI-3/SI-4/SI-6 shape. The program-level holder tests read as 3a-10 does (`function`). Timing under 90a. Gates outside the allow file: warnings against `$REF/c` (c3a-compile-3 0/0) and the timing rule. | 0 | as predicted; a fail-then-pass of the timing test is 90a's host timing, both failing stops |
| d | `d\|vec\|<id>` `verdict\|rendered` (L285-310); `d\|probe\|<id>` (L270-282); `d\|snippet\|<name>` sha256 of the normalised output (L392-394; `dev-and-d`, so judged); `d\|b1probe\|<id>` skipped in both loops (L850-853, L980-981), read from `probes-b1.txt` (L885-933) | see 3.1 | 29 snippet + 2 allowed | as predicted |
| e-eval-neg / e-annexb-neg / e-class-neg (for the record) | `e\|<path>\|<variant>`, status only (L396-399; message INFO L883-884) | Scan: no SI-4, SI-6, C-2 or SI-3 shape in the step-e files or the harness. SP-33 found no case (iii) | 0 | not taken (101a's stop at d comes first) |

### 3.1 Step d in detail (re-computed from records)

- **d|snippet (82 keys).** Hashing c3a-dev3's 82 outputs as step d hashes them gives these results:
  - Applied to c2r's own outputs, the same hash reproduces c2r's 82 rows, 82 of 82. Norm has nothing to replace: no
    snippet output holds a `/home` or `/tmp` path.
  - Exactly 29 keys differ from `b1/c2r/d/rows.tsv`, and the same 29 differ from `$REF`. At every snippet key c2r
    equals `$REF`.
  - `admit-v13.tsv` has no `d|snippet` row (its d rows are 128 probe and 37 vec). So each of the 29 is a `$REF` STOP;
    `ref_ok=False` then makes the c2r comparison a STOP too ("the new answer is not admitted", L1016-1017). That gives
    **58 STOP rows**, and no allow row could meet any of them (101a).
  - The 29: 3a-01, -02, -03, -04, -05, -07, -08, -11, -12, -13, -15, -16, -17, -18, -24, -25, -27, -32, -33, -34, -37,
    -42, -43, -44, -45, -46, -47, -51, and s12-blockargs. Their c2r rows are L258-L336.
  - Each dev3 answer equals its EXPECT/DECISIVE/DIAG value in `b1/c3a/expected-snippets-3a-dev.tsv`. 124a's pair reads:
    3a-24 L281 `function` -> `RangeError`; 3a-37 L294 `0` -> `RangeError`; both `# exit=0`.
  - The six undetermined snippets (3a-10, -21, -38, -41, -48, -49) and every 3b, c3b3 and other s12 snippet are unmoved.
  - **A step-d answer for any of the 29 that differs from c3a-dev3's is a further move: a stop to Q-155-85 under
    (xxxii)/(xxxiii), or joined to Q-155-7 if rb6c_facts' reading is taken.** 3a-24 and 3a-37 depend on stack depth,
    as 124a's [inference, medium] says.
- **d|probe (171).**
  - c3a-dev3's bundle answers, escaped as check-step escapes them, differ from c2r in exactly one key: `V015-FF5` `2` ->
    `1` (allow row 1).
  - They differ from `$REF` in 118 keys: c2r's 117 plus V015-FF5. Every one of the 118 is admitted by the re-typed
    `admitted()`, so they give 118 `$REF` NOTEs and no STOP.
  - The bundle program is unchanged since c2r (same `$REF/d/probes-bundle/program.js` input).
- **d|vec (111,377).** Not run before step d.
  - `semantics/scopes/ff5/0004`'s script is byte for byte V015-FF5's source:
    `function f() { var x = 1; (() => eval('var x = 2'))(); return x; } f()` (scopes.vectors L95; probes program L188).
    V015-FF5 answers `1` at c3a-dev3 [run].
  - Expected value: `$REF/d/engine-vectors.tsv` L37839, `value: f64:0x3FF0000000000000`.
  - When a classified divergence's value equals the expected value, the harness writes `match (divergence no longer
    holds)|<rendered>` (c2r engine-vectors L38059 / rows L38389, ee0097). So the new answer is exactly allow row 2's
    [inference from records].
  - It is admitted by 2149 (`glob:classified-divergence|*` -> `glob:match (divergence no longer holds)|*`).
  - The scan finds no C-2/SI-3/SI-4/SI-6 shape among the vectors. The one vec holder (ab1/0005) is a non-arrow function
    (Arguments alias). Every other vector is predicted unmoved by RB-6a's 7.4 scan [inference].
  - `$REF` NOTEs: c2r's 35 + ff5/0004 = 36.
- **d|b1probe (86).** No STOP is possible from these on c3a-dev3's evidence (`probes-b1.txt` 6a27f225):
  - **blockargs-arrow-non-simple-after:** `b1ref_row` gives `manifest` at 3a (list row `3a * manifest`). It reads
    MATCH `"function|fn"`, which is INFO (L907-913). Its moves against c2r and against `$REF` are INFO lines only
    (L927-933).
  - **ff2-arrow-destructured:** read against `$REF` (`1 * reference`). It is `undefined` = `$REF`, so INFO (L895-906).
  - **The other 84:** MATCH, with 0 DIFF.
- **Totals:** NOTE = 118 + 36 (`$REF`) + 2 (c2r: rows 1, 2) = **156**; STOP = **58**; rows = 111,716 (key set
  unchanged). Each allow row is used once, so there is no "not used" INFO line.

## 4. The allow file and commit-id.txt

**b1/c3a/allow-prev.txt (to be filed).** It is the two data lines of `rb6a/allow-prev-3a.tsv` (e0d478c3) alone, in
order, LF-ended: 361 bytes, sha256 fce74394c51a3db378323cf580326a8844346ce44129221c7dc972d8c920f0bf (computed here).

- **`load_allow` (L574-603), re-typed:** `ALLOW-FORM OK rows=2`. Each line has five tab fields. Its step is `d` (in
  STEP_LABELS) and its key begins `d|`. Previous and new answers differ, the design reference is not blank, and
  (step, key, prev) is unique.
- **Columns and lookup:**

  | Line | Key | prev = c2r | prev = `$REF` | new | admitted (`pair_ok`/`cell_ok`) | `prev_judge` lookup (L1010) |
  |---|---|---|---|---|---|---|
  | 1 | `d\|probe\|V015-FF5` | `b1/c2r/d/rows.tsv` L218 `2` | `$REF/d/rows.tsv` L218 `2` | `1` (c3a-dev3 answers L133) | admit-v13.tsv:2259 `*` / `exact:1` | hits `("d", key, "2", "1")` |
  | 2 | `d\|vec\|semantics/scopes/ff5/0004` | L38178 `classified-divergence\|value: f64:0x4000000000000000` | L38178, equal | `match (divergence no longer holds)\|value: f64:0x3FF0000000000000` | :2149 | hits |

  Neither answer holds a backslash, tab or CR, so `esc` leaves both unchanged.
- **Listing proof (run-step L163-168):**
  - The allow file must be HASHCHECK OK and of the allow form at every step's start (L163-164). It must also be in a
    recorded cont list by the commit's first launch.
  - That launch is the first `start` line whose `out=` begins with `<abs>/b1/c3a/` (L165).
  - `b1/logs-v13/launch-events.log` holds **0** such lines today. The compile checks and c3a-dev1..3 were launched with
    other out paths (`b1/dev/c3a-dev*`) or outside launch-v13.
  - So the first is c3a-a's own start, and listing the file before c3a-a meets the rule. The scan folder
    `b1/c3a/scan-rb6c/` and this file are not step folders. `b1/c3a/{a,b,c,d}` and their `-35c` siblings are absent
    today (L41-43).

**b1/c3a/commit-id.txt.** It is e0cb9676, cont line 632, 44 bytes: `3a TAB 5f29310febd6af69c74d0ea2c8cd5879475a066f LF`.
- run-step reads it as follows:
  - L76: FID = field 1 = `3a`.
  - L80-91:
    - HASHCHECK;
    - exactly one non-empty line;
    - field 2 = the commit;
    - B1_COMMIT_ID, if set, must be `3a`;
    - FID = CID;
    - `3a` is not in NOT_MADE_IDS (92a: 1b, 1c).
  - L99: the B1REF order holds 3a.
  - L132: docs_hops with id 3a (DOCS_HOP_IDS: "the merge and R1 before 3a", lib L289-291).
- commit-candidate L70-73 reads the same fields. It is not reached in this stage.

## 5. Gates outside the allow file (not stops on paper)

- **Warnings** against `$REF`'s same step:
  - c3a-compile-3 built JavaScript, Compiler.Tests, Parser.Tests and Integration.Tests at 0 warnings and 0 errors.
  - Vectors.Tests, Modules.Tests and Portable.Tests were not in that build. None of their sources is among the 12 paths,
    and none names a changed compiler internal.
- **Part D:** every closure-suite test must pass at b. This is predicted as at c2r.
- **Timing (c):** 90a.
- **B-1 probes:** see 3.1.

## 6. Owner question

None drafted. No scan hit or key moves outside the prediction at a, b or c. At d nothing moves beyond the 29 designed
snippet keys and the two allowed rows, and both rows can be written in a form v13 accepts. NEXT_Q stays Q-155-85.
Q-155-7, the named question 101a sends the step-d stop to, is the stage's to draft from the observed answers once c3a-d
is seen. Two cases go to Q-155-85 (or join Q-155-7 per rb6c_facts) the moment they are seen, and no allow row is added
after a run is seen:
- any move at a, b or c;
- any move at d beyond the 29 plus the two allowed rows, or one of the 29 whose answer differs from c3a-dev3's.

## 7. Recorded readings (not stops)

1. The C-2 exposure is wider than C-2's wording. M2's own walk (VisitIdentifier.cs L56-109) runs the same check for
   every name, through non-arrow boundaries too. The scan listed every boundary of either kind with a body-only eval
   and parameter expressions, so the wider shape is covered. Only the three readings in 2.3 exist.
2. The step-a and step-b K predictions for the other new throws rest on design-3a 7.1's trace and on c3a-dev3's runs,
   not on a K run over the corpus. Step a is the first such run.
3. Step c's population and step d's vectors are not measured on o3a-r4. The no-move predictions there rest on the
   scan and on the readings above.
