import sys
sys.path.insert(0, "/tmp/claude-0/s/800530948112/scratchpad/fixer-rb2c/edits")
from lib import Doc
d = Doc("/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb2c/design-3b.md")

# ---- section 6
d.rep("""declarations) beside 3a's walk (linear). **No term is worse than n log n** in general: the sort is O(r log r) in the
references r, each lookup O(log r), the alias scan O(a) per Global answer with a the Script's alias count (0 in the
test). Recorded takings:""",
"""declarations) beside 3a's walk (linear). **The terms**: the sort is O(r log r) in the references r, each lookup
O(log r), and the alias scan O(a) per Global answer with a the Script's alias count (the sketch's list scan), so
**O(r log r + r·a)** in all, O(n²) at worst (a Script with n block-function aliases and n global references); in the
timing test r = 0 and a = 0. 17.8's "no term worse than n log n" therefore does not hold in general [corrected at
RB-2c's review]; a hash set of the alias names (O(1) per Global answer) is carried with R-3b-4 to B-1c2b (3.5, not taken
(c)). Recorded takings:""")

# ---- section 7.1
d.rep("""`rb2c/snippets-3b/`: **23** snippets, each a Script printing one line `<name> => <value>` (devcheck-v13.py's form),""",
"""`rb2c/snippets-3b/`: **27** snippets (23 before RB-2c's review, which re-labelled `3b-04`, renamed `3b-09` and added
`3b-14` to `3b-17`), each a Script printing one line `<name> => <value>` (devcheck-v13.py's form),""")
d.rep("""text `"<name> => <value>\\n# exit=0\\n"` for 3b and 3a), `MANIFEST.sha256` (the 23 `.js` files, run-step-v13.sh's form)
and `SHA256SUMS` (all 26 files).""",
"""text `"<name> => <value>\\n# exit=0\\n"` for 3b and 3a), `MANIFEST.sha256` (the 27 `.js` files, run-step-v13.sh's form)
and `SHA256SUMS` (all 30 files).""")
d.rep("""| C: the ten c3b3 snippets, by name | `c3b3-01-alias-direct-block` ... `c3b3-10-alias-typeof-before-and-after` | the B-1c2s judge's table (report l. 120-131), the writer's two additions, the fixer's CS3 and the verifier's check 3; texts re-derived from their one-line descriptions and recorded rows; c3b3-09's program is the one the cause-soundness review quotes (report l. 235), put in v13's answer form |
| R: counterparts of the lost `b1/c3b/snippets` by role | `3b-01` to `3b-13` | the roles and answers the surviving texts give (7.2), the section-17 mechanisms, B.3.2.2, EvaluateCall, the merged step-c test `Issue921EvalWithOrderingTests` |""",
"""| C: the ten c3b3 snippets, by name | `c3b3-01-alias-direct-block` ... `c3b3-10-alias-typeof-before-and-after` | the B-1c2s judge's table (b1c2s partial L120-131), the writer's two additions, the fixer's CS3 and the verifier's check 3; texts re-derived from their one-line descriptions and recorded rows; c3b3-09's program is the one the cause-soundness review quotes (b1c2s partial L235), put in v13's answer form |
| R: counterparts of the lost `b1/c3b/snippets` by role | `3b-01` to `3b-13` | the roles and answers the surviving texts give (7.2), the section-17 mechanisms, B.3.2.2, EvaluateCall, the merged step-c test `Issue921EvalWithOrderingTests` |
| V: the RB-2c review's shapes [S] | `3b-14` to `3b-17` | the model-soundness lens's shapes s4 (`3b-14`, which takes d2-18's inferred role), s8 (`3b-15`) and s3 (`3b-17`), and the predictions lens's control of eval code's `this` (`3b-16`) |""")
d.rep("""**DECISIVE** (read first at D1, the fix's controls first as the B-1c2s draft's decision 7 ordered them): `c3b3-01`,
`-06`, `-05`, `-04`, `-10`, then `3b-02`, `3b-04`. **DIAG**: `c3b3-09` (fields 2-3 unpredicted), `3b-10` (a kept wrong
answer). Every other row EXPECT.""",
"""**DECISIVE** (read first at D1, the fix's controls first as the B-1c2s draft's decision 7 ordered them): `c3b3-01`,
`-06`, `-05`, `-04`, `-10`, then `3b-02`, `3b-14`. **DIAG**: `c3b3-09` (fields 2-3 unpredicted), `3b-10` (a kept wrong
answer), `3b-17` (R-3b-13, unpredicted at 3b). Every other row EXPECT.""")

