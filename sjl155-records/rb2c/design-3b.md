# SJL-15.5 B-1 redo, stage RB-2c: the design of commit 3b (a new text, written 2026-12-11)

## 0. What this text is [S]

- **Written on 2026-12-11** (stage RB-2c of the B-1 redo, paper only), under the owner's answers 87a to 103a, **after the
  lost B-1 runs were seen** (B-1c2 `de1fa3a9`, B-1c2r `940a72da` (c3b2), the B-1c2s paper model read, and the container
  loss of 2026-12-10/11). It is a **new dated text** [S] that **re-derives** the design of SJL-15.5's commit 3b over the
  redone 3a (`rb2b/design-3a.md`) from the surviving texts and the code at A-2's base `783e5759`. **It is not the lost
  `design-3b.md` (`a38f2d1f`), `design-3b-rev.md` (`bcd71132`, section 17), `design-3b-rev2.md` (`bfdce6cd`, section
  18), `annexb-cause.md`, patch `a97d5113`, fix `fff8cf66`, message `fe7432ae`/`df4ac23e` or snippet sets
  (`b1/c3b/snippets` `e9293007`, `snippets-c3b3` `fcb6c3dc`), and must never be presented as one**: none of their text
  survives, except the B-1c2s judge's code sketch, quoted where used. Where it reaches the same mechanism as a lost text
  by the surviving words, it cites the words, not the lost text.
