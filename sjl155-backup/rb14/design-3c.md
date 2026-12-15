# SJL-15.5 B-1 redo, stage RB-14: the design of commit 3c, function facts (a new text, written 2026-12-15)

## 0. What this text is [S]

- **Written on 2026-12-15** (stage RB-14, paper only), under the owner's answers 131a ("3c function facts (strict mode,
  separate parameter environment, async/generator kind)"), 132a and reading (u) (the correspondence table governs which
  rows commit 3 owes), 133a, and 87a's standard (a fresh, reviewed paper design with predictions from the real
  populations before any gated run). It is the first design of 3c [inference]: no 3c text is shown ever to have been
  written (re-plan 1.2 labels this row INFERENCE, "absence; basis: the records named"); the records' "texts lost" for
  3c-3g (records L1114 (lxxi)(6), L1116; the records reviewer cited L1112) is read as the pending task, not as a lost text. It was written **after SJL-15.5 runs were
  seen** (3a's and 3b's gated steps, RB-6c to RB-11). Section 14 lists what RB-14's fixer changed after the four review
  lenses.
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
  `spec-v13.md` (`7638a510`) L575-593 (step c), L691 (B1REF_COMMIT_ORDER), L1005-1020 (development checks), 2.2 (allow
  files); `admit-v13.tsv` (`fec84c53`); `b1/c3b-r` (3b's gated rows: `d/rows.tsv` `a768671a`, check-step summaries);
  `b1/c3a-r/allow-prev.txt`; the four RB-14 review lenses' scratch under `rb14/work/review-*`.
- **Tags** as design-3b 0 uses them: `[code]` read at R3 `f711a2b0` (`C/` = `Broiler.JS/Broiler.JavaScript.Compiler/`,
  `P/` = `Broiler.JS/Broiler.JavaScript.Parser/`, `F/` = the Frontend, read at R3 = `159fd811`'s bytes); `[RECORDED]`
  a record's answer with file:line; `[scan]` this stage's scans (`work/design/scan3c-design.js` revision 3, node
  v22.23.5's bundled acorn, a restatement of ECMA-262's rules, deciding nothing; the tests reader's
  `work/read-tests-and-moves/scan3c.js` `e79cda47`; the predictions reviewer's `work/review-predictions/review_scan.js`
  `2e06c38a` where named); `[oracle]` node v22.23.5 (`/opt/node22/bin/node`, `work/design/run-node.js` byte-equal to
  RB-2c's, `25545466`); `[spec]` this design's trace of ECMA-262; `[inference]`; `[open]`; `[LOST]`; `[S]` a session
  point with its alternative not taken.
- **Status.** Reviewed by RB-14's four read-only lenses (model soundness, predictions, records, feasibility) and revised
  by its fixer (section 14); an independent verifier follows. No candidate exists; nothing was built or run but node v22
  and `python3 -I -B` (Python 3.13.18) under `rb14/work/`. Owner-reserved points are drafted as questions in section 12
  from **Q-155-99** (NEXT_Q); nothing is asked, admitted or decided. The draft step inputs (`snippets-3c/`) are not in
  `b1/inputs`, `b1probes` or v13. No model identifier or e-mail address appears in this package; the message draft
  carries a placeholder for its trailers.

## 1. What binds commit 3c

**The family and its rows.** 131a (VERBATIM, records L1119): "3c function facts (strict mode, separate parameter
environment, async/generator kind) ... Any unlisted answer change stops to you. ... The timing step has no leniency from
3c on, so at least one timing stop is likely." Under 132a and reading (u) (records L1120, L1122) the correspondence
table's field 5 governs. Its rows (corr `18345e2b`, `e989ee08`; quoted with ` | ` between fields: row, COL, fact,
class, commit that moves it, check, expected, flagged; `...` marks an omission):

- FF1 (L13): "FF1 | :44 | Strictness | Same | 3 (FunctionFacts.IsStrict replaces HasUseStrictDirective) | TOOL P/K; CS
  Issue912LabeledFunctionTests; probes V049-V054 | no move | -".
- FF2 (L14): "... | 2 (FastCompiler.EarlyErrors' HasSimpleParameterList and CollectParameterNames deleted), 3
  (FunctionFacts.HasSimpleParameterList, ParameterNames, HasParameterExpressions) | ... | no move | -".
- FF4 (L16): "FF4 | :47 | A separate var environment for the body | Correction of Broiler.JS (V010); same otherwise | 3
  (FunctionFacts.HasSeparateVariableEnvironment; the separate environment made wherever the model says) | probe V010;
  vector semantics/scopes/ff4/0002 (part E); CS Issue914ArgumentsParamVarEnvTests; t262 subset | C1 FF4 (C1T:20): V010
  \"2,2\" -> \"2,1\"; parts A, D, E | -".
- FF6 (L18): "FF6 | :49 | Function kind and the eval code's inherited flags | Same | 1 (InheritedContext built from the
  model for eval requests), 3 (FunctionFacts.Kind/IsAsync/IsGenerator) | probes V049-V054; CS
  Issue814DerivedConstructorEvalSuperTests, ClassFieldInitializerEvalSuperTests (and DirectEvalStrictnessAndHeritageTests
  if PR-155-15's file is filed) | no move | -".
- SC2 (L8), its body-separation part: "... | 3 (with, eval, class-body and body-separation kinds from the model) | ... |
  no move, but FF4's separation: C1 FF4 (C1T:20), listed under FF4 | -".

**131a's "separate parameter environment"** [S]: read as FF4, the separate **variable** environment. Basis: Q-155-95's
own option 3 called FF4 "the separate parameter environment" (re-plan L673, RECORDED), and FF4 is the only FF row whose
cell names a separation. The model distinguishes the two: a separate parameter environment (FDI steps 19-20) is
`!IsStrict && HasParameterExpressions` and is no member (`F/DeclarationTables.cs` L433-435 [code]); 3a's FF5 eval-shadow
boundary already approximates it (Resolutions L286). *Not taken:* reading 131a as handing 3c the parameter environment of
steps 19-20 (no row's cell names it; it would re-open 3a's FF5 boundary). If the session doubts the reading, it is an
owner answer read differently and goes to the owner.

**131a's "async/generator kind" and FF6's `Kind`** [S]: FF6's field 5 names `FunctionFacts.Kind/IsAsync/IsGenerator`
for commit 3. 3c takes `IsAsync`/`IsGenerator` and places the `Kind` part (the `IsArrowFunction` and class-kind
decisions) in the series as R-3c-6, at 3e (section 5): the cell is commit 3's, and 3c-3g are commit 3, so the cell is
met inside the series; 131a's words are not read as narrowing the cell. *Not taken:* reading 131a's "async/generator
kind" as narrowing FF6's cell to the two flags (an owner answer read differently: it would go to the owner as a
question); taking `Kind` at 3c (it widens the path guard into 3a's and 3b's files for no answer change, 3.3).

**Readings and rulings** [RECORDED]: reading (t) (records L68; 12-06 L53, VERBATIM: "commit 3's
SeparateVariableParameterNames is read as a composition of FF4, DE2 and FF2, since the model has no var-name fact for it
to compute a second time; the parameterBindings gap ... is carried to A-3's records"); ruling (lxxiii) (records L1118):
(2) "CI-1/CI-2: 118a's recorded narrow reading; 3c's FF1 keeps 'isModuleCompilation || forcedStrict ||' and replaces
only the directive term"; (4) budgets per commit "compile <=6, development <=3, diag 0, modules 0"; (5) "Step c from 3c
on: each gated stage's paper check pre-drafts the 35c/73a stop question; 90a's stop stands"; (6) "Reading (t) at 3c
built from FF4, FF2 and DE2's names as the lowering reads them; 3d moves DE2's read to the model"; (7) "every 3x paper
check rescans all four" scan shapes CI-11..CI-14; (8) CI-25's placements kept. 74a: "No Frontend change" (design-3b
L50-51, RECORDED); 83a: a fix outside the compiler folder comes back to the owner. 94a: a snippet a commit moves stops
step d; 98a: a move against the previous commit is allowed only when admitted against the reference and predicted in an
allow file written before the first gated step; 105a: `ff2-arrow-destructured 1 * reference` ("any other move stops";
spec L691-697; recorded as "a base-engine residual ... for later work", records L975). 90a: "3c and later keep the
35c/73a stop" (records L927; spec L592-593).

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
| **FF4** (with SC2's body separation) | a body var or top-level function declaration named like a parameter, in a function whose model says its variable environment is separate, gets a binding of its own in the body (reading (t)'s composition); VisitBlock's `var arguments` proxy reads the model's fact | `HasSeparateVariableEnvironment`, `ParameterNames`, the Function scope's `Declarations` (`!IsLexical`, `Var`/`Function`) | `C/Syntax/FastCompiler.ModelFacts.cs` (map); `C/Declarations/FastCompiler.CreateFunction.cs` (hand-over); `C/Statements/FastCompiler.VisitBlock.cs` L36-107 | V010 `"2,2"` -> `"2,1"`, vector `ff4/0002`; **the same correction at other keys (arrows, generators, async functions, methods, function declarations of a parameter's name) unlisted by key** (3.2, Q-155-100) |
| **FF6** | the AST's `.Async`/`.Generator` replaced by the model's `IsAsync`/`IsGenerator` where the compiler holds the function's facts at the site | `FunctionFacts.IsAsync`, `IsGenerator` | CreateFunction L332, L461, L502, L521, L526, L536, L1102-1103; `C/FastCompiler.cs` L691, L768, L800, L834; `C/Syntax/FastCompiler.Resolutions.cs` L677-678 | no move (values equal by construction, 3.3) |
| **FF2** | re-check only: no read left to move | - | (3.4) | no move |

