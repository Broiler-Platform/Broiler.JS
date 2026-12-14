# SJL-15.5 B-1 redo: a dated amendment to design-2, under the owner's answers 113a, 114a and 115a (2026-12-14)

## 0. What this text is [S]

- **Written 2026-12-14 (UTC)** at stage RB-5-2a3 (B1_STAGE=RB-5), **after** these were seen: RB-5-2a's runs of
  candidate o2 `b0717087` (c2-compile-1 clean; c2-dev1 devcheck CLEAN, devcmp DIFFERENT against c1a-dev1 in T112, T113,
  T114 and T117); RB-5-2a2's sweep (`s155/b1/c2/sweep-113a/sweep-113a.md`, f78abf8a); and the two paper scans of this
  stage (`s155/b1/c2/scan-114a/m1-m2-114a.md` dfcc91c8, `m3-115a.md` 51b003da).
- It **amends** `s155/rb2a/design-2.md` (sha256 047d7d8d3a241f3700f0add0e4acbdff1ce0c0b1be764d2af7bffb6771feb30b),
  which is a hashed dated text and is **not edited**. Where the two differ, this text governs commit 2 from the remade
  candidate on. A section of design-2 that this text does not name stands as written.
- It is hashed and listed in the cont list **before** the remade candidate's mk-tree. Rulings (xxxii) and (xxxiii)
  then read "design-2 as amended": a deviation from it stops before mk-tree.
- Tags: [code] traced at the cited lines; [run] a recorded run; [scan] a paper scan; [inference] not traced to the
  end, or not run; [S] a session point. Line numbers are 153e42e8's (commit 1a) unless marked o2 (`b0717087`) or o2r
  (the remade candidate's sources, `s155/b1/c2/src`).
- Abbreviations as the sweep's section 0: V-D and C-D, a direct eval's validating parse and compile; V-I and C-I, an
  indirect eval's; **RUN**, any compile started while eval code runs (the "compiling eval" flag spans the eval's run:
  JSGlobal.cs L145-149, DirectEvalSupport.cs L231, JSContext.cs L952). DW is the library's DeclarationsWalk.cs.

## 1. The owner's answers and the session's rulings, verbatim

The five lines below are copied byte for byte from `sjl-rest2/common-rules-1118-reconstructed.md` lines 1019, 1023,
1024, 1020 and 1025, in that order.

~~~~text
- Q-155-70 asked (2026-12-14T05:33:47Z). Answer 113a: "Empty list + sweep (Recommended)" - a dated amendment to design-2: ValidateIndirectEval passes an EMPTY list of visible private names (no class holds indirect eval code), so the library refuses at the parse; the four probes move in message only (admitted against the reference by the =MSG rows), four allow-file rows against commit 1a; the same amendment stage first lists on paper every other check the library leaves to the engine on a null context member against commit 2's deletions, and anything more found comes back to the owner; one compile check and one development check. Not taken: "Keep engine check for eval"; "Admit the acceptance"; "Hold for a paper sweep".
- Q-155-71 asked (2026-12-14T06:15:25Z). Answer 114a: "Empty lists under running eval (Recommended)" - 113a's form carried to compiles started while eval code runs, in FastCompiler.cs only: private names default to the empty list and caller records to the empty list when the running eval gives none; M1 restored as the library's EA0009 (message move only), M2 as the library's EA0007; M4 recorded as a residual for commit 3's design (which takes the parse goal); a paper scan of the pinned test262 tar for these shapes inside eval code before the development check, any file found predicted by row or comes back; within 113a's one compile check and one development check. Not taken: "Parse with their own goal"; "Private-name list only"; "Admit the moves".
- Q-155-72 asked (2026-12-14T06:15:25Z). Answer 115a: "Admit as predicted (Recommended)" - 113a's dated amendment adds the three lexical forms (let/const, class, catch parameter named arguments, by an eval in a sloppy function's parameter initialiser) to design-2's K13 note and predictions, accepted from commit 2 on; a paper scan of the pinned test262 eval-code files for these shapes before the development check, a file whose outcome moves predicted by row or comes back; no code change; de3-param-initialiser-var-arguments stays MATCH. Not taken: "Keep refusing them"; "Defer to commit 3".
- Session ruling (xlii) (2026-12-14T05:33:47Z): RB-5-2a's session items: S-1 (a) taken: the FF2 map's value is a compiler-side record (HasSimpleParameterList bool, ParameterNames string[]) copied once in MapFunctionFacts, so no library node stays reachable; carried in 113a's dated amendment as a session point beside it (design-2 2.3 is [S]); S-2 the comments o2 made untrue are reworded in the remake; S-3 the dead code whose only reader was deleted stays for commit 3's design (not widened at 2); S-4 stale mentions outside 2.1 go to commit 3 or a later cleanup; S-5 readings R1 and R3 are recorded in the amendment; S-6 trailers.txt (46abfaae) is listed in the next stage's first batch; S-7 later briefs list the prior running-stages state before rewriting the file; S-8 the unlogged 02:05:40Z 'cleanup --plan' (its pair checked, nothing removed, record recovered aecc0e67) is recorded as a departure of RB-5-2a ((xxxiv) pattern); the stage's two backup pushes (implementer's close ae5cbdc3, fixer's close 5d603ed5), both fast-forwards of the backup branch, are accepted. The open item (the deleted "Unexpected await" check against the shell retry at Program.cs:260) joins 113a's sweep. The CreateFunction.cs L265 foreach (reading R2) is accepted as following 2.3's typed sketch, and is recorded in the amendment. Alternative not taken for S-1: accept the retention until part J's measurement.
- Session ruling (xliii) (2026-12-14T06:15:25Z): (1) 114a's placement: FastCompiler.cs builds the RUN compile's request with the empty defaults (the draft's first placement); FastCompiler.Parse.cs stays undeclared; CompileEvalRequestFor left without a reader joins S-3 (commit 3's design). Alternative not taken: declare Parse.cs in 2.1 and change its L87. (2) One dated amendment carries 113a, 114a, 115a, (xlii) S-1/S-2/S-5 and the 'Unexpected await' line, plus the residual M4 and the further M1 reaches (the code cache keyed without the goal; the tiering recompile) as recorded readings. (3) The three scratch-root git-show copies (dw.cs 0aecfc9d, jsctx-153e42e8.cs f4bf1695, jsfn-153e42e8.cs 5ac29a3a; each = a 153e42e8 blob, sums in b1/notes/RB-5-2a2-stray-scratch-files.txt) were removed by the session at 2026-12-14T06:15:25Z; their writing is a departure of RB-5-2a and RB-5-2a2 ((xxxviii) pattern); later briefs: read-only copies go under b1/c2/read only. (4) RB-5-2a2's v13/tmp staged-sums slip (moved within the minute, no v13 file touched) is recorded as a reading. (5) The two paper scans run before mk-tree; a test262 file whose outcome would move and that the amendment cannot predict by row under 114a/115a is a stop to the owner.
~~~~

