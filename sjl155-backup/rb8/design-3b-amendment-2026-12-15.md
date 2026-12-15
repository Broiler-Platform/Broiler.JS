# SJL-15.5 B-1 redo, stage RB-8: amendment of 2026-12-15 to design-3b (commit 3b reconciled with commit 3a and R2)

## 1. What this text is, and what binds it

### 1.1 What it is

- **A dated amendment** [S], written 2026-12-15 (`date -u` read 02:47:09Z before writing) at stage RB-8, paper only, by
  the stage's amendment author. It amends `s155/rb2c/design-3b.md` (`b78c9cae`, 820 lines; `rb2c/MANIFEST.sha256`
  `dfc86489`, every entry OK when read). **design-3b.md is not edited.** Where this text and design-3b differ, this text
  governs 3b; every design-3b section it does not name stands as written.
- **Why it exists** [records]: design-3b was written on 2026-12-11 against the base `783e5759` and the redone 3a's
  *design*, and its mechanisms were read from the lost candidate c3b2 (`940a72da`), built over the **lost** 3a
  `efc1ecee`. Commit 3a is now made as o3a-r4 `5f29310f` (12 compiler paths), and R2 `52425115` sits on it (docs only;
  outside `docs/` R2's tree equals 3a's). Every design-3b assumption about 3a's code is re-read here against `5f29310f`
  (rb7 next_stage_facts (2), (4)).
- **Inputs** (sums, first 8 hex): the records `common-rules-1118-reconstructed.md` `0e2a4461`; `plan.md` `21f97392`;
  `s155/rb7-wf-output.md` `ff94c300` (its next_stage_facts are this stage's facts); `rb2c/design-3b.md` `b78c9cae`
  with its package; `rb2b/design-3a.md` `1777c696`; `rb6a/` amendments `dddcaf31`, `1226fca1`, `9a1bf750` (124a), the
  123a record `70d0e25c`, the SI-2 mapping `4502a5a4`, the corrections `50358184`, 125a `1b5d3f24` with correction-1
  `03eacc6c`; v13 `spec-v13.md` `6a5ea3d2`, `check-step-v13.py` `5b17a0b7`, `run-step-v13.sh` `128f03b2`,
  `admit-v13.tsv` `d38bb7a8` (list `4fc1838b`); commit 3a's gated records `b1/c3a-r` (commit-id `3a 5f29310f`,
  allow `71e25913`, label map `c9f5ff20`, c -> c-35c); and **this stage's three readers and its predictions**:
  `rb8/design-to-code.md` `8a8995ad` (items **D-01..D-32**), `rb8/lost3a-vs-real3a.md` `01ea754c` (**L3A-01..L3A-33**),
  `rb8/carried-items.md` `70fac28f` (**CI-1..CI-28**), `rb8/predictions-vs-commit3a.md` `9d49c788` (O-1..O-4,
  S-1..S-6) with its draft `rb8/allow-prev-3b.tsv` `bf149aa4`; the readers' read-only git copies `rb8/read/`
  (`SHA256SUMS` `142e0527`). `config-v13.sh` was not read in any form.
- **What ran** [S]: nothing. No build, launch, dotnet, node or v13 script; no commit, push or fetch. Reads were of
  recorded files, the readers' copies under `rb8/read/r2/`, and `sha256sum`. Line numbers at R2 are the readers'
  (`[code]` below means read at R2 by a reader, cited by item, and spot-read again here for `Parse.cs` L37-67,
  `Resolutions.cs` L75-137 and L268-312, `FastCompiler.cs` L176-201, `DirectEvalSupport.cs` L238-252,
  `VisitCallExpression.cs` L150-166 and `VisitIdentifier.cs` L29-42, L305-320, L405-420, L448-456).
- **Tags**: `[code]` read in the code at R2 (or at `783e5759` where said); `[records]` a record, a gated run's rows or
  an owner answer; `[inference]` not traced to the end; `[S]` a session point, given with its recommendation and the
  alternative not taken. An **owner-reserved** point is drafted in section 9 and decided nowhere here.
- **Status** [S]: a draft for RB-8's review (three lenses, a fixer, a verifier). Nothing here is asked, admitted or
  decided. NEXT_Q stays **Q-155-86** (Q-155-78, -81, -84 drafted, unasked) [records].

### 1.2 The code it is reconciled with [records]

`sjl-15-5` = R2 `524251153003ded79b3bb84b2d83f20ff719e410` (docs only: `docs/evidence/sjl-15-001/README.md`,
`docs/public-api.md`) over commit 3a `5f29310febd6af69c74d0ea2c8cd5879475a066f` over R1 `c1874347` over merge
`09a1ed65` over commit 2 `5999dca4` over 1a `153e42e8` over 1 `b5e6096c` over base `783e5759`. 3b's `A3_PREV` is
`b1/c3a-r`; its parent R2 is one docs-only hop (`docs_hops R2 5f29310f 3b` rc 0; DOCS_HOP_IDS `3a 3b`); no v13 change is
needed for that hop (rb7 facts (1)).

### 1.3 What binds 3b

Unchanged from design-3b 1 [records]: 74a (the compiler walk), 83a (model read; a fix outside the compiler folder comes
back to the owner), 87a, 88a, 89a, 90a, 94a, 95a, 98a, 99a, 101a, 102a, 103a. Since design-3b was written [records,
verbatim where quoted]:

- **104a**: "Leave them out (Recommended)": no counterparts of w06, y03 or w15; "3b's with-and-eval mechanisms are
  covered by its own snippets 3b-02 to 3b-05 and 3b-12 to 3b-16". design-3b 12's only question is answered.
- **114a**: compiles started while eval code runs take the empty lists; "M4 recorded as a residual for commit 3's
  design (which takes the parse goal)".
- **117a** (3a's failed commit-2 inferences re-derived on paper; "the development expected file at a new path takes the
  re-derived values"; the snippets' expected.tsv "is not edited"): the pattern this text follows for 3b-10 (3.2).
- **118a**: "3a's amendment names 114a-M4, with SI-4 beside it (anchors, reach), as carried and not taken by 3a; both
  go to the first 3x commit whose rows read the compile's goal; 3b's reconciliation states whether that is 3b".
- **119a**: "design-3b's '3a (previous)' column for 3b-10 recorded as a failed inference; at 3a, 3b-10 predicted
  unmoved at commit 2's answer with no row; c3b3-09's fields 2 and 3 stay unpredicted; 3b's reconciliation re-derives
  its column with c3b3-09's fields."
- **120a**: "the five comments outside the compiler folder naming SyntaxValidation stay through 3a and 3b".
- **121a**: "R-3a-6 (the parser bridge's Annex B names for an arrow ignore the arrow's parameters, Parser/Bridge
  outside the compiler folder) is named for the first commit that takes AB1's rest or the bridge's Annex B names".
