# SJL-15.5 B-1 redo, stage RB-24: the design of commit 3f, NamedEvaluation names (a new text, written 2026-12-16)

## 0. What this text is [S]

- **Written on 2026-12-16** (stage RB-24, paper only; the stage log `b1/notes/RB-24-actions.log` starts
  2026-12-16T23:22:37Z) under the owner's answers 131a (the five-family split, "3f NamedEvaluation names ... Any unlisted
  answer change stops to you", commit order `1 1a 1b 1c 2 3a 3b 3c 3d 3e 3f 3g`), 132a with the session reading **(u)**
  (records L1122: "the correspondence table ... field 5 at 18345e2b governs which rows commit 3 owes"), 87a's standard
  (a fresh, reviewed paper design with predictions before any gated run), 90a with 136a and 147a for 3c and 3e only
  (ruling (lxxxviii): "3f and 3g still stop on a timing-only fail (147a is 3e only)"), 98a (a per-commit allow file
  against the previous commit), 105a and 134a-147a. It was written **after runs were seen** (3a to 3e's gated steps).
  Scope and budgets: ruling (lxxxix)(8) (records L1161): "RB-24 = commit 3f's paper design ... budgets compile <=6,
  dev <=3, diag 0, modules 0 unless the owner grants (drafted, never decided)".
- **Inputs** [RECORDED]: the records `common-rules-1118-reconstructed.md` (`b97f036f`); `plan.md` (`a89cb933`); the
  re-plan `rb13/replan-b1c2b-2026-12-15.md` (`c1169db4`; 3.4 L313-L327, 3.5 L329ff); the models `rb20/design-3e.md`
  (`dbd571f5`), its addendum `rb22/design-3e-addendum-2026-12-16-c1.md` (`74f7eac1`), `rb17/design-3d.md` (`bc7601af`);
  how 3e was carried (`b1/c3e`, `b1/c3e-g`: `allow-prev.txt` `26912362`, `label-map.txt` `c9f5ff20`, the
  `check-step.txt` SUMMARY lines, `d/rows.tsv`); the three RB-24 readers (row-and-model, code-sites, tests-and-moves;
  their scratch under `rb24/work/read-*`), each finding re-verified here before use; Broiler.JS `18345e2b` (READ ONLY:
  `correspondence.tsv` L27 = NE1, `predeclared.md` L183 = K7); code at **o3e** `9c7a5dda` (worktree
  `/home/user/js-sjl155`, HEAD = sjl-15-5 = o3e, `git status --porcelain` 0 lines; `git show`/`git grep` with
  `GIT_OPTIONAL_LOCKS=0`; copies of the files read are in `work/o3e-src/`); the library in-tree at
  `Broiler.ECMAScript/Broiler.ECMAScript.Frontend` (a ProjectReference at the same commit, no package pin); v13 read
  only (`spec-v13.md`, `lib-v13.sh` `b2ef6fe9`, `check-step-v13.py` L20-40, L574-600, L855-885, L1000-1018,
  `admit-v13.tsv` `57368f73`); config-v13.sh not read.
- **Tags** as design-3e 0: `[code]` at o3e (`C/` = `Broiler.JS/Broiler.JavaScript.Compiler/`, `F/` = the Frontend,
  `P/` = `Broiler.JS/Broiler.JavaScript.Parser/`, `R/` = `Broiler.JS/Broiler.JavaScript.Runtime/`); `[RECORDED]` a
  record with file:line; `[scan]` this stage's scans (`work/design/scan3f.js`, an approximate restatement of the
  specification's named-evaluation sites with node's bundled acorn, not of the model; `work/design/cross_ci_3f.py`;
  `work/design/stepc-greps-o3e.txt`); `[oracle]` node v22.23.5 (`/opt/node22/bin/node`; `work/design/ne-forms.js` ->
  `ne-forms-node.tsv`, `work/design/run-node.js` byte-equal to rb20's `25545466`); `[spec]`; `[inference]`; `[open]`;
  `[LOST]`; `[S]` a session point with its alternative not taken.
- **Status.** The designer's draft (`cdc3d9be`, kept as `work/pre-fix-rb24/design-3f.md`), reviewed by four lenses
  (model soundness, predictions, records, feasibility) and revised by the RB-24 fixer on 2026-12-17 (section 14 lists
  every finding and its outcome). Nothing was built or run but node v22.23.5 and `python3 -I -B` (3.13.18) under
  `rb24/work/`. Owner-reserved points are drafted in section 12 from **Q-155-115** (Q-155-115 to Q-155-118; Q-155-106
  stays reserved); nothing is asked, admitted or decided. The draft snippets (`snippets-3f/`, 17 after the review) and
  the allow draft are no step input. No model identifier and no e-mail address appears in this package; the message
  draft carries a placeholder for its trailers.

## 1. What binds commit 3f

**The row** [RECORDED, `correspondence.tsv` L27 at `18345e2b`, fields split by tab]: (1) NE1 (2) `:58` (3)
Named-evaluation names (4) "Correction of Broiler.JS in indirect-eval code (V039, V041, V042); same otherwise" (5) "3
(NamedEvaluationName/NamedEvaluationKey), 6 (functions and classes lowered on the shared tree)" (6) "probes V039-V045;
vectors semantics/named-evaluation (no broiler-js divergence line); t262 subset" (7) "C1 NE1 (C1T:22): V039 "" -> "f",
V041 "" -> "a", V042 "" -> "x"; parts A, E" (8) "K7 (other forms: JSC-238's static computed key, [(a) = function () {}]
= [], SL:4711-4717): no row; stop, Q-155-7". `predeclared.md` L183: "K7 | NE1: other forms (JSC-238; `[(a) = function
() {}] = []`) | **no row** beyond V039, V041, V042". No other row of the table names NamedEvaluation (`grep -n
NamedEvaluation\|NE1` over the file: L27 only).

**So** under reading (u) field 5 governs: 3f owes NE1's commit-3 cell (the model's two members replace the compiler's
own NamedEvaluation); the "6" half (functions and classes lowered on the shared tree) is commit 6's. Field 7 expects
exactly three moves, all at step d, all admitted against `$REF` (admit L2260-L2262, `exact:"f"`, `exact:"a"`,
`exact:"x"`, from probes.tsv:90-92). K7 makes every other NE1 move "no row": on a gated input a stop; off the gated
inputs, under 131a, an unlisted answer change the owner must take (Q-155-116).

**Readings and rulings** [RECORDED]: (lxxiii)(2) CI-1/CI-2 (118a's narrow reading; 3g); (lxxiii)(4) and (lxxxix)(8)
budgets; (lxxiii)(5) the step-c stop question pre-drafted; (lxxiii)(7) every 3x paper check rescans CI-11..CI-14; 74a
(no Frontend change); 83a (a fix outside the compiler folder is the owner's); 94a, 98a (a move against the previous
commit is allowed only when its new answer is admitted against the reference and an allow file names it with both
answers, `check-step-v13.py` L29-33, L1000-1018); 131a; 132a (u); 136a, 147a, (lxxxviii) (no step-c leniency at 3f);
139a (the for-loop pass's copy to commit 10); 142a and 146a (3e's leftovers and the arrow `var arguments` family at
3g).

**The step inputs** [RECORDED, `b1/c3e-g/d/env.txt`]: B1_PROBES `b1probes-86` (`2de1de63`), B1_SNIPPETS
`snippets-d-82` (`6810b6f8`), `$REF` `s155/ref` (MANIFEST `93158930`), admit `57368f73`, B1_LIST_SHA256 `a325089e`;
**previous gated commit 3e**, A3_PREV `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/c3e-g` (exact, no
trailing slash; label map `c9f5ff20` maps `c -> c-35c`, so `c-35c/rows.tsv` is 3e's step-c population); commit id 3f.
**3f's parent is o3e directly** (no docs hop; `DOCS_HOP_ONE_IDS="3c"`, lib L291). 3e's SUMMARY lines
[RECORDED, the last line of each of `b1/c3e-g/a/check-step.txt`, `b/`, `c/`, `c-35c/`, `d/`, `e-eval-neg/`,
`e-annexb-neg/` and `e-class-neg/check-step.txt`]: a `stop=0 note=1374 rows=213926`; b `note=700 rows=107196`; c the 35c/73a
stop then c-35c `stop=0 note=0 rows=7552`; d `stop=0 note=201 rows=111716` (194 NOTE lines against `$REF`, 7 against
3d; 98 INFO lines: 86 manifest MATCH, 11 B-1 probe moves against the reference, 1 against 3d); e-eval-neg 694,
e-annexb-neg 2102, e-class-neg 5924 rows, each `stop=0 note=0`.

**Findings that shape the design** [code + oracle]:

1. **Broiler.JS names at run time, not at the definition.** A user-compiled anonymous function or class is created
   with the name `""` and a pending flag (`IsAnonymousNamePending`, JSFunction L540/L573); every `JSVariable` store
   names a still-pending value after the binding (`R/JSVariable.cs` L128-L139, used by the setters L217-L222 and
   L376-L378); the compiler only adds calls that clear the flag where its own shape test says "not an anonymous
   function definition", or name explicitly (`PrepareAnonymousFunctionNameFor{Destructuring,Field,Property,Getter,
   Setter}`, L45-L83). Those helpers act only on a still-pending value whose own `name` is `""` (`HasPlaceholderName`,
   L24-L42), so an explicit name never overrides a static `name` member or a later inference.
2. **Why V039, V041 and V042 read `""`, and only in indirect-eval code** [code; RECORDED `c3e-g/d/rows.tsv`
   L242/L244/L245]. Indirect eval compiles as direct-eval code (`JSGlobal.cs` L142-L146,
   `PushDirectEvalCompilation`); a sloppy top-level `var` there is `GetOrCreateDirectEvalRootVariable`
   (`C/Statements/FastCompiler.VisitVariableDeclaration.cs` L43-L45), whose `Expression` is a property index on the
   context (`C/Statements/FastCompiler.VisitProgram.cs` L457-L463: `JSValueBuilder.Index(top.RootScope.Context, ...)`),
   not a `JSVariable`. VisitVariableDeclaration clears only a non-definition (L80-L81) and never names (V039, and V042:
   the bridge drops the parentheses, `P/Bridge/BridgeTreeBuilder.Expressions.cs` L203-L212, so `d.Init` is the inner
   function). V041's `a ??= function () {}` reaches `Assign(variable.Expression, right, op)`
   (`C/Expressions/FastCompiler.VisitAssignmentExpression.cs` L323), which names nothing. As Scripts the same forms
   store into a `JSVariable` and are named, which is the row's "same otherwise" (vectors `ne1/0001`, `0007`, `0009`
   match at 3e) [RECORDED, `c3e-g/d/rows.tsv` d|vec ne1 0001-0021 all `match`].
3. **The model answers exactly where the specification passes a name** [code, `F/SemanticModel.cs` L739-L819;
   `F/DeclarationsWalk.cs` NameAt L2777-L2794 and its callers L1697-L1701, L1737-L1745, L1886-L1909, L2524-L2526,
   L2761-L2765, L2964-L2972]: for the `FunctionNode` of an anonymous function, generator, async function, async
   generator or any arrow, or the `ClassNode` of an anonymous class, through parentheses; a declarator's or
   single-name binding's identifier; an `=`, `&&=`, `||=`, `??=` to an unparenthesised identifier; destructuring
   defaults to an identifier; object-literal and class-field keys (NamedEvaluationKey for a computed key); `"default"`
   for export default. None for a compound or parenthesised target, a comma, a non-computed `__proto__`, methods,
   accessors and own-named definitions. The Eval goal answers V039 `"f"`, V041 `"a"`, V042 `"x"` (Frontend tests
   `SemanticModelTests.cs` L4674-L4685). The model is built for every goal (FastCompiler.Parse `buildSemanticModel:
   true`), so indirect-eval code has its answers.
4. **The model says where a name is passed, not where a pending name must be cleared.** Every clear the compiler
   makes today (a non-definition stored into a binding, a parenthesised target) and every store-time inference outside
   the model's sites (a `catch` binding, a `for-of` binding, a pending value read back from an array) is a run-time
   behaviour the model does not describe (`work/design/ne-forms-node.tsv` S01-S03). 3f therefore **adds names where the
   model gives one and removes no clear and adds none** (3.7).
5. **Three forms the model would change are K7's or NE1's "6" half** [code + oracle]: destructuring defaults to a
   parenthesised identifier (K7's second form: o3e `"a"`, model, specification and node `""`); the class name before
   static elements at every site but a declarator (CreateClass L696 takes a name only from the declarator's hint, so
   `C = class { static n = this.name }` gives `""`, node `"C"`; the RECORDED failing e-class-neg row
   `class-name-static-initializer-default-export.js|original`, `Expected SameValue(«""», «"default"»)`, at `$REF` and
   3e, `c3e-g/e-class-neg/rows.tsv` L905); and the literal-key strings. 3f leaves all three (3.6, R-3f-1..R-3f-3,
   Q-155-117).
6. **Not every store that names today names by the right name, or names at all** [code + review; added at review]:
   besides the indirect-eval root variable, the stores that do not infer are a `with` object's or the global object's
   property, a function's non-captured `var` or parameter held as a plain `JSValue` local (scalar replacement), and
   the root variable a direct eval in a function may give a new `var`; and the for-loop pass stores a `const` head's
   initialiser, and a class assigned in a `let` head's test or update, through a temporary whose name the binding
   store (or the hint) gives. 3f's explicit name changes each of these (3.9). One change goes the other way: an
   anonymous class whose static `name` field is `""` (R-3f-7).

## 2. The rows 3f implements, and what it leaves [S]

| Row | What 3f takes | Model members read | Lowering sites [code at o3e] | Expected |
|---|---|---|---|---|
| **NE1** (commit-3 cell) | Where a name is passed and which name, at the identifier-target sites (declarators; `=` and logical assignments, including the eval-shadow and no-static-slot routes); whether a name is passed at object-literal data entries and class fields (literal or computed key) | `NamedEvaluationName(FunctionNode or ClassNode)`, `NamedEvaluationKey(...) != null` (copied once per compile) | VisitVariableDeclaration L60-L64, L80-L81; VisitAssignmentExpression L192, L201, L207, L221-L227, L233-L243, L282-L288, L300-L323, ShadowAssign L380-L445, AssignIdentifier L539-L588; VisitObjectLiteral L56-L69, L81-L88, L227-L231, L274-L278, L371-L375, L419-L423; the class name's source for CreateClass (the declarator's hint) | step d: V039 `""` -> `"f"`, V041 `""` -> `"a"`, V042 `""` -> `"x"` (admitted; 3 allow rows); listed off-gate changes (3.9, Q-155-116) |

**Left** [S]: NE1's "6" half (functions and classes lowered on the shared tree, commit 6), and with it, under
Q-155-117's recommended answer, R-3f-1 (the destructuring family: K7's second form), R-3f-2 (the class name before
static elements at non-declarator sites; the e-class-neg default-export row), R-3f-3 (literal-key strings);
`Module.cs`'s export default (value-equal names, modules budget 0; R-3f-5); store-time inference in the runtime
(outside the folder, R-3f-4); `ForLoopPreparation`'s `InferenceName` (139a's pass; read only by the destructuring
family). **K7's forms are unchanged** (`work/design/ne-forms-node.tsv` K01-K06, drafts 3f-07 and 3f-08).

## 3. The change

### 3.0 Files (declared for the path guard; all inside the compiler folder) [S]

| # | File | Change |
|---|---|---|
| 1 | `C/Syntax/FastCompiler.ModelFacts.cs` | `FunctionParameterFacts` gains `NamedEvaluationName` (string or null) and `NamedEvaluationByKey` (bool); `MapFunctionFacts` (L358-L407) copies them from `model.NamedEvaluationName(facts.Node)` and `model.NamedEvaluationKey(facts.Node) != null` in its one pass; a new `MapClassNamedEvaluations(model)`: one pass over `model.Scopes`, for each `ClassBody` scope whose `Node` is a `Lib.ClassNode` (every class has one, `F/DeclarationsWalk.cs` L2416-L2423), the class's name and key flag by the **end** offset of the class (`Span.Offset + Span.Length`; a second class at one end throws); accessors `NamedEvaluationNameOf(AstExpression)` and `IsNamedEvaluation(AstExpression, out bool byKey)` that read `FunctionFactsOf` for an `AstFunctionExpression { IsStatement: false }` and the class map (keyed by the `AstClassExpression`'s `End` token's end) for an `AstClassExpression`, null/false for every other node; a class the map does not hold throws, as `FunctionFactsOf` does |
| 2 | `C/FastCompiler.cs` | the class map's field beside `functionFactsByOffset` (L99-L105) and its one call beside `MapFunctionFacts` (L229-L233), with the field comment's row and answer |
| 3 | `C/Statements/FastCompiler.VisitVariableDeclaration.cs` | L60-L64: the class hint is the model's name; L80-L81: the clear when the model answers none, else the model's name passed explicitly (3.2) |
| 4 | `C/Expressions/FastCompiler.VisitAssignmentExpression.cs` | the identifier arms read the model's name (3.3); `ShadowAssign` and `AssignIdentifier(identifier, right, op)` take the name in place of the suppress flag; the logical arms name explicitly |
| 5 | `C/Expressions/FastCompiler.VisitObjectLiteral.cs` | `ApplyFieldFunctionName` L58, `SpillComputedPropertyKey` L83 for data entries, and the four data arms read whether the model passes a name; the method, constructor, getter and setter arms keep the shape test (3.4) |

**Unchanged** [S]: `C/Declarations/FastCompiler.CreateClass.cs` (3.5: its class-name source is the hint field, set by
file 3; its field naming call L574 goes through file 5's `ApplyFieldFunctionName`; its method and accessor naming
L606-L679 is DefineMethod's, not named evaluation), `C/Declarations/FastCompiler.CreateFunction.cs` (L401's parameter
default is the destructuring family, R-3f-1; L955 reaches file 5), `C/Statements/FastCompiler.Module.cs` (R-3f-5),
`C/ForLoopPreparation.cs` (139a; its `InferenceName` writes L742, L904 stay with their one reader, R-3f-1), the bridge,
the AST, the Frontend (74a), the runtime (83a), tests, projects.

**The re-plan's four sites, read** [S; added at review, records and feasibility lenses]: re-plan 3.4 (L315-L316) and
ruling (lxxxix)(8) name four sites, VisitAssignmentExpression, VisitObjectLiteral, **CreateClass** and
VisitVariableDeclaration. This design meets the CreateClass site through its two inputs, the class-name hint (file 3,
the model's name at a declarator) and the field gate (file 5, CreateClass's L574 call), and leaves `CreateClass.cs`'s
own lines unchanged (3.5). So the declared list is not the re-plan's four files: it adds `ModelFacts.cs` and
`FastCompiler.cs` (the map) and drops `CreateClass.cs`. This is a reading of the re-plan and of (lxxxix)(8), not a
change to them; the session rules on it (SESSION-RESPONSE decision 4) and Q-155-117's item (2) tells the owner that the
re-plan names CreateClass as a 3f site and that 3f changes only its inputs there.

**Size** [inference]: about +120 / -30 lines in 5 files (the two maps and accessors about +60; VisitAssignmentExpression
about +35/-12; VisitVariableDeclaration about +8/-5; VisitObjectLiteral about +14/-8; FastCompiler.cs about +6; the
comments). No file deleted (`deleted.txt` empty).

**Comments** [code + S]: new and reworded comments cite row NE1 and answers 131a/132a, never a residual label, a step
label, a `b1/` path or a `<file>.cs:<line>` (`greps-v13.sh` L20, as for 3e).

**One commit** [S]: one family (131a), coupled at the accessor. *Not taken:* a split into "the map" and "the sites"
(the map alone changes nothing and would be a commit with no row).

### 3.1 The model's answers in the compiler (files 1, 2) [code + S]

At o3e the compiler reads the model once in its constructor into maps of copied values keyed by offset (`C/FastCompiler.cs`
L91-L110, L221-L245) and deferred bodies reuse them. 3f follows that form:

- **Functions** [code]: `FunctionFactsOf(AstFunctionExpression)` keys `function.Start.Span.Offset`
  (`ModelFacts.cs` L732-L739), which is the `Lib.FunctionNode`'s offset for a function expression and an arrow alike
  (`P/Bridge/BridgeTreeBuilder.Functions.cs` L27-L42, L61; `BridgeTreeBuilder.Expressions.cs` L56-L59). The two new
  fields ride the existing `MapFunctionFacts` pass: two dictionary reads per function (`SemanticModel.cs` L787-L793,
  L813-L819), linear.
- **Classes** [code + inference]: a `ClassNode` is no facts node, so it needs its own map. The model makes one
  `ClassBody` scope per class, `Scope.Node` the `ClassNode` (`DeclarationsWalk.cs` L2416: "every class's classEnv";
  ModelFacts already reads it so at L197). **Keyed by the class's end** [S]: the bridge starts an `AstClassExpression`
  after its last decorator (`BridgeTreeBuilder.Functions.cs` L353-L355) but ends it at `End(@class)` (L364;
  `BridgeTreeBuilder.cs` L88: `tokens.EndingAt(node.Span.Offset + node.Span.Length)`), so the end is the one offset both
  sides share for a decorated class. *Not taken:* the start offset (misses a decorated class: a throw at step a's
  compile); a walk of the tree (SharedTreeWalk L20-L135 would need a fourth callback for one fact the scopes already
  give).
- **What the accessor answers** [S]: `NamedEvaluationNameOf(e)` is the model's name for `e`'s definition node, or null
  for every node that is not an anonymous definition and for a definition the model gives none (a parenthesised or
  compound target, a comma, a pattern, a method). It is asked by the site that holds `e` (the declarator, the
  assignment, the property, the field), which is the site the model's answer is about: a definition node has one
  parent site in the source, through parentheses (`DeclarationsWalk.cs` NameAt L2777-L2794 strips
  `ParenthesizedExpression`; the bridge keeps the inner node, `WasParenthesized`). **Except after the for-loop pass**
  [code; corrected at review, model-soundness lens]: `ForLoopPreparation` runs after the model is built and rewrites
  the tree the lowering reads (`C/FastCompiler.cs` L221-L250's comment). A `let` or `const` C-style head is
  desugared (`C/ForLoopPreparation.cs` L346-L373); a `const` head's declarator becomes `<temp> = <init>`, through
  `AssignTempNames` (L912-L915, a temporary with `InferenceName`) or a plain temporary (L917-L923), named `<d>:<n>`
  (`TemporaryName` L178); a `let` head's test or update is renamed to temporaries (L1050) unless a function expression
  is detected. There the same definition node sits under a temporary-named site, so the model's name (the source
  binding's) differs from the AST identifier's (the temporary's), and 3f's answer differs from o3e's (3.9 L6).
- **No inferredFunctionName** [code + S]: 3f never passes a model name through `CreateFunction`'s
  `inferredFunctionName`, whose non-null value changes body retention (`CreateFunction.cs` L62-L78, L68
  `inferredFunctionName == null`); every name is a value wrapper, as today's calls are. So `RecordDeferrability`'s and
  `PredictCaptures`' inputs, and DeferralPopulationTests' rows, are unchanged (the coverage gap stays 3g's, 5.2).

### 3.2 VisitVariableDeclaration (file 3) [code + oracle + S]

At o3e (L60-L81, read as `git show` lines): `if (d.Init is AstClassExpression { Identifier: null })
anonymousClassNameHint = id.Name.Value;` (L63-L64), then, after the initialiser is visited, `if
(!IsAnonymousFunctionDefinition(d.Init)) initExpr = Prepare...ForDestructuring(initExpr, "", false);` (L80-L81). The
stores that follow (numeric L82-L92, lexical L94-L108, with-static L109-L120, with-or-index L121-L148) name a pending
value only where the target is a `JSVariable`.

**3f**: `var name = NamedEvaluationNameOf(d.Init);` once, before L63. (a) The hint is `name` where `d.Init` is an
`AstClassExpression` and `name` is not null: value-equal wherever the declarator is the source's (the model's
declarator name is the BindingIdentifier's StringValue, the AST identifier's name; the hint is consumed at
CreateClass's entry, L251-L252, as today), **not** at a `const` for-loop head's rewritten declarator, whose AST
identifier is the loop's temporary (3.1; 3.9 L6: o3e names the class after the temporary, 3f after the source
binding). (b) L80-L81: `if (name == null)` clear as today (the model answers none exactly where the shape test said
"not a definition" for a declarator: a named function, a comma, any other expression), **else** `initExpr =
Prepare...ForField(initExpr, name)` (`PrepareAnonymousFunctionNameForFieldMethod`, `VisitObjectLiteral.cs` L37-L39,
`R/JSVariable.cs` L68-L69).

**Effect** [inference; corrected at review]: unchanged wherever the store is a `JSVariable` named after the source
binding (the explicit name equals the setter's, and the setter then sees no pending name). Changed, from `""` (or a
temporary's name) to the model's name, at every store that does not infer by the source binding's name (3.9):
the root variable of indirect-eval code, **V039 and V042**, and the same declarators with arrows, async functions and
generators (L1; `ne-forms` A01-A03, draft 3f-01); a direct eval's new `var` in a function where it takes the
root-variable route (L3, draft 3f-16); a function's non-captured `var` held as a plain `JSValue` local (L4, draft
3f-15); a `var` inside `with` whose object holds the name (`AssignWithObjectIdentifier`, the with-or-index arm
L121-L148; L5, A08, draft 3f-03); a `const` for-loop head (L6, draft 3f-14). A class at a source declarator is already
named by the hint (A06, `"C"` at o3e and 3f: the wrapper is a no-op on a named value), except an anonymous class
whose static `name` field is `""` (R-3f-7, draft 3f-17). **Direct eval at the Script's top level is unchanged**: the
eval's `var` finds the Script's binding (`GetOrCreateDirectEvalRootVariable`, VisitProgram L446-L453, returns an
existing variable) or is named there already [RECORDED: vectors `ne1/0019`-`0021` match at 3e, `c3e-g/d/rows.tsv`;
A15, draft 3f-13].

*Not taken:* naming at node creation (`VisitFunctionExpression`, `C/FastCompiler.cs` L1217, and CreateClass) for every
site at once: it would move the class-name timing (R-3f-2) and the export-default row through one lookup.

### 3.3 VisitAssignmentExpression (file 4) [code + oracle + S]

At o3e, for an identifier target (L189-L324): `shouldSuppressAnonymousFunctionName = left.WasParenthesized &&
IsAnonymousFunctionDefinition(right)` (L192); the arguments route and the eval shadow call `ShadowAssign(...,
shouldSuppress)` (L201, L207); a name with no static slot clears for a non-definition or a suppressed one (L221-L225)
and otherwise calls `AssignIdentifier(identifier, right, op)` (L227), whose `=` arm names explicitly (L551-L553) and
whose compound arm (L557-L587) names nothing; a lexical `JSVariable` (L230-L244) and a static slot (L282-L288) clear or
name explicitly by `identifier.Name.Value`; the parenthesised logical arm clears (L300-L312); every other logical
assignment goes to `Assign(variable.Expression, right, op)` (L320-L323) with no naming call.

**3f**: `var name = assignmentOperator is Assign or AssignBooleanAnd or AssignBooleanOr or AssignCoalesce ?
NamedEvaluationNameOf(right) : null;` once, beside L192 (which stays: it is the parenthesised clear's condition, 3.7).

- **`=` arms**: each clear condition `!IsAnonymousFunctionDefinition(right) || shouldSuppress...` (L221, L233, L282)
  becomes `name == null` (equal: for `=` the model answers a name exactly for an unparenthesised anonymous definition);
  each explicit name `identifier.Name.Value` (L243, L288) becomes `name` (equal strings). `AssignIdentifier`'s `=` arm
  tests `name != null` (L551; equal: the caller routes only that case there).
- **Logical arms (static slot)** [the V041 arm]: a new arm beside the parenthesised one (L300-L312) and in the same
  form: where `name != null`, `namedRight = Prepare...ForDestructuring(Visit(right), name, true)`, then
  `ThroughSpeculativeSlot` (L307-L309's form) or `BinaryOperation.Assign(variable.Expression, namedRight, op)`.
  The numeric arms (L316-L318) are not reached by a definition: a numeric local holds only numbers (the numeric
  tier's whole-function proof, L270-L275's comment) [inference, high]; the new arm precedes them, as the parenthesised
  arm does.
- **Logical arms (no static slot)**: `AssignIdentifier`'s compound arm wraps both `Visit(right)` (L568, L577) the same
  way when the operator is logical and `name != null`.
- **ShadowAssign** (the arguments route and the eval shadow): the `=` arm (L396-L397) clears with
  `Prepare...ForDestructuring(v, identifier, false)` when `name == null` (equal) and names explicitly when it is not
  (today: no call; the forwarded write names it where the target is a `JSVariable`); the logical arm (L432) wraps
  `Visit(right)` when `name != null`. No clear is added to the logical arm (3.7, R-3f-6).

**Effect** [inference; corrected at review]: unchanged for every store that is a `JSVariable` named after the source
binding (Script bindings, a function's captured `var`, lexical bindings: vectors `ne1/0005`, `0007`, `0008`; step-c
`Issue763Tests` L142, `Issue847Tests` L86-L92). **Not every function binding is such a store**: a non-captured `var`
or parameter of a function with no direct eval, `with`, `debugger`, async or generator body and no dynamic nested
function is a plain `JSValue` local (`C/Statements/FastCompiler.VisitBlock.cs` L160-L238, `useScalarLocal`;
`C/Scope/FastFunctionScope.cs` L918-L960; `TryPlanScalarReplacement`, `CreateFunction.cs` L147, L1147ff; parameters
L285-L292) [code, predictions lens]. Changed, from `""` (or a temporary's name) to the model's name (3.9): **V041**
and the other logical operators and definitions on a root variable of indirect-eval code (L1-L2; A04, A05, A07;
draft 3f-02); the same in a direct eval's code in a function where the target takes the root-variable route (L3,
draft 3f-16); `||=`/`&&=`/`??=` to a function's plain local or parameter (L4, draft 3f-15; the `=` arm already names
explicitly there, L282-L288); `??=`/`||=`/`&&=` to a with object's or the global object's property (L5; A09, A10;
draft 3f-04); a class assigned in a `let` head's test or update, which the `=` arm names today by the temporary's
`identifier.Name.Value` (L6, draft 3f-14). The eval shadow and the arguments route forward the write; where the
forwarded target is a `JSVariable` (every form read: A11, A12) 3f is unchanged, and where it is not, 3f's explicit name
moves it toward the specification (L7, conditional; draft 3f-05, whose base column the o3e diag run decides).

*Not taken:* (i) reading the model inside `CreateAssignment` and `PrepareDestructuringInitializer` (L691-L776,
L1216-L1227): the destructuring family, K7's second form (R-3f-1). (ii) a clear in ShadowAssign's logical arm for a
parenthesised target (a new clear moves a form no row lists). (iii) naming only at V041's arm (Q-155-116 option 2).

### 3.4 VisitObjectLiteral: object literals and class fields (file 5) [code + oracle + S]

At o3e: `ApplyFieldFunctionName` (L56-L69) names a field's anonymous initialiser from the run-time key (computed) or
`GetPropertyFunctionName` (literal or private key, with its `#`); it serves static fields (CreateClass L574) and
instance fields (CreateFunction L955). `SpillComputedPropertyKey` (L81-L102) spills a computed key used for a name, for
data, method, constructor, getter and setter entries. The four naming arms (L227-L231, L274-L278, L371-L375,
L419-L423) test `p.Kind is Data or Method or Constructor && IsAnonymousFunctionDefinition(p.Init)`. A non-computed
`__proto__` data entry never reaches a naming arm (L169: the fast path runs only without one; L411-L417 `continue`s
before L419), matching the model's exclusion.

**3f**: (a) `ApplyFieldFunctionName` L58 tests `IsNamedEvaluation(property.Init, out var byKey)`; its computed branch
(L61) is the key answer, its literal branch keeps `GetPropertyFunctionName`'s string. (b) `SpillComputedPropertyKey`
L83: for a data entry the test is the model's key answer; for method, constructor, getter and setter entries the shape
test stays. (c) The four arms split: `p.Kind is Data && IsNamedEvaluation(p.Init, out _)` names as today, with today's
key; `p.Kind is Method or Constructor && IsAnonymousFunctionDefinition(p.Init)` stays (DefineMethod: the model answers
null for methods, `SemanticModel.cs` L762-L765; replacing it would make `({ m() {} }).m.name` `""`, `ne-forms` O02).

**Effect** [code + oracle]: value-equal on every input: for a data entry and a field the model's answer exists exactly
where the shape test is true (an anonymous definition through parentheses; a comma is neither; a field's `__proto__`
names in both, O08), and the name strings are the compiler's own. Guards: vectors `ne1/0004`, `0014`, `0015`, `0017`,
`0018`, V044 `"#m"` (match/equal at 3e); `ne-forms` O01-O10 and draft 3f-11.

**R-3f-3** [S]: the name string of a literal key stays the compiler's (`GetLiteralPropertyKey`,
`FormatLiteralPropertyName` CreateClass L84-L100), not the model's `KeyName` (`DeclarationsWalk.cs` L2803-L2810,
`NumberText.ToString`, BigInt decimal digits): their equality on `1e3`, `0x10`, `.5`, `1_0`, `0x10n` is not read
[open] (draft 3f-12, DIAG). *Not taken:* the model's string (a difference would be an unlisted answer change).

