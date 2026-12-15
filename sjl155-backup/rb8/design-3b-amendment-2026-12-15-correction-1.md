# Dated correction 1 to the RB-8 amendment of design-3b (design-3b-amendment-2026-12-15.md, 65d67383)

Written 2026-12-15 (`date -u` read 03:10:21Z before writing) by RB-8's fixer (SJL-15.5 B-1 redo, stage RB-8, paper
only). A new file beside the text it corrects; it is not edited after its listing in `rb8/MANIFEST.sha256`.

Paths are relative to `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/` unless absolute. Line numbers `Lnnn`
without a file are the amendment's; `P-Lnnn` are `rb8/predictions-vs-commit3a.md`'s (`9d49c788`); code lines are at R2
`52425115` (outside `docs/` equal to commit 3a `5f29310f`), read in the readers' copies `rb8/read/r2/` or by read-only
`git show 52425115:<path>` / `git grep` with `GIT_OPTIONAL_LOCKS=0`.

**Why a separate file.** The amendment (`65d67383c72a666d643536bd4fc5298c5b7ab28b881ac15c9f97e5701f2604bd`, 564 lines)
and the predictions (`9d49c788`) were hashed in `rb8/MANIFEST.sha256` and reviewed by those sums (three lenses). Both
stay as written. Where this file and the amendment differ, **this file governs 3b**; every amendment passage it does
not name stands. The allow draft `rb8/allow-prev-3b.tsv` (`bf149aa4`) is **not changed** (section 5).

**Tags** as in the amendment: `[code]`, `[records]`, `[inference]`, `[S]` (a session point, with its recommendation and
the alternative not taken). Owner-reserved points are drafted, never decided. Nothing here is asked, admitted or
decided; NEXT_Q stays **Q-155-86**. Nothing ran: no build, launch, dotnet, node or v13 script; no commit, push or fetch.

