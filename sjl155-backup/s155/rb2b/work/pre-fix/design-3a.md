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
  (equal to `18345e2b` outside `docs/` [checked 2026-12-11]).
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
K1 (AB1's arrow forms, no row); RS1-RS4 "no move".

## 2. The rows 3a implements, and what it leaves

Reading (s) lets commit 3 be made as consecutive commits 3a, 3b, ..., "one row family each"; the records give 3a "RS2
'arguments' bindings for block functions named arguments, arrow eval shadows, rule (b) eval registration, with
lowering" (transcript L1023), 59b's AB1 walk, and R2's README gives "the rest of RS2, RS1 and RS3" to 3b
[`facts-3a.md` 2.2]. **Session point D-3a-1 [S]**, taken here:

| Row (COL) | What 3a takes | Model members read | Lowering sites [code] | Expected at 3a |
|---|---|---|---|---|
| **RS2** (:51) | the Dynamic answers with reason **SloppyDirectEval** (functions and arrows) and **BlockFunction**, and their `DynamicScopes` entries | `Resolve(Identifier)`, `Resolve(BindingIdentifier)`, `Resolution.Kind/Reason/DynamicScopes/Fallback`, `DynamicReason`, `Scope.Kind/Node` (compacted, 3.2) | `VisitIdentifier.cs` L22-131, L336-432; `CreateFunction.cs` L327-338, L418-424, L469-480; `FastCompiler.cs` L651-836; `VisitBlock.cs` L28-49 | field 5 "no move" holds for V018, V019 and the RS2 vectors; K14's family moves (section 7) |
| **FF5** (:48), the arrow's part | the eval-shadow boundary and the eval's variable scope from `EnvironmentFacts.DirectEvalInParameters/DirectEvalInBody` per function **and arrow** ("rule (b)", 3.4) | `EnvironmentOf(node)`, carried in commit 2's per-function map | `CreateFunction.cs` L327-338; `VisitCallExpression.cs` L148-151 | **V015 `2` -> `1`; vector `scopes/ff5/0004` classified divergence -> match** (C1 FF5, listed); K5 unmoved |
| **AB1** (:43), the `arguments` alias only | 53b's test `alias.Kind == BindingKind.Arguments` and 59b's walk for the alias's variable scope | `AnnexBAlias(Declaration)`, `ScopeOf`, `ParentOf`, `Scope.Kind` | `FastCompiler.cs` L790-799; `VisitBlock.cs` L28-49 (the pending Annex B names) | no move for every other alias (they keep `AnnexBFunctionNames`; AB1's rest is a later 3x commit's); K1 unmoved |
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
| `C/Declarations/FastCompiler.CreateFunction.cs` | the eval-shadow boundary from the model (L327-338); the holder's created binding made and registered with the eval shadows (L418-424); the frame-held tail call (L469-480, 3.6) |
| `C/Expressions/FastCompiler.VisitIdentifier.cs` | `TryResolveEvalShadow` gated by the reference's answer (L22-131); the `arguments` branch reads a BlockFunction answer through the holder's binding (L336-432) |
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
- **Holder facts** [S]: commit 2's per-function map (`FunctionFactsOf`, keyed by the function node's offset, a
  collision and a miss throwing, `design-2.md` 2.3) carries, per function and arrow, `DirectEvalInParameters`,
  `DirectEvalInBody`, `DirectEvalOrWithWithin` (`F/SemanticModel.cs` L1458, L1462, L1480 [code]) and **`CreatesArguments`**:
  true when some `DynamicEntry` with reason BlockFunction names the function's `Function` or `Parameters` scope, or a
  block function named `arguments` has the function as its variable scope by 59b's walk (`ArgumentsAliasVarScopeOf`:
  from `ScopeOf(declaration)` up `ParentOf` past `Block`, `Catch`, `Switch`, `For`, `With`, `ClassBody` and
  `FunctionName` scopes to the first `Function`, `Parameters`, `Script`, `Module` or `StaticBlock` scope (the public
  `ScopeKind` members, PublicAPI L146-157 [code]); a composition of public answers, 59b) and `AnnexBAlias` of that
  declaration is not the `Arguments` binding (53b).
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
+            var facts = FunctionFactsOf(functionDeclaration);
+            if (!isStrictFunction && (facts.DirectEvalInParameters || facts.DirectEvalInBody))
             {
                 evalShadowBoundary = cs;
                 cs.IsEvalShadowBoundary = true;
             }
```

```diff
 // Expressions/FastCompiler.VisitIdentifier.cs [sketch]
