# CI-11..CI-14 rescan of o3g's source against o3f (commit 3g, stage RB-30)

Written 2026-12-17 at RB-30 by the source writer, before any build, mk-tree or run, under ruling (lxxiii)(7) ("every 3x
paper check rescans all four") and design-3g 5.5 (`s155/rb29/design-3g.md` `1226563b`). Read against
`b1/c3g/src-vs-o3f.diff` (`77e18cb7`, diff -u per declared file, o3f's blob on the left), whose hunk headers give the
o3f lines each change touches. The code at o3f is the copies under `b1/c3g/read/o3f` (each equal to its blob of
`f95342dc`) and `git show f95342dc:<path>` for the files outside the declared list. Nothing was run but grep, sed and
sha256sum.

## 1. The hunks (o3f lines)

| File | Hunks at o3f |
|---|---|
| `Declarations/FastCompiler.CreateFunction.cs` | L184-L190, L590-L602, L741-L749, L755-L778, L790-L796, L802-L822, L830-L842, L858-L879, L885-L890 |
| `FastCompiler.cs` | L101-L107, L247-L252 |
| `Syntax/FastCompiler.ModelFacts.cs` | L241-L253, L311-L316, L346-L351, L362-L368, L404-L409, L412-L418, L421-L426, L736-L758 |
| `Syntax/FastCompiler.Resolutions.cs` | L17-L24, L111-L119, L133-L138, L143-L149, L162-L173, L201-L252 |

## 2. The four scan shapes

| Shape | Mechanism at o3f (unchanged since o3e, design 5.1's empty `git diff --stat 9c7a5dda f95342dc`) | o3g |
|---|---|---|
| **CI-11** (`delete arguments`) | `Expressions/FastCompiler.VisitUnaryExpression.cs` L67-L81, fallback L83-L85 | **untouched**: the file is not in `paths.txt`; o3g holds o3f's blob |
| **CI-12** (the Script's Annex B alias and `ArgumentsChain`'s program-root guard) | Resolutions L654 (`current.Function == null && current.Parent == null && !isDirectEvalCompilation && hostArgumentNames != null`), the alias test ModelFacts L744-L756, VisitProgram L285-L301 (the alias bindings, in source order) | the guard L654 is outside every hunk (Resolutions hunks end at L252): **untouched**. The alias test **changes in structure only** (design 3.5 (c)): ModelFacts hunk L736-L758 keeps the `string[]` field and adds a `HashSet<StringSpan>` beside it (src MF L822-L825), built from the same `resolutions.ScriptAnnexBAliasNames` in the constructor (src FC L252-L256, the array's construction at src FC L251 unchanged); `IsScriptAnnexBAliasName(AstIdentifier)` calls the new `in StringSpan` form (src MF L832, L837-L843), whose eval-flag guard comes first as before and whose set lookup has the scan's ordinal membership (StringSpan's ordinal `Equals(StringSpan)` and content hash). VisitProgram is not in `paths.txt`: its ordered `foreach` over the unchanged array stays (o3f L287, L290) |
| **CI-13** (the eval-shadow boundary and name test) | CreateFunction L357-L363 (the boundary: `sloppyFacts`, `evalShadowBoundary = cs`); `TryResolveEvalShadow` VisitIdentifier L33-L45 with the `arguments` name test L41 | CreateFunction L357-L363 is outside every hunk (the first CreateFunction hunks are L184-L190 and L590-L602): **untouched**; VisitIdentifier is not in `paths.txt`: **untouched**. **`NameReferenceOf` changes in structure** (design 3.5 (a); Resolutions hunk L201-L252, src RS L216-L252): a dictionary by offset in place of the sorted array's binary search, the same ordinal name check, the same duplicate-offset refusal and message after the same `CheckBlockFunctionEntries` calls (src RS L182-L184); its callers (VisitIdentifier L80, L186, L288, L369; VisitCallExpression L112) unchanged |
| **CI-14** (`ArgumentsChain`, `CheckHolderChain`, `CreateHolderArguments`, VisitBlock's holder entry) | Resolutions `CheckHolderChain` L561-L594, `ArgumentsChain` L626-L696, `CreateHolderArguments` L707-L719; VisitBlock L41-L43 | all at o3f lines after L252, outside every Resolutions hunk: **untouched**; VisitBlock is not in `paths.txt`: **untouched** |

## 3. The population cross

The step inputs are 3f's (design-3g 1, `b1/c3f-g/d/env.txt`), so the CI classes are 3f's, from design-3f 5.4's cross
`rb24/work/design/scan-out/cross-ci-3f.txt` (`e0bc9d8a`, read at this stage): snippets-d-82 CI14 9 and every other CI
class 0; b1probes-86, the bundle, the vectors and e: every CI class 0; overlap total 0. **3g's reach** (design 5.5):
the instruments' core (design 3.2-3.4) 0 on every gated input (both switches off; the 29 fixture rows of
DeferralPopulationTests and CaptureLayoutTests, none of them a CI input); R-3b-4 (a) and (c) every input with a
reference, equal by construction (the same answer per offset; the same alias membership). The copy in MapFunctionFacts
(design 3.1) and `InheritedNames` (design 3.1) feed only the instruments. **Overlap of a changed answer with a CI input:
0.** No mechanism of CI-11..CI-14 is touched by a hunk; two of their neighbours (CI-12's alias test, CI-13's caller
`NameReferenceOf`) change in structure with the same answers, as design 5.5 states.

## 4. Result

The rescan agrees with design-3g 5.5 line for line. Nothing to stop on: no CI mechanism in a hunk, no sixth path, no
change outside the declared paths. The gated stage's paper check repeats this against the candidate's own `git diff`.