# ---- section 7.2
d.rep("""| 3b-02 | DECISIVE control, `true:fn` at c3b2-dev1 (l. 116) | `3b-02-eval-call-under-with-this` (shape this stage's: EvaluateCall's WithBaseObject; not written from any window-1 name) |""",
"""| 3b-02 | DECISIVE control, `true:fn` at c3b2-dev1 (l. 116) | `3b-02-eval-call-under-with-this` (shape this stage's: EvaluateCall's WithBaseObject; not written from any window-1 name). **Disclosed** [S, RB-2c review]: its output form (`tag: 'fn'`) was chosen to equal the lost 3b-02's recorded `true:fn`, which is also 79a's 3b answer for the window-1 row `w15-eval-call-with` ("false:false to true:fn"), the same "eval call under with" mechanism; the lost 3b-02 may itself have been w15's counterpart. This snippet's 3a answer, `false:undefined`, differs from w15's `false:false` |""")
d.rep("""| d2-18 | a D2 snippet; `object` at 3a, `number` at 3b (79a; l. 117) | `3b-04-eval-arguments-under-with` (role inferred from M3/M7's words) |""",
"""| d2-18 | a D2 snippet; `object` at 3a, `number` at 3b (79a; l. 117) | `3b-14-arrow-eval-arguments-captured-with` (role inferred from M3/M7's words; `3b-04`, first written for it, is a control since the base already answers `number` there, 3.4 item 3) |""")
d.rep("""Not written [S]: no counterpart of 79a's window-1 rows `w06`, `y03`, `w15` (the 89a dated text: no new snippet "is a
re-writing of a window-1 program from its surviving name or text"; 102a reversed that for y04 alone); Q-155-61 asks.""",
"""`3b-15` to `3b-17` have no lost counterpart (the review's shapes, 7.1).

Not written [S]: no counterpart of 79a's window-1 rows `w06`, `y03`, `w15` (the 89a dated text: no new snippet "is a
re-writing of a window-1 program from its surviving name or text"; 102a reversed that for y04 alone), with `3b-02`'s
coincidence with w15's answer disclosed above; Q-155-61 asks.""")

# ---- section 7.3 table
d.rep("""| **3b-04-eval-arguments-under-with** | `number` | `object` [inference, medium] | `number` | `number` | **toward** |""",
"""| 3b-04-eval-arguments-under-with | `number` | same [code: the base reads the with object] | same | same | unmoved (control) |""")
d.rep("""| 3b-09-host-argument-names | `1:number` | same | same | same | unmoved |""",
"""| 3b-09-function-ctor-params-static | `1:number` | same | same | same | unmoved (Static parameters) |""")
d.rep("""| 3b-13-with-eval-property-is-real-eval | `-1` | same [inference] | same | same | unmoved |
""",
"""| 3b-13-with-eval-property-is-real-eval | `-1` | same [inference] | same | same | unmoved |
| **3b-14-arrow-eval-arguments-captured-with** | `number` | `object` [inference, medium] | `number` | `number` | **toward** |
| 3b-15-outer-with-function-eval-arguments | `object:object` | same [code] | same | same | unmoved (gate control) |
| 3b-16-with-eval-this-unchanged | `false:true:number` | same [inference, high] | same | same | unmoved |
| 3b-17-bridge-only-alias-global-eval (DIAG) | `?:?` (unpredicted) | `function:2` [inference] | `function:2` | `function:2` | unpredicted (R-3b-13) |
""")
d.rep("""**Totals** (23): **3 designed moves against 3a, all toward** (`3b-02`, `3b-04`, `3b-08`), 20 unmoved (two DIAG). node
v22 equals the edition on every row (no block function named `arguments` here); `3b-10` is a known wrong answer kept at
3a's lowering. Against the reference: the same 3 (commits 1 to 3a move none of these [inference: none changes a Global
answer's route, the eval callee under `with` or the fold]).""",
"""**Totals** (27): **3 designed moves against 3a, all toward** (`3b-02`, `3b-08`, `3b-14`; `3b-14`'s 3a answer an
inference, medium: if 3a already answers `number` there it is unmoved and the count is 2); 23 predicted unmoved (DIAG
`c3b3-09` and `3b-10` among them, in their predicted fields); `3b-17` (DIAG) unpredicted at 3b (R-3b-13). node v22
equals the edition on every row (no block function named `arguments` here); `3b-10` is a known wrong answer kept at
3a's lowering. Against the reference: the same 3 (commits 1 to 3a move none of these [inference: none changes a Global
answer's route, the eval callee under `with`, eval code's `arguments` or the fold]).""")
d.rep("""are all unmoved against 3a by design. 3a's own 51 snippets, RB-1b's `snippets-1-2/` and y04's eight (102a) also run at
3b's step d:""",
"""are all unmoved against 3a by design. 3a's 43 snippets plus y04's eight (`3a-01` to `3a-08`, 102a; the 51 files of
`rb2b/snippets-3a/`) and RB-1b's `snippets-1-2/` also run at 3b's step d:""")

