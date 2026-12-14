# RB-5-2a2, answer 113a's paper sweep, angle from-library (written 2026-12-14T05:42Z-05:50Z; read only)

Paper sweeper's notes. No build, run, launch, dotnet or node. Code at 153e42e8 was read from `b1/c2/read` or by
`git show 153e42e8:` / `git show b0717087:` (o2). Nothing else was written. The stage log
(`b1/notes/RB-5-2a2-actions.log`) is not written by this sweeper; the stage's author logs it.
Tags: [code] traced at the cited lines; [inference] not traced to the end.

## 0. Method

The sweep starts from the library. It lists every request member that may be null (or "off"), and every library site
that, on null, reports no row and leaves the check to the engine. For each site it then finds every engine request path
that passes null there. Finally it asks whether the engine check that path relied on is among commit 2's deletions:
SyntaxValidation whole, FastCompiler.EarlyErrors whole, the four Visit* throws, and DirectEvalSupport.Validate with its
checks (design-2 2.1).

## 1. Nullable request members and the library sites that leave a check on null

| # | Member | Library site at 153e42e8 (`b1/c2/read/Broiler.ECMAScript/Broiler.ECMAScript.Frontend`) | On null |
|---|---|---|---|
| L1 | `InheritedContext.VisiblePrivateNames` | DeclarationsWalk.cs L274-283 (`ParseGoal.Eval => request.Context!.VisiblePrivateNames is null ? null : SemanticRows.EA0009`); L1482 (`Privates = ... : null`); InheritedContext.cs L38-46, L102-117 | EA0009 is not reported. AllPrivateIdentifiersValid is left to the engine. |
| L2 | `InheritedContext.CallerScopes` | DeclarationsWalk.cs L550-557 (a sloppy eval program's chain becomes null, dropping the eval's own records too); L572 (`CallerNames` null); L1372 (EA0007/EA0008 not reported); SemanticModel.cs L700-726 | EvalDeclarationInstantiation 3.d is left to the engine. Annex B aliases come from the body alone. |
| L3 | `ParseRequest.Context` (eval goal) | ParseRequest.cs L90, L124-134 (never null for Eval: the setter throws); SyntaxRequests.cs L67 (null becomes `InheritedContext.TopLevel`, which is L1+L2 null) | Reduces to L1+L2. |
| L4 | dynamic-function goals | DeclarationsWalk.cs L276, L282 (`_ => null`: "The dynamic function's goals check none (EX0031 is an engine row)") | EX0031 is left to the engine. |
| L5 | `ParseRequest.BuildSemanticModel` off (not null, but "member off") | DeclarationsWalk.cs L80-88, L349, L366; SyntaxRequests.cs L24-27 (off for the dynamic function's check, module analysis and the token chains) | Every semantics row is left to the engine. |
| L6 | `InheritedContext.TopLevel` (no list, no records) | InheritedContext.cs L68-75 | Is L1+L2. |
| L7 | flags, "not described" (`inheritedContext` bit 4 clear) | EvalContextEncoding.cs L104-122; FastCompiler.Parse.cs L79-87 (`inClassFieldInitializer: false`) | Not null: booleans. Listed only for completeness. |
| L8 | `ParseRequest.Meter` | ParseRequest.cs L239-244 | No check depends on it. |
| L9 | the parser's own early errors | Parser*.cs: no read of `Context`, `VisiblePrivateNames` or `CallerScopes` (grep). They read only the switches and FunctionKind, none nullable. | None. |

Even with a list, some checks stay the engine's (InheritedContext.cs L158-161): step 3.a.i.1 (EA0006) and others. These
do not turn on null. The engine's EA0006 check survives at run time (JSContext.cs L1131-1155,
`EnsureNoGlobalLexicalConflictForEvalVar` and `Register`, which commit 2 does not touch).

## 2. Engine request paths into the library (153e42e8; o2 differs only where noted)

- **P1, script and module compile.** FastCompiler ctor L176-179 (`ParseProgram(...Script/Module...)`). Context is null
  and the goal is not Eval, so L1/L2 do not apply. The library checks EE0167/EE0177 itself (DeclarationsWalk L279-280).
