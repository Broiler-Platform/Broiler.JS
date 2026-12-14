# SJL-15.5 B-1 redo, stage RB-6a: a dated amendment to design-3a, reconciling it with the code at R1 (2026-12-14)

## 1. What this text is, and what binds it

### 1.1 What it is

- **Written 2026-12-14T12:45:00Z** at stage RB-6a, paper only. Nothing was built, launched or committed. No dotnet,
  node or v13 script ran, and nothing was fetched. The only commands were read-only `git show`/`git grep`/`git
  rev-parse`/`git cat-file -e` with `GIT_OPTIONAL_LOCKS=0`, plus `sha256sum`, `grep` and `sed` over files on disk [S].
- **It amends** `s155/rb2b/design-3a.md` (sha256 `1777c696...`, 1337 lines, written 2026-12-11 against `783e5759`).
  design-3a.md is **not edited**. Every entry of `rb2b/MANIFEST.sha256` (`6c06f1a6...`) still checks OK at this stage
  [records]. Where this text and design-3a differ, this text governs 3a's anchors, its declared files and its carried
  items, and design-3a governs everything else. This text **decides no owner-reserved point**: section 7 drafts them,
  and where a design statement waits on one of them, the text says so [S].
- **Fixed 2026-12-14 at RB-6a** after a two-lens read-only review (code soundness; answers and predictions). The
  pre-fix text is `rb6a/pre-fix/design-3a-amendment-2026-12-14.md` (`e6049b0f...`); section 9 records each change.
- **What it rests on** (each read in full or in the sections named) [records]:
  - The records file `sjl-rest2/common-rules-1118-reconstructed.md` (`ebf9555f...`): 74a, 76a, 77a (surviving words,
    88a); 87a-116a; rulings (xl)-(xlviii).
  - The RB-2b package: `design-3a.md`, `facts-3a.md` (`008fcaef...`), `code-map-3a.md` (`b58c84ea...`, written against
    `783e5759`), `allow-prev-3a.draft.tsv` (`970634a8...`), `snippets-3a/expected.tsv` (`b7dcf920...`) and
    `expected-rows.tsv` (`0a32f0bc...`), and `b1probes-3a`.
  - The RB-2a texts for commit 2: `design-2.md` (`047d7d8d...`), its amendment
    `design-2-amendment-2026-12-14-113a.md` (`9d99fb8f...`), and notes 2 (`7a4f5196...`) and 3 (`30331b00...`).
  - v13: `spec-v13.md` (`ecb1a7c0...`; 5.1, 5.2), `check-step-v13.py` (`5b17a0b7...`), `run-step-v13.sh`
    (`128f03b2...`), `config-v13.sh` L80-81 (`DOCS_HOPS_MAX=3`, `DOCS_HOP_IDS="3a 3b"`). The list is `424423fb`.
  - Commit 2's gated records `b1/c2r/<step>`: `allow-prev.txt` `ee331cb6...`, `d/rows.tsv` `8132854a...` (111716 rows),
    and every step's SUMMARY at `stop=0`.
  - This stage's three readers, under `rb6a/`:
    - `design-to-code.md` (`6ee56027...`, items **I-01 to I-39**);
    - `commits-to-design.md` (`3918de87...`, items **CD-01 to CD-15** and **CR-01 to CR-10**);
    - `predictions-vs-commit2.md` (`cedc805a...`), with the draft allow file `allow-prev-3a.tsv` (`e0d478c3...`).
- **Tags.**
  - **[code]**: read at R1 (`c18743475f697970f1c541e594e15f14213eb58b`). Where the read was a reader's, the item id
    follows. Where this stage re-read the lines itself, the text says "re-read".
  - **[records]**: a recorded answer, ruling, run or text, cited.
  - **[inference]**: a reading not traced to the end; it decides nothing.
  - **[S]**: a session point, with its alternative not taken (section 6 lists them).
  - Paths are written as in code-map-3a section 0: `C/` = `Broiler.JS/Broiler.JavaScript.Compiler/`, `E/` engine, `P/`
    parser, `F/` the Frontend, `X/` ExpressionCompiler, `RT/` runtime.
- **A naming collision.** design-3a's **M4** is its block-function `arguments` binding (3.5). The sweep's "M4" that
  114a carries is a module body compiled while eval code runs. This text writes the second one as **114a-M4**
  everywhere [S] (SP-24).

### 1.2 The code it is reconciled with

- `sjl-15-5` = R1 `c1874347`, in both `/home/user/js-sjl155` and `/home/user/broiler.js` [code, re-read]. R1's
  ancestry is merge `09a1ed65`, then commit 2 `5999dca4`, then 1a `153e42e8`, then 1 `b5e6096c`, then the base
  `783e5759` [records].
- Outside `docs/`, R1's tree equals commit 2's: `git diff --stat 5999dca4 c1874347 -- . ':!docs'` prints nothing
  [code, re-read].
- Nothing under `Broiler.ECMAScript` changed between `783e5759` and R1. Every `F/` anchor of design-3a holds (I-07)
  [code; I-07].
- 3a stands over two docs-only commits, the merge and R1. v13 compares 3a's steps with commit 2's records through
  `docs_hops` (`DOCS_HOP_IDS="3a 3b"`, at most 3 hops) [code: `config-v13.sh` L80-81]. RB-5-3 recorded `docs_hops
  c1874347 -> 5999dca4` for 3a as rc 0, two hops [records].

### 1.3 What binds 3a, unchanged from design-3a section 1, with the answers since

- **74a** (route), **76a**, **77a** (one compiler folder, the tail-call hold, "no change outside the compiler folder
  now"), and 53b and 59b as design-3a section 1 quotes them [records].
- **101a, 102a and 103a** (Q-155-58 to Q-155-60), verbatim [records]:
  - "101a (Q-155-58). "Ask at the stop (Recommended)": nothing of 3a's 29 predicted step-d snippet moves is admitted
    now; 3a runs, stops at step d, and Q-155-7 carries the observed answers by name, then a dated text and a retake.
    Not taken: "Admit the toward moves"; "Admit all 29 by row"."
  - "102a (Q-155-59). "Yes, as named (Recommended)": 3a's eight y04 snippets (3a-01 to 3a-08) join the step-d snippet
    set before RB-4, as named; this reverses the 89a dated text's step-d reading for y04 alone (one named program, its
    source named). Not taken: "Re-derive from the words"; "Development checks only"."
  - "103a (Q-155-60). "No, as 77a (Recommended)": 3a stays in the compiler folder with the tail-call hold; engine fixes
    E-1 to E-3 written down for 3b or later engine work. Not taken: "Escape fix in the folder"; "Engine fix outside"."
- **113a to 116a** shaped commit 2 and carried items to commit 3 (section 3). Two words of 114a matter here: "M4
  recorded as a residual for commit 3's design (which takes the parse goal)" [records].
- **Rulings:**
  - (xli)(4): "a design deviation stops before mk-tree; design-2's [sketch] code is a sketch ...; a file outside 2.1's
    list, a behaviour the design does not state ... is" a deviation. Read for 3a, it means that this amendment's file
    list (3.2) must be filed before 3a's mk-tree [records; S].
  - (xlii) S-1 to S-4, (xliii)(1)-(2) and (xliv)(3)-(4): the carried items [records].
  - (xlv) SI-2: "later briefs check every no-row prediction on paper against v13's key form for that step before the
    commit's first launch". Section 4 does this [records].
  - (xlvi) to (xlviii) bear on procedure only, and on nothing in this design [records].

## 2. design-3a's anchors at R1, and what changes in M1 to M5

The base anchors of design-3a 3.1-3.7 and code-map-3a, each read at R1 by the two readers (design-to-code section 3,
commits-to-design section 2) [code; I-01 to I-32, CD-01 to CD-15]. **M1 to M5 keep their mechanisms.** The changes
below are the smallest that keep them and the answers.

### 2.1 Anchors that hold (same text, same lines)

- **Library and runtime:** every `F/` anchor (I-07). The X/ IL generator, L/ LinqExpressions, RT/ Runtime (with
  `RT/EvalShadowVariable.cs` and `RT/JSCode.cs` L49-58), B/ BuiltIns, `E/CallFrames.cs`, CallStackItem and
  `B/Function/JSFunction.cs` L1038-1055 (I-24, CD-13) [code].
- **Compiler files and ranges:**
  - `C/Scope/FastFunctionScope.cs`, including `CreateEvalShadow` L1037-1066 and L789-815;
  - `C/Expressions/FastCompiler.VisitAssignmentExpression.cs` (L195-197, L368-436, L708-712);
  - the `with` lowering;
  - `C/Statements/FastCompiler.VisitBlock.cs` L28-49;
  - `C/Expressions/FastCompiler.VisitIdentifier.cs` L22-131 (`TryResolveEvalShadow`) and the detectors L137-245;
  - `VisitProgram`;
  - `C/ForLoopPreparation.cs` (with L652-949);
  - `BridgeScopes.cs` L27-33 and L205-206;
  - the bridge tree builder
  (I-11, I-15, CD-07, CD-15) [code].
- **`E/JSContext.cs` L189-768**, with L699-743 and L723-729 (CD-14) [code].

### 2.2 Anchors that moved (same text)

| design-3a / code-map-3a anchor (at `783e5759`) | At R1 | Item | Bears on |
|---|---|---|---|
| `C/FastCompiler.cs` L202 `ForLoopPreparation.Prepare` | L211, after the maps L205-207 | I-09, CD-04 | M1 (H-1) |
| `C/FastCompiler.cs` L682-700 `VisitRuntimeFunctionDeclaration`; L763-836 `AppendAnnexBOuterBindingAssignments`; L651-726; L868-896 `GetAnnexBOuterBinding` | L695-713; L776-849; L664-739; L881-909 (+13) | I-01, I-23, CD-12 | M4 |
| `C/FastCompiler.cs` L312-313, L382 (the program frame) | L319-320, L389 | I-31 | outside M5's predicate |
| `C/Declarations/FastCompiler.CreateFunction.cs` L327-338 (the eval-shadow boundary, detector at L334), restored at L409 | L331-342 (detector at L338), L413 | I-10, CD-07 | M2 |
| CreateFunction L340-380, L389-391, L400-403, L418-424 | L344-384, L393-395, L404-407 (also given as L403-408), L422-428 | I-16, I-23, CD-07 | M2, M4 |
| CreateFunction L321-323 (frame push), L469-480 (frame-pop `TryFinally`) | L325-327; L473-484 (generator and async without the try at L478-479; `TryFinally` L482-484) | I-24, CD-13 | M5 |
| `VisitIdentifier.cs` L355, L374-377, L395-396, L404-407, L415-429, L431, L434 | L350, L369-372, L390-391, L399-402, L410-424, L426, L429 (-5); the module branch is L376-379 and the arrow branch L381-403 | I-13, CD-08 | M2, M4 |
| `VisitIdentifier.cs` L483-527 `MaterializeArgumentsBinding` | L478-522 | I-22 | M4 |
| `C/Expressions/FastCompiler.VisitCallExpression.cs` L148-151 (rule (b)); L16-18 (reflected overload); L91-205 (the direct-eval branch); L703-710 | L154-157 (byte-equal; `activationOwner` L155); L17-19; L92-210 (the call at L211); L703; L458 unchanged | I-18, I-27, I-28, CD-09 | M3 |
| `C/DirectEvalSupport.cs` Execute L113-257; `PushDirectEvalScope` L181-183; activation L194-196; compile L227-228; `JSTailCall.Resolve` L229 | Execute overloads L105/L115/L127; L199-201; L198 and L213-214; L246-247; L248; L249-270 | I-27, CD-11 | M3, M5 |
| `E/JSContext.cs` from L1112 on (Register L1112-1137, `SetDirectEvalVarBinding` L1242-1260, `GetOrCreateDirectEvalLocalBinding` L1288-1330 with L1325-1327, `ResolveIdentifier` L1591-1631 / L1598-1631, `TryResolveDirectEvalBinding` L1633-1636, L1639) | +34, byte-equal: L1146-1171, L1276-1294, L1322-1364 (L1359-1361), L1625-1665 / L1632-1665, L1667-1670, L1673. Commit 1's hunks lie only at old L980-1007 and L2706-2733 | I-17, CD-14 | M2, M4, M5; 77a's engine path is unchanged |
| `P/Bridge/SharedSyntaxBridge.cs` L167 (the one `SourceText` frame) | `P/SharedSyntax/SyntaxRequests.cs` L63, shared by the bridge and `ParseProgram` (`Parse.cs` L35 for the request, L51 for `BridgeTokens`) | I-05, CD-03 | M1 key |

[code; items as named]. **Change to M1-M5: none beyond the re-anchoring** [S].

### 2.3 Anchors changed, gone or new, with the change to M1-M5

**A-1. Parse.cs exists, and the constructor reaches the shared tree only through the model** (I-03, I-26, CD-01)
[code, re-read; corrected at the fix]. M1
changes.
- At R1, `C/Syntax/FastCompiler.Parse.cs` L32-60 `ParseProgram` parses inside `SyntaxThread.OnParseThread` (L49). It
  builds the bridged program from `result.Tree` there (L56) and returns only `(AstProgram Program, SemanticModel
  Model)` (L58).
