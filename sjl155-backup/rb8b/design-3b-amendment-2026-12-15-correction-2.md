# Dated correction 2 to the RB-8 amendment of design-3b (over correction-1)

Written 2026-12-15 (`date -u` read 03:38:41Z before writing) by RB-9's paper writer (SJL-15.5 B-1 redo, stage RB-9,
paper phase before mk-tree, ruling (lix)). It is a new file. It is not edited after it is listed in
`rb8b/MANIFEST.sha256`.

Paths are relative to `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/` unless absolute. Line numbers are given
as follows:

- `A-Lnnn`: the amendment (`rb8/design-3b-amendment-2026-12-15.md`, `65d67383`).
- `C1-Lnnn`: correction-1 (`rb8/design-3b-amendment-2026-12-15-correction-1.md`, `0b6ca328`).
- `P-Lnnn`: `rb8/predictions-vs-commit3a.md` (`9d49c788`).
- `records Lnnn`: `common-rules-1118-reconstructed.md` (`a6a6c8b5`).
- Code lines are at R2 `52425115`. They were read in RB-8's copies `rb8/read/r2/`; this stage checked those copies equal
  to the R2 blobs for the 12 files it used. Other code was read by `git show 52425115:<path>` with `GIT_OPTIONAL_LOCKS=0`.

**What governs what.** The amendment and correction-1 stay as written. **Where this file differs from correction-1 or
from the amendment, this file governs 3b.** Every passage this file does not name stands. The hashed files are not
edited: design-3b `b78c9cae`, the amendment, correction-1, the predictions `9d49c788`, the allow draft `bf149aa4` and
the readers' files.

**Inputs read** (sums, first 8 hex):

- records `a6a6c8b5`: (lix) at L1084, and reading (ii) at L255-268.
- `plan.md` `29b87415`.
- `rb2c/design-3b.md` `b78c9cae`. Its `rb2c/MANIFEST.sha256` is `dfc86489`, all OK.
- The amendment `65d67383` and correction-1 `0b6ca328`.
- `rb8/MANIFEST.sha256` `0f79a933`, all OK.
- `rb8/predictions-vs-commit3a.md` `9d49c788` and `rb8/allow-prev-3b.tsv` `bf149aa4`.
- `rb8/lost3a-vs-real3a.md` `01ea754c` (L3A-29) and `s155/rb8-wf-output.md` `8467e6b9` (the verifier's ready_for_next,
  next_facts and problems).
- c3a-r's records: `b1/c3a-r/{a,b,c,c-35c,d,e-eval-neg}/rows.tsv` (`f3242ad8`, `11ca1730`, -, `94df923a`, `d64562be`,
  `5321421e`).
- `b1/inputs/snippets-d-82` (`MANIFEST.sha256` `6810b6f8`, all OK).

**Tags.** As in the amendment:

- `[code]`: read in the code at R2.
- `[records]`: from the records.
- `[inference]`: not traced to the end.
- `[S]`: a session point, given with its recommendation and the alternative not taken.

**Status.** Nothing here is asked, admitted or decided. NEXT_Q stays **Q-155-86**, and no new owner question is drafted
(Q-155-91 is unused). Nothing ran: no build, mk-tree, launch, compile, dotnet, node or v13 script, and no commit, push or
fetch. The one run of code was the scan in section 4: an inline `python3 -I -B` that read the pinned test262 tar in
memory, read-only `git ls-tree`/`git show` at R2, and recorded files. It wrote only `rb8b/scan-sp25/scan-output.txt`.
`config-v13.sh` was not read in any form.

## 1. The RB-8 verifier's nits, as (lix) directs [records]