- **P2, direct eval's validating parse.** DirectEvalSupport.Execute L162 calls Validate (L723-748), which calls
  EvalRequestFor (L736). At o2 this is ParseEvalCode (o2 L162, L626-636).
  - `privateNamesInScope` is the compiled call's `ConstantStrings(entry.PrivateNames)` (VisitCallExpression.cs
    L119-121, L211). That is ModelFacts.VisiblePrivateNamesOf (ModelFacts.cs L187-209), **never null**: an empty array
    where no class holds the call.
  - `callerScopes` is `EncodeScopes(model.CallerScopesOf(call))` (ModelFacts.cs L124-127). It is null only where the
    call is in sloppy eval code whose own compile request had null records (DeclarationsWalk L550-557).
- **P3, direct eval's compile.** Execute L231 (`PushDirectEvalCompilation(requiresActivation, privateNamesInScope)`) and
  L245-246 (`CompileDirectEvalCodeAt(depth, strict, callerScopes, inheritedContext)`). The ctor L161, L167 and L177 then
  call `CompileEvalRequestFor(context, directEvalPrivateNames)` (FastCompiler.Parse.cs L79-87), with the same list and
  the same records.
- **P4, indirect eval's validating parse.** JSGlobal.cs L132 calls `ValidateIndirectEval` (DirectEvalSupport.cs
  L715-716; o2 L618-619) with `privateNamesInScope` **null** and `callerScopes` `Array.Empty`.
- **P5, indirect eval's compile.** JSGlobal.cs L144 (suspension clears the stacks, JSContext.cs L894-905), then L145
  `PushDirectEvalCompilation()` with privateNames **null**, then L149 `EvaluateIndirectEvalCode`, then JSContext.cs
  L2786-2791 (`CompileDirectEvalCodeAt(0, false, Array.Empty<string>(), 16)`). So the ctor's request has
  VisiblePrivateNames **null** and CallerScopes empty.