**Left** [S]: FF4 for eval code (the compiler's own `isDirectEvalCompilation && IsStrictMode` arm, 3.2.5); the Annex B
arrow sites `C/FastCompiler.cs` L731-737 and L838-843 (R-3c-7, 3e with AB1's rest); R-3a-7's lexical flag at VisitBlock
L101 (3e); FF6's `Kind` part (R-3c-6, 3e); FF6 at FastFunctionScope's constructor, the four statement visitors and the
static planner (R-3c-3, 3d); the arrow single-environment residue (R-3c-1, 3d); FF3, FF5's rest, AB1's rest (3e); DE1,
DE2, SC1, SC2's other kinds (3d); NE1 (3f); RS1's `TryResolveBinding` half, FC1 (3g); the engine.

## 3. The change

### 3.0 Files (declared for the path guard; all inside the compiler folder) [S]

| File | Change |
|---|---|
| `C/Syntax/FastCompiler.ModelFacts.cs` | `FunctionParameterFacts` gains `IsStrict`, `HasSeparateVariableEnvironment`, `IsAsync`, `IsGenerator` and `SeparateVariableNames` (3.2); `MapFunctionFacts` copies them, records the program's `IsStrict` (one `ProgramNode` entry; a second throws) and builds the composition from the model's Function scopes, in one pass plus one lazy pass over `model.Scopes` (3.1, 3.2) |
| `C/FastCompiler.cs` | the constructor takes the program's `IsStrict` from `MapFunctionFacts` (L211) and L232 reads it in place of `HasUseStrictDirective(jScript)`; `HasUseStrictDirective` and `IsUseStrictDirectiveLiteral` deleted with CI-25's forward-reference comment (L468-493); FF6 at L691, L768, L800, L834; the pending hand-over field beside `pendingAnnexBFunctionNames` (L75) |
| `C/Declarations/FastCompiler.CreateFunction.cs` | one facts read at the top of `CreateFunctionCore` (before L118); L255 reads `facts.IsStrict`; FF6 at L332, L461, L502, L521, L526, L536 and in `TryPlanScalarReplacement` (L1102-1103, its one caller L138 passing the flags); the composition handed to the body block beside L403-406 (3.2) |
| `C/Statements/FastCompiler.VisitBlock.cs` | the body block consumes the hand-over and makes the separate bindings (3.2); L98's predicate reads `HasSeparateVariableEnvironment` (3.2.4); the hoisting loop skips a name the composition made |
| `C/Syntax/FastCompiler.Resolutions.cs` (3a's) | `HoldsFrameBindings` (L675-680) reads the facts' `IsGenerator`/`IsAsync` in place of the AST's (FF6) |

**Per Q-155-99's answer** (the path guard compares the changed paths with this list exactly, spec 5.6 L1108):

- **Option 1** (recommended) and **option 2**: the five files above. Under option 2 the composition is built for arrows
  only, from the hoisting list in VisitBlock (their names are in it), so `ModelFacts.cs` carries no `SeparateVariableNames`
  and no `model.Scopes` pass; the files stay five.
- **Option 3** (FF4 wholly to 3d): four files, `ModelFacts.cs`, `FastCompiler.cs`, `CreateFunction.cs` and
  `Resolutions.cs`; VisitBlock's L98 predicate is FF4's site and goes with FF4 to 3d [S]. *Not taken:* keeping L98's
  change at 3c under option 3 (five files).
- The message's FF4 paragraph (section 11) changes with the answer; the allow file is empty under options 2 and 3.

**Unchanged** [S]: `DirectEvalSupport.cs` (no `Execute` signature change: CI-25's `Execute` lists stay placed),
`VisitIdentifier.cs`, `VisitCallExpression.cs`, `Parse.cs`, `FastFunctionScope.cs`, the statement visitors,
`NumericLoopPlanner.cs`, `NumericLocalAnalysis.cs`, `CreateClass.cs`; nothing outside the folder (`P/Bridge`,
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
`FunctionNode` or `StaticBlock`: a class without a constructor gets a synthetic constructor that is no `CreateFunction`
call, CreateClass L711-737 [code]). The model's function `IsStrict` is `outer.Strict || useStrict`
(`F/DeclarationsWalk.cs` L2050-2053) [code]. **The inherited term is kept** [S]: under 114a-M4 the compiler's
`IsStrictMode` is true through `isModuleCompilation` while the model's Eval-goal program and its functions are not
strict; reading `facts.IsStrict` alone would make those functions sloppy, a goal-dependent move CI-1 carries. *Not
taken:* `facts.IsStrict` alone.

**The directive and the non-simple-list early error** [code]: the model's `IsStrict` can never come from a directive in
a compiled function with a non-simple parameter list: `useStrict` comes from `FirstUseStrict` over
`ExpressionStatement.Directive` (`F/DeclarationsWalk.cs` L2052-2053), which the parser sets only inside a prologue that
starts with a `StringLiteral` token (`F/Parser.Statements.cs` L104-121), and `useStrict && !simple` is EE0072
(DeclarationsWalk L2093-2094), so the library refuses such a source. For a function with a non-simple list the only
R3/model difference is therefore the parenthesised form, which R3 compiled strict and wrongly, with no early error (the
compiler's own check was deleted at commit 2): draft `3c-30` (toward).

**`HasUseStrictDirective` and its literal test are deleted** (L468-493), and with them CI-25's forward reference
(L489-490, "commit 3 reads FunctionFacts.IsStrict in place of HasUseStrictDirective") [code; CI-25 placement "FF1's 3x
commit", RECORDED rb8/carried-items.md L527-528]. After 3c `git grep HasUseStrictDirective` in Broiler.JS is empty
(at R3: 4 hits, `C/Declarations/FastCompiler.CreateFunction.cs` L255 and `C/FastCompiler.cs` L232, L468 and L490 (the
comment); L482 is `IsUseStrictDirectiveLiteral`'s call [code]).

**Where the two rules differ: FF1's unlisted corrections** (field 7 says "no move") [code + oracle + scan]:

1. **A parenthesised `"use strict"`.** The bridge returns a parenthesised expression as its inner node with
   `WasParenthesized` set (`P/Bridge/BridgeTreeBuilder.Expressions.cs` L203-211); `HasUseStrictDirective` tests only
   `IsStringLiteral` and the raw token (`Broiler.JavaScript.Ast/AstExpressionExtensions.cs` L77-89; FastCompiler L468-493),
   so R3 takes `("use strict");` as a directive, and keeps scanning past a parenthesised string. The library's prologue
   ends at a non-`StringLiteral` token (`F/Parser.Statements.cs` L104-121). Node and the edition (clause 11.2.1, a
   directive is a whole `StringLiteral` statement [spec]) agree with the model. Snippets `3c-01` (functions), `3c-02`
   (Script), `3c-03` (eval code), `3c-30` (a non-simple list): R3 strict, 3c sloppy, toward.
2. **Class code R3 compiles sloppy.** The model's class context is strict for the heritage, keys and elements
   (`F/DeclarationsWalk.cs` L2429 [code]). R3 sets `IsStrictMode` only around the heritage (CreateClass L288-296; the
   only other writers are CreateFunction L260/L635, DeferredBody L92/L108 and FastCompiler L334/L342, `git grep`); it
   compiles methods, accessors, constructors and static blocks strict (`forceStrictMode`/`createClass`, CreateClass
   L610-789), and the instance fields of a class **with an explicit constructor**, whose initialisers `InitMembers`
   visits inside `CreateFunction(constructor, ..., createClass: true)` (CreateClass L698-710; CreateFunction L254-260).
   It compiles three places under the surrounding mode: a **computed key** (L455-483, with only a run-time strict scope
   for stores in a key, L147-160), a **static field initialiser** (L548-574), and the **instance field initialisers of a
   class with no explicit constructor**: CreateClass L711-737 pushes a bare `FastFunctionScope` for the synthetic
   constructor and calls `InitMembers` (CreateFunction L882-935), which visits each initialiser without setting
   `IsStrictMode`, and the synthetic constructor is built by `JSFunctionBuilder.New` without `EnableStrictMode` (L735)
   [code]. A function or arrow written in any of the three becomes strict at 3c. Snippets `3c-04` (key), `3c-05`
   (static field function `this`), `3c-06` (static field arrow store, DIAG), `3c-24` (constructor-less instance field
   function `this`, with a constructor-ful control), `3c-25` (its arrow store, DIAG), `3c-26` (its arrow's direct eval
   `var`), `3c-27` (its function's `arguments` mapping), `3c-28` (its function's Annex B copy-out). The compiled key or
   field expression itself (outside any function) keeps R3's mode: 3c changes only the function site [S] (R-3c-5).
3. **What follows the flag** [code]: strictness at the function site is not only `this` and a store. Every mechanism
   keyed on `isStrictFunction` or `IsStrictMode` turns with it, in both directions (a newly strict class-code function
   loses each sloppy behaviour below; a parenthesised-directive function, newly sloppy, gains it): in `CreateFunction`,
   `sloppyFacts` and with it the eval-shadow boundary (L347-352), the Annex B hand-over `pendingAnnexBFunctionNames =
   isStrictFunction ? null : ...` (L403-405), 3a's holder (L411), `HoldsFrameBindings`' input (L475), `coerceThis` and
   the run-time strict flag (`EnableStrictMode`/`EnableNonStrictThis`, L526-534, L554-556, L581-584), the legacy
   `caller`/`arguments` own properties (L590-591), the named function expression's read-only binding (L706); in the body,
   `IsStrictMode` decides `AppendAnnexBOuterBindingAssignments` (FastCompiler L812), the mapped `arguments` object
   (VisitIdentifier L626), identifier resolution through `with` (VisitIdentifier L568), stores to undeclared names
   (VisitAssignmentExpression L578, L607), the update/assignment target check (L116; InternalUpdateExpression L69), and
   the direct-eval call: `useActivationBinding = evalArrow != null && !IsStrictMode ...` (VisitCallExpression L211) and
   `Constant(IsStrictMode)` (L323), which becomes `DirectEvalCodeIsStrict` and the eval program's `forcedStrict`, and
   the eval's lexical-capture list (L945); 47 lines of the folder name `IsStrictMode` at R3 (`git grep`), writes included. A library-accepted
   input cannot meet a compiler-side strict-only error the library did not raise (e.g. `VerifyIdentifierForUpdate`),
   because the library's early errors already use the model's strictness [inference].
4. **No difference** where the rules agree: a real directive, one after a plain string, an escaped one (neither takes it),
   a template, an expression statement that is not a lone literal, the heritage (control `3c-07`), the Function
   constructor's body (control `3c-23`), the tiering recompile's `'use strict';(...)` wrapper (`BuiltIns/Function/
   JSFunction.cs` L412-420 [code]), and an instance field of a class with an explicit constructor (`3c-24`'s control).

**Reach** [scan]: parenthesised directives (PDIR, PDIRS) are 0 in every gated input: the K-accepted test262 rows (93,169
scanned by the tests reader; the predictions reviewer's records cover all 97,239 K rows but the 17 raw/json ones, J and V
included, and find 0), the three e populations, `snippets-d-82`, `b1probes-86`, the bundle's probes (tests reader,
`scan3c.js` `e79cda47`, outputs `corpus-K-reach.tsv` `9c0235c7`, `reach3c-summary.json` `4e1d9d50`,
`snippets-reach.tsv`, `b1probes-reach.tsv`, `bundle-probes-reach.tsv`); and in the step-b/c C# test sources (`git grep
-nE` for a parenthesised `'use strict'`/`"use strict"` over `Broiler.JS/*Tests*`: no line printed). The class-code
functions 3c makes strict (MOV, `scan3c-design.js` revision 3: two flags, the model's strictness and R3's, with the
constructor-less instance field rule; `work/design/scan-out-r3/`) are **held, not observed**:

- **e-class-neg 26 files** (revision 2 counted 10): the 10 static-field and key shapes (`static-field-anonymous-function-
  {length,name}`, `static-field-init-this-inside-arrow-function`, `super-access-from-arrow-func-on-field`,
  `private-static-field-shadowed-by-method-on-nested-class`, each in both trees: `.length`, `.name`, an arrow's lexical
  `this`, a successful `super` store, an arrow returning a string) and 16 constructor-less instance-field files:
  `fields-anonymous-function-length` x2 (`.length`), `private-field-as-{function,async-function,arrow-function,
  async-arrow-function}` x2 (each returns `'test262'` called as `this.#m()`), `nested-direct-eval-err-contains-arguments`
  x2 and `nested-private-direct-eval-err-contains-arguments` (expressions tree): the eval text's `arguments` is the
  field-initialiser early error (PerformEval's additional rule), raised before the text runs, so `executed` stays false
  either way, while at 3c the eval is strict eval code with its own variable environment
  (`useActivationBinding` false) and an R3-sloppy one is not: a route change with the same answer [code + inference];
  `nested-indirect-eval-contains-arguments` x2 and `nested-private-indirect-eval-contains-arguments`: an indirect eval is
  global code, untouched by the arrow's strictness. MOVO (an approximate strictness-observable heuristic) 3, MOVE (a
  direct eval in the function's own code) 3: the three direct-eval files above, each read by hand.
- **Step d keys 11**: `snippets-d-82` 1 (`s12-function-kinds`, row `fk-class-field-arrow`: `(a, c = 2) => a + c`, 3 either
  way); `b1probes-86` 4 (`ff6-field-arrow-arguments` and `ff6-field-arrow-newtarget`: an arrow in a constructor-less
  field whose direct eval text is `'if (0) arguments; "ok"'` / `'if (0) new.target; "ok"'`, the first an early error before
  evaluation, the second declaring nothing, so strict eval changes the route, not the answer; `pn1-field-arrow`: a direct
  eval of `'if (0) this.#p; "ok"'`, the private names passed apart from the strict flag (L323's `privateNames`)
  [inference, medium]; `ff6-key-object-method-in-field`: the object method made strict is never called, and the eval sits
  in the field's own expression, R3's mode at 3c (R-3c-5)); bundle probe `V044-NE1` (a static private field's function
  read for `.name`); vectors 5: `ne1/0017` and `ne1/0018` (`.name`), `ee0130/0001` (`arguments.length` of a
  no-parameter function: 2 mapped or not), `ea0005/0003` (`eval('arguments')` in a field arrow: the early error as above),
  `d32/0002` (`new.target` in a field arrow: undefined).
- **Step a, K** [scan, predictions reviewer, `review_scan.js` `2e06c38a`, `build_records.py` `17e231cf`,
  `out/rs3-summary.json` `1bc0adab`]: MOV in **115 files** (95 by revision 2's rule, 20 instance-field only), compiled
  only.
- **Steps b and c (C#)** [scan, approximate raw text: the predictions reviewer's `cs_field_scan.py` `9758df08`,
  `out/cs-fields.tsv`; each site read by hand]: step c `CompilerTests.cs` L3833-3850 (`[() => { }] = 1` and `static
  [() => { }] = 1`: key arrows read through `ToPropertyKey`, their source text); `Issue725Tests.cs` L216, L222, L246
  (static) and L228, L234 (constructor-less instance fields; `.name` only); `Issue749Tests.cs` L143 (`static f = () =>
  this`) and L153 (`f = () => this.v`, lexical `this`); `TaggedTemplateMemberTagTests.cs` L73-74 (`#f = function () {
  return this === c ... }`, called as ``this.#f`x` ``, so `this` is `c` either way); step b
  `ClassFieldInitializerEvalSuperTests.cs` L52 (`x = (() => super.foo())()`, "6" either way) and L61 (`x = eval('var f =
  () => super.foo(); f();')`: the eval sits in the field's own expression, R3's mode at 3c (R-3c-5)). Design 3.1's earlier
  statement that the only computed-key arrow, `BuiltInsTests.cs` L569, is in no gated project stands for that file;
  `CompilerTests.cs` L3839 is in step c's project.

So **no gated step observes FF1's corrections**, though gated inputs hold the moved functions; 131a's "any unlisted
answer change stops to you" is met by asking in advance (Q-155-100).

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
DE2 the var-scoped names, as reading (t) reads them, and nothing is computed a second time: the three are the model's. A
parameter named `arguments` is a parameter name, so the composition holds a body `var arguments` of such a function
(FDI steps 15-16: `"arguments"` in parameterNames means no arguments object, and step 28.e.i.4 seeds the body var from
the parameter): draft `3c-29` (DIAG).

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
 // in the hoisting loop (L62-L212): a name the composition made is skipped, tested FIRST in the loop body, before the
 // holder's `arguments` test (L69-70) and the `var arguments` branch (L82-107)
```

**The skip's place** [S]: the composition's skip is the first test in the hoisting loop's body, ahead of L69-70 and of
L82-107. Otherwise, for an arrow (whose list keeps the names) or for any function once 3d reads the model's declarations,
L82-107's `var arguments` branch would materialise and seed an arguments object where the function has none
(`argumentsObjectNeeded` false when `arguments` is a parameter). At 3c a non-arrow function's list never holds these names
(the bridge drops them), so the order matters for arrows now and for every function from 3d (R-3c-8).

[code] Why this gives FDI's order: the body block's `InitList` (its variables' `Init`, then their `PostInit`) is emitted at
the block's top by `Scoped` (VisitProgram L18-21), inside `lambdaBody`, which the function emits after the parameters'
`bodyInits` and the root's `PostInitList` (CreateFunction L436-464); so each seed reads the parameter after its
initialiser ran. A hoisted function declaration's binding is `previousScope.GetVariable(name)` from the body block
(CreateFunction L94, L211-216, L670-672), which finds the body binding first, so its `PostInit` runs in the body block after the
seeds. References in the body find the body binding (the walk from the body block); parameter closures are compiled
before the body (CreateFunction L354-395, L426) and find the parameter. No new scope level is added (CI-13, 5.4).

**Answers** [oracle; inference for 3c]: V010 and `ff4/0002` `"2,1"` (from `"2,2"`); `3c-08` `1,2,1` (R3 `1,2,2`); `3c-09`
`1,2,1` (R3 `undefined,2,1`); `3c-10` `function,number` (R3 `function,function`); `3c-11` generator, `3c-12` async,
`3c-13` methods, `3c-15` strict outer: node's (R3 `2,2`-type); `3c-29` `1,1,2` (R3 `1,2,2`, DIAG: the identifier
`arguments` has resolution paths of its own, VisitIdentifier L488, L568, L626 and Resolutions' `ArgumentsChain`, not
traced for a body binding of that name); controls `3c-16` (V009's shape), `3c-17` (patterns without expressions: one
environment), `3c-18`, `3c-22` unmoved; `3c-14` (a body direct eval reads the body binding: `2,1`, DIAG, medium: a direct
eval captures the visible variables innermost first, VisitCallExpression L880-887). V011 (`function f(a = 1) { var a;
return a; }`), vector `ff4/0003`, B-1 probes `ff2-default-shadow-var` (6) and `ff2-generator-default` (1): the binding is
new but its value is the parameter's, read before any write: unmoved.

#### 3.2.3 Why not (lxxiii)(6) as worded, the alternatives, and what option 1 leaves to 3d [S]

"DE2's names as the lowering reads them" are `HoistingScope`'s, which for non-arrow functions omit every name the
composition needs (3.2.1). Within (6) as worded only arrows could be served at 3c: V010, `ff4/0002` and every non-arrow
shape would move at 3d, and 3c's allow file would be empty (option 2 of Q-155-99). Moving FF4 wholly to 3d (option 3)
follows Q-155-95's option 3 for FF4 alone: the split 131a did not choose, re-offered because the bridge's filter changes
its premise. Changing the bridge's filter is outside the folder (83a) and is not offered. Re-deriving the names from the
AST is what reading (t) forbids. Option 1 reads part of DE2 from the model at 3c for this composition only; 3d still
moves every `HoistingScope` read (re-plan 3.2). Because (6) was ruled after SJL-15.5 runs were seen, reading it otherwise
is the owner's (section 12).

**What option 1 leaves to 3d (R-3c-8)** [code + inference]: when 3d replaces `HoistingScope` with `Scope.Declarations`
(re-plan 3.2), the bridge's parameter-name filter (BridgeScopes L237-248) no longer screens the list, so 3d must (a)
reproduce "no binding of its own" for a single-environment non-arrow function (`F/SemanticModel.cs` L1210-1216: such a
`var` "creates no binding and is that parameter's binding"), (b) keep skipping, for non-arrow functions too, the names
3c's composition makes (the skip above), and (c) settle R-3c-1 (arrows with one environment) under 105a's stop on
`ff2-arrow-destructured`.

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
  non-simple arrow; R-3c-7): AB1's matter, to 3e with R-3a-7's split; their proxy and the model differ only without
  parameter expressions (AFNX 0 in every gated input [scan]; node `function|fn` either way, `tm-05`, `tm-06`). Re-plan
  3.1 put "`HasSeparateVariableEnvironment` in place of the `!HasSimpleParameterList` proxy" at 3c and re-plan 3.3's 3e
  scope does not list these two sites; R-3c-7 names them so 3e's design takes them.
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
non-generator, non-async branch). Equal by construction; placed at **3d**, which takes the lowering's scope pushes (SC1).
*Not taken:* passing the facts to FastFunctionScope's constructor and exposing them to the statement visitors at 3c (two
more files and a constructor signature, for no answer change); placing them at 3e.

**`Kind`** [S]: no new read at 3c. The lowering's kind decisions (`IsArrowFunction`, 32 reads in 10 files, among them
3a's and 3b's files and CI-11's site `VisitUnaryExpression` L68; `createClass`/`forceStrictMode`) take the same values as
`Kind == Arrow` and the class kinds; moving them at 3c widens the path guard into 3a/3b's files for no answer change.
Today `Kind` is read for the eval-request flags (ModelFacts L83-117) and the variable scope (Resolutions L324, L369).
FF6's cell names `Kind` for commit 3, so the part is placed in the series as **R-3c-6, at 3e**, which takes CI-11's site
and 3a's files (section 1, 5). *Not taken:* every `IsArrowFunction` read to `Kind == Arrow` at 3c; placing R-3c-6 at 3d.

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
parameterBindings gap, carry-forward 7's part discharged at R3, (lxx) OP-9 and records L1113). Outside the folder the
bridge keeps its own parameter-name set (`P/Bridge/BridgeScopes.cs` L109-121, L152-164) for `AnnexBFunctionNames` (AB1,
3e; the owner's under 83a). *Not taken:* replacing NumericLocalAnalysis's walk at 3c.

### 3.5 What 3c keeps

3a's walk, maps, holder cells, rule (b) and tail-call hold; 3b's dispatch, fold, with route and Script aliases; the
direct-eval overlay and capture; eval code's copy-out; `Execute`'s signature; every Annex B lowering; the engine.

## 4. Rulings carried

| Item | Records | 3c |
|---|---|---|
| (lxxiii)(2) CI-1/CI-2 | 118a's narrow reading | kept: L232 keeps the two terms, the function site its inherited term; the goal never decides (3.1); CI-1/CI-2 carried to 3g's design |
| (lxxiii)(4) budgets | compile <=6, development <=3, diag 0, modules 0 | stated for RB-15/16 (7.4); a diag run needs an owner grant (Q-155-100 option 1, 128a's form) |
| (lxxiii)(5) step c | pre-draft the 35c/73a stop | Q-155-101 (contingent), section 6 |
| (lxxiii)(6) reading (t) at 3c | DE2's names as the lowering reads them | cannot be met for non-arrow functions (3.2.3); Q-155-99 |
| (lxxiii)(7) scan shapes | rescanned (5.4) | |
| (lxxiii)(8) CI-25 | placements kept | FF1's forward reference taken (3.1); `Execute`'s lists, `CaptureDirectEvalPrivateNames`, the jump fallbacks stay placed (132a) |
| 94a, 98a, 105a, 90a, 131a | | sections 6-10 |
| reading (t)'s parameterBindings gap | carried to A-3's records; carry-forward 7's part discharged at R3 ((lxx) OP-9; records L1113) | unchanged: `arguments` in parameterBindings stays VisitBlock L98's branch |

## 5. Residuals and records

| Name | Shape | Answer | Status |
|---|---|---|---|
| **R-3c-1** (new) [code + RECORDED] | an arrow without parameter expressions whose body declares a var or top-level function of a parameter's name: one environment by the model, but the bridge keeps the name (BridgeScopes L238 filters non-arrows only) and VisitBlock makes a fresh body binding (L206-211) | `3c-19` `undefined:undefined` at R3 and 3c, node `5:6`; B-1 probe `ff2-arrow-destructured` `undefined` (105a reads it against the reference, so any move stops) | **kept, not 3c's** [S]: 105a recorded `ff2-arrow-destructured` as "a base-engine residual ... for later work" (records L975) and reads it against the reference; placed at 3d (DE2's names for arrows), whose design meets 105a's stop. *Not taken:* correcting it at 3c (a 105a stop and a DE2 change). Named in Q-155-100's asked text |
| **R-3c-2** (new) [inference] | a generator's body bindings are made after its initial `yield` (CreateFunction L461-462), so a separate binding is seeded at the first `next()`, not at the call: a parameter closure leaked by an initialiser and called between the two could change the seed | no input; spec seeds at the call | recorded open; DIAG only if a draft is wanted |
| **R-3c-3** (new) [S] | FF6's left sites (3.3): FastFunctionScope's constructor, four statement visitors, NumericLoopPlanner | equal by construction | carried to **3d** (SC1's scope pushes); not taken: 3e |
| **R-3c-4** (new) [S] | NumericLocalAnalysis's parameter walk (3.4) | a tier policy | carried to the cleanup: no table cell names it (not FF2's facts), so this places nothing of commit 3 outside the series |
| **R-3c-5** (new) [inference] | FF1 at class code outside functions: the computed key's, the static field's and a constructor-less class's instance field's own expression (not a function), including a direct eval written directly there, keep R3's surrounding mode (3.1) | e.g. a key `[x = 1]` or a constructor-less field `f = (y = 1)` with the name undeclared, sloppy at R3 and 3c (node ReferenceError); `ClassFieldInitializerEvalSuperTests.cs` L61's eval and `ff6-key-object-method-in-field`'s eval stay R3's eval route | recorded open; not FF1's function site |
| **R-3c-6** (new) [S] | FF6's `Kind` part: the lowering's `IsArrowFunction` reads (32 in 10 files) and class-kind decisions (`createClass`/`forceStrictMode`) | equal by construction | placed at **3e** with CI-11's site (`VisitUnaryExpression` L68) and 3a's files; not taken: 3d |
| **R-3c-7** (new) [S] | the Annex B arrow proxy sites `C/FastCompiler.cs` L731-737 and L838-843 (`!HasSimpleParameterList` for a non-simple arrow's block function named `arguments`/`eval`) | AFNX 0 in every gated input; node `function\|fn` either way | placed at **3e** with AB1's rest; not taken: 3c |
| **R-3c-8** (new) [code + inference] | under Q-155-99 option 1: 3d's obligations from 3c's composition once the bridge's filter no longer screens the list (3.2.3: no own binding for single-environment non-arrow functions; the skip for non-arrows; R-3c-1 under 105a) | none at 3c | carried to **3d**'s design |
| R-3a-7 (CI-9) | VisitBlock L101's lexical flag | `3a-41` `object|object` (node `object|function`) | **reach stated**: 3c changes L98's predicate only; unmoved; to 3e |
| CI-1 / CI-2 | 114a-M4, SI-4 | | carried (4); 3g's design asks if no 3x commit reads the goal |
| 3a's and 3b's residuals | R-3a-1..8, R-3b-12, R-3b-13, E-1..E-3 | | unchanged (3c changes no holder, frame, walk, alias or engine) |

### 5.4 The four scan shapes, rescanned ((lxxiii)(7)) [scan + code]

3c's change touches none of their mechanisms: CI-11's `VisitUnaryExpression` L67-80 (no `IsArrowFunction` change, 3.3);
CI-12's Script-level `function arguments` (Script FF4 is false; no PDIR Script in any gated input); CI-13's boundary
(CreateFunction L346-352) and `TryResolveEvalShadow`'s name test (VisitIdentifier L40-41) are unchanged, and a new body
binding lies inside the boundary, where the walk returns false (L60-74) as it did for the parameter; CI-14's
`ArgumentsChain` (Resolutions L590-646) meets a body-scope `arguments` only through VisitBlock L101, whose predicate
changes only for NSXA shapes (0). **Rescan** (`work/design/scan3c-design.js` revision 3, approximate classes CI11, CI12,
CI13A, CI13, CI14, with `cross_ci.py`, output `scan-out-r3/cross-ci.txt`): snippets-d-82 21 inputs (CI12 3, CI13A 2 =
`3a-48`, `3a-49`, CI13 1 = `3a-48`, CI14 16 by this loose heuristic), e-eval-neg 2 (CI12), every other gated population
0; **no input holding a CI shape holds a class on which 3c's change is not the identity** (FPEV, APEV, MOV, MOVE, MOVB;
PDIR, PDIRS, NSXA are 0 everywhere). RB-6c's exact counts stand as recorded (`b1/c3a/scan-rb6c/scan-output.txt`:
snippets C2all 2, C2 1; test262 SI4 52, SI6 5, C2all 1). The gated stage's paper check repeats the rescan against the
candidate's diff [open].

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
nothing (the facts lookups at FastCompiler L768/L800 are per block-function declaration, as at R3, and linear). Every new
read is O(1) per function; the composition is O(d x p) per function with parameter expressions (its body's declarations
times its parameters), linear in the source. A per-call scan of `model.Functions` or of a node-keyed table (a quadratic
term, about 16x) is what the design forbids [S].

**History** [RECORDED, `b1/*/c/check-step.txt` STEPC lines, `timing.txt`]: 8 redo commit takings: two failed once and
passed their 35c rerun (`c1-taking1-111a` 8.1x, 4039/499 ms, rerun 15.2 s; `c3a-r` 8.3x, 3755/450 ms, rerun 13.3 s);
six passed first (`c1`, `c1a`, `c2r`, `c3a`, `c3b-g` 15.988 s, `c3b-r` 14.507 s). The reference had three step-c takings
(records L980, L985): the first passed, the second failed once (9.4x, 2606/277 ms) and passed its 35c rerun, the third
passed outright and is the reference's step c (107a). A passing taking prints no ratio (spec L575), so the margin is
unknown. **Under 90a's end** (spec L592-593, records L927) and 131a ("The timing step has no leniency from 3c on, so at
least one timing stop is likely"): at 3c a timing-only fail-then-pass stops after the rerun (the 35c/73a stop); both
failing stops. Prediction: no test moves; the timing test passes at its first taking with probability about 6 in 8 by the
recorded rate, independent of 3c [inference]; a stop is then Q-155-101.

## 7. The snippets (DRAFTS; not step inputs)

### 7.1 The set

`rb14/snippets-3c/`: **30** draft snippets (23 by the designer, `3c-24`..`3c-30` added by the fixer after review), each a
Script printing one line `<name> => <value>` (devcheck-v13.py's form), written by `work/design/gen_snippets3c.py`
(revision 2); `expected.tsv` (devcheck's form), `expected-rows.tsv` (predicted 3c, predicted 3b = R3 with its basis, node
v22, edition, directions, mechanism, the sha256 of v13's row text `"<name> => <value>\n# exit=0\n"` for 3c and 3b),
`MANIFEST.sha256` (the 30 `.js`). node v22's answers (`work/design/node-answers.tsv`) equal the edition column on every
row (the generator stops otherwise). **They change no step input**: adding them to step d, or running them outside the
development check, is the owner's (89a, 94a, 128a's form; re-plan 5.2); Q-155-100 asks. The re-plan planned no new
snippet for 3c (re-plan 3.1 v13 needs, 5.1); these are drafts for Q-155-100, not a change to that plan unless the owner
chooses its option 2. Numbering: no other 3c text is known (section 0; [inference]).

| Group | Snippets |
|---|---|
| FF1 corrections | `3c-01` (parenthesised directive in functions), `3c-02` (Script), `3c-03` (eval code), `3c-30` (non-simple list), `3c-04` (class computed key), `3c-05` (static field function), `3c-06` (static field arrow store, DIAG), `3c-24` (constructor-less instance field function, constructor-ful control), `3c-25` (its arrow store, DIAG), `3c-26` (its arrow's direct eval `var`), `3c-27` (its `arguments` mapping), `3c-28` (its Annex B copy-out) |
| FF1 controls | `3c-07` (directive, later directive, escaped, heritage), `3c-23` (Function constructor) |
| FF4 corrections | `3c-08` (var without initialiser), `3c-09` (arrow seed), `3c-10` (function declaration of a parameter's name), `3c-11` (generator), `3c-12` (async), `3c-13` (methods, constructor), `3c-14` (body eval, DIAG), `3c-15` (strict outer), `3c-29` (a parameter named `arguments`, DIAG) |
| FF4 controls | `3c-16` (V009's shape), `3c-17` (patterns without expressions), `3c-18` (`var arguments`), `3c-19` (R-3c-1, DIAG: a kept wrong answer), `3c-22` (arrow V010) |
| FF6 controls | `3c-20` (Annex B copies out no generator or async block function), `3c-21` (generator, async, async generator, generator method bodies) |

**DECISIVE**: `3c-01`, `3c-04`, `3c-08`, `3c-09`, `3c-10`. **DIAG**: `3c-06` (R3's answer, low), `3c-14` (3c's, medium),
`3c-19` (a kept wrong answer), `3c-25` (R3's answer, medium: a live run-time strict flag not traced), `3c-29` (3c's,
medium: `arguments`' own resolution paths). Every other row EXPECT.

### 7.2 Answers [oracle: node; inference: R3 and 3c]

| Snippet | Predicted 3c | Predicted 3b (R3) | node v22 = edition | Against 3b |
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
| 3c-24-ctorless-instance-field-function | `true:true` | `false:true` (medium) | `true:true` | toward |
| 3c-25-ctorless-instance-field-arrow-store (DIAG) | `ReferenceError:undefined` | `sloppy:number` (medium) | `ReferenceError:undefined` | toward |
| 3c-26-ctorless-instance-field-eval-var | `undefined:undefined` | `number:undefined` (medium) | `undefined:undefined` | toward |
| 3c-27-ctorless-instance-field-arguments-mapping | `1` | `9` (medium) | `1` | toward |
| 3c-28-ctorless-instance-field-annexb | `undefined` | `function` (medium) | `undefined` | toward |
| 3c-29-parameter-named-arguments (DIAG) | `1,1,2` (medium) | `1,2,2` (medium) | `1,1,2` | toward |
| 3c-30-paren-directive-non-simple | `false` | `true` (high) | `false` | toward |

**Totals**: 21 toward (5 DECISIVE, 12 EXPECT, 4 DIAG), 9 unmoved (8 EXPECT, 1 DIAG: a kept wrong answer). **Against
`$REF`** the same directions are expected [inference, medium: commits 1 to 3b change none of these mechanisms; commit 2
changed only the source of the parameter names, with equal values]; no draft was run at `$REF` or at any commit, so this
is checked only under Q-155-100 option 2 (which takes the reference's rows for them).

### 7.3 The existing snippets at 3c's step d (94a) [scan + inference]

**3c's compiled code is identical to 3b's on every input that holds none of**: a parenthesised directive (PDIR, PDIRS), a
function in R3-sloppy class code (MOV: a computed key, a static field, a constructor-less class's instance field), a
function or arrow with parameter expressions and a body var-scoped name equal to a parameter (FPEV, APEV), a `var
arguments` in a non-simple list without expressions (NSXA); the FF6 and program-facts reads give equal values everywhere
(3.1, 3.3). `snippets-d-82` holds one such input: `s12-function-kinds` (MOV, row `fk-class-field-arrow`, an arrow `(a, c =
2) => a + c` in a constructor-less class's field: strict at 3c, its answer `3` either way, nothing in it observes
strictness; `scan-out-r3/snippets82-summary.json`). So **all 82 are predicted unmoved against 3b and at their 3b answers
against `$REF`** [inference, high]. In particular:
- `3a-48` and `3a-49` (`1:1` at 3a and 3b; node `2:1`): their body declares no `var a` (the eval string does), so the
  composition is empty and nothing changes; the eval's `var` lands as at 3b. Unmoved (a kept wrong answer of FF4's family,
  FF5/RS2's matter at 3e).
- `3a-41` (`object|object`; node `object|function`): parameter expressions, so L98's predicate is true both ways; L101's
  flag kept (3.2.4). Unmoved.
- `3a-12`, `s12-blockargs` (block function `arguments` under parameter expressions): `arguments` is no parameter;
  composition empty; L732/L839 untouched. Unmoved.
- 125a's 29 rows and 129a's four, `3a-24`/`3a-37` (RangeError), `3b-17` (TypeError, 126a): unmoved; a drift of any is a
  STOP ((lv) M-2; (lxviii)(5)).

### 7.4 The development checks D1 and D2 (RB-15) [S]

- **D1** (`b1/dev/c3c-dev1`): the candidate's development object with `B1_DEV_SNIPPETS` = `snippets-d-82` and its
  expected file **`b1/c3b/expected-snippets-3b-dev.tsv` (`43e835d5`) unchanged**, the file 3b's D2 used under (lxiv)
  (records L1099), since all 82 snippets are predicted unmoved (7.3); the bundle's probes; and the B-1 probes
  `b1probes-86` with `--b1-probes` and 105a's five options `--b1ref-list "$B1REF_LIST" --b1ref-order
  "$B1REF_COMMIT_ORDER" --b1ref-probes "$B1REF_PROBES" --commit-id 3c --ref "$REF/d"` (spec L1011-1020; 3c is in the
  order), so `ff2-arrow-destructured` reads `EQUAL` to the reference's answer. CLEAN needs every DECISIVE and EXPECT row
  EQUAL, every B-1 probe MATCH or EQUAL, exception lines 0, build warnings 0 (spec L1005-1012). A row at another answer is
  a design revision (re-reviewed), then D2.
- **D2**: after a revision, the same set; `devcmp-v13.py` against D1 with its substitutions (the folder label; the
  `probes-b1.txt` header, reading (vii)). Up to three checks ((lxxiii)(4): development <=3); not clean after the third is
  DEVSTOP_Q (Q-155-39's form, re-numbered from NEXT_Q then).
- **The 30 drafts do not run in D1 or D2**: their run is Q-155-100's (option 1: one separate diag run in 128a's form on
  the candidate, budget one, outputs read by hand; option 2: step-d inputs).

## 8. B-1 probes

**None proposed** [S]. A probe runs as indirect eval code; the shapes that would show 3c's corrections are the drafts'
own, and a probe whose reference answer differs from node's DIFFs under 99a at the reference and every commit before 3c
(105a's exception is the owner's). The existing set [scan: `scan-out-r3/b1probes86-summary.json`]:
`ff2-default-shadow-var` (6) and `ff2-generator-default` (1) are FPEV (seeded from the parameter: unmoved, MATCH);
`ff2-arrow-destructured` is ASV (R-3c-1: unchanged `undefined`, read against the reference by 105a: passes); four are MOV
(`ff6-field-arrow-arguments`, `ff6-field-arrow-newtarget`, `pn1-field-arrow`, each with a direct eval in a now-strict
arrow (MOVE 3), and `ff6-key-object-method-in-field`), each read by hand as unmoved (3.1 Reach: `"SyntaxError"`, `"ok"`,
`"ok"`, `"SyntaxError"`, their 3b rows); every other probe holds no 3c class: MATCH as at 3b. *Not taken:* twins of
`3c-08`/`3c-10` as probes (each would DIFF at the reference and at 1 to 3b).

## 9. Predictions per step

Against `$REF` every step adds 3c's moves to those of commits 1 to 3b (as `b1/c3b-r` observed them, RB-11); against 3b,
only 3c's. Counts are 3b's observed ones (`b1/c3b-r/*/check-step.txt` SUMMARY lines) [RECORDED]. The e populations'
terser rows (half of each step) were not scanned: `run_test262.py`'s `TERSER_PROFILE` is compress False, mangle True, so
the shapes are kept [inference, high]. Under Q-155-99's option 1 (recommended):

| Step | Against 3b | Against `$REF` (SUMMARY) | Why |
|---|---|---|---|
| **a** (P and K) | equal row for row (no accepted -> crashed) | `stop=0 note=1374 rows=213926` | P: no parser change. K: every compile runs 3c's code. Over all 97,239 accepted K rows but the 17 raw/json ones (T from the tar, J and V by `git cat-file` at R3; predictions reviewer, `out/rs3-summary.json` `1bc0adab`): the composition at 1 file, T052250 `staging/sm/Function/parameter-redeclaration.js` (`f1(a = 0) { var a; }`, never called; sloppy and strict variants); MOV in 115 files (95 by revision 2's rule, 20 instance-field only; J holds 2 MOV rows), compiled strict; APEV, NSXA and PDIR 0 [scan]. Step a compiles only, and a library-accepted input meets no compiler-side strict-only error (3.1 item 3), so the one risk is a lowering crash (risk 2) |
| **b** | equal row for row | `stop=0 note=700 rows=107196` | the closure suites and the FF tests (Issue912LabeledFunctionTests, Issue914ArgumentsParamVarEnvTests, Issue814DerivedConstructorEvalSuperTests, ClassFieldInitializerEvalSuperTests, Issue828WithClosureUnscopablesTests, Issue921EvalWithOrderingTests) passed at 3b; Issue914's nine sources answer as node does [oracle, tests reader]; ClassFieldInitializerEvalSuperTests L52 (a constructor-less field's arrow, now strict: `super.foo()`, "6") and L61 (the field's own eval, R-3c-5: unchanged) [scan + read] |
| **c** | equal row for row | `stop=0 note=0 rows=7552` | no test observes a 3c correction (3.1 Reach, C#: CompilerTests L3833-3850 key arrows read as keys; Issue725 L216-246 `.name`; Issue749 L143, L153 lexical `this`; TaggedTemplateMemberTagTests L73-74 `this` = `c` either way); the timing test: section 6 (a fail-then-pass is a stop, Q-155-101) |
| **d** | **2 moves, allowed**: `d\|probe\|V010-FF4` `"2,2"` -> `"2,1"`; `d\|vec\|semantics/scopes/ff4/0002` `classified-divergence\|value: str:"2,2"` -> `match (divergence no longer holds)\|value: str:"2,1"` | `stop=0 note=191 rows=111716` (189 against `$REF`: 3b's 187 plus these two, admitted L2148, L2258; 2 against 3b, allowed by `allow-prev.txt` rows 1-2) | FF4 (3.2); everything else unmoved: the 82 snippets (7.3; `s12-function-kinds` MOV, unobservable), the 86 B-1 probes (8; four MOV, unobservable; `ff2-arrow-destructured` equal to the reference, `blockargs-arrow-non-simple-after` `function\|fn` by the manifest), the bundle's 171 probes (V009 `"outer"`, V011 1, V044 `"#m"` MOV read for `.name`, V049-V054 as at 3b; 117 are early-error sources acorn refuses, compiled to their SyntaxError at every commit), the 111,377 `d\|vec` rows (111,409 vector scripts dumped; 32 control and budget vectors have no row; 4,864 unicode and early-error scripts acorn did not parse) with FPEV `ff4/0002` moving and `ff4/0003` unmoved, MOV `ne1/0017`, `ne1/0018`, `ee0130/0001`, `ea0005/0003`, `d32/0002` unobservable (3.1 Reach) [scan: `scan-out-r3/vectors-summary.json`, `bundle-probes-summary.json`] |
| **e-eval-neg** | equal row for row | `stop=0 note=0 rows=694` | FPEV/APEV/MOV/PDIR/NSXA 0; the 192 parameter-expression files hold no body var of a parameter's name, so the composition is empty; the 60 non-arrow functions with a body `var arguments` keep L98's branch (predicate true both ways; the 4 arrows of the 64 never reach it, VisitBlock L83); 16 Script directives and 1 function directive read the same under both rules [scan; predictions reviewer for 60/4] |
| **e-annexb-neg** | equal row for row | `stop=0 note=0 rows=2102` | 8 parameter-expression files (`*-func-skip-dft-param`), composition empty; L732/L839 untouched; no class code, no PDIR [scan]; the 14 files acorn refused are 7 negative parse tests and 7 annexB assignment-target-type call-expression files, none with class code or parameter expressions [scan, predictions reviewer] |
| **e-class-neg** | equal row for row | `stop=0 note=0 rows=5924` (its 33 failing rows as at 3b and `$REF`) | 26 MOV files (3.1 Reach), none strictness-observable; 3 hold a direct eval in a now-strict arrow (an early error before evaluation either way) [scan + read]; kinds (GEN 398, ASY 258, AGN 492, AAR 14, ACC 737 files) value-identical (3.3); 708 files acorn refused, 706 of them negative early-error tests, 2 `grammar-field-accessor` (auto-accessors) [scan, tests reader]; no failed e row holds a 3c class [predictions reviewer] |

Under Q-155-99 option 2 or 3 step d has no move (note 189, the allow file empty) and V010 waits for 3d. Any other move, at
any step, stops (Q-155-7's pattern; 131a).

## 10. The allow file under 98a (against 3b)

`rb14/allow-prev-3c.draft.tsv` (written by `work/design/gen_allow3c.py` revision 2, which reads the previous answers from
`b1/c3b-r/d/rows.tsv` L213 and L38172 and checks the admit rows L2148 and L2258): **two rows**, FF4's listed moves, each
admitted against the reference and predicted here (98a), in 3a's filed form (`b1/c3a-r/allow-prev.txt` rows 1-2, V015 and
`ff5/0004`): `d d|probe|V010-FF4 "2,2" "2,1" ...` and `d d|vec|semantics/scopes/ff4/0002 classified-divergence|value:
str:"2,2" match (divergence no longer holds)|value: str:"2,1" ...`; each row's design reference reads "design-3c.md 3.2,
9 (step d) and 10". The vector's new answer is inferred from `ff5/0004`'s observed form; the gated stage's (xlv) key-form
check confirms both against the candidate before filing [open]. The filed file is the two rows without the draft's
comment lines, as `b1/c3a-r/allow-prev.txt` is. Steps a, b, c, e: no row. No draft snippet has a row (they are no step
input). Under Q-155-99 options 2 and 3 the file has no row.

## 11. The commit message (draft)

```text
SJL-15: read the model's strictness, separate variable environments and function kinds (SJL-15.5 commit 3c)

The lowering reads three of the model's function facts in place of its own (rows FF1, FF4
and FF6; FF2 has nothing left to move):

- Strictness: a function's and the program's FunctionFacts.IsStrict replaces the
  compiler's directive test, which is deleted. The program keeps its module and
  forced-strict terms and a function its inherited strictness, so the parse goal still
  decides nothing. A parenthesised "use strict" is no longer read as a directive. A
  function written in a class's computed key, a static field initialiser or an instance
  field initialiser of a class without a constructor is strict, as class code is: it
  gets an unmapped arguments object, no Annex B copy-out and strict direct eval, and a
  function that only a parenthesised "use strict" made strict gets them back.
- Separate variable environment: where the model says a function's variable environment
  is separate, a body var or top-level function declaration named like a parameter gets
  a binding of its own, starting from the parameter's value (a var) or the function
  object, so parameter closures keep the parameter (probe V010: 2,2 to 2,1). The names
  are the model's declarations of the function's body that are parameter names (reading
  (t), answer <Q-155-99's answer>). A body var arguments follows the model's fact too.
- Kinds: the model's IsAsync and IsGenerator replace the tree's flags where the compiler
  holds the function's facts; the values are the same.

Left as they are: an arrow without parameter expressions whose body declares a var of a
parameter's name keeps its own body binding, and the compiler's other kind reads stay
(for the declarations commit and the arguments commit); a class key's or field's own
expression keeps the surrounding strictness; strict eval code's own environment keeps
the compiler's test; the Annex B arrow sites and the lexical flag of a body var
arguments (for the arguments and aliases commit).

<the two attribution trailers, exact, last: inserted only into the message file written at commit time ($TRAILERS_FILE), which the message check reads>
```

Under Q-155-99 option 2 the FF4 bullet names arrows only and says functions follow at the declarations commit, with no
V010 move; under option 3 the FF4 bullet and the "body var arguments" sentence are dropped.

## 12. Owner-reserved points (drafted questions; nothing asked)

Numbered from NEXT_Q `Q-155-99`, each at most 1,000 characters, headers at most 12 characters, option labels at most
five words, options recommended first. **Not drafted as questions** [S]: FF4's two listed moves (admitted, predicted:
98a); 131a's wording read as FF4 and FF6's `Kind` part placed in the series (section 1: session points unless the
session doubts them, then owner answers read differently, to be asked); FF6's partial take (3.3); FF2's residues (3.4);
R-3c-1 to R-3c-8 (recorded).

### Q-155-99: how 3c builds reading (t)'s names

**Header:** `Q-155-99`. **Blocks:** 3c's candidate (mk-tree), RB-15; ask before it.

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
2. **"Arrows now, functions at 3d"**: 3c keeps (6)'s words, serving arrows only (their names are in the list); V010 and
   ff4/0002 move at 3d with DE2, and 3c's allow file is empty. FF4 is split over two commits.
3. **"FF4 wholly to 3d"**: the split your answer 131a did not choose (Q-155-95's option 3, for FF4 alone), offered again
   because the bridge's filter changes its premise; 3c is FF1, FF6 and FF2's re-check.

**Notes:** a bridge change (dropping the filter) is outside the folder (83a) and not offered; re-deriving the names from
the tree is what reading (t) forbids. Under option 1, 3d inherits R-3c-8 (3.2.3). Files per option: 3.0. Seen:
(lxxiii)(6), reading (t), 131a, 74a, 83a; design-3c 3.2.

### Q-155-100: 3c's predicted answer changes that no gated input observes

**Header:** `Q-155-100`. **Blocks:** 3c's development checks (RB-15); under option 2 the step-d input change, the rule
change and the extra runs also precede RB-16's first gated step.

**Question (as asked):**

> Q-155-100 (SJL-15.5, commit 3c). Your answer 131a says any unlisted answer change stops to you. Commit 3c's design
> predicts changes beyond FF4's two listed moves (V010, vector ff4/0002), all toward the edition and node, that no gated
> input observes. With the model's strictness a parenthesised 'use strict' is no directive, and functions in a sloppy
> class's computed keys, static fields and constructor-less instance fields are strict, so they lose mapped arguments,
> Annex B copy-out and sloppy eval. FF4's own binding also covers arrows, generators, methods and function declarations.
> Gated inputs hold such functions (e-class-neg 26 files, 11 step-d keys, 115 step-a files compiled only), each read as
> unobservable. An arrow with one environment keeps its body binding until 3d (105a). 30 draft snippets show the changes
> with node's answers. How should they be handled?

**Options** (recommended first):

1. **"Own diag run (Recommended)"**: one separate run of the 30 drafts on 3c's candidate in 128a's form (budget one),
   outputs read by hand against node's: a different answer on a DECISIVE or EXPECT row is a design revision before any
   gated step; a DIAG row's answer is recorded and read. The changes are named in the design, the commit message and the
   records commit; step d's inputs stay as they are.
2. **"Make them step-d inputs"**: v13 accepts no snippet set listed after RB-4's first lock, so this changes a rule (89a
   and 94a: snippets hashed before RB-4) and the step-start check, and needs a new reference run and a 3b step-d run for
   them (beyond 3c's budgets), admission rows for the 21 toward moves with a dated text, a new list hash and a self-test.
3. **"Record only"**: name them in the design, the message and the records commit; no run of the drafts.

**Notes:** 21 toward (four DIAG), 9 controls, one a kept wrong answer (R-3c-1); avoiding the FF1 moves would need the
compiler's own strictness test beside the model's, a second computation FF1's cell removes. Option 2 departs from the
re-plan's "no new snippet" for 3c (re-plan 3.1, 5.1) and from v13 (spec L723-743, N-30 L1611: step d needs the
B1_SNIPPETS manifest in a cont list recorded by RB-4's first HELD, `b1/logs-v13/gate.log` L10, 2026-12-11T21:15:15Z;
otherwise rc 91). Seen: 89a, 94a, 105a, 128a, 131a; design-3c 3.1, 3.2, 7.

### Q-155-101 (contingent; pre-drafted under (lxxiii)(5)): a timing-only step-c stop at 3c

**Header:** `Q-155-101`. **Asked only** if 3c's step c stops on the timing test alone (`STEPC fail-then-pass` or `STEPC
both-failed`); the gated stage's paper check re-drafts it with that stage's facts. **Blocks:** 3c's step d.

**Question (as asked; the fail-then-pass form, `<...>` filled from `check-step.txt` and `timing.txt`):**

> Q-155-101 (SJL-15.5, commit 3c, step c). The timing test (2,000 vs 500 top-level functions, bound 8.0x) failed at 3c's
> step c, <ratio>x (<wide> ms vs <base> ms), and its same-binary 35c rerun passed in <duration>. Your answer 131a said:
> 'The timing step has no leniency from 3c on, so at least one timing stop is likely.' From 3c the 35c/73a stop applies
> (90a), so the stage stopped. 3c adds no per-declaration work (one facts lookup per function, as before). History: 2 of
> 8 redo takings failed once and passed (8.1x, 8.3x); of the reference's three takings one failed once (9.4x) and passed.
> Every other step-c test passed as at 3b. How should this taking be read?

**Options** (recommended first): 1. **"Host timing, continue (Recommended)"**: both takings reported with times and
ratio, the stage goes on to d and the e steps, the label map takes c -> c-35c; this commit only; both failing still stops.
2. **"Host timing, 3c to 3g"**: the same for the rest of the series (reads 90a and 131a wider). 3. **"Measure first"**: a
locked measurement (72a's form) before reading it. **The both-failed form** asks the same facts with options "Measure
first (Recommended)", "Retake step c once", "Hold 3c".

## 13. Risks the review should test

1. **The composition's source**: the Function scope found by `Kind == Function` and `Node` a `FunctionNode`
   (DeclarationsWalk L2116; an if-clause function's implicit Block scope shares the node, L3196, and is excluded by kind);
   `!IsLexical`, kinds `Var`/`Function`, one entry per name, function over var; built only where the fact holds; a
   parameter named `arguments` included (`3c-29`).
2. **The bindings' order**: the seed after the parameters' initialisers (the body block's `InitList` inside `lambdaBody`);
   a hoisted declaration's `PostInit` on the body binding; arrows' double creation avoided (the hoisting loop's skip, tested
   first, 3.2.2); the new binding a `JSVariable` cell outside the scalar and numeric tiers; generators (R-3c-2) and the
   state-machine rewrite of a new body variable (`3c-11`, `ff2-generator-default`); async (`3c-12`); class constructors
   (`3c-13`). **New path at 3c**: `useActivationBinding` (VisitCallExpression L211) flips to false, and the eval becomes
   strict eval code, for the gated MOV arrows holding a direct eval (`ff6-field-arrow-arguments`,
   `ff6-field-arrow-newtarget`, `pn1-field-arrow`, `ea0005/0003`, three e-class-neg files) and for `3c-26`: a lowering
   crash on that path would move a gated row.
3. **`IsLexical = false`** on the new binding: eval capture (`GetVisibleVariables`, `GetImmediateVarEnvNames`,
   `GetDirectEvalLexicalBindingNames`, FastFunctionScope L746-785) and `IsAnnexBHoistingBlocked` (FastCompiler L918-930);
   `3c-14` (DIAG).
4. **FF1's two sites**: the kept terms (114a-M4); the one `ProgramNode` entry; class-code corrections' R3 answers
   (`3c-04` to `3c-06`, `3c-24` to `3c-28`, medium and low); R3's sloppy class code is exactly three places, computed
   keys, static field initialisers and a constructor-less class's instance field initialisers (CreateClass L455-483,
   L548-574, L711-737 with InitMembers), and the mechanisms that follow the flag (3.1 item 3); no other place where R3's
   inherited mode is sloppy inside class code (decorators: the model visits class decorators with the outer context,
   element decorators with the class's, DeclarationsWalk L2546, L2564; not traced at R3 [open]).
5. **FF6**: equality by construction (bridge L41, L54, L91; walk L2060-2061, L2490); the left sites (R-3c-3, R-3c-6).
6. **Identity on the gated inputs** (7.3, 9): every input without PDIR, PDIRS, MOV, FPEV, APEV, NSXA compiles to 3b's
   code; the MOV inputs held (3.1 Reach) compile differently and answer the same by reading; any move of an existing
   snippet, probe or vector stops (94a, 105a, 131a).
7. **Step c** (6): every new read O(1) per function; a fail-then-pass stops (Q-155-101).
8. **CI-13**: no new scope level between the function's root and the body block; `TryResolveEvalShadow` returns false for
   the body binding as for the parameter (VisitIdentifier L60-74).
9. **The allow rows' exact forms** (10), confirmed against the candidate.

## 14. Changes at review (RB-14 fixer, 2026-12-15)

The designer's text (`ef4790bb`) and package (MANIFEST `dea23c3e`) are kept under `rb14/work/pre-fix-rb14/`. Each finding
was checked against the files it names before any edit. Lens ids: **M** model soundness, **P** predictions, **R**
records, **F** feasibility.

| # | Severity | Finding | Outcome |
|---|---|---|---|
| M-1 / P-1 | blocking | R3 compiles a constructor-less class's instance fields under the surrounding mode, not strictly; the MOV scan and Q-155-100 miss the family | **Fixed.** Checked at R3 (CreateClass L698-737; CreateFunction L882-935; `IsStrictMode` writers by `git grep`). 3.1 item 2 restated (three sloppy places); `scan3c-design.js` revision 3 (`hasCtor`, plus classes MOVE and MOVB) rerun over every population into `scan-out-r3/` (counts equal the reviewers': e-class-neg 26/MOVO 3, snippets 1, B-1 probes 4/MOVO 3, vectors 5/MOVO 2, bundle 1); every new hit read by hand (3.1 Reach, 7.3, 8, 9); drafts `3c-24` (node `true:true`), `3c-25`, `3c-26` added; R-3c-5 extended; Q-155-100, the message and risk 4 name the family |
| M-2 | should-fix | the mechanisms that follow `isStrictFunction`/`IsStrictMode` are not named; the gated MOV inputs with a direct eval not argued | **Fixed.** 3.1 item 3 lists them (both directions); 3.1 Reach and 8 state each direct-eval input's route change and why its answer holds; drafts `3c-27` (arguments mapping) and `3c-28` (Annex B) added; Q-155-100 and the message name the losses and gains |
| M-3 | nit | the composition's skip must precede VisitBlock's `var arguments` branch | **Answered.** 3.2.2 states the skip is tested first (before L69-70 and L82-107) and why; draft `3c-29` (a parameter named `arguments`, DIAG) added |
| M-4 | nit | FF1 and the non-simple-list early error | **Answered.** 3.1's new paragraph; draft `3c-30` added (a separate snippet, so `3c-01` keeps its answer) |
| P-2 / R-4 | should-fix | Q-155-100's "shapes no gated input holds" is false | **Fixed.** Re-worded: "that no gated input observes", with the held counts (e-class-neg 26, step-d keys 11, step a 115), the V010-shaped corrections at other keys, R-3c-1 to 3d (105a); 871 characters (Q-155-99 712; Q-155-101 666 with its placeholders) |
| P-3 / R-9 | should-fix / nit | step a's `[open]` on static-field functions in K | **Fixed.** 3.1 Reach and 9 step a cite the predictions reviewer's K records (all 97,239 accepted rows but 17 raw/json, J and V included): MOV 115, FPEV 1 file, APEV/NSXA/PDIR 0; the risk is a lowering crash |
| P-4 | should-fix | the C# reach of steps b and c is incomplete (a step-c computed-key arrow exists) | **Fixed.** 3.1 Reach and 9 steps b and c list CompilerTests L3833-3850, Issue725 L228/L234, Issue749 L153, TaggedTemplateMemberTagTests L73-74, ClassFieldInitializerEvalSuperTests L52 (and L61, R-3c-5), each read by hand; the scan is approximate raw text |
| P-5 / F-7 | nit | (a) HasUseStrictDirective hits; (b) 64 vs 60; (c) 111,377 vec rows, 4,864 unparsed; (d) e-annexb-neg's 14; (e) terser rows; (f) the reference's three takings; (g) 7.2 against `$REF` | **Answered.** (a) 3.1 corrected; (b) 9 e-eval-neg; (c) 9 step d; (d) 9 e-annexb-neg; (e) 9's preamble [inference]; (f) 6 and Q-155-101; (g) 7.2 [inference], checked only under Q-155-100 option 2 |
| R-1 | should-fix | stray shell forms under-reported (a second process substitution; about 40 `2>/dev/null` and `2>&1`) | **Fixed.** Late DEPARTURE lines appended to the RB-14 log per agent with counts and the tests reader's 16:31:24Z process substitution; SESSION-RESPONSE decision 14 and the session point name them all and recommend late departures, no retake ((lxix)(4), (lxxi)(4), (lxxii)(4)) |
| R-2 | should-fix | the code-sites reader has no log line; two late "start" stamps; reader work before the S-7 copy | **Fixed.** Late lines appended: the code-sites reader's start, files with sums, runs and the `nul.txt` write and removal; a CORRECTION for the two start stamps; a late DEPARTURE for the reader work before running-stages was read (it read 'none' at 16:07:58Z) |
| R-3 | should-fix | "no earlier 3c text exists (RECORDED)" is an absence | **Fixed.** Section 0 and 7.1 retagged [inference] with re-plan 1.2's INFERENCE label and the records' "texts lost" (records L1114, L1116) |
| R-5 | should-fix | FF6's `Kind` part unplaced; R-3c-3 "or the cleanup" | **Fixed.** R-3c-6 (`Kind` part) placed at 3e; R-3c-3 placed at 3d; section 1 marks the [S] reading of the cell with its alternative (narrowing would be an owner answer read differently, to be asked) |
| R-6 | nit | R-3c-1 left to 3d without 105a or an asked text | **Answered.** R-3c-1's row cites 105a (records L975) as [S] with its alternative; Q-155-100's asked text names it |
| R-7 | nit | citations: reading (t) at L68; (lxx) OP-9/L1113; FF4/FF6 quotes | **Answered.** Section 1 and 3.4 corrected; the row quotes mark fields with ` \| ` and FF6's field 6 in full |
| R-8 / F-6 | nit | the allow draft cites a section 9.4 | **Fixed.** `gen_allow3c.py` revision 2: "design-3c.md 3.2, 9 (step d) and 10"; the draft regenerated (`aaad611f`) |
| R-10 | nit | Q-155-99 option 3 and Q-155-100 option 2 depart from earlier texts silently | **Answered.** Q-155-99 option 3 names the split 131a did not choose and why it is offered again; Q-155-100's notes say option 2 departs from re-plan 3.1/5.1 |
| R-11 | nit | the designer's first log line lacks the ` \| ` form | **Answered.** A late CORRECTION line notes the form; the line is not edited |
| F-1 | should-fix | Q-155-100 option 2 is no "v13 list change" | **Fixed.** Option 2 names the rule change (89a/94a, the RB-4-HELD check), the reference and 3b runs beyond the budgets, admit rows, list hash and self-test; v13_changes_needed restated (SESSION-RESPONSE) |
| F-2 | should-fix | no development-check plan | **Fixed.** 7.4 (D1/D2: `snippets-d-82` with `43e835d5` unchanged, `b1probes-86` with 105a's five options and `--commit-id 3c`, devcmp, DEVSTOP_Q; the drafts not run there) |
| F-3 | should-fix | 3d's obligations under option 1 unstated | **Fixed.** 3.2.3 and R-3c-8; SESSION-RESPONSE's 3d bullet |
| F-4 | should-fix | the Annex B arrow sites have no residual id | **Fixed.** R-3c-7 (3e); SESSION-RESPONSE re-plan corrections |
| F-5 | should-fix | the declared files are given for option 1 only | **Fixed.** 3.0 per option; section 11's last paragraph |
| F-8 | nit | Q-155-100 option 1 makes a DIAG answer a revision | **Answered.** Option 1 restricts revision to DECISIVE/EXPECT rows; a DIAG row is recorded and read |
| F-9 | nit | Q-155-101 does not quote 131a | **Answered.** The asked text quotes 131a's step-c sentence |
| (fixer) | - | the drafts' header cited Q-155-99 for adding them to step d | **Fixed.** `gen_snippets3c.py` revision 2 cites Q-155-100; all 30 `.js` regenerated |
| (fixer) | - | option labels over five words, a header over 12 characters | **Fixed.** "Arrows now, functions at 3d", "Own diag run (Recommended)", "Host timing, 3c to 3g"; Q-155-101's header is `Q-155-101` |

**Package after the fix**: `snippets-3c/` 30 drafts (MANIFEST `c31092f5`, `expected.tsv` `a4da4e8e`, `expected-rows.tsv`
`11f927bb`), node v22.23.5 answers `work/design/node-answers.tsv` `75a867ed` (every row equal to the edition column);
`allow-prev-3c.draft.tsv` `aaad611f`; `work/design/scan3c-design.js` revision 3 `1ed1a824` with `scan-out-r3/` (revision
2's `scan-out/` kept); the rest as the designer left it. The package manifest is rebuilt (`rb14/MANIFEST.sha256`).