- The constructor deconstructs `(jScript, model)` at `C/FastCompiler.cs` L202-204.
- The other caller, `DirectEvalSupport.ParseEvalCode` L640, reads `.Program` by name.
- **The model does reach the program node** [code, re-read; corrected at the fix, section 9]. `SemanticModel.Scopes`'
  first entry is the program's scope (`F/SemanticModel.cs` L259-263, "The first is the program's"; DeclarationsWalk
  L572 reads `scopeList[0].Node` as the program), and `SemanticModel.Functions` holds the program's facts (L268-275,
  "The program's, every function's ..."; `new FunctionFacts(program, ...)` at DeclarationsWalk L1346). `Scope.Node`
  and `FunctionFacts.Node` are public (PublicAPI L63, L144). The pre-fix text, and reader item I-03, said the model has
  no member that gives the tree; that was wrong. That node is the tree the model was built over [inference: one parse
  builds both; not traced to the instance].
- So design-3a 3.2's `MapResolutions(ProgramNode tree, SemanticModel model)` **can** be written in the constructor,
  over `model.Scopes[0].Node`. Parse.cs is chosen for two other reasons:
  - **74a's words.** 74a gives 3a "a typed walk from ParseResult.Tree inside the compiler folder" [records]. Parse.cs's
    lambda is the one place the compiler holds `result.Tree` (L50-56). Walking the same node reached through the model
    reads 74a's "from ParseResult.Tree" as "the same object, reached another way", which is a reading of an owner
    answer and so the owner's, not the session's.
  - **The stack** (A-2): the lambda already runs on the parse thread, so the walk needs no second hop.
  Parse.cs did not exist at `783e5759`, so design-3a 3.1 could not list it.
- **Change [S] (SP-1):**
  - 3.1 adds `C/Syntax/FastCompiler.Parse.cs`, which is inside the compiler folder (74a's "inside the compiler
    folder").
  - `ParseProgram` gains an optional trailing parameter (`mapResolutions`, false by default) and a third named tuple
    element. The element holds only the compact facts:
    - the reference and binding maps of 3.2;
    - the holder set by function offset (A-2);
    - the per-declaration `arguments` alias facts (A-14).
    It is null when the parameter is not asked for.
  - **The element's type** is a new `internal sealed class` nested in `FastCompiler` (its fields `internal`, not
    `private` as design-3a's sketch has them), so that the `internal static` method's return type is no less
    accessible than the method (CS0050) [inference: C# accessibility rule; not compiled].
  - **The constructor** asks for it. L202-204 becomes a three-name deconstruction, `var (jScript, model, resolutions)
    = ...`, with `mapResolutions: true` in **both** branches (a two-name deconstruction of a 3-tuple does not compile,
    CS8132).
  - `ParseEvalCode` (L640) stays as it is and is not declared: `.Program` still names the first element, and the
    optional trailing parameter keeps its positional call valid [inference: a named tuple element read by name].

**A-2. The walk runs on the parse thread** (I-04, CD-02) [code, re-read]. M1 changes.
- `OnParseThread` (`P/SharedSyntax/SyntaxThread.cs` L33-36) runs the parse on a stack of at least
  `ParseLimits.StackBytes`. The constructor's stack may be smaller (L16-19).
- The constructor's maps at L205-207 are flat loops. design-3a's walk is a recursive `switch` over 83 node types
  (3.2), so it would be the first recursive walk of the library's tree on the constructor's stack.
- **Change [S] (SP-2):**
  - `SharedTreeWalk.Visit`, the 59b alias walk and the `Resolve` reads run inside the lambda (Parse.cs L49-59), after
    `BridgeTreeBuilder.Build` (L56).
  - Only the compact facts leave the lambda. No `Scope`, `Resolution`, `Declaration` or `SyntaxNode` leaves Parse.cs
    (H-4 holds).
  - design-3a 3.2's `private void MapResolutions(...)` becomes a static method called there. The instance fields
    `referenceFacts` and `bindingFacts` are set from the tuple in the constructor.
- **A walk throw crosses the hop unchanged** [code, re-read at the fix]. A walk throw (exhaustiveness, a key
  collision, the reason check, clause 1 outside clause 2) now crosses the parse thread's hop when the hop is taken.
  `OnParseThread` skips the hop on a worker whose stack is large enough (`SyntaxThread.cs` L33-36). Otherwise it calls
  `RunOnFreshStack(work, minimumStackBytes)` in `Broiler.JS/Broiler.JavaScript.Expressions/CompilationStack.cs`
  (L183-190, then `RunOnWorker` L194). There the worker catches any exception as `ExceptionDispatchInfo.Capture(ex)`
  (L347-352: "Captured rather than wrapped so a SyntaxError stays a SyntaxError"; the field is L276), and the caller
  re-throws it with `thrown?.Throw()` (L322). An `InvalidOperationException` from the walk therefore reaches the
  constructor with its type unchanged, as the refusals at Parse.cs L54 do. design-3a 7.1's "a walk throw is a K
  refusal" holds across the hop. The risk the pre-fix text added to design-3a 11 is closed.

**A-3. The per-function map's value is a two-field class** (I-02, CD-05) [code, re-read]. M1, M2, M3 and M5 change
in where they read.
- At R1 the map is `Dictionary<int, FunctionParameterFacts>`: `C/FastCompiler.cs` L96, built at L207 by
  `MapFunctionFacts`. Its value is `internal sealed class FunctionParameterFacts(bool hasSimpleParameterList,
  string[] parameterNames)` (`C/Syntax/FastCompiler.ModelFacts.cs` L233-238, ruling (xlii) S-1 (a)).
  `MapFunctionFacts` (L254-273) holds `FunctionNode` and `StaticBlock` and throws on a collision. `FunctionFactsOf`
  (L295-302) throws on a miss.
- design-3a 3.2 "Holder facts" assumed the map would carry `DirectEvalInParameters`, `DirectEvalInBody`,
  `DirectEvalOrWithWithin` and `CreatesArguments`.
- **Change [S] (SP-3):**
  - The one class gains four get-only fields, each copied once:
    - three from `model.EnvironmentOf(facts.Node)` in `MapFunctionFacts`, a flat read over `model.Functions`;
    - `CreatesArguments` from the holder set that `ParseProgram` returns (A-1), passed into `MapFunctionFacts`.
  - It gains two more for A-14's per-declaration alias facts, copied the same way from the element `ParseProgram`
    returns: `ArgumentsAlias` and `ArgumentsAliasHolder` (A-14 gives their values).
  - The class keeps its name. Its doc comment (L228-232) and the map's (L240-252) say what it now holds.
- **The smallest change.** Renaming the class would touch every reader for no change in answers. A second map keyed
  the same way would add a second miss path and a second collision check.
- **One fact the readers found** [records; CD-05]: `EnvironmentOf` accepts `StaticBlock`. Static blocks are strict
  class code, so 3a never reads their new fields (A-4) [inference].

**A-4. The "Strict code first" guard keeps its tests but loses its stated reason** (I-06, CD-06) [code].
- design-3a 3.2 says the map "is not read for class code, module code or a strict function". At R1, `FunctionFactsOf`
  is read for every compiled function: CreateFunction L268 and L1024, VisitIdentifier L489, VisitBlock L84, and
  FastCompiler L698, L783 and L805.
- Commit 2's seven gated steps passed with it (`b1/c2r/*` all `stop=0`) [records]. So risk 1's map-coverage half,
  that every `CreateFunction` caller has its node's offset in the map, has run evidence at commit 2's inputs.
- **Change [S] (SP-4):** M2, M3, M5 and the holder test still test `!isStrictFunction` / `!IsStrictMode` first. The
  reason is restated [code, re-read at the fix; corrected, section 9]:
  - Strict code makes no `SloppyDirectEval` or `BlockFunction` answer.
  - With the model's facts, the strict-first tests are **redundant** for `DirectEvalInParameters`,
    `DirectEvalInBody` and `CreatesArguments`. Each is false for strict code: DeclarationsWalk L611-614 records a
    candidate's owner only `if (!candidate.Strict)`; SemanticModel.cs L1456-1462 documents both eval facts as "a
    direct-eval candidate made in non-strict code"; and `CreatesArguments` is sloppy-only by 3.2's clause 2. The
    pre-fix text said `DirectEvalInBody` is true for strict functions too; that was wrong.
  - The tests still matter in two ways: as an **ordering guard**, so that each mechanism's strict case is decided
    before any model fact is read; and for any read of **`DirectEvalOrWithWithin` alone**, which holds "of any
    strictness" (L1468-1480). M5 conjoins it with sloppy-only facts.
- Risk 1 keeps its identifier-key half: no Dynamic reference may reach the lowering under an offset that the reference
  map lacks. Commit 1's direct-eval map is run precedent for eval callees only (CD-03).

**A-5. The retention comments become untrue** (I-08) [code, re-read].
- These comments say that the direct-eval map and the per-function map are all the compiler keeps of the model:
  `C/FastCompiler.cs` L85-89 and L92-95, L185-187 ("the compiler keeps of the model only the direct-eval map ... and,
  from commit 2, the per-function facts map"), and ModelFacts L27-30.
- M1's reference maps make them untrue.
- **Change [S] (SP-5):** 3a rewords all three, comment only, in declared files (the S-2 pattern of ruling (xlii)).

**A-6. The `arguments` route's insertion point** (I-12, CD-08) [code, re-read].
- design-3a 3.3 places the route "after the class-field check (L343-344) and before `TryGetBlockScopedArguments`
  (L355)".
- Commit 2 deleted that check (EE1). Its place is now the comment at VisitIdentifier L338-339, and
  `TryGetBlockScopedArguments` is at L350.
- **Change [S] (SP-6):** the route goes after L338-339 and before L350. It needs no case for a field initialiser,
  because `arguments` there is now the library's refusal at the parse. No behaviour changes: field initialisers are
  strict.

**A-7. Eval code's top level: the goal line moved, and it also reaches compiles made while eval code runs** (I-14,
I-34, CR-01) [code, re-read].
- design-3a 3.3 cites "`BridgeGoal.Eval`, `FastCompiler.cs` L132". Commit 1 deleted that line.
- At R1, `ParseGoal.Eval` is chosen at FastCompiler L202-203 whenever `isDirectEvalCompilation && context != null`.
  It comes ahead of `options.IsModule`, with 114a's empty defaults at L181 and L199-200. Parse.cs L41 maps it to
  `BridgeGoal.Eval`.
- The model's fallback at the eval program's top level is still Inherited (DW L1114).
- So R-3a-3's eval-top-level clause stands for direct eval code. The same path is also taken by a holder at the top
  level of a program compiled while eval code runs (a RUN compile: a host's `evalScript`, the Function constructors).
- **Change [S] (SP-7):** R-3a-3's **eval-top-level clause** names RUN compiles too. That clause rests on
  VisitIdentifier L369-372 (a run-time lookup under the eval flag), which A-11 leaves standing. R-3a-3's
  program-scope clause is the one A-11 suspends, and this change does not touch it.
- **No prediction is added.** What the records show, and what they do not [corrected at the fix, section 9]:
  - **Step e:** no subset file reaches a RUN compile at all [records: scan m1-m2 2.2].
  - **Steps a to d:** c2-dev1 shows that no snippet, bundle probe or B-1 probe reaches 114a's M1 to M4 shapes
    (private names, let-vs-var, the module body) [records: design-2 amendment 3.3]. A block-function or arrow
    `arguments` holder at the top level of a RUN compile is not among those shapes. Steps a and d (111377 vec rows,
    171 probes) were **not scanned** for it [inference].
- Whether the goal of RUN compiles changes at all is 114a-M4 (section 3, Q-155-75).

**A-8. 3.4's reason for `disallowArgumentsDeclaration`** (I-18, CD-10) [code].
- design-3a 3.4 says the flag "stays false for arrows (an arrow's eval may declare arguments)" through
  `IsRestrictedDeclaration` in `Validate`. Commit 2 deleted `Validate` and its checks (K13).
- `ParseEvalCode` (L629-648) takes neither the flag nor the parameter bindings. What eval code may declare is now the
  library's EA0007 over `DirectEvalEntry.CallerScopes`, with 115a's lexical forms accepted.
- The flag is read only at Execute L194 and L215-217 (copy-back), L198 and L213-214 (activation), and at
  VisitCallExpression L155 (via L122).
- **Change [S] (SP-8):** 3.4's reason reads the records route. Rule (b) changes the activation, not the records, so
  no early-error answer moves through it [inference; CD-10]. 3.4 names 115a: its lexical `arguments` forms are local
  to the eval code and meet neither rule (b) nor M4 [inference; I-18].

**A-9. M4 items 3 and 4 now read the model on both sides** (I-20, I-21, CD-12) [code, re-read].
- The K1 special case at FastCompiler L697-703 and L782-787 reads the instance `HasSimpleParameterList(fn)` over the
  FF2 map (L698, L783).
- The copy-out at L803-812 tests `ParameterNamesContain(currentFunction, name)` (L805). That method is the FF2 map's
  `ParameterNames` (ModelFacts L280-290), and L805 is its only caller.
- **Change [S] (SP-9):**
  - Item 3 says that both of its reads, the holder test and simplicity, are the model's.
  - Item 4's "as the base's `ParameterNamesContain` did" now names a model read.
  - 53b's test replaces the condition at L803 and the test at L805. It reads the declaration's alias fact (A-14), not
    a model object. If `ParameterNamesContain` is then unread, 3a deletes it (ModelFacts is a declared file; no
    behaviour). The alternative, keeping it unread, would add to S-3's kind.

**A-10. The `MaterializeArgumentsBinding` and `VisitBlock` map reads** (I-22, I-25) [code]. These sites (L489 and
VisitBlock L84) read the FF2 map, as code-map-3a predicted. M4's cell-in-body-scope rule stands, and the function's
own root `arguments` is still returned first (L483-484). Change: re-anchoring only.

**A-11. A program's own top-level `arguments` has a compile-time binding** (I-38) [code, re-read]. This is the one
change that is not re-anchoring.
- At VisitIdentifier L426, unchanged since `783e5759`, a Script's non-arrow, non-`with` top-level `arguments` falls
  through to `MaterializeArgumentsBinding()`.
- On the program's root (`Function == null`), L478-521 creates the root variable `arguments` with an unmapped
  arguments object (L486, L521). The arrow branch (L399-402) keeps the run-time lookup only for a read from inside an
  arrow whose root is the program.
- design-3a 3.3 ("**At program scope** no compile-time scope declares `arguments`"), 3.5 item 2 ("at program scope
  ... none") and R-3a-3 rest on the opposite. So the program-scope holder's chain, and whether a cell has an outer
  binding, can depend on whether program code read `arguments` before the holder was compiled [inference; I-38].
- The recorded runs show this for 3a-10 and 3a-21 (section 4.3). This text **does not re-trace those paragraphs**:
  the re-trace would be a reading made after the runs were seen. It is drafted as part of Q-155-74 (section 7).
  Until the owner answers, design-3a's three statements are marked contradicted by the code, and nothing that rests
  on them is used [S] (SP-23). **RB-6b's M2 and M4 code at program scope waits on Q-155-74**: the program-scope
  holder's outer binding (3.5 item 2) and M2's program-scope chain step are not written until then.

**A-12. Code deleted by commits 1 and 2** (I-32) [code]. These are gone: `SyntaxValidation.cs`,
`FastCompiler.EarlyErrors.cs`, `DirectEvalSupport.Validate` and its checks, the `ValidateFunctionEarlyErrors` call,
`CollectParameterNames`, the `Visit*` throws, and the static FF2 helpers. No 3a anchor rests on them except A-6.

**A-13. The SourceText key** (I-05, CD-03). The premise of design-3a 3.2 "Key" holds at the new frame (2.2).
- Commit 1's direct-eval map (keyed by the `Identifier` offset, ModelFacts L139-148 and L219-226) and commit 2's
  per-function map (keyed by the node offset, L268 and L297) both ran through the gated steps of commits 1, 1a and 2
  without a throw [records].
- **Change [S] (SP-10):** cite these two maps as run precedent for function nodes and eval callees. Risk 1 stays for
  `Identifier`/`BindingIdentifier` keys. No new probe.

**A-14. 53b's alias answer at lowering time** (found by the review, section 9) [code, re-read at the fix]. M1 and
M4 change.
- **The gap.** design-3a 3.5 item 4 has the copy-out of a block function `arguments` in a non-holder read
  `AnnexBAlias(declaration)` and branch on its kind: `Arguments`, `Var`/`Function`, or none. Item 3's sketch
  (`TryGetCreatedArguments(functionDeclaration, ...)`) needs the declaration's 59b variable scope. Both are read
  during the lowering, deferred bodies included. The model, though, is a constructor local dropped at return
  (FastCompiler.cs L202-207; ModelFacts L27-30), and the pre-fix A-1 list of compact facts carried neither answer.
  The holder set marks holders only. A non-holder's `Arguments` / `Var`-or-`Function` / none distinction is what
  item 4 reads, and it is per declaration, not per function: a lexical conflict, or a generator or async
  declaration, gives a null alias in a function where another declaration's is `Arguments` (`F/SemanticModel.cs`
  L583-597, as design-3a 3.2 cites it). As written, item 4 could not be coded without an undeclared map: a design
  deviation at mk-tree under (xli)(4).
- **Change [S] (SP-25):**
  - **The fact.** Inside Parse.cs's lambda, 59b's alias walk (the walk that already reads `AnnexBAlias` for clause
    2 of 3.2) records, for each block function declaration named `arguments` in sloppy code, keyed by its function
    node's offset:
    - its alias kind, one of `BlockFunctionAlias`, `Arguments`, `VarOrFunction` (kind `Var` or `Function`), or
      `None` (a null alias);
    - its holder offset: the node offset of its 59b variable scope where that scope is a function's or an arrow's
      and the kind is `BlockFunctionAlias`, and -1 otherwise.
    A small `internal` enum in ModelFacts names the kinds, with `NotApplicable` for every other function node. No
    model object is kept (H-4).
  - **Where it is kept.** `MapFunctionFacts` copies it into the FF2 class's two new fields (A-3). A block function
    declaration is a `FunctionNode`, so the FF2 map already holds its offset, and its miss and collision checks
    cover it. No second map is made.
  - **The holder test needs nothing new.** By 3.2's clause 2, a declaration whose kind is `BlockFunctionAlias` and
    whose holder offset is not -1 has a holder for its variable scope.
  - **How `TryGetCreatedArguments` finds the holder.** It reads the declaration's facts. Kind `BlockFunctionAlias`
    with holder offset H means the holder is the function being compiled, `scope.Top.Function`, whose node offset
    must equal H. A mismatch throws `InvalidOperationException`, as a `FunctionFactsOf` miss does. The cell is the
    `arguments` binding that `CreateCreatedArguments` made in H's body scope (3.5 item 1) [inference: at a block
    declaration, `scope.Top.Function` is the nearest enclosing function or arrow, which is 59b's variable scope
    outside the program's and eval code's top level; not traced through every scope push].
  - **The copy-out gets the declaration.** `AppendAnnexBOuterBindingAssignments` (FastCompiler.cs L776) has four
    callers: FastCompiler.cs L658, L735 and L767, and `CreateSwitchFunctionInitializer` in
    `C/Statements/FastCompiler.VisitSwitchStatement.cs` L423 [code, re-read: `git grep`]. Its signature passes only
    the name, so it gains a **required** `AstFunctionExpression declaration` parameter, and all four callers pass
    their declaration. A missed caller is then a compile error, not a silent fallback. This declares
    `VisitSwitchStatement.cs` (one argument at L423; 3.2's twelfth path).
  - **One place for 53b's read.** The copy-out's `arguments` handling reads the declaration's kind. The mapping is
    design-3a 3.5 items 3 and 4, unchanged; 53b's test replaces L803's non-arrow condition, as item 4 says:
    - `BlockFunctionAlias` with a holder: it sets the holder's cell (item 3: `created.Value = value`) and returns.
      This is tested before the K1 return at L782-787, which item 3 removes for a holder's `arguments`.
    - `BlockFunctionAlias` with holder offset -1 (the 59b variable scope is the program's or eval code's top level;
      `scope.Top.Function` is null there): **the base's copy-out**, L821-847 (`GetAnnexBOuterBinding` where
      `scope.Top` is not the root, then `DeclareGlobalAnnexBFunction`, or in eval code with a local var environment
      the eval program binding and `SetDirectEvalVarBinding`). So 53b's test replaces L803 only where a function is
      being compiled (`scope.Top.Function` not null) [corrected at fix round 2, (xlix) V-2].
    - `Arguments`: the base's materialise-then-copy-out (L811 and on).
    - `VarOrFunction`: the base's copy-out.
    - `None`, for a **plain** declaration (neither generator nor async): it skips, in place of `ParameterNamesContain`
      (L805).
    - `None`, for a **generator or async** declaration: **the base's copy-out**, unchanged, `ParameterNamesContain`'s
      test at L805 included [corrected at fix round 2, (xlix) V-1]. The model gives every generator or async block
      function a null alias (`F/SemanticModel.cs` L583-597). Such a declaration reaches the copy-out only through
      `CreateSwitchFunctionInitializer` (`C/Statements/FastCompiler.VisitSwitchStatement.cs` L410-424, called from
      L104-113), which has no Generator/Async gate; the other three callers gate on it (`FastCompiler.cs` L657, L734,
      L766) [code, re-read at fix round 2]. At the base, `function f(){ switch(0){ case 0: function* arguments(){} }
      return typeof arguments; }` takes L803, finds `ParameterNamesContain` false, materialises and copies out:
      `function`. Skipping there would give `object`, a move neither stated nor predicted. Keeping the base's
      copy-out makes no move outside 3a's rows and keeps "the mapping is design-3a 3.5 items 3 and 4, unchanged"
      true. VisitSwitchStatement.cs stays at one argument.
    item 3's sketch placed the cell assignment in `VisitRuntimeFunctionDeclaration` alone. That misses the other three
    callers, the switch-case path among them. Placing it in the copy-out covers all four.
  - **The switch path makes no hoisted var of its own** [code, read by the RB-6a verifier and re-read at fix round 2;
    narrowed under (xlix) V-3]. `VisitSwitchStatement.cs` L41-72 makes only a switch-scoped binding for each hoisted
    name (or, at eval code's top level with a local var environment, the eval root's binding). The function-scope var
    for a case-body declaration comes from the bridge's `AnnexBFunctionNames` (`P/Bridge/BridgeScopes.cs` L27-32,
    L199-206), which `VisitBlock` L31-49 consumes, and design-3a 3.5 item 3's `VisitBlock` change already covers that.
    So 3.2's "nothing else" for `VisitSwitchStatement.cs` holds. [inference, left for RB-6b's review to confirm:
    whether `BridgeScopes` counts a case block as a nested block.]

