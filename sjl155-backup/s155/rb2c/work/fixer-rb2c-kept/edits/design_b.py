import sys
sys.path.insert(0, "/tmp/claude-0/s/800530948112/scratchpad/fixer-rb2c/edits")
from lib import Doc
d = Doc("/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb2c/design-3b.md")

# ---- section 3.4 bracket
d.rep("""[S, re-derived from the surviving words: the message fix "at every direct eval whose callee's answer has a With entry,
and at each direct eval that eval code makes in turn, a flag is passed through the eval compile's code cache" (compaction
summary, transcript L114); M3 "eval code's Inherited arguments as Condition(HasInheritedArgumentsPlan,
ResolveInheritedArguments, re-entered VisitIdentifier under compilingInheritedArgumentsWithoutPlan) plus
ResolveInheritedArgumentsCallee / TakeInheritedArgumentsThis over a [ThreadStatic], against design 4.3's single
ResolveInheritedArguments(evalRunId, throwIfMissing)" (L944); M7 "BuildInheritedArgumentsPlan returning silently when
functionFactsByOffset lacks a function", ruled "now `FunctionFactsOf(s.Function)`"; the review "M7's plan only runs
under `HasWithEntry`" (run report l. 356).]""",
"""[S, re-derived from the surviving words: M3 "eval code's Inherited arguments as Condition(HasInheritedArgumentsPlan,
ResolveInheritedArguments, re-entered VisitIdentifier under compilingInheritedArgumentsWithoutPlan) plus
ResolveInheritedArgumentsCallee / TakeInheritedArgumentsThis over a [ThreadStatic], against design 4.3's single
ResolveInheritedArguments(evalRunId, throwIfMissing)" (transcript L942); M7 "BuildInheritedArgumentsPlan returning
silently when functionFactsByOffset lacks a function" (L944), ruled "now `FunctionFactsOf(s.Function)`" (run report
l. 257); the review "M7's plan only runs under `HasWithEntry`" (run report l. 356). The hand-over across evals rests on
a **summary**, not a record: the session's compaction summary of a lost message fix reads "at every direct eval whose
callee's answer has a With entry, and at each direct eval that eval code makes in turn, a / flag is passed through the
eval compile's code cache" (transcript L114; [SUMMARY session], its content [inference]); under 88a it is not applied
as a record, and the hand-over below is [open] for the review and the development checks (risk 5).]""")

# ---- 3.4 item 1
d.rep("""1. **A reference under `with`.** An answer whose innermost entry is `With` takes the base's with lookup
   (`ResolveWithObject`, L415-429 and the with tail) with the fallback its `FallbackKind` names; a Static answer (a
   binding declared inside the with body) takes the walk. This replaces the test `withBoundaries.Count != 0` by the
   answer for the route; `VisitWithStatement` and the run-time with lookup are unchanged [inference: equal to the base on
   every reference, since the base's walk inside a with boundary and the model's Static answer name the same binding].""",
"""1. **A reference under `with`.** As the dispatch (3.1) reads, an answer with **any** `With` entry in its `DynamicScopes`
   takes the base's walk unchanged (`TryGetStaticByWalk`), and so the base's with handling as it stands
   (`withBoundaries`, `ResolveWithObject`, L415-429, and the with tail, with **the walk's own fallback**, not the
   answer's `FallbackKind`); a Static answer (a binding declared inside the with body) takes the walk as well. The
   answer only selects the route; `VisitWithStatement` and the run-time with lookup are unchanged [inference: equal to
   the base on every reference, since the base's walk inside a with boundary and the model's Static answer name the same
   binding].""")

# ---- 3.4 item 2
d.rep("""   with `this` undefined: snippet `3b-02` `false:undefined` -> `true:fn` (toward; node and edition `true:fn`).""",
"""   with `this` undefined: snippet `3b-02` `false:undefined` -> `true:fn` (toward; node and edition `true:fn`).
   **The run-time form** [S, RB-2c review]: as the base's with-callee branch does (`VisitCallExpression.cs` L466-490
   [code]), the callee is probed once: `ResolveWithObject(key)`, then `GetWithObjectBindingValue` when a with object
   holds the name, else `ResolveIdentifierWithoutWithScopes(key)` (HasBinding's single-probe contract: a proxy with object
   sees one `has`). **Only the argument list's `this` changes** (the one `DirectEvalSupport.Execute`'s fallback
   `InvokeFunction` passes for a callee that is not %eval%); Execute's `@this` (`scope.Top.ThisExpression`,
   `VisitCallExpression.cs` L179-191; `compiled(new Arguments(@this ?? context))`, `DirectEvalSupport.cs` L229 [code]),
   which is a direct eval's `this`, never changes: control `3b-16` (`false:true:number` at node, the edition, the
   reference, 3a and 3b).""")

