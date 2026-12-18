# SJL-15.5 B-1 redo, stage RB-2b: the design of commit 3a (a new text, written 2026-12-11)

## 0. What this text is [S]

- **Written on 2026-12-11** (stage RB-2b of the B-1 redo, paper only), under the owner's answers 87a to 99a, **after the
  lost B-1 runs were seen** (B-1r to B-1c2s, and the container loss of 2026-12-10/11). It is a **new dated text** that
  **re-derives** the design of SJL-15.5's commit 3a (the lost candidates of B-1c1, c3a2 (dev object `0f22f5c0`), c3a3
  and c3a4, committed at B-1 as `efc1ecee`) from the surviving records and the code at A-2's base. **It is not the lost
  `design-3a-74a.md` (`915e2baa`), fix plan (`464e071a`, A1, A2', A3), `fix-plan-03.md` (A4), patch 01, 02 or 03
  (`2faa974b`), brief or message, and must never be presented as one**: none of their text survives
  (`rb2b/facts-3a.md` section 14). Where it reaches the same mechanism as a lost text by the surviving words (patch
  03's "resolves the tail call inside the frame-pop try for holders with a direct eval or with within", 77a), it says
  so and cites the words, not the lost text.
- **Inputs.** `rb2b/facts-3a.md` (sha256 `30583f5b...`, every surviving fact of 3a, each quote checked) and
  `rb2b/code-map-3a.md` (`b58c84ea...`, the code 3a touches at `783e5759`); the records file
  `sjl-rest2/common-rules-1118-reconstructed.md` (`50d2412b...`: 74a, 76a, 77a, rules lines 399, 402, 410, 428 as
  surviving words; 87a-99a as original records); the re-plan draft's 3a row (`b1-replan-draft.md` L43, L62); the
  transcript extract (`5a3b4c3a...`; y04's program text and the diag descriptions at L1024, the y04-trace workflow at
  L1008-L1065); the recovered B-1c2r report (3a's step answers as the 3b baseline); the merged records at Broiler.JS
  `18345e2b` (`correspondence.tsv` rows RS1-RS4, FF3, FF5, AB1; `predeclared.md` sections 5-7, K1, K5, K14; the
  README's 59b; the 12-06 file's 53b); the redone commits 1 to 2 as `rb2a/design-1-1c.md` (now `15304225...`) and
  `rb2a/design-2.md` (now `97585647...`, as updated by RB-1b to answers 92a-99a) draft them; RB-1b's B-1 probe set
  as on disk at 2026-12-11T11:03Z (`s155/b1probes/manifest.tsv` `a5ef81c0...`); and code at Broiler.JS `783e5759`
  (equal to `18345e2b` outside `docs/` [checked 2026-12-11]). *Since read* [checked by RB-2b's fixer, 2026-12-11]:
  RB-1b's fixer rewrote `rb2a/design-1-1c.md` and `rb2a/design-2.md` at 11:32Z (now `76aa7388...` and `9575c0b5...`,
  `rb2a/MANIFEST.sha256` re-hashed at 11:35Z); the diff against the texts read (kept in `rb2a/work/pre-fix-rb1b/`)
  touches step-d wording, the warning rule and Q-155-57's note, nothing this design rests on. RB-1b's
  `s155/b1probes/snippets-1-2/` was rewritten at 11:30Z (`s12-blockargs.js` `6d33e3f1...`; `manifest.tsv` still
  `a5ef81c0...`).
- **Fix record.** Revised on 2026-12-11 by RB-2b's fixer after the three read-only lenses (records fidelity, design
  soundness, predictions); the pre-fix text is `rb2b/work/pre-fix/design-3a.md` (`be6fbc56...`). Section 12 lists each
  finding with its outcome; the review's scratch and scans are kept in `rb2b/work/review-evidence/`.
- **Tags.** `[code]`: read at `783e5759` by `git show` (paths: `C/` = `Broiler.JS/Broiler.JavaScript.Compiler/`, the
  compiler folder; `E/` engine, `RT/` runtime, `L/` LinqExpressions, `B/` BuiltIns, `P/` Parser, `F/`
  `Broiler.ECMAScript/Broiler.ECMAScript.Frontend/`, `X/` ExpressionCompiler, as `code-map-3a.md` section 0).
  `[RECORDED]`: a surviving record's answer (cited). `[scan]`: this stage's population scan
  (`rb2b/work/design3a/scan3a.js`, node v22's bundled acorn, over the pinned test262 tar `f58ce791...` extracted
  under `rb2b/work/design3a/t262/`). `[oracle]`: node v22.23.5 (`rb2b/work/design3a/run-node.js`,
  `gen_probes3a.py`). `[spec]`: this design's trace of ECMA-262 (the clause named), the edition column. `[inference]`:
  this design's reading, deciding nothing. `[open]`: not settled on paper; left to the review or the development check
  named. `[LOST]`: existed, no surviving text. `[S]`: a session point with its alternative not taken.
- **Status.** A draft for the RB-2 review (three read-only lenses, a fixer, an independent verifier) under 87a. No
  candidate exists; nothing here was built or run but node v22 and the scans under `rb2b/work/design3a/`. Owner-reserved
  points are drafted as questions in section 10, labelled `Q-155-57+ (RB-2b, provisional number) #1` to `#3` (NEXT_Q =
  Q-155-57; RB-1b has drafted its own `Q-155-57` for the held B-1 probes, `s155/b1probes/held-q155-57/`, so the
  session gives the final numbers when it asks). Nothing here is asked, admitted or decided.

## 1. What binds commit 3a

**The route (74a, rules line 394; carries as its surviving words read, 88a)**: "Read Resolve via compiler walk": "3a
gets a typed walk from ParseResult.Tree inside the compiler folder plus the offset map (throwing on collision);
Resolve's Dynamic/SloppyDirectEval answer selects dev8's eval-shadow lowering; a new lowering for the block-function
`arguments` binding. No Frontend change, no v11 mk-tree, no publication. ... any remaining move is Q-155-7." Its
premise: `SemanticModel.Resolve(Identifier)` answers "arrow `arguments` under its own sloppy direct eval
Dynamic/SloppyDirectEval, block function named `arguments` Dynamic/BlockFunction, every other block-function alias
Static" [`facts-3a.md` section 3; the model's lookup rules at `F/SemanticModel.cs` L1101-1235 give exactly these,
`code-map-3a.md` 2.2].

**53b** (commit 3's alias test: "read the model's answer": `alias.Kind == BindingKind.Arguments`, not the name and
node-kind test) and **59b** (AB1's alias variable scope by "the draft's own walk over the model's public scopes (kind,
parent; scope-kind filter)", "recorded in the cut-over record as a composition of public answers") [`facts-3a.md` 2.1].

**76a** (y04 at c3a2 `object:function`; commit 2 `undefined:function`; "design and edition function:function"; "If
there is a fix inside the compiler folder, it gets reviewed and 3a is retaken ... If the fix would have to go outside
the compiler folder, it comes back to the owner") and **77a** (y04's cause: "a script-host tail call pops the RS2
holder's frame before the callee runs"; patch 03 "one CMP file, resolves the tail call inside the frame-pop try for
holders with a direct eval or with within"; "Record the three shapes as known wrong answers that go to Q-155-7 at step
d. Write the engine fixes down for 3b or later engine work; no change outside the compiler folder now"; not taken: "Add
escape fix, then retake", "Allow an engine fix") [`facts-3a.md` sections 5, 6].

**The session readings under 74a/76a** (rules lines 399, 402, 410; surviving words): R-4 "run the candidate, then draft
Q-155-7 from the real answers. Not taken: asking the owner to pre-admit the predicted moves"; F9-R "Q-155-7's draft
must list every known residual by name, with its D2 snippet answers"; "Residuals R-3 (e), X3-K and X3-N accepted for 3b
as recorded latent away moves (snippets c3a2-16 to c3a2-18 ...)". Rules line 428: "The recorded away residuals (RS2
escape, X3-K both forms, program-scope walk, R-3 (e), X3-N) and X4 stay residuals for 3b or later engine work under
77a". **Lost and not applied (88a):** 75a, 78a, 78b, the 2026-12-09 list.

**After the loss**: 89a (window 1 not taken at step d; step d keeps the engine vectors, the bundle's probes and new B-1
probes and snippets written and hashed before any run), 90a (step c: a fail-then-pass taking is host timing for 3a; both
failing stops), 94a (snippets hashed before RB-4 run in the development checks and at each step d, the reference's
included; "a snippet a commit is designed to move stops that step and comes to the owner as Q-155-7 (the list names no
snippet)"), 95a (K14-shaped and dynamic-function B-1 probes from the merged words alone, node v22's answers, "each
expected not to move"), 97a (branch at `783e5759`, main merged after commit 2, R1 on top; so 3a sits over R1), 98a (a
move against the previous commit is allowed only when its new answer is admitted against the reference and the
reviewed design predicted it, in an allow file written before the commit's first gated step), 99a (B-1 probes read
against their manifest, MATCH or DIFF; a DIFF stops; a move that matches is recorded).

**The merged list's entries 3a reaches** [`facts-3a.md` 2.3, 2.4]: FF5 "C1 FF5 (C1T:21): V015 2 -> 1; parts A, D, E"
(probe V015 and vector `semantics/scopes/ff5/0004`, listed moves); K14 "The block-function `arguments` family ... on
Broiler.JS's compiler | **no row**; expected no move"; K5 "`(eval)(...)` as a direct call | no row beyond FF5's arrow";
K1 "AB1: an arrow's parameter, an arrow with non-simple parameters, a later lexical declaration; test262
`annexB/language/global-code/script-decl-lex-collision.js` fails at W2's base (`SL:4314-4325`) | **no row** (`C1T` has
no AB1 row)" (predeclared.md section 7 at `18345e2b`, verbatim); RS1-RS4 "no move". The list's rule: "A move under a K
marked **no row** stops the step and is reported; it is conditional owner question Q-155-7".

## 2. The rows 3a implements, and what it leaves

Reading (s) lets commit 3 be made as consecutive commits 3a, 3b, ..., "one row family each"; the records give 3a "RS2
'arguments' bindings for block functions named arguments, arrow eval shadows, rule (b) eval registration, with
lowering" (transcript L1023), 59b's AB1 walk, and R2's README gives "the rest of RS2, RS1 and RS3" to 3b
[`facts-3a.md` 2.2]. **Session point D-3a-1 [S]**, taken here:

| Row (COL) | What 3a takes | Model members read | Lowering sites [code] | Expected at 3a |
|---|---|---|---|---|
| **RS2** (:51) | the Dynamic answers with reason **SloppyDirectEval** (functions and arrows) and **BlockFunction**, and their `DynamicScopes` entries | `Resolve(Identifier)`, `Resolve(BindingIdentifier)`, `Resolution.Kind/Reason/DynamicScopes/Fallback`, `DynamicReason`, `Scope.Kind/Node` (compacted, 3.2) | `VisitIdentifier.cs` L22-131, L336-432; `CreateFunction.cs` L327-338, L418-424, L469-480; `FastCompiler.cs` L651-836; `VisitBlock.cs` L28-49 | field 5 "no move" holds for V018, V019 and the RS2 vectors; K14's family moves (section 7) |
| **FF5** (:48), the arrow's part | the eval-shadow boundary and the eval's variable scope from `EnvironmentFacts.DirectEvalInParameters/DirectEvalInBody` per function **and arrow** ("rule (b)", 3.4) | `EnvironmentOf(node)`, carried in commit 2's per-function map | `CreateFunction.cs` L327-338; `VisitCallExpression.cs` L148-151 | **V015 `2` -> `1`; vector `scopes/ff5/0004` classified divergence -> match** (C1 FF5, listed); K5 unmoved |
| **AB1** (:43), the `arguments` alias only | 53b's test `alias.Kind == BindingKind.Arguments` and 59b's walk for the alias's variable scope | `AnnexBAlias(Declaration)`, `ScopeOf`, `ParentOf`, `Scope.Kind` | `FastCompiler.cs` L790-799; `VisitBlock.cs` L28-49 (the pending Annex B names) | no move for every other alias (they keep `AnnexBFunctionNames`; AB1's rest is a later 3x commit's); **K1's form "an arrow with non-simple parameters" moves for the name `arguments`** (3.5 item 3; 7.4), K1's other forms unmoved |
| **K14** (no row) | the new lowering of the block-function `arguments` binding (74a) | as RS2 | as RS2 | **moves toward the edition** (section 7); owner point #1 |

**Left to later commits** [S]: RS1's `GetVariable` half (`TryGetStaticIdentifierVariable`'s scope walk stays the
storage route; R2's 3b), RS2's `With` entries (the `with` lowering stays the run-time lookup, `VisitWithStatement.cs`;
3b), RS3 (3b), FF3's materialisation (`MaterializeArgumentsBinding` stays; 3a only adds the created binding), NE1 (the
2026-12-07 draft's `namedEvaluationNameByOffset` map, review item 2-4, is not taken: no 3a lowering needs it, and the
map would add a second offset key family to review), every other AB1 alias. *Not taken:* (a) RS2 whole, `With`
included, at 3a (R2's records give its rest to 3b; the `with` paths are where the lost 3b's moves lay, 79a); (b) NE1 at
3a (the draft of 2026-12-07; [inference] the committed `efc1ecee` may not have carried it, [LOST]).

