{
  "summary": "RB-6a (paper only): reconcile design-3a with the code at R1 after commits 1, 1a, 2; fold carried items; re-derive 3a allow file vs commit 2 with key-form check; dated amendment; review; fix; verify",
  "agentCount": 8,
  "logs": [],
  "result": {
    "reads": [
      {
        "key": "design-to-code",
        "summary": "I compared design-3a (sections 3.1 to 3.7) and every file:line in code-map-3a against R1 (c1874347). Nothing ran except read-only git and a short line-comparison script over saved copies of the changed files. design-3a is untouched; all 66 files in its MANIFEST still check OK.\n\n**Overall:**\n- **Library unchanged.** Nothing under Broiler.ECMAScript changed between 783e5759 and R1, so every library anchor holds.\n- **Unchanged files.** All of these hold at the same lines: the IL generator, LinqExpressions, Runtime, BuiltIns, CallFrames, CallStackItem, FastFunctionScope, the with lowering, VisitAssignmentExpression, VisitProgram, ForLoopPreparation and the bridge tree builder.\n- **Shifted lines, same text.**\n  - CreateFunction +4: the eval-shadow boundary is now L331-342 and the frame-pop try is L473-484.\n  - VisitIdentifier -5 after the `arguments` branch head.\n  - FastCompiler +13 for the block-function sites (L695-713, L776-849, GetAnnexBOuterBinding L881-909).\n  - VisitCallExpression: rule (b)'s site is now L154-157.\n  - JSContext: +34 from old L1112 on; commit 1's hunks sit at old L980-1007 and L2706-2733.\n- **Changed code the design reads.**\n  - The `arguments`-in-a-class-field throw is gone, so M2/M4's insertion point is now after L338-339 and before L350.\n  - The K14 readers (FastCompiler L698, L783, L805), MaterializeArgumentsBinding L489 and VisitBlock L84 now read commit 2's per-function facts map, which code-map-3a had predicted.\n  - The map's value is a two-field record (FunctionParameterFacts, the S-1(a) form). 3a has to add four fields: DirectEvalInParameters, DirectEvalInBody, DirectEvalOrWithWithin, CreatesArguments.\n  - DirectEvalSupport's Validate became ParseEvalCode; the compiled call binds a 28-parameter Execute overload.\n  - The eval goal is now set at FastCompiler L203 (with 114a's empty defaults); the old BridgeGoal.Eval line, L132, is gone.\n  - The bridge's source-offset frame moved to SyntaxRequests.cs L63.\n  - The \"strict code first\" guard's stated reason no longer holds: commit 2 already reads the map for every compiled function (CreateFunction L268). Commit 2's seven gated steps all passed, which shows function offsets agree with the map's keys.\n\n**New, and needed by M1:** ParseProgram (Parse.cs L32-60) returns only the converted program and the model. The library's ProgramNode never leaves its large-stack parse thread, and the model has no getter for the tree. So 3a must declare Parse.cs. The typed walk should run inside OnParseThread, because it would be the first recursive walk of the library's tree on the constructor's ordinary stack.\n\n**New from the code:** a script's own top-level `arguments` already gets an arguments object (VisitIdentifier L426). That contradicts design-3a's \"at program scope no compile-time scope declares `arguments`\" (3.3, 3.5 item 2, residual R-3a-3).\n\n**New from recorded runs (owner's):** for 7 of the 51 3a snippets, the commit-2 answer design-3a guessed is not what commit 2 actually printed. Commit 2's output equals the reference in all seven: 3a-10, 3a-21, 3a-38, 3a-41, 3a-44, 3a-48, 3a-49. These undercut premises in 3.3 and 3.5. Because they are readings made after runs were seen, they are drafted for the owner from Q-155-74 on the pattern of answer 110a.\n\n**Carried items:**\n- 114a's M4 (where in the commit-3 series it goes) is drafted for the owner.\n- SI-4 (the code cache's goal mix) is listed beside M4.\n- The S-3 dead code (CompileEvalRequestFor, plus CaptureDirectEvalPrivateNames) is deleted where 3a already declares the file.\n- SI-3: FastCompiler.cs L174-180 is reworded in 3a.\n- S-4 and SI-3 edits in other compiler files are left to a later cleanup; the five S-4 paths outside the compiler folder are owner-reserved.\n\nFiles are in /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb6a/:\n- design-to-code.md\n- read/base, read/r1 (read-only copies, sums in read/SHA256SUMS)\n- work/linemap.py, work/linemap-out.txt",
        "items": [
          {
            "id": "I-01",
            "design_ref": "design-3a 3.1 FastCompiler.cs row; code-map 4.3",
            "at_783e5759": "constructor parse + ValidateProgram; VisitRuntimeFunctionDeclaration L682-700; AppendAnnexBOuterBindingAssignments L763-836",
            "at_r1": "ParseProgram tuple L202-204, directEvalCalls L205, functionFactsByOffset L207, ForLoopPreparation L211; L695-713; L776-849",
            "status": "moved",
            "consequence": "M1: the reference map goes between L207 and L211 (model live, before the for-loop pass, H-1). M4 sites +13, text equal except the FF2 readers (I-20).",
            "owner_reserved": false,
            "recommendation": "Re-anchor only. Not taken: building the map after L211 (temporaries exist then)."
          },
          {
            "id": "I-02",
            "design_ref": "design-3a 3.1 ModelFacts row; 3.2 Holder facts; M2/M3/M5 sketches",
            "at_783e5759": "no per-function map (design-2 2.3 draft)",
            "at_r1": "ModelFacts L233-238 FunctionParameterFacts(HasSimpleParameterList, ParameterNames); MapFunctionFacts L254-273; FunctionFactsOf L295-302 (miss and collision throw)",
            "status": "changed",
            "consequence": "M1/M2/M3/M5 read DirectEvalInParameters, DirectEvalInBody, DirectEvalOrWithWithin and CreatesArguments from FunctionFactsOf; the record lacks them.",
            "owner_reserved": false,
            "recommendation": "Extend the one record with copied booleans (S-1(a) form, no library node) and rename it. Not taken: a second map keyed the same way."
          },
          {
            "id": "I-03",
            "design_ref": "design-3a 3.1 file list; 3.2 MapResolutions(ProgramNode tree, ...); code-map 3.1",
            "at_783e5759": "Parse.cs absent; parse via SharedSyntaxBridge",
            "at_r1": "Parse.cs L32-60 ParseProgram returns (AstProgram Program, SemanticModel Model); ProgramNode only inside the OnParseThread lambda (L49-59); SemanticModel has no tree member (PublicAPI L160-180)",
            "status": "new",
            "consequence": "M1's typed walk from ParseResult.Tree cannot be written in the files 3.1 declares.",
            "owner_reserved": false,
            "recommendation": "Declare C/Syntax/FastCompiler.Parse.cs in 3a (inside the compiler folder); ParseProgram also returns the compact map or the tree. DirectEvalSupport reads .Program by name (L640) and need not be declared. Not taken: a Frontend tree member (against 74a)."
          },
          {
            "id": "I-04",
            "design_ref": "design-3a 3.2 walk; 11 risks",
            "at_783e5759": "n/a",
            "at_r1": "parse and bridge build run on a stack of at least ParseLimits.StackBytes (SyntaxThread.cs L32-35); constructor maps L205-207 are flat loops",
            "status": "new",
            "consequence": "M1: a recursive walk on the constructor's stack is a new overflow risk for deep trees [inference].",
            "owner_reserved": false,
            "recommendation": "Run the walk inside the OnParseThread lambda and return only the compact map. Not taken: an iterative explicit-stack walk in the constructor."
          },
          {
            "id": "I-05",
            "design_ref": "design-3a 3.2 Key; code-map 2.1 SharedSyntaxBridge L167; code-map H-5",
            "at_783e5759": "SharedSyntaxBridge.cs L167 new SourceText(code.Value, \"\", code.Offset)",
            "at_r1": "P/SharedSyntax/SyntaxRequests.cs L63, same frame; Parse.cs L35 request and L51 BridgeTokens from one span; commit 2 reads FunctionFactsOf for every function (CreateFunction L268); c2r seven steps stop=0",
            "status": "moved",
            "consequence": "M1: offset agreement is shown by run for function nodes and commit 1's eval identifiers; Identifier/BindingIdentifier rest on the same frame.",
            "owner_reserved": false,
            "recommendation": "Cite the new anchors and the run evidence; keep risk 1 for identifier keys. Not taken: dropping risk 1."
          },
          {
            "id": "I-06",
            "design_ref": "design-3a 3.2 Strict code first",
            "at_783e5759": "map drafted; guard keeps the map unread for strict/class/module code",
            "at_r1": "FunctionFactsOf read unconditionally at CreateFunction L268 and L1024, VisitIdentifier L489, VisitBlock L84, FastCompiler L698/L783/L805",
            "status": "changed",
            "consequence": "M2/M3/M5: the guard stays right on meaning (strict code gives no sloppy-eval or BlockFunction answer), but its stated reason is gone.",
            "owner_reserved": false,
            "recommendation": "Keep !isStrictFunction first and reword the reason. Not taken: dropping the guard (DirectEvalInBody is true for strict functions too)."
          },
          {
            "id": "I-07",
            "design_ref": "design-3a 3.2-3.6 F/ anchors; code-map 2.1-2.2",
            "at_783e5759": "SemanticModel, DeclarationsWalk, DeclarationTables, SyntaxTree, PublicAPI, SemanticModelTests at cited lines",
            "at_r1": "Broiler.ECMAScript unchanged (git diff empty)",
            "status": "holds",
            "consequence": "The simulations and model reasoning of 3.2 stand unchanged.",
            "owner_reserved": false,
            "recommendation": "None."
          },
          {
            "id": "I-08",
            "design_ref": "design-3a 3.2 retention (model dropped after the constructor)",
            "at_783e5759": "no maps",
            "at_r1": "FastCompiler L85-96 and ModelFacts L27-30 comments: the direct-eval and per-function maps are all the compiler holds",
            "status": "changed",
            "consequence": "M1's third map makes both comments untrue in files 3a declares.",
            "owner_reserved": false,
            "recommendation": "Reword both in 3a, comment only (S-2 pattern). Not taken: leave them to a cleanup."
          },
          {
            "id": "I-09",
            "design_ref": "code-map 3.2 H-1",
            "at_783e5759": "FastCompiler L202 ForLoopPreparation.Prepare",
            "at_r1": "L211, after the maps L205-207",
            "status": "moved",
            "consequence": "M1: the name check for for-loop temporaries stays needed.",
            "owner_reserved": false,
            "recommendation": "Re-anchor."
          },
          {
            "id": "I-10",
            "design_ref": "design-3a 3.3 boundary sketch; code-map 4.2",
            "at_783e5759": "CreateFunction L327-338 (L334), restored L409",
            "at_r1": "L331-342 (detector call at L338), L413",
            "status": "moved",
            "consequence": "M2's sketch applies as written; detectors still exist (VisitIdentifier L137-170).",
            "owner_reserved": false,
            "recommendation": "Re-anchor."
          },
          {
            "id": "I-11",
            "design_ref": "design-3a 3.3 TryResolveEvalShadow; code-map 4.1",
            "at_783e5759": "VisitIdentifier L22-131 and sub-lines",
            "at_r1": "L22-131 byte-equal",
            "status": "holds",
            "consequence": "M2's gate and chain apply as written.",
            "owner_reserved": false,
            "recommendation": "None."
          },
          {
            "id": "I-12",
            "design_ref": "design-3a 3.3 arguments-branch sketch (after L343-344, before L355); code-map 4.1",
            "at_783e5759": "VisitIdentifier L343-344 class-field throw; TryGetBlockScopedArguments L355",
            "at_r1": "throw deleted by commit 2 (EE1), comment L338-339; TryGetBlockScopedArguments L350",
            "status": "changed",
            "consequence": "M2/M4 route insertion point re-anchored; no behaviour (field initialisers are strict and library-refused).",
            "owner_reserved": false,
            "recommendation": "Insert after L338-339 and before L350. Not taken: an explicit inMemberInitializer test."
          },
          {
            "id": "I-13",
            "design_ref": "design-3a 3.3/3.5 VisitIdentifier L355, L374-377, L395-396, L404-407, L415-429, L431, L434; code-map 4.1/4.5",
            "at_783e5759": "as cited",
            "at_r1": "-5: L350, L369-372, L390-391, L399-402, L410-424, L426, L429",
            "status": "moved",
            "consequence": "None; these are the base paths M2/M4 keep.",
            "owner_reserved": false,
            "recommendation": "Re-anchor."
          },
          {
            "id": "I-14",
            "design_ref": "design-3a 3.3 Eval code's top level (BridgeGoal.Eval, FastCompiler L132)",
            "at_783e5759": "BridgeRequestFor L118-146, Goal Eval at L132",
            "at_r1": "deleted by commit 1; EvalRequestFor at FastCompiler L192-201 with 114a defaults (L181, L199); ParseGoal.Eval at L203; Parse.cs L41 to BridgeGoal.Eval; DW L1114 Inherited unchanged",
            "status": "gone",
            "consequence": "M2/M4: R-3a-3's eval-top-level clause and 3a-50 stand.",
            "owner_reserved": false,
            "recommendation": "Re-anchor to FastCompiler L203 and Parse.cs L41."
          },
          {
            "id": "I-15",
            "design_ref": "design-3a 3.3 callers",
            "at_783e5759": "VisitAssignmentExpression L195-197, L368-436, L708-712; VCE L458",
            "at_r1": "unchanged; VCE L458",
            "status": "holds",
            "consequence": "M2's caller list stands.",
            "owner_reserved": false,
            "recommendation": "None."
          },
          {
            "id": "I-16",
            "design_ref": "design-3a 3.3 last paragraph; 3.7; code-map 4.3",
            "at_783e5759": "CreateFunction L400-403",
            "at_r1": "L404-407, base detectors",
            "status": "moved",
            "consequence": "FF3's materialisation is kept as designed.",
            "owner_reserved": false,
            "recommendation": "Re-anchor."
          },
          {
            "id": "I-17",
            "design_ref": "design-3a 3.3/3.5/3.6 E/JSContext anchors; code-map 4.2-5.3",
            "at_783e5759": "L189-768 and L1112-1938 as cited (ResolveIdentifier L1591-1631, Register L1112-1137, SetDirectEvalVarBinding L1242-1260, GetOrCreateDirectEvalLocalBinding L1288-1330, L1325-1327, L1639, callers)",
            "at_r1": "L189-768 hold; from L1112 on +34, byte-equal (commit 1's hunks only at old L980-1007, L2706-2733)",
            "status": "moved",
            "consequence": "M2/M4/M5: no frame, registration or with-lookup line changed; 77a's engine path is the same.",
            "owner_reserved": false,
            "recommendation": "Re-anchor."
          },
          {
            "id": "I-18",
            "design_ref": "design-3a 3.4 M3; code-map 4.4",
            "at_783e5759": "VCE L148-151; Execute requiresActivation L180; IsRestrictedDeclaration in Validate",
            "at_r1": "VCE L154-157 byte-equal; disallowArgumentsDeclaration L122 (false for arrows); DES L194, L198, L215; IsRestrictedDeclaration deleted (K13, 115a)",
            "status": "moved",
            "consequence": "M3's sketch applies unchanged; 115a's accepted lexical arguments forms are local to the eval code and do not meet rule (b) or M4 [inference].",
            "owner_reserved": false,
            "recommendation": "Re-anchor; name 115a in 3.4."
          },
          {
            "id": "I-20",
            "design_ref": "design-3a 3.5 item 3; 3.7 (K1); code-map 4.3",
            "at_783e5759": "FastCompiler L684-690, L769-774 with the static HasSimpleParameterList(rootFunction.Params)",
            "at_r1": "L697-703, L782-787; instance HasSimpleParameterList(fn) over the FF2 map (L698, L783)",
            "status": "changed",
            "consequence": "M4 item 3 now combines two model reads (holder test and the map); same base answer in text.",
            "owner_reserved": false,
            "recommendation": "Re-anchor and say both reads are the model's."
          },
          {
            "id": "I-21",
            "design_ref": "design-3a 3.5 item 4 (53b); code-map 4.3",
            "at_783e5759": "FastCompiler L790-799; static ParameterNamesContain walk at L792",
            "at_r1": "L803-812; ParameterNamesContain over FunctionParameterFacts.ParameterNames (ModelFacts L280-290)",
            "status": "changed",
            "consequence": "M4 item 4: 53b's alias test replaces a model-fed test, not a parameter walk.",
            "owner_reserved": false,
            "recommendation": "Keep 53b's test; state the replaced test already read FunctionFacts.ParameterNames."
          },
          {
            "id": "I-22",
            "design_ref": "design-3a 3.5 item 1; 3.7; code-map 4.1/4.3",
            "at_783e5759": "MaterializeArgumentsBinding L483-527 (static HasSimpleParameterList at L494); VisitBlock L84",
            "at_r1": "L478-522 (map read at L489); VisitBlock L84 map read",
            "status": "changed",
            "consequence": "M4: the cell-in-body-scope rule stands (own root arguments still returned first).",
            "owner_reserved": false,
            "recommendation": "Re-anchor."
          },
          {
            "id": "I-23",
            "design_ref": "design-3a 3.5 items 1-3; code-map 4.3",
            "at_783e5759": "GetAnnexBOuterBinding L868-896; CreateFunction L340-380, L418-424, L389-391, L111-119; VisitBlock L31-49; BridgeScopes L27-33, L205-206",
            "at_r1": "L881-909; L344-384, L422-428, L393-395, L111-119; L31-49; unchanged",
            "status": "moved",
            "consequence": "M4's ordering (cell registered after bodyInits, after the L428 loop) stands.",
            "owner_reserved": false,
            "recommendation": "Re-anchor."
          },
          {
            "id": "I-24",
            "design_ref": "design-3a 3.6 M5; code-map 5.1-5.4",
            "at_783e5759": "CreateFunction L469-480 frame-pop TryFinally; X/, CallFrames, JSFunction, BExpression",
            "at_r1": "L473-484 byte-equal; others unchanged",
            "status": "moved",
            "consequence": "M5's TryCatchFinally sketch applies as written.",
            "owner_reserved": false,
            "recommendation": "Re-anchor."
          },
          {
            "id": "I-25",
            "design_ref": "design-3a 3.7",
            "at_783e5759": "with lowering, TryGetStaticIdentifierVariable L263-288, MaterializeArgumentsBinding, CreateFunction L400-403, VCE L640-647, engine",
            "at_r1": "hold / moved; MaterializeArgumentsBinding and the K1 special case model-read via the FF2 map",
            "status": "moved",
            "consequence": "Nothing 3a keeps was removed.",
            "owner_reserved": false,
            "recommendation": "Re-anchor."
          },
          {
            "id": "I-26",
            "design_ref": "code-map 3.1; design-3a 3.1 (Frontend project reference)",
            "at_783e5759": "Parse.cs and ModelFacts.cs absent; csproj L11-12 LinqExpressions and Engine only",
            "at_r1": "Parse.cs, ModelFacts.cs, EvalContextEncoding.cs exist; ParseProgram returns the bridged program and the model; csproj Frontend reference L15-21; model dropped (L202-207)",
            "status": "changed",
            "consequence": "As drafted, except that the shared tree is not returned (I-03).",
            "owner_reserved": false,
            "recommendation": "Re-anchor."
          },
          {
            "id": "I-27",
            "design_ref": "code-map 4.4 DirectEvalSupport and the reflected overload; design-3a 3.6 tailCall",
            "at_783e5759": "VCE L16-18 26-parameter overload; Execute L113-257; Validate; CompileDirectEvalCodeAt L227-228; JSTailCall.Resolve L229",
            "at_r1": "VCE L17-19 28 parameters (callerScopes, inheritedContext before tailCall); Execute overloads L105/L115/L127; ParseEvalCode L629-650; L199-201, L204, L208, L212-214, L246-247 (adds records and context), L248, L249-270; L101-102 hold",
            "status": "changed",
            "consequence": "M3/M5: the activation, frame and tail-call behaviour is unchanged.",
            "owner_reserved": false,
            "recommendation": "Re-anchor."
          },
          {
            "id": "I-28",
            "design_ref": "code-map 4.4 VCE direct-eval branch L91-205",
            "at_783e5759": "CaptureDirectEvalPrivateNames; 26 call arguments",
            "at_r1": "L92-210; private names from DirectEvalEntryFor (L116-121); call passes callerScopes and InheritedContext (L211); overlay captures unchanged",
            "status": "changed",
            "consequence": "M2/M3: none.",
            "owner_reserved": false,
            "recommendation": "Re-anchor."
          },
          {
            "id": "I-31",
            "design_ref": "code-map 5.1 program frame",
            "at_783e5759": "FastCompiler L312-313, L382",
            "at_r1": "L319-320, L389",
            "status": "moved",
            "consequence": "Outside M5's predicate.",
            "owner_reserved": false,
            "recommendation": "Re-anchor."
          },
          {
            "id": "I-32",
            "design_ref": "commit 2 deletions vs design-3a 3.1-3.7 and code-map",
            "at_783e5759": "SyntaxValidation.cs, FastCompiler.EarlyErrors.cs, DirectEvalSupport.Validate and checks, ValidateFunctionEarlyErrors call (CreateFunction L251), CollectParameterNames (L265), the Visit* throws, static FF2 helpers",
            "at_r1": "gone (ParseEvalCode; FF2 map)",
            "status": "gone",
            "consequence": "No 3a anchor rests on them except VisitIdentifier L343-344 (I-12).",
            "owner_reserved": false,
            "recommendation": "None."
          },
          {
            "id": "I-33",
            "design_ref": "carried (xlii) S-3 and (xliii)(1) CompileEvalRequestFor",
            "at_783e5759": "n/a",
            "at_r1": "FastCompiler L149 parserOptions with ParserOptions L123-129; DirectEvalSupport L606-611 EvalOptions; Parse.cs L73-87 CompileEvalRequestFor (no reader); VCE L764-777 CaptureDirectEvalPrivateNames (kept by commit 1 for commit 3)",
            "status": "new",
            "consequence": "No behaviour; M1-M5 unaffected.",
            "owner_reserved": false,
            "recommendation": "3a's design names all four and deletes those in files 3a declares (FastCompiler.cs, Parse.cs under I-03, VCE); EvalOptions goes to a later cleanup. Not taken: 3a takes none, or 3a declares DirectEvalSupport.cs for one line."
          },
          {
            "id": "I-34",
            "design_ref": "design-3a 3.3 and 3.5 item 2 (eval code's top level, R-3a-3); 114a defaults",
            "at_783e5759": "BridgeGoal.Eval for every compile under the eval flag; no model built",
            "at_r1": "FastCompiler L181, L192-204: every compile while eval code runs (evalScript, Function constructors) is parsed with ParseGoal.Eval and 114a's empty defaults; caller records do not enter Resolve (DW L1101-1113)",
            "status": "new",
            "consequence": "M2/M4: a holder at a RUN program's top level takes R-3a-3's path (Inherited fallback, no outer). 114a's defaults change no Dynamic answer. No gated input reaches it.",
            "owner_reserved": false,
            "recommendation": "Extend R-3a-3's text to RUN programs by name, no prediction. Not taken: giving RUN compiles their own goal in 3a (I-35)."
          },
          {
            "id": "I-35",
            "design_ref": "carried 114a M4 (module body as a RUN compile)",
            "at_783e5759": "ValidateProgram's inheritStrictMode: isModuleCompilation refused with, legacy octal, delete x and duplicate top-level declarations",
            "at_r1": "FastCompiler L202-204 parses a module body compiled while eval runs with ParseGoal.Eval (sloppy unless the caller is strict)",
            "status": "new",
            "consequence": "Not 3a's rows (RS2, FF5 arrow, AB1 arguments alias, K14); 3a's mechanisms do not read the goal beyond I-14/I-34. Reach: usage-from-eval.js only, no gated input.",
            "owner_reserved": true,
            "recommendation": "Draft for the owner from Q-155-74. Recommended: 3a's design records M4 and SI-4 by name with their reach and assigns them to the 3x commit whose rows read the compile's goal; no goal change in 3a. Not taken: 3a takes the module-goal fix at FastCompiler L202-204."
          },
          {
            "id": "I-36",
            "design_ref": "carried (xliv) SI-4, the code cache's goal mix",
            "at_783e5759": "JSCode.cs L49-58 keys by options, location and text",
            "at_r1": "Broiler.JavaScript.Runtime/JSCode.cs unchanged",
            "status": "holds",
            "consequence": "M2/M4 [inference]: 3a adds no goal-dependent compile-time binding (R-3a-3: no outer in either goal), so it does not widen the mix.",
            "owner_reserved": false,
            "recommendation": "List beside M4 in 3a's residuals as a recorded reading, not taken by 3a. Not taken: a cache-key change (outside the compiler folder)."
          },
          {
            "id": "I-37",
            "design_ref": "carried (xlii) S-4 and (xliv) SI-3 stale text",
            "at_783e5759": "n/a",
            "at_r1": "inside the compiler folder: ForLoopPreparation.cs:17, FastCompiler.cs L174-180 (114a comment), DirectEvalSupport.cs L159-162 ('the same list'). Outside: AstVariableDeclaration.cs:20, AstMapVisitor.cs:24, BridgeTokens.cs:29, PortableCompiler.cs:18, Issue695Tests.cs:33",
            "status": "holds",
            "consequence": "None on M1-M5 (text only).",
            "owner_reserved": true,
            "recommendation": "Session part: 3a rewords FastCompiler.cs L174-180 (declared file, note-2 4 wording); ForLoopPreparation.cs:17 and DirectEvalSupport.cs L159-162 go to a compiler-folder cleanup. Owner part: the five paths outside the compiler folder stay out of 3a (74a, 77a); draft whether a later comment-only cleanup may touch them."
          },
          {
            "id": "I-38",
            "design_ref": "design-3a 3.3 'At program scope no compile-time scope declares arguments'; 3.5 item 2 (R-3a-3)",
            "at_783e5759": "VisitIdentifier: a Script's non-arrow top-level arguments falls through to MaterializeArgumentsBinding on the program root",
            "at_r1": "VisitIdentifier L426, unchanged",
            "status": "new",
            "consequence": "M2/M4: when program code reads arguments before the holder or arrow is compiled, a compile-time binding exists (found via L390-391). R-3a-3's shape depends on source order.",
            "owner_reserved": false,
            "recommendation": "Re-trace 3.3's program-scope paragraph and 3.5 item 2 on paper with this site and state both orders. Not taken: leaving the text."
          },
          {
            "id": "I-39",
            "design_ref": "design-3a 3.3/3.5 premises behind snippets 3a-10, 3a-21, 3a-38, 3a-41, 3a-44, 3a-48, 3a-49 (expected-rows.tsv commit-2 column; allow-prev-3a draft)",
            "at_783e5759": "inferred commit-2 answers: function|undefined, param|undefined, number, object|function, undefined|function, 2:2, 2:2",
            "at_r1": "observed at b1/c2r/d and equal to $REF/d: function|object, param|object, undefined, object|object, undefined|undefined, 1:1, 1:1 [run]; the other 44 of 51 match the inference",
            "status": "new",
            "consequence": "M2/M3/M4: the anchors hold, but the readings of what that code does fail for these shapes. 3a-38, 3a-41 and 3a-49 are likely unmoved at their observed values [inference]; 3a-48's rule-(b) premise falls; 3a-44 moves from a different previous answer.",
            "owner_reserved": true,
            "recommendation": "Draft for the owner from Q-155-74, on 110a's pattern. Recommended: record the seven as failed paper inferences; a dated design-3a amendment, hashed before any 3a check, re-derives their predictions and re-traces the disproved premises (with I-38); the allow file takes the observed c2r answers as previous answers. Not taken: keep the predictions and meet the mismatch at the development check or step d (101a's Q-155-7 path)."
          }
        ]
      },
      {
        "key": "commits-to-design",
        "items": [
          {
            "id": "CD-01",
            "design_ref": "design-3a 3.1 file list; 3.2 sketch MapResolutions(ProgramNode tree, SemanticModel model); 74a 'typed walk from ParseResult.Tree'",
            "at_783e5759": "C/FastCompiler.cs L192-198: SharedSyntaxBridge.Parse with the model off; Parse.cs absent",
            "at_r1": "C/Syntax/FastCompiler.Parse.cs L32-60: ParseProgram runs SyntaxParser.Parse inside SyntaxThread.OnParseThread (L49), builds the AstProgram from result.Tree there (L56) and returns only (program, result.Model) (L58); C/FastCompiler.cs L202-204 deconstructs (jScript, model). Hunks: b5e6096c FastCompiler.cs @@-192 and the new Parse.cs",
            "status": "changed",
            "consequence": "The constructor never holds the shared tree, so 3a's walk cannot be built from it. 3a must change ParseProgram, a compiler-folder file that design-3a 3.1 could not list because it did not exist at 783e5759. 3b's MapNameReferences sketch (rb2c/design-3b.md 3.1) rests on the same tree.",
            "owner_reserved": false,
            "recommendation": "A dated amendment adds C/Syntax/FastCompiler.Parse.cs to 3.1. ParseProgram gains an optional resolution step whose compact maps return as a third named tuple element. DirectEvalSupport.ParseEvalCode (L640) reads .Program by name and stays undeclared. Not taken: a second parse in the constructor (twice the parse cost against step c's timing test; two trees whose offsets must agree)."
          },
          {
            "id": "CD-02",
            "design_ref": "design-3a 3.2 'The walk' (a recursive switch over 83 node types) and Cost (H-6)",
            "at_783e5759": "no parse-thread hop in the compiler; the bridge parsed every compile",
            "at_r1": "P/SharedSyntax/SyntaxThread.cs L33-36: the parse and BridgeTreeBuilder run on a stack of at least ParseLimits.StackBytes; the constructor may run on a smaller compile stack (L17-19). Hunk: b5e6096c new SyntaxThread.cs and Parse.cs L49",
            "status": "new",
            "consequence": "A recursive walk outside the parse-thread lambda could overflow on a tree the library accepted on its larger stack.",
            "owner_reserved": false,
            "recommendation": "Run SharedTreeWalk inside the OnParseThread lambda, for the compile's parse only, and return only the compact maps, so no Scope, Resolution or SyntaxNode leaves Parse.cs (H-4). Not taken: an iterative walk with an explicit stack in the constructor (no stack dependency, but the tree must leave the lambda)."
          },
          {
            "id": "CD-03",
            "design_ref": "design-3a 3.2 'Key' (one SourceText frame); code-map H-5; risk 1",
            "at_783e5759": "P/Bridge/SharedSyntaxBridge.cs L167 SourceText(code.Value, \"\", code.Offset)",
            "at_r1": "P/SharedSyntax/SyntaxRequests.cs L63, shared by the bridge and ParseProgram (Parse.cs L35). Commit 1's direct-eval map keys by Identifier offset (ModelFacts L139-148) and looks up by AstIdentifier.Start.Span.Offset (L219-226); commit 2's per-function map keys by node offset (L268) and looks up by AstFunctionExpression.Start.Span.Offset (L297); both throw on a collision or a miss",
            "status": "moved",
            "consequence": "The premise holds, and both maps were live through the gated steps of commits 1, 1a and 2. H-5 is shown for every function form in the gated inputs [inference]. The identifier key is shown for eval callees only.",
            "owner_reserved": false,
            "recommendation": "Amend the anchor and cite the two maps as run precedent. Keep risk 1's check that no Dynamic reference reaches the lowering under an unmapped offset. Not taken: a new probe for the key."
          },
          {
            "id": "CD-04",
            "design_ref": "design-3a 3.1 FastCompiler.cs row: the reference map built 'beside commits 1-2's maps, before the model is dropped'",
            "at_783e5759": "FastCompiler.cs L198 parse, L202 for-loop pass, L206-207 SyntaxValidation.ValidateProgram",
            "at_r1": "FastCompiler.cs L205 directEvalCalls = MapDirectEvalCalls, L207 functionFactsByOffset = MapFunctionFacts, L211 ForLoopPreparation.Prepare; the ValidateProgram call is deleted (5999dca4 @@-164)",
            "status": "holds",
            "consequence": "The insertion point exists as the design assumed.",
            "owner_reserved": false,
            "recommendation": "Build 3a's maps at L205-207, before the for-loop pass at L211, which synthesises identifiers on real tokens (H-1). Not taken: after the pass."
          },
          {
            "id": "CD-05",
            "design_ref": "design-3a 3.2 'Holder facts' (commit 2's map carries DirectEvalInParameters, DirectEvalInBody, DirectEvalOrWithWithin, CreatesArguments); 3.1 ModelFacts row",
            "at_783e5759": "no per-function map (design-2 2.3 drafted it with FunctionFacts values)",
            "at_r1": "ModelFacts.cs L233-244 internal sealed class FunctionParameterFacts(bool hasSimpleParameterList, string[] parameterNames) (S-1(a)); MapFunctionFacts L254-274 (FunctionNode and StaticBlock only; collision throws); FunctionFactsOf L295-302; field FastCompiler.cs L91-96; built at L207",
            "status": "changed",
            "consequence": "3a's fields must be copied into an immutable compiler-side object when MapFunctionFacts builds it. CreatesArguments needs 59b's alias walk before MapFunctionFacts runs. The type's name no longer says what it holds. EnvironmentOf accepts StaticBlock.",
            "owner_reserved": false,
            "recommendation": "Keep one map: extend the class (rename it, or document that it also holds the FF5/RS2 facts) and pass the holder set from the walk into MapFunctionFacts. Not taken: a second map keyed the same way (two maps to keep in agreement, a second miss path)."
          },
          {
            "id": "CD-06",
            "design_ref": "design-3a 3.2 'Strict code first' (the map 'is not read for class code, module code or a strict function'); risk 1 (section 11)",
            "at_783e5759": "CreateFunction L265 CollectParameterNames (the compiler's own walk)",
            "at_r1": "CreateFunction L265-269: ParameterNamesOf, and so FunctionFactsOf, is read for every compiled function, strict and class code included (5999dca4 @@-261); the map holds StaticBlock",
            "status": "changed",
            "consequence": "The stated reason no longer holds. The map's key coverage for every CreateFunction caller has commit 2's run evidence. The strict tests are still needed because M2-M5 are sloppy-only.",
            "owner_reserved": false,
            "recommendation": "Keep the strict-first tests and restate their reason as semantic. Read risk 1's map-coverage part as discharged at commit 2's inputs. Not taken: dropping the tests."
          },
          {
            "id": "CD-07",
            "design_ref": "design-3a 3.3 M2 boundary sketch (CreateFunction L327-338) and TryResolveEvalShadow (VisitIdentifier L22-131); callers",
            "at_783e5759": "CreateFunction L327-338 boundary; L400-403 eager arguments; VisitIdentifier L434 caller",
            "at_r1": "CreateFunction L331-342 (the detector test at L338), L403-408 eager arguments; VisitIdentifier L22-131 and detectors L137-245 unchanged; caller L429; VisitAssignmentExpression and FastFunctionScope byte-equal; VisitCallExpression L458 unchanged",
            "status": "moved",
            "consequence": "3.3's sketch applies at the new lines, and its mechanism is unchanged.",
            "owner_reserved": false,
            "recommendation": "Amend the anchors only."
          },
          {
            "id": "CD-08",
            "design_ref": "design-3a 3.3 'arguments' route, anchored 'after the class-field check (L343-344) and before TryGetBlockScopedArguments (L355)'; 3.5 item 5; MS-5 eval-code top level (FastCompiler.cs L132)",
            "at_783e5759": "VisitIdentifier L336-432 arguments branch with the field-initialiser throw at L343-344; L355, L374-377, L386-408, L404-407, L415-429, L431; MaterializeArgumentsBinding L483-527",
            "at_r1": "VisitIdentifier L336-427; the check is deleted (5999dca4 @@-335; comment at L338-339); TryGetBlockScopedArguments L350; direct-eval L369-372; module L376-379; arrow L381-403 (program runtime L399-402); with L410-424; default L426; MaterializeArgumentsBinding L478-522 (model HasSimpleParameterList L487-489); Eval goal at FastCompiler.cs L202-203 with Parse.cs L38-43",
            "status": "changed",
            "consequence": "The route goes after L339 and before L350. arguments in a class field initialiser is now the library's refusal at the parse, so the route needs no field-initialiser case.",
            "owner_reserved": false,
            "recommendation": "Amend the anchors and record the deleted check."
          },
          {
            "id": "CD-09",
            "design_ref": "design-3a 3.4 M3 rule (b) sketch (VisitCallExpression L148-151)",
            "at_783e5759": "VisitCallExpression L148 useActivationBinding, L703-710 CaptureEvalVarEnvNames",
            "at_r1": "VisitCallExpression L154 (same text), activationOwner L155, disallowArgumentsDeclaration L122, DirectEvalEntryFor L119-121, CaptureEvalVarEnvNames L703; parameterInitializerDepth at CreateFunction L18 and L361-368",
            "status": "moved",
            "consequence": "The sketch applies verbatim at the new line.",
            "owner_reserved": false,
            "recommendation": "Amend the anchors only."
          },
          {
            "id": "CD-10",
            "design_ref": "design-3a 3.4 last paragraph: 'disallowArgumentsDeclaration stays false for arrows (an arrow's eval may declare arguments)'; K13",
            "at_783e5759": "DirectEvalSupport Validate L704-770: IsRestrictedDeclaration(..., disallowArgumentsDeclaration && inParameterInitializer) at L746; ContainsDirectEvalVarConflict",
            "at_r1": "Deleted by 5999dca4. ParseEvalCode L629-648 takes neither the flag nor parameterBindings; refusal is the library's EA0007 over DirectEvalEntry.CallerScopes, and 115a's lexical forms are accepted. The flag is read only at Execute L194 and L215-217 (copy-back), L198 and L213-214 (activation), and VisitCallExpression L155",
            "status": "changed",
            "consequence": "What an arrow's eval may declare is no longer this flag's. Rule (b) changes activation only, not the request records, so no early-error answer moves through rule (b) [inference].",
            "owner_reserved": false,
            "recommendation": "Amend 3.4's reason to the library's records route. Not taken: leaving the stale reason in place."
          },
          {
            "id": "CD-11",
            "design_ref": "Direct-eval request records; code-map 4.4 (Execute L113-257, PushDirectEvalScope L181-183, activation L194-196, compile L227-228, JSTailCall.Resolve L229)",
            "at_783e5759": "no caller's records; Execute with tailCall last (DirectEvalSupport L101-113)",
            "at_r1": "DirectEvalEntry ModelFacts L18-26 and L68-136; Execute overloads DirectEvalSupport L105-127; PushDirectEvalScope L199-201; activation L198 and L213-214; CompileDirectEvalCodeAt(depth, strict, callerScopes, inheritedContext) L246 (E/JSContext L1012-1043); JSTailCall.Resolve L248; reflected overload VisitCallExpression L16-19, call L211",
            "status": "moved",
            "consequence": "3a reads none of the records and adds no field. Every direct eval goes through DirectEvalEntryFor, whose miss throws.",
            "owner_reserved": false,
            "recommendation": "Amend the anchors and state that 3a leaves the records unchanged."
          },
          {
            "id": "CD-12",
            "design_ref": "design-3a 3.5 items 3-4 (K14 sites FastCompiler.cs L684-690, L769-774, L790-799; GetAnnexBOuterBinding L868-896; 53b's alias test replacing L790)",
            "at_783e5759": "FastCompiler.cs L651-726, L684-690, L763-836, L769-774, L790-799 (ParameterNamesContain over the compiler's own parameter walk), L868-896",
            "at_r1": "FastCompiler.cs L664-739, L697-703 and L782-787 now read the model's HasSimpleParameterList (5999dca4 @@-665/-750); copy-out L803-812 with ParameterNamesContain L805 reading FF2's model list (ModelFacts L280-290, its only reader); SetDirectEvalVarBinding/DeclareGlobalAnnexBFunction L842/L846; IsAnnexBHoistingBlocked L862-879; GetAnnexBOuterBinding L881-909",
            "status": "changed",
            "consequence": "3.5 item 4's 'as the base's ParameterNamesContain did' now names a model read. If 53b's alias test replaces L803-805, ParameterNamesContain is left with no reader.",
            "owner_reserved": false,
            "recommendation": "Amend the anchors. 3a deletes ParameterNamesContain if its only reader goes (a declared file; no behaviour change). Not taken: keeping it unread, which adds to S-3's kind."
          },
          {
            "id": "CD-13",
            "design_ref": "design-3a 3.6 M5 frame-held tail call (CreateFunction L469-480); 77a 'one CMP file'; 103a",
            "at_783e5759": "CreateFunction L469-480 frame-pop try; L321-323 frame push; engine path E/CallFrames.cs, X/Generator ILCodeGenerator.*, B/Function/JSFunction.cs L1038-1055",
            "at_r1": "CreateFunction L473-484 (same text; generator and async without the try at L478-479; TryFinally at L482-484); frame push L325-327; engine, ExpressionCompiler, BuiltIns, Runtime and LinqExpressions unchanged",
            "status": "holds",
            "consequence": "M5's mechanism and its single-file scope stand as designed.",
            "owner_reserved": false,
            "recommendation": "Amend the anchors only."
          },
          {
            "id": "CD-14",
            "design_ref": "design-3a 3.3, 3.5 and 3.6 engine anchors in E/JSContext.cs; code-map 4.2-5.3; residuals 'program-scope walk' (3a-25, 3a-27)",
            "at_783e5759": "E/JSContext.cs L699-743, L723-729 (unchanged region); L1112-1137, L1242-1260, L1288-1330, L1325-1327, L1598-1631, L1633-1636, L1639",
            "at_r1": "L699-743 and L723-729 unchanged; the rest +34 (b5e6096c L981-1044): L1146-1171, L1276-1294, L1322-1364, L1359-1361, L1632-1665, L1667-1670, L1673. The indirect eval compiles through EvaluateIndirectEvalCode (JSGlobal.cs L147-149; JSContext ~L2749-2792)",
            "status": "moved",
            "consequence": "Only line numbers moved. The indirect eval's run path is the base's, so the program-scope walk residuals keep their mechanism [inference].",
            "owner_reserved": false,
            "recommendation": "Amend the anchors only."
          },
          {
            "id": "CD-15",
            "design_ref": "design-3a 3.5 item 1 and 3 (VisitBlock L28-49, L69-90); FastFunctionScope CreateEvalShadow L1037-1066; VisitAssignmentExpression paths; BridgeScopes.cs L27-33, L205; Frontend anchors",
            "at_783e5759": "as cited",
            "at_r1": "VisitBlock L28-49 unchanged; L84 reads the model's HasSimpleParameterList (5999dca4 @@-81); FastFunctionScope.cs (f6b75a8c) and VisitAssignmentExpression.cs (f0495154) byte-equal to base; BridgeScopes.cs and the Frontend unchanged",
            "status": "holds",
            "consequence": "None. 74a's premise and every F/ anchor hold.",
            "owner_reserved": false,
            "recommendation": "None."
          },
          {
            "id": "CR-01",
            "design_ref": "114a's M4 (residual for commit 3's design, which takes the parse goal); amendment 3.3",
            "at_783e5759": "FastCompiler.cs L206-207 SyntaxValidation.ValidateProgram(..., inheritStrictMode: isModuleCompilation || forcedStrict, ...) (153e42e8 L189-190) with ValidateModuleDeclaredNames (SyntaxValidation.cs L45-46, L122-160)",
            "at_r1": "FastCompiler.cs L192-204: ParseGoal.Eval is chosen whenever isDirectEvalCompilation && context != null, ahead of options.IsModule, with strict = DirectEvalCodeIsStrict; L214-216 keep the lowering strict. Reach: dynamic-import/usage-from-eval.js only; no gated input",
            "status": "new",
            "consequence": "The path is inside 3a (FastCompiler.cs), but 3a takes no parse goal, so the item is outside 3a's scope (74a, 77a, 103a) and belongs to 3b or later. RB-2c's design-3b names no parse goal either.",
            "owner_reserved": false,
            "recommendation": "3a's dated amendment records M4 by name, with these anchors, as carried and not taken by 3a, for the 3x commit that takes the parse goal. Not taken: fixing it in 3a (a parse-outcome change outside 3a's rows that would need unpredicted allow rows). Leaving M4 out of every commit-3 design, or fixing it outside the compiler folder, would be the owner's (114a)."
          },
          {
            "id": "CR-02",
            "design_ref": "(xlii) S-3: dead code whose only reader was deleted, for commit 3's design",
            "at_783e5759": "FastCompiler.cs L110-116 ParserOptions; L166 var parserOptions = ParserOptions(options), read by ValidateProgram at L206",
            "at_r1": "FastCompiler.cs L116-117 (ScriptWithTopLevelAwait, ModuleWithoutTopLevelAwait), L119-129 ParserOptions, L149 parserOptions, unread since 5999dca4",
            "status": "new",
            "consequence": "The path is inside 3a (FastCompiler.cs is declared). The scope is outside: it is no row of 3a's.",
            "owner_reserved": false,
            "recommendation": "3a deletes them as a no-behaviour deletion in a declared file; its compile check reads the warnings. Not taken: a separate later cleanup commit, which keeps 3a's diff to its rows."
          },
          {
            "id": "CR-03",
            "design_ref": "(xliii)(1) and S-3: CompileEvalRequestFor left without a reader",
            "at_783e5759": "absent (Parse.cs is commit 1's)",
            "at_r1": "C/Syntax/FastCompiler.Parse.cs L73-87; its body inlined at FastCompiler.cs L192-201 with 114a's ?? defaults",
            "status": "new",
            "consequence": "It is inside 3a's paths only if CD-01 declares Parse.cs. The scope is outside: no row.",
            "owner_reserved": false,
            "recommendation": "3a deletes it if Parse.cs is declared for CD-01. Not taken: a later cleanup, which is the only choice if Parse.cs stays undeclared."
          },
          {
            "id": "CR-04",
            "design_ref": "(xlii) S-3: DirectEvalSupport EvalOptions",
            "at_783e5759": "DirectEvalSupport.cs L689, read by Validate at L708",
            "at_r1": "DirectEvalSupport.cs L604-611 (its comment says 'left for commit 3')",
            "status": "new",
            "consequence": "Outside 3a's paths (DirectEvalSupport.cs is not declared) and outside its scope. RB-2c's design-3b declares DirectEvalSupport.cs, so 3b or a later cleanup can take it.",
            "owner_reserved": false,
            "recommendation": "Record it in 3a's carried list for 3b or a later cleanup. Not taken: declaring DirectEvalSupport.cs in 3a for one dead line."
          },
          {
            "id": "CR-05",
            "design_ref": "(xlii) S-4: a stale SyntaxValidation mention inside the compiler folder",
            "at_783e5759": "C/ForLoopPreparation.cs L17 (accurate then)",
            "at_r1": "C/ForLoopPreparation.cs L17 <see cref=\"SyntaxValidation\"/> (the type deleted by 5999dca4)",
            "status": "new",
            "consequence": "Outside 3a's paths and scope. It goes to a later cleanup or a 3x commit that declares the file.",
            "owner_reserved": false,
            "recommendation": "Leave it out of 3a. Not taken: declaring ForLoopPreparation.cs in 3a for a comment."
          },
          {
            "id": "CR-06",
            "design_ref": "(xlii) S-4: stale SyntaxValidation mentions outside the compiler folder",
            "at_783e5759": "accurate then",
            "at_r1": "Broiler.JavaScript.Ast/AstVariableDeclaration.cs L20; Broiler.JavaScript.Ast/AstMapVisitor.cs L24; P/Bridge/BridgeTokens.cs L29; Broiler.JavaScript.Portable.Compiler/PortableCompiler.cs L18; Broiler.JavaScript.Integration.Tests/Issue695Tests.cs L33 (CHANGELOG.md L1137 is historical)",
            "status": "new",
            "consequence": "Outside 3a's paths and outside the compiler folder. 77a: no change outside the compiler folder now.",
            "owner_reserved": true,
            "recommendation": "None in 3a. Hold them for a later cleanup the owner allows. Not taken: comment-only edits in 3a."
          },
          {
            "id": "CR-07",
            "design_ref": "none in design-3a (found in commit 1's hunk VisitCallExpression @@-748)",
            "at_783e5759": "VisitCallExpression L751 CaptureDirectEvalPrivateNames, read by the direct-eval call",
            "at_r1": "VisitCallExpression L764-777, unread since b5e6096c ('kept ... so that commit 1 deletes nothing commit 3 owns'); the only reader of scope.Top.DirectEvalPrivateNames, which is threaded through FastFunctionScope L427, L567, L646, CreateFunction L120 and CreateClass L393",
            "status": "new",
            "consequence": "Partly inside 3a's paths (CreateClass.cs is not declared). Outside 3a's scope: row PN1's compiler side.",
            "owner_reserved": false,
            "recommendation": "Record it in 3a's carried list for the 3x commit that takes PN1's compiler side, or for S-3's cleanup; 3a leaves it. Not taken: deleting the chain in 3a (it would declare CreateClass.cs for a row 3a does not carry)."
          },
          {
            "id": "CR-08",
            "design_ref": "(xliv) SI-3: 114a's comment and message wording; DirectEvalSupport L159-162 'the same list'",
            "at_783e5759": "(b) DirectEvalSupport text first written by commit 1 (153e42e8 L159-161); (a) absent",
            "at_r1": "(a) FastCompiler.cs L174-180 (114a's comment: 'a var a caller's record binds (EA0007)', 'every compile that code starts as it runs'); (b) DirectEvalSupport.cs L159-162; (c) commit 2's message paragraph 3 (a made commit)",
            "status": "new",
            "consequence": "(a) is inside 3a's paths and is text only; (b) is outside 3a's paths (RB-2c's design-3b declares DirectEvalSupport.cs); (c) cannot change. None is in 3a's scope.",
            "owner_reserved": false,
            "recommendation": "3a rewords (a) in note-2 section 4's words (comment only, a declared file). (b) goes to 3b or a later cleanup. (c) is recorded only. Not taken: leaving (a) for a later cleanup too."
          },
          {
            "id": "CR-09",
            "design_ref": "(xliv) SI-4 and (xliii)(2): the code cache's goal mix, a recorded reading carried beside M4",
            "at_783e5759": "RT/JSCode.cs Key (no goal), unchanged",
            "at_r1": "RT/JSCode.cs L49-58 (Key = options, location, args, code); FastCompiler.cs L202-204 (Eval goal for RUN compiles); a host context.Eval uses the context cache (E/JSContext CompileForEvaluate ~L2785-2792). No gated input reaches it",
            "status": "new",
            "consequence": "Outside 3a's paths (outside the compiler folder) and outside its scope. It goes with M4 to 3b or later.",
            "owner_reserved": false,
            "recommendation": "3a's carried list names it beside CR-01 as a reading. Not taken: a 3a change. A fix at RT/JSCode.cs would be owner-reserved (outside the compiler folder)."
          },
          {
            "id": "CR-10",
            "design_ref": "none in design-3a (commit 2's hunk FastCompiler.cs @@-421); design-3a 3.2 strict-first tests read isStrictFunction",
            "at_783e5759": "SyntaxValidation.IsUseStrictDirectiveLiteral",
            "at_r1": "FastCompiler.cs L455-459, with the comment 'commit 3 reads FunctionFacts.IsStrict in place of HasUseStrictDirective'; CreateFunction L250 isStrictFunction from HasUseStrictDirective",
            "status": "new",
            "consequence": "Inside 3a's paths, outside its scope (FF1 is not 3a's row). It belongs to the 3x commit that takes FF1.",
            "owner_reserved": false,
            "recommendation": "3a keeps HasUseStrictDirective and records the forward reference as FF1's. Not taken: 3a reading FunctionFacts.IsStrict for its own tests (it would mix in FF1)."
          }
        ],
        "summary": "I walked commits 1, 1a and 2 against design-3a. Nothing was built or run, and git was used read-only.\n\nR1 c1874347 equals commit 2 5999dca4 outside docs/. Between 783e5759 and R1 the Frontend, ExpressionCompiler, BuiltIns, Runtime and LinqExpressions are unchanged; in the engine only JSContext.cs moved (+34 lines above L1011). Commit 1a touches no path or mechanism of 3a's.\n\nThe result is 15 items reconciling design-3a with the code (CD-01 to CD-15) and 10 carried items (CR-01 to CR-10).\n\nFour findings need a dated amendment:\n- **CD-01: 3a's walk has no tree in hand.** ParseProgram, in C/Syntax/FastCompiler.Parse.cs (L32-60, commit 1), uses result.Tree inside the parse-thread lambda and returns only (AstProgram, SemanticModel). 3a has to declare Parse.cs, which 3.1 could not list because it did not exist at 783e5759.\n- **CD-02: where the walk runs.** The library parses on a stack of at least ParseLimits.StackBytes; the constructor may have less. The recommendation is to run the walk inside that lambda.\n- **CD-05: the per-function map's type.** Commit 2's map holds an immutable FunctionParameterFacts(bool, string[]) over FunctionNode and StaticBlock. 3a's holder facts, including CreatesArguments, must be copied in when the map is built.\n- **CD-06: the strict-first reason.** FunctionFactsOf is now read for every compiled function (CreateFunction L268), so 3.2's reason no longer holds. Risk 1's map-coverage part has commit 2's run evidence; the strict tests stay for semantic reasons.\n\nThree more need restating:\n- **CD-08:** the anchor for 3a's arguments route (the class-field check) was deleted by commit 2. The route now goes between L339 and L350.\n- **CD-10:** the disallowArgumentsDeclaration/K13 premise is gone. Eval code's declarations are now the library's EA0007 check over the caller's records.\n- **CD-12:** ParameterNamesContain now reads the model. It would lose its only reader if 3a applies 53b's alias test there.\n\nThe other CD items hold or only moved: eval-shadow, rule (b), the direct-eval records, the tail-call hold and the engine anchors. Section 2 of the file maps every design-3a and code-map-3a anchor from 783e5759 to R1.\n\nCarried items at R1:\n- **CR-01, M4:** FastCompiler.cs L192-204. The path is 3a's, but 3a takes no parse goal, so it is recorded and left to 3b or later.\n- **CR-02 to CR-04, S-3:** ParserOptions and parserOptions (FastCompiler.cs L116-129, L149) and CompileEvalRequestFor (Parse.cs L73-87) can be deleted in 3a if Parse.cs is declared. EvalOptions (DirectEvalSupport.cs L604-611) goes to 3b or a cleanup.\n- **CR-05 and CR-06, S-4:** ForLoopPreparation.cs L17 goes to a later cleanup. The five stale mentions outside the compiler folder are owner-reserved.\n- **CR-07 (new):** CaptureDirectEvalPrivateNames has been unread since commit 1 (row PN1, not 3a's).\n- **CR-08, SI-3:** 3a can reword FastCompiler.cs L174-180. DirectEvalSupport.cs L159-162 goes to 3b or a cleanup.\n- **CR-09, SI-4:** the goal mix at RT/JSCode.cs L49-58 is a recorded reading beside M4. A fix there would be owner-reserved.\n- **CR-10 (new):** FF1's forward reference at FastCompiler.cs L455-456.\n\nRB-2c's design-3b declares DirectEvalSupport.cs and names no parse goal. Its MapNameReferences sketch rests on the same tree, so CD-01 and CD-02 reach 3b too.\n\nThe only owner-reserved item is CR-06. Two more become the owner's only in a case not recommended: a fix at RT/JSCode.cs (CR-09), or a reading of 114a that leaves M4 out of every commit-3 design (CR-01).\n\nFile: /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb6a/commits-to-design.md (sha256 3918de87...)."
      }
    ],
    "pred": {
      "steps": [
        {
          "step": "a",
          "keys": "a|P|<id>|<variant> and a|K|<id>|<variant> (106963 each); answer outcome|type|message; judged against commit 2 by rows.",
          "design_prediction": "design-3a 7.1: no move against commit 2. 3a changes no parser and no early error; its new throws (walk gap, key collision, M2 consistency check, clause 1 outside clause 2, reason check) are predicted never to fire.",
          "against_commit2": "c2r/a/rows.tsv f3242ad8. Commit 2's two K moves, L141 a|K|J000072|sloppy and L3933 a|K|J001979|sloppy, are now accepted|-|-. Their inputs are async function f(a, a) {} and function* g(a, a) {}: no eval, no with, no arrow, no arguments. The offset map is empty and there is no collision. Both lay inside 7.1's sloppy-row trace. 3a is predicted to keep them accepted [inference]; a re-refusal would STOP against commit 2. Every other a|P and a|K row is predicted equal. Predicted: stop=0 note=1374 rows=213926 rc=0.",
          "rows": [],
          "open": "None owner-reserved. The prediction for the two duplicate-parameter rows is inference only."
        },
        {
          "step": "b",
          "keys": "b|dump|<id>|<variant> (106963); b|test|<project>|<test> (233, part D); b|unclassified|<entry>|<id>|<variant> from classify-prev and classify-prev-k (two-field answers, judged by prev_judge L973); b|partc (reference only); codes-* files (not compared).",
          "design_prediction": "design-3a 7.2: parser-sha256 unchanged, the pass column unchanged, every closure-sensitive suite passes.",
          "against_commit2": "Part C, ruling (xlv)'s case: at 3a, classify-ref-k lists the two 116a rows (refused -> accepted -). They are admitted 2135 and 2137, so they give reference NOTEs only. classify-prev-k (c2r accepted vs 3a accepted) is predicted empty, so no allow row is needed. The b|dump rows L1-L106963 are equal. The b|test rows are all ['Passed'] (e.g. Issue912ArgumentsShadowTests L107164-107172, Issue914 L107181-107185, DirectEvalClosureScopeTests L107061-107076, Issue828 L107161-107163, Issue921 L107186-107190). The codes-* files are derived, not judged; c2r's codes-ids has 9716 ids, without J000072 and J001979 sloppy, and is predicted equal at 3a. Partc counts 699/673 are equal. Predicted: stop=0 note=700 rows=107196 rc=0.",
          "rows": [],
          "open": "None. If 3a re-refused J000072 or J001979, classify-prev-k would STOP with no row."
        },
        {
          "step": "c",
          "keys": "c|<project>|<test> (7552), outcome multiset; timing test under 90a (3a in STEPC_90A_COMMITS); warnings check against $REF.",
          "design_prediction": "design-3a 7.3: no test moves; the timing test passes (one linear walk; the map holds Dynamic answers only).",
          "against_commit2": "c2r/c/rows.tsv 94df923a: all named tests are ['Passed'] (Issue912P3Char L6009-6016, Issue971Tests L6310-6341, Issue640 L2018-2029, Issue814 L4873-4882, Issue966 L6134-6172, CompilerTests L126-409, Issue828 L5024-5026, Issue859 L5843-5913, DirectEvalClosureScopeTests L458-473, timing L412 at 20.285 s). Commit 2's revised Duplicate_Params_Rejected_In_Async_Functions (L293) and _In_Generators (L294) keep their keys and pass; 3a does not reach them. The deleted compiler checks (SuperCall, class-field arguments, super-property, export guard) leave class-code outcomes equal to $REF. Predicted: stop=0 note=0 rows=7552 rc=0.",
          "rows": [],
          "open": "None."
        },
        {
          "step": "d",
          "keys": "d|vec|<id> (111377, verdict|rendered); d|probe|<id> (171); d|snippet|<name> (82, sha of the normalised output, dev-and-d); d|b1probe|<id> (86: not judged against prev, read against the manifest (99a) or $REF (105a); a DIFF stops, no row possible).",
          "design_prediction": "design-3a 7.4 and 8: V015-FF5 2 -> 1 and semantics/scopes/ff5/0004 divergence -> match are allowed by rows. The 29 snippet moves (28 of 3a's 51 plus s12-blockargs) are not admitted. Every B-1 probe MATCHes, with blockargs-arrow-non-simple-after reaching \"function|fn\".",
          "against_commit2": "Previous answers: V015 L218 = 2 and ff5/0004 L38178 = classified-divergence|value: f64:0x4000000000000000, both equal to $REF and admitted (2259, 2149). The new vec answer is match (divergence no longer holds)|value: f64:0x3FF0000000000000, in the same form as commit 2's ee0097 at L38389. Commit 2's 7 moves (T112-T117 messages; ee0097/0111/0147) become reference NOTEs that 3a carries unmoved. 101a APPLIES: the 29 designed snippet moves are not admitted, so each gives 2 STOPs (ref, prev) and 3a's first taking stops at step d, with Q-155-7 carrying the answers. For 27 of the 28 3a moves the draft's previous sha equals c2r; 3a-44 reads undefined|undefined (dd93e6f7), not the inferred undefined|function. Six designed-unmoved snippets (3a-10, -21, -38, -41, -48, -49) differ from the inference (c2r = $REF), so their 3a answer is undetermined [OWNER]. 3b's 27 snippets also run: 3b-10 (L318) observes 6:function:true:function:function, against design-3b's 3a column 5:number:...; c3b3-09 observes 2:2:1. Both are predicted unmoved at 3a. 105a: blockargs-arrow-non-simple-after (L1, probes-b1 L76) is read against its manifest from 3a and must MATCH; ff2-arrow-destructured (L36) is read against $REF and must stay undefined (not in design-3a). Predicted: stop=58 note=156 rows=111716 rc=10.",
          "rows": [
            "d\td|probe|V015-FF5\t2\t1\tdesign-3a.md 7.4 and 8 (FF5, V015 2 -> 1); previous b1/c2r/d/rows.tsv L218; admit-v13.tsv:2259",
            "d\td|vec|semantics/scopes/ff5/0004\tclassified-divergence|value: f64:0x4000000000000000\tmatch (divergence no longer holds)|value: f64:0x3FF0000000000000\tdesign-3a.md 7.4 and 8 (FF5, part E); previous b1/c2r/d/rows.tsv L38178; admit-v13.tsv:2149"
          ],
          "open": "O-1 [OWNER] (= design-to-code I-39): the seven failed snippet inferences are readings made after runs were seen. Five are EXPECT rows in snippets-3a/expected.tsv, so 3a's development check would stop (Q-155-39) if 3a leaves them at the base. Recommended: a dated design-3a amendment and a corrected dev expected file at a new path; step d unchanged under 101a. O-2 [OWNER]: correct design-3b's 3a column for 3b-10 in 3b's reconciliation. S-4: add a no-move prediction for ff2-arrow-destructured."
        },
        {
          "step": "e-eval-neg",
          "keys": "e|<path>|<variant> (694), status only; a message move with the status unchanged is an INFO line.",
          "design_prediction": "design-3a 7.5: 694 = 660/34/0, equal to the reference and commit 2. The 12 arrow-fn, 3 tail-position arrows and 120 non-arrow parameter-eval forms all assert answers 3a keeps.",
          "against_commit2": "c2r rows.tsv 5321421e is byte-equal to $REF (660 passed, 34 skipped). Commit 2 changed the refuser of the var-arguments parameter-initialiser evals (m3-115a: 192 files) from the compiler's deleted disallowArgumentsDeclaration to the library's EA0007; the statuses are unchanged. 3a's rule (b) and M2 act after that parse. 115a's lexical forms reach no step-e file. NOT TAKEN in 3a's first taking (101a stop at d). At the retake: stop=0 note=0 rows=694.",
          "rows": [],
          "open": "None."
        },
        {
          "step": "e-annexb-neg",
          "keys": "e|<path>|<variant> (2102), status only.",
          "design_prediction": "design-3a 7.5: 2102 = 1999/99/4, equal. block-decl-func-skip-arguments.js fails at the same first assertion (Static under 53b).",
          "against_commit2": "c2r rows.tsv b4c9c12e is byte-equal to $REF (1999 passed, 99 skipped, 4 failed). No commit 2 change reaches the file's shapes. Not taken in the first taking (101a). At the retake: stop=0 note=0 rows=2102.",
          "rows": [],
          "open": "None."
        },
        {
          "step": "e-class-neg",
          "keys": "e|<path>|<variant> (5924), status only.",
          "design_prediction": "design-3a 7.5: 5924 = 5144/747/33, equal; strict code, no SloppyDirectEval, no Annex B alias.",
          "against_commit2": "c2r rows.tsv da520194 is byte-equal to $REF (5144 passed, 747 skipped, 33 failed). Commit 2's deleted class-field arguments, SuperCall and super-property checks now refuse in the library, with statuses unchanged. Not taken in the first taking (101a). At the retake: stop=0 note=0 rows=5924.",
          "rows": [],
          "open": "None."
        }
      ],
      "summary": "Paper only: nothing was built, run, committed or fetched. design-3a.md was not edited (rb2b MANIFEST checks OK).\n\nI wrote two files:\n- /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb6a/predictions-vs-commit2.md (cedc805a)\n- /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb6a/allow-prev-3a.tsv (e0d478c3, draft)\n\n**Allow file: two rows, both at step d.**\n- d|probe|V015-FF5: 2 -> 1. Previous answer copied from b1/c2r/d/rows.tsv L218.\n- d|vec|semantics/scopes/ff5/0004: classified-divergence|value: f64:0x4000000000000000 -> match (divergence no longer holds)|value: f64:0x3FF0000000000000. Previous answer from L38178.\n- Both previous answers equal $REF. The new answers are admitted by admit-v13.tsv:2259 and :2149.\n- The form passes v13's load_allow, re-typed inline (no v13 script called).\n- The two data lines alone hash to fce74394. Recommended [S]: file them alone at b1/c3a/allow-prev.txt.\n\n**Steps a, b, c and e: no row** under any key form v13 judges against commit 2.\n- In part C, the two 116a rows (J000072 and J001979 sloppy) become reference-only NOTEs at 3a. classify-prev-k is predicted empty.\n- The codes-* files are derived and not judged.\n- Steps e are byte-equal to $REF at commit 2.\n\n**101a applies at step d.** None of the 29 designed snippet moves gets a row. 3a's first taking is predicted to stop at step d: `d stop=58 note=156 rows=111716 rc=10`, and Q-155-7 carries the answers. The other steps are predicted at `a note=1374`, `b note=700`, `c note=0`; steps e are not taken.\n\n**Commit 2's changes move no 3a answer and add no row.** They change only:\n- the basis of the predictions: the duplicate-parameter acceptance, the library refusing where the deleted compiler checks did, and the message moves;\n- the reference-side counts, since commit 2's 7 step-d moves become reference NOTEs that 3a carries.\n\n**Found beyond commit 2 [OWNER] (readings made after runs were seen):**\n- **Seven snippet inferences failed.** For 3a-10, -21, -38, -41, -44, -48 and -49, the observed commit-2 answer equals $REF and differs from what design-3a inferred (the same finding as the sibling text's I-39).\n  - 3a-44 is still a designed move, but from a different previous answer.\n  - Whether 3a moves the other six is undetermined on paper.\n  - Five of them are EXPECT rows, so 3a's development check would stop at Q-155-39 if 3a leaves them at the base.\n- **design-3b's 3a column is wrong for 3b-10.** Commit 2 and $REF give `6:function:true:function:function`, not `5:number:...`.\n\nBoth owner points are drafted from Q-155-74. Nothing was asked."
    },
    "amend": "RB-6a amendment written (paper only; nothing built, run, committed or fetched; read-only git with GIT_OPTIONAL_LOCKS=0). design-3a.md is untouched (1777c696), and all 66 entries of rb2b/MANIFEST.sha256 still check OK.\n\nFiles:\n- /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb6a/design-3a-amendment-2026-12-14.md (e6049b0f..., 608 lines)\n- /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb6a/MANIFEST.sha256 (fc0e07b9..., 35 entries over every stage file: the readers' texts, allow-prev-3a.tsv, read/ copies and work/; all check OK)\n\nWhat the amendment says:\n- **Section 1: what it is and what binds it.** 74a/76a/77a, 101a-103a quoted verbatim, 113a-116a, rulings (xl)-(xlviii). sjl-15-5 = R1 c1874347, which equals 5999dca4 outside docs/. 3a is compared with c2r over two docs hops (DOCS_HOP_IDS \"3a 3b\"). The carried sweep item is renamed \"114a-M4\" so it is not confused with design-3a's M4.\n- **Section 2: anchors.** Holds and moved anchors are tabled (2.1, 2.2). A-1 to A-13 cover what changed, was deleted or is new. M1-M5 keep their mechanisms:\n  - M1: Parse.cs is declared; the walk runs inside the OnParseThread lambda; ParseProgram gets an optional third tuple element; the FF2 map's class gains four fields; the retention comments are reworded.\n  - M2: the arguments route goes after VisitIdentifier L338-339 and before L350; R-3a-3 also names RUN compiles.\n  - M3: its reason is restated (the library's EA0007 route; 115a named).\n  - M4: re-anchored; ParameterNamesContain is deleted if left unread.\n  - M5: re-anchored to CreateFunction L473-484.\n  - A-11 (I-38): VisitIdentifier L426 gives a program's own top-level `arguments` a compile-time binding. This contradicts 3.3, 3.5 item 2 and R-3a-3. Those statements are marked suspended, not re-traced (Q-155-74).\n- **Section 3: carried items.**\n  - In 3a: S-3 (a) ParserOptions, its two presets and parserOptions (FastCompiler L116-129, L149); S-3 (b) CompileEvalRequestFor (Parse.cs L73-87); SI-3 (a) FastCompiler L174-180, in note 2's words.\n  - To 3b or later: EvalOptions, DirectEvalSupport L159-162, ForLoopPreparation L17, CaptureDirectEvalPrivateNames (PN1's), the FF1 forward reference.\n  - Recorded only: SI-4 beside 114a-M4; 115a's forms.\n  - Owner's: 114a-M4's placement (Q-155-75) and the five S-4 paths outside the compiler folder (Q-155-77).\n  - Declared paths are now 11, adding C/Syntax/FastCompiler.Parse.cs.\n- **Section 4: predictions and allow file.**\n  - Predicted SUMMARY lines: a stop=0 note=1374; b stop=0 note=700; c stop=0 note=0; d stop=58 note=156 rc=10; e steps not taken.\n  - 101a's stop at step d is stated verbatim: the 29 designed snippet moves are not admitted.\n  - The allow file has two rows (V015-FF5 2->1; ff5/0004), previous answers from c2r/d L218 and L38178; the two data lines hash fce74394. design-3a 8's \"b1/c2/d\" reads b1/c2r/d.\n  - Seven failed commit-2 inferences are tabled: 3a-10, -21, -38, -41, -44, -48, -49.\n- **Section 5: check budget.** No 3a check spent yet. Development checks: up to three (c3a-dev1 to dev3), then DEVSTOP Q-155-39, with 105a's options and --commit-id 3a. blockargs-arrow-non-simple-after must MATCH \"function|fn\" from 3a. A new 3a development expected file is needed. Neither design-3a nor spec 5.1 gives a compile-check budget; (xli)(1)'s form is recommended. 90a applies at step c.\n\nSession points (section 6), each with its alternative not taken:\n- SP-1: declare Parse.cs; ParseProgram gets optional mapResolutions and a third element.\n- SP-2: the walk runs inside the parse-thread lambda (risk added: how RunOnFreshStack re-throws).\n- SP-3: four fields on FunctionParameterFacts; name kept.\n- SP-4: strict-first tests kept, reason restated.\n- SP-5: retention comments reworded.\n- SP-6: route placement L338-339 / L350.\n- SP-7: R-3a-3 names RUN compiles.\n- SP-8: 3.4's reason restated; 115a named.\n- SP-9: delete ParameterNamesContain if unread.\n- SP-10: key evidence from the two maps' runs; risk 1 kept for identifier keys.\n- SP-11: S-3 (a)/(b) deletions in 3a.\n- SP-12: EvalOptions, CaptureDirectEvalPrivateNames, ForLoopPreparation L17 and SI-3 (b) carried out of 3a. The readers disagree on CaptureDirectEvalPrivateNames: I-33 would delete it in 3a, CR-07 leaves it; the amendment takes CR-07.\n- SP-13: SI-3 (a) rewording.\n- SP-14: FF1's forward reference left to FF1's commit.\n- SP-15: 115a's forms recorded only.\n- SP-16: ff2-arrow-destructured predicted unmoved.\n- SP-17: retake allow file at a new commit folder.\n- SP-18: file the two data lines at b1/c3a/allow-prev.txt.\n- SP-19: new 3a development expected file (110a rows with ba-arrow-non-simple-after EXPECT again, plus 3a's 51; no 3b rows).\n- SP-20: c3a-compile-<k>, up to six.\n- SP-21: split into RB-6b (candidate, checks, review) and RB-6c (allow file, steps).\n- SP-22: review this amendment (lenses, fixer, verifier) and file it before mk-tree.\n\nOwner questions (section 7), drafted in full (seen, question, options Recommended first, costs, blocks); none asked or decided. NEXT_Q stays Q-155-74.\n- **Q-155-74:** design-3a's seven failed commit-2 inferences, with I-38. Recommended: \"Dated re-derivation first\". Not taken: \"DIAG for 3a's development checks\"; \"Keep design-3a as written\". Blocks 3a's development expected file and c3a-dev1.\n- **Q-155-75:** where 114a-M4 goes, since neither design-3a nor design-3b takes the parse goal. Recommended: \"Record in 3a, assign to the goal's commit\". Not taken: \"Fix the goal in 3a\"; \"Outside the commit-3 series\". Ask with Q-155-74.\n- **Q-155-76:** design-3b's 3a column for 3b-10 is contradicted by the observed 6:function:true:function:function. Recommended: \"Failed 3b inference; unmoved at 3a\". Not taken: \"Unpredicted at 3a\"; \"design-3b's column as 3a's prediction\". Blocks 3b's reconciliation, not 3a.\n- **Q-155-77:** the five stale SyntaxValidation comments outside the compiler folder. Recommended: \"A later comment-only cleanup, asked then\". Not taken: \"In 3b, comment only\"; \"Leave them\". Blocks nothing of 3a.",
    "reviews": [
      {
        "lens": "code-soundness",
        "findings": [
          {
            "severity": "blocking",
            "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb6a/design-3a-amendment-2026-12-14.md",
            "summary": "53b's alias test (design-3a 3.5 item 4, A-9) needs a model answer at lowering time, and the amendment's closed list of compact facts does not carry it. As amended, M4 item 4 cannot be written without an undeclared map, which is a design deviation at mk-tree under (xli)(4).",
            "evidence": "A-1 (L138-140) says the third tuple element holds 'only the compact facts: the reference and binding maps of 3.2, and the holder set by function offset'. A-2 (L150-153) keeps every other model read inside the Parse.cs lambda. A-9 (L240) has 53b's test replace L803/L805 of AppendAnnexBOuterBindingAssignments (FastCompiler.cs L776-849 at R1). design-3a 3.5 item 4 reads `AnnexBAlias(declaration)` there and branches on its kind: Arguments, Var/Function, or null. That copy-out runs during the lowering, including deferred bodies, and the model is a constructor local dropped at return (FastCompiler.cs L202-207; ModelFacts L27-30). No kept fact gives a block function declaration's alias kind. The holder set only marks holders, and a non-holder's Arguments/Var/null distinction is what item 4 reads. The same holds, more weakly, for VisitRuntimeFunctionDeclaration's `TryGetCreatedArguments(functionDeclaration, ...)` (design-3a 3.5 sketch). It needs the declaration's 59b variable scope. That can be derived from `scope.Top.Function` plus the holder set, but the amendment does not say so.",
            "fix": "Add to A-1's third element, and to SP-1/2.4/3.2's ModelFacts/Resolutions rows, a per-declaration fact computed in the lambda by 59b's walk. It would hold, for each block function named `arguments` (keyed by its node offset), its alias kind (BlockFunctionAlias with the holder offset, Arguments, Var/Function, or none). Alternatively, state that item 4's null case keeps ParameterNamesContain (FF2 names) and that Arguments vs Var/Function both keep the base copy-out. That changes SP-9 (ParameterNamesContain would not become unread) and needs a session point with its alternative. Also state how TryGetCreatedArguments finds the declaration's holder."
          },
          {
            "severity": "should-fix",
            "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb6a/design-3a-amendment-2026-12-14.md",
            "summary": "A-1's premise is false: the semantic model does expose the program node. SP-1 and SP-2 therefore rest on a wrong 'cannot be written' and omit the smallest alternative, which needs no Parse.cs change and keeps the declared paths at 10.",
            "evidence": "A-1 (L131-134): 'The model has no member that gives the tree ... So design-3a 3.2's MapResolutions(ProgramNode tree, SemanticModel model) cannot be written in the files design-3a 3.1 declares.' SP-2's not-taken (L446) adds: 'the tree would have to leave the lambda'. At R1 the Frontend is unchanged and the program node is reachable in two ways. First, `SemanticModel.Functions` holds the program's facts: SemanticModel.cs L268-275 says \"The program's, every function's ... facts\", DeclarationsWalk.cs L1346 has `new FunctionFacts(program, ...)`, and ModelFacts.cs CodeSpanOf L153 already handles 'the program' entry. Second, `SemanticModel.Scopes[0].Node`: SemanticModel.cs L259-263 says 'The first is the program's', and DeclarationsWalk L572 reads `scopeList[0].Node` as the program. Both are public (PublicAPI L63 FunctionFacts.get_Node, L144 Scope.get_Node, L174-175). This is the same ProgramNode instance as ParseResult.Tree. The reader item I-03 ('SemanticModel has no tree getter ... reachable only inside ParseProgram's lambda') carries the same error.",
            "fix": "Correct A-1, the SP-1 reason and SP-2's not-taken text. Add the alternative not taken: in the constructor, `SyntaxThread.OnParseThread(() => MapResolutions(model.Scopes[0].Node, model))` (or the program's FunctionFacts.Node). Its costs are a second stack hop when the constructor's stack is below ParseLimits.StackBytes, and reading 74a's 'from ParseResult.Tree' as the same object reached through the model. Its gains are no Parse.cs change, no tuple change and 10 declared paths. Re-justify SP-1's choice, or switch to it, before RB-6b."
          },
          {
            "severity": "should-fix",
            "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb6a/design-3a-amendment-2026-12-14.md",
            "summary": "A-4 and SP-4 restate the strict-first reason with a false model fact: DirectEvalInBody is never true for a strict function's own eval.",
            "evidence": "A-4 (L186-188): 'strict code makes no SloppyDirectEval or BlockFunction answer, and `DirectEvalInBody` is true for strict functions too'. SP-4's not-taken (L448) says the same. At R1, DeclarationsWalk.cs L611-614 adds to inBody/inParameters only `if (!candidate.Strict)`. SemanticModel.cs L1459-1462 documents DirectEvalInBody as 'a direct-eval candidate made in non-strict code'. Only DirectEvalOrWithWithin is 'of any strictness' (L1468-1480). M5 conjoins it with sloppy-only facts (CreatesArguments; DirectEvalInBody).",
            "fix": "Restate the reason. With the model's facts the strict-first tests are redundant for DirectEvalInParameters, DirectEvalInBody and CreatesArguments. They matter only as an ordering guard and for any read of DirectEvalOrWithWithin alone. Rewrite SP-4's not-taken cost to match. Keeping the tests can stay recommended."
          },
          {
            "severity": "should-fix",
            "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb6a/design-3a-amendment-2026-12-14.md",
            "summary": "The SI-4 placement's reason rests on R-3a-3, which A-11 itself marks as contradicted by the code. Separately, SP-7 edits R-3a-3 without saying which clause survives.",
            "evidence": "3.1, SI-4 row (L294): '3a adds no compile-time binding that depends on the goal (R-3a-3: no outer in either goal), so it does not widen the mix'. A-11 (L255-261) says R-3a-3 is contradicted and 'nothing that rests on them is used'. At R1, under the Script goal, a top-level `arguments` read materialises a root binding (VisitIdentifier.cs L426 -> MaterializeArgumentsBinding L478-521). Under the eval flag (Eval goal) L369-372 does a run-time lookup and materialises nothing. So a program-scope holder's cell may have an outer under one goal and not the other, depending on goal and read order. That is exactly the goal dependence SI-4 rules out. A-7/SP-7 (L217) widens R-3a-3's text. Only its eval-top-level clause still matches the code (L369), and that clause is not suspended.",
            "fix": "In the SI-4 row, either restate the reason without R-3a-3's program-scope clause, as an [inference] that waits on Q-155-74, or mark the row's reason suspended with A-11. In A-7/SP-7, say the widening applies to R-3a-3's eval-top-level clause (VisitIdentifier L369-372), which A-11 leaves standing."
          },
          {
            "severity": "nit",
            "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb6a/design-3a-amendment-2026-12-14.md",
            "summary": "A-2's added risk can be closed from the code now, and its path is wrong: RunOnFreshStack is not in X/.",
            "evidence": "A-2 (L156-159) says the re-throw form 'was not read here (`X/`)'. RunOnFreshStack is in `Broiler.JS/Broiler.JavaScript.Expressions/CompilationStack.cs` (L183-190 -> RunOnWorker L194-213), not in ExpressionCompiler. Its Worker captures any exception with `ExceptionDispatchInfo.Capture(ex)` (L347-352; comment 'so a SyntaxError stays a SyntaxError') and rethrows it with `thrown?.Throw()` (L322). A walk InvalidOperationException therefore crosses the hop with its type unchanged. SyntaxThread.OnParseThread (SyntaxThread.cs L33-36) skips the hop on a large enough worker.",
            "fix": "Replace the open risk with this reading, citing CompilationStack.cs L276, L322 and L347-352. design-3a 7.1's 'a walk throw is a K refusal' then holds across the hop."
          },
          {
            "severity": "nit",
            "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb6a/design-3a-amendment-2026-12-14.md",
            "summary": "The tuple change in SP-1 omits two compile constraints: the type and accessibility of the third element, and the constructor's deconstruction.",
            "evidence": "ParseProgram is `internal static (AstProgram Program, SemanticModel Model)` (Parse.cs L32). If the third element's type is a private nested type (design-3a's sketch has `private` fields), inconsistent accessibility follows (CS0050). The constructor's `var (jScript, model) = ...` (FastCompiler.cs L202-204, both branches) would fail with CS8132 against a 3-tuple unless rewritten. ParseEvalCode's `.Program` (DirectEvalSupport.cs L640) is unaffected, and an optional trailing `mapResolutions` keeps its positional call valid.",
            "fix": "Name the third element's type (internal, nested in FastCompiler, or a plain collection type) and say that L202-204 becomes a three-name deconstruction with `mapResolutions: true` in both branches."
          },
          {
            "severity": "nit",
            "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb6a/design-3a-amendment-2026-12-14.md",
            "summary": "Some anchors in the S-3 (a) deletion and in 3.2's path table are incomplete.",
            "evidence": "S-3 (a) (L295) names L116-117, L119-129 and L149. The two-line comment at L114-115 introduces the presets and would be left orphaned. In 3.2, the CreateFunction row (L319) lists L331-342, L422-428 and L473-484, but design-3a 3.1/3.5 item 1 also places the cell after the parameter loop, at L344-385 at R1 (the 2.2 table has this mapping).",
            "fix": "Add L114-115 to the S-3 (a) deletion. Add L344-385 to the CreateFunction row of 3.2."
          },
          {
            "severity": "nit",
            "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb6a/design-3a-amendment-2026-12-14.md",
            "summary": "The carried-items table leaves out two items that design-2 itself sends to 'commit 3'.",
            "evidence": "design-2.md L103-107: the two jump fallbacks (FastCompiler.cs:552, VisitBreakStatement.cs:17) 'stay as unreachable lowering guards until commit 3 reads `TargetOf`'. design-2.md L195-200 (2.4): Execute's lexicalBindings/parameterBindings/catchParameterNames and their Capture* helpers, 'their removal is commit 3's or later'. Neither design-3a nor design-3b mentions them (grep: no TargetOf or lexicalBindings hits), and section 3 does not record them. Neither is a 3a row, so leaving them out of 3a is right, but they are not recorded.",
            "fix": "Add two rows to 3.1 recording them as not taken by 3a ('the 3x commit that takes TargetOf / the Execute signature, or a later cleanup'), with no code change."
          },
          {
            "severity": "nit",
            "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb6a/design-3a-amendment-2026-12-14.md",
            "summary": "Q-155-75's 'Seen' omits that 114a did not take 'Parse with their own goal'. Option 2, 'Fix the goal in 3a', is close to that option.",
            "evidence": "records L1023: 114a ... 'Not taken: \"Parse with their own goal\"; \"Private-name list only\"; \"Admit the moves\"'. Q-155-75 (L517-545) quotes only 114a's residual clause.",
            "fix": "Add 114a's not-taken option to Q-155-75's 'Seen', and say how option 2 differs from it (in 3a's design, with predictions by row, against commit 2's records)."
          },
          {
            "severity": "nit",
            "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb6a/design-3a-amendment-2026-12-14.md",
            "summary": "The CaptureDirectEvalPrivateNames row misstates the field's readers.",
            "evidence": "L298: 'Deleting the method alone would leave the threaded field without a reader'. The field FastFunctionScope.DirectEvalPrivateNames (L427) is still read at CreateClass.cs L393 and CreateFunction.cs L120, both only to thread it onward. Its one consumer is the method at VisitCallExpression.cs L766-768.",
            "fix": "Reword to 'without a consumer (read only to be threaded onward)'."
          }
        ],
        "notes": "I checked every anchor against R1 c18743475f697970f1c541e594e15f14213eb58b with read-only git (GIT_OPTIONAL_LOCKS=0). Nothing was built, run or written. design-3a.md is still 1777c696, rb2b/MANIFEST checks 66/66 OK, and rb6a/MANIFEST.sha256 (fc0e07b9) checks 35/35 OK.\n\n**R1 facts confirmed**\n- sjl-15-5 = c1874347 in both repos.\n- The parent chain is c1874347 -> 09a1ed65 -> 5999dca4 -> 153e42e8 -> b5e6096c -> 783e5759. 18345e2b is the merge's second parent.\n- `git diff --stat 5999dca4 c1874347 -- . ':!docs'` is empty, and Broiler.ECMAScript is unchanged since 783e5759.\n\n**Anchors that hold as the amendment states them**\n- Parse.cs: L32-60, OnParseThread L49, refusal L54, Build L56, return L58, L35/L41/L51; CompileEvalRequestFor L73-87, unread.\n- SyntaxThread.cs: L33-36. SyntaxRequests.cs: L63.\n- FastCompiler.cs:\n  - L85-96, L116-129/L149 (ParserOptions and its presets are read only by each other), L174-181, L185-187, L192-207, L211;\n  - L319-320, L389, L455-459;\n  - L664-739, with the K1 parts at L697-703 and L782-787; L776-849, the copy-out L803-812, ParameterNamesContain's only caller at L805; L881-909.\n- ModelFacts.cs: L27-30, L139-148, L219-226, L228-238, L240-273, L278-302.\n- CreateFunction.cs: L250, L268, L325-327, L331-342 with the detector at L338, L344-385, L393-395, L404-407, L413, L422-428, L473-484 (no try at L478-479, TryFinally at L482-484), L1024.\n- VisitIdentifier.cs:\n  - L338-339 is commit 2's comment where the class-field check stood; TryGetBlockScopedArguments is at L350.\n  - L369-372, L376-379, L381-403, L410-424, L426, L429.\n  - MaterializeArgumentsBinding is at L478-522, with L483-484, L486, L489 and L521.\n- VisitCallExpression.cs: L17-19, L92-211, L122, L154-157, L458, L703, L764-777.\n- DirectEvalSupport.cs: Execute overloads at L105/L115/L127; L159-162, L194, L198, L199-201, L212-217, L246-248, L606-611, L629-648, with `.Program` at L640.\n- VisitBlock.cs: L28-49, L84.\n- JSContext.cs: +34 from L1112 on, from hunks at old L980-1007 and L2706-2733; L1146, L1276, L1322, L1359-1361, L1625/L1632 and L1667-1673 all check.\n- JSCode.cs: L49-58.\n- The FastFunctionScope.DirectEvalPrivateNames readers are L427/L567/L646, plus CreateFunction L120 and CreateClass L393.\n- The S-4 list's five outside paths plus ForLoopPreparation.cs L17 are exact.\n- EnvironmentOf (SemanticModel.cs L552) is a dictionary lookup that accepts FunctionNode and StaticBlock. So A-3's flat reads in MapFunctionFacts, outside the lambda, are sound and add no throw for the held nodes.\n- A-11's code reading is correct. L426 gives a Script's own top-level `arguments` an unmapped root binding, and 3a-10/3a-21's second field ('typeof arguments' at top level) shows it.\n\n**Compile and behaviour**\n- The S-3 (a)/(b), ParameterNamesContain and comment edits are deletions with no other reader and no reflection by name; I grepped tests and string literals.\n- They should compile clean and keep commit 2's behaviour.\n- The tuple change compiles only with the constraints named in the tuple-change finding.\n\n**Carried-item placement**\n- S-3 (a)/(b) and SI-3 (a) go into declared compiler-folder files. That is within 74a/77a/103a's folder limit, and SP-11/SP-13 offer alternatives, so I see no scope breach.\n- EvalOptions, SI-3 (b), ForLoopPreparation L17 and CaptureDirectEvalPrivateNames are kept out of 3a for the reasons the table gives.\n- The five outside comments and 114a-M4 go to the owner (Q-155-77, Q-155-75), which is correct.\n- The two design-2 commit-3 pointers named in the carried-items finding are missing from the table.\n\n**Main problems**\n- 53b's per-declaration alias answer has no kept fact (blocking).\n- A-1's 'no tree getter' premise is false.\n- A-4's DirectEvalInBody claim is false.\n- SI-4's reason rests on the R-3a-3 statement that A-11 suspends."
      },
      {
        "lens": "answers-and-predictions",
        "findings": [
          {
            "severity": "should-fix",
            "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb6a/design-3a-amendment-2026-12-14.md",
            "summary": "Section 4.3 (L384) gives c3b3-09 a 3a prediction (\"predicted unmoved at their c2r rows [inference]\"). design-3b left fields 2 and 3 of c3b3-09 unpredicted, so that prediction is taken from the observed c2r/$REF answer 2:2:1. That is a reading made after the runs were seen, which is owner-reserved. The amendment sends the same kind of reading for 3b-10 to the owner (Q-155-76), so the two are handled differently.",
            "evidence": "design-3b R-3b-12 leaves c3b3-09's fields 2 and 3 open, and predictions-vs-commit2.md L425-426 says the same. c2r/d L334 and $REF both read 2:2:1. Q-155-76 'Why it is the owner's' (L557) says \"a reading made after runs were seen, and it sets 3a's prediction for a 3b snippet\". Q-155-76 option 1 (L565) says \"3b's reconciliation re-derives its column, c3b3-09's fields with it\". The 25 other 3b snippets are fine: design-3b predicted them before the runs, and c2r confirms them.",
            "fix": "In 4.3, keep 'predicted unmoved' only for the 25 snippets that design-3b's pre-run column predicted. Record c3b3-09's fields 2 and 3 as unpredicted at 3a, or name c3b3-09 next to 3b-10 in Q-155-76's 'Seen' and options, so the session does not set its 3a prediction."
          },
          {
            "severity": "should-fix",
            "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb6a/design-3a-amendment-2026-12-14.md",
            "summary": "The owner question Q-155-74 gets the EXPECT count wrong. Its 'Seen' (L479) and its question text (L486-487) say \"Five of the seven are EXPECT rows\". In fact six of the seven are EXPECT; only 3a-49 is DIAG. Section 4.3 counts correctly, because there the five are counted among the other six, without 3a-44.",
            "evidence": "snippets-3a/expected.tsv (b7dcf920) lists 3a-10, 3a-21, 3a-38, 3a-41, 3a-44 and 3a-48 as EXPECT and 3a-49 as DIAG. Section 4.3 table L363-369 agrees, and so does section 5 L430, which lists five rows waiting and leaves out 3a-44.",
            "fix": "Change the wording in Q-155-74's Seen and in its question to: \"Six of the seven are EXPECT rows. For five of them (all but 3a-44, whose designed move to number|function stands) the development check reads a value equal to a disproved commit-2 inference.\""
          },
          {
            "severity": "should-fix",
            "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb6a/design-3a-amendment-2026-12-14.md",
            "summary": "Some points tagged [S] have no row in section 6, so they have no recommendation and no alternative not taken. The most important is A-11 (L258-261): it suspends design-3a 3.3's program-scope paragraph, 3.5 item 2 and R-3a-3, and that suspension decides what RB-6b may write for M2 and M4 at program scope. Two smaller ones: the 114a-M4 renaming (L39-41), and section 5 L435 (\"do not carry to 3a [records; S]\").",
            "evidence": "L36 says \"[S]: a session point, with its alternative not taken (section 6 lists them)\". SP-1 to SP-22 have no entry for A-11, for the renaming, or for the check carry-over. Q-155-74 'Blocks' (L513) says only that it \"does not block RB-6b's code for M1, M3 or M5\". It leaves unsaid that the M2/M4 program-scope code waits on the suspension.",
            "fix": "Add an SP row for A-11. Recommended: suspend the three statements until Q-155-74 is answered. Not taken: keep design-3a's statements in force, with the contradicting code (VisitIdentifier L426, L478-521) recorded only. State in Q-155-74's 'Blocks' that RB-6b's M2/M4 code at program scope waits on it. Give the renaming and the carry-over point an SP row each, or retag them as not session points."
          },
          {
            "severity": "should-fix",
            "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb6a/design-3a-amendment-2026-12-14.md",
            "summary": "A-7 (L217-218) says \"No prediction is added: no gated input reaches it [records: design-2 amendment 3.3, scan m1-m2]\". The cited records do not show that for this shape, a 3a holder at the top of a RUN compile. They show only two things: no step-a to d input reaches the M1/M2/M4 shapes (c2-dev1), and no step-e subset file reaches any RUN compile.",
            "evidence": "design-2 amendment L157-158: \"Steps a to d: none. c2-dev1 is run evidence that no snippet, bundle probe or B-1 probe reaches M1 to M4\". Those are private names, let-vs-var and the module body; a block function or arrow 'arguments' holder is not among them. Scan m1-m2 2.2 covers the step-e subsets only. Steps a and d (111377 vec rows, 171 probes) were never scanned for a holder inside a RUN compile.",
            "fix": "Narrow the claim. Step e: no subset file reaches a RUN compile at all (scan m1-m2 2.2) [records]. Steps a and d: not scanned for this shape [inference]. Otherwise cite a reading that does cover it."
          },
          {
            "severity": "nit",
            "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb6a/design-3a-amendment-2026-12-14.md",
            "summary": "SP-7's 'Not taken' alternative (L451) is \"Giving RUN compiles their own goal in 3a (114a-M4; Q-155-75)\". That is Q-155-75's owner option 2, \"Fix the goal in 3a\". Listing it as a session alternative not taken reads as if the session had ruled against an owner option.",
            "evidence": "L451 SP-7. L538-541: Q-155-75 option 2. The amendment says at L13 that it \"decides no owner-reserved point\".",
            "fix": "Give SP-7 a session-level alternative, for example: \"Leave R-3a-3's text at direct eval code and record RUN compiles as a reading\". Note the goal change as Q-155-75's, not as SP-7's alternative."
          },
          {
            "severity": "nit",
            "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb6a/design-3a-amendment-2026-12-14.md",
            "summary": "Some cross-references and path labels are wrong. L74 says \"this amendment's file list (3.4)\", but the list is 3.2, and design-3a's own 3.4 is the disallowArgumentsDeclaration section. L258 says \"section 4.4\" for the failed-inference table, which is 4.3. L158 places RunOnFreshStack under X/ (ExpressionCompiler), but it is Broiler.JS/Broiler.JavaScript.Expressions/CompilationStack.cs L163-183. The S-4 paths outside the compiler folder (L300, L579-580) leave out the Broiler.JS/ prefix.",
            "evidence": "git grep RunOnFreshStack at c1874347 finds Broiler.JavaScript.Expressions/CompilationStack.cs:163,183 and SyntaxThread.cs:36. Section headings: 3.2 is \"3a's declared paths\", 4.3 is \"Seven failed inferences\", 4.4 is \"The allow file\". git grep SyntaxValidation gives Broiler.JS/Broiler.JavaScript.Ast/AstVariableDeclaration.cs:20 and the other four paths.",
            "fix": "Change (3.4) to 3.2, 'section 4.4' to 4.3, and '(X/)' to the Broiler.JavaScript.Expressions path. Write the five S-4 paths in full from the repository root."
          },
          {
            "severity": "nit",
            "file": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb6a/design-3a-amendment-2026-12-14.md",
            "summary": "The predicted step-d SUMMARY `stop=58 note=156 rc=10` (4.1, L342) is labelled as a prediction, but it rests on two owner-reserved outcomes: the six undetermined snippets stay at their observed answers (Q-155-74), and 3b-10 stays unmoved (Q-155-76). If 3a gives design-3a's own written values for the six, step d gives stop=70. The conditional \"if exactly the 29 designed moves are made\" does cover this, but does not name the questions.",
            "evidence": "4.3 L374-377 says the paper does not settle whether 3a moves the six. Each extra snippet move adds 2 STOPs (predictions-vs-commit2.md section 8). design-3a's 3a column for 3a-10, -21, -38, -41, -48 and -49 differs from the c2r rows.",
            "fix": "After the predicted line, add one sentence: it assumes the six stay at their c2r answers (Q-155-74) and 3b-10 stays unmoved (Q-155-76); under design-3a's written values for the six it would be stop=70."
          }
        ],
        "notes": "Read-only review of /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb6a/design-3a-amendment-2026-12-14.md (sha256 e6049b0f). Nothing was built, run, committed or fetched. Git was read-only with GIT_OPTIONAL_LOCKS=0, at c1874347. Nothing was written.\n\nVerdict: no blocking findings. The amendment quotes the answers and rulings faithfully and keeps 101a's stop at step d. The allow file is right. The four should-fix findings are: one session-level prediction that is really an owner-reserved reading (c3b3-09), one miscount in an owner question, unrecorded session points around A-11, and one over-broad citation in A-7.\n\nChecks done:\n\n1. Answers and rulings:\n   - 101a, 102a and 103a are quoted byte for byte against records L949-951.\n   - The 114a phrase \\\"M4 recorded as a residual for commit 3's design (which takes the parse goal)\\\" matches L1023.\n   - The quotes from (xli)(1), (xli)(4) and (xlv) SI-2 match L1017 and L1030.\n   - The placements of (xlii) S-3/S-4, (xliii)(1), (xliv)(3)/(4) and 116a's new-folder pattern agree with the records.\n   - 74a's \\\"No Frontend change\\\" and 77a's \\\"no change outside the compiler folder now\\\" are respected. All 11 declared paths are under Broiler.JavaScript.Compiler/, and Parse.cs is inside the compiler folder.\n\n2. Owner-reserved points:\n   - Q-155-74 to Q-155-77 are drafted with Seen, question, options (Recommended first), costs and blocks. None is asked or decided, and NEXT_Q stays Q-155-74.\n   - The S-4 changes outside the compiler folder, 114a-M4's placement and the seven failed inferences are all left to the owner.\n   - The one exception is c3b3-09 (first finding).\n\n3. Allow file rb6a/allow-prev-3a.tsv (e0d478c3):\n   - The two data lines hash to fce74394 (361 bytes).\n   - Each previous answer equals b1/c2r/d/rows.tsv L218 (`d|probe|V015-FF5` 2) and L38178 (`d|vec|semantics/scopes/ff5/0004` classified-divergence|value: f64:0x4000000000000000), byte for byte. Both also equal $REF/d.\n   - Key kinds pass load_allow (check-step-v13.py L574-603: 5 fields, step-d key prefix, answers differ).\n   - The now-answers match the form of commit 2's own vec allow rows.\n   - admit-v13.tsv L2149 and L2259 admit both rows against the reference.\n   - The key forms per step match the c2r rows.tsv counts: a|K/a|P 106963 each; b|dump 106963 and b|test 233; d|vec 111377, d|probe 171, d|snippet 82, d|b1probe 86.\n   - B-1 probes are judged against the manifest or against $REF by 105a, with moves recorded as INFO (check-step L885-934).\n   - The manifest reads blockargs-arrow-non-simple-after as \\\"function|fn\\\". The c2r SUMMARYs (a note=1376, b 702, c 0, d 159, e 0) support the predicted 1374, 700, 0 and 156.\n\n4. 101a: 4.2 keeps the stop at step d and drops the 29 conditional snippet rows. All 82 snippet rows at c2r equal $REF.\n\n5. Code anchors checked at R1, all as stated:\n   - Parse.cs L32-60 and L73-87\n   - FastCompiler L85-96, L116-129, L149, L174-211\n   - VisitIdentifier L336-351, L376-426, L478-489\n   - CreateFunction L473-484\n   - DirectEvalSupport L159-162, L606-611, L640\n   - VisitCallExpression L764-777\n   - the ParameterNamesContain reader at L805\n   - the SyntaxValidation mentions\n   - git diff 5999dca4..c1874347 outside docs/ is empty\n   - parents: c1874347 -> 09a1ed65 -> 5999dca4 -> 153e42e8\n\n6. Hashes:\n   - design-3a.md is 1777c696, 1337 lines.\n   - rb2b/MANIFEST.sha256 (6c06f1a6) checks 66/66 OK.\n   - rb6a/MANIFEST.sha256 (fc0e07b9) checks 35/35 OK.\n   - Every input hash cited in 1.1 matches.\n   - There are no .tmp files and no model identifier in the rb6a texts."
      }
    ],
    "fix": "RB-6a fixer: all 17 findings hold against R1 c1874347 and the records, and all 17 are fixed in the amendment. No owner-reserved point was decided. NEXT_Q stays Q-155-74, and Q-155-74 to Q-155-77 are drafted only. Nothing was built, run, committed or fetched. Git was used read-only with GIT_OPTIONAL_LOCKS=0.\n\nFiles (all under /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb6a/):\n- /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb6a/design-3a-amendment-2026-12-14.md: now a7f7e77b, 780 lines (was e6049b0f). The new section 9 is the fix record, F-1 to F-17.\n- /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb6a/pre-fix/design-3a-amendment-2026-12-14.md: e6049b0f, the pre-fix copy.\n- /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb6a/allow-prev-3a.tsv: e0d478c3, unchanged. No finding bears on its rows, and the AP lens had already checked them byte for byte.\n- /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb6a/MANIFEST.sha256: re-hashed to 06159b7e. It has 36 entries (the old 35 plus the pre-fix copy) and checks 36/36 OK.\n- rb2b/MANIFEST still checks OK on every entry, and design-3a.md is still 1777c696. There are no .tmp files and no model identifier in the texts.\n\nOutcomes (CS = code soundness, AP = answers and predictions):\n- **F-1 (CS, blocking): fixed with a new A-14.** 59b's walk inside the Parse.cs lambda now records, for each sloppy block function named `arguments`, keyed by its FunctionNode offset:\n  - its alias kind: BlockFunctionAlias, Arguments, VarOrFunction or None;\n  - its holder offset.\n  - These are kept as two more fields of the FF2 class, so no second map is needed.\n  - TryGetCreatedArguments finds the holder from the holder offset and checks it against scope.Top.Function; a mismatch throws.\n  - Found while checking: AppendAnnexBOuterBindingAssignments has a fourth caller, CreateSwitchFunctionInitializer in Statements/FastCompiler.VisitSwitchStatement.cs L423. So the copy-out takes a required declaration parameter, and VisitSwitchStatement.cs becomes the 12th declared path.\n  - The copy-out is now the one place the alias kind is read. The None kind replaces ParameterNamesContain, which is then predicted unread.\n  - SP-25 records the alternatives not taken. Keeping ParameterNamesContain is drafted as not a session option, because it would read 53b differently.\n  - Left as an [inference] for RB-6b's review: whether the switch path hoists a var `arguments` for a holder.\n- **F-2 (CS): fixed.** The model does reach the program node: Scopes[0].Node, and the program's FunctionFacts.Node.\n  - A-1 is corrected, and I-03's error is recorded; the reader itself is not edited.\n  - SP-1 keeps Parse.cs. The reason is now 74a's \"a typed walk from ParseResult.Tree\" plus the stack.\n  - The constructor route over the model becomes SP-1's alternative not taken, with its gains and costs. Taking it would read 74a differently, so it would be the owner's.\n- **F-3 (CS): fixed.** A-4 and SP-4 are restated. The strict-first tests are redundant for DirectEvalInParameters, DirectEvalInBody and CreatesArguments (DeclarationsWalk L611-614; SemanticModel L1456-1462). They are kept as an ordering guard and for DirectEvalOrWithWithin read alone.\n- **F-4 (CS): fixed.** The SI-4 row's reason is marked suspended with A-11, and its placement rests on 77a. A-7 and SP-7 now widen only R-3a-3's eval-top-level clause (VisitIdentifier L369-372).\n- **F-5 to F-10 (CS nits): fixed.**\n  - A-2's open risk is closed: CompilationStack.cs L183-190, L276, L322, L347-352 show a walk throw keeps its type across the hop.\n  - The tuple change now names an `internal` nested type and a three-name deconstruction with `mapResolutions: true` in both branches (avoids CS0050 and CS8132).\n  - S-3 (a) now includes the comment at L114-115; CreateFunction's row adds L344-385.\n  - Two rows record design-2's commit-3 pointers (the jump fallbacks / TargetOf, and Execute's binding parameters with their Capture* helpers) as not taken by 3a.\n  - Q-155-75's Seen adds 114a's not-taken \"Parse with their own goal\", and option 2 says how it differs.\n  - The CaptureDirectEvalPrivateNames row now says \"without a consumer\".\n- **F-11 (AP): fixed.** At 3a, c3b3-09's field 1 is predicted unmoved and fields 2 and 3 are unpredicted. c3b3-09 is now named in Q-155-76 (title, Seen, question, options). This supersedes predictions-vs-commit2.md L425-426.\n- **F-12 (AP): fixed.** Q-155-74 now says six of the seven are EXPECT rows, five of them contested.\n- **F-13 (AP): fixed.** New rows SP-23 (suspend A-11's three statements), SP-24 (the naming) and SP-26 (the check carry-over). Q-155-74's Blocks and A-11 now say that RB-6b's M2/M4 code at program scope waits on it.\n- **F-14 (AP): fixed.** A-7's claim is narrowed:\n  - step e has no RUN compile [records];\n  - steps a and d were not scanned for a holder inside a RUN compile [inference].\n- **F-15 to F-17 (AP nits): fixed.**\n  - SP-7's alternative is now a session-level one.\n  - Cross-references are corrected (3.2, 4.3), and the paths are written in full.\n  - The step-d line `stop=58` now names its dependence on Q-155-74 and Q-155-76, and gives `stop=70` under design-3a's written values for the six.\n\nFor the verifier: the declared paths are now 12 (they were 11), and the new session points are SP-23 to SP-26.",
    "verify": {
      "ok": false,
      "checks": [
        {
          "name": "rb6a MANIFEST -c",
          "result": "MANIFEST.sha256 is 06159b7e. It has 36 entries and all 36 check OK. The amendment is a7f7e77b (780 lines), the pre-fix copy is e6049b0f, and allow-prev-3a.tsv is e0d478c3, unchanged.",
          "pass": true
        },
        {
          "name": "rb2b MANIFEST and design-3a unedited",
          "result": "Every rb2b/MANIFEST.sha256 entry checks OK, and design-3a.md is still 1777c696.",
          "pass": true
        },
        {
          "name": "Git state (read-only, GIT_OPTIONAL_LOCKS=0)",
          "result": "sjl-15-5 is c18743475f697970f1c541e594e15f14213eb58b in both /home/user/js-sjl155 (a worktree of broiler.js) and /home/user/broiler.js. The backup tip origin/claude/busy-lamport-m3yprr-sjl155-backup is be7965b6. 'git diff --stat 5999dca4 c1874347 -- . :!docs' prints nothing. No FETCH_HEAD was written today, and no file under broiler.js/.git is newer than 12:42Z.",
          "pass": true
        },
        {
          "name": "Nothing ran on the machine",
          "result": "b1/logs-v13/gated.txt reads 'none 2026-12-14T11:41:07Z' (mtime 11:41). running-stages.txt ends 'none 2026-12-14T12:24:34Z' (mtime 12:24:34). No dotnet, node or run-step process is running. No file under the scratchpad or /home/user outside rb6a is newer than 12:42Z.",
          "pass": true
        },
        {
          "name": "No .tmp files, no model identifier or email",
          "result": "There are no *.tmp files under sjl-rest2. grep finds no model identifier and no email address in rb6a.",
          "pass": true
        },
        {
          "name": "Code anchors at R1 (A-1 to A-13, 2.2)",
          "result": "Re-read at c1874347, all as stated:\n- Parse.cs: L32 signature, lambda L49-59, Build L56, CompileEvalRequestFor L79-87.\n- FastCompiler.cs: L192-204 (Eval goal ahead of IsModule), L202-207, L211, L114-129, L149, L174-181, L85-96, L185-187, L697-703, L776-849 (L782-787, L803-812, L805).\n- ParameterNamesContain: only caller L805.\n- ModelFacts: L27-30, L233-238, L254-273, L280-290, L295-302.\n- FF2 readers: CreateFunction L268/L1024, VisitIdentifier L489, VisitBlock L84.\n- CreateFunction: L250, L325-327, L331-342, L344-385, L404-407, L413, L422-428, L473-484.\n- VisitIdentifier: L338-339, L350, L369-372, L376-379, L381-403, L426, L478-522.\n- SemanticModel: L259-263, L268-275, L583-597 (generator/async give a null alias), L1456-1462, L1468-1480.\n- DeclarationsWalk: L572, L611-614, L1114, L1346. PublicAPI: Scope.Node and FunctionFacts.Node are public.\n- CompilationStack: L183-190, L194, L276, L322, L347-352. SyntaxThread: L33-36.\n- FastCompiler is a public partial class, so an internal nested type avoids CS0050, and CS8132 applies to a two-name deconstruction.",
          "pass": true
        },
        {
          "name": "A-14 callers and declared paths",
          "result": "AppendAnnexBOuterBindingAssignments has exactly four callers: FastCompiler.cs L658, L735, L767 and VisitSwitchStatement.cs L423. The 12 declared paths check out: the 2 new ones are absent at R1 and the other 10 exist. The five S-4 paths outside the compiler folder match git grep.",
          "pass": true
        },
        {
          "name": "A-14 mapping complete against the code",
          "result": "Two gaps.\n- V-1: CreateSwitchFunctionInitializer (VisitSwitchStatement L104-113, L410-424) calls the copy-out with no Generator/Async gate, unlike L657, L734 and L766. The model's null alias covers generator and async declarations (SemanticModel L583-597). So A-14's 'None: skips' changes the base's copy-out for a switch-case `function* arguments(){}` or async one, which is an unpredicted and unstated move. Meanwhile A-14 says 'the mapping is design-3a 3.5 items 3 and 4, unchanged', and item 4 reads no alias as 'a parameter named arguments'.\n- V-2: BlockFunctionAlias with holder offset -1 (the variable scope is the program's or eval code's) is not among A-14's four cases.",
          "pass": false
        },
        {
          "name": "Answers and rulings",
          "result": "These match the records file (ebf9555f) verbatim:\n- 74a: 'a typed walk from ParseResult.Tree inside the compiler folder';\n- 101a-103a;\n- 114a: 'M4 recorded as a residual for commit 3's design (which takes the parse goal)', and its not-taken 'Parse with their own goal';\n- (xli)(4), (xlii) S-3/S-4, (xliii)(1)-(2), (xliv)(3)-(4), (xlv) SI-2.\nRB-5-3 found Q-155-74 not needed, so NEXT_Q stays Q-155-74.",
          "pass": true
        },
        {
          "name": "Allow TSV against c2r and v13",
          "result": "Two data lines (361 bytes, sha fce74394, LF, 5 fields each). Their previous answers equal b1/c2r/d/rows.tsv L218 ('2') and L38178 byte for byte. rows.tsv is 8132854a with 111716 rows, and c2r allow-prev.txt is ee331cb6. Each new answer fits the admit-v13.tsv glob at L2259 (exact:1) and L2149 (match (divergence no longer holds)|*). Steps and key prefixes pass load_allow's checks (check-step-v13.py L574-602).",
          "pass": true
        },
        {
          "name": "Predicted SUMMARYs against c2r",
          "result": "c2r summaries:\n- a: stop=0 note=1376\n- b: stop=0 note=702\n- c: stop=0 note=0 (7552 rows)\n- d: stop=0 note=159\n- e: 694, 2102 and 5924 rows, note 0\nThe 3a predictions are a 1374, b 700, c 0, and d 156 = 152 + 2 + 2. Step d's stop=58 is 29x2, and stop=70 adds the six x2, as F-17 states. The B-1 probes are INFO rows at c2r/d (L209, L231), so they are not in the note count.",
          "pass": true
        },
        {
          "name": "4.3 observed answers and EXPECT counts",
          "result": "b1/c2r/d/snippets outputs read:\n- 3a-10: function|object\n- 3a-21: param|object\n- 3a-38: undefined\n- 3a-41: object|object\n- 3a-44: undefined|undefined\n- 3a-48 and 3a-49: 1:1\n- 3b-10: 6:function:true:function:function\n- c3b3-09: 2:2:1\nIn snippets-3a/expected.tsv, six of the seven are EXPECT and 3a-49 is DIAG. design-3b L536 gives c3b3-09's 3a column as 2:?:?.",
          "pass": true
        },
        {
          "name": "F-1 to F-17 fixes present",
          "result": "Each fix is present in the sections that section 9 names:\n- A-1 is corrected, and SP-1 gets its not-taken (a).\n- A-4 states the strict-first tests are redundant for the three sloppy-only facts.\n- The SI-4 reason is suspended.\n- A-2's risk is closed.\n- The S-3 (a) comment row and the two design-2 pointer rows are added.\n- Q-155-75's Seen and Q-155-76 (c3b3-09) are updated.\n- 'Six of the seven' is fixed.\n- SP-23 to SP-26 are added.\n- A-7 is narrowed.\nF-1 is fixed except for the gaps V-1 and V-2.",
          "pass": true
        },
        {
          "name": "No owner-reserved point decided",
          "result": "Q-155-74 to Q-155-77 are drafted only. Readings made after the runs were seen are left to Q-155-74 and Q-155-76, nothing outside the compiler folder is changed, and no step's comparison changes. SP-1 (a) and SP-25 (c) are marked as the owner's, not taken.",
          "pass": true
        }
      ],
      "problems": [
        "V-1 (code soundness, should-fix; a gap in F-1's fix): A-14's 'None: it skips, in place of ParameterNamesContain (L805)' moves behaviour on the newly declared switch path. CreateSwitchFunctionInitializer (C/Statements/FastCompiler.VisitSwitchStatement.cs L104-113, L410-424) calls AppendAnnexBOuterBindingAssignments for generator and async case-body declarations too, because it has no Generator/Async gate (FastCompiler.cs L657, L734 and L766 have one). F/SemanticModel.cs L583-597 gives a generator or async block function a null alias, so it gets kind None. At the base, `function f(){ switch(0){ case 0: function* arguments(){} } return typeof arguments; }` takes L803, finds ParameterNamesContain false, materialises, and copies out through GetAnnexBOuterBinding, giving 'function'. Under A-14 it skips and gives 'object'. In a simple arrow, the base's copy-out also runs and A-14 skips it. The move is neither stated nor predicted, and A-14 says 'The mapping is design-3a 3.5 items 3 and 4, unchanged', although item 4 reads no alias as '(a parameter named arguments)'. Under (xli)(4), filling it in at mk-tree would be a behaviour the design does not state.",
        "V-2 (code soundness, nit): A-14's four-way mapping (BlockFunctionAlias with a holder, Arguments, VarOrFunction, None) leaves out BlockFunctionAlias with holder offset -1. That is a block function `arguments` whose 59b variable scope is the program's or eval code's top level. Today it reaches the copy-out with scope.Top.Function == null and takes L828-847 (DeclareGlobalAnnexBFunction or the eval var binding). The text should say that this case keeps the base's copy-out, so that 53b's test replaces L803 only where a function is being compiled.",
        "V-3 (inference, nit): the fixer's open [inference] can be narrowed on reading. VisitSwitchStatement L41-72 makes only a switch-scoped binding, or the eval root's at eval code's top level. The function-scope var for a plain case-body declaration comes from the bridge's AnnexBFunctionNames (P/Bridge/BridgeScopes.cs L27-32, L199-206), which VisitBlock L31-49 consumes, and design-3a 3.5 item 3's VisitBlock change already covers that. So 3.2's 'nothing else' for VisitSwitchStatement.cs looks right. Not traced to the end: whether BridgeScopes counts a case block as a 'nested block'."
      ],
      "session_points": [
        "SP-1 Where the walk gets the tree. Recommended: declare C/Syntax/FastCompiler.Parse.cs. ParseProgram gains an optional mapResolutions and a third element of an internal nested type, the constructor deconstructs three names with mapResolutions:true in both branches, and ParseEvalCode is unchanged. Not taken: (a) the walk in the constructor over model.Scopes[0].Node, which reads 74a differently and so is the owner's; (b) a second parse; (c) a Frontend member.",
        "SP-2 Where the walk runs. Recommended: inside the OnParseThread lambda after Build; only compact facts leave, and a throw keeps its type across the hop (CompilationStack L347-352, L322). Not taken: an iterative walk in the constructor over the model's node.",
        "SP-3 Holder facts. Recommended: four get-only fields on FunctionParameterFacts, copied in MapFunctionFacts. Not taken: a second map (a second miss and collision path), or renaming the class (churn).",
        "SP-4 Strict-first guard. Recommended: keep the tests as an ordering guard and for DirectEvalOrWithWithin read alone; they are redundant for the three sloppy-only facts. Not taken: dropping them.",
        "SP-5 Retention comments. Recommended: reword FastCompiler L85-96 and L185-187 and ModelFacts L27-30 in 3a. Not taken: a later cleanup, which leaves untrue comments in files 3a changes.",
        "SP-6 Route placement. Recommended: after VisitIdentifier L338-339 and before L350, with no field-initialiser case. Not taken: an explicit inMemberInitializer test, which would be dead code.",
        "SP-7 R-3a-3 and RUN compiles. Recommended: widen only the eval-top-level clause (L369-372) to name RUN compiles, with no prediction. Not taken: leaving the text at direct eval code and recording RUN compiles as a reading.",
        "SP-8 3.4's reason. Recommended: restate it as the library's records route and name 115a. Not taken: the stale IsRestrictedDeclaration reason.",
        "SP-9 ParameterNamesContain. Recommended: delete it if it is left unread (predicted unread under A-14). Not taken: keeping it unread (S-3's kind).",
        "SP-10 Key evidence. Recommended: cite the two maps' runs, keep risk 1 for identifier keys, and add no probe. Not taken: a new key probe, which is the owner's.",
        "SP-11 S-3 (a)/(b). Recommended: 3a deletes ParserOptions, its presets and comment, parserOptions, and CompileEvalRequestFor. Not taken: a later cleanup commit.",
        "SP-12 Carried, not taken by 3a: EvalOptions, CaptureDirectEvalPrivateNames, ForLoopPreparation L17, SI-3 (b), the jump fallbacks, and Execute's binding parameters. Recommended: assign them to 3b, PN1's commit, TargetOf's commit, Execute's commit or a later cleanup. Not taken: (a) declaring DirectEvalSupport.cs or ForLoopPreparation.cs for one line each; (b) deleting CaptureDirectEvalPrivateNames alone.",
        "SP-13 SI-3 (a). Recommended: reword FastCompiler L174-180 in note 2 section 4's words. Not taken: a later cleanup.",
        "SP-14 FF1's forward reference. Recommended: keep HasUseStrictDirective and record the reference as FF1's. Not taken: reading FunctionFacts.IsStrict in 3a.",
        "SP-15 115a's forms. Recommended: record them as a reading only. Not taken: drafting snippets now, which would be a new step-d input and so the owner's.",
        "SP-16 ff2-arrow-destructured. Recommended: predict it unmoved. Not taken: leaving it unpredicted.",
        "SP-17 Retake after Q-155-7. Recommended: a new allow file at a new commit folder. Not taken: appending rows after the runs are seen.",
        "SP-18 Filing the allow copy. Recommended: file the two data lines (fce74394) at b1/c3a/allow-prev.txt, listed before c3a-a, and read 'b1/c2/d' as b1/c2r/d. Not taken: filing the draft with its header.",
        "SP-19 3a's development expected file. Recommended: a new path holding 110a's rows (ba-arrow-non-simple-after EXPECT again) and 3a's 51 rows, with the five contested rows waiting on Q-155-74. Not taken: including 3b's rows as DIAG.",
        "SP-20 Compile-check budget. Recommended: (xli)(1)'s form, c3a-compile-<k> up to six, with a seventh a stop to the session. Not taken: one compile check folded into each development build.",
        "SP-21 Staging. Recommended: RB-6b (candidate, checks, code review) and then RB-6c (allow file and gated steps). Not taken: one stage with no code review.",
        "SP-22 Review of the amendment. Recommended: lenses, a fixer and a verifier, with the text hashed and filed before mk-tree. Not taken: going to RB-6b on the readers' word alone.",
        "SP-23 design-3a's three program-scope statements. Recommended: suspend them until Q-155-74, so RB-6b's program-scope M2 and M4 code waits. Not taken: keeping them in force with the contradicting code only recorded.",
        "SP-24 Naming. Recommended: write 114a's sweep item as 114a-M4 everywhere. Not taken: plain 'M4', disambiguated at each use.",
        "SP-25 53b's alias at lowering time. Recommended: kind and holder offset as two FF2 fields, and a required declaration parameter from all four callers (VisitSwitchStatement.cs declared). Not taken: (a) a separate map; (b) an optional parameter with VisitSwitchStatement.cs undeclared; (c) keeping ParameterNamesContain, which is the owner's and not offered.",
        "SP-26 Commit 2's unspent checks. Recommended: they do not carry to 3a. Not taken: carrying 4 compile checks and 1 development check into 3a's budget.",
        "V-1 (new, verifier) The switch-case generator/async `arguments` under A-14's None kind. Recommended: state in A-14 that None skips only for a non-generator, non-async declaration, and that a generator or async one (reachable only through CreateSwitchFunctionInitializer, which has no gate) keeps the base's copy-out. That makes no move outside 3a's rows, keeps 'the mapping is design-3a 3.5 items 3-4, unchanged' true, and leaves VisitSwitchStatement.cs at one argument. Not taken: take the edition's answer, skipping there, and state it as a designed move with a paper scan of the gated inputs for that shape and a prediction by row.",
        "V-2 (new, verifier) BlockFunctionAlias with holder offset -1 (the variable scope is the program's or eval code's). Recommended: add a fifth line to A-14's mapping: it keeps the base's copy-out (L821-847: DeclareGlobalAnnexBFunction or the eval var binding), so 53b's test replaces L803 only where scope.Top.Function is not null. Not taken: leave it implicit, which risks a reading at mk-tree under (xli)(4).",
        "V-3 (new, verifier) The fixer's open inference about switch hoisting. Recommended: narrow it in A-14. The switch path makes only a switch-scoped binding (L41-72), and the function-scope var for a case-body declaration comes from BridgeScopes' AnnexBFunctionNames through VisitBlock L31-49, which item 3 already changes. RB-6b's review confirms that BridgeScopes counts a case block as a nested block. Not taken: leave the [inference] as written."
      ],
      "owner_questions": [
        {
          "id": "Q-155-74",
          "seen": "In b1/c2r/d and $REF/d, 3a-10, -21, -38, -41, -44, -48 and -49 print other answers than design-3a inferred for commit 2: function|object, param|object, undefined, object|object, undefined|undefined, 1:1 and 1:1. All seven equal $REF, so commit 2 moved none. VisitIdentifier L426 (with L478-521) materialises a Script's own top-level `arguments`, against design-3a 3.3, 3.5 item 2 and R-3a-3. Six of the seven are EXPECT rows; 3a-49 is DIAG. For five of them (all but 3a-44, whose designed move to number|function stands), 3a's development check would read a value equal to a disproved commit-2 inference. Readers: I-38, I-39, predictions section 7. Why it is the owner's: these are readings made after the runs were seen.",
          "question": "design-3a inferred on paper what commit 2 prints for its 51 snippets. For seven (3a-10, -21, -38, -41, -44, -48, -49) the reference and commit 2 printed something else; commit 2 moved none. For 3a-10 and 3a-21 the code explains it: a script's own top-level `arguments` gets an arguments object (VisitIdentifier.cs L426), against design-3a's premise for holders at program scope. Six of the seven are EXPECT rows. For five of them (all but 3a-44, whose designed move to number|function stands), the development check reads a value equal to a disproved commit-2 inference. Before 3a's first development check, how should 3a's predictions for them be set?",
          "options": [
            "Dated re-derivation first (Recommended): a second dated amendment to design-3a, reviewed (lenses, fixer, verifier) and hashed before mk-tree. It records the seven as failed paper inferences (110a's pattern), re-traces 3.3's program-scope paragraph, 3.5 item 2 and R-3a-3 against VisitIdentifier L426 (and 3.3's premise for 3a-48 and -49), and re-derives each 3a answer. The development expected file at a new path takes the re-derived values; snippets-3a/expected.tsv is not edited; step d and the allow file are unchanged. Cost: one paper stage before RB-6b; the new predictions are made with the runs in view; if the re-trace changes M2 or M4 at program scope, those mechanisms are reviewed again.",
            "DIAG for 3a's development checks: a dated text and a corrected expected file at a new path mark the five EXPECT rows DIAG (recorded only), with no re-derivation; step d still stops on any move. Cost: the development checks stop checking five M2/M4 shapes, 3a's answer for them is first seen at step d, and R-3a-3 keeps a premise the code contradicts.",
            "Keep design-3a as written: the development check reads the five at design-3a's values; a row 3a leaves at the base answer is NOT CLEAN, and after three checks it becomes Q-155-39. Cost: likely spends development checks, and the case comes back to the owner anyway."
          ],
          "blocks": "3a's development expected file (SP-19) and c3a-dev1. RB-6b's M2 and M4 code at program scope (3.3's program-scope paragraph, 3.5 item 2, R-3a-3's program-scope clause), which A-11 and SP-23 suspend. Under option 1, also 3a's mk-tree if the re-trace changes the design ((xli)(4)). It does not block M1, M3, M5, or M2 and M4 inside functions and arrows, on paper."
        },
        {
          "id": "Q-155-75",
          "seen": "114a: 'M4 recorded as a residual for commit 3's design (which takes the parse goal)'; its not-taken options include 'Parse with their own goal'. design-3a's rows take no parse goal, and RB-2c's design-3b names none (CR-01). At R1, FastCompiler.cs L192-204, a 3a file, parses every compile under the eval flag with the Eval goal, ahead of options.IsModule. Reach: test/language/expressions/dynamic-import/usage-from-eval.js only, with no gated input. SI-4 (RT/JSCode.cs L49-58, a code cache keyed without the goal) is recorded beside it. Readers: I-35, CR-01. Why it is the owner's: how 114a's 'commit 3's design (which takes the parse goal)' is read when no commit-3 design takes it.",
          "question": "Answer 114a recorded M4 (a module body compiled while eval code runs is parsed with the Eval goal, so the module-only refusals the deleted check made are not made) as a residual 'for commit 3's design (which takes the parse goal)'. Neither 3a's design nor 3b's takes the parse goal, though the line is in a file 3a changes (FastCompiler.cs L192-204). No gated input reaches it. Where should M4 go?",
          "options": [
            "Record in 3a, assign to the goal's commit (Recommended): 3a's amendment names 114a-M4, with SI-4 beside it, its anchors and its reach, as carried and not taken by 3a. Both go to the first 3x commit whose rows read the compile's goal; 3b's reconciliation states whether that is 3b. No goal change in 3a. Cost: M4 stays open past 3a, with no gated input reaching it.",
            "Fix the goal in 3a: 3a parses a module body with the Module goal even under the eval flag (L202-204), with a paper scan and predictions by row against commit 2's records before mk-tree. This is limited to the module body and differs from 114a's not-taken 'Parse with their own goal', which was offered for commit 2, though it is close to it. Cost: a parse-outcome change outside 3a's rows, new predictions and possibly allow rows, and another review.",
            "Outside the commit-3 series: M4 and SI-4 are recorded for later work after SJL-15.5. Cost: it reads 114a narrowly, and M4 stays a known residual for longer."
          ],
          "blocks": "Nothing of 3a under option 1. Under option 2, 3a's design and mk-tree. To be asked together with Q-155-74, before RB-6b."
        },
        {
          "id": "Q-155-76",
          "seen": "c2r/d L318 and $REF print 6:function:true:function:function for 3b-10-alias-update-delete-under-function-eval, while design-3b's '3a (previous)' column reads 5:number:false:number:number (an inference). design-3a names no mechanism for `f++` or `delete f` of a Script alias in a function whose own eval declares `var f`. c3b3-09-alias-read-in-later-eval-diag printed 2:2:1 at c2r and $REF. design-3b left its fields 2 and 3 unpredicted (R-3b-12; its L536 3a column is 2:?:?), and field 1, the control, is predicted unmoved. Reader: predictions O-2. Why it is the owner's: a reading made after the runs were seen, which would set 3a's prediction for a 3b snippet.",
          "question": "design-3b's column for what snippet 3b-10 prints at 3a (5:number:false:number:number) is contradicted by what the reference and commit 2 printed (6:function:true:function:function). design-3a has no mechanism that reaches the snippet. Snippet c3b3-09's last two fields (2:1 observed) were left unpredicted by 3b's design. How should 3b-10, and c3b3-09's last two fields, be read at 3a and in 3b's design?",
          "options": [
            "Failed 3b inference; unmoved at 3a (Recommended): recorded as a failed inference of design-3b's base reading. At 3a, 3b-10 is predicted unmoved at commit 2's answer, with no row, and c3b3-09's fields 2 and 3 stay unpredicted. 3b's reconciliation re-derives its column, with c3b3-09's fields. Cost: a reading made after a run was seen stands as 3a's prediction for 3b-10; a move at 3a still stops at d.",
            "Unpredicted at 3a: no 3a statement for 3b-10 or for c3b3-09's fields 2 and 3; a move stops at d anyway, and 3b's reconciliation handles it. Cost: 3a's step-d count holds one unpredicted snippet and two unpredicted fields.",
            "design-3b's column as 3a's prediction: an away move is predicted at 3a for 3b-10, and c3b3-09's fields 2 and 3 stay unpredicted. Cost: it contradicts design-3a, which has no mechanism that reaches the snippet."
          ],
          "blocks": "Nothing of 3a's checks (3b's snippets have no rows in 3a's expected file, SP-19). It blocks 3b's reconciliation and may wait for it."
        },
        {
          "id": "Q-155-77",
          "seen": "Five comments outside the compiler folder name SyntaxValidation, which commit 2 deleted: Broiler.JS/Broiler.JavaScript.Ast/AstVariableDeclaration.cs L20, Broiler.JS/Broiler.JavaScript.Ast/AstMapVisitor.cs L24, Broiler.JS/Broiler.JavaScript.Parser/Bridge/BridgeTokens.cs L29, Broiler.JS/Broiler.JavaScript.Portable.Compiler/PortableCompiler.cs L18 and Broiler.JS/Broiler.JavaScript.Integration.Tests/Issue695Tests.cs L33. Ruling (xlii) S-4 sends them to 'commit 3 or a later cleanup', and 77a and 103a say 'no change outside the compiler folder now'. Readers: I-37, CR-06. Why it is the owner's: a change outside the compiler folder.",
          "question": "Five comments outside the compiler folder (Ast, Parser bridge, Portable compiler, one integration test) still name SyntaxValidation, which commit 2 deleted. Answers 77a and 103a keep 3a inside the compiler folder. When may these comments be corrected?",
          "options": [
            "A later comment-only cleanup, asked then (Recommended): 3a and 3b leave them, and 3a's carried list names them; a comment-only cleanup after the commit-3 series is proposed with its own design and checks. Cost: the stale comments remain through the 3x commits.",
            "In 3b, comment only: 3b's paths are widened to the five files, comment only. Cost: it takes 3b outside the compiler folder for text.",
            "Leave them: recorded as history. Cost: comments that mislead readers of the code."
          ],
          "blocks": "Nothing of 3a's or 3b's checks."
        }
      ],
      "ready_for_rb6": false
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
      "agentId": "ae1eb432386a47bbc",
      "model": "<model>-5-5",
      "state": "done",
      "startedAt": 1797252107792,
      "queuedAt": 1797252107789,
      "attempt": 1,
      "lastToolName": "StructuredOutput",
      "lastToolSummary": "I compared design-3a (sections 3.1 to 3.7) and every file:l…",
      "promptPreview": "SJL-15.5 B-1 redo, stage RB-6a (paper only): commit 3a's design reconciled with the code as it now stands. NOTHING RUNS: no build, launch, dotnet, node, v13 script run, commit, push or fetch; read-only git (GIT_OPTIONAL_LOCKS=0) on /home/user/js-sjl155 and /home/user/broiler.js. READ FIRST: the records /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/common-rules-1118-reconstructed.md (answers 74…",
      "promptFramed": true,
      "lastProgressAt": 1797252865153,
      "tokens": 332022,
      "toolCalls": 57,
      "durationMs": 757361,
      "resultPreview": "{\"summary\":\"I compared design-3a (sections 3.1 to 3.7) and every file:line in code-map-3a against R1 (c1874347). Nothing ran except read-only git and a short line-comparison script over saved copies of the changed files. design-3a is untouched; all 66 files in its MANIFEST still check OK.\\n\\n**Overall:**\\n- **Library unchanged.** Nothing under Broiler.ECMAScript changed between 783e5759 and R1, so…"
    },
    {
      "type": "workflow_agent",
      "index": 2,
      "label": "read:commits-to-design",
      "phaseIndex": 1,
      "phaseTitle": "Read",
      "agentId": "ac8413abf96e37d3f",
      "model": "<model>-5-5",
      "state": "done",
      "startedAt": 1797252107792,
      "queuedAt": 1797252107789,
      "attempt": 1,
      "lastToolName": "StructuredOutput",
      "lastToolSummary": "I walked commits 1, 1a and 2 against design-3a. Nothing was…",
      "promptPreview": "SJL-15.5 B-1 redo, stage RB-6a (paper only): commit 3a's design reconciled with the code as it now stands. NOTHING RUNS: no build, launch, dotnet, node, v13 script run, commit, push or fetch; read-only git (GIT_OPTIONAL_LOCKS=0) on /home/user/js-sjl155 and /home/user/broiler.js. READ FIRST: the records /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/common-rules-1118-reconstructed.md (answers 74…",
      "promptFramed": true,
      "lastProgressAt": 1797252797796,
      "tokens": 323699,
      "toolCalls": 58,
      "durationMs": 689151,
      "resultPreview": "{\"items\":[{\"id\":\"CD-01\",\"design_ref\":\"design-3a 3.1 file list; 3.2 sketch MapResolutions(ProgramNode tree, SemanticModel model); 74a 'typed walk from ParseResult.Tree'\",\"at_783e5759\":\"C/FastCompiler.cs L192-198: SharedSyntaxBridge.Parse with the model off; Parse.cs absent\",\"at_r1\":\"C/Syntax/FastCompiler.Parse.cs L32-60: ParseProgram runs SyntaxParser.Parse inside SyntaxThread.OnParseThread (L49), …"
    },
    {
      "type": "workflow_agent",
      "index": 3,
      "label": "predictions",
      "phaseIndex": 1,
      "phaseTitle": "Read",
      "agentId": "ae5a3af03b5544199",
      "model": "<model>-5-5",
      "state": "done",
      "startedAt": 1797252865163,
      "queuedAt": 1797252865160,
      "attempt": 1,
      "lastToolName": "StructuredOutput",
      "lastToolSummary": "Paper only: nothing was built, run, committed or fetched. d…",
      "promptPreview": "SJL-15.5 B-1 redo, stage RB-6a (paper only): commit 3a's design reconciled with the code as it now stands. NOTHING RUNS: no build, launch, dotnet, node, v13 script run, commit, push or fetch; read-only git (GIT_OPTIONAL_LOCKS=0) on /home/user/js-sjl155 and /home/user/broiler.js. READ FIRST: the records /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/common-rules-1118-reconstructed.md (answers 74…",
      "promptFramed": true,
      "lastProgressAt": 1797253589414,
      "tokens": 325629,
      "toolCalls": 67,
      "durationMs": 724251,
      "resultPreview": "{\"steps\":[{\"step\":\"a\",\"keys\":\"a|P|<id>|<variant> and a|K|<id>|<variant> (106963 each); answer outcome|type|message; judged against commit 2 by rows.\",\"design_prediction\":\"design-3a 7.1: no move against commit 2. 3a changes no parser and no early error; its new throws (walk gap, key collision, M2 consistency check, clause 1 outside clause 2, reason check) are predicted never to fire.\",\"against_comm…"
    },
    {
      "type": "workflow_agent",
      "index": 4,
      "label": "amend",
      "phaseIndex": 2,
      "phaseTitle": "Amend",
      "agentId": "a4d9aaf25d77858ab",
      "model": "<model>-5-5",
      "state": "done",
      "startedAt": 1797253589425,
      "queuedAt": 1797253589422,
      "attempt": 1,
      "lastToolName": "SubagentHandback",
      "lastToolSummary": "RB-6a amendment written (paper only; nothing built, run, co…",
      "promptPreview": "SJL-15.5 B-1 redo, stage RB-6a (paper only): commit 3a's design reconciled with the code as it now stands. NOTHING RUNS: no build, launch, dotnet, node, v13 script run, commit, push or fetch; read-only git (GIT_OPTIONAL_LOCKS=0) on /home/user/js-sjl155 and /home/user/broiler.js. READ FIRST: the records /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/common-rules-1118-reconstructed.md (answers 74…",
      "promptFramed": true,
      "lastProgressAt": 1797254109920,
      "tokens": 281610,
      "toolCalls": 42,
      "durationMs": 520494,
      "resultPreview": "RB-6a amendment written (paper only; nothing built, run, committed or fetched; read-only git with GIT_OPTIONAL_LOCKS=0). design-3a.md is untouched (1777c696), and all 66 entries of rb2b/MANIFEST.sha256 still check OK.\n\nFiles:\n- /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb6a/design-3a-amendment-2026-12-14.md (e6049b0f..., 608 lines)\n- /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s…"
    },
    {
      "type": "workflow_agent",
      "index": 5,
      "label": "review:code-soundness",
      "phaseIndex": 3,
      "phaseTitle": "Review",
      "agentId": "aaf48a375bd6ecd3a",
      "model": "<model>-5-5",
      "state": "done",
      "startedAt": 1797254109929,
      "queuedAt": 1797254109925,
      "attempt": 1,
      "lastToolName": "StructuredOutput",
      "lastToolSummary": "I checked every anchor against R1 c18743475f697970f1c541e59…",
      "promptPreview": "SJL-15.5 B-1 redo, stage RB-6a (paper only): commit 3a's design reconciled with the code as it now stands. NOTHING RUNS: no build, launch, dotnet, node, v13 script run, commit, push or fetch; read-only git (GIT_OPTIONAL_LOCKS=0) on /home/user/js-sjl155 and /home/user/broiler.js. READ FIRST: the records /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/common-rules-1118-reconstructed.md (answers 74…",
      "promptFramed": true,
      "lastProgressAt": 1797254597319,
      "tokens": 275954,
      "toolCalls": 64,
      "durationMs": 487389,
      "resultPreview": "{\"findings\":[{\"severity\":\"blocking\",\"file\":\"/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb6a/design-3a-amendment-2026-12-14.md\",\"summary\":\"53b's alias test (design-3a 3.5 item 4, A-9) needs a model answer at lowering time, and the amendment's closed list of compact facts does not carry it. As amended, M4 item 4 cannot be written without an undeclared map, which is a design deviation at …"
    },
    {
      "type": "workflow_agent",
      "index": 6,
      "label": "review:answers-and-predictions",
      "phaseIndex": 3,
      "phaseTitle": "Review",
      "agentId": "a7f323c37caab6c93",
      "model": "<model>-5-5",
      "state": "done",
      "startedAt": 1797254109930,
      "queuedAt": 1797254109925,
      "attempt": 1,
      "lastToolName": "StructuredOutput",
      "lastToolSummary": "Read-only review of /tmp/claude-0/s/800530948112/scratchpad…",
      "promptPreview": "SJL-15.5 B-1 redo, stage RB-6a (paper only): commit 3a's design reconciled with the code as it now stands. NOTHING RUNS: no build, launch, dotnet, node, v13 script run, commit, push or fetch; read-only git (GIT_OPTIONAL_LOCKS=0) on /home/user/js-sjl155 and /home/user/broiler.js. READ FIRST: the records /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/common-rules-1118-reconstructed.md (answers 74…",
      "promptFramed": true,
      "lastProgressAt": 1797254454332,
      "tokens": 195614,
      "toolCalls": 49,
      "durationMs": 343669,
      "resultPreview": "{\"findings\":[{\"severity\":\"should-fix\",\"file\":\"/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb6a/design-3a-amendment-2026-12-14.md\",\"summary\":\"Section 4.3 (L384) gives c3b3-09 a 3a prediction (\\\"predicted unmoved at their c2r rows [inference]\\\"). design-3b left fields 2 and 3 of c3b3-09 unpredicted, so that prediction is taken from the observed c2r/$REF answer 2:2:1. That is a reading mad…"
    },
    {
      "type": "workflow_agent",
      "index": 7,
      "label": "fixer",
      "phaseIndex": 4,
      "phaseTitle": "Fix",
      "agentId": "a4721072c468f76a9",
      "model": "<model>-5-5",
      "state": "done",
      "startedAt": 1797254597324,
      "queuedAt": 1797254597322,
      "attempt": 1,
      "lastToolName": "SubagentHandback",
      "lastToolSummary": "RB-6a fixer: all 17 findings hold against R1 c1874347 and t…",
      "promptPreview": "SJL-15.5 B-1 redo, stage RB-6a (paper only): commit 3a's design reconciled with the code as it now stands. NOTHING RUNS: no build, launch, dotnet, node, v13 script run, commit, push or fetch; read-only git (GIT_OPTIONAL_LOCKS=0) on /home/user/js-sjl155 and /home/user/broiler.js. READ FIRST: the records /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/common-rules-1118-reconstructed.md (answers 74…",
      "promptFramed": true,
      "lastProgressAt": 1797255048831,
      "tokens": 229243,
      "toolCalls": 74,
      "durationMs": 451507,
      "resultPreview": "RB-6a fixer: all 17 findings hold against R1 c1874347 and the records, and all 17 are fixed in the amendment. No owner-reserved point was decided. NEXT_Q stays Q-155-74, and Q-155-74 to Q-155-77 are drafted only. Nothing was built, run, committed or fetched. Git was used read-only with GIT_OPTIONAL_LOCKS=0.\n\nFiles (all under /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb6a/):\n- /tmp/cla…"
    },
    {
      "type": "workflow_agent",
      "index": 8,
      "label": "verifier",
      "phaseIndex": 5,
      "phaseTitle": "Verify",
      "agentId": "a461a029e843434b0",
      "model": "<model>-5-5",
      "state": "done",
      "startedAt": 1797255048837,
      "queuedAt": 1797255048835,
      "attempt": 1,
      "lastToolName": "StructuredOutput",
      "promptPreview": "SJL-15.5 B-1 redo, stage RB-6a (paper only): commit 3a's design reconciled with the code as it now stands. NOTHING RUNS: no build, launch, dotnet, node, v13 script run, commit, push or fetch; read-only git (GIT_OPTIONAL_LOCKS=0) on /home/user/js-sjl155 and /home/user/broiler.js. READ FIRST: the records /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/common-rules-1118-reconstructed.md (answers 74…",
      "promptFramed": true,
      "lastProgressAt": 1797255443061,
      "tokens": 223660,
      "toolCalls": 43,
      "durationMs": 394224,
      "resultPreview": "{\"ok\":false,\"checks\":[{\"name\":\"rb6a MANIFEST -c\",\"result\":\"MANIFEST.sha256 is 06159b7e. It has 36 entries and all 36 check OK. The amendment is a7f7e77b (780 lines), the pre-fix copy is e6049b0f, and allow-prev-3a.tsv is e0d478c3, unchanged.\",\"pass\":true},{\"name\":\"rb2b MANIFEST and design-3a unedited\",\"result\":\"Every rb2b/MANIFEST.sha256 entry checks OK, and design-3a.md is still 1777c696.\",\"pass\"…"
    }
  ],
  "totalTokens": 2187431,
  "totalToolCalls": 454
}