## 2. The change, amended (design-2 2.1 to 2.3)

### 2.1 Files

The declared paths are **design-2 2.1's twelve, unchanged**: ten edited and two deleted. No path is added.
`FastCompiler.Parse.cs` stays undeclared ((xliii)(1)). Against the superseded o2 (`b0717087`), three of the ten edited
files change again; the other seven (CompilerTests.cs, CreateFunction.cs, VisitCallExpression.cs, VisitIdentifier.cs,
VisitMemberExpression.cs, Module.cs, VisitBlock.cs) are byte-equal to o2's.

| File (design-2 2.1's row) | Added by this amendment |
|---|---|
| `.../Compiler/DirectEvalSupport.cs` | **113a:** `ValidateIndirectEval` passes `Array.Empty<string>()` as the visible private names, where o2 passed `null` (o2 L618-619); its doc comment says why. **S-2:** two comments reworded (o2 L159 "is validated again here"; o2 L606, `EvalOptions`' "by the early-error parse and its scans here", which also notes that it has no reader since commit 2, S-3). |
| `.../Compiler/FastCompiler.cs` | **114a with (xliii)(1):** under the eval flag the private names are `context.DirectEvalPrivateNamesInScope ?? Array.Empty<string>()` (o2 L172), and the constructor builds the request itself through `EvalRequestFor` (FastCompiler.Parse.cs L70) with the same five arguments `CompileEvalRequestFor` (Parse.cs L79-87) passes and the caller's records `context.DirectEvalCallerScopes ?? Array.Empty<string>()`. `CompileEvalRequestFor` is left without a reader (S-3: commit 3's design). A comment states the rows and the answer. **S-1(a):** the per-function facts field's value type is `FunctionParameterFacts`. **S-2:** the comments at the two maps (o2 L85-88 and L91-93), at the parse (o2 L176-177) and at the for-loop pass (o2 L190, "before validation reads the tree"). |
| `.../Compiler/Syntax/FastCompiler.ModelFacts.cs` | **S-1(a):** `FunctionParameterFacts(bool hasSimpleParameterList, string[] parameterNames)`, an `internal sealed` nested class beside `DirectEvalEntry`, with the two properties `HasSimpleParameterList` and `ParameterNames`. `MapFunctionFacts` copies the two facts once per function (`ParameterNames` element by element into a new `string[]`) and keeps the same filter (R1) and the same collision throw. `FunctionFactsOf` returns the record. `HasSimpleParameterList`, `ParameterNamesContain` and `ParameterNamesOf` read it as before; `ParameterNamesOf` still returns `IReadOnlyList<string>`, so CreateFunction.cs L265 is unchanged (R2). **S-2:** the direct-eval map's doc ("the map is all a compiler ... holds of it", o2 L27-29) names both maps. |

### 2.2 The code [sketch of what is built; the exact text is the remade candidate's diff]

```diff
 // DirectEvalSupport.cs (113a)
     public static bool ValidateIndirectEval(string text)
-        => ParseEvalCode(text, 0, false, null, false, false, rejectNewTarget: true, callerScopes: Array.Empty<string>(), inheritedContext: EvalContextEncoding.TopLevel)
+        => ParseEvalCode(text, 0, false, Array.Empty<string>(), false, false, rejectNewTarget: true, callerScopes: Array.Empty<string>(), inheritedContext: EvalContextEncoding.TopLevel)
```

```diff
 // FastCompiler.cs, the constructor (114a; (xliii)(1))
-        var directEvalPrivateNames = isDirectEvalCompilation ? context?.DirectEvalPrivateNamesInScope : null;
+        // Rows PN1 and DE3 (commit 2; the owner's answer 114a): ... [comment]
+        var directEvalPrivateNames = isDirectEvalCompilation ? context?.DirectEvalPrivateNamesInScope ?? Array.Empty<string>() : null;
 ...
-        var evalContext = isDirectEvalCompilation && context != null ? CompileEvalRequestFor(context, directEvalPrivateNames) : null;
+        var evalContext = isDirectEvalCompilation && context != null
+            ? EvalRequestFor(
+                context.DirectEvalInheritedContext,
+                inFunction: !context.DirectEvalRejectsNewTarget,
+                inMethod: context.HasDirectEvalSuper,
+                inDerivedConstructor: context.DirectEvalSuperCallInDerivedConstructor,
+                inClassFieldInitializer: false,
+                directEvalPrivateNames,
+                context.DirectEvalCallerScopes ?? Array.Empty<string>())
+            : null;
```

```diff
 // Syntax/FastCompiler.ModelFacts.cs (S-1(a))
+    internal sealed class FunctionParameterFacts(bool hasSimpleParameterList, string[] parameterNames) { ... two get-only properties ... }
-    private static Dictionary<int, Sem.FunctionFacts> MapFunctionFacts(Sem.SemanticModel model)
+    private static Dictionary<int, FunctionParameterFacts> MapFunctionFacts(Sem.SemanticModel model)
     ...   (same filter: FunctionNode or StaticBlock; same TryAdd throw)
-            if (!map.TryAdd(facts.Node.Span.Offset, facts))
+            ... a new string[] copied from facts.ParameterNames ...
+            if (!map.TryAdd(facts.Node.Span.Offset, new FunctionParameterFacts(facts.HasSimpleParameterList, parameterNames)))
-    private Sem.FunctionFacts FunctionFactsOf(AstFunctionExpression function)
+    private FunctionParameterFacts FunctionFactsOf(AstFunctionExpression function)
```

Nothing else changes in behaviour. The `EvalRequestFor` arguments are `CompileEvalRequestFor`'s own (Parse.cs L80-87),
so outside the two `??` the request is the one o2 built [code].

## 3. What 113a and 114a change, and what they leave

### 3.1 113a: indirect eval's own text (V-I)

- At o2, V-I passed a null list, which the library reads as "the engine keeps EA0009" (DW L281), and the engine's check
  (SyntaxValidation) is deleted: the four bundle probes T112, T113, T114 and T117 were accepted at c2-dev1 [run].
- With the empty list, the library reports EA0009 at V-I, before any compile (JSGlobal.cs L132). The four probes stay
  refused; only the message moves (section 4, step d).
- **Step e (this stage's check, [scan]):** of the 4360 files of the three subsets, 295 hold an indirect-eval call
  (`(0, eval)(`, `(1, eval)(`, `eval.call(`, `globalThis.eval(` and the like, comments stripped), and **none** has a
  first-argument string literal holding a `#`. The 20 subset files whose eval texts hold a `#name` are all direct
  evals (`private-*-visible-to-direct-eval*.js`, `privatename-not-valid-eval-earlyerr-1..8.js`): V-D and C-D take the
  call's non-null list, unchanged by 113a and 114a. So 113a moves no step-e row. (python3 -I heredocs over the m1-m2
  scan's extraction; the subset list is the union of the m3 scan's `out/subset-e-*-files.txt`; commands in the stage
  log.)

### 3.2 Eval code's own compile is unchanged in outcome (C-D, C-I)

- **C-D** (DirectEvalSupport.Execute L231 push, L245 compile):
  - Private names: Execute's `privateNamesInScope`, the compiled call's `DirectEvalEntry.PrivateNames`, which is never
    null (ModelFacts.cs o2 L189-210: `Array.Empty` where no class holds the call) [code]. The `??` never applies.
  - Caller's records: the call's `DirectEvalEntry.CallerScopes`, null only where the call lies in sloppy eval code
    whose own request gave none (ModelFacts.cs o2 L12-17; DW L545-558) [code]. At o2 the only requests that give none
    are RUN compiles' (C-I gives `Array.Empty`, JSContext.cs L2790; every Script, Module and function chain stops
    non-null, DW L495-548) [code; scan m1-m2 reading 1]. So C-D's records change only for a direct eval written in
    code that was itself compiled as a RUN compile, and there as M2's restoration (3.3), the intended change. The old
    `Execute` overloads that pass none are not reached (sweep item 17).
