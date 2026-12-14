# design-3a, RB-6b2 paper corrections (2026-12-14): the paper review's findings on the 124a amendment and the SI-2 mapping

Written 2026-12-14 at RB-6b2 (SJL-15.5 B-1 redo, stage RB-6, B1_STAGE=RB-6) by the stage's implementer, on paper, before
src-r4 and before the remake o3a-r4's mk-tree. It corrects, without rewriting them, two hashed texts of
`rb6a/MANIFEST-rb6b2.sha256` (`a2730d1f…`):

- `rb6a/design-3a-amendment-2026-12-14-124a.md` (`9a1bf750…`), the 124a amendment;
- `rb6a/design-3a-si2-2026-12-14.md` (`4502a5a4…`), the SI-2 mapping.

The 123a record (`70d0e25c…`) is not touched. Where this file and those texts differ, this file governs. Nothing here
changes a design statement, an answer, a row, a residual or a declared path; each item is a reading, a prediction or a
citation. Tags as in those texts: **[code]** src-r3 (`s155/b1/c3a/src-r3`, sums `954e927d…`) unless R1 is named;
**[records]** a filed record at R1; **[inference]** reasoned, not run; **[mapping]** a reading filling the mapping's
detail, with its alternative not taken.

## C-1. SI-2 mapping, section 3.2: where the comparison is made (the review's should-fix)

Add to section 3.2, after "**Where.**" and its three bullets, this reading:

> **[mapping]** The comparison is made at **BlockFunction-first references only**, as SI-2's wording
> (`b1/notes/RB-6b-actions.log` L59: "at each BlockFunction-first reference (TryGetArgumentsRoute's BlockFunction branch,
> and the assignment routes that share it)"), ruling (lii) and this stage's brief give it. design-3a 3.5 item 2 says "the
> 3a entries of every `arguments` reference in the holder"; a reference whose first lowered entry is **SloppyDirectEval**
> takes M2's route (`TryGetArgumentsRoute` L331), and M2's `CheckCrossedBoundaries` compares its chain only up to the
> first BlockFunction entry (L297-298). So a holder whose only references are SloppyDirectEval-first never has its record
> compared beyond that entry.
>
> Example (3a-51): g's `typeof arguments` has entries [P(g) SDE, P(h) BF]. It takes M2's route, which crosses g and meets
> h's cell (Partial: {g} ⊆ {g}). h's body holds no BlockFunction-first reference, so h's record ({} Complete) is never
> compared. Here it would pass either way: the entries after h's BlockFunction entry are {} [inference].
>
> *Not taken*: where M2's walk ends Partial at a holder's cell, also compare that holder's record with the reference's
> entries after that BlockFunction entry (to the next BlockFunction entry). It would cover the SDE-first shape above, but
> it widens SI-2 beyond its accepted wording. No dev input differs under it [inference]: the SDE-first references that
> meet a holder's cell are 3a-33's (g's own cell) and 3a-51's (h's cell), the mapping's 4.1-4.2, and each of those
> holders' records is {} Complete with no SloppyDirectEval entry outward of its BlockFunction entry.

No code follows from C-1 beyond the mapping: src-r4 checks at BlockFunction-first references only.

## C-2. SI-2 mapping, section 5, last bullet: one shape the step-a prediction left out (review nit)

Section 5's last bullet ("a crossed boundary is an SDE scope of the model ... No step-a throw is predicted") reads:

> At RB-6c's step a, every K compile runs the check. A crossed boundary is an SDE scope of the model in every shape but
> one [inference]: a holder that sits in the **parameter expressions of an arrow A whose direct eval is in its body only**,
> where A has parameter expressions. CreateFunction.cs L348-352 marks A a boundary (DirectEvalInBody) before its
> parameters are compiled (L354 on), so the holder's chain walks through A's scope and records A crossed
> (`ArgumentsChain` L408-409), while `EntryReason` (L159-163) gives A's Parameters entry no SloppyDirectEval (the body's
> eval has its own variable environment when parameter expressions exist) and F(A) is not on the holder's scope chain.
> Record {A} Complete against an expected set of {}: half 1 throws, a **K refusal** at step a (or an exception line at D1
> or D2). M2's route has the same exposure already in o3a-r3, for a SloppyDirectEval-first reference in an eval arrow
> inside A's parameters. No snippet of snippets-d-82, no B-1 probe (b1probes-86 lines 79-88) and no bundle probe has this
> shape (the paper reviewer's read of the 32 holder texts; not re-read here), so **no c3a-dev3 throw is predicted**; at
> step a such a shape, if a population holds one, is a possible K refusal for both checks.

The shape is added to RB-6c's step-e scan list beside SI-4's and SI-6's. The mapping is not changed.

## C-3. 124a amendment, section 3, "Where it throws", third bullet: where the frame is pushed (review nit)

The bullet "The frame is pushed in the function's prologue, before its frame-pop try (src-r3 CreateFunction.cs
L330-332). So the RangeError is raised in the callee's prologue. It leaves the caller's call site, which stands inside
the caller's two try regions (2.2)." reads:

> The frame push is the first statement of `sList` (src-r3 CreateFunction.cs L330-332), and `sList` becomes
> `bodyExpression` (`BExpression.Block(sList)`, about L486), the try body. So the push lies **inside** the callee's
> frame-pop try and, under 124a, inside its inner try as well (R1 has the same structure: L325, with the TryFinally at
> L482-484). When `Reserve()` throws the RangeError, it throws inside the callee's own try regions: the callee's finally
> handlers (the empty inner one, then `Pop`, with a token never set) run first, one after another without nesting, as at
> the base; then the caller's, from its call site inside its own two try regions (2.2).

The conclusion of section 3 and the predictions of section 4 do not change.

## C-4. 124a amendment, section 3, "Why the finally form reaches the catch": the stronger evidence (review nit)

After the paragraph citing `ProxyRecursionTests.cs` (L71-78), add:

> **[records]** The repository records the base path working under the shell's budget (16 MiB thread, 4 MiB reserve):
> R1 `docs/roadmap/Phase-0.status.md` L124 (Crypto: "`crash` — Maximum call stack size exceeded" → **ok**) and L134
> ("RangeError: Maximum call stack size exceeded"); `docs/roadmap/Roadmap.status.md` L361 ("4 MiB reserve, so deep
> recursion raises a catchable *"Maximum call stack size exceeded"*") and L629 (Mandreel's RangeError: "the fix
> *working*"). The budget is wired at `Engine/JSContext.cs` L2027 (`Frames.StackUsageLimit = Options.MaxStackUsageBytes`).

The prediction for 3a-24 and 3a-37 keeps its tag **[inference, medium]**.

## What this file does not change

- The 123a record; M1-M5; M5's predicate; the declared paths (the twelve of RB-6a3's record); the message (design-3a
  section 9); the development expected file `b1/c3a/expected-snippets-3a-dev.tsv` (`c23823b0…`).
- The predictions for c3a-compile-3 (0 warnings, 0 errors) and c3a-dev3 (CLEAN; equal to c3a-dev2 except 3a-24 and
  3a-37, which answer `RangeError` with `# exit=0`).
