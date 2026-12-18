# SJL-15.5 B-1 redo, stage RB-6a (paper only): design-3a against the code at R1

## 0. What this text is [S]

- **Written 2026-12-14 (about 12:45Z)** at stage RB-6a. This is the reader's part, design to code. It is paper only.
  Nothing was built, launched or committed. No dotnet, node or v13 script ran, and nothing was fetched. The only
  commands were read-only `git show`/`git diff`/`git grep`/`git log` with `GIT_OPTIONAL_LOCKS=0` on
  `/home/user/js-sjl155`, plus `python3 -I` over copies of those outputs. `/home/user/broiler.js` was not needed.
- **What it reads:** `s155/rb2b/design-3a.md` sections 3.1 to 3.7 and every file:line in `s155/rb2b/code-map-3a.md`.
  Both were written on 2026-12-11 against `783e5759`. Each anchor is read at **R1 = `c18743475f697970f1c541e594e15f14213eb58b`**.
  Outside `docs/`, R1's tree equals commit 2's (`5999dca4`): `git diff --stat 5999dca4 c1874347 -- . ':!docs'` prints
  nothing.
- **It edits nothing.** `design-3a.md` is hashed and was not touched. This text only reports. It is input to RB-6a's
  reconciliation (the carried items and the allow file are re-derived elsewhere in the stage).
- **Status words.**
  - **holds:** the cited line is the same text at the same number.
  - **moved:** the same text now sits at another line number.
  - **changed:** the code the design reads is different at R1.
  - **gone:** commit 1 or 2 deleted it.
  - **new:** a fact at R1 that the design does not state, and that bears on 3a.
- **Tags.** [code] traced at R1. [run] a recorded run. [inference] not traced to the end. [S] a session point, with
  its alternative not taken. **[OWNER]** an owner-reserved point. Owner-reserved points are drafted only. Nothing here
  is asked or decided.
- **Evidence kept** (under `s155/rb6a/`):
  - `read/base/*` and `read/r1/*`: `git show` copies of every changed file 3a cites, at 783e5759 and at R1. They are
    mode 0444, with sums in `read/SHA256SUMS`.
  - `work/linemap.py`: a difflib line map over those copies.
  - `work/linemap-out.txt`: its output for every anchor in a changed file.
- Paths are written as in code-map-3a 0:
  - `C/` = `Broiler.JS/Broiler.JavaScript.Compiler/`
  - `E/` = Engine
  - `P/` = Parser
  - `F/` = `Broiler.ECMAScript/Broiler.ECMAScript.Frontend/`
  - `X/` = ExpressionCompiler
  - `L/` = LinqExpressions
  - `B/` = BuiltIns
  - `RT/` = Runtime

## 1. What changed between 783e5759 and R1, by file (the frame for every anchor below)

`git diff --name-status 783e5759 c1874347 -- . ':!docs'` lists 27 paths [code]:

| Group | Paths | What it means for 3a's anchors |
|---|---|---|
| **Frontend** (`F/`, `Broiler.ECMAScript/**`) | none | Every `F/` anchor holds: SemanticModel, DeclarationsWalk, DeclarationTables, SyntaxTree, PublicAPI and SemanticModelTests. |
| Compiler, **deleted** (commit 2) | `C/SyntaxValidation.cs`, `C/FastCompiler.EarlyErrors.cs` | No anchor in design-3a 3.1-3.7 or code-map-3a rests on them (grep: no mention). |
| Compiler, **added** (commits 1 and 2) | `C/Syntax/FastCompiler.Parse.cs` (88 lines), `C/Syntax/FastCompiler.ModelFacts.cs` (303), `C/Syntax/EvalContextEncoding.cs` (124) | code-map 3.1 drafted these. R1 has them, with the differences in items I-02, I-03 and I-26. |
| Compiler, **changed** | `FastCompiler.cs`, `Declarations/FastCompiler.CreateFunction.cs`, `DirectEvalSupport.cs`, `Expressions/FastCompiler.VisitIdentifier.cs`, `Expressions/FastCompiler.VisitCallExpression.cs`, `Expressions/FastCompiler.VisitMemberExpression.cs`, `Statements/FastCompiler.Module.cs`, `Statements/FastCompiler.VisitBlock.cs`, `Broiler.JavaScript.Compiler.csproj` | Line maps in section 3 (`work/linemap-out.txt`). |
| Engine and globals (commit 1) | `E/JSContext.cs` (hunks only at old L980-1007 and L2706-2733), `JSGlobal.cs` | Every JSContext anchor below L980 holds. Every anchor from L1112 to L1938 moves by **+34** with equal text. |
| Parser (commit 1) | `P/Bridge/*` (BridgeMessages, BridgeRegularExpressions, BridgeRequest, SharedSyntaxBridge), `P/FastParser.cs`, new `P/SharedSyntax/*` (SyntaxMessages, SyntaxRegularExpressions, SyntaxRequests, SyntaxThread) | Only one 3a anchor is here: SharedSyntaxBridge L167 (I-05). BridgeScopes, BridgeTreeBuilder* and BridgeTokens are unchanged. |
| Tests | `CompilerTests.cs` (50a), `PropertyStoreCacheTests.cs` (48d) | `DeclarationDenseSourceTests.cs:45` (H-6) holds. |
| **Unchanged**, so every cited line holds | X/ (VisitReturn, VisitCall, VisitTryCatchFinally), L/ (EvalShadowBuilder, BExpression), RT/ (EvalShadowVariable, DictionaryCodeCache), B/Function/JSFunction.cs, E/CallFrames.cs, E/CallStackItem.cs, `Broiler.JavaScript/Program.cs`, C/Scope/FastFunctionScope.cs, C/ForLoopPreparation.cs, C/Declarations/FastCompiler.DeferredBody.cs, C/Declarations/CreateClass.cs, C/Statements/FastCompiler.VisitWithStatement.cs, C/Statements/FastCompiler.VisitProgram.cs, C/Expressions/FastCompiler.VisitAssignmentExpression.cs, VisitUnaryExpression.cs, NumericSpeculation.cs, VisitBinaryExpression.cs, P/Bridge/BridgeScopes.cs, BridgeTreeBuilder*.cs, BridgeTokens.cs | holds |

## 2. Design-3a sections 3.1 to 3.7, anchor by anchor

### 2.1 Section 3.1 (files)