- **Inputs** (read whole or in the parts named): the records `sjl-rest2/common-rules-1118-reconstructed.md` (binding:
  83a; 87a-103a as original records; 74a, 76a, 77a, rules lines 399, 402, 410, 428, 447 (79a), 463 (81a), 466 (82a),
  468 (the B-1c2r launch decisions, which name section 17's rulings), 469-477 (the B-1c2r close and readings (vi)-(ix))
  as surviving words; 80a's text is lost and is not applied (88a)); the recovered `rebuild/out/recovered/b1c2r-run-report.md`
  (the c3b2 run, its reviews, the fixer's corrections A-G, the verifier); `SESSION-RESPONSE-c2s-draft.md` and
  `b1c2s-report.lines-27-500.partial.md` (the B-1c2s judge's finding and fix sketch with code, the writer's cause, fix,
  e-step predictions and step-c reading, the three lenses, the fixer, the verifier; never accepted at the loss; cited
  as "b1c2s partial L<n>" by **the partial file's own line numbers**, report line = partial line + 26);
  `rebuild/src/transcript-extract.txt` (sha256 `5a3b4c3a...`: the paper-retake workflow text at L925-L1000 naming M1-M7
  and the c3b2 per-reference work, the script-read trace at L1201, the compaction summary at L60-L200); the redone 3a
  package `s155/rb2b/` (`design-3a.md`, `snippets-3a/`, `b1probes-3a/`, `allow-prev-3a.draft.tsv`); RB-2a's
  `s155/rb2a/` (commits 1-2); RB-1b's `s155/b1probes/` (the B-1 probe set, its oracle and prelude) and `s155/v13/`
  (the snippet and probe forms, the allow-file form of spec 2.2); code at Broiler.JS `783e5759` (read-only `git show`
  and `git grep`); the pinned test262 tar at Broiler.VM `731c0afc`
  `src/tests/conformance/pins/test262-ccaac100ff49d81e9ff47a75ff4c60e0bd3f262e.tar.gz` (blob `dab6824d`, sha256
  `f58ce79141529c9fa33592e22ff3ff0d83b83830ac8e372ecd32e1623db1c040`, checked 2026-12-11, extracted under
  `rb2c/work/t262/`).
- **Tags** as `design-3a.md` 0 uses them: `[code]` read at `783e5759` (`C/` = `Broiler.JS/Broiler.JavaScript.Compiler/`,
  `E/` engine, `F/` the Frontend); `[RECORDED]` a surviving record's answer (cited); `[scan]` this stage's population
  scan (`rb2c/work/scan3b.js`, node v22.23.5's bundled acorn, a restatement of the scoping rules, deciding nothing);
  `[oracle]` node v22.23.5 (`rb2c/work/run-node.js`, byte-equal to RB-2b's); `[spec]` this design's trace of ECMA-262;
  `[inference]`; `[open]` left to the review or the development check named; `[LOST]`; `[S]` a session point with its
  alternative not taken.
- **Status.** A draft for the RB-2 review (read-only lenses, a fixer, an independent verifier) under 87a. No candidate
  exists; nothing here was built or run but node v22 and `python3 -I` under `rb2c/work/`. Owner-reserved points are
  drafted as questions in section 12 from **Q-155-61** (NEXT_Q after 103a). Nothing here is asked, admitted or decided.
  **Revised** [S] on 2026-12-11 by RB-2c's review fixer after three read-only lenses (model soundness, predictions,
  records and updates); section 14 lists the changes; the pre-fix text is `rb2c/work/pre-fix-rb2c/design-3b.md`.
  **Corrected** [S] on 2026-12-11 at the RB-2 close-out on RB-2c's verifier problems: the e-annexb `undefined` count
  (3.2, 9.5), three line slips (2, 3.1, 3.4) and `work/gen_snippets3b.py`'s header citations; no prediction, snippet
  or probe changed (section 14); the pre-edit text is `rb2c/work/pre-closeout/design-3b.md`.
  No model identifier or e-mail address appears in this package; the message draft carries a placeholder for its
  trailers.

## 1. What binds commit 3b

**The route.** 74a (rules line 394, surviving words): "Read Resolve via compiler walk ... No Frontend change, no v11
mk-tree, no publication ... any remaining move is Q-155-7". 3b reads `SemanticModel.Resolve(Identifier)` through 3a's
typed walk, inside the compiler folder, as 3a does.

**The rows 3b takes** [RECORDED: run report section 1 item 5, "R2's README gives the rest of RS2, RS1 and RS3 to
commit 3b, and names F5 and X4"; section 4 "Rows: RS1's `GetVariable` half, the rest of RS2, and RS3"]:
RS1 "Static resolution ... 3 (Resolve(Identifier/BindingIdentifier) replaces GetVariable/TryResolveBinding), 4-9
(storage stays the lowering's) ... no move"; RS2 "Dynamic markers (with, sloppy direct eval) ... 3 (Resolution
Dynamic(reason), DynamicScopes) ... no move"; RS3 "Unresolvable names ... 3 (ResolutionKind Global) ... no move"
(correspondence.tsv at `18345e2b`, verbatim cells). RS1's `TryResolveBinding` half goes to 3g with
`RecordDeferrability` and `PredictCaptures` (carry-forward 33, kept [RECORDED correction E]).

**83a** (rules line 480, verbatim in the records): "a paper model read of the failing shape (the Script-level reference
to the block function f after a global-level direct eval, and eval code's Annex B copy-out to the global binding,
B.3.3.3), with every e-step prediction re-derived from its real population (e-class-neg included); a fix inside the
compiler folder is reviewed and 3b is retaken with every check and gated step fresh; a fix outside the compiler folder
comes back to the owner. 79a and 82a carry unchanged." The model read happened (B-1c2s, verifier ok) but its package was
never accepted and is lost but for the texts quoted here; the redo carries its fix through this fresh paper pass, as
the loss inventory reads 83a [inference, recorded as the rebuild's note, not decided there].

**Section 17's rulings** (the B-1c2r launch decisions, rules line 468, surviving words): "design-3b-rev.md ... (M1, M5,
M7 RESTORE; M2, M3, M4, M6, M8 REVISE; R-3b-4 performance revision not taken at the retake, carried to B-1c2b; R-3b-11
carried)". Section 4 below carries each.

**After the loss**: 87a (designs re-derived on paper with step predictions from the real test populations); 88a (74a,
76a, 77a, 83a carry as their words read; a lost text is not applied from a summary: 80a outside step c, 78a/78b);
89a (window 1 not taken at step d; its admitted rows, 79a's four among them, recorded as not read; step d keeps the
engine vectors, the bundle's probes and new B-1 probes and snippets hashed before any run); 90a (a fail-then-pass step
c is host timing for the redo's 3b; both failing stops to the owner); 94a (snippets hashed before RB-4 run in the
development checks and at each step d, the reference's included; "a snippet a commit is designed to move stops that
step and comes to the owner as Q-155-7 (the list names no snippet)"); 95a, 99a (B-1 probes from merged words, node
v22's answers, read MATCH/DIFF); 98a (a move against the previous commit is allowed only when admitted against the
reference and predicted, in an allow file written before the first gated step); 101a (for 3a: "Ask at the stop";
nothing pre-admitted); 102a (y04's eight snippets at step d, as named: the 89a dated text reversed for y04 alone);
103a (3a stays in the compiler folder; engine fixes E-1 to E-3 "written down for 3b or later engine work").

**Spent or not reached**: 80a, 81a and 84a named the lost retakes c3b2 and c3b3 (81a "This retake only"; 84a "this
retake (c3b3) only"); 90a governs the redo's 3b. 79a's dated files and `b1/c3b/allow-prev.txt` (`8d9ab527`) are lost
and not read (89a); 82a's carriage of them is therefore moot in the redo [inference].

**The session readings that bear on 3b** (rules lines 473-476): (vi) the B-1c2r fixer's corrections govern; (vii) the
`probes-b1.txt` header substitution ratified (v13's comparer); (viii) "the design premise that the e steps are
parse-side negative tests ... is refuted ... Any further 3b design work re-derives e-step predictions from the real
populations, e-class included" (section 9.5); (ix) v13 notes.

## 2. The rows 3b implements, and what it leaves [S]

| Row | What 3b takes | Model members read | Lowering sites [code at `783e5759`] | Expected |
|---|---|---|---|---|
| **RS1** `GetVariable` half | every reference's lowering route chosen by its answer's kind (Static, Dynamic, Global, Inherited), the storage still the walk's | `Resolve(Identifier)`: `Kind`, `Fallback.Kind`, `DynamicScopes`, `Reason` | `TryGetStaticIdentifierVariable` (`VisitIdentifier.cs` L263-288) and its callers | no move (field 5) |
| **RS2** rest: the `With` entries | a reference whose answer has a `With` entry takes the base's walk and with lookup, selected by the answer; a direct-eval call whose callee's answer has a `With` entry binds the with object as the argument list's `this` when the object supplies the callee; eval code's Inherited `arguments` under such a call consults first the with objects that lie inside the function owning `arguments` | `DynamicScopes` (`ScopeKind.With`), `FunctionFactsOf` | `VisitIdentifier.cs` L263-288, L404-432; `VisitCallExpression.cs` L88-128, L446-490; `DirectEvalSupport.cs` | no move in field 5; designed snippet moves `3b-02`, `3b-14` (7.3) |
| **RS3** | a Global answer takes the run-time global lookup, **except** a host's argument name (a CommonJS or ES module wrapper's parameter, 3.1) and a Script's Annex B alias the model lists, which keep their storage (the B-1c2s fix) | `Kind == Global`; `AnnexBAlias(Declaration)`, `Scope.Declarations`, `Declaration.IsBlockFunction` (the Script's alias names, 59b's walk) | `VisitIdentifier.cs` L312-325 (the `undefined` fold), L434-454 (the tail) | no move in field 5; designed snippet move `3b-08` (the fold, 3.2) |

**Left** [S]: RS1's `TryResolveBinding` half (3g, carry-forward 33); `S-3b-1` [RECORDED by name only: "S-3b-1 left to
3g", transcript L962; its text LOST]; R-3b-4's performance revision (carried to B-1c2b, section 6); FF4 (the separate
variable environment, 3a's 3.3 note); AB1's other aliases (a later 3x commit's); NE1; the engine (77a, 103a; R-3b-12).
*Not taken:* (a) RS1 whole (`TryResolveBinding` too) at 3b: the records give it to 3g; (b) moving every Global read to
`ResolveGlobalVarRead`: the B-1c2s judge's not-taken ("drops the proxy-prototype HasProperty probe and the last-resort
lookup of bindings captured by direct evals, so it would move staging rows").

## 3. The change

### 3.0 Files (declared for the path guard; all inside the compiler folder) [S]

| File | Change |
|---|---|
| `C/Syntax/FastCompiler.Resolutions.cs` (3a's) | `MapNameReferences`: every `Identifier` reference's answer, one entry per offset, sorted once; `NameReferenceOf` (binary search); `NameReference` (3.1). 3a's Dynamic dictionary (`referenceFacts`) stays as 3a made it |
| `C/Syntax/FastCompiler.ModelFacts.cs` | `programAnnexBAliasNames` from the model (3.5); `IsScriptAnnexBAliasName` (the B-1c2s sketch) |
| `C/Expressions/FastCompiler.VisitIdentifier.cs` | `TryGetStaticIdentifierVariable` dispatching on `NameReferenceOf`; `TryGetStorageByKind`; `IsHostArgumentName` (reads the kept `argsList`); `GlobalAnswerHasStorage`; the fold (3.2); `TryResolveEvalShadow`'s name test and outer-binding guard (3.3); the with route (3.4) |
| `C/Expressions/FastCompiler.VisitCallExpression.cs` | the eval callee with a `With` entry; `BuildInheritedArgumentsPlan` (3.4) |
| `C/DirectEvalSupport.cs` | the plan's run-time half (`ResolveInheritedArguments`, `ResolveInheritedArgumentsCallee`, `TakeInheritedArgumentsThis`; M3, 4.3) |
| `C/FastCompiler.cs` | the constructor maps the references beside 3a's map, before the model is dropped, and keeps `argsList` as a field for `IsHostArgumentName` (at `783e5759` it is a constructor parameter only, L162, L264-295 [code]; a deferred body's compile reuses the compiler, so the field must outlive the constructor) |

**The callers of `TryGetStaticIdentifierVariable` at `783e5759`** [code, `git grep`]: `Declarations/FastCompiler.CreateMemberExpression.cs`
L37, L59; `Expressions/FastCompiler.NumericSpeculation.cs` L565, L777; `Expressions/FastCompiler.VisitAssignmentExpression.cs`
L210, L716; `Expressions/FastCompiler.VisitBinaryExpression.cs` L407; `Expressions/FastCompiler.VisitCallExpression.cs`
L105 (the eval callee), L457; `Expressions/FastCompiler.VisitIdentifier.cs` L298, L304, L322, L395, L441;
`Expressions/FastCompiler.VisitUnaryExpression.cs` L82; `FastCompiler.InternalUpdateExpression.cs` L80;
`Statements/FastCompiler.VisitVariableDeclaration.cs` L110. Each already passes an `AstIdentifier` and the signature is
unchanged, so **no caller's file changes** and none is declared; an identifier a caller passes that is no `Identifier`
reference of the model (CreateMemberExpression's property identifier, a compiler-made name) misses the map and takes
the base's walk (3.1).

[open] The lost c3b2 changed 15 files [RECORDED: path guard "15 changed, 15 declared"; 931 added lines]; this list has
six; the path guard reads the declared list as filed. No Frontend, Parser, engine, runtime, builder, test or project
file changes (74a; 83a: "a fix outside the compiler folder comes back to the owner").

### 3.1 RS1 and RS3: the name-reference map and the dispatch

**The map** [S] (the lost candidate's form, transcript L946: "MapNameReferences sort, NameReferenceOf binary search,
TryResolveEvalShadow now reading the map per reference"; R-3b-4's dictionary not taken, section 6):

```diff
 // Syntax/FastCompiler.Resolutions.cs [sketch]
+// Rows RS1, RS2 and RS3 (commit 3b): every reference's answer from the semantic model, read once per compile by 3a's
+// typed walk and kept by the identifier's offset, sorted once; no model object is kept.
+internal enum NameReferenceKind { Static, Dynamic, Global, Inherited }
+internal readonly record struct NameReference(int Offset, string Name, NameReferenceKind Kind,
+    NameReferenceKind FallbackKind, bool HasWithEntry, bool HasSloppyDirectEvalEntry);
+private NameReference[] nameReferences;          // sorted by Offset; a second entry at one offset throws (74a)
+private void MapNameReferences(ProgramNode tree, SemanticModel model) { ... SharedTreeWalk.Visit(...); Array.Sort(...); }
+// A miss, or a name that differs from the entry's, reads "no answer": the base's walk (H-1, H-3; unlike 3a, no throw).
+private bool NameReferenceOf(AstIdentifier identifier, out NameReference reference) { ... binary search ... }
```

`FallbackKind` is `Resolution.Fallback.Kind` for a Dynamic answer (Static, Global or Inherited), else `Kind`.
`HasWithEntry` is "some `DynamicScopes` entry has `ScopeKind.With`"; `HasSloppyDirectEvalEntry` is 3a's derived flag.
Only `Identifier` references are mapped (binding identifiers are `TryResolveBinding`'s half, 3g).

**3b departs from 3a's lookup rule** [S]: 3a's lookup throws on a name that differs from the entry's ("so does a lookup
whose name differs from the entry's (H-1: a for-loop temporary sits on a real token's offset with a name holding ':')",
`design-3a.md` 3.2's sketch); 3b keeps the duplicate-offset throw but reads a mismatch, like a miss, as "no answer",
because 3b looks up every reference the lowering meets, that for-loop temporary and the identifiers no model reference
holds among them (callers, 3.0), where a throw would refuse programs 3a runs. On "no answer"
every site keeps the base's behaviour: the walk, and for `undefined` the base's fold by binding presence (3.2).

**The dispatch** [S] (the c3b2 source as the B-1c2s traces describe it, two list items of transcript L1201: "the new
TryGetStaticIdentifierVariable, which now dispatches on NameReferenceOf;" and "TryGetStorageByKind's `case
NameReferenceKind.Global`, which returns false unless IsHostArgumentName;"; with the B-1c2s fix, 3.5):

```diff
 // Expressions/FastCompiler.VisitIdentifier.cs [sketch]
 private bool TryGetStaticIdentifierVariable(AstIdentifier identifier, out FastFunctionScope.VariableScope variable)
 {
+    // Rows RS1-RS3 (commit 3b): the model's answer chooses the route; the storage stays the lowering's (RS1 field 4).
+    if (!NameReferenceOf(identifier, out var reference))
+        return TryGetStaticByWalk(identifier, out variable);         // no answer: the base's walk, as at 3a
+    switch (reference.Kind)
+    {
+        case NameReferenceKind.Dynamic when reference.HasWithEntry:
+            return TryGetStaticByWalk(identifier, out variable);     // the with route keeps the base's walk (3.4)
+        case NameReferenceKind.Dynamic:
+            return TryGetStorageByKind(identifier, reference.FallbackKind, out variable);
+        default:
+            return TryGetStorageByKind(identifier, reference.Kind, out variable);
+    }
 }
+// Static and Inherited: the walk's binding (scope.Top.GetVariable, the base's). Global: the run-time lookup (false),
+// unless this compiler holds the binding (GlobalAnswerHasStorage, 3.5 site (a)); then the walk, which finds it, and a
+// walk that finds nothing returns false (the run-time lookup), never a throw.
+private bool TryGetStorageByKind(AstIdentifier identifier, NameReferenceKind kind, out VariableScope variable) { ... }
```

`TryGetStaticByWalk` is the base's body (L265-287) unchanged. **A Static answer whose walk finds nothing** keeps the
base's run-time lookup [S]; *not taken:* a throw there (a for-loop or class temporary has no model node, and a
throwing miss would refuse programs 3a runs, as 3a's 3.2 reasons for its own map). **A skipped side effect** [code]: the
base's walk calls `scope.Top.GetVariable`, which sets `RootScope.HasOuterFunctionCaptures` when it finds an outer
function's binding (`Scope/FastFunctionScope.cs` L983-993; the flag feeds the tiering gate); 3b does not walk for a
Global answer without storage, which differs from the base only where the base's walk found a binding for such an
answer (risk 2's cases).

**A host's argument names** (`argsList`, `FastCompiler.cs` L264-295 [code]) are the parameters of the wrappers the
module loader compiles, the only callers that pass `argsList` [code, `git grep`]: `CommonJsParameters` (`exports`,
`require`, `module`, `__filename`, `__dirname`, `import`) for a CommonJS module, compiled with the Script goal, and
`ModuleParameters` (`import`, `#module`) for an ES module (`Broiler.JavaScript.Modules/JSModuleContext.cs` L66-67, L1216,
L1224 [code]). In a CommonJS body `require`, `module` and `exports` answer Global (the model reads a Script that binds
none of them) while the compiler holds their bindings (`fx.CreateVariable(arg, JSVariableBuilder.FromArgument(...))`,
L287-295); `IsHostArgumentName` (the kept `argsList` contains the name) keeps that storage, and a miss would send them
to `ResolveIdentifier`, which throws "require is not defined". An ES module's wrapper names are never `Identifier`
references (`import` is reserved; `#module` is no identifier) [inference]. **The Function constructor is not a source
of host arguments** [code]: `JSFunction.CreateDynamicFunction` (`Broiler.JavaScript.BuiltIns/Function/JSFunction.cs`,
about L1338-1378) builds `({functionKind} ({params}\n) {\n{body}\n})` and compiles it as a Script with no `argsList`,
so a dynamic function's parameters are real parameters of the compiled function expression and answer Static (the base's
walk, as before); `F/SemanticModel.cs` L1270-1275's note on the dynamic-function body piece concerns a goal this compiler
never requests (`FastCompiler.cs` `BridgeRequestFor`, L126-146, asks for the Eval, Module and Script goals only).
Snippet `3b-09` and probe `rs1-function-ctor-params-static` are therefore Static-parameter controls, not
`IsHostArgumentName`'s reach, which no gated step has (9.2).

### 3.2 The `undefined` fold (M6 revised; the fix's site (c))

The base folds `undefined` to the value wherever no with boundary is open and the walk finds no binding (L312-325
[code]). 3b folds where the model answers **Global** and `GlobalAnswerHasStorage` is false, and **keeps the base's fold
by binding presence where the answer is Inherited (eval code) or there is no answer** [S, RB-2c review]; a Static or
Dynamic answer, a host's argument named `undefined` (M6, kept) and a Script alias named `undefined` (site (c), "The
value is the same either way") are not folded and take their route. M6's widened exclusion has no reach: no host
argument is named `undefined` (3.1). Consequence [inference, medium]: a sloppy function whose own direct eval declares
`var undefined` now reads that binding (snippet `3b-08`: `undefined` -> `number`, toward; edition and node `number`).

**Why an Inherited answer keeps the base's fold.** An eval compile holds no compile-time binding for the caller's
locals (`directEvalBindingNames` serves hoisting only: VisitBlock, VisitProgram, VisitSwitch) and its `withBoundaries`
are its own, so not folding an Inherited `undefined` would add moves toward the edition that no snippet was designed
for: `function f(undefined) { return typeof eval('undefined'); } f(5)` and `function f() { with ({ undefined: 1 }) {
return typeof eval('undefined'); } }` (node and edition `number`, the base `undefined` by its fold [code]), and would
turn every `undefined` in eval code (32 e-annexb files, 64 rows, whose direct-eval code names it as an identifier, of
the 96 whose eval string contains it; one engine vector, every probe naming it, 9.4, 9.5) into a run-time lookup.
Kept, they stay at the base's answer: unmoved against 3a, and the two
shapes above stay off the edition as at the base (section 5). *Not taken:* (a) the base's fold by binding presence for
every answer (it answers the global value where the model answers Dynamic); (b) no fold for an Inherited answer (the
moves above, each a stop under 94a, none designed).

### 3.3 `TryResolveEvalShadow` over 3a's gate (M1 restored, M2 revised, M5 restored, M8 revised, the fix's site (b))

3a gates the shadow on the reference's Dynamic answer with SloppyDirectEval entries and checks the crossed boundaries
against them (`design-3a.md` 3.3). 3b adds:

- **The name test (M5, RESTORE).** Only `arguments` keeps a name test (a non-arrow function's own `arguments`, 3a's
  branch); `this` and `super` are never `Identifier` references in the shared tree [inference], so declining them by
  name decides nothing; `eval` and `undefined` take the model's answer like any name. [RECORDED: "M5 narrowed to
  `arguments`".]
- **No compiler-scope own-binding early return (M1, RESTORE).** The candidate's loop ("foreach boundary ...
  TryGetOwnVariable ... !IsEvalShadow return false", transcript L940) compared compiler scopes, which the design's 3.3
  had not taken ("comparing compiler scopes instead"); the model's answer already says whether a name is bound inside
  the boundary (Static) [RECORDED: "M1 removed (loop, comment, blank line: 8 lines)"]. Controls `3b-06`, `3b-07`.
- **The consistency throw (M2, REVISE: kept).** `boundaries.Count != crossed.Count` throws at compile time, as 3a's
  consistency check does: the model and the lowering must not disagree on where an eval's `var` may land.
- **The outer-binding guard (M8, REVISE: kept; widened by the fix, site (b)).** Where the walk's outer binding is the
  reference's fallback and `reference.FallbackKind == Global`, the shadow forwards to it only if
  `GlobalAnswerHasStorage(identifier)`; otherwise no shadow is made and the reference takes its route (a Global
  fallback's run-time lookup, which finds the eval's frame binding through `TryResolveDirectEvalBinding`). The B-1c2s
  judge on site (b): "This is required together with (a). It restores 3a's forwarding to the alias, with
  `outerIsGlobal` true" (b1c2s partial L82);
  without (b) a Script alias read in a function holding a sloppy direct eval "would take the alias's storage and skip
  the var the eval introduced" (snippet `c3b3-06`: `3:1:4:1`; (a) without (b) `1:1:1:1`).
- **Per reference** (transcript L946): the gate reads `NameReferenceOf` per reference; with 3a's dictionary for its
  Dynamic facts that is one binary search and one dictionary probe per reference (section 6).

### 3.4 RS2's `With` entries (M3 revised, M7 restored)

[S, re-derived from the surviving words: M3 "eval code's Inherited arguments as Condition(HasInheritedArgumentsPlan,
ResolveInheritedArguments, re-entered VisitIdentifier under compilingInheritedArgumentsWithoutPlan) plus
ResolveInheritedArgumentsCallee / TakeInheritedArgumentsThis over a [ThreadStatic], against design 4.3's single
ResolveInheritedArguments(evalRunId, throwIfMissing)" (transcript L942); M7 "BuildInheritedArgumentsPlan returning
silently when functionFactsByOffset lacks a function" (L944), ruled "now `FunctionFactsOf(s.Function)`" (run report
l. 257); the review "M7's plan only runs under `HasWithEntry`" (run report l. 356). The hand-over across evals rests on
a **summary**, not a record: the session's compaction summary of a lost message fix reads "at every direct eval whose
callee's answer has a With entry, and at each direct eval that eval code makes in turn, a / flag is passed through the
eval compile's code cache" (transcript L114; [SUMMARY session], its content [inference]); under 88a it is not applied
as a record, and the hand-over below is [open] for the review and the development checks (risk 5).]

1. **A reference under `with`.** As the dispatch (3.1) reads, an answer with **any** `With` entry in its `DynamicScopes`
   takes the base's walk unchanged (`TryGetStaticByWalk`), and so the base's with handling as it stands
   (`withBoundaries`, `ResolveWithObject`, L415-429, and the with tail, with **the walk's own fallback**, not the
   answer's `FallbackKind`); a Static answer (a binding declared inside the with body) takes the walk as well. The
   answer only selects the route; `VisitWithStatement` and the run-time with lookup are unchanged [inference: equal to
   the base on every reference, since the base's walk inside a with boundary and the model's Static answer name the same
   binding].
2. **The eval callee with a `With` entry.** At `eval(...)` (L88-128 [code]) whose callee answer has a `With` entry, the
   call's `this` is the with object that supplies `eval`, else `undefined` (EvaluateCall's WithBaseObject [spec]);
   `DirectEvalSupport.Execute` still decides at run time whether the callee is %eval% (a with object whose `eval` is
   %eval% still makes a direct eval: `3b-13`). The base passes `undefined` (`VisitArguments(null, ...)`, L78 [code]) and
   excludes `eval` from the with-callee `this` branch (L452-457 [code]), so an `eval` method a with object supplies runs
   with `this` undefined: snippet `3b-02` `false:undefined` -> `true:fn` (toward; node and edition `true:fn`).
   **The run-time form** [S, RB-2c review]: as the base's with-callee branch does (`VisitCallExpression.cs` L466-490
   [code]), the callee is probed once: `ResolveWithObject(key)`, then `GetWithObjectBindingValue` when a with object
   holds the name, else `ResolveIdentifierWithoutWithScopes(key)` (HasBinding's single-probe contract: a proxy with object
   sees one `has`). **Only the argument list's `this` changes** (the one `DirectEvalSupport.Execute`'s fallback
   `InvokeFunction` passes for a callee that is not %eval%); Execute's `@this` (`scope.Top.ThisExpression`,
   `VisitCallExpression.cs` L178-191; `compiled(new Arguments(@this ?? context))`, `DirectEvalSupport.cs` L229 [code]),
   which is a direct eval's `this`, never changes: control `3b-16` (`false:true:number` at node, the edition, the
   reference, 3a and 3b).
3. **Eval code's Inherited `arguments`.** At such a call (2), the compiler builds an inherited `arguments` plan **only
   when a `With` entry precedes, in the callee's `DynamicScopes`, the Parameters or Function scope of the function that
   owns `arguments`** (the nearest non-arrow function: an arrow has none of its own) [S, RB-2c review], and the plan's
   run-time half consults **only those with objects** (the ones between the call and that function), then the
   function's `arguments` binding. Eval code's `arguments` meets the function's own binding before any with outside it
   (EvalDeclarationInstantiation and the environment chain [spec]): `var o = { arguments: 1 }; with (o) { var f =
   function () { return typeof eval('arguments'); }; }` gives `object`, which the base gives too (the captured outer with
   is skipped for the overlay's `arguments` binding, `JSContext.cs` L1600-1601, the #921 logic [code]); a gate on "the
   callee's answer has a `With` entry" would have read the outer with object (`number`, away): control `3b-15`
   (`object:object`). **Where no function owns the call** (a Script-level or eval-top-level `with (o) eval(...)`:
   `s.Function` is null) no plan is built and `FunctionFactsOf` is never asked [S]; eval code's `arguments` keeps the
   base's route there (`var r; with ({ arguments: 1 }) { r = typeof eval('arguments'); }`: `number` at node and at the
   base, unmoved). The plan is `BuildInheritedArgumentsPlan(FunctionFactsOf(owner))`, the redo reading M7's
   `s.Function` as that owner [S] (**M7 RESTORE**: the per-function map's miss throws, as commit 2's map does); a flag
   is passed through the eval compile's code cache [open: the hand-over above, risk 5]; eval code's `arguments` reference
   (Inherited) is compiled as `Condition(HasInheritedArgumentsPlan, ResolveInheritedArguments(...), <the base's
   route>)`, with `ResolveInheritedArgumentsCallee` / `TakeInheritedArgumentsThis` over a `[ThreadStatic]` (**M3
   REVISE**: the candidate's form kept, against the lost design 4.3's single `ResolveInheritedArguments(evalRunId,
   throwIfMissing)`). **Snippets**: `3b-14` (an arrow made under `with ({ arguments: 1 })` in a function reads
   `arguments` in its direct eval): `object` at 3a [inference, medium: the arrow's scopes are captured at its creation,
   `CreateFunction.cs` L571-572, and `JSContext.ResolveIdentifier` skips a captured with for an active eval-overlay
   binding, L1600-1601] -> `number` at 3b (toward; node and edition `number`), the plan's designed move; `3b-04` (the
   with opened in the function's own body, not captured): `number` at the base already [code: `VisitIdentifier.cs`
   L374-377 sends eval code's `arguments` to `JSContextBuilder.ResolveIdentifier`; `JSContext.ResolveIdentifier`,
   L1598-1622, calls `TryResolveWithObject` first; DirectEvalSupport never suspends the with scopes], so unmoved, a
   control (the pre-review text predicted `object` -> `number` there); `3b-05` (an empty with object) `object`,
   unmoved.

*Not taken:* (a) the lost 4.3 form (single helper): section 17's M3 ruling was REVISE, the candidate's form; (b) a plan at
every direct eval (M7's gate is a `With` entry inside the owner function: without one, eval code's `arguments` keeps the
base's route); (c) the gate "the callee's answer has a `With` entry" (it reads an outer with object first: `3b-15`);
(d) counterparts of 79a's window-1 rows: see 7.2 and Q-155-61.

### 3.5 The B-1c2s fix (IsScriptAnnexBAliasName; GlobalAnswerHasStorage at the three sites)

**The cause** (the B-1c2s judge, b1c2s partial L2-9, surviving words): "RS3's new lowering of a Script-level
reference to a Script's Annex B alias. When the model answers such a reference Global, c3b2 no longer reads the alias's
storage (`JSVariable.GlobalValue`, which is the global object's property). It now calls `JSContext.ResolveIdentifier`,
which reads the engine's `globalVars` mirror before the property. In the 16 rows that mirror entry still holds "first
declaration" after the global-level direct eval." The model answers such references Global by design ("not a Script's
alias, whose references stay Global since GlobalDeclarationInstantiation's checks can leave it unmade",
`F/SemanticModel.cs` L1199-1201 [code]); the base reads the alias through VisitProgram's binding, whose Expression is
`JSVariableBuilder.Property` (`Statements/FastCompiler.VisitProgram.cs` L283-296 [code]). The premise "both read the
same value" (the lost design's section 5) is withdrawn [RECORDED, judge "Design records ... to revise"].

**The fix** (the judge's sketch, b1c2s partial L55-95, quoted; carried, its first comment rewritten as below):

```text
Syntax/FastCompiler.ModelFacts.cs:
+    // Row RS3: whether `identifier` names an Annex B alias the model gives a Script's block function (row AB1), whose
+    // binding this compile's VisitProgram made as the global object's property. A Global answer for it keeps that
+    // storage, as a host's argument name does. Eval code (direct or indirect) makes no such binding.
+    private bool IsScriptAnnexBAliasName(AstIdentifier identifier)
+    {
+        if (isDirectEvalCompilation || programAnnexBAliasNames == null) return false;
+        var en = programAnnexBAliasNames.GetFastEnumerator();
+        while (en.MoveNext(out var n)) if (n.Equals(identifier.Name)) return true;
+        return false;
+    }
Expressions/FastCompiler.VisitIdentifier.cs:
+    // Row RS3: the Global answers whose binding this compiler holds: a host's argument name, a Script's Annex B alias.
+    private bool GlobalAnswerHasStorage(AstIdentifier identifier)
+        => IsHostArgumentName(identifier) || IsScriptAnnexBAliasName(identifier);
```

**The comment 3b writes** over `IsScriptAnnexBAliasName` [S, RB-2c review; the judge's "whose binding this compile's
VisitProgram made" is not true of a list taken from the model]: "Row RS3: whether `identifier` names an Annex B alias
the model gives a Script's block function (row AB1). VisitProgram makes each such alias's binding as the global
object's property (the bridge admits every alias the model gives); a name the bridge admits and the model refuses is
not in this list (R-3b-13). A Global answer for a listed name keeps that storage, as a host's argument name does. Eval
code (direct or indirect) makes no such binding."

`GlobalAnswerHasStorage` replaces `IsHostArgumentName` at exactly three sites: **(a)** `TryGetStorageByKind`'s Global
case ("The walk stays as it is now. If the walk finds nothing it returns false, so the run-time lookup is used ... do not
throw"); **(b)** `TryResolveEvalShadow`'s outer-binding guard ("This is required together with (a)"); **(c)** the
`undefined` fold. Rules carried: "Do not gate on `IsStrictMode`" (a strict function in a sloppy Script keeps 3a's storage read,
`c3b3-05`); "`isModuleCompilation` needs no gate"; the comments that say every other Global answer is false, and
`TryGetStaticIdentifierVariable`'s summary comment, are rewritten.

**`programAnnexBAliasNames` in the redo** [S]: at the redone 3a no such field exists (`rb2b/design-3a.md` 2 keeps every
other AB1 alias on `AnnexBFunctionNames`; the lost c3b2's field came from a lost commit, the judge reading it as filled
inside the 15 files [RECORDED: patch lens, "MapFunctionFacts" uses it]). 3b fills it in the constructor from the model,
before the model is dropped: over `model.Scopes`, each `Declaration` with `IsBlockFunction` whose `AnnexBAlias` is of
kind `BindingKind.BlockFunctionAlias` and whose variable scope by 59b's walk (`design-3a.md` 3.2,
`ArgumentsAliasVarScopeOf` without its `arguments` filter) is the `Script` scope gives its `Name` (a composition of
public answers, 59b). It is null in eval code (`isDirectEvalCompilation`, which an indirect eval sets too:
`JSGlobal.cs` L145 [code]). *Not taken:* (a) reading the bridge's `program.AnnexBFunctionNames` (the bridge's, not the
model's: 53b); (b) trace 2's variant filling the set in `Statements/FastCompiler.VisitProgram.cs` (`45944baf`, "a 16th
path outside the declared 15"); (c) a hash set in place of the sketch's list scan (a performance change: with R-3b-4,
section 6).

**The bridge and the model differ** [code: `Broiler.JavaScript.Parser/Bridge/BridgeScopes.cs` L30's doc and
`RegisterAnnexB`; `F/SemanticModel.cs` L593, `AnnexBAlias`'s remarks]: the bridge refuses a Script alias only when "a
lexical declaration of the name that the walk has already passed" stands between; the model refuses it when a scope
between declares the name "before or after it in the source". A name the bridge admits and the model refuses (a later
`let f` in an enclosing block: `{ { function f() { return 1; } } let f; }`) still gets VisitProgram's property-backed
binding (`Statements/FastCompiler.VisitProgram.cs` L283-296 [code]), whose copy-out `IsAnnexBHoistingBlocked`
suppresses; at 3b its Global answers go to `ResolveIdentifier` (`f` is not in `programAnnexBAliasNames`), which reads
`globalVars` before the property, so after a global-level direct eval it may read a stale entry (R-3b-12's mechanism;
`undefined` there would make `f()` a TypeError), where 3a reads the property (`function:2`, node and edition alike
[inference]). `delete f` of such a name changes route as well (from the binding's non-deletable path to
`DeleteIdentifier`, `Expressions/FastCompiler.VisitUnaryExpression.cs` L82-86 [code]). Recorded as **R-3b-13**
(section 5) with DIAG snippet `3b-17`; no e-step file reaches it [RECORDED: RB-2c's model-soundness review scan: no
later-lexical file in any e population; the 8 `*-global-skip-early-err-try.js` files would qualify only if the bridge
did not count a destructured catch parameter as lexical, and they hold no eval]. *Not taken* [S, a session point]:
making `GlobalAnswerHasStorage` true also when the walk finds the program-scope binding VisitProgram made for an Annex B
name (3a's read for every name the compiler holds, model-listed or not): it reads the bridge's list through
VisitProgram, against 53b's model-only reading, and departs from the judge's sketch; the session may take it instead
(decision 16 of the response).

**What the fix does not touch**: the engine's `globalVars` mirror (R-3b-12, section 5); eval code's copy-out
(`AppendAnnexBOuterBindingAssignments`, unchanged; c3b2's 16 direct `existing-var-update` rows passing showed the eval
writes the property [RECORDED, fixer CS1]).

### 3.6 What 3b keeps

3a's walk, maps, holder cells, rule (b) and tail-call hold (`design-3a.md` 3); `VisitWithStatement` and the run-time
with lookup; `MaterializeArgumentsBinding` (FF3); the direct-eval overlay and its capture; eval code's copy-out; the
engine (103a); every Annex B alias's lowering (AB1's rest); `TryResolveBinding` (3g).

## 4. Section 17's rulings, carried (M1-M8)

Names and rulings [RECORDED, rules line 468; c3b2 source state per the B-1c2r design lens, run report l. 257: "M1
removed ... M5 narrowed to `arguments`. M7 is now `FunctionFactsOf(s.Function)`. M2 (the boundaries.Count throw), M3
(HasInheritedArgumentsPlan, TakeInheritedArgumentsThis, ThreadStatic), M6 (`!IsHostArgumentName` in the undefined fold)
and M8 (the Global/IsHostArgumentName guard) are all still in the retake source"]. Their section-17 texts are [LOST];
each "governing text" below is this design's [S].

| M | The mechanism (surviving words) | Ruling | Governs here | Reach (section 9) |
|---|---|---|---|---|
| M1 | TryResolveEvalShadow's compiler-scope own-binding early return | **RESTORE** (removed) | 3.3 | controls `3b-06`, `3b-07`; probe `rs1-eval-own-var-nested-reader` |
| M2 | the `boundaries.Count != crossed.Count` compile-time throw | **REVISE** (kept) | 3.3 | throws nowhere predicted (step a) |
| M3 | eval code's Inherited arguments plan (Condition, ResolveInheritedArguments, ThreadStatic helpers) | **REVISE** (kept; gated on a `With` entry inside the owner function) | 3.4 item 3 | `3b-14` (designed move), `3b-15` (gate control), `3b-04`, `3b-05` (controls); plans built at e-eval's `global-env-rec-with.js` and Issue921's `g`, whose eval code names no `arguments` (WA = 0, 9.5) |
| M4 | the unlisted comment rewording "Design section 4a, the eval case" -> "Row RS2, the eval case" | **REVISE** (kept; "17.4 carries the entry") | the comment reads "Row RS2, the eval case" | comments only |
| M5 | this/super declined by name in TryResolveEvalShadow | **RESTORE** (narrowed to `arguments`) | 3.3 | `3b-08` (with the fold) |
| M6 | host-argument exclusion in the undefined fold | **REVISE** (kept; widened to site (c)) | 3.2 | no reach: no host argument is named `undefined` (3.1); `3b-09` and probe `rs1-function-ctor-params-static` are Static-parameter controls |
| M7 | BuildInheritedArgumentsPlan returning silently on a missing function | **RESTORE** (`FunctionFactsOf`, throws) | 3.4 item 3 | as M3; the throwing miss is reached at every plan (risk 5) |
| M8 | the Global/IsHostArgumentName guard in TryResolveEvalShadow's outer binding | **REVISE** (kept; widened to site (b)) | 3.3 | `c3b3-06`, `3b-11`; its host-argument half has no gated reach (9.2) |

**17.1(c)'s claims**: its "parse-side" premise and its e-step "cannot reach" sentence are withdrawn (reading (viii);
B-1c2s writer: "its conclusion still holds, but its "parse-side" premise is withdrawn"); section 9.5 re-derives.
**17.8's complexity reading** ("no term worse than n log n, R-3b-4 speed-ups not taken at the retake") is re-derived in
section 6, which finds an O(r·a) term.

## 5. Residuals and records

| Name | Records | This design's shape and answer | Status |
|---|---|---|---|
| **R-3b-8** (rewritten) | the lost design's "latent toward move in test262 annexB global-code" was contradicted by the e-annexb away move [RECORDED correction E, 32]; the judge: "R-3b-8 become: a Global alias keeps its storage, and nothing moves" | a Global alias keeps its storage (3.5); **the latent update/delete shape** [RECORDED, review CS4, fixer]: `f++` and `delete f` of a Script alias in a function whose own direct eval declares `var f` take `TryGetStaticIdentifierVariable` directly (`InternalUpdateExpression.cs` L80, `VisitUnaryExpression.cs` L82 [code]), never `TryResolveEvalShadow`, so site (a) gives them the alias's storage: 3a's lowering, off the edition; c3b2's run-time lookup was on it. Snippet `3b-10` (DIAG): `5:number:false:number:number` at 3a and 3b [inference], node and edition `6:function:true:function:function` | **kept at 3a's lowering**, not a move against 3a; no population reaches it (ALU = 0, 9.5). *Not taken:* restricting (a) to `Kind == Global` (the shadow a read creates and the run-time lookup would coexist in one function; it needs its own review) |
| **R-3b-12** (open) | B-1c2s, as the CS2 lens worded it and the fixer applied it (b1c2s partial L229, L339): "the run-time lookup's globalVars entry for the alias holds the first function after a global-level direct eval. Per the engine source this requires the eval-captured cell to differ from the registered entry; whether the second cell comes from the compiler's construction/capture of the alias or from the engine is not established; not fixed" | discriminator `c3b3-09` (DIAG): field 1 a control; fields 2 and 3 unpredicted: `2:2:2` one cell, `2:2:1` a second registered cell [inference]. **Reach also**: a Script alias read under `with` after a global-level direct eval (`{function f(){return 1}} eval('{function f(){return 2}}'); with({}) f()`, node `2`) takes `ResolveIdentifier` at 3a and at 3b alike (the boundary walk declines a binding outside the boundary): unmoved, exposed as at 3a | **recorded open**; no fix proposed; a fix found outside the compiler folder goes to the owner (83a); neither the fix nor any prediction depends on it |
| **R-3b-13** (new, RB-2c review) [S] | a Script block function the bridge gives an alias and the model does not (3.5) | DIAG `3b-17`: `function:2` at node, the edition and 3a [inference]; at 3b unpredicted (the run-time lookup, `globalVars` first; a TypeError if it reads `undefined`); `delete` of such a name changes route | **recorded open**; no population reaches it; the alternative (3a's read for every name VisitProgram binds) is a session point (3.5) |
| Eval code's `undefined` (kept folded) [S] | RB-2c review shapes: a caller's parameter or a with property named `undefined` read by eval code | the base's fold kept for Inherited answers (3.2): `undefined` at the base, 3a and 3b; node and edition `number` | **recorded, off the edition as at the base**; not a move against 3a |
| R-3b-4 | "R-3b-4 performance revision not taken at the retake, carried to B-1c2b", "with its not-taken offset dictionary" | section 6 | **not taken; carried to B-1c2b** |
| R-3b-11, R-3b-2 | "R-3b-11 carried"; "R-3b-11 with R-3b-2" (correction E, 38) | [LOST] texts | carried by name |
| F5, X4 | R2's README names them for 3b; 76a lists them; rules line 428: X4 "for 3b or later engine work" | [LOST] shapes; F5's window-1 shapes not read (89a) | carried by name; no snippet (Q-155-61) |
| 3a's residuals | `design-3a.md` section 4 (R-3a-1 to R-3a-4; E-1 to E-3); rules line 428: "RS2 escape, X3-K both forms, program-scope walk, R-3 (e), X3-N" and X4 "stay residuals for 3b or later engine work" | unchanged by 3b [inference: 3b changes no holder, frame or walk] | carried (103a; rules line 428) |

## 6. Step c: the timing test and the per-reference work (R-3b-4 not taken)

`DeclarationDenseSourceTests.ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount` [code, `783e5759`
L35-103]: sources of 500 and 2,000 lines `function f<i>(){return <i>;}`, each compiled once untimed, then three paired
alternating samples; the medians must satisfy `wide < baseline * 8.0`. **The sources hold no `Identifier` reference**
(only binding identifiers and number literals), so 3b's per-reference work there is nil: `MapNameReferences` sorts an
empty array, `NameReferenceOf` is never called, no Global answer reaches `IsScriptAnnexBAliasName` and the Script's
alias list is empty. 3b's other per-compile work is one pass over `model.Scopes` for the alias names (linear in the
declarations) beside 3a's walk (linear). **The terms**: the sort is O(r log r) in the references r, each lookup
O(log r), and the alias scan O(a) per Global answer with a the Script's alias count (the sketch's list scan), so
**O(r log r + r·a)** in all, O(n²) at worst (a Script with n block-function aliases and n global references); in the
timing test r = 0 and a = 0. 17.8's "no term worse than n log n" therefore does not hold in general [corrected at
RB-2c's review]; a hash set of the alias names (O(1) per Global answer) is carried with R-3b-4 to B-1c2b (3.5, not taken
(c)). Recorded takings: B-1c2's `de1fa3a9` (the same map) 9.5x then a passing rerun; c3b2 passed at its first taking
(18.115 s) [RECORDED]. Under 90a a fail-then-pass taking is host timing and the stage continues; both failing stops to
the owner. **R-3b-4** (an offset dictionary for 3b's map and the skip of `TryResolveEvalShadow` without a SloppyDirectEval
entry) **is not taken**, carried to B-1c2b [RECORDED]; the redone 3a's own Dictionary of Dynamic facts and its gate are
3a's design, not R-3b-4's.

## 7. The snippets (D1, D2) and step d's (94a)

### 7.1 The set

`rb2c/snippets-3b/`: **27** snippets (23 before RB-2c's review, which re-labelled `3b-04`, renamed `3b-09` and added
`3b-14` to `3b-17`), each a Script printing one line `<name> => <value>` (devcheck-v13.py's form),
written by `rb2c/work/gen_snippets3b.py`; `expected.tsv` (devcheck-v13.py's form), `expected-rows.tsv` (predicted 3b,
predicted 3a with its basis, node v22, edition, direction against 3a, mechanism, basis, and the sha256 of v13's row
text `"<name> => <value>\n# exit=0\n"` for 3b and 3a), `MANIFEST.sha256` (the 27 `.js` files, run-step-v13.sh's form)
and `SHA256SUMS` (all 30 files). Under 94a they are hashed before RB-4 and run in 3b's development checks and at every
step d, the reference's included.

| Group | Snippets | Written from |
|---|---|---|
| C: the ten c3b3 snippets, by name | `c3b3-01-alias-direct-block` ... `c3b3-10-alias-typeof-before-and-after` | the B-1c2s judge's table (b1c2s partial L120-131), the writer's two additions, the fixer's CS3 and the verifier's check 3; texts re-derived from their one-line descriptions and recorded rows; c3b3-09's program is the one the cause-soundness review quotes (b1c2s partial L235), put in v13's answer form |
| R: counterparts of the lost `b1/c3b/snippets` by role | `3b-01` to `3b-13` | the roles and answers the surviving texts give (7.2), the section-17 mechanisms, B.3.2.2, EvaluateCall, the merged step-c test `Issue921EvalWithOrderingTests` |
| V: the RB-2c review's shapes [S] | `3b-14` to `3b-17` | the model-soundness lens's shapes s4 (`3b-14`, which takes d2-18's inferred role), s8 (`3b-15`) and s3 (`3b-17`), and the predictions lens's control of eval code's `this` (`3b-16`) |

**DECISIVE** (read first at D1, the fix's controls first as the B-1c2s draft's decision 7 ordered them): `c3b3-01`,
`-06`, `-05`, `-04`, `-10`, then `3b-02`, `3b-14`. **DIAG**: `c3b3-09` (fields 2-3 unpredicted), `3b-10` (a kept wrong
answer), `3b-17` (R-3b-13, unpredicted at 3b). Every other row EXPECT.

### 7.2 The lost 36, as far as the texts allow

`b1/c3b/snippets` held 36 files (`e9293007`; "All 36 snippet outputs were EQUAL", run report l. 123); `design-3b.md`'s
own set was 27 ("its snippets 27 OK", l. 43). Every text is [LOST]. Which nine joined the design's 27 is not recorded;
[inference, low] they were the residual and D2 snippets the records name for 3b (`c3a2-16` to `-18`, `c3a3-07`,
`c3a3-10` to `-13`, `d2-18`). What survives, and what this set does with it:

| Lost name | What survives | Counterpart here |
|---|---|---|
| 3b-02 | DECISIVE control, `true:fn` at c3b2-dev1 (l. 116) | `3b-02-eval-call-under-with-this` (shape this stage's: EvaluateCall's WithBaseObject; not written from any window-1 name). **Disclosed** [S, RB-2c review]: its output form (`tag: 'fn'`) was chosen to equal the lost 3b-02's recorded `true:fn`, which is also 79a's 3b answer for the window-1 row `w15-eval-call-with` ("false:false to true:fn"), the same "eval call under with" mechanism; the lost 3b-02 may itself have been w15's counterpart. This snippet's 3a answer, `false:undefined`, differs from w15's `false:false` |
| 3b-04 | DECISIVE, `number:number` (l. 116) | `3b-03-with-eval-reads-with-object` (a with control) |
| 3b-05 | DECISIVE, `object:function` (l. 116) | none: no role survives [LOST] |
| 3b-08 | DECISIVE, `object` (l. 116) | `3b-05-eval-arguments-under-empty-with` (role inferred: the control of d2-18's shape) |
| 3b-12 to 3b-18 | "M1's controls" (l. 122); 3b-13, 3b-14 DIAG; 3b-15/16 `e`; 3b-17/18 `5:5` | `3b-06-eval-own-var-nested-reader` (`e`), `3b-07-eval-write-own-var-closure` (`5:5`); 3b-12, -13, -14: none [LOST] |
| 3b-21 | the only D1 snippet the fix reaches; no eval; `function:1` in node and at c3b2-dev1 | `3b-01-script-alias-no-eval` |
| d2-18 | a D2 snippet; `object` at 3a, `number` at 3b (79a; l. 117) | `3b-14-arrow-eval-arguments-captured-with` (role inferred from M3/M7's words; `3b-04`, first written for it, is a control since the base already answers `number` there, 3.4 item 3) |
| c3a2-16 to -18, c3a3-07, c3a3-10 to -13 | 3a's residual snippets (rules lines 410, 428; 77a) | `rb2b/snippets-3a/` `3a-15`, `3a-25`, `3a-27` and the R-3a snippets, which run at 3b's step d too (unmoved by 3b [inference]) |
| 3b-01, 3b-03, 3b-06, 3b-07, 3b-09 to 3b-11, 3b-19, 3b-20, 3b-22 to 3b-27 | nothing but the count | none [LOST] |

`3b-15` to `3b-17` have no lost counterpart (the review's shapes, 7.1).

Not written [S]: no counterpart of 79a's window-1 rows `w06`, `y03`, `w15` (the 89a dated text: no new snippet "is a
re-writing of a window-1 program from its surviving name or text"; 102a reversed that for y04 alone), with `3b-02`'s
coincidence with w15's answer disclosed above; Q-155-61 asks.
*Not taken:* re-using the lost numbers for new shapes beyond the roles above (a number would suggest a text that is lost).

### 7.3 Answers

| Snippet | Predicted 3b | Predicted 3a (previous) | node v22 | Edition | Against 3a |
|---|---|---|---|---|---|
| c3b3-01-alias-direct-block | `function:2:2` | same [RECORDED column] | same | same | unmoved (without the fix `function:1:2`) |
| c3b3-02-alias-indirect-block | `function:2:2` | same | same | same | unmoved |
| c3b3-03-alias-no-eval-control | `function:2:2` | same | same | same | unmoved |
| c3b3-04-alias-direct-if-switch | `2:2` | same | same | same | unmoved (without the fix `1:1`) |
| c3b3-05-alias-read-in-function | `2:2:function2` | same | same | same | unmoved (without the fix `1:1:function1`) |
| c3b3-06-alias-under-function-eval | `3:1:4:1` | same | same | same | unmoved ((a) without (b) `1:1:1:1`) |
| c3b3-07-alias-write-after-direct-eval | `5:5` | same | same | same | unmoved |
| c3b3-08-var-update-control | `function:2:2` | same | same | same | unmoved |
| c3b3-09-alias-read-in-later-eval-diag (DIAG) | `2:?:?` | `2:?:?` | `2:2:2` | `2:2:2` | unmoved [inference: eval code answers Inherited] |
| c3b3-10-alias-typeof-before-and-after | `undefined:function:2` | same | same | same | unmoved |
| 3b-01-script-alias-no-eval | `function:1` | same | same | same | unmoved |
| **3b-02-eval-call-under-with-this** | `true:fn` | `false:undefined` [code] | `true:fn` | `true:fn` | **toward** |
| 3b-03-with-eval-reads-with-object | `number:number` | same | same | same | unmoved |
| 3b-04-eval-arguments-under-with | `number` | same [code: the base reads the with object] | same | same | unmoved (control) |
| 3b-05-eval-arguments-under-empty-with | `object` | same | same | same | unmoved |
| 3b-06-eval-own-var-nested-reader | `e` | same | same | same | unmoved |
| 3b-07-eval-write-own-var-closure | `5:5` | same | same | same | unmoved |
| **3b-08-eval-declares-undefined** | `number` | `undefined` [code: the fold] | `number` | `number` | **toward** |
| 3b-09-function-ctor-params-static | `1:number` | same | same | same | unmoved (Static parameters) |
| 3b-10-alias-update-delete-under-function-eval (DIAG) | `5:number:false:number:number` | same [inference] | `6:function:true:function:function` | as node | unmoved (R-3b-8) |
| 3b-11-global-read-in-eval-function | `object:2` | same | same | same | unmoved |
| 3b-12-with-closure-reads-with-object | `9010` | same [code: Issue921 asserts it] | same | same | unmoved |
| 3b-13-with-eval-property-is-real-eval | `-1` | same [inference] | same | same | unmoved |
| **3b-14-arrow-eval-arguments-captured-with** | `number` | `object` [inference, medium] | `number` | `number` | **toward** |
| 3b-15-outer-with-function-eval-arguments | `object:object` | same [code] | same | same | unmoved (gate control) |
| 3b-16-with-eval-this-unchanged | `false:true:number` | same [inference, high] | same | same | unmoved |
| 3b-17-bridge-only-alias-global-eval (DIAG) | `?:?` (unpredicted) | `function:2` [inference] | `function:2` | `function:2` | unpredicted (R-3b-13) |

**Totals** (27): **3 designed moves against 3a, all toward** (`3b-02`, `3b-08`, `3b-14`; `3b-14`'s 3a answer an
inference, medium: if 3a already answers `number` there it is unmoved and the count is 2); 23 predicted unmoved (DIAG
`c3b3-09` and `3b-10` among them, in their predicted fields); `3b-17` (DIAG) unpredicted at 3b (R-3b-13). node v22
equals the edition on every row (no block function named `arguments` here); `3b-10` is a known wrong answer kept at
3a's lowering. Against the reference: the same 3 (commits 1 to 3a move none of these [inference: none changes a Global
answer's route, the eval callee under `with`, eval code's `arguments` or the fold]).

**Under 94a and 101a's form**: no record admits a snippet answer against the reference, so **these 3 moves stop 3b's
step d and come to the owner as Q-155-7** with their observed answers (94a: "a snippet a commit is designed to move
stops that step and comes to the owner as Q-155-7"; 101a's form for 3a: "nothing ... is admitted now; 3a runs, stops at
step d, and Q-155-7 carries the observed answers by name, then a dated text and a retake"). The B-1c2s fix's controls
are all unmoved against 3a by design. 3a's 43 snippets plus y04's eight (`3a-01` to `3a-08`, 102a; the 51 files of
`rb2b/snippets-3a/`) and RB-1b's `snippets-1-2/` also run at 3b's step d: predicted unmoved against 3a [inference: 3b changes no holder, eval boundary or rule-(b) frame]. Their
shapes 3b reaches [scan: `rb2c/work/check3a-snips.js`, output `check3a-snips.out`]: no `undefined` reference, no
Function constructor with parameters, no Script block function; a direct eval under `with` only in `3a-22` (its object
supplies no `eval`, its text names no `arguments`: unmoved, 3.4); a non-callee `eval` in `3a-02`, `3a-25` to `3a-27`
(`(0, eval)`) and RB-1b's `s12-offset-key` (`(eval)(...)`, `= eval`), each a Global answer or a Dynamic one with a
Global fallback and no compile-time binding, so the run-time lookup the base takes (unmoved).

### 7.4 D1 and D2

- **D1** (`b1/dev/c3b-dev1` under the redo's labels): the candidate's development object with `B1_DEV_SNIPPETS` the
  merged step-d snippet folder (RB-1b's, 3a's, 3b's), the bundle's probes and the B-1 probes. CLEAN needs every DECISIVE
  and EXPECT row EQUAL to `expected.tsv` and every B-1 probe MATCH (99a). A row at another answer is a design revision
  (re-reviewed), then D2.
- **D2**: after a revision, the same set; `devcmp-v13.py` against D1 with its substitutions (the folder label; the
  `probes-b1.txt` header, reading (vii)). Up to three checks; not clean after the third is DEVSTOP_Q Q-155-39.

## 8. B-1 probes 3b needs (to be added to the probe manifest before RB-4)

A probe runs as indirect eval code (`tt`), where `isDirectEvalCompilation` is set (`JSGlobal.cs` L145 [code]), so no
probe reaches the Script-alias half of RS3 [RECORDED: the B-1c2s collateral lens, "No .js probe is reached: each runs as
indirect eval code"]. Only shapes where node, the edition, the reference and every commit to 3b agree are proposed;
each twins a snippet. `rb2c/b1probes-3b/` (`probes-3b.js`, `expected-3b.tsv`, `manifest-3b.tsv`; node v22's answers by
RB-1b's oracle, prelude and epilogue, read only, `rb2c/work/gen_probes3b.py`):

| Probe | node v22 | Pins | Twin | Base equal to node [inference] |
|---|---|---|---|---|
| `rs1-function-ctor-params-static` (renamed at RB-2c's review from `rs3-host-argument-names`) | `"1:number"` | the Function constructor's parameters are real parameters (Static), not host arguments; `undefined` as a parameter is not folded | `3b-09` | high |
| `rs2-with-closure-reads-with-object` | `9010` | the run-time with lookup unchanged | `3b-12` | high (a merged test asserts it) |
| `rs1-eval-own-var-nested-reader` | `"e"` | M1 restored: an own binding is Static | `3b-06` | high |

**RB-1b's set at 3b** [inference]: every probe MATCHes at 3b as at 3a; the `dynfn-*` probes' parameters are Static
(`CreateDynamicFunction` passes no `argsList`, 3.1), so they take the walk as at the base, not `IsHostArgumentName`
(`dynfn-valid-params-body` `42`, `dynfn-default-parameter` `2`, `dynfn-generator-constructor` `5`): MATCH, high; 3a's
four probes are unmoved, and the 100a probe (`de3-param-initialiser-var-arguments`, an early error at the edition's
`"SyntaxError"`) MATCHes at the reference and at every commit [inference: `DirectEvalSupport.cs` L736-748 refuses it at
`783e5759`; `design-1-1c.md` 8.1 step d]. *Not proposed as probes* [S]: twins of `3b-14` (its 3a answer is an
inference: a DIFF would stop under 99a), `3b-15` and `3b-16` (a twin adds nothing the snippet does not pin) and `3b-17`
(Script-alias code, which a probe, as indirect eval code, never reaches). **The set to hash before RB-4**: RB-1b's 79
(`s155/b1probes/probes/`, the 100a probe among them), RB-2b's 4 (`rb2b/b1probes-3a/`) and these 3: **86 probes**, once
the session merges them into `s155/b1probes/`.

## 9. Predictions per step

Against the reference, every step adds 3b's moves below to those `design-1-1c.md` 8, `design-2.md` 4 and
`design-3a.md` 7 predict for commits 1 to 3a; against 3a, only 3b's. A move outside them, or one at another answer,
stops (Q-155-7; step c under 90a).

### 9.1 Step a (P and K)

No move against 3a: 3b changes no parser and no early error. New code at every K compile: `MapNameReferences` (a
second entry at one offset throws), the alias pass, M2's throw, M7's throwing miss (reached wherever a direct eval
stands under a `with` inside the function that owns `arguments`, 3.4 item 3). Predicted: none throws [inference;
risks 1-3, 5]. The lost c3b2's step a equalled c3a4's [RECORDED].

### 9.2 Step b

`parser-sha256` unchanged; the pass column unchanged; every closure-sensitive suite passes: RS1's
`CaptureLayoutTests`, `CapturedNumericLocalTests`, `CapturedScopeCallbackTests`; RS2's
`Issue828WithClosureUnscopablesTests`, `Issue921EvalWithOrderingTests`; `Issue912LabeledFunctionTests` (holds aliases,
no reference reaches them [RECORDED, collateral lens]). The lost c3b2's step b equalled c3a4's [RECORDED].
**`IsHostArgumentName` has no gated reach** [inference]: step b's only Modules class, `ModuleScopeIsolationTests`
(`closure-suites.txt`), loads ES modules only (imports, no `require`), whose wrapper names are never `Identifier`
references; the classes that load CommonJS code (`TopLevelAwaitCommonJsTests`, and the `require` calls in
`ModuleSemanticsTests`, `ImportAttributeEnforcementTests`, `JsonModuleTests`) are in no gated step (step c builds the
compiler, parser and integration test projects only). A miss there would make every CommonJS `require` throw "require is
not defined". *Proposed* [S]: 3b's development checks run `Broiler.JavaScript.Modules.Tests` whole once before RB-7;
*not taken*: leaving the host-argument half unchecked until a later stage.

### 9.3 Step c

No test moves. Reached [RECORDED, the collateral lens and fixer CP1]: about 20 step-c sources read or write a Script
alias with no direct eval and no `with` (`Issue634Tests`, `Issue617Tests`, `Issue667Tests`, `Issue761Tests`,
`MinifiedSourceTests`, `CompilerTests`' B.3.5 catch shapes): site (a) returns them to 3a's storage read; all passed at
c3b2 and at 3a. `Issue921EvalWithOrderingTests` (3.4: its `directWith({eval: eval, a: -1000}, ...)` call has a with
object whose `eval` is %eval%, still a direct eval; its `g(obj, s)`, a direct eval under a `with` in `g`'s own body,
builds an inherited-arguments plan, so M7's `FunctionFactsOf(g)` is reached, and its eval code names no `arguments`;
`directWith` and `w` make their function under the with, so the with lies outside the owner and no plan is built)
[inference]. The timing test: section 6.

### 9.4 Step d

| Part | Against 3a | Against the reference | Basis |
|---|---|---|---|
| Engine vectors | unmoved: the alias vectors `semantics/annex-b/ab1/0001`, `ab1/0006`, `syntax/annex-b/eg0004/0001`, `eg0005/0001` have no direct eval (site (a) keeps their storage, as 3a) | plus commits 1 to 3a's | [RECORDED: c3b2's engine-vectors cmp-equal to c3a4's; fixer CP4] |
| Bundle probes | unmoved (indirect eval code) | plus commits 1 to 3a's | [RECORDED: cmp-equal at c3b2] |
| B-1 probes (99a) | every probe MATCH (section 8; the 100a probe included) | - | 99a |
| Eval code's `undefined` (the probes and bundle probes naming it; `syntax/scripts.vectors`' `eval("function f() { return new.target === undefined; } f()")`) | unmoved: an Inherited answer keeps the base's fold (3.2) | plus commits 1 to 3a's | 3.2 |
| Snippets (94a), 3b's | **3 move toward** (`3b-02`, `3b-08`, `3b-14`); 23 unmoved; `3b-17` unpredicted (DIAG) | the same 3 | 7.3; stop under 94a/101a's form |
| Snippets, 3a's, RB-1b's, y04's | unmoved | as 3a's design | [inference] |
| Window 1 | not taken (89a); 79a's four rows not read | - | 89a |

### 9.5 Steps e (re-derived from the real populations; reading (viii), 83a)

**Populations** [scan: `rb2c/work/scan3b.js` over `rb2c/work/t262/` from the pinned tar, outputs
`rb2c/work/scan-out/reach3b-summary.json` and `reach3b-rows.tsv`]: e-eval-neg `test/language/eval-code` 347 files
(all parsed; 4 module); e-annexb-neg `test/annexB` 1,051 after scan3a.js's exclusion rule (1,037 parsed, 14 refused
under this scan's onlyStrict prefix, 3 raw); e-class-neg the two `class/elements` trees 2,962 (2,254 parsed, 708
refused). The harness (41 files) holds no Script alias, no `with` and no Script-level eval [scan; RECORDED fixer CP5].

**Reach of 3b's mechanisms** (classes defined in `scan3b.js`'s header):

| Step | AL / ALR (alias; references) | ALE (alias + Script direct eval) | ALX / ALU (alias under a function eval; update/delete) | WR / WE / WA (with refs; eval under with; with + eval naming `arguments`) | HA (Function with params: Static parameters, not host arguments, 3.1) | UD (`undefined`/`eval` Dynamic) | IA (eval text naming `arguments`) |
|---|---|---|---|---|---|---|---|
| e-eval-neg | 0 / 0 | 0 | 0 / 0 | 2 / 1 / 0 | 0 | 0 | 192 |
| e-annexb-neg | 89 / **64** | **8** | 0 / 0 | 0 / 0 / 0 | 3 | 0 | 0 |
| e-class-neg | 0 / 0 | 0 | 0 / 0 | 0 / 0 / 0 | 0 | 0 | 12 |

The 64 alias-reach files are exactly the recorded exact reach [RECORDED, fixer CP2 and verifier check 4: "8 direct, 8
indirect and 48 global-code"]: `annexB/language/eval-code/direct` 8, `.../indirect` 8, `annexB/language/global-code` 48;
the 8 with a Script-level direct eval are the 8 `global-*-eval-global-existing-block-fn-update.js` files; every reference
stands at Script level (none in a function, none under `with`). **Not in the scan's classes** [scan: the RB-2 close-out's
recount, `rb2c/work/closeout/scan-undefined.js` over the pinned tar `f58ce791`, acorn 8.18.0; corrected [S] from RB-2c's
predictions review scan's 72, which is the count of files holding it inside a string literal of the eval code]: 96
e-annexb files (192 rows) whose direct-eval string contains `undefined` (`func-*-eval-func-{no-skip-try,skip-early-err-*}`,
`global-*-eval-global-{existing-block-fn-no-init,init,no-skip-try,skip-early-err*}`, twelve families of 8); of these,
**32 files (64 rows) name it as an identifier in eval code** (`func-*-eval-func-no-skip-try`,
`global-*-eval-global-{existing-block-fn-no-init,init,no-skip-try}`) and 64 hold it only inside a string literal of the
eval code (the `skip-early-err` families). The 32 are the files the fold reaches: eval code's Inherited `undefined`
keeps the base's fold (3.2), so unmoved by construction. No
e-step file holds an alias the bridge admits and the model refuses (R-3b-13, 3.5).

| Step | Prediction (rows) | Why |
|---|---|---|
| **e-eval-neg** | **694, equal row for row to 3a's** (recorded 660 / 34 / 0 at the lost reference, commit 2, 3a and c3b2) | no alias; the one direct eval under `with` (`direct/global-env-rec-with.js`: `testcase` evaluates `eval(...)` under `with (o)` in its own body, `o` has no `eval`) stays a direct eval reading through the with object (3.4 item 2) and **builds an inherited-arguments plan** (3.4 item 3; M7's `FunctionFactsOf(testcase)` reached), whose eval code names no `arguments` (WA 0): unmoved provided `FunctionFactsOf` has the function (risk 5); the 192 IA files read `arguments` with no with entry, so M3/M7 do not apply (3.4 item 3); the lost c3b2 matched 3a with M1's patch in place [RECORDED] |
| **e-annexb-neg** | **2102, equal row for row to 3a's** (recorded 1999 / 99 / 4); **the 16 rows of the 8 `global-*-eval-global-existing-block-fn-update.js` files x original/terser predicted passed, as at the reference (unmoved)** | the 64 alias files' Script-level references keep the alias's storage (site (a)), 3a's read: c3b2's only difference from 3a (16 failed) is removed; the 3 HA files (`built-ins/Function/createdynfn-*-comment-params.js`) have Static parameters, the base's walk (3.1); the 32 files whose direct-eval code names `undefined` as an identifier (of the 96 whose eval string contains it) keep the base's fold (3.2); no with, no UD |
| **e-class-neg** | **5924, equal row for row to 3a's** (recorded 5144 / 747 / 33 at 3a; never run at 3b) | class code is strict: no alias, no `with`, no Dynamic answer from a sloppy eval in it; the 12 IA files assert the field initialiser's eval early error (`ContainsArguments`), which no run-time route reaches [inference]; 4 sloppy direct evals outside class bodies (`privatename-not-valid-eval-earlyerr-5` to `-8`) are early errors [RECORDED, verifier check 4] |

The counts are the lost runs' recorded answers, not this scan's; the redo's prediction is "equal row for row to 3a's
observed rows (RB-6) and to the reference's (RB-4)". **No toward e-step move is predicted**; any move at any e step,
either direction, stops at Q-155-7.

## 10. The allow file under 98a (against 3a)

`rb2c/allow-prev-3b.draft.tsv` (v13 spec 2.2's five fields; a draft, not a filed file). **No row is filed under the
records' present rule**: no record admits a snippet answer against the reference (94a: "the list names no snippet"), so
98a's "admitted against the reference" fails for all three designed moves, which therefore stop step d (101a's form).
The three rows are drafted as CONDITIONAL, so that a later owner admission can be filed as written: `d|snippet|3b-02-...`
(`false:undefined` -> `true:fn`), `d|snippet|3b-08-...` (`undefined` -> `number`), `d|snippet|3b-14-...` (`object` ->
`number`), fields 3 and 4 the bare v13 row sums (`sha256:<hex>`, which check-step-v13.py's `load_allow` and lookup
compare exactly), the readable answers in field 5 [corrected at RB-2c's review]; previous answers are replaced by 3a's
observed rows before any freeze. **79a's four
rows** (`w06`, `y03` in two sets, `w15`), its dated files and `b1/c3b/allow-prev.txt` are **not read** (89a: window 1
not taken at step d; its admitted rows recorded as not read). Steps a, b, c, e: no row.

## 11. The commit message (draft)

```text
SJL-15: read the model's static, with and global answers (SJL-15.5 commit 3b)

Every identifier reference's answer from the semantic model is kept by its offset, read
once per compile by commit 3a's walk, and chooses the reference's lowering (rows RS1, RS2
and RS3); the storage stays the lowering's:

- A static answer reads the binding the compiler's scope walk finds, as before.
- An answer with a with entry takes the with lookup. A direct eval whose callee's answer
  has a with entry calls an eval the with object supplies with that object as this, and
  eval code's arguments then consults the with objects inside the function that owns
  arguments before that function's arguments.
- A global answer takes the run-time global lookup, except a name this compiler holds the
  binding of: a host's argument name (a CommonJS module's require, module and exports),
  and a Script's Annex B alias, which keeps its global property binding (answer 83a's
  model read). undefined is folded only for a global answer without such a binding, and in
  eval code as before.
- The eval shadow takes the model's answer for every name but arguments.

Left as they are: the engine's global variable mirror, which can hold an alias's earlier
value after a global-level direct eval; the update and delete forms of a Script alias in
a function whose own direct eval declares the name, which keep commit 3a's lowering; a
block function that the parser bridge gives a global alias and the model does not, whose
global answers now take the run-time lookup; the binding half of RS1, for a later commit.

<the two attribution trailers, exact, last: inserted only into the message file written at commit time ($TRAILERS_FILE), which the message check reads>
```

No 79a line is quoted (89a: 79a's rows not read; the lost messages quoted rules line 447 because 79a governed then).

## 12. Owner-reserved points (drafted questions; nothing asked)

Numbered from NEXT_Q `Q-155-61`. Written to be asked as they stand (the question at most 1,000 characters, options with
the recommended one first, the header its number). **Not drafted as questions** [S]: 3b's three designed snippet moves
(`3b-02`, `3b-08`, `3b-14`;
94a governs; 101a's form is followed: they stop at step d and come to the owner as Q-155-7, count **3**); step c (90a
governs 3b); R-3b-12 (nothing proposed; an outside fix would come back under 83a); the latent update/delete shape (kept
at 3a's lowering: no move against 3a).

### Q-155-61: 79a's window-1 shapes and 3b's step-d snippets

**Blocks:** the step-d snippet set's hash, which must precede RB-4; ask with the other pre-RB-4 points.

**Question (as asked):**

> Q-155-61 (SJL-15.5 B-1 redo, commit 3b). 79a admitted four window-1 rows that the lost 3b moved toward the edition: w06-with-eval-before-after and y03-eval-read-with-around-gated (two sets), number:number to number:function, and w15-eval-call-with, false:false to true:fn. 89a records window 1 lost and its admitted rows not read; the 89a dated text forbids new snippets re-written from a window-1 program's name or text, and 102a reversed that for y04 alone. The redone 3b design writes no counterpart of w06, y03 or w15; its own with-and-eval snippets (an eval method a with object supplies; eval code's arguments under with) come from the section-17 mechanisms and the edition. One coincidence: snippet 3b-02's output was chosen to equal the lost 3b-02's recorded true:fn, which is also w15's 79a answer (its 3a answer, false:undefined, differs from w15's false:false). Should counterparts of w06, y03 and w15 be written for 3b's step d?

**Options** (recommended first):

1. **"Leave them out (Recommended)"**: No counterpart; 89a and its dated text stand; 3b's with-and-eval mechanisms are covered by snippets 3b-02 to 3b-05 and 3b-12 to 3b-16. Departs from nothing.
2. **"Re-derive from 79a's words"**: Write counterparts of w06, y03 and w15 from 79a's names and answers, without their texts, hashed before RB-4; reads 79a's four rows, which 89a records as not read, and takes 89a's not-taken "Re-write the sets on paper" for these three; reverses the dated text for them, as 102a did for y04.
3. **"Development checks only"**: Write them for 3b's D1/D2 only, hashed after RB-4, never run at step d; keeps 89a; departs from 94a.

**Notes**: what survives of the three is only 79a's line (names, sets, answers); w06's and y03's 3a answer
`number:number` would be the previous answer of a designed toward move, so option 2 adds about three designed step-d
moves (each a stop under 94a); `3b-02`'s coincidence with w15's answer is disclosed in the question and in 7.2; seen:
79a, 89a, 94a, 102a; the 89a dated text (`rb2a/dated-2026-12-11-window1-lost.md`).

## 13. Risks the review should test

1. **The map's keys** (3a's H-1 to H-5 widened to every reference): a reference the map lacks, or whose name differs,
   reads "no answer" (the base's walk); the callers (3.0) and the throw on a duplicate offset; the skipped `GetVariable`
   side effect (3.1).
2. **The dispatch's equality to 3a off the designed moves**: for every answer kind, the route equals the base's on the
   populations (Static: the walk; Global: the run-time lookup where the walk found nothing at the base; Inherited: the
   eval-code path). A Global answer that the base's walk resolved to a compile-time binding other than a host argument
   or a Script alias (e.g. a ShadowRealm compile, which the collateral lens found treats block functions as Script
   aliases, "in no gated set") must be listed.
3. **The fix**: sites (a), (b), (c) only; no `IsStrictMode` gate; `programAnnexBAliasNames` from the model equals the
   bridge's Script names on the 64 reach files [scan: the B.3.2.2 restatement gives 89 alias files, 64 with references];
   where they differ (the bridge admits, the model refuses) R-3b-13 applies (3.5).
4. **Host arguments**: `argsList` kept as a field and read by `IsHostArgumentName`, a deferred body's compile included;
   no gated step reaches a CommonJS wrapper (9.2), so the proposed development check runs the Modules tests. Closed for
   the Function constructor: its parameters are Static (3.1), and RB-1b's `dynfn-*` probes MATCH at high confidence.
5. **M3/M7**: the plan only where a `With` entry precedes the owner function's scope, consulting only those with
   objects (3.4 item 3; controls `3b-15` and the Script-level shape); the `[ThreadStatic]` hand-over across nested evals
   (a summary's words, [open]); a miss in `FunctionFactsOf` throws, and is reached at every plan: e-eval's
   `global-env-rec-with.js` (`testcase`), Issue921's `g` (steps b and c), any function nested in a with body that holds
   its own with and direct eval (steps a, c, e-eval); class code is strict and never reached.
6. **The answers** (7.3): `3b-14`'s 3a answer (`object`) and `3b-13`'s are inferences; RB-4 to RB-6 read them first.
7. **R-3b-12 and R-3b-13**: c3b3-09's fields 2 and 3 and `3b-17` at 3b are recorded, never decided.

## 14. Changes at RB-2c's review (2026-12-11) [S]

Three read-only lenses (model soundness, predictions, records and updates) reviewed the package; the fixer changed:
(1) `3b-04`'s 3a answer to `number` [code] (unmoved, a control) and added `3b-14` (the captured-with shape, d2-18's
inferred role) as the M3/M7 designed move; (2) the M3/M7 gate to a `With` entry inside the owner function, with control
`3b-15` and the Script-level case stated; (3) host argument names re-attributed to the CommonJS and ES module wrappers
(`argsList` kept as a field; `3b-09` and its probe renamed as Static-parameter controls; risk 4 closed for the Function
constructor; the Modules tests named); (4) an Inherited `undefined` keeps the base's fold (3.2); (5) R-3b-13 recorded
(an alias the bridge admits and the model refuses) with DIAG `3b-17`, the other remedy a session point; (6) `3b-16`,
eval code's `this` under `with`, and the single-probe callee form (3.4 item 2); (7) the allow draft's answer fields
made bare sums; (8) the complexity term O(r·a); (9) the callers listed (no caller's file changes: six files); (10)
`3b-02`'s coincidence with w15 disclosed, and Q-155-61's option 2 names its departure from 89a; (11) citations: the
b1c2s partial file's own line numbers throughout, transcript L940/L942/L962, the L114 summary labelled, quotes made
byte-exact; (12) e-step reasons (e-eval's plan at `global-env-rec-with.js`; eval code's `undefined`; HA re-read). No
e-step count changed (694, 2102, 5924).

**The RB-2 close-out (2026-12-11) [S]**, on RB-2c's independent verifier's problems: (13) the e-annexb files whose
eval code names `undefined` recounted over the pinned tar (`work/closeout/scan-undefined.js`, rows and summary beside
it): 32 files (64 rows) as an identifier, 96 (192 rows) with it anywhere in the eval string; the 72 was the
string-literal count (3.2, 9.5; response decision 8); the prediction (unmoved, the base's fold) is unchanged; (14)
line slips checked at `783e5759`: `TryGetStaticIdentifierVariable` L263-288, its body L265-287, `BridgeRequestFor`
L126-146, `scope.Top.ThisExpression` in `VisitCallExpression.cs` from L178; (15) `work/gen_snippets3b.py`'s header
citations (transcript L1493, report line 261, b1c2s partial L235; b1c2s partial L120-131, report lines 146-157); its
output is unchanged byte for byte. Edit script `work/closeout/edit-closeout.py`; pre-edit copies
`work/pre-closeout/`.
