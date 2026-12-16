# SJL-15.5 B-1 redo, stage RB-17: the design of commit 3d, declarations and scopes (a new text, written 2026-12-16)

## 0. What this text is [S]

- **Written on 2026-12-16** (stage RB-17, paper only) under the owner's answers 131a ("3d declarations and scopes"),
  132a with reading (u) (the correspondence table governs which rows commit 3 owes), 87a's standard (a fresh, reviewed
  paper design with predictions from the real populations before any gated run), 90a ("3c and later keep the 35c/73a
  stop"), 105a, 134a, 135a and 136a ("for commit 3c only ... 3d-3g keep 90a's end (no leniency)"). It is the first design
  of 3d [inference: no 3d text is known; re-plan 1.2]. It was written **after SJL-15.5 runs were seen** (3a's, 3b's and
  3c's gated steps, RB-6c to RB-16b). Section 14 is left for the fixer.
- **Inputs** (read whole or in the parts named): the records `sjl-rest2/common-rules-1118-reconstructed.md`
  (`60eca314`; 59b, 74a, 79a, 83a, 87a-136a verbatim; readings (p), (s), (t), (u); rulings (xl)-(lxxviii)); the re-plan
  `s155/rb13/replan-b1c2b-2026-12-15.md` (`c1169db4`; 3.2 L226-L252, 4, 5.1, budgets item 6 L575-L582); the model
  `s155/rb14/design-3c.md` (`a7e2a1fa`) and its package; how 3c was carried through (`rb15-wf-output.md`,
  `b1/c3c/design-check-o3c.md`, `b1/c3c/rescan-o3c.md`, `rb16-wf-output.md`, `rb16b-wf-output.md`,
  `b1/notes/RB-15-report.md` `f2292dd2`); `rb8/carried-items.md` (`70fac28f`, CI-16 L313-L320); the three RB-17
  readers' findings (rows and model; code sites; tests and moves; scratch under `rb17/work/read-*`); the correspondence
  rows at Broiler.JS `18345e2b` (`correspondence.tsv` `e989ee08`); code at **o3c** `d34e5279` (the worktree
  `/home/user/js-sjl155`, HEAD = o3c, clean; read with `git show`/`git grep`, `GIT_OPTIONAL_LOCKS=0`); the library
  in-tree at `Broiler.ECMAScript/Broiler.ECMAScript.Frontend` (no package pin; a ProjectReference; byte-identical between
  `159fd811` and o3c, rows-and-model reader); the step-b tool `docs/evidence/sjl-12-001/tools/parse-corpus/` at
  `18345e2b` (README L59-69, L191-215; `Entries.cs` L136-191); v13 read only (`spec-v13.md`, `lib-v13.sh` L290, L335,
  L366-367); `b1/c3c-g` (3c's gated folder: SUMMARY lines, `allow-prev.txt`, `d/probes-b1.txt`, `d/check-step.txt`).
- **Tags** as design-3c 0 uses them: `[code]` read at o3c `d34e5279` (`C/` = `Broiler.JS/Broiler.JavaScript.Compiler/`,
  `P/` = `Broiler.JS/Broiler.JavaScript.Parser/`, `F/` = the Frontend); `[RECORDED]` a record's answer with file:line;
  `[scan]` this stage's scans (`work/design/scan3c-design.js`, revision 3 byte-equal to rb14's `1ed1a824`; the tests
  reader's `work/read-tests-and-moves/scan3d.js` `f1ed9a99`; `work/design/cross_ci_3d.py`); `[oracle]` node v22.23.5
  (`/opt/node22/bin/node`, `work/design/run-node.js` byte-equal to rb14's `25545466`); `[spec]`; `[inference]`; `[open]`;
  `[LOST]`; `[S]` a session point with its alternative not taken.
- **Status.** The designer's draft (`30ff2e0f`, kept in `rb17/work/pre-fix-rb17/`) as revised by RB-17's fixer after
  four review lenses (model soundness, predictions, records, feasibility); section 14 lists every change. No candidate
  exists; nothing was built or run but node v22.23.5 and `python3 -I -B` (Python 3.13.18) under `rb17/work/`.
  Owner-reserved points are drafted as questions in section 12 from **Q-155-102** (NEXT_Q; Q-155-102 to Q-155-106);
  nothing is asked, admitted or decided. The draft snippets
  (`snippets-3d/`) are not in `b1/inputs`, `b1probes` or v13. No model identifier or e-mail address appears in this
  package; the message draft carries a placeholder for its trailers.

## 1. What binds commit 3d

**The family and its rows** [RECORDED]. 131a (records L1119, VERBATIM in part): "3d declarations and scopes ... Any
unlisted answer change stops to you. ... The timing step has no leniency from 3c on, so at least one timing stop is
likely." Under 132a and reading (u) (records L1120, L1122) field 5 of the correspondence table governs. Its rows (corr
`18345e2b`; fields row | COL | fact | class | commit that moves it | check | expected | flagged):

- **SC1** (L7): "SC1 | :38 | Scopes and their kinds | Same | 3 (the lowering reads Scopes/ScopeOf/ParentOf/ScopeKind;
  RN-code 1.2), 4-9 (lowering on the shared tree) | TOOL P/K outcomes and parser-sha256 against the reference; CS (all 19
  classes) | no move | -".
- **SC2** (L8): "SC2 | :39 | The with scope, the eval scope, a class body's scope, function-body separation | Same, but
  for FF4's separation | 3 (with, eval, class-body and body-separation kinds from the model) | probes V009-V011, V018,
  V019; CS Issue914ArgumentsParamVarEnvTests, Issue828WithClosureUnscopablesTests, Issue921EvalWithOrderingTests; vectors
  semantics/scopes | no move, but FF4's separation: C1 FF4 (C1T:20), listed under FF4 | -".
- **DE1** (L9): "DE1 | :40 | Lexical declarations of a statement list | Same | 3 (Scope.Declarations in source order
  replaces the HoistingScope reads, RN-code 1.2 DE1) | TOOL P/K and parser-sha256; CS BlockScopedVarNumericLocalTests,
  Issue650ForLoopScopeTests | no move | -".
- **DE2** (L10): "DE2 | :41 | Var-scoped declarations of a hoisting scope | Same | 3 (as DE1) | as DE1 | no move | -".
- RS1 (L19) is read for its "4-9 (storage stays the lowering's)" only: "3 (Resolve(Identifier/BindingIdentifier) replaces
  GetVariable/TryResolveBinding), 4-9 (storage stays the lowering's) | TOOL K; CS CaptureLayoutTests,
  CapturedNumericLocalTests, CapturedScopeCallbackTests | no move". Its commit-3 half is 3b's and 3g's (re-plan 3.5).

Every CS class named exists at o3c [code: `git grep 'class <name>'`, rows-and-model reader]. **Field 7 says "no move" for
all four rows**; SC2's FF4 separation moved at 3c (V010, `ff4/0002`) and is done. So **any move at 3d stops** (131a;
re-plan 3.2 "Expected step moves. None in field 7").

**RN-code 1.2** [scan + open]: SC1 and DE1 cite "RN-code 1.2" (a code reader note). No file holding it was found:
`git grep -lE 'RN-code|1\.2 DE1' 18345e2b -- docs` hits only the table itself, and a scratchpad search hits only two
copies of the table (rows-and-model reader). It is recorded as **not located** (R-3d-7); the binding list of sites is the
re-plan's 3.2 and this design's 3.0, re-derived at o3c. *Not taken:* marking it [LOST] (no record says it was written).

