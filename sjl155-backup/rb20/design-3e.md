# SJL-15.5 B-1 redo, stage RB-20: the design of commit 3e, `arguments` and Annex B aliases (a new text, written 2026-12-16)

## 0. What this text is [S]

- **Written on 2026-12-16** (stage RB-20, paper only) under the owner's answers 131a ("3e the arguments object, the
  compiler's own direct-eval scans and the remaining Annex B aliases, with 3a's open leftovers ... Any unlisted answer
  change stops to you. ... 3e carries that risk most"), 132a with the session reading **(u) of 132a** (records L1122:
  "the correspondence table ... field 5 at 18345e2b governs which rows commit 3 owes"; not the dated 12-06 text's
  reading (u) about window-1 probe moves, decision-rule-revised-2026-12-06.md L53 [RECORDED; the label collides, the
  rows-and-model reader]), 87a's standard (a fresh, reviewed paper design with predictions before any gated run), 90a
  and 136a (no step-c leniency after 3c), 105a, and 134a-139a, in particular **137a** (records L1137: "the residual
  (R-3d-1) goes to 3e, whose design asks the owner once about the arrow corrections together") and **139a** (records
  L1139: ForLoopPreparation's copy stays "until the bridge goes at commit 10"). It was written **after runs were
  seen** (3a to 3d's gated steps). Section 14 records the review's changes.
- **Inputs**: the records `sjl-rest2/common-rules-1118-reconstructed.md` (`54db9e66`; answers 59b, 74a, 79a, 83a,
  87a-139a; rulings (xl)-(lxxxii), (lxxxii) at L1145 for 3e's budgets); the re-plan
  `s155/rb13/replan-b1c2b-2026-12-15.md` (`c1169db4`; 3.3 L257-L312); the models `rb17/design-3d.md` (`bc7601af`),
  `rb14/design-3c.md` (`a7e2a1fa`; R-3c-1 L490, R-3c-6 L495, R-3c-7 L496), `rb2c/design-3b.md`,
  `rb8/carried-items.md` (CI-5..CI-14 L149-L296), `rb8/design-3b-amendment-2026-12-15.md` (4.1 placements, R-3b-14 at
  its last row); how 3d was carried (`b1/c3d/diag-2-reading.md`, `b1/c3d-g/*/check-step.txt`, `rb19-wf-output.md`
  L283 next_facts); the three RB-20 readers (scratch under `rb20/work/read-*`); the correspondence rows at Broiler.JS
  `18345e2b` (`correspondence.tsv`, header L6, AB1 L12, FF3 L15, FF5 L17, FF6 L18, FC1 L28); code at **o3d**
  `34e40da4` (worktree `/home/user/js-sjl155`, HEAD = sjl-15-5 = o3d, clean; `git show`/`git grep` with
  `GIT_OPTIONAL_LOCKS=0`); the library in-tree at `Broiler.ECMAScript/Broiler.ECMAScript.Frontend` (a ProjectReference,
  no package pin); v13 read only (`spec-v13.md`, `lib-v13.sh`, `check-step-v13.py` L25-37, L574-600, L855-885,
  L1000-1018, `admit-v13.tsv` `fec84c53`); config-v13.sh not read.
- **Tags** as design-3d 0: `[code]` at o3d (`C/` = `Broiler.JS/Broiler.JavaScript.Compiler/`, `P/` =
  `Broiler.JS/Broiler.JavaScript.Parser/`, `F/` = the Frontend); `[RECORDED]` a record with file:line; `[scan]` this
  stage's scans (the tests reader's `work/read-tests-and-moves/scan3e.js` `dd689e56` and `scan-dx.js` `424f1bfb`,
  approximate restatements of the spec, not of the model; `work/design/cross_ci_3e.py`); `[oracle]` node v22.23.5
  (`/opt/node22/bin/node`, `work/design/run-node.js` byte-equal to rb17's `25545466`); `[spec]`; `[inference]`;
  `[open]`; `[LOST]`; `[S]` a session point with its alternative not taken.
- **Status.** The designer's draft, **revised by the fixer** after four review lenses (model-soundness, predictions,
  records, feasibility; section 14 lists every finding and its outcome). No candidate exists; nothing was built or run but node v22.23.5 and
  `python3 -I -B` (3.13.18) under `rb20/work/`. Owner-reserved points are drafted in section 12 from **Q-155-107**
  (Q-155-107 to Q-155-112); nothing is asked, admitted or decided. The draft snippets (`snippets-3e/`) and the draft
  development expected file are no step input. No model identifier or e-mail address appears in this package; the
  message draft carries a placeholder for its trailers.

## 1. What binds commit 3e

**The rows** [RECORDED, corr `18345e2b`; fields row | COL | fact | class | commit that moves it | check | expected |
flagged; the rows-and-model reader's word-for-word copies, re-read here]:

- **FF3** (L15): "3 (EnvironmentFacts.Arguments/ArgumentsNeeded/ArgumentsMapped replace materialisation on reference
  and MentionsArguments) | probes V001-V008; CS Issue912ArgumentsShadowTests, Issue914ArgumentsParamVarEnvTests; window
  1's probe families ... | no move | K14 (the block-function arguments family of answers 32-34, CR:90-104): no row;
  stop, Q-155-7".
- **FF5** (L17): "Correction of Broiler.JS for an arrow's direct eval (V015); same otherwise | 3
  (EnvironmentFacts.DirectEvalInParameters/DirectEvalInBody, Resolution Dynamic, per function and arrow) | probe V015;
  vector semantics/scopes/ff5/0004 (part E); CS DirectEvalClosureScopeTests; t262 eval-code subset | C1 FF5 (C1T:21):
  V015 2 -> 1; parts A, D, E | K5 ((eval)(...) as a direct call, SL:4190-4192): a move beyond an arrow's direct eval is
  no row; stop, Q-155-7". V015 and `ff5/0004` moved at 3a and are admitted (admit L2259, L2149); FF5's **rest** is the
  compiler's own two AST scans (131a "the compiler's own direct-eval scans").
- **AB1** (L12): "3 (AnnexBAlias, BindingKind.BlockFunctionAlias, Declaration.IsIfClauseFunction replace the
  AnnexBFunctionNames reads) | probes V023-V030; vectors semantics/annex-b ...; t262 annexB subset | no move | K1 (an
  arrow's parameter, an arrow with non-simple parameters, a later lexical declaration; t262
  annexB/language/global-code/script-decl-lex-collision.js failing at W2's base ...): ... no row; stop, Q-155-7".
- K1, K5 and K14 read the same in `predeclared.md` L177, L181, L190 [RECORDED].

**So** field 7 expects **no move** for FF3 and AB1 and none beyond V015 for FF5; every flagged move is "no row; stop,
Q-155-7". 3e's own reading of its rows (section 3) finds **predicted moves on gated inputs under the model's rules**
(section 9): this design therefore **predicts them, drafts their owner questions before the gated steps** (101a's form;
re-plan 3.3 L291-L299), and gives for each the option of keeping the base answer where that is possible.

**Readings and rulings** [RECORDED]: reading (s) (one family per 3x commit); reading **(t)** (12-06 L53): "the
parameterBindings gap ('arguments' left out of FDI's parameterBindings) is carried to A-3's records"; 53b (12-06 L51):
"Commit 3 tests `alias.Kind == BindingKind.Arguments` (or identity with the model's Arguments binding) in place of the
name and node-kind test" (3a does it for `arguments`, `C/FastCompiler.cs` L829-841); (lxxiii)(7): "every 3x paper check
rescans all four" CI-11..CI-14, and CI-11, CI-12, CI-14 placed at 3e, CI-13 "with the commit that changes
TryResolveEvalShadow's name test or the boundary checks, else 3e"; (lxxxii) (L1145): 3e's budgets "compile <=6 and
development <=3; diag 0 and modules 0 unless the owner grants a run"; 74a (no Frontend change); 83a (a fix outside the
compiler folder is the owner's: Q-155-112); 94a, 98a (a move against the previous commit is allowed only when its new answer is
admitted against the reference, "equal to it, or a NOTE", check-step-v13.py L29-31, and named in an allow file written
before the first gated step); 105a (records L975: `ff2-arrow-destructured` read against the reference "at every
commit ... any other move stops"); 121a (R-3a-6: 121a keeps 3a-38's base answer `undefined` as an EXPECT row, records
L1052; the bridge fix is the owner's in the re-plan's and the amendment's words, not 121a's); 122a (3a-10/3a-21 EXPECT
`function|object`, `param|object`, R-3a-5 recorded); 125a, 126a, 129a (3b-17's TypeError admitted away, admit L2336);
139a (the for-loop pass keeps its copy to commit 10).

**The step inputs** [RECORDED, brief]: B1_PROBES `b1probes-86`, B1_SNIPPETS `snippets-d-82`, `$REF` `s155/ref`
(MANIFEST `93158930`), admit `fec84c53`, B1_LIST_SHA256 `512ac15c...8111`; previous gated commit 3d, A3_PREV
`b1/c3d-g` (label map `ec12c563`, the identity; `c/rows.tsv` `94df923a` = `$REF/c`); commit id 3e. **3e's parent is o3d
directly** (`DOCS_HOP_ONE_IDS="3c"`; no docs hop). 3d's SUMMARY lines [RECORDED, `b1/c3d-g/*/check-step.txt`]: a
`stop=0 note=1374 rows=213926`, b `note=700 rows=107196`, c `note=0 rows=7552`, d `note=189 rows=111716`, e-eval-neg 694,
e-annexb-neg 2102, e-class-neg 5924 rows, each `stop=0 note=0`. **Facts for the v13 side** [spec + code]: 3e is in
`B1REF_COMMIT_ORDER` (`1 1a 1b 1c 2 3a 3b 3c 3d 3e 3f 3g`, spec-v13.md L725; config not read); 3e deletes no file, so
`deleted.txt` is empty (pathguard-v13.sh); the allow file is a cont-list filing listed by the commit's first launch
(run-step-v13.sh L165-172), not a v13 list change. **The 12-06 text's reading (u)** (L53: window-1 probe moves k01, k02,
k07, w12, "asked there as Q-155-7 if they remain") is not engaged at 3e: none of 3e's predicted moves (7.3, 8) is one of
those probes.

**Findings that shape the design** [code + oracle]:

1. **FF5's rest is not a word-for-word swap.** Two AST scans remain (`C/Expressions/FastCompiler.VisitIdentifier.cs`
   L158-270: `ParametersContainDirectEval`, `BodyContainsDirectEval`, `ParameterDirectEvalDetector`; any `eval(`
   callee of any strictness, descending into arrows but not into non-arrow functions or classes, L246-269). Their only
   callers are `C/Declarations/FastCompiler.CreateFunction.cs` **L437-440** (eager `arguments`) and **L1153-1155** (the
   scalar-replacement gate) [code: `git grep`]. `DirectEvalInParameters`/`DirectEvalInBody` count only **sloppy**
   candidates in **own** code (`F/SemanticModel.cs` L1378-1392, L1456-1462), so at L1153-1155 they would let a strict
   direct eval meet scalar locals (`s12-offset-key` `key-in-strict-function`, node `strict`; draft 3e-04). The fact that
   matches each site's purpose is another one: L437 is `ArgumentsNeeded`'s eval half (FF3), L1153 is
   `DirectEvalOrWithWithin` (any strictness, transitive), already copied into the per-function facts at o3d
   (`C/Syntax/FastCompiler.ModelFacts.cs` L249-254, L370-372).
2. **AB1's lists from the model differ from the bridge's in three ways, and only K1's shapes move** [code:
   `P/Bridge/BridgeScopes.cs` L188-226 against `F/DeclarationsWalk.cs` L825-981; corrected after the model-soundness
   lens]: (i) the bridge admits a block function named like an **arrow's parameter** (arrow parameters are never
   `Declare`d) and one withheld by a **later** lexical declaration (its test covers only names already passed,
   L209-215); the model refuses both; (ii) the bridge lists a name the variable scope already declares as a var or
   function, the model gives that existing declaration (harmless: the hoisting loop makes the same binding); (iii) the
   bridge lists `arguments` for arrows, which 3e keeps where the model's alias is an existing var of the arrow
   (`3a-39`, a step-d input). Elsewhere they agree (3.3).
3. **The FF3 facts are narrower than the compiler's mentions**, and the mapping is decided today by the strictness of
   the code where the first reference is compiled (`VisitIdentifier.cs` L626: a strict arrow, a class heritage), not by
   the owner's facts.
4. **The storage refusal must keep the counter tests** [code + RECORDED; the feasibility lens]:
   `ScalarParameterTests.AReachableParameterKeepsItsCell` (exact counters) holds `(function (a, b) { var arguments;
   return a + b; })` at 0 scalar locals (L72); `ArgumentsMapped` is false there, so 3.1 item 4 also refuses a `var
   arguments`.
5. **Some of 3e's reach is in step-d inputs the readers' classes did not name** [scan: `work/fix/scan-fix.js`]:
   `3a-39-arrow-var-arguments` (finding 2 (iii)), the class field initialisers of `s12-offset-key` and
   `s12-eval-scopes`, and the indirect-eval reads of `3a-25`/`3a-27`; each is traced unchanged (3.1-3.3).

## 2. The rows 3e implements, and what it leaves [S]

| Row | What 3e takes | Model members read | Lowering sites [code at o3d] | Expected |
|---|---|---|---|---|
| **FF3** | the arguments binding's existence at a program root (none: R-3a-5; a host-argument root keeps its object), its eager creation, its mapping and the scalar-parameter and tiering refusals read the model's facts; `MentionsArguments` deleted | `EnvironmentOf(node).Arguments`, `.ArgumentsNeeded`, `.ArgumentsMapped`, `.DirectEvalOrWithWithin` (copied per function); the Function scope's `var arguments` declaration (3d's one pass) | VisitIdentifier L424-549 (program root), L617-661 (L626 mapping); Resolutions L605-612 (the chain's program-root guard); CreateFunction L145-149, L437-440, L643, L1080-1115, L1141-1172, L1232-1252; FastFunctionScope L358-365 | moves predicted (section 9; Q-155-108) |
| **FF5** (rest) | both AST scans deleted: L437 by FF3's eager rule, L1153 by `DirectEvalOrWithWithin` (named to the owner in Q-155-108) | `DirectEvalOrWithWithin` (any strictness; class keys, heritage and field initialisers) | CreateFunction L437-440, L1153-1155; VisitIdentifier L158-270 deleted | one predicted move (`key-in-heritage`, Q-155-108); field initialisers and K5 unmoved on every gated input; the architecture test outside the folder (Q-155-112) |
| **AB1** (rest) | the function bodies' and the program's Annex B entry lists from `AnnexBAlias` (`BlockFunctionAlias`) per variable scope; `IsIfClauseFunction` at VisitIfStatement's clause test; the copy-out's `arguments` alias read widened to `VarOrFunction` in a separate environment (R-3a-7); `arguments` in an arrow's list where its alias is an existing var of the arrow | `AnnexBAlias`, `BindingKind.BlockFunctionAlias`, `Declaration.IsBlockFunction`, `.IsIfClauseFunction`, `ScopeOf`/`ParentOf` (59b's walk) | Resolutions L118-120, L138-159, L360-372 (the walk); CreateFunction L407-415; VisitBlock L35-36, L64-81 (reads the handed list); VisitProgram L285-300; FastCompiler.cs L829-848; VisitIfStatement L20, L25, L40, L47 | moves predicted (K1: Q-155-107, Q-155-108); 3b-17 back to `$REF` |