### 2.4 M1 to M5 after this amendment (summary)

- **M1:** the typed walk, the offset maps and 59b's alias walk run inside `ParseProgram`'s parse-thread lambda (A-1,
  A-2). The compact maps arrive at FastCompiler L202-204 and are kept beside L205-207, before the for-loop pass at
  L211 (H-1). The holder facts are four more fields of the one FF2 map's class (A-3), and each `arguments` block
  function's alias kind and holder offset are two more (A-14). The retention comments are reworded (A-5). The reason
  derivation, the throws, the key and "only Dynamic answers kept" are unchanged [S].
- **M2:** unchanged in mechanism, at the anchors of 2.2. The route is placed by A-6, and R-3a-3's eval-top-level
  clause is widened by A-7. The program-scope paragraph is suspended under A-11 until Q-155-74; RB-6b's M2 code at
  program scope waits on it [S].
- **M3:** unchanged; its reason is restated (A-8) [S].
- **M4:** unchanged in mechanism. Its reads are re-anchored (A-9, A-10). 53b's alias answer reaches the lowering as
  a kept fact, and the copy-out, which now takes the declaration from all four callers, is the one place it is read
  (A-14). `ParameterNamesContain` is deleted if left unread. The program-scope holder (3.5 item 2, R-3a-3) is
  suspended with A-11; RB-6b's M4 code at program scope waits on Q-155-74 [S].
- **M5:** unchanged, at CreateFunction L473-484 [code; I-24, CD-13].

## 3. Carried items: where each goes, and what 3a then changes

### 3.1 Placement