**Readings and rulings** [RECORDED]: reading (s) (12-06 L53, copy `rb17/work/read-rows-and-model/dr-2026-12-06.md`
`11db6409`): commit 3 is read as consecutive commits 3a, 3b, ... one row family each. Reading (t) (12-06 L53): "commit 3's
SeparateVariableParameterNames is read as a composition of FF4, DE2 and FF2, since the model has no var-name fact for it
to compute a second time". 134a (records L1125): "3d still moves every hoisting-list read ... R-3c-8 goes to 3d's
design". 3d moves every hoisting-list read **of the lowering**; one read in the folder is not the lowering's, the
for-loop pass's copy of a source body's list into its output tree (ForLoopPreparation L1003-1005), which step b dumps
(3.1.6). Whether that copy is a "hoisting-list read" in 134a's sense, and so whether it may stay past 3d, is the
owner's (an answer read one way or the other after runs were seen): **Q-155-105** [S, drafted, not decided]. (lxxiii)(4) budgets "compile <=6, development <=3, diag 0, modules 0"; (5) the 35c/73a stop question
pre-drafted; (7) "every 3x paper check rescans all four" (CI-11..CI-14); (8) CI-25's placements kept. (xlix): a commit's
unspent checks do not carry (3c's leftover, compile 5, development 2, diag 0, modules 0, is closed). 74a: no Frontend
change; 83a: a fix outside the compiler folder goes back to the owner. 94a: a snippet a commit moves stops step d; 98a: a
move against the previous commit is allowed only when admitted against the reference and predicted in an allow file
written before the first gated step. **105a** (records L975): "reads ff2-arrow-destructured against the reference's
answer at every commit ... any other move stops; ff2-arrow-destructured is recorded as a base-engine residual ... for
later work". **90a** (records L927): "3c and later keep the 35c/73a stop"; **136a** (records L1131): "for commit 3c only
... 3d-3g keep 90a's end (no leniency)"; `lib-v13.sh` L335 `STEPC_OWNER_IDS="3c"`, L366-367 refuse any other id [code].

**The step inputs as listed** [RECORDED, brief and records L1133]: B1_PROBES `b1probes-86`, B1_SNIPPETS `snippets-d-82`
(`s155/b1/inputs`), `$REF` `s155/ref` (MANIFEST `93158930`), admit `fec84c53`, B1_LIST_SHA256 `512ac15c...8111`; previous
gated commit 3c, A3_PREV `b1/c3c-g` (label map `c9f5ff20`: c -> c-35c; `c-35c/rows.tsv` `94df923a`, the full 7552-row
population); commit id 3c. **3d's parent is o3c directly** (re-plan 4, ruling (lxxiii)(1)): no docs-only commit between
(`DOCS_HOP_ONE_IDS="3c"`, lib L290, so a docs hop before 3d is refused); 3d is in B1REF_COMMIT_ORDER (spec L725, in
L722-726).

**Finding that shapes the design** [code]: the bridge builds every `HoistingScope` list from **the same `Scope`
instances** the model exposes (`F/SemanticModel.cs` L259-266: "those of DeclarationTables.Scopes, the same instances")
through five projections (`P/Bridge/BridgeScopes.cs` L42-86, L232-264): (P1) a node's first scope, only scopes that
declare a name (decision B8); (H1) `Import` and `ExportDefault` dropped; (H2) for the `Function` scope of a **non-arrow**
`FunctionNode`, every non-lexical declaration whose name is a parameter's dropped; (H3) each name once, at its first
occurrence, in source order; (H4) the name as the source spells it (`NameSpan`: the source span where it equals the name,
else the cooked name). `Scope.Declarations` itself is lexical plus var-scoped, sorted by binding offset and **not**
deduplicated (`F/DeclarationsWalk.cs` L4143-4150). So a compiler list built from `model.Scopes` with H1-H4 is **equal by
construction** to today's at every site the bridge built, and 3d moves no answer, except where it chooses to fix R-3c-1
(H2 widened to arrows; section 12, Q-155-102). One exception to "every site" was found at review: blocks, switches and
function bodies that the AST's `AstReduce` rebuilds inside a for-loop head carry no bridge list today, and an offset or
body lookup would give them the model's; 3d keeps them listless through a record of the rebuilt nodes (3.1.5, R-3d-8,
Q-155-106 for the alternative). Without H3, `var f; function f(){}` would call `CreateVariable` twice; without H2,
R-3c-8(a) moves (node `5`, `function` for those shapes, rows-and-model reader's oracle).

## 2. The rows 3d implements, and what it leaves [S]

| Row | What 3d takes | Model members read | Lowering sites [code at o3c] | Expected (field 7) |
|---|---|---|---|---|
| **DE1, DE2** | every lowering read of `AstBlock.HoistingScope`/`AstProgram.HoistingScope`/`AstSwitchStatement.HoistingScope` reads a compiler-owned list built once from the model's declarations (H1-H4), keyed by scope kind and node offset; the composition of 3c (reading (t)) read from the same pass | `SemanticModel.Scopes`, `Scope.Kind`, `Scope.Node`, `Scope.Declarations` (`Name`, `Kind`, `Node`, `IsLexical`), `FactsOf(FunctionNode).ParameterNames`, `FunctionNode.IsArrow` | VisitBlock L18/L81; VisitProgram L103/L154; VisitSwitchStatement L40; CreateFunction L990-992; VisitCallExpression L806; FastCompiler.cs L308-321, L1010; the lowering's read of ForLoopPreparation's per-iteration block | no move (by construction) |
| **SC1** (commit-3 cell) | the lowering's scopes find their declarations by the model's `ScopeKind` (Script/Module, Function, StaticBlock, Block, Switch) and node, read once over `Scopes`; FF6's left reads at the scope pushes (R-3c-3) from the facts | `Scopes`, `ScopeKind`; (ScopeOf/ParentOf already read since 3a/3b: Resolutions L323, L368, L379; ModelFacts L194) | the 14-push inventory (3.3); FastFunctionScope ctor L572/L581/L587; VisitIfStatement L18; VisitTryStatement L19; VisitReturnStatement L20; VisitProgram L54; NumericLoopPlanner L41 | no move (by construction) |
| **SC2** (rest) | nothing new at 3d: the with and class-body kinds are read since 3a/3b, FF4's separation moved at 3c, and the eval scope's kind (the eight `isDirectEvalCompilation && <scope>.Function == null` tests) is placed at **3g** with R-3d-4, because reading the program's `EvalCode` kind may be "reading the compile's goal" in 118a's sense (3.3) | - | none at 3d (the eight tests at 3g: VisitProgram L158, L307; VisitBlock L136; VisitSwitchStatement L60; VisitVariableDeclaration L43; FastCompiler.cs L740; VisitIdentifier L471; Resolutions L607) | no move |

**Left** [S]: the AST lexical-name collectors (R-3d-2, commits 4-9); push decisions where the model's scope and the
lowering's push differ harmlessly (R-3d-3, storage, SC1's "4-9"); SC2's eval-kind tests, all eight (R-3d-4, 3g, with
118a's goal question and CI-1/CI-2); the pass's own copy of the bridge list into its output tree (ForLoopPreparation
L1003-1005; R-3d-5, kept to commit 10 under Q-155-105's recommended option, else stopped at 3d); the listless rebuilt
nodes of the for-loop head (R-3d-8; AstReduce is outside the folder); the bridge's computation itself (outside the folder, 83a; commit 10,
"bridge out", corr L3); R-3c-1 (under Q-155-102's recommended option 1: R-3d-1, 3e); Annex B aliases
(`AnnexBFunctionNames`, AB1's rest, 3e: a block function's var-scoped alias is in no `Declarations`,
`F/DeclarationTables.cs` L215-227); the with and class-body kinds (already read: Resolutions L174, ModelFacts L194-202;
re-plan 3.2 "3d does not take them again"); FF4's separation (3c).

## 3. The change

### 3.0 Files (declared for the path guard; all inside the compiler folder) [S]

| # | File | Change |
|---|---|---|
| 1 | `C/Syntax/FastCompiler.ModelFacts.cs` | new `MapScopeDeclarations` (one pass over `model.Scopes`: the program list, the body lists, the block and switch lists, and the Function scopes the composition reads; 3.1); `MapFunctionFacts` takes that pass's Function scopes in place of the lazy `MapFunctionScopes` (deleted); `BodyDeclarationsOf`, `BlockDeclarationsAt`, `SwitchDeclarationsAt`, and one `DeclarationsOf(AstBlock)` helper that tests the rebuilt-node record first (3.1.5); **`ParameterNamesOf` deleted** (fix SI-3) |
| 2 | `C/FastCompiler.cs` | fields for the index, `programDeclarations` and the for-loop pass's record; constructor calls `MapScopeDeclarations` before `MapFunctionFacts` (L218); L230 calls the recording form of the for-loop pass; L234 and `EvalArgumentsWriteScan.Finds` (L1008-1018) read `programDeclarations`; the host filter (L308-321) filters `programDeclarations` and no longer writes `jScript.HoistingScope` |
| 3 | `C/Statements/FastCompiler.VisitBlock.cs` | L18 reads the block's list through `DeclarationsOf` (3.1.5) |
| 4 | `C/Statements/FastCompiler.VisitProgram.cs` | L103 reads `programDeclarations`; L54 reads the scope's `IsAsyncFunction` (R-3c-3) |
| 5 | `C/Statements/FastCompiler.VisitSwitchStatement.cs` | L40 reads `SwitchDeclarationsAt` (or empty for a rebuilt switch) |
| 6 | `C/Declarations/FastCompiler.CreateFunction.cs` | L122 passes `facts.IsGenerator`/`facts.IsAsync` to the scope by name (R-3c-3); `CollectDirectEvalParameterBindings` (L981-1009) reads `DeclarationsOf(body)` (no longer static); **L354 `isStrictFunction ? null : facts`** (fix SI-3); L644 passes the facts' flags to `NumericLoopPlanner.TryCreate` |
| 7 | `C/Expressions/FastCompiler.VisitCallExpression.cs` | L806 reads `DeclarationsOf(s.Function.Body)` |
| 8 | `C/ForLoopPreparation.cs` | a recording entry beside `Prepare` (signature and output unchanged); the per-iteration record and the rebuilt-node record (L933, L960); `CombineHoisting` made `internal static` for the lowering; **CI-16** (L17) and the remarks (L70-77) |
| 9 | `C/Scope/FastFunctionScope.cs` | the root constructor takes `isGeneratorFunction`/`isAsyncFunction` (appended, optional) in place of `fx?.Generator`/`fx?.Async` (L572, L581, L587); properties `IsGeneratorFunction`/`IsAsyncFunction`, copied by the block constructor (L630ff) |
| 10 | `C/Statements/FastCompiler.VisitIfStatement.cs` | L18 reads `scope.Top.IsGeneratorFunction` |
| 11 | `C/Statements/FastCompiler.VisitTryStatement.cs` | L19 the same |
| 12 | `C/Statements/FastCompiler.VisitReturnStatement.cs` | L20 reads `IsAsyncFunction && IsGeneratorFunction` |
| 13 | `C/NumericLoopPlanner.cs` | `TryCreate(function, isGenerator, isAsync)`; L41 tests the passed flags (the stated defence kept) |

**Declared list amended at review** [S]: 13 files, not 14. `C/Statements/FastCompiler.VisitVariableDeclaration.cs` is
no longer declared, because its only change was SC2's eval-kind test at L43, now placed at 3g (3.3); VisitProgram L158,
L307, VisitBlock L136, VisitSwitchStatement L60 and FastCompiler L740 are unchanged for the same reason. The path guard
needs "N changed, N declared", so **any later change to this list (in review or in development) is a design amendment
that re-states the declared list before mk-tree** (feasibility lens).

**Unchanged** [S]: `DirectEvalSupport.cs` (its `Prepare` call L758 keeps the two-argument form; its tree's
`HoistingScope` is never read, `git grep`: 0 hits), `VisitIdentifier.cs`, `Resolutions.cs`,
`VisitVariableDeclaration.cs`, `Parse.cs`, `CreateClass.cs`, `VisitFor.cs`, `VisitUnaryExpression.cs` (CI-11's site);
nothing outside the folder (`P/Bridge`, `Broiler.JavaScript.Ast` whose `AstBlock.HoistingScope` field and `AstReduce`
stay, the Frontend, the engine, tests, projects). A bridge or AST change is the owner's (83a, 74a).

**Comments** [code + S]: new and reworded comments (the pass, the records, CI-16's remark) cite rows, answers and readings
as 3c's do, and **never** a residual label (`R-3d-1` .. `R-3d-8`, `R-3c-n`), a step label (`c-35c`), a `b1/` path or a
`<file>.cs:<line>` reference: `greps-v13.sh` L20 (`LABELS`, `CSN`) fails any added line and any comment line in the
folder that carries one (feasibility lens).

**Size** [inference]: about +320 to +450 / -80 to -130 lines in 13 files (DE with the two records about +230 to +330 /
-60 to -90; R-3c-3 about +30 to +50 / -15; SI-3 and CI-16 about +5 / -15). 3c changed 5 files by +223/-55 (records L1127)
at this codebase's comment density, so the lower end is likely low; 3d stays below 3a (12 files, +1239) and 3b (6 files,
+856). **One commit** [S]: the work splits cleanly into (A) DE1/DE2 with SI-3, CI-16, (t) and (B) SC1 with R-3c-3, but
(B)'s files barely overlap (A)'s and every edit is equal by construction, so the size is review effort, not risk;
splitting would read 131a's "3d = declarations and scopes" (one commit) differently and change v13's order and ids,
which is the owner's. *Not taken:* a split question to the owner; deferring R-3c-3 (it was placed here, records L1124).
**Staging** [S]: (A) then (B) happens only in the implementer's `src`; a compile check may build a partial tree, but D1
runs on the full 13-file candidate (mk-tree's sums file and the path guard need exactly the declared paths), so D2 and D3
stay free for revisions.

### 3.1 DE1 and DE2: the declarations from the model

#### 3.1.1 The pass [code + S]

`MapScopeDeclarations(model, code)` runs in the constructor right after the parse (before `MapFunctionFacts`, L218), one
pass over `model.Scopes` (source order of node start, parent before child; `SemanticModel.cs` L259-266). For each scope
it takes, by `Scope.Kind`:

| Kind | Node | Key | Kept in |
|---|---|---|---|
| `Script`, `Module` | `ProgramNode` | (one; a second throws, as 3c's program-strictness entry does; **none also throws** after the pass, as `MapFunctionFacts` does for a missing program entry) | `programDeclarations` |
| `Function` | `FunctionNode` only (`scope.Node is FunctionNode`, as `MapFunctionScopes` filters today, ModelFacts L388); a `Function` scope on a `ProgramNode` (a dynamic-function goal, `DeclarationsWalk.cs` L1387-1389) throws with a message | node offset | `bodyDeclarations` (and `functionScopes` for the composition, 3.1.4) |
| `StaticBlock` | `StaticBlock` only (`scope.Node is StaticBlock`; any other node throws) | node offset | `bodyDeclarations` |
| `Block` | `BlockStatement`, or an if-clause `FunctionDeclaration` (its implicit block, `DeclarationsWalk.cs` L3188-3198) | node offset | `blockDeclarations` |
| `Switch` | `SwitchStatement` | node offset | `switchDeclarations` |
| `Parameters`, `FunctionName`, `For`, `Catch`, `ClassBody`, `With` | - | - | not kept: the bridge gives them no list (rows-and-model reader: HoistingScope is attached at five sites only, `BridgeTreeBuilder.cs` L71-78, L271, L320-327, L453; `BridgeTreeBuilder.Functions.cs` L112, L410-414) |

A scope with no declaration is not kept (B8's rule, `BridgeScopes.cs` L50-58: "a source of millions of empty blocks"); a
lookup that misses answers `Sequence<StringSpan>.Empty`, as `Hoisting` does for an empty or missing scope (L234-235).
**The key is (kind, offset)** [code]: one offset can hold a function's `FunctionName`, `Parameters` and `Function` scopes
(`DeclarationsWalk.cs` L2072, L2077, L2116), and an if-clause's `Block` scope shares its offset with its function's
(`BridgeScopes.cs` L53-58); the Script scope can share offset 0 with a leading block, for or switch. Separate maps per
kind make offset alone a sufficient key within a map: no two `Block`, two `Switch`, or two `Function`/`StaticBlock`
scopes start at one offset (each node gives one scope, `BridgeScopes.cs` L53-58; a `BlockStatement` starts at `{`, an
if-clause block at `function`, a static block at `static`, a function at its own first token). A second scope at one key
**throws**, as `MapFunctionScopes` and `MapFunctionFacts` do (3c, ModelFacts L392, L373): one site must never read
another's declarations [S; risk 3 in section 13]. *Not taken:* keeping the first silently (the bridge's own fall-back,
never reached, L60-68); indexing every scope (B8's memory cost). **The node guards** [code + S] (model-soundness and
feasibility nits): the compiler parses only the Script, Module and Eval goals (FastCompiler L211-213, Parse.cs L43-47),
so a `Function`-kind scope on a `ProgramNode` and a missing program scope cannot occur today; the guards make either a
clear compile-time throw instead of a key collision at offset 0 or a silent empty program list. *Not taken:* skipping
such a scope silently.

#### 3.1.2 The projection (H1-H4) [code]

For each kept scope, its list is `Scope.Declarations` in order with: (H1) `BindingKind.Import` and `ExportDefault`
skipped; (H2) the parameter screen of 3.1.4; (H3) each name once, first occurrence kept, with one
`HashSet<string>(StringComparer.Ordinal)` per scope; (H4) the name as `BridgeScopes.NameSpan` gives it: `new
StringSpan(code.Source, span.Offset, span.Length)` where the source at the binding's span equals the name ordinally, else
`new StringSpan(name)`. The compiler's `code` is the `StringSpan` the parse was given, and the bridge's
`BridgeTokens.Source` is that span's string (`FastCompiler.Parse.cs` L39, L57: `new BridgeTokens(span)`), so the
offsets agree [code + inference, high; checked at the first compile check]. `StringSpan` equality and hash are by ordinal
content (`StringSpan.cs` L118, L206, L275), so H4 matters for identity only (escaped names, `3d-26`). A list holds
`StringSpan`s and strings copied from the model, no library object (reading (i), ModelFacts L27-31). The library objects
the pass holds (`functionScopes`) are dropped when the constructor returns.

#### 3.1.3 The program list, the host filter and the eval scan [code]

- `programDeclarations` replaces `jScript.HoistingScope` everywhere: `EvalArgumentsWriteScan.Finds(jScript,
  programDeclarations)` at L234 (before the host filter, as today), the host filter at L308-321 (it filters
  `programDeclarations` into a new list, the same loop, and `jScript.HoistingScope` is no longer written), and VisitProgram
  L103 (a plain read: the `ref` was never written there).
- The Function constructor's parameters reach the program as `argsList`; the filter at L308-321 drops a program name
  equal to one (the second R-3c-8(a) site: `3d-23`, no gated input covers it [scan, tests reader]). Unchanged.

#### 3.1.4 The parameter screen (H2), R-3c-8 and R-3c-1 [code + oracle + S]

H2 is applied to a `Function` scope whose node is a `FunctionNode`: a declaration with `IsLexical == false` whose name is
in `model.FactsOf(node).ParameterNames` is skipped, **for non-arrow functions only** (`!FunctionNode.IsArrow`), exactly
the bridge's rule (L237-239, L247-248). This is **R-3c-8** discharged:

- **(a)** a single-environment non-arrow function's body `var` or top-level function of a parameter's name gets no body
  binding: the name is not in the list, so VisitBlock L230-236 never makes one; the model says such a var "creates no
  binding and is that parameter's binding" (`SemanticModel.cs` L1210-1216). Inputs: probes `ff2-class-ctor-destructured`
  3, `ff2-destructured-shadow-function` "function", `ff2-destructured-shadow-var` 4, `ff2-method-destructured` 2,
  `ff2-rest-shadow-var` 3, `ff2-setter-destructured` 8 (MATCH at 3c, `b1/c3c-g/d/probes-b1.txt`), vector `ff4/0004` 3
  [RECORDED]; step c's tests holding the shape (PSV) in their source strings [scan, predictions lens
  `work/review-predictions/r2/cs-asv.txt` `dc6d8db2`, C# string literals of the Compiler, Integration, Parser, Modules and
  Portable test projects at o3c]: `ScalarParameterTests` L115, L116, L118 (among them
  `AParameterWithNoCellStillBehavesLikeABinding`), `Issue845FunctionTests` L24-26 (`BodyFunctionDeclarationOverridesParameter`,
  15 rows in `c-35c`), `Issue695Tests` L233 (63 rows), `Track1LanguageTests` L379 (106 rows),
  `Phase5AdvancedExecutionTests` L107, and the bridge-only `SharedSyntaxBridgeTests` L49 and L51 (they compare the old
  parser's lists with the bridge's, which 3d does not change).
- **(b)** 3c's skip (VisitBlock L86-89) stays **first** in the loop, before the holder's `arguments` (L93-94) and the
  `var arguments` branch (L106-134); with H2 kept, a separate-environment non-arrow function's names stay out of the list
  as today, so the skip fires for arrows only, as at 3c.
- **(c) R-3c-1** (design-3c L490): an arrow is not screened, so a single-environment arrow's body var of a parameter's
  name keeps its fresh binding (`ff2-arrow-destructured` `undefined`, node `5`; DIAG `3c-19` `undefined:undefined`, node
  `5:6`, records L1127). Screening every single-environment function by the model (`!HasSeparateVariableEnvironment`, the
  model's own rule) corrects it and **moves** that probe, which 105a reads against the reference ("any other move
  stops"). The design is written for **Q-155-102 option 1** (keep the bridge's rule; R-3d-1 placed at 3e); option 2 is one
  condition in `MapScopeDeclarations` (screen when `!fn.IsArrow || !facts.HasSeparateVariableEnvironment`), no other
  file of the compiler, but it needs v13 changes before 3d's D1 (section 10): a dated text re-reading 105a from 3d, the
  B1REF list's rows for the probe, and a change to the frozen "written before commit 1" proof that run-step (L108-110,
  stop 91) and devcheck apply to that list (spec 2.6 item 3, N-33/N-34), which is owner-reserved. No admit row and no
  allow row: under `--b1probe-rule manifest` the `d|b1probe` rows are left out of both comparisons (check-step-v13.py
  L34-37, L861, L981; a move is an INFO line, L929-933), as `blockargs-arrow-non-simple-after` showed at 3a
  (`b1/c3a-r/d/check-step.txt` L262, L275, L285; no allow row; `admit-v13.tsv` holds no b1probe row) [code + RECORDED,
  predictions and feasibility lenses]. The one gated input holding ASV in the C# test sources is
  `SharedSyntaxBridgeTests` L50 (`(a) => { var a; var b; }`), a bridge-only test 3d does not touch [scan, `cs-asv.txt`].

*Not taken:* reading `IsArrowFunction` from the AST for the screen (the model's `FunctionNode.IsArrow` is at hand in the
pass; R-3c-6's AST reads stay for 3e); H2 applied to the separate-environment functions' composition (3c's composition
reads the raw scope, 3.1.7).

#### 3.1.5 Which list a lowering site reads [code + S]

| Site | Today | At 3d |
|---|---|---|
| VisitBlock L18, a function's body (also a static block's) | the bridge's list on the body block (keyed by the `FunctionNode` / `StaticBlock`, `Functions.cs` L112, L413) | `ReferenceEquals(block, this.scope.Top.Function?.Body)` (the test L192 already makes) -> `BodyDeclarationsOf(function)`: `bodyDeclarations[function.Start.Span.Offset]` (the body `AstBlock` starts at `{`, `Functions.cs` L104-118, so the function's own offset is the key, as `FunctionFactsOf` keys it, ModelFacts L480-487) |
| VisitBlock, the for-loop pass's per-iteration block | `CombineHoisting(loop names, source body's list)` written at ForLoopPreparation L1001-1005 | the per-iteration record (3.1.6): `CombineHoisting(record.LoopNames, record.BodyOffset >= 0 ? BlockDeclarationsAt(record.BodyOffset) : null)` |
| VisitBlock, any other block | the bridge's list on a `BlockStatement` (L271) or on the synthetic if-clause block (L320-327) | `BlockDeclarationsAt(block.Start.Span.Offset)` (the `Block` map); a miss is the empty list |
| VisitSwitchStatement L40 | the switch's list (L453) | `SwitchDeclarationsAt(switchStatement.Start.Span.Offset)`, or the empty list for a rebuilt switch |
| VisitProgram L103 | `program.HoistingScope` | `programDeclarations` |
| CreateFunction L990-992 | `body.HoistingScope` (non-arrow) | `DeclarationsOf(body)` (the body of the function being created: `BodyDeclarationsOf(functionDeclaration)` unless rebuilt) |
| VisitCallExpression L806 | `s.Function is { IsArrowFunction: true, Body: AstBlock { HoistingScope: { } } }` | `s.Function is { IsArrowFunction: true, Body: AstBlock b }` and `DeclarationsOf(b)` holds `arguments` (empty for a rebuilt body, as the null list is today) |
| FastCompiler L1010 | `program.HoistingScope` | `programDeclarations` (passed in) |

All the block rows go through one helper, `DeclarationsOf(AstBlock block)`, tested in this order: (1) the block is in
the pass's rebuilt-node record -> the empty list (below); (2) the block is the current function's body (the reference
test) -> `BodyDeclarationsOf`; (3) the block is a per-iteration block in the pass's record -> the composed list; (4)
else `BlockDeclarationsAt(offset)`. VisitSwitchStatement tests (1) for the switch, then `SwitchDeclarationsAt`.

**The synthetic blocks that must read as empty** [code]: the using-loop wrapper (ForLoopPreparation L275, at the for
statement: the `For` scope's offset, not in the `Block` map), the labelled wrapper (L410, at the label), the try and
finally bodies of a let loop's copy-back (L895-896, at the head declaration) carry no list today and miss every map at
3d. None starts at a `{` of a `BlockStatement`, at an if-clause
`function` or at `switch` [code: `git grep 'new AstBlock('` in `C/` and `P/`: L275, L410, L895, L896, L990 and the
bridge's L269, L322, `Functions.cs` L110, L411]. *Not taken:* a hand-over field from CreateFunction for the body (as
`pendingSeparateVariables`): the reference test is already made, needs no clearing, and an empty body (VisitBlock L13-14
returns before any hand-over is consumed) cannot leak a list to the next block.

**The nodes the AST rebuilds** [code; model-soundness lens, should-fix]: that audit missed the Ast assembly.
ForLoopPreparation L933 and L960 call `AstIdentifierReplacer.Replace(test, changes)` and `Replace(update, changes)` (a
const C-style head with a test; a let head's update with no closure; the only `AstIdentifierReplacer` calls in the
compiler, `git grep`). `AstReduce` (`Broiler.JavaScript.Ast/AstVisitor.cs`) rebuilds every node on the path to a
replaced identifier and descends into function expressions: `new AstBlock(block.Start, block.End, list)` (L253), `new
AstFunctionExpression(Start, ..., body)` (L394), `new AstSwitchStatement(Start, End, target, cases)` (L484), and the
program at L245; none copies `HoistingScope`, `AnnexBFunctionNames` or `IsSyntheticFunctionStatementBlock`. So at o3c a
function in such a head whose body names the head binding (`for (const i = 0; (function () { var t = 1; return i < 0;
})(); ) {}`) has a body block with no list, and VisitBlock L81 hoists nothing; nested blocks and switches on the path
likewise. At 3d without care, the reference test (the rebuilt function's `Body` is the rebuilt block, its `Start` the
original offset) and the offset maps would give them the model's lists: **a change of compiled code** (toward the
edition: node v22.23.5 prints `undefined,2,undefined` for the lens's draft, `3d-30`; the 3c answer is [inference]), not
identity. Its reach is 0 on every gated population scanned [scan, model-soundness lens `scan/constfor.py`,
`constfor_any.py`: 117 const C-style heads in the pinned test262 tree, none with a function, arrow or class in its test or
update; 0 in the J/V corpus copy (2,269 files), `b1/inputs`, `snippets-3d`, Broiler.JS sources and the conformance and
docs vectors]. The other `AstReduce` subclasses in the folder (detectors, scanners, collectors, `FreeNameScan`'s walker and
hoister, `EvalArgumentsWriteScan`) only read: their result trees are not compiled [code: `git grep`; inference from their
use, high].

**3d keeps o3c's answer** [S, recommended]: where the pass calls `Replace`, its recording form walks the original
subtree's `AstBlock` and `AstSwitchStatement` nodes into a reference set, then the result's, and records each node of the
result not in the original set in the pass's record (`RebuiltNodes`, reference keys); `DeclarationsOf` answers the empty
list for a recorded node, as today. The walk runs only for those two heads and adds no per-declaration work. This keeps
3d the identity on these shapes too, and **R-3d-8** records the residual (rebuilt nodes lose their lists, outside the
folder in `AstReduce`; a fix is the owner's, 83a; it goes when the lists go, commit 10, or earlier by an owner answer).
*Not taken:* (i) accepting the change at 3d as a listed, edition-ward answer change on 0-reach shapes (131a: "Any unlisted
answer change stops to you", so the owner would have to list it: **Q-155-106**, drafted for the session's choice, not
recommended); (ii) a marker read from the AST (`HoistingScope == null`: a bridge-list read in the lowering); (iii) fixing
`AstReduce` to copy the fields (outside the folder, the owner's).

#### 3.1.6 ForLoopPreparation: the per-iteration block and step b [code + RECORDED + S]

The pass splices a let/const loop's body into a synthetic block at the head declaration's offset (L990) and writes
`CombineHoisting(useLoopEnv || requiresReplacement ? hoisted : null, nestBody ? null : sourceBlock?.HoistingScope)` on it
(L1001-1005); no model scope starts there (the `For` scope is on the for statement, the body's `Block` scope on its `{`),
so an offset lookup cannot serve it (code-sites reader). **Step b dumps the pass's output tree**: its tool finds
`Prepare(AstProgram, Int32) : AstProgram` by exact name and signature (`Entries.cs` L177-186, `GetMethod` with `types`)
and hashes the canonical dump, which includes every field of a product type, `AstBlock.HoistingScope` among them (README
L196-215); at `$REF` 6,414 accepted variants have a prepared hash that differs from the parser's; no row moved in its
prepared hash alone between `$REF` and 3c, 3b and 3c are row-for-row equal, and the 698 `b|dump` rows that differ
between `$REF` and 3c are admitted outcome moves (accepted -> refused; 3c's 700 step-b NOTEs, all admit-v13) [scan:
the tests reader's and the predictions lens's comparisons of `$REF/b/rows.tsv`, `b1/c3b-r/b/rows.tsv` and
`b1/c3c-g/b/rows.tsv`]. So the pass's output must stay byte-identical: **3d keeps L1001-1005 as they are** (R-3d-5)
and adds a record for the lowering. That copy is the one place in the folder still reading a bridge list after 3d (not
the lowering's read: the lowering reads only the record). 134a says "3d still moves every hoisting-list read"; whether
the copy counts is the owner's, **Q-155-105** (recommended: keep the copy until commit 10, the lowering reading the
model; the alternative stops writing the tree's list at 3d, an admitted and allowed step-b prepared-hash move). The
candidate (mk-tree) waits for that answer. The record:

- `internal static AstProgram PrepareRecording(AstProgram program, int directEvalDepth, Dictionary<AstBlock,
  PerIterationBlock> perIterationBlocks)` beside `Prepare`; `Prepare` calls the same walk with no record; the `Preparer`
  adds, where it builds the block at L990, `perIterationBlocks[block] = new(useLoopEnv || requiresReplacement ? hoisted :
  null, nestBody || sourceBlock == null ? -1 : sourceBlock.Start.Span.Offset)` (reference keys). A distinct name, not an
  overload: the tool's exact-signature lookup would tolerate an overload [code], but a name leaves nothing to doubt.
  The same record holds `RebuiltNodes` (3.1.5). The `PerIterationBlock` record is the shape 3e extends when it moves
  `AnnexBFunctionNames` (L1007-1008, also in step b's dump) [S, feasibility lens].
- `CombineHoisting` (L1140-1172) moves from `Preparer` to `ForLoopPreparation` as `internal static`, so the lowering
  composes exactly as the pass does: loop names first, then the body's, deduplicated by value.
- FastCompiler L230 calls `PrepareRecording(jScript, directEvalDepth, perIterationBlocks)`; DirectEvalSupport L758 keeps
  `Prepare` (its tree's lists are never read).
- **Equality** [inference, high]: the record's body list is the model's `Block` scope of the source body (`{` offset),
  equal by construction to `sourceBlock.HoistingScope` (H1-H4); the loop names are the AST's `hoisted` (L642-657: the
  head's original binding names; the temporaries `<d>:<n>` are never in it, L654, L818), not a `HoistingScope` read, and
  stay the pass's (R-3d-2). With `nestBody` (the body shadows a head name, L748-753) the source block is visited
  itself through `BlockDeclarationsAt` (its own `{`) and the record has `BodyOffset` -1. On the copy-back path (a
  `continue` in the body, or a closure in the update, L885-899) the try and finally bodies start at the head
  declaration's offset, the same as the per-iteration block (L895-896, L990); only the reference-keyed record tells them
  apart, so they read as empty, as today. Inputs: Issue721,
  Issue944ForLetPerIterationCopyTests, Issue818ForLetConditionClosureTests, Issue650ForLoopScopeTests, LexicalNumericLocal,
  CaptureLayout (steps b/c), e-annexb-neg FORL 34 / FORIO 59 / FORLC 87 files, K FORL 579 / FORIO 2,892 / FORLC 1,206
  files [scan, tests reader]; `3d-13` (the spliced flat body) and `3d-31` (the copy-back path, the nested body, a static
  block's nested block and var).

*Not taken (as recommended; the owner decides by Q-155-105):* (i) stop writing the tree's list (a prepared-hash move at
step b: a stop without an owner admission, Q-155-105 option 2); (ii) leave the lowering reading the synthetic block's
`HoistingScope` (a bridge list read left in the lowering, against 134a and re-plan 3.2's "every"); (iv) treating the
copy as no "hoisting-list read" by a session reading (it would read 134a's "every" narrowly after runs were seen: the
owner's); (iii) compose the model's `For` scope and body `Block` scope by `ParentOf` (the loop names are not the
`For` scope's in every form: for-in/of let heads are created from `statementList[0]`, L975-977, tests reader and
rows-and-model reader; the pass's names are what the lowering uses today).

#### 3.1.7 Reading (t)'s DE2 part and the composition [code + S]

At 3c the composition reads the `Function` scope of a separate-environment function through a lazy second pass
(`MapFunctionScopes`, ModelFacts L383-396, L360-367) and the hoisting loop iterates the bridge's list. At 3d the loop
iterates the model's list (3.1.5) and `MapScopeDeclarations` keeps the `Function` scopes of `FunctionNode`s that declare a
name (`functionScopes`), which `MapFunctionFacts` reads for `SeparateVariableNamesOf` (L398-433, unchanged) in place of the
lazy pass: **one pass over `model.Scopes` per compile**, so DE2's names are read once (reading (t)). A function whose
`Function` scope declares nothing has no entry and an empty composition (today `SeparateVariableNamesOf` throws for a
missing scope, L404-405; at 3d a missing one means no declaration, by B8's rule) [S]. *Not taken:* keeping the lazy second pass (two
reads of one fact).

#### 3.1.8 What 3d does not change in DE1 [S]

The lowering's lexical flag is not `HoistingScope`'s: it re-derives lexical names from the tree
(`CollectTopLevelLexicalBindings` VisitProgram L476-512, `CollectBlockFunctionDeclarationNames` L416-435,
`CollectTopLevelFunctionDeclarations`, `CollectSwitchLexicalBindings`; ForLoopPreparation's `hoisted` and `HeadTdzNames`)
[code]. DE1's cell names "the HoistingScope reads", so these stay (**R-3d-2**, placed at commits 4-9, the lowering on the
shared tree). Swapping them is not value-neutral as worded: the model's `IsLexical` is true for a block or switch function
declaration, for a module's top-level functions (`DeclarationsWalk.cs` L1362-1365, L3920-3949) and for imports, where
the lowering's flag is false (VisitBlock L70, L236; VisitSwitchStatement L39-63), so a swap needs `IsLexical && Kind is
not (Function or Import or ExportDefault)` and `*default*`'s own handling, or block, switch and module functions get a
TDZ. *Not taken:* the swap at 3d.

### 3.2 SC1: scopes and their kinds [code + S]

The commit-3 cell reads "the lowering reads Scopes/ScopeOf/ParentOf/ScopeKind" (corr L7, SC1). The re-plan (3.2
L232-233) calls the scope pushes "3d's SC2 work"; under 132a and reading (u) the correspondence table's SC1 cell governs,
so this design files them under SC1 [RECORDED; records lens nit]. At 3d: **`Scopes` and `ScopeKind`** are
read in `MapScopeDeclarations`, and every scope the lowering pushes for a program, a function body, a static block, a
block or a switch takes its declarations from the model's scope of that kind at that node (3.1.1); **`ScopeOf` and
`ParentOf`** are read already (Resolutions L323, L368, L379, the Annex B var scope walk; ModelFacts L194, PN1's class
environments) and take library nodes, which the lowering does not hold after the constructor (reading (i)), so 3d adds no
new call [code]. The push decisions stay the lowering's (storage: SC1 and RS1 "4-9", corr L7, L19). The 14 pushes and
their kinds (code-sites reader, re-read): CreateFunction L122 (Parameters; FunctionName by `AddExternalVariable` L235-248,
no push), the body VisitBlock (Function/StaticBlock), VisitBlock L19 (Block, incl. the if-clause block), FastCompiler L765
(an if-clause's Block where the bridge made none; outside eval or on a lexical clash, L692, L704-709), VisitSwitchStatement
L38 (Switch, after the discriminant as `ScopeOf` says), VisitFor L62, L176, L474 (For, lexical heads only), VisitTryStatement
L70, L94 (Catch with a parameter), CreateClass L271 (ClassBody, named classes), CreateClass L718 and FastCompiler L247
(roots, `fx` null), VisitProgram L104 (Script/Module). Where they differ from the model (an empty block pushes nothing at
L13-14; a parameterless catch, an anonymous class and an eval if-clause get no push; the destructured catch's synthetic
`__catchParam__` and the loop temporaries have no model declaration) the difference is storage, unobservable, and stays:
**R-3d-3** (SC1's "4-9"). *Not taken:* a kind assert at each push (dead code for an equal answer) or changing a push
(a predicted move, field 7 says none).

**R-3c-3 taken here** (design-3c L492, records L1124: "R-3c-3 to 3d", "SC1's scope pushes"): the eight AST
`Generator`/`Async` reads at the pushes become the facts' flags, equal by construction (`P/Bridge/BridgeTreeBuilder.Functions.cs`
L41, L54, L91 copy the same `FunctionNode` flags the walk copies into `FunctionFacts`, `DeclarationsWalk.cs` L2060-2061;
static blocks false/false on both, L2490; design-3c 3.3):

- `FastFunctionScope(..., bool isGeneratorFunction = false, bool isAsyncFunction = false)`: L572 `if (isGeneratorFunction)`;
  L581 `if (fx == null || isAsyncFunction)` (the `?? true` of a null `fx` kept: the program root L247 and the member-init
  scope CreateClass L718 get their generator parameter as today); L587 the `Arguments` parameter type by
  `isGeneratorFunction`. New get-only properties `IsGeneratorFunction`/`IsAsyncFunction`, copied by the block constructor
  (L630ff, beside `Function = p.Function`). CreateFunction L122 passes `facts.IsGenerator`, `facts.IsAsync` (L94's facts)
  **by named arguments** (`isGeneratorFunction:`, `isAsyncFunction:`): the constructor already has a `bool isAsync`
  parameter meaning "suspendable program", read at L247, which the new `isAsyncFunction` sits beside
  [code; model-soundness lens].
- VisitIfStatement L18 and VisitTryStatement L19 `scope.Top.IsGeneratorFunction`; VisitReturnStatement L20
  `scope.Top is { IsAsyncFunction: true, IsGeneratorFunction: true }`; VisitProgram L54 `scope.Function != null ?
  scope.IsAsyncFunction : isModuleCompilation`. A scope with `Function` null has both false, as `Function?.X == true` was.
- `NumericLoopPlanner.TryCreate(function, isGenerator, isAsync)` (internal; its one caller CreateFunction L644 passes the
  facts' flags); L41 keeps its stated defence on the passed flags (the comment L25-40 stands).
- `FastFunctionScope` is public, so its constructor's signature and two properties change the compiler's public surface:
  R4 gives `docs/public-api.md` a row, as the records commit after 3a did for `CreatedArguments` (sjl-15-001/README.md
  L1524-1526) [RECORDED precedent; S]. *Not taken:* an internal constructor beside the public one (it would keep the AST
  read in the public one); leaving R-3c-3 to 4-9 (it was placed at 3d).

### 3.3 SC2: the eval scope's kind, placed at 3g [code + S]

The with and class-body kinds are read (Resolutions L174; ModelFacts L194-202) and FF4's separation is 3c's. The eval
scope: the lowering tests "eval code's own scope, outside any function" as `isDirectEvalCompilation && <scope>.Function
== null` at eight sites (VisitProgram L158 and L307, VisitBlock L136, VisitSwitchStatement L60, VisitVariableDeclaration
L43, FastCompiler.cs L740, VisitIdentifier L471, Resolutions L607). The model's form would be the program's
`FunctionFacts.Kind == FunctionKind.EvalCode` (eval code's scope is a `Script` scope with that program kind;
rows-and-model reader, `DeclarationTables.cs` L28-29), equal by construction to the flag: the goal is `Eval` exactly when
`evalContext != null`, i.e. `isDirectEvalCompilation && context != null` (FastCompiler L172, L199-213), and the program's
kind is `EvalCode` exactly when the goal is `Eval` (`DeclarationsWalk.cs` L1338-1344) [code; model-soundness lens item 5].

**118a's question** [RECORDED + S; feasibility lens, should-fix]: 118a sends 114a-M4 and SI-4 to "the first 3x commit
whose rows read the compile's goal"; the recorded narrow reading (`rb8/carried-items.md` L48-61) asks whether a commit's
rows "read or set the parse goal" and adds "Reading the eval flag is not reading the goal"; the re-plan (7 item 4) asks
each 3x design to state it. The program's `EvalCode` kind is the model's product of `ParseGoal.Eval`, and the equality
above rests on the goal itself, so reading it **may be** reading the goal. If it were, 118a would place M4 (a parse-goal
change at FastCompiler L192-194, which moves outcomes such as `usage-from-eval.js`) and SI-4 (outside the folder, 77a,
the owner's) at 3d, which a folder-only, no-move commit cannot take.

**So 3d leaves the eval kind on `isDirectEvalCompilation`** and places **all eight tests at 3g** with R-3d-4 (3g takes
binding resolution, whose files hold two of them, and already carries CI-1/CI-2 and 118a's question) [S, recommended].
**3d reads no goal and sets none**: its rows read `Scopes`, `Scope.Kind`, `Scope.Node`, `Scope.Declarations`,
`FactsOf(..).ParameterNames` and the facts' generator and async flags, none of which is the goal or the program's kind
(3.1, 3.2). 3g's design answers 118a for itself (a session ruling under the recorded reading, or the owner). The cell
stays inside commit 3's series (design-3c R-3c-4's rule). The other 39 `isDirectEvalCompilation` reads (47 in 11 files,
code-sites reader) ask "does this compile run under the eval request" for the request's own data, not a scope kind, and
stay [S]. *Not taken:* (i) reading the `EvalCode` kind at the six sites in 3d's files under a session ruling that it is
not "reading the goal" (the equality argument rests on the goal, so the ruling would be doubtful, and 3g would inherit a
half-moved cell); (ii) asking the owner now (a question that 3g's design can ask with its own rows in view).

### 3.4 The carried items

| Item | Source | At 3d |
|---|---|---|
| **R-3c-1** | design-3c L490; records L1127 (DIAG 3c-19 `undefined:undefined` vs node `5:6`) | **per Q-155-102**: option 1 (recommended) keeps the bridge's non-arrow rule (3.1.4(c)); R-3d-1 places it at 3e with R-3c-7 and AB1's arrow family; option 2 corrects it at 3d (one condition) and needs 105a re-read for 3d onward |
| **R-3c-3** | design-3c L492, 3.3 | **taken** (3.2): FastFunctionScope ctor, VisitIfStatement L18, VisitTryStatement L19, VisitReturnStatement L20, VisitProgram L54, NumericLoopPlanner L41 (its caller now CreateFunction L644, was R3 L628) |
| **R-3c-8** | design-3c L394-398, L497; 134a | **taken**: (a) H2 kept on the model list; (b) the 3c skip stays first; (c) R-3c-1 per Q-155-102 (3.1.4) |
| **fix SI-3** | RB-15-report.md L283; ruling (lxxv) | **taken**: `ParameterNamesOf` (ModelFacts L453, no caller at o3c, `git grep`) deleted; CreateFunction L354 `isStrictFunction ? null : facts` (L94 holds the same lookup; nothing between reassigns it); R-3c-2's record carries the traced input (section 5; `3d-25`). L354 sits inside the eval-shadow boundary block CI-13 tracks (L353-358 at o3c); reading [S]: the reuse is value-identical, so it changes neither the boundary checks nor `TryResolveEvalShadow`'s name test, and CI-13 stays at 3e ((lxxiii)(7); 5.4) |
| **CI-16** | rb8/carried-items.md L313-L320 ("a 3x commit that declares the file (SP-12)"); re-plan L238-242 | **taken**: 3d declares `ForLoopPreparation.cs`; L17's `<see cref="SyntaxValidation"/>` (no such type in Broiler.JS at o3c, `git grep`) becomes "before the lowering reads it"; the remarks (L70-77) say the lowering reads the body's declarations from the model through the per-iteration record. A comment: no tree, warning or dump change (no `GenerateDocumentationFile` in the root `Directory.Build.props`, `git grep`; the tests reader's reading) |
| **(t)'s DE2 part** | 134a; (lxxiii)(6) as read by 134a | **taken** (3.1.7): the loop iterates the model's list; the lazy pass folded into the one pass |

## 4. Rulings carried

| Item | Records | 3d |
|---|---|---|
| (lxxiii)(2) CI-1/CI-2 | 118a's narrow reading | 3d reads no goal and sets none (3.3): SC2's eval kind and 118a's question go to 3g's design with CI-1/CI-2 |
| (lxxiii)(4) budgets | compile <=6, development <=3, diag 0, modules 0 | stated for 3d's candidate stage; a diag run needs an owner grant (Q-155-103); 3c's leftover closed ((xlix)) |
| (lxxiii)(5) step c | pre-draft the 35c/73a stop | Q-155-104 in two forms (section 6) |
| (lxxiii)(7) scan shapes | rescanned (5.4) | |
| (lxxiii)(8) CI-25 | placements kept | `Execute`'s lists, `CaptureDirectEvalPrivateNames`, the jump fallbacks stay placed (132a); no `Execute` signature change |
| 105a | ff2-arrow-destructured read against the reference | option 1 keeps it `undefined` (passes); option 2 needs the owner (Q-155-102) |
| 90a, 136a, 131a | no step-c leniency for 3d | section 6 |
| 94a, 98a | | sections 7-10: no existing snippet moves; the allow file has no row |
| 83a, 74a | | nothing outside the folder; no Frontend change |
| reading (t)'s parameterBindings gap | carried to A-3's records | unchanged: CollectDirectEvalParameterBindings keeps its rule on the model list |

## 5. Residuals and records

| Name | Shape | Answer | Status |
|---|---|---|---|
| **R-3d-1** (= R-3c-1 onward) [code + RECORDED] | a single-environment arrow's body var or function of a parameter's name keeps a fresh binding | `3d-01` `undefined:undefined:function` (node `5:6:function`); `ff2-arrow-destructured` `undefined` | under Q-155-102 option 1: **kept**, placed at **3e** (arrows' parameter facts with R-3c-7's Annex B arrow sites and the `s12-function-kinds` `fk-arrow-*` family; AB1's rest), where 3e's design asks the owner once for the arrow corrections; under option 2: corrected at 3d, closed |
| **R-3d-2** [S] | the AST lexical-name collectors and the pass's `hoisted`/`HeadTdzNames` (3.1.8) | equal answers; a swap needs the mapping stated | placed at **commits 4-9** (lowering on the shared tree) |
| **R-3d-3** [S] | push decisions that differ from the model's scopes harmlessly (empty block, parameterless catch, anonymous class, eval if-clause, For only for lexical heads, FunctionName without a push, `__catchParam__`, loop temporaries) | storage, unobservable | placed at **commits 4-9** (SC1's and RS1's "4-9") |
| **R-3d-4** [S] | SC2's eval kind, all eight `isDirectEvalCompilation && <scope>.Function == null` tests (VisitProgram L158, L307; VisitBlock L136; VisitSwitchStatement L60; VisitVariableDeclaration L43; FastCompiler L740; VisitIdentifier L471; Resolutions L607) | equal by construction | placed at **3g** (binding resolution), whose design answers 118a's goal question (3.3) |
| **R-3d-5** [S] | ForLoopPreparation L1001-1005 copies the bridge's list into the prepared tree (step b's dump) | byte-identical tree | **per Q-155-105**: option 1 (recommended) keeps it until **commit 10** ("bridge out", corr L3), a placement outside commit 3's series that only the owner can make under 134a's "every"; option 2 stops it at 3d (a step-b move) |
| **R-3d-6** [code] | the bridge still computes every `HoistingScope` (outside the folder); `SharedSyntaxBridgeTests` (L38-108, L601) pin it | unchanged | **commit 10** (83a: a change outside the folder is the owner's) |
| **R-3d-7** [scan] | "RN-code 1.2" (SC1, DE1 cells) not located (also 0 hits in Broiler.VM `731c0afc` docs, records lens) | - | recorded; 3d's site list is re-derived (3.0) |
| **R-3d-8** [code + scan] | `AstReduce` (outside the folder) rebuilds the blocks, switches and function bodies on the path to a replaced head identifier (ForLoopPreparation L933, L960) without their lists, so they hoist nothing | `3d-30` (node `undefined,2,undefined`; 3c [inference]); reach 0 in every gated population | **kept** at 3d by the rebuilt-node record (3.1.5); a fix is the owner's (83a); goes with the lists at **commit 10**, or earlier by an owner answer (Q-155-106, contingent) |
| **R-3c-2** (record extended, fix SI-3) [oracle + RECORDED + code] | a generator's separate binding is seeded at the first `next()`, not at the call (the initial `yield`, CreateFunction L477-478, precedes `lambdaBody`, L480) | **traced input**: `var leak; function* g(a = 1, b = (leak = () => { a = 9; })) { var a; yield a; } var it = g(); leak(); it.next().value` node `1`, 3c `9` by the RB-15 reviewer's reading; the two-yield variant with `leak()` between the `next()` calls node `1,1`, R3 `1,9`, 3c `1,1` (rb15-wf-output.md L66-68; node v22.23.5 here, `3d-25` `1\|1,1`) | open, unchanged by 3d (3d does not move the hand-over); DIAG `3d-25` |
| R-3c-4, R-3c-5, R-3c-6, R-3c-7 | design-3c 5 | | unchanged: cleanup; open; 3e; 3e |
| CI-1/CI-2 | 114a-M4, SI-4 | | carried to 3g's design |
| 3a's, 3b's residuals | R-3a-1..8, R-3b-12, R-3b-13, E-1..E-3 | | unchanged (3d changes no holder, frame, walk, alias or engine) |

**Kept wrong answers in 3d's area, reach stated** [RECORDED + inference]: with equal lists and equal kinds, none moves:
`ff2-arrow-destructured` (option 1); `s12-function-kinds` `fk-arrow-simple`, `fk-arrow-non-simple`, `fk-async-arrow`
(`undefined,undefined`, node `1,number`: the bridge's Annex B filter sees no arrow parameters, `BridgeScopes.cs`
L201-206, AB1's path, not the list); `s12-eval-scopes es-parameter-against-var` (1, node 4) and `3a-26-program-walk-base`
(number, node undefined): the eval program's list and the eval kind are equal by construction; `s12-offset-key
key-in-heritage` (ReferenceError); `3a-10`, `3a-21`, `3a-38`, `3a-41`, `3a-48`, `3a-49`, `c3b3-09`; V028-AB1 and
`ab1/0005` (`function`); the three e rows failing at `$REF` and 3c (`block-decl-func-skip-arguments` x2: AB1, not the list;
`script-decl-lex-collision` x2: the cross-script check is not added; `class-name-static-initializer-default-export`:
`*default*` is made by VisitProgram, which H1 leaves as it is) [tests reader]. Under option 2 none of these moves either
(none is ASV) [scan].

### 5.4 The four scan shapes, rescanned ((lxxiii)(7)) [scan + code]

**Mechanisms**: 3d's change is the identity on every list and every kind (3.1, 3.2, 3.3), so it touches none of the four
mechanisms: CI-11's VisitUnaryExpression L67-80 is not declared; CI-12's Script-level `function arguments` keeps the
Script list (H2 does not apply to a program) and the Annex B alias path; CI-13's boundary (CreateFunction **L353-358**
at o3c, which CI-13's record `rb8/carried-items.md` L272 cites at R2 as L348-352; L346-352 at o3c are comments) and
`TryResolveEvalShadow`'s name test (VisitIdentifier L40-41) are unchanged in value: fix SI-3 rewrites L354 (`var
sloppyFacts = isStrictFunction ? null : facts;`, the same `FunctionFactsOf` lookup L94 made, nothing reassigning it
between), which reads the same facts and changes no check [S: so CI-13 stays at 3e under (lxxiii)(7); not taken: CI-13's
rescan and placement at 3d]; 3d adds no scope level between a function's root and its body block; CI-14's `ArgumentsChain` (Resolutions L586-646) and VisitBlock's body `arguments` copy (L124-128)
see the same bindings. **Under Q-155-102 option 2** the change is not the identity on ASV inputs (a body binding disappears
from a single-environment arrow), which CI-13's walk and CI-14's chain could meet.

**Rescan** (`work/design/cross_ci_3d.py` over rb14's `scan-out-r3/*-hits.tsv`, the tests reader's `out/*-hits.tsv` and
`work/design/scan-out-3d/snippets3d-hits.tsv`; output `work/design/scan-out-3d/cross-ci-3d.txt`): snippets-d-82 21 CI
inputs (CI12 3, CI13A 2, CI13 1, CI14 16), b1probes-86 0, bundle 0, vectors 0, test262 e 2 (CI12), snippets-3d 1 (CI14,
`3d-29`); **no input holding a CI shape holds ASV** in any population (ASV: `ff2-arrow-destructured` and `3d-01` only).
Fifteen of snippets-d-82's CI inputs (the 3a family) also hold BFN or CATP, classes where the projection does work: their
block lists come from `Block` scopes (equal) and their Annex B names from `AnnexBFunctionNames` (unchanged). RB-6c's exact
counts stand as recorded (`b1/c3a/scan-rb6c/scan-output.txt`). The gated stage's paper check repeats the rescan against
the candidate's diff [open].

## 6. Step c: the timing test and 90a's end

[code] `DeclarationDenseSourceTests.ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount` (o3c
`Broiler.JS/Broiler.JavaScript.Compiler.Tests/DeclarationDenseSourceTests.cs` L43-104): 500 and 2,000 lines `function
f<i>(){return <i>;}` compiled through `JSContext.Eval` (a Script), once untimed, then three alternating samples; the
medians must satisfy `wide < baseline * 8.0`. The Script scope holds N function declarations; each function has a
`Parameters` and a `Function` scope, both empty.

**What 3d adds per compile** [code + inference]: one pass over `model.Scopes` (about 2N+1 scopes, a kind test each; empty
scopes skipped, so 1 list is built); the Script list: N declarations, each an ordinal compare of its name against the
source at its span (H4) and one `HashSet` add (H3); H2 does not apply to a program; the 3c lazy pass is replaced by the
same pass (no second pass); the per-function `facts` (L94) and their flags for the scope constructor (R-3c-3) are already
read; per block: one set test, one reference test and at most one dictionary lookup; per for-loop: one dictionary
entry (and, for the two Replace heads only, one walk of the replaced test or update). **Per
declaration**: O(1) plus the name's length (the bridge does the same compare). The bridge still builds its lists, so the
declaration work is done twice: a constant factor, not an order. **Forbidden** [S]: a per-block or per-function scan of
`model.Scopes` (2,000 x about 4,000 at the wide size), a list-based deduplication, `ScopeOf`/`ParentOf` per declaration.

**History** [RECORDED, `b1/*/c/timing.txt`, records L980, L985, L1131]: 3 of 9 redo commit takings failed their first
taking and passed the 35c rerun (`c1-taking1-111a` 8.1x, `c3a-r` 8.3x, `c3c-g` 9.4x 2956/315 ms, rerun 11.253 s); the
reference had 1 of 3 (its second taking, `ref-c-takings-107a/c.taking2`, 9.4x 2606/277 ms). So **4 of 12 first
takings of the commits and the reference** failed, just above the bound (the two verification takings, `ref-verify`
and `ref-verify-list62c97c31`, both passed and are not counted; with them 4 of 14) [RECORDED; predictions lens]; a pass
prints no ratio, so the margin is unknown. **Prediction**: no test moves; the timing test passes its first taking with
probability about 2 in 3, independent of a linear 3d, **if the ratios do not keep rising** (the failed first takings
rose across the commits, 8.1x, 8.3x, 9.4x, and every later commit adds per-compile work) [inference; feasibility lens]. **No leniency** (90a; 136a "3d-3g keep 90a's end"; lib L335, L366-367: a 3d
fail-then-pass has no owner route): a timing-only fail-then-pass stops after the 35c rerun, both failing stops.

**The stop question, pre-drafted from Q-155-104 in two forms** (section 12):

- **On the stop** (recommended): asked only if 3d's step c stops on the timing key alone; the gated stage's paper check
  re-drafts it with that stage's figures. If the owner continues, a v13 fix adds 3d to the owner route before step d,
  with a filed `stepc-owner.txt` listed before d, as RB-16b did for 3c.
- **The real shape of that v13 fix** [code; feasibility lens, should-fix]: `lib-v13.sh` L335-344 holds one owner route
  only: one `STEPC_OWNER_ANSWER` (136a), one `STEPC_OWNER_TEXT` (pinned `280cdf1f`) and one `STEPC_OWNER_PRIOR_LIST`
  (`c67f0b3d`, 3c's); `stepc_owner_expect` writes 'answer 136a <text>' into every record; `commit-candidate-v13.sh`
  L84-85 carries `STEPC_OWNER_PRIOR_LIST` for any id in `STEPC_OWNER_IDS`; selftest 9n asserts that commit 3d is refused
  and 9w that the carry is 3c's only. So adding 3d needs a per-id answer, text and prior-list mapping, a record form
  naming 3d's answer, changed selftests (9n, 9w and new cases) and a new `B1_LIST_SHA256`: a v13 fix stage of RB-16's
  size, not "one small fix". On the on-stop route, 3d's a, b and c are taken under the list in force and need that
  carry; on the up-front route the change lands before step a and needs no carry.
- **Up front**: asked before 3d's gated steps, so that the v13 change could add 3d beforehand and a fail-then-pass would
  continue under a filed record, with no carry. **Not recommended** [S], with the cost stated: the owner answered 136a
  hours ago ("3d-3g keep 90a's end (no leniency)"), asking again before any evidence reads that answer as open; the stop
  costs one gated stage's pause and a v13 fix stage with a carry (as 3c's RB-16 to RB-16b), and only with probability
  about 1 in 3. The session may prepare the fix's text in advance without applying it.

## 7. The snippets (DRAFTS; not step inputs)

### 7.1 The set

`rb17/snippets-3d/`: **31** draft snippets, each a Script printing one line `<name> => <value>` (devcheck-v13.py's form),
written by `work/design/gen_snippets3d.py` (revision 2, `9378e6f3`); `3d-01`..`3d-24` are the tests reader's drafts
(`work/read-tests-and-moves/cand3d`, MANIFEST `c921cdd9`) renamed under this header, `3d-25`..`3d-29` the designer's
(R-3c-2's traced input; escaped names; the bridge's if-clause block of a parameter's name; a var in several blocks; an
arrow body declaring `arguments`), `3d-30`..`3d-31` the fixer's (the model-soundness lens's AstReduce shape, R-3d-8;
the for-loop pass's copy-back and nested-body paths and a static block's nested block).
`expected.tsv` (devcheck's form: the predicted 3d answer, which equals the predicted 3c answer on every row),
`expected-rows.tsv` (the full table: predicted 3c and its basis, predicted `$REF`, predicted 3d under both options of
Q-155-102, node v22, node expected, edition note, directions, mechanism, the v13 row sum; revision 2 adds a `$REF
basis` column: no `$REF` cell is a run), `MANIFEST.sha256` (the 31 `.js`, `70ef0f8a`). node v22.23.5's answers
(`work/design/node-answers-r2.tsv` `f84fea79`, 31 rows; its first 29 equal the designer's `node-answers.tsv` `71465aba`)
equal the "node expected" column on every row (the generator stops otherwise). **They change no step input**: running them, in any form, or adding them to step d, is the
owner's (89a, 94a, 128a/135a's form; diag budget 0); Q-155-103 asks.

**What they test** [S]: 3d's decisive property is **identity with 3c** (field 7 "no move"), not agreement with node.
So every row is decided by "3d's answer equals 3c's"; node labels the rows. EXPECT: 3c is predicted to agree with node
(basis per row). DIAG: 3c's answer is open, or a kept wrong answer (`3d-01`, `3d-20`, `3d-25`), or node is not the
edition (`3d-06`, `3d-20`).

| Group | Snippets |
|---|---|
| parameter screen, R-3c-8 / R-3c-1 | `3d-01` (DIAG, R-3c-1), `3d-02`, `3d-03`, `3d-04` (no gated input), `3d-05` (FF4 controls), `3d-23` (Function constructor, DIAG, no gated input) |
| H3 order and duplicates | `3d-06` (DIAG: node is not the edition), `3d-07`, `3d-08`, `3d-21`, `3d-28` |
| Block, Switch, Catch, class, function name scopes | `3d-09`, `3d-10`, `3d-11`, `3d-12`, `3d-14`, `3d-15`, `3d-16`, `3d-19`, `3d-22`, `3d-27` |
| the for-loop pass | `3d-13`, `3d-30` (DIAG, rebuilt nodes), `3d-31` |
| program and eval lists, eval kind | `3d-17`, `3d-18`, `3d-24` (DIAG), `3d-29` |
| the name rule (H4) | `3d-26` |
| kept wrong answers | `3d-20` (AB1, DIAG), `3d-25` (R-3c-2, DIAG) |

### 7.2 Answers [oracle: node; inference and RECORDED: 3c]

| Snippet | Predicted 3c = 3d (option 1) | node v22 | 3d vs 3c | 3d vs `$REF` |
|---|---|---|---|---|
| 3d-01-arrow-var-param-single-env (DIAG) | `undefined:undefined:function` (RECORDED 3c-19 for two parts) | `5:6:function` | unchanged (kept wrong); **option 2: toward** | unchanged [inference] |
| 3d-02-function-var-param-single-env | `1,2,3,4,8,9` | same | unchanged | unchanged |
| 3d-03-function-decl-param-single-env | `function,function,function` | same | unchanged | unchanged |
| 3d-04-mapped-arguments-var-param | `9,3` (medium) | same | unchanged | unchanged |
| 3d-05-separate-env-controls | `2,1\|function,1\|2,1` | same | unchanged | toward, moved at 3c [inference: `$REF` `2,2\|function,function\|2,1`, the first part by analogy with V010-FF4 RECORDED at `$REF` (`$REF/d/rows.tsv` L213, `function(){return a;}` for the draft's `() => a`), the others from 3c-10's and 3c-22's answers predicted at 3b, not run] |
| 3d-06-global-creation-order (DIAG) | `td06b,td06a,td06c` (medium) | same (edition `td06a,td06b,td06c`) | unchanged | unchanged |
| 3d-07-duplicate-functions-last-wins | `function,2,function,number,function:b` | same | unchanged | unchanged |
| 3d-08-block-duplicate-functions | `2,2` | same | unchanged | unchanged |
| 3d-09-tdz-block-switch-class | `ReferenceError,1,ReferenceError,ReferenceError,ReferenceError,7` | same | unchanged | unchanged |
| 3d-10-block-shadowing-closures | `o,i,n` | same | unchanged | unchanged |
| 3d-11-switch-scope | `function,ReferenceError,function` | same | unchanged | unchanged |
| 3d-12-catch-scopes | `2,undefined,3,in,outer,4` | same | unchanged | unchanged |
| 3d-13-for-let-per-iteration | `012,01,aabbuv` (high) | same | unchanged | unchanged |
| 3d-14-class-scopes | `TypeError,function,undefined,undefined,number` | same | unchanged | unchanged |
| 3d-15-named-function-expression | `function,TypeError,4,undefined` | same | unchanged | unchanged |
| 3d-16-static-block-var | `o,false,undefined` | same | unchanged | unchanged |
| 3d-17-global-bindings-kinds | `true,true,false,false,false,true,undefined` | same | unchanged | unchanged |
| 3d-18-eval-var-into-function | `2,3,undefined` | same | unchanged | unchanged |
| 3d-19-if-clause-and-labelled-functions | `1,2,3` | same | unchanged | unchanged |
| 3d-20-block-function-arguments (DIAG) | `function,object` (kept wrong) | same (edition `object,object`) | unchanged | unchanged |
| 3d-21-hoisting-order-in-body | `functionundefinedfunction` | same | unchanged | unchanged |
| 3d-22-function-lexical-collisions | `5,1` | same | unchanged | unchanged |
| 3d-23-dynamic-function-var-param (DIAG) | `5,function,1,2` (open) | same | unchanged | unchanged |
| 3d-24-eval-declares-arguments (DIAG) | `1,function` (open) | same | unchanged | unchanged |
| 3d-25-generator-separate-seed (DIAG) | `9\|1,1` (reviewer's reading) | `1\|1,1` | unchanged (R-3c-2 open) | toward in its second part, moved at 3c [inference: `$REF` `9\|1,9` from R3 (3b plus docs) by an RB-15 reviewer's reading, rb15-wf-output.md L66-68; not run at `$REF` or 3c] |
| 3d-26-escaped-declaration-names | `1,2,3,4` | same | unchanged | unchanged |
| 3d-27-if-clause-function-named-as-parameter | `number,0,number` | same | unchanged | unchanged |
| 3d-28-block-var-registered-twice | `2,3,6` | same | unchanged | unchanged |
| 3d-29-arrow-body-declares-arguments | `5,7` | same | unchanged | unchanged |
| 3d-30-for-const-test-rebuilt-function (DIAG) | `undefined,2,number` (inference, low; open) | `undefined,2,undefined` | unchanged (the rebuilt-node record; under Q-155-106 option 2: toward) | unchanged |
| 3d-31-for-copy-back-nested-static | `02,12,function:5,5` (inference, medium) | same | unchanged | unchanged |

**Totals**: 31 rows, 0 moves against 3c under the recommended answers (24 EXPECT, 7 DIAG); under Q-155-102 option 2
`3d-01` moves toward node, and under Q-155-106 option 2 `3d-30` would. Against `$REF` 2 rows are predicted to differ,
both moved at 3c **[inference]**: no draft has been run at `$REF`, 3c or any commit, and these labels become decidable
only through Q-155-103's runs. Predicted 3c answers marked medium, low or open are not observed (no run; diag 0). The 3c
basis is RECORDED in part or by analogy for 7 rows (01, 02, 03, 05, 12, 19, 20) and inference for 24. Scan
(`scan-out-3d/snippets3d-r2-summary.json` `fcff111f`, 31 inputs): ASV 1 (`3d-01`), FPEV 2, FPEVF 1, APEV 1, CI14 1
(`3d-29`), as for the 29.

### 7.3 The existing snippets at 3d's step d (94a) [scan + inference]

3d's compiled code is identical to 3c's on every input under the recommended answers (3.1-3.3: equal lists, equal
flags, the eval tests unchanged, the rebuilt nodes listless as today).
So **all 82 of `snippets-d-82` are predicted unmoved against 3c and at their 3c answers against `$REF`** [inference, high],
including the 44 with BFN (the 3a and c3b3 families), 7 BFNX, `c3b3-04` (IFFN, SWFN), `3a-29-for-let-eval` (FORL, FORLC),
`3a-28-walk-forms` (CINNER, CATD), `s12-offset-key` (STBV), `s12-eval-scopes`, and the 30 that differ from node at 3c
(tests reader, `out/snippets82-3c-vs-node.tsv` `7ee41224`). 125a's 29 rows and 129a's four, `3a-24`/`3a-37` (RangeError),
`3b-17` (TypeError, 126a): unmoved; a drift of any is a STOP. Under option 2: still unmoved (no ASV in the 82) [scan].

### 7.4 The development checks (candidate stage) [S]

- **D1** (`b1/dev/c3d-dev1`): the candidate's development object with `B1_DEV_SNIPPETS` = `snippets-d-82` and its expected
  file the one 3c's D1 used (`b1/c3b/expected-snippets-3b-dev.tsv` `43e835d5`, unchanged since all 82 are predicted
  unmoved since 3b), the bundle's probes, and `b1probes-86` with 105a's five options and `--commit-id 3d`. CLEAN needs every
  DECISIVE and EXPECT row EQUAL, every B-1 probe MATCH or EQUAL (`ff2-arrow-destructured` EQUAL to the reference's
  `undefined` under option 1), exception lines 0, build warnings 0. `devcmp-v13.py` against `c3c-dev1`: no difference.
- **D2, D3**: after a revision; up to three ((lxxiii)(4)); not clean after the third is DEVSTOP_Q (Q-155-39's form,
  numbered from NEXT_Q then). D1 runs on the full 13-file candidate; staging (A) then (B) happens only in the
  implementer's `src` (3.0).
- **The 31 drafts** run only under Q-155-103's answer.

## 8. B-1 probes

**None proposed** [S]. A probe runs as indirect eval code; 3d's shapes are the drafts' own, and a new probe whose
reference answer differs from node's DIFFs under 99a at the reference and every commit before 3d. The existing set
[scan, tests reader `out/b1p86-hits.tsv` `471b11ac`]: `blockargs-*` (9), `de3-*` (block let, catch, eval), `ff2-*` (PSV
6, PEV 2, ASV 1), `dup-*` (catch), `ff6-*` and `pn1-*` (classes, static blocks), `rs2-function-block-arguments-eval`; at 3c
85 are at their manifest answer and `ff2-arrow-destructured` at the reference's. Predicted: all as at 3c (option 1);
under option 2 `ff2-arrow-destructured` `undefined` -> `5` (DIFF -> MATCH against the manifest; against the reference a
move, which 105a stops unless re-read). *Not taken:* twins of `3d-04`/`3d-23` as probes (no gated input covers either
R-3c-8(a) site; adding one is the owner's, 89a/94a, and the drafts serve under Q-155-103).

## 9. Predictions per step

Against 3c every step is predicted **equal row for row** under Q-155-102 option 1; against `$REF` each SUMMARY is 3c's
(`b1/c3c-g/*/check-step.txt` [RECORDED]) except step d's note count, which drops the two allow notes of 3c (`allow-prev.txt`
rows 1-2: 191 = 189 admitted against `$REF` + 2 allowed against 3b; at 3d nothing is allowed against 3c). The e populations'
terser rows were not scanned (`TERSER_PROFILE` compress False, mangle True: the shapes are kept [inference, high]).

| Step | Against 3c | Against `$REF` (SUMMARY) | Why |
|---|---|---|---|
| **a** (P and K) | equal row for row | `stop=0 note=1374 rows=213926` | P: no parser change. K compiles every accepted input through 3d's pass: VDUP 835 files (43 J), VFN 51, FDUP 10 (H3); MIMP 213, MEXD 122 (H1); PSV 10 (T040409, T040412, T040413, T053099, T053364, J000412, J000456, J000860, J001955, J002029), PEV 1 (T052250), STBV 2 (H2 and the StaticBlock map); IFFN 374, BFN 659, CATP 1,809 (the predictions lens counts 1,808, a definitional difference), FORL 579, FORIO 2,892, FORLC 1,206; ASV 0 [scan, tests reader `out/corpus-summary.json` `aa9abb95`, 50,397 parsed non-negative of 55,738 script/module rows]. Compile only: the risks are a lowering crash (the pass's throws, risk 3) and accepted -> refused, admitted only as C1 by EE0021/EE0054/EE0138/EA0008 or T (admit L2100-2110) |
| **b** | equal row for row; **prepared hash unchanged** (under Q-155-105 option 1) | `stop=0 note=700 rows=107196` | the for-loop pass's output tree is byte-identical (3.1.6: L1001-1005 kept, `Prepare`'s name, signature and walk unchanged; the records are beside the tree); its 6,414 differing prepared hashes (parser vs pass) as at `$REF`; no prepared-hash-only move between `$REF` and 3c, 3b and 3c row-for-row equal, and the 698 `b\|dump` rows that differ from `$REF` are 3c's admitted outcome moves (accepted -> refused, 700 NOTEs, all admit-v13); 233 test rows in 20 classes, among them BlockScopedVarNumericLocalTests (39), Issue650ForLoopScopeTests (11), Issue914 (5), Issue828With (3), Issue921 (5), CaptureLayoutTests (11), CapturedNumericLocalTests (24), CapturedScopeCallbackTests (23) [scan: the tests reader's comparison of `$REF/b/rows.tsv` and `b1/c3c-g/b/rows.tsv`; the predictions lens's counts equal]; build warnings 0 (CI-16 is a comment). Under Q-155-105 option 2 the prepared hashes of loop inputs with a non-empty body list move (count [open]): a stop unless admitted and allowed |
| **c** | equal to `c-35c` row for row | `stop=0 note=0 rows=7552` if the timing test passes its first taking | J-corpus provenance links VDUP (NumericLocalWriteVisibilityTests 17, BlockScopedVarNumericLocalTests 12, PropertyStoreCacheTests 6), BLEX (LexicalNumericLocalTests 16), TDZ, BFN (CompilerTests 16), PSV (ScalarParameterTests, Phase5AdvancedExecutionTests) and for-let loops to compiler tests; Issue721Tests (34), Issue944 (22), SwitchTypeSoundnessTests (23), Issue912LabeledFunctionTests (8), Issue912EvalHoistChar (10) and DeclarationDenseSourceTests' semantics tests by their text [scan + read, tests reader]; all equal by construction. **The timing test**: section 6 (P(first-taking fail) about 1/3; a fail-then-pass stops, Q-155-104) |
| **d** | **no move** (0 allow rows) | `stop=0 note=189 rows=111716` | the 82 snippets (7.3), the 86 B-1 probes (8; `ff2-arrow-destructured` equal to the reference), the bundle's 171 probes (V009 "outer", V011 1, V018 "o", V019 2, V023-V030 as at 3c; V010 at its 3c answer), the 111,377 `d\|vec` rows (scope vectors `semantics/scopes` ea0006, ea0007, ff4, ff5, rs2 and Annex B `ab1/0001-0013`, `eg0003-eg0006` as at 3c) [scan + RECORDED] |
| **e-eval-neg** | equal row for row | `stop=0 note=0 rows=694` | 344 parsed files: EVD 233, GLEX 183, CATP 41, BLEX 7, SWFN 6, BFNS 6, BFN 3, VDUP 3, TDZ 3, CDECL 3, FDUP 1; the eval program list and the eval kind equal by construction [scan] |
| **e-annexb-neg** | equal row for row | `stop=0 note=0 rows=2102` | 1,029 parsed non-negative files: BFN 538, IFFN 370, SWFN 77, BFNX 101, FORLC 87, FORIO 59, FORL 34, CATP 40, CATD 28, CATV 5, ESCR 18, BLEX 35, SWLEX 28, LABFN 1; its 4 failing rows (`block-decl-func-skip-arguments` x2, `script-decl-lex-collision` x2) as at `$REF` and 3c [scan + RECORDED] |
| **e-class-neg** | equal row for row | `stop=0 note=0 rows=5924` (its 33 failing rows as at 3c) | 2,254 parsed non-negative files: CDECL 1,183, GLEX 1,330, CINNER 59, FORIO 8 (the per-iteration record, 3.1.6), TDZC 6, CATP 2, MEXD 1 (module, `*default*`: H1); no BFN or BLEX [scan; the predictions lens's rescan `r2/rscan-summary.json` `f98678b3` and the tests reader's `out/e-summary.json` agree] |

**Under Q-155-102 option 2**: step d's `d|b1probe|ff2-arrow-destructured` reads `5` in place of `undefined`; under the
current B1REF list (`1 * reference`) that is a STOP (105a). With the v13 changes of section 10 (a dated text, the B1REF
rows `1 3c reference` and `3d * manifest`, the changed "written before commit 1" proof, a new list sum) the probe is
read against its manifest (MATCH) and its move against the reference and 3c is an INFO line; no admit or allow row is
used (`--b1probe-rule manifest` leaves `d|b1probe` rows out of both comparisons). Every other step as above. ASV reach
outside the probe [scan, predictions lens `r2/`]: the C# string literals of the five test projects (291 files, 10,080
literals) hold one ASV input, `SharedSyntaxBridgeTests` L50, a bridge-only test 3d does not change; the vectors (111,409
scripts) and the bundle's probes hold none; J corpus 0. The caveat stays: code a test builds at run time was not
scanned. **Any other move, at any step, stops** (Q-155-7's pattern; 131a).

## 10. The allow file under 98a (against 3c)

`rb17/allow-prev-3d.draft.tsv` (written by hand; comment lines only) is a scratch record: **no row under either option
of Q-155-102**. Steps a, b, c, d, e: no move predicted against 3c, so nothing is allowed. **3d is launched with
`A3_ALLOW` unset** (spec 2.2 L487-488: "A commit with no predicted previous-commit move needs no allow file (every such
move then stops)"); a listed file of comment lines only would make commit-candidate require its sum at every step for
nothing [feasibility lens]. Under option 2 the probe needs no row either: `d|b1probe` rows are read by `probes-b1.txt`
and the B1REF list, not by the allow file (check-step-v13.py L34-37, L861, L981; a row would show as `not used`,
L991-994) [predictions lens]. Under Q-155-105 option 2 (stop the tree's copy) step b's moved prepared hashes would need
admit rows with a dated text and allow rows, filed after the (xlv) key-form check; their count is [open]. No draft
snippet has a row (they are no step input).

**The v13 changes per answer** (drafted here for a later v13 stage; nothing written into v13, `b1/inputs` or
`b1probes`):

- **Recommended answers (Q-155-102 to Q-155-106 option 1, Q-155-104 on the stop and not needed): none.** 3d's parent is
  o3c (no docs hop; `DOCS_HOP_ONE_IDS` stays "3c"); 3d is in `B1REF_COMMIT_ORDER`; the B1REF list and admit
  `fec84c53` stay; `A3_ALLOW` unset; the diag runs are no step input.
- **Q-155-102 option 2**, before 3d's **D1** (devcheck reads the same list, N-34) and gated steps: a dated text
  re-reading 105a from 3d; the B1REF list rows `ff2-arrow-destructured 1 3c reference` and `ff2-arrow-destructured 3d *
  manifest`; a change to run-step's (L108-110, stop 91), prestart's and devcheck's "written before commit 1" proof so that
  the new list is accepted (a frozen rule's change, owner-reserved; spec 2.6 item 3); a new `B1_LIST_SHA256` and
  self-test cases. No admit row, no allow row. 3e's design inherits the same need if it corrects R-3d-1 there.
- **Q-155-105 option 2**: admit rows for the moved step-b prepared hashes with a dated text, a new admit sum and list
  sum, and allow rows.
- **Q-155-104** (either form, if the owner continues): the owner route made per-id (answer, text and prior list per id;
  the record form naming 3d's answer; selftests 9n, 9w and new cases; a new list), with a filed
  `b1/c3d-g/stepc-owner.txt` listed before d; on the on-stop route also the carry of a, b and c (section 6).

## 11. The commit message (draft)

```text
SJL-15: read declarations and scopes from the model (SJL-15.5 commit 3d)

The lowering reads the model's declarations and scope kinds in place of the parser
bridge's hoisting lists (rows DE1, DE2 and SC1); no answer changes:

- Declarations: one pass over the model's scopes, made once per compile, gives each
  program, function body, static block, block and switch its declared names in source
  order, each once; imports and a module's *default* are left out, and a body var or
  top-level function named like a non-arrow function's parameter, which is that
  parameter's binding, makes no binding of its own. Every hoisting-list read of the
  lowering reads these lists. The for-loop pass keeps its output tree as it was and
  records, for each per-iteration block it builds, the loop's names and the body it
  replaced, so that the lowering composes that block's names from the model too, and
  the nodes it rebuilds when it renames a head binding, which keep no names as before.
  The separate bindings of a function whose variable environment is separate are read
  from the same pass.
- Scope kinds: a function's generator and async kinds reach its scope, its statements
  and the numeric loop planner from the model's facts.
- Cleanups: an unused parameter-name helper is deleted, the eval-boundary test reuses
  the facts the function already read, and a dangling documentation reference in the
  for-loop pass is reworded.

Left as they are: an arrow without parameter expressions whose body declares a var of a
parameter's name keeps its own body binding (for the arguments and aliases commit); the
compiler's own lexical-name collectors and its scope pushes (for the lowering commits);
the tests of eval code's own scope (for the resolution commit); the parser bridge,
which still builds its lists, and the for-loop pass's copy of them in its output tree
(until the bridge goes).

<the two attribution trailers, exact, last: inserted only into the message file written at commit time ($TRAILERS_FILE), which the message check reads>
```

Under Q-155-102 option 2 the first "Left as they are" clause is dropped and the Declarations bullet says "named like a
parameter of a function whose variable environment is not separate". Under Q-155-105 option 2 "and the for-loop
pass's copy of them in its output tree" is dropped and a bullet says the pass no longer copies them (a listed step-b
move). Under Q-155-106 option 2 the rebuilt-nodes clause reads "and the nodes it rebuilds read the model's names too
(a listed change toward the standard)". The message names no residual label, step label or file:line (greps).

## 12. Owner-reserved points (drafted questions; nothing asked)

Numbered from NEXT_Q `Q-155-102`, each at most 1,000 characters (checked by `rb17/work/fix/sec12.py`), headers at most
12 characters, option labels at most five words, options recommended first. **Not drafted as questions** [S]: the
equal-by-construction projection (3.1); the per-iteration and rebuilt-node records (3.1.5, 3.1.6); R-3d-2..R-3d-4,
R-3d-6..R-3d-8 placements (session readings; R-3d-4 keeps SC2's eval kind inside commit 3's series at 3g, 3.3); R-3c-3,
SI-3, CI-16 and (t)'s part taken; one commit, no split (3.0); the public-surface row for R4 (3.2, 3a's precedent); no new
B-1 probe (8). R-3d-5's placement outside the series is Q-155-105's.

| Question | Header | Ask | Blocks | Characters |
|---|---|---|---|---|
| Q-155-102 | `Q-155-102` | now | 3d's candidate (mk-tree), RB-18 | 701 |
| Q-155-103 | `Q-155-103` | before the candidate stage | 3d's diag checks; nothing gated | 616 |
| Q-155-104 (on-stop form, recommended) | `Q-155-104` | only on a timing-only step-c stop | 3d's step d and after | 590 with placeholders |
| Q-155-104 (up-front form, not recommended) | `Q-155-104` | now, only if the session takes this form | 3d's first gated step | 481 |
| Q-155-105 | `Q-155-105` | now | 3d's candidate (mk-tree) | 652 |
| Q-155-106 (contingent) | `Q-155-106` | only if the session prefers correcting at 3d (3.1.5); otherwise not asked | 3d's candidate (mk-tree) | 618 |

### Q-155-102: R-3c-1 at 3d (an arrow's body var of its parameter's name)

**Header:** `Q-155-102`. **Ask:** now (before the candidate: the screen's condition differs). **Blocks:** 3d's
candidate (mk-tree), RB-18.

> Q-155-102 (SJL-15.5, commit 3d). Commit 3c placed R-3c-1 at 3d: an arrow without parameter expressions whose body
> declares a var or function of a parameter's name keeps a fresh body binding (3c-19 gave undefined:undefined, node
> 5:6; B-1 probe ff2-arrow-destructured gives undefined, node 5). Q-155-100 told you it stays 'until 3d (105a)'. 3d
> reads the model's declarations; it can keep the bridge's rule (screen non-arrow functions only: no move) or apply
> the model's rule to every single-environment function, which corrects it and moves that probe. Your answer 105a
> reads the probe against the reference at every commit, 'any other move stops', and DE2's row expects no move. How
> should 3d treat it?

1. **"Keep; correct at 3e (Recommended)"**: 3d keeps the bridge's rule: no move, no v13 change. The residual (R-3d-1) goes to 3e, whose design asks you once about the arrow corrections together (R-3c-7's Annex B arrow sites and the fk-arrow rows).
2. **"Correct at 3d"**: 3d screens every single-environment function. ff2-arrow-destructured is then read against its manifest (5) from 3d. That needs a dated text, a B1REF list change and a change to the 'written before commit 1' rule for that list, before 3d's development checks; no admit or allow row.
3. **"Keep as 105a's residual"**: No placement in the series; recorded for later work as 105a says.

**Notes:** option 2's code is one condition; its only known gated move is that probe (ASV elsewhere: one bridge-only test
string, `SharedSyntaxBridgeTests` L50, which 3d does not touch; 0 in the vectors, the bundle and the J corpus; code built
at run time not scanned). Its v13 needs (section 10) include a frozen rule's change. Seen: 105a, 131a, 134a, 135a;
design-3d 3.1.4.

### Q-155-103: running 3d's 31 draft snippets

**Header:** `Q-155-103`. **Ask:** before the candidate stage. **Blocks:** 3d's diag checks at the candidate stage;
nothing in the gated steps.

> Q-155-103 (SJL-15.5, commit 3d). 3d is designed to change no answer: it rebuilds the bridge's hoisting lists from
> the model's declarations. 31 draft snippets exercise the shapes where the two could differ (duplicate names, escaped
> names, for-let blocks, parameter-named vars, the Function constructor, eval-declared arguments, functions rebuilt in
> a loop head); three shapes reach no gated input. Node's answers are known; 3c's rest on records (in part or by
> analogy) for 7 and on inference for 24. The decisive property is that 3d answers exactly as 3c. Diag budget is 0
> ((lxxiii)(4)). How should the drafts be run?

1. **"Diag runs on both (Recommended)"**: Two separate runs in 128a's form (budget two): the 31 drafts on o3c's build and on 3d's candidate, compared row by row. Any difference is a design revision before any gated step. Node's answers label the rows. Step d's inputs stay as they are.
2. **"Diag on 3d only"**: One run on the candidate (budget one, 135a's form), read against the predicted 3c answers. Rows whose 3c answer is only inferred cannot decide.
3. **"Record only"**: No run. The shapes are named in the design and in R4.

**Notes:** making them step-d inputs is not offered (89a, 94a: hashed before RB-4; a new reference run). The three shapes
with no gated input: the Function constructor's host filter (`3d-23`), mapped arguments with a var of a parameter's name
(`3d-04`), the rebuilt function in a loop head (`3d-30`). Seen: 128a, 135a; design-3d 7.

### Q-155-104 (contingent; pre-drafted under (lxxiii)(5)): a timing-only step-c stop at 3d

**Header:** `Q-155-104`. Two forms; **the session recommends the on-stop form** (section 6, with the v13 fix's real
shape and the carry the on-stop route needs).

**On-stop form** (asked only if 3d's step c stops on the timing key alone; `<...>` filled from `check-step.txt` and
`timing.txt`). **Blocks:** 3d's step d.

> Q-155-104 (SJL-15.5, commit 3d, step c). The timing test (2,000 vs 500 top-level functions, bound 8.0x) failed at
> 3d's step c, <ratio>x (<wide> ms vs <base> ms); its same-binary 35c rerun passed in <duration>. Your answer 136a was
> for 3c only: '3d-3g keep 90a's end (no leniency)', so the stage stopped. 3d adds one linear pass per compile and no
> per-declaration lookup beyond the bridge's. History: 4 of 12 first takings of the commits and the reference failed
> (8.1x to 9.4x) and passed their rerun, 3c's among them. Every other step-c test passed as at 3c. How should this
> taking be read?

1. **"Host timing, continue (Recommended)"**: For 3d only: both takings are reported and c maps to c-35c. Before d, a v13 fix stage makes the owner route per commit (answer, text, prior list), carries 3d's a-c and changes its self-tests. Then d, the e steps and the commit. Both failing still stops.
2. **"Host timing, 3d to 3g"**: The same for the rest of the series. This reads 90a and 136a wider, with one v13 change.
3. **"Measure first"**: A locked measurement (72a's form) before reading the taking.

The both-failed form asks the same facts with "Measure first (Recommended)", "Retake step c once", "Hold 3d".

**Up-front form** (not recommended; asked before 3d's first gated step if the session chooses it). **Blocks:** 3d's
first gated step.

> Q-155-104 (SJL-15.5, commit 3d, before its gated steps). Your answer 136a kept 90a's end for 3d-3g. 4 of 12 recorded
> first takings of step c's timing test failed just above the 8.0x bound and passed their same-binary rerun; 3d adds
> only linear work. A fail-then-pass at 3d will stop the stage; continuing then needs your answer and a v13 fix stage
> (the owner route made per commit, and a carry of steps a-c). Should a timing-only fail-then-pass at 3d be read now,
> before the steps?

1. **"Ask on the stop (Recommended)"**: Keep 136a; ask only if it happens (about 1 in 3).
2. **"Host timing for 3d"**: Before step a, a v13 fix stage makes the owner route per commit and adds 3d with a dated text; no carry is needed. A fail-then-pass then continues under a filed record; both failing stops.
3. **"Host timing, 3d to 3g"**: The same for 3d to 3g, with one v13 change.

### Q-155-105: the for-loop pass's copy of the bridge list (134a's "every")

**Header:** `Q-155-105`. **Ask:** now. **Blocks:** 3d's candidate (mk-tree): option 2 changes ForLoopPreparation's
L1001-1005 and needs v13 and admit work before the gated steps.

> Q-155-105 (SJL-15.5, commit 3d). Your answer 134a says '3d still moves every hoisting-list read'. 3d moves every
> read the compiler's lowering makes: it reads the model's declarations. One read in the compiler folder is not the
> lowering's: the for-loop pass copies a loop body's bridge list into the tree it prepares, and step b hashes that
> tree. 3d can keep that copy, so step b moves nothing, and drop it when the bridge goes (commit 10, outside commit
> 3's series); or stop the copy at 3d, which moves step b's prepared hashes for loops whose body declares names (count
> not yet known) and needs admitted and allowed rows. How should 3d treat the copy?

1. **"Keep to commit 10 (Recommended)"**: The pass keeps copying the list into its tree until the bridge goes at commit 10; the lowering reads only the model. No step moves; no v13 change.
2. **"Stop the copy at 3d"**: The tree holds no list from 3d. Step b's prepared hashes move for those loops: a dated text, admit rows, allow rows and a new v13 list before 3d's gated steps.
3. **"Count the moves first"**: A paper count of the step-b rows the stop would move, then this question again with the count.

**Notes:** drafted because reading 134a's "every" as the lowering's reads only, after runs were seen, is an owner answer
read differently (records lens, blocking). Option 1 places a commit-3 cell's remnant at commit 10, outside the series,
which design-3c's R-3c-4 rule does not allow without you. Seen: 134a, 131a, 132a; design-3d 3.1.6, R-3d-5.

### Q-155-106 (contingent): the nodes the loop head's rename rebuilds

**Header:** `Q-155-106`. **Ask:** only if the session prefers correcting at 3d (3.1.5); the design recommends keeping 3c's
answer, which needs no answer. **Blocks:** 3d's candidate (mk-tree), if asked.

> Q-155-106 (SJL-15.5, commit 3d). In a for loop's head the compiler rebuilds a function or block that names the
> loop's const or let binding, and the rebuilt copy loses its declaration list, so a var declared in that function is
> not hoisted (3c's answer; node gives the standard's). No gated input holds the shape (0 in test262, the corpora, the
> step inputs and the sources). 3d can keep 3c's answer by recording the rebuilt nodes (the design's recommendation,
> no change), or read the model's lists for them, which corrects the answer. Your answer 131a says any unlisted answer
> change stops to you. Should 3d correct it?

1. **"Keep 3c's answer (Recommended)"**: 3d records the rebuilt nodes and gives them no list, as at 3c. The residual (R-3d-8) goes with the lists at commit 10, or by a later answer.
2. **"Correct it at 3d"**: Listed as 3d's one answer change, toward the standard; reach 0 on every gated input; draft 3d-30 shows it. No v13 change.
3. **"Fix the rebuild instead"**: The AST's rebuild copies the lists: outside the compiler folder (83a), a separate change you would place.

**Notes:** found at review (model-soundness lens); node prints `undefined,2,undefined` for `3d-30`, 3c's answer is an
inference. Seen: 131a, 83a; design-3d 3.1.5, R-3d-8.

## 13. Risks the review should test

1. **Equality of the lists** (3.1.2): H1-H4 against `BridgeScopes.Hoisting` L232-255 line by line; the model's `Scopes`
   hold the tables' instances (SemanticModel L259-266); `FactsOf(FunctionNode).ParameterNames` is the bridge's
   `functions[node].ParameterNames` (the same `FunctionFacts` instances); H2 keyed on `Scope.Kind == Function` and node
   `FunctionNode { IsArrow: false }` as L238; the empty list is `Sequence<StringSpan>.Empty` as L235/L254.
2. **The keys** (3.1.1, 3.1.5): every lowering site finds its scope; the function body by reference (L192's test) and the
   function's offset (Function or StaticBlock); the program by kind; the if-clause block at the `FunctionDeclaration`
   offset; no synthetic block meets a key (3.1.5's list); the program's `tokens.Leading()` start is never used as a key.
3. **The throws**: a second scope at one (kind, offset) throws at compile, which at step a is a crash on an accepted
   input (a stop). The design claims none exists; the review should test it against `DeclarationsWalk`'s scope creation
   (L1779, L2072-2116, L2423, L2574, L2991-2997, L3098-3135, L3188-3198, L3369-3377).
4. **H4's source** (3.1.2): `code.Source` and the bridge's `tokens.Source` are one string and the model's offsets are in
   its coordinates (a direct eval's source, a Function constructor's synthesised source, a module).
5. **The for-loop record** (3.1.6): every per-iteration block built at L990 is recorded, with `hoisted` passed exactly as
   L1001-1002 passes it; `CombineHoisting` moved unchanged; `Prepare`'s output byte-identical (step b); a nested loop's
   blocks; the copy-back try/finally bodies (L895-896) read as empty as today.
6. **R-3c-3** (3.2): `fx == null || isAsyncFunction` keeps the program root's and member-init scope's generator
   parameter; the block constructor copies both flags; VisitReturnStatement's pattern; NumericLoopPlanner's caller.
7. **SC2's eval kind** (3.3): 3d leaves all eight tests on `isDirectEvalCompilation` and reads no goal; 3g's design
   answers 118a.
8. **Identity on the gated inputs** (7.3, 9): any move of an existing snippet, probe, vector, test or row stops (94a,
   105a, 131a); step b's prepared hash.
9. **Step c** (6): one pass, O(1) lookups, no per-block scan; a fail-then-pass stops (Q-155-104).
10. **CI-13** (5.4): no new scope level between a function's root and its body block.
11. **Public surface** (3.2): the R4 row for `FastFunctionScope`'s constructor and properties.
12. **The rebuilt-node record** (3.1.5): every `AstBlock` and `AstSwitchStatement` that `Replace` creates at L933 and
    L960 is recorded (original set by reference, then the result's); a node kept by reference is not; `DeclarationsOf`
    tests the record first; no other compiled tree is rebuilt by an `AstReduce` in the folder.
13. **The node guards** (3.1.1): a missing program scope and a `Function` scope on a `ProgramNode` throw, never key.

## 14. Changes at review

RB-17's fixer, 2026-12-16 (from 01:24Z). Four lenses reviewed the designer's text `30ff2e0f`: model soundness (1
should-fix, 2 nits), predictions (2 should-fix, 4 nits), records (1 blocking, 2 should-fix, 4 nits), feasibility (3
should-fix, 5 nits). Each finding was checked against the files it names (read only: o3c by `git show`/`git grep` with
`GIT_OPTIONAL_LOCKS=0`, v13 and the records) before any edit. Pre-fix package: `rb17/work/pre-fix-rb17/` (40 files).
Nothing owner-reserved was decided: three new questions are drafted (Q-155-105; Q-155-106 contingent) and Q-155-102 to
Q-155-104 were redrafted.

| Lens, # | Severity | Finding (short) | Outcome |
|---|---|---|---|
| Model soundness 1 | should-fix | AstReduce's rebuilt blocks, switches and function bodies (L933, L960) would read the model's lists: not identity | Fixed: held (AstVisitor.cs L245, L253, L394, L484 read at o3c; the only Replace calls). 1, 2, 3.0, 3.1.5: the rebuilt-node record keeps o3c's answer [S, recommended]; R-3d-8; draft `3d-30`; risk 12; the alternative (an edition-ward change on 0-reach shapes) is the owner's under 131a: Q-155-106, contingent |
| Model soundness 2 | nit | Function map should filter on node type | Answered: 3.1.1 guards (FunctionNode only; StaticBlock only; else throw) |
| Model soundness 3 | nit | copy-back and nestBody paths not exercised | Answered: 3.1.6 explains both; draft `3d-31` (node `02,12,function:5,5`) |
| Predictions 1 | should-fix | option 2 needs no admit or allow row | Fixed: held (check-step-v13.py L34-37, L861, L981, L929-933, L991-994; 3a's precedent). 3.1.4(c), 9, 10, Q-155-102 option 2, the allow draft (no row under either option), SESSION-RESPONSE |
| Predictions 2 | should-fix | `$REF` cells and labels of 3d-05, 3d-25 and the totals untagged | Fixed: 7.2 cells and the totals tagged [inference] with their bases; `expected-rows.tsv` gains a `$REF basis` column (generator revision 2) |
| Predictions 3 | nit | option 2's ASV gap can be closed | Answered: 3.1.4(a)(c), 9 and Q-155-102's notes cite the C# literal scan (ASV 1, bridge-only; PSV 11); Issue845, Issue695, Track1 added |
| Predictions 4 | nit | step b "none moved" loose | Answered: 3.1.6, 9 (698 admitted outcome moves; no prepared-hash-only move) |
| Predictions 5 | nit | step e classes missing | Answered: 9 (FORIO 8, CATP 2 in e-class-neg; CDECL 3 in e-eval-neg) |
| Predictions 6 | nit | spec L691; "4 of 12" basis | Answered: spec L725 (1); 6 and Q-155-104 state the basis (4 of 14 with the verification takings) |
| Records 1 | blocking | R-3d-5 keeps ForLoopPreparation's copy past 3d against 134a's "every" without the owner | Fixed: held (records L1125; L1003-1005 at o3c). 1, 2, 3.1.6, 5 cite 134a; **Q-155-105** drafted (keep to commit 10 recommended; stop at 3d; count first); the candidate (mk-tree) waits for it; not taken: a session reading that the copy is no "read" |
| Records 2 | should-fix | eleven more stage slips unrecorded | Fixed in the log (late DEPARTURE lines for the designer, readers and lenses, and a CORRECTION of lines 2-3); SESSION-RESPONSE decision 17 now names the full list |
| Records 3 | should-fix | SI-3 edits CI-13's boundary block; wrong lines | Fixed: 3.4 and 5.4 cite L353-358 at o3c and state the [S] reading (value-identical; CI-13 stays at 3e) |
| Records 4 | nit | log L2-3 times "from their notes" | Answered: CORRECTION in the log (stat times; "the stage's readers") |
| Records 5 | nit | spec L691; re-plan's "SC2" label | Answered: 1 (L725); 3.2 (corr's SC1 cell governs under 132a/(u)) |
| Records 6 | nit | [RECORDED] for the readers' comparisons | Answered: retagged [scan] in 3.1.6 and 9 |
| Records 7 | nit | (lxxviii)'s late recording of the verifiers' slips not named | Answered: done by this stage's closer (actions-v13.log L12725-L12739); SESSION-RESPONSE |
| Feasibility 1 | should-fix | SC2's eval kind may be "reading the goal" (118a) | Fixed: 3.3 states 118a's recorded question; 3d leaves all eight tests on the flag and places them at 3g with R-3d-4 [S]; 3d reads no goal; declared list 13 files (VisitVariableDeclaration.cs dropped); 2, 3.0, 4, 5, 11, 13 |
| Feasibility 2 | should-fix | Q-155-104's v13 change understated | Fixed: 6, 10, Q-155-104 (per-id answer, text, prior list; record form; selftests 9n, 9w; new list; the carry on the on-stop route, none up front) |
| Feasibility 3 | should-fix | option 2 needs the "written before commit 1" rule changed, before D1 | Fixed: 3.1.4(c), 10, Q-155-102 option 2 (a frozen rule's change, owner-reserved; before D1; 3e inherits it) |
| Feasibility 4 | nit | A3_ALLOW unset under option 1 | Answered: 10 |
| Feasibility 5 | nit | greps fail residual labels and file:line in comments | Answered: 3.0 "Comments"; 11 |
| Feasibility 6 | nit | staging does not fit v13 | Answered: 3.0, 7.4 (staging only in `src`; D1 on the full candidate) |
| Feasibility 7 | nit | size likely low; declared list must track the diff | Answered: 3.0 (a range; any list change is a design amendment before mk-tree) |
| Feasibility 8 | nit | no throw for a missing program scope | Answered: 3.1.1 |

**Also changed by the fixer:** 0 (status); 7.1, 7.2 (31 drafts, node answers `node-answers-r2.tsv` `f84fea79`, scan
`snippets3d-r2`); 12 rewritten whole by `rb17/work/fix/sec12.py` (lengths checked: 701, 616, 590, 481, 652, 618); 13
(risks 7, 12, 13). The designer's own figures not named above stand.
