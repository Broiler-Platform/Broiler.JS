# Dated correction 3 to the RB-8 amendment of design-3b (over correction-2 and correction-1)

Written 2026-12-15 (`date -u` read 03:55:25Z before writing) by RB-9's paper writer (SJL-15.5 B-1 redo, stage RB-9,
paper phase before mk-tree, session ruling (lx)). It is a new file. It is not edited after it is listed in
`rb8b/MANIFEST-c3.sha256`.

Paths are relative to `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/` unless absolute. Line numbers:

- `C2-Lnnn`: correction-2 (`rb8b/design-3b-amendment-2026-12-15-correction-2.md`, `c3ce5699`).
- `C1-Lnnn`: correction-1 (`rb8/design-3b-amendment-2026-12-15-correction-1.md`, `0b6ca328`).
- `A-Lnnn`: the amendment (`rb8/design-3b-amendment-2026-12-15.md`, `65d67383`).
- `records Lnnn`: `common-rules-1118-reconstructed.md` (`50313dd1`).
- Code lines are at R2 `52425115` (code equal to commit 3a `5f29310f` in the compiler, engine and AST folders: `git
  diff --stat 5f29310f 52425115` over them is empty). Compiler and engine files were read in RB-8's copies `rb8/read/r2/`,
  which this stage checked equal (`cmp -s`) to the R2 blobs for the nine files cited (`FastCompiler.Resolutions.cs`,
  `FastCompiler.ModelFacts.cs`, `JSContext.cs`, `FastFunctionScope.cs`, `FastCompiler.VisitCallExpression.cs`,
  `FastCompiler.cs`, `FastCompiler.VisitUnaryExpression.cs`, `FastCompiler.VisitIdentifier.cs`, `DirectEvalSupport.cs`).
  Every other file was read by `git show 52425115:<path>` with `GIT_OPTIONAL_LOCKS=0`. Short names:
  - `AstVisitor.cs` = `Broiler.JS/Broiler.JavaScript.Ast/AstVisitor.cs` (holds `IdentifierNameCollector` and `AstReduce`);
  - `AstMapVisitor.cs` = `Broiler.JS/Broiler.JavaScript.Ast/AstMapVisitor.cs`;
  - `FreeNameScan.cs` = `Broiler.JS/Broiler.JavaScript.Compiler/Declarations/FreeNameScan.cs`;
  - `CreateFunction.cs` = `Broiler.JS/Broiler.JavaScript.Compiler/Declarations/FastCompiler.CreateFunction.cs`;
  - `VisitObjectLiteral.cs` = `Broiler.JS/Broiler.JavaScript.Compiler/Expressions/FastCompiler.VisitObjectLiteral.cs`;
  - `Bridge*.cs` = `Broiler.JS/Broiler.JavaScript.Parser/Bridge/BridgeTreeBuilder{,.Expressions,.Functions}.cs`.

**What governs what.** The amendment, correction-1 and correction-2 stay as written. **Where this file differs from
correction-2, correction-1 or the amendment, this file governs 3b.** Every passage this file does not name stands. No
hashed file is edited.

**Inputs read** (sums, first 8 hex): records `50313dd1` ((lx) at L1087, the RB-9 paper record at L1086, (lix) at
L1084); `plan.md` `909dd28f` (L84-87); correction-2 `c3ce5699` with `rb8b/MANIFEST.sha256` `33b4b4a5` (3 OK);
`rb8b/scan-sp25/scan-output.txt` `b630456b`; `rb8b/RB-9-paper-actions.log` `dfaa6414`; the amendment `65d67383`;
correction-1 `0b6ca328`; `rb8/MANIFEST.sha256` `0f79a933` (all OK); `rb8/predictions-vs-commit3a.md` `9d49c788`;
`rb8/allow-prev-3b.tsv` `bf149aa4`; `s155/rb8-wf-output.md` `8467e6b9`; the review's seven findings as the task
carries them.

