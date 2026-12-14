# design-3a, third dated amendment (2026-12-14, under answer 124a): M5 holds a frame by an inner try/finally

Written 2026-12-14 at RB-6b2 (SJL-15.5 B-1 redo, stage RB-6, B1_STAGE=RB-6), paper only, before the remake o3a-r4 and
before its mk-tree. It amends `s155/rb2b/design-3a.md` (sha256 `1777c696…`, never edited), as already amended by
`rb6a/design-3a-amendment-2026-12-14.md` (`dddcaf31…`) and `rb6a/design-3a-amendment-2026-12-14-117a.md` (`1226fca1…`).
Where this text and those differ on M5's hold, this text governs. Nothing else in them changes.

Tags: **[code]** read in the named file (R1 = `c18743475f697970f1c541e594e15f14213eb58b`, read by `git show`; src-r3 =
`s155/b1/c3a/src-r3`, sums `954e927d…`); **[run]** seen in a recorded check output; **[inference]** reasoned, not run;
**[S]** a design statement (this amendment's).

## 0. The answer this amendment carries

124a (Q-155-83), as the records file states it (`common-rules-1118-reconstructed.md`, owner answer of
2026-12-14T17:34:12Z):

> "Inner try/finally (Recommended)". A dated amendment to design-3a 3.6 replaces the rethrowing catch with an inner
> try/finally that holds the frame (CreateFunction.cs only, a declared path; tail calls stay blocked by
> ILCodeGenerator.VisitTryCatchFinally.cs L16-17). One remake from src-r4 carries 124a's change and SI-2's holder-chain
> consistency check; then c3a-compile-3 and c3a-dev3 (the last development check; DEVSTOP_Q Q-155-39) before RB-6c.
> Predicted [inference]: 3a-24 and 3a-37 give RangeError; nothing else moves; c3a-dev3 otherwise equal to c3a-dev2.

What was seen (Q-155-83's draft, `b1/notes/RB-6b-actions.log` L75-79; CORRECTION 3 at L48) [run]: at c3a-dev1 and
c3a-dev2, `3a-24-tail-depth` and `3a-37-arrow-tail-depth` ended in `Stack overflow.` / `Repeated 7440 times:` (3a-24) and
`Repeated 7152 times:` (3a-37), then `Aborted` and `# exit=134` (`b1/dev/c3a-dev2/snippets/3a-24-tail-depth.out.txt`,
`3a-37-arrow-tail-depth.out.txt`). The snippets' own `try { r = run(); } catch (e) { r = e.name; }` never ran. Commit 2
answered `function` and `0`, both with `# exit=0` (`b1/dev/c2-dev2/snippets/`).

## 1. The places this amendment changes

| Place | Text now | Reads, from this amendment |
|---|---|---|
| design-3a 3.6 (L689-747), "The change" (L705-708) | "gets a catch that rethrows on its frame-pop try, which blocks tail calls inside it" | "gets an inner try/finally inside its frame-pop try, which blocks tail calls inside it" (section 2) |
| design-3a 3.6, the sketch (L719-729) and the paragraph after it (L731-735) | `TryCatchFinally(bodyExpression, Catch(p, Throw(p, typeof(JSValue))), Pop)`; the catch's type and `throw p`'s trace reset | the sketch of section 2.4; that paragraph is withdrawn (no catch, no rethrow, no exception parameter) |
| design-3a 3.1, the `CreateFunction.cs` row (L149), "the frame-held tail call (L469-480, 3.6)" | (mechanism-neutral) | the frame-held tail call by the inner try/finally (3.6 as amended here); at R1 the frame-pop try is L482-484, in src-r3 L496-511 |
| first amendment, anchors table row "CreateFunction L321-323 (frame push), L469-480 (frame-pop `TryFinally`)" (L115) and its 2.4 "M5: unchanged, at CreateFunction L473-484" (L408) and the paths table's `CreateFunction.cs` row (L445) | "M5 unchanged" | M5's mechanism is changed by this amendment at the same anchor (R1 L482-484; src-r3 L474-475 and L496-511), in the same declared file; M5's predicate (who is held) is unchanged |
| design-3a section 4, row **R-3a-2** (L782) | "deep tail recursion (100,000) in a frame M5 holds ... `RangeError`, `RangeError`" | unchanged in its words and answers; its mechanism is now the one section 3 states, so the row's answers are again this design's prediction (section 5) |
| design-3a 5.2, rows `3a-24-tail-depth` (L855) and `3a-37-arrow-tail-depth` (L865), DIAG | `RangeError`, `RangeError` (R-3a-2) | unchanged (section 5) |
| design-3a 7.4 (L1027), the residual moves 24 and 37 | "away (R-3a-2)" | unchanged |
| design-3a 11, risk 5 (L1245-1247) "M5's catch: `Catch(p, Throw(p, typeof(JSValue)))` keeps the exception object's identity but resets its CLR stack trace" | the trace reset | withdrawn: no catch, so no reset (section 4). The rest of risk 5 stands: `finally` order, generator and async bodies, the predicate's two clauses |
| design-3a 12.1, row DS-10 (L1282) | a fix record of 2026-12-11 | kept as history; superseded by this amendment |
| RB-6b's SP-B4 and CORRECTION 3 (`RB-6b-actions.log` L48) | SP-B4 already superseded by SI-3 | 124a answers SI-3; nothing more |

code-map-3a.md 5.2 (L297-298: "a non-transparent try blocks tail calls only when it is nested in another try or has a
catch, so the outermost frame-pop try/finally does not block them") is not changed. It is the rule this amendment uses
(section 2.2). The code map's 5.4 item 4 (L330-334: patch 03 "resolves the tail call inside the frame-pop try", 77a) still
holds in its words: the held tail call is still resolved inside the frame-pop try, as an ordinary call.

## 2. The hold, exactly [S]

### 2.1 What is held, and who

M5's predicate is unchanged: `HoldsFrameBindings` (src-r3 Resolutions.cs L458-463 [code]). It covers sloppy code (the
per-function facts are not read for strict code, CreateFunction.cs L347), not a generator, not async,
`DirectEvalOrWithWithin`, and either a holder (`CreatesArguments`, clause (i)) or an arrow with a direct eval in its own
body (`DirectEvalInBody`, clause (ii)). Generator and async bodies still have no frame-pop try (CreateFunction.cs
L500-501 in src-r3 [code]).

### 2.2 The region

For a held function the body's frame-pop try becomes two nested try regions:

- **outer**: the frame-pop `try { body } finally { Pop }`, exactly the base's (R1 CreateFunction.cs L482-484 [code]). It
  is non-transparent and is the outermost try of the function's lambda.
- **inner (new)**: `try { body } finally { }`, built by `BExpression.TryFinally(bodyExpression, BExpression.Empty)`
  (BExpression.cs L468-470 [code]) as the outer try's body.

`body` is the same `bodyExpression` as today (the statement list ending with the return label
`Label(r, JSUndefined)`, src-r3 L478 and L486-489), class-constructor normalisation included. A non-held function keeps
the base's single `TryFinally(bodyExpression, Pop)`, as in src-r3 L509-511.

### 2.3 What runs in each finally

- The **inner finally runs nothing**. It is `BExpression.Empty`: type `void` (BEmptyExpression.cs [code]), emitted as no
  IL (ILCodeGenerator.VisitEmpty.cs L8 [code]). So `VisitTryCatchFinally` adds no `pop` for it (L110-111 [code]), and
  `FinallyBranchScanner` finds no branch out of it, so there is no guard try (L28-30 [code; inference on the scanner's
  answer for an empty node]).
- The **outer finally runs `JSContextStackBuilder.Pop(stackItem, cs.Context)`**, as at the base, once, after the inner
  region has completed normally or by an exception.

The frame is therefore pushed and popped exactly as at commit 2. The hold is only the inner region's effect on the IL
generator's tail-call rule (2.4). No exception variable is declared: src-r3's `cs.CreateException("#holdFrame")` (L475;
FastFunctionScope.cs L852-859 adds a scope variable of type `Exception`) and the `Catch`/`Throw` (L505-508) go.

### 2.4 Why tail calls stay blocked [code]

`ILCodeGenerator.VisitTryCatchFinally.cs` at R1:

- L16: `var transparent = tryCatchFinallyExpression.TailCallTransparent;`. `BExpression.TryFinally` builds a node whose
  `TailCallTransparent` is false (BExpression.cs L468-470; the init-only property's default, BTryCatchFinallyExpression.cs
  L30). Only `TailCallTransparentTryFinally` (BExpression.cs L476-478) sets it, and the compiler uses that only for
  completion-tracking wrappers. If a map visitor rebuilds the node, it goes through `BExpression.TryCatchFinally`
  (BExpressionMapVisitor.cs L534-535), so it stays non-transparent.
- L17: `var blockTailCalls = !transparent && (tailCallTryDepth != 0 || tryCatchFinallyExpression.Catch != null);`.
  - The outer frame-pop try is visited first with `tailCallTryDepth == 0` and no catch, so it does not block, as at the
    base. c2-dev2's 3a-24 (`function`) and 3a-37 (`0`) completed 100,000 tail calls through it [run].
  - L18-19 then raise `tailCallTryDepth` to 1. The inner try, visited inside it, has `tailCallTryDepth != 0`, so
    `blockTailCalls` is true and L20-21 raise `tailCallBlockedDepth`.
- While the inner try's body is visited, `TryEmitJavaScriptTailCallValue` returns false (ILCodeGenerator.VisitCall.cs
  L49-50). So a call in tail position in the body (`return g(n - 1);`, `return h();`, a direct eval's `Execute`) is an
  ordinary call, and the frame stays while the callee runs, exactly as the rethrowing catch made it (that catch blocked
  through the `Catch != null` half of the same L17).
- A user `try`/`catch` in the held body lifts only its own block while its catch body is visited (L75-80). A user
  `finally` lifts only its own (L97-102). The enclosing inner hold's block survives both, as the catch's did. So every
  call site in a held body is blocked or not blocked exactly as under src-r3, and the hold's two forms block the same
  tail calls [code].
- The inner finally (empty) is visited with the inner block lifted (L97-102), which affects nothing: it holds no call.

This is the same rule the base relies on for a `with` statement's nested real try/finally (VisitWithStatement.cs L36-38
at R1 [code]): a call inside a `with` body in a function is never a proper tail call.

### 2.5 The sketch [S; the remake's code fills it inside CreateFunction.cs only]

```diff
 // Declarations/FastCompiler.CreateFunction.cs, src-r3 L474-475 and L496-511 [sketch]
-            // 77a (commit 3a; design-3a 3.6): the exception a held frame's catch rethrows, declared with the body's locals.
-            var frameHold = HoldsFrameBindings(functionDeclaration, sloppyFacts) ? cs.CreateException("#holdFrame") : null;
+            // 77a (commit 3a; design-3a 3.6 as amended under 124a): whether the frame-pop try holds the body's tail calls.
+            var holdsFrame = HoldsFrameBindings(functionDeclaration, sloppyFacts);
 ...
-            // ... a catch that rethrows blocks the IL generator's tail call there, ...
+            // ... an inner try/finally nested in the frame-pop try blocks the IL generator's tail call there (a try inside
+            // another try), so the frame, and the bindings eval code nested in it may read, stay while a callee runs; no
+            // catch, so an exception passes through unchanged. Generator and async bodies have no frame-pop try.
             var block = functionDeclaration.Generator || functionDeclaration.Async
                 ? BExpression.Block(vList, bodyExpression)
                 : BExpression.Block(
                     vList,
-                    frameHold != null
-                        ? BExpression.TryCatchFinally(
-                            bodyExpression,
-                            BExpression.Catch(frameHold.Variable, BExpression.Throw(frameHold.Variable, typeof(JSValue))),
-                            JSContextStackBuilder.Pop(stackItem, cs.Context))
-                        : BExpression.TryFinally(
-                            bodyExpression,
-                            JSContextStackBuilder.Pop(stackItem, cs.Context)));
+                    BExpression.TryFinally(
+                        holdsFrame ? BExpression.TryFinally(bodyExpression, BExpression.Empty) : bodyExpression,
+                        JSContextStackBuilder.Pop(stackItem, cs.Context)));
```

For a non-held function the emitted tree is then byte-for-byte the R1 form (L482-484), as it already was in src-r3.
Only `CreateFunction.cs` changes for 124a. `HoldsFrameBindings` (Resolutions.cs L454-463) is unchanged: its comment
speaks of "whether a function's frame-pop try holds its tail calls", which stays true.

*Not taken* [S]:

- (a) `Pop` in the inner finally and an empty outer finally. It is equivalent, but it moves the base's frame-pop code
  out of the outermost try, and nothing gains.
- (b) A `TailCallTransparent` flag set false by hand. That is already the default.
- (c) Option 2 and option 3 of Q-155-83 (keep the catch and restate R-3a-2; a filter or fault region outside the
  compiler folder). Not chosen by 124a.

## 3. How the budget's RangeError now reaches the snippet's own catch

**The host's budget** [code]:

- The script host runs JavaScript on its own thread of `ScriptHostStackBytes = 16 * 1024 * 1024` (Program.cs L128,
  L131-132, L165 at R1), with `ScriptHostStackReserveBytes = 4 * 1024 * 1024` (L129).
- It sets `ScriptHostMode = true` and `MaxStackUsageBytes = ScriptHostStackBytes - ScriptHostStackReserveBytes` (L243-244;
  the module host the same at L366-367).
- Its comment (L121-127) states the intent: the budget "trips 'Maximum call stack size exceeded' once JavaScript has
  consumed the budget, leaving the rest for the `catch` that handles it (see CallFrameStack.StackUsageLimit)".

**Where it throws** [code]:

- Every frame push reserves a slot through `Reserve()` (CallFrames.cs L183-193), which calls `EnsureWithinStackBudget()`
  (L197-234).
- At the budget it sets `stackOverflowMark = current` and throws `JSEngine.NewRangeError("Maximum call stack size
  exceeded")` (L229-233).
- Below the mark the budget is not enforced (L218-224): "inside the handler for an overflow already reported, running on
  the reserve". Climbing back above the mark clears it (L226).
- The frame is pushed in the function's prologue, before its frame-pop try (src-r3 CreateFunction.cs L330-332). So the
  RangeError is raised in the callee's prologue. It leaves the caller's call site, which stands inside the caller's two
  try regions (2.2).

**Why the catch form aborted** [the engine's own note, code; the cascade, inference as CORRECTION 3]:

- CallFrames.cs L136-145 and L166-178 state that ".NET runs a catch handler as a funclet on the still-live stack": "the
  stack is not reclaimed until the handler finishes", so a JavaScript `catch` for this RangeError "is still, physically,
  as deep as the throw was".
- Under src-r3 each held frame's `catch (Exception)` caught the RangeError and threw it again from inside its handler.
  A throw from inside a handler starts a new dispatch while that handler is still on the stack. About 7,000 held frames
  (`Repeated 7440 times`) thus nested about 7,000 handlers and dispatches on top of the deepest frame, which used up the
  4 MiB reserve and killed the process (exit 134) [run: the outcome; inference: the nesting].

**Why the finally form reaches the catch** [inference, medium; .NET's two-pass exception model as the engine's note
describes it; not run]:

1. No held frame has a catch now. The first pass of the dispatch looks for a handler outward and finds the first one in
   the snippet's own code: `catch (e)` of `var r; try { r = run(); } catch (e) { r = e.name; }` (3a-24 L6, 3a-37 L5).
   `run` and the program are not held (2.1: `run` is a plain function; the program is not a function).
2. The second pass runs, innermost first, each held frame's two finally handlers (the empty inner one, then `Pop`) and
   each unheld frame's `Pop`. Each handler is a funclet that returns before the next one runs, so they do not nest. The
   stack stays about as deep as the throw point plus one handler. `Pop` (CallFrames' pop) calls no `Reserve()`, so no
   budget check runs there.
3. Then the snippet's catch handler runs, still on the deep stack (L169-172). It is below the mark, so any frame it
   pushed would spend the reserve (L218-224). It pushes none: `e.name` is a property read and `r = …` an assignment. It
   stores `"RangeError"` (the error made by `JSEngine.NewRangeError`) and returns. The stack is released, execution
   climbs above the mark (L226), and `print` writes the line.
4. The process ends normally: `# exit=0`.

This is the path any deep non-tail recursion through ordinary (unheld) sloppy function frames already takes at the base,
since every such frame has the same frame-pop try/finally (R1 L482-484). The budget's comments at Program.cs L121-127 and
CallFrames.cs L130-147 were written for this path. The engine's own test of a catchable RangeError after deep recursion
is `Broiler.JavaScript.BuiltIns.Tests/ProxyRecursionTests.cs` (L71-78, a recursing proxy trap caught by `catch (e) {
result = e.name; }`) [code]. It runs in a default context (`new JSContext()`, L12), not the script host's budget, so it
is supporting evidence only [inference].

## 4. Predicted answers [inference; not run]

| Snippet | Kind | c2-dev2 | c3a-dev2 (o3a-r3) | design-3a 5.2 | Predicted at c3a-dev3 (o3a-r4) |
|---|---|---|---|---|---|
| `3a-24-tail-depth` | DIAG | `function`, exit 0 | process abort: `Stack overflow.`, `Repeated 7440 times`, `Aborted`, exit 134 | `RangeError` | **`3a-24-tail-depth => RangeError`, `# exit=0`**, no `Stack overflow.` and no `Aborted` line |
| `3a-37-arrow-tail-depth` | DIAG | `0`, exit 0 | process abort: `Repeated 7152 times`, exit 134 | `RangeError` | **`3a-37-arrow-tail-depth => RangeError`, `# exit=0`** |

Both rows' expected value in `b1/c3a/expected-snippets-3a-dev.tsv` (c23823b0; rows 105 and 118, DIAG `RangeError`) is
met. Under the brief's V-1 rule a DIAG row is read by hand: an exit other than 0, or a `Stack overflow.` or `Aborted`
line, is a process abort and is **not clean** for 3a-24 and 3a-37 under 124a. If c3a-dev3 shows that, the stage stops at
the last development check (DEVSTOP_Q Q-155-39). The depth at which the budget trips (about 7,000 frames under src-r3)
may shift slightly with the second try region per held frame. The answer does not depend on it.

Against commit 2 the two rows still move (`function` → `RangeError`, `0` → `RangeError`): R-3a-2's designed away moves.
At step d this is under 101a (Q-155-7 at the stop), and Q-155-60 / 103a was decided on R-3a-2 as a RangeError, which this
amendment restores.

Risk 5's CLR stack-trace reset goes away: an exception that crosses a held frame keeps its full CLR trace, as at the base.

## 5. Every snippet and probe whose answer could move, and why it does not [code for the reach; inference for the answers]

**What can differ at all** between the catch form (o3a-r3) and the finally form (o3a-r4), for a held frame:

- (1) **Tail calls**: none. The same call sites are blocked (2.4).
- (2) **Finally order and frame pop**: none. `Pop` runs once, last, in both. The inner finally is empty.
- (3) **Normal completion and `return`**: none. The return label is inside the body in both. Both save the try's value
  (VisitTryCatchFinally L39-48).
- (4) **An exception crossing a held frame**: JavaScript gets the same exception object in both. The catch rethrew the
  caught object itself (`Throw(p, …)`, design-3a 3.6 L734: "keeps the exception object's identity"). Only the CLR stack
  trace and the stack depth during dispatch differ.
- (5) **Generator and async bodies**: untouched; they have no frame-pop try.

So an output can move only where (4) applies and the output shows a CLR trace or depends on the dispatch depth.

**The outputs** [run]: c3a-dev2's 80 other snippet outputs hold only `<id> => <value>` lines and `# exit=0`, with no
trace line. The host prints a CLR trace only for an uncaught exception (Program.cs L144-154). The probe outputs
(`probes-b1.txt`, `probes-bundle/answers.tsv`) are answers only.

**Inputs that reach a held frame** (the predicate of 2.1 applied to each text; snippets-d-82 and both probe sets):

| Input | Held frame(s) | Does an exception cross a held frame? | Predicted |
|---|---|---|---|
| `3a-01`-`3a-05`, `3a-07` (y04 family) | the outer arrow and `h` (holders with an eval within), `g` (clause ii); 3a-07 `h` (holder with its own eval) | no | unchanged (y04's `function:function` needs the frame kept: still kept, 2.4) |
| `3a-06` | the outer arrow (holder, eval within), `g` (clause ii); `h` is not a holder and has no eval of its own: not held | no | unchanged |
| `3a-15` | `mk` (holder), the returned arrow (clause ii) | no | unchanged (`object`, RS2 escape) |
| `3a-16`, `3a-17`, `3a-32`, `3a-45`, `3a-47` | `g` or the arrow (clause ii) | no | unchanged |
| `3a-18` | `g` (clause ii) | no: the ReferenceError is thrown in `k` (no eval: not held) after `g` returned, and caught in `f` (not held) | unchanged (`ReferenceError:undefined`) |
| `3a-24` | `g` (holder, eval within: clause i), the n===0 arrow (clause ii, never reached) | **yes, the budget's RangeError** | **moves: abort → `RangeError` (section 4)** |
| `3a-27` | `g` (holder with its own direct eval) | no | unchanged (`function`) |
| `3a-29` | each `() => eval("i")` (clause ii) | no | unchanged (`0,1,2`) |
| `3a-33` | `g` (holder with its own eval) | no | unchanged |
| `3a-35` | `p`, the parameter arrow (clause ii) | no | unchanged |
| `3a-36` | `g`, `h` (clause ii) | no | unchanged (`2`: g's frame kept while `h` runs, 2.4) |
| `3a-37` | `g` (clause ii) | **yes, the budget's RangeError** | **moves: abort → `RangeError` (section 4)** |
| `3a-38` | `g` (clause ii: its body's `eval("typeof arguments")`; a parameter named `arguments`, so not a holder) | no | unchanged (`undefined`, 121a) |
| `3a-42`, `3a-43` | the outer arrow `A` (clause ii); the holder has no eval or `with` within: not held | no | unchanged |
| `3a-44` | `h` (holder, parameter eval within) | no | unchanged |
| `3a-46` | the holder (a `with` within) | no | unchanged |
| `3a-48` | `h` (clause ii) | no | unchanged |
| `3a-51` | `h` (holder, `g`'s eval within), `g` (clause ii) | no | unchanged |
| `3b-14` | `() => typeof eval('arguments')` (clause ii) | no | unchanged |
| `s12-offset-key` row `key-in-arrow` | `() => eval('v')` (clause ii) | no | unchanged |
| bundle probe `V015-FF5` | `() => eval('var x = 2')` (clause ii) | no | unchanged (`1`, C1 FF5) |

**Inputs that reach no held frame**, so the generated tree is the R1 form and they are unchanged by construction:

- the other 3a snippets: 08-14, 19-23, 25, 26, 28, 34, 39-41, 49, 50; 30 and 31 are async, so they have no frame-pop
  try. 3a-25's holder has only an indirect eval, which `DirectEvalOrWithWithin` does not count;
- the other 3b and c3b3 snippets: their functions are non-arrow (never held), or their arrows have no direct eval of their own and are not holders;
- s12-blockargs, s12-eval-scopes and s12-function-kinds (s12-eval-scopes' eval rows are non-arrow functions or class code, which is strict);
- every **B-1 probe**: the ff6-*, pn1-* and rs2-strict-* arrows are strict (class code or `'use strict'`); `rs2-arrow-param-eval-arguments` has its eval in the parameters only and is not a holder; the `blockargs-*` holders have no direct eval or `with` within.

So **no B-1 probe can move** under 124a, and **85 MATCH, 0 DIFF, 1 EQUAL** (105a) is predicted as at c3a-dev2.

**Step populations (RB-6c, not run here)** [inference]: a test that recursed deeply through a held frame would have
aborted under o3a-r3. Under o3a-r4 it behaves as the base's deep non-tail recursion does. No such test is known. SI-3's
recommended scan belonged to Q-155-83's option 2 and is not ordered by 124a. Every other test that reaches a held frame
falls under (1)-(5) above and is unchanged.

**Predicted c3a-dev3, from 124a alone** [inference]: devcheck CLEAN, with 18 DECISIVE and 90 EXPECT rows EQUAL, 14 DIAG,
B-1 85 MATCH, 0 DIFF, 1 EQUAL, 0 exception lines and 0 warnings. Read by hand, 3a-24 and 3a-37 give `RangeError` with
exit 0. devcmp against c3a-dev2 is DIFFERENT in exactly 3a-24 and 3a-37, and probes-bundle and probes-b1 are EQUAL.
SI-2's check, made in the same remake, changes no answer (`rb6a/design-3a-si2-2026-12-14.md`, section 5). c3a-compile-3
is predicted at 0 warnings, 0 errors.

## 6. What this amendment does not change

- M1-M4, M5's predicate, the declared paths (the twelve of RB-6a3's record), the message (design-3a section 9) and
  every other answer, row, residual or allow-file statement of design-3a and its two amendments.
- The development expected file `b1/c3a/expected-snippets-3a-dev.tsv` (c23823b0).
- 123a's record and SI-2's mapping are their own texts (`rb6a/design-3a-record-2026-12-14-123a.md`,
  `rb6a/design-3a-si2-2026-12-14.md`).