# ---- section 8
d.rep("""| `rs3-host-argument-names` | `"1:number"` | host argument names keep storage; `undefined` as a parameter is not folded (M6) | `3b-09` | high |""",
"""| `rs1-function-ctor-params-static` (renamed at RB-2c's review from `rs3-host-argument-names`) | `"1:number"` | the Function constructor's parameters are real parameters (Static), not host arguments; `undefined` as a parameter is not folded | `3b-09` | high |""")
d.rep("""**RB-1b's set at 3b** [inference]: every probe MATCHes at 3b as at 3a; the `dynfn-*` probes reach `IsHostArgumentName`
(`dynfn-valid-params-body` `42`, `dynfn-default-parameter` `2`, `dynfn-generator-constructor` `5`) [open, risk 4: the
review traces how a default or generator parameter reaches `argsList`]; 3a's four probes and the 100a probe
(`de3-param-initialiser-var-arguments`, an early error) are unmoved.""",
"""**RB-1b's set at 3b** [inference]: every probe MATCHes at 3b as at 3a; the `dynfn-*` probes' parameters are Static
(`CreateDynamicFunction` passes no `argsList`, 3.1), so they take the walk as at the base, not `IsHostArgumentName`
(`dynfn-valid-params-body` `42`, `dynfn-default-parameter` `2`, `dynfn-generator-constructor` `5`): MATCH, high; 3a's
four probes are unmoved, and the 100a probe (`de3-param-initialiser-var-arguments`, an early error at the edition's
`"SyntaxError"`) MATCHes at the reference and at every commit [inference: `DirectEvalSupport.cs` L736-748 refuses it at
`783e5759`; `design-1-1c.md` 8.1 step d]. *Not proposed as probes* [S]: twins of `3b-14` (its 3a answer is an
inference: a DIFF would stop under 99a), `3b-15` and `3b-16` (a twin adds nothing the snippet does not pin) and `3b-17`
(Script-alias code, which a probe, as indirect eval code, never reaches). **The set to hash before RB-4**: RB-1b's 79
(`s155/b1probes/probes/`, the 100a probe among them), RB-2b's 4 (`rb2b/b1probes-3a/`) and these 3: **86 probes**, once
the session merges them into `s155/b1probes/`.""")