| Item (source) | At R1 | Placement | Reason | 3a's code change |
|---|---|---|---|---|
| **114a-M4**: a module body compiled while eval code runs is parsed with the Eval goal, so the module-only refusals of the deleted call are not made (sweep item 6; 114a) | `C/FastCompiler.cs` L192-204, Eval goal ahead of `options.IsModule` [code, re-read]. Reach: `test/language/expressions/dynamic-import/usage-from-eval.js` only; no gated input [records: design-2 amendment 3.3] | **later**: the first 3x commit whose rows read the compile's goal. This is **owner-reserved** (Q-155-75), because 114a says "commit 3's design (which takes the parse goal)", and neither design-3a's rows nor design-3b's take the parse goal [records; CR-01] | 3a's rows (RS2, the FF5 arrow part, AB1's `arguments` alias, K14) read no goal beyond A-7. A goal change would move a parse outcome outside them, and that move would need predictions and possibly allow rows [inference] | **none** under Q-155-75's recommended option |
| **SI-4**: the code cache's goal mix ((xliii)(2), (xliv)(4)) | `RT/JSCode.cs` L49-58: the key is options, location, args and code, with no goal [code; I-36, CR-09] | **later, beside 114a-M4**, recorded as a reading | It lies outside the compiler folder, so a fix there would be the owner's (77a). **The reason "3a does not widen the mix" is suspended with A-11** [corrected at the fix]: at program scope a holder's cell may have an outer binding under the Script goal (VisitIdentifier L426 materialises a root `arguments`, L478-521) and none under the eval flag (L369-372, a run-time lookup), depending on the goal and on read order. That is the goal dependence SI-4 is about. Whether 3a widens the mix waits on Q-155-74 [inference]. The placement does not rest on it: it rests on 77a | none |
| **S-3 (a)**: `ParserOptions` and its two presets, their two-line comment, and `var parserOptions` ((xlii) S-3) | FastCompiler L114-115 (the comment), L116-117, L119-129, L149. Their only readers are each other [code, re-read: `git grep`] | **3a** [S] (SP-11) | A declared file, a deletion with no behaviour, and (xlii) gave it to "commit 3's design". It gives no warning now (c2-compile-2 0/0) [records] | delete the comment and the four |
| **S-3 (b)** / (xliii)(1): `CompileEvalRequestFor` | `C/Syntax/FastCompiler.Parse.cs` L73-87, unread [code, re-read] | **3a**, because Parse.cs is declared under A-1 [S] (SP-11) | As S-3 (a) | delete it |
| **S-3 (c)**: `DirectEvalSupport.EvalOptions` | `C/DirectEvalSupport.cs` L606-611 ("left for commit 3") [code, re-read] | **3b or a later cleanup** [S] (SP-12) | DirectEvalSupport.cs is not 3a's. design-3b declares it [records; CR-04] | none |
| **`CaptureDirectEvalPrivateNames`** (found by CR-07; commit 1 kept it "so that commit 1 deletes nothing commit 3 owns") | VisitCallExpression L764-777 (the method at L766), unread. It is the only reader of `scope.Top.DirectEvalPrivateNames`, which is threaded through FastFunctionScope L427, L567 and L646, CreateFunction L120 and CreateClass L393 [code; CR-07] | **the 3x commit that takes PN1's compiler side, or S-3's cleanup** [S] (SP-12) | Deleting the method alone would leave the threaded field without a consumer: it is read only to be threaded onward (FastFunctionScope L427, CreateFunction L120, CreateClass L393), and the method is its one consumer. Deleting the chain would declare `CreateClass.cs` for a row 3a does not carry. The readers differ here: I-33 would delete the method in 3a; CR-07 leaves it. This text takes CR-07 | none |
| **S-4, inside the compiler folder**: `<see cref="SyntaxValidation"/>` | `C/ForLoopPreparation.cs` L17 [code; I-37, CR-05] | **a later compiler-folder cleanup, or a 3x commit that declares the file** [S] (SP-12) | ForLoopPreparation.cs is not 3a's | none |
| **S-4, outside the compiler folder** | `Broiler.JS/Broiler.JavaScript.Ast/AstVariableDeclaration.cs` L20, `Broiler.JS/Broiler.JavaScript.Ast/AstMapVisitor.cs` L24, `Broiler.JS/Broiler.JavaScript.Parser/Bridge/BridgeTokens.cs` L29, `Broiler.JS/Broiler.JavaScript.Portable.Compiler/PortableCompiler.cs` L18, `Broiler.JS/Broiler.JavaScript.Integration.Tests/Issue695Tests.cs` L33 (`Broiler.JS/CHANGELOG.md` L1137 is history) [code; I-37, CR-06] | **later, if the owner allows** (Q-155-77) | 77a and 103a keep 3a inside the compiler folder | none |
| **SI-3 (a)**: 114a's comment | FastCompiler L174-180 [code, re-read] | **3a** [S] (SP-13) | A declared file. Note 2 section 4 already wrote the wording [records] | comment only: "so that a direct eval in such code receives a described chain and the library refuses there a var that a caller's record binds (EA0007)", and "every compile made while eval code runs" |
| **SI-3 (b)**: "the same list" | DirectEvalSupport.cs L159-162 [code; CR-08] | **3b or a later cleanup** [S] (SP-12) | Not 3a's file | none |
| **SI-3 (c)**: commit 2's message, paragraph 3 | made commit `5999dca4` | **recorded only** | A made commit cannot change | none |
| **FF1's forward reference** (found by CR-10) | FastCompiler L455-459 ("commit 3 reads FunctionFacts.IsStrict in place of HasUseStrictDirective"); `isStrictFunction` from `HasUseStrictDirective` at CreateFunction L250 [code; CR-10] | **the 3x commit that takes FF1** [S] (SP-14) | FF1 is not 3a's row. 3a's strict-first tests (A-4) keep `HasUseStrictDirective` | none |
| **115a's lexical `arguments` forms** in a parameter-initialiser eval, accepted from commit 2 | 3a's run-time paths (rule (b), M4's cell) | **recorded as a reading** [S] (SP-15) | No gated input holds them [records: scan m3-115a; I-18]. A new step-d input would change what a step compares, which is the owner's | none |
| **The two jump fallbacks** (added at the fix; design-2 2.2: they "stay as unreachable lowering guards until commit 3 reads `TargetOf`") | `FastCompiler.cs:552` and `VisitBreakStatement.cs:17`, as design-2 names them at its base [records: design-2.md L103-107] | **not taken by 3a**: the 3x commit that takes `TargetOf`, or a later cleanup [S] (SP-12) | No 3a row reads `TargetOf`; neither design-3a nor design-3b names it | none |
| **`Execute`'s `lexicalBindings`, `parameterBindings`, `catchParameterNames` and their `Capture*` helpers** (added at the fix; design-2 2.4: "their removal is commit 3's or later") | `DirectEvalSupport.cs` Execute overloads (L105/L115/L127 at R1) and the helpers, as design-2 2.4 names them [records: design-2.md L195-200] | **not taken by 3a**: the 3x commit that takes the Execute signature, or a later cleanup [S] (SP-12) | The run time still reads them (design-2 2.4). DirectEvalSupport.cs is not 3a's | none |

### 3.2 3a's declared paths, updated (design-3a 3.1 at R1) [S]

Twelve paths, all under `Broiler.JS/Broiler.JavaScript.Compiler/` (eleven before the fix; A-14 adds
`VisitSwitchStatement.cs`). Existence at R1 was checked with `git cat-file -e` [code, re-read].

| Path | New or changed | Change (design-3a 3.1, plus this amendment) |
|---|---|---|
| `Syntax/SharedTreeWalk.cs` | new (absent at R1) | the typed walk (3.2). It is called from Parse.cs's lambda (A-2) |
| `Syntax/FastCompiler.Resolutions.cs` | new (absent at R1) | as 3.1. `MapResolutions` is static and returns the compact facts (A-2) |
| `Syntax/FastCompiler.Parse.cs` | **added by this amendment** | `ParseProgram`'s optional `mapResolutions` and third element, of an `internal` nested type (A-1). The alias walk's per-declaration facts (A-14). `CompileEvalRequestFor` deleted (S-3 (b)) |
| `Syntax/FastCompiler.ModelFacts.cs` | changed | four fields on the FF2 map's class, two more for the alias facts with their `internal` enum, and `MapFunctionFacts` filling them (A-3, A-14). Doc comments L27-30, L228-252 (A-5). `ParameterNamesContain` deleted if unread (A-9) |
| `FastCompiler.cs` | changed | as 3.1, at L202-207 (a three-name deconstruction, `mapResolutions: true` in both branches) and L695-713 / L776-849 / L803-812 (A-1, A-9). `AppendAnnexBOuterBindingAssignments` takes the declaration, from its callers at L658, L735 and L767 too (A-14). Comments L85-96 and L185-187 (A-5). S-3 (a) deletions, L114-117, L119-129 and L149. SI-3 (a) rewording |
| `Statements/FastCompiler.VisitSwitchStatement.cs` | **added by the fix** (A-14) | `CreateSwitchFunctionInitializer`'s call at L423 passes `functionDeclaration`; nothing else |
| `Declarations/FastCompiler.CreateFunction.cs` | changed | as 3.1, at L331-342, L344-385 (the parameter loop; the cell is made after it, 3.5 item 1), L422-428 and L473-484 |
| `Expressions/FastCompiler.VisitIdentifier.cs` | changed | as 3.1. The route goes after L338-339 and before L350 (A-6) |
| `Expressions/FastCompiler.VisitAssignmentExpression.cs` | changed | as 3.1 (unchanged anchors) |
| `Expressions/FastCompiler.VisitCallExpression.cs` | changed | as 3.1, at L154-157 |
| `Statements/FastCompiler.VisitBlock.cs` | changed | as 3.1, at L28-49 |
| `Scope/FastFunctionScope.cs` | changed | as 3.1 (`CreateCreatedArguments` beside L1037-1066) |

Not declared, and read only by name: `DirectEvalSupport.cs` (`ParseEvalCode` L640 reads `.Program`), `CreateClass.cs`,
`ForLoopPreparation.cs`, and everything outside the compiler folder [S]. No Frontend, Parser, engine, runtime, test or
project file changes. 74a, 77a and 103a hold [records].

## 4. Predictions and the allow file against commit 2

Re-derived by `predictions-vs-commit2.md` (`cedc805a...`) against commit 2's recorded rows. Every no-row prediction is
checked there on paper against the key form v13 judges at that step, as (xlv) SI-2 asks [records].

### 4.1 Per step

| Step | Key forms judged against commit 2 | design-3a's prediction | Against c2r | Allow rows | Predicted SUMMARY at 3a's first taking |
|---|---|---|---|---|---|
| a | `a\|P\|<id>\|<variant>` and `a\|K\|<id>\|<variant>` (106963 each) | 7.1: no move. 3a changes no early error, and its new throws never fire | c2r/a `f3242ad8`. Commit 2's two K moves (`J000072`, `J001979` sloppy, now `accepted\|-\|-`) hold no eval, `with`, arrow or `arguments`. 3a keeps them accepted [inference]. A walk throw on any row would STOP | none | `stop=0 note=1374 rows=213926 rc=0` |
| b | `b\|dump\|...` (106963), `b\|test\|...` (233), `b\|unclassified\|...` (part C, classify-prev/-k) | 7.2: unchanged | The two 116a rows become reference NOTEs only (admitted 2135, 2137). classify-prev-k is predicted empty. The codes-* files are derived and not judged | none | `stop=0 note=700 rows=107196 rc=0` |
| c | `c\|<project>\|<test>` (7552), outcome counts per name (106a) | 7.3: no test moves; the timing test passes | c2r/c `94df923a`, every named test `Passed`, timing 20.285 s. 3a is under 90a | none | `stop=0 note=0 rows=7552 rc=0` |
| d | `d\|vec` (111377), `d\|probe` (171), `d\|snippet` (82, by sha), `d\|b1probe` (86, read against the manifest (99a) or `$REF` (105a), never against commit 2) | 7.4, 8: V015 `2 -> 1`, and `ff5/0004` divergence -> match, by rows; 29 snippet moves not admitted (101a) | The previous answers are c2r/d L218 and L38178 [records, re-read]. All 82 snippet rows at c2r equal `$REF/d`'s [records]. The B-1 probe `blockargs-arrow-non-simple-after` is read against its manifest from 3a (105a) and must MATCH `"function\|fn"`. `ff2-arrow-destructured` is read against `$REF` and is predicted unmoved [inference] (SP-16) | **two** | `stop=58 note=156 rows=111716 rc=10`, if exactly the 29 designed moves are made. Each further snippet move adds 2, and a B-1 probe DIFF or REF105A move adds 1. This line assumes that the six snippets of 4.3 whose 3a value is undetermined stay at their c2r answers (Q-155-74) and that 3b-10 and c3b3-09 stay unmoved (Q-155-76). Under design-3a's written 3a values for the six, it would be `stop=70` |
| e-eval-neg / e-annexb-neg / e-class-neg | `e\|<path>\|<variant>`, status only | 7.5: equal | c2r rows byte-equal to `$REF` (694, 2102, 5924) [records] | none | **not taken** in the first taking (the stop at d). At the retake: `stop=0 note=0` |

### 4.2 101a's stop at step d

101a: "nothing of 3a's 29 predicted step-d snippet moves is admitted now; 3a runs, stops at step d, and Q-155-7
carries the observed answers by name, then a dated text and a retake" [records].
- `admit-v13.tsv` has no `d|snippet` row. Each of the 29 designed moves (28 of 3a's 51 and `s12-blockargs`) gives two
  STOPs, one against `$REF` and one against commit 2 [records; predictions 4.4.4].
- **3a's first taking stops at step d.** Steps a, b and c come before it and are predicted clean. The three e steps
  are not taken [S, from 101a].
- Q-155-7 then carries every observed snippet answer by name, the residuals by name with their answers (rules line
  402), and any further move. The retake follows a dated text, with a new allow file at a new commit folder (116a's
  pattern; SP-17).

### 4.3 Seven failed inferences in design-3a's commit-2 column [records]

These were observed at `b1/c2r/d/snippets/*.out.txt` and re-read here. Each equals `$REF/d`.

| Snippet | design-3a: commit 2 (inferred) | commit 2 (observed) | design-3a: 3a | `snippets-3a/expected.tsv` |
|---|---|---|---|---|
| `3a-10-arrow-at-program` | `function\|undefined` | `function\|object` | `function\|undefined` (unmoved) | EXPECT `function\|undefined` |
| `3a-21-arrow-param-eval` | `param\|undefined` | `param\|object` | `param\|undefined` (unmoved) | EXPECT `param\|undefined` |
| `3a-38-param-named-arguments` | `number` | `undefined` | `number` (unmoved) | EXPECT `number` |
| `3a-41-nonsimple-var-arguments` | `object\|function` | `object\|object` | `object\|function` (unmoved) | EXPECT `object\|function` |
| `3a-44-holder-param-eval` | `undefined\|function` | `undefined\|undefined` | `number\|function` (toward) | EXPECT `number\|function` |
| `3a-48-arrow-param-expr-own-param` | `2:2` | `1:1` | `2:2` (unmoved) | EXPECT `2:2` |
| `3a-49-function-param-expr-own-param` | `2:2` | `1:1` | `2:2` (unmoved) | DIAG `2:2` |

- **3a-44** is still a designed move, to `number|function`. Only its previous answer differs. This is design-3a 8's
  case: "a row whose observed previous answer differs goes back to review, not into the file". It files no row anyway
  under 101a [records].
- For the other six, design-3a gives a 3a answer that equals a disproved commit-2 answer. The paper does not settle
  whether 3a moves them to that value or leaves them at the observed one.
- Five of these six are EXPECT rows that 3a's development check reads (3a-49 is DIAG; 3a-44, the seventh EXPECT
  row of the table, is the designed move above). If 3a leaves any of the five at the base answer, the check is NOT
  CLEAN on it. If 3a moves any of them, step d stops on it [records; predictions section 7].
- **Re-deriving them is a reading made after the runs were seen**, so it is owner-reserved: Q-155-74, section 7 [S].
  design-3a's own risk 7 had planned that every [inference] commit-2 column "is read at RB-4/RB-5 before 3a's allow
  file is written" [records].
- **3b-10** (c2r L318, `6:function:true:function:function`) contradicts design-3b's "3a (previous)" column
  (`5:number:false:number:number`). design-3a names no mechanism that reaches it. Its 3a prediction, unmoved at commit
  2's answer, is drafted as Q-155-76 [records; inference].
- **`c3b3-09`** (c2r `2:2:1`) [corrected at the fix]: design-3b predicted its field 1 (a control) before the runs,
  and that field is predicted unmoved at 3a. Its fields 2 and 3 were left unpredicted by design-3b (R-3b-12).
  Predicting them at 3a from the observed `2:1` would be a reading made after the runs were seen, so they are
  **unpredicted at 3a** and named beside 3b-10 in Q-155-76. (predictions-vs-commit2.md L425-426 reads them as
  predicted unmoved; this text supersedes that line.)
- The other 25 3b snippets, whose 3a column design-3b predicted before the runs and c2r confirms, are predicted
  unmoved at their c2r rows [records; inference].

### 4.4 The allow file (98a; design-3a 8 at R1)

The draft is `rb6a/allow-prev-3a.tsv` (`e0d478c3...`). It is a comment header plus these two data lines (`fce74394...`,
361 bytes, LF) [records, re-read]:

```text
d	d|probe|V015-FF5	2	1	design-3a.md 7.4 and 8 (FF5, V015 2 -> 1); previous b1/c2r/d/rows.tsv L218; admit-v13.tsv:2259
d	d|vec|semantics/scopes/ff5/0004	classified-divergence|value: f64:0x4000000000000000	match (divergence no longer holds)|value: f64:0x3FF0000000000000	design-3a.md 7.4 and 8 (FF5, part E); previous b1/c2r/d/rows.tsv L38178; admit-v13.tsv:2149
```

- Each previous answer is copied byte for byte from c2r/d/rows.tsv L218 and L38178, which equal `$REF/d`. Each new
  answer is admitted against `$REF` (`admit-v13.tsv` L2259 and L2149). The form passes `load_allow`'s checks on paper
  [records; predictions 5].
- **design-3a 8 is corrected:** "`b1/c2/d`" reads **`b1/c2r/d`**, 116a's retake folder (c2 stopped at step b) [S]
  (SP-18).
- **The 29 conditional snippet rows are dropped.** 101a answered Q-155-58 with option 1 [records].
- **No row for steps a, b, c or e** (4.1) [records].

## 5. 3a's development and compile check budget (design-3a 5.3; spec 5.1)

- **Spent so far: none.** There is no `b1/dev/c3a-*` [records: `b1/dev` listing].
- **Development checks** [records: design-3a 5.3; spec-v13 5.1, 5.2]:
  - D1 is `b1/dev/c3a-dev1`. D2 is `c3a-dev2`, after any revision, compared with D1 by `devcmp-v13.py`'s three
    substitutions.
  - **Up to three checks.** Still NOT CLEAN after the third is DEVSTOP_Q **Q-155-39**.
  - CLEAN needs every DECISIVE and EXPECT row EQUAL, every B-1 probe MATCH (99a), 0 exception lines and 0 build
    warnings.
  - `B1_DEV_SNIPPETS` is the merged step-d folder `b1/inputs/snippets-d-82` (4 + 51 + 27). `--b1-probes` is
    `b1/inputs/b1probes-86`.
  - 105a's five options are passed with `--commit-id 3a`, in c2-dev2's form [records: c2-dev2-devcheck header]. Two
    readings follow at 3a:
    - `blockargs-arrow-non-simple-after` falls outside its `reference` row (`1 2`), so it must MATCH its manifest's
      `"function|fn"`;
    - `ff2-arrow-destructured` (`1 * reference`) stays EQUAL against `$REF/d`.
  - A row at another answer than predicted is a revision of the design: re-reviewed, then D2 (design-3a 5.3). Rulings
    (xxxii) and (xxxiii) hold: the stage stops at the first check whose cause lies outside the declared paths, and any
    design deviation stops before mk-tree [records].
- **The development expected file**: none exists for 3a yet [records].
  - The file for commits 1 to 2 is `b1/notes/dated/expected-snippets-1-2-110a-2026-12-12.tsv`. It marks
    `ba-arrow-non-simple-after` as "expected again from 3a" (110a) [records].
  - 3a's file is written at a new path and listed before c3a-dev1 (SP-19). It holds:
    - RB-1b's rows, with `ba-arrow-non-simple-after` EXPECT `function|fn` again;
    - 110a's three DIAG rows, still DIAG;
    - 3a's 51 rows from `snippets-3a/expected.tsv`.
  - **Its rows for 3a-10, -21, -38, -41 and -48 wait on Q-155-74** [S].
- **Compile checks.** Neither design-3a nor spec 5.1 gives a budget [records].
  - The precedents are ruling (xxix) (commit 1's compile check, accepted as a departure) and (xli)(1) (commit 2: "in
    c1-compile-1's form ... allowed without a DEPARTURE line, labels c2-compile-<k>, up to six; a compile failure
    inside the declared paths is fixed and re-checked; a seventh is a stop to the session") [records].
  - Commit 2 closed with 4 compile checks and 1 development check unspent. They do not carry to 3a [records; S]
    (SP-26).
  - **Recommended (SP-20):** (xli)(1)'s form for 3a: labels `c3a-compile-<k>`, up to six, a command file listed and
    HASHCHECKed before use, 0 build warnings (92a, reading (o)), and a seventh is a stop to the session.
- **Step c timing.** A fail-then-pass taking is read as host timing under 90a. Both failing stops to the owner
  [records].

## 6. Session points [S] (recommendation, and the alternative not taken)

| # | Point | Recommended | Not taken |
|---|---|---|---|
| SP-1 | Where the walk gets the tree (A-1) | Declare `C/Syntax/FastCompiler.Parse.cs`. `ParseProgram` gains an optional trailing `mapResolutions` and a third named element, of an `internal` nested type, holding only the compact facts. The constructor deconstructs three names with `mapResolutions: true` in both branches. `ParseEvalCode` is unchanged and undeclared. **Reason** (restated at the fix): it walks `result.Tree`, as 74a's words "a typed walk from ParseResult.Tree" say, on the parse thread already taken | (a) **The walk in the constructor over the model's program node**: `SyntaxThread.OnParseThread(() => MapResolutions((ProgramNode)model.Scopes[0].Node, model))`, or the program's `FunctionFacts.Node`. Gains: no Parse.cs change, no tuple change, 11 declared paths (10 before A-14), and S-3 (b) back to a later cleanup. Costs: a second stack hop when the constructor's stack is below `ParseLimits.StackBytes`; and it reads 74a's "from ParseResult.Tree" as the same object reached through the model, a reading of an owner answer, so the owner's to take, not the session's. (b) A second parse in the constructor: twice the parse cost against step c's timing test, and two trees whose offsets must agree. (c) A Frontend member that gives the tree: against 74a's "No Frontend change", and not needed, so not offered |
| SP-2 | Where the walk runs (A-2) | Inside the `OnParseThread` lambda, after `Build`. Only compact facts leave Parse.cs. A walk throw crosses the hop with its type unchanged (A-2, read at the fix) | An iterative, explicit-stack walk in the constructor over the model's program node (A-1). It would not depend on the stack or need a hop, but it walks the tree reached through the model (SP-1 (a)'s reading of 74a) and replaces design-3a's recursive walk with a second design |
| SP-3 | Holder facts (A-3) | Four get-only fields on `FunctionParameterFacts`, copied in `MapFunctionFacts` (`EnvironmentOf` plus the holder set). The name is kept and the doc comments reworded | (a) A second map keyed the same way: a second miss and collision path. (b) Renaming the class: churn in every reader, no change in answers |
| SP-4 | Strict-first guard (A-4) | Keep the tests and restate the reason as semantic. Risk 1's map-coverage half is discharged by commit 2's runs, and its identifier-key half stays | Dropping the tests. They are redundant for `DirectEvalInParameters`, `DirectEvalInBody` and `CreatesArguments`, which are false for strict code (A-4, corrected at the fix). The cost is the loss of the ordering guard, and of the strict filter for any read of `DirectEvalOrWithWithin` alone, which holds whatever the strictness |
| SP-5 | Retention comments (A-5) | Reword FastCompiler L85-96 and L185-187, and ModelFacts L27-30, in 3a (comment only) | Leaving them to a later cleanup, which leaves untrue comments in files 3a changes |
| SP-6 | Route placement (A-6) | After VisitIdentifier L338-339, before L350; no field-initialiser case | An explicit `inMemberInitializer` test (dead: the library refuses at the parse) |
| SP-7 | R-3a-3 and RUN compiles (A-7) | Name RUN compiles in R-3a-3's eval-top-level clause (VisitIdentifier L369-372), which A-11 leaves standing; no prediction | Leaving R-3a-3's text at direct eval code and recording RUN compiles as a reading only. (Whether RUN compiles get their own goal is not a session alternative: it is Q-155-75's, option 2) |
| SP-8 | 3.4's reason (A-8) | Restate it as the library's records route; name 115a in 3.4 | Leaving the stale `IsRestrictedDeclaration` reason |
| SP-9 | `ParameterNamesContain` (A-9) | Delete it if 53b's test leaves it unread (ModelFacts, declared). Under A-14 the `None` alias kind takes its place at L805, so it is predicted unread | Keeping it unread (S-3's kind) |
| SP-10 | Key evidence (A-13) | Cite the two maps' runs. Keep risk 1 for identifier keys. No probe | A new key probe (a new step-d input is the owner's) |
| SP-11 | S-3 (a) and (b) | 3a deletes `ParserOptions`, its two presets, `parserOptions` and `CompileEvalRequestFor` (declared files, no behaviour; the compile check reads warnings) | A later cleanup commit, which would keep 3a's diff to its rows |
| SP-12 | S-3 (c), `CaptureDirectEvalPrivateNames`, S-4 inside the folder, SI-3 (b), and design-2's two commit-3 pointers (added at the fix) | Carried, not taken by 3a: `EvalOptions` and DirectEvalSupport L159-162 go to 3b or a later cleanup; `CaptureDirectEvalPrivateNames` goes to PN1's 3x commit or S-3's cleanup; ForLoopPreparation.cs L17 goes to a later cleanup; the two jump fallbacks go to the 3x commit that takes `TargetOf`, and Execute's three binding parameters with their `Capture*` helpers to the one that takes the Execute signature, or a later cleanup | (a) Declaring DirectEvalSupport.cs or ForLoopPreparation.cs in 3a for one line each. (b) Deleting `CaptureDirectEvalPrivateNames` alone in 3a (I-33's reading), which leaves the threaded `DirectEvalPrivateNames` unread and touches PN1's chain |
| SP-13 | SI-3 (a) | Reword FastCompiler L174-180 in note 2 section 4's words (comment only) | Leaving it to a later cleanup |
| SP-14 | FF1's forward reference (CR-10) | 3a keeps `HasUseStrictDirective` and records the reference as FF1's | 3a reading `FunctionFacts.IsStrict` for its own tests (it would mix in FF1) |
| SP-15 | 115a's forms on 3a's run-time paths | Recorded as a reading; no snippet or probe | Drafting such snippets now (a new step-d input is the owner's) |
| SP-16 | `ff2-arrow-destructured` at 3a | Predict it unmoved: no eval, no `with`, no `arguments` [inference] | Leaving it unpredicted |
| SP-17 | The retake after Q-155-7 | A new allow file at a new commit folder (116a's pattern), with these two rows and whatever the owner's dated text admits | Appending rows to the listed file after runs are seen (the owner's) |
| SP-18 | Filing the allow copy, and design-3a 8's folder | File the two data lines alone (`fce74394...`) at `b1/c3a/allow-prev.txt`, beside `b1/c3a/commit-id.txt`, listed before c3a-a. Read "`b1/c2/d`" as `b1/c2r/d` | Filing the draft with its "DRAFT" header |
| SP-19 | 3a's development expected file | A new path: 110a's rows with `ba-arrow-non-simple-after` EXPECT again, plus 3a's 51. 3b's 27 snippets run but have no rows (devcmp compares their outputs). It is listed before c3a-dev1. The five contested rows follow Q-155-74 | Including 3b's rows as DIAG (it would widen 3a's file with predictions design-3b owns) |
| SP-20 | Compile-check budget (section 5) | (xli)(1)'s form: `c3a-compile-<k>`, up to six, a seventh a stop to the session | One compile check only, folded into each development check's build |
| SP-21 | Staging 3a (the (xli) pattern) | RB-6b: the candidate per design-3a and this amendment, compile and development checks, and a read-only code review whose fixer may remake the dangling object, with no gated step. RB-6c: the allow file and the seven gated steps (stopping at d under 101a) | One stage from candidate to the steps, with no code review before the gated runs |
| SP-22 | Review of this amendment | Read-only lenses (anchors, carried items, predictions), a fixer and a verifier, before RB-6b. This text is hashed in `rb6a/MANIFEST.sha256` and filed with the design before mk-tree ((xli)(4)) | Going to RB-6b on the readers' word alone |
| SP-23 (added at the fix) | design-3a's three program-scope statements (A-11): 3.3's program-scope paragraph, 3.5 item 2's "at program scope ... none", and R-3a-3's program-scope clause | **Suspend** them until Q-155-74 is answered: nothing that rests on them is used, and RB-6b's M2 and M4 code at program scope waits on Q-155-74. R-3a-3's eval-top-level clause stays in force (A-7) | Keeping design-3a's statements in force, with the contradicting code (VisitIdentifier L426, L478-521) recorded only. RB-6b would then write program-scope code on a premise the code contradicts |
| SP-24 (added at the fix) | The naming collision (1.1) | Write 114a's sweep item as **114a-M4** everywhere in this text, and keep design-3a's M4 as its own | Leaving both as "M4" and saying which is meant at each use, which leaves the risk of misreading 114a's residual as design-3a's mechanism |
| SP-25 (added at the fix) | 53b's alias answer at lowering time (A-14) | A per-declaration fact, computed in the lambda by 59b's walk and kept as two more fields of the FF2 class (kind and holder offset). `AppendAnnexBOuterBindingAssignments` takes a required declaration parameter from all four callers, so `C/Statements/FastCompiler.VisitSwitchStatement.cs` is declared for its one call (L423). The copy-out is the one place the alias kind is read, holders included | (a) A separate map keyed by the declaration's offset: a second miss and collision path for keys the FF2 map already holds (SP-3's reason). (b) An optional declaration parameter with VisitSwitchStatement.cs undeclared: the switch-case path would keep the base's test, giving two rules for one copy-out and leaving `ParameterNamesContain` read. (c) Not offered as a session option: keeping `ParameterNamesContain` for item 4's null case, with `Arguments` and `Var`/`Function` both keeping the base copy-out. That keeps the compiler's own test where 53b reads the model's answer, so it would be the owner's |
| SP-26 (added at the fix) | Commit 2's unspent checks (section 5) | They do not carry to 3a: 3a's budget is its own (SP-20) | Carrying commit 2's 4 compile checks and 1 development check into 3a's budget, which would mix two commits' budgets with no answer or ruling that allows it |

## 7. Owner-reserved points, drafted from NEXT_Q Q-155-74 (nothing asked or decided)

These are numbered in the order recommended for asking. Q-155-74 and Q-155-75 go together, before RB-6b. Q-155-76
and Q-155-77 may wait for 3b's reconciliation. NEXT_Q stays **Q-155-74** until the session asks.

### Q-155-74: design-3a's seven failed commit-2 inferences (with I-38)

- **Seen** [records; code]:
  - `b1/c2r/d` and `$REF/d` print other answers than design-3a inferred for commit 2, for 3a-10, -21, -38, -41, -44,
    -48 and -49 (table 4.3). All seven equal `$REF`, so commit 2 moved none.
  - VisitIdentifier L426 materialises a program's own top-level `arguments` (A-11), against design-3a 3.3 / 3.5 item
    2 / R-3a-3. That explains 3a-10 and 3a-21's second field.
  - Six of the seven are EXPECT rows; 3a-49 is DIAG. For five of them (all but 3a-44, whose designed move to
    `number|function` stands) 3a's development check reads a value equal to a disproved commit-2 inference.
  - Readers: I-38, I-39, and predictions section 7.
- **Why it is the owner's:** these are readings made after runs were seen, of the kind 110a answered.
- **Question** (as it would be asked): "design-3a inferred on paper what commit 2 prints for its 51 snippets. For
  seven (3a-10, -21, -38, -41, -44, -48, -49) the reference and commit 2 printed something else; commit 2 moved none.
  For 3a-10 and 3a-21 the code explains it: a script's own top-level `arguments` gets an arguments object
  (VisitIdentifier.cs L426), against design-3a's premise for holders at program scope. Six of the seven are EXPECT
  rows. For five of them (all but 3a-44, whose designed move to number|function stands) the development check reads
  a value equal to a disproved commit-2 inference. Before 3a's first development check, how should 3a's predictions
  for them be set?"
- **Options:**
  1. **"Dated re-derivation first (Recommended)"**
     - A second dated amendment to design-3a, reviewed (lenses, fixer, verifier) and hashed before 3a's mk-tree:
       - records the seven as failed paper inferences of design-3a's commit-2 column (110a's pattern);
       - re-traces 3.3's program-scope paragraph, 3.5 item 2 and R-3a-3 with VisitIdentifier L426, and 3.3's
         premise for 3a-48 and 3a-49;
       - re-derives each 3a answer.
     - 3a's development expected file, at a new path, takes the re-derived values. `snippets-3a/expected.tsv` stays
       unedited.
     - Step d is unchanged: under 101a every snippet move stops, and Q-155-7 carries it. The allow file is unchanged.
     - *Costs:* one paper stage before RB-6b. The new predictions are made with the runs in view, which choosing this
       option accepts. If the re-trace changes M2 or M4 at program scope, it re-reviews those mechanisms.
  2. **"DIAG for 3a's development checks"**
     - A dated text and a corrected expected file at a new path mark the five EXPECT rows DIAG (recorded only) for
       3a's development checks, with no re-derivation. Step d still stops on any move.
     - *Costs:* the development checks stop checking five M2/M4 shapes. 3a's answer for them is first seen at step
       d, and R-3a-3 keeps a premise the code contradicts.
  3. **"Keep design-3a as written"**
     - The development check reads the five at design-3a's value. A row 3a leaves at the base answer is NOT CLEAN;
       after three checks it is Q-155-39.
     - *Costs:* likely spends development checks, and the case returns to the owner anyway.
- **Blocks:**
  - 3a's development expected file (SP-19) and c3a-dev1.
  - Under option 1, also 3a's mk-tree, if the re-trace changes the design ((xli)(4)).
  - **RB-6b's M2 and M4 code at program scope** (3.3's program-scope paragraph, 3.5 item 2, R-3a-3's program-scope
    clause), which A-11 suspends (SP-23).
  - It does not block RB-6b's code for M1, M3 or M5, or M2 and M4 inside functions and arrows, on paper.

