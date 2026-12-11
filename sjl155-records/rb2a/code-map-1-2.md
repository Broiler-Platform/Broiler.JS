# SJL-15.5 B-1 redo, stage RB-2a: code map for commits 1, 1a, 1b, 1c and 2 at Broiler.JS 18345e2b

## Provenance and label [S]

Written on 2026-12-11 (stage RB-2a of the B-1 redo, under answers 87a to 90a), paper only, **after the lost B-1 runs
were seen**. It is a new text. It **re-derives** from the surviving records which code the lost commits 1, 1a, 1b, 1c
and 2 had to touch. It is **not** the lost design of any of those commits: no hunk, design text or brief of commits
1-1c or 2 survives (loss-inventory 2.1, 2.2), and nothing below claims to reproduce one. Where the merged records say
what a lost commit did, the record is cited. Every other statement about a lost commit is marked [inference]. This map
is input to the RB-2 paper designs. It decides nothing, admits nothing and changes no rule.

**How it was made.** Read-only `git show` / `git grep` at Broiler.JS `18345e2b` (main) and Broiler.VM `731c0afc`, plus
`python3 -I` over two files copied to `work/`. Nothing was built or run, and no repository was edited.

**Line numbers.** `git diff 783e5759 18345e2b -- Broiler.JS Broiler.ECMAScript` is empty [checked 2026-12-11]. So every
line cited at `18345e2b` is also the line at A-2's base `783e5759`, where the merged records quote them. For example,
`SyntaxValidation.cs:768` is the line the 12-05 file cites, and `FastCompiler.CreateClass.cs:104`/`:107` are 46a's
literals.

**Paths.**
- `C/` = `Broiler.JS/Broiler.JavaScript.Compiler/` (the compiler folder, "CMP").
- `P/` = `Broiler.JS/Broiler.JavaScript.Parser/`.
- `E/` = `Broiler.JS/Broiler.JavaScript.Engine/`.
- `G/` = `Broiler.JS/Broiler.JavaScript.Globals/`.
- `F/` = `Broiler.ECMAScript/Broiler.ECMAScript.Frontend/`. At 18345e2b this tree equals tag `ecmascript-v0.1.0-preview.13`
  except for `Directory.Build.props`' suffix, its comment and CHANGELOG (`Broiler.ECMAScript/Directory.Build.props`
  L22-39), so it is the frozen published model.
- `EV/` = `docs/evidence/sjl-15-001/`.
- `COR` = `EV/cutover/predeclared/a0/corr/correspondence.tsv`.
- `COL` = `EV/correspondence-broiler-js.md`.
- `DISP` = `EV/dispositions.md`.
- `PDL` = `EV/cutover/predeclared/a0/list/predeclared.md`.

**Tags.**
- `[MERGED <file> L..]`: a merged record at 18345e2b.
- `[code]`: read from the code at 18345e2b.
- `[inference]`: this map's reading. It decides nothing.

## 1. Which rows commits 1 to 2 carry

These are the rows whose `COR` field 5 names commit 1 or 2 (`COR` L11-L30, read with `python3 -I`). `COR`'s header says
the table decides nothing; field 5 is the session's A-0 assignment, and "the family named is what binds" (`COR` L3).

| Row | `COR` field 5 (verbatim, shortened only by "...") | Commits it reaches here |
|---|---|---|
| DE3 | "1 (the eval request carries InheritedContext.CallerScopes; the model's EA0007/EA0008 at the parse of eval code); 2 deletes SyntaxValidation.ContainsDirectEvalVarConflict, no further move" | 1, 2 (V046's fix in 1a) |
| FF2 | "2 (FastCompiler.EarlyErrors' HasSimpleParameterList and CollectParameterNames deleted), 3 (FunctionFacts.HasSimpleParameterList, ParameterNames, HasParameterExpressions)" | 2 (3 reads) |
| FF6 | "1 (InheritedContext built from the model for eval requests), 3 (FunctionFacts.Kind/IsAsync/IsGenerator)" | 1 (3 reads) |
| LB1 | "1 (the model's jump rows at the parse: P refuses what only the compiler refused), 2 (ControlFlowValidator deleted; no outcome moves against 1)" | 1, 2 |
| PN1 | "1 (the model's private-name rows at the parse; eval requests pass PrivateEnvironmentOf's visible names, an empty list where no class holds the call), 2 (StrictModeValidator's check and DirectEvalSupport.Validate's deleted)" | 1, 2 |
| MR1 | "1 (module rows EE0170, EE0171 at the parse), 7 (the lowering reads ModuleRecord/ImportEntry/ExportEntry); ModuleSourceAnalysis keeps its own parse (PR-155-10)" | 1 (7 reads) |
| EE1 | "1 (the model reports every semantics row at the parse, at P and K), 2 (SyntaxValidation, FastCompiler.EarlyErrors, the Visit* checks and DirectEvalSupport.Validate's checks deleted; no outcome moves against 1)" | 1, 2 |
| EE2 | "1 (the library's first refusal by place, D11)" | 1 |

The following are not assigned to commits 1-2 and are out of scope here: SC1, SC2, DE1, DE2, AB1, FF1, FF3, FF4, FF5,
RS1-RS4, MR2, NE1 and FC1 (commit 3 or later), and SL1-SL5 (none).

Reading (s) [MERGED `EV/decision-rule-revised-2026-12-06.md` L53] also has commit 3 read LB1, PN1, MR1, EE1, EE2, DE3,
FF2 and FF6 through the model's members. Those reads belong to the 3a/3b map.

Commits 1a, 1b and 1c carry no row of their own. They are follow-ups that the records name:
- 1a: reading (h), V046 (DE3); reading (i), retention; answer 48d, test revision [MERGED 12-04b L52 (48d), L54 (h), (i),
  items 5-6].
- 1b: reading (n), narrowing; reading (p), the `Execute(..., string[] callerScopes, ...)` overload [MERGED 12-05 L52].
- 1c: reading (o), CS0419 [MERGED 12-05 L52].

## 2. The commit-1 mechanism that every commit-1 row shares

### 2.1 What the records say commit 1 is

- "the compiler parses with the shared library itself, with the model on" [MERGED 12-04b L107].
- PR-155-4: "The compiler parses with the library's `SyntaxParser.Parse` itself, the model requested". The bridge was not
  taken because "part I forbids any compiler reference to it" [MERGED `docs/roadmap/SharedLibraries.md` L5047, row PR-155-4].
- PR-155-5: "Out of `Broiler.JavaScript.Parser/Bridge/`, to a home the compiler may call: the request builder, the
  regular-expression validator, the message table (with the texts it lacks), the parse-thread hop, and the refusal with
  its place" (same table, L5048).
- PR-155-12: "A direct project reference from the compiler to the Frontend".
- PR-155-6 and PR-155-10: module analysis, `CheckDynamicFunction` and the token chains do not move.
- Answer 48c: "dynamic functions unmoved" means `SharedSyntaxBridge.CheckDynamicFunction`. The compile of the assembled
  source (`JSFunction.cs:1377`, `CoreScript.Compile`) is the compiler's own parse with the model on [MERGED 12-04b L50 (48c),
  item 4].
