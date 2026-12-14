# design-3a, dated record (2026-12-14, under answer 123a): the c3a-dev1 overlay rule stands inside design-3a

Written 2026-12-14 at RB-6b2 (SJL-15.5 B-1 redo, stage RB-6, B1_STAGE=RB-6), paper only. It records a ruling and
changes no design statement: `s155/rb2b/design-3a.md` (`1777c696…`) and its amendments (`dddcaf31…`, `1226fca1…`, and
this stage's `design-3a-amendment-2026-12-14-124a.md`) are not amended by it. No run is made for it (123a).

Tags: **[code]** read in the named file (src-r3 = `s155/b1/c3a/src-r3`, sums `954e927d…`, the source of o3a-r3
`f1460ed061b3c0f95a1f056f5504eaae5f09091e`; R1 = `c18743475f697970f1c541e594e15f14213eb58b`, read by `git show`);
**[run]** a recorded check output; **[records]** the stage log.

## 0. The answer

123a (Q-155-82), as the records file states it (`common-rules-1118-reconstructed.md`, owner answer of
2026-12-14T17:34:12Z):

> "Keep it, inside design (Recommended)". The dev1 overlay rule (every eval shadow named `arguments`, all of them 3a's,
> left out of GetWithFallbackVariables' shadowed list for the direct-eval and `with` overlays) is inside design-3a; o3a's
> code for it and c3a-dev2's CLEAN stand. A dated record names the four facts: (1) it reaches M2's arrow-boundary shadows
> of `arguments` (3.3), needed by 3a-45; (2) it changes the content of the `with` fallback overlay that 3.7 keeps; (3) it
> addresses a mechanism the design did not foresee (Register overwriting an initialised binding, not 3.5 item 1's
> uninitialised-cell read); (4) the reading was made after c3a-dev1's runs were seen. No run. SI-1 closed; the (xli)(4)
> departure in (lii) stands as recorded, no retake.

## 1. The rule, as built [code]

src-r3 `Scope/FastFunctionScope.cs`, `GetWithFallbackVariables` (L710-742), gains one test at **L732**,
`|| (variable.IsEvalShadow && variable.Name == "arguments")`, with its comment at L723-726. That is the whole of
`o3a-r2-to-o3a-r3.diff` (`652c09d0`, +5 lines). `GetVisibleVariables` (L670-698) already leaves out every eval shadow
(L685) and is unchanged.

The remake o3a-r4 carries the rule unchanged: src-r4 is a copy of src-r3 plus 124a's and SI-2's changes, and neither
touches these lines.

**Reach.**

- Only eval shadows named `arguments` are affected. Every one is 3a's:
  - The base never makes one. `TryResolveEvalShadow` keeps the base's `arguments` exclusion (src-r3
    `Expressions/FastCompiler.VisitIdentifier.cs` L37, with its comment at L27-28).
  - The only places that make an eval shadow named `arguments` are 3a's:
    - `ArgumentsChain`, at each arrow eval-shadow boundary it crosses (`Syntax/FastCompiler.Resolutions.cs` L408-409,
      L428-432, through `CreateEvalShadow`, FastFunctionScope.cs L1053-1072, `IsEvalShadow = true` at L1066);
    - `CreateCreatedArguments`, a holder's own binding (FastFunctionScope.cs L1089-1107, `IsEvalShadow = true` at L1102).
- No eval shadow of any other name changes, and no ordinary binding changes.

## 2. The four facts

### Fact 1: it reaches M2's arrow-boundary shadows of `arguments` (design-3a 3.3), needed by 3a-45

- design-3a 3.5 item 1 (L606-609) speaks of the holder's own binding ("It is kept out of the compile-time overlay
  (`IsEvalShadow`, `GetVisibleVariables`), as eval shadows are").
- The rule at L732 also leaves out the eval shadows of `arguments` that M2's chain step makes at an arrow boundary. design-3a 3.3 (L433)
  makes these through "`TryResolveEvalShadow`'s chain step", that is, as base-style eval shadows (src-r3
  Resolutions.cs L428-432). Base eval shadows of other names stay in `GetWithFallbackVariables`. design-3a states nothing
  about leaving an arrow's shadow of `arguments` out of it.
- `3a-45-arrow-eval-arguments-with` needed this part: `(() => { eval("var arguments = 1"); with ({}) { return typeof
  arguments; } })()`, entries [`With`, `Parameters`(arrow) SloppyDirectEval], no holder. It answered `object|object` at
  c3a-dev1 and `number|object` (the design's EXPECT) at c3a-dev2 [run: `RB-6b-actions.log` L20 and L34;
  `b1/dev/c3a-dev2-devcheck.txt` a53d9366].

### Fact 2: it changes the content of the `with` fallback overlay that 3.7 keeps

- `GetWithFallbackVariables` is documented as "The bindings a `with` statement must overlay" (src-r3 FastFunctionScope.cs
  L700-709).
- It feeds two overlays' "shadowed" lists [code]:
  - the `with` statement's, through `CaptureWithFallbackShadowedBindings` (src-r3 `Expressions/FastCompiler.VisitCallExpression.cs`
    L688-695), called by `VisitWithStatement.cs` L34 at R1 (not a declared path; unchanged);
  - the direct eval's, through `CaptureDirectEvalShadowedBindings` (VisitCallExpression.cs L665-672, used at L113).