**Left** [S]: ForLoopPreparation L1097-1098's copy of the source body's list into the prepared tree (**139a**, to
commit 10; re-plan 3.3's "ForLoopPreparation" item is superseded by 139a: the lowering never reads that copy at o3d,
since it reads `AnnexBFunctionNames` only on a function's body block and on the program [code: `git grep`]); the
bridge's own computation (`P/Bridge`, commit 10, 83a); the copy-out's blocking test and target search for names other
than `arguments` (`IsAnnexBHoistingBlocked` L923-940, `GetAnnexBOuterBinding` L942-970: not an `AnnexBFunctionNames`
read; R-3e-3); eval code's Annex B (eval-kind tests at 3g with R-3d-4); R-3a-4 (i)/(ii), R-3b-14, CI-14's coverage
limit and R-3e-9 (owner-reserved, Q-155-111; section 3.6).

## 3. The change

### 3.0 Files (declared for the path guard; all inside the compiler folder) [S]

| # | File | Change |
|---|---|---|
| 1 | `C/Syntax/FastCompiler.ModelFacts.cs` | `FunctionParameterFacts` gains `HasArgumentsBinding` (`Arguments != null`), `ArgumentsNeeded`, `ArgumentsMapped`, `IsArrow` (`FunctionFacts.Kind == FunctionKind.Arrow`); `MapFunctionFacts` (L361-372) copies them from the `environment` and `facts` it holds; `IsArrowOf(AstFunctionExpression)`; `AnnexBEntryNamesOf(AstFunctionExpression)`; `IsScriptAnnexBAliasName`'s comment (L630-635) restated, since VisitProgram now reads that list; `DeclaresVarArguments` (the Function scope's `var arguments`, read as `SeparateVariableNamesOf` reads it) and `ArgumentsVarInCells` (3.1 item 4); **under Q-155-107 option 1** L491-493's screen applies to every function unless `HasSeparateVariableEnvironment` (R-3d-1) |
| 2 | `C/Syntax/FastCompiler.Resolutions.cs` | `MapArgumentsAlias` and `MapScriptAnnexBAlias` (L307-372) folded into one per-declaration read `MapAnnexBAlias`: the alias kind of **every** block function (`AnnexBAliasKinds`, keyed by its function's offset) and the `BlockFunctionAlias` names per variable scope (`ScriptAnnexBAliasNames`, unchanged, and a new `FunctionAnnexBAliasNames` by the variable scope's node offset); the if-clause functions' offsets (`IsIfClauseFunction`); `arguments` in an arrow's list where its alias is `VarOrFunction` of the arrow (3.3); **under Q-155-108 option 1** the program-root guard of `ArgumentsChain` (L605-612) deleted (3.1 item 1); Kind reads L617, L660, L680 |
| 3 | `C/Declarations/FastCompiler.CreateFunction.cs` | L413-415 hands over the model's list; L437-440 eager rule; L643 tiering reads `ArgumentsNeeded`; L1095 refuses on `ArgumentsMapped || ArgumentsVarInCells`; L1141-1172 gate on `DirectEvalOrWithWithin`, no `mentionsArguments` out; `ScalarReplacementHazardDetector.MentionsArguments` deleted; ten Kind reads (L103, 108, 129, 202, 276, 599, 609, 637, 994, 1004) |
| 4 | `C/Expressions/FastCompiler.VisitIdentifier.cs` | L158-270 deleted (the scans); the `arguments` branch leaves a program root to the ordinary resolution (Q-155-108 option 1), except a root with host argument names (the CommonJS wrapper keeps L548); L626 mapping by the root function's `ArgumentsMapped`; Kind reads L370, L503 |
| 5 | `C/Statements/FastCompiler.VisitProgram.cs` | L285-300 enumerates the model's Script alias names (`programAnnexBAliasNames`, read since 3b) in place of `program.AnnexBFunctionNames` |
| 6 | `C/Statements/FastCompiler.VisitBlock.cs` | Kind read L111 (the hand-over at L35-36 and the loop L64-81 are unchanged in form: they read what CreateFunction hands over) |
| 7 | `C/FastCompiler.cs` | copy-out L829-841: a `VarOrFunction` alias of `arguments` in a non-arrow function with a separate environment sets that var (R-3a-7, Q-155-108 option 1); **under Q-155-107 option 1** L843-848 deleted (R-3c-7); Kind reads L733, L864, L1202 |
| 8 | `C/Scope/FastFunctionScope.cs` | `MentionsArguments` (L358-365) deleted (a public property: R4's public-api row, 3d's precedent) |
| 9 | `C/Expressions/FastCompiler.VisitCallExpression.cs` | Kind reads L172, L210, L807, L848 |
| 10 | `C/Expressions/FastCompiler.VisitAssignmentExpression.cs` | Kind read L213 |
| 11 | `C/Expressions/FastCompiler.VisitUnaryExpression.cs` | Kind read L68 (CI-11's site) |
| 12 | `C/Expressions/FastCompiler.VisitObjectLiteral.cs` | Kind reads L458, L535 |
| 13 | `C/Statements/FastCompiler.VisitIfStatement.cs` | the four clause tests (L20, L25, L40, L47) also require the model's `IsIfClauseFunction` for the clause's function (Q-155-108 option 1), and throw where the AST's `IsStatement` clause is not in the model's set (3.3) |

**Unchanged** [S]: `ForLoopPreparation.cs` (139a), `DirectEvalSupport.cs` (no `Execute` signature change, 3.6),
`TieringRecompileContract.cs` (its parameter keeps its type; the caller passes the fact), `FreeNameScan.cs` (its
L210 Kind read is FC1's walker, 3g), `CreateClass.cs` (`createClass`/`forceStrictMode` are the caller's arguments, 3.5),
the bridge, the AST (`AstBlock.AnnexBFunctionNames` stays), the Frontend, the engine, tests, projects, and
`scripts/performance/tests/test_phase3_architecture.py` unless Q-155-112 option 1 adds it (outside the folder, 3.2).

**The declared list follows the answers** [S]: under Q-155-108 option 2 files 13 and the R-3a-5/R-3a-7 parts drop and
FF3/FF5's scan parts stay (section 12); under Q-155-107 option 2 or 3 the R-3d-1 and L843-848 edits drop. Each answer
fixes the list **before mk-tree** as a design amendment (3d's rule: "N changed, N declared"); under Q-155-112 option 1
the list gains the architecture test under a declared `--allow-prefix scripts/performance/tests/` (14 files).

**Comments** [code + S]: new and reworded comments cite rows, answers and readings, never a residual label
(`R-3e-n`, `R-3a-n`), a step label, a `b1/` path or a `<file>.cs:<line>` (`greps-v13.sh` L20).

**Size** [inference; revised]: about +290 to +420 / -200 to -265 lines in 13 files (the scans' deletion about -110; the alias
pass about +60; FF3 about +60 / -40; the 28 Kind reads about +/-30; R-3a-5, R-3a-7, R-3c-7, R-3d-1 and IsIfClauseFunction
about +40 / -15; the review's additions, about +30 / -5; comments). Comparable to 3d (13 files, +430/-93) [code: `git diff --stat d34e5279 34e40da4`].
**One commit** [S]: the change is coupled at the name `arguments` (FF3's mapping, FF5's L437, AB1's copy-out and the
holder's list skip all meet in CreateFunction, VisitBlock and FastCompiler.cs), and 131a fixed one 3e. The split that
would be clean (AB1 alone, then FF3+FF5) is offered to the owner only inside Q-155-108's third option, not asked on its
own. *Not taken:* a separate split question (131a fixed five families; 3d's decision 11).

### 3.1 FF3: the arguments binding from the model [code + oracle + S]

**What the model says** [code, the rows-and-model reader re-read]: `EnvironmentFacts.Arguments` (`F/SemanticModel.cs`
L1436) is FDI's argumentsObjectNeeded binding; null for arrows, Scripts, Modules, eval code, field initialisers, and
where a parameter, or without parameter expressions a top-level function or lexical declaration, is named `arguments`
(doc L1426-1435). `ArgumentsNeeded` (L1448) = `Arguments != null && (read || evalReaders)` (`DeclarationsWalk.cs`
L690): references that resolve to the binding (Static, or a Dynamic answer's fallback) and every direct-eval candidate
of any strictness in own code, in arrows within, and in a nested class's heritage, keys or decorators (L605-615,
L986-991); writes and declarations do not count (L656-666: only an Identifier reference fills `read`).
`ArgumentsMapped` (L1454) = needed && the owner's own `!IsStrict && HasSimpleParameterList` (L691).

**The four reads** (each through the per-function facts map; library nodes are not held past the constructor, reading
(i)):

1. **The program root has no binding** (Q-155-108 option 1). In the `arguments` branch (`VisitIdentifier.cs` L424-549),
   after 3a's route (L438-442) and the module test (L498-501), a reference whose `scope.Top.RootScope.Function` is null (a
   Script, an indirect eval's Script, an arrow at program scope) leaves the branch and takes the ordinary resolution
   below it (`TryResolveEvalShadow`, which leaves `arguments` to 3a's route, L40-41; `TryGetStaticIdentifierVariable`;
   the run-time lookup; the with-aware path), **except where the compiler was given host argument names**
   (`hostArgumentNames != null`, `C/FastCompiler.cs` L121, L241): the CommonJS module wrapper
   (`Broiler.JavaScript.Modules/JSModuleContext.cs` L67, L1216 compile its body as a Script with `CommonJsParameters`,
   no IsModule) is a function in node's terms, its root binds the call's arguments (FastCompiler.cs L350-357), and node
   gives `typeof arguments` `object` there with length 5; that root keeps L548's object [code + oracle, the
   model-soundness lens's `cjs-module-top`; modules budget 0; reach 0: the one in-repo module test with `arguments`,
   ModulesTests.cs L98, reads it inside a function]. A `new Function` body is not such a root (CreateDynamicFunction
   wraps the body in a function expression, JSFunction.cs L1339-1341). The writes reach the branch the same way
   (`VisitAssignmentExpression.cs` L212-219 call `VisitIdentifier(identifier, false)` first). This closes **R-3a-5**
   (CI-7: `3a-10` and `3a-21` field 2 `object` -> `undefined`, node `undefined`), with it **R-3a-3**'s program form and
   **R-3a-8** (CI-5, CI-10: no root object an arrow's static lookup could find; draft 3e-21 `object|object` ->
   `undefined|number`, node `undefined|number`).
   - **The `ArgumentsChain` guard** (Resolutions L605-612: at a function-less root outside eval code the chain breaks,
     commented as "only the arguments object a top-level reference materialised ... which the chain never takes") loses
     its premise: after this item a Script's `arguments` binding is a real one (a `var arguments`, or CI-12's alias that
     VisitProgram makes). Under option 1 the guard is **deleted** with the root's object, so an arrow's eval-shadow chain
     forwards to that binding (draft 3e-29, node `e|top|set|set`; o3d [open]); with no Script binding the chain ends at
     the root as before and the ordinary resolution reads the global. Reach 0 [scan: SVAE, a Script `var arguments` with a
     program-level arrow holding a direct eval, 0 in every population; `work/fix/scan/cross-ci-3e-r2.txt`]. *Not taken:*
     keeping the guard (the chain would never forward to a real Script binding, and the static lookup would read the
     global past the arrow's eval shadow: 3e-29's first field `top`, away from node).
   - **A Script binding named `arguments`** is found by the static lookup as today's own-variable test found it (draft
     3e-20 `function|function|fa`, unchanged).
   - **Inputs that hold the rerouted read and stay** [code + inference, medium; the predictions lens]: `3a-25` and `3a-27`
     (`(0, eval)("typeof arguments")`, an indirect eval's Script: `function` at 3d, node `undefined`, 125a's away rows),
     the probe `rs2-arrow-param-eval-arguments` (a program-level arrow whose body and parameter default read
     `arguments`), the `e-eval-neg` ARGAT tests, and the 12 `eval-code/direct/arrow-fn-*-declare-arguments-assign*` tests
     (program-level arrows; their reads meet the arrow's own `var arguments` first, VisitIdentifier L452). An indirect
     eval resets the direct-eval depth (JSContext SuspendDirectEvalOverlays), so today the read reaches L548, and 3d's
     `function` comes from the engine's frame walk (JSContext L700-738; design-3a L778); after 3e the same name takes
     `TryGetStaticByWalk` and then a run-time lookup that takes the same walk, so each answer is predicted unchanged. The
     emitted helper changes (o3d's arrow branch emits `ResolveIdentifier`/`Index`; the ordinary tail emits
     `ResolveIdentifierStrict` in strict code or `ResolveIdentifierOrUndefined`). The scan classes of `scan3e.js` do not
     see inside eval strings; these inputs were found by reading (the predictions lens's `myscan.js` class IEVARGS).
   - Indirect-eval class tests that read `arguments` after a Script `var arguments = 1` (`e-class-neg`
     `indirect-eval-contains-arguments.js` and three kin, passed at `$REF`) keep their answer: the global var is found
     [code + inference, high].
   - *Under option 2* the branch keeps L548 at the program root, and the guard stays (R-3e-1).
2. **Eager creation** (CreateFunction L437-440): `if (facts.ArgumentsNeeded && facts.DirectEvalOrWithWithin)
   MaterializeArgumentsBinding();` in place of `!IsArrowFunction && (scan || scan)`. Arrows have no binding (needed
   false); the set covers every eval reader (an eval reader is a candidate within, so `DirectEvalOrWithWithin` holds)
   and adds only functions that already need the object. Against the scan it **drops** `eval?.()` (indirect: cannot see
   the binding, unobservable; `key-optional-is-indirect`, `de3-optional-eval-is-indirect` unmoved) and **adds** an eval in
   a nested class's key, heritage or field initialiser and in a catch or arrow parameter's pattern default (the scan
   misses them, VisitIdentifier L246-269, VisitCallExpression L150-156): toward node (oracle o10, o25 of the rows reader;
   drafts 3e-05, 3e-26). **Where `Arguments` is null** (a top-level function or lexical `arguments` without parameter
   expressions) there is no eager binding at 3e, where o3d made a second root binding (L437-440 called
   `MaterializeArgumentsBinding`, which tests only the root's own variables, VisitIdentifier L622, while the body block
   holds the function or lexical `arguments`); eval capture (`CaptureDirectEvalBindings`, `GetVisibleVariables`,
   VisitCallExpression L855-861) meets the body binding first, so the answers stay (draft 3e-28 `function|7`, node equal)
   [code + oracle; inference, high]. Reach 0 [scan: ARGNULLEV 0 in every population; the 60 `e-eval-neg`
   `*-fn-body-cntns-arguments-*` tests have parameter expressions, so their `Arguments` is not null]. *Not taken:*
   `ArgumentsNeeded` alone (eager for every reading function: more compiled-code change for the same answers).
3. **The mapping** (`MaterializeArgumentsBinding`, VisitIdentifier L617-661): at L626 `!IsStrictMode &&
   functionScope.Function != null && HasSimpleParameterList(...)` becomes `functionScope.Function != null &&
   FunctionFactsOf(functionScope.Function).ArgumentsMapped`. Equal wherever the object is observable and the first
   reference is compiled in the owner's own strictness. It **moves the first reference to a sloppy simple-parameter
   function's `arguments` compiled under forced strictness** [code + oracle; the code-sites reader's p1; the
   model-soundness lens]: inside a strict arrow (L626 tests the arrow's `IsStrictMode`, CreateFunction L262-266; draft
   3e-17 `1` -> `9`), and inside a class heritage or another strict window of `CreateClass` (L283-297 set `IsStrictMode`
   around the heritage; draft 3e-27 `1` -> `9`, node `9`); unmapped today, mapped by the model. Reach [scan: MAPS of
   `work/fix/scan-fix.js`, which parses strict arrows and class heritage and computed keys]: 0 in every answer
   population (snippets-d-82, b1probes-86, the bundle, the vectors, the e populations); 1 corpus input (T028301,
   compiled only at steps a and b; no answer read). Where the object is built but not needed (a write-only
   `arguments`, a `var arguments` alone, a copy-out only) it is now unmapped: unobservable (nothing reads it). *Under
   option 2* L626 stays (R-3e-2).
4. **`MentionsArguments` replaced** (revised after the feasibility lens): `CollectScalarParameterNames` (L1095) refuses
   scalar parameters when **`facts.ArgumentsMapped || facts.ArgumentsVarInCells`**, where `ArgumentsVarInCells` =
   `HasArgumentsBinding && !IsStrict && HasSimpleParameterList && DeclaresVarArguments`, the last read from the model's
   declarations of the function's own Function scope (a `var` named `arguments`, `BindingKind.Var`, not lexical), as
   `SeparateVariableNamesOf` reads that scope (ModelFacts L380-400; `functionScopes` from 3d's one pass). The reason
   [code + RECORDED]: VisitBlock L120-138 still materialises the object for a body `var arguments` (L128-133), and the
   counter test `ScalarParameterTests.AReachableParameterKeepsItsCell` holds that shape at 0 scalar locals (L72, `$REF/c`
   Passed); with the refusal on `ArgumentsMapped` alone the row reads 2 and step c stops with no admission route (the
   test is outside the folder, 83a). Where the refusal holds, the object built there is unmapped at 3e (item 3) and reads
   no cell: equal answers, today's storage. The tiering gate (L643) passes `facts.ArgumentsNeeded` to
   `TieringRecompileContract.Admits` (its reason is `arguments.callee` identity, reachable only through an observable
   object; the gate already requires a non-arrow function with no nested function and scalar-replaceable locals,
   L636-642, so an eval or a block function never reaches it). `TryPlanScalarReplacement` loses its `mentionsArguments`
   out parameter, the detector's `MentionsArguments` (L1243-1252) and L1150/L1170; `FastFunctionScope.MentionsArguments`
   (L358-365) is deleted, its one reader being L1095 [code: `git grep`].
   - **The hazard kept apart** [code + S, the code-sites reader]: existence (`HasArgumentsBinding`), observability
     (`ArgumentsNeeded`) and mapping (`ArgumentsMapped`) are three facts; the refusal reads a superset of the mapping
     test's fact, so a mapped object is never built over scalar parameters (the unmapped one reads
     `functionScope.ArgumentsExpression`, L625, no cell).
   - **Storage and tiering still widen** where no counter test reaches: a write-only `arguments = x` (no read, no
     declaration), a block function named `arguments` with no read (draft 3e-18 holds both: `1:undefined|1number`, node
     equal), a strict function reading its own `arguments`, an arrow reading its enclosing `arguments` (the arrow's own
     parameters), a top-level `function arguments` (no object): answers unchanged [inference, high].
   - **The counter tests, predicted per row** [code at o3d: the four counter files read; inference, high]:
     `ScalarParameterTests` `SimpleParametersAreHeldWithoutACell` 2, `AnArrowFunctionsParametersAreHeldWithoutACell` 2,
     `AParameterANestedFunctionNamesKeepsItsCell` 1 (no `arguments`, no eval); `AReachableParameterKeepsItsCell` 0 on
     all 13 rows (L69 and L71 `ArgumentsMapped`; L72 `ArgumentsVarInCells`; L75-77 non-simple lists, refused as today;
     L79 `DirectEvalOrWithWithin`; L80-81 the detector's `with` and `debugger`; L83-84 generator and async);
     `RecompileContractTests.ArgumentsCalleeIsRefused` and `AnAliasedArgumentsObjectIsRefusedToo` Candidates 0 (both
     read `arguments`: `ArgumentsNeeded`); `Phase3CompilerSpecializationTests`, `NumericLocalTests` and
     `BlockScopedVarNumericLocalTests` hold no `arguments` counter row, and their eval rows are sloppy direct evals the
     gate refuses as today. Each is predicted Passed, as at 3d.
   - *Not taken:* the refusal on `ArgumentsMapped` alone (step c stops at L72); editing the test (outside the folder,
     83a; the owner's); one shared "built and mapped" fact for L626 and L1095 (it would map where the model says unmapped,
     against FF3's cell).

**`HasArgumentsBinding`** is copied for the refusal above and for the review's cross-check (a function root whose facts
say no binding keeps today's path, which returns the parameter or block binding of that name first, VisitIdentifier
L452 and L620-621) [S]; no other lowering site branches on it at 3e. *Not taken:* refusing creation where it is false
(equal answers, a new throw risk).

### 3.2 FF5's rest: the compiler's own direct-eval scans [code + oracle + S]

- **L437-440**: FF3's eager rule (3.1 item 2).
- **L1153-1155** (TryPlanScalarReplacement): `if (isAsyncOrGenerator || directEvalOrWithWithin) return false;` with the
  caller passing `facts.DirectEvalOrWithWithin` (CreateFunction L145). The detector keeps its own `with` and `debugger`
  tests and its nested-function scanner (L1232-1384). Against the scans this **drops** `eval?.()` (unobservable: indirect
  eval sees no local) and **adds** an eval in a nested class's heritage, keys, decorators or **field initialisers**,
  which the scans stop at (L268-269): such an eval reads the function's locals by name, so today's scalar local is a
  wrong answer.
  - **Heritage and keys**: `s12-offset-key` **`key-in-heritage`** `THROWS ReferenceError` (`$REF` and 3d) -> `heritage`
    (node) [RECORDED + oracle]; the other DX3 inputs (`ff6-key-*` x4, `pn1-heritage-outer-name`) read no local and stay
    [scan + RECORDED, MATCH at 3d]. Draft 3e-05.
  - **Field initialisers** [code + scan; the model-soundness lens]: the bridge builds a field's value as a plain
    expression, not a function (`P/Bridge/BridgeTreeBuilder.Functions.cs`, the FieldDefinition case), AstReduce visits a
    class member's Key and Init (`Broiler.JavaScript.Ast/AstVisitor.cs` L564-571), and the hazard detector (L1232-1310)
    has no eval test of its own; methods and static blocks are functions (NestedFunctionScanner marks them Dynamic),
    field initialisers are not. `DirectEvalOrWithWithin` counts them (SemanticModel L1468-1471). Draft 3e-26
    (`function f(){ var x = 'fi'; class C { y = eval('x'); } ... }`: `ReferenceError` [inference, medium] -> `fi`, node).
    Reach [scan: DX4 of `work/fix/scan-fix.js`]: snippets-d-82 2 files, neither reading a local of the function:
    `s12-offset-key` `key-in-field` (`eval('this.v')`, `field` at 3d) and `s12-eval-scopes` `es-field-arguments` (an
    early error, `SyntaxError`) and `es-field-new-target` (`ok`); step c's `Issue966InertEvalTests` L84 (`eval('//c')`,
    `undefined`); each predicted unchanged [inference, high]; 0 in b1probes-86, the bundle, the vectors, the e
    populations and the corpus.
  - *Under Q-155-108 option 2* the AST scan stays at this one site (R-3e-4).
- `VisitIdentifier.cs` L158-270 are then **deleted** (no caller).
- **K5** [code + scan + oracle]: the bridge keeps a parenthesised callee as the expression marked `WasParenthesized`
  (`P/Bridge/BridgeTreeBuilder.Expressions.cs` L54-55, L203-212) and the model strips any number of parentheses
  (`DeclarationsWalk.cs` L1049-1056): `(eval)(...)` is direct on both sides. Gated inputs: `s12-offset-key` (3 rows),
  `de3-paren-*` (3 probes), corpus T053160; all equal three ways at 3d. Predicted unmoved; draft 3e-12 `2:1:3`.
- **Why not DirectEvalInParameters/DirectEvalInBody** [code + oracle]: they are sloppy-only and own-code only, so at
  L1153 a strict function's eval (`key-in-strict-function` `strict`; V017; vector `ff5/0007`; 3e-04 `3`, 3e-19) would
  meet scalar locals: an **away** move. They are read already where they fit (the eval-shadow boundary, CreateFunction
  L356-362; rule (b), VisitCallExpression L210-213; Resolutions L272-300, L660, L680). FF5's cell names
  `DirectEvalInParameters/DirectEvalInBody`; reading `DirectEvalOrWithWithin`, FC1's transitive fact, for the storage
  gate at 3e is therefore **put to the owner inside Q-155-108's text** (the records lens) rather than taken as a session
  reading after runs were seen: the fact is in the per-function map since 3a, and FC1's 3g cell is "deferral and capture
  predictions read FreeNames/Captured" (corr L28), which this read does not take. *Not taken:* the word-for-word swap;
  keeping the scan at L1153 without asking (131a names "the compiler's own direct-eval scans" as 3e's, so keeping one is
  Q-155-108 option 2).
- **The architecture test** [code; the feasibility lens]: `scripts/performance/tests/test_phase3_architecture.py` L16-27
  asserts that the strings `ParametersContainDirectEval` and `BodyContainsDirectEval` appear in
  `FastCompiler.CreateFunction.cs` (today only at L438 and L1154-1155, the calls 3e deletes); CI runs it
  (`.github/workflows/ci.yml` L112, `performance-baseline.yml` L50), no gated step does. Its fix is outside the compiler
  folder (`scripts/`, which pathguard-v13.sh guards unless `--allow-prefix` names it; 83a): **Q-155-112**. The
  identifiers are not kept alive in comments to satisfy it [S]. Its other names (`VisitFunctionExpression`,
  `VisitWithStatement`, `VisitDebuggerStatement`, `VisitVariableDeclarator`, `VisitObjectProperty`, `VisitCase`) stay:
  the detector keeps them.

### 3.3 AB1's rest: the Annex B aliases from the model [code + oracle + S]

**The pass** [code + S]: 3b's walk already reads `AnnexBAlias` for every block function inside the parse
(`MapResolutions`, Resolutions L138-159: `MapArgumentsAlias` for `arguments`, `MapScriptAnnexBAlias` for the Script's
names, both with 59b's walk `ArgumentsAliasVarScopeOf`, L374-395). 3e folds the two into one `MapAnnexBAlias` per
`FunctionDeclaration` whose declaration `IsBlockFunction` (`F/DeclarationTables.cs` L283; true in a block, a case block
or an if clause), which keeps:

- **the alias kind of every block function** (`AnnexBAliasKinds[functionOffset]`: `BlockFunctionAlias`, `Arguments`,
  `VarOrFunction`, `None`; the `arguments` holder facts as today, `ArgumentsAliases` unchanged in meaning);
- **the entry names per variable scope**: an alias of kind `BlockFunctionAlias` adds its name, once and in walk order,
  to its variable scope's list: the Script's (`ScriptAnnexBAliasNames`, as since 3b) or a function's
  (`FunctionAnnexBAliasNames[varScope.Node offset]`, the `FunctionNode`'s offset as `FunctionFactsOf` keys it).
  - **`arguments` in a non-arrow function is never put in its list** (its alias is the Arguments binding, or a holder's
    `BlockFunctionAlias` that CreateHolderArguments makes: VisitBlock L72 skips it for a holder, and the bridge leaves it
    out of non-arrows, `P/Bridge/BridgeScopes.cs` L201-206).
  - **`arguments` in an arrow is put in the arrow's list where the block function's alias is an existing var of the
    arrow's own variable scope** (`VarOrFunction`; revised after the model-soundness lens's blocking finding). The bridge
    lists it for arrows (L201-206 test `!function.IsArrow`), and that entry is what gives the arrow body its own
    `arguments` binding at o3d: VisitBlock's Annex B loop (L64-81) runs before the hoisting loop and makes it, while the
    hoisting loop's `var arguments` branch (L120-138) tests `scope.RootScope.Function`, which for an arrow is the
    enclosing non-arrow function (`FastFunctionScope.cs` L572, `RootScope = previous ?? this`), and so shares the
    enclosing function's object and makes no binding of the arrow's. The copy-out then finds the arrow's binding through
    `GetAnnexBOuterBinding` (FastCompiler.cs L942-970) and not the enclosing function's object [code + oracle]. **Gated
    reach: `3a-39-arrow-var-arguments`** (snippets-d-82; `undefined|function` at `$REF`, 3d and node; its own header
    records the model's alias as kind Var) [scan: ARGARR, `work/fix/scan-fix.js`]; without this entry it would read
    `object|function` [inference: the enclosing object before the block, then overwritten], an away move and a step-d
    STOP. Predicted unchanged; drafts 3e-24 (`undefined|function|object|1`, node equal) and, for an arrow with parameter
    expressions under Q-155-107 option 1 (L843-848 deleted), 3e-25 (`undefined|object` -> `function|object`, node). A
    holder's `BlockFunctionAlias` in an arrow stays skipped by L72; an arrow parameter named `arguments` gives `None`
    (K1, `3a-38`, which moves). *Not taken:* testing the block's own function at VisitBlock L120 in place of the
    RootScope's (the reviewer's option B: it is an FF3 correction that also moves an arrow's own `var arguments` without a
    block function, R-3e-9, a further listing).
  - **`arguments` is put in the Script's list** (CI-12: both lists hold it, `DeclarationsWalk.cs` L876-893).
  - Eval code's list is not kept (VisitProgram does not read one under the eval flag, L285; R-3d-4's 3g).
- **the if-clause function offsets** (`Declaration.IsIfClauseFunction`, L290), for VisitIfStatement (below).

No new tree walk, one `AnnexBAlias` call per block function as today; `DeclarationOf` per `FunctionDeclaration` is
already made at o3d by `MapScriptAnnexBAlias` [code].

**The lists against the bridge's, restated** [code; the model-soundness lens]: they differ in three ways, and only the
first moves an answer:

- (i) **K1's shapes**: the bridge admits a block function named like an **arrow's parameter** (arrow parameters are never
  `Declare`d; `Frame.Parameters` is null) and one withheld by a **later** lexical declaration (its test covers only names
  already passed, L209-215); the model refuses both (below, "What moves").
- (ii) **An existing `var` or top-level function of the variable scope**: the bridge lists the name (L209-215 test only
  lexical names; a body-level var or function is declared as Var, L169-174); the model gives the existing declaration
  (`AnnexBExisting`, DeclarationsWalk L966-971), which is not a `BlockFunctionAlias`, so 3e's list leaves it out.
  Harmless: VisitBlock's hoisting loop then makes the same binding (`CreateVariable` returns an existing one, and makes
  it where the Annex B loop made it before), and it stays a `JSVariable` cell (NestedFunctionScanner records the
  declaration's own identifier in `Captured`, CreateFunction L1355-1359; NumericLocalAnalysis rejects declared function
  names, NumericLocalAnalysis.cs L1029-1033) [code + inference, high].
- (iii) **`arguments` in an arrow** (above): kept where the alias is an existing var; K1's parameter case moves.
- Elsewhere they agree [code, condition by condition]: strictness, generators/async, static blocks, simple and patterned
  catch parameters (B.3.4), switch cases, `for` heads, if clauses (including the parameter-shadow synthetic block),
  labelled block functions, parameters of non-arrows, `arguments` in non-arrows and the Script's `arguments` (CI-12).

**The reads**:

- **CreateFunction L413-415** hands VisitBlock `AnnexBEntryNamesOf(functionDeclaration)` (strict: none, as the model
  gives none) as `IFastEnumerable<StringSpan>` (`new StringSpan(name)`; equality is by content, `StringSpan.cs` L118,
  L206; 3d's H4 note) in place of `(Body as AstBlock).AnnexBFunctionNames`. VisitBlock L64-81 is unchanged (its
  lexical skip L69 and holder skip L72 stay; L72 still fires for a holder's `arguments`).
- **VisitProgram L285-300** enumerates `programAnnexBAliasNames` (`ModelFacts.cs` L628, copied from Resolutions' Script
  list at FastCompiler.cs L240) in place of `program.AnnexBFunctionNames`; its tests (strict, eval flag, lexical, own
  variable) stay.
- **VisitIfStatement** L20, L25, L40, L47 (Q-155-108 option 1): the clause is a function declaration only if the model
  says `IsIfClauseFunction` for its function; a parenthesised function expression as a clause (`if (x) (function f(){})`)
  is then an expression statement (draft 3e-23, node `undefined`; the base reads it as a declaration,
  VisitRuntimeFunctionDeclaration L702 `Id!`, base answer [open]; 0 gated reach [scan: no such form in the step inputs]).
  **A miss fails loudly** [S; the model-soundness lens]: the four tests cross-check the AST's own flag
  (`AstFunctionExpression.IsStatement`, which the bridge sets only for a FunctionDeclaration clause, BridgeTreeBuilder.cs
  L301-321, and which VisitExpressionStatement already tests, FastCompiler.cs L657): a clause whose `IsStatement` is true
  and whose offset is not in the model's set throws `InvalidOperationException`, as `FunctionFactsOf` throws on a miss;
  the model's read and the AST's flag agree on every shape the bridge builds [code], so the throw is a keying guard (IFFN
  is 370 in `e-annexb-neg` [scan], so a silent keying slip would move many rows).
- **The copy-out** (FastCompiler.cs L814-910): (a) 3a's alias read (L829-841) gains the `VarOrFunction` case for
  `arguments` in a non-arrow function whose variable environment is separate (Q-155-108 option 1): the value is assigned
  to the var the model names, the body's own `arguments` binding VisitBlock L128-129 made, found by
  `GetAnnexBOuterBinding` (its lexical flag is not changed, so the direct-eval conflict sets, VisitCallExpression
  L901-912 and FastFunctionScope L780-830, are untouched) and the method returns. This closes **R-3a-7** (`3a-41`
  `object|object` -> `object|function`, node equal; K14's family). *Not taken:* the one-flag fix at VisitBlock L129 that
  CI-9 names, because `IsLexical` also feeds the direct-eval conflict and reuse sets [code], so it could move eval
  shapes no row lists. (b) Every other name keeps the base's blocking test and target search (R-3e-3): with the entry
  lists equal but for (i)-(iii), the only names whose entry binding disappears are an arrow's parameter (its parameter
  binding blocks the copy-out as it does for non-arrows: `fk-declaration-simple` `9,number` at 3d [RECORDED]), a name
  withheld by a later lexical in an enclosing block (that block's lexical binding exists when the inner declaration is
  compiled, so `IsAnnexBHoistingBlocked` blocks it [code: VisitBlock L22, `CollectTopLevelLexicalBindings` at block
  entry]), and an existing var or function (made by the hoisting loop, (ii)).

**What moves** (section 9), each with the table's flag: **an arrow's parameter** (**K1**): `s12-function-kinds`
`fk-arrow-simple`, `fk-arrow-non-simple`, `fk-async-arrow` `undefined,undefined` -> `1,number`; `3a-38` `undefined` ->
`number` (R-3a-6: the bridge's arrow list no longer read; **121a's bridge fix is not made**, the compiler stops reading
the list); draft 3e-01. These are in **Q-155-107** (3.4). **A later lexical declaration** (**K1**): **3b-17**
`UNCAUGHT TypeError` (3d, admitted away under 126a/129a) -> `function:2` (`$REF`, node, the edition): the Script's
binding for `f` is no longer made, so the global eval's function is found by the run-time lookup (VisitIdentifier
L314-337, `IsScriptAnnexBAliasName` false) [inference, medium; re-plan 3.3 L291-L299]; this closes **R-3b-13** (design-3b
5: "a Script block function the bridge gives an alias and the model does not"); draft 3e-15; and function-level reads
(draft 3e-22 `undefined` -> `ReferenceError`, node equal; 0 gated reach [scan: BFXLL in the step inputs is 3b-17 only,
0 in the e populations, the bundle, the vectors; corpus 1, T053169, compile only]). These two follow from reading the
model's lists under **every** option; they are listed in Q-155-108. **A block function named `arguments`** (**K14**):
`3a-41` (3.3 (a) above, Q-155-108).

**The e populations** [scan + RECORDED]: `e-annexb-neg` holds BFN 538, IFFN 370, SWFN 77, BFXL 84 (all earlier
lexicals: BFXLL 0), BFXP 16 (non-arrow parameters: equal), BFARG 1; BFXA, BFNA, BFARGA, ARGARR 0. Its four failing rows
(`block-decl-func-skip-arguments` x2, K14: the model's alias is the Arguments binding and the copy-out writes it, as at
`$REF`, 3d, node and V028; `script-decl-lex-collision` x2, K1: run-time global bookkeeping, outside AB1's reads) are
predicted unchanged. A labelled block function (`staging/sm/.../block-scoped-functions-deprecated-redecl.js`, corpus
only) is admitted by the model (doc L599-604); whether the bridge registers it is [open] (risk 7).

### 3.4 The arrow corrections under 137a (one owner question, Q-155-107) [code + RECORDED + oracle]

The set [RECORDED: rb19-wf-output.md L283; design-3d L504; design-3c L490, L496]; all are **K1**'s shapes (AB1 field 8:
"no row; stop, Q-155-7"), so the answer to Q-155-107 is Q-155-7 answered for them in advance:

| Item | Site at o3d | Correction | Gated move | Drafts |
|---|---|---|---|---|
| **R-3d-1 = R-3c-1** | ModelFacts L491-493 (`function.IsArrow ? null : ...ParameterNames`) | the screen applies to every function **unless `HasSeparateVariableEnvironment`** (one condition). Non-arrow functions with a separate environment, screened at o3d, are then not screened: value-equal, because VisitBlock skips the `SeparateVariableNames` first (L87-90), and `InheritedArgumentsPlanWithCount` (VisitCallExpression L805-816) reads `DeclarationsOf` only for arrow bodies [code; the model-soundness lens]. *Not taken:* keeping the non-arrow screen and adding the arrow condition only (equal answers, two conditions) | `d\|b1probe\|ff2-arrow-destructured` `undefined` -> `5` (node; DIAG 3c-19 `undefined:undefined` vs node `5:6`) | 3e-16 (h, k, n parts: `undefined:undefined:function:NaN` -> `5:6:function:8`), 3d-01 (`undefined:undefined:function` at o3d, c3d-diag-2 -> `5:6:function`) |
| **R-3c-7** | FastCompiler.cs **L733-736** (was L731-737 at o3b) and **L843-848** (was L838-843) | L843-848 deleted: the `eval` alias of a non-simple arrow is a bound `BlockFunctionAlias` (DeclarationsWalk L876-893) and is copied out; `arguments` is decided by L829-841 (holder, None) and the arrow list's `VarOrFunction` entry (3.3). **The first site L733-736** is reached only under the eval flag (L711-712 divert every other if clause): its Kind read is taken (3.5) and its semantics go with R-3d-4 to 3g (R-3e-6); **Q-155-107's text says so** (the records lens) | none (AFNX 0 in every gated input; `s12-blockargs`, `blockargs-arrow-non-simple-after` hold holders, decided before L843) [scan + RECORDED] | 3e-08 (outer: `undefined\|TypeError` [inference, low] -> `function\|fe`, node), 3e-25 (`undefined\|object` -> `function\|object`, node) |
| **fk-arrow rows** | AB1's entry list (3.3) | the model's list | `d\|snippet\|s12-function-kinds` 3 rows `undefined,undefined` -> `1,number` | 3e-01 |
| **R-3a-6** (121a) | AB1's entry list (3.3) | the model's list (no bridge change) | `d\|snippet\|3a-38-param-named-arguments` from 121a's EXPECT `undefined` -> `number` | - |

**What the corrections need** [code + RECORDED; restated after the feasibility lens]: `ff2-arrow-destructured` is read
against the reference at every commit (105a; the B1REF list row `ff2-arrow-destructured 1 * reference`,
`b1/notes/dated/b1probe-ref-2026-12-12.tsv`), so its move stops unless a dated text re-reads 105a from 3e (rows
`1 3d reference` and `3e * manifest`, the existing blockargs pattern). Dated texts are not edited, so this is **a new
dated list file**, and since the list is the config constant `B1REF_LIST` (spec-v13.md L716-743; config not read), **a
config path change**. Only run-step checks the "written before commit 1" proof (run-step-v13.sh L104-112, stop 91:
`listed_by` the first launch of any commit not `REF_BASE`); prestart (L80-86) and devcheck (L18-30) check the list's
HASHCHECK and form, so they change only through the new path. The proof itself must change (made per list, or with the
superseded list named): a frozen rule's change, owner-reserved (spec 2.6 item 3, N-33, N-34). With it: self-test 23*
and 24* cases, a new B1_LIST_SHA256 and MANIFEST. The two snippet keys need **admit rows** (their new answers differ from
`$REF`) in a dated text with a new admit list (`mk-admit-v13.py`'s new pinned dated block, fix 8/9's form; a new
`admit-v13.tsv`), **allow rows** against 3d (section 10), and the new D1 expected file (7.4). **All of it lands before
mk-tree and compile-1**, so every launch of 3e (compile, D1-D3, diag, a-e) runs under one list. All four moves are toward
node and the edition. The options (section 12): correct all (recommended); correct the Annex B rows and keep R-3d-1
(no rule change; R-3d-1 then goes to commit 10 with the bridge, as option 3 places all of them); or keep all (the
compiler keeps reading the bridge's lists for arrow bodies, the non-arrow screen and L843-848: one
`AnnexBFunctionNames` read left, to commit 10).

### 3.5 R-3c-6's Kind part [code + S]

`IsArrowFunction` is read 32 times in 10 files at o3d, as at o3b and o3c [code: `git grep -c`, the code-sites reader].
3e moves **28** to the model (27 where Q-155-107 option 1 deletes L843-848) through `FunctionParameterFacts.IsArrow` (equal by construction: the bridge copies the same
`FunctionNode.IsArrow` the walk reads into `FunctionFacts.Kind`, design-3d 3.2): CreateFunction 10, VisitCallExpression 4,
FastCompiler.cs 4 (L733, L843 under option 2 only, L864, L1202), Resolutions 3, VisitIdentifier 2 (L370 in
`VisitIdentifierReference`, which has no caller at o3d [code]; L503), VisitObjectLiteral 2, VisitBlock 1,
VisitUnaryExpression 1 (CI-11), VisitAssignmentExpression 1. Two go with the deleted scans (VisitIdentifier L252,
CreateFunction L437). Two stay in **AST walkers** with no compiler instance: FreeNameScan L210 (FC1's walker, 3g) and
`EvalArgumentsWriteScan` (FastCompiler.cs L1098, 3b's eval-argument write scan): **R-3e-5**, placed inside the series
at 3g [S].

**The class-kind part** (revised after the records lens): `createClass` and `forceStrictMode` are CreateFunction's
parameters, passed by CreateClass (L610-789), and they decide class-kind behaviour (CreateFunction L63-66, L261, L506,
L636) [code: `git grep`]. design-3c L495 placed them at 3e, and FF6's cell gives the Kind facts to commit 3 (corr
18345e2b FF6 field 5), so under 132a/(u) the series owes them. 3e does not take them: `createClass` maps to
`FunctionKind.ClassConstructor`/`DerivedConstructor` only where the constructor has a model function, and a default
constructor's facts are not traced [open]; `forceStrictMode`'s strictness is FF1's `facts.IsStrict`, already read since
3c. **They are placed inside the series at 3g** (R-3e-5), whose design traces the default constructor first [S]; R4
corrects design-3c L495's placement in place (the re-plan 3.6 precedent). *Not taken:* commit 6 (outside the series,
which only the owner can place, design-3d R-3d-5); a reading that they are not Kind reads (they are kind decisions).

### 3.6 The carried items [S]

| Item | Source | At 3e |
|---|---|---|
| **R-3d-1** (= R-3c-1) and the arrow set | 137a; design-3d L504; design-3c L490, L496 | **asked once, Q-155-107** (3.4); recommended: corrected at 3e |
| **CI-13** | (lxxiii)(7); boundary CreateFunction **L356-362** at o3d (L353-358 at o3c; L357 is SI-3's `sloppyFacts` line); `TryResolveEvalShadow`'s name test VisitIdentifier L40-41 | **taken as a scan shape and closed for the series at 3e**: 3e changes neither the boundary nor the name test (its L437 edit is below the boundary block; the Kind reads are value-identical); (lxxiii)(7)'s rescan runs at every later 3x paper check all the same, and would see a new CI-13 input there. Rescanned (5.4): 0 inputs. Under Q-155-107 option 1 the R-3d-1 screen removes body bindings from single-environment arrows (ASV), which CI-13's walk could meet: no CI input holds ASV (5.4) |
| **R-3c-6** Kind part | design-3c L495 | **taken** for 28 reads (3.5); the two walker reads and the class-kind parameters placed at 3g (R-3e-5) |
| **R-3c-7** | design-3c L496 | in Q-155-107 (3.4): L843-848 deleted under option 1; L733-736's semantics with R-3d-4 at 3g (R-3e-6), named in the question |
| **R-3a-3** | CI-5 | program form **closed** with R-3a-5 (Q-155-108 option 1); **eval form** (`3a-50`; VisitIdentifier L471-495, Inherited, 3b's plan) unchanged at 3e and **placed with R-3d-4 at 3g** (one of R-3d-4's eight eval-kind tests is L471) [S] |
| **R-3a-4** (i)/(ii) | CI-6 (rb8/carried-items.md L171-189); amendment 4.1 ("later 3x (the commit that owns the `arguments` binding: FF3 / AB1's rest)"); re-plan L268-272 | **owner-reserved, Q-155-111** (revised after the records lens's blocking finding): FF3's facts change neither 3a's chain at a `With` entry nor a holder whose parameters hold a direct eval; the remedy is a change to `ArgumentsChain` (Resolutions L586-646) whose evidence needs a new step-d snippet (89a, 94a: the owner's); reach 0 [RECORDED: design-3a section 4's simulation]. 131a put "3a's open leftovers" in 3e, so their placement elsewhere is the owner's |
| **R-3a-5**, **R-3a-8** | CI-7, CI-10; 122a | **closed** under Q-155-108 option 1 (3.1 item 1); kept under option 2 (R-3e-1) |
| **R-3a-6** | CI-8; 121a | **closed in the compiler** under Q-155-107 option 1 (the bridge's arrow list is no longer read; the bridge fix itself is not made) |
| **R-3a-7** | CI-9 | **closed** under Q-155-108 option 1 by the alias route (3.3), not by the flag |
| **CI-11** | VisitUnaryExpression L67-80 | its Kind read moves (equal); population 0 in a holder [RECORDED RB-6c 2.3; rescan 5.4]; draft 3e-10 `true:true` |
| **CI-12** | Resolutions L605-612 | **answered**: `arguments` enters the Script's alias list, from the model exactly as from the bridge (3.3); the Script binding is found by the static lookup after R-3a-5's change, and under option 1 the chain's program-root guard goes with the root's object (3.1 item 1); drafts 3e-20, 3e-29 |
| **CI-14** | ArgumentsChain L586-646, CheckHolderChain L517-553, CreateHolderArguments L657-669, VisitBlock L126-130 | unchanged by 3e but the Kind reads L617, L660 (equal); rescan 5.4. **Its coverage limit** (3a's own check, CI L288-296: "carried to the later 3x commit that owns the chain") is **owner-reserved with R-3a-4, Q-155-111** |
| **R-3b-14** | amendment 4.1 (last row; placed at 3e by inference, re-plan L280-281) | **owner-reserved with R-3a-4, Q-155-111**: a run-time shape (a `var arguments` an earlier direct eval declares inside a with, read by a later eval under the same plan); no model fact describes run-time declarations |
| **R-3b-13** | design-3b 5 | **closed** by 3.3 (3b-17 returns to `$REF`) |
| **Execute's three binding lists** (`lexicalBindings`, `parameterBindings`, `catchParameterNames` and their `Capture*` helpers; 132a; CI-25, carried-items L531-533; reading (t)'s gap is `parameterBindings`) | CI-25; re-plan 3.3 | **not taken**: no 3e read needs `Execute`'s parameters changed (VisitCallExpression L172's `disallowArgumentsDeclaration` reads the facts' kind without a signature change; `CollectDirectEvalParameterBindings` L984-1014 keeps its rule, its two Kind reads equal); the placement of all three passes to 3g's design (re-plan 3.6); if 3g does not change `Execute` either, R4 corrects the recorded placement |
| **SI-1** ((lxxi)(1)) | CreateFunction L986-988 | unchanged: every parameter name stays in the list |

**Not at 3e** [RECORDED, stated not taken]: R-3d-2, R-3d-3 (commits 4-9); R-3d-4 (3g); R-3d-5 (139a, commit 10);
R-3d-6, R-3d-8 (commit 10; Q-155-106 contingent and reserved, premise to be redrafted, (lxxxi)); R-3c-2, R-3c-5 (open);
R-3c-4 (cleanup); CI-1/CI-2 (3g).

## 4. Rulings carried

| Item | Records | 3e |
|---|---|---|
| (lxxiii)(2) CI-1/CI-2 | 118a's narrow reading | 3e reads no goal and sets none (its reads: per-function facts, `AnnexBAlias`, `IsIfClauseFunction`, the Script list); 3g |
| (lxxxii) budgets | compile <=6, development <=3, diag 0, modules 0 | stated for 3e's candidate stage; a diag run needs Q-155-109 |
| (lxxiii)(5) step c | pre-draft the 35c/73a stop | Q-155-110 in two forms (section 6) |
| (lxxiii)(7) scan shapes | rescanned (5.4) | |
| (lxxiii)(8) CI-25 | placements kept | no `Execute` signature change |
| 105a | ff2-arrow-destructured against the reference | Q-155-107 options 1/2/3 (3.4) |
| 90a, 136a | no step-c leniency | section 6 |
| 94a, 98a | | sections 7-10: predicted moves listed; allow draft |
| 121a, 122a, 125a, 126a, 129a | | moves of 3a-38, 3a-10, 3a-21, 3a-41 (from their recorded EXPECT values; the D1 file replaces them) and 3b-17 (admitted away) are owner questions (Q-155-107, Q-155-108) |
| 139a | the copy stays to commit 10 | ForLoopPreparation unchanged |
| 83a, 74a | | nothing outside the folder unless Q-155-112 option 1; no Frontend change |
| 131a ("3a's open leftovers") | | R-3a-4 (i)/(ii), R-3b-14, CI-14's limit and R-3e-9: Q-155-111 |

## 5. Residuals and records

| Name | Shape | Answer | Status |
|---|---|---|---|
| **R-3e-1** [code] | under Q-155-108 option 2 only: a program root's `arguments` keeps the materialised object (R-3a-5 with R-3a-3's program form and R-3a-8), and the chain's program-root guard stays | 3a-10/3a-21 field 2 `object`; 3e-02, 3e-21, 3e-29 | under option 1 closed (a host-argument root keeps its object under every option, 3.1 item 1) |
| **R-3e-2** [code] | under Q-155-108 option 2 only: the mapping by the reference's strictness (L626) | 3e-17, 3e-27 `1` (node `9`) | under option 1 closed |
| **R-3e-3** [code + S] | the copy-out's blocking test and target search for names other than `arguments` stay the compiler's (`IsAnnexBHoistingBlocked`, `GetAnnexBOuterBinding`), not `AnnexBAlias`; equal on every input where the entry lists are equal, and blocked on K1's shapes (3.3 (b)); a later enclosing block function of the name (V8 admits the inner one, the edition and the model refuse it: oracle o21b `1:2:2`) keeps today's answer | the o21 family: [open] at o3d, no gated input [scan, approximate: BFXLL counts lexicals, not later block functions] | placed with the lowering of statements on the shared tree (commits 4-9), as R-3d-2's collectors [S]; *not taken:* the general `None -> no copy-out` read at 3e (it would move the o21 family away from node, toward the edition, on no gated input) |
| **R-3e-4** [code] | under Q-155-108 option 2 only: the AST scans stay at L437 and L1153 | key-in-heritage ReferenceError; 3e-05, 3e-26 | under option 1 closed |
| **R-3e-5** [code] | R-3c-6's remainder: FreeNameScan L210 and EvalArgumentsWriteScan's L1098 arrow tests (AST walkers), and CreateClass's `createClass`/`forceStrictMode` parameters (class-kind decisions) | equal | **all at 3g** [S]: FreeNameScan with FC1; the eval-argument write scan with the eval cell's tests (R-3d-4); the class parameters with a traced default constructor (3.5); R4 corrects design-3c L495's placement |
| **R-3e-6** [code] | R-3c-7's first site (L733-736) under the eval flag only | AFNX 0 | with R-3d-4 at **3g** (its Kind read taken at 3e); named in Q-155-107's text |
| **R-3e-7** [code] | under Q-155-108 option 2 only: VisitIfStatement's AST clause test takes a parenthesised function expression (or an arrow) as a clause's declaration (`Id!` at FastCompiler.cs L702) | 3e-23 [open] | under option 1 closed |
| **R-3e-8** | R-3a-4 (i)/(ii), R-3b-14, CI-14's coverage limit | reach 0 | **owner-reserved: Q-155-111** (revised after the records lens; was "recorded open" by a session decision) |
| **R-3e-9** [code + oracle; found by the fixer] | an arrow nested in a non-arrow function whose body declares `var arguments` **without** a block function named `arguments`: VisitBlock's branch (L120-138, RootScope.Function) shares the enclosing function's object, node gives the arrow its own `undefined` binding | `(() => { var r = typeof arguments; var arguments; return r; })()` inside a function: o3d `object` [inference, high], node `undefined` | kept at 3e (taking it moves answers on no gated input: reach 0 [scan: ARGARV, only 3a-39, which has the block function]); **owner-reserved with R-3e-8: Q-155-111** |
| R-3b-13 | design-3b 5 | 3b-17 | **closed** at 3e (3.3) |

**Kept wrong answers in 3e's area, reach stated** [RECORDED + inference]: `3a-26` (number, node undefined: R-3a-1/2,
engine), `3a-48`, `3a-49` (FF4/CI-13's snippets, 2:1 node vs 1:1), `c3b3-09` (R-3b-12, engine), `s12-eval-scopes`
`es-parameter-against-var` (1, node 4), 125a's away rows (3a-15, -18, -24, -25, -27, -37; `3a-25`/`3a-27` hold the read
3.1 item 1 reroutes and are traced unchanged there), `3d-06`, `3d-25`, and R-3e-9: 3e moves none of them [inference:
none holds a moved class, `out-snip82-hits.tsv` and `work/fix/scan/snip82-fix-hits.tsv`]. Node not the edition: 3e-08's
second field (V8 hoists a var `arguments`), and the oracle reader's o03/o21 shapes (no gated input holds them).

### 5.4 The four scan shapes, rescanned ((lxxiii)(7)) [scan + code]

**Mechanisms**: CI-11's site reads the model's kind (equal); CI-12's list content is equal (3.3), and under option 1 the
chain's program-root guard goes (3.1 item 1); CI-13's boundary and name test are unchanged (3.6); CI-14's chain is
unchanged but for two equal Kind reads. Under Q-155-108 option 1 the program root has no materialised object, which
CI-5/CI-10's walk met (R-3a-3/8) but no CI-11..14 shape needs.

**Rescan** (`work/design/cross_ci_3e.py` over the tests reader's `out-*-hits.tsv` and `*-dx-hits.tsv` and this stage's
`scan-out-3e/snippets3e-hits.tsv`; output `scan-out-3e/cross-ci-3e.txt`; **re-run by the fixer** as
`work/fix/cross_ci_3e_r2.py` with the review's classes DX4, DX3F, MAPS, ARGARV, ARGARR, ARGARRN, ARGNULLEV, SVAE and the
29 drafts, output `work/fix/scan/cross-ci-3e-r2.txt`): snippets-d-82 CI14 9 (3a-05, 3a-17, 3a-33, 3a-38, 3a-42, 3a-43,
3a-45, 3a-51, 3b-14), CI11/12/13/13A 0; b1probes-86, bundle, vectors, the e populations and the corpus 0; snippets-3e
CI11 1 (3e-10), CI12 1 (3e-20), CI14 2 (3e-03, 3e-11). **One overlap** with a moving class: **3a-38** (CI14 and BFXA): it
moves by the entry list (3.3), not by the chain; no CI input holds a review class. These counts restate
scan3c-design.js's classes approximately; `rescan-o3d.md`'s figures (snippets CI12 3, CI13 1, CI13A 2, CI14 16 sites;
e-eval-neg CI12 2) differ by definition only [RECORDED, the tests reader] and stand. The gated stage's paper check
repeats the rescan against the candidate's diff [open].

## 6. Step c: the timing test and 90a's end

[code + RECORDED] `DeclarationDenseSourceTests.ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount` (500 and
2,000 `function f<i>(){return <i>;}` lines, bound `wide < baseline * 8.0`): no `arguments`, no eval, no block function.
**What 3e changes per compile** [inference]: per function, two AST eval walks fewer (L438 and L1154-1155 each walked the
whole function; now O(1) reads), the detector's mention bit gone, four booleans more copied in `MapFunctionFacts`; per
`FunctionDeclaration` one `DeclarationOf` and an `IsBlockFunction` test, as `MapScriptAnnexBAlias` already does at o3d;
`AnnexBAlias` and 59b's walk only for block functions (none here). Linear, slightly cheaper. **Forbidden** [S]: a scan
of `model.Scopes` or of all declarations per function or per block; `AnnexBAlias` for non-block functions; list
deduplication by linear search over a whole scope. The second timing test, `Issue966InertEvalTimingTests` (65,536
comment-only direct evals, bound 60 s; 1.4-4.2 s from `$REF` to 3d [RECORDED, trx]), is on the eval path: 3e changes no
per-call work there (the eager rule is per function).

**History** [RECORDED, the tests reader: `b1/*/c/timing.txt`]: 3 of 10 redo commit first takings failed and passed the
35c rerun (`c1-taking1` 8.1x, `c3a-r` 8.3x, `c3c-g` 9.4x); `c3d-g` passed (18.556 s); a pass prints no ratio. **Prediction**:
no test moves; the timing test passes its first taking with probability about 2 in 3, independent of a linear 3e
[inference]. **No leniency**: `STEPC_OWNER_IDS="3c"` (lib-v13.sh L335), so a 3e timing-only fail-then-pass stops after
the 35c rerun, as does a both-failed taking.

**The stop question, pre-drafted from Q-155-110 in two forms** (section 12): **on the stop (recommended)**, re-drafted by
the gated stage's paper check with its figures; continuing then needs a v13 fix stage that makes the owner route per
commit (one answer, text and prior list per id, the record form naming 3e's answer, self-tests 9n/9w and new cases, a
new list) and a carry of 3e's a-c (RB-16/16b's size; design-3d 6). **Up front** (not recommended): asked before 3e's
first gated step, so the v13 change lands before step a with no carry. Q-155-104's up-front form was ruled never asked
for 3d ((lxxix) decision 14) and Q-155-104 retired unfilled ((lxxxii) SP-4). The session's recommendation stays the
on-stop form [S]: 136a is recent and asking again before any evidence reads it as open; the cost of the stop is one
pause and one v13 stage, with probability about 1 in 3. *Alternative:* the up-front form, because 3e already needs a
v13 admission stage before its gated steps (section 10), into which the per-commit route could be folded at no extra
stage; the session may take it for that reason.

## 7. The snippets (DRAFTS; not step inputs)

### 7.1 The set

`rb20/snippets-3e/`: **29** drafts (revision 2), each a Script printing one line `<name> => <value>`, written by
`work/design/gen_snippets3e.py`; 3e-01..3e-16 are the tests reader's drafts (`work/read-tests-and-moves/cand3e`, node
answers `21bb5a30`) renamed, with 3e-05, 3e-08 and 3e-15 given try/catch so one throw cannot hide another part;
3e-17..3e-23 are the designer's (the mapping in a strict arrow; the write-only and copy-out-only hazard; `eval?.()`
and strict eval; CI-12; R-3a-8's compile order; a later lexical read; the parenthesised if clause); **3e-24..3e-29 are the
fixer's**, one per shape the review found (an arrow's `var arguments` with a block function `arguments`, simple and with
parameter expressions; a field initialiser's eval reading a local; a class heritage's first `arguments`; `Arguments`
null with a direct eval; a Script `var arguments` with a program-level arrow's eval). `expected.tsv` (devcheck's form,
the predicted 3e answer under the recommended answers), `expected-rows.tsv` (node, predicted o3d with its basis,
predicted `$REF`, predicted 3e under the recommended and the keep options, directions, mechanism), `MANIFEST.sha256`.
node v22.23.5's answers (`work/design/node-answers-r2.tsv`, 29 rows; its first 23 byte-equal to the designer's
`node-answers.tsv`) equal the "node expected" column on every row (the generator checks; 0 differ). **No o3d answer is
observed** (diag 0): the o3d column is inference except where it names a RECORDED analogue. Running them is the owner's
(Q-155-109).

