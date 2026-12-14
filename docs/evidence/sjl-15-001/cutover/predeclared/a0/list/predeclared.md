# SJL-15.5's predeclared list of expected differences (stage A-0, item 7)

**Written:** 2026-12-03, at Broiler.JS `783e57592d09ac4410a169de6300fb8b7c9e7400` and Broiler.VM
`2e41affbd2bcb20e09823f260764af64671596b1` (both fetched today; neither moved), read with `git show` only. It is
written **before any SJL-15.5 run, scratch run or scratch comparison**: no branch `sjl-15-5` exists, nothing of
SJL-15.5 has been built or run, and A-2's reference run has not been taken. **No run of bundle `sjl-15-001`'s rule at
SJL-15.5's base or after commit exists** (parts A, C, D, E, H, I, J); the bundle's retained runs of part B at the ten
model commits and of parts F and G at `159fd811` exist and were seen. This list is no run: it decides nothing and
classifies nothing (`R:81-83`). *(Revised the same day on a verifier's findings, before any SJL-15.5 scratch run; the
first version is kept as `../fix/predeclared.v1.md`.)* **Seen before it was written:**
the reader notes `SCRATCH/sjl-rest/sjl155plan/rule.md` (SHA-256 `d04e95d4...`), `code.md` (`b7c37ba3...`) and
`ledger.md` (`d2ca9cd0...`), the plan `plan.md` (`5cffb635...`) and `plan-settle.md` (`dd1f89d6...`); SJL-15.2 stage 8's
check 3b and its bound note (scratch, `SCRATCH/sjl-rest/js-s158/`, `js-s158-3b/`), whose outputs seed part C below; the
retained runs of earlier bundles that the records hold. Owner's answers in force: 1 to 41h of
`SCRATCH/sjl-rest/common-rules-1118.md`.

**How it is used (plan.md section 3, A-3 and B-2).** Every difference an SJL-15.5 scratch comparison or rehearsal
shows must be an entry here, by part, class and row. A difference outside it **stops the step and is reported**; the
list is not rewritten after a comparison is seen (owner's answer 20: a list rewritten after the results is a reading
the owner reserves). An entry is what a move **may** be, never a claim that it happens. Its SHA-256 and UTC time are
logged before A-2's reference run (A-0 item 10).

**Keys.** Records at `783e5759`: `R` = `docs/evidence/sjl-15-001/decision-rule.md`; `C1T`, `CTT`, `CET` =
`.../corrections/{corrections,class-t,class-e}.tsv` (blobs `ec2a309a`, `60724762`, `4c43de3e`); `COR` =
`.../corrections.md`; `COL` = `.../correspondence-broiler-js.md`; `CS` = `.../inputs/closure-suites.txt`; `PA` =
`.../probes/answers.tsv` (blob `8df1d114`); `DIV` = `scripts/conformance/semantics-divergences.txt` (blob `e44c1086`);
`DISP` = `.../dispositions.md`. K1-K12 are `code.md` section 3's flagged differences; K13, K14 are `plan.md`'s (A-0
item 7). The tables beside this file are written by `scripts/make_lists.py` (from git-extracted files) and by shell
joins (part C's seed): `rows.tsv`, `part-c-p-moves.tsv`, `part-e.tsv`, `probes.tsv`.

## 1. Classes by row (all parts)

[`rows.tsv`](rows.tsv): **57 rows**, each with the classes `C1T`, `CTT` and `CET` give it and the parts whose admitted
classes name those classes. The rule admits C1 at parts A (`R:91`), C (`R:123`), D (`R:136`) and E (`R:156`); T at A
(`R:92`), C and D; E at C and D; M at C and D (`R:56-57`; part A has no M, `R:90-94`). In brief:

| Class | Rows | Source |
|---|---|---|
| E | 50 rows: every `semantics` row this engine checks in a compiler stage, with its site at `6fda6ca4` | `CET:5-54` |
| T | 36 rows: the `Visit*`, `DirectEvalSupport` and `SyntaxValidation`+`DirectEvalSupport` rows | `CTT:5-40` |
| C1 | 18 rows: EE0021, EE0054, EE0138, EA0008 (checked nowhere); EE0076, EE0077, EE0104, EE0105, EE0119, EE0120, EE0131, EE0139, EE0152, EE0153 (another error, or no answer within the bound); EA0007 (V046), FF4 (V010), FF5 (V015), NE1 (V039, V041, V042) | `C1T:5-22` |
| M | any refusal at one entry point refused at both commits with the same type and another message, listed in the generated message table with both texts | `R:56-57`; `COL:61` (EE2) |

A C1 difference that no row explains "is a finding against the correspondence and a regression" (`R:55`).

## 2. Part A (test262 per path; `R:85-97`)

- **C1** by the 18 rows of `C1T`; **T** by the 36 rows of `CTT`; no C3, no C5, no M (`R:90-94`).
- **Paths:** none can be named now. B-2's mandatory local test262 (`run_test262.py`, original and terser, at both
  archives) names every C1 path and variant for the changelog (PR-155-19); a path B-2 shows that no row explains is a
  stop.
