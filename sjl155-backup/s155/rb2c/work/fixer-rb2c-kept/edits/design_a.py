import sys
sys.path.insert(0, "/tmp/claude-0/s/800530948112/scratchpad/fixer-rb2c/edits")
from lib import Doc
d = Doc("/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb2c/design-3b.md")

# ---- section 0
d.rep("""  (the c3b2 run, its reviews, the fixer's corrections A-G, the verifier); `SESSION-RESPONSE-c2s-draft.md` and
  `b1c2s-report.lines-27-500.partial.md` (the B-1c2s judge's finding and fix sketch with code, the writer's cause, fix,
  e-step predictions and step-c reading, the three lenses, the fixer, the verifier; never accepted at the loss);""",
"""  (the c3b2 run, its reviews, the fixer's corrections A-G, the verifier); `SESSION-RESPONSE-c2s-draft.md` and
  `b1c2s-report.lines-27-500.partial.md` (the B-1c2s judge's finding and fix sketch with code, the writer's cause, fix,
  e-step predictions and step-c reading, the three lenses, the fixer, the verifier; never accepted at the loss; cited
  as "b1c2s partial L<n>" by **the partial file's own line numbers**, report line = partial line + 26);""")
d.rep("""  drafted as questions in section 12 from **Q-155-61** (NEXT_Q after 103a). Nothing here is asked, admitted or decided.""",
"""  drafted as questions in section 12 from **Q-155-61** (NEXT_Q after 103a). Nothing here is asked, admitted or decided.
  **Revised** [S] on 2026-12-11 by RB-2c's review fixer after three read-only lenses (model soundness, predictions,
  records and updates); section 14 lists the changes; the pre-fix text is `rb2c/work/pre-fix-rb2c/design-3b.md`.""")

# ---- section 2 table
d.rep("""| **RS2** rest: the `With` entries | a reference whose answer has a `With` entry takes the with lookup by the answer, not by `withBoundaries`; a direct-eval call whose callee's answer has a `With` entry binds the with object as `this` when the object supplies the callee; eval code's Inherited `arguments` under such a call consults the with objects first | `DynamicScopes` (`ScopeKind.With`), `FunctionFactsOf` | `VisitIdentifier.cs` L263-285, L404-432; `VisitCallExpression.cs` L88-128, L446-470; `DirectEvalSupport.cs` | no move in field 5; three designed snippet moves (7.3) |""",
"""| **RS2** rest: the `With` entries | a reference whose answer has a `With` entry takes the base's walk and with lookup, selected by the answer; a direct-eval call whose callee's answer has a `With` entry binds the with object as the argument list's `this` when the object supplies the callee; eval code's Inherited `arguments` under such a call consults first the with objects that lie inside the function owning `arguments` | `DynamicScopes` (`ScopeKind.With`), `FunctionFactsOf` | `VisitIdentifier.cs` L263-285, L404-432; `VisitCallExpression.cs` L88-128, L446-490; `DirectEvalSupport.cs` | no move in field 5; designed snippet moves `3b-02`, `3b-14` (7.3) |""")
d.rep("""| **RS3** | a Global answer takes the run-time global lookup, **except** a host's argument name and a Script's Annex B alias, which keep their storage (the B-1c2s fix) | `Kind == Global`; `AnnexBAlias(Declaration)`, `Scope.Declarations`, `Declaration.IsBlockFunction` (the Script's alias names, 59b's walk) | `VisitIdentifier.cs` L312-325 (the `undefined` fold), L434-454 (the tail) | no move |""",
"""| **RS3** | a Global answer takes the run-time global lookup, **except** a host's argument name (a CommonJS or ES module wrapper's parameter, 3.1) and a Script's Annex B alias the model lists, which keep their storage (the B-1c2s fix) | `Kind == Global`; `AnnexBAlias(Declaration)`, `Scope.Declarations`, `Declaration.IsBlockFunction` (the Script's alias names, 59b's walk) | `VisitIdentifier.cs` L312-325 (the `undefined` fold), L434-454 (the tail) | no move in field 5; designed snippet move `3b-08` (the fold, 3.2) |""")

# ---- section 3.0
d.rep("""| `C/Expressions/FastCompiler.VisitIdentifier.cs` | `TryGetStaticIdentifierVariable` dispatching on `NameReferenceOf`; `TryGetStorageByKind`; `IsHostArgumentName`; `GlobalAnswerHasStorage`; the fold (3.2); `TryResolveEvalShadow`'s name test and outer-binding guard (3.3); the with route (3.4) |""",
"""| `C/Expressions/FastCompiler.VisitIdentifier.cs` | `TryGetStaticIdentifierVariable` dispatching on `NameReferenceOf`; `TryGetStorageByKind`; `IsHostArgumentName` (reads the kept `argsList`); `GlobalAnswerHasStorage`; the fold (3.2); `TryResolveEvalShadow`'s name test and outer-binding guard (3.3); the with route (3.4) |""")
d.rep("""| `C/FastCompiler.cs` | the constructor maps the references beside 3a's map, before the model is dropped |
| `C/FastCompiler.InternalUpdateExpression.cs`, `C/Expressions/FastCompiler.VisitUnaryExpression.cs`, `C/Expressions/FastCompiler.VisitAssignmentExpression.cs` | callers of `TryGetStaticIdentifierVariable` that pass the reference's `AstIdentifier` [open: the review lists each caller; the signature is unchanged where a caller already passes it] |

[open] The lost c3b2 changed 15 files [RECORDED: path guard "15 changed, 15 declared"; 931 added lines]; this list has
nine plus callers the review fixes before RB-7; the path guard reads the declared list as filed. No Frontend, Parser,
engine, runtime, builder, test or project file changes (74a; 83a: "a fix outside the compiler folder comes back to the
owner").""",
"""| `C/FastCompiler.cs` | the constructor maps the references beside 3a's map, before the model is dropped, and keeps `argsList` as a field for `IsHostArgumentName` (at `783e5759` it is a constructor parameter only, L162, L264-295 [code]; a deferred body's compile reuses the compiler, so the field must outlive the constructor) |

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
file changes (74a; 83a: "a fix outside the compiler folder comes back to the owner").""")

