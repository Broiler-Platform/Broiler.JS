# SJL-15.5 B-1 redo, stage RB-6a2: a second dated amendment to design-3a under answer 117a (2026-12-14)

## 1. What this text is, and what binds it

### 1.1 What it is

- **Written 2026-12-14** at stage RB-6a2, paper only (the brief's stamp is 13:50:00Z; `date -u` read 13:55:56Z at this
  stage's first file check). Nothing was built, launched, committed, pushed or fetched. No dotnet, node or v13 script
  ran. The only commands were read-only `git show`/`git ls-tree` with `GIT_OPTIONAL_LOCKS=0` on
  `/home/user/js-sjl155` at R1 (printed to the terminal, never written to a file), plus `sha256sum`, `grep`, `sed`,
  `cmp` and `diff` over files on disk [S].
- **It amends** `s155/rb2b/design-3a.md` (`1777c696...`), beside the first dated amendment
  `s155/rb6a/design-3a-amendment-2026-12-14.md` (`a7f7e77b...` before its fix round 2; its fix-round-2 text is hashed
  in `rb6a/MANIFEST.sha256`). design-3a.md and `rb2b/snippets-3a/expected.tsv` (`b7dcf920...`) are **not edited**
  (117a).
- **What it governs.** Where it differs from design-3a or the first amendment, this text governs: design-3a 3.3's
  program-scope paragraph and its binding-function paragraph, 3.4's open item on `CaptureEvalVarEnvNames`, 3.5 item 2's
  program-scope clause, the base readings in 3.2 clause 2's note on `3a-38`, 3.5 item 4's consequence sentence and the
  commit-2 column for `3a-44`, residual R-3a-3, the 5.2 and 7.4 rows of the seven snippets, and the first amendment's
  A-11 and SP-23 (lifted, section 4.6). Everything else stays as design-3a and the first amendment say.
- **It is a stage draft.** Under 117a it is "reviewed (lenses, fixer, verifier) and hashed before mk-tree". The review
  has not run [S].
- **What it rests on** [records]:
  - `sjl-rest2/common-rules-1118-reconstructed.md` (`4c369fdc...`): 74a, 77a, 101a-103a, 110a, 113a-120a and rulings
    (xl)-(xlix), above all (xlix) and the RB-6a record.
  - The RB-2b package: `design-3a.md`, `facts-3a.md`, `code-map-3a.md`, `snippets-3a/*` (`expected.tsv`,
    `expected-rows.tsv` `0a32f0bc...`, the 51 programs).
  - The RB-6a package under `rb6a/`: the first amendment, `design-to-code.md`, `commits-to-design.md`,
    `predictions-vs-commit2.md`, `allow-prev-3a.tsv` (`e0d478c3...`), `read/`, and `s155/rb6a-wf-output.md`
    (`5afb465b...`; the verifier's V-1 to V-3 and the drafted Q-155-74 to Q-155-77).
  - Commit 2's records `b1/c2r/d` (`rows.tsv` `8132854a...`, `snippets/*.out.txt`) and `$REF/d` (`s155/ref/d`). Each
    of the seven outputs was re-read here and is byte-equal at c2r and `$REF` (`cmp`) [records, re-read].
  - **Two independent re-traces** made for this stage (named **re-tracer A** and **re-tracer B** below), handed to the
    author in the brief and not filed separately. Their substance is reproduced in sections 3 to 8, each difference
    between them in 4.5 and 7. The author re-read at R1 the lines each conclusion rests on that are marked
    "[code, re-read]": `VisitIdentifier.cs` L22-131, L336-427, L458-522; `VisitBlock.cs` L25-100; `FastCompiler.cs`
    L693-714, L776-880; `CreateFunction.cs` L105-125, L270-284, L325-345, L388-432; `FastFunctionScope.cs` L552-568,
    L632-646, L785-816, L900-965; `F/DeclarationsWalk.cs` L625-648, L1085-1125; `P/Bridge/BridgeScopes.cs` L145-222;
    `P/Bridge/BridgeTreeBuilder.Functions.cs` L30-75; `VisitSwitchStatement.cs` L38-74, L100-116, L405-426.
- **Tags** as in the first amendment: **[code]** read at R1 `c18743475f697970f1c541e594e15f14213eb58b` (each line
  used is identical at `783e5759`, re-tracer A: base `VisitIdentifier` L431 = R1 L426, `FastCompiler` L805 = R1 L818,
  `VisitBlock` L87, `CreateFunction` L273/L275 = R1 L277/L279); **[records]**; **[inference]** (a reading not traced
  to the end; it decides nothing); **[S]** a session point (section 10). `C/`, `E/`, `F/`, `P/`, `RT/` as in
  code-map-3a section 0.

### 1.2 What binds it

- **117a** (Q-155-74), verbatim [records]: "117a (Q-155-74). "Re-derive on paper first (Recommended)": a second dated
  amendment to design-3a, reviewed (lenses, fixer, verifier) and hashed before mk-tree, records the seven (3a-10, -21,
  -38, -41, -44, -48, -49) as failed paper inferences (110a's pattern), re-traces 3.3's program-scope paragraph, 3.5
  item 2 and R-3a-3 against VisitIdentifier L426 (and 3.3's premise for 3a-48 and -49), and re-derives each 3a answer;
  the development expected file at a new path takes the re-derived values; snippets-3a/expected.tsv is not edited;
  step d and the allow file unchanged. Not taken: "Mark them diagnostic only"; "Keep the design as written"."
- **110a** (the pattern), verbatim [records]: "110a (Q-155-66). "Record as reference answers (Recommended)": a dated
  text and a corrected expected file at a new path mark the four rows DIAG (recorded only): ba-arrow-non-simple-after
  for commits 1 to 2 (expected again from 3a), fk-arrow-simple, fk-arrow-non-simple (no longer a decisive control) and
  es-parameter-against-var until a later dated text names their move (base-engine residuals, failed design
  predictions); checks c1-dev4 to c1-dev6 allowed; step d still stops on any move of these rows. Not taken: "Read them
  against the reference"; "Hold commit 1"." 117a takes 110a's pattern for the record ("failed paper inferences"), not
  its DIAG marking: "Mark them diagnostic only" is 117a's not-taken.
- **101a** holds: no snippet move is admitted; step d stops on every move and Q-155-7 carries it. **74a** (read the
  model's answer, not the compiler's own test), **77a** and **103a** ("no change outside the compiler folder now")
  hold. Ruling **(xlix)**: SP-23 suspended the program-scope statements "until Q-155-74 is answered"; this text is the
  re-trace that answer directs [records].

## 2. What changes, in short

- **No 3a answer moves.** For six of the seven, the re-derived 3a answer is commit 2's observed answer (unmoved). For
  `3a-44` the designed move to `number|function` stands, now from `undefined|undefined` (both fields move, toward).
- **Five 3a answers in `snippets-3a/expected.tsv` change** in the development expected file at the new path
  `rb6a/snippets-3a-expected-117a.tsv` (section 9.3): `3a-10`, `3a-21`, `3a-38`, `3a-41`, `3a-48`, plus `3a-49`'s DIAG
  value. Row kinds are unchanged.
- **design-3a's program-scope premise is replaced** by a three-case rule (4.3). It changes no prediction: every gated
  shape known to this stage is the case design-3a already described (case (i)). The two re-tracers differ on case (ii);
  the recommended rule (SP-28) is **marked for the review** as a difference in M2's and M4's mechanism (4.5).
- **Three base readings are corrected** (3a-38, 3a-41, 3a-44's commit-2 column) and **one premise** (3a-48/49:
  parameters are never immediate var-environment names). Two base residuals are named (R-3a-6, R-3a-7) and one base
  deviation (R-3a-5) is recorded.
- **Step d and the allow file are unchanged** (117a): `rb6a/allow-prev-3a.tsv` (`e0d478c3...`) is not touched.

## 3. The seven as failed paper inferences (110a's pattern) [records]

Each was inferred on paper by design-3a (RB-2b, 2026-12-11) for commit 2, and each was printed otherwise at `b1/c2r/d`
and `$REF/d` (byte-equal; commit 2 moved none). The basis is design-3a's own `expected-rows.tsv` column "commit 2
basis".

| Snippet | design-3a's commit-2 inference (expected-rows.tsv line; basis) | Observed at c2r = `$REF` (rows.tsv line, sha256) | Why the inference failed (section) |
|---|---|---|---|
| `3a-10-arrow-at-program` | `function\|undefined` (L11; "inference (as 09)") | `function\|object` (L267, `73044121...`) | field 2 is a Script's own top-level `typeof arguments`, which reaches `VisitIdentifier.cs` L426 and the root's materialised arguments object, not a global lookup (4.1 A) |
| `3a-21-arrow-param-eval` | `param\|undefined` (L22; "inference (test262 eval-code/direct/arrow-fn-* pass at the reference)") | `param\|object` (L278, `139f8e39...`) | as 3a-10 for field 2; the twelve test262 files read only `globalThis.arguments` at top level, so they could not show L426 (4.1 A, 7) |
| `3a-38-param-named-arguments` | `number` (L39; "the parameter is the binding; no copy-out where a parameter is named arguments") | `undefined` (L295, `770d06a5...`) | the bridge never declares an arrow's parameters, so it hoists a body var `arguments` that shadows the parameter; the copy-out is blocked (6.1) |
| `3a-41-nonsimple-var-arguments` | `object\|function` (L42; "VisitBlock.cs L69-90 gives the body var arguments the arguments object; the copy-out's outer-binding search finds it") | `object\|object` (L298, `62e6d259...`) | the body copy is made with `newScope: true`, so it is lexical-flagged and `IsAnnexBHoistingBlocked` (L818) blocks the copy-out before the outer-binding search (6.2) |
| `3a-44-holder-param-eval` | `undefined\|function` (L45; the 5.2 commit-2 column) | `undefined\|undefined` (L301, `dd93e6f7...`) | the non-simple arrow's copy-out returns at `FastCompiler.cs` L782-787, as design-3a 3.5 item 3's own text says; the 5.2 column contradicted it (6.3) |
| `3a-48-arrow-param-expr-own-param` | `2:2` (L49; "the arrow body's eval runs without an activation; its var a assigns the visible parameter through the overlay") | `1:1` (L305, `51e53e90...`) | parameters are lexical-flagged, so `GetImmediateVarEnvNames` never lists them; the eval's `var a` never reaches the compiled parameter (5) |
| `3a-49-function-param-expr-own-param` | `2:2` (L50; "the function's eval var a reuses the parameter binding, FastFunctionScope.cs L789-815") | `1:1` (L306, `2770bc10...`) | the same premise as 3a-48 (5) |

- design-3a had planned for this (risk 7: every [inference] commit-2 column "is read at RB-4/RB-5 before 3a's allow file
  is written") [records]. The first amendment's 4.3 recorded the seven; this text records them as failed paper
  inferences and re-derives the 3a answer of each (section 7).
- The basis of each failure is [code] at R1, re-read here where marked. The re-derived answers are readings made with
  the runs in view, which 117a accepts ("Re-derive on paper first").

## 4. The re-trace at program scope (VisitIdentifier L426)

### 4.1 Every top-level `arguments` path at R1 [code: re-read where 1.1 lists the lines; otherwise as the re-tracer named cites it]

- **A. A genuine Script's own top-level reference** (not in an arrow, not eval code, not a module).
  `VisitIdentifier.cs` L336 -> L350 `TryGetBlockScopedArguments` (no `with`; it walks from `scope.Top` up to, not
  including, the root, so it includes the `VisitProgram` scope, `VisitProgram.cs` L104) -> L369 (no: not eval code,
  `isDirectEvalCompilation` is false for a Script, `FastCompiler.cs` L168) -> L376 (no: not a module) -> L381 (no: not
  an arrow) -> L410 (no `with`) -> **L426 `MaterializeArgumentsBinding()`**.
  - L483-484 return the root's existing `arguments` first: a program-level `var arguments` or Annex B global var added
    to the root by `AddExternalVariable` (`VisitProgram.cs` L236, L295; `FastFunctionScope.cs` L311-316), though L350
    already returns those from the `VisitProgram` scope [code, re-tracer A].
  - Otherwise L486 and L521 create on the root (`Function == null`) a variable holding an **unmapped** arguments object
    of the script's own call (L487-489 map only when `Function != null`). It is a plain local `JSVariable`
    (`Expression = JSVariable.ValueExpression`, `FastFunctionScope.cs` L945-946; `IsLexical = newScope`, false here,
    L959), **not** global-object-backed (program vars use `JSVariableBuilder.Property`, `VisitProgram.cs` L259, L296
    [code, re-tracer A]).
  - So a Script **does** have a compile-time `arguments` binding once its own top-level code has read the name, from
    that point in compile order on.
  - This is also a base deviation from the edition (GlobalDeclarationInstantiation makes no `arguments`; node v22 reads
    `undefined`) and from the model, whose fallback for a Script's top-level name is `Global`: a Script's scope is
    never in `gaining` (`F/DeclarationsWalk.cs` L636-645) and an unbound name ends at `ResolutionKind.Global`
    (L1114) [code, re-read]. Recorded as **R-3a-5** (4.4).
- **B. An arrow at program scope.** Its `RootScope` is the program root (`CreateFunction.cs` L112-123:
  `previous: IsArrowFunction ? current : null`; `FastFunctionScope.cs` L562 `RootScope = previous ?? this`) [code,
  re-read].
  - L350 first: it walks the arrow's own scopes (none of them is its `RootScope`) and the `VisitProgram` scope, so it
    finds the arrow's own Annex B body var or a program-level `var`/`let`/Annex B `arguments`.
  - Then L390-391 `TryGetStaticIdentifierVariable`, which finds the root binding of A **only if A already ran earlier
    in compile order** (bodies compile eagerly, `CreateFunction.cs` L36-50 [code, re-tracer A]).
  - Otherwise L399-402, the run-time lookup (`ResolveIdentifier`, or `Index` for a non-throwing read).
  - So commit 2's read of `arguments` in a program-scope arrow depends on source order.
- **C. Eval code's top level** (direct eval, indirect eval, which pushes a direct-eval compilation, `JSGlobal.cs`
  L140-149, and a RUN compile under a running eval). L350 sees only the eval program's own declarations
  (`VisitProgram.cs` L165-199; `VisitBlock.cs` L110-115). Otherwise L369-372, the run-time lookup. **L426 is never
  reached.** design-3a's eval-top-level premise ("no compile-time binding of the caller's `arguments`") holds, save
  for an eval program's own declaration of `arguments` [code; re-tracers A and B agree].
- **D. An eval shadow at program scope.** The base never shadows `arguments` (`TryResolveEvalShadow` L29-31). 3a lifts
  that for arrows (design-3a 3.3, `TryGetArgumentsEvalShadow`, "`TryResolveEvalShadow`'s walk and chain for
  `arguments`"). A walk that mirrors L46-93 would meet either a `VisitProgram`-scope declaration (global-backed, so
  `outerIsGlobal` true is right) or **the root binding of A**, for which L79-81 compute `outerIsGlobal = true`
  (`s.Function == null`, not lexical, not eval). The shadow would then forward through `JSVariable.GlobalValue`
  (`RT/EvalShadowVariable.cs` L38-55; `JSVariable.cs` L358-374 [code, re-tracer A]): it would read the global object's
  absent `arguments` and write `_value = ctx[key]` back into the root binding, **clobbering the script's arguments
  object**. This is a new reach of 3a's code, not a base path [code, re-read for L79-81].
- **E. A block function `arguments` at program scope.** A program-level `{ function arguments(){} }` is in the
  program's `AnnexBFunctionNames` (`BridgeScopes.cs` L201-206 exclude `arguments` only for a non-arrow function frame)
  [code, re-read]; `VisitProgram.cs` L283-298 make a global-backed var; the copy-out is `FastCompiler.cs` L821-847.
  Under the first amendment's A-14 as fixed under (xlix) V-2 that is kind `BlockFunctionAlias` with holder offset -1,
  which keeps the base's copy-out. After it, top-level reads go to L350, not L426.

### 4.2 Consequences for design-3a's statements

- 3.3's "At program scope no compile-time scope declares `arguments`" (L467-468) is **false** in two cases: when
  program code read `arguments` before the arrow in compile order (A, then B's L390), and when the program declares
  `arguments` (A's L350 case, or E).
- 3.5 item 2's "at program scope ... none" (L627) and its fix-round-3 sub-paragraph ("no compile-time binding exists",
  L635-636) are false in the same cases.
- **What commit 2 reads inside a program-scope holder before its block** [code, re-read; noted at this stage, see
  4.5]: the arrow's own Annex B body var (`VisitBlock.cs` L33-48), found first by L350, so `undefined`, in every case.
  The root binding of A or a program-level declaration is what commit 2 reads at the same position **in a non-holder
  arrow** ("the holder ignored").

### 4.3 The re-traced rule (replaces design-3a 3.3's program-scope paragraph, 3.5 item 2's program-scope clause and R-3a-3's program clause) [S] (SP-28)

At program scope, the outer binding of 3a's `arguments` chain (M2's eval shadow at an arrow boundary; M4's holder cell)
is decided by **the model's answer**, as 3.5 item 2 already states its governing rule ("the binding the model's next
entry outward names", and at the end "the model's fallback"), in three cases:

- **(i) No program-level declaration of `arguments`, and no root binding yet** (commit 2's read in a non-holder arrow
  there is the run-time lookup, L399-402). The model's fallback is `Global`. **No outer.** M2's route returns false
  ("nothing to forward to", L95-96) and the base's run-time lookup stays; M4's cell has no outer (R-3a-3). This is
  design-3a's own case: `3a-10`, `3a-21`, `3a-31`, the twelve test262 `eval-code/direct/arrow-fn-*` files and the held
  probe `rs2-arrow-block-arguments-program` are all in it (section 8). `3a-21` and the twelve files are now a [code]
  reading, no longer an [inference].
- **(ii) No program-level declaration, but the root binding of A exists at the compile** (program code read
  `arguments` earlier in compile order). The model's fallback is still `Global`: the root's materialised object is the
  compiler's base deviation R-3a-5, not a binding the model names. **No outer, as in (i)**: neither M2's walk nor M4's
  outer search takes the program root's own materialised `arguments`. M2's route returns false, so the reference keeps
  commit 2's base lowering (L390-391, the root object); M4's cell has no outer, so a read before the block gives
  `undefined` (commit 2's answer there too: the arrow's hoisted var, 4.2) and a write before the block is dropped
  (R-3a-3). This also removes path D's clobber: the L79-81 rule is never applied to the root's materialised binding.
- **(iii) A program-level declaration of `arguments`** (`var`, `let`/`const`/`class`, or a program-level block
  function's Annex B var; in eval code, the eval program's own declaration). The model binds the name there
  (`F/DeclarationsWalk.cs` L1095-1099: `Bound(scope, declaration)`) [code, re-read]. **That binding is the outer**, found
  by the walk and forwarded by L79-81's rule unchanged (a global-backed var through `GlobalValue`; a lexical one
  through `GetValue`/`SetValue`).
  - For M2 this is a reach new with 3a: the base excludes `arguments` from `TryResolveEvalShadow` (L29). The
    reference reads before the eval's `var` as commit 2 does (L350), and after it the eval's value (the edition's).
  - For M4 a read before the block gives the declared binding's value, where commit 2 reads the arrow's hoisted var
    (`undefined`): a move toward the edition (B.3.2.1 makes no binding in the arrow for F = "arguments"; the read
    reaches the global var). **No snippet, probe or known gated input has this shape** (section 8); SP-33's scan
    checks the populations before mk-tree, and a hit stops to the owner (Q-155-78).
- **How the lowering tells (ii) from (iii)** [inference, for RB-6b's review]: by the kept fallback of the reference's
  answer (`Global` against a bound declaration), which M1's reference facts would carry, or by the binding's storage
  (a `JSVariableBuilder.Property`-backed program var against the root's local `JSVariable` made by L521). Where a
  program-level `var arguments` is also added to the root (`AddExternalVariable`), L483-484 return it as "existing",
  so storage alone may not separate them; the model's answer does. Not traced to the end.
- **Eval code's top level** is unchanged by this re-trace except for case (iii): the eval program's own declared
  `arguments` is the outer where one exists; otherwise none (R-3a-3's eval clause, with A-7's RUN-compile widening).

The replacement texts, by place:

1. **3.3, the program-scope paragraph (M2).** Replace "At program scope no compile-time scope declares `arguments`,
   so the walk finds no outer binding ... [inference]" with the three cases above. Add: "The base excludes
   `arguments` from `TryResolveEvalShadow` (L29), so case (iii) is a reach new with 3a; before the eval's `var` it
   reads as commit 2 does (L350). `TryGetArgumentsEvalShadow`'s walk does not take the program root's own
   materialised `arguments` (case (ii)); the L79-81 rule computing `outerIsGlobal` is therefore never applied to it."
2. **3.5 item 2 (M4).** Replace "and at program scope or eval code's top level none" with: "at program scope, a
   program-level declared `arguments` where one exists (case (iii)), never the root's materialised arguments object
   (case (ii)); at eval code's top level, the eval program's own declared `arguments` where one exists; otherwise
   none". The fix-round-3 sub-paragraph "At program scope and at eval code's top level ... no compile-time binding
   exists" is narrowed to that "otherwise" case. The not-taken "the global object's property at program scope" stays;
   it now also covers the root's materialised binding (SP-28's not-taken (a)).
3. **R-3a-3** (design-3a section 4). Its program clause becomes: "a holder arrow, or an arrow eval boundary, at program
   scope where no program-level declaration of `arguments` exists (cases (i) and (ii); whether or not the script's own
   top-level code has materialised its arguments object)". Its eval clause gains "without an eval-level declaration of
   `arguments`". Its answers and snippets are unchanged: the program write form `function|undefined` (node's), and
   `3a-50` `undefined|function`. A-7's RUN-compile widening (first amendment) and (xlix)'s "no prediction" stand.
4. **The first amendment's A-11, SP-23 and the SI-4 row's suspended reason** are lifted by this re-trace (4.6).

### 4.4 R-3a-5, a recorded base deviation [S] (SP-29)

| Residual | Shape | Snippets | 3a | node v22 | Edition | Commit 2 | Direction |
|---|---|---|---|---|---|---|---|
| **R-3a-5** [S] (this re-trace) | a Script's own top-level `arguments` reference (not in an arrow, not eval code, not a module) reads an unmapped arguments object materialised on the program root (`VisitIdentifier.cs` L426, L478-522), where the edition and the model (`Global`) find no binding | `3a-10` and `3a-21` field 2 | `object` | `undefined` | `undefined` | `object` | none (a base deviation 3a keeps; not 3a's rows: FF3's materialisation is kept, design-3a 2's "left to later commits") |

Under 4.3 (case (ii)), 3a does not extend R-3a-5's reach into its own chains.

### 4.5 Where the two re-tracers differ at program scope (marked for the review) [S]

**Both agree** on paths A to E, on case (i), and on every prediction: no snippet, probe or known gated input changes.
They **differ on case (ii)**, which changes M2's and M4's mechanism at program scope. Under 117a's direction ("a
difference that changes M2 or M4's mechanism is marked for the review"), it is **marked for RB-6a2's review** (lenses,
fixer, verifier) and for RB-6b's code review.

- **Re-tracer A** recommends forwarding to the root's materialised binding by `GetValue`/`SetValue` (an exception to
  L79-81's rule), and taking a program-level declaration by L79-81's rule (case (iii)). Its reason: 3.5 item 2's
  statement that the chain is "commit 2's read at the holder's position with the holder ignored". Its not-taken "no
  outer, which reads `undefined` before the block where commit 2 reads `object`" compares with commit 2's read in a
  **non-holder** arrow; at the holder's own position commit 2 reads the arrow's hoisted var, `undefined` (4.2) [code,
  re-read at this stage].
- **Re-tracer B** recommends "none by rule": test `RootScope.Function == null` (and not eval code) before M2's walk and
  the cell's outer search, so that the outcome never depends on compile order. Its text does not say whether a
  program-level **declared** `arguments` (case (iii)) is then also ignored.
- **This text's recommendation (SP-28) takes B's rule for case (ii) and A's for case (iii)**, because:
  - it is 3.5 item 2's own governing rule, the model's answer (74a, 53b: "read the model's answer, not the compiler's
    own test"): `Global` in cases (i) and (ii), the declaration in case (iii) (`F/DeclarationsWalk.cs` L1095-1099,
    L1114);
  - in case (ii) it gives `undefined` before a holder's block, which is commit 2's answer there and the edition's for
    `typeof`; A's rule would give `object`, away from both, and would extend R-3a-5 into 3a's chain;
  - it is independent of compile order, so a retained-body replay or a tier-2 recompile after a top-level read cannot
    change a holder's lowering (A's own [inference] on that dependence), and it keeps 3a's lowering free of a goal
    dependence of its own (the L426 binding exists only under the Script goal; first amendment, SI-4 row; 4.6);
  - it never applies L79-81's rule to the root's binding, so path D's clobber cannot arise;
  - in case (iii) it follows the model's bound answer, which B's rule, read as "none at program scope whatever is
    declared", would not (a read before the block would then give `undefined` where the model and the edition read
    the declared global).
- **Cost of the recommendation**: in M2 case (ii) an arrow's eval `var arguments` stays unseen by the compiled read
  (it keeps commit 2's root object), a residual of R-3a-5's kind with no snippet; in M4 cases (i) and (ii) a write
  before the block is dropped (R-3a-3).

### 4.6 What this re-trace lifts

- **The first amendment's A-11 and SP-23**: design-3a's three program-scope statements are no longer "contradicted and
  suspended"; they are replaced by 4.3. **RB-6b's M2 and M4 code at program scope follows 4.3** once this text is
  reviewed and hashed (117a: "hashed before mk-tree").
- **The SI-4 row's reason** (first amendment 3.1, suspended with A-11): under 4.3, 3a's program-scope outer is the
  model's answer, which at a top level is "none" unless the program (or eval program) declares `arguments`, under
  either goal; the L426 root binding, which exists only under the Script goal, is never 3a's outer. So 3a adds no
  goal-dependent lowering of its own to the code cache's goal mix [inference: per shape, not traced through the
  cache]. SI-4's placement rests on 77a and 118a, not on this reason.

## 5. 3.3's premise for 3a-48 and 3a-49: parameters are never immediate var-environment names [code, re-read]

- Parameters are made with `newScope: true` (`CreateFunction.cs` L277, L279), so they are `IsLexical`
  (`FastFunctionScope.cs` L959: `IsLexical = newScope`), and `GetImmediateVarEnvNames` skips every lexical binding
  (L799). A parameter is therefore never an "immediate var-env name", and a sloppy eval's `var` named like a parameter
  becomes a **fresh frame binding** (`E/JSContext.cs` L1355-1360, `GetOrCreateDirectEvalLocalBinding`), while the
  compiled body and closures keep reading the parameter (`TryResolveEvalShadow` returns false for a binding inside the
  boundary, `VisitIdentifier.cs` L59-60; the static read L436-440).
- **At commit 2** an arrow body's eval has no activation (`VisitCallExpression.cs` L154-157; `DirectEvalSupport.cs`
  L198). Its `var a` goes to an enclosing variable environment; re-tracer B reads it as the global var path (here
  global code), re-tracer A leaves where it lands untraced [inference: no printed field reads it]. A non-arrow
  function's eval has the activation (L122, L155) and makes the fresh frame binding; why its copy-back
  (`DirectEvalSupport.cs` L249-268) does not reach the parameter was not traced [inference; the observed `1:1` shows
  it does not].
- **Replacement text for design-3a 3.3's binding-function paragraph** (L481-490): delete "its eval's `var a` then
  reuses the parameter (`GetImmediateVarEnvNames` includes the root scope's parameters, `FastFunctionScope.cs`
  L789-815 [code]), as a non-arrow function's does at the base" and "answers `2:2` at 3a and at commit 2, whose overlay
  path reaches the visible parameter too [inference, medium], where node and the edition give `2:1`". State instead:
  "parameters are lexical-flagged (`CreateFunction.cs` L277/L279; `FastFunctionScope.cs` L959, L799), so under rule
  (b) the eval's `var a` is a fresh binding on the arrow's frame (`E/JSContext.cs` L1355-1360); the body's `a` and
  `g` read the parameter (L59-60). `3a-48` and `3a-49` answer `1:1` at commit 2 and at 3a (node and the edition `2:1`),
  es-parameter-against-var's family (110a): FF4's row, not 3a's." The not-taken (excluding such arrows from rule (b))
  stays true: it changes no answer.
- **design-3a 3.4's open item is closed**: `CaptureEvalVarEnvNames` (`VisitCallExpression.cs` L703-710) gives the
  arrow's own var names through `GetImmediateVarEnvNames`, which stops at the arrow's own scopes (`current.Function ==
  Function`, L793) and lists no parameter.
- **A side effect, not printed** [inference, re-tracer B]: at 3a, under rule (b), `3a-48`'s eval no longer creates a
  global `a` where commit 2 (by B's reading) does. No field of any snippet reads it; SP-33's scan includes the simple
  form `(a) => { eval("var a = 2"); return a; }` (1 at commit 2 and at 3a; the edition 2).

## 6. The base readings behind 3a-38, 3a-41 and 3a-44 [code, re-read]

### 6.1 3a-38 (design-3a 3.2 clause 2's note; 5.2)

- The bridge never declares an arrow's parameters: `Arrow` converts them by `CoverPattern` and never calls `Declare`
  (`P/Bridge/BridgeTreeBuilder.Functions.cs` L57-71), and `Frame.Parameters` is filled only by `Declare`
  (`BridgeScopes.cs` L152-160). So `RegisterAnnexB`'s parameter test (L203) does not fire for an arrow, and its
  `arguments` test (L205) covers non-arrows only: `arguments` is in the arrow body's `AnnexBFunctionNames`.
- `VisitBlock.cs` L33-48 make a body-scope var `arguments` (undefined, `IsLexical = false`), which shadows the
  parameter.
- The declaration's copy-out does not set it: L782 (simple list) and L803 (arrow) do not apply, and L818
  `IsAnnexBHoistingBlocked` (L862-878) meets the parameter `arguments` in g's root scope, lexical-flagged (5): blocked.
- The eval's `typeof arguments` (eval code's top level, L369-372, run-time) finds the innermost captured `arguments`,
  the undefined body var: `undefined`.
- **Replacement for design-3a 3.2 clause 2's note on `3a-38`** (and 5.2's "same"): the null alias stands (B.3.2.1:
  the parameter binds the name) and g is no holder; **the base's answer is not the parameter** but the bridge-hoisted
  body var. 3a keeps it: no holder, A-14 kind `None` for a plain declaration skips (which equals the base's blocked
  copy-out), 3a's `VisitBlock` change removes the hoisted var only for a holder (3.5 item 3), and the bridge (outside
  the compiler folder) is unchanged. Rule (b) gives g's body eval its activation, but the frame registers no
  `arguments` (no cell, no shadow), so the run-time lookup still finds the body var.
