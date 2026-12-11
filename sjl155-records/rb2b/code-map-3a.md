# SJL-15.5 B-1 redo, stage RB-2b: code map for commit 3a at Broiler.JS 783e5759

## 0. Provenance and label [S]

Written on 2026-12-11 (stage RB-2b of the B-1 redo, under answers 87a to 99a), paper only, **after the lost B-1 runs
were seen**. It is a new text. It re-derives from the surviving records and from the code at A-2's base which code the
lost commit 3a (c3a2, c3a3, c3a4, committed at B-1 as `efc1ecee`) had to touch, and the engine path its patch 03 acted
on. It is **not** the lost design of 3a (`design-3a-74a.md`, fix plan A1/A2'/A3, `fix-plan-03.md`, patch 03 `2faa974b`
are known by name only) and nothing below claims to reproduce one. Where a record says what 3a did, the record is cited.
Every other statement about 3a is marked [inference]. This map is input to the RB-2b design of 3a. It decides nothing,
admits nothing and changes no rule.

**How it was made.** Read-only `git show` / `git grep` at Broiler.JS `783e5759` (and `18345e2b` for the merged records),
read-only `git show` at Broiler.VM `731c0afc`, `python3 -I` over a copy of the Frontend's `PublicAPI.txt`, and node
v22.23.5 over three small scripts, all under `work/` (section 9). Nothing was built, no test or gated step ran, no
repository was edited.

**Base.** `git diff --stat 783e5759 18345e2b -- . ':!docs'` is empty [checked 2026-12-11], so every code line cited at
`783e5759` is also the line at `18345e2b`. The redone 3a builds on the redone commits 1 to 2 as
`s155/rb2a/design-1-1c.md` and `design-2.md` draft them (section 3.1); none of those exists in code, so the lines here
are the base's, and the base's lines that commits 1 to 2 change are flagged.

**Paths.** `C/` = `Broiler.JS/Broiler.JavaScript.Compiler/` (the compiler folder, CMP). `E/` =
`Broiler.JS/Broiler.JavaScript.Engine/`. `P/` = `Broiler.JS/Broiler.JavaScript.Parser/`. `F/` =
`Broiler.ECMAScript/Broiler.ECMAScript.Frontend/`. `X/` = `Broiler.JS/Broiler.JavaScript.ExpressionCompiler/`. `L/` =
`Broiler.JS/Broiler.JavaScript.LinqExpressions/LinqExpressions/`. `B/` = `Broiler.JS/Broiler.JavaScript.BuiltIns/`.
`RT/` = `Broiler.JS/Broiler.JavaScript.Runtime/`. `EV/` = `docs/evidence/sjl-15-001/` (Broiler.JS). `COR` =
`EV/cutover/predeclared/a0/corr/correspondence.tsv`. `PDL` = `EV/cutover/predeclared/a0/list/predeclared.md`. `CR` =
`s155/../common-rules-1118-reconstructed.md`. `TX` = `rebuild/src/transcript-extract.txt`. `RR` =
`rebuild/out/recovered/b1c2r-run-report.md`. `SR` = `rebuild/out/recovered/b1c2s-report.lines-27-500.partial.md`.

**Tags.** `[code]` read at 783e5759. `[MERGED <file> L..]` a merged record at 18345e2b (Broiler.JS) or 731c0afc
(Broiler.VM). `[VERBATIM CR/TX/RR L..]` surviving words. `[LOST]` no surviving text. `[inference]` this map's reading.
`[node]` a node v22 answer (section 7).

## 1. What 3a carries, by record

