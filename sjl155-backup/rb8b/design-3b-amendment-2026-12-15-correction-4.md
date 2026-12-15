# Dated correction 4 to the RB-8 amendment of design-3b (over correction-3, correction-2 and correction-1)

Written 2026-12-15 (`date -u` read 04:15:09Z before writing) by RB-9's paper writer (SJL-15.5 B-1 redo, stage RB-9,
paper phase before mk-tree, session ruling (lxi)). It is a new file. It is not edited after it is listed in
`rb8b/MANIFEST-c4.sha256`.

Paths are relative to `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/` unless absolute. Line numbers:

- `C3-Lnnn`: correction-3 (`rb8b/design-3b-amendment-2026-12-15-correction-3.md`, `3480d9ca`).
- `C2-Lnnn`: correction-2 (`rb8b/design-3b-amendment-2026-12-15-correction-2.md`, `c3ce5699`).
- `C1-Lnnn`: correction-1 (`rb8/design-3b-amendment-2026-12-15-correction-1.md`, `0b6ca328`).
- `A-Lnnn`: the amendment (`rb8/design-3b-amendment-2026-12-15.md`, `65d67383`).
- `records Lnnn`: `common-rules-1118-reconstructed.md` (`f68c913d`).
- Code lines are at R2 `52425115`. Compiler and engine files were read in RB-8's copies `rb8/read/r2/`, which this
  writer checked equal (`cmp -s`) to the R2 blobs for all 23 files there. Every other file was read by `git show
  52425115:<path>` or `git grep` with `GIT_OPTIONAL_LOCKS=0`. Short names as in C3-L18-24, plus:
  - `CallFrames.cs` = `Broiler.JS/Broiler.JavaScript.Engine/CallFrames.cs`;
  - `EvalShadowBuilder.cs` = `Broiler.JS/Broiler.JavaScript.LinqExpressions/LinqExpressions/EvalShadowBuilder.cs`;
  - `VisitBlock.cs` = `Broiler.JS/Broiler.JavaScript.Compiler/Statements/FastCompiler.VisitBlock.cs`;
  - `VisitTryStatement.cs` = `Broiler.JS/Broiler.JavaScript.Compiler/Statements/FastCompiler.VisitTryStatement.cs`;
  - `VisitFor.cs` = `Broiler.JS/Broiler.JavaScript.Compiler/Statements/FastCompiler.VisitFor.cs`;
  - `BridgeScopes.cs` = `Broiler.JS/Broiler.JavaScript.Parser/Bridge/BridgeScopes.cs`;
  - `AstBlock.cs`, `AstFunctionExpression.cs`, `AstClassStatement.cs` = `Broiler.JS/Broiler.JavaScript.Ast/AstBlock.cs`,
    `.../Ast/Expressions/AstFunctionExpression.cs`, `.../Ast/Statements/AstClassStatement.cs`.

**What governs what.** The amendment and corrections 1 to 3 stay as written. **Where this file differs from
correction-3, correction-2, correction-1 or the amendment, this file governs 3b.** Every passage this file does not
name stands. No hashed file is edited.

**Inputs read** (sums, first 8 hex): records `f68c913d` ((lxi) at L1089, the RB-9 correction-3 record at L1088, (lx) at
L1087); `plan.md` `aa7bd0fb`; correction-3 `3480d9ca` with `rb8b/MANIFEST-c3.sha256` `3d0a6e7a` (3 OK); correction-2
`c3ce5699` with `rb8b/MANIFEST.sha256` `33b4b4a5` (3 OK); `rb8b/scan-sp25/scan-output.txt` `b630456b`;
`rb8b/scan-sp25/probes-bundle-read.txt` `95bb2c51`; the amendment `65d67383`; correction-1 `0b6ca328`;
`rb8/MANIFEST.sha256` `0f79a933` (all OK); `rb2c/design-3b.md` `b78c9cae`; `s155/rb9-wf-output-c3.md` `507b53cd`;
the latest review's three findings as the task carries them.

**Tags** as in the amendment: `[code]` read in the code at R2; `[records]`; `[inference]` not traced to the end; `[S]` a
session point with its recommendation and the alternative not taken.