### 7.2 Answers

| Snippet | Class | node v22 | predicted o3d (3d) | predicted 3e (recommended) | 3e vs 3d | 3e vs `$REF` |
|---|---|---|---|---|---|---|
| 3e-01-arrow-param-block-fn | DECISIVE | `1,number:1,number` | `undefined,undefined:undefined,undefined` (RECORDED analogue) | node | toward (K1) | toward |
| 3e-02-script-arguments | DECISIVE | `undefined\|undefined\|ReferenceError` | `undefined\|object\|[object Arguments]` (medium) | node | toward | toward |
| 3e-03-arrow-eval-writes-local | EXPECT | `2\|5:5` | same | same | unchanged | unchanged |
| 3e-04-strict-eval-reads-local | DECISIVE | `3` | same | same | unchanged | unchanged |
| 3e-05-class-key-eval | DECISIVE | `kx\|h` | `ReferenceError\|ReferenceError` (medium) | node | toward | toward |
| 3e-06-if-switch-param | EXPECT | `number:number:function` | same | same | unchanged | unchanged |
| 3e-07-later-lexical | EXPECT | `undefined:undefined` | same | same | unchanged | unchanged |
| 3e-08-nonsimple-arrow-eval-named | DIAG | `function\|fe:undefined\|function` | `undefined\|TypeError:undefined\|function` (low) | node | toward (first part) | toward |
| 3e-09-param-eval-vs-body | EXPECT | `1,2\|undefined,3` | same (medium) | same | unchanged | [inference: moved at 3c] |
| 3e-10-delete-arguments-holder | EXPECT | `true:true` | same (medium) | same | unchanged | unchanged |
| 3e-11-eval-declares-arguments | EXPECT | `9:3:4` | same (medium) | same | unchanged | unchanged |
| 3e-12-paren-eval-arrow | EXPECT | `2:1:3` | same | same | unchanged | unchanged |
| 3e-13-mapped-unmapped | EXPECT | `2:3:1:1` | same | same | unchanged | unchanged |
| 3e-14-block-arguments-mapped | EXPECT | `function\|7:6\|function` | same | same | unchanged | unchanged |
| 3e-15-global-eval-alias | DECISIVE | `undefined:function:2` | `undefined:TypeError` (medium, 3b-17's mechanism) | node (every option) | toward (K1) | unchanged (`$REF` node's, medium) |
| 3e-16-arrow-var-param | DECISIVE | `5:6:function:8` | `undefined:undefined:function:NaN` (3d-01 RECORDED in part) | node | toward (K1) | toward |
| 3e-17-mapped-first-in-strict-arrow | DIAG | `9` | `1` (medium) | node | toward | toward |
| 3e-18-write-only-and-copy-out-arguments | DECISIVE | `1:undefined\|1number` | same | same | unchanged | unchanged |
| 3e-19-optional-and-strict-eval | EXPECT | `undefined\|s` | same | same | unchanged | unchanged |
| 3e-20-script-block-function-arguments | EXPECT | `function\|function\|fa` | same (medium) | same | unchanged | unchanged |
| 3e-21-top-read-then-arrow-eval | DIAG | `undefined\|number` | `object\|object` (medium, CI-10) | node | toward | toward |
| 3e-22-later-lexical-read | DIAG | `ReferenceError` | `undefined` | node (every option) | toward (K1) | toward |
| 3e-23-if-clause-parenthesised-function | DIAG | `undefined` | [open] | node (Q-155-108 option 1) | [open] | [open] |
| 3e-24-arrow-var-arguments-block-fn | DECISIVE | `undefined\|function\|object\|1` | same (high; 3a-39 RECORDED) | same | unchanged | unchanged |
| 3e-25-nonsimple-arrow-var-arguments-block-fn | DIAG | `function\|object` | `undefined\|object` (medium, L843-848) | node (Q-155-107 option 1) | toward (K1) | toward |
| 3e-26-class-field-eval-reads-local | DECISIVE | `fi` | `ReferenceError` (medium) | node | toward | toward |
| 3e-27-heritage-arguments-mapped | DIAG | `9` | `1` (medium) | node | toward | toward |
| 3e-28-arguments-null-eval | EXPECT | `function\|7` | same (high) | same | unchanged | unchanged |
| 3e-29-script-var-arguments-arrow-eval | DIAG | `e\|top\|set\|set` | [open] | node (Q-155-108 option 1) | [open] | [open] |