- PDL 3.4: any node map stays outside bridged nodes' fields ("A-3 holds any node map outside bridged nodes' fields
  (plan.md commit 1)"), so that `parser-sha256` does not move [MERGED PDL L104-107].
- Commit 1 "does not change `FastCompiler.CreateClass.cs`", and 46a's two literals stood at L104/L107 at 9b31b903 and at
  503df57a [MERGED 12-04b item 1; 12-05 item 3]. At 18345e2b they are `C/Declarations/FastCompiler.CreateClass.cs:104`
  and `:107` [code].

### 2.2 Where the compiler parses today [code]

The compiler parses at exactly two sites. Both go through the bridge with the model **off**, because
`ParseRequest.BuildSemanticModel` defaults to false (`F/ParseRequest.cs` L223-236) and `P/Bridge/SharedSyntaxBridge.cs`
`Request` L149-195 never sets it.

1. **The compile.** `C/FastCompiler.cs:198`, in the constructor `FastCompiler(in StringSpan, in JSCompilationOptions,
   ...)` (L162):
   - It calls `SharedSyntaxBridge.Parse(code, BridgeRequestFor(...))`.
   - Then `ForLoopPreparation.Prepare` (L202).
   - Then `SyntaxValidation.ValidateProgram` (L206-207).
   - `BridgeRequestFor` (L126-146) builds the request. For eval code it takes ForcedStrict, InFunction, InMethod,
     InDerivedConstructor and VisiblePrivateNames from the JSContext stacks. It passes **no** InClassFieldInitializer:
     "The field-initialiser flag is DirectEvalSupport's to check before this compile" (L124-125).
2. **Eval code's validating parse.** `C/DirectEvalSupport.cs:715`, in `Validate` (L704-756):
   - It calls `SharedSyntaxBridge.Parse(text, new BridgeRequest{Goal=Eval, ForcedStrict, InFunction=!rejectNewTarget,
     InMethod, InDerivedConstructor, InClassFieldInitializer=rejectArguments, VisiblePrivateNames})`.
   - Then the compiler-side checks (L727-748).
   - Its callers are `Execute` (L145) and `ValidateIndirectEval` (L696-698). `ValidateIndirectEval` is called by
     `G/JSGlobal.cs:132`.

So every direct eval is parsed twice: once at `Validate`, once by `FastCompiler` under `CoreScript.Compile` at
`DirectEvalSupport.cs:227-228`. So is every indirect eval: `JSGlobal.cs:132` and `JSGlobal.cs:144-147`. These are "an
indirect eval's two requests" in reading (h).

The bridge's pieces that PR-155-5 moves [code]:
- the request builder `SharedSyntaxBridge.Request` (`P/Bridge/SharedSyntaxBridge.cs:149-195`);
- the regex validator `P/Bridge/BridgeRegularExpressions.cs`;
- the message table `P/Bridge/BridgeMessages.cs` (`Text` L34-128, `Render` L134-155, `Kept` L161-172);
- the parse-thread hop `OnParseThread` (`SharedSyntaxBridge.cs:210-213`);
- the refusal `Refusal` (L197-206), which renders the first diagnostic at `tokens.At(span.Offset)`.

`BridgeRequest` (`P/Bridge/BridgeRequest.cs:55-95`) has **no** CallerScopes member and no model flag. The tree builder
`BridgeTreeBuilder` (`P/Bridge/BridgeTreeBuilder*.cs`) is internal. The compiler can call it, because
`P/Broiler.JavaScript.Parser.csproj` L34 has `InternalsVisibleTo Broiler.JavaScript.Compiler`.
`C/Broiler.JavaScript.Compiler.csproj` references only LinqExpressions and Engine (L11-12), so PR-155-12's direct
Frontend reference does not exist yet.

### 2.3 What the model supplies [code, F/]

- `SyntaxParser.Parse(ParseRequest)` with `BuildSemanticModel = true` returns `ParseResult.Model` (`SemanticModel`).
  It also reports the model's early errors (the stage table's `semantics` rows) among `ParseResult.Diagnostics`, in
  decision D11's order. The tree, the side tables and the non-model diagnostics are the same as with the model off
  (`F/ParseRequest.cs` L223-236). The supplier for the commit-1 rows is therefore **the diagnostics of a model-on parse**.
  No model member is needed for them. The members (`TargetOf`, `PrivateEnvironmentOf`, `Resolve`, `Module`,
  `FactsOf`...) are what commit 3 or 7 reads.
- The request side:
  - `ParseRequest.Context` (`InheritedContext`): `InFunction`, `InMethod`, `InDerivedConstructor`,
    `InClassFieldInitializer`, `VisiblePrivateNames` and `CallerScopes` (`F/InheritedContext.cs`; PublicAPI L406-420).
  - `CallerScope{Names, IsCatch}` (PublicAPI L258-263).
  - `ParseSwitches.ForcedStrict`.
