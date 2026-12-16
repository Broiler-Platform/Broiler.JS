# Design check of commit 3d's candidate o3d (b1/c3d/src), written before mk-tree

Written 2026-12-16 at RB-18 (B1_STAGE=RB-18) by the source writer, after src's final bytes (2026-12-16T05:51:08Z) and
before any mk-tree, build or run. Read only: the files of src by grep -n and sed -n, o3c's blobs (b1/c3d/read/o3c, each
equal to its blob at d34e5279), b1/c3d/src-vs-o3c.diff (13902448), and at o3c by git show (the bridge's
BridgeScopes.cs, BridgeTreeBuilder.cs and BridgeTreeBuilder.Functions.cs; the Frontend's DeclarationsWalk.cs,
SemanticModel.cs and DeclarationTables.cs; the Ast's AstVisitor.cs, AstBlock.cs, AstSwitchStatement.cs). No build: the
compile checks are the stage's later steps.

## 1. What governs

| Text | sha256 (8) | Where |
|---|---|---|
| design-3d (frozen, not edited) | bc7601af | s155/rb17/design-3d.md |
| its two corrections | (records) | ruling (lxxix): section 14 Records 2 (L989) 'decision 17' reads 'decision 18'; L13's re-plan ranges read L226-L245 (3.2) and L582 (budgets item 6) |
| session response, decisions 1-19 taken as recommended | 561a694b | s155/rb17/SESSION-RESPONSE-rb17-draft.md; ruling (lxxix) |
| owner answers | (records) | 137a (Q-155-102, "Keep; correct at 3e (Recommended)"), 138a (Q-155-103, "Diag runs on both (Recommended)"), 139a (Q-155-105, "Keep to commit 10 (Recommended)"); Q-155-106 not asked (3c's answer kept for rebuilt nodes, R-3d-8); records a653c595 L1137-L1140 |
| rulings | (records) | (lxxiii)(2), (4)-(8); (lxxv) fix SI-3; (lxxix); (lxxx) (design stands, no amendment; budgets compile 6, development 3, diag 2, modules 0) |
| allow draft (no row) | c33adf9d | s155/rb17/allow-prev-3d.draft.tsv |

Under the recommended answers the design governs as written: 13 declared paths (3.0), the bridge's non-arrow-only
parameter screen kept (H2, 3.1.4, 137a), the for-loop pass's copy of the body's list into its tree kept until commit 10
(3.1.6, R-3d-5, 139a), the rebuilt loop-head nodes listless as at o3c (3.1.5, R-3d-8), SC2's eval-kind tests left on
`isDirectEvalCompilation` and placed at 3g (3.3, R-3d-4).

## 2. Source identity

- src = o3c d34e5279's blobs of the 13 paths (read/o3c: CreateFunction ec5f156f, VisitCallExpression 9aafc7da,
  FastCompiler ce106981, ForLoopPreparation 37a75033, NumericLoopPlanner b1dbc9af, FastFunctionScope 4e65af6a,
  VisitBlock b85b0382, VisitIfStatement c3093cf3, VisitProgram f8cff8b1, VisitReturnStatement 057ba337,
  VisitSwitchStatement ffff20bf, VisitTryStatement 9c87ca3f, ModelFacts d44bc5f6; git blob ids) with 45 edits, applied
  by one inline python3 -I -B heredoc at 05:51:08Z, each old text found exactly once.
- Sums (src-sums-o3d.txt ce1b55bc, -c 0 not OK): CreateFunction e1242845, VisitCallExpression d5dc787d, FastCompiler
  e7b640ab, ForLoopPreparation 7b71e00f, NumericLoopPlanner ce61cb28, FastFunctionScope 09fae6e4, VisitBlock 4d092a7f,
  VisitIfStatement c87e7945, VisitProgram 9035f909, VisitReturnStatement efe80348, VisitSwitchStatement d295c8ee,
  VisitTryStatement 74096bb5, ModelFacts 3d9ebf78.
- Diff against o3c (src-vs-o3c.diff, diff -u, 881 lines): +432/-95 ('+'/'-' lines less the headers, by awk): CF +10/-6,
  VCE +3/-1, FC +30/-10, FLP +147/-34, NLP +4/-2, FFS +20/-4, VB +3/-1, VIf +2/-1, VP +5/-3, VRet +2/-1, VSw +3/-1,
  VTry +2/-1, MF +201/-30; design 3.0's estimate +320 to +450 / -80 to -130.
- Line ends (line-ends-o3d.txt 85693186): CRLF counts as at o3c in every file (VCE 98, FC 31, VP 41, NLP 25, CF 1; the
  others 0), the one replaced CRLF line (NLP L43) kept CRLF, BOM kept, final LF: RESULT OK.
- Declared paths: paths.txt (afe5a1bf), exactly design 3.0's 13; deleted.txt empty. Every path is inside
  Broiler.JS/Broiler.JavaScript.Compiler/ (83a); VisitVariableDeclaration.cs is not among them and is unchanged; no
  14th path; nothing outside the compiler folder (no bridge, Ast, Frontend, test or project file).
- Message: message-3d.txt (2917f8f8), design section 11's text L766-L793 as drafted for the recommended answers, a
  blank line, then trailers.txt (46abfaae, HASHCHECK OK) by cat, cmp-equal as the last two lines.

Line numbers below are src's: MF = Syntax/FastCompiler.ModelFacts.cs, FC = FastCompiler.cs, FLP = ForLoopPreparation.cs,
VB = Statements/FastCompiler.VisitBlock.cs, VP = Statements/FastCompiler.VisitProgram.cs, VSw =
Statements/FastCompiler.VisitSwitchStatement.cs, CF = Declarations/FastCompiler.CreateFunction.cs, VCE =
Expressions/FastCompiler.VisitCallExpression.cs, FFS = Scope/FastFunctionScope.cs, VIf/VTry/VRet = the If, Try and
Return statement visitors, NLP = NumericLoopPlanner.cs.

## 3. Requirement by requirement

### 3.0 Files and comments

| Design | Where in src | Check |
|---|---|---|
| 13 declared files, exactly the 3.0 table | paths.txt | equal (section 2) |
| comments cite rows, answers, readings; no residual label, step label, `b1/` path or file:line | the 432 added lines (added-lines-o3d.txt 42414d76) and the comment lines of the 13 files | greps-v13.sh L18/L20's patterns restated: labels 0, .cs:N 0; model-name tokens 0 |

### 3.1.1 The pass

| Design | Where | Check |
|---|---|---|
| `MapScopeDeclarations(model, code)`, one pass over `model.Scopes`, before `MapFunctionFacts` | MF L467-L520; FC L229 (before FC L233) | one foreach over `model.Scopes` (MF L474) |
| Script/Module on ProgramNode -> `programDeclarations`; a second throws; none throws after the pass | MF L478-L483, L518 | throw texts MF L480, L518 |
| Function on FunctionNode only, key node offset, `bodyDeclarations` and `functionScopes`; a Function scope on another node (a ProgramNode) throws | MF L485-L496 | throw MF L487 |
| StaticBlock on StaticBlock only, key node offset, `bodyDeclarations` (one map with Function, 3.1.5) | MF L498-L504 | throw MF L500 |
| Block (BlockStatement or if-clause FunctionDeclaration), key node offset | MF L506-L509 | `declarations.Blocks` |
| Switch, key node offset | MF L511-L514 | `declarations.Switches` |
| Parameters, FunctionName, For, Catch, ClassBody, With not kept | MF L476-L515 | no case for them |
| B8's rule: a scope with no declaration not kept; a miss answers `Sequence<StringSpan>.Empty` | MF L490-L491, L502, L507, L512; MF L602-L603 | `DeclarationsAt` |
| key (kind, offset): one map per kind; a second scope at one key throws | MF L426-L436 (three maps), L524-L528 | `AddDeclarations` throws |

### 3.1.2 The projection (H1-H4)

| Design | Where | Bridge (o3c, BridgeScopes.cs) |
|---|---|---|
| list = `Scope.Declarations` in order | MF L534-L555 | Hoisting L243 |
| H1 Import, ExportDefault skipped | MF L540 | L245 |
| H2 screen: given parameter names, `!IsLexical` and listed -> skipped | MF L542, L557-L565 | L247 |
| H3 each name once, first kept, `HashSet<string>(StringComparer.Ordinal)` | MF L537, L544 | L242, L249 |
| H4 `new StringSpan(source, offset, length)` where the source equals the name ordinally, else `new StringSpan(name)` | MF L547-L551 | NameSpan L258-L264 |
| `code` is the parse's span; its `Source` the bridge's `tokens.Source` | MF L470 (`code.Source ?? string.Empty`); FC L229 passes the constructor's `code` | BridgeTokens L51 (`code.Source ?? string.Empty`); Parse.cs L39, L56 |
| empty list is `Sequence<StringSpan>.Empty` | MF L554 | L235, L254 |
| no library object kept but `functionScopes` (constructor only) | MF L426-L436 hold StringSpans; FC L229 `functionScopes` a local | reading (i) |

### 3.1.3 Program list, host filter, eval scan

| Design | Where | Check |
|---|---|---|
| `programDeclarations` field | FC L113 | read-only field, set in the constructor only |
| `EvalArgumentsWriteScan.Finds(jScript, programDeclarations)` before the host filter | FC L251; FC L1027-L1030 | L251 precedes L325 |
| host filter filters `programDeclarations` into a new list; `jScript.HoistingScope` no longer written | FC L325-L341 | `programDeclarations = list` (FC L340) |
| VisitProgram L103 plain read | VP L104-L105 | `var hoistingScope = programDeclarations;` |

### 3.1.4 The parameter screen (137a: keep)

| Design | Where | Check |
|---|---|---|
| H2 on a Function scope of a non-arrow FunctionNode, names from `model.FactsOf(node).ParameterNames` | MF L492-L494 | `function.IsArrow ? null : model.FactsOf(function).ParameterNames` |
| arrows not screened (R-3d-1 to 3e) | MF L494 | null for arrows |
| 3c's skip stays first in the hoisting loop | VB L88-L91 (o3c L86-89, unchanged) | unchanged lines |

### 3.1.5 Which list a site reads

| Site | Design | Where |
|---|---|---|
| VisitBlock L18 | `DeclarationsOf`: (1) rebuilt -> empty; (2) the current function's body (reference test) -> `BodyDeclarationsOf`; (3) per-iteration record -> `CombineHoisting(LoopNames, BodyOffset >= 0 ? BlockDeclarationsAt(BodyOffset) : null)`; (4) `BlockDeclarationsAt(offset)` | VB L18-L20 `DeclarationsOf(block, this.scope.Top.Function)`; MF L574-L589 in that order |
| `BodyDeclarationsOf(function)` by `function.Start.Span.Offset` | | MF L593-L594 |
| VisitSwitchStatement L40 | rebuilt -> empty, else `SwitchDeclarationsAt(offset)` | VSw L40-L42 |
| VisitProgram L103 | `programDeclarations` | VP L105 |
| CreateFunction L990-992 | the body of the function being created: `BodyDeclarationsOf(functionDeclaration)` unless rebuilt | CF L984 (no longer static), L993-L996 `DeclarationsOf(body, functionDeclaration)` |
| VisitCallExpression L806 | arrow body's list holds `arguments`; empty for a rebuilt body | VCE L805-L809 `DeclarationsOf(arrowBody, s.Function)` |
| FastCompiler L1010 | `programDeclarations` passed in | FC L1027-L1030 |
| synthetic blocks (L275, L410, L895, L896) read as empty | no Block scope at a `for`, a label or a head declaration; the try/finally bodies are not the per-iteration block (reference record) | MF L588 (a miss: empty) |
| rebuilt-node record (R-3d-8, 3c's answer kept) | the recording form walks the original subtree's blocks and switches, then the result's, and records the result's new ones | FLP L1240-L1254 (`RenameInHead`), L1262-L1286 (`ScopeNodeCollector`, an `AstReduce` that returns each node as it is); FLP L1023, L1050 (the only two `Replace` calls) |

Code reading (d4, recorded in the actions log before src): `DeclarationsOf` takes the function whose body the block may
be. In VisitBlock it is `this.scope.Top.Function`, 3.1.5's reference test as written (the test VB L194, o3c L192,
already makes). At VCE L806 the walked scope `s` is an outer arrow's, not the top scope's, so a test against the top
function would miss and the Block map would answer empty for a body (no Block scope starts at a body's brace): the
call passes `s.Function`. CreateFunction passes `functionDeclaration`, as 3.1.5's row reads ("the body of the function
being created: `BodyDeclarationsOf(functionDeclaration)` unless rebuilt"). The order of the four tests is 3.1.5's.

### 3.1.6 ForLoopPreparation (139a: keep the copy)

| Design | Where | Check |
|---|---|---|
| `Prepare(AstProgram, int)` name, signature and walk unchanged | FLP L124-L131 | `new Preparer(directEvalDepth, null)`; no other method named Prepare |
| `PrepareRecording(program, directEvalDepth, record)` beside it, a distinct name | FLP L142-L149 | same argument checks plus the record's |
| L1001-1005 kept (the tree's copy, byte-identical output) | FLP L1091-L1095 | unchanged text; L1097-L1098 (AnnexBFunctionNames copy) unchanged |
| the Preparer records `perIterationBlocks[block] = new(useLoopEnv \|\| requiresReplacement ? hoisted : null, nestBody \|\| sourceBlock == null ? -1 : sourceBlock.Start.Span.Offset)` (reference keys) | FLP L1100-L1104 | only with a record |
| the same record holds `RebuiltNodes` | FLP L155-L165 (`Record`: `PerIterationBlocks`, `RebuiltNodes`, both by reference) | reading d5 below |
| `PerIterationBlock` record, the shape 3e extends | FLP L172 | `(IFastEnumerable<StringSpan> LoopNames, int BodyOffset)` |
| `CombineHoisting` moved from `Preparer` to `ForLoopPreparation`, `internal static`, unchanged | FLP L186-L218 | body equal to o3c L1140-L1172 but for indentation; the Preparer's L1091 call resolves to it |
| FastCompiler L230 calls the recording form; DirectEvalSupport L758 keeps `Prepare` | FC L247; DirectEvalSupport.cs not declared, unchanged | |

Reading d5 (recorded before src): 3.1.6 writes the third parameter as `Dictionary<AstBlock, PerIterationBlock>
perIterationBlocks` and adds "The same record holds `RebuiltNodes`"; a dictionary keyed by blocks cannot hold the
rebuilt switch statements, so the record is one `ForLoopPreparation.Record` holding both, passed as that parameter.

### 3.1.7 Reading (t)'s DE2 part

| Design | Where | Check |
|---|---|---|
| the hoisting loop iterates the model's list | VB L20 -> MF L574 | |
| `MapFunctionFacts` reads the pass's `functionScopes` in place of the lazy `MapFunctionScopes` (deleted) | MF L334-L335, L366-L368; FC L229, L233 | `MapFunctionScopes` absent (grep -c 0) |
| a function without a kept Function scope has an empty composition (no throw) | MF L386-L389 | `return Array.Empty<SeparateVariableName>()` |

### 3.1.8 and R-3d-2

The AST lexical collectors (VP `CollectTopLevelLexicalBindings`, `CollectBlockFunctionDeclarationNames`,
`CollectTopLevelFunctionDeclarations`, `CollectSwitchLexicalBindings`; the pass's `hoisted`, `HeadTdzNames`) are
unchanged (no hunk touches them; diff read).

### 3.2 SC1 and R-3c-3

| Design | Where | Check |
|---|---|---|
| `Scopes` and `ScopeKind` read in the pass; push decisions unchanged | MF L474-L516; no push changed (the 14 `new FastFunctionScope(` sites unchanged but CF L122's arguments) | |
| FastFunctionScope root ctor takes `isGeneratorFunction`/`isAsyncFunction` (appended, optional) | FFS L567-L570 | defaults false |
| L572 `if (isGeneratorFunction)`; L581 `if (fx == null \|\| isAsyncFunction)`; L587 the `Arguments` type by `isGeneratorFunction` | FFS L586, L595, L601 | the null-`fx` program root and member-init scope keep their generator parameter |
| get-only `IsGeneratorFunction`/`IsAsyncFunction`, copied by the block ctor | FFS L320-L327; L583-L584; L647-L648 | |
| CreateFunction L122 passes `facts.IsGenerator`, `facts.IsAsync` by name | CF L122 (comment), L134-L135 | named arguments |
| VisitIfStatement L18, VisitTryStatement L19 `scope.Top.IsGeneratorFunction` | VIf L19; VTry L20 | |
| VisitReturnStatement L20 `scope.Top is { IsAsyncFunction: true, IsGeneratorFunction: true }` | VRet L21 | |
| VisitProgram L54 `scope.Function != null ? scope.IsAsyncFunction : isModuleCompilation` | VP L55 | |
| `NumericLoopPlanner.TryCreate(function, isGenerator, isAsync)`; L41 on the passed flags; its one caller CreateFunction L644 | NLP L27, L43 (CRLF kept); CF L647 | the comment L28-L42 stands |

### 3.3 SC2: the eval kind (placed at 3g)

All eight `isDirectEvalCompilation && <scope>.Function == null` tests are unchanged: VP L160 and L309 (o3c L158,
L307), VB L138 (o3c L136), VSw L62 (o3c L60), FC L759 (o3c L740); VisitVariableDeclaration L43, VisitIdentifier L471
and Resolutions L607 are in undeclared, unchanged files. 3d reads no goal and sets none.

Discrepancy recorded (d6): the stage brief's item "programIsEvalCode at the six tests the design lists (VisitIdentifier
L471 and Resolutions L607 left to 3g)" differs from the accepted design (3.3: "3d leaves the eval kind on
`isDirectEvalCompilation` and places all eight tests at 3g"; "Not taken: (i) reading the `EvalCode` kind at the six
sites"; 3.0: VisitVariableDeclaration.cs dropped from the declared list for that reason). src follows the design. The
brief's form would need VisitVariableDeclaration.cs as a 14th path and a design amendment.

### 3.4 Carried items

| Item | Where | Check |
|---|---|---|
| R-3c-1 (137a option 1) | MF L494 | kept; R-3d-1 to 3e |
| R-3c-3 | section 3.2 above | taken |
| R-3c-8 (a), (b) | MF L492-L494; VB L88-L91 | taken |
| fix SI-3: `ParameterNamesOf` deleted; CF L354 `isStrictFunction ? null : facts` | MF (absent: grep -c 'ParameterNamesOf' 0); CF L357 | `facts` is CF L94's lookup, not reassigned (grep of `facts =`: L94 only); the boundary checks CF L358-L362 unchanged |
| CI-16: ForLoopPreparation L17 cref reworded; remarks | FLP L16-L18 ("before the lowering reads it"), L78-L86 (a new paragraph after L70-77's) | comment only |
| (t)'s DE2 part | section 3.1.7 above | taken |

## 4. Not taken, kept out (checked by grep -n over src and the diff)

- No eval-kind change (3.3 (i)); `EvalCode` and `FunctionKind` are not read by any added line (grep: 0).
- No arrow screen (Q-155-102 option 2): `HasSeparateVariableEnvironment` is not read by the pass (MF L467-L520).
- The tree's copy kept (Q-155-105 option 2 not taken): FLP L1091-L1095 unchanged.
- Rebuilt nodes keep o3c's answer (Q-155-106 option 2 not taken): MF L576-L577.
- No hand-over field from CreateFunction for the body (3.1.5 not taken): no new pending field (FC diff).
- No marker read from the AST (`HoistingScope == null`): the lowering reads no `HoistingScope` (grep -rn over src:
  FLP L1093 and L1095 only, the pass's own copy).
- No `AstReduce` fix (outside the folder, 83a): no Ast file in paths.txt.
- No kind assert or push change at the 14 pushes (3.2 not taken).
- No internal constructor beside the public one (3.2 not taken): one root ctor, FFS L567.
- No lazy second pass (3.1.7 not taken): `MapFunctionScopes` deleted.
- No silent skip of a dynamic-function scope or a second scope (3.1.1 not taken): MF L480, L487, L500, L518, L527.
- No swap of the lexical collectors (3.1.8 not taken).
- No bridge, Ast, Frontend, test or project change (83a, 74a): every path inside the compiler folder.

## 5. Line numbers of the design read against o3c

Equal at o3c but for the drifts the actions log's READING line records: (d1) 3.3's "FastCompiler L192-194" for M4's
parse-goal site is the comment block, the parse is o3c L211-213; (d2) 3.1.2's "DeclarationsWalk.cs L4143-4150" (Merge)
is o3c L4141-4148; (d3) 3.1.8's "L416-435" begins at the collector's first line, L435 is the next method's. None
changes what src does.
