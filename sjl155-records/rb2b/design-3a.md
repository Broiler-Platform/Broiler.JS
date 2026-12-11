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
- **Inputs.** `rb2b/facts-3a.md` (sha256 `30583f5b...` as read; `008fcaef...` since fix round 2 relabelled its own
  draft question Q-155-58, no fact changed; every surviving fact of 3a, each quote checked) and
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
  finding with its outcome; the review's scratch and scans are kept in `rb2b/work/review-evidence/`. **Fix round 2**
  (2026-12-11, after the independent verifier): the verifier's blocking problem (3.2's per-entry reason derivation
  contradicted the model; corrected, with everything that rests on it re-derived and traced) and its two nits (K5's
  quote, section 1; the dated text's line numbers, Q-155-59) are fixed, and the three questions are numbered Q-155-58 to
  Q-155-60 (section 10); section 12.2 lists them. The text before round 2 is `rb2b/work/pre-fix-2/design-3a.md`
  (`a9755937...`; all pre-round-2 files in `rb2b/work/pre-fix-2/`, `PRE-FIX.sha256`). **Fix round 3** (2026-12-11, after
  the second review's two read-only lenses, model soundness and predictions): `CreatesArguments`' clause 2 restated as the
  model's own test (3.2); the `arguments` branch and the holder cell's outer binding follow the model's entries, under
  `with` too (3.3, 3.5); the function whose `Parameters` scope binds a name keeps the base's lowering for its own
  entries (3.3); eval code's top level joins R-3a-3 and the chain's limits are R-3a-4 (section 4); 13 snippets added
  (`3a-39` to `3a-51`); section 12.3 lists each finding. The text before round 3 is `rb2b/work/pre-fix-3/design-3a.md`
  (`fe47fb20...`; all pre-round-3 files in `rb2b/work/pre-fix-3/`, `PRE-FIX.sha256`).
- **Tags.** `[code]`: read at `783e5759` by `git show` (paths: `C/` = `Broiler.JS/Broiler.JavaScript.Compiler/`, the
  compiler folder; `E/` engine, `RT/` runtime, `L/` LinqExpressions, `B/` BuiltIns, `P/` Parser, `F/`
  `Broiler.ECMAScript/Broiler.ECMAScript.Frontend/`, `X/` ExpressionCompiler, as `code-map-3a.md` section 0).
  `[RECORDED]`: a surviving record's answer (cited). `[scan]`: this stage's population scan
  (`rb2b/work/design3a/scan3a.js`, node v22's bundled acorn, over the pinned test262 tar `f58ce791...` extracted
  under `rb2b/work/design3a/t262/`). `[oracle]`: node v22.23.5 (`rb2b/work/design3a/run-node.js`,
  `gen_probes3a.py`). `[spec]`: this design's trace of ECMA-262 (the clause named), the edition column. `[inference]`:
  this design's reading, deciding nothing. `[open]`: not settled on paper; left to the review or the development check
  named. `[LOST]`: existed, no surviving text. `[S]`: a session point with its alternative not taken.
  `[simulation]` (fix round 2): `rb2b/work/fix2/trace-reasons.js`, a JavaScript re-statement over node v22's acorn of
  the model's dynamic-entry rules at `783e5759` (3.2), not the library: it shows what the cited code gives on a shape,
  deciding nothing; at fix round 3, `rb2b/work/fix3/trace3.js`, the same restatement that also reports the alias kinds,
  the entry mixes and the holder facts 3.2, 3.3 and 3.5 now rest on (`run-traces3.sh`, outputs beside it).
- **Status.** A draft for the RB-2 review (three read-only lenses, a fixer, an independent verifier) under 87a. No
  candidate exists; nothing here was built or run but node v22 and the scans under `rb2b/work/design3a/`. Owner-reserved
  points are drafted as questions in section 10, numbered by the session **Q-155-58**, **Q-155-59** and **Q-155-60**
  (NEXT_Q `Q-155-57` is RB-1b's drafted question for the held B-1 probes, `s155/b1probes/held-q155-57/`). Nothing here
  is asked, admitted or decided.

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
Broiler.JS's compiler | **no row**; expected no move"; K5 "FF5: `(eval)(...)` as a direct call (`SL:4190-4192`) |
**no row** beyond FF5's arrow (V015)" (predeclared.md section 7 L181 at `18345e2b`, verbatim);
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
| **AB1** (:43), the `arguments` alias only | 53b's test `alias.Kind == BindingKind.Arguments` and 59b's walk for the alias's variable scope | `AnnexBAlias(Declaration)` (its `Kind`), `ScopeOf`, `ParentOf`, `Scope.Kind`, `FactsOf(node).Kind` | `FastCompiler.cs` L790-799; `VisitBlock.cs` L28-49 (the pending Annex B names) | no move for every other alias (they keep `AnnexBFunctionNames`; AB1's rest is a later 3x commit's); **K1's form "an arrow with non-simple parameters" moves for the name `arguments`** (3.5 item 3; 7.4), K1's other forms unmoved |
| **K14** (no row) | the new lowering of the block-function `arguments` binding (74a) | as RS2 | as RS2 | **moves toward the edition** (section 7); Q-155-58 |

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
| `C/Declarations/FastCompiler.CreateFunction.cs` | the eval-shadow boundary from the model (L327-338); the holder's created binding made after the parameters, in the body scope, and registered on the frame after the parameter initialisers have run (3.5 item 1; the eval shadows' own registration, L418-424, precedes them); the frame-held tail call (L469-480, 3.6) |
| `C/Expressions/FastCompiler.VisitIdentifier.cs` | `TryResolveEvalShadow` gated by the reference's answer (L22-131); the `arguments` branch routes a Dynamic answer by its first entry 3a lowers, BlockFunction through the holder's binding and an arrow's SloppyDirectEval through the eval shadow at that boundary, before `TryGetBlockScopedArguments` and the base's routes, and under `with` as the with lookup's fallback (L336-432; 3.3) |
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
+// Each entry's reason, as the model builds its entries (DeclarationsWalk L636-644, L885-887, L1102-1111; the
+// Parameters entry's two meanings, SemanticModel L1221-1232): a function's or arrow's own body eval adds its
+// Parameters scope unless its variable environment is separate (parameter expressions), then its Function scope.
+private static DynamicReason EntryReason(SemanticModel model, Scope entry, string name)
+{
+    if (entry.Kind == ScopeKind.With)
+        return DynamicReason.With;
+    var env = model.EnvironmentOf(entry.Node);
+    var reason = entry.Kind switch
+    {
+        ScopeKind.Function => env.DirectEvalInBody,
+        ScopeKind.Parameters => env.DirectEvalInParameters
+            || (env.DirectEvalInBody && !model.FactsOf(entry.Node).HasParameterExpressions),
+        _ => throw Refuse(entry, name),               // no other kind is a dynamic entry
+    } ? DynamicReason.SloppyDirectEval : DynamicReason.BlockFunction;
+    if (reason == DynamicReason.BlockFunction && name != "arguments")
+        throw Refuse(entry, name);                    // BlockFunction gains `arguments` alone
+    return reason;
+}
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
- **Each entry's reason** [S; corrected at fix round 2, 2026-12-11, after the verifier] (the Frontend gives
  `Resolution.DynamicScopes` as a list of `Scope` and one `Resolution.Reason`, the innermost entry's: PublicAPI L130,
  L133 [code]). The other entries' reasons are derived by the model's documented rule (`F/SemanticModel.cs` L1139-1144
  [code]: "`With` for a `ScopeKind.With` scope, `SloppyDirectEval` for a scope a sloppy direct `eval` may add to, and
  `BlockFunction` for one that may gain only `arguments` ... a scope that may gain both ways has `SloppyDirectEval`")
  and by what each scope kind stands for (L1221-1232 [code]: "a `ScopeKind.Function` entry is the function's own
  VariableEnvironment, where its body holds such a call and the environment is separate (FunctionDeclarationInstantiation
  step 30); a `ScopeKind.Parameters` entry stands for one of two environments, never both: where the function's
  `EnvironmentFacts.DirectEvalInParameters` is true, its calleeEnv ... and otherwise the parameters' environment itself,
  which is also the body's VariableEnvironment (step 29.d)"; for `arguments` alone, "the `ScopeKind.Function` scope where
  the environment is separate, and otherwise the `ScopeKind.Parameters` scope, whose reason is `BlockFunction`"). The
  model's own construction says the same [code: every function and arrow gets a `Parameters` scope,
  `F/DeclarationsWalk.cs` L2077; a sloppy body eval adds the `Function` scope where `HasSeparateVariableEnvironment` and
  otherwise the `Parameters` scope, and a parameter eval adds the `Parameters` scope, to `gaining`, L636-644; a created
  `arguments` alias adds the `Function` scope where separate and otherwise the `Parameters` scope to `argumentsGains`,
  L885-887; the lookup tests `gaining` (SloppyDirectEval) before `argumentsGains` (BlockFunction, the name `arguments`
  only), L1102-1111; `HasSeparateVariableEnvironment` is `HasParameterExpressions` for a function or arrow,
  `F/DeclarationTables.cs` L439]. So, for an entry whose scope node is the function or arrow `fn`:
  - a `With` entry gives **With**;
  - a `Function` entry gives **SloppyDirectEval** where `EnvironmentOf(fn).DirectEvalInBody`, and **BlockFunction**
    otherwise;
  - a `Parameters` entry gives **SloppyDirectEval** where `EnvironmentOf(fn).DirectEvalInParameters`, or where
    `EnvironmentOf(fn).DirectEvalInBody` and not `FactsOf(fn).HasParameterExpressions`, and **BlockFunction** otherwise;
  - a BlockFunction entry arises only for the name `arguments`.

  The derivation is exact for every entry the model makes, not only the innermost: a `Function` entry exists only
  where the environment is separate, so a body eval puts it in `gaining`; a `Parameters` entry outside `gaining` can
  only be an `argumentsGains` one. **The walk throws** (a K refusal of an input commit 2 accepts, section 7.1) where an
  entry's scope kind is not `With`, `Function` or `Parameters`; where a derived BlockFunction entry belongs to a name
  other than `arguments`; or where the innermost derived reason differs from `Resolution.Reason` (the derivation and
  the model must not disagree). Predicted: it never throws (the trace below). `HasSloppyDirectEvalEntry` (some entry
  derived SloppyDirectEval) is computed from these, and so, since fix round 3, is `FirstLowered`: the first entry that is
  neither `With` nor a SloppyDirectEval entry of the function whose `Parameters` scope binds the name (that scope read from
  `Resolution.Fallback`'s scope node), which the `arguments` route and M2's check read (3.3). `HasParameterExpressions` is read at the walk from
  `model.FactsOf(fn)`, a `FunctionFacts` member that FF2's field 5 places at commit 3 ("3 (FunctionFacts.HasSimpleParameterList,
  ParameterNames, HasParameterExpressions)") and that `design-2.md` 2.3 leaves to commit 3 ("`HasParameterExpressions`
  stays commit 3's") [S]. *Not taken:* (a) the pre-fix-2 rule (a `Parameters` entry SloppyDirectEval only where
  `DirectEvalInParameters`): it assumed some functions have no separate `Parameters` scope, which L2077 contradicts, and
  gave BlockFunction for the body-eval entry of every sloppy function or arrow without parameter expressions (a simple
  list, or a non-simple one without expressions such as `(...r)` or `({a})`, L2059-2060), so the walk would have thrown on
  V015, `ff5/0004`, 26 of the 38 snippets and every corpus row with such an eval, and `CreatesArguments` would have made
  holders of them (trace below); (b) "`Parameters`: SloppyDirectEval where `DirectEvalInParameters` or
  `DirectEvalInBody`", equal on every entry the model makes (a separate-environment function's body eval and its
  `arguments` gain both go to its `Function` scope), but resting on that consequence of the construction rather than on
  L1221-1232's documented rule; (c) `FactsOf(fn).HasSeparateVariableEnvironment`, the member L642 itself reads and
  equal here, but row FF4's member, which 3a does not take; (d) keeping only the innermost reason (`CreatesArguments`
  and M2 need to know whether any entry is a BlockFunction or SloppyDirectEval one).
