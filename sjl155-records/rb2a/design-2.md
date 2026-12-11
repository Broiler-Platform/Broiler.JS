# SJL-15.5 B-1 redo, stage RB-2a: the design of commit 2, with its merge and R1 (a new text, written 2026-12-11)

## 0. What this text is [S]

- **Written on 2026-12-11** (stage RB-2a of the B-1 redo, paper only), under the owner's answers 87a to 90a, **after
  the lost B-1 runs were seen**. It is a **new dated text** that **re-derives** the design of SJL-15.5's commit 2 (the
  lost candidates `e44f57f7`, `358fec68`, `27d7db41`, committed at B-1r as `3a4ab10f`), its merge (`0c54e7f2`) and R1
  (`4aeeedae`) from the surviving records. **It is not the lost design, diff or message of any of them, and must never
  be presented as one**: no line of their code survives (`sjl-rest2/loss-inventory.md` 2.1, 2.2).
- **Inputs, tags and status** as `rb2a/design-1-1c.md` section 0 says; **revised by the RB-2a fixer on 2026-12-11**
  after the three review lenses (pre-fix copy `rb2a/work/pre-fix/design-2.md`), and **again by the RB-1/RB-2a
  reconciliation fixer on 2026-12-11** (pre-fix copy `rb2a/work/pre-fix2/design-2.md`): section 3.0 now describes both
  branch routes without choosing, and section 6 drafts two proposals, now asked as Q-155-52 and Q-155-54 in the
  questions writer's one set (`s155/questions-48/QUESTIONS.md`; pre-edit copy `rb2a/work/pre-q/design-2.md`). Commit 2 sits
  over the redo's commit 1a (or the last commit of 1 to 1c that the owner's answers to Q-155-49 and Q-155-50 leave
  made). **Updated by stage RB-1b on 2026-12-11** to the owner's answers 92a to 99a (pre-edit copy
  `rb2a/work/pre-rb1b/design-2.md`; quoted in `design-1-1c.md` section 1): commit 2 sits over commit 1a (92a, 93a);
  route (A) is taken (97a, section 3.0); commit 2's allow-file rows are section 4.1 (98a); step d reads the new B-1
  probes against their manifest (99a) and the snippets as rows (94a); K14's and the dynamic functions' probes are
  written (95a, section 6.1).

## 1. What binds commit 2

[MERGED Broiler.JS:docs/evidence/sjl-15-001/dispositions.md@18345e2b L23-26] (the deletion list's four rows commit 2 takes (correspondence.tsv field 5 of rows DE3, FF2, LB1, PN1, EE1 names them for commit 2))

~~~~~text
| `SyntaxValidation` | `Broiler.JavaScript.Compiler/SyntaxValidation.cs:11`, internal, whole: `ValidateProgram` (`:21`), the module checks (`:75`, `:124`), `ContainsDirectEvalVarConflict` (`:454`), `VarDeclaredNamesCollector` (`:235`), `ControlFlowValidator` (`:491`), `StrictModeValidator` (`:702`) with `PrivateNameUsage` (`:1299`), and the token re-scan `ContainsLegacyOctalLiteral`, which decision D41 already deletes at SJL-14's cut-over | The type, whole; no public disposition, since it is internal | The model's early errors (rows EE1, LB1, PN1, MR1, DE3) |
| `FastCompiler.EarlyErrors` | `Broiler.JavaScript.Compiler/FastCompiler.EarlyErrors.cs`: `ValidateFunctionEarlyErrors` (`:13`), `HasSimpleParameterList` (`:34`), `ParameterNamesContain` (`:49`), `CollectParameterNames` (`:62`), `CollectBindingNames` (`:69`), `ContainsLegacyOctalLiteral` (`:99`), `TryGetLegacyOctalToken` (`:128`) and `LegacyOctalLiteralDetector` (`:106`), all private | The partial file, whole; no public disposition | The model's per-function facts (strictness, simplicity: rows FF1, FF2) and early errors |
| The early-error checks in `Visit*` | `Expressions/FastCompiler.VisitCallExpression.cs:397` (a super call outside a derived constructor), `Expressions/FastCompiler.VisitMemberExpression.cs:25` (a super property outside a method), `Expressions/FastCompiler.VisitIdentifier.cs:344` (`arguments` in a field initialiser), `Statements/FastCompiler.Module.cs:147` (an export of no declared binding), as the stage table's `js_site` names them, and every other `throw new FastParseException` of a `Visit*` method for a row the stage table assigns `semantics` | The checks, line by line; the methods stay, since they lower | The model's early errors (rows EE1, MR1) |
| `DirectEvalSupport.Validate` and its checks | `Broiler.JavaScript.Compiler/DirectEvalSupport.cs`: `Validate` (`:706`), `ValidateDirectEvalEarlyErrors` (`:248`), `DirectEvalEarlyErrorValidator` (`:265`), `IsRestrictedDeclaration` (`:827`), `ContainsRestrictedDeclarator` (`:844`), the `ContainsRestrictedBinding` overloads (`:856`, `:869`, `:881`), `IsRestrictedName` (`:893`), all private, and the re-scan `ContainsStrictReservedWordUsage` (`:771`), which decision D41 already deletes at SJL-14's cut-over | The private members; the public type stays (below) | The library's parse of eval code with the inherited context, and the model's early errors over it (rows FF6, PN1, EE1, DE3) |
~~~~~

Rows: FF2, whose field 5 reads whole "2 (FastCompiler.EarlyErrors' HasSimpleParameterList and CollectParameterNames
deleted), 3 (FunctionFacts.HasSimpleParameterList, ParameterNames, HasParameterExpressions)" (`correspondence.tsv` at
`18345e2b` [code]): it places the helpers' deletion at 2 and the `FunctionFacts` reads at 3, which this design departs
from (section 2.3); and DE3, LB1, PN1, EE1, each "no outcome moves against 1" or "no further move" at 2 (field 5,
quoted in `facts-1-2.md` 3.1 and 7.1). The owner's answers on commit 2's moves:

[MERGED Broiler.JS:docs/evidence/sjl-15-001/decision-rule-revised-2026-12-05.md@18345e2b L46] (50a)