**Status.** Nothing here is asked, admitted or decided. NEXT_Q stays **Q-155-86**; no new owner question is drafted
(Q-155-91 unused). Nothing ran: no build, mk-tree, launch, compile, dotnet, node or v13 script, no commit, push or fetch.
The commands run on data were read-only (`git show`, `git grep`, `grep -c`, `sha256sum`, `cmp -s`), with output to the
terminal only. `config-v13.sh` was not read in any form. Each finding below was checked against the code at R2 before
it was written; where that check found more than the finding named, the addition is marked **(found in verification)**.

**Review findings and where each is fixed.**

| Finding | Severity | Fixed in |
|---|---|---|
| (B) the scan does not reach lexical, catch or parameter declarations of `arguments`; the open remainder does not name them; the ordinary-code A-10 analogue | should-fix | sections 1 (scan), 2 (gate), 5 (remainder), 6 (predictions and SP-25) |
| (C) the 3b-17 trace's citations | nit | section 3 |
| (B) `NamesArguments`' recursion and the null `Key` | nit | section 1.2 |

## 1. The scan: every binding declaration of `arguments` sets `Found` ((lxi)(1)) [code; S]

### 1.1 What correction-3 misses (the review's finding, checked) [code]

C3-L136-137 says the scan takes the plan from eval code that "writes, updates, deletes or declares `arguments` outside a
non-arrow function". But declarations reach `Found` only through rule (i) (C2-L146-150: a `var` in
`jScript.HoistingScope`, or a function statement named `arguments`). C3's `VisitVariableDeclarator` (C3-L100) and
`VisitTryStatement` (C3-L103) only visit their fields, so a declarator's `Identifier` or a `CatchParam` named
`arguments` is visited as a leaf (`AstReduce.VisitIdentifier` is the identity, `AstVisitor.cs` L400) and sets nothing.
So `{ let arguments = 7; eval('arguments') }`, `try { throw 7 } catch (arguments) { eval('arguments') }`, `for (let
arguments of xs) ...` and `((arguments) => eval('arguments'))(7)` as eval code under a plan take the plan. C3-L119-121's
"conservative choices" count such shadows only when they are written. The finding holds.

### 1.2 The scan as corrected (replaces C3-L97-117's rows for these hooks and C3-L108-117's helper) [S: SP-37]

The class keeps its name and place (`EvalArgumentsWriteScan`, `FastCompiler.cs`, run once after
`ForLoopPreparation.Prepare` at L205 and before the prologue locals, only when `isDirectEvalCompilation`; C3-L92-95). Its
`Found` now means "writes, updates, deletes **or binds** `arguments` outside a non-arrow function". Changed or added
overrides:

| Override | What it does now | Reaches |
|---|---|---|
| `VisitVariableDeclarator` | `NamesArguments(Identifier)`: `Found`. Then `Visit(Identifier)` and `Visit(Init)` as C3-L100 | `var`, `let`, `const` and `using` declarators (`VisitVariableDeclaration`, `AstVisitor.cs` L541); for-loop heads (`AstForStatement.Init`, L384; `AstForInStatement`/`AstForOfStatement.Init`, L368, L376); switch-case declarations (through `VisitCase`, C3-L101); **arrow parameters** (`VisitFunctionExpression`, L392: the bridge builds them as declarators, `BridgeTreeBuilder.Functions.cs` L64-71, a rest parameter as an `AstSpreadElement` `Identifier`) |
| `VisitTryStatement` | `NamesArguments(CatchParam)` when not null: `Found`. Then `Visit(CatchParam)` (its defaults) and `base.VisitTryStatement` as C3-L103 | `catch (arguments)` and a destructured catch parameter (`VisitTryStatement.cs` L54-104 compiles both forms) |
| `VisitClassStatement` (new) | an `Identifier` (`AstClassStatement.cs` L11) named `arguments`: `Found`. Then `base` (`AstVisitor.cs` L317-324) | a class declaration or class expression named `arguments`. This is a guard only: class code is strict, where `arguments` is not a binding name, so such source is an early error [inference] |
| `VisitFunctionExpression` | unchanged (C3-L99): a function statement named `arguments` sets `Found` (rule (i)); a non-arrow function is returned unvisited; an arrow goes to `base`, whose `Params` reach the declarator hook above | function-declaration names; a non-arrow function's own parameters and body stay unscanned (they bind their own `arguments`) |

