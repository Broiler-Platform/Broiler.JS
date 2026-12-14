# Design check of o3a's third remade source (src-r4; RB-6b2, before the mk-tree of o3a-r4)

Written 2026-12-14 by RB-6b2's implementer, after src-r4's final bytes (`b1/c3a/src-sums-o3a-r4.txt`, sha256
`3ad694660bce8dd8463fd3c83eeaef69697396d87e9b7ef2917e74f77c0f75ed`) and before mk-tree. Nothing was built or run to
write it. The reading it rests on is `b1/notes/RB-6b2-actions.log`'s READING line for src-r4 (18:10:09Z), written before
src-r4 was made (`cp -a` of src-r3 at 18:10:46Z).

Governing texts, in order (each hashed and cont-listed before this check):

1. `rb6a/design-3a-corrections-2026-12-14-rb6b2.md` (`50358184…`), the paper review's corrections C-1..C-4;
2. `rb6a/design-3a-amendment-2026-12-14-124a.md` (`9a1bf750…`), the third amendment (124a; 3.6's hold);
3. `rb6a/design-3a-record-2026-12-14-123a.md` (`70d0e25c…`), 123a's dated record (no code);
4. `rb6a/design-3a-si2-2026-12-14.md` (`4502a5a4…`), the SI-2 mapping (3.5 item 2, risk 3, 7.1);
5. `rb6a/design-3a-amendment-2026-12-14-117a.md` (`1226fca1…`), `rb6a/design-3a-amendment-2026-12-14.md`
   (`dddcaf31…`), `rb2b/design-3a.md` (`1777c696…`).

File:line below is in `b1/c3a/src-r4` (paths under `Broiler.JS/Broiler.JavaScript.Compiler/`; `RES` =
`Syntax/FastCompiler.Resolutions.cs`, `FFS` = `Scope/FastFunctionScope.cs`, `CF` = `Declarations/FastCompiler.CreateFunction.cs`).

## 1. What changed against src-r3 (`diff -r src-r3 src-r4`)

Exactly three of the twelve declared files; the other nine are byte-equal to src-r3's (`src-sums-o3a-r4.txt` against
`src-sums-o3a-r3.txt`: three lines differ, the paths equal).

