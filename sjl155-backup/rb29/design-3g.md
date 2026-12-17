# SJL-15.5 B-1 redo, stage RB-29: the design of commit 3g, binding resolution for the two instruments and free names (a new text, written 2026-12-17)

## 0. What this text is [S]

- **Written on 2026-12-17** (stage RB-29, paper only; the stage log `b1/notes/RB-29-actions.log` starts
  2026-12-17T14:53:27Z) under the owner's answers 131a (the five-family split, "3g binding resolution for the two
  measurement tools, plus free names. Any unlisted answer change stops to you", commit order
  `1 1a 1b 1c 2 3a 3b 3c 3d 3e 3f 3g`), 132a with the session reading **(u)** (records L1122: field 5 of the correspondence
  table at `18345e2b` governs which rows commit 3 owes), 87a's standard (a fresh, reviewed paper design with predictions
  before any gated run), 90a with 136a and 147a for 3c and 3e only (ruling (lxxxviii): "3f and 3g still stop on a
  timing-only fail"), 98a (a per-commit allow file against the previous commit, here 3f), 105a, 118a (CI-1/CI-2), 142a
  and 146a (3e's leftovers and the arrow `var arguments` family at 3g's design), and 148a-155a for how 3f was made.
  **155a's reach-0 rule has lapsed** (ruling (xcviii), records L1179: "155a lapses with 3f ... 131a applies in full at
  3g"). It was written **after runs were seen** (3a to 3f's gated steps). Scope and budgets: ruling (xcviii): "RB-29 =
  commit 3g paper design at o3f, in RB-24 form ... scope per re-plan c1169db4 3.5 and the carried items in the RB-28
  gated verifier next_facts; recommended budgets compile <=6, dev <=3, diag 0, modules 0 (owner may grant diag); 3g
  pre-drafts its step-c on-stop question in Q-155-115 form under a new number".
- **Inputs** [RECORDED; each sum re-read by this stage]: the records `common-rules-1118-reconstructed.md` (`fdd69343`);
  `plan.md` (`8480fbb5`); the re-plan `rb13/replan-b1c2b-2026-12-15.md` (`c1169db4`; 3.5 L329-369, 5.1 L449-502, 5.3
  L514-528, 7 L552-633); the models `rb24/design-3f.md` (`f05dd7a5`, frozen) with addendum
  `rb26/design-3f-addendum-2026-12-17-c6.md` (`bfa7a81c`), `rb20/design-3e.md` (`dbd571f5`) with addendum
  `rb22/design-3e-addendum-2026-12-16-c1.md` (`74f7eac1`), `rb17/design-3d.md` (`bc7601af`), `rb2c/design-3b.md`
  (R-3b-4's text, L452, L457-474); how 3f was carried (`b1/c3f`, `b1/c3f-g`: label map `ec12c563`, the eight
  `check-step.txt` SUMMARY lines, `allow-prev.txt`; `b1/dev/c3f-dev1`; `b1/notes/RB-28-report-B.md` `07d830e0`); the three
  RB-29 readers (rows-and-model, code-sites-and-carried, tests-and-moves; one wrote scratch under
  `rb29/work/read-tests-and-moves`), each finding re-verified here before use, and one reader claim corrected (5.1, F4);
  Broiler.JS `18345e2b` (READ ONLY: `correspondence.tsv` `e989ee08`, L19 = RS1, L28 = FC1); code at **o3f** `f95342dc`
  (worktree `/home/user/js-sjl155`, HEAD = o3f, `git status --porcelain` 0 lines; `git show`/`git grep`/`git diff` with
  `GIT_OPTIONAL_LOCKS=0`; copies of the 15 files read are in `work/o3f-src/`); the library in-tree at
  `Broiler.ECMAScript/Broiler.ECMAScript.Frontend` (a ProjectReference at the same commit; no package pin; tree
  unchanged since `783e5759` [code: `git diff --stat 783e5759 f95342dc` over the Frontend prints nothing, re-read by
  the RB-29 fixer]); v13 read only (`spec-v13.md` `756543ae`, `scripts/lib-v13.sh`
  `b2ef6fe9` L291, L338-393, L420-485, `scripts/check-step-v13.py` L574-602, `scripts/admit-v13.tsv` `57368f73`);
  config-v13.sh not read.
- **Tags** as design-3f 0: `[code]` at o3f (`C/` = `Broiler.JS/Broiler.JavaScript.Compiler/`, `F/` = the Frontend,
  `T/` = `Broiler.JS/Broiler.JavaScript.Compiler.Tests/`, `X/` = `Broiler.JS/Broiler.JavaScript.Expressions/`);
  `[RECORDED]` a record with file:line; `[scan]` a count over recorded rows or inputs; `[oracle]` node v22.23.5
  (`/opt/node22/bin/node`; `work/design/forms-3g.js` `b79f34b4` -> `forms-3g-node.tsv` `8966f1f1`); `[spec]`;
  `[inference]`; `[open]`; `[LOST]`; `[S]` a session point with its alternative not taken.
- **Status.** The designer's draft, reviewed by four read-only lenses (model soundness, predictions, records,
  feasibility) and fixed by the RB-29 fixer (section 14), for a verifier. Nothing was built. **What ran** [RECORDED,
  `b1/notes/RB-29-actions.log` and the lenses' notes]: node v22.23.5 (`/opt/node22/bin/node`) twice in the design
  stage, the tests-and-moves reader's `fixtures-node.js` (cwd `rb29/work/read-tests-and-moves`; it printed no version,
  so v22.23.5 is an inference from the PATH node) and the designer's `forms-3g.js` (cwd `rb29/work/design`); `python3 -I
  -B` three times, the reader's `scan_e.py` (cwd `rb29/work/read-tests-and-moves`), the designer's literal line-reference
  edit of this file (cwd outside `rb29/work`, a DEPARTURE) and the designer's `qlen.py` (cwd `rb29/work/design`). The
  predictions lens re-ran node on `forms-3g.js` and `fixtures-node.js` and python3 on its `pop_scan.py` (cwd
  `rb29/work/review-predictions`); the records lens ran `scan_tx.py`/`scan_tx2.py` (cwd `rb29/work/review-records`); the
  fixer ran `qlen.py` again (14). Owner-reserved points are drafted in section 12 from **Q-155-124** (Q-155-124 to
  Q-155-128; Q-155-128 added by the fixer; Q-155-106 stays reserved; Q-155-115 was spent unused at 3f and is not reused);
  nothing is asked, admitted or decided. **No snippet and no B-1 probe is drafted** (7, 8). The allow
  draft `allow-prev-3g.draft.tsv` is header only (10). No model identifier and no e-mail address appears in this
  package; the message draft carries a placeholder for its trailers.

## 1. What binds commit 3g

**The rows** [RECORDED, `correspondence.tsv` at `18345e2b`, fields split by tab]:

- **RS1** (L19): (1) RS1 (2) `:50` (3) Static resolution (4) "Engine policy for storage; same for which declaration"
  (5) "3 (Resolve(Identifier/BindingIdentifier) replaces GetVariable/TryResolveBinding), 4-9 (storage stays the
  lowering's)" (6) "TOOL K; CS CaptureLayoutTests, CapturedNumericLocalTests, CapturedScopeCallbackTests" (7) "no move"
  (8) "-".
- **FC1** (L28): (1) FC1 (2) `:59` (3) Free names and captures (4) "No producer in Broiler.VM (an extraction from this
  engine)" (5) "3 (deferral and capture predictions read FreeNames/Captured), 10 (FreeNameScan an obsolete facade over the
  model, PR-155-8)" (6) "CS FreeNameScanTests, CaptureLayoutTests, CapturedScopeCallbackTests; the benchmark caller
  builds" (7) "no move" (8) "K6 (a FreeNameScanTests assertion that moves under a model facade; DISP:40 "each public
  member answering as today"): conditional Q-155-8".

**So** under reading (u) field 5 governs. 3g owes RS1's commit-3 cell's `TryResolveBinding` half (its `GetVariable`
half was taken at 3a/3b: re-plan L120, design-3b L59-60) and FC1's commit-3 cell ("deferral and capture predictions read
FreeNames/Captured"). RS1's "4-9 (storage stays the lowering's)" and field 4 ("Engine policy for storage; same for which
declaration") keep the **cell** with the lowering; FC1's "10" keeps `FreeNameScan` itself and K6 for commit 10. Field 7
expects **no move** for either row.

**The re-plan's scope** [RECORDED, re-plan 3.5 L331-336, R3 line figures re-read at o3f]: `RecordDeferrability`
(R3 L738-774, **o3f L761-797**) and `PredictCaptures` (R3 L795-860, **o3f L818-886**) read the model's answers in place of
`enclosing.TryResolveBinding` (R3 L752, L816; **o3f L775, L839**) and the model's `FreeNames`/`Captured` in place of
`FreeNameScan.Of` (R3 L740, L810; **o3f L763, L833**); the Dynamic exclusion (R3 L573; **o3f L594**) reads the model's
facts; `FreeNameScan` stays. All in `C/Declarations/FastCompiler.CreateFunction.cs` [code].

**Readings and rulings** [RECORDED]: (lxxiii)(2) CI-1/CI-2 (118a's narrow reading; "if no 3x commit reads the goal, an
owner question at 3g's design"); (lxxiii)(3) "R-3b-4's performance revision goes to 3g"; (lxxiii)(4) and (xcviii)
budgets; (lxxiii)(5) the step-c stop question pre-drafted; (lxxiii)(7) every 3x paper check rescans CI-11..CI-14;
(lxxiii)(9) the lost texts recorded lost at 3g's design, not applied; 74a (no Frontend change); 83a (a fix outside the
compiler folder is the owner's); 88a; 94a, 98a; 131a; 132a (u); 136a, 147a, (lxxxviii) (no step-c leniency at 3g); 139a
(the for-loop pass's copy to commit 10); 142a, 145a, 146a.

**The step inputs** [RECORDED, `b1/c3f-g/d/env.txt`]: B1_PROBES `b1probes-86`, B1_SNIPPETS `snippets-d-82`, `$REF`
`s155/ref` (MANIFEST `93158930`), admit `57368f73`, B1_LIST_SHA256 `a325089e`, `WORK_BASE_RULE=ref-783e5759`; **previous
gated commit 3f**, A3_PREV `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/c3f-g` (exact, no trailing
slash; label map `ec12c563`, identity, `c -> c`, so `c/rows.tsv` `94df923a` is 3f's step-c population); commit id 3g;
**3g's parent is o3f directly** (no docs hop; `DOCS_HOP_ONE_IDS="3c"`, lib L291). 3f's SUMMARY lines [RECORDED, the
last line of each `b1/c3f-g/<step>/check-step.txt`]: a `stop=0 note=1374 rows=213926`; b `stop=0 note=700 rows=107196`;
c `stop=0 note=0 rows=7552` (timing passed its first taking, 17.673 s); d `stop=0 note=200 rows=111716` (197 NOTE lines
against `$REF`, 3 against 3e: V039, V041, V042; INFO 97); e-eval-neg 694, e-annexb-neg 2102, e-class-neg 5924 rows, each
`stop=0 note=0`. Row hashes: a `f3242ad8`, b `11ca1730`, c `94df923a`, d `8537cb72`, e-eval-neg `5321421e`, e-annexb-neg
`b4c9c12e`, e-class-neg `da520194` [scan: sha256 at this stage].

**Findings that shape the design** [code + oracle]:

1. **The instruments run only behind two off-by-default switches.** `RecordDeferrability` is called only under
   `DeferrableFunctions.Counting` (CreateFunction L186-187); `PredictCaptures` and the Dynamic exclusion only under
   `ExpressionCompiler.DeferredCaptureLayout.Checking`, in the non-generator, non-async branch (L588-600). Both switches are
   static, default off (`C/DeferrableFunctions.cs` L86, L96, environment variable `BROILER_JS_DEFER_TREE_COUNT`;
   `X/DeferredCaptureLayout.cs`, `BROILER_JS_CAPTURE_LAYOUT_CHECK`). In the test projects only
   `T/DeferralPopulationTests.cs` (Count L48-51, CountingChangesNoAnswer L406-409) and `T/CaptureLayoutTests.cs` (Check
   L36-39, TheCheckerIsShownToCatchAMiss L239-240) switch them on; the benchmark `DeferPopulationMetrics.cs` L92-95 does
   too, and no step builds it [scan: `zcat c3f-g/{a,b,c,d}/build.log.gz | grep -c Engine.Benchmarks` = 0 each,
   re-read by the fixer]. The two test classes carry `[Collection(Phase3DiagnosticsCollection.Name)]`, defined with
   `DisableParallelization = true` (`T/Phase3CompilerSpecializationTests.cs` L10-11), so no other row compiles while a
   switch is on [code]; neither variable name appears in `b1/c3f-g`'s seven `env.txt` files or in `run-step-v13.sh`,
   `run-v13.sh`, `launch-v13.sh`, `wrap-v13.sh`, `lib-v13.sh`, `check-step-v13.py` or `devcheck-v13.py` (grep count 0
   each), and `dotnet_env` passes no `BROILER_*` name (lib-v13.sh L43-44) [scan + code]. So **RS1's half and FC1's cell
   reach no gated row but those tests' rows** (9).
2. **`TryResolveBinding` is a side-effect-free by-name walk of the compiler's own scope chain**
   (`C/Scope/FastFunctionScope.cs` L1033-1046: `variableScopeList.TryGetValue(name)` up `Parent`; no model input);
   `GetVariable` (L995-1015) is the same walk plus `RootScope.HasOuterFunctionCaptures = true`, a conjunct of the tiering
   gate (CreateFunction L645-649). Its answer is what the lowering has registered: declared names, the eval shadows, the
   host's argument names, the Script's Annex B aliases, and synthetic entries (`this`, the new.target name, temporaries
   with `:` in their names). `CountingChangesNoAnswer` (T L389-422) guards the side-effect freedom only weakly: it compares
   the program's answer, not the tiering decision [code].
3. **The model has the facts precomputed, and the compiler copies none of them yet.** `FreeNames(node)` and
   `Captured(node)` (`F/SemanticModel.cs` L821-913) are dictionary reads of lists built with the model, for a
   `ProgramNode`, `FunctionNode`, `StaticBlock` or initialised `FieldDefinition`; they throw only for a node that has no
   facts. `FreeNames` holds each free name once, in source order of its first reference, nested code included; `Captured`
   holds, in `FreeNames`' order, the `Declaration` of each free name whose binding is Static (directly or as a Dynamic
   answer's fallback), and the model states "Past the node's outermost scope every free reference of one name resolves to
   one binding, so a name gives one declaration" (L891-892). Global and Inherited names are free and not captured.
   `EnvironmentFacts.DirectEvalOrWithWithin` (L1468-1480) is transitive and strictness-blind; `(eval)(s)` counts,
   `eval?.(s)` and `debugger` do not. `EnvironmentFacts.FunctionNameReferenced` (L1482-1494) is true for a named function
   expression whose name a reference in its code **or nested code** resolves to. At o3f `DirectEvalOrWithWithin` is
   already copied into `FunctionParameterFacts` (C/Syntax/FastCompiler.ModelFacts.cs L256-261, mapped at L410-411) and read
   by CreateFunction at L147 (3e, FF5); `FreeNames`, `Captured` and `FunctionNameReferenced` are read nowhere in
   Broiler.JS [code: `git grep` at o3f, 0 hits]. The model is dropped when the constructor returns (reading (t)); a
   deferred body's compile reuses the compiler after that (C/FastCompiler.cs L125-126's comment), so **the copy must be
   made at map time and kept in the per-function facts map**.
4. **The lowering already routes by the model's kind, with storage kept** (3b): `TryGetStaticIdentifierVariable` and
   `TryGetStorageByKind` (C/Expressions/FastCompiler.VisitIdentifier.cs L184-223): `arguments` and a reference with no
   answer take the walk; a Dynamic answer with a `With` entry takes the walk; otherwise **Static and Inherited take the
   walk's binding; Global takes the run-time lookup unless `GlobalAnswerHasStorage` (a host's argument name or a Script's
   Annex B alias name)**. So at o3f the compiled body of a function captures no binding for a Global name the compiler
   holds no storage for. 3g's lookup rule mirrors this rule per free name (3.2).
5. **Where FreeNameScan and the model differ** [code; each confirmed at o3f in `work/o3f-src/FreeNameScan.cs`]: (a) a
   named function expression's own name used only in nested code: FNS sets `SelfNameReferenced` only for a reference in
   the function's own code (L340-356; a nested function's free `g` is dropped at propagation by `IsBound`, L240-244),
   the model's `FunctionNameReferenced` is true; (b) defaults and computed keys inside a `var` pattern: FNS's
   `VisitVariableDeclaration` (L385-400) walks only `declarator.Init` for `var`, and the Hoister (L517-578) walks no
   default, so `var {a = x} = o` gives FNS no `x`; (c) a reference before a `let` of the same function, and every class
   declaration name: FNS binds `let`/`const` at the visit point and has no class override (L143-511); (d) parameter
   order and `arguments` in an initialiser: FNS visits each initialiser right after binding its parameter (L199-207) and
   binds `arguments` after all parameters (L209-211); (e) block scoping: FNS pushes no scope for a `case` block
   (L502-510) and binds every block function declaration at the function scope (L366-368, Hoister L519-526 of L517-578); (f)
   `eval?.(s)`: the bridge builds an `AstCallExpression` with the identifier `eval` as callee and the optional flag
   (`Broiler.JS/Broiler.JavaScript.Parser/Bridge/BridgeTreeBuilder.Expressions.cs` L334-339), and FNS's
   `VisitCallExpression` (L470-476) tests the callee alone, so FNS says Dynamic where the model does not; (g) order:
   source order of the first reference (model) against the walk's first-mention order over the for-loop pass's output
   (FNS); (h) `this` (added at review): the bridge builds a `ThisExpression` as an `AstIdentifier` named `"this"`
   (BridgeTreeBuilder.Expressions.cs L21-22), FNS binds nothing named `this`, so every function or arrow using `this`
   has `this` free to FNS; the model names no `this` ("`this`, `super` and `new.target` are no names", F/SemanticModel.cs
   L850-851); (i) class elements (added at review): FNS overrides no class visit, and `AstReduce` visits a class's name and
   every member's key (Ast/AstVisitor.cs L317-324, L564-572), which the bridge builds as an `AstIdentifier` whether public
   or private (L198-199, L280-284), so a non-computed key and a class expression's inner name are FNS-free in the holder;
   (j) the for-loop pass's renamed head (added at review): a C-style `const`/`using` head with a test or update is renamed
   to a `:` temporary inside closures in the test or update (ForLoopPreparation.cs L879, L907-911; `let` keeps the source
   name), so FNS reads the temporary and the model the source name (3.6 A1). `new.target` is no FNS name (`AstMeta`, which
   `AstReduce` does not visit, AstVisitor.cs L420). `debugger` makes neither Dynamic (FNS's doc comment L42-45, L76-79
   says it does; the walker has no override). The program's answer is the same under both (node, 3.6); only the
   instruments' counts differ.
6. **"Resolve(BindingIdentifier)" is not the lookup 3g needs** [code + inference]. A free name is an
   `IdentifierReference`; its binding is a `Resolve(Identifier)` answer, aggregated per function by `FreeNames`/`Captured`.
   `Resolve(BindingIdentifier)` (SemanticModel L510-537) answers "which binding does this declaration's own identifier
   name" and would give a different binding than the captured one for a `var` with an initialiser in a `catch` (B.3.4),
   inside `with`, for a duplicate declaration, an Annex B alias, and could never name an `Arguments` declaration. No 3g
   site holds a `BindingIdentifier`. The design reads the row's "Resolve(Identifier/BindingIdentifier)" as the model's
   resolution answers for the function's free names (section 2; SESSION-RESPONSE decision 3).

## 2. The rows 3g implements, and what it leaves [S]

| Row | What 3g takes | Model members read (copied once per compile) | Lowering sites [code at o3f] | Expected |
|---|---|---|---|---|
| **RS1** (commit-3 cell, `TryResolveBinding` half) | Which free names a binding of this compile holds, decided by the model's resolution kinds (Static, Global, Inherited) as 3b decides for references; the binding itself (the cell, `OwnerFunction`, `Variable`) stays the lowering's by-name lookup, `TryResolveBinding`, called only where the model's kind says a binding is held | `Captured(fn)` (names only), the kinds of the model's answers (Inherited names, from 3b's walk) | `RecordDeferrability` L761-797 (L775), `PredictCaptures` L818-886 (L839) | no move (field 7); instrument counts listed (3.6, Q-155-125) |
| **FC1** (commit-3 cell) | The free names (`FreeNames`), the self-name (`FunctionNameReferenced`) and the Dynamic verdict (`DirectEvalOrWithWithin`) of the two instruments, in place of `FreeNameScan.Of` | `FreeNames(fn)`, `EnvironmentFacts.FunctionNameReferenced`, `EnvironmentFacts.DirectEvalOrWithWithin` (already copied) | L594 (exclusion), L763, L833 (scans), L875-883 (self cell) | no move (field 7); instrument counts listed |

**Left** [S]: RS1's "4-9" (storage: the cell stays the lowering's `VariableScope`, found by name); FC1's "10"
(`FreeNameScan` stays, unchanged, with no compile-path caller after 3g; its facade, PR-155-8, and **K6** are commit
10's); `FreeNameScanTests` unchanged (23 rows at b and c). **No declaration-to-cell map** is built (it would touch the
lowering's `CreateVariable` sites, 4-9's storage; *not taken*, SESSION-RESPONSE decision 2).

## 3. The change

### 3.0 Files (declared for the path guard; all inside the compiler folder) [S]

| # | File | Change |
|---|---|---|
| 1 | `C/Syntax/FastCompiler.ModelFacts.cs` | `FunctionParameterFacts` (L246-314) gains `FreeNames` (`string[]`), `FreeNameKinds` (`FreeNameKind[]`, a new `internal enum FreeNameKind : byte { Static, Global, Inherited }`) and `FunctionNameReferenced` (bool); `MapFunctionFacts` (L371-422) copies them in its one pass by a new `FreeNamesOf(model, node, inheritedNames)` (3.1); R-3b-4 (c): `string[] programAnnexBAliasNames` (L737) **stays as it is** (VisitProgram L287-301 walks it in source order); a new field `HashSet<StringSpan> programAnnexBAliasNameSet` beside it, read only by `IsScriptAnnexBAliasName` (L744-757), which gains a `StringSpan` form, the `AstIdentifier` form calling it (3.5) |
| 2 | `C/Syntax/FastCompiler.Resolutions.cs` | `ParseResolutions` (L101-136) gains `InheritedNames` (a `HashSet<string>`, ordinal), filled in `MapResolutions`'s reference callback (L161-165) for an answer whose kind, or whose Dynamic answer's fallback kind, is Inherited (3.1); R-3b-4 (a): `NameReferences` becomes a `Dictionary<int, NameReference>` built after the walk (L170, replacing `SortNameReferences` L202-215 by `MapNameReferences`), the field `nameReferences` (L21) its type, `NameReferenceOf` (L217-254) a `TryGetValue` with the name check kept (3.5) |
| 3 | `C/FastCompiler.cs` | beside L249 (the array's construction, unchanged): the alias set's construction from the same `resolutions.ScriptAnnexBAliasNames` (R-3b-4 (c)); the field comment at L99-105 names commit 3g's facts; no other line (the parse, L229-231, unchanged) |
| 4 | `C/Declarations/FastCompiler.CreateFunction.cs` | L186-187: `RecordDeferrability(facts, previousScope)`; L594: `facts.DirectEvalOrWithWithin`; L597-599: `PredictCaptures(functionDeclaration, facts, previousScope, cs)`; `RecordDeferrability` (L736-797) and `PredictCaptures` (L799-886) rewritten as instance methods over the copied facts and a new `TryResolveFreeName` (3.2-3.4); their doc comments reworded |

**Unchanged** [S]: `C/Declarations/FreeNameScan.cs` (FC1's "10"); `C/Scope/FastFunctionScope.cs` (`TryResolveBinding`
L1033-1046 is called as it is); `C/Expressions/FastCompiler.VisitIdentifier.cs` (its `IsScriptAnnexBAliasName` and
`NameReferenceOf` calls keep their signatures); `C/Statements/FastCompiler.VisitProgram.cs` (L285-301 keeps its ordered
`foreach` over the unchanged `string[] programAnnexBAliasNames`, so the Script's alias bindings are made in source order
as at o3f; added at review: the first draft changed the field's type and missed this reader);
`C/Declarations/FastCompiler.DeferredBody.cs` (its L40-43 comment still
true: FreeNameScan exists and would report such a body undeferrable; reworded with commit 10, R-3g-5);
`X/DeferredCaptureLayout.cs` and `C/DeferrableFunctions.cs` (no member changes); the tests (outside the folder, 83a;
`T/DeferralPopulationTests.cs` L391's comment naming `TryResolveBinding` stays true); the Frontend (74a); the bridge; the
runtime; projects; benchmarks.

**Public surface** [code]: none changes. `TryResolveBinding` is internal; `FunctionParameterFacts`, `FreeNameKind`,
`ParseResolutions` are internal; `FreeNameScan`, `DeferrableFunctions` and `DeferredCaptureLayout` are untouched
(`docs/evidence/sjl-0-001/api/Broiler.JavaScript.Compiler.txt` L77 lists `DeferrableFunctions`).

**Architecture tests** [code]: `scripts/performance/tests/test_phase3_architecture.py` L17-31 asserts CreateFunction's
text holds `DirectEvalOrWithWithin`, `VisitFunctionExpression`, `VisitWithStatement`, `VisitDebuggerStatement`,
`VisitVariableDeclarator`, `VisitObjectProperty`, `VisitCase`; `test_phase5_architecture.py` L28-46 `HasOuterFunctionCaptures`
and `EnableTiering`. Every token stands outside 3g's hunks (L146-147, L440-441, L645, L649, L1156-1365) and stays. No
gated step runs these tests [inference: they are python tests under `scripts/`, which no step lists].

**Size** [inference]: about +97 / -55 lines in 4 files (ModelFacts about +47/-8; Resolutions about +25/-20;
FastCompiler.cs about +3/-0; CreateFunction about +45/-40, mostly the two methods and their comments). No file deleted
(`deleted.txt` empty).

**Comments** [code + S]: new and reworded comments cite rows RS1 and FC1 and answers 131a/132a, never a residual label, a
step label, a `b1/` path or a `<file>.cs:<line>` (`greps-v13.sh` L20, as for 3e and 3f).

**One commit** [S]: RS1's half and FC1's cell share the copy and the lookup rule; R-3b-4 rides by ruling (lxxiii)(3).
*Not taken:* R-3b-4 as its own commit (needs an id outside `B1REF_COMMIT_ORDER`, a v13 change, re-plan 3.5 L349-350).

### 3.1 The model's answers in the compiler (files 1, 2) [code + S]

**Copied per function** in `MapFunctionFacts`'s one pass over `model.Functions` (L377-420), for each `FunctionNode` or
`StaticBlock` (the nodes the map already holds; `FreeNames`/`Captured` accept both, SemanticModel L863-867, L906-910):

```csharp
// Rows RS1 and FC1 (commit 3g; answers 131a and 132a): the function's free names, each with the kind of its binding,
// copied once; the two instruments read them in place of their own scan.
var (freeNames, freeNameKinds) = FreeNamesOf(model, facts.Node, resolutions.InheritedNames);
... new FunctionParameterFacts(..., model.NamedEvaluationName(facts.Node), model.NamedEvaluationKey(facts.Node) != null,
        freeNames, freeNameKinds, environment.FunctionNameReferenced);