**Finding ids**: CS-1..CS-11 (code-soundness lens, in its order), AP-1..AP-8 (answers-and-predictions lens), LH-1..LH-6
(lost-history lens). Every finding was checked against the files; **all 25 hold** (CS-3 with one refinement, section
2.3; LH-3 is CS-1's finding from the history side and is fixed with it). Outcomes are listed in section 6.

## 1. M3's run-time hand-over: one plan per eval run (CS-1, LH-3, CS-2; A-12, SP-10, 4.1's 124a row, risk 5)

### 1.1 What does not hold [code]

- A-12 (L124) and SP-10 (L416) hold the plan in a `[ThreadStatic]` "around the run at L248 (restored in a `finally`)",
  and every eval compile's Inherited `arguments` reads that slot **when the read runs**. Code made by eval code can run
  outside that window: an arrow returned by eval code and called after `Execute` returns finds no plan; called while
  another eval's plan is held, it reads that other function's with objects (an answer neither 3a's nor the edition's);
  and a compile under the eval flag that L248 did not start (an indirect eval, the Function constructor, a tiering
  recompile: 114a, `FastCompiler.cs` L159-168) reads it too. The code already guards the same hazard for new.target:
  `FastCompiler.cs` L248-261 copies it into the SkipRegistration local `#evalNewTarget` at eval entry because
  `eval('()=>new.target')()` calls the arrow after the context value is popped; `JSContext.cs` L1687-1695 says the
  same of the overlay. This is also the reach reading (ii) asked to be traced (records L264-265, L282), which the
  amendment traced only for nested direct evals.
- A-12 does not say where the call stores the plan or where `Execute` takes it. The call is
  `BExpression.Call(null, DirectEvalMethod, paramArray, evalCallee, ..., Constant(directEvalEntry.InheritedContext))`
  (`VisitCallExpression.cs` L220) with `paramArray` the eval's own argument list (L110): a store placed before the call
  runs before `eval(g())`'s `g()`, whose own direct eval would overwrite it. `Execute` returns before L248 at L131-142
  (callee not %eval%: `InvokeFunction` or `JSTailCall`), L168-169 (empty body) and L180-181 (inert body); a take
  placed only around L248 leaves a stale plan on those paths, which a call site compiled against the older overloads
  (L105, L115; they never store) would then pick up.
- 4.1's 124a row (L222) infers "every M3 plan call stands in a with body or a held arrow, so never a proper tail call".
  `HoldsFrameBindings` (`Resolutions.cs` L526-531) holds sloppy code only; a strict arrow made in a with body inside
  `f`, e.g. `() => { 'use strict'; return eval('arguments') }`, passes A-10's gate and its call is in tail position.
  The inference is withdrawn.

### 1.2 A-12 as corrected [S]

**Recommendation** (replaces A-12's change cell and SP-10's recommendation):

1. **Store, as the last argument evaluated.** The call site's plan store is wrapped with the last argument:
   `Constant(directEvalEntry.InheritedContext)` becomes `Block(StorePlan(...), Constant(...))`, so the store follows
   every argument's evaluation, and the `Call` node, and the IL generator's tail-call re-emit of it (one more argument,
   `true`, after all the others: `DirectEvalSupport.cs` L101-102 comment), keep their shape. The stored plan carries the
   with objects themselves, captured at the store (2.2).
2. **Take on entry.** `Execute`'s first statement (L129, which all three overloads reach) takes the stored plan into a
   local and clears the slot, before any early return; a call compiled against L105/L115 finds the slot already
   cleared by the last `Execute`.
3. **Hand to the program once.** Immediately before L248 `Execute` puts the local into a second `[ThreadStatic]` slot
   for "the program about to start", cleared in a `finally` after L248.
4. **Prologue local.** The eval program's prologue, emitted in the `FastCompiler` constructor (a declared path) beside
   `#evalNewTarget` under `isDirectEvalCompilation`, makes a SkipRegistration local `#evalArgumentsPlan` from a
   `DirectEvalSupport` helper that takes and clears that second slot. A compile under the eval flag that L248 did not
   start (114a's Function constructor, indirect eval, tiering recompile) runs after the eval program's prologue has
   cleared the slot, so it finds it empty (no plan, 3a's route).
5. **Reads.** Eval code's Inherited `arguments` (the L396-399 site) reads `#evalArgumentsPlan`; arrows made in eval code
   close over it, so an arrow called after `Execute` returns, or inside another eval's run, reads its own eval run's
   plan.
6. **Pass-on** (CS-6, section 1.3): a direct eval at eval code's own top level stores `#evalArgumentsPlan` only when
   its callee answer has **no `With` entry**; otherwise it stores none (3a's route). Any other call sets its own plan
   (A-10) or none.

No compile-time flag, no cache key, no `Execute` signature change; `JSContext` is not touched (2.3).

**Not taken**: (a) the amendment's form (one `[ThreadStatic]` held around L248 and read when the read runs): escaping
closures and flag-wide compiles read the wrong plan or none; (b) the lost design 4.3's `ResolveInheritedArguments(evalRunId,
throwIfMissing)`, a plan keyed by a run id: needs a registry and a lifetime rule for ids that closures keep; (c) a
JSContext member or code-cache key (outside the folder: owner-reserved under 83a, not drafted, since nothing recommends
it).

**4.1's 124a row** (L222) reads instead: "the tail-call path (L131-142) is harmless to the plan because `Execute` takes
and clears it at its first statement on every path; the with-callee `this` change rides the same `Arguments` on both of
`Execute`'s paths".

**Not traced** [inference]: how a tiering recompile of a function made in eval code reaches `#evalArgumentsPlan`; it is
read the way the recompile reaches `#evalNewTarget`, and is named in risk 5 for the code review.

### 1.3 The pass-on and a with inside eval code (CS-6) [inference]

SP-10's "a direct eval made at eval code's own top level passes the running plan on" ignores a with inside eval code.
The plan falls back to `ResolveIdentifierWithoutWithScopes` (`JSContext.cs` L1667), which skips every with; at 3a eval
code's `arguments` goes to `ResolveIdentifier` (`VisitIdentifier.cs` L396-399; `JSContext.cs` L1632-1656), which probes
the innermost uncaptured with first. Shape: `function f() { with ({arguments:1}) return (() =>
eval("with({arguments:2}) eval('arguments')"))(); }` gives `2` at 3a and per the specification; a plan passed on would
skip the eval code's own `{arguments:2}` if the inner model answers Inherited. Whether the inner answer is Inherited or
Dynamic(With) is not traced; the fix (1.2 item 6) holds either way, so it is taken without that trace. **Not taken**:
tracing the inner model's answer first and dropping the condition if it is Dynamic(With).

## 2. M3's gate and its run-time with probe (CS-4, CS-3, CS-7; A-10, A-11, SP-9)

### 2.1 A-10's stop: holder cells only (CS-4) [code; S]

A-10 (L122) stops the plan where "a holder cell or an arrow-boundary eval shadow, compile-time visible" stands between
the call and the with. Holder cells are made when the holder's body block is entered (`VisitBlock.cs` L41,
`CreateHolderArguments`, `Resolutions.cs` L508-520), before the call inside it is compiled: deterministic. Arrow-boundary
shadows of `arguments` are made only in `ArgumentsChain` (`Resolutions.cs` L489-492), which runs when an `arguments`
reference is compiled (`TryGetArgumentsRoute` L338) or a holder chain is built: whether a plan is built would turn on
whether an unrelated `arguments` reference comes before or after the eval call in the source
(`with({arguments:1}) (() => { arguments; return typeof eval('arguments') })()` builds none; the same arrow with the
bare `arguments;` after the eval builds one).

**Recommendation**: the stop reads "no **holder cell** (`CreatedArguments`) stands in the compiler scopes from the call
out to that with"; "compile-time visible" is deleted; an arrow-boundary eval-declared `var arguments` is R-3b-14's shape
(4.1, unchanged, recorded open). The arrow-boundary shadow itself only forwards to the outer binding, so reading the with
object first there is the edition's order. **Not taken**: keeping the arrow-shadow half, derived from facts available at
the call (the arrow's `FunctionFactsOf` and whether its body references `arguments`), with its own conservativeness
argument. SP-25's scan adds the order-dependent shape (2.4). 3b-14 is unaffected (no holder cell, and no `arguments`
reference in the arrow); 3b-04, 3b-05 and 3b-15 are unaffected (3b-15's with lies outside the owner in both functions)
[inference].

A-10's offset test (CS-7) reads: a `With` entry's start offset (`DynamicEntry.FunctionOffset`, `scopes[i].Node.Span.Offset`,
`Resolutions.cs` L125) **strictly greater than** the owner's `Start.Span.Offset`, valid because both the with and the
owner enclose the call (as `CheckCrossedBoundaries` L308 compares start offsets).

### 2.2 The run-time with probe: anchors and N (CS-3) [code; inference; S]

No member at R2 serves 3b-14 as A-11 (L123) and 4.3 (L256) assume: `JSContext.ResolveWithObject` (L1611-1622) returns
null for a captured with when `IsActiveEvalOverlayBinding(name)` holds (L1618-1619), which is 3b-14's case by the #921
logic (the arrow's captured with, the overlay binding f's `arguments`) [inference, as the reviewer read it]; the plan
would fall back and stay `object`. `TryResolveWithObject` (L1546, with the HasProperty and @@unscopables steps) is
private, and so is `WithScope` (L148).

**Anchor row added to 2.2 (A-11b)** [S]:

| # | Member used | At R2 [code] | Use |
|---|---|---|---|
| A-11b | `JSContext.CaptureWithScopes()` | public, L1465-1476: the with objects, outermost first, no captured flag | at the **store** (1.2 item 1): the innermost N objects are copied into the plan |
| | `HasProperty(key)` on each object; @@unscopables through the intrinsic `Symbol` | `JSContext.CurrentIntrinsicConstructor(in KeyString)` is `internal static` (L2168-2169) and the Engine assembly grants `InternalsVisibleTo("Broiler.JavaScript.Compiler")` (`Broiler.JS/Broiler.JavaScript.Engine/AssemblyInfo.cs` L10); `KeyStrings.GetOrCreate` is already used by `DirectEvalSupport.cs` (L55, L64, L266) | re-implemented in `DirectEvalSupport` at the **read**, innermost first, as `TryResolveWithObject` L1550-1566 does |
| | `JSContext.GetWithObjectBindingValue(JSObject, in KeyString, bool)` | public, L1786-1792 | the read of the object found |
| | `JSContext.ResolveIdentifierWithoutWithScopes(in KeyString)` | public, L1667 | the fallback (A-11) |
| | `ResolveWithObject`, `ResolveIdentifier` | public, L1611, L1625 | **not used** |

**N** is the number of the callee answer's `With` entries inside the owner (2.1's offset test). At the store the
innermost N objects of `CaptureWithScopes()` are those withs [inference]: between the call and the owner only arrows
stand (the owner is the nearest non-arrow function); a function made inside a with captures the with chain
(`CreateFunction.cs` L599-600) and re-establishes it, innermost, when it runs; a with outside the owner, whether
captured or a caller's dynamic one, lies further out. Capturing the objects at the store (not N at the read) keeps the
eval code's own with pushes out of the plan (1.3). The binding test (HasProperty, @@unscopables) still runs at the read,
as GetBindingValue does.

**Not taken**: choosing N at the read from the live stack (wrong once eval code pushes its own with); probing through
`ResolveWithObject` (stays `object` for 3b-14). **If a build shows any member above unreachable**, a JSContext change
is a fix outside the compiler folder: owner-reserved (83a), drafted then as a question, and the six declared paths are
not widened by the session.

**3b-14's prediction** (`object` -> `number`, `0d996fd7`) holds only with this probe and 2.1's gate [inference]; with a
probe through `ResolveWithObject` it would stay `object` and step d would read `stop=4`. 6.3 (L333-334) and 6.5 (L379)
are read with that added.

### 2.3 A-2's reach of 3a's throwing lookup (CS-7) [code; S]

A-2 (L114) says 3a's throwing lookup is called "only where 3a calls them, plus M5's widening". A-10's gate needs the
With entries' offsets, which only 3a's `ReferenceFacts.Entries` hold (3b's entry is five fields, no offsets), so the
eval branch (`VisitCallExpression.cs` L106-110) gains a `TryGetReferenceFacts` call on the callee `eval`.
**Recommendation**: add that read to A-2 and to risk 1's reach (a name mismatch at the callee's offset throws, as
`TryGetFacts` L285 does). **Not taken**: carrying the With offsets in 3b's entry (a sixth field duplicating 3a's facts).

### 2.4 SP-9 and SP-25 as corrected [S]

- **SP-9** reads: "gate on offsets (strict start-offset comparison) plus no 3a **holder cell** between call and with
  (2.1); fallback `ResolveIdentifierWithoutWithScopes(arguments)`; with objects captured at the store and probed by the
  public members of 2.2; R-3b-14 recorded". Its not-taken list adds the arrow-shadow half (2.1) and the
  `ResolveWithObject` probe (2.2).
- **SP-25's scan list** adds, beside CI-18's and R-3b-14's shapes: (a) a closure made by eval code under a plan and
  called after the eval returns or inside another eval's run (1.1); (b) the order-dependent arrow-boundary shape of 2.1;
  (c) eval code under a plan that assigns, updates or deletes `arguments` (R-3b-15, section 3); (d) a direct eval at
  eval code's top level inside the eval code's own with (1.3). A hit is predicted by row or comes back.
- **Q-155-88** (L499-520) reads "a commit-3a holder binding of `arguments`" where it says "a holder or arrow-boundary
  `arguments` binding" and "a commit-3a binding of arguments"; its options are unchanged.

## 3. R-3b-15: writes, updates and deletes keep 3a's route under a plan (CS-5) [code; inference; S]

Only reads of eval code's Inherited `arguments` take the plan. Writes go through `VisitAssignmentExpression.cs` L219/L737
and `TryGetStaticIdentifierVariable` to JSContext's with-aware assignment, which skips a captured with for an active
overlay binding (`JSContext.cs` L1808-1815, the overlay test at L1815); `delete arguments` in eval code (RootScope.Function null) misses
`VisitUnaryExpression.cs` L67 and reaches `DeleteIdentifier` (L82/L84). Under a plan, eval code would read the with
object's `arguments` and write or delete the function's binding: in 3b-14's shape, `eval('arguments = 5; arguments')`
would read `1` where 3a and the edition read `5` (an away answer against 3a for that shape). The engine keeps read/write
coherence for #921 (`JSContext.cs` L1613-1617).

**Recommendation (SP-27)**: record **R-3b-15** "under an inherited-arguments plan, writes, updates and deletes of eval
code's `arguments` keep 3a's route", recorded open with 3b, its shape on SP-25's list (2.4 (c)) and in risk 5; no
step-d snippet holds it (3b-04, 3b-05, 3b-14 read only) [records: snippets-d-82]. **Not taken**: routing them through the
plan too, which adds `VisitAssignmentExpression`, `InternalUpdateExpression` and `VisitUnaryExpression` as declared paths
(nine).

## 4. Wording and placement corrections

### 4.1 R-3b-12 treated one way everywhere (LH-1, AP-1) [records]

The amendment holds back reading c3b3-09's field 3 as R-3b-12's cause (3.2 L199-200; Q-155-90 L546) but uses it in
4.1 (L229), section 5 (L281, L298), 6.3 (L335-336) and Q-155-87 (L476-477). The lost history left the origin open
(design-3b 5 L449, the CS2 lens: "whether the second cell comes from the compiler's construction/capture of the alias or
from the engine is not established"; the B-1c2s writer, records L570: "Not shown on paper: which engine step leaves that
entry stale"); the judge's "Location: both" (records L505) speaks of the 16 e-annexb rows, not c3b3-09. Corrected:

- **4.1's R-3b-12 row** reads: "R-3b-12, origin open | `JSContext.cs` L699-743, L1625, L1656, L1667 | recorded open; no
  fix proposed (design-3b 5); a fix found outside the folder is the owner's (83a) | c3b3-09 reads `2:2:1` at `$REF`;
  no cause attributed (Q-155-90)".
- **Section 5**: the judge's "Location 'both'" (L281) stands as the judge's paper reading of the 16 rows (4.2 gives its
  standing); the last bullet (L298) reads "R-3b-12, origin open (recorded; no fix proposed)".
- **6.3** (L335-336) reads: "the paper leans to a move [inference, low]; its direction turns on what the engine's
  global entry holds for `f`, which is not traced and is not read from c3b3-09 (Q-155-90)".
- **Q-155-87's Seen** (L475-477) reads: "...so it takes `ResolveIdentifier`, which reads the engine's `globalVars`
  entry before the property (`JSContext.cs` L1632-1672). `c3b3-09` reads `2:2:1` at `$REF` (the edition `2:2:2`); its
  cause is not read here (Q-155-90)."
- **SP-18** (L424) adds: the trace states `3b-17`'s 3b answer from the code path and does not rest on reading c3b3-09
  as the mirror's cause. If its predicted value turns on what that entry holds (on present paper it does: P-L278-279
  "what its mirror entry holds is not traced"), the PREDICTION line keeps `3b-17` unpredicted with its 2-line STOP risk,
  and **Q-155-90 goes with Q-155-87**, asked together or before it.
- **Q-155-90** (L547-556): "No 3b step depends on its cause" is withdrawn; the question reads "...(R-3b-12). Commit
  3b's prediction for snippet 3b-17 may turn on what that entry holds. Should it be read as R-3b-12's cause?";
  **Blocks**: "nothing of 3b unless SP-18's trace leans on the entry; then it goes with Q-155-87". Section 9's preamble
  (L438) reads "Q-155-90 only with Q-155-87 when SP-18's trace leans on the entry".

### 4.2 Section 5's standing, and a fourth way back (LH-2) [records]

After the cause (L277-281) add: the cause is the B-1c2s judge's paper reading under 83a; the B-1c2s package was
"drafted and verified, not accepted" at the loss (records L475-482) and taken up again by design-3b at RB-2c; its fix has
never run, c3b3 included ("84a names c3b3 only; c3b3 never ran", records L725). It is the second paper prediction for
this population: reading (viii) (records L408) refuted the first ("cannot reach"). "What would bring it back" (L294-297)
adds a **fourth route**: the paper cause is incomplete, so the 16 rows fail with sites (a)-(c) in place, again
`e-annexb-neg stop=32` and Q-155-7. The first run evidence on the shape comes before any gated step: `c3b3-01-alias-direct-block`
(exactly the failing shape) and `c3b3-04`, DECISIVE at `c3b-dev1` (design-3b 7.1, read first); a difference there is a
revision inside the development budget, or DEVSTOP Q-155-39. **6.1's e-class-neg row** (L313) adds "never run at 3b
[inference]" (design-3b 9.5 L693; records L404: c3b2 did not start it).

### 4.3 Other wording [S unless tagged]

- **A-5 / 2.3 / section 4 list (LH-4)**: "The section-17 ruling 'M2 REVISE (kept)' is met by keeping 3a's check" (L117)
  reads: "3b **departs** from the lost ruling's kept count throw (design-3b 4 L431) for Partial chains, as SP-5"; 2.3's
  M2 bullet and line L152 read "M2 = 3a's check (a departure from the lost ruling, SP-5)".
- **3.2's 3b-10 basis (LH-5)**: tagged "[inference, written after c3a-r was seen, under 119a; the mechanism is the
  B-1c2s narrowing (records L569), a reading made after c2r ran and never accepted]". The withdrawals of R-3b-8's
  clause and the message clause (L195-198) rest on the observed value (3a = edition at L318), not on the mechanism.