1. **2.3 -> 2.2.** C1-L22 cites "(CS-3 with one refinement, section 2.3)". It reads **"section 2.2"**. C1-L76 ends
   "`JSContext` is not touched (2.3)". It reads **"(2.2)"**. Both point to the JSContext/@@unscopables refinement, which is
   correction-1's 2.2 (the members `CaptureWithScopes`, `HasProperty`, `CurrentIntrinsicConstructor`,
   `GetWithObjectBindingValue` and `ResolveIdentifierWithoutWithScopes`).
   - The other "2.3" references stand, because they mean what they say: C1-L163, L290 and L332 mean correction-1's 2.3
     (A-2's reach). C1-L243, L244 and L262 mean the amendment's 2.3.
2. **Reading (ii)'s citation.** C1-L36-37 "(records L264-265, L282)" reads **"(records L268, summarised near L257)"**.
   - Reading (ii) is quoted verbatim at L268: "no retake reuses b1/c3b/src until each undesigned mechanism is either
     restored to design-3b.md or recorded as a reviewed revision with its reach traced".
   - L256-257 summarise it.
   - L282 records only the lost retake's compliance with it.
3. **Q-155-90 option 1's costs.** A-L551-552 (option 1, "Record only (Recommended)") gave the costs as "none for 3b". They
   read: **"Costs: none for 3b unless SP-18's trace leans on the engine's entry; then 3b-17 stays unpredicted, with a
   2-line step-d STOP risk."** Section 3 finds that the trace does lean on the entry, so that clause applies.
4. **Carry-forwards 10, 13, 18 (R2 parts) and 29.** The amendment's 4.1 table gains a row:
   - Item: "Carry-forwards 10, 13, 18 (their R2 parts) and 29 (rb7 next_stage_facts (7))".
   - Anchor: "-".
   - Placement: **"unchanged by 3b; texts lost; not dischargeable"**.
   - Reason: "their texts are lost (rb7 next_stage_facts (7)); 3b neither discharges nor changes them".
5. **L3A-29 into design-3b 9.1.** Step a's row (A-L307, design-3b 9.1) lists **3a's own compile-time throws beside 3b's
   new throws**. All are predicted never to fire on step a's 213,926 rows [inference].

   3a's throws, unchanged by 3b [code]:
   - `EntryReason`'s refusals (`Resolutions.cs` L162, L169) and the innermost-reason check (L128).
   - The Dynamic duplicate-offset throw (L134); the alias-map throws (L218, L223, L251).
   - `CheckBlockFunctionEntries` (called at L109-110).
   - `CheckHolderChain` (L368-401).
   - The name check in `TryGetFacts` (L285).
   - M2 = `CheckCrossedBoundaries` (L293-317; throws at L310, L316).

   3b's new throws:
   - The duplicate-offset throw over every reference (A-3).
   - `eval` and `undefined` now reaching 3a's throwing lookup and `CheckCrossedBoundaries` (A-6).
   - M7's `FunctionFactsOf` miss (A-17).
   - The eval branch's `TryGetReferenceFacts` read (correction-1 2.3).
   - Section 2's write scan throws by design on nothing. Its one exposure is a `Visit` that returns null, which
     `AstReduce` refuses with `ArgumentNullException` (`Broiler.JavaScript.Ast/AstVisitor.cs` L153), as for every
     `AstReduce` detector the compiler already runs (`SuperUsageDetector`, `SelfNameDetector`, `FreeNameScan`).

   A throw on any of these would be an `a|K` row change that no allow row can meet.

## 2. SP-27's check: "an eval program that writes, updates or deletes `arguments` anywhere takes no plan" [code; S]

### 2.1 The question (lix) puts

There are two questions:

- Can the rule be decided inside the six declared paths?
- Does it move a designed prediction (3b-02, 3b-08 and 3b-14 at `b1/c3a-r/d/rows.tsv` L310, L316 and L322, and
  3b-17's trace)?

"Anywhere" includes nested arrows, which do not bind their own `arguments`. A nested non-arrow function binds its own
`arguments`, so a write there touches no Inherited binding.

### 2.2 Where it cannot be decided, and where it can

**Not at the model's walk.** `MapResolutions`' reference callback (`Resolutions.cs` L105-107) gets a bare
`Lib.Identifier` from `SharedTreeWalk.Visit` (`SharedTreeWalk.cs` L64, L86). It has no parent and no assignment-target
flag. The walk descends `AssignmentExpression` (L226), `UpdateExpression` (L200) and `UnaryExpression` (L203) without
telling the callback which child it visits. The library's tree has no parent link (`SyntaxTree.Expressions.cs`:
`Identifier` L39; the Frontend source holds no `Parent` member), and the model's `Resolution` has no write flag
(`SemanticModel.cs` L1306-1367). `SharedTreeWalk.cs` is undeclared. A second typed walk inside `Resolutions.cs` would
duplicate the walk's exhaustive switch. That is SP-1's rejected doubled walk.

**Not in the lowering's shared lookup.** All the write paths reach `TryGetStaticIdentifierVariable` (`VisitIdentifier.cs`
L276):

- assignment: `VisitAssignmentExpression.cs` L219 and L737;
- update: `InternalUpdateExpression.cs` L80;
- delete: `VisitUnaryExpression.cs` L82 (eval code misses L67, since `RootScope.Function` is null);
- a `var` initialiser: `VisitVariableDeclaration.cs` L110.