- **C-I** (JSGlobal.cs L145-149; JSContext.cs L2785-2791):
  - Caller's records: `Array.Empty<string>()` (JSContext.cs L2790), never null [code]. The `??` never applies.
  - **Private names: null at o2.** JSGlobal.cs L145 calls `context.PushDirectEvalCompilation()`, whose
    `privateNamesInScope` defaults to null (JSContext.cs L942-945), and `DirectEvalPrivateNamesInScope` (L1046) reads
    the top of that stack [code]. **This corrects the brief's premise ("its lists are non-null already") for this one
    list.** Under the amendment C-I's request takes the empty list where o2's took none. Its outcome does not move
    [code]:
    - The library reads the list in two places only: DW L281 (null means no EA0009 row) and DW L1482 (the root
      `PrivateScope`; null means none). An empty root scope holds no name and no environment, so
      `CollectPrivateNames` (L2652) and `CheckPrivateReference` (L2719) read past it to the same result. The compiler
      reads it once more, in `VisiblePrivateNamesOf` (ModelFacts.cs o2 L204-208), where null and empty both append
      nothing to a nested call's list.
    - So the one difference is EA0009 at C-I. C-I compiles the very text V-I has parsed with the same goal and the
      same empty list (113a): JSGlobal.cs L127 rewrites `text` once, L132 validates it, L149 compiles the same `text`
      (sweep item 2). A text that reaches C-I has no undeclared private reference, so EA0009 reports nothing there.