59b's record ("recorded in the cut-over record as a composition of public answers") is written in **R2's** README note
when R2 is made (its record of 3a), quoting 59b and naming `DeclarationsWalk.AnnexBVarScope` (`F/DeclarationsWalk.cs`
L910) as the internal walk the compiler's walk re-composes [S]; *not taken:* a comment in code alone.

## 3. The change

### 3.1 Files (declared for the path guard; all inside the compiler folder)

| File | Change |
|---|---|
| `C/Syntax/SharedTreeWalk.cs` | **new**: the typed walk over `ParseResult.Tree` (3.2) |
| `C/Syntax/FastCompiler.Resolutions.cs` | **new**: `MapResolutions`, `ReferenceFacts`, `HolderFacts`, `ReferenceFactsOf`, `HolderFactsOf`, `ArgumentsAliasVarScopeOf` (59b's walk) |
| `C/Syntax/FastCompiler.ModelFacts.cs` | commit 2's per-function map carries three `EnvironmentFacts` fields per function and arrow: `DirectEvalInParameters`, `DirectEvalInBody`, `DirectEvalOrWithWithin` (3.2) |
| `C/FastCompiler.cs` | the constructor builds the reference map beside commits 1-2's maps, before the model is dropped; `VisitRuntimeFunctionDeclaration` (L682-700) and `AppendAnnexBOuterBindingAssignments` (L763-836) set a holder's created binding (3.5) and read 53b's alias test |
| `C/Declarations/FastCompiler.CreateFunction.cs` | the eval-shadow boundary from the model (L327-338); the holder's created binding made after the parameters, in the body scope, and registered with the eval shadows (L418-424); the frame-held tail call (L469-480, 3.6) |
| `C/Expressions/FastCompiler.VisitIdentifier.cs` | `TryResolveEvalShadow` gated by the reference's answer (L22-131); the `arguments` branch routes an arrow's Dynamic answer, BlockFunction through the holder's binding and SloppyDirectEval through the eval shadow, before the base's routes (L336-432; 3.3) |
| `C/Expressions/FastCompiler.VisitAssignmentExpression.cs` | an assignment to `arguments` with a BlockFunction answer writes through the holder's binding (the captured-reference path L368-436 already writes an eval shadow; [open] whether it needs more than the reference's answer passed in) |
| `C/Expressions/FastCompiler.VisitCallExpression.cs` | rule (b): an arrow's sloppy direct eval declares into the arrow's own frame (L148-151) |
| `C/Statements/FastCompiler.VisitBlock.cs` | a holder arrow's pending Annex B name `arguments` makes no var binding (L31-49) |
| `C/Scope/FastFunctionScope.cs` | `CreateCreatedArguments(outer, outerIsGlobal)`, a sibling of `CreateEvalShadow` (L1037-1066) |