- Named **R-3a-6** [S] (SP-31): the bridge's Annex B names for an arrow ignore the arrow's parameters (any name, not
  only `arguments`; `(x) => { { function x(){} } return x; }` reads `undefined` at the base too [inference, not
  run]). Its fix lies outside the compiler folder (Q-155-79, drafted, not proposed).
- The control still discriminates: had 3a wrongly made g a holder, the cell would hold the function after the block
  and the eval would read `function`.

### 6.2 3a-41 (design-3a 3.5 item 4's consequence sentence; 5.2)

- With a non-simple list, `VisitBlock.cs` L84-88 make the body's `var arguments` as
  `scope.CreateVariable("arguments", parameterArguments.Expression, newScope: true)`: lexical-flagged (L959).
- In `AppendAnnexBOuterBindingAssignments`, L803-811 (non-arrow, no parameter named `arguments`) materialise, then
  L818 `IsAnnexBHoistingBlocked` walks from the block up through f and meets that body binding: blocked, return. The
  outer-binding search (L881-909) is never reached.
- Both reads go to the body binding (L350): `object|object`. Identical at `783e5759` (base `VisitBlock` L87,
  `FastCompiler` L805) [code, re-tracer A].
- **Replacement for design-3a 3.5 item 4's sentence** "an alias of kind `Var` or `Function` ... keeps the base's
  copy-out, whose outer-binding search finds that declaration": "keeps the **whole** base path, the L818 block test
  included; in a function with parameter expressions, the body's `var arguments` is lexical-flagged (`VisitBlock.cs`
  L84-88) and blocks the copy-out, so `3a-41` reads `object|object` (the edition `object|function`)". The first
  amendment's A-14 line "`VarOrFunction`: the base's copy-out" is read the same way.