```

```csharp
// Rows RS1 and FC1 (commit 3g): FreeNames in their order, each Static where Captured holds its declaration (one per
// name, in FreeNames' order), else Inherited where the model answers some reference of the name Inherited (eval code),
// else Global. Names only: no declaration of the library is kept. Never throws: the instruments must not change an answer.
private static (string[] Names, FreeNameKind[] Kinds) FreeNamesOf(Sem.SemanticModel model, Lib.SyntaxNode node, HashSet<string> inheritedNames)
{
    var names = model.FreeNames(node);
    if (names.Count == 0)
        return (Array.Empty<string>(), Array.Empty<FreeNameKind>());

    var captured = model.Captured(node);
    var copy = new string[names.Count];
    var kinds = new FreeNameKind[names.Count];
    var next = 0;
    for (var i = 0; i < copy.Length; i++)
    {
        copy[i] = names[i];
        if (next < captured.Count && string.Equals(captured[next].Name, names[i], StringComparison.Ordinal))
        {
            kinds[i] = FreeNameKind.Static;
            next++;
        }
        else
        {
            kinds[i] = inheritedNames.Contains(names[i]) ? FreeNameKind.Inherited : FreeNameKind.Global;
        }
    }

    // Outside the model's documented order (never expected): mark each captured name Static by search.
    for (; next < captured.Count; next++)
    {
        var index = Array.IndexOf(copy, captured[next].Name);
        if (index >= 0)
            kinds[index] = FreeNameKind.Static;
    }

    return (copy, kinds);
}
```

**The Inherited names** (file 2): in `MapResolutions`'s reference callback, beside `NameReferenceList.Add` (L164):
`if (resolution.Kind == Sem.ResolutionKind.Inherited || (resolution.Kind == Sem.ResolutionKind.Dynamic &&
resolution.Fallback?.Kind == Sem.ResolutionKind.Inherited)) resolutions.InheritedNames.Add(reference.Name);`. Only eval
code answers Inherited (SemanticModel L1123-1134; Global: L1117-1121), and in one compile every answer that is not Static (directly or as a
fallback) has the one kind the goal gives (Global for Script, Module and the dynamic function; Inherited for eval code)
[code]. So a free name outside `Captured` is Inherited exactly when some reference of that name is answered Inherited
[inference, from the two facts]. **No goal is read**: the kind is the model's answer, as 3b's `NameReferenceKind`
(Resolutions L174-200) [S; alternative not taken: read `isDirectEvalCompilation`, the compiler's own flag, which is set
also for compiles started while eval code runs (114a) whose answers are Global, so it would walk Global names there; or
read the program's `FunctionKind.EvalCode`, which is R-3d-4's reading question (5.2, Q-155-124)].

**Unconditional, and why** [S]: the copy is made on every compile, whatever the switches. *Not taken:* copying only when
`DeferrableFunctions.Counting` or `DeferredCaptureLayout.Checking` is on at construction. A deferred body's compile reuses
this compiler after the constructor returns (C/FastCompiler.cs L125-126), and a switch is a public static setter, so a
gated copy needs a "no copy" path at both read sites that the tests never take. The unconditional copy costs two
dictionary reads and, for a function with free names, two arrays per function (3.8). **Never throws** [S]: every other map
throws on a broken invariant ("one function must never read another's facts"); this copy feeds only instruments that must
not change an answer (finding 2), and a throw here would refuse every compile at step a. *Not taken:* throw on a captured
name outside `FreeNames`' order.

**Copied as values** (reading (i)): the name strings are the model's `string` instances copied into the compiler's
arrays; no `Declaration`, `Scope` or node is kept.

### 3.2 The lookup rule: `TryResolveFreeName` (file 4) [code + S]

```csharp
// Row RS1 (commit 3g; answers 131a and 132a): whether this compile holds a binding for a free name, by the model's kind,
// as the lowering routes a reference: a Static or Inherited answer's binding is held, a Global answer's only where the
// compiler keeps the name's storage (a host's argument name, a Script's Annex B alias), and `arguments` always takes the
// lookup, as the lowering's own walk does. The binding is the lowering's (storage stays the lowering's): the side-effect
// free lookup by name, never GetVariable, which would turn the tiering gate off for a function it only asks about.
private bool TryResolveFreeName(FastFunctionScope enclosing, string name, FreeNameKind kind, out FastFunctionScope.VariableScope binding)
{
    binding = null;
    if (enclosing == null)
        return false;

    if (kind == FreeNameKind.Global && name != "arguments" && !GlobalNameHasStorage(name))
        return false;

    return enclosing.TryResolveBinding(name, out binding);
}