- The model side (PublicAPI L159-180):
  - `DirectEvalCalls` (every direct-eval candidate, in source order).
  - `CallerScopesOf(CallExpression)`. It returns `null` for a call in sloppy eval code whose request gives no caller's
    records (`F/SemanticModel.cs` L700-712), and throws for a call that is not a candidate (L717-725).
  - `PrivateEnvironmentOf(ClassNode)`, `Resolve(PrivateIdentifier)`, `TargetOf(Break/ContinueStatement)`, `Module`
    (null outside the Module goal), `FactsOf(SyntaxNode)`, `ScopeOf`, `ParentOf` and `EnvironmentOf`.
- Facts are keyed by node identity, and a node of another tree throws `ArgumentException` (`F/SemanticModel.cs`
  L159-188). `SyntaxNode` exposes only `Kind` and `Span` (PublicAPI L753-754), with no parent. So a compiler that keeps
  its bridged `Ast*` tree must map Ast nodes to model answers by source offset (`SourceSpan.Offset`, PublicAPI L628). The
  records name exactly that: 1a's "callee-offset -> encoded caller records map MapDirectEvalCalls reads from the model
  once" [MERGED 12-04b L54 (i)]. They also name the README's later "map of the per-function facts it reads from the
  model" [MERGED `EV/README.md` L1446-1453, part J protocol, "The retention of the compiler's parse result"].

### 2.4 Retention and deferred bodies [code]

`C/Declarations/FastCompiler.DeferredBody.cs`: `DeferredBodyContext` (L46-) keeps the **same** `FastCompiler` instance
and its scope chain alive to compile a nested body later (remarks L11-45). Anything the compiler holds from the parse
lives as long as any deferred body. That is the background of 12-04b reading (i), where commit 1 retained the whole
parse result and 1a reduced it to the offset map, and of the README's part J note [inference on the link; the reading's
words are merged].

### 2.5 Hint of the later home (not a commit-1 record)

The B-1c2s judge's fix at c3b2 names `Syntax/FastCompiler.ModelFacts.cs` and `Expressions/FastCompiler.VisitIdentifier.cs`
as two of the 15 declared files (reconstruction section 11, [VERBATIM transcript L1303-L1343]). So by 3b the compiler
folder held a `Syntax/` subfolder for model reads. Whether PR-155-5's home was `C/Syntax/` from commit 1 is **not stated**
by any surviving record [LOST]. The redo's design chooses it [S] (section 8, D-1).

## 3. Row by row: the code that computes the fact now, and the supplier that replaces it

### 3.1 DE3: declared-name conflicts of eval code (commit 1 model on with CallerScopes, 1a/1b fixes, commit 2 deletion)

**The compiler computes it now [code]:**
- `C/SyntaxValidation.cs:409-443` `ContainsDirectEvalVarConflict(statements, names)`. It scans eval code's top-level
  `var`/function/export declarations against a name set. It has two call sites:
  - `ValidateProgram` L36-41, which receives `directEvalLexicalBindings`. Only `DirectEvalSupport.Validate` passes it,
    at L729. `FastCompiler.cs:206` passes none.
  - `DirectEvalSupport.Validate` L730-734, which receives `parameterBindings`. Its message is "Invalid declaration in
    direct eval code".
- The name sets are made at the caller's compile and passed as constants into the emitted `DirectEvalSupport.Execute`
  call (`C/Expressions/FastCompiler.VisitCallExpression.cs:205`):
  - `CaptureDirectEvalLexicalBindings` (L727-736), over `FastFunctionScope.GetDirectEvalLexicalBindingNames(
    excludeSimpleCatchBindings: !IsStrictMode)` (`C/Scope/FastFunctionScope.cs:741`);
  - `CaptureDirectEvalParameterBindings` (L738-749), over `FastFunctionScope.CurrentDirectEvalParameterBindings`
    (`FastFunctionScope.cs:423`);
  - `CaptureDirectEvalCatchParameterNames` (L718-725), over `GetImmediateCatchParameterNames` (`FastFunctionScope.cs:822`);
  - `CaptureEvalVarEnvNames` (L703-710), over `GetImmediateVarEnvNames` (`:789`).
- The related restricted-name check, K13's: `DirectEvalSupport.IsRestrictedDeclaration` and its family (L742-748,
  L758-836).
- The engine's run-time EvalDeclarationInstantiation conflicts: `E/JSContext.cs:1097-1123`, "Identifier '..' has already
  been declared". They are engine code. DE3's field 5 does not name them.

**The supplier:**
- `InheritedContext.CallerScopes` on eval code's request. With the model on, this makes the library report EA0007
  (`eval.var.lexical-collision`, `F/SemanticRows.cs` L292-295) at the parse of eval code.
- The caller-side answer is `SemanticModel.CallerScopesOf(CallExpression)` for each of `DirectEvalCalls`, read at the
  caller's compile.
- `CallerScopesOf` already includes, for a call in a sloppy function's parameters, every parameter and `arguments` where
  `EnvironmentOf(fn).Arguments` is non-null (`F/SemanticModel.cs` L686-692). That covers what `parameterBindings` and
  K13's `var arguments` case check today, under row EA0007. [inference]: PR-155-21 reads such moves as EA0007's.
- EA0008 is reported only with Annex B off, and the request keeps Annex B on (`COR` DE3 field 7). No EA0008 move is
  expected.

**What the commits do:**
- **Commit 1** [MERGED field 5]: the request carries CallerScopes. [inference]: the encoded `CallerScopesOf` answer must
  travel from the caller's compile, through the emitted `Execute` call, to **both** eval requests (`Validate` L715 and
  the compile at `FastCompiler.cs:198`).
- **The V046 defect at commit 1** [MERGED 12-04b L54 (h), item 6]: "an indirect eval's two requests passed no list of
  caller's records, so the model of the eval code gave none to the direct evals inside it". In code, `CallerScopesOf`
  answers `null` in sloppy eval code whose request gives none (`F/SemanticModel.cs` L700-703, L712). The two indirect
  requests are `G/JSGlobal.cs:132` (`ValidateIndirectEval`) and `G/JSGlobal.cs:144-147`, where `PushDirectEvalCompilation`
  makes `isDirectEvalCompilation` true (`C/FastCompiler.cs:185`).
- **1a** gives both indirect requests an empty list.
- **1b** narrows it [MERGED 12-05 L52 (n)]: "an indirect eval's empty list of caller records is held around its own
  compile only, so compiles started while its code runs get none".
