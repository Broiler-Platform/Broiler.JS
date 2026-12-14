# RB-5-2a2, 113a sweep, angle "from the deletions" (paper only; written 2026-12-14 from 05:44Z)

Read only. No build, run, launch, dotnet or node. Code at 153e42e8 read from `b1/c2/read` and by `git show 153e42e8:<path>`
(JSContext.cs, JSGlobal.cs, JSFunction.cs, JSShadowRealm.cs, JSModuleContext.cs, Program.cs, SyntaxRequests.cs,
SyntaxMessages.cs, SharedSyntaxBridge.cs, FastCompiler.Parse.cs, CompilerAssemblyInitializer.cs); o2 read by
`git show b0717087:<path>`. Line numbers are 153e42e8's unless marked o2. `[inference]` marks a step not traced to its end.

Departure of this sweeper (recorded at the time of writing): at about 05:40Z one `git show 153e42e8:.../JSContext.cs`
was redirected into `/tmp/claude-0/s/800530948112/scratchpad/jsctx.cs` (outside sjl-rest2) for reading and was removed
by `rm -f` in the next call; nothing else was written except this file (and its folder's mkdir; `from-library.md`, a
sibling's, was not touched).

## 0. The frame: which requests precede the deleted checks

- Every deleted check ran only after the library's parse with the model on: the compile (FastCompiler.cs L178-180 then
  L189-190), the validating parse of eval code (DirectEvalSupport.cs L737 then L747-767), and per function in the compile
  (CreateFunction.cs L251, after the constructor's parse). FastCompiler.Parse.cs L35 and L46 set `BuildSemanticModel`
  on for both. So a deleted check was the only refusal only where the library's request for that same text leaves a
  row to the engine.
- Script and Module requests carry no inherited context (SyntaxRequests.cs L67; ParseRequest.cs L124-135). Their model
  rows have no nullable member: EE0167/EE0177 check private names with no names (DeclarationsWalk.cs L277-282), and
  super is EE0162/EE0172 (L1484-1489).
- Eval requests carry `InheritedContext` (never null, ParseRequest.cs L129-130). It has two nullable members that hand a
  row to the engine:
  - `VisiblePrivateNames` null -> no EA0009 (DeclarationsWalk.cs L281, L1482; InheritedContext.cs L38-46, L102-108);
  - `CallerScopes` null -> no EA0007/EA0008 (DeclarationsWalk.cs L552-557, L572, L1372), and calls in that eval code
    whose record chain reaches its program get null records too (L537-541, L552-557; SemanticModel.cs L700-703, L717).
  The four flags are bools, never null.

## 1. Which eval-goal requests the engine builds, and with which members

| Path | Code | VisiblePrivateNames | CallerScopes |
|---|---|---|---|
| P1 direct eval, validating parse | Execute L162 -> Validate L736-737 (o2: L162 -> ParseEvalCode L636) | the compiled call's list: never null (ModelFacts.cs L187-208, `Array.Empty` when no class; VisitCallExpression.cs L120, L758-768) | the call's `CallerScopesOf`, encoded (ModelFacts.cs L125): null only for a call whose chain reaches the program of eval code whose own request had null records |
| P2 direct eval, compile | Execute L231 pushes the same list; L245-246 holds the same records | as P1 (JSContext.cs L942-948, L1046) | as P1 (JSContext.cs L1012-1041) |
| P3 indirect eval, validating parse | JSGlobal.cs L132 -> ValidateIndirectEval L715-717 (o2 L618-620) | **null** (113a: empty) | `Array.Empty` |
| P4 indirect eval, compile | JSGlobal.cs L145 `PushDirectEvalCompilation()` (null list); L149 -> JSContext.cs L2749, L2790 | **null** | `Array.Empty` |
| P5 any compile started while eval code RUNS | `IsCompilingDirectEval` is `directEvalCompilationDepth > 0` (JSContext.cs L952); the push at Execute L231 and at JSGlobal.cs L145 is a `using` that spans the run (Execute L247; JSGlobal L149 -> JSContext.cs L2763-2766 compile and run). FastCompiler.cs L161, L167, L177-179 (o2 L166, L172, L182-184) then parse ANY compile as eval code | top of the stack: the running direct eval's list (non-null), or **null** under an indirect eval's run (L145 pushed null) | **null**: `CompileDirectEvalCodeAt` is held around the eval code's own compile alone (Execute L245; JSContext.cs L2790-2791; doc L1005-1011), so a later compile reads null (FastCompiler.Parse.cs L87) |

P5's compiles, from JavaScript: the Function, GeneratorFunction, AsyncFunction and AsyncGeneratorFunction
constructors (JSFunction.cs L1341, L1377-1378: the assembled `(function (...) {...})` source), `$262.evalScript` in the
script host (Program.cs L405-411 -> JSContext.Eval), and a CommonJS `require` compiled synchronously (JSModuleContext.cs
L1214-1218) [inference: that require can run inside an eval's run]. ShadowRealm's evaluate switches the current context
to its own realm first (JSShadowRealm.cs L93-107), so it is not P5 [inference: the realm is a separate JSContext].

## 2. Deleted checks, input, paths, library refusal

### 2.1 StrictModeValidator's undeclared private name (SyntaxValidation.cs L661-666, L1169-1172, L1203-1208; L684-685)

A null `directEvalPrivateNames` pushes no scope (L664-665), so null meant the EMPTY list: every `#x` not declared by a
class of the code itself was refused, "Private name is not declared in an enclosing class".

- **P3 (+P4): covered-by-113a.** Inputs T112, T113, T114, T117 (`(0, eval)("this.#x")`). At 153e42e8 Validate L748 ran it
  with null; o2 deletes it, and the library has null too (P3). 113a makes P3's list empty, so EA0009 refuses at
  ValidateIndirectEval (DeclarationsWalk.cs L281, L1482), before P4's compile of the same text (JSGlobal.cs L132 precedes
  L149; DispatchEvalEvent at L127 rewrites before both).
- **P1, P2: still-checked-elsewhere.** The list is never null (ModelFacts.cs L208), and the library checks EA0009 against
  the same list the deleted check got. Validate L748 passed `privateNamesInScope`, and the compile at FastCompiler L189-190
  passed the stack top, which is the same array (Execute L231).
- **P5 under a direct eval's run: still-checked-elsewhere.** The stack top is that direct eval's non-null list. The
  library (FastCompiler.cs L177-179) and the deleted compile-time check (L189-190) read the same list. Both accept a name
  in it: a pre-existing over-acceptance for a Function body, unchanged by commit 2.
- **P5 under an indirect eval's run: MORE-owner.**
  - Input: `(0, eval)("Function('return this.#x')")`, or any Function-constructor call made while indirect eval code runs
    (also through a function it calls); likewise `$262.evalScript('this.#x')` or a CommonJS require reached there.
  - At 153e42e8: CheckDynamicFunction (JSFunction.cs L1364-1370) checks no private name, since the FormalParameters and
    FunctionBody goals give `undeclaredPrivateRow` null (DeclarationsWalk.cs L282). The assembled source's compile is P5:
    an eval-goal request with `VisiblePrivateNames` null, so EA0009 is off. SyntaxValidation.ValidateProgram (FastCompiler.cs
    L189-190, `directEvalPrivateNames: null` -> the empty list) refused at L1203-1208: SyntaxError at the constructor call
    [inference: FastParseException surfaces as SyntaxError, as on every compile path].
  - At o2: FastCompiler.cs o2 L182-185 parses with the same null list, and L193-195 no longer validates. So the function
    is created, and calling it fails at run time with TypeError [inference by analogy with c2-dev1's T117 answer, "THROWS
    TypeError: Cannot read private member #x ..."; T112's class form returns normally].
  - Spec: CreateDynamicFunction's text is checked with no private names (the library's own note: "the catalogue's EX0031
    is an engine row", DeclarationsWalk.cs L278-279). The outside-eval twin is refused by EE0167, because the Script goal
    applies there.
  - 113a does not reach it: it changes ValidateIndirectEval's argument only. The null comes from JSGlobal.cs L145 and
    JSContext.cs L952/L1046, outside design-2 2.1. 113a's own text ("the compile's null list ... is not reached for these
    inputs") is true for the eval text, not for a compile its run starts.

### 2.2 The var-conflict checks of direct eval

The deleted checks are SyntaxValidation.cs L36-41 (`ContainsDirectEvalVarConflict` L409-443 with the compiled call's
`lexicalBindings`, via Validate L748), Validate L749-753 (`parameterBindings`), and Validate L761-767 / IsRestrictedDeclaration
L777-855 for `arguments` in a parameter-initialiser eval (K13).

- Input: sloppy direct eval code whose `var`/function declares a name that a record between the call and its variable
  environment binds: `{ let x; eval("var x"); }`, or `function f(a = eval("var a")) {}`.
- **Calls in a function, a parameter list, or code under P1/P2/P3/P4 records: still-checked-elsewhere.**
  - The library reports EA0007/EA0008 (DeclarationsWalk.cs L1372-1385) from `CallerScopes`. That member is non-null
    wherever the chain stops at a function or parameter scope (L526-535: these cases have no `stop = false`, so
    `inherited` stays false, L554-555), or reaches eval code whose request gave records.
  - Parameter-initialiser records carry the parameters and `arguments` (L531-535; design-2 K13 note, SemanticModel
    L686-692).
- **A direct eval at the top level of a P5 compile (records null): MORE-owner.**
  - Input: `$262.evalScript('{ let x; eval("var x"); }')` run while any eval code runs, e.g. inside `eval(...)` or
    `(0, eval)(...)`, in the script host. A CommonJS module with that top level, required there, is the same case
    [inference: reach of require].
  - At 153e42e8:
    - The P5 compile's request has `CallerScopes` null (table row P5), so the inner call's records are null
      (DeclarationsWalk.cs L537-541, L556-557; ModelFacts.cs L125 `EncodeScopes(null)` = null; VisitCallExpression.cs L121).
    - The compiled call still passes the compiler's `lexicalBindings` (VisitCallExpression.cs L111, L733-741). Validate
      L748 -> SyntaxValidation L36-41 refused: "Invalid declaration in direct eval code".
  - At o2: ParseEvalCode (o2 L162, L636) gets `callerScopes` null, and the library skips L1372. Nothing refuses
    [inference: the run-time binding outcome was not traced].
  - The Function constructor does not reach it: its program is one parenthesised function, so every call inside it stops
    at the function scope.
- Strictness and Annex B: both sides skip strict code (SyntaxValidation L36; DeclarationsWalk L1372 `!strict`). Simple
  catch parameters: the compiler excludes them when sloppy (VisitCallExpression.cs L738), and the library's EA0007
  excludes Catch records (L1369-1385). Read as equivalent [inference].

### 2.3 DirectEvalEarlyErrorValidator (DirectEvalSupport.cs L278-373; deleted with ValidateDirectEvalEarlyErrors)

It refused `super()` ("Unexpected super call in eval code"), `super.x`, `arguments` in a field-initialiser eval, and
`new.target`, at the eval code's top level and in nested arrows.

- **still-checked-elsewhere.** Its only path is Validate (P1, P3). The library's eval rows EA0002 to EA0005
  (DeclarationsWalk.cs L1470-1478, L2870-2871) read the four bool flags; no null member is involved.
  - Undescribed requests (inheritedContext 0): the flags are the validator's own arguments, by construction (Validate L736
    -> EvalContextEncoding.Decode L104-113).
  - Described requests (every compiled call; ValidateIndirectEval's TopLevel = 16): the flags are the caller model's
    (ModelFacts.cs L103-122). `new.target` reads one flag on both sides (Validate L742-743).
  - [inference] Super and arguments: the model's flags and the compiler's (VisitCallExpression.cs L122-130) agree on every
    shape read. No bundle probe, B-1 probe or snippet moved at c2-dev1 except T112-T117.
- P2/P4/P5 compiles never ran it. The Visit* throws were exempt there (`!isDirectEvalCompilation`, o2.diff L369-374,
  L391-392, L422-423). Nothing changes on those paths.

### 2.4 IsRestrictedDeclaration in strict eval code (L843-849)

`var/function/class/catch eval|arguments` at the top level of strict (forced) eval code.

- **still-checked-elsewhere:** the lexical rows `strict.binding.eval-or-arguments` (Rows.cs L54-57, L354-357,
  L454-457, L499-502) under ForcedStrict = `inheritStrictMode` (Validate L737). They need no context member.

Not a null member, outside the verdict classes, but a move: the K13 form refused every DECLARATION kind named
`arguments` (L779-789: `let`/`const`, `class`, a `catch` parameter), while EA0007 covers var-declared names only
(DeclarationsWalk.cs L1368-1371). So in a sloppy function's parameter-initialiser eval, these three move from refused
to accepted at o2:
- `let arguments`,
- `class arguments {}`,
- `try {} catch (arguments) {}`.

They are spec-correct: eval's lexical declarations live in its own environment, and a catch parameter in its block.
Design-2 section 4 predicts none of them, and its K13 note says "a move it explains stops". Their reach at step e was not
counted [inference].

### 2.5 The rest of SyntaxValidation

ControlFlowValidator (L446-655), StrictModeValidator's other rules, PrivateNameUsage/ValidateClassEarlyErrors
(L1254-1346), the module checks (L73-196, L233-343) and VarDeclaredNamesCollector.

- **still-checked-elsewhere** on every path. The inputs are labels, break and continue, strict-mode bindings, octal,
  with and delete, escaped keywords, accessor arity, duplicate `__proto__`, class constructor, prototype and constructor
  fields, duplicate private names (EE0123, Rows.cs L529-532), import duplicates and import/var clashes.
- These are syntax or model rows with no context member. Strictness is the same flag on both sides: ForcedStrict =
  `inheritStrictMode` or `context.DirectEvalCodeIsStrict` (FastCompiler.cs L179, L188).
- The module checks are reached only with a Module request (L45-46). A P5 compile of module text is parsed as eval code,
  and the grammar refuses import and export before any check: unchanged.

### 2.6 FastCompiler.EarlyErrors.ValidateFunctionEarlyErrors (EarlyErrors.cs L13-32; CreateFunction.cs L249-251)

`"use strict"` with non-simple parameters, legacy octal in a strict function, and strict `eval`/`arguments`
parameters.

- **still-checked-elsewhere:** lexical rows on every goal.
  - `function.use-strict.non-simple-parameters`: EE0072, EE0085, EE0088 ... (Rows.cs L359-362, L394-397, ...)
  - `strict.legacy-octal-*`: EE0003, EE0004 (L44-52)
  - `strict.binding.eval-or-arguments`
- The compiler's `isStrictFunction` and the library's strictness come from the same inputs: directive, class, module,
  or forced. No context member is involved.

### 2.7 The four Visit* throws (o2.diff L363-427, L653-663)

- **still-checked-elsewhere** for Script/Module: EE0162/EE0172 for super (DeclarationsWalk.cs L1484-1489), the model's
  field-initialiser `arguments` rows (L1627), and EE0171 for an export of no binding.
- On every eval-goal compile (P2, P4, P5) they were exempt (`!isDirectEvalCompilation`), so nothing changes there.

### 2.8 The engine's paths that pass null without a deleted check behind them: not-reached

- **The legacy Execute overloads** (DirectEvalSupport.cs L105-106, L115-116): `callerScopes: null, inheritedContext: 0`,
  and pre-commit-1 code passed a null private-name list (VisitCallExpression.cs L772-776). In-tree, no emitter binds them:
  DirectEvalMethod binds the newest overload (VisitCallExpression.cs L16-19). Only code compiled by an older build and
  kept elsewhere could reach them [inference: none in the tree].
- **`BuildSemanticModel` off:** never paired with a deleted check (FastCompiler.Parse.cs L35, L46).
- **The JSGlobal.cs L152 and DirectEvalSupport.cs L274 fallbacks** (no JSContext): Script-goal compiles (context null ->
  `isDirectEvalCompilation` false), so EE0167 checks with no names.

## 3. The open item: "Unexpected await" (SyntaxValidation.cs L29-32) and Program.cs:260

**not-reached** at 153e42e8 already, so commit 2 changes nothing for it.

- **When L31 could fire.** Only when `program.IsAsync && !options.AllowTopLevelAwait`.
  - `IsAsync` is the library's `HasTopLevelAwait` (BridgeTreeBuilder.cs L76).
  - The library sets that only through `NoteAwait` at `functionDepth == 0` (Parser.Statements.cs L865-868).
  - It is reached only under `inAwait` (Parser.Expressions.cs L590, L598-600; Parser.Statements.cs L148, L393-395,
    L548-557).
  - At the top level, `inAwait` is the request's `TopLevelAwait` (Parser.Statements.cs L44-50). Arrow and function bodies,
    field initialisers and static blocks raise `functionDepth` (Parser.Functions.cs L179, L231, L960, L989).
  - The request's `TopLevelAwait` is the compile's own `options.AllowTopLevelAwait` for a script or module, and false
    for eval code (SyntaxRequests.cs L60; FastCompiler.cs L179-180).
  - Those are the same options L189 validated against (`ParserOptions(options)`, L116-122, L142). Validate used
    `EvalOptions` = Script without top-level await with an eval request (L707, L727, L737).
  - So the condition is never true.
- **What reaches the retry.** Program.cs L256-266 matches "Unexpected await" in ANY exception text.
  - At 153e42e8 and o2 alike, the only such texts are the library's: SyntaxMessages.cs L64-65 (`await` in an async
    function or in module code) and L120 (static block).
  - These come before the deleted check: the parse precedes it (FastCompiler.cs L178-180 before L189).
  - A script's top-level `await x;` under the Script goal without the permission is a grammar refusal with no text of
    its own (SyntaxMessages.cs L35-39; SharedSyntaxBridge.cs L61-64). So the retry does not fire for it, before or after
    commit 2.
  - Commit 2 removes no text that reached Program.cs:260.

## 4. Summary for the stage

- covered-by-113a: the private-name case of indirect eval (P3; P4 behind it).
- **MORE (two, one cause):** P5. A compile started while eval code runs is parsed as eval code with a null
  `VisiblePrivateNames` (under an indirect eval's run) and null `CallerScopes` (under any eval's run). For it, the deleted
  SyntaxValidation (FastCompiler.cs L189-190; Validate L748) was the only refusal of:
  - (M1) an undeclared private name in a Function-constructor body, an evalScript source or a required CommonJS module
    under an indirect eval's run;
  - (M2) a var conflict of a direct eval at such a program's top level (host evalScript/require only).
  The cause is outside 2.1: JSContext.cs L952 and L1046 (the run-spanning `using` at Execute L231 and JSGlobal.cs L145),
  and JSGlobal.cs L145's null push.
- Also for the owner, not a null member: section 2.4's three refused->accepted moves (lexical, class and catch
  `arguments` in a parameter-initialiser eval). They are unpredicted by design-2 section 4.
