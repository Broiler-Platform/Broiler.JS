# SJL-15.5 B-1 redo, stage RB-8 (paper only): items carried to commit 3b, or to the first 3x commit whose rows read the compile's goal

## 0. What this text is [S]

- **Written 2026-12-15 (about 02:10Z)** at stage RB-8, as the carried-items reader. It is paper only. Nothing was
  built, launched, committed, pushed or fetched, and no dotnet, node or v13 script ran. The commands were read-only
  `git show`, `git grep`, `git rev-parse`, `git log` and `git status` with `GIT_OPTIONAL_LOCKS=0` on
  `/home/user/js-sjl155`, and one `git log`/`git grep` on `/home/user/broiler.js`. Files were read with `sed`, `grep`,
  `cat` and `sha256sum`. The only file written is this one.
- **It edits nothing.** `s155/rb2c/design-3b.md` (`b78c9cae`, 820 lines; `rb2c/MANIFEST.sha256` `dfc86489`, all OK) is
  read only. This text is input to RB-8's dated amendment, beside the sibling readers' `rb8/design-to-code.md` and
  `rb8/lost3a-vs-real3a.md`. It does not repeat their anchor-by-anchor work, except where a carried item needs it.
- **Inputs, with their sums at reading:**
  - the records `sjl-rest2/common-rules-1118-reconstructed.md` (`0e2a4461`, 1082 lines; the session appended (lviii)
    after RB-7's `1b679ec3`);
  - `sjl-rest2/plan.md` (`21f97392`);
  - `s155/rb7-wf-output.md` (`ff94c300`; its `next_stage_facts` are this stage's facts);
  - the 3b package `s155/rb2c/`;
  - the 3a package: `s155/rb2b/design-3a.md` (`1777c696`) and `s155/rb6a/`. The `rb6a` texts are the amendments
    `dddcaf31` and `1226fca1`, the 124a amendment `9a1bf750`, the 123a record `70d0e25c`, the SI-2 mapping `4502a5a4`,
    the corrections `50358184`, the 125a text `1b5d3f24` and its correction-1 `03eacc6c`;
  - `s155/b1/c3a/paper-check-rb6c.md` (the step-e scan list), `s155/b1/notes/RB-6b-actions.log` L49-L69, and
    `s155/rb6b2-wf-output.md` L193;
  - `s155/v13/scripts/admit-v13.tsv` (`d38bb7a8`, 2332 lines);
  - 3a's recorded step-d outputs `s155/b1/c3a-r/d/snippets/` and their inputs `s155/b1/inputs/snippets-d-82/`;
  - code at **R2 = `524251153003ded79b3bb84b2d83f20ff719e410`**. Outside `docs/`, R2's tree equals commit 3a's
    (`5f29310f`, o3a-r4).
  - The sibling reader's `rb8/read/r2/*` copies were used for line reading after a `cmp` against `git show` at R2
    (VisitIdentifier.cs equal). The other anchors were read from `git show` at R2 directly.
- **Tags.** [code] = traced at R2. [run] = a recorded output (`b1/c3a-r`, `b1/c2r`). [records] = a records line or a
  hashed design text. [scan] = a recorded population scan (`paper-check-rb6c.md`). [inference] = reasoned, not traced
  to the end and not run. [S] = a session point, with its alternative not taken. **[OWNER]** = owner-reserved. Nothing
  here is asked or decided.
- **Paths:**
  - `C/` = `Broiler.JS/Broiler.JavaScript.Compiler/`
  - `E/` = `Broiler.JS/Broiler.JavaScript.Engine/`
  - `RT/` = `Broiler.JS/Broiler.JavaScript.Runtime/`
  - `BI/` = `Broiler.JS/Broiler.JavaScript.BuiltIns/`
  - `P/` = `Broiler.JS/Broiler.JavaScript.Parser/`
- **Status words** are the sibling reader's: holds, moved, changed, gone, new, conflict.
- **Placement words:**
  - **3b**: commit 3b's change or its reconciliation amendment.
  - **later 3x**: a later commit of the commit-3 series that owns the row.
  - **later engine work**: outside the compiler folder; a fix there is the owner's (77a, 83a, 103a).
  - **later cleanup**: a comment-only or dead-code change after the series (120a's form).
  - **records commit after 3b**: the next docs-only commit; (lviii) already sends three corrections there.

## 1. The answer 118a asks for: is 3b "the first 3x commit whose rows read the compile's goal"?

**Recommended reading [S]: no.**

- 3b's rows are RS1's `GetVariable` half, RS2's `With` entries and RS3 (design-3b 2; R2's README L1525).
- They read each reference's `Resolution` (its `Kind`, `Fallback.Kind` and `DynamicScopes`). They do not read or set
  the parse goal.
- The goal is chosen before any of 3b's code runs, at `C/FastCompiler.cs` L180-194 [code]. The Eval goal is taken
  whenever `isDirectEvalCompilation && context != null` (L180, L193), ahead of `options.IsModule` (L194).
- 3b reads `isDirectEvalCompilation` (in `IsScriptAnnexBAliasName`, design-3b 3.5), as the base already does in many
  places (L153-158, L208, L222). Reading the eval flag is not reading the goal.

So 114a-M4 and SI-4 stay carried, unchanged, to a later 3x commit. No text at R2 names that commit. RB-6a's first
amendment 3.1 (CR-01) found that neither design-3a's rows nor design-3b's take the parse goal [records].

**What 3b does change [inference].** 3b's dispatch makes the lowering depend on the answer's kind: Inherited (eval
code) or Global. The kind depends on the goal. So 114a-M4's shape lowers differently at 3b: a module body compiled while
eval code runs is parsed with the Eval goal, and its free names then answer Inherited where the Module goal gives Global.
The reach is the same single file, `test/language/expressions/dynamic-import/usage-from-eval.js`, which is in no gated
input [records: design-2 amendment 3.3]. 3b's amendment records this as a reading beside 114a-M4. It is not a
prediction.

*Alternative not taken:* read "rows that read the compile's goal" as "rows whose answers depend on the goal". That makes
3b the commit, and 3b would then have to take M4. That is a parse change at L192-194 outside design-3b's rows, and it
would move parse outcomes that need predictions and possibly allow rows. SI-4 also lies outside the folder (77a).

## 2. The items

Each item gives what the design (design-3b, or 3a's carried list) assumed, the anchor at R2, a status, the consequence
for 3b, and a placement with its reason. A recommendation is [S] with its alternative, unless marked [OWNER].

### CI-1. 114a-M4: a module body compiled while eval code runs is parsed with the Eval goal (118a)

- **Assumed:** 3a's first amendment 10.5 gives the anchor at R1 as `C/FastCompiler.cs` L192-204 (Eval goal at L202-203),
  with Parse.cs L41 mapping it to `BridgeGoal.Eval`.
- **At R2:** `C/FastCompiler.cs` L180-188 builds `evalContext`, and L192-194 choose the goal: `ParseGoal.Eval` at L193,
  ahead of `options.IsModule` at L194. 114a's empty defaults are at L168 and L180-188. `C/Syntax/FastCompiler.Parse.cs`
  L40 builds the request (eval context only for the Eval goal), and L45-47 map the goal to the bridge's.
- **Status:** moved. 3a's walk changed the line numbers; the text is the same.
- **3b's reach:** none to the goal choice. The answer-kind dependence is described in section 1 [inference].
- **Placement:** later 3x (the first commit whose rows take the parse goal), as 118a orders. 3b's amendment states "not
  3b" and records the reading of section 1.

### CI-2. SI-4 beside M4: the code cache keyed without the goal, and the tiering recompile (118a; (xliii)(2), (xliv)(4))

- **Assumed:** `RT/JSCode.cs` L49-58: the key is options, location, args and code, with no goal. Recorded as a reading.
  It lies outside the compiler folder.
- **At R2 (cache key):** `RT/JSCode.cs` L49-58 holds [code] (blob `5ae1e240` at 783e5759, R1, 3a and R2). The key is
  `OPTIONS` (which holds `IsModule` and `AllowTopLevelAwait`), `LOCATION`, `ARGS` and the code. It carries neither the
  Eval goal nor the eval-run flag.
- **At R2 (tiering recompile):** `BI/Function/JSFunction.cs` L399-447, `RecompileForTiering`. It re-parses
  `({source})` as a Script through `CoreScript.Compile` (L437-440), with a one-entry cache (L406-411) and the realm's
  compilation options. No goal or eval context is passed. The gate is `C/Declarations/FastCompiler.CreateFunction.cs`
  L617-631, which excludes `isDirectEvalCompilation` (L620), and `C/TieringRecompileContract.cs` L62.
- **New at R2 [code]:**
  - Direct eval compiles do not use the realm's cache. `C/DirectEvalSupport.cs` L18-29 is a `TransientCodeCache` that
    compiles every time.
  - design-3b 3.4 item 3 passes M3's flag "through the eval compile's code cache" [open there]. At R2 that is the
    transient cache, so the goal-less key is not met.
  - The tiering gate reads `cs.HasOuterFunctionCaptures` (L622). Only the base walk's `GetVariable` sets it
    (`C/Scope/FastFunctionScope.cs` L997). design-3b 3.1 already records that 3b skips that walk for a Global answer
    without storage, so 3b can change which functions tier. That is the tiering recompile's input, not its goal.
- **Status:** holds, with the new facts above.
- **3b's reach:** design-3b's M3 hand-over must stay on the eval compile's own request or the transient cache. If it
  used `JSCode`'s key, the key would need the flag, which is `RT/` and so the owner's.
- **Placement:** later, beside 114a-M4 (118a). 3b's amendment records:
  - the hand-over is pinned inside the compiler folder;
  - the tiering-gate input change, as a reading under design-3b 3.1's skipped side effect.

  [S] *Not taken:* measuring SI-4's reach now. The records name no population for it, and no gated input reaches a
  goal-mixed cache hit.

### CI-3. R-3a-1: an arrow's eval `var` with no outer declaration, read by a closure after the arrow returned (`3a-18`)

- **Assumed:** M2 makes no shadow for an undeclared name. E-2 (engine) would cover it.
- **At R2:** `C/Expressions/FastCompiler.VisitIdentifier.cs` L106-107 (`outer == null` returns false) and L469-476 (the
  run-time lookup).
- **Run:** `3a-18` printed `ReferenceError:undefined` at c3a-r/d and was admitted away by 125a [run; records].
- **Status:** holds.
- **3b's reach [inference]:** the closure's reference answers Dynamic(SloppyDirectEval) with a Global fallback.
  - `TryResolveEvalShadow` still runs first (L456) and returns false.
  - 3b's dispatch then takes the Global route with no storage, which is the run-time lookup the base takes.
  - So it is unmoved.
- **Placement:** later engine work (E-2, `E/CallFrames.cs` L512-529, blob `e0aab1dc` unchanged). A fix there is the
  owner's (77a, 103a). Not 3b.

### CI-4. R-3a-2: deep tail recursion in a held frame (`3a-24`, `3a-37`), with 124a's hold

- **At R2:** the predicate is `C/Syntax/FastCompiler.Resolutions.cs` L526-531 (`HoldsFrameBindings`). The hold is
  `C/Declarations/FastCompiler.CreateFunction.cs` L474-475 and L496-511:
  `TryFinally(holdsFrame ? TryFinally(body, Empty) : body, Pop)`.
- **Run:** both rows print `RangeError`, exit 0, at c3a-r/d. They are admitted at `admit-v13.tsv` L2318 and L2324
  [run; records].
- **Status:** holds.
- **3b's reach:** none to the hold. 3b declares neither CreateFunction.cs nor the predicate.
  - The references in the two snippets (`g`, `n`, the `eval` callee, the nested arrow's `arguments`) keep the same
    storage under 3b's dispatch [inference].
  - The output is the exception's name, which does not depend on depth unless the process aborts.
  - The full reading is in CI-20 and CI-21.
- **Placement:** later engine work (E-3, `BI/Function/JSFunction.cs` L1038-1055, the trampoline). Not 3b.

### CI-5. R-3a-3: a holder arrow at program scope or at eval code's top level, where no compile-time binding lies outward

- **At R2:**
  - Eval code's top level: the read goes to `VisitIdentifier.cs` L396-399 (run-time lookup), before any static lookup.
  - Program scope: when 3a's route (L362, `TryGetArgumentsRoute`, `Resolutions.cs` L323) declines, the read reaches
    `TryGetStaticIdentifierVariable` at L417, and the write reaches it at
    `C/Expressions/FastCompiler.VisitAssignmentExpression.cs` L219 (after L198-201 and L212-217).
- **Status:** **conflict.** design-3b 5 says "3a's residuals ... unchanged by 3b [inference: 3b changes no holder, frame
  or walk]". But 3b replaces the body of `TryGetStaticIdentifierVariable` (design-3b 3.1), and at R2 that function is
  the program-scope fallback for `arguments` at L311, L417 and L219.
  - A program-scope `arguments` answers Global, or Dynamic with a Global fallback (the model; 117a amendment 4.4).
  - 3b's route there is the run-time lookup. 3a's is the walk, which finds the root's materialised object when an
    earlier top-level read made one (R-3a-5 and R-3a-8's case (ii)).
  - So R-3a-3's program write form and its read can change at 3b [inference]. No snippet has the program form; `3a-50`
    is the eval form, which is unreached.
- **Recommendation [S]:** 3b's dispatch leaves the name `arguments` to 3a's route and the base's walk. Design-3b already
  keeps a name test for `arguments` in `TryResolveEvalShadow` (3.3, M5); the dispatch can mirror it. Then R-3a-3, R-3a-5
  and R-3a-8 stay exactly as 3a recorded them, and nothing new is predicted for them.
  *Alternative not taken:* let the dispatch reach them, trace each, and predict the moves. Each is an undesigned step-d
  shape with no snippet, and a snippet added for it would change what step d compares, which is [OWNER].
- **Placement:** later 3x (FF3's materialisation, the `arguments` binding rows). 3b only keeps it unchanged.

### CI-6. R-3a-4: the `arguments` chain's limits; (i) a `With` entry between two of 3a's entries

- **Assumed:** design-3a 3.3 (L498-504) and section 4 (L784) give part (i) to "RS2's `With` part (3b's)": a holder or an
  eval boundary inside a `with` that is inside another holder or boundary. Part (ii) is a holder whose parameters hold a
  direct eval.
- **At R2:** `C/Syntax/FastCompiler.Resolutions.cs` L431-506 (`ArgumentsChain`) and L508-520 (`CreateHolderArguments`).
  `VisitIdentifier.cs` L362-366 applies the with lookup only for the innermost entry (`InnermostIsWith`).
- **Status:** **conflict.** design-3a hands (i) to 3b, but design-3b neither takes it nor names it.
  - design-3b 3.4 item 1 sends a reference with a `With` entry to the base walk.
  - At R2, though, an `arguments` reference with 3a's entries never reaches that dispatch: it returns at L362-366
    first.
  - No population reaches (i) or (ii) [records: design-3a section 4, simulation].
- **Recommendation [S]:** 3b's amendment records R-3a-4 (i) and (ii) as **not taken by 3b**, with this reason: 3b's
  `With` mechanisms are the eval callee and eval code's Inherited `arguments` (3.4 items 2-3); the compiled `arguments`
  chain stays 3a's; and no gated input reaches either shape. Place both at the later 3x commit that owns the `arguments`
  binding (FF3 / AB1's rest).
  *Alternative not taken:* take (i) in 3b, routing the with lookup at each `With` entry between 3a's entries (a change to
  Resolutions.cs `ArgumentsChain`). It is a designed move with no gated input, and its evidence would need a new
  snippet, which is [OWNER].

### CI-7. R-3a-5: a Script's own top-level `arguments` reads the root's materialised object (122a)

- **At R2:** `VisitIdentifier.cs` L453 (the end of the `arguments` branch) and `MaterializeArgumentsBinding` L522-566.
  It was L426 and L478-522 at R1.
- **Run:** `3a-10` and `3a-21` field 2 print `object` at c3a-r/d (122a's EXPECT values `function|object` and
  `param|object`) [run].
- **Status:** moved (+27 lines from 3a's route comment and call at L354-366).
- **3b's reach:** none. The top-level read returns at L453, inside the `arguments` branch (L349-454), before the static
  lookup at L463 that 3b's dispatch replaces [code]. Its spread into program-scope arrows is CI-5 and CI-10.
- **Placement:** later 3x (FF3), a recorded base deviation ((l), 122a). Not 3b.

### CI-8. R-3a-6 and 121a: the parser bridge's Annex B names for an arrow ignore the arrow's parameters

- **At R2:** `P/Bridge/BridgeScopes.cs` L27-30 (doc), L172 and L188 (`RegisterAnnexB`). The blob is `5bf03ef9` at
  783e5759, R1, 3a and R2 [code]. `3a-38` prints `undefined` at c3a-r/d (121a's EXPECT) [run].
- **Status:** holds.
- **3b's reach:** none. 121a names R-3a-6 "for the first commit that takes AB1's rest or the bridge's Annex B names".
  3b takes neither:
  - design-3b 2 leaves "AB1's other aliases (a later 3x commit's)";
  - 3.5 reads the **model's** Script-scope aliases only (`programAnnexBAliasNames`), and does not take reading the
    bridge's `program.AnnexBFunctionNames` (not taken (a), 53b);
  - an arrow's Annex B names are function-level, not Script-scope.
- **Placement:** later 3x (AB1's rest). The bridge fix lies outside the compiler folder and is the owner's (121a, 83a).

### CI-9. R-3a-7: the lexical-flagged body copy of `var arguments` blocks the copy-out (`3a-41`)

- **At R2:** `C/Statements/FastCompiler.VisitBlock.cs` L98-102 (`scope.CreateVariable("arguments", ..., newScope:
  true)` at L101). It was L84-88 at R1.
- **Status:** moved.
- **3b's reach:** none; 3b does not declare VisitBlock.cs.
- **Placement:** later 3x (AB1's rest / FF4), a recorded base residual ((l)).

### CI-10. R-3a-8: a program-scope arrow eval boundary's `arguments` read, compiled after a top-level read (M2 case (ii))

- **At R2:** `VisitIdentifier.cs` L408-429. With 3a's route declining (`Resolutions.cs` L455-458: the Script root
  "holds no binding the model names ... which the chain never takes (case (ii))"), L417's static lookup finds the root's
  materialised object, so `object` [code; records 117a amendment 4.4, "L390-391" at R1].
- **Status:** **conflict.**
  - Under design-3b 3.1 the reference answers Dynamic(SloppyDirectEval, the arrow) with fallback Global, so
    `TryGetStorageByKind(Global)` returns false.
  - The read then falls to L426-429 (the run-time lookup). That finds the eval's `var arguments` on the arrow's frame
    (rule (b)): `number`.
  - So it moves `object` -> `number`, toward the edition and node [inference, not run].
  - No snippet has the shape (R-3a-8: "none").
- **Recommendation [S]:** as CI-5: 3b's dispatch leaves `arguments` alone, so R-3a-8 stays a recorded base deviation.
  *Alternative not taken:* take the toward move. It has no snippet, and it is compile-order dependent (case (i) vs (ii)).
- **Placement:** later 3x (FF3 / the materialisation), with R-3a-5.

### CI-11. Step-e scan shape SI-4 ((lii)): `delete arguments` in a holder arrow at program scope or at eval code's top level

- **At R2:** `C/Expressions/FastCompiler.VisitUnaryExpression.cs` L67-80 folds only for a non-arrow `RootScope.Function`.
  Otherwise L82 calls `TryGetStaticIdentifierVariable`. The blob is `ea18075f`, unchanged base to R2.
- **Status:** holds.
- **3b's reach [code reading, not run]:** the L82 call is 3b's dispatch.
  - At 3a the walk finds the holder's binding (`IsEvalShadow`, L102-104), so the delete becomes `DeleteIdentifier`
    (L108).
  - At 3b the answer is Dynamic(BlockFunction) with a Global fallback, so there is no storage and the delete becomes
    `DeleteIdentifier` (L83-84).
  - The same call is emitted, so it is unmoved.
- **Population:** none in a holder [scan: RB-6c 2.3, 63 `delete arguments` sites, `holder-in-chain=False` for all].
- **Placement:** later 3x with R-3a-3. 3b's amendment records the reading.

### CI-12. Step-e scan shape SI-6 ((lii)): a block-level or switch-case non-lexical `function arguments` at Script or global-eval top level

- **At R2:** `Resolutions.cs` L462-466 classes such a binding global-backed.
- **Status:** holds.
- **3b's reach [inference]:**
  - design-3b 3.5 fills `programAnnexBAliasNames` with every Script-scope `BlockFunctionAlias`, and that may include
    `arguments`. If it does, `GlobalAnswerHasStorage("arguments")` is true.
  - That matters only where an `arguments` reference reaches the dispatch: L311 and L417 (arrows), after 3a's route
    declines. There the walk finds the same VisitProgram binding 3a's walk finds, so it is unmoved.
  - With CI-5's exclusion it is not reached at all.
- **Population:** 0 real shapes [scan: RB-6c 2.3].
- **Placement:** later 3x. 3b's amendment states whether `arguments` can enter the alias list. Recommended [S]: CI-5's
  exclusion makes the list's content irrelevant for `arguments`. *Not taken:* filtering `arguments` out of the list
  instead.

### CI-13. Step-e scan shape C-2 (RB-6b2 corrections C-2; (liii) SP-C1)

- **Assumed:** the shape is a holder or SloppyDirectEval-first eval arrow in the parameter expressions of an arrow whose
  direct eval is in its body only.
- **At R2:** `CreateFunction.cs` L348-352 marks the boundary. `Resolutions.cs` L144-172 (`EntryReason`) and L293-321
  (`CheckCrossedBoundaries`) throw on a mismatch. `VisitIdentifier.cs` L109 calls the check for every name that passes
  L37-39.
- **Status:** holds.
- **3b's reach [code reading]:** design-3b 3.3 (M5 RESTORE) narrows `TryResolveEvalShadow`'s name test (L37-39) to
  `arguments`. So the names `eval` and `undefined` newly reach `CheckCrossedBoundaries` (`this` and `super` are never
  `Identifier` references). That widens C-2's exposure to those two names in a C-2 boundary's parameter expressions.
- **Population [scan]:** RB-6c's scan found:
  - one test262 C-2 boundary, T052239, whose parameter expressions are the literals `""` and `false`;
  - two snippets, `3a-48` and `3a-49` (only `a` in their parameters).

  The scan covered `snippets-d-82`, which holds 3b's 17 and c3b3's 10. So no gated input holds `eval` or `undefined`
  there.
- **Placement:** 3b's amendment records the widened name set and this scan reading. A rescan is needed only if the
  amendment changes the name test otherwise. Later 3x for the shape itself.

### CI-14. Step-e scan shape SI-3 ((liii)): a chain ending Partial at an existing arrow eval shadow of `arguments` leaves that boundary uncompared

- **At R2:** `Resolutions.cs` L448-454 (the break at an own eval shadow, before `crossed.Add` at L468-469) and L368-404
  (`CheckHolderChain`).
- **Status:** holds.
- **3b's reach:** none. 3b changes neither `ArgumentsChain` nor `CheckHolderChain`, and the name `arguments` keeps 3a's
  route.
- **Population:** 0 [scan].
- **Placement:** a known coverage limit of 3a's own check ((liii)), carried to the later 3x commit that owns the chain.

### CI-15. 120a: the five comments outside the compiler folder that name `SyntaxValidation`

- **At R2 (each holds at its line):**
  - `Broiler.JS/Broiler.JavaScript.Ast/AstVariableDeclaration.cs` L20
  - `Broiler.JS/Broiler.JavaScript.Ast/AstMapVisitor.cs` L24
  - `P/Bridge/BridgeTokens.cs` L29
  - `Broiler.JS/Broiler.JavaScript.Portable.Compiler/PortableCompiler.cs` L18
  - `Broiler.JS/Broiler.JavaScript.Integration.Tests/Issue695Tests.cs` L33

  `git grep` at R2 finds them unchanged [code].
- **Status:** holds.
- **3b's reach:** none. All five lie outside the compiler folder.
- **Placement:** later cleanup after the commit-3 series, proposed then with its own design and checks (120a: "stay
  through 3a and 3b"). 3b's carried list names them.

### CI-16. S-4 inside the compiler folder: `<see cref="SyntaxValidation"/>` in `C/ForLoopPreparation.cs` L17

- **Status:** holds.
- **3b's reach:** none; 3b does not declare the file.
- **Placement:** later compiler-folder cleanup, or a 3x commit that declares the file (SP-12).
- **Related lines (not stale):** `C/FastCompiler.cs` L165 and L455-456 and `C/DirectEvalSupport.cs` L619 name the
  deleted class as history ("which commit 2 deletes", "the check the deleted SyntaxValidation made"). They are
  accurate and not items.

### CI-17. RB-6b2 SI-1 ((liii)): comments overstating where the holder chain is compared

- **At R2:** `C/Syntax/FastCompiler.Resolutions.cs` L288-292 (`CheckCrossedBoundaries`' comment: "its chain compared at
  the holder's own references by CheckHolderChain") and L360-366 (`CheckHolderChain`'s summary). Under correction C-1,
  the comparison is made at BlockFunction-first references only.
- **Status:** holds.
- **3b's reach:** 3b declares Resolutions.cs (design-3b 3.0: `MapNameReferences`, `NameReferenceOf`, `NameReference`).
- **Recommendation [S]:** fold the two comment corrections into 3b's change of Resolutions.cs. They are comment-only and
  no behaviour or check output changes. 3b is the next change of that file made for another cause, which is (liii)'s
  condition read for a new commit, since 3a cannot be remade.
  *Alternative not taken:* a later compiler-folder cleanup.

### CI-18. 123a: the overlay rule (eval shadows named `arguments` left out of `GetWithFallbackVariables`), against 3b's `With` lowering

- **At R2:**
  - The rule: `C/Scope/FastFunctionScope.cs` L710-742, with the test at L732 and its comment at L723-726.
  - `GetVisibleVariables` (L670-698) already leaves every eval shadow out.
  - Consumers: `C/Expressions/FastCompiler.VisitCallExpression.cs` L665-672 (the direct-eval overlay, used at L113)
    and L688-695 (the with overlay, called by `Statements/FastCompiler.VisitWithStatement.cs` L34).
  - The mechanism the rule prevents is `E/JSContext.cs` L1161-1163 (`Register` writing an initialised frame binding).
- **Status:** holds.
- **3b's reach:**
  - (a) design-3b 3.4 item 1 (a reference under `with` takes the base walk) and item 2 (the eval callee's `this`)
    change neither overlay's content, so the rule carries unchanged [code reading].
  - (b) **Conflict [inference, not traced to the end]: 3.4 item 3, the M3 plan.** design-3b builds the plan when "a
    `With` entry precedes, in the callee's `DynamicScopes`, the Parameters or Function scope of the function that owns
    `arguments`". The plan consults those with objects, then "the function's `arguments` binding".
    - That text predates 3a's holders and arrow shadows of `arguments` (design-3b was written over design-3a's paper,
      against 783e5759).
    - At R2 a 3a binding can lie **between** the eval and the with: a holder arrow
      (`{ function arguments(){} }`), or an arrow eval boundary whose eval declares `var arguments`, made inside the
      with.
    - For example: `function f(){ with({arguments:1}){ return (() => { { function arguments(){} } return typeof
      eval('arguments'); })(); } }`. The edition answers `function`, the holder's alias.
    - A plan that reads the with object first gives `number`, which is away.
    - What eval code reaches for such a binding is decided at run time through the frame lookup
      (`TryResolveDirectEvalBinding`, `E/JSContext.cs` L699-743), not the overlay, because 123a and L685 keep 3a's
      `arguments` shadows out of both overlay lists.
- **Recommendation [S]:** 3b's amendment re-derives M3's gate against 3a's entries.
  - No plan is built, or the plan's with list ends, at the first entry 3a lowers for `arguments` (BlockFunction, or an
    arrow's SloppyDirectEval), as `TryGetArgumentsRoute` routes "by the first entry 3a lowers" (`VisitIdentifier.cs`
    L354-361).
  - The plan's fallback is the base route (eval code's run-time lookup, which finds 3a's frame binding), not a
    function-binding read.
  - 123a's rule then carries unchanged.
  - Add the two shapes to the step-e scan list (a scan is paper only).

  *Alternative not taken:* keep the gate as written and record the shapes as a residual, if the scan finds no population
  holding them. **[OWNER] note:** a new snippet for these shapes at step d, or a development-check-only twin, changes
  what a step compares (94a, 89a). Put it to the owner from Q-155-86 only if the session wants run evidence.
- **Placement:** 3b.

### CI-19. 124a: the held frame (inner try/finally), against 3b's changes and tail calls

- **At R2:** see CI-4 for the hold and the predicate. The tail-call rule is the IL generator's (124a 2.4). The
  non-%eval% fallback is `C/DirectEvalSupport.cs` L131-141: `tailCall ? new JSTailCall(callee, arguments) :
  callee.InvokeFunction(arguments)`. The eval call is emitted at `VisitCallExpression.cs` L220, with `tailCall` left to
  the IL generator.
- **Status:** holds.
- **3b's reach [code reading, inference where marked]:**
  - (a) 3b changes no held predicate and declares no CreateFunction.cs, so the same frames are held.
  - (b) 3b's 3.4 item 2 changes only the argument list's `this`. Both the JSTailCall path and the InvokeFunction path
    carry that same `Arguments`, so a held (non-tail) and an unheld (tail) eval-named call give the same `this`.
  - (c) Every call that builds an M3 plan stands either:
    - inside a `with` body in the owner function, which a nested real try/finally makes non-tail (124a 2.4, the
      `VisitWithStatement` rule); or
    - in an arrow made under such a with whose own body holds the eval, which 124a clause (ii) holds (`3b-14` is in
      124a's table as held).

    So the `[ThreadStatic]` hand-over never meets a proper tail call [inference]. A parameter-initialiser eval is never
    in tail position.
  - (d) 3a-24 and 3a-37 are unmoved (CI-4).
- **Placement:** 3b's amendment records (a)-(d) as a reading. Nothing moves.

### CI-20. 125a's global admission rows and (lv) M-2: a 3a-24/3a-37 drift at 3b

- **At R2 (records):** `s155/v13/scripts/admit-v13.tsv` L2304-2332 (29 `d|snippet` rows, exact sums; 3a-24 at L2318 and
  3a-37 at L2324), list `4fc1838b`. 3a's step-d outputs at c3a-r/d equal those sums [run]. R2's README L1539-1542
  names the 6 away answers, which "remain for commit 3b or later engine work, as answer 77a directs".
- **Status:** holds.
- **Consequence for 3b:**
  - (a) Under (lv) R-1 the rows are global: at 3b each of the 29 needs no allow row while its output is unchanged
    against 3a (`b1/c3a-r`). Any **change** of one of the 29 at 3b is a move against 3a that no allow row covers, so it
    is a step-d STOP.
  - (b) Under (lv) M-2, a 3a-24/3a-37 drift (the stack-depth-dependent RangeError) is an **unpredicted step-d STOP and
    a new owner question** from NEXT_Q Q-155-86. Q-155-85 was released unused under (lvi).
  - (c) 3b predicts all 29 unmoved [inference: CI-4; CI-5's exclusion keeps 3b off the `arguments` paths that
    `3a-01`..`3a-08`, `3a-10`..`3a-51` read].
- **Placement:** 3b's prediction lines and paper check. Drafting Q-155-86's text is a session point, drafted only if the
  drift occurs.

### CI-21. The lost 3b's e-annexb-neg 16-row STOP (82a/83a), its re-derivation, and whether the reconciled design fixes the cause

- **History [records]:**
  - c3b2 (940a72da over the lost R2 b5869e9b) stopped at e-annexb-neg on 16 rows: 8
    `annexB/language/eval-code/direct/global-*-eval-global-existing-block-fn-update.js` x original/terser, passed ->
    failed (records L403-L416, L848).
  - 83a ordered a model read, a fix inside the compiler folder, and a retake (L480).
  - The B-1c2s judge found the cause: RS3 sent a Script's Annex B alias with a Global answer to `ResolveIdentifier`,
    which reads the engine's `globalVars` mirror (stale after a global-level direct eval) before the property (L501-L516).
  - The writer re-derived e-annexb-neg 2102, e-eval-neg 694 and e-class-neg 5924 rows equal to 3a's (L579-L584).
- **At R2:**
  - The alias's storage is the global property: `C/Statements/FastCompiler.VisitProgram.cs` L283-296, `vs.Expression =
    JSVariableBuilder.Property(...)` at L296 [code, holds].
  - The run-time lookup is `E/JSContext.cs` L1625 (`ResolveIdentifier`), L1656 and L1667
    (`ResolveIdentifierWithoutWithScopes`); `TryResolveDirectEvalBinding` is L699-743.
  - At 3a there is no dispatch, so the 8 files' Script-level reads take the walk (`VisitIdentifier.cs` L276-301 ->
    L463). c3a-r's e-annexb-neg is 2102 rows equal to c2r and `$REF` [run], so the 16 pass at 3a.
- **Status:** changed. design-3b 3.5's fix sits on pieces that do not exist at R2:
  - `IsHostArgumentName` and `argsList` as a field (at R2 `argsList` is a constructor parameter only: `C/FastCompiler.cs`
    L120-131, used at L265-295, L334 and L359);
  - `programAnnexBAliasNames`.

  3b adds all three; design-3b 3.0 and 3.5 already say so. The model is in the constructor's hands at L192-198, so the
  alias list can be filled there from `model.Scopes`. `ArgumentsAliasVarScopeOf` (`Resolutions.cs` L229-243) is the 59b
  walk to reuse without its `arguments` filter. The tree is not needed for this [code].
- **Does the reconciled design fix the cause?** Yes, for the cause's trigger, as far as paper shows [inference]:
  - Site (a) keeps the property storage for every Script alias the model lists, so the 8 files' Script-level references
    read the property as 3a does. Their `f` is a model-listed Script-scope `BlockFunctionAlias`, with no later lexical
    declaration.
  - Sites (b) and (c) keep 3a's forwarding and fold.
  - The prediction stays e-annexb-neg 2102 rows equal to `b1/c3a-r`'s, with the 16 passed. Any e-step move in either
    direction is a STOP (Q-155-7; design-3b 9.5).
- **What the fix leaves [run, new at R2]:**
  - (1) The engine's stale mirror (R-3b-12) is live at 3a already. `c3b3-09` prints `2:2:1` at c3a-r/d (and at c2r): its
    indirect eval's global read gets the first function, where the edition and node give `2:2:2`. That is the second
    registered cell design-3b 5 named [inference]. It stays outside the compiler folder: later engine work, a fix the
    owner's (83a).
  - (2) R-3b-13 (an alias the bridge admits and the model refuses) keeps the cause's mechanism at 3b: a Global answer
    sent to `ResolveIdentifier`. `3b-17` prints `function:2` at c3a-r/d [run]; design-3b leaves its 3b answer
    unpredicted. At step d an unpredicted change is a STOP. **Recommended [S]:** trace `3b-17` on paper before mk-tree,
    with c3b3-09's field 3 as evidence that the mirror can be stale, and predict it or record the STOP risk in the
    paper check.
    *Alternative, **[OWNER]**:* design-3b 3.5's not-taken remedy (`GlobalAnswerHasStorage` also true where the walk finds
    VisitProgram's Annex B binding). It reads the bridge's list, which reads 53b ("read the model's answer") differently.
  - (3) 79a's rows and 82a's frozen allow file are moot under 89a (`admit-v13.tsv` holds no `w06`, `y03` or `w15` row
    [records]).
- **Placement:** 3b.

### CI-22. 119a: design-3b's "3a (previous)" column for `3b-10`, re-derived with `c3b3-09`'s fields

- **At R2 [run, c3a-r/d]:**

  | Snippet | 3a output |
  |---|---|
  | `3b-10` | `6:function:true:function:function` (the edition's and node's answer) |
  | `c3b3-09` | `2:2:1` |
  | `3b-14` | `object` |
  | `3b-02` | `false:undefined` |
  | `3b-08` | `undefined` |
  | `3b-17` | `function:2` |
- **Status:** changed.
  - design-3b 7.3 and R-3b-8 predict `3b-10` as `5:number:false:number:number` "at 3a and 3b", kept "at 3a's lowering,
    off the edition". The 3a half is the failed inference 119a records.
  - The design's 3b value rests on the same inference.
  - **R-3b-8's "kept at 3a's lowering, off the edition" is withdrawn**: 3a's lowering of this shape is on the edition.
- **Consequence:** if 3b produced design-3b's `3b-10` value, it would be an away move against 3a, and so a step-d STOP.
- **Re-derivation [inference, to trace in the amendment]:**
  - `g`'s `f++` reaches `InternalUpdateExpression.cs` L80, which is 3b's dispatch. The answer is Dynamic(SloppyDirectEval
    g) with fallback Global.
  - Site (a) gives "the walk ... as it is now" when `f` is a listed Script alias. The walk is the one 3a runs at the same
    call, so it takes 3a's route. Without storage it is the run-time lookup.
  - Either way, it is predicted **unmoved at 3a's `6:function:true:function:function`**.
  - `c3b3-09`: field 1 is the control; field 2 is direct eval code (Inherited: walk); field 3 is indirect eval code
    (`isDirectEvalCompilation` set by `JSGlobal.cs` L145, so `IsScriptAnnexBAliasName` is false and the lookup is the
    run-time one, as at 3a). Predicted **unmoved at `2:2:1`**.
- **Placement:** 3b (119a orders the re-derivation in 3b's reconciliation). The development expected file takes these
  values. `snippets-3b/expected.tsv` is not edited (117a's pattern).

### CI-23. 77a/103a: the engine fixes E-1 to E-3, the recorded away residuals, and 3a's six admitted wrong answers

- **At R2:**
  - E-1: `E/JSContext.cs` L699-743, `TryResolveDirectEvalBinding`. It reaches the program-scope walk (`3a-25`,
    `3a-27`).
  - E-2: `E/CallFrames.cs` L512-529, `CaptureDirectEvalBindings`. It reaches the RS2 escape (`3a-15`) and R-3a-1
    (`3a-18`).
  - E-3: `BI/Function/JSFunction.cs` L1038-1055, the trampoline. It reaches R-3a-2 (`3a-24`, `3a-37`).
  - All three blobs are unchanged from base to R2 [code]. F5, X4, R-3 (e), X3-K (both forms) and X3-N are lost shapes,
    carried by name (rules L428; design-3a section 4).
  - README L1542: "The answers that are known to be wrong remain for commit 3b or later engine work".
- **Status:** holds.
- **3b's reach:** none. 3b changes no engine file (design-3b 3.6), and the six away outputs are pinned by 125a's exact
  rows (CI-20).
- **Recommendation [S]:** 3b takes none and the group stays with later engine work, as 103a kept 3a in the folder.
  *Alternative, **[OWNER]**:* any engine fix in 3b (a fix outside the compiler folder: 77a, 83a, 103a). An in-folder
  escape fix (77a's not-taken "patch 04") would also move `3a-15`, a STOP against its 125a row.

### CI-24. 3a's carried list: items placed "3b or a later cleanup" in a file 3b declares (`C/DirectEvalSupport.cs`, unchanged R1 to R2)

- **(a) S-3 (c): `EvalOptions`** at `C/DirectEvalSupport.cs` L606-611 ("It has no reader since commit 2 ... left for
  commit 3"). `git grep` at R2 finds no reader [code]. Status: moved (L604-611 at R1).
  **Recommendation [S]:** 3b deletes the property and its doc comment. It is a declared file, the code is dead, and it
  has no behaviour. *Not taken:* a later cleanup.
- **(b) SI-3 (b): "the same list is the model's answer"** at `C/DirectEvalSupport.cs` L156-162. It is not literally
  true: for a flattened nested eval, the model's chain puts an empty record for the outer eval program in front of the
  outer's records; for strict outer code the chain is empty and does not inherit [records: RB-5-2a3 SI-3]. Status:
  holds (L159-162 at R1, which the amendment cites).
  **Recommendation [S]:** 3b rewords it in place: "so the list behaves as the model's answer (an empty record for the
  outer eval program ahead of the outer's records; for strict outer code an empty chain that does not inherit)".
  *Not taken:* a later cleanup.

### CI-25. 3a's carried list: items placed with a later 3x commit, in files 3b declares or touches

- **`CaptureDirectEvalPrivateNames`:** `VisitCallExpression.cs` L773-787 ("kept, not deleted, so that commit 1
  deletes nothing commit 3 owns"). Placed with PN1's 3x commit or S-3's cleanup. Deleting the chain needs CreateClass.cs.
- **FF1's forward reference:** `C/FastCompiler.cs` L455-456 ("commit 3 reads FunctionFacts.IsStrict in place of
  HasUseStrictDirective"). Placed with FF1's 3x commit.
- **The two jump fallbacks:** `C/FastCompiler.cs` L565 and `C/Statements/FastCompiler.VisitBreakStatement.cs` L17 ("No
  label found"). Placed with the 3x commit that reads `TargetOf`.
- **`Execute`'s `lexicalBindings`, `parameterBindings` and `catchParameterNames` and their `Capture*` helpers:**
  `C/DirectEvalSupport.cs` L105, L115 and L127 (the three overloads), L186 and L467-470; `VisitCallExpression.cs` L111,
  L115, L209 and L747-758. Placed with the 3x commit that takes the `Execute` signature.
- **Status:** holds (moved lines only).
- **3b's reach:** none, provided 3b adds M3's run-time half as its own helpers (`ResolveInheritedArguments`,
  `ResolveInheritedArgumentsCallee`, `TakeInheritedArgumentsThis`, design-3b 3.0) without changing `Execute`'s
  signature.
- **Recommendation [S]:** 3b's amendment states that it leaves `Execute`'s signature unchanged. If it changed the
  signature, 3b would become "the 3x commit that takes the Execute signature" and would owe these parameters' removal.
  *Not taken:* passing M3's flag as a new `Execute` parameter.

### CI-26. Carry-forward 7, its `parameterBindings` part (reading (t): "the parameterBindings gap ('arguments' left out of FDI's parameterBindings) is carried to A-3's records")

- **At R2:**
  - `C/Declarations/FastCompiler.CreateFunction.cs` L965-994, `CollectDirectEvalParameterBindings`. It adds `arguments`
    only when a non-arrow body hoists or lexically declares it (L975-990), never the function's implicit `arguments`
    (FunctionDeclarationInstantiation step 22.f).
  - It is passed at `VisitCallExpression.cs` L115 and L747-758.
  - The run time reads it only for the name `eval` (`DirectEvalSupport.cs` L467-470), since commit 2 deleted the
    compiler's own check.
  - The 100a shape (`var arguments` by an eval in a parameter initialiser) is refused by the library (EA0007, 114a/115a)
    [records].
- **Status:** holds, and open. (lvii) OP-8 kept it open at R2. Its part was discharged at the lost R2 only [records].
- **3b's reach:** none. 3b does not change parameter-binding capture.
- **Recommendation [S]:** the records commit after 3b records the fresh reading, which discharges 7's part:
  - the gap still stands in the compiler's list;
  - since commit 2 no compiler check reads `arguments` from it;
  - the library refuses the shape by the caller's records.

  This goes beside (lviii)'s three corrections. *Not taken:* keep it open until the 3x commit that removes
  `parameterBindings` (CI-25).

### CI-27. Carry-forward 35: admission files filed by R2's route at n+2b

- **At R2 (records):** README L1544-1548 ("The texts behind it ... stay on the backup branch"); (lvii) OP-7: 125a's text
  goes with 35's files at n+2b. `admit-v13.tsv` holds no 3b row.
- **Status:** holds.
- **3b's reach:** design-3b 7.3 and 10 predict three designed toward moves (`3b-02`, `3b-08`, `3b-14`). Their 3a
  answers are confirmed at c3a-r/d: `false:undefined`, `undefined`, `object` [run].
  - No record admits them against the reference, so under 101a's form 3b's step d stops on them (Q-155-7).
  - A dated admission text and a v13 list change then follow, as 125a's did.
- **Recommendation [S]:** any such 3b dated text joins carry-forward 35's list for n+2b. 3b's reconciliation names it
  there now, conditionally. *Not taken:* filing it in the records commit after 3b. By (xlvii)(3)/(4), a text is filed
  only when it names a filing.
- **Placement:** later (n+2b).

### CI-28. 90a and (lvi): step c's fail-then-pass at 3b

- **At R2 (records):** 90a covers "the redo's commits 1 to 1c, 2, 3a and 3b". (lvi): "Later PREDICTION lines and paper
  checks (3b's first) derive the 90a count from cmd_stepc_class: 'stop=1 or 2, the timing key only (ref, and prev where
  A3_PREV is set)'". `A3_PREV` = `b1/c3a-r` (commit-id `3a 5f29310f`; label map `c9f5ff20`, c -> c-35c).
- **Status:** holds.
- **Consequence:**
  - 3b's step-c PREDICTION reads `stop=0` at a passing first taking. A timing-only failure reads `stop=2` (ref and
    prev), the stage continues, and the label map takes the passing rerun.
  - Both takings failing stops to the owner.
  - The test's sources hold no `Identifier` reference (design-3b 6; `DeclarationDenseSourceTests.cs` blob unchanged
    [records: sibling reader]).
- **Placement:** 3b's paper check and prediction lines.

## 3. Summary of placements

| Placement | Items |
|---|---|
| **3b** (code or amendment) | CI-17 (Resolutions.cs comments), CI-18 (M3 gate against 3a's entries), CI-21 (the B-1c2s fix; 3b-17 traced), CI-22 (3b-10 and c3b3-09 re-derived), CI-24 (EvalOptions deleted; "same list" reworded); readings recorded for CI-1, CI-2, CI-5/CI-10 (`arguments` kept off 3b's dispatch), CI-11 to CI-13, CI-19, CI-20, CI-28 |
| **later 3x** | CI-1 and CI-2 (114a-M4, SI-4: the first commit whose rows take the parse goal; not 3b), CI-3 to CI-10 (R-3a-1 to R-3a-8 as residuals), CI-11 to CI-14 (the scan shapes), CI-16, CI-25 |
| **later engine work** (a fix there is the owner's) | CI-3 (E-2), CI-4 (E-3), CI-21's R-3b-12, CI-23 (E-1 to E-3, F5, X4, R-3 (e), X3-K, X3-N, the six admitted wrong answers), CI-8's bridge fix (Parser) |
| **later cleanup** | CI-15 (120a's five comments), CI-16 |
| **records commit after 3b** | CI-26 (carry-forward 7's part), beside (lviii)'s three corrections |
| **n+2b** | CI-27 (carry-forward 35, with 125a's text and any 3b dated admission text) |

## 4. Owner-reserved points met here (drafted, never decided)

- **A new step-d snippet, or a development-only twin, for CI-18's shapes, or for CI-5/CI-10 if the session lets 3b's
  dispatch reach `arguments`.** This changes what a step compares (94a, 89a). It is asked from Q-155-86 only if the
  session wants run evidence. The recommended path needs none.
- **CI-21's not-taken remedy for R-3b-13.** It reads the bridge's Annex B list, which reads 53b differently.
- **Any engine, bridge or Runtime fix** (CI-2's `JSCode` key, CI-8's bridge, CI-21's R-3b-12, CI-23's E-1 to E-3).
  These are outside the compiler folder (77a, 83a, 103a, 121a).
- **A 3a-24/3a-37 drift at 3b** (CI-20). This is an unpredicted step-d STOP and a new question from Q-155-86 ((lv) M-2).

Everything else above is a session point, given with its recommendation and the alternative not taken.