**Tags** as in the amendment: `[code]` read in the code at R2; `[records]`; `[inference]` not traced to the end; `[S]` a
session point with its recommendation and the alternative not taken.

**Status.** Nothing here is asked, admitted or decided. NEXT_Q stays **Q-155-86**; no new owner question is drafted
(Q-155-91 unused). Nothing ran: no build, mk-tree, launch, compile, dotnet, node or v13 script, no commit, push or fetch.
The one command run on data was the read-only probes-bundle read of section 6 (`sha256sum`, `wc`, `grep`, piped into
`rb8b/scan-sp25/probes-bundle-read.txt`). `config-v13.sh` was not read in any form. Each finding below was checked
against the code at R2 before it was written; where that check found more than the finding named, the addition is
marked **(found in verification)**.

## 1. The write scan's full override set (review finding 1, blocking) [code; S]

### 1.1 What `AstReduce` does not descend [code]

`AstReduce` (`AstVisitor.cs` L86) rebuilds every node from its children, except in four places:

| Not descended | Where `AstReduce` stops | Reached from | Fields left unvisited |
|---|---|---|---|
| `Case` | `VisitCase(Case p) => p`, L576 | `VisitSwitchStatement` L480-487 (hook at L483) | `Test`, `Statements` (`Misc/Case.cs` L12-13) |
| `VariableDeclarator` | `VisitVariableDeclarator(...) => property`, L578 | `VisitVariableDeclaration` L539-546 (hook at L541); `VisitFunctionExpression` L390-398 (the `Params`, hook at L392) | `Identifier`, `Init` (`VariableDeclarator.cs` L122-123) |
| `ObjectProperty` | `VisitObjectProperty(...) => property`, L579 | `VisitObjectPattern` L448-454 (hook at L450) | `Key`, `Value`, `Init` (`ObjectProperty.cs` L8-10) |
| `AstTryStatement.CatchParam` **(found in verification)** | `VisitTryStatement` L515-521 visits `Block`, `Catch`, `Finally` and passes `CatchParam` through (L518) | every try statement | `CatchParam` (`Statements/AstTryStatement.cs` L11), a binding pattern with defaults |

The list is complete for this AST: every child field of every node class under `Broiler.JS/Broiler.JavaScript.Ast` at R2
(listed by `git show` of each `.cs` file) is visited by `AstReduce`'s override for that node, except the four rows above
and leaf names (`AstMeta`'s two identifiers, `break`/`continue` labels, and `AstImportStatement`'s names, which are
module-only). `AstMapVisitor.Visit(null)` returns `default` (`AstMapVisitor.cs` L34-35), so visiting an absent child is
safe.

So correction-2's override list (C2-L164-168) misses, among others:

- `var g = () => { arguments = 5 }` and `let r = (arguments = 5)` at eval top level (declarator `Init`);
- `switch (0) { case 0: arguments++ }` (case `Statements`);
- `({a = (arguments = 5)} = {})` (object pattern property `Init`);
- `(a = arguments = 5) => a` (an arrow parameter's `Init`; the arrow's `Params` go to the declarator hook, L392);
- `try {} catch ({a = (arguments = 5)}) {}` (the catch parameter's default) **(found in verification)**.

### 1.2 `IdentifierNameCollector` misses object patterns (found in verification) [code]

C2-L156-158 tests a pattern target "whose names, by `IdentifierNameCollector`, include `arguments`". The collector
(`AstVisitor.cs` L45-67) overrides only `VisitIdentifier` (L49), so it inherits the identity `VisitObjectProperty`
(L579) and collects **no name inside an `AstObjectPattern`**. Assignment targets and for-in/of heads that are patterns
are built as `AstObjectPattern`/`AstArrayPattern` by the bridge's `CoverPattern`:

- an assignment's target: `BridgeTreeBuilder.Expressions.cs` L144-153 (`Pattern pattern => CoverPattern(pattern)`);
- a for-in/of head: `BridgeTreeBuilder.cs` L404-411 (`ForHead`);
- `CoverPattern` itself: `BridgeTreeBuilder.Functions.cs` L285-341. An object entry becomes `ObjectProperty(key, target,
  initializer)` (L332), a shorthand's target is its key node (L330), a rest is `ObjectProperty(null, target, null,
  spread: true)` (L323), and a default in an array pattern is `AstBinaryExpression(target, Assign, init)` (L293-297).

So `({arguments} = o)`, `({x: arguments} = o)`, `[{arguments}] = [o]` and `for ({arguments} of xs)` would be missed by
the collector. The corrected scan does not use it for targets (1.3, `NamesArguments`).

### 1.3 The scan as corrected (replaces C2-L162-170's first bullet and C2-L156-160's target clauses) [S]

`FastCompiler.cs`: a nested `private sealed class EvalArgumentsWriteScan : AstReduce`, run once in the constructor after
`ForLoopPreparation.Prepare` (L205) and before the prologue locals (L248-261), only when `isDirectEvalCompilation`
(unchanged from C2-L170). It sets `Found` and every override returns its input node or struct (never null, so
`AstReduce`'s `ArgumentNullException` at L153 cannot fire from it). Its overrides:

| Override | What it does | Precedent |
|---|---|---|
| `VisitFunctionExpression` | `IsStatement` with `Id` `arguments`: `Found` (rule (i), C2-L146-150). A non-arrow function: returned unvisited (its body and `Params` bind their own `arguments`). An arrow: `base.VisitFunctionExpression`, which sends its `Params` through the declarator hook below (`AstVisitor.cs` L392) and visits `Id` and `Body` | `SuperUsageDetector` reaches params through its own `VisitParams` (`VisitObjectLiteral.cs` L483-496); here `base` plus the hook does the same |
| `VisitVariableDeclarator` | `Visit(Identifier)`; `Visit(Init)` when not null | `FreeNameScan.Walker` L481-487; `ScalarReplacementHazardDetector` (`CreateFunction.cs` L1182) L1208-1214 |
| `VisitCase` | `Visit(Test)` when not null; `Visit` each of `Statements` | `FreeNameScan.cs` L502-510; `CreateFunction.cs` L1227-1235 |
| `VisitObjectProperty` | `Visit(Key)`, `Visit(Value)`, `Visit(Init)`, each when not null (a non-computed key is a leaf name, so visiting it finds nothing) | `CreateFunction.cs` L1216-1225 (all three); `FreeNameScan.cs` L489-500 (computed keys only, because it collects references) |
| `VisitTryStatement` **(found in verification)** | `Visit(CatchParam)` when not null, then `base.VisitTryStatement` | `FreeNameScan.cs` L402-420 handles `CatchParam` itself (it binds it there; it collects bindings, not writes) |
| `VisitBinaryExpression` | operator `IsAssignmentOperator()` (`Misc/TokenTypesExtensions.cs` L15; the range `BeginAssignTokens`..`EndAssignTokens`, `Broiler.JavaScript.Expressions/Misc/TokenTypes.cs` L35-55, holds `=`, every compound form and `&&=`, `\|\|=`, `??=`) and `NamesArguments(Left)`: `Found`. Then `base` (the right side and a pattern's defaults are still scanned) | C2-L156 |
| `VisitUnaryExpression` | operator `Increment`, `Decrement` or `delete` (`Broiler.JavaScript.Expressions/Misc/UnaryOperator.cs` L12-13, L17) and `NamesArguments(Argument)`: `Found`. Then `base` | C2-L159 |
| `VisitForInStatement`, `VisitForOfStatement` | section 2. Then `base` (it visits `Init`, `Target`, `Body`: `AstVisitor.cs` L366-380) | C2-L160 as corrected |

`NamesArguments(AstNode target)`, a private static helper of the scan, is the **target-name test**:

- `AstIdentifier`: its name is `arguments`;
- `AstArrayPattern`: any element;
- `AstObjectPattern`: any property's `Value` (the target; a shorthand's `Value` is its key node), and, conservatively,
  a non-computed `Key` named `arguments` (as C2-L158 counted a property key);
- `AstSpreadElement`: its `Argument`;
- `AstBinaryExpression` with `Assign` (a default inside a pattern): its `Left`;
- anything else (`AstMemberExpression`, `AstEmptyExpression`, ...): false. `arguments.x = 1` writes a property of
  the object the read found; it is a read of the binding, not a write of it.

**Conservative choices kept** [S]: a write anywhere outside a non-arrow function counts, including one to a binding
that only shadows `arguments` (a `catch (arguments)`, a `let arguments` in an arrow or block, a with body inside the
eval code). Each such program takes no plan and keeps 3a's route whole, which is what (lix) ruled for a writing program.

### 1.4 Design-check additions (C2-L242-246 adds) [S]

The design check before mk-tree also confirms:

- **the scan descends every `AstReduce` identity hook**: it overrides `VisitVariableDeclarator`, `VisitCase` and
  `VisitObjectProperty` and visits every field of each (1.3), and it visits `AstTryStatement.CatchParam`;
- an arrow's `Params` reach the declarator hook (through `base.VisitFunctionExpression`, or an explicit `VisitParams`);
- targets are tested by `NamesArguments`, not by `IdentifierNameCollector`, with the six cases of 1.3;
- for-in/of reads `Init`, never `Target` (section 2);
- no override returns null.

### 1.5 Predictions [code; inference]

The corrected scan only finds more writing programs, so it can only take a plan away from eval code that writes,
updates, deletes or declares `arguments` outside a non-arrow function. No designed row's eval code does: 3b-02 (`'x'`),
3b-14, 3b-04 and 3b-05 (`'arguments'`, read only), and 3b-15 (read only, no plan stored); 3b-08 stores no plan; 3b-17
stores no plan (section 4). C2-L190-204 (2.4) stands word for word, and so does every count in C2-L417-422. No step-d
input names `arguments` in a pattern, catch parameter, switch case or declarator initialiser under a plan: C2's scan
found no eval code under a plan candidate that names `arguments` except the three read-only snippets (C2-L394), and
section 6 adds the probes bundle's 0.

## 2. The for-in/of left side is `Init` (review finding 2) [code]

In this AST, `AstForInStatement`/`AstForOfStatement` hold `Init` (the left side) and `Target` (the object iterated):
`Statements/AstForInStatement.cs` L12-13 (`ToString` L22: `for ({Init} in {Target})`), `Statements/AstForOfStatement.cs`
L12-13. C2-L160 reads:

> an `AstForInStatement`/`AstForOfStatement` whose **`Init` (the left-hand side)** names `arguments`, by the scan's
> `NamesArguments` (1.3) where `Init` is a target; where `Init` is an `AstVariableDeclaration`, a `var arguments` there
> is covered by (i) (`HoistingScope`), and its declarators' defaults are scanned through the declarator hook.

`for (x in arguments)` reads `arguments` and is not flagged. The review's suggested wording named
`IdentifierNameCollector`; it is replaced by `NamesArguments` for the reason in 1.2.

## 3. A-10's per-call plans inside a writing eval program (review finding 4) [code; inference; S]

**What A-10 needs.** A per-call plan is built at a direct eval call where a `With` entry of the callee's answer lies
strictly inside **the owner**, the nearest non-arrow function enclosing the call, found by the compiler's scope walk
(A-10 at A-L122; C1 2.1's strict start-offset test, C1-L124-126).

**Under eval code, outside every non-arrow function of the eval program, there is no owner.** The eval compile's root
scope is pushed with no function: `new FastFunctionScope(pool, null, ...)` at `FastCompiler.cs` L216, the constructor's
second parameter being the function (`FastFunctionScope.cs` L557). The walk from the call outward meets only arrow scopes
and then the root, whose `Function` is null, as the existing walk `EnclosedByOrdinaryFunction`
(`VisitCallExpression.cs` L636-647) finds (`s.Function == null` returns false at L640-641); and
`VisitUnaryExpression.cs` L67-68 reads the same fact (at the eval program's top level `RootScope.Function` is null,
so its `arguments` test misses, as C1 section 3 noted).
The caller's withs are not in the eval program's model at all (the eval compile's model is built from the eval source
[inference]), so the callee's `With` entries there can only be the eval code's own. **Rule (design text)**: `BuildInheritedArgumentsPlan`
builds no plan where the walk from the call reaches a scope whose `Function` is null before a non-arrow function. Such a
call's only plan is the pass-on of C1 1.2 item 6, from `#evalArgumentsPlan`, which is null in a writing program. So in
the region the scan covers (eval top level, blocks and arrows), **a writing program builds and stores no plan of any
kind**, and the whole region keeps 3a's route.