-    private bool TryResolveEvalShadow(in StringSpan name, out FastFunctionScope.VariableScope shadow)
+    // Answer 74a: "Resolve's Dynamic/SloppyDirectEval answer selects dev8's eval-shadow lowering". A reference gets a
+    // shadow chain only when the model answers Dynamic with SloppyDirectEval entries; the chain is built at exactly the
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
+        // shadowed like any other name, its outer binding the enclosing function's materialised arguments binding.
+        if (name.Equals("this") || name.Equals("eval")
             || name.Equals("undefined") || name.Equals("super"))
             return false;
         ... // the with guard, the walk for `outer` and the chain as at the base (L33-130), crossedBoundaries checked
             // against facts.Entries (by FunctionOffset) before the chain is built
```

The callers (`VisitIdentifier.cs` L434, `VisitAssignmentExpression.cs` L195-197, L368-436, L708-712,
`VisitCallExpression.cs` L458) pass the `AstIdentifier` they hold [open: the review lists each caller's identifier].
`CreateFunction.cs` L400-403 (a non-arrow function containing a direct eval materialises `arguments` eagerly) keeps
the base detectors: it is FF3's materialisation, not 3a's, and an arrow's eval shadow of `arguments` needs the
enclosing binding it materialises [S].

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
+            var arrow = scope.Top.Function is { IsArrowFunction: true } a ? a : null;
+            var useActivationBinding = arrow != null && !IsStrictMode
+                && (parameterInitializerDepth > 0 ? FunctionFactsOf(arrow).DirectEvalInParameters : FunctionFactsOf(arrow).DirectEvalInBody);
             var activationOwner = disallowArgumentsDeclaration || useActivationBinding
```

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

1. **The binding.** At the holder's entry, a cell `arguments` is made by `CreateCreatedArguments` as an
   `EvalShadowVariable` (forwards reads and writes to its outer binding until initialised, `RT/EvalShadowVariable.cs`
   [code]) and registered on the holder's frame with the eval shadows (`CreateFunction.cs` L418-424), so eval code
   finds it through `TryResolveDirectEvalBinding`, which looks through it while uninitialised (`E/JSContext.cs`
   L723-729 [code]). It is kept out of the compile-time overlay (`IsEvalShadow`, `GetVisibleVariables`), as eval
   shadows are: the overlay's `globalVars` read takes a variable's own `Value` (`E/JSContext.cs` L1639 [code]) and
   would read an uninitialised cell as `undefined` instead of forwarding.
2. **Its outer binding** is what commit 2's lowering gives an `arguments` read at the holder's position with the holder
   ignored: the next holder's cell outward, else the enclosing function's materialised binding
   (`MaterializeArgumentsBinding` on the arrow's `RootScope`, `CreateFunction.cs` L111-119), else, at program scope,
   commit 2's own program-scope route; for a function with parameter expressions, its own (parameters')
   materialised binding. So nothing outside a holder reads differently from commit 2 [S]; *not taken:* the global
   object's property at program scope (it would move a program-level `arguments` read, which 3a does not own).
