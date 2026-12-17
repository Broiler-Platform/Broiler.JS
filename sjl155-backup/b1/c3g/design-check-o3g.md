# Design check of o3g's source (commit 3g, stage RB-30)

Written 2026-12-17 at RB-30 by the source writer, before any build, mk-tree or run. It maps each requirement of
`s155/rb29/design-3g.md` (`1226563b`, frozen; accepted under ruling (xcix), SESSION-RESPONSE `e3100776` decisions taken
as recommended) as the owner's answers 156a-159a fix it (ruling (c)), to the line of `b1/c3g/src` that carries it; each
item the design or the answers do not take to the evidence that it is kept out. Line numbers are src's unless marked
"o3f" (the copies under `b1/c3g/read/o3f`, each equal to the blob of `f95342dc`).

| Input | sha256 (8) |
|---|---|
| `b1/c3g/paths.txt` (the 4 declared paths, LC_ALL=C sorted) | fbdd0e69 |
| `b1/c3g/deleted.txt` (empty) | e3b0c442 |
| `b1/c3g/src-sums-o3g.txt` (the 4 src files) | 667ad0f7 |
| `b1/c3g/src-vs-o3f.diff` (diff -u per file, 546 lines, +210/-81) | 77e18cb7 |
| `b1/c3g/work/make_src_o3g.py` (35 edits, each asserted at its count) | 8f2e7c4f |
| `b1/c3g/line-ends-o3g.txt` (BOM, CRLF lines and final LF kept per file, RESULT OK) | d25110ef |
| `b1/c3g/message-3g.txt` (design 11 unchanged, trailers by cat) | 6adedbf3 |

Abbreviations (all under `Broiler.JS/Broiler.JavaScript.Compiler/`): MF `Syntax/FastCompiler.ModelFacts.cs`, RS
`Syntax/FastCompiler.Resolutions.cs`, FC `FastCompiler.cs`, CF `Declarations/FastCompiler.CreateFunction.cs`; outside
the declared list, read only: VI `Expressions/FastCompiler.VisitIdentifier.cs`, VP `Statements/FastCompiler.VisitProgram.cs`,
FS `Scope/FastFunctionScope.cs`, FNS `Declarations/FreeNameScan.cs`, SM the Frontend's `SemanticModel.cs`.

## 1. The declared list (design 3.0)

Exactly the 4 files of design 3.0's table, all inside the compiler folder: MF, RS, FC, CF. Every one changes (edit
counts 10, 8, 2, 15). `deleted.txt` is empty; no docs hop. No fifth path is needed: every change the design names lands
in these files (sections 2-6). Unchanged, as design 3.0 "Unchanged" says: FNS (FC1's "10"), FS (`TryResolveBinding` is
called as it is), VI (its `IsScriptAnnexBAliasName` and `NameReferenceOf` calls keep their signatures: VI L223's
`IsScriptAnnexBAliasName(identifier)` binds to the `AstIdentifier` form, src MF L832), VP (its ordered `foreach` over
the unchanged `string[] programAnnexBAliasNames`, o3f L287, L290), `Declarations/FastCompiler.DeferredBody.cs`,
`Declarations/FastCompiler.CreateClass.cs`, `X/DeferredCaptureLayout.cs`, `DeferrableFunctions.cs`, the tests (83a), the
Frontend (74a), the bridge, the runtime, projects and benchmarks. None of them is in `paths.txt`, so the candidate holds
o3f's blob for each. Public surface: none changes (every new member is `internal` or `private`).

## 2. The model's answers in the compiler (design 3.0 rows 1-2, 3.1)

