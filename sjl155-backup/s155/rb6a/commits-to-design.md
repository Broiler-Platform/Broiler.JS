# SJL-15.5 B-1 redo, stage RB-6a: commits 1, 1a and 2 read against design-3a (paper only, 2026-12-14)

## 0. What this text is [S]

- **Written 2026-12-14** (stage RB-6a, paper only). It is a reader's record: it walks the redone commits' diffs
  `783e5759..5999dca4` commit by commit (`b5e6096c` commit 1, `153e42e8` commit 1a, `5999dca4` commit 2), file by
  file, and lists every hunk that touches a path in `rb2b/design-3a.md` 3.1 or a mechanism 3a rests on: the typed
  walk and offset map, eval-shadow, rule (b) eval registration, the block-function `arguments` binding and K14, the
  frame-held tail call, and the direct-eval request records. It then lists the items carried to commit 3, each with
  its code anchor at R1, and says whether each falls inside 3a's declared paths and scope (74a, 77a, 103a) or belongs
  to 3b or later. **It decides nothing, admits nothing and asks nothing.** Owner-reserved points are flagged, not
  drafted as questions here.
- **Nothing ran.** There was no build, launch, dotnet, node, v13 script, commit, push or fetch. Git was used read-only
  (`GIT_OPTIONAL_LOCKS=0`: `log`, `diff`, `show`, `grep`, `ls-tree`, `rev-parse`) on `/home/user/js-sjl155`. No file
  under `rb2b/` was edited.
- **Inputs, with sums as read** (sha256, first 8 hex):
  - `common-rules-1118-reconstructed.md` `ebf9555f`: 74a, 76a, 77a, 100a-104a, 113a-116a, rulings (xl)-(xlviii).
  - `rb2b/design-3a.md` `1777c696`, `rb2b/facts-3a.md` `008fcaef`, `rb2b/code-map-3a.md` `b58c84ea`.
  - `rb2b/MANIFEST.sha256` `6c06f1a6`, every entry checked OK. This is the 66-entry state that RB-3 prep records
    (`rb3prep-report.md` L37: "was 0a244a9e with 67").
  - `rb2a/design-2.md` `047d7d8d`, its amendment `design-2-amendment-2026-12-14-113a.md` `9d99fb8f`, note-2 `7a4f5196`,
    note-3 `30331b00`.
- **Facts checked here.** `c1874347` is R1. Its parents run 09a1ed65 (merge), then 5999dca4, 153e42e8, b5e6096c, 783e5759.
  `git diff --name-only 5999dca4 c1874347` lists only `docs/` paths, so outside `docs/` R1's tree equals commit 2's,
  and every R1 line below is also commit 2's. The diff `783e5759..c1874347` has nothing under
  `Broiler.ECMAScript/`, nor in the ExpressionCompiler, BuiltIns, Runtime or LinqExpressions projects. In the engine
  only `JSContext.cs` changed (commit 1, +68/-8).
- **Paths.** `C/` = `Broiler.JS/Broiler.JavaScript.Compiler/` (the compiler folder), `E/` = `Broiler.JS/Broiler.JavaScript.Engine/`,
  `P/` = `Broiler.JS/Broiler.JavaScript.Parser/`, `RT/` = `Broiler.JS/Broiler.JavaScript.Runtime/`, `F/` = the Frontend,
  as `code-map-3a.md` section 0. "base" means `783e5759`. "R1" means `c1874347`, which equals `5999dca4` outside `docs/`.

## 1. The walk, commit by commit