| Record | What it says of 3a |
|---|---|
| 74a [VERBATIM CR L112] | Row **RS2**. Route (a1): "3a gets a typed walk from ParseResult.Tree inside the compiler folder plus the offset map (throwing on collision); Resolve's Dynamic/SloppyDirectEval answer selects dev8's eval-shadow lowering; a new lowering for the block-function `arguments` binding. No Frontend change, no v11 mk-tree, no publication." Premise: `Resolve(Identifier)` answers "arrow `arguments` under its own sloppy direct eval Dynamic/SloppyDirectEval, block function named `arguments` Dynamic/BlockFunction, every other block-function alias Static", and "typed shared-tree nodes expose their children publicly". |
| y04-trace workflow [VERBATIM TX L1023] | "commit 3a ... RS2 'arguments' bindings for block functions named arguments, arrow eval shadows, rule (b) eval registration, with lowering". Patches 01 and 02 were in c3a2's source; c3a2's source had 16 CMP files. The trace angles name "rule (b) registrations, eval shadows, the outer arrow's RS2 binding and its outer kind, h's created binding, what g's direct-eval overlay contains, GetVisibleVariables/GetWithFallbackVariables/GetImmediateVarEnvNames, Register calls, frame keys" and "JSContext eval scope setup (DirectEvalScope, globalVars Put, Shadowed entries), TryResolveDirectEvalBinding and the CallFrames lexical-visibility test" [TX L1037-1038]. |
| 76a, 77a [VERBATIM CR L155, L164] | y04's cause: "a script-host tail call pops the RS2 holder's frame before the callee runs; patch 03 2faa974b, one CMP file, resolves the tail call inside the frame-pop try for holders with a direct eval or with within". Away shapes: "RS2 escape c3a3-10/11 (predates patch 03; an in-CMP option exists that reverses part of patch 01's skip), program-scope walk c3a3-13 (predates) and c3a3-12 (made by patch 03; engine fix only), X3-K tail form c3a3-07 (made by patch 03)". Engine fixes written down, none made. |
| Rules L402, L410, L428 [VERBATIM CR L127, L133, L182] | Residuals R-3 (e), X3-K, X3-N (snippets c3a2-16 to c3a2-18), F9-R (retired at 76a); "X3-K both forms, program-scope walk, R-3 (e), X3-N) and X4 stay residuals for 3b or later engine work under 77a". |
| 59b [MERGED Broiler.JS `EV/README.md` L1391-1393] | "SJL-15.5 commit 3a": row **AB1**'s alias variable scope by "the draft's own walk over the model's public scopes (kind, parent; scope-kind filter)", kept and recorded as a composition of public answers. |
| 53b [MERGED Broiler.JS `EV/decision-rule-revised-2026-12-06.md` L51] | "commit 3's draft": the alias skip for a block function named `arguments` tests `alias.Kind == BindingKind.Arguments` (or identity with the model's Arguments binding), not the name and node kind. |
| Review item 2-4, revised 2026-12-07T13:24Z [MERGED Broiler.VM `EV/w2/stages/w2-6-w2-7/session-in-lock-2026-12-07.txt` L393, the revise command's new text] | "3a's draft adds a second map keyed the same way, `namedEvaluationNameByOffset`, filled with `TryAdd` ..., and `NamedEvaluationNameOf` ... looks a name up by the `AstFunctionExpression`'s first token's offset, while both maps are filled by the shared tree node's `Span.Offset`". Proposed fix: throw on collision; "check that the two offset keys agree for every function form, async functions (`async` as the first token) and arrows (a parenthesised or bare parameter) above all, by a probe at B-1's step d". So the 2026-12-07 draft of 3a read **NE1** too. |
| R2 [VERBATIM RR L52] | "R2's README gives the rest of RS2, RS1 and RS3 to commit 3b, and names F5 and X4"; 3b's rows are "RS1's `GetVariable` half, the rest of RS2, and RS3" [RR L108]. |
| B-1c2s judge on R2's code [VERBATIM SR L17-18; TX L1266] | At R2 (over 3a), `TryGetStaticIdentifierVariable` still used `scope.Top.GetVariable(name, true)` (the scope walk), and `JSContext.ResolveIdentifierWithoutWithScopes` checked `TryResolveDirectEvalBinding`, then `globalVars`, then the property. So 3a did not move RS1's `GetVariable` read. |

`COR` field 5 rows given to commit 3 that 3a's records reach [MERGED `COR` L12-22]: RS2 "3 (Resolution Dynamic(reason),
DynamicScopes)"; RS1 "3 (Resolve(Identifier/BindingIdentifier) replaces GetVariable/TryResolveBinding), 4-9 (storage
stays the lowering's)"; AB1 "3 (AnnexBAlias, BindingKind.BlockFunctionAlias, Declaration.IsIfClauseFunction replace the
AnnexBFunctionNames reads)"; FF3 (EnvironmentFacts.Arguments/ArgumentsNeeded/ArgumentsMapped); FF5
(EnvironmentFacts.DirectEvalInParameters/DirectEvalInBody, Resolution Dynamic, per function and arrow); SC2 (with, eval
kinds); NE1 (NamedEvaluationName/Key). RS4 is "none". Flagged items the 3a code reaches [MERGED `PDL` L177-190]: **K14**
(the block-function `arguments` family q01, q02, q04; x02, x05-x08, y03, **y04**, y06; z01-z14; "no row; expected no
move"), K5 (`(eval)(...)` as a direct call), K13 (eval-time `DirectEvalSupport` checks), K1 (AB1's arrow parameter forms).

**Which rows the redone 3a carries is the design's** [inference]: the records show RS2 (74a) as its family, AB1's walk
(59b) and NE1's map (2-4) in a 2026-12-07 draft, and R2 handing "the rest of RS2", RS1's `GetVariable` half and RS3 to
3b. Whether the committed 3a (`efc1ecee`) still read AB1 and NE1 is [LOST].

## 2. The Frontend API 3a reads (at 783e5759, published model; no Frontend change under 74a)

### 2.1 Parse result and tree [code, `F/PublicAPI.txt`]

- `SyntaxParser.Parse(ParseRequest)` (PublicAPI L756) returns `ParseResult` with `Tree` (`ProgramNode`), `Model`
  (`SemanticModel`, built when `ParseRequest.BuildSemanticModel`, `F/ParseRequest.cs` L236), `Declarations`,
  `Diagnostics`, `Tokens`, `Outcome` (PublicAPI L529-535).
- `SyntaxNode` exposes only `Kind` and `Span` publicly (`F/SyntaxTree.cs` L300-312; PublicAPI L753-754); its child list
  is `internal abstract void AddChildren(List<SyntaxNode>)` (`F/SyntaxTree.cs` L328), not public. There is **no public
  visitor or walker**. 83 public sealed node classes derive from `SyntaxNode`/`Expression`/`Statement`/`Pattern`, and
  `SyntaxKind` has 83 members [`python3 -I` over `work/PublicAPI-783e5759.txt`]. So 74a's "typed walk" is a switch over
  the 83 node types reading their public child properties (e.g. `FunctionNode.Body`/`ExpressionBody`/`Parameters`,
  PublicAPI L360-368; `CallExpression.Callee`/`Arguments` L254-255; `WithStatement.Object`/`Body` L902-904;
  `PropertyDefinition.Key`/`Value` F/SyntaxTree.Expressions.cs L464-497). A missed node type silently skips a subtree
  [inference]: the walk needs an exhaustiveness check against `SyntaxKind`.
- `PropertyDefinition` shorthand: `Key` is an `IdentifierName`, `Value` is the shorthand's `Identifier`, both at the same
  offset; `AddChildren` lists only `Value` for a shorthand (`F/SyntaxTree.Expressions.cs` L489-497). `PatternProperty`
  has `IsShorthand`, `Key`, `Value` (PublicAPI L553-556).
- `SourceSpan.Offset` (PublicAPI L628) is absolute in `SourceText`; the bridge builds `SourceText(code.Value, "",
  code.Offset)` (`P/Bridge/SharedSyntaxBridge.cs` L167), so the shared tree's offsets and the bridged tokens' offsets are
  in one frame.

### 2.2 Resolution [code, `F/SemanticModel.cs`]

- `Resolve(Identifier)` L502-508 and `Resolve(BindingIdentifier)` L531-537: a dictionary lookup (`resolutionOf`),
  computed when the model is built; a node not in the model's tree throws `ArgumentException`.
- `Resolution` (class L1306-1368): `Kind` (L1322), `Scope` (L1326, Static only), `Declaration` (L1347), `DynamicScopes`
  (L1359, innermost first), `Reason` (L1363, the innermost entry's), `Fallback` (L1367, never dynamic).
- `ResolutionKind` L1101-1136: `Static=0`, `Dynamic=1` ("a `with` statement's object, a sloppy direct `eval`'s `var`, or
  the `arguments` binding a block function's evaluation creates", L1107-1115), `Global=2`, `Inherited=3` (eval code).
- `DynamicReason` L1149-1168: `With=0`, `SloppyDirectEval=1`, `BlockFunction=2` ("A block function named `arguments`
  whose evaluation sets the running VariableEnvironment's `arguments` binding where that environment holds none, an
  arrow's or a function's with parameter expressions, so that its SetMutableBinding creates the binding", L1160-1166).
  "a scope that may gain both ways has SloppyDirectEval, the wider gain" (L1141-1144).
- The lookup and the entries (remarks L1178-1235): a `With` scope is a dynamic entry; a scope a sloppy direct eval may
  add to is one; for `arguments` alone a `Function` or `Parameters` scope whose environment a block function may give an
  `arguments` binding is one, reason `BlockFunction` (L1187-1188, L1227-1232); a `Parameters` entry stands for the
  calleeEnv where `EnvironmentOf(entry.Node).DirectEvalInParameters` is true, else for the parameters' environment
  (L1223-1227). A sloppy function's `Function` scope binds its Annex B aliases (`BindingKind.BlockFunctionAlias`) "but not
  an `arguments` alias whose binding the evaluation creates, which is a dynamic entry instead, and not a Script's alias,
  whose references stay Global" (L1196-1202). These are exactly 74a's three answers.
- `EnvironmentOf(node)` L552-560 → `EnvironmentFacts` (L1404-1495): `Arguments` (L1436; null for an arrow), `ArgumentsNeeded`
  (L1448), `ArgumentsMapped` (L1454), `DirectEvalInParameters` (L1458), `DirectEvalInBody` (L1462), `ContainsWith`
  (L1466), **`DirectEvalOrWithWithin`** (L1480: "a direct-eval candidate of any strictness, or a `with` statement, stands
  in this node's own code or in the code of any function, arrow, ... nested in it"; transitive).
- Also read by 3a's neighbours: `AnnexBAlias(Declaration)` L653 (AB1, 59b), `ScopeOf` L299, `ParentOf` L321,
  `FactsOf` L364, `Functions` L275, `Scopes` L266, `DirectEvalCalls` L668, `NamedEvaluationName/Key` (PublicAPI L167-168,
  NE1). `BindingKind.Arguments=13`, `BlockFunctionAlias=14` (PublicAPI L5, L7).

## 3. The typed walk and the offset map (74a's route)

### 3.1 What commits 1 to 2 give 3a (drafts, not code) [MERGED design text: `s155/rb2a/design-1-1c.md` 3.1, 3.3, 3.4; `design-2.md` 2.1, 2.3]

- `C/Syntax/FastCompiler.Parse.cs` (`ParseProgram`: `SyntaxParser.Parse` with the model, tree through `BridgeTreeBuilder`,
  returns tree and `SemanticModel`), `C/Syntax/FastCompiler.ModelFacts.cs` (`MapDirectEvalCalls`, keyed by the callee
  identifier's offset; commit 2 adds `MapFunctionFacts`/`FunctionFactsOf`, keyed by the function node's offset, a
  collision throwing), and the constructor keeps only the maps and **drops the model** (design-1-1c 3.4; reading (i)).
- The compiler's direct Frontend reference (PR-155-12) is commit 1's; at 783e5759 `C/Broiler.JavaScript.Compiler.csproj`
  references only LinqExpressions and Engine (L11-12) [code].
- 3a therefore adds a third map (identifier offset → resolution facts) built in the same pass family, and must keep
  what deferred bodies need after the model is dropped [inference].

### 3.2 How the bridged tree's identifiers relate to the shared tree's nodes [code]

| Bridged `AstIdentifier` | Made from | Site |
|---|---|---|
| A reference | `Identifier` at `identifier.Span.Offset` | `P/Bridge/BridgeTreeBuilder.Expressions.cs` L19-20 |
| `this` | `ThisExpression` (an `AstIdentifier` named `this`) | L21-22 |
| A member's property name | `IdentifierName` (`AsString` token) | L326 |
| An object-literal shorthand `{x}` | the key's token, used as key **and** value | L253-254 |
| A binding | `BindingIdentifier` | `BridgeTreeBuilder.Functions.cs` L169, L291 |
| A pattern shorthand | the key (`entry.IsShorthand ? key : ...`) | `BridgeTreeBuilder.Functions.cs` L234, L330 |
| Labels, module names | `Identifier`/`IdentifierName` | `BridgeTreeBuilder.cs` L277; `BridgeTreeBuilder.Modules.cs` L81, L103 |
| **Synthesised by the for-loop pass** | `new AstIdentifier(<existing token>, <temp or original name>)` | `C/ForLoopPreparation.cs` L652, L814, L816, L830, L843, L858, L882, L946-949 |

`BridgeTokens.Name(start, count, name, escaped)` keeps the source span and, for an escaped name, the cooked name
(`P/Bridge/BridgeTokens.cs` L124-129). The design-1-1c key for the direct-eval map is `AstIdentifier.Start.Span.Offset`
(design-1-1c 3.3).

**Hazards for the identifier map [code, inference on consequence]:**
- **H-1 (for-loop temporaries).** `ForLoopPreparation.Prepare` runs after the parse (`C/FastCompiler.cs` L202) and makes
  `AstIdentifier`s at an **existing identifier's token** with a temporary's name (`<d>:<n>`, L652, L830, L858) or with the
  original name at a **binding's** token (L816). An offset-only lookup would give a temporary the user identifier's
  resolution, or miss. The lookup must check the name (temporaries contain `:`, which no identifier can) and treat a
  temporary as the lowering's own.
- **H-2 (reference vs binding at one offset).** `Resolve(Identifier)` and `Resolve(BindingIdentifier)` are separate
  overloads; a shorthand pattern's key and binding, and a `var x = ...` binding re-read as a reference by the lowering
  (L816), meet at one offset. Two maps, or one keyed by (offset, kind), and "throw on collision" (74a) only within a
  kind [inference].
- **H-3 (unmapped Ast identifiers).** `this`, member property names and labels have no `Resolve`; the lowering must not
  look them up (VisitIdentifier handles `this` before any resolution, `C/Expressions/FastCompiler.VisitIdentifier.cs`
  L327-334).
- **H-4 (retention).** `Resolution.DynamicScopes`/`Scope` hold `Scope` objects whose `Node` is a `SyntaxNode`, and
  `Declaration.Node` too (PublicAPI L142-144, L28). Storing `Resolution` objects in the map keeps the whole tree and model
  alive with every deferred body (`C/Declarations/FastCompiler.DeferredBody.cs` L11-45). The map should hold a compact
  answer (kind, reason, per-entry scope kind and the entry node's offset, the static declaration's kind) [inference;
  reading (i)'s object].
- **H-5 (function-offset keys, review 2-4).** Function maps are filled by the shared node's `Span.Offset` and looked up
  by the `AstFunctionExpression`'s first token; the two must agree for async functions and arrows [MERGED review 2-4].
  This also binds the per-scope lookups 3a needs (DynamicScopes entries name `Function`/`Parameters` scopes whose `Node`
  is a `FunctionNode`).
- **H-6 (cost, step c).** One walk per compile over the whole tree, one dictionary per identifier;
  `ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount` (`Broiler.JS/Broiler.JavaScript.Compiler.Tests/DeclarationDenseSourceTests.cs:45`,
  bound 8.0x) [inference: linear if the walk is one pass and each lookup O(1)].

## 4. Compiler code 3a's rows touch [code]

### 4.1 The identifier lowering (RS1/RS2 read site)

`C/Expressions/FastCompiler.VisitIdentifier.cs`:
- `TryResolveEvalShadow` L22-131: the compiler's own eval-shadow decision. Inactive unless `evalShadowBoundary` is set
  (L25-27); skips `this`, `arguments`, `eval`, `undefined`, `super` (L29-31) and any reference under a `with` (L33-35);
  walks `scope.Top` outward, collecting crossed boundaries (L46-93), and builds a chain of `EvalShadowVariable`s, one per
  crossed boundary (L98-130), `outerIsGlobal` from the outer binding's scope (L79-81). This is the code 74a's
  "Dynamic/SloppyDirectEval answer selects dev8's eval-shadow lowering" replaces as a **decision**: at c3b2 (3a's
  successor) it "counts only ArrowEval/NonArrowEval entries as crossed" and "needs a boundary scope with
  s.Function?.Start non-null" [VERBATIM RR L246] [inference: entries classified from `DynamicScopes`].
- The detectors `ParametersContainDirectEval` L137-153, `BodyContainsDirectEval` L162-170, `ParameterDirectEvalDetector`
  L174-245 (descends into arrows, L221-241; matches `callee is AstIdentifier "eval"` only, L210-219, so `(eval)(s)` is
  found only because the bridge drops parentheses). Model counterpart: `EnvironmentFacts.DirectEvalInParameters`/
  `DirectEvalInBody` per function **and arrow** (FF5), and `DirectEvalCalls`.
- `TryGetStaticIdentifierVariable` L263-288 (`scope.Top.GetVariable` with no `with`; else own-variable walk bounded by the
  innermost `with`): RS1's `GetVariable` half, 3b's [RR L108; SR L17].
- `VisitIdentifier(identifier, throwIfMissing)` L310-455: `undefined` fold L312-325; `this` L327-334; **the `arguments`
  branch L336-432**: field-initialiser throw L343-344 (commit 2 deletes it, design-2 2.1); `TryGetBlockScopedArguments`
  L355-356 (lexical `arguments` in an inner block, L463-476); direct-eval program code L374-377; module L381-384; **arrow**
  L386-408 (falls through to materialise the **enclosing function's** binding, `RootScope`); `with` L415-429
  (with-object first, then `MaterializeArgumentsBinding`); default L431. Then `TryResolveEvalShadow` L434-439, static L441-445,
  run-time lookup L447-454 (`ResolveIdentifierStrict`/`ResolveIdentifier`/`ResolveIdentifierOrUndefined`).
- `MaterializeArgumentsBinding` L483-527: creates `arguments` in `scope.Top.RootScope` (mapped where sloppy and
  `HasSimpleParameterList`, L492-494, a commit-2 map read in design-2 2.3).
- `VisitIdentifierReference` L290-308 (arrow `arguments` in a parameter initialiser → run-time `Index`).

Other `TryResolveEvalShadow` readers: `C/Expressions/FastCompiler.VisitAssignmentExpression.cs` L195-197, L368-436
(captured-reference assignment), L708-712 (declarator init); `C/Expressions/FastCompiler.VisitCallExpression.cs` L458
(with-callee); `C/Expressions/FastCompiler.VisitUnaryExpression.cs` L96-103 (`delete` skips eval shadows). Scalar and
numeric tiers refuse under a boundary or `with`: `C/Expressions/FastCompiler.NumericSpeculation.cs` L211-212,
`C/Expressions/FastCompiler.VisitBinaryExpression.cs` L402.

### 4.2 The eval-shadow boundary and its frame registration

- Field `evalShadowBoundary` `C/FastCompiler.cs` L34-40 ("the nearest enclosing sloppy function whose parameter list
  contains a direct eval"; the body case was added later, CreateFunction L334).
- Set in `C/Declarations/FastCompiler.CreateFunction.cs` L327-338 (`!isStrictFunction && (ParametersContainDirectEval ||
  BodyContainsDirectEval)`, **arrows included**), restored L409.
- `cs.EvalShadows` registered into the function's frame after `InitOnlyList`: L418-424 (`EvalShadowBuilder.Register(cs.Context,
  stackItem, evalShadow.Variable)`) → `L/EvalShadowBuilder.cs` L27-28 → `E/CallStackItem.cs` L146-147
  `CallFrames.RegisterDirectEvalBinding` → `E/CallFrames.cs` L419-439.
- `FastFunctionScope.CreateEvalShadow` `C/Scope/FastFunctionScope.cs` L1037-1066 (a `JSVariable` parameter named
  `name\`evalShadow`, `IsEvalShadow`, init `EvalShadowBuilder.New(name, outer, outerIsGlobal)`).
- Runtime: `RT/EvalShadowVariable.cs` L17-36 (forwards to the outer binding until initialised); the engine looks through
  an uninitialised shadow except on the eval's own declaration path (`E/JSContext.cs` L723-729, L1290, L1309).

### 4.3 The block-function `arguments` binding (RS2 BlockFunction; AB1; K14)

- `C/FastCompiler.cs` `VisitRuntimeFunctionDeclaration` L651-726: the binding the declaration assigns (L682-700). For an
  arrow `rootFunction` with a **non-simple** parameter list and the name `arguments`/`eval`, a fresh block-local binding
  (L684-690, a K14 site, `HasSimpleParameterList` read via the commit-2 map in design-2); otherwise `GetVariable` (L693).
  Then the Annex B copy-out (L721-722).
- `AppendAnnexBOuterBindingAssignments` L763-836: arrow with non-simple params skips (L769-774, K14); a **non-arrow**
  function's `arguments` copy-out overwrites the arguments binding unless a parameter is spelled `arguments` (L790-799,
  `ParameterNamesContain`, K14); blocked by a lexical (`IsAnnexBHoistingBlocked` L849-866); then
  `GetAnnexBOuterBinding` (L868-896), which ends at `scope.Top.RootScope` (L884-895). For an **arrow**, `RootScope` is the
  enclosing non-arrow function's scope (`CreateFunction.cs` L112-119: `previous: functionDeclaration.IsArrowFunction ?
  current : null`; `FastFunctionScope.cs` L562), so an arrow's block function `arguments` with simple parameters writes
  the **enclosing function's** `arguments` [inference from the code path; the spec creates a binding in the arrow's own
  VariableEnvironment, `F/SemanticModel.cs` L1160-1166]. This is the lowering 74a's "new lowering for the block-function
  `arguments` binding" replaces.
- Program and eval-code ends: `C/FastCompiler.cs` L815-835 (`SetDirectEvalVarBinding` for local-var-env eval code,
  `DeclareGlobalAnnexBFunction` otherwise); `E/JSContext.cs` L1242-1260 `SetDirectEvalVarBinding` (re-creates a deleted
  binding and registers it on the activation owner's frame: the engine's existing "SetMutableBinding creates the binding"
  mechanism) [inference: the closest existing model for an RS2 created binding registered on the holder's frame].
- The function-body block: `C/Statements/FastCompiler.VisitBlock.cs` L28-49 (Annex B var bindings handed down by
  `pendingAnnexBFunctionNames`, set at `CreateFunction.cs` L389-391 from `AstBlock.AnnexBFunctionNames`, the AB1 read
  `COR` names), L58-94 (`var arguments` shares or copies the arguments binding; `HasSimpleParameterList` L84, a commit-2
  map read). `CreateFunction.cs` L400-403: a non-arrow function containing a direct eval materialises `arguments` eagerly
  (FF3's `ArgumentsNeeded` is the model's answer).
- Script side: `C/Statements/FastCompiler.VisitProgram.cs` L283-286 (Script's `program.AnnexBFunctionNames`).

### 4.4 Direct-eval registration ("rule (b)"; its text is [LOST])

Only the name "rule (b) eval registration" survives [VERBATIM TX L1023, L1037]. The code where a caller's bindings become
visible to eval code, and eval code's `var`s become the caller's, at 783e5759:
- **Caller side, compile time** (`C/Expressions/FastCompiler.VisitCallExpression.cs` direct-eval branch L91-205): the
  overlay `CaptureDirectEvalBindings` L640-647 over `FastFunctionScope.GetVisibleVariables` (`C/Scope/FastFunctionScope.cs`
  L670-698, every visible `JSVariable` binding except temps, eval shadows, `this`, new.target); shadowed subset
  `CaptureDirectEvalShadowedBindings` L656-663 over `GetWithFallbackVariables` (L710-739, function-owned only);
  `CaptureEvalVarEnvNames` L703-710 over `GetImmediateVarEnvNames` (L789-815); catch names L718-725; lexical names
  L688-698, L727-736; `activationOwner` = the caller's frame token for a non-arrow function or an arrow in a parameter
  initialiser (L148-151). The reflected `Execute` overload is bound by its exact parameter list (L16-18); `tailCall` is
  last (DirectEvalSupport.cs L101-102).
- **Run time** (`C/DirectEvalSupport.cs` `Execute` L113-257): `PushDirectEvalScope(captured, shadowed)` L181-183
  (`E/JSContext.cs` L189-240 `DirectEvalScope`, L513-514), var-env names L186, catch names L190, activation owner
  L194-196 (`E/JSContext.cs` L550-557), compile under `CompileDirectEvalCodeAt` L227-228, `JSTailCall.Resolve` of the
  eval body L229, copy-back of declared bindings L230-251.
- **Eval code side**: `C/Statements/FastCompiler.VisitProgram.cs` L170-199 (`GetOrCreateDirectEvalLocalBinding` for a
  local var environment); `C/FastCompiler.cs` L343-363 (the program's `JSContextBuilder.Register` loop; `SkipRegistration`,
  strict eval excluded); `E/JSContext.cs` `Register` L1112-1137 (`TryResolveDirectEvalBinding` first, then the activation
  owner's frame), `GetOrCreateDirectEvalLocalBinding` L1288-1330, `IsImmediateEvalVarEnvName` L1383.

### 4.5 The `with` lowering

- `C/Statements/FastCompiler.VisitWithStatement.cs` L12-42: `withBoundaries.Push(scope.Top)` L17; the fallback overlay
  `PushWithFallbackScope(CaptureWithFallbackBindings(), CaptureWithFallbackShadowedBindings())` L34
  (`C/Expressions/FastCompiler.VisitCallExpression.cs` L667-686; `E/JSContext.cs` L524-525); the object `PushWithScope`
  L35; three nested try/finally L36-40.
- Readers of `withBoundaries`: `VisitIdentifier.cs` L33-35, L266-288, L321, L355, L415-429.
- Engine: `E/JSContext.cs` `TryResolveWithObject` L1509-1512, `ResolveWithObject` L1577, `ResolveIdentifier` L1591-1622,
  `ResolveIdentifierWithoutWithScopes` L1633-; a called function re-pushes captured `with` objects and eval bindings at
  entry: `B/Function/JSFunction.cs` L1018-1021 (`SuspendWithScopes` in script-host mode, `PushWithFallbackScopes`,
  `PushWithScopes`, `PushDirectEvalBindings(current.CapturedDirectEvalBindings)`).
- Model: `ResolutionKind.Dynamic` with a `With` entry (reason `With`); `EnvironmentFacts.ContainsWith`,
  `DirectEvalOrWithWithin`.

## 5. The engine frame-pop and tail-call path patch 03 acted on [code]

### 5.1 Frame push and pop as the compiler emits them

- An ordinary function: `C/Declarations/FastCompiler.CreateFunction.cs` L321-323 pushes the frame with its **lexical
  span** (`nodeCode.Offset`, `nodeCode.Offset + nodeCode.Length`); L469-480 wraps the body in
  `TryFinally(body, JSContextStackBuilder.Pop(stackItem, cs.Context))`, **except generator and async bodies** (no
  frame-pop try; `RestoreDepth` unwinds, L469-475).
- A script/program: `C/FastCompiler.cs` L312-313 (`JSContextStackBuilder.Push` with the whole code), L382
  (`TryFinally(Block(sList), Pop(stackItem, lScope))`).
- `E/CallStackItem.cs` L80-147 (`CallFrames.Enter`/`EnterSuspendable`/`EnterScope`/`Step`/`Pop`/
  `RegisterDirectEvalBinding`).

### 5.2 Where a tail call leaves the frame-pop try

- `X/Generator/ILCodeGenerator.VisitReturn.cs` L17-39 (outside a try: `VisitTailCall`), L45-73 (inside a try:
  `TryEmitJavaScriptTailCallValue` leaves the sentinel on the stack, stored, then `leave` through the finally).
- `X/Generator/ILCodeGenerator.VisitCall.cs` L44-89: only with `enableJavaScriptTailCalls` and `tailCallBlockedDepth == 0`
  (L46-50); `DirectEvalSupport.Execute` is re-emitted with `tailCall=true` (L58-72); an `InvokeFunction` call becomes
  `new JSTailCall(target, args)` (L74-88).
- `X/Generator/ILCodeGenerator.VisitTryCatchFinally.cs` L16-21: a non-transparent try blocks tail calls only when it is
  nested in another try or has a catch, so **the outermost frame-pop try/finally does not block them**.
- `enableJavaScriptTailCalls` = `compilationOptions.ScriptHostMode` (`RT/DictionaryCodeCache.cs` L153-157), set by the
  script host (`Broiler.JS/Broiler.JavaScript/Program.cs` L243, L366). Hence "script-host tail call" (77a).
- The trampoline: `B/Function/JSFunction.cs` L1038-1055: the caller's loop receives the `JSTailCall` after the callee's
  lambda returned (its finally having popped its frame) and invokes the target.

### 5.3 The frame stack and the direct-eval walk

- `E/CallFrames.cs`: `CallFrame` fields L21-54 (`DirectEvalBindings`, `Code`, `SpanStart`, `SpanEnd`, `IsProgramScope`,
  `Escaped`); `Enter` (call) L245-263, `Enter` (program, `IsProgramScope = true`) L266-282, `EnterSuspendable` L289-305,
  `Step` L312-335, **`Pop` L338-350 ("Pops the frame and everything above it"; clears the slots)**, `RestoreDepth`
  L366-375, `RegisterDirectEvalBinding` L419-439 (into the slot's map, or the escaped heap frame's), `TryGetLexicalPosition`
  L447-457 (a program scope has no position of its own), `IsLexicallyVisible` L478-489 (same code and
  `SpanStart <= position < SpanEnd`; a frame with no code is visible to all), `TryGetDirectEvalBinding` L491-500,
  `CaptureDirectEvalBindings` L512-529 (maps by reference, outermost first), `DeleteDirectEvalBinding` L531-536.
- `E/JSContext.cs` `TryResolveDirectEvalBinding` L699-743: fast exit when no frame holds bindings (L703-707); walks from
  the innermost frame down (L718-739); the first frame with a position fixes `code`/`position`; a later frame answers only
  if `IsLexicallyVisible`; an uninitialised `EvalShadowVariable` is looked through unless `includeUninitializedShadows`
  (L723-729). Its callers: L1127 (`Register`), L1244 (`SetDirectEvalVarBinding`), L1290 (`GetOrCreateDirectEvalLocalBinding`),
  L1392, L1399, L1635 (`ResolveIdentifierWithoutWithScopes`), L1694, L1723, L1808, L1898, L1938.
  `TryResolveCapturedDirectEvalBinding` L745-762 and `CaptureDirectEvalBindings` L768- serve closures that outlive the frame.

### 5.4 y04 against this path [inference, from 77a's words and the code above]

1. The RS2 holder (the arrow that evaluates `{ function arguments() {} }`) gets its created `arguments` binding registered
   on **its own frame** (as `SetDirectEvalVarBinding` registers on the activation owner's, 4.3), so that a nested direct
   eval finds it through `TryResolveDirectEvalBinding`.
2. Its `return h();` is in tail position inside the frame-pop try; under script-host mode it returns a `JSTailCall`
   (5.2); the finally pops the holder's frame (`Pop` clears the slot, 5.3).
3. The trampoline then runs `h`, whose frame takes the freed slot; `g`'s eval walks the frames and finds no frame holding
   the holder's binding, so `typeof arguments` reaches the next binding the compile-time overlay or frames give
   (c3a2: `object`).
4. Patch 03 "resolves the tail call inside the frame-pop try for holders with a direct eval or with within" (77a), one CMP
   file: in this code, `CreateFunction.cs` L474-480 is the only place the frame-pop try is built for a function, so the
   change sits there or in the body it wraps [inference]. The model fact for "a direct eval or with within" is
   `EnvironmentFacts.DirectEvalOrWithWithin` (`F/SemanticModel.cs` L1468-1480) [inference: whether 3a read it or its own
   detectors is LOST]. Resolving inside the try gives up the proper tail call for those holders, which is where "X3-K tail
   form c3a3-07 (made by patch 03)" and "c3a3-12 (made by patch 03; engine fix only)" come from [inference on the mapping;
   the snippets are LOST].
5. The program-scope frames (`IsProgramScope`, `TryGetLexicalPosition` L447-457; `TryResolveDirectEvalBinding` L732-738)
   are where "program-scope walk c3a3-12/13" lies [inference], an engine-only fix under 77a. "RS2 escape c3a3-10/11" is a
   closure that outlives the holder's frame (`CaptureDirectEvalBindings` by reference, `E/CallFrames.cs` L512-529;
   `B/Function/JSFunction.cs` L1021) [inference]; "patch 01's skip" is [LOST].

## 6. Residual names and the code they most likely sit in [inference; every shape is LOST]

| Name | Surviving words | Likely code |
|---|---|---|
| R-3 (d), R-3 (e) | listed at 76a; R-3 (e) a latent away move, snippet among c3a2-16..18 | `TryResolveEvalShadow` / frame walk (4.1, 5.3) |
| X3-K (both forms) | "X3-K tail form c3a3-07 (made by patch 03)"; latent away move | 5.2/5.4 tail path |
| X3-N | latent away move, snippet among c3a2-16..18 | [LOST] |
| F5, X4 | named by R2's README for 3b; 79a's moves (w06, y03, w15) are with-and-eval shapes | 4.5 with lowering and 4.4 overlay [inference] |
| F9-R | retired at 76a | none |
| RS2 escape | c3a3-10/11, "an in-CMP option exists that reverses part of patch 01's skip" | 5.4 item 5 |
| program-scope walk | c3a3-12 (patch 03), c3a3-13 (predates) | `TryResolveDirectEvalBinding` L714-739, `CallFrames.TryGetLexicalPosition` |

## 7. node as the edition oracle on 3a's shapes [node, spec reading S]

node v22.23.5, run as plain scripts (`work/y04.js`, `work/rs2a.js`, `work/v8dev.js`):

| Shape | node | Spec reading [S] |
|---|---|---|
| y04 (text as TX L1024) | `undefined:function` | `function:function`: the outer arrow's block function creates `arguments` in its VariableEnvironment when evaluated (Annex B.3.2.1; declarative SetMutableBinding with S false; `F/SemanticModel.cs` L1160-1166); `h`'s first `g()` finds it |
| `p`: `typeof arguments` in an arrow before its own block `function arguments` | `undefined:function` | `object:function` (the enclosing function's arguments object until the block runs) |
| `f`: arrow's block function, then the enclosing `typeof arguments` | `object` | `object` |
| `k`: arrow's own `eval("var arguments = 1")` | `number` | `number` |
| `m`: arrow block function read inside, enclosing read after | `function:object` | `function:object` |

**V8 hoists a `var arguments` (undefined) into an arrow that holds a block function of that name** [node, `p`, `q`, `s`],
which the specification does not (its "F is not arguments" exception). So for K14's arrow shapes node is **not** the
edition answer: y04's node answer equals commit 2's recorded `undefined:function`, while 76a records "design and edition
function:function" [VERBATIM CR L155]. The redone 3a's predictions for K14 arrow shapes need spec traces, with the V8
deviation recorded per shape.

## 8. Findings for the RB-2b design of 3a (each to be stated and handled there)

- **F-3a-1 (route).** The model gives every answer 74a names (2.2); the compiler reaches them only through the bridged
  `Ast*` tree, by offset (3.2). The typed walk has 83 node types and no public child list: it needs an exhaustiveness
  guard over `SyntaxKind`.
- **F-3a-2 (map keys).** H-1 to H-3: for-loop temporaries reuse real tokens' offsets; references and bindings share
  offsets; `this` and property names are `AstIdentifier`s with no resolution. Key by (offset, reference-or-binding),
  check the name, and throw on a true collision (74a, review 2-4).
- **F-3a-3 (retention).** H-4: keep a compact answer, not `Resolution`/`Scope` objects, or the model lives with every
  deferred body (reading (i), design-1-1c 3.4).
- **F-3a-4 (eval shadows).** The boundary today is the compiler's own detector, arrows included (4.2); 53b asks for the
  model's answer (`Dynamic`/`SloppyDirectEval` with its `DynamicScopes`), and the shadow chain is built per crossed
  boundary (4.1). The `with` guard (L33-35) and the `arguments`/`eval` exclusions (L29-31) are where model answers and
  today's lowering differ most.
- **F-3a-5 (block-function `arguments`).** Today an arrow's block function `arguments` (simple parameters) writes the
  enclosing function's binding through `RootScope` (4.3), and the non-simple arrow case makes a block-local binding. The
  model says `Dynamic`/`BlockFunction` for references and a created binding in the arrow's own environment. This is K14,
  "no row; expected no move" [MERGED `PDL` L190]: any K14 answer that moves is Q-155-7 at step d.
- **F-3a-6 (frame-pop and tail calls).** A frame-registered binding (RS2 holder, eval shadow) is invisible once a
  script-host tail call leaves the frame-pop try (5.2-5.4). 77a's fix stays in CMP; the engine options (program-scope
  walk, escape) are written down, not made.
- **F-3a-7 (generators and async).** They get no frame-pop try (`CreateFunction.cs` L469-475) and keep heap frames
  (`EnterSuspendable`); a holder that is a generator or async function takes a different path from 5.4 [inference].
- **F-3a-8 (oracle).** Section 7: node deviates on K14 arrow shapes.
- **F-3a-9 (baseline for 3b, as 3a's recorded step answers)** [VERBATIM RR L118, L155-157, L392, L407-408; SESSION-RESPONSE-c2s-draft
  L138]: e-eval-neg 694 rows (660 passed, 34 skipped); e-annexb-neg 2102 rows; e-class-neg 5924 rows (706 negative, 33
  failed at 3a); step d 265 NOTE lines at c3a4, 132 of them previous-commit NOTEs against commit 2; 3a's 59 toward files;
  K14 at 3a's answers; 12 b1 probes MATCH. Window 1's answers are lost and not read at step d (89a); these figures are
  population facts, not predictions of the redo.

## 9. What this map does not do, and points raised

- It writes no design, patch, snippet or prediction; it does not re-create design-3a-74a, fix plan A1/A2'/A3 or patch 03.
- It does not classify which `COR` rows the redone 3a carries beyond the records in section 1.
- **Points raised** (session points [S], for the RB-2b design):
  - D-3a-1: 3a's row set (RS2 only, or RS2 with AB1's walk under 59b and NE1's map under review 2-4). Recommended: RS2
    with the AB1 alias skip read as 53b says, since 59b names 3a; NE1 left to its own commit unless the design shows the
    lowering needs it [inference].
  - D-3a-2: the edition column for K14 arrow shapes from spec traces, node's answer recorded beside it as a V8 deviation
    (section 7).
  - D-3a-3: patch 03's predicate from `EnvironmentFacts.DirectEvalOrWithWithin` (model fact) rather than a compiler
    detector, per 53b's "read the model's answer" [inference].
- **No owner-reserved point found**: none changes a rule, a dated text, a frozen file or an admission, and none reads data
  after a run. Engine fixes outside CMP stay as 77a wrote them. **No question is drafted; NEXT_Q stays Q-155-57.**

**Working files** (under `s155/rb2b/work/`): `PublicAPI-783e5759.txt` (`git show 783e5759:F/PublicAPI.txt`),
`y04.js` `a52a27e6153db2ff482101eb71a4b513e03f09e1916db69b9cdfb9db9a85bc55`, `rs2a.js`
`390577d05ccd9bcb15f5af2ec3159dd112a6da85aa04949db54e38aed361eea0`, `v8dev.js`
`252fae5a44aef072d8139bf72a93d1fdb9df54725f386fd5c9999199578effc7`.
