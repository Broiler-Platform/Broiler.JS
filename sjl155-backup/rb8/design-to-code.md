# SJL-15.5 B-1 redo, stage RB-8 (paper only): design-3b against the code at R2

## 0. What this text is [S]

- **Written 2026-12-15 (about 02:10Z)** at stage RB-8, as the reader's part, design to code. It is paper only.
  Nothing was built, launched, committed, pushed or fetched. No dotnet, node or v13 script ran. The commands were
  read-only `git show`, `git diff`, `git grep`, `git ls-tree`, `git log` and `git rev-parse` with
  `GIT_OPTIONAL_LOCKS=0` on `/home/user/js-sjl155`, plus one `python3 -I` comparison of sums. That comparison read
  `b1/c3a-r/d/rows.tsv` against `rb2c/snippets-3b/expected-rows.tsv` and wrote nothing. `/home/user/broiler.js` was
  not needed.
- **What it reads.** It reads design-3b's mechanism sections (2, 3.0 to 3.6, 4, 5 and the code facts of 6 to 9) and
  every file:line the design cites. The design is `s155/rb2c/design-3b.md` (`b78c9cae`, 820 lines; MANIFEST `dfc86489`
  checked). It was written on 2026-12-11 against `783e5759` and over the redone 3a's *design*, not over any 3a code.
  Each anchor is read at **R2 = `524251153003ded79b3bb84b2d83f20ff719e410`**. Outside `docs/`, R2's tree equals commit
  3a's (`5f29310f`, o3a-r4): `git diff --stat 5f29310f 52425115` lists two docs paths only.