So do reads (`CreateMemberExpression` L37, L59; `NumericSpeculation` L565, L777; `VisitBinaryExpression` L407;
`VisitCallExpression` L466), and its 17 callers sit in undeclared files. A flag set there would also catch reads. That
is conservative, but not the rule as ruled.

**Where it can: the eval compile's own tree, before lowering** (`FastCompiler.cs`, declared). In the constructor the
compiler's AST of the eval program, `jScript`, is complete after `ForLoopPreparation.Prepare` (L205). The prologue's
SkipRegistration locals are made after that, at L248-261 (`#evalNewTarget` at L258), and the body is lowered later
still (L307). So the prologue local that correction-1 1.2 item 4 adds (`#evalArgumentsPlan`, beside `#evalNewTarget`)
can be initialised from a fact about the whole program text. The compiler already runs several `AstReduce` detectors
over its own AST:

- `SuperUsageDetector`: `FastCompiler.VisitObjectLiteral.cs` L477;
- `SelfNameDetector`: `TieringRecompileContract.cs` L95;
- `FreeNameScan.Walker`: `Declarations/FreeNameScan.cs` L143;
- `IdentifierNameCollector` and `ClosureDetector`: `ForLoopPreparation.cs` L746, L1135.

`AstReduce`'s obsolete mark `BJS0002` is suppressed repository-wide (`Directory.Build.props` L146), so the compile
checks' 0-warning rule is not touched.

### 2.3 The rule, written into 3b's design [S]

**Rule.** Under `isDirectEvalCompilation`, the eval program **takes no plan** where either of these holds:

- **(i)** `jScript.HoistingScope` holds `arguments` (a `var` of `arguments` at the eval program's own var scope), or a
  function declaration statement named `arguments` stands outside a non-arrow function (an `AstFunctionExpression`
  with `IsStatement` and `Id` `arguments`, the form `FastCompiler.cs` L340 reads). This covers a block function
  and its Annex B alias. Whether `HoistingScope` also lists such aliases is not read here [inference], so the scan
  checks the declaration itself.
- **(ii)** A write, update or delete of an identifier `arguments` stands in the eval program anywhere outside a
  non-arrow function. This covers:
  - the eval top level and blocks;
  - arrows at any depth, their parameters included;
  - object literals' computed keys and class heritage;
  - an `AstBinaryExpression` whose operator `IsAssignmentOperator()` (`Broiler.JavaScript.Ast/Misc/TokenTypesExtensions.cs`
    L15), with an `AstIdentifier` `arguments` on the left, or a pattern on the left whose names, by
    `IdentifierNameCollector`, include `arguments` (conservative: a property key named `arguments` counts too);
  - an `AstUnaryExpression` with the increment, decrement or `delete` operator whose operand names `arguments`;
  - an `AstForInStatement`/`AstForOfStatement` whose target names `arguments`.

**Where.**

- `FastCompiler.cs`: a nested `private sealed class EvalArgumentsWriteScan : AstReduce` (the `SuperUsageDetector`
  pattern). It overrides:
  - `VisitFunctionExpression`: sets `Found` for a declaration statement named `arguments`, returns a non-arrow function
    unvisited, and descends an arrow;
  - `VisitBinaryExpression`, `VisitUnaryExpression`, `VisitForInStatement` and `VisitForOfStatement`: set `Found`.

  It is run once in the constructor between L205 and L248, only when `isDirectEvalCompilation`.
- `FastCompiler.cs`, at the prologue (correction-1 1.2 item 4): `#evalArgumentsPlan` is initialised from
  `DirectEvalSupport.TakeProgramArgumentsPlan()` when neither (i) nor (ii) holds. Otherwise it is initialised from
  `DirectEvalSupport.ClearProgramArgumentsPlan()`, which clears the second slot and returns null. So the slot is
  cleared on both paths, as item 4 requires.
- `DirectEvalSupport.cs`: the two helpers.

**Mechanism.** A writing program's `#evalArgumentsPlan` is null. Every read of its Inherited `arguments` (the L396-399
site, as correction-1 1.2 item 5 rewrites it), and every arrow it makes, takes 3a's route (`ResolveIdentifier`). Its
top-level direct evals pass nothing on (1.2 item 6). Its writes, updates and deletes keep 3a's route as they do at 3a
(C1 section 3). So **the whole eval program keeps 3a's route**: no away-from-3a answer arises inside one program.

No other change follows:

- No compile-time flag leaves the eval compile.
- No cache key changes; direct eval compiles use a `TransientCodeCache`, `DirectEvalSupport.cs` L245-247.
- `Execute`'s signature does not change.
- No path is added and `JSContext` is not touched.
- Strict eval code cannot hold (ii), which is an early error there, so the scan's answer for it is always "takes".