No Frontend, Parser, engine, runtime, builder, test or project file changes (74a: "No Frontend change"; 77a: "no change
outside the compiler folder now"). The project reference to the Frontend is commit 1's (`design-1-1c.md` 3.1). The
runtime type `EvalShadowVariable` (`RT/EvalShadowVariable.cs`) and its builder (`L/EvalShadowBuilder.cs`) are used as
they are.

### 3.2 M1: the typed walk and the offset map (74a)

**The walk** [S]. The tree has 83 public sealed node classes and no public child list (`SyntaxNode.AddChildren` is
internal, `F/SyntaxTree.cs` L328 [code]; `code-map-3a.md` 2.1), so the walk is a `switch` over the node types reading
their public child properties, in source order. **Exhaustiveness is guarded without a new test** (a new step-c test
would be a row the reference lacks): a static table names the `SyntaxKind` each case handles, and the type's static
constructor compares it with `Enum.GetValues<SyntaxKind>()`; a kind not handled throws at the first compile, so a gap
shows at step a's first input, never as a silently skipped subtree. *Not taken:* a reflective child walk (it would
read non-public members, against 74a's "typed shared-tree nodes expose their children publicly"); a default branch
that skips (a missed kind would drop its subtree's answers).

**What the map keeps** [S] (H-4, retention: no `Resolution`, `Scope`, `Declaration` or `SyntaxNode` is kept, so the
model is still dropped after the constructor, as commit 1's reading (i) does):

```diff
 // Syntax/FastCompiler.Resolutions.cs [sketch]
+// Rows RS2 and FF5 (commit 3a, answer 74a): the semantic model's Dynamic answers, read once per compile by a typed walk
+// over the shared tree, kept by the identifier's offset. Only what the lowering reads is kept, never a model object.
+// Reason: Resolution.Reason gives only the innermost entry's; each entry's own is derived by the model's documented
+// rule from public members (below), and the innermost derived one must equal Resolution.Reason, or the walk throws.
+internal readonly record struct DynamicEntry(int FunctionOffset, ScopeKind Kind, DynamicReason Reason);
+internal readonly record struct ReferenceFacts(string Name, DynamicReason Innermost, DynamicEntry[] Entries,
+    bool FallbackIsArguments, bool FallbackIsGlobal);
+private Dictionary<int, ReferenceFacts> referenceFacts;  // Identifier offsets, Dynamic answers only
+private Dictionary<int, ReferenceFacts> bindingFacts;    // BindingIdentifier offsets, Dynamic answers only
+private void MapResolutions(ProgramNode tree, SemanticModel model)
+{
+    SharedTreeWalk.Visit(tree,
+        reference => Keep(referenceFacts, reference.Span.Offset, reference.Name, model.Resolve(reference)),
+        binding => Keep(bindingFacts, binding.Span.Offset, binding.Name, model.Resolve(binding)));
+}
+// A second entry at one offset throws (74a: "the offset map (throwing on collision)"); so does a lookup whose name
+// differs from the entry's (H-1: a for-loop temporary sits on a real token's offset with a name holding ':').
+private bool TryGetReferenceFacts(AstIdentifier reference, out ReferenceFacts facts) { ... }
```

- **Key** [S]: the identifier's own offset, in two maps (H-2: a reference and a binding meet at one offset in a
  shorthand pattern and in the for-loop pass's re-reads), checked against the name on lookup. `this`, member property
  names and labels are never looked up (H-3). The bridged `AstIdentifier`'s `Start.Span.Offset` is the shared node's
  `Span.Offset` (the bridge builds both in one `SourceText` frame, `P/Bridge/SharedSyntaxBridge.cs` L167 [code]).
- **Only Dynamic answers are kept**, so a miss reads "not Dynamic" and the lowering does what commit 2 does. *Not
  taken:* keeping every identifier's answer with a miss that throws (the for-loop pass and the class lowering
  synthesise `AstIdentifier`s with no model node, H-1, H-3: a throwing miss would refuse programs commit 2 runs).
  The review should test that no Dynamic reference reaches the lowering under an offset the map does not hold (risk
  1, section 11).
- **Each entry's reason** [S] (the Frontend gives `Resolution.DynamicScopes` as a list of `Scope` and one
  `Resolution.Reason`, the innermost entry's: PublicAPI L130, L133 [code]). The other entries' reasons are derived by
  the model's documented rule (`F/SemanticModel.cs` L1139-1144, L1221-1232 [code]: "`With` for a `ScopeKind.With`
  scope, `SloppyDirectEval` for a scope a sloppy direct `eval` may add to, and `BlockFunction` for one that may gain
  only `arguments` ... a scope that may gain both ways has `SloppyDirectEval`"): a `With` entry gives With; a
  `Function` entry gives SloppyDirectEval where `EnvironmentOf(scope.Node).DirectEvalInBody` (or
  `DirectEvalInParameters` where the model gives the function no separate `Parameters` scope [inference; the review
  checks it against the model's own walk]), a `Parameters` entry where `DirectEvalInParameters`, and BlockFunction
  otherwise. The innermost derived reason must equal `Resolution.Reason`, or the walk throws (the derivation and the
  model must not disagree). `HasSloppyDirectEvalEntry` is computed from these. *Not taken:* keeping only the
  innermost reason (CreatesArguments and M2 need to know whether any entry is a BlockFunction or SloppyDirectEval one).
- **Holder facts** [S]: commit 2's per-function map (`FunctionFactsOf`, keyed by the function node's offset, a
  collision and a miss throwing, `design-2.md` 2.3) carries, per function and arrow, `DirectEvalInParameters`,
  `DirectEvalInBody`, `DirectEvalOrWithWithin` (`F/SemanticModel.cs` L1458, L1462, L1480 [code]) and **`CreatesArguments`**:
  true, in sloppy code only, when some `DynamicEntry` with reason BlockFunction names the function's `Function` or
  `Parameters` scope, or a block function named `arguments` has the function as its variable scope by 59b's walk
  (`ArgumentsAliasVarScopeOf`: from `ScopeOf(declaration)` up `ParentOf` past `Block`, `Catch`, `Switch`, `For`, `With`,
  `ClassBody` and `FunctionName` scopes to the first `Function`, `Parameters`, `Script`, `Module` or `StaticBlock`
  scope (the public `ScopeKind` members, PublicAPI L146-157 [code]); a composition of public answers, 59b) and
  `AnnexBAlias` of that declaration is **non-null** and not of kind `BindingKind.Arguments` (53b). `AnnexBAlias` is null
  where Annex B does not admit the declaration (a parameter that binds the name, an arrow's among them; a lexical
  conflict; a generator or async function; strict code: `F/SemanticModel.cs` L583-597 [code]), and for an admitted
  block function `arguments` in an arrow or a function with parameter expressions it answers "an alias whose binding
  does not exist until its evaluation creates it" (L612-614 [code]); so a null alias makes no holder (snippet
  `3a-38`). *Not taken:* "not the `Arguments` binding" alone (true for a null alias too; it would make a holder of
  `(arguments) => { { function arguments() {} } ... }`, whose eval code would then read the function, where node and
  the edition read the parameter).
- **Strict code first** [S]: every site that reads `FunctionFactsOf` (M2's boundary, M3, M5's `HoldsFrameBindings`,
  the holder test) tests `!isStrictFunction` / `!IsStrictMode` before it, so the per-function map, whose miss throws
  (`design-2.md` 2.3), is not read for class code (all strict: constructors, field initialisers, static blocks), module
  code or a strict function; risk 1 (section 11) adds the map's key coverage for every `CreateFunction` caller.
- **Cost** (H-6; step c's timing test): one walk per compile, linear in the tree; one dictionary insert per Dynamic
  answer (rare) and the per-function fields in commit 2's one map; no per-declaration scan [inference].

### 3.3 M2: the eval-shadow decision from the reference's answer (RS2 SloppyDirectEval; FF5)

The base decides the boundary with its own detectors (`ParametersContainDirectEval`/`BodyContainsDirectEval`, which
descend into arrows) and makes a shadow for every outer name a reference crosses it with (`VisitIdentifier.cs` L22-131,
`CreateFunction.cs` L327-338 [code]). 3a reads the model:

```diff
 // Declarations/FastCompiler.CreateFunction.cs, the boundary [sketch]
-            if (!isStrictFunction && (ParametersContainDirectEval(functionDeclaration) || BodyContainsDirectEval(functionDeclaration)))
+            // Rows RS2/FF5 (commit 3a): a sloppy function or arrow is an eval-shadow boundary where the model says a
+            // direct eval in its parameters or its own body may add to its variable environment (EnvironmentFacts,
+            // per function and arrow); an eval in a nested arrow makes the arrow the boundary, not this function.
+            // Strict code is tested first: the per-function map is not read for it (class code, module code).
+            if (!isStrictFunction && FunctionFactsOf(functionDeclaration) is var facts
+                && (facts.DirectEvalInParameters || facts.DirectEvalInBody))
             {
                 evalShadowBoundary = cs;
                 cs.IsEvalShadowBoundary = true;
             }
```

```diff
 // Expressions/FastCompiler.VisitIdentifier.cs [sketch]
-    private bool TryResolveEvalShadow(in StringSpan name, out FastFunctionScope.VariableScope shadow)
+    // Row RS2 (commit 3a, answer 74a): the model's Dynamic/SloppyDirectEval answer selects the eval-shadow lowering. A
+    // reference gets a shadow chain only when the model answers Dynamic with SloppyDirectEval entries; the chain is built at exactly the
+    // boundaries those entries name (innermost first), found by the walk below, and a walk that crosses another
+    // boundary set throws: the model and the lowering must not disagree on where a direct eval's var may land.
+    private bool TryResolveEvalShadow(AstIdentifier reference, out FastFunctionScope.VariableScope shadow)
     {
         shadow = null;
-        var boundary = evalShadowBoundary;
-        if (boundary == null)
+        if (evalShadowBoundary == null || !TryGetReferenceFacts(reference, out var facts) || !facts.HasSloppyDirectEvalEntry)
             return false;
-        if (name.Equals("this") || name.Equals("arguments") || name.Equals("eval")
+        // An arrow's own `arguments` under its own sloppy direct eval is Dynamic/SloppyDirectEval (74a's premise): it is
+        // shadowed like any other name, its outer binding the enclosing function's materialised arguments binding. Only
+        // an arrow's reference reaches here for `arguments` (the `arguments` branch below routes it); a non-arrow
+        // function's own `arguments` keeps the base's exclusion.
+        if (name.Equals("this") || name.Equals("eval")
             || name.Equals("undefined") || name.Equals("super")
+            || (name.Equals("arguments") && scope.Top.Function?.IsArrowFunction != true))
             return false;
         ... // the with guard, the walk for `outer` and the chain as at the base (L33-130), crossedBoundaries checked
             // against facts.Entries (by FunctionOffset) before the chain is built
```

**The `arguments` branch routes an arrow's Dynamic reference** [S] (review of 2026-12-11: at `783e5759` the branch,
`VisitIdentifier.cs` L336-432, returns before `TryResolveEvalShadow` is reached at L434, an arrow's read going to
`TryGetStaticIdentifierVariable` (L395-396) or `MaterializeArgumentsBinding()` (L431) [code]; lifting the exclusion
alone would change nothing, and under rule (b) the eval's `var arguments` would land on a fresh binding of the arrow's
frame while the compiled read kept the enclosing object: `3a-17` would answer `object:object`):

```diff
 // Expressions/FastCompiler.VisitIdentifier.cs, the `arguments` branch, after the direct-eval and module checks [sketch]
+            // Row RS2 (commit 3a): an arrow's `arguments` the model answers Dynamic is read through 3a's bindings before
+            // the base's static and materialised routes: innermost reason BlockFunction through the holder's created
+            // binding (3.5 item 5); a SloppyDirectEval entry through the eval shadow (which, in a holder that is its own
+            // boundary, is the created binding itself, 3.5 item 1). A Static answer keeps the base's order.
+            if (scope.Top.Function?.IsArrowFunction == true && TryGetReferenceFacts(identifier, out var argFacts))
+            {
+                if (argFacts.Innermost == DynamicReason.BlockFunction)
+                    return ReadCreatedArguments(argFacts.Entries[0], throwIfMissing);
+                if (argFacts.HasSloppyDirectEvalEntry && TryResolveEvalShadow(identifier, out var argShadow))
+                    return throwIfMissing && argShadow.ReadExpression != null ? argShadow.ReadExpression : argShadow.Expression;
+            }
             if (scope.Top.Function?.IsArrowFunction == true
```

The assignment paths (`VisitAssignmentExpression.cs` L195-197, L368-436, L708-712) route an arrow's `arguments` target
the same way [open: the review lists each path's own `arguments` handling]. **At program scope** no compile-time
scope declares `arguments`, so the walk finds no outer binding, `TryResolveEvalShadow` returns false ("undeclared name:
nothing to forward to", L95-96 [code]) and the base's run-time lookup stays (L404-407): `3a-21` and the 12 test262
`eval-code/direct/arrow-fn-*` files (top-level arrows with a parameter eval) are compiled as at commit 2 [inference].

**No shadow for an undeclared name** [S]: as at the base (L95-96), M2 makes no shadow where no compile-time scope
declares the name. *Not taken:* a shadow with no outer binding (an `EvalShadowVariable` with a null outer reads
`undefined` and drops writes until initialised, `RT/EvalShadowVariable.cs` [code], so every free global such as
`Math` read in an arrow with a direct eval would read `undefined`). Consequence: an arrow's eval `var` whose name
nothing outside declares lives only on the arrow's frame (rule (b), 3.4), so a closure that outlives the arrow and
reads it finds no binding: **residual R-3a-1 [S] of this design** (section 4; `3a-18`).

**74a's "dev8's eval-shadow lowering"** [S]: dev8 was a development object of the lost 3a draft (74a's not-taken (b),
"dev8 as drafted"); its text is [LOST]. This design takes the base's `TryResolveEvalShadow` (`VisitIdentifier.cs`
L22-131 at `783e5759`), gated by the model's answer, as the lowering 74a's answer selects; it **stands in for dev8's
lost lowering and is not it**, and the committed code names no dev object.

The callers (`VisitIdentifier.cs` L434, `VisitAssignmentExpression.cs` L195-197, L368-436, L708-712,
`VisitCallExpression.cs` L458, and the `arguments` branch above) pass the `AstIdentifier` they hold [open: the review
lists each caller's identifier]. `CreateFunction.cs` L400-403 (a non-arrow function containing a direct eval
materialises `arguments` eagerly) keeps the base detectors: it is FF3's materialisation, not 3a's, and an arrow's eval
shadow of `arguments` needs the enclosing binding it materialises [S].

### 3.4 M3: rule (b), the eval's variable scope ("rule (b) eval registration"; its lost text is [LOST])

Only the name survives (transcript L1023, L1037). Re-derived [S]: **a sloppy direct eval declares its `var`s into the
frame of the innermost function or arrow holding the call**, which is the scope the model's `EnvironmentFacts` names for
that call (an arrow's own, FF5). The base passes the activation owner only for a non-arrow function or an arrow in a
parameter initialiser (`VisitCallExpression.cs` L148-151 [code]), so an arrow body's eval code declares through the
caller's captured overlay into the enclosing function (V015's `2`, vector `ff5/0004`):

```diff
 // Expressions/FastCompiler.VisitCallExpression.cs, the direct-eval call [sketch]
-            var useActivationBinding = scope.Top.Function?.IsArrowFunction == true && parameterInitializerDepth > 0;
+            // Rule (b) (rows RS2/FF5, commit 3a): an arrow's sloppy direct eval, in its parameters or its body, declares
+            // into the arrow's own frame, the variable environment EnvironmentOf(arrow) says it may add to.
+            // The arrow's own facts decide (the call stands in its parameters or its body), not the compiler-wide
+            // parameterInitializerDepth, which an arrow nested in another function's parameter initialiser inherits;
+            // strict code is tested first, so the per-function map is not read for it.
+            var arrow = scope.Top.Function is { IsArrowFunction: true } a ? a : null;
+            var useActivationBinding = arrow != null && !IsStrictMode
+                && FunctionFactsOf(arrow) is var af && (af.DirectEvalInParameters || af.DirectEvalInBody);
             var activationOwner = disallowArgumentsDeclaration || useActivationBinding
```

*Not taken* [S]: choosing between `DirectEvalInParameters` and `DirectEvalInBody` by `parameterInitializerDepth > 0`
(the first draft's sketch; review of 2026-12-11): the depth is one compiler field (`CreateFunction.cs` L18), raised
around a parameter's initialiser (L357-364) and not reset for a nested function's body, so an eval in the body of an
arrow standing in a parameter initialiser (`function f(p = () => { eval("var x = 1"); return x; }) {...}`) would be
tested against the arrow's `DirectEvalInParameters` (false) and lose the activation the base gives it (L148): snippet
`3a-35` (node and edition `1:undefined`, unmoved).

`CaptureEvalVarEnvNames` (L703-710) then gives the arrow's own var names (`GetImmediateVarEnvNames`, `FastFunctionScope.cs`
L789-815) [open: the review checks it stops at the arrow's root scope for an arrow body]. `disallowArgumentsDeclaration`
stays false for arrows (an arrow's eval may declare `arguments`, test262 `eval-code/direct/arrow-fn-*`).

### 3.5 M4: the block-function `arguments` binding (RS2 BlockFunction; AB1's `arguments` alias; K14)

**What the base does** [code; inference on the consequence]. The bridge's Annex B names leave out `arguments` only in a
non-arrow function (`P/Bridge/BridgeScopes.cs` L27-33, L205 [code]), so an arrow holding `{ function arguments() {} }`
gets a hoisted var `arguments`, `undefined` until the block runs (`VisitBlock.cs` L31-49), which the declaration's copy-out
then sets (`GetAnnexBOuterBinding`, `FastCompiler.cs` L868-896): V8's behaviour, not the edition's, and the reason
commit 2's recorded y04 answer `undefined:function` equals node v22's [inference: this corrects `facts-3a.md` 5.3's
"V8 deviation" reading for commit 2; node and commit 2 deviate alike]. A function with parameter expressions overwrites
its one materialised `arguments` binding (`FastCompiler.cs` L790-799), so a parameter closure sees the function.

**What the edition does** [spec]: B.3.2.1 creates no var binding for `F` = `arguments` ("F is not "arguments""), and the
declaration's evaluation does `fenv.SetMutableBinding(F, fobj, false)` on the running VariableEnvironment; a declarative
record without the binding creates it (9.1.1.1.5 step 1). So in an arrow, or in a function with parameter expressions
(whose VariableEnvironment is separate, FunctionDeclarationInstantiation step 28), the binding appears in the holder's
own VariableEnvironment **when the block runs**; before that, `arguments` resolves outward. This is the model's
`DynamicReason.BlockFunction` (`F/SemanticModel.cs` L1160-1166 [code]).

**3a's lowering** [S]: a **holder** is a function or arrow whose `HolderFacts.CreatesArguments` is true (3.2).

1. **The binding.** **After the holder's parameter list is compiled and before its body** (`CreateFunction.cs`
   L340-380 compiles the parameters), a cell `arguments` is made by `CreateCreatedArguments` as an `EvalShadowVariable`
   (forwards reads and writes to its outer binding until initialised, `RT/EvalShadowVariable.cs` [code]), **as a binding
   of the body's scope, never the root scope's `arguments` slot** (as `VisitBlock` does for a body `var arguments` with
   non-simple parameters, `VisitBlock.cs` L69-90 [code]): `MaterializeArgumentsBinding` returns any own `arguments`
   variable of the root scope first (`VisitIdentifier.cs` L483-526 [code]), so a cell there would take the arguments
   object's place, become its own outer, and be read by a parameter closure (`3a-12`, `3a-34`: `function|function`
   instead of `object|function`). It is registered on the holder's frame with the eval shadows (`CreateFunction.cs`
   L418-424), so eval code finds it through `TryResolveDirectEvalBinding`, which looks through it while uninitialised
   (`E/JSContext.cs` L723-729 [code]). It is kept out of the compile-time overlay (`IsEvalShadow`,
   `GetVisibleVariables`), as eval shadows are: the overlay's `globalVars` read takes a variable's own `Value`
   (`E/JSContext.cs` L1639 [code]) and would read an uninitialised cell as `undefined` instead of forwarding.
   **One binding per holder** [S]: a holder that is also its own eval-shadow boundary (the model gives its scope
   SloppyDirectEval, "the wider gain") has one `arguments` binding, not a shadow beside a cell. `TryResolveEvalShadow`'s
   walk meets the cell (flagged `IsEvalShadow`) in the body scope before the boundary and takes it as the shadow
   (L50-56, L124-125 [code]); a nested boundary chains its shadow to it; `CreateCreatedArguments` returns an existing
   own eval shadow of `arguments` instead of making a second; the frame registration names it once (`CallFrames`'
   registration keys by name, so a second registration would win, L436-437 [code]). The declaration's evaluation
   (item 3) and the eval's `var arguments` (rule (b)) both initialise that one binding. Snippet `3a-33` (a holder with
   its own eval that reads `arguments` before its block: edition `object|function`, node `undefined|function`).
2. **Its outer binding** is what commit 2's lowering gives an `arguments` read at the holder's position with the holder
   ignored: the next holder's cell outward, else the enclosing function's materialised binding
   (`MaterializeArgumentsBinding` on the arrow's `RootScope`, `CreateFunction.cs` L111-119), else, at program scope,
   commit 2's own program-scope route; for a function with parameter expressions, its own (parameters')
   materialised binding. So nothing outside a holder reads differently from commit 2 [S]; *not taken:* the global
   object's property at program scope (it would move a program-level `arguments` read, which 3a does not own).
   **At program scope** commit 2's route is the run-time lookup (`VisitIdentifier.cs` L404-407) and no compile-time
   binding exists, so the cell has no outer: before the block a read gives `undefined` (a throwing read too) and a
   write is dropped (`RT/EvalShadowVariable.cs`, the null-outer case [code]), where the edition creates a global
   property (an unresolvable sloppy PutValue), node v22 gives `function|undefined` for
   `(() => { arguments = 5; { function arguments(){} } return typeof arguments; })() + "|" + typeof globalThis.arguments`
   (review of 2026-12-11) and commit 2 writes the arrow's hoisted var; and a global property `arguments` set without a
   declaration is not read before the block. **Residual R-3a-3 [S] of this design**, a known difference recorded
   without a snippet (section 4) [S]; *not taken:* a global outer binding (the compiler has no `JSVariable` for an
   undeclared global name; making one is a runtime change outside the folder).