- **Commit 2** deletes `ContainsDirectEvalVarConflict`, both call sites, and the `lexicalBindings`/`parameterBindings`
  arguments of `ValidateProgram`.
- **Kept [inference]**: the `Execute` parameters `lexicalBindings`, `parameterBindings` and `catchParameterNames`
  (`DirectEvalSupport.cs:105`, `:113`). The run time (`PushDirectEval*`, L178-214) and
  `TryGetNestedDirectEvalText`'s `BindsEvalName` guards (L530-559) still use them. Their removal is commit 3's or later.

**Open points:**
- O-DE3-a [code]: `TryGetNestedDirectEvalText` (L530-559) re-validates a constant nested `eval("...")` with the outer
  call's data. [inference]: the inner call's caller records are the outer eval program's lexicals, which are none because
  the program is one expression statement, followed by the outer's records. Reusing the same list is therefore the model's
  answer. The design should say so.
- O-DE3-b: `BridgeMessages` has **no text** for `eval.var.lexical-collision`. `Render` falls back to "Unexpected token
  {0}" (`BridgeMessages.cs:149-153`; checked by `python3 -I` over `F/SemanticRows.cs`). V047's recorded message may then
  move as class M. PR-155-5 adds the missing texts (section 5, F-3).

### 3.2 FF6: eval code's inherited flags (commit 1: "InheritedContext built from the model for eval requests")

**The compiler computes it now [code]**, at the caller's compile, in `VisitCallExpression` (direct-eval branch L91-205):

| Flag | How it is computed now |
|---|---|
| `InMethod` | `allowSuperProperty = scope.Top.Super != null` (L117) |
| `allowSuperCall` (feeds `InDerivedConstructor`) | L131-136, using `nestedEvalInheritsSuperCall` and `RootScope.MemberInits` |
| `InDerivedConstructor` | L144-147: `RootScope.SuperConstructor != null`, or the outer eval's `DirectEvalSuperCallInDerivedConstructor` |
| `InFunction` | `rejectNewTarget` L166-168, through `EnclosedByOrdinaryFunction` (L627-638) or the outer eval's `DirectEvalRejectsNewTarget` |
| `InClassFieldInitializer` | `inMemberInitializer`: field `C/FastCompiler.cs:88`, set at `CreateClass.cs:571` and `CreateFunction.cs:901` |

- These become `Execute` arguments (L205).
- At run time `Execute` pushes them (`DirectEvalSupport.cs:200-214`) onto `JSContext` stacks (`E/JSContext.cs:581-696`,
  `:942`).
