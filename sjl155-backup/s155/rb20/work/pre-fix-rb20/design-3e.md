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
  seen** (3a to 3d's gated steps). Section 14 is left for the fixer.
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
- **Status.** The designer's draft, before review. No candidate exists; nothing was built or run but node v22.23.5 and
  `python3 -I -B` (3.13.18) under `rb20/work/`. Owner-reserved points are drafted in section 12 from **Q-155-107**
  (Q-155-107 to Q-155-110); nothing is asked, admitted or decided. The draft snippets (`snippets-3e/`) and the draft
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
compiler folder is the owner's); 94a, 98a (a move against the previous commit is allowed only when its new answer is
admitted against the reference, "equal to it, or a NOTE", check-step-v13.py L29-31, and named in an allow file written
before the first gated step); 105a (records L975: `ff2-arrow-destructured` read against the reference "at every
commit ... any other move stops"); 121a (R-3a-6, "the bridge fix stays the owner's"); 122a (3a-10/3a-21 EXPECT
`function|object`, `param|object`, R-3a-5 recorded); 125a, 126a, 129a (3b-17's TypeError admitted away, admit L2336);
139a (the for-loop pass keeps its copy to commit 10).

**The step inputs** [RECORDED, brief]: B1_PROBES `b1probes-86`, B1_SNIPPETS `snippets-d-82`, `$REF` `s155/ref`
(MANIFEST `93158930`), admit `fec84c53`, B1_LIST_SHA256 `512ac15c...8111`; previous gated commit 3d, A3_PREV
`b1/c3d-g` (label map `ec12c563`, the identity; `c/rows.tsv` `94df923a` = `$REF/c`); commit id 3e. **3e's parent is o3d
directly** (`DOCS_HOP_ONE_IDS="3c"`; no docs hop). 3d's SUMMARY lines [RECORDED, `b1/c3d-g/*/check-step.txt`]: a
`stop=0 note=1374 rows=213926`, b `note=700 rows=107196`, c `note=0 rows=7552`, d `note=189 rows=111716`, e-eval-neg 694,
e-annexb-neg 2102, e-class-neg 5924 rows, each `stop=0 note=0`.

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
2. **AB1's lists from the model change exactly K1's shapes** [code: `P/Bridge/BridgeScopes.cs` L188-226 against
   `F/DeclarationsWalk.cs` L825-981]: the bridge admits a block function named like an **arrow's parameter** (arrow
   parameters are never `Declare`d) and one withheld by a **later** lexical declaration (its test covers only names
   already passed, L209-215); the model refuses both. Everything else agrees (generators/async, strict code, static
   blocks, catch parameters, parameters of non-arrows, `arguments` in non-arrows, switch and if clauses).
3. **The FF3 facts are narrower than the compiler's mentions**, and the mapping is decided today by the strictness of
   the code where the first reference is compiled (`VisitIdentifier.cs` L626), not by the owner's facts.

## 2. The rows 3e implements, and what it leaves [S]