3. **The declaration.** A block function named `arguments` whose 59b variable scope is a holder: its evaluation sets
   `cell.Value = fobj` (initialising the cell), in place of the copy-out (`AppendAnnexBOuterBindingAssignments`);
   `VisitBlock` makes no hoisted var `arguments` for the holder (step 1's cell replaces it). The base's non-simple arrow
   special case (`FastCompiler.cs` L684-690, L769-774) stays for the name `eval` (K1, AB1's rest) and goes for
   `arguments`. **This moves K1's form "an arrow with non-simple parameters"** (K1, verbatim in section 1) for the name
   `arguments`, which K14's family also covers: at the base the declaration is bound block-locally and the copy-out is
   skipped, so after the block the arrow's hoisted var is still `undefined` [code: `BridgeScopes.cs` L205-206,
   `CreateFunction.cs` L389-391, `VisitBlock.cs` L31-49, `FastCompiler.cs` L684-690, L769-774]; at 3a the cell holds
   the function. Its predicted moves (7.4): RB-1b's snippet `s12-blockargs` (row `ba-arrow-non-simple-after`,
   `THROWS TypeError` -> `function|fn`), RB-1b's B-1 probe `blockargs-arrow-non-simple-after` (a DIFF at the reference
   and commits 1 to 2, a MATCH at 3a, 99a), and this design's `3a-34`. Under predeclared.md section 7, "A move under a K
   marked **no row** stops the step"; owner point #1 counts them.
4. **53b's alias test.** In a non-holder (a sloppy non-arrow function with a simple list), the copy-out of a block
   function `arguments` reads `AnnexBAlias(declaration)`: an alias of kind `BindingKind.Arguments` (or identity with
   `EnvironmentOf(fn).Arguments`) is the materialised arguments binding, which the copy-out overwrites as at the base
   (10.2.11; `Issue971Tests` at `783e5759` assert it); no alias (a parameter named `arguments`) skips, as the base's
   `ParameterNamesContain` did. This replaces `name.Equals("arguments") && currentFunction is { IsArrowFunction: false }`
   (L790) with the model's answer, as 53b chose.
5. **References.** A reference whose answer is Dynamic with innermost reason BlockFunction reads the innermost holder's
   cell (`GetValue`; a throwing read `GetValueChecked`); `typeof` keeps `GetValue`; an assignment writes `SetValue`
   (forwarding until the block has run); `delete arguments` stays as the base lowers it (a declarative binding: `false`).
   The route stands in the `arguments` branch before the base's static and materialised routes, with M2's
   SloppyDirectEval route (3.3); [open: the review checks whether `TryGetBlockScopedArguments` (L355), which runs
   first at the base, meets the body-scope cell; if it does it answers the same binding].

```diff
 // FastCompiler.cs, VisitRuntimeFunctionDeclaration [sketch]
+        // K14 / RS2 BlockFunction (commit 3a): in a holder (an arrow, or a function with parameter expressions, whose
+        // variable environment holds no `arguments`), the declaration's evaluation sets the holder's own binding
+        // (B.3.2.1: fenv.SetMutableBinding creates it), which forwards to the enclosing binding until then.
+        if (functionName.Equals("arguments") && TryGetCreatedArguments(functionDeclaration, out var created))
+            return AssignCreatedArguments(functionDeclaration, created);   // block binding, then created.Value = fobj
         var rootFunction = scope.Top.RootScope.Function;
```

(The `arguments` branch's sketch, with both routes, is in 3.3. A non-arrow holder, a function with parameter
expressions, reads its cell by the same BlockFunction route; its own Static `arguments` answers keep the base's.)

### 3.6 M5: the frame-held tail call (patch 03's mechanism, by 77a's words)

**Why** [inference from 77a's words and the code, `code-map-3a.md` 5.2-5.4]: under script-host mode the IL generator
compiles a call in tail position as a `JSTailCall` returned through the function's frame-pop `try/finally` (the
outermost such try does not block tail calls, `X/Generator/ILCodeGenerator.VisitTryCatchFinally.cs` L16-21), so the
holder's frame is popped (`CallFrames.Pop` clears it, `E/CallFrames.cs` L338-350) before the trampoline runs the callee
(`B/Function/JSFunction.cs` L1038-1055). A cell registered on that frame is then invisible to eval code in the callee
(y04: `return h();` in the outer arrow), and an ordinary closure carries no frame snapshot
(`JSFunction.CaptureDirectEvalBindings` serves only functions eval code creates, `B/Function/JSFunction.cs` L213-222).
The test262 steps run under the script host (`run_test262.py --all-script-host-verifiable`), and so do the bundle's
probes and the snippets (`--script-host`).

**The change** [S]: in sloppy code (tested first, 3.2), a function or arrow whose `EnvironmentFacts.DirectEvalOrWithWithin`
is true (77a: "holders with a direct eval or with within"; the fact covers the node's own code and its nested code,
`F/SemanticModel.cs` L1469-1480 [code]) **and** that is either (i) **a holder** (`CreatesArguments`, 3.2: the frames
77a's words name) or (ii) **an arrow with a direct eval in its own body** (`DirectEvalInBody`: the frames rule (b)
newly makes receive eval `var`s at run time, `E/JSContext.cs` L1325-1327, which no compile-time `cs.EvalShadows`
entry shows) gets a catch that rethrows on its frame-pop try, which blocks tail calls inside it (the IL generator's
rule above), so a tail call is an ordinary call and the frame stays while the callee runs. One file, `CreateFunction.cs`
(77a: "one CMP file"). Generator and async bodies have no frame-pop try and keep heap frames (`EnterSuspendable`;
registration goes to the escaped frame, `E/CallFrames.cs` L419-439): unchanged (F-3a-7; snippets 3a-30, 3a-31).
Clause (ii) keeps `3a-36` (`var g = () => { eval("var x = 2"); var h = () => eval("x"); return h(); }`: node, edition
and commit 2 `2`) from a ReferenceError: without it, g's tail call would pop the frame its eval declared `x` on
before h's eval reads it [inference]. A non-arrow function's frame keeps the base's behaviour (unheld, as at commit 2;
its eval `var`s were frame-registered at the base already), so nothing outside 3a's holders and rule (b)'s new frames
changes: e.g. the vector `semantics/scopes/ff5/0006` (`function f() { eval('function g() {...}'); return g(); }`) is
not held and does not move. **The cost**, residual **R-3a-2 [S] of this design**: a held frame's deep tail recursion
grows the stack where commit 2's trampoline did not (`3a-24` by clause (i) alone, `3a-37` by clause (ii) alone; DIAG).

```diff
 // Declarations/FastCompiler.CreateFunction.cs, the body's frame-pop try [sketch]
             var block = functionDeclaration.Generator || functionDeclaration.Async
                 ? BExpression.Block(vList, bodyExpression)
-                : BExpression.Block(vList, BExpression.TryFinally(bodyExpression, JSContextStackBuilder.Pop(stackItem, cs.Context)));
+                : BExpression.Block(vList, HoldsFrameBindings(cs, functionDeclaration)
+                    // 77a: a holder whose frame carries bindings eval code nested in it may read resolves its tail calls
+                    // inside the frame-pop try (a rethrowing catch blocks the IL generator's tail call there).
+                    ? BExpression.TryCatchFinally(bodyExpression, BExpression.Catch(p, BExpression.Throw(p, typeof(JSValue))),
+                        JSContextStackBuilder.Pop(stackItem, cs.Context))
+                    : BExpression.TryFinally(bodyExpression, JSContextStackBuilder.Pop(stackItem, cs.Context)));
```

The catch is `Catch(p, Throw(p, typeof(JSValue)))` (`p` an exception parameter): the B-expression layer has no rethrow
node (`BExpression.cs` L56, L548: `Throw(exp)` and `Throw(exp, type)` only [code, review of 2026-12-11]), the try body
is typed `JSValue` (it ends with `Label(r, JSUndefined)`) and `VisitTryCatchFinally` saves the catch body's value
(L81-84), so the catch body carries the same type. `throw p` keeps the exception object's identity but resets its CLR
stack trace (risk 5).