- They are read back twice: by `Validate`'s request (L715-724) and by `FastCompiler.BridgeRequestFor` (`FastCompiler.cs:
  126-146`).
- Strictness travels as `inheritStrictMode` → `ForcedStrict`.
- The lowering's function-kind state (generator/async) in `FastFunctionScope` is FF6's commit-3 half. It is not mapped
  here.

**The supplier:** the same `InheritedContext` members, derived from the **caller's** model instead of the compiler's
scope state.
- `FactsOf(node).Kind`: `Method`/`Getter`/`Setter`/`ClassConstructor`/`DerivedConstructor`/`FieldInitializer`/
  `StaticBlock`/`Arrow`/`Normal`/`EvalCode` (`F/SemanticModel.cs` L33-97). `IsAsync` and `IsGenerator` are commit 3's.
- `ScopeOf(call)` and `ParentOf` give the enclosing code.
- Inside eval code, the request's own `Context` gives the inherited part, because its program's kind is `EvalCode`.

**Hazards [code]:**
- A field initialiser **has no scope** (`F/SemanticModel.cs` L692-694, "the class around it is the first scope outside
  it"). A walk by `ParentOf` therefore cannot find `FieldInitializer`. Finding it needs containment by offset over
  `SemanticModel.Functions` (each `FunctionFacts.Node` has a `Span`). That would be a composition of public answers, in
  the manner 59b recorded for AB1's walk ([MERGED `EV/README.md` L1391-1393, 59b]) [inference].
- `BridgeRequestFor` omits InClassFieldInitializer on the compile request (`FastCompiler.cs:124-125`). With the model
  on, the compile request would accept an `arguments` that the validating request refuses. The validating request runs
  first, so no outcome changes [inference]. The design should still make the two requests equal (one request builder,
  section 5 F-4).

Records: field 5 says only "InheritedContext built from the model for eval requests". **How** it was built at 9b31b903
is [LOST].

### 3.3 PN1: private names of eval code (commit 1 visible names; commit 2 deletion)

**The compiler computes it now [code]:**
- Visible names at the caller:
  - `CreateClass.cs:392-393`: `CollectPrivateNames(body.Members)` (L879) combined with `CombinePrivateNames` (L840)
    over the outer `FastFunctionScope.DirectEvalPrivateNames` (`FastFunctionScope.cs:427`). They flow to nested functions
    at `CreateFunction.cs:120`.
  - Emitted by `CaptureDirectEvalPrivateNames` (`VisitCallExpression.cs:751-760`), which **returns null when the list is
    empty** (L754-755).
- The check:
  - `SyntaxValidation.StrictModeValidator`: the constructor L661-666 seeds the eval's names; `VisitClassProperty`
    L684-685; `VisitIdentifier` L1169-1175; `VisitMemberExpression` L1203-1209; `HasPrivateName` L1361-1373;
    `CollectPrivateNames` L1348; `PrivateNameUsage` L1254; `ValidateClassEarlyErrors` L1263.
  - It is run for the compile (`FastCompiler.cs:206-207`) and for eval code (`DirectEvalSupport.cs:729`).

**The supplier:**
- At commit 1, the parse's diagnostics with the model on: EE0167 (Script), EE0177 (Module) and EA0009 (eval code)
  (`F/SemanticRows.cs` L242-275). For eval code they need `InheritedContext.VisiblePrivateNames` as a **list**: null
  "leaves the check to the engine" (`F/InheritedContext.cs` L38-47).
- Field 5 says "eval requests pass PrivateEnvironmentOf's visible names, an empty list where no class holds the call".
  The model side is `ScopeOf(call)`, then `ParentOf` to each `ScopeKind.ClassBody` scope, whose `Node` is the
  `ClassNode` (`F/DeclarationTables.cs` L327-336). Then `PrivateEnvironmentOf(ClassNode).Names[*].Name` and `.Outer`.
  Inside eval code the request's own `VisiblePrivateNames` are appended [inference].
- The lowering's `Resolve(PrivateIdentifier)` is commit 3's.

**Commits:**
- Commit 1 changes the null to an empty list where no class holds the call (field 5).
- Commit 2 deletes the StrictModeValidator checks above and `Validate`'s use of the names (field 5).
- K2, the `case` clause's references, is "no row" (PDL section 7): a move there is Q-155-7.

### 3.4 LB1: jump targets (commit 1 rows at the parse; commit 2 deletes `ControlFlowValidator`)

**The compiler computes it now [code]:**
- `C/SyntaxValidation.cs:446-655` `ControlFlowValidator`:
  - `VisitBreakStatement` L483-497 and `VisitContinueStatement` L499-513 give "No label found for ..", "Illegal break
    statement" and "Illegal continue statement".
  - The label stacks are `PushLabel`/`HasLabel` L635-655.
  - It runs from `ValidateProgram` L48.
- The lowering also has compile-time fallbacks:
  - `C/FastCompiler.cs:552`, `VisitContinueStatement`: `JSEngine.NewSyntaxError("No label found for ..")`.
  - `C/Statements/FastCompiler.VisitBreakStatement.cs:17`.
  - The loop targets come from `C/Scope/LoopScope.cs:6`, which "stays the lowering's" (`COL` LB1).

**The supplier:**
- At commit 1, the parse's diagnostics with the model on: EE0058, EE0059, EE0081, EE0082, EE0136, EE0137, EE0165,
  EE0166, EE0175 and EE0176 (`F/SemanticRows.cs` L67-105, L182-190, L232-240, L262-270). All of them have texts in
  `BridgeMessages`.
- `TargetOf(BreakStatement|ContinueStatement)` → `LabelTarget{Statement, LabelSet}` is commit 3's lowering read.

**Commits:**
- Commit 2 deletes `ControlFlowValidator` (field 5).
- The two lowering fallbacks (`FastCompiler.cs:552`, `VisitBreakStatement.cs:17`) are not on `DISP`'s list ("every
  other `throw new FastParseException` of a `Visit*` method"): they throw `JSEngine.NewSyntaxError`, not
  `FastParseException`. [inference]: they stay as unreachable lowering guards until commit 3 reads `TargetOf`.

### 3.5 MR1: module records (commit 1 rows at the parse; lowering at 7)

**The compiler computes it now [code]:**
- In `SyntaxValidation`, `ValidateProgram` L43-46 runs the following:
  - `ValidateModuleEarlyErrors` L73, which runs for every goal and is inert without imports;
  - `ValidateModuleDeclaredNames` L122;
  - `VarDeclaredNamesCollector` L233;
  - `AddImportedBinding` L258;
  - `CollectExportedNames` L280;
  - `AddExportedName` L336.
- In the lowering, `C/Statements/FastCompiler.Module.cs`:
  - L96 "Identifier '..' has already been declared" (an import);
  - L147 "Export '..' is not defined in module" (`DISP` lists L147 as a `Visit*` check);
  - L206, L234, L246 and L253 (export/import outside a module, unexpected export type, no default binding).

**The supplier:**
- At commit 1, EE0170 (`module.export.duplicate`) and EE0171 (`module.export.undeclared`) among the diagnostics
  (`F/SemanticRows.cs` L247-255). A Module they refuse has no model (`F/SemanticModel.cs` L733-734).
- `SemanticModel.Module` (`ModuleRecord`, ImportEntry, ExportEntry) is commit 7's.
- `ModuleSourceAnalysis` (`Broiler.JS/Broiler.JavaScript.Modules/ModuleSourceAnalysis.cs:50`, `ParseSharedTree`) keeps
  its own parse (PR-155-10).

**Hazard [code]:** `BridgeMessages` has **no text** for `module.export.undeclared`. Today `Module.cs:147` words this case
"Export '..' is not defined in module". With the model on, the library refuses it first and renders "Unexpected token
{0}". That is a class M message move, and a text PR-155-5 should add (section 5, F-3).

**Commit 2:**
- [MERGED] Field 5 for MR1 names no deletion at 2. EE1's field 5 deletes "SyntaxValidation" whole, its module checks
  included, and `DISP` lists `Module.cs:147` among the `Visit*` checks.
- [inference]: commit 2 deletes `SyntaxValidation`'s module checks and the `Module.cs:147` throw. L96 is the lowering's
  import-binding guard, which is no listed site, and is the design's to classify.
- K3 (a destructuring-bound duplicate export refused only after) is "no row" (PDL section 7).

### 3.6 EE1: early errors outside the parse (commit 1 model on; commit 2 deletes the compiler's checks)

**The compiler computes it now [code]**, in four groups. They are listed by `DISP`'s rows "SyntaxValidation",
"FastCompiler.EarlyErrors", "The early-error checks in Visit*" and "DirectEvalSupport.Validate and its checks"; `DISP`'s
line numbers are 6fda6ca4's, and these are 18345e2b's.

1. **`C/SyntaxValidation.cs`** (internal static class, L11-1673):
   - `ValidateProgram` L22-50;
   - the module checks (3.5);
   - `ContainsDirectEvalVarConflict` (3.1);
   - `ControlFlowValidator` (3.4);
   - `StrictModeValidator` L657-1377, which includes the duplicate-parameter check L761-768 ("Duplicate parameter name
     not allowed in this context", the 50a/53a/59a cause), the private names (3.3), the escaped keywords, the
     accessor-arity, `__proto__`, `with`/`delete` and labelled-function checks;
   - the helpers L1379-1673.
2. **`C/FastCompiler.EarlyErrors.cs`** (L1-139):
   - `ValidateFunctionEarlyErrors` L13-32, called once at `CreateFunction.cs:251`: the 'use strict' with non-simple
     parameters, legacy octal, and strict `eval`/`arguments` parameter names;
   - `HasSimpleParameterList` L34;
   - `ParameterNamesContain` L49;
   - `CollectParameterNames` L62;
   - `CollectBindingNames` L69;
   - `ContainsLegacyOctalLiteral` L99, `LegacyOctalLiteralDetector` L106 and `TryGetLegacyOctalToken` L128.
3. **The `Visit*` checks:**
   - `C/Expressions/FastCompiler.VisitCallExpression.cs:411-412` (a super call outside a derived constructor; skipped
     in eval code);
   - `C/Expressions/FastCompiler.VisitMemberExpression.cs:24-25` (a super property outside a method);
   - `C/Expressions/FastCompiler.VisitIdentifier.cs:343-344` (`arguments` in a field initialiser);
   - `C/Statements/FastCompiler.Module.cs:147`;
   - `DISP` adds "every other `throw new FastParseException` of a `Visit*` method for a row the stage table assigns
     `semantics`". The candidates at 18345e2b [code] are: `VisitMeta.cs:24-25` (new.target outside a function);
     `VisitAssignmentExpression.cs:115`, `:337`; `VisitObjectLiteral.cs:151`, `:187`, `:336`;
     `VisitTemplateExpression.cs:31`; `Module.cs:96`, `:206`, `:234`, `:246`, `:253`; `StrictModeExtensions.cs:14`;
     `VisitFor.cs:115`, `:227`; `VisitSwitchStatement.cs:123`; `VisitVariableDeclaration.cs:200`.
   - Which of these is a `semantics` row is the stage table's to say. This map has **not** classified them (section 7).
4. **`C/DirectEvalSupport.cs`:**
   - `Validate` L704-756;
   - `ValidateDirectEvalEarlyErrors` L260-261;
   - `DirectEvalEarlyErrorValidator` L277-355, which skips non-arrow function bodies and parameters (`COL` EE1, J1);
   - `IsRestrictedDeclaration` L758-773, `ContainsRestrictedDeclarator` L775, `ContainsRestrictedBinding` L787, `:800`,
     `:812`, `IsRestrictedName` L824 (K13);
   - `EvalOptions` L689.

**The supplier:** at commit 1, "the model reports every semantics row at the parse, at P and K" (field 5).
- Concretely, `BuildSemanticModel = true` on both compiler parse sites (2.2), with `Context` filled for eval code.
- With the model on, the library refuses the k06 items that only eval code reaches (EE0075, EE0138, EE0130, EE0121,
  EE0015) and the Script-level `super` (EE0162). These are commit 1's recorded moves [MERGED 12-04b items 2-3;
  addendum-2026-12-04b.tsv].
- [inference]: the model was on for `Validate`'s request too. k06's items run through an indirect eval, which reaches
  `Validate` via `ValidateIndirectEval`.

**Commit 2** deletes the four groups, keeping the public `DirectEvalSupport` surface (`Execute`, `ValidateIndirectEval`;
`DISP` "public types SJL-15.5 changes and does not empty").
- It revises `CompilerTests.Duplicate_Params_Rejected_In_Generators` and `..._In_Async_Functions`
  (`Broiler.JS/Broiler.JavaScript.Compiler.Tests/CompilerTests.cs:2895-2899`, `:2902-2906`) to `"use strict"` with a
  dated comment (50a; [MERGED 12-05 item 1]).
- Its recorded admissions are:
  - J000072 and J001979 sloppy at K (50a, 59a);
  - vectors ee0097, ee0111 and ee0147 (53a).
- Its step c: candidate 27d7db41 failed 8.9x then 9.5x, and passed the third taking after 72a's measurement
  (reconstruction section 2). The test is `Broiler.JS/Broiler.JavaScript.Compiler.Tests/DeclarationDenseSourceTests.cs:45`.

### 3.7 FF2: simple parameter list and parameter names (commit 2 deletes the helpers; 3 reads FunctionFacts)

**The compiler computes it now [code]:** `HasSimpleParameterList` (`C/FastCompiler.EarlyErrors.cs:34-44`),
`CollectParameterNames` (L62-67), `CollectBindingNames` (L69) and `ParameterNamesContain` (L49-60).

**Readers outside the early-error code [code]**, all lowering:

| Site | What it reads | Rows of the use |
|---|---|---|
| `C/FastCompiler.cs:685` | `HasSimpleParameterList` (an arrow's block function named `arguments`/`eval`) | AB1, K14 |
| `C/FastCompiler.cs:770` | `HasSimpleParameterList` (Annex B copy-out guard) | AB1, K14 |
| `C/FastCompiler.cs:792` | `ParameterNamesContain` (`arguments` copy-out) | AB1, K14 |
| `C/Declarations/FastCompiler.CreateFunction.cs:265` | `CollectParameterNames` (parameter bindings, scalar parameters) | FF2, RS1 |
| `C/Declarations/FastCompiler.CreateFunction.cs:1020` | `HasSimpleParameterList` (captured-name planning) | FF3 |
| `C/Expressions/FastCompiler.VisitIdentifier.cs:494` | `HasSimpleParameterList` (mapped `arguments`) | FF3 |
| `C/Statements/FastCompiler.VisitBlock.cs:84` | `HasSimpleParameterList` (body `var arguments`) | FF3, FF4 |

`C/Declarations/NumericLocalAnalysis.cs:359`, `:573` has its own `CollectParameterNames(AstExpression)`, a different
member.

**The supplier:** `SemanticModel.FactsOf(functionNode)` → `FunctionFacts.HasSimpleParameterList`, `ParameterNames` and
`HasParameterExpressions` (`F/DeclarationTables.cs` L384-394; PublicAPI L55-64). `ParameterNames` is "The BoundNames of
its parameters, in source order, a name bound twice listed twice". Reaching it from an `AstFunctionExpression` needs the
offset map of 2.3.

**The tension (finding F-1)** [code, against MERGED field 5]:
- Field 5 deletes the two helpers at commit 2 and moves the reads to `FunctionFacts` at 3. But seven lowering sites read
  them, three of them in the K14 family (answers 32-34; PDL K14 "no row; expected no move").
- Commit 2 therefore has to choose:
  - (a) replace the seven readers with `FunctionFacts` through an offset-keyed per-function map read once from the model;
  - (b) keep the helpers, moved out of `FastCompiler.EarlyErrors.cs` into a lowering file, and delete them at 3.
- (a) follows field 5's letter. It fits the README's later "map of the per-function facts it reads from the model", but
  pulls FF2's commit-3 read into commit 2 and touches K14's sites.
- (b) departs from field 5's "deleted" at 2.
- What the lost commit 2 (3a4ab10f) did is [LOST]. Section 8 recommends a choice.

### 3.8 EE2: the order and cap of early errors (commit 1)

**The compiler computes it now [code]:**
- The library's first diagnostic (`P/Bridge/SharedSyntaxBridge.cs:197-206`, `result.Diagnostics[0]`, rendered by
  `BridgeMessages.Render`).
- Then `ValidateProgram`'s fixed order: top-level await L31-32 ("Unexpected await", which the shell's retry reads at
  `Broiler.JS/Broiler.JavaScript/Program.cs:260`), the eval conflict L36-41, the module checks L43-46,
  `ControlFlowValidator` L48, `StrictModeValidator` L49.
- Then the lowering's throws as it visits.

**The supplier:** with the model on, the model's rows join `ParseResult.Diagnostics` "in decision D11's order"
(`F/ParseRequest.cs` L223-236). The compiler keeps throwing the first one at its place. A changed first refusal or text
is class M (`COR` EE2 field 7; PDL section 6, 39 probes "may move in its message text only").

**Hazard:** the three model message ids without a text (`eval.var.lexical-collision`, `module.export.undeclared`,
`template.too-many-strings`; F-3) render as "Unexpected token ..." until texts are added.

## 4. Commits 1a, 1b and 1c: the code their records name

| Commit | Records [MERGED] | Code at 18345e2b [code] |
|---|---|---|
| 1a | Reading (h): V046 fixed in a new commit, "with 48d's test revision, gated with steps a-e" (12-04b L54, item 6). Reading (i): retention reduced to "the callee-offset -> encoded caller records map MapDirectEvalCalls reads from the model once", "if commit 1a's comparison shows no move from it" (L54, item 6). Answer 48d: `PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype` becomes the method `run() {...}` "with a dated comment quoting the old line" (L52, item 5). | `G/JSGlobal.cs:132`, `:144-147`; `C/DirectEvalSupport.cs:696-698`; the compile request at `C/FastCompiler.cs:126-146`/`:198`. The test is `Broiler.JS/Broiler.JavaScript.Compiler.Tests/PropertyStoreCacheTests.cs:316-321`; its old line `run: function () {...}` is L319. `MapDirectEvalCalls` does not exist at 18345e2b; it was commit 1's member [LOST text]. |
| 1b | Reading (n): "an indirect eval's empty list of caller records is held around its own compile only, so compiles started while its code runs get none (alternative: 1a's extent, held through evaluation)". Reading (p): an owed `docs/public-api.md` row "for the `DirectEvalSupport.Execute(..., string[] callerScopes, ...)` overload goes in A-3's records commit" (12-05 L52). | `C/DirectEvalSupport.cs:105` and `:113` are the two `Execute` overloads today. `tailCall` must stay last, because `Broiler.JS/Broiler.JavaScript.ExpressionCompiler/Generator/ILCodeGenerator.VisitCall.cs:57-66` re-emits the call by name with one more `true` (also `DirectEvalSupport.cs:101-102`). The emitted call `VisitCallExpression.cs:16-18`, `:205` binds the overload by its exact parameter list. Today the indirect eval's `PushDirectEvalCompilation` (`JSGlobal.cs:145`) is held through compile **and** run (`context.Eval`, L147); 1b's narrowing concerns that extent. |
| 1c | Reading (o): "commit 1b's four new CS0419 warnings (ambiguous `<see cref="Eval"/>` at JSContext.cs:2290, :2785, :2786, :2789) are fixed by a new commit 1c qualifying the crefs, gated a-e, before commit 2"; "from here every A-3 step also fails on any new build warning against the reference" (12-05 L52). | `E/JSContext.cs` has `<see cref="Eval"/>` at L2265, L2741, L2742 and L2745, and one `Eval(string, string, JSValue)` at L2706. [inference]: 1b's tree had these four crefs 25 and 44 lines lower, so 1b added about 25 lines to `JSContext` before L2265 and about 19 more before L2741, including a second `Eval` overload, which made the bare cref ambiguous. 1b therefore touched `E/JSContext.cs`, outside the compiler folder. |

The files outside `C/` that commits 1-1c touched by record or by necessity are `G/JSGlobal.cs` (1a's V046),
`E/JSContext.cs` (1b, 1c) and the compiler tests. Whether `P/Bridge/*` was touched is [LOST] (D-1).

## 5. Cross-cutting findings for the RB-2 designs

These are code facts at 18345e2b. Each design must state how it handles each one.

- **F-1. FF2's helpers have lowering readers** (3.7). Commit 2 cannot delete `HasSimpleParameterList`/
  `CollectParameterNames`/`ParameterNamesContain` without replacing seven readers, three in the K14 family.
- **F-2. `SyntaxValidation` has non-validation dependents.**
  - `C/FastCompiler.cs:441` (`HasUseStrictDirective` → `SyntaxValidation.IsUseStrictDirectiveLiteral`, L346): FF1's
    lowering read, commit 3.
  - `C/FastCompiler.EarlyErrors.cs:119` (`ContainsLegacyOctalEscapeInString`, L370), which commit 2 deletes anyway.
  - Deleting `SyntaxValidation` "whole" at commit 2 needs L346's helper moved, or FF1 read early.
- **F-3. Three model message ids have no text in this engine's table**: `eval.var.lexical-collision` (EA0007/EA0008),
  `module.export.undeclared` (EE0171) and `template.too-many-strings` (EE0021). They are rendered "Unexpected token {0}"
  (`P/Bridge/BridgeMessages.cs:149-153`; `python3 -I` over `F/SemanticRows.cs` 54 rows against the table). PR-155-5 says
  the moved table gets "the texts it lacks". A text added changes class M's listed texts, not a class.
- **F-4. Two eval requests, built differently.** `Validate`'s (`DirectEvalSupport.cs:715-724`) carries
  InClassFieldInitializer; the compile's (`FastCompiler.cs:126-146`) does not. One request builder (PR-155-5) removes the
  difference. Commit 1's CallerScopes (DE3) must reach both, and 1a's V046 was exactly a both-requests gap.
- **F-5. Null versus empty.**
  - `CaptureDirectEvalPrivateNames` returns null for no names (`VisitCallExpression.cs:754-755`). PN1's field 5 asks
    for an empty list where no class holds the call.
  - `CallerScopesOf` answers null in sloppy eval code without the request's records (`F/SemanticModel.cs` L700-712).
  - Both nulls mean "the engine keeps the check" (`F/InheritedContext.cs` L38-58).
- **F-6. No parent pointers in the shared tree** (PublicAPI L753-754). Every model read from the `Ast*` lowering goes
  through an offset map. A field initialiser has no scope (`F/SemanticModel.cs` L692-694), so InClassFieldInitializer
  needs offset containment over `SemanticModel.Functions` (FF6).
- **F-7. Retention.** Deferred bodies keep the whole `FastCompiler` alive (`C/Declarations/FastCompiler.DeferredBody.cs`
  L11-45). Retaining `ParseResult` keeps tree and model alive with it. This is reading (i)'s object, and the README
  records it as part J's [MERGED `EV/README.md` L1446-1453].
- **F-8. Parse count.** Turning the model on at both sites builds a model per parse: two per direct or indirect eval, one
  per compile, including `CoreScript.Compile` of `new Function` sources (48c). Step c's test is
  `ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount` (`DeclarationDenseSourceTests.cs:45`, bound 8.0x). The
  model's answers are "computed when the model is built and only looked up" (`F/SemanticModel.cs` L707-708). [inference]:
  a per-declaration or per-reference lookup that is not O(1) in the compiler's map is the risk to design against. The
  records say only that commit 2's candidate failed step c twice (8.9x, 9.5x); its cause is [LOST].
- **F-9. 46a/50c literals.** `CreateClass.cs:104`, `:107` must stay together in one file. Commits 1 to 1b did not
  change the file (records). Commits 1-2 have no reason to touch them.
- **F-10. Unchanged by these commits.**
  - `SharedSyntaxBridge.CheckDynamicFunction` (`P/Bridge/SharedSyntaxBridge.cs:106-125`; 48c);
  - `ParseSharedTree` (L83-99, module analysis; PR-155-10);
  - `TokenChain` (L133-146; PR-155-6);
  - the portable compiler (PR-155-11; `Broiler.JS/Broiler.JavaScript.Portable.Compiler/PortableCompiler.cs`).

## 6. Answers and readings that bind these commits (pointers; words as merged)

- 44a/46a/50c: the literals.
- 48a, 48b/50b and 48c: commit 1's moves, then the rows and the check reading. Under 89a, window 1's set
  `s07/rv-corr/probes`, and with it 48b's items, is recorded lost and not read at step d (common-rules "Records after
  the loss", 89a).
- 48d: 1a's test.
- 50a/59a and 53a: commit 2's admissions.
- Readings (h), (i), (n), (o), (p): 1a, 1b, 1c.
- 53b, 59b, (s), (t), (u): commit 3. They are not commits 1-2's, but (t)'s "parameterBindings gap" touches FF2's
  `ParameterNames` (it leaves out `arguments`), which F-1's option (a) would read early.
- Step c: 90a for commits 1 to 1c and 2.
- Lost texts are not applied from summaries (88a). 72a is lost: its "locked measurement" is not re-applied. 90a decides
  step c.

## 7. What this map does not do

- It does not classify the `Visit*` throws of 3.6 (3) by row. That needs the stage table's `js_site` and `semantics`
  assignment (`DISP` row "The early-error checks in `Visit*`"), which this map did not read row by row.
- It derives no step predictions. They come from the real populations under 87a, in the RB-2 design passes.
- It takes no design choice. Section 8 lists the points with a recommendation each, for the session to take or not.

## 8. Design points the map raises (session points [S], recommended first; none is owner-reserved)

- **D-1. The home of PR-155-5's pieces.**
  - Recommended: a compiler-folder home (`C/Syntax/`, the folder the 3b records show) that calls
    `SyntaxParser.Parse` itself (PR-155-4). It builds one `ParseRequest` for both eval requests and the compile, and
    reaches `BridgeTreeBuilder` through the existing `InternalsVisibleTo` until the lowering moves to the shared tree
    (commits 4-9).
  - Not taken: a new member inside `P/Bridge/`, which PR-155-4/-5 exclude for the compiler's request.
- **D-2. FF2 at commit 2 (F-1).**
  - Recommended: option (a). Commit 2 replaces the seven readers with `FunctionFacts` through one per-function offset
    map built once from the model, as field 5 and the README's part J note describe. The three K14 sites are listed in
    the design with snippet predictions.
  - Not taken: (b), keeping the helpers until 3, which departs from field 5's letter.
- **D-3. `IsUseStrictDirectiveLiteral` (F-2).**
  - Recommended: move the one helper beside `HasUseStrictDirective` at commit 2, labelled as FF1's commit-3 read-site.
  - Not taken: reading `FunctionFacts.IsStrict` at commit 2, which pulls FF1 forward.
- **D-4. Missing texts (F-3).**
  - Recommended: add the three texts with the moved table at commit 1. Each changed message is listed as class M with
    both texts.
  - Not taken: leave the fallback text.
- **D-5. Null versus empty (F-5).**
  - Recommended: commit 1 passes empty lists where field 5 says so (no class: empty private names; indirect eval: empty
    caller records, 1a's fix taken into commit 1's design from the start).
  - Not taken: reproduce commit 1's V046 defect and fix it in a separate 1a. Under 87a the redone commits get fresh
    designs, and the 1/1a/1b/1c split is the lost history, not a rule.
  - Whether the redo keeps four commits or folds 1a-1c into 1 is a session point for the RB-2 design. [inference]: no
    merged rule names the split as binding; readings (h), (o) chose separate commits with alternatives recorded.

No point found here is owner-reserved: none changes a rule, a frozen file, a dated text or an admission, and none
reads data after a run. **NEXT_Q stays Q-155-48; no question is drafted.**