### Q-155-75: where 114a-M4 goes, now that no commit-3 design takes the parse goal

- **Seen** [records; code]:
  - 114a: "M4 recorded as a residual for commit 3's design (which takes the parse goal)".
  - 114a's not-taken options include **"Parse with their own goal"** [records: answer 114a, "Not taken: "Parse with
    their own goal"; "Private-name list only"; "Admit the moves""].
  - design-3a's rows take no parse goal (2), and RB-2c's design-3b names none (CR-01).
  - At R1, FastCompiler.cs L192-204, a 3a file, parses every compile under the eval flag with the Eval goal, ahead of
    `options.IsModule`.
  - Reach: `usage-from-eval.js` only, with no gated input. SI-4 (the code cache's goal mix, `RT/JSCode.cs` L49-58) is
    recorded beside it.
  - Readers: I-35 (owner-reserved) and CR-01 (session, unless 114a is read narrowly).
- **Why it is the owner's:** how 114a's "commit 3's design (which takes the parse goal)" is read, when no commit-3
  design takes it.
- **Question:** "Answer 114a recorded M4 (a module body compiled while eval code runs is parsed with the Eval goal,
  so the module-only refusals the deleted check made are not made) as a residual 'for commit 3's design (which takes
  the parse goal)'. Neither 3a's design nor 3b's takes the parse goal, though the line is in a file 3a changes
  (FastCompiler.cs L192-204). No gated input reaches it. Where should M4 go?"
