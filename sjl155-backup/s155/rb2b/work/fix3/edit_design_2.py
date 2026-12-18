# edit_design_2.py (python3 -I), RB-2b fix round 3, 2026-12-11, paper only: design-3a.md sections 3.2 (a path), 3.3, 3.5
# and 3.7. Run once from rb2b/ after edit_design_1.py; each replacement asserts its anchor occurs exactly once.
p = "design-3a.md"
s = open(p, encoding="utf-8").read()


def rep(a, b, n=1):
    global s
    c = s.count(a)
    assert c == n, (a[:100], c)
    s = s.replace(a, b)


rep("before `argumentsGains`, `SemanticModelTests.cs` L2190-2197 [code])",
    "before `argumentsGains`, `Broiler.ECMAScript.Frontend.Tests/SemanticModelTests.cs` L2190-2197 at `783e5759` [code])")

# --- 3.3: TryResolveEvalShadow's comment and the check
rep("""+    // Row RS2 (commit 3a, answer 74a): the model's Dynamic/SloppyDirectEval answer selects the eval-shadow lowering. A
+    // reference gets a shadow chain only when the model answers Dynamic with SloppyDirectEval entries; the chain is built at exactly the
+    // boundaries those entries name (innermost first), found by the walk below, and a walk that crosses another
+    // boundary set throws: the model and the lowering must not disagree on where a direct eval's var may land.
""", """+    // Row RS2 (commit 3a, answer 74a): the model's Dynamic/SloppyDirectEval answer selects the eval-shadow lowering. A
+    // reference gets a shadow chain only when the model answers Dynamic with SloppyDirectEval entries; the chain is built
+    // at exactly the boundaries those entries name (innermost first), found by the walk below, and a walk that crosses
+    // another boundary set throws: the model and the lowering must not disagree on where a direct eval's var may land.
+    // Compared are the SloppyDirectEval entries only, less one of the function whose Parameters scope binds the name
+    // (that function's own body eval keeps the base's lowering: the walk returns false inside it, L50-61); BlockFunction
+    // entries are M4's cells (3.5), With entries the with lowering's.
""")
rep("""         ... // the with guard, the walk for `outer` and the chain as at the base (L33-130), crossedBoundaries checked
             // against facts.Entries (by FunctionOffset) before the chain is built
```""", """         ... // the with guard, the walk for `outer` and the chain as at the base (L33-130), crossedBoundaries checked
             // against facts' SloppyDirectEval entries as above (by FunctionOffset) before the chain is built
```

**An eval boundary inside a holder** (second review, P-2; `3a-51`: `var h = () => { var g = () => { eval(""); return
typeof arguments; }; var b = g(); { function arguments() {} } return b + "|" + g(); }`). g's `arguments` answers
[`Parameters`(g) SloppyDirectEval, `Parameters`(h) BlockFunction], a mix the pre-fix-2 rule refused and the corrected
one admits. The walk crosses g's boundary only (h has no eval of its own), meets h's cell in h's body scope (flagged
`IsEvalShadow`) and reuses it as the outer binding (L50-56 [code]), so g's shadow forwards to h's cell and that cell to
f's arguments object; the check compares g's boundary with the one SloppyDirectEval entry and passes. Answer
`object|function` (the edition's; node and commit 2 `undefined|function`): a toward move.""")

# --- 3.3: the arguments branch, rewritten
i0 = s.index("**The `arguments` branch routes an arrow's Dynamic reference** [S]")
i1 = s.index("The assignment paths (`VisitAssignmentExpression.cs` L195-197, L368-436, L708-712) route an arrow's `arguments` target")
new_b = """**The `arguments` branch routes a Dynamic answer by the model's entries** [S] (review of 2026-12-11: at `783e5759` the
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

"""
s = s[:i0] + new_b + s[i1:]