- Named **R-3a-7** [S] (SP-31): the lexical-flagged body copy blocking the copy-out, a base residual (AB1's rest / FF4),
  not 3a's.

### 6.3 3a-44 (design-3a 5.2's commit-2 column; 3.5 item 2(i))

- For a non-simple arrow, `AppendAnnexBOuterBindingAssignments` returns at `FastCompiler.cs` L782-787 for the name
  `arguments`, so the arrow's Annex B body var (`VisitBlock.cs` L33-48) stays `undefined` after the block, as design-3a
  3.5 item 3 itself says ("after the block the arrow's hoisted var is still `undefined`") and section 6's reading of
  RB-1b's `blockargs-arrow-non-simple-after`. Field 1 is the same var read before the block. **The 5.2 and 7.4
  commit-2 value becomes `undefined|undefined`**; the 3a value `number|function` is unchanged (both fields now move,
  toward).
- **The 3a answer rests on a construction design-3a implies but does not state** (re-tracer B; marked for the review)
  [S] (SP-32). 3.5 item 2(i) names "the holder's own parameter-level eval shadow of `arguments`" as the cell's outer
  where the holder's parameters hold a direct eval. In `3a-44` no compiled parameter reference crosses the boundary
  (the parameters contain no `arguments`), and the body's read before the block takes the BlockFunction route, not
  M2's, so nothing else makes that shadow. **Rule added:** for a holder with `DirectEvalInParameters`,
  `CreateCreatedArguments` makes (or reuses) the holder's parameter-level eval shadow of `arguments`, its outer by 3.5
  item 2's rule (here f's arguments binding, materialised eagerly because f contains the eval, `CreateFunction.cs`
  L404-407), registered with the eval shadows before the parameter initialisers (L427-428); then the cell, after them.
  The parameter eval (activation, `VisitCallExpression.cs` L154) initialises the shadow through
  `GetOrCreateDirectEvalLocalBinding` (`E/JSContext.cs` L1322-1347): `r` = `number`; the declaration sets the cell:
  `function`. Without the rule the cell would forward to f's arguments object: `object|function`.