### 2.4 It moves no designed prediction [code; inference]

- **3b-02** (L310). Eval code `'x'`: (i) and (ii) are false, so it takes the plan, which it never reads. Its move,
  `false:undefined` -> `true:fn`, is 3.4 item 2 (the call's `this`), which the rule does not touch. Still predicted
  `afa2b6db`.
- **3b-08** (L316). No `with`, so no plan is stored. The rule is irrelevant. Still `01e90b26`.
- **3b-14** (L322). Eval code `'arguments'` is a read only, so it takes the plan. Still `object` -> `number`
  (`0d996fd7`), with correction-1's 2.1 gate and 2.2 probe.
- **3b-17** (L325). A Script-level eval with no `with` and no owner stores no plan. The rule cannot reach it, and
  section 3's trace is unchanged by it.
- **Controls.** 3b-04, 3b-05 and 3b-15 hold read-only eval code (3b-15 stores no plan), so they are unmoved.
- **Wherever no plan was stored**, the slot is empty, so take and clear both give null. Every program outside a plan
  runs as before.
- **Under the plan populations found by section 4's scan**, no eval code writes, updates, deletes or declares
  `arguments` (4.3).

### 2.5 What it closes, and what it does not [inference; S: SP-31]

**R-3b-15 is recorded closed** for the shape it names: correction-1 section 3's `eval('arguments = 5; arguments')`
under 3b-14's `with`, and every shape where the write and the read stand in one eval program (its arrows included). The
whole program keeps 3a's route.

**Not closed: the cross-program remainder.** A write, update, delete or declaration of `arguments` made by one eval
program, and read under a plan by another eval program, cannot be seen by either compile. Examples:

- a sibling eval in the same arrow;
- a nested eval passed on at top level, whose string is not in the outer program's text;
- an arrow made earlier under the plan.

Take `function f() { with ({arguments: 1}) return (() => { eval('arguments = 5'); return eval('arguments'); })(); }`:

| Where | First eval: `arguments = 5` | Second eval: `arguments` | Result |
|---|---|---|---|
| The edition | writes the with object | reads the with object | 5 |
| 3a | writes f's binding: the with is captured and `arguments` is an active overlay binding, `JSContext.cs` L1808-1815 | reads f's binding the same way | 5 |
| 3b with this rule | takes no plan, so writes f's binding | takes the plan and reads the with object | 1 |

3b's answer is away from both. This is the run-time kind of R-3b-14 (a binding made or changed by an earlier eval and
read by a later one under the same plan; A-L236). **SP-31 (recommended)**: R-3b-14's text is widened to "a declaration,
write, update or delete of `arguments` made at run time by an earlier, nested or sibling eval program under the same
plan, read by a later eval under that plan". It stays recorded open with 3b and on SP-25's list, and section 4 finds no
gated input that holds it. Not taken:

- (a) Recording R-3b-15 as closed outright: on paper that is false for the remainder.
- (b) A run-time cell shared per frame and marked by a writing program's prologue. That needs a frame-local cell in the
  caller's lowering, and it misses sibling arrows and reads made before the write.
- (c) Routing writes through the plan: nine declared paths, which (lix) did not take.

### 2.6 Risk and design-check additions [S]

- **Risk 1**: the scan's `AstReduce` exposure (1.5).
- **Risk 5**: the rule (2.3) and the remainder (2.5).
- **Design check before mk-tree** (C1 4.4 adds) confirms all of these:
  - the scan runs before the prologue local is made;
  - the prologue clears the second slot on both branches;
  - the scan skips non-arrow functions only;
  - `HoistingScope` is the eval program's own.
- **SP-25's list** keeps the shape (C1 2.4 (c)), now read as the cross-program remainder.

## 3. SP-18's trace of 3b-17 from the code path at R2 and the design as corrected [code; inference]

The snippet: `{ { function f() { return 1; } } let f; }` `eval('{ function f() { return 2; } }');`
`print(typeof f + ':' + f())`. At c3a-r it prints `function:2` (L325, `f976bca2`), the same as `$REF`, c2r, node and the
edition.

### 3.1 The path at 3b

1. **The model.** The print line's `f` answers **Global**. Script references stay Global: the model gives no entry for a
   Script scope (3a's `Keep` refuses any entry that is not With, Function or Parameters, and 3a ran clean over every
   Script-level eval), and a Script alias answers Global by design (design-3b 3.5's citation of the model's remark, `F/SemanticModel.cs` L1199-1201 at the base). The model refuses
   the block function's alias because of the later `let f` in the enclosing block, so `f` is **not** in 3b's
   Script-alias list (A-13) [code reading of design-3b 3.5].