Example (the review's): eval code `with({arguments:1}) (() => { arguments = 5; return eval('arguments') })()` run inside
a function. The scan finds the write (`Found`), so `#evalArgumentsPlan` is null; the inner eval's call has no owner, so
A-10 builds nothing, and the pass-on gives null. The write and the inner read both keep 3a's route, as at 3a.

**Inside a non-arrow function `g` defined in the eval program**, the owner is `g` and A-10 builds `g`'s plans as for any
function. They concern `g`'s own `arguments`, which no write in the scanned region can name (a name there resolves past
`g`), so the program-level rule is not involved. Whether a write of `g`'s own `arguments` in `g`'s arrows keeps pace with
`g`'s plan is the general run-time question of section 7's remainder, not a property of the eval program [inference].

**Design-check addition** [S]: the plan builder returns no plan when the scope walk from the call meets a null
`Function` before a non-arrow function. All of this stays in `VisitCallExpression.cs` (declared).

## 4. SP-18's trace of 3b-17, closed (review finding 3) [code; inference where marked]

Correction-2's trace (C2 section 3) left one premise open (C2-L285-297): that the entry `globalVars[f]` holds after the
eval is the cell the eval's property writes synced. The code at R2 closes it:

1. **What the eval captures.** `CaptureDirectEvalBindings` (`VisitCallExpression.cs` L649-656) passes
   `variable.CaptureExpression` for each visible variable, which is `(BExpression)Variable ?? EvalCaptureExpression`
   (`FastFunctionScope.cs` L157): for `f` at Script level, VisitProgram's own `JSVariable` **V1**. The two block bindings
   of `f` are closed at the call, so V1 is the only `f` visible there [inference: `GetVisibleVariables` lists the scopes
   open at the call].