- So of all compiles under the eval flag, only RUN compiles take a request that moves (3.3).

### 3.3 114a: compiles started while eval code runs (RUN): M1 and M2 restored

- **M1** (an undeclared private name in a RUN compile under an **indirect** eval's run, e.g.
  `(0,eval)("new Function('return this.#x')")`, the GeneratorFunction, AsyncFunction and AsyncGeneratorFunction forms,
  `(0,eval)("$262.evalScript('this.#x')")`, a CommonJS `require` reached there): refused at 1a by SyntaxValidation
  ("Private name is not declared in an enclosing class", SyntaxValidation.cs L1203-1208), accepted at o2 (sweep item
  3), refused at o2r by the library's EA0009 ("Private field '#x' must be declared in an enclosing class",
  SyntaxMessages.cs L118). A **message move** against 1a [inference until a run reaches it]. Under a **direct** eval's
  run the list is the running call's, non-null at 1a, o2 and o2r: no move (sweep item 8).
- **M2** (a block-level `let` against a nested direct eval's `var` at the top level of a RUN program, e.g.
  `eval("$262.evalScript('{ let x; eval(\"var x\"); }')")`): refused at 1a ("Invalid declaration in direct eval
  code"), accepted at o2 (sweep item 4), refused at o2r by the inner call's EA0007, since the RUN program's request now
  has records and its calls' chains are non-null (DW L552-556) [inference: not run]. A message move against 1a.
  - **Reading (scan m1-m2, 3.2):** the inner call's chain includes the RUN program's own top-level lexicals, so a
    top-level `let x; eval("var x")` (no block) in an evalScript RUN program is refused by EA0007 at the inner call's
    validating parse, where 1a and o2 refused it by the run-time EA0006 check (JSContext.cs L1131-1155) [inference].
    Both refusals fall at the inner eval's run; the message may move.
  - Other effects of empty records on a RUN compile [code; scan m1-m2 3.2]: DW L1372 checks the program's own vars
    against no record, so nothing is reported; `CallerNames` (DW L570-585) gives empty sets in place of null, which
    its readers treat as they treat null.
- **Where a gated input reaches M1 or M2** (114a: "message moves vs 1a only where a gated input reaches them"):
  - **Steps a to d: none.** c2-dev1 is run evidence that no snippet, bundle probe or B-1 probe reaches M1 to M4: its
    devcmp against c1a-dev1 differed in T112-T117 only, and an input of these shapes would have moved refused to
    accepted there (RB-5-2a2 report 3.3 item 2) [run]. The engine vectors that mention eval hold no Function
    constructor, evalScript, `import()`, `require` or private name in eval text (the hits are `prov:` lines) [scan,
    line level]. Step c's three test projects hold one RUN compile at line level, under a **direct** eval
    (ForLoopPreparationTests.cs L441, `eval("... new Function('... return 3')()")`): the running call's list is
    non-null and a function body's chain stops at the function (DW L527-538), so nothing it reads moves [code;
    inference for the run]. Step a's P and K parse or compile each corpus row as a Script or Module, outside any
    eval's run [inference]. Step b also reads the Modules and Portable test projects (run-step-v13.sh L241) [inference
    on which of their tests run]; the one Modules test with `(0, eval)("import('./dep.js')")` (ModuleSemanticsTests.cs L175) imports a module already
    loaded by the static import before it, and `dep.js` (`export const x = 1;`) holds none of M1, M2 or M4's shapes
    [code; inference that it is not recompiled].
  - **Step e: none** (scan m1-m2 2.2, section 7 below).
