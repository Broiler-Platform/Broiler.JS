# Design check of commit 3c's candidate o3c (b1/c3c/src), written before mk-tree

Written 2026-12-15 at RB-15 (B1_STAGE=RB-15) by the source writer, after src's final bytes (2026-12-15T18:15:30Z) and
before any mk-tree, build or run. Read only: the files of src by grep -n and sed -n, R3's blobs (b1/c3c/read/r3, each
equal to its blob at f711a2b0) and b1/c3c/src-vs-r3.diff (8456eec5).

## 1. What governs

| Text | sha256 (8) | Where |
|---|---|---|
| design-3c (frozen, not edited) | a7e2a1fa | s155/rb14/design-3c.md |
| its corrections | (records) | ruling (lxxiv)(3): EE0072 at DeclarationsWalk L2096-2098; section 14 row R-1's "decision 14" reads decision 15; FDI step numbers edition only |
| session response, decisions 1-16 taken as recommended | 022be4f9 | s155/rb14/SESSION-RESPONSE-rb14-draft.md; ruling (lxxiv)(2) |
| owner answers | (records) | 134a (Q-155-99, option 1, "Model's declarations at 3c (Recommended)"), 135a (Q-155-100, "Own diag run (Recommended)"); records 601126b6 L1125-L1126 |
| rulings | (records) | (lxxiii)(2), (4)-(8); (lxxiv); records 601126b6 L1118, L1124 |
| allow draft (filed by the gated stage after its key-form check) | aaad611f | s155/rb14/allow-prev-3c.draft.tsv |

Under 134a the design's option 1 governs throughout: five declared paths (design 3.0), the composition built from the
model's Function scope for every function with a separate variable environment (3.2.2), V010 and vector ff4/0002 as
the two listed moves, 3d still moving every hoisting-list read (R-3c-8 to 3d's design).

## 2. Source identity

- src = R3 f711a2b0's blobs of the five paths (read/r3: CreateFunction.cs a11490ee, FastCompiler.cs 504a69ce,
  VisitBlock.cs f19ac034, ModelFacts.cs 4c1ac88e, Resolutions.cs 41423de4) with the edits the RB-15 log's READING line
  of 2026-12-15T18:12:58Z names, applied by one inline python3 -I -B heredoc at 18:15:30Z, each old text found exactly
  once (one block delete by an asserted line range): CreateFunction.cs 15, FastCompiler.cs 8, VisitBlock.cs 3,
  ModelFacts.cs 7, Resolutions.cs 1.
- Sums (src-sums-o3c.txt, -c OK 5): CreateFunction.cs 39468fa9, FastCompiler.cs 028dce04, VisitBlock.cs 4defa928,
  ModelFacts.cs ce8f092c, Resolutions.cs 25094aef.
- Diff against R3 (src-vs-r3.diff, diff -u): +51/-12, +19/-28, +25/-1, +98/-5, +3/-3 (CreateFunction, FastCompiler,
  VisitBlock, ModelFacts, Resolutions).
- Line ends (line-ends-o3c.txt 8b8674df): CRLF 1 (CreateFunction.cs L158 of R3) and 31 (FastCompiler.cs) as at R3, 0
  elsewhere, every CRLF line kept, BOM kept, final LF, no lone CR: RESULT OK.
- Declared paths: paths.txt (3e81cf4e), exactly design 3.0's five for option 1; deleted.txt empty. Every path is
  inside Broiler.JS/Broiler.JavaScript.Compiler/ (83a): no sixth path, nothing outside the compiler folder.
- Message: message-3c.txt (7d248740), design section 11 for option 1 with "answer 134a" filled and one paragraph naming
  the unlisted moves under 135a; trailers.txt (46abfaae, HASHCHECK OK) by cat, cmp-equal as the last two lines.

Line numbers below are src's (CF = Declarations/FastCompiler.CreateFunction.cs, FC = FastCompiler.cs, VB =
Statements/FastCompiler.VisitBlock.cs, MF = Syntax/FastCompiler.ModelFacts.cs, RES = Syntax/FastCompiler.Resolutions.cs);
"R3 L" is the line at f711a2b0.

## 3. Each design requirement to its code

### 3.1 FF1: strictness from the model (design 3.1; (lxxiii)(2); decision 4)