- Everything else: still-checked-elsewhere or not-reached, as cited.

## 5. Draft owner question (for the stage's writer; not decided here; next number Q-155-71)

- **Seen:** this file's sections 1, 2.1, 2.2 and 2.4.
- **Question:** "Commit 2 deletes SyntaxValidation. A compile started while eval code runs (the Function constructor,
  $262.evalScript, a CommonJS require) is parsed by the engine as eval code with no visible private names (under an
  indirect eval) and no caller's records, because the engine's 'compiling direct eval' flag spans the eval's run
  (JSContext.cs L952, JSGlobal.cs L145, DirectEvalSupport.cs L231). For those compiles, the deleted check was the only
  refusal of an undeclared private name (`(0,eval)("Function('return this.#x')")`: SyntaxError at 1a, accepted at o2)
  and of a top-level direct eval's var conflict. How should commit 2 proceed?"
- **Options:**
  1. **(Recommended)** "Amend: the compile's eval request is built only for the eval code's own compile."
     - The change: FastCompiler.cs reads the eval goal from `CompileDirectEvalCodeAt`'s scope, not from
       `IsCompilingDirectEval`, so P5 compiles become Script/Module compiles and EE0167 applies.
     - Cost: it touches JSContext.cs/JSGlobal.cs or the constructor's condition, so a file outside 2.1 or a behaviour
       design-2 does not state, plus a second amendment and probes for M1/M2. It also moves other P5 behaviour
       (`new.target`/`super` flags), which must be predicted.
  2. "Pass an empty list at JSGlobal.cs L145 too."
     - This closes M1 only. It is outside 2.1. M2 stays.
  3. "Admit M1/M2 as moves by row."
     - This ships acceptance of code the spec refuses.
  4. "Defer to commit 3 with a recorded residual."
- **Blocks:** the remake under 113a, c2-compile-2 and c2-dev2, RB-5-2b.