- **M4 (residual, for commit 3's design).** A module body compiled as a RUN compile is parsed with the Eval goal,
  sloppy unless `DirectEvalCodeIsStrict`, and the deleted call's `inheritStrictMode: isModuleCompilation || ...` and
  ValidateModuleDeclaredNames (SyntaxValidation.cs L45-46, L122-160) refused `with`, legacy octal, `delete x` and
  duplicate top-level declarations there (sweep item 6). 114a leaves it: commit 3's design takes the parse goal. Its
  reach in the pinned tar is `test/language/expressions/dynamic-import/usage-from-eval.js` alone, whose fixture holds
  none of the affected constructs [scan m1-m2 2.3]; no gated input reaches it.
- **Further reaches of M1, recorded ((xliii)(2))** [inference]:
  - **The code cache** (JSCode.cs L49-58) keys a compile by options, location and text, not by goal. A RUN compile
    through a host's `context.Eval` (for example `$262.evalScript`, Program.cs L406-411, which compiles with the
    context's cache) can later be served to the same text outside any eval. The private-name part is closed by 114a
    (EA0009 against the empty list refuses what EE0167 refuses); the goal mix itself (an Eval-goal tree served as a
    Script's) stays a residual with M4 for commit 3's design. The Function constructors compile with `codeCache: null`
    (JSFunction.cs L1377) and do not reach the cache. No step-e file reaches a goal-mixed entry (scan m1-m2 3.4).
  - **The tiering recompile** (JSFunction.cs L420, L437-441) is a RUN compile when it fires during an eval's run.
    Under an indirect eval's run 114a gives it the empty list, so an undeclared private name is refused as at 1a (1a's
    `ValidateProgram` read a null list as empty, SyntaxValidation.cs L664-665). A function's chain stops at the
    function, so empty records change nothing there [inference: thresholds and `TieringRecompileContract` not traced].

## 4. 115a: K13's note and section 4

- **Design-2 2.2's K13 note gains:** commit 2 deletes `IsRestrictedDeclaration` and its helpers (DirectEvalSupport.cs
  L755-767, L777-791, L843-855), which refused **any** binding named `arguments` made by an eval in a sloppy function's
  parameter initialiser. The library's EA0007 covers var-declared names only (DW L1367-1386), so `var arguments` and a
  top-level `function arguments(){}` stay refused (EA0007), and **three lexical forms move from refused to accepted,
  from commit 2 on**, as the specification allows (EvalDeclarationInstantiation reads varNames; sweep item 5):
  - `function f(a = eval("let arguments")) {} f()`, and the same with `const arguments`;
  - the same with `class arguments {}`;
  - the same with `try {} catch (arguments) {}`.
  These are **accepted from commit 2 on** (115a). The deleted check's pattern, function-declaration and export forms
  of `arguments` are var-declared or module-only and stay refused [inference for the pattern forms: EA0007 reads every
  var-declared BoundName].
- **No code change.** `de3-param-initialiser-var-arguments` stays MATCH ("SyntaxError", EA0007) at every commit, as
  at c2-dev1 (`s155/b1/dev/c2-dev1/probes-b1.txt` L9) [run].
- **Reach** (scan m3-115a): no test262 file in the pinned tar has an eval in a parameter initialiser whose text
  declares a lexical or catch-parameter `arguments`, so the three forms reach **no step-e row**. The `var arguments`
  forms reach 192 e-eval-neg files (384 rows; the generated `test/language/eval-code/direct/*` files, 15 x 6 x 2 + 6 x
  2): predicted unchanged (original passed in 192; terser passed in 162 and skipped in 30) [scan; inference until step e
  runs]. design-2 4's "262" counts a different set (eval-code files whose eval text declares any `var`); no conflict.