rep("""The assignment paths (`VisitAssignmentExpression.cs` L195-197, L368-436, L708-712) route an arrow's `arguments` target
the same way [open: the review lists each path's own `arguments` handling]. **At program scope** no compile-time
scope declares `arguments`, so the walk finds no outer binding, `TryResolveEvalShadow` returns false ("undeclared name:
nothing to forward to", L95-96 [code]) and the base's run-time lookup stays (L404-407): `3a-21` and the 12 test262
`eval-code/direct/arrow-fn-*` files (top-level arrows with a parameter eval) are compiled as at commit 2 [inference].
""", """The assignment paths (`VisitAssignmentExpression.cs` L195-197, L368-436, L708-712) route an `arguments` target the same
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
under `with` is resolved at run time (`ResolveIdentifier`, `E/JSContext.cs` L1598-1630 [code]), which consults the frame
bindings eval code made (`TryResolveDirectEvalBinding`, L1631-1634) before the overlay, so it finds that binding:
`3a-47` (`var x` under `with` in an arrow with its own eval; [`With`, `Parameters`(arrow) SloppyDirectEval]) answers the
edition's `1|0` at 3a, where commit 2's var reached the enclosing `x` (`1|1` [inference, medium]): a toward move.
`arguments` under `with` has a compile-time fallback (L415-429), which the route above replaces by 3a's binding: `3a-45`
(the arrow's own eval declares `arguments`; [`With`, `Parameters`(arrow) SloppyDirectEval]) answers `number|object` (the
edition and node; commit 2 `number|number`, the eval's var having reached f's eagerly materialised binding [inference,
medium]) and `3a-46` (a holder read under `with`; [`With`, `Parameters`(arrow) BlockFunction]) answers `function` (the
edition and node; commit 2 `object`, its static lookup refusing the hoisted var outside the with boundary, L263-283
[inference, medium]): two toward moves. A `With` entry **between** two 3a entries (a holder or an eval boundary inside a
`with` that is itself inside another holder or boundary) is not routed: the cell's or shadow's outer forwards past that
`with` object, which is RS2's `With` part (3b's): residual R-3a-4 [S] (section 4), no snippet, in no population
[simulation].

**Eval code's top level** [S] (second review, MS-5). An arrow at the top level of sloppy eval code (compiled with
`BridgeGoal.Eval`, `FastCompiler.cs` L132 [code]) has the eval program as its `RootScope`, and the model's fallback there
is Inherited (`F/DeclarationsWalk.cs` L1114 [code]). The route above stands before the base's direct-eval check
(L367-370), so a holder there reads its cell; the cell has no compile-time outer (the caller's binding is reached only by
the run-time lookup, 3.5 item 2), so before its block a read gives `undefined` and a write is dropped, where the edition
reaches the caller's binding: residual R-3a-3 [S], extended to eval code's top level. `3a-50` (`return eval("(() => {
var r = typeof arguments; { function arguments() {} } return r + '|' + typeof arguments; })()")` in a function) answers
`undefined|function` at 3a, at commit 2 (`TryGetBlockScopedArguments`, L355, finds the arrow's hoisted var before the
direct-eval check, because the arrow's scope is not its `RootScope` there [inference, medium]) and in node; the edition
gives `object|function`: unmoved.
""")

# --- 3.5 item 1: registration after the parameter initialisers, P5
rep("""   instead of `object|function`). It is registered on the holder's frame with the eval shadows (`CreateFunction.cs`
   L418-424), so eval code finds it through `TryResolveDirectEvalBinding`, which looks through it while uninitialised
   (`E/JSContext.cs` L723-729 [code]).""", """   instead of `object|function`). It is registered on the holder's frame **after the parameter initialisers have run**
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
   R-3a-4 [S] (section 4; no snippet, in no population [simulation]).""")
rep("""own eval shadow of `arguments` instead of making a second; the frame registration names it once (`CallFrames`'
   registration keys by name, so a second registration would win, L436-437 [code]).""",
    """own eval shadow of `arguments` instead of making a second; the frame registration names it once, after the parameter
   initialisers (`CallFrames`' registration keys by name, so a second registration would win, L436-437 [code]).""")

# --- 3.5 item 2: the outer binding from the model's entries
i0 = s.index("2. **Its outer binding** is what commit 2's lowering gives an `arguments` read at the holder's position with the holder")
i1 = s.index("   **At program scope** commit 2's route is the run-time lookup (`VisitIdentifier.cs` L404-407) and no compile-time")
new_2 = """2. **Its outer binding** is the binding the model's next entry outward names [S; fix round 3, second review MS-2].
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
"""
s = s[:i0] + new_2 + s[i1:]
rep("""   **At program scope** commit 2's route is the run-time lookup (`VisitIdentifier.cs` L404-407) and no compile-time
   binding exists, so the cell has no outer:""", """   **At program scope and at eval code's top level** (fix round 3) commit 2's route is the run-time lookup
   (`VisitIdentifier.cs` L404-407; L367-370 in eval code) and no compile-time binding exists, so the cell has no outer:""")
