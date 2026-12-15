# CI-11..CI-14 rescan of commit 3c's candidate source (b1/c3c/src) against its diff from R3

Written 2026-12-15 at RB-15 by the source writer, under ruling (lxxiii)(7) ("every 3x paper check rescans all four")
and design-3c 5.4 (its four scan shapes; "the gated stage's paper check repeats the rescan against the candidate's
diff"). Paper only: no build, no run; the code read is src and R3's blobs (b1/c3c/read/r3), the diff is
b1/c3c/src-vs-r3.diff (8456eec5); the population cross is one inline python3 -I -B run (no script file; output
b1/c3c/rescan-o3c-cross.txt) over the design stage's per-input class files (rb14/work/design/scan-out-r3, made by
scan3c-design.js revision 3, 1ed1a824, under rb14/MANIFEST.sha256 c8f95bf9). No node run: node is not run by hand
outside a listed command file.

## 1. The diff's reach (what o3c changes against R3)

| Change (design) | Inputs on which o3c's code differs from R3's | Scan classes (scan3c-design.js; readers' scan3c.js) |
|---|---|---|
| FF1, the program's term (3.1) | a program whose model strictness differs from R3's directive test: a parenthesised directive | PDIR, PDIRS |
| FF1, the function's term (3.1) | a function in R3-sloppy class code (computed key, static field, a constructor-less class's instance field); a function whose only directive is parenthesised | MOV (MOVN, MOVO, MOVE, MOVB), SFF, SFFN, CKA, CKFN, SCO; PDIR |
| FF4, the composition (3.2.2) | a function or arrow with parameter expressions whose body declares a var or top-level function of a parameter's name | FPEV, FPEVF, APEV, APEVR |
| FF4, VisitBlock L98 (3.2.4) | a non-arrow function with a non-simple parameter list without expressions and a body `var arguments` | NSXA |
| FF6 (3.3) | none: the model's IsAsync/IsGenerator equal the tree's flags (bridge L41, L54, L91; walk L2060-2061, L2490) | - |
| FF2 (3.4) | none: nothing moved | - |

Not in the reach: ASV (an arrow without parameter expressions, R-3c-1): its model environment is single, so the
composition is empty and VisitBlock makes its fresh body binding as at R3.

## 2. The four shapes against the changed code

| Shape | Mechanism at R3 (read at f711a2b0) | Does o3c's diff touch it? |
|---|---|---|
| **CI-11** (SI-4): `delete arguments` in a holder arrow at program scope or eval code's top level | VisitUnaryExpression.cs L67-80 (fold only for a non-arrow `RootScope.Function`), L82-84 (`TryGetStaticIdentifierVariable`, else `DeleteIdentifier`) | No: the file is not declared; no `IsArrowFunction` read changes (R-3c-6 at 3e). The new body bindings are named like a parameter; a holder arrow whose parameter is named `arguments` has no Annex B alias for it (a parameter binds the name), so no holder meets a separate `arguments` binding |
| **CI-12** (SI-6): a block-level or switch-case non-lexical `function arguments` at Script or global-eval top level | Resolutions.cs L368-371 (`ScriptAnnexBAliasNames`), ModelFacts.cs L345-367 (`programAnnexBAliasNames`, `IsScriptAnnexBAliasName`), VisitProgram (undeclared) | No: diff hunks in Resolutions.cs only at R3 L671-681 (HoldsFrameBindings) and in ModelFacts.cs only at R3 L232-241, L257-265, L293-308, L314-328. A Script's FF4 is false (HasParameterExpressions false), so no composition at Script level; the program's FF1 term changes only for PDIR, which no CI-12 input holds |
| **CI-13** (C-2): a holder or SloppyDirectEval-first eval arrow in the parameter expressions of an arrow whose direct eval is in its body only | CreateFunction.cs L346-352 (the eval-shadow boundary), Resolutions.cs L272 (`EntryReason`) and L442 (`CheckCrossedBoundaries`), VisitIdentifier.cs L33 (`TryResolveEvalShadow`, its name test L40-41), L121 | No: no CreateFunction hunk lies in R3 L346-352 (hunks at L89, L135, L252, L270, L329, L404, L426, L458, L499, L518, L533, L993, L1088, L1099); Resolutions and VisitIdentifier's name test unchanged. The composition adds no scope level between the function's root and the body block (bindings in the body block's own scope, VisitBlock L19's push); a new body binding lies inside the boundary, where the walk returns false (VisitIdentifier L60-74) as it did for the parameter |
| **CI-14** (SI-3): a chain ending Partial at an existing arrow eval shadow of `arguments` | Resolutions.cs L586-646 (`ArgumentsChain`, `crossed.Add` L618), L517 (`CheckHolderChain`), L442 (`CheckCrossedBoundaries`); VisitBlock.cs L101 (the body-scope `arguments` copy, lexical-flagged) | Not the chain: the Resolutions hunk is HoldsFrameBindings only. VisitBlock L98's predicate changes only for NSXA (0 in every gated input, readers' scan3c.js); L101 unchanged. New reach recorded: the composition can make a body-scope binding named `arguments` where a parameter is named `arguments` and the environment is separate (3c-29, DIAG; design 3.2.2); it is FPEV/APEV, which section 3 crosses |

## 3. The population cross (rescan-o3c-cross.txt)

Per input, the CI classes (CI11, CI12, CI13A, CI13, CI14) crossed with every class of section 1 (APEV, APEVR, CKA,
CKFN, FPEV, FPEVF, MOV, MOVB, MOVE, MOVN, MOVO, NSXA, PDIR, PDIRS, SCO, SFF, SFFN; wider than the design stage's
cross_ci.py set, which left out MOVE, MOVB, SFF, SFFN, CKA, CKFN, SCO, PDIR, PDIRS and NSXA):

| Population (hits file, sha256 8) | inputs with a class | CI inputs (by class) | inputs in o3c's reach | both |
|---|---|---|---|---|
| snippets-d-82 (snippets82-hits.tsv dc4b6c77) | 22 | 21 (CI12 3, CI13 1, CI13A 2, CI14 16) | 1 (s12-function-kinds, MOV) | 0 |
| b1probes-86 (b1probes86-hits.tsv 5c177b1c) | 7 | 0 | 6 | 0 |
| bundle probes at R3 (bundle-probes-hits.tsv 9130363d) | 3 | 0 | 3 | 0 |
| vectors at R3 (vectors-hits.tsv 122abca1) | 7 | 0 | 7 | 0 |
| e-eval-neg, e-annexb-neg, e-class-neg (t262-e-hits.tsv ab890588) | 50 | 2 (CI12 2, e-eval-neg) | 48 | 0 |
| **total** | | **23** | | **0** |

CI11 is 0 in every population by this approximate class; RB-6c's exact counts stand as recorded
(b1/c3a/scan-rb6c/scan-output.txt: snippets C2all 2, C2 1; test262 SI4 52, SI6 5, C2all 1), none in a holder.

## 4. Result

No input holding a CI-11..CI-14 shape holds a class on which o3c's change is not the identity (0 of 23), and the diff
touches none of the four shapes' mechanisms (section 2). The shapes stay carried as (lxxiii)(7) places them: CI-11,
CI-12, CI-14 at 3e; CI-13 with the commit that changes TryResolveEvalShadow's name test or the boundary checks, else
3e. Nothing here is a stop, a design deviation or an owner question.
