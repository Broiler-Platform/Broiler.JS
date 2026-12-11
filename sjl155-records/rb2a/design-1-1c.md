# SJL-15.5 B-1 redo, stage RB-2a: the design of commits 1, 1a, 1b and 1c (a new text, written 2026-12-11)

## 0. What this text is [S]

- **Written on 2026-12-11** (stage RB-2a of the B-1 redo, paper only), under the owner's answers 87a to 90a, **after
  the lost B-1 runs were seen** (B-1r to B-1c2s, and the container loss of 2026-12-10/11). It is a **new dated text**.
  It **re-derives** the design of A-3's commits 1 (`9b31b903`), 1a (`a7c25740`), 1b (`503df57a`) and 1c (`38c38f8f`)
  from the surviving records. **It is not the lost design of any of them and must never be presented as one**: no
  hunk, brief or design text of those commits survives (`sjl-rest2/loss-inventory.md` 2.1, 2.2).
- **Inputs.** The two RB-2a readings, `rb2a/facts-1-2.md` (every surviving fact, each quote checked against its source)
  and `rb2a/code-map-1-2.md` (the code at Broiler.JS `18345e2b`, whose `Broiler.JS/` and `Broiler.ECMAScript/` trees
  equal `783e5759`'s); the merged records of Broiler.JS `18345e2b` and Broiler.VM `731c0afc`; the records file
  `sjl-rest2/common-rules-1118-reconstructed.md` with its section "Records after the loss"; the re-plan draft (sections
  1-3, 7, 8) and the loss inventory. Population scans of this stage: `rb2a/work/scripts/escan.js`, `escan2.js`,
  `cscan.js` (node v22's bundled acorn, over the pinned test262 tar `f58ce791` extracted under `rb2a/work/t262/` and the
  parse corpus at `18345e2b`), and the edition oracle `oracle1.js` (node v22); outputs under `rb2a/work/escan-out/` and
  `rb2a/work/corpus/`.
- **Tags.** `[MERGED ...]`, `[RECORDS ...]`: byte-exact quotes cut mechanically by `rb2a/work/scripts/fillq.py`.
  `[code]`: read from Broiler.JS `18345e2b` by `git show`. `[scan]`: this stage's population scan. `[oracle]`: node v22.
  `[inference]`: this design's reading, deciding nothing. `[LOST]`: existed, no surviving text. `[S]`: a session point
  under the standing direction, with the alternative not taken. `[VERBATIM transcript Ln]`: a byte-exact excerpt of the
  partial transcript extract as `facts-1-2.md` quotes it (section 0 there); every such figure here is **a lost run's
  result (or a verifier's recomputation of one), seen before this text was written**, never a run of this redo. `[open]`: not
  settled on paper; left to the run or the review named. **Owner-reserved points are drafted as questions** (section 9),
  numbered in the one set of `s155/questions-48/QUESTIONS.md` (Q-155-48 to Q-155-56): this text's are **Q-155-49** (the
  recorded defects), **Q-155-50** (commit 1's step c) and **Q-155-53** (the paths outside the compiler folder);
  nothing here is asked, admitted or decided.
- **Status.** A draft for the RB-2 review (three lenses, a fixer, a verifier) under 87a, **revised by the RB-2a fixer
  on 2026-12-11** after the three lenses' findings (pre-fix copy `rb2a/work/pre-fix/design-1-1c.md`), and **again by
  the RB-1/RB-2a reconciliation fixer on 2026-12-11** (pre-fix copy `rb2a/work/pre-fix2/design-1-1c.md`): section 3.1a
  writes out, for each path outside the compiler folder with no record basis, the route inside the folder and its cost,
  for the owner's choice. The question numbers are the final ones of the questions writer's one set
  (`s155/questions-48/QUESTIONS.md`, 2026-12-11; RB-2a verifier's problem 1; pre-edit copy
  `rb2a/work/pre-q/design-1-1c.md`): this package's former Q-155-51 is Q-155-49, its Q-155-50 keeps its number, and
  RB-1's former Q-155-48 and Q-155-49 are Q-155-55 and Q-155-48. **Updated by stage RB-1b on 2026-12-11** to the
  owner's answers 91a to 99a (pre-edit copy `rb2a/work/pre-rb1b/design-1-1c.md`; quoted in section 1): each question
  above took its first option (92a, 93a, 96a; 97a and 98a for the branch and the allow files; 94a, 95a and 99a for
  step d), so the plan of section 2's first row, the route "as drafted" of sections 3.1 and 3.1a, commit 1's step-c
  admission (section 7, written as `rb2a/dated-2026-12-11-commit1-stepc/`), the allow-file rows (section 8.4) and
  the B-1 probes and snippets (section 8.1, step d; `s155/b1probes/`) are the redo's. No candidate exists. Nothing
  here was built or run.

## 1. What binds these commits

The owner's answers after the loss (the records file's original records, not reconstructed):

[RECORDS sjl-rest2/common-rules-1118-reconstructed.md L924-927] (answers 87a to 90a)

~~~~~text
87a (Q-155-44). "Re-plan as drafted (Recommended)": scripts v13 written, reviewed and self-tested first; the designs of commits 1 to 1c, 2, 3a and 3b re-derived on paper and reviewed, with step predictions from the real test populations, before any gated run; then the gated stages in order, each fresh (reference runs at A-2's base 783e5759, commits 1 to 1c, commit 2 with merge and R1, 3a, R2, 3b), with a backup push after every local commit and every stage close. Not taken: "Retake from the summaries"; "Pause SJL-15.5".
88a (Q-155-45). "Words carry, lost re-asked (Recommended)": 74a, 76a, 77a and 83a carry as their surviving words read; a lost text (78a/78b, and 80a outside step c) is not applied from a summary: where it would govern, the merged 35c ("rerun once, then ask") applies and the case comes to the owner. 79a's re-filing applies only if window 1 is taken at step d (moot under 89a). Not taken: "All carry as reconstructed"; "None carries; re-ask each".
89a (Q-155-46). "Record lost, drop from d (Recommended)": a dated text written before the redo's reference run records window 1's probe sets as lost and not taken at B-1's step d; rows admitted in them (48b's eight items, 79a's four) are recorded as not read; step d keeps the engine vectors, the bundle's probes and new B-1 probes and snippets written and hashed before any run. Not taken: "Hold for a copy"; "Re-write the sets on paper".
90a (Q-155-47). "As 81a, for the redo (Recommended)": a fail-then-pass taking of step c is read as host timing (both takings reported with times and ratio, the stage continues, the commit is made if clean, its label map taking the passing rerun), for the redo's commits 1 to 1c, 2, 3a and 3b only; both takings failing still stops to the owner; 3c and later keep the 35c/73a stop. Not taken: "Measure first, then as 81a"; "Keep the stop".
~~~~~

The owner's answers 92a to 99a (asked after the reconciled RB-1 and RB-2a packages were seen; answered at or before
2026-12-11T10:27:57Z), which settle this text's drafted questions:

[RECORDS sjl-rest2/common-rules-1118-reconstructed.md L932-933] (SHA-256 `50d2412b`; its section "Records after the loss")

~~~~~text
92a (Q-155-49). "Recorded order, defects not re-made (Recommended)": commit 1 carries V046's fix, the map and the compile-only extent, no second Eval overload; 1a carries 48d's test revision; 1b and 1c recorded as not made, with reasons; reading (i) read at commit 1's own comparison; reading (o)'s warning stop applies from commit 1. Departs from 87a's "commits 1 to 1c". Not taken: "Re-create each as recorded"; "One commit 1, then 2".
93a (Q-155-50). "Admit at 1, revise at 1a (Recommended)": a dated one-row list, hashed before the reference run, admits exactly that SyntaxError failure of PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype at commit 1's step c; 1a revises the test as 48d says; that test failing at 1a or later stops; v13 gains a reviewed step-c admission reading before RB-4. Not taken: "Revise it in commit 1"; "Stop and ask at the run".
~~~~~

[RECORDS sjl-rest2/common-rules-1118-reconstructed.md L936-941] (SHA-256 `50d2412b`; its section "Records after the loss")

~~~~~text
94a (Q-155-51). "At step d as well (Recommended)": snippets hashed before RB-4 run in the development checks and at each step d, the reference's included; each output compared like any row; a snippet a commit is designed to move stops that step and comes to the owner as Q-155-7 (the list names no snippet). Not taken: "Development checks only".
95a (Q-155-52). "New probes, merged words only (Recommended)": the session writes K14-shaped and dynamic-function probes from the merged words alone (no window-1 name or text), with node v22's answers, hashed with the other B-1 probes before RB-4; each expected not to move; v13 keeps its at-least-one dynamic-function probe rule. Not taken: "No such probes at step d"; "Write them; you read first".
96a (Q-155-53). "As drafted (Recommended)": one home in Broiler.JavaScript.Parser/SharedSyntax/, the two internal JSContext.cs members (CompileDirectEvalCodeAt, EvaluateIndirectEvalCode) and JSGlobal.cs's call, besides the recorded PR-155-5/PR-155-6 changes. Not taken: "In the folder, readings kept"; "Only recorded paths outside".
97a (Q-155-54). "Base 783e5759, merge after 2 (Recommended)": the redo's branch starts at 783e5759; main (docs only) is merged after commit 2, R1 on top; v13 first gains, reviewed and self-tested, a merge procedure and allows the 2026-12-08 frozen file to be absent before the merge. Not taken: "18345e2b, no merge".
98a (Q-155-55). "Admitted and predicted (Recommended)": a move against the previous commit is allowed only when its new answer is admitted against the reference and the commit's reviewed design predicted it, in an allow file written before the commit's first gated step; anything else stops (Q-155-7). Not taken: "Reference only"; "Admitted against reference".
99a (Q-155-56). "Against the manifest (Recommended)": each B-1 probe is read against its hashed expected answer as MATCH or DIFF; a DIFF stops the step; a move that matches the manifest is recorded, not judged by the list (carry-forward 25). Not taken: "Every move a stop"; "Admitted when predicted".
~~~~~

The answers and readings that describe these commits (merged; the full set is quoted in `facts-1-2.md` sections 3-6):

[MERGED Broiler.JS:docs/evidence/sjl-15-001/decision-rule-revised-2026-12-04b.md@18345e2b L52] (48d)

~~~~~text
48d (2026-12-04, same time; Q-155-20, the compiler test with super in a non-method): Asked: "One Broiler.JS compiler test now fails: PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype. Its program writes `super.x` inside `run: function () {...}`, a plain function-valued property rather than a method. The spec makes that a SyntaxError, so the library now refuses it, while the test expects 9. It is not a closure-sensitive suite (part D) and the list does not name it. What should happen to the test?" Chosen: "Revise it to a method (Recommended)" — "In commit 1's follow-up, the test's property becomes the method `run() {...}`, with a dated comment quoting the old line. It still checks what it was written for: a super assignment targets the home object's prototype through the property cache. The revision is named in the dated text." Not taken: "Expect the SyntaxError"; "Delete the test".
~~~~~

[MERGED Broiler.JS:docs/evidence/sjl-15-001/decision-rule-revised-2026-12-04b.md@18345e2b L54] (readings (h) and (i), the session's)

~~~~~text
Session readings under the 2026-10-18 direction at the same time (alternatives recorded): (h) the V046 defect of commit 1 (no caller records for an indirect eval's two requests, JSGlobal.cs:144-147 -> FastCompiler.RequestFor and DirectEvalSupport.ValidateIndirectEval) is fixed in a new commit 1a after commit 1 (never amend), with 48d's test revision, gated with steps a-e (alternative: fold it into commit 2); (i) commit 1's retention of the whole parse result by every FastCompiler (fixer's addendum D) is reduced in commit 1a to the callee-offset -> encoded caller records map MapDirectEvalCalls reads from the model once (a read of the model, not a second computation), if commit 1a's comparison shows no move from it (alternative: keep the retention and measure it at part J).
~~~~~

[MERGED Broiler.JS:docs/evidence/sjl-15-001/decision-rule-revised-2026-12-05.md@18345e2b L52] (readings (n), (o) and (p), the session's)

~~~~~text
Session readings under the 2026-10-18 direction at the same time (alternatives recorded): (n) commit 1b's narrowing stands: an indirect eval's empty list of caller records is held around its own compile only, so compiles started while its code runs get none (alternative: 1a's extent, held through evaluation); (o) commit 1b's four new CS0419 warnings (ambiguous `<see cref="Eval"/>` at JSContext.cs:2290, :2785, :2786, :2789) are fixed by a new commit 1c qualifying the crefs, gated a-e, before commit 2 (alternative: fold into commit 2); from here every A-3 step also fails on any new build warning against the reference; (p) the owed `docs/public-api.md` row for the `DirectEvalSupport.Execute(..., string[] callerScopes, ...)` overload goes in A-3's records commit (alternative: in commit 1c).
~~~~~

[MERGED Broiler.JS:docs/roadmap/SharedLibraries.md@18345e2b L5047-5048] (PR-155-4 and PR-155-5)

~~~~~text
| PR-155-4 | **The compiler parses with the library's `SyntaxParser.Parse` itself**, the model requested | Through the bridge: part I forbids any compiler reference to it |
| PR-155-5 | **Out of `Broiler.JavaScript.Parser/Bridge/`, to a home the compiler may call: the request builder, the regular-expression validator, the message table (with the texts it lacks), the parse-thread hop, and the refusal with its place**; a changed text is class M, a moved place listed by row | Kept in the bridge: part I |
~~~~~

[MERGED Broiler.JS:docs/roadmap/SharedLibraries.md@18345e2b L5049] (PR-155-6: the facade's half lands at commit 1, section 3.1)

~~~~~text
| PR-155-6 | **The obsolete parser facade and `FreeNameScan`'s facade request the model by a per-request flag**; module analysis, dynamic functions and the token chains do not move | (a) The shared request turns the model on for every caller: it moves module analysis, `CheckDynamicFunction` and the token chains, none on the deletion list. (b) The facade as today, class E left empty: reads the rule's "after SJL-15.5, the library" as not applying |
~~~~~

[MERGED Broiler.JS:docs/evidence/sjl-15-001/cutover/predeclared/a0/list/predeclared.md@18345e2b L68-70] (why P moves at commit 1)

~~~~~text
- **Why this seeds part C** (inference, PR-155-6): at the base P is the bridge's parse with the model off, which is the
  library's parse that check 3b read with the member off; after, P requests the model, which check 3b read with the
  member on. A P move outside these 698 lines, or a first diagnostic outside the line's candidates, is a stop.
~~~~~

[MERGED Broiler.JS:docs/roadmap/SharedLibraries.md@18345e2b L5040] (the line that makes a changed reading the owner's (an excerpt of it is what binds))

~~~~~text
2026-12-08, quoted. A reading changed after an SJL-15.5 run or scratch comparison is seen is the owner's.
~~~~~

The rows `correspondence.tsv` field 5 gives commit 1 are DE3, FF6, LB1, PN1, MR1, EE1 and EE2 (quoted field by field in
`facts-1-2.md` 3.1); 1a, 1b and 1c carry no row of their own (`code-map-1-2.md` section 1). What the records say each
commit did: commit 1 "the compiler parses with the shared library itself, with the model on" (12-04b L107); 1a the
V046 fix, 48d's revision and reading (i)'s smaller retention; 1b reading (n)'s narrowing, with four CS0419 warnings;
1c the crefs qualified (`facts-1-2.md` sections 3-6).

**What the redo must hold to** [inference, from 87a and 88a]: the rows and the answers' words; the merged admissions
(section 7); and the readings (h), (i), (n), (o), (p) as the session's, which "the owner may overturn" and which, being
readings, change only by the owner once runs have been seen (SharedLibraries.md L5040). Where this design would place a
reading's object in another commit than the reading names, it is put to the owner (Q-155-49), not assumed; answer 92a
takes the plan of section 2's first row.

## 2. The redo's commit plan, by answer

The lost order was: commit 1 (with a defect, V046, and the whole parse result retained), 1a (V046 fixed with an extent
held through evaluation, the retention reduced, 48d's test), 1b (the extent narrowed, four new warnings), 1c (the
crefs). A-3 made each commit **before** its gated steps (commit 1 made 13:49:06Z, its steps from 13:56:29Z; 12-04b
L3-9); the redo gates each **candidate** before it is committed (reading (s)'s practice, re-plan section 7)
[inference]. So the redone commit 1, carrying no test revision, would fail 48d's test at both takings of step c, which
90a sends to the owner as a stop (a fail-then-pass taking would be read as host timing) (Q-155-50); answer 93a admits
that one failure at commit 1 by a dated one-row list (section 7).

| Owner's answers | Commits made | What each holds |
|---|---|---|
| **Answers 92a "Recorded order, defects not re-made" and 93a "Admit at 1, revise at 1a" (taken 2026-12-11; the plan this text details)** | 1, 1a | **1**: the parse with the model on, every commit-1 row, with V046's caller records, reading (i)'s map as the only retention and reading (n)'s compile-only extent from the start, and no ambiguous cref; its step c's one failure admitted by a dated text filed before the reference run. **1a**: 48d's test revision alone. **1b, 1c**: recorded as not made, each with its reason (section 6). |
| Q-155-49 "Re-create each as recorded" (not taken) | 1, 1a, 1b, 1c | as the records describe them (section 6.2); every recorded answer re-earned, the defects included |
| Q-155-49 "One commit 1, then 2" (not taken) | 1 | everything, 48d's revision included; Q-155-50 moot |
| Q-155-50 "Revise it in commit 1" (with Q-155-49's first option; not taken) | 1 | 1a then holds nothing and is recorded as not made |

## 3. Commit 1: the compiler parses with the library itself, the model on

### 3.1 Files (declared for the path guard)

| File | Change | Why |
|---|---|---|
| `Broiler.JS/Broiler.JavaScript.Parser/SharedSyntax/SyntaxRequests.cs` (new) | the request builder, moved out of `Bridge/` (`SharedSyntaxBridge.Request`, `SharedSyntaxBridge.cs:149-195` [code]), taking a goal, forced strictness, top-level await, an `InheritedContext?`, the dynamic function's kind, `RetainTokens` and **`BuildSemanticModel`** | PR-155-5 (request builder) |
| `.../Parser/SharedSyntax/SyntaxMessages.cs` (new, moved from `Bridge/BridgeMessages.cs`) | the message table, with the three texts it lacks (section 3.6) | PR-155-5 (message table "with the texts it lacks"); F-3 |
| `.../Parser/SharedSyntax/SyntaxRegularExpressions.cs` (new, moved from `Bridge/BridgeRegularExpressions.cs`) | unchanged body | PR-155-5 |
| `.../Parser/SharedSyntax/SyntaxThread.cs` (new) | the parse-thread hop (`OnParseThread`, `SharedSyntaxBridge.cs:210-213` [code]) and the refusal with its place (`Refusal`, L197-206 [code]) | PR-155-5 |
| `.../Parser/Bridge/SharedSyntaxBridge.cs`, `BridgeMessages.cs`, `BridgeRegularExpressions.cs`, `BridgeRequest.cs` (an internal sealed record, L55 [code]) | each member forwards to its moved home; `BridgeRequest` gains **one per-request flag, `BuildSemanticModel`** (default off); `SharedSyntaxBridge.Request(in StringSpan, BridgeRequest, bool)` keeps its signature (a parser test calls it, `SharedSyntaxBridgeTests.cs:438`, `:452`, `:610` [code]) and maps the `BridgeRequest` onto `SyntaxRequests`, the model on **only where the request's flag says so** | PR-155-6 ("the obsolete parser facade ... request the model by a per-request flag"); the bridge's other callers (`CheckDynamicFunction`, `ParseSharedTree`, `TokenChain`) never set the flag and do not move (PR-155-6, PR-155-10, 48c) |
| `Broiler.JS/Broiler.JavaScript.Parser/FastParser.cs` (the obsolete facade; outside the compiler folder) | `ParseProgram()` (L96 [code]) and `ParseModule(in StringSpan, FastParserOptions)` (L119 [code]), the parse-corpus tool's configuration **P** (`decision-rule.md:41`: "the parse alone, through the bridge or, after SJL-15.5, the library"), send `RequestFor(options) with { BuildSemanticModel = true }`. **`RequestFor` itself stays model-off**: `FastScanner.cs:61` and `FastTokenStream.cs:90` [code] pass it to `TokenChain`, which PR-155-6 keeps unmoved. `FirstStatementFrom` (L207 [code]), the facade's parse of a text's suffix for one statement, stays model-off [S] (see below) | PR-155-6's facade half; rows EE1 ("at P and K") and LB1 ("P refuses what only the compiler refused"), field 5; 48a (at the lost commit 1 "4 parse-corpus variants move from accepted to refused at P"); predeclared.md L68-70 ("after, P requests the model") |
| `Broiler.JS/Broiler.JavaScript.Compiler/Broiler.JavaScript.Compiler.csproj` | a direct `ProjectReference` to `Broiler.ECMAScript.Frontend` | PR-155-12 |
| `.../Compiler/Syntax/FastCompiler.Parse.cs` (new) | `ParseProgram`: builds the request through `SyntaxRequests` with `BuildSemanticModel = true`, calls `SyntaxParser.Parse` itself on the parse thread, throws the refusal at its place, builds the compiler's tree through `BridgeTreeBuilder` (until commits 4-9; section 3.8), and returns the tree with the `SemanticModel` | PR-155-4; rows EE1, LB1, PN1, MR1, EE2 |
| `.../Compiler/Syntax/FastCompiler.ModelFacts.cs` (new; the path the 3b records name, reconstruction section 11) | `MapDirectEvalCalls(SemanticModel)`: one pass, the callee-offset map of each direct-eval candidate's caller records, inherited flags and visible private names (section 3.3) | reading (i)'s map; rows DE3, FF6, PN1 |
| `.../Compiler/Syntax/EvalContextEncoding.cs` (new) | the encoding of `CallerScope` lists and of the four inherited flags as `Execute` constants, and their decoding into an `InheritedContext` | rows DE3, FF6 |
| `.../Compiler/FastCompiler.cs` | the constructor parses through `ParseProgram`, keeps only `MapDirectEvalCalls`' map, and drops the model; `BridgeRequestFor` is replaced by one eval-request builder shared with `DirectEvalSupport` (F-4) | rows EE1, DE3, FF6, PN1; reading (i) |
| `.../Compiler/DirectEvalSupport.cs` | a new `Execute` overload with `string[] callerScopes` and `int inheritedContext` before `tailCall`; the existing overloads forward with `null` and `0` ("not described"); `Validate` builds its request through the shared builder with the model on; `ValidateIndirectEval` passes an empty caller list and the top-level context | rows DE3, FF6, PN1, EE1; reading (p)'s overload; V046 |
| `.../Compiler/Expressions/FastCompiler.VisitCallExpression.cs` | the reflected `DirectEvalMethod` takes the new parameter list; the direct-eval branch reads the call's entry of the map by the callee's offset and emits `callerScopes`, `inheritedContext` and the model's visible private names | rows DE3, FF6, PN1 |
| `Broiler.JS/Broiler.JavaScript.Engine/JSContext.cs` | `CompileDirectEvalCodeAt(depth, strict)` also holds the encoded caller records and inherited flags **around the compile only**; a new internal `EvaluateIndirectEvalCode(code, location, @this)` shares `Eval`'s body through a private core and holds the indirect eval's empty caller list around its compile only; **no second `Eval` overload**, so no `<see cref="Eval"/>` becomes ambiguous | V046; reading (n)'s object; reading (o)'s object avoided |
| `Broiler.JS/Broiler.JavaScript.Globals/JSGlobal.cs` | the indirect eval calls `EvaluateIndirectEvalCode` in place of `context.Eval` (L147 [code]) | V046 (reading (h): "JSGlobal.cs:144-147") |

Not touched (F-9, F-10 of the code map): `FastCompiler.CreateClass.cs` (46a's literals stay at L104 and L107, one file,
50c), `SharedSyntaxBridge.CheckDynamicFunction` (48c), `ParseSharedTree` and module analysis (PR-155-10), `TokenChain`
(PR-155-6), `FreeNameScan` and its facade (see below), the portable compiler, `SyntaxValidation`, `FastCompiler.EarlyErrors`, the `Visit*` checks and
`DirectEvalSupport`'s checks (commit 2's), every lowering read of the compiler's own scope analysis (commit 3's).

**The home of PR-155-5's pieces, as drafted**, is `Broiler.JavaScript.Parser/SharedSyntax/` (namespace
`Broiler.JavaScript.Parser.SharedSyntax`, internal, reached by the compiler through the parser project's existing
`InternalsVisibleTo`, `Broiler.JavaScript.Parser.csproj` L34 [code]), with the bridge forwarding to it, so that one
message table serves the compiler and the bridge's remaining callers. Part I forbids a compiler reference "to the bridge
(Broiler.JavaScript.Parser/Bridge/) or to a type the bridge builds" (`decision-rule.md` part I), which this home is not.
The other routes: (a) the compiler folder (`code-map-1-2.md` D-1), which needs a second copy of the pieces for the
bridge's other callers, since the parser cannot reference the compiler (written out with its cost in section 3.1a);
(b) leaving the pieces in `Bridge/`, PR-155-5's own not-taken option (not offered). This home has no record basis (no
surviving record says where the lost commit 1 put the pieces; `code-map-1-2.md` section 4), so it was not chosen here:
section 3.1a set it beside the compiler-folder route for the owner's choice, and **the owner's answer 96a ("As
drafted") takes it**, with the two engine members and `JSGlobal.cs`'s call.

**PR-155-6's facade half at commit 1** (correcting this design's first draft, which kept the facade model-off and so
left P nothing to move): the facade's two whole-text parses, `ParseProgram` and `ParseModule`, set the bridge request's
new per-request flag, so P parses with the model on from commit 1, as 48a records of the lost commit 1 and as EE1's and
LB1's field 5 give commit 1 ("at P and K"; "P refuses what only the compiler refused"). The facade has no product
caller at `18345e2b`: its whole-text parses are called by the parse-corpus tool, the test projects and the benchmarks
only [code: `git grep` for `FastParser.ParseModule`, `new FastParser(` and `.ParseProgram()` outside the tests]. [S] **`FirstStatementFrom`**
(the facade's parse of a text's suffix for its first statement, L201-215 [code]) stays model-off: the model's
whole-program errors read over a suffix (an export of a name declared before it, a jump or private name whose target
lies outside it) would refuse correct programs; *not taken:* the flag on there too. [S] **`FreeNameScan`'s facade**
requests the model at commit 10, where FC1's field 5 puts it ("10 (FreeNameScan an obsolete facade over the model,
PR-155-8)"); *not taken:* its flag at commit 1, which would move a public surface no commit-1 row names.

**Paths outside the compiler folder, with their record basis.** The re-plan (section 7) makes a fix outside the
compiler folder the owner's; each path commit 1 changes outside `Broiler.JavaScript.Compiler/` is listed with what the
surviving records say of it; for the ones with no record, section 3.1a writes out the route inside the compiler folder
that each has (or that none fully has) and its cost, so that the owner can be offered a choice:

| Path | Change | Record basis |
|---|---|---|
| `Parser/Bridge/BridgeRequest.cs`, `Parser/FastParser.cs` | the per-request model flag; P's two parses set it | **record**: PR-155-6; 48a (P moved at the lost commit 1); EE1/LB1 field 5 |
| `Parser/Bridge/SharedSyntaxBridge.cs`, `BridgeMessages.cs`, `BridgeRegularExpressions.cs` | the pieces move out of `Bridge/`, the bridge forwarding | **record**: PR-155-5 ("Out of `Broiler.JavaScript.Parser/Bridge/`") |
| `Parser/SharedSyntax/*` (new) | the pieces' home | **answer 96a** ("one home in Broiler.JavaScript.Parser/SharedSyntax/"); before it none (`code-map-1-2.md` D-1 recommended the compiler folder) |
| `Engine/JSContext.cs` | `CompileDirectEvalCodeAt` carries the records and flags; the new internal `EvaluateIndirectEvalCode` | **answer 96a** ("the two internal JSContext.cs members (CompileDirectEvalCodeAt, EvaluateIndirectEvalCode)"); before it, inference only: reading (o)'s four crefs at `JSContext.cs:2290`, `:2785`, `:2786`, `:2789` show the lost 1b changed this file; no record shows commit 1 did, and these two members are new engine surface |
| `Globals/JSGlobal.cs` | the indirect eval calls `EvaluateIndirectEvalCode` | **answer 96a** ("JSGlobal.cs's call"); before it none: reading (h) names `JSGlobal.cs:144-147` as V046's path, not as a changed file |

### 3.1a Routes inside the compiler folder, path by path (for the owner's choice)

**Answered 2026-12-11 by 96a, "As drafted" (Q-155-53's first option)**: commit 1 takes the route marked "as drafted"
below for every path; the other routes are recorded as not taken ("In the folder, readings kept"; "Only recorded
paths outside"), and sections 3.1, 3.3 and 10 stand as written for that route. The rest of this section is kept as
the reconciliation fixer wrote it (RB-1b, 2026-12-11).

**Written by the RB-1/RB-2a reconciliation fixer on 2026-12-11** (RB-2a verifier's problem 4). The re-plan (section 7)
makes a fix outside the compiler folder the owner's. For each path above with no record basis, this section says
whether a route inside `Broiler.JS/Broiler.JavaScript.Compiler/` exists (`code-map-1-2.md` D-1 for the first), what it
costs, and what it leaves outside the folder all the same, so that the owner can be offered a choice per path. **None
is chosen here**; section 3.1's table and sketches are written for the route marked "as drafted", and each other route
would change them as its row says. Project facts behind the rows [code, read-only git at `18345e2b`]: the compiler
references the engine and the engine references the parser (`Broiler.JavaScript.Compiler.csproj` L12,
`Broiler.JavaScript.Engine.csproj` L12), so the parser cannot reference the compiler; the globals reference the
compiler (`Broiler.JavaScript.Globals.csproj` L15); the engine's internals are visible to the compiler
(`Broiler.JavaScript.Engine/AssemblyInfo.cs` L10).

**1. `Parser/SharedSyntax/*` (the home of PR-155-5's pieces).**

| Route | Outside the compiler folder | Cost |
|---|---|---|
| **As drafted**: `Broiler.JavaScript.Parser/SharedSyntax/`, the bridge forwarding | 4 new files under `Parser/SharedSyntax/` (no record basis); the 4 `Bridge/` files forward (record: PR-155-5); `BridgeRequest.cs`, `FastParser.cs` (record: PR-155-6) | one message table, request builder, validator, thread hop and refusal for the compiler and the bridge's remaining callers; the three added texts (section 3.6) reach P and K alike |
| **In the folder** (D-1): `Compiler/Syntax/`, the pieces copied there; `Bridge/` keeps its own | `BridgeRequest.cs`, `FastParser.cs` only (record: PR-155-6); nothing under `Parser/SharedSyntax/` | the parser cannot call the compiler, so `CheckDynamicFunction`, `ParseSharedTree`, `TokenChain` and the facade's P parses keep the bridge's copies: **two copies** of each piece, to be kept equal until a later commit removes the bridge's (no record names that commit) [inference]. Whether a copy left in `Bridge/` meets PR-155-5's "Out of `Broiler.JavaScript.Parser/Bridge/`" or sits near its not-taken "Kept in the bridge" is a reading of the record [inference]. **The three added texts** (EA0007/EA0008, EE0171, EE0021): either (i) added to the compiler's copy only, so the bridge, and with it P, still renders "Unexpected token {0}" for them while K renders the new texts (P's EE0171 refusals at commit 1 would carry the fallback text; whether part C or class M reads P's text for those rows is not checked here [open]); or (ii) added to both copies, one more file outside the folder (`Bridge/BridgeMessages.cs`, on PR-155-5's "with the texts it lacks" read as covering the bridge's copy, a reading). Section 3.1's table loses the four `SharedSyntax/` rows and the forwarding in the three `Bridge/` rows, and gains four `Compiler/Syntax/` files. |

**2. `Engine/JSContext.cs` (the engine seam).** Two changes, with different answers:

| Change | Route in the folder | Cost |
|---|---|---|
| `CompileDirectEvalCodeAt` carries a direct eval's encoded caller records and flags around its compile | **Exists** [inference]: a compiler-held holder (for example a thread-static field of `DirectEvalSupport`) that `Execute` sets around its own `CoreScript.Compile`, inside the `CompileDirectEvalCodeAt` scope it already holds (`DirectEvalSupport.cs:227` [code]), and that `FastCompiler`'s constructor reads where it reads `IsCompilingDirectEval` and `DirectEvalCodeDepth` today (`FastCompiler.cs:185-186` [code]) | a second store of direct-eval state beside the engine's (`JSContext.cs:942-1009` [code]), which must agree with it on nesting and must be read on the compile's own thread, before the parse-thread hop [inference]; no engine surface added; `CompileDirectEvalCodeAt` keeps its signature |
| The new internal `EvaluateIndirectEvalCode`, holding an indirect eval's empty caller list around its compile only (reading (n)'s object) | **No route keeps both reading (n)'s extent and the engine unchanged without also changing `JSGlobal.cs`**; three partial routes, below | as below |

The three partial routes for the indirect eval's extent (each leaves `JSContext.cs` unchanged):
- **(e1) A compiler-folder copy of `Eval`'s body.** A compiler method (for example on `DirectEvalSupport`) does what
  `JSContext.Eval` does (`JSContext.cs:2706-2732` [code]: realm entry `JSEngine.EnterContext`, the microtask execution
  scope, `CoreScript.Compile` with the context's code cache, the debugger branch with `ScriptParsed` and `ReportError`),
  with the empty list held around the compile only. The members it needs are internal to the engine and visible to the
  compiler (`JSEngine.cs:52`, `JSContext.cs:2222`, `:2491`; `Debugger` and `CodeCache` are public) [code]. *Cost:* a copy
  of `Eval`'s body outside the engine, to be kept equal to it (risk 4 of section 10 then reads "the copy" for "the
  shared core"); **`JSGlobal.cs` still changes** (it calls the compiler's method in place of `context.Eval`, L147).
- **(e2) The extent through evaluation, read from state the engine already holds.** `JSGlobal.Eval` already pushes
  `PushDirectEvalCompilation()` and an empty `PushDirectEvalScope` around `context.Eval`, compile and run (L144-147
  [code]); the compiler could read "a direct-eval compilation with no direct-eval holder of its own set" as an indirect
  eval's compile and pass the empty list. *Cost:* the extent is 1a's (held through evaluation), which reading (n)
  narrowed, so this route changes a recorded reading after runs were seen (the owner's, SharedLibraries.md L5040);
  and the same state holds while any eval code runs (`DirectEvalSupport.cs:214` holds its push through evaluation too),
  so a compile that eval code starts as it runs with no holder of its own (a `Function` constructor's body) would also
  read the empty list [inference; not traced]. Neither `JSContext.cs` nor `JSGlobal.cs` changes.
- **(e3) A one-shot set by `ValidateIndirectEval`** (compiler folder; `JSGlobal.cs:132` calls it just before
  `context.Eval`), consumed by the next compile. *Cost:* when `context.Eval` takes the code from its code cache, no
  compile consumes the one-shot, which then leaks into the first compile the code starts as it runs (decision 5(b) of
  the response); an exception between the two calls leaves it set likewise [inference]. Neither file outside the
  folder changes.

**3. `Globals/JSGlobal.cs` (the indirect eval's call).** No in-folder route keeps reading (n)'s compile-only extent
with this file unchanged: routes (e2) and (e3) above leave it unchanged at the costs they state (a changed reading, or
a leak on a code-cache hit); route (e1) and the route as drafted both change L147. The validating request needs no
change here: `ValidateIndirectEval` is in the compiler folder and passes the empty list itself (section 3.3).

**What the owner is offered: Q-155-53** (`s155/questions-48/QUESTIONS.md`; the recommendation there is the questions
writer's, none is made in this text). The question's three options are the route as drafted; the in-folder routes
that keep every reading ((1) with (ii), the holder of (2a), and (e1)); and the in-folder routes with only recorded
paths outside ((1) with (i), the holder, and (e2)); (e3) is not offered (a known leak). The routes it draws on: per path, the route as drafted or the in-folder route with its cost: (1)
the pieces' home in `Parser/SharedSyntax/` or in `Compiler/Syntax/` (with (i) or (ii) for the texts); (2a) the
direct-eval records carried by `CompileDirectEvalCodeAt` or by a compiler-held holder; (2b/3) the indirect eval's
extent by the engine seam as drafted, by (e1) (engine unchanged, `JSGlobal.cs` changed), by (e2) (neither changed;
reading (n) given up, so 1a's extent, the owner's), or by (e3) (neither changed; the code-cache leak accepted). Under
Q-155-49's "Re-create each as recorded", the lost 1b's change to `JSContext.cs` (reading (o)'s crefs) is the recorded
route for the indirect eval's extent and the second `Eval` overload comes with it; the choice above then concerns the
direct-eval records alone. Whichever routes are chosen, section 3.1's table, section 3.3's sketches and section 10's
risks are re-cut to them before the review closes.

### 3.2 The parse (rows EE1, LB1, PN1, MR1, EE2)

Both compiler parse sites move onto `ParseProgram` with the model on: the compile (`FastCompiler.cs:198` [code]) and
eval code's validating parse (`DirectEvalSupport.cs:715` [code]); and the facade's P parses request the model through
the bridge's new flag (section 3.1). With `BuildSemanticModel = true` the library reports
the model's early errors among `ParseResult.Diagnostics` in decision D11's order, and the tree, side tables and other
diagnostics are as with the model off (`F/ParseRequest.cs` L223-236 [code]). The refusal stays the first diagnostic,
thrown as `FastParseException` at the token where its span begins (EE2: "the library's first refusal by place, D11").
No model member is read for these rows at commit 1: the supplier is the parse's diagnostics (`code-map-1-2.md` 2.3).

```diff
 // FastCompiler.cs, the constructor [sketch]
-        var jScript = Broiler.JavaScript.Parser.Bridge.SharedSyntaxBridge.Parse(code, BridgeRequestFor(options, context, isDirectEvalCompilation, directEvalPrivateNames));
+        // Row EE1 (commit 1): the compiler parses with the library itself, the model requested (PR-155-4); the model's
+        // early errors refuse at the parse, and the compiler keeps of the model only the direct-eval map (reading (i)).
+        var (jScript, model) = ParseProgram(code, CompileRequestFor(options, context, isDirectEvalCompilation));
+        directEvalCalls = MapDirectEvalCalls(model);
```

The request is built once for both eval requests (F-4): `EvalRequest.For(...)` in `FastCompiler.Parse.cs` takes forced
strictness, the four flags, the visible private names and the caller records, from `DirectEvalSupport.Validate`'s
arguments or from the `JSContext` the compile runs under, so that **`InClassFieldInitializer` now reaches the compile's
request too** (it does not today, `FastCompiler.cs:124-125` [code]). The validating parse runs first, so no outcome
moves from this [inference; `code-map-1-2.md` 3.2].

`ForLoopPreparation.Prepare` and `SyntaxValidation.ValidateProgram` stay where they are (commit 2 deletes the latter).
The compiler's own checks are therefore unreachable for every input the model refuses, and still run for the inputs it
accepts: the deleted checks' moves are commit 2's.

### 3.3 Eval code's inherited context and caller records (rows DE3, FF6, PN1; V046)

**From the caller's model, at the caller's compile** (`MapDirectEvalCalls`, one pass over `SemanticModel.DirectEvalCalls`):

| Request member | From the model | Row |
|---|---|---|
| `CallerScopes` | `CallerScopesOf(call)`, encoded (`EvalContextEncoding`); for a call in sloppy eval code it is null only where that eval code's own request gave none (`F/SemanticModel.cs` L700-712 [code]) | DE3 |
| `InFunction`, `InMethod`, `InDerivedConstructor`, `InClassFieldInitializer` | the innermost non-arrow function holding the call, found by one offset-ordered sweep over `SemanticModel.Functions` (a field initialiser has no scope, F-6). **"Holding" is containment in the function's own code, not in its node's span**: a method's `FunctionNode` span begins at its element, key included (`Parser.Functions.cs` L900-934, `ParseMethod` L127 [code]), and a field initialiser's `FunctionFacts.Node` is the `FieldDefinition`, whose span covers key and value (`DeclarationTables.cs` L384-388; `SyntaxTree.Functions.cs:197` [code]); so the sweep uses, for a function, the span from its first parameter (or its body where it has none) to its end, and for a field initialiser the span of `FieldDefinition.Value` alone. An eval in a computed key is thereby in the surrounding context, as ClassDefinitionEvaluation evaluates the key (correcting the first draft, which used the node's span). Then its `FactsOf(node).Kind`: `InFunction` for any non-arrow function; `InMethod` for `Method`, `Getter`, `Setter`, `ClassConstructor`, `DerivedConstructor`, `FieldInitializer`, `StaticBlock`; `InDerivedConstructor` for `DerivedConstructor`; `InClassFieldInitializer` for `FieldInitializer`; none found in eval code: the eval code's own request's flags; none at a Script's or Module's top level: all false (PerformEval steps 7, 11.e-11.h, through `GetThisEnvironment`) | FF6 |
| `VisiblePrivateNames` | from `ScopeOf(call)` outward by `ParentOf`, each `ClassBody` scope's `PrivateEnvironmentOf(node).Names`, **skipping a class's own environment where the call lies inside that `ClassNode.Heritage`'s span** (the `ClassBody` scope holds the heritage, `DeclarationTables.cs` L106-112, but "A class's heritage is resolved in the environment around the class", `SemanticModel.cs` L445 [code], as ClassDefinitionEvaluation evaluates ClassHeritage with outerPrivateEnvironment); in eval code the request's own names appended; **an empty list where no class holds the call** | PN1 |

The map is keyed by the offset of the call's `eval` IdentifierReference: `AstIdentifier.Start.Span.Offset` on the
compiler's side; on the library's, **the `Span.Offset` of the `Identifier` reached by unwrapping every
`ParenthesizedExpression` around the candidate's callee** (a candidate's callee is such an Identifier "through any number
of ParenthesizedExpressions", `SemanticModel.cs` L1379-1381 [code]; the bridge drops the parentheses and keeps the inner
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
hide a key fault as a silent legacy request.

**Through the emitted call to both eval requests.** The direct-eval branch of `VisitCallExpression`
(L91-205 [code]) emits two more constants into a new overload, and `Execute` hands them to `Validate` and holds them on
the context around the compile alone:

```diff
 // DirectEvalSupport.cs [sketch; reading (p) names "the DirectEvalSupport.Execute(..., string[] callerScopes, ...) overload"]
+    // Rows DE3 and FF6 (commit 1): the caller's records (CallerScopesOf, encoded) and the context the caller's model gives
+    // the eval request. inheritedContext's bit 4 (16) says "described" and bits 0-3 are InFunction, InMethod,
+    // InDerivedConstructor, InClassFieldInitializer, so a top-level call is 16, not 0; 0 (bit 4 clear) says "not
+    // described": the request then takes the flags below, as code compiled against the older overloads passes them.
+    // callerScopes null is "no caller's records"; an empty array is the empty list (an indirect eval's).
+    public static JSValue Execute(..., string[] catchParameterNames, int directEvalDepth, bool inDerivedConstructor, string[] callerScopes, int inheritedContext, bool tailCall = false)
 ...
-            program = Validate(text, directEvalDepth, inheritStrictMode, ..., rejectNewTarget: rejectNewTarget);
+            program = Validate(text, directEvalDepth, inheritStrictMode, ..., rejectNewTarget: rejectNewTarget, callerScopes: callerScopes, inheritedContext: inheritedContext);
 ...
-            using (context.CompileDirectEvalCodeAt(directEvalDepth, inheritStrictMode))
+            using (context.CompileDirectEvalCodeAt(directEvalDepth, inheritStrictMode, callerScopes, inheritedContext))
                 compiled = CoreScript.Compile(text, location, null, new TransientCodeCache(), compilationOptions: context.CompilationOptions);
```

`tailCall` stays last (`ILCodeGenerator.VisitCall.cs:57-66` re-emits the call by name with one more `true`;
`DirectEvalSupport.cs:101-102` [code]). The flags already passed (`allowSuperProperty`, `allowSuperCall`,
`inFieldInitializer`, `rejectNewTarget`, `inDerivedConstructor`) keep their run-time uses (the super value, the shared
`this` binding, `new.target`); only the **request** reads the model's flags [S]. *Not taken:* computing the existing
flags from the model, which would move run-time plumbing (the super value, the `this` binding) with the parse decision
in one step. The private names already reach both requests through `privateNamesInScope`; commit 1 changes only their
source (the model's list in place of `CaptureDirectEvalPrivateNames`, which answers null for no names,
`VisitCallExpression.cs:754-755` [code]; F-5).

**`TryGetNestedDirectEvalText`** (L530-559 [code]) re-validates a constant nested `eval("...")` with the outer call's
data: the inner call's records are the outer eval program's lexical names, none (its program is one expression
statement), followed by the outer's records, so passing the same encoded list is the model's answer [inference;
`code-map-1-2.md` O-DE3-a]. The design passes it so and says so in a comment.

**The indirect eval (V046; readings (h) and (n)).** An indirect eval's code is global code: no declarative record lies
between its LexicalEnvironment and its VariableEnvironment, so its caller list is **empty, not null**; with null, its
model answers null for every direct eval inside it, which is the V046 defect (`F/SemanticModel.cs` L700-712 [code];
12-04b L237-240). Both of its requests take the empty list: `ValidateIndirectEval` passes it to `Validate`, and
`JSGlobal.Eval` calls the new `EvaluateIndirectEvalCode`, which holds the empty list **around the compile only**, so
that "compiles started while its code runs get none" (reading (n)):

```diff
 // JSGlobal.cs, Eval [sketch]
             using var suspension = context.SuspendDirectEvalOverlays();
             using var compilationScope = context.PushDirectEvalCompilation();
             using var evalScope = context.PushDirectEvalScope(Array.Empty<JSVariable>());
-            return context.Eval(text, location, context);
+            // Row DE3, V046 (commit 1): indirect eval code is global code, whose caller's records are an empty list, not
+            // none; the list is held around its compile alone, so a compile its code starts as it runs reads none.
+            return context.EvaluateIndirectEvalCode(text, location, context);
```

The edition answers the V046 probe's program with a SyntaxError thrown after `__reached` is set, and V047's likewise
[oracle: `oracle1.js` rows V046-indirect, V046-reached, V047].

### 3.4 Retention (reading (i))

`FastCompiler` keeps the `directEvalCalls` map alone (offset to an entry of three small arrays and an int); the
`ParseResult` and the `SemanticModel` are dropped when the constructor returns. Deferred bodies keep the compiler alive
(`FastCompiler.DeferredBody.cs` L11-45 [code]; F-7), so the map is what lives with them. Under Q-155-49's first option
this is commit 1's form from the start (answer 92a), and reading (i)'s condition ("if commit 1a's comparison shows no move from it")
is then read at **commit 1's own comparison against the reference**: no move outside section 8.1's predictions that the
map (in place of the whole retained result) explains. If one shows, the stage stops (Q-155-7) and reading (i)'s
alternative ("keep the retention and measure it at part J") is the owner's. Q-155-49's first option put exactly this
reading of the condition to the owner, since it changes a recorded reading after runs were seen (SharedLibraries.md
L5040), and answer 92a takes it ("reading (i) read at commit 1's own comparison").

### 3.5 Rows by row (what commit 1 changes, and what replaces the compiler's computation)

| Row | Commit 1 | What stays the compiler's until a later commit |
|---|---|---|
| DE3 | the eval requests carry `CallerScopes`; the model refuses EA0007 at the parse of eval code (EA0008 only with Annex B off, and the request keeps Annex B on: no EA0008) | `ContainsDirectEvalVarConflict` and its name sets (deleted at 2); the run-time conflicts in `JSContext.cs:1097-1123` (engine, not the row's) |
| FF6 | the eval request's flags from the caller's model | the lowering's function-kind state (3) |
| LB1 | the model's jump rows at the parse | `ControlFlowValidator` (2); `TargetOf` (3) |
| PN1 | the model's private-name rows at the parse; eval requests pass the model's visible names, an empty list where no class holds the call | `StrictModeValidator`'s check, `Validate`'s use (2); `Resolve(PrivateIdentifier)` (3) |
| MR1 | EE0170, EE0171 at the parse | the module checks (2); `ModuleRecord` (7); `ModuleSourceAnalysis` keeps its own parse (PR-155-10) |
| EE1 | every semantics row at the parse, at P and K | the four deletion groups (2) |
| EE2 | the library's first refusal by place | - |

### 3.6 The message table's missing texts (F-3) [S]

`BridgeMessages` has no text for `eval.var.lexical-collision` (EA0007, EA0008), `module.export.undeclared` (EE0171) or
`template.too-many-strings` (EE0021), so each would render "Unexpected token {0}" (`BridgeMessages.cs:149-153` [code];
`code-map-1-2.md` F-3). Commit 1 adds, in the moved table:

| Id | Text | Why that text |
|---|---|---|
| `eval.var.lexical-collision` | `Identifier '{0}' has already been declared` | the engine's own run-time text for the same conflict (`JSContext.cs:1097-1123` [code]) and the edition's [oracle] |
| `module.export.undeclared` | `Export '{0}' is not defined in module` | the compiler's text for the same refusal today (`Statements/FastCompiler.Module.cs:147` [code]), so the K message of a Module it refuses does not move |
| `template.too-many-strings` | `Too many strings in a template literal` | no source reaches it (`SemanticRows.cs` EE0021) |

Whether the diagnostic's first argument is the name is checked at review against the library's source; where it is
not, the text without `{0}` is used. Each moved message is class M, listed with both texts. *Not taken:* the fallback
text, which moves V047's and K's messages to "Unexpected token ...".

### 3.7 Build hygiene

The new code uses ordinal and invariant APIs only (the banned-API analyzer runs on these projects,
`Broiler.JS/Directory.Build.props` L39-40 [code]); no new warning against the reference is the stop of reading (o),
which under answer 92a ("reading (o)'s warning stop applies from commit 1") applies from commit 1 (v13 enforces it at
every gated step of every commit: `check-step-v13.py warnings`, spec-v13.md 1.2 item 4, since RB-1b's fixer). `PublicAPI` tracking does not cover the compiler [code: no
`PublicAPI*.txt` under `Broiler.JavaScript.Compiler/`]; the new public `Execute` overload owes its `docs/public-api.md`
row (reading (p)), which goes in the redo's records commit R1 [S] (the precedent row is `docs/public-api.md:124`).

### 3.8 What commit 1 leaves for later

- The compiler still builds and reads the bridged tree (`BridgeTreeBuilder`, `BridgeTokens`): part I judges "the
  compiler reads no bridged tree" at the after commit only; commits 4-9 move the lowering.
- `CaptureDirectEvalPrivateNames` and the other `Capture*` helpers stay (commit 3 deletes the scope analysis); the
  first is no longer called. It is kept, not deleted, so that commit 1 deletes nothing commit 3 owns.

## 4. Commit 1a: answer 48d's test revision

One file, `Broiler.JS/Broiler.JavaScript.Compiler.Tests/PropertyStoreCacheTests.cs` (L316-321 [code]), as 48d's chosen
text and 12-04b item 5 describe it ("the property becomes the method `run() {...}`, with a dated comment quoting the old
line, and nothing else in the test changes"):

```diff
     [Fact]
+    // Revised <date of the candidate> (SJL-15.5 commit 1a, the owner's answer 48d). The property was
+    //     var o = { __proto__: proto, run: function () { for (var i = 0; i <= 9; i++) super.x = i; return this.got; } };
+    // a super property in a plain function's body, which the specification refuses at the parse; it is now the method
+    // `run() {...}`, so the test still checks that a super assignment targets the home object's prototype.
     public void ASuperAssignmentStillTargetsTheHomeObjectsPrototype()
         => Assert.Equal("9", Eval("""
             var proto = { set x(v) { this.got = v; } };
-            var o = { __proto__: proto, run: function () { for (var i = 0; i <= 9; i++) super.x = i; return this.got; } };
+            var o = { __proto__: proto, run() { for (var i = 0; i <= 9; i++) super.x = i; return this.got; } };
             o.run();
             """));
```

The edition: the old program throws `SyntaxError: 'super' keyword unexpected here`, the revised one answers `9`
[oracle: rows 48d-old, 48d-new]. The file's line ends are LF [code].

## 5. Commit messages (drafts)

Each body is checked before use: subject `SJL-15: `, no run figure, no `.cs:N`, no scratch label or path, no model
identifier outside the two trailers, the trailers last and exact.

### 5.1 Commit 1

```text
SJL-15: the compiler parses with the shared library itself, the semantic model on (SJL-15.5 commit 1)

The compiler now calls the shared library's SyntaxParser.Parse itself with the semantic
model requested (decision PR-155-4), at both of its parse sites: the compile, and eval
code's validating parse. The model's early errors refuse at the parse, in the library's
order, at the place of the first (rows EE1, LB1, PN1, MR1, EE2).

Eval code's request is built once for both of its parses. The caller's records
(InheritedContext.CallerScopes), the four inherited flags and the visible private names
come from the caller's model, read once per compile into a map keyed by the callee's
offset (rows DE3, FF6, PN1; reading (i)); no class around the call gives an empty list of
private names. A new DirectEvalSupport.Execute overload carries the records and flags
(reading (p)); the older overloads forward with "not described". An indirect eval's code
is global code, so both of its requests take an empty list of caller's records, held
around its compile alone (readings (h) and (n)).

The request builder, the regular-expression validator, the message table with the three
texts it lacked, the parse-thread hop and the refusal move out of the parser's Bridge
folder into SharedSyntax, which the bridge's remaining callers use too (PR-155-5). The
bridge request gains a per-request model flag, which the obsolete parser facade sets for
its whole-text parses, so they too report the model's early errors (PR-155-6). The
compiler references the Frontend directly (PR-155-12). Dynamic functions' check, module
analysis and the token chains are unmoved (PR-155-6, PR-155-10, answer 48c).

The compiler's own early-error checks stay until commit 2.
PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype
fails at this commit: its program writes super.x in a plain function's body, which the
library now refuses at the parse; commit 1a revises it as the owner's answer 48d says.

<the two attribution trailers, exact, last: inserted only into the message file written at commit time ($TRAILERS_FILE), which the message check reads>
```

### 5.2 Commit 1a

```text
SJL-15: revise a compiler test to a method, as the owner's answer 48d says (SJL-15.5 commit 1a)

PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype wrote super.x
inside a plain function-valued property, which the specification refuses at the parse and
the shared library now refuses. The property becomes the method run() {...}, with a dated
comment quoting the old line; nothing else in the test changes. It still checks that a
super assignment targets the home object's prototype through the property cache.

<the two attribution trailers, exact, last: inserted only into the message file written at commit time ($TRAILERS_FILE), which the message check reads>
```

## 6. Commits 1b and 1c

### 6.1 Under answer 92a (Q-155-49's first option): recorded as not made

- **1b** (reading (n)): its object, the indirect eval's empty list held around its compile only, is commit 1's form
  (section 3.3). Nothing is left for it. Recorded as not made, with that reason; never made empty.
- **1c** (reading (o)): its object, four ambiguous `<see cref="Eval"/>` (lost 1b's `JSContext.cs:2290, :2785, :2786,
  :2789`; today the crefs stand at L2265, L2741, L2742, L2745 with one `Eval`, L2706 [code]), arises only from a second
  `Eval` overload, which commit 1 does not add (it adds `EvaluateIndirectEvalCode`). Recorded as not made.

### 6.2 Under "Re-create each as recorded" (not taken: answer 92a)

- **Commit 1** as section 3 but: the indirect eval passes **null** caller records (V046 re-made), and every
  `FastCompiler` keeps its whole `ParseResult` (reading (i)'s object).
- **1a**: the empty list for both indirect requests, held through compile **and** evaluation (`context.Eval`
  unchanged; the push around it, as `JSGlobal.cs:145-147` holds `PushDirectEvalCompilation` today [code]); the map in
  place of the retention; 48d's test.
- **1b**: the extent narrowed to the compile (by a second `JSContext.Eval` overload, as the four ambiguous crefs
  suggest [inference: `code-map-1-2.md` section 4]; reading (o) records only the four CS0419 crefs), which makes the
  four crefs ambiguous.
- **1c**: the four crefs qualified with the overload's parameter list.

## 7. Admissions by row: what stands, and what must be filed before the reference run

| Admission | Answer(s) | Filed in | In the redo |
|---|---|---|---|
| `J000916`, `J001961` strict and sloppy: P accepted to refused by EE0162 (JSE1603); K's message moved (M) | 48a | 12-04b item 2; companion list 2026-12-04b (merged, `d7e5d019`) | **stands as filed**; predicted again at step a (section 8). No re-filing: the list is "what a move may be" for every SJL-15.5 comparison (predeclared.md L17-21) |
| window 1's seven items and one message | 48b, 50b | 12-04b item 3; companion list rows 14-21 | **recorded as not read** (89a), in the dated text of 2026-12-11 (`rb2a/dated-2026-12-11-window1-lost.md`) |
| plan row 1's "dynamic functions unmoved" is the check | 48c | 12-04b item 4 | stands |
| the test revision, named, in 1a | 48d | 12-04b item 5 | stands; carried out in 1a (section 4) |
| 44a's two literals, in one file | 44a, 46a, 50c | 12-04, 12-04b, 12-05 | stand; commit 1 does not touch the file |
| **new: commit 1's step c, exactly `PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype` failing with a SyntaxError at the parse** | 93a | **written** (RB-1b, 2026-12-11; fixed by RB-1b's fixer): `rb2a/dated-2026-12-11-commit1-stepc/dated-2026-12-11-commit1-stepc.md` (SHA-256 `b97e8787577c542fbdabee58ce09f085b64a2e268a447456cf08dfa36518759b`) and its one-row list `dated-2026-12-11-commit1-stepc.tsv` (SHA-256 `2489a7e7acdbe44d8f1e3751f140261dfd0d4cde924e3697281718896b4b673d`), logged before the redo's reference run with the text under 89a | the list in the form v13's step-c reading takes (commit `1`, step `c`, the test's key, `exact:['Passed']`, `exact:['Failed']`, the message `glob:*'super' keyword unexpected here*` (v13's `STEPC_ADMIT_MSG`: EE0075's text, since the trx message the test gives holds no "SyntaxError", read from code at `783e5759`; spec-v13.md 2.5 item 6), a source), copied byte-identical to v13's `STEPC_ADMIT_LIST`; filed by R1 |

V046's move at commit 1 (in place of 1a) needs no admission: the predeclared list gives probe `V046-EA0006` its
specification answer, class C1+T+E by row EA0007 (`list/probes.tsv`). 79a's four rows lie in window 1 (89a); 78b's
2026-12-09 row is lost and was superseded by 79a's (rules line 447).

## 8. Predictions against the reference (A-2's base `783e5759`), per step

Under answer 97a the redo's branch starts at `783e5759`, so commit 1's parent tree is the reference's and every
comparison below holds the redo's changes alone (`design-2.md` section 3.0, route (A)). Population facts used [scan]:
the parse corpus at `18345e2b` (manifest `1c534210`, 55,751 rows: 53,481 test262, 2,204
Broiler.JS, 66 Broiler.VM); the predeclared P moves (`list/part-c-p-moves.tsv`: 698 lines, 680 T / 12 J / 6 V; 333
strict, 333 sloppy, 32 module); the vectors (`list/part-e.tsv`, 34); the bundle's probes (`probes/probes.tsv`, 171: 89
with a predicted move, 39 of the rest recording a refusal message); step e's populations as the B-1c2r and B-1c2s
verifiers read them and as re-derived here: **e-eval-neg** = `test/language/eval-code` (347 files, 286 direct and 61
indirect; 694 rows), **e-annexb-neg** = `test/annexB` less 35 files (1,051 files; 2,102 rows; the 35 are the files
`escan.js` L18 excludes by `$262.agent|IsHTMLDDA|AbstractModuleSource`, a set **inferred from the recorded count**, which
it matches by count only, not identified from any record), **e-class-neg** =
`test/language/{statements,expressions}/class/elements` (1,534 + 1,428 = 2,962 files; 5,924 rows). Reference outcomes
(passed/skipped/failed), as the lost B-1c2s verifier recomputed them: "660/34, 1999/99/4 and 5144/747/33" ([VERBATIM
transcript L1698], as `facts-1-2.md` section 2 quotes it; e-eval-neg's failed count 0 is arithmetic, 694 - 660 - 34).
**Negative counts** [open, all three]: by metadata, 3, 15 (7 parse-phase, 8 other) and 706 (all parse-phase) negative
files [scan: `escan-out/summary.json`]; the verifiers' "Negative counts: 6/18/706" (transcript L1698) does not record its
unit. Read as rows at two rows per file [inference], only e-eval-neg agrees (6); e-annexb-neg (30 against 18) and
e-class-neg (1,412 against 706) do not. Read as a parse-phase negative counting once and another twice [inference],
e-eval-neg (6) and e-class-neg (706) agree and e-annexb-neg gives 23 against 18. None is reconciled on paper; RB-4's
reference run reads all three afresh. **acorn's coverage** [scan]: node v22's acorn refused 0, 12 and 708 of the three
subsets' files (720: 711 negative, 9 positive: 7 `annexB/.../assignmenttargettype/callexpression*.js` and 2
`grammar-field-accessor.js`); `rb2a/work/scripts/wide-check.py` (python3 -I) checked those 720 by pattern: none has a
duplicate simple parameter in any function, and none has `eval` outside its metadata block (so no direct eval, no eval in
an indirect eval's text, a heritage or a computed key) [scan: `rb2a/work/escan-out/wide-check.out`].

### 8.1 Commit 1 (the redo's form, section 3)

| Step | Prediction | Basis |
|---|---|---|
| a | **P** (the facade's parses now request the model, section 3.1): accepted-to-refused moves only among the 698 lines of `part-c-p-moves.tsv`, each with a first diagnostic among its line's candidate rows, except `J000916` and `J001961` (strict, sloppy), refused by **EE0162** (48a); no P move from refused to accepted. **K**: accepted-to-refused only by the semantics rows commit 1 moves to the parse (section 3.5: EE1, LB1, PN1, MR1, DE3; within `part-c-p-moves.tsv`'s candidate rows and predeclared.md 3.3, C1 or T by row); refused-at-both with a moved message (M), among them the four EE0162 variants above (`J000916`, `J001961`, strict and sloppy), whose K message moves from `'super' keyword is only valid inside a derived class constructor` to `'super' keyword unexpected here` (12-04b item 2); **no K move from refused to accepted**; **`T053160` (strict, sloppy; `(eval)("t")`) does not move** (section 3.3's key rule; a crash there is a key fault). Any other move stops (Q-155-7). | 48a; 12-04b item 2 ("no other step-a/b move outside the list is recorded"); `part-c-p-moves.tsv`'s header: check 3b's model-off/model-on digest is exactly commit 1's P change [inference]; PR-155-6; the counts at `9b31b903` are [LOST] |
| b | `parser-sha256` unchanged for every input accepted at P at both commits (no field is added to a bridged node; every map is keyed by offset outside the nodes, predeclared.md 3.4); the pass column `prepared` at both (`ForLoopPreparation` unmoved); the codes aid as step a; part C's draft classifier classes every difference E, T, C1 or M or finds it in the addenda; every closure-suite test passes | predeclared.md 3.4, section 4; no stop at commit 1's step b but 48a's (12-04b) |
| c | **exactly one failure**: `PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype` (SyntaxError at the parse, EE0075 by the session's reading); admitted by answer 93a's dated one-row list (section 7), at commit 1 only. The parser test project, whose facade tests now parse with the model on, has **no failure** [inference: the lost commit 1 moved P (48a), so its facade requested the model, and 48d records one failing test at its step c, a compiler test; no parser-test failure is recorded]. The timing test `ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount` passes [inference: 48d's test was commit 1's only step-c failure at A-3]; a fail-then-pass is host timing, both failing stops (90a). No new build warning (reading (o), from commit 1 under answer 92a). No test asserts a message commit 1 moves [scan: `git grep` of the test projects for the moved texts finds only comments and the parser tests' bridge texts, which the bridge keeps] | 48d; 12-04b item 5; 90a |
| d | **Vectors**: the 32 vectors of `part-e.tsv` for rows EE1 (31) and DE3 (`semantics/scopes/ea0007/0005`, `eval("let x; eval('var x;')")`) move classified-divergence to match; FF4's `scopes/ff4/0002` and FF5's `scopes/ff5/0004` do not move (commit 3); the D42 vectors `ee0097`, `ee0111`, `ee0147` stay `error: SyntaxError` (commit 2's); every other vector, no move. **Bundle probes**: the 83 timing probes move to `THROWS (template) SyntaxError`; **V046 moves to `THROWS SyntaxError`** (at the lost commit 1 it did not; reading (h)); V010, V015, V039, V041, V042 do not move (commit 3); the 39 message probes keep their SyntaxError at the same point, their texts may move (M; V047's to `Identifier 'x' has already been declared` with section 3.6's text). **New B-1 probes** (`s155/b1probes/probes/`: 79 probes since answer 100a [S, RB-2c], `probes-b1.js` with `expected.tsv` holding node v22's answers, each probe's purpose and design basis in `s155/b1probes/manifest.tsv`): each MATCH against its manifest from commit 1 on (answer 99a; a DIFF stops the step; a move against the reference or commit 1a that matches is recorded, not judged); among them those of V046's kind (`de3-indirect-block-let`, `de3-indirect-nested-direct`, `de3-function-indirect-inner-conflict` and `msg-ea0007-indirect-let`; not `de3-indirect-no-conflict`, which has no conflict and MATCHes at the reference too), which DIFF at the reference and MATCH from commit 1, and the two `msg-ea0007-*` probes, which read section 3.6's text with the name; and the 100a probe `de3-param-initialiser-var-arguments` (at the edition's "SyntaxError", node v22's "2" beside it in the manifest), **predicted MATCH at the reference and at every commit** [S, RB-2c review; inference: `DirectEvalSupport.cs` L736-748 at `783e5759` refuses a `var arguments` from a direct eval in a non-arrow function's parameter initialiser (`inParameterInitializer` from `CaptureDirectEvalParameterBindings`, `disallowArgumentsDeclaration`), and e-eval-neg, which holds its test262 twin `func-expr-no-pre-existing-arguments-bindings-are-present-declare-arguments.js`, has no failed row at the lost reference (660 passed, 34 skipped: spec-v13 2.7)], so a REFDIFF there would be unexpected and goes to the owner as the other reference DIFFs do; at the reference the MATCH/DIFF reading is recorded only (`REFDIFF`, `FLAG`: spec-v13.md 2.6 item 3, the session's reading of 99a at the reference, which the owner may overturn; any other probe that DIFFs there goes to the owner before RB-5 as the conditional question drafted in `SESSION-RESPONSE-rb2a-draft.md`). No probe of FF4's, FF5's or NE1's shape (V010, V015, V039, V041, V042, which commit 1 does not move) is in the set [checked by RB-1b's review and fixer]. 6 further probes are held for Q-155-57 (`s155/b1probes/held-q155-57/`, not in the set). **Snippets** (`s155/b1probes/snippets-1-2/`, 4 files, 71 rows, answer 94a): each output equal to the reference's at every step d (no commit is designed to move one); in the development checks each expected row as `expected.tsv` gives it. RB-1b's fixer dropped the row `fk-closure-in-default` (FF4's shape, V010's: Broiler.JS answers `5,5` [inference from V010's `"2,2"`, correspondence row FF4] until commit 3 corrects it, so the row would fail the development checks of commits 1 and 2 and its snippet would move at 3a's or 3b's step d); no other row has FF4's, FF5's, NE1's or V046's shape. The set is hashed for RB-4 as one set with the snippets and probes RB-2b's and RB-2c's designs add (or a record that they add none), since v13 reads one `B1_SNIPPETS` and one `B1_PROBES` at every step d. **Window 1**: not taken (89a). | `part-e.tsv`, `probes.tsv`, predeclared.md sections 5-6 (each is an allowed move: "an entry is what a move may be"); the model reports each row at the parse with the request commit 1 sends [inference]; the vector and bundle-probe answers at `9b31b903` are [LOST] |
| e-eval-neg | equal to the reference: 694 = 660/34 (and 0 failed, by arithmetic) | the lost B-1c2s verifier's recomputation: "These equal 3a and the reference (ref == c2 == c3a4 at all three steps)" (transcript L1698), a lost run's result seen before writing; for commit 1 alone [inference]; reach [scan]: 287 files with a direct eval, 55 with an indirect one; eval texts naming `arguments` 192, `super` 12, `new.target` 4, a labelled jump 4, a `var` or function declaration 262; a direct eval inside an indirect eval's literal text: **0** (V046's change reaches none); 13 files assert a SyntaxError from eval; acorn refused none of the 347 |
| e-annexb-neg | equal: 2102 = 1999/99/4 | as above; reach: 311 direct, 160 indirect; eval texts with a `var` or function declaration 469 (DE3's EA0007 reach), labelled jumps 24; dynamic functions 6 (48c: the check is unmoved; the compile's model adds no row to HTML-comment tokens); direct in indirect: 0; acorn refused 12 files (7 positive), checked by pattern, none reaches (section 8, acorn's coverage) |
| e-class-neg | equal: 5924 = 5144/747/33 | as above; reach: 106 direct, 80 indirect; eval texts naming `super` 120, `new.target` 24, `arguments` 20, a private name 20 (FF6's and PN1's reach: the model's flags and names must equal the compiler's for each, or a row moves and stops); an eval in a computed key or a class heritage: 0 files in all three subsets [scan: `wide-check.py` part 3]; sloppy duplicate parameters 0; acorn refused 708 files (2 positive), checked by pattern, none reaches |

### 8.2 Commit 1a

Steps a, b, d, e-eval-neg, e-annexb-neg and e-class-neg: **equal to commit 1's** (a test file only; the test is not in
a closure suite, 48d). Step c: the revised test passes and nothing else moves; the timing test as at commit 1 (90a). Against commit 1 the
revised test moves `['Failed']` to `['Passed']`, the reference's answer: the one row of commit 1a's allow file (section
8.4, answer 98a).

### 8.3 Under "Re-create each as recorded"

Commit 1 as 8.1 but V046 does not move (its recorded answer); 1a moves V046 to `THROWS SyntaxError`; 1b and 1c equal
to 1a at every step, 1b with four new CS0419 warnings (not a stop at 1b: reading (o) applies "from here"), 1c with none.

### 8.4 Allow files under answer 98a (each commit's predicted moves against the commit before it)

Answer 98a allows a move against the previous commit only when its new answer is admitted against the reference and
this reviewed design predicted it, in an allow file written before the commit's first gated step (v13:
`PREV_RULE=admitted-and-predicted`; form `<step label> TAB <key> TAB <previous answer> TAB <now answer> TAB <design
reference>`, the answers as `rows.tsv` writes them). The session writes each file at RB-5 from these rows, copying
the previous answer from the previous commit's `rows.tsv`; a row whose previous answer is not the one predicted here
is not written (the move then stops, Q-155-7).

| Commit | Rows | Why |
|---|---|---|
| 1 | none | its previous commit is the reference itself (`A3_PREV=ref`); its moves are read against the hashed list and answer 93a's list only |
| 1a | `c` TAB `c\|Broiler.JavaScript.Compiler.Tests\|Broiler.JavaScript.Compiler.Tests.PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype` TAB `['Failed']` TAB `['Passed']` TAB `design-1-1c.md 8.2 (48d; 93a)` | 48d's revision; the new answer is the reference's, so admitted against it |
| 1a | none at steps a, b, d and e | a test file only (section 8.2); the B-1 probes are read against their manifest (99a), not by this file |

Commit 2's rows are in `design-2.md` section 4.1.

## 9. Owner-reserved points (drafted questions; the full texts are in `s155/questions-48/QUESTIONS.md`)

**All answered 2026-12-11, each with its first option** (section 1): Q-155-48 91a, Q-155-49 92a, Q-155-50 93a,
Q-155-51 94a, Q-155-52 95a, Q-155-53 96a, Q-155-54 97a, Q-155-55 98a, Q-155-56 99a. RB-1b drafts one more,
**Q-155-57** (B-1 probes where node v22 departs from the edition, `SESSION-RESPONSE-rb2a-draft.md`, "Owner questions"),
and a conditional one (a B-1 probe that DIFFs at the reference, which commit 1's design does not move). Q-155-57 is
drafted, not asked; NEXT_Q after it is Q-155-58 (v13's `OWNER-QUESTIONS-v13.md` and spec section 9 read the same since
RB-1b's fixer). As first drafted, the questions this design raised:

One set of nine unconditional questions for RB-1 and RB-2a, numbered by the questions writer in the order they block
work (2026-12-11); those this design raises or depends on:

- **Q-155-49** (whether the redo re-makes the recorded defects, where readings (h), (i), (n), (o) land and how reading
  (i)'s condition is read; was this package's Q-155-51): recommended "Recorded order, defects not re-made".
- **Q-155-50** (commit 1's step c and 48d's "follow-up"; number unchanged): recommended "Admit at 1, revise at
  1a".
- **Q-155-53** (the routes per path outside the compiler folder, section 3.1a; was a proposal with no number, taken
  out of the former Q-155-51's text so that the owner can decline the `SharedSyntax/` home or the engine seam).
- **Q-155-52** (new B-1 probes of K14's shapes and of dynamic functions, `design-2.md` section 6.1) and **Q-155-54**
  (the branch's base and the merge, `design-2.md` sections 3.0 and 6.2).
- RB-1's **Q-155-48** (PR-155-20 in the redo), **Q-155-55** (a move against the previous commit; was RB-1's
  Q-155-48) and **Q-155-56** (how step d reads the new B-1 probes).

### 9.1 Outline of the dated text Q-155-50's first option asks for (written at RB-1b under 93a: section 7)

A new dated text in the house form of the merged dated files, with a companion list of one row: written on the day of
the answer, after the lost B-1 runs were seen and before the redo's reference run; whose decision: Q-155-50's answer,
quoted whole; what changed: at the redone commit 1's step c, exactly the test named above may fail with a SyntaxError
raised at the parse (the library's refusal of a super property in a function's body), against A-2's reference and
nothing else; commit 1a revises it as 48d says; what it does not admit: any other step-c result than 90a reads (a
fail-then-pass is host timing; both takings failing stops), any other answer of that test, any failure of it at 1a or
later; it changes no class or row of the rule. **Its list is one row in the form v13's hashed list carries**
(`<step kind> TAB <key glob> TAB <reference answer pattern> TAB <answer pattern> TAB <source>`,
`s155/v13/scripts/mk-admit-v13.py`'s docstring), step kind `c`, the key being that test as v13's step-c keys name it,
reference answer `pass`, answer `fail` with a SyntaxError at the parse; v13 admits no step-c test today ("no step c or
closure-suite test", the same docstring), so this option needs RB-1 to add the step-c reading to `mk-admit-v13.py` and
`check-step-v13.py`, reviewed and self-tested (RB-3) before RB-4.

## 10. Risks the review should test

1. **FF6's flags** (section 3.3): the model's flags must equal the compiler's on every e-class and e-eval file the scan
   lists; a difference is a row's move at step e. Hardest: a field initialiser (no scope, F-6), arrows inside it, and
   nested eval code inheriting its request's flags.
2. **Private names in eval code**: `#x` format of `PrivateEnvironmentOf(...).Names[*].Name` against
   `InheritedContext`'s requirement of `#` and a name (`F/InheritedContext.cs` [code]).
3. **The offset key**: the compiler's `eval` token offset and the unwrapped model callee's offset (section 3.3) agree
   for eval code (base offset `code.Offset`), for parenthesised callees (`T053160`; K5) and for template-built sources;
   a miss throws, so a fault shows as a crash at K.
4. **The compile-only extent**: `EvaluateIndirectEvalCode` must keep `Eval`'s microtask and debugger behaviour
   byte-for-byte (one private core shared by both).
5. **Step c's time**: one model per compile and two per eval (as two parses already are); `MapDirectEvalCalls` is one
   pass with one offset-ordered sweep, no per-call scan (F-8).
6. **Message moves** (class M): every one listed with both texts at the stage report.
7. **Context of a key or a heritage**: FF6's containment by a function's own code and PN1's heritage rule (section 3.3)
   against the specification text ([oracle, run by the fixer on 2026-12-11]: node v22 accepts `class C extends (eval("(o) => #x in o"), Object) { #x }`, which the
   specification refuses, so the edition's answer there is read from the specification, not from V8).
8. **B-1 probes at the reference** (RB-1b): under 99a a probe that DIFFs at the reference and that no design moves
   would stop commit 1's step d; the reference run's `probes-b1.txt` is read before RB-5a, and such a probe goes to the
   owner as the conditional question drafted in `SESSION-RESPONSE-rb2a-draft.md` before commit 1 runs.