Rule (i)'s `HoistingScope` test stays; the declarator test now also catches a `var arguments`, so the two overlap
harmlessly.

**`NamesArguments(AstNode target)`** (replaces C3-L108-117; the review's nit). It is **recursive**:

- `AstIdentifier`: its name is `arguments`;
- `AstArrayPattern`: `NamesArguments` of any element (an elision is an `AstEmptyExpression`, false);
- `AstObjectPattern`: for each property, `NamesArguments(Value)`, and, conservatively, a non-computed `Key` that is an
  `AstIdentifier` named `arguments`. **A null `Key`, or a `Key` that is not an `AstIdentifier`, is no key**: the cover
  form's rest is `ObjectProperty(null, target, null, spread: true)` (`BridgeTreeBuilder.Functions.cs` L323), and the
  binding form's rest repeats its `AstSpreadElement` as both `Key` and `Value` (L224-225). A property's `Init` (its
  default) is not a target; the `ObjectProperty` hook scans it for writes;
- `AstSpreadElement`: `NamesArguments(Argument)`;
- `AstBinaryExpression` with `Assign` (a default, in both the binding form, L176-180, and the cover form, L293-297):
  `NamesArguments(Left)`;
- anything else (`AstMemberExpression`, `AstEmptyExpression`, ...): false.

So `[{arguments}] = [o]` (C3-L87) is caught: array element, then object property `Value` (the shorthand's key node,
L330), then the identifier.

**Not taken** (the review's second option): narrowing C3 1.5's wording to "var or function declarations" and recording
the lexical, catch and parameter shapes as open. (lxi)(1) ruled the extension.

### 1.3 What the extension closes [inference]

Under it, any eval program that binds `arguments` outside its non-arrow functions takes no plan, stores none and passes
none on (C2-L177-180 as the mechanism). The review's eval-code shapes all keep 3a's route whole:

- `{ let arguments = 7; eval('arguments') }`: the declarator test sets `Found`; `#evalArgumentsPlan` is null; the inner
  call stands at the eval's top level, so it has no owner and builds no per-call plan (C3 section 3, SP-35); the pass-on
  gives null. The inner read takes `ResolveIdentifier` as at 3a.
- `try { throw 7 } catch (arguments) { eval('arguments') }`: the catch test sets `Found`; the same follows.
- `((arguments) => eval('arguments'))(7)` and `for (let arguments of xs) eval('arguments')`: the declarator test sets
  `Found`; the same follows.

What 3a itself prints for these shapes (the review's "Shadowed overlay subset" question, `VisitCallExpression.cs`
L665-672, `JSContext.cs` L422-430, L1590-1608, L1634-1635) is not traced. It does not need to be: 3b now takes 3a's
route there, so 3b's answer is 3a's, whatever that is.

## 2. A-10's gate: no per-call plan where a binding of `arguments` stands between the call and the owner ((lxi)(2)) [code; S: SP-36]

### 2.1 What correction-1's stop misses (the review's analogue, checked) [code]

C1 2.1 (C1-L104-122) stops a plan only for a **holder cell** between the call and the with. The review's ordinary-code
shape `function f(){ with({arguments:1}) return ((arguments) => eval('arguments'))(7) }` has none: the arrow's parameter
is an ordinary binding of the arrow's scope (`CreateFunction.cs` L276-285 creates every parameter name in the arrow's
`FastFunctionScope` before its body), so a plan is built and reads the with object first (1) where the edition reads the
parameter (7). The finding holds. The same holds for a `let`/`const`/class/block-function binding in a block, a catch
parameter, and a loop head between the call and the owner.

### 2.2 The gate as corrected (replaces A-10's stop clause as C1-L115-117 and C3-L171-175 restated it) [S]

`BuildInheritedArgumentsPlan` (`Expressions/FastCompiler.VisitCallExpression.cs`) makes **one walk** over the compiler's
scope chain, the walk `TryGetBlockScopedArguments` makes (`VisitIdentifier.cs` L505):

```
for (var s = scope.Top; s != null && !ReferenceEquals(s, s.RootScope); s = s.Parent)
```

and builds **no plan** when, at any `s` it visits:

1. **(a binding of the scope)** `s.TryGetOwnVariable("arguments", out var v)` and `v.Variable != null`, and `v` is not an
   eval shadow, or is the scope's holder cell: `!v.IsEvalShadow || ReferenceEquals(v, s.CreatedArguments)`; or
2. **(an arrow's own var, found in verification)** `s.IsFunctionScope`, `s.Function` is an arrow, and its `Body` is an
   `AstBlock` whose `HoistingScope` holds `arguments`.

When the walk ends, `s` is the root of the call's function context. **`s.Function == null` means no owner, and no plan**
(SP-35, C3-L171-175, now this walk's end). Otherwise the owner is `s.Function`, and A-10's offset test (C1-L124-126)
runs as before.

Why each part reads what it reads [code]:

- **The walk's end is the owner.** A block scope copies `RootScope` from its parent (`FastFunctionScope.cs` L630-656); an
  arrow's scope takes the enclosing `RootScope` (`CreateFunction.cs` L117, L124: `previous: IsArrowFunction ? current :
  null`); a non-arrow function's scope and the program or eval root are their own root (L562). So the walk passes the
  call's blocks and arrows and the owner's body blocks, and stops at the owner's parameter scope, or at the root
  (`Function` null, `FastCompiler.cs` L216). This is the owner C3-L163-169 and `EnclosedByOrdinaryFunction`
  (`VisitCallExpression.cs` L636-647) find [inference: the first non-arrow `Function` met outward is the `RootScope`'s,
  by those three constructors].
- **User bindings are in the scopes before the call is compiled.** A block's `HoistingScope` holds its lexical names
  (`BridgeScopes.cs` L18-21), made at block entry before its statements (`VisitBlock.cs` L62-215; L223 visits the
  statements). A catch parameter is made in its own scope before the catch block (`VisitTryStatement.cs` L70-74,
  L94-104). Parameters are made before the body (`CreateFunction.cs` L276-285, L426). A for-in/of head's let names are
  made in a scope pushed before the loop (`VisitFor.cs` L60-69, L174-183); a C-style let/const head in one pushed before
  its `Init` (L473-480). So the stop does not turn on source order, unlike the arrow-boundary shadow C1 2.1 dropped.
- **Eval shadows are skipped, holder cells are not.** `ArgumentsChain` makes arrow-boundary shadows of `arguments` only
  when an `arguments` reference is compiled (`Resolutions.cs` L489-492, C1-L109-113), so testing them would make the gate
  order-dependent; part 1 skips them (`IsEvalShadow`, `FastFunctionScope.cs` L1066). A holder cell is also an eval
  shadow (L1127), or reuses one (L1116-1117), and is made at body-block entry (`VisitBlock.cs` L41); it is told apart
  by `CreatedArguments` (L1079). A user binding is never replaced by a shadow: the chain stops at the first own
  `arguments` and makes shadows only at the boundaries it crossed before it (`Resolutions.cs` L446-493).
- **An arrow's `var arguments` is not in the arrow's scopes (found in verification).** For a block whose `RootScope`
  function is a non-arrow function, a hoisted `var arguments` goes to that function's binding (`VisitBlock.cs` L82-108,
  `MaterializeArgumentsBinding`, `VisitIdentifier.cs` L522-565). An arrow's body block has the enclosing function's
  `RootScope`, so the arrow's own `var arguments` lands on the owner's root, outside the walk. Part 2 reads it from the
  arrow's AST instead: an arrow's body block carries the arrow's `var` and lexical names, from every nested block
  (`BridgeTreeBuilder.Functions.cs` L105-115, `BridgeScopes.cs` L18-21). An expression-bodied arrow
  (`BridgeTreeBuilder.Functions.cs` L80-84) declares nothing.
- **The owner's own bindings are not tested.** A parameter or `var` named `arguments` of the owner stands at the owner's
  root or is the owner's own binding, which A-11's fallback (`ResolveIdentifierWithoutWithScopes`) reads after the with
  objects, as eval code does at 3a (A-11). A body-level `let`/`const`, or a non-simple-parameter body `var arguments`
  (`VisitBlock.cs` L98-102), stands in the owner's body block, which the walk visits, so it stops the plan.

**Extent** [S]: the holder-cell stop now reaches out to the owner, not only "out to that with" (C1-L115-116). Between the
with and the owner it can only take plans away. C2 4.3 found no holder cell in any plan candidate (CI-18's row, 0).

**It is decided inside the declared paths** [code]: the walk is new code in `VisitCallExpression.cs` (declared). It reads
public members of `FastFunctionScope` (`TryGetOwnVariable` L1010, `RootScope` L555, `CreatedArguments` L1079,
`IsEvalShadow` L179, `Variable` L136, `IsFunctionScope` L894, `Function` L318) and `Parent`, which the compiler already
reads (`VisitIdentifier.cs` L505, `VisitCallExpression.cs` L638), and the public AST fields `AstFunctionExpression.Body`
(`AstFunctionExpression.cs` L18) and `AstBlock.HoistingScope` (`AstBlock.cs` L14). `FastFunctionScope.cs` is not
changed. So (lxi)(2)'s fallback (recording the shape as R-3b-14's) is **not needed**, and is not taken.

**Not taken**: (a) reusing `TryGetBlockScopedArguments` as it stands: it returns arrow-boundary eval shadows too, so the
gate would be order-dependent (C1 2.1); (b) testing only the three kinds (lxi) names (arrow parameter, lexical block,
catch): it misses an arrow's own `var arguments` (part 2); (c) recording the shapes as R-3b-14's (the (lxi)(2) fallback,
not needed).

### 2.3 The design-check lines (replace C3-L127-132 and C3-L186-187) [S]

The design check before mk-tree confirms:

- the scan descends every `AstReduce` identity hook (`VisitVariableDeclarator`, `VisitCase`, `VisitObjectProperty`,
  every field) and `AstTryStatement.CatchParam`; an arrow's `Params` reach the declarator hook; no override returns
  null (C3-L127-132, kept);
- the declarator hook tests `NamesArguments(Identifier)`, the try hook `NamesArguments(CatchParam)`, the class hook its
  `Identifier`, each setting `Found` (1.2);
- `NamesArguments` is recursive over elements, `Value`s, spread arguments and default left sides; a null or
  non-identifier `Key` is no key; it is used for targets, not `IdentifierNameCollector` (1.2);
- for-in/of reads `Init`, never `Target` (C3 section 2, kept);
- the plan builder's one walk (2.2) stops on an own non-shadow `arguments` or a holder cell, or an arrow whose body's
  `HoistingScope` holds `arguments`; at its end a null `Function` builds no plan.

## 3. The 3b-17 trace's citations (the review's nit; replaces C3-L203-215, steps 3 and 4) [code; inference where marked]

3. **The eval's own var.** `Register` of the eval's `var f` (`JSContext.cs` L1146) passes its own early branches first:
   the global-lexical collision check (L1153-1157: the entry is V1, VisitProgram's binding, not a global lexical
   [inference]; the same run printed `function:2` at 3a, c3a-r L325, and 3b changes no engine file); the frame-binding
   branch (L1161-1165: `TryResolveDirectEvalBinding` answers false, step 4); and the activation branch (L1166-1171:
   `directEvalLocalVarEnvironmentDepth` is 0 for a Script-level eval [inference, as in step 4]). It then finds the
   property (`hasOwnProperty`, L1175, so L1178-1192 is skipped) and an existing entry that is not the same object, so it
   does not replace it (L1198-1200).
4. **The writes.** The eval's copy-out writes the property through the JSContext indexer. The setter's first branch
   (L1433-1437: `TryResolveDirectEvalBinding`, then `SetValue`, then return with no sync) is not taken here:
   - `TryResolveDirectEvalBinding` (L699-743) answers false at its first test (L703-707) only while
     `Frames.AnyDirectEvalBindings` is false. **That flag is sticky**: it is only ever assigned `true` (`CallFrames.cs`
     L428, L438; `git grep` at `52425115` finds no other assignment), so once any frame binding has existed, **the frame
     walk at `JSContext.cs` L718-730 decides**. It visits only the frames on the stack (`Frames.Depth - 1` down to 0,
     L718) and asks each visible frame's own map (L720-721; `CallFrames.cs` L491-500).
   - Frame bindings are registered (`CallFrames.cs` L419-439) at three engine sites, each only under
     `directEvalLocalVarEnvironmentDepth > 0`, a function's local var environment (L1166-1169, L1290-1291, L1359-1360,
     the depth raised by `PushDirectEvalCompilation(usesLocalVarEnvironment: true)`, L942-947), and at the compiled
     `EvalShadowBuilder.Register` (`EvalShadowBuilder.cs` L27-28), which has **two callers**: `CreateFunction.cs` L444 (a
     function's parameter-list eval shadows, on that function's frame) and **`VisitBlock.cs` L221** (a holder's
     `createdArguments`, named `arguments`, on the holder's frame).
   - At 3b-17's writes the frames on the stack are the Script's and the eval's [inference: no function is called before
     the `print` line]. Neither holds a binding of `f`: every binding above is function-local or named `arguments`. So
     the walk answers false whether the flag is set or not, and the setter takes `base[name] = value` and syncs the
     entry (L1439-1441): `V1.Value = fn2`. `DeclareGlobalAnnexBFunction` (L1263 `this[name] = value`) goes through the
     same setter.

Steps 1, 2, 5 and 6 and the result stand (C3-L194-202, L216-225): **3b-17 is predicted unmoved, `function:2`**. The
step-d PREDICTION line, the development expected file's DIAG row with value `function:2`, SP-32's backstop and the
allow draft stand as C3-L227-249 gives them. Q-155-87's Seen (C3-L239-244) and Q-155-90's Seen (C3-L245-248) read
"correction-3's closed trace (section 4, its citations completed by correction-4 section 3)" where they say
"correction-3's closed trace" / "Correction-3's closed trace (section 4)". Nothing else in them changes.

## 4. Text that cites the gate (follows from section 2) [S]

- **SP-9** (C1-L173-175) reads: "gate on offsets (strict start-offset comparison) plus no binding of `arguments` between
  the call and the owner (correction-4 2.2: an own non-shadow binding or a holder cell in a scope the walk visits, or an
  arrow's own `var`/lexical `arguments`); no plan where the walk ends at a null `Function`; fallback
  `ResolveIdentifierWithoutWithScopes(arguments)`; with objects captured at the store and probed by the public members
  of C1 2.2; R-3b-14 recorded". Its not-taken list adds 2.2's (a) to (c).
- **Q-155-88** (A-L499-520, as C1-L181-182 reworded it) changes in two places. Its Seen reads "no binding of
  `arguments` between call and owner (a let, const, class, catch or arrow parameter, an arrow's own var, or a commit-3a
  holder cell; correction-4 2.2)" where it says "no 3a `arguments` binding between call and with". Its Question reads "so
  that any binding of arguments between the call and the function that owns arguments stops the plan" where it says "so
  that a commit-3a binding of arguments between the call and the with stops the plan". Its options, costs and blocks are
  unchanged. It stays "asked only if the session wants it".
- **Risk 5** reads A-10 with 2.2's walk.

## 5. The open remainder after correction-4 (replaces C3-L298-307; SP-31 as ruled in (lx) stands) [inference; S: SP-38]

- **R-3b-15's closed part** (C3-L298-300) now reads: a write, update, delete **or binding declaration** of `arguments`
  in the same eval program as the read, outside every non-arrow function of that program. Section 1 takes no plan
  there, and C3 section 3 shows no per-call plan is built there.
- **A-10's ordinary-code analogue** (C1 2.1's holder-only stop): closed by section 2. A binding of `arguments` between
  a plan call and its owner stops the plan, so the call keeps 3a's route.
- **The open remainder** is unchanged in kind, and now names declarations too:
  - **writes** made under 3a's route that a later read under a plan does not see, across eval programs, and the
    [inference] with-aware write past a captured with (C3-L301-307, unchanged). This is R-3b-15's open remainder.
  - **declarations made at run time by another eval program.** A `var arguments` declared by an earlier eval and read
    by a later eval under the same plan is R-3b-14's own text (A-L236), which is unchanged. An earlier eval's
    `function arguments(){}` declares the same var-scoped binding, so it is read under R-3b-14's text (SP-38) [inference].
  - **No lexical, catch or parameter remainder.** An eval program's own `let`, `const`, `class`, catch or parameter
    bindings stay in that program's own scopes, which no other eval program reads [inference: each eval program runs in
    a new lexical environment]. Inside one program, section 1 sees them at compile time.
- **SP-25's list** (C1-L177-180 with C3-L309-310) adds: **(e)** a lexical, catch, class, loop-head or arrow-parameter
  binding of `arguments`, or an arrow's own `var arguments`, between a plan call and its owner (ordinary code or eval
  code), and the same declared by eval code under a plan. Section 6 gives 0 hits.

**SP-38** [S]: an earlier eval's function declaration named `arguments` is read under R-3b-14's existing text (a
`var arguments` declared at run time), since both make the same var-scoped binding. Not taken: widening R-3b-14's text
(C2's widening was withdrawn by (lx), and the reading changes no mechanism).

## 6. No designed prediction moves (evidence) [code; records]

**The scan side.** `Found` changes only programs that bind `arguments` outside their non-arrow functions, and it only
matters where a plan is stored or passed on. The eval code under a plan in every gated population is the list of C2 4.2,
rows `test262` to snippets, and none binds `arguments`:

| Eval code under a plan | Binds `arguments`? |
|---|---|
| `"'str2' === __10_4_2_1_4"`, `"t"`, `1` (two sites), `'1 + 1'`, `'//c'`, `s` = `'a'`, `'x'` (probe and snippets), `"x"`, `'a'`, `'this'`, `'this.tag'` | no binding of any name |
| `{ function g() ... }` (two sites) | binds `g` |
| `'y => eval("x + y")'` (test262 and its C# twin) | an arrow parameter `y` |
| `'arguments'` (3b-04, 3b-05, 3b-14) | a read only |

So every designed row takes the plan exactly as before: 3b-02 (`'x'`), 3b-14 (`'arguments'`, read), 3b-04 and 3b-05
(read). 3b-08, 3b-15 and 3b-17 store no plan (C2-L195-200, C3 section 4), so the scan cannot reach them.

**The gate side.** The walk of 2.2 matters only at a plan candidate (a direct eval with a with inside its owner). C2's
scan listed all 25 hits (`scan-output.txt`, `HITS 25`; C2 4.1 for its populations; the probes bundle adds 0, C3 section
6). This writer counted the token `arguments` in each hit's source:

| Source | `arguments` tokens |
|---|---|
| the four test262 files (`global-env-rec-with.js` `4dd8f3e5`, `eval-inside-with-is-direct.js` `daa43af2`, `block-scoped-functions-annex-b-eval.js` `e1ce5b7d`, `unscopables-closures.js` `13124cc4`; the pinned tree in `rb2c/work/t262/test262-ccaac100...`) | 0 each |
| parse input `efc208a2...js` at R2 | 0 |
| `Issue828...`, `Issue921...`, `Issue966...`, `Issue968...` test files at R2 | 0 each |
| `CompilerTests.cs` literal L2100-2137 | 0 (the file's 21 lie elsewhere) |
| `Issue975Tests.cs` L132 | 0 (the file's 2 are L55, a comment, and L122, which has no `with`) |
| B-1 probe `rs2-with-direct-eval` (`ref/d/probes-b1/program.js` L144, `b1/inputs/b1probes-86/probes-b1.js` L91) | 0 |
| snippets 3a-22, 3b-02, 3b-03, 3b-13, 3b-16 | 0 outside comments |
| snippets 3b-04, 3b-05, 3b-14 | only the object key `{ arguments: 1 }` and the eval string `'arguments'` |

So no plan candidate holds a binding of `arguments` between the call and the owner, or an arrow with its own `var
arguments`. 3b-14's arrow has an expression body and no parameters (the snippet's L4), so part 2 has nothing to read
and part 1 finds nothing in the arrow's scope. Compiler-made `arguments` variables outside the owner's root arise only
from a user declaration (`VisitBlock.cs` L98-102 from a `var arguments`; `FastCompiler.cs` L697-703 from a function
named `arguments`), from a holder (none, CI-18's row 0), or as eval shadows (skipped) [code]. The new stop therefore
builds no fewer plans on any gated input, and **3b-14 stays `object` -> `number` (`0d996fd7`), 3b-02 stays `afa2b6db`,
3b-04 and 3b-05 stay unmoved**.

**Counts.** C2-L417-422 and the SP-20 PREDICTION line for d (C3-L231-233: `d stop=6 note=183 rows=111716 rc=10`)
stand word for word. The development expected file, the step-d inputs and the allow draft `rb8/allow-prev-3b.tsv`
(`bf149aa4`) are unchanged.

## 7. An observation for the records (found in verification; not 3b's) [code; inference]

`VisitBlock.cs` L82-108 sends a hoisted `var arguments` to the `RootScope` function's binding whenever that function is
not an arrow. An arrow's body block has the enclosing function's `RootScope` (2.2), so an arrow's own `var arguments`
appears to share the enclosing function's `arguments` binding. Then `function f(){ (() => { var arguments = 7 })();
return typeof arguments }` would print `number` where the edition prints `object` [inference, not traced at run time].
This is base code outside 3b's declared paths and outside this paper's scope. It is left to the session for the records;
it is not a stop and not an owner question.

## 8. Session points [S]

Numbers continue 3b's series (C3-L318-319).

| SP | Point | Recommendation | Not taken |
|---|---|---|---|
| SP-36 (new) | A-10's binding stop ((lxi)(2)) | one walk to the owner (2.2): stop on an own non-shadow `arguments` or a holder cell, or an arrow whose body's `HoistingScope` holds `arguments`; a null `Function` at the end builds no plan; the holder stop's extent widened to the owner | reusing `TryGetBlockScopedArguments` (order-dependent); the three named kinds only (misses an arrow's `var`); recording as R-3b-14's shape (not needed: decidable in `VisitCallExpression.cs`) |
| SP-37 (new) | the scan's binding tests ((lxi)(1)) | declarator, catch and class hooks test names by the recursive `NamesArguments` (1.2) | narrowing C3 1.5's wording and recording the shapes open (the review's second option) |
| SP-38 (new) | an eval-made `function arguments(){}` | read under R-3b-14's existing text (5) | widening R-3b-14's text |

SP-31 (as ruled in (lx)), SP-32 (the 3b-17 backstop), SP-33, SP-34 (C3's scan form, now with SP-37's additions) and
SP-35 (now the end of SP-36's walk) stand.

## 9. Owner-reserved points and stops

None is new. No design deviation is found:

- every change of this file lies in `FastCompiler.cs` (the scan's hooks and `NamesArguments`) and
  `Expressions/FastCompiler.VisitCallExpression.cs` (the plan builder's walk), both declared. It reads, and does not
  change, `FastFunctionScope.cs` and the AST. The six declared paths are unchanged, and nothing touches `JSContext`;
- no designed prediction moves (section 6);
- section 7's observation concerns base code and no 3b answer.

So **nothing stops before mk-tree on this paper**. Q-155-86 to Q-155-90 stay drafted. Only Q-155-88's Seen and Question
(section 4) and the trace reference in Q-155-87's and Q-155-90's Seen (section 3) change in wording. NEXT_Q stays
**Q-155-86**; Q-155-91 is unused.

## 10. Log placement, and what this text does not do

- This writer's actions are logged in a new file, `rb8b/RB-9-paper-c4-actions.log`, because the two earlier paper logs
  are listed in `rb8b/MANIFEST.sha256` and `rb8b/MANIFEST-c3.sha256` and are not edited. The log records one departure:
  a forbidden redirect in a read-only command, which wrote no file. The task limits this writer's writes to `rb8b/`, so
  citing the three paper logs in `b1/notes/RB-9-actions.log` is left to the session.
- The new files are listed in a new `rb8b/MANIFEST-c4.sha256`; the earlier manifests are not edited.
- It edits no hashed file and no code. It asks, admits or decides nothing. It changes no step-d input, snippet,
  expected file or allow file.