- **A-6 (CS-8)**: "`this`, `super` dropped as never `Identifier` references" reads: "`this` is an `AstIdentifier` in the
  compiler's tree (`BridgeTreeBuilder.Expressions.cs` L22) but has no reference answer at its offset, so the gate misses
  (`VisitIdentifier.cs` L41); `super` is an `AstSuper`".
- **A-13 (CS-9)**: the condition reads `alias.Kind == BlockFunctionAlias && varScopeKind == FunctionKind.Script` with a
  null var scope counted as Script (`Resolutions.cs` L196), as 3a tells Script from EvalCode (L202).
- **6.2 (CS-10)**: "A-1's single walk adds no per-node work there" (L325) reads "A-1 adds an append per reference and a
  sort per compile; step c's sources have r = 0".
- **4.1's 114a-M4 row and SP-15 (CS-11)**: add "at 3b a module body compiled under the eval flag (parsed with the Eval
  goal ahead of `options.IsModule`, `FastCompiler.cs` L192-194) is lowered from Eval-goal answers (Global or Static by
  kind), which 3a's lowering never read (3a kept Dynamic answers only, `Resolutions.cs` L119-120); M4's one file has no
  gated input. This is the session's reading of 118a's 'rows read the compile's goal': 3b reads answers the goal
  shaped, not the goal." SP-15's recommendation stands; not taken: reading that dependency as making 3b the goal's
  commit.
