# SJL-15.5 B-1 redo, stage RB-14: the design of commit 3c, function facts (a new text, written 2026-12-15)

## 0. What this text is [S]

- **Written on 2026-12-15** (stage RB-14, paper only), under the owner's answers 131a ("3c function facts (strict mode,
  separate parameter environment, async/generator kind)"), 132a and reading (u) (the correspondence table governs which
  rows commit 3 owes), 133a, and 87a's standard (a fresh, reviewed paper design with predictions from the real
  populations before any gated run). It is the first design of 3c: no earlier 3c text exists, lost or kept (re-plan 1.2,
  RECORDED). It was written **after SJL-15.5 runs were seen** (3a's and 3b's gated steps, RB-6c to RB-11).
- **Inputs** (read whole or in the parts named): the records `sjl-rest2/common-rules-1118-reconstructed.md` (`72c20a23`,
  binding: 131a-133a, rulings (lxxiii)(1)-(12), readings (s), (t), (u), 87a-130a); the re-plan
  `s155/rb13/replan-b1c2b-2026-12-15.md` (`c1169db4`; 3.1, 3.6, 5); the model `s155/rb2c/design-3b.md` (`b78c9cae`)
  and its package; `s155/rb8/carried-items.md` (CI-1, CI-2, CI-9, CI-11..CI-14, CI-25) and the 3b amendment's 4.1;
  the three RB-14 readers' findings (rows and model; code sites; tests and moves; their scratch under
  `rb14/work/read-*`); the correspondence rows at Broiler.JS `18345e2b`; code at R3 `f711a2b0` (read-only `git show`,
  `git grep`, the worktree `/home/user/js-sjl155` at HEAD = R3); the library in-tree at
  `Broiler.ECMAScript/Broiler.ECMAScript.Frontend`, byte-identical between `159fd811` and R3 (`git diff --stat 159fd811
  HEAD -- Broiler.ECMAScript/Broiler.ECMAScript.Frontend` printed nothing; checked 2026-12-15); the pinned test262 tar
  (Broiler.VM `731c0afc`, `f58ce791`) as the tests reader extracted it under `rb14/work/t262/`; v13 (read only):
  `spec-v13.md` (`7638a510`) L575-593 (step c), L691 (B1REF_COMMIT_ORDER), 2.2 (allow files); `admit-v13.tsv`
  (`fec84c53`); `b1/c3b-r` (3b's gated rows: `d/rows.tsv` `a768671a`, check-step summaries); `b1/c3a-r/allow-prev.txt`.
- **Tags** as design-3b 0 uses them: `[code]` read at R3 `f711a2b0` (`C/` = `Broiler.JS/Broiler.JavaScript.Compiler/`,
  `P/` = `Broiler.JS/Broiler.JavaScript.Parser/`, `F/` = the Frontend, read at R3 = `159fd811`'s bytes); `[RECORDED]`
  a record's answer with file:line; `[scan]` this stage's scans (`work/design/scan3c-design.js`, node v22.23.5's bundled
  acorn, a restatement of ECMA-262's rules, deciding nothing; and the tests reader's `work/read-tests-and-moves/scan3c.js`
  `e79cda47`); `[oracle]` node v22.23.5 (`/opt/node22/bin/node`, `work/design/run-node.js` byte-equal to RB-2c's,
  `25545466`); `[spec]` this design's trace of ECMA-262; `[inference]`; `[open]`; `[LOST]`; `[S]` a session point with
  its alternative not taken.
- **Status.** A draft for RB-14's review (four read-only lenses, a fixer, an independent verifier). No candidate
  exists; nothing was built or run but node v22 and `python3 -I -B` (Python 3.13.18) under `rb14/work/`. Owner-reserved
  points are drafted as questions in section 12 from **Q-155-99** (NEXT_Q); nothing is asked, admitted or decided.
  The draft step inputs (`snippets-3c/`) are not in `b1/inputs`, `b1probes` or v13. No model identifier or e-mail address
  appears in this package; the message draft carries a placeholder for its trailers.

## 1. What binds commit 3c

**The family and its rows.** 131a (VERBATIM, records L1119): "3c function facts (strict mode, separate parameter
environment, async/generator kind) ... Any unlisted answer change stops to you. ... The timing step has no leniency from
3c on, so at least one timing stop is likely." Under 132a and reading (u) (records L1120, L1122) the correspondence
table's field 5 governs. Its rows (corr `18345e2b`, `e989ee08`, VERBATIM, fields row, COL, fact, class, commit that moves
it, check, expected, flagged):

- FF1 (L13): "FF1 :44 Strictness Same 3 (FunctionFacts.IsStrict replaces HasUseStrictDirective) TOOL P/K; CS
  Issue912LabeledFunctionTests; probes V049-V054 no move -".
- FF2 (L14): "... 2 (FastCompiler.EarlyErrors' HasSimpleParameterList and CollectParameterNames deleted), 3
  (FunctionFacts.HasSimpleParameterList, ParameterNames, HasParameterExpressions) ... no move".
- FF4 (L16): "FF4 :47 A separate var environment for the body Correction of Broiler.JS (V010); same otherwise 3
  (FunctionFacts.HasSeparateVariableEnvironment; the separate environment made wherever the model says) probe V010;
  vector semantics/scopes/ff4/0002 (part E); CS Issue914ArgumentsParamVarEnvTests; t262 subset C1 FF4 (C1T:20): V010
  \"2,2\" -> \"2,1\"; parts A, D, E -".
- FF6 (L18): "FF6 :49 Function kind and the eval code's inherited flags Same 1 (InheritedContext built from the model for
  eval requests), 3 (FunctionFacts.Kind/IsAsync/IsGenerator) ... no move".
- SC2 (L8), its body-separation part: "3 (with, eval, class-body and body-separation kinds from the model) ... no move,
  but FF4's separation: C1 FF4 (C1T:20), listed under FF4".

**131a's "separate parameter environment"** [S]: read as FF4, the separate **variable** environment. Basis: Q-155-95's
own option 3 called FF4 "the separate parameter environment" (re-plan L673, RECORDED), and FF4 is the only FF row whose
cell names a separation. The model distinguishes the two: a separate parameter environment (FDI steps 19-20) is
`!IsStrict && HasParameterExpressions` and is no member (`F/DeclarationTables.cs` L433-435 [code]); 3a's FF5 eval-shadow
boundary already approximates it (Resolutions L286). *Not taken:* reading 131a as handing 3c the parameter environment of
steps 19-20 (no row's cell names it; it would re-open 3a's FF5 boundary). If the session doubts the reading, it is an
owner answer read differently and goes to the owner.