| File | src-r3 sha256 | src-r4 sha256 | For |
|---|---|---|---|
| `CF` | `2d18d4d1…` | `5205bb55…` | 124a |
| `FFS` | `c8cb7eeb…` | `3ae5de66…` | SI-2 (the record's two members and their enum) |
| `RES` | `f939cc42…` | `adc96316…` | SI-2 (hand-back, record, check) |

No file outside the twelve of `paths.txt` (2e4131b3), `deleted.txt` empty, no test, no project file, nothing outside the
compiler folder. Line ends: `line-ends-o3a-r4.txt` (`057a1808…`) RESULT OK, its body equal to `line-ends-o3a-r3.txt`'s
(every hunk LF; CRLF lines equal R1's; BOMs kept; the two new files LF only).

## 2. 124a: the hold by an inner try/finally (124a amendment 2.1-2.5; C-3)

| Item | Code |
|---|---|
| M5's predicate unchanged (sloppy, not generator, not async, `DirectEvalOrWithWithin`, holder or arrow with its own body eval) | RES L522-531 (`HoldsFrameBindings`, text unchanged; its comment "whether a function's frame-pop try holds its tail calls" stays true) |
| The exception variable goes: no `cs.CreateException("#holdFrame")`, no `Catch`, no `Throw` | CF L474-475: `var holdsFrame = HoldsFrameBindings(functionDeclaration, sloppyFacts);` (a bool); no other reference to `#holdFrame`, `frameHold` or `typeof(JSValue)` in the hold |
| The region: outer = the frame-pop `TryFinally(…, Pop)`, R1's L482-484 form; inner (held only) = `TryFinally(bodyExpression, BExpression.Empty)` as the outer try's body | CF L504-508 (L506-508 the call): `BExpression.TryFinally(holdsFrame ? BExpression.TryFinally(bodyExpression, BExpression.Empty) : bodyExpression, JSContextStackBuilder.Pop(stackItem, cs.Context))` |
| A non-held function's tree is R1's `TryFinally(bodyExpression, Pop)` | CF L506-508 with `holdsFrame` false: the same call R1 L482-484 makes |
| Generator and async bodies: no frame-pop try | CF L502-503 (`BExpression.Block(vList, bodyExpression)`, unchanged) |
| The comment states the mechanism (an inner try/finally nested in the frame-pop try blocks the tail call; the inner finally runs nothing; no catch; Pop once, last) | CF L496-501 |
| Tail calls stay blocked: the inner try is non-transparent (`BExpression.TryFinally`, R1 BExpression.cs L468-470) and nested, so ILCodeGenerator.VisitTryCatchFinally.cs L16-17 (R1, read only) blocks; the outer try does not | no code here (the IL generator is not a declared path and is not changed) |
| The frame push is the first statement of `sList`, inside `bodyExpression`, so inside both try regions (C-3) | CF L330-332 (unchanged); `bodyExpression = BExpression.Block(sList)` about L486 |
| Only `CF` changes for 124a | `diff -r` (section 1) |

124a's predictions (amendment section 4, section 5; C-3, C-4) are carried to the c3a-dev3 prediction line in the stage
log; no row of the development expected file changes.

## 3. 123a: the dev1 overlay rule stands inside design-3a (the 123a record; no code)

| The record's fact | Code in src-r4 (unchanged from src-r3) |
|---|---|
| (1) it reaches M2's arrow shadows of `arguments` (3.3), needed by 3a-45 | FFS L732 (`variable.IsEvalShadow && variable.Name == "arguments"`), comment L723-726; RES `ArgumentsChain` builds those shadows by `CreateEvalShadow` (RES L487-493 loop; FFS L1053-1073) |
| (2) it changes the content of the `with` fallback overlay 3.7 keeps | FFS `GetWithFallbackVariables` (L710-742), read by VisitCallExpression.cs L665-672 and L688-695 (unchanged) |
| (3) the mechanism (Register overwriting an initialised binding) | at R1, engine side only; no code of 3a's |
| (4) read after c3a-dev1 was seen | records only (RB-6b-actions.log L20, L22, L23) |

123a says no run is made for it and the code stands: src-r4 keeps FFS L723-732 byte-equal to src-r3's. design-check-o3a-r3.md's
RESULT is read as RB-6b's CORRECTION 1 states, closed by 123a.

## 4. SI-2: the holder chain's consistency check (design-3a 3.5 item 2, section 11 risk 3, 7.1; the SI-2 mapping 3.1-3.4 with C-1, C-2)

This is the corrected mapping for design-3a 3.5 item 2 (RB-6b's CORRECTION 2 found design-check-o3a.md's section 3
row mapping it to M2's general walk only).

| Item | Code |
|---|---|
| 3.1: the record, on the holder's **body scope** beside `CreatedArguments`: the crossed arrow boundaries' node offsets in walk order (the key `CheckCrossedBoundaries` uses) and how the chain ended (None / Partial / Complete) | FFS L1081-1104: `internal enum ArgumentsChainEnd { None, Partial, Complete }` (L1086-1091), `internal int[] CreatedArgumentsCrossed { get; set; } = [];` (L1098), `internal ArgumentsChainEnd CreatedArgumentsChainEnd { get; set; }` (L1104) |
| 3.1: `ArgumentsChain` hands back its crossed list and ending to the holder call only; M2's call and its own check unchanged | RES L431-432 (the three-parameter form, forwarding with discards; M2's call RES L338 `ArgumentsChain(scope.Top, facts, out _)` unchanged in text), L434-444 (the five-parameter form: `crossedBoundaries = crossed`, `chainEnd = None`), L483 (`chainEnd = outer.IsEvalShadow ? Partial : Complete`, after the `outer == null` return at L480-481, so None where no outer binding), L484-485 (M2's `CheckCrossedBoundaries` call unchanged) |
| Ending kinds as the mapping defines them: Complete = a binding that is not an eval shadow (case (iii), the holder's or enclosing function's own, the materialised one); Partial = an eval shadow already made (an arrow boundary's shadow or another holder's cell, `IsEvalShadow` true for both: FFS L1066, L1127); None = no outer binding | RES L446-481 (the walk, unchanged) and L483 |
| 3.1: when: once, in `CreateHolderArguments`, before `CreateCreatedArguments` | RES L512-519 (offsets from `crossed[i].Function.Start.Span.Offset`; both members set; then `CreateCreatedArguments`), called from VisitBlock.cs L41 (unchanged) at the body block's start |
| 3.2 (with C-1): the comparison at every **BlockFunction-first** reference, in `TryGetArgumentsRoute`'s BlockFunction branch, after the holder's body scope is found; one place for reads/`typeof`/calls/`with` fallback (VisitIdentifier.cs L362), assignment (VisitAssignmentExpression.cs L199) and destructuring (L720) | RES L329-336 (`TryGetCreatedArguments(…, out binding, out var holderBody)`; false → the base's lowering stays, as before; then `CheckHolderChain(facts, holderBody)`); RES L344-359 (`TryGetCreatedArguments` also hands back the body scope) |
| `CreatedArgumentsOf` (the declaration's own evaluation) is not a reference and is not checked | RES L406-419 (unchanged) |
| 3.2: the expected set: entries after the first BlockFunction entry (= `FirstLowered`), up to the next BlockFunction entry; With skipped; SloppyDirectEval entries added unless the binding function's own | RES L373-388 |
| 3.2: half 1 (every recorded offset in the expected set, else throw) | RES L390-397 |
| 3.2: half 2 (Complete: distinct recorded count = expected count, else throw); Partial: half 1 only | RES L399-400 |
| 3.2: None: not compared | RES L370-371 |
| 3.3: `InvalidOperationException` in `CheckCrossedBoundaries`' form and wording | RES L394, L400 |
| `CheckCrossedBoundaries`' comment points to the new check (comment only) | RES L288-292 |
| 3.4: files `RES` and `FFS` only for SI-2 | `diff -r` (section 1) |
| C-2: the one shape that would throw at step a (a holder in the parameter expressions of an arrow whose direct eval is in its body only) | a prediction, no code; added to RB-6c's step-e scan list |

Readings (the mapping's, kept): the expected set stops at the next BlockFunction entry (not taken: to the end of the
entries); None is not compared (not taken: half 1 at None); the comparison at BlockFunction-first references only (C-1;
not taken: also where M2's walk ends Partial at a holder's cell). No new reading is made here.

## 5. Everything else

Every other item of design-3a as amended (M1-M4, M5's predicate, SP-28, SP-32, A-1..A-14, V-1/V-2, the carried
deletions, SI-3 (a)) maps as `design-check-o3a.md` (78d52f37) and its addenda `design-check-o3a-r2.md` (52f0287d) and
`design-check-o3a-r3.md` (bf51b2f7) give it, at the same file:line in the nine unchanged files. In `RES` the lines from
L291 on move (the new check and the second `ArgumentsChain` form; section 4 gives the new numbers); in `FFS` only the
lines after L1080 move (by 25); in `CF` only the lines after L496 move (src-r3 L502-511 became src-r4 L502-508).

## 6. The message

`b1/c3a/message-3a.txt` (`e124644c…`) is **unchanged**. design-3a section 9's text is mechanism-neutral for the hold ("resolves
a tail call inside its frame-pop try when the model says a direct eval or a with statement stands within it"), which
stays true under 124a, and its residual "deep tail recursion in a held frame" is R-3a-2, whose words 124a keeps. Neither
124a's amendment (its section 6: "the message (design-3a section 9)" unchanged), 123a's record nor the SI-2 mapping
changes section 9.

## RESULT

No file outside the twelve declared paths; no behaviour the design as amended does not state (124a's amendment section
2.5 coded as sketched; the SI-2 mapping 3.1-3.4 with C-1 coded; 123a's code unchanged); no test change; no change
outside the compiler folder; no reading made after a run was seen (src-r4 rests on the paper texts and the READING line
written before it). No stop before mk-tree.