rep("""   declaration is not read before the block. **Residual R-3a-3 [S] of this design**, a known difference recorded
   without a snippet (section 4) [S];""", """   declaration is not read before the block; in eval code's top level a read before the block gives `undefined` where
   the edition reaches the caller's binding (`3a-50`, unmoved, 3.3). **Residual R-3a-3 [S] of this design**, a known
   difference (section 4) [S];""")

# --- 3.5 item 3: the special case goes for holders only
rep("""   `VisitBlock` makes no hoisted var `arguments` for the holder (step 1's cell replaces it). The base's non-simple arrow
   special case (`FastCompiler.cs` L684-690, L769-774) stays for the name `eval` (K1, AB1's rest) and goes for
   `arguments`.""", """   `VisitBlock` makes no hoisted var `arguments` for the holder (step 1's cell replaces it). The base's non-simple arrow
   special case (`FastCompiler.cs` L684-690, L769-774) stays for the name `eval` (K1, AB1's rest) and for a non-holder's
   `arguments` (an arrow whose own `var arguments` is the alias, kind `Var`: as at commit 2), and goes for a holder's
   `arguments`.""")

# --- 3.5 item 4: every non-holder alias kind
rep("""4. **53b's alias test.** In a non-holder (a sloppy non-arrow function with a simple list), the copy-out of a block
   function `arguments` reads `AnnexBAlias(declaration)`: an alias of kind `BindingKind.Arguments` (or identity with
   `EnvironmentOf(fn).Arguments`) is the materialised arguments binding, which the copy-out overwrites as at the base
   (10.2.11; `Issue971Tests` at `783e5759` assert it); no alias (a parameter named `arguments`) skips, as the base's
   `ParameterNamesContain` did.""", """4. **53b's alias test.** In a non-holder, the copy-out of a block function `arguments` reads
   `AnnexBAlias(declaration)`: an alias of kind `BindingKind.Arguments` (or identity with `EnvironmentOf(fn).Arguments`)
   is the materialised arguments binding, which the copy-out overwrites as at the base (10.2.11; `Issue971Tests` at
   `783e5759` assert it); an alias of kind `Var` or `Function` (an existing declaration of the name; fix round 3,
   `3a-39` to `3a-41`) keeps the base's copy-out, whose outer-binding search finds that declaration
   (`GetAnnexBOuterBinding`, `FastCompiler.cs` L868-896 [code]); no alias (a parameter named `arguments`) skips, as the
   base's `ParameterNamesContain` did.""")

# --- 3.5 item 5: placement
rep("""   The route stands in the `arguments` branch before the base's static and materialised routes, with M2's
   SloppyDirectEval route (3.3); [open: the review checks whether `TryGetBlockScopedArguments` (L355), which runs
   first at the base, meets the body-scope cell; if it does it answers the same binding].""",
    """   The route stands in the `arguments` branch before `TryGetBlockScopedArguments` (L355) and the base's static and
   materialised routes, with M2's SloppyDirectEval route (3.3) [S; fix round 3: `TryGetBlockScopedArguments` walks up to
   the function root past an arrow's scopes, so in the base's order it would meet an enclosing holder's body-scope cell
   before a nested boundary's own shadow (`3a-51`'s `g`), and at eval code's top level it runs before the direct-eval
   check (`3a-50`); a lexical `arguments` in an inner block makes the model's answer Static, which never takes the
   route]. Under `with` the cell is the with lookup's fallback (3.3; `3a-46`).""")

# --- 3.7
rep("""The `with` lowering (`VisitWithStatement.cs`, its fallback overlay and the run-time lookup);""",
    """The `with` lowering (`VisitWithStatement.cs`, its fallback overlay and the run-time lookup; only the compile-time
fallback of an `arguments` read under `with` becomes 3a's binding where the model gives 3a entries, 3.3);""")
rep("""declaration") except the non-simple arrow's for the name `arguments`, which 3a moves (3.5 item 3); the engine (77a).""",
    """declaration") except a holder's non-simple arrow form for the name `arguments`, which 3a moves (3.5 item 3); the
binding function's own SloppyDirectEval entries (3.3); the engine (77a).""")
open(p, "w", encoding="utf-8").write(s)
print("ok")