| design-3a 3.1 row | At 783e5759 | At R1 | Status |
|---|---|---|---|
| `C/Syntax/SharedTreeWalk.cs` new | absent | absent (`git ls-tree` of `C/Syntax/` lists EvalContextEncoding, ModelFacts and Parse only) | holds (still new) |
| `C/Syntax/FastCompiler.Resolutions.cs` new | absent | absent | holds (still new) |
| `C/Syntax/FastCompiler.ModelFacts.cs`: "commit 2's per-function map carries three EnvironmentFacts fields" | a draft (design-2 2.3) | exists. `MapFunctionFacts` is at L254-273 and `FunctionFactsOf` at L295-302. The value type is **`FunctionParameterFacts(bool, string[])`** (L233-238), the compiler-side record of ruling (xlii) S-1(a). It has two fields only. | **changed** (I-02) |
| `C/FastCompiler.cs`: the constructor builds the reference map beside the maps of commits 1-2, before the model is dropped. `VisitRuntimeFunctionDeclaration` is L682-700 and `AppendAnnexBOuterBindingAssignments` is L763-836. | L682-700, L763-836 | maps at **L205-207** (the model is a constructor local, from the `ParseProgram` tuple at L202-204); L695-713; L776-849. The K14 readers at L698 and L783 read the FF2 map. | **moved** + **changed** (I-01, I-20) |
| `C/Declarations/FastCompiler.CreateFunction.cs` L327-338, L418-424, L469-480 | as cited | **L331-342, L422-428, L473-484**, text equal | moved (I-10, I-24) |
| `C/Expressions/FastCompiler.VisitIdentifier.cs` L22-131, L336-432 | as cited | L22-131 holds. The branch is **L336-427**: old L338-344 (the class-field throw) became a 2-line comment (L338-339). | holds / **changed** (I-11, I-12) |
| `C/Expressions/FastCompiler.VisitAssignmentExpression.cs` L368-436 | as cited | unchanged file | holds |
| `C/Expressions/FastCompiler.VisitCallExpression.cs` L148-151 | as cited | **L154-157**, text equal | moved (I-18) |
| `C/Statements/FastCompiler.VisitBlock.cs` L31-49 | as cited | L31-49 | holds |
| `C/Scope/FastFunctionScope.cs` L1037-1066 | as cited | unchanged file | holds |
| *(not in 3.1)* `C/Syntax/FastCompiler.Parse.cs` | absent | `ParseProgram` (L32-60) returns `(AstProgram Program, SemanticModel Model)`. The library's `ProgramNode` never leaves it. | **new** (I-03): 3.1 must declare it |
| "No Frontend, Parser, engine ... change"; "the project reference to the Frontend is commit 1's" | csproj L11-12: LinqExpressions and Engine only | csproj **L15-21**: the Frontend reference (commit 1, PR-155-12) | changed as drafted (I-26) |

### 2.2 Section 3.2 (M1: the typed walk and the offset map)

| Anchor | At R1 | Status |
|---|---|---|
| `F/SyntaxTree.cs` L328 (`AddChildren` internal); `F/SemanticModel.cs` L1101-1235, L1139-1144, L1221-1232, L1458, L1462, L1480, L583-597, L612-614; `F/DeclarationsWalk.cs` L611-646, L636-644, L846-892, L878-887, L885-887, L913-981, L968-981, L1079-1112, L1102-1111, L1114, L2066-2077, L2077; `F/DeclarationTables.cs` L439; PublicAPI L130, L133, L146-157; `Broiler.ECMAScript.Frontend.Tests/SemanticModelTests.cs` L1918-1920, L2190-2197 | Frontend unchanged | holds (I-07) |
| `P/Bridge/SharedSyntaxBridge.cs` L167 (one `SourceText` frame for the tree and the tokens) | The compiler no longer parses through the bridge. The frame is now built at `P/SharedSyntax/SyntaxRequests.cs` **L63** (`new SourceText(code.Value ?? string.Empty, string.Empty, code.Offset)`). `ParseProgram` builds the request and `BridgeTokens` from one `span` (Parse.cs L35, L51). The bridge itself delegates (SharedSyntaxBridge R1 L182). | **moved** (I-05) |
| "commit 2's per-function map (`FunctionFactsOf`, keyed by the function node's offset, a collision and a miss throwing)" | ModelFacts L254-273, L295-302: as stated | holds in mechanism. The value type changed (I-02). |
| "Strict code first ... so the per-function map, whose miss throws, is not read for class code ... module code or a strict function" | At R1, **CreateFunction.cs L268** (`ParameterNamesOf(functionDeclaration)`) reads `FunctionFactsOf` for **every** function it compiles, strict and class code included. So do L1024, VisitIdentifier L489, VisitBlock L84 and FastCompiler L698/L783/L805. | **changed** (I-06) |
| "the model is still dropped after the constructor, as commit 1's reading (i) does" | FastCompiler L202-207: `model` is a local. The comments at L85-96 and ModelFacts L27-30 say that the two maps "are what lives with" the deferred bodies. | holds. The comments become untrue under 3a (I-08). |
| "`HasParameterExpressions` ... design-2 2.3 leaves to commit 3" | `FunctionParameterFacts` has no such field. 3a reads it from `model.FactsOf` at the walk. | holds |
| Cost (H-6) | `DeclarationDenseSourceTests.cs:45` unchanged. Commit 2's step c timing test passed on its first taking (20.285 s, c2r) [run]. | holds |
| *(not in 3.2)* where the walk gets `ProgramNode` and on which stack it runs | `SemanticModel` has no tree getter (PublicAPI L160-180). The tree is reachable only inside `ParseProgram`'s `SyntaxThread.OnParseThread` lambda (Parse.cs L49-59; SyntaxThread.cs L32-35, stack ≥ `ParseLimits.StackBytes`). | **new** (I-03, I-04) |

### 2.3 Section 3.3 (M2: the eval-shadow decision)