- No development input reaches the three forms (c2-dev1; RB-5-2a2 report 3.3 items 1 and 2): c2-dev2 is predicted
  unchanged for M3.

## 5. Design-2 section 4 and 4.1, amended

### 5.1 Predictions (design-2 4), per step

| Step | As amended |
|---|---|
| a | **Unchanged** from design-2 4 (K: `J000072` and `J001979` sloppy, refused to accepted; nothing else). 113a, 114a and 115a change only Eval-goal requests [inference: step a compiles no eval code's run]. |
| b | **Unchanged** from design-2 4. |
| c | **Unchanged** from design-2 4 (the two revised tests pass; no other test moves; the timing test under 90a). The one step-c RUN compile (3.3) moves nothing. |
| d | **Bundle probes:** equal to commit 1a **except** T112-EE0167-top, T113-EE0167-nested, T114-EE0167-called and T117-EE0167-top, which move **in message only** (5.2), as 113a reads. Against the reference these are message moves, admitted by `admit-v13.tsv`'s four `=MSG` rows (`d\|probe\|<id>  glob:THROWS*  =MSG`, probe-msgs.tsv:29-31 and 34). **Vectors, new B-1 probes, snippets:** as design-2 4 (the three vectors move; `de3-param-initialiser-var-arguments` MATCH; every other B-1 probe MATCH or, for 105a's two, EQUAL to the reference). |
| e-eval-neg | **Unchanged:** equal to the reference, 694 = 660/34. The scans: no RUN compile (114a), no indirect-eval private name (113a, 3.1), no lexical `arguments` form (115a); the 192 `var arguments` files unchanged. |
| e-annexb-neg | **Unchanged:** 2102 = 1999/99/4. |
| e-class-neg | **Unchanged:** 5924 = 5144/747/33. |

No step-e row is predicted to move, so the amendment adds **no step-e row** to the allow file.

### 5.2 The four probes' predicted answers [inference until c2-dev2 runs]