2. **The dispatch** (design-3b 3.1 as amended). `NameReferenceOf` gives Global. `TryGetStorageByKind(Global)` finds
   `GlobalAnswerHasStorage(f)` false: no host argument (`argsList` is null) and not in the list. It returns false.
3. **The emitted reads.**
   - `typeof f` runs `VisitIdentifier(f, false)` (`VisitUnaryExpression.cs` L198-200), then
     `ResolveIdentifierOrUndefined` (`VisitIdentifier.cs` tail).
   - `f()` runs `VisitExpression(callee)` (`VisitCallExpression.cs` L504), then `VisitIdentifier(f, true)`, then
     `ResolveIdentifier`. (`VisitIdentifierReference`, with its property `Index` read at L303, has no caller.)
   - Both read the engine's mirror first: `JSContext.cs` L1761 and L1673 return `globalVars[f].Value`.
   - At 3a the same `f` took the base walk to VisitProgram's binding `V1`, whose expression is `JSVariable.GlobalValue`
     (`JSVariableBuilder.Property`, L51), the global property, re-read on each use (`JSVariable.cs` L371).
4. **What `globalVars[f]` holds** [code, as far as traced]:
   - VisitProgram makes `V1` from the **bridge's** list. The bridge admits `f` because the `let f` comes later
     (`VisitProgram.cs` L283-296). `V1` is initialised from `context["f"]`, which is undefined then.
   - `Register(V1)` adds the property and sets `globalVars[f] = V1` (`JSContext.cs` L1176-1200).
   - The Script block's copy-out is blocked by `IsAnnexBHoistingBlocked` (`FastCompiler.cs` L840, at the outer
     block's `let f`), so `V1._value` stays undefined.
   - The eval's own var for `f` registers without replacing the entry: the property exists, the entry exists and is
     not the same object (L1198-1200).
   - Its copy-out writes the property: through its `Index` binding (`VisitProgram.cs` L244; a top-level function declaration would take `JSVariable.ValueExpression` instead, L243, which is not this block function's case [inference]) and through
     `DeclareGlobalAnnexBFunction` (`FastCompiler.cs` L868, then `JSContext.cs` L1263 `this[name] = value`).
   - The JSContext indexer's setter **syncs the entry**: `base[name] = value; if (globalVars.TryGetValue(...))
     jsv.Value = value` (L1439-1441, and `SyncGlobalVariable` L1301-1304).
   - On this path `V1._value` becomes `fn2`, and 3b prints **`function:2`, unmoved**.
5. **What is not traced.**
   - The path in step 4 rests on one premise: that the entry `globalVars[f]` holds *after* the eval is the cell the
     eval's property writes synced *during* it.
   - The engine itself says that premise can fail. The overlay that a direct eval installs on `globalVars` swaps entries
     in and restores them, and does not write back where a property exists (`DirectEvalScope`, L218-300 and its `Dispose` from L437). Its comments say a
     global binding's `Value` field "can be a stale snapshot (a global var's binding field is not kept in sync when
     writes flow through its property)" (L283, L461). `ResolveGlobalVarRead`'s doc says "the mirror may be a stale
     snapshot" (L1711).
   - Which cells `CaptureDirectEvalBindings` (`VisitCallExpression.cs` L649-656, `CaptureExpression` of every visible
     variable) hands to a Script-level eval, and how `DirectEvalSupport.Execute` installs them, was not traced to the
     end.
   - That is R-3b-12's open origin (correction-1 4.1), and tracing it is Q-155-90's option 3 ("Trace the engine now"), an
     owner-reserved stage.
   - The trace does not read `c3b3-09`'s value as a cause.

### 3.2 Result [S]

- **The trace predicts no move.** On the path it can follow, 3b-17 at 3b is `function:2`, the same as L325.
- **The trace leans on the engine's global entry.** If the entry after the eval is a cell the eval's writes did not
  reach, the answer moves:
  - `typeof f` gives `undefined`, and then `f()` throws a TypeError ("f is not a function"). That is an exception exit,
    away from the edition's and node's `function:2`.
  - The row moves (2 STOP lines: ref and prev).
- **The PREDICTION line** therefore keeps 3b-17 **unpredicted**, with its 2-line step-d STOP risk, by correction-1's
  SP-18 text (C1-L220-223). It names both readings: "`function:2` where the eval's property writes reach the entry
  globalVars holds; else `undefined` then a TypeError exit".
- **Q-155-87 is not asked before mk-tree.** (lix) asks it "only if SP-18 predicts a move", and this trace does not.
  When it is asked (on a move), **Q-155-90 goes with it**, together or before it (C1-L222-223), because the trace leans
  on the entry. The texts are updated in 3.3.
- **SP-32 (recommended).** 3b-17 is a DIAG row of 3b's development expected file (A-L396; still unpredicted, `?:?`), so
  `c3b-dev1` shows its 3b value before RB-10:
  - If it is not `function:2`, or the row's exit is not 0 (read by hand, V-1), Q-155-87 and Q-155-90 are asked before
    RB-10's launch, with that output in their Seen. This asks and decides nothing by itself; asking is the owner's
    route that correction-1 already drafted.
  - Not taken: carrying a dev-check move into RB-10's launch, where it would cost a step-d STOP and a retake that the
    dev check already foretold.

### 3.3 Q-155-87 and Q-155-90 as this stage's paper changes them [records; inference]

**Q-155-87, Seen** (replaces A-L473-478 as correction-1 reworded it). This shape:

- prints `function:2` at `$REF`, c2r and c3a-r (L325, `f976bca2`), as node and the edition do;
- at 3b answers Global and is not in the model's alias list, so it takes `ResolveIdentifier`/`ResolveIdentifierOrUndefined`,
  which read the engine's `globalVars` entry before the property (`JSContext.cs` L1661-1673, L1748-1761).

The paper trace (correction-2 section 3) predicts no move: the eval's property writes sync the entry (L1439-1441). The
trace rests on the entry after the eval being the synced cell, which the engine's overlay and its stale-snapshot
comments (L283, L461, L1711) leave open (R-3b-12, origin open). Where it is not, 3b reads `undefined` and `f()` throws a
TypeError. The question's placeholder "<the traced answer>" reads "<the observed answer at c3b-dev1 or at step d>". The
options are unchanged.

**Q-155-90, Seen** adds: "correction-2's trace of `3b-17` leans on what `globalVars` holds for a Script alias after a
global-level direct eval; the cause asked about here is what decides it." Option 1's costs are as in 1.3. **Blocks**:
"nothing of 3b's mk-tree; it goes with Q-155-87 when that is asked".

## 4. SP-25's scan over every gated input [records; code; inference]

### 4.1 What was read, and how

The output is `rb8b/scan-sp25/scan-output.txt`. Its line `SELFTEST` shows that the scan's own five sources gave the
four expected hits and none for the negative. Its line `COUNTS` gives the populations:

| Population | Steps | Source | Read |
|---|---|---|---|
| test262 | a, b dump, e (all three subsets) | the pinned tar `test262-ccaac100...tar.gz`, sha256 `f58ce791...` (printed by the scan; equal to the manifest's pin) | 53,510 `.js` files under `test/` and `harness/`; the 8,676 that hold both `eval` and `with` were tokenized |
| broiler-js and broiler-vm parse inputs | a, b | `conformance/parse/inputs/` at R2 | 2,270 files; 6 tokenized |
| vector corpus | d | `conformance/vectors/` at R2 | 111,409 `script:` lines; none holds both words |
| probes bundle and B-1 probes | d | `ref/d/probes-bundle/program.js` (`2f61c685`); `ref/d/probes-b1/program.js` (`94a15beb`); `b1/inputs/b1probes-86/probes-b1.js` | read as files and as eval code |
| snippets | d | `b1/inputs/snippets-d-82` | 82 |
| test projects | b, c | every `Broiler.JS/*Tests*/` `.js`, `.mjs` and `.cs` at R2 | 502 files; 21 C# literals hold both words |

**Method.**

- A JS tokenizer and bracket matcher, the same kind RB-6c's scan used.
- Function bodies are split by kind. Non-arrow means `function`, methods, accessors and `static` blocks. Arrows are
  transparent.
- `with` bodies are found in both forms, a block or a single statement.
- Each direct `eval(` is placed by its owner (the nearest non-arrow function) and by the withs that enclose it.
- A **plan candidate** is an eval with a with that encloses it *inside* its owner. This is correction-1 2.1's
  strict-offset gate; holder cells, which only stop a plan, are left in. Every shape on SP-25's list needs one.
- Every string or template that holds `eval` and `with` was decoded and scanned again to depth 2 as eval code (a
  Function body or probe source). There it counts as a candidate even without an owner, which is conservative.
- **Terser forms** of the step-e files keep `with`/`eval` structure. That is an inference: terser does not hoist an eval
  out of a with.

### 4.2 The plan candidates and their rows (each predicted by row)

| Site | Eval code | Rows (c3a-r) | Predicted at 3b |
|---|---|---|---|
| `test/language/eval-code/direct/global-env-rec-with.js` L16 (`T028957`) | `"'str2' === __10_4_2_1_4"` | a\|K, a\|P (L60852, L167815) `accepted`; b\|dump L60852; e-eval-neg L397/398 `passed` | unmoved. A plan is built and never read (no `arguments`) |
| `test/staging/sm/global/eval-inside-with-is-direct.js` L20 (`T053157`) | `"t"` | a\|K L106277, a\|P L213240 `accepted`; b\|dump L106277 | unmoved (compile only) |
| `test/staging/sm/lexical-environment/block-scoped-functions-annex-b-eval.js` L21 (`T053165`) | `{ function g() ... }` | a\|K L106290, a\|P L213253; b\|dump L106290 | unmoved (compile only) |
| `test/staging/sm/lexical-environment/unscopables-closures.js` L29 (`T053185`) | `'y => eval("x + y")'`: **an escaping eval closure** under a plan, called after the eval returns | a\|K L106315, a\|P L213278; b\|dump L106315 | unmoved. The closure names no `arguments`, so it never reads `#evalArgumentsPlan`; its own eval stands in an arrow (no top-level pass-on, 1.2 item 6) |
| parse input `J002070` (`efc208a2...js` L21) | `1`, callee `scope.eval`, not %eval% | a\|K/a\|P L4114/L111077 sloppy `accepted`, strict `refused` (L4115/L111078); b\|dump L4114/4115 | unmoved (compile only). The with-callee `this` change (3.4 item 2) is not observed |
| `CompilerTests.Compile_Shadowed_Eval_Calls_Are_Not_Treated_As_Direct_Eval` (`CompilerTests.cs` L2100 literal) | `1`, callee `scope.eval` | c L256 `['Passed']` (c-35c L256) | `Passed`. The callee ignores `this`; `Execute` takes and clears at L129 before `InvokeFunction` |
| `Issue828...EvalClosureInWithFallsThroughUnscopableToGlobal` (L43 literal) | twin of `unscopables-closures.js` | b\|test L107163; c L5026 `['Passed']` | `Passed` (as `T053185`) |
| `Issue921...BodyWithStillBeatsFunctionLocal` (L50 literal) | `eval(s)` with `s = 'a'`; callee `obj.eval` = %eval% | b\|test L107186; c L6063 `['Passed']` | `Passed`. No `arguments` |
| `Issue966...InertBodyLeavesTheCallerAlone`, the `with` case (L82 literal) | `'//c'`, an inert body | c L6166 `['Passed']` | `Passed`. `Execute` returns at L180-181 after its L129 take |
| `Issue968...BlockLevelFunctionInEvalDoesNotWriteThroughAWithObject` (L197 literal) | `{ function g() ... }` | c L6226 `['Passed']` | `Passed` |
| `Issue975...AShadowedEvalIsNotFlattened`, the `with` case (L132 literal) | `'1 + 1'`, callee `o.eval` | c L6354 `['Passed']` | `Passed`. The callee ignores `this` |
| B-1 probe `rs2-with-direct-eval` | `'x'` | d\|b1probe L86 `"o"` | `"o"` MATCH |
| snippets `3a-22`, `3b-03`, `3b-04`, `3b-05`, `3b-13`, `3b-16` | `"x"`, `'x'`, `'arguments'` (with not captured), `'arguments'` (empty with), `'a'`, `'this'`/`'this.tag'` | d L279, L311, L312, L313, L321, L324 | unmoved, as A-L329-341 and design-3b 7.3 |
| snippets `3b-02`, `3b-14` | `'x'`; `'arguments'` (captured with) | d L310, L322 | the designed moves (`afa2b6db`, `0d996fd7`) |

### 4.3 The shapes on SP-25's list (amendment SP-25, correction-1 2.4, this file 2.5)

| Shape | Hits | Reading |
|---|---|---|
| CI-18's: a holder cell between a with and a direct eval in one owner | 0 | No candidate holds a block function `arguments` |
| R-3b-14's, widened by SP-31: `arguments` declared, written, updated or deleted by one eval program and read by another under the same plan | 0 | No candidate's eval code names `arguments` except snippets `3b-04`/`3b-05`/`3b-14`, which hold one read-only eval each |
| (a) an escaping eval closure under a plan | 1 site, and its C# twin | `unscopables-closures.js` L29 and `Issue828` L43. The closure reads no `arguments`, so it is predicted unmoved by row (4.2) |
| (b) the order-dependent arrow shadow (2.1): an eval arrow under the with with its own `arguments` reference | 0 | `3b-14`'s arrow holds no bare `arguments` (C1-L120) |
| (c) a write, update or delete of `arguments` in eval code under a plan (closed by section 2's rule) | 0 | |
| (d) a direct eval at eval code's top level inside the eval code's own with, under a plan | 0 | The only with-and-eval eval-code strings are the probe sources (`rs2-with-direct-eval`), whose with is inside their own `f` |

3a's step-e scan list (SI-4, SI-6, C-2, SI-3 shapes) carries unchanged (A-L315), as RB-6c's scan read it. **No hit is a
stop.**

## 5. Corrections to the predictions and to the allow draft (E) [records; S]

- **P 5.1's "[inference, pending SP-25's scan]"** (C1-L313): the scan has now run.
  - It reads "no gated input holds 1.1's escaping closure *reading `arguments`*, 1.3's shape, R-3b-15's, or R-3b-14's
    widened shape (correction-2 4.3)".
  - The plan candidates are predicted by row as 4.2 gives them. Each is unmoved against `b1/c3a-r` except the designed
    `3b-02` and `3b-14`.
- **3b-17** (P-L276-279 as C1 5.1 reworded it; A-L335-337): "unpredicted at 3b; the paper trace (correction-2 section
  3) gives `function:2` where the eval's property writes reach the entry globalVars holds, else `undefined` then a
  TypeError exit (away); a move adds 2 STOP lines". **P-L452** (O-2) reads "the trace predicts no move and leans on
  the engine's entry (O-4 goes with O-2 when O-2 is asked)".
- **The SP-20 PREDICTION line for d** reads: "stop=6 note=183: 3b-02, 3b-08, 3b-14 x (ref, prev); 3b-17 unpredicted
  (`function:2` on the traced path; +2 if it moves, `undefined` then a TypeError exit); 125a's 29 as reference NOTEs,
  equal against 3a".
- **Every count stands**:
  - `a stop=0 note=1374 rows=213926`;
  - `b stop=0 note=700 rows=107196`;
  - `c stop=0`, or on 90a's fail-then-pass `stop=2 note=0 rows=7552 rc=10` and then `c-35c stop=0`;
  - `d stop=6 note=183 rows=111716 rc=10`;
  - e: 694, 2102 and 5924 rows, `stop=0`.

  Section 2's rule moves no row (2.4).
- **3b's development expected file** (SP-13, at its new path under RB-9's records folder): unchanged by this file.
  3b-17 stays DIAG `?:?`, and SP-32 says how its value is read.