- **P6, compiles started while eval code RUNS.** This is the path the RB-5-2a cause did not trace. Both pushes of
  `PushDirectEvalCompilation` are `using` declarations that span the compile **and the run**:
  - Execute L231: the scope ends after `compiled(...)` at L247.
  - JSGlobal.cs L145: the scope ends after `EvaluateIndirectEvalCode`, which compiles and runs.

  So while eval code runs, `context.IsCompilingDirectEval` is true (JSContext.cs L942-952), and **any** compile it
  starts is parsed as eval code (FastCompiler.cs L161, L177-179; o2 L166, L182-184). The request is:
  - VisiblePrivateNames: the running eval's list (`DirectEvalPrivateNamesInScope`, JSContext.cs L1046). This is **null
    under an indirect eval** (JSGlobal L145) and the call's array under a direct one.
  - CallerScopes: **null**. CompileDirectEvalCodeAt is held around the compile alone (JSContext.cs L1004-1013, L985-992:
    "null for every other compilation, a compilation the eval code starts as it runs among them").
  - Flags: "not described" (L7).

  The compiles reachable this way are:
  - **P6a, the Function constructors.** JSFunction.cs L1288-1378: CheckDynamicFunction (model off, L5) at L1364, then
    `CoreScript.Compile(source...)` L1377 and `CoreScript.Evaluate` L1378. They are shared by GeneratorFunction,
    AsyncFunction and AsyncGeneratorFunction (JSGeneratorFunctionV2.cs L36, JSAsyncFunction.cs L42).
  - **P6b, `$262.evalScript`** (script host). Program.cs L404-412 calls `context.Eval`, then JSContext.cs L2786-2788,
    then CoreScript.Compile.
  - **P6c, a CommonJS body or module body** compiled while eval runs (JSModuleContext.cs L1216, L1224) [inference: only if
    the load reaches the compile synchronously inside the eval's run].
  - **P6d, the tiering recompile** (JSFunction.cs L437) and **the debugger's evaluate** (V8Runtime.cs L100, L138, L164)
    [inference: engine-internal or debugger-only].
  - ShadowRealm evaluate (JSShadowRealm.cs L95-107) switches `JSEngine.CurrentContext` to the realm's own context. That
    context has its own depth counter, so the compile is a Script [inference].
- **P7, the dynamic function's check.** SharedSyntaxBridge.CheckDynamicFunction (SharedSyntaxBridge.cs L100-121) uses
  the FormalParameters/FunctionBody goals with the model off (BridgeRequest.cs L102 default false). That is L4+L5.
- **P8, the obsolete facade.** FastParser.cs L100, L124: Script/Module goals only (`RequestFor`, L131-136), model on.
  No Eval goal, so L1/L2 do not apply.
- **P9, the old Execute overloads.** DirectEvalSupport.cs L105-106, L115-116 pass `callerScopes: null, inheritedContext:
  0` and the caller's own `privateNamesInScope`. They are bound only by code compiled against the older signatures. The
  current compile emits the newest overload (VisitCallExpression.cs L17-19, L211) [inference: no compiled code survives
  across builds].
- **P10, the non-JSContext fallbacks.** JSGlobal.cs L152 and Execute L274 use `CoreScript.Evaluate`. The current engine
  is not a JSContext there, so `isDirectEvalCompilation` is false and the compile is a Script (P1).

## 3. The deleted engine checks that read the same members (153e42e8)

- **The compile.** FastCompiler.cs L189-190 calls `SyntaxValidation.ValidateProgram(jScript, parserOptions, ...,
  directEvalPrivateNames: directEvalPrivateNames)` on **every** compile, P6 included.
  - SyntaxValidation.cs L49 and L661-665: a null list pushes no root scope, so every private name outside a class is
    refused (L685, L1171-1172, L1205-1208: "Private name is not declared in an enclosing class").
  - No lexical bindings are passed at the ctor, so its var-conflict check (L36-40) never ran on a compile.
- **The validating parse.** Validate L748 runs `SyntaxValidation.ValidateProgram(program, options, inheritStrictMode,
  lexicalBindings, privateNamesInScope)`. It also runs the parameterBindings conflict, IsRestrictedDeclaration and
  DirectEvalEarlyErrorValidator (L278-372).
- **The "Unexpected await" check.** SyntaxValidation.cs L30-32.
- At o2, all of these are gone (o2 FastCompiler.cs L193-195; design-2 2.1/2.2). Nothing else in the engine re-checks
  private names at compile time [code: grep of "Private name is not declared" at o2 finds no engine site; inference for
  the lowering].

## 4. Items

| # | Member / check | Library site | Engine site deleted | Reachable input | Null at | Verdict |
|---|---|---|---|---|---|---|
| I-1 | VisiblePrivateNames, EA0009 | DW L281, L1482 | Validate L748, then StrictModeValidator (SV L1169-1172, L1205-1208) | `(0,eval)("this.#x")` (T112-T114, T117) | P4 | covered-by-113a |
| I-2 | VisiblePrivateNames, EA0009 | DW L281 | ctor L189-190 | the same texts' compile | P5 (null; JSGlobal L145) | covered-by-113a: P4 runs first on the same `text` (JSGlobal L127-132) and with 113a's empty list refuses; the compile is never reached |
| I-3 | VisiblePrivateNames, EA0009 | DW L281, L1482 | ctor L189-190, then StrictModeValidator with a null list | `(0,eval)("new Function('return this.#x')")`; `(0,eval)("Function('class C { m() { return this.#y; } }')")`; also the `async function`/`function*` forms (a direct eval inside the indirect eval code pushes its own non-null array, Execute L231, so only a constructor call made by the indirect eval code itself, or by functions it calls during its run, is reached) | P6a under an indirect eval (JSGlobal L145 pushes null; JSFunction L1377) | **MORE-owner** |
| I-4 | VisiblePrivateNames, EA0009 | DW L281 | ctor L189-190 | script host: `(0,eval)("$262.evalScript('this.#x')")` | P6b under an indirect eval | **MORE-owner** (same cause as I-3; script host, for example step e's runner [inference]) |
| I-5 | VisiblePrivateNames, EA0009 | DW L281 | ctor L189-190 | a CommonJS/module body with `this.#x` compiled during an indirect eval's run | P6c | MORE-owner [inference: synchronous reach not traced]; same cause as I-3 |
| I-6 | VisiblePrivateNames: Function ctor under a direct eval | DW L281 (list given) | ctor L189-190 got the **same** list | `eval("new Function('this.#x')")` at top level: list [] | non-null | still-checked-elsewhere: the library refuses EA0009 with [] (DW L281); a message move vs 1a only, like T112's. Inside a class declaring #x, both 1a and o2 accept (the deleted check got ["#x"] too): pre-existing, not commit 2's |
| I-7 | VisiblePrivateNames: nested direct eval in indirect eval code | ModelFacts L202-208 | Validate L748 | `(0,eval)("eval('this.#x')")` | never null (VisiblePrivateNamesOf returns [] at L208) | still-checked-elsewhere (DW L281 with []) |
| I-8 | CallerScopes, EA0007/EA0008 | DW L550-557, L572, L1372 | Validate L748 (`ContainsDirectEvalVarConflict` with lexicalBindings, SV L36-40, L409) and the parameterBindings conflict | a direct eval in a function/script, or nested in direct or indirect eval code | P2: non-null on every current path. Base: CallerScopesOf of a non-eval program is non-null (L554-555). Direct eval compile holds the call's list (Execute L245); indirect eval compile holds Array.Empty (JSContext L2790) | still-checked-elsewhere (EA0007/EA0008 with the list) |
| I-9 | CallerScopes null inside a P6 compile | DW L550-557 (the eval program's own records are dropped with the null) | Validate L748 lexicalBindings conflict (lexical names from FastFunctionScope.GetDirectEvalLexicalBindingNames L741-781, which skips the program's outermost scope) | P6a: none. A Function body's calls stop at the function (chain non-null, DW L526-537 Function/Parameters cases), and the parameter text is checked alone. P6b/P6c: `{ { let y; eval("var y"); } }` evaluated by `$262.evalScript` or a CommonJS body during an eval's run | P6b/P6c | MORE-owner [inference: whether 1a's lexicalBindings held `y` there depends on FastFunctionScope's block nesting at L752-757, not traced to the end]; same cause as I-3 |
| I-10 | old overloads (callerScopes null, flags not described, privateNames as passed) | DW L281, L557, L1372 | Validate L748 | code compiled against the pre-commit-1 signatures | P9 | not-reached [inference] |
| I-11 | Context null for non-eval goals | ParseRequest L124-134; SyntaxRequests L67 | none | any script/module | P1, P8, P10 | not-reached (not an eval goal; EE0167/EE0177 are the library's own) |
| I-12 | dynamic-function goals (EX0031) and model off | DW L276, L282; SyntaxRequests L24-27 | ctor L189-190 (and FastCompiler.EarlyErrors via CreateFunction L251) | `new Function('this.#x')` outside any eval | P7, then P1 | still-checked-elsewhere: the whole-source compile is a Script with the model on (JSFunction L1377, then ctor L178-179), and the library refuses EE0167 (DW L279). The function-level rows (duplicate params, use strict with non-simple params, super in a plain function) are the library's FunctionRows with the model on, whatever the goal |
| I-13 | Visit* throws (super call, super property, arguments in a field initialiser, export of no binding) | DW L1466-1488 (EA0003/EA0004/EA0005 from booleans), EE0130/EE0138, EE0171 | VisitCallExpression L411-418, VisitMemberExpression L24-25, VisitIdentifier L343-344, Module.cs L146-147 | direct eval in a method or field initialiser; a module export | not null (booleans; described on P2/P3) | still-checked-elsewhere. A module compiled during an eval's run (P6c) would be an Eval goal where `export` is a syntax refusal, so L146-147 stays unreachable [inference] |
| I-14 | "Unexpected await" | parser: NoteAwait only under inAwait (Parser.Statements L148, L521-524, L548-557; Parser.Expressions L590-600); inAwait = Switches.TopLevelAwait (Parser.Statements L46, L50); SyntaxRequests L60 | SyntaxValidation L30-32 | a script with top-level `await` and no permission | n/a | not-reached: `program.IsAsync` (BridgeTreeBuilder.cs L76, `program.HasTopLevelAwait`) is true only when the switch is on, which is `options.AllowTopLevelAwait` (ctor L179; ParserOptions L117-122 gives the same permission; eval: false). The throw was dead at 1a. See section 6 |
| I-15 | nested eval depth | none (directEvalDepth is an int, no library member) | ForLoopPreparation only | nested and flattened evals (Execute L162, TryGetNestedDirectEvalText L548) | n/a | not-reached; the flattened text is validated with the same non-null list (Execute L157-162) |
| I-16 | Meter / parser early errors | ParseRequest L244; Parser*.cs | none | n/a | n/a | not-reached |

## 5. The MORE-owner finding: one cause (I-3, I-4, with I-5 and I-9 [inference])

**Seen.**
- Every compile started while eval code runs is parsed as eval code. IsCompilingDirectEval spans the eval's run (Execute
  L231 at 153e42e8 and o2; JSGlobal.cs L145; JSContext.cs L942-952), and the ctor chooses the Eval goal on it
  (FastCompiler.cs L161/L177-179; o2 L166/L182-184).
- Under an **indirect** eval, the request's VisiblePrivateNames is **null** (JSGlobal L145 pushes none), so the library
  leaves EA0009 to the engine (DeclarationsWalk L274-283).
- At 1a the engine's check was the ctor's SyntaxValidation call (FastCompiler.cs L189-190; SyntaxValidation.cs L49,
  L661-665, L1205-1208). Its FastParseException became a SyntaxError in CoreScript.Compile (CoreScript.cs L109-111).
  Commit 2 deletes it.
- The Function constructor's own check (CheckDynamicFunction) runs with the model off and checks no private names
  (DeclarationsWalk L276, L282).

**Predicted move** [inference, not run]: `(0,eval)("new Function('return this.#x')")` was refused at 1a ("Private name
is not declared in an enclosing class") and is accepted at o2. The function is created, and a call throws a TypeError at
run time. 113a's empty list at ValidateIndirectEval does not reach it: the outer text holds no private name, and the
inner compile's request is P6's, not P4's.

**Not counted:** the bundle probes, the B-1 probes and the test262 files of this shape (no probe in c2-dev1 moved for it,
`b1/c2/c2-dev1-reading.txt`).

### Draft Q-155-71 (for the stage's author to carry to the owner; not asked, not decided)

- **Question.** Commit 2 deletes the compiler's own early-error checks. A compile that indirect eval code starts as it
  runs (the Function constructors, `$262.evalScript`, possibly a CommonJS or module body) is parsed as eval code with no
  list of visible private names. So the library leaves the undeclared-private-name check to the engine, and the
  deleted SyntaxValidation call was the only refusal. `(0,eval)("new Function('return this.#x')")` moves from
  SyntaxError to accepted. 113a's empty list covers indirect eval's own text, not these compiles. How should commit 2
  proceed?
- **Option 1 (Recommended): "Empty list at the compile too".**
  - **The change.** The dated amendment also has FastCompiler.cs's ctor (a declared file, L172/L182 at o2) pass an empty
    list where the running eval gives none (`directEvalPrivateNames ?? Array.Empty<string>()`). The library then refuses
    EA0009 at the compile, in message only (as for T112).
  - **Why the empty list is right here.** At P5 the code is global code and no class holds it. At P6 a dynamic function
    or a script sees no private names. Null arises only from JSGlobal L145.
  - **Cost.** One line, no file outside 2.1, and the same c2-compile-2 and c2-dev2. No bundle row is predicted to move
    [inference].
  - **What it does not fix.** The underlying reach (a P6 compile parsed as eval code, and the list a direct eval inside
    a class gives a Function body) stays pre-existing, for commit 3 or later.
- **Option 2: "Push the empty list in JSGlobal".** JSGlobal.cs L145 becomes `PushDirectEvalCompilation(false,
  Array.Empty<string>())`. This touches a file outside 2.1, which is a path-guard and design change.
- **Option 3: "Scope IsCompilingDirectEval to the compile alone".** This fixes the root reach (P6 compiles would become
  Scripts and get EE0167). It is a behavioural change to eval's run-time state (activation, local var env), outside 2.1
  and larger. Not for commit 2.
- **Option 4: "Admit the move".** By row, with the regression shipped. Not recommended.
- **Blocks:** the same as Q-155-70 option 1: the remake, c2-compile-2, c2-dev2, RB-5-2b.
- **To the owner as well:** I-9's CallerScopes face (P6b/P6c, block-level `let` vs a nested eval's `var`) is
  [inference]. Option 1 does not fix it. Options 3 or a later commit would.

## 6. The open item "Unexpected await" (ruling (xlii))

- The deleted check (SyntaxValidation.cs L30-32) was unreachable at 1a: see I-14.
- The shell's retry (Program.cs L258-260, `ex.Message.Contains("Unexpected await")`) is reached only by the library's
  own messages: SyntaxMessages.cs L64-65 (`identifier.await.in-async`, `identifier.await.in-module`) through
  BridgeMessages. Commit 2 does not change these.
- SharedSyntaxBridge.cs L60-63 says the same for the bridge.
- Verdict: not-reached. No move from commit 2.

## 7. Pre-existing points seen (not commit 2's; for the record)

- A Function body built by `new Function` inside a direct eval that a class holds is checked against that class's
  private names, at 1a and o2 alike (I-6). The specification gives a dynamic function no private names.
- The code cache keys a compile by text and options, not by goal or eval context (CoreScript.cs L91-105) [inference on
  consequence].
- A module compiled during an eval's run would be parsed as eval code (ctor L177-178) [inference on reach].