2. **What the overlay installs.** `DirectEvalScope`'s constructor (`JSContext.cs` L218-305) records `OverlayVariable =
   V1` (L256) and, since `globalVars[f]` already holds V1 from `Register(V1)` at the program's start
   (`HadPreviousVariable`, L257) and the property exists (`HadOwnProperty`, L261-264), does not re-register
   (L297-299) and puts V1 (`globalVars.Put = variable`, L300). The entry is V1 during the eval.
3. **The eval's own var.** `Register` of the eval's `var f` finds the property (`hasOwnProperty`, L1175, so L1178-1192 is
   skipped) and an existing entry that is not the same object, so it does not replace it (L1198-1200).
4. **The writes.** The eval's copy-out writes the property through the JSContext indexer. The setter's first branch
   (L1433-1437: `TryResolveDirectEvalBinding`, then `SetValue`, then return with no sync) is not taken here.
   `TryResolveDirectEvalBinding` (L699) answers false when no frame holds a direct-eval binding (its first test,
   `Frames.AnyDirectEvalBindings`). The engine registers frame bindings at three sites, each only under
   `directEvalLocalVarEnvironmentDepth > 0` (a function's local var environment: L1166-1169, L1290-1291, L1359-1360,
   the depth raised by `PushDirectEvalCompilation(usesLocalVarEnvironment: true)`, L942-947); the compiled fourth
   site (`EvalShadowBuilder.Register`, `Broiler.JavaScript.LinqExpressions/LinqExpressions/EvalShadowBuilder.cs` L27-28)
   serves a function's parameter-list eval shadows. 3b-17 has no function, so no frame binds `f` [inference: a
   Script-level eval is compiled without a local var environment]. So the setter takes `base[name] = value` and syncs
   the entry (L1439-1441): `V1.Value = fn2`.
   `DeclareGlobalAnnexBFunction` (L1263 `this[name] = value`) goes through the same setter.
5. **After the eval.** `Dispose` (from L437) puts `PreviousVariable` back (L454), which is V1 again, and leaves the
   property (`HadOwnProperty`, L456-465).
6. **The read.** `typeof f` and `f()` read `globalVars[f].Value` first (L1761, L1673): V1's value, `fn2`.

If `f` were not captured at all, the overlay has no entry for it and `globalVars[f]` stays V1 throughout; the same answer
follows. **Every branch leaves V1 holding `fn2`, so 3b prints `function:2`, unmoved** (L325, `f976bca2`, equal to `$REF`,
c2r, node and the edition).

The trace does not read `c3b3-09`'s value, and it is not read as the cause of `c3b3-09`'s field 3 (a different path:
indirect eval code's Global answer); R-3b-12's origin stays open (C1 4.1).

**Consequences** [S, as (lx) ruled]:

- **Prediction.** 3b-17 is **predicted unmoved, `function:2`**. This replaces C2-L302-310 and C2-L410-413 (P-L276-279
  and P-L452 read "predicted unmoved, `function:2`, by correction-3's closed trace").
- **The SP-20 PREDICTION line for d** (replaces C2-L414-416): "stop=6 note=183: 3b-02, 3b-08, 3b-14 x (ref, prev);
  3b-17 predicted unmoved (`function:2`, closed trace); 125a's 29 as reference NOTEs, equal against 3a". The counts are
  unchanged (`d stop=6 note=183 rows=111716 rc=10`).
- **3b's development expected file** (SP-13, at its new path under RB-9's records folder): the `3b-17` row keeps its kind
  **DIAG** and carries `function:2` as its value, as `3b-10` and `c3b3-09` carry theirs (A-L394-396). No kind changes.
- **SP-32 stands as the backstop**: `c3b-dev1`'s `3b-17` row is read (by hand if its exit is not 0, V-1). If it is not
  `function:2`, the closed trace is contradicted by a run, and Q-155-87 with Q-155-90 are asked before RB-10's launch,
  with that output in their Seen (C2-L314-320). Not taken: leaving 3b-17 unpredicted (C2's reading).
- **Q-155-87, Seen** (replaces C2-L324-334): "This shape prints `function:2` at `$REF`, c2r and c3a-r (L325,
  `f976bca2`), as node and the edition do. At 3b it answers Global and is not in the model's alias list, so it takes
  `ResolveIdentifier`/`ResolveIdentifierOrUndefined`, which read the engine's `globalVars` entry before the property
  (`JSContext.cs` L1661-1673, L1748-1761). Correction-3's closed trace (section 4) predicts no move: the entry is VisitProgram's
  binding throughout the eval and is synced by its writes. <the observed answer at c3b-dev1 or at step d> departs from
  that trace." It is asked only on an observed move. Its options are unchanged.
- **Q-155-90**: Seen as C2-L336-337 but reading "correction-3's closed trace of `3b-17` shows what `globalVars` holds
  for this shape; an observed move would contradict it, and the cause asked about here could then decide it". Option 1's
  costs read **"none for 3b"** (the clause of C2-L62-64 about an unpredicted `3b-17` no longer applies). Blocks: "nothing
  of 3b's mk-tree; it goes with Q-155-87 when that is asked".
- The allow draft `rb8/allow-prev-3b.tsv` (`bf149aa4`) is unchanged; no row is implied.

## 5. L3A-29's list completed (review finding 5) [code]

C2 1.5's list of 3a's own compile-time throws (C2-L73-79) reads:

- `EntryReason`'s refusals (`Resolutions.cs` L162, L169) and the innermost-reason check (L128).
- The Dynamic duplicate-offset throw (L134).
- The alias-map throws (L218, L223).
- `CheckBlockFunctionEntries` (L244-254, throw L251), **called at L110-111**.
- `CheckHolderChain` (L368-401; throws L394, L400).
- **`CreatedArgumentsOf`'s holder throw (L406-419; throw L418)**.
- The name check in `TryGetFacts` (L285).
- M2 = `CheckCrossedBoundaries` (L293-317; throws L310, L316).

`FastCompiler.Resolutions.cs` is commit 3a's own file (absent at 3a's parent `c1874347`). Listed beside them, because
3b's new paths meet them: the per-function and direct-eval map throws of `FastCompiler.ModelFacts.cs` at L133, L148
(the direct-eval map: two candidates at one offset; a callee not an identifier), L226 (`DirectEvalEntryFor`'s miss),
L320 (two functions at one offset) and L352 (`FunctionFactsOf`'s miss, which 3b's M7 meets, A-17). They are **commit 2's**:
the same five throws stand at 3a's parent `c1874347` (L132, L147, L225, L269, L301); 3a moved them, unchanged in text.
All of these are predicted never to fire on step a's 213,926 rows [inference]; a throw would be an `a|K` row change that
no allow row can meet.

## 6. The probes-bundle read, shown (review finding 6) [records]

C2-L352 listed `ref/d/probes-bundle/program.js` (`2f61c685`) as read, but `scan-output.txt`'s `COUNTS` line has no entry
for it. The read is shown now by a read-only command whose output is piped into
`rb8b/scan-sp25/probes-bundle-read.txt` (`95bb2c51`). Its command line, as recorded in that file:

```
sha256sum P; wc -l P; grep -n -w with P; grep -n -w with P | grep -c -w eval; grep -c -w eval P; grep -n -E RX P
```

with `P` the bundle and `RX` an assignment, update or delete pattern for `arguments`. Result:

- sha256 `2f61c685...`, 228 lines;
- the token `with` stands on two lines, L191 (`V018-RS2`) and L192 (`V019-RS2`), and **neither holds `eval`** (count 0);
- `eval` stands on 27 lines;
- one line matches the `arguments` pattern, L181 (`V008-FF3`, a `let arguments` inside a function, with no with and no
  eval).

So the bundle holds **0 plan candidates** (a direct eval enclosed by a with inside its owner), in the file or in any
probe string read as eval code, and no write of `arguments` under a plan. C2 4.2's table and 4.3's counts stand. The
file was written twice (03:52:33Z, then 03:52:45Z to list the matched line); the log records both.

## 7. R-3b-15 narrowed to the cross-program remainder, open (review finding 7; SP-31 as (lx) ruled) [inference; S]

This replaces C2 2.5's labelling (C2-L208-236) and SP-31's row (C2-L434):

- **R-3b-15** (C1 section 3) is **narrowed and recorded open with 3b**. Its closed part is: a write, update, delete or
  declaration of `arguments` that stands in the same eval program as the read, outside every non-arrow function of that
  program (arrows included). Section 1's rule takes no plan there, and section 3 shows no per-call plan is built there.
- **The open remainder** is: a write made under 3a's route that a later read under a plan does not see. Its shapes:
  - one eval program writes and another reads under the same plan (a sibling eval in the same arrow; a nested eval
    passed on at top level whose string is not in the outer program's text; an arrow made earlier under the plan).
    C2-L219-225's example stands: 3b gives `1` where 3a and the edition give `5`;
  - [inference] a write that 3a's with-aware assignment sends past a captured with because an active eval overlay names
    `arguments` (`JSContext.cs` L1814-1815 with the name-based `IsActiveEvalOverlayBinding`, L1590-1608), read under a
    plan that probes that with object (section 3's last paragraph).
- **R-3b-14 keeps its own text** (A-L236 as C1 2.1 placed it). C2's widening of it is withdrawn.
- **SP-25's list** item (c) (C1 2.4) reads "R-3b-15's open remainder". C2 4.3's row "R-3b-14's, widened by SP-31" reads
  "R-3b-14's, and R-3b-15's open remainder": 0 hits, as C2-L394 found; section 6 adds the probes bundle's 0.
- **Risk 5** names R-3b-15 as narrowed and open.
- Not taken: recording R-3b-15 as closed and widening R-3b-14 (C2's labelling; the remainder is R-3b-15's own kind, a
  write under a plan that a later plan read does not see). (lix)'s premise "no away-from-3a answer" is therefore met
  only for the closed part, and the remainder is recorded as an away answer that no gated input holds.

## 8. Session points [S]

Numbers continue 3b's series (the amendment's SP-1 to SP-30, correction-2's SP-31 to SP-33); design-3a's SP-34 and
SP-35 of ruling (l) are another series.

| SP | Point | Recommendation | Not taken |
|---|---|---|---|
| SP-31 (as ruled in (lx)) | R-3b-15 after the rule | R-3b-15 narrowed to the cross-program remainder, open (section 7) | "closed" plus a widened R-3b-14 |
| SP-34 (new) | the scan's form | the override set of 1.3 (three identity hooks, `CatchParam`, arrow `Params` through the declarator hook) and the target test `NamesArguments` (1.3); design-check lines 1.4 and 3 | correction-2's five overrides (misses the shapes in 1.1); `IdentifierNameCollector` for targets (blind to object patterns, 1.2); a flag in the lowering's shared lookup (C2 SP-33's not-taken, unchanged) |
| SP-35 (new) | A-10 under eval code | the plan builder builds no plan where the walk meets a null `Function` before a non-arrow function (section 3) | relying on the offset test alone with no owner (undefined comparison) |

SP-32 (now the backstop to a predicted value, section 4) and SP-33 stand as ruled.

## 9. Owner-reserved points and stops

None is new. No design deviation is found:

- every change of this file lies in `FastCompiler.cs` (the scan) and `Expressions/FastCompiler.VisitCallExpression.cs`
  (the plan builder's no-owner rule), both declared; the six declared paths are unchanged;
- no designed prediction moves (1.5, 3), and 3b-17 is now predicted unmoved (4);
- the probes bundle adds no hit (6).

So **nothing stops before mk-tree on this paper**. Q-155-86 to Q-155-90 stay drafted; only Q-155-87's Seen and
Q-155-90's Seen and option-1 costs change (section 4). NEXT_Q stays **Q-155-86**; Q-155-91 is unused.

## 10. Log placement, and what this text does not do

- This writer's actions are logged in a new file, `rb8b/RB-9-paper-c3-actions.log`, because `rb8b/RB-9-paper-actions.log`
  is listed in `rb8b/MANIFEST.sha256` and is not edited. The task limits this writer's writes to `rb8b/`, so the citation
  of both paper logs in `b1/notes/RB-9-actions.log` is left to the session (as (lx)'s log placement directs).
- The new files are listed in a new `rb8b/MANIFEST-c3.sha256`; `rb8b/MANIFEST.sha256` is not edited.
- It edits no hashed file and no code. It asks, admits or decides nothing. It changes no step-d input, snippet expected
  file or allow file.