- **2.3 and 4.3 `argsList` (AP-8)**: "the kept `argsList` field" (L138) and "`argsList` kept as a field" (L257) read
  "`argsList` stored in a new field from the constructor parameter (`FastCompiler.cs` L131)".
- **1.3's 59b (AP-5)** [records]: 59b (2026-12-07) is not an answer given since design-3b was written; it moves to its
  own line, "quoted by R2's cut-over record (README L1391-1393, L1525)", and its quote ends "...as a composition of
  public answers, ..." (README L1392 continues "as reading (t) recorded FF4's names. No library change; the library
  commit stays 159fd811.").
- **4.4's 121a statement (AP-2)**: reads "121a: 3b is not R-3a-6's commit" only. **SP-28** (new): R-3b-13 (bridge
  admits, model refuses, Script level) is placed beside R-3a-6 as a **session placement**, not 121a's; *not taken*:
  later engine or bridge work, unplaced. Q-155-87 option 1 (L490) reads "R-3b-13 is named beside R-3a-6 (session
  placement)".
- **SI-1 comments (AP-3)**: 4.1's reason (L224) reads "a session reading of (liii) ('folded into any later remake made
  for another cause'): 3a is made and no remake will come; 3b is the next change of `Resolutions.cs`". SP-14 is split:
  **SP-14** keeps S-3 (c) and SI-3 (b) (the 3a amendment's "3b or a later cleanup"); **SP-29** (new) takes the SI-1
  comments in 3b; *not taken*: a later cleanup.
- **SP-21 (AP-4)**: "(spec 2.7 leaves it to the brief)" reads "a session point no rule forbids: spec 2.7 (`spec-v13.md`
  L735-736: 'Every e step is taken'; the brief decides whether a STOP at one e step ends the launch before the next)
  says nothing of continuing after a step-d STOP; RB-6c's brief ended at d (records L1066), the precedent not followed".