- **Options:**
  1. **"Record in 3a, assign to the goal's commit (Recommended)"**
     - 3a's amendment names M4, with SI-4 beside it, its anchors and its reach, as carried and not taken by 3a.
     - Both go to the first 3x commit whose rows read the compile's goal. 3b's reconciliation states whether that is
       3b.
     - No goal change in 3a.
     - *Costs:* M4 stays open past 3a, with no gated input reaching it.
  2. **"Fix the goal in 3a"**
     - 3a parses a module body with the Module goal even under the eval flag (FastCompiler.cs L202-204), with a paper
       scan and predictions by row before mk-tree.
     - *How it differs from 114a's not-taken "Parse with their own goal":* that option was offered for commit 2, at
       114a's time. This one is a change in 3a's design, with predictions by row against commit 2's records, and it
       is limited to the module body (114a-M4). It is close to the option 114a did not take, which is one more reason
       the choice is the owner's.
     - *Costs:* a parse-outcome change outside 3a's rows; new predictions and possibly allow rows; another review.
  3. **"Outside the commit-3 series"**
     - M4 and SI-4 are recorded for later work after SJL-15.5.
     - *Costs:* reads 114a narrowly, and M4 stays a known residual for longer.
- **Blocks:** nothing of 3a under option 1. Under option 2, 3a's design and mk-tree. Ask with Q-155-74.

### Q-155-76: design-3b's 3a column for 3b-10, and c3b3-09's open fields at 3a

- **Seen** [records]:
  - c2r/d L318 and `$REF` print `6:function:true:function:function` for `3b-10-alias-update-delete-under-function-eval`.
  - design-3b's "3a (previous)" column reads `5:number:false:number:number` ("inference (B-1c2s review CS4: 3a and
    c3b3)").
  - design-3a names no mechanism for `f++` or `delete f` of a Script alias in a function whose own eval declares `var
    f`.
  - `c3b3-09-alias-read-in-later-eval-diag` printed `2:2:1` at c2r and `$REF`, with design-3b's fields 2 and 3
    unpredicted (R-3b-12). This text leaves those two fields **unpredicted at 3a** (4.3); field 1, design-3b's
    control, is predicted unmoved.
  - Reader: predictions O-2.
- **Why it is the owner's:** a reading made after runs were seen, and it would set 3a's prediction for a 3b snippet:
  3b-10's whole answer, and c3b3-09's fields 2 and 3.
- **Question:** "design-3b's column for what snippet 3b-10 prints at 3a (5:number:false:number:number) is contradicted
  by what the reference and commit 2 printed (6:function:true:function:function). design-3a has no mechanism that
  reaches the snippet. Snippet c3b3-09's last two fields (2:1 observed) were left unpredicted by 3b's design. How
  should 3b-10, and c3b3-09's last two fields, be read at 3a and in 3b's design?"
- **Options:**
  1. **"Failed 3b inference; unmoved at 3a (Recommended)"**
     - Recorded as a failed inference of design-3b's base reading. At 3a, 3b-10 is predicted unmoved at commit 2's
       answer, with no row. `c3b3-09`'s fields 2 and 3 stay unpredicted at 3a (4.3).
     - 3b's reconciliation re-derives its column, `c3b3-09`'s fields with it.
     - *Costs:* a reading after a run was seen stands as 3a's prediction for 3b-10. A move at 3a still stops at d.
  2. **"Unpredicted at 3a"**
     - No 3a statement for 3b-10 or for c3b3-09's fields 2 and 3. A move stops at d anyway, and 3b's reconciliation
       handles it.
     - *Costs:* 3a's step-d count holds one unpredicted snippet and two unpredicted fields.
  3. **"design-3b's column as 3a's prediction"**
     - An away move is predicted at 3a for 3b-10; c3b3-09's fields 2 and 3 stay unpredicted.
     - *Costs:* contradicts design-3a, which has no mechanism that reaches it.
- **Blocks:** nothing of 3a's checks (3b's snippets carry no rows in 3a's expected file, SP-19). It blocks 3b's
  reconciliation.

### Q-155-77: the five stale SyntaxValidation mentions outside the compiler folder

- **Seen** [code; records]:
  - These comments name `SyntaxValidation`, which commit 2 deleted:
    `Broiler.JS/Broiler.JavaScript.Ast/AstVariableDeclaration.cs` L20,
    `Broiler.JS/Broiler.JavaScript.Ast/AstMapVisitor.cs` L24,
    `Broiler.JS/Broiler.JavaScript.Parser/Bridge/BridgeTokens.cs` L29,
    `Broiler.JS/Broiler.JavaScript.Portable.Compiler/PortableCompiler.cs` L18 and
    `Broiler.JS/Broiler.JavaScript.Integration.Tests/Issue695Tests.cs` L33 [code, re-read at the fix: `git grep`].
  - (xlii) S-4: "go to commit 3 or a later cleanup".
  - 77a and 103a: "no change outside the compiler folder now".
  - Readers: I-37, CR-06.
- **Why it is the owner's:** a change outside the compiler folder.
- **Question:** "Five comments outside the compiler folder (Ast, Parser bridge, Portable compiler, one integration
  test) still name SyntaxValidation, which commit 2 deleted. Answers 77a and 103a keep 3a inside the compiler folder.
  When may these comments be corrected?"