# ---- section 9.1
d.rep("""No move against 3a: 3b changes no parser and no early error. New code at every K compile: `MapNameReferences` (a
second entry at one offset throws), the alias pass, M2's throw, M7's throwing miss. Predicted: none throws [inference;
risks 1-3].""",
"""No move against 3a: 3b changes no parser and no early error. New code at every K compile: `MapNameReferences` (a
second entry at one offset throws), the alias pass, M2's throw, M7's throwing miss (reached wherever a direct eval
stands under a `with` inside the function that owns `arguments`, 3.4 item 3). Predicted: none throws [inference;
risks 1-3, 5].""")
# ---- section 9.2
d.rep("""no reference reaches them [RECORDED, collateral lens]). The lost c3b2's step b equalled c3a4's [RECORDED].""",
"""no reference reaches them [RECORDED, collateral lens]). The lost c3b2's step b equalled c3a4's [RECORDED].
**`IsHostArgumentName` has no gated reach** [inference]: step b's only Modules class, `ModuleScopeIsolationTests`
(`closure-suites.txt`), loads ES modules only (imports, no `require`), whose wrapper names are never `Identifier`
references; the classes that load CommonJS code (`TopLevelAwaitCommonJsTests`, and the `require` calls in
`ModuleSemanticsTests`, `ImportAttributeEnforcementTests`, `JsonModuleTests`) are in no gated step (step c builds the
compiler, parser and integration test projects only). A miss there would make every CommonJS `require` throw "require is
not defined". *Proposed* [S]: 3b's development checks run `Broiler.JavaScript.Modules.Tests` whole once before RB-7;
*not taken*: leaving the host-argument half unchecked until a later stage.""")
# ---- section 9.3
d.rep("""object whose `eval` is %eval%, still a direct eval) [inference]. The timing test: section 6.""",
"""object whose `eval` is %eval%, still a direct eval; its `g(obj, s)`, a direct eval under a `with` in `g`'s own body,
builds an inherited-arguments plan, so M7's `FunctionFactsOf(g)` is reached, and its eval code names no `arguments`;
`directWith` and `w` make their function under the with, so the with lies outside the owner and no plan is built)
[inference]. The timing test: section 6.""")

# ---- section 9.4
d.rep("""| B-1 probes (99a) | every probe MATCH (section 8) | - | 99a |
| Snippets (94a), 3b's | **3 move toward** (`3b-02`, `3b-04`, `3b-08`); 20 unmoved | the same 3 | 7.3; stop under 94a/101a's form |""",
"""| B-1 probes (99a) | every probe MATCH (section 8; the 100a probe included) | - | 99a |
| Eval code's `undefined` (the probes and bundle probes naming it; `syntax/scripts.vectors`' `eval("function f() { return new.target === undefined; } f()")`) | unmoved: an Inherited answer keeps the base's fold (3.2) | plus commits 1 to 3a's | 3.2 |
| Snippets (94a), 3b's | **3 move toward** (`3b-02`, `3b-08`, `3b-14`); 23 unmoved; `3b-17` unpredicted (DIAG) | the same 3 | 7.3; stop under 94a/101a's form |""")

# ---- section 9.5
d.rep("""| Step | AL / ALR (alias; references) | ALE (alias + Script direct eval) | ALX / ALU (alias under a function eval; update/delete) | WR / WE / WA (with refs; eval under with; with + eval naming `arguments`) | HA (Function with params) | UD (`undefined`/`eval` Dynamic) | IA (eval text naming `arguments`) |""",
"""| Step | AL / ALR (alias; references) | ALE (alias + Script direct eval) | ALX / ALU (alias under a function eval; update/delete) | WR / WE / WA (with refs; eval under with; with + eval naming `arguments`) | HA (Function with params: Static parameters, not host arguments, 3.1) | UD (`undefined`/`eval` Dynamic) | IA (eval text naming `arguments`) |""")
d.rep("""stands at Script level (none in a function, none under `with`).
""",
"""stands at Script level (none in a function, none under `with`). **Not in the scan's classes** [RECORDED: RB-2c's
predictions review scan]: 72 e-annexb files (144 rows) whose direct-eval text names `undefined`
(`func-*-eval-func-{no-skip-try,skip-early-err-*}`, `global-*-eval-global-{existing-block-fn-no-init,init,no-skip-try,
skip-early-err*}`): eval code's Inherited `undefined` keeps the base's fold (3.2), so unmoved by construction. No
e-step file holds an alias the bridge admits and the model refuses (R-3b-13, 3.5).
""")
d.rep("""| **e-eval-neg** | **694, equal row for row to 3a's** (recorded 660 / 34 / 0 at the lost reference, commit 2, 3a and c3b2) | no alias; the one direct eval under `with` (`direct/global-env-rec-with.js`, its object has no `eval`) stays a direct eval reading through the with object (3.4 item 2); no plan (no `arguments` in its text, WA 0); the 192 IA files read `arguments` with no with entry, so M3/M7 do not apply (3.4 item 3); the lost c3b2 matched 3a with M1's patch in place [RECORDED] |""",
"""| **e-eval-neg** | **694, equal row for row to 3a's** (recorded 660 / 34 / 0 at the lost reference, commit 2, 3a and c3b2) | no alias; the one direct eval under `with` (`direct/global-env-rec-with.js`: `testcase` evaluates `eval(...)` under `with (o)` in its own body, `o` has no `eval`) stays a direct eval reading through the with object (3.4 item 2) and **builds an inherited-arguments plan** (3.4 item 3; M7's `FunctionFactsOf(testcase)` reached), whose eval code names no `arguments` (WA 0): unmoved provided `FunctionFactsOf` has the function (risk 5); the 192 IA files read `arguments` with no with entry, so M3/M7 do not apply (3.4 item 3); the lost c3b2 matched 3a with M1's patch in place [RECORDED] |""")
d.rep("""the 3 HA files (`built-ins/Function/createdynfn-*-comment-params.js`) keep host argument storage; no with, no UD |""",
"""the 3 HA files (`built-ins/Function/createdynfn-*-comment-params.js`) have Static parameters, the base's walk (3.1); the 72 files whose direct-eval text names `undefined` keep the base's fold (3.2); no with, no UD |""")