Derived from the library's message table (SyntaxMessages.cs L118, `class.private-name.undeclared` => "Private field
'{0}' must be declared in an enclosing class", with the name and its `#` as the argument, DW L2711-2713 and the
bundle's V036-PN1 answer at c1a-dev1, `THROWS SyntaxError: Private field '#y' must be declared in an enclosing
class`) and the bundle's answer form (`docs/evidence/sjl-15-001/probes/prelude.js` L47-53: `tt` prints `THROWS (template) ` when the probe is refused
before its first statement sets `__reached`, as a refusal at V-I is):

| Probe | Commit 1a (= `$REF/d`) | Predicted at commit 2 |
|---|---|---|
| T112-EE0167-top | `THROWS (template) SyntaxError: Private name is not declared in an enclosing class` | `THROWS (template) SyntaxError: Private field '#y' must be declared in an enclosing class` |
| T113-EE0167-nested | the same | the same as T112 |
| T114-EE0167-called | the same | the same as T112 |
| T117-EE0167-top | the same | `THROWS (template) SyntaxError: Private field '#x' must be declared in an enclosing class` |

### 5.3 Commit 2's allow file (design-2 4.1), amended: nine rows

Form as design-2 4.1 and spec-v13.md 2.2 (five tab-separated fields; the answers as `rows.tsv` writes them). The
previous answers below are **copied from** `s155/b1/c1a/d/rows.tsv` (lines 198, 199, 200 and 203) and
`s155/b1/c1a/a/rows.tsv` (lines 141 and 3933), `s155/b1/c1a/d/rows.tsv` (lines 38389, 38407, 38451). The new answers
are predictions [inference]; RB-5-2b writes each row from them and **leaves out any row whose previous answer is not
the one given here** (design-2 4.1), and a move at another answer stops (Q-155-7).

Design-2 4.1's five rows (unchanged; the new answers' exact form read from the rows of commit 1a and the reference:
`accepted|-|-` for an accepted K row, `match (divergence no longer holds)|<the expected value>` for a classified
divergence that no longer holds, the expected values from `$REF/d/engine-vectors.tsv` L38059, L38077, L38121):

```text
a	a|K|J000072|sloppy	refused|Broiler.JavaScript.Runtime.JSException:SyntaxError|Duplicate parameter name not allowed in this context	accepted|-|-	design-2 4.1 (section 4 step a; 50a; 59a)
a	a|K|J001979|sloppy	refused|Broiler.JavaScript.Runtime.JSException:SyntaxError|Duplicate parameter name not allowed in this context	accepted|-|-	design-2 4.1 (section 4 step a; 50a; 59a)
d	d|vec|syntax/functions-and-classes/ee0097/0001	classified-divergence|error: SyntaxError	match (divergence no longer holds)|value: f64:0x4000000000000000	design-2 4.1 (section 4 step d; 53a)
d	d|vec|syntax/functions-and-classes/ee0111/0001	classified-divergence|error: SyntaxError	match (divergence no longer holds)|value: str:"function"	design-2 4.1 (section 4 step d; 53a)
d	d|vec|syntax/functions-and-classes/ee0147/0001	classified-divergence|error: SyntaxError	match (divergence no longer holds)|value: str:"function"	design-2 4.1 (section 4 step d; 53a)
```

This amendment's four rows (113a):

```text
d	d|probe|T112-EE0167-top	THROWS (template) SyntaxError: Private name is not declared in an enclosing class	THROWS (template) SyntaxError: Private field '#y' must be declared in an enclosing class	design-2 amendment 2026-12-14 5.2 (113a)
d	d|probe|T113-EE0167-nested	THROWS (template) SyntaxError: Private name is not declared in an enclosing class	THROWS (template) SyntaxError: Private field '#y' must be declared in an enclosing class	design-2 amendment 2026-12-14 5.2 (113a)
d	d|probe|T114-EE0167-called	THROWS (template) SyntaxError: Private name is not declared in an enclosing class	THROWS (template) SyntaxError: Private field '#y' must be declared in an enclosing class	design-2 amendment 2026-12-14 5.2 (113a)
d	d|probe|T117-EE0167-top	THROWS (template) SyntaxError: Private name is not declared in an enclosing class	THROWS (template) SyntaxError: Private field '#x' must be declared in an enclosing class	design-2 amendment 2026-12-14 5.2 (113a)
```

The four new answers are taken from c2-dev2's `probes-bundle/answers.tsv` once it has run; if they differ from the
predictions above, the stage stops (section 8). Step b: design-2 4.1's open note stands (v13's key form). Steps c and
e: no row.

## 6. The session points of ruling (xlii) carried here

- **S-1 (a), taken:** the FF2 map's value is the compiler-side record `FunctionParameterFacts` (bool
  `HasSimpleParameterList`, `string[] ParameterNames`), copied once in `MapFunctionFacts`, so no library node stays
  reachable from the compiler (reading (i); the part J note's "the same way"). This replaces design-2 2.3's typing of
  the map as `FunctionFacts` [S]. The answers are byte-equal by construction (the same two values, read once)
  [inference until c2-dev2: snippets s12-function-kinds.js, s12-offset-key.js and the ff2-*, dup-*, blockargs-* probes
  read them].
- **S-2:** the comments o2 made untrue in declared files are reworded (2.1's table). Comment-only.
- **S-3:** dead code whose only reader was deleted stays for commit 3's design: FastCompiler.cs's
  `var parserOptions = ParserOptions(options);` with `ParserOptions`, DirectEvalSupport.cs's `EvalOptions`, and now
  FastCompiler.Parse.cs's `CompileEvalRequestFor` ((xliii)(1)). An unread private member gives no compiler warning
  (`EvalOptions` was unread at o2 and c2-compile-1 read 0 warnings) [run].
- **S-4:** stale mentions of SyntaxValidation outside 2.1 (ForLoopPreparation.cs:17, AstVariableDeclaration.cs:20,
  AstMapVisitor.cs:24, BridgeTokens.cs:29, PortableCompiler.cs:18, Issue695Tests.cs:33) go to commit 3 or a later
  cleanup.
- **S-5, readings recorded:**
  - **R1:** the per-function facts map holds `FunctionNode` and `StaticBlock` facts only: the two nodes the bridge
    builds an `AstFunctionExpression` of, at the node's offset. The program is left out (its offset would collide with
    a function written first in the source) and so are field initialisers (no `AstFunctionExpression`).
  - **R2:** CreateFunction.cs L265's `foreach` puts the strings of `ParameterNamesOf(f)` into the same
    `List<StringSpan>` the rest of `CreateFunction` reads (`StringSpan` equality and hash are by value); accepted as
    following 2.3's typed sketch, and unchanged by S-1 (the member still returns `IReadOnlyList<string>`).
  - **R3:** `CollectScalarParameterNames` is no longer `static`: it calls the instance `HasSimpleParameterList`.

## 7. The two paper scans (114a, 115a) and step e

| Scan | Files | Result | Step-e rows predicted to move |
|---|---|---|---|
| m1-m2-114a (`s155/b1/c2/scan-114a/m1-m2-114a.md` dfcc91c8) | 53,469 `test/**/*.js` and 42 harness files of the pinned tar (sha256 f58ce791...); the three subsets 4360 files (347 + 1051 + 2962), 1070 mentioning eval | No subset file reaches a RUN compile. Candidates checked by hand: `annexB/.../script-decl-lex-no-collision.js` (evalScript after the eval returns; Script goal), 8 `non-definable-*` files (`Function` in a comment), 2 `import.js` (a static import refused at the eval's parse), 64 annexB `global-*-eval-global-*` files (`fnGlobalObject` compiles at harness load), `indirect/realm.js` (createRealm outside the eval). Whole tar: M1 0 files, M2 0 files; M4 reached by `usage-from-eval.js` only, unaffected; 8 out-of-subset files reach RUN compiles, all under direct evals, none moving against 1a | none |
| m3-115a (`s155/b1/c2/scan-114a/m3-115a.md` 51b003da) | 53,469 `test/**/*.js`; 2776 `src/` files; 251 eval calls in parameter lists across 240 files | No file declares a lexical or catch-parameter `arguments` by a parameter-initialiser eval. `var arguments` forms: 192 e-eval-neg files (384 rows), unchanged; 1 file outside step e. e-annexb-neg and e-class-neg hold no eval in a parameter list | none |
| this text's check (3.1) | the 4360 subset files | 295 with an indirect-eval call, 0 with a `#` in its first argument literal; the 20 with a `#name` in eval text are direct evals | none |