Status words: **holds** (the design's statement and anchor are still true), **moved** (still true at another line),
**changed** (the code under the statement changed, so the design needs a dated amendment), **gone** (removed),
**new** (something the design does not mention). The item ids (CD-, CR-) are section 3's.

### 1.1 Commit 1 `b5e6096c` (18 files)

| File | Hunk (base -> R1) | Reaches | Status / item |
|---|---|---|---|
| `C/FastCompiler.cs` | @@-82: field `directEvalCalls` (R1 L85-90) | the "maps kept, model dropped" pattern; 3a's reference map joins it (3.1 FastCompiler.cs row) | holds (CD-04) |
| `C/FastCompiler.cs` | @@-115: `BridgeRequestFor` deleted (base L118-146; the eval code's `BridgeGoal.Eval` at base L132, which design 3.3 MS-5 cites) | eval code's top level (3.3, R-3a-3) | moved: Eval goal now chosen at R1 L202-203, mapped in `C/Syntax/FastCompiler.Parse.cs` L38-43 (CD-08) |
| `C/FastCompiler.cs` | @@-192: `SharedSyntaxBridge.Parse` replaced by `ParseProgram` and `MapDirectEvalCalls` (R1 L201-205) | **the typed walk's input**: the ctor now receives `(AstProgram, SemanticModel)`, not the shared tree | changed (CD-01) |
| `C/Expressions/FastCompiler.VisitCallExpression.cs` | @@-13: reflected `Execute` overload gains `string[] callerScopes, int inheritedContext` (R1 L16-19) | direct-eval request records | holds; 3a adds no parameter (CD-11) |
| same | @@-112: `DirectEvalEntryFor(identifier)` and `ConstantStrings` replace `CaptureDirectEvalPrivateNames()` (R1 L116-121); +6 lines above `useActivationBinding` | direct-eval records; **rule (b)'s site** shifts base L148 -> R1 L154 | moved (CD-09) |
| same | @@-202: the call passes `callerScopes`, `InheritedContext` (R1 L211) | direct-eval records | holds (CD-11) |
| same | @@-748: `ConstantStrings` added (R1 L752-763); `CaptureDirectEvalPrivateNames` kept unread, "so that commit 1 deletes nothing commit 3 owns" (R1 L764-777) | dead code in a 3a-declared file, row PN1 | new (CR-07) |
| `C/DirectEvalSupport.cs` | old `Execute` signature kept as a forwarding overload (R1 L105-127); `Validate` takes `callerScopes`/`inheritedContext`; `CompileDirectEvalCodeAt(..., callerScopes, inheritedContext)` (R1 L246); `ValidateIndirectEval` passes the empty records | direct-eval records; code-map 4.4's run-time anchors | moved (CD-11) |
| `C/Syntax/FastCompiler.ModelFacts.cs` | **new**: `DirectEvalEntry`, `MapDirectEvalCalls`, `EvalKeyOf`, `CodeSpanOf`, `VisiblePrivateNamesOf`, `DirectEvalEntryFor` | the identifier-offset key (shared node `Span.Offset` vs `AstIdentifier.Start.Span.Offset`), with collision and miss throws | precedent for 3a's key (CD-03); file in 3.1 (CD-05) |
| `C/Syntax/FastCompiler.Parse.cs` | **new**: `ParseProgram` (L32-60, on `SyntaxThread.OnParseThread`; `result.Tree` used and dropped inside the lambda), `EvalRequestFor` (L70-71), `CompileEvalRequestFor` (L79-87) | the typed walk's source and stack (74a "a typed walk from ParseResult.Tree") | new path not in 3.1 (CD-01, CD-02); dead member (CR-05) |
| `C/Syntax/EvalContextEncoding.cs` | **new**: the records' encoding | direct-eval records | no 3a reach |
| `C/Broiler.JavaScript.Compiler.csproj` | Frontend project reference | 3.1's "the project reference to the Frontend is commit 1's" | holds |
| `E/JSContext.cs` | +34 lines at L981-1044 (records held around the compile; `IndirectEvalInheritedContext`); `Evaluate`/`EvaluateIndirectEvalCode`/`CompileForEvaluate` at ~L2741-2792 | engine lines design 3.3, 3.5 and 3.6 cite above L1011 | moved, +34 (CD-14) |
| `Broiler.JS/Broiler.JavaScript.Globals/JSGlobal.cs` | the indirect eval calls `EvaluateIndirectEvalCode` (L147-149) | residual "program-scope walk" (`3a-25`, `3a-27`: an indirect eval while a holder's frame is live) | holds: only the compile's records change, the run path is as at base (CD-14) |
| `P/Bridge/SharedSyntaxBridge.cs`, `P/SharedSyntax/SyntaxRequests.cs` | `SourceText(code.Value, "", code.Offset)` moved from `SharedSyntaxBridge.cs` L167 to `SyntaxRequests.cs` L63, shared by the bridge and `ParseProgram` (Parse.cs L35) | 3.2's key: "one `SourceText` frame" | moved (CD-03) |
| `P/SharedSyntax/SyntaxThread.cs` | **new**: `OnParseThread` (L33-36: the parse runs on a stack of at least `ParseLimits.StackBytes`) | where a recursive walk over the shared tree may run | new (CD-02) |
| `P/Bridge/BridgeRequest.cs`, `BridgeMessages.cs`, `BridgeRegularExpressions.cs`, `P/FastParser.cs`, `P/SharedSyntax/SyntaxMessages.cs`, `SyntaxRegularExpressions.cs` | messages, regexes, the `BuildSemanticModel` flag | none (`BridgeTreeBuilder*.cs`, `BridgeScopes.cs`, `BridgeTokens.cs` unchanged) | no 3a reach |

### 1.2 Commit 1a `153e42e8` (1 file)

`Broiler.JS/Broiler.JavaScript.Compiler.Tests/PropertyStoreCacheTests.cs` L313-325: a test revised to a method (48d).
It touches no 3a path and no 3a mechanism.

### 1.3 Commit 2 `5999dca4` (12 files, +171/-2084)

| File | Hunk (base -> R1) | Reaches | Status / item |
|---|---|---|---|
| `C/Declarations/FastCompiler.CreateFunction.cs` | @@-248: `ValidateFunctionEarlyErrors` deleted (comment at R1 L251-252) | none | shifts later lines by +1 |
| same | @@-261: `ParameterNamesOf(functionDeclaration)` (R1 L265-269) replaces `CollectParameterNames`: **`FunctionFactsOf` is read for every compiled function**, strict and class code included | the per-function map 3a extends; 3.2's "strict code first" reason; risk 1 | changed (CD-06); shifts later lines by +4. Boundary base L327-338 -> R1 L331-342, params L340-380 -> L344-390, eager `arguments` L400-403 -> L403-408, restore L409 -> L413, shadow registration L418-424 -> L422-428, frame-pop try L469-480 -> L473-484 (CD-07, CD-13) |
| same | @@-999/-1017: `CollectScalarParameterNames` loses `static`; `HasSimpleParameterList(functionDeclaration)` (R1 L1006, L1024) | none of 3a's | holds |
| `C/Expressions/FastCompiler.VisitCallExpression.cs` | @@-408: the compiler's SuperCall check deleted (-6 lines, R1 L411-412) | none; the lines after it are back at base numbers (`TryResolveEvalShadow` with-callee L458, `CaptureDirectEvalBindings` L640, `CaptureEvalVarEnvNames` L703) | holds (CD-09) |
| `C/Expressions/FastCompiler.VisitIdentifier.cs` | @@-335: **the class-field `arguments` check deleted inside the `arguments` branch** (base L338-344; R1 L338-339 is a comment) | 3.3's `arguments` route anchor ("after the class-field check (L343-344) and before `TryGetBlockScopedArguments` (L355)") | changed (CD-08); later lines -5 |
| same | @@-486: `MaterializeArgumentsBinding` reads `HasSimpleParameterList(functionScope.Function)` from the model (R1 L487-489) | 3.5 item 1 (the cell is never the root slot); FF3 | moved (CD-08) |
| `C/FastCompiler.cs` | @@-85: field `functionFactsByOffset` of `FunctionParameterFacts` (R1 L91-96) | **the per-function map 3a's holder facts extend** (3.2, 3.1 ModelFacts row) | changed (CD-05) |
| same | @@-164: 114a's defaults (R1 L174-181); the request built inline (R1 L192-201), leaving `CompileEvalRequestFor` unread; `MapFunctionFacts(model)` (R1 L207); `SyntaxValidation.ValidateProgram` deleted (base L206-207) | 3a's insertion point in the ctor; carried M4, SI-3, SI-4, `CompileEvalRequestFor` | holds (CD-04); CR-01, CR-05, CR-08, CR-09 |
| same | @@-421: `IsUseStrictDirectiveLiteral` moved in (R1 L455-459), with the comment "commit 3 reads FunctionFacts.IsStrict in place of HasUseStrictDirective" | the `isStrictFunction` tests that 3a's strict-first guard reads (CreateFunction L250) | new (CR-10) |
| same | @@-665/-750: `HasSimpleParameterList(rootFunction)` / `(currentFunction)` read from the model at **the K14 sites** (R1 L698, L783); +13 lines from base L651 on | 3.5 items 3-4 | changed (CD-12) |
| `C/Statements/FastCompiler.VisitBlock.cs` | @@-81: `HasSimpleParameterList(rootFunction)` (R1 L84) | 3.5 item 1's model (`var arguments` in the body scope with non-simple parameters) | holds; L28-49 unchanged (CD-15) |
| `C/Syntax/FastCompiler.ModelFacts.cs` | @@-221: `FunctionParameterFacts` (R1 L233-244), `MapFunctionFacts` (L254-274: `FunctionNode` and `StaticBlock` only; collision throws), `HasSimpleParameterList` (L278), `ParameterNamesContain` (L280-290), `ParameterNamesOf` (L292), `FunctionFactsOf` (L295-302: key `function.Start.Span.Offset`; a miss throws) | 3a's holder facts, M2, M3, M5's predicate | changed (CD-05); key precedent (CD-03) |
| `C/DirectEvalSupport.cs` | `Validate` -> `ParseEvalCode` (R1 L629-648), which no longer takes `disallowArgumentsDeclaration`, `lexicalBindings` or `parameterBindings`; `DirectEvalEarlyErrorValidator`, `IsRestrictedDeclaration` and its helpers deleted; `EvalOptions` unread (R1 L604-611); `ValidateIndirectEval` passes the empty private-name list (113a, L614-622); the comment at L159-162 reworded | K13 and 3.4's `disallowArgumentsDeclaration` premise; direct-eval records | changed (CD-10); carried S-3 (CR-04) and SI-3 (CR-08) |
| `C/FastCompiler.EarlyErrors.cs`, `C/SyntaxValidation.cs` | deleted | none of 3a's mechanisms; S-4's stale mentions name `SyntaxValidation` | CR-06 |
| `C/Expressions/FastCompiler.VisitMemberExpression.cs`, `C/Statements/FastCompiler.Module.cs`, `Broiler.JS/Broiler.JavaScript.Compiler.Tests/CompilerTests.cs` | super-property check, export guard, two revised tests | none | no 3a reach |

**Declared 3.1 paths that no commit touched:** `C/Expressions/FastCompiler.VisitAssignmentExpression.cs` (blob `f0495154`
at base and R1) and `C/Scope/FastFunctionScope.cs` (`f6b75a8c`). Their 3.3, 3.4 and 3.5 anchors hold. The two new
files, `C/Syntax/SharedTreeWalk.cs` and `C/Syntax/FastCompiler.Resolutions.cs`, are absent at R1, as expected. Also
unchanged at R1: `C/Statements/FastCompiler.VisitProgram.cs`, `VisitWithStatement.cs`, `VisitUnaryExpression.cs`,
`C/ForLoopPreparation.cs` and `C/Declarations/FastCompiler.DeferredBody.cs`.

## 2. Anchor map (design-3a and code-map-3a citations, base -> R1)

| Cited at base | At R1 | Shift and cause |
|---|---|---|
| `C/FastCompiler.cs` L34-40 (`evalShadowBoundary`) | L34-40 | none |
| `C/FastCompiler.cs` L132 (Eval goal), L192-198 (parse), L202 (for-loop pass) | L202-203 (Eval goal; Parse.cs L38-43), L201-207 (parse, two maps), L211 | commit 1's `ParseProgram`; commit 2's map |
| `C/FastCompiler.cs` L312-313 / L343-363 / L382 (program frame, `Register` loop, frame-pop) | L319 / L356-368 / L389 | +7 |
| `C/FastCompiler.cs` L651-726, L682-700, L684-690 (K14), L763-836, L769-774 (K14), L790-799, L815-835, L849-866, L868-896 | L664-739, L695-713, L697-703, L776-849, L782-787, L803-812, L828-848, L862-879, L881-909 | +13 |
| `C/Declarations/FastCompiler.CreateFunction.cs` L18, L111-119 | L18, L112-120 | none |
| CreateFunction L321-323, L327-338, L340-380, L357-364, L389-391, L400-403, L409, L418-424, L469-480 | L325-327, L331-342, L344-390, L361-368, L393-395, L403-408, L413, L422-428, L473-484 | +4 or +5 (commit 2's FF2 hunk) |
| `C/Expressions/FastCompiler.VisitIdentifier.cs` L22-131, L137-245, L263-288 | the same | none |
| VisitIdentifier L336-432 (`arguments` branch), L343-344 (class-field check), L355, L374-377, L381-384, L386-408, L395-396, L404-407, L415-429, L431, L434, L441, L447-454, L463-476, L483-527, L492-494 | L336-427, **gone** (comment L338-339), L350, L369-372, L376-379, L381-403, L390-391, L399-402, L410-424, L426, L429, L436, L442-449, L458-471, L478-522, L487-489 | -5 after base L344 |
| `C/Expressions/FastCompiler.VisitCallExpression.cs` L16-18, L91-205, L148-151 | L16-19, L91-211, L154-155 | +6 (commit 1) |
| VisitCallExpression L458, L640-647, L656-663, L667-686, L703-710 | the same | +6 then -6 (commit 2) |
| `C/Statements/FastCompiler.VisitBlock.cs` L28-49, L58-94 | the same | none |
| `C/DirectEvalSupport.cs` L101-102 (`tailCall` last), L113-257 (`Execute`), L181-183, L194-196, L227-229 | L105-127 (three overloads; `tailCall` last in each), L127-~265, L198-201, L198 and L213-214, L246-248 | commit 1 +17, commit 2 |
| `P/Bridge/SharedSyntaxBridge.cs` L167 (`SourceText`) | `P/SharedSyntax/SyntaxRequests.cs` L63 | commit 1 |
| `E/JSContext.cs` L699-743, L723-729, L942-945 | the same | none (above L981) |
| `E/JSContext.cs` L1112-1137, L1242-1260, L1288-1330, L1325-1327, L1598-1631, L1633-1636, L1639 | L1146-1171, L1276-1294, L1322-1364, L1359-1361, L1632-1665, L1667-1670, L1673 | +34 (commit 1, L981-1044) |
| `E/CallFrames.cs`, `X/Generator/*`, `B/Function/JSFunction.cs`, `RT/EvalShadowVariable.cs`, `L/EvalShadowBuilder.cs`, `F/*` | unchanged | none |

## 3. Items

### 3.1 Commits against design-3a (CD)

- **CD-01 [changed] The typed walk has no tree in hand.**
  - Design: 3.1's file list and 3.2's sketch `MapResolutions(ProgramNode tree, SemanticModel model)`, built in the
    constructor. 74a says "a typed walk from ParseResult.Tree inside the compiler folder".
  - Base: the constructor called `SharedSyntaxBridge.Parse` with the model off.
  - R1: the constructor's parse is `C/Syntax/FastCompiler.Parse.cs` `ParseProgram` (L32-60). `SyntaxParser.Parse`
    runs inside `SyntaxThread.OnParseThread` (L49), `result.Tree` is passed to `BridgeTreeBuilder.Build` there (L56),
    and only `(program, result.Model)` comes back (L58). The constructor deconstructs `(jScript, model)` (FastCompiler.cs L202-204).
  - Consequence: the walk cannot be built from what the constructor holds. 3a has to change `ParseProgram`, in a
    compiler-folder file that design-3a 3.1 cannot list, because it did not exist at `783e5759`.
  - **Recommendation [S]:** a dated amendment adds `C/Syntax/FastCompiler.Parse.cs` to 3.1. `ParseProgram` gains an
    optional resolution step (see CD-02) whose compact maps come back as a third named tuple element.
    `DirectEvalSupport.ParseEvalCode` (L640) reads `.Program` by name, passes nothing and keeps compiling unchanged, so
    `DirectEvalSupport.cs` stays undeclared.
  - *Not taken:* a second parse in the constructor to get the tree. It doubles the parse cost (step c's timing test),
    and the two trees' offsets would have to agree.
  - Owner-reserved: no. The file is inside the compiler folder, and 74a's route is unchanged.
- **CD-02 [new] Where the walk runs (stack).**
  - R1: `P/SharedSyntax/SyntaxThread.cs` L33-36. The library parses, and `BridgeTreeBuilder` recurses, on a stack of
    at least `ParseLimits.StackBytes`. The constructor may run on a smaller compile stack ("whatever size the engine's
    compile stack is configured to", L17-19).
  - Design 3.2: the walk is a recursive `switch` over 83 node types, run in the constructor.
  - Consequence: a recursive walk outside that lambda can overflow on a tree the library accepted.
  - **Recommendation [S]:** run `SharedTreeWalk` inside the `OnParseThread` lambda, for the compile's parse only.
    Return only the compact maps, so no `Scope`, `Resolution` or `SyntaxNode` leaves Parse.cs, which meets H-4 by
    construction. Reading the model inside that lambda is new: `MapDirectEvalCalls` and `MapFunctionFacts` read it after the hop.
  - *Not taken:* an iterative walk with an explicit stack in the constructor. It has no stack dependency, but the tree
    has to leave the lambda.
  - Owner-reserved: no.
- **CD-03 [moved] The offset key's frame.**
  - Design 3.2's "Key" cites `P/Bridge/SharedSyntaxBridge.cs` L167. At R1 the `SourceText` is built at
    `P/SharedSyntax/SyntaxRequests.cs` L63, for the bridge and for `ParseProgram` (Parse.cs L35).
  - The premise holds, with two keyed maps already built on it:
    - commit 1's direct-eval map: shared `Identifier.Span.Offset` at ModelFacts L139-148 against
      `AstIdentifier.Start.Span.Offset` at L219-226;
    - commit 2's per-function map: `facts.Node.Span.Offset` at L268 against `AstFunctionExpression.Start.Span.Offset`
      at L297.
  - Both throw on a collision or a miss. Commits 1, 1a and 2 took their gated steps with those throws live (records
    under `b1/c1r`, `b1/c1a`, `b1/c2r`). [inference: a throw at compile would have moved a row the allow files did not hold.]
  - So code-map H-5 (function-offset keys for async functions and arrows) is shown for every function form in the gated
    inputs. The identifier key is shown for `eval` callees only.
  - **Recommendation [S]:** amend the anchor and cite the two maps as precedent. Risk 1 keeps the check that no Dynamic
    reference reaches the lowering under an offset the map lacks.
  - *Not taken:* a new probe for the key. The two maps' run evidence covers the frame.
  - Owner-reserved: no.
- **CD-04 [holds] Where the reference map goes in the constructor.**
  - Design 3.1, FastCompiler.cs row: "builds the reference map beside commits 1-2's maps, before the model is dropped".
  - R1: `directEvalCalls` at L205 and `functionFactsByOffset` at L207, then the for-loop pass at L211. The deleted
    `SyntaxValidation.ValidateProgram` call (base L206-207) no longer stands between them.
  - **Recommendation [S]:** build the maps at L205-207, before L211, because the for-loop pass synthesises identifiers
    on real tokens (H-1).
  - *Not taken:* after the for-loop pass. The pass needs nothing from the map.
  - Owner-reserved: no.
- **CD-05 [changed] The per-function map's type.**
  - Design 3.2 "Holder facts": commit 2's map "carries, per function and arrow, `DirectEvalInParameters`,
    `DirectEvalInBody`, `DirectEvalOrWithWithin` and `CreatesArguments`". Design 3.1 has a ModelFacts row.
  - R1 has S-1(a)'s compiler-side copy: `internal sealed class FunctionParameterFacts(bool, string[])`, ModelFacts
    L233-244. It is filled once in `MapFunctionFacts` (L254-274), over `FunctionNode` and `StaticBlock` only, and read
    through `FunctionFactsOf` (L295-302). The field is FastCompiler.cs L91-96, and the map is built at L207.
  - Consequences:
    - 3a's fields have to be copied into that immutable object when it is built.
    - `EnvironmentOf` accepts `StaticBlock` (F/SemanticModel.cs L539-560).
    - `CreatesArguments` needs 59b's alias walk, so the holder set must exist before `MapFunctionFacts` runs.
    - The type's name ("Parameter" facts) no longer says what it holds.
  - **Recommendation [S]:** one map. Extend the class, renaming it or documenting that it also holds the FF5/RS2
    facts, and compute the holder set in the walk (CD-02) before `MapFunctionFacts`, which takes it as an argument.
    That keeps one key and one miss-throw.
  - *Not taken:* a second map for 3a's facts, keyed the same way. That gives two maps to keep in agreement and a
    second miss path.
  - Owner-reserved: no.
- **CD-06 [changed] The "strict code first" reason.**
  - Design 3.2: every 3a read of `FunctionFactsOf` tests `!isStrictFunction` first, "so the per-function map, whose
    miss throws, is not read for class code ..., module code or a strict function". Risk 1 adds the map's key coverage
    for every `CreateFunction` caller.
  - R1: CreateFunction L268 reads `ParameterNamesOf`, and so `FunctionFactsOf`, for every compiled function, strict and
    class code included. The map holds `StaticBlock`. Commit 2's steps ran with it.
  - Consequence: the stated reason no longer holds. Risk 1's coverage part has run evidence (CD-03). The strict-first
    tests are still needed, because 3a's M2-M5 are sloppy-only.
  - **Recommendation [S]:** keep the tests and restate the reason as semantic. Read risk 1 as discharged for map
    coverage at commit 2's inputs.
  - *Not taken:* dropping the tests. M2-M5 would then reach strict code.
  - Owner-reserved: no.
- **CD-07 [moved] Eval-shadow (M2).**
  - The boundary moved from CreateFunction base L327-338 to R1 L331-342. The test at L338 is the base's detectors,
    `!isStrictFunction && (ParametersContainDirectEval || BodyContainsDirectEval)`.
  - These are unchanged: `TryResolveEvalShadow` (VisitIdentifier L22-131), the detectors (L137-245),
    VisitAssignmentExpression's callers, VisitCallExpression L458, `FastFunctionScope.CreateEvalShadow` and
    `RT/EvalShadowVariable.cs`.
  - The `VisitIdentifier` caller moved from L434 to L429. The eager materialisation (FF3) moved from L400-403 to
    L403-408.
  - Consequence: 3.3's sketch applies at the new lines.
  - **Recommendation [S]:** amend the anchors. *Not taken:* none.
  - Owner-reserved: no.
- **CD-08 [changed] The `arguments` branch (3.3 route, 3.5 item 5).**
  - The design anchors 3a's route "after the class-field check (L343-344) and before `TryGetBlockScopedArguments` (L355)".
  - Commit 2 deleted the check. R1 L338-339 is a comment, `TryGetBlockScopedArguments` is at L350, and the rest of the
    branch is at section 2's lines. The eval code's top level is now Parse.cs's `ParseGoal.Eval` (FastCompiler.cs L202-203).
  - Consequence: the route goes after L339 and before L350. `arguments` in a class field initialiser is now the
    library's refusal at the parse, so no such reference reaches the branch and the route needs no field-initialiser case.
  - **Recommendation [S]:** amend the anchors and say so. *Not taken:* none.
  - Owner-reserved: no.
- **CD-09 [moved] Rule (b)'s site (M3).**
  - Design 3.4's sketch replaces `var useActivationBinding = scope.Top.Function?.IsArrowFunction == true &&
    parameterInitializerDepth > 0;`. At R1 it is VisitCallExpression L154, with `activationOwner` at L155 and the same text.
  - Unchanged: `CaptureEvalVarEnvNames` (L703), `GetImmediateVarEnvNames` (FastFunctionScope L789-815) and
    `parameterInitializerDepth` (CreateFunction L18, L361-368).
  - **Recommendation [S]:** amend the anchors. *Not taken:* none.
  - Owner-reserved: no.
- **CD-10 [changed] K13 and the `disallowArgumentsDeclaration` premise (3.4's last paragraph).**
  - Design: "`disallowArgumentsDeclaration` stays false for arrows (an arrow's eval may declare `arguments`)".
  - Base: the flag fed `Validate`'s `IsRestrictedDeclaration` (DirectEvalSupport L742-767).
  - R1: commit 2 deleted that check. `ParseEvalCode` (L629-648) takes neither the flag nor `parameterBindings`. What
    eval code may declare is the library's EA0007, over `DirectEvalEntry.CallerScopes`. The three lexical
    `arguments` forms are accepted from commit 2 on (115a).
  - The flag is now read only for the copy-back snapshot (Execute L194, L215-217) and for activation (L198, L213-214;
    VisitCallExpression L155).
  - Consequence: rule (b) changes activation only and none of the request records (CD-11), so no early-error answer
    moves through rule (b) [inference].
  - **Recommendation [S]:** amend 3.4 to give this reason.
  - *Not taken:* leaving the stale reason in place.
  - Owner-reserved: no.
- **CD-11 [moved] The direct-eval request records.**
  - Commit 1 added `DirectEvalEntry` (ModelFacts L18-26, L68-136), `EvalKeyOf` and `DirectEvalEntryFor`, the
    record-taking `Execute` overload (DirectEvalSupport L127), and `CompileDirectEvalCodeAt(depth, strict, callerScopes,
    inheritedContext)` (L246, E/JSContext L1012-1043).
  - 3a reads none of them and adds no field. Code-map 4.4's run-time anchors moved:
    - `PushDirectEvalScope`: L181-183 to L199-201;
    - the activation: L194-196 to L198 and L213-214;
    - the compile: L227-228 to L246-247;
    - `JSTailCall.Resolve` of the eval body: L229 to L248.
  - Every 3a direct eval goes through `DirectEvalEntryFor`, whose miss throws.
  - **Recommendation [S]:** amend the anchors and state that 3a leaves the records unchanged.
  - *Not taken:* none.
  - Owner-reserved: no.
- **CD-12 [changed] K14 sites (3.5 items 3-4).**
  - The non-simple arrow binding moved from FastCompiler.cs base L684-690 to R1 L697-703. The copy-out skip moved from
    L769-774 to L782-787. Both now read `HasSimpleParameterList` from the model.
  - The `arguments` copy-out moved from L790-799 to L803-812. Its parameter test `ParameterNamesContain` now reads
    FF2's model list (ModelFacts L280-290) and has no other reader.
  - Consequence: 3.5 item 4's "as the base's `ParameterNamesContain` did" now names a model read. If 53b's
    alias test replaces L803-805 (a null alias skips), `ParameterNamesContain` loses its only reader.
  - **Recommendation [S]:** amend the anchors. 3a deletes `ParameterNamesContain` if its only reader goes. The member
    is in a declared file and unread, so the deletion changes nothing.
  - *Not taken:* keeping it unread. That adds to S-3's kind.
  - Owner-reserved: no.
- **CD-13 [holds] The frame-held tail call (M5; 77a, 103a).**
  - The frame-pop try moved from CreateFunction base L469-480 to R1 L473-484, with the same text: generator and async
    bodies without it at L478-479, and `TryFinally(bodyExpression, Pop(...))` at L482-484. The frame push moved to
    L325-327.
  - The whole engine path is unchanged at R1: `E/CallFrames.cs`, `X/Generator/ILCodeGenerator.*`,
    `B/Function/JSFunction.cs`, `RT/DictionaryCodeCache.cs` and the script host.
  - 77a's "one CMP file" and 103a's "stays in the compiler folder with the tail-call hold" stand as designed.
  - **Recommendation [S]:** amend the anchors only. *Not taken:* none.
  - Owner-reserved: no.
- **CD-14 [moved] Engine anchors (`E/JSContext.cs`).**
  - Commit 1 added 34 lines at L981-1044. Every design or code-map anchor above L1011 holds:
    `TryResolveDirectEvalBinding` L699-743 and its look-through at L723-729.
  - Every anchor below moves by +34. For example: `ResolveIdentifier` L1598-1631 to L1632-1665;
    `TryResolveDirectEvalBinding` in `ResolveIdentifierWithoutWithScopes` L1633-1636 to L1667-1670; the overlay's
    `Value` read L1639 to L1673; `SetDirectEvalVarBinding` L1242-1260 to L1276-1294; `GetOrCreateDirectEvalLocalBinding`
    L1288-1330 to L1322-1364.
  - The indirect eval (JSGlobal.cs L147-149) compiles through `EvaluateIndirectEvalCode` with empty records. Its run
    path is the base's, so the "program-scope walk" residuals (`3a-25`, `3a-27`) keep their mechanism [inference].
  - **Recommendation [S]:** amend the anchors. *Not taken:* none.
  - Owner-reserved: no.
- **CD-15 [holds] Block bindings and scopes.**
  - `VisitBlock` L28-49 (the pending Annex B names) is unchanged. L84 now reads the model's `HasSimpleParameterList`.
  - `FastFunctionScope.cs` (`CreateEvalShadow` L1037-1066, `GetVisibleVariables`, `GetImmediateVarEnvNames`) and
    `VisitAssignmentExpression.cs` are byte-equal to base. `BridgeScopes.cs` L27-33 and L205 are unchanged.
  - The Frontend is unchanged, so 74a's premise and every `F/` anchor hold.
  - **Recommendation [S]:** none. *Not taken:* none.
  - Owner-reserved: no.

### 3.2 Items carried to commit 3 (CR), with R1 anchors and 3a's reach

"Inside 3a" has two parts. **Paths**: design-3a 3.1 as amended by CD-01. **Scope**: 74a's route (typed walk, offset
map, eval-shadow, block-function `arguments` lowering, no Frontend change), 77a and 103a (compiler folder, tail-call
hold, no engine fix), and the rows of 3a in design-3a section 2.

- **CR-01, 114a's M4: a module body compiled as a RUN compile.** Path inside 3a; scope outside.
  - R1: FastCompiler.cs L192-204 chooses `ParseGoal.Eval` whenever `isDirectEvalCompilation && context != null`, ahead
    of `options.IsModule`, and the strict flag is `DirectEvalCodeIsStrict`. L214-216 still treat the lowering as strict
    (`isModuleCompilation`).
  - Base: the deleted `SyntaxValidation.ValidateProgram(..., inheritStrictMode: isModuleCompilation || forcedStrict, ...)`
    (FastCompiler.cs L206-207; 153e42e8 L189-190) with `ValidateModuleDeclaredNames` (SyntaxValidation.cs L45-46,
    L122-160) refused `with`, legacy octal, `delete x` and duplicate top-level names there.
  - Reach: `test/language/expressions/dynamic-import/usage-from-eval.js` alone; no gated input (amendment 3.3).
  - 3a takes no parse goal, so this belongs to the 3x commit that takes the parse goal (3b or later).
  - **Recommendation [S]:** 3a's dated amendment records M4 by name, with these anchors, as "carried, not taken by
    3a". That keeps 114a's "a residual for commit 3's design (which takes the parse goal)".
  - *Not taken:* fixing it in 3a (the Module goal before the eval context at L202-204). That changes parse outcomes
    outside 3a's rows and needs allow rows 3a's design does not predict.
  - Owner-reserved: no, as recommended. A reading that leaves M4 out of every commit-3 design, or fixes it outside
    the compiler folder, would be the owner's (114a).
- **CR-02, (xlii) S-3: `ParserOptions` and `parserOptions`.** Path inside 3a; scope outside (no row).
  - R1: FastCompiler.cs L119-129 (`ParserOptions`), L116-117 (`ScriptWithTopLevelAwait`, `ModuleWithoutTopLevelAwait`),
    L149 (`var parserOptions = ParserOptions(options);`, unread since 5999dca4 deleted its only reader, the
    `ValidateProgram` call).
  - **Recommendation [S]:** 3a deletes them, because FastCompiler.cs is declared and S-3 hands them to "commit 3's
    design". The deletion changes no behaviour, and 3a's compile check reads the warnings.
  - *Not taken:* a later cleanup commit, which keeps 3a's diff to its rows.
  - Owner-reserved: no.
- **CR-03, (xliii)(1) and S-3: `CompileEvalRequestFor` without a reader.** Path inside 3a once CD-01 declares
  Parse.cs; scope outside (no row).
  - R1: `C/Syntax/FastCompiler.Parse.cs` L73-87. Its body was inlined at FastCompiler.cs L192-201 with the 114a `??` defaults.
  - **Recommendation [S]:** 3a deletes it if CD-01 declares Parse.cs.
  - *Not taken:* leaving it for a cleanup. That is the only choice if Parse.cs stays undeclared.
  - Owner-reserved: no.
- **CR-04, (xlii) S-3: `EvalOptions`.** Path outside 3a (`C/DirectEvalSupport.cs` is not declared, CD-01); scope outside.
  - R1: DirectEvalSupport.cs L604-611. The comment there says it has no reader since commit 2, "left for commit 3".
  - It goes to 3b or a later cleanup.
  - **Recommendation [S]:** record it in 3a's carried list.
  - *Not taken:* declaring DirectEvalSupport.cs in 3a for one dead line.
  - Owner-reserved: no.
- **CR-05, (xlii) S-4: the stale mention inside the compiler folder.** Path outside 3a; scope outside.
  - R1: `C/ForLoopPreparation.cs` L17 (`<see cref="SyntaxValidation"/>`, a type deleted by 5999dca4).
  - It goes to a later cleanup, or to a 3x commit that declares the file.
  - **Recommendation [S]:** leave it out of 3a.
  - *Not taken:* declaring ForLoopPreparation.cs in 3a for a comment.
  - Owner-reserved: no.
- **CR-06, (xlii) S-4: the stale mentions outside the compiler folder.** Path outside 3a and outside the compiler
  folder; scope outside.
  - R1: `Broiler.JS/Broiler.JavaScript.Ast/AstVariableDeclaration.cs` L20, `Broiler.JS/Broiler.JavaScript.Ast/AstMapVisitor.cs` L24,
    `P/Bridge/BridgeTokens.cs` L29, `Broiler.JS/Broiler.JavaScript.Portable.Compiler/PortableCompiler.cs` L18 and
    `Broiler.JS/Broiler.JavaScript.Integration.Tests/Issue695Tests.cs` L33. `Broiler.JS/CHANGELOG.md` L1137 is a
    historical entry, not stale.
  - **Recommendation:** none in 3a (77a: "no change outside the compiler folder now"). Hold them for a later cleanup
    that the owner allows.
  - *Not taken:* a comment-only edit in 3a.
  - **Owner-reserved: yes.** Any edit is a fix outside the compiler folder.
- **CR-07 [new]: `CaptureDirectEvalPrivateNames`, unread since commit 1.** Path partly inside 3a; scope outside (row PN1).
  - R1: VisitCallExpression.cs L764-777, with the comment "kept ... so that commit 1 deletes nothing commit 3 owns". It is
    the only reader of `scope.Top.DirectEvalPrivateNames`, which is still threaded through FastFunctionScope.cs L427,
    L567 and L646, CreateFunction L120 and `C/Declarations/FastCompiler.CreateClass.cs` L393. CreateClass.cs is not in
    3a's paths.
  - It belongs to the 3x commit that takes PN1's compiler side, or to S-3's cleanup.
  - **Recommendation [S]:** record it in 3a's carried list; 3a leaves it.
  - *Not taken:* deleting the chain in 3a. That would declare CreateClass.cs for a row 3a does not carry.
  - Owner-reserved: no.
- **CR-08, (xliv) SI-3: 114a's comment, the `DirectEvalSupport` wording and commit 2's message.** Split by path; scope outside.
  - (a) FastCompiler.cs L174-180, 114a's comment: "the library refuses there ... a var a caller's record binds
    (EA0007)" and "every compile that code starts as it runs". Path inside 3a. Note-2 section 4 gives the exact wording.
  - (b) DirectEvalSupport.cs L159-162, "so the same list is the model's answer". The lists are equivalent, not the same.
    The text predates commit 2 (153e42e8 L159-161). Path outside 3a.
  - (c) Commit 2's message, paragraph 3. It is in a commit already made and cannot change.
  - **Recommendation [S]:** 3a rewords (a) in a declared file, as text only, in note-2 section 4's words. (b) goes to 3b
    or a later cleanup. (c) is recorded only.
  - *Not taken:* leaving (a) for a later cleanup as well.
  - Owner-reserved: no. The behaviour 114a fixes is untouched.
- **CR-09, (xliv) SI-4: the code cache's goal mix.** Path outside 3a and outside the compiler folder; scope outside.
  - R1: `RT/JSCode.cs` L49-58 (`Key` = options, location, args, code; no goal) and FastCompiler.cs L202-204 (the Eval
    goal for RUN compiles). A host `context.Eval` uses the context's cache (E/JSContext `CompileForEvaluate`, ~L2785-2792).
  - Ruling (xliv)(4) makes it a recorded reading only, carried to commit 3's design list beside M4. No gated input
    reaches it (scan m1-m2 3.4).
  - It goes to 3b or later, with M4.
  - **Recommendation [S]:** 3a's carried list names it beside CR-01.
  - *Not taken:* a 3a change. The key is outside the compiler folder.
  - Owner-reserved: no as a reading. **A fix at `RT/JSCode.cs` would be owner-reserved** (outside the compiler folder).
- **CR-10 [new]: FF1's forward reference.** Path inside 3a; scope outside (FF1 is not 3a's row).
  - R1: FastCompiler.cs L455-456, "commit 3 reads FunctionFacts.IsStrict in place of HasUseStrictDirective".
    CreateFunction L250 (`isStrictFunction`) is what 3a's strict-first tests read (CD-06).
  - It belongs to the 3x commit that takes FF1.
  - **Recommendation [S]:** 3a keeps `HasUseStrictDirective` and records the forward reference as FF1's.
  - *Not taken:* 3a reading `FunctionFacts.IsStrict` for its own tests. That mixes in FF1.
  - Owner-reserved: no.

## 4. Owner-reserved points found

- **CR-06**: an edit to the five stale `SyntaxValidation` mentions outside the compiler folder, in any commit, is a fix
  outside the compiler folder. The recommendation is to leave them out of 3a.
- **CR-09** (conditional): only if the session proposes a fix at `RT/JSCode.cs`. As a recorded reading it is not the
  owner's.
- **CR-01** (conditional): only if a reading would leave M4 out of every commit-3 design, or fix it outside the
  compiler folder (114a read differently).

No reading here was made after a run was seen. No rule, frozen file, or what a step compares is changed.

## 5. What this text does not do

It does not re-derive 3a's predictions or allow file against `b1/c2r`. It does not check v13's key forms ((xlv)),
write the dated amendment, or edit `rb2b/`. "3b or later" is read only against RB-2c's `rb2c/design-3b.md`, which
predates commits 1 to 2. Its 3.1 declares `C/DirectEvalSupport.cs`, so CR-04 and CR-08 (b) could ride with 3b, and it
names no parse goal, so CR-01 and CR-09 go to a later 3x commit unless 3b's own reconciliation takes them. Its
`MapNameReferences(ProgramNode tree, ...)` sketch rests on the same tree as 3a's walk, so CD-01 and CD-02 reach 3b too.