~~~~~text
50a (2026-12-05, after A-3 part 2's commits a7c25740 (1a) and 503df57a (1b), their gated steps a-e and commit 2's candidate e44f57f7 step a were seen; Q-155-21, duplicate parameters in sloppy async and generator functions): Asked: "SJL-15.5's commit 2 deletes Broiler.JS's own early-error checks. Its candidate moves two sloppy-mode inputs at K from refused to accepted: J000072 `async function f(a, a) {}` and J001979 `function* g(a, a) {}`. The base refused them through its duplicate-parameter check. The spec requires unique parameters for these functions only in strict code (ECMA-262 15.5.1, 15.8.1), so the library accepts them, and their strict variants stay refused. The hashed list allows no K move from refused to accepted except under K4, so the stage stopped. Two compiler tests assert a throw for exactly these cases. How should this be handled?" Chosen: "Admit + tests to strict (Recommended)" — "A dated text admits the two sloppy variants by row (refused to accepted, the deleted check). CompilerTests.Duplicate_Params_Rejected_In_Generators and ..._In_Async_Functions put their program under "use strict", with a dated comment, so they still check a rejection the spec requires." Not taken: "Admit + tests expect accept"; "Keep them regressions".
~~~~~

[MERGED Broiler.JS:docs/evidence/sjl-15-001/decision-rule-revised-2026-12-06.md@18345e2b L49] (53a)

~~~~~text
53a (2026-12-06, after A-3 part 3's commit 1c 38c38f8f, commit 2's candidate 358fec68 steps a-d (c2b/a-d) and commit 3's development checks dev4-dev6 were seen; Q-155-24, STOP-2): Asked: "SJL-15.5 (Q-155-24, commit 2): deleting Broiler.JS's duplicate-parameter check (the same cause as your 50a) moved three engine vectors from SyntaxError to the spec's expected value: ee0097 `function* g(a, a) {...}`, ee0111 `async function* g(a, a) {}` and ee0147 `async function f(a, a) {}`. The corpus already records all three as divergence D42, "a correction of Broiler.JS". The predeclared list never covered them, because A-0's vector list took only semantics-area divergences, not syntax-area ones. Should they be admitted?" Chosen: "Admit the three by row (Recommended)" — "A dated text with a third addendum admits ee0097, ee0111 and ee0147 by row: they move from SyntaxError to the expected value, because the duplicate-parameter check is deleted, as with 50a. It also names the list's gap (syntax-area vectors were out of scope). Nothing else widens. Commit 2 is rebuilt and its steps retaken." Not taken: "Admit + recheck syntax area"; "Keep them as regressions".
~~~~~

[MERGED Broiler.JS:docs/evidence/sjl-15-001/decision-rule-revised-2026-12-08.md@18345e2b L36-38] (59a)

~~~~~text
- 59a (Q-155-26, SJL-15.5; asked 2026-12-07 ~20:45Z, before any judged SJL-15.5 run, while W2-8b ran). Q: J000072 `async function f(a, a) {}` and J001979 `function* g(a, a) {}` (sloppy), admitted by answer 50a "beside SJL-15.5's predeclared list, not a class of this rule", move at K from refused to accepted; part C's hashed classifier has no class for a move to acceptance, so part C cannot read MET while they move. How should the judged reading treat them?
  Chosen: "Admit the two by row now (Recommended)" - before any judged run, a dated rule file admits at part C exactly these two K moves (J000072, J001979 sloppy; refused at the base, accepted after), by row, with the deleted check and ECMA-262 15.5.1, 15.8.1, as 50a admitted them to the list; it says it was written after SJL-15.5's scratch steps were seen. Strict variants stay refused; nothing else widens. A part A row of the same kind, if B-2's mandatory local test262 shows one, comes to the owner by row then, before B-5 and B-6.
  Not taken: "Admit by cause, at C and A"; "Read 50a as already admitting them"; "Leave them regressions".
~~~~~

What the lost candidate `27d7db41` held, as far as a surviving review records it: `MapFunctionFacts` keyed functions
by the node's offset and kept the first of two at one offset (review item 2-4); commit 2 replaced the static
`ParameterNamesContain` it deleted with an instance method of that name in `FastCompiler.ModelFacts.cs` reading
`FunctionFactsOf(function).ParameterNames`, leaving its caller in `FastCompiler.cs` unchanged (item 2-5)
(`Broiler.VM docs/evidence/sjl-15-001/w2/stages/w2-6-w2-7/session-in-lock-2026-12-07.txt` L393, quoted in
`facts-1-2.md` 7.1). And the part J note, of the retention:

[MERGED Broiler.JS:docs/evidence/sjl-15-001/README.md@18345e2b L1446-1449] ("a later commit keeps, the same way, a map of the per-function facts it reads from the model")

~~~~~text
- **The retention of the compiler's parse result** (an item the session left open at SJL-15.5's first commit, "decide
  before part J's lane measurement"; its reading (i) of 2026-12-04 reduced the retention of the whole parse result, in
  the commit after the first, to the map from a callee's offset to its encoded caller records, which the compiler reads
  from the model once; a later commit keeps, the same way, a map of the per-function facts it reads from the model):
~~~~~

Step c is governed by 90a alone (quoted in `design-1-1c.md` section 1); 72a's text is lost and is not applied (88a).

## 2. The change

### 2.1 Files (declared for the path guard)