- **Options:**
  1. **"A later comment-only cleanup, asked then (Recommended)"**
     - 3a and 3b leave them, and 3a's carried list names them.
     - A comment-only cleanup after the commit-3 series is proposed with its own design and checks.
     - *Costs:* the stale comments remain through the 3x commits.
  2. **"In 3b, comment only"**
     - 3b's paths are widened to the five files, comment only.
     - *Costs:* takes 3b outside the compiler folder for text.
  3. **"Leave them"**
     - Recorded as history.
     - *Costs:* comments that mislead readers of the code.
- **Blocks:** nothing of 3a or 3b's checks.

## 8. What this text does not do

- It does not edit `design-3a.md`, `code-map-3a.md`, `snippets-3a/*` or `allow-prev-3a.draft.tsv`. It does not file an
  allow file, write a development expected file, or list anything in a cont list [S].
- It does not re-derive any snippet prediction that a recorded run has contradicted (Q-155-74), and it does not answer
  any Q-155 [S].
- It proposes no change outside the compiler folder, no rule or frozen-file change, and no change to what a step
  compares [S].
- It does not edit the three readers. Where it corrects them (I-03 on the model's program node, A-1;
  `predictions-vs-commit2.md` L425-426 on `c3b3-09`, 4.3), this text governs [S].

## 9. Fix record (RB-6a fixer, 2026-12-14)

The review had two read-only lenses: **CS** (code soundness) and **AP** (answers and predictions). It found 1
blocking, 7 should-fix and 9 nit findings. Each was checked against the files at R1 (`c1874347`, read-only git with
`GIT_OPTIONAL_LOCKS=0`) and against the records. **All 17 hold, and all were fixed.** No owner-reserved point was
decided. The pre-fix text is `rb6a/pre-fix/design-3a-amendment-2026-12-14.md` (`e6049b0f...`). The draft allow file
`rb6a/allow-prev-3a.tsv` (`e0d478c3...`) is **unchanged**: no finding bears on its rows, and the AP lens checked
them byte for byte.