*Not taken* [S]: (d) the first draft's predicate, "registers frame bindings (`cs.EvalShadows` non-empty) and
`DirectEvalOrWithWithin`" (review of 2026-12-11: it held every sloppy function with a direct eval and any eval shadow,
non-holders such as `ff5/0006`'s `f` among them, while it missed the frames rule (b) fills at run time, `3a-36`);
(e) every frame that can receive eval vars at run time, non-arrow functions included (`!strict && (DirectEvalInBody ||
DirectEvalInParameters)`): it would also change the base's own tail calls in non-arrow functions, outside 3a's rows;
(a) the model fact narrowed to "a function nested in the holder has a direct eval or with within" (it
would hold fewer tail calls, but departs from 77a's words); (b) capturing the frame's maps on every
closure a holder creates (`JSFunction.CaptureDirectEvalBindings` from compiled code: it would fix y04 and the RS2
escape without holding tail calls, but the engine's capture takes every frame on the stack, not the lexically
enclosing ones, `E/CallFrames.cs` L512-529, so a closure would carry its callers' eval bindings; and it is 77a's
not-taken "Add escape fix" kind, owner point #3); (c) the base detectors as the predicate (53b: read the model).

### 3.7 What 3a keeps

The `with` lowering (`VisitWithStatement.cs`, its fallback overlay and the run-time lookup); `TryGetStaticIdentifierVariable`
(RS1's `GetVariable` half, 3b's); `MaterializeArgumentsBinding` and the eager materialisation of `CreateFunction.cs`
L400-403 (FF3); the direct-eval overlay `CaptureDirectEvalBindings` (L640-647) and its run-time half; every Annex B alias
other than `arguments`; K1's forms ("an arrow's parameter, an arrow with non-simple parameters, a later lexical
declaration") except the non-simple arrow's for the name `arguments`, which 3a moves (3.5 item 3); the engine (77a).

## 4. Residuals: every recorded name, with this design's shape and answers

The lost snippets of every residual are [LOST] (`facts-3a.md` section 8); a shape below marked [S] is re-derived from
the surviving words and this design's mechanism, **never the lost snippet**, and a name `R-3a-n` is a residual **of this
design** [S], with no recorded counterpart (where one may correspond to a recorded name, that is said as an
inference). Answers: node v22 [oracle], predicted 3a [inference], commit 2 [inference unless RECORDED]; direction
against commit 2.

| Residual | Records | Shape | Snippet | node v22 | Predicted 3a | Commit 2 | Direction |
|---|---|---|---|---|---|---|---|
| F9-R | "accepted as an R-3 residual for 3b"; "F9-R retired" (76a) | [LOST] | none (retired) | - | - | - | - |
| R-3 (d) | listed "with their answers" at 76a; not in rules line 428's list | [LOST] | none | - | - | - | [LOST] |
| R-3 (e) | latent away move for 3b (rules lines 410, 428) | [LOST] (one of c3a2-16..18) | none | - | - | - | latent away [RECORDED] |
| X3-K, non-tail form | latent away (rules line 410); "X3-K both forms" (428) | [LOST] | none | - | - | - | latent away [RECORDED] |
| X3-K, tail form | "c3a3-07 (made by patch 03)" (77a); nothing else survives of its shape | [LOST] | none of its own (R-3a-2 below may be of its kind [inference]) | - | - | - | latent away [RECORDED] |
| X3-N | latent away (rules lines 410, 428) | [LOST] | none | - | - | - | latent away [RECORDED] |
| F5 | listed at 76a; R2's README and 79a give it to 3b | [LOST] (79a's w06/y03/w15/d2-18 shapes; window 1 not taken, 89a) | none | - | as commit 2 [inference: 3a moves no `with`/eval ordering] | - | none at 3a |
| X4 | listed at 76a; for 3b or later engine work (428) | [LOST] | none | - | as commit 2 [inference] | - | none at 3a |
| RS2 escape | "c3a3-10/11 (predates patch 03; an in-CMP option exists that reverses part of patch 01's skip)" (77a) | [S] re-derived from the name: a closure that outlives its holder reads `arguments` by eval | `3a-15-escape-closure` | `function` | `object` (the holder's frame is gone; the enclosing binding answers) | `function` (the overlay captures the arrow's hoisted var) | **away** |
| Program-scope walk | "c3a3-13 (predates)" (77a) | [S] re-derived from the name: an indirect eval run while a holder's frame is live reads `arguments` | `3a-25-program-walk` | `undefined` | `function` (a program frame has no position, so the walk takes the holder's frame, `E/JSContext.cs` L718-738) | `undefined` | **away** |
| Program-scope walk | "c3a3-12 (made by patch 03; engine fix only)" (77a) | [S] re-derived from the name: the same indirect eval in tail position of a held holder | `3a-27-program-walk-tail` | `undefined` | `function` | `undefined` | **away** |
| (the walk at the base) | none; a control | a function's eval var, then an indirect eval it calls (not in tail position, so the frame is live) | `3a-26-program-walk-base` (DIAG) | `undefined` | `number` | `number` | unmoved (a base residual, outside 3a) |
| **R-3a-1** [S] | none (this design's; review of 2026-12-11) | an arrow's eval `var` whose name nothing outside declares, read by a closure after the arrow returned (M2 makes no shadow for an undeclared name, 3.3) | `3a-18-arrow-eval-closure` | `3:undefined` | `ReferenceError:undefined` | `3:number` [inference, medium: the eval's var takes the global path at the base] | **away** (the first half; the second half reaches the edition's) |
| **R-3a-2** [S] | none (this design's); may be the kind 77a's "X3-K tail form ... (made by patch 03)" names [inference] | deep tail recursion (100,000) in a frame M5 holds: by the holder clause alone, and by the rule-(b) clause alone | `3a-24-tail-depth`, `3a-37-arrow-tail-depth` (both DIAG) | `RangeError`, `RangeError` | `RangeError`, `RangeError` | `function`, `0` (script-host tail calls) | **away**; the edition sets no answer (sloppy code has no proper tail calls; a resource limit) |
| **R-3a-3** [S] | none (this design's; review of 2026-12-11) | a holder arrow at program scope: before its block a write to `arguments` is dropped and a global property `arguments` is not read (3.5 item 2) | none (a known difference) | `function\|undefined` for the write form | as node for that form; differs from the edition (`function\|number`) | `function\|undefined` [inference] | none predicted for that form; edition not reached |

**The engine fixes, written down for 3b or later engine work (77a)** [S]: (E-1) the program-scope walk: in
`TryResolveDirectEvalBinding` (`E/JSContext.cs` L699-743), a program-scope frame that is global code (an indirect eval,
a script, a `Function` body) ends the walk instead of taking its position from the frame below; (E-2) the RS2 escape: a
lexically filtered capture of frame bindings for closures created in a holder (`E/CallFrames.cs` L512-529 captures every
frame on the stack); (E-3) the tail form: a frame-binding hand-over to the trampoline (`B/Function/JSFunction.cs`
L1038-1055), so that a holder's tail call need not be held. None is made (77a); owner point #3 asks whether the redo
changes that. E-2 would also cover R-3a-1 [inference: the closure would carry the arrow's frame binding]; R-3a-2 has
no engine fix written here beyond E-3.

## 5. The development checks' snippets (D1, D2) and step d's (94a)

### 5.1 The set

`rb2b/snippets-3a/`: 38 snippets (32 first drafted, 6 added and 4 revised by the fixer after the review of 2026-12-11:
`3a-33` to `3a-38`; `3a-01`'s wording of its source, `3a-18`'s caught read, `3a-24`'s holder-clause-only form,
`3a-26`'s non-tail call), each a Script printing one line `<name> => <value>` (`devcheck-v13.py`'s answer form),
written by `rb2b/work/design3a/gen_snippets.py` (y04's text cut mechanically from transcript L1024 and asserted);
`expected.tsv` in `devcheck-v13.py`'s form (`<id> TAB DECISIVE|EXPECT|DIAG TAB <3a's predicted value> TAB <snippet>`);
`expected-rows.tsv` (predicted 3a, node v22, edition, commit 2 with its basis, direction, mechanism, basis, and the
sha256 of the output text v13 hashes for step d's row, `"<name> => <value>\n# exit=0\n"`, `check-step-v13.py` L337-339);
`SHA256SUMS` (the 38 files and both expected files), `MANIFEST.sha256` (the 30 unconditional `.js` files, `3a-09` to
`3a-38`, in the form `run-step-v13.sh` reads, so that a reviewed revision of a predicted answer changes no hashed
snippet) and **`MANIFEST-y04-conditional.sha256`** (the eight y04 snippets `3a-01` to `3a-08`, apart: **conditional on
owner point #2**, so that either answer can be hashed: under option 1 the session merges them into the step-d
manifest before RB-4; under option 2 they are replaced by re-written snippets with no `y04` in their names and no
window-1 file name in their comments, hashed before RB-4; under option 3 they are hashed after RB-4 as a separate
development set and never enter the step-d manifest).

| Group | Snippets | Written from |
|---|---|---|
| Y: y04 and its diagnostics, **CONDITIONAL on owner point #2** | `3a-01-y04` (y04's text as transcript L1024 quotes it, sha256 of the text `844df8c1...`; byte-equality with the lost probe file cannot be proven), `-02` indirect (diag-11), `-03` direct at a Script's top (diag-18), `-04` `f(7, 8)` (diag-16), `-05` the outer arrow reads first (diag-01/12), `-06` h has no block function (diag-02/13), `-07` eval in h (diag-03/14), `-08` g reads without eval (diag-04/15) | transcript L1024: y04's text, and the diagnostics' one-line descriptions (their texts are [LOST]); **owner point #2** |
| K: the block-function `arguments` binding | `-09` the enclosing arguments untouched, `-10` an arrow at program scope, `-11` a write before the block, `-12` a parameter closure of a function with parameter expressions, `-13` before and after in an arrow, `-14` a simple function's copy-out (53b, Static) | B.3.2.1; `DynamicReason.BlockFunction`'s text; K14's merged entry |
| F: the arrow's eval | `-16` V015's shape (the arrow names x only in eval code), `-17` an arrow's eval declares `arguments`, `-18` a closure over an arrow's eval var, `-32` the arrow names x in its own code | FF5's rows and V015's text |
| C: controls | `-19` V012's shape, `-20` strict, `-21` an arrow's parameter eval (test262's shape), `-22` `with` and eval, `-23` a parameter eval's var | the bundle's rows V012, V017, V018; test262's eval-code/direct |
| R: residuals [S] | `-15` RS2 escape and `-25`, `-27` program-scope walk (shapes re-derived [S] from 77a's names), `-18` R-3a-1, `-24` and `-37` R-3a-2 (DIAG), `-26` the walk at the base (DIAG) | 77a's names; this design's residuals (section 4) |
| N: added by the fixer [S] | `-33` a holder that is its own eval boundary, `-34` a holder arrow's parameter closure (K1's non-simple arrow), `-35` an arrow's body eval inside a parameter initialiser, `-36` a tail call from an arrow whose eval declared into its frame, `-38` a parameter named `arguments` (no holder) | the review of 2026-12-11; B.3.2.1 |
| W: the walk and the map | `-28` every common form (classes, private names, static blocks, generators, async, templates, optional chains, labels, destructuring, for-in/of, switch, try, regexp, `new.target`), `-29` a for-let iteration read by eval (H-1), `-30` an async arrow's own eval (H-5, F-3a-7), `-31` an async arrow holder (F-3a-7) | 74a's walk and map; `code-map-3a.md` H-1 to H-6 |

**DECISIVE** controls (read first at D1): `3a-01` (y04; under owner point #2's options 2 and 3, its re-written or
separately hashed counterpart), `-09`, `-13`, `-14`, `-16`. **DIAG** (recorded, never deciding): `3a-24` and `3a-37`
(a resource limit; a process crash would show as no answer), `3a-26` (the base's own answer is the reading). Every
other row EXPECT.

### 5.2 Answers

| Snippet | Predicted 3a | node v22 | Edition [spec] | Commit 2 [inference unless RECORDED] | Against commit 2 |
|---|---|---|---|---|---|
| 3a-01-y04 | `function:function` | `undefined:function` | `function:function` | `undefined:function` [RECORDED 76a] | toward |
| 3a-02-y04-indirect | `function:function` | `undefined:function` | `function:function` | `undefined:function` | toward |
| 3a-03-y04-direct-top | `function:function` | `undefined:function` | `function:function` | `undefined:function` | toward |
| 3a-04-y04-args | `function:function` | `undefined:function` | `function:function` | `undefined:function` | toward |
| 3a-05-y04-outer-reads | `object\|function:function` | `undefined\|undefined:function` | `object\|function:function` | `undefined\|undefined:function` | toward |
| 3a-06-y04-h-plain | `function:function` | `function:function` | `function:function` | `function:function` | unmoved |
| 3a-07-y04-eval-in-h | `function:function` | `undefined:function` | `function:function` | `undefined:function` | toward |
| 3a-08-y04-g-no-eval | `function:function` | `undefined:function` | `function:function` | `undefined:function` | toward |
| 3a-09-arrow-keeps-enclosing | `function\|object` | `function\|object` | `function\|object` | `function\|object` | unmoved |
| 3a-10-arrow-at-program | `function\|undefined` | `function\|undefined` | `function\|undefined` | `function\|undefined` | unmoved |
| 3a-11-arrow-write-before | `function\|number` | `function\|object` | `function\|number` | `function\|object` | toward |
| 3a-12-nonsimple-param-closure | `object\|function` | `object\|function` | `object\|function` | `function\|function` | toward |
| 3a-13-arrow-before-after | `object\|function` | `undefined\|function` | `object\|function` | `undefined\|function` | toward |
| 3a-14-function-copy-out | `object\|function\|function` | same | same | same | unmoved |
| 3a-15-escape-closure | `object` | `function` | `function` | `function` | **away** (residual) |
| 3a-16-arrow-eval-var-local | `2:1` | `2:1` | `2:1` | `2:2` (V015's recorded `2`) | toward |
| 3a-17-arrow-eval-arguments | `number:object` | `number:object` | `number:object` | `number:number` | toward |
| 3a-18-arrow-eval-closure | `ReferenceError:undefined` | `3:undefined` | `3:undefined` | `3:number` [inference, medium] | **away** (R-3a-1 [S]) |
| 3a-19 to 3a-23 | as node | `inner\|outer`, `undefined`, `param\|undefined`, `o`, `param\|param\|outer` | as node | as node | unmoved |
| 3a-24-tail-depth (DIAG) | `RangeError` | `RangeError` | none set (resource limit) | `function` | **away** (R-3a-2 [S], holder clause) |
| 3a-25-program-walk | `function` | `undefined` | `undefined` | `undefined` | **away** (residual) |
| 3a-26-program-walk-base (DIAG) | `number` | `undefined` | `undefined` | `number` | unmoved |
| 3a-27-program-walk-tail | `function` | `undefined` | `undefined` | `undefined` | **away** (residual) |
| 3a-28 to 3a-31 | as node | `2,1,3,5,,6,7,8,1,x1,true,TypeError,fin,true,function`, `0,1,2`, `4:number`, `function\|undefined` | as node | as node | unmoved |
| 3a-32-arrow-eval-shadowed | `2:1` | `2:1` | `2:1` | `2:2` [inference, medium: the base runs an arrow body's eval without an activation, so its var reaches f's x through the overlay and g's uninitialised shadow forwards to it] | toward |
| 3a-33-holder-own-eval | `object\|function` | `undefined\|function` | `object\|function` | `undefined\|function` | toward |
| 3a-34-arrow-param-closure | `object\|function` | `object\|function` | `object\|function` | `object\|undefined` [inference, medium] | toward |
| 3a-35-param-arrow-body-eval | `1:undefined` | same | same | same | unmoved |
| 3a-36-tail-frame-eval-var | `2` | `2` | `2` | `2` [inference, medium] | unmoved |
| 3a-37-arrow-tail-depth (DIAG) | `RangeError` | `RangeError` | none set (resource limit) | `0` | **away** (R-3a-2 [S], rule-(b) clause) |
| 3a-38-param-named-arguments | `number` | same | same | same | unmoved |

**Totals** (38): 15 toward (01-05, 07, 08, 11, 12, 13, 16, 17, 32, 33, 34), 6 away residuals (15, 25, 27 under 77a's
names with shapes re-derived [S]; 18, 24, 37 this design's R-3a-1 and R-3a-2 [S]), 17 unmoved; of the moves, seven
(01-05, 07, 08) are conditional on owner point #2. **Where node v22 departs from the edition**: 10 rows (01-05, 07,
08, 11, 13, 33), plus `3a-24` and `3a-37`, where the edition sets no answer: V8 hoists a `var arguments` into an arrow that holds a block
function of that name [oracle; `code-map-3a.md` section 7], against B.3.2.1's "F is not "arguments""; the edition
column is the clause's trace (D-3a-2) and node's answer is recorded beside it. Commit 2's column there equals node's
because the bridge hoists alike (3.5); RB-4's reference step d and RB-5's commit-2 step d record the real values
before 3a runs (94a: "the reference's included").

### 5.3 D1 and D2

- **D1** (`b1/dev/c3a-dev1`): the candidate's development object, `B1_DEV_SNIPPETS` = the merged step-d snippet folder
  (RB-1b's `snippets-1-2/`, this set, and 3b's when written), the bundle's probes and the B-1 probes. Reading:
  `devcheck-v13.py` against `expected.tsv`; CLEAN needs every DECISIVE and EXPECT row EQUAL and every B-1 probe MATCH
  (99a). A row at another answer than predicted is a revision of the design (re-reviewed), then D2.
- **D2** (`b1/dev/c3a-dev2`): after any revision, the same set; `devcmp-v13.py` against D1 with its three substitutions.
  The residual snippets' D2 answers are the ones Q-155-7 lists by name (rules line 402). Up to three checks; still not
  clean after the third is DEVSTOP_Q Q-155-39.
- **At step d** (94a): the same snippets run at the reference (RB-4), at commits 1, 1a, 2 (each predicted unmoved by
  them [inference: commits 1 to 2 change the parse and the early errors, not these lowerings]) and at 3a; the eight
  y04 snippets only under owner point #2's option 1 (or their re-written counterparts under option 2).

## 6. B-1 probes 3a needs (to be added to the probe manifest before RB-4)

Under 95a/99a a B-1 probe carries node v22's answer and must not move at any commit, so **only shapes where node,
the edition and commit 2 agree and 3a must not move them** are probes; 3a's designed moves are snippets (compared
against the reference and the previous commit). `rb2b/b1probes-3a/` (`probes-3a.js` in the bundle's `tt(id, source)`
form, `expected-3a.tsv`, `manifest-3a.tsv`; node's answers taken with RB-1b's own prelude, epilogue and
`oracle-b1.js`, read only, by `rb2b/work/design3a/gen_probes3a.py`), written from the merged words of RS2, FF5 and
K14's entry, no window-1 name or text. **Every one twins a snippet** (review of 2026-12-11), so a probe adds no
reading the snippet does not give and only the risk of a stop at commit 1 (a DIFF there stops, 99a), so the fixer
**proposes only the four whose commit-2 answer equal to node's is high** and **holds five** (`b1probes-3a/held-3a/`,
each with its reason, for the session to add only after the reference's and commit 2's step d have read their twins) [S]:

| Probe | node v22 | Pins | Twin | Commit 2 equal to node [inference] | Status |
|---|---|---|---|---|---|
| `rs2-function-block-arguments-eval` | `"function\|function"` | 53b's Static alias, read directly and by eval | `3a-14` | high | proposed |
| `rs2-strict-arrow-eval-var` | `"undefined"` | no Dynamic answer in strict code | `3a-20` | high | proposed |
| `rs2-arrow-param-eval-arguments` | `"param\|undefined"` | M2/M3 on an arrow's parameter eval | `3a-21` | high | proposed |
| `rs2-with-direct-eval` | `"o"` | `with` unchanged | `3a-22` | high | proposed |
| `rs2-arrow-block-arguments-enclosing` | `"function\|object"` | M4: the enclosing binding untouched | `3a-09` | medium-high | held |
| `rs2-arrow-block-arguments-program` | `"function\|undefined"` | M4 at program scope (read by property) | `3a-10` | medium | held |
| `rs2-arrow-eval-shadowed-var` | `"2:1"` | M2 where the base already shadows | `3a-32` | **no**: most likely `2:2` (5.2), a DIFF at the reference and commit 1 | held |
| `rs2-arrow-eval-closure` | `"3:undefined"` | M2 with a closure | `3a-18` | **no**: most likely `3:number`, and 3a moves it again (R-3a-1) | held |
| `rs2-for-let-direct-eval` | `"0,1,2"` | the map's key rule (H-1) | `3a-29` | medium-high | held |

**RB-1b's set at 3a** [inference]: every `blockargs-*`, `ff*`, `de3-*`, `pn1-*`, `dup-*`, `msg-*` and `dynfn-*` probe
MATCHes at 3a as at commit 2, with one exception: **`blockargs-arrow-non-simple-after`** (`(a = 1) => { { function
arguments() { return 'fn'; } } return typeof arguments + '|' + arguments(); }`, manifest `"function|fn"`). At the base
[code, high]: the bridge leaves `arguments` out of the Annex B names only for non-arrows (`P/Bridge/BridgeScopes.cs`
L205-206), so it enters the arrow's names; `CreateFunction.cs` L389-391 hands them to the body; `VisitBlock.cs` L31-49
makes a root var initialised to `undefined`; `FastCompiler.cs` L684-690 binds the declaration in a block-local and
L769-774 skips the copy-out for a non-simple arrow. After the block the var is `undefined`, so `arguments()` throws a
TypeError: **a DIFF at the reference and at commits 1, 1a and 2** (design-2 2.3 only swaps `HasSimpleParameterList`
for model facts), which stops commit 1's step d under 99a; 3a gives `"function|fn"` (MATCH; K1's non-simple arrow
form, 3.5 item 3). RB-1b's snippet `s12-blockargs` holds the same shape (row `ba-arrow-non-simple-after`, expected
`function|fn`, so its D1/D2 expectation is wrong at commits 1 and 2 too, and its step-d output moves at 3a: 7.4).
RB-1b's held probes, by the same path: `blockargs-arrow-non-simple` (edition `"object|function"`, node
`"undefined|function"`) answers `"undefined|undefined"` at the reference, and `blockargs-arrow-simple` answers node's
`"undefined|function"` (the copy-out runs in a simple arrow); both DIFF at the reference and commits 1 to 2 and MATCH at
3a. These are RB-1b's files, reported to the session (SESSION-RESPONSE item F-2), not changed here.

## 7. Predictions per step

Population facts are `design-1-1c.md` section 8's. **Against the reference**, every step adds 3a's moves below to the
moves `design-1-1c.md` 8.1-8.2 and `design-2.md` section 4 predict for commits 1, 1a and 2; **against commit 2**, only
3a's moves. A move outside them, or one of them at another answer, stops (Q-155-7; step c under 90a).

### 7.1 Step a (the parse corpus at P and K)

**No move against commit 2**: P is the library's parse (3a changes no parser), K is acceptance by the compiler, and 3a
changes no early error. The new code runs at every K compile (the walk and the map): a walk gap throws at the first
input (3.2), a key collision throws, and M2's consistency check (crossed boundaries against the model's entries) and
the per-entry reason check (3.2) throw, each a K refusal of an input commit 2 accepts, which stops; predicted none
[inference; risks 1 to 3, section 11]. **Reach** (the review's scan of 2026-12-11 over the 53,893 sloppy Script rows of
the corpus manifest against rb2a's suite copy, 2,239 local rows not read: `rb2b/work/review-evidence/review-predictions/
corpusscan.js`, re-run with every row listed by the fixer as `rb2b/work/fix/corpus-reach-all.txt`): an eval only in a
nested arrow, where the base's boundary and the model's differ, **7 rows** (`T029213`
`test/language/expressions/arrow-function/arrow/binding-tests-3.js`, `T052160`
`test/staging/sm/AsyncGenerators/for-await-bad-syntax.js`, `T052540` `test/staging/sm/PrivateName/lexical-presence.js`,
`T052874` `test/staging/sm/async-functions/async-property-name-error.js`, `T052876`
`test/staging/sm/async-functions/await-in-arrow-parameters.js`, `T052877`
`test/staging/sm/async-functions/await-in-parameters-of-async-func.js`, `T053449`
`test/staging/sm/strict/deprecated-octal-noctal-tokens.js`; the review traces these for M2's check); an arrow body's
eval 47 (+1 inside an eval text); an arrow parameter's eval 19; a block function `arguments` in a simple function 3
(Static, 53b) and in a non-simple function 1 (`block-decl-func-skip-arguments.js`); a tail call in a function or arrow
with an eval 59 (+2 in eval texts); an indirect eval there 2.

### 7.2 Step b

`parser-sha256` unchanged (no bridged node gains a field; the map is outside the nodes); the pass column unchanged
(`ForLoopPreparation` unmoved); every closure-sensitive suite passes: `Issue912ArgumentsShadowTests`,
`Issue914ArgumentsParamVarEnvTests` (a body `var arguments` makes the model's answer Static: no holder),
`DirectEvalClosureScopeTests` (functions, not arrows), `Issue828WithClosureUnscopablesTests`,
`Issue921EvalWithOrderingTests` (`with` unchanged) [code: their programs read at `783e5759`].

### 7.3 Step c

No test moves. The tests reaching 3a's shapes [code, `git grep` of the three test projects at `783e5759`]:
`Issue912P3Char` (five tests; `ArrowBlockArgumentsStillHoists` asserts `"function"` after the block, 3a's answer),
`Issue971Tests` (`BlockLevelArgumentsFunctionCopiesOut`, `ArgumentsCopyOutRespectsParameterNames`: simple functions are
Static under 53b; the arrow row asserts `"function"`), `Issue640Tests` L85 and `Issue971Tests` L250 (an arrow's eval of
`new.target`), `Issue814DerivedConstructorEvalSuperTests` L35, L42 (an arrow's `eval('super()')`: rule (b) changes the
activation owner, not the `this` binding the eval's `super()` initialises [inference]), `Issue966InertEvalTests` L86,
`CompilerTests` L2078-2079 (an arrow's eval reads a `let`). **The timing test**
`ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount` (bound 8.0x): the walk is one linear pass and the map holds
Dynamic answers only (3.2); the lost 3a passed at the first taking at c3a3 and c3a4 (transcript L2035, a lost run's
result seen before writing). Under 90a a fail-then-pass taking is host timing and the stage continues; both failing
stops to the owner.

### 7.4 Step d

| Part | Against commit 2 | Against the reference | Basis |
|---|---|---|---|
| Engine vectors | **`semantics/scopes/ff5/0004`** classified divergence -> match; every other vector unmoved [scan: the vectors reaching an arrow's eval or a block function `arguments` are `annex-b.vectors` L70 (a simple function: Static), `arguments.vectors` L117, `private-names.vectors` L115, `super.vectors` L676 (class code: strict), `super.vectors` L632 (an object method's arrow eval of `super.constructor`: rule (b) moves the activation owner only); the review's scan adds `semantics/arguments/ff3/0003` and `semantics/super/ea0003/0003` (a direct eval in tail position runs inline: unmoved) and `semantics/scopes/ff5/0006` (a non-arrow function with an eval and a tail call: not held under M5's predicate, 3.6, unmoved)] | plus commits 1 to 2's | C1 FF5, part E (listed) |
| Bundle probes | **`V015-FF5` `2` -> `1`**; V003, V004, V012-V014, V016, V017, V028 unmoved | plus commits 1 to 2's | C1 FF5, section 6 (listed) |
| B-1 probes (99a) | read against the manifest: every probe MATCH; RB-1b's `blockargs-arrow-non-simple-after` DIFF at commit 2 and MATCH at 3a [code, high] (section 6; it stops commit 1 first unless RB-1b's set changes) | - | 99a |
| Snippets (94a), this design's | **21 of 38 move**: 15 toward (5.2), 6 away residuals (15, 25, 27 under 77a's names, shapes [S]; 18, 24, 37 this design's R-3a-1, R-3a-2 [S]); 17 unmoved; 7 of the toward moves (01-05, 07, 08) only if owner point #2 keeps the y04 snippets at step d | the same 21 (commits 1 to 2 move none [inference]) | owner point #1; 77a |
| Snippets (94a), RB-1b's `snippets-1-2/` | **`s12-blockargs` moves** (row `ba-arrow-non-simple-after`, `THROWS TypeError` -> `function\|fn`, toward; K1's non-simple arrow form and K14) [code, high]; `s12-eval-scopes`, `s12-function-kinds`, `s12-offset-key` unmoved [inference] | the same move | owner point #1; K1, K14 |
| Window 1 | not taken (89a) | - | 89a |

Under 98a the two listed moves are allowed by allow-file rows (section 8). The 22 snippet moves (21 of this design's,
RB-1b's `s12-blockargs`) are **not admitted against the reference**, and **the records' present rule is that they stop
step d**: 94a (2026-12-11) "a snippet a commit is designed to move stops that step and comes to the owner as Q-155-7
(the list names no snippet)"; 74a "any remaining move is Q-155-7"; 77a "Record the three shapes as known wrong answers
that go to Q-155-7 at step d"; the session's reading R-4 (rules line 399) "run the candidate, then draft Q-155-7 from
the real answers. Not taken: asking the owner to pre-admit the predicted moves"; and the list's K rule, for the moves
under K1 and K14, "A move under a K marked **no row** stops the step and is reported". An admission before 3a's
first gated step would be a new owner answer departing from those words; owner point #1 asks, and recommends the
records' rule (its option 1, "Ask at the stop").

### 7.5 Steps e (from the real populations)

**Populations** [scan, `rb2b/work/design3a/scan-out/reach3a-summary.json`; confirmed by the review's own scan,
`rb2b/work/review-evidence/review-predictions/myscan.js`]: e-eval-neg 347 files (all parsed by acorn),
e-annexb-neg 1,051 (35 excluded by `escan.js`'s rule, 12 refused by acorn), e-class-neg 2,962 (708 refused by acorn,
all but 2 negative; class code is strict). **Reach of 3a's mechanisms** (`scan3a.js`: a block function `arguments`
by holder kind; a sloppy direct eval in an arrow; an eval only in a nested arrow; a tail call in a holder; an indirect
eval in a holder; block functions `arguments` inside eval texts):

| Step | Reached files | Which | Prediction (rows) | Why |
|---|---|---|---|---|
| e-eval-neg | 15 + 120 of 347 | 12 `eval-code/direct/arrow-fn-*` (top-level arrows with a parameter eval; M2/M3), 3 `new.target-arrow.js`, `super-call-arrow.js`, `super-prop-arrow.js` (an arrow's body eval in tail position); and **120** non-arrow sloppy functions (15 function kinds × 8 forms, e.g. `func-decl-a-following-parameter-is-named-arguments-declare-arguments.js`; list `rb2b/work/review-evidence/review-predictions/fn120.txt`) with a parameter eval naming `arguments`, which M2's `arguments` exclusion (3.3) reaches | **694 = 660 / 34 / 0**, equal to the reference and commit 2 | the 12 assert the edition's answers 3a keeps (an arrow's own environment, `globalThis.arguments` unchanged): at program scope M2 finds no outer binding and keeps the base's run-time lookup (3.3); the 3 assert a SyntaxError from the eval, which rule (b) does not reach, and their arrows are held by M5's rule-(b) clause, which changes no answer of a single call [inference]; the 120 all assert a SyntaxError from that eval (88 by `assert.throws`, 32 async by rejection), so no body reference runs, and the exclusion stays for a non-arrow function's own `arguments` (3.3) [review of 2026-12-11; inference] |
| e-annexb-neg | 1 of 1,051 | `annexB/language/function-code/block-decl-func-skip-arguments.js` (two simple functions and one with `..._`) | **2102 = 1999 / 99 / 4**, equal | the file fails at the base (its first IIFE, a simple function, asserts the pre-2021 reading; `Issue912P3Char`'s header comment at `783e5759`) and fails at 3a at the same first assertion (Static under 53b) [inference]; no other file holds a block function `arguments`, an arrow's eval, or a holder's tail call |
| e-class-neg | 0 of 2,962 | - | **5924 = 5144 / 747 / 33**, equal | strict code: no SloppyDirectEval, no Annex B alias |

**The counts** are the lost runs' recorded answers [RECORDED: the lost runs c3a4, the reference and commit 2;
transcript L1586, L1698; recovered report L405-408; `facts-3a.md` 9.4], not this stage's scan, which gives
populations and reach only. The redo's reference and commit-2 counts are **not yet observed**: the prediction is
"**equal to whatever RB-4 and RB-5 observe**" at the reference and commit 2, with these recorded counts as the expected
values.

None of the 720 files acorn refused holds `function arguments` or an arrow's eval [scan: a pattern check of the
refused files, `rb2b/work/design3a/scan-out/refused-check.txt`, 0 hits]. The walk runs at every test's compile (a throw there would fail a row): predicted none.

## 8. The allow file under 98a (against commit 2)

`rb2b/allow-prev-3a.draft.tsv` (v13 spec 2.2's five fields; a draft, not a filed file). The session writes the filed
copy at RB-6 before 3a's first gated step, **each previous answer copied from commit 2's `b1/c2/d` rows** (the drafted
previous answers are this design's inference; a row whose observed previous answer differs goes back to review, not
into the file):

| Step | Key | Previous (commit 2) | Now (3a) | Admitted against the reference by | Design reference |
|---|---|---|---|---|---|
| d | `d\|probe\|V015-FF5` | `2` | `1` | the hashed list (C1 FF5, predeclared section 6) | 7.4 |
| d | `d\|vec\|semantics/scopes/ff5/0004` | classified divergence, value 2 | match, value 1 | the hashed list (part E, C1 FF5) | 7.4 |
| d | `d\|snippet\|3a-01-y04` ... `3a-34-arrow-param-closure` (15 toward rows; 01-05, 07, 08 also need owner point #2's option 1) | the output's sha256 at commit 2 | the predicted output's sha256 (`expected-rows.tsv`) | **only if the owner admits them** (owner point #1, option 2 or 3) | 5.2 |
| d | `d\|snippet\|s12-blockargs` (RB-1b's; row `ba-arrow-non-simple-after`, toward) | its output's sha256 at commit 2 (inferred: that row `THROWS TypeError`, every other row at RB-1b's expected answer) | the same output with that row `function\|fn` | **only if the owner admits it** (owner point #1, option 2 or 3) | 6, 7.4 |
| d | `d\|snippet\|3a-15`, `-18`, `-24`, `-25`, `-27`, `-37` (6 away rows) | as above | as above | **only if the owner admits them as known wrong answers** (owner point #1, option 3) | 4, 5.2 |

Under the records' present rule (94a; 7.4) no snippet row is filed and the 22 moves stop step d as Q-155-7 (owner
point #1, option 1, recommended); the conditional rows are drafted so that either answer can be filed. Steps a, b, c
and e: no row (section 7).

## 9. The commit message (draft)

```text
SJL-15: read the model's dynamic answers for eval and block-function arguments (SJL-15.5 commit 3a)

The compiler walks the shared library's typed tree once per compile and keeps, by each
identifier's offset, the semantic model's answers that are Dynamic: a sloppy direct eval's
var, or the arguments binding a block function's evaluation creates. Two entries at one
offset throw. The lowering reads them in place of its own tests (row RS2, answer 74a):

- A function or an arrow is an eval-shadow boundary where the model says a sloppy direct
  eval in its parameters or body may add to its variable environment, and an arrow's
  direct eval now declares into the arrow's own frame (row FF5: probe V015 and vector
  scopes/ff5/0004 move to the specification's answer).
- An arrow, or a function with parameter expressions, whose block function named
  arguments the model marks Dynamic/BlockFunction gets a binding of its own that the
  declaration's evaluation sets and that forwards to the enclosing binding until then. A
  simple function's arguments alias is read from the model (BindingKind.Arguments, answer
  53b), and its variable scope by a walk over the model's public scopes (answer 59b).
- Such a holder, and an arrow whose own direct eval now declares into its frame, resolves
  a tail call inside its frame-pop try when the model says a direct eval or a with
  statement stands within it, so the bindings on its frame stay visible to eval code
  nested in it (answer 77a).

Known wrong answers remain for 3b or later engine work, as answer 77a directs. Their
shapes were re-derived in the redo's design, not taken from the lost B-1 snippets: a
closure that outlives its holder, and an indirect eval run above a holder's frame (under
77a's residual names); and the design's own residuals: deep tail recursion in a held
frame, and an arrow's eval var that a closure reads after the arrow returned.

<the two attribution trailers, exact, last: inserted only into the message file written at commit time ($TRAILERS_FILE), which the message check reads>
```

## 10. Owner-reserved points (drafted questions; nothing asked)

### `Q-155-57+ (RB-2b, provisional number) #1`: 3a's designed moves at step d

> "SJL-15.5 (commit 3a): 74a's route gives 3a 'a new lowering for the block-function `arguments` binding' and says
> 'any remaining move is Q-155-7'. The redone design predicts 22 moves of step-d snippets against commit 2. 16 move
> toward the edition: 15 of 3a's own, among them y04 `undefined:function` -> `function:function`, as 76a recorded the
> design and edition answer (node v22 answers like commit 2 there, since V8 hoists a `var arguments` into such an arrow),
> and one row of RB-1b's `s12-blockargs`, the non-simple arrow form of K1 and K14 (`THROWS TypeError` ->
> `function|fn`). 6 move away: 3 under 77a's residual names, with shapes the redo re-derived (the RS2 escape; the
> program-scope walk twice), and 3 that are the redo design's own (deep tail recursion in a held frame, twice; an
> arrow's eval var read by a closure after the arrow returned). The records give the rule for them: 94a 'a snippet a
> commit is designed to move stops that step and comes to the owner as Q-155-7 (the list names no snippet)'; 77a 'Record
> the three shapes as known wrong answers that go to Q-155-7 at step d'; the session's reading R-4 'Not taken: asking the
> owner to pre-admit the predicted moves'; and K1's and K14's 'no row' entries, 'A move under a K marked no row stops
> the step'. 98a allows a move against commit 2 only when admitted against the reference and predicted, in an allow
> file written before 3a's first gated step. The admissions 3a ran under at B-1 (78a/78b, the 2026-12-09 list) are
> lost. How should these moves be read?"

1. **"Ask at the stop (Recommended)"**: the records' present rule. Nothing is admitted before; 3a runs and stops at
   step d; Q-155-7 then carries the real answers by name (R-4, rules line 399; F9-R's "every known residual by name,
   with its D2 snippet answers", rules line 402); a dated text and a retake follow. Recommended because it departs from
   no surviving word (94a, 74a, 77a, R-4, K1/K14), and because several commit-2 answers here are paper inferences of
   medium confidence (`3a-18`, `3a-32`, `3a-34`, `3a-36`; section 11 risk 7), so an admission written before RB-5
   observes them could name wrong previous answers.
2. **"Admit the toward moves only"**: after the design's review, a dated text and companion list admit the 16 toward
   rows at their predicted (edition) answers, with the clause and node's answer beside each; the 6 away rows stop step
   d and come as Q-155-7 with their answers, as 77a's words say. **Departs** from 94a ("a snippet a commit is designed
   to move stops that step and comes to the owner as Q-155-7"), from 74a ("any remaining move is Q-155-7"), from R-4's
   not-taken ("asking the owner to pre-admit the predicted moves") and, for the moves under K1 and K14, from the list's
   "A move under a K marked **no row** stops the step", for those 16 rows.
3. **"Admit all by row before 3a"**: as option 2, and the 6 away rows admitted as known wrong answers for 3b or later
   engine work. **Departs** as option 2 for all 22 rows, and **also from 77a** for the away rows ("Record the three
   shapes as known wrong answers that go to Q-155-7 at step d"). 79a is no precedent for this: it admitted four rows
   "at their edition answers" only, never a wrong answer, and 89a records 79a's rows as "not read".
4. **"Leave K14 unmoved at 3a"**: 3a makes the eval changes only (rows FF5 and RS2's SloppyDirectEval, with V015 and
   `ff5/0004`, which the list admits); the block-function `arguments` lowering, its snippets and the K1/K14 moves wait
   for a later commit. **Departs** from 74a's "a new lowering for the block-function `arguments` binding".

*Seen before drafting*: 74a, 76a, 77a, 79a, 89a, 94a, 95a, 98a, 99a; rules lines 399, 402, 410, 428; predeclared.md
section 7 (K1, K14 and the K rule) at `18345e2b`; transcript L1024; the recovered report's correction C (3a's 132
previous-commit NOTEs at B-1); node v22's answers (`rb2b/work/design3a/node-answers.tsv`); the base's bridge rule
(`BridgeScopes.cs` L27-33, L205-206). *Blocks*: 3a's allow file and first gated step (RB-6); asked after this design's
review, since options 2 and 3 name its rows. *Interplay*: owner point #2 decides whether 7 of the toward rows (the y04
snippets) run at step d at all; RB-1b's drafted `Q-155-57` (the held B-1 probes where node departs from the edition)
bears on the same family; RB-1b's probe `blockargs-arrow-non-simple-after` would stop commit 1 first (F-2).

### `Q-155-57+ (RB-2b, provisional number) #2`: y04's surviving text in snippets that run at step d

> "SJL-15.5 (commit 3a): eight of 3a's development snippets (`3a-01` to `3a-08`) carry the window-1 probe name `y04`.
> `3a-01` is y04-eval-read-nested-gated.js's program text as the session transcript quotes it at L1024 (byte-equality
> with the lost probe file cannot be proven), and its comment names that file; `3a-02` and `3a-03` embed the same text
> as a string; `3a-04` to `3a-08` are edits of it written from the y04-trace diagnostics' one-line descriptions. Under
> 94a every snippet hashed before RB-4 also runs at each step d, the reference's included. 89a's answer was 'Record lost,
> drop from d' (not taken: 'Hold for a copy'; 'Re-write the sets on paper'). The session's dated text for 89a, drafted
> at RB-2a, reads: 'a new B-1 probe or snippet is written from the correspondence rows, the predeclared list and the
> redo's designs; none is a re-writing of a window-1 program from its surviving name or text (89a's option not taken,
> "Re-write the sets on paper"), none carries a window-1 probe's name, and `y04-eval-read-nested-gated.js`'s surviving
> text is not taken at step d, as a window-1 probe or as a new B-1 probe. This reading is of step d only: it decides
> nothing about the development checks' snippets (the redo's D1/D2 checks), which belong to the 3a design.' It adds: 'a
> window-1 program that reappears (a copy, a re-writing) is not taken at step d under this text; whether it may be is
> the owner's (89a's option not taken, "Hold for a copy")'. 95a writes K14's B-1 probes 'from the merged words alone (no
> window-1 name or text)'. May these eight snippets, or a re-writing of them, run at step d?"