# ---- section 10
d.rep("""The three rows are drafted as CONDITIONAL, so that a later owner admission can be filed as written: `d|snippet|3b-02-...`
(`false:undefined` -> `true:fn`), `d|snippet|3b-04-...` (`object` -> `number`), `d|snippet|3b-08-...` (`undefined` ->
`number`), each with v13 row sums; previous answers are replaced by 3a's observed rows before any freeze.""",
"""The three rows are drafted as CONDITIONAL, so that a later owner admission can be filed as written: `d|snippet|3b-02-...`
(`false:undefined` -> `true:fn`), `d|snippet|3b-08-...` (`undefined` -> `number`), `d|snippet|3b-14-...` (`object` ->
`number`), fields 3 and 4 the bare v13 row sums (`sha256:<hex>`, which check-step-v13.py's `load_allow` and lookup
compare exactly), the readable answers in field 5 [corrected at RB-2c's review]; previous answers are replaced by 3a's
observed rows before any freeze.""")

# ---- section 11 message
d.rep("""- An answer with a with entry takes the with lookup. A direct eval whose callee's answer
  has a with entry calls an eval the with object supplies with that object as this, and
  eval code's arguments then consults the with objects before the function's arguments.
- A global answer takes the run-time global lookup, except a name this compiler holds the
  binding of: a host's argument name, and a Script's Annex B alias, which keeps its global
  property binding (answer 83a's model read). undefined is folded only for a global answer
  without such a binding.""",
"""- An answer with a with entry takes the with lookup. A direct eval whose callee's answer
  has a with entry calls an eval the with object supplies with that object as this, and
  eval code's arguments then consults the with objects inside the function that owns
  arguments before that function's arguments.
- A global answer takes the run-time global lookup, except a name this compiler holds the
  binding of: a host's argument name (a CommonJS module's require, module and exports),
  and a Script's Annex B alias, which keeps its global property binding (answer 83a's
  model read). undefined is folded only for a global answer without such a binding, and in
  eval code as before.""")
d.rep("""a function whose own direct eval declares the name, which keep commit 3a's lowering; the
binding half of RS1, for a later commit.""",
"""a function whose own direct eval declares the name, which keep commit 3a's lowering; a
block function that the parser bridge gives a global alias and the model does not, whose
global answers now take the run-time lookup; the binding half of RS1, for a later commit.""")