3. **The declaration.** A block function named `arguments` whose 59b variable scope is a holder: its evaluation sets
   `cell.Value = fobj` (initialising the cell), in place of the copy-out (`AppendAnnexBOuterBindingAssignments`);
   `VisitBlock` makes no hoisted var `arguments` for the holder (step 1's cell replaces it). The base's non-simple arrow
   special case (`FastCompiler.cs` L684-690, L769-774) stays for the name `eval` (K1, AB1's rest) and goes for
   `arguments`.
4. **53b's alias test.** In a non-holder (a sloppy non-arrow function with a simple list), the copy-out of a block
   function `arguments` reads `AnnexBAlias(declaration)`: an alias of kind `BindingKind.Arguments` (or identity with
   `EnvironmentOf(fn).Arguments`) is the materialised arguments binding, which the copy-out overwrites as at the base
   (10.2.11; `Issue971Tests` at `783e5759` assert it); no alias (a parameter named `arguments`) skips, as the base's
   `ParameterNamesContain` did. This replaces `name.Equals("arguments") && currentFunction is { IsArrowFunction: false }`
   (L790) with the model's answer, as 53b chose.
5. **References.** A reference whose answer is Dynamic with innermost reason BlockFunction reads the innermost holder's
   cell (`GetValue`; a throwing read `GetValueChecked`); `typeof` keeps `GetValue`; an assignment writes `SetValue`
   (forwarding until the block has run); `delete arguments` stays as the base lowers it (a declarative binding: `false`).

```diff
 // FastCompiler.cs, VisitRuntimeFunctionDeclaration [sketch]
+        // K14 / RS2 BlockFunction (commit 3a): in a holder (an arrow, or a function with parameter expressions, whose
+        // variable environment holds no `arguments`), the declaration's evaluation sets the holder's own binding
+        // (B.3.2.1: fenv.SetMutableBinding creates it), which forwards to the enclosing binding until then.
+        if (functionName.Equals("arguments") && TryGetCreatedArguments(functionDeclaration, out var created))
+            return AssignCreatedArguments(functionDeclaration, created);   // block binding, then created.Value = fobj
         var rootFunction = scope.Top.RootScope.Function;
```

```diff
 // Expressions/FastCompiler.VisitIdentifier.cs, the `arguments` branch [sketch]
+            // Row RS2, reason BlockFunction (commit 3a): read through the innermost holder's created binding.
+            if (TryGetReferenceFacts(identifier, out var facts) && facts.Innermost == DynamicReason.BlockFunction)
+                return ReadCreatedArguments(facts.Entries[0], throwIfMissing);
             if (isDirectEvalCompilation && scope.Top.RootScope.Function == null)
```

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

**The change** [S]: in a function or arrow that registers frame bindings (eval shadows or a created binding,
`cs.EvalShadows` non-empty after its body is compiled) **and** whose `EnvironmentFacts.DirectEvalOrWithWithin` is true
(77a: "holders with a direct eval or with within"), the frame-pop try is given a catch that rethrows, which blocks tail
calls inside it (the IL generator's rule above), so a tail call is an ordinary call and the frame stays while the
callee runs. One file, `CreateFunction.cs` (77a: "one CMP file"). Generator and async bodies have no frame-pop try and
keep heap frames (`EnterSuspendable`; registration goes to the escaped frame, `E/CallFrames.cs` L419-439): unchanged
(F-3a-7; snippets 3a-30, 3a-31).

```diff
 // Declarations/FastCompiler.CreateFunction.cs, the body's frame-pop try [sketch]
             var block = functionDeclaration.Generator || functionDeclaration.Async
                 ? BExpression.Block(vList, bodyExpression)
-                : BExpression.Block(vList, BExpression.TryFinally(bodyExpression, JSContextStackBuilder.Pop(stackItem, cs.Context)));
+                : BExpression.Block(vList, HoldsFrameBindings(cs, functionDeclaration)
+                    // 77a: a holder whose frame carries bindings eval code nested in it may read resolves its tail calls
+                    // inside the frame-pop try (a rethrowing catch blocks the IL generator's tail call there).
+                    ? BExpression.TryCatchFinally(bodyExpression, RethrowAll(), JSContextStackBuilder.Pop(stackItem, cs.Context))
+                    : BExpression.TryFinally(bodyExpression, JSContextStackBuilder.Pop(stackItem, cs.Context)));
```

*Not taken* [S]: (a) the model fact narrowed to "a function nested in the holder has a direct eval or with within" (it
would hold fewer tail calls, e.g. 3a-24's, but departs from 77a's words); (b) capturing the frame's maps on every
closure a holder creates (`JSFunction.CaptureDirectEvalBindings` from compiled code: it would fix y04 and the RS2
escape without holding tail calls, but the engine's capture takes every frame on the stack, not the lexically
enclosing ones, `E/CallFrames.cs` L512-529, so a closure would carry its callers' eval bindings; and it is 77a's
not-taken "Add escape fix" kind, owner point #3); (c) the base detectors as the predicate (53b: read the model).

### 3.7 What 3a keeps

The `with` lowering (`VisitWithStatement.cs`, its fallback overlay and the run-time lookup); `TryGetStaticIdentifierVariable`
(RS1's `GetVariable` half, 3b's); `MaterializeArgumentsBinding` and the eager materialisation of `CreateFunction.cs`
L400-403 (FF3); the direct-eval overlay `CaptureDirectEvalBindings` (L640-647) and its run-time half; every Annex B alias
other than `arguments`; the K1 forms (an arrow's parameter, `eval` in a non-simple arrow, a later lexical); the engine
(77a).

## 4. Residuals: every recorded name, with this design's shape and answers

The lost snippets of every residual are [LOST] (`facts-3a.md` section 8); a shape below marked [S] is re-derived from
the surviving words and this design's mechanism, **never the lost snippet**. Answers: node v22 [oracle], predicted 3a
[inference], commit 2 [inference unless RECORDED]; direction against commit 2.

| Residual | Records | Shape | Snippet | node v22 | Predicted 3a | Commit 2 | Direction |
|---|---|---|---|---|---|---|---|
| F9-R | "accepted as an R-3 residual for 3b"; "F9-R retired" (76a) | [LOST] | none (retired) | - | - | - | - |
| R-3 (d) | listed "with their answers" at 76a; not in rules line 428's list | [LOST] | none | - | - | - | [LOST] |
| R-3 (e) | latent away move for 3b (rules lines 410, 428) | [LOST] (one of c3a2-16..18) | none | - | - | - | latent away [RECORDED] |
| X3-K, non-tail form | latent away (rules line 410); "X3-K both forms" (428) | [LOST] | none | - | - | - | latent away [RECORDED] |
| X3-K, tail form | "c3a3-07 (made by patch 03)" (77a) | [S] tail recursion, 100,000 deep, in a held holder | `3a-24-tail-depth` (DIAG) | `RangeError` | `RangeError` | `function` (script-host tail calls) | away; the edition sets no answer (sloppy code has no proper tail calls; a resource limit) |
| X3-N | latent away (rules lines 410, 428) | [LOST] | none | - | - | - | latent away [RECORDED] |
| F5 | listed at 76a; R2's README and 79a give it to 3b | [LOST] (79a's w06/y03/w15/d2-18 shapes; window 1 not taken, 89a) | none | - | as commit 2 [inference: 3a moves no `with`/eval ordering] | - | none at 3a |
| X4 | listed at 76a; for 3b or later engine work (428) | [LOST] | none | - | as commit 2 [inference] | - | none at 3a |
| RS2 escape | "c3a3-10/11 (predates patch 03; an in-CMP option exists that reverses part of patch 01's skip)" (77a) | [S] a closure that outlives its holder reads `arguments` by eval | `3a-15-escape-closure` | `function` | `object` (the holder's frame is gone; the enclosing binding answers) | `function` (the overlay captures the arrow's hoisted var) | **away** |
| Program-scope walk | "c3a3-13 (predates)" (77a) | [S] an indirect eval run while a holder's frame is live reads `arguments` | `3a-25-program-walk` | `undefined` | `function` (a program frame has no position, so the walk takes the holder's frame, `E/JSContext.cs` L718-738) | `undefined` | **away** |
| Program-scope walk | "c3a3-12 (made by patch 03; engine fix only)" (77a) | [S] the same indirect eval in tail position of a held holder | `3a-27-program-walk-tail` | `undefined` | `function` | `undefined` | **away** |
| (the walk at the base) | none; a control | a function's eval var, then an indirect eval it calls | `3a-26-program-walk-base` (DIAG) | `undefined` | `number` | `number` | unmoved (a base residual, outside 3a) |

**The engine fixes, written down for 3b or later engine work (77a)** [S]: (E-1) the program-scope walk: in
`TryResolveDirectEvalBinding` (`E/JSContext.cs` L699-743), a program-scope frame that is global code (an indirect eval,
a script, a `Function` body) ends the walk instead of taking its position from the frame below; (E-2) the RS2 escape: a
lexically filtered capture of frame bindings for closures created in a holder (`E/CallFrames.cs` L512-529 captures every
frame on the stack); (E-3) the tail form: a frame-binding hand-over to the trampoline (`B/Function/JSFunction.cs`
L1038-1055), so that a holder's tail call need not be held. None is made (77a); owner point #3 asks whether the redo
changes that.

## 5. The development checks' snippets (D1, D2) and step d's (94a)

### 5.1 The set

`rb2b/snippets-3a/`: 32 snippets, each a Script printing one line `<name> => <value>` (`devcheck-v13.py`'s answer form),
written by `rb2b/work/design3a/gen_snippets.py` (y04's text cut mechanically from transcript L1024 and asserted);
`expected.tsv` in `devcheck-v13.py`'s form (`<id> TAB DECISIVE|EXPECT|DIAG TAB <3a's predicted value> TAB <snippet>`);
`expected-rows.tsv` (predicted 3a, node v22, edition, commit 2 with its basis, direction, mechanism, basis, and the
sha256 of the output text v13 hashes for step d's row, `"<name> => <value>\n# exit=0\n"`, `check-step-v13.py` L337-339);
`SHA256SUMS` (the 32 files and both expected files) and `MANIFEST.sha256` (the 32 `.js` files only, the form
`run-step-v13.sh` L343-351 reads, so that a reviewed revision of a predicted answer changes no hashed snippet).

| Group | Snippets | Written from |
|---|---|---|
| Y: y04 and its diagnostics | `3a-01-y04` (y04's text, byte-exact, sha256 of the text `844df8c1...`), `-02` indirect (diag-11), `-03` direct at a Script's top (diag-18), `-04` `f(7, 8)` (diag-16), `-05` the outer arrow reads first (diag-01/12), `-06` h has no block function (diag-02/13), `-07` eval in h (diag-03/14), `-08` g reads without eval (diag-04/15) | transcript L1024: y04's text, and the diagnostics' one-line descriptions (their texts are [LOST]); **owner point #2** |
| K: the block-function `arguments` binding | `-09` the enclosing arguments untouched, `-10` an arrow at program scope, `-11` a write before the block, `-12` a parameter closure of a function with parameter expressions, `-13` before and after in an arrow, `-14` a simple function's copy-out (53b, Static) | B.3.2.1; `DynamicReason.BlockFunction`'s text; K14's merged entry |
| F: the arrow's eval | `-16` V015's shape (the arrow names x only in eval code), `-17` an arrow's eval declares `arguments`, `-18` a closure over an arrow's eval var, `-32` the arrow names x in its own code | FF5's rows and V015's text |
| C: controls | `-19` V012's shape, `-20` strict, `-21` an arrow's parameter eval (test262's shape), `-22` `with` and eval, `-23` a parameter eval's var | the bundle's rows V012, V017, V018; test262's eval-code/direct |
| R: residuals [S] | `-15` RS2 escape, `-24` X3-K tail form (DIAG), `-25`, `-27` program-scope walk, `-26` the walk at the base (DIAG) | 77a's words (section 4) |
| W: the walk and the map | `-28` every common form (classes, private names, static blocks, generators, async, templates, optional chains, labels, destructuring, for-in/of, switch, try, regexp, `new.target`), `-29` a for-let iteration read by eval (H-1), `-30` an async arrow's own eval (H-5, F-3a-7), `-31` an async arrow holder (F-3a-7) | 74a's walk and map; `code-map-3a.md` H-1 to H-6 |

**DECISIVE** controls (read first at D1): `3a-01` (y04), `-09`, `-13`, `-14`, `-16`. **DIAG** (recorded, never
deciding): `3a-24` (a resource limit; a process crash would show as no answer), `3a-26` (the base's own answer is
the reading). Every other row EXPECT.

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
| 3a-18-arrow-eval-closure | `3:undefined` | same | same | same | unmoved |
| 3a-19 to 3a-23 | as node | `inner\|outer`, `undefined`, `param\|undefined`, `o`, `param\|param\|outer` | as node | as node | unmoved |
| 3a-24-tail-depth (DIAG) | `RangeError` | `RangeError` | none set (resource limit) | `function` | **away** (residual) |
| 3a-25-program-walk | `function` | `undefined` | `undefined` | `undefined` | **away** (residual) |
| 3a-26-program-walk-base (DIAG) | `number` | `undefined` | `undefined` | `number` | unmoved |
| 3a-27-program-walk-tail | `function` | `undefined` | `undefined` | `undefined` | **away** (residual) |
| 3a-28 to 3a-32 | as node | `2,1,3,5,,6,7,8,1,x1,true,TypeError,fin,true,function`, `0,1,2`, `4:number`, `function\|undefined`, `2:1` | as node | as node | unmoved |

**Totals**: 12 toward (01-05, 07, 08, 11, 12, 13, 16, 17), 4 away residuals (15, 24, 25, 27), 16 unmoved. **Where node
v22 departs from the edition** (01-05, 07, 08, 11, 13): V8 hoists a `var arguments` into an arrow that holds a block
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
  them [inference: commits 1 to 2 change the parse and the early errors, not these lowerings]) and at 3a.

## 6. B-1 probes 3a needs (to be added to the probe manifest before RB-4)

Under 95a/99a a B-1 probe carries node v22's answer and must not move at any commit, so **only shapes where node,
the edition and commit 2 agree and 3a must not move them** are probes; 3a's designed moves are snippets (compared
against the reference and the previous commit). `rb2b/b1probes-3a/` (`probes-3a.js` in the bundle's `tt(id, source)`
form, `expected-3a.tsv`, `manifest-3a.tsv`; node's answers taken with RB-1b's own prelude, epilogue and
`oracle-b1.js`, read only, by `rb2b/work/design3a/gen_probes3a.py`), written from the merged words of RS2, FF5 and
K14's entry, no window-1 name or text:

| Probe | node v22 | Pins | Commit 2 equal to node [inference] |
|---|---|---|---|
| `rs2-arrow-block-arguments-enclosing` | `"function\|object"` | M4: the enclosing binding untouched | medium-high |
| `rs2-arrow-block-arguments-program` | `"function\|undefined"` | M4 at program scope (read by property: `typeof globalThis.arguments`) | medium |
| `rs2-function-block-arguments-eval` | `"function\|function"` | 53b's Static alias, read directly and by eval | high |
| `rs2-strict-arrow-eval-var` | `"undefined"` | no Dynamic answer in strict code | high |
| `rs2-arrow-param-eval-arguments` | `"param\|undefined"` | M2/M3 on an arrow's parameter eval | high |
| `rs2-with-direct-eval` | `"o"` | `with` unchanged | high |
| `rs2-arrow-eval-shadowed-var` | `"2:1"` | M2 where the base already shadows | medium |
| `rs2-arrow-eval-closure` | `"3:undefined"` | M2 with a closure | medium |
| `rs2-for-let-direct-eval` | `"0,1,2"` | the map's key rule (H-1) | medium-high |

A probe whose commit-2 answer is not node's would DIFF at commit 1 already (99a) and stop; the session takes only those
it accepts on this column, or holds the rest for the reference run's reading [S]. **RB-1b's set at 3a** [inference]:
every `blockargs-*`, `ff*`, `de3-*`, `pn1-*`, `dup-*`, `msg-*` and `dynfn-*` probe MATCHes at 3a as at commit 2, with
one exception to check: **`blockargs-arrow-non-simple-after`** (`(a = 1) => { { function arguments() { return 'fn'; } }
return typeof arguments + '|' + arguments(); }`, manifest `"function|fn"`): at the base the copy-out is skipped for a
non-simple arrow (`FastCompiler.cs` L769-774) and the arrow's hoisted var stays `undefined` (3.5), so `arguments()`
throws [inference, medium], a DIFF at commits 1, 1a and 2 under 99a; 3a gives `"function|fn"` (MATCH). This is RB-1b's
probe, reported to the session (SESSION-RESPONSE item F-2), not changed here. RB-1b's held probes
`blockargs-arrow-simple`/`-non-simple` (edition `"object|function"`, node `"undefined|function"`) would DIFF at the
reference and commits 1 to 2 and MATCH at 3a, by the same reading.

## 7. Predictions per step

Population facts are `design-1-1c.md` section 8's. **Against the reference**, every step adds 3a's moves below to the
moves `design-1-1c.md` 8.1-8.2 and `design-2.md` section 4 predict for commits 1, 1a and 2; **against commit 2**, only
3a's moves. A move outside them, or one of them at another answer, stops (Q-155-7; step c under 90a).

### 7.1 Step a (the parse corpus at P and K)

**No move against commit 2**: P is the library's parse (3a changes no parser), K is acceptance by the compiler, and 3a
changes no early error. The new code runs at every K compile (the walk and the map): a walk gap throws at the first
input (3.2) and a key collision throws, either a K refusal of an input commit 2 accepts, which stops; predicted none
[inference; risk 1 and 2, section 11].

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
| Engine vectors | **`semantics/scopes/ff5/0004`** classified divergence -> match; every other vector unmoved [scan: the vectors reaching an arrow's eval or a block function `arguments` are `annex-b.vectors` L70 (a simple function: Static), `arguments.vectors` L117, `private-names.vectors` L115, `super.vectors` L676 (class code: strict), `super.vectors` L632 (an object method's arrow eval of `super.constructor`: rule (b) moves the activation owner only)] | plus commits 1 to 2's | C1 FF5, part E (listed) |
| Bundle probes | **`V015-FF5` `2` -> `1`**; V003, V004, V012-V014, V016, V017, V028 unmoved | plus commits 1 to 2's | C1 FF5, section 6 (listed) |
| B-1 probes (99a) | read against the manifest: every probe MATCH; `blockargs-arrow-non-simple-after` DIFF at commit 2 and MATCH at 3a [inference] (section 6) | - | 99a |
| Snippets (94a) | **16 rows move**: 12 toward (section 5.2), 4 away residuals (15, 24, 25, 27); 16 unmoved | the same 16 (commits 1 to 2 move none [inference]) | owner point #1; 77a |
| Window 1 | not taken (89a) | - | 89a |

Under 98a the two listed moves are allowed by allow-file rows (section 8). The 16 snippet moves are **not admitted
against the reference** (94a: "the list names no snippet"), so without an admission before 3a's first gated step they
stop step d and come to the owner as Q-155-7, as R-4 and 77a's "known wrong answers that go to Q-155-7 at step d"
foresaw; owner point #1.

### 7.5 Steps e (from the real populations)

**Populations** [scan, `rb2b/work/design3a/scan-out/reach3a-summary.json`]: e-eval-neg 347 files (all parsed by acorn),
e-annexb-neg 1,051 (35 excluded by `escan.js`'s rule, 12 refused by acorn), e-class-neg 2,962 (708 refused by acorn,
all but 2 negative; class code is strict). **Reach of 3a's mechanisms** (`scan3a.js`: a block function `arguments`
by holder kind; a sloppy direct eval in an arrow; an eval only in a nested arrow; a tail call in a holder; an indirect
eval in a holder; block functions `arguments` inside eval texts):

| Step | Reached files | Which | Prediction (rows) | Why |
|---|---|---|---|---|
| e-eval-neg | 15 of 347 | 12 `eval-code/direct/arrow-fn-*` (an arrow's parameter eval; M2/M3), 3 `new.target-arrow.js`, `super-call-arrow.js`, `super-prop-arrow.js` (an arrow's body eval in tail position; no frame binding, so no hold) | **694 = 660 / 34 / 0**, equal to the reference and commit 2 | the 12 assert the edition's answers 3a keeps (an arrow's own environment, `globalThis.arguments` unchanged); the 3 assert a SyntaxError from the eval, which rule (b) does not reach [inference] |
| e-annexb-neg | 1 of 1,051 | `annexB/language/function-code/block-decl-func-skip-arguments.js` (two simple functions and one with `..._`) | **2102 = 1999 / 99 / 4**, equal | the file fails at the base (its first IIFE, a simple function, asserts the pre-2021 reading; `Issue912P3Char`'s header comment at `783e5759`) and fails at 3a at the same first assertion (Static under 53b) [inference]; no other file holds a block function `arguments`, an arrow's eval, or a holder's tail call |
| e-class-neg | 0 of 2,962 | - | **5924 = 5144 / 747 / 33**, equal | strict code: no SloppyDirectEval, no Annex B alias |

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
| d | `d\|snippet\|3a-01-y04` ... `3a-17-arrow-eval-arguments` (12 toward rows) | the output's sha256 at commit 2 | the predicted output's sha256 (`expected-rows.tsv`) | **only if the owner admits them** (owner point #1, option 1 or 2) | 5.2 |
| d | `d\|snippet\|3a-15`, `-24`, `-25`, `-27` (4 away rows) | as above | as above | **only if the owner admits them as known wrong answers** (owner point #1, option 1) | 4, 5.2 |

Steps a, b, c and e: no row (section 7).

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
- Such a holder resolves a tail call inside its frame-pop try when the model says a
  direct eval or a with statement stands within it, so the binding it registers on its
  frame stays visible to eval code nested in it (answer 77a).

Known wrong answers remain for 3b or later engine work (77a): a closure that outlives its
holder, an indirect eval run above a holder's frame, and deep tail recursion in a holder.

<the two attribution trailers, exact, last: inserted only into the message file written at commit time ($TRAILERS_FILE), which the message check reads>
```

## 10. Owner-reserved points (drafted questions; nothing asked)

### `Q-155-57+ (RB-2b, provisional number) #1`: 3a's designed moves at step d

> "SJL-15.5 (commit 3a): 74a designs 3a to move the block-function `arguments` family (K14, 'no row; expected no move')
> toward the edition, and FF5's arrow eval with it. The redone design predicts 16 moves of its step-d snippets against
> commit 2: 12 toward the edition (y04 `undefined:function` -> `function:function`, as 76a recorded the design and
> edition answer; node v22 answers like commit 2 there, since V8 hoists a `var arguments` into such an arrow), and 4
> known wrong answers 77a asked to record (an escaping closure, an indirect eval over a holder's frame twice, deep tail
> recursion). 94a stops step d on a snippet a commit is designed to move, and 98a allows a move against commit 2 only
> when admitted against the reference and predicted, in an allow file written before 3a's first gated step. The
> admissions 3a ran under at B-1 (78a/78b, the 2026-12-09 list) are lost. How should these moves be read?"

1. **"Admit all by row before 3a (Recommended)"**: after the design's review, a dated text and companion list written
   before 3a's first gated step admit exactly the 16 rows at their predicted answers, the 12 as the edition's (with
   the clause and node's answer beside each), the 4 as known wrong answers for 3b or later engine work (77a, rules line
   428), as 79a did for 3b; the allow file names them; any other move, or one of them at another answer, stops at
   Q-155-7.
2. **"Admit the toward moves only"**: the 12 are admitted as in option 1; the 4 residual snippets stop step d and come
   to you as Q-155-7 with their answers, as 77a's words say.
3. **"Ask at the stop"**: nothing is admitted before; 3a runs and stops at step d; Q-155-7 then carries the real answers
   (the session's reading R-4 at rules line 399); a dated text and a retake follow.
4. **"Leave K14 unmoved at 3a"**: 3a makes the eval changes only (rows FF5 and RS2's SloppyDirectEval, with V015 and
   `ff5/0004`, which the list admits); the block-function `arguments` lowering and its snippets wait for a later commit.
   Departs from 74a's "a new lowering for the block-function `arguments` binding".

*Seen before drafting*: 74a, 76a, 77a, 79a, 94a, 95a, 98a, 99a; rules lines 399, 402, 410, 428; transcript L1024;
the recovered report's correction C (3a's 132 previous-commit NOTEs at B-1); node v22's answers
(`rb2b/work/design3a/node-answers.tsv`); the base's bridge rule (`BridgeScopes.cs` L27-33). *Blocks*: 3a's allow file
and first gated step (RB-6); asked after this design's review, since options 1 and 2 name its rows. *Interplay*: RB-1b's
drafted `Q-155-57` (the held B-1 probes where node departs from the edition) bears on the same family; option 1 here
does not need it, since the snippets are compared with the reference and commit 2, not with node.

### `Q-155-57+ (RB-2b, provisional number) #2`: y04's surviving text in a snippet that runs at step d

> "SJL-15.5 (commit 3a): 3a's development snippets re-take y04's program text (window-1 probe
> y04-eval-read-nested-gated.js, surviving byte-exact in the session transcript) and seven diagnostics built on it. Under
> 94a every snippet hashed before RB-4 also runs at each step d, the reference's included. 89a's dated text (drafted at
> RB-2a) says y04's text 'is not taken at step d, as a window-1 probe or as a new B-1 probe' and leaves the development
> snippets to the 3a design, and 95a writes K14's B-1 probes 'from the merged words alone (no window-1 name or text)'.
> May y04's text run at step d as a 3a snippet?"

1. **"Yes, as a named 3a snippet (Recommended)"**: `3a-01-y04` keeps the text byte-exact and says where it comes from;
   it is a snippet, neither a window-1 probe nor a B-1 probe; it pins the shape 76a and 77a turn on.
2. **"Re-derive from the answers' words"**: the y04 family is rewritten from 76a's and 77a's words alone (an outer arrow
   holding a block function `arguments` tail-calls an inner arrow whose nested eval reads `arguments` before and after
   the inner arrow's own block); the transcript text is not used.
3. **"Development checks only"**: the y04 family runs in D1/D2 and not at step d (it is hashed after RB-4 as a separate
   development set); departs from 94a's "At step d as well".

*Seen*: 89a, 94a, 95a; the 89a dated-text draft (`rb2a/dated-2026-12-11-window1-lost.md` L188-L189); transcript L1024.
*Blocks*: the snippet set's hash, which must precede RB-4; so it is asked with RB-1b's questions, before RB-4.

### `Q-155-57+ (RB-2b, provisional number) #3`: the residuals' fixes in the redo's 3a

> "SJL-15.5 (commit 3a): 77a took patch 03 (in the compiler folder) and recorded three away shapes, writing the engine
> fixes down for 3b or later engine work, with 'no change outside the compiler folder now'; not taken were 'Add escape
> fix, then retake' and 'Allow an engine fix'. The redone design keeps 77a's choice and predicts the same kinds of
> wrong answers (an escaping closure; an indirect eval over a holder's frame, one of them made by the tail-call hold;
> deep tail recursion in a holder). Should the redo's 3a fix any of them?"

1. **"No, as 77a (Recommended)"**: 3a stays in the compiler folder with the tail-call hold; E-1 to E-3 (section 4) are
   written down for 3b or later engine work.
2. **"The escape fix in the compiler folder"**: closures a holder creates carry its frame bindings (the compiled code
   calls the engine's existing capture); fixes `3a-15`; the capture takes every frame on the stack, so the review must
   show no closure then reads a caller's eval binding.
3. **"The engine fix outside the compiler folder"**: E-1 in `E/JSContext.cs` (global code ends the frame walk); fixes
   `3a-25` and `3a-27`; a path outside the compiler folder in 3a (76a: 'it comes back to the owner').
4. **"Both 2 and 3"**.

*Seen*: 76a, 77a, rules line 428, `code-map-3a.md` 5.3-5.4. *Blocks*: the candidate's code (RB-6), not the snippet set.

## 11. Risks the review should test

1. **The map's keys** (H-1 to H-5): a Dynamic reference the lowering reaches under an offset the map lacks would use
   commit 2's lowering silently; the review traces every `AstIdentifier` the bridge and the for-loop pass make for a
   reference in an arrow with an eval or a holder (`ForLoopPreparation.cs` L652-949), and the async-arrow offset (H-5).
2. **The walk's exhaustiveness**: the static table against `SyntaxKind`'s 83 members (a missing kind throws at the first
   compile: a step-a stop, not a wrong answer).
3. **M2's consistency throw**: where the base's detectors and the model differ (an eval only in a nested arrow: 0 files
   in the e populations [scan]; the parse corpus not scanned) the walk's crossed boundaries must equal the entries.
4. **M4's outer binding**: the "commit 2's read at the holder's position" rule for every holder position (arrow in an
   arrow, in a parameter initialiser, at program scope, in eval code, in a class field's arrow, which is strict).
5. **M5's catch**: a rethrowing catch must not change exception identity, `finally` order or generator/async bodies;
   the IL generator's rule (`VisitTryCatchFinally.cs` L16-21) is read from the code map, not re-traced here.
6. **Rule (b)**: an arrow's eval in a derived constructor (`super()`), in a class field (strict), nested evals
   (`TryGetNestedDirectEvalText`'s guards), and `CaptureEvalVarEnvNames` for an arrow body.
7. **The answers** (5.2): every commit-2 column marked [inference] is read at RB-4/RB-5 before 3a's allow file is
   written; the residual answers (15, 24, 25, 27) rest on the engine's walk as read, not run.