private bool GlobalNameHasStorage(string name)
    => (hostArgumentNames != null && hostArgumentNames.Contains(name)) || IsScriptAnnexBAliasName(name);
```

**Mirror of 3b** (finding 4): Static and Inherited walk; Global walks only under `GlobalAnswerHasStorage`'s two tests, by
name; `arguments` walks (3b: `identifier.Name.Equals("arguments")` takes the walk, VisitIdentifier L186). The one 3b
branch not mirrored per reference is "a Dynamic answer with a `With` entry takes the walk": a function that holds a
`with` is Dynamic (excluded); a function inside a `with` has a free name's fallback in `Captured` when Static, and a
Global fallback has no binding the compiler registers but host and alias names [inference: no lowering site registers a
name the model answers Global but those two (3b's design 3.5)], so the walk would find nothing more.

**Equal to o3f** [inference] wherever FreeNameScan's names equal the model's and no name answered Global without
storage has a registered binding: then o3f's `TryResolveBinding(name)` and 3g's call the same lookup with the same
argument from the same scope. **Different from o3f**: (i) the names (finding 5, 3.6); (ii) a Global name without storage
that the lowering has registered: one candidate shape [open; added at review]: a compile under the eval flag whose
goal is not Eval (C/FastCompiler.cs L227-231, `evalContext` null: 114a's family), where VisitBlock's eval-root hoist
(`isDirectEvalCompilation && scope.Function == null && !IsStrictMode`, `GetOrCreateDirectEvalRootVariable`, VisitProgram
L439-477) registers a sloppy top-level block function's name, which the model answers Global as a Script alias while
`IsScriptAnnexBAliasName` answers false under the flag (ModelFacts L746): o3f's by-name walk finds the root variable,
3g does not walk (this mirrors 3b's lowering, which already takes the run-time route there) [inference]; reach 0 (no
gated row runs the instruments, and no gated input makes such a compile with a switch on).

### 3.3 `RecordDeferrability` (file 4) [code]

```csharp
private void RecordDeferrability(FunctionParameterFacts facts, FastFunctionScope enclosing)
{
    var names = facts.FreeNames;
    if (facts.DirectEvalOrWithWithin)
    {
        CompilerSpecializationDiagnostics.RecordDeferralDecision(DeferralRefusal.Dynamic, names.Length, 0, 0, 0);
        return;
    }

    var bound = 0; var functionOwned = 0; var cellBacked = 0;
    for (var i = 0; i < names.Length; i++)
    {
        if (!TryResolveFreeName(enclosing, names[i], facts.FreeNameKinds[i], out var binding))
            continue;
        bound++;
        if (binding.OwnerFunction != null) functionOwned++;
        if (binding.Variable != null) cellBacked++;
    }

    CompilerSpecializationDiagnostics.RecordDeferralDecision(
        cellBacked == 0 ? DeferralRefusal.CaptureFree : DeferralRefusal.CapturesEnclosingBinding,
        names.Length, bound, functionOwned, cellBacked);
}
```

The call (L186-187) passes `facts` (L94) and `previousScope` (L98) as today. The counts' meaning is unchanged
(`functionOwned` and `cellBacked` read the lowering's binding, as today); `scan.Free.Count` becomes `names.Length`.

### 3.4 `PredictCaptures` and the Dynamic exclusion (file 4) [code]

- **L594**: `if (facts.DirectEvalOrWithWithin) ExpressionCompiler.DeferredCaptureLayout.Undeferrable(lambda); else ...
  Predict(lambda, PredictCaptures(functionDeclaration, facts, previousScope, cs))`. The same fact 3e's scalar-replacement
  plan reads at L147. `PredictCaptures` becomes an instance method `PredictCaptures(AstFunctionExpression function,
  FunctionParameterFacts facts, FastFunctionScope enclosing, FastFunctionScope own)` (the function for its `Id`, 3.4's
  self cell).
- **PredictCaptures**: the loop over `facts.FreeNames` in order, `TryResolveFreeName` in place of `TryResolveBinding`;
  a name with no binding calls `NoteUnresolved(name)` as today (a Global name without storage included, as today it
  fails the lookup); the cell is `binding.Variable ?? binding.EvalCaptureExpression as BParameterExpression`, else
  `NoteNoCell(name)`, as today; the early `scan.Dynamic` return becomes `facts.DirectEvalOrWithWithin` (unreachable from
  L594's else branch, kept for the method's own contract). **The self cell** (L875-883): `facts.FunctionNameReferenced`
  in place of `scan.SelfNameReferenced`; the rest (`function.Id != null`, `own.TryGetOwnVariable`, the cell) unchanged.
  `FunctionNameReferenced` is false for a function declaration and for an arrow, as `SelfNameReferenced` is (FNS gives a
  self scope only to a named non-statement function, L180-185).

### 3.5 R-3b-4's performance revision (carry-forward 38; ruling (lxxiii)(3)) [code + S]

R-3b-4 [RECORDED, design-3b L452, L469-473; re-plan L345-350]: "an offset dictionary for 3b's map, the skip of
`TryResolveEvalShadow` without a SloppyDirectEval entry, and the alias-name hash set". At o3f:

- **(a) The offset map** [code]: `nameReferences` is a `NameReference[]` sorted once (`SortNameReferences`, Resolutions
  L204-215, which throws on two answers at one offset) and searched by binary search (`NameReferenceOf` L223-254; a hit
  whose name differs reads "no answer"). Callers: VisitIdentifier L80, L186 (every non-`arguments` reference, through
  `TryGetStaticIdentifierVariable`), L288, L369; VisitCallExpression L112. **3g**: `MapNameReferences` builds a
  `Dictionary<int, NameReference>(list.Count)` from the same list after `CheckBlockFunctionEntries` (so the order of
  checks and the exception are unchanged), `TryAdd` failing with the same `InvalidOperationException` message;
  `NameReferenceOf` reads `TryGetValue(offset)` and keeps the ordinal name check, written
  `identifier.Name.Equals(candidate.Name)` (`StringSpan.Equals(string)`, ordinal, `X/Misc/StringSpan.cs` L245-254), which
  also avoids the substring `identifier.Name.Value` may allocate (L51-62). The map stays separate from the binding facts
  (the reason in Resolutions L11-14: a reference and a binding can share an offset). **Cost**: build O(r) against
  O(r log r); lookup O(1) against O(log r); memory about r x (24-byte entry + 12 bytes of dictionary overhead) against
  r x 24 [inference].
- **(b) The skip** [code]: already present. `TryResolveEvalShadow` returns before any walk when there is no boundary
  (L37-38), for `arguments` (L41-42) and when 3a's dictionary has no SloppyDirectEval entry for the reference
  (`!TryGetReferenceFacts(...) || !facts.HasSloppyDirectEvalEntry`, L44-45); design-3b L473-474 already attributes this
  gate to 3a. **3g takes it as a statement**: no code change. *Not taken:* hoisting the test into the four callers
  (VisitIdentifier L453, VisitAssignmentExpression L213, L771, VisitCallExpression L604), which saves a call, not a walk.
- **(c) The alias set** [code]: `IsScriptAnnexBAliasName` (ModelFacts L744-757) scans `string[] programAnnexBAliasNames`
  linearly per Global answer that reaches `GlobalAnswerHasStorage`: O(g x a). The array has a second reader,
  VisitProgram L285-301, which makes each alias's global binding by `foreach` over it **in source order** (its comment
  L285-286; `new StringSpan(annexBName)` takes a `string`) [code: `git grep programAnnexBAliasNames` at o3f, three
  files]. **3g**: the array and VisitProgram's loop stay unchanged; a separate field `HashSet<StringSpan>
  programAnnexBAliasNameSet` is built once beside L249 from the same `resolutions.ScriptAnnexBAliasNames` (StringSpan's
  ordinal equality and content hash, StringSpan.cs L206, L234-240, L275), read only by `IsScriptAnnexBAliasName(in
  StringSpan name)` with the `isDirectEvalCompilation` guard first and unchanged (the null test reads the set); the
  `AstIdentifier` form calls it with `identifier.Name`; 3.2's `GlobalNameHasStorage` calls it with the string (implicit
  conversion, L196). O(1) per answer, O(a) to build. *Not taken* [S]: declaring VisitProgram.cs as a fifth file and
  iterating the set there (a set's order is not source order and it merges duplicates: a code-generation change on every
  sloppy Script with a block function); or the first draft's change of the array's type, which would not build
  (`new StringSpan(StringSpan)` has no constructor) and would touch an undeclared file.

**Equal by construction** [inference]: (a) gives the same answer for every offset (one entry per offset, the same name
check); (c) the same membership for `IsScriptAnnexBAliasName`, and VisitProgram's ordered reader is untouched (the same
array, the same order). **Reach**: every reference of every compile passes (a) (VisitIdentifier L186), so a
fault would show broadly at steps a-d (re-plan 3.5 "Risks"); the development check D1 is its first evidence (7.2).
**No gain shows at step c** (6). *Alternative not taken* [S]: record R-3b-4 only (no code), against ruling (lxxiii)(3);
offered as SESSION-RESPONSE decision 6's alternative.

### 3.6 Every instrument count 3g changes (131a's list; no program answer changes) [code + oracle]

The program's answer at each form is node's and is the same at o3f and 3g by construction: the instruments only record
(`RecordDeferralDecision`, `Predict`/`Undeferrable`/`Note*`), and neither switch changes code generation
(`CountingChangesNoAnswer`'s claim; finding 2). The counts move as follows [code for the FNS and model columns; the
effect column is **predicted, not run** [inference]: no run covers the instruments on these forms (diag budget 0; the
29 fixture rows hold none of them but I11), and the node oracle checks only the program answers]:

| Line | Form (`work/design/forms-3g.js`; I11, I12, A1 added at review, not in that file) | node | FNS at o3f | model at 3g | Predicted instrument effect at 3g [inference] | Toward |
|---|---|---|---|---|---|---|
| I1 | `var f = function g(){ return () => g; }` | `"function"` | g: SelfNameReferenced false | FunctionNameReferenced true | g's prediction gains its self cell: a Missed site at o3f becomes Exact [inference] | the model |
| I2 | `var {a = x} = o; var [b = y] = []; var {[k]: v} = o` in `inner` | `"33"` | inner free {} | inner free [x, y, k], captured | inner moves CaptureFree -> CapturesEnclosingBinding; the capture prediction gains x, y, k (Missed at o3f) | the model |
| I3 | `var x = 0; function P(){ var h = function(){ return x; }; let x = 1; return h(); }` | `1` | P free [x] (script x, cell-backed) | P free [] | P moves CapturesEnclosingBinding -> CaptureFree; free and bound counts drop by 1 | the model |
| I4 | `var C = 0; function P(){ class C {} return () => typeof C; }` | `"function"` | P free [C] | P free [] | as I3 (P); the arrow equal (C resolves to P's class binding in both) | the model |
| I5 | `var b = 0; function f(a = b, b){}` | `"ReferenceError"` | f free [b] | f free [] (b is f's parameter) | f CapturesEnclosingBinding -> CaptureFree | the model |
| I5' | `function f(a = arguments){}` in `o` | `"object"` | f free [arguments] | f free [] | f's free count drops by 1; bound drops where o's `arguments` binding was found | the model |
| I6 | block functions with no Annex B var binding (strict code, or the hoist skipped by an enclosing `let` of the name): `"use strict"; function f(){ { function g(){} } return typeof g; }`; sloppy `function f(){ { let g; { function g(){} } } return typeof g; }` (wording widened at review) | `"undefined"` (the strict form) | g bound in f (FNS L366-368, Hoister L519-526 bind every block function at the function scope) | g free (Global) | f's free count rises by 1; no binding (Global, no storage) | the model |
| I7 | `switch (0) { case 0: let y = 1; } return () => typeof y;` | `"undefined"` | y bound in f | y free (Global) in the arrow and f | free counts rise by 1 each; no binding | the model |
| I8 | `return eval?.("q")` | `"outer"` | Dynamic | not Dynamic | the site leaves the Dynamic count and is classified; its prediction is made (indirect eval reaches only globals) | the model |
| I9 | `debugger` | `1` | not Dynamic | not Dynamic | none | equal |
| I10 | a direct eval in a nested function | `1` | Dynamic (both levels) | Dynamic (transitive) | none | equal |
| I11 | `this` (finding 5 (h)): `function f(){ this.v = 1; }`; `function o(){ return () => this; }` | - | `this` free in every function or arrow using it (and in each enclosing function up to the nearest binder, none), bound to the nearest registered `this` variable (every non-arrow scope and the program root register one, FastFunctionScope L596-599; a cell) | no `this` | (a) a non-arrow function using `this` (its own `this`, or through a nested arrow): free, bound and cell-backed drop by 1, often CapturesEnclosingBinding -> CaptureFree, and the capture check's predicted enclosing `this` cell, an **Over** at o3f (the actual `this` capture is synthetic and skipped, the predicted one is counted, DeferredCaptureLayout L283-289, L408), goes: Over -> Exact; (b) an **arrow** using `this`: it does capture the enclosing `this` binding, so the deferral count loses a real capture and may claim CaptureFree (**away** from RecordDeferrability's lower-bound contract, CreateFunction L752-758); the capture check still moves Over -> Exact (the capture is synthetic) | (a) the model; (b) **away** for the deferral count |
| I12 | class expression inner names and class element keys (finding 5 (i)): `function outer(){ var get = 1; return function P(){ class C { get(){} } }; }`; `var A = class D {}` | - | `get` (any non-computed key, public or `#private`, `constructor`) and `D` free in the holder | not names | P: free count drops; `get` no longer finds outer's cell: CapturesEnclosingBinding -> CaptureFree; I4 covers class declaration names | the model |
| A1 | a C-style `const`/`using`/`await using` head with a closure in its test or update (finding 5 (j)): `for (const x = 0; (f = () => x, false); ) {}` | - | the closure's free name is the `:` temporary, found as the carrier the closure really captures: Exact | `x` (Static, the head declaration); `TryResolveBinding("x")` from a scope where the rename left only the temporary finds nothing or an outer `x` | the capture check **Exact -> Missed** (`NoteUnresolved`, or a wrong cell); the deferral count may claim CaptureFree for a closure that captures the carrier (**away** from both instruments' safe side) [inference]; *not taken* [S]: a `TryResolveFreeName` fallback to the temporary, which needs a source-name-to-temporary map the for-loop record does not hold (ForLoopPreparation is commit 10's, 139a) | **away** |
| O1 | any function whose free names' source order differs from FNS's walk order (for-loop rewrites) | - | walk order | source order | the order counters only (`OrderMismatched`, `OrderSetDiffers`; read only by the benchmark) | - |
| E1 | eval code's functions: a name the eval does not declare, a sloppy eval `var` | - | looked up | Inherited: looked up | none at the lookup; names as above | equal |

**Gated reach: 0** for every line but one fixture [scan + code]: the only gated runs with a switch on are the 29
fixture rows (9), whose sources hold none of I1-I8, I12, A1 and O1 (traced in 9.1 and 9.2; no class, label, optional
eval or `const`/`using` loop head in the 29 fixture sources [scan: grep of `T/DeferralPopulationTests.cs` and
`T/CaptureLayoutTests.cs` at o3f by the fixer: 0 `for (const`/`using` heads, 0 class, 0 `eval?.`; `this` only in
CaptureLayoutTests L273-275]); **one fixture holds I11 (a)**:
`SyntheticBindingsAreExcludedRatherThanCountedAsMisses` (Outer uses `this`; 9.2), whose asserted values (Missed 0,
Synthetic >= 0) are unaffected. The step-d inputs that hold I8's shape (`s12-offset-key`, `de3-optional-eval-is-indirect`)
run with the switches off [scan, the tests-and-moves reader's]. **Not all are corrections** (added at review): I11 (b)
and A1 move an instrument **away** from its safe side (a missed capture, a CaptureFree claim over a real capture); they
are listed, not fixed, because a fix needs a fact the model does not give (`this` is no name; the temporary is the
for-loop pass's) or FreeNameScan on the compile path, and are recorded as **R-3g-7** (5.2). **Under 131a** these are
instrument changes, not program answers; whether 131a's "answer change" covers an instrument's count, in either
direction, is the owner's reading, so they are listed in Q-155-125 (recommended: list them, no stop) [S].

### 3.7 The sites 3g leaves [code + S]

- `FreeNameScan` (FC1's "10"): unchanged. After 3g its callers are the benchmark (`CompilePhaseMetrics.cs` L360,
  `FreeNameScan.ForProgram`) and `FreeNameScanTests`; no compile-path caller [code: `git grep FreeNameScan` at o3f,
  non-test, non-doc: CreateFunction L594, L763, L833 and the benchmark]. Its L210 Kind read (`!function.IsArrowFunction`,
  R-3e-5) leaves the compile path with it (5.1).
- The lowering's storage (RS1's "4-9"): no `CreateVariable`, `GetVariable` or `VariableScope` change.
- `DeferredBody.cs` L40-43's comment (R-3g-5); the tests' comments (outside the folder).

### 3.8 Per-compile cost [inference]

Per function in `MapFunctionFacts`: `FreeNames` and `Captured` (each one `ContainsKey` and one `TryGetValue` on the
model's dictionaries), `FunctionNameReferenced` (a property of the `environment` already fetched), and for a function
with f free names two arrays of f and an O(f) merge; per reference in `MapResolutions`: one kind test, and a hash insert
only for an Inherited answer (eval code). Per Global answer: an O(1) set read in place of the O(a) scan. Per reference
lookup: O(1) in place of O(log r). At the two instrument sites: the same lookups as o3f on the same names, minus the
`FreeNameScan.Of` re-walk (which re-walked nested functions once per level). **Linear in every term**; no per-site scan
of the model. **At most a constant factor of work the model already does** (wording corrected at review; the first draft
said "linear in every term"): the copy's cost is the size of the model's own `FreeNames` lists, whose total can grow with
nesting depth (a name free in a deep function is free in each enclosing one), as the model's lists already do. In the
timing fixture (6) r = 0, a = 0, f = 0 per function: two dictionary reads per function are the whole addition.

## 4. Rulings carried

| Item | Records | 3g |
|---|---|---|
| (lxxiii)(2) CI-1/CI-2 | 118a's narrow reading; an owner question at 3g's design if no 3x commit reads the goal | 3g reads no goal (5.4); **Q-155-124** drafted, ask now |
| (lxxiii)(3) R-3b-4 at 3g | | taken: (a) and (c) in code, (b) a statement (3.5) |
| (lxxiii)(4), (xcviii) budgets | compile <=6, development <=3, diag 0, modules 0 | stated for 3g's candidate stage; a diag run needs Q-155-126 |
| (lxxiii)(5) step c | pre-draft the 35c/73a stop | **Q-155-127** (section 6) |
| (lxxiii)(7) scan shapes | rescanned (5.5) | |
| (lxxiii)(9) lost texts | recorded lost at 3g's design, not applied | S-3b-1, R-3b-11, R-3b-2 and 17's revised texts (5.1) |
| 90a, 136a, 147a, (lxxxviii) | no step-c leniency at 3g | section 6; no stepc_owner row for 3g |
| 94a, 98a | | sections 7-10: no predicted move; allow file empty (10) |
| 131a | any unlisted answer change stops | **Q-155-125** lists the instrument changes |
| 132a (u) | field 5 governs | RS1's half and FC1's commit-3 cell only |
| 139a | the for-loop pass's copy to commit 10 | ForLoopPreparation unchanged |
| 142a, 145a, 146a | 3e's leftovers at 3g's design | 145a's 3e-09 on R4's non-node list (5.1); 142a's and 146a's items (R-3e-8's R-3a-4 (i)/(ii), R-3b-14, CI-14's limit; R-3e-9 with the arrow `var arguments` family): **owner question Q-155-128** (added at review: sending them past the last 3x commit is a reading of 142a/146a, the owner's) |
| 155a | lapsed with 3f | 131a in full |
| 83a, 74a | | nothing outside the folder; no Frontend change |
| (lxxxix)(5) | M-1's lib refusal to the next v13 change | not at 3g |

## 5. Residuals and records

### 5.1 Every carried-in item, placed [RECORDED + code]

| Item (authority) | Placement at 3g | How / why |
|---|---|---|
| **Carry-forward 33** (design-3b L56-60, L103; correction E) | **taken** | it is RS1's `TryResolveBinding` half itself: 3.2-3.4 |
| **Carry-forward 38 / R-3b-4** ((lxxiii)(3); design-3b L452, L469-473) | **taken**: (a), (c) in code; (b) a statement | 3.5. The re-plan's rationale ("3g extends the same offset map to binding identifiers", L347-348) does not hold at o3f: 3g reads no per-`BindingIdentifier` answer (finding 6); the placement stands on the ruling. The alias set serves 3.2's `GlobalNameHasStorage` [code] |
| **S-3b-1, R-3b-11, R-3b-2, and 17's revised texts** (88a; (lxxiii)(9), records L1118; carry-forward 38, records L829, L896) | **not applicable: lost** [LOST] | their texts are lost (design-3b L103-104, L453; 17's revised texts were `design-3b-rev.md` `bcd71132`, re-plan L73); recorded lost here, not applied (88a); closed as lost at B-1c2b's close. 17's revised texts added at review |
| **Item B** (reading (viii); re-plan L345-346) | **discharged at 3g's close** by the statement below | applied in section 9 (the e populations read and predicted) |
| **CI-1/CI-2** (118a; (lxxiii)(2); re-plan 7 point 4) | **owner question Q-155-124, ask now** | 5.4 |
| **The DeferralPopulationTests coverage gap** (re-plan 3.5 L357-363; 7 point 10) | **named and predicted** | the tests that switch the instruments on: `T/DeferralPopulationTests.cs` (18 rows, step c only: **step b does not run it**; it is not in `closure-suites.txt`'s 19 classes) and `T/CaptureLayoutTests.cs` (11 rows, steps b and c); predictions 9.1; a run before the gated steps is Q-155-126 (diag budget 0) |
| **R-3e-8: R-3a-4 (i)/(ii), R-3b-14, CI-14's coverage limit** (142a: "go to 3g's design, which drafts any new snippet or listed move as its own question") | **no code at 3g, reach 0; where they go after 3g is owner question Q-155-128** (changed at review from "recorded for R4": 3g is the last 3x commit and R4 has no code, so sending them there is a reading of 142a) | mechanisms unchanged since o3e [code: `git diff --stat 9c7a5dda f95342dc` over Resolutions, VisitIdentifier, VisitBlock, VisitCallExpression, VisitProgram, VisitUnaryExpression, CreateFunction, CreateClass, FreeNameScan, FastFunctionScope prints nothing]: (i) a `With` entry between 3a's entries: the with lookup only under `InnermostIsWith` (VisitIdentifier L323-326; VisitAssignmentExpression L205-208), the chain `ArgumentsChain` Resolutions L632-696; (ii) a holder whose parameters hold a direct eval: `CreateHolderArguments` L707-719 (start choice L710); CI-14: `ArgumentsChain` stops Partial at an own eval shadow (L645-648, L682), `CheckHolderChain` (L561-594) compares only Complete chains (L592); R-3b-14 a run-time declaration under a `with`, no model fact. 3g touches none; any change would put the nine CI14 snippets in reach (5.5). No new snippet and no listed move at 3g; their later home is Q-155-128 |
| **R-3e-9 and the arrow `var arguments` family** (142a, 146a; addendum c1 B.4) | **no code at 3g, reach 0; owner question Q-155-128** (its option 2 takes the fix at 3g) | site unchanged (`C/Statements/FastCompiler.VisitBlock.cs` L108-137: the branch tests `scope.RootScope.Function` is a non-arrow, and an arrow's RootScope is its enclosing function's). A fix could read `FunctionFactsOf(arrow).IsArrow` and `DeclaresVarArguments` (ModelFacts L295-305); it would be a toward move with no gated evidence (S1, F2 away-to-away, node TypeError), a listed move under 131a. Not taken by the session; it is Q-155-128's option 2 |
| **3e-09-param-eval-vs-body** (145a; addendum c1 A.4) | **stays on R4's non-node list beside 3d-06** | `1,2|number,3` at 3d-3f, node `1,2|undefined,3`; mechanism CreateFunction L352-363 (the CI-13 boundary) and TryResolveEvalShadow (VisitIdentifier L33-121), both unchanged and untouched by 3g |
| **R-3e-5** (FreeNameScan L210 with FC1; EvalArgumentsWriteScan's arrow tests; CreateClass's `createClass`/`forceStrictMode`) | (1) **its compile-path callers removed at 3g**; the L210 Kind read itself stays in the assembly (benchmark and tests still call FreeNameScan) and goes with FreeNameScan's facade at commit 10 (FC1's "10"; wording corrected at review); (2) **with R-3d-4's eval-code group under Q-155-124** (design-3e L568 placed it with the eval cell's tests, R-3d-4; corrected at review); (3) **recorded for R4, no code** | (2) EvalArgumentsWriteScan is at `C/FastCompiler.cs` L1047-1200 at o3f (design-3e's L1098 was o3d's); its arrow tests are VisitFunctionExpression L1117-1123, a static `AstReduce` run once per eval compile (L264); reading the model's `IsArrow` needs the facts map passed in, equal by construction; placed with R-3d-4 (eval-code tests). (3) CreateClass.cs unchanged since o3e; `className` L696; an explicit constructor goes through `CreateFunction(..., true /*createClass*/, className, ..., true /*forceStrictMode*/, ...)` L706; the **default-constructor trace**: with no constructor, a synthetic lambda is built only when member initialisers or private instance elements exist (L711-738: its own `FastFunctionScope`, `JSFunctionBuilder.New` with `className`, L734-735, no `CreateFunction`, so neither parameter applies), else `JSClassBuilder.New` (L748) supplies the runtime default; methods, fields and static blocks pass `forceStrictMode: true` (L610-676, L789). The parameters also gate deferral retention (CreateFunction L62-75) and tiering (L639-647). A model read could replace them only equal by construction (FunctionKind ClassConstructor/DerivedConstructor, IsStrict). Reach: DeferredBodyReentryTests, DeferredCompilationTests (step c) and e-class-neg; **not taken** [S]: no row of 3g's asks for it; [open] whether the synthetic default constructor is strict (no `EnableStrictMode` at L711-738) |
| **R-3e-6** (R-3c-7's first site) | **with R-3d-4's eval-code group under Q-155-124** (design-3e L569: "with R-3d-4 at 3g"; corrected at review from "recorded for R4"), no code at 3g | at o3f `C/FastCompiler.cs` L744-756 (`VisitRuntimeFunctionDeclaration`; the brief's L733-736 is o3d's figure); its Kind read was taken at 3e (`IsArrowOf`); reachable only under the eval flag (every caller passes `implicitBlockScoped: true`, VisitIfStatement L22, L27, L42, L49; L724-725 divert non-eval compiles); gated reach 0 (AFNX 0 at 3e) |
| **R-3d-4** (eval-kind tests, eval code's Annex B) and **R-3a-3's 3a-50** | **not taken; with Q-155-124**, as one eval-code group with R-3e-6 and R-3e-5 (2) (named in Q-155-124's text) | the eight `isDirectEvalCompilation && <scope>.Function == null` tests at o3f: VisitProgram L160, L311; VisitBlock L139-140; VisitSwitchStatement L62-63; VisitVariableDeclaration L43; `C/FastCompiler.cs` L772; VisitIdentifier L357 (3a-50's eval form); Resolutions L654 (ArgumentsChain's program-root guard, now `... && !isDirectEvalCompilation && hostArgumentNames != null`) [code: `git grep` at o3f, six single-line hits plus two split]. Their model form is the program's `FunctionKind.EvalCode`; design-3d 3.3 (L444-470) records that reading it "may be" reading the goal. That reading is owner-reserved (5.4); L654 is a CI-12/CI-14 mechanism, putting the nine CI14 snippets in reach. Placed at commit 10 or R4 by Q-155-124's answer |
| **SI-4's carried nits** (addendum c6 G, its labels) and **the VA L248 width nit** (ruling (xciv); RB-28 next_facts) | **recorded for R4, no code** | SI-4 (2) `AssignIdentifier`'s logical path compiles the right side twice: VisitAssignmentExpression L594-597 defines `NamedRight()`, called at L610 (with branch) and L619 (dynamic branch) [code at o3f; predates 3f: o3e L568, L577]. Interplay with 3g: a function on that right side passes CreateFunctionCore twice, so RecordDeferrability counts it twice (an instrument over-count, no fixture has it); SI-4 (3) the eval shadow's parenthesised `(x) ??= function(){}` adds no clear (ShadowAssign's logical arm L444-467), reach 0 (SHADOW_ASG 0); the VA L248 width nit: VisitAssignmentExpression L248's comment is 107 characters wide. Each is outside 3g's files and changes no row (labels corrected at review to c6's: the first draft numbered them (1)-(3)) |
| **Addendum c6's items placed at 3g** (G; J.1-J.5) | G: as the row above; J.1-J.5: **R4's, not 3g's** | c6 L563-582 places only SI-4 (2) and (3) at 3g ("To 3g, unchanged at 3f"), c6's labels as in the row above; J.1 (`native`), J.2 (re-entry flag), J.3 (pending flag), J.4, J.5 (seven "Row NE1 (commit 3f)" comments without an answer number) are "recorded for R4" [RECORDED, rb26 c6 L846-982; rb28-wf-output.md L638] |
| **Not at 3g** (stated, not taken) | R-3d-2, R-3d-3 (commits 4-9); R-3d-5 (139a, commit 10); R-3d-6, R-3d-8 (commit 10; Q-155-106 contingent and reserved); R-3c-2, R-3c-4, R-3c-5; M-1's lib refusal (the next v13 change); K6 (commit 10) | |

**Item B's closing statement (drafted; the gated stage's closer writes it into the report of record after step
e-class-neg):** "Item B (the prediction premise for the e-class populations, reading (viii)) is discharged at 3g's close:
every B-1c2b design (3c to 3g) read the e populations and predicted them (design-3c, design-3d, design-3e and design-3f
section 9's e rows, each with its gated stage's SUMMARY lines in its report of record); 3g's design read e-eval-neg (347 files),
e-annexb-neg (1,051) and e-class-neg (2,962) from the pinned tar and predicted each step equal row for row to 3f, and
c3g-e-eval-neg, c3g-e-annexb-neg and c3g-e-class-neg read <the SUMMARY lines>, equal to 3f's (`5321421e`, `b4c9c12e`,
`da520194`)." If an e step moves, the statement is not written and the move stops to the owner (131a).

### 5.2 3g's residuals

| Name | Shape | Status |
|---|---|---|
| **R-3g-1** [code] | `FreeNameScan` stays with no compile-path caller (benchmark and tests only); its doc comment's `debugger` claim (L42-45, L76-79) is not what its walker does | commit 10 (FC1's "10", PR-155-8, K6); recorded |
| **R-3g-2** [code + inference] | the instruments' cell lookup stays by name (`TryResolveBinding`): where the lowering's by-name binding differs from the model's declaration (a parameter-eval shadow: `var x; function f(a = eval("var x = 1"), b = () => x){}` gives the arrow's `x` a Dynamic answer with the Script's `x` as fallback, and the lookup finds f's eval shadow, which is what the body captures), the instruments report the lowering's cell, as at o3f | storage stays the lowering's (RS1 "4-9"); recorded for commits 4-9 |
| **R-3g-3** [code + inference] | the instrument counts of 3.6 (I1-I8, I11, I12, A1, O1; I11, I12 and A1 added at review, `this` among them) | listed under Q-155-125; recorded for R4 |
| **R-3g-4** [open] | a Global name without storage that the lowering registers anyway would move from bound to unbound (3.2 (ii)); one candidate: a 114a-type compile (eval flag, non-Eval goal) with a sloppy top-level block function used by a nested function, instrument on (VisitBlock's eval-root hoist) | reach 0; recorded |
| **R-3g-7** [code + inference] (added at review) | the two **away** instrument changes of 3.6: I11 (b) (an arrow using `this` loses its real capture of the enclosing `this` binding from the deferral count) and A1 (a `const`/`using` C-style head renamed to a temporary inside closures in its test or update: the capture check misses, the deferral count over-claims CaptureFree) | listed under Q-155-125 (its option 2 can keep the old verdict for them); A1 with the for-loop pass at commit 10 (139a); I11 (b) with commit 10's FreeNameScan facade (FC1's "10"), which must say how `this` is counted; recorded for R4 |
| **R-3g-5** [code] | `C/Declarations/FastCompiler.DeferredBody.cs` L40-43's comment names FreeNameScan as the reason a `with` body is undeferrable; still true (FreeNameScan exists), stale once its facade lands | commit 10; recorded |
| **R-3g-6** [code + inference] | `CountingChangesNoAnswer` cannot see a tiering change (finding 2); 3g's lookup stays `TryResolveBinding`, never `GetVariable` | risk 4 (13); recorded |

### 5.3 What R4 and commit 4.. inherit [RECORDED + S]

R4 (the records commit after 3g, (lxxiii)(1)) names R-3g-1..R-3g-7 with their reach; the 5.1 rows recorded for R4
(3e-09 beside 3d-06, R-3e-5 (3), SI-4 (2) and (3) and the VA L248 width nit, c6 J.1-J.5) and the placements Q-155-124
and Q-155-128 give (R-3e-8's R-3a-4 (i)/(ii), R-3b-14 and CI-14's limit; R-3e-9 with the arrow `var arguments` family;
R-3d-4's eval-code group with 3a-50, R-3e-6 and R-3e-5 (2)); Q-155-124's, Q-155-125's and Q-155-128's answers;
R-3f-1..R-3f-7 (design-3f 5.3). Commits 4-9 inherit RS1's "4-9" storage and R-3g-2, R-3d-2, R-3d-3. Commit 10 inherits
FC1's "10" (the facade, K6), R-3e-5 (1) (FreeNameScan's L210 Kind read, which goes with the facade), R-3g-1, R-3g-5,
R-3g-7, R-3d-5, R-3d-6, R-3d-8 and, under Q-155-124's recommended answer, R-3d-4's group. **The next v13 change** (re-plan
5.3): `B1REF_COMMIT_ORDER` gains commits 4.. and a one-hop allowance over R4 is owner-reserved; both after 3g, **not
decided here**; M-1's lib refusal rides on it ((lxxxix)(5)). Three mechanical points for that change's design (added at
review, not decided here) [code: lib-v13.sh L347-363, L431-452]: (1) the 140a list's two `*` rows
(`ff2-arrow-destructured 3e * manifest`, `blockargs-arrow-non-simple-after 3a * manifest`), which govern every id from
`B1REF_EXT_FROM=3e` on, extend to commits 4.. on their own once `B1REF_COMMIT_ORDER` grows; (2) commit 4's A3_PREV is
`b1/c3g-g`, whose label map reads `c -> c` or `c -> c-35c` by Q-155-127's outcome; (3) under Q-155-127 option 1,
`STEPC_OWNER_IDS` gains 3g in a new v13 list that commit 4's stages then run under.

### 5.4 CI-1/CI-2: does 3g read a goal? [code + RECORDED + inference]

**No.** 3g's rows read `FreeNames`, `Captured` (names), the resolution kinds (through `InheritedNames`),
`DirectEvalOrWithWithin` and `FunctionNameReferenced`. None reads or sets `ParseGoal` (C/FastCompiler.cs L229-231
untouched). The kinds depend on the goal (Inherited only in eval code), as 3b's did; 3b's reconciliation recorded "Reading
the eval flag is not reading the goal" and that reading the answers' kinds is not either (rb8/carried-items.md L48-71).
114a-M4's shape (a module body parsed under the Eval goal while eval code runs; `usage-from-eval.js`, in no gated input)
changes no count of 3g's instruments (both Inherited and Global names are free and not captured; switches off) [inference].
So under the recorded narrow reading **no 3x commit (3a-3g) read the goal**, and 118a's "the first 3x commit whose rows read
the compile's goal" cannot be met in the 3x series. **New evidence for the owner** [code]: the compiler has read the
model's `FunctionKind.EvalCode` (and `Script`) of a variable scope since commit 3a (Resolutions L369-385, the Annex B
alias walk; `git log -S` gives `5f29310f`), and 3a was recorded as reading no goal; R-3d-4's eight tests would read the
program's `FunctionKind.EvalCode` the same way. Whether such a read is "reading the goal" is a reading of 118a after runs
were seen: **owner-reserved**. **Q-155-124** (ask_when **now**, re-plan 7 point 4; records (lxxiii)(2)).