# ---- section 3.1
d.rep("""+// A miss, or a name that differs from the entry's, reads "no answer": the base's walk (3a's rule, H-1, H-3).""",
"""+// A miss, or a name that differs from the entry's, reads "no answer": the base's walk (H-1, H-3; unlike 3a, no throw).""")
d.rep("""Only `Identifier` references are mapped (binding identifiers are `TryResolveBinding`'s half, 3g).
""",
"""Only `Identifier` references are mapped (binding identifiers are `TryResolveBinding`'s half, 3g).

**3b departs from 3a's lookup rule** [S]: 3a's lookup throws on a name that differs from the entry's ("so does a lookup
whose name differs from the entry's (H-1: a for-loop temporary sits on a real token's offset with a name holding ':')",
`design-3a.md` 3.2's sketch); 3b keeps the duplicate-offset throw but reads a mismatch, like a miss, as "no answer",
because 3b looks up every reference the lowering meets, that for-loop temporary and the identifiers no model reference
holds among them (callers, 3.0), where a throw would refuse programs 3a runs. On "no answer"
every site keeps the base's behaviour: the walk, and for `undefined` the base's fold by binding presence (3.2).
""")
d.rep("""`TryGetStaticByWalk` is the base's body (L265-284) unchanged. **A Static answer whose walk finds nothing** keeps the
base's run-time lookup [S]; *not taken:* a throw there (a for-loop or class temporary has no model node, and a
throwing miss would refuse programs 3a runs, as 3a's 3.2 reasons for its own map). **A host's argument names**
(`argsList`, `FastCompiler.cs` L287-295 [code]) answer Global in the dynamic function's body piece ("`return a` in the
body of `new Function("a", "return a")` answers Global, although the real function's parameter binds `a`",
`F/SemanticModel.cs` L1270-1275 [code]); `IsHostArgumentName` (`argsList` contains the name) keeps their storage.""",
"""`TryGetStaticByWalk` is the base's body (L265-284) unchanged. **A Static answer whose walk finds nothing** keeps the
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
about L1338-1378) builds `({functionKind} ({params}\\n) {\\n{body}\\n})` and compiles it as a Script with no `argsList`,
so a dynamic function's parameters are real parameters of the compiled function expression and answer Static (the base's
walk, as before); `F/SemanticModel.cs` L1270-1275's note on the dynamic-function body piece concerns a goal this compiler
never requests (`FastCompiler.cs` `BridgeRequestFor`, L125-145, asks for the Eval, Module and Script goals only).
Snippet `3b-09` and probe `rs1-function-ctor-params-static` are therefore Static-parameter controls, not
`IsHostArgumentName`'s reach, which no gated step has (9.2).""")

# ---- section 3.2
d.rep("""The base folds `undefined` to the value wherever no static binding exists (L312-325 [code]). 3b folds where the model
answers **Global** and `GlobalAnswerHasStorage` is false; a Static, Dynamic or Inherited answer, a host's argument named
`undefined` (M6, kept) and a Script alias named `undefined` (site (c), "the value is the same either way") are not
folded and take their route. Consequence [inference, medium]: a sloppy function whose own direct eval declares
`var undefined` now reads that binding (snippet `3b-08`: `undefined` -> `number`, toward; edition and node `number`).
*Not taken:* the base's fold by binding presence (it answers the global value where the model answers Dynamic).""",
"""The base folds `undefined` to the value wherever no with boundary is open and the walk finds no binding (L312-325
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
turn every `undefined` in eval code (72 e-annexb files whose direct-eval text names it, one engine vector, every probe
naming it, 9.4, 9.5) into a run-time lookup. Kept, they stay at the base's answer: unmoved against 3a, and the two
shapes above stay off the edition as at the base (section 5). *Not taken:* (a) the base's fold by binding presence for
every answer (it answers the global value where the model answers Dynamic); (b) no fold for an Inherited answer (the
moves above, each a stop under 94a, none designed).""")

# ---- section 3.3
d.rep("""TryGetOwnVariable ... !IsEvalShadow return false", transcript L944) compared compiler scopes""",
"""TryGetOwnVariable ... !IsEvalShadow return false", transcript L940) compared compiler scopes""")
d.rep("""  fallback's run-time lookup, which finds the eval's frame binding through `TryResolveDirectEvalBinding`). The B-1c2s
  judge: "(b) is required together with (a). It restores 3a's forwarding to the alias, with `outerIsGlobal` true";""",
"""  fallback's run-time lookup, which finds the eval's frame binding through `TryResolveDirectEvalBinding`). The B-1c2s
  judge on site (b): "This is required together with (a). It restores 3a's forwarding to the alias, with
  `outerIsGlobal` true" (b1c2s partial L82);""")
d.save()