- design-3a 3.7 (L751) says 3a keeps "The `with` lowering (`VisitWithStatement.cs`, its fallback overlay and the run-time
  lookup ...)". With the rule, that overlay's shadowed list no longer holds 3a's own `arguments` bindings. Nothing else in
  it changes.
- `3a-46-holder-with-read` (a holder's cell under `with`) answered `object` at c3a-dev1 and `function` at c3a-dev2 [run].

### Fact 3: it addresses a mechanism the design did not foresee

- **The mechanism the rule fixes** [code at R1, `Broiler.JavaScript.Engine/JSContext.cs`; the diagnosis at
  `RB-6b-actions.log` L22]:
  - The overlay's constructor marks each captured binding `Shadowed` when it is in the shadowed list (L266). For each
    binding that is not shadowed it calls `Register` (L299).
  - Under src-r2 the first list (`GetVisibleVariables`) left 3a's `arguments` binding out, so the enclosing function's
    `arguments` was captured in its place. The shadowed list (`GetWithFallbackVariables`) kept 3a's binding and, by name
    de-duplication, not the enclosing one. So the enclosing `arguments` was captured as not shadowed.
  - `Register` then calls `TryResolveDirectEvalBinding` (L1161), finds the first **initialised** frame binding named
    `arguments` (an uninitialised `EvalShadowVariable` is looked through, L723-729), and overwrites its value with the
    arguments object (`directEvalBinding.Value = variable.Value`, L1163).
  - That binding was 3a's holder cell (3a-01..07, 3a-46) or arrow shadow (3a-45).
- **The hazard design-3a 3.5 item 1 names** is a different one: "the overlay's `globalVars` read takes a variable's own
  `Value` (`E/JSContext.cs` L1639 [code]) and would read an uninitialised cell as `undefined` instead of forwarding"
  (design-3a L607-609; L1639 at 783e5759 is R1's L1672-1673 in `ResolveIdentifierWithoutWithScopes`). That is a read of an
  **uninitialised** cell. The fixed mechanism is `Register` writing into an **initialised** one.

### Fact 4: the reading was made after c3a-dev1's runs were seen [records]

- c3a-dev1 ended, and its devcheck (`39268fce`, NOT CLEAN in nine rows) and devcmp against c2-dev2 (`0a658d6c`) were
  read, in RB-6b's log L20 (stamped 16:15:32Z; the run's exit at 16:08:24Z).
- The diagnosis that made the rule is L22 (16:16:04Z), with the prediction for c3a-dev2 at L23 (16:16:04Z). src-r3's
  changed file has mtime 16:16:04.439Z, the same second (CORRECTION 9, L54).
- `design-check-o3a-r3.md` was listed at 16:16:33Z, mk-tree of o3a-r3 ran at 16:16:34Z, and c3a-dev2 ran after that.
- So the rule's reach (facts 1 and 2) rests on a reading made after the first development check's outputs were seen.
  Ruling (lii) recorded this as a departure from (xli)(4), since the implementer decided it as SP-B3 and spent c3a-dev2 on
  it. 123a keeps that departure as recorded, with no retake.

## 3. How design-check-o3a-r3.md's RESULT is read (CORRECTION 1)

`b1/c3a/design-check-o3a-r3.md` (`bf51b2f7`; cont-listed, not rewritten) ends: "RESULT: no file outside the twelve, no
behaviour the design does not state (the design's own statement in 3.5 item 1 completed), no test change, no change
outside the compiler folder: no stop before mk-tree."

As CORRECTION 1 (`RB-6b-actions.log` L46) states, its middle clause reads:

> 'the design's stated answers for 3a-01..07, 3a-45 and 3a-46 reached by a rule 3.5 item 1 states for the holder's cell
> only; its reach to M2's arrow shadows of arguments and to the with overlay's content is a reading made after c3a-dev1
> was seen, for the session to rule (SI-1; Q-155-82 drafted conditionally)'.

The rest of the RESULT stands: no file outside the twelve, no test change, no change outside the compiler folder. The
design check's table row "Reach" stands as written ("only eval shadows named arguments, every one of which is 3a's").

**After 123a** that reading is closed. The owner ruled the rule inside design-3a, with facts 1-4 as this record names
them. SI-1 is closed, Q-155-82 is answered, and o3a's code for the rule and c3a-dev2's CLEAN stand. The rule is not a
design deviation for RB-6b2's stops ((xxxii)/(xxxiii)): src-r4 keeps it as an inside-design statement, as this record
documents.

## 4. What this record does not do

- It changes no code, answer, expected row or allow-file statement.
- It amends no text of design-3a, and asks for no run.
- It does not rewrite `design-check-o3a-r3.md`, the RB-6b log or the RB-6b report (all cont-listed).