**Totals** (recommended answers; corrected after the predictions lens, which counted 9 and 1 open on the 23): 29 rows;
**12 predicted to move against 3d, all toward node** (3e-01, -02, -05, -08, -15, -16, -17, -21, -22, -25, -26, -27);
**2 open** (3e-23, 3e-29: their o3d answer is not inferred); **15 unchanged**. 3e-09's "moved" is against `$REF` only.
Under the keep options (Q-155-107 option 3 and Q-155-108 option 2) only 3e-15 and 3e-22 move (the model's lists, every
option). Scan (`work/fix/scan/snippets3e-r2-summary.json`, scan3e.js): BFXA 1, BFXLL 3, ARGS 4, ARGAT 5, BFNAN 3, CI11 1,
CI12 1, CI14 2; (`snippets3e-r2-fix-summary.json`, scan-fix.js): DX4 1, DX3F 2, MAPS 2, ARGARV 2, ARGARR 1, ARGARRN 1,
ARGNULLEV 1, SVAE 1.

### 7.3 The existing snippets at 3e's step d (94a) [scan + inference + oracle]

Under the recommended answers **seven of snippets-d-82 move against 3d**, each predicted to node's full output line for
line (`work/design/predicted-outputs/`, checked against the tests reader's `snip82-node.tsv`), each with its flag:
`s12-function-kinds` (3 rows, K1), `3a-38` (K1), `3a-10`, `3a-21`, `3a-41` (K14), `s12-offset-key` (`key-in-heritage`),
and `3b-17` (K1; to `$REF`'s `f976bca2`). The other **75** are predicted at their 3d answers [inference, high: none holds
a class 3e moves; the 125a rows, 129a's 3b-14, `3a-24`/`3a-37` (RangeError, (lv) M-2) included]. **Inputs the review
found that hold a changed read and stay** [scan: `work/fix/scan-fix.js`; inference, high]: `3a-39-arrow-var-arguments`
(`undefined|function`, kept by the arrow list's `arguments` entry, 3.3); `s12-offset-key` `key-in-field` and
`s12-eval-scopes` `es-field-arguments`/`es-field-new-target` (field-initialiser evals reading no local, 3.2); `3a-25` and
`3a-27` (an indirect eval's top-level `arguments`, 3.1 item 1). A drift of any other row is a STOP (Q-155-7's pattern).

### 7.4 The development checks (candidate stage) [S]

- **D1** (`b1/dev/c3e-dev1`): `snippets-d-82` with a new expected file under the recommended answers, drafted as
  `rb20/expected-snippets-3e-dev.draft.tsv` (`work/design/gen_dev_expected.py`: a 4-line comment header, then 3c's and
  3d's `43e835d5` byte for byte but four EXPECT rows at their 3e values, `3a-10` `function|undefined`, `3a-21`
  `param|undefined`, `3a-38` `number`, `3a-41` `object|function`; these **replace the EXPECT values 121a and 122a
  recorded** (and 3a-41's), so the real file is assembled at a new path (110a's form) under the owner's answers; the
  fk-arrow rows and `key-in-heritage` are DIAG rows already at node's values); the bundle; and `b1probes-86` with
  `--commit-id 3e` under the B1REF list the answers leave in force. CLEAN needs every DECISIVE and EXPECT row EQUAL,
  every B-1 probe MATCH or EQUAL, 0 exception lines, 0 build warnings; `devcmp-v13.py` against `c3d-dev1` shows exactly
  the predicted rows. Under the keep options the old file stands.
- **D2, D3** after a revision; not clean after the third is DEVSTOP_Q (numbered from NEXT_Q then).
- **The 29 drafts** run only under Q-155-109's answer.

## 8. B-1 probes

**None proposed** [S]. A probe runs as indirect eval code (a Script). R-3a-5's change reaches a probe through a top-level
`arguments` read: `rs2-arrow-param-eval-arguments` holds one (a program-level arrow whose body and parameter default
read `arguments`; corrected after the predictions lens, which found the designer's "typeof globalThis.arguments" wrong),
traced unchanged in 3.1 item 1 (the same run-time walk) [code + inference, medium]; `ff6-field-direct-arguments` and
`ff6-key-object-method-in-field` hold it only inside eval strings (`SyntaxError`); the four `ff6-key-*` probes hold
`if (0)`-guarded evals in class keys (unevaluated) [scan + RECORDED]. Predicted: 85 probes at their 3d readings;
`ff2-arrow-destructured` `undefined` -> `5` under Q-155-107 option 1 (MATCH against the manifest under the changed
list; an INFO line against the reference and 3d), unchanged otherwise; `blockargs-arrow-non-simple-after` MATCH
(`function|fn`) [RECORDED, `b1/c3d-g/d/probes-b1.txt` L76]; `3a-12` and `s12-blockargs` `ba-function-non-simple` take the
model's `BlockFunctionAlias` holder route (DeclarationsWalk L847-L880), not 3e's new routes, and stay [the predictions
lens]. *Not taken:* twins of 3e-02/3e-17/3e-22 (a new probe whose reference answer differs from node's DIFFs at the
reference; 89a/94a).

## 9. Predictions per step

Against 3d under the **recommended answers** (Q-155-107 and Q-155-108 option 1, the v13 admission stage of section 10
done before mk-tree); "keep" = Q-155-107 option 3 and Q-155-108 option 2. The e populations' terser rows keep the shapes
(compress False) [inference, high].

| Step | Against 3d | Against `$REF` (SUMMARY) | Why |
|---|---|---|---|
| **a** (P, K) | equal row for row | `stop=0 note=1374 rows=213926` (3d's) | P: no parser change. K compiles every accepted input (ARGM 1,019, ARGU 300, ARGS 31, ARGAT 18, EVB 464, EVP 223, EVBA 51, BFN 646, IFFN 374, SWFN 90, BFXL 87, BFXLL 1, BFXP 17, BFARG 3, PEV1 1; BFXA/BFNA 0 [scan: `out-corpus-summary.json` `b2c9df3a`, 50,398 parsed]; MAPS 1, ARGNULLEV/ARGARV/SVAE/DX4 0 [scan: `work/fix/scan/corpus-stdout.json`]); risks only a lowering crash (risks 3, 6, 9) or accepted -> refused |
| **b** | equal row for row; **prepared hash unchanged** | `stop=0 note=700 rows=107196` | ForLoopPreparation unchanged (139a): L1097-1098 still copies the list the canonical dump hashes (`CanonicalDump.cs` L17-22); 37 corpus inputs hold the shape [scan: `scan-forbfn.js`, re-run by the fixer, `work/fix/forbfn-out.txt` `9d8b5348`: 49,639 scripts parsed, 37 inputs] |
| **c** | equal to 3d row for row | `stop=0 note=0 rows=7552` if the timing test passes its first taking | **The counter tests** (revised after the feasibility lens's blocking finding): ScalarParameterTests (all rows), RecompileContractTests (`ArgumentsCalleeIsRefused`, `AnAliasedArgumentsObjectIsRefusedToo`), Phase3CompilerSpecializationTests, NumericLocalTests, BlockScopedVarNumericLocalTests, each Passed, row by row in 3.1 item 4. **The answer tests** Issue971Tests (23), Issue912P3Char (8), Issue912ArgumentsShadowTests (9), Issue914 (5+16), DirectEvalClosureScopeTests (16), DirectEvalStrictnessAndHeritageTests (13), Issue912EvalHoistChar (10), Issue966InertEvalTests (39) [scan: test names; the tests reader]: their texts hold no moved class [scan: `work/fix/stepc-greps-o3d.txt` `0aa7baf5`, git grep at o3d over the test sources: no `extends eval`, no `[eval(` in a class, no `eval?.(`, no strict arrow, no arrow `var arguments`; 13 class field-initialiser evals, of which one in a function (Issue966InertEvalTests L84, `eval('//c')`, `undefined`, unchanged); the `var arguments`, `function arguments`, `typeof arguments` hits are in non-arrow functions, where the lists agree, or are Script-level `SyntaxError` checks]. Not a gated step but named here: the repository's architecture unit test fails at 3e under the recommended route unless Q-155-112 updates it (3.2). Timing section 6 (fail-then-pass about 1/3, stops) |
| **d** | **7 snippet moves** (allowed, 7 allow rows) and **1 B-1 probe move** (INFO) | `stop=0 note=201 rows=111716` [189 - 1 (3b-17 now equal to `$REF`) + 6 newly admitted = 194 against `$REF`, + 7 allowed against 3d; the predictions lens re-derived it from 3d's 189 NOTE lines and check-step-v13.py L855-1018] | section 7.3; bundle V001-V030 at their 3d answers (node = 3d on all; `$REF` differs only on V010, V015, admitted) [oracle + RECORDED]; vectors `semantics/annex-b/ab1/0001-0013`, `semantics/arguments/ff3/0001-0009`, `semantics/scopes/ff5/0001-0008` as at 3d [RECORDED]; `3a-39`, `key-in-field`, `es-field-*` unchanged (7.3) |
| **e-eval-neg** | equal row for row | `stop=0 note=0 rows=694` | 344 parsed: EVDAP 192, EVP 180, ARGPN 64, ARGU 60, ARGV/ARGFN/ARGLX 30, IEV 54 [scan `out-e-summary.json` `2957d741`]; ARGAT 10 and the 12 `arrow-fn-*-declare-arguments-assign*` tests hold program-level arrows whose `arguments` read 3.1 item 1 reroutes; their reads meet the arrow's own `var arguments` or take the same run-time walk (corrected after the predictions lens, which found the designer's "read globalThis.arguments" incomplete); the 60 `*-fn-body-cntns-arguments-*` tests have parameter expressions (ARGNULLEV 0); DX2 19 (strict evals: the gate still refuses) |
| **e-annexb-neg** | equal row for row | `stop=0 note=0 rows=2102` (its 4 failing rows as at `$REF` and 3d) | 3.3: no arrow-parameter or later-lexical block function; BFXL 84 earlier lexicals, BFXP 16 non-arrow parameters, BFARG 1 (`block-decl-func-skip-arguments`, K14, unchanged); ARGARR 0 |
| **e-class-neg** | equal row for row | `stop=0 note=0 rows=5924` (its 33 failing rows as at 3d) | ARGS 12 (eval strings; the 8 indirect-eval tests read a Script `var arguments = 1`, found by the static lookup), ARGM 24, ARGA 8, EVB 4; DX3 0, DX4 0, MAPS 0 |

**Step d's SUMMARY under each answer combination** (added after the predictions lens) [inference, from check-step-v13.py
L855-1018: a move is one NOTE against `$REF` if admitted plus one NOTE against 3d if allowed; a B-1 probe's move is an INFO
line; 3b-17 nets 0, -1 against `$REF` and +1 against 3d]:

| Q-155-107 | Q-155-108 | Moved snippet keys (all allowed) | B-1 probe | note |
|---|---|---|---|---|
| option 1 | option 1 | 3b-17, s12-function-kinds, 3a-38, 3a-10, 3a-21, 3a-41, s12-offset-key | ff2-arrow-destructured (INFO) | **201** |
| option 2 | option 1 | the same 7 | none | 201 |
| option 1 | option 2 or 3 | 3b-17, s12-function-kinds, 3a-38 | ff2-arrow-destructured (INFO) | 193 |
| option 2 | option 2 or 3 | 3b-17, s12-function-kinds, 3a-38 | none | 193 |
| option 3 | option 1 | 3b-17, 3a-10, 3a-21, 3a-41, s12-offset-key | none | 197 |
| option 3 | option 2 or 3 | 3b-17 | none | **189** |

Q-155-108 option 3 (split) holds 3e: the commit taken now is the alias reads alone, whose step d reads as the row
"option 2 or 3" with the Q-155-107 answer given; its later commit gets its own design.

**3b-17's prediction** (`function:2` under every option) is [inference, medium] with no recorded run: if 3e's answer is
other than `f976bca2`, the every-option allow row does not match and step d **stops under every option**. Q-155-109's
diag run (on 3e's candidate) is the one check of it before any gated step; 3e-15 is its kin. A predicted move that does
not happen leaves only an unused allow row (an INFO line, not a stop) [the feasibility lens].

**Any other move, at any step, stops** (131a; Q-155-7's pattern).

## 10. The allow file under 98a (against 3d)

`rb20/allow-prev-3e.draft.tsv` (written by `work/fix/write_allow_draft.py` from `work/design/allow-rows.tsv`: fields 1-4
as predict_gated.py wrote them, a design reference as field 5; the designer's one-off writer was not kept, so the fixer
recorded this converter, whose rows equal the designer's draft in fields 1-4; comment lines and **7 rows** in three
groups): under Q-155-107 option 1 `d|snippet|s12-function-kinds` `9a59c784` -> `42ca4934` and
`d|snippet|3a-38-param-named-arguments` `770d06a5` -> `a4c247b0`; under Q-155-108 option 1 `3a-10` `73044121` ->
`459260f6`, `3a-21` `139f8e39` -> `8cecb1e0`, `3a-41` `62e6d259` -> `88af83a2`, `s12-offset-key` `5f5ba20a` -> `1a08351a`;
under every option `3b-17` `a7787e43` -> `f976bca2`. Each new answer is node's full output (7.3); full sums in the file.
Under Q-155-107 option 2 the first group is kept (the snippet rows move under option 2 as well). **The B-1 probe needs no
row** (`--b1probe-rule manifest`). A group whose option is not taken is dropped before filing. The file is **a cont-list
filing, not a v13 list change**: `A3_ALLOW` must be listed by the commit's first launch into `b1/c3e-g` (run-step-v13.sh
L165-172; dev launches do not count), after the admission stage and the (xlv) key-form check.

**The v13 changes per answer** (drafted for a later v13 stage; nothing written into v13, `b1/inputs` or `b1probes`;
restated after the feasibility lens; **the whole admission stage lands before mk-tree and compile-1**, so every launch of
3e runs under one list):

- **Every option**: the allow file with the 3b-17 row (`A3_ALLOW` set; 3d ran with it unset). No admit row for 3b-17
  (its new answer equals `$REF`'s: `ref_ok`, check-step-v13.py L873-882, L1009); 129a's admit row L2336 stays, unused.
- **Q-155-107 option 1 or 2**: one dated text naming the answer; admit rows `d d|snippet|s12-function-kinds
  exact:sha256:9a59c784... exact:sha256:42ca4934...` and `d d|snippet|3a-38-param-named-arguments exact:sha256:770d06a5...
  exact:sha256:a4c247b0...` (admit L2336's shape) through `mk-admit-v13.py`'s new pinned dated block (fix 8/9's form),
  giving a new `admit-v13.tsv`; the new D1 expected file at a new path (110a's form; 3a-38's EXPECT).
- **Q-155-107 option 1 only** (the probe): a **new dated list file** with the rows `ff2-arrow-destructured 1 3d reference`
  and `ff2-arrow-destructured 3e * manifest`; **config `B1REF_LIST`** pointing at it (a config change; config not read
  here); **run-step-v13.sh L110's proof** ("written before commit 1": `listed_by` the first launch of any commit) made
  per list or with the superseded list named (a frozen rule's change, owner-reserved); spec 2.6 item 3, N-33 and N-34
  restated; self-test 23* and 24* cases. Prestart (L80-86) and devcheck (L18-30) read only the list's HASHCHECK and form
  and change only through the new path.
- **Q-155-108 option 1**: in the same dated text, admit rows for `3a-10` (`73044121` -> `459260f6`), `3a-21`
  (`139f8e39` -> `8cecb1e0`), `3a-41` (`62e6d259` -> `88af83a2`), `s12-offset-key` (`5f5ba20a` -> `1a08351a`); the D1
  file's EXPECT values for 3a-10, 3a-21, 3a-41 (122a's and 3a-41's recorded values replaced).
- **Q-155-112 option 1**: a declared `--allow-prefix scripts/performance/tests/` for 3e's path guard (mk-tree and
  commit-candidate), no list change otherwise.
- **Any change**: a new B1_LIST_SHA256 and MANIFEST.
- **Q-155-110** (either form, if the owner continues): the per-commit owner route (section 6).
- **Unchanged**: `DOCS_HOP_ONE_IDS="3c"` (3e's parent is o3d directly); 3e is already in `B1REF_COMMIT_ORDER`
  (`1 1a 1b 1c 2 3a 3b 3c 3d 3e 3f 3g`, spec-v13.md L725); `deleted.txt` empty (3e deletes no file).

## 11. The commit message (draft)

```text
SJL-15: read the arguments object and the Annex B aliases from the model (SJL-15.5 commit 3e)

The lowering reads the model's facts in place of its own scans and the parser bridge's
Annex B lists (rows FF3, FF5 and AB1):

- The arguments object: a function makes its binding at entry where the model says
  the object is needed and a direct eval or with can reach it, maps it where the model
  says it is mapped (the function's own strictness and parameter list), and keeps its
  parameters out of raw locals and itself out of tier-up only where the object is
  mapped or needed, or a var named arguments shares it. A Script has no arguments
  object: a top-level reference resolves as any other name (a module wrapper given
  argument names keeps its own).
- Direct eval: the compiler's own scans for a direct eval call are deleted; a function
  whose code, nested arrows and classes included, holds a direct eval or a with of any
  strictness keeps its locals out of raw locals.
- Annex B: the var bindings a block function's evaluation sets are the model's aliases,
  per function and for the Script, so that a block function named like an arrow's
  parameter, or withheld by a later lexical declaration, makes none; an if clause is a
  function declaration where the model says so; a block function named arguments in a
  function with parameter expressions sets the body's var of that name, and in an arrow
  whose body declares that var, the arrow's own.
- Arrows: a body var or function named like a parameter of an arrow without parameter
  expressions is that parameter's binding; a block function named eval in an arrow with
  parameter expressions is copied out as the model says. Function-kind tests read the
  model.

Listed answer changes, each toward the specification: <the rows the owner's answers list>.
Left as they are: the for-loop pass's copy of the bridge list in its output tree (until
the bridge goes); the copy-out's own blocking test for names other than arguments; the
eval code's own Annex B path (for the resolution commit).

<the two attribution trailers, exact, last: inserted only into the message file written at commit time ($TRAILERS_FILE), which the message check reads>
```

Under the keep options the bullets drop the clauses their option leaves (section 12) and "Left as they are" names them.
The message names no residual label, step label or file:line (greps).

## 12. Owner-reserved points (drafted questions; nothing asked)

Numbered from NEXT_Q `Q-155-107`; each at most 1,000 characters (`work/design/qlen.py`), headers at most 12 characters,
option labels at most five words, recommended first. Revised after the review (section 14): Q-155-107 and Q-155-108
name the table's flags, the D1 file's EXPECT changes and the fact FF5 reads; Q-155-109's counts are corrected; Q-155-111
(3e's leftovers, the records lens's blocking finding) and Q-155-112 (the architecture test outside the folder, the
feasibility lens) are new. **Not drafted as questions** [S]: R-3e-3's placement (3.3); the Kind part's placements inside
the series (R-3e-5, R-3e-6, 3g); the R-3a-3 eval form with R-3d-4 at 3g; one commit (3.0); no new B-1 probe (8); the
public-api row for `MentionsArguments` (3.0); the CommonJS carve-out (3.1 item 1: it keeps today's answer); the arrow
list's `arguments` entry (3.3: it keeps today's answer). NEXT_Q after these: **Q-155-113**.

| Question | Header | Ask | Blocks |
|---|---|---|---|
| Q-155-107 | `Q-155-107` | now | 3e's candidate (mk-tree) and the v13 admission stage |
| Q-155-108 | `Q-155-108` | now | the same |
| Q-155-109 | `Q-155-109` | before the candidate stage | 3e's diag checks; nothing gated |
| Q-155-110 (on-stop form, recommended) | `Q-155-110` | only on a timing-only step-c stop | 3e's step d and after |
| Q-155-110 (up-front form, not recommended) | `Q-155-110` | before the first gated step, only if the session takes this form | 3e's first gated step |
| Q-155-111 | `Q-155-111` | now | 3e's design text (R-3e-8, R-3e-9) and R4; not mk-tree under option 1 or 3 |
| Q-155-112 | `Q-155-112` | now | 3e's declared list (mk-tree) |

**Why 101a's "Ask at the stop" is not offered** in Q-155-107 and Q-155-108 [S; the records lens]: unlike 3a's, 3e's
moves are fixed before the candidate. D1 already needs the new expected file (121a's and 122a's EXPECT values) and,
under Q-155-107 option 1, the new B1REF list, before any candidate check; a stop at step d would put the same question
after steps a, b and c (about 2 hours) with nothing learned that D1 and a diag run do not show, and it would cost a
retake. *Alternative:* offering it as a fourth option (the session may add it; the cost is the stop and the retake).

### Q-155-107: the arrow corrections together (137a)

> Q-155-107 (SJL-15.5, commit 3e). Your answer 137a sent R-3d-1 to 3e, to ask once about the arrow corrections. They
> are the table's K1 shapes ('no row; stop, Q-155-7'), so this answers Q-155-7 for them in advance. Read from the
> model, a block function named like an arrow's parameter gets no Annex B alias: snippet rows fk-arrow-simple,
> fk-arrow-non-simple, fk-async-arrow (s12-function-kinds) move undefined,undefined to 1,number, and 3a-38 moves from
> 121a's EXPECT undefined to number (node's). R-3d-1's one condition moves probe ff2-arrow-destructured undefined to 5
> (node), which 105a reads against the reference. R-3c-7's non-simple-arrow copy-out moves no gated input; its
> eval-code site goes with R-3d-4 to 3g. The snippet moves need admit and allow rows and a new D1 expected file; the
> probe needs a dated text, a new B1REF list and a change to the 'written before commit 1' proof. How should 3e treat
> them?

1. **"Correct all at 3e (Recommended)"**: All four corrections; one v13 admission stage before 3e's candidate: two admit rows, two allow rows, the D1 file, the new B1REF list and the proof's change.
2. **"Correct Annex B, keep probe"**: The three fk rows and 3a-38 move (admit and allow rows, the D1 file); R-3d-1 and the non-simple-arrow return go to commit 10 with the bridge; no rule change.
3. **"Keep all to commit 10"**: Arrow bodies keep the bridge's Annex B lists, the non-arrow screen and the non-simple-arrow return until the bridge goes; no move, no v13 change.

**Notes:** every move is toward node and the edition; no step e or c input holds an arrow-parameter block function
[scan]. An arrow's own `var arguments` with a block function `arguments` (`3a-39`) keeps its answer under every option
(3.3). Option 3 leaves one `AnnexBFunctionNames` read for arrows (R-3a-6, R-3c-7 open). Seen: 137a, 105a, 121a; design-3e
3.3, 3.4, 10.

### Q-155-108: 3e's other answer changes (131a's "any unlisted answer change")

> Q-155-108 (SJL-15.5, commit 3e). Read from the model, 3e changes these answers, all toward node and the edition; the
> table expects no move for FF3 and AB1, and K1 and K14 are its 'no row; stop, Q-155-7' flags. Under any answer: 3b-17
> returns to the reference's function:2 (126a's admitted TypeError ends) and a later let withholds a function's alias
> (K1; no gated input). Also: no Script-level arguments (3a-10, 3a-21 field 2 from 122a's EXPECT object to undefined);
> 3a-41 (K14) object|object to object|function; key-in-heritage ReferenceError to heritage, because FF5's scans give
> way to DirectEvalOrWithWithin, not the cell's DirectEvalIn* (sloppy-only: an away move for a strict eval); it also
> counts evals in class keys and fields. On no gated input: arguments first read under forced strictness is mapped,
> and a parenthesised if-clause function. How should these be listed?

1. **"List all (Recommended)"**: 3e takes FF3, FF5's scans and the alias reads whole; one dated text admits 3a-10, 3a-21, 3a-41 and s12-offset-key; allow rows for those and 3b-17; the D1 file's EXPECT values.
2. **"List only the inevitable"**: Only 3b-17 and the later-let reads change; 3e keeps the Script object, the 3a-41 copy-out, the eval scans and the strictness mapping, recorded for a later commit you place.
3. **"Split 3e"**: Hold 3e; take the alias reads alone now (3b-17's move), the arguments and eval parts as a later commit (v13 ids and order change).

**Notes:** option 2 keeps FF5's two scans and FF3's mapping in the compiler (R-3e-1, -2, -4, -7), and with them the
architecture test's names (Q-155-112 then moot). Option 3 changes v13's commit order. A CommonJS module's top-level
`arguments` keeps its object under every option (3.1 item 1). Seen: 131a, 122a, 126a, 129a, 98a; design-3e 3.1-3.3, 9.

### Q-155-109: running 3e's 29 draft snippets

> Q-155-109 (SJL-15.5, commit 3e). 29 draft snippets exercise 3e's shapes: arrow-parameter and later-let aliases, an
> arrow's own var arguments, Script arguments, mapped and unmapped objects, the eval scans (strict, optional, in a
> class key, heritage or field, in an arrow), eval-declared arguments, Script and if-clause functions. Node's answers
> are known; 3d's are inferred for 27, recorded by analogy for few, open for 2; 12 are predicted to move toward node,
> 15 not. 3b-17's predicted function:2 has no run and gates step d under every answer. Diag budget is 0 ((lxxxii)). How
> should they be run?

1. **"Diag runs on both (Recommended)"**: Two runs in 128a's form (budget two): the drafts on o3d's build and on 3e's candidate, compared row by row against the predictions; any unpredicted difference is a design revision before any gated step. Step d's inputs stay.
2. **"Diag on 3e only"**: One run on the candidate (budget one), read against node and the predicted o3d answers; rows whose 3d answer is only inferred cannot decide.
3. **"Record only"**: No run; the shapes are named in the design and in R4.

**Notes:** 138a's two runs settled 3d's 31 drafts (all equal). Making the drafts step inputs is not offered (89a, 94a).
Seen: 128a, 135a, 138a; design-3e 7.

### Q-155-110 (contingent; pre-drafted under (lxxiii)(5)): a timing-only step-c stop at 3e

**On-stop form** (recommended; `<...>` from `check-step.txt` and `timing.txt`). **Blocks:** 3e's step d.

> Q-155-110 (SJL-15.5, commit 3e, step c). The timing test (2,000 vs 500 top-level functions, bound 8.0x) failed at
> 3e's step c, <ratio>x (<wide> ms vs <base> ms); its same-binary 35c rerun passed in <duration>. Your answer 136a was
> for 3c only ('3d-3g keep 90a's end'), so the stage stopped. 3e removes two per-function scans and adds no
> per-declaration work. History: 3 of 10 first takings of the redo's commits failed (8.1x to 9.4x) and passed their
> rerun. Every other step-c test passed as at 3d. How should this taking be read?

1. **"Host timing, continue (Recommended)"**: For 3e only: both takings are reported and c maps to c-35c. Before d, a v13 fix stage makes the owner route per commit (answer, text, prior list), carries 3e's a-c and changes its self-tests. Both failing still stops.
2. **"Host timing, 3e to 3g"**: The same for 3e, 3f and 3g, with one v13 change.
3. **"Measure first"**: A locked measurement (72a's form) before reading the taking.

The both-failed form asks the same facts with "Measure first (Recommended)", "Retake step c once", "Hold 3e".

**Up-front form** (not recommended). **Blocks:** 3e's first gated step.

> Q-155-110 (SJL-15.5, commit 3e, before its gated steps). Your answer 136a kept 90a's end for 3d-3g. 3 of 10 first
> takings of step c's timing test failed just above the 8.0x bound and passed their rerun; 3d passed. 3e adds only
> linear work, and needs a v13 admission stage before its steps anyway. A fail-then-pass at 3e will stop the stage.
> Should the v13 stage also make the owner route per commit and add 3e, so such a taking continues under a filed record?

1. **"Ask on the stop (Recommended)"**: Keep 136a; ask only if it happens (about 1 in 3).
2. **"Add 3e now"**: The admission stage also makes the route per commit and adds 3e with a dated text; no carry; both failing still stops.
3. **"Add 3e to 3g now"**: The same for 3e to 3g.

### Q-155-111: 3e's leftovers (131a's "with 3a's open leftovers")

> Q-155-111 (SJL-15.5, commit 3e). Your answer 131a put 3a's open leftovers in 3e, and the records place R-3a-4 (i)/(ii)
> and CI-14's coverage limit with the commit that owns the arguments binding (3e); R-3b-14 was placed there too. 3e's
> model facts change none of them: R-3a-4 needs a change to 3a's ArgumentsChain (a with entry; a holder with a
> parameter eval), R-3b-14 is a run-time declaration under a with, CI-14's limit is 3a's own check. Their reach is 0,
> and evidence needs a new step-d snippet (89a, 94a). The fixer also found R-3e-9: an arrow's own var arguments without
> a block function shares the enclosing function's object (node: undefined; reach 0). Where should these go?

1. **"Place at 3g (Recommended)"**: 3g's design (binding resolution) takes them with the chain, drafting any new snippet or listed move as its own question; 3e stays as drafted.
2. **"Take at 3e with snippets"**: 3e's design is revised to change ArgumentsChain and VisitBlock's arrow branch, with new step-d snippets admitted; a further review before mk-tree.
3. **"Record open for R4"**: No placement in the series; R4 names them open, with their reach.

**Notes:** the designer's draft recorded them open by a session decision (R-3e-8, decision 11); the records lens found
that a placement other than 3e is the owner's. Seen: 131a, 89a, 94a; rb8/carried-items.md CI-6 (L171-189), CI-14
(L288-296); amendment 4.1; re-plan L268-272, L280-281; design-3e 3.6, 5.

### Q-155-112: the architecture test outside the folder (83a)

> Q-155-112 (SJL-15.5, commit 3e). The repository's unit test scripts/performance/tests/test_phase3_architecture.py
> asserts that the names ParametersContainDirectEval and BodyContainsDirectEval appear in CreateFunction.cs. 3e deletes
> both scans (FF5's rest), so CI's unittest run (ci.yml L112) fails from 3e on; no gated step runs it. The test is
> outside the compiler folder, so a change to it is yours (83a). How should 3e treat it?

1. **"Update it in 3e (Recommended)"**: 3e declares --allow-prefix scripts/performance/tests/ and the test asserts the fact the gate reads (DirectEvalOrWithWithin); every commit stays green.
2. **"Update it at R4"**: 3e leaves the test failing until the records commit R4 changes it; 3e's message names the failure.
3. **"Keep the scans"**: 3e keeps FF5's two scans (Q-155-108 option 2's part), so the test stays true.

**Notes:** keeping the identifiers alive in comments only to satisfy the assertion is not offered. Seen: 83a, 74a;
design-3e 3.2, 10.

## 13. Risks the review should test

1. **FF3's three facts** (3.1): `ArgumentsMapped` is read both by the mapping (L626) and by the scalar refusal (L1095),
   so a mapped object is never built over scalar parameters; the unmapped builder reads no cell (L625); every caller of
   `MaterializeArgumentsBinding` (VisitIdentifier L535, L548; VisitBlock L128, L133; FastCompiler.cs L872; Resolutions
   L623; VisitCallExpression L160; the write path) gets the facts of its root function; a root with no facts entry
   (none expected: CreateFunction L94 already throws for one) is not reached.
2. **The program root** (3.1 item 1): every Script/indirect-eval/`new Function` wrapper top-level `arguments` read,
   write, `typeof`, `delete` (VisitUnaryExpression L67-84) and with-path takes the ordinary resolution; a Script
   `var arguments` or alias is found; module code unchanged (L498).
3. **The alias pass** (3.3): one `MapAnnexBAlias` per block function; the two maps' keys (the function's offset; the
   variable scope's node offset) cannot collide (`TryAdd` throws as 3a's does); `arguments` never in a function list;
   walk order = the bridge's registration order (the global property creation order, `3d-06`'s family).
4. **Equality of the lists outside K1** (3.3): RegisterAnnexB (BridgeScopes L188-226) against `AnnexBVarScope`
   (DeclarationsWalk L910-958) condition by condition: static blocks, strictness, generators/async, catch parameters,
   switch cases, if clauses, `arguments`, earlier lexicals and earlier block functions; and the three differences of
   3.3 ((i) K1; (ii) an existing var or function, made by the hoisting loop; (iii) `arguments` in an arrow).
5. **The copy-out after the lists change** (3.3 (b)): the claim that an arrow's parameter binding blocks the copy-out
   (IsLexical on parameters, FastFunctionScope L980; `fk-declaration-simple` `9,number` RECORDED as the analogue).
6. **The scalar gate** (3.2): `DirectEvalOrWithWithin` covers every candidate the scans counted but `eval?.()`
   (strict ones, arrows, parameter initialisers); `with` and `debugger` stay the detector's; static blocks.
7. **Labelled block functions** (3.3): the bridge's registration of `{ l: function f(){} }` against the model's admission.
8. **R-3a-7's route** (3.3 (a)): `GetAnnexBOuterBinding` finds exactly the body's `arguments` binding (no inner lexical
   `arguments` between: the model would have given `None`); the single-environment case keeps today's path.
9. **IsIfClauseFunction** (3.3): every if-clause `FunctionDeclaration` is in the set (keyed by the function's offset);
   the four VisitIfStatement tests; eval code's if clauses (L711-712).
10. **Predictions** (7, 9): each predicted output equals node's line for line; no other step-d row, B-1 probe, vector,
   step-c test or e row moves.
11. **Step c** (6): no per-scope scan; two AST walks per function fewer.
12. **Comments** (3.0): no residual label or file:line in an added line (greps).
13. **`arguments` in an arrow's list** (3.3): the entry exactly where the alias is `VarOrFunction` of the arrow's own
   variable scope; `3a-39` and 3e-24 unchanged; a holder's `BlockFunctionAlias` still skipped (L72); 3e-25 under
   Q-155-107 option 1 only.
14. **The host-argument root** (3.1 item 1): every root with `hostArgumentNames` keeps L548; no other function-less root
   does; the CommonJS wrapper's `typeof arguments` stays `object`.
15. **The scalar refusal** (3.1 item 4): `ArgumentsVarInCells` read from the Function scope's declarations (Kind Var,
   not lexical) for every function whose body declares `var arguments`; each counter test row as predicted.
16. **The chain's program-root guard** (3.1 item 1): deleted only with the root's object (option 1); a Script `var
   arguments` or alias is forwarded to; with none the chain ends at the root.
17. **IsIfClauseFunction's throw** (3.3): never fires on the bridge's trees (every `IsStatement` clause in the set).

## 14. Changes at review

**Written 2026-12-16 by the RB-20 fixer and closer** after four review lenses (model-soundness, predictions, records,
feasibility) on the designer's draft `8e4daeb7` (kept as `work/pre-fix-rb20/design-3e.md`). Each finding was checked
against the files it names first (o3d by `git show`/`git grep` with `GIT_OPTIONAL_LOCKS=0`; v13 read only, config not
read; node v22.23.5 and `python3 -I -B` only under `rb20/work`). New work under `work/fix/`: `scan-fix.js` (the review's
classes, `scan/*`), `cross_ci_3e_r2.py` (`scan/cross-ci-3e-r2.txt`), `stepc-greps-o3d.txt`, `forbfn-out.txt`,
`write_allow_draft.py`, `scan_slips.py` and `show_calls.py` (the hygiene check of this run's transcripts,
`scan-slips-1.txt`), `dump_cmds.py`, `sections/` (the texts this revision put in place). The generator
`work/design/gen_snippets3e.py` gained 3e-24..3e-29 and the corrected 3e-23 row (node `node-answers-r2.tsv`, 29 rows,
0 differ); `gen_dev_expected.py` restated its header. Outcomes: **3 blocking fixed (one by drafting an owner question),
19 should-fix fixed (two by drafting owner questions), 12 nits answered.**

**Model-soundness lens**

| # | Sev. | Finding | Outcome |
|---|---|---|---|
| MS1 | blocking | the model's lists drop `arguments` from an arrow whose body has `var arguments` and a block function `arguments`; the copy-out would then write the enclosing function's object (away) | **Fixed** (3.3): `arguments` enters an arrow's list where the alias is an existing var of the arrow (the reviewer's option A, the bridge's entry); option B not taken (R-3e-9). **Found gated reach**: `3a-39-arrow-var-arguments` (snippets-d-82) holds the shape, so the draft would have stopped step d; now predicted unchanged. Drafts 3e-24, 3e-25; scan classes ARGARR/ARGARRN/ARGARV; section 1 finding 2 corrected |
| MS2 | should-fix | R-3a-5's change would reach the CommonJS wrapper (host argument names, a function-less root): away | **Fixed** (3.1 item 1): a root with `hostArgumentNames != null` keeps L548's object; recorded with the row it serves; reach 0, modules budget 0 |
| MS3 | should-fix | L1153's added shapes include a nested class's field initialisers, unnamed; DX3 scan did not count them | **Fixed** (3.2, 9, Q-155-108): named; draft 3e-26; DX4 scanned over every population: 2 step-d snippets and 1 step-c test hold one, none reads a local (traced unchanged) |
| MS4 | should-fix | the L626 move is wider than a strict arrow (class heritage under forced strictness); its reach scan only grepped `'use strict'` | **Fixed** (3.1 item 3, Q-155-108): the class is "the first reference compiled under forced strictness"; MAPS scan parses arrows and class heritage and keys: 0 answer inputs, 1 corpus input; draft 3e-27 |
| MS5 | should-fix | "the lists agree outside K1" is not literal: existing var/function names differ | **Fixed** (1, 3.3, risk 4): three differences stated, (ii) traced harmless |
| MS6 | nit | the ArgumentsChain program-root guard's fate | **Answered** (3.1 item 1, 3.6 CI-12, 5): deleted under Q-155-108 option 1 with the root's object, so an arrow's eval chain forwards to a real Script binding; kept under option 2; draft 3e-29; SVAE reach 0 |
| MS7 | nit | `Arguments` null with a direct eval: no eager root binding at 3e | **Answered** (3.1 item 2): traced, answers equal; draft 3e-28; ARGNULLEV reach 0 (the 60 `fn-body-cntns` tests have parameter expressions) |
| MS8 | nit | IsIfClauseFunction should fail loudly on a miss | **Answered** (3.3, risk 17): cross-check with `IsStatement`, throw on a miss |
| MS9 | nit | R-3d-1's one condition also unscreens non-arrows with a separate environment | **Answered** (3.4): "screen unless `HasSeparateVariableEnvironment`", value-equal through VisitBlock L87-90 |

**Predictions lens**

| # | Sev. | Finding | Outcome |
|---|---|---|---|
| PR1 | should-fix | the draft-move count (11/12) is wrong: 9 and 1 open | **Fixed** (7.2, Q-155-109): with the six new drafts, 29 rows: 12 toward, 2 open, 15 unchanged |
| PR2 | should-fix | 3e-23's generated prediction disagrees with 7.2 | **Fixed**: the generator predicts `undefined` under Q-155-108 option 1, its o3d and direction [open] |
| PR3 | should-fix | 3a-25/27, rs2-arrow-param-eval-arguments and the e-eval-neg ARGAT tests hold the rerouted read; the design said none does | **Fixed** (3.1 item 1, 7.3, 8, 9): named, traced, helper change stated, the scan's blind spot (eval strings) stated |
| PR4 | should-fix | some predictions could not be checked from the package | **Fixed**: (a) `work/fix/stepc-greps-o3d.txt` `0aa7baf5`; (b) `work/fix/forbfn-out.txt` `9d8b5348` (37 inputs); (c) `work/fix/write_allow_draft.py` records the allow converter; (d) 3b-17's every-option stop consequence stated (9) |
| PR5 | should-fix | step-d counts only for two answer combinations | **Fixed** (9): a table for every combination (201, 201, 193, 193, 197, 189) and option 3's reading |
| PR6 | should-fix | the questions do not name the K1/K14 flags | **Fixed** (3.3, 3.4, 7.2, 7.3, Q-155-107, Q-155-108) |
| PR7 | nit | "probe rows" for snippet rows | **Answered** (Q-155-107) |
| PR8 | nit | 3e-16's `m` part is not an Annex B shape | **Answered** (3.3, 3.4: h, k and n under R-3d-1) |
| PR9 | nit | the D1 draft has a comment header beyond four EXPECT changes | **Answered** (7.4; the generator's header now says so) |

**Records lens**

| # | Sev. | Finding | Outcome |
|---|---|---|---|
| RC1 | blocking | R-3a-4 (i)/(ii) and CI-14's limit "recorded open" by the session though the records place them at 3e and the remedy is the owner's | **Fixed by an owner question**: **Q-155-111** (with R-3b-14 and the fixer's R-3e-9); 3.6, 5 and decision 11 corrected |
| RC2 | should-fix | R-3c-7's first site moved to 3g without saying so in Q-155-107 | **Fixed** (Q-155-107's text, 3.4) |
| RC3 | should-fix | R-3c-6's class-kind part placed at commit 6 (outside the series) by the session | **Fixed** (3.5, R-3e-5): placed inside the series at 3g, with the default constructor traced there; R4 corrects design-3c L495 |
| RC4 | should-fix | the questions hide the K-flags and FF5's fact choice | **Fixed** (Q-155-107, Q-155-108; 3.2 says the choice is the owner's, inside Q-155-108) |
| RC5 | should-fix | 101a's "Ask at the stop" is not offered | **Fixed** (12): the reason it is not offered is stated, with the alternative |
| RC6 | should-fix | "probe rows"; 121a/122a EXPECT wording; the D1 file's EXPECT replacement unstated | **Fixed** (Q-155-107, Q-155-108, 3.4, 7.4, 10) |
| RC7 | should-fix | the RB-20 log's DEPARTURE record incomplete | **Fixed**: late DEPARTUREs by lib dep, actions-v13.log L22147 (the designer), L22150, L22153, L22156 (the readers), and the four lenses' own (L22135-L22144), each stamped by its dep call; RB-20-actions.log carries a CORRECTION line for line 5; SESSION-RESPONSE decision 18 corrected |
| RC8 | nit | R-3a-3's eval form unplaced | **Answered** (3.6): with R-3d-4 at 3g, `3a-50` named |
| RC9 | nit | records and tag slips (121a quote, a tag, 132a's three lists, the 12-06 reading (u), option 2's R-3d-1 placement, CI-13 wording) | **Answered** (1, 3.4, 3.6) |

**Feasibility lens**

| # | Sev. | Finding | Outcome |
|---|---|---|---|
| FE1 | blocking | the scalar refusal on `ArgumentsMapped` alone fails `ScalarParameterTests` L72 (`var arguments`) at step c | **Fixed** (3.1 item 4, 9): the refusal reads `ArgumentsMapped || ArgumentsVarInCells` (a `var arguments` of a sloppy simple-parameter function with a binding); every counter test predicted per row, Passed |
| FE2 | should-fix | deleting the scans breaks `scripts/performance/tests/test_phase3_architecture.py`, outside the folder | **Fixed by an owner question**: **Q-155-112** (3.2, 10) |
| FE3 | should-fix | R-3a-4 and R-3b-14 have no placement | **Fixed** with RC1 (Q-155-111) |
| FE4 | should-fix | the v13 change list is mis-scoped (only run-step checks the proof; a new list file and config path; the stage before mk-tree) | **Fixed** (3.4, 10) |
| FE5 | nit | the allow draft's 3a-41 reference names the rejected fix | **Answered**: regenerated by `write_allow_draft.py` (rows 1-4 unchanged) |
| FE6 | nit | the EXPECT values read as new answers | **Answered** (Q-155-107, Q-155-108) |
| FE7 | nit | B1REF_COMMIT_ORDER, deleted.txt and the allow file's filing implicit | **Answered** (1, 10) |

**What changed in the package**: `design-3e.md` (this text); `SESSION-RESPONSE-rb20-draft.md` (decisions revised and
added); `allow-prev-3e.draft.tsv` (header and one design reference; rows 1-4 unchanged); `expected-snippets-3e-dev.draft.tsv`
(header only; body unchanged); `snippets-3e/` (29 drafts; the 23 old `.js` byte-equal); `work/design/gen_snippets3e.py`,
`gen_dev_expected.py`, `node-answers-r2.tsv`; `work/fix/*`; `MANIFEST.sha256` rebuilt. **Not changed**: the seven allow
rows' answers, the six predicted outputs, the predicted step-d moves and SUMMARY under the recommended answers, the
prediction for every step's row set.