- **The lost 3b** was designed over the lost 3a `efc1ecee`, and design-3b over design-3a. Every assumption it makes
  about 3a's code is re-read here against `5f29310f`. The twelve 3a paths are `C/Syntax/SharedTreeWalk.cs` (new),
  `C/Syntax/FastCompiler.Resolutions.cs` (new), `Syntax/FastCompiler.Parse.cs`, `Syntax/FastCompiler.ModelFacts.cs`,
  `FastCompiler.cs`, `Statements/FastCompiler.VisitSwitchStatement.cs`, `Declarations/FastCompiler.CreateFunction.cs`
  (with 124a's try/finally hold), `Expressions/FastCompiler.VisitIdentifier.cs`,
  `Expressions/FastCompiler.VisitAssignmentExpression.cs`, `Expressions/FastCompiler.VisitCallExpression.cs`,
  `Statements/FastCompiler.VisitBlock.cs` and `Scope/FastFunctionScope.cs` (with 123a's overlay rule and
  `CreatedArguments`).
- **It edits nothing.** `design-3b.md` is hashed and was not touched. This text reports only. It is input to RB-8's
  dated amendment, and to the predictions reader and the allow-draft reader.
- **Status words** (as in RB-6a's `design-to-code.md`, plus one):
  - **holds:** the cited line has the same text at the same number, or the cited fact is true at R2.
  - **moved:** the same text now sits at another line.
  - **changed:** the code the design reads is different at R2, or 3a built it differently from what the design assumed.
  - **gone:** a commit from 1 to 3a deleted it, or it never came to exist.
  - **new:** a fact at R2 that the design does not state and that bears on 3b.
  - **conflict:** what design-3b would do now contradicts what 3a put there, or a deviation 3a records.
- **Tags.** [code] means traced at R2. [run] means a recorded run (`b1/c3a-r`). [inference] means not traced to the
  end. [S] marks a session point, with its alternative not taken. **[OWNER]** marks an owner-reserved point. Nothing here
  is asked or decided.
- **Evidence kept** under `s155/rb8/`:
  - `read/base/*` and `read/r2/*`: `git show` copies of every changed file this text cites, at `783e5759` and at R2.
    They are mode 0444, with sums in `read/SHA256SUMS`.
  - No scratch or work output was written (the empty `work/` folder made at the start was removed).
- **Paths** are written as design-3b 0 writes them:
  - `C/` = `Broiler.JS/Broiler.JavaScript.Compiler/`
  - `F/` = `Broiler.ECMAScript/Broiler.ECMAScript.Frontend/`
  - `RT/` = `Broiler.JS/Broiler.JavaScript.Runtime/`

## 1. The frame: what changed between `783e5759` and R2

`git diff --name-status 783e5759 52425115 -- . ':!docs'` lists 32 paths [code].

| Group | Paths | What it means for design-3b's anchors |
|---|---|---|
| **3a's twelve** (`c1874347..5f29310f`, +1239/-72) | listed in 0 | Five of design-3b's six declared files are 3a paths: Resolutions, ModelFacts, VisitIdentifier, VisitCallExpression and FastCompiler. Every anchor in them is re-read below. |
| Compiler, commits 1 and 2 | `DirectEvalSupport.cs` (837 to 650 lines), `VisitMemberExpression.cs`, `Statements/FastCompiler.Module.cs`, `Syntax/EvalContextEncoding.cs` (new), `C/SyntaxValidation.cs` and `C/FastCompiler.EarlyErrors.cs` (deleted), csproj | Only `DirectEvalSupport.cs` carries 3b anchors: L229, now L248, and L736-748, now gone. |
| Engine and globals (commit 1) | `JSContext.cs`, `JSGlobal.cs` | JSContext L1598-1622 has moved by +34 (L1632-1656) with equal text. JSGlobal L145 holds. |
| Parser (commit 1) | Bridge (Messages, RegularExpressions, Request, SharedSyntaxBridge), `FastParser.cs`, `SharedSyntax/*` | `Bridge/BridgeScopes.cs` is unchanged (blob `5bf03ef9` at both). |
| **Unchanged** (blob equal, checked) | `F/SemanticModel.cs` (`103a4679`), `B/Function/JSFunction.cs` (`8b5c827f`), `Modules/JSModuleContext.cs` (`8ec871af`), `Compiler.Tests/DeclarationDenseSourceTests.cs` (`321eeeeb`), `Integration.Tests/Issue921EvalWithOrderingTests.cs` (`5f840973`), `RT/JSCode.cs`, and the compiler files `VisitProgram.cs`, `VisitUnaryExpression.cs`, `InternalUpdateExpression.cs`, `CreateMemberExpression.cs`, `NumericSpeculation.cs`, `VisitBinaryExpression.cs`, `VisitVariableDeclaration.cs` (`cmp -s` of the copies) | Every line cited in these holds at its number. |

## 2. Section by section

### 2.1 Section 3.0: the declared files, and where the map is built

| design-3b says | At R2 [code] | Status |
|---|---|---|
| Six files: `Syntax/FastCompiler.Resolutions.cs` ("3a's"), `Syntax/FastCompiler.ModelFacts.cs`, `Expressions/FastCompiler.VisitIdentifier.cs`, `Expressions/FastCompiler.VisitCallExpression.cs`, `DirectEvalSupport.cs`, `FastCompiler.cs` | All six exist. All but `DirectEvalSupport.cs` are 3a paths. `Parse.cs` and `SharedTreeWalk.cs` are 3a's and are not declared. | **holds** (see D-02 for the map's placement) |
| "the constructor maps the references beside 3a's map, before the model is dropped"; `MapNameReferences(ProgramNode tree, SemanticModel model) { ... SharedTreeWalk.Visit(...); Array.Sort(...); }` | 3a's walk runs **inside the parse, on the parse thread** (`Parse.cs` L54-66: `SyntaxThread.OnParseThread`, `MapResolutions(result.Tree, result.Model)` at L65). Only `(program, Model, resolutions)` leave the parse (L37, L66). The constructor receives the model (`FastCompiler.cs` L192-194) but **never the library's tree**. | **changed** |
| "3a's Dynamic dictionary (`referenceFacts`) stays as 3a made it" | `Resolutions.cs` L15-16 (`referenceFacts`, `bindingFacts`, `Dictionary<int, ReferenceFacts>`); assigned at `FastCompiler.cs` L200-201 | **holds** |
| The callers of `TryGetStaticIdentifierVariable` (17 sites, nine files); "no caller's file changes" | The same 17 sites in the same files. CreateMemberExpression L37, L59; NumericSpeculation L565, L777; VisitBinaryExpression L407; VisitUnaryExpression L82; InternalUpdateExpression L80; VisitVariableDeclaration L110 all hold. VisitAssignmentExpression L210 and L716 are now L219 and L737. VisitCallExpression L105 and L457 are now L106 and L466. VisitIdentifier L298, L304, L322, L395 and L441 are now L311, L317, L335, L417 and L463. Every caller treats `false` and `(true, null)` alike [code, read at each site]. | **moved** |

### 2.2 Section 3.1: the map and the dispatch

- **`TryGetStaticIdentifierVariable`** was at L263-288 with its body at L265-287. At R2 it is at **L276-301** with its
  body at L278-300, and the text is equal. 3a only added code above it (L14-43, `TryResolveEvalShadow`'s new header and
  gate). **moved.**
- **3a's lookup rule.** design-3b reads 3a as "throws on a name that differs from the entry's". At R2,
  `TryGetFacts` (`Resolutions.cs` L268-286) treats a mismatch whose name holds `':'` as a miss (H-1, L279-283). Any
  other mismatch throws (L285). **holds, refined.** 3b's lenient `NameReferenceOf` and 3a's throwing lookup would live
  side by side, one per map.
- **What 3a keeps per answer.** `ReferenceFacts` (`Resolutions.cs` L30-68) holds `Name`, `Innermost`, `Entries`
  (`DynamicEntry(FunctionOffset, Kind, Reason)`, innermost first), `BindingFunctionOffset`, `HasSloppyDirectEvalEntry`
  and `FirstLowered`. It holds **no fallback kind**, only the Parameters-Static fallback's function offset (L130-132).
  It is kept for **Dynamic answers only** (L119-120). `Keep`'s duplicate-offset throw (L133-134) therefore covers
  Dynamic answers only. **changed** for what 3b may read from 3a (D-03, D-04, D-14).
- **The walk already resolves every reference** (`Resolutions.cs` L105-109: `model.Resolve(reference)` for each
  `Identifier`, and likewise for each `BindingIdentifier`). It discards every non-Dynamic answer (L119). **new.** If 3b's
  map is filled in this callback, it adds one store per reference and no new model call.
- **The skipped side effect.** `FastFunctionScope.cs` L983-993 is now **L988-998** with equal text
  (`HasOuterFunctionCaptures`). **moved.**
- **Host arguments.** `argsList` is still only a constructor parameter: `FastCompiler.cs` L131 (was L162), used at
  L265-279, L288-296, L334 and L359 (was L264-295). It is not a field. 3b's field is still needed. **moved.**
  `JSModuleContext.cs` L66-67, L1216 and L1224 hold (blob equal).
- **`BridgeRequestFor` (`FastCompiler.cs` L126-146) is gone** since commit 1. The goals are now chosen in `Parse.cs`
  L40-52 (`SyntaxRequests.For`, and `BridgeGoal` Module, Eval or Script only) and at `FastCompiler.cs` L192-194. The
  claim "this compiler never requests the FunctionBody goal" **holds**; the anchor is **gone**.
  `JSFunction.CreateDynamicFunction` holds (blob equal): L1377 calls `CoreScript.Compile(source, loc, codeCache: null,
  ...)` with no `argsList`. `F/SemanticModel.cs` L1268-1276 (the dynamic-function goals) holds.
- **Other Script compiles the dispatch serves** (risk 2's list). Each of these files is unchanged, so they **hold**:
  - the tiering recompile, `JSFunction.cs` L437 (a function's wrapped source compiled as a Script; 114a's M1 reach);
  - `JSShadowRealm.cs` L107;
  - `JSContext.cs` L2788-2819;
  - `V8Runtime.cs` L100-164.

### 2.3 Section 3.2: the `undefined` fold

The fold was at L312-325. At R2 it is at **L325-338** with equal text, and 3a did not touch it. **moved.** The
Inherited-answer reasons hold: `directEvalBindingNames` is still read only by VisitBlock L212, VisitProgram L462 and
VisitSwitchStatement L70.

### 2.4 Section 3.3: `TryResolveEvalShadow` (M1, M2, M5, M8)

3a changed it, and design-3b's premise "3a gates the shadow on the reference's Dynamic answer with SloppyDirectEval
entries and checks the crossed boundaries" now holds as code:
- the signature takes `AstIdentifier` (`VisitIdentifier.cs` L29);
- the gate is at L41-42 (`TryGetReferenceFacts` and `HasSloppyDirectEvalEntry`);
- the check is at L109 (`CheckCrossedBoundaries`, `Resolutions.cs` L293-317, set-based, with a `complete` flag).

The other callers are VisitAssignmentExpression L206 and L729 (writes) and VisitCallExpression L467 (the with-callee
test). The **name test is still the base's five names** (L37-38: `this`, `arguments`, `eval`, `undefined`, `super`). 3a's
comment says why `arguments` stays excluded (L27-28). There is **no compiler-scope own-binding loop** of the lost
candidate. L70-71 (`if (withinBoundary) return false;`) is the base's own walk rule. The outer-binding computation is
at L73-93. No comment reads "Design section 4a, the eval case" anywhere in `C/` (`git grep`).

### 2.5 Section 3.4: the `With` entries (M3, M7)

- **Item 1, the with route.** The with `arguments` path was at L415-429 and is now **L437-451**. The tail was at
  L434-454 and is now **L456-476**. 3a put `TryGetArgumentsRoute` with `WithObjectLookupOr` **ahead** of the base's
  `arguments` branch (L362-366, L481-494). An `arguments` reference whose Dynamic answer has a lowered entry is routed by
  3a, with the with lookup first where its innermost entry is `With`. **moved, and new for `arguments`.**
- **Item 2, the eval callee.** The eval branch starts at **L90**, not L88; it ends at L221. The callee is at L106-108
  (was L105-107). `VisitArguments(null, ...)` is at **L110** (was L109). design-3b's "L78" is `VisitArguments`' own
  `thisArg ??= JSUndefinedBuilder.Value`, now **L79**. `scope.Top.ThisExpression` is at **L193** (was L178). The call
  `BExpression.Call(DirectEvalMethod, ...)` with 27 arguments (tailCall left to the IL generator) is at L220. The with-callee branch was L449-492 and is now
  **L458-501**. It excludes `eval` at L465, and since 3a it passes the identifier at L467. Its single-probe form is at
  L484-498. `DirectEvalSupport.cs`'s `compiled(new Arguments(@this ?? context))` is at **L248** (was L229). Commit 1
  added `DirectEvalEntryFor(identifier)` at L119, which throws on a miss. **moved.**
- **Item 3, eval code's `arguments`.** The eval-code branch was L374-377 and is now **L396-399**. Before it, 3a's
  route (L362) and `TryGetBlockScopedArguments` (L377) are tried. A plain `eval('arguments')` answers Inherited and
  misses 3a's route [inference: Keep maps only Dynamic answers]. `CreateFunction.cs` L571-572 is now **L599-600**. JSContext
  L1600-1601 is now **L1634-1635**. `FunctionFactsOf` is at `ModelFacts.cs` L346-353 and throws on a miss. 3a already
  calls it for every sloppy function at its creation (`CreateFunction.cs` L347) and for every arrow holding a direct
  eval (`VisitCallExpression.cs` L162). **moved, and new evidence for M7.**
- **The compile of eval code** is in `DirectEvalSupport.cs` L245-247: `using (context.CompileDirectEvalCodeAt(...))
  compiled = CoreScript.Compile(text, location, null, new TransientCodeCache(), ...)`. `CompileDirectEvalCodeAt` is a
  JSContext member, outside the compiler folder. The cache is a fresh `TransientCodeCache` per eval. **new.**
- **123a's overlay rule** is at `FastFunctionScope.cs` L723-732. `GetWithFallbackVariables` leaves out every eval shadow
  named `arguments`, and `GetVisibleVariables` already leaves out every eval shadow. `CreatedArguments` and
  `CreateCreatedArguments` are at L1075-1133. **new.**

### 2.6 Section 3.5: the B-1c2s fix

- `programAnnexBAliasNames` and `IsScriptAnnexBAliasName` do not exist at R2 (`git grep`). **holds** (3b adds them).
- `ArgumentsAliasVarScopeOf` (`Resolutions.cs` L229-241) is answer 59b's walk with **no `arguments` filter** in it.
  The filter is the caller's (`MapArgumentsAlias` L182). `MapArgumentsAlias` tells a Script from eval code by
  `model.FactsOf(varScope.Node).Kind` (L196-205). **changed**: simpler than "without its `arguments` filter" implies.
- `VisitProgram.cs` L283-296 holds (file unchanged). `isDirectEvalCompilation` is set at `FastCompiler.cs` L153. JSGlobal
  L145 holds with the same text. `BridgeScopes.cs` L30, `F/SemanticModel.cs` L593 and L1199-1201, and
  `VisitUnaryExpression.cs` L82-86 hold.

### 2.7 Sections 5, 6, 8, 9 (code facts only)

- `InternalUpdateExpression.cs` L80 and `VisitUnaryExpression.cs` L82 hold (R-3b-8's sites).
- `DeclarationDenseSourceTests` L35-103 holds.
- `DirectEvalSupport.cs` L736-748 (the parameter-initialiser `var arguments` refusal) is **gone** (commit 2). The 100a
  probe's refusal is now the library's EA0007 (115a).
- [run] `b1/c3a-r/d/rows.tsv` against `rb2c/snippets-3b/expected-rows.tsv`, compared by sum:
  - The predicted-3a sum is equal for 25 of 27 snippets, among them `3b-02`, `3b-08`, `3b-14` and `3b-17`.
  - It differs for `3b-10` (119a) and `c3b3-09` (fields 2-3 unpredicted).
  - The readable outputs at 3a are:
    - `3b-10-alias-update-delete-under-function-eval => 6:function:true:function:function`
    - `c3b3-09-alias-read-in-later-eval-diag => 2:2:1`

## 3. The items

Each item gives what design-3b assumed, what R2 has, its status, what it means for 3b's mechanisms and declared paths,
and a recommendation with the alternative not taken. Unless marked **[OWNER]**, each is a session point [S].

**D-01 (3.0, declared paths): holds.** The six files exist. Five are 3a's, and none needs Parse.cs or SharedTreeWalk.cs
if D-02's placement is taken. *Recommend:* keep the six as declared. *Not taken:* declare `Syntax/FastCompiler.Parse.cs`
as a seventh path (only if a second walk is chosen in D-02).

**D-02 (3.0/3.1, where the map is built): changed.** design-3b builds `MapNameReferences(tree, model)` in the
constructor. At R2 the library tree exists only inside `ParseProgram`'s lambda, on the parse thread (`Parse.cs`
L54-66). The constructor never holds it. *Means:* 3b's map must be filled during the parse. *Recommend:* extend 3a's
`MapResolutions` (`Resolutions.cs` L102-113). Its reference callback (L107) already resolves every reference, so it
keeps one compact `NameReference` per answer in `ParseResolutions`. The constructor copies it beside L200-201. This is one
walk, the model and tree are still dropped, and there is no new path. *Not taken:* (a) a second
`SharedTreeWalk.Visit` from `Parse.cs` L65, which adds a path and doubles the walk the timing test pays for; (b)
returning the tree from the parse, which keeps a library node reachable, against 3a's and commit 2's rule.

**D-03 (3.1, the map against 3a's map): holds, refined.** 3a keeps Dynamic answers only, in a `Dictionary` keyed by
offset. Its lookup misses on a `':'` name and throws on any other mismatch (`Resolutions.cs` L268-286). Its
`ReferenceFacts` holds no `FallbackKind` and no `HasWithEntry` flag, but it does hold the ordered `Entries` with their
offsets. *Means:* 3b's `NameReference` (kind, fallback kind, `HasWithEntry`) is new data, not a copy of 3a's. The two
mismatch rules coexist, one per map. *Recommend:* 3b's sorted array with a binary search, as designed (R-3b-4's
dictionary not taken), with 3a's dictionary untouched. design-3b 3.1's description of 3a's rule should cite
L276-285 exactly. *Not taken:* widening 3a's `Keep` to every answer. That changes 3a's "a miss reads not Dynamic"
contract, which `TryResolveEvalShadow` (L41) and `TryGetArgumentsRoute` (L326) read.

**D-04 (3.1/risk 1, duplicate offsets): new.** 3a's collision throw has met only Dynamic answers (L133-134). No gated
run shows that two non-Dynamic `Identifier` references never share an offset. 3b's throw would be the first over every
reference. *Recommend:* keep the throw (74a's "throwing on collision"), name it in risk 1 and in the code review, and let
the development checks reach it. *Not taken:* first-entry-wins without a throw, which departs from 74a's form.

**D-05 (3.1, the dispatch site and callers): moved.** The anchors are L276-301 and the caller lines in 2.1. The callers'
files are still unchanged, and every caller reads `false` like `(true, null)`. *Means:* the dispatch drops in as
designed. 3a's routes for `arguments` (VisitIdentifier L362; VisitAssignmentExpression L195-199 and L720) run before
the dispatch where they apply. *Recommend:* as designed. *Not taken:* none.

**D-06 (3.1, the dispatch reaches `arguments` at program scope): conflict with 3a's recorded base deviations.** The
dispatch is reached for a Script-level `arguments` at VisitIdentifier **L311** and **L417** (an arrow at program scope),
and at the write, update and delete paths (VisitAssignmentExpression L219, L737; InternalUpdateExpression L80;
VisitUnaryExpression L82). There, 3a's (and the base's) walk can find the root's materialised object. That object is
R-3a-5's binding, and its finding depends on compile order (R-3a-8, the 117a amendment 4.4). The model answers
`Global`, or Dynamic with a Global fallback, so 3b would take the run-time lookup. That would remove R-3a-8's arrow read,
a toward move that is unpredicted and has no snippet. It would also split R-3a-5: writes, updates and deletes would go
to the global while top-level reads (L453, `MaterializeArgumentsBinding`) keep the root object. design-3b names
neither. `3a-10` and `3a-21` stay unmoved [inference]:
- their field 2 reads go through L453, which never calls the dispatch;
- `3a-21`'s field 1 already finds nothing at L417.

*Recommend:* `arguments` keeps the base's walk in the dispatch, as a name test beside M5's, so that R-3a-5 and R-3a-8
stay exactly as 3a recorded them and `arguments` stays 3a's to route. *Not taken:* let the dispatch reach it and predict
the moves after a paper scan of every gated population.

**D-07 (3.1, the side effect and risk 2's compile list): moved, holds.** The flag is at `FastFunctionScope.cs`
L988-998. The other Script compiles the map serves are listed in 2.2 (tiering L437, ShadowRealm L107, JSContext,
V8Runtime), all unchanged. *Recommend:* name the tiering recompile in risk 2. A Global answer there skips the walk, and
the flag is a conjunct of the tiering gate. *Not taken:* none.

**D-08 (3.1, `argsList`): moved.** The anchors are L131 (was L162) and L265-296 (was L264-295). It is still not a field.
*Recommend:* the field, as designed. *Not taken:* none.

**D-09 (3.1, `BridgeRequestFor` and the dynamic function): gone (anchor); the claim holds.** The goals are chosen at
`Parse.cs` L40-52 and `FastCompiler.cs` L192-194. CreateDynamicFunction (L1377) passes no `argsList`. *Recommend:*
re-cite the claim to `Parse.cs` L43-48. *Not taken:* none.

**D-10 (3.2, the fold): moved.** L325-338. *Recommend:* as designed. *Not taken:* none.

**D-11 (3.3, M5 at 3a's gate): changed reach.** At R2 the name test is the base's five names (L37-38). 3a kept
`arguments` out on purpose (L27-28). Narrowing to `arguments` sends `eval` and `undefined` through 3a's throwing lookup
(L41) and `CheckCrossedBoundaries`, on reads (L456) and on writes (VisitAssignmentExpression L206, L729). An `eval`
name also reaches the with-callee test (VisitCallExpression L467), though L465 excludes it there first. *Recommend:* narrow as designed. Add the
write paths and the throwing lookup to risk 1. `3b-08`'s move rests on it (an `undefined` the eval declares). *Not
taken:* keep the five, which loses `3b-08`'s designed move.

**D-12 (3.3, M1): gone, nothing to remove.** The lost candidate's own-binding loop does not exist at R2. L70-71 is the
base's within-boundary rule. *Recommend:* M1 is met by not adding the loop. The amendment says L70-71 stays, so that "no
own-binding early return" is not read as deleting the base's rule. *Not taken:* removing L70-71 as well, which departs
from the base and is outside 3b's rows.

**D-13 (3.3, M2): conflict.** design-3b keeps "`boundaries.Count != crossed.Count` throws ... as 3a's consistency
check does". At R2, 3a's check is `CheckCrossedBoundaries` (`Resolutions.cs` L293-317). Its inclusion test always
runs, but its count test runs only on a `Complete` chain. A `Partial` chain (one ending at an existing shadow) is left
uncompared by design, and (liii) records that as the check's known coverage limit. A plain count throw would refuse those
chains, which 3a compiles and runs. *Recommend:* M2 is 3a's `CheckCrossedBoundaries` as it stands, and 3b writes no
second count throw. *Not taken:* adding the count throw. That is the widening (liii) did not take, and a paper scan would
be needed.

**D-14 (3.3, M8's guard): changed.** The guard's site is L73-93 (`outer = v`, `outerIsGlobal`). 3a's `ReferenceFacts`
has no fallback kind. *Recommend:* the guard reads `FallbackKind` from 3b's `NameReferenceOf(reference)`, at one binary
search per reference (design-3b 3.3's last bullet). *Not taken:* adding the fallback kind to 3a's `ReferenceFacts`
(`Keep` L130), which duplicates 3b's map.

**D-15 (4, M4's comment): gone.** No "Design section 4a, the eval case" comment exists (`git grep` over `C/`). *Recommend:*
record M4 as moot at R2 and write no comment for it. *Not taken:* write "Row RS2, the eval case" at the new eval-callee
code.

**D-16 (3.4 item 1): moved; new for `arguments`.** L437-451 and L456-476. 3a's route precedes it for Dynamic
`arguments`. *Recommend:* as designed for every other name; `arguments` stays 3a's (agrees with D-06). *Not taken:*
none.

**D-17 (3.4 item 2, the eval callee): moved.** The anchors are L90-221, L106-110, L193, L220 and L458-501, and
DirectEvalSupport L248. The `With` entry can be read from 3a's `ReferenceFacts.Entries`, or from 3b's `HasWithEntry`.
The single-probe form to copy is at L484-498. *Recommend:* as designed. The callee and its `this` come from one
`ResolveWithObject` probe that replaces L106-108's walk-or-`ResolveIdentifier` for this case only. *Not taken:* none.

**D-18 (3.4 item 3, the M3/M7 gate's wording): changed.** design-3b gates the plan on "a `With` entry precedes, in the
callee's `DynamicScopes`, the Parameters or Function scope of the function that owns `arguments`". By 3a's
`EntryReason` (`Resolutions.cs` L144-172) and rule (b) (VisitCallExpression L154-163), the owner's scope is an entry
only where the owner's **own** parameters or body hold a sloppy direct eval. In `3b-14` the eval is inside an arrow, so
`f` has no entry, and there is nothing for the `With` entry to precede [inference: the model's DirectEvalInBody for `f`
leaves out an arrow's eval]. *Means:* as worded, the gate builds no plan for the designed move `3b-14`. *Recommend:*
restate it on offsets: a `With` entry whose statement's offset (`DynamicEntry.FunctionOffset` for a `With` scope) lies
inside the owner function's node. The owner is found by the scope walk and compared as `CheckCrossedBoundaries` compares
offsets (L308). *Not taken:* the compile-time `withBoundaries` between the call and the owner, which does not see a
captured with when an arrow is compiled.

**D-19 (3.4 item 3, M3's hand-over): new.** Eval code is compiled inside `context.CompileDirectEvalCodeAt(...)` (a
JSContext member) with a fresh `TransientCodeCache` (`DirectEvalSupport.cs` L245-247). Its parse runs on
`SyntaxThread`'s thread (`Parse.cs` L54). *Means:* a `[ThreadStatic]` flag is read correctly only in the constructor on
the calling thread, never inside `ParseProgram`'s lambda. A hand-over through JSContext or the code cache (`RT/`) would
be a fix outside the compiler folder. *Recommend:* set and clear the flag in `DirectEvalSupport.cs` around L246-247,
and read it in the FastCompiler constructor before L192. *Not taken:* a JSContext member or a code-cache key,
**[OWNER]** under 83a and 103a, since either is outside the folder.

**D-20 (3.4 item 3, the plan's fallback against 123a): new.** design-3b's plan reads the inner with objects, "then the
function's `arguments` binding". Under 123a's rule (`FastFunctionScope.cs` L723-732), a holder's own binding and an arrow
boundary's `arguments` shadow are kept out of both overlays. A plan that names the binding through an overlay would read
the shadowed, materialised object in a holder or an arrow-boundary function. design-3b has no holder control. *Recommend:*
after the inner with objects, the plan falls back to `ResolveIdentifierWithoutWithScopes(arguments)`, the single-probe
form at VisitCallExpression L498. That finds what eval code finds at 3a, and skipping the outer with objects is the
specification's order for the owner's binding. Add a holder-under-with-and-eval control snippet. *Not taken:* capturing
the compile-time route's binding in the plan, which needs its own derivation per 3a route.

**D-21 (3.4 item 3, the snippet basis): moved, holds.** CreateFunction L599-600, JSContext L1632-1656 and L1634-1635,
VisitIdentifier L396-399. [run] At 3a, `3b-14`'s sum equals the predicted `object`, so it is still a designed move.
*Recommend:* re-cite. *Not taken:* none.

**D-22 (3.5, `programAnnexBAliasNames`): changed (simpler).** 59b's walk at R2 (`ArgumentsAliasVarScopeOf`) has no
`arguments` filter. 3a's `MapArgumentsAlias` already runs the needed composition per `FunctionDeclaration` (L179-224),
including telling a Script from eval code. *Recommend:* fill the list in `MapResolutions`' declaration callback, on the
parse thread, beside `MapArgumentsAlias`, for any block function: `DeclarationOf` gives `IsBlockFunction`; the
`AnnexBAlias` kind is `BlockFunctionAlias`; and the var scope's `FactsOf(...).Kind` is `Script`. The constructor copies
it. *Not taken:* design-3b's own constructor pass over `model.Scopes`. That is a second traversal; it is valid, since the
model is in hand at L192.

**D-23 (3.5, the bridge against the model, R-3b-13): holds.** BridgeScopes L30, SemanticModel L593 and L1199-1201,
VisitProgram L283-296 and VisitUnaryExpression L82-86 are all unchanged. [run] `3b-17` at 3a equals the predicted
`function:2`. *Recommend:* as designed. *Not taken:* none.

**D-24 (5, R-3b-8 and `3b-10`): changed.** The sites hold (InternalUpdateExpression L80, VisitUnaryExpression L82). But
[run] 3a reads `6:function:true:function:function`, which is node's and the edition's answer. That is commit 2's answer
too (119a). design-3b's premise was "3a's lowering, off the edition", which is wrong. The route by which 3a reads the
eval's var there is not traced on paper [inference]. *Means:* site (a) keeps 3a's route. `3b-10` is predicted unmoved,
at the edition's answer, so it is no "kept wrong answer". *Recommend:* rewrite R-3b-8 and `3b-10`'s row from the observed
output under 119a. The predictions reader decides its kind. *Not taken:* leaving R-3b-8 as written.

**D-25 (5, R-3b-12's discriminator `c3b3-09`): changed.** [run] 3a reads `2:2:1`. By design-3b's own key, that is "a
second registered cell". *Recommend:* under 119a, the 3a column is `2:2:1`. At 3b it is predicted unmoved: eval code
answers Inherited, and the fix does not reach it. R-3b-12 stays open. *Not taken:* keeping fields 2-3 unpredicted at
3b.

**D-26 (3.6, what 3b keeps): holds.** The tail-call hold is now 124a's inner try/finally (`CreateFunction.cs` L475,
L506-507; `HoldsFrameBindings`, `Resolutions.cs` L526-531). 3b adds no holder and no frame. *Recommend:* re-cite 3.6 to
124a's form. *Not taken:* none.

**D-27 (6, step c): holds, with a count.** The test is unchanged, and its sources hold no `Identifier` reference.
[run] 3a's own c3a-r-c failed once at 8.3x (3755/450), then passed at 13.341 s. That is 90a's case. Under (lvi), with
A3_PREV `b1/c3a-r`, a timing-only failure reads `stop=2`. *Recommend:* D-02's single walk, so that 3b adds no per-node
work. Step c is predicted `stop=0`, or `stop=2` on the timing key only (90a). *Not taken:* a second walk.

**D-28 (118a, 114a-M4 and SI-4): stated.** The anchors are `FastCompiler.cs` **L192-194** (the Eval goal ahead of
`options.IsModule`; was R1 L192-204) and `RT/JSCode.cs` L49-58 (a key with no goal, unchanged). 3b's rows read the
model's answers under whatever goal the parse took. They neither choose nor change the goal. `IsScriptAnnexBAliasName`
reads the eval flag, not the goal. Module code is strict, so it has no Script alias, and its wrapper names are no
references. *Recommend:* **3b is not the first 3x commit whose rows read the compile's goal.** 114a-M4 and SI-4 stay
carried past 3b, with reach `usage-from-eval.js` only and no gated input. *Not taken:* take M4 in 3b by changing
L192-194, which is a behaviour design-3b does not state.

**D-29 (120a, the comments): holds.** The five SyntaxValidation comments outside the folder are untouched by 3b's six
paths. *Recommend:* none in 3b. *Not taken:* none.

**D-30 (121a, R-3a-6): holds.** 3b takes Script aliases from the model only. It does not take the bridge's Annex B names
or AB1's rest, and does not declare VisitBlock. *Recommend:* state that 3b is not R-3a-6's commit. *Not taken:* taking
R-3a-6 in 3b, **[OWNER]** under 121a, since it is in Parser/Bridge, outside the folder.

**D-31 (8, the 100a probe): anchor gone, claim holds.** DirectEvalSupport L736-748 was deleted at commit 2. The library's
EA0007 refuses the shape (115a). *Recommend:* re-cite. *Not taken:* none.

**D-32 (risk 5, M7's throwing miss): new evidence.** 3a already calls `FunctionFactsOf` for every sloppy function
(`CreateFunction.cs` L347) and every eval arrow (VisitCallExpression L162), and every 3a step ran clean at c3a-r. M7's
`FunctionFactsOf(owner)` can throw only where 3a's would. *Recommend:* lower risk 5's miss to "covered by 3a's calls".
*Not taken:* none.

## 4. What this means for 3b's paths and mechanisms, in short

- **The paths.** The six declared paths hold, if the map and the alias list ride 3a's `MapResolutions` (D-02, D-22).
  No new path is needed. `Parse.cs` and `SharedTreeWalk.cs` stay undeclared.
- **Needs restating before mk-tree:**
  - the map's placement (D-02);
  - M2 as 3a's check (D-13);
  - M8's fallback source (D-14);
  - M3's gate on offsets (D-18), its thread-safe hand-over (D-19) and its fallback under 123a (D-20);
  - `arguments` kept out of the dispatch (D-06);
  - M1 and M4 recorded as having nothing to do (D-12, D-15).
- **Carried from the runs at 3a:** `3b-10` and `c3b3-09`'s 3a columns (D-24, D-25, under 119a). The three designed
  moves' previous answers hold at c3a-r.
- **Owner-reserved only as the not-taken alternatives of D-19 and D-30** (fixes outside the compiler folder). Every
  recommendation stays inside the folder and inside the rows design-3b states.