| File | Change |
|---|---|
| `Broiler.JS/Broiler.JavaScript.Compiler/SyntaxValidation.cs` | **deleted whole** (the type is internal; dispositions row 5) |
| `Broiler.JS/Broiler.JavaScript.Compiler/FastCompiler.EarlyErrors.cs` | **deleted whole** (dispositions row 6) |
| `.../Compiler/FastCompiler.cs` | the `SyntaxValidation.ValidateProgram` call (L206-207 [code]) goes; `IsUseStrictDirectiveLiteral` moves in beside `HasUseStrictDirective` (L441 [code]; F-2); the per-function facts map is built beside the direct-eval map (section 2.3); the K14 readers at L685, L770, L792 read the map |
| `.../Compiler/Syntax/FastCompiler.ModelFacts.cs` | `MapFunctionFacts(SemanticModel)`; `FunctionFactsOf(AstFunctionExpression)`; instance `HasSimpleParameterList`, `ParameterNamesContain`, `ParameterNamesOf` reading `FunctionFacts` (section 2.3) |
| `.../Compiler/Declarations/FastCompiler.CreateFunction.cs` | the `ValidateFunctionEarlyErrors` call (L251 [code]) goes; L265 and L1020 read the map |
| `.../Compiler/Expressions/FastCompiler.VisitIdentifier.cs` | the `arguments`-in-a-field-initialiser throw (L343-344 [code]) goes; L494 reads the map |
| `.../Compiler/Expressions/FastCompiler.VisitMemberExpression.cs` | the super-property throw (L24-25 [code]) goes |
| `.../Compiler/Expressions/FastCompiler.VisitCallExpression.cs` | the super-call throw (L411-412 [code]) goes; the `CaptureDirectEvalLexicalBindings`/`ParameterBindings` constants stay (the run time reads them, section 2.4) |
| `.../Compiler/Statements/FastCompiler.Module.cs` | the "not defined in module" `FastParseException` (L146-147 [code]) becomes an internal-invariant guard, `if (binding == null) throw new InvalidOperationException($"The exported name '{name}' has no declared binding; the library refuses it at the parse (row EE0171).");`, so the next line's `binding.Variable` is never dereferenced on null. It cannot be reached: since commit 1 the model refuses an export of no declared binding at the parse (MR1, EE0171), before the lowering runs |
| `.../Compiler/Statements/FastCompiler.VisitBlock.cs` | L84 reads the map |
| `.../Compiler/DirectEvalSupport.cs` | `Validate`, `ValidateDirectEvalEarlyErrors`, `DirectEvalEarlyErrorValidator`, `IsRestrictedDeclaration`, `ContainsRestrictedDeclarator`, the `ContainsRestrictedBinding` overloads and `IsRestrictedName` go; a private `ParseEvalCode` keeps the parse (model on, commit 1's request) and the for-loop pass, whose program `Execute`, `ValidateIndirectEval`, `TryEvaluateInertProgram` and `TryGetNestedDirectEvalText` read as before; the public surface (`Execute`'s overloads, `ValidateIndirectEval`) stays |
| `Broiler.JS/Broiler.JavaScript.Compiler.Tests/CompilerTests.cs` | answer 50a's two tests revised (section 2.5) |

**Which `Visit*` throws go** [checked 2026-12-11]: dispositions row 7 takes the four named sites and "every other `throw
new FastParseException` of a `Visit*` method for a row the stage table assigns `semantics`". The stage table
(`Broiler.ECMAScript/docs/frontend/stages.tsv` at `18345e2b`) assigns `semantics` to 55 rows; the 31 whose Broiler.JS
stage is `Visit*` all name one of exactly those four sites (`VisitCallExpression.cs:397`, `VisitMemberExpression.cs:25`,
`VisitIdentifier.cs:344`, `Module.cs:147` at `6fda6ca4`, today's L411-412, L24-25, L343-344, L147 [code]). So no other
`Visit*` throw is on the list: the candidates `code-map-1-2.md` 3.6 (3) lists (`VisitMeta.cs:24-25`,
`VisitAssignmentExpression.cs:115`, `:337`, `VisitObjectLiteral.cs:151`, `:187`, `:336`, `VisitTemplateExpression.cs:31`,
`Module.cs:96`, `:206`, `:234`, `:246`, `:253`, `StrictModeExtensions.cs:14`, `VisitFor.cs:115`, `:227`,
`VisitSwitchStatement.cs:123`, `VisitVariableDeclaration.cs:200`) **stay**: each is a `syntax` row's site, a lowering
guard, or no row's, and the library refuses every `syntax` row at the parse with the model on or off. The two jump
fallbacks (`FastCompiler.cs:552`, `VisitBreakStatement.cs:17`) throw `JSEngine.NewSyntaxError`, not
`FastParseException`, and stay as unreachable lowering guards until commit 3 reads `TargetOf` (`code-map-1-2.md` 3.4).

### 2.2 The deletions

```diff
 // FastCompiler.cs, the constructor [sketch]
         jScript = ForLoopPreparation.Prepare(jScript, directEvalDepth);
-        // Module code is strict from its first token, directive or not (ES2024 11.2.2), and so is direct eval code whose
-        // caller is strict (PerformEval's strictCaller), which the request carried as forced strictness (window W2).
-        var forcedStrict = isDirectEvalCompilation && (context?.DirectEvalCodeIsStrict ?? false);
-        SyntaxValidation.ValidateProgram(jScript, parserOptions, inheritStrictMode: isModuleCompilation || forcedStrict,
-            directEvalPrivateNames: directEvalPrivateNames);
+        // Rows EE1, LB1, PN1, MR1, DE3 (commit 2): the compiler's own early-error checks are gone; the library reports
+        // them at the parse, with the model on, since commit 1.
+        var forcedStrict = isDirectEvalCompilation && (context?.DirectEvalCodeIsStrict ?? false);
```

```diff
 // DirectEvalSupport.cs, the validating parse [sketch]
