# edit_design_1.py (python3 -I), RB-2b fix round 3, 2026-12-11, paper only: design-3a.md sections 0, 2, 3.1 and 3.2.
# Run once from rb2b/ on the pre-fix-3 text; each replacement asserts its anchor occurs exactly once.
p = "design-3a.md"
s = open(p, encoding="utf-8").read()


def rep(a, b, n=1):
    global s
    c = s.count(a)
    assert c == n, (a[:100], c)
    s = s.replace(a, b)


# --- section 0
rep("""  (`a9755937...`; all pre-round-2 files in `rb2b/work/pre-fix-2/`, `PRE-FIX.sha256`).
""", """  (`a9755937...`; all pre-round-2 files in `rb2b/work/pre-fix-2/`, `PRE-FIX.sha256`). **Fix round 3** (2026-12-11, after
  the second review's two read-only lenses, model soundness and predictions): `CreatesArguments`' clause 2 restated as the
  model's own test (3.2); the `arguments` branch and the holder cell's outer binding follow the model's entries, under
  `with` too (3.3, 3.5); the function whose `Parameters` scope binds a name keeps the base's lowering for its own
  entries (3.3); eval code's top level joins R-3a-3 and the chain's limits are R-3a-4 (section 4); 13 snippets added
  (`3a-39` to `3a-51`); section 12.3 lists each finding. The text before round 3 is `rb2b/work/pre-fix-3/design-3a.md`
  (`fe47fb20...`; all pre-round-3 files in `rb2b/work/pre-fix-3/`, `PRE-FIX.sha256`).
""")
rep("""not the library: it shows what the cited code gives on a shape,
  deciding nothing.""", """not the library: it shows what the cited code gives on a shape,
  deciding nothing; at fix round 3, `rb2b/work/fix3/trace3.js`, the same restatement that also reports the alias kinds,
  the entry mixes and the holder facts 3.2, 3.3 and 3.5 now rest on (`run-traces3.sh`, outputs beside it).""")
# --- section 2, AB1 row
rep("| `AnnexBAlias(Declaration)`, `ScopeOf`, `ParentOf`, `Scope.Kind` |",
    "| `AnnexBAlias(Declaration)` (its `Kind`), `ScopeOf`, `ParentOf`, `Scope.Kind`, `FactsOf(node).Kind` |")
# --- 3.1
rep("the holder's created binding made after the parameters, in the body scope, and registered with the eval shadows (L418-424); the frame-held tail call (L469-480, 3.6) |",
    "the holder's created binding made after the parameters, in the body scope, and registered on the frame after the parameter initialisers have run (3.5 item 1; the eval shadows' own registration, L418-424, precedes them); the frame-held tail call (L469-480, 3.6) |")
rep("| `C/Expressions/FastCompiler.VisitIdentifier.cs` | `TryResolveEvalShadow` gated by the reference's answer (L22-131); the `arguments` branch routes an arrow's Dynamic answer, BlockFunction through the holder's binding and SloppyDirectEval through the eval shadow, before the base's routes (L336-432; 3.3) |",
    "| `C/Expressions/FastCompiler.VisitIdentifier.cs` | `TryResolveEvalShadow` gated by the reference's answer (L22-131); the `arguments` branch routes a Dynamic answer by its first entry 3a lowers, BlockFunction through the holder's binding and an arrow's SloppyDirectEval through the eval shadow at that boundary, before `TryGetBlockScopedArguments` and the base's routes, and under `with` as the with lookup's fallback (L336-432; 3.3) |")
# --- 3.2 not-taken (a)
rep("""`DirectEvalInParameters`): it assumed some functions have no separate `Parameters` scope, which L2077 contradicts, and
  gave BlockFunction for every sloppy simple function's or arrow's body-eval entry, so the walk would have thrown on""",
    """`DirectEvalInParameters`): it assumed some functions have no separate `Parameters` scope, which L2077 contradicts, and
  gave BlockFunction for the body-eval entry of every sloppy function or arrow without parameter expressions (a simple
  list, or a non-simple one without expressions such as `(...r)` or `({a})`, L2059-2060), so the walk would have thrown on""")
# --- 3.2 holder facts bullet
i0 = s.index("- **Holder facts** [S]: commit 2's per-function map")
i1 = s.index("- **The derivation traced** [simulation:")
new_h = """- **Holder facts** [S]: commit 2's per-function map (`FunctionFactsOf`, keyed by the function node's offset, a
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
  { Kind: BindingKind.BlockFunctionAlias }` before `argumentsGains`, `SemanticModelTests.cs` L2190-2197 [code]). Every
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
"""
s = s[:i0] + new_h + s[i1:]
# --- 3.2 fix round 3's trace
rep("""  pre-fix-2 text predicted these answers, but its own rule would have refused 26 of the 38 snippets, V015 and `ff5/0004` before any lowering ran).
""", """  pre-fix-2 text predicted these answers, but its own rule would have refused 26 of the 38 snippets, V015 and `ff5/0004` before any lowering ran).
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
""")
open(p, "w", encoding="utf-8").write(s)
print("ok")
