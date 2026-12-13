# Amendment to `rb2a/design-1-1c.md` (sections 3.1, 3.2, 3.3 and 8.1 d), dated 2026-12-12, by the owner's answer 109a: commit 1's `new.target` check of eval code reads the caller model's `InFunction` for a described call

**Written:** 2026-12-12 (machine clock about 18:55Z), at milestone SJL-15 (work package SJL-15.5, the B-1 redo), stage
RB-5a commit 1 resumed. It is written **after RB-5a commit 1's stop was seen**: the candidate o1
`b5e6096cef83e0429d0048ac8281abc8a9d6b62d` (tree `d5a9b28d`, parent `783e5759`), its compile check, its three
development checks `c1-dev1` to `c1-dev3` (each NOT CLEAN on four snippet rows, all 86 B-1 probes passing), the stage
report `b1/notes/RB-5a-1-report.md` (sections 1-8, with drafted questions Q-155-66 and Q-155-67) and the session's
rulings (xxix) to (xxxiv). It is written **before the next development check** (`c1-dev4`) and before commit 1's first
gated step, as 109a requires. **Seen before writing:** `rb2a/design-1-1c.md` sections 3.1, 3.2, 3.3, 8.1;
`b1/c1/o1.diff` (`f5fb0258`), the `DirectEvalSupport.Validate` hunk; `b1/dev/c1-dev3/probes-b1.txt` and
`$REF/d/probes-b1.txt`; the records file's answers 108a and 109a.

**Whose decision.** The owner's answer 109a to Q-155-67, quoted whole from the records file
(`sjl-rest2/common-rules-1118-reconstructed.md`, line 996, byte-exact):

~~~~~text
109a (Q-155-67). "Amend the design, keep the line (Recommended)": a dated amendment to design-1-1c (3.1, 3.2, 3.3 and 8.1 d), written before the next development check, records the line (DirectEvalSupport.Validate, for a described call, the new.target check reads the caller model's InFunction) and that it moves the five ff6-*-newtarget probes; the candidate stays. Not taken: "Remove it, ask at the stop"; "Move it to commit 2".
~~~~~

`design-1-1c.md` itself is not edited (it is a hashed record of RB-2a); this text is read with it. Where the two differ,
this text governs for commit 1 from its writing on. Nothing else in the design changes.

## 1. The line this amendment records

In o1, `Broiler.JS/Broiler.JavaScript.Compiler/DirectEvalSupport.cs`, method `Validate`, after the request is built
(`FastCompiler.EvalRequestFor(...)`) and the eval code parsed with the model on, and before the compiler's own early-error
checks run (`ValidateDirectEvalEarlyErrors(program, allowSuperProperty, allowSuperCall, rejectArguments, rejectNewTarget)`):

```csharp
if (EvalContextEncoding.IsDescribed(inheritedContext))
    rejectNewTarget = !context.InFunction;
```

For a **described** call (`inheritedContext` bit 4 set: the caller's model described it, section 3.3), the compiler's own
`new.target` check of eval code reads the request's `InFunction` flag, which the caller's model gave, so that the
library's parse and the compiler's check read one flag. For a call not described (`inheritedContext` 0: code compiled
against the older `Execute` overloads) nothing changes. The other three flags passed to the compiler's checks
(`allowSuperProperty`, `allowSuperCall`, `rejectArguments`) are unchanged. **Run time is unchanged:** `Execute` still
pushes the **passed** `rejectNewTarget` through `PushDirectEvalNewTarget`, and the emitted constants of
`VisitCallExpression` are unchanged.

## 2. Section 3.1, amended

The not-touched list ("... the `Visit*` checks and `DirectEvalSupport`'s checks (commit 2's), ...") now reads, for
commit 1: `DirectEvalSupport`'s checks (commit 2's) **except one input of one check: for a described call, the
`rejectNewTarget` input of `ValidateDirectEvalEarlyErrors` (the compiler's `new.target` check of eval code) is the
request's `InFunction`, from the caller's model (section 1 above; answer 109a)**. The checks themselves, their code and
their other inputs are untouched; their moves stay commit 2's. The table row of `.../Compiler/DirectEvalSupport.cs` gains:
"`Validate`, for a described call, gives the compiler's `new.target` check the request's `InFunction` (109a)". The
declared paths do not change (18 paths, `b1/c1/paths.txt`).

## 3. Section 3.2, amended

The last sentence ("The compiler's own checks are therefore unreachable for every input the model refuses, and still run
for the inputs it accepts: the deleted checks' moves are commit 2's.") stands, with this addition: **for a described
eval call, the compiler's `new.target` check runs on the request's `InFunction` in place of the passed flag** (109a).
So the five `ff6-*-newtarget` probes of section 6 below are accepted by both the library and that check at commit 1.

## 4. Section 3.3, amended

The sentence "only the **request** reads the model's flags [S]" now reads: **the request reads the model's flags; and,
for a described call, the compiler's `new.target` check of eval code reads the request's `InFunction` (answer 109a)
[owner]. No run-time use reads them.** Its *not taken*, "computing the existing flags from the model, which would move
run-time plumbing (the super value, the `this` binding) with the parse decision in one step", stays not taken: the passed
flags keep their run-time uses (the super value, the shared `this` binding, `new.target` through
`PushDirectEvalNewTarget`), and the constants `VisitCallExpression` emits are unchanged.

## 5. Why (as the stage's report and the review lenses read it; inference from code, recorded with 109a's question)

Every B-1 probe runs inside indirect eval code (the probe prelude's `tt` compiles each probe with `(0, eval)(src)`).
There, `VisitCallExpression` gives a direct eval's `rejectNewTarget` as `DirectEvalRejectsNewTarget ?? true` (unchanged
from `783e5759` in o1), which does not describe the call; without the line, the compiler's own check would still refuse
`new.target` in the five probes below, although the library's parse, with the model's flags, accepts it.

## 6. Section 8.1 d, amended

The **New B-1 probes** cell gains: of answer 108a's nine probes that DIFF at the reference and MATCH from commit 1,
**five are moved by the line of section 1** (this amendment): `ff6-field-direct-newtarget`, `ff6-field-arrow-newtarget`,
`ff6-static-block-newtarget`, `ff6-function-direct-newtarget` and `ff6-key-static-field-in-function-newtarget`; the
other four (`de3-indirect-nested-direct`, `de3-function-indirect-inner-conflict`, `msg-ea0007-function-block`,
`msg-ea0007-indirect-let`) by section 3 as first written. Each is read MATCH against its manifest from commit 1 (99a); a
DIFF stops the step (Q-155-7), as 108a says.

The step-e rows of 8.1 are **not changed**: e-eval-neg (eval texts naming `new.target`: 4 files) and e-class-neg (24
files) are predicted **equal to the reference** as before [inference: outside indirect eval code the compiled call's
flag and the caller model's `InFunction` agree for these shapes]; the line is read there, and a move stops as any move
does (Q-155-7). Step d's vectors, bundle probes and snippets: unchanged predictions.

## 7. What this amendment does not do

- It changes no other line of the design, no declared path, no allow file (commit 1 has none: section 8.4,
  `A3_PREV=ref`), no admission, no v13 script or list.
- It does not change o1: "the candidate stays" (109a). o1 now matches the design as amended (ruling (xxxiii): any
  deviation from the amended design stops the stage before mk-tree; no mk-tree is taken, since the candidate stays).
- It does not decide Q-155-66 (answered 110a; its own dated text is
  `b1/notes/dated/dated-2026-12-12-snippets-diag-110a.md`).
