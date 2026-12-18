E = [
# not-touched list
("""Not touched (F-9, F-10 of the code map): `FastCompiler.CreateClass.cs` (46a's literals stay at L104 and L107, one file,
50c), `SharedSyntaxBridge.CheckDynamicFunction` (48c), `ParseSharedTree` and module analysis (PR-155-10), `TokenChain`
(PR-155-6), the portable compiler,""",
"""Not touched (F-9, F-10 of the code map): `FastCompiler.CreateClass.cs` (46a's literals stay at L104 and L107, one file,
50c), `SharedSyntaxBridge.CheckDynamicFunction` (48c), `ParseSharedTree` and module analysis (PR-155-10), `TokenChain`
(PR-155-6), `FreeNameScan` and its facade (see below), the portable compiler,"""),
# after home paragraph: facade paragraph + outside-folder table
("""bridge's other callers, since the parser cannot reference the compiler; (b) leaving the pieces in `Bridge/`, PR-155-5's
own not-taken option.
""",
"""bridge's other callers, since the parser cannot reference the compiler; (b) leaving the pieces in `Bridge/`, PR-155-5's
own not-taken option. This home has no record basis (no surviving record says where the lost commit 1 put the pieces;
`code-map-1-2.md` section 4), so it is put to the owner with the other paths below (Q-155-51's question text).

**PR-155-6's facade half at commit 1** (correcting this design's first draft, which kept the facade model-off and so
left P nothing to move): the facade's two whole-text parses, `ParseProgram` and `ParseModule`, set the bridge request's
new per-request flag, so P parses with the model on from commit 1, as 48a records of the lost commit 1 and as EE1's and
LB1's field 5 give commit 1 ("at P and K"; "P refuses what only the compiler refused"). [S] **`FirstStatementFrom`**
(the facade's parse of a text's suffix for its first statement, L201-215 [code]) stays model-off: the model's
whole-program errors read over a suffix (an export of a name declared before it, a jump or private name whose target
lies outside it) would refuse correct programs; *not taken:* the flag on there too. [S] **`FreeNameScan`'s facade**
requests the model at commit 10, where FC1's field 5 puts it ("10 (FreeNameScan an obsolete facade over the model,
PR-155-8)"); *not taken:* its flag at commit 1, which would move a public surface no commit-1 row names.

**Paths outside the compiler folder, with their record basis.** The re-plan (section 7) makes a fix outside the
compiler folder the owner's; each path commit 1 changes outside `Broiler.JavaScript.Compiler/` is listed with what the
surviving records say of it, and the ones with no record are put to the owner in Q-155-51's question text:

| Path | Change | Record basis |
|---|---|---|
| `Parser/Bridge/BridgeRequest.cs`, `Parser/FastParser.cs` | the per-request model flag; P's two parses set it | **record**: PR-155-6; 48a (P moved at the lost commit 1); EE1/LB1 field 5 |
| `Parser/Bridge/SharedSyntaxBridge.cs`, `BridgeMessages.cs`, `BridgeRegularExpressions.cs` | the pieces move out of `Bridge/`, the bridge forwarding | **record**: PR-155-5 ("Out of `Broiler.JavaScript.Parser/Bridge/`") |
| `Parser/SharedSyntax/*` (new) | the pieces' home | **none** (the home is [S], above; `code-map-1-2.md` D-1 recommended the compiler folder) |
| `Engine/JSContext.cs` | `CompileDirectEvalCodeAt` carries the records and flags; the new internal `EvaluateIndirectEvalCode` | **inference only**: reading (o)'s four crefs at `JSContext.cs:2290`, `:2785`, `:2786`, `:2789` show the lost 1b changed this file; no record shows commit 1 did, and these two members are new engine surface |
| `Globals/JSGlobal.cs` | the indirect eval calls `EvaluateIndirectEvalCode` | **none**: reading (h) names `JSGlobal.cs:144-147` as V046's path, not as a changed file |

*The compiler-folder route, weighed and not taken* [S]: the compile-only extent could be held by the compiler alone,
for a direct eval by a holder `DirectEvalSupport.Execute` sets around its own `CoreScript.Compile` and `FastCompiler`
reads; but an indirect eval's compile runs inside the engine's `context.Eval`, which also runs the code, so the compiler
alone can hold its list either through evaluation (1a's lost extent, which reading (n) narrowed) or as a one-shot
consumed by the first compile (decision 5(b) of the response: a code-cache hit would leak it into the run). Reading (n)'s
object therefore needs one engine seam; this design makes it `EvaluateIndirectEvalCode`.
"""),
# 3.2 P sentence
("""Both compiler parse sites move onto `ParseProgram` with the model on: the compile (`FastCompiler.cs:198` [code]) and
eval code's validating parse (`DirectEvalSupport.cs:715` [code]).""",
"""Both compiler parse sites move onto `ParseProgram` with the model on: the compile (`FastCompiler.cs:198` [code]) and
eval code's validating parse (`DirectEvalSupport.cs:715` [code]); and the facade's P parses request the model through
the bridge's new flag (section 3.1)."""),
# 3.3 FF6 row
("""| `InFunction`, `InMethod`, `InDerivedConstructor`, `InClassFieldInitializer` | the innermost non-arrow function holding the call, found by one offset-ordered sweep over `SemanticModel.Functions` (a field initialiser has no scope, F-6), and its `FactsOf(node).Kind`:""",
"""| `InFunction`, `InMethod`, `InDerivedConstructor`, `InClassFieldInitializer` | the innermost non-arrow function holding the call, found by one offset-ordered sweep over `SemanticModel.Functions` (a field initialiser has no scope, F-6). **"Holding" is containment in the function's own code, not in its node's span**: a method's `FunctionNode` span begins at its element, key included (`Parser.Functions.cs` L900-934, `ParseMethod` L127 [code]), and a field initialiser's `FunctionFacts.Node` is the `FieldDefinition`, whose span covers key and value (`DeclarationTables.cs` L384-388; `SyntaxTree.Functions.cs:197` [code]); so the sweep uses, for a function, the span from its first parameter (or its body where it has none) to its end, and for a field initialiser the span of `FieldDefinition.Value` alone. An eval in a computed key is thereby in the surrounding context, as ClassDefinitionEvaluation evaluates the key (correcting the first draft, which used the node's span). Then its `FactsOf(node).Kind`:"""),
# 3.3 PN1 row
("""| `VisiblePrivateNames` | from `ScopeOf(call)` outward by `ParentOf`, each `ClassBody` scope's `PrivateEnvironmentOf(node).Names`; in eval code the request's own names appended; **an empty list where no class holds the call** | PN1 |""",
"""| `VisiblePrivateNames` | from `ScopeOf(call)` outward by `ParentOf`, each `ClassBody` scope's `PrivateEnvironmentOf(node).Names`, **skipping a class's own environment where the call lies inside that `ClassNode.Heritage`'s span** (the `ClassBody` scope holds the heritage, `DeclarationTables.cs` L106-112, but "A class's heritage is resolved in the environment around the class", `SemanticModel.cs` L445 [code], as ClassDefinitionEvaluation evaluates ClassHeritage with outerPrivateEnvironment); in eval code the request's own names appended; **an empty list where no class holds the call** | PN1 |"""),
# key rule
("""The map is keyed by the offset of the call's `eval` IdentifierReference (`AstIdentifier.Start.Span.Offset` on the
compiler's side, the model callee's `Span.Offset` on the library's; one `SourceText` base offset for both, as
`SharedSyntaxBridge.Request` builds it, L167 [code]). **A second entry at one offset throws** (as 74a requires of 3a's
offset map; review item 2-4 at the A-5 review proposed it for commit 2's map) [S]. *Not taken:* keeping the first.""",
"""The map is keyed by the offset of the call's `eval` IdentifierReference: `AstIdentifier.Start.Span.Offset` on the
compiler's side; on the library's, **the `Span.Offset` of the `Identifier` reached by unwrapping every
`ParenthesizedExpression` around the candidate's callee** (a candidate's callee is such an Identifier "through any number
of ParenthesizedExpressions", `SemanticModel.cs` L1378-1382 [code]; the bridge drops the parentheses and keeps the inner
identifier at its own offset, `BridgeTreeBuilder.Expressions.cs:203-210` [code], which `VisitCallExpression` then meets as
`callee is AstIdentifier "eval"`, L91-93 [code]); one `SourceText` base offset for both, as `SharedSyntaxBridge.Request`
builds it, L167 [code]. Keyed by the callee's own span, `(eval)(s)` would miss (its span begins at the `(`); a shape
known to reach the branch is parse-corpus row `T053160` (`test/staging/sm/global/parenthesized-eval-is-direct.js`,
strict and sloppy: `return (eval)("t");` in `function group()`) [scan: `rb2a/work/corpus/corpus.manifest` line 53183].
**A second entry at one offset throws** (as 74a requires of 3a's offset map; review item 2-4 at the A-5 review proposed
it for commit 2's map) [S]; *not taken:* keeping the first. **A miss** (a direct-eval branch whose offset the map does
not hold, after the key rule above) **throws an internal error, not a `FastParseException`** [S]: with the parentheses
unwrapped on the library's side, every `AstIdentifier "eval"` callee the compiler meets outside an optional chain is a
model candidate (the compiler's `coalesce` guard is the model's "not optional"; a member call, `new eval()`, a tagged
template and `(0, eval)(s)` do not reach the branch); *not taken:* a miss falling back to "not described", which would
hide a key fault as a silent legacy request."""),
# encoding: described bit
("""+    // Rows DE3 and FF6 (commit 1): the caller's records (CallerScopesOf, encoded) and the context the caller's model gives
+    // the eval request. A null callerScopes, or inheritedContext 0, says "not described": the request then carries no
+    // caller's records and the flags below, as code compiled against the older overloads passes them.""",
"""+    // Rows DE3 and FF6 (commit 1): the caller's records (CallerScopesOf, encoded) and the context the caller's model gives
+    // the eval request. inheritedContext's bit 4 (16) says "described" and bits 0-3 are InFunction, InMethod,
+    // InDerivedConstructor, InClassFieldInitializer, so a top-level call is 16, not 0; 0 (bit 4 clear) says "not
+    // described": the request then takes the flags below, as code compiled against the older overloads passes them.
+    // callerScopes null is "no caller's records"; an empty array is the empty list (an indirect eval's)."""),
]