### 5.5 The four scan shapes, rescanned ((lxxiii)(7)) [scan + code]

**Mechanisms** [code at o3f; unchanged since o3e, the empty `git diff --stat 9c7a5dda f95342dc` of 5.1]: CI-11
(`delete arguments`, VisitUnaryExpression L67-81, fallback L83-85): not touched. CI-12 (the Script's Annex B alias and
`ArgumentsChain`'s program-root guard; Resolutions L651-664, ModelFacts L744-757; VisitProgram L285-301's alias
bindings): **R-3b-4 (c) changes the alias test's structure** (a set beside the ordered array, same membership, the
eval-flag guard kept); VisitProgram's ordered list and its order unchanged; the guard untouched. CI-13 (the eval-shadow
boundary, CreateFunction L357-363; `TryResolveEvalShadow` VisitIdentifier L33-45, the name test at L41): untouched;
**R-3b-4 (a) changes `NameReferenceOf`'s structure** (L80's caller), same answers. CI-14 (`ArgumentsChain` L632-696,
`CheckHolderChain` L561-594, `CreateHolderArguments` L707-719, VisitBlock L41-43): untouched.

**Population cross** [RECORDED + inference]: the step inputs are 3f's (1), so the CI classes are 3f's
(`rb24/work/design/scan-out/cross-ci-3f.txt` `e0bc9d8a`): snippets-d-82 CI14 9, other CI 0; b1probes-86, bundle,
vectors, e: CI 0. **3g's reach**: the core (3.2-3.4) 0 on every gated input (switches off; finding 1); R-3b-4 every input
with a reference, equal by construction. **Overlap of a changed answer with a CI input: 0.** The gated stage's paper check
repeats the rescan against the candidate's diff [open].