- **No move expected** for sjl-14-001's rev-for-of and rev-minifier rows: both commits are after W2, so each reads alike
  at both (inference, `rule.md` section 3).
- **K1** (AB1's script-decl-lex-collision.js and its forms), **K13** and **K14** at part A: no row (section 7).

## 3. Part C (the parse corpus across the cut-over; `R:114-127`)

**3.1 P accepted to refused (the check-3b seed).** [`part-c-p-moves.tsv`](part-c-p-moves.tsv): **698 input variants
(365 inputs): 333 strict, 333 sloppy, 32 module**, each with its candidate rows and their classes. They are SJL-15.2
stage 8's check 3b's accepted-to-refused lines (2,488 in all, `check3b.txt`: "accepted-to-refused 2488 within bound
2468", "faults 20") in the variants bundle `sjl-12-001`'s tool runs, mapped to rows: 685 by the bound's candidate rows
(`expected-a2r-bound.tsv`, SHA-256 `93a3c9da...`, "candidates, not the one row") and **13 by their exact row** (answer
20's lines; `diagnostics.tsv`, `a836c82b...`): T037840, T037841, T037842 (module), T048863, T048869, T049556, T049562
(strict and sloppy) by **EE0054** (C1 only, `C1T:6`), and T041636, T041638 (module) by **EE0171** (E, T). The other
1,790 check-3b lines are eval-flag variants E0-E7, which part C never reads ("eval-flags repeats once per flag set;
only Broiler.VM reads it", `TOOL/Manifest.cs:63`), among them answer 20's 7 E6 lines (EA0005). Check 3b moved no raw
or json line, and no line from refused to accepted.
- **Why this seeds part C** (inference, PR-155-6): at the base P is the bridge's parse with the model off, which is the
  library's parse that check 3b read with the member off; after, P requests the model, which check 3b read with the
  member on. A P move outside these 698 lines, or a first diagnostic outside the line's candidates, is a stop.
- **The seed's limit: it was read in configuration V, not in P's request.** Check 3b's digest header reads "295795
  parses in configuration V" (`SCRATCH/sjl-rest/js-s158/checks/digest-20e53654/run-m.tsv.gz`, first line), and V is
  "every proposal flag off, no lexer extension, ... the nesting parameter at Broiler.VM's default ... - Broiler.VM's
  request" (`docs/evidence/sjl-13-001/decision-rule.md:41-43` at `783e5759`). P's request is Broiler.JS's
  (`Broiler.JS/Broiler.JavaScript.Parser/Bridge/SharedSyntaxBridge.cs:47-48`, `:149-195`: decorators, auto-accessors,
  `import.source`/`import.defer` calls, `LexerExtensions.DecimalSuffix`, `ParseLimits.Default`), close to
  configuration J (`sjl-13-001` `decision-rule.md:43-47`). So an input V refuses and P accepts (a decorator, an
  auto-accessor, an import-phase call, the `m` suffix, a deeper nesting) was refused both ways in check 3b, and a
  model-on refusal of it at P has **no seed line**. Such a move is outside this list as hashed: it stops the step and
  is reported (conditional Q-155-7, or Q-155-10 at B-2). Whether a configuration-J reading should seed the list
  before A-3 is named for the owner in A-0's report; this list does not take one.
- **Expected class per line:** E where the row is in `CET` and K refuses at both commits; T where the row is in `CTT`
  and K raised it late or not at all at the base; C1 where the row is in `C1T` (rows EE0054 and EE0138 are C1 only);
  the K outcome at the base decides between them, and no run of it exists.
- **Rows reached** (lines per candidate row, a line counted under each of its candidates; `work/part-c-rows-count.tsv`):
  EA0003 32, EA0004 252, EA0009 199, EE0015 252, EE0018 2, EE0054 11, EE0058 68, EE0059 13, EE0074 32, EE0075 32,
  EE0076 252, EE0077 252, EE0081 26, EE0082 68, EE0093 252, EE0102 32, EE0103 32, EE0104 252, EE0105 252, EE0106 252,
  EE0117 32, EE0118 32, EE0119 252, EE0120 252, EE0121 252, EE0124 252, EE0126 252, EE0130 118, EE0131 252, EE0136 26,
  EE0137 68, EE0138 118, EE0139 252, EE0142 252, EE0150 32, EE0151 32, EE0152 252, EE0153 252, EE0162 278, EE0165 26,
  EE0166 68, EE0167 199, EE0170 8, EE0171 3, EE0172 278, EE0175 26, EE0176 68, EE0177 199, EP0017 32, EP0018 252.
  These are counts of a scratch reading of a library rehearsal, for scale only; no record carries them.

**3.2 P refused at both, message moved.** **T041624 module**: check 3b's one refused-both line whose digest moved,
first diagnostic EE0168 (`scope.lexical.duplicate`) member off and EE0170 (`module.export.duplicate`) member on (the
bound note's last paragraph). Class **M** at P, listed in the generated message table.

**3.3 K.** No line list is possible without a run. By row: **K accepted to refused**, C1 (`C1T` rows checked nowhere:
EE0021, EE0054, EE0138, EA0008) or T (a `CTT` row this engine raised only as a body is compiled, which K's compile
need not reach); **K crashed to refused**, C1 by the "another error" rows (EE0076, EE0077, EE0104, EE0105, EE0119,
EE0120, EE0139, EE0152, EE0153); **K refused at both, message moved**, M (`R:56-57`; `COL:61`). **No K move from
refused to accepted**, but under K4's reading (section 7).

**3.4 The dumps.**
- **"`parser-sha256` unchanged for every input accepted at P at both commits."** Any field added to a bridged node
  moves every `parser-sha256` (the dump "reads non-public fields", `TOOL/README.md:7`), and no class admits it; A-3
  holds any node map outside bridged nodes' fields (plan.md commit 1).
- **The pass column** (owner's answer 41c): for every input variant accepted at P at both commits, the base's `pass`
  `prepared` with its `pass-sha256`, and the after's `absent` with `-`, under the dated file that carries answer 41c
  (`texts/decision-rule-revised-2026-12-03.md`, its section "What changed", item 1). A base `pass` of `threw` is not
  in its words (named in that file, not admitted). The tool's header field `for-loop-pass` moves from `found: ...` to
  `absent: ...` with it, and the part C classifier admits the column move only with those two headers.
- An input accepted at the base and refused after has no dump after: its difference is its outcome's (3.1).

**3.5 Unmoved.** `ModuleSourceAnalysis`, dynamic functions (`CheckDynamicFunction`) and the token-chain facades
(PR-155-6); the manifest digest; every raw and json variant; a crash's message (any K or P crash whose message moves is
unclassified: `R:122` compares the message, and no class admits it), among them K's eight `import.meta` crashes at
`159fd811` (T036092, T037823-T037825, T037827, T037834, T037835, T053035, module).

**3.6 The eval-flag lines (never part C; mapped to rows for parts A, E and the probes).** Check 3b's other 1,790
accepted-to-refused lines are eval-flag variants E0-E7 (`work/a2r-mapped.tsv`, columns id, variant, classification
expectation, candidate rows): **1,726 `eval-as`** lines, whose candidates the bound gives by group (988 lines:
EA0004, EE0015, EE0076, EE0077, EE0093, EE0104, EE0105, EE0106, EE0119, EE0120, EE0121, EE0124, EE0126, EE0131,
EE0139, EE0142, EE0152, EE0153, EE0162, EE0172, EP0018; 14 lines: the same less EE0162 and EE0172; 472 lines: EE0130,
EE0138; 100 lines: EA0003, EE0074, EE0075, EE0102, EE0103, EE0117, EE0118, EE0150, EE0151, EE0162, EE0172, EP0017; 8
lines: the same less EE0162 and EE0172; 96 lines: EE0058, EE0082, EE0137, EE0166, EE0176; 32 lines: EE0058, EE0081,
EE0082, EE0136, EE0137, EE0165, EE0166, EE0175, EE0176; 16 lines: EE0058, EE0059, EE0082, EE0137, EE0166, EE0176);
**57 `eval-stage`** lines, for which check 3b's expectations name no candidate row ("no row for an eval-as or
eval-stage line", `SCRATCH/sjl-rest/js-s158/expected-moves.txt:42-43`); and the **7 E6 lines** outside the bound (K8,
EA0005). They bear on part A's eval-code tests, part E's 69 `DirectEval` vectors and the eval probes, where the same
rows' classes apply (sections 1, 2, 5, 6): a move there by a row of these candidate groups is the row's class; an
eval-stage line gives no row, so a part A, part E or probe move that only such a line would explain is a stop. These
are counts of a scratch reading, for scale only.

## 4. Part D (the closure-sensitive suites; `R:129-146`)

- Population: `CS`'s 19 classes (blob `8a8cf6c7`, each file byte-identical at `783e5759` to its recorded SHA-256), and
  `DirectEvalStrictnessAndHeritageTests` if the dated file carrying PR-155-15 is filed
  (`texts/decision-rule-revised-2026-12-03b.md`, matter 1).
- **Expected: every test passes at both commits, none deleted.** A revised test is admitted only where its assertion
  is of an outcome a `C1T`, `CTT` or `CET` row moves, listed with its diff, class and row (`R:136`). By subject alone
  (not read; inference), the classes where a C1 or T row could reach an assertion are Issue914ArgumentsParamVarEnvTests
  (FF4), DirectEvalClosureScopeTests (FF5), ClassFieldInitializerEvalSuperTests and
  Issue814DerivedConstructorEvalSuperTests (the super rows in eval code, C1 or T).
- **K6:** a `FreeNameScanTests` assertion that moves under a facade over the model is no row: conditional Q-155-8.

## 5. Part E (the `semantics` vectors at engine level; `R:148-160`)

[`part-e.tsv`](part-e.tsv): **34 vectors**, every `broiler-js` line of `DIV` at corpus revision 45 (`DIV:30-34`,
`:43-70`, `:82`; "Broiler.JS's 34 lines stay ... their record is SJL-15.5", `DIV:94-96`), each expected
**classified-divergence at the base and match after**, C1 of part E "listed with its row of the correspondence"
(`R:156`): row EE1 31 (16 with the reason `js-ee1-eval`, class T of `CTT`; 15 of `C1T`: `js-ee0054` 2, `js-ee0138` 3,
`js-ee1-eval-hang` 1, `js-ee1-eval-host` 8, `js-ee1-eval-typeerror` 1; corrected after a verifier from "32 (16, 16)",
which summed to 35), FF4 1
(`scopes/ff4/0002`), FF5 1 (`scopes/ff5/0004`), DE3 1 (`scopes/ea0007/0005`); each divergence line then retired by the next corpus
revision to retire (`R:156`). **Every other of the 220 vectors: no move** (match at both).

## 6. Probes (no part of the rule; A-3 and B-2 checks)

[`probes.tsv`](probes.tsv): **89 probes** whose Broiler.JS answer at `6fda6ca4` differs from the specification's
(`PA`'s `matches` column `x`), each expected to give the specification's answer after: **83 timing probes** (row EE1;
48 of `CTT`+`CET` rows, 29 of `C1T`+`CTT`+`CET` rows, 6 of `C1T` rows alone, EE0054 and EE0138) and **6 value probes**:
V010 (FF4, `"2,2"` -> `"2,1"`), V015 (FF5, `2` -> `1`), V039, V041, V042 (NE1, `""` -> `"f"`, `"a"`, `"x"`), V046
(EA0007, `undefined` -> SyntaxError). **The 82 other probes: no move in outcome or error type.** But **39 of them
record a Broiler.JS refusal's message** (`PA`'s `broiler_js` column "THROWS ... SyntaxError: <text>", `matches` not
`x`): 24 of row LB1 (the T group's jump probes), 9 of EE1 (T004-T006, T076, T115, T116, V050, V052, V053), 5 of PN1
(T112-T114, T117, V036) and 1 of EA0007 (V047) (`../fix/probe-msgs.tsv`, from `PA` extracted by `git show`). After
SJL-15.5 these refusals come from the model through the message table PR-155-5 moves, whose changed texts are class M
at part C (`R:56-57`). **Each of the 39 may move in its message text only, same SyntaxError at the same point, listed
with both texts as class M lists them**; a move of outcome or type is a stop. (A verifier counted 34, the T group
alone; the five V probes record messages too.) Window 1's probe sets
(`SCRATCH/sjl-rest/w1/s03/verify/probes/` and later), run at A-2 for reference: **no move** but under K14.

## 7. The flagged differences (K1-K14)

| K | What (`code.md` section 3; K13, K14 `plan.md`) | Entry |
|---|---|---|
| K1 | AB1: an arrow's parameter, an arrow with non-simple parameters, a later lexical declaration; test262 `annexB/language/global-code/script-decl-lex-collision.js` fails at W2's base (`SL:4314-4325`) | **no row** (`C1T` has no AB1 row) |
| K2 | PN1: a `case` clause's references; the member form's place (`SL:4047-4058`) | **no row** (not E: K accepts at the base) |
| K3 | MR1: a destructuring-bound duplicate export refused only after; first refusal EE0170 (`SL:4598-4605`) | **no row** for the duplicate; the first-refusal move is M |
| K4 | DE3/EA0007: a destructuring catch parameter's name; a nested `var` in eval code (`SL:4442-4449`) | C1 EA0007 (`C1T:19`) and T EA0007 (`CTT:37`) under PR-155-21 [S]; else **no row** |
| K5 | FF5: `(eval)(...)` as a direct call (`SL:4190-4192`) | **no row** beyond FF5's arrow (V015) |
| K6 | FC1: `FreeNameScan`'s answers against the model's (`SL:4717-4726`) | part D: conditional Q-155-8 |
| K7 | NE1: other forms (JSC-238; `[(a) = function () {}] = []`) (`SL:4711-4717`) | **no row** beyond V039, V041, V042 |
| K8 | The 7 E6 lines of answer 20 (EA0005) | never part C (section 3.1); EA0005 E and T (`CET`, `CTT:36`) elsewhere; EA0005 against `sjl-13-001`'s `accepted` named, not asked (`OIP:30`) |
| K9 | `ForLoopPreparation` and the tool's pass column | answer 41c's dated file (section 3.4) |
| K10 | `BJS0002`'s `NoWarn` and the tool's build | no difference if the tool builds; a failed build voids part C (PR-155-9) |
| K11 | `SharedSyntaxBridgeTests`' "left for SJL-15.5" comment (`SL:4066-4069`) | records; no class |
| K12 | Stale site cells (`CET`'s `js_site`, `COL`'s MR1 and PN1 sites; `SL:4063-4065`, `:4606-4611`) | records; no class |
| K13 | The eval-time `DirectEvalSupport` checks `DISP:26` deletes (e.g. `IsRestrictedDeclaration` for `var arguments` in a parameter-initialiser eval, `C/DirectEvalSupport.cs:736-748`, `:824-836`), seen only in test262, part E's 69 `DirectEval` vectors and probes | **no row** for a move none of `C1T`, `CTT`, `CET` reaches |
| K14 | The block-function `arguments` family of answers 32-34 (q01, q02, q04; x02, x05-x08, y03, y04, y06; z01-z14), on Broiler.JS's compiler | **no row**; expected no move |

A move under a K marked **no row** stops the step and is reported; it is conditional owner question Q-155-7, asked in
answers 26-31's form when shown (plan.md section 6). Nothing here decides it.

## 8. Sizes by part

| Part | Entries |
|---|---|
| All | 57 rows by class (`rows.tsv`) |
| A | 18 C1 rows, 36 T rows; paths at B-2 |
| C | 698 P accepted-to-refused input variants (365 inputs; seeded in configuration V, section 3.1); 1 P message move (T041624 module); K by row; the `parser-sha256` item; the pass-column item (answer 41c); crash messages unmoved |
| Eval-flag lines | 1,790, never part C: 1,726 eval-as by candidate group, 57 eval-stage with no row, 7 E6 (K8), bearing on A, E and the probes (section 3.6) |
| D | 19 classes (+1 under PR-155-15): no failing test; revisions by row only |
| E | 34 vectors to match; 186 unmoved |
| Probes | 89 to the specification's answer; 82 unmoved in outcome and type, 39 of them with a message that may move (class M's form); window 1's sets unmoved |
| K | 14 flagged, 8 of them "no row" (K1, K2, K3, K5, K7, K13, K14, and K4 without PR-155-21) |