Neither scan found a file whose outcome would move and that this amendment cannot predict by row: ruling (xliii)(5)'s
stop does not arise. Row keys in `$REF` are `e|<test path>|<variant>` (`original`, `terser`); no such key is needed.

## 8. The "Unexpected await" check ((xlii)'s open item)

SyntaxValidation's "Unexpected await" check (SyntaxValidation.cs L29-32) was **not reached even at 153e42e8**: it threw
only for `program.IsAsync && !options.AllowTopLevelAwait`, and the parse's switch is the same `AllowTopLevelAwait`
(false for eval), so `IsAsync` is never set where it would throw (sweep item 19; RB-5-2a2 report 4). The shell retry
(Program.cs L256-266) is reached only by the library's own messages, which commit 2 does not change. No prediction and
no row.

## 9. c2-dev2, and how its devcmp against c1a-dev1 is read (113a's "one development check")

- c2-dev2 is launched as c2-dev1 was (B1_LABEL=c2-dev2, snippets-d-82, b1probes-86, B1_STAGE=RB-5), with its
  prediction written before the launch.
- **devcheck** (c1a-dev1's command with `--commit-id 2`): `Result: CLEAN`, its body equal to c2-dev1's but the head
  lines: 13 DECISIVE and 47 EXPECT EQUAL, the same 11 DIAG answers, B-1 probes 84 MATCH 0 DIFF and 2 EQUAL (105a),
  exception lines 0, build warnings 0.
- **devcmp `--this c2-dev2 --earlier c1a-dev1`:** `DEVCMP DIFFERENT`, read as **as predicted** only if exactly two
  files differ, `probes-bundle/answers.tsv` and `probes-bundle/transcript.txt`, the other 87 EQUAL (substitutions 1
  and 2), and within those two files exactly the lines of T112, T113, T114 and T117 differ (answers.tsv L113-115 and
  L118; transcript.txt L224, L226, L228 and L234 at c1a-dev1), each new answer being 5.2's prediction. **Anything else
  stops** (spec-v13.md 5.2): another file or line, another answer for one of the four, or a devcheck that is not CLEAN.
- As information only (not a check): c2-dev2 against c2-dev1 differs in the same four lines, accepted to refused.
- If c2-dev2 is not as predicted, the stage stops, finds the cause and drafts from Q-155-73; one development check
  would remain (DEVSTOP_Q Q-155-39 after the third).

## 10. The commit message (design-2 2.6), amended

`s155/b1/c2/message-2.txt` changes in three places; the subject, the third paragraph (now the fourth) and the trailers
are as before:

- paragraph 1's last parenthesis reads "(rows EE1, LB1, PN1, DE3; no outcome moves against commit 1 but those named
  below)", since 115a's forms are an outcome move named below;
- paragraph 2 reads "now read the semantic model's FunctionFacts, copied once per compile into a map from each
  function's offset" (S-1(a));
- a new paragraph 3:

```text
Indirect eval code, and every compile that eval code starts as it runs, take the empty
list of visible private names, and of the caller's records, where the running eval gives
none, so the library refuses there what the deleted checks refused: an undeclared private
name, and a var that a caller's record binds, each with the library's own message (the
owner's answers 113a and 114a). An eval in a sloppy function's parameter initialiser may
now declare arguments by let, const, class or a catch parameter, as the specification
allows (115a).
```

## 11. Risks the review should test (design-2 7, added)

5. 114a's `??` must change no request but a RUN compile's and C-I's private-name list (3.2); the `EvalRequestFor`
   call must pass `CompileEvalRequestFor`'s arguments unchanged.
6. S-1(a)'s copy must keep every answer of the three members (risk 1 and 2 of design-2 2.3 still apply).
7. The four probes' messages (5.2) are an inference until c2-dev2.
