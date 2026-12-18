{
  "summary": "RB-8 (paper only): reconcile design-3b with the code at R2 (real commit 3a), fold carried items (118a M4/SI-4, 119a 3b-10, R-3a residuals, 120a, 90a count), re-derive 3b predictions and allow file vs commit 3a with key-form check; dated amendment; review; fix; verify",
  "agentCount": 10,
  "logs": [],
  "result": {
    "reads": [
      {
        "key": "design-to-code",
        "summary": "RB-8 design-to-code (paper only) is written to /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/design-to-code.md (sha256 8a8995ad..., 377 lines). Read-only git copies of every cited file at 783e5759 and R2 are under rb8/read/, mode 0444, with SHA256SUMS (41 entries).\n\nNothing ran apart from read-only git and one python3 -I sum comparison. That comparison read b1/c3a-r/d/rows.tsv against rb2c expected-rows.tsv and wrote nothing.\n\ndesign-3b's six declared paths hold at R2. Five of them are 3a paths; DirectEvalSupport.cs was changed only by commits 1-2. No seventh path is needed if 3b's name-reference map and Script alias list are filled inside 3a's MapResolutions walk (D-02, D-22).\n\nThe main differences from the code:\n- **Map placement (D-02, changed).** 3a's walk runs inside ParseProgram on the parse thread, so the constructor never holds the library tree. design-3b's constructor-built MapNameReferences(tree, model) cannot be built as written.\n- **M2 (D-13, conflict).** 3a's CheckCrossedBoundaries already is the consistency check. It compares counts only on Complete chains, so a plain Count throw would refuse the Partial chains (liii) left uncompared.\n- **M8 (D-14, changed).** 3a's ReferenceFacts holds no fallback kind; the guard must read it from 3b's map.\n- **M3/M7 gate (D-18, changed).** As worded (\"a With entry precedes the owner's scope in DynamicScopes\"), the gate builds no plan for the designed move 3b-14, because the owner function has no own sloppy direct eval entry. Restate it on offsets.\n- **M3 hand-over (D-19, new).** It must stay a [ThreadStatic] in DirectEvalSupport, read on the calling thread. A JSContext or code-cache route is outside the folder.\n- **M3 fallback (D-20, new).** 123a's overlay rule keeps holder and arrow `arguments` shadows out of the overlays. Recommend ResolveIdentifierWithoutWithScopes as the fallback.\n- **Dispatch reaches Script-level `arguments` (D-06, conflict).** At VisitIdentifier L311/L417 and on the write, update and delete paths, the dispatch would remove R-3a-8's arrow read and split R-3a-5, unpredicted. Recommend `arguments` keeps the base walk.\n- **M5 (D-11, changed reach).** Narrowing the name test sends `eval` and `undefined` through 3a's throwing lookup and boundary check, on reads and writes.\n- **Nothing to do for M1 and M4 (D-12, D-15).** The lost candidate's loop and comment do not exist at R2.\n\nAt real 3a (c3a-r), 3b-10 reads 6:function:true:function:function, the edition's answer, so R-3b-8's premise is wrong (D-24). c3b3-09 reads 2:2:1 (D-25). Both columns are carried under 119a. The three designed moves' previous answers (3b-02, -08, -14) and 3b-17's hold at c3a-r.\n\n118a: 3b is not the first 3x commit whose rows read the compile's goal, so 114a-M4 and SI-4 carry past 3b (D-28). 121a: 3b is not R-3a-6's commit (D-30).\n\nLine moves are recorded for every anchor; every out-of-folder anchor's blob is unchanged. Owner-reserved points arise only as the not-taken alternatives of D-19 and D-30 (fixes outside the compiler folder). NEXT_Q stays Q-155-86; nothing was asked.",
        "items": [
          {
            "id": "D-01",
            "design_ref": "design-3b 3.0 (declared files)",
            "design_assumed": "Six declared paths: Syntax/FastCompiler.Resolutions.cs (3a's), Syntax/FastCompiler.ModelFacts.cs, Expressions/FastCompiler.VisitIdentifier.cs, Expressions/FastCompiler.VisitCallExpression.cs, DirectEvalSupport.cs, FastCompiler.cs; no caller file changes",
            "at_r2": "All six exist; five are 3a paths, DirectEvalSupport.cs changed by commits 1-2 only (837->650 lines). Parse.cs and SharedTreeWalk.cs are 3a's and undeclared by 3b",
            "status": "holds",
            "consequence": "The declared list holds provided the map and alias list ride 3a's MapResolutions (D-02, D-22); no 7th path",
            "owner_reserved": false,
            "recommendation": "Keep the six paths. Not taken: declare Syntax/FastCompiler.Parse.cs for a second walk"
          },
          {
            "id": "D-02",
            "design_ref": "design-3b 3.0 FastCompiler.cs row; 3.1 MapNameReferences sketch",
            "design_assumed": "The constructor maps every Identifier reference beside 3a's map before the model is dropped, via MapNameReferences(ProgramNode tree, SemanticModel model) { SharedTreeWalk.Visit(...); Array.Sort }",
            "at_r2": "3a's walk runs inside ParseProgram on the parse thread (Parse.cs L54-66, MapResolutions(result.Tree, result.Model) at L65); only (program, Model, resolutions) leave (L37, L66); the constructor (FastCompiler.cs L192-201) never holds the library tree. MapResolutions' reference callback (Resolutions.cs L107) already calls model.Resolve for every reference and discards non-Dynamic answers (L119-120)",
            "status": "changed",
            "consequence": "3b's map cannot be built in the constructor from the tree as designed; it must be filled during the parse",
            "owner_reserved": false,
            "recommendation": "Extend MapResolutions: keep one compact NameReference per answer in ParseResolutions, copied by the constructor beside L200-201 (one walk, no new path, no new model call). Not taken: a second SharedTreeWalk.Visit from Parse.cs L65 (7th path, doubles the walk) or returning the tree from the parse (keeps a library node reachable)"
          },
          {
            "id": "D-03",
            "design_ref": "design-3b 3.1 (the map; 3b departs from 3a's lookup rule)",
            "design_assumed": "3a's lookup throws on any name that differs from the entry's; 3b's NameReference (Kind, FallbackKind, HasWithEntry) beside 3a's Dynamic dictionary",
            "at_r2": "Resolutions.cs L15-16 Dictionary<int,ReferenceFacts> for Dynamic answers only (L119-120); TryGetFacts L268-286: a mismatch whose name holds ':' misses (H-1, L279-283), any other throws (L285); ReferenceFacts L30-68 holds Name, Innermost, ordered Entries (FunctionOffset, Kind, Reason), BindingFunctionOffset, HasSloppyDirectEvalEntry, FirstLowered, and no fallback kind",
            "status": "holds",
            "consequence": "3b's NameReference is new data, not a copy; two mismatch rules coexist, one per map; the design's description of 3a's rule needs L276-285's exact form",
            "owner_reserved": false,
            "recommendation": "3b's sorted array and binary search as designed, 3a's dictionary untouched; cite L276-285. Not taken: widen 3a's Keep to every answer (changes the 'miss reads not Dynamic' contract that TryResolveEvalShadow L41 and TryGetArgumentsRoute L326 read)"
          },
          {
            "id": "D-04",
            "design_ref": "design-3b 3.1 (a second entry at one offset throws); risk 1",
            "design_assumed": "The duplicate-offset throw carries from 3a's design to every reference",
            "at_r2": "3a's Keep throws on collision only for Dynamic answers (Resolutions.cs L133-134); no gated run has exercised the throw over non-Dynamic Identifier references",
            "status": "new",
            "consequence": "3b's throw is the first over every reference; no evidence yet that non-Dynamic references never share an offset",
            "owner_reserved": false,
            "recommendation": "Keep the throw (74a's 'throwing on collision'), name it in risk 1 and the code review, reach it in the development checks. Not taken: first-entry-wins without a throw"
          },
          {
            "id": "D-05",
            "design_ref": "design-3b 3.1 dispatch; 3.0 caller list; 2 rows table (VisitIdentifier L263-288)",
            "design_assumed": "TryGetStaticIdentifierVariable at VisitIdentifier.cs L263-288, body L265-287; 17 callers at the listed lines; signature unchanged so no caller file changes",
            "at_r2": "L276-301, body L278-300, text equal (3a added L14-43 above). Callers: CreateMemberExpression L37/L59, NumericSpeculation L565/L777, VisitBinaryExpression L407, VisitUnaryExpression L82, InternalUpdateExpression L80, VisitVariableDeclaration L110 hold; VisitAssignmentExpression L210/L716 -> L219/L737; VisitCallExpression L105/L457 -> L106/L466; VisitIdentifier L298/L304/L322/L395/L441 -> L311/L317/L335/L417/L463. Every caller treats false and (true,null) alike. 3a's arguments routes (VisitIdentifier L362; VisitAssignmentExpression L195-199, L720) precede the dispatch",
            "status": "moved",
            "consequence": "The dispatch drops in as designed; for Dynamic `arguments` with a lowered entry 3a's routes decide first",
            "owner_reserved": false,
            "recommendation": "As designed, re-cited. Not taken: none"
          },
          {
            "id": "D-06",
            "design_ref": "design-3b 3.1 dispatch (Global answer: run-time lookup unless GlobalAnswerHasStorage)",
            "design_assumed": "A Global answer differs from the base only where the base walk found a host argument or Script alias (risk 2)",
            "at_r2": "The dispatch is reached for a Script-level `arguments` at VisitIdentifier L311 and L417 (program-scope arrow) and the write/update/delete paths (VisitAssignmentExpression L219, L737; InternalUpdateExpression L80; VisitUnaryExpression L82), where the walk can find the root's materialised object: 3a's recorded base deviations R-3a-5 and R-3a-8 (117a amendment 4.4); top-level reads go L453 MaterializeArgumentsBinding without the dispatch",
            "status": "conflict",
            "consequence": "With a Global (or Dynamic-Global-fallback) answer 3b would take the run-time lookup: R-3a-8's arrow read moves (toward, unpredicted, no snippet) and R-3a-5 splits (writes/updates/deletes to the global, reads to the root object); 3a-10 and 3a-21 stay unmoved [inference]",
            "owner_reserved": false,
            "recommendation": "`arguments` keeps the base walk in the dispatch (a name test beside M5's), leaving R-3a-5/R-3a-8 exactly as 3a recorded and `arguments` to 3a's routes. Not taken: let the dispatch reach it and predict the moves after a paper scan of every gated population"
          },
          {
            "id": "D-07",
            "design_ref": "design-3b 3.1 skipped side effect; risk 2",
            "design_assumed": "FastFunctionScope.cs L983-993 sets RootScope.HasOuterFunctionCaptures (tiering gate); 3b skips the walk for a Global answer without storage",
            "at_r2": "L988-998, text equal. Other Script compiles the map serves, unchanged: tiering recompile JSFunction.cs L437, JSShadowRealm.cs L107, JSContext.cs L2788-2819, V8Runtime.cs L100-164",
            "status": "moved",
            "consequence": "Claim holds; the tiering recompile is a Script compile of a function's wrapped source whose Global answers skip the walk and the flag",
            "owner_reserved": false,
            "recommendation": "Name the tiering recompile and ShadowRealm in risk 2. Not taken: none"
          },
          {
            "id": "D-08",
            "design_ref": "design-3b 3.0/3.1 argsList (FastCompiler.cs L162, L264-295; JSModuleContext.cs L66-67, L1216, L1224)",
            "design_assumed": "argsList is a constructor parameter only; 3b keeps it as a field for IsHostArgumentName",
            "at_r2": "Still a parameter only: FastCompiler.cs L131 (signature), used L265-279, L288-296, L334, L359; JSModuleContext anchors hold (blob 8ec871af both)",
            "status": "moved",
            "consequence": "3b's field still needed; FastCompiler.cs stays declared",
            "owner_reserved": false,
            "recommendation": "The field as designed. Not taken: none"
          },
          {
            "id": "D-09",
            "design_ref": "design-3b 3.1 (BridgeRequestFor L126-146; JSFunction.cs L1338-1378; SemanticModel L1270-1275)",
            "design_assumed": "The compiler requests only Script, Module and Eval goals (BridgeRequestFor); CreateDynamicFunction passes no argsList",
            "at_r2": "BridgeRequestFor deleted at commit 1; goals chosen in Parse.cs L40-52 (BridgeGoal Module/Eval/Script) and FastCompiler.cs L192-194; JSFunction.cs unchanged, L1377 CoreScript.Compile with no argsList; SemanticModel.cs unchanged (L1268-1276)",
            "status": "gone",
            "consequence": "Anchor gone, claim holds: 3b-09 and the Function-constructor probe stay Static-parameter controls",
            "owner_reserved": false,
            "recommendation": "Re-cite to Parse.cs L43-48. Not taken: none"
          },
          {
            "id": "D-10",
            "design_ref": "design-3b 3.2 (the undefined fold, VisitIdentifier L312-325)",
            "design_assumed": "Base fold by binding presence at L312-325; directEvalBindingNames serves hoisting only",
            "at_r2": "L325-338, text equal, untouched by 3a; directEvalBindingNames read only at VisitBlock L212, VisitProgram L462, VisitSwitchStatement L70",
            "status": "moved",
            "consequence": "The fold's change lands as designed",
            "owner_reserved": false,
            "recommendation": "As designed, re-cited. Not taken: none"
          },
          {
            "id": "D-11",
            "design_ref": "design-3b 3.3 M5 (name test narrowed to arguments)",
            "design_assumed": "Only `arguments` keeps a name test; eval and undefined take the model's answer like any name",
            "at_r2": "TryResolveEvalShadow (VisitIdentifier.cs L29) keeps the base's five names (L37-38); 3a's comment L27-28 keeps arguments out on purpose; gate L41-42 uses 3a's throwing lookup; CheckCrossedBoundaries at L109; also called from VisitAssignmentExpression L206, L729 (writes) and VisitCallExpression L467 (with-callee, eval excluded at L465)",
            "status": "changed",
            "consequence": "Narrowing sends eval and undefined references through 3a's throwing lookup and boundary check on reads and writes; 3b-08's designed move rests on it",
            "owner_reserved": false,
            "recommendation": "Narrow as designed; add the write paths and the throwing lookup to risk 1. Not taken: keep the five names (loses 3b-08's move)"
          },
          {
            "id": "D-12",
            "design_ref": "design-3b 3.3/4 M1 RESTORE",
            "design_assumed": "Remove the lost candidate's compiler-scope own-binding early-return loop",
            "at_r2": "No such loop exists (3a never added it); VisitIdentifier L70-71 'if (withinBoundary) return false' is the base's own walk rule",
            "status": "gone",
            "consequence": "M1 has nothing to remove; risk of misreading 'no own-binding early return' as deleting L70-71",
            "owner_reserved": false,
            "recommendation": "Record M1 as met by not adding the loop; state that L70-71 stays. Not taken: remove L70-71 too (departs base, outside 3b's rows)"
          },
          {
            "id": "D-13",
            "design_ref": "design-3b 3.3/4 M2 REVISE (kept)",
            "design_assumed": "'boundaries.Count != crossed.Count throws at compile time, as 3a's consistency check does'",
            "at_r2": "3a's check is CheckCrossedBoundaries (Resolutions.cs L293-317): its inclusion test always runs, but its count test runs only on a Complete chain (complete: !outer.IsEvalShadow), so a Partial chain is left uncompared by design ((liii) SI-3, a recorded coverage limit)",
            "status": "conflict",
            "consequence": "A plain count throw would refuse Partial chains 3a compiles and runs, and duplicates 3a's check",
            "owner_reserved": false,
            "recommendation": "M2 is 3a's CheckCrossedBoundaries as it stands; 3b writes no second count throw. Not taken: add the count throw (the widening (liii) did not take; needs a scan)"
          },
          {
            "id": "D-14",
            "design_ref": "design-3b 3.3 M8 (outer-binding guard, site (b))",
            "design_assumed": "Where the walk's outer binding is the reference's fallback and FallbackKind == Global, the shadow forwards only if GlobalAnswerHasStorage",
            "at_r2": "Guard site VisitIdentifier.cs L73-93 (outer = v; outerIsGlobal). 3a's ReferenceFacts has no fallback kind, only BindingFunctionOffset for a Parameters-Static fallback (Resolutions.cs L130-132)",
            "status": "changed",
            "consequence": "The guard cannot read FallbackKind from 3a's facts",
            "owner_reserved": false,
            "recommendation": "Read FallbackKind from 3b's NameReferenceOf(reference) (one binary search per reference, as 3.3's last bullet costs it). Not taken: add a fallback kind to 3a's ReferenceFacts (Keep L130), duplicating 3b's map"
          },
          {
            "id": "D-15",
            "design_ref": "design-3b 4 M4 (comment 'Design section 4a, the eval case' -> 'Row RS2, the eval case')",
            "design_assumed": "The lost candidate's comment exists to be reworded",
            "at_r2": "No such comment anywhere under C/ (git grep)",
            "status": "gone",
            "consequence": "M4 has no site",
            "owner_reserved": false,
            "recommendation": "Record M4 as moot at R2. Not taken: write a 'Row RS2, the eval case' comment at the new eval-callee code"
          },
          {
            "id": "D-16",
            "design_ref": "design-3b 3.4 item 1 (with route; VisitIdentifier L404-432, L415-429, L434-454)",
            "design_assumed": "An answer with any With entry takes the base's walk and with handling unchanged",
            "at_r2": "With-arguments path L437-451, tail L456-476 (moved); 3a's TryGetArgumentsRoute with WithObjectLookupOr (L362-366, L481-494) precedes for Dynamic `arguments` with a lowered entry",
            "status": "moved",
            "consequence": "Holds for every other name; `arguments` stays 3a's route (agrees with D-06)",
            "owner_reserved": false,
            "recommendation": "As designed for other names; re-cite. Not taken: none"
          },
          {
            "id": "D-17",
            "design_ref": "design-3b 3.4 item 2 (VisitCallExpression L88-128, L78, L178-191, L452-457, L466-490; DirectEvalSupport L229)",
            "design_assumed": "Eval branch passes VisitArguments(null) (undefined this); with-callee branch excludes eval; single-probe form to copy",
            "at_r2": "Eval branch L90-221: callee L106-108, VisitArguments(null) L110, thisArg L193, Call(DirectEvalMethod, 27 args) L220; base 'L78' is VisitArguments' thisArg ??= at L79; with-callee L458-501 (eval excluded L465, TryResolveEvalShadow(withCallee) L467 since 3a, single probe L484-498); DirectEvalSupport L248; commit 1's DirectEvalEntryFor L119 throws on a miss",
            "status": "moved",
            "consequence": "Mechanism lands as designed; the With entry can be read from 3a's ReferenceFacts.Entries or 3b's HasWithEntry",
            "owner_reserved": false,
            "recommendation": "As designed: callee and this from one ResolveWithObject probe replacing L106-108 for this case only. Not taken: none"
          },
          {
            "id": "D-18",
            "design_ref": "design-3b 3.4 item 3 (M3/M7 gate)",
            "design_assumed": "A plan is built only when a With entry precedes, in the callee's DynamicScopes, the Parameters or Function scope of the function owning arguments",
            "at_r2": "By 3a's EntryReason (Resolutions.cs L144-172) and rule (b) (VisitCallExpression L154-163), the owner's scope is an entry only where its own parameters or body hold a sloppy direct eval; in 3b-14 the eval is in an arrow, so f has no entry [inference]",
            "status": "changed",
            "consequence": "As worded, the gate builds no plan for the designed move 3b-14 (whose 3a sum equals predicted 'object' at c3a-r)",
            "owner_reserved": false,
            "recommendation": "Restate on offsets: a With entry whose statement offset (DynamicEntry.FunctionOffset of a With scope) lies inside the owner function's node, owner found by the scope walk and compared as CheckCrossedBoundaries L308 does. Not taken: compile-time withBoundaries between call and owner (blind to a captured with when the arrow is compiled)"
          },
          {
            "id": "D-19",
            "design_ref": "design-3b 3.4 item 3 (M3 hand-over, [ThreadStatic], 'a flag passed through the eval compile's code cache' [open])",
            "design_assumed": "The plan's flag reaches eval code's compile through a [ThreadStatic] or the code cache",
            "at_r2": "DirectEvalSupport.cs L245-247 compiles inside context.CompileDirectEvalCodeAt(...) (a JSContext member, outside the folder) with a fresh TransientCodeCache; the parse runs on SyntaxThread's thread (Parse.cs L54)",
            "status": "new",
            "consequence": "A [ThreadStatic] is read correctly only in the FastCompiler constructor on the calling thread, never inside ParseProgram's lambda; a JSContext or code-cache (RT/) route would be a fix outside the compiler folder",
            "owner_reserved": false,
            "recommendation": "Set and clear the flag in DirectEvalSupport.cs around L246-247 and read it in the constructor before L192. Not taken: a JSContext member or code-cache key, [OWNER] under 83a/103a since it lies outside the compiler folder"
          },
          {
            "id": "D-20",
            "design_ref": "design-3b 3.4 item 3 (plan consults the inner with objects, then the function's arguments binding)",
            "design_assumed": "The function's arguments binding is reachable at run time as the base reads it",
            "at_r2": "123a's overlay rule (FastFunctionScope.cs L723-732) keeps every eval shadow named arguments (holder cells, arrow-boundary shadows; CreatedArguments L1075-1133) out of the with and direct-eval overlays",
            "status": "new",
            "consequence": "A plan that names the binding through an overlay would read the shadowed materialised object in a holder or arrow-boundary function; design-3b has no holder control",
            "owner_reserved": false,
            "recommendation": "After the inner with objects, fall back to ResolveIdentifierWithoutWithScopes(arguments) (the single-probe form at VisitCallExpression L498), which finds what eval code finds at 3a; add a holder-under-with-and-eval control snippet. Not taken: capture the compile-time route's binding in the plan (needs its own derivation per 3a route)"
          },
          {
            "id": "D-21",
            "design_ref": "design-3b 3.4 item 3 snippet basis (CreateFunction L571-572; JSContext L1598-1622, L1600-1601; VisitIdentifier L374-377)",
            "design_assumed": "Captured with at arrow creation; ResolveIdentifier skips a captured with for an overlay binding; eval code's arguments goes to ResolveIdentifier",
            "at_r2": "CreateFunction L599-600; JSContext L1632-1656, L1634-1635 (+34, commit 1, text equal); VisitIdentifier L396-399, after 3a's route L362 and TryGetBlockScopedArguments L377 (plain eval('arguments') answers Inherited and misses 3a's route [inference])",
            "status": "moved",
            "consequence": "Basis holds; 3b-14 at c3a-r equals the predicted 3a sum, so it stays a designed move",
            "owner_reserved": false,
            "recommendation": "Re-cite. Not taken: none"
          },
          {
            "id": "D-22",
            "design_ref": "design-3b 3.5 (programAnnexBAliasNames from the model; ArgumentsAliasVarScopeOf without its arguments filter; IsScriptAnnexBAliasName)",
            "design_assumed": "No such field at 3a; 3b fills it in the constructor over model.Scopes with 59b's walk minus its arguments filter",
            "at_r2": "Field and method absent (git grep). ArgumentsAliasVarScopeOf (Resolutions.cs L229-241) has no arguments filter (the filter is MapArgumentsAlias L182); MapArgumentsAlias L179-224 already composes DeclarationOf/AnnexBAlias/var scope and tells Script from EvalCode by FactsOf(varScope.Node).Kind (L196-205). VisitProgram L283-296, FastCompiler.cs L153, JSGlobal L145 hold",
            "status": "changed",
            "consequence": "Simpler than stated: the composition already exists per FunctionDeclaration on the parse thread",
            "owner_reserved": false,
            "recommendation": "Fill the list in MapResolutions' declaration callback beside MapArgumentsAlias for any block function whose alias is BlockFunctionAlias and var scope is FunctionKind.Script; the constructor copies it. Not taken: design-3b's constructor pass over model.Scopes (valid, model in hand at L192, but a second traversal)"
          },
          {
            "id": "D-23",
            "design_ref": "design-3b 3.5 bridge vs model; R-3b-13; 3b-17",
            "design_assumed": "Bridge admits aliases the model refuses; VisitProgram's property-backed binding; delete changes route",
            "at_r2": "BridgeScopes.cs (blob 5bf03ef9), SemanticModel.cs L593/L1199-1201, VisitProgram.cs L283-296, VisitUnaryExpression.cs L82-86 all unchanged; 3b-17 at c3a-r equals predicted function:2",
            "status": "holds",
            "consequence": "R-3b-13 stands as designed",
            "owner_reserved": false,
            "recommendation": "As designed. Not taken: none"
          },
          {
            "id": "D-24",
            "design_ref": "design-3b 5 R-3b-8; 7.3 row 3b-10; 119a",
            "design_assumed": "f++ and delete f (InternalUpdateExpression L80, VisitUnaryExpression L82) take the alias storage: 3a's lowering off the edition (5:number:false:number:number), a kept wrong answer",
            "at_r2": "Sites hold (files unchanged). c3a-r observed '3b-10-alias-update-delete-under-function-eval => 6:function:true:function:function', node's and the edition's answer (commit 2's too, 119a); the route by which 3a reads the eval's var there is not traced on paper [inference]",
            "status": "changed",
            "consequence": "R-3b-8's premise fails; site (a) keeps 3a's route, so 3b-10 is predicted unmoved at the edition's answer, no 'kept wrong answer'",
            "owner_reserved": false,
            "recommendation": "Rewrite R-3b-8 and 3b-10's row from the observed output under 119a; the predictions reader settles its kind. Not taken: leave R-3b-8 as written"
          },
          {
            "id": "D-25",
            "design_ref": "design-3b 5 R-3b-12; 7.3 row c3b3-09; 119a",
            "design_assumed": "Fields 2-3 unpredicted at 3a and 3b; 2:2:2 one cell, 2:2:1 a second registered cell",
            "at_r2": "c3a-r observed 'c3b3-09-alias-read-in-later-eval-diag => 2:2:1'",
            "status": "changed",
            "consequence": "By design-3b's own key 3a has a second registered cell; R-3b-12 stays open",
            "owner_reserved": false,
            "recommendation": "Under 119a: 3a column 2:2:1; 3b predicted unmoved 2:2:1 (eval code answers Inherited; the fix does not reach it). Not taken: keep fields 2-3 unpredicted at 3b"
          },
          {
            "id": "D-26",
            "design_ref": "design-3b 3.6 (3b keeps 3a's walk, maps, holder cells, rule (b), tail-call hold)",
            "design_assumed": "3a's tail-call hold as design-3a 3.6 (rethrowing catch)",
            "at_r2": "124a's inner try/finally: CreateFunction.cs L475, L506-507; HoldsFrameBindings Resolutions.cs L526-531",
            "status": "changed",
            "consequence": "3b adds no holder or frame; keeps the 124a form",
            "owner_reserved": false,
            "recommendation": "Re-cite 3.6 to 124a's form. Not taken: none"
          },
          {
            "id": "D-27",
            "design_ref": "design-3b 6 (step c timing test, DeclarationDenseSourceTests L35-103; 90a)",
            "design_assumed": "Sources hold no Identifier reference, so 3b's per-reference work is nil; fail-then-pass is 90a's case",
            "at_r2": "Test file unchanged (blob 321eeeeb). [run] 3a's c3a-r-c failed once at 8.3x (3755/450), rerun passed 13.341 s; (lvi): with A3_PREV b1/c3a-r a timing-only fail reads stop=2",
            "status": "holds",
            "consequence": "The margin at 3a is thin; a second walk would add per-node work the test pays",
            "owner_reserved": false,
            "recommendation": "Take D-02's single walk; predict step c stop=0, or stop=2 on the timing key only (90a, (lvi)). Not taken: a second walk"
          },
          {
            "id": "D-28",
            "design_ref": "118a (114a-M4 with SI-4: the first 3x commit whose rows read the compile's goal)",
            "design_assumed": "Not addressed in design-3b",
            "at_r2": "114a-M4 anchor FastCompiler.cs L192-194 (Eval goal ahead of options.IsModule; was R1 L192-204); SI-4 RT/JSCode.cs L49-58 key without goal (unchanged). 3b's rows read answers under whatever goal the parse took; IsScriptAnnexBAliasName reads the eval flag, not the goal; module code is strict (no alias), wrapper names are no references",
            "status": "new",
            "consequence": "3b neither chooses nor changes the goal; M4's reach (usage-from-eval.js only, no gated input) is not widened by 3b",
            "owner_reserved": false,
            "recommendation": "State: 3b is not the first 3x commit whose rows read the compile's goal; 114a-M4 and SI-4 carry past 3b. Not taken: take M4 in 3b by changing L192-194 (a behaviour design-3b does not state)"
          },
          {
            "id": "D-29",
            "design_ref": "120a (five SyntaxValidation comments outside the folder)",
            "design_assumed": "Not addressed in design-3b",
            "at_r2": "3b's six paths are all inside C/; none of the five comments is in them",
            "status": "holds",
            "consequence": "No conflict; the comments stay through 3b as 120a says",
            "owner_reserved": false,
            "recommendation": "No change in 3b. Not taken: none"
          },
          {
            "id": "D-30",
            "design_ref": "121a (R-3a-6, the bridge's Annex B names for an arrow ignore its parameters)",
            "design_assumed": "design-3b takes Script aliases from the model (53b), not the bridge",
            "at_r2": "3b's IsScriptAnnexBAliasName reads the model's list only; VisitBlock (3a path) is undeclared by 3b; R-3a-6 lies in Parser/Bridge",
            "status": "holds",
            "consequence": "3b is not the first commit taking AB1's rest or the bridge's Annex B names",
            "owner_reserved": false,
            "recommendation": "State that 3b is not R-3a-6's commit. Not taken: take R-3a-6 in 3b, [OWNER] under 121a (Parser/Bridge, outside the compiler folder)"
          },
          {
            "id": "D-31",
            "design_ref": "design-3b 8 (100a probe refused at DirectEvalSupport.cs L736-748)",
            "design_assumed": "The compiler's own refusal at L736-748 makes the 100a probe MATCH SyntaxError",
            "at_r2": "L736-748 deleted at commit 2; the library's EA0007 refuses the shape (115a)",
            "status": "gone",
            "consequence": "Anchor gone; the MATCH rests on the library",
            "owner_reserved": false,
            "recommendation": "Re-cite to 115a/EA0007. Not taken: none"
          },
          {
            "id": "D-32",
            "design_ref": "design-3b 3.4 item 3 M7 RESTORE; risk 5; 9.1",
            "design_assumed": "FunctionFactsOf(owner)'s throwing miss is reached at every plan, a risk",
            "at_r2": "FunctionFactsOf (ModelFacts.cs L346-353) throws on a miss; 3a already calls it for every sloppy function at creation (CreateFunction.cs L347) and every eval arrow (VisitCallExpression L162); every 3a step at c3a-r ran clean",
            "status": "new",
            "consequence": "M7's miss can throw only where 3a's call would already have thrown",
            "owner_reserved": false,
            "recommendation": "Lower risk 5's miss to 'covered by 3a's calls'. Not taken: none"
          }
        ]
      },
      {
        "key": "lost3a-vs-real3a",
        "summary": "RB-8 reader lost3a-vs-real3a, paper only. Nothing was built, run, committed or fetched. Git use was read-only with GIT_OPTIONAL_LOCKS=0.\n\nWritten: /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/lost3a-vs-real3a.md (sha256 01ea754c..., 381 lines).\n\nHeadline:\n- design-3b's '3a (previous)' column holds byte for byte on 25 of 27 cells. All 27 of 3b's snippets print the same at $REF, c2r and c3a-r.\n- 3b-14's medium inference (object) holds, so 3b still has 3 designed moves.\n- Under 119a, 3b-10 is re-derived from the code. 3a prints 6:function:true:function:function, which is the edition's answer. Site (a) gives f++ and delete f the property-backed alias binding: reads and writes go through the JSContext indexer, and delete ends at DeleteIdentifier (VisitUnaryExpression L104/L108). So 3b is predicted unmoved at the same answer. R-3b-8's 'off the edition' half and the message draft's update/delete clause are withdrawn.\n- c3b3-09 is now observed: 2:2:1 at the reference, commit 2 and 3a. 3b is predicted 2:2:1, unmoved.\n\nMechanisms that rested on lost-3a code or words:\n- the map built in the constructor (real 3a walks the tree only on the parse thread, inside MapResolutions);\n- one Dynamic dictionary (real 3a keeps two maps, and its name check throws);\n- M2 counted as 3b's (it is 3a's CheckCrossedBoundaries);\n- 'eval code' read for the eval flag (since 114a the flag covers every compile made while eval code runs);\n- M3's hand-over through the code cache, a conflict with SI-4: the cache key has no goal and no flag. Recommended fix: a run-time-only hand-over.\n\nPlaces where real 3a took or blocks part of 3b's rows:\n- RS2 With entries: 3a's map already keeps every Dynamic answer's With entries, and 3a lowers them for arguments (with-object lookup first, 3a's binding as fallback).\n- R-3a-4 (i) is handed to 3b's RS2-With part; 3b has not decided it.\n- 123a changed the with fallback overlay.\n- 3a's arguments-alias facts overlap 3b's Script alias list.\n- 3a already reads Resolve(BindingIdentifier) for Dynamic answers.\n- Not taken by 3a: RS1's GetVariable half (base body, anchors +13 lines), RS3, F5 (104a), X4, NE1.\n\nNew reach: 3b's dispatch at the arrow-arguments branches (VisitIdentifierReference L311, VisitIdentifier L417) bypasses the root's materialised arguments in R-3a-8's case (ii). That move is toward the edition, and no gated input reaches it (scan-sp33 4.4).\n\n118a: 3b is not the commit whose rows read the parse goal, so 114a-M4 and SI-4 stay carried.\n\nPredictions:\n- Step d: stop=6 (3b-02, 3b-08, 3b-14, each against ref and prev).\n- B-1 probes: 85 MATCH, plus ff2-arrow-destructured DIFF equal to ref under 105a.\n- Step c under (lvi): stop=2 on a timing-only fail-then-pass.\n- e steps: 694/2102/5924, equal to b1/c3a-r; the 16 rows pass at 3a.\n- Allow draft: its previous sums equal b1/c3a-r's rows.\n\nOwner-reserved: one item, L3A-03 (reading c3b3-09's observed field 3 as R-3b-12's cause). Recommended record-only.",
        "items": [
          {
            "id": "L3A-01",
            "design_ref": "design-3b 7.3 L547 (3b-10), 5 R-3b-8 L448, 11 message 'Left as they are'",
            "design_assumed": "3b-10 prints 5:number:false:number:number at 3a and at 3b: the alias's storage via TryGetStaticIdentifierVariable is off the edition, a DIAG kept wrong answer",
            "at_r2": "Observed at c3a-r/d (= $REF, c2r): 6:function:true:function:function (0503eee8), equal to node and the edition. Code: the property-backed VisitProgram binding reads and writes through the JSContext indexer, which checks the direct-eval binding first; delete of a GlobalValue binding ends at DeleteIdentifier (VisitUnaryExpression L102-108)",
            "status": "changed",
            "consequence": "119a's failed inference re-derived. 3b predicted 6:function:true:function:function, unmoved: site (a) takes the same binding 3a reads. R-3b-8's 'off the edition, kept at 3a's lowering' and the message draft's update/delete clause are withdrawn; 3b-10 is a control of site (a)",
            "owner_reserved": false,
            "recommendation": "Record the failed inference and the re-derived value in a new development expected file at a new path (117a's pattern), kind kept DIAG; drop the message clause. Alternative not taken: make it EXPECT in the development file (a kind set from a value read after runs were seen)"
          },
          {
            "id": "L3A-02",
            "design_ref": "design-3b 7.3 L536 (c3b3-09), 5 R-3b-12",
            "design_assumed": "c3b3-09 2:?:? at 3a and 3b; fields 2-3 unpredicted",
            "at_r2": "Observed 2:2:1 at $REF, c2r, c3a and c3a-r (c86a235d); node 2:2:2",
            "status": "changed",
            "consequence": "Under 119a, 3b's column is re-derived as 2:2:1, unmoved [inference: field 2 is direct eval code's Inherited answer, read by the base walk; field 3 is indirect eval code's Global answer with no storage under the eval flag, so the run-time lookup, as at 3a]. Field 3 is off the edition already at the reference",
            "owner_reserved": false,
            "recommendation": "Write 2:2:1 as 3b's prediction in the new development expected file, kind DIAG kept. Alternative not taken: keep fields 2-3 unpredicted (119a asks for the re-derivation)"
          },
          {
            "id": "L3A-03",
            "design_ref": "design-3b 5 R-3b-12 L449 (discriminator key '2:2:1 a second registered cell')",
            "design_assumed": "R-3b-12's cause open; c3b3-09 would discriminate",
            "at_r2": "The observed 2:2:1 at the reference matches design-3b's 'second registered cell' key",
            "status": "new",
            "consequence": "Reading it as R-3b-12's cause makes the stale globalVars cell a base engine fact, not any commit's compiler. That is a reading after runs were seen, and it bears on a fix outside the compiler folder (83a)",
            "owner_reserved": true,
            "recommendation": "Record the value beside R-3b-12 as 'consistent with the second-cell key; present at the reference', with nothing decided or proposed. Alternative not taken: draft a question from Q-155-86 attributing the cause (no 3b step depends on it)"
          },
          {
            "id": "L3A-04",
            "design_ref": "design-3b 3.5 L400-401, 5 R-3b-13 L450",
            "design_assumed": "delete f of a bridge-only alias changes route from the binding's non-deletable path to DeleteIdentifier at 3b",
            "at_r2": "At 3a (= base here) a GlobalValue property binding is excluded from the non-deletable false fold (VisitUnaryExpression L102-105) and ends at DeleteIdentifier (L108); 3b-10's delete field is true at 3a",
            "status": "changed",
            "consequence": "No delete route change: R-3b-13's delete clause is a failed code reading. Its read half stands: 3b-17 is observed function:2 at 3a, as inferred, and stays unpredicted at 3b",
            "owner_reserved": false,
            "recommendation": "Drop the delete clause in the amendment; keep R-3b-13's read half and 3b-17 as DIAG. Alternative not taken: keep the clause (contradicted by the code)"
          },
          {
            "id": "L3A-05",
            "design_ref": "design-3b 7.3 (other 25 cells), 10, allow-prev-3b.draft.tsv",
            "design_assumed": "3a answers: 3b-02 false:undefined, 3b-08 undefined, 3b-14 object (medium), 3b-13 -1, 3b-17 function:2, c3b3-01..08/10 as the edition, etc.; previous answers replaced by b1/c3a/d before any freeze",
            "at_r2": "All 25 equal at c3a-r/d. The draft's prev sums equal b1/c3a-r/d rows.tsv (10d7ff0d, 26bc4aa6, 80ab6190). A3_PREV is b1/c3a-r (b1/c3a is the first taking's record)",
            "status": "holds",
            "consequence": "3 designed moves stand (3b-14 is not unmoved). Only the path is to be read differently: b1/c3a-r/d",
            "owner_reserved": false,
            "recommendation": "The paper check re-reads the three prev sums from b1/c3a-r/d before any freeze. Alternative not taken: read them from b1/c3a/d"
          },
          {
            "id": "L3A-06",
            "design_ref": "design-3b 3.0 (FastCompiler.cs row), 3.1 MapNameReferences sketch",
            "design_assumed": "The constructor maps every reference from the tree beside 3a's map, before the model is dropped",
            "at_r2": "The tree is walked only inside ParseProgram's lambda on the parse thread (Parse.cs L54-67; amendment A-1/A-2). The constructor receives (jScript, model, resolutions) (FastCompiler.cs L192-201)",
            "status": "changed",
            "consequence": "MapNameReferences cannot run in the constructor. It belongs in MapResolutions/ParseResolutions (Resolutions.cs, a 3a file)",
            "owner_reserved": false,
            "recommendation": "Widen MapResolutions/ParseResolutions to keep every Identifier reference's Kind and Fallback.Kind; Parse.cs stays undeclared. Alternative not taken: declare Parse.cs and add a fourth element to ParseProgram"
          },
          {
            "id": "L3A-07",
            "design_ref": "design-3b 3.0 Resolutions.cs row, 3.1 ('3b departs from 3a's lookup rule'; 'only Identifier references are mapped'), 3.3 per-reference cost",
            "design_assumed": "3a has one Dynamic dictionary (referenceFacts), throwing on a name mismatch; binding identifiers are 3g's; one dictionary probe per reference",
            "at_r2": "3a has two maps, referenceFacts and bindingFacts. TryGetReferenceFacts probes both; TryGetFacts throws on a differing name unless the name holds ':' (Resolutions.cs L261-286). Keep() keeps every Dynamic answer with all entries (With included), innermost first, with offsets (L115-172). 3a reads Resolve(BindingIdentifier) for Dynamic answers",
            "status": "changed",
            "consequence": "3b's HasWithEntry and HasSloppyDirectEvalEntry, and M3/M7's 'With entry before the owner's scope' test, can be read from 3a's ReferenceFacts.Entries. 3b's per-reference use of 3a's lookup would widen 3a's mismatch throw. The binding half's Dynamic answers are partly read by 3a already",
            "owner_reserved": false,
            "recommendation": "3b keeps only Kind and Fallback.Kind per reference in its own no-throw lookup, reads Dynamic facts from 3a's entries, and calls 3a's throwing lookup only where 3a does. Alternative not taken: design-3b's parallel NameReference array (duplicates the Dynamic facts, a second offset key family)"
          },
          {
            "id": "L3A-08",
            "design_ref": "design-3b 2 RS2 row, 3.4 item 1, 3.6",
            "design_assumed": "The with paths are the base's; every answer with any With entry takes the base walk unchanged; 3b takes RS2's With entries",
            "at_r2": "3a routes an arguments answer with 3a's entries under with: the with-object lookup first, 3a's binding as fallback (VisitIdentifier L362-366, WithObjectLookupOr L481-494; VisitAssignmentExpression L195-200, L720-721). FirstLowered skips With entries; 3a's map holds every With entry",
            "status": "changed",
            "consequence": "Real 3a took the map half of RS2's With entries and their arguments lowering. 3b's 'rest of RS2' is: the With entries of other names, the eval callee under with, and eval code's Inherited arguments (M3/M7). 3b's dispatch is never reached for 3a-routed arguments",
            "owner_reserved": false,
            "recommendation": "State 3b's RS2 scope that way and keep 3a's arguments route ahead of any 3b route. Alternative not taken: let 3b's plan re-route arguments under with as well (reaches 3a's rows and 123a's shadows)"
          },
          {
            "id": "L3A-09",
            "design_ref": "design-3a 4 R-3a-4 (i) ('RS2's With part, 3b's'); design-3b 5 (not named)",
            "design_assumed": "design-3b's residual row names only R-3a-1..4 generically, as 'unchanged by 3b'",
            "at_r2": "R-3a-4 (i): a With entry between two of 3a's entries; 3a's chain skips that with object. design-3a gives it to 3b's RS2-With part; no population row reaches it [records: simulation, fix round 3]",
            "status": "new",
            "consequence": "3b must say whether it takes R-3a-4 (i); design-3b is silent",
            "owner_reserved": false,
            "recommendation": "Record it as carried and not taken by 3b: no gated reach, and the remedy changes 3a's ArgumentsChain/CheckCrossedBoundaries. Alternative not taken: take it in 3b with its own chain design and a new check"
          },
          {
            "id": "L3A-10",
            "design_ref": "design-3b 3.4 item 1, 3.6 ('VisitWithStatement and the run-time with lookup' kept)",
            "design_assumed": "The with fallback overlay is the base's",
            "at_r2": "123a: GetWithFallbackVariables leaves out every eval shadow named arguments, all of them 3a's (FastFunctionScope L710ff, L732). 3b-03, -12, -15 and -16 are unmoved at 3a [observed]",
            "status": "changed",
            "consequence": "The overlay 3b keeps is 3a's. 123a's premise 'all of them 3a's' holds only while 3b creates no arguments shadow; M5's narrowing keeps the arguments name test, so it holds",
            "owner_reserved": false,
            "recommendation": "Say so in 3b's 3.3/3.6 and keep arguments excluded in TryResolveEvalShadow. Alternative not taken: drop the arguments test too (adds non-3a arguments shadows to 123a's set)"
          },
          {
            "id": "L3A-11",
            "design_ref": "design-3b 3.3, 4 (M1, M2, M5, M8)",
            "design_assumed": "3b adds M2's 'boundaries.Count != crossed.Count' throw, removes M1's compiler-scope loop, narrows M5, adds M8's guard on the fallback",
            "at_r2": "3a's TryResolveEvalShadow (VisitIdentifier L29-144) has: the five-name test L37-39; the HasSloppyDirectEvalEntry gate L41; the with early return; the base's withinBoundary return L70-71; CheckCrossedBoundaries (subset, plus completeness) at L109; outerIsGlobal L90-92. ReferenceFacts keeps no fallback kind",
            "status": "changed",
            "consequence": "M2 is already 3a's check (nothing for 3b to add). M1 has nothing to remove. M5 narrows L37-39. M8 needs the fallback kind from 3b's own map",
            "owner_reserved": false,
            "recommendation": "The amendment re-reads 3.3 against these lines and lists M2 as 3a's. Alternative not taken: carry design-3b 3.3's wording, which treats M2 as 3b's"
          },
          {
            "id": "L3A-12",
            "design_ref": "design-3b 3.0 callers (VisitIdentifier L298, L395 at base), 3.1 'skipped side effect', 13 risk 2",
            "design_assumed": "Where the base walk found a binding for a Global answer, it is a host argument or a Script alias (risk 2 to list the rest); the arrow-arguments callers are identity",
            "at_r2": "At 3a, VisitIdentifierReference L311 and VisitIdentifier L417 are reached when 3a's route returned false. There the walk can find the root's materialised arguments (R-3a-5; R-3a-8 case (ii), compile-order dependent) or a 3a-made arguments binding",
            "status": "new",
            "consequence": "3b's dispatch returns false for a Global or Global-fallback answer, so it moves case (ii) toward the edition (R-3a-8's example object -> number; a program arrow's typeof arguments after a top-level read object -> undefined) [inference]. No gated input reaches it (scan-sp33 4.4: case (ii) occurs in no population; 3a-10 and 3a-21 are case (i))",
            "owner_reserved": false,
            "recommendation": "List it under risk 2, predict no gated move, and re-trace the 82 step-d snippets' L311/L417 reads on paper before mk-tree. Alternative not taken: GlobalAnswerHasStorage true for arguments where the walk finds a root or 3a binding (keeps 3a exactly, including R-3a-5's extension)"
          },
          {
            "id": "L3A-13",
            "design_ref": "design-3b 3.5 'programAnnexBAliasNames in the redo', 2 AB1 'Left'",
            "design_assumed": "No such field at 3a; 3b fills it in the constructor by a pass over model.Scopes with 59b's walk (ArgumentsAliasVarScopeOf without its arguments filter)",
            "at_r2": "No programAnnexBAliasNames at 5f29310f (holds). 3a's MapArgumentsAlias already visits every FunctionDeclaration on the parse thread, reads DeclarationOf/AnnexBAlias and runs ArgumentsAliasVarScopeOf (Resolutions.cs L179-241, no filter in the walk itself), for the name arguments only. A Script-level arguments alias is BlockFunctionAlias with holder -1 ((xlix) V-2)",
            "status": "changed",
            "consequence": "3b's alias list overlaps 3a's alias facts for the name arguments; a second pass over the scopes duplicates 3a's walk",
            "owner_reserved": false,
            "recommendation": "Fill the Script alias names in 3a's declaration callback, widened to every name, reusing ArgumentsAliasVarScopeOf. Alternative not taken: design-3b's constructor pass over model.Scopes (works, since the model reaches the constructor)"
          },
          {
            "id": "L3A-14",
            "design_ref": "design-3b 3.5 ('null in eval code (isDirectEvalCompilation, which an indirect eval sets too)'), 8",
            "design_assumed": "isDirectEvalCompilation means eval code, direct or indirect",
            "at_r2": "Since 114a (FastCompiler.cs L159-168, L180-194) the flag spans eval code's run: every compile made while eval code runs (Function constructors, host evalScript, tiering recompile, 114a-M4's module body) is under it and parses with the Eval goal; VisitProgram L283 makes no alias under it",
            "status": "changed",
            "consequence": "IsScriptAnnexBAliasName is false for all those compiles, consistent with VisitProgram making no alias binding there; design-3b's 'eval code' wording is too narrow",
            "owner_reserved": false,
            "recommendation": "Reword 3.5 and the planned comment to 'every compile under the eval flag (114a)'. Alternative not taken: gate on the goal instead (that is 114a-M4's change)"
          },
          {
            "id": "L3A-15",
            "design_ref": "118a (records L1045); 3a amendment 10.5; design-3b (not addressed)",
            "design_assumed": "Nothing on the parse goal",
            "at_r2": "114a-M4 (FastCompiler.cs L192-194: Eval goal ahead of IsModule under the flag) and SI-4 (RT/JSCode.cs Key: options, location, args, code; no goal) are carried by 3a for 'the first 3x commit whose rows read the compile's goal'",
            "status": "new",
            "consequence": "3b's rows read answer kinds that the goal shapes, but no 3b mechanism chooses or reads the ParseGoal: 3b is not that commit. Under M4, a module body compiled while eval code runs gets Eval-goal answers, routed by 3b like any eval code (usage-from-eval.js only; no gated input)",
            "owner_reserved": false,
            "recommendation": "State that 3b is not the goal's commit; M4 and SI-4 stay carried, with the reach recorded. Alternative not taken: take M4 in 3b (a parse-outcome change outside 3b's rows, with new predictions)"
          },
          {
            "id": "L3A-16",
            "design_ref": "design-3b 3.4 [open] hand-over (transcript L114 summary), 13 risk 5",
            "design_assumed": "A flag is passed through the eval compile's code cache at every direct eval whose callee has a With entry, and onward to nested evals (a summary of a lost fix over lost 3a)",
            "at_r2": "JSCode.Key has no goal and no flag (SI-4), so a compile-time flag baked into eval code would be shared through the cache between evals with and without a plan. design-3b's own Condition(HasInheritedArgumentsPlan, ...) over a [ThreadStatic] keeps compiled code plan-independent",
            "status": "conflict",
            "consequence": "The cache hand-over, as the summary words it, cannot stand beside 3a's cache key without a change outside the compiler folder",
            "owner_reserved": false,
            "recommendation": "Make the hand-over run-time only ([ThreadStatic]); no compile-time flag through the cache; risk 5 tested in 3b's development checks. Alternative not taken: add the flag to the cache key in RT/JSCode.cs (outside the folder: the owner's, 83a)"
          },
          {
            "id": "L3A-17",
            "design_ref": "design-3b 3.4 item 3, 4 M7",
            "design_assumed": "FunctionFactsOf throws on a miss, as commit 2's map does",
            "at_r2": "ModelFacts.cs L346-352 throws. 3a's FunctionParameterFacts gained DirectEvalInParameters, DirectEvalInBody, DirectEvalOrWithWithin, CreatesArguments and the alias fields (L237-259)",
            "status": "holds",
            "consequence": "M7 RESTORE stands as designed",
            "owner_reserved": false,
            "recommendation": "Cite the 3a anchor only. Alternative not taken: none needed"
          },
          {
            "id": "L3A-18",
            "design_ref": "design-3b 3.1-3.5, 4 (M1-M8, the B-1c2s fix sketch)",
            "design_assumed": "Mechanisms read from c3b2 over lost 3a efc1ecee: NameReference/NameReferenceOf, TryGetStorageByKind, IsHostArgumentName, GlobalAnswerHasStorage, IsScriptAnnexBAliasName, BuildInheritedArgumentsPlan and the helpers; the judge's premises 'restores 3a's forwarding with outerIsGlobal true' and '3a reads the property through JSContext's indexer'",
            "at_r2": "None of these names exists at 5f29310f (git grep). The forwarding exists in 3a (VisitIdentifier L90-92, L114-127). The 16 existing-block-fn-update rows pass at c3a-r and c3b3-01..08 equal the edition [observed]",
            "status": "changed",
            "consequence": "Every 3b mechanism is built anew over 3a's code; the premises re-checked on the real 3a hold",
            "owner_reserved": false,
            "recommendation": "Carry the premises with the real anchors. Alternative not taken: re-derive the B-1c2s fix from scratch (no premise failed)"
          },
          {
            "id": "L3A-19",
            "design_ref": "design-3b 2 RS1 row, 3.0 callers list",
            "design_assumed": "TryGetStaticIdentifierVariable at VisitIdentifier L263-288 with callers at the base's lines; no caller's file changes",
            "at_r2": "3a left it as the base's body, at L276-301. Callers: VisitAssignmentExpression L219, L737; VisitCallExpression L106, L466; VisitIdentifier L311, L317, L335, L417, L463; the others unmoved",
            "status": "moved",
            "consequence": "RS1's GetVariable half is neither taken nor blocked by 3a; the dispatch site stands at new lines",
            "owner_reserved": false,
            "recommendation": "Use the amendment's anchor table. Alternative not taken: none"
          },
          {
            "id": "L3A-20",
            "design_ref": "design-3b 2 RS3 row, 3.6, 5 '3a's residuals' row",
            "design_assumed": "3a's residuals are R-3a-1..4 and E-1..E-3, unchanged by 3b",
            "at_r2": "Since RB-2c: R-3a-5/R-3a-8 (base deviations; (l), 122a); R-3a-6/R-3a-7 (base residuals, 121a); (lii) SI-4 and SI-6; (liii) SI-3's coverage limit and C-1; 125a's six admitted known-wrong answers (3a-15, -18, -24, -25, -27, -37), which R2's note leaves for 3b or later engine work. A Script's own top-level arguments takes MaterializeArgumentsBinding (L453, FF3), never 3b's RS3 route",
            "status": "changed",
            "consequence": "3b's residual table is stale. 3b takes none of these (engine E-1..E-3 outside the folder; FF3, AB1's rest and FF4 later) and predicts each unmoved; L3A-12 covers the arrow branches",
            "owner_reserved": false,
            "recommendation": "Name each residual in 3b's table as carried and unmoved. Alternative not taken: take R-3a-5 in 3b (FF3's materialisation is not 3b's row)"
          },
          {
            "id": "L3A-21",
            "design_ref": "design-3b 2 'Left' (AB1's other aliases), 3.5 not-taken (a), 5 R-3b-13",
            "design_assumed": "AB1's rest is a later 3x commit's; 3b reads only the model's aliases, not the bridge's",
            "at_r2": "3a took only the arguments alias (R2 note). 121a names R-3a-6 for the first commit that takes AB1's rest or the bridge's Annex B names; R-3a-7 is AB1 rest/FF4",
            "status": "holds",
            "consequence": "Neither R-3a-6 nor R-3a-7 is 3b's. R-3b-13 (bridge admits, model refuses, Script level) is R-3a-6's kind",
            "owner_reserved": false,
            "recommendation": "Name R-3b-13 for the same commit 121a names R-3a-6 for. Alternative not taken: keep R-3b-13 as an open residual with no named commit"
          },
          {
            "id": "L3A-22",
            "design_ref": "design-3b 2 'Left' NE1",
            "design_assumed": "NE1 left to later",
            "at_r2": "No namedEvaluationNameByOffset at 3a; R2's note leaves NE1 to later commits",
            "status": "holds",
            "consequence": "None",
            "owner_reserved": false,
            "recommendation": "Unchanged. Alternative not taken: none"
          },
          {
            "id": "L3A-23",
            "design_ref": "design-3b 5 F5 row, 7.2, 12 Q-155-61",
            "design_assumed": "F5 carried by name, no snippet; Q-155-61 drafted (recommended 'Leave them out')",
            "at_r2": "3a moved none of 3b's with/eval snippets [observed]. 104a answered Q-155-61 'Leave them out'. NEXT_Q is Q-155-86",
            "status": "holds",
            "consequence": "F5 stays 3b's by name, with no counterpart snippets",
            "owner_reserved": false,
            "recommendation": "Cite 104a; number any new question from Q-155-86. Alternative not taken: none"
          },
          {
            "id": "L3A-24",
            "design_ref": "design-3b 5 F5/X4 row",
            "design_assumed": "X4 'for 3b or later engine work' (records L428)",
            "at_r2": "3a nothing; 3b leaves the engine (103a)",
            "status": "holds",
            "consequence": "X4 is carried past 3b to engine work",
            "owner_reserved": false,
            "recommendation": "Unchanged. Alternative not taken: none"
          },
          {
            "id": "L3A-25",
            "design_ref": "design-3b 7.3 last paragraph, 9.4 snippet rows",
            "design_assumed": "3a's 51 snippets and RB-1b's are unmoved against 3a 'as 3a's design'; the 3 designed moves stop step d (count not stated)",
            "at_r2": "b1/c3a-r/d rows: 29 3a snippets moved and admitted (125a; admit-v13.tsv L2304-2332; global per (lv) R-1), with 117a's seven re-derived. c3a-d's stop was 58 = 29 x 2 (ref and prev). (lv) M-2: a 3a-24/3a-37 drift at a later commit is an unpredicted STOP",
            "status": "changed",
            "consequence": "3b's prediction is 'equal to b1/c3a-r/d', with no allow rows for the 29; step d stop=6 (3b-02, 3b-08, 3b-14 against $REF and prev); a 3a-24/37 drift is a new owner question",
            "owner_reserved": false,
            "recommendation": "The PREDICTION line reads stop=6 naming the three; the paper check derives the note count from check-step's classes against b1/c3a-r. Alternative not taken: carry design-3b's uncounted '3 move toward'"
          },
          {
            "id": "L3A-26",
            "design_ref": "design-3b 8, 9.4 B-1 probes",
            "design_assumed": "Every probe MATCHes at 3b as at 3a; the 100a probe is refused by DirectEvalSupport L736-748",
            "at_r2": "c3a-r/d: 85 MATCH, plus ff2-arrow-destructured DIFF (undefined vs 5), equal to $REF under 105a. blockargs-arrow-non-simple-after is read against its manifest from 3a and MATCHes. The three 3b probes MATCH. The 100a refusal is now the library's (EA0007, commit 2/115a)",
            "status": "changed",
            "consequence": "3b's probe prediction must carry the 105a exception",
            "owner_reserved": false,
            "recommendation": "Predict 85 MATCH plus ff2-arrow-destructured equal to $REF (105a). Alternative not taken: none"
          },
          {
            "id": "L3A-27",
            "design_ref": "design-3b 6 (step c, 90a)",
            "design_assumed": "A fail-then-pass taking is host timing; count not stated",
            "at_r2": "(lvi): a fail-then-pass counts stop=1 or 2, timing key only (ref, plus prev where A3_PREV is set); A3_PREV=b1/c3a-r, label map c -> c-35c. 3a: c3a-c 14.965 s; c3a-r-c 8.3x (3755/450), then 13.341 s",
            "status": "changed",
            "consequence": "3b's step c PREDICTION: stop=0, or on a fail-then-pass stop=2 on the timing key only, run-step rc 0 and the rerun's label taken; both takings failing stops to the owner",
            "owner_reserved": false,
            "recommendation": "Write it so in the PREDICTION line and the paper check. Alternative not taken: stop=1 ((lvi)'s recorded miscount)"
          },
          {
            "id": "L3A-28",
            "design_ref": "design-3b 9.5",
            "design_assumed": "e-eval-neg 694, e-annexb-neg 2102 (the 16 rows passed, as at the reference), e-class-neg 5924, equal row for row to 3a's observed rows",
            "at_r2": "c3a-r: 694/2102/5924 rows, stop=0, equal to c2r and $REF; the 16 global-*-eval-global-existing-block-fn-update rows passed [observed]",
            "status": "holds",
            "consequence": "The prediction stands against b1/c3a-r. 3a's step-e scan list (SI-4, SI-6, C-2, SI-3 shapes) concerns 3a's mechanisms, which 3b does not change",
            "owner_reserved": false,
            "recommendation": "Carry the list unchanged into 3b's paper check. Alternative not taken: re-scan 3a's shapes for 3b"
          },
          {
            "id": "L3A-29",
            "design_ref": "design-3b 9.1, 9.2",
            "design_assumed": "No move against 3a at steps a and b; 3b's new throws predicted not to fire",
            "at_r2": "Prev: c3a-r-a stop=0 note=1374; c3a-r-b stop=0 note=700, tests.rc 0. 3a's own compile-time throws (EntryReason, CheckBlockFunctionEntries, CheckHolderChain, the name check, M2) are unchanged by 3b",
            "status": "holds",
            "consequence": "None beyond listing 3a's throws beside 3b's",
            "owner_reserved": false,
            "recommendation": "List 3a's throws in 9.1. Alternative not taken: none"
          },
          {
            "id": "L3A-30",
            "design_ref": "design-3b 3.1-3.5, 6, 8 code anchors at 783e5759",
            "design_assumed": "Anchors at the base",
            "at_r2": "VisitIdentifier: fold L325-338, eval-code arguments L396-399, arguments under with L437-451, tail L456-476. VisitCallExpression: eval callee L106-110, ThisExpression L193, Execute call L220, with-callee branch L458-501. DirectEvalSupport: Execute L105/115/127, compiled(new Arguments(@this ?? context)) L248. FastCompiler: constructor L131, argsList L265-296/L334/L359 (still a parameter only). FastFunctionScope: GetVariable L988, flag L997. JSContext +34 after L1127. Unchanged: VisitProgram L283-296, VisitUnaryExpression L82-86, SemanticModel L1199-1201, JSGlobal L145",
            "status": "moved",
            "consequence": "Anchors re-cited; no mechanism change from the shift alone",
            "owner_reserved": false,
            "recommendation": "Add an anchor table to the amendment. Alternative not taken: none"
          },
          {
            "id": "L3A-31",
            "design_ref": "design-3b 3.1 BridgeRequestFor L126-146; 8 DirectEvalSupport L736-748",
            "design_assumed": "The compiler's goals come from BridgeRequestFor; the de3 probe is refused at DirectEvalSupport L736-748",
            "at_r2": "BridgeRequestFor is gone (commit 1's ParseProgram maps Module/Eval/Script, Parse.cs L37-68). The L736-748 refusal is gone (the library's EA0007)",
            "status": "gone",
            "consequence": "Both claims stand on new anchors: no dynamic-function goal is requested, and the probe still MATCHes",
            "owner_reserved": false,
            "recommendation": "Re-cite in the amendment. Alternative not taken: none"
          },
          {
            "id": "L3A-32",
            "design_ref": "3a amendment 3.1 and 10.7 (items placed on '3b or a later cleanup'); records (lvii) OP-8",
            "design_assumed": "design-3b predates these placements",
            "at_r2": "S-3 (c) DirectEvalSupport.EvalOptions (now L611) and SI-3 (b)'s comment (L159-162) are placed on '3b or a later cleanup'. Execute's lexicalBindings/parameterBindings/catchParameterNames and Capture* go to 'the commit that takes the Execute signature' (3b does not), so carry-forward 7's parameterBindings part stays open. CaptureDirectEvalPrivateNames goes to PN1's commit. FF1, TargetOf and ForLoopPreparation S-4 are not 3b's. 120a's five comments outside the folder stay through 3b",
            "status": "new",
            "consequence": "3b declares DirectEvalSupport.cs, so it must place S-3 (c) and SI-3 (b)",
            "owner_reserved": false,
            "recommendation": "Take S-3 (c)'s deletion (if still unread) and SI-3 (b)'s rewording in 3b, on SP-11's precedent, and leave the rest as placed. Alternative not taken: leave S-3 (c) and SI-3 (b) to a later cleanup"
          },
          {
            "id": "L3A-33",
            "design_ref": "design-3b 3.6 'tail-call hold'",
            "design_assumed": "3a's tail-call hold as design-3a 3.6 (a rethrowing catch)",
            "at_r2": "124a: an inner try/finally (CreateFunction.cs TryFinally(TryFinally(body, Empty), Pop)). R-3a-2 now gives RangeError (3a-24 and 3a-37, admitted by 125a)",
            "status": "changed",
            "consequence": "3b keeps it untouched (CreateFunction.cs is not 3b's); only the citation and the drift rule (L3A-25) change",
            "owner_reserved": false,
            "recommendation": "Cite 124a in 3.6. Alternative not taken: none"
          }
        ]
      },
      {
        "key": "carried-items",
        "summary": "I wrote /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/carried-items.md (612 lines, sha256 70fac28f…). It is paper only and was made with read-only git at R2 52425115. Nothing was built or run, and design-3b.md (b78c9cae) was not edited. It covers 28 carried items, CI-1 to CI-28, each with its anchor at R2, a status, the consequence for 3b and a placement.\n\n**118a's question.** My recommended reading is that 3b is not \"the first 3x commit whose rows read the compile's goal\". 3b's rows read each reference's answer, not the parse goal. The goal is chosen at FastCompiler.cs L180-194 before any 3b code runs. So 114a-M4 and SI-4 stay carried to a later 3x commit. One thing does change: 3b's lowering now depends on the answer's kind, so M4's single file (dynamic-import/usage-from-eval.js, which no gated step reads) lowers differently. The amendment should record that as a reading.\n\n**Conflicts found at R2 (all inside the compiler folder, so session points):**\n1. **3b's new route reaches 3a's `arguments` fallbacks.** At R2 the code 3b replaces (TryGetStaticIdentifierVariable) is also what program-scope `arguments` reads and writes fall back to (VisitIdentifier L311 and L417, VisitAssignmentExpression L219). That puts R-3a-3 and R-3a-8 within 3b's reach. R-3a-8 would move from `object` to `number` with no snippet [inference]. Recommended: 3b leaves the name `arguments` to 3a's route.\n2. **R-3a-4 (i) has no owner.** design-3a hands it to 3b's With part, but design-3b neither takes it nor names it. Recommended: record it as not taken and place it with a later 3x commit; no gated input reaches it.\n3. **The M3 plan conflicts with 3a's bindings (123a).** design-3b's plan reads the with object before 3a's holder or arrow binding of `arguments` that can lie between, which gives a wrong answer [inference]. Recommended: the gate stops at 3a's first entry, so 123a's rule (FastFunctionScope L732) carries unchanged.\n4. **3b-10's prediction rested on the failed inference (119a).** At 3a it prints the edition's answer `6:function:true:function:function` [run]. R-3b-8's \"kept at 3a's lowering, off the edition\" is withdrawn. If 3b produced design-3b's value it would be an away move and a step-d STOP. I predict it unmoved, and c3b3-09 unmoved at `2:2:1`.\n\n**The lost 3b's 16-row e-annexb STOP.** The reconciled fix (3.5) removes the cause for every Script alias the model lists [inference]. At 3a all 2102 rows pass [run]. Three gaps remain:\n- The pieces the fix uses (a stored host-argument list, the alias list) do not exist at R2; 3b adds them, and the model is available in the constructor to fill the list.\n- The engine's stale global mirror (R-3b-12) is already visible at 3a: c3b3-09's indirect eval prints `1` where the edition gives `2`.\n- The bridge-only alias case (R-3b-13, snippet 3b-17 at `function:2`) is unpredicted at 3b, so it is a possible step-d STOP. Recommended: trace it before mk-tree.\n\n**Other placements:**\n- 124a's held frame: no interaction with 3b's changes or tail calls.\n- 125a's 29 rows: any change at 3b is a step-d STOP. A 3a-24/3a-37 drift is a new owner question from Q-155-86, per (lv) M-2.\n- The RB-6b2 SI-1 comments, EvalOptions and the \"same list\" comment fold into 3b, since 3b declares those files.\n- 120a's five comments go to a later cleanup.\n- R-3a-1, R-3a-2 and R-3a-5 to R-3a-7 stay as recorded residuals: later 3x or later engine work.\n- Carry-forward 7's parameterBindings part goes to the records commit after 3b.\n- Carry-forward 35 stays for n+2b, together with any 3b admission text.\n\n**Owner-reserved (drafted, not decided):**\n- any new step-d snippet or development-only twin;\n- R-3b-13's other remedy, which reads 53b differently;\n- any engine, bridge or Runtime fix;\n- a RangeError drift at 3b.",
        "items": [
          {
            "id": "CI-1",
            "design_ref": "118a; rb6a amendment dddcaf31 3.1 and 10.5 (114a-M4); records L1023, L1025",
            "design_assumed": "The Eval goal is chosen at FastCompiler.cs L192-204 (L202-203) at R1, ahead of options.IsModule; no gated input; it goes to the first 3x commit whose rows read the compile's goal, and 3b's reconciliation says whether that is 3b",
            "at_r2": "C/FastCompiler.cs L180-188 build evalContext; L192-194 choose the goal (ParseGoal.Eval at L193, ahead of options.IsModule at L194); Parse.cs L40 and L45-47",
            "status": "moved",
            "consequence": "3b's rows (RS1 GetVariable half, RS2 With, RS3) read each reference's answer, not the goal, so 3b is not that commit. But 3b's lowering depends on the answer's kind (Inherited or Global), and the kind depends on the goal. So a module body compiled while eval code runs lowers its free names as eval code's [inference]. The reach is still the one file usage-from-eval.js, which no gated step reads",
            "owner_reserved": false,
            "recommendation": "[S] State in 3b's amendment: not 3b. Place it at a later 3x commit; record the answer-kind dependence as a reading beside M4. Alternative not taken: read 3b's rows as reading the goal, which would make 3b take M4, a parse change outside design-3b's rows"
          },
          {
            "id": "CI-2",
            "design_ref": "118a SI-4; (xliii)(2), (xliv)(4); amendment 10.5",
            "design_assumed": "RT/JSCode.cs L49-58: the cache key has no goal; the tiering recompile is a further reach; outside the compiler folder",
            "at_r2": "RT/JSCode.cs L49-58 hold (blob 5ae1e240 at base through R2). The tiering recompile is BI/Function/JSFunction.cs L399-447 (it re-parses the source as a Script); its gate is CreateFunction.cs L617-631. Direct eval compiles use DirectEvalSupport.cs L18-29, a cache that keeps nothing. HasOuterFunctionCaptures is set at FastFunctionScope.cs L997",
            "status": "new",
            "consequence": "design-3b 3.4 hands M3's flag over through the eval compile's code cache. At R2 that is the transient cache, so the key without a goal is never met. 3b's skipped walk (design-3b 3.1) changes the tiering gate's input (HasOuterFunctionCaptures), not the recompile's goal",
            "owner_reserved": false,
            "recommendation": "[S] Place it later, beside 114a-M4. 3b's amendment keeps M3's hand-over inside the compiler folder (never JSCode's key) and records the tiering-gate input as a reading. Any JSCode fix is the owner's (77a). Alternative not taken: measure SI-4's reach now"
          },
          {
            "id": "CI-3",
            "design_ref": "design-3a section 4 R-3a-1 (3a-18); E-2",
            "design_assumed": "M2 makes no shadow for an undeclared name; E-2 (engine) would cover it",
            "at_r2": "VisitIdentifier.cs L106-107 and L469-476; E/CallFrames.cs L512-529 (blob unchanged); 3a-18 = ReferenceError:undefined at c3a-r/d, admitted away by 125a",
            "status": "holds",
            "consequence": "3b's route for a Dynamic answer with a Global fallback and no storage is the run-time lookup, the same as 3a's, so it is unmoved [inference]",
            "owner_reserved": false,
            "recommendation": "[S] Not 3b: later engine work (E-2); a fix there is the owner's (77a, 103a)"
          },
          {
            "id": "CI-4",
            "design_ref": "R-3a-2 (3a-24, 3a-37); 124a",
            "design_assumed": "Deep tail recursion in a held frame gives RangeError",
            "at_r2": "Resolutions.cs L526-531 HoldsFrameBindings; CreateFunction.cs L474-475 and L496-511 (TryFinally(TryFinally(body, Empty), Pop)); admit-v13.tsv L2318 and L2324; both print RangeError, exit 0, at c3a-r/d",
            "status": "holds",
            "consequence": "3b declares neither CreateFunction.cs nor the predicate, and the snippets' references keep their storage under 3b's route [inference]; the output does not depend on depth unless the process aborts",
            "owner_reserved": false,
            "recommendation": "[S] Not 3b: later engine work (E-3, JSFunction.cs L1038-1055)"
          },
          {
            "id": "CI-5",
            "design_ref": "R-3a-3; design-3b 5 ('3a's residuals unchanged by 3b')",
            "design_assumed": "3b changes no holder, frame or walk, so 3a's residuals are untouched",
            "at_r2": "Eval top level: VisitIdentifier.cs L396-399 (run-time lookup). Program scope: after 3a's route (L362) declines, the read reaches TryGetStaticIdentifierVariable at L417 (and L311), and the write at VisitAssignmentExpression.cs L219",
            "status": "conflict",
            "consequence": "3b replaces TryGetStaticIdentifierVariable's body with its own route. A program-scope `arguments` answers Global (or Dynamic with a Global fallback), so 3b would take the run-time lookup where 3a's walk finds the root's materialised object. R-3a-3's program write and read forms can change [inference]; no snippet covers them",
            "owner_reserved": false,
            "recommendation": "[S] 3b's route leaves the name `arguments` to 3a's route and the base walk, as TryResolveEvalShadow's name test already does (design-3b 3.3). R-3a-3, R-3a-5 and R-3a-8 then stay as recorded. Alternative not taken: let the route reach them and predict the moves; a snippet for them would be [OWNER]"
          },
          {
            "id": "CI-6",
            "design_ref": "R-3a-4; design-3a 3.3 L498-504 and section 4 L784 ('RS2's With part (3b's)')",
            "design_assumed": "design-3a gives (i), a With entry between two 3a entries, to 3b; design-3b neither takes nor names it",
            "at_r2": "Resolutions.cs L431-506 ArgumentsChain and L508-520 CreateHolderArguments; VisitIdentifier.cs L362-366 apply the with lookup to the innermost entry only",
            "status": "conflict",
            "consequence": "An `arguments` reference with 3a's entries returns at L362-366, so it never reaches design-3b's With route; the hand-off from 3a has no owner. No population reaches (i) or (ii)",
            "owner_reserved": false,
            "recommendation": "[S] Record R-3a-4 (i) and (ii) as not taken by 3b and place them at the later 3x commit that owns the `arguments` binding (FF3 / AB1's rest). Alternative not taken: take (i) in 3b by changing ArgumentsChain; its evidence would need a new snippet, which is [OWNER]"
          },
          {
            "id": "CI-7",
            "design_ref": "R-3a-5; 122a; 117a amendment 4.4",
            "design_assumed": "VisitIdentifier.cs L426 and L478-522 at R1 materialise a Script's top-level `arguments`",
            "at_r2": "VisitIdentifier.cs L453 and MaterializeArgumentsBinding L522-566; 3a-10 and 3a-21 field 2 print `object` at c3a-r/d",
            "status": "moved",
            "consequence": "The top-level read returns at L453, inside the `arguments` branch (L349-454), before L463, so 3b's route never reaches it. Its spread into program-scope arrows is CI-5 and CI-10",
            "owner_reserved": false,
            "recommendation": "[S] Not 3b: later 3x (FF3); a recorded base deviation ((l), 122a)"
          },
          {
            "id": "CI-8",
            "design_ref": "R-3a-6; 121a",
            "design_assumed": "The bridge's Annex B names for an arrow ignore its parameters; named for the first commit that takes AB1's rest or the bridge's Annex B names",
            "at_r2": "P/Bridge/BridgeScopes.cs L27-30, L172, L188 RegisterAnnexB (blob 5bf03ef9 at base through R2); 3a-38 prints `undefined` at c3a-r/d",
            "status": "holds",
            "consequence": "3b reads only the model's Script-scope aliases (design-3b 3.5), does not read the bridge's list, and leaves AB1's other aliases to a later commit (design-3b 2). Arrow Annex B names are outside its reach",
            "owner_reserved": false,
            "recommendation": "[S] Not 3b: later 3x (AB1's rest). A bridge fix is outside the compiler folder and is the owner's (121a, 83a)"
          },
          {
            "id": "CI-9",
            "design_ref": "R-3a-7 (3a-41)",
            "design_assumed": "VisitBlock.cs L84-88 at R1: the body's lexical-flagged `var arguments` blocks the copy-out",
            "at_r2": "VisitBlock.cs L98-102 (CreateVariable at L101)",
            "status": "moved",
            "consequence": "3b does not declare VisitBlock.cs; no reach",
            "owner_reserved": false,
            "recommendation": "[S] Later 3x (AB1's rest / FF4); a recorded base residual"
          },
          {
            "id": "CI-10",
            "design_ref": "R-3a-8 (M2 case (ii)); 117a amendment 4.4",
            "design_assumed": "A program-scope arrow eval boundary's `arguments`, read after a top-level read, keeps the root's object (`object`), an unmoved base deviation",
            "at_r2": "VisitIdentifier.cs L408-429; the static lookup at L417 finds the root object once 3a's route declines (Resolutions.cs L455-458)",
            "status": "conflict",
            "consequence": "Under design-3b 3.1 the answer is Dynamic(SloppyDirectEval) with fallback Global, so there is no storage and the read falls to the run-time lookup at L426-429. That finds the eval's var on the arrow's frame: `object` becomes `number`, an undesigned toward move with no snippet [inference]",
            "owner_reserved": false,
            "recommendation": "[S] As CI-5: keep `arguments` off 3b's route so R-3a-8 is unchanged. Alternative not taken: take the move; it has no snippet and depends on compile order"
          },
          {
            "id": "CI-11",
            "design_ref": "RB-6b SI-4 ((lii)); RB-6c scan list",
            "design_assumed": "`delete arguments` in a holder arrow at program scope or eval code's top level; recorded beside R-3a-3",
            "at_r2": "VisitUnaryExpression.cs L67-84 (blob ea18075f unchanged); the L82 call is TryGetStaticIdentifierVariable",
            "status": "holds",
            "consequence": "At 3a the walk finds the holder's binding, and L102-108 emit DeleteIdentifier. At 3b the answer gives no storage, and L83-84 emit DeleteIdentifier. Same call, so unmoved [code reading]. RB-6c's scan found none of the 63 sites in a holder",
            "owner_reserved": false,
            "recommendation": "[S] Record the reading in 3b's amendment; the shape goes to a later 3x commit with R-3a-3"
          },
          {
            "id": "CI-12",
            "design_ref": "RB-6b SI-6 ((lii))",
            "design_assumed": "A block or switch-case `function arguments` at Script or global-eval top level is classed global-backed",
            "at_r2": "Resolutions.cs L462-466",
            "status": "holds",
            "consequence": "design-3b's alias list may include `arguments`. It matters only at L311 and L417, where the walk finds the same binding, so unmoved [inference]; with CI-5's exclusion it is not reached at all. Scan: 0 real shapes",
            "owner_reserved": false,
            "recommendation": "[S] Record the reading; rely on CI-5's exclusion. Alternative not taken: filter `arguments` out of the alias list"
          },
          {
            "id": "CI-13",
            "design_ref": "RB-6b2 correction C-2; (liii) SP-C1",
            "design_assumed": "A holder or SloppyDirectEval-first eval arrow in the parameter expressions of an arrow whose eval is in its body only throws in the consistency checks",
            "at_r2": "CreateFunction.cs L348-352; Resolutions.cs L144-172 and L293-321; VisitIdentifier.cs L37-39 (name test) and L109 (check)",
            "status": "holds",
            "consequence": "design-3b's M5 narrows the name test to `arguments`, so references named `eval` and `undefined` now reach CheckCrossedBoundaries, which widens C-2's exposure. RB-6c's scan (snippets-d-82 includes 3b's 27) found only T052239, with literal parameters, and 3a-48/49, so no gated input holds those names there",
            "owner_reserved": false,
            "recommendation": "[S] Record the widened name set and the scan reading in 3b's amendment; the shape goes to a later 3x commit"
          },
          {
            "id": "CI-14",
            "design_ref": "(liii) SI-3 coverage limit",
            "design_assumed": "A chain ending Partial at an existing arrow eval shadow of `arguments` leaves that boundary uncompared",
            "at_r2": "Resolutions.cs L448-454, L468-469, L368-404",
            "status": "holds",
            "consequence": "3b changes neither ArgumentsChain nor CheckHolderChain; no reach; scan 0",
            "owner_reserved": false,
            "recommendation": "[S] Later 3x, as a known limit of 3a's own check"
          },
          {
            "id": "CI-15",
            "design_ref": "120a; amendment 10.7",
            "design_assumed": "Five comments outside the compiler folder name SyntaxValidation; they stay through 3a and 3b",
            "at_r2": "Ast/AstVariableDeclaration.cs L20; Ast/AstMapVisitor.cs L24; Parser/Bridge/BridgeTokens.cs L29; Portable.Compiler/PortableCompiler.cs L18; Integration.Tests/Issue695Tests.cs L33; all unchanged",
            "status": "holds",
            "consequence": "All are outside the compiler folder, so 3b does not reach them",
            "owner_reserved": false,
            "recommendation": "Later cleanup after the commit-3 series (120a decided this); 3b's carried list names them"
          },
          {
            "id": "CI-16",
            "design_ref": "S-4 inside the compiler folder (SP-12)",
            "design_assumed": "ForLoopPreparation.cs L17's <see cref=\"SyntaxValidation\"/>",
            "at_r2": "C/ForLoopPreparation.cs L17 (holds); FastCompiler.cs L165, L455-456 and DirectEvalSupport.cs L619 are accurate history, not items",
            "status": "holds",
            "consequence": "3b does not declare the file",
            "owner_reserved": false,
            "recommendation": "[S] Later compiler-folder cleanup, or a 3x commit that declares the file"
          },
          {
            "id": "CI-17",
            "design_ref": "RB-6b2 SI-1 ((liii)); correction C-1",
            "design_assumed": "The comments overstate where the holder chain is compared; fold the fix into any later remake made for another cause",
            "at_r2": "Resolutions.cs L288-292 and L360-366",
            "status": "holds",
            "consequence": "3b declares Resolutions.cs (MapNameReferences and its helpers), so 3b is the next change of the file made for another cause",
            "owner_reserved": false,
            "recommendation": "[S] Fold the two comment corrections into 3b, comment only. Alternative not taken: a later cleanup"
          },
          {
            "id": "CI-18",
            "design_ref": "123a record 70d0e25c; design-3b 3.4 items 1-3 (M3/M7)",
            "design_assumed": "The rule keeps every `arguments` eval shadow out of GetWithFallbackVariables for the with and direct-eval overlays. design-3b's M3 plan consults the with objects inside the owner function, then the function's `arguments` binding",
            "at_r2": "FastFunctionScope.cs L710-742 (rule at L732); VisitCallExpression.cs L665-672 (used at L113) and L688-695; VisitWithStatement.cs L34; JSContext.cs L1161-1163 and L699-743",
            "status": "conflict",
            "consequence": "3.4 items 1-2 leave both overlays as they are, so the rule carries. But the M3 gate ignores 3a's holder or arrow binding of `arguments` that can stand between the eval and the with (a holder or arrow made inside the with). Reading the with object first gives `number` where the edition gives `function` [inference]",
            "owner_reserved": false,
            "recommendation": "[S] Re-derive M3's gate against 3a's entries: stop at the first 3a entry and fall back to the base run-time route, which finds 3a's frame binding; 123a stays unchanged. Add the shapes to the paper scan list. Alternative not taken: keep the gate and record a residual if the scan finds nothing. A new snippet or twin would be [OWNER] (Q-155-86)"
          },
          {
            "id": "CI-19",
            "design_ref": "124a amendment 9a1bf750 (2.4, 5)",
            "design_assumed": "The inner try/finally holds the frame; tail calls are blocked inside held bodies",
            "at_r2": "CreateFunction.cs L474-511; Resolutions.cs L526-531; DirectEvalSupport.cs L131-141 (non-eval fallback: JSTailCall or InvokeFunction, same Arguments); VisitCallExpression.cs L220",
            "status": "holds",
            "consequence": "3b changes no held predicate. Its with-callee `this` change rides the same Arguments on both paths. Every M3 plan call stands in a with body or a held arrow (clause ii; 3b-14 is held), so it is never a proper tail call [inference]. 3a-24/37 are unmoved",
            "owner_reserved": false,
            "recommendation": "[S] Record these readings in 3b's amendment; no change"
          },
          {
            "id": "CI-20",
            "design_ref": "125a 1b5d3f24 (+ correction 03eacc6c); (lv) R-1 and M-2; R2 README L1539-1542",
            "design_assumed": "29 global exact d|snippet rows (23 toward, 6 away); a 3a-24/37 drift at a later commit is an unpredicted STOP and a new owner question",
            "at_r2": "admit-v13.tsv L2304-2332 (d38bb7a8; 3a-24 at L2318, 3a-37 at L2324), list 4fc1838b; c3a-r/d outputs equal the sums",
            "status": "holds",
            "consequence": "Any change at 3b to one of the 29 is a move against b1/c3a-r with no allow row: a step-d STOP. A RangeError drift goes to a new question from Q-155-86 (Q-155-85 was released). 3b predicts all 29 unmoved [inference]",
            "owner_reserved": false,
            "recommendation": "[S] 3b's paper check and prediction lines state all 29 unmoved. Draft the drift question only if a drift occurs; the drift itself is the owner's under (lv)"
          },
          {
            "id": "CI-21",
            "design_ref": "82a, 83a; records L403-L416, L480, L501-L516, L579-L584; design-3b 3.5, 5 (R-3b-12, R-3b-13), 9.5",
            "design_assumed": "The cause is RS3 sending a Script alias's Global answer to ResolveIdentifier, which reads the stale globalVars mirror. The fix keeps the alias's storage (GlobalAnswerHasStorage at three sites, with programAnnexBAliasNames from the model). Prediction: e-annexb-neg 2102 equal to 3a's",
            "at_r2": "VisitProgram.cs L283-296 (property storage; holds); JSContext.cs L1625, L1656, L1667, L699-743; argsList is a constructor parameter only (FastCompiler.cs L120-131, L265-295, L334, L359); no IsHostArgumentName or programAnnexBAliasNames exists; the model is in hand at L192-198; ArgumentsAliasVarScopeOf at Resolutions.cs L229-243. c3a-r e-annexb-neg = 2102 rows equal to c2r and $REF",
            "status": "changed",
            "consequence": "The reconciled fix removes the trigger for every alias the model lists, so the 8 files' 16 rows should pass [inference]; 3b must add the missing pieces. R-3b-12 is live at 3a (c3b3-09 = 2:2:1, field 3 stale). R-3b-13 keeps the mechanism: 3b-17 (`function:2` at 3a) is unpredicted at 3b, so it is a possible step-d STOP. 79a/82a's files are moot (89a)",
            "owner_reserved": false,
            "recommendation": "[S] Carry the fix, filling the alias list in the constructor from model.Scopes with the 59b walk. Trace 3b-17 before mk-tree and predict it, or record the STOP risk. R-3b-12 goes to later engine work. Alternative [OWNER]: design-3b's not-taken bridge-list remedy, which reads 53b differently"
          },
          {
            "id": "CI-22",
            "design_ref": "119a; design-3b 7.3 and R-3b-8; amendment 10.6",
            "design_assumed": "3b-10 = 5:number:false:number:number at 3a and 3b, kept at 3a's lowering, off the edition; c3b3-09 fields 2-3 unpredicted",
            "at_r2": "c3a-r/d: 3b-10 = 6:function:true:function:function; c3b3-09 = 2:2:1; 3b-14 = object; 3b-02 = false:undefined; 3b-08 = undefined; 3b-17 = function:2. The route sits at InternalUpdateExpression.cs L80",
            "status": "changed",
            "consequence": "R-3b-8's 'off the edition at 3a' is withdrawn: 3a gives the edition's answer. If 3b produced design-3b's value, it would be an away move and a STOP. Re-derived: site (a) reuses 3a's walk, and without storage it is the run-time lookup, so unmoved at 6:function:true:function:function [inference]; c3b3-09 unmoved at 2:2:1",
            "owner_reserved": false,
            "recommendation": "[S] Re-derive in 3b's amendment (119a) with these values in the development expected file; do not edit snippets-3b/expected.tsv"
          },
          {
            "id": "CI-23",
            "design_ref": "77a, 103a; design-3a section 4 (E-1 to E-3; F5, X4, R-3 (e), X3-K, X3-N); R2 README L1542",
            "design_assumed": "Engine fixes and away residuals are for 3b or later engine work; the six admitted wrong answers (3a-15, -18, -24, -25, -27, -37) remain",
            "at_r2": "E-1 JSContext.cs L699-743; E-2 CallFrames.cs L512-529; E-3 JSFunction.cs L1038-1055; all unchanged",
            "status": "holds",
            "consequence": "3b changes no engine file. The six outputs are pinned by 125a's exact rows, so any 3b effect on them is a STOP",
            "owner_reserved": false,
            "recommendation": "[S] 3b takes none; later engine work. Alternative [OWNER]: any engine fix in 3b (outside the folder); an in-folder escape fix would also move 3a-15, a STOP"
          },
          {
            "id": "CI-24",
            "design_ref": "3a carried list S-3 (c), SI-3 (b) (amendment 3.1; RB-5-2a3 SI-3)",
            "design_assumed": "DirectEvalSupport.cs EvalOptions (unread, 'left for commit 3') and the 'same list' comment go to 3b or a later cleanup",
            "at_r2": "DirectEvalSupport.cs L606-611 (EvalOptions; no reader by git grep) and L156-162 ('the same list'); the file is unchanged from R1 to R2",
            "status": "moved",
            "consequence": "3b declares DirectEvalSupport.cs for M3's run-time half",
            "owner_reserved": false,
            "recommendation": "[S] 3b deletes EvalOptions with its doc comment and rewords the 'same list' sentence (an empty record for the outer eval program ahead of the outer's records; for strict outer code an empty chain that does not inherit). Alternative not taken: a later cleanup"
          },
          {
            "id": "CI-25",
            "design_ref": "3a carried list: CaptureDirectEvalPrivateNames, FF1's forward reference, jump fallbacks, Execute parameters",
            "design_assumed": "Each goes to the 3x commit owning PN1, FF1, TargetOf or the Execute signature, or to a later cleanup",
            "at_r2": "VisitCallExpression.cs L773-787; FastCompiler.cs L455-456; FastCompiler.cs L565 and VisitBreakStatement.cs L17; DirectEvalSupport.cs L105, L115, L127, L186, L467-470; VisitCallExpression.cs L111, L115, L209, L747-758",
            "status": "moved",
            "consequence": "There is no reach as long as 3b adds M3 as its own helpers without changing Execute's signature; a signature change would make 3b owe these parameters' removal",
            "owner_reserved": false,
            "recommendation": "[S] Later 3x; 3b's amendment states that Execute's signature is unchanged. Alternative not taken: pass M3's flag as an Execute parameter"
          },
          {
            "id": "CI-26",
            "design_ref": "Carry-forward 7 (parameterBindings part); reading (t); (lvii) OP-8",
            "design_assumed": "The parameterBindings gap ('arguments' left out of FDI's parameterBindings) was carried to the records and discharged only at the lost R2",
            "at_r2": "CreateFunction.cs L965-994 (adds `arguments` only when a non-arrow body hoists or declares it); VisitCallExpression.cs L115, L747-758; DirectEvalSupport.cs L467-470 read it for `eval` only; the library refuses the 100a shape (EA0007)",
            "status": "holds",
            "consequence": "3b does not change the capture of parameter bindings; the item stays open",
            "owner_reserved": false,
            "recommendation": "[S] The records commit after 3b records the fresh reading (the gap stands; no compiler check reads it since commit 2; the library refuses the shape) and discharges 7's part, beside (lviii)'s corrections. Alternative not taken: keep it open until parameterBindings is removed"
          },
          {
            "id": "CI-27",
            "design_ref": "Carry-forward 35; (lvii) OP-7",
            "design_assumed": "Admission files are filed by R2's route at n+2b; 125a's text joins them",
            "at_r2": "R2 README L1544-1548 (texts on the backup branch); admit-v13.tsv has no 3b row; 3a answers of 3b-02, 3b-08, 3b-14 confirmed at c3a-r/d",
            "status": "holds",
            "consequence": "3b's three designed toward moves stop step d under 101a's form (Q-155-7); any dated admission text that follows joins 35's list",
            "owner_reserved": false,
            "recommendation": "[S] 3b's reconciliation names any 3b admission text under 35 for n+2b. Alternative not taken: file it in the records commit after 3b"
          },
          {
            "id": "CI-28",
            "design_ref": "90a; (lvi); design-3b 6",
            "design_assumed": "A fail-then-pass step c is host timing for the redo's 3b; both takings failing stops to the owner",
            "at_r2": "A3_PREV = b1/c3a-r (commit-id '3a 5f29310f'; label map c9f5ff20, c -> c-35c); the timing test's sources hold no Identifier reference",
            "status": "holds",
            "consequence": "3b's PREDICTION: stop=0 at a passing first taking. A timing-only fail gives stop=2 (ref and prev); the stage continues and the label map takes the passing rerun",
            "owner_reserved": false,
            "recommendation": "[S] 3b's paper check derives the count from cmd_stepc_class as (lvi) orders"
          }
        ]
      }
    ],
    "pred": {
      "steps": [
        {
          "step": "a",
          "keys": "a|P|<id>|<variant> and a|K|<id>|<variant> (106963 each; c3a-r/a/rows.tsv f3242ad8, 213926 rows); answer outcome|type|message; judged against b1/c3a-r/a row by row and against $REF/a by the list",
          "design_prediction": "design-3b 9.1: no move against 3a (no parser or early-error change); 3b's new compile-time throws (duplicate offset over every reference D-04; eval/undefined now reaching 3a's throwing lookup and CheckCrossedBoundaries D-11; M7's FunctionFactsOf miss D-32) predicted never to fire. Holds at real 3a.",
          "against_commit3a": "no move predicted; every P and K row equal to c3a-r/a, incl. L141 a|K|J000072|sloppy accepted|-|- and L3933 a|K|J001979|sloppy accepted|-|-. A 3b throw would be a K STOP no row can meet.",
          "against_ref": "the 1374 reference NOTEs 3a carries (all admitted by admit-v13.tsv, unchanged); nothing new. Predicted SUMMARY a stop=0 note=1374 rows=213926 rc=0.",
          "rows": [],
          "open": "none beyond the throw risks named (code review before mk-tree)."
        },
        {
          "step": "b",
          "keys": "b|dump|<id>|<variant> (L1-L106963), b|test|<project>|<test> (L106964-L107196, part D), b|unclassified|<entry>|<id>|<variant> in part C's two-field form '<outcome> <type>' (classify-prev/-prev-k judged against 3a by prev_judge; classify-ref/-ref-k by the list), b|partc|... (reference only, partc_rows_check: 699 P/dump, 673 K at 3a), codes-K/codes-P/codes-ids (derived from refused step-a rows; not compared)",
          "design_prediction": "design-3b 9.2: parser-sha256 and pass column unchanged; every closure-sensitive suite passes (CaptureLayout L107003-13, CapturedNumericLocal L107014-37, CapturedScopeCallback L107038-60, Issue828WithClosureUnscopables L107161-63, Issue921EvalWithOrdering L107186-90, Issue912LabeledFunction L107173-80, ModuleScopeIsolation L107191-95); IsHostArgumentName has no gated reach.",
          "against_commit3a": "no move; classify-prev and classify-prev-k predicted header-only (as at c3a-r, 29f79a37), so prev_judge never sees a part-C key; codes-* predicted equal (not judged).",
          "against_ref": "700 NOTEs carried (the two K part-C rows refused SyntaxError -> accepted - admitted by admit-v13.tsv:2135, :2137). Predicted b stop=0 note=700 rows=107196 rc=0, tests.rc 0.",
          "rows": [],
          "open": "none."
        },
        {
          "step": "c",
          "keys": "c|<project>|<test> (7552), outcome multiset; prev = b1/c3a-r/c-35c/rows.tsv (label map c9f5ff20 c -> c-35c; 94df923a, equal to $REF/c); timing key DeclarationDenseSourceTests.ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount at L412 ['Passed']; 92a warning check vs $REF",
          "design_prediction": "design-3b 6/9.3: no test moves; timing sources hold no Identifier reference (r=0, a=0); Script-alias sources (Issue634 L1973-84, Issue617 L1874-94, Issue667 L2198-2210, Issue761 L3436-3505, MinifiedSourceTests L6452-6508, CompilerTests L126-409) keep 3a's storage read via site (a).",
          "against_commit3a": "no move: c stop=0 note=0 rows=7552 rc=0. On 90a's fail-then-pass, per (lvi) from cmd_stepc_class: c stop=2 (timing key only, ref and prev), c-35c stop=0, run-step rc 0, label c -> c-35c; both failing stops to the owner.",
          "against_ref": "none admitted or needed; the timing STOP against $REF is one of (lvi)'s two.",
          "rows": [],
          "open": "none (not stop=1, (lvi)'s recorded miscount)."
        },
        {
          "step": "d",
          "keys": "d|vec|<id> (111377, L340-L111716), d|probe|<id> (171, L87-L257), d|snippet|<name> (82, L258-L339; sha256 of normalised output), d|b1probe|<id> (86, L1-L86; not compared in either loop: probes-b1.txt MATCH/DIFF under 99a, and 105a's list L10 ff2-arrow-destructured against $REF, L12 blockargs-arrow-non-simple-after against manifest from 3a)",
          "design_prediction": "design-3b 7.3/9.4: three designed toward moves 3b-02 false:undefined -> true:fn, 3b-08 undefined -> number, 3b-14 object -> number; 3b-17 unpredicted (R-3b-13); everything else unmoved. Re-derived: 25 of 27 3a cells hold; 3b-10 is 6:function:true:function:function at 3a (119a) and predicted unmoved at 3b; c3b3-09 2:2:1 at 3a and 3b; 3b-14's move needs the M3/M7 gate restated on offsets (D-18), else unmoved.",
          "against_commit3a": "3 snippet STOPs (not admitted against ref): prev c3a-r/d L310 sha256:10d7ff0d..., L316 sha256:26bc4aa6..., L322 sha256:80ab6190...; 125a's 29 rows, V015-FF5 (L218) and ff5/0004 (L38178) equal against 3a (no allow row needed); b1probes 85 MATCH + ff2 INFO against $REF. Predicted d stop=6 note=183 rows=111716 rc=10 (stop=4 with design-3b's literal gate; +2 if 3b-17 moves; +2 per 3a-24/37 drift).",
          "against_ref": "183 NOTEs carried: 152 commit 1-2 rows, V015 (2259), ff5/0004 (2149), 125a's 29 (L2304-L2332, all 29 exact sums checked equal to c3a-r and $REF). No 79a row exists in admit-v13.tsv (89a). 3b-02/08/14 have no admit row: STOP each, owner-reserved (O-1, 101a/125a form vs 79a form).",
          "rows": [
            "# d\td|snippet|3b-02-eval-call-under-with-this\tsha256:10d7ff0d2055949fe7a5aefded46b616eb60b649ca019af9053a2a144bce9986\tsha256:afa2b6db1f4f7eb817e0321b1d241898f8e33c35c3a2b9dad86612b605da27d7\t(CONDITIONAL comment; file only after an owner admission)",
            "# d\td|snippet|3b-08-eval-declares-undefined\tsha256:26bc4aa6ddcb0afd86662d767c5b8d6de00ba2fd29dee7e69dfb65fca6caf100\tsha256:01e90b26992ad93b07f1d5233f1c13eab438f0f5ffcf747eff423731bf1271da\t(CONDITIONAL comment)",
            "# d\td|snippet|3b-14-arrow-eval-arguments-captured-with\tsha256:80ab619050d49be19ccfdd1ecc3b40552d418e89f926674eb57b94537ce5d976\tsha256:0d996fd7bd37861dc65c1209e26363f9a053cecf771f383c435a629b5a26afc0\t(CONDITIONAL comment; needs D-18's gate)"
          ],
          "open": "O-1 [OWNER] admission of the three (drafted Q-155-86, unasked; session recommends asking at the stop); O-2 [OWNER] 3b-17 move and the not-taken R-3b-13 remedy (paper leans to an away move); O-3 [OWNER] 3a-24/3a-37 drift ((lv) M-2); S-3 D-18's gate must be in the RB-8 amendment."
        },
        {
          "step": "e-eval-neg",
          "keys": "e|<path>|<variant> status only (694 rows; c3a-r 5321421e, equal to $REF and c2r; 660 passed, 34 skipped); any status move either way is a STOP against both",
          "design_prediction": "design-3b 9.5: 694 equal to 3a's; direct/global-env-rec-with.js builds an inherited-arguments plan whose eval code names no arguments; the 192 IA files refused by the library (115a) before any 3b path.",
          "against_commit3a": "no move: L397/L398 direct/global-env-rec-with.js passed, L605/L606 indirect passed, unchanged. stop=0 note=0.",
          "against_ref": "none needed (equal).",
          "rows": [],
          "open": "none."
        },
        {
          "step": "e-annexb-neg",
          "keys": "e|<path>|<variant> status only (2102 rows; c3a-r b4c9c12e, equal to $REF and c2r; 1999/99/4)",
          "design_prediction": "design-3b 9.5: 2102 equal to 3a's; the lost c3b2's 16-row STOP (8 direct global-*-eval-global-existing-block-fn-update.js x original/terser) predicted passed. Its cause (records L501-L516): RS3 sent a Script alias's Global answer to ResolveIdentifier, which reads the stale globalVars mirror first. The reconciled design's B-1c2s fix (sites a, b, c; programAnnexBAliasNames from the model, D-22) keeps the property storage real 3a reads (no dispatch at 3a), so it removes the cause [inference]; the 3 createdynfn-*-comment-params files are Static parameters; the 32 eval-code undefined files keep the base fold.",
          "against_commit3a": "no move: the 16 rows passed at c3a-r L775/776, 815/816, 855/856, 895/896, 935/936, 975/976, 1015/1016, 1055/1056 (indirect twins L1103-L1384 also passed). A recurrence would read stop=32 (16 ref + 16 prev).",
          "against_ref": "none needed (equal).",
          "rows": [],
          "open": "recurrence only if the alias list misses these names or site (a) is gated (e.g. IsStrictMode): a code-review check before mk-tree. R-3b-12 (engine mirror) stays outside the folder."
        },
        {
          "step": "e-class-neg",
          "keys": "e|<path>|<variant> status only (5924 rows; c3a-r da520194, equal to $REF and c2r; 5144/747/33)",
          "design_prediction": "design-3b 9.5: 5924 equal to 3a's (class code strict: no alias, no with, no sloppy-eval Dynamic answer; IA files are early errors). Never run at any 3b.",
          "against_commit3a": "no move [inference]; stop=0 note=0.",
          "against_ref": "none needed (equal).",
          "rows": [],
          "open": "whether the e steps are taken after step d's predicted STOP is the brief's choice (S-6 recommends taking them in the same launch)."
        }
      ],
      "summary": "I wrote the two RB-8 files, on paper only. Nothing was built, launched or committed, and no v13 script ran. design-3b.md (b78c9cae) is unedited, and its MANIFEST still checks.\n\nFiles:\n- /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/predictions-vs-commit3a.md (sha256 9d49c788)\n- /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/allow-prev-3b.tsv (sha256 bf149aa4; draft)\n\nFindings:\n\n1. **Step d is the only step predicted to move, and it stops.** 3b's three designed snippet moves are all toward the edition and equal to node:\n   - 3b-02: false:undefined -> true:fn\n   - 3b-08: undefined -> number\n   - 3b-14: object -> number\n\n   admit-v13.tsv (d38bb7a8) admits no 3b snippet. Its only snippet rows are 125a's 29 (L2304-L2332), and it holds no 79a row (89a). So each move gives two STOPs, against $REF and against 3a: predicted d stop=6 note=183 rows=111716.\n\n2. **The 183 reference NOTEs carry from 3a.** They are 152 rows from commits 1 and 2, V015 (admit 2259), ff5/0004 (2149) and 125a's 29. I checked that all 29 sums equal c3a-r's and $REF's rows. At 3b none of them needs an allow row.\n\n3. **Steps a, b, c and e move nothing** beyond what 3a already moved:\n   - a: stop=0 note=1374\n   - b: stop=0 note=700 (classify-prev and classify-prev-k predicted header-only; the codes files are not compared)\n   - c: stop=0 note=0, compared with b1/c3a-r/c-35c. On a fail-then-pass under 90a it reads stop=2, the timing key only against $REF and against 3a, as (lvi) counts it.\n   - e: 694, 2102 and 5924 rows, stop=0, equal to c3a-r and $REF.\n\n4. **The lost 3b's 16-row e-annexb-neg STOP should not recur** (an inference, not run). Its cause was the Script alias's Global answer going to ResolveIdentifier, which reads the stale globalVars entry first. design-3b's fix keeps the alias's property storage, which is what real 3a reads. The 16 rows are passed at c3a-r (L775/776 ... L1055/1056). If it did recur, v13 would read stop=32.\n\n5. **Two predictions change, and one now depends on the amendment:**\n   - 3b-10 is 6:function:true:function:function at 3a (119a's failed inference), predicted unmoved at 3b.\n   - c3b3-09 is 2:2:1 at 3a, predicted unmoved at 3b.\n   - 3b-14 moves only if the M3/M7 gate is restated on offsets (design-to-code D-18). As design-3b words it, 3b-14 stays at object and d reads stop=4.\n\n6. **Allow file: no data row.** 98a's \"admitted against the reference\" fails for all three moves. The three rows are in the file as comments, previous answers copied from c3a-r/d L310, L316 and L322. I recommend (session point) listing this 0-row file as A3_ALLOW before 3b's first launch.\n\nOwner-reserved (drafted, none asked or decided):\n- O-1: how to admit the three moves. I drafted Q-155-86 but did not ask it. The precedents differ: 79a admitted the lost 3b's moves before it ran; 101a and 125a asked at the stop for 3a. The session's recommendation is to ask at the stop.\n- O-2: 3b-17 (R-3b-13) is unpredicted. The paper leans to an away move (+2 STOPs if it moves). The remedy design-3b did not take reads 53b differently.\n- O-3: a 3a-24 or 3a-37 drift at 3b ((lv) M-2).\n- O-4: reading c3b3-09's field 3 as the cause of R-3b-12.\n\nSession points S-1 to S-6 are in section 9 of the predictions file, each with its alternative not taken."
    },
    "amend": "RB-8 amendment author: done, paper only. Nothing was built, launched or run: no dotnet, node or v13 script, no commit, push or fetch. Reads were of recorded files and the readers' copies under rb8/read/r2, plus sha256sum. The only writes were two files under rb8: the amendment, and a python3 -I in-place edit of that same file for four citation fixes. design-3b.md was not edited (still b78c9cae) and config-v13.sh was not read.\n\n**Written**\n- /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/design-3b-amendment-2026-12-15.md (sha256 65d67383c72a666d643536bd4fc5298c5b7ab28b881ac15c9f97e5701f2604bd, 564 lines)\n- /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/MANIFEST.sha256 (sha256 d4c49c739c683eb2ff02be94be73284b9b19a3cb8eaa95527a79b2c795eac3fb). It has 48 entries: the amendment, the four reader/prediction files, allow-prev-3b.tsv (bf149aa4), read/SHA256SUMS and the 41 read/ copies. All check OK.\n\n**The amendment, by section**\n1. **What it is and what binds it.** 104a, 114a and 117a-125a are quoted, with 59b and rulings (xlix)-(lviii). (lvi) is quoted verbatim.\n2. **Anchors.**\n   - A table of the anchors that held or moved.\n   - Changes A-1 to A-19, each with its corrected anchor and the smallest mechanism change:\n     - the map is built in 3a's MapResolutions on the parse thread, carried by ParseResolutions;\n     - 3b's own entry is (Offset, Name, Kind, FallbackKind, HasWithEntry) with a lookup that does not throw;\n     - `arguments` keeps the base walk at the head of the dispatch;\n     - M2 is 3a's CheckCrossedBoundaries, with no second count throw;\n     - M5 is narrowed, which widens the reach of 3a's throwing lookup;\n     - M8 reads FallbackKind from 3b's map;\n     - M1 is met because the loop does not exist, and L70-71 stays; M4 is moot;\n     - the M3/M7 gate is restated on With-entry offsets, with no 3a `arguments` binding allowed between the call and the with;\n     - the fallback is ResolveIdentifierWithoutWithScopes;\n     - the plan is handed over at run time only, through a [ThreadStatic] held around DirectEvalSupport L248, with no change to Execute's signature;\n     - the alias list is filled in MapResolutions' declaration callback;\n     - the eval-flag wording follows 114a;\n     - R-3b-13's delete clause is dropped.\n3. **Lost-3a assumptions that fail (F-1 to F-14).** Under 119a:\n   - 3b-10 is `6:function:true:function:function` at 3a and predicted unmoved. R-3b-8's away claim and the message's update/delete clause are withdrawn.\n   - c3b3-09 is `2:2:1` at 3a and 3b. No cause is attributed.\n   - Both values go in a new development expected file at a new path, kinds DIAG.\n4. **Carried items.**\n   - A placement table with reasons, including the new residual R-3b-14.\n   - 3b also changes the SI-1 comments in Resolutions.cs and, in DirectEvalSupport.cs, deletes EvalOptions and rewords the \"same list\" sentence.\n   - The six declared paths are unchanged, with their contents updated.\n   - 118a: 3b is not the goal's commit. 120a: the five comments stay. 121a: 3b is not R-3a-6's commit.\n5. **e-annexb-neg's 16 rows.**\n   - Cause as the judge gave it. All 16 pass at c3a-r.\n   - Sites (a)-(c), with the list taken from the model, keep 3a's property read.\n   - The 16 are predicted passed. A recurrence would read stop=32. The deviations that would bring it back are named.\n6. **Predictions against b1/c3a-r.**\n\n   | Step | stop | note | rows |\n   |---|---|---|---|\n   | a | 0 | 1374 | 213926 |\n   | b | 0 | 700 | 107196 |\n   | c | 0, or 2 on a timing-only fail-then-pass under (lvi); c-35c stop=0 | 0 | 7552 |\n   | d | 6 (rc=10); 4 under design-3b's literal gate | 183 | 111716 |\n   | e-eval-neg, e-annexb-neg, e-class-neg | 0 | 0 | 694 / 2102 / 5924 |\n\n   - The status of each reference-side move is tabled.\n   - The allow draft has 0 data rows. Its three conditional rows are byte-equal to the \"# d\" lines in rb8/allow-prev-3b.tsv.\n7. **Budget for 3b.**\n   - c3b-compile-<k>: up to 6.\n   - c3b-dev1..3: up to 3; not clean after the third is DEVSTOP_Q Q-155-39.\n   - Modules.Tests run once; 3a's unspent checks are not carried.\n   - Before mk-tree: the 3b-17 trace and the paper scan.\n\n**Session points (SP-1 to SP-26, each with its recommendation and the alternative not taken)**\n- SP-1: where the map is built\n- SP-2: what the entry holds\n- SP-3: the duplicate-offset throw\n- SP-4: `arguments` stays out of the dispatch\n- SP-5: M2 is 3a's check\n- SP-6: M5 narrowed\n- SP-7: M8's fallback kind\n- SP-8: M1 and M4\n- SP-9: the M3/M7 gate and fallback\n- SP-10: the run-time hand-over\n- SP-11: the alias list in the declaration callback\n- SP-12: the alias scan stays a list scan\n- SP-13: 3b-10 and c3b3-09 under 119a\n- SP-14: the 3a items 3b takes in\n- SP-15: the 118a statement\n- SP-16: R-3a-4 (i) not taken\n- SP-17: the residual table rewritten\n- SP-18: trace 3b-17 before mk-tree\n- SP-19: the 0-row allow file listed as A3_ALLOW\n- SP-20: the PREDICTION lines\n- SP-21: take the e steps after d's stop in the same launch\n- SP-22: the budget\n- SP-23: staging as RB-9 (candidate and checks) then RB-10 (gated steps)\n- SP-24: Q-155-86 not asked before launch\n- SP-25: the paper scan for the CI-18 and R-3b-14 shapes\n- SP-26: the risk list\n\n**Owner-reserved questions (drafted only, none asked; NEXT_Q stays Q-155-86)**\n- **Q-155-86**: how 3b's three designed moves are admitted (3b-02, 3b-08, 3b-14). Recommended: \"Ask at the stop\". The recommendation is not to ask it now.\n- **Q-155-87**: 3b-17 and R-3b-13's remedy. Asked only if SP-18's trace predicts a move. Recommended: \"Model only; record and admit at the stop\".\n- **Q-155-88**: run evidence for M3's restated gate. Asked only if the session wants it. Recommended: \"Paper scan, no snippet\".\n- **Q-155-89**: a 3a-24/3a-37 drift at 3b, under (lv) M-2. Asked only if it occurs. Recommended: \"Admit the drifted output, retake\".\n- **Q-155-90**: reading c3b3-09's field 3 as R-3b-12's cause. Not recommended for asking. Recommended: \"Record only\".\n\nThe not-taken alternatives that lie outside the compiler folder (a JSContext or code-cache route, the bridge, the engine) are noted as owner-reserved, with no question drafted, because no recommendation leads to them.",
    "reviews": [
      {
        "lens": "code-soundness",
        "findings": [
          {
            "severity": "blocking",
            "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/design-3b-amendment-2026-12-15.md",
            "summary": "A-12/SP-10's run-time hand-over has every eval-code Inherited `arguments` read an ambient [ThreadStatic] plan when the read runs, not when the eval is entered. A closure made by eval code and called after Execute returns sees no plan. If called while another eval's plan is held, it reads that other function's with objects. Compiles made under the eval flag while the plan is held (an indirect eval, the Function constructor; 114a) would read it too. This can move 3a behaviour that 3b is not meant to move.",
            "evidence": "A-12 says there is no compile-time flag. So every eval compile's Inherited `arguments` is emitted as Condition(HasInheritedArgumentsPlan, ...) and reads the [ThreadStatic] that Execute holds only around DirectEvalSupport.cs L248 ('restored in a finally'). The code already knows this hazard. FastCompiler.cs L248-261 copies new.target into the local #evalNewTarget when eval code starts, because `eval('()=>new.target')()` calls the arrow after eval returns, when the context value has been popped. JSContext.cs L1687-1695 has the same note for the overlay ('installed for the duration of the call and withdrawn when it returns'). 114a (FastCompiler.cs L159-168) extends the eval flag to every compile made while eval code runs.",
            "fix": "Hand the plan over once and keep it per eval code. Execute takes the stored plan and clears the slot. The eval program's prologue, emitted in the FastCompiler constructor (a declared path) as a SkipRegistration local like #evalNewTarget, takes the plan once and clears it. Eval code's Inherited `arguments` and the pass-on at eval code's top level read that local, so arrows close over it. A compile under the flag that Execute's L248 did not start finds the slot empty. State this in A-12 and SP-10, and add the escaping-closure shape to risk 5 and to the SP-25 scan."
          },
          {
            "severity": "should-fix",
            "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/design-3b-amendment-2026-12-15.md",
            "summary": "A-12 does not say where the plan is stored or where Execute takes it, and both choices matter. If the store comes before the call's arguments are evaluated, a direct eval inside those arguments overwrites it. If Execute takes the plan only around L248, its earlier returns leave a stale plan behind. Call sites that use the old signatures never set the slot and would pick that stale plan up. The 124a-row inference 'never a proper tail call' does not hold for a strict arrow under a with.",
            "evidence": "The call is emitted as BExpression.Call(null, DirectEvalMethod, paramArray, evalCallee, ...) (VisitCallExpression.cs L220). paramArray is the eval's argument list (L110). A Block(store, Call) therefore evaluates `eval(g())`'s g() after the store, and any direct eval in g sets 'its own or none'. Execute returns before L248 at L131-142 (callee not %eval%: InvokeFunction or JSTailCall), L168-169 (empty body) and L180-181 (inert body). The overloads at L105 and L115 exist for 'code compiled against it'; such code never stores a plan. HoldsFrameBindings (Resolutions.cs L522-531) holds sloppy code only. A strict arrow, e.g. `() => { 'use strict'; return eval('arguments') }`, made in a with body inside f passes A-10's gate, and its call is in tail position.",
            "fix": "Store the plan as part of the last argument that is evaluated (for example, wrap the InheritedContext constant in Block(store, constant)), so the Call node, and the IL generator's tail-call re-emit of it, keep their shape. Take and clear the slot in Execute's first statement (L129), which all three overloads reach, before any early return. Replace the 124a-row inference with 'harmless because Execute takes and clears the plan on every path'."
          },
          {
            "severity": "should-fix",
            "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/design-3b-amendment-2026-12-15.md",
            "summary": "The plan's run-time with probe ('after the with objects, innermost first', A-11; ResolveInheritedArguments, 4.3) has no anchor at R2. The only public with lookup cannot serve 3b-14, and the probe that could is private to JSContext. It is not shown that 3b compiles in its six paths without a JSContext change, and a JSContext change is outside the compiler folder (owner-reserved, 83a).",
            "evidence": "JSContext.ResolveWithObject (L1611-1622) returns null for a captured with when IsActiveEvalOverlayBinding(name) holds (L1618-1619). That is exactly 3b-14's case (#921 logic: the arrow's captured with, with the overlay binding f's `arguments`), so the plan would fall back and stay `object`. TryResolveWithObject, which holds the HasProperty and @@unscopables steps, is private (L1546). GetIntrinsicConstructor is internal (L2154). The public members are CaptureWithScopes (L1465: objects only, outermost first, no captured flag) and GetWithObjectBindingValue (L1786). The amendment also does not say how the compile-time count of With entries inside the owner maps to run-time with objects.",
            "fix": "Add an anchor row for the run-time probe. Name the public members it uses (e.g. CaptureWithScopes, then the innermost N objects, with HasProperty and @@unscopables re-implemented in DirectEvalSupport using context[Symbol], then GetWithObjectBindingValue). State how N is chosen and that ResolveWithObject is not used. If a JSContext member is needed, record it as owner-reserved instead of claiming six paths."
          },
          {
            "severity": "should-fix",
            "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/design-3b-amendment-2026-12-15.md",
            "summary": "A-10's second gate condition calls a 3a `arguments` binding between the call and the with 'compile-time visible'. That holds for holder cells but not for arrow-boundary shadows. Those are created lazily, at the first compiled `arguments` reference. Whether a plan is built would then depend on whether an unrelated `arguments` reference in the same arrow comes before or after the eval call in the source.",
            "evidence": "Holder cells are created when the block is entered (VisitBlock.cs L41, CreateHolderArguments in Resolutions.cs L508-520). Arrow shadows of `arguments` are created only in ArgumentsChain (Resolutions.cs L489-492), which runs when an `arguments` reference is compiled (TryGetArgumentsRoute, L338). CreateEvalShadow callers: VisitIdentifier.cs L126/L142 (other names) and Resolutions.cs L491. Example: `with({arguments:1}) (() => { arguments; return typeof eval('arguments') })()` builds no plan; the same arrow with the bare `arguments;` after the eval builds one.",
            "fix": "Choose one of two. (1) Restrict the stop to holder cells (CreatedArguments, deterministic) and leave arrow-boundary eval-declared `arguments` to R-3b-14. (2) Keep the arrow-shadow half, but derive it from facts available at the call (the arrow's FunctionFactsOf plus whether the arrow's body references `arguments`) and say why it is conservative. Either way, remove 'compile-time visible' for arrow shadows and add the order-dependent shape to SP-25's scan."
          },
          {
            "severity": "should-fix",
            "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/design-3b-amendment-2026-12-15.md",
            "summary": "Only the reads of eval code's Inherited `arguments` take the plan. Writes, updates and deletes keep 3a's routes, which skip a captured with when the overlay binds `arguments`. Under a plan, eval code would read the with object's `arguments` but write or delete the function's binding: a read/write split that neither design-3b nor the amendment records. Fixing it would touch paths 3b does not declare.",
            "evidence": "Writes go through VisitAssignmentExpression.cs L219/L737, then TryGetStaticIdentifierVariable, then JSContext's with-aware assignment, which skips a captured with for an active overlay binding (JSContext.cs L1815). `delete arguments` in eval code has RootScope.Function null, so it misses VisitUnaryExpression.cs L67 and reaches L82/L84 (DeleteIdentifier). The read/write coherence the engine keeps for #921 is spelled out at JSContext.cs L1613-1617. In the 3b-14 shape, `eval('arguments = 5; arguments')` would read 1.",
            "fix": "Record a residual (R-3b-15: 'under an inherited-arguments plan, writes, updates and deletes of eval code's arguments keep 3a's route') with its shape on SP-25's scan list and in risk 5. The alternative not taken: route them too, which adds VisitAssignmentExpression, InternalUpdateExpression and VisitUnaryExpression as declared paths."
          },
          {
            "severity": "should-fix",
            "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/design-3b-amendment-2026-12-15.md",
            "summary": "SP-10's rule that a direct eval at eval code's own top level 'passes the running plan on' takes no account of a with inside the eval code [inference]. Suppose the inner eval code's model answers its `arguments` Inherited. Then the inner read consults the outer plan's with objects and then ResolveIdentifierWithoutWithScopes, skipping the eval code's own with object. 3a reads that object first.",
            "evidence": "The plan's fallback is ResolveIdentifierWithoutWithScopes (A-11; JSContext.cs L1667), which skips every with. At 3a, eval code's `arguments` goes to ResolveIdentifier (VisitIdentifier.cs L396-399; JSContext.cs L1632-1656), which probes the innermost, uncaptured with first. Shape: f() { with({arguments:1}) return (() => eval(\"with({arguments:2}) eval('arguments')\"))(); } gives 2 at 3a and per spec.",
            "fix": "Pass the plan on only when the eval-level call's callee answer has no With entry; otherwise store none, which keeps 3a's route. Or record whether the caller's records make the inner answer Dynamic(With) rather than Inherited, and drop the point if they do."
          },
          {
            "severity": "nit",
            "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/design-3b-amendment-2026-12-15.md",
            "summary": "Two places in the amendment disagree on where 3a's throwing lookup is called. A-2 says it is called 'only where 3a calls them, plus M5's widening'. But A-10's gate needs the statement offsets of the callee's With entries, which only 3a's ReferenceFacts.Entries hold, so the eval branch gains a new TryGetReferenceFacts call. The containment test 'inside the owner function's node' can also be computed from start offsets alone, and the text should say so.",
            "evidence": "3b's own entry is (Offset, Name, Kind, FallbackKind, HasWithEntry), with no offsets (A-2). DynamicEntry.FunctionOffset of a With scope is scopes[i].Node.Span.Offset (Resolutions.cs L125). The throwing lookup is TryGetFacts (L268-286). CheckCrossedBoundaries L308 compares start offsets for equality only. Both the with and the owner enclose the call, so 'inside' reduces to withOffset > owner.Start.Span.Offset.",
            "fix": "Add the eval-branch read (VisitCallExpression.cs L106-110) to A-2 and to risk 1's reach, or carry the With offsets in 3b's entry. In A-10, state the test as a strict comparison of start offsets, valid because both nodes enclose the call."
          },
          {
            "severity": "nit",
            "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/design-3b-amendment-2026-12-15.md",
            "summary": "A-6's reason for dropping `this` from M5's name test ('never Identifier references') is wrong for the compiler's tree. Dropping it is still harmless.",
            "evidence": "BridgeTreeBuilder.Expressions.cs L22 builds `this` as an AstIdentifier named \"this\" at the token's offset. It can reach TryResolveEvalShadow through the with-callee path (VisitCallExpression.cs L462-467). Since the library has no IdentifierReference at a ThisExpression's offset, the lookup at VisitIdentifier.cs L41 misses and returns false.",
            "fix": "Reword: '`this` is an AstIdentifier in the compiler's tree but has no reference answer at its offset, so the gate misses (L41); `super` is an AstSuper'."
          },
          {
            "severity": "nit",
            "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/design-3b-amendment-2026-12-15.md",
            "summary": "A-13's test 'whose var scope is the Script scope' should be written the way 3a tells Script from EvalCode, by FunctionKind. Eval code's top level reaches a scope of the same kind, and a null var scope counts as Script.",
            "evidence": "Resolutions.cs L196: varScopeKind = varScope == null ? FunctionKind.Script : model.FactsOf(varScope.Node).Kind, and L202 tests EvalCode on the same value. ArgumentsAliasVarScopeOf (L229-241) stops at ScopeKind.Script for eval code too.",
            "fix": "State the condition as alias.Kind == BlockFunctionAlias && varScopeKind == FunctionKind.Script (null included). The list is already null under the eval flag (A-14), so this is clarity only."
          },
          {
            "severity": "nit",
            "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/design-3b-amendment-2026-12-15.md",
            "summary": "6.2 says 'A-1's single walk adds no per-node work there'. Recording every reference answer adds one append per reference and one sort per compile; that work is zero only because step c's sources hold no references.",
            "evidence": "Keep (Resolutions.cs L117-120) currently returns at once for non-Dynamic answers. 3b records every answer from the reference callback (L107) and sorts the array. 6.1 row c already says r = 0.",
            "fix": "Reword to 'adds an append per reference and a sort per compile; step c's sources have r = 0'."
          },
          {
            "severity": "nit",
            "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/design-3b-amendment-2026-12-15.md",
            "summary": "The 118a statement ('3b is not the goal's commit', 4.1/SP-15) does not name a new dependency it creates. At 3b, a module body compiled under the eval flag is lowered from Eval-goal answers (Global or Static by kind), which 3a's lowering never read.",
            "evidence": "FastCompiler.cs L192-194 parses with the Eval goal whenever evalContext is set, ahead of options.IsModule (114a-M4). 3b's dispatch reads every reference's Kind and FallbackKind (A-2), whereas 3a kept Dynamic answers only (Resolutions.cs L119-120).",
            "fix": "In 4.1's 114a-M4 row, state that 3b lowers such a body from Eval-goal answers (no gated input, M4's one file), and that this is the session's reading of 118a's 'rows read the compile's goal'."
          }
        ],
        "notes": "Read only. I used read-only git with GIT_OPTIONAL_LOCKS=0 on /home/user/js-sjl155, and only git show 52425115:<path>, plus records and rb8 files. Nothing was built or run and nothing was written. The amendment is 65d67383, 564 lines, as stated.\n\nVerified at R2 (52425115; outside docs/ it equals 5f29310f, git diff --stat shows only the two docs files):\n- Every anchor in 2.1 and in A-1..A-19 matches the code.\n- Parse.cs L54-66 (MapResolutions at L65 on the parse thread; only program, model and resolutions leave).\n- Resolutions.cs: ParseResolutions L77-88; reference callback L107; Keep L117-135 (non-Dynamic dropped L119-120, collision throw L133-134); EntryReason L144-172; MapArgumentsAlias L179-224 (filter L182, Script/EvalCode L196-205); ArgumentsAliasVarScopeOf L229-241; TryGetFacts L268-286 (H-1 L279-283, throw L285); CheckCrossedBoundaries L293-317 (count only when complete); CheckHolderChain L368-401; ArgumentsChain L431-497; HoldsFrameBindings L526-531.\n- FastCompiler.cs: constructor L131, 114a block L159-168, parse L192-194, copy L200-201, argsList used L265-279 and L288-296.\n- VisitIdentifier.cs: TryResolveEvalShadow L29, names L37-38, gate L41, guard L73-93, check L109; TryGetStaticIdentifierVariable L276-301; fold L325-338; `arguments` route L362, L377, L396-399, L417, L437-451, L453; tail L456-476.\n- VisitCallExpression.cs: eval branch L90-221 (L106-108, L110, rule (b) L154-163, L193, L220); with-callee L458-501.\n- DirectEvalSupport.cs: Execute L105/L115/L127, compile L245-247, run L248, EvalOptions L606-611 (no reader).\n- FastFunctionScope.cs: GetWithFallbackVariables L710-744 (123a rule L732), GetVariable L988-998, CreateCreatedArguments L1114-1133.\n- ModelFacts.cs FunctionFactsOf L346-353; VisitUnaryExpression.cs L102-108.\n- The 17 callers of TryGetStaticIdentifierVariable match D-05.\n- c3a-r/d rows L310, L316, L318, L322, L325 and L334 carry the cited sums.\n\nInteraction with 3a:\n- 123a's overlay premise ('all of them 3a's') holds: A-4 keeps `arguments` out of the dispatch, and M5 keeps the name test for `arguments`.\n- The SI-2 holder-chain check and TryGetArgumentsRoute are untouched, because 3a's `arguments` routes run first.\n- 124a's hold is untouched, apart from the tail-call inference corrected in finding 2.\n- CreatedArguments is only read, by A-10's gate.\n\nDeclared paths: Parse.cs and SharedTreeWalk.cs need no change. The dispatch, the fold and M5 change only inside VisitIdentifier.cs, so none of the 17 caller files changes. ResolveIdentifierWithoutWithScopes is public on JSContext (L1667), and JSContextBuilder already wraps it (VisitCallExpression.cs L498). The only six-path compile risk I found is the run-time with probe (finding 3).\n\nCarried-item placement:\n- Taken in 3b (comment or dead code only, inside declared paths): the SI-1 comments, EvalOptions and the 'same list' rewording, under (liii) and the 3a amendment's 'S-3 (c): 3b or a later cleanup' (verified: 3a amendment 3.1 names 'S-3 (c) and SI-3 (b): 3b or a later cleanup'). (liii) says 'remake', and the amendment's reading of that as 3b is a session reading.\n- Left out with reasons: R-3a-4 (i), which design-3a [S] gave to 3b; 114a-M4/SI-4 under 118a; R-3a-6 under 121a. None is placed outside 3b's rows.\n- Missing: the write/delete half of M3 (finding 5).\n- Not traced here: 3b-17's run-time route (SP-18), and whether the inner eval's model answers Inherited under an outer eval's with (finding 6)."
      },
      {
        "lens": "answers-and-predictions",
        "findings": [
          {
            "severity": "should-fix",
            "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/design-3b-amendment-2026-12-15.md",
            "summary": "Q-155-87's 'Seen' paragraph reads c3b3-09's field 3 as evidence of the stale globalVars mirror. That is the reading 3.2 says is not made and Q-155-90 reserves to the owner.",
            "evidence": "L476-477 (Q-155-87 Seen): \"`c3b3-09` field 3 (`1` at `$REF`) shows that mirror can hold an older function after a global-level direct eval\". Against L199-200 (3.2): \"no cause is attributed (that reading is owner-reserved: Q-155-90)\", and Q-155-90 L546: \"a reading made after runs were seen, bearing on an engine fix outside the folder (83a)\". The B-1c2s judge's 'Location: both' (records L505) covers the 16 e-annexb rows, not c3b3-09.",
            "fix": "Reword the Q-155-87 sentence so it attributes nothing. For example: \"`c3b3-09` field 3 reads `1` at `$REF` (the edition `2`); its cause is not read here (Q-155-90)\". Or cite only the judge's finding on the 16 rows."
          },
          {
            "severity": "should-fix",
            "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/design-3b-amendment-2026-12-15.md",
            "summary": "The amendment presents R-3b-13's placement with R-3a-6's commit as something 121a says. 121a names only R-3a-6 (an arrow's parameters ignored by the bridge's Annex B names). Extending it to R-3b-13 is a session placement.",
            "evidence": "4.4 L262-268 lists this under 'Statements the answers ask for': \"121a: ... R-3b-13 (bridge admits, model refuses, Script level) is R-3a-6's kind and is named for the same commit (L3A-21)\". Q-155-87 option 1 L490: \"R-3b-13 is named for R-3a-6's commit (121a)\". The text of 121a (records L1052) names only R-3a-6.",
            "fix": "Keep the 121a statement to R-3a-6 alone. Tag R-3b-13's placement [S] (add it to SP-17 or its own SP, with the alternative not taken, for example 'later engine or bridge work, unplaced'). In Q-155-87 option 1, drop '(121a)' or write 'beside R-3a-6 (session placement)'."
          },
          {
            "severity": "nit",
            "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/design-3b-amendment-2026-12-15.md",
            "summary": "The amendment cites (liii) as the reason for placing the SI-1 comment corrections in 3b. (liii) folds them into 'any later remake made for another cause', and 3b is not a remake of 3a. SP-14 also frames them as items placed '3b or a later cleanup', which is the 3a amendment's wording for S-3(c) and SI-3(b), not for SI-1.",
            "evidence": "4.1 L224: Reason \"(liii): 'folded into any later remake made for another cause'; 3b is the next change of the file\". (liii) records L1065: \"SI-1 (comments overstating coverage) recorded; folded into any later remake made for another cause.\" SP-14 L420: \"3a's items placed '3b or a later cleanup'\".",
            "fix": "State the SI-1 placement as a session reading of (liii): 3a is made, no remake will come, and 3b is the next change of Resolutions.cs. Name the alternative (a later cleanup), and split SI-1 out of SP-14's '3b or a later cleanup' framing."
          },
          {
            "severity": "nit",
            "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/design-3b-amendment-2026-12-15.md",
            "summary": "SP-21 rests on 'spec 2.7 leaves it to the brief', but spec 2.7 only lets the brief decide whether a STOP at one e step ends the launch before the next e step. It says nothing about continuing after a step-d STOP. RB-6c's end at d was a choice of the session's brief.",
            "evidence": "spec-v13.md L735-736: \"Every e step is taken ...; the stage's brief decides whether a STOP at one e step ends the launch before the next\". SP-21 L427: \"taken in the same launch (spec 2.7 leaves it to the brief)\". Records L1066: RB-6c's plan \"gated steps c3a-a..d; 101a's stop at step d\".",
            "fix": "Cite it as a session point that no rule forbids (spec 2.7 and 'every e step is taken' read together, with RB-6c's brief as the precedent not followed). Do not present it as something spec 2.7 grants."
          },
          {
            "severity": "nit",
            "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/design-3b-amendment-2026-12-15.md",
            "summary": "1.3 lists 59b among the answers given since design-3b was written, but 59b is dated 2026-12-07. Its quote also stops mid-sentence with no truncation mark, although the text says it is quoted whole in the README.",
            "evidence": "L49-50: \"Since design-3b was written [records, verbatim where quoted]:\" ... L70-71: 59b \"Keep the walk, recorded (Recommended) - the walk reads only public scope facts; recorded in the cut-over record as a composition of public answers\". README at 52425115 L1392 continues \", as reading (t) recorded FF4's names. No library change; the library commit stays 159fd811.\" (README L1391-1393 and L1525 otherwise verified).",
            "fix": "Move 59b to its own line, 'quoted by R2's cut-over record (README L1391-1393, L1525)', and mark the cut with '...'."
          },
          {
            "severity": "nit",
            "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/design-3b-amendment-2026-12-15.md",
            "summary": "Two carry-forward placements are decided in the 4.1 table with no session point and no alternative. (lvii) OP-8 left carry-forward 7's part open without placing it, and OP-7 places only 125a's text with carry-forward 35.",
            "evidence": "4.1 L233: carry-forward 7 \"the records commit after 3b records the reading and discharges 7's part\". L234: carry-forward 35 \"n+2b, with 125a's text and any 3b dated admission text\". (lvii) OP-8: \"carry-forwards 7 (parameterBindings part) ... stay open\". OP-7: \"125a's admission goes with carry-forward 35's files at n+2b\".",
            "fix": "Tag both [S] and add them to SP-17 with the alternatives (for example, 7 left open past 3b; a 3b admission text filed on its own)."
          },
          {
            "severity": "nit",
            "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/design-3b-amendment-2026-12-15.md",
            "summary": "82a is not mentioned, and Q-155-86's 'Seen' leaves out that 79a also predicted d2-18 object -> number, the shape whose role 3b-14 takes. The four rows 79a admitted were window-1 rows (w06, y03 x2, w15), which 89a now records as not read.",
            "evidence": "Q-155-86 L447: \"79a admitted the lost 3b's toward moves by row before it ran\". 79a (records L200) lists d2-18 \"object to number\" and admits \"the four rows\". 82a (L377) carried them and the frozen b1/c3b/allow-prev.txt (8d9ab527) to the lost retake. design-3b L513: 3b-14 takes d2-18's inferred role.",
            "fix": "In 6.4 or Q-155-86's Seen, add one line: 79a's and 82a's admissions were spent on the lost c3b2/c3b3, and their rows are window-1 rows not read under 89a and 104a. Name d2-18 -> 3b-14, so the owner sees the prior prediction of the same move."
          },
          {
            "severity": "nit",
            "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/design-3b-amendment-2026-12-15.md",
            "summary": "2.3 and 4.3 call argsList the 'kept argsList field'. At R2, 2.1 records it as a constructor parameter only (no field), so 3b adds the field.",
            "evidence": "2.1 L99: \"constructor parameter only: signature L131\" (FastCompiler.cs L131 at 52425115; no argsList field by grep). 2.3 L138: \"`IsHostArgumentName` reads the kept `argsList` field\". 4.3 L257: \"`argsList` kept as a field\".",
            "fix": "Write 'stored in a new field from the constructor parameter (L131)'."
          }
        ],
        "notes": "Review of /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/design-3b-amendment-2026-12-15.md (65d67383, 564 lines). This was a read-only review: no file was written, nothing was built or run, and config-v13.sh was not read.\n\nI found no blocking finding. The amendment's main claims check out against the records, v13 and the c3a-r rows:\n\n**Inputs and package**\n- The rb8 MANIFEST checks OK. design-3b.md is still b78c9cae, and rb2c/MANIFEST dfc86489 checks OK.\n- Every cited input sum matches: records 0e2a4461, plan 21f97392, rb7 ff94c300, 3a design 1777c696, rb6a dddcaf31, 1226fca1, 9a1bf750, 70d0e25c, 4502a5a4, 50358184, 1b5d3f24, 03eacc6c, spec 6a5ea3d2, check-step 5b17a0b7, run-step 128f03b2, admit d38bb7a8, and the four readers.\n\n**Quotes**\n- Verbatim against the records: 114a, 117a, 118a, 119a, 120a, 121a, 123a, 125a, (xlix), (liii), (lv) M-2, and (lvi) word for word.\n- 59b and README L1525 match R2's README at 52425115; the only problem is the cut quote (finding 5).\n\n**Allow rows (98a, (xlv))**\n- The three conditional rows are byte-equal to the '# d' lines of allow-prev-3b.tsv. Each has 5 fields, step 'd', and the key form 'd|snippet|<name>' that load_allow and prev_judge look up.\n- Their previous answers equal b1/c3a-r/d/rows.tsv L310, L316 and L322 by line, and those equal ref/d at the same lines.\n- I recomputed the answer hashes with v13's row text ('<name> => <value>\\n# exit=0\\n'). They reproduce both the previous sums (10d7ff0d, 26bc4aa6, 80ab6190) and the new ones (afa2b6db, 01e90b26, 0d996fd7). The same form also gives 3b-10 0503eee8, c3b3-09 c86a235d and 3b-17 f976bca2.\n- The file has no data row, so load_allow reads 0 rows. That is correct under 98a, because admit-v13.tsv's only d|snippet rows are 125a's 29 at L2304-2332 and none is a 3b row.\n\n**Predictions**\n- All 25 of design-3b's predicted 3a cells (everything except 3b-10 and c3b3-09) reproduce c3a-r's hashes exactly.\n- Step c, 90a's count: correct. cmd_stepc_class gives 'timing-only'. With A3_PREV set, prev is b1/c3a-r/c-35c (the label map's c -> c-35c, through step_prev_dir), whose timing key is Passed. prev_judge then gives '...not allowed; PREV_RULE admitted-and-predicted; the new answer is not admitted against the reference'. The result is c stop=2 note=0 rc=10, then c-35c stop=0, and stepc_decide gives continue-90a for commit id 3b. c3a-r shows the same shape (stop=2, ratio 8.3 at 3755/450, rerun passed in 13.341 s). It is not stop=1.\n- Step d at 3b: stop=6 note=183 rc=10. At c3a-r, d had note=214, made of 183 reference NOTEs (118 probe, 36 vec, 29 snippet) and 31 prev NOTEs. At 3b the 29 snippets and the V015 and ff5/0004 rows are equal against 3a, so they give no prev NOTE. After an admission the count is note=189.\n- Step d under design-3b's literal gate: stop=4 (3b-14 unmoved).\n- The other steps match c3a-r: a 1374/213926, b 700/107196, c-35c 94df923a = ref/c, e 694/2102/5924. All 16 e-annexb rows pass at c3a-r (L775-1056).\n\n**Admissions and owner points**\n- 6.4 states an admission status for every reference-side move.\n- The owner-reserved points are drafted and none is asked. Q-155-86 is recommended to be asked at the stop, and NEXT_Q stays Q-155-86.\n- The not-taken alternatives outside the compiler folder are marked owner-reserved.\n- 3.2 grounds its re-derivation in 119a's own words.\n- The two should-fix findings are the only places where the text decides, or cites an answer for, something no answer or ruling supports. Both are wording-level and need no design change.\n\n**One slip of my own**\nOne of my commands contained a '> /proc/self/fd/1' redirect, piped into 'head -0'. It wrote nothing to disk, but it departs from the redirect rule in (lvi) SI-2 and (lviii) SI-4, and should be recorded as such. No other redirects; I wrote nothing under rb8 or anywhere else."
      },
      {
        "lens": "lost-history",
        "findings": [
          {
            "severity": "should-fix",
            "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/design-3b-amendment-2026-12-15.md",
            "summary": "The amendment reserves one reading for the owner but uses it in three other places. Reading c3b3-09's field 3 as evidence of R-3b-12, the engine's stale globalVars mirror, is held back in 3.2 and Q-155-90 and used as fact in 4.1, section 5, Q-155-87 and SP-18. Q-155-90 also says no 3b step depends on that cause, which is no longer true.",
            "evidence": "3.2 (L199-200): \"no cause is attributed (that reading is owner-reserved: Q-155-90)\". The reader L3A-03 says why: read so, \"the stale globalVars cell is a base engine fact, not made by any commit's compiler. This is a reading made after runs were seen\". The same reading is used elsewhere. 4.1 R-3b-12 row (L229) is headed \"(engine mirror)\", placed as \"later engine work\" and reads \"live at $REF (c3b3-09 field 3)\". Section 5 (L298) has \"R-3b-12, the engine's mirror (later engine work ...)\". Q-155-87 Seen (L476-477) has \"c3b3-09 field 3 (`1` at `$REF`) shows that mirror can hold an older function after a global-level direct eval\". The lost history left the origin open. The B-1c2s CS2 lens, quoted in design-3b 5 L449: \"whether the second cell comes from the compiler's construction/capture of the alias or from the engine is not established\". The B-1c2s writer (records L570): \"Not shown on paper: which engine step leaves that entry stale\". Drafted carry-forward 44, never accepted: \"R-3b-12, origin open\". design-3b 5 placed R-3b-12 as \"recorded open; no fix proposed\", not as engine work. Q-155-90's question (L548) says \"No 3b step depends on its cause\" and \"Blocks: nothing of 3b\". But SP-18's pre-mk-tree trace of 3b-17, 6.3's \"the paper leans to a move (an away one if the stale mirror entry is read)\" and whether Q-155-87 is asked all turn on what that mirror holds. The B-1c2s fixer's premise \"neither the fix nor any prediction depends on it\" no longer holds once 3b-17 is a step-d row the amendment means to predict.",
            "fix": "Treat R-3b-12 the same way everywhere. In 4.1, write \"R-3b-12, origin open (recorded; a fix found outside the folder is the owner's, 83a)\", drop \"engine mirror\" and the c3b3-09 attribution, and place it as design-3b did. Change section 5's last bullet the same way. Rewrite Q-155-87's Seen so it gives c3b3-09's value with no cause (\"2:2:1 at $REF; cause not decided, Q-155-90\"). Then either say SP-18's trace must not rest on the mirror reading, or record that it does. In that case correct Q-155-90's \"No 3b step depends on its cause\" and \"Blocks: nothing of 3b\", and say that Q-155-90 goes with Q-155-87, asked together or before it, whenever SP-18's trace leans on the mirror."
          },
          {
            "severity": "should-fix",
            "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/design-3b-amendment-2026-12-15.md",
            "summary": "Section 5 states the e-annexb-neg cause and predicts the 16 rows pass, but leaves out three facts. The B-1c2s package was never accepted. Its fix, c3b3, never ran. And this is the second paper prediction for this population, after the first one failed. The ways it could recur list only design deviations, not the chance that the paper cause is incomplete.",
            "evidence": "Records section 11 (L475-482): the B-1c2s package was \"drafted and verified, not accepted\". The loss came before any acceptance. Records L726: \"84a names c3b3 only; c3b3 never ran.\" Reading (viii) (L408) refuted the first e-step prediction (design-3b-rev 17.1(c), \"cannot reach\"), and c3b2's e-annexb stop showed it wrong. Amendment section 5 L277 introduces the cause as \"the judge, verbatim\" with no word on its standing. L293 says \"Predicted: the 16 rows passed\". L294-297's \"What would bring it back\" names only an alias list that misses names, an IsStrictMode gate, or a Global answer routed before site (a). The B-1c2s writer marked its own limit (L570), \"Not shown on paper: which engine step leaves that entry stale\". The run evidence available before any gated step is not named in section 5 or section 7. That evidence is the D1 DECISIVE controls that reproduce the failing shape: c3b3-01-alias-direct-block is that shape exactly, and design-3b 7.1 L494-495 orders c3b3-01, -06, -05, -04, -10 read first. Section 6.1's e-class-neg row also drops design-3b 9.5's caveat \"never run at 3b\" (the lost c3b2 never started e-class-neg, records L404), which the writer marked [inference] for the same reason.",
            "fix": "In section 5, after the cause: add that the cause is the B-1c2s judge's paper reading under 83a, never accepted at the loss and taken up again by design-3b at RB-2c, and that the fix has never run, c3b3 included. Add a fourth route to \"What would bring it back\": the paper cause is incomplete, so the 16 rows fail with sites (a)-(c) in place, which would again be stop=32 and Q-155-7. Name c3b3-01 and c3b3-04, DECISIVE at c3b-dev1, as the first run evidence on this shape. A difference there is a revision inside the dev budget, or DEVSTOP Q-155-39, before any gated step. In 6.1's e-class-neg row, restore \"never run at 3b [inference]\"."
          },
          {
            "severity": "should-fix",
            "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/design-3b-amendment-2026-12-15.md",
            "summary": "A-12 and SP-10 hand M3's plan over at run time through a [ThreadStatic] held around DirectEvalSupport L248, with no identity for the eval run. That is the lost candidate's form, and reading (ii) asked for each mechanism's reach to be traced. Here the reach is traced only for nested direct evals. Closures and generators made in eval code are not traced: they can read Inherited `arguments` after the plan is restored, or while another eval's plan is running.",
            "evidence": "Reading (ii) (records L282, L264-265): \"no retake reuses b1/c3b/src until each undesigned mechanism is either restored to design-3b.md or recorded as a reviewed revision with its reach traced\". M3's lost history (design-3b 3.4 L268-273): section 17 kept \"the candidate's form ... over a [ThreadStatic]\", and the not-taken lost design 4.3 had a single `ResolveInheritedArguments(evalRunId, throwIfMissing)`. Amendment A-12 (L124): \"Execute takes it and holds it as the running plan around the run at L248 (restored in a finally); eval code's Inherited arguments reads it at run time\". SP-10 (L416) covers only \"a direct eval made at eval code's own top level passes the running plan on, any other call sets its own or none [inference]\". [inference] Take an arrow made in eval code under a planned call, such as `eval('() => arguments')`, whose Inherited reference is compiled as Condition(HasInheritedArgumentsPlan, ...). Called after Execute returns, it finds no plan and takes the base route, so it misses the with object the edition reads. Called inside another eval's planned run on the same thread, it reads the other plan's with objects. That is an answer that differs from both 3a and the edition, unpredicted, with no snippet. Neither R-3b-14 nor SP-25's scan covers this shape.",
            "fix": "Trace the reach of the running plan for closures, generators and async functions created in eval code. Then take one of two routes. (a) Tie the plan to the eval run, for example by capturing it when the closure is created or keying it by a run id as the lost 4.3 did, and state the change in A-12/SP-10 with the alternative not taken. Or (b) record it as a new residual beside R-3b-14 and add the shape to SP-25's scan before mk-tree. Either way, name it in risk 5 for the code review."
          },
          {
            "severity": "nit",
            "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/design-3b-amendment-2026-12-15.md",
            "summary": "A-5 says the lost section-17 ruling \"M2 REVISE (kept)\" is \"met\" by 3a's CheckCrossedBoundaries. The ruling's surviving words kept a count throw on every chain, and 3a's check leaves Partial chains uncompared, so this departs from the ruling rather than meeting it.",
            "evidence": "design-3b 4 L431: M2 = \"the `boundaries.Count != crossed.Count` compile-time throw\", ruled \"REVISE (kept)\" (rules line 468, a session decision, its section-17 text [LOST]). Amendment A-5 (L117): \"the count only on a Complete chain ... a Partial chain is left uncompared by design ... The section-17 ruling 'M2 REVISE (kept)' is met by keeping 3a's check\".",
            "fix": "Reword A-5 and 2.3's M2 bullet to say 3b departs from the lost ruling's kept count throw for Partial chains, as a session point (SP-5) with the alternative already given, instead of \"met\"."
          },
          {
            "severity": "nit",
            "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/design-3b-amendment-2026-12-15.md",
            "summary": "The 3b-10 row in 3.2 gives a cause for an observed 3a value: JSContext's indexer checks the direct-eval binding first. That cause is the B-1c2s judge's narrowing, a reading made after c3b2's run and never accepted. It is used to withdraw R-3b-8's clause and the message clause, yet it is not marked as a reading made after runs were seen, while c3b3-09's cause is held back.",
            "evidence": "3.2 L191 basis: \"that binding reads and writes through the JSContext indexer, which checks the direct-eval binding first, so `f++` updates the eval's `var f` (6)\". Its source is the B-1c2s writer (records L569), \"3a reads the property through JSContext's indexer, which checks the same direct-eval binding first\", re-cited as F-14. 119a authorizes re-deriving 3b's column, not a cause for 3a's value.",
            "fix": "Tag the 3b-10 basis \"[inference, written after c3a-r was seen, under 119a; the B-1c2s narrowing]\". Make clear that the withdrawals rest on the observed value (3a = edition), not on the mechanism."
          },
          {
            "severity": "nit",
            "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/design-3b-amendment-2026-12-15.md",
            "summary": "Q-155-86's options do not carry the lost history's evidence about admitting by row ahead of the run. Under 79a, the lost 3b ran with its moves pre-admitted and still stopped and was retaken, on an unpredicted e-annexb move.",
            "evidence": "Q-155-86 (L457-467) cites 79a only as a precedent (\"79a admitted its toward moves by row before it ran\"). Records L404: c3b2, retaken with 79a's rows as NOTEs, stopped at e-annexb-neg (Q-155-7, 83a). Option 2's cost does not mention this.",
            "fix": "Add to option 2's costs (or to Seen): under 79a's form, the lost 3b still stopped (e-annexb, 83a) and was retaken, so admitting before the run did not save a retake."
          }
        ],
        "notes": "Review of /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/design-3b-amendment-2026-12-15.md (sha256 65d67383, read whole) against the lost 3b's history.\n\n**What was read.** The records file common-rules-1118-reconstructed.md:\n- L193-380: 79a, the B-1c2 close and readings (i)-(v), 80a, 81a, 82a.\n- L380-760: the B-1c2r launch and close, readings (vi)-(ix), Q-155-7/83a, the B-1c2s judge, fix, writer and fixer, 84a, the loss.\n- L800-960 and L1046-1076: carry-forwards, 87a-104a, 119a, (lvi).\n\nAlso read:\n- design-3b.md: sections 0, 3.4, 3.5, 4, 5 and 9.5. It is unchanged at b78c9cae.\n- The rb8 readers on R-3b-12 and e-annexb: CI-13, the CI-21 area, predictions 4.4 and 6, L3A-02/03.\n- Spec-v13 2.1, 2.2 and 2.7.\n- The R2 copies of Parse.cs, Resolutions.cs, the head of VisitIdentifier, VisitProgram L275-300 and DirectEvalSupport L236-252.\n- The snippets c3b3-01, c3b3-09 and 3b-17.\n- The test262 files global-env-rec-with.js and global-block-decl-eval-global-existing-block-fn-update.js.\n- Read-only `git grep`/`show` at 52425115.\n\nNothing was run or written. config-v13.sh was not read.\n\n**Lessons the amendment carries**\n- (ii) undesigned mechanisms: the design check before mk-tree is in section 7 and SP-23.\n- B-1c2's step-c timing stop and 81a/84a/90a: 6.2 follows (lvi) word for word (c stop=2 on a fail-then-pass, c-35c stop=0, not stop=1).\n- (vii): devcmp substitutions.\n- (viii) e predictions from the real populations: design-3b 9.5's scan is carried. Its UD=0 and WA=0 columns cover A-6's `eval`/`undefined` widening and the restated gate at the e steps.\n- 82a/Q-155-7 numbering and the stop=32 form match spec 2.7.\n- 83a: no outside fix. SP-10 marks the JSContext/code-cache routes as owner-reserved.\n- 88a: the code-cache hand-over summary is not applied.\n- The B-1c2s rules (no IsStrictMode gate, three sites, comment rewrites) and the c3b2 lesson on e-class-neg (SP-21) are carried.\n\n**The e-annexb-neg cause**\n- On paper it is addressed. Parse.cs L192-194 calls MapResolutions for every compile (mapResolutions: true). The declaration callback sees every FunctionDeclaration.\n- A-14's eval-flag gate matches VisitProgram L283's own gate, so the alias list is on exactly where VisitProgram made the property-backed binding. I found no route by which 3b moves a reference that reached that binding at 3a to ResolveIdentifier, other than R-3b-13.\n- The prediction is honest as to mechanism, but its standing is understated (finding 2).\n\n**Readings made after the lost runs were seen**\n- The amendment does mark some: the EXPECT kinds (SP-13), c3b3-09's cause (3.2, Q-155-90), and the outside-folder routes.\n- It then uses the reading it reserves, c3b3-09 field 3 as R-3b-12's engine cause, in 4.1, section 5 and Q-155-87. SP-18's trace of 3b-17 depends on that reading too (finding 1).\n- The 3b-10 cause is a smaller case of the same thing (nit).\n\nNo blocking finding. Three should-fix, three nits."
      }
    ],
    "fix": "RB-8 fixer: all 25 findings hold and all are fixed on paper. Nothing was run, built, committed, pushed or fetched. git was used read-only with GIT_OPTIONAL_LOCKS=0, and config-v13.sh was not read.\n\n**Files** (all under /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/)\n- NEW: /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/design-3b-amendment-2026-12-15-correction-1.md\n  - sha256 0b6ca328fdb907e401b03b583655ba8a8fc5274314f3da2072d520f19ef03ccc, 351 lines.\n  - It is a dated correction file, because the amendment had already been hashed in MANIFEST and reviewed at 65d67383.\n  - It governs where it differs from the amendment, and it also corrects predictions-vs-commit3a.md (9d49c788) in its section 5.1.\n- UNCHANGED:\n  - design-3b-amendment-2026-12-15.md (65d67383)\n  - predictions-vs-commit3a.md (9d49c788)\n  - allow-prev-3b.tsv (bf149aa4): no finding touches it. Only the reason field of the 3b-14 row changes when it is filed (\"gate and hand-over as restated at RB-8 (amendment and correction-1)\"); key and sums unchanged.\n  - rb2c/design-3b.md b78c9cae and rb2c MANIFEST dfc86489: all entries still OK.\n- RE-HASHED: /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/MANIFEST.sha256, now 0f79a933d05f5603bcd431951e85fe32439af33c043ff0e7f487dae7f063648e. It has 49 entries (the old 48 plus the correction file), and all are OK.\n\n**Outcomes by finding**\n\nCode-soundness lens:\n- **CS-1 (blocking), with LH-3: fixed** (correction 1.1-1.2). The plan is now handed over once per eval run:\n  1. The call site stores the plan inside its last-evaluated argument, `Block(store, Constant(InheritedContext))`. The Call node and the tail-call re-emit keep their shape.\n  2. Execute's first statement (L129) takes the plan and clears the slot, on every path.\n  3. Just before L248, Execute puts the plan in a second slot, which is cleared in a finally.\n  4. The eval program's prologue, in the FastCompiler constructor beside #evalNewTarget, takes it into a SkipRegistration local `#evalArgumentsPlan` and clears the slot. Reads and arrows close over that local.\n  5. Compiles under the 114a flag that L248 did not start find the slot empty.\n  - Not taken: the amendment's held [ThreadStatic]; the lost run-id form; a JSContext or cache route (owner-reserved, 83a).\n  - Not traced: how a tiering recompile reaches the local. It is listed under risk 5.\n- **CS-2: fixed.** Store placement and take-on-entry are as above. The 124a-row inference (\"never a proper tail call\") is withdrawn. It now reads: \"harmless because Execute takes and clears the plan on every path\".\n- **CS-3: fixed (2.2), with a refinement.** I found that the Engine assembly grants `InternalsVisibleTo(\"Broiler.JavaScript.Compiler\")` (Engine/AssemblyInfo.cs L10). So `JSContext.CurrentIntrinsicConstructor` (internal static, L2168-2169) serves the @@unscopables step, and no JSContext change is needed on paper.\n  - The new anchor row A-11b names the members used: CaptureWithScopes (L1465), HasProperty, GetWithObjectBindingValue (L1786) and ResolveIdentifierWithoutWithScopes (L1667). ResolveWithObject and ResolveIdentifier are not used.\n  - N is the number of the callee's With entries inside the owner. The with objects themselves are captured at the store, not counted at the read.\n  - If any member proves unreachable, the JSContext change is owner-reserved (83a).\n  - 3b-14's `number` holds only with this probe [inference]; through ResolveWithObject it stays `object` and step d reads stop=4.\n- **CS-4: fixed.** Option (1) is taken: A-10's stop now applies to holder cells only, and \"compile-time visible\" is deleted. The arrow-boundary half falls to R-3b-14. Not taken: option (2).\n- **CS-5: fixed.** New residual R-3b-15 (SP-27): writes, updates and deletes of eval code's `arguments` keep 3a's route under a plan. In 3b-14's shape, `eval('arguments = 5; arguments')` would read 1. Not taken: routing them too, which would make nine declared paths.\n- **CS-6: fixed.** A direct eval at eval code's top level passes the plan on only when its callee answer has no With entry. Not taken: tracing the inner model's answer first.\n- **CS-7: fixed.** The eval branch's TryGetReferenceFacts read is added to A-2 and risk 1. The offset test is now a strict start-offset comparison. Not taken: adding the offsets to 3b's entry.\n- **CS-8, CS-9, CS-10, CS-11: reworded.** CS-11 now records that 3b lowers an eval-flag module body from Eval-goal answers (the session's reading of 118a); SP-15 stands.\n\nAnswers-and-predictions lens:\n- **AP-1, with LH-1: fixed.** No cause is attributed to c3b3-09 anywhere.\n- **AP-2: fixed.** The 121a statement is limited to R-3a-6. R-3b-13's placement becomes SP-28 [S]; not taken: unplaced later work.\n- **AP-3: fixed.** SI-1 placement is now stated as the session's reading of (liii). SP-14 is split, and the SI-1 comments become SP-29.\n- **AP-4: fixed.** SP-21 is re-cited as a session point that no rule forbids.\n- **AP-5: fixed.** 59b moves to its own line, and the cut quote is marked.\n- **AP-6: fixed.** Carry-forwards 7 and 35 become SP-30, with the alternatives not taken.\n- **AP-7: fixed.** Q-155-86's Seen gains the 79a/82a line and d2-18 -> 3b-14.\n- **AP-8: fixed.** argsList is now described as a new field.\n\nLost-history lens:\n- **LH-1: fixed.** R-3b-12 is now \"origin open; recorded; no fix proposed\" in 4.1, section 5, 6.3, Q-155-87, P-L276-279, P-L366-367 and P-L452.\n  - SP-18's trace must not rest on the mirror reading. If it does lean on it, Q-155-90 goes with Q-155-87.\n  - Q-155-90's \"No 3b step depends\" and its Blocks line are corrected to match.\n- **LH-2: fixed.** Section 5 and predictions 4.5 now state the cause's standing: never accepted, never run, and the second paper prediction for this population. They add a fourth way back (the paper cause is incomplete) and name c3b3-01/-04 at c3b-dev1 as the first run evidence. The e-class-neg row gets \"never run at 3b [inference]\".\n- **LH-4, LH-5, LH-6: reworded.** A-5 now says 3b departs from the lost M2 ruling. The 3b-10 basis is tagged as written after runs were seen. Q-155-86 option 2's costs now note that the lost 3b still stopped and was retaken.\n\n**Predicted counts: unchanged.**\n- c: stop=2 note=0 on 90a's fail-then-pass, then c-35c stop=0.\n- d: stop=6 note=183 rows=111716 rc=10; stop=0 note=189 after an admission.\n- e steps: stop=0.\n\nNo correction moves a predicted row. SP-25's scan list gains four shapes: escaping eval closures, the order-dependent arrow shadow, writes and deletes of `arguments` under a plan (R-3b-15), and a top-level eval inside eval code's own with. The scan is pending.\n\n**Owner-reserved: drafted, none decided or asked.** Q-155-86 to -90 with the changes above; a JSContext change if a 2.2 member proves unreachable; the not-taken routes outside the compiler folder. NEXT_Q stays Q-155-86.\n\n**Recorded:** the answers lens reviewer's own `> /proc/self/fd/1` redirect slip, which it reported in its notes.",
    "verify": {
      "ok": true,
      "ready_for_next": "The RB-8 paper result holds. It is the amendment 65d67383 governed by correction-1 0b6ca328, with predictions 9d49c788 and allow draft bf149aa4, and rb8/MANIFEST.sha256 0f79a933 shows all 49 entries OK. The following must happen before 3b's candidate (o3b over R2) is built.\n\n(1) Session rulings (a new ruling, (lix) or later) on RB-8's session points SP-1..SP-30, as the correction left them. In particular:\n- 1.2's run-time hand-over. The store is wrapped into the last argument, Constant(InheritedContext) at VisitCallExpression L220. Execute takes the plan at its first statement, L129, and hands it to the program once, through a second slot set before L248. The FastCompiler prologue local #evalArgumentsPlan sits beside #evalNewTarget. The pass-on applies only when the callee answer has no With entry.\n- 2.1: the stop applies to holder cells only, with the strict start-offset test.\n- 2.2: the probe members are CaptureWithScopes, HasProperty, CurrentIntrinsicConstructor (internal, made visible through Engine AssemblyInfo L10), GetWithObjectBindingValue and ResolveIdentifierWithoutWithScopes.\n- SP-27 / R-3b-15. Under the plan, writes, updates and deletes keep 3a's route. That makes a new away-from-3a answer, decided by the session: 3b-14's shape with eval('arguments = 5; arguments') reads 1. The alternative not taken is nine declared paths.\n- SP-28, SP-29 and SP-30.\n- The record of the answers reviewer's redirect slip and of this verifier's redirect slips (session_points).\n\n(2) Either a correction-2 or wording inside the ruling for this verifier's nits:\n- correction-1's cross-references to '2.3' for the JSContext refinement should read 2.2;\n- 'records L264-265, L282' for reading (ii) should be L268, with L257;\n- Q-155-90 option 1's 'Costs: none for 3b' is stale;\n- carry-forwards 10, 13, 18 (R2 parts) and 29 are not placed;\n- L3A-29's recommendation is neither carried nor marked as not taken.\n\n(3) No owner answer is needed before RB-9. Q-155-86..Q-155-90 stay drafted and undecided, and NEXT_Q stays Q-155-86. Two paper results inside RB-9 come before mk-tree:\n- SP-18's trace of 3b-17. If it predicts a move, Q-155-87 is asked before mk-tree, and Q-155-90 goes with it when the trace leans on the engine's global entry.\n- SP-25's scan. It covers CI-18's shape, R-3b-14's, and correction 2.4's four added shapes: escaping eval closures, the order-dependent arrow shadow, writes and deletes under a plan, and a top-level eval inside eval code's own with. A hit is predicted by row or comes back.\nIf RB-9's design check or build finds any 2.2 member unreachable, a JSContext change is owner-reserved (83a) and is drafted then as a question.\n\n(4) RB-9 as SP-23 lays it out:\n- the design check of the candidate against amendment plus correction-1, including 1.2's store placement and take, and 2.2's members;\n- compile checks c3b-compile-<k>, up to 6;\n- development checks c3b-dev1..3 (DEVSTOP Q-155-39), with 3b's development expected file at a new path listed before c3b-dev1 (SP-13), and c3b3-01/-04 DECISIVE first;\n- three review lenses, a fixer and a verifier;\n- no gated step.\nRB-10 then follows: the 0-row allow file listed as A3_ALLOW, PREDICTION lines stamped before the first V13CHECK, the seven steps, and the stop or commit-candidate.",
      "checks": [
        {
          "name": "MANIFEST -c (rb8)",
          "result": "rb8/MANIFEST.sha256 = 0f79a933d05f5603bcd431951e85fe32439af33c043ff0e7f487dae7f063648e, 49 entries, all OK. It lists 7 files plus 41 read copies and SHA256SUMS: allow bf149aa4, carried-items 70fac28f, amendment 65d67383, correction-1 0b6ca328 (351 lines), design-to-code 8a8995ad, lost3a 01ea754c, predictions 9d49c788. read/SHA256SUMS 142e0527 checks all OK, and each of the 23 read/r2 copies is byte-equal to `git show 52425115:<path>`.",
          "pass": true
        },
        {
          "name": "No edit of design-3b.md or hashed text",
          "result": "rb2c/MANIFEST.sha256 dfc86489 shows all OK, and design-3b.md is b78c9cae with 820 lines. The amendment (65d67383, 564 lines) and predictions (9d49c788) are unchanged since review. The following also match their recorded sums: rb2b/design-3a.md 1777c696; rb6a dddcaf31, 1226fca1, 9a1bf750, 70d0e25c, 4502a5a4, 50358184, 1b5d3f24, 03eacc6c (rb6a MANIFEST all OK); v13 spec 6a5ea3d2, check-step 5b17a0b7, run-step 128f03b2, admit d38bb7a8 (2332 lines); records 0e2a4461; plan 21f97392.",
          "pass": true
        },
        {
          "name": "Nothing written outside rb8",
          "result": "In the scratchpad, only these are newer than 02:05: plan.md (02:05:29, the orchestrator's RB-8 launch line, before the stage); s155 (dir mtime 02:06:29 from creating rb8); rb8 itself. rb8 holds no .tmp or .new files. Nothing new is in /dev/shm. js-sjl155 HEAD = sjl-15-5 = 52425115 with a clean porcelain, and broiler.js main 18345e2b is clean. No model identifier or email appears in any rb8 file.",
          "pass": true
        },
        {
          "name": "Anchors spot-checked against R2 (26 groups, all sections)",
          "result": "All of these hold at 52425115.\n- 2.1: TryGetStaticIdentifierVariable L276/body L278-300; eval-code arguments L396-399; GetVariable flag L997; FastCompiler ctor argsList L131; DirectEvalSupport L245-248, Execute L105/L115/L127; CreateFunction L599-600; JSContext L1632-1636.\n- A-1: Parse.cs L54-66 (MapResolutions L65), Resolutions L107 and L119-120, FastCompiler L192-201.\n- A-2: TryGetFacts L268-286 (':' miss L279-283, throw L285).\n- A-3: Keep throw L133-134. A-5: L308 start-offset compare. A-6: L37-38 five names, L41 gate. A-8: L70-71. A-10: DynamicEntry offset L125.\n- A-11: FastFunctionScope L732 overlay; VisitCallExpression L498.\n- A-13: MapArgumentsAlias L179-183, L194-205 (null var scope counted as Script L196, EvalCode L202); ArgumentsAliasVarScopeOf L229.\n- A-16: HoldsFrameBindings L526-531. A-17: FunctionFactsOf ModelFacts L346-353, CreateFunction L347. A-18: VisitUnary L102-108.\n- Correction 1.1/1.2: #evalNewTarget FastCompiler L256-261; 114a comment L159-168; VisitArguments L110; Call with InheritedContext as the last argument L220; tailCall comment L101-102; first statement L129; early returns L131-142, L168-169, L180-181.\n- 2.1: VisitBlock L41; CreateHolderArguments L508-520; ArgumentsChain L489-492; L338.\n- 2.2: CaptureWithScopes L1465-1476 (public); TryResolveWithObject L1546 (private, @@unscopables L1554-1564); ResolveWithObject L1611-1623 with the overlay skip at L1618-1619; ResolveIdentifierWithoutWithScopes L1667; GetWithObjectBindingValue L1786-1792; CurrentIntrinsicConstructor internal static L2168-2169; WithScope private L148; Engine AssemblyInfo L10 InternalsVisibleTo(\"Broiler.JavaScript.Compiler\"); KeyStrings.GetOrCreate at DirectEvalSupport L55, L64, L266.\n- 3: VisitAssignment L206, L219, L729, L737; AssignIdentifier L1808-1815; VisitUnary L67-68, L82-84.\n- 4.3: BridgeTreeBuilder.Expressions L22 ('this' is an AstIdentifier).\n- 4.1: JSCode.Key L49-58 (no goal); BridgeScopes L27-30; with-callee VisitCallExpression L463-467, L484-499; JSContext L1687-1695; EvalOptions L606-611.\n- README L1391-1393 (59b), L1525, L1544-1548; spec L735-736.",
          "pass": true
        },
        {
          "name": "Lost-3a assumptions treated",
          "result": "F-1..F-14 are re-derived. Every D-01..D-32 is cited. CI-1..CI-28 are cited (CI-12 through the ranges CI-11..CI-14 and CI-3..CI-14). Every L3A item is cited except three. L3A-05 and L3A-26 are treated in substance (6.3, 6.5, A-15). L3A-29 (holds) has a recommendation, to list 3a's own compile-time throws beside 3b's new throws in 9.1, that is neither carried nor marked as not taken (nit). Every design-3b mechanism is rebuilt anew over 5f29310f.",
          "pass": true
        },
        {
          "name": "Carried items placed",
          "result": "All of 4.1's rows are placed, with correction 4.1 and 4.3: R-3b-12 has its origin open; SP-28 places R-3b-13 as a session placement; SP-29 takes the SI-1 comments; SP-30 takes carry-forwards 7 and 35; R-3b-14 and R-3b-15 are recorded open. Gap (nit): carry-forwards 10, 13, 18 (R2 parts) and 29, named open in rb7 next_stage_facts (7), appear nowhere in the amendment, the correction or carried-items. Expected: 'unchanged by 3b; texts lost, not dischargeable'.",
          "pass": true
        },
        {
          "name": "Predictions and allow draft vs b1/c3a-r rows by line and admit-v13.tsv",
          "result": "The previous sums agree, by line, in both b1/c3a-r/d/rows.tsv (d64562be, 111716 rows) and $REF/d: L310 10d7ff0d, L316 26bc4aa6, L318 0503eee8, L322 80ab6190, L325 f976bca2, L334 c86a235d. I reproduced all six, and the three new sums (afa2b6db, 01e90b26, 0d996fd7), from the row text '<name> => <value>\\n# exit=0\\n'.\n\nadmit-v13.tsv d38bb7a8 has 29 d|snippet rows, exactly L2304-L2332, and no 3b-, c3b3-, w06, y03 or w15 key. L2135, L2137, L2149, L2259, L2318 and L2324 are as cited.\n\nThe c3a-r SUMMARY lines are: a stop=0 note=1374 rows=213926; b stop=0 note=700 rows=107196 (0 prev notes); c stop=2 rc=10 then c-35c stop=0 (94df923a = $REF/c); d note=214 = 183 against $REF + 31 against prev (29 snippet + V015 + ff5/0004 from allow 71e25913); e 694, 2102 and 5924, stop=0. These confirm the predicted d stop=6 note=183 rows=111716 rc=10, and note=189 after an admission. e-annexb-neg L775/776, L815/816 and L1055/1056 are passed; e-eval-neg L397/398 is passed. Label map c9f5ff20 is c -> c-35c, and commit-id is '3a 5f29310f…'. The allow draft has 0 data rows, as 98a requires, and 3 conditional '#' rows.",
          "pass": true
        },
        {
          "name": "90a's count under (lvi)",
          "result": "Records L927 (90a) and L1076 ((lvi)) give 'stop=1 or 2 … (ref, and prev where A3_PREV is set)'. A3_PREV = b1/c3a-r, so stop=2 note=0 rows=7552 rc=10, then c-35c stop=0. Both-failed stops to the owner. This matches 3a's own record (SUMMARY c stop=2; STEPC fail-then-pass first=8.3 rerun 13.341 s). It is stated in amendment 6.2, SP-20 and correction 5.1.",
          "pass": true
        },
        {
          "name": "Owner questions complete and undecided",
          "result": "Q-155-86..Q-155-90 each have Seen, Why, Question, Options with costs, Recommended first, and Blocks. Correction 4.1-4.3 updates Q-155-86's Seen, its option-2 costs, Q-155-87's Seen and option 1, Q-155-88's wording, and Q-155-90's question and Blocks. None is asked or decided, and NEXT_Q stays Q-155-86. Nit: Q-155-90 option 1's 'Costs: none for 3b' was not updated after correction 4.1. If SP-18 leans on the entry, 'record only' leaves 3b-17 unpredicted, with its 2-line STOP risk.",
          "pass": true
        },
        {
          "name": "Correction-1 internal consistency",
          "result": "Sound on paper. The take at L129 comes before every early return, including the unlisted non-string return near L145. TryEvaluateInertProgram admits only literals and new.target. TryGetNestedDirectEvalText declines under a with (IsIntrinsicEvalUnshadowed), so the nested-constant path does not carry a plan around item 6. Nits:\n- L22 and L76 cite 'section 2.3' / '(2.3)' for the JSContext refinement, which is section 2.2.\n- 'records L264-265, L282' for reading (ii)'s reach is off: L264 is blank, L265 is a transcript header, and the reading's text ('with its reach traced') is at L268.\nThe tiering-recompile reach of #evalArgumentsPlan is disclosed as not traced (risk 5).",
          "pass": true
        }
      ],
      "problems": [
        "Nit (correction-1 L22, L76): the JSContext/@@unscopables refinement is cited as section 2.3, but it is section 2.2. Section 2.3 is A-2's reach.",
        "Nit (correction-1 L36-37): 'records L264-265, L282' for reading (ii)'s 'reach traced'. L264 is blank and L265 is a transcript header. The reading is at records L268, summarised near L257, and L282 records the retake's compliance with (ii).",
        "Nit (amendment Q-155-90 option 1, not corrected): 'Costs: none for 3b' is stale. Under correction 4.1, if SP-18's trace leans on the engine's entry, 'record only' keeps 3b-17 unpredicted, with a 2-line step-d STOP risk.",
        "Nit (placement gap): carry-forwards 10, 13, 18 (R2 parts) and 29, open per rb7 next_stage_facts (7), are not named in the amendment, correction-1 or carried-items.md. A one-line placement is missing: 'unchanged by 3b; texts lost; not dischargeable'.",
        "Nit (lost-3a coverage): L3A-29's recommendation (list 3a's own compile-time throws beside 3b's new throws in 9.1) is neither carried nor marked as not taken. L3A-05 and L3A-26 are treated in substance (6.3, 6.5, A-15) but not cited by id.",
        "Design note, not a defect of the paper (SP-27/R-3b-15): 3b would knowingly introduce an away-from-3a and away-from-edition answer in an ungated shape: eval('arguments = 5; arguments') in 3b-14's shape reads 1 where 3a and the edition read 5. It is recorded as a session point, with nine declared paths as the alternative not taken. The session should rule on it explicitly.",
        "Verifier departure from the redirect rule: several read-only commands in this verification used stderr redirects. These were `2>/dev/null` on find and cd, and `2>&1` on sha256sum -c and git rev-parse. One command used `cat ... > /dev/stdout | true`. None wrote to disk; all output went to stdout or was discarded. Recorded like the answers reviewer's slip ((lvi) SI-2, (lviii) SI-4)."
      ],
      "session_points": [
        "Rule on correction-1 1.2 (M3's hand-over, one plan per eval run). Recommended as written: the store is wrapped into the last argument, Execute takes the plan at L129, the second slot is set before L248 and cleared in a finally, and the prologue local #evalArgumentsPlan closes over the plan for arrows. Not taken: the amendment's held [ThreadStatic]; a run-id registry; a JSContext or cache route (owner-reserved, 83a).",
        "Rule on 1.2 item 6 / 1.3: the pass-on happens only when the callee answer has no With entry. Not taken: tracing the inner model's answer first.",
        "Rule on 2.1 (option 1): A-10's stop applies to holder cells only, with the strict start-offset test; the arrow-shadow half falls to R-3b-14. Not taken: an arrow-shadow half derived from FunctionFactsOf.",
        "Rule on 2.2: the with objects are captured at the store. The probe uses CaptureWithScopes, HasProperty and CurrentIntrinsicConstructor (internal; Engine AssemblyInfo L10 grants the Compiler assembly), GetWithObjectBindingValue, and the fallback ResolveIdentifierWithoutWithScopes. Not taken: probing through ResolveWithObject, which keeps 3b-14 at object, d stop=4. If a member proves unreachable, a JSContext change is owner-reserved (83a).",
        "Rule on 2.3: the eval branch gains a TryGetReferenceFacts read, which goes into A-2 and risk 1. Not taken: a sixth field in 3b's entry.",
        "Rule on SP-27 (R-3b-15). Writes, updates and deletes of eval code's arguments keep 3a's route under a plan, which is a new away answer that 3b introduces in an ungated shape. Not taken: routing them as well, which adds VisitAssignmentExpression, InternalUpdateExpression and VisitUnaryExpression as declared paths (nine).",
        "Rule on SP-28 (R-3b-13 placed beside R-3a-6 as a session placement, not 121a's), SP-29 (the SI-1 comments in 3b; SP-14 split) and SP-30 (carry-forward 7's part discharged by the records commit after 3b; a 3b admission text with carry-forward 35 at n+2b).",
        "Decide how the verifier's nits are fixed: a dated correction-2 under rb8, or the wording of the ruling. The nits are: the 2.3->2.2 cross-references; the records L268 citation; Q-155-90 option-1 costs; placement of carry-forwards 10, 13, 18 and 29; L3A-29's recommendation. Recommended: a short dated correction-2, because the correction is already hashed in MANIFEST. Alternative: record the fixes in the ruling text only.",
        "Record the departures from the redirect rule: the answers reviewer's `> /proc/self/fd/1` (already recorded in correction-1), and this verifier's `2>/dev/null`, `2>&1` and `> /dev/stdout` uses. Nothing was written to disk. Recommended: record only, as (lvi) SI-2 did, with no retake.",
        "Confirm SP-23's staging. RB-9 is the candidate o3b over R2, the design check, compile checks (up to 6), development checks (up to 3), the SP-18 trace and the SP-25 scan before mk-tree, three lenses, a fixer and a verifier, with no gated step. RB-10 is the allow file and the seven steps."
      ],
      "owner_questions": [
        {
          "id": "Q-155-86",
          "seen": "Drafted in amendment section 9, with correction 4.3's added Seen. c3a-r/d L310, L316 and L322 (= $REF) print false:undefined, undefined and object for 3b-02, 3b-08 and 3b-14. 3b predicts true:fn, number and number, each the edition's and node's. admit-v13.tsv d38bb7a8 admits no 3b snippet. 79a's and 82a's admissions were spent on the lost c3b2/c3b3. Not for asking now (SP-24).",
          "question": "How should commit 3b's three designed toward moves (3b-02, 3b-08, 3b-14) be admitted, given that no list row admits a 3b snippet?",
          "options": [
            "Ask at the stop (Recommended). Costs: a full retake of the seven steps; the admission reads observed outputs, not designed ones.",
            "Admit the three by row now (79a's form). Costs: departs from 101a's form; admits 3b-14 before the gate that produces it has run; needs a v13 paper stage; under 79a the lost 3b still stopped and was retaken.",
            "Hold 3b for a redesign. Costs: blocks every later commit."
          ],
          "blocks": "RB-10's allow file, under option 2 only; nothing of RB-9."
        },
        {
          "id": "Q-155-87",
          "seen": "Conditional: asked only if SP-18's trace predicts a move. 3b-17 prints function:2 at $REF, c2r and c3a-r (L325 f976bca2). At 3b its Global answer is not in the model's alias list, so it takes ResolveIdentifier, which reads the globalVars entry first. c3b3-09 reads 2:2:1, and no cause is read from that value (correction 4.1).",
          "question": "How should 3b treat a Script Annex B alias that the bridge admits and the model refuses, followed by a global-level direct eval (R-3b-13)?",
          "options": [
            "Model only; record, and admit at the stop (Recommended). Costs: a second admission of a known wrong answer; no gated test reaches the shape.",
            "Keep 3a's read for bridge aliases. Costs: reads the bridge's list at Script level, against 53b; needs a reviewed amendment before mk-tree.",
            "Fix the bridge first. Costs: a change outside the compiler folder before 3b; new predictions for the bridge's users."
          ],
          "blocks": "3b's mk-tree (option 2), and RB-10's PREDICTION line; asked together with Q-155-90 if SP-18 leans on the entry."
        },
        {
          "id": "Q-155-88",
          "seen": "Drafted, and asked only if the session wants run evidence. No step-d snippet holds a 3a holder binding of arguments between a with and a direct eval, or R-3b-14's eval-declared var arguments. The snippets-d-82 set is hashed.",
          "question": "Should 3b add snippets for M3's restated gate shapes?",
          "options": [
            "Paper scan, no snippet (Recommended). Costs: the gate's new conditions have no run evidence.",
            "Development-only twins. Costs: departs from 94a.",
            "Add step-d snippets. Costs: changes step d's set after RB-4; needs a v13 and inputs paper stage."
          ],
          "blocks": "Nothing under option 1; RB-9's development expected file under options 2 and 3."
        },
        {
          "id": "Q-155-89",
          "seen": "Conditional: asked only on a 3a-24 or 3a-37 drift at 3b, per (lv) M-2. Both are predicted unmoved; admit L2318 and L2324.",
          "question": "Snippet <3a-24|3a-37> printed <observed> where 125a admitted <admitted>. How should 3b proceed?",
          "options": [
            "Admit the drifted output and retake (Recommended). Costs: a retake; a second admission of the same known wrong answer.",
            "Trace first. Costs: a paper stage; the cause may lie outside the folder.",
            "Hold 3b. Costs: blocks later commits."
          ],
          "blocks": "3b's commit, once a drift occurs."
        },
        {
          "id": "Q-155-90",
          "seen": "Drafted; corrected by correction-1 4.1. c3b3-09 reads 2:2:1 at $REF, c2r, c3a and c3a-r (c86a235d). Commit 3b's prediction for 3b-17 may turn on what the engine's global entry holds.",
          "question": "Should c3b3-09's field 3 be read as R-3b-12's cause?",
          "options": [
            "Record only (Recommended). Costs: none for 3b unless SP-18's trace leans on the entry; then 3b-17 stays unpredicted, with a 2-line STOP risk. The amendment's text still says only 'none for 3b' (nit).",
            "Read it as the cause. Costs: a reading made after runs were seen, with no trace behind it.",
            "Trace the engine now. Costs: a stage outside 3b's rows."
          ],
          "blocks": "Nothing of 3b, unless SP-18's trace leans on the entry; then it goes with Q-155-87."
        }
      ],
      "next_facts": "STATE AT RB-8 VERIFY (2026-12-15, paper only; nothing ran, built, committed, pushed or fetched; git read-only with GIT_OPTIONAL_LOCKS=0; config-v13.sh not read).\n\nRepositories:\n- sjl-15-5 = R2 524251153003ded79b3bb84b2d83f20ff719e410, clean, over 3a 5f29310febd6af69c74d0ea2c8cd5879475a066f. R2 and 3a differ only in docs/evidence/sjl-15-001/README.md and docs/public-api.md.\n- broiler.js main 18345e2b, clean.\n- NEXT_Q = Q-155-86 (Q-155-78, -81, -84 drafted, unasked). Q-155-86..Q-155-90 are drafted in amendment section 9 with correction-1 changes, undecided.\n\nRB-8 FILES (all under s155/rb8/; MANIFEST.sha256 = 0f79a933d05f5603bcd431951e85fe32439af33c043ff0e7f487dae7f063648e, 49 entries, all OK):\n- design-3b-amendment-2026-12-15.md 65d67383 (564 lines);\n- design-3b-amendment-2026-12-15-correction-1.md 0b6ca328fdb907e401b03b583655ba8a8fc5274314f3da2072d520f19ef03ccc (351 lines; it governs where it differs from the amendment and corrects predictions in 5.1);\n- predictions-vs-commit3a.md 9d49c788;\n- allow-prev-3b.tsv bf149aa4 (0 data rows, 3 conditional '#' rows; 3b-14's reason field changes only on filing);\n- design-to-code.md 8a8995ad (D-01..D-32);\n- lost3a-vs-real3a.md 01ea754c (L3A-01..33);\n- carried-items.md 70fac28f (CI-1..28);\n- read/ (SHA256SUMS 142e0527; the r2 copies equal the R2 blobs).\nrb2c/design-3b.md b78c9cae (820 lines) is unedited; rb2c MANIFEST dfc86489 is all OK.\n\n3b DESIGN AS IT NOW STANDS:\n- Six declared paths: Resolutions, ModelFacts, VisitIdentifier, VisitCallExpression, DirectEvalSupport, FastCompiler.cs.\n- The map rides MapResolutions. The entry is (Offset, Name, Kind, FallbackKind, HasWithEntry), with a no-throw lookup.\n- arguments is excluded at the dispatch's head. M2 is 3a's CheckCrossedBoundaries. M5 is narrowed to arguments.\n- M3/M7 gate: a With-entry start offset strictly greater than the owner's start, and no holder cell between.\n- Hand-over: the store is wrapped into the last call argument at VisitCallExpression L220. Execute takes the plan at L129, and a second slot is set before L248 with a finally. The prologue local #evalArgumentsPlan sits beside #evalNewTarget (FastCompiler L256-261). The pass-on happens only when there is no With entry.\n- Probe: CaptureWithScopes (innermost N at the store), HasProperty, @@unscopables via CurrentIntrinsicConstructor (internal; visible via Engine AssemblyInfo L10), GetWithObjectBindingValue, fallback ResolveIdentifierWithoutWithScopes. ResolveWithObject is not used.\n- New residuals: R-3b-14 and R-3b-15 (writes, updates and deletes keep 3a's route; an away-from-3a shape).\n- R-3b-12's origin is open.\n- Not traced: how the tiering recompile reaches #evalArgumentsPlan (risk 5).\n\nPREDICTIONS (unchanged by correction-1):\n- a: stop=0 note=1374 rows=213926.\n- b: stop=0 note=700 rows=107196.\n- c: stop=0; on 90a's fail-then-pass, stop=2 note=0 rows=7552 rc=10, then c-35c stop=0 (timing key L412, against $REF and b1/c3a-r/c-35c 94df923a).\n- d: stop=6 note=183 rows=111716 rc=10. The six are 3b-02 L310 10d7ff0d->afa2b6db, 3b-08 L316 26bc4aa6->01e90b26 and 3b-14 L322 80ab6190->0d996fd7, each x (ref, prev). 3b-14 holds only with 2.1's gate and 2.2's probe; otherwise stop=4.\n- d, other counts: 3b-17 (L325 f976bca2) is unpredicted, +2 if it moves. 3b-10 L318 and c3b3-09 L334 are unmoved. 125a's 29 (admit L2304-L2332) stay reference NOTEs. After an admission: d stop=0 note=189.\n- e-eval-neg 694, e-annexb-neg 2102 (the 16 lost-3b rows passed), e-class-neg 5924: all stop=0.\nc3a-r's d note=214 is 183 against $REF plus 31 against prev.\n\nBEFORE RB-9's mk-tree:\n- session rulings on SP-1..SP-30 and on correction-1's choices;\n- the verifier's nits fixed (correction-2 recommended): cross-references 2.3->2.2; records L268 for reading (ii); Q-155-90 option-1 costs; placement of carry-forwards 10, 13, 18 and 29; L3A-29;\n- SP-18's trace of 3b-17. If it predicts a move, ask Q-155-87 before mk-tree, with Q-155-90 if the trace leans on the engine entry;\n- SP-25's scan. Shapes: CI-18, R-3b-14, escaping eval closures, the order-dependent arrow shadow, writes and deletes under a plan, and a top-level eval inside eval code's own with;\n- the design check that confirms 1.2's store and take placement and that 2.2's members are reachable. If one is unreachable, a JSContext change is owner-reserved (83a).\n\nBudget: up to 6 compile checks (c3b-compile-<k>) and up to 3 development checks (c3b-dev1..3; DEVSTOP Q-155-39). 3b's development expected file goes at a new path. c3b3-01/-04 are DECISIVE and read first at c3b-dev1. A3_PREV = b1/c3a-r (commit-id '3a 5f29310f', label map c9f5ff20, allow 71e25913). 3b's parent R2 is one docs-only hop.\n\nRecords: common-rules-1118-reconstructed.md 0e2a4461 (1082 lines, through (lviii)); plan.md 21f97392 (last line: RB-8 launched 02:05:29Z).\n\nDepartures to record: the answers reviewer's `> /proc/self/fd/1`, and this verifier's `2>/dev/null`, `2>&1` and `> /dev/stdout` uses. None wrote to disk."
    }
  },
  "workflowProgress": [
    {
      "type": "workflow_phase",
      "index": 1,
      "title": "Read"
    },
    {
      "type": "workflow_phase",
      "index": 2,
      "title": "Amend"
    },
    {
      "type": "workflow_phase",
      "index": 3,
      "title": "Review"
    },
    {
      "type": "workflow_phase",
      "index": 4,
      "title": "Fix"
    },
    {
      "type": "workflow_phase",
      "index": 5,
      "title": "Verify"
    },
    {
      "type": "workflow_agent",
      "index": 1,
      "label": "read:design-to-code",
      "phaseIndex": 1,
      "phaseTitle": "Read",
      "agentId": "a4fbc3367b7a6c015",
      "model": "<model>-5-5",
      "state": "done",
      "startedAt": 1797300327565,
      "queuedAt": 1797300327562,
      "attempt": 1,
      "lastToolName": "StructuredOutput",
      "lastToolSummary": "RB-8 design-to-code (paper only) is written to /tmp/claude-…",
      "promptPreview": "SJL-15.5 B-1 redo, stage RB-8 (paper only): commit 3b's design reconciled with the code as it now stands after commit 3a and R2. NOTHING RUNS: no build, launch, dotnet, node, v13 script run, commit, push or fetch; read-only git (GIT_OPTIONAL_LOCKS=0) on /home/user/js-sjl155 and /home/user/broiler.js. READ FIRST: the records /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/common-rules-1118-recons…",
      "promptFramed": true,
      "lastProgressAt": 1797301095382,
      "tokens": 349711,
      "toolCalls": 69,
      "durationMs": 767817,
      "resultPreview": "{\"summary\":\"RB-8 design-to-code (paper only) is written to /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/design-to-code.md (sha256 8a8995ad..., 377 lines). Read-only git copies of every cited file at 783e5759 and R2 are under rb8/read/, mode 0444, with SHA256SUMS (41 entries).\\n\\nNothing ran apart from read-only git and one python3 -I sum comparison. That comparison read b1/c3a-r/d/ro…"
    },
    {
      "type": "workflow_agent",
      "index": 2,
      "label": "read:lost3a-vs-real3a",
      "phaseIndex": 1,
      "phaseTitle": "Read",
      "agentId": "a104b4e6c4495c5b7",
      "model": "<model>-5-5",
      "state": "done",
      "startedAt": 1797300327565,
      "queuedAt": 1797300327562,
      "attempt": 1,
      "lastToolName": "StructuredOutput",
      "lastToolSummary": "RB-8 reader lost3a-vs-real3a, paper only. Nothing was built…",
      "promptPreview": "SJL-15.5 B-1 redo, stage RB-8 (paper only): commit 3b's design reconciled with the code as it now stands after commit 3a and R2. NOTHING RUNS: no build, launch, dotnet, node, v13 script run, commit, push or fetch; read-only git (GIT_OPTIONAL_LOCKS=0) on /home/user/js-sjl155 and /home/user/broiler.js. READ FIRST: the records /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/common-rules-1118-recons…",
      "promptFramed": true,
      "lastProgressAt": 1797301115886,
      "tokens": 344812,
      "toolCalls": 59,
      "durationMs": 787616,
      "resultPreview": "{\"summary\":\"RB-8 reader lost3a-vs-real3a, paper only. Nothing was built, run, committed or fetched. Git use was read-only with GIT_OPTIONAL_LOCKS=0.\\n\\nWritten: /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/lost3a-vs-real3a.md (sha256 01ea754c..., 381 lines).\\n\\nHeadline:\\n- design-3b's '3a (previous)' column holds byte for byte on 25 of 27 cells. All 27 of 3b's snippets print the sam…"
    },
    {
      "type": "workflow_agent",
      "index": 3,
      "label": "read:carried-items",
      "phaseIndex": 1,
      "phaseTitle": "Read",
      "agentId": "a51c0df94a1efc01d",
      "model": "<model>-5-5",
      "state": "done",
      "startedAt": 1797301095385,
      "queuedAt": 1797300327562,
      "attempt": 1,
      "lastToolName": "StructuredOutput",
      "lastToolSummary": "I wrote /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s…",
      "promptPreview": "SJL-15.5 B-1 redo, stage RB-8 (paper only): commit 3b's design reconciled with the code as it now stands after commit 3a and R2. NOTHING RUNS: no build, launch, dotnet, node, v13 script run, commit, push or fetch; read-only git (GIT_OPTIONAL_LOCKS=0) on /home/user/js-sjl155 and /home/user/broiler.js. READ FIRST: the records /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/common-rules-1118-recons…",
      "promptFramed": true,
      "lastProgressAt": 1797301956585,
      "tokens": 394679,
      "toolCalls": 94,
      "durationMs": 861199,
      "resultPreview": "{\"summary\":\"I wrote /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/carried-items.md (612 lines, sha256 70fac28f…). It is paper only and was made with read-only git at R2 52425115. Nothing was built or run, and design-3b.md (b78c9cae) was not edited. It covers 28 carried items, CI-1 to CI-28, each with its anchor at R2, a status, the consequence for 3b and a placement.\\n\\n**118a's quest…"
    },
    {
      "type": "workflow_agent",
      "index": 4,
      "label": "predictions",
      "phaseIndex": 1,
      "phaseTitle": "Read",
      "agentId": "a3c2ad35253c52b88",
      "model": "<model>-5-5",
      "state": "done",
      "startedAt": 1797301956593,
      "queuedAt": 1797301956591,
      "attempt": 1,
      "lastToolName": "StructuredOutput",
      "lastToolSummary": "I wrote the two RB-8 files, on paper only. Nothing was buil…",
      "promptPreview": "SJL-15.5 B-1 redo, stage RB-8 (paper only): commit 3b's design reconciled with the code as it now stands after commit 3a and R2. NOTHING RUNS: no build, launch, dotnet, node, v13 script run, commit, push or fetch; read-only git (GIT_OPTIONAL_LOCKS=0) on /home/user/js-sjl155 and /home/user/broiler.js. READ FIRST: the records /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/common-rules-1118-recons…",
      "promptFramed": true,
      "lastProgressAt": 1797302574335,
      "tokens": 391975,
      "toolCalls": 68,
      "durationMs": 617742,
      "resultPreview": "{\"steps\":[{\"step\":\"a\",\"keys\":\"a|P|<id>|<variant> and a|K|<id>|<variant> (106963 each; c3a-r/a/rows.tsv f3242ad8, 213926 rows); answer outcome|type|message; judged against b1/c3a-r/a row by row and against $REF/a by the list\",\"design_prediction\":\"design-3b 9.1: no move against 3a (no parser or early-error change); 3b's new compile-time throws (duplicate offset over every reference D-04; eval/undefi…"
    },
    {
      "type": "workflow_agent",
      "index": 5,
      "label": "amend",
      "phaseIndex": 2,
      "phaseTitle": "Amend",
      "agentId": "a8b4afc869523548e",
      "model": "<model>-5-5",
      "state": "done",
      "startedAt": 1797302574342,
      "queuedAt": 1797302574340,
      "attempt": 1,
      "lastToolName": "SubagentHandback",
      "lastToolSummary": "RB-8 amendment author: done, paper only. Nothing was built,…",
      "promptPreview": "SJL-15.5 B-1 redo, stage RB-8 (paper only): commit 3b's design reconciled with the code as it now stands after commit 3a and R2. NOTHING RUNS: no build, launch, dotnet, node, v13 script run, commit, push or fetch; read-only git (GIT_OPTIONAL_LOCKS=0) on /home/user/js-sjl155 and /home/user/broiler.js. READ FIRST: the records /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/common-rules-1118-recons…",
      "promptFramed": true,
      "lastProgressAt": 1797303162874,
      "tokens": 314592,
      "toolCalls": 39,
      "durationMs": 588531,
      "resultPreview": "RB-8 amendment author: done, paper only. Nothing was built, launched or run: no dotnet, node or v13 script, no commit, push or fetch. Reads were of recorded files and the readers' copies under rb8/read/r2, plus sha256sum. The only writes were two files under rb8: the amendment, and a python3 -I in-place edit of that same file for four citation fixes. design-3b.md was not edited (still b78c9cae) an…"
    },
    {
      "type": "workflow_agent",
      "index": 6,
      "label": "review:code-soundness",
      "phaseIndex": 3,
      "phaseTitle": "Review",
      "agentId": "a26a820da9bfbc309",
      "model": "<model>-5-5",
      "state": "done",
      "startedAt": 1797303162884,
      "queuedAt": 1797303162879,
      "attempt": 1,
      "lastToolName": "StructuredOutput",
      "lastToolSummary": "Read only. I used read-only git with GIT_OPTIONAL_LOCKS=0 o…",
      "promptPreview": "SJL-15.5 B-1 redo, stage RB-8 (paper only): commit 3b's design reconciled with the code as it now stands after commit 3a and R2. NOTHING RUNS: no build, launch, dotnet, node, v13 script run, commit, push or fetch; read-only git (GIT_OPTIONAL_LOCKS=0) on /home/user/js-sjl155 and /home/user/broiler.js. READ FIRST: the records /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/common-rules-1118-recons…",
      "promptFramed": true,
      "lastProgressAt": 1797303805778,
      "tokens": 252895,
      "toolCalls": 43,
      "durationMs": 642893,
      "resultPreview": "{\"findings\":[{\"severity\":\"blocking\",\"file\":\"/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/design-3b-amendment-2026-12-15.md\",\"summary\":\"A-12/SP-10's run-time hand-over has every eval-code Inherited `arguments` read an ambient [ThreadStatic] plan when the read runs, not when the eval is entered. A closure made by eval code and called after Execute returns sees no plan. If called while …"
    },
    {
      "type": "workflow_agent",
      "index": 7,
      "label": "review:answers-and-predictions",
      "phaseIndex": 3,
      "phaseTitle": "Review",
      "agentId": "ad23b2f6dc26860e1",
      "model": "<model>-5-5",
      "state": "done",
      "startedAt": 1797303162885,
      "queuedAt": 1797303162880,
      "attempt": 1,
      "lastToolName": "StructuredOutput",
      "lastToolSummary": "Review of /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2…",
      "promptPreview": "SJL-15.5 B-1 redo, stage RB-8 (paper only): commit 3b's design reconciled with the code as it now stands after commit 3a and R2. NOTHING RUNS: no build, launch, dotnet, node, v13 script run, commit, push or fetch; read-only git (GIT_OPTIONAL_LOCKS=0) on /home/user/js-sjl155 and /home/user/broiler.js. READ FIRST: the records /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/common-rules-1118-recons…",
      "promptFramed": true,
      "lastProgressAt": 1797303508708,
      "tokens": 198723,
      "toolCalls": 53,
      "durationMs": 344348,
      "resultPreview": "{\"findings\":[{\"severity\":\"should-fix\",\"file\":\"/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/design-3b-amendment-2026-12-15.md\",\"summary\":\"Q-155-87's 'Seen' paragraph reads c3b3-09's field 3 as evidence of the stale globalVars mirror. That is the reading 3.2 says is not made and Q-155-90 reserves to the owner.\",\"evidence\":\"L476-477 (Q-155-87 Seen): \\\"`c3b3-09` field 3 (`1` at `$REF`) s…"
    },
    {
      "type": "workflow_agent",
      "index": 8,
      "label": "review:lost-history",
      "phaseIndex": 3,
      "phaseTitle": "Review",
      "agentId": "a2c1405695111f23a",
      "model": "<model>-5-5",
      "state": "done",
      "startedAt": 1797303508710,
      "queuedAt": 1797303162880,
      "attempt": 1,
      "lastToolName": "StructuredOutput",
      "lastToolSummary": "Review of /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2…",
      "promptPreview": "SJL-15.5 B-1 redo, stage RB-8 (paper only): commit 3b's design reconciled with the code as it now stands after commit 3a and R2. NOTHING RUNS: no build, launch, dotnet, node, v13 script run, commit, push or fetch; read-only git (GIT_OPTIONAL_LOCKS=0) on /home/user/js-sjl155 and /home/user/broiler.js. READ FIRST: the records /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/common-rules-1118-recons…",
      "promptFramed": true,
      "lastProgressAt": 1797303979285,
      "tokens": 234990,
      "toolCalls": 34,
      "durationMs": 470574,
      "resultPreview": "{\"findings\":[{\"severity\":\"should-fix\",\"file\":\"/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/design-3b-amendment-2026-12-15.md\",\"summary\":\"The amendment reserves one reading for the owner but uses it in three other places. Reading c3b3-09's field 3 as evidence of R-3b-12, the engine's stale globalVars mirror, is held back in 3.2 and Q-155-90 and used as fact in 4.1, section 5, Q-155-87…"
    },
    {
      "type": "workflow_agent",
      "index": 9,
      "label": "fixer",
      "phaseIndex": 4,
      "phaseTitle": "Fix",
      "agentId": "ac0f5a7c6e0106076",
      "model": "<model>-5-5",
      "state": "done",
      "startedAt": 1797303979294,
      "queuedAt": 1797303979292,
      "attempt": 1,
      "lastToolName": "SubagentHandback",
      "lastToolSummary": "RB-8 fixer: all 25 findings hold and all are fixed on paper…",
      "promptPreview": "SJL-15.5 B-1 redo, stage RB-8 (paper only): commit 3b's design reconciled with the code as it now stands after commit 3a and R2. NOTHING RUNS: no build, launch, dotnet, node, v13 script run, commit, push or fetch; read-only git (GIT_OPTIONAL_LOCKS=0) on /home/user/js-sjl155 and /home/user/broiler.js. READ FIRST: the records /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/common-rules-1118-recons…",
      "promptFramed": true,
      "lastProgressAt": 1797304374525,
      "tokens": 215636,
      "toolCalls": 29,
      "durationMs": 395231,
      "resultPreview": "RB-8 fixer: all 25 findings hold and all are fixed on paper. Nothing was run, built, committed, pushed or fetched. git was used read-only with GIT_OPTIONAL_LOCKS=0, and config-v13.sh was not read.\n\n**Files** (all under /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/)\n- NEW: /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb8/design-3b-amendment-2026-12-15-correction-1.md\n  - sha…"
    },
    {
      "type": "workflow_agent",
      "index": 10,
      "label": "verifier",
      "phaseIndex": 5,
      "phaseTitle": "Verify",
      "agentId": "a91b13e0d914d2e15",
      "model": "<model>-5-5",
      "state": "done",
      "startedAt": 1797304374530,
      "queuedAt": 1797304374528,
      "attempt": 1,
      "lastToolName": "StructuredOutput",
      "lastToolSummary": "The RB-8 paper result holds. It is the amendment 65d67383 g…",
      "promptPreview": "SJL-15.5 B-1 redo, stage RB-8 (paper only): commit 3b's design reconciled with the code as it now stands after commit 3a and R2. NOTHING RUNS: no build, launch, dotnet, node, v13 script run, commit, push or fetch; read-only git (GIT_OPTIONAL_LOCKS=0) on /home/user/js-sjl155 and /home/user/broiler.js. READ FIRST: the records /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/common-rules-1118-recons…",
      "promptFramed": true,
      "lastProgressAt": 1797304811463,
      "tokens": 210799,
      "toolCalls": 50,
      "durationMs": 436933,
      "resultPreview": "{\"ok\":true,\"ready_for_next\":\"The RB-8 paper result holds. It is the amendment 65d67383 governed by correction-1 0b6ca328, with predictions 9d49c788 and allow draft bf149aa4, and rb8/MANIFEST.sha256 0f79a933 shows all 49 entries OK. The following must happen before 3b's candidate (o3b over R2) is built.\\n\\n(1) Session rulings (a new ruling, (lix) or later) on RB-8's session points SP-1..SP-30, as t…"
    }
  ],
  "totalTokens": 2908812,
  "totalToolCalls": 538
}