| Anchor (783e5759) | R1 | Status |
|---|---|---|
| CreateFunction L327-338 (the boundary, `ParametersContainDirectEval`/`BodyContainsDirectEval`) | L331-342 (detector call at L338) | moved (I-10) |
| VisitIdentifier `TryResolveEvalShadow` L22-131; L25-27, L29-31 (exclusions), L33-35 (with guard), L34, L46-93, L50-56, L50-61, L79-81, L95-96, L98-130, L124-125 | same lines | holds (I-11) |
| the `arguments` branch L336-432: "after the class-field check (L343-344) and before `TryGetBlockScopedArguments` (L355)" | L343-344 is **gone** (commit 2, EE1; comment at L338-339). `TryGetBlockScopedArguments` is now at **L350**. | **changed** (I-12) |
| L374-377 (direct-eval program check), L381-384, L386-408, L395-396, L404-407, L415-429 (with block), L431, L434 (the `TryResolveEvalShadow` call) | L369-372, L376-379, L381-403, L390-391, L399-402, L410-424, L426, L429 | moved −5 (I-13) |
| VisitIdentifier L263-288 (`TryGetStaticIdentifierVariable`) | L263-288 | holds |
| VisitAssignmentExpression L195-197, L368-436, L708-712; VisitCallExpression L458 | unchanged / L458 | holds (I-15) |
| FastCompiler.cs **L132** ("compiled with `BridgeGoal.Eval`") | `BridgeRequestFor` was deleted by commit 1. Eval goal: FastCompiler.cs **L192-204** (`EvalRequestFor` with 114a's two `??` defaults at L181 and L199; `ParseProgram(..., ParseGoal.Eval, ...)` at L203). Parse.cs L41 maps to `BridgeGoal.Eval`. | **gone**/re-sited (I-14, I-34) |
| CreateFunction L400-403 (eager `arguments` of a non-arrow function with a direct eval) | L404-407 | moved (I-16) |
| `FastFunctionScope.cs` L789-815; `RT/EvalShadowVariable.cs`; `E/JSContext.cs` L1598-1631, L1633-1636 | unchanged; unchanged; **L1632-1665, L1667-1670** | holds / moved +34 (I-17) |
| `F/DeclarationsWalk.cs` L1114 (Inherited at eval code's top level) | unchanged | holds |
| *(design text)* "At program scope no compile-time scope declares `arguments`" (also 3.5 item 2, R-3a-3) | VisitIdentifier R1 L364-426: in a Script's top-level code that is neither eval, module nor arrow, `arguments` falls through to `MaterializeArgumentsBinding()` (L426) on the program's root scope. So a program **does** declare one once its own top-level code reads `arguments`. | **new** (I-38) |

### 2.4 Section 3.4 (M3: rule (b))

| Anchor | R1 | Status |
|---|---|---|
| VisitCallExpression L148-151 (`useActivationBinding`, `activationOwner`) | **L154-157**, text equal | moved (I-18) |
| CreateFunction L18 (`parameterInitializerDepth`), L357-364 | L18, L361-368 | holds / moved |
| VisitCallExpression L703-710 (`CaptureEvalVarEnvNames`); FastFunctionScope L789-815 | same | holds |
| `disallowArgumentsDeclaration` "stays false for arrows" | VCE L122, text equal. Its readers at run time are now DirectEvalSupport L194, L198 and L215 (activation, declared bindings). Its early-error reader `IsRestrictedDeclaration` is **gone** (commit 2, K13; answer 115a). | holds (I-18) |

### 2.5 Section 3.5 (M4: the block-function `arguments` binding)

| Anchor | R1 | Status |
|---|---|---|
| `P/Bridge/BridgeScopes.cs` L27-33, L205, L205-206 | unchanged | holds |
| VisitBlock L31-49 (pending Annex B names) | L31-49 | holds |
| FastCompiler `GetAnnexBOuterBinding` L868-896 | **L881-909** | moved (I-23) |
| FastCompiler L790-799 (`arguments` copy-out of a non-arrow function; `ParameterNamesContain` at L792) | **L803-812**. Line text equal, but `ParameterNamesContain` is now the instance member over `FunctionParameterFacts.ParameterNames` (ModelFacts L280-290). | moved + **changed** reader (I-21) |
| CreateFunction L340-380 (parameters), L418-424 (eval-shadow registration), L111-119, L389-391 | L344-384, L422-428, L111-119, L393-395 | moved / holds (I-23) |
| VisitBlock L69-90 (body `var arguments` with non-simple parameters) | L69-90. **L84 reads the FF2 map** (`HasSimpleParameterList(rootFunction)`). | **changed** (I-22) |
| VisitIdentifier `MaterializeArgumentsBinding` L483-526 | **L478-521**. Old L494 is now L489 and reads the FF2 map. | moved + **changed** (I-22) |
| FastCompiler L684-690 and L769-774 (the non-simple arrow special case) | **L697-703, L782-787**. `!HasSimpleParameterList(rootFunction/currentFunction)` now reads the model's `HasSimpleParameterList` through the map. | **changed** (I-20) |
| `E/JSContext.cs` L723-729, L1639; CallFrames L436-437 | L723-729; **L1673**; unchanged | holds / moved |
| VisitIdentifier L355, L374-377, L404-407 | L350, L369-372, L399-402 | moved |
| *(snippet premises of 3.3/3.5)* the commit-2 answers design-3a infers for `3a-10`, `3a-21`, `3a-38`, `3a-41`, `3a-44`, `3a-48`, `3a-49` | Recorded outputs at `$REF/d` and `b1/c2r/d` differ from the inference (section 4) [run] | **new**, [OWNER] (I-39) |

### 2.6 Section 3.6 (M5: the frame-held tail call)

| Anchor | R1 | Status |
|---|---|---|
| CreateFunction L469-480 (frame-pop `TryFinally`; generator/async without it) | **L473-484**, text equal | moved (I-24) |
| `X/Generator/ILCodeGenerator.VisitTryCatchFinally.cs` L16-21, L81-84; `E/CallFrames.cs` L338-350, L419-439, L512-529; `B/Function/JSFunction.cs` L1038-1055, L213-222; `BExpression.cs` L56, L548; `F/SemanticModel.cs` L1469-1480 | unchanged files | holds |
| `E/JSContext.cs` L1325-1327 (eval `var`s at run time) | **L1359-1361** | moved +34 |
| DirectEvalSupport `Execute` `tailCall` last (L101-102); `JSTailCall.Resolve` (L229) | L101-102; **L248** | holds / moved (I-27) |

### 2.7 Section 3.7 (what 3a keeps)

| Item | R1 | Status |
|---|---|---|
| `VisitWithStatement.cs` | unchanged | holds |
| `TryGetStaticIdentifierVariable` (L263-288) | L263-288 | holds |
| `MaterializeArgumentsBinding` | L478-521. Its mapped-object test reads the FF2 map (L489). | changed (I-22) |
| CreateFunction L400-403 | L404-407 | moved |
| `CaptureDirectEvalBindings` (VCE L640-647) | L640-647 | holds |
| "every Annex B alias other than `arguments`; K1's forms" | FastCompiler L697-703 / L782-787, now model-read | changed reader (I-20) |
| "the engine (77a)" | E/ changed by commit 1 only (eval request plumbing). No frame or tail-call line changed. | holds |

## 3. Code-map-3a, every file:line

Line maps come from `work/linemap-out.txt`. "+n/−n" is the R1 offset with text equal.

| code-map section | Anchors (783e5759) | R1 | Status |
|---|---|---|---|
| 2.1 | `F/PublicAPI.txt` L529-535, L753-756, L360-368, L254-255, L902-904, L553-556, L628; `F/SyntaxTree.cs` L300-312, L328; `F/SyntaxTree.Expressions.cs` L464-497, L489-497; `F/ParseRequest.cs` L236 | unchanged | holds |
| 2.1 | `P/Bridge/SharedSyntaxBridge.cs` L167 | `P/SharedSyntax/SyntaxRequests.cs` L63; Parse.cs L35, L51 | moved (I-05) |
| 2.2 | `F/SemanticModel.cs` L502-508, L531-537, L1306-1368 (L1322, L1326, L1347, L1359, L1363, L1367), L1101-1136, L1107-1115, L1149-1168, L1160-1166, L1141-1144, L1178-1235, L1187-1188, L1196-1202, L1223-1232, L552-560, L1404-1495 (L1436, L1448, L1454, L1458, L1462, L1466, L1480), L653, L299, L321, L364, L275, L266, L668; PublicAPI L5, L7, L167-168 | unchanged | holds (I-07) |
| 3.1 | "Parse.cs (`ParseProgram` ... returns tree and SemanticModel)", "ModelFacts.cs (`MapDirectEvalCalls` ...; commit 2 adds `MapFunctionFacts`/`FunctionFactsOf`)", "drops the model"; csproj L11-12 | Parse.cs L32-60 (returns the **bridged** `AstProgram` and the model, not `ProgramNode`); ModelFacts L68-136, L254-273, L295-302; constructor L202-207; csproj L15-21 | **changed** (I-26, I-03) |
| 3.2 table | `P/Bridge/BridgeTreeBuilder.Expressions.cs` L19-22, L253-254, L326; `BridgeTreeBuilder.Functions.cs` L169, L234, L291, L330; `BridgeTreeBuilder.cs` L277; `BridgeTreeBuilder.Modules.cs` L81, L103; `C/ForLoopPreparation.cs` L652, L814, L816, L830, L843, L858, L882, L946-949; `P/Bridge/BridgeTokens.cs` L124-129 | unchanged | holds |
| 3.2 H-1 | `C/FastCompiler.cs` L202 (`ForLoopPreparation.Prepare` after the parse) | **L211**, after the two maps (L205-207) | moved (I-09) |
| 3.2 H-3 | VisitIdentifier L327-334 | L327-334 | holds |
| 3.2 H-4 | `C/Declarations/FastCompiler.DeferredBody.cs` L11-45; PublicAPI L142-144, L28 | unchanged | holds |
| 3.2 H-5 | function-offset agreement (review 2-4) | Shown for every function `CreateFunction` compiles, by commit 2's seven gated steps (every one reads `FunctionFactsOf`, a miss throws; c2r stop=0) [run; code] | changed: evidenced (I-05) |
| 3.2 H-6 | `DeclarationDenseSourceTests.cs:45` | unchanged | holds |
| 4.1 | VisitIdentifier L22-131, L25-27, L29-31, L33-35, L46-93, L98-130, L79-81, L137-153, L162-170, L174-245, L210-219, L221-241, L263-288, L290-308, L312-325, L327-334 | same | holds |
| 4.1 | VisitIdentifier L310-455; L336-432; L343-344 | L310-450; L336-427; **gone** | changed / gone (I-12) |
| 4.1 | VisitIdentifier L355-356, L374-377, L381-384, L386-408, L415-429, L431, L434-439, L441-445, L447-454, L463-476 | −5 (L350-351 ... L458-471) | moved (I-13) |
| 4.1 | VisitIdentifier L483-527, L492-494 | L478-522. **L494 is now L489** and reads the FF2 map (as code-map predicted) | changed (I-22) |
| 4.1 | VisitAssignmentExpression L195-197, L368-436, L708-712; VCE L458; VisitUnaryExpression L96-103; NumericSpeculation L211-212; VisitBinaryExpression L402 | unchanged / L458 | holds |
| 4.2 | FastCompiler L34-40 | L34-40 | holds |
| 4.2 | CreateFunction L327-338, L334, L409, L418-424 | L331-342, L338, L413, L422-428 | moved +4 (I-10) |
| 4.2 | `L/EvalShadowBuilder.cs` L27-28; `E/CallStackItem.cs` L146-147; `E/CallFrames.cs` L419-439; FastFunctionScope L1037-1066; `RT/EvalShadowVariable.cs` L17-36; `E/JSContext.cs` L723-729 | unchanged | holds |
| 4.2 | `E/JSContext.cs` L1290, L1309 | L1324, L1343 | moved +34 |
| 4.3 | FastCompiler L651-726, L682-700, L684-690, L693, L721-722, L763-836, L769-774, L790-799, L815-835, L849-866, L868-896, L884-895 | +13: L664-739, L695-713, L697-703, L706, L734-735, L776-849, L782-787, L803-812, L828-848, L862-879, L881-909, L897-908. **L685 and L770 changed** (they read the FF2 map). | moved + changed (I-20, I-21, I-23) |
| 4.3 | CreateFunction L112-119; FastFunctionScope L562; VisitBlock L28-49; VisitProgram L283-286 | unchanged | holds |
| 4.3 | CreateFunction L389-391, L400-403; VisitBlock L58-94 (L84) | L393-395, L404-407; L58-94 with **L84 changed** | moved / changed (I-22) |
| 4.3 | `E/JSContext.cs` L1242-1260 | L1276-1294 | moved +34 |
| 4.4 | VCE L91-205 (direct-eval branch) | L92-210. **Private names** come from `DirectEvalEntryFor(identifier)` (L116-121), not `CaptureDirectEvalPrivateNames`. The call passes `callerScopes` and `InheritedContext` (L211). | changed (I-28) |
| 4.4 | VCE L640-647, L656-663, L688-698, L703-710, L718-725, L727-736; FastFunctionScope L670-698, L710-739, L789-815 | same | holds |
| 4.4 | VCE L148-151 | L154-157 | moved +6 (I-18) |
| 4.4 | VCE L16-18 (the reflected `Execute` overload) | **L17-19**: 28 parameters, `string[] callerScopes, int inheritedContext` before `tailCall` | changed (I-27) |
| 4.4 | DirectEvalSupport L101-102 | L101-102 | holds |
| 4.4 | DirectEvalSupport `Execute` L113-257; L181-183, L186, L190, L194-196, L227-228, L229, L230-251 | `Execute` has three overloads (L105, L115, **L127**). `ParseEvalCode` (L629-650) replaces `Validate`. L199-201, L204, L208, L212-214, **L246-247** (`CompileDirectEvalCodeAt(directEvalDepth, inheritStrictMode, callerScopes, inheritedContext)`), L248, L249-270. | changed (I-27) |
| 4.4 | `E/JSContext.cs` L189-240, L513-514, L550-557 | same | holds |
| 4.4 | `E/JSContext.cs` L1112-1137, L1288-1330, L1383 | L1146-1171, L1322-1364, L1417 | moved +34 |
| 4.4 | VisitProgram L170-199; FastCompiler L343-363 | unchanged; **L350-370** | holds / moved +7 |
| 4.5 | VisitWithStatement L12-42 (L17, L34, L35, L36-40); VCE L667-686; `E/JSContext.cs` L524-525; VisitIdentifier L33-35, L266-288, L321; `B/Function/JSFunction.cs` L1018-1021 | unchanged / same | holds |
| 4.5 | VisitIdentifier L355, L415-429 | L350, L410-424 | moved −5 |
| 4.5 | `E/JSContext.cs` L1509-1512, L1577, L1591-1622, L1633- | L1543-1546, L1611, L1625-1656, L1667- | moved +34 |
| 5.1 | CreateFunction L321-323, L469-480, L469-475 | L325-327, L473-484, L473-479 | moved +4 (I-24) |
| 5.1 | FastCompiler L312-313, L382 | L319-320, L389 | moved +7 (I-31) |
| 5.1 | `E/CallStackItem.cs` L80-147 | unchanged | holds |
| 5.2 | `X/Generator/ILCodeGenerator.VisitReturn.cs` L17-39, L45-73; `VisitCall.cs` L44-89, L46-50, L58-72, L74-88; `VisitTryCatchFinally.cs` L16-21; `RT/DictionaryCodeCache.cs` L153-157; `Broiler.JavaScript/Program.cs` L243, L366; `B/Function/JSFunction.cs` L1038-1055 | unchanged | holds |
| 5.3 | `E/CallFrames.cs` L21-54, L245-263, L266-282, L289-305, L312-335, L338-350, L366-375, L419-439, L447-457, L478-489, L491-500, L512-529, L531-536 | unchanged | holds |
| 5.3 | `E/JSContext.cs` L699-743, L703-707, L718-739, L723-729, L745-762, L768- | same | holds |
| 5.3 | `E/JSContext.cs` callers L1127, L1244, L1290, L1392, L1399, L1635, L1694, L1723, L1808, L1898, L1938 | L1161, L1278, L1324, L1426, L1433, L1669, L1728, L1757, L1842, L1932, L1972 | moved +34 (I-17) |
| 5.4 | CreateFunction L474-480; `F/SemanticModel.cs` L1468-1480; `E/JSContext.cs` L732-738; CallFrames L447-457; JSFunction L1021 | L478-484; unchanged; L732-738; unchanged | moved / holds |
| 6 | `TryResolveDirectEvalBinding` L714-739; `CallFrames.TryGetLexicalPosition` | same | holds |
| 7 | node runs over `work/*.js` | not code | n/a |

## 4. Items, with what each means for M1 to M5

Item numbers I-19, I-29 and I-30 are not used. I-19 (115a's K13 forms against M3) is folded into I-18. I-29 (the
JSContext anchors of code-map 4.4/4.5) is folded into I-17. I-30 (the unchanged files) is section 1's last row.

Each item gives its status, the facts at both commits, what it means for M1-M5, and a recommendation with the
alternative not taken. Items marked **[OWNER]** are drafted for the owner and are not decided here.

### Section 3.1 and M1

- **I-01, FastCompiler.cs anchors (moved, changed).**
  - At R1, the constructor parses with `ParseProgram` (L202-204) and builds `directEvalCalls` (L205) and
    `functionFactsByOffset` (L207).
  - It runs `ForLoopPreparation.Prepare` at L211.
  - `VisitRuntimeFunctionDeclaration` and `AppendAnnexBOuterBindingAssignments` are +13.
  - **M1:** 3a's reference map belongs between L207 and L211. That is before the for-loop pass, as H-1 needs, and
    while `model` is live. Design 3.1 holds in substance.
  - **Recommendation [S]:** re-anchor only.
  - Not taken: building the map after L211 (the for-loop pass's temporaries would then exist, H-1).
- **I-02, the per-function map's value (changed).**
  - The map design-3a extends now exists. Its value is `FunctionParameterFacts(HasSimpleParameterList,
    ParameterNames)` (ModelFacts L233-238), the copied compiler-side record of ruling (xlii) S-1(a).
  - **M1, M2, M3, M5:** the sketches `FunctionFactsOf(fn) is var facts && (facts.DirectEvalInParameters || ...)` and
    `HoldsFrameBindings` need four more fields: DirectEvalInParameters, DirectEvalInBody, DirectEvalOrWithWithin and
    CreatesArguments.
  - **Recommendation [S]:** extend the one record with copied booleans only, so no library node is kept (S-1(a)'s
    form), and rename it, since "ParameterFacts" stops being true. Keep the one map, its one collision check and its
    one miss rule.
  - Not taken: a second map keyed the same way (a second collision check and a second lookup per site, with no gain).
- **I-03, `ProgramNode` is not reachable where the constructor runs (new).**
  - `ParseProgram` (Parse.cs L32-60) builds the bridged tree from `result.Tree` inside `SyntaxThread.OnParseThread`.
    It returns only `(AstProgram, SemanticModel)`.
  - `SemanticModel` exposes no tree (PublicAPI L160-180), and Identifier nodes are not reachable from
    `Scopes`/`Functions`.
  - **M1:** 74a's "typed walk from ParseResult.Tree" cannot be written in the files design-3a 3.1 declares.
  - **Recommendation [S]:** declare `C/Syntax/FastCompiler.Parse.cs` in 3a's 3.1, which is inside the compiler folder.
    `ParseProgram` then returns the compact reference map, or the tree, as a third tuple element.
  - DirectEvalSupport's `ParseEvalCode` reads `.Program` by name (L640), so DirectEvalSupport.cs need not be declared.
    FastCompiler.cs L202 deconstructs the tuple and changes, but it is declared already.
  - Not taken: a public tree member on the model (a Frontend change, against 74a's "No Frontend change").
- **I-04, the walk's stack (new) [inference].**
  - The library's parse and the bridge's tree build run on a stack of at least `ParseLimits.StackBytes`
    (SyntaxThread.cs L32-35).
  - The constructor's maps (L205-207) are flat loops over model lists. 3a's typed walk would be the first recursion
    over the library's tree outside that thread. A deep tree that parses could then overflow the constructor's stack.
  - **M1:** a new risk; design-3a 11 does not list it.
  - **Recommendation [S]:** run the walk inside the `OnParseThread` lambda and return only the compact map (with
    I-03).
  - Not taken: an iterative walk with an explicit stack in the constructor (it works too, but it is a second traversal
    shape for the exhaustiveness guard to cover).
- **I-05, the offset frame and H-5 (moved, evidenced).**
  - SharedSyntaxBridge L167's `SourceText` frame is now `P/SharedSyntax/SyntaxRequests.cs` L63.
  - `ParseProgram` builds the request and `BridgeTokens` from one `span` (Parse.cs L35, L51).
  - The equality 3a's key needs, `AstIdentifier.Start.Span.Offset == node.Span.Offset`, is already relied on by commit
    1's direct-eval map (ModelFacts L31-34, L221).
  - For functions it is relied on by commit 2's FF2 map. Every function `CreateFunction` compiles reads
    `FunctionFactsOf` (CreateFunction L268), and a miss throws. All seven c2r steps were stop=0 [run].
  - **M1:** H-5 is shown by run for function nodes. For Identifier/BindingIdentifier offsets it rests on the same
    frame [code] and on commit 1's eval-identifier key [run].
  - **Recommendation [S]:** cite the new anchors and this evidence. Keep design-3a risk 1 for Identifier keys
    (for-loop temporaries, shorthand).
  - Not taken: dropping risk 1.
- **I-06, "strict code first" (changed premise).**
  - design-3a 3.2 tests `!isStrictFunction` first "so the per-function map, whose miss throws, is not read for class
    code ... module code or a strict function".
  - At R1 the map is read for **every** compiled function: CreateFunction L268 is unconditional, and so are L1024,
    VisitIdentifier L489, VisitBlock L84 and FastCompiler L698/L783/L805.
  - **M2, M3, M5:** the guard is still right on meaning (strict code makes no sloppy-eval or BlockFunction answers).
    Its stated reason is gone, and risk 1's key coverage for `CreateFunction` callers is shown by commit 2's runs.
  - **Recommendation [S]:** keep the guard and reword its reason.
  - Not taken: dropping the guard (strict functions with a direct eval have `DirectEvalInBody` true, and rule (b) and
    M5 would then reach them).
- **I-07, Frontend anchors (holds).** `Broiler.ECMAScript/**` is unchanged between 783e5759 and R1. Every
  SemanticModel, DeclarationsWalk, DeclarationTables, SyntaxTree, PublicAPI and SemanticModelTests line that 3.2-3.6
  and code-map 2 cite holds. Design-3a's [simulation] traces (`rb2b/work/fix2`, `fix3`) still restate the same library.
  **Recommendation:** none.
- **I-08, retention comments (changed under 3a).**
  - FastCompiler.cs L85-96 and ModelFacts.cs L27-30 say that the direct-eval map and the per-function facts map are
    "all a compiler ... holds" of the model.
  - **M1:** 3a's reference map makes both untrue, in two files 3a declares.
  - **Recommendation [S]:** reword them in 3a, comment only (ruling (xlii) S-2's pattern).
  - Not taken: leaving them for a cleanup (they would be untrue from 3a on).
- **I-09, H-1 order (moved).** `ForLoopPreparation.Prepare` is now at L211, after the maps. H-1's name check stays
  needed, because the bridged identifiers the lowering looks up include the pass's temporaries. **Recommendation:**
  re-anchor.

### M2 and M3

- **I-10, M2's boundary site (moved).**
  - CreateFunction L327-338 is now L331-342, with the detector call at L338.
  - `ParametersContainDirectEval` and `BodyContainsDirectEval` are still present (VisitIdentifier L137-170).
  - **M2:** the sketch applies as written.
  - **Recommendation:** re-anchor.
- **I-11, `TryResolveEvalShadow` (holds).** L22-131 are byte-equal at R1. M2's gate, the exclusions and the chain build
  apply as written.
- **I-12, the `arguments` branch insertion point (changed).**
  - Commit 2 deleted the class-field throw (old L343-344, EE1). R1 L338-339 hold the 2-line comment that replaced it.
  - `TryGetBlockScopedArguments` is at L350.
  - **M2 and M4:** the sketch's "after the class-field check (L343-344)" names nothing at R1. The route then stands
    directly after the EE1 comment, before L350.
  - No behaviour follows: a field initialiser is strict class code, so the model gives it no Dynamic answer, and the
    library refuses `arguments` there at the parse.
  - **Recommendation [S]:** re-anchor to "after L338-339, before L350".
  - Not taken: an explicit `inMemberInitializer` test before the route (dead code under EE1).
- **I-13, VisitIdentifier anchors after the branch (moved −5).**
  - L374-377 → L369-372, L395-396 → L390-391, L404-407 → L399-402, L415-429 → L410-424, L431 → L426, L434 → L429.
  - **Recommendation:** re-anchor. These are lowering paths M2 and M4 keep as the base's.
- **I-14, eval code's goal (gone and re-sited).**
  - `BridgeRequestFor` (old FastCompiler L118-146, with `BridgeGoal.Eval` at L132) was deleted by commit 1.
  - The eval request is now built at FastCompiler L192-201 with 114a's defaults (L181, L199), and parsed with
    `ParseGoal.Eval` at L203. Parse.cs L41 maps it to `BridgeGoal.Eval`.
  - **M2 and M4:** the model's fallback at eval code's top level is still Inherited (DW L1114, unchanged), so
    R-3a-3's eval-top-level clause and `3a-50` stand.
  - **Recommendation:** re-anchor to FastCompiler L203 and Parse.cs L41.
- **I-15, the other `TryResolveEvalShadow` callers (holds).** VisitAssignmentExpression L195-197, L368-436, L708-712
  and VCE L458 are unchanged. M2's caller list in 3.3 stands.
- **I-16, eager materialisation (moved).** CreateFunction L400-403 is now L404-407, still with the base detectors (FF3).
  3.3's "keeps the base detectors" holds.
- **I-17, engine anchors (moved +34).**
  - Commit 1's JSContext hunks sit at old L980-1007 and L2706-2733.
  - The anchors 3a reads (`ResolveIdentifier`, `TryResolveDirectEvalBinding`, `Register`,
    `SetDirectEvalVarBinding`, `GetOrCreateDirectEvalLocalBinding`, the overlay's `globalVars` read, and the run-time
    eval-var path) are byte-equal. Those at or after old L1112 are shifted by +34. L189-768 hold.
  - **M2, M4, M5:** no frame, registration or with-lookup line changed. 77a's mechanism reads the same engine.
  - **Recommendation:** re-anchor.
- **I-18, M3's site (moved), and the K13 deletion.**
  - VCE L148-151 is now L154-157, byte-equal. `disallowArgumentsDeclaration` (L122) is still false for arrows.
  - Execute's `requiresActivation = disallowArgumentsDeclaration || useActivationBinding` is now DirectEvalSupport
    L198 (base L180).
  - Commit 2 deleted only the restriction check: `IsRestrictedDeclaration`, K13, answer 115a.
  - **M3:** rule (b)'s sketch applies unchanged.
  - 115a's accepted lexical `arguments` forms in a parameter-initialiser eval (let, const, class, catch) are local to
    the eval code and add nothing to a variable environment. Rule (b) and M4's cell do not meet them [inference].
  - **Recommendation:** re-anchor. Name 115a in 3.4's text as read.

### M4

- **I-20, the K14 readers in FastCompiler.cs (changed, as code-map 4.3 predicted).**
  - L697-703 and L782-787 test `!HasSimpleParameterList(rootFunction/currentFunction)` through the FF2 map, which gives
    the model's `FunctionFacts.HasSimpleParameterList`.
  - **M4:** item 3 (the special case "stays for `eval` and a non-holder's `arguments`, goes for a holder's") now
    composes two model reads: the holder test and this one. No compiler-side parameter walk remains.
  - The base answer the design traced is unchanged in text, but it is no longer derived the same way.
  - **Recommendation [S]:** re-anchor and state that both reads are the model's.
  - Not taken: none.
- **I-21, 53b's site (moved; reader changed).**
  - L790-799 is now L803-812.
  - `ParameterNamesContain` (L805) is the instance member over `FunctionParameterFacts.ParameterNames` (ModelFacts
    L280-290). That list holds `arguments` only where a parameter is spelled so.
  - **M4 item 4:** "no alias (a parameter named `arguments`) skips, as the base's `ParameterNamesContain` did" is now a
    model answer on both sides. 53b's `alias.Kind == BindingKind.Arguments` test replaces a model-fed test, not a walk.
  - **Recommendation [S]:** keep 53b's test as designed. Say in 3.5 that the replaced test already read
    `FunctionFacts.ParameterNames`.
- **I-22, MaterializeArgumentsBinding and VisitBlock (changed).**
  - VisitIdentifier L489 and VisitBlock L84 read the FF2 map's `HasSimpleParameterList`.
  - **M4 item 1:** the cell is made in the body's scope, never the root's `arguments` slot. That holds:
    MaterializeArgumentsBinding (L478-521) still returns any own root `arguments` first.
  - **Recommendation:** re-anchor.
- **I-23, the other M4 anchors (moved/holds).**
  - `GetAnnexBOuterBinding` is at L881-909, the parameters at CreateFunction L344-384, and the eval-shadow registration
    at L422-428.
  - CreateFunction L111-119, VisitBlock L31-49 and BridgeScopes hold. CreateFunction L389-391 is now L393-395.
  - **Recommendation:** re-anchor. M4's order (the cell registered after `bodyInits`, after L428's loop) stands.

### M5 and the eval runtime

- **I-24, M5's frame-pop site (moved).**
  - CreateFunction L469-480 is now L473-484, byte-equal: the generator/async branch, then `TryFinally(bodyExpression,
    Pop(...))`.
  - X/, CallFrames, JSFunction and BExpression are unchanged.
  - **M5:** the `TryCatchFinally` sketch applies as written.
  - **Recommendation:** re-anchor.
- **I-25, section 3.7 (holds/moved).**
  - The with lowering, `TryGetStaticIdentifierVariable`, `CaptureDirectEvalBindings` and the engine hold.
  - MaterializeArgumentsBinding and the K1 special case now read the model through the FF2 map (I-20, I-22).
  - **Recommendation:** re-anchor.
- **I-26, code-map 3.1's drafts are code (changed).**
  - Parse.cs, ModelFacts.cs and EvalContextEncoding.cs exist.
  - `ParseProgram` returns the **bridged** program and the model, not the shared tree (I-03).
  - The csproj's Frontend reference is at L15-21.
  - The constructor still drops the model (L202-207).
  - **Recommendation:** re-anchor. Read "returns tree and SemanticModel" as the bridged tree.
- **I-27, DirectEvalSupport and the reflected overload (changed).**
  - `Validate` is gone; `ParseEvalCode` (L629-650) parses through `FastCompiler.ParseProgram`.
  - `Execute` has three overloads (L105, L115, L127). The compiled call binds the 28-parameter one (VCE L17-19), with
    `callerScopes` and `inheritedContext` before `tailCall`.
  - The scope push is at L199-201, the compile at L246-247 (now passing the records and context), and
    `JSTailCall.Resolve` at L248.
  - **M3 and M5:** the activation, frame and tail-call path 3a relies on is unchanged in behaviour.
  - **Recommendation:** re-anchor.
- **I-28, VCE's direct-eval branch (changed).**
  - L116-121: the private names come from the caller model's entry (`DirectEvalEntryFor`), and the call passes the
    caller's records (L211).
  - The overlay captures 3a relies on (`CaptureDirectEvalBindings`, `...ShadowedBindings`, `CaptureEvalVarEnvNames`) are
    unchanged.
  - **M2 and M3:** none.
  - **Recommendation:** re-anchor.

### Items carried from commit 2

- **I-31, program frame (moved).** FastCompiler L312-313 is now L319-320 and L382 is now L389. **M5:** program scope is
  outside M5's predicate. No consequence.
- **I-32, commit 2's deletions (gone; no 3a anchor rests on them).**
  - Commit 2 deleted these: `SyntaxValidation.cs` (1673 lines), `FastCompiler.EarlyErrors.cs` (139),
    `DirectEvalSupport.Validate` and its checks (now `ParseEvalCode`), `ValidateFunctionEarlyErrors`' call
    (CreateFunction old L251) and the old `CollectParameterNames` walk (old L265).
  - It also deleted the throws at VisitIdentifier old L343-344, VisitMemberExpression old L24-25 and VCE old L411-412,
    and the static FF2 helpers.
  - None is cited by design-3a 3.1-3.7 or code-map-3a, except old VisitIdentifier L343-344 (I-12).
  - **Recommendation:** none.
- **I-33, carried S-3, dead code and readerless helpers [S].**
  - At R1:
    - FastCompiler.cs L149 `var parserOptions = ParserOptions(options);` with `ParserOptions` at L123-129 (S-3).
    - DirectEvalSupport.cs L606-611 `EvalOptions` (S-3).
    - Parse.cs L73-87 `CompileEvalRequestFor`, which has no reader ((xliii)(1)).
    - VCE L764-777 `CaptureDirectEvalPrivateNames`, kept by commit 1 "so that commit 1 deletes nothing commit 3 owns".
      It has the same pattern and is not named in S-3.
  - **M1-M5:** none (no behaviour).
  - **Recommendation:** 3a's design names all four. It deletes those in files 3a declares (FastCompiler.cs, and Parse.cs
    under I-03; `CaptureDirectEvalPrivateNames` in VCE, which 3a declares for M3). The compile check covers these
    deletions. `EvalOptions` is left, with DirectEvalSupport.cs, to a later cleanup.
  - Not taken: 3a takes none (each would stay readerless across another commit), or 3a declares DirectEvalSupport.cs
    for one line.
- **I-34, the RUN compile's goal and 114a's defaults (new reading).**
  - Under the eval flag every compile is parsed with the Eval goal and 114a's empty defaults (FastCompiler L181,
    L192-204). That includes a host `evalScript` and the Function constructors during an eval's run.
  - So the model's top-level fallback in a RUN program is Inherited, as at eval code's top level.
  - **M2 and M4:** design-3a 3.3 and 3.5 item 2 name only "eval code's top level". A holder arrow at a RUN program's
    top level takes the same R-3a-3 path (no compile-time outer).
  - Caller records do not enter `Resolve` (DW L1101-1113: `gaining`/`argumentsGains` only), so 114a's defaults change
    no Dynamic answer [code].
  - No gated input reaches it: no tar file calls `$262.evalScript` in eval text (scan m1-m2 2.3).
  - **Recommendation [S]:** extend R-3a-3's text to RUN programs by name, with no prediction.
  - Not taken: giving RUN compiles their own goal in 3a (that is M4's 114a item, I-35).
- **I-35, 114a's M4 (module body as a RUN compile; Eval goal) [OWNER].**
  - At R1, FastCompiler L202-204 parses a module body compiled while eval code runs with `ParseGoal.Eval`. It is sloppy
    unless the caller was strict, so `with`, legacy octal, `delete x` and duplicate top-level declarations are accepted
    there.
  - 114a: "M4 recorded as a residual for commit 3's design (which takes the parse goal)".
  - 3a's rows (RS2, FF5's arrow part, AB1's `arguments` alias, K14) do not take the parse goal. Placing M4 in a later 3x
    commit reads "commit 3's design" as "a design of the commit-3 series". That is an owner answer read, so it is the
    owner's.
  - **M1-M5:** none (3a's mechanisms do not read the goal beyond I-14/I-34).
  - **Recommendation:** draft for the owner from NEXT_Q Q-155-74. The recommended option is: 3a's design records M4 and
    the SI-4 goal mix by name, with reach (`usage-from-eval.js` only, no gated input), and assigns them to the 3x commit
    whose rows read the compile's goal; 3a makes no goal change.
  - Not taken: 3a takes the module-goal fix in FastCompiler.cs L202-204 (inside a declared file, but outside 3a's rows;
    it needs predictions of its own).
- **I-36, (xliv) SI-4, the code cache's goal mix [S].**
  - `JSCode.cs` L49-58 (unchanged) keys a compile by options, location and text, not by goal. An Eval-goal RUN compile
    can later serve the same text as a Script.
  - **M2 and M4** [inference]: 3a adds no goal-dependent compile-time binding. A holder at a program's or eval code's
    top level has no compile-time outer in both goals (R-3a-3), so 3a does not widen the mix.
  - **Recommendation:** list it beside M4 in 3a's residual section, as a recorded reading ((xliv)(4)), not taken by 3a.
  - Not taken: a cache-key change (outside the compiler folder; owner's).
- **I-37, (xlii) S-4 and (xliv) SI-3, stale text.**
  - **Inside the compiler folder:**
    - `C/ForLoopPreparation.cs:17`: a cref to the deleted `SyntaxValidation`.
    - FastCompiler.cs L174-180: 114a's comment. EA0007 fires one level down, and the default reaches every compile
      made while eval runs (note-2 4).
    - DirectEvalSupport.cs L159-162: "the same list" should read "an equivalent list".
  - **Outside the folder:** `Broiler.JavaScript.Ast/AstVariableDeclaration.cs:20`, `AstMapVisitor.cs:24`,
    `P/Bridge/BridgeTokens.cs:29`, `Broiler.JavaScript.Portable.Compiler/PortableCompiler.cs:18` and
    `Broiler.JavaScript.Integration.Tests/Issue695Tests.cs:33` (all confirmed by `git grep` at R1).
  - **M1-M5:** none.
  - **Recommendation [S]:** 3a rewords FastCompiler.cs L174-180 (a declared file; comment only, note-2 4's wording). It
    leaves ForLoopPreparation.cs:17 and DirectEvalSupport.cs L159-162 to a compiler-folder cleanup with its own declared
    paths.
  - Not taken: declaring ForLoopPreparation.cs and DirectEvalSupport.cs in 3a for comment lines.
  - **[OWNER]** for the five paths outside the compiler folder: any change there is outside the compiler folder, and 3a
    stays in the folder (74a, 77a). Recommended draft: leave them out of 3a. Ask whether a later comment-only cleanup
    may touch them.
- **I-38, program-level `arguments` is a materialised object (new, code).**
  - In a Script's top-level code (not eval, not module, not an arrow), `arguments` falls through to
    `MaterializeArgumentsBinding()` (VisitIdentifier R1 L426; unchanged since 783e5759) on the program's root scope.
  - design-3a 3.3 ("At program scope no compile-time scope declares `arguments`") and 3.5 item 2 (R-3a-3: "the cell has
    no outer") are therefore wrong whenever the program's own top-level code reads `arguments` **before** the holder or
    the arrow is compiled. The arrow's `TryGetStaticIdentifierVariable` (L390-391) can then find that binding.
  - **M2 and M4:** R-3a-3's shape depends on source order. A program-scope holder's cell may get the program's
    arguments object as its outer, and the SloppyDirectEval route at program scope may find an outer binding.
  - **Recommendation [S]:** RB-6a's design reconciliation re-traces 3.3's program-scope paragraph and 3.5 item 2 on
    paper with this site, and states both orders.
  - Not taken: leaving the text (its premise is contradicted by code).
- **I-39, seven commit-2 answers design-3a inferred differ from the recorded ones (new) [OWNER].**
  - [run; read 2026-12-14 from `b1/c2r/d/snippets/*.out.txt` and `ref/d/snippets/*.out.txt`; c2r equals `$REF` for all
    seven].
  - Of the 51 `3a-*` snippets at step d, the observed commit-2 output hash equals design-3a's inferred commit-2 hash
    (`snippets-3a/expected-rows.tsv`) for 44. It differs for 7:

    | Snippet | Inferred commit 2 | Observed commit 2 = reference | Design-3a premise it bears on |
    |---|---|---|---|
    | `3a-10-arrow-at-program` | `function\|undefined` | `function\|object` | 3.3/3.5 item 2, program-level `arguments` (I-38) |
    | `3a-21-arrow-param-eval` | `param\|undefined` | `param\|object` | the same |
    | `3a-38-param-named-arguments` | `number` | `undefined` | 3.2 clause 2 null alias "no holder; the base's" (the base answer is not the parameter) |
    | `3a-41-nonsimple-var-arguments` | `object\|function` | `object\|object` | 3.5 item 4, alias `Var`: "keeps the base's copy-out, whose outer-binding search finds that declaration" |
    | `3a-44-holder-param-eval` | `undefined\|function` | `undefined\|undefined` | 3.5 item 1 ordering control; its own item 3 text says the non-simple arrow's hoisted var stays `undefined` after the block |
    | `3a-48-arrow-param-expr-own-param` | `2:2` | `1:1` | 3.3 "the eval's `var a` then reuses the parameter (`GetImmediateVarEnvNames`)" |
    | `3a-49-function-param-expr-own-param` | `2:2` | `1:1` | the same, the non-arrow base the design "keeps" |

  - **M2, M3, M4:** the code anchors behind these premises hold. design-3a's readings of what that code does are
    contradicted for these shapes. Its 3a predictions for them (5.2, 7.4 and the allow draft) rest on those readings:
    - `3a-38`, `3a-41` and `3a-49` are likely unmoved at 3a at their observed values [inference].
    - `3a-48`'s rule (b) premise falls.
    - `3a-44` stays a move, from a different previous answer.
  - These are readings made after runs were seen.
  - **Recommendation:** draft for the owner from NEXT_Q Q-155-74, on 110a's pattern (failed design predictions met at a
    run). The recommended option is: record the seven as failed paper inferences of design-3a's commit-2 column; a dated
    amendment to design-3a, written and hashed before any 3a check, re-derives their 3a predictions and re-traces the
    disproved premises (I-38 among them); the allow file takes the observed c2r answers as previous answers, as
    allow-prev-3a's header already states ("replaced by commit 2's observed row values ... a difference goes back to
    review").
  - Not taken: keeping design-3a's predictions and letting the development check and step d show the mismatch (101a's
    Q-155-7 path).