**Readings and rulings** [RECORDED, records L1118]: reading (t) (12-06 L53, VERBATIM: "commit 3's
SeparateVariableParameterNames is read as a composition of FF4, DE2 and FF2, since the model has no var-name fact for it
to compute a second time; the parameterBindings gap ... is carried to A-3's records"); (lxxiii)(2) "CI-1/CI-2: 118a's
recorded narrow reading; 3c's FF1 keeps 'isModuleCompilation || forcedStrict ||' and replaces only the directive term";
(4) budgets per commit "compile <=6, development <=3, diag 0, modules 0"; (5) "Step c from 3c on: each gated stage's
paper check pre-drafts the 35c/73a stop question; 90a's stop stands"; (6) "Reading (t) at 3c built from FF4, FF2 and DE2's
names as the lowering reads them; 3d moves DE2's read to the model"; (7) "every 3x paper check rescans all four" scan
shapes CI-11..CI-14; (8) CI-25's placements kept. 74a: "No Frontend change" (design-3b L50-51, RECORDED); 83a: a fix
outside the compiler folder comes back to the owner. 94a: a snippet a commit moves stops step d; 98a: a move against
the previous commit is allowed only when admitted against the reference and predicted in an allow file written before
the first gated step; 105a: `ff2-arrow-destructured 1 * reference` ("any other move stops"; spec L691-697). 90a: "3c and
later keep the 35c/73a stop" (records L927; spec L592-593).

**The step inputs as listed** [RECORDED]: B1_PROBES `b1probes-86`, B1_SNIPPETS `snippets-d-82` (`s155/b1/inputs`),
`$REF` `s155/ref` (MANIFEST `93158930`), admit `fec84c53`, B1_LIST_SHA256 `c67f0b3d...`; previous gated commit 3b,
A3_PREV `b1/c3b-r` (label map `ec12c563`; step-d rows `a768671a`). 3c stands over R3 by one docs-only hop
(`DOCS_HOP_ONE_IDS="3c"`, lib-v13.sh; (lxxii)(1)); 3c is in B1REF_COMMIT_ORDER (spec L691).

**Finding that changes the re-plan's premise** [code]: re-plan 3.1 read DE2's names "where the lowering reads them
(`HoistingScope`, which the bridge fills from the model's declarations table)". The bridge's `Hoisting` drops, for every
**non-arrow** function, each non-lexical declaration whose name is a parameter's (`P/Bridge/BridgeScopes.cs` L237-248;
its class summary L22-24: "so is a var or a top-level function whose name is a non-arrow function's parameter"). Those are
exactly the names reading (t)'s composition needs. So (lxxiii)(6) as worded cannot give V010 its binding. Section 3.2
designs the recommended way and section 12 drafts Q-155-99.

## 2. The rows 3c implements, and what it leaves [S]

| Row | What 3c takes | Model members read | Lowering sites [code at R3] | Expected (field 7) |
|---|---|---|---|---|
| **FF1** | the function's and the program's strictness from the model in place of `HasUseStrictDirective`; the program keeps `isModuleCompilation \|\| forcedStrict \|\|` ((lxxiii)(2)), a function keeps its inherited term | `FunctionFacts.IsStrict` (program and functions) | `C/FastCompiler.cs` L232; `C/Declarations/FastCompiler.CreateFunction.cs` L254-255; helper L468-493 deleted | no move; **unlisted corrections predicted** (3.1, Q-155-100) |
| **FF4** (with SC2's body separation) | a body var or top-level function declaration named like a parameter, in a function whose model says its variable environment is separate, gets a binding of its own in the body (reading (t)'s composition); VisitBlock's `var arguments` proxy reads the model's fact | `HasSeparateVariableEnvironment`, `ParameterNames`, the Function scope's `Declarations` (`!IsLexical`, `Var`/`Function`) | `C/Syntax/FastCompiler.ModelFacts.cs` (map); `C/Declarations/FastCompiler.CreateFunction.cs` (hand-over); `C/Statements/FastCompiler.VisitBlock.cs` L36-107 | V010 `"2,2"` -> `"2,1"`, vector `ff4/0002`; **arrows' and function names' corrections unlisted by key** (3.2, Q-155-100) |
| **FF6** | the AST's `.Async`/`.Generator` replaced by the model's `IsAsync`/`IsGenerator` where the compiler holds the function's facts at the site | `FunctionFacts.IsAsync`, `IsGenerator` | CreateFunction L332, L461, L502, L521, L526, L536, L1102-1103; `C/FastCompiler.cs` L691, L768, L800, L834; `C/Syntax/FastCompiler.Resolutions.cs` L677-678 | no move (values equal by construction, 3.3) |
| **FF2** | re-check only: no read left to move | - | (3.4) | no move |

**Left** [S]: FF4 for eval code (the compiler's own `isDirectEvalCompilation && IsStrictMode` arm, 3.2.5); the Annex B
arrow sites `C/FastCompiler.cs` L731-737 and L838-843 (3e, AB1's rest); R-3a-7's lexical flag at VisitBlock L101 (3e);
FF6's `Kind` beyond today's reads and `IsArrowFunction` (3.3); FF6 at FastFunctionScope's constructor, the four statement
visitors and the two static planners (R-3c-3); the arrow single-environment residue (R-3c-1, 3d); FF3, FF5's rest,
AB1's rest (3e); DE1, DE2, SC1, SC2's other kinds (3d); NE1 (3f); RS1's `TryResolveBinding` half, FC1 (3g); the engine.

## 3. The change

### 3.0 Files (declared for the path guard; all inside the compiler folder) [S]

| File | Change |
|---|---|
| `C/Syntax/FastCompiler.ModelFacts.cs` | `FunctionParameterFacts` gains `IsStrict`, `HasSeparateVariableEnvironment`, `IsAsync`, `IsGenerator` and `SeparateVariableNames` (3.2); `MapFunctionFacts` copies them, records the program's `IsStrict` (one `ProgramNode` entry; a second throws) and builds the composition from the model's Function scopes, in one pass plus one lazy pass over `model.Scopes` (3.1, 3.2) |
| `C/FastCompiler.cs` | the constructor takes the program's `IsStrict` from `MapFunctionFacts` (L211) and L232 reads it in place of `HasUseStrictDirective(jScript)`; `HasUseStrictDirective` and `IsUseStrictDirectiveLiteral` deleted with CI-25's forward-reference comment (L468-493); FF6 at L691, L768, L800, L834; the pending hand-over field beside `pendingAnnexBFunctionNames` (L75) |
| `C/Declarations/FastCompiler.CreateFunction.cs` | one facts read at the top of `CreateFunctionCore` (before L118); L255 reads `facts.IsStrict`; FF6 at L332, L461, L502, L521, L526, L536 and in `TryPlanScalarReplacement` (L1102-1103, its one caller L138 passing the flags); the composition handed to the body block beside L403-406 (3.2) |
| `C/Statements/FastCompiler.VisitBlock.cs` | the body block consumes the hand-over and makes the separate bindings (3.2); L98's predicate reads `HasSeparateVariableEnvironment` (3.2.4); the hoisting loop skips a name the composition made |
| `C/Syntax/FastCompiler.Resolutions.cs` (3a's) | `HoldsFrameBindings` (L675-680) reads the facts' `IsGenerator`/`IsAsync` in place of the AST's (FF6) |

Five files, all in the compiler folder. **Unchanged** [S]: `DirectEvalSupport.cs` (no `Execute` signature change: CI-25's
`Execute` lists stay placed), `VisitIdentifier.cs`, `VisitCallExpression.cs`, `Parse.cs`, `FastFunctionScope.cs`, the
statement visitors, `NumericLoopPlanner.cs`, `NumericLocalAnalysis.cs`; nothing outside the folder (`P/Bridge`,
`Broiler.JavaScript.Ast`, the Frontend, the engine, tests, projects). A bridge change is the owner's (83a, 74a).

### 3.1 FF1: strictness from the model

**The program site** [code]: `C/FastCompiler.cs` L232 `var isStrictProgram = isModuleCompilation || forcedStrict ||
HasUseStrictDirective(jScript);` becomes `... || programIsStrict;`, where `programIsStrict` is the program's
`FunctionFacts.IsStrict`, which `MapFunctionFacts` (L211) returns beside the map (the facts entry whose `Node` is a
`Lib.ProgramNode`; exactly one, a second throws; the map itself keeps excluding the program, ModelFacts L289-292).
*Not taken:* `model.Functions[0]` by position (the docs say the program is first, `F/SemanticModel.cs` L268-275, but a
type test costs one comparison per function and does not rest on order); `model.FactsOf(program)` (needs the library's
tree in the constructor; the walk thread holds it).

**Why the two kept terms make the goal irrelevant** [code + inference]: the model's program `IsStrict` is `isModule ||
request.Switches.ForcedStrict || HasUseStrict(body)` (`F/DeclarationsWalk.cs` L1321) with `isModule = request.Goal ==
ParseGoal.Module` (L243). The constructor asks for the Module goal only when `options.IsModule` and no eval context
(L206-207), where `isModuleCompilation` (L147) is already true; and `ForcedStrict` is `context.DirectEvalCodeIsStrict`
for the Eval goal (L206), the same value as `forcedStrict` (L230). So the new expression differs from R3's only where the
two directive rules differ, and never depends on the goal: 3c neither reads nor sets the goal in effect, and CI-1/CI-2
stay carried (re-plan 3.1; (lxxiii)(2)). Under 114a-M4's shape (a module body compiled under the eval flag, Eval goal)
`isModuleCompilation` keeps it strict as at R3.

**The function site** [code]: CreateFunction L254-255 `var inheritedStrictMode = IsStrictMode || forceStrictMode ||
createClass; var isStrictFunction = inheritedStrictMode || HasUseStrictDirective(functionDeclaration.Body);` becomes
`... || facts.IsStrict`, `facts` the function's map entry read once at the top of `CreateFunctionCore` (it replaces
`ParameterNamesOf`'s lookup at L273, so no lookup is added; every function `CreateFunction` compiles is a model
`FunctionNode` or `StaticBlock`: a class without a constructor compiles none, CreateClass L698-712 [code]). The model's
function `IsStrict` is `outer.Strict || useStrict` (`F/DeclarationsWalk.cs` L2050-2053) [code]. **The inherited term is
kept** [S]: under 114a-M4 the compiler's `IsStrictMode` is true through `isModuleCompilation` while the model's Eval-goal
program and its functions are not strict; reading `facts.IsStrict` alone would make those functions sloppy, a
goal-dependent move CI-1 carries. *Not taken:* `facts.IsStrict` alone.

**`HasUseStrictDirective` and its literal test are deleted** (L468-493), and with them CI-25's forward reference
(L489-490, "commit 3 reads FunctionFacts.IsStrict in place of HasUseStrictDirective") [code; CI-25 placement "FF1's 3x
commit", RECORDED rb8/carried-items.md L527-528]. After 3c `git grep HasUseStrictDirective` in Broiler.JS is empty
(at R3: 4 hits, all in `C/FastCompiler.cs` L232, L468, L482, L490, the comment included [code]).

**Where the two rules differ: FF1's unlisted corrections** (field 7 says "no move") [code + oracle + scan]:

1. **A parenthesised `"use strict"`.** The bridge returns a parenthesised expression as its inner node with
   `WasParenthesized` set (`P/Bridge/BridgeTreeBuilder.Expressions.cs` L203-211); `HasUseStrictDirective` tests only
   `IsStringLiteral` and the raw token (`Broiler.JavaScript.Ast/AstExpressionExtensions.cs` L77-89; FastCompiler L468-493),
   so R3 takes `("use strict");` as a directive, and keeps scanning past a parenthesised string. The library's prologue
   ends at a non-`StringLiteral` token (`F/Parser.Statements.cs` L104-121). Node and the edition (clause 11.2.1, a
   directive is a whole `StringLiteral` statement [spec]) agree with the model. Snippets `3c-01` (functions), `3c-02`
   (Script), `3c-03` (eval code): R3 strict, 3c sloppy, toward.
2. **Class code R3 compiles sloppy.** The model's class context is strict for the heritage, keys and elements
   (`F/DeclarationsWalk.cs` L2429 [code]); R3 sets `IsStrictMode` only around the heritage (CreateClass L288-296), compiles
   methods, accessors, constructors, instance fields and static blocks strict (`forceStrictMode`/`createClass`, CreateClass
   L610-789), but compiles a **computed key** (L455-483) and a **static field initialiser** (L548-574) under the
   surrounding mode, with only a run-time strict scope for stores in a key (L147-160). A function or arrow written there
   becomes strict at 3c. Snippets `3c-04` (key), `3c-05` (static field function `this`), `3c-06` (static field arrow store,
   DIAG: R3's answer low confidence). The compiled key or field expression itself (outside any function) keeps R3's mode:
   3c changes only the function site [S].
3. **No difference** where the rules agree: a real directive, one after a plain string, an escaped one (neither takes it),
   a template, an expression statement that is not a lone literal, the heritage (control `3c-07`), the Function
   constructor's body (control `3c-23`), the tiering recompile's `'use strict';(...)` wrapper (`BuiltIns/Function/
   JSFunction.cs` L412-420 [code]).

**Reach** [scan]: parenthesised directives (PDIR, PDIRS) are 0 in every gated input: the K-accepted test262 rows (93,169
scanned), the three e populations, `snippets-d-82`, `b1probes-86`, the bundle's probes (tests reader, `scan3c.js`
`e79cda47`, outputs `corpus-K-reach.tsv` `9c0235c7`, `reach3c-summary.json` `4e1d9d50`, `snippets-reach.tsv`,
`b1probes-reach.tsv`, `bundle-probes-reach.tsv`); and in the step-b/c C# test sources (`git grep -nE` for a parenthesised
`'use strict'`/`"use strict"` over `Broiler.JS/*Tests*`: no line printed). The moved class-code functions (MOV,
`scan3c-design.js` revision 2, two flags: the model's strictness and R3's) are: e-class-neg 10 files (5 shapes x the two
trees: `static-field-anonymous-function-{length,name}`, `static-field-init-this-inside-arrow-function`,
`super-access-from-arrow-func-on-field`, `private-static-field-shadowed-by-method-on-nested-class`), with no
strictness-observable construct (MOVO 0; each read by hand: `.length`, `.name`, an arrow's lexical `this`, a successful
`super` store, an arrow returning a string); bundle probe `V044-NE1` and vector `ne1/0017` (a static private field's
function, read for its `.name`: unaffected); 0 in the snippets and B-1 probes; e-eval-neg and e-annexb-neg 0
(`scan-out/t262-e-summary.json`, `vectors-summary.json`, `bundle-probes-summary.json`). In the step-c sources the static
field functions are `Issue725Tests.cs` L216, L222, L246 (`.name`) and `Issue749Tests.cs` L143 (`() => this`), neither
observable; one class computed key holding an arrow, `BuiltInsTests.cs` L569, is in no gated project (`git grep`).
The K population holds 9 inputs with a function in a computed key (CKF; tests reader) and an unscanned number of static
field functions [open]; step a compiles them only.

So **no gated step sees FF1's corrections**; 131a's "any unlisted answer change stops to you" is met by asking in advance
(Q-155-100).

### 3.2 FF4 and reading (t): the separate variable environment

#### 3.2.1 What the model says, and what R3 does

[code] The model's fact is `HasSeparateVariableEnvironment => Kind == FunctionKind.EvalCode ? IsStrict :
HasParameterExpressions` (`F/DeclarationTables.cs` L424-439). Its documentation of the bindings (`F/SemanticModel.cs`
L1210-1216): "A top-level `var` or function declaration in a function's Function scope of a parameter's name, or of
`arguments`, answers its own declaration: where HasSeparateVariableEnvironment is false such a `var` creates no binding and
is that parameter's binding ...; otherwise each is a binding of its own, a `var` initialised from the parameter (steps
30.e.i.4 and 30.e.i.6) and a function declaration to undefined (step 30.e.i.3) and then to its function object". The
Function scope's `Node` is the `FunctionNode` and its `Declarations` are `Merge(lexical, vars)`
(`F/DeclarationsWalk.cs` L2116); `IsLexical` tells the two apart (`F/DeclarationTables.cs` L264-275).

[code] R3: parameters are made in the function's scope (CreateFunction L273-283, `newScope: true`); the body block is a
child scope of the same function (VisitBlock L19), whose hoisted names come from `block.HoistingScope`
(`P/Bridge/BridgeTreeBuilder.Functions.cs` L112, `BridgeScopes.Hoisting` L232-255). For a **non-arrow** function the
bridge drops a non-lexical name that is a parameter's (L238-248), so the body's `var a` resolves to the parameter
(`FastFunctionScope.CreateVariable` without `newScope` searches the same function's parents, L911-929; references take the
walk, design-3b 3.1): V010 `"2,2"`. For an **arrow** the names are kept, and VisitBlock makes each a new body binding
initialised to undefined (L206-211): right for `var a = 2` (`3c-22`), wrong where the body reads before it writes
(`3c-09`: `undefined,2,1`; node `1,2,1`), and wrong where the arrow has one environment (`3c-19`, R-3c-1). The only place
R3 separates by a proxy is VisitBlock L82-107 (`var arguments` with `!HasSimpleParameterList`).

#### 3.2.2 The composition (recommended: Q-155-99 option 1) [S]

`SeparateVariableNames(f)` = empty unless `f.HasSeparateVariableEnvironment` and `f.Node` is a `FunctionNode`; else
every `Declaration d` of `f`'s Function scope with `!d.IsLexical`, `d.Kind` `Var` or `Function`, and `d.Name` in
`f.ParameterNames`, one entry per name, marked `IsFunction` when any declaration of the name has kind `Function` (the
function's value replaces the var's, FDI step 36; SemanticModel L1205-1209). FF4 gives whether, FF2 the parameter names,
DE2 the var-scoped names, as reading (t) reads them, and nothing is computed a second time: the three are the model's.

```diff
 // Syntax/FastCompiler.ModelFacts.cs [sketch]
 internal sealed class FunctionParameterFacts(..., int argumentsAliasHolder,
+    bool isStrict, bool hasSeparateVariableEnvironment, bool isAsync, bool isGenerator, SeparateVariableName[] separateVariableNames)
+// Rows FF4, DE2 and FF2 (commit 3c; reading (t), Q-155-99): a body var or top-level function declaration named like a
+// parameter, where the model says the function's VariableEnvironment is separate: a binding of its own in the body.
+internal readonly record struct SeparateVariableName(string Name, bool IsFunction);
-private static Dictionary<int, FunctionParameterFacts> MapFunctionFacts(Sem.SemanticModel model, ParseResolutions resolutions)
+private static Dictionary<int, FunctionParameterFacts> MapFunctionFacts(Sem.SemanticModel model, ParseResolutions resolutions, out bool programIsStrict)
 {
+    // one pass over model.Functions as now; the program's IsStrict from the one ProgramNode entry (a second throws);
+    // the Function scopes of the functions with a separate environment and parameters, found by one pass over
+    // model.Scopes (Kind == Function, Node a FunctionNode), made only when such a function exists
 }
```

**The hand-over and the bindings** [S] (the pattern of `pendingAnnexBFunctionNames` and `pendingCreatedArgumentsHolder`,
FastCompiler L71-75, CreateFunction L23, L403-411 [code]):

```diff
 // Declarations/FastCompiler.CreateFunction.cs, beside L403-406 [sketch]
+// Row FF4 (commit 3c; reading (t)): the body block makes the separate bindings, each from the parameter's binding here.
+pendingSeparateVariables = functionDeclaration.Body is AstBlock && facts.SeparateVariableNames.Length > 0
+    ? SeparateVariablesOf(cs, facts.SeparateVariableNames) : null;   // (name, IsFunction, cs's own parameter binding)
 // Statements/FastCompiler.VisitBlock.cs, after the holder (L39-41), before the Annex B names (L43) [sketch]
+var separateVariables = pendingSeparateVariables;
+pendingSeparateVariables = null;
+if (separateVariables != null)
+    foreach (var (name, isFunction, parameter) in separateVariables)
+    {
+        // a var starts at the parameter's value (FDI 28.e.i.4); a function declaration's binding starts undefined and
+        // takes the function object through its PostInit, which now lands on this binding (FDI 28.e.i.3, 36)
+        var separate = isFunction ? scope.CreateVariable(name, null, newScope: true, initialize: true)
+                                  : scope.CreateVariable(name, parameter.Expression, newScope: true);
+        separate.IsLexical = false;   // a var binding: not an eval lexical name, not an Annex B block (as L127-128)
+    }
 // in the hoisting loop (L62-L212): a name the composition made is skipped, as the holder's `arguments` is (L69-70)
```

[code] Why this gives FDI's order: the body block's `InitList` (its variables' `Init`, then their `PostInit`) is emitted at
the block's top by `Scoped` (VisitProgram L18-21), inside `lambdaBody`, which the function emits after the parameters'
`bodyInits` and the root's `PostInitList` (CreateFunction L436-464); so each seed reads the parameter after its
initialiser ran. A hoisted function declaration's binding is `previousScope.GetVariable(name)` from the body block
(CreateFunction L94, L211-216, L670-672), which finds the body binding first, so its `PostInit` runs in the body block after the
seeds. References in the body find the body binding (the walk from the body block); parameter closures are compiled
before the body (CreateFunction L354-395, L426) and find the parameter. No new scope level is added (CI-13, 5.4).

**Answers** [oracle; inference for 3c]: V010 and `ff4/0002` `"2,1"` (from `"2,2"`); `3c-08` `1,2,1` (R3 `1,2,2`); `3c-09`
`1,2,1` (R3 `undefined,2,1`); `3c-10` `function,number` (R3 `function,function`); `3c-11` generator, `3c-12` async,
`3c-13` methods, `3c-15` strict outer: node's (R3 `2,2`-type); controls `3c-16` (V009's shape), `3c-17` (patterns
without expressions: one environment), `3c-18`, `3c-22` unmoved; `3c-14` (a body direct eval reads the body binding:
`2,1`, DIAG, medium: a direct eval captures the visible variables innermost first, VisitCallExpression L880-887).
V011 (`function f(a = 1) { var a; return a; }`), vector `ff4/0003`, B-1 probes `ff2-default-shadow-var` (6) and
`ff2-generator-default` (1): the binding is new but its value is the parameter's, read before any write: unmoved.

#### 3.2.3 Why not (lxxiii)(6) as worded, and the alternatives [S]

"DE2's names as the lowering reads them" are `HoistingScope`'s, which for non-arrow functions omit every name the
composition needs (3.2.1). Within (6) as worded only arrows could be served at 3c: V010, `ff4/0002` and every non-arrow
shape would move at 3d, and 3c's allow file would be empty (option 2 of Q-155-99). Moving FF4 wholly to 3d (option 3)
follows Q-155-95's option 3 for FF4 alone. Changing the bridge's filter is outside the folder (83a) and is not offered.
Re-deriving the names from the AST is what reading (t) forbids. Option 1 reads part of DE2 from the model at 3c for this
composition only; 3d still moves every `HoistingScope` read (re-plan 3.2). Because (6) was ruled after SJL-15.5 runs were
seen, reading it otherwise is the owner's (section 12).

#### 3.2.4 VisitBlock L98's `var arguments` proxy [S]

L98 `if (!HasSimpleParameterList(rootFunction))` becomes `if (FunctionFactsOf(rootFunction).HasSeparateVariableEnvironment)`
("the separate environment made wherever the model says", FF4's cell). The two differ only for a non-simple list without
parameter expressions, where no parameter closure exists and the list is unmapped, so the body binding's being separate is
not observable [inference, high; oracle `tm-07` `object|object|9|12` both ways, tests reader]; NSXA (that shape with a
`var arguments`) is 0 in every gated input [scan, tests reader]. **L101's binding keeps `IsLexical = true`** [S]: that flag
is R-3a-7's mechanism (CI-9: "the lexical-flagged body copy of `var arguments` blocks the copy-out (`3a-41`)") and 3a-41
answers `object|object` at 3b (node `object|function`); changing it would move a 3a snippet (94a stop). R-3a-7 stays for
3e (AB1's rest). *Not taken:* leaving L98's proxy (FF4's cell names this site's fact); fixing L101's flag at 3c.

#### 3.2.5 What FF4 leaves [S]

- **Eval code** (`Kind == EvalCode ? IsStrict`): the lowering's strict-eval arm reads `isDirectEvalCompilation &&
  isStrictProgram`/`IsStrictMode` (FastCompiler L368, L399; CreateFunction L657; VisitProgram, VisitVariableDeclaration,
  VisitBlock L110-114 [code, code-sites reader]). Rewriting them as the program's fact would read the goal (114a-M4's
  shape), which (lxxiii)(2) keeps carried. They now read the model's strictness through `isStrictProgram` (3.1).
- **The Annex B arrow sites** `C/FastCompiler.cs` L731-737 and L838-843 (a block function named `arguments` or `eval` in a
  non-simple arrow): AB1's matter, to 3e with R-3a-7's split; their proxy and the model differ only without parameter
  expressions (AFNX 0 in every gated input [scan]; node `function|fn` either way, `tm-05`, `tm-06`).
- **An arrow with one environment** (R-3c-1, section 5).

### 3.3 FF6: kinds from the model

[code] The bridge copies `FunctionNode.IsAsync`/`IsGenerator` into `AstFunctionExpression` (functions and methods,
`P/Bridge/BridgeTreeBuilder.Functions.cs` L41, L54; arrows `IsAsync` with `Generator` false, L91), the same source the walk
copies into `FunctionFacts` (`F/DeclarationsWalk.cs` L2060-2061); static blocks are false/false on both sides
(L2490). So every replaced read takes the same value: FF6's "no move" holds by construction.

**Taken** [S]: where the compiler holds the function's facts at the site: CreateFunction L332 (`suspendable:`), L461,
L502, L521, L526 (`JSGeneratorFunctionBuilderV2.New(..., facts.IsAsync, ...)`), L536; `TryPlanScalarReplacement`
L1102-1103 (static; its one caller, L138, passes `facts.IsAsync || facts.IsGenerator`); `C/FastCompiler.cs` L691
(`{ Generator: false, Async: false }` pattern on the block function), L768, L800, L834 (`FunctionFactsOf(declaration)`;
L834 already reads `declarationFacts`); `Resolutions.HoldsFrameBindings` L677-678 (it takes the facts already).
**Not touched**: `jScript.IsAsync` (FastCompiler L236, L447), a Script's or Module's top-level await, which is not
`FunctionFacts.IsAsync` (false for Script, Module and EvalCode; DeclarationsWalk L1346-1349) [code].
**Left** (R-3c-3) [S]: FastFunctionScope's constructor (L572, L581, L587; built at CreateFunction L118 from the AST node,
with no access to the map), `VisitIfStatement` L18, `VisitTryStatement` L19, `VisitReturnStatement` L20, `VisitProgram` L54
(`scope.Top.Function`'s flags), `NumericLoopPlanner` L41 (its one caller, CreateFunction L628, stands in the
non-generator, non-async branch). Equal by construction; to 3d, which takes the lowering's scope pushes (SC1), or the
cleanup. *Not taken:* passing the facts to FastFunctionScope's constructor and exposing them to the statement visitors
(two more files and a constructor signature, for no answer change).

**`Kind`** [S]: no new read. The lowering's kind decisions (`IsArrowFunction`, 32 reads in 10 files, among them 3a's and
3b's files and CI-11's site `VisitUnaryExpression` L68; `createClass`/`forceStrictMode`) take the same values as
`Kind == Arrow` and the class kinds; moving them widens the path guard into 3a/3b's files for no answer change. Today
`Kind` is read for the eval-request flags (ModelFacts L83-117) and the variable scope (Resolutions L324, L369). 131a's
"async/generator kind" names the two flags. *Not taken:* every `IsArrowFunction` read to `Kind == Arrow`.

### 3.4 FF2: the re-check

[code] FF2's commit-3 cell has no read left to move: `HasSimpleParameterList` and `ParameterNames` are read through the
map (CreateFunction L273, L1048; FastCompiler L732, L839, L861; VisitBlock L98; VisitIdentifier L628), and
`HasParameterExpressions` from the model (Resolutions L286), with no second computation in the compiler (`git grep`).
Parameter walks that remain are not FF2's facts [S]: `NumericLocalAnalysis.CollectParameterNames` (`Declarations/
NumericLocalAnalysis.cs` L356, L573-582: every name in a parameter's target, a numeric-tier refusal set that predates the
branch, present at `783e5759`; a superset of BoundNames, so switching it to `ParameterNames` could widen the tier, not
value-neutral: R-3c-4); `NumericLoopPlanner.GetSimpleParameters` (L93-108, the tier-2 plan's own test, refusing
duplicates); `MaterializeArgumentsBinding` (FF3, 3e); `ParametersContainDirectEval` (FF5, 3e); `FreeNameScan` (FC1, 3g);
`GetExpectedArgumentCount` (a function's `length`); `CollectDirectEvalParameterBindings` (L965-994; reading (t)'s
parameterBindings gap, carry-forward 7's part discharged at R3, (lxxi)(1)). Outside the folder the bridge keeps its own
parameter-name set (`P/Bridge/BridgeScopes.cs` L109-121, L152-164) for `AnnexBFunctionNames` (AB1, 3e; the owner's under
83a). *Not taken:* replacing NumericLocalAnalysis's walk at 3c.

### 3.5 What 3c keeps

3a's walk, maps, holder cells, rule (b) and tail-call hold; 3b's dispatch, fold, with route and Script aliases; the
direct-eval overlay and capture; eval code's copy-out; `Execute`'s signature; every Annex B lowering; the engine.

## 4. Rulings carried

| Item | Records | 3c |
|---|---|---|
| (lxxiii)(2) CI-1/CI-2 | 118a's narrow reading | kept: L232 keeps the two terms, the function site its inherited term; the goal never decides (3.1); CI-1/CI-2 carried to 3g's design |
| (lxxiii)(4) budgets | compile <=6, development <=3, diag 0, modules 0 | stated for RB-15/16; a diag run needs an owner grant (Q-155-100 option 1, 128a's form) |
| (lxxiii)(5) step c | pre-draft the 35c/73a stop | Q-155-101 (contingent), section 6 |
| (lxxiii)(6) reading (t) at 3c | DE2's names as the lowering reads them | cannot be met for non-arrow functions (3.2.3); Q-155-99 |
| (lxxiii)(7) scan shapes | rescanned (5.4) | |
| (lxxiii)(8) CI-25 | placements kept | FF1's forward reference taken (3.1); `Execute`'s lists, `CaptureDirectEvalPrivateNames`, the jump fallbacks stay placed (132a) |
| 94a, 98a, 105a, 90a, 131a | | sections 6-10 |
| reading (t)'s parameterBindings gap | carried to A-3's records; carry-forward 7's part discharged at R3 ((lxxi)(1)) | unchanged: `arguments` in parameterBindings stays VisitBlock L98's branch |

## 5. Residuals and records

| Name | Shape | Answer | Status |
|---|---|---|---|
| **R-3c-1** (new) [code + RECORDED] | an arrow without parameter expressions whose body declares a var or top-level function of a parameter's name: one environment by the model, but the bridge keeps the name (BridgeScopes L238 filters non-arrows only) and VisitBlock makes a fresh body binding (L206-211) | `3c-19` `undefined:undefined` at R3 and 3c, node `5:6`; B-1 probe `ff2-arrow-destructured` `undefined` (105a reads it against the reference, so any move stops) | **kept, not 3c's** (DE2's names for arrows: 3d, whose design meets 105a's stop) |
| **R-3c-2** (new) [inference] | a generator's body bindings are made after its initial `yield` (CreateFunction L461-462), so a separate binding is seeded at the first `next()`, not at the call: a parameter closure leaked by an initialiser and called between the two could change the seed | no input; spec seeds at the call | recorded open; DIAG only if a draft is wanted |
| **R-3c-3** (new) [S] | FF6's left sites (3.3) | equal by construction | carried to 3d or the cleanup |
| **R-3c-4** (new) [S] | NumericLocalAnalysis's parameter walk (3.4) | a tier policy | carried to the cleanup; not FF2's cell |
| **R-3c-5** (new) [inference] | FF1 at class code outside functions: the computed key's and static field's own expression (not a function) keep R3's surrounding mode (3.1) | e.g. a key `[x = 1]` with `x` undeclared, sloppy at R3 and 3c | recorded open; not FF1's function site |
| R-3a-7 (CI-9) | VisitBlock L101's lexical flag | `3a-41` `object|object` (node `object|function`) | **reach stated**: 3c changes L98's predicate only; unmoved; to 3e |
| CI-1 / CI-2 | 114a-M4, SI-4 | | carried (4); 3g's design asks if no 3x commit reads the goal |
| 3a's and 3b's residuals | R-3a-1..8, R-3b-12, R-3b-13, E-1..E-3 | | unchanged (3c changes no holder, frame, walk, alias or engine) |

### 5.4 The four scan shapes, rescanned ((lxxiii)(7)) [scan + code]

3c's change touches none of their mechanisms: CI-11's `VisitUnaryExpression` L67-80 (no `IsArrowFunction` change, 3.3);
CI-12's Script-level `function arguments` (Script FF4 is false; no PDIR Script in any gated input); CI-13's boundary
(CreateFunction L346-352) and `TryResolveEvalShadow`'s name test (VisitIdentifier L40-41) are unchanged, and a new body
binding lies inside the boundary, where the walk returns false (L60-74) as it did for the parameter; CI-14's
`ArgumentsChain` (Resolutions L590-646) meets a body-scope `arguments` only through VisitBlock L101, whose predicate
changes only for NSXA shapes (0). **Rescan** (`work/design/scan3c-design.js`, approximate classes CI11, CI12, CI13A,
CI13, CI14, with `cross_ci.py`, output `scan-out/cross-ci.txt`): snippets-d-82 21 inputs (CI12 3, CI13A 2 = `3a-48`,
`3a-49`, CI13 1 = `3a-48`, CI14 16 by this loose heuristic), e-eval-neg 2 (CI12), every other gated population 0; **no
input holding a CI shape holds a class on which 3c's change is not the identity** (FPEV, APEV, MOV; PDIR, PDIRS, NSXA are 0
everywhere). RB-6c's exact counts stand as recorded (`b1/c3a/scan-rb6c/scan-output.txt`: snippets C2all 2, C2 1; test262
SI4 52, SI6 5, C2all 1). The gated stage's paper check repeats the rescan against the candidate's diff [open].

## 6. Step c: the timing test and 90a's end

[code] `DeclarationDenseSourceTests.ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount` (R3
`Broiler.JS/Broiler.JavaScript.Compiler.Tests/DeclarationDenseSourceTests.cs` L33-105): 500 and 2,000 lines `function
f<i>(){return <i>;}` compiled through `JSContext.Eval` (a Script), once untimed, then three alternating samples; the
medians must satisfy `wide < baseline * 8.0`. **What 3c adds per function**: `MapFunctionFacts` copies four more bools and
a type test (constant); the program's `IsStrict` is read once; the composition is built only for functions with a
separate environment and parameters (none here: no parameters), and the lazy pass over `model.Scopes` is not made; the one
facts read at the top of `CreateFunctionCore` replaces `ParameterNamesOf`'s; FF6's reads use the same object; the
deleted `HasUseStrictDirective` was a constant-time scan here (the first statement is a `return`); VisitBlock adds one
field read per block; the hoisting loop's skip test is a null check when nothing was handed over. **Per declaration**:
nothing. Every new read is O(1) per function; the composition is O(d x p) per function with parameter expressions (its
body's declarations times its parameters), linear in the source. A per-call scan of `model.Functions` or of a node-keyed
table (a quadratic term, about 16x) is what the design forbids [S].

**History** [RECORDED, `b1/*/c/check-step.txt` STEPC lines, `timing.txt`]: 8 redo commit takings: two failed once and
passed their 35c rerun (`c1-taking1-111a` 8.1x, 4039/499 ms, rerun 15.2 s; `c3a-r` 8.3x, 3755/450 ms, rerun 13.3 s);
six passed first (`c1`, `c1a`, `c2r`, `c3a`, `c3b-g` 15.988 s, `c3b-r` 14.507 s). The reference failed once (9.4x,
2606/277 ms) and passed its rerun (records L980). A passing taking prints no ratio (spec L575), so the margin is unknown.
**Under 90a's end** (spec L592-593, records L927): at 3c a timing-only fail-then-pass stops after the rerun (the 35c/73a
stop); both failing stops. Prediction: no test moves; the timing test passes at its first taking with probability about
6 in 8 by the recorded rate, independent of 3c [inference]; a stop is then Q-155-101.

## 7. The snippets (DRAFTS; not step inputs)

### 7.1 The set

`rb14/snippets-3c/`: **23** draft snippets, each a Script printing one line `<name> => <value>` (devcheck-v13.py's form),
written by `work/design/gen_snippets3c.py`; `expected.tsv` (devcheck's form), `expected-rows.tsv` (predicted 3c,
predicted 3b = R3 with its basis, node v22, edition, directions, mechanism, the sha256 of v13's row text `"<name> =>
<value>\n# exit=0\n"` for 3c and 3b), `MANIFEST.sha256` (the 23 `.js`). node v22's answers (`work/design/node-answers.tsv`)
equal the edition column on every row (the generator stops otherwise). **They change no step input**: adding them to step
d, or running them outside the development check, is the owner's (89a, 94a, 128a's form; re-plan 5.2); Q-155-100 asks.
No number reuses a lost text's (there is none for 3c).

| Group | Snippets |
|---|---|
| FF1 corrections | `3c-01` (parenthesised directive in functions), `3c-02` (Script), `3c-03` (eval code), `3c-04` (class computed key), `3c-05` (static field function), `3c-06` (static field arrow store, DIAG) |
| FF1 controls | `3c-07` (directive, later directive, escaped, heritage), `3c-23` (Function constructor) |
| FF4 corrections | `3c-08` (var without initialiser), `3c-09` (arrow seed), `3c-10` (function declaration of a parameter's name), `3c-11` (generator), `3c-12` (async), `3c-13` (methods, constructor), `3c-14` (body eval, DIAG), `3c-15` (strict outer) |
| FF4 controls | `3c-16` (V009's shape), `3c-17` (patterns without expressions), `3c-18` (`var arguments`), `3c-19` (R-3c-1, DIAG: a kept wrong answer), `3c-22` (arrow V010) |
| FF6 controls | `3c-20` (Annex B copies out no generator or async block function), `3c-21` (generator, async, async generator, generator method bodies) |

**DECISIVE**: `3c-01`, `3c-04`, `3c-08`, `3c-09`, `3c-10`. **DIAG**: `3c-06` (R3's answer, low), `3c-14` (3c's, medium),
`3c-19` (a kept wrong answer). Every other row EXPECT.

### 7.2 Answers [oracle: node; inference: R3 and 3c]

| Snippet | Predicted 3c | Predicted 3b (R3) | node v22 = edition | Against 3b / $REF |
|---|---|---|---|---|
| 3c-01-paren-directive-functions | `false:false` | `true:true` (high) | `false:false` | toward |
| 3c-02-paren-directive-script | `sloppy` | `ReferenceError` (high) | `sloppy` | toward |
| 3c-03-paren-directive-eval | `number:undefined:number` | `number:undefined:undefined` (high) | same as 3c | toward |
| 3c-04-class-computed-key-function | `strictKey` | `sloppyKey` (medium) | `strictKey` | toward |
| 3c-05-static-field-function | `true` | `false` (medium) | `true` | toward |
| 3c-06-static-field-arrow-store (DIAG) | `ReferenceError:undefined` | `sloppy:number` (low) | `ReferenceError:undefined` | toward |
| 3c-07-directive-controls | `true:true:false:true` | same (high) | same | unmoved |
| 3c-08-function-var-noinit-seeded | `1,2,1` | `1,2,2` (high) | `1,2,1` | toward |
| 3c-09-arrow-var-noinit-seeded | `1,2,1` | `undefined,2,1` (high) | `1,2,1` | toward |
| 3c-10-function-decl-named-as-parameter | `function,number` | `function,function` (high) | `function,number` | toward |
| 3c-11-generator-v010 | `2,1` | `2,2` (high) | `2,1` | toward |
| 3c-12-async-v010 | `2,1\|3,1` | `2,2\|3,1` (high) | `2,1\|3,1` | toward |
| 3c-13-methods-v010 | `2,1\|5,1\|6,1\|4` | `2,2\|5,5\|6,6\|4` (high) | node's | toward |
| 3c-14-eval-reads-separate-var (DIAG) | `2,1` (medium) | `2,2` (high) | `2,1` | toward |
| 3c-15-strict-outer-v010 | `2,1` | `2,2` (high) | `2,1` | toward |
| 3c-16-body-var-not-parameter-control | `outer,inner` | same (RECORDED V009) | same | unmoved |
| 3c-17-nonsimple-noexpr-control | `3,2\|function` | same (high) | same | unmoved |
| 3c-18-var-arguments-separate-control | `object,true` | same (high) | same | unmoved |
| 3c-19-arrow-var-param-single-env (DIAG) | `undefined:undefined` | same (high) | `5:6` | unmoved (kept wrong) |
| 3c-20-kinds-annexb-control | `function,undefined,undefined,undefined` | same (high) | same | unmoved |
| 3c-21-kinds-behaviour-control | `123:7:12true:45` | same (high) | same | unmoved |
| 3c-22-arrow-v010-control | `2,1` | same (high) | same | unmoved |
| 3c-23-dynamic-function-directive-control | `true,false,SyntaxError` | same (high) | same | unmoved |

**Totals**: 14 toward (12 EXPECT/DECISIVE, 2 DIAG), 9 unmoved (one a kept wrong answer). Against `$REF` as against 3b
[inference, medium: commits 1 to 3b change none of these mechanisms; commit 2 changed only the source of the parameter
names, with equal values].

### 7.3 The existing snippets at 3c's step d (94a) [scan + inference]

**3c's compiled code is identical to 3b's on every input that holds none of**: a parenthesised directive (PDIR, PDIRS), a
function in R3-sloppy class code (MOV), a function or arrow with parameter expressions and a body var-scoped name equal to
a parameter (FPEV, APEV), a `var arguments` in a non-simple list without expressions (NSXA); the FF6 and program-facts
reads give equal values everywhere (3.1, 3.3). `snippets-d-82` holds none (`scan-out/snippets82-summary.json`; tests
reader `snippets-reach.tsv`), so **all 82 are predicted unmoved against 3b and at their 3b answers against `$REF`**
[inference, high]. In particular:
- `3a-48` and `3a-49` (`1:1` at 3a and 3b; node `2:1`): their body declares no `var a` (the eval string does), so the
  composition is empty and nothing changes; the eval's `var` lands as at 3b. Unmoved (a kept wrong answer of FF4's family,
  FF5/RS2's matter at 3e).
- `3a-41` (`object|object`; node `object|function`): parameter expressions, so L98's predicate is true both ways; L101's
  flag kept (3.2.4). Unmoved.
- `3a-12`, `s12-blockargs` (block function `arguments` under parameter expressions): `arguments` is no parameter;
  composition empty; L732/L839 untouched. Unmoved.
- 125a's 29 rows and 129a's four, `3a-24`/`3a-37` (RangeError), `3b-17` (TypeError, 126a): unmoved; a drift of any is a
  STOP ((lv) M-2; (lxviii)(5)).

## 8. B-1 probes

**None proposed** [S]. A probe runs as indirect eval code; the shapes that would show 3c's corrections are the drafts'
own, and a probe whose reference answer differs from node's DIFFs under 99a at the reference and every commit before 3c
(105a's exception is the owner's). The existing set [scan: `b1probes86-summary.json`]: `ff2-default-shadow-var` (6) and
`ff2-generator-default` (1) are FPEV (seeded from the parameter: unmoved, MATCH); `ff2-arrow-destructured` is ASV
(R-3c-1: unchanged `undefined`, read against the reference by 105a: passes); every other probe holds no 3c class: MATCH
as at 3b. *Not taken:* twins of `3c-08`/`3c-10` as probes (each would DIFF at the reference and at 1 to 3b).

## 9. Predictions per step

Against `$REF` every step adds 3c's moves to those of commits 1 to 3b (as `b1/c3b-r` observed them, RB-11); against 3b,
only 3c's. Counts are 3b's observed ones (`b1/c3b-r/*/check-step.txt` SUMMARY lines) [RECORDED]. Under Q-155-99's
option 1 (recommended):

| Step | Against 3b | Against `$REF` (SUMMARY) | Why |
|---|---|---|---|
| **a** (P and K) | equal row for row (no accepted -> crashed) | `stop=0 note=1374 rows=213926` | P: no parser change. K: every compile runs 3c's code; the composition at 1 K input (`staging/sm/Function/parameter-redeclaration.js`, `f1(a = 0) { var a; }`, never called), class-code functions compiled strict (9 CKF inputs; static fields not scanned in K [open]), PDIR 0 [scan, tests reader]; risk: a lowering crash (risk 2) |
| **b** | equal row for row | `stop=0 note=700 rows=107196` | the closure suites and the FF tests (Issue912LabeledFunctionTests, Issue914ArgumentsParamVarEnvTests, Issue814DerivedConstructorEvalSuperTests, ClassFieldInitializerEvalSuperTests, Issue828WithClosureUnscopablesTests, Issue921EvalWithOrderingTests) passed at 3b; Issue914's nine sources answer as node does [oracle, tests reader] |
| **c** | equal row for row | `stop=0 note=0 rows=7552` | no test reaches a 3c correction (3.1's C# scan); the timing test: section 6 (a fail-then-pass is a stop, Q-155-101) |
| **d** | **2 moves, allowed**: `d\|probe\|V010-FF4` `"2,2"` -> `"2,1"`; `d\|vec\|semantics/scopes/ff4/0002` `classified-divergence\|value: str:"2,2"` -> `match (divergence no longer holds)\|value: str:"2,1"` | `stop=0 note=191 rows=111716` (189 against `$REF`: 3b's 187 plus these two, admitted L2148, L2258; 2 against 3b, allowed by `allow-prev.txt` rows 1-2) | FF4 (3.2); everything else unmoved: the 82 snippets (7.3), the 86 B-1 probes (8; `ff2-arrow-destructured` equal to the reference, `blockargs-arrow-non-simple-after` `function\|fn` by the manifest), the bundle's probes (V009 `"outer"`, V011 1, V044 `"#m"`, V049-V054 as at 3b), the 111,409 vector scripts (FPEV `ff4/0002` moves, `ff4/0003` unmoved; MOV `ne1/0017` unmoved) [scan: `vectors-summary.json`, `bundle-probes-summary.json`] |
| **e-eval-neg** | equal row for row | `stop=0 note=0 rows=694` | FPEV/APEV/MOV/PDIR/NSXA 0; the 192 parameter-expression files hold no body var of a parameter's name, so the composition is empty; the 64 with a body `var arguments` keep L98's branch (predicate true both ways); 16 Script directives and 1 function directive read the same under both rules [scan] |
| **e-annexb-neg** | equal row for row | `stop=0 note=0 rows=2102` | 8 parameter-expression files (`*-func-skip-dft-param`), composition empty; L732/L839 untouched; no class code, no PDIR [scan] |
| **e-class-neg** | equal row for row | `stop=0 note=0 rows=5924` (its 33 failing rows as at 3b and `$REF`) | 10 MOV files (3.1), none strictness-observable [scan + read]; kinds (GEN 398, ASY 258, AGN 492, AAR 14, ACC 737 files) value-identical (3.3); 708 files acorn refused, 706 of them negative early-error tests, 2 `grammar-field-accessor` (auto-accessors) [scan, tests reader] |

Under Q-155-99 option 2 or 3 step d has no move (note 189, the allow file empty) and V010 waits for 3d. Any other move, at
any step, stops (Q-155-7's pattern; 131a).

## 10. The allow file under 98a (against 3b)

`rb14/allow-prev-3c.draft.tsv` (written by `work/design/gen_allow3c.py`, which reads the previous answers from
`b1/c3b-r/d/rows.tsv` L213 and L38172 and checks the admit rows L2148 and L2258): **two rows**, FF4's listed moves, each
admitted against the reference and predicted here (98a), in 3a's filed form (`b1/c3a-r/allow-prev.txt` rows 1-2, V015 and
`ff5/0004`): `d d|probe|V010-FF4 "2,2" "2,1" ...` and `d d|vec|semantics/scopes/ff4/0002 classified-divergence|value:
str:"2,2" match (divergence no longer holds)|value: str:"2,1" ...`. The vector's new answer is inferred from
`ff5/0004`'s observed form; the gated stage's (xlv) key-form check confirms both against the candidate before filing
[open]. The filed file is the two rows without the draft's comment lines, as `b1/c3a-r/allow-prev.txt` is. Steps a, b, c,
e: no row. No draft snippet has a row (they are no step input).

## 11. The commit message (draft)

```text
SJL-15: read the model's strictness, separate variable environments and function kinds (SJL-15.5 commit 3c)

The lowering reads three of the model's function facts in place of its own (rows FF1, FF4
and FF6; FF2 has nothing left to move):

- Strictness: a function's and the program's FunctionFacts.IsStrict replaces the
  compiler's directive test, which is deleted. The program keeps its module and
  forced-strict terms and a function its inherited strictness, so the parse goal still
  decides nothing. A parenthesised "use strict" is no longer read as a directive, and a
  function written in a class's computed key or static field initialiser is strict, as
  class code is.
- Separate variable environment: where the model says a function's variable environment
  is separate, a body var or top-level function declaration named like a parameter gets
  a binding of its own, starting from the parameter's value (a var) or the function
  object, so parameter closures keep the parameter (probe V010: 2,2 to 2,1). The names
  are the model's declarations of the function's body that are parameter names (reading
  (t), answer <Q-155-99's answer>). A body var arguments follows the model's fact too.
- Kinds: the model's IsAsync and IsGenerator replace the tree's flags where the compiler
  holds the function's facts; the values are the same.

Left as they are: an arrow without parameter expressions whose body declares a var of a
parameter's name keeps its own body binding (for the declarations commit); strict eval
code's own environment keeps the compiler's test; the Annex B arrow sites and the
lexical flag of a body var arguments (for the arguments and aliases commit).

<the two attribution trailers, exact, last: inserted only into the message file written at commit time ($TRAILERS_FILE), which the message check reads>
```

## 12. Owner-reserved points (drafted questions; nothing asked)

Numbered from NEXT_Q `Q-155-99`, each at most 1,000 characters, options recommended first. **Not drafted as questions**
[S]: FF4's two listed moves (admitted, predicted: 98a); 131a's wording read as FF4 (section 1, a session point unless the
session doubts it); FF6's partial take and `Kind` (3.3); FF2's residues (3.4); R-3c-1 to R-3c-5 (recorded).

### Q-155-99: how 3c builds reading (t)'s names

**Blocks:** 3c's candidate (mk-tree), RB-15; ask before it.

**Question (as asked):**

> Q-155-99 (SJL-15.5, commit 3c). Ruling (lxxiii)(6) builds reading (t)'s names at 3c, the body vars and functions that
> share a parameter's name in a function whose variable environment is separate, from 'DE2's names as the lowering reads
> them', leaving DE2's model read to 3d. 3c's paper design found that the parser bridge leaves exactly those names out of
> every non-arrow function's hoisting list (BridgeScopes.cs L238-248). As worded, 3c cannot give V010 its own binding,
> FF4's listed and admitted move. Reading the model's body declarations for these names at 3c computes nothing twice, but
> reads part of DE2 one commit early. Changing the bridge is outside the compiler folder. How should 3c build the names?

**Options** (recommended first):

1. **"Model's declarations at 3c (Recommended)"**: 3c copies, for each function the model gives a separate environment,
   its body's var and function declarations that are parameter names into the per-function facts. V010 and vector
   ff4/0002 move at 3c as listed; 3d still moves every hoisting-list read. Reads (lxxiii)(6) otherwise.
2. **"Arrows at 3c, functions at 3d"**: 3c keeps (6)'s words, serving arrows only (their names are in the list); V010 and
   ff4/0002 move at 3d with DE2, and 3c's allow file is empty. FF4 is split over two commits.
3. **"FF4 wholly to 3d"**: as Q-155-95's option 3 for FF4 alone; 3c is FF1, FF6 and FF2's re-check.

**Notes:** a bridge change (dropping the filter) is outside the folder (83a) and not offered; re-deriving the names from
the tree is what reading (t) forbids. Seen: (lxxiii)(6), reading (t), 131a, 74a, 83a; design-3c 3.2.

### Q-155-100: 3c's predicted answer changes that no gated input sees

**Blocks:** 3c's development checks (RB-15); a step-d input change would also precede RB-16's first gated step.

**Question (as asked):**

> Q-155-100 (SJL-15.5, commit 3c). Your answer 131a says any unlisted answer change stops to you. Commit 3c's design
> predicts changes beyond FF4's two listed moves (V010, vector ff4/0002), all toward the edition and node, on shapes no
> gated input holds (0 in the snippets, B-1 and bundle probes, vectors, e steps; test262 inputs at step a compile only):
> with the model's strictness a parenthesised 'use strict' is no directive, and functions in a sloppy class's computed keys
> or static field initialisers are strict, as class code is; FF4's own binding also starts at the parameter's value in
> arrows, and takes a body function declaration of a parameter's name. 23 draft snippets show them (node's answers). How
> should they be handled?

**Options** (recommended first):

1. **"Own diag run, as 128a (Recommended)"**: one separate run of the 23 drafts on 3c's candidate (budget one), outputs
   read by hand against node's; a different answer is a design revision before any gated step. The changes are named in
   the design, the commit message and the records commit; step d's inputs stay as they are.
2. **"Make them step-d inputs"**: add the drafts to step d by a v13 list change, with the reference and 3b taken for them
   and admission rows for the 14 toward moves (a dated text), before 3c's first gated step.
3. **"Record only"**: name them in the design, the message and the records commit; no run of the drafts.

**Notes:** 14 toward (two DIAG), 9 controls, one a kept wrong answer (R-3c-1); avoiding the FF1 moves would need the
compiler's own strictness test beside the model's, a second computation FF1's cell removes. Seen: 89a, 94a, 128a, 131a.

### Q-155-101 (contingent; pre-drafted under (lxxiii)(5)): a timing-only step-c stop at 3c

**Asked only** if 3c's step c stops on the timing test alone (`STEPC fail-then-pass` or `STEPC both-failed`); the gated
stage's paper check re-drafts it with that stage's facts. **Blocks:** 3c's step d.

**Question (as asked; the fail-then-pass form, `<...>` filled from `check-step.txt` and `timing.txt`):**

> Q-155-101 (SJL-15.5, commit 3c, step c). The timing test (2,000 vs 500 top-level functions, bound 8.0x) failed at 3c's
> step c, <ratio>x (<wide> ms vs <base> ms), and its same-binary 35c rerun passed in <duration>. 90a's host-timing
> reading covered commits up to 3b; from 3c the 35c/73a stop applies, so the stage stopped. 3c's design adds no
> per-declaration work (one facts lookup per function, as before; nothing on these sources). History: 2 of 8 redo
> takings failed once and passed (8.1x, 8.3x); the reference failed once (9.4x) and passed. Every other step-c test
> passed as at 3b. How should this taking be read?

**Options** (recommended first): 1. **"Host timing, continue (Recommended)"**: both takings reported with times and
ratio, the stage goes on to d and the e steps, the label map takes c -> c-35c; this commit only; both failing still stops.
2. **"Host timing for 3c to 3g"**: the same for the rest of the series (reads 90a and 131a wider). 3. **"Measure first"**: a
locked measurement (72a's form) before reading it. **The both-failed form** asks the same facts with options "Measure
first (Recommended)", "Retake step c once", "Hold 3c".

## 13. Risks the review should test

1. **The composition's source**: the Function scope found by `Kind == Function` and `Node` a `FunctionNode`
   (DeclarationsWalk L2116; an if-clause function's implicit Block scope shares the node, L3196, and is excluded by kind);
   `!IsLexical`, kinds `Var`/`Function`, one entry per name, function over var; built only where the fact holds.
2. **The bindings' order**: the seed after the parameters' initialisers (the body block's `InitList` inside `lambdaBody`);
   a hoisted declaration's `PostInit` on the body binding; arrows' double creation avoided (the hoisting loop's skip);
   the new binding a `JSVariable` cell outside the scalar and numeric tiers; generators (R-3c-2) and the state-machine
   rewrite of a new body variable (`3c-11`, `ff2-generator-default`); async (`3c-12`); class constructors (`3c-13`).
3. **`IsLexical = false`** on the new binding: eval capture (`GetVisibleVariables`, `GetImmediateVarEnvNames`,
   `GetDirectEvalLexicalBindingNames`, FastFunctionScope L746-785) and `IsAnnexBHoistingBlocked` (FastCompiler L918-930);
   `3c-14` (DIAG).
4. **FF1's two sites**: the kept terms (114a-M4); the one `ProgramNode` entry; class-code corrections' R3 answers
   (`3c-04` to `3c-06`, medium and low); no other place where R3's inherited mode is sloppy inside class code (decorators:
   the model visits class decorators with the outer context, element decorators with the class's, DeclarationsWalk
   L2546, L2564; not traced at R3 [open]).
5. **FF6**: equality by construction (bridge L41, L54, L91; walk L2060-2061, L2490); the left sites (R-3c-3).
6. **Identity on the gated inputs** (7.3, 9): every input without PDIR, PDIRS, MOV, FPEV, APEV, NSXA compiles to 3b's
   code; any move of an existing snippet, probe or vector stops (94a, 105a, 131a).
7. **Step c** (6): every new read O(1) per function; a fail-then-pass stops (Q-155-101).
8. **CI-13**: no new scope level between the function's root and the body block; `TryResolveEvalShadow` returns false for
   the body binding as for the parameter (VisitIdentifier L60-74).
9. **The allow rows' exact forms** (10), confirmed against the candidate.

## 14. Changes at review

None yet: RB-14's lenses, fixer and verifier follow, and the fixer records its changes here.