# ---- 3.4 item 3
d.rep("""3. **Eval code's Inherited `arguments`.** At such a call (2) in a sloppy function, the compiler builds an inherited
   `arguments` plan (`BuildInheritedArgumentsPlan(FunctionFactsOf(s.Function))`, **M7 RESTORE**: the per-function map's
   miss throws, as commit 2's map does) and passes a flag through the eval compile's code cache; eval code's `arguments`
   reference (Inherited) is compiled as `Condition(HasInheritedArgumentsPlan, ResolveInheritedArguments(...), <the base's
   route>)`, which consults the caller's with objects before the function's `arguments` binding, with
   `ResolveInheritedArgumentsCallee` / `TakeInheritedArgumentsThis` over a `[ThreadStatic]` (**M3 REVISE**: the
   candidate's form kept, against the lost design 4.3's single `ResolveInheritedArguments(evalRunId, throwIfMissing)`).
   Snippet `3b-04` (`with ({ arguments: 1 }) typeof eval('arguments')`): `object` -> `number` (toward); its control
   `3b-05` (an empty with object) `object`, unmoved.""",
"""3. **Eval code's Inherited `arguments`.** At such a call (2), the compiler builds an inherited `arguments` plan **only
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
   unmoved.""")
d.rep("""*Not taken:* (a) the lost 4.3 form (single helper): section 17's M3 ruling was REVISE, the candidate's form; (b) a plan at
every direct eval (M7's gate is the callee's `With` entry: without a with object, eval code's `arguments` keeps the
base's route); (c) counterparts of 79a's window-1 rows: see 7.2 and Q-155-61.""",
"""*Not taken:* (a) the lost 4.3 form (single helper): section 17's M3 ruling was REVISE, the candidate's form; (b) a plan at
every direct eval (M7's gate is a `With` entry inside the owner function: without one, eval code's `arguments` keeps the
base's route); (c) the gate "the callee's answer has a `With` entry" (it reads an outer with object first: `3b-15`);
(d) counterparts of 79a's window-1 rows: see 7.2 and Q-155-61.""")

# ---- section 3.5
d.rep("""**The cause** (the B-1c2s judge, b1c2s report lines 28-35, surviving words):""",
"""**The cause** (the B-1c2s judge, b1c2s partial L2-9, surviving words):""")
d.rep("""**The fix** (the judge's sketch, b1c2s report lines 81-121, quoted; carried):""",
"""**The fix** (the judge's sketch, b1c2s partial L55-95, quoted; carried, its first comment rewritten as below):""")
d.rep("""`GlobalAnswerHasStorage` replaces `IsHostArgumentName` at exactly three sites:""",
"""**The comment 3b writes** over `IsScriptAnnexBAliasName` [S, RB-2c review; the judge's "whose binding this compile's
VisitProgram made" is not true of a list taken from the model]: "Row RS3: whether `identifier` names an Annex B alias
the model gives a Script's block function (row AB1). VisitProgram makes each such alias's binding as the global
object's property (the bridge admits every alias the model gives); a name the bridge admits and the model refuses is
not in this list (R-3b-13). A Global answer for a listed name keeps that storage, as a host's argument name does. Eval
code (direct or indirect) makes no such binding."

`GlobalAnswerHasStorage` replaces `IsHostArgumentName` at exactly three sites:""")
d.rep("""throw"); **(b)** `TryResolveEvalShadow`'s outer-binding guard ("required together with (a)"); **(c)** the `undefined`
fold. Rules carried:""",
"""throw"); **(b)** `TryResolveEvalShadow`'s outer-binding guard ("This is required together with (a)"); **(c)** the
`undefined` fold. Rules carried:""")
d.rep("""section 6).

**What the fix does not touch**:""",
"""section 6).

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

**What the fix does not touch**:""")