# ---- section 12
d.rep("""> Q-155-61 (SJL-15.5 B-1 redo, commit 3b). 79a admitted four window-1 rows that the lost 3b moved toward the edition: w06-with-eval-before-after and y03-eval-read-with-around-gated (two sets), number:number to number:function, and w15-eval-call-with, false:false to true:fn. 89a records window 1 lost and its admitted rows not read; the 89a dated text forbids new snippets re-written from a window-1 program's name or text, and 102a reversed that for y04 alone. The redone 3b design writes no counterpart of w06, y03 or w15; its own with-and-eval snippets (an eval method a with object supplies; eval code's arguments under with) come from the section-17 mechanisms and the edition. Should counterparts of w06, y03 and w15 be written for 3b's step d?""",
"""> Q-155-61 (SJL-15.5 B-1 redo, commit 3b). 79a admitted four window-1 rows that the lost 3b moved toward the edition: w06-with-eval-before-after and y03-eval-read-with-around-gated (two sets), number:number to number:function, and w15-eval-call-with, false:false to true:fn. 89a records window 1 lost and its admitted rows not read; the 89a dated text forbids new snippets re-written from a window-1 program's name or text, and 102a reversed that for y04 alone. The redone 3b design writes no counterpart of w06, y03 or w15; its own with-and-eval snippets (an eval method a with object supplies; eval code's arguments under with) come from the section-17 mechanisms and the edition. One coincidence: snippet 3b-02's output was chosen to equal the lost 3b-02's recorded true:fn, which is also w15's 79a answer (its 3a answer, false:undefined, differs from w15's false:false). Should counterparts of w06, y03 and w15 be written for 3b's step d?""")
d.rep("""1. **"Leave them out (Recommended)"**: No counterpart; 89a and its dated text stand; 3b's with-and-eval mechanisms are covered by snippets 3b-02 to 3b-05 and 3b-12, 3b-13. Departs from nothing.
2. **"Re-derive from 79a's words"**: Write counterparts of w06, y03 and w15 from 79a's names and answers, without their texts, hashed before RB-4; reverses the dated text for these three, as 102a did for y04.""",
"""1. **"Leave them out (Recommended)"**: No counterpart; 89a and its dated text stand; 3b's with-and-eval mechanisms are covered by snippets 3b-02 to 3b-05 and 3b-12 to 3b-16. Departs from nothing.
2. **"Re-derive from 79a's words"**: Write counterparts of w06, y03 and w15 from 79a's names and answers, without their texts, hashed before RB-4; reads 79a's four rows, which 89a records as not read, and takes 89a's not-taken "Re-write the sets on paper" for these three; reverses the dated text for them, as 102a did for y04.""")
d.rep("""**Notes**: what survives of the three is only 79a's line (names, sets, answers); w06's and y03's 3a answer
`number:number` would be the previous answer of a designed toward move, so option 2 adds about three designed step-d
moves (each a stop under 94a); seen: 79a, 89a, 94a, 102a; the 89a dated text (`rb2a/dated-2026-12-11-window1-lost.md`).""",
"""**Notes**: what survives of the three is only 79a's line (names, sets, answers); w06's and y03's 3a answer
`number:number` would be the previous answer of a designed toward move, so option 2 adds about three designed step-d
moves (each a stop under 94a); `3b-02`'s coincidence with w15's answer is disclosed in the question and in 7.2; seen:
79a, 89a, 94a, 102a; the 89a dated text (`rb2a/dated-2026-12-11-window1-lost.md`).""")
d.rep("""the recommended one first, the header its number). **Not drafted as questions** [S]: 3b's three designed snippet moves""",
"""the recommended one first, the header its number). **Not drafted as questions** [S]: 3b's three designed snippet moves
(`3b-02`, `3b-08`, `3b-14`)""")

# ---- section 13
d.rep("""1. **The map's keys** (3a's H-1 to H-5 widened to every reference): a reference the map lacks reads "no answer" (the
   base's walk); the review traces each `AstIdentifier` a lowering looks up, and the throw on a duplicate offset.""",
"""1. **The map's keys** (3a's H-1 to H-5 widened to every reference): a reference the map lacks, or whose name differs,
   reads "no answer" (the base's walk); the callers (3.0) and the throw on a duplicate offset; the skipped `GetVariable`
   side effect (3.1).""")