- **Carry-forwards 7 and 35 (AP-6)**: 4.1's rows (L233, L234) are tagged [S] and added as **SP-30**: carry-forward 7's
  part discharged by the records commit after 3b, and a 3b dated admission text filed with carry-forward 35 at n+2b;
  *not taken*: 7 left open past 3b ((lvii) OP-8 left it open, unplaced); a 3b admission text filed on its own ((lvii)
  OP-7 places only 125a's text).
- **Q-155-86's Seen (AP-7, LH-6)** [records] adds: "79a's and 82a's admissions (records L200, L377) were spent on the
  lost c3b2/c3b3; their rows are window-1 rows not read under 89a and 104a. 79a also predicted d2-18 `object` to
  `number`, the move whose role `3b-14` takes (design-3b L513)." Option 2's costs add: "under 79a's form the lost 3b
  still stopped (e-annexb, 83a; records L404) and was retaken, so admitting before the run did not save a retake".

### 4.4 Risks and the paper check (design-3b 13, 2.3's last bullet, section 7)

- **Risk 1** adds the eval branch's `TryGetReferenceFacts` read (2.3).
- **Risk 5** reads 1.2 (the take on entry; the prologue local; the pass-on condition; the tiering recompile not
  traced), 2.1, 2.2 (N and the probe members), R-3b-14 and R-3b-15.
- **Section 7 "Before mk-tree"** adds: the design check confirms 1.2's store placement (the last argument) and take
  (L129), and 2.2's members; SP-25's scan covers 2.4's four added shapes.

## 5. The predictions and the allow draft

### 5.1 Corrections to `rb8/predictions-vs-commit3a.md` (`9d49c788`) [records; inference]

- **P-L276-279** (4.4.4): "`c3b3-09`'s field 3 at 3a shows the engine's `globalVars` entry for a Script alias can hold
  an older function after a global-level direct eval (R-3b-12's ...)" reads "`c3b3-09` reads `2:2:1` at 3a and `$REF`;
  no cause is read from it (O-4)". The rest of the paragraph (what `3b-17`'s entry holds is not traced; no value
  predicted) stands.
- **P-L331-337** (4.5, "What happened") adds 4.2's standing (not accepted; never run; the second paper prediction) and
  **P-L362-365** ("What would bring it back") adds 4.2's fourth route and the c3b3-01/-04 controls.
- **P-L366-367** ("What it leaves") reads "R-3b-12, origin open (recorded; no fix proposed)".
- **P-L452** (O-2): "the paper leans to an away move" reads "the paper leans to a move whose direction turns on the
  engine's entry, not traced (O-4 goes with O-2 when the trace leans on it)".
- **3b-14** (P 4.4): its `number` holds with 2.1's gate and 2.2's probe [inference]; through `ResolveWithObject` it
  would stay `object` (`d stop=4`).
- Every count stands: `c stop=2 note=0` on 90a's fail-then-pass (c-35c `stop=0`), `d stop=6 note=183 rows=111716
  rc=10`, `d stop=0 note=189` after an admission, e steps `stop=0 note=0`. No correction above moves a predicted row:
  no gated input holds 1.1's escaping closure, 1.3's shape or R-3b-15's [inference, pending SP-25's scan].

### 5.2 The allow draft: unchanged

`rb8/allow-prev-3b.tsv` (`bf149aa4`) is not changed: no finding touches it; the reviewer reproduced its previous sums
(c3a-r/d L310, L316, L322) and new sums from v13's row text, and its 0 data rows are right under 98a. When the 3b-14
row is filed after an owner admission, its reason field reads "gate and hand-over as restated at RB-8 (amendment and
correction-1)" in place of "gate as restated at RB-8, D-18"; the row's key and sums do not change.

## 6. Outcomes

| Finding | Outcome | Where |
|---|---|---|
| CS-1 (blocking) | holds; fixed | 1.1, 1.2 (A-12, SP-10), 2.4 (a), 4.4 |
| CS-2 | holds; fixed (124a inference withdrawn) | 1.1, 1.2 items 1-2, 4.1's 124a row |
| CS-3 | holds; fixed with a refinement: the @@unscopables step can use `JSContext.CurrentIntrinsicConstructor` (internal, visible to the Compiler assembly), so no JSContext change is needed on paper | 2.2 |
| CS-4 | holds; option (1) taken, (2) not taken | 2.1, 2.4 |
| CS-5 | holds; R-3b-15 recorded (SP-27) | 3 |
| CS-6 | holds as a paper hazard; condition taken | 1.2 item 6, 1.3 |
| CS-7 | holds; fixed | 2.1, 2.3, 4.4 |
| CS-8, CS-9, CS-10, CS-11 | hold; reworded | 4.3 |
| AP-1 | holds; fixed with LH-1 | 4.1 |
| AP-2 | holds; SP-28 | 4.3 |
| AP-3 | holds; SP-14 split, SP-29 | 4.3 |
| AP-4, AP-5 | hold; reworded | 4.3 |
| AP-6 | holds; SP-30 | 4.3 |
| AP-7 | holds; Seen line added | 4.3 |
| AP-8 | holds; reworded | 4.3 |
| LH-1 | holds; fixed in 4.1, section 5, 6.3, Q-155-87, SP-18, Q-155-90 | 4.1 |
| LH-2 | holds; fixed | 4.2, 5.1 |
| LH-3 | holds; fixed with CS-1 | 1 |
| LH-4, LH-5, LH-6 | hold; reworded | 4.3 |

**Recorded from the review**: the answers-and-predictions reviewer reported one command of its own containing a
`> /proc/self/fd/1` redirect piped into `head -0`; it wrote nothing to disk but departs from the redirect rule ((lvi)
SI-2, (lviii) SI-4), and is recorded here as such.

**Owner-reserved, drafted, none decided**: Q-155-86 to Q-155-90 as in the amendment's section 9 with the changes above;
a JSContext change if 2.2's members prove unreachable (83a); the not-taken outside-folder routes of 1.2 (c).