## 6. Step c: the timing test and 90a's end

[code + RECORDED] `DeclarationDenseSourceTests.ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount`
(`T/DeclarationDenseSourceTests.cs` L35-104, unchanged since `783e5759`): 500 and 2,000 lines `function f<i>(){return
<i>;}`, three alternating samples, bound `wide < baseline * 8.0`. **Re-verified: no `Identifier` reference** (binding
identifiers and number literals only), so R-3b-4's map and set have nothing to act on (r = 0, a = 0) and show no gain.
**What 3g adds per compile there** [inference]: per function two model dictionary reads (`FreeNames`, `Captured`, both
empty: no allocation) and one property read; nothing per reference. Linear; no per-site scan. **Forbidden** [S]: a scan of
the model's functions per site.

**The other wall-clock-bounded step-c tests** (added at review) [code + RECORDED, `b1/c3f-g/c` rows and the predictions
lens's read of 3f's trx]: `Issue966InertEvalTests` L120-140 (65,536 evals, under 60 s; 3f
`Issue966InertEvalTimingTests` 2.216 s), `Issue966PropertyEscapeShapeTests` L177-195 (under 30 s; 2.417 s) and
`M6ValidationTests` L329-344 (under 5 s; `M6_PerformanceBaseline_EvalOverhead` 0.712 s); `DeeplyNestedSourceTests` (6
rows) asserts no time bound, only a 5-minute join. 3g adds a constant per compile (the set and dictionary built, the
unconditional copy) and an O(1) lookup in place of O(log r); the margins are large, so each is **predicted Passed**
[inference].