- **Holder facts** [S]: commit 2's per-function map (`FunctionFactsOf`, keyed by the function node's offset, a
  collision and a miss throwing, `design-2.md` 2.3) carries, per function and arrow, `DirectEvalInParameters`,
  `DirectEvalInBody`, `DirectEvalOrWithWithin` (`F/SemanticModel.cs` L1458, L1462, L1480 [code]) and **`CreatesArguments`**
  [corrected at fix round 3, 2026-12-11, after the second review]: true, in sloppy code only, when **(clause 2, the rule)**
  a block function named `arguments` has the function as its variable scope by 59b's walk (`ArgumentsAliasVarScopeOf`:
  from `ScopeOf(declaration)` up `ParentOf` past `Block`, `Catch`, `Switch`, `For`, `With`, `ClassBody` and
  `FunctionName` scopes to the first `Function`, `Parameters`, `Script`, `Module` or `StaticBlock` scope (the public
  `ScopeKind` members, PublicAPI L146-157 [code]); a composition of public answers, 59b), that scope is a function's or an
  arrow's (`FactsOf(varScope.Node).Kind` neither `Script` nor `EvalCode`), and `AnnexBAlias` of that declaration is of
  kind **`BindingKind.BlockFunctionAlias`** (53b: read the model's answer). That alias is the binding the declaration's
  evaluation creates ("an alias whose binding does not exist until its evaluation creates it", `F/SemanticModel.cs`
  L612-614 [code]), and for `arguments` in function code the only alias that puts a scope into `argumentsGains`
  (`F/DeclarationsWalk.cs` L878-887 [code]); it is also the library's own oracle (`model.AnnexBAlias(declaration) is not
  { Kind: BindingKind.BlockFunctionAlias }` before `argumentsGains`, `Broiler.ECMAScript.Frontend.Tests/SemanticModelTests.cs` L2190-2197 at `783e5759` [code]). Every
  other answer makes no holder: a **null** alias (Annex B does not admit the declaration: a parameter that binds the
  name, an arrow's among them; a lexical conflict; a generator or async function; strict code: `F/SemanticModel.cs`
  L583-597 [code]; snippet `3a-38`); the **`Arguments`** binding (a function whose VariableEnvironment is its
  parameters', 53b; `3a-14`); and an **existing `var` or top-level function declaration** of the name in the variable
  scope (kind `Var` or `Function`: `AnnexBExisting`, `F/DeclarationsWalk.cs` L968-981 [code], returns the first
  non-lexical declaration of the name before it considers the `Arguments` binding, and the model then answers the
  name's references Static: the declaration's evaluation writes that binding, which the base's copy-out already does;
  unmoved controls `3a-39` (an arrow's `var arguments`), `3a-40` (an arrow's top-level `function arguments`) and `3a-41`
  (a function with parameter expressions and a body `var arguments`)). **(Clause 1, a cross-check)** [S]: some
  `DynamicEntry` with derived reason BlockFunction names the function's `Function` or `Parameters` scope; the walk throws
  where such a function is not a holder by clause 2, so clause 1 is asserted **contained in** clause 2 [code: a
  BlockFunction entry exists only for a scope in `argumentsGains`, which only a created `arguments` alias puts there,
  L878-887; trace below]. It is not asserted equal: a holder whose scope is also an eval boundary gets a SloppyDirectEval
  entry ("the wider gain", L1104 before L1110) and is a holder by clause 2 alone (`3a-33`, `3a-27`, `3a-07`, `3a-31`),
  and a holder whose `arguments` only eval code reads has no compiled Dynamic answer (`3a-24`, y04's `h`). *Not taken:*
  (a) "not the `Arguments` binding" alone (true for a null alias too; it would make a holder of `(arguments) => { {
  function arguments() {} } ... }`, whose eval code would then read the function, where node and the edition read the
  parameter); (b) **the pre-fix-3 text**, "`AnnexBAlias` non-null and not of kind `Arguments`" (second review, MS-1): it
  also admitted the existing-declaration aliases above, in an arrow, in a function with parameter expressions and in a
  simple function with a body `var arguments`, for which the model answers Static and gains nothing; M4 would have made
  a cell, sent the declaration's evaluation into it and left the Static reads on the declared binding, so `3a-39` to
  `3a-41` were undetermined on paper [simulation, fix round 3: that text adds holders in those 3 snippets and in 5 of
  the review's shapes, and in no row of any population]; (c) equality of the two clauses as the check (above). Under
  the pre-fix-2 derivation clause 1 would also have made a holder of every sloppy function or arrow without parameter
  expressions that has a body eval (`3a-14`'s, `3a-22`'s and `ff5/0006`'s `f`, y04's `g`, `3a-38`'s `g`): M4 would have
  given each a cell and M5 would have held its tail calls.
- **The derivation traced** [simulation: `rb2b/work/fix2/trace-reasons.js`, a JavaScript re-statement over node v22's
  acorn of `F/DeclarationsWalk.cs` L611-646, L846-892, L913-981, L1079-1112 and L2066-2077 at `783e5759`, not the
  library; its outputs `snippets-trace.txt`, `shapes-trace.txt` and the `*-summary.txt` files beside it]. Every
  Dynamic answer it finds has each entry's derived reason equal to the model's membership (`gaining` or
  `argumentsGains`), and the walk's throw condition never holds: in the 38 snippets (58 answers), 20 named shapes
  (V015 = `ff5/0004`, `ff5/0005`, `ff5/0006`, the step-c tests of 7.3, RB-1b's `blockargs-arrow-non-simple-after`), the
  e-step populations' 4,395 files (3,650 parsed by acorn), the parse corpus's 53,893 sloppy Script rows (49,316 parsed;
  3,972 answers), the engine vectors and bundle probes (106,588 parsed), and RB-1b's B-1 probes and snippets with this
  design's. Under the pre-fix-2 rule the same trace throws on 26 snippets, 13 of the 20 shapes, 184 e-step files, 467
  corpus rows and 20 vector or probe rows. The named shapes:

| Shape | Dynamic answers (entries, innermost first) | Derived (fixed) | Pre-fix-2 derivation | Holder |
|---|---|---|---|---|
| V015 = `ff5/0004` `function f() { var x = 1; (() => eval('var x = 2'))(); return x; }` | `eval` in the arrow: [`Parameters`(arrow)], Reason SloppyDirectEval (a simple arrow's body eval, L642) | SloppyDirectEval: equal | BlockFunction: throws | none |
| `ff5/0006` `function f() { eval('function g() {...}'); return g(); }` | `eval`, `g`: [`Parameters`(f)] SloppyDirectEval | SloppyDirectEval | throws; f a holder by clause 1 | none (M5 does not hold f, 3.6) |
| `3a-14` (a simple function's copy-out and its eval) | `eval`: [`Parameters`(f)] SloppyDirectEval; `arguments` Static (53b's alias is the `Arguments` binding) | SloppyDirectEval | throws; f a holder | none (53b) |
| `3a-16` | `eval` (twice): [`Parameters`(g)] SloppyDirectEval | SloppyDirectEval | throws; g a holder | none |
| `3a-17` | `eval`, `arguments`: [`Parameters`(g)] SloppyDirectEval, fallback Static (f's `arguments`) | SloppyDirectEval: the `arguments` branch takes M2's shadow (3.3) | throws; g a holder | none |
| `3a-19` | `eval`, `x`: [`Parameters`(f)] SloppyDirectEval | SloppyDirectEval | throws; f a holder | none |
| `3a-22` | `eval`: [`With`, `Parameters`(f)] Reason With; `o`: [`Parameters`(f)] SloppyDirectEval | With, SloppyDirectEval | `o` throws; f a holder | none |
| `3a-26` | `eval` (twice): [`Parameters`(f)] SloppyDirectEval | SloppyDirectEval | throws; f a holder | none |
| `3a-32` | `eval`, `x`: [`Parameters`(g)] SloppyDirectEval, fallback Static (f's `x`) | SloppyDirectEval: M2 shadows f's `x` at g | throws; g a holder | none |
| `3a-33` | `arguments` (twice), `eval`: [`Parameters`(g)] SloppyDirectEval (the scope is in both sets; SloppyDirectEval "the wider gain") | SloppyDirectEval | throws | g, by clause 2 only (59b's walk, a created alias) |
| `3a-35` | `eval`, `x` in the parameter arrow: [`Parameters`(arrow)] SloppyDirectEval | SloppyDirectEval | throws; the arrow a holder | none |
| `3a-36` | `eval` in g: [`Parameters`(g)]; `eval` in h: [`Parameters`(h), `Parameters`(g)], all SloppyDirectEval | SloppyDirectEval | throws; g and h holders | none (M5 holds g by clause (ii)) |
| `3a-38` | `eval`: [`Parameters`(g)] SloppyDirectEval (no alias: a parameter named `arguments`) | SloppyDirectEval | throws; g a holder against DS-8's fix | none |
| `3a-01` (y04) | `eval` in g: [`Parameters`(g)] SloppyDirectEval | SloppyDirectEval | throws; g a holder | h and the outer arrow, by clause 2 |
| `3a-27` | `eval` (twice): [`Parameters`(g)] SloppyDirectEval | SloppyDirectEval | throws | g, by clause 2 |
| `3a-13`, `3a-09`, `3a-10`, `3a-11` | `arguments`: [`Parameters`(g)] BlockFunction | BlockFunction: equal under both rules | no throw | g, by both clauses |
| `3a-12`, `3a-34`, RB-1b's non-simple arrow | `arguments` in the body: [`Function`(fn)] BlockFunction (separate environment, L887) | BlockFunction | no throw | fn, by both clauses |
| `3a-21`, `3a-23` (a parameter eval) | [`Parameters`(fn)] SloppyDirectEval | SloppyDirectEval: equal under both rules | no throw | none |

  No predicted answer of section 5.2, 6 or 7 changes: they were written for the mechanism this rule now gives (the
  pre-fix-2 text predicted these answers, but its own rule would have refused 26 of the 38 snippets, V015 and `ff5/0004` before any lowering ran).
- **Fix round 3's trace** [simulation: `rb2b/work/fix3/trace3.js` over the same inputs and the 51 snippets,
  `run-traces3.sh`; outputs `snippets-trace3.txt`, `shapes3-trace.txt` (the second review's shapes, `shapes3.txt`),
  `shapes2-trace3.txt` and the `*-summary3.txt` files]: the reason derivation's counts above are unchanged (no throw
  anywhere; under the pre-fix-2 rule 32 of the 51 snippets, 467 corpus rows, 184 e-step files and 20 vector or probe
  rows); clause 1 is contained in clause 2 in every unit; the pre-fix-3 clause-2 text adds holders only in `3a-39` to
  `3a-41` and five review shapes. The entry mixes and holder facts 3.3 and 3.5 now route occur only in the snippets that
  name them (`3a-42` to `3a-51`, and the program-scope holders `3a-10` and `3a-31`) and in: one corpus row with a
  non-arrow function's own entry (`T052239` `test/staging/sm/Function/function-name-method.js`, a function with parameter
  expressions whose body eval meets its own parameters: the base's lowering, 3.3), the three program-scope holders among
  the step-c shapes (unchanged, 7.3) and the held B-1 probe `rs2-arrow-block-arguments-program` (a program-scope holder
  read after its block). No e-step file, vector, bundle probe, proposed B-1 probe or RB-1b file reaches them.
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
+    // reference gets a shadow chain only when the model answers Dynamic with SloppyDirectEval entries; the chain is built
+    // at exactly the boundaries those entries name (innermost first), found by the walk below, and a walk that crosses
+    // another boundary set throws: the model and the lowering must not disagree on where a direct eval's var may land.
+    // Compared are the SloppyDirectEval entries only, less one of the function whose Parameters scope binds the name
+    // (that function's own body eval keeps the base's lowering: the walk returns false inside it, L50-61); BlockFunction
+    // entries are M4's cells (3.5), With entries the with lowering's.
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
             // against facts' SloppyDirectEval entries as above (by FunctionOffset) before the chain is built
```

**An eval boundary inside a holder** (second review, P-2; `3a-51`: `var h = () => { var g = () => { eval(""); return
typeof arguments; }; var b = g(); { function arguments() {} } return b + "|" + g(); }`). g's `arguments` answers
[`Parameters`(g) SloppyDirectEval, `Parameters`(h) BlockFunction], a mix the pre-fix-2 rule refused and the corrected
one admits. The walk crosses g's boundary only (h has no eval of its own), meets h's cell in h's body scope (flagged
`IsEvalShadow`) and reuses it as the outer binding (L50-56 [code]), so g's shadow forwards to h's cell and that cell to
f's arguments object; the check compares g's boundary with the one SloppyDirectEval entry and passes. Answer
`object|function` (the edition's; node and commit 2 `undefined|function`): a toward move.

**The `arguments` branch routes a Dynamic answer by the model's entries** [S] (review of 2026-12-11: at `783e5759` the
branch, `VisitIdentifier.cs` L336-432, returns before `TryResolveEvalShadow` is reached at L434, an arrow's read going to
`TryGetStaticIdentifierVariable` (L395-396) or `MaterializeArgumentsBinding()` (L431) [code]; lifting the exclusion
alone would change nothing, and under rule (b) the eval's `var arguments` would land on a fresh binding of the arrow's
frame while the compiled read kept the enclosing object: `3a-17` would answer `object:object`. Second review, fix round
3: the route is chosen by the first entry 3a lowers, not by `Innermost` alone, it stands before
`TryGetBlockScopedArguments`, and it serves a non-arrow holder and a read under `with`). For an `arguments` reference the
map answers Dynamic, its **3a entries** are its `DynamicScopes` entries less the `With` entries and less a
SloppyDirectEval entry of the function whose `Parameters` scope binds `arguments` (below). The first 3a entry decides:
**BlockFunction** reads that holder's cell (3.5 item 5); **SloppyDirectEval** (an arrow's eval boundary) reads the eval
shadow of `arguments` at that boundary, made by `TryResolveEvalShadow`'s chain step (in a holder that is its own
boundary, the cell itself, 3.5 item 1), whose outer is the next 3a entry's binding or, after the last, the model's
fallback (the enclosing function's materialised binding). Where `With` entries come first, the base's with-object
lookup (`ResolveWithObject`, L415-429) stays first and 3a's binding is its fallback in place of
`MaterializeArgumentsBinding()`. With no 3a entry (only `With` entries: RS2's `With` part, 3b's; or only the binding
function's own entry) the base's branch runs unchanged, and so does a Static answer.

```diff
 // Expressions/FastCompiler.VisitIdentifier.cs, the `arguments` branch, after the class-field check (L343-344) and before
 // TryGetBlockScopedArguments (L355) [sketch]
+            // Row RS2 (commit 3a): an `arguments` reference the model answers Dynamic is read through 3a's bindings, chosen
+            // by its first entry 3a lowers (With entries, and the binding function's own entry, left out): BlockFunction
+            // through the holder's created binding (3.5 item 5); an arrow's SloppyDirectEval through the eval shadow at that
+            // boundary, chained outward by the model's entries (in a holder that is its own boundary, the created binding
+            // itself, 3.5 item 1). Under a `with` the with-object lookup stays first and this binding is its fallback.
+            // It stands before TryGetBlockScopedArguments, which would meet an enclosing holder's body-scope cell before a
+            // nested boundary's shadow, and before the direct-eval check, so a holder at eval code's top level reads its cell.
+            if (TryGetReferenceFacts(identifier, out var argFacts) && argFacts.FirstLowered is { } first
+                && (first.Reason == DynamicReason.BlockFunction
+                    ? TryGetCreatedArguments(first.FunctionOffset, out var argBinding)
+                    : TryGetArgumentsEvalShadow(identifier, argFacts, out argBinding)))  // false where no outer binding exists
+            {
+                var read = throwIfMissing && argBinding.ReadExpression != null ? argBinding.ReadExpression : argBinding.Expression;
+                return argFacts.Innermost == DynamicReason.With ? WithObjectLookupOr(identifier, read) : read;
+            }
             if (withBoundaries.Count == 0 && TryGetBlockScopedArguments(out var lexicalArguments))
```

`TryGetArgumentsEvalShadow` is `TryResolveEvalShadow`'s walk and chain for `arguments` without its with guard: that guard
(L34) exists because a general name under `with` is resolved at run time, while this binding is the with lookup's
compile-time fallback, which stands outside the `with` object anyway. `WithObjectLookupOr` is the base's with block
(L415-429) with its fallback passed in.

The assignment paths (`VisitAssignmentExpression.cs` L195-197, L368-436, L708-712) route an `arguments` target the same
way [open: the review lists each path's own `arguments` handling]. **At program scope** no compile-time scope declares
`arguments`, so the walk finds no outer binding, the SloppyDirectEval route returns false ("undeclared name: nothing to
forward to", L95-96 [code]) and the base's run-time lookup stays (L404-407): `3a-21` and the 12 test262
`eval-code/direct/arrow-fn-*` files (top-level arrows with a parameter eval) are compiled as at commit 2 [inference].

**The binding function's own entries keep the base's lowering** [S] (second review, MS-4). A function or arrow with
parameter expressions and a sloppy body eval has a separate VariableEnvironment, and the model answers its own
parameters' names read in its body (and a non-arrow one's `arguments`) Dynamic [`Function`(fn)] SloppyDirectEval with
the parameter as fallback (the library's own test, `function f(a = 1) { eval(""); return a; }`,
`Broiler.ECMAScript.Frontend.Tests/SemanticModelTests.cs` L1918-1920 at `783e5759` [code]). The base's
`TryResolveEvalShadow` returns false for a binding inside the boundary (L50-61 [code]) and 3a keeps that: such an entry
(a SloppyDirectEval entry of the function whose `Parameters` scope binds the name) is left out of the consistency check
and of the `arguments` route, and the reference reads its binding as at commit 2. So the chain is built at exactly the
boundaries of the **other** SloppyDirectEval entries. The edition's separate environment (FunctionDeclarationInstantiation
step 28: the eval's `var a` is a new binding beside the parameter) is row FF4's, not 3a's. Rule (b) (3.4) still gives
such an arrow its activation; its eval's `var a` then reuses the parameter (`GetImmediateVarEnvNames` includes the root
scope's parameters, `FastFunctionScope.cs` L789-815 [code]), as a non-arrow function's does at the base: `3a-48`
(`(a = 1, g = () => a) => { eval("var a = 2"); return a + ":" + g(); }`) answers `2:2` at 3a and at commit 2, whose
overlay path reaches the visible parameter too [inference, medium], where node and the edition give `2:1`; `3a-49` is
the same shape in a non-arrow function, a base answer 3a keeps (DIAG). *Not taken:* excluding such arrows from rule (b)
(the commit-2 path it would keep reaches the same parameter, so the shape would not change, and rule (b) would be split
by a fact FF4 owns). Reach [simulation, fix round 3]: one corpus row (`T052239`, a non-arrow function, unchanged), no
arrow in any population.

**Under `with`** [S] (second review, MS-3). Rule (b) puts an arrow's eval `var` on the arrow's frame. A general name read
under `with` is resolved at run time (`ResolveIdentifier`, `E/JSContext.cs` L1598-1631 [code]), which consults the frame
bindings eval code made (`TryResolveDirectEvalBinding`, L1633-1636) before the overlay, so it finds that binding:
`3a-47` (`var x` under `with` in an arrow with its own eval; [`With`, `Parameters`(arrow) SloppyDirectEval]) answers the
edition's `1|0` at 3a, where commit 2's var reached the enclosing `x` (`1|1` [inference, medium]): a toward move.
`arguments` under `with` has a compile-time fallback (L415-429), which the route above replaces by 3a's binding: `3a-45`
(the arrow's own eval declares `arguments`; [`With`, `Parameters`(arrow) SloppyDirectEval]) answers `number|object` (the
edition and node; commit 2 `number|number`, the eval's var having reached f's eagerly materialised binding [inference,
medium]) and `3a-46` (a holder read under `with`; [`With`, `Parameters`(arrow) BlockFunction]) answers `function` (the
edition and node; commit 2 `object`, its static lookup refusing the hoisted var outside the with boundary, L263-288
[inference, medium]): two toward moves. A `With` entry **between** two 3a entries (a holder or an eval boundary inside a
`with` that is itself inside another holder or boundary) is not routed: the cell's or shadow's outer forwards past that
`with` object, which is RS2's `With` part (3b's): residual R-3a-4 [S] (section 4), no snippet, in no population
[simulation].

**Eval code's top level** [S] (second review, MS-5). An arrow at the top level of sloppy eval code (compiled with
`BridgeGoal.Eval`, `FastCompiler.cs` L132 [code]) has the eval program as its `RootScope`, and the model's fallback there
is Inherited (`F/DeclarationsWalk.cs` L1114 [code]). The route above stands before the base's direct-eval check
(L374-377), so a holder there reads its cell; the cell has no compile-time outer (the caller's binding is reached only by
the run-time lookup, 3.5 item 2), so before its block a read gives `undefined` and a write is dropped, where the edition
reaches the caller's binding: residual R-3a-3 [S], extended to eval code's top level. `3a-50` (`return eval("(() => {
var r = typeof arguments; { function arguments() {} } return r + '|' + typeof arguments; })()")` in a function) answers
`undefined|function` at 3a, at commit 2 (`TryGetBlockScopedArguments`, L355, finds the arrow's hoisted var before the
direct-eval check, because the arrow's scope is not its `RootScope` there [inference, medium]) and in node; the edition
gives `object|function`: unmoved.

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
   instead of `object|function`). It is registered on the holder's frame **after the parameter initialisers have run**
   (its own registration statement after `bodyInits`; the eval shadows' registration, `CreateFunction.cs` L418-424,
   precedes them) [S; fix round 3], so eval code run from the body finds it through `TryResolveDirectEvalBinding`, which
   looks through it while uninitialised (`E/JSContext.cs` L723-729 [code]). The order matters where the holder's
   parameters hold a direct eval (second review, MS-2's P5; `3a-44`: `((a = eval("var arguments = 1")) => { var r =
   typeof arguments; { function arguments() {} } return r + "|" + typeof arguments; })()`, entries [`Function`(arrow)
   BlockFunction, `Parameters`(arrow) SloppyDirectEval]): the parameter eval's `var arguments` lands in the arrow's
   parameter-level eval shadow of `arguments` (the calleeEnv binding, FunctionDeclarationInstantiation step 19),
   registered before the parameter initialisers; the cell, registered after them under the same name, then wins for
   eval code run from the body (`CallFrames`' registration keys by name, L436-437) and forwards to that shadow until the
   block runs (item 2): `number|function`, the edition's (node `undefined|function`). A parameter closure that runs eval
   code after the body has begun then finds the cell where the edition reads the calleeEnv binding: part of residual
   R-3a-4 [S] (section 4; no snippet, in no population [simulation]). It is kept out of the compile-time overlay (`IsEvalShadow`,
   `GetVisibleVariables`), as eval shadows are: the overlay's `globalVars` read takes a variable's own `Value`
   (`E/JSContext.cs` L1639 [code]) and would read an uninitialised cell as `undefined` instead of forwarding.
   **One binding per holder** [S]: a holder that is also its own eval-shadow boundary (the model gives its scope
   SloppyDirectEval, "the wider gain") has one `arguments` binding, not a shadow beside a cell. `TryResolveEvalShadow`'s
   walk meets the cell (flagged `IsEvalShadow`) in the body scope before the boundary and takes it as the shadow
   (L50-56, L124-125 [code]); a nested boundary chains its shadow to it; `CreateCreatedArguments` returns an existing
   own eval shadow of `arguments` instead of making a second; the frame registration names it once, after the parameter
   initialisers (`CallFrames`' registration keys by name, so a second registration would win, L436-437 [code]). The declaration's evaluation
   (item 3) and the eval's `var arguments` (rule (b)) both initialise that one binding. Snippet `3a-33` (a holder with
   its own eval that reads `arguments` before its block: edition `object|function`, node `undefined|function`).
2. **Its outer binding** is the binding the model's next entry outward names [S; fix round 3, second review MS-2].
   Walking outward from the holder's body: (i) the holder's own parameter-level eval shadow of `arguments` where its
   parameters hold a direct eval (`DirectEvalInParameters`: the `Parameters` SloppyDirectEval entry after the holder's
   `Function` BlockFunction entry; `3a-44`); then, through the enclosing arrows up to the first non-arrow function,
   (ii) an arrow that is an eval-shadow boundary (a SloppyDirectEval entry): its eval shadow of `arguments`, made there
   by M2's chain step (3.3) and forwarding by the same rule, which that arrow's own eval initialises under rule (b)
   (`3a-42`, `3a-43`: the outer arrow's `eval("var arguments = 1")`, so the holder reads `number` before its block, the
   edition's answer; node and commit 2 `undefined`), or (iii) another holder (a BlockFunction entry): its cell; and at
   the end, the model's fallback: the enclosing non-arrow function's materialised binding (`MaterializeArgumentsBinding`
   on the arrow's `RootScope`, `CreateFunction.cs` L111-119), for a non-arrow holder (a function with parameter
   expressions) its own parameters' materialised binding, and at program scope or eval code's top level none. M2's
   consistency check (3.3) compares this chain with the 3a entries of every `arguments` reference in the holder. Where no
   arrow eval boundary lies between, the chain is what the first draft named, commit 2's read at the holder's position
   with the holder ignored, so nothing outside a holder or such a boundary reads differently from commit 2 [S]. *Not
   taken:* that first-draft rule as the whole rule (the pre-fix-3 text): it skipped an enclosing arrow's eval boundary,
   so `3a-42` would have read f's arguments object (`object|function`), matching neither node (`undefined|function`) nor
   the edition (`number|function`); the global object's property at program scope (it would move a program-level
   `arguments` read, which 3a does not own).
   **At program scope and at eval code's top level** (fix round 3) commit 2's route is the run-time lookup
   (`VisitIdentifier.cs` L404-407; L374-377 in eval code) and no compile-time binding exists, so the cell has no outer: before the block a read gives `undefined` (a throwing read too) and a
   write is dropped (`RT/EvalShadowVariable.cs`, the null-outer case [code]), where the edition creates a global
   property (an unresolvable sloppy PutValue), node v22 gives `function|undefined` for
   `(() => { arguments = 5; { function arguments(){} } return typeof arguments; })() + "|" + typeof globalThis.arguments`
   (review of 2026-12-11) and commit 2 writes the arrow's hoisted var; and a global property `arguments` set without a
   declaration is not read before the block; in eval code's top level a read before the block gives `undefined` where
   the edition reaches the caller's binding (`3a-50`, unmoved, 3.3). **Residual R-3a-3 [S] of this design**, a known
   difference (section 4) [S]; *not taken:* a global outer binding (the compiler has no `JSVariable` for an
   undeclared global name; making one is a runtime change outside the folder).
3. **The declaration.** A block function named `arguments` whose 59b variable scope is a holder: its evaluation sets
   `cell.Value = fobj` (initialising the cell), in place of the copy-out (`AppendAnnexBOuterBindingAssignments`);
   `VisitBlock` makes no hoisted var `arguments` for the holder (step 1's cell replaces it). The base's non-simple arrow
   special case (`FastCompiler.cs` L684-690, L769-774) stays for the name `eval` (K1, AB1's rest) and for a non-holder's
   `arguments` (an arrow whose own `var arguments` is the alias, kind `Var`: as at commit 2), and goes for a holder's
   `arguments`. **This moves K1's form "an arrow with non-simple parameters"** (K1, verbatim in section 1) for the name
   `arguments`, which K14's family also covers: at the base the declaration is bound block-locally and the copy-out is
   skipped, so after the block the arrow's hoisted var is still `undefined` [code: `BridgeScopes.cs` L205-206,
   `CreateFunction.cs` L389-391, `VisitBlock.cs` L31-49, `FastCompiler.cs` L684-690, L769-774]; at 3a the cell holds
   the function. Its predicted moves (7.4): RB-1b's snippet `s12-blockargs` (row `ba-arrow-non-simple-after`,
   `THROWS TypeError` -> `function|fn`), RB-1b's B-1 probe `blockargs-arrow-non-simple-after` (a DIFF at the reference
   and commits 1 to 2, a MATCH at 3a, 99a), and this design's `3a-34`. Under predeclared.md section 7, "A move under a K
   marked **no row** stops the step"; Q-155-58 counts them.
4. **53b's alias test.** In a non-holder, the copy-out of a block function `arguments` reads
   `AnnexBAlias(declaration)`: an alias of kind `BindingKind.Arguments` (or identity with `EnvironmentOf(fn).Arguments`)
   is the materialised arguments binding, which the copy-out overwrites as at the base (10.2.11; `Issue971Tests` at
   `783e5759` assert it); an alias of kind `Var` or `Function` (an existing declaration of the name; fix round 3,
   `3a-39` to `3a-41`) keeps the base's copy-out, whose outer-binding search finds that declaration
   (`GetAnnexBOuterBinding`, `FastCompiler.cs` L868-896 [code]); no alias (a parameter named `arguments`) skips, as the
   base's `ParameterNamesContain` did. This replaces `name.Equals("arguments") && currentFunction is { IsArrowFunction: false }`
   (L790) with the model's answer, as 53b chose.
5. **References.** A reference whose answer is Dynamic with innermost reason BlockFunction reads the innermost holder's
   cell (`GetValue`; a throwing read `GetValueChecked`); `typeof` keeps `GetValue`; an assignment writes `SetValue`
   (forwarding until the block has run); `delete arguments` stays as the base lowers it (a declarative binding: `false`).
   The route stands in the `arguments` branch before `TryGetBlockScopedArguments` (L355) and the base's static and
   materialised routes, with M2's SloppyDirectEval route (3.3) [S; fix round 3: `TryGetBlockScopedArguments` walks up to
   the function root past an arrow's scopes, so in the base's order it would meet an enclosing holder's body-scope cell
   before a nested boundary's own shadow (`3a-51`'s `g`), and at eval code's top level it runs before the direct-eval
   check (`3a-50`); a lexical `arguments` in an inner block makes the model's answer Static, which never takes the
   route]. Under `with` the cell is the with lookup's fallback (3.3; `3a-46`).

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
not-taken "Add escape fix" kind, Q-155-60); (c) the base detectors as the predicate (53b: read the model).

### 3.7 What 3a keeps

The `with` lowering (`VisitWithStatement.cs`, its fallback overlay and the run-time lookup; only the compile-time
fallback of an `arguments` read under `with` becomes 3a's binding where the model gives 3a entries, 3.3); `TryGetStaticIdentifierVariable`
(RS1's `GetVariable` half, 3b's); `MaterializeArgumentsBinding` and the eager materialisation of `CreateFunction.cs`
L400-403 (FF3); the direct-eval overlay `CaptureDirectEvalBindings` (L640-647) and its run-time half; every Annex B alias
other than `arguments`; K1's forms ("an arrow's parameter, an arrow with non-simple parameters, a later lexical
declaration") except a holder's non-simple arrow form for the name `arguments`, which 3a moves (3.5 item 3); the
binding function's own SloppyDirectEval entries (3.3); the engine (77a).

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
| **R-3a-3** [S] | none (this design's; review of 2026-12-11; extended at fix round 3, second review MS-5) | a holder arrow at program scope or at eval code's top level, where no compile-time binding lies outward: before its block a write to `arguments` is dropped, and a read gives `undefined` where the edition reaches a global property or the caller's binding (3.3, 3.5 item 2) | `3a-50-eval-code-holder` (eval code's top level, the read form); none for program scope | `function\|undefined` (program, the write form); `undefined\|function` (`3a-50`) | as node for both | `function\|undefined` [inference]; `undefined\|function` [inference, medium] | none predicted for either; the edition (`function\|number`; `object\|function`) not reached |
| **R-3a-4** [S] | none (this design's; fix round 3, second review MS-2 and MS-3) | the limits of the `arguments` chain (3.3, 3.5): (i) a `With` entry between two of 3a's entries (a holder or an eval boundary inside a `with` that is inside another holder or boundary): the forwarding skips that `with` object (RS2's `With` part, 3b's); (ii) a holder whose parameters hold a direct eval: a parameter closure that runs eval code after the body has begun finds the cell (one frame registration per name, 3.5 item 1) where the edition reads the calleeEnv binding | none (known differences; no row of any population reaches either [simulation, fix round 3]) | - | - | - | none predicted |

**The engine fixes, written down for 3b or later engine work (77a)** [S]: (E-1) the program-scope walk: in
`TryResolveDirectEvalBinding` (`E/JSContext.cs` L699-743), a program-scope frame that is global code (an indirect eval,
a script, a `Function` body) ends the walk instead of taking its position from the frame below; (E-2) the RS2 escape: a
lexically filtered capture of frame bindings for closures created in a holder (`E/CallFrames.cs` L512-529 captures every
frame on the stack); (E-3) the tail form: a frame-binding hand-over to the trampoline (`B/Function/JSFunction.cs`
L1038-1055), so that a holder's tail call need not be held. None is made (77a); Q-155-60 asks whether the redo
changes that. E-2 would also cover R-3a-1 [inference: the closure would carry the arrow's frame binding]; R-3a-2 has
no engine fix written here beyond E-3.

## 5. The development checks' snippets (D1, D2) and step d's (94a)

### 5.1 The set

`rb2b/snippets-3a/`: 51 snippets (32 first drafted, 6 added and 4 revised by the fixer after the review of 2026-12-11:
`3a-33` to `3a-38`; `3a-01`'s wording of its source, `3a-18`'s caught read, `3a-24`'s holder-clause-only form,
`3a-26`'s non-tail call; 13 added at fix round 3 after the second review: `3a-39` to `3a-51`, group M), each a Script printing one line `<name> => <value>` (`devcheck-v13.py`'s answer form),
written by `rb2b/work/design3a/gen_snippets.py` (y04's text cut mechanically from transcript L1024 and asserted);
`expected.tsv` in `devcheck-v13.py`'s form (`<id> TAB DECISIVE|EXPECT|DIAG TAB <3a's predicted value> TAB <snippet>`);
`expected-rows.tsv` (predicted 3a, node v22, edition, commit 2 with its basis, direction, mechanism, basis, and the
sha256 of the output text v13 hashes for step d's row, `"<name> => <value>\n# exit=0\n"`, `check-step-v13.py` L337-339,
and, since fix round 2, a last column with each snippet's Dynamic answers and their derived reasons, 3.2, which fix round
3 extends with the entry mixes and holder facts of 3.3 and 3.5);
`SHA256SUMS` (the 51 files and both expected files), `MANIFEST.sha256` (the 43 unconditional `.js` files, `3a-09` to
`3a-51`, in the form `run-step-v13.sh` reads, so that a reviewed revision of a predicted answer changes no hashed
snippet) and **`MANIFEST-y04-conditional.sha256`** (the eight y04 snippets `3a-01` to `3a-08`, apart: **conditional on
Q-155-59**, so that either answer can be hashed: under option 1 the session merges them into the step-d
manifest before RB-4; under option 2 they are replaced by re-written snippets with no `y04` in their names and no
window-1 file name in their comments, hashed before RB-4; under option 3 they are hashed after RB-4 as a separate
development set and never enter the step-d manifest).