1. **"Yes, as named 3a snippets (Recommended)"**: all eight stay as they are (`3a-01` the transcript's text, `3a-02`
   and `3a-03` embedding it, `3a-04` to `3a-08` edits of it, names with `y04`), merged from
   `MANIFEST-y04-conditional.sha256` into the step-d manifest before RB-4. **Reverses** the dated text's step-d
   reading (a copy and re-writings of a window-1 program, carrying its name, taken at step d) and **touches** 89a's
   not-taken "Hold for a copy" (a transcript copy of one window-1 program taken). Recommended because y04 is the one
   surviving program text that 76a's and 77a's answers turn on, and the rule it would set is narrow (one program, its
   source named).
2. **"Re-derive from the answers' words"**: all eight are re-written from 76a's and 77a's words alone (an outer arrow
   holding a block function `arguments` tail-calls an inner arrow whose nested eval reads `arguments` before and after
   the inner arrow's own block), renamed without `y04` and with no window-1 file name in any comment, and hashed before
   RB-4 in their place; the transcript text is not used. Still **a re-writing** of a window-1 program from its
   surviving description: it **reverses** the dated text's reading ("none is a re-writing of a window-1 program") and
   **touches** 89a's not-taken "Re-write the sets on paper".
3. **"Development checks only"**: all eight stay as named but are hashed after RB-4 as a separate development set,
   run in D1/D2 and never at step d. Keeps the dated text and 89a; **departs** from 94a, whose not-taken was
   "Development checks only" ("snippets hashed before RB-4 run in the development checks and at each step d").

*Seen*: 89a, 94a, 95a; the 89a dated-text draft (`rb2a/dated-2026-12-11-window1-lost.md` L171-184, quoted in full
above); transcript L1024 (the y04 text's sha256 `844df8c1...`). *Blocks*: the snippet set's hash, which must precede
RB-4; so it is asked with RB-1b's questions, before RB-4. Until it is answered, `3a-01` to `3a-08` are conditional
(sections 5.1, 5.3, 7.4) and kept out of `MANIFEST.sha256` (in `MANIFEST-y04-conditional.sha256`).

### `Q-155-57+ (RB-2b, provisional number) #3`: the residuals' fixes in the redo's 3a

> "SJL-15.5 (commit 3a): 77a took patch 03 (in the compiler folder) and recorded three away shapes, writing the engine
> fixes down for 3b or later engine work, with 'no change outside the compiler folder now'; not taken were 'Add escape
> fix, then retake' and 'Allow an engine fix'. 77a recorded the RS2 escape as one for which 'an in-CMP option exists
> that reverses part of patch 01's skip'; patch 01 and that option are lost. The redone design keeps 77a's choice. Its
> away shapes are re-derived [S] from 77a's residual names (an escaping closure; an indirect eval over a holder's frame,
> one of them made by the tail-call hold) and its own [S] residuals (deep tail recursion in a held frame; an arrow's
> eval var read by a closure after the arrow returned). Should the redo's 3a fix any of them?"

1. **"No, as 77a (Recommended)"**: 3a stays in the compiler folder with the tail-call hold; E-1 to E-3 (section 4) are
   written down for 3b or later engine work.
2. **"An escape fix in the compiler folder"** [S: the redo cannot tell what patch 01's skip was, so this is not 77a's
   recorded option; two candidates, the review to choose]: (a) partly reversing M4's exclusion of the created binding
   from the compile-time overlay, so a closure created in a holder sees the binding through the overlay (the frame walk
   is consulted before the overlay, `E/JSContext.cs` L1635-1639, so a live frame still answers first); its cost: the
   overlay reads a variable's own `Value` (L1639), so before the block runs such a closure would read `undefined`, not
   the enclosing binding; or (b) the compiled code calling the engine's existing capture for closures a holder creates
   (`JSFunction.CaptureDirectEvalBindings`), which takes every frame on the stack (`E/CallFrames.cs` L512-529), so the
   review must show no closure then reads a caller's eval binding. Either fixes `3a-15`; (b) would also reach R-3a-1
   (`3a-18`) [inference].
3. **"The engine fix outside the compiler folder"**: E-1 in `E/JSContext.cs` (global code ends the frame walk); fixes
   `3a-25` and `3a-27`; a path outside the compiler folder in 3a (76a: 'it comes back to the owner').
4. **"Both 2 and 3"**.

*Seen*: 76a, 77a, rules line 428, `code-map-3a.md` 5.3-5.4. *Blocks*: the candidate's code (RB-6), not the snippet set.

## 11. Risks the review should test

1. **The map's keys** (H-1 to H-5): a Dynamic reference the lowering reaches under an offset the map lacks would use
   commit 2's lowering silently; the review traces every `AstIdentifier` the bridge and the for-loop pass make for a
   reference in an arrow with an eval or a holder (`ForLoopPreparation.cs` L652-949), and the async-arrow offset (H-5).
   **The per-function map's keys** (commit 2's, now read by M2, M3, M5 and the holder test): every `CreateFunction`
   caller (`CreateClass.cs` L610-789, `VisitObjectLiteral.cs` L199-352, `Module.cs` L133, `FastCompiler.cs` L701, L743,
   L922; a static block's function synthesised at `Start(block)`, `BridgeTreeBuilder.Functions.cs` L416) must either
   be strict (the map is not read, 3.2) or have its function node's offset in the map, since a miss throws.
2. **The walk's exhaustiveness**: the static table against `SyntaxKind`'s 83 members (a missing kind throws at the first
   compile: a step-a stop, not a wrong answer).
3. **M2's consistency throw**: where the base's detectors and the model differ (an eval only in a nested arrow: 0 files
   in the e populations [scan]; **7 rows of the parse corpus's sloppy Scripts**, named in 7.1 [the review's scan]) the
   walk's crossed boundaries must equal the entries; and the per-entry reason derivation must give `Resolution.Reason`
   for the innermost entry (3.2).