# ---- section 4 table
d.rep("""| M3 | eval code's Inherited arguments plan (Condition, ResolveInheritedArguments, ThreadStatic helpers) | **REVISE** (kept) | 3.4 item 3 | `3b-04`, `3b-05`; no e-step file (WA = 0, 9.5) |""",
"""| M3 | eval code's Inherited arguments plan (Condition, ResolveInheritedArguments, ThreadStatic helpers) | **REVISE** (kept; gated on a `With` entry inside the owner function) | 3.4 item 3 | `3b-14` (designed move), `3b-15` (gate control), `3b-04`, `3b-05` (controls); plans built at e-eval's `global-env-rec-with.js` and Issue921's `g`, whose eval code names no `arguments` (WA = 0, 9.5) |""")
d.rep("""| M6 | host-argument exclusion in the undefined fold | **REVISE** (kept; widened to site (c)) | 3.2 | `3b-09`; probe `rs3-host-argument-names` |""",
"""| M6 | host-argument exclusion in the undefined fold | **REVISE** (kept; widened to site (c)) | 3.2 | no reach: no host argument is named `undefined` (3.1); `3b-09` and probe `rs1-function-ctor-params-static` are Static-parameter controls |""")
d.rep("""| M7 | BuildInheritedArgumentsPlan returning silently on a missing function | **RESTORE** (`FunctionFactsOf`, throws) | 3.4 item 3 | as M3 |""",
"""| M7 | BuildInheritedArgumentsPlan returning silently on a missing function | **RESTORE** (`FunctionFactsOf`, throws) | 3.4 item 3 | as M3; the throwing miss is reached at every plan (risk 5) |""")
d.rep("""| M8 | the Global/IsHostArgumentName guard in TryResolveEvalShadow's outer binding | **REVISE** (kept; widened to site (b)) | 3.3 | `c3b3-06`, `3b-11` |""",
"""| M8 | the Global/IsHostArgumentName guard in TryResolveEvalShadow's outer binding | **REVISE** (kept; widened to site (b)) | 3.3 | `c3b3-06`, `3b-11`; its host-argument half has no gated reach (9.2) |""")
d.rep("""**17.8's complexity reading** ("no term worse than n log n, R-3b-4 speed-ups not taken at the retake") is re-derived in
section 6.""",
"""**17.8's complexity reading** ("no term worse than n log n, R-3b-4 speed-ups not taken at the retake") is re-derived in
section 6, which finds an O(r·a) term.""")

# ---- section 5 table
d.rep("""| **R-3b-12** (open) | B-1c2s, as the fixer reworded it: the run-time lookup's `globalVars` entry for the alias holds the first function after a global-level direct eval; "per the engine source this requires the eval-captured cell to differ from the registered entry; whether the second cell comes from the compiler's construction/capture of the alias or from the engine is not established; not fixed" | discriminator `c3b3-09` (DIAG): field 1 a control; fields 2 and 3 unpredicted: `2:2:2` one cell, `2:2:1` a second registered cell [inference] | **recorded open**; no fix proposed; a fix found outside the compiler folder goes to the owner (83a); neither the fix nor any prediction depends on it |""",
"""| **R-3b-12** (open) | B-1c2s, as the CS2 lens worded it and the fixer applied it (b1c2s partial L229, L339): "the run-time lookup's globalVars entry for the alias holds the first function after a global-level direct eval. Per the engine source this requires the eval-captured cell to differ from the registered entry; whether the second cell comes from the compiler's construction/capture of the alias or from the engine is not established; not fixed" | discriminator `c3b3-09` (DIAG): field 1 a control; fields 2 and 3 unpredicted: `2:2:2` one cell, `2:2:1` a second registered cell [inference]. **Reach also**: a Script alias read under `with` after a global-level direct eval (`{function f(){return 1}} eval('{function f(){return 2}}'); with({}) f()`, node `2`) takes `ResolveIdentifier` at 3a and at 3b alike (the boundary walk declines a binding outside the boundary): unmoved, exposed as at 3a | **recorded open**; no fix proposed; a fix found outside the compiler folder goes to the owner (83a); neither the fix nor any prediction depends on it |
| **R-3b-13** (new, RB-2c review) [S] | a Script block function the bridge gives an alias and the model does not (3.5) | DIAG `3b-17`: `function:2` at node, the edition and 3a [inference]; at 3b unpredicted (the run-time lookup, `globalVars` first; a TypeError if it reads `undefined`); `delete` of such a name changes route | **recorded open**; no population reaches it; the alternative (3a's read for every name VisitProgram binds) is a session point (3.5) |
| Eval code's `undefined` (kept folded) [S] | RB-2c review shapes: a caller's parameter or a with property named `undefined` read by eval code | the base's fold kept for Inherited answers (3.2): `undefined` at the base, 3a and 3b; node and edition `number` | **recorded, off the edition as at the base**; not a move against 3a |""")
d.rep("""| 3a's residuals | `design-3a.md` section 4 (RS2 escape, program-scope walk, R-3a-1 to R-3a-4; E-1 to E-3) | unchanged by 3b [inference: 3b changes no holder, frame or walk] | carried (103a) |""",
"""| 3a's residuals | `design-3a.md` section 4 (R-3a-1 to R-3a-4; E-1 to E-3); rules line 428: "RS2 escape, X3-K both forms, program-scope walk, R-3 (e), X3-N" and X4 "stay residuals for 3b or later engine work" | unchanged by 3b [inference: 3b changes no holder, frame or walk] | carried (103a; rules line 428) |""")
d.save()