| Requirement | Code in src | R3 |
|---|---|---|
| FunctionParameterFacts gains IsStrict, copied once | MF L240-242 (constructor; parameter `isStrict` at L242), L265-267 (property), L369-371 (`facts.IsStrict` passed in MapFunctionFacts) | MF L237-260 |
| the program's IsStrict from the one ProgramNode entry, returned beside the map; a second throws | MF L331 (`out bool programIsStrict`), L335 (`bool? programStrictness`), L339-347 (`facts.Node is Lib.ProgramNode`; a second throws, L342-343), L376 (none throws; assigned) | MF L300 |
| the map keeps excluding the program | MF L349-350 (`is not (Lib.FunctionNode or Lib.StaticBlock)` after the program test's `continue`) | MF L306 |
| the constructor takes it from MapFunctionFacts (L211) | FC L218 `MapFunctionFacts(model, resolutions, out var programIsStrict)` | FC L211 |
| L232 keeps `isModuleCompilation \|\| forcedStrict \|\|` and replaces only the directive term | FC L241 `var isStrictProgram = isModuleCompilation \|\| forcedStrict \|\| programIsStrict;` | FC L232 |
| one facts read at the top of CreateFunctionCore, before L118, replacing ParameterNamesOf's lookup at L273 | CF L94 `var facts = FunctionFactsOf(functionDeclaration);` (before the scope push, CF L122); CF L279 `foreach (var parameterName in facts.ParameterNames)` | CF L118, L273 |
| L255 reads facts.IsStrict, the inherited term kept | CF L260-261 `inheritedStrictMode \|\| facts.IsStrict` (CF L259 `inheritedStrictMode = IsStrictMode \|\| forceStrictMode \|\| createClass` unchanged) | CF L254-255 |
| HasUseStrictDirective and IsUseStrictDirectiveLiteral deleted, with CI-25's forward-reference comment | FC R3 L468-494 removed (src-vs-r3.diff hunk at FC L465/L474): the two methods, the two comment lines L489-490 and one blank line; WrapInStrictMode now FC L477. grep -r of src: 0 hits of either name | FC L468-493 |
| no compiler-side strictness test left beside the model's | grep -r 'HasUseStrictDirective\|IsUseStrictDirectiveLiteral' src: 0 | 4 hits |

### 3.2 FF4 and reading (t): the separate variable environment (design 3.2; 134a option 1; decisions 5, 6)

| Requirement | Code in src | R3 |
|---|---|---|
| FunctionParameterFacts gains HasSeparateVariableEnvironment and SeparateVariableNames | MF L242 (parameters), L269, L275-277 | - |
| SeparateVariableName(Name, IsFunction) | MF L280-287 (`internal readonly record struct SeparateVariableName(string Name, bool IsFunction);`) | - |
| composition empty unless HasSeparateVariableEnvironment and Node a FunctionNode | MF L360-367 (`Array.Empty` by default; built only `if (facts.HasSeparateVariableEnvironment && facts.Node is Lib.FunctionNode)`) | - |
| the Function scope found by one lazy pass over model.Scopes (Kind Function, Node a FunctionNode), made only when such a function exists | MF L336 (`functionScopes = null`), L365 (`functionScopes ??= MapFunctionScopes(model)`), L380-396 (MapFunctionScopes: `scope.Kind != Sem.ScopeKind.Function \|\| scope.Node is not Lib.FunctionNode` skipped, keyed by the node's offset, a second throws); an if clause's implicit block (Kind Block) is not taken (risk 1) | - |
| declarations !IsLexical, Kind Var or Function, Name in ParameterNames; one entry per name; IsFunction when any is a function | MF L398-434: L410-413 (the three tests), L415-429 (one per name, source order), L428-430 (`names[index] with { IsFunction = true }`); a parameter named `arguments` is a parameter name, so it is included (3c-29) | - |
| the hand-over beside L403-406, the pattern of pendingAnnexBFunctionNames/pendingCreatedArgumentsHolder | FC L77-81 (field `pendingSeparateVariables` beside L75's); CF L413-420 (`functionDeclaration.Body is AstBlock && facts.SeparateVariableNames.Length > 0 ? SeparateVariablesOf(cs, ...) : null`, after the parameter list, CF L361-402, and right after the Annex B names, CF L410-412); CF L1012-1028 (SeparateVariablesOf: each name with cs's own parameter binding by TryGetOwnVariable; a miss throws) | CF L403-405 |
| the body block consumes the hand-over after the holder (L39-41), before the Annex B names (L43) | VB L49-50 (taken and cleared at once), after VB L39-41 and before VB L62 | VB L39-43 |
| a var starts at the parameter's value; a function declaration's binding starts undefined and takes its PostInit | VB L55-57: `isFunction ? scope.CreateVariable(name, null, newScope: true, initialize: true) : scope.CreateVariable(name, parameter.Expression, newScope: true)`; the seed is the binding's Init, emitted at the body block's top by Scoped (VisitProgram L18-21, unchanged), inside lambdaBody (CF L441), after bodyInits (CF L471) and the root's PostInitList (CF L475), at CF L480; a hoisted declaration's PostInit lands on the body binding found first by `previousScope.GetVariable` (CF L217, unchanged) | VB L206-211 (arrows: undefined) |
| `IsLexical = false` on the new binding | VB L58 | - |
| the skip tested FIRST in the hoisting loop body, before L69-70 and L82-107 | VB L86-89 (first statement of the loop body, VB L85); the holder's test now VB L93-94, the `var arguments` branch VB L106-134; helper CF L1030-1040 (IsSeparateVariableName, in CF for its StringSpan using; VB holds no using of that namespace) | VB L66-67 |
| L98 reads HasSeparateVariableEnvironment | VB L122-124 `if (FunctionFactsOf(rootFunction).HasSeparateVariableEnvironment)` | VB L98 |
| L101's lexical flag kept (R-3a-7 to 3e) | VB L127 unchanged: `scope.CreateVariable("arguments", parameterArguments.Expression, newScope: true)`, no IsLexical write | VB L101 |
| no new scope level between the root and the body block (CI-13) | the bindings are made in the body block's own scope (VB L19's push, unchanged); no Push added | - |
| the new binding a JSVariable cell outside the scalar and numeric tiers | CreateVariable with no type (JSVariable), never through the hoisting loop's tier decisions (skipped at VB L88) | - |
| cleared after the body (holder pattern) | CF L444 `pendingSeparateVariables = null;` beside CF L443's `pendingCreatedArgumentsHolder = null;` (R3 L428) | CF L428 |
| eval code's arm unchanged (decision 5) | FC L377, L408 `isDirectEvalCompilation && isStrictProgram`; CF L673 `isStrictEvalProgram = isDirectEvalCompilation && IsStrictMode`; now fed by the model's strictness through isStrictProgram | same |

### 3.3 FF6: kinds from the model (design 3.3; decision 8)

| Site (design) | Code in src | R3 |
|---|---|---|
| FunctionParameterFacts gains IsAsync, IsGenerator | MF L242, L271, L273, L371 | - |
| CF L332 `suspendable:` | CF L338-339 `facts.IsGenerator \|\| facts.IsAsync` | CF L332 |
| CF L461 | CF L477 `if (facts.IsGenerator)` | CF L461 |
| CF L502 | CF L518 `var block = facts.IsGenerator \|\| facts.IsAsync` | CF L502 |
| CF L521 | CF L537 `if (facts.IsGenerator)` | CF L521 |
| CF L526 | CF L542 `JSGeneratorFunctionBuilderV2.New(..., facts.IsAsync, ...)` | CF L526 |
| CF L536 | CF L552 `else if (facts.IsAsync)` | CF L536 |
| TryPlanScalarReplacement L1102-1103, its one caller L138 passing the flags | CF L142 (`facts.IsAsync \|\| facts.IsGenerator`), CF L1137 (`bool isAsyncOrGenerator`), CF L1148-1149 | CF L138, L1091, L1102-1103 |
| FC L691 | FC L673-674 `FunctionFactsOf(blockFunction) is { IsGenerator: false, IsAsync: false }` (the function was compiled by the statement's Visit earlier in VisitExpressionStatement (R3 L652), through CreateFunction's lookup, so the map holds it) | FC L691 |
| FC L768 | FC L751-752 `FunctionFactsOf(functionDeclaration) is { ... }` | FC L768 |
| FC L800 | FC L784-785 | FC L800 |
| FC L834 (already reads declarationFacts) | FC L819-820 `!declarationFacts.IsGenerator && !declarationFacts.IsAsync` | FC L834 |
| Resolutions.HoldsFrameBindings L677-678 | RES L677-678 `!facts.IsGenerator && !facts.IsAsync` (facts null for strict code, short-circuit first, as at R3) | RES L677-678 |
| not touched: jScript.IsAsync (a Script's or Module's top-level await) | FC L245, L456 unchanged | FC L236, L447 |
| left (R-3c-3, 3d): FastFunctionScope's constructor, the four statement visitors, NumericLoopPlanner | files not declared, unchanged | - |
| Kind part (R-3c-6, 3e): IsArrowFunction and class-kind reads | unchanged (e.g. FC L714, L824; CF L103, L108) | - |

After src, no AST `.Generator`/`.Async` kind flag is read in the five files (grep -rn: the four remaining `.Generator`
hits are FastFunctionScope.Generator, the scope's generator parameter, at CF L539, L555 and FC L444, L458).

### 3.4 FF2: the re-check (design 3.4; decision 9)

Nothing moved. HasSimpleParameterList stays read through the map (CF L1094; FC L715, L825; VisitIdentifier L628,
undeclared, unchanged); ParameterNamesContain (FC L861 at R3, now L845-847) unchanged; NumericLocalAnalysis's walk (R-3c-4)
and CollectDirectEvalParameterBindings (CF L981, R3 L965) unchanged.

### 3.5 What 3c keeps (design 3.5)

3a's walk, maps, holder cells (CF L425 unchanged), rule (b) and tail-call hold (CF L491, RES L675-680 with only the
kind reads changed); 3b's dispatch, fold, with route and Script aliases; the direct-eval overlay and capture; eval
code's copy-out; Execute's signature (DirectEvalSupport.cs undeclared, unchanged); every Annex B lowering (FC L714-721
and L824-827, the arrow proxy sites, unchanged: R-3c-7); the engine.

## 4. Each 'not taken' kept out

| Not taken (design / decision) | Kept out |
|---|---|
| `facts.IsStrict` alone at the function site (3.1; decision 4) | CF L261 keeps `inheritedStrictMode \|\|` |
| `model.Functions[0]` by position; `model.FactsOf(program)` (3.1) | MF L340: a type test on every entry; no FactsOf call added |
| the program's fact for eval code's arm (3.2.5; decision 5) | FC L377, L408 and CF L673 unchanged |
| reading 131a as the parameter environment of FDI steps 19-20 (1; decision 2) | nothing reads `!IsStrict && HasParameterExpressions`; 3a's FF5 boundary (CF L353-359) unchanged |
| Q-155-99 options 2 and 3 (arrows only; FF4 to 3d) (3.0, 3.2.3) | the composition is built for every FunctionNode with a separate environment (MF L363), not from VisitBlock's hoisting list |
| a bridge change; re-deriving the names from the AST (3.2.3) | the names come from the model's Function scope only (MF L398-434); nothing outside the folder changed |
| keeping L98's proxy; fixing L101's flag (3.2.4; decision 6) | VB L124 reads the model; VB L127 unchanged |
| switching the Annex B arrow sites at 3c (R-3c-7; decision 7) | FC L714-721, L824-827 unchanged |
| passing the facts to FastFunctionScope's constructor; the statement visitors at 3c (3.3; decision 8) | FastFunctionScope.cs and the visitors undeclared, unchanged |
| every IsArrowFunction read to `Kind == Arrow` at 3c (3.3; R-3c-6) | no Kind read added |
| replacing NumericLocalAnalysis's walk at 3c (3.4; R-3c-4) | undeclared, unchanged |
| correcting R-3c-1 at 3c (decision 11) | a single-environment arrow's composition is empty (HasSeparateVariableEnvironment false), so VB L230-237 makes its fresh body binding as at R3 |
| a new B-1 probe (decision 12) | none written |
| an Execute signature change (3.0 Unchanged) | DirectEvalSupport.cs undeclared |

## 5. Readings (recorded, none a deviation)

1. **Line-number drift only** (the RB-15 log's READING of 2026-12-15T18:11:28Z): design 3.1 item 3's "3a's holder
   (L411)" is R3 L410; 3.2.2's "hoisting loop (L62-L212)" is R3 L62-L215 (body L66-L214); 3.1's "ModelFacts L289-292" is
   the doc at L289-291 and the test at L306. design 3.2.2's "VisitCallExpression L880-887" (a [DIAG] rationale for
   3c-14) is CaptureWithFallbackBindings at R3; no code of 3c depends on it. No R3 code differs from the design's
   description.
2. **"Exactly one" ProgramNode entry**: the design says a second throws; src also throws on none (MF L376), the
   other half of "exactly one" (the model's Functions always hold the program first, SemanticModel L268-275).
3. **ParameterNamesOf (MF L453) stays, unread**: the design replaces its lookup at CF L273 with the one facts read and
   does not delete it; a private method draws no compiler warning (the compiler project sets no EnforceCodeStyleInBuild);
   left for the cleanup. Not taken: deleting it (a change the design does not state).
4. **CF L354 (R3 L347) keeps its own lookup** for sloppyFacts, as at R3: the design's "no lookup is added" counts the
   lookups (two per function at R3: L273 and L347; two at 3c: L94 and L354).
5. **The clear after the body** (CF L444) follows pendingCreatedArgumentsHolder's clear at R3 L428, the pattern the
   design names (3.2.2, "the pattern of pendingAnnexBFunctionNames and pendingCreatedArgumentsHolder"); VisitBlock clears
   the field when it consumes it (VB L50), so the second clear changes nothing where the body is a non-empty block, which
   it is wherever the composition is non-empty (a declaration is a statement).
6. **IsSeparateVariableName in CF** (L1030-1040), not VB: it names StringSpan (Broiler.JavaScript.Ast.Misc), which CF
   imports and VB does not; VB only calls it (L88). A lambda over the hoisted name in VB would allocate a closure per
   loop pass (a step-c cost); not taken.
7. **Comments**: every added comment names rows, commit 3c, reading (t), answers 134a and the ruling; none holds a
   `.cs:N`, a scratch path, a step, development or residual label (greps-v13.sh L22-23's patterns: 0 hits on the added
   lines) or a model identifier (0).
8. **Message**: design 11's text for option 1, "answer <Q-155-99's answer>" filled as "answer 134a", and one paragraph
   under 135a naming the unlisted moves no step input observes ("Apart from probe V010 and vector ff4/0002, no step input
   observes these changes, among them the separate bindings of arrows, generators, async functions, methods and
   constructors; they are named here, as answer 135a directs."). The subject is design 11's (107 columns).

## 6. Steps a-e, development and diag predictions (design 9, 7.4; 135a)

Unchanged from design 9 under option 1: a stop=0 note=1374 rows=213926; b stop=0 note=700 rows=107196; c stop=0
note=0 rows=7552 (a timing-only fail-then-pass is the 35c/73a stop, Q-155-101, pre-drafted at b1/c3c/q-155-101-draft.md);
d stop=0 note=191 rows=111716 with the two allow rows (V010-FF4, ff4/0002) against 3b; e 694/2102/5924 stop=0.
Development checks c3c-dev1..3 per design 7.4 (snippets-d-82 with expected 43e835d5 unchanged; b1probes-86 with
--b1-probes and 105a's five options, --commit-id 3c): all 82 snippets and 86 probes predicted at 3b's answers
(ff2-arrow-destructured EQUAL to the reference). c3c-diag-1 (135a, 128a's form, budget one): the 30 drafts at
rb14/snippets-3c (MANIFEST c31092f5) read by hand against node's answers (75a867ed); predicted node's answer on every
DECISIVE and EXPECT row and on 3c-06, 3c-14, 3c-25, 3c-29; 3c-19 `undefined:undefined` (the kept wrong answer, R-3c-1).

## 7. Result

No design deviation: every change is a design-3c 3.1-3.4 requirement under 134a's option 1, in the five declared paths,
all inside the compiler folder; every 'not taken' is kept out; the readings in section 5 are line-number drift or
fill-in inside the design's stated behaviour ((xli)(4)). No sixth path, no change outside the compiler folder, no
owner question. mk-tree may follow (by the stage's later step, after the pre-build review).