| Requirement | src |
|---|---|
| `FunctionParameterFacts` gains `FreeNames` (`string[]`), `FreeNameKinds` (`FreeNameKind[]`) and `FunctionNameReferenced` (bool) | MF L253-L254 (constructor parameters), L319-L327 (properties, commented); summary L244-L248 |
| a new `internal enum FreeNameKind : byte { Static, Global, Inherited }` | MF L362-L384 (summary per member) |
| `MapFunctionFacts` copies them in its one pass over `model.Functions`, for each `FunctionNode` or `StaticBlock` (the nodes the map already holds), by `FreeNamesOf(model, facts.Node, resolutions.InheritedNames)` | MF L446-L448 (the call, after the node test L428 and the separate-name read), L458-L459 (the three new constructor arguments, `environment.FunctionNameReferenced` the `EnvironmentOf` already fetched); remarks L401-L404 |
| `FreeNamesOf`: `FreeNames` in their order, Static where `Captured` holds the declaration in `FreeNames`' order, else Inherited where `InheritedNames` holds the name, else Global; the out-of-order fallback marks each remaining captured name Static by search; names only; never throws | MF L468-L505 (design 3.1's code, its comment re-wrapped to 120 columns, words and order kept); no `throw` in it; `FreeNames`/`Captured` are read only for the nodes L428 admits, which have facts |
| Unconditional copy (SESSION-RESPONSE decision 4): no switch read in the map | MF L446-L448 sit in the loop with no `DeferrableFunctions`/`Checking` test (grep of the added lines: 0) |
| Copied as values (reading (i)): strings copied into the compiler's arrays; no `Declaration`, `Scope` or node kept | MF L479-L494 (`copy[i] = names[i]` at L484; `captured[next].Name` read, never stored) |
| `ParseResolutions` gains `InheritedNames` (a `HashSet<string>`, ordinal) | RS L138-L142 (commented) |
| filled in `MapResolutions`' reference callback beside `NameReferenceList.Add`, for an Inherited answer or a Dynamic answer whose fallback is Inherited | RS L173-L178 (design 3.1's condition); summary L153-L156 |
| No goal read (design 5.4; 156a) | no `ParseGoal`, `FunctionKind.EvalCode` or new `isDirectEvalCompilation` read in the added lines (grep: the one `isDirectEvalCompilation` added line is the alias guard, design 3.5 (c), moved unchanged); FC's parse (o3f L229-L231) untouched |

## 3. The lookup rule (design 3.2)

| Requirement | src |
|---|---|
| `TryResolveFreeName(enclosing, name, kind, out binding)`: false for no scope; a Global name other than `arguments` without storage takes no lookup; otherwise `enclosing.TryResolveBinding(name, out binding)` (never `GetVariable`) | CF L908-L918 (design 3.2's code), comment L902-L907 (design 3.2's text re-wrapped) |
| `GlobalNameHasStorage(name)`: a host's argument name or a Script's Annex B alias name | CF L920-L923 (the second test the `in StringSpan` form, MF L837) |
| Mirror of 3b (finding 4): Static and Inherited walk; Global walks only for `arguments`, a host's argument name and a Script alias | as VI L184-L198 (`arguments` takes the walk, L186) and L203-L223 (`TryGetStorageByKind`, `GlobalAnswerHasStorage`) at o3f |

## 4. RecordDeferrability (design 3.3)

| Requirement | src |
|---|---|
| the call passes `facts` (L94) and `previousScope` (L98) | CF L187 |
| an instance method `RecordDeferrability(FunctionParameterFacts facts, FastFunctionScope enclosing)` | CF L770 |
| `facts.DirectEvalOrWithWithin` -> `Dynamic` with `names.Length` free names | CF L772-L777 |
| the loop over `facts.FreeNames` with `TryResolveFreeName` and the kinds; `bound`, `functionOwned`, `cellBacked` read the lowering's binding as today | CF L779-L798 (o3f's layout and its cellBacked comment kept: reading (r1)) |
| the decision with `names.Length` | CF L800-L805 |
| doc comment reworded | CF L746-L751 (the model's free names, the kind, the scope by name); L763-L767 (the lower-bound paragraph names 157a's two away shapes: reading (r7)) |

## 5. PredictCaptures and the Dynamic exclusion (design 3.4)