4. **M4's outer binding and cell**: the "commit 2's read at the holder's position" rule for every holder position
   (arrow in an arrow, in a parameter initialiser, at program scope, R-3a-3, in eval code, in a class field's arrow,
   which is strict); the cell's place (after the parameters, in the body scope) against `TryGetBlockScopedArguments`
   and `MaterializeArgumentsBinding`; one binding per holder that is its own eval boundary (3.5 item 1).
5. **M5's catch**: `Catch(p, Throw(p, typeof(JSValue)))` keeps the exception object's identity but resets its CLR stack
   trace (a test or message that reads the trace would differ); it must not change `finally` order or generator/async
   bodies; the IL generator's rule (`VisitTryCatchFinally.cs` L16-21) is read from the code map, not re-traced here.
   The predicate's two clauses (3.6) and their reach (59 corpus rows with a tail call in a function with an eval, 7.1).
6. **Rule (b)**: an arrow's eval in a derived constructor (`super()`), in a class field (strict), nested evals
   (`TryGetNestedDirectEvalText`'s guards), an arrow nested in a parameter initialiser (`3a-35`), and
   `CaptureEvalVarEnvNames` for an arrow body.
7. **The answers** (5.2): every commit-2 column marked [inference] is read at RB-4/RB-5 before 3a's allow file is
   written, the medium ones first (`3a-18`, `3a-32`, `3a-34`, `3a-36`: they rest on the base's eval paths read on
   paper); the residual answers (15, 18, 24, 25, 27, 37) rest on the engine's walk and the trampoline as read, not run.

## 12. The fix record (RB-2b's fixer, 2026-12-11)

The review of 2026-12-11 (three read-only lenses) gave 29 findings; each is listed with its outcome. "Fixed" names
where; "recorded" says why the text keeps its course. The pre-fix files are in `rb2b/work/pre-fix/`.

| # | Lens | Finding (short) | Outcome |
|---|---|---|---|
| RF-1 | records fidelity (blocking) | owner point #1 recommended pre-admission without marking its departures from 94a, 74a, 77a, R-4; 79a misused as precedent; 74a paraphrased | **fixed**: section 10 #1 rewritten (74a's own words; each option's departures quoted; 79a's limits stated; the records' rule, "Ask at the stop", now recommended), 7.4's reading of 94a corrected, section 8 and the allow draft renumbered |
| RF-2 | records fidelity (blocking) | owner point #2 quoted the 89a dated text selectively; the y04 snippets were hashed and run unconditionally | **fixed**: #2 quotes the dated text's sentences in full, marks options 1 and 2 as reversing it and touching 89a's not-taken options, words the text claim as the transcript's quotation; `3a-01` to `3a-08` conditional (5.1, 5.3, 7.4) in `MANIFEST-y04-conditional.sha256`, apart from `MANIFEST.sha256` |
| RF-3 | records fidelity | K1 quoted narrowed; 3a moves K1's non-simple arrow form for `arguments` | **fixed**: K1 verbatim (section 1), the move recorded under K1 and K14 with its predicted moves (2, 3.5 item 3, 3.7, 7.4) and counted in #1 |
| RF-4 | records fidelity | [S] residual shapes attributed to 77a without the label; "deep tail recursion" given as X3-K's tail form | **fixed**: section 4 keeps X3-K's tail form [LOST] and names R-3a-1 to R-3a-3 as this design's [S] residuals; labels in #1, #3, section 9's message, the snippets' comments and the allow draft; #3 option 2 says it is not 77a's recorded option |
| RF-5 | records fidelity | F-3 (rb2a's sums out of date) wrong | **fixed**: F-3 withdrawn in the session response; section 0 records the rb2a texts' later rewrite (11:32Z) and that this fixer diffed it |
| RF-6 | records fidelity | e-step counts tagged [scan] though they are the lost runs' answers | **fixed**: 7.5 tags them [RECORDED] with their sources and predicts "equal to what RB-4/RB-5 observe" |
| RF-7 | records fidelity (nit) | decision 12 attributed the README's lead-in to 59b | **fixed** in the session response |
| RF-8 | records fidelity (nit) | a code comment presented the base's lowering as dev8's | **fixed**: comment without dev8 (3.3); the [S] stand-in stated in 3.3 |
| DS-1 | design soundness (blocking) | M2 never reached an arrow's `arguments` (the branch returns first); `3a-17` would be `object:object` | **fixed**: 3.3 routes an arrow's Dynamic `arguments` before the base's routes, the assignment paths likewise [open], the exclusion lifted for arrows only; program scope re-traced (no outer binding, the base's run-time lookup stays) |
| DS-2 | design soundness (blocking) | a holder that is its own eval boundary got two `arguments` cells | **fixed**: one binding per holder (3.5 item 1); snippet `3a-33` |
| DS-3 | design soundness | the cell at "the holder's entry" clashed with the parameter scope and `MaterializeArgumentsBinding`'s slot | **fixed**: the cell is made after the parameters, in the body scope (3.5 item 1); snippet `3a-34` |
| DS-4 | design soundness | rule (b) read the compiler-wide `parameterInitializerDepth` | **fixed**: the arrow's own facts (3.4); snippet `3a-35` |
| DS-5 | design soundness | M5 missed the frames rule (b) fills at run time | **fixed**: M5's clause (ii) (3.6); snippet `3a-36` |
| DS-6 | design soundness | per-entry reasons not in the public API | **fixed**: derivation by the model's documented rule, checked against `Resolution.Reason` (3.2) |
| DS-7 | design soundness | `FunctionFactsOf` read before the strict test | **fixed**: strict first everywhere (3.2, 3.3, 3.4, 3.6); the map's key coverage in risk 1 |
| DS-8 | design soundness | `CreatesArguments` true for a null alias | **fixed**: a non-null alias not of kind `Arguments` (3.2); control `3a-38` |
| DS-9 | design soundness | #3 option 2 not reconciled with 77a's in-CMP option | **fixed**: #3 option 2 says the redo cannot tell what patch 01's skip was and gives two [S] candidates, the overlay partial reversal with its cost among them |
| DS-10 | design soundness (nit) | `RethrowAll()` does not exist | **fixed**: `Catch(p, Throw(p, typeof(JSValue)))` (3.6); risk 5 |
| DS-11 | design soundness (nit) | a program-scope holder drops a write before its block | **recorded** as residual R-3a-3 [S], a known difference without a snippet (3.5 item 2, section 4): no compile-time global binding exists to forward to, and making one is outside the compiler folder |
| P-1 | predictions (blocking) | RB-1b's `s12-blockargs` moves at 3a, unpredicted | **fixed**: 6, 7.4, 8, #1, a conditional allow row; F-2 and F-4 corrected in the session response |
| P-2 | predictions (blocking) | commit-2 answers for `3a-18` and `3a-32` contradicted the base's code | **fixed**: `3a-32` toward (`2:2` -> `2:1`); M2 makes no shadow for an undeclared name (3.3), so `3a-18` is residual R-3a-1 (`3:number` -> `ReferenceError:undefined`); the twin probes held |
| P-3 | predictions | `3a-26`'s indirect eval was in tail position | **fixed**: the call made non-tail (the set is not yet hashed) |
| P-4 | predictions | M5's predicate reached non-holders (`ff5/0006`) | **fixed**: the predicate narrowed to holders and rule-(b) arrows (3.6); `ff5/0006` listed as reached and unmoved; the non-holder tail form recorded as R-3a-2 (`3a-37`); `3a-24` now holds by the holder clause alone |
| P-5 | predictions | step a's reach unstated | **fixed**: 7.1 gives the review's counts and names the 7 rows (re-run with every row listed) |
| P-6 | predictions | e-eval-neg reach missed 120 files | **fixed**: 7.5 adds them with the reason they cannot move; the program-scope outer binding stated (3.3) |
| P-7 | predictions | #2 named only `3a-01` | **fixed**: #2 names `3a-01` to `3a-08` and says, per option, which stay, are re-written or renamed |
| P-8 | predictions | all nine probes twin a snippet; confidence count misstated | **fixed**: four proposed, five held (`b1probes-3a/held-3a/`); counts corrected |
| P-9 | predictions (nit) | F-2 can be high and should give the held probe's reference answer | **fixed**: section 6 and F-2 cite the code path, high, with the held probes' reference answers |
| P-10 | predictions (nit) | vector reach incomplete; node/edition count | **fixed**: 7.4 lists `ff3/0003`, `ea0003/0003`, `ff5/0006`; 5.2 gives 10 rows plus the two DIAG rows where the edition sets no answer |
