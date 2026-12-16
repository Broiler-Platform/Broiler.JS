# CI-11..CI-14 rescan of commit 3d's candidate source (b1/c3d/src) against its diff from o3c

Written 2026-12-16 at RB-18 by the source writer, under ruling (lxxiii)(7) ("every 3x paper check rescans all four")
and design-3d 5.4 (its four scan shapes; "the gated stage's paper check repeats the rescan against the candidate's
diff"). Paper only: no build, no run; the code read is src and o3c's blobs (b1/c3d/read/o3c), the diff is
b1/c3d/src-vs-o3c.diff (13902448); the population cross is one inline python3 -I -B run (no script file; cwd b1/c3d;
output by tee into b1/c3d/rescan-o3d-cross.txt f41f00b9) over the per-input class files the design stages made
(rb14/work/design/scan-out-r3 by scan3c-design.js revision 3; rb17/work/read-tests-and-moves/out by the RB-17 tests
reader's scan3d.js; rb17/work/design/scan-out-3d for the 31 drafts), restating design-3d's cross_ci_3d.py classes. No
node run.

## 1. The diff's reach (what o3d changes against o3c)

Under the answers taken (137a: Q-155-102 option 1; 139a: Q-155-105 option 1; Q-155-106 not asked) o3d is the identity
on every list and every kind by construction (design 3.1-3.3; design-check-o3d.md 3):

| Change (design) | Inputs on which o3d's compiled code differs from o3c's |
|---|---|
| DE1/DE2 lists from the model, H1-H4 (3.1.1-3.1.3) | none: equal to the bridge's lists at every site the bridge built (same `Scope` instances, the bridge's projection) |
| the parameter screen (3.1.4) | none: the bridge's non-arrow rule kept (ASV would move only under option 2, not taken) |
| per-iteration record, rebuilt-node record (3.1.5, 3.1.6) | none: the record composes as the pass composed; rebuilt nodes read as empty, as their null list did |
| SC1 kinds, R-3c-3 (3.2) | none: the facts' IsGenerator/IsAsync equal the tree's flags (bridge Functions.cs L41, L54, L91; walk L2060-2061, L2490) |
| fix SI-3, CI-16, (t)'s DE2 part (3.4) | none: L354 reuses L94's lookup; CI-16 is a comment; one pass in place of the lazy second |

The classes where the projection does work, although its answer is equal (design 5.4): VDUP, VFN, FDUP, MIMP, MEXD,
PSV, PEV, STBV, BFN, IFFN, SWFN, FORL, FORIO, FORLC, CATP, CATD.

## 2. The four shapes against the changed code (diff hunks, o3c line numbers)

| Shape | Mechanism (read at o3c d34e5279) | Does o3d's diff touch it? |
|---|---|---|
| **CI-11**: `delete arguments` in a holder arrow at program scope or eval code's top level | VisitUnaryExpression.cs L67-80 | No: the file is not declared and unchanged. |
| **CI-12**: a block-level or switch-case non-lexical `function arguments` at Script or global-eval top level | Resolutions.cs L368-371 (`ScriptAnnexBAliasNames`); ModelFacts o3c L455-477 (`programAnnexBAliasNames`, `IsScriptAnnexBAliasName`); VisitProgram o3c L283-300 (the alias bindings) | No: Resolutions.cs is undeclared; ModelFacts' hunks are o3c L2-7, L323-339, L358-370, L377-408, L433-438, L450-457 (the last deletes `ParameterNamesOf` at L453-454; L455-477 are unchanged context); VisitProgram's hunks are L50-57 and L100-106 only. The Script list is equal by construction (H2 does not apply to a program). |
| **CI-13**: a holder or SloppyDirectEval-first eval arrow in the parameter expressions of an arrow whose direct eval is in its body only | CreateFunction o3c L353-358 (the eval-shadow boundary); Resolutions.cs L272, L442; VisitIdentifier.cs L33, L40-41 (`TryResolveEvalShadow`'s name test) | In text only: CreateFunction's hunk o3c L351-357 rewrites L354 to `isStrictFunction ? null : facts`, the same `FunctionFactsOf(functionDeclaration)` lookup L94 made, not reassigned between (grep of `facts =`: L94 only), so the boundary's checks and values are unchanged ([S] reading of design 3.4/5.4: CI-13 stays at 3e). Resolutions.cs and VisitIdentifier.cs are undeclared. No scope level is added between a function's root and its body block (CreateFunction's push at o3c L122 changes only its arguments). |
| **CI-14**: a chain ending Partial at an existing arrow eval shadow of `arguments` | Resolutions.cs L586-646 (`ArgumentsChain`); VisitBlock o3c L124-128 (the body-scope `arguments` copy); VisitCallExpression o3c L793-830 (`InheritedArgumentsPlanWithCount`'s walk) | The chain: no (undeclared). VisitBlock's hunk is o3c L15-21 (the list's source) only; L124-128 unchanged. VisitCallExpression's hunk o3c L802-809 reads the walked arrow's body list from the model (`DeclarationsOf(arrowBody, s.Function)`), equal to the bridge's list it read (an arrow is not screened; a rebuilt body reads as empty, as its null list did), so the plan's stop on an arrow declaring `arguments` is unchanged. |

## 3. The population cross (rescan-o3d-cross.txt)

| Population (hits files, sha256 8) | CI inputs (by class) | ASV inputs | CI and ASV | CI and a projection class |
|---|---|---|---|---|
| snippets-d-82 (snippets82-hits.tsv dc4b6c77, snip82-hits.tsv 4a171918) | 21 (CI12 3, CI13 1, CI13A 2, CI14 16) | 0 | 0 | 15 (the 3a family: BFN, one also CATP) |
| b1probes-86 (b1probes86-hits.tsv 5c177b1c, b1p86-hits.tsv 471b11ac) | 0 | 1 (ff2-arrow-destructured) | 0 | 0 |
| bundle probes (bundle-probes-hits.tsv 9130363d, bundle-hits.tsv 50d8b2a0) | 0 | 0 | 0 | 0 |
| vectors (vectors-hits.tsv 122abca1, vec-hits.tsv fd77458b) | 0 | 0 | 0 | 0 |
| e-eval/annexb/class-neg (t262-e-hits.tsv ab890588, e-hits.tsv 187da35e) | 2 (CI12, e-eval-neg) | 0 | 0 | 0 |
| snippets-3d drafts (snippets3d-r2-hits.tsv 8975bb0a) | 1 (CI14, 3d-29) | 1 (3d-01) | 0 | 0 |
| **total** | **24** | | **0** | **15** |

The figures equal design-3d 5.4's (snippets-d-82 21, b1probes-86 0, bundle 0, vectors 0, test262 e 2, snippets-3d 1;
no input holds both a CI shape and ASV). The 15 CI inputs with a projection class hold BFN (one also CATP): their
block lists come from `Block` scopes, equal by construction (H1-H4), and their Annex B names from
`AnnexBFunctionNames`, which 3d does not change. CI11 is 0 in every population by the approximate class; RB-6c's exact
counts stand as recorded (b1/c3a/scan-rb6c/scan-output.txt).

## 4. Result

No input holding a CI-11..CI-14 shape is in o3d's reach (the reach is empty under the answers taken, and 0 inputs hold
both a CI shape and ASV, the only class option 2 would have reached), and the diff changes none of the four shapes'
mechanisms in value (section 2). The shapes stay as (lxxiii)(7) places them: CI-11, CI-12, CI-14 at 3e; CI-13 with
the commit that changes `TryResolveEvalShadow`'s name test or the boundary checks, else 3e. Nothing here is a stop, a
design deviation or an owner question.