| Group | Snippets | Written from |
|---|---|---|
| Y: y04 and its diagnostics, **CONDITIONAL on Q-155-59** | `3a-01-y04` (y04's text as transcript L1024 quotes it, sha256 of the text `844df8c1...`; byte-equality with the lost probe file cannot be proven), `-02` indirect (diag-11), `-03` direct at a Script's top (diag-18), `-04` `f(7, 8)` (diag-16), `-05` the outer arrow reads first (diag-01/12), `-06` h has no block function (diag-02/13), `-07` eval in h (diag-03/14), `-08` g reads without eval (diag-04/15) | transcript L1024: y04's text, and the diagnostics' one-line descriptions (their texts are [LOST]); **Q-155-59** |
| K: the block-function `arguments` binding | `-09` the enclosing arguments untouched, `-10` an arrow at program scope, `-11` a write before the block, `-12` a parameter closure of a function with parameter expressions, `-13` before and after in an arrow, `-14` a simple function's copy-out (53b, Static) | B.3.2.1; `DynamicReason.BlockFunction`'s text; K14's merged entry |
| F: the arrow's eval | `-16` V015's shape (the arrow names x only in eval code), `-17` an arrow's eval declares `arguments`, `-18` a closure over an arrow's eval var, `-32` the arrow names x in its own code | FF5's rows and V015's text |
| C: controls | `-19` V012's shape, `-20` strict, `-21` an arrow's parameter eval (test262's shape), `-22` `with` and eval, `-23` a parameter eval's var | the bundle's rows V012, V017, V018; test262's eval-code/direct |
| R: residuals [S] | `-15` RS2 escape and `-25`, `-27` program-scope walk (shapes re-derived [S] from 77a's names), `-18` R-3a-1, `-24` and `-37` R-3a-2 (DIAG), `-26` the walk at the base (DIAG) | 77a's names; this design's residuals (section 4) |
| N: added by the fixer [S] | `-33` a holder that is its own eval boundary, `-34` a holder arrow's parameter closure (K1's non-simple arrow), `-35` an arrow's body eval inside a parameter initialiser, `-36` a tail call from an arrow whose eval declared into its frame, `-38` a parameter named `arguments` (no holder) | the review of 2026-12-11; B.3.2.1 |
| M: added at fix round 3 [S] | `-39` to `-41` an existing `var arguments` or top-level `function arguments` (alias kind `Var` or `Function`; no holder; unmoved controls), `-42` a holder under an arrow's eval boundary, `-43` that arrow reading past the holder, `-44` a holder with its own parameter eval, `-45` an arrow's eval `arguments` read under `with`, `-46` a holder read under `with`, `-47` an arrow's eval `var` read under `with`, `-48` an arrow with parameter expressions whose body eval meets its own parameter, `-49` the same in a function (DIAG), `-50` a holder at eval code's top level, `-51` an eval boundary inside a holder | the second review of 2026-12-11; B.3.2.1; FunctionDeclarationInstantiation steps 19 and 28 |
| W: the walk and the map | `-28` every common form (classes, private names, static blocks, generators, async, templates, optional chains, labels, destructuring, for-in/of, switch, try, regexp, `new.target`), `-29` a for-let iteration read by eval (H-1), `-30` an async arrow's own eval (H-5, F-3a-7), `-31` an async arrow holder (F-3a-7) | 74a's walk and map; `code-map-3a.md` H-1 to H-6 |

**DECISIVE** controls (read first at D1): `3a-01` (y04; under Q-155-59's options 2 and 3, its re-written or
separately hashed counterpart), `-09`, `-13`, `-14`, `-16`. **DIAG** (recorded, never deciding): `3a-24` and `3a-37`
(a resource limit; a process crash would show as no answer), `3a-26` and `3a-49` (the base's own answer is the reading). Every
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
| 3a-39-arrow-var-arguments | `undefined\|function` | same | same | same | unmoved |
| 3a-40-arrow-top-function-arguments | `function\|function` | same | same | same | unmoved |
| 3a-41-nonsimple-var-arguments | `object\|function` | same | same | same [inference, medium] | unmoved |
| 3a-42-holder-under-arrow-eval | `number\|function` | `undefined\|function` | `number\|function` | `undefined\|function` | toward |
| 3a-43-arrow-eval-reads-past-holder | `number\|number` | `undefined\|number` | `number\|number` | `undefined\|number` [inference, medium] | toward |
| 3a-44-holder-param-eval | `number\|function` | `undefined\|function` | `number\|function` | `undefined\|function` [inference, medium] | toward |
| 3a-45-arrow-eval-arguments-with | `number\|object` | `number\|object` | `number\|object` | `number\|number` [inference, medium] | toward |
| 3a-46-holder-with-read | `function` | `function` | `function` | `object` [inference, medium] | toward |
| 3a-47-arrow-eval-var-with | `1\|0` | `1\|0` | `1\|0` | `1\|1` [inference, medium] | toward |
| 3a-48-arrow-param-expr-own-param | `2:2` | `2:1` | `2:1` | `2:2` [inference, medium] | unmoved (a base answer; FF4's) |
| 3a-49-function-param-expr-own-param (DIAG) | `2:2` | `2:1` | `2:1` | `2:2` [inference, medium] | unmoved (a base answer) |
| 3a-50-eval-code-holder | `undefined\|function` | `undefined\|function` | `object\|function` | `undefined\|function` [inference, medium] | unmoved (R-3a-3 [S]) |
| 3a-51-eval-arrow-in-holder | `object\|function` | `undefined\|function` | `object\|function` | `undefined\|function` | toward |

**Totals** (51): 22 toward (01-05, 07, 08, 11, 12, 13, 16, 17, 32, 33, 34, 42-47, 51), 6 away residuals (15, 25, 27
under 77a's names with shapes re-derived [S]; 18, 24, 37 this design's R-3a-1 and R-3a-2 [S]), 23 unmoved (among them
26, 48, 49 and 50, where 3a keeps an answer that is not the edition's); of the moves, seven (01-05, 07, 08) are
conditional on Q-155-59. **Where node v22 departs from the edition**: 15 rows (01-05, 07, 08, 11, 13, 33, 42-44, 50,
51), plus `3a-24` and `3a-37`, where the edition sets no answer: V8 hoists a `var arguments` into an arrow that holds a block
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
  y04 snippets only under Q-155-59's option 1 (or their re-written counterparts under option 2).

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
input (3.2), a key collision throws, M2's consistency check (crossed boundaries against the model's SloppyDirectEval
entries, the binding function's own left out; for `arguments`, a holder cell's chain against its references' 3a
entries, 3.3, 3.5 item 2) throws, clause 1 outside clause 2 throws (3.2),
and the walk's reason check throws where an entry is not of kind `With`, `Function` or `Parameters`, where a derived
BlockFunction entry names another name than `arguments`, or where the innermost derived reason differs from
`Resolution.Reason` (3.2, as corrected at fix round 2); each is a K refusal of an input commit 2 accepts, which stops.
Predicted none [inference; risks 1 to 3, section 11]. For the reason check the prediction is also traced
[simulation, 3.2]: over the corpus's 53,893 sloppy Script rows (49,316 parsed by acorn, 3,972 Dynamic answers) the
corrected derivation equals the model's membership on every entry and never throws, where the pre-fix-2 derivation
would have refused 467 rows (every sloppy function or arrow without parameter expressions that has a body eval, as
`ff5/0004`'s arrow). Fix round 3's trace of the same rows [simulation, `rb2b/work/fix3/corpus-summary3.txt`]: clause 1
lies in clause 2 everywhere; no row has a BlockFunction/SloppyDirectEval entry mix, a `With` entry before or between 3a's
entries, a holder under an arrow eval boundary, a holder's own parameter eval, a holder at program scope or an eval
text's top level, or a holder the pre-fix-3 clause-2 text alone would make; one row (`T052239`, a non-arrow function
with parameter expressions whose body eval meets its own parameters) has the binding function's own entry, which keeps
the base's lowering (3.3). The 4,577
rows acorn refuses are not traced [inference: mostly negative syntax tests, which the compiler refuses before the
walk]. **Reach** (the review's scan of 2026-12-11 over the 53,893 sloppy Script rows of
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
`CompilerTests` L2078-2079 (an arrow's eval reads a `let`). Each of these programs, and `DirectEvalClosureScopeTests`'
functions, `Issue966InertEvalTests` L82-86 and `Issue971Tests` L37 (a simple function's body eval beside a block
function `arguments`), was traced through 3.2's corrected derivation [simulation, `rb2b/work/fix2/shapes-trace.txt`]:
every sloppy body eval in a function or arrow without parameter expressions gives a `Parameters` entry derived
SloppyDirectEval, equal to the model's, so the walk accepts them and no holder is made; under the pre-fix-2 derivation each would have failed to
compile (class code, `Issue814...`'s arrows among it, is strict and has no Dynamic answer). Fix round 3's trace of the same
programs [simulation, `rb2b/work/fix3/shapes2-trace3.txt`] finds none of the entry mixes 3.3 and 3.5 now route; its three
program-scope holders (`Issue912P3Char`'s arrow, `Issue971Tests`' arrow row, RB-1b's non-simple arrow) read
`arguments` only after their blocks, so R-3a-3 is not reached. Also reached (second review): `Issue828WithClosureUnscopablesTests`
L46 (`function make_adder_with_eval() { with (env) return eval('y => eval("x + y")'); }`, asserting `"510"`): the arrow
is eval code's and has a body eval, so the reason check, rule (b) and M5's clause (ii) reach it; unmoved [inference]:
rule (b) changes only the frame the eval code's declarations are registered on (`E/JSContext.cs` L1133-1135, L1256,
L1325), `x + y` declares nothing, and a direct eval in tail position runs inline. `Issue859Tests` L366
(`(()=>eval('super()'))()`) is class code, strict: not reached. **The timing test**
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
| Snippets (94a), this design's | **28 of 51 move**: 22 toward (5.2), 6 away residuals (15, 25, 27 under 77a's names, shapes [S]; 18, 24, 37 this design's R-3a-1, R-3a-2 [S]); 23 unmoved; 7 of the toward moves (01-05, 07, 08) only if Q-155-59 keeps the y04 snippets at step d | the same 28 (commits 1 to 2 move none [inference]) | Q-155-58; 77a |
| Snippets (94a), RB-1b's `snippets-1-2/` | **`s12-blockargs` moves** (row `ba-arrow-non-simple-after`, `THROWS TypeError` -> `function\|fn`, toward; K1's non-simple arrow form and K14) [code, high]; `s12-eval-scopes`, `s12-function-kinds`, `s12-offset-key` unmoved [inference] | the same move | Q-155-58; K1, K14 |
| Window 1 | not taken (89a) | - | 89a |

**The reason derivation at step d** (3.2, corrected at fix round 2) [simulation]: V015 and `ff5/0004` (one program)
give the arrow's `eval` the entry [`Parameters`(arrow)] with Reason SloppyDirectEval, which the corrected derivation
gives too, so the walk accepts them, M2 makes the arrow the boundary and rule (b) declares `x` on its frame: `2` -> `1`
as listed. Under the pre-fix-2 derivation the walk would have refused both (a compile failure, not `1`), and likewise
`ff5/0005`, `ff5/0006` (a non-arrow function's body eval: an entry [`Parameters`(f)], which that rule also made a
holder) and the bundle probes V003, V012, V015, V016, V047 among 20 vector and probe rows; under the corrected one none
is refused and `ff5/0006` makes no holder, so M5 does not hold it (3.6). The snippet answers of 5.2 and the B-1 probe
answers of section 6 rest on the same corrected entries (`snippets-3a/expected-rows.tsv`'s last column, each snippet's
Dynamic answers and derived reasons); no predicted value changes.

**The second review's shapes at step d** (fix round 3; each a snippet, 5.2) [inference unless marked]. Under `with`
(3.3): `3a-45` (W1) `number|number` -> `number|object`, `3a-46` (W2) `object` -> `function`, `3a-47` (W3) `1|1` -> `1|0`,
all toward and all at node's and the edition's answers. Under an arrow's eval boundary (3.5 item 2): `3a-42` (N1)
`undefined|function` -> `number|function` and `3a-43` (N2) `undefined|number` -> `number|number`, toward the edition
where node keeps V8's hoisted var; `3a-44` (P5) `undefined|function` -> `number|function`, the same. The binding
function's own entries (3.3): `3a-48` (P4) and `3a-49` (P2) `2:2` unmoved, a base answer (the edition and node `2:1`;
FF4's). Eval code's top level: `3a-50` `undefined|function` unmoved (R-3a-3). An eval boundary inside a holder: `3a-51`
`undefined|function` -> `object|function`, toward. The existing-declaration controls `3a-39` to `3a-41` are unmoved.
None of these mixes occurs in the engine vectors or the bundle probes (106,588 parsed), the proposed B-1 probes or
RB-1b's probes and snippets [simulation, `rb2b/work/fix3/vectors-probes-summary3.txt`, `b1-summary3.txt`]; the held
probe `rs2-arrow-block-arguments-program` is a program-scope holder read after its block (R-3a-3 not reached).

Under 98a the two listed moves are allowed by allow-file rows (section 8). The 29 snippet moves (28 of this design's,
RB-1b's `s12-blockargs`) are **not admitted against the reference**, and **the records' present rule is that they stop
step d**: 94a (2026-12-11) "a snippet a commit is designed to move stops that step and comes to the owner as Q-155-7
(the list names no snippet)"; 74a "any remaining move is Q-155-7"; 77a "Record the three shapes as known wrong answers
that go to Q-155-7 at step d"; the session's reading R-4 (rules line 399) "run the candidate, then draft Q-155-7 from
the real answers. Not taken: asking the owner to pre-admit the predicted moves"; and the list's K rule, for the moves
under K1 and K14, "A move under a K marked **no row** stops the step and is reported". An admission before 3a's
first gated step would be a new owner answer departing from those words; Q-155-58 asks, and recommends the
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
refused files, `rb2b/work/design3a/scan-out/refused-check.txt`, 0 hits]. The walk runs at every test's compile (a throw there would fail a row): predicted none. The reason check is traced over the three populations' 4,395 files
(3,650 parsed by acorn; `rb2b/work/fix2/t262-all-summary.txt`) [simulation, 3.2]: none is refused under the corrected
derivation; the pre-fix-2 derivation would have refused 184 (144 `annexB/language/eval-code`, 35
`language/eval-code/direct`, 1 indirect, 4 `language/statements/class` files whose sloppy code outside the class has a
body eval), which would have broken the "equal" predictions above. Fix round 3's trace of the same files [simulation,
`rb2b/work/fix3/t262-all-summary3.txt`]: none reaches a route fix round 3 adds (3.3, 3.5) or a holder the pre-fix-3
clause-2 text alone would make; the predictions above stand.

## 8. The allow file under 98a (against commit 2)

`rb2b/allow-prev-3a.draft.tsv` (v13 spec 2.2's five fields; a draft, not a filed file). The session writes the filed
copy at RB-6 before 3a's first gated step, **each previous answer copied from commit 2's `b1/c2/d` rows** (the drafted
previous answers are this design's inference; a row whose observed previous answer differs goes back to review, not
into the file):

| Step | Key | Previous (commit 2) | Now (3a) | Admitted against the reference by | Design reference |
|---|---|---|---|---|---|
| d | `d\|probe\|V015-FF5` | `2` | `1` | the hashed list (C1 FF5, predeclared section 6) | 7.4 |
| d | `d\|vec\|semantics/scopes/ff5/0004` | classified divergence, value 2 | match, value 1 | the hashed list (part E, C1 FF5) | 7.4 |
| d | `d\|snippet\|3a-01-y04` ... `3a-51-eval-arrow-in-holder` (22 toward rows; 01-05, 07, 08 also need Q-155-59's option 1) | the output's sha256 at commit 2 | the predicted output's sha256 (`expected-rows.tsv`) | **only if the owner admits them** (Q-155-58, option 2 or 3) | 5.2 |
| d | `d\|snippet\|s12-blockargs` (RB-1b's; row `ba-arrow-non-simple-after`, toward) | its output's sha256 at commit 2 (inferred: that row `THROWS TypeError`, every other row at RB-1b's expected answer) | the same output with that row `function\|fn` | **only if the owner admits it** (Q-155-58, option 2 or 3) | 6, 7.4 |
| d | `d\|snippet\|3a-15`, `-18`, `-24`, `-25`, `-27`, `-37` (6 away rows) | as above | as above | **only if the owner admits them as known wrong answers** (Q-155-58, option 3) | 4, 5.2 |

Under the records' present rule (94a; 7.4) no snippet row is filed and the 29 moves stop step d as Q-155-7 (Q-155-58,
option 1, recommended); the conditional rows are drafted so that either answer can be filed. Steps a, b, c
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
  arguments has the model's BlockFunctionAlias gets a binding of its own that the
  declaration's evaluation sets and that until then forwards outward, through the
  bindings the model's dynamic entries name, to the enclosing function's arguments. A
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

Numbered by the session at fix round 2 (2026-12-11): NEXT_Q `Q-155-57` is RB-1b's drafted question (the held B-1 probes
where node v22 departs from the edition, `rb2a/SESSION-RESPONSE-rb2a-draft.md`), so RB-2b's three are **Q-155-58** (its
first: 3a's designed moves), **Q-155-59** (its second: y04's text at step d) and **Q-155-60** (its third: the residuals'
fixes). Each is written to be asked as it stands (AskUserQuestion: the question at most 1,000 characters, three
options with the recommended one first, the header its number); the entries as JSON are
`rb2b/work/fix3/questions-rb2b.json`, written with this section by `rb2b/work/fix3/questions.py` (fix round 3: Q-155-58's
counts and option 1's list re-derived; Q-155-59 and Q-155-60 unchanged). The fourth options
the first fix drafted for Q-155-58 ("Leave K14 unmoved at 3a") and Q-155-60 ("Both 2 and 3") are kept in the notes
as not offered.

### Q-155-58 (RB-2b's first question): 3a's designed moves at step d

**Blocks:** 3a's allow file and its first gated step (RB-6). Ask after this design's review (options 2 and 3 name its rows) and before RB-6.

**Question (as asked):**

> Q-155-58 (SJL-15.5 B-1 redo, commit 3a). The redone 3a design predicts that 29 step-d snippets move against commit 2. 23 move toward the edition: 22 of 3a's own (among them y04, undefined:function -> function:function, the answer 76a recorded as design and edition) and one row of RB-1b's s12-blockargs (K1/K14's non-simple arrow, THROWS TypeError -> function|fn). 6 move away: 3 re-derived under 77a's residual names (RS2 escape; program-scope walk, twice) and 3 the design's own (deep tail recursion, twice; an arrow's eval var read after it returned). The records' rule: 94a 'a snippet a commit is designed to move stops that step and comes to the owner as Q-155-7'; 77a sends the away shapes to Q-155-7 at step d; K1's and K14's 'no row' moves stop; 98a allows a move only if admitted against the reference and predicted, in an allow file written before 3a's first gated step. B-1's own admissions (78a/78b) are lost. How should the 29 moves be read?

**Options** (recommended first; label, then description as asked):

1. **"Ask at the stop (Recommended)"**: Nothing is admitted now: 3a runs, stops at step d, and Q-155-7 then carries the observed answers by name, with a dated text and a retake after. Departs from no record; several commit-2 answers here are still paper inferences (3a-18, 3a-32, 3a-34, 3a-43 to 3a-47).
2. **"Admit the toward moves"**: Before 3a's first gated step a dated text admits the 23 toward rows at their edition answers; the 6 away rows still stop as Q-155-7. For those 23 rows it departs from 94a, from 74a ('any remaining move is Q-155-7'), from R-4 (no pre-admission) and from the K1/K14 'no row' stop.
3. **"Admit all 29 by row"**: As the second option, and the 6 away rows are admitted as known wrong answers for 3b or later engine work. Also departs from 77a ('Record the three shapes as known wrong answers that go to Q-155-7 at step d').

**Notes** (not part of the question):

- The departures in full. Option 2 departs from 94a ("a snippet a commit is designed to move stops that step and comes to the owner as Q-155-7"), from 74a ("any remaining move is Q-155-7"), from R-4's not-taken ("asking the owner to pre-admit the predicted moves", rules line 399) and, for the moves under K1 and K14, from predeclared.md section 7's "A move under a K marked **no row** stops the step". Option 3 departs as option 2 for all 29 rows and also from 77a for the away rows. 79a is no precedent for option 3: it admitted four rows "at their edition answers" only, never a wrong answer, and 89a records 79a's rows as "not read".
- Why option 1 is recommended: it departs from no surviving word (94a, 74a, 77a, R-4, K1/K14), and the commit-2 answers marked [inference, medium] in section 5.2 (the moves `3a-18`, `3a-32`, `3a-34` and `3a-43` to `3a-47`; `3a-36`, `3a-41`, `3a-48`, `3a-49` and `3a-50` are predicted unmoved and would move only if commit 2's observed answer differs; section 11 risk 7) are read at RB-4/RB-5 first, so an admission written before RB-5 could name wrong previous answers. Q-155-7 then lists every known residual by name with its D2 snippet answers (F9-R, rules line 402).
- Not offered: "Leave K14 unmoved at 3a" (3a makes only the eval changes, FF5 and RS2's SloppyDirectEval with V015 and `ff5/0004`; the block-function `arguments` lowering waits). It changes 3a's route, not the reading of its moves, and departs from 74a's "a new lowering for the block-function `arguments` binding"; the owner can still give it as a free answer.
- Seen before drafting: 74a, 76a, 77a, 79a, 89a, 94a, 95a, 98a, 99a; rules lines 399, 402, 410, 428; predeclared.md section 7 (K1, K14 and the K rule) at `18345e2b`; transcript L1024; the recovered report's correction C (3a's 132 previous-commit NOTEs at B-1); node v22's answers (`rb2b/work/design3a/node-answers.tsv`); the base's bridge rule (`BridgeScopes.cs` L27-33, L205-206). Interplay: Q-155-59 decides whether 7 of the toward rows (the y04 snippets) run at step d at all; RB-1b's Q-155-57 (the held B-1 probes where node departs from the edition) bears on the same family; RB-1b's probe `blockargs-arrow-non-simple-after` would stop commit 1 first (F-2). The allow draft's conditional rows are labelled `Q-155-58` (and `Q-155-59` for the y04 rows).

### Q-155-59 (RB-2b's second question): y04's surviving text in snippets that run at step d

**Blocks:** the step-d snippet set's hash, which must precede RB-4; ask with RB-1b's Q-155-57, before RB-4. Until answered, `3a-01` to `3a-08` stay out of `snippets-3a/MANIFEST.sha256` (they are in `MANIFEST-y04-conditional.sha256`).

**Question (as asked):**

> Q-155-59 (SJL-15.5 B-1 redo, commit 3a). Eight of 3a's development snippets (3a-01 to 3a-08) carry the lost window-1 probe name y04: 3a-01 is y04-eval-read-nested-gated.js's program as the session transcript quotes it (L1024; byte-equality with the lost file cannot be proven), 3a-02 and 3a-03 embed that text, and 3a-04 to 3a-08 are edits of it from the y04 diagnostics' one-line descriptions. Under 94a every snippet hashed before RB-4 also runs at each step d. 89a chose 'Record lost, drop from d' (not taken: 'Hold for a copy', 'Re-write the sets on paper'); the session's 89a dated text says y04's surviving text 'is not taken at step d' and that a window-1 program that reappears 'is not taken at step d under this text; whether it may be is the owner's'. May these eight snippets, or a re-writing of them, run at step d?

**Options** (recommended first; label, then description as asked):

1. **"Yes, as named (Recommended)"**: All eight join the step-d manifest before RB-4. Reverses the dated text's step-d reading and touches 89a's not-taken 'Hold for a copy'. Recommended: y04 is the one surviving program that 76a and 77a turn on, and the rule is narrow (one program, its source named).
2. **"Re-derive from the words"**: Rewritten from 76a's and 77a's words alone, without y04's name or text, and hashed before RB-4. Still a re-writing of a window-1 program: reverses the dated text and touches 89a's not-taken 'Re-write the sets on paper'.
3. **"Development checks only"**: Kept as named for the D1/D2 development checks, hashed after RB-4, never run at step d. Keeps 89a and the dated text; departs from 94a, which did not take 'Development checks only'.

**Notes** (not part of the question):

- The dated text quoted (`rb2a/dated-2026-12-11-window1-lost.md`, sha256 `5dded9db...`, L174-178 and L185-186): "a new B-1 probe or snippet is written from the correspondence rows, the predeclared list and the redo's designs; none is a re-writing of a window-1 program from its surviving name or text (89a's option not taken, "Re-write the sets on paper"), none carries a window-1 probe's name, and `y04-eval-read-nested-gated.js`'s surviving text is not taken at step d, as a window-1 probe or as a new B-1 probe. This reading is of step d only: it decides nothing about the development checks' snippets (the redo's D1/D2 checks), which belong to the 3a design." and "a window-1 program that reappears (a copy, a re-writing) is not taken at step d under this text; whether it may be is the owner's (89a's option not taken, "Hold for a copy")". 95a writes K14's B-1 probes "from the merged words alone (no window-1 name or text)".
- What each option does to the files: option 1 merges `MANIFEST-y04-conditional.sha256` into the step-d manifest before RB-4; option 2 replaces the eight by re-written snippets with no `y04` in their names and no window-1 file name in their comments, hashed before RB-4; option 3 hashes the eight after RB-4 as a separate development set that never enters the step-d manifest.
- Seen: 89a, 94a, 95a; the dated text above; transcript L1024 (the y04 text's sha256 `844df8c1...`).

### Q-155-60 (RB-2b's third question): the residuals' fixes in the redo's 3a

**Blocks:** 3a's candidate code (RB-6), not the snippet set; ask after this design's review and before RB-6.

**Question (as asked):**

> Q-155-60 (SJL-15.5 B-1 redo, commit 3a). 77a kept 3a inside the compiler folder with patch 03 (a tail-call hold), recorded three away shapes as known wrong answers for Q-155-7, and wrote the engine fixes down for 3b or later engine work: 'no change outside the compiler folder now' (not taken: 'Add escape fix, then retake', 'Allow an engine fix'). It noted that for the RS2 escape 'an in-CMP option exists that reverses part of patch 01's skip'; patch 01 and that option are lost. The redone design keeps 77a's choice. Its away snippets: 3a-15 (a closure escaping its holder) and 3a-25, 3a-27 (an indirect eval over a holder's frame), re-derived from 77a's names, and its own 3a-18, 3a-24, 3a-37. Should the redo's 3a fix any of them?

**Options** (recommended first; label, then description as asked):

1. **"No, as 77a (Recommended)"**: 3a stays in the compiler folder with the tail-call hold; the engine fixes E-1 to E-3 are written down for 3b or later engine work. Departs from nothing.
2. **"Escape fix in the folder"**: A new compiler-folder fix for the escape, re-derived because the in-CMP option is lost, reviewed with its predictions before 3a: fixes 3a-15 (one candidate also 3a-18). Departs from 77a's not-taken 'Add escape fix, then retake'.
3. **"Engine fix outside"**: E-1 in the engine's JSContext.cs (global code ends the frame walk), fixing 3a-25 and 3a-27: a path outside the compiler folder. Departs from 77a's 'no change outside the compiler folder now'.

**Notes** (not part of the question):

- Option 2's candidates [S: the redo cannot tell what patch 01's skip was, so neither is 77a's recorded option; the review chooses]: (a) partly reversing M4's exclusion of the created binding from the compile-time overlay, so a closure created in a holder sees the binding through the overlay (the frame walk is consulted first, `E/JSContext.cs` L1635-1639); its cost: the overlay reads a variable's own `Value` (L1639), so before the block runs such a closure would read `undefined`, not the enclosing binding; or (b) the compiled code calling the engine's existing capture (`JSFunction.CaptureDirectEvalBindings`) for closures a holder creates, which takes every frame on the stack (`E/CallFrames.cs` L512-529), so the review must show no closure then reads a caller's eval binding. Either fixes `3a-15`; (b) would also reach R-3a-1 (`3a-18`) [inference].
- Option 3 is 76a's case "If the fix would have to go outside the compiler folder, it comes back to the owner".
- Not offered: "Both 2 and 3" (the owner can give it as a free answer); fixes for R-3a-2 (`3a-24`, `3a-37`), which has no engine fix written beyond E-3.
- Seen: 76a, 77a, rules line 428, `code-map-3a.md` 5.3-5.4, this design's section 4.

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
   walk's crossed boundaries must equal the SloppyDirectEval entries, the binding function's own left out (3.3), and
   each holder cell's chain its references' 3a entries (3.5 item 2); and the per-entry reason derivation (3.2, corrected at fix round
   2) must equal the model's membership on every entry, so the walk never refuses: the review re-reads it against
   `F/DeclarationsWalk.cs` L636-644, L885-887, L1102-1111 and `F/SemanticModel.cs` L1221-1232, and checks the
   [simulation]'s restatement against the library on the shapes of 3.2's table; D1 compiles every snippet, so a
   refusal the paper missed shows at D1, before any gated step.
4. **M4's outer binding and cell**: the chain by the model's entries (3.5 item 2) for every holder position (arrow in
   an arrow, under an arrow's eval boundary, with its own parameter eval, in a parameter initialiser, at program scope
   and at eval code's top level, R-3a-3, in a class field's arrow, which is strict); the cell's place (after the
   parameters, in the body scope) against `MaterializeArgumentsBinding`; its registration after the parameter
   initialisers (3.5 item 1); the route's place before `TryGetBlockScopedArguments` and the direct-eval check, and the
   `with` fallback (3.3); one binding per holder that is its own eval boundary (3.5 item 1); R-3a-4's limits.
5. **M5's catch**: `Catch(p, Throw(p, typeof(JSValue)))` keeps the exception object's identity but resets its CLR stack
   trace (a test or message that reads the trace would differ); it must not change `finally` order or generator/async
   bodies; the IL generator's rule (`VisitTryCatchFinally.cs` L16-21) is read from the code map, not re-traced here.
   The predicate's two clauses (3.6) and their reach (59 corpus rows with a tail call in a function with an eval, 7.1).
6. **Rule (b)**: an arrow's eval in a derived constructor (`super()`), in a class field (strict), nested evals
   (`TryGetNestedDirectEvalText`'s guards), an arrow nested in a parameter initialiser (`3a-35`), and
   `CaptureEvalVarEnvNames` for an arrow body.
7. **The answers** (5.2): every commit-2 column marked [inference] is read at RB-4/RB-5 before 3a's allow file is
   written, the medium ones first (`3a-18`, `3a-32`, `3a-34`, `3a-36`, `3a-41`, `3a-43` to `3a-50`: they rest on the
   base's eval, `with` and Annex B paths read on paper); the residual answers (15, 18, 24, 25, 27, 37) rest on the engine's walk and the trampoline as read, not run.

## 12. The fix record (RB-2b's fixer, 2026-12-11)

### 12.1 The first fix (the three-lens review)

The review of 2026-12-11 (three read-only lenses) gave 29 findings; each is listed with its outcome. "Fixed" names
where; "recorded" says why the text keeps its course. The pre-fix files are in `rb2b/work/pre-fix/`.

| # | Lens | Finding (short) | Outcome |
|---|---|---|---|
| RF-1 | records fidelity (blocking) | Q-155-58 recommended pre-admission without marking its departures from 94a, 74a, 77a, R-4; 79a misused as precedent; 74a paraphrased | **fixed**: section 10's Q-155-58 rewritten (74a's own words; each option's departures quoted; 79a's limits stated; the records' rule, "Ask at the stop", now recommended), 7.4's reading of 94a corrected, section 8 and the allow draft renumbered |
| RF-2 | records fidelity (blocking) | Q-155-59 quoted the 89a dated text selectively; the y04 snippets were hashed and run unconditionally | **fixed**: Q-155-59 quotes the dated text's sentences in full, marks options 1 and 2 as reversing it and touching 89a's not-taken options, words the text claim as the transcript's quotation; `3a-01` to `3a-08` conditional (5.1, 5.3, 7.4) in `MANIFEST-y04-conditional.sha256`, apart from `MANIFEST.sha256` |
| RF-3 | records fidelity | K1 quoted narrowed; 3a moves K1's non-simple arrow form for `arguments` | **fixed**: K1 verbatim (section 1), the move recorded under K1 and K14 with its predicted moves (2, 3.5 item 3, 3.7, 7.4) and counted in Q-155-58 |
| RF-4 | records fidelity | [S] residual shapes attributed to 77a without the label; "deep tail recursion" given as X3-K's tail form | **fixed**: section 4 keeps X3-K's tail form [LOST] and names R-3a-1 to R-3a-3 as this design's [S] residuals; labels in Q-155-58, Q-155-60, section 9's message, the snippets' comments and the allow draft; Q-155-60's option 2 says it is not 77a's recorded option |
| RF-5 | records fidelity | F-3 (rb2a's sums out of date) wrong | **fixed**: F-3 withdrawn in the session response; section 0 records the rb2a texts' later rewrite (11:32Z) and that this fixer diffed it |
| RF-6 | records fidelity | e-step counts tagged [scan] though they are the lost runs' answers | **fixed**: 7.5 tags them [RECORDED] with their sources and predicts "equal to what RB-4/RB-5 observe" |
| RF-7 | records fidelity (nit) | decision 12 attributed the README's lead-in to 59b | **fixed** in the session response |
| RF-8 | records fidelity (nit) | a code comment presented the base's lowering as dev8's | **fixed**: comment without dev8 (3.3); the [S] stand-in stated in 3.3 |
| DS-1 | design soundness (blocking) | M2 never reached an arrow's `arguments` (the branch returns first); `3a-17` would be `object:object` | **fixed**: 3.3 routes an arrow's Dynamic `arguments` before the base's routes, the assignment paths likewise [open], the exclusion lifted for arrows only; program scope re-traced (no outer binding, the base's run-time lookup stays) |
| DS-2 | design soundness (blocking) | a holder that is its own eval boundary got two `arguments` cells | **fixed**: one binding per holder (3.5 item 1); snippet `3a-33` |
| DS-3 | design soundness | the cell at "the holder's entry" clashed with the parameter scope and `MaterializeArgumentsBinding`'s slot | **fixed**: the cell is made after the parameters, in the body scope (3.5 item 1); snippet `3a-34` |
| DS-4 | design soundness | rule (b) read the compiler-wide `parameterInitializerDepth` | **fixed**: the arrow's own facts (3.4); snippet `3a-35` |
| DS-5 | design soundness | M5 missed the frames rule (b) fills at run time | **fixed**: M5's clause (ii) (3.6); snippet `3a-36` |
| DS-6 | design soundness | per-entry reasons not in the public API | **fixed**: derivation by the model's documented rule, checked against `Resolution.Reason` (3.2); **its `Parameters` rule was wrong and is corrected at fix round 2 (12.2, V-1)** |
| DS-7 | design soundness | `FunctionFactsOf` read before the strict test | **fixed**: strict first everywhere (3.2, 3.3, 3.4, 3.6); the map's key coverage in risk 1 |
| DS-8 | design soundness | `CreatesArguments` true for a null alias | **fixed**: a non-null alias not of kind `Arguments` (3.2); control `3a-38` |
| DS-9 | design soundness | Q-155-60's option 2 not reconciled with 77a's in-CMP option | **fixed**: Q-155-60's option 2 says the redo cannot tell what patch 01's skip was and gives two [S] candidates, the overlay partial reversal with its cost among them |
| DS-10 | design soundness (nit) | `RethrowAll()` does not exist | **fixed**: `Catch(p, Throw(p, typeof(JSValue)))` (3.6); risk 5 |
| DS-11 | design soundness (nit) | a program-scope holder drops a write before its block | **recorded** as residual R-3a-3 [S], a known difference without a snippet (3.5 item 2, section 4): no compile-time global binding exists to forward to, and making one is outside the compiler folder |
| P-1 | predictions (blocking) | RB-1b's `s12-blockargs` moves at 3a, unpredicted | **fixed**: 6, 7.4, 8, Q-155-58, a conditional allow row; F-2 and F-4 corrected in the session response |
| P-2 | predictions (blocking) | commit-2 answers for `3a-18` and `3a-32` contradicted the base's code | **fixed**: `3a-32` toward (`2:2` -> `2:1`); M2 makes no shadow for an undeclared name (3.3), so `3a-18` is residual R-3a-1 (`3:number` -> `ReferenceError:undefined`); the twin probes held |
| P-3 | predictions | `3a-26`'s indirect eval was in tail position | **fixed**: the call made non-tail (the set is not yet hashed) |
| P-4 | predictions | M5's predicate reached non-holders (`ff5/0006`) | **fixed**: the predicate narrowed to holders and rule-(b) arrows (3.6); `ff5/0006` listed as reached and unmoved; the non-holder tail form recorded as R-3a-2 (`3a-37`); `3a-24` now holds by the holder clause alone |
| P-5 | predictions | step a's reach unstated | **fixed**: 7.1 gives the review's counts and names the 7 rows (re-run with every row listed) |
| P-6 | predictions | e-eval-neg reach missed 120 files | **fixed**: 7.5 adds them with the reason they cannot move; the program-scope outer binding stated (3.3) |
| P-7 | predictions | Q-155-59 named only `3a-01` | **fixed**: Q-155-59 names `3a-01` to `3a-08` and says, per option, which stay, are re-written or renamed |
| P-8 | predictions | all nine probes twin a snippet; confidence count misstated | **fixed**: four proposed, five held (`b1probes-3a/held-3a/`); counts corrected |
| P-9 | predictions (nit) | F-2 can be high and should give the held probe's reference answer | **fixed**: section 6 and F-2 cite the code path, high, with the held probes' reference answers |
| P-10 | predictions (nit) | vector reach incomplete; node/edition count | **fixed**: 7.4 lists `ff3/0003`, `ea0003/0003`, `ff5/0006`; 5.2 gives 10 rows plus the two DIAG rows where the edition sets no answer |

### 12.2 Fix round 2 (after the independent verifier, 2026-12-11)

The verifier's report (`ok: false`) gave one blocking problem and two nits; the session numbered the questions. Pre-round-2
copies: `rb2b/work/pre-fix-2/` (`PRE-FIX.sha256`; this text was `a9755937...`). Paper only: no build, dotnet or gated
step; read-only `git show` at `783e5759`/`18345e2b`; node v22 and `python3 -I` under `rb2b/work/`.

| # | Finding (short) | Outcome |
|---|---|---|
| V-1 | blocking: 3.2's reason derivation gave a `Parameters` entry SloppyDirectEval only where `DirectEvalInParameters`; every function and arrow has a `Parameters` scope (`F/DeclarationsWalk.cs` L2077), which stands for the body's VariableEnvironment where it is not separate (L636-644, `F/SemanticModel.cs` L1221-1232), so the body-eval answer of every sloppy function or arrow without parameter expressions (wording corrected at fix round 3, PR-3) would derive BlockFunction against `Resolution.Reason` SloppyDirectEval and the walk would throw (V015, `ff5/0004`, most snippets, step a's corpus), with `CreatesArguments` and `HasSloppyDirectEvalEntry` wrong too | **fixed**: 3.2 adopts the rule the code gives (`Parameters`: SloppyDirectEval where `DirectEvalInParameters`, or `DirectEvalInBody` without parameter expressions; `Function`: where `DirectEvalInBody`; otherwise BlockFunction, for `arguments` only), with a sketch, the walk's three throw conditions and the not-taken alternatives; verified against `DeclarationTables.cs` L439 and `DeclarationsWalk.cs` L885-887, L1102-1111. Re-derived on it: `HasSloppyDirectEvalEntry`; `CreatesArguments` (clause 1 now adds no holder clause 2 lacks; the wrong holders the old rule made named); 7.1 (the throw condition, traced over the corpus); 7.3 (each test traced); 7.4 (V015, `ff5/0004` to `ff5/0006`); 7.5 (the e populations traced); risk 3. Every named shape is traced in 3.2's table [simulation, `work/fix2/trace-reasons.js`]; `snippets-3a/expected-rows.tsv` gains a last column with each snippet's answers and derived reasons (`3a-16`, `-17`, `-19`, `-26`, `-32`, `-33`, `-36` among them). No predicted answer, snippet text (but `3a-01`'s comment, V-4), probe or allow row changes |
| V-2 | nit: K5's quote dropped `(SL:4190-4192)`, the bold and `(V015)` without an ellipsis | **fixed**: section 1 quotes predeclared.md L181 at `18345e2b` verbatim |
| V-3 | nit: the 89a dated text's line numbers (`L171-184`) no longer matched | **fixed**: Q-155-59's notes cite `rb2a/dated-2026-12-11-window1-lost.md` (`5dded9db...`) L174-178 and L185-186, read by `grep -n` (the verifier's own L173-179/L184-185 are off by one at each end; the text is unchanged) |
| V-4 | the session's numbering: NEXT_Q `Q-155-57` is RB-1b's; RB-2b's become Q-155-58 to Q-155-60, each complete and self-contained | **done**: section 10 rewritten from one source (`work/fix2/questions.py`, JSON `work/fix2/questions-rb2b.json`): each question at most 1,000 characters, three options, the recommended first, a Blocks line; Q-155-58's fourth option and Q-155-60's fourth moved to "not offered" notes. Relabelled everywhere in `rb2b/`: this text, the session response, the allow draft's comments (`rows3a.py`), `3a-01`'s comment (`gen_snippets.py`; `MANIFEST-y04-conditional.sha256` changes, `MANIFEST.sha256` does not), and `facts-3a.md`'s two mentions of its own earlier draft |

### 12.3 Fix round 3 (after the second review, 2026-12-11)

The second review (two read-only lenses: model soundness, MS-1 to MS-5; predictions, PR-1 to PR-6) gave one blocking
finding, five should-fix and five nits; every finding held on re-reading the cited code at `783e5759` and on node v22.
Pre-round-3 copies: `rb2b/work/pre-fix-3/` (`PRE-FIX.sha256`; this text was `fe47fb20...`). The reviewers' scratch
(`review2-model-soundness/`, `review2-predictions/`) is moved unchanged to `rb2b/work/review-evidence/`. Paper only: no
build, dotnet or gated step; read-only `git show` at `783e5759`; node v22 and `python3 -I` under `rb2b/work/`. The edits
are scripted (`rb2b/work/fix3/edit_design_1.py` to `_3.py`), the new trace is `work/fix3/trace3.js`
(`run-traces3.sh`), the snippets come from `work/design3a/gen_snippets.py` and the rows from `work/design3a/rows3a.py`.

| # | Lens | Finding (short) | Outcome |
|---|---|---|---|
| MS-1 | model soundness (blocking) | `CreatesArguments`' clause 2 ("non-null and not `Arguments`") made holders of existing `var`/top-level `function arguments` aliases, which the model answers Static | **fixed**: clause 2 is the model's own test, `AnnexBAlias` of kind `BlockFunctionAlias` with a function's or an arrow's variable scope (3.2); the other alias kinds listed with their lowering (3.5 items 3, 4); controls `3a-39` to `3a-41` (the review's A to C, unmoved); trace3 runs the text as written (old text: 3 snippets and 5 review shapes, no population row). **Not taken**: the suggested equality of clauses 1 and 2 as the cross-check; clause 1 is asserted contained in clause 2, because a holder that is its own eval boundary shows SloppyDirectEval and a holder read only by eval code has no compiled answer (`3a-33`, `3a-24`) |
| MS-2 | model soundness | a holder cell's outer skipped an enclosing arrow's eval boundary (N1, N2) and left P5's registration order open | **fixed**: the outer is the binding the model's next entry names (3.5 item 2: the holder's own parameter-level shadow, an arrow boundary's shadow of `arguments`, another holder's cell, then the fallback), checked against the references' entries; the cell is registered after the parameter initialisers (3.5 item 1); snippets `3a-42` (N1), `3a-43` (N2), `3a-44` (P5), each toward; the parameter-closure limit recorded in R-3a-4 |
| MS-3 | model soundness | an arrow's `arguments` under `with` with rule (b) fell back to the enclosing binding (W1); W2 skipped the cell | **fixed**: the `arguments` branch routes by the first entry 3a lowers and gives the with lookup 3a's binding as its fallback (3.3); W1 to W3 traced (3.3, 7.4) as snippets `3a-45` to `3a-47`, all toward; a `With` entry between 3a entries recorded as R-3a-4 (in no population) |
| MS-4 | model soundness | an arrow with parameter expressions whose body eval meets its own parameter: Dynamic [`Function`(arrow)] that M2 does not shadow; 3.3's "exactly the boundaries" claim false for it | **fixed**: 3.3 states that the binding function's own SloppyDirectEval entries keep the base's lowering and are left out of the check; rule (b) kept for such arrows (the shape answers `2:2` at 3a and commit 2) and why; snippets `3a-48` (P4, EXPECT) and `3a-49` (P2, DIAG), unmoved base answers |
| MS-5 | model soundness (nit) | a holder at eval code's top level (Inherited fallback) untraced | **fixed**: the route stands before the direct-eval check, so the cell serves those reads; R-3a-3 extended to eval code's top level (3.3, 3.5 item 2, section 4); snippet `3a-50`, unmoved |
| PR-1 | predictions | clause 2 wider than the traced holder set | **fixed** with MS-1 (the trace's clause 2 now matches the text) |
| PR-2 | predictions | an inner SloppyDirectEval entry with an outer BlockFunction entry would make M2's check throw | **fixed**: the check compares the SloppyDirectEval entries only (3.3); snippet `3a-51`, toward (`undefined\|function` -> `object\|function`) |
| PR-3 | predictions (nit) | "simple" where the condition is "without parameter expressions" | **fixed** in 3.2 (not-taken (a), the holder bullet), 7.1, 7.3 and 12.2 V-1 |
| PR-4 | predictions (nit) | M4 item 2 skipped an enclosing arrow's eval shadow | **fixed** with MS-2 |
| PR-5 | predictions (nit) | 7.3 left out `Issue828WithClosureUnscopablesTests` L46 | **fixed**: 7.3 adds it with its basis (unmoved) and `Issue859Tests` L366 (class code, not reached) |
| PR-6 | predictions (nit) | Q-155-58's option 1 named the unmoved `3a-36` among the moves' inferences | **fixed**: option 1 names `3a-18`, `3a-32`, `3a-34`, `3a-43` to `3a-47`; the notes say which unmoved rows would move only if commit 2 differs |

The PR lens's unfiled remark (the trace's `oldWrongHolderUnits` 468 against `oldThrowUnits` 467 for the corpus) needs
no change: the text states only the 467 refusals. **New totals**: 51 snippets, 28 moves against commit 2 (22 toward, 6
away) and 23 unmoved; 29 step-d moves with RB-1b's `s12-blockargs`; the allow draft has 31 rows (2 admitted by the
hashed list, 29 conditional on Q-155-58, 7 of them also on Q-155-59). New residual R-3a-4 [S]; R-3a-3 extended. Data of
the 38 earlier snippets unchanged (expected-rows.tsv columns 1-13, the `.js` files and `MANIFEST-y04-conditional.sha256`);
the B-1 probes and their manifests unchanged.