| Requirement | src |
|---|---|
| L594: `facts.DirectEvalOrWithWithin` selects `Undeferrable`, else `Predict(lambda, PredictCaptures(functionDeclaration, facts, previousScope, cs))` | CF L596-L601; the comment's added sentence L593-L595 |
| an instance method `PredictCaptures(AstFunctionExpression function, FunctionParameterFacts facts, FastFunctionScope enclosing, FastFunctionScope own)` | CF L829-L833 |
| the early return on `facts.DirectEvalOrWithWithin` (kept for the method's own contract) | CF L845-L846, after o3f's enclosing-null return L842-L843 (reading (r2)) |
| the loop over `facts.FreeNames` in order; `TryResolveFreeName` in place of `TryResolveBinding`; `NoteUnresolved(name)` for no binding; the cell `binding.Variable ?? binding.EvalCaptureExpression as BParameterExpression`, else `NoteNoCell(name)` | CF L848-L871 |
| the self cell: `facts.FunctionNameReferenced` in place of `scan.SelfNameReferenced`; the rest unchanged | CF L890 (L889-L897 otherwise o3f's); its comment L874, L880-L881, L883 reworded |
| doc comments reworded | CF L814-L818 (the model's free names and the kind), L824-L826 (DirectEvalOrWithWithin; a debugger no longer named: reading (r6)) |
| FreeNameScan off the compile path | `FreeNameScan` named nowhere in src CF (grep -c 0) |

## 6. R-3b-4's performance revision (design 3.5; ruling (lxxiii)(3))

| Requirement | src |
|---|---|
| (a) `NameReferences` a `Dictionary<int, NameReference>` built after the walk by `MapNameReferences`, after `CheckBlockFunctionEntries`, with the same `InvalidOperationException` message | RS L118 (the property), L184 (the call after L182-L183), L216-L231 (the method; the message string occurs once in src RS as in o3f RS: grep -c 1 each) |
| (a) the field `nameReferences` its type | RS L22 (comment L20-L21); FC L250's assignment unchanged |
| (a) `NameReferenceOf` a `TryGetValue(offset)` with the ordinal name check written `identifier.Name.Equals(candidate.Name)` | RS L239-L252; doc L233-L238 |
| (b) the skip of `TryResolveEvalShadow` without a SloppyDirectEval entry | a statement only: VI L37-L45 at o3f already gates it (3a); VI is not in `paths.txt`; no code |
| (c) `string[] programAnnexBAliasNames` stays; a separate `HashSet<StringSpan> programAnnexBAliasNameSet` beside it | MF L820 (unchanged), L822-L825 |
| (c) the set built once beside L249 from the same `resolutions.ScriptAnnexBAliasNames` | FC L251 (the array, unchanged), L252-L256 (reading (r4)) |
| (c) read only by `IsScriptAnnexBAliasName(in StringSpan name)` with the `isDirectEvalCompilation` guard first and unchanged; the `AstIdentifier` form calls it | MF L837-L843 (comment L834-L836); MF L832 (reading (r3)); `programAnnexBAliasNameSet` read nowhere else (grep) |
| (c) VP's ordered reader untouched | VP not in `paths.txt` |

## 7. Comments, message and the answers

- Comments: `comment-rule-o3g.md`: the added comment lines cite RS1, FC1, 131a, 132a and 157a only; no residual
  label, step label, `b1/` path or `<file>.cs:<line>`; each new comment line at most 120 columns.
- Message: `message-3g.txt` is design 11's text unchanged (cmp-equal to design L785-L810), the instrument-count paragraph
  as 157a takes it, then the trailers by cat.
- **156a** ("After 3x, recorded (Recommended)"): 3g reads no goal (section 2); 114a-M4, SI-4 and the R-3d-4 group
  (the eight eval-code tests, 3a-50, R-3e-6's eval-flag site, the eval-argument scan's arrow tests) are not taken: VP
  L160, L311, `Statements/FastCompiler.VisitBlock.cs`, `Statements/FastCompiler.VisitSwitchStatement.cs`,
  `Statements/FastCompiler.VisitVariableDeclaration.cs` and VI are not in `paths.txt`; FC's L772 (o3f) and
  `EvalArgumentsWriteScan` (o3f L1047-L1200) and RS L654 (o3f) are outside every hunk (`rescan-o3g.md` 1).
- **157a** ("List them, no stop (Recommended)"): the instrument counts change as design 3.6 lists them (I1-I8, I11,
  I12, A1, O1), named in the message; the two away ones (I11 (b), A1) named in RecordDeferrability's doc (CF L763-L767,
  citing 157a) and left for commit 10; the field-5 reading (the kind decides which names hold a binding, the binding
  stays `TryResolveBinding`) is CF L902-L918.
- **158a** ("Grant one test run (Recommended)"): no code; the run is the candidate stage's (c3g-diag-1), after a build.
- **159a** ("Named later home (Recommended)"): R-3a-4 (i)/(ii), R-3b-14, CI-14's limit, R-3e-9 and the arrow
  `var arguments` family are not taken: their sites (VI, `Statements/FastCompiler.VisitBlock.cs` L108-L137, RS
  L561-L719 at o3f) are outside the declared list or outside every hunk.

## 8. Not taken, kept out

| Item (design or answer) | Evidence |
|---|---|
| R-3b-4 as its own commit (3.0) | one source, one message |
| a declaration-to-cell map (2; decision 2) | no `CreateVariable`, `VariableScope` or `GetVariable` call in the added lines (grep: `GetVariable` only in the comment that says it is not used) |
| copying only under a switch (3.1) | no switch read in MF (section 2) |
| throwing on a captured name outside `FreeNames`' order (3.1) | the fallback loop MF L496-L502, no throw |
| the eval flag or `FunctionKind.EvalCode` for the kinds (3.1) | `InheritedNames` from the answers (RS L173-L178) |
| a fifth file iterating the set in VP; the first draft's retyped array (3.5 (c)) | VP not in `paths.txt`; MF L820 unchanged |
| hoisting the `TryResolveEvalShadow` test into its callers (3.5 (b)) | VI, `Expressions/FastCompiler.VisitAssignmentExpression.cs`, `Expressions/FastCompiler.VisitCallExpression.cs` not in `paths.txt` |
| a `TryResolveFreeName` fallback to the for-loop temporary (3.6 A1) | CF L908-L918 has none |
| keeping FreeNameScan's verdict for named shapes (Q-155-125 option 2; 157a took option 1) | FreeNameScan named nowhere in src CF |
| new C# fixtures (7.1; Q-155-125 option 3) | no test file in `paths.txt` |
| the arrow `var arguments` fix at 3g (Q-155-128 option 2; 159a took option 1) | `Statements/FastCompiler.VisitBlock.cs` not in `paths.txt` |
| 114a-M4 or the R-3d-4 group at 3g (Q-155-124 options 2-3; 156a took option 1) | section 7 |
| rewording DeferredBody.cs L40-L43 (R-3g-5); R-3e-5 (3) in CreateClass; SI-4 (2)/(3) and the VA L248 width nit; c6 J.1-J.5 | none of those files in `paths.txt` |
| no snippet, no B-1 probe, no admit row, no allow row (7, 8, 10) | nothing written under `b1/inputs`, `b1probes` or `v13` |

## 9. Observations for the pre-build review (none a design change)

- **O-1 (size).** +210/-81 against design 3.0's estimate of about +97/-55: the reworded and new comments, the enum's
  member summaries and the kept o3f layout (reading (r1)) are the excess; the code lines are near the estimate. An
  estimate, not a requirement (RB-21 O-3's and RB-25 O-1's reading).
- **O-2 (the set's hash).** `StringSpan.GetHashCode` is `Source.UnsafeGetHashCode(Offset, Length)`, which treats a
  zero `Length` as the whole source (`Broiler.JS/Broiler.JavaScript.Expressions/StringHashExtensions.cs`, read at
  o3f), so two empty spans of different sources could hash apart while `Equals` holds. No alias name and no identifier
  name is empty, so the set's membership equals the scan's for every name the lowering asks (design risk 7).
- **O-3 (the name check).** `StringSpan.Equals(string)` throws on a null argument (its `ThrowIfNull`), where o3f's
  `string.Equals(candidate.Name, identifier.Name.Value, Ordinal)` did not; `candidate.Name` is the model's
  `Identifier.Name` copied by `NameReferenceFor` (RS L188-L205), a source name, never null. Design 3.5 (a) names this
  form.
- **O-4 (design 3.2 (ii), R-3g-4).** A Global name without storage that the lowering registers anyway (the design's
  open shape under the eval flag with a non-Eval goal) is no longer looked up; the design names it with reach 0 at 3.2
  (ii) and R-3g-4, outside 3.6's table and the message's list. The code does what the design states; whether R4 lists
  it beside 157a's counts is the records' (the design already places it: R-3g-4, recorded).
- **O-5 (static to instance).** `RecordDeferrability` and `PredictCaptures` lose `static` (design 3.0 row 4: instance
  methods, since `TryResolveFreeName` reads `hostArgumentNames` and the alias set); each has one caller in CF.
