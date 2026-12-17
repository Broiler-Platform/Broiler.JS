# RB-31 paper check: R4, the docs-only records commit over commit 3g (SJL-15.5 B-1 redo, B1_STAGE=RB-31)

Written 2026-12-17 (paper check, read only; folder `s155/b1/r4/` and `s155/b1/r4/work/` made at 2026-12-17T20:48:13Z by
`date -u`, absent before: the `mkdir -p` call's own `ls`). Nothing was built, run, launched or committed. There was no
fetch, no dotnet, no node and no v13 script run. Git was read-only (`GIT_OPTIONAL_LOCKS=0`; `show`, `log`, `diff`,
`grep`, `ls-tree`, `rev-parse`, `cat-file`, `hash-object` without `-w`), plus one `git ls-remote origin`. `config-v13.sh`
was not opened in any form. Written: this file and, under `b1/r4/work/`, the draft and check files named in section 6.
Paths are relative to `sjl-rest2/s155/` unless absolute. `WT` is `/home/user/js-sjl155`; `o3g` is
`0d4460883911a0fed2708ecb2187071aa5168d23`.

**Result in one line.** R4's contents are settled by the designs, answers and rulings, with sixteen session points
(section 4), none owner-reserved in a way that blocks R4: **stop_needed: false**, no owner question for R4. The next v13
change (a one-hop allowance for commit 4 over R4, `B1REF_COMMIT_ORDER` for commits 4.., M-1) is owner-reserved in form
and is drafted for the later stage only (OP-14, section 5); R4's own `docs_hops` call is evidence, not a stop.

## 0. What was read, and the facts checked

- **Records** `sjl-rest2/common-rules-1118-reconstructed.md` `f3ac17ee` (1187 lines): 59b by R2's note; 117a-159a
  (L1044-L1182); rulings (xl)-(cii) (L1015-L1187), especially (lvii)/(lviii) L1079-L1081, (lxx)/(lxxi)/(lxxiii)
  L1112-L1118, (lxxxi) L1142, (lxxxiii) L1148, (xcviii)-(cii) L1179-L1187; reading (p) (merged 12-05 dated file L52,
  as R2's paper check 1(d) quotes it: it owes one row, commit 1's `Execute` overload, filed by R1); reading (u) L1122.
- `sjl-rest2/plan.md` `d5da36c6` (165 lines; L165 is RB-31's launch, appended by the session); `rb30-wf-output.md`
  `17818191` (its gated verifier's next_facts L494: R4's items 1-9, each re-verified below).
- **The model**: `rb7-wf-output.md`, `rb12-wf-output-paper.md`, `rb12-wf-output.md`; `b1/notes/RB-7-report.md`,
  `RB-12-report.md` `323aedcf`, `RB-12-actions.log` `4e5ad281` (CORRECTIONs 1-2 and fix SI-1/SI-2 at lines 34-35,
  46-47); `b1/r2/*` and `b1/r3/*` (paper-check-rb12.md `e4efb7cc`, paths, src-sums, mk-tree-r3, pathguard-r3,
  msgcheck-r3, greps-r3, freeze-r3, docs-hops-r3, ff-bundle-r3, r3-id, readonly-checks-r3, message-r3 `82e026c7`).
- **Designs and dated texts**, each sha256 recomputed and equal to the records: 3c `rb14/design-3c.md` `a7e2a1fa`;
  3d `rb17/design-3d.md` `bc7601af`; 3e `rb20/design-3e.md` `dbd571f5` with `rb22/design-3e-addendum-2026-12-16-c1.md`
  `74f7eac1` (c0 `642cd921`); 3f `rb24/design-3f.md` `f05dd7a5` with `rb26/design-3f-addendum-2026-12-17-c6.md`
  `bfa7a81c` (c0 `57562bbf`, c2 `745d4bb6`, c3 `ef0ac616`, c4 `c3e56458`, c5 `4ee94516`); 3g `rb29/design-3g.md`
  `1226563b`; the re-plan `rb13/replan-b1c2b-2026-12-15.md` `c1169db4` (3.6, 4, 5.3, 7); `rb8/carried-items.md`
  `70fac28f` (CI-25, CI-26); and every text in 1(h).
- **The commits** (read-only git in WT): messages of 3c..3g (`git log -1 --format=%B`); `git show --stat` of each; the
  `+`/`-` lines holding `public` or `protected` of each diff; README and public-api blobs at R3 and o3g.
- **v13** (by explicit name; `config-v13.sh` not read): README, `spec-v13.md` 1.2 item 8, 5.8 (L1239-L1257), the
  `DOCS_HOP_ONE_IDS` notes (L143-L152, L381-L386); `lib-v13.sh` `docs_hops` (L288-L333); `greps-v13.sh` (whole: the
  `LABELS` pattern at L20); `msgcheck-v13.sh` (whole); `mk-tree-v13.py` docstring. merge-v13.sh is not used by R4.
- **Facts checked (read only, 2026-12-17T20:48:17Z-20:55:55Z by `date -u`):**
  - WT: HEAD = `sjl-15-5` = o3g, tree `788173ac`, `status --porcelain --ignored` 0 lines; first parents o3g, o3f
    `f95342dc`, o3e `9c7a5dda`, o3d `34e40da4`, o3c `d34e5279`, R3 `f711a2b0`, 3b `541ebb42`, R2 `52425115`, 3a
    `5f29310f`.
  - `ls-remote` (broiler.js origin): backup `b1b2c5385a0e819b85edd3194f5896ba9c69ae9d`, main `18345e2b`; no
    `sjl-15` ref (grep of the ls-remote output). `b1b2c538` is in broiler.js's local store (`cat-file -t`: commit),
    so `backup-v13.sh` takes no fetch. broiler.js HEAD `18345e2b`.
  - `git diff --name-status f711a2b0 0d446088 -- docs` gives 0 lines: README is blob `113c2915` (1640 lines, LF) and
    public-api blob `829eabab` (940 lines) at both R3 and o3g. R3's 3b section is L1560-L1640.
  - Sums: cont list `aa6d29c3` (10714 lines); trailers.txt `46abfaae`; running-stages.txt `4f2fb731` ('none
    2026-12-17T20:29:20Z'); gated.txt 'none 2026-12-17T20:21:40Z'; lib-v13.sh `b2ef6fe9`; admit-v13.tsv `57368f73`;
    MANIFEST `a14f1e78`; bundle `8d8ccfb3`; actions-v13.log 43382 lines; launch-events.log 405; `b1/notes/plan.md`
    `019a23f7`; RB-30-report-B.md `9b99fa96`; RB-30-actions.log `ac17e86e`. `ls /dev/shm`: `rclone-vfscache` only
    (the restart's, SI-5).
  - **The RB-30 gated verifier's six read-only slips are not yet in actions-v13.log**: its last lines (tail -6) are the
    RB-30 part B review fixer's DEPARTUREs stamped 2026-12-17T20:39:28Z, and `grep -n 'gated verifier\|gverify'`
    gives its last hit at L41985 (RB-28's). They are recorded late by lib dep first (section 3 step 1).

## 1. R4's contents

R4 changes two paths, both docs: `docs/evidence/sjl-15-001/README.md` and `docs/public-api.md`. No dated text is filed
(1(h)). Placement: re-plan c1169db4 section 4 option A and ruling (lxxiii)(1) (R4 after 3g carries 3c-3g's notes,
their public-api rows, the names of their texts and (lxxi)(1)-(2)'s corrections); ruling (cii).

### 1(a) The README notes recording commits 3c, 3d, 3e, 3f and 3g

- **Form and place: R3's.** R3 appended one `###` section after R2's, dated "noted <the records commit's date>" (R2
  noted 3a, made 2026-12-14, as "noted 2026-12-15", its own date). R4 appends, after one blank line following R3's
  section (as corrected in 1(b)), five commit sections (3c, 3d, 3e, 3f, 3g) and one closing section for the series,
  each "noted 2026-12-17" (OP-1, OP-3), in R3's paragraph heads: what it takes, its moves, how it was made (where a
  design was revised), what it leaves, the texts behind it; the closing section carries the R4-wide items (1(c)-1(g))
  and the "Corrected in place by this commit" paragraph that R3 kept in its own note.
- **Sources.** What each commit does: its design (2, 3, 5), its addenda (3e: c1 A-E; 3f: c6 B, C.1-C.4, H.4, I, J),
  its commit message (read above) and its gated stage's report of record (RB-16b, RB-19, RB-23, RB-28-report-B,
  RB-30-report-B). The owner answers 131a-159a from records L1119-L1182.
- **Constraints (greps-v13 L20 `LABELS` over R4's added lines, and msgcheck's patterns).** No `.cs:N`; no residual name
  `R-<n><x>-<n>`; no `b1/`, `c-35c`, `e-eval-neg`/`e-annexb-neg`/`e-class-neg`, `dev-` or step-folder label; no scratch
  path; no model identifier. So residuals are described, never named; the e step's populations are named in words.
- **Owner answers: quoted exactly where quoted (OP-2).** Every chosen label is quoted byte for byte. A whole answer is
  quoted only where it holds no greps label: 131a (records L1119, 545 chars), 133a (L1121), 148a (L1164, up to "V042.")
  and 157a (L1182, up to "taken."), each checked by `work/quotes2.py` and a joined-text count of 1 in the draft. These
  answers hold greps labels and are quoted by label only, their content worded: 134a (`R-3c-8`), 136a and 147a
  (`c-35c`), 137a (`R-3d-1`), 142a (`R-3a-4`, `R-3b-14`, `R-3e-9`), 146a (`R-3e-9`), 154a (`R-3f-7`), 156a (`R-3d-4`,
  `R-3e-6`), 159a (`R-3a-4`, `R-3b-14`, `R-3e-9`).
- **Code names cited, each verified at its commit by `git grep -w` over the compiler folder (count of hits):**

  | Commit | Names (hits) | Gone at that commit (hits before -> at) |
  |---|---|---|
  | 3c `d34e5279` | `MapFunctionFacts` 3, `SeparateVariablesOf` 2, `HasSeparateVariableEnvironment` 7, `IsStrict` 8, `IsAsync` 21, `IsGenerator` 19 | `HasUseStrictDirective` 4 -> 0, `IsUseStrictDirectiveLiteral` 2 -> 0 |
  | 3d `34e40da4` | `DeclarationsOf` 7, `IsGeneratorFunction` 7, `IsAsyncFunction` 5, `TryCreate` 2; the model's `Scope.Declarations` (library PublicAPI.txt `Scope.get_Declarations`) | `ParameterNamesOf` 1 -> 0 |
  | 3e `9c7a5dda` | `ArgumentsNeeded` 7, `ArgumentsMapped` 7, `DirectEvalOrWithWithin` 9, `AnnexBAlias` 2 | `MentionsArguments` 6 -> 0; `ParametersContainDirectEval`, `BodyContainsDirectEval` 3 -> 0 |
  | 3f `f95342dc` | `NamedEvaluationName` 7, `NamedEvaluationKey` 4, `IsNamedEvaluation` 7 | - |
  | 3g `0d446088` | `RecordDeferrability` 2, `PredictCaptures` 2, `FreeNames` 9, `FunctionNameReferenced` 5, `TryResolveFreeName` 5, `GlobalNameHasStorage` 2, `MapNameReferences` 2, `NameReferenceOf` 7, `IsScriptAnnexBAliasName` 5, `TryResolveBinding` 2, `DirectEvalOrWithWithin` 10 | - |

  The model members are in `Broiler.ECMAScript/Broiler.ECMAScript.Frontend/PublicAPI.txt` at o3g (`FunctionFacts`
  `IsStrict`, `IsAsync`, `IsGenerator`, `HasSeparateVariableEnvironment`; `EnvironmentFacts` `ArgumentsNeeded`,
  `ArgumentsMapped`, `DirectEvalOrWithWithin`, `FunctionNameReferenced`; `SemanticModel` `AnnexBAlias`, `FreeNames`,
  `Captured`, `NamedEvaluationName`, `NamedEvaluationKey`). `IsIfClauseFunction` is a declaration's member the
  compiler cites in comments only; the note does not name it. `FreeNameScan` is not named (described as "the
  compiler's own free-name scan").
- **Draft (exact words, wrapped at 120 by `textwrap` greedy, no hyphen breaks; `work/readme-r4-wrapped.md`
  `92af82a2e5f6fef2646fcc8e372e03629a2f2b465f69235b19be1c8937e7ca7d`, 286 lines, max 120 columns, ASCII only, 0 `.cs:N`
  and 0 `LABELS` hits by `work/check_draft.py`).** If R4's sources are written on another UTC date, each "noted
  2026-12-17" (six) and the two public-api headers take that date, and only the predicted sums in section 3 change.

  ```markdown
  ### SJL-15.5's commit 3c: its cut-over record (noted 2026-12-17)

  Filed by SJL-15.5's records commit over its commit 3g, on the work package's branch `sjl-15-5`, with the notes below on
  commits 3d to 3g and on the close of the series. Commit 3c is the third of the consecutive commits that the session's
  reading (s) of 2026-12-06 lets commit 3 be made as, "one row family each", and the first of the five that the owner's
  answer 131a of 2026-12-15 orders after commit 3b: "Five families (Recommended)" - 3c function facts (strict mode,
  separate parameter environment, async/generator kind); 3d declarations and scopes; 3e the arguments object, the
  compiler's own direct-eval scans and the remaining Annex B aliases, with 3a's open leftovers; 3f NamedEvaluation names;
  3g binding resolution for the two measurement tools, plus free names. Any unlisted answer change stops to you. 3a and 3b
  each stopped once; 3e carries that risk most. The timing step has no leniency from 3c on, so at least one timing stop is
  likely. This note is commit 3c's cut-over record.

  **What 3c takes.** Rows FF1, FF4 and FF6 (row FF2 has nothing left to move). Strictness: a function's and the program's
  `FunctionFacts.IsStrict` replaces the compiler's directive test, which is deleted with its literal test; the program
  keeps its module and forced-strict terms, so the parse goal still decides nothing, and a parenthesised "use strict" is
  no longer read as a directive. A function written in a class's computed key, a static field's initialiser or an instance
  field's initialiser of a class without a constructor is strict, as class code is. The separate variable environment:
  where the model's `FunctionFacts.HasSeparateVariableEnvironment` says a function's variable environment is separate, a
  body var or top-level function declaration named like a parameter gets a binding of its own, starting from the
  parameter's value or the function object; the names are the model's declarations of the body that are parameter names,
  copied once per compile by `MapFunctionFacts` and handed over by `SeparateVariablesOf`
  (`Syntax/FastCompiler.ModelFacts.cs`), as the owner's answer 134a chose: "Model's declarations at 3c (Recommended)".
  Kinds: the model's `IsAsync` and `IsGenerator` replace the tree's flags where the compiler holds the function's facts,
  with the same values. No member is added to the model, and the library commit stays `159fd811`.

  **Its moves.** At its step d, probe V010 (`2,2` to `2,1`) and vector `ff4/0002` moved toward the specification's answer,
  as its reviewed design and answer 134a listed them; two rows of its allow file named them, and the other steps were
  equal to commit 3b's. The changes no step input observes are named in its message, as the owner's answer 135a directs
  ("Own diag run (Recommended)"): one separate run of the design's 30 draft snippets gave the specification's answer on
  every row that decides or is expected, and on its diagnostic rows the answers the design predicted. Its step c failed
  its timing test once at its first taking (9.4 times, 2956 ms against 315 ms) and passed on the same binary's rerun
  (11.253 s); the owner's answer 136a chose "Host timing, continue (Recommended)" for commit 3c only, and its later steps
  and the commit followed.

  **What 3c leaves.** An arrow without parameter expressions whose body declares a var of a parameter's name keeps a body
  binding of its own (corrected at commit 3e, below); the strictness of a class key's or field's own expression, outside
  any function, which keeps the surrounding mode; strict eval code's own environment, which keeps the compiler's test; a
  generator's body bindings, made after its first resumption, so a separate binding is seeded then and not at the call;
  the compiler's numeric-local parameter walk, for the later compiler cleanup; FF6's other sites, which commit 3d takes;
  and FF6's arrow and class-kind reads and the Annex B arrow sites, which commit 3e takes or places (below).

  **The texts behind it.** The redo's design of commit 3c (2026-12-15), its two-row allow file, the draft and the filled
  question on its step-c stop, the dated owner-route text under answer 136a and its step-c owner record name no filing in
  this bundle. They stay on the backup branch `claude/busy-lamport-m3yprr-sjl155-backup`, as the notes above say of the
  texts of commits 1 to 3b.

  ### SJL-15.5's commit 3d: its cut-over record (noted 2026-12-17)

  Commit 3d is the second of 131a's five. This note is its cut-over record.

  **What 3d takes.** Rows DE1, DE2 and SC1. One pass over the model's scopes (`Scope.Declarations`), made once per
  compile, gives each program, function body, static block, block and switch its declared names in source order, each once
  (`DeclarationsOf`, `Syntax/FastCompiler.ModelFacts.cs`); every hoisting-list read of the lowering reads these lists, and
  the separate bindings of commit 3c come from the same pass. The for-loop pass keeps its output tree as it was and
  records, for each per-iteration block it builds, the loop's names and the body it replaced, so that the lowering
  composes that block's names from the model too. A function's generator and async kinds reach its scope
  (`FastFunctionScope.IsGeneratorFunction` and `FastFunctionScope.IsAsyncFunction`, passed to the scope's constructor),
  its statements and the numeric loop planner from the model's facts. An unused parameter-name helper is deleted.
  `docs/public-api.md` gains, in this commit, a row for `FastFunctionScope`'s two new properties and its constructor's two
  new parameters.

  **Its moves: none.** Every step was equal to commit 3c's, row for row, and its step c passed its timing test at its
  first taking. The design's 31 draft snippets were run once on commit 3c's build and once on commit 3d's candidate and
  were equal row by row, as the owner's answer 138a chose ("Diag runs on both (Recommended)"). One of them, 3d-06, the
  order a Script creates its global var and function bindings in, prints `td06a,td06b,td06c` at commits 3c and 3d where
  the specification's answer is `td06b,td06a,td06c`; 3d moves nothing on it, and it is recorded here as a known answer
  that differs from the specification's, on no gated input.

  **What 3d leaves.** The arrow's body binding of commit 3c, which 3d keeps as the owner's answer 137a chose ("Keep;
  correct at 3e (Recommended)"); the compiler's own lexical-name collectors, the for-loop pass's lists and the scope
  pushes that differ harmlessly from the model's scopes, for the lowering commits 4 to 9; the tests of eval code's own
  scope, for commit 10 (below); and the parser bridge's lists, which the bridge still builds and the for-loop pass still
  copies into its output tree, with the blocks the pass rebuilds without their lists, until the bridge goes at commit 10,
  as the owner's answer 139a chose ("Keep to commit 10 (Recommended)").

  **The texts behind it.** The redo's design of commit 3d (2026-12-16) names no filing in this bundle; it stays on the
  backup branch.

  ### SJL-15.5's commit 3e: its cut-over record (noted 2026-12-17)

  Commit 3e is the third of 131a's five. This note is its cut-over record.

  **What 3e takes.** Rows FF3, FF5's rest and AB1's rest, with commit 3a's open leftovers. The arguments object: a
  function makes its binding at entry where the model's `ArgumentsNeeded` says the object is needed and a direct eval or
  with can reach it, maps it where `ArgumentsMapped` says it is mapped, and keeps its parameters out of raw locals and
  itself out of tier-up only where the object is mapped or needed, or a var named `arguments` shares it; a Script has no
  arguments object, and a module wrapper given argument names keeps its own. The compiler's own scans for a direct eval
  are deleted: a function whose code holds a direct eval or a with keeps its locals out of raw locals by the model's
  `DirectEvalOrWithWithin`. The Annex B var bindings a block function's evaluation sets are the model's aliases
  (`AnnexBAlias`), per function and for the Script, and an if clause is a function declaration where the model's
  declaration says so. A body var or function named like a parameter of an arrow without parameter expressions is that
  parameter's binding, as the owner's answer 140a chose ("Correct all at 3e (Recommended)"), which corrects commit 3c's
  arrow binding. `FastFunctionScope.MentionsArguments`, which the deleted scan set, is removed, and `docs/public-api.md`
  gains, in this commit, a row for it. The performance tests' phase 3 architecture test, outside the compiler's folder,
  names the fact the storage gate reads, as the owner's answer 143a chose ("Update it in 3e (Recommended)"); it passed (5
  of 5) on commit 3e's candidate.

  **Its admitted moves.** At its step d, seven snippets of its inputs and one B-1 probe moved, each toward the
  specification's answer, as the owner's answers 140a and 141a ("List all (Recommended)") listed them: a block function
  named like an arrow's parameter (`s12-function-kinds`, 3a-38), a Script's `arguments` (3a-10, 3a-21), a block function
  named `arguments` in a function with parameter expressions (3a-41), a direct eval in a class heritage
  (`s12-offset-key`), a global eval's function withheld by a later `let` (3b-17, which returns to the reference's answer,
  so the known wrong answer commit 3b admitted is gone), and a destructured arrow's body var (probe
  `ff2-arrow-destructured`). A dated text of 2026-12-16 under answers 140a and 141a admitted the six that differ from the
  reference's answer, with a new development expected file and a new reference list for the B-1 probes, and seven rows of
  the allow file named the seven snippets. Its step c failed its timing test once at its first taking (9.2 times, 5068 ms
  against 554 ms) and passed on the same binary's rerun (17.51 s); the owner's answer 147a chose "Host timing, continue
  (Recommended)" for commit 3e only, and the test tool's owner route was made per commit before its step d.

  **How it was made.** Its design's 29 draft snippets were run on commit 3d's build and on commit 3e's candidate, as the
  owner's answer 144a chose ("Diag runs on both (Recommended)"). The runs differed from the design on four rows, and a
  dated addendum of 2026-12-16 restated them, as the owner's answers 145a ("Dated addendum (Recommended)") and 146a ("List
  it, 3g (Recommended)") chose: 3e-08's second field is `object`, the edition's answer; 3e-09, a direct eval in a
  parameter initialiser against the body's var, prints `1,2|number,3` at commits 3d and 3e where the specification's
  answer is `1,2|undefined,3`, a known answer that differs from the specification's, on no gated input; 3e-22 has no move;
  and one further change, from one answer away from the specification to another, is listed: an arrow nested in a
  function, whose own body declares `var arguments` with no block function of that name, still shares the enclosing
  function's object where the specification gives the arrow a binding of its own, and since 3e that object is unmapped
  there, so the arrow's writes and reads no longer reach the function's parameter (two forms: 9 to 1, and 2 to 1, where
  the specification's answer is a TypeError), on no gated input.

  **What 3e leaves.** The copy-out's own blocking test and target search for names other than `arguments`, for the
  lowering of statements (commits 4 to 9); the eval code's own Annex B path and the eval-argument write scan's arrow
  tests, with the eval-code group at commit 10; and the items the owner's answer 142a ("Place at 3g (Recommended)") sent
  to commit 3g's design, placed after 3g by answer 159a (below).

  **The texts behind it.** The redo's design of commit 3e (2026-12-16), its dated addendum of 2026-12-16 and that
  addendum's correction, the dated admission text under answers 140a and 141a, the development expected file and its
  draft, the reference list of the B-1 probes, the seven-row allow file, the draft and the filled question on its step-c
  stop, the dated owner-route text under answer 147a and its step-c owner record name no filing in this bundle. They stay
  on the backup branch. The admission text under answers 140a and 141a goes, with those under answers 125a and 129a, with
  the redo's admission files to a later records commit.

  ### SJL-15.5's commit 3f: its cut-over record (noted 2026-12-17)

  Commit 3f is the fourth of 131a's five. This note is its cut-over record.

  **What 3f takes.** Row NE1's commit-3 cell. The lowering reads the model's named-evaluation answers
  (`NamedEvaluationName` and `NamedEvaluationKey`, copied once per compile; `IsNamedEvaluation`,
  `Syntax/FastCompiler.ModelFacts.cs`) in place of its own test for where a name is passed: a var, let or const declarator
  passes the model's name to an anonymous function or arrow explicitly, an assignment or logical assignment to a name
  passes it to an anonymous function, arrow or class explicitly, and object-literal values and class fields are named
  where the model says a name is passed. The class name an anonymous class takes before its static elements comes from the
  model at a declarator, as before, and the declarator adds no second naming call for it; the re-plan's class-creation
  site is read as met through its inputs, as the owner's answer 149a chose.

  **Its admitted moves and listed changes.** At its step d, probes V039 (`""` to `"f"`), V041 (`""` to `"a"`) and V042
  (`""` to `"x"`) moved toward the specification's answer, as rows of the admit list already named them, and three rows of
  its allow file named them; the other steps were equal to commit 3e's, and its step c passed its timing test at its first
  taking. The owner's answer 148a chose: "List all (Recommended)" - 3f names at every site design-3f 3.9 lists (L1-L7
  toward the specification, A1 away); the commit message and the records commit list each change; the gated steps move
  only V039, V041, V042. Toward the specification, each on no gated input but the three probes (four vectors hold the
  Script-level direct-eval form and keep their answer): a top-level var declarator of an anonymous function, arrow, async
  function or generator in indirect-eval code, and a logical assignment to such a var; the same declarators and logical
  assignments in a direct eval's code inside a function, for a var new to the function, and at a Script's top level, for a
  var new to the Script, where the Script declares a binding of its own; a function's plain local var, parameter or
  function declaration's binding, or a class static block's plain var; a var inside with stored to the object, and a
  logical assignment to a with object's or the global object's property; a const for-loop head's binding, a function,
  arrow or class assigned or logically assigned to it in the head's test or update, and a class so assigned in a let
  head's update, which took a temporary's name or none; an eval shadow's write, and a write to `arguments` through its
  holder's binding, where the forwarded store does not name; and a logical assignment, or such a write, to a read-only
  binding (a function expression's own name, a const, a class's inner name or an import), which named nothing before. Away
  from it, at a logical assignment and at an eval shadow's or an `arguments` write by plain assignment, not at a
  declarator: an anonymous class whose own name property, set by a static element or a static block, has the string empty
  or "native" (a Symbol with no, an empty or a "native" description, or an object converting to one of them, included) now
  takes the assigned name where the store does not itself name it, a read-only binding included, and an object held there
  is converted to a string at least once more, which can run user code, so a conversion that throws now throws, and a
  cyclic one recurses without end. These are restated, with every effect a code reading found (a source name `native`,
  which the runtime's placeholder test still reads as no name, among them), by the dated addendum of 2026-12-17 and its
  revisions under the owner's answers 151a ("Trace, then addendum (Recommended)"), 152a ("Functions only at declarators
  (Recommended)"), 153a ("List both under A1 (Recommended)"), 154a ("List them, no code (Recommended)") and 155a ("List
  reach-0, no stop (Recommended)"); its last revision is the addendum of record. The design's 17 draft snippets were run
  on commit 3e's build and on commit 3f's candidate, as the owner's answer 150a chose ("Diag runs on both (Recommended)").

  **What 3f leaves.** With the commit that lowers functions and classes on the shared tree (commit 6), as the owner's
  answer 149a chose ("With NE1's commit 6 (Recommended)"): a destructuring default's own naming rule (a default to a
  parenthesised identifier is still named, where the specification names nothing); the class name before static elements
  at the other sites (the negative class population's default-export row, which fails at the reference and at commits 3e
  to 3g alike); literal-key name strings; and the module default export's naming test. Open: a name that a binding store
  gives outside named evaluation (a catch binding, a for-of binding, a pending value from an array), outside the
  compiler's folder; the eval shadow's parenthesised logical target, which adds no clear; the runtime's placeholder test,
  outside the compiler's folder, which reads a class's own name and converts it, the cause of the change away; the right
  side of a logical assignment to a name, compiled once for the with branch and once for the dynamic branch; one over-wide
  comment line in the assignment visitor; and seven of 3f's comments that cite row NE1 without an answer number.

  **The texts behind it.** The redo's design of commit 3f (2026-12-16), its dated addendum of 2026-12-17 and that
  addendum's five revisions, the remake text and the restated predictions of its draft snippets, and the three-row allow
  file name no filing in this bundle. They stay on the backup branch.

  ### SJL-15.5's commit 3g: its cut-over record (noted 2026-12-17)

  Commit 3g is the last of 131a's five and of the commit-3 series. This note is its cut-over record.

  **What 3g takes.** Row RS1's `TryResolveBinding` half and row FC1's commit-3 cell, in the two off-by-default instruments
  that classify function sites for deferral (`RecordDeferrability`) and predict a deferred body's captures
  (`PredictCaptures`), both in `Declarations/FastCompiler.CreateFunction.cs`. A function's free names, the kind of each
  name's binding, whether its body may reach bindings by a name its text does not hold, and whether a named function
  expression's own name is used are the model's (`FreeNames`, `DirectEvalOrWithWithin`, `FunctionNameReferenced`), copied
  once per compile with the other per-function facts; a free name's binding is looked up only where the model's kind says
  this compile holds one (`TryResolveFreeName`, `GlobalNameHasStorage`), and the binding itself stays the lowering's,
  found by name. The compiler's own free-name scan stays, with no caller on the compile path. The name lookup keeps one
  answer per identifier offset in a dictionary, and the Script's Annex B alias names also in a set (`MapNameReferences`,
  `NameReferenceOf`, `IsScriptAnnexBAliasName`), the performance revision carried since commit 3b.

  **Its moves: no program's answer.** Every step was equal to commit 3f's, row for row; its step c passed its timing test
  at its first taking; one launch of the e step's Annex B population was ended by a container restart, with no answer, and
  was taken once in full afterwards. The instruments' counts change where the model and the old scan differ, as the
  owner's answer 157a chose: "List them, no stop (Recommended)" - the changed deferral and capture-check counts are
  instrument counts, not answers; named in the message and R4; the two unsafe ones (arrow this no longer a capture; a
  closure in a const/using loop head test or update missed) recorded as residuals for commit 10; any program-answer or
  gated move still stops; the RS1 field-5 reading (the model kind decides which names hold a binding; the binding stays
  the lowering by-name lookup) taken. Named here: a named function expression's own name used only in nested code,
  defaults and computed keys in a var pattern, a name read before a let of the same function, class names and class member
  keys, `this`, a parameter default naming a later parameter or `arguments`, block functions with no Annex B var binding,
  lexical declarations in a switch case, an optional call of eval, the order of the free names, and a const or using loop
  head's closure in its test or update; and a global name without storage that the lowering registers anyway, which would
  move from bound to unbound, a form no input is known to hold. Two of these move a count away from its safe side: an
  arrow's use of `this` is no longer charged as a capture, and a closure in the test or update of a const or using loop
  head is looked up by its source name, which the loop's rewrite has renamed.

  **The deferral instruments' tests.** The instruments are off by default, and step c is the only gated step that runs
  their tests (step b runs the capture-layout tests, not the deferral-population tests). As the owner's answer 158a chose
  ("Grant one test run (Recommended)"), one filtered run of the deferral-population, capture-layout and free-name-scan
  tests on commit 3g's candidate, before any gated step, passed 52 of 52 (18, 11 and 23), each equal to commit 3f's step
  c; commit 3g's step c then gave its 7552 rows, equal to commit 3f's.

  **What 3g leaves.** For commit 10, with the free-name scan's facade over the model: the scan itself, whose comment's
  `debugger` claim is not what its walker does; its comments in the deferred body, the deferrable-functions and the
  capture-layout sources, true while the scan exists; and the two count changes away from the safe side above, the loop
  head's with the for-loop pass. For commits 4 to 9: the instruments' cell lookup by name, which reports the lowering's
  binding where it differs from the model's declaration. Recorded: the counting test's blindness to a tiering change; two
  comments above the name lookup that still say the answers are sorted by offset beside the line that says they are no
  longer sorted; and the capture prediction's remark "exactly the set", which the loop head's form does not meet.

  **The texts behind it.** The redo's design of commit 3g (2026-12-17) names no filing in this bundle; it stays on the
  backup branch.

  ### SJL-15.5's commit-3 series, 3a to 3g: its close (noted 2026-12-17)

  The commit-3 series that the session's reading (s) of 2026-12-06 allowed is complete with commit 3g: 3a and 3b in the
  order of the owner's answer 87a, 3c to 3g in the order of answer 131a, each gated by its own seven steps and compared
  with the commit before it. Its later stages are planned with the owner, as answer 133a chose: "Re-plan after 3g
  (Recommended)" - After 3g and its records commit, a paper stage drafts the stage map from the correspondence table, the
  Broiler.VM milestone's SJL-15.5/15.6 sections and what 3c-3g leave, then asks you to approve the map and the two
  test-tool changes commit 4 needs (extending the commit order, and letting commit 4 sit on the records commit after 3g).

  **The parse goal.** No commit of the series read the parse goal, as the owner's answer 156a records ("After 3x, recorded
  (Recommended)"). Answer 114a's form for a module body parsed under the eval goal goes to the first later commit that
  changes the parse goal, and its run-time part stays the owner's (answer 83a). The eval-code group goes to commit 10: the
  eight tests of eval code's own scope, the eval form of snippet 3a-50, the eval-flag site of the Annex B arrow copy, and
  the eval-argument write scan's arrow tests.

  **Where the open items go.** As the owner's answer 159a chose ("Named later home (Recommended)"), each is recorded open
  with its reach and a later code home: the arrow whose own body declares `var arguments` and shares the enclosing
  function's object, with the family of commit 3e's listed change (on no gated input), with the storage commits 4 to 9;
  3a's chain at a `With` entry and at a holder whose parameters hold a direct eval, the run-time declaration of
  `arguments` under a with, and the holder-chain check's coverage limit (each on no gated input), with commit 10. The two
  known answers that differ from the specification's, 3d-06 and 3e-09, on no gated input, are recorded above, and the
  class-kind parameters of the class-creation path (a constructor's `createClass` and `forceStrictMode`), which no commit
  of the series took, are recorded open; these, and every item the notes above record as open without a home, are placed
  by the re-plan of the later stages. The unused private-name helper goes to the later compiler cleanup, and the two "No
  label found" jump fallbacks go to commit 5, as the owner's answer 132a chose ("Table governs (Recommended)"); no commit
  of the series changed `Execute`'s parameters, so its three binding lists are re-placed with the eval commit of the
  correspondence table (commit 8), whose design takes `Execute`'s signature.

  **The e step's populations.** Every design of the series read the e step's three negative populations (eval code, Annex
  B, class elements) and predicted them, and every commit's steps gave the predicted rows; at commit 3g they gave 694,
  2102 and 5924 rows, each equal to commit 3f's and the reference's. The prediction premise the session's reading (viii)
  carried for them is discharged at the series' close.

  **The lost texts.** The revised texts of commit 3b's design, and a session point and two residual texts of that design,
  lost with the records of 2026-12-10/11, were not applied (answer 88a); they are closed as lost.

  **The public surface.** Commits 3c, 3f and 3g add, change or remove no public member; commits 3d and 3e change
  `FastFunctionScope`'s, recorded in `docs/public-api.md` in this commit.

  **Corrected in place by this commit** (the records commit after commit 3b is not changed). In the note above on commit
  3b: "holds `arguments` only when a non-arrow function's body hoists or lexically declares that name" reads "holds
  `arguments` only when a parameter is so named or a non-arrow function's body hoists or lexically declares that name",
  because the list adds every parameter name, so a parameter named `arguments` is in the list, arrows included; "its
  amendment of 2026-12-15 with corrections 1 to 4, the diagnosis" reads "its amendment of 2026-12-15 with corrections 1 to
  4 and the dated correction of 2026-12-15 to its draft of Q-155-86, the diagnosis", because that dated correction, which
  replaces the earlier drafts of that question, is one of 3b's texts; and "the list goes with the later commit of the
  series that changes `Execute`'s parameters" reads "the list goes with the later commit that takes `Execute`'s signature,
  the eval commit, since no commit of the series changed `Execute`'s parameters". Nothing here is a run of the rule; every
  clause is unmet, and none of it is accepted.
  ```

- **Check after R4 is made** (R3's readonly-checks form): README at R4 lines 1-1616 equal o3g's (sha256 of
  `head -n 1616` by pipes); the corrected R3 section L1560-L1642 joined equals o3g's L1560-L1640 joined with exactly
  1(b)'s three replacements; L1643 blank; L1644-L1929 `cmp`-equal to the draft; each whole owner quote `grep -F`
  equal (joined) to its records line; greps-v13 over R4 all none.

### 1(b) (lxxi)(1)-(2)'s in-place corrections of R3's note, and the CI-25 correction

- **Source, (lxxi) verbatim** (records L1114): "(1) SI-1: a records reading now — CollectDirectEvalParameterBindings
  (FastCompiler.CreateFunction.cs L967-969 at 541ebb42) adds every parameter name, so a parameter named 'arguments' is in
  the list, arrows included; R3's note is corrected by a quoted in-place correction in the records commit after 3c (not
  taken: no correction). (2) SI-2: b1/c3b-g/q-155-86-correction-2026-12-15.md 20891d0a is one of 3b's texts; the same
  records commit names it in R3's note in place (not taken: leaving it unnamed). (3) SI-3: no change now to 'What 3b
  takes'". (lxxi) ruled "all as recommended", so the replacement words are RB-12 fix SI-1's and SI-2's
  (`RB-12-actions.log` lines 46-47); (lxxiii)(1) moved them from "the records commit after 3c" to R4.
- **Read at 541ebb42 and at o3g.** At 541ebb42 `CollectDirectEvalParameterBindings` is CreateFunction L965-L994 and its
  L967-L969 add every parameter name before the arrow tests. At o3g it is L1025-L1055 (3d made its hoisting read the
  model's, `DeclarationsOf`, and 3e its arrow test the model's, `IsArrowOf`), and L1027-L1029 still add every parameter
  name. `DirectEvalSupport.cs` is unchanged from f711a2b0 to o3g (`git diff --stat`: 0 lines), so the note's
  `TryGetNestedDirectEvalText` lines 589 to 592 and `Execute`'s three overloads (L211, L221, L233) stand.
- **The three replacements, each once in the joined R3 section at o3g (counted: 1, 1, 1; new text 0 before):**
  1. (lxxi)(1), in "A gap read again" (L1613-L1623): `holds `arguments` only when a non-arrow function's body hoists
     or lexically declares that name` -> `holds `arguments` only when a parameter is so named or a non-arrow function's
     body hoists or lexically declares that name`. The note's "Corrected in place" records it with (lxxi)'s reason
     words: "because the list adds every parameter name, so a parameter named `arguments` is in the list, arrows
     included".
  2. (lxxi)(2), in "The texts behind it" (L1625-L1629): `its amendment of 2026-12-15 with corrections 1 to 4, the
     diagnosis` -> `its amendment of 2026-12-15 with corrections 1 to 4 and the dated correction of 2026-12-15 to its
     draft of Q-155-86, the diagnosis`. The path `b1/c3b-g/...` cannot stand in the README (greps `b1/`); the text is
     named by what it is. It is on the backup branch at 6bab3700 (blob of 20891d0a found by `--find-object`).
  3. CI-25 (re-plan 3.6; (lxxiii)(8); 1(g)), in "A gap read again": `the list goes with the later commit of the series
     that changes `Execute`'s parameters` -> `the list goes with the later commit that takes `Execute`'s signature, the
     eval commit, since no commit of the series changed `Execute`'s parameters` (OP-5).
- **SI-3: no change** to "What 3b takes".
- **Re-wrap (R3's rule: from the first changed line, at 120).** Greedy re-wrapping reproduces L1613-L1616 and L1625
  unchanged, so: L1617-L1623 become 8 lines and L1626-L1629 become 5 lines; the corrected section ends at L1642. The
  new lines (computed by a `python3 -I -B` read of `git show o3g:...README.md`, printing only):

  ```text
  `arguments` only when a parameter is so named or a non-arrow function's body hoists or lexically declares that name,
  never for the function's own `arguments` object. Since commit 2 no compiler check reads `arguments` from that list: at
  run time it is read only for the name `eval` (`TryGetNestedDirectEvalText`,
  `Broiler.JS/Broiler.JavaScript.Compiler/DirectEvalSupport.cs`, lines 589 to 592). The shape the gap concerned, a direct
  eval in a sloppy function's parameter initialiser that declares `var arguments`, is refused by the library as a
  SyntaxError against the caller's records (answers 114a and 115a). Commit 3b changes no capture of parameter bindings.
  The gap is recorded here; the list goes with the later commit that takes `Execute`'s signature, the eval commit, since
  no commit of the series changed `Execute`'s parameters.
  ```

  ```text
  4 and the dated correction of 2026-12-15 to its draft of Q-155-86, the diagnosis of snippet 3b-17, the remake text and
  the development expected file (all of 2026-12-15), and the dated text under answer 129a, which quotes answers 126a and
  129a whole, name no filing in this bundle. They stay on the backup branch `claude/busy-lamport-m3yprr-sjl155-backup`, as
  the notes above say of the texts of commits 1 to 3a. The admission texts under answers 125a and 129a go with the redo's
  admission files to a later records commit.
  ```

- **Check.** `git diff -U0 o3g <R4> -- docs/evidence/sjl-15-001/README.md` shows hunks only at L1617-L1623 (-7 +8),
  L1626-L1629 (-4 +5) and the appended L1643-L1929. R3's own "Corrected in place" paragraph (L1631-L1640) is not edited.

### 1(c) Every listed answer change, 3a to 3g, and where each is recorded

| Commit | Change (direction; gated reach) | Authority | Recorded in |
|---|---|---|---|
| 3a | 29 step-d snippet moves (23 toward, 6 away: 3a-15, -18, -24, -25, -27, -37) | 125a | R2's note (unchanged) |
| 3b | 3b-02, 3b-08, 3b-14 toward; 3b-17 away (TypeError) | 126a, 129a | R3's note (unchanged) |
| 3c | V010 `2,2`->`2,1` and vector ff4/0002 toward (2 allow rows, fc2d2240) | 134a | R4 3c "Its moves" |
| 3c | off-gate changes named in the message (strictness sites, separate bindings of arrows, generators, async functions, methods, constructors); 30 drafts run once | 135a | R4 3c "Its moves" (by reference to the message, as 135a directs) |
| 3c | step c timing-only fail-then-pass (9.4x) read as host timing | 136a | R4 3c "Its moves" |
| 3d | none; 3d-06 `td06a,td06b,td06c` at 3c and 3d vs `td06b,td06a,td06c` (a non-node row, (lxxxi) fix SI-2) | 138a; (lxxxi) | R4 3d "Its moves: none" |
| 3e | s12-function-kinds, 3a-38, 3a-10, 3a-21, 3a-41, s12-offset-key, 3b-17 (back to `$REF`), probe ff2-arrow-destructured, each toward (7 allow rows 26912362; admit L2337-L2342) | 140a, 141a | R4 3e "Its admitted moves" |
| 3e | 3e-08 second field `object`; 3e-09 `1,2|number,3` (non-node at 3d and 3e, "placed at 3g on R4's list", design-3g 5.1: stays on R4's non-node list); 3e-22 no move | 145a (addendum c1 A) | R4 3e "How it was made" |
| 3e | the arrow `var arguments` family: S1 9->1, F2 2->1, node TypeError (away to away; reach 0) | 146a (addendum c1 B) | R4 3e "How it was made"; its home, 159a, in the closing section |
| 3e | step c timing-only fail-then-pass (9.2x) | 147a | R4 3e "Its admitted moves" |
| 3f | V039 f, V041 a, V042 x (3 allow rows; admit L2260-L2262) | 148a | R4 3f |
| 3f | 148a's list L1-L7 toward and A1 away, as restated by addendum c6: L3 (function form) C.1, L4 (static block var; c5 I.5) C.2, L8 (Script-level direct eval; 4 vectors, 0 answer changes) B, L9 (read-only bindings, 154a) B.2, A1 (153a, 154a) C.3, the 155a listings H.4 (1)-(3), I.1-I.5, J.1-J.3 | 148a, 151a-155a | R4 3f "Its admitted moves and listed changes" (worded as message-3f-c4.txt's list, plus `native`) |
| 3f | 149a's commit-6 items: destructuring defaults (K7), the class name before statics incl. the negative class population's default-export row, literal-key strings; the CreateClass site read as met | 149a | R4 3f "What 3f takes" and "What 3f leaves" |
| 3g | no program answer; 157a's instrument counts I1-I8, I11, I12, O1 and A1 (design-3g 3.6), with 3.2 (ii)'s class (R-3g-4) | 157a | R4 3g "Its moves" |
| 3g | the two unsafe ones, I11 (b) (arrow `this`) and A1 (const/using loop head), as residuals for commit 10 (R-3g-7) | 157a | R4 3g "Its moves" and "What 3g leaves" |

The message nit (RB-30 part A review: "Two of these" follows a list that leaves out A1) and the carried nit (c) (R-3g-4
not in the message) are met by R4's 3g list, which names the loop head's form and the 3.2 (ii) class; the message
itself is design-3g 11's text and is not changed.

### 1(d) 156a, 159a's named later homes, and every residual R-3c-n to R-3g-n

| Residual | Shape (short) | Home | Authority | In R4's note |
|---|---|---|---|---|
| R-3c-1 / R-3d-1 | arrow body var of a parameter's name | corrected at 3e | 137a, 140a | 3c leaves; 3d leaves; 3e takes |
| R-3c-2 | generator's separate binding seeded at first resumption | open | design-3c 5 | 3c leaves; closing "open without a home" |
| R-3c-3 | FF6's left sites | taken at 3d | design-3c 5 | 3c leaves |
| R-3c-4 | numeric-local parameter walk | compiler cleanup | design-3c 5 | 3c leaves |
| R-3c-5 | class key/field own expression's strictness | open | design-3c 5 | 3c leaves |
| R-3c-6 | FF6 Kind part | 28 reads at 3e; rest R-3e-5 | design-3e 3.5 | 3c leaves |
| R-3c-7 | Annex B arrow proxy sites | 3e (second site deleted, 140a); first site R-3e-6 | design-3e 3.6 | 3c leaves; closing (eval-code group) |
| R-3c-8 | 3d's obligations from 3c's composition | taken at 3d | 134a | - (closed) |
| R-3d-2 | lexical-name collectors, pass's hoisted/HeadTdzNames | commits 4-9 | design-3d 5 | 3d leaves |
| R-3d-3 | push decisions differing harmlessly | commits 4-9 | design-3d 5 | 3d leaves |
| R-3d-4 | the eight eval-code scope tests | commit 10 | 156a | 3d leaves; closing |
| R-3d-5 | for-loop pass's copy of the bridge list | commit 10 | 139a | 3d leaves |
| R-3d-6 | bridge still builds its lists (outside the folder) | commit 10 | design-3d 5 (83a) | 3d leaves |
| R-3d-7 | "RN-code 1.2" not located | recorded (records only) | design-3d 5 | - (records) |
| R-3d-8 | rebuilt blocks without lists | commit 10 (or earlier by owner; Q-155-106 reserved) | design-3d 5; (lxxxi) | 3d leaves |
| R-3e-1, -2, -4, -7 | option-2-only shapes | closed (Q-155-108 option 1, 141a) | design-3e 5 | - (closed) |
| R-3e-3 | copy-out blocking test, names other than `arguments` | commits 4-9 | design-3e 5 | 3e leaves |
| R-3e-5 (1) | FreeNameScan's L210 Kind read | commit 10 with the facade | design-3g 5.1 | 3g leaves (the scan) |
| R-3e-5 (2) | eval-argument write scan's arrow tests | commit 10 (eval-code group) | 156a | 3e leaves; closing |
| R-3e-5 (3) | `createClass`/`forceStrictMode` class-kind parameters | recorded open; placed by the 133a re-plan | (xcix); design-3g 5.1 | closing (OP-6) |
| R-3e-6 | eval-flag Annex B arrow site | commit 10 (eval-code group) | 156a | closing |
| R-3e-8 | R-3a-4 (i)/(ii), R-3b-14, CI-14's limit | commit 10 | 159a | closing |
| R-3e-9 + family | arrow `var arguments` | commits 4-9 | 159a | closing |
| R-3f-1, -2, -3, -5 | NE1's "6" half: K7 defaults, class name before statics, literal keys, export default | commit 6 | 149a | 3f leaves |
| R-3f-4 | store-time inference outside the model's sites (outside the folder) | open | design-3f 5 | 3f leaves |
| R-3f-6 | eval-shadow parenthesised logical target, no clear | open | design-3f 5 | 3f leaves |
| R-3f-7 | runtime `HasPlaceholderName` (outside the folder; 83a) | open (the owner's) | design-3f 5; c4 H.2 | 3f leaves |
| SI-4 (2), VA L248, c6 J.5 (1) | logical right side compiled twice; a wide comment; seven NE1 comments without answer number | recorded | (xcix); c6 J.5 | 3f leaves |
| R-3g-1 | FreeNameScan with no compile-path caller; `debugger` doc claim | commit 10 | design-3g 5.2 | 3g leaves |
| R-3g-2 | instruments' cell lookup by name | commits 4-9 | design-3g 5.2 | 3g leaves |
| R-3g-3 | the 3.6 counts | recorded (157a) | 157a | 3g moves |
| R-3g-4 | Global name without storage registered anyway | recorded, reach 0 | design-3g 5.2 | 3g moves |
| R-3g-5 + comment sites | DeferredBody L40-L43; DeferrableFunctions.cs L18, L36-L37, L79-L81; DeferredCaptureLayout.cs L40, L95 (RB-30 SI-2) | commit 10 | design-3g 5.2; RB-30 fixer SI-2 | 3g leaves (no new residual id, OP-8) |
| R-3g-6 | CountingChangesNoAnswer blind to tiering | recorded (risk) | design-3g 5.2 | 3g leaves |
| R-3g-7 | I11 (b), A1 | commit 10 (A1 with the loop pass, 139a; I11 (b) with the facade) | 157a | 3g leaves |
| nits (a), (b) | "sorted by offset" layered comments; PredictCaptures "exactly the set" | recorded (with R-3g-7 for (b)) | RB-30 part A review | 3g leaves |
| 114a-M4 | module body under the eval goal | first later commit that changes the parse goal; SI-4 runtime the owner's (83a) | 156a | closing "The parse goal" |
| 3a-50 (R-3a-3 eval form) | Inherited eval form | commit 10 | 156a | closing |

The re-plan's 3.6 residues and the session placements are 1(g). Q-155-106 stays reserved; nothing in R4 asks it.

### 1(e) Item B's closing statement; the DeferralPopulationTests coverage statement

- **Item B.** design-3g 5.1 drafted the statement for "the gated stage's closer [to write] into the report of record
  after step e-class-neg". It was not written: `grep -n -i "item b\b\|reading (viii)\|prediction premise"` over
  `b1/notes/RB-30-report-B.md`, `RB-30-actions.log` and `RB-30-report.md` gives 0 hits. **R4 carries it** (OP-7): the
  README's closing paragraph "The e step's populations" (label-free form), and R4's stage report of record writes the
  drafted statement verbatim with its placeholder filled: "... c3g-e-eval-neg, c3g-e-annexb-neg and c3g-e-class-neg
  read `SUMMARY e-eval-neg stop=0 note=0 rows=694 rc=0`, `SUMMARY e-annexb-neg stop=0 note=0 rows=2102 rc=0` and
  `SUMMARY e-class-neg stop=0 note=0 rows=5924 rc=0`, equal to 3f's (`5321421e`, `b4c9c12e`, `da520194`)." (the
  SUMMARY lines and rows sums from RB-30-report-B.md 10.0's table).
- **Coverage.** design-3g 5.1 / re-plan 7 point 10: the instruments are off by default; DeferralPopulationTests (18) run
  only at step c (not in step b's 19 classes); CaptureLayoutTests (11) at b and c. c3g-diag-1 (158a):
  `b1/c3g/diag-1-reading.md` `73084230`: 52 of 52 keys (18 + 11 + 23) present and `['Passed']`, equal to
  `b1/c3f-g/c/rows.tsv` `94df923a`; c3g-c `SUMMARY c stop=0 note=0 rows=7552 rc=0`, rows.tsv `94df923a`, cmp-equal to
  3f. README 3g "The deferral instruments' tests".

### 1(f) Public-api rows for 3c-3g (reading (p)) and the architecture test

- **Reading (p) owes no row for 3c-3g** (it owes commit 1's, filed by R1). `docs/public-api.md`'s own rule (its last
  section: "When adding or changing a public type, update this file") asks for rows; R2 and R3 are the model.
- **Each commit's paths against the public surface** (`git diff -U0` `+`/`-` lines holding `public` or `protected`,
  and the containing type's visibility read at the commit):
  - 3c: none. 3f: none. 3g: none (its new `FreeNameKind` is `internal`).
  - 3d: `FastFunctionScope` (public class, `Scope/FastFunctionScope.cs` L132) gains `public bool IsGeneratorFunction
    { get; }` and `public bool IsAsyncFunction { get; }`, and its public constructor (L567) gains `bool
    isGeneratorFunction = false, bool isAsyncFunction = false` after `previousNewTarget`. `NumericLoopPlanner.TryCreate`'s
    new signature is in an `internal static class`; ForLoopPreparation's `protected override`s are in a `private sealed
    class Preparer`. (lxxxi) fix SI-4 rules R4's row; design-3d 3.2 L438-L442.
  - 3e: `FastFunctionScope.MentionsArguments` (`public bool ... { get; internal set; } = true`) removed; the other
    removed `public`/`protected` lines are in `private sealed` nested classes (`ScalarReplacementHazardDetector`,
    `ParameterDirectEvalDetector`). design-3e 3.0 row 8 ("a public property: R4's public-api row"), accepted (lxxxiii).
  - Nothing outside the compiler calls the constructor or names the three members (`git grep` over `Broiler.JS/*.cs`
    at o3g and, for `MentionsArguments`, at o3d: 0 outside the compiler folder). The milestones' API dumps under
    `docs/evidence/sjl-0-001/api/` and `sjl-14-001/.../api/` list `MentionsArguments`; they are frozen evidence of
    earlier milestones and are not edited (R2 and R3 edited none).
- **Draft (exact; `work/public-api-r4-insert.md` `22f7c208`, 12 lines), inserted before o3g's L102 (3b's section),
  newest-first: 3e's section, then 3d's (OP-4); the file becomes 952 lines; headings then read L102 3e, L108 3d, L114
  3b, L120 3a, L126 2026-12-14:**

  ```markdown
  ## Public API changes, 2026-12-17 (commit 3e's compiler scope member, milestone SJL-15, work package SJL-15.5, on branch `sjl-15-5`, not merged)

  | Member | Assembly | Disposition | What it does now |
  | --- | --- | --- | --- |
  | `FastFunctionScope.MentionsArguments` | `Compiler` | removed | Commit 3e's row FF3: the compiler reads the semantic model's `ArgumentsNeeded` and `ArgumentsMapped` in place of its own scan of a function for `arguments`, which set this property; that test of the scan is deleted with it. Nothing outside the compiler read it. No other member changes |

  ## Public API changes, 2026-12-17 (commit 3d's compiler scope members, milestone SJL-15, work package SJL-15.5, on branch `sjl-15-5`, not merged)

  | Member | Assembly | Disposition | What it does now |
  | --- | --- | --- | --- |
  | `FastFunctionScope.IsGeneratorFunction` and `FastFunctionScope.IsAsyncFunction`, and the constructor `FastFunctionScope(FastPool, AstFunctionExpression, ...)`, which gains two optional parameters `bool isGeneratorFunction = false` and `bool isAsyncFunction = false` after `previousNewTarget` | `Compiler` | added (the properties); changed (the constructor's parameters) | The compiler's own scope record of commit 3d's row SC1: a function's generator and async kinds, the semantic model's facts, which the function's creator passes and a nested block's scope copies; the scope no longer reads the syntax tree's flags. They are public as the type's other members are; nothing outside the compiler calls them or the constructor |
  ```

- **Architecture test.** 143a: 3e declared `scripts/performance/tests/` and `test_phase3_architecture.py` asserts
  `DirectEvalOrWithWithin` in place of `ParametersContainDirectEval`/`BodyContainsDirectEval` (diff 34e40da4..9c7a5dda).
  Outcome of record: RB-21 report 5 (log lines 59-60): `python3 -I -B ... test_phase3_architecture.py -v` on o3e's
  extracted files, rc 0, 5 tests ok (`work/arch-test-o3e.txt` 91ef8157). Not run since. **Paper reading here** (no run;
  `git show <c>:<file> | grep -c -F`): every compiler-folder string the phase 3 test asserts (CreateFunction:
  the guard names, `VisitVariableDeclarator`, `VisitObjectProperty`, `VisitCase`; FastFunctionScope:
  `variableType == typeof(JSValue)`, `RecordScalarLocal`) and the phase 5 test's (`TryCreate` in NumericLoopPlanner;
  `HasOuterFunctionCaptures`, `EnableTiering` in CreateFunction) is present at R3, o3c, o3d (with the two old guard
  names), o3e, o3f and o3g (with `DirectEvalOrWithWithin`). R4 runs nothing (OP-10).

### 1(g) Session-origin placements, the re-plan 3.6 CI-25 residues, the lost texts

- **CI-25 residues (re-plan 3.6; 132a; (lxxiii)(8)), checked at o3g:**
  - `CaptureDirectEvalPrivateNames` (VisitCallExpression L982 at o3g): the later compiler-folder cleanup (132a; CI-25's
    recorded alternative "S-3's cleanup"). README closing.
  - The two "No label found" fallbacks (`FastCompiler.cs` L620, `Statements/FastCompiler.VisitBreakStatement.cs` L17 at
    o3g; no compiler reader of `TargetOf`: `git grep -w` 0): commit 5 (132a). README closing.
  - `Execute`'s three lists (`lexicalBindings`, `parameterBindings`, `catchParameterNames`, their `Capture*` helpers):
    **no 3x commit changed `Execute`'s parameters** (DirectEvalSupport.cs unchanged f711a2b0..o3g; VisitCallExpression's
    3d/3e hunks change only Kind reads, `IsArrowOf` and `DeclarationsOf`, not the call's arguments; design-3e 3.6 row
    "if 3g does not change `Execute` either, R4 corrects the recorded placement"; design-3g names no change). So 132a's
    "or are re-placed then" applies: re-placed with the eval commit (commit 8 of corr L3's map, whose design takes the
    signature), a new session reading of CI-25 (re-plan 3.6, 7 point 15), and R3's note corrected in place (1(b) item
    3) (OP-5).
- **Session-origin placements recorded to R4** ((xcix); design-3g 5.1, 5.3): R-3e-5 (3), SI-4 (2)/(3), the VA L248
  width nit, c6 J.1-J.5; and from RB-30 (part A review and fixer SI-2): the FreeNameScan comment sites, nits (a) and
  (b), the message nit, R-3g-4. Each is in 1(d)'s table with its line in the note.
- **design-3e L514/L1080's "R4 corrects design-3c L495's placement"**: design-3c's frozen R-3c-6 row placed the
  class-kind parameters at 3e; 3e placed them at 3g; 3g recorded them for R4. R4 records the placement as it now
  stands (open, 1(d) R-3e-5 (3)); the frozen design is not edited, and R4's stage report records this as a records
  reading.
- **Lost texts** (re-plan 7 point 8; (lxxiii)(9); design-3g 5.1): S-3b-1, R-3b-11, R-3b-2 and 17's revised texts
  (`design-3b-rev.md` `bcd71132`) were recorded lost at 3g's design, not applied (88a), and are **recorded closed as
  lost** at R4, B-1c2b's close (README closing "The lost texts"; carry-forward 38's text parts with them).
- **Carry-forwards** (records only, R3's OP-9 form; not in the README): 33 (`TryResolveBinding` to 3g) discharged by 3g;
  38's R-3b-4 part discharged by 3g ((a), (c) in code, (b) a statement) and its lost-text parts closed as lost; item B
  discharged (1(e)); 41 (`A3_PREV` for 3c) reached at 3c (b1/c3b-r) and closed; 35 (admission files at n+2b) gains the
  140a/141a admission text; 7's other parts, 10, 13, 18, 29, 31 and the rest stay as R3's paper check 1(c) lists them.

### 1(h) Which 3c-3g dated texts are filed in docs: none (R2's rule)

- **The rule** ((xlvii)(3)/(4); (lvii) OP-7; (lxx) OP-8): a dated text is filed in the bundle, byte-identical at the
  path its text names, only when a text names that filing; otherwise the README names it and it stays on the backup
  branch.
- **Applied.** `grep -n -i -E 'docs/evidence|sjl-15-001|filed in (the|this) bundle|filing|file it in|records commit|\bR4\b|n\+2b'`
  over the designs, addenda c1/c6, the three v13 dated texts and remake-c1.md: every hit is (i) a README naming or
  listing for R4 ("R4's list", "named in ... R4", "R4 records"), (ii) a public-api row for R4 (design-3d L440, L962;
  design-3e row 8), (iii) the allow file's own cont-list "filing" (design-3e L88, L781; design-3f L643; design-3g
  L768), or (iv) an option not taken (design-3e L986, Q-155-112 option 2). None names a filing of a text in the bundle.
- **Each text, its sum, and the first backup commit (first-parent of b1b2c538) whose tree holds its blob** (`git
  hash-object` of the local file, then `git log --first-parent --find-object`; where the first holder is another path,
  the own path's holder is given too):

  | Text | sha256 | Filed in R4? | Backup |
  |---|---|---|---|
  | design-3c (rb14) | `a7e2a1fa4b689facd7ae8d8bcefeeebf479cb47f2540d10c636ca836b9bba496` | no | 03bb0abf |
  | allow draft 3c (rb14) | `aaad611f1e3b46f60784ab1faa92d1ae8c4ba1be5e47328ebb1ce82a66e8f191` | no | 03bb0abf |
  | allow file b1/c3c-g/allow-prev.txt | `fc2d22403befc40b7d74441ebe4a16cd3b459551ffd7a05f725c5b5f4d5594dc` | no | 7ddd6ac8 |
  | q-155-101 draft / filled | `15b14399...` / `40e1dbe8d3e0229cf80c6ebbe2b1c324958f0640ad97b2a34de0c11002b32f63` | no | 7ddd6ac8 (filled) |
  | v13/docs/stepc-owner-136a-2026-12-15.md | `280cdf1f503492e1fd7dd0841a2ba6f022be383f4a65a43c61571e432ad3cd4c` | no | 7e9486af |
  | b1/c3c-g/stepc-owner.txt | `0dc57a39ee1c041c9fdfbb70533206e4ac0c400f0c799b2776d75acc76c03e86` | no | 7e9486af (another path); own path d8503767 |
  | design-3d (rb17) | `bc7601afdfa05de4dbbc41221c4b31364f32f2ab0646ebe13c93afe1776c5df4` | no | 89ec96a5 |
  | design-3e (rb20) | `dbd571f5f97c614f94f5b102727d1b17a5f39d508b85c50928328b4b9d15b432` | no | 220bb073 |
  | D1 draft (rb20) | `0a21cabf11020bf2574baaeee9a730bda53bce1bb4acaf4740fd661272442a4f` | no | 220bb073 |
  | addendum 3e c0 / c1 (rb22) | `642cd921...` / `74f7eac1632a3fb4b9006a2b9362d4edb0b29a6d6968158588e8da6a2b84524b` | no | 4bf1f8bf |
  | v13/docs/admit-3e-140a-141a-2026-12-16.md | `7a6378fd4e97b839504ccc636c8de725f0be7b3e4db1f50b28407bbc0fa1564c` | no; with carry-forward 35 at n+2b | 1bdda7eb |
  | v13/docs/b1probe-ref-2026-12-16-140a.tsv | `d4a690f47914466414df25538bcc20b401e69045b836a85abad5c78bf76e9a28` | no | 1bdda7eb |
  | b1/c3e/expected-snippets-3e-dev.tsv | `d35b286c5da5d79cc30f389c135b2b2faf41bc8a50255e447902b86937142a99` | no | 1bdda7eb |
  | b1/c3e-g/allow-prev.txt | `269123623f8d2e62440f31ff2f97a60913c8f98fbdf8133efd26ae96bccb8f62` | no | 1bdda7eb (staged path); own path dc5222fc |
  | v13/docs/stepc-owner-147a-2026-12-16.md | `164c6e92ffe2f7866a358eb07041cfffe18d2eee4ed3611d784acda5967151d6` | no | 4acc1752 |
  | b1/c3e-g/stepc-owner.txt | `2022be47d1a71b91f3132522c4dedff5bada413dceb922ffa1d0d10b92393cdf` | no | 4acc1752 (another path); own path ec313e1c |
  | b1/c3e-g/q-155-110-filled.md | `ec7ccda5e9e850e1657908f321400a8870fe97be0731871e61fe878cd3803a9d` | no | dc5222fc |
  | design-3f (rb24) | `f05dd7a56031cec7e74f45209d262ce97d75ba0a409664969bc3115e110573f9` | no | eeead114 |
  | addendum 3f c0, c2 | `57562bbf...`, `745d4bb6...` | no | 5ee5b297 |
  | addendum 3f c3 | `ef0ac6168cead86526e0f0c48b00526e9b95f7302654fa2ae534f29aeb0a1bb8` | no | 4bb1a1b0 |
  | addendum 3f c4, c5 | `c3e56458...`, `4ee94516...` | no | ad86af63 |
  | addendum 3f c6 (of record) | `bfa7a81cb92f1fa74d6a7a1f7c3b93565f6e7298154d801634ad074353c4e55c` | no | 01373c65 |
  | predictions-3f-c1.tsv (rb26) | `8f8cb7fe9ec55d9f9cd9d589f61275faeb215ef4208b4003949c7e88cca75aae` | no | 5ee5b297 |
  | b1/c3f/remake-c1.md | `c0aa06f11aa6cd40508485e3cb45aaec4dc2039762e12e86ea142771c4b48a2a` | no | 5ee5b297 |
  | b1/c3f-g/allow-prev.txt | `1c6445e69024fa928e24f54b90b83199367ca0a4dac2409e9f61c96db4c7262d` | no | dd123aa5 |
  | design-3g (rb29) | `1226563bfebce44d84919754236294b1c1a573e74412a68ad82b2ffd0fc08670` | no | cc8c5fab |
  | 3b's q-155-86 correction (1(b)) | `20891d0a...` | no (named in R3's note in place) | 6bab3700 |

  Snippet drafts (rb14 33, rb17 34, rb20 32, rb24 18 entries) name no filing; they stay with their design packages on
  the backup branch. Q drafts of 3f (q-155-119 r1/r2, -120, -121, -122) are question drafts, not texts behind the
  commit; R4 does not name them.
- **Result.** No 3c-3g text is filed in R4; the README names them; they stay on the backup branch (README "The texts
  behind it" of each commit). Filing them would also bring greps label hits (their `b1/` paths and `R-<n><x>-<n>`
  names).

## 2. R4's message

- **Where it is fixed: nowhere.** design-3g 11 is commit 3g's own message; (lxxiii)(1), the re-plan section 4 and (cii)
  fix contents, not a message. The model is R3's message (`b1/r3/message-r3.txt` `82e026c7`): subject "SJL-15:
  SJL-15.5's records after ...", "Records only.", what the README and public-api gain, the in-place corrections, one
  blank line, then `b1/notes/trailers.txt` `46abfaae` by `cat` (OP-15).
- **Exact text** (`work/message-r4-body.txt` `f48577e3`, 16 lines, max 104 columns, 0 msgcheck (4) hits, 0 INFO
  labels); at commit time, one blank line and `cat` of trailers.txt follow, and the whole file `message-r4.txt` is
  `cmp`-checked to body + blank + trailers:

  ```text
  SJL-15: SJL-15.5's records after commit 3g: the cut-over records of 3c to 3g, three corrections in place

  Records only. Bundle sjl-15-001's README records SJL-15.5's commits 3c to 3g, the last five
  of the consecutive commits commit 3 was made as: the rows each takes and leaves; the
  answer changes each listed, with the owner's answers that listed or admitted them and
  the step-d moves admitted at their observed outputs; the known answers that differ from
  the specification's on no gated input; and where every item the series leaves goes. It
  records that no commit of the series read the parse goal, that the e step's negative
  populations were read and predicted at every commit of the series, and that the deferral
  instruments' tests passed on commit 3g's candidate. docs/public-api.md gains two rows,
  for the public members commit 3d adds to the compiler's FastFunctionScope and the one
  commit 3e removes from it. The records commit after commit 3b is corrected in place, that
  commit itself unchanged: its note says that the compiler's list of a function's parameter
  bindings for its direct evals holds a parameter named arguments, arrows included, names
  the dated correction of the owner's question on 3b's step-d moves among 3b's texts, and
  says where that list goes now that no commit of the series changed Execute's parameters.

  <trailers.txt line 1, verbatim>
  <trailers.txt line 2, verbatim>
  ```

- **Check.** `msgcheck-v13.sh message-r4.txt` passes (1)-(5) with "INFO labels: none"; the only model family name in
  the file is the trailer line.

## 3. R4's procedure (R3's route, RB-12 log L1-L30 and b1/r3, under RB-31's rules)

Every by-hand v13 call follows the brief: immediately before, in the same shell call, `bash <abs>/lib-v13.sh v13c
<abs>/lib-v13.sh && bash <abs>/lib-v13.sh v13c <abs>/<script>`; lib twice before a lib function (HASHCHECK, cont-check,
dep, freeze_at, docs_hops); `lib, procs-v13.py, lib` before `live`; `export B1_LIST_SHA256=a325089e7e7966b0e2bcd7fcdc468951ad61a3a2ab0550a15457a6a9b3e51ec6`
in every shell that runs a v13 script or a python3 harness; no read of `config-v13.sh`; stamps from `date -u` or
`stat` in the same call; a PREDICTION or READING line in an earlier second than what it reads, naming its
actions-v13.log lines; redirects only under sjl-rest2; no process substitution, fillers, `cd` in a compound, `2>&1`
into `$(...)`; comparisons by `cmp -s`, `diff -q` or a pipe; python3 as `python3 -I -B` with cwd under sjl-rest2.

1. **Re-entry and start records.** Stage log `b1/notes/RB-31-actions.log` (exact stamps). v13 list `sha256sum -c`
   (a325089e, 26), MANIFEST a14f1e78, lib b2ef6fe9, admit 57368f73; HASHCHECK the cont list, then cont-check aa6d29c3
   (10445). `live` empty; gated.txt 'none 2026-12-17T20:21:40Z'; WT on sjl-15-5 = o3g, porcelain 0; main 18345e2b;
   ls-remote: backup b1b2c538 (local), no `sjl-15` ref; `/dev/shm` holds only `rclone-vfscache` (SI-5, not a stage's).
   **Late DEPARTURE first** (lib, lib, dep; event stamp by `date -u` just before): the RB-30 gated verifier's six
   read-only slips exactly as `rb30-wf-output.md` gverify.problems L481-L483 lists them (the `2>&1 | cat` filler; a
   find rooted at sjl-rest2; three reads before an existence check and an unchecked hash of MANIFEST; two `printf '\n'`
   terminators; the harness spill of RB-30-report-B.md outside sjl-rest2; a `head -c | cmp -` pipe printing EOF
   notices), naming that none is in actions-v13.log before (the read in section 0); and this paper check's own slips
   (section 6). **S-7:** copy running-stages.txt (`4f2fb731`) to `b1/r4/read/` (0444) before rewriting it to the RB-31
   row.
2. **First cont batch** ((cii) SI-1): `b1/notes/RB-30-report-B.md` and `RB-30-actions.log` as they finally stand
   (9b99fa96 and ac17e86e at this check; by sum; into backups only if 0 at-signs); a dated copy of `b1/notes/plan.md`
   (019a23f7 or as found); the S-7 copy (4f2fb731); `s155/rb30-wf-output.md` 17818191 (cont-listed, out of backups);
   this paper check and its work files (section 6).
3. **Sources under b1/r4** (0444 read copies under `b1/r4/read/`: `README-sjl-15-001-0d446088.md` blob 113c2915, 1640
   lines; `public-api-0d446088.md` blob 829eabab, 940 lines). Then `b1/r4/src/docs/evidence/sjl-15-001/README.md` (1(b)'s
   three replacements re-wrapped from the first changed line, then one blank line and 1(a)'s draft) and
   `b1/r4/src/docs/public-api.md` (1(f)'s 12 lines before L102), each by one `python3 -I -B` from stdin with an assert
   on every old string (each once), writing only under b1/r4. **Predicted** (date 2026-12-17): README 1929 lines,
   sha256 `8803583487c995fa1edbd91a79b0b4a92fa0246f658b6a837deed58668a19f92`; public-api 952 lines, sha256
   `2a7b787b763ca70decbb6ffab7ef426b5601972f2c17aea8df493b72673ba0f7`. Then `paths.txt` (the 2 paths, R3's order),
   `deleted.txt` (empty), `src-sums.txt`, `message-r4.txt` (section 2 + blank + trailers by `cat`, `cmp`-checked), and one
   cont batch listing them all before mk-tree.
4. **mk-tree** (R2's chain exactly, (lxxi)(4)): `sha256sum -c src-sums.txt` in b1/r4/src; then **lib, lib, the pair
   lib+mk-tree-v13.py, lib**, then `bash lib-v13.sh clean-env - python3 -I mk-tree-v13.py --repo /home/user/js-sjl155
   --parent 0d4460883911a0fed2708ecb2187071aa5168d23 --src <abs>/b1/r4/src --sums <abs>/b1/r4/src-sums.txt --paths
   <abs>/b1/r4/paths.txt --deleted <abs>/b1/r4/deleted.txt --message <abs>/b1/r4/message-r4.txt`, stdout to
   `b1/r4/mk-tree-r4.txt`. Predicted: rc 0, "mk-tree-v13.py: 2 OK" on stderr, "<R4> <tree>"; one parent o3g; index-free;
   HEAD stays o3g. Never amend.
5. **Guards**, each after its pair: `pathguard-v13.sh WT o3g <R4> paths.txt deleted.txt --folder docs/ --allow-prefix
   docs/` -> "2 changed, 2 declared (incl. 0 deleted)" rc 0; `msgcheck-v13.sh message-r4.txt` rc 0; `greps-v13.sh WT
   o3g <R4>` -> all five "none" rc 0 (the comment lines are o3g's: greps rc 0 at RB-30 with `d37857b3`); lib, lib, then
   `freeze_at WT <R4> R4` -> frozen OK x5 and frontend freeze OK.
6. **Read-only checks** (`readonly-checks-r4.txt`, pipes only): `git diff --quiet o3g <R4> -- . ':(exclude)docs'` rc 0;
   the four step inputs (`docs/evidence/sjl-12-001/tools/parse-corpus`, `docs/evidence/sjl-15-001/probes`,
   `.../corrections`, `.../inputs/closure-suites.txt`) unchanged; name-status 2 M; blob sums = src-sums.txt; 1(a), 1(b)
   and 1(f)'s checks; parents.
7. **docs_hops: evidence only.** v13's `DOCS_HOP_IDS="3a 3b"` and `DOCS_HOP_ONE_IDS="3c"` (lib L291) allow no hop for
   a commit after 3g; R4 is not a gated commit. After its pairs, `docs_hops WT <R4> 0d4460883911a0fed2708ecb2187071aa5168d23 4`
   is run by hand, predicted rc 1, "docs-hops FAIL: commit 4 may not stand over docs-only commits (only 3a 3b: the
   merge and R1 before 3a, R2 before 3b; 87a, 97a; and 3c over one docs-only commit, R3 before 3c; 130a)", recorded in
   `b1/r4/docs-hops-r4.txt` as the evidence for the next v13 change (OP-14), **not a stop** (the brief; 133a).
8. **No gated step and no label map.** Commit 4's A3_PREV is `b1/c3g-g` (identity map ec12c563).
9. **Cont batch** of R4's records; `r4-id.txt` ("R4<TAB><id>", no script reads it).
10. **Backup staging and hygiene** (`backup-v13.sh <msg> --no-push`).
11. **Fast-forward and bundle by hand** ((xlvii)(5); R3's form): `git -C WT merge --ff-only <R4>` (writes R4's two docs
    files into the worktree, as ruled for R1-R3); HEAD = sjl-15-5 = R4, porcelain 0; `git bundle create
    <abs>/b1/bundle/sjl-15-5-r4.bundle sjl-15-5`, `bundle verify`, then `mv -f` onto `b1/bundle/sjl-15-5.bundle`
    (old 8d8ccfb3), logged in `ff-bundle-r4.txt` and its stderr file: the logged bundle-beside exception, no `.new`.
12. **Backup.** ls-remote first (tip must be b1b2c538); the pair, then `backup-v13.sh <msg>`: a fast-forward with
    parents b1b2c538 and R4, carrying the first batch, R4's records, this stage's log and report, no `*-wf-output*.md`.
    ls-remote after; the close batch; running-stages back to `none <stamp>` (S-7 copy first). Close order: lib, lib,
    HASHCHECK trailers.txt, then the message. Never push sjl-15-5; no PR; no CI.

## 4. Open points

| # | Point | Owner-reserved | Recommended | Alternatives |
|---|---|---|---|---|
| OP-1 | The notes' form | no | five commit sections in R3's form plus one closing section for the series (1(a)) | (a) five sections only, the R4-wide paragraphs at the end of 3g's; (b) one combined section for 3c-3g |
| OP-2 | Quoting owner answers whose text holds greps labels (`R-...`, `c-35c`) | no | quote every chosen label exactly; quote whole only the four label-free answers (131a, 133a, 148a, 157a); word the rest | (a) quote all whole: greps rc 1 at R4, a guard failure; (b) widen greps (`GREPS_EXTRA_RE` narrows only; a pattern change is a v13 change) |
| OP-3 | The "noted" date and the public-api headers' date | no | R4's own UTC date (R2 noted 3a, made 12-14, as 12-15); 2026-12-17 in the drafts; the predicted sums assume it | each commit's own date (3c 12-15, 3d/3e 12-16, 3f/3g 12-17) |
| OP-4 | Public-api rows for 3d and 3e | no ((lxxxi) fix SI-4; design-3e row 8, (lxxxiii)) | two sections, newest-first before 3b's: 3e's, then 3d's (1(f)) | one combined 3d+3e section; no row for 3e's removal |
| OP-5 | Where `Execute`'s lists go (132a "or are re-placed then"; no 3x commit changed the parameters) | no (132a gives it to the session as a reading of CI-25; re-plan 3.6, 7 point 15) | the eval commit (commit 8 of corr L3's map), which takes `Execute`'s signature; R3's sentence corrected in place (1(b) item 3) | (a) commit 10, with the eval-chain group; (b) unnamed: "the later commit that takes `Execute`'s signature", placed by the 133a re-plan |
| OP-6 | Items recorded for R4 with no named home (R-3c-2, R-3c-5, R-3e-5 (3), R-3f-4, R-3f-6, R-3f-7, SI-4 (2), the VA comment, J.5 (1), R-3g-4, R-3g-6, 3d-06, 3e-09) | no for R4's recording ((xcix) ruled them recorded to R4); their placement after the series is the owner's at the 133a re-plan, not now | R4 records each open; the closing note says the re-plan places them | name a home now for each (a placement outside the series: the owner's, so not taken) |
| OP-7 | Item B's statement was not written into RB-30's report of record | no | R4 carries it: README label-free paragraph; RB-31's report of record writes design-3g's drafted text verbatim with the SUMMARY lines filled | a CORRECTION line appended to RB-30-actions.log (the file is in the first batch by sum, so it would move after listing) |
| OP-8 | RB-30's FreeNameScan comment sites (fixer SI-2) | no | recorded beside R-3g-5 with home commit 10, no new residual id | give them a new id (R-3g-8) in RB-31's records |
| OP-9 | Filing 3c-3g dated texts (the 140a/141a admission text in particular) | no | none filed (R2/R3's rule); the admission text goes with carry-forward 35 at n+2b | file it byte-identical under `docs/evidence/sjl-15-001/` (its `b1/` and `R-` text brings greps hits) |
| OP-10 | Re-run the architecture tests at R4 | no | no run (R4 spends none; (cii)); record 3e's 5/5 and 1(f)'s paper reading | run `test_phase3_architecture.py` on an extract of o3g, as RB-21 did (a run R4's budget does not hold) |
| OP-11 | Bundle form | no | beside as `sjl-15-5-r4.bundle`, verify, `mv -f`, logged | create in place |
| OP-12 | Carry-forwards 33, 38, 41, item B in the README | no | records only (R3 OP-9), 1(g) | name them in the closing note |
| OP-13 | RB-30's forward-dated dep attempt ("carry ... into R4 so the owner sees it", part A review) | no | RB-31's report of record names it in its session items with AL L42702; not in the README (the bundle records the engine's cut-over, not workflow slips) | one sentence in the closing note |
| OP-14 | The next v13 change: (a) a one-hop allowance for commit 4 over R4 (extends 130a); (b) `B1REF_COMMIT_ORDER` gains commits 4.. (a config constant; the meaning of `to-commit *` moves, and the 140a list's two `*` rows extend with it); (c) M-1's lib refusal in `b1ref_ext_first` ((lxxxix)(5)); carried: fix 12 SI-5's self-test 28o3/28o4 and README note ((lxxxv)), M-3 with the next run-step change, `STEPC_OWNER_IDS` stays 3c 3e, merge rules only if B-1c3 merges, new step inputs for 4-9 the owner's (89a/94a) | **yes, in form** (133a asks the owner to approve (a) and (b) with the stage map); **not a stop for R4** (the brief; R4 is no gated commit) | drafted as Q-155-129 and Q-155-130 (section 5), asked with the re-plan's stage map, not now | ask now, before R4 (no gain: R4 needs neither) |
| OP-15 | R4's message | no | section 2's text in R3's form | a two-line body naming only the notes and the corrections |
| OP-16 | The id in R4's evidence `docs_hops` call | no | `4` (the next commit's id in corr L3's map) | omit the call (R3 made one as evidence; 130a's precedent) |

**stop_needed: false.** No owner-reserved point blocks R4's contents; every point above is a session point under the
standing direction, except OP-14 (owner-reserved in form, for the next stage) and OP-6's later placements (the
owner's, at the re-plan).

## 5. Drafted for the next stage (not asked; numbers proposed from NEXT_Q)

> **Q-155-129** (header `Commit 4 hop`): SJL-15.5: R4, the records commit after 3g (docs only, two files, no test
> input), now sits between commit 3g and commit 4. v13 lets a step's commit stand over a docs-only commit only for 3a,
> 3b (87a) and 3c (130a), so commit 4's steps over R4 would be refused. Answer 133a said this change would be asked with
> the stage map. Which way?
> 1. **"Allow one hop for 4 (Recommended)"**: a reviewed v13 change lets commit 4 stand over at most that one
>    docs-only commit, never a merge, touching no test input, held in the test tool's library beside 3c's (fix 10's
>    form), with a self-test case and a new list hash. Cost: one v13 change stage, no test run.
> 2. **"One hop for every later"**: the same allowance for every commit after 3g over one records commit each; fewer
>    later changes, a wider rule.
> 3. **"Hold commit 4"**: no change now; commit 4 waits for a later decision.

> **Q-155-130** (header `Commit order`): SJL-15.5: the test tool knows the commit order only to 3g, so commit 4 has
> no place in it; its last-commit rows (two reference rows marked "to every later commit") reach further when it grows.
> The order is a constant of the tool's config file. Which way?
> 1. **"Library-held order (Recommended)"**: extend the order to commits 4.. in the tool's library, as fixes 10-13 held
>    their lists, the config file unchanged; the change states what the "to every later commit" rows then cover;
>    self-test, new list hash. M-1's refusal rides on it.
> 2. **"Config edit, named"**: edit the config file under a named exception, with the same tests.
> 3. **"Decide with the map"**: hold until the stage map is approved.

## 6. Notes for the session

- **Work files** (under `b1/r4/work/`, written by this check, each named by its sum): `readme-r4-paras.md` `4cb71917`
  (the draft, one paragraph per line); `readme-r4-wrapped.md` `92af82a2` (1(a)'s exact text); `public-api-r4-insert.md`
  `22f7c208`; `message-r4-body.txt` `f48577e3`; `quotes.py` `2f2b958f` and `quotes2.py` `9e07fb7e` (owner-answer
  segments and their greps hits, printing only); `check_draft.py` `a60f0654` (wraps the draft and checks it, writing
  only `readme-r4-wrapped.md`). The implementer may build b1/r4/src from them, or anew from this file.
- **This check's own read-only slips, for a late DEPARTURE** (none wrote outside `b1/r4/`):
  1. One `ls` of the `v13/scripts` folder (listing by directory, not by explicit name), between 2026-12-17T20:48:17Z and
     20:55:55Z (both `date -u` stamps of this check's calls).
  2. `cd <dir> && ...` in two shell calls (the sha256 list of the dated texts and the first blob loop), and `cd` on its
     own line before `python3 -I -B` in each of the nine python3 calls (to give python3 a cwd under sjl-rest2); the
     rule bans `cd` in a compound.
  3. The first blob loop used relative paths after `git -C`, so `git hash-object` failed and printed errors (no file
     read or written); rerun with absolute paths.
  4. Reads of paths named by the records without a separate existence check first (each read succeeded or printed a
     read error); two `git rev-parse <c>:<path>` reads printed "fatal: path ... does not exist" for backup trees that do
     not hold the path (stderr, unredirected).
  5. Two `python3 -I -B -` edits of `work/quotes2.py` from stdin (the first wrote its one replacement after its assert;
     the second asserted, failed and wrote nothing); that edit was then made with the Edit tool. No `sed -i`.
- `sjl-rest2/plan.md` is `d5da36c6` (165 lines; L165 RB-31's launch by the session); the brief named no sum.
- NEXT_Q: Q-155-129 and Q-155-130 are drafted here for the next stage, not asked; Q-155-127 unused; Q-155-106 reserved.