- **122a** (R-3a-5 recorded), **123a** (the overlay rule: "every eval shadow named `arguments`, all of them 3a's, left
  out of GetWithFallbackVariables' shadowed list for the direct-eval and `with` overlays"), **124a** (3.6's inner
  try/finally), **125a** (29 snippet moves of 3a admitted at their observed outputs, 6 of them away; "Any drift of
  3a-24/3a-37's RangeError output ... comes back to the owner").
- **59b** (quoted whole in R2's README L1391-1393): "Keep the walk, recorded (Recommended) - the walk reads only public
  scope facts; recorded in the cut-over record as a composition of public answers". R2's cut-over note gives 3b "the
  rest of RS2 (its `With` entries), RS1 (its `GetVariable` half) and RS3" (README L1525).
- **Rulings** (xl)-(lviii), of which bear on 3b: (xlix) (staging, compile-check form, "a retake after Q-155-7 uses a new
  allow file at a new commit folder"); (l) (R-3a-5, R-3a-8 base deviations; R-3a-6, R-3a-7 base residuals); (lii)
  (SI-4, SI-6 shapes on the step-e scan list); (liii) (SI-3 coverage limit; C-1/C-2; SI-1 comments "folded into any
  later remake made for another cause"); (lv) (R-1: the 29 rows global; M-2: "a 3a-24/3a-37 drift at a later commit
  (3b or later) is an unpredicted step-d STOP and goes to the owner as a new question then"); **(lvi)**: "Later
  PREDICTION lines and paper checks (3b's first) derive the 90a count from cmd_stepc_class: 'stop=1 or 2, the timing
  key only (ref, and prev where A3_PREV is set)'"; (lvii) OP-7/OP-8 (125a's admission text with carry-forward 35 at
  n+2b; carry-forward 7's parameterBindings part open); (lviii) (three wording corrections for the next records commit
  after 3b).
- **Owner-reserved** (drafted, never decided) [records: brief]: readings made after runs were seen; fixes outside the
  compiler folder; rule or frozen-file changes; changes to what a step compares; anything an owner answer fixes read
  differently. Everything else is a session point.

## 2. design-3b's anchors at R2, and what changes in 3b's mechanisms

### 2.1 Anchors that hold or moved with the same text [code]

| design-3b anchor (at `783e5759`) | At R2 | Status | Reader |
|---|---|---|---|
| 3.0 six declared paths | all six exist; five are 3a paths; `DirectEvalSupport.cs` changed by commits 1-2 only | holds | D-01 |
| `TryGetStaticIdentifierVariable` `VisitIdentifier.cs` L263-288, body L265-287 | **L276-301**, body **L278-300**, text equal (3a added L14-43 above) | moved | D-05, L3A-19 |
| its 17 callers | CreateMemberExpression L37, L59; NumericSpeculation L565, L777; VisitBinaryExpression L407; VisitUnaryExpression L82; InternalUpdateExpression L80; VisitVariableDeclaration L110 hold; VisitAssignmentExpression **L219, L737**; VisitCallExpression **L106, L466**; VisitIdentifier **L311, L317, L335, L417, L463** | moved | D-05 |
| the `undefined` fold L312-325 | **L325-338**, text equal | moved | D-10 |
| eval code's `arguments` L374-377 | **L396-399**, after 3a's route (L362) and `TryGetBlockScopedArguments` (L377) | moved | D-21 |
| with path L404-432 (L415-429), tail L434-454 | arguments under with **L437-451**, tail **L456-476** | moved | D-16, L3A-30 |
| `FastFunctionScope.cs` `GetVariable` L983-993 (the tiering flag) | **L988-998** (flag L997) | moved | D-07 |
| `argsList` `FastCompiler.cs` L162, L264-295 | constructor parameter only: signature **L131**, used L265-279, L288-296, L334, L359; `JSModuleContext.cs` L66-67, L1216, L1224 unchanged | moved | D-08 |
| eval callee `VisitCallExpression.cs` L88-128; L78; L178-191; with-callee L452-457, L466-490 | eval branch **L90-221** (callee L106-108, `VisitArguments(null)` **L110**, `ThisExpression` L193, `Call(DirectEvalMethod, 27 args)` L220); base "L78" is `VisitArguments`' `thisArg ??=` at L79; with-callee **L458-501** (eval excluded L465, `TryResolveEvalShadow(withCallee)` L467 since 3a, single probe L484-498) | moved | D-17 |
| `DirectEvalSupport.cs` L229 `compiled(new Arguments(@this ?? context))` | **L248**; Execute at L105/L115/L127; the compile at L245-247 inside `context.CompileDirectEvalCodeAt(...)` with a `new TransientCodeCache()` | moved | D-17, D-19 |
| `CreateFunction.cs` L571-572 (arrow captures with); `JSContext.cs` L1598-1622, L1600-1601 | **L599-600**; **L1632-1656, L1634-1635** (+34 from commit 1, text equal) | moved | D-21 |
| `VisitProgram.cs` L283-296; `VisitUnaryExpression.cs` L82-86; `SemanticModel.cs` L593, L1199-1201; `BridgeScopes.cs` (blob 5bf03ef9); `JSGlobal.cs` L145; `JSFunction.cs` L1338-1378 | unchanged | holds | D-22, D-23, D-09 |
| step c test `DeclarationDenseSourceTests` L35-103 | unchanged (blob 321eeeeb) | holds | D-27 |

### 2.2 Anchors changed, gone, new or in conflict, with the change to 3b's mechanisms

Each row gives the corrected anchor and the **smallest change that keeps design-3b's mechanism and the answers**
[S unless tagged]. The session point each rests on is in section 8.

| # | design-3b | At R2 [code] | Status | Change to 3b (section 8 point) |
|---|---|---|---|---|
| A-1 | 3.0/3.1: the constructor builds `MapNameReferences(ProgramNode tree, SemanticModel model)` beside 3a's map | 3a's walk runs inside `ParseProgram`'s lambda on the parse thread (`Parse.cs` L54-66; `MapResolutions(result.Tree, result.Model)` at L65); only `(program, Model, resolutions)` leave it; the constructor (`FastCompiler.cs` L192-201) never holds the tree; `MapResolutions`' reference callback (`Resolutions.cs` L107) already calls `model.Resolve` on every reference and `Keep` drops non-Dynamic answers (L119-120) (D-02, L3A-06) | changed | The map is filled in 3a's `MapResolutions` reference callback, one entry per reference answer, sorted there, carried in `ParseResolutions` (`Resolutions.cs` L77-88, a class in a file 3b declares) and copied by the constructor beside L200-201. One walk, no new model call, no new path (SP-1) |
| A-2 | 3.1: one `NameReference` per reference with `HasWithEntry`, `HasSloppyDirectEvalEntry`; "3a's lookup throws on any name that differs" | 3a keeps two dictionaries (`References`, `Bindings`) of Dynamic answers only; `TryGetFacts` (L268-286) misses on a mismatch whose name holds `:` (H-1, L279-283) and throws otherwise (L285); `ReferenceFacts` holds Name, Innermost, Entries (FunctionOffset, Kind, Reason), BindingFunctionOffset, HasSloppyDirectEvalEntry, FirstLowered; no fallback kind (D-03, L3A-07) | changed | 3b's entry is `(Offset, Name, Kind, FallbackKind, HasWithEntry)`; `HasSloppyDirectEvalEntry` is read from 3a's facts where 3a reads it, not copied; 3b's lookup is a binary search whose miss or mismatch reads "no answer" (no throw); 3a's dictionaries and their throwing lookup are untouched and are called only where 3a calls them, plus M5's widening (A-6) (SP-2) |
| A-3 | 3.1 risk 1: the duplicate-offset throw "carries" | 3a's `Keep` throws on collision only for Dynamic answers (L133-134); no run has exercised a throw over non-Dynamic references (D-04) | new | Kept over every reference (74a: "throwing on collision"), named in risk 1 and in the code review, and reached in the development checks (SP-3) |
| A-4 | 3.1 dispatch; risk 2 ("a Global answer differs from the base only where the walk found a host argument or a Script alias") | the dispatch is reached by a Script-level or program-arrow `arguments` at `VisitIdentifier` L311 (`VisitIdentifierReference`) and L417 and on the write, update and delete paths (`VisitAssignmentExpression` L219, L737; `InternalUpdateExpression` L80; `VisitUnaryExpression` L82), where the walk can find the root's materialised object: 3a's recorded base deviations R-3a-5 and R-3a-8 (117a amendment 4.4; (l)); top-level reads return at L453 (`MaterializeArgumentsBinding`) before the dispatch (D-06, CI-5, CI-7, CI-10, L3A-12) | conflict | **`arguments` keeps the base walk in the dispatch** (a name test at the dispatch's head, beside M5's): 3a's routes for it run first and its other reads and writes stay exactly as 3a recorded (R-3a-3, R-3a-5, R-3a-8 unmoved). This also keeps 123a's premise "all of them 3a's" (L3A-10) (SP-4) |
| A-5 | 3.3 M2: "`boundaries.Count != crossed.Count` throws ... as 3a's consistency check does" | 3a's check is `CheckCrossedBoundaries` (`Resolutions.cs` L293-317): inclusion always, the count only on a Complete chain (`complete: !outer.IsEvalShadow`); a Partial chain is left uncompared by design ((liii) SI-3) (D-13, L3A-11) | conflict | **M2 is 3a's `CheckCrossedBoundaries` as it stands; 3b writes no second count throw.** The section-17 ruling "M2 REVISE (kept)" is met by keeping 3a's check (SP-5) |
| A-6 | 3.3 M5: only `arguments` keeps a name test | `TryResolveEvalShadow` (`VisitIdentifier` L29) declines five names (L37-38); 3a's comment L27-28 keeps `arguments` out on purpose; its gate L41-42 calls 3a's throwing lookup; `CheckCrossedBoundaries` at L109; also called from the write paths `VisitAssignmentExpression` L206, L729 and the with-callee `VisitCallExpression` L467 (D-11, CI-13) | changed | Narrowed as designed (L37-38 keeps `arguments`; `this`, `super` dropped as never `Identifier` references, `eval` and `undefined` now take the gate). Risk 1 names the reach: references named `eval` or `undefined`, on reads and writes, now meet 3a's throwing lookup and `CheckCrossedBoundaries` (C-2's exposure widened, RB-6c's scan found no gated input there) (SP-6) |
| A-7 | 3.3 M8: the guard reads `reference.FallbackKind` | guard site `VisitIdentifier` L73-93 (`outer = v`; `outerIsGlobal` L90-92); 3a's `ReferenceFacts` has no fallback kind (`BindingFunctionOffset` only, L130-132) (D-14) | changed | `FallbackKind` read from 3b's map (one binary search per reference, design-3b 3.3's cost) (SP-7) |
| A-8 | 3.3/4 M1 RESTORE: remove the candidate's compiler-scope own-binding loop | no such loop at R2; `VisitIdentifier` L70-71 `if (withinBoundary) return false` is the base's own walk rule (D-12, L3A-11) | gone | M1 is met by not adding the loop; **L70-71 stays** (SP-8) |
| A-9 | 4 M4: reword "Design section 4a, the eval case" | no such comment under `C/` (git grep) (D-15) | gone | M4 moot (SP-8) |
| A-10 | 3.4 item 3 M3/M7 gate: "a `With` entry precedes, in the callee's `DynamicScopes`, the Parameters or Function scope of the function that owns `arguments`" | by 3a's `EntryReason` (`Resolutions.cs` L144-172) and rule (b) (`VisitCallExpression` L154-163) the owner's scope is an entry only where its own parameters or body hold a sloppy direct eval; in `3b-14` the eval stands in an arrow, so `f` has no entry and the gate as worded builds no plan [inference] (D-18) | changed | **Gate restated on offsets**: a plan is built where some `With` entry of the callee's answer has its statement offset (`DynamicEntry.FunctionOffset` of a `With` scope, `scopes[i].Node.Span.Offset`, `Resolutions.cs` L125 [code]) inside the owner function's node, the owner found by the scope walk and compared as `CheckCrossedBoundaries` L308 compares offsets; **and** no 3a binding of `arguments` (a holder cell or an arrow-boundary eval shadow, compile-time visible) stands in the compiler scopes from the call out to that with (CI-18). Otherwise no plan; eval code's `arguments` keeps the base route (SP-9) |
| A-11 | 3.4 item 3: the plan consults the with objects, "then the function's `arguments` binding" | 123a's overlay rule (`FastFunctionScope.cs` L723-732) keeps every eval shadow named `arguments` (holder cells, arrow-boundary shadows; `CreatedArguments` L1075-1133) out of the with and direct-eval overlays (D-20, CI-18, L3A-10) | new | After the with objects (innermost first), the plan falls back to `ResolveIdentifierWithoutWithScopes(arguments)`, the single-probe form at `VisitCallExpression` L498, which finds what eval code finds at 3a (SP-9) |
| A-12 | 3.4 item 3 hand-over: "a flag is passed through the eval compile's code cache" [open], `[ThreadStatic]` helpers | the eval compile runs inside `context.CompileDirectEvalCodeAt(...)` (a JSContext member, outside the folder) with a `TransientCodeCache` (L245-247); the parse runs on `SyntaxThread`'s thread (`Parse.cs` L54); `JSCode.Key` has no goal and no flag (SI-4) (D-19, L3A-16, CI-2) | conflict (cache) / new (thread) | **Run-time hand-over only** (design-3b's own `Condition(HasInheritedArgumentsPlan, ...)` form): the call site's emitted code stores its plan with a `DirectEvalSupport` helper in a `[ThreadStatic]` just before `Execute`; `Execute` takes it and holds it as the running plan around the run at L248 (restored in a `finally`); eval code's Inherited `arguments` reads it at run time. No compile-time flag, no cache key, no constructor read, no Execute signature change (CI-25) (SP-10) |
| A-13 | 3.5: `programAnnexBAliasNames` filled in the constructor by a pass over `model.Scopes` with 59b's walk "without its `arguments` filter" | absent at R2 (git grep). `ArgumentsAliasVarScopeOf` (`Resolutions.cs` L229-241) has no filter; the filter is `MapArgumentsAlias` L182; `MapArgumentsAlias` L179-224 already composes `DeclarationOf`/`AnnexBAlias`/var scope per `FunctionDeclaration` on the parse thread and tells Script from EvalCode by `FactsOf(varScope.Node).Kind` (L196-205) (D-22, L3A-13, CI-21) | changed | Filled in `MapResolutions`' declaration callback beside `MapArgumentsAlias`: every block function whose alias is `BlockFunctionAlias` and whose var scope (`ArgumentsAliasVarScopeOf`) is the Script scope gives its name; carried in `ParseResolutions`, copied by the constructor (SP-11) |
| A-14 | 3.5: "null in eval code (`isDirectEvalCompilation`, which an indirect eval sets too)" | since 114a the flag spans every compile made while eval code runs (Function constructor, host `evalScript`, tiering recompile, 114a-M4's module body), each parsed with the Eval goal; `VisitProgram` L283 makes no alias under it (`FastCompiler.cs` L159-168, L180-194) (L3A-14) | changed | The gate stands; the comment reads "every compile under the eval flag (114a)" in place of "Eval code (direct or indirect)" |
| A-15 | 3.1/8: `BridgeRequestFor` L126-146; 8: the 100a probe refused at `DirectEvalSupport.cs` L736-748 | both deleted (commit 1; commit 2): goals chosen at `Parse.cs` L40-52 and `FastCompiler.cs` L192-194; the 100a shape refused by the library's EA0007 (115a) (D-09, D-31, L3A-31) | gone | Re-cited; both claims stand (no dynamic-function goal requested; the probe still MATCHes) |
| A-16 | 3.6: 3a's "tail-call hold" | 124a's inner try/finally (`CreateFunction.cs` L475, L506-507; `HoldsFrameBindings` `Resolutions.cs` L526-531) (D-26, L3A-33, CI-19) | changed | 3.6 cites 124a's form; 3b adds no holder or frame |
| A-17 | risk 5: `FunctionFactsOf`'s throwing miss "reached at every plan" | `FunctionFactsOf` (`ModelFacts.cs` L346-353) throws on a miss; 3a already calls it for every sloppy function at creation (`CreateFunction.cs` L347) and every eval arrow (`VisitCallExpression` L162); every 3a step ran clean [records] (D-32, L3A-17) | new | Risk 5's miss lowered to "covered by 3a's own calls"; M7 RESTORE stands |
| A-18 | 5 R-3b-13: "`delete f` ... changes route ... to `DeleteIdentifier`" | at 3a a `GlobalValue` property binding is already excluded from the non-deletable false fold (`VisitUnaryExpression` L102-105) and ends at `DeleteIdentifier` (L108) (L3A-04) | changed | R-3b-13's delete clause dropped (a failed code reading); its read half stands |
| A-19 | 3.1 "a skipped side effect" (`HasOuterFunctionCaptures`) | holds at L988-998; the Script compiles the map serves also include the tiering recompile (`JSFunction.cs` L437), `JSShadowRealm.cs` L107, `JSContext.cs` L2788-2819, `V8Runtime.cs` L100-164 (D-07) | moved | Risk 2 names the tiering recompile and ShadowRealm |

### 2.3 3b's mechanisms after this amendment [S]

- **3.0 paths**: the six as declared (4.3).
- **3.1 map and dispatch**: the map rides `MapResolutions` (A-1, A-2); the dispatch on `NameReferenceOf` as designed,
  with `arguments` sent to the base walk at its head (A-4); "no answer" keeps the base walk; Global without storage is
  the run-time lookup; `IsHostArgumentName` reads the kept `argsList` field (D-08).
- **3.2 fold**: as designed (D-10).
- **3.3 `TryResolveEvalShadow`**: M1 met by absence, L70-71 kept (A-8); M2 is 3a's check (A-5); M5 narrowed (A-6); M8
  with `FallbackKind` from 3b's map and site (b) (A-7).
- **3.4 With entries**: item 1 as designed for every name but `arguments`, which stays 3a's route (D-16, L3A-08); item 2
  as designed (one `ResolveWithObject` probe replacing L106-108 for a callee with a `With` entry; only the argument
  list's `this` changes; Execute's `@this` at L248 never) (D-17); item 3 with the gate on offsets and 3a's bindings
  (A-10), the fallback (A-11), the run-time hand-over (A-12), M7's `FunctionFactsOf(owner)` (A-17). **3b's share of
  RS2** reads [inference, L3A-08]: the `With` entries of names other than `arguments`, the eval callee under `with`, and
  eval code's Inherited `arguments` (M3/M7); real 3a took the map half of every `With` entry and the `arguments`
  lowering under `with` (`VisitIdentifier` L362-366, `WithObjectLookupOr` L481-494).
- **3.5 the B-1c2s fix**: sites (a), (b), (c) as designed; the alias list from the model in the declaration callback
  (A-13); the eval-flag wording (A-14); R-3b-13's delete clause dropped (A-18).
- **3.6 kept**: as designed, with 124a's hold (A-16) and 123a's overlay (L3A-10).
- **Section 4 (M1-M8)**: M1 met by absence; M2 = 3a's check; M3 REVISE as A-10 to A-12; M4 moot; M5 RESTORE as A-6; M6
  as designed; M7 RESTORE (A-17); M8 REVISE as A-7.
- **Section 13 risks**: risk 1 adds the duplicate-offset throw over every reference (A-3), the `eval`/`undefined` reach
  of 3a's throwing lookup and boundary check on reads and writes (A-6), and compiler-made identifiers named `eval` or
  `undefined` at a real token's offset [inference]; risk 2 adds the tiering recompile and ShadowRealm (A-19) and states
  that `arguments` never reaches the dispatch (A-4); risk 5 reads A-10 to A-12 and A-17, with R-3b-14 (4.1).

## 3. The lost-3a assumptions that fail, re-derived

### 3.1 The list [records; code]

| # | design-3b assumed (lost 3a `efc1ecee` or its words) | Real 3a `5f29310f` | Re-derived |
|---|---|---|---|
| F-1 | the constructor holds the tree (3.1) | the walk is on the parse thread only (L3A-06) | A-1 |
| F-2 | one Dynamic dictionary; 3b's probe per reference (3.1, 3.3) | two maps; a throwing name check (L3A-07) | A-2 |
| F-3 | M2 is 3b's throw (3.3, 4) | M2 is 3a's `CheckCrossedBoundaries` (L3A-11) | A-5 |
| F-4 | a compiler-scope own-binding loop exists to remove (M1) | none (D-12) | A-8 |
| F-5 | the M4 comment exists (4) | none (D-15) | A-9 |
| F-6 | the owner's scope is a `DynamicScopes` entry wherever the gate needs it (3.4 item 3) | only where the owner holds its own sloppy direct eval (D-18) | A-10 |
| F-7 | a code-cache hand-over is possible (3.4 [open], summary L114) | the cache key has no flag (SI-4); a JSContext or RT route lies outside the folder (L3A-16, D-19) | A-12 |
| F-8 | "isDirectEvalCompilation" means eval code (3.5) | since 114a it spans every compile under the eval flag (L3A-14) | A-14 |
| F-9 | `3b-10` prints `5:number:false:number:number` at 3a (7.3, R-3b-8) | `6:function:true:function:function` at c3a-r/d L318 (`0503eee8`), = `$REF`, c2r, node, edition (L3A-01, D-24, CI-22) | 3.2 |
| F-10 | `delete f` of a bridge-only alias changes route at 3b (3.5, R-3b-13) | at 3a it already ends at `DeleteIdentifier` (L3A-04) | A-18 |
| F-11 | 3a's residuals are R-3a-1..4 and E-1..E-3 (5) | also R-3a-5..8, SI-3's limit, C-1/C-2, SI-4/SI-6, 125a's six admitted wrong answers (L3A-20) | 4.1 |
| F-12 | the base's with fallback overlay (3.4 item 1, 3.6) | 123a's overlay (L3A-10) | 2.3 |
| F-13 | 3a's tail-call hold is a rethrowing catch (3.6) | 124a's inner try/finally (L3A-33) | A-16 |
| F-14 | the judge's premises "restores 3a's forwarding with `outerIsGlobal` true" and "3a reads the property through JSContext's indexer" | both hold at real 3a: the forwarding at `VisitIdentifier` L90-92, L114-127; the 16 rows pass at c3a-r; `c3b3-01`..`08` equal the edition (L3A-18) | carried, re-cited |

Every design-3b mechanism name (`NameReference`, `NameReferenceOf`, `TryGetStorageByKind`, `IsHostArgumentName`,
`GlobalAnswerHasStorage`, `IsScriptAnnexBAliasName`, `BuildInheritedArgumentsPlan` and helpers) is absent at
`5f29310f` (git grep, L3A-18): each is built anew over 3a's code [code].

### 3.2 119a: the "3a (previous)" column for `3b-10`, with `c3b3-09`'s fields

119a directs this re-derivation, so writing the observed 3a values here is not a new reading made after runs were seen
[S, from 119a's words; L3A-01's alternative "EXPECT" is owner-reserved and not taken].

| Snippet (kind) | design-3b 3a / 3b | Observed at 3a [records: c3a-r/d] | node, edition | Re-derived 3b | Basis |
|---|---|---|---|---|---|
| `3b-10-alias-update-delete-under-function-eval` (DIAG) | `5:number:false:number:number` / same | L318 `6:function:true:function:function` (`0503eee8`), = `$REF`, c2r | `6:function:true:function:function` | **`6:function:true:function:function`, unmoved** | [inference] `f` in `g`/`h` answers Dynamic(SloppyDirectEval) with a Global fallback; site (a) finds `f` in the model's alias list and takes the walk to VisitProgram's property-backed binding, the binding 3a reads; that binding reads and writes through the JSContext indexer, which checks the direct-eval binding first, so `f++` updates the eval's `var f` (6); `delete f` of a `GlobalValue` binding ends at `DeleteIdentifier` (`VisitUnaryExpression` L102-108), `true` (L3A-01, CI-22, D-24) |
| `c3b3-09-alias-read-in-later-eval-diag` (DIAG) | `2:?:?` / `2:?:?` | L334 `2:2:1` (`c86a235d`), = `$REF`, c2r, c3a | `2:2:2` | **`2:2:1`, unmoved** | [inference] field 1 the fix's control; field 2 direct eval code's Inherited answer, the base walk; field 3 indirect eval code's Global answer under the eval flag (no alias list), the run-time lookup as at 3a (D-25, L3A-02). Field 3 is off the edition already at `$REF` |

**What this changes in design-3b** [S]:
- R-3b-8's "off the edition, kept at 3a's lowering" is **withdrawn**; `3b-10` is a control of site (a) at the edition's
  answer. design-3b 11's message clause "the update and delete forms of a Script alias in a function whose own direct
  eval declares the name, which keep commit 3a's lowering" is **dropped** (the message names no known wrong answer of
  that shape).
- `c3b3-09`'s value `2:2:1` is recorded beside R-3b-12 as "consistent with design-3b's 'second registered cell' key,
  present at the reference"; **no cause is attributed** (that reading is owner-reserved: Q-155-90).
- Both rows go into **3b's development expected file at a new path** (117a's pattern), kinds DIAG kept;
  `rb2c/snippets-3b/expected.tsv` and `expected-rows.tsv` are not edited (SP-13).

## 4. Carried items: placement, and what 3b then also changes

### 4.1 Placement [records; S]

| Item | Anchor at R2 [code] | Placement | Reason |
|---|---|---|---|
| 114a-M4 (118a) | `FastCompiler.cs` L180-194 (Eval goal ahead of `options.IsModule`, L193-194) | **later 3x**, not 3b | 3b's rows read each reference's answer, not the goal; the goal is chosen before any 3b code runs; reading the eval flag is not reading the goal. Reading recorded: 3b's lowering depends on the answer's kind, which the goal shapes, so M4's one file (`dynamic-import/usage-from-eval.js`, no gated input) lowers as eval code at 3b [inference] (CI-1, D-28, L3A-15) |
| SI-4 (118a) | `RT/JSCode.cs` L49-58 (key without goal) | later 3x, beside M4; a fix there is the owner's (77a) | 3b's hand-over is run-time only (A-12), so 3b never keys on it; direct eval compiles use the transient cache; the tiering gate's input (`HasOuterFunctionCaptures`) changes with 3b's skipped walk, not the recompile's goal (CI-2) |
| R-3a-1 (3a-18), E-2 | `VisitIdentifier` L106-107, L469-476; `CallFrames.cs` L512-529 | later engine work | unmoved: 3b's route for a Global-fallback Dynamic answer without storage is the run-time lookup, as 3a's (CI-3) |
| R-3a-2 (3a-24, 3a-37), E-3 | `CreateFunction.cs` L474-511; `Resolutions.cs` L526-531; admit L2318, L2324 | later engine work | 3b declares neither file; a drift is (lv) M-2's question (Q-155-89) (CI-4, CI-20) |
| R-3a-3 | eval top level `VisitIdentifier` L396-399; program scope L417, L311, `VisitAssignmentExpression` L219 | later 3x | unmoved by A-4's exclusion (CI-5) |
| R-3a-4 (i), (ii) | `Resolutions.cs` L431-506 `ArgumentsChain`, L508-520; `VisitIdentifier` L362-366 | later 3x (the commit that owns the `arguments` binding: FF3 / AB1's rest) | design-3a gives (i) to "RS2's With part (3b's)", but an `arguments` reference with 3a's entries returns at L362-366 before any 3b route; the remedy changes 3a's chain and check; no population reaches it [records: simulation]; **recorded as not taken by 3b** (CI-6, L3A-09; SP-16) |
| R-3a-5 | `VisitIdentifier` L453, `MaterializeArgumentsBinding` L522-566 | later 3x (FF3); base deviation ((l), 122a) | the top-level read returns before L463 (CI-7) |
| R-3a-6 (121a) | `BridgeScopes.cs` L27-30, L172, L188 | the first commit taking AB1's rest or the bridge's Annex B names; a bridge fix is the owner's | 3b reads only the model's Script aliases; **3b is not R-3a-6's commit** (D-30, CI-8, L3A-21) |
| R-3a-7 (3a-41) | `VisitBlock` L98-102 | later 3x (AB1's rest / FF4) | undeclared by 3b (CI-9) |
| R-3a-8 (M2 case (ii)) | `VisitIdentifier` L408-429, L417 | later 3x; base deviation | unmoved by A-4; under the not-taken alternative it would move `object` -> `number` with no snippet (CI-10, L3A-12) |
| SI-4, SI-6, C-2, SI-3 scan shapes | `VisitUnaryExpression` L67-84; `Resolutions.cs` L462-466, L448-454, L468-469, L368-404; `CreateFunction.cs` L348-352 | later 3x; carried on 3b's paper-check scan list unchanged | SI-4: unmoved, same call [code reading]; SI-6: not reached under A-4; C-2: exposure widened by M5 (A-6), RB-6c's scan found no gated input; SI-3: 3b changes neither chain nor check (CI-11..CI-14, L3A-28) |
| 123a overlay | `FastFunctionScope.cs` L710-742 (rule L732) | carried unchanged | 3b adds no `arguments` shadow (A-4, M5 keeps the name test), so "all of them 3a's" holds; M3's plan respects it (A-10, A-11) (CI-18, L3A-10) |
| 124a hold | `CreateFunction.cs` L474-511 | carried unchanged | every M3 plan call stands in a with body or a held arrow, so never a proper tail call [inference]; the with-callee `this` change rides the same `Arguments` on both of Execute's paths (`DirectEvalSupport` L131-141) (CI-19) |
| 125a's 29 rows, (lv) | admit L2304-L2332 | carried; predicted unmoved | a change of any one is a step-d STOP; a 3a-24/37 drift is Q-155-89 (CI-20) |
| RB-6b2 SI-1 comments ((liii)) | `Resolutions.cs` L288-292, L360-366 | **3b** (comment only) | (liii): "folded into any later remake made for another cause"; 3b is the next change of the file (CI-17) |
| S-3 (c) `EvalOptions`; SI-3 (b) "same list" comment | `DirectEvalSupport.cs` L606-611 (no reader by git grep), L156-162 | **3b** | "3b or a later cleanup" (3a amendment 3.1); 3b declares the file (3a's own SP-11 precedent: S-3 (a)/(b) deleted by 3a) (CI-24, L3A-32; SP-14) |
| `CaptureDirectEvalPrivateNames`, FF1's reference, jump fallbacks, Execute's parameters | `VisitCallExpression` L773-787, L111, L115, L209, L747-758; `FastCompiler.cs` L455-456, L565; `VisitBreakStatement` L17; `DirectEvalSupport` L105, L115, L127, L186, L467-470 | later 3x (PN1, FF1, TargetOf, the Execute-signature commit) | 3b does not change Execute's signature (A-12) (CI-25) |
| S-4 in the folder | `ForLoopPreparation.cs` L17 | later compiler-folder cleanup | undeclared by 3b (CI-16) |
| 120a's five comments | `AstVariableDeclaration.cs` L20, `AstMapVisitor.cs` L24, `BridgeTokens.cs` L29, `PortableCompiler.cs` L18, `Issue695Tests.cs` L33 | later cleanup after the commit-3 series (120a) | outside the folder (CI-15, D-29) |
| R-3b-12 (engine mirror) | `JSContext.cs` L699-743, L1625, L1656, L1667 | later engine work; a fix there is the owner's (83a) | live at `$REF` (c3b3-09 field 3) (CI-21) |
| E-1..E-3, F5, X4, R-3 (e), X3-K, X3-N, 125a's six wrong answers | `JSContext.cs` L699-743; `CallFrames.cs` L512-529; `JSFunction.cs` L1038-1055 | later engine work (77a, 103a) | 3b changes no engine file; the six are pinned by 125a's exact rows (CI-23, L3A-24) |
| F5 by name, Q-155-61 | - | carried by name, no snippet (104a) | (L3A-23) |
| NE1 | no `namedEvaluationNameByOffset` | later commits (R2's note) | (L3A-22) |
| Carry-forward 7 (parameterBindings part) | `CreateFunction.cs` L965-994; `DirectEvalSupport.cs` L467-470 | the records commit after 3b records the reading and discharges 7's part, beside (lviii)'s corrections | 3b changes no capture of parameter bindings (CI-26) |
| Carry-forward 35 | R2 README L1544-1548 | n+2b, with 125a's text and any 3b dated admission text | (lvii) OP-7 (CI-27) |
| R-3b-4, R-3b-2, R-3b-11 | - | as design-3b 5 (R-3b-4 carried to B-1c2b; the others by name) | unchanged |
| **R-3b-14 (new)** [inference] | M3's run-time half | recorded open with 3b | a `var arguments` declared at run time by an earlier direct eval in a frame inside the with, then read by a later eval under the same plan, would meet the with object first (an away answer); not visible at compile time, so A-10's stop does not catch it; scanned on paper before mk-tree (SP-25); *not taken*: consulting the direct-eval bindings before the with objects (what the overlay holds for `3b-14`'s captured `arguments` is not traced, and it could cancel the designed move) |

### 4.2 Code 3b then also changes [S]

- `Resolutions.cs`: the two SI-1 comment corrections (comment only).
- `DirectEvalSupport.cs`: `EvalOptions` and its doc comment deleted if still unread at mk-tree (git grep then); the
  "same list" sentence reworded to what the code does (an empty record for the outer eval program ahead of the outer's
  records; for strict outer code an empty chain that does not inherit) [code reading, CI-24].
- No other carried item adds code.

### 4.3 3b's declared paths, updated (design-3b 3.0 at R2) [S]

Six paths, all under `Broiler.JS/Broiler.JavaScript.Compiler/`, unchanged in number; their contents updated:

| File | Change at 3b |
|---|---|
| `Syntax/FastCompiler.Resolutions.cs` (3a's) | `ParseResolutions` gains the sorted reference-answer array and the Script alias names; `MapResolutions`' reference callback records every answer (A-1, A-2) and its declaration callback the alias names (A-13); `NameReferenceOf` (binary search, no throw); the SI-1 comments (4.2) |
| `Syntax/FastCompiler.ModelFacts.cs` | `IsScriptAnnexBAliasName` over the copied list, with the 114a wording (A-14) |
| `Expressions/FastCompiler.VisitIdentifier.cs` | the dispatch with `arguments` at its head (A-4); `TryGetStorageByKind`; `IsHostArgumentName`; `GlobalAnswerHasStorage`; the fold (3.2); M5 at L37-38, M8 at L73-93 (A-6, A-7); eval code's Inherited `arguments` as `Condition(...)` (A-12) |
| `Expressions/FastCompiler.VisitCallExpression.cs` | the eval callee with a `With` entry (L106-110); `BuildInheritedArgumentsPlan` with the restated gate (A-10) |
| `DirectEvalSupport.cs` | the plan's run-time half: store, take and hold the plan around L248, `ResolveInheritedArguments` with the A-11 fallback (A-12); 4.2's deletion and rewording |
| `FastCompiler.cs` | the constructor copies the map and the alias names beside L200-201; `argsList` kept as a field |

`Syntax/FastCompiler.Parse.cs` and `SharedTreeWalk.cs` stay undeclared (D-01). No Frontend, Parser, engine, runtime,
builder, test or project file changes (74a; 83a).

### 4.4 Statements the answers ask for [S]

- **118a**: 3b is **not** the first 3x commit whose rows read the compile's goal; 114a-M4 and SI-4 carry past 3b,
  unchanged, with the reading in 4.1.
- **120a**: the five comments stay through 3b.
- **121a**: 3b is not R-3a-6's commit; R-3b-13 (bridge admits, model refuses, Script level) is R-3a-6's kind and is
  named for the same commit (L3A-21).

## 5. The lost 3b's e-annexb-neg 16-row STOP: cause, and how the design now treats it

- **What happened** [records: L404 (B-1c2r close), L417-471 (Q-155-7 and 83a), L501-516 (the B-1c2s judge), L575-585
  (the writer)]: c3b2 (`940a72da` over the lost R2 `b5869e9b`, over the lost 3a `efc1ecee`) passed a, b, c, d and
  e-eval-neg; e-annexb-neg stopped on 16 rows: the 8
  `annexB/language/eval-code/direct/global-*-eval-global-existing-block-fn-update.js` files x original/terser,
  `passed -> failed` against the reference, commit 2 and 3a, away. e-class-neg was not started.
- **Its cause** (the judge, verbatim): "RS3's new lowering of a Script-level reference to a Script's Annex B alias. When
  the model answers such a reference Global, c3b2 no longer reads the alias's storage (`JSVariable.GlobalValue`, which
  is the global object's property). It now calls `JSContext.ResolveIdentifier`, which reads the engine's `globalVars`
  mirror before the property. In the 16 rows that mirror entry still holds "first declaration" after the global-level
  direct eval." Location "both": the compiler's trigger, the engine's stale entry (R-3b-12).
- **At commit 3a** [records: c3a-r/e-annexb-neg rows.tsv `b4c9c12e`, = `$REF`, c2r]: all 16 `passed` (L775/776,
  815/816, 855/856, 895/896, 935/936, 975/976, 1015/1016, 1055/1056), and so are the indirect twins and the other
  `existing-block-fn-update` rows. Real 3a has no dispatch: the Script-level `f` takes the base walk to VisitProgram's
  property-backed binding (`VisitProgram.cs` L283-296, unchanged) [code].
- **How the reconciled design treats it** [inference]: 3b's dispatch sends a Global (or Dynamic with a Global fallback)
  answer for a name in the Script alias list to that same walk (site (a)), keeps 3a's forwarding in `TryResolveEvalShadow`
  (site (b)) and keeps the fold's value (site (c)). The list comes from the model in `MapResolutions`' declaration
  callback (A-13): each of the 8 files' `f` is a Script-scope `BlockFunctionAlias` with no later lexical declaration
  (design-3b 9.5's scan; the writer: "Exactly 8 have a direct eval between the block function and the read, and they
  are the 8 failing files"). The Script's compile is not under the eval flag (the eval runs after it), so
  `IsScriptAnnexBAliasName` is on (A-14). A-4's `arguments` exclusion does not reach these files (their name is `f`).
  **Predicted: the 16 rows `passed`, unmoved against 3a and `$REF`.**
- **What would bring it back**: an alias list that misses these names (filled for `arguments` only, or a var-scope test
  that is not the Script scope), a site (a) gated on `IsStrictMode`, or a Global answer routed before site (a) is
  consulted. Each is a design deviation the code review checks before mk-tree [S]. Under v13 a recurrence reads
  `e-annexb-neg stop=32` (16 ref + 16 prev), a stop to the owner as Q-155-7 [records: spec 2.7].
- **What it leaves**: R-3b-12, the engine's mirror (later engine work; an outside fix is the owner's, 83a); R-3b-13's
  shape (`3b-17`), which no e-step file holds [records: RB-2c scan].

## 6. Predictions and the allow file against commit 3a

### 6.1 Per step [records for the 3a columns; inference for 3b]

| Step | Keys and 3a's rows | Predicted against 3a | Against `$REF` | Predicted SUMMARY |
|---|---|---|---|---|
| a | `a\|P\|`, `a\|K\|` (213926; c3a-r/a `f3242ad8`) | no move; 3b's new throws (A-3, A-6, A-17) never fire [inference]; a throw would be a K STOP no row can meet | 1374 NOTEs carried | `a stop=0 note=1374 rows=213926 rc=0` |
| b | dump, test (part D), part C two-field form (classify-prev(-k) header-only at c3a-r, `29f79a37`), partc (ref only: 699 P/dump, 673 K) | no move; closure suites pass; `IsHostArgumentName` has no gated reach | 700 NOTEs (incl. admit L2135, L2137) | `b stop=0 note=700 rows=107196 rc=0`, tests.rc 0 |
| c | 7552; prev `b1/c3a-r/c-35c/rows.tsv` (`94df923a`, = `$REF/c`); timing key L412 `['Passed']` | no move (sources hold no `Identifier` reference: r = 0, a = 0) | none | `c stop=0 note=0 rows=7552 rc=0`; 90a's case: 6.2 |
| d | vec 111377, probe 171, snippet 82, b1probe 86 (c3a-r/d `d64562be`) | the three designed snippet moves (6.3); everything else unmoved | 183 NOTEs carried | `d stop=6 note=183 rows=111716 rc=10` |
| e-eval-neg | 694 (`5321421e`; 660/34) | no move; `direct/global-env-rec-with.js` (L397/398) builds a plan whose eval code names no `arguments`; the 192 IA files refused by the library (115a) | equal | `stop=0 note=0`, 694 rows |
| e-annexb-neg | 2102 (`b4c9c12e`; 1999/99/4) | no move; the 16 rows `passed` (section 5); 3 `createdynfn-*-comment-params` files Static parameters; 32 files naming `undefined` in eval code keep the base fold | equal | `stop=0 note=0`, 2102 rows |
| e-class-neg | 5924 (`da520194`; 5144/747/33) | no move (strict class code; IA files early errors; 4 sloppy evals early errors) | equal | `stop=0 note=0`, 5924 rows |

3a's step-e scan list (SI-4, SI-6, C-2, SI-3 shapes) carries unchanged into 3b's paper check [S] (L3A-28).

### 6.2 Step c: 90a's count under (lvi) [records; S]

3b is among 90a's commits ("1 to 1c, 2, 3a and 3b"). A3_PREV is set, so by (lvi) a timing-only failure of
`DeclarationDenseSourceTests.ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount` gives **`c stop=2 note=0
rows=7552 rc=10`** (`cmd_stepc_class` `timing-only`: the key against `$REF`, "not in the list", and against
`c-35c`, "the new answer is not admitted against the reference"), the same-binary rerun into `c-35c` reads
`c-35c stop=0 note=0` rc 0, the stage continues, and 3b's label map takes `c -> c-35c`. Both takings failing
(`STEPC both-failed`) stops to the owner. Not `stop=1` ((lvi)'s recorded miscount). The margin at 3a was thin (c3a-r-c
8.3x 3755/450, rerun passed 13.341 s; c3a-c 14.965 s) [records]; A-1's single walk adds no per-node work there (D-27).

### 6.3 Step d [records; inference]

- **3b's 27** (c3a-r/d L309-L335; each = `$REF` and c2r): 25 of design-3b's 27 3a cells hold byte for byte; `3b-10`
  and `c3b3-09` as 3.2. **Three designed moves, all toward, node = edition**:
  - `3b-02-eval-call-under-with-this` L310 `false:undefined` (`10d7ff0d`) -> `true:fn` (`afa2b6db`) (3.4 item 2);
  - `3b-08-eval-declares-undefined` L316 `undefined` (`26bc4aa6`) -> `number` (`01e90b26`) (3.2 with M5, A-6);
  - `3b-14-arrow-eval-arguments-captured-with` L322 `object` (`80ab6190`) -> `number` (`0d996fd7`) **with A-10's
    restated gate**; with design-3b's literal gate no plan is built and it stays `object` (then `d stop=4`).
- `3b-17-bridge-only-alias-global-eval` (DIAG) L325 `function:2` (`f976bca2`): **unpredicted at 3b** (R-3b-13); the
  paper leans to a move (an away one if the stale mirror entry is read) [inference, low]; a move adds 2 STOP lines.
  SP-18 traces it before mk-tree.
- **3a's 51 and RB-1b's 4** (L258-L308, L336-L339): unmoved; **125a's 29** stay reference NOTEs (`exact:` at 3a's
  output), equal against 3a, no allow row (lv R-1); a change of one is a STOP against both; a 3a-24/3a-37 drift is
  Q-155-89. Spot reads: `3a-22` (plan built, no `arguments` in eval code), `3a-45`/`3a-46` (3a's `arguments` route
  first), `3a-47` (a `With` entry, the walk): unmoved.
- **d|vec and d|probe**: unmoved, including `ff5/0004` (L38178, admit 2149) and `V015-FF5` (L218, admit 2259), equal
  against 3a, no allow row.
- **d|b1probe** (99a, 105a; not judged in either loop): 85 MATCH plus `ff2-arrow-destructured` (`undefined`, read
  against `$REF` by 105a's list L10) at 3a; at 3b the same; `blockargs-arrow-non-simple-after` MATCH against its
  manifest (list L12); 3b's three probes MATCH; the 100a probe MATCHes by the library's EA0007 (115a).
- **Count**: `d stop=6 note=183 rows=111716 rc=10` (3 snippets x (ref + prev)); +2 per further snippet move (`3b-17`,
  any of 125a's 29); +1 per B-1 probe STOP. After an owner admission, a v13 list change and the three rows filed:
  `d stop=0 note=189`.

### 6.4 Admission status of each reference-side move [records: admit-v13.tsv `d38bb7a8`]

| Move at 3b | Admitted against `$REF`? | Allow row against 3a (98a) |
|---|---|---|
| a 1374; b 700 (part C K rows L2135, L2137); d 152 commit 1-2 rows; V015 (L2259); `ff5/0004` (L2149) | yes, unchanged since 3a | none (equal against 3a) |
| d 125a's 29 (L2304-L2332, global, `exact:`) | yes, at 3a's outputs | none while unchanged ((lv) R-1) |
| 79a's four window-1 rows | no row exists (89a; spec 2.1: no code path for window-1 keys; grep: no `w06`, `y03`, `w15`, `3b-` key) | moot |
| d `3b-02`, `3b-08`, `3b-14` | **no** (the list's only snippet rows are 125a's; 94a: "the list names no snippet") | none can be used (98a's first half fails); owner-reserved: Q-155-86 |
| d `3b-17`, if it moves | no | none (unpredicted: 98a's second half fails too); Q-155-87 |
| c the timing key on a fail-then-pass | no; counted by (lvi) | none; 90a governs |
| e any status move | no (no test262 path listed) | none |

### 6.5 The allow file against commit 3a (draft) [S]

`rb8/allow-prev-3b.tsv` (`bf149aa4`, the predictions reader's) is this amendment's draft, unchanged: **no data row**
(`load_allow` reads 0 rows); the three CONDITIONAL rows are `#` lines, previous answers copied from c3a-r/d L310, L316,
L322 (each = `$REF/d`'s same line and the RB-2c draft's previous field, its "b1/c3a/d" read as `b1/c3a-r/d`), new
answers the sha256 of v13's row text at design-3b 7.3's 3b values [records]. Its data part, as it would read if filed
after an owner admission (the leading `# ` removed):

```text
d	d|snippet|3b-02-eval-call-under-with-this	sha256:10d7ff0d2055949fe7a5aefded46b616eb60b649ca019af9053a2a144bce9986	sha256:afa2b6db1f4f7eb817e0321b1d241898f8e33c35c3a2b9dad86612b605da27d7	design-3b.md 7.3 (false:undefined -> true:fn; RS2 With: the eval callee with a With entry); previous b1/c3a-r/d/rows.tsv L310; admission: none yet (owner-reserved)
d	d|snippet|3b-08-eval-declares-undefined	sha256:26bc4aa6ddcb0afd86662d767c5b8d6de00ba2fd29dee7e69dfb65fca6caf100	sha256:01e90b26992ad93b07f1d5233f1c13eab438f0f5ffcf747eff423731bf1271da	design-3b.md 7.3 (undefined -> number; the fold read from the model, M5 restored, M6 revised); previous b1/c3a-r/d/rows.tsv L316; admission: none yet (owner-reserved)
d	d|snippet|3b-14-arrow-eval-arguments-captured-with	sha256:80ab619050d49be19ccfdd1ecc3b40552d418e89f926674eb57b94537ce5d976	sha256:0d996fd7bd37861dc65c1209e26363f9a053cecf771f383c435a629b5a26afc0	design-3b.md 7.3 (object -> number; RS2 With: eval code's Inherited arguments, M3, M7; gate as restated at RB-8, D-18); previous b1/c3a-r/d/rows.tsv L322; admission: none yet (owner-reserved)
```

Recommended (SP-19): the 0-row file is listed as `A3_ALLOW` before 3b's first launch. If the owner admits the three
after 3b has run, the rows go into a new allow file at a new commit folder ((xlix)), and `3b-14`'s new answer holds only
with A-10's gate.

## 7. 3b's development and compile check budget [records; S]

- **Spent for 3b: none** at the redo (the lost c3b-dev1..3 and c3b2-dev1..3 are not the redo's) [records].
- **Compile checks** (SP-22): (xli)(1)'s form as 3a's SP-20 took it: labels `c3b-compile-<k>`, **up to six**, a command
  file listed and HASHCHECKed before use, 0 build warnings (92a); a compile failure inside the declared paths is fixed
  and re-checked; a seventh is a stop to the session.
- **Development checks** (spec 5.1; design-3b 7.4): `b1/dev/c3b-dev1` (D1), then `c3b-dev2`, `c3b-dev3` after a
  revision, each compared with the previous by `devcmp-v13.py`'s substitutions; **up to three**; not CLEAN after the
  third is DEVSTOP_Q **Q-155-39**. CLEAN needs every DECISIVE and EXPECT row EQUAL, every B-1 probe MATCH (99a; 105a's
  list read as at 3a with `--commit-id 3b`), 0 exception lines, 0 build warnings; every DIAG row with exit not 0 is read
  by hand ((lii) V-1). `B1_DEV_SNIPPETS` is `b1/inputs/snippets-d-82` (4 + 51 + 27); `--b1-probes`
  `b1/inputs/b1probes-86`.
- **3b's development expected file** (SP-13), at a new path, listed before c3b-dev1: RB-1b's 4 and 3a's 51 rows as
  3a's development file (`b1/c3a/expected-snippets-3a-dev.tsv` `c23823b0`) and c3a-dev3 read them, each predicted
  unmoved; 3b's 27 from `snippets-3b/expected.tsv` with `3b-10` and `c3b3-09` at 3.2's values (DIAG), `3b-02`, `3b-08`,
  `3b-14` at their 3b values (DECISIVE), `3b-17` DIAG unpredicted.
- **The Modules tests** (design-3b 9.2's proposal, carried): `Broiler.JavaScript.Modules.Tests` run whole once inside
  one of 3b's development checks (the host-argument half has no gated reach).
- **3a's unspent checks** (compile 3 of 6) do not carry to 3b (3a's SP-26 precedent).
- **Before mk-tree**: this amendment reviewed and hashed; the design check of the candidate against it; the paper
  trace of `3b-17` (SP-18) and the scan of SP-25. A design deviation stops before mk-tree ((xxxii)/(xxxiii)).

## 8. Session points [S] (recommendation, and the alternative not taken)

| SP | Point | Recommendation | Not taken | Readers |
|---|---|---|---|---|
| SP-1 | where 3b's map is built | in `MapResolutions`' reference callback on the parse thread, carried by `ParseResolutions`, copied by the constructor (A-1) | a second `SharedTreeWalk.Visit` from `Parse.cs` L65 (a 7th path, a doubled walk on step c's thin margin); returning the tree from the parse (keeps a library node reachable) | D-02, L3A-06, D-27 |
| SP-2 | what 3b's entry holds | `(Offset, Name, Kind, FallbackKind, HasWithEntry)`, sorted array, no-throw lookup; Dynamic facts from 3a's maps only where 3a reads them (A-2) | design-3b's six-field struct (duplicates 3a's facts); widening 3a's `Keep` to every answer (changes the "miss reads not Dynamic" contract `TryResolveEvalShadow` L41 and `TryGetArgumentsRoute` L326 rely on) | D-03, L3A-07 |
| SP-3 | the duplicate-offset throw over every reference | kept (74a), in risk 1 and the review, reached in the development checks (A-3) | first entry wins without a throw | D-04 |
| SP-4 | `arguments` and the dispatch | `arguments` keeps the base walk at the dispatch's head; 3a's routes first (A-4) | let the dispatch reach it: R-3a-8 case (ii) moves `object` -> `number`, R-3a-5 splits (writes to the global, reads to the root object), unpredicted, no snippet; or `GlobalAnswerHasStorage` true for `arguments` where the walk finds a root or 3a binding | D-06, CI-5, CI-10, L3A-12 |
| SP-5 | M2 | 3a's `CheckCrossedBoundaries` as it stands; no second count throw (A-5) | the count throw (refuses Partial chains 3a compiles and runs; the widening (liii) did not take; needs a scan) | D-13, L3A-11 |
| SP-6 | M5 | narrowed to `arguments` as designed; risk 1 names the write paths and 3a's throwing lookup (A-6) | keep the five names (loses `3b-08`'s designed move) | D-11, CI-13 |
| SP-7 | M8's fallback kind | from 3b's map (A-7) | a fallback kind added to 3a's `ReferenceFacts` (duplicates the map) | D-14 |
| SP-8 | M1, M4 | recorded as met by absence and moot; `VisitIdentifier` L70-71 stays (A-8, A-9) | deleting L70-71 (departs the base outside 3b's rows); writing a new "Row RS2, the eval case" comment | D-12, D-15 |
| SP-9 | M3/M7's gate and fallback | gate on offsets plus no 3a `arguments` binding between call and with (A-10); fallback `ResolveIdentifierWithoutWithScopes(arguments)` (A-11); R-3b-14 recorded (4.1) | design-3b's wording (no plan for `3b-14`: its own designed move would not happen, `d stop=4`); compile-time `withBoundaries` between call and owner (blind to a captured with when the arrow is compiled); capturing the compile-time route's binding in the plan (needs its own derivation per 3a route) | D-18, D-20, CI-18 |
| SP-10 | M3's hand-over | run-time only: the call site stores the plan in a `[ThreadStatic]` through a `DirectEvalSupport` helper, `Execute` takes it and holds it around the run at L248 (restored in a `finally`); a direct eval made at eval code's own top level passes the running plan on, any other call sets its own or none [inference, risk 5, review]; no Execute signature change (A-12) | a compile-time flag set around L246-247 and read in the constructor before L192 (couples the compile to the plan; harmless only while the cache is transient); a JSContext member or code-cache key (outside the folder: owner-reserved under 83a/103a, not drafted as a question since nothing recommends it) | D-19, L3A-16, CI-2, CI-25 |
| SP-11 | the Script alias list | filled in `MapResolutions`' declaration callback for every name (A-13); the eval-flag wording (A-14) | design-3b's constructor pass over `model.Scopes` (works: the model is in hand at L192-198; a second traversal) | D-22, L3A-13, L3A-14, CI-21 |
| SP-12 | the alias scan | the list scan as sketched; the hash set stays with R-3b-4 (design-3b 3.5 (c)) | a hash set now (a performance change) | design-3b 6 |
| SP-13 | `3b-10`, `c3b3-09` (119a) | values of 3.2 in 3b's development expected file at a new path, kinds DIAG; R-3b-8's away clause, the message's update/delete clause and R-3b-13's delete clause withdrawn | EXPECT kinds (a kind set from values read after runs were seen: owner-reserved); leaving `c3b3-09`'s fields open (119a asks for them) | L3A-01, L3A-02, L3A-04, CI-22, D-24, D-25 |
| SP-14 | 3a's items placed "3b or a later cleanup" | taken in 3b: `EvalOptions` deleted if unread, the "same list" sentence reworded, the SI-1 comments corrected (4.2) | a later cleanup | CI-17, CI-24, L3A-32 |
| SP-15 | 118a | "3b is not the goal's commit"; M4 and SI-4 carried; the answer-kind reading recorded (4.1) | reading 3b's rows as the goal's (3b would take M4: a parse change outside its rows) | CI-1, D-28, L3A-15 |
| SP-16 | R-3a-4 (i) | not taken by 3b; placed with the later 3x commit owning the `arguments` binding | taking it in 3b with its own chain design and a new check | CI-6, L3A-09 |
| SP-17 | design-3b 5's residual table | rewritten as 4.1 (each 3a residual named, carried and unmoved; R-3b-14 added) | design-3b's "3a's residuals unchanged" row | L3A-20, CI-3..CI-14 |
| SP-18 | `3b-17` (R-3b-13) | a paper trace before mk-tree states its 3b answer; if the trace predicts a move, Q-155-87 is asked before mk-tree; if not, the PREDICTION line names the value or records the STOP risk | leaving it unpredicted into step d (a likely 2-line STOP and a retake) | CI-21, predictions 4.4.4 |
| SP-19 | the allow file | the 0-row draft (6.5) listed as `A3_ALLOW` before 3b's first launch | no `A3_ALLOW` (leaves the conditional rows unhashed); filing the three rows now (unusable under 98a) | predictions S-1 |
| SP-20 | PREDICTION lines | c: "stop=0; on 90a's fail-then-pass stop=2, the timing key only, against `$REF` and `b1/c3a-r/c-35c`; c-35c stop=0"; d: "stop=6 note=183: 3b-02, 3b-08, 3b-14 x (ref, prev); 3b-17 unpredicted (+2 if it moves); 125a's 29 as reference NOTEs, equal against 3a"; each stamped before its launch's first V13CHECK ((lvi) SI-3) | `stop=1`; design-3b's uncounted "3 move toward" | predictions S-4, S-5, L3A-25, L3A-27 |
| SP-21 | the e steps after step d's predicted stop | taken in the same launch (spec 2.7 leaves it to the brief), so Q-155-7 at d carries the e-step answers and the lost 3b's e-annexb risk is read at once | ending the launch at d, as RB-6c did under 101a (three steps cheaper; the e-annexb reading waits for the retake) | predictions S-6 |
| SP-22 | the check budget | section 7: compile up to six, development up to three (Q-155-39), the Modules tests once, 3a's unspent not carried | one compile check folded into each development check's build; carrying 3a's unspent checks | 3a amendment 5, SP-20/26 |
| SP-23 | staging | RB-9: candidate o3b over R2, design check before mk-tree, compile and development checks, three review lenses, fixer, verifier, no gated step; then RB-10: the allow file, the seven gated steps, the stop or commit-candidate; this amendment reviewed and hashed before RB-9 ((xlix)'s RB-6b/RB-6c split) | one stage for candidate and gated steps | (xlix) |
| SP-24 | asking Q-155-86 | not asked before 3b's launch: 94a already orders the stop and the owner's question then (as Q-155-7); drafted for the session to ask if it prefers to settle 79a's form against 101a's first | asking it before RB-9 | predictions O-1 |
| SP-25 | paper scan before mk-tree | the gated populations scanned for: CI-18's shape (a 3a `arguments` binding between a with and a direct eval inside one owner function) and R-3b-14's (an eval-declared `var arguments` in a frame inside the with, read by a later eval); a hit is predicted by row or comes back; 3a's step-e scan list carried | no scan (relies on the review) | CI-18, L3A-28 |
| SP-26 | risks (design-3b 13) | updated as 2.3's last bullet | design-3b's list as written | D-04, D-07, D-11, D-32 |

## 9. Owner-reserved points, drafted from NEXT_Q Q-155-86 (nothing asked or decided)

Numbered in the order the session would meet them. **None is recommended for asking now**: Q-155-87 only if SP-18's
trace predicts a move; Q-155-86 only if the session chooses (SP-24); Q-155-88 only if the session wants run evidence for
SP-9; Q-155-89 only on a drift; Q-155-90 not at all unless a later step depends on it. NEXT_Q stays **Q-155-86** until
the session asks. The not-taken alternatives of SP-10 (a JSContext or code-cache route) and of 4.1's R-3a-6, R-3b-12,
SI-4 and E-1..E-3 rows (fixes outside the compiler folder) are owner-reserved too; no question is drafted for them
because no recommendation here leads to them [S].

### Q-155-86: how 3b's three designed snippet moves are admitted

- **Seen** [records]: c3a-r/d L310, L316, L322 (= `$REF`) print `false:undefined`, `undefined`, `object` for `3b-02`,
  `3b-08`, `3b-14`; design-3b 7.3 and this amendment (A-10) predict `true:fn`, `number`, `number`, each the edition's
  and node's. `admit-v13.tsv` (`d38bb7a8`) admits no 3b snippet. 79a admitted the lost 3b's toward moves by row before
  it ran; 89a records 79a's rows as not read; 101a ("Ask at the stop") and 125a ("Admit all 29, retake") governed 3a.
  Readers: predictions O-1, 6.4.
- **Why it is the owner's**: it changes what the v13 list admits (a frozen file) and chooses between two owner
  precedents.
- **Question** (as it would be asked): "Commit 3b's reconciled design moves three step-d snippets, each toward the
  edition and equal to node: 3b-02 (an eval method a with object supplies gets that object as this) false:undefined
  to true:fn; 3b-08 (a function whose own direct eval declares var undefined) undefined to number; 3b-14 (an arrow made
  under a with reads arguments in its direct eval) object to number. Commit 3a's records confirm the three previous
  answers. No list row admits a 3b snippet, so under 98a no allow row can admit them and step d would stop on 6 lines.
  For the lost 3b, 79a admitted its toward moves by row before it ran; for 3a, 101a asked at the stop and 125a admitted
  29 and retook all seven steps. How should 3b's three be handled?"
- **Options**:
  1. **"Ask at the stop (Recommended)"**: 3b runs with the 0-row allow file, stops at step d on the three (and on any
     other move), and Q-155-7 carries the observed answers; a dated text, a v13 list change and a retake at a new
     commit folder follow, as 125a. *Costs*: a full retake of the seven steps; the admission reads observed outputs,
     not designed ones, and `3b-14`'s dependence on A-10's gate is shown by the run.
  2. **"Admit the three by row now"**: a dated text and a v13 list change before 3b's first launch admit the three at
     the designed sums; the allow file carries the three rows; 3b runs once; any other answer, or one of these at
     another sum, stops (79a's form). *Costs*: departs from 101a's form; admits `3b-14`'s value before the gate that
     produces it has run; a v13 paper stage before RB-10.
  3. **"Hold 3b for a redesign"**. *Costs*: blocks every later commit.
- **Blocks**: RB-10's allow file only under option 2; nothing of RB-9.

### Q-155-87: snippet 3b-17 and R-3b-13's remedy (asked only if SP-18's trace predicts a move)

- **Seen** [records; inference]: `3b-17-bridge-only-alias-global-eval` prints `function:2` at `$REF`, c2r and c3a-r
  (L325, `f976bca2`), as node and the edition. At 3b its Global answer is not in the model's alias list (the model
  refuses the alias; the bridge admits it), so it takes `ResolveIdentifier`, which reads the engine's `globalVars`
  mirror first; `c3b3-09` field 3 (`1` at `$REF`) shows that mirror can hold an older function after a global-level
  direct eval. design-3b 3.5 named the remedy it did not take: `GlobalAnswerHasStorage` true also where the walk finds
  VisitProgram's Annex B binding. Readers: CI-21, predictions O-2.
- **Why it is the owner's**: the remedy reads the bridge's Annex B list through VisitProgram, which reads 53b ("read the
  model's answer") differently.
- **Question**: "Commit 3b sends a global name to the run-time lookup unless the compiler holds its binding; a Script's
  Annex B alias keeps its storage when the semantic model lists it (answer 53b). One shape, an alias the parser bridge
  admits and the model refuses (a later let f in an enclosing block), then a global-level direct eval, prints
  function:2 at 3a and at the edition; at 3b the paper trace predicts <the traced answer>, a move away from the edition
  that would stop step d. Keeping 3a's read means also keeping the binding VisitProgram made from the bridge's list.
  How should 3b treat this shape?"
- **Options**:
  1. **"Model only; record and admit at the stop (Recommended)"**: 3b keeps design-3b's model-only list (53b as read);
     `3b-17`'s move is predicted by row in the PREDICTION line and stops step d with the three, carried by Q-155-7 as a
     known wrong answer (125a's form for an away move); R-3b-13 is named for R-3a-6's commit (121a). *Costs*: a second
     admission of a known wrong answer; no gated test reaches the shape.
  2. **"Keep 3a's read for bridge aliases"**: `GlobalAnswerHasStorage` also true where the walk finds VisitProgram's
     Annex B binding; `3b-17` predicted unmoved. *Costs*: reads the bridge's list at Script level, against 53b's
     model-only reading; departs from the B-1c2s judge's sketch; a reviewed amendment before mk-tree.
  3. **"Fix the bridge first"**: the bridge refuses what the model refuses (Parser/Bridge, outside the folder),
     with R-3a-6. *Costs*: a change outside the compiler folder before 3b; new predictions for the bridge's users.
- **Blocks**: 3b's mk-tree (option 2 changes site (a)); RB-10's PREDICTION line.

### Q-155-88: run evidence for M3's restated gate (asked only if the session wants it)

- **Seen** [code; inference]: A-10 and A-11 restate M3/M7's gate (offsets; no 3a `arguments` binding between call and
  with) and its fallback (`ResolveIdentifierWithoutWithScopes`) under 123a's overlay rule; no snippet holds a holder or
  arrow-boundary `arguments` binding inside a with above a direct eval, nor R-3b-14's eval-declared `arguments`; the
  step-d snippet set (`snippets-d-82`) is hashed and was run at RB-4 (94a). Readers: D-20, CI-18.
- **Why it is the owner's**: a new step-d snippet, or a development-only twin, changes what a step or a check compares
  (94a, 89a).
- **Question**: "Commit 3b's inherited-arguments plan (eval code's arguments under a with inside the function that owns
  arguments) is restated so that a commit-3a binding of arguments between the call and the with stops the plan, and
  falls back to the with-free lookup. No step-d snippet holds that shape, and none holds an eval-declared var arguments
  between them. The recommended route checks the shapes by a paper scan of the gated populations. Should 3b add a
  snippet for them?"
- **Options**:
  1. **"Paper scan, no snippet (Recommended)"**: SP-25's scan before mk-tree; a hit is predicted by row or comes back;
     the snippet set stays as hashed. *Costs*: the gate's two new conditions have no run evidence.
  2. **"Development-only twins"**: two snippets run in 3b's development checks only, never at step d. *Costs*: departs
     from 94a (snippets run at every step d), as Q-155-61's option 3 would have.
  3. **"Add step-d snippets"**: two snippets added to step d before RB-10, with `$REF` and 3a answers taken first.
     *Costs*: changes step d's set after RB-4; a v13 and inputs paper stage; reference answers for new snippets read at
     3b's stage.
- **Blocks**: nothing under option 1; RB-9's development expected file under options 2 and 3.

### Q-155-89: a 3a-24 / 3a-37 drift at 3b (asked only if it occurs; (lv) M-2)

- **Seen** (conditional): `3a-24` and `3a-37` print a stack-depth-dependent `RangeError` (R-3a-2, 124a), admitted by
  125a as exact rows (admit L2318, L2324). (lv) M-2: "a 3a-24/3a-37 drift at a later commit (3b or later) is an
  unpredicted step-d STOP and goes to the owner as a new question then". 3b predicts both unmoved [inference: 3b
  declares neither `CreateFunction.cs` nor the hold predicate]. Readers: CI-4, CI-20, predictions O-3.
- **Why it is the owner's**: (lv) M-2 sends it to the owner.
- **Question** (filled with the observed outputs if it occurs): "At commit 3b's step d, snippet <3a-24|3a-37> printed
  <observed> where 125a admitted <admitted>; its output depends on the stack depth at which deep tail recursion in a
  held frame gives RangeError (R-3a-2, a known wrong answer). 3b changes neither the frame hold nor the recursion's
  path on paper. How should 3b proceed?"
- **Options**:
  1. **"Admit the drifted output, retake (Recommended)"**: a dated text admits the observed sum beside 125a's, a v13
     list change, and 3b's steps retaken at a new commit folder (125a's form). *Costs*: a retake; a second admission
     of the same known wrong answer.
  2. **"Trace first"**: a paper trace of why the depth moved before any admission. *Costs*: a paper stage; the cause
     may lie in the host, outside the folder.
  3. **"Hold 3b"**. *Costs*: blocks later commits.
- **Blocks**: 3b's commit, once it occurs.

### Q-155-90: reading c3b3-09's field 3 as R-3b-12's cause (not recommended for asking)

- **Seen** [records]: `c3b3-09` prints `2:2:1` at `$REF`, c2r, c3a and c3a-r (`c86a235d`); design-3b's discriminator
  key reads `2:2:1` as "a second registered cell". Readers: L3A-03, predictions O-4.
- **Why it is the owner's**: a reading made after runs were seen, bearing on an engine fix outside the folder (83a).
- **Question**: "Snippet c3b3-09 reads 2:2:1 at the reference and every commit to 3a, which design-3b's key reads as a
  second registered cell for a Script alias after a global-level direct eval (R-3b-12, the engine's global mirror).
  No 3b step depends on its cause. Should it be read as R-3b-12's cause?"
- **Options**:
  1. **"Record only (Recommended)"**: the value stands beside R-3b-12 as "consistent with the second-cell key; present
     at the reference"; no cause is decided; later engine work reads it. *Costs*: none for 3b.
  2. **"Read it as the cause"**: R-3b-12 recorded as a base engine fact with that cause. *Costs*: a reading after runs
     were seen with no trace behind it.
  3. **"Trace the engine now"**: a paper trace of `JSContext`'s mirror. *Costs*: a stage outside 3b's rows.
- **Blocks**: nothing of 3b.

## 10. What this text does not do [S]

- It edits no file but its own and `rb8/MANIFEST.sha256`; design-3b.md, its package, the readers' files, the records,
  `plan.md`, v13 and every gated record are unchanged.
- It asks, admits or decides nothing; every owner-reserved point is in section 9.
- It writes no code: the sketches' forms stand as design-3b gives them, with sections 2 and 4's changes.
- It does not change `snippets-3b/expected.tsv`, `expected-rows.tsv` or any step-d input.