### 3.5 CreateClass: what 3f changes there and what it leaves to 3g [code + S]

CreateClass's own named evaluation is the class name's source: `className = id?.Name.Value ?? nameHint ??
string.Empty` (L696), the hint read and cleared at entry (L251-L252) and set only by VisitVariableDeclaration (L63-L64);
`className` feeds the constructor's `CreateFunction` (L706, the 4th argument), the synthetic default constructor's
lambda and `JSFunctionBuilder.New` (L734-L735) and `JSClassBuilder.New` (L748). Its other naming calls are static field
naming through `ApplyFieldFunctionName` (L574, file 5) and the method and accessor names (L606-L679, DefineMethod).

**3f changes** the hint's producer only (3.2: the model's name, value-equal), and the field gate through file 5.
**CreateClass.cs's lines are unchanged**, so the value flowing into L706, L734-L735 and L748 is o3e's on every input.
**3f leaves to 3g** (R-3e-5, design-3e L568): the class-kind parameters `createClass: true` (L706, 3rd) and
`forceStrictMode: true` (L706, 6th; L610-L677) and the default constructor's trace (L713-L738). 3g's trace starts from
o3e's `className` as 3f leaves it. **Left to NE1's "6" half** (R-3f-2, Q-155-117): passing the model's name for the
class at non-declarator sites, and the run-time key for a class at a computed key (`JSClassBuilder.New` takes a
compile-time string, L748). **Static blocks** [code; added at review, records lens nit]: a `static { ... }` block
reading `this.name` sees the same `className` timing as a static field (unchanged at 3f, R-3f-2's family); a
definition inside a block is an ordinary declarator or assignment site of 3.2/3.3 (the block's synthetic function is in
the function map at its offset and answers null itself). **Auto-accessor fields** [code; added at review]: an instance
`accessor x = f` is named through `ApplyFieldFunctionName` (`CreateFunction.cs` L955) before its backing field is
added (L967-L969, `PrivateFieldAdd`); a static one through L574 (name from L533-L535) before L587-L588 adds its backing
field; the model names both as fields, so the file-5 gate is value-equal there.

*Not taken:* CreateClass reading the model for its own `ClassNode` (it would reach the export-default and assignment
sites: the e-class-neg row moves `failed -> passed`, no admit row, a stop against `$REF` and against 3e; the K7
JSC-238 forms are unchanged either way, K04-K06).

### 3.6 The sites 3f leaves [code + S]

| Site [code at o3e] | Why left | Residual |
|---|---|---|
| `CreateAssignment` identifier arms L699-L776 (clears under `suppressAnonymousFunctionNameInference`), `PrepareDestructuringInitializer` L1216-L1227 and its callers L891, L931, L1056, `CreateFunction` L401 (parameter defaults) | reading the model moves K7's second form `[(a) = function () {}] = []` `"a"` -> `""` (no row: a stop if observed, an unlisted change otherwise) | R-3f-1 |
| CreateClass's `className` at non-declarator sites | the e-class-neg default-export row and N01-N03 would move | R-3f-2 |
| literal-key strings | equality with the model's not read | R-3f-3 |
| `R/JSVariable.cs` setters' inference | outside the folder (83a); the model does not describe clears | R-3f-4 |
| `Module.cs` L124-L133 (hoisted anonymous default declarations, `inferredFunctionName: "default"`), L238-L245 (export default of an expression or class: its own shape test, then `"default"` after creation) | value-equal names; a sixth file outside the re-plan's four; modules budget 0 (no development check of module code) | R-3f-5 |
| `ForLoopPreparation` L742, L904 (`InferenceName` on renamed temporaries) and its temporaries (L912-L923, L1050) | 139a's pass, unchanged; `InferenceName`'s one reader is the destructuring family; the temporaries also put a definition under a temporary-named declarator or `=` site, where 3f's model name replaces the temporary's (corrected at review: a listed change, 3.9 L6, not a value-equal site) | with R-3f-1; L6 |

### 3.7 The compiler's own NamedEvaluation after 3f [code + S]

| Part (o3e) | After 3f |
|---|---|
| **Where a name is passed and which** at declarators and identifier assignments (the shape test plus `identifier.Name.Value`, the hint's AST test) | **replaced** by `NamedEvaluationNameOf` (the model) |
| **Whether a name is passed** at object data entries and fields | **replaced** by the model's name-or-key answer; the name string stays the compiler's (R-3f-3) |
| `IsAnonymousFunctionDefinition` (L1175-L1181) | **reduced**: kept for the parenthesised-target clear (L192, L300), the method and constructor arms and the method/accessor spill (DefineMethod), and the destructuring family (R-3f-1); its removal is NE1's "6" half |
| The clears (`Prepare...ForDestructuring(v, "", false)` and `(v, id, false)`) | **kept**, each now gated by the model's "none" where it was gated by the shape test; none added, none removed |
| `anonymousClassNameHint` | **kept**, its value from the model (3.2) |
| `InferenceName`, `Module.cs`'s shape test | **kept** (R-3f-1, R-3f-5) |

*Alternative not taken* [S]: remove the shape test entirely (methods test their kind; destructuring reads the model);
it moves K7 (R-3f-1) and is the "6" half's work.

### 3.8 Carried items [S]

**Carried in: none** (re-plan 3.4 L318, "Carried in. None named (INFERENCE)"; design-3e and addendum c1 place nothing
at 3f [RECORDED: RB-23 verifier's next_facts, `fix13-rb23-wf-output.md` L390]). What 3g inherits is restated in 5.2
with 3f's effect on each; 3f takes none of it.

### 3.9 Every answer 3f changes: the 131a list [code + oracle + scan; added at review]

Row NE1's field 4 reads "Correction of Broiler.JS in indirect-eval code (V039, V041, V042); **same otherwise**". 3f's
explicit name changes every store that today does not name the definition after its source binding. L1 and L2 hold the
three admitted probes; every other line is off the gated inputs and is an unlisted answer change under 131a unless the
owner lists it (Q-155-116). Gated reach is 0 for every line beyond the three probes.

| Line | Form (sites) | o3e | 3f | spec / node | Draft | Gated reach |
|---|---|---|---|---|---|---|
| L1 | indirect-eval code's top-level `var` declarators of an anonymous function, arrow, async function or generator (3.2) | `""` [high] | the name | the name | 3f-01 (V039, V042) | V039, V042 (admitted); `rs2-arrow-param-eval-arguments` names `f` but reads no name [scan3f] |
| L2 | `||=`, `&&=`, `??=` to such a root `var` (3.3 static slot) | `""` [high] | the name | the name | 3f-02 (V041) | V041 (admitted) |
| L3 | a direct eval's code in a sloppy function: a `var` new to the function that takes the root-variable route (no activation binding: `DirectEvalSupport.cs` L308, L342; `VisitProgram.cs` L455-L468), and logical assignments to it | `""` where the route is a context index; named where the function holds the name (L446-L453) or the eval uses its local var environment [medium] | the name | the name (review oracle R07, R08) | 3f-16 (DIAG) | 0: no gated unit holds a direct eval in a function, a definition and a name read other than an error's [scan: `work/fix/evfn-superset.txt` `cccb3f4a`; the 3 vector hits are `ne1/0019`-`0021`, Script level]; e-eval-neg NAMEREAD 0 [review scan `tarscan-out.json` `de977fb0`] |
| L4 | ordinary function code: a non-captured `var` or parameter held as a plain `JSValue` local; declarators and logical assignments (3.2, 3.3) | `""` [high, predictions lens] | the name | the name (R01-R04) | 3f-15 (DECISIVE) | 0 name-reading inputs [review scan `scal-summary.json` `2dca7380`: snippets-d-82 8 inputs with such sites, 2 reading a name, both a built-in error's; b1probes-86 2, no name read; step-c sources no name read near 62 multi-line `var` definitions] |
| L5 | a `var` declarator inside `with` stored to the object; `||=`, `&&=`, `??=` to a with object's or the global object's property (no static slot) | `""` [medium] | the name | the name | 3f-03, 3f-04 | 0 (WITH_VAR's one snippet reads no name; UNDECL_LOG 0) [scan3f] |
| L6 | the for-loop pass's temporaries: a `const` C-style head's declarator; a class assigned in a `let` head's test or update | the temporary's name `<d>:<n>` [medium-high, model-soundness lens] | the source name | the source name | 3f-14 (DIAG) | 0 [review scan `scan-review.js`: FORCONST, FORHEAD 0 on every gated population and the drafts] |
| L7 | the eval shadow's and the arguments route's writes (ShadowAssign, 3.3) where the forwarded target is not a `JSVariable` | `""` if so; equal otherwise [medium] | the name | the name | 3f-05 (DIAG: the base run decides) | 0 (SHADOW_ASG 0) [scan3f] |
| **A1** (away) | an anonymous class whose static `name` field holds `""` (or a value whose string is `""`) at an L1-L7 site; and an object-valued static `name` field's `toString`, called once more at every declarator and logical arm, Script code included (R-3f-7) | `""` (= spec); one call at a `JSVariable` store | the binding's name; one more call | `""`; 0 calls | 3f-17 (DECISIVE) | 0 [review scan: STATICNAME 0 on every gated population; `static name` in no extracted e file] |

Under Q-155-116 option 2 ("Probes' arms only"), L1, L2, L3, L4 and L6 move with the declarator and logical arms 3f
keeps (they are the same arms) and L5 keeps `""`; A1 moves where its site is an L1-L4 or L6 form. *Not taken* [S]:
passing the AST identifier's name where it differs from the model's (L6), which keeps a known wrong answer (an
owner-reserved choice; not offered as an option because no row or test asks for the temporary's name).

## 4. Rulings carried

| Item | Records | 3f |
|---|---|---|
| (lxxiii)(2) CI-1/CI-2 | 118a's narrow reading | 3f reads no goal and sets none; 3g |
| (lxxxix)(8) budgets | compile <=6, development <=3, diag 0, modules 0 | stated for 3f's candidate stage; a diag run needs Q-155-118 |
| (lxxiii)(5) step c | pre-draft the 35c/73a stop | Q-155-115 (section 6) |
| (lxxiii)(7) scan shapes | rescanned (5.4) | |
| 90a, 136a, 147a, (lxxxviii) | no step-c leniency at 3f | section 6; no stepc_owner row for 3f |
| 94a, 98a | | sections 7-10: predicted moves listed; allow draft (3 rows) |
| 131a | any unlisted answer change stops to the owner | Q-155-116 lists the off-gate changes |
| 132a (u) | field 5 governs | NE1's commit-3 cell only |
| 139a | the copy stays to commit 10 | ForLoopPreparation unchanged |
| 83a, 74a | | nothing outside the folder; no Frontend change |
| 142a, 146a | 3e's leftovers at 3g | not taken (5.2) |
| (lxxxix)(5) | M-1's lib refusal to the next v13 change | not at 3f (10) |

## 5. Residuals and records

### 5.1 3f's residuals

| Name | Shape | Answer (o3e = 3f; node) | Status |
|---|---|---|---|
| **R-3f-1** [code + oracle] | the destructuring family keeps the compiler's rule: a default to a parenthesised identifier is named (K7's second form) | K01 `"a"`, K02 `"t"` in Script code (node `""`); K03 `""` in indirect-eval code (no inferring store) | reach 0 (KPAREN 0 on every gated input [scan]); **placement owner-reserved, Q-155-117** (recommended: NE1's "6" half, commit 6) |
| **R-3f-2** [code + oracle + RECORDED] | an anonymous class named at a non-declarator site is named after its static elements ran | N01 `""` (node `"C"`), N02 `""` (`"k"`), N03 `""` (`"k1"`), N05 `""` (`"default"`); the e-class-neg row `class-name-static-initializer-default-export.js|original` failed at `$REF` and 3e | the one gated row stays failed (predicted, 9); **Q-155-117** |
| **R-3f-3** [open] | literal-key strings stay the compiler's | O05/3f-12 o3e [open], node `1000,16,0.5,1000,10,16` | equal or not, unchanged at 3f; **Q-155-117** |
| **R-3f-4** [code + oracle] | store-time inference outside the model's sites (a `catch` binding, a `for-of` binding, a pending value from an array) | S01-S03 o3e [open] (node `""`) | outside the folder (83a); 3f adds and removes no clear, so unchanged; recorded for R4 |
| **R-3f-5** [code] | `Module.cs`'s export default keeps its shape test | equal names (`"default"`); class timing is R-3f-2 | recorded; with NE1's "6" half |
| **R-3f-6** [code] | ShadowAssign's logical arm has no clear for a parenthesised target (`(x) ??= f` through an eval shadow) | o3e = 3f (store-dependent), node `""` | reach 0 (SHADOW_ASG 0 on every gated input [scan]); recorded |
| **R-3f-7** [code + oracle; added at review, model-soundness lens] | the runtime's `HasPlaceholderName` (`R/JSVariable.cs` L24-L45) reads a class's own `name` and calls its `ToString` before the pending test, so a static `name` field holding `""` looks like a placeholder and an object-valued one has its `toString` run | 3f-17: o3e `["",""]|1|object`, 3f `["a18",""]|2|object`, node `["",""]|0|object`; 3f names `a18` against the specification (3.9 A1) and adds one `toString` call per declarator or logical arm (o3e's identifier `=` arms already call it twice) | outside the folder (83a: a runtime fix is the owner's); reach 0 [review scan STATICNAME]; listed in Q-155-116 as the one move away; recorded for R4. *Not taken* [S]: wrap only where the store is not a `JSVariable` (keeps o3e's single call at Script stores, splits every arm, and still names `a18`) |

**Kept wrong answers in 3f's area, reach stated**: R-3f-1, R-3f-2 (one gated row, failed at both), R-3f-6, R-3f-7
(reach 0); K7's JSC-238 forms are right at o3e and 3f (K04-K06).

### 5.2 What 3g inherits, restated with 3f's effect on each [RECORDED + code]

| Item (where it is placed) | 3f's effect |
|---|---|
| R-3a-4 (i)/(ii), R-3b-14, CI-14's coverage limit, R-3e-9 (142a; R-3e-8) | none: 3f does not change `ArgumentsChain`, `CheckHolderChain`, `CreateHolderArguments` or VisitBlock's arrow branch; its ShadowAssign hunk wraps a value on the arguments route's and the eval shadow's write paths (L201, L207 -> L380-L445), the route and name tests unchanged |
| the arrow `var arguments` family (146a; addendum c1 B.4) | none: no naming site lies on it |
| 3e-09-param-eval-vs-body (addendum c1 A.4; R4's non-node list beside 3d-06) | none |
| R-3e-5: FreeNameScan L210 (FC1), EvalArgumentsWriteScan's L1098 arrow tests, CreateClass's `createClass`/`forceStrictMode` with a traced default constructor | none: CreateClass.cs unchanged (3.5); 3g's trace starts from o3e's `className`; FreeNameScan and EvalArgumentsWriteScan untouched |
| R-3e-6 (R-3c-7's first site, `C/FastCompiler.cs` L733-L736) | none |
| R-3d-4 (eval-kind tests, eval code's Annex B) and R-3a-3's 3a-50 | none |
| CI-1/CI-2 under 118a with (lxxiii)(2) | 3f reads no goal; the owner question stays at 3g's design if 3g reads none |
| RS1's `TryResolveBinding` half and FC1; carry-forwards 33 and 38 (R-3b-4's offset map); R-3b-11, R-3b-2, S-3b-1 lost | none: 3f adds a class map beside 3b's maps and changes none of them |
| item B (the prediction premise) | applied here (section 9 reads the e-class populations); discharged at 3g's close |
| the DeferralPopulationTests coverage gap | none: 3f routes no name through `inferredFunctionName` (3.1) |

**Not at 3f** (stated, not taken): R-3d-2, R-3d-3 (commits 4-9), R-3d-5 (139a, commit 10), R-3d-6, R-3d-8 (commit 10;
Q-155-106 contingent and reserved), R-3c-2, R-3c-4, R-3c-5, and M-1's lib refusal (the next v13 change, (lxxxix)(5)).

### 5.3 Records

R4 (the records commit after 3g, (lxxiii)(1)) names R-3f-1..R-3f-7 with their reach, 3.9's lines L1-L7 and A1 as
the owner lists them, and Q-155-116/117's answers. Nothing else is recorded by 3f.

### 5.4 The four scan shapes, rescanned ((lxxiii)(7)) [scan + code]

**Mechanisms** [code at o3e]: CI-11 (`delete arguments`, VisitUnaryExpression L67-L80): not touched. CI-12 (Script
Annex B alias and `ArgumentsChain`'s program-root guard; Resolutions L626-L700, ModelFacts L685-L697, VisitProgram):
not touched. CI-13 (the eval-shadow boundary, CreateFunction L357-L363, `TryResolveEvalShadow` VisitIdentifier L33ff):
the boundary and the name test are unchanged; 3f's ShadowAssign hunk wraps the written value only. CI-14 (the chain
ending Partial at an arrow's eval shadow of `arguments`; `ArgumentsChain`, VisitBlock L43, VisitCallExpression L793):
unchanged; the arguments route's write (L198-L201 -> ShadowAssign) gets the same value wrapper.

**Population cross** (`work/design/cross_ci_3f.py` over the RB-20 tests reader's and fixer's class files, read only,
and this stage's `scan-out/*-hits.tsv`; output `scan-out/cross-ci-3f.txt`): snippets-d-82 CI14 9, other CI 0, 3f reach
1 (`3b-15-outer-with-function-eval-arguments`, WITH_VAR); b1probes-86 CI 0, reach 1 (`rs2-arrow-param-eval-arguments`,
EVI_VAR); bundle CI 0, reach 3 (V039, V041, V042); vectors CI 0, reach 4 (`ne1/0019`-`0021`, `syntax/lexical/asi/0005`,
EVDG); e populations CI 0, reach 0. **Overlap 0.** SHADOW_ASG and UNDECL_LOG: 0 on every gated input. The review's
classes (3.9: FORCONST and FORHEAD, STATICNAME, the scalar-local classes, a direct eval in a function) reach no
name-reading gated input, so the overlap stays 0 [review scans; `work/fix/evfn-superset.txt`]. The gated stage's paper
check repeats the rescan against the candidate's diff [open].

## 6. Step c: the timing test and 90a's end

[code + RECORDED] `DeclarationDenseSourceTests.ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount` (500 and 2,000
`function f<i>(){return <i>;}` lines, three samples each, bound `wide < baseline * 8.0`): no named-evaluation site.
**What 3f changes per compile** [inference]: two dictionary reads per function in `MapFunctionFacts` and one pass over
the model's scopes for the class map (no class in the fixture); per declarator or identifier assignment one type test
and at most one lookup. Linear. **Forbidden** [S]: a scan of the model's scopes or functions per site; a per-site walk.

**History** [RECORDED, the eleven files `b1/{c1,c1-taking1-111a,c1a,c2r,c3a,c3a-r,c3b-r,c3b-g,c3c-g,c3d-g,c3e-g}/c/timing.txt`,
each read at its first outcome line]: 4 of 11 redo first takings failed and passed the 35c rerun (`c1-taking1`
8.1x, `c3a-r` 8.3x, `c3c-g` 9.4x, `c3e-g` 9.2x, 5068/554 ms, rerun 17.51 s), and one reference taking
(`ref-c-takings-107a` taking 2, 9.4x). **Prediction**: no step-c test moves (the name tests in 7.3); the timing test
passes its first taking with probability about 2 in 3, independent of a linear 3f [inference]. **No leniency**:
`STEPC_OWNER_IDS` holds 3c and 3e only (lib-v13.sh L348-L362; `stepc_owner` refuses another id, L393), so a 3f
timing-only fail-then-pass stops after the 35c rerun, as does a both-failed taking.

**The stop question, pre-drafted from Q-155-115** (section 12) **in the on-stop form (recommended)**, re-drafted by the
gated stage with its figures. Continuing then needs a v13 fix that adds a **3f row to the per-commit owner table**
(`stepc_owner_row 3f <answer> <dated text> <its sha256> <prior list> <fix> <ruling>`, lib L351-L362; a new list and
MANIFEST; self-test cases as fix 13's 9y) and a carry of 3f's a-c under the list they were taken with (fix 13's
form). That row is **drafted, never decided** here: a new stepc_owner row is owner-reserved. **Up front** (not
recommended): asked before 3f's first gated step, so the v13 change lands before step a with no carry. The session's
recommendation stays the on-stop form [S]: (lxxxviii) was ruled hours ago ("3f and 3g still stop"), and 3f needs no
other v13 stage before its gated steps into which the route could be folded. *Alternative:* the up-front form for 3f and
3g together (one v13 change, no carry, about 1 in 3 per commit avoided).

## 7. The snippets (DRAFTS; not step inputs)

### 7.1 The set

**No new step-d snippet is needed** [S]: V039, V041 and V042 are the gate's evidence; the 21 `ne1` vectors, V040, V043,
V044, V045 and the e-class-neg name rows are its guards. `snippets-3f/` holds **17 drafts** (`work/design/gen_snippets3f.py`;
`MANIFEST.sha256`; 3f-14 to 3f-17 added at review for 3.9's L6, L4, L3 and A1, 3f-05 re-classed DIAG) for Q-155-118's
diag runs only; each prints one line `<name> => <value>`.

### 7.2 Answers (node v22.23.5 equal on 17 of 17: `work/design/node-answers-3f-r2.tsv`, whose first 13 rows equal the designer's `node-answers-3f.tsv` byte for byte; table `predictions-3f.tsv`)

| Draft | Class | node | o3e (predicted) | 3f (predicted) | 3f against o3e / `$REF` |
|---|---|---|---|---|---|
| 3f-01-indirect-var-kinds | DECISIVE | `f1,g1,h1,i1` | `,,,` | `f1,g1,h1,i1` | toward (both) |
| 3f-02-indirect-logical | DECISIVE | `b1,c1,d1` | `,,` | `b1,c1,d1` | toward |
| 3f-03-with-var | DECISIVE | `f3|undefined` | `|undefined` (medium) | `f3|undefined` | toward |
| 3f-04-dynamic-logical | DECISIVE | `a4|u4` | `|` (medium) | `a4|u4` | toward |
| 3f-05-eval-shadow | DIAG (was EXPECT) | `h5|h6` | `h5|h6` (medium; the base run decides) | `h5|h6` | unchanged, or toward if o3e's forwarded write does not infer (3.9 L7) |
| 3f-06-unchanged-sites | EXPECT | `,l7,e7,w7,` | same | same | unchanged |
| 3f-07-k7-paren-destructuring | EXPECT | `|` | `a8|t8` | `a8|t8` | unchanged (away from node, kept: R-3f-1) |
| 3f-08-k7-jsc238 | EXPECT | `C9|D9|function` | same | same | unchanged |
| 3f-09-class-name-before-statics | EXPECT | `C10|k|k1|D10` | `|||D10` | `|||D10` | unchanged (away, kept: R-3f-2) |
| 3f-10-store-inference | DIAG | `||` | [open] | = o3e | unchanged (R-3f-4) |
| 3f-11-object-and-fields | EXPECT | `m,n,x1,[d],get g,,__proto__,#m,f,__proto__` | same | same | unchanged |
| 3f-12-literal-keys | DIAG | `1000,16,0.5,1000,10,16` | [open] | = o3e | unchanged (R-3f-3) |
| 3f-13-direct-eval-global | EXPECT | `f14|a14` | same | same | unchanged |
| 3f-14-for-head-temps | DIAG | `f15|C15/C15|D15` | [open: a loop temporary's name, medium-high] | `f15|C15/C15|D15` | toward (3.9 L6) |
| 3f-15-function-locals | DECISIVE | `f16,g16,a16|b16|e16|c16` | `,,||e16|c16` (high) | `f16,g16,a16|b16|e16|c16` | toward (3.9 L4; `e16`, `c16` guards) |
| 3f-16-direct-eval-in-function | DIAG | `f17|a17` | [open: `|a17` or `f17|a17`] | `f17|a17` | toward where o3e gives `""` (3.9 L3) |
| 3f-17-static-name-field | DECISIVE | `["",""]|0|object` | `["",""]|1|object` (medium) | `["a18",""]|2|object` | **away** (3.9 A1, R-3f-7) |

**Counts**: 6 DECISIVE (01-04 and 15 toward, 17 away), 6 EXPECT (06, 07, 08, 09, 11, 13), 5 DIAG (05, 10,
12, 14, 16). **Reading rule for the diag runs** [S; added at review, feasibility nit]: `predictions-3f.tsv` (columns
"predicted o3e" and "predicted 3f") is the expected-rows file of `c3f-diag-1` (o3e's build) and `c3f-diag-2` (the
candidate); a base answer that differs from the inferred o3e column is recorded and read, and it is a design revision
only if it changes what diag-2 must show; a candidate answer that differs from the 3f column on a DECISIVE or EXPECT
row is a design revision before any gated step.

`$REF`'s column equals o3e's on every draft [code + inference: `$REF` is built at `783e5759`
(`WORK_BASE_RULE=ref-783e5759`, `c3e-g/d/env.txt` L13); `git diff 783e5759 9c7a5dda` over the compiler folder and
`R/JSVariable.cs` adds one naming line, CreateAssignment's `arguments`-route clear (L724, commit 3a's RS2 route), which
no draft reaches, and changes no other naming call]. **A diag run is needed only if the owner wants the
o3e column and the listed changes confirmed before the gated steps**: at diag budget 0 it is Q-155-118 (in the form of
Q-155-100/135a, 138a, 144a). A DECISIVE or EXPECT row's different answer is a design revision before any gated step.

### 7.3 The existing step inputs at 3f's step d (94a) [scan + oracle]

`scan3f.js` over every gated population (`scan-out/*-summary.json`): **snippets-d-82** reach 1
(`3b-15-outer-with-function-eval-arguments`: `with (o) { var f = function () {...} }` with `o = { arguments: 1 }`: the
object lacks `f`, so the store is the Script's `JSVariable`, named at o3e; the output prints `f()` and `g()`, no name:
unchanged); **b1probes-86** reach 1 (`rs2-arrow-param-eval-arguments`: an indirect-eval root `var f = (...) => ...`;
3f names `f`, the output `"param|undefined"` reads no name: unchanged, MATCH); **bundle** reach 3 (V039, V041, V042:
the moves); **vectors** (111,409 scripts, 106,545 parsed) reach 4 (`ne1/0019`-`0021` and `syntax/lexical/asi/0005`,
direct eval at the Script's top level: match at 3e and named there already; `asi/0005` reads `a`, value 2, no name);
**e populations** reach 0. Inputs with a name read and a reach class: bundle 3 (the moves), vectors 3 (`ne1/0019`-`0021`,
match), every other population 0. Step-c sources (`work/design/stepc-greps-o3e.txt`): `Issue763Tests` L142 (Script
`??=` on a `var`, `JSVariable`) and `Issue847Tests` L86-L92 (`let`, parenthesised and not) only; each unchanged. The
117 bundle probes the scanner cannot parse are early-error probes (every one `THROWS (template) SyntaxError` at 3e),
not evaluated. **The review's classes** (3.9; scans by the model-soundness and predictions lenses under
`work/review-*`, and `work/fix/evfn-superset.txt`): FORCONST, FORHEAD and STATICNAME 0 everywhere; the scalar-local
classes (SC_VAR, SC_LOG: a definition stored by a declarator or logical assignment into a function's non-captured `var`
or parameter) in 8 snippets-d-82 inputs (2 read a name, both `e.constructor.name` of a built-in error: `s12-blockargs`
L8, `s12-function-kinds` L10), 2 b1probes-86 probes (`blockargs-arrow-*-after`, `var g = (...) => ...`, outputs
`typeof arguments + '|' + arguments()`, no name), 1 e-class-neg file (`nested-indirect-eval-contains-arguments.js`, no
name read), 0 in the bundle and vectors; a direct eval in a function with a definition and a name read: 0 units. So
the gated predictions of section 9 stand.

### 7.4 The development checks (candidate stage) [S; added at review, records and feasibility lenses]

- **D1** (`b1/dev/c3f-dev1`, development budget <=3): `B1_DEV_SNIPPETS` `snippets-d-82` read under the existing 3e
  D1 expected file `b1/c3e/expected-snippets-3e-dev.tsv` (`d35b286c`, cont list L5205), reused unchanged under the
  recommended answers because section 9 predicts all 82 snippets unmoved from 3e (no new expected file); the step-d
  probe bundle; and `b1probes-86` with `--commit-id 3f` and `--b1ref-list "$(lib-v13.sh b1ref-list-for 3f)"` (140a's
  list, 8). **CLEAN** needs every DECISIVE and EXPECT row EQUAL, 86 MATCH, 0 exception lines and 0 build warnings.
- **devcmp** (`devcmp-v13.py` against `b1/dev/c3e-dev1`) predicted: every `snippets/*.out.txt` EQUAL;
  `probes-b1.txt` and `probes-b1/answers.tsv` EQUAL (devcmp's substitution (2) reads the folder line);
  `probes-bundle/answers.tsv` and `probes-bundle/transcript.txt` DIFFERENT, on V039 `"f"`, V041 `"a"` and V042 `"x"`
  only; `program.js` files EQUAL [inference, feasibility lens; c3e-dev1's own devcmp against c3d-dev1,
  `b1/dev/c3e-dev1-devcmp-c3d-dev1.txt`, shows the files devcmp compares]. Any other difference is a design revision
  before any gated step.
- **D2, D3** only after a revision; not clean after the third is DEVSTOP_Q, numbered from NEXT_Q then.
- **The 17 drafts** run only under Q-155-118's answer (diag budget 0 otherwise).

## 8. B-1 probes

**None proposed** [S]. A new B-1 probe of an off-gate form (e.g. 3f-03's) would be read against its manifest (99a) and
would need a v13 list change and a new probe set; 3f's listed changes are the owner's under Q-155-116, and a probe is
offered there only as option 3's route. **The 86 probes are predicted at their 3e readings** (86 MATCH;
`rs2-arrow-param-eval-arguments` traced in 7.3). **The B1REF route applies to 3f unchanged** [code: lib L420-L470]:
`b1ref-list-for 3f` prints 140a's list (3f follows `B1REF_EXT_FROM=3e` in `B1REF_COMMIT_ORDER`), and
[RECORDED, `spec-v13.md` L771 for the order's value, which `config-v13.sh` holds and lib L432-L442 iterates;
corrected at review, predictions nit]; `b1ref-ext-check 3f` reads the cont-list time against the first launch of a
commit after o3d, which is 3e's
(2026-12-16T15:46:57Z, `b1/c3e/b1ref-ext-check-3e.txt`), before any 3f launch; both list rows (`ff2-arrow-destructured 3e *
manifest`, `blockargs-arrow-non-simple-after 3a * manifest`) read 3f against the manifest. M-1's refusal
(`b1ref_ext_first` printing nothing when the base is not in `$REPO`) does not bite (o3d is o3e's parent); it stays with
the next v13 change ((lxxxix)(5)).

## 9. Predictions per step

Against 3e (A3_PREV `b1/c3e-g`, label map `c -> c-35c`) and against `$REF`; PREV_RULE admitted-and-predicted, the
allow file of section 10 filed before c3f-a. Under **Q-155-116 option 1** (recommended); option 2 changes no gated row,
and no 3.9 line beyond L1/L2 reaches a gated row. **The e populations' terser rows** [inference, high; design-3e L735's
premise carried, added at review, predictions lens]: each e population's rows are half `|original`, half `|terser`
(694 = 2 x 347, 2102 = 2 x 1051, 5924 = 2 x 2962; `b1/c3e-g/e-*/rows.tsv`); the terser run (spec-v13.md L848-L850,
`--minifier terser`) passes the tests through terser with compress off (design-3e L735; addendum c1 L255), so the
minified bodies run as Scripts with no `eval`, `with` or logical-assignment form introduced and no function wrapper
added, and any renaming touches local bindings only, which reads no definition's name where the original reads none;
the terser rows' reach is therefore the original files' reach, 0 (the minified bodies are not on disk and were not
read).

| Step | Against 3e | Against `$REF` (SUMMARY) | Why |
|---|---|---|---|
| **a** (P, K) | equal row for row | `stop=0 note=1374 rows=213926` (3e's) | no parser change; K compiles every accepted input: the only new failure mode is the class map's throw on a missing class (risk 2) |
| **b** | equal row for row; prepared hash unchanged | `stop=0 note=700 rows=107196` | no bridge, AST or ForLoopPreparation change; the closure-sensitive class tests (233 rows) hold named function expressions (`Issue814NamedFunctionExpressionEvalTests`, model none, clear as today) |
| **c** | equal to 3e's c-35c row for row | `stop=0 note=0 rows=7552` if the timing test passes its first taking | name tests `Issue709/711/725/747/763/845Function/847Tests`: Script, function and lexical `JSVariable` stores, parenthesised targets, catch destructuring and parameter defaults (unchanged families); no step-c test reads a name in indirect-eval code or through `with` [scan: `stepc-greps-o3e.txt`]. Timing: section 6 (fail-then-pass about 1/3, stops) |
| **d** | **3 probe moves**, each a NOTE allowed by the allow file | `stop=0 note=200 rows=111716` | 194 NOTE lines against `$REF` as at 3e, plus V039, V041, V042 (admit L2260-L2262): 197; plus 3 against 3e: **200**. The 7 rows 3e moved against 3d no longer move against 3e. INFO **97** (86 MATCH, the 11 reference moves; 3e's one move against 3d, `ff2-arrow-destructured`, no longer moves). Vectors `ne1/0001`-`0021` match; V040 `""`, V043 `""`, V044 `"#m"`, V045 `"k"` unchanged; 82 snippets and 86 B-1 probes unchanged |
| **e-eval-neg** | equal row for row | `stop=0 note=0 rows=694` (660 passed, 34 skipped) | reach 0 [scan] |
| **e-annexb-neg** | equal row for row | `stop=0 note=0 rows=2102` (4 failed as at 3e) | reach 0; the 42 name readers are built-in `.name` tests |
| **e-class-neg** | equal row for row | `stop=0 note=0 rows=5924` (33 failed as at 3e) | reach 0; KJSC 2 (`intercalated-static-non-static-computed-fields.js`, `static-field-declaration.js`: declarators, unchanged); `class-name-static-initializer-{anonymous,decl,expr}.js` stay passed, `-default-export.js|original` stays **failed** (R-3f-2, CreateClass and Module.cs unchanged) |

**Any other move, at any step, stops** (131a; K7; 98a). A predicted move that does not happen leaves an unused allow
row (no stop). If V039, V041 or V042 reads other than predicted, it is a stop against `$REF` (`exact:` admission) and
against 3e.

## 10. The allow file under 98a (against 3e)

`rb24/allow-prev-3f.draft.tsv` (3 rows; form checked by `work/design/check_allow_form.py`: 5 fields, step `d`, a `d|`
key, previous answer = `c3e-g/d/rows.tsv`, new answer = admit's `exact:`):

| Step | Key | 3e (rows.tsv) | 3f | admit | node |
|---|---|---|---|---|---|
| d | `d|probe|V039-NE1` | `""` (L242) | `"f"` | L2260 | `"f"` |
| d | `d|probe|V041-NE1` | `""` (L244) | `"a"` | L2261 | `"a"` |
| d | `d|probe|V042-NE1` | `""` (L245) | `"x"` | L2262 | `"x"` |

**Filing (fix 12's route, reused)**: at 3f's gated stage, before c3f-a, write `b1/c3f-g/allow-prev.txt` (a header
naming this design's reviewed sha256 and A3_PREV `b1/c3e-g`, as 3e's), list the copy with HASHCHECK pairs, and give
`A3_ALLOW` that copy: a cont-list filing listed by the commit's first launch into `b1/c3f-g` (run-step-v13.sh
L165-L172), **not a v13 list change**. **Which bytes must stay equal** [S; added at review, feasibility nit]:
`load_allow` (check-step-v13.py L574-L602) and `prev_judge` (L1000-L1018) match on fields 1-4 only and need field 5
non-empty; so fields 1-4 of the three data rows stay byte-equal to `allow-prev-3f.draft.tsv` (checked field by field,
`cut -f1-4` of both compared by `cmp`), while the header and field 5 may name the reviewed design's sha and the
owner's Q-155-116 answer (3e's filing did the same: its header reads "fields 1-4 unchanged, field 5 naming the answer
and the admission row"). Field 5's section numbers (3.1, 3.2, 3.3, 9) are unchanged by the review.

**v13 changes 3f needs**: **none** under the recommended answers (no admit row: V039/V041/V042 are admitted; no
snippet; no B-1 probe; no B1REF change; 3f is in `B1REF_COMMIT_ORDER`; no docs hop). **Contingent**: Q-155-115 option
1 or 2 (a stepc_owner row, a dated text, a new list and MANIFEST: drafted, never decided); Q-155-117 option 2 (an e-path
admission: a change to what step e compares, owner-reserved).

## 11. The commit message (draft)

```text
SJL-15: name anonymous functions and classes from the model (SJL-15.5 commit 3f)

The lowering reads the shared model's named-evaluation answers (row NE1) in place of
its own test for where a name is passed:

- A var, let or const declarator, and an assignment or logical assignment to a name,
  pass the model's name to an anonymous function, arrow or class explicitly, so that
  the name no longer depends on the binding the value is stored into: a top-level var
  in indirect-eval code or in a direct eval inside a function, a function's plain local
  or parameter, a name held by a with object or the global object, and a for-loop
  head's binding now name the function as the specification does.
- Object-literal values and class fields are named where the model says a name is
  passed, by the property key as before; methods and accessors keep their own names.
- The class name an anonymous class takes before its static elements comes from the
  model at a declarator, as before.

Listed answer changes: <the forms the owner's answer lists, each toward the
specification>, and one away from it: an anonymous class whose static name field is
an empty string now takes the binding's name where it is stored outside a plain
variable, and an object-valued static name field is converted to a string once more.
Left as they are: a destructuring default's own naming rule, the class name before
static elements at other sites, literal-key name strings and the module default
export's naming (for the commit that lowers functions and classes on the shared tree);
names a binding store gives outside named evaluation.

<the two attribution trailers, exact, last: inserted only into the message file written at commit time ($TRAILERS_FILE), which the message check reads>
```

The message names no residual label, step label or file:line (greps). Under Q-155-116 option 2 the first bullet's last
clause drops "a name held by a with object or the global object" (3.9 L5). The listed forms are 3.9's L1-L7 and A1,
written as the owner's answer takes them (corrected at review: the scalar locals, the direct eval in a function, the
for-loop heads and the static-name exception were missing).

## 12. Owner-reserved points (drafted questions; nothing asked)

Numbered from NEXT_Q `Q-155-115` (Q-155-106 stays reserved); each at most 1,000 characters (`work/design/qlen.py`,
byte-equal to rb17's), headers at most 12 characters, option labels at most five words, recommended first.
**Not drafted as questions** [S]: one commit (3.0); no new B-1 probe (8); the class map keyed by the end (3.1);
R-3f-4, R-3f-5, R-3f-6 (recorded, reach 0 or outside the folder); R-3f-7 (outside the folder; its one answer change
is listed inside Q-155-116); the B1REF route (8); the reading of the re-plan's four sites (3.0; named to the owner
inside Q-155-117). NEXT_Q after these: **Q-155-119** (unchanged at review: no new question was needed).

### Q-155-115 (contingent; pre-drafted under (lxxiii)(5)): a timing-only step-c stop at 3f

**On-stop form** (recommended; `<...>` from `check-step.txt` and `timing.txt`). **Header:** `3f step c`. **Blocks:**
3f's step d.

> Q-155-115 (SJL-15.5, commit 3f, step c). The timing test (2,000 vs 500 top-level functions, bound 8.0x) failed at
> 3f's step c, <ratio>x (<wide> ms vs <base> ms); its same-binary 35c rerun passed in <duration>. Your answers 136a
> and 147a were for 3c and 3e only, and the ruling after 147a keeps 90a's end for 3f and 3g, so the stage stopped. 3f
> adds two lookups per function in one existing pass and one pass over the scopes; per declarator or assignment at
> most one lookup; the test has no named-evaluation site. History: 4 of 11 first takings of the redo's commits failed
> (8.1x to 9.4x) and passed their rerun. Every other step-c test passed as at 3e. How should this taking be read?

1. **"Host timing, continue (Recommended)"**: For 3f only: both takings reported, c maps to c-35c. Before d, a v13 fix adds a 3f row to the per-commit owner table (dated text, prior list) and carries 3f's a-c. Both failing still stops.
2. **"Host timing, 3f and 3g"**: The same, with rows for 3f and 3g in one v13 change.
3. **"Measure first"**: A locked measurement (72a's form) before reading the taking.

The both-failed form asks the same facts with "Measure first (Recommended)", "Retake step c once", "Hold 3f".

**Up-front form** (not recommended). **Blocks:** 3f's first gated step.

> Q-155-115 (SJL-15.5, commit 3f, before its gated steps). 147a gave 3e an owner route for a timing-only step-c
> fail-then-pass; 3f and 3g keep 90a's end. 4 of 11 first takings of the redo's commits failed just above the 8.0x
> bound and passed their rerun. 3f adds only linear work and needs no v13 stage before its steps. A fail-then-pass at
> 3f will stop the stage. Should a v13 change add 3f (and 3g) to the per-commit owner table now?

1. **"Ask on the stop (Recommended)"**: Keep the ruling; ask only if it happens (about 1 in 3).
2. **"Add 3f now"**: A v13 fix adds 3f's row with a dated text before 3f's step a; no carry; both failing still stops.
3. **"Add 3f and 3g now"**: The same for 3f and 3g.

### Q-155-116: 3f's listed answer changes (131a)

**Header:** `3f changes`. **Blocks:** 3f's mk-tree (the declared sites follow the answer). **Ask when:** before the
candidate.

> Q-155-116 (SJL-15.5, commit 3f). Row NE1 reads "Correction ... in indirect-eval code (V039, V041, V042); same
> otherwise", and 131a stops any unlisted answer change. 3f passes the model's name to an anonymous function or class
> wherever today's store leaves it unnamed. Besides the three admitted probes, these move toward the specification's
> name: (1) other var declarators and ||=, &&=, ??= in indirect-eval code, and in a direct eval inside a function;
> (2) the same for a function's plain local var or parameter; (3) a var in with stored to the object, and logical
> assignments to a with or global object's property; (4) a const for-loop head, and a class assigned in a let head's
> test or update (named after a temporary today); (5) an eval shadow's write, if today's does not name. One moves away:
> a class whose static name field is "" takes the name. No gated input holds any (scans); 17 draft snippets do.
> Should 3f take them?

1. **"List all (Recommended)"**: 3f names at every such site; the message and the records commit name each change; gated moves only V039, V041, V042.
2. **"Probes' arms only"**: The declarator and logical arms only: (1), (2), (4), (5) and the away case move with them; (3) keeps "".
3. **"Hold 3f"**: No 3f candidate until the forms are probed (a new B-1 probe set).

### Q-155-117: NE1's leftovers at 3f (the row's "6" half)

**Header:** `NE1 rest`. **Blocks:** R4's wording (option 1 or 3) or 3f's design (option 2). **Ask when:** before the
candidate.

> Q-155-117 (SJL-15.5, commit 3f). Row NE1 puts its '6' half (functions and classes lowered on the shared tree) at
> commit 6. 3f keeps three things the model would change: (1) destructuring defaults keep the compiler's rule, so
> K7's [(a) = function () {}] = [] keeps "a" (specification ""); (2) an anonymous class named anywhere but a
> declarator gets its name after its static elements ran (C = class { static n = this.name } gives ""; export default
> class too: the e-class-neg row class-name-static-initializer-default-export.js, failing at the reference and 3e);
> (3) literal keys keep the compiler's name strings. The re-plan names CreateClass as a 3f site; 3f changes only its
> inputs there (the declarator's name, the field test). Taking (1) or (2) moves K7 or a step-e row, each a stop.
> Where should these go?

1. **"With NE1's commit 6 (Recommended)"**: Recorded with the row's '6' half; the records commit names them with their reach; any move then is listed there.
2. **"Take at 3f"**: 3f's design is revised to read the model there; the K7 move and the step-e row need your admission (a change to what step e compares); a further review.
3. **"Record open for R4"**: No placement; the records commit names them open.

### Q-155-118: running 3f's 17 draft snippets (diag budget 0)

**Header:** `3f diag`. **Blocks:** 3f's first gated step (option 1 or 2). **Ask when:** before the candidate.

> Q-155-118 (SJL-15.5, commit 3f). The diag budget is 0. 3f's 17 draft snippets (node's answers equal on all 17) are
> predicted from code: 6 move by prediction (5 toward the specification: indirect-eval and function-local var and
> logical forms, a var in with, a with or global property's ??=; 1 away: a static name field of ""), 6 stay, and 5
> have a base answer only a run on o3e's build settles (an eval shadow's write, for-loop temporaries, a direct eval in
> a function, binding-store naming, literal keys). No gated input holds these forms. Answers 135a, 138a and 144a gave
> earlier commits diag runs for their drafts. Should 3f have them?

1. **"Diag runs on both (Recommended)"**: Two runs in 128a's form (diag budget two): the drafts on o3e's build and on 3f's candidate, compared row by row; any unpredicted difference is a design revision before any gated step.
2. **"Candidate only"**: One run on 3f's candidate (diag budget one); the base column stays an inference, so the five open base answers stay open.
3. **"No diag run"**: The predictions stay paper; the gated steps follow the candidate's development checks.

## 13. Risks the review should test

1. **The model's "none" equals the shape test's "not a definition" at every clear** (3.2, 3.3): declarators (a named
   function, a comma, a class with a name, a parenthesised definition), `=` to a parenthesised and an unparenthesised
   target, compound operators (no clear today, no name tomorrow), `a = b = f`.
2. **The class map** (3.1): every `AstClassExpression` the sites ask about is held (a `ClassBody` scope per class,
   `DeclarationsWalk.cs` L2416-L2423, model mode only: the model is built for every goal); the end key equals
   `End(@class)`'s end for decorated, parenthesised and nested classes; no two classes share an end; a miss throws
   (step a compiles every corpus input: a throw is a stop).
3. **Explicit names never override** (1, finding 1): `HasPlaceholderName` refuses a value whose own `name` is not
   `""` or not pending (a static `name` member other than `""`, a named class, an already-named function) and reads no
   user getter (`Issue709Tests`). **Corrected at review** (model-soundness lens; R-3f-7): it reads the own `name` data
   property and calls its `ToString` before the pending test, so a static `name` field of `""` on a pending class is
   overridden (3.9 A1, away), and an object-valued static `name` field's `toString` runs, now twice at a `JSVariable`
   store behind a declarator or logical arm (o3e's identifier `=` arms already call it twice).
4. **The logical arms** (3.3): the new arm's evaluation order equals L307-L312's (the right side evaluated only when
   the assignment is performed); the speculative slot form; `AssignIdentifier`'s two `Visit(right)` both wrapped.
5. **ShadowAssign** (3.3): the `=` arm's clear unchanged where the model answers none; the arguments route's write
   (`arguments = function () {}` in a holder) named `"arguments"` where the model says so; the logical arm gets no
   clear.
6. **The object-literal split** (3.4): data entries only read the model; methods, constructors, getters and setters keep
   the shape test and the spill; the `__proto__` paths; class fields static and instance; auto-accessor fields
   (`accessor x = f`, the model names them as fields) reach `ApplyFieldFunctionName` [code; closed at review: instance
   `CreateFunction.cs` L955 before L967-L969's `PrivateFieldAdd`; static `CreateClass.cs` L574 before L587-L588], so
   the gate is value-equal there (3.5).
7. **No inferredFunctionName** (3.1): CreateFunction's retention gate (L68) sees no new value.
8. **CreateClass's value** (3.5): `className` equal to o3e's on every input; 3g's R-3e-5 trace untouched.
9. **K7** (2, 3.6): `[(a) = f] = []`, `({ k: (t) = f } = {})`, JSC-238's forms unchanged (K01-K06).
10. **Predictions** (7, 9): each draft's 3f column; no other step-d row, B-1 probe, vector, step-c test or e row moves;
    d's NOTE 200 and INFO 97; 3.9's list complete (every store that does not name by the source binding).
11. **Step c** (6): no per-site scan.
12. **Comments** (3.0): no residual label or file:line in an added line.

## 14. Changes at review

The RB-24 fixer, 2026-12-17 (stage log `b1/notes/RB-24-actions.log`). The designer's text `cdc3d9be` and package
files are kept under `work/pre-fix-rb24/`. Each finding was checked against the files it names before it was taken
(code at o3e by `git show`/`git grep`, or the `work/o3e-src` copies; the reviewers' scratch under `work/review-*`, read
only). Outcomes: **1 blocking fixed, 12 should-fix fixed, 7 nits answered; no new owner question** (Q-155-115 to
Q-155-118 revised; NEXT_Q stays Q-155-119). The gated predictions of section 9 are unchanged in substance (step d
`stop=0 note=200`, INFO 97; every other step equal to 3e).

| Id | Lens, severity | Finding | Outcome |
|---|---|---|---|
| MS1 | model soundness, should-fix | the for-loop pass's temporaries make the AST site's name differ from the model's (a `const` head; a class in a `let` head's test or update): an unlisted change | **fixed**: 3.1 (no longer "one parent site"), 3.2 (a) and Effect, 3.3 Effect, 3.6's ForLoopPreparation row corrected; 3.9 L6; draft 3f-14 (DIAG); Q-155-116 item (4); message; R4 (5.3). The value-equal alternative (pass the temporary's name) is recorded as not taken in 3.9 |
| MS2 | model soundness, should-fix | `HasPlaceholderName` and a static `name` field of `""` or an object: an away move and extra `toString` calls | **fixed**: R-3f-7 (5.1); 3.9 A1; draft 3f-17 (DECISIVE, away); Q-155-116 names the one away move; message; risk 3 corrected; the alternative (wrap only non-`JSVariable` stores) recorded as not taken |
| MS3 | model soundness, nit | risk 6's auto-accessor point can be closed from code | **answered**: traced (instance L955 -> L967-L969; static L574 -> L587-L588), 3.5 and risk 6 |
| PR1 | predictions, **blocking** | a function's non-captured `var` and parameters are plain `JSValue` locals that do not infer: an unlisted family, and 3.3's "function bindings are `JSVariable` stores" was wrong | **fixed**: 3.2 and 3.3 Effect corrected; 3.9 L4; draft 3f-15 (DECISIVE; `e16`, `c16` guards); 7.3 states the SC classes' reach (review scan `scal-summary.json` `2dca7380`: 0 name-reading gated inputs); Q-155-116 item (2) and option 2's text; message. Gated predictions unchanged |
| PR2 | predictions, should-fix | a direct eval inside a function is untraced; 3.2's "(and sloppy direct-eval global)" contradicted 3f-13 | **fixed**: traced (VisitVariableDeclaration L43-L45, VisitProgram L446-L468, DirectEvalSupport L308/L342, JSContext L942-L947); 3.2's parenthetical replaced (Script-level direct eval unchanged, RECORDED); 3.9 L3; draft 3f-16 (DIAG); Q-155-116 item (1); scan `work/fix/evfn-superset.txt` `cccb3f4a` (0 gated units; the 3 vector hits are Script-level `ne1/0019`-`0021`) |
| PR3 | predictions, should-fix | 3f-05's "unchanged" rests on a medium inference whose failure is an unlisted change | **fixed**: 3f-05 re-classed DIAG, direction "unchanged, or toward"; 3.9 L7; Q-155-116 item (5); Q-155-118 names it among the five base answers a run settles, and option 2's text says they stay open |
| PR4 | predictions, should-fix | the e populations' terser rows are not addressed | **fixed**: section 9 carries design-3e L735's premise (compress off; spec-v13.md L848-L850; addendum c1 L255) with the half-and-half counts |
| PR5 | predictions, nit | the B1REF order is cited to lib, which holds no value | **answered**: section 8 cites spec-v13.md L771 |
| RC1 | records, should-fix | CreateClass unchanged is narrower than the re-plan's and (lxxxix)(8)'s four sites, unsaid | **fixed**: 3.0 states the reading (the site met through its two inputs; files differ from the re-plan's four), the session's to rule; Q-155-117 tells the owner |
| RC2 | records, should-fix | no development-check section | **fixed**: 7.4 (with FE1) |
| RC3 | records, should-fix | Q-155-115 said "no per-declaration work", against section 6 | **fixed**: reworded to section 6's facts |
| RC4 | records, should-fix | Q-155-116 does not quote NE1's field 4; 3.2's direct-eval parenthetical | **fixed**: Q-155-116 quotes field 4 and lists the "otherwise" forms; 3.2 fixed (PR2) |
| RC5 | records, should-fix | decision 16 and the log leave out slips; a DEPARTURE written 12.5 minutes late | **fixed**: every slip named recorded late by lib dep (actions-v13.log L25911-L25934; the designer's at L25911, its stage-log lines 10-11 not edited); SESSION-RESPONSE decision 16 widened and its "already written" claim corrected |
| RC6 | records, should-fix | (lxxxix)(6)/(7)'s start records and running-stages not done at the start | **fixed**: done by the fixer before its first cont batch (S-7 `dcf4e431`, DEPARTUREs, CORRECTION, batch 2026-12-17T00:09:26Z, running-stages RB-24 row); a DEPARTURE for the lateness (AL L25962) |
| RC7 | records, nit | static blocks not addressed | **answered**: 3.5 |
| RC8 | records, nit | two `[RECORDED]` tags cite globs | **answered**: section 1 names the eight check-step files; section 6 the eleven timing files |
| FE1 | feasibility, should-fix | no development-check plan | **fixed**: 7.4 (D1 under `b1/c3e/expected-snippets-3e-dev.tsv` `d35b286c` unchanged; devcmp prediction; D2/D3; DEVSTOP_Q) |
| FE2 | feasibility, nit | the drafts have no expected-rows file named | **answered**: 7.2 names `predictions-3f.tsv` and the reading rule |
| FE3 | feasibility, nit | which bytes of the filed allow copy stay equal | **answered**: section 10 (fields 1-4 byte-equal, field-wise compare; header and field 5 may change); the draft's header restated, its rows unchanged |
| FE4 | feasibility, nit | the re-plan's four sites | **answered**: with RC1 (3.0) |

**Package files changed**: `design-3f.md`; `SESSION-RESPONSE-rb24-draft.md` (rewritten whole: the preamble and the
package table; decisions 2, 4, 9, 10, 13, 14, 16 and 17 revised, 18-19 added); `allow-prev-3f.draft.tsv` (header only; the three data rows byte-equal); `snippets-3f/` (3f-14 to 3f-17 added,
the 13 earlier drafts byte-equal, MANIFEST regenerated); `work/design/gen_snippets3f.py` (four drafts, 3f-05's class),
`predictions-3f.tsv`, `node-answers-3f-r2.tsv` (new; node v22.23.5 over the 17); `work/fix/` (the fixer's scripts and
outputs); `MANIFEST.sha256` rebuilt.