- **A side reading for RB-6b's review** [inference, re-tracer A]: item 3's "K1 special case (L684-690 at the base;
  L697-703 at R1) stays for eval" names a branch whose condition, `scope.Top.RootScope.Function` being an arrow, is
  never true (an arrow's `RootScope` is its enclosing non-arrow function's or the program's, 4.1 B) [code, re-read:
  L695-702]. Only the copy-out's L782-787 return is live. No answer depends on it (SP-34).
- Not touched by the program-scope re-trace: f is a function.

## 7. The re-derived 3a answer per snippet, and the re-tracers reconciled

Both re-tracers derived the same 3a answer for each of the seven, from the code at R1 and design-3a's mechanisms; the
predictions below are that common code trace. Each difference between them is listed; only the program-scope one
(4.5) and 3a-44's construction (6.3) bear on M2's or M4's mechanism, and both are marked for the review.

| Snippet | 3a (re-derived) | Against commit 2 | node v22 / edition | Mechanism at 3a | Row | Where the re-tracers differ |
|---|---|---|---|---|---|---|
| `3a-10-arrow-at-program` | `function\|object` | unmoved | `function\|undefined` / `function\|undefined` | field 1: M4 holder (A-14 `BlockFunctionAlias`, holder = the arrow), case (i) at program scope (the arrow compiles before the top-level read), the read after the block takes the cell set by the declaration; field 2: no 3a entry (the model's `Global`), L426, R-3a-5 | EXPECT | none in the answer; A states the outer as case (i), B notes the answer is the same under either case (ii) reading (the read is after the block) |
| `3a-21-arrow-param-eval` | `param\|object` | unmoved | `param\|undefined` / `param\|undefined` | field 1: M2 + M3 at program scope, case (i): the route returns false (L95-96), L390 finds nothing, L399-402 find the eval's var on f's frame (rule (b) = `DirectEvalInParameters`, the base's activation at L154); q is never called; field 2: L426, R-3a-5 | EXPECT | none in the answer; B adds that a forwarding outer would give `param` too (the eval initialises the shadow before any read) |
| `3a-38-param-named-arguments` | `undefined` | unmoved | `number` / `number` | no holder (null alias; A-14 `None`, plain: skip = the base's blocked copy-out); the bridge-hoisted body var stays (6.1); M3 gives the activation, nothing registers `arguments` | EXPECT | none |
| `3a-41-nonsimple-var-arguments` | `object\|object` | unmoved | `object\|function` / `object\|function` | no holder (kind `Var`: A-14 `VarOrFunction`, the whole base path, L818 blocked, 6.2); the reads are Static (bound by the body var), no 3a route | EXPECT | none |
| `3a-44-holder-param-eval` | `number\|function` | toward (from `undefined\|undefined`) | `undefined\|function` / `number\|function` | M4 holder (A-14 `BlockFunctionAlias`, tested before the K1 return); item 2(i) outer = the arrow's parameter-level eval shadow, made by SP-32's rule; M2/M3 for the parameter eval | EXPECT | A takes the shadow as given by item 2(i); B makes its construction a stated condition (6.3, SP-32, marked for the review) |
| `3a-48-arrow-param-expr-own-param` | `1:1` | unmoved | `2:1` / `2:1` | M2: the binding function's own entries keep the base lowering (3.3, MS-4); M3: rule (b) gives h's body eval h's activation, its `var a` a fresh frame binding (5); no copy-back for arrows (`DirectEvalSupport.cs` L194, L249-268) | EXPECT [inference, medium: the fresh-binding path read in code, not run at 3a] | where commit 2's `var a` lands (A: untraced; B: the global var path) and whether 3a removes a global `a` (B) (5); no printed field |
| `3a-49-function-param-expr-own-param` | `1:1` | unmoved | `2:1` / `2:1` | none of 3a's lowerings (a non-arrow function; rule (b) changes nothing; own entries keep the base lowering); the base residual of es-parameter-against-var's family (110a) | DIAG | B leaves the non-arrow copy-back's miss untraced [inference]; A attributes the result to the fresh binding only |

- **5.2's totals** (design-3a L881-883) stand: 22 toward, 6 away, 23 unmoved. 3a-44 stays toward; the six stay
  unmoved. "Where 3a keeps an answer that is not the edition's" grows from 26, 48, 49 and 50 to **10, 21, 26, 38, 41,
  48, 49 and 50**. The node column is unchanged.
- **5.2's commit-2 column** for the seven takes the observed values (RECORDED, c2r = `$REF`). 3a-10's and 3a-21's
  edition and node columns keep `...|undefined`.
- **7.4's text** (design-3a L1045-1047): "`3a-44` (P5) `undefined|function` -> `number|function`" reads
  "`undefined|undefined` -> `number|function`"; "`3a-48` (P4) and `3a-49` (P2) `2:2` unmoved" reads "`1:1` unmoved".

## 8. Other snippets and inputs the same premises touch

Checked against each program text in `rb2b/snippets-3a` and the recorded c2r outputs [records; code]. **No other 3a
answer rests on a failed premise.**

- **P1, a compile-time `arguments` at program scope (L426; 4.3's cases)**:
  - Only `3a-10` and `3a-21` read the identifier at a Script's top level.
  - `3a-31`'s `typeof arguments` is inside a program-scope `.then` arrow; nothing materialised the root binding, so it
    is L399-402 `Index` (`undefined`), and its holder h reads after its block (case (i)): `function|undefined` holds
    (c2r the same).
  - `3a-28`, `3a-29`, `3a-30` and `3a-48` have program-scope arrows that read no `arguments`.
  - `3a-02` and `3a-03` eval global code whose `arguments` uses are all inside f.
  - `3a-25` and `3a-27` read `typeof arguments` in indirect eval code, which is a direct-eval compilation
    (`JSGlobal.cs` L140-149): L369-372, the recorded program-walk residual E-1, not L426 (c2r `undefined`). `3a-26`
    reads only q.
  - `3a-50` is eval code's top level with no eval-level `arguments` declaration: R-3a-3's eval clause holds.
  - No snippet has a program-level `var`/`let`/block function named `arguments` (case (iii)).
- **P2, an eval `var` reusing a same-named parameter**: only `3a-48` and `3a-49` declare a parameter's name. `3a-21`
  and `3a-44` declare `arguments`, not a parameter; `3a-23` (y), `3a-30` (w), `3a-35` (x), `3a-16`/`3a-32`/`3a-36`
  (x, a var of an enclosing function or the arrow's own) and `3a-17` (`arguments`) do not. Their designed answers rest
  on fresh frame bindings or shadows, which this reading supports.
- **P3, an arrow parameter named `arguments` (the bridge gap, R-3a-6)**: only `3a-38` among the 51.
- **P4, a non-simple function's `var arguments` with a block function (L818, R-3a-7)**: only `3a-41`. `3a-12` has no
  `var arguments` (its root binding comes from `MaterializeArgumentsBinding`, not lexical, so the copy-out runs: base
  `function|function`, c2r the same). `3a-39` and `3a-40` are arrows inside a simple f (c2r confirms). `3a-12` and
  `3a-34` are holders at 3a, intercepted before L818 under A-14's order.
- **P5, the non-simple arrow's skipped copy-out (L782-787)**: `3a-34`'s commit-2 `object|undefined` was inferred
  correctly (c2r the same); `3a-44` alone mis-stated it.
- **The other 44 commit-2 columns** equal c2r = `$REF` (`predictions-vs-commit2.md` 4.4) [records].
- **Outside the 51** [records; inference]:
  - RB-1b's `es-parameter-against-var` (110a DIAG `1`) is P2's sibling and stays DIAG.
  - The B-1 probes `rs2-arrow-param-eval-arguments` (proposed; MATCH at `$REF` and c2r) and
    `rs2-arrow-block-arguments-program` (held) read `typeof globalThis.arguments`, a property, so case (i) and no L426;
    their snippet twins `3a-21` and `3a-10` diverge from them only in field 2.
  - The twelve test262 `eval-code/direct/arrow-fn-*` files (e-eval-neg) read only `globalThis.arguments` at top level
    and their harness (`assert.js`, `sta.js`) holds no top-level `arguments` identifier [code, re-tracer A's read of
    the pinned files; not re-read at this stage]: case (i).
  - Step c's program-scope holders read after their blocks (design-3a 7.3).
  - design-3b's `3b-10` and `c3b3-09` are 119a's (first amendment, fix round 2).
  - **Not scanned**: the step-e subset files, the 111377 vec rows and the 171 probes for case (iii) shapes (a
    program-level `arguments` declaration with a program-scope holder or arrow eval boundary that reads or writes
    `arguments`) and for the simple form of 5's side effect. SP-33 recommends the scan before mk-tree.

## 9. Predictions, the allow file and the development expected file

### 9.1 Step d and the other steps

- **Unchanged** (117a: "step d and the allow file unchanged"). The six are now predicted unmoved at commit 2's
  answers, and 3a-44 still moves. So `predictions-vs-commit2.md` section 8's line for step d, `stop=58 note=156
  rows=111716 rc=10` if exactly the 29 designed snippets move, stands as the prediction; the six add no "+2" and the
  first amendment's `stop=70` alternative (4.1) no longer applies [records; inference]. 3b-10 and c3b3-09 follow 119a.
- Steps a, b, c and e: no change from the first amendment's 4.1; this re-trace adds no move [inference].

### 9.2 The allow file

`rb6a/allow-prev-3a.tsv` (`e0d478c3...`) is **unchanged**: its two data rows (V015-FF5 and `ff5/0004`) are not among
the seven, and 101a admits no snippet row. No re-derivation here touches it [records].

### 9.3 The development expected file at a new path

- **Path**: `s155/rb6a/snippets-3a-expected-117a.tsv`, in `snippets-3a/expected.tsv`'s form (two `#` comment lines,
  then `name<TAB>kind<TAB>answer<TAB>snippet`). Every row is copied from `snippets-3a/expected.tsv` (`b7dcf920...`)
  byte for byte except the re-derived ones. Only the comment header differs otherwise.
- **Changed rows** (value only; kind unchanged):
  - `3a-10-arrow-at-program` EXPECT `function|undefined` -> `function|object`
  - `3a-21-arrow-param-eval` EXPECT `param|undefined` -> `param|object`
  - `3a-38-param-named-arguments` EXPECT `number` -> `undefined`
  - `3a-41-nonsimple-var-arguments` EXPECT `object|function` -> `object|object`
  - `3a-48-arrow-param-expr-own-param` EXPECT `2:2` -> `1:1`
  - `3a-49-function-param-expr-own-param` DIAG `2:2` -> `1:1`
- **Re-derived, row unchanged**: `3a-44-holder-param-eval` EXPECT `number|function` (only its previous answer changed).
- The other 44 rows are copied unchanged.
- It is the 3a part of SP-19's file. SP-19's whole development expected file (RB-1b's rows with
  `ba-arrow-non-simple-after` EXPECT `function|fn` again, 110a's three DIAG rows, and these 51) is assembled and listed
  before c3a-dev1, as the first amendment says [S].

## 10. Session points [S] (recommendation, and the alternative not taken)

| # | Point | Recommended | Not taken |
|---|---|---|---|
| SP-27 | The seven rows' values and kinds | The re-derived values (9.3), every kind as in `snippets-3a/expected.tsv`: six EXPECT, 3a-49 DIAG | Re-kinding the unmoved base answers (3a-10, -21, -38, -41, -48) to DIAG: that is 117a's not-taken "Mark them diagnostic only", so the owner's (11, note) |
| SP-28 | The program-scope outer of 3a's `arguments` chain (4.3); **marked for the review** (4.5) | The model's answer: case (iii) a declared program-level (or eval-level) `arguments` by L79-81's rule; cases (i) and (ii) none, never the root's materialised object | (a) Re-tracer A: forward to the root's materialised binding by `GetValue`/`SetValue` in case (ii): `object` before a holder's block, away from commit 2 and the edition, order- and goal-dependent. (b) Re-tracer B read strictly: none at program scope whatever is declared: in case (iii) it reads `undefined` where the model and the edition read the declared global. (c) Leaving the walk as `TryResolveEvalShadow`'s: path D's clobber |
| SP-29 | R-3a-5 (4.4) | Recorded as a base deviation 3a keeps and does not extend | Removing L426's materialisation in 3a: inside the folder, but a behaviour design-3a does not state, outside 3a's rows, with unknown reach (any script reading `arguments` at top level); it would need its own design, scan and predictions |
| SP-30 | 3a-48/49's premise (5) | Correct 3.3's prose to the code: no parameter reuse; 3a-48 and 3a-49 `1:1` | Adding an arrow's parameter names to its `evalVarEnvNames` to realise design-3a's stated "reuse": it would move 3a-48 to `2:2` (field 1 toward, field 2 away), change every arrow eval `var` over its own parameter, and take FF4's ground |
| SP-31 | R-3a-6 (3a-38, the bridge) and R-3a-7 (3a-41, L84-88's lexical body copy) | Recorded as base residuals, not 3a's | (a) For R-3a-6, a compiler-side guard in `VisitBlock` that skips an Annex B name that is the arrow's parameter: inside the folder but a behaviour design-3a does not state. (b) For R-3a-7, making L87's copy non-lexical in 3a: it would also change `GetDirectEvalLexicalBindingNames`' conflict set for `var arguments` in eval code, a reach not traced. (A bridge fix is outside the folder: Q-155-79) |
| SP-32 | 3a-44's construction (6.3); **marked for the review** | State it: `CreateCreatedArguments` makes or reuses the holder's parameter-level eval shadow of `arguments` before the parameter initialisers, for a holder with `DirectEvalInParameters`; RB-6b's review checks it | Leaving it to the implementer: a cell whose outer falls back to f's arguments object reads `object\|function` |
| SP-33 | A paper scan before mk-tree ((xliii)(5) and (xlv) pattern) | Scan the step-e subset files, the vec rows and the probes for case (iii) shapes (a program-level or eval-level `arguments` declaration with a holder or arrow eval boundary at that level that reads or writes `arguments`), and for an arrow eval `var` named like its own parameter; a hit stops to the owner (Q-155-78) | Relying on the [inference] that none exists |
| SP-34 | The K1 binding half (L697-703) | Recorded as a side reading for RB-6b's review; no text change | Amending item 3's K1 sentence now, on an [inference] no answer depends on |
| SP-35 | The departure of re-tracer A (12) | Record it as a departure ((xxxviii) pattern); no retake: the files were read-only copies of R1 blobs, removed, and nothing under `rb6a` was written by it | Retaking the re-trace |

## 11. Owner-reserved points, drafted from NEXT_Q Q-155-78 (nothing asked or decided)

Numbered in the order recommended for asking. Q-155-78 is asked only if SP-33's scan finds a hit; Q-155-81 only if
the session reads 117a's scope otherwise than recommended. Q-155-79 and Q-155-80 need not be asked before RB-6b: their
recommended options change nothing 117a, 77a and 103a have not already set. NEXT_Q stays **Q-155-78** until the
session asks.

### Q-155-78 (conditional on SP-33's scan): a gated input that reaches case (iii) (or, under SP-28's not-taken (a), case (ii))

- **Seen**: [filled from the scan] a step-e subset file, vec row or probe in which a program-level (or eval-level)
  `arguments` declaration, or a Script top-level `arguments` read, stands with a program-scope holder or arrow eval
  boundary that reads or writes `arguments`. 4.3 predicts its move against commit 2 (a holder's read before its block
  reaching the declared binding, toward the edition), and no owner answer admits it.
- **Why it is the owner's**: a move of a gated input predicted only by a re-trace made after runs were seen, beyond
  the seven 117a names ((xliii)(5) pattern).
- **Question**: "3a's re-traced program-scope rule forwards a holder's or arrow eval boundary's `arguments` to a
  program-level declaration of `arguments` where the model binds it, and it moves <file/row> from <commit-2 answer>
  to <3a answer>. Admit it as predicted, or change the rule?"
- **Options**:
  1. "Admit as predicted, by row in a dated text before the first launch" (Recommended). *Costs*: a reading after
     runs were seen stands as a prediction for that row; step d still stops on any other move.
  2. "Keep R-3a-3's no-outer rule in all program-scope cases": 3a then reads `undefined` before the block where the
     model binds a declaration. *Costs*: 3a departs from the model's answer (74a, 53b) at program scope.
  3. "Hold 3a". *Costs*: 3a waits.
- **Blocks**: 3a's mk-tree, if asked.

### Q-155-79: the bridge's Annex B names for an arrow ignore the arrow's parameters (R-3a-6; a fix outside the compiler folder)

- **Seen**: `3a-38` prints `undefined` at `$REF`, c2r and (re-derived) 3a; node and the edition give `number`. The
  cause is in `Broiler.JavaScript.Parser/Bridge`: `Arrow` never declares its parameters
  (`BridgeTreeBuilder.Functions.cs` L57-71), so `RegisterAnnexB`'s parameter test (`BridgeScopes.cs` L203) misses
  them and `VisitBlock.cs` L33-48 hoist a body var that shadows the parameter (6.1).
- **Why it is the owner's**: the fix lies outside the compiler folder (74a, 77a, 103a), and the reading was made after
  the runs were seen.
- **Question**: "Snippet 3a-38 shows that the parser bridge's Annex B names for an arrow ignore the arrow's own
  parameters, so a block function named like a parameter hoists a body var that shadows it. The fix is outside the
  compiler folder. Should 3a keep the base answer, or should the bridge be fixed?"
- **Options**:
  1. "Record as a residual, fix later" (Recommended): 3a keeps `undefined` as an EXPECT row; the gap is named for the
     first commit that takes AB1's rest or the bridge's Annex B names. *Costs*: none now; 3a-38 stays off the
     edition.
  2. "Fix the bridge in 3a": declares a Parser file, needs a path-guard change and its own review, and moves every
     arrow with a block function named after a parameter. *Costs*: 3a leaves the compiler folder (against 77a/103a's
     "now").
  3. "A compiler-side guard in 3a" (`VisitBlock` skips an Annex B name that is the arrow's parameter): inside the
     folder, but a behaviour design-3a does not state, so a third amendment and review. *Costs*: another paper stage.
- **Blocks**: nothing of 3a under option 1.

### Q-155-80: snippets 3a-10 and 3a-21 measure the base's top-level `arguments` read, against their stated intent

- **Seen**: 3a-10's comment says "no global arguments is made"; both snippets' B-1 twins read
  `typeof globalThis.arguments` and MATCH node at `$REF` and c2r. The snippets read `typeof arguments` directly, so
  field 2 measures R-3a-5 (L426), not the property.
- **Why it is the owner's**: changing frozen snippet files, or adding snippets after runs were seen, changes what step
  d compares.
- **Question**: "Snippets 3a-10 and 3a-21 read the identifier `arguments` at a script's top level, so their second
  field measures the compiler's materialised arguments object, while their probe twins test the global property.
  How should the two snippets stand?"
- **Options**:
  1. "Keep the snippets; record the reading" (Recommended): the re-derived EXPECT values `function|object` and
     `param|object`; the property intent is carried by the probe twins; R-3a-5 recorded. *Costs*: none.
  2. "Add property-read twins at a new path": new step-d snippet rows written after the runs were seen; a new
     manifest and reference reading. *Costs*: a reference retake for the new rows.
  3. "Edit the snippets": breaks `rb2b/MANIFEST.sha256` and the snippets' frozen sums. *Costs*: frozen-file change.
- **Blocks**: nothing under option 1.

### Q-155-81 (conditional): whether correcting design-3a's base readings for 3a-38 and 3a-41 is inside 117a

- **Seen**: 117a names three texts for the re-trace (3.3's program-scope paragraph, 3.5 item 2, R-3a-3) and 3.3's
  premise for 3a-48 and 3a-49, and "re-derives each 3a answer". Re-deriving 3a-38 and 3a-41 needs design-3a's
  statements of the base behaviour corrected in 3.2 clause 2's note and in 3.5 item 4's consequence sentence (6.1,
  6.2). No rule changes.
- **Recommended session reading**: inside 117a's "re-derives each 3a answer". Ask only if the session reads it
  otherwise.
- **Question**: "Re-deriving 3a-38 and 3a-41 under 117a requires correcting design-3a's statements of the base
  behaviour in 3.2 clause 2 and 3.5 item 4 (the bridge hoists `arguments` in an arrow over a parameter of that name,
  and the copy-out is blocked by IsAnnexBHoistingBlocked in a function with parameter expressions). 3a's rules and
  answers for other shapes are unchanged. May the second amendment correct those two sentences?"
- **Options**: 1. "Yes, as part of 117a's re-derivation" (Recommended). 2. "Leave the sentences; the expected file
  only". 3. "Hold for a separate dated text".
- **Blocks**: 3a's mk-tree, if asked.

**Note, not drafted as questions** [S]: (a) any re-kinding of the seven (117a's not-taken "Mark them diagnostic
only") is the owner's; nothing here proposes one. (b) Removing R-3a-5 (L426) is a behaviour change outside 3a's rows;
nothing here proposes one (SP-29).

## 12. Departures, and what this text does not do

- **Departure of re-tracer A** [records, as it reported]: at about 13:40Z it wrote six read-only `git show` copies of
  R1 blobs to `/tmp/claude-0/s/800530948112/scratchpad/rb6a2-read/`, outside the allowed folder (sums: 
  `EvalShadowVariable.cs` `9a8a2a2e`, `FastCompiler.CreateFunction.cs` `aa143c44`, `FastCompiler.VisitBlock.cs`
  `81a37ef1`, `FastCompiler.VisitIdentifier.cs` `99c252da`, `FastCompiler.cs` `dd1e880a`, `FastFunctionScope.cs`
  `edd17312`), and removed them at 2026-12-14T13:40:14Z by its `date -u` (the brief's stamp is 13:50Z). Four of the six
  sums equal this package's `read/r1` copies (`EvalShadowVariable.cs` and `FastFunctionScope.cs` have none there). Nothing else was written; no file under `rb6a` was created or changed
  by it. The folder was absent when this stage checked (13:55:56Z). Recorded for the session's ruling ((xxxviii)
  pattern; SP-35).
- This stage itself wrote under `s155/rb6a/` the first amendment's fix round 2 (in place), its pre-fix-2 copy, this
  text, the development expected file and `MANIFEST.sha256` (re-hashed through a transient `MANIFEST.new`, moved into
  place). No `.tmp` file. **A departure of this stage** [records]: while re-hashing, one shell command also wrote a
  one-line list of the manifest's paths to `/dev/shm/rb6a2-list`, outside the allowed folder, and removed it in the
  same command (absent when checked afterwards). It held only relative path names of `rb6a` files, no content. Recorded
  for the session's ruling with re-tracer A's ((xxxviii) pattern; SP-35).
- It does not edit `design-3a.md`, `code-map-3a.md`, `facts-3a.md`, `snippets-3a/*`, the readers or the allow file.
- It decides no owner-reserved point: no change outside the compiler folder, no rule or frozen-file change, no change
  to what a step compares, and no answer read otherwise than 117a directs (section 11 drafts them).