- **The allow draft** `rb8/allow-prev-3b.tsv` (`bf149aa4`) **is unchanged**, and no `allow-prev-3b-c2.tsv` is written.
  Its 0 data rows stand under 98a. No new row is implied: 3b-17 is unpredicted, and every scan candidate is unmoved.

## 6. Session points [S]

| SP | Point | Recommendation | Not taken |
|---|---|---|---|
| SP-31 | R-3b-15 after the rule | The rule (2.3) is taken under (lix). R-3b-15 is recorded closed for one-program shapes. The cross-program remainder is recorded as R-3b-14's widened text, open with 3b, on SP-25's list and risk 5 (2.5) | recording R-3b-15 wholly closed; a per-frame run-time mark; nine declared paths |
| SP-32 | 3b-17 before RB-10 | read its DIAG row at `c3b-dev1` (by hand if exit is not 0). If it is not `function:2`, ask Q-155-87 with Q-155-90 before RB-10's launch (3.2) | carrying a dev-check move into the gated launch |
| SP-33 | the rule's code location | a nested `AstReduce` scan in `FastCompiler.cs` plus `jScript.HoistingScope`, run before the prologue local is made; two helpers in `DirectEvalSupport.cs` (2.3) | a flag set in `TryGetStaticIdentifierVariable` (catches reads too: `arguments.length` would lose the plan); a second typed walk in `Resolutions.cs` (SP-1's doubled walk) |

## 7. Owner-reserved points

None is new. No design deviation is found:

- the rule fits the six declared paths and moves no designed prediction;
- SP-18's trace predicts no move;
- SP-25's scan has no hit outside its predicted rows.

So **nothing stops before mk-tree on this paper**. Q-155-86 to Q-155-90 stay drafted; only Q-155-87's and Q-155-90's
Seen texts and Q-155-90's option-1 costs change (1.3, 3.3). NEXT_Q stays **Q-155-86**, and Q-155-91 is unused.

## 8. What this text does not do

- It edits no hashed file and no code. It writes only under `rb8b/`.
- It asks, admits or decides nothing.
- It does not change any step-d input, snippet expected file or allow file.