| # | Lens, severity | Finding (short) | Checked against | Outcome | Where changed |
|---|---|---|---|---|---|
| F-1 | CS, blocking | 53b's alias kind is not among the kept facts, so item 4 needs an undeclared map | design-3a 3.2, 3.5 items 3-4; FastCompiler.cs L202-207, L776-849; ModelFacts L27-30, L233-302; `git grep` of the copy-out's callers (FastCompiler.cs L658, L735, L767; VisitSwitchStatement.cs L423) | **fixed**. New A-14: a per-declaration alias kind and holder offset, computed in the lambda by 59b's walk and kept as two more fields of the FF2 class. The copy-out takes the declaration from all four callers, so VisitSwitchStatement.cs is declared (3.2's twelfth path). TryGetCreatedArguments finds the holder from the holder offset, checked against `scope.Top.Function`. SP-25 records the alternatives; keeping `ParameterNamesContain` is drafted as not a session option (53b). The fixer found the fourth caller; the switch path's hoisting is left [inference] for RB-6b's review | 1.1; A-1; A-3; A-9; A-14; 2.4; 3.2; SP-9; SP-25 |
| F-2 | CS, should-fix | A-1's "the model has no member that gives the tree" is false | SemanticModel.cs L259-263, L268-275; DeclarationsWalk L572, L1346; PublicAPI L63, L144 | **fixed**. A-1 corrected, and the pre-fix claim (with I-03's) recorded as wrong. SP-1 keeps Parse.cs, now justified by 74a's "a typed walk from ParseResult.Tree" and by the stack. The model route is SP-1's not-taken (a), with its gains and costs. Taking it would read 74a differently, which is the owner's. SP-2's not-taken was rewritten | A-1; SP-1; SP-2 |
| F-3 | CS, should-fix | A-4: `DirectEvalInBody` is never true for a strict function's own eval | DeclarationsWalk L611-614; SemanticModel.cs L1456-1462, L1468-1480 | **fixed**. The reason is restated: redundant for the three sloppy-only facts; kept as an ordering guard and for `DirectEvalOrWithWithin` alone. Keeping the tests stays recommended | A-4; SP-4 |
| F-4 | CS, should-fix | SI-4's reason rests on R-3a-3, which A-11 suspends; SP-7 does not say which clause it widens | VisitIdentifier.cs L369-372, L426, L478-521 | **fixed**. The SI-4 row's reason is marked suspended with A-11 [inference, waits on Q-155-74]; its placement rests on 77a. A-7 and SP-7 now widen R-3a-3's eval-top-level clause only | 3.1 SI-4 row; A-7; SP-7; 2.4 |
| F-5 | CS, nit | A-2's open risk can be closed, and `RunOnFreshStack` is not in X/ | CompilationStack.cs L183-190, L194, L276, L322, L347-352; SyntaxThread.cs L33-36 | **fixed**. The risk is closed by that reading, with the path in full | A-2; SP-2 |
| F-6 | CS, nit | The tuple change omits the third element's type and accessibility, and the constructor's deconstruction | Parse.cs L32; FastCompiler.cs L202-204; DirectEvalSupport.cs L640 | **fixed**. The type is an `internal` nested class (CS0050 avoided); L202-204 becomes a three-name deconstruction with `mapResolutions: true` in both branches (CS8132); ParseEvalCode is unaffected | A-1; SP-1; 3.2 |
| F-7 | CS, nit | S-3 (a) misses the comment at L114-115; the CreateFunction row misses L344-385 | FastCompiler.cs L114-129; CreateFunction.cs L344-385 | **fixed** | 3.1 S-3 (a) row; 3.2 |
| F-8 | CS, nit | design-2's two commit-3 pointers are not recorded | design-2.md L103-107, L195-200 | **fixed**: two rows, not taken by 3a, no code change | 3.1; SP-12 |
| F-9 | CS, nit | Q-155-75's Seen omits 114a's not-taken "Parse with their own goal" | records L1023 | **fixed**. Added, with how option 2 differs (3a's design, module body only, predictions by row against commit 2's records) | Q-155-75 |
| F-10 | CS, nit | The `CaptureDirectEvalPrivateNames` row misstates the field's readers | FastFunctionScope L427; CreateClass L393; CreateFunction L120; VisitCallExpression L764-777 | **fixed**: "without a consumer (read only to be threaded onward)" | 3.1 |
| F-11 | AP, should-fix | 4.3 predicts c3b3-09 unmoved, though its fields 2 and 3 were never predicted | design-3b R-3b-12 (L449, L536); predictions L425-426 | **fixed**. Field 1 is predicted unmoved (design-3b's pre-run control); fields 2 and 3 are unpredicted at 3a and named in Q-155-76 (title, Seen, question, options). The 25 others keep their prediction | 4.3; 4.1 step d; Q-155-76; 8 |
| F-12 | AP, should-fix | Q-155-74 says "Five of the seven are EXPECT rows"; it is six | `snippets-3a/expected.tsv` (`b7dcf920...`) | **fixed** in Seen and in the question. 4.3's sentence is now explicit about the five of the six | Q-155-74; 4.3 |
| F-13 | AP, should-fix | [S] points without an SP row (A-11, the naming, the carry-over); Q-155-74's Blocks silent on program-scope M2/M4 | 1.1 L36; section 6 | **fixed**: SP-23 (suspend; alternative: keep in force), SP-24 (the naming), SP-26 (the carry-over). Q-155-74's Blocks and A-11 now say that RB-6b's M2/M4 code at program scope waits on it | A-11; 1.1; 5; 6; Q-155-74; 2.4 |
| F-14 | AP, should-fix | A-7's "no gated input reaches it" over-reads the records | design-2 amendment L157-158; scan m1-m2 2.2 | **fixed**. The claim is narrowed: step e has no RUN compile [records]; steps a to d have c2-dev1 for 114a's shapes only; steps a and d are not scanned for a holder in a RUN compile [inference] | A-7 |
| F-15 | AP, nit | SP-7's not-taken is an owner option (Q-155-75 option 2) | Q-155-75 | **fixed**. The session alternative is "leave R-3a-3 at direct eval code and record RUN compiles as a reading"; the goal change is noted as Q-155-75's | SP-7 |
| F-16 | AP, nit | Wrong cross-references and short paths: "(3.4)", "section 4.4", "(`X/`)", the S-4 paths | section headings; `git grep` | **fixed**. 3.2 and 4.3; the CompilationStack path in full; the five S-4 paths and CHANGELOG from `Broiler.JS/` | 1.3; A-11; A-2; 3.1; Q-155-77 |
| F-17 | AP, nit | Step d's `stop=58` rests on two owner-reserved outcomes, unnamed | 4.3; predictions section 8 | **fixed**. One sentence names Q-155-74 and Q-155-76 and gives `stop=70` under design-3a's written values for the six | 4.1 |

**Not changed** [S]:
- design-3a.md, the readers, code-map-3a, snippets-3a and the RB-2b draft allow file.
- `allow-prev-3a.tsv` (`e0d478c3...`).
- NEXT_Q stays **Q-155-74**. Q-155-74 to Q-155-77 stay drafted, never asked.

## 10. Fix round 2 (RB-6a2, 2026-12-14; appended, dated)

### 10.1 What this round is

- **Written 2026-12-14** at stage RB-6a2, paper only (the brief's stamp 13:50:00Z). Nothing was built, launched,
  committed, pushed or fetched; no dotnet, node or v13 script ran. Read-only `git show`/`git ls-tree` with
  `GIT_OPTIONAL_LOCKS=0` on `/home/user/js-sjl155` at R1, printed to the terminal only [S].
- **The text before this round** is kept at `rb6a/pre-fix-2/design-3a-amendment-2026-12-14.md` (`a7f7e77b...`,
  byte-equal to the RB-6a stage text). Sections 1 to 9 above are that text, **changed in place only in A-14** (10.2).
  Everything else this round records is in this section. Where this section and sections 1 to 9 differ, this section
  governs.
- **What binds it**: ruling (xlix) (V-1 to V-3 "taken as recommended"; SP-1 to SP-26 taken), and answers 117a to 120a
  (10.3). The second dated amendment `rb6a/design-3a-amendment-2026-12-14-117a.md` (written at this stage) carries
  117a's re-trace and re-derivation [records].
- **Not yet reviewed**: RB-6a2's review (lenses, fixer, verifier) reads this round with the second amendment; both are
  hashed in `rb6a/MANIFEST.sha256` before RB-6b [S].

### 10.2 The A-14 text corrections under (xlix) V-1, V-2 and V-3 (in place)

(xlix): "V-1: None skips only for a non-generator, non-async declaration; a generator or async one (reachable only
through CreateSwitchFunctionInitializer) keeps the base's copy-out. V-2: BlockFunctionAlias with holder offset -1 keeps
the base's copy-out (L821-847). V-3: the switch-hoisting inference narrowed as the verifier gives it, confirmed at
RB-6b's review." [records]

| # | Ruling | Where in A-14 | Change | Checked against |
|---|---|---|---|---|
| R2-1 | (xlix) V-1 | "One place for 53b's read", the `None` line | Split into two lines. `None` for a plain declaration skips, in place of `ParameterNamesContain` (L805), as before. `None` for a generator or async declaration keeps the base's copy-out, L805's test included; reachable only through `CreateSwitchFunctionInitializer` (VisitSwitchStatement.cs L410-424, from L104-113), which has no Generator/Async gate, while the other three callers gate (FastCompiler.cs L657, L734, L766); the base example and its answer (`function`, not `object`) are stated | VisitSwitchStatement.cs L100-116, L405-426; FastCompiler.cs L650-660, L730-737, L762-769 [code, re-read]; `F/SemanticModel.cs` L583-597 as design-3a 3.2 cites it |
| R2-2 | (xlix) V-2 | the same list, a new line after the holder line | `BlockFunctionAlias` with holder offset -1 (program or eval code top level, `scope.Top.Function` null) keeps the base's copy-out, L821-847; 53b's test replaces L803 only where a function is being compiled | FastCompiler.cs L776-849 [code, re-read] |
| R2-3 | (xlix) V-3 | the closing [inference] on switch hoisting | Replaced by a bullet: the switch path makes only a switch-scoped binding (or the eval root's), L41-72; the function-scope var comes from the bridge's `AnnexBFunctionNames` (BridgeScopes.cs L27-32, L199-206) through VisitBlock L31-49, which item 3 already changes; 3.2's "nothing else" for VisitSwitchStatement.cs holds. Left open for RB-6b's review: whether BridgeScopes counts a case block as a nested block | VisitSwitchStatement.cs L38-74 [code, re-read]; BridgeScopes.cs L188-221 [code, re-read]; the RB-6a verifier's V-3 |

**A consequence of R2-1 for SP-9 and A-9** [S]: on the generator/async path the base's copy-out reads
`ParameterNamesContain` (L805). So it is **predicted read**, not unread, and under A-9 and SP-9 ("deleted if unread";
(xlix): "ParameterNamesContain deleted if unread") it is **kept**. SP-9's sentence "Under A-14 the `None` alias kind
takes its place at L805, so it is predicted unread" is superseded: the plain `None` line takes its place for plain
declarations only. **A-9's change sentence** "53b's test replaces the condition at L803 and the test at L805" is
superseded in the same way (fix round 3): it reads "53b's test replaces the condition at L803 and the test at L805 only
for a plain (non-generator, non-async) declaration (V-1) and only where a function is being compiled,
`scope.Top.Function` not null (V-2); a generator or async declaration of kind `None` and a `BlockFunctionAlias` with
holder offset -1 keep the base's copy-out, as A-14 states". No path or answer changes: ModelFacts stays declared (A-3), and VisitSwitchStatement.cs stays at one
argument (3.2).

### 10.3 Answers 117a to 120a (Q-155-74 to Q-155-77, asked together 2026-12-14T13:38:20Z), verbatim [records]

- "117a (Q-155-74). "Re-derive on paper first (Recommended)": a second dated amendment to design-3a, reviewed (lenses,
  fixer, verifier) and hashed before mk-tree, records the seven (3a-10, -21, -38, -41, -44, -48, -49) as failed paper
  inferences (110a's pattern), re-traces 3.3's program-scope paragraph, 3.5 item 2 and R-3a-3 against VisitIdentifier
  L426 (and 3.3's premise for 3a-48 and -49), and re-derives each 3a answer; the development expected file at a new
  path takes the re-derived values; snippets-3a/expected.tsv is not edited; step d and the allow file unchanged. Not
  taken: "Mark them diagnostic only"; "Keep the design as written"."
- "118a (Q-155-75). "Record in 3a, fix later (Recommended)": 3a's amendment names 114a-M4, with SI-4 beside it
  (anchors, reach), as carried and not taken by 3a; both go to the first 3x commit whose rows read the compile's goal;
  3b's reconciliation states whether that is 3b; no goal change in 3a. Not taken: "Fix the goal in 3a"; "After
  SJL-15.5"."
- "119a (Q-155-76). "Failed guess; unmoved at 3a (Recommended)": design-3b's '3a (previous)' column for 3b-10 recorded
  as a failed inference; at 3a, 3b-10 predicted unmoved at commit 2's answer with no row; c3b3-09's fields 2 and 3 stay
  unpredicted; 3b's reconciliation re-derives its column with c3b3-09's fields. Not taken: "Leave unpredicted at 3a";
  "Use design-3b's column"."
- "120a (Q-155-77). "Later cleanup, asked then (Recommended)": the five comments outside the compiler folder naming
  SyntaxValidation stay through 3a and 3b; 3a's carried list names them; a comment-only cleanup after the commit-3
  series is proposed with its own design and checks. Not taken: "In 3b, comments only"; "Leave them"."
- **NEXT_Q = Q-155-78** (section 7's "NEXT_Q stays Q-155-74" and section 9's last line are superseded). Section 7's
  four drafts stand as the questions' record; they are no longer open.

### 10.4 Under 117a: what the second amendment changes here, and SP-23 lifted

- The second amendment, `rb6a/design-3a-amendment-2026-12-14-117a.md` (written at this stage; its hash is in
  `rb6a/MANIFEST.sha256`), records the seven as failed paper inferences, re-traces design-3a's program-scope
  statements, 3.5 item 2, R-3a-3 and 3.3's premise for 3a-48/49, re-derives each 3a answer, and lists the development
  expected file `rb6a/snippets-3a-expected-117a.tsv` (51 rows; five EXPECT values and 3a-49's DIAG value changed).
- **SP-23's suspension is lifted** under (xlix) now that 117a is answered: design-3a's three program-scope statements
  are replaced by the second amendment's 4.3, as the session rules its SP-28 (marked for the review), once that text
  is reviewed and hashed (117a); they are no longer suspended. **A-11**'s "This text does not re-trace those paragraphs" and its
  "until the owner answers ... nothing that rests on them is used" are superseded by that re-trace; A-11's code reading
  (L426, L478-521) stands. 2.4's M2 and M4 lines ("suspended ... waits on Q-155-74") and Q-155-74's "Blocks" now read:
  **RB-6b's M2 and M4 code at program scope follows the second amendment's 4.3**, once that text is reviewed and
  hashed (117a). The second amendment's SP-28 (the program-scope outer) is marked for the review [S].
- **4.3** ("Re-deriving them is a reading made after the runs were seen, so it is owner-reserved") is answered by 117a;
  the six are re-derived **unmoved** at commit 2's answers, and 3a-44's designed move stands (now from
  `undefined|undefined`).
- **4.1, step d**: the line's assumption "the six snippets of 4.3 ... stay at their c2r answers (Q-155-74)" is now the
  prediction; `stop=58 note=156 rows=111716 rc=10` stands if exactly the 29 designed moves are made, and the `stop=70`
  alternative no longer applies. 3b-10 and c3b3-09 follow 119a (10.6).
- **Section 5 and SP-19**: "Its rows for 3a-10, -21, -38, -41 and -48 wait on Q-155-74" is superseded: 3a's 51 rows of
  SP-19's development expected file are those of `rb6a/snippets-3a-expected-117a.tsv`.
- **The SI-4 row's suspended reason** (3.1) is restated by the second amendment's 4.6 [inference]: under its rule, 3a's
  program-scope outer never depends on the L426 binding, which exists only under the Script goal. The placement rests
  on 77a and 118a.
- **The allow file** `rb6a/allow-prev-3a.tsv` (`e0d478c3...`) is unchanged (117a: "step d and the allow file
  unchanged"); no re-derivation touches its two rows.

### 10.5 Under 118a: the carried list (3.1), 114a-M4 and SI-4

| Item (source) | At R1 (anchors) | Reach | Placement (118a) | 3a's code change |
|---|---|---|---|---|
| **114a-M4**: a module body compiled while eval code runs is parsed with the Eval goal, so the module-only refusals of the deleted call are not made (sweep item 6; 114a) | `C/FastCompiler.cs` L192-204: `ParseGoal.Eval` chosen at L202-203 whenever `isDirectEvalCompilation && context != null`, ahead of `options.IsModule`; 114a's empty defaults at L181, L199-200; Parse.cs L41 maps it to `BridgeGoal.Eval` [code; A-7] | `test/language/expressions/dynamic-import/usage-from-eval.js` only; no gated input [records: design-2 amendment 3.3] | **carried, not taken by 3a**; to the first 3x commit whose rows read the compile's goal; 3b's reconciliation states whether that is 3b | **none**: no goal change in 3a |
| **SI-4** (beside it): the code cache's goal mix ((xliii)(2), (xliv)(4)) | `RT/JSCode.cs` L49-58: the key is options, location, args and code, with no goal [code; I-36, CR-09] | the records name none: (xliii)(2) records "the code cache keyed without the goal" as a further M1 reach and (xliv)(4) "a recorded reading only", with no file, population or gated input; not measured here (fix round 3); outside the compiler folder | **carried, not taken by 3a**, with 114a-M4 to the same commit | none |

This supersedes the 114a-M4 and SI-4 rows' "owner-reserved (Q-155-75)" placements in 3.1 and Q-155-75's open status.

### 10.6 Under 119a: 3b-10 and c3b3-09 at 3a

- **design-3b's "3a (previous)" column for `3b-10-alias-update-delete-under-function-eval`**
  (`5:number:false:number:number`, "inference (B-1c2s review CS4: 3a and c3b3)") is recorded as a **failed inference**:
  c2r/d L318 and `$REF` print `6:function:true:function:function` [records].
- **At 3a, 3b-10 is predicted unmoved at commit 2's answer**, `6:function:true:function:function`, **with no row**
  (no allow row, and no row in 3a's development expected file: SP-19 gives 3b's snippets none) [records: 119a].
- **`c3b3-09-alias-read-in-later-eval-diag`**: field 1 (design-3b's control) predicted unmoved, as 4.3; **fields 2 and 3
  stay unpredicted** at 3a (c2r `2:2:1`) [records: 119a].
- 3b's reconciliation re-derives design-3b's column, with c3b3-09's fields [records: 119a].

### 10.7 Under 120a: the five comments outside the compiler folder (carried list)

| Item | At R1 | Placement (120a) | 3a's code change |
|---|---|---|---|
| **S-4, outside the compiler folder**: five comments naming `SyntaxValidation`, which commit 2 deleted | `Broiler.JS/Broiler.JavaScript.Ast/AstVariableDeclaration.cs` L20; `Broiler.JS/Broiler.JavaScript.Ast/AstMapVisitor.cs` L24; `Broiler.JS/Broiler.JavaScript.Parser/Bridge/BridgeTokens.cs` L29; `Broiler.JS/Broiler.JavaScript.Portable.Compiler/PortableCompiler.cs` L18; `Broiler.JS/Broiler.JavaScript.Integration.Tests/Issue695Tests.cs` L33 (`Broiler.JS/CHANGELOG.md` L1137 is history) [code; I-37, CR-06] | **stay through 3a and 3b**; a comment-only cleanup after the commit-3 series is proposed then, with its own design and checks | none |

This supersedes 3.1's S-4 (outside) row's "later, if the owner allows (Q-155-77)".

### 10.8 Change record (each change of this round)

| # | Change | Where | Basis |
|---|---|---|---|
| R2-0 | The RB-6a text kept as `pre-fix-2/design-3a-amendment-2026-12-14.md` (`a7f7e77b...`) before any change | `rb6a/pre-fix-2/` | the brief |
| R2-1 | A-14: `None` split by plain against generator/async; the latter keeps the base's copy-out | A-14 (in place) | (xlix) V-1 |
| R2-2 | A-14: a line for `BlockFunctionAlias` with holder offset -1, the base's copy-out (L821-847) | A-14 (in place) | (xlix) V-2 |
| R2-3 | A-14: the switch-hoisting [inference] narrowed to a [code] reading, with one point left for RB-6b's review | A-14 (in place) | (xlix) V-3 |
| R2-4 | SP-9's prediction: `ParameterNamesContain` read on the generator/async path, so kept | 10.2 | R2-1; (xlix) SP-9 |
| R2-5 | 117a-120a recorded verbatim; NEXT_Q = Q-155-78 | 10.3 | records |
| R2-6 | SP-23 and A-11 lifted; 2.4, 4.1 (step d), 4.3, section 5, SP-19 and the SI-4 reason read with the second amendment | 10.4 | 117a; the second amendment |
| R2-7 | 114a-M4 and SI-4 carried, not taken by 3a | 10.5 | 118a |
| R2-8 | 3b-10 a failed design-3b inference, unmoved at 3a, no row; c3b3-09 fields 2-3 unpredicted | 10.6 | 119a |
| R2-9 | The five comments in the carried list | 10.7 | 120a |

**Not changed in this round**: sections 1 to 9 outside A-14; `design-3a.md`, `code-map-3a.md`, `facts-3a.md`,
`snippets-3a/*` (including `expected.tsv`), the readers; `allow-prev-3a.tsv` (`e0d478c3...`). No owner-reserved point
is decided; the second amendment's section 11 drafts Q-155-78 to Q-155-81.

## 11. Fix round 3 (RB-6a2 fixer, 2026-12-14; appended, dated)

- **Written** 2026-12-14 by RB-6a2's fixer (`date -u` 14:16:47Z at its first write), paper only. Nothing was built,
  launched, committed, pushed or fetched, and no dotnet, node or v13 script ran. The only git use was read-only, with
  `GIT_OPTIONAL_LOCKS=0`, printed to the terminal [S].
- **The text before this round** (the fix-round-2 text, `294854f9...`) is kept at
  `rb6a/pre-fix-3/design-3a-amendment-2026-12-14.md`. This round changes **section 10 only, in place** (10.2, 10.4,
  10.5), and appends this section. Sections 1 to 9 are unchanged. Where this section and section 10 differ, this
  section governs.
- The second amendment's fixes from the same review are recorded in its section 13.

| # | Finding (lens) | Held? (checked against) | Change | Where |
|---|---|---|---|---|
| R3-1 | A-9's change sentence (L286) still reads unqualified after V-1/V-2; 10.2 superseded only SP-9's sentence (code-and-mechanism, nit) | Held: A-9 L286 "53b's test replaces the condition at L803 and the test at L805"; A-14's R2-1/R2-2 lines limit it to plain declarations and to `scope.Top.Function` not null | A-9's sentence added to 10.2's superseded list, qualified as A-14 states it | 10.2 |
| R3-2 | 10.4 lifts SP-23 "now that the second amendment is written", though the replacement (4.3, SP-28) is not yet ruled, reviewed or hashed (answers-and-files, nit) | Held: (xlix)'s condition (Q-155-74 answered) is met; the content depends on SP-28 and the review | Reworded: lifted under (xlix) now that 117a is answered; the replacement is the second amendment's 4.3, as the session rules SP-28, once that text is reviewed and hashed (117a) | 10.4 |
| R3-3 | 10.5's SI-4 reach refers to records that state none (answers-and-files, nit) | Held: (xliii)(2) and (xliv)(4) (common-rules) record SI-4 as a reading and name no file, population or gated input [records, re-read] | The reach states that the records name none, quotes both, and says it was not measured here | 10.5 |

**Not changed in this round**: sections 1 to 9 (A-14 stands as fix round 2 left it); 10.1, 10.3, 10.6 to 10.8;
`design-3a.md`, `code-map-3a.md`, `facts-3a.md`, `snippets-3a/*`, the readers; `allow-prev-3a.tsv` (`e0d478c3...`). No
owner-reserved point is decided; NEXT_Q stays **Q-155-78**.