| Row | What 3e takes | Model members read | Lowering sites [code at o3d] | Expected |
|---|---|---|---|---|
| **FF3** | the arguments binding's existence at a program root (none: R-3a-5), its eager creation, its mapping and the scalar-parameter and tiering refusals read the model's facts; `MentionsArguments` deleted | `EnvironmentOf(node).Arguments`, `.ArgumentsNeeded`, `.ArgumentsMapped`, `.DirectEvalOrWithWithin` (copied per function) | VisitIdentifier L424-549 (program root), L617-661 (L626 mapping); CreateFunction L145-149, L437-440, L643, L1080-1115, L1141-1172, L1232-1252; FastFunctionScope L358-365 | moves predicted (section 9; Q-155-108) |
| **FF5** (rest) | both AST scans deleted: L437 by FF3's eager rule, L1153 by `DirectEvalOrWithWithin` | `DirectEvalOrWithWithin` (any strictness) | CreateFunction L437-440, L1153-1155; VisitIdentifier L158-270 deleted | one predicted move (`key-in-heritage`, Q-155-108); K5 unmoved |
| **AB1** (rest) | the function bodies' and the program's Annex B entry lists from `AnnexBAlias` (`BlockFunctionAlias`) per variable scope; `IsIfClauseFunction` at VisitIfStatement's clause test; the copy-out's `arguments` alias read widened to `VarOrFunction` in a separate environment (R-3a-7) | `AnnexBAlias`, `BindingKind.BlockFunctionAlias`, `Declaration.IsBlockFunction`, `.IsIfClauseFunction`, `ScopeOf`/`ParentOf` (59b's walk) | Resolutions L118-120, L138-159, L360-372 (the walk); CreateFunction L407-415; VisitBlock L35-36, L64-81 (reads the handed list); VisitProgram L285-300; FastCompiler.cs L829-848; VisitIfStatement L20, L25, L40, L47 | moves predicted (K1: Q-155-107, Q-155-108); 3b-17 back to `$REF` |

**Left** [S]: ForLoopPreparation L1097-1098's copy of the source body's list into the prepared tree (**139a**, to
commit 10; re-plan 3.3's "ForLoopPreparation" item is superseded by 139a: the lowering never reads that copy at o3d,
since it reads `AnnexBFunctionNames` only on a function's body block and on the program [code: `git grep`]); the
bridge's own computation (`P/Bridge`, commit 10, 83a); the copy-out's blocking test and target search for names other
than `arguments` (`IsAnnexBHoistingBlocked` L923-940, `GetAnnexBOuterBinding` L942-970: not an `AnnexBFunctionNames`
read; R-3e-3); eval code's Annex B (eval-kind tests at 3g with R-3d-4); R-3a-4 (i)/(ii), R-3b-14 (section 3.6).

## 3. The change

### 3.0 Files (declared for the path guard; all inside the compiler folder) [S]

| # | File | Change |
|---|---|---|
| 1 | `C/Syntax/FastCompiler.ModelFacts.cs` | `FunctionParameterFacts` gains `HasArgumentsBinding` (`Arguments != null`), `ArgumentsNeeded`, `ArgumentsMapped`, `IsArrow` (`FunctionFacts.Kind == FunctionKind.Arrow`); `MapFunctionFacts` (L361-372) copies them from the `environment` and `facts` it holds; `IsArrowOf(AstFunctionExpression)`; `AnnexBEntryNamesOf(AstFunctionExpression)`; `IsScriptAnnexBAliasName`'s comment (L630-635) restated, since VisitProgram now reads that list; **under Q-155-107 option 1** L492-493's screen applies to every single-environment function (R-3d-1) |
| 2 | `C/Syntax/FastCompiler.Resolutions.cs` | `MapArgumentsAlias` and `MapScriptAnnexBAlias` (L307-372) folded into one per-declaration read `MapAnnexBAlias`: the alias kind of **every** block function (`AnnexBAliasKinds`, keyed by its function's offset) and the `BlockFunctionAlias` names per variable scope (`ScriptAnnexBAliasNames`, unchanged, and a new `FunctionAnnexBAliasNames` by the variable scope's node offset); the if-clause functions' offsets (`IsIfClauseFunction`); Kind reads L617, L660, L680 |
| 3 | `C/Declarations/FastCompiler.CreateFunction.cs` | L413-415 hands over the model's list; L437-440 eager rule; L643 tiering reads `ArgumentsNeeded`; L1095 refuses on `ArgumentsMapped`; L1141-1172 gate on `DirectEvalOrWithWithin`, no `mentionsArguments` out; `ScalarReplacementHazardDetector.MentionsArguments` deleted; ten Kind reads (L103, 108, 129, 202, 276, 599, 609, 637, 994, 1004) |
| 4 | `C/Expressions/FastCompiler.VisitIdentifier.cs` | L158-270 deleted (the scans); the `arguments` branch leaves a program root to the ordinary resolution (Q-155-108 option 1); L626 mapping by the root function's `ArgumentsMapped`; Kind reads L370, L503 |
| 5 | `C/Statements/FastCompiler.VisitProgram.cs` | L285-300 enumerates the model's Script alias names (`programAnnexBAliasNames`, read since 3b) in place of `program.AnnexBFunctionNames` |
| 6 | `C/Statements/FastCompiler.VisitBlock.cs` | Kind read L111 (the hand-over at L35-36 and the loop L64-81 are unchanged in form: they read what CreateFunction hands over) |
| 7 | `C/FastCompiler.cs` | copy-out L829-841: a `VarOrFunction` alias of `arguments` in a non-arrow function with a separate environment sets that var (R-3a-7, Q-155-108 option 1); **under Q-155-107 option 1** L843-848 deleted (R-3c-7); Kind reads L733, L864, L1202 |
| 8 | `C/Scope/FastFunctionScope.cs` | `MentionsArguments` (L358-365) deleted (a public property: R4's public-api row, 3d's precedent) |
| 9 | `C/Expressions/FastCompiler.VisitCallExpression.cs` | Kind reads L172, L210, L807, L848 |
| 10 | `C/Expressions/FastCompiler.VisitAssignmentExpression.cs` | Kind read L213 |
| 11 | `C/Expressions/FastCompiler.VisitUnaryExpression.cs` | Kind read L68 (CI-11's site) |
| 12 | `C/Expressions/FastCompiler.VisitObjectLiteral.cs` | Kind reads L458, L535 |
| 13 | `C/Statements/FastCompiler.VisitIfStatement.cs` | the four clause tests (L20, L25, L40, L47) also require the model's `IsIfClauseFunction` for the clause's function (Q-155-108 option 1) |

**Unchanged** [S]: `ForLoopPreparation.cs` (139a), `DirectEvalSupport.cs` (no `Execute` signature change, 3.6),
`TieringRecompileContract.cs` (its parameter keeps its type; the caller passes the fact), `FreeNameScan.cs` (its
L210 Kind read is FC1's walker, 3g), `CreateClass.cs` (`createClass`/`forceStrictMode` are the caller's arguments, 3.5),
the bridge, the AST (`AstBlock.AnnexBFunctionNames` stays), the Frontend, the engine, tests, projects.

**The declared list follows the answers** [S]: under Q-155-108 option 2 files 13 and the R-3a-5/R-3a-7 parts drop and
FF3/FF5's scan parts stay (section 12); under Q-155-107 option 2 or 3 the R-3d-1 and L843-848 edits drop. Each answer
fixes the list **before mk-tree** as a design amendment (3d's rule: "N changed, N declared").

**Comments** [code + S]: new and reworded comments cite rows, answers and readings, never a residual label
(`R-3e-n`, `R-3a-n`), a step label, a `b1/` path or a `<file>.cs:<line>` (`greps-v13.sh` L20).

**Size** [inference]: about +260 to +380 / -200 to -260 lines in 13 files (the scans' deletion about -110; the alias
pass about +60; FF3 about +60 / -40; the 28 Kind reads about +/-30; R-3a-5, R-3a-7, R-3c-7, R-3d-1 and IsIfClauseFunction
about +40 / -15; comments). Comparable to 3d (13 files, +430/-93) [code: `git diff --stat d34e5279 34e40da4`].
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
L986-991); writes do not count. `ArgumentsMapped` (L1454) = needed && the owner's own `!IsStrict && HasSimpleParameterList`
(L691).

**The four reads** (each through the per-function facts map; library nodes are not held past the constructor, reading
(i)):

1. **The program root has no binding** (Q-155-108 option 1). In the `arguments` branch (`VisitIdentifier.cs` L424-549),
   after the module test (L498-501), a reference whose `scope.Top.RootScope.Function` is null (a Script, an indirect
   eval's Script, an arrow at program scope) leaves the branch and takes the ordinary resolution below it
   (`TryResolveEvalShadow`, `TryGetStaticIdentifierVariable`, the run-time lookup, the with-aware path). The writes reach
   it the same way (`VisitAssignmentExpression.cs` L212-219 call `VisitIdentifier(identifier, false)` first). This
   closes **R-3a-5** (CI-7: `3a-10` and `3a-21` field 2 `object` -> `undefined`, node `undefined`), and with it **R-3a-3**'s
   program form and **R-3a-8** (CI-5, CI-10: no root object an arrow's static lookup could find; draft 3e-21 `object|object`
   -> `undefined|number`, node `undefined|number`). A Script binding named `arguments` (a `var arguments`, a Script
   Annex B alias, CI-12) is found by the static lookup as today's own-variable test found it (draft 3e-20
   `function|function|fa`, unchanged). Indirect-eval class tests that read `arguments` after a Script `var arguments = 1`
   (`e-class-neg` `indirect-eval-contains-arguments.js` and three kin, passed at `$REF`) keep their answer: the global
   var is found [code + inference, high]. *Under option 2* the branch keeps L548 at the program root (R-3e-1).
2. **Eager creation** (CreateFunction L437-440): `if (facts.ArgumentsNeeded && facts.DirectEvalOrWithWithin)
   MaterializeArgumentsBinding();` in place of `!IsArrowFunction && (scan || scan)`. Arrows have no binding (needed
   false); the set covers every eval reader (an eval reader is a candidate within, so `DirectEvalOrWithWithin` holds)
   and adds only functions that already need the object. Against the scan it **drops** `eval?.()` (indirect: cannot see
   the binding, unobservable; `key-optional-is-indirect`, `de3-optional-eval-is-indirect` unmoved) and **adds** an eval in
   a nested class's key or heritage and in a catch or arrow parameter's pattern default (the scan misses them,
   VisitIdentifier L246-269, VisitCallExpression L150-156): toward node (oracle o10, o25 of the rows reader; draft
   3e-05). *Not taken:* `ArgumentsNeeded` alone (eager for every reading function: more compiled-code change for the
   same answers).
3. **The mapping** (`MaterializeArgumentsBinding`, VisitIdentifier L617-661): at L626 `!IsStrictMode &&
   functionScope.Function != null && HasSimpleParameterList(...)` becomes `functionScope.Function != null &&
   FunctionFactsOf(functionScope.Function).ArgumentsMapped`. Equal wherever the object is observable and the first
   reference is compiled in the owner's own strictness; it **moves** a sloppy function whose first reference sits in a
   strict arrow, unmapped today (L626 tests the arrow's `IsStrictMode`, CreateFunction L262-266) and mapped by the
   model (draft 3e-17 `1` -> `9`, node `9`; the code-sites reader's p1; no gated input holds it [scan: the step inputs'
   `'use strict'` hits 3a-20, c3b3-05, s12-offset-key, none this shape]). Where the object is built but not needed (a
   write-only `arguments`, a `var arguments` alone, a copy-out only) it is now unmapped: unobservable (nothing reads it).
   *Under option 2* L626 stays (R-3e-2).
4. **`MentionsArguments` replaced**: `CollectScalarParameterNames` (L1095) refuses scalar parameters when
   `facts.ArgumentsMapped` (the only reason the comment L1090-1094 gives: a mapped object is built from the
   parameters' `JSVariable` cells, L644-657); the tiering gate (L643) passes `facts.ArgumentsNeeded` to
   `TieringRecompileContract.Admits` (its reason is `arguments.callee` identity, reachable only through an observable
   object; the gate already requires a non-arrow function with no nested function and scalar-replaceable locals, L636-642,
   so an eval or a block function never reaches it). `TryPlanScalarReplacement` loses its `mentionsArguments` out
   parameter, the detector's `MentionsArguments` (L1243-1252) and L1150/L1170; `FastFunctionScope.MentionsArguments`
   (L358-365) is deleted, its one reader being L1095 [code: `git grep`]. **The hazard kept apart** [code + S, the
   code-sites reader]: existence (`HasArgumentsBinding`), observability (`ArgumentsNeeded`) and mapping
   (`ArgumentsMapped`) are three facts; since the mapping test (item 3) and the scalar refusal read the same
   `ArgumentsMapped`, a mapped object is never built over scalar parameters (the unmapped one reads
   `functionScope.ArgumentsExpression`, L625, no cell). Draft 3e-18 (`1:undefined|1number`, node equal) holds the two
   shapes that change storage (a write-only `arguments`; a block function named `arguments` with no read). Answers
   unchanged [inference, high]; storage and tiering widen (an arrow reading its enclosing `arguments`, a strict function
   reading its own: scalar parameters allowed).

**`HasArgumentsBinding`** is copied for the review's cross-check (a function root whose facts say no binding keeps
today's path, which returns the parameter or block binding of that name first, VisitIdentifier L452 and L620-621)
[S]; no lowering site branches on it at 3e. *Not taken:* refusing creation where it is false (equal answers, a new
throw risk).

### 3.2 FF5's rest: the compiler's own direct-eval scans [code + oracle + S]

- **L437-440**: FF3's eager rule (3.1 item 2).
- **L1153-1155** (TryPlanScalarReplacement): `if (isAsyncOrGenerator || directEvalOrWithWithin) return false;` with the
  caller passing `facts.DirectEvalOrWithWithin` (CreateFunction L145). The detector keeps its own `with` and `debugger`
  tests and its nested-function scanner (L1232-1384). Against the scans this **drops** `eval?.()` (unobservable: indirect
  eval sees no local) and **adds** an eval in a nested class's heritage, keys or decorators, which the scan stops at
  (L268-269): such an eval reads the function's locals by name, so today's scalar local is a wrong answer. Gated:
  `s12-offset-key` **`key-in-heritage`** `THROWS ReferenceError` (`$REF` and 3d) -> `heritage` (node) [RECORDED +
  oracle]; the other DX3 inputs (`ff6-key-*` x4, `pn1-heritage-outer-name`) read no local and stay [scan + RECORDED,
  MATCH at 3d]. *Under Q-155-108 option 2* the AST scan stays at this one site (R-3e-4).
- `VisitIdentifier.cs` L158-270 are then **deleted** (no caller).
- **K5** [code + scan + oracle]: the bridge keeps a parenthesised callee as the expression marked `WasParenthesized`
  (`P/Bridge/BridgeTreeBuilder.Expressions.cs` L54-55, L203-212) and the model strips any number of parentheses
  (`DeclarationsWalk.cs` L1049-1056): `(eval)(...)` is direct on both sides. Gated inputs: `s12-offset-key` (3 rows),
  `de3-paren-*` (3 probes), corpus T053160; all equal three ways at 3d. Predicted unmoved; draft 3e-12 `2:1:3`.
- **Why not DirectEvalInParameters/DirectEvalInBody** [code + oracle]: they are sloppy-only and own-code only, so at
  L1153 a strict function's eval (`key-in-strict-function` `strict`; V017; vector `ff5/0007`; 3e-04 `3`, 3e-19) would
  meet scalar locals: an **away** move. They are read already where they fit (the eval-shadow boundary, CreateFunction
  L356-362; rule (b), VisitCallExpression L210-213; Resolutions L272-300, L660, L680). *Not taken:* the word-for-word
  swap; keeping the scan at L1153 as a tier policy without asking (131a names "the compiler's own direct-eval scans" as
  3e's, so keeping one is Q-155-108 option 2). Reading `DirectEvalOrWithWithin`, FC1's transitive fact, for a storage
  gate at 3e is a session reading [S]: the fact is in the per-function map since 3a, and FC1's 3g cell is "deferral and
  capture predictions read FreeNames/Captured" (corr L28), which this read does not take.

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
  **`arguments` is never put in a function's list** (its alias is the Arguments binding, or a holder's
  `BlockFunctionAlias` that CreateHolderArguments makes: today VisitBlock L72 skips it for a holder and the bridge leaves
  it out of non-arrows, L201-206); **it is put in the Script's** (CI-12: both lists hold it, `DeclarationsWalk.cs`
  L876-893). Eval code's list is not kept (VisitProgram does not read one under the eval flag, L285; R-3d-4's 3g);
- **the if-clause function offsets** (`Declaration.IsIfClauseFunction`, L290), for VisitIfStatement (below).

No new tree walk, one `AnnexBAlias` call per block function as today; `DeclarationOf` per `FunctionDeclaration` is
already made at o3d by `MapScriptAnnexBAlias` [code].

**The reads**:

- **CreateFunction L413-415** hands VisitBlock `AnnexBEntryNamesOf(functionDeclaration)` (strict: none, as the model
  gives none) as `IFastEnumerable<StringSpan>` (`new StringSpan(name)`; equality is by content, `StringSpan.cs` L118,
  L206; 3d's H4 note) in place of `(Body as AstBlock).AnnexBFunctionNames`. VisitBlock L64-81 is unchanged (its
  lexical skip L69 and holder skip L72 now never fire for a model name, and stay).
- **VisitProgram L285-300** enumerates `programAnnexBAliasNames` (`ModelFacts.cs` L628, copied from Resolutions' Script list at FastCompiler.cs L240) in place of `program.AnnexBFunctionNames`; its tests (strict, eval flag, lexical, own variable) stay.
- **VisitIfStatement** L20, L25, L40, L47 (Q-155-108 option 1): the clause is a function declaration only if the model
  says `IsIfClauseFunction` for its function; a parenthesised function expression as a clause (`if (x) (function f(){})`)
  is then an expression statement (draft 3e-23, node `undefined`; the base reads it as a declaration, VisitRuntimeFunction
  Declaration L702 `Id!`, base answer [open]; 0 gated reach [scan: no such form in the step inputs]).
- **The copy-out** (FastCompiler.cs L814-910): (a) 3a's alias read (L829-841) gains the `VarOrFunction` case for
  `arguments` in a non-arrow function whose variable environment is separate (Q-155-108 option 1): the value is assigned
  to the var the model names, the body's own `arguments` binding VisitBlock L128-129 made, found by
  `GetAnnexBOuterBinding` (its lexical flag is not changed, so the direct-eval conflict sets, VisitCallExpression L901-912
  and FastFunctionScope L780-830, are untouched) and the method returns. This closes **R-3a-7** (`3a-41` `object|object`
  -> `object|function`, node equal). *Not taken:* the one-flag fix at VisitBlock L129 that CI-9 names, because
  `IsLexical` also feeds the direct-eval conflict and reuse sets [code], so it could move eval shapes no row lists.
  (b) Every other name keeps the base's blocking test and target search (R-3e-3): with the entry lists equal except on
  K1's shapes, the only names whose entry binding disappears are an arrow's parameter (its parameter binding blocks the
  copy-out as it does for non-arrows: `fk-declaration-simple` `9,number` at 3d [RECORDED]) and a name withheld by a later
  lexical in an enclosing block (that block's lexical binding exists when the inner declaration is compiled, so
  `IsAnnexBHoistingBlocked` blocks it [code: VisitBlock L22, `CollectTopLevelLexicalBindings` at block entry]).

**What moves** (section 9): K1's two classes. **An arrow's parameter**: `s12-function-kinds` `fk-arrow-simple`,
`fk-arrow-non-simple`, `fk-async-arrow` `undefined,undefined` -> `1,number`; `3a-38` `undefined` -> `number` (R-3a-6:
the bridge's arrow list no longer read; **121a's bridge fix is not made**, the compiler stops reading the list); drafts
3e-01, 3e-16's `m` part. These are in **Q-155-107** (3.4). **A later lexical declaration**: **3b-17**
`UNCAUGHT TypeError` (3d, admitted away under 126a/129a) -> `function:2` (`$REF`, node, the edition): the Script's
binding for `f` is no longer made, so the global eval's function is found by the run-time lookup (VisitIdentifier
L314-337, `IsScriptAnnexBAliasName` false) [inference, medium; re-plan 3.3 L291-L299]; this closes **R-3b-13** (design-3b
5: "a Script block function the bridge gives an alias and the model does not"); draft 3e-15; and function-level reads
(draft 3e-22 `undefined` -> `ReferenceError`, node equal; 0 gated reach [scan: BFXLL in the step inputs is 3b-17 only,
0 in the e populations, the bundle, the vectors; corpus 1, T053169, compile only]). These two follow from reading the
model's lists under **every** option; they are listed in Q-155-108.

**The e populations** [scan + RECORDED]: `e-annexb-neg` holds BFN 538, IFFN 370, SWFN 77, BFXL 84 (all earlier
lexicals: BFXLL 0), BFXP 16 (non-arrow parameters: equal), BFARG 1; BFXA, BFNA, BFARGA 0. Its four failing rows
(`block-decl-func-skip-arguments` x2, K14: the model's alias is the Arguments binding and the copy-out writes it, as at
`$REF`, 3d, node and V028; `script-decl-lex-collision` x2, K1: run-time global bookkeeping, outside AB1's reads) are
predicted unchanged. A labelled block function (`staging/sm/.../block-scoped-functions-deprecated-redecl.js`, corpus
only) is admitted by the model (doc L599-604); whether the bridge registers it is [open] (risk 7).

### 3.4 The arrow corrections under 137a (one owner question, Q-155-107) [code + RECORDED + oracle]

The set [RECORDED: rb19-wf-output.md L283; design-3d L504; design-3c L490, L496]:

| Item | Site at o3d | Correction | Gated move | Drafts |
|---|---|---|---|---|
| **R-3d-1 = R-3c-1** | ModelFacts L492-493 (`function.IsArrow ? null : ...ParameterNames`) | screen every function whose `HasSeparateVariableEnvironment` is false (one condition) | `d\|b1probe\|ff2-arrow-destructured` `undefined` -> `5` (node; DIAG 3c-19 `undefined:undefined` vs node `5:6`) | 3e-16 (`undefined:undefined:function:NaN` -> `5:6:function:8`), 3d-01 (`undefined:undefined:function` at o3d, c3d-diag-2 -> `5:6:function`) |
| **R-3c-7** | FastCompiler.cs **L733-736** (was L731-737 at o3b) and **L843-848** (was L838-843) | L843-848 deleted: the `eval` alias of a non-simple arrow is a bound `BlockFunctionAlias` (DeclarationsWalk L876-893) and is copied out; `arguments` is decided by L829-841 (holder, None) and the `VarOrFunction` route. L733-736 is reached only under the eval flag (L711-712 divert every other if clause) and stays, its arrow test read from the facts (3.5), with R-3d-4 at 3g (R-3e-6) | none (AFNX 0 in every gated input; `s12-blockargs`, `blockargs-arrow-non-simple-after` hold holders, decided before L843) [scan + RECORDED] | 3e-08 (outer: `undefined\|TypeError` [inference, low] -> `function\|fe`, node) |
| **fk-arrow rows** | AB1's entry list (3.3) | the model's list | `d\|snippet\|s12-function-kinds` 3 rows `undefined,undefined` -> `1,number` | 3e-01 |
| **R-3a-6** (121a) | AB1's entry list (3.3) | the model's list (no bridge change) | `d\|snippet\|3a-38-param-named-arguments` `undefined` -> `number` | - |

**What the corrections need** [code + RECORDED]: `ff2-arrow-destructured` is read against the reference at every
commit (105a; the B1REF list row `ff2-arrow-destructured 1 * reference`, `b1/notes/dated/b1probe-ref-2026-12-12.tsv`),
so its move stops unless a dated text re-reads 105a from 3e (rows `1 3d reference` and `3e * manifest`), the frozen
"written before commit 1" proof that run-step, prestart and devcheck apply to that list is changed (owner-reserved;
spec 2.6 item 3, N-33/N-34), and a new B1_LIST_SHA256 is made, **before 3e's D1** (devcheck reads the same list); no
admit or allow row (`--b1probe-rule manifest`). The two snippet keys need **admit rows** (their new answers differ from
`$REF`) in a dated text with a new admit list, and **allow rows** against 3d (section 10). All four moves are toward node
and the edition. The options (section 12): correct all (recommended), correct the Annex B rows and keep R-3d-1 (no
frozen-rule change), or keep all (the compiler keeps reading the bridge's lists for arrow bodies: one `AnnexBFunctionNames`
read left, to commit 10).

### 3.5 R-3c-6's Kind part [code + S]

`IsArrowFunction` is read 32 times in 10 files at o3d, as at o3b and o3c [code: `git grep -c`, the code-sites reader].
3e moves **28** to the model (27 where Q-155-107 option 1 deletes L843-848) through `FunctionParameterFacts.IsArrow` (equal by construction: the bridge copies the same
`FunctionNode.IsArrow` the walk reads into `FunctionFacts.Kind`, design-3d 3.2): CreateFunction 10, VisitCallExpression 4,
FastCompiler.cs 4 (L733, L843 under option 2 only, L864, L1202), Resolutions 3, VisitIdentifier 2 (L370 in
`VisitIdentifierReference`, which has no caller at o3d [code]; L503), VisitObjectLiteral 2, VisitBlock 1,
VisitUnaryExpression 1 (CI-11), VisitAssignmentExpression 1. Two go with the deleted scans (VisitIdentifier L252,
CreateFunction L437). Two stay in **AST walkers** with no compiler instance: FreeNameScan L210 (FC1's walker, 3g) and
`EvalArgumentsWriteScan` (FastCompiler.cs L1098, 3b's eval-argument write scan): **R-3e-5**. The class-kind part
(`createClass`, `forceStrictMode`) is the caller's knowledge passed by CreateClass (L610-789), not an AST read; FF1's
`facts.IsStrict` already covers class strictness [code]; they stay (R-3e-5). *Not taken:* mapping `createClass` to
`FunctionKind.ClassConstructor/DerivedConstructor` (a default constructor's facts are not traced).

### 3.6 The carried items [S]

| Item | Source | At 3e |
|---|---|---|
| **R-3d-1** (= R-3c-1) and the arrow set | 137a; design-3d L504; design-3c L490, L496 | **asked once, Q-155-107** (3.4); recommended: corrected at 3e |
| **CI-13** | (lxxiii)(7); boundary CreateFunction **L356-362** at o3d (L353-358 at o3c; L357 is SI-3's `sloppyFacts` line); `TryResolveEvalShadow`'s name test VisitIdentifier L40-41 | **taken as a scan shape and closed for the series**: 3e changes neither the boundary nor the name test (its L437 edit is below the boundary block; the Kind reads are value-identical), so no later 3x is "the commit that changes" them unless its own design says so; rescanned (5.4): 0 inputs. Under Q-155-107 option 1 the R-3d-1 screen removes body bindings from single-environment arrows (ASV), which CI-13's walk could meet: no CI input holds ASV (5.4) |
| **R-3c-6** Kind part | design-3c L495 | **taken** for 28 reads (3.5); two walker reads and the class-kind parameters are R-3e-5 |
| **R-3c-7** | design-3c L496 | in Q-155-107 (3.4); its re-located sites L733-736, L843-848 |
| **R-3a-3** | CI-5 | program form **closed** with R-3a-5 (Q-155-108 option 1); eval-top form unchanged (VisitIdentifier L471-495, Inherited, 3b's plan) |
| **R-3a-4** (i)/(ii) | CI-6; amendment 4.1 | **not taken** [S]: FF3's facts change neither 3a's chain at a `With` entry nor a holder whose parameters hold a direct eval; the remedy is a change to `ArgumentsChain` (Resolutions L586-646) whose evidence would need a new step input (89a/94a: the owner's); reach 0 [records: design-3a 4, simulation]; recorded open (R-3e-8) |
| **R-3a-5**, **R-3a-8** | CI-7, CI-10; 122a | **closed** under Q-155-108 option 1 (3.1 item 1); kept under option 2 (R-3e-1) |
| **R-3a-6** | CI-8; 121a | **closed in the compiler** under Q-155-107 option 1 (the bridge's arrow list is no longer read; the bridge fix itself is not made, 121a) |
| **R-3a-7** | CI-9 | **closed** under Q-155-108 option 1 by the alias route (3.3), not by the flag |
| **CI-11** | VisitUnaryExpression L67-80 | its Kind read moves (equal); population 0 in a holder [RECORDED RB-6c 2.3; rescan 5.4]; draft 3e-10 `true:true` |
| **CI-12** | Resolutions L605-612 | **answered**: `arguments` enters the Script's alias list, from the model exactly as from the bridge (3.3); the Script binding is found by the static lookup after R-3a-5's change; draft 3e-20 |
| **CI-14** | ArgumentsChain L586-646, CheckHolderChain L517-553, CreateHolderArguments L657-669, VisitBlock L126-130 | unchanged by 3e but the Kind reads L617, L660 (equal); the known coverage limit of 3a's own check stays recorded (R-3e-8); rescan 5.4 |
| **R-3b-14** | amendment 4.1 (last row) | **not taken** [S]: a run-time shape (a `var arguments` an earlier direct eval declares inside a with, read by a later eval under the same plan); no model fact describes run-time declarations; recorded open (R-3e-8) |
| **R-3b-13** | design-3b 5 | **closed** by 3.3 (3b-17 returns to `$REF`) |
| **Execute's parameterBindings** (carry-forward 7; reading (t)'s gap) | CI-25; re-plan 3.3 | **not taken**: no 3e read needs `Execute`'s parameters changed (VisitCallExpression L172's `disallowArgumentsDeclaration` reads the facts' kind without a signature change; `CollectDirectEvalParameterBindings` L984-1014 keeps its rule, its two Kind reads equal); the placement passes to 3g's design (re-plan 3.6) |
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
| 121a, 122a, 125a, 126a, 129a | | moves of 3a-38, 3a-10, 3a-21, 3a-41 (their recorded EXPECT values) and 3b-17 (admitted away) are owner questions (Q-155-107, Q-155-108) |
| 139a | the copy stays to commit 10 | ForLoopPreparation unchanged |
| 83a, 74a | | nothing outside the folder; no Frontend change |

## 5. Residuals and records

| Name | Shape | Answer | Status |
|---|---|---|---|
| **R-3e-1** [code] | under Q-155-108 option 2 only: a program root's `arguments` keeps the materialised object (R-3a-5 with R-3a-3's program form and R-3a-8) | 3a-10/3a-21 field 2 `object`; 3e-02, 3e-21 | under option 1 closed |
| **R-3e-2** [code] | under Q-155-108 option 2 only: the mapping by the reference's strictness (L626) | 3e-17 `1` (node `9`) | under option 1 closed |
| **R-3e-3** [code + S] | the copy-out's blocking test and target search for names other than `arguments` stay the compiler's (`IsAnnexBHoistingBlocked`, `GetAnnexBOuterBinding`), not `AnnexBAlias`; equal on every input where the entry lists are equal, and blocked on K1's shapes (3.3 (b)); a later enclosing block function of the name (V8 admits the inner one, the edition and the model refuse it: oracle o21b `1:2:2`) keeps today's answer | the o21 family: [open] at o3d, no gated input [scan, approximate: BFXLL counts lexicals, not later block functions] | placed with the lowering of statements on the shared tree (commits 4-9), as R-3d-2's collectors [S]; *not taken:* the general `None -> no copy-out` read at 3e (it would move the o21 family away from node, toward the edition, on no gated input) |
| **R-3e-4** [code] | under Q-155-108 option 2 only: the AST scans stay at L437 and L1153 | key-in-heritage ReferenceError; 3e-05 | under option 1 closed |
| **R-3e-5** [code] | R-3c-6's remainder: FreeNameScan L210 and EvalArgumentsWriteScan's L1098 arrow tests (AST walkers), and CreateClass's `createClass`/`forceStrictMode` parameters | equal | FreeNameScan with FC1 at **3g**; the eval-argument write scan with the eval cell's tests at **3g** (R-3d-4); the class parameters to **commit 6** (functions and classes on the shared tree) as the caller's arguments, not reads [S] |
| **R-3e-6** [code] | R-3c-7's first site (L733-736) under the eval flag only | AFNX 0 | with R-3d-4 at **3g** (its Kind read taken at 3e) |
| **R-3e-7** [code] | under Q-155-108 option 2 only: VisitIfStatement's AST clause test takes a parenthesised function expression (or an arrow) as a clause's declaration (`Id!` at FastCompiler.cs L702) | 3e-23 [open] | under option 1 closed |
| **R-3e-8** [S] | R-3a-4 (i)/(ii), R-3b-14, CI-14's coverage limit | reach 0 | recorded open (not 3x shapes of FF3/AB1's facts) |
| R-3b-13 | design-3b 5 | 3b-17 | **closed** at 3e (3.3) |

**Kept wrong answers in 3e's area, reach stated** [RECORDED + inference]: `3a-26` (number, node undefined: R-3a-1/2,
engine), `3a-48`, `3a-49` (FF4/CI-13's snippets, 2:1 node vs 1:1), `c3b3-09` (R-3b-12, engine), `s12-eval-scopes`
`es-parameter-against-var` (1, node 4), 125a's away rows (3a-15, -18, -24, -25, -27, -37), `3d-06`, `3d-25`: 3e moves
none of them [inference: none holds a moved class, `out-snip82-hits.tsv`]. Node not the edition: 3e-08's second field
(V8 hoists a var `arguments`), and the oracle reader's o03/o21 shapes (no gated input holds them).

### 5.4 The four scan shapes, rescanned ((lxxiii)(7)) [scan + code]

**Mechanisms**: CI-11's site reads the model's kind (equal); CI-12's list content is equal (3.3); CI-13's boundary and
name test are unchanged (3.6); CI-14's chain is unchanged but for two equal Kind reads. Under Q-155-108 option 1 the
program root has no materialised object, which CI-5/CI-10's walk met (R-3a-3/8) but no CI-11..14 shape needs.

**Rescan** (`work/design/cross_ci_3e.py` over the tests reader's `out-*-hits.tsv` and `*-dx-hits.tsv` and this stage's
`scan-out-3e/snippets3e-hits.tsv`; output `scan-out-3e/cross-ci-3e.txt`): snippets-d-82 CI14 9 (3a-05, 3a-17, 3a-33,
3a-38, 3a-42, 3a-43, 3a-45, 3a-51, 3b-14), CI11/12/13/13A 0; b1probes-86, bundle, vectors, the e populations and the
corpus 0; snippets-3e CI11 1 (3e-10), CI12 1 (3e-20), CI14 2 (3e-03, 3e-11). **One overlap** with a moving class:
**3a-38** (CI14 and BFXA): it moves by the entry list (3.3), not by the chain. These counts restate scan3c-design.js's
classes approximately; `rescan-o3d.md`'s figures (snippets CI12 3, CI13 1, CI13A 2, CI14 16 sites; e-eval-neg CI12 2)
differ by definition only [RECORDED, the tests reader] and stand. The gated stage's paper check repeats the rescan
against the candidate's diff [open].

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

`rb20/snippets-3e/`: **23** drafts, each a Script printing one line `<name> => <value>`, written by
`work/design/gen_snippets3e.py`; 3e-01..3e-16 are the tests reader's drafts (`work/read-tests-and-moves/cand3e`, node
answers `21bb5a30`) renamed, with 3e-05, 3e-08 and 3e-15 given try/catch so one throw cannot hide another part;
3e-17..3e-23 are the designer's (the mapping in a strict arrow; the write-only and copy-out-only hazard; `eval?.()`
and strict eval; CI-12; R-3a-8's compile order; a later lexical read; the parenthesised if clause). `expected.tsv`
(devcheck's form, the predicted 3e answer under the recommended answers), `expected-rows.tsv` (node, predicted o3d with
its basis, predicted `$REF`, predicted 3e under the recommended and the keep options, directions, mechanism),
`MANIFEST.sha256`. node v22.23.5's answers (`work/design/node-answers.tsv`) equal the "node expected" column on every
row (the generator checks; 23 rows, 0 differ). **No o3d answer is observed** (diag 0): the o3d column is inference
except where it names a RECORDED analogue. Running them is the owner's (Q-155-109).

### 7.2 Answers

| Snippet | Class | node v22 | predicted o3d (3d) | predicted 3e (recommended) | 3e vs 3d | 3e vs `$REF` |
|---|---|---|---|---|---|---|
| 3e-01-arrow-param-block-fn | DECISIVE | `1,number:1,number` | `undefined,undefined:undefined,undefined` (RECORDED analogue) | node | toward | toward |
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
| 3e-15-global-eval-alias | DECISIVE | `undefined:function:2` | `undefined:TypeError` (medium, 3b-17's mechanism) | node | toward | unchanged (`$REF` node's, medium) |
| 3e-16-arrow-var-param | DECISIVE | `5:6:function:8` | `undefined:undefined:function:NaN` (3d-01 RECORDED in part) | node | toward | toward |
| 3e-17-mapped-first-in-strict-arrow | DIAG | `9` | `1` (medium) | node | toward | toward |
| 3e-18-write-only-and-copy-out-arguments | DECISIVE | `1:undefined\|1number` | same | same | unchanged | unchanged |
| 3e-19-optional-and-strict-eval | EXPECT | `undefined\|s` | same | same | unchanged | unchanged |
| 3e-20-script-block-function-arguments | EXPECT | `function\|function\|fa` | same (medium) | same | unchanged | unchanged |
| 3e-21-top-read-then-arrow-eval | DIAG | `undefined\|number` | `object\|object` (medium, CI-10) | node | toward | toward |
| 3e-22-later-lexical-read | DIAG | `ReferenceError` | `undefined` | node (every option) | toward | toward |
| 3e-23-if-clause-parenthesised-function | DIAG | `undefined` | [open] | node (option 1) | [open] | [open] |

**Totals** (recommended answers): 23 rows; 11 predicted to move against 3d, all toward node; 12 unchanged. Under the keep
options (Q-155-107 option 3 and Q-155-108 option 2) only 3e-15 and 3e-22 move (the model's lists, every option).
Scan (`scan-out-3e/snippets3e-summary.json`): BFXA 1, BFXLL 3, ARGS 3, ARGAT 4, BFNAN 2, CI11 1, CI12 1, CI14 2.

### 7.3 The existing snippets at 3e's step d (94a) [scan + inference + oracle]

Under the recommended answers **seven of snippets-d-82 move against 3d**, each predicted to node's full output line for
line (`work/design/predicted-outputs/`, checked against the tests reader's `snip82-node.tsv`): `s12-function-kinds`
(3 rows), `3a-38`, `3a-10`, `3a-21`, `3a-41`, `s12-offset-key` (`key-in-heritage`), and `3b-17` (to `$REF`'s `f976bca2`).
The other **75** are predicted at their 3d answers [inference, high: none holds a class 3e moves; the 125a rows, 129a's
3b-14, `3a-24`/`3a-37` (RangeError, (lv) M-2) included]. A drift of any other row is a STOP (Q-155-7's pattern).

### 7.4 The development checks (candidate stage) [S]

- **D1** (`b1/dev/c3e-dev1`): `snippets-d-82` with a new expected file under the recommended answers, drafted as
  `rb20/expected-snippets-3e-dev.draft.tsv` (`work/design/gen_dev_expected.py`: 3c's and 3d's `43e835d5` with four EXPECT
  rows at their 3e values, `3a-10` `function|undefined`, `3a-21` `param|undefined`, `3a-38` `number`, `3a-41`
  `object|function`; the fk-arrow rows and `key-in-heritage` are DIAG rows already at node's values); the bundle; and
  `b1probes-86` with `--commit-id 3e` under the B1REF list the answers leave in force. CLEAN needs every DECISIVE and
  EXPECT row EQUAL, every B-1 probe MATCH or EQUAL, 0 exception lines, 0 build warnings; `devcmp-v13.py` against
  `c3d-dev1` shows exactly the predicted rows. Under the keep options the old file stands.
- **D2, D3** after a revision; not clean after the third is DEVSTOP_Q (numbered from NEXT_Q then).
- **The 23 drafts** run only under Q-155-109's answer.

## 8. B-1 probes

**None proposed** [S]. A probe runs as indirect eval code (a Script): R-3a-5's change reaches a probe only through a
top-level bare `arguments`, which none holds (`ff6-field-direct-arguments`, `ff6-key-object-method-in-field`: inside eval
strings, `SyntaxError`; `rs2-arrow-param-eval-arguments`: `typeof globalThis.arguments`) [scan + RECORDED]. Predicted:
85 probes at their 3d readings; `ff2-arrow-destructured` `undefined` -> `5` under Q-155-107 option 1 (MATCH against the
manifest under the changed list; an INFO line against the reference and 3d), unchanged otherwise;
`blockargs-arrow-non-simple-after` MATCH (`function|fn`) [RECORDED, `b1/c3d-g/d/probes-b1.txt` L76]. *Not taken:* twins
of 3e-02/3e-17/3e-22 (a new probe whose reference answer differs from node's DIFFs at the reference; 89a/94a).

## 9. Predictions per step

Against 3d under the **recommended answers** (Q-155-107 and Q-155-108 option 1, the v13 admission stage of section 10
done before step a); "keep" = Q-155-107 option 3 and Q-155-108 option 2. The e populations' terser rows keep the shapes
(compress False) [inference, high].

| Step | Against 3d | Against `$REF` (SUMMARY) | Why |
|---|---|---|---|
| **a** (P, K) | equal row for row | `stop=0 note=1374 rows=213926` (3d's) | P: no parser change. K compiles every accepted input (ARGM 1,019, ARGU 300, ARGS 31, ARGAT 18, EVB 464, EVP 223, EVBA 51, BFN 646, IFFN 374, SWFN 90, BFXL 87, BFXLL 1, BFXP 17, BFARG 3, PEV1 1; BFXA/BFNA 0 [scan: `out-corpus-summary.json` `b2c9df3a`, 50,398 parsed]); risks only a lowering crash (risks 3, 6) or accepted -> refused |
| **b** | equal row for row; **prepared hash unchanged** | `stop=0 note=700 rows=107196` | ForLoopPreparation unchanged (139a): L1097-1098 still copies the list the canonical dump hashes (`CanonicalDump.cs` L17-22; about 37 corpus loops [scan `scan-forbfn.js`]) |
| **c** | equal to 3d row for row | `stop=0 note=0 rows=7552` if the timing test passes its first taking | Issue971Tests (23), Issue912P3Char (8), Issue912ArgumentsShadowTests (9), Issue914 (5+16), DirectEvalClosureScopeTests (16), DirectEvalStrictnessAndHeritageTests (13), Issue912EvalHoistChar (10), Issue966InertEvalTests (39) [scan: test names; the tests reader]; their texts hold no moved class [scan: C# literal greps at o3d: no arrow-parameter block function, no top-level bare `typeof arguments`, no `extends eval`, `[eval(` in a class, `eval?.(`]; timing section 6 (fail-then-pass about 1/3, stops) |
| **d** | **7 snippet moves** (allowed, 7 allow rows) and **1 B-1 probe move** (INFO) | `stop=0 note=201 rows=111716` [inference: 189 - 1 (3b-17 now equal to `$REF`) + 6 newly admitted = 194 against `$REF`, + 7 allowed against 3d] | section 7.3; bundle V001-V030 at their 3d answers (node = 3d on all; `$REF` differs only on V010, V015, admitted) [oracle + RECORDED]; vectors `semantics/annex-b/ab1/0001-0013`, `semantics/arguments/ff3/0001-0009`, `semantics/scopes/ff5/0001-0008` as at 3d [RECORDED] |
| **e-eval-neg** | equal row for row | `stop=0 note=0 rows=694` | 344 parsed: EVDAP 192, EVP 180, ARGPN 64, ARGU 60, ARGV/ARGFN/ARGLX 30, ARGAT 10 (read `globalThis.arguments`, unchanged by R-3a-5), IEV 54 [scan `out-e-summary.json` `2957d741`]; DX2 19 (strict evals: the gate still refuses) |
| **e-annexb-neg** | equal row for row | `stop=0 note=0 rows=2102` (its 4 failing rows as at `$REF` and 3d) | 3.3: no arrow-parameter or later-lexical block function; BFXL 84 earlier lexicals, BFXP 16 non-arrow parameters, BFARG 1 (`block-decl-func-skip-arguments`, K14, unchanged) |
| **e-class-neg** | equal row for row | `stop=0 note=0 rows=5924` (its 33 failing rows as at 3d) | ARGS 12 (eval strings; the 8 indirect-eval tests read a Script `var arguments = 1`, found by the static lookup), ARGM 24, ARGA 8, EVB 4; DX3 0 |

**Under the keep options**: step d moves **only 3b-17** (to `$REF`: one allow row, no admit row; `note=189` = 188 + 1);
every other step as above. **Under Q-155-107 option 2** (Annex B rows corrected, R-3d-1 kept): step d moves 3b-17,
`s12-function-kinds`, `3a-38` (+ the Q-155-108 rows if taken); `ff2-arrow-destructured` unchanged. **Any other move, at
any step, stops** (131a; Q-155-7's pattern).

## 10. The allow file under 98a (against 3d)

`rb20/allow-prev-3e.draft.tsv` (generated from `work/design/allow-rows.tsv` by the designer's one-off python; comment
lines and **7 rows** in three groups): under Q-155-107 option 1 `d|snippet|s12-function-kinds` `9a59c784` -> `42ca4934`
and `d|snippet|3a-38-param-named-arguments` `770d06a5` -> `a4c247b0`; under Q-155-108 option 1 `3a-10` `73044121` ->
`459260f6`, `3a-21` `139f8e39` -> `8cecb1e0`, `3a-41` `62e6d259` -> `88af83a2`, `s12-offset-key` `5f5ba20a` -> `1a08351a`;
under every option `3b-17` `a7787e43` -> `f976bca2`. Each new answer is node's full output (7.3); full sums in the file.
**The B-1 probe needs no row** (`--b1probe-rule manifest`). A group whose option is not taken is dropped before filing;
the file is filed after the admission stage and the (xlv) key-form check, before step a.

**The v13 changes per answer** (drafted for a later v13 stage; nothing written into v13, `b1/inputs` or `b1probes`):

- **Every option**: an allow file with the 3b-17 row (`A3_ALLOW` set; 3d ran with it unset). No admit row for 3b-17
  (its new answer equals `$REF`'s: `ref_ok`, check-step-v13.py L873-882, L1009); 129a's admit row L2336 stays,
  unused.
- **Q-155-107 option 1**: one dated text naming the answer; admit rows `d d|snippet|s12-function-kinds
  exact:sha256:9a59c784... exact:sha256:42ca4934...` and `d d|snippet|3a-38-param-named-arguments exact:sha256:770d06a5...
  exact:sha256:a4c247b0...` (mk-admit-v13.py's form, admit L2336's shape); the B1REF list rows `ff2-arrow-destructured 1
  3d reference` and `ff2-arrow-destructured 3e * manifest`; the change to run-step's (stop 91), prestart's and
  devcheck's "written before commit 1" proof (a frozen rule's change, owner-reserved); a new B1_LIST_SHA256 and
  self-test cases; all **before 3e's D1**.
- **Q-155-108 option 1**: in the same dated text, admit rows for `3a-10` (`73044121` -> `459260f6`), `3a-21`
  (`139f8e39` -> `8cecb1e0`), `3a-41` (`62e6d259` -> `88af83a2`), `s12-offset-key` (`5f5ba20a` -> `1a08351a`).
- **Q-155-110** (either form, if the owner continues): the per-commit owner route (section 6).

## 11. The commit message (draft)

```text
SJL-15: read the arguments object and the Annex B aliases from the model (SJL-15.5 commit 3e)

The lowering reads the model's facts in place of its own scans and the parser bridge's
Annex B lists (rows FF3, FF5 and AB1):

- The arguments object: a function makes its binding at entry where the model says
  the object is needed and a direct eval or with can reach it, maps it where the model
  says it is mapped (the function's own strictness and parameter list), and keeps its
  parameters out of raw locals and itself out of tier-up only where the object is
  mapped or needed. A Script has no arguments object: a top-level reference resolves as
  any other name.
- Direct eval: the compiler's own scans for a direct eval call are deleted; a function
  whose code, nested arrows and classes included, holds a direct eval or a with of any
  strictness keeps its locals out of raw locals.
- Annex B: the var bindings a block function's evaluation sets are the model's aliases,
  per function and for the Script, so that a block function named like an arrow's
  parameter, or withheld by a later lexical declaration, makes none; an if clause is a
  function declaration where the model says so; a block function named arguments in a
  function with parameter expressions sets the body's var of that name.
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
option labels at most five words, recommended first. **Not drafted as questions** [S]: FF5's gate on
`DirectEvalOrWithWithin` (3.2, a session reading of FC1's cell); R-3e-3's placement (3.3); the Kind part's placements
(R-3e-5, R-3e-6); R-3a-4, R-3b-14 recorded open (R-3e-8); one commit (3.0); no new B-1 probe (8); the public-api row
for `MentionsArguments` (3.0). NEXT_Q after these: **Q-155-111**.

| Question | Header | Ask | Blocks |
|---|---|---|---|
| Q-155-107 | `Q-155-107` | now | 3e's candidate (mk-tree) and the v13 admission stage |
| Q-155-108 | `Q-155-108` | now | the same |
| Q-155-109 | `Q-155-109` | before the candidate stage | 3e's diag checks; nothing gated |
| Q-155-110 (on-stop form, recommended) | `Q-155-110` | only on a timing-only step-c stop | 3e's step d and after |
| Q-155-110 (up-front form, not recommended) | `Q-155-110` | before the first gated step, only if the session takes this form | 3e's first gated step |

### Q-155-107: the arrow corrections together (137a)

> Q-155-107 (SJL-15.5, commit 3e). Your answer 137a sent R-3d-1 to 3e, to ask once about the arrow corrections. 3e
> reads Annex B aliases from the model, which does not alias a block function named like an arrow's parameter: probe
> rows fk-arrow-simple, fk-arrow-non-simple, fk-async-arrow (s12-function-kinds) move undefined,undefined to
> 1,number and 3a-38 undefined to number (121a's EXPECT), node's answers. R-3d-1's one condition moves
> ff2-arrow-destructured undefined to 5 (node), which 105a reads against the reference. R-3c-7's eval copy-out moves
> no gated input. The snippet moves need admit and allow rows; the probe needs a dated text, a B1REF list change and a
> change to the 'written before commit 1' rule. How should 3e treat them?

1. **"Correct all at 3e (Recommended)"**: All four corrections; the v13 admission stage before 3e's development check (two admit rows, two allow rows, the list and rule change for the probe).
2. **"Correct Annex B, keep probe"**: The three Annex B rows and 3a-38 move (admit and allow rows); R-3d-1 is kept, ff2-arrow-destructured stays undefined under 105a; no rule change.
3. **"Keep all to commit 10"**: Arrow bodies keep the bridge's Annex B lists and the non-arrow screen until the bridge goes; no move, no v13 change.

**Notes:** every move is toward node and the edition; no step e or c input holds an arrow-parameter block function
[scan]. Option 3 leaves one `AnnexBFunctionNames` read for arrows (R-3a-6, R-3c-7 open). Seen: 137a, 105a, 121a; design-3e
3.4.

### Q-155-108: 3e's other answer changes (131a's "any unlisted answer change")

> Q-155-108 (SJL-15.5, commit 3e). Read by the model, 3e changes these answers, all toward node and the edition: 3b-17
> returns to the reference's function:2 (126a's admitted TypeError ends) and a later let withholds a function's alias
> (no gated input): both follow from the model's lists under any answer. Also: Script-level arguments (3a-10, 3a-21
> field 2 object to undefined, 122a's EXPECT), 3a-41 object|object to object|function, key-in-heritage ReferenceError
> to heritage (eval in a class heritage reads a local), and on no gated input a strict arrow's arguments mapping, an
> eval in a class key, a parenthesised if-clause function. Each moved row needs an admit and an allow row. How should
> they be listed?

1. **"List all (Recommended)"**: 3e takes FF3, FF5's scans and the alias reads whole; one dated text admits 3a-10, 3a-21, 3a-41 and s12-offset-key; allow rows for those and 3b-17.
2. **"List only the inevitable"**: Only 3b-17 and the later-let reads change; 3e keeps the Script object, the 3a-41 copy-out, the eval scans and the strictness mapping, recorded for a later commit you place.
3. **"Split 3e"**: Hold 3e; take the alias reads alone now (3b-17's move), the arguments and eval parts as a later commit (v13 ids and order change).

**Notes:** option 2 keeps FF5's two scans and FF3's mapping in the compiler (R-3e-1, -2, -4, -7). Option 3 changes
v13's commit order. Seen: 131a, 122a, 126a, 129a, 98a; design-3e 3.1-3.3, 9.

### Q-155-109: running 3e's 23 draft snippets

> Q-155-109 (SJL-15.5, commit 3e). 23 draft snippets exercise 3e's shapes: arrow-parameter and later-let aliases, Script
> arguments, mapped and unmapped objects, the eval scans (strict, optional, in a class key or heritage, in an arrow),
> eval-declared arguments, Script and if-clause functions. Node's answers are known; 3d's are inferred for all, recorded
> by analogy for few; 11 are predicted to move toward node, 12 not. Diag budget is 0 ((lxxxii)). How should they be
> run?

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
   switch cases, if clauses, `arguments`, earlier lexicals and earlier block functions.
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

## 14. Changes at review

Left for the fixer.