**History** [RECORDED, the twelve files `b1/{c1,c1-taking1-111a,c1a,c2r,c3a,c3a-r,c3b-r,c3b-g,c3c-g,c3d-g,c3e-g,c3f-g}/c/timing.txt`,
first `outcome=` field]: **4 of 12 step-c takings in the redo** (the twelve folders cover 9 commits: commit 1, 3a and
3b twice each; wording corrected at review) failed their first outcome (8.1x, 8.3x, 9.4x, 9.2x) and passed the 35c rerun
(`c1-taking1-111a`, `c3a-r`, `c3c-g`, `c3e-g`); `c3f-g` passed its first taking (17.673 s); the reference takings
`ref/c` passed (12.00 s) and `ref-c-takings-107a` taking 2 failed (9.4x) then passed [RECORDED, the timing.txt files;
the predictions lens re-read all twelve]. **Prediction**: no step-c test moves;
the timing test passes its first taking with probability about 2 in 3, independent of a linear 3g [inference]. **No
leniency**: `STEPC_OWNER_IDS` holds 3c and 3e only (lib-v13.sh L348-362; `stepc_owner` refuses another id, L393), so a
3g timing-only fail-then-pass stops after the 35c rerun, as does a both-failed taking.

**The stop question, pre-drafted as Q-155-127 in Q-155-115's form** (section 12), **on-stop form recommended**, re-drafted
by the gated stage with its figures. Continuing then needs a v13 fix adding a **3g row to the per-commit owner table**
(`stepc_owner_row 3g <answer> <dated text> <its sha256> <prior list> <fix> <ruling>`, lib L351-362; a new list and
MANIFEST; self-test cases in fix 13's form) and a carry of 3g's a-c under the list they were taken with. That row is
**drafted, never decided**: a new stepc_owner row is owner-reserved. *Alternative* [S]: the up-front form (asked before
3g's first gated step; the v13 change lands before step a with no carry). The session's recommendation stays the on-stop
form: (lxxxviii) was ruled for 3f and 3g, 3f passed its first taking, and 3g needs no other v13 stage before its gated
steps.

## 7. Snippets, oracle forms and development checks

### 7.1 No snippet [S]

**No step-d snippet is drafted and none is needed**: step d runs with both switches off, so no snippet can show 3g's
core change; R-3b-4's equality is shown by the 82 existing snippets, the 86 B-1 probes, the bundle and the vectors at
D1 and step d. A new C# fixture (for 3.6's lines) would change what step c compares (owner-reserved, 94a); **not drafted** [S];
the owner can ask for one under Q-155-125 (its option 3).

### 7.2 The oracle forms [oracle]

`work/design/forms-3g.js` (`b79f34b4`, 11 forms) under node v22.23.5 -> `forms-3g-node.tsv` (`8966f1f1`): I1 `"function"`,
I2 `"33"`, I3 `1`, I4 `"function"`, I5 `"ReferenceError"`, I5' `"object"`, I6 `"undefined"`, I7 `"undefined"`, I8
`"outer"`, I9 `1`, I10 `1`. These are the programs' answers, which 3g must not change (3.6); o3f's answers are not run
(diag budget 0) and are predicted equal to 3g's [inference: no code-generation path reads the instruments]; whether o3f
equals node at each form is not 3g's question.

### 7.3 The development checks (candidate stage) [S]

- **D1** (`b1/dev/c3g-dev1`, development budget <=3): `B1_DEV_SNIPPETS` `snippets-d-82` read under the existing 3e D1
  expected file `b1/c3e/expected-snippets-3e-dev.tsv` (`d35b286c`), reused unchanged as at 3f (section 9 predicts all 82
  snippets unmoved); the step-d probe bundle; `b1probes-86` with `--commit-id 3g` and `--b1ref-list "$(lib-v13.sh
  b1ref-list-for 3g)"`. **CLEAN** needs every DECISIVE and EXPECT row EQUAL, 86 MATCH, 0 exception lines and 0 build
  warnings (3f's c3f-dev1: `Result: CLEAN`).
- **devcmp** (`devcmp-v13.py` against `b1/dev/c3f-dev1`) predicted: **every compared file EQUAL**, including
  `probes-bundle/answers.tsv` and `probes-bundle/transcript.txt` (3f's devcmp against c3e-dev1 differed on those two only,
  for V039/V041/V042; 3g moves nothing) [inference]. Any DIFFERENT is a design revision before any gated step.
- **What D1 shows**: R-3b-4 only (every reference passes the new map). It cannot show the instruments (switches off).
  The 29 instrument rows are first run at step b (11) and c (29) unless Q-155-126 grants a run.
- **The run Q-155-126 option 1 asks for** (form named at review; not a 128a-form snippet run, and counted as the one
  diag run, not against modules 0): on the candidate's archived build, in the c3b modules-1 command form
  (`b1/c3b/modules-1-command.txt`: `lib-v13.sh dotnet-env`, the test project built, then `dotnet test --no-build`), here
  `Broiler.JavaScript.Compiler.Tests` with `--filter` over the three classes `DeferralPopulationTests`,
  `CaptureLayoutTests` and `FreeNameScanTests` and a trx logger, under `b1/c3g/diag-1/`; the reading compares each test's
  fully qualified name and outcome list from the trx with the 52 `c|Broiler.JavaScript.Compiler.Tests|<FQN>` keys of
  `b1/c3f-g/c/rows.tsv` (`94df923a`; 18 + 11 + 23, all `['Passed']`), by a reading script under the stage's work folder;
  any missing, extra or non-Passed row is a design revision before any gated step. *Not taken* [S]: adding the 3.6
  forms compiled with both switches on (that is a new fixture, Q-155-125 option 3's question).
- **D2, D3** only after a revision; not clean after the third is DEVSTOP_Q, numbered from NEXT_Q then.

## 8. B-1 probes

**None proposed** [S]. **The 86 probes are predicted at their 3f readings** (86 MATCH). **The B1REF route applies to 3g
unchanged** [code: lib L420-485; RECORDED spec-v13.md L771 for the order `1 1a 1b 1c 2 3a 3b 3c 3d 3e 3f 3g`]:
`b1ref-list-for 3g` prints 140a's list (`v13/docs/b1probe-ref-2026-12-16-140a.tsv` `d4a690f4`; 3g follows
`B1REF_EXT_FROM=3e`, L431), and `b1ref-ext-check 3g` reads the cont-list time against the first launch of a commit after
o3d (3e's, 2026-12-16T15:46:57Z, `b1/c3e/b1ref-ext-check-3e.txt`), before any 3g launch; both list rows
(`ff2-arrow-destructured 3e * manifest`, `blockargs-arrow-non-simple-after 3a * manifest`) read 3g against the manifest,
as at 3f. 3g is `B1REF_COMMIT_ORDER`'s last id, so `to-commit *` is 3g. M-1's refusal does not bite (o3f is in `$REPO`).

## 9. Predictions per step

Against 3f (A3_PREV `b1/c3f-g`, label map `ec12c563`, identity) and against `$REF`; PREV_RULE admitted-and-predicted. **No
move against 3f is predicted at any step; any move against 3f stops** (98a: no allow row; 131a). The e populations'
terser rows follow the original rows' reach (design-3e L735's premise, carried as at 3f) [inference].

| Step | Against 3f | Against `$REF` (SUMMARY) | Why |
|---|---|---|---|
| **a** (P, K) | equal row for row (`f3242ad8`) | `stop=0 note=1374 rows=213926` | no parser change; K compiles every accepted input: the new copy never throws (3.1); R-3b-4 (a) keeps the duplicate-offset throw at the same point with the same message (the only new failure mode would be an offset collision that the sorted array also refused) |
| **b** | equal row for row (`11ca1730`); prepared hash unchanged | `stop=0 note=700 rows=107196` | `CaptureLayoutTests` 11 rows Passed (9.2); `FreeNameScanTests` 23 Passed (class unchanged); `CapturedNumericLocalTests` 24 and `CapturedScopeCallbackTests` 23 (RS1/FC1 field 6) switch no instrument on: equal through R-3b-4's equality; `DeferralPopulationTests` not run at b |
| **c** | equal to 3f's c row for row (`94df923a`, 7552) | `stop=0 note=0 rows=7552` if the timing test passes its first taking | the 29 instrument rows Passed (9.1, 9.2); FreeNameScanTests 23, the field-6 classes 47, DeferredBodyReentryTests 11, DeferredCompilationTests 10 unchanged; timing: section 6 (fail-then-pass about 1 in 3, stops) |
| **d** | **0 moves** (`8537cb72`; V039 `"f"`, V041 `"a"`, V042 `"x"` unchanged) | `stop=0 note=197 rows=111716` | 3f's 200 NOTE lines less the 3 against 3e, which no longer move against the previous commit; the 197 against `$REF` unchanged. INFO **97** (86 MATCH, 11 reference moves; none against 3f). 82 snippets, 86 B-1 probes, the bundle and the vectors unchanged (switches off; R-3b-4 equal) |
| **e-eval-neg** | equal row for row (`5321421e`) | `stop=0 note=0 rows=694` (660 passed, 34 skipped) | reach 0 (switches off); R-3b-4 equal; 347 original files [scan: reader's `scan_e.py` `47f296a6` -> `e-shapes.tsv` `fe77c937`: direct-eval-shaped call 342, `with` 3, `eval?.(` 0, `debugger` 0] |
| **e-annexb-neg** | equal row for row (`b4c9c12e`) | `stop=0 note=0 rows=2102` (4 failed as at 3f) | as above; 1,051 files (direct-eval-shaped 471; class 8, `arguments` 2: corrected at review from "class 2", which was the `arguments` column; the predictions lens's own tar scan agrees) |
| **e-class-neg** | equal row for row (`da520194`) | `stop=0 note=0 rows=5924` (33 failed as at 3f) | as above; 2,962 files (class 2,958); CreateClass unchanged (R-3e-5 (3) not taken); `class-name-static-initializer-default-export.js|original` stays failed (R-3f-2) |

**Any other move, at any step, stops** (131a; 98a). If the 29 instrument rows do not all pass, the stop is at b
(CaptureLayoutTests) or c (DeferralPopulationTests) and is a design revision under the owner's answer.

### 9.1 DeferralPopulationTests (18 rows, step c only) [code + inference]

Each fixture is compiled as a Script (`JSContext.Eval` -> `Evaluate(..., indirectEvalCode: false)`,
`Broiler.JS/Broiler.JavaScript.Engine/JSContext.cs` L2740-2741) [code]. Predicted **Passed** each, with the counts the test
asserts (o3f = 3g on every asserted count):

| Test | Fixture's functions: model FreeNames -> kind -> lookup | Asserted counts at 3g |
|---|---|---|
| TheSwitchIsOffByDefault | none | `Counting` false |
| AFunctionReferencingOnlyItsOwnBindingsIsCaptureFree | f: [] | CaptureFree 1, Captures 0, FreeNames 0 |
| AFunctionReferencingOnlyGlobalsIsCaptureFree | f: [Math] Global, no storage -> unbound | CaptureFree 1, Captures 0, FreeNames >= 1, Bound 0 |
| AFunctionReadingAnEnclosingLocalCaptures | outer: []; inner: [q] Static -> outer's q (cell, owner outer) | CaptureFree 1, Captures 1, Bound 1, FunctionOwned 1 |
| TheSameBodyText... | free: inner [q] Global -> unbound; captured: as above | free: CaptureFree 1, Captures 0; captured: Captures 1, FunctionOwned 1 |
| AParameterSharingTheOuterSpelling... | outer: []; inner: [] (q its parameter) | CaptureFree 2, Captures 0, Bound 0 |
| AnInnerDeclarationSharingTheOuterSpelling... | outer: []; inner: [] (q its hoisted var) | CaptureFree 2, Captures 0 |
| ANamedFunctionExpressionDoesNotCaptureItsOwnName | g: [] (its own name is never its free name) | CaptureFree 1, Captures 0 |
| CaptureIsTransitiveThroughAnInterveningFunction | outer: []; middle: [q]; deep: [q] (the model's climb, DeclarationsWalk L785-811), each Static -> outer's q | CaptureFree 1, Captures 2, Bound 2 |
| ADirectEvalMakesTheSiteUndeferrable... | outer and inner: DirectEvalOrWithWithin true (transitive) | Dynamic 2, Captures 0, CaptureFree 0 |
| AWithStatementMakesTheSiteUndeferrable | inner: DirectEvalOrWithWithin true | Dynamic 1 |
| ADynamicBodyPoisonsTheFunctionsAbove... | outer, inner Dynamic; beside: [] | Dynamic 2, CaptureFree 1 |
| EveryFunctionSiteIsClassifiedExactlyOnce | a, b, c (arrow), o.m, the getter: each has facts (FunctionFactsOf at L94 already reads them at o3f) | Sites 5 |
| ATopLevelLexicalBindingIsCountedAsBound... | inner: [q] Static (a Script `let`; Global means "no binding the unit declares", SemanticModel L1117-1121) -> the program's q, owner null | Captures 1, Bound 1, FunctionOwned 0 |
| ABindingWithNoCellOfItsOwn... | g: []; inner: [g] Static (g's FunctionName declaration) -> g's self entry, `Variable` null | Bound 1, CellBacked 0, Captures 0 |
| AnOrdinaryEnclosingLocalIsBothBoundAndCellBacked | inner: [q] Static -> outer's q | Bound 1, CellBacked 1 |
| AProgramTopLevelVarIsCellBacked... | inner: [q] Static (a Script `var`) -> the program's q (cell, owner null) | Bound 1, FunctionOwned 0, CellBacked 1, Captures 1 |
| CountingChangesNoAnswer | the lookup stays `TryResolveBinding` (no `GetVariable`) | `Run(false) == Run(true)` (node: 46) |

The waterfall invariants (T L69-77: bound <= free, functionOwned <= bound, cellBacked <= bound) hold by construction
(each counted binding is one free name).

### 9.2 CaptureLayoutTests (11 rows, steps b and c) [code + inference]

Every fixture's model `FreeNames` equal FreeNameScan's `FreeInOrder` as sets and in order **but one** [inference; the one
added at review]: in `SyntheticBindingsAreExcludedRatherThanCountedAsMisses` Outer uses `this`, so FNS gives Outer
`[this]` and the model `[]` (3.6 I11 (a)); at o3f Outer's prediction holds the program's `this` cell, an Over (the
actual `this` capture is synthetic and skipped), at 3g the prediction is empty: Over -> Exact; the inner function's
`self` and `arguments` are as at o3f; the asserted values (`Missed` 0, `Synthetic >= 0`) hold either way, so the row is
predicted **Passed**. Elsewhere 3g calls `TryResolveBinding` with the same names from the same scope and gets the same
cells: **Missed 0, MissedNames 0** everywhere, `Over 0` at AShadowedName. The decisive rows: APerIterationLoopCellIsPredicted (the function's
free `i` is looked up by name in the per-iteration scope as at o3f; the model's one For declaration is used only for the
kind), ACaptureInsideACatch (`q` Static, `e` the catch parameter, Static), ASelfReferentialFUNCTIONDECLARATION (`fact`
free, outer's declaration), **ANamedFunctionEXPRESSIONSelfName** (expression: `FunctionNameReferenced` true for g, the self
cell added as at o3f; declaration: g free, the Script's declaration; `PredictedNames` equal, 1 and 1),
SyntheticBindingsAreExcluded (the inner function's `self` free; `arguments` bound by the non-arrow; Outer as above), TheCheckerIsShownToCatchAMiss (no compile;
unchanged), TheSwitchIsOffByDefault. **All 11 Passed.**

## 10. The allow file under 98a (against 3f)

**No move is predicted, so the allow file has no data row.** `rb29/allow-prev-3g.draft.tsv` is header only (comment lines;
`load_allow`, check-step-v13.py L574-602, skips `#` and blank lines, so a header-only file admits nothing). **Filing
(recommended, 3d's precedent)** [RECORDED, `b1/c3d-g/a/env.txt` L6 `A3_ALLOW=unset`; spec-v13.md L413 "unset means 'no
allow file'"]: 3g's gated steps run with **`A3_ALLOW` unset**; no `allow-prev.txt` is filed; the header-only draft stays a
record of the design. **Why 3d's form and not 3c/3e/3f's** (added at review) [RECORDED: `allow-prev.txt` data rows
c3c-g 2, c3e-g 7, c3f-g 3; c3d-g none, `A3_ALLOW=unset` at `c3d-g/a/env.txt` L6]: the three later filings each carried
predicted moves; 3d is the one earlier commit with no predicted move against its previous commit, which is 3g's case,
and an unset `A3_ALLOW` files and lists nothing that admits nothing. *Alternative* [S]: file the header-only copy as `b1/c3g-g/allow-prev.txt`, listed by a cont batch
before c3g-a, and give it as `A3_ALLOW` (as 3c, 3e, 3f filed theirs); it admits nothing either way. **Either way any move
against 3f stops.**

**v13 changes 3g needs**: **none** under the recommended answers (no admit row; no snippet; no B-1 probe; no B1REF change;
3g is in `B1REF_COMMIT_ORDER`; no docs hop). **Contingent**: Q-155-127 options 1-2 (a stepc_owner row, a dated text, a new
list and MANIFEST: drafted, never decided).

## 11. The commit message (draft)

```text
SJL-15: read free names and their bindings from the model in the deferral instruments (SJL-15.5 commit 3g)

The two off-by-default instruments that classify function sites for deferral and predict
a deferred body's captures (rows RS1 and FC1) read the shared model's answers in place of
the compiler's own free-name scan:

- A function's free names, the kind of each name's binding, whether its body may reach
  bindings by a name its text does not hold (a direct eval or a with), and whether a named
  function expression's own name is used, are copied once per compile with the other
  per-function facts.
- A free name's binding is looked up only where the model says this compile holds one:
  a static or inherited binding, or a global name whose storage the compiler keeps. The
  binding itself is still the lowering's, found by name without side effects.
- The name lookup keeps one answer per identifier offset in a dictionary, and the Script's
  Annex B alias names also in a set; the ordered list that makes their bindings stays.

No program's answer changes. The instruments' counts change where the model and the old
scan differ: a named function expression's own name used only in nested code, defaults
and computed keys in a var pattern, a name read before a let of the same function, class
names and class member keys, this, a parameter default naming a later parameter or
arguments, block functions with no Annex B var binding, lexical declarations in a switch
case, an optional call of eval, which is not a direct eval, and the order of the free
names. Two of these move a count away from its safe side: an arrow's use of this is no
longer charged as a capture, and a closure in the test or update of a const or using loop
head is looked up by its source name, which the loop rewrite has renamed. The free-name
scan itself stays.

<the two attribution trailers, exact, last: inserted only into the message file written at commit time ($TRAILERS_FILE), which the message check reads>
```

The message names no residual label, step label or file:line. Under Q-155-125 option 2 the last paragraph is
reworded to the owner's narrower list (the shapes kept on the old verdict drop out). The last paragraph was widened at
review (`this`, class member keys, the order, the two away moves). **Answer changes named**: none (no program answer); the instrument changes are
named in the last paragraph as Q-155-125's option 1 takes them.

## 12. Owner-reserved points (drafted questions; nothing asked)

Numbered from NEXT_Q `Q-155-124` (Q-155-106 stays reserved; Q-155-115 was spent unused at 3f); each at most 1,000
characters, headers at most 12 characters, option labels at most five words, recommended first
(`work/design/qlen.txt` records the counts, re-run by the fixer). **Not drafted as questions** [S]: one commit (3.0);
unconditional copy (3.1); R-3b-4 taken (ruling (lxxiii)(3)); no snippet, no B-1 probe; the allow-file filing form (10).
The lookup rule's reading of RS1 field 5 (finding 6, 3.2) is put to the owner inside Q-155-125's text (changed at
review: the first draft said so without saying it there). Q-155-128 (142a's and 146a's items after 3g) was added at
review. NEXT_Q after these: **Q-155-129**.

### Q-155-124: CI-1/CI-2 after the 3x series (118a; ask now)

**Header:** `Goal fix`. **Blocks:** 3g's close and R4's wording (not 3g's candidate). **Ask when:** now.

> Q-155-124 (SJL-15.5, commit 3g). Your 118a sent 114a-M4 (a module body compiled while eval code runs is parsed with
> the Eval goal; one test262 file, in no gated input) and SI-4 to "the first 3x commit whose rows read the compile's
> goal". Under the recorded reading (reading the eval flag or the model's answer kinds is not reading the goal), none of
> 3a-3g does: 3g reads free names and their kinds and sets no goal. New fact: since 3a the compiler reads the model's
> function kind EvalCode in its Annex B pass, recorded as no goal read; 3g's leftover R-3d-4 (eight eval-code tests,
> with 3a-50, R-3e-6's eval-flag site and the eval-argument write scan's arrow tests) would read the same kind. Where
> should 114a-M4, SI-4 and the R-3d-4 group go?

1. **"After 3x, recorded (Recommended)"**: R4 records that no 3x commit read the goal; 114a-M4 goes to the first later commit that changes the parse goal (SI-4's runtime part stays yours, 83a); the R-3d-4 group (3a-50, R-3e-6, the eval-argument write scan) to commit 10 with the eval-code tests.
2. **"Take M4 at 3g"**: 3g's design is revised to add the parse-goal change inside the folder; predicted moves listed; a further review; the R-3d-4 group as option 1.
3. **"EvalCode is the goal"**: Reading the EvalCode kind counts as reading the goal: the R-3d-4 group and 114a-M4 join 3g; a revised design and a further review.

### Q-155-125: 3g's instrument changes (131a)

**Header:** `3g counts`. **Blocks:** 3g's mk-tree (the declared sites follow the answer). **Ask when:** before the
candidate.

> Q-155-125 (SJL-15.5, commit 3g). RS1 and FC1 expect no move; 3g changes no program answer. The two off-by-default
> instruments (deferral counts, capture check) read the model's free names, kinds and facts; RS1's field 5 is read as:
> the model's kind decides which names hold a binding, the binding stays the lowering's by-name lookup, as 3b did.
> Predicted from code, not run, counts change where the old scan erred: a function expression's name used only in
> nested code; var-pattern defaults; a read before a let; class names and member keys; this; parameter-default order and
> arguments; block functions with no Annex B var; switch-case lets; eval?.() (no direct eval); the free-name order. Two
> go the unsafe way: an arrow's this is no longer counted as a capture, and a closure in a const or using loop head's
> test or update is missed. No gated run has these but one test row (this); 29 test rows run the instruments and are
> predicted to pass. Are these changes under 131a?

1. **"List them, no stop (Recommended)"**: Instrument counts, not answers; named in the message and R4, the two unsafe ones as residuals for commit 10 (FreeNameScan's facade, the loop pass); any program-answer or gated move still stops.
2. **"Keep old scan where named"**: A revised design keeps the old scan's verdict for the shapes you name (e.g. eval?.(), arrow this, the loop head): FreeNameScan stays on the compile path for them, or the parse walk gains a fact; the field-5 reading as option 1; a further review before mk-tree.
3. **"Add C# fixtures"**: A new step-c input for these shapes first: a test file outside the compiler folder (83a) and a v13 step-input change (what step c compares); a revised design.

### Q-155-126: a run of the instrument tests before the gated steps (diag budget 0)

**Header:** `3g diag`. **Blocks:** 3g's first gated step (option 1). **Ask when:** before the candidate.

> Q-155-126 (SJL-15.5, commit 3g). The diag budget is 0. 3g's code runs only when one of two switches is on, and the
> development checks run snippets and probes with both off, so they test only 3g's lookup-map change. The instruments
> are reached by 29 test rows: CaptureLayoutTests (steps b and c) and DeferralPopulationTests (step c only), all
> predicted to pass as at 3f. A wrong prediction would stop step b or c. Answers 135a, 138a, 144a and 150a gave earlier
> commits diag runs of snippets; this would be a filtered test run instead. Should 3g's candidate run those two classes
> and FreeNameScanTests once, outside the gated steps, as its one diag run?

1. **"Grant one test run (Recommended)"**: One run on 3g's candidate build, counted as diag (budget one), not modules: dotnet test of the compiler tests filtered to the three classes (design 7.3's form), its trx read against the 52 rows of 3f's step c (all Passed); any difference is a design revision before any gated step.
2. **"No run, paper only"**: The gated steps b and c are the first run; a miss stops there.

### Q-155-127 (contingent; pre-drafted under (lxxiii)(5)): a timing-only step-c stop at 3g

**On-stop form** (recommended; `<...>` from `check-step.txt` and `timing.txt`). **Header:** `3g step c`. **Blocks:** 3g's
step d. **Ask when:** on stop.

> Q-155-127 (SJL-15.5, commit 3g, step c). The timing test (2,000 vs 500 top-level functions, bound 8.0x) failed at
> 3g's step c, <ratio>x (<wide> ms vs <base> ms); its same-binary 35c rerun passed in <duration>. Your answers 136a and
> 147a were for 3c and 3e only, and the ruling after 147a keeps 90a's end for 3f and 3g, so the stage stopped. 3g adds
> two model reads per function in one existing pass and nothing per reference in this test (it has no name reference).
> History: 4 of the redo's 12 step-c takings (9 commits) failed (8.1x to 9.4x) and passed their rerun; 3f passed its first.
> Every other step-c test passed as at 3f. How should this taking be read?

1. **"Host timing, continue (Recommended)"**: For 3g only: both takings reported, c maps to c-35c. Before d, a v13 fix adds a 3g row to the per-commit owner table (dated text, prior list) and carries 3g's a-c. Both failing still stops.
2. **"Measure first"**: A locked measurement (72a's form) before reading the taking.
3. **"Hold 3g"**: No further step; the owner decides after a measurement plan.

The both-failed form asks the same facts with "Measure first (Recommended)", "Retake step c once", "Hold 3g".

**Up-front form** (not recommended; ask_when "before candidate" if the session takes it). **Blocks:** 3g's first gated
step.

> Q-155-127 (SJL-15.5, commit 3g, before its gated steps). 147a gave 3e an owner route for a timing-only step-c
> fail-then-pass; 3f and 3g keep 90a's end. 4 of the redo's 12 step-c takings (9 commits) failed just above the 8.0x
> bound and passed their rerun; 3f passed its first. 3g adds only linear work and needs no v13 stage before its steps. A
> fail-then-pass at 3g will stop the stage. Should a v13 change add 3g to the per-commit owner table now?

1. **"Ask on the stop (Recommended)"**: Keep the ruling; ask only if it happens (about 1 in 3).
2. **"Add 3g now"**: A v13 fix adds 3g's row with a dated text before 3g's step a; no carry; both failing still stops.

### Q-155-128: 142a's and 146a's items after 3g (added at review)

**Header:** `3e leftovers`. **Blocks:** 3g's close and R4's wording; under option 2, 3g's mk-tree. **Ask when:** now
(with Q-155-124; option 2 revises the design before the candidate).

> Q-155-128 (SJL-15.5, commit 3g). Your 142a sent R-3a-4 (i)/(ii) and R-3b-14 (a with entry between eval entries; a
> holder whose parameters hold a direct eval; a run-time declaration under a with), CI-14's coverage limit and R-3e-9 to
> 3g's design, and 146a added the arrow 'var arguments' family (an arrow with its own var arguments in a non-arrow
> function: node throws a TypeError; 3e moved it away to away). 3g touches none of their sites; each has gated reach
> 0. 3g is the last 3x commit and R4, the records commit after it, has no code, so recording them at R4 leaves no
> commit that would fix them. Where should they go?

1. **"Named later home (Recommended)"**: R4 records each open with its reach and names a later code home: R-3e-9's family with commits 4-9 (the arguments binding is storage), the eval-chain items (R-3a-4, R-3b-14, CI-14) with commit 10; that commit's design decides.
2. **"Fix arrow family at 3g"**: 3g's design is revised to take the arrow fix (VisitBlock reads the arrow's IsArrow and DeclaresVarArguments facts), a listed toward move with gated reach 0, a fifth file, a snippet or probe for it, and a further review.
3. **"Hold for the owner"**: R4 lists them as unplaced; the owner places them at R4.

## 13. Risks the review should test

1. **The kind rule mirrors 3b** (3.2): Static and Inherited walk; Global walks only for `arguments`, a host's argument
   name and a Script alias; check against VisitIdentifier L184-223 that no other route gives a body a captured binding
   for a name the model answers Global (a with-entry Dynamic answer; the eval shadow's forward, VisitIdentifier L33-121,
   whose fallback-Global forward also needs `GlobalAnswerHasStorage`).
2. **`InheritedNames` is exact** (3.1): in one compile every non-Static answer (or fallback) shares the goal's kind;
   eval code's names are all Inherited, never Global (SemanticModel L1117-1134); a compile under the eval flag whose goal
   is not Eval (114a) gives Global and an empty set.
3. **`Captured` in `FreeNames`' order, one declaration per name** (SemanticModel L891-892; DeclarationsWalk L760-794),
   including the model's own declarations (Arguments named `arguments`, BlockFunctionAlias, FunctionName, ClassName): is
   each `Declaration.Name` the free name's spelling? The fallback search (3.1) covers an order surprise without a throw.
4. **No side effect** (finding 2, R-3g-6): the lookup stays `TryResolveBinding`; `CountingChangesNoAnswer` would not
   catch a `GetVariable`.
5. **Every compiled function has facts** (3.1): `FreeNames`/`Captured` are read for `FunctionNode` and `StaticBlock` only;
   the instruments read the facts CreateFunction already reads at L94, so a site with no facts already throws at o3f.
6. **R-3b-4 (a)** (3.5): the dictionary answers equal the binary search's for every offset (a hit with a different name
   reads no answer in both); the duplicate-offset refusal at the same point (after `CheckBlockFunctionEntries`), same
   message; the for-loop temporaries at real offsets (`ForLoopTemporaryEvalTests` 9 rows, `Issue650ForLoopScopeTests`).
7. **R-3b-4 (c)**: `HashSet<StringSpan>` membership equals the scan's `identifier.Name.Equals(name)` (ordinal) for every
   name; the eval-flag guard first; VisitProgram L285-301 keeps reading the unchanged ordered array (added at review).
8. **The 29 instrument rows** (9.1, 9.2): each fixture's model answers as traced; `JSContext.Eval` compiles a Script.
9. **3.6's list complete**: every place FreeNameScan and the model differ (labels, class expressions' inner names,
   `for` heads after the for-loop pass, `using` declarations, static blocks' `arguments`). The review added I11 (`this`),
   I12 (class inner names and member keys) and A1 (the renamed `const`/`using` head); labels, `new.target` (`AstMeta`,
   not visited) and member-expression properties (FNS L450) give no difference [code].
10. **Step c** (6): no per-site scan; the copy's cost per function constant when a function has no free names.
11. **Architecture tests' tokens** (3.0) and comments (no residual label or file:line in an added line).

## 14. Changes at review

**Written 2026-12-17 by the RB-29 fixer** (stage log `b1/notes/RB-29-actions.log` from its line 12) after four
read-only lenses: model soundness (6 findings), predictions (7), records (11), feasibility (5). The pre-fix package is
kept in `rb29/work/pre-fix-rb29/` (design `a056deff`). Each finding was checked against the code at o3f or the records
before it was taken (the reads are in the stage log); every blocking and should-fix finding holds and is fixed or
drafted as an owner question; every nit is answered. Nothing owner-reserved is decided here.

| # | Lens, severity | Finding | Outcome (where) |
|---|---|---|---|
| 1 | model soundness 1, predictions 1, feasibility 1; **blocking** | R-3b-4 (c) changed `programAnnexBAliasNames`' type, but VisitProgram L285-301 (not declared) walks it in source order; as written 3g would not build, or would need a fifth file and a hash-order change | **fixed**: the array and VisitProgram stay; a separate `HashSet<StringSpan> programAnnexBAliasNameSet` read only by `IsScriptAnnexBAliasName` (3.0 rows 1, 3 and Unchanged; 3.5 (c); 5.5 CI-12; risk 7). Files stay four |
| 2 | model soundness 2; **blocking** | `this` is an `AstIdentifier` free to FNS and no name to the model; the largest count change was unlisted, and 9.2's fixture claim was false for SyntheticBindingsAreExcluded | **fixed**: finding 5 (h); 3.6 I11 with two directions (a non-arrow function: toward, Over -> Exact; an arrow: the deferral count loses a real capture, **away**, found by the fixer beyond the lens); 9.2 corrected (Outer Over -> Exact, asserted values unaffected, Passed); Q-155-125; message; R-3g-3, R-3g-7 |
| 3 | records 1; **blocking** | 142a's and 146a's items (R-3e-8's R-3a-4 (i)/(ii), R-3b-14, CI-14's limit; R-3e-9 and the arrow `var arguments` family) were sent past the 3x series by a session decision | **owner question Q-155-128** drafted (now, with Q-155-124); 4, 5.1, 5.3, 12, SESSION-RESPONSE decision 7 |
| 4 | model soundness 3; should-fix | class element keys and class expression inner names are FNS-free in the holder | **fixed**: finding 5 (i); 3.6 I12; Q-155-125 ("class names and member keys"); message |
| 5 | model soundness 4; should-fix | a `const`/`using` C-style head renamed to a `:` temporary inside closures in its test or update: Exact -> Missed and a CaptureFree over-claim (away) | **fixed**: finding 5 (j); 3.6 A1 (away; the fallback not taken: no source-name-to-temporary map); R-3g-7 (commit 10, 139a); Q-155-125's premise no longer says every change corrects the old scan; option 2 can keep the old verdict |
| 6 | predictions 2; should-fix | 3.6's effect column stated as fact, not run | **fixed**: the column is "predicted [inference]"; Q-155-125 says "predicted from code, not run"; 7.3 names why the forms are not added to Q-155-126's run |
| 7 | records 2; should-fix | 17's revised texts missing from the lost texts | **fixed**: 4, 5.1 [LOST], SESSION-RESPONSE decision 7 |
| 8 | records 3; should-fix | R-3e-6 and R-3e-5 (2) placed apart from R-3d-4 | **fixed**: both join R-3d-4's eval-code group with 3a-50 under Q-155-124 (its text and options name them); 5.1, 5.3 |
| 9 | records 4; should-fix | Q-155-125 did not name O1 (order) or the field-5 reading | **fixed**: Q-155-125 names the free-name order and states the field-5 reading (kind decides, binding by name, as 3b); the message names the order; qlen.py re-run (`qlen.txt`) |
| 10 | records 5; should-fix | the package's run inventory was wrong | **fixed**: section 0 and SESSION-RESPONSE list two node runs and three python3 runs of the design stage, and the lenses' and fixer's runs |
| 11 | records 6; should-fix | transcript slips not in the stage log | **recorded** late by lib dep before the first cont batch: actions-v13.log L41988 (designer), L41991, L41994, L41997 (readers), L42000, L42003, L42006, L42009 (lenses); RB-29-actions.log line 15; SESSION-RESPONSE decision 16 |
| 12 | records 7; should-fix | the RB-28 verifiers' slips not recorded at RB-29's start | **recorded**: the gated verifier's at actions-v13.log L41985; the part A verifier's were already at L41440 (cited, not repeated); RB-29-actions.log line 15 |
| 13 | feasibility 2; should-fix | Q-155-126's run form undrafted and of no precedent | **fixed**: 7.3 names the form (c3b modules-1 command form, filtered `dotnet test`, trx against the 52 keys of `c3f-g/c/rows.tsv`, all Passed: 18 + 11 + 23, re-counted) and counts it as the one diag run, not modules; Q-155-126 text and option 1 |
| 14 | feasibility 3; should-fix | Q-155-125 option 2 not doable without FreeNameScan on the compile path or a new fact | **fixed**: option 2 is now "Keep old scan where named" and says it needs FreeNameScan on the compile path or a new parse-walk fact, a revised design and a further review |
| 15 | model soundness 5; nit | R-3g-4 "none known" | **answered**: the eval-root hoist shape under 114a-type compiles is named [open] (3.2 (ii), R-3g-4) |
| 16 | model soundness 6; nit | I6's label too narrow | **answered**: I6 reads "block functions with no Annex B var binding (strict code, or the hoist skipped)"; Q-155-125 and the message |
| 17 | predictions 3; nit | e-annexb-neg "class 2" | **answered**: class 8, `arguments` 2 (9) |
| 18 | predictions 4; nit | step c's other timed tests not named; "linear in every term" | **answered**: 6 names the three timed tests with 3f's durations, predicted Passed; 3.8 reworded |
| 19 | predictions 5; nit | "4 of 12 first takings of commits" | **answered**: "4 of 12 step-c takings (9 commits)" in 6 and Q-155-127 |
| 20 | predictions 6; nit | the basis of "gated reach = the 29 rows" | **answered**: finding 1 names the collection's `DisableParallelization` and the variables' absence (re-read) |
| 21 | predictions 7; nit | design 0 said no python3 run | **answered**: section 0's run inventory |
| 22 | records 8; nit | R-3e-5 (1) "taken in effect" | **answered**: "its compile-path callers removed at 3g; the L210 read goes with the facade at commit 10" (5.1, 5.3) |
| 23 | records 9; nit | SI-4 numbering differs from c6; R-3e-8 unnamed | **answered**: c6's labels SI-4 (2), (3) and "the VA L248 width nit"; R-3e-8 named in 4, 5.1, 5.3, Q-155-128's context |
| 24 | records 10; nit | Q-155-126 left out 150a | **answered**: 150a cited; the run named as a filtered test run, not 128a's snippet form |
| 25 | records 11; nit | A3_ALLOW reasoning; reader tags; item B citation | **answered**: 10 says why 3d's form (3c/3e/3f each carried data rows: 2, 7, 3); reader tags replaced by [code]/[scan]/[RECORDED] with the fixer's re-reads (0, 1, 3.6, 5.1, 6); item B cites design-3c to 3f's section 9 e rows |
| 26 | feasibility 4; nit | Q-155-125 option 3's 83a part | **answered**: option 3 names a test file outside the compiler folder (83a) and a v13 step-input change |
| 27 | feasibility 5; nit | 5.3's three mechanical points for the next v13 change | **answered**: 5.3 names them (the 140a list's `*` rows, commit 4's A3_PREV label map, `STEPC_OWNER_IDS` under Q-155-127 option 1), not decided |

**Predictions after the fixes**: unchanged at every step (9): the review changed no code path the gated steps reach (the
alias set now sits beside the array the program loop reads; the instrument lines are behind switches that are off but in
the 29 rows, and the one row the review found differing, SyntheticBindingsAreExcluded, keeps its asserted values).
**Questions**: Q-155-124 to Q-155-128 (Q-155-128 new); NEXT_Q **Q-155-129**; Q-155-106 reserved. **v13 changes before
3g's gated steps**: none under the recommended answers.