d.rep("""3. **The fix**: sites (a), (b), (c) only; no `IsStrictMode` gate; `programAnnexBAliasNames` from the model equals the
   bridge's Script names on the 64 reach files [scan: the B.3.2.2 restatement gives 89 alias files, 64 with references].
4. **Host arguments**: how `Function('a = 2', ...)` and generator constructors reach `argsList` (RB-1b's `dynfn-*`).
5. **M3/M7**: the plan only under a `With` entry; the `[ThreadStatic]` hand-over across nested evals ("at each direct
   eval that eval code makes in turn"); a miss in `FunctionFactsOf` throws (class code is strict and never reached).
6. **The answers** (7.3): `3b-04`'s 3a answer (`object`) and `3b-13`'s are inferences; RB-4 to RB-6 read them first.
7. **R-3b-12**: c3b3-09's fields 2 and 3 are recorded, never decided.""",
"""3. **The fix**: sites (a), (b), (c) only; no `IsStrictMode` gate; `programAnnexBAliasNames` from the model equals the
   bridge's Script names on the 64 reach files [scan: the B.3.2.2 restatement gives 89 alias files, 64 with references];
   where they differ (the bridge admits, the model refuses) R-3b-13 applies (3.5).
4. **Host arguments**: `argsList` kept as a field and read by `IsHostArgumentName`, a deferred body's compile included;
   no gated step reaches a CommonJS wrapper (9.2), so the proposed development check runs the Modules tests. Closed for
   the Function constructor: its parameters are Static (3.1), and RB-1b's `dynfn-*` probes MATCH at high confidence.
5. **M3/M7**: the plan only where a `With` entry precedes the owner function's scope, consulting only those with
   objects (3.4 item 3; controls `3b-15` and the Script-level shape); the `[ThreadStatic]` hand-over across nested evals
   (a summary's words, [open]); a miss in `FunctionFactsOf` throws, and is reached at every plan: e-eval's
   `global-env-rec-with.js` (`testcase`), Issue921's `g` (steps b and c), any function nested in a with body that holds
   its own with and direct eval (steps a, c, e-eval); class code is strict and never reached.
6. **The answers** (7.3): `3b-14`'s 3a answer (`object`) and `3b-13`'s are inferences; RB-4 to RB-6 read them first.
7. **R-3b-12 and R-3b-13**: c3b3-09's fields 2 and 3 and `3b-17` at 3b are recorded, never decided.

## 14. Changes at RB-2c's review (2026-12-11) [S]

Three read-only lenses (model soundness, predictions, records and updates) reviewed the package; the fixer changed:
(1) `3b-04`'s 3a answer to `number` [code] (unmoved, a control) and added `3b-14` (the captured-with shape, d2-18's
inferred role) as the M3/M7 designed move; (2) the M3/M7 gate to a `With` entry inside the owner function, with control
`3b-15` and the Script-level case stated; (3) host argument names re-attributed to the CommonJS and ES module wrappers
(`argsList` kept as a field; `3b-09` and its probe renamed as Static-parameter controls; risk 4 closed for the Function
constructor; the Modules tests named); (4) an Inherited `undefined` keeps the base's fold (3.2); (5) R-3b-13 recorded
(an alias the bridge admits and the model refuses) with DIAG `3b-17`, the other remedy a session point; (6) `3b-16`,
eval code's `this` under `with`, and the single-probe callee form (3.4 item 2); (7) the allow draft's answer fields
made bare sums; (8) the complexity term O(r·a); (9) the callers listed (no caller's file changes: six files); (10)
`3b-02`'s coincidence with w15 disclosed, and Q-155-61's option 2 names its departure from 89a; (11) citations: the
b1c2s partial file's own line numbers throughout, transcript L940/L942/L962, the L114 summary labelled, quotes made
byte-exact; (12) e-step reasons (e-eval's plan at `global-env-rec-with.js`; eval code's `undefined`; HA re-read). No
e-step count changed (694, 2102, 5924).""")
d.rep("""**Left** [S]: RS1's `TryResolveBinding` half (3g, carry-forward 33); `S-3b-1` [RECORDED by name only: "S-3b-1 left to
3g", transcript L960; its text LOST];""",
"""**Left** [S]: RS1's `TryResolveBinding` half (3g, carry-forward 33); `S-3b-1` [RECORDED by name only: "S-3b-1 left to
3g", transcript L962; its text LOST];""")
d.save()