-    private static AstProgram Validate(string text, int directEvalDepth, bool inheritStrictMode, bool disallowArgumentsDeclaration, string[] lexicalBindings, string[] parameterBindings, string[] privateNamesInScope, bool allowSuperProperty, bool allowSuperCall, bool rejectArguments = false, bool rejectNewTarget = false, ...)
+    // Rows DE3, FF6, PN1, EE1 (commit 2): eval code's parse with the context it inherits, the model on; the library's
+    // early errors over it are the checks, which this engine no longer makes (Validate and its checks are deleted).
+    private static AstProgram ParseEvalCode(string text, int directEvalDepth, bool inheritStrictMode, ... the request's members as commit 1 builds them ...)
     {
         ...
-            ValidateDirectEvalEarlyErrors(program, allowSuperProperty, allowSuperCall, rejectArguments, rejectNewTarget);
-            SyntaxValidation.ValidateProgram(program, options, inheritStrictMode, lexicalBindings, privateNamesInScope);
-            if (parameterBindings?.Length > 0
-                && SyntaxValidation.ContainsDirectEvalVarConflict(program.Statements, parameterBindings))
-            ...
-            while (statements.MoveNext(out var statement))
-            {
-                if (IsRestrictedDeclaration(statement, inheritStrictMode, disallowArgumentsDeclaration && inParameterInitializer))
-                    throw new FastParseException(statement.Start, "Invalid declaration in direct eval code");
-            }
             return program;
```

K13 ("the eval-time `DirectEvalSupport` checks `DISP:26` deletes, e.g. `IsRestrictedDeclaration` for `var arguments` in a
parameter-initialiser eval") is the predeclared list's "no row": a move it explains stops. With commit 1's caller records
the model reports such a `var` as EA0007, since `CallerScopesOf` lists every parameter and `arguments` for a call in a
sloppy function's parameters (`F/SemanticModel.cs` L686-692 [code]); PR-155-21 reads that move as EA0007's (C1, T).
No such move is predicted (section 4).

### 2.3 FF2: the per-function facts in place of the deleted helpers (F-1) [S]

Seven lowering sites read the helpers commit 2 deletes [code, `code-map-1-2.md` 3.7]: `FastCompiler.cs:685`, `:770`
(`HasSimpleParameterList`, K14's arrow `arguments`/`eval` block function and Annex B copy-out guard), `:792`
(`ParameterNamesContain`, K14's `arguments` copy-out), `CreateFunction.cs:265` (`CollectParameterNames`, the parameter
bindings), `:1020`, `VisitIdentifier.cs:494`, `VisitBlock.cs:84` (`HasSimpleParameterList`). **Design (as the lost
candidate did, review items 2-4 and 2-5):** one map, built once per compile from `SemanticModel.Functions`, from the
function node's offset to its `FunctionFacts`, kept with commit 1's direct-eval map (the part J note's "map of the
per-function facts"); the three helpers become instance members of the same names reading it:

```diff
 // Syntax/FastCompiler.ModelFacts.cs [sketch]
+    // Row FF2 (commit 2): the parameter facts of a function, read once from the model. ParameterNames is the BoundNames of
+    // the parameters in source order, a name bound twice listed twice, and not `arguments` unless a parameter is spelled
+    // so: what the deleted walk over the parameter list collected.
+    private bool HasSimpleParameterList(AstFunctionExpression function) => FunctionFactsOf(function).HasSimpleParameterList;
+    private bool ParameterNamesContain(AstFunctionExpression function, in StringSpan name) { ... FunctionFactsOf(function).ParameterNames ... ordinal compare ... }
+    private IReadOnlyList<string> ParameterNamesOf(AstFunctionExpression function) => FunctionFactsOf(function).ParameterNames;
+    // A function the map does not hold, or two functions at one offset, throws: one function must never read another's facts.
+    private FunctionFacts FunctionFactsOf(AstFunctionExpression function) => ...;
```

The callers change only in the argument (`rootFunction` for `rootFunction.Params`, and so on). **A collision throws**
(review item 2-4's proposal; 74a's rule for 3a's map) [S]; *not taken:* keeping the first.

**This departs from FF2's field 5**, which places the deletion at 2 and the `FunctionFacts` reads at 3: this design
reads `FunctionFacts.HasSimpleParameterList` and `ParameterNames` at 2, as the lost candidate did (Broiler.VM's merged
review item 2-5: an instance `ParameterNamesContain` "that reads `FunctionFactsOf(function).ParameterNames`"), because
deleting the helpers at 2 leaves the lowering nothing else to read [S]. It is a session point, not the owner's: no
recorded reading is changed (field 5 is a table of the correspondence, not a session reading of 2026-12-04b to
2026-12-08, and the line of 2026-12-08, SharedLibraries.md L5040, makes a *reading* changed after runs were seen the
owner's), and it follows the merged record of what the lost commit 2 did; `HasParameterExpressions` stays commit 3's.
*Not taken:* (b) (F-1 option (b)) keeping the static helpers in a lowering file until commit 3, which keeps field 5's
"3" but departs from its "deleted" at 2, and leaves at commit 2 a walk the deletion list names for deletion (dispositions
row 6); its cost is one more commit-3 change and a step-c time reading for a walk that should be gone. The same test
decides FF1 (decision 8(b) of the response): FF1's field 5 is "3 (FunctionFacts.IsStrict replaces HasUseStrictDirective)",
and `HasUseStrictDirective` is not deleted at 2 (only `IsUseStrictDirectiveLiteral` moves beside it, F-2), so nothing at
2 forces an `IsStrict` read, and it stays at 3.
**Risks for review:** (1) the offset the bridged `AstFunctionExpression` starts at must equal the model node's span start
for every kind (methods, accessors, class constructors, generator and async methods, object-literal methods, computed
keys, async arrows); the default constructor the compiler synthesises has no `AstFunctionExpression` and reads no facts
(`CreateClass.cs:711-739` [code]); (2) `ParameterNames` must equal the old walk for destructured, defaulted and rest
parameters (review item 2-5 asked for "a probe of a destructured and a rest parameter shadowing a body name", taken
here as new B-1 probes, section 4); (3) the build is one pass and each read O(1) (step c, F-8).

### 2.4 What commit 2 keeps

- `Execute`'s `lexicalBindings`, `parameterBindings`, `catchParameterNames` parameters and the `Capture*` helpers that
  fill them: the run time reads them (`PushDirectEval*`, `DirectEvalSupport.cs:178-214`; `TryGetNestedDirectEvalText`'s
  guards, L530-559 [code]); their removal is commit 3's or later (`code-map-1-2.md` 3.1).
- The module lowering's import-binding guard (`Module.cs:96`) and the other lowering throws above.
- 46a's two literals (`CreateClass.cs:104`, `:107`), untouched (50c).

### 2.5 Answer 50a's two tests

`Broiler.JS/Broiler.JavaScript.Compiler.Tests/CompilerTests.cs` (L2895-2906 [code]; LF line ends), as 50a's chosen text
and the 12-05 text name them:

[MERGED Broiler.JS:docs/evidence/sjl-15-001/decision-rule-revised-2026-12-05.md@18345e2b L136-143] (the revision as the dated text names it)

~~~~~text
   - **The two tests' revision, named.** At `783e5759`, `CompilerTests.Duplicate_Params_Rejected_In_Generators`
     (`Broiler.JS/Broiler.JavaScript.Compiler.Tests/CompilerTests.cs:2895-2899`) asserts that `function* g(a, a) {}`
     throws, and `CompilerTests.Duplicate_Params_Rejected_In_Async_Functions` (`:2902-2906`) that
     `async function f(a, a) {}` throws. They are revised **in commit 2**: each puts its program under `"use strict"`,
     with a dated comment quoting the old line, and nothing else in them changes; they still check a rejection the
     specification requires. The tests are not among the closure-sensitive suites part D reads
     (`inputs/closure-suites.txt`), so `decision-rule.md:136`'s listing of revised tests does not reach them; they are
     named here as answer 50a's chosen text says.
~~~~~

```diff
     [Fact]
     public void Duplicate_Params_Rejected_In_Generators()
     {
         using var ctx = new JSContext();
-        Assert.ThrowsAny<Exception>(() => ctx.Eval("function* g(a, a) {}"));
+        // Revised <date of the candidate> (SJL-15.5 commit 2, the owner's answer 50a). The line was
+        //     Assert.ThrowsAny<Exception>(() => ctx.Eval("function* g(a, a) {}"));
+        // whose program a sloppy generator may write (ECMA-262 15.5.1); under "use strict" the duplicate is an early error.
+        Assert.ThrowsAny<Exception>(() => ctx.Eval("\"use strict\"; function* g(a, a) {}"));
     }

     [Fact]
     public void Duplicate_Params_Rejected_In_Async_Functions()
     {
         using var ctx = new JSContext();
-        Assert.ThrowsAny<Exception>(() => ctx.Eval("async function f(a, a) {}"));
+        // Revised <date of the candidate> (SJL-15.5 commit 2, the owner's answer 50a). The line was
+        //     Assert.ThrowsAny<Exception>(() => ctx.Eval("async function f(a, a) {}"));
+        // whose program a sloppy async function may write (ECMA-262 15.8.1); under "use strict" the duplicate is an early error.
+        Assert.ThrowsAny<Exception>(() => ctx.Eval("\"use strict\"; async function f(a, a) {}"));
     }
```

The edition: both sloppy programs are accepted, both strict ones refused ("Duplicate parameter name not allowed in this
context") [oracle: `oracle1.js`]. The neighbouring tests stay as they are and keep passing: `(x, x) => x` (L2890) and
`({ m(a, a) {} })` (L2912) are refused in sloppy code too (UniqueFormalParameters of arrows and methods), and
`ScalarParameterTests.cs:112-113`'s sloppy `function (a, a)` is accepted at both commits.

### 2.6 The commit message (draft)

```text
SJL-15: delete the compiler's own early-error checks; the library reports them (SJL-15.5 commit 2)

Since commit 1 the compiler parses with the shared library and its semantic model, which
report every early error at the parse. The compiler's own checks are deleted, as the
deletion list names them: SyntaxValidation whole, FastCompiler.EarlyErrors whole, the
early-error throws of the Visit* methods for the semantics rows (a super call outside a
derived constructor, a super property outside a method, arguments in a field initialiser,
an export of no declared binding), and DirectEvalSupport.Validate with its checks, whose
parse of eval code stays (rows EE1, LB1, PN1, DE3; no outcome moves against commit 1 but the
duplicate-parameter check's, below).

The lowering's reads of a function's parameter list (whether it is simple, and its
parameter names) now read the semantic model's FunctionFacts through a map from each
function's offset, built once per compile; two functions at one offset, or a function the
map does not hold, throw (row FF2).

Deleting the duplicate-parameter check moves two sloppy parse-corpus inputs and three
engine vectors to the specification's answer, as the owner's answers 50a, 53a and 59a
admit: a sloppy generator's or async function's simple parameter list may bind a name
twice. CompilerTests.Duplicate_Params_Rejected_In_Generators and
..._In_Async_Functions put their programs under "use strict", with a dated comment
quoting the old line (50a).

<the two attribution trailers, exact, last: inserted only into the message file written at commit time ($TRAILERS_FILE), which the message check reads>
```

## 3. The merge and R1

### 3.0 The branch's base and the merge: route (A), by answer 97a

**Answered 2026-12-11 by 97a, "Base 783e5759, merge after 2"** (Q-155-54's first option): the redo's branch starts at
`783e5759`; `main` (docs only) is merged after commit 2, R1 on top; v13 first gains, reviewed and self-tested, a
merge procedure and the 2026-12-08 frozen file's absence before the merge (`WORK_BASE_RULE=ref-783e5759`,
`MERGE_RULE=after-commit-2` in v13's `config-v13.sh`, RB-1b). Route (B) is not taken. The two routes are kept below as
the reconciliation fixer described them.

**Revised by the RB-1/RB-2a reconciliation fixer on 2026-12-11.** This design's first text chose route (A) below as a
session point; RB-1's scripts v13 are written for route (B) (`s155/v13/spec-v13.md` section 5.8, a session point there,
and RB-1's reviewed `config-v13.sh`, `WORK_BASE=18345e2b...`; the v13 fixer has since made the base
`WORK_BASE_RULE=pending`, `s155/v13/scripts/config-v13.sh` L55-64). The two drafts disagree, so this section describes
both and **chooses neither**. Which route follows 87a ("commit 2 with merge and R1", section 1 of `design-1-1c.md`) is
itself a reading of 87a's words; the questions writer puts it to the owner as Q-155-54 (section 6.2). Facts common to both [checked 2026-12-11, read-only git at Broiler.JS]:
`18345e2b` is a merge whose parents are `783e5759` and `81567207`, so `783e5759` is an ancestor of `main`;
`git diff --quiet 783e5759 18345e2b -- . ':(exclude)docs'` is rc 0 (the two trees differ under `docs/` alone, 258
paths); the frozen file `docs/evidence/sjl-15-001/decision-rule-revised-2026-12-08.md` is absent at `783e5759` and is
blob `ba2023f7` at `18345e2b`.

**(A) Branch at `783e5759`; merge `main` after commit 2, as 87a's words read.** The branch starts at A-2's base, as
A-3's did (12-04b L3-9), and after commit 2 `main` (`18345e2b`, B-0's records, Broiler.JS#1157) is merged in, as the lost
branch's merge `0c54e7f2` did [inference from "Merge-base is `18345e2b`" at R2, `facts-1-2.md` section 8]. The merge
changes `docs/` alone, so its product tree equals commit 2's: the stage would check `git diff --quiet <commit 2> <merge>
-- . ':(exclude)docs'` and take no gated step for it. R1 sits over the merge.
- *For v13:* `WORK_BASE` becomes `783e5759` (equal to `REF_BASE`), so `run-step-v13.sh` L96's check ("the first
  candidate's parent is the work branch base") reads `783e5759`. The freeze re-read (`run-step-v13.sh` L60-73) allows
  the 12-08 file absent only at `REF_BASE` (`FROZEN_ABSENT_AT_REF`); every candidate before the merge (commits 1 to 1c
  and 2) lacks it too, so that allowance must reach those commits, or each of their gated steps stops at "frozen FAIL".
  The merge is a two-parent object: `commit-candidate-v13.sh` refuses a candidate with more than one parent (L109,
  "a merge is not made by this script; spec 5.8") and `mk-tree-v13.py` takes one parent, so the merge needs its own
  procedure (made, path-guarded as a docs-only change, message-checked, backed up), written, reviewed and self-tested
  with v13 before RB-5 reaches it. Each is a v13 change, RB-1's to make; none is made here.
- *For the reference comparison:* commit 1's parent tree **is** the reference's tree, so every comparison of commits 1
  to 2 against A-2's reference at `783e5759` differs by the redo's own changes alone, and the docs the steps read come
  from `PARTC_COMMIT` (`18345e2b`), not from the candidate's tree. Commits 1 to 2 carry none of B-0's records; they
  arrive with the merge. The branch has the recorded shape of the lost one (based at `783e5759`, `main` merged after
  commit 2); its object ids are new either way.

**(B) Branch at `18345e2b`; no merge** (not taken: 97a). The branch starts at `main`, which already contains `783e5759`; the merge 87a
names is read as already contained, and none is made while `main` stays at `18345e2b` (if `main` has moved when RB-5 reaches R1, v13 makes no
merge and the case goes to the owner as the conditional NEXT_Q (main moved), `s155/questions-48/QUESTIONS.md` section 6). R1 sits over commit 2.
- *For v13:* the scripts as written, with `WORK_BASE_RULE=main-18345e2b` (`WORK_BASE=18345e2b`), every commit single-parent through `commit-candidate-v13.sh`,
  the 12-08 file present at every candidate (its frozen blob checks), absent at the reference only, as
  `FROZEN_ABSENT_AT_REF` allows. No merge procedure is needed, and the merge message below is not used.
- *For the reference comparison:* commit 1's parent tree differs from the reference's under `docs/` (258 paths) and
  nowhere else, so every comparison of a candidate against A-2's reference spans the redo's changes plus B-0's docs.
  v13's steps read their lists from `PARTC_COMMIT`, and the product tree outside `docs/` is equal [checked]. None of
  the 258 paths is one a step reads from the candidate's own tree [checked 2026-12-11 by the reconciliation fixer,
  read-only git: `git diff --name-status 783e5759 18345e2b` gives 255 added and 3 modified paths, all under `docs/`;
  v13 reads from the candidate's tree `run_probes.sh`, `prelude.js`, `epilogue.js`, `closure-suites.txt` (a frozen
  blob) and the parse-corpus tool's folder, none among them, and takes the part-C tools, 41c's dated file and the
  lists from `PARTC_COMMIT`; outside `docs/`, `git grep sjl-15-001 18345e2b` finds the bundle named only in comments,
  a generator script's text and `conformance/vectors` notes], so the predictions of section 4 and of
  `design-1-1c.md` section 8, written for the product tree, hold under either route. The branch's shape differs from the lost one's (no merge object); 87a's "with merge" is then
  met by containment, which is the reading this route rests on.

The path guard reads each commit against its own parent under both routes, so no commit's declared list changes with
the route. The predictions (section 4) compare each commit with A-2's reference and with the commit before it, and
are the same under both routes in their product-tree content [inference, from the docs-only difference above].

The merge's message, **used under (A) only** (draft; written to `message-merge.txt` and passed to `git merge --no-ff
-F`, or to whatever procedure (A) adds, so no default "Merge branch ..." subject is used; the message check runs on it as
on every commit of the branch) [S]:

```text
SJL-15: merge main (B-0's records) into SJL-15.5's branch after commit 2

Brings in main's records-only merge (Broiler.JS#1157), made after the branch's start at
A-2's base, so that the records commit after it is made over those records. The merge
changes docs only; the product tree equals commit 2's.

<the two attribution trailers, exact, last: inserted only into the message file written at commit time ($TRAILERS_FILE), which the message check reads>
```

*Not taken:* a default merge message (fails the message check's subject), or no message check on the merge (every
commit the branch carries is checked alike).

**R1, the records commit** (docs only; over the merge, answer 97a), holds [S]: reading (p)'s `docs/public-api.md` row for commit 1's
`Execute` overload ("goes in A-3's records commit"; the precedent row is `docs/public-api.md:124`); the dated text of
2026-12-11 under 89a and the dated text and one-row list of 2026-12-11 under 93a (`rb2a/dated-2026-12-11-commit1-stepc/`), each byte-identical to the
text whose SHA-256 was logged before the reference run, under `docs/evidence/sjl-15-001/` (the text under 89a at
`docs/evidence/sjl-15-001/dated-2026-12-11-window1-lost.md` [S], the name its draft carries); and a README note naming the
redo, the loss and the records rebuilt (the reconstruction is cited by its backup commit, not copied). *Not taken:*
carrying the reconstruction into the bundle (it is a scratch record, kept on the backup branch). What the lost R1 held
is [LOST]. The backup push follows each of commit 2, the merge and R1 (86a).

R1's message (draft):

```text
SJL-15: SJL-15.5's records after commit 2: the public-api row, the dated texts of the redo

Records only. docs/public-api.md gains the row the session's reading (p) owes for
DirectEvalSupport.Execute's overload with the caller's records (SJL-15.5 commit 1).
Bundle sjl-15-001 files the dated text of 2026-12-11 under the owner's answer 89a (window
1's probe sets lost and not taken at B-1's step d; the rows admitted in them not read) and
the dated text and one-row list of 2026-12-11 under answer 93a (commit 1's step-c admission),
byte-identical to the texts logged before the redo's reference run, and its README names
the redo of B-1 after the container loss of 2026-12-10/11.

<the two attribution trailers, exact, last: inserted only into the message file written at commit time ($TRAILERS_FILE), which the message check reads>
```

## 4. Predictions against the reference, per step (population facts as `design-1-1c.md` section 8)

| Step | Prediction | Basis |
|---|---|---|
| a | **K**: exactly `J000072` (`async function f(a, a) {}`) and `J001979` (`function* g(a, a) {}`), variant sloppy, refused (`Duplicate parameter name not allowed in this context`) to **accepted**; their strict variants stay refused at P and K (`JSE1580`, `JSE1530`, `scope.parameter.duplicate`); **P**: no move against commit 1 (the library's parse does not change); no other K outcome moves against commit 1. Against the reference, commit 1's moves (section 8.1 of `design-1-1c.md`) plus these two. | 50a, 59a (admitted; companion list 2026-12-05 and the 12-08 file); field 5 ("no outcome moves against 1"); **[scan] `cscan.js` over every sloppy Script row of the parse corpus (53,893 rows; 4,578 that acorn refuses checked by a pattern, which covers `function*` and `async function` with the duplicate in the first two places only), widened by `wide-check.py` part 1 (python3 -I; every simple list of a generator, async or async-generator function, any position, over all 53,893 rows, acorn or not): a generator or async function with a simple list binding a name twice in sloppy code occurs in exactly these two inputs** (`rb2a/work/escan-out/wide-check.out`) |
| b | as commit 1, but part C reads the two K moves as admitted by row (59a); `parser-sha256` unchanged (both are accepted at P at both commits, and no node field moves); every closure-suite test passes | 59a; predeclared.md 3.4 |
| c | the two revised tests pass; no other test moves [scan: the test projects' other duplicate-parameter programs are arrows, methods or plain sloppy functions, refused or accepted alike at both commits]. **The timing test** `ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount` (bound 8.0x, top-level functions, 500 against 2,000): it passed at A-3 for `358fec68` and `27d7db41` (their steps went past c) and **failed both takings at B-1r (8.9x, then 9.5x)**, then passed a third taking after 72a's measurement [inference on A-3; VERBATIM transcript L1615 for B-1r]. Under 90a a fail-then-pass taking is host timing and the stage continues; **both failing stops to the owner**. The design keeps every per-function read O(1) through the one map (section 2.3). | 50a; 90a; `facts-1-2.md` section 10 |
| d | **Vectors**: `syntax/functions-and-classes/ee0097/0001`, `ee0111/0001`, `ee0147/0001` move `error: SyntaxError` (classified divergence D42) to their expected values (53a); their strict twins (`/0002`) stay refused [scan: the only vectors with a sloppy generator's or async function's duplicate simple parameters are these three]; every other vector equal to commit 1. **Bundle probes**: equal to commit 1 (each early error is refused at the parse since commit 1; field 5). **New B-1 probes** (`s155/b1probes/probes/`), among them review item 2-5's destructured, defaulted and rest parameters shadowing a body name (`ff2-*`), the duplicate-parameter shapes no redo commit moves (`dup-*`; the sloppy generator and async shapes, which only commit 2 moves, are left to step a's `J000072`/`J001979` and step d's vectors, since under 99a they would DIFF at commits 1 and 1a), and under answer 95a K14's shapes (`blockargs-*`) and the dynamic functions (`dynfn-*`), and since answer 100a the parameter-initialiser probe `de3-param-initialiser-var-arguments` at the edition's "SyntaxError" (K13's shape; section 2.2: no move; MATCH from the reference on, `design-1-1c.md` 8.1 step d) [S, RB-2c review]: each MATCH against its manifest (99a), equal to commit 1. **Snippets** (`s155/b1probes/snippets-1-2/`, 94a; 71 rows since RB-1b's fixer dropped `fk-closure-in-default`, FF4's shape, which commit 3 moves): equal to commit 1 and to the reference; hashed for RB-4 as one set with any snippets and probes RB-2b's and RB-2c's designs add (`design-1-1c.md` 8.1 step d). **Window 1**: not taken (89a). | 53a (admitted; companion list 2026-12-06); predeclared.md sections 5-6 |
| e-eval-neg | equal to the reference: 694 = 660/34 (0 failed, by arithmetic) | the lost B-1c2s verifier's recomputation, "These equal 3a and the reference (ref == c2 == c3a4 at all three steps)" (VERBATIM transcript L1698), a lost run's result seen before writing; [scan] duplicate parameters in sloppy generators or async functions: 0 files (acorn refused none of the 347); K13's shape (`var arguments` by an eval in a parameter initialiser): reached by the eval-code files whose eval text declares a `var` (262), none predicted to move |
| e-annexb-neg | equal: 2102 = 1999/99/4 (the 16 `global-*-eval-global-existing-block-fn-update.js` rows pass at commit 2, VERBATIM transcript L749) | as above; duplicate parameters 0 (acorn refused 12 files, 7 positive; checked by pattern, `wide-check.py` part 2: none has a duplicate simple parameter in any function) |
| e-class-neg | equal: 5924 = 5144/747/33 | as above; class code is strict, so the deleted check's only move cannot reach it |

The predictions are for the commit made over the redo's 1a; each compares against A-2's reference and against the
commit before it. A move outside them, or one of them at another answer, stops (Q-155-7, or a step-c stop under 90a).
Answer 98a (Q-155-55, "Admitted and predicted") makes the moves this section predicts against commit 1a the rows of
commit 2's allow file, written before its first gated step (section 4.1); commit 1a's own row is in `design-1-1c.md`
section 8.4. (The first text also named "the two revised tests at c": they pass at commit 1a and at commit 2, so they
do not move and take no row; RB-1b's correction.)

### 4.1 Commit 2's allow file under answer 98a

Form and writing as `design-1-1c.md` section 8.4: the session writes the file at RB-5 before commit 2's first gated
step, each previous answer copied from commit 1a's `rows.tsv`, and leaves out any row whose previous answer is not the
one predicted here. Each new answer is admitted against the reference by the hashed list (the addenda of 2026-12-05
and 2026-12-06).

| Step | Key | Previous (commit 1a) | Now (commit 2) | Design reference |
|---|---|---|---|---|
| a | `a\|K\|J000072\|sloppy` | refused, `Duplicate parameter name not allowed in this context` | accepted | section 4 step a; 50a; 59a |
| a | `a\|K\|J001979\|sloppy` | refused, the same message | accepted | section 4 step a; 50a; 59a |
| d | `d\|vec\|syntax/functions-and-classes/ee0097/0001` | classified divergence, `error: SyntaxError` | match, the expected value | section 4 step d; 53a |
| d | `d\|vec\|syntax/functions-and-classes/ee0111/0001` | as ee0097 | as ee0097 | section 4 step d; 53a |
| d | `d\|vec\|syntax/functions-and-classes/ee0147/0001` | as ee0097 | as ee0097 | section 4 step d; 53a |

Step b: part C's reading of the same two K moves (59a, admitted at part C by the 2026-12-08 file) is v13's step-b
comparison; if it gives a previous-commit row for them, that row's key and answers are copied into the file with the
same design reference [open: the key form is v13's]. Steps c and e: no row (section 4).

## 5. Admissions by row: what stands, and what must be filed before the run

| Admission | Answer(s) | Filed in | In the redo |
|---|---|---|---|
| `J000072`, `J001979` sloppy: K refused to accepted; strict stay refused | 50a; 59a at part C | 12-05 item 1 and companion list 2026-12-05 (`b5b5ea49`); 12-08 item 1 | **stands as filed**, predicted again (section 4); no re-filing |
| the two tests under "use strict" in commit 2 | 50a | 12-05 item 1 | stands; carried out (section 2.5) |
| `ee0097`, `ee0111`, `ee0147`: SyntaxError to the expected value | 53a | 12-06 item 1 and companion list 2026-12-06 (`8a46d0be`) | **stands as filed**, predicted again |
| a part A row of the same kind | 59a's last sentence | 12-08 item 3 | comes to the owner by row after B-2's local test262, as filed; e-steps' scan finds no such file in the three subsets |

**No new admission is needed for commit 2.** Commit 2's step-c history (72a, 73a) is not an admission and is not
re-filed (88a; 90a governs).

## 6. Owner-reserved points

Commit 2's step c is 90a's and its moves are admitted. Q-155-49 and Q-155-50 (`design-1-1c.md` section 9) decided which
commit commit 2 sits over (answers 92a and 93a: commit 1a). **Both points below are answered** (2026-12-11): 6.1 by
95a (its first option), 6.2 by 97a (its first option). Two points are drafted below as **session proposals**; the questions writer put them to
the owner as **Q-155-52** (6.1, together with v13's dynamic-function probe) and **Q-155-54** (6.2), `s155/questions-48/QUESTIONS.md`;
neither is asked or decided here.

### 6.1 New B-1 probes of K14's shapes at step d (moved here from the dated text under 89a)

**Why it is here.** The RB-2a fixer had written this plan into the dated text under 89a ("How it reads"), as "a point
the owner may overturn". RB-2a's verifier found that this made the dated text say more than 89a (problem 3), and that
the text named the matter the owner's with no drafted question. The plan is therefore taken out of the dated text,
which now says nothing of how K14's rows are checked otherwise, and is put here as a proposal.

**The proposal** [S; taken by the owner's answer 95a, and carried out at RB-1b: `s155/b1probes/`, probes `blockargs-*` and `dynfn-*`, with the window-1 check `s155/b1probes/work/window1-check.out`, no hit]: the session checks K14's family at step d by new B-1 probes of the same
shapes, written and hashed before any run under 89a's "new B-1 probes and snippets": a block function named
`arguments` in a non-arrow function, in an arrow with non-simple parameters, and its copy-out (the three readers
commit 2 changes, `FastCompiler.cs:685`, `:770`, `:792` [code]; section 2.3). Each is written from the merged words of
answers 32-34 and K14's entry in the predeclared list's section 7 ("**no row**; expected no move"), **not** from the
window-1 programs' names or texts (K14's window-1 probes are "q01, q02, q04; x02, x05-x08, y03, y04, y06; z01-z14",
predeclared list section 7; none of their names is used, and no surviving text of one is read for it). Each records
the edition's answer [oracle, node v22] and is expected not to move at any commit (K14's entry).

**Why it is the owner's to settle.** 89a keeps "new B-1 probes and snippets written and hashed before any run" and did
not take "Re-write the sets on paper". A probe of K14's shapes written from the merged words is a new probe by the
first reading, but checks the very family window 1's lost probes checked, so it may be read as near the option not
taken. A reading of an owner's answer after runs were seen is the owner's (SharedLibraries.md L5040).

**Options** (asked as Q-155-52, which adds dynamic-function probes to each; the first is the session's proposal):
1. *New K14-shaped probes, from the merged words* — as above; step d checks K14's family at every redo commit, the
   probes listed and hashed with the other new B-1 probes before the reference run.
2. *No K14-shaped probe at step d* — K14's family is then checked at step d only as far as the vectors and the bundle's
   probes reach it, and otherwise only where steps a, c and e happen to reach it [inference: no population count of
   K14's shapes in those steps is made here]; a K14 move would show only there.
3. *K14-shaped probes only after the owner sees them* — the session writes them, the owner reads the list before it is
   hashed, and the reference run waits for that reading.

Seen before drafting (for the question's "seen" line): the merged predeclared list (sections 6 and 7), answers 32-34
as merged, the dated text under 89a (`rb2a/dated-2026-12-11-window1-lost.md`), `SESSION-RESPONSE-rb2a-draft.md`
decision 9(e), and the code at Broiler.JS `18345e2b`. If option 2 is answered, decision 9(e) is dropped and section 4's
step d names no K14 probe.

### 6.2 The branch's base and the merge (section 3.0)

**The point** [answered by 97a: route (A)]: route (A), branch at `783e5759` and merge `main` after commit 2 (87a's words), or
route (B), branch at `18345e2b` with no merge (the merge read as contained). The RB-2a draft took (A), RB-1's v13 took
(B), each as a session point. Section 3.0 gives each route's consequences for v13 (`WORK_BASE`, the freeze re-read's
absent-at-reference allowance, `commit-candidate-v13.sh`'s single-parent rule and a merge procedure) and for the
reference comparison (a docs-equal or a docs-different parent tree). Reading "with merge" as met by containment would be a
reading of 87a's words, so the questions writer put the point to the owner as **Q-155-54**, with these two routes as
its options (the recommendation there is the questions writer's; this text makes none).

## 7. Risks the review should test

1. The function-offset key (section 2.3, risk 1): a development check of the redo's D1 kind, with snippets for each
   function kind, before the gated steps.
2. `ParseEvalCode` must still give `TryEvaluateInertProgram`, `TryGetNestedDirectEvalText` and
   `CollectProgramDeclaredBindings` the same program `Validate` gave (the for-loop pass included).
3. F-2: `IsUseStrictDirectiveLiteral`'s move must keep `HasUseStrictDirective`'s answers byte-for-byte (FF1 is commit
   3's; nothing reads `FunctionFacts.IsStrict` at 2).
4. Step c's time (section 4): no per-declaration scan; the two maps built in one pass each.
