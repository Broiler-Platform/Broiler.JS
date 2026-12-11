# SJL-15.5, commit 3a (c3a2, c3a3, c3a4, committed as `efc1ecee`): every surviving fact (RB-2b records reading)

**What this file is** [S]. Written on 2026-12-11 (stage RB-2b of the SJL-15.5 B-1 redo, paper only), **after the lost
B-1 runs were seen** (B-1r to B-1c2s; the container loss of 2026-12-10/11), under the owner's answers 87a to 99a. It
collects, from the surviving records, what can be known about commit 3a: its route, its candidates and retakes
(c3a2, c3a3, c3a4), its patches, residuals and snippets, its step answers, and the readings and carry-forwards that
touch it, so that the redo's fresh paper design of 3a (87a) can re-derive it. **It is not the lost design-3a-74a.md,
fix plan, patch, brief, report or record, and must never be presented as one.** Where it says what a fact means for
the redo, that is this reading's [inference] and decides nothing. Owner-reserved points are drafted in section 15 as
questions; the one drafted there is now numbered `Q-155-58` (renumbered 2026-12-11 at RB-2b's fix round 2: NEXT_Q
Q-155-57 is RB-1b's question; this draft is superseded by `design-3a.md` section 10's Q-155-58). Nothing here is asked, admitted or decided.

**Tags.** `[VERBATIM transcript Lx]`: byte-exact from the partial transcript extract
(`rebuild/src/transcript-extract.txt`, sha256 `5a3b4c3a1708ac60f6f928a6948f46099cfa8d51c76dfac25d018f5993dbe32d`), a whole line, a range or an excerpt
of one; a JSON-escaped line is quoted raw, so `\n` and `\"` may appear; the note says what mechanical step was applied (a
grep or Read prefix removed) and nothing else was changed (in tables, a bare `Lx` is a transcript line and `RR Lx` a
line of the recovered B-1c2r report). `[RECOVERED b1c2r-run-report.md Lx]`: byte-exact from
`rebuild/out/recovered/b1c2r-run-report.md`, the whole B-1c2r report (sha256 `b4dd1ef92ca7c2ba6dd61eddca170e39031f5fa35b9e3f90cd18f21da5f9680b`, the sum the
transcript attests at L225 for `s155/b1c2r-run-report.md`); its line numbers are the report's. `[MERGED <path>@18345e2b
Lx]`: byte-exact from Broiler.JS `main` by `git show`. `[CODE <path>@783e5759 Lx]`: byte-exact from the redo's base by
`git show` (783e5759 equals 18345e2b outside `docs/` [checked 2026-12-11]); code, not a record. `[SUMMARY session seed
Lx]`: the seed's paraphrase (sha256 `1749c4fb2c97dcde659cda5f386010d2ba372d7a44973a5f410b24c8342ba650`), never a lost text.
`[RECORDS-AFTER-LOSS ...]`: the original records written after the loss (the reconstruction's last section, sha256 of
the file now `50d2412bdc03e4b8acb99f10481c6311c8113f1ef68540fa4350ff9bb38cc66f`). `[DRAFT ...]`: a draft of this redo or of the rebuild (re-plan sha256
`2bdb30387e85a9fdcd16177afbc995a9e97434e06fb326456e0f09f7e7cb5fe2`), not a record. `[LOST]`: known to have existed, text in no surviving source. `[inference]`:
this reading's, deciding nothing. `[checked 2026-12-11]`: established here with read-only `git`, `python3 -I` or node
v22. Every quote sits in a `~~~~~` fence and was cut by `rb2b/work/facts3a/gen_facts3a.py` from its source and asserted
against it.

**Naming trap** [inference, from the cited paths]: the lost scratch folder `s155/b1c2/` held 3a's fix plan (`fix-plan.md`,
`src-after-patches.sha256`, engine copies), and `s155/b1c3/` the y04 trace; neither is the 3b launches B-1c2/B-1c2r/B-1c2s.
The launches of 3a are B-1c1 (as [inference]), B-1c1-2 (c3a2), B-1c1-3 (c3a3) and, by [inference], B-1c1b (c3a4).

## 0. Sources read, and the checks made

- The reconstruction `sjl-rest2/common-rules-1118-reconstructed.md` (whole), the re-plan draft's 3a rows, the loss
  inventory, the transcript extract (every line naming 3a, c3a*, y04, the patches or the residuals), the seed, the
  recovered B-1c2r report (whole) and B-1c2s response draft and partial report, Broiler.JS 18345e2b's merged records
  (`correspondence.tsv`, `predeclared.md`, the 12-06 dated file, the README's 59b), the rb2a drafts (`design-1-1c.md`,
  `design-2.md`, the 89a dated-text draft) and code at 783e5759.
- **Checks [checked 2026-12-11]:** the transcript, seed and recovered report hash to the sums above, and the recovered
  report's sum equals the one the transcript prints at L225; `git diff --name-only 783e5759 18345e2b -- . ':!docs'` is
  empty; y04's program text, cut from transcript L1024 into `rb2b/work/facts3a/y04.js` (sha256 `c80cd8d92875d8ce2f3ce25c7039506552b40ab2fbcb5bf77ab8f41eee8b795c`), was run
  by node v22.23.5 as a Script (`rb2b/work/facts3a/oracle.js`: `vm.runInContext` in a fresh context, then
  `vm.Script.runInThisContext`); both printed `undefined:function` (section 5.3). Nothing was built or run otherwise.

## 1. The objects and attempts of 3a, in order

| Step | Object / id | What happened | Sources |
|---|---|---|---|
| B-1r | 3a's first draft (id [LOST]) | stopped on the 3a route; B-1r drafted Q-155-28; answered 74a | seed L24-25; L816 (section 3) |
| B-1c1 [inference: 3a's first gated launch after 74a] | candidate from `s155/b1/c3a/src` [inference] (id [LOST]) | step c failed at 8.1x, its 35c rerun passed; 75a then governed 3a's retakes | L2035, L1554, L954 (sections 4, 9.1) |
| B-1c1-2 (c3a2) | dev object `0f22f5c0` over R1 `4aeeedae`; source `s155/b1/c3a/src` = src-after-patches `c1da3e4e` (patches 01, 02) | three development checks; stopped on y04 (object:function); answered 76a | L1023-L1024, L820 (section 5) |
| y04 trace | workflow `sjl155-3a-y04-trace` (run `wf_369dd45d-a0c`), output folder `s155/b1c3/` | patch 03 `2faa974b`; answered 77a | L889, L1008-L1065, L821 (sections 5, 6) |
| B-1c1-3 (c3a3) | candidate id [LOST]; report `s155/b1c1-3-report.md` `bec44d5a` | step c passed at the first taking; step-d stop, Q-155-7 at 3a; answered 78 (78a/78b [LOST]) | L822, L823, L2035 (section 7) |
| c3a4 (launch named B-1c1b by [inference]) | committed as 3a `efc1ecee4e0bfb3d48abdaf84cc904cc2d382c0e`; candidate id, tree and message [LOST] | step c passed at the first taking; steps a-e kept as `b1/c3a4/{a, b, c, d, e-*}`, A3_PREV of 3b | seed L26-27; RR L17, L39 (section 9) |
| R2 | `b5869e9bade3bf06c8afba5da6a25b8626c2492e`, parent `efc1ecee` | records commit over 3a, five docs paths | RR L17-L19 |

[SUMMARY session seed L14-L17] (the lost commits; R2's parent is 3a) (quoted byte-exact from the seed; its content is the session's paraphrase, not a lost text)

~~~~~text
Lost local commits on sjl-15-5 (never pushed, by rule "sjl-15-5: no push until B-3"): commit 2 3a4ab10f, merge
0c54e7f2, R1 4aeeedae (records commit), 3a efc1ecee, R2 b5869e9bade3bf06c8afba5da6a25b8626c2492e (records commit over 3a,
tree f4f7e4f3, parent efc1ecee4e0bfb3d48abdaf84cc904cc2d382c0e; R2 changed five docs paths). Dangling candidates also
lost: 3b de1fa3a9 (B-1c2), 940a72da (B-1c2r, tree 7bd8e7ed), dev object e46d5f53.
~~~~~

[SUMMARY session seed L24-L27] (3a's history as the session summarised it) (quoted byte-exact from the seed; its content is the session's paraphrase, not a lost text)

~~~~~text
- B-1r (task #128): commit 2 3a4ab10f, merge 0c54e7f2, R1 4aeeedae (not pushed); 3a stopped -> owner question on the 3a
  route (74a: "Read Resolve via compiler walk").
- 3a went through c3a2 (stop on y04 -> 76a revise and retake), c3a3 (77a patch 03 2faa974b), c3a4 committed as 3a
  efc1ecee. Step-d stop at 3a was Q-155-7, answered 78 (78a/78b; w15 row of 2026-12-09 under 78b).
~~~~~

[RECOVERED b1c2r-run-report.md L16-L24] (B-1c2r re-entry at R2: R2's parent is 3a's full id; R2 changed only docs; the freeze diffs at 3a)

~~~~~text
- **Branch:**
  - `sjl-15-5` = HEAD = `b5869e9bade3bf06c8afba5da6a25b8626c2492e`, tree `f4f7e4f3`, parent `efc1ecee4e0bfb3d48abdaf84cc904cc2d382c0e`.
  - The chain is as filled. No upstream. Merge-base is `18345e2b`.
  - `git diff --name-only efc1ecee b5869e9b` gives R2's five docs paths.
- **Bundle:** `251389f96c70751a89cd98f9a0c513cad82eaccd0d5d29111b0a6db1d4b1de35`, verify okay, one head `b5869e9b`.
- **Freeze and frozen files:**
  - Freeze diffs `159fd811..{18345e2b, 4aeeedae, efc1ecee, b5869e9b}` all returned rc 0.
  - PR-155-3 is empty.
  - The four frozen blobs and the 12-08 file (`ba2023f7`, `8665f7c3`) are unchanged at all four commits.
~~~~~

[RECOVERED b1c2r-run-report.md L51, excerpt]

~~~~~text
- **Item 4 grep:** no path any step reads was changed by B-0, R1, 3a or R2.
~~~~~

[VERBATIM transcript L1023, excerpt] (the y04-trace workflow's context: 3a's development object sat over R1)

~~~~~text
= the 16 compiler files of dangling dev object 0f22f5c0 over 4aeeedae in /home/user/js-sjl155; engine and runtime are as at 4aeeedae
~~~~~

[inference] 3a sat over R1 `4aeeedae` (the dev object above), and R2 over 3a; the commit's own parent line is [LOST].

## 2. The rows 3a takes

### 2.1 What the merged records give commit 3, and the split into 3a, 3b, ...

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-06.md@18345e2b L53] (reading (s): commit 3's rows and the consecutive commits 3a, 3b, ...; readings (t) and (u))

~~~~~text
Session readings under the 2026-10-18 direction at the same time (alternatives recorded): (s) commit 3 reads every row the correspondence table (a0/corr/correspondence.tsv field 5) gives to commit 3, as the brief lists them: SC1, SC2, DE1-DE3, RS1-RS4, FF1-FF6 (FF3's Arguments/ArgumentsMapped and FC1's FreeNames/Captured included), AB1, LB1, PN1, MR1, MR2, NE1, FC1, EE1, EE2; it may be made as consecutive commits 3a, 3b, ... (one row family each, each candidate gated a-e and compared before commit) (alternative: leave SC1, SC2, DE1, DE2, RS1-RS3, FF6 to commits 4-9 by a dated reading); (t) commit 3's SeparateVariableParameterNames is read as a composition of FF4, DE2 and FF2, since the model has no var-name fact for it to compute a second time; the parameterBindings gap ("arguments" left out of FDI's parameterBindings) is carried to A-3's records (alternative: put it to the owner now); (u) the window-1 probe moves seen only in development checks (k01, k02, k07, w12 at dev6) are not put to the owner now; they are measured at commit 3's gated steps and asked there as Q-155-7 if they remain (alternative: ask on the development results).
~~~~~

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-06.md@18345e2b L51] (answer 53b, which 74a's route follows ('read the model's answer, not the compiler's own test'))

~~~~~text
53b (2026-12-06, same time; Q-155-25, the alias skip in commit 3's draft): Asked: "SJL-15.5 (Q-155-25, commit 3's draft): to undo window-1 probe moves seen in a scratch check, the draft skips an Annex B alias for a block function named `arguments` in a non-arrow function. It decides this by testing the alias's name and the function's node kind. The model already says which binding the alias is: `BindingKind.Arguments`, or `EnvironmentOf(fn).Arguments`. Whether the two tests agree on every input is not shown. The plan says not to adjust code until a move disappears by computing a model fact a second time. Which form should commit 3 use?" Chosen: "Read the model's answer (Recommended)" — "Commit 3 tests `alias.Kind == BindingKind.Arguments` (or identity with the model's Arguments binding) in place of the name and node-kind test, so it reads the model rather than computing it again. The scratch checks are retaken; any move that remains is reported by row." Not taken: "Keep the name test".
~~~~~

[MERGED docs/evidence/sjl-15-001/README.md@18345e2b L1383-L1387] (the README's lead-in to answers 59a-59c: 59b is to be recorded in 3a's cut-over record)

~~~~~text
**The owner's answers 59a to 59c of 2026-12-07**, given after SJL-15.5's scratch steps were seen and before any judged
run, quoted verbatim as the session's record holds them, with the options not taken. Answer 59a is also carried by the
dated rule file of 2026-12-08, which it orders; answer 59b concerns SJL-15.5's commit 3a, which is not yet made, and is
recorded in its cut-over record when that commit is made; answer 59c is applied in the note under decision PR-155-20 in
[`SharedLibraries.md`](../../roadmap/SharedLibraries.md):
~~~~~

[MERGED docs/evidence/sjl-15-001/README.md@18345e2b L1391-L1393] (answer 59b (Q-155-27, commit 3a): the AB1 alias walk, 'Keep the walk, recorded')

~~~~~text
- 59b (Q-155-27, SJL-15.5 commit 3a; asked with 59a). Q: the Annex B alias's variable scope (row AB1) is found by the draft's own walk over the model's public scopes (kind, parent; scope-kind filter), the walk the library does internally (AnnexBVarScope); no public member gives it; 53b asked commit 3 to read the model's answer. Which form?
  Chosen: "Keep the walk, recorded (Recommended)" - the walk reads only public scope facts; recorded in the cut-over record as a composition of public answers, as reading (t) recorded FF4's names. No library change; the library commit stays 159fd811.
  Not taken: "Add the member to the model first"; "Hold 3a for a redesign".
~~~~~

[inference] 59b's record is to be made in 3a's cut-over record "when that commit is made"; that cut-over record, if
R1/R2 or 3a carried it, is [LOST].

### 2.2 Which rows were 3a's, in the records' words

[VERBATIM transcript L816, excerpt] (74a's header names the row)

~~~~~text
3a route, row RS2
~~~~~

[VERBATIM transcript L1023, excerpt] (the y04-trace workflow's description of 3a's content)

~~~~~text
RS2 'arguments' bindings for block functions named arguments, arrow eval shadows, rule (b) eval registration, with lowering
~~~~~

[RECOVERED b1c2r-run-report.md L52, excerpt]

~~~~~text
- **Item 5:** R2's README gives the rest of RS2, RS1 and RS3 to commit 3b, and names F5 and X4.
~~~~~

[RECOVERED b1c2r-run-report.md L108, excerpt] (3b's rows)

~~~~~text
- **Rows:** RS1's `GetVariable` half, the rest of RS2, and RS3, under design-3b.md as design-3b-rev.md revises it.
~~~~~

[inference] So 3a took part of RS2 (the `arguments` bindings of block functions named `arguments`, arrow eval shadows,
rule (b) eval registration), and by 59b the AB1 alias walk; whether 3a also took RS1's other half (not `GetVariable`) or any
other row of reading (s) is not said by any surviving line [LOST]. R2's README text is [LOST].

### 2.3 The correspondence rows 3a's records touch (merged, field 5 = the commit that moves the row)

[MERGED docs/evidence/sjl-15-001/cutover/predeclared/a0/corr/correspondence.tsv@18345e2b L6] (the header row)

~~~~~text
row	COL	fact (COL)	class across both engines (COL)	commit that moves it	check at that commit	expected class and row, or "no move"	flagged
~~~~~

[MERGED docs/evidence/sjl-15-001/cutover/predeclared/a0/corr/correspondence.tsv@18345e2b L12]

~~~~~text
AB1	:43	Annex B.3.3 block-function aliases	Correction of Broiler.VM for V028 (as COL's dated note of 2026-12-03 reads it, :134-178); same otherwise; implementation-defined	3 (AnnexBAlias, BindingKind.BlockFunctionAlias, Declaration.IsIfClauseFunction replace the AnnexBFunctionNames reads)	probes V023-V030; vectors semantics/annex-b (no broiler-js divergence line at revision 45); t262 annexB subset	no move	K1 (an arrow's parameter, an arrow with non-simple parameters, a later lexical declaration; t262 annexB/language/global-code/script-decl-lex-collision.js failing at W2's base, SL:4314-4325): C1T has no AB1 row, so a fail->pass or moved outcome is "a C1 difference that no row explains" (R:55, :91): no row; stop, Q-155-7
~~~~~

[MERGED docs/evidence/sjl-15-001/cutover/predeclared/a0/corr/correspondence.tsv@18345e2b L15]

~~~~~text
FF3	:46	arguments needed	Same in outcome (each engine's materialisation a policy)	3 (EnvironmentFacts.Arguments/ArgumentsNeeded/ArgumentsMapped replace materialisation on reference and MentionsArguments)	probes V001-V008; CS Issue912ArgumentsShadowTests, Issue914ArgumentsParamVarEnvTests; window 1's probe families (SCRATCH/sjl-rest/w1/s03/verify/probes/ and later)	no move	K14 (the block-function arguments family of answers 32-34, CR:90-104): no row; stop, Q-155-7
~~~~~

[MERGED docs/evidence/sjl-15-001/cutover/predeclared/a0/corr/correspondence.tsv@18345e2b L17]

~~~~~text
FF5	:48	Direct-eval contamination	Correction of Broiler.JS for an arrow's direct eval (V015); same otherwise	3 (EnvironmentFacts.DirectEvalInParameters/DirectEvalInBody, Resolution Dynamic, per function and arrow)	probe V015; vector semantics/scopes/ff5/0004 (part E); CS DirectEvalClosureScopeTests; t262 eval-code subset	C1 FF5 (C1T:21): V015 2 -> 1; parts A, D, E	K5 ((eval)(...) as a direct call, SL:4190-4192): a move beyond an arrow's direct eval is no row; stop, Q-155-7
~~~~~

[MERGED docs/evidence/sjl-15-001/cutover/predeclared/a0/corr/correspondence.tsv@18345e2b L19]

~~~~~text
RS1	:50	Static resolution	Engine policy for storage; same for which declaration	3 (Resolve(Identifier/BindingIdentifier) replaces GetVariable/TryResolveBinding), 4-9 (storage stays the lowering's)	TOOL K; CS CaptureLayoutTests, CapturedNumericLocalTests, CapturedScopeCallbackTests	no move	-
~~~~~

[MERGED docs/evidence/sjl-15-001/cutover/predeclared/a0/corr/correspondence.tsv@18345e2b L20]

~~~~~text
RS2	:51	Dynamic markers (with, sloppy direct eval)	Same	3 (Resolution Dynamic(reason), DynamicScopes)	probes V018, V019; CS Issue828WithClosureUnscopablesTests, Issue921EvalWithOrderingTests	no move	-
~~~~~

[MERGED docs/evidence/sjl-15-001/cutover/predeclared/a0/corr/correspondence.tsv@18345e2b L21]

~~~~~text
RS3	:52	Unresolvable names	Same on the wide path	3 (ResolutionKind Global)	probes V020, V021	no move	-
~~~~~

[MERGED docs/evidence/sjl-15-001/cutover/predeclared/a0/corr/correspondence.tsv@18345e2b L22]

~~~~~text
RS4	:53	Assignment to a const	Same on the wide path	none (COL:53 "Unchanged": a run-time TypeError)	probe V022	no move	-
~~~~~

### 2.4 The flagged differences 3a's records touch (predeclared list, section 7)

[MERGED docs/evidence/sjl-15-001/cutover/predeclared/a0/list/predeclared.md@18345e2b L177] (K1, AB1)

~~~~~text
| K1 | AB1: an arrow's parameter, an arrow with non-simple parameters, a later lexical declaration; test262 `annexB/language/global-code/script-decl-lex-collision.js` fails at W2's base (`SL:4314-4325`) | **no row** (`C1T` has no AB1 row) |
~~~~~

[MERGED docs/evidence/sjl-15-001/cutover/predeclared/a0/list/predeclared.md@18345e2b L181] (K5, FF5)

~~~~~text
| K5 | FF5: `(eval)(...)` as a direct call (`SL:4190-4192`) | **no row** beyond FF5's arrow (V015) |
~~~~~

[MERGED docs/evidence/sjl-15-001/cutover/predeclared/a0/list/predeclared.md@18345e2b L190] (K14: y04 is in its window-1 list)

~~~~~text
| K14 | The block-function `arguments` family of answers 32-34 (q01, q02, q04; x02, x05-x08, y03, y04, y06; z01-z14), on Broiler.JS's compiler | **no row**; expected no move |
~~~~~

[MERGED docs/evidence/sjl-15-001/cutover/predeclared/a0/list/predeclared.md@18345e2b L54] (K1, K13, K14 at part A)

~~~~~text
- **K1** (AB1's script-decl-lex-collision.js and its forms), **K13** and **K14** at part A: no row (section 7).
~~~~~

[MERGED docs/evidence/sjl-15-001/cutover/predeclared/a0/list/predeclared.md@18345e2b L171] (window 1's probe families: 'no move' but under K14)

~~~~~text
(`SCRATCH/sjl-rest/w1/s03/verify/probes/` and later), run at A-2 for reference: **no move** but under K14.
~~~~~

[RECOVERED b1c2r-run-report.md L118, excerpt] (at c3b2-dev1, window 1)

~~~~~text
The K14 family was at 3a's answers.
~~~~~

[VERBATIM transcript L47, excerpt] (the B-1c2r design lens, as launched; HTML-escaped in the extract)

~~~~~text
d2-18 object-&gt;number; K5/K14 unmoved?
~~~~~

## 3. Answer 74a (rules line 394) and the session readings at rules lines 399, 402 and 410

The question (Q-155-28, drafted at B-1r) and its header: [LOST]. 74a carries "as its surviving words read" (88a,
section 12).

[VERBATIM transcript L816] (rules line 394 as `grep -n` printed it; grep's `394:` prefix removed)

~~~~~text
- **74a (3a route, row RS2; B-1r drafted Q-155-28 on a premise the reviews and verifier found wrong: `SemanticModel.Resolve(Identifier)` answers both kinds - arrow `arguments` under its own sloppy direct eval Dynamic/SloppyDirectEval, block function named `arguments` Dynamic/BlockFunction, every other block-function alias Static - and typed shared-tree nodes expose their children publicly):** "Read Resolve via compiler walk (Recommended)": (a1) Follows the brief's letter and answer 53b (read the model's answer, not the compiler's own test). 3a gets a typed walk from ParseResult.Tree inside the compiler folder plus the offset map (throwing on collision); Resolve's Dynamic/SloppyDirectEval answer selects dev8's eval-shadow lowering; a new lowering for the block-function `arguments` binding. No Frontend change, no v11 mk-tree, no publication. The continuation designs the walker and lowering with review before the candidate, keeps 3a's seven gated steps; any remaining move is Q-155-7. Not taken: "Read Resolve via Parser bridge" (a2; map in the bridge; needs a v11 mk-tree, hashed and self-tested); "Keep compiler's decision, recorded" (b; dev8 as drafted, recorded as compiler state over model facts; dev8's block-function moves remain, Q-155-7); "Hold 3a for a redesign" (d). (c) "add a model lookup member first" was not offered: a public route exists, and (c) carries Q-155-9's consequences.
~~~~~

[VERBATIM transcript L817] (rules line 399 as `grep -n` printed it; grep's `399:` prefix removed; a session reading under 74a/76a; its enclosing block header [LOST])

~~~~~text
  - **R-4:** run the candidate, then draft Q-155-7 from the real answers. Not taken: asking the owner to pre-admit the predicted moves.
~~~~~

[VERBATIM transcript L818] (rules line 402 as `grep -n` printed it; grep's `402:` prefix removed)

~~~~~text
  - **F9-R:** accepted as an R-3 residual for 3b (a latent away move, no window-1 probe). Q-155-7's draft must list every known residual by name, with its D2 snippet answers. Not taken: leaving such residuals out of Q-155-7.
~~~~~

[VERBATIM transcript L819] (rules line 410 as `grep -n` printed it; grep's `410:` prefix removed)

~~~~~text
  - **Residuals R-3 (e), X3-K and X3-N accepted for 3b** as recorded latent away moves (snippets c3a2-16 to c3a2-18; no window-1 probe, corpus input or test), by the F9-R precedent above; Q-155-7 lists them by name with snippet answers. Not taken: asking the owner now; holding 3a for a frame-model redesign.
~~~~~

[inference] Lines 399-410 come between 74a (394) and 76a (414), so they were recorded while 3a ran under 74a (B-1c1 and
B-1c1-2). F9-R (402) is "retired" by 76a's header (section 5); R-3 (e), X3-K and X3-N (410) stay residuals through
77a and 78 (sections 6-8).

## 4. Answer 75a [LOST] and 3a's step c

75a's text is [LOST]; the seed and one quotation remain:

[VERBATIM transcript L954, excerpt] (the session quoting 75a in the paper-retake workflow wc1kv9qkx; not provably byte-equal to the lost line)

~~~~~text
75a: 'If the timing test fails at c3a2's step c and again at its 35c rerun, that is a stop'
~~~~~

[SUMMARY session seed L70-L71] (75a in the seed's list of answers known only by reference) (quoted byte-exact from the seed; its content is the session's paraphrase, not a lost text)

~~~~~text
72a (commit 2's step c: 27d7db41 failed 8.9x then 9.5x; a locked measurement), 73a (step-c stop rule with 35c; read
with 35c as "the 35c and 73a stop"), 75a (3a's retakes: one rerun; both failing a stop), 78 (78a/78b), answers 1-71
~~~~~

[VERBATIM transcript L1885, excerpt] (the B-1c2s response draft, never accepted)

~~~~~text
"75a is not extended to later commits", 80a
~~~~~

[inference] 75a was given before c3a2 ran (it names c3a2's step c) and after a step-c event at 3a; the only 3a step-c
failure on record is B-1c1's (section 9.1). Under 88a a lost text is not applied, and 90a now governs step c of the
redo's 3a (section 12).

## 5. c3a2, the y04 stop and answer 76a (rules line 414)

### 5.1 Answer 76a

[VERBATIM transcript L820] (rules line 414 as `grep -n` printed it; grep's `414:` prefix removed)

~~~~~text
- **76a (y04-eval-read-nested-gated.js at c3a2 dev object 0f22f5c0: object:function in all three checks; commit 2 undefined:function; design and edition function:function; neither, outside the recorded residuals; residuals R-3 (d), R-3 (e), X3-K, X3-N, F5, X4 listed with their answers; F9-R retired):** "Revise and retake (Recommended)": Finish the root-cause trace and check first whether the cause is in engine code outside the compiler folder. If there is a fix inside the compiler folder, it gets reviewed and 3a is retaken as c3a3, with all checks and gated steps fresh. If the fix would have to go outside the compiler folder, it comes back to the owner. Not taken: "Record as residual, take steps" (y04 added to the 3b residual list; c3a2's seven gated steps taken on the current code; the move reaches Q-155-7 at step d); "Hold 3a".
~~~~~

The question as asked (its number [LOST]; [inference] the y04-trace verifier's "owner decision beyond Q-155-33",
L1063, suggests Q-155-33 was the question of that time, which no line confirms): [LOST].

### 5.2 c3a2's state and y04 as the y04-trace workflow recorded them

The workflow `sjl155-3a-y04-trace` (script `sjl155-3a-y04-trace-wf_369dd45d-a0c.js`, listed at L889; its first 60
lines printed with `cut -c1-1500`, so L1023-L1024 and L1046 end where the cut fell). Its other 3a workflows are named
only:

[VERBATIM transcript L889-L891] (the session's list of earlier workflow scripts: the 3a ones)

~~~~~text
sjl155-3a-y04-trace-wf_369dd45d-a0c.js
sjl155-3a-patch02-rev-wf_8c5a2673-1c0.js
sjl155-3a-fixplan-wf_7e433cd5-2b1.js
~~~~~

[VERBATIM transcript L1008-L1010] (the workflow's name and description)

~~~~~text
export const meta = {
  name: 'sjl155-3a-y04-trace',
  description: 'Paper trace of the y04 neither move at c3a2: two independent root-cause traces, judge, write fix plan or owner facts, three-lens review, fix, verify',
~~~~~

[VERBATIM transcript L1021] (its output folder)

~~~~~text
const OUT = `${S}/s155/b1c3`
~~~~~

[VERBATIM transcript L1022] (PAPER ONLY rule of that workflow)

~~~~~text
const COMMON = `PAPER ONLY. Do NOT build, run dotnet, run.sh, any gated script or the gate lock, and do not check out or edit anything in /home/user/js-sjl155 (read it and its git objects only). Allowed: python3 -I helpers, 'patch' on scratch COPIES, and light node runs (node is the edition oracle; note V8's known deviations). Write ONLY under ${OUT}/ (scratch copies under ${OUT}/work/; never the scratchpad root, never /tmp elsewhere). Never edit ${S}/s155/b1/c3a/src or anything under ${S}/s155/b1/ or ${S}/s155/b1c2/.
~~~~~

[VERBATIM transcript L1023] (the context: 3a's content, design, fix plan, window-1 table, candidate source)

~~~~~text
Context: SJL-15.5 commit 3a of Broiler.JS (compiler folder Broiler.JS/Broiler.JavaScript.Compiler/ = CMP; RS2 'arguments' bindings for block functions named arguments, arrow eval shadows, rule (b) eval registration, with lowering). Design ${S}/s155/b1c/design-3a-74a.md (915e2baa) as amended by fix plan ${S}/s155/b1c2/fix-plan.md (464e071a) section 9 (A1, A2', A3); the design's window-1 table ${S}/s155/b1c/r5-rev2-table.md (row y04-eval-read-nested-gated.js at line 260). The current candidate source is ${S}/s155/b1/c3a/src (16 CMP files, = src-after-patches c1da3e4e = the 16 compiler files of dangling dev object 0f22f5c0 over 4aeeedae in /home/user/js-sjl155; engine and runtime are as at 4aeeedae: read them with git show 4aeeedae:<path>; copies of CallFrames.cs/JSContext.cs in ${S}/s155/b1c2/eng and ${S}/s155/b1c2/rt).
~~~~~

[VERBATIM transcript L1024] (c3a2's stop, y04's program text, the diagnostics; cut at 1500 characters by the printing command)

~~~~~text
The launch B-1c1-2 (report ${S}/s155/b1c1-2-report.md: implementer section 4 'What the diagnostics show', reviews, fixer, verifier) stopped after three development checks because window-1 probe y04-eval-read-nested-gated.js (text: function f() { return (() => { var h = () => { var g = () => eval("typeof arguments"); var b = g(); { function arguments() {} } return b + ":" + g(); }; { function arguments() {} } return h(); })(); } f();) answers object:function at c3a2; commit 2 undefined:function; design, fix plan prediction and edition function:function. Everything else was at the prediction. Diagnostics (sources in ${S}/s155/b1/c3a2/diag-dev2/ and diag-dev3/ with expected-rows.tsv; outputs in ${S}/s155/b1/dev/c3a2-dev2/ and c3a2-dev3/ as <name>.out.txt): diag-11 (indirect eval of y04) and diag-19 (plain Script) object:function; diag-18 (y04 as direct eval at a Script's top level) function:function; diag-16 (f(7,8)) object2:function, so the first read reaches f's own arguments object; passing variants: diag-01/12 (outer arrow also reads typeof arguments itself), diag-02/13 (h has no block function), diag-03/14 (eval in h), diag-04/15 (g reads without eval). Read every diag source and output yourself. Reviewers suspected either the compiler's registration of the outer arrow's RS2 binding when the arrow has no own 'arguments' reference (outer kind None) together with h's unowned created binding, or the engine frame walk (JSContext.TryResolveDirectEvalBinding, CallFrames lexical v
~~~~~

[VERBATIM transcript L1036-L1039] (the two tracer angles)

~~~~~text
const ANGLES = [
  { key: 'compiler-side', text: 'Start from the compiler: trace exactly what CMP emits for y04 (rule (b) registrations, eval shadows, the outer arrow\'s RS2 binding and its outer kind, h\'s created binding, what g\'s direct-eval overlay contains, GetVisibleVariables/GetWithFallbackVariables/GetImmediateVarEnvNames, Register calls, frame keys). Then follow the engine at run time only as far as needed.' },
  { key: 'engine-walk', text: 'Start from the engine: trace JSContext eval scope setup (DirectEvalScope, globalVars Put, Shadowed entries), TryResolveDirectEvalBinding and the CallFrames lexical-visibility test for g\'s eval at both reads, and why Script/indirect-eval differs from direct-eval at a Script top level (diag-18). Then identify which compiler-emitted fact the walk depends on and whether CMP can supply it.' },
]
~~~~~

[VERBATIM transcript L1046, excerpt] (the writer's task: patch 03 applies after 01 and 02)

~~~~~text
If an in-CMP fix exists: ${OUT}/patches/03-*.diff (unified, -p1, against the layout of ${S}/s155/b1/c3a/src, applied AFTER the current state, which already contains patches 01 and 02)
~~~~~

[VERBATIM transcript L1046, excerpt] (fix plan 03, addendum A4, the A2' nit)

~~~~~text
Write ${OUT}/fix-plan-03.md: the change, design addendum A4 (and the A2' wording nit: "a non-simple parameter list" where A2' says "a separate VariableEnvironment")
~~~~~

[VERBATIM transcript L1046, excerpt]

~~~~~text
Write the new snippets to ${OUT}/snippets-c3a3/ with ${OUT}/snippets-c3a3.sha256 and ${OUT}/snippets-c3a3.expected-rows.tsv (name, predicted, note with commit 2 [inference] and edition and direction).
~~~~~

[VERBATIM transcript L1046, excerpt]

~~~~~text
Also draft ${OUT}/brief-c3a3-delta.md: numbered edits against ${S}/s155/brief-b1c1-2.md (sha256 bc4ba01689f152e25165c6f9ffc4a2f36f655e95f7cce10b5e3f8a7a2179badd)
~~~~~

[VERBATIM transcript L1052-L1056] (the three review lenses)

~~~~~text
const LENSES = [
  { key: 'cause-soundness', text: 'Is the root cause proved from source, and does it explain every diag output (try to find one it fails to explain)? Does the fix act on the cause rather than on y04\'s surface? Trace y04 and each diag under the patched source yourself.' },
  { key: 'collateral', text: 'What else does the fix move? Re-derive independently (write your own scanner) which window-1 probes, D2 and c3a2/c3a3 snippets and step-c test strings reach the changed code, and trace every hit. Any answer that moves away from its c3a2 observation is blocking unless it is y04 itself or moves toward the edition and is recorded.' },
  { key: 'compile-and-scope', text: 'Does the patch apply cleanly after 01 and 02, compile in principle (types, members, access, overloads, nullability, C# version), stay in CMP with no Frontend/engine/runtime/csproj change, and does the brief delta check (each old text once in brief-b1c1-2.md, no overlap, placeholders listed, carry-forwards present)?' },
]
~~~~~

[VERBATIM transcript L1063, excerpt] (the verifier's first checks)

~~~~~text
Check: (1) the stated root cause from source, re-deriving y04 and every diag output yourself; (2) if a patch exists: it applies after 01 and 02 on a fresh copy with no fuzz and matches src-after-patch03.sha256; changes stay in CMP;
~~~~~

The workflow's results (`y04-cause.md`, the traces, the judge, `patches/03-*.diff`, `src-after-patch03.sha256`,
`fix-plan-03.md` with addendum A4, `snippets-c3a3/`, `brief-c3a3-delta.md`, the reviews, fixer and verifier): [LOST]; only
77a's header (section 6) says what they found.

### 5.3 y04 and the diagnostics, collected

| Item | Answer | Source |
|---|---|---|
| y04 at c3a2 (dev object `0f22f5c0`) | `object:function` in all three checks | L820, L1024 |
| y04 at commit 2 | `undefined:function` | L820, L1024 |
| y04: design, fix-plan prediction, edition | `function:function` | L820 ("design and edition"), L1024 |
| direction at c3a2 | "neither, outside the recorded residuals" | L820 |
| diag-11 (indirect eval of y04), diag-19 (plain Script) | `object:function` | L1024 |
| diag-18 (y04 as direct eval at a Script's top level) | `function:function` | L1024 |
| diag-16 (`f(7,8)`) | `object2:function` ("the first read reaches f's own arguments object") | L1024 |
| diag-01/12, -02/13, -03/14, -04/15 | passing variants (answers not given) | L1024 |
| diag sources, `expected-rows.tsv`, outputs | [LOST] (`s155/b1/c3a2/diag-dev2/`, `diag-dev3/`, `b1/dev/c3a2-dev2/`, `c3a2-dev3/`) | L1024 |
| y04 under node v22.23.5 [checked 2026-12-11] | `undefined:function` (both runs) | `rb2b/work/facts3a/y04.js` |

**The oracle differs from the recorded edition answer** [checked 2026-12-11; reading: inference]. node v22 gives
`undefined:function`, commit 2's answer, not the `function:function` the records give for the design and the edition.
The y04-trace workflow said "node is the edition oracle; note V8's known deviations" (L1022). The model at the base
documents the reading under which the first read sees the outer arrow's `arguments` binding that its block function's
evaluation created (an arrow's var environment holds no `arguments`, so the block function's SetMutableBinding creates
it), which gives `function:function`:

[CODE Broiler.ECMAScript/Broiler.ECMAScript.Frontend/SemanticModel.cs@783e5759 L1160-L1167] [checked 2026-12-11] (DynamicReason.BlockFunction)

~~~~~text
    /// <summary>
    /// A block function named <c>arguments</c> whose evaluation sets the running VariableEnvironment's <c>arguments</c>
    /// binding where that environment holds none, an arrow's or a function's with parameter expressions, so that its
    /// SetMutableBinding creates the binding (ECMA-262 Annex B.3.2, FunctionDeclarationInstantiation step 32.a.i.2.c; a
    /// declarative record's SetMutableBinding creates a missing binding when S is false): the entry may gain the name
    /// <c>arguments</c> alone. <i>(Added 2026-11-26, at SJL-15.2 stage 5b.)</i>
    /// </summary>
    BlockFunction = 2,
~~~~~

[inference] node's `undefined` first read fits a var binding of `arguments` made at FunctionDeclarationInstantiation in
the inner arrow (no exception for the name `arguments`), that is, a V8 deviation on this shape; this reading does not
settle which answer the edition gives, and the redo's 3a design must cite the clause for each K14-shaped expected answer
rather than take node's (section 15).

## 6. Answer 77a (rules line 417): y04's cause and patch 03

[VERBATIM transcript L821] (rules line 417 as `grep -n` printed it; grep's `417:` prefix removed)

~~~~~text
- **77a (y04's cause: a script-host tail call pops the RS2 holder's frame before the callee runs; patch 03 2faa974b, one CMP file, resolves the tail call inside the frame-pop try for holders with a direct eval or with within; reviewed and verified on paper; three away shapes outside window 1, the corpus and the tests: RS2 escape c3a3-10/11 (predates patch 03; an in-CMP option exists that reverses part of patch 01's skip), program-scope walk c3a3-13 (predates) and c3a3-12 (made by patch 03; engine fix only), X3-K tail form c3a3-07 (made by patch 03)):** "Retake with patch 03 (Recommended)": Retake 3a as c3a3 with patch 03, every check and gated step taken fresh. Record the three shapes as known wrong answers that go to Q-155-7 at step d. Write the engine fixes down for 3b or later engine work; no change outside the compiler folder now. Not taken: "Add escape fix, then retake" (patch 04 for the RS2 escape first); "Allow an engine fix" (a lexical lookup for eval code outside CMP; 3a waits).
~~~~~

### 6.1 Patches 01, 02 and 03: every surviving statement of their effect

| Patch | Id / sum | Effect, in the records' words | Sources |
|---|---|---|---|
| 01 | [LOST] | contains a "skip" ("an in-CMP option exists that reverses part of patch 01's skip"); [inference] the alias skip 53b names ("skips an Annex B alias for a block function named `arguments` in a non-arrow function"), as read under 53b; not confirmed by any line | L821; 12-06 L51 |
| 02 | [LOST]; a revision workflow `sjl155-3a-patch02-rev-wf_8c5a2673-1c0.js` existed | [LOST] | L890 |
| 01 + 02 | src-after-patches `c1da3e4e` (16 CMP files; `s155/b1c2/src-after-patches.sha256`) | c3a2's source = `s155/b1/c3a/src`; fix plan `s155/b1c2/fix-plan.md` (`464e071a`) section 9 (A1, A2', A3) amends design-3a-74a.md (`915e2baa`) | L1023, L1046 |
| 03 | `2faa974b`, one CMP file | "resolves the tail call inside the frame-pop try for holders with a direct eval or with within"; makes c3a3-12 (program-scope walk) and c3a3-07 (X3-K tail form) | L821 |

The patches' texts, the 16 files' sums and design-3a-74a.md, fix-plan.md (A1, A2', A3), fix-plan-03.md (A4) and
`r5-rev2-table.md` (the design's window-1 table; y04 at its line 260) are [LOST] (loss inventory, 3a's row).

## 7. c3a3, its step-d stop and Answer 78 (rules lines 424-428)

[VERBATIM transcript L822] (rules line 424 as `grep -n` printed it; grep's `424:` prefix removed)

~~~~~text
## Answer 78 (SJL-15.5 B-1c1-3's step-d stop, Q-155-7 at 3a; asked and answered about 2026-12-09T19:00Z, after s155/b1c1-3-report.md bec44d5a and its three reviews, fixer and verifier were seen)
~~~~~

78a and 78b: [LOST] (between rules lines 424 and 428). One sub-bullet survives:

[VERBATIM transcript L823] (rules line 428 as `grep -n` printed it; grep's `428:` prefix removed)

~~~~~text
  - The fixer's corrected Q-155-7 text (per-file names, o01-o04, the three-answer residual table, the engine options for the away residuals under 77a) is the text the question summarised. The recorded away residuals (RS2 escape, X3-K both forms, program-scope walk, R-3 (e), X3-N) and X4 stay residuals for 3b or later engine work under 77a; no away option was asked because none lies in window 1, the corpus or the tests. Not taken: a third question on them.
~~~~~

[VERBATIM transcript L525, excerpt] (a B-1c2r lens)

~~~~~text
Q-155-7 keeps its number, as at 3a (answer 78 was 'Q-155-7 at 3a').
~~~~~

Also [LOST]: `s155/b1c1-3-report.md` (`bec44d5a`), its three reviews, fixer and verifier, the fixer's corrected Q-155-7
text (per-file names, o01-o04, "the three-answer residual table", the engine options) and the 2026-12-09 dated row (w15)
that 78b admitted [inference from the seed's "w15 row of 2026-12-09 under 78b" and 79a's "superseding its 2026-12-09 row
under 78b"]. Under 88a, 78a/78b are not applied from a summary (section 12).

## 8. Residuals, with every surviving snippet answer

| Residual | What the records say | Snippets | Snippet answers | Status at the loss |
|---|---|---|---|---|
| F9-R | "accepted as an R-3 residual for 3b (a latent away move, no window-1 probe)" (rules line 402) | [LOST] | [LOST] | "F9-R retired" (76a, rules line 414) |
| R-3 (d) | listed "with their answers" at 76a | [LOST] | [LOST] | listed at 76a; absent from 78's list (rules line 428) [inference: settled or folded, not said] |
| R-3 (e) | "accepted for 3b as recorded latent away moves" (rules line 410) | within c3a2-16 to c3a2-18 [which one: LOST] | [LOST] | "stay residuals for 3b or later engine work under 77a" (rules line 428) |
| X3-K | as R-3 (e) (rules line 410); "X3-K tail form c3a3-07 (made by patch 03)" (77a) | within c3a2-16 to -18; c3a3-07 | [LOST] | "X3-K both forms" stay residuals (rules line 428) |
| X3-N | as R-3 (e) (rules line 410) | within c3a2-16 to -18 | [LOST] | stays a residual (rules line 428) |
| F5 | listed at 76a; R2's README names it; the 3b message names it (carry-forward 42's grep hits "lines 54, 58, 74 and 81 (F5 and X4)"); 79a's not-taken option "Keep F5 out of 3b (F5 to a later commit, reopening 78b)" | [LOST] | [LOST] | given to 3b [inference from 79a's not-taken option and R2's README] |
| X4 | listed at 76a; "X4 stay residuals for 3b or later engine work under 77a" (rules line 428); R2's README and the 3b message name it | [LOST] | [LOST] | a residual for 3b or later engine work |
| RS2 escape | "predates patch 03; an in-CMP option exists that reverses part of patch 01's skip" (77a); not taken at 77a ("Add escape fix, then retake") | c3a3-10, c3a3-11 | [LOST] | a known wrong answer to Q-155-7 at step d (77a); a residual (rules line 428) |
| program-scope walk | c3a3-13 "predates" patch 03; c3a3-12 "made by patch 03; engine fix only" (77a) | c3a3-12, c3a3-13 | [LOST] | as RS2 escape |

Every residual is "away" or "latent away" and lies outside window 1, the corpus and the tests (rules lines 402, 410,
417, 428). The one surviving observation of a 3a residual snippet is c3a2-16 used as a control at 3b:

[RECOVERED b1c2r-run-report.md L122, excerpt] (c3b2-dev1 against c3b-dev1; c3a2-16's answer itself is not given)

~~~~~text
- M1's controls first: 3b-12 to 3b-18, c3a2-16, and window-1 v09, w04 and w18 were all EQUAL.
~~~~~

Snippet texts and answers of c3a2-01..18, c3a3-01..13 and the D2 set ("D2 snippet answers", rules line 402): [LOST]. Of
D2 only d2-18's answer survives (section 9.3).

## 9. Step answers

### 9.1 Step c at 3a

[VERBATIM transcript L2035, excerpt] (Q-155-43 as asked, 2026-12-10T20:40:19Z)

~~~~~text
History: commit 2 failed both takings (8.9x, then 9.5x) and passed its third after the 72a measurement. B-1c1 (8.1x) and B-1c2 (9.5x) failed and then passed their reruns. c3a3, c3a4 and c3b2 passed at the first taking.
~~~~~

[VERBATIM transcript L1554, excerpt] (a B-1c2s lens quoting the drafted question)

~~~~~text
\"History: step c failed then passed at its rerun at B-1c1 (8.1x) and B-1c2 (9.5x), and passed at the first taking at c3a3, c3a4 and c3b2.\"
~~~~~

[inference] B-1c1 is read as 3a's first gated launch (8.1x, then a passing rerun); the launch's candidate, its other steps
and how it ended are [LOST]. c3a2 took no gated step (76a's not-taken option "c3a2's seven gated steps taken on the
current code").

### 9.2 c3a3

Step c passed at the first taking (9.1). Its step d stopped at Q-155-7 (section 7). Its other step answers, its
candidate and its folder are [LOST].

### 9.3 c3a4 = 3a: steps a to d, as the 3b baseline

[RECOVERED b1c2r-run-report.md L36-L40] (the baselines B-1c2r checked)

~~~~~text
- **Baselines:** `sha256sum -c` returned rc 0 for:
  - `ref/{a, b, c, d1, d2-r2, e-*}`;
  - `b1/c2/{a, b, c-3, d, e-*}`;
  - `b1/c3a4/{a, b, c, d, e-*}`;
  - `b1/dev/c3b-dev1`.
~~~~~

[RECOVERED b1c2r-run-report.md L145-L149] (3b's steps against c3a4: A3_PREV and steps a-c)

~~~~~text
Every step ran with `A3_PREV=b1/c3a4`, `A3_PREV_LABEL` taken from 3a's map, `A3_A_LABEL=a`, `A3_ALLOW` set to the absolute path of `b1/c3b/allow-prev.txt`, and `B1_LABEL` unset.

- **a:** rc 0. `check-step.txt` equals `c3a4/a`'s and `c3b/a`'s.
- **b:** rc 0. Equals `c3a4/b`'s and `c3b/b`'s.
- **c:** rc 0, and equals `c3a4/c`'s. The timing test `ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount` passed at the first taking (trx duration 18.115 s; a pass prints no times or ratio). So no 35c rerun was taken, and 80a and 81a were not needed. Step c's label in 3b's map is `c`.
~~~~~

[VERBATIM transcript L477, excerpt] (the B-1c2r gate lens; 3a's label map as far as 3b used it)

~~~~~text
A3_PREV=b1/c3a4 throughout. A3_PREV_LABEL follows 3a's map (a, b, c, d, e-eval-neg, e-annexb-neg); A3_A_LABEL=a; B1_LABEL unset.
~~~~~

[RECOVERED b1c2r-run-report.md L150-L155] (step d at c3b2 against c3a4/d (the implementer's text; corrected by C below))

~~~~~text
- **d:** rc 0, with 0 STOP lines and 141 NOTE lines. Against `c3a4/d`'s check it has exactly 9 extra lines (`b1/c3b2/d-checkstep-vs-c3a4d.diff`):
  - the note that the 2026-12-10 list supersedes w15's row of 2026-12-09;
  - four reference-side NOTEs "(79a)" for y03 ×2, w06 and w15;
  - four previous-commit NOTEs "allowed (d-w1 …)": y03/w06 `number:number`→`number:function`, w15 `false:false`→`true:fn`.

  Window 1 differs from `c3a4/d` on exactly those four rows (`b1/c3b2/d-w1-vs-c3a4d.diff`). The K14 family and 3a's 59 toward files are unmoved. The bundle probes, engine vectors and `probes-b1` answers are cmp-equal to `c3a4/d`'s. b1 probes: 12 MATCH; o01-o04 are toward, outside the list check.
~~~~~

[RECOVERED b1c2r-run-report.md L410-L415] (the fixer's correction C: c3a4/d had 265 NOTE lines, its lines 134-265 the 132 previous-commit NOTEs against commit 2)

~~~~~text
**C. Section 4, step d.** Against `c3a4/d/check-step.txt`, with folder names normalised, the diff is:
- 4 added lines: the w15 supersede NOTE, y03 in two sets, and w06 '(79a)'.
- 1 changed line: w15's reference NOTE goes from '(78b)' to '(79a)'.
- 132 lines replaced by 4: c3a4/d's lines 134-265, 3a's 132 previous-commit NOTEs against commit 2 (not 133), give way to 4 NOTEs against 3a from the allow file.

The NOTE count goes from 265 to 141, as the design predicts.
~~~~~

[VERBATIM transcript L429, excerpt] (the B-1c2r design lens, report line 253)

~~~~~text
lines 134-265 of c3a4/d (132 'against the previous commit, allowed' NOTEs, 3a's moves against commit 2) replaced by 4 new NOTEs against 3a. The NOTE count goes from 265 to 141.
~~~~~

[VERBATIM transcript L743, excerpt] (the B-1c2r verifier, report line 557)

~~~~~text
141 NOTE lines (3a had 265)
~~~~~

[VERBATIM transcript L824] (rules line 447 as `grep -n` printed it; grep's `447:` prefix removed; 79a: gives 3a's answers for its four rows and d2-18)

~~~~~text
- **79a (3b's predicted moves against 3a, each to the edition's answer: w06-with-eval-before-after (s06/wprobes) number:number to number:function; y03-eval-read-with-around-gated (s04/fix/probes and s05/probes) number:number to number:function; w15-eval-call-with (s06/wprobes) false:false to true:fn, superseding its 2026-12-09 row under 78b; d2-18 object to number; every other window-1, corpus, test and vector answer predicted unchanged; latent moves carried to B-2):** "Admit them by row now (Recommended)": A dated text and companion list, written before 3b runs, admit the four rows at their edition answers; w15's new row supersedes its 2026-12-09 row. The session writes 3b's allow file with the same four rows against 3a, and 3b runs once. Any other 3b answer, or one of these rows at another answer, still stops at Q-155-7, and route 2 then applies. Not taken: "Admit after the run" (3b runs, stops at Q-155-7 at step d, then a dated file, a new script version and a retake of 3b); "Keep F5 out of 3b" (F5 to a later commit, reopening 78b).
~~~~~

[VERBATIM transcript L433, excerpt] (the B-1c2r design lens notes)

~~~~~text
window 1 differs from c3a4/d on exactly four rows: y03 x2 and w06 (number:number to number:function), and w15 (false:false to true:fn). engine-vectors, probes-b1 and the bundle probes are cmp-equal to c3a4/d's. That leaves the K14 family (window-1 rows) and K5 (vectors and bundle) unmoved.
~~~~~

[RECOVERED b1c2r-run-report.md L382, excerpt] (fixer redraft A)

~~~~~text
Also o01-o04, toward the edition but outside the list check, as at 3a.
~~~~~

Collected for c3a4/d [the answers are the sources'; the reading of what each NOTE meant is inference where marked]:

| Item at c3a4/d | Answer | Source |
|---|---|---|
| NOTE lines | 265 | RR L415, L743 |
| previous-commit NOTEs ("against the previous commit, allowed", 3a's moves against commit 2) | 132, at lines 134-265 (not 133) | RR L413, L429 |
| STOP lines | [LOST] at c3a4/d; [inference] 0 (3a was committed) | - |
| w15 reference-side NOTE | `(78b)` | RR L412 |
| w06 (`s06/wprobes`) | `number:number` | rules line 447; L433 |
| y03 (`s04/fix/probes`, `s05/probes`) | `number:number` | rules line 447; L433 |
| w15 (`s06/wprobes`) | `false:false` | rules line 447; L433 |
| d2-18 | `object` | rules line 447; L433 ("d2-18 moved from object to number", at c3b2) |
| window-1 toward files | 59 ("3a's 59 toward files") | RR L155 |
| K14 family (window 1) | "3a's answers" (values [LOST]) | RR L118 |
| o01-o04 (b1 probes) | toward, outside the list check (carry-forward 25) | RR L382 |
| b1 probes | [inference] 12 MATCH: c3b2/d's `probes-b1` answers, 12 MATCH, are cmp-equal to c3a4/d's | RR L155 |
| engine vectors, bundle probes | cmp-equal to c3b2/d's; values [LOST] | RR L155, L433 |

Under 89a, every window-1 row above (w06, y03, w15, the K14 family, the 59 toward files) is not taken at the redo's step d.

### 9.4 c3a4 = 3a: the e steps

[RECOVERED b1c2r-run-report.md L389-L392] (fixer redraft A: the populations, e-class 'at 3a')

~~~~~text
> The design predicted no move at any e step, on the premise that they are parse-side negative tests (design-3b.md 8.3; design-3b-rev.md 17.1(c)). That premise is wrong:
> - e-annexb-neg runs the whole annexB tree: 2102 results, 18 of them negative.
> - e-eval-neg runs the whole language/eval-code tree: 694 results, 6 negative.
> - e-class-neg runs the class-elements trees: 5924 results at 3a, 706 negative.
~~~~~

[RECOVERED b1c2r-run-report.md L405-L408] (fixer correction B: e-eval equal to 3a; e-class at 3a)

~~~~~text
**B. Prediction premise (for the session's design revision).**
- 17.1(c) also calls `language/eval-code/direct` "outside the gated populations". It is inside e-eval-neg, which covers 347 files: 286 direct and 61 indirect.
- **e-eval-neg** did run under the retake, with M1's patch in place. It was clean: 694 rows, 660 passed and 34 skipped, equal to 3a.
- **e-class-neg** has never run at 3b. Its population at 3a is 2962 files, 205 of them named for eval, and 33 rows failed at 3a. So 17.1(c)'s "cannot reach" is unsupported for e-class [inference].
~~~~~

[VERBATIM transcript L1698, excerpt] (the B-1c2s verifier)

~~~~~text
Populations are taken from b1/c3a4 test262.json: e-eval 347 files/694 rows, e-annexb 1051/2102, e-class 2962/5924.
~~~~~

[VERBATIM transcript L1698, excerpt] (the B-1c2s verifier)

~~~~~text
Negative counts: 6/18/706.\n\nRule check: reach files take 3a's status; other files keep c3b2's (3a's for e-class). This gives 660/34, 1999/99/4 and 5144/747/33. These equal 3a and the reference (ref == c2 == c3a4 at all three steps)
~~~~~

[VERBATIM transcript L1520, excerpt] (a B-1c2s lens)

~~~~~text
the predicted column of work/scan/predicted-e-steps-c3b3.tsv equals c3a4's status on all 8720 rows (2102/694/5924; I checked it against each test262.json, 0 mismatches).
~~~~~

[VERBATIM transcript L1300, excerpt] (the B-1c2s judge, report line 78)

~~~~~text
- Over those 112 files (224 rows): c3b2 has 16 failed, 168 passed and 40 skipped; 3a and the reference have 184 passed and 40 skipped.
~~~~~

[VERBATIM transcript L1520, excerpt] (a B-1c2s lens)

~~~~~text
Exact reach: 8 direct eval-code failing files + 8 indirect twins + 48 global-code files = 64 files, 128 rows, all passed at 3a and the reference.
~~~~~

[RECOVERED b1c2r-run-report.md L157-L160] (the 16 e-annexb rows: passed at the reference, commit 2 and 3a)

~~~~~text
- **e-annexb-neg: STOP**, rc 10, 32 STOP lines. 16 rows go passed → failed against the reference and the same 16 against 3a. The rows are 8 files × 2 variants (original, terser): `test/annexB/language/eval-code/direct/global-{block-decl, if-decl-else-decl-a, if-decl-else-decl-b, if-decl-else-stmt, if-decl-no-else, if-stmt-else-decl, switch-case, switch-dflt}-eval-global-existing-block-fn-update.js`.
  - Each fails with: `Uncaught Test262Error: Expected SameValue(«"first declaration"», «"second declaration"») to be true`.
  - The same 16 rows pass at the reference, at commit 2 and at 3a (all read). Of the 320 direct eval-global rows at c3b2, 304 pass. The indirect-eval twins pass.
  - The test shape is: a Script's top-level block declares `function f`; a direct eval of `'{ function f() { return "second declaration"; } }'` follows; then `f()` at the Script's top level must return the second declaration.
~~~~~

[VERBATIM transcript L1586, excerpt] (the B-1c2s brief lens)

~~~~~text
Predicted e-step counts match c3a4's and ref's test262.json: 694 (660/34), 2102 (1999/99/4) and 5924 (5144/747/33). c3b2's e-annexb is 1983/99/20.
~~~~~

| e step at c3a4 | Rows (files) | passed / skipped / failed | negative | Equal to |
|---|---|---|---|---|
| e-eval-neg | 694 (347) | 660 / 34 / 0 | 6 | the reference and commit 2 |
| e-annexb-neg | 2102 (1051) | 1999 / 99 / 4 | 18 | the reference and commit 2 |
| e-class-neg | 5924 (2962; 205 named for eval) | 5144 / 747 / 33 | 706 | the reference and commit 2 |

[inference] the order passed/skipped/failed follows c3b2's e-annexb "1983/99/20" (L1586), 16 more failed than 3a's
"1999/99/4", and RR L408's "33 rows failed at 3a". Reading (viii) (records line, reconstruction section 9) refuted the
premise that the e steps are parse-side negative tests, with these populations.

### 9.5 What 3a's steps a, b and c gave

[VERBATIM transcript L737, excerpt] (the B-1c2r verifier, report line 551; c3a4's check-step texts themselves are [LOST])

~~~~~text
a, b, c and e-eval-neg each have rc 0 and are equal to c3a4's; a and b are also equal to c3b's.
~~~~~


## 10. 3a's code as later stages read it (paper reads of R2 = 3a's code; inference in their sources where marked)

R2 changed only docs over 3a (section 1), so the B-1c2s reads "at R2" are reads of 3a's compiler.

[VERBATIM transcript L1504, excerpt] (a B-1c2s lens, cause soundness)

~~~~~text
- **R2/3a lowering:** TryGetStaticIdentifierVariable was a GetVariable walk. It finds the program-scope alias that VisitProgram built with `Property` (GlobalValue), whose getter reads the property and writes it back into the cell.
~~~~~

[VERBATIM transcript L1504, excerpt]

~~~~~text
3a's read goes through JSContext's overridden indexer, which checks the same frame binding first.
~~~~~

[VERBATIM transcript L1504, excerpt]

~~~~~text
  - (a) and (b) reproduce 3a's GetVariable result for alias names. R2's TryResolveEvalShadow forwarded to any walked binding, with `outerIsGlobal` computed the same way.
~~~~~

[VERBATIM transcript L1545, excerpt] (a B-1c2s lens, collateral)

~~~~~text
- The fix's Global case calls the same `scope.Top.GetVariable(name, true)` that 3a's TryGetStaticIdentifierVariable called. The same holds for writes, updates, delete, typeof and the eval callee, since all go through TryGetStaticIdentifierVariable or TryResolveEvalShadow.
~~~~~

[VERBATIM transcript L1545, excerpt]

~~~~~text
- Under `with`, both 3a and c3b3 use the run-time lookup.
~~~~~

[VERBATIM transcript L1683, excerpt] (the B-1c2s verifier)

~~~~~text
- 3a's (R2's) compiler walk finds VisitProgram's alias binding, whose Expression is JSVariableBuilder.Property, i.e. JSVariable.GlobalValue. Its getter calls ctx[key], and JSContext's indexer getter reads TryResolveDirectEvalBinding and then base[name].
~~~~~

[VERBATIM transcript L1329-L1330] (Read output; the Read tool's line-number prefixes removed; the B-1c2s judge, report lines 107-108)

~~~~~text
- **(a) `TryGetStorageByKind`, Global case.** The walk stays as it is now. If the walk finds nothing it returns false, so the run-time lookup is used, which is 3a's behaviour; do not throw.
- **(b) `TryResolveEvalShadow`'s outer-binding guard.** This is required together with (a). It restores 3a's forwarding to the alias, with `outerIsGlobal` true.
~~~~~

[VERBATIM transcript L1334] (Read output; the Read tool's line-number prefixes removed; the B-1c2s judge, report line 112)

~~~~~text
- Do not gate on `IsStrictMode`. A strict function inside a sloppy Script must keep 3a's storage read.
~~~~~

[VERBATIM transcript L1605, excerpt] (the B-1c2s fixer, CS4)

~~~~~text
On the reviewer's probe, node gives `6:function:true:function:function`; by inference c3b3 and 3a give `5:number:false:number:number`. This is recorded as a latent shape kept at 3a's lowering
~~~~~

[VERBATIM transcript L1500, excerpt] (the CS4 lens's probe, report line 268)

~~~~~text
Probe `{ function f(){return 1} } function g(){ eval('var f = 5'); f++; return f; } function h(){ eval('var f = 7'); var r = delete f; return r + ':' + typeof f; } print(g()+':'+typeof f+':'+h()+':'+typeof f)`: node v22 gives 6:function:true:function:function. c3b2 [inference] gives the same. c3b3 and 3a [inference] give 5:number:false:number:number.
~~~~~

[checked 2026-12-11] The probe text above, cut into `rb2b/work/facts3a/cs4-probe.js` (sha256 `70e1f84cd2fef13d0d0fe71ab4e90c731bf089aa81bcf1c6654440cde025df84`) and run by node v22.23.5 with
`print` bound to collect its argument (`rb2b/work/facts3a/oracle-print.js`), printed `6:function:true:function:function`, as the lens
says; 3a's `5:number:false:number:number` is the lens's [inference], never observed.

[VERBATIM transcript L1368-L1377] (Read output; the Read tool's line-number prefixes removed; the B-1c2s judge's snippet table, report lines 146-155; the 'commit 2 / 3a' column is [inference] in its source)

~~~~~text
| Snippet | What it pins | node | c3b2 | commit 2 / 3a |
|---|---|---|---|---|
| c3b3-01-alias-direct-block | the failing shape | function:2:2 | function:1:2 | function:2:2 |
| c3b3-02-alias-indirect-block | indirect control | function:2:2 | function:2:2 | function:2:2 |
| c3b3-03-alias-no-eval-control | no-eval control | function:2:2 | function:2:2 | function:2:2 |
| c3b3-04-alias-direct-if-switch | if and switch shapes | 2:2 | 1:1 | 2:2 |
| c3b3-05-alias-read-in-function | sloppy, strict and arrow readers | 2:2:function2 | 1:1:function1 | 2:2:function2 |
| c3b3-06-alias-under-function-eval | pins (b) | 3:1:4:1 | 3:1:4:1 (low confidence) | 3:1:4:1 |
| c3b3-07-alias-write-after-direct-eval | write path control | 5:5 | 5:5 | 5:5 |
| c3b3-08-var-update-control | Static control | function:2:2 | function:2:2 | function:2:2 |
~~~~~

The snippet texts (`s155/b1c2s/snippets-c3b3/`, sums in the transcript L1642-L1649) are [LOST].

## 11. Carry-forwards that touch 3a

[RECOVERED b1c2r-run-report.md L442-L444] (correction E: 3 discharged at B-1c1b)

~~~~~text
**E. Carry-forwards, one by one.**
- **Discharged:**
  - 3 (at B-1c1b; 12 MATCH again at c3b2-dev1 and c3b2/d).
~~~~~

[RECOVERED b1c2r-run-report.md L448, excerpt]

~~~~~text
  - **43, discharged at this stop:** 80a governed 3b's retake only, 75a is not extended, and 37 stands.
~~~~~

[RECOVERED b1c2r-run-report.md L449, excerpt] (25 = o01-o04 toward outside the list check, by the review at L513)

~~~~~text
- **Kept, and applied this launch:** 4, 15, 16, 17, 20, 21, 22, 23, 25, 42.
~~~~~

[RECOVERED b1c2r-run-report.md L452, excerpt]

~~~~~text
  - 30 (named in F); 31 (O-4, O-6, O-7, for n+2b).
~~~~~

[RECOVERED b1c2r-run-report.md L458, excerpt] (41: A3_PREV for 3c)

~~~~~text
  - 41 (not reached: no 3b commit and no label map).
~~~~~

[RECOVERED b1c2r-run-report.md L469-L474] (correction F: B-1c1b's departures (carry-forward 30), carried and not repaired)

~~~~~text
- **B-1c1b's (carry-forward 30), carried and not repaired:**
  - 1: a manifest read before its HASHCHECK line.
  - 2: two second uses about 1 s before their HASHCHECK lines.
  - 3: log slips corrected by later lines.
  - 4: two helpers py_compile-checked before they were hashed.
  - Its gate-review notes: a DEPARTURE line for every run before hashing; note corrections held until the launcher ends; waits counted from HELD to PASS.
~~~~~

[VERBATIM transcript L1920, excerpt] (the B-1c2s draft's new 46, never accepted)

~~~~~text
46 (`A3_PREV` for 3c is `b1/c3b3`;
~~~~~

Also carried by the answers themselves: 77a "Write the engine fixes down for 3b or later engine work" and rules line 428
(the away residuals and X4 "for 3b or later engine work"); 79a "latent moves carried to B-2". Their written-down texts
are [LOST]. Every carry-forward's own wording, where the list gives none, is [LOST] (reconstruction section 14).

## 12. The answers after the loss that bear on the redo's 3a

[RECORDS-AFTER-LOSS common-rules-1118-reconstructed.md L924-L927] (87a-90a)

~~~~~text
87a (Q-155-44). "Re-plan as drafted (Recommended)": scripts v13 written, reviewed and self-tested first; the designs of commits 1 to 1c, 2, 3a and 3b re-derived on paper and reviewed, with step predictions from the real test populations, before any gated run; then the gated stages in order, each fresh (reference runs at A-2's base 783e5759, commits 1 to 1c, commit 2 with merge and R1, 3a, R2, 3b), with a backup push after every local commit and every stage close. Not taken: "Retake from the summaries"; "Pause SJL-15.5".
88a (Q-155-45). "Words carry, lost re-asked (Recommended)": 74a, 76a, 77a and 83a carry as their surviving words read; a lost text (78a/78b, and 80a outside step c) is not applied from a summary: where it would govern, the merged 35c ("rerun once, then ask") applies and the case comes to the owner. 79a's re-filing applies only if window 1 is taken at step d (moot under 89a). Not taken: "All carry as reconstructed"; "None carries; re-ask each".
89a (Q-155-46). "Record lost, drop from d (Recommended)": a dated text written before the redo's reference run records window 1's probe sets as lost and not taken at B-1's step d; rows admitted in them (48b's eight items, 79a's four) are recorded as not read; step d keeps the engine vectors, the bundle's probes and new B-1 probes and snippets written and hashed before any run. Not taken: "Hold for a copy"; "Re-write the sets on paper".
90a (Q-155-47). "As 81a, for the redo (Recommended)": a fail-then-pass taking of step c is read as host timing (both takings reported with times and ratio, the stage continues, the commit is made if clean, its label map taking the passing rerun), for the redo's commits 1 to 1c, 2, 3a and 3b only; both takings failing still stops to the owner; 3c and later keep the 35c/73a stop. Not taken: "Measure first, then as 81a"; "Keep the stop".
~~~~~

[RECORDS-AFTER-LOSS common-rules-1118-reconstructed.md L936-L937] (94a, 95a)

~~~~~text
94a (Q-155-51). "At step d as well (Recommended)": snippets hashed before RB-4 run in the development checks and at each step d, the reference's included; each output compared like any row; a snippet a commit is designed to move stops that step and comes to the owner as Q-155-7 (the list names no snippet). Not taken: "Development checks only".
95a (Q-155-52). "New probes, merged words only (Recommended)": the session writes K14-shaped and dynamic-function probes from the merged words alone (no window-1 name or text), with node v22's answers, hashed with the other B-1 probes before RB-4; each expected not to move; v13 keeps its at-least-one dynamic-function probe rule. Not taken: "No such probes at step d"; "Write them; you read first".
~~~~~

[RECORDS-AFTER-LOSS common-rules-1118-reconstructed.md L939-L941] (97a, 98a, 99a)

~~~~~text
97a (Q-155-54). "Base 783e5759, merge after 2 (Recommended)": the redo's branch starts at 783e5759; main (docs only) is merged after commit 2, R1 on top; v13 first gains, reviewed and self-tested, a merge procedure and allows the 2026-12-08 frozen file to be absent before the merge. Not taken: "18345e2b, no merge".
98a (Q-155-55). "Admitted and predicted (Recommended)": a move against the previous commit is allowed only when its new answer is admitted against the reference and the commit's reviewed design predicted it, in an allow file written before the commit's first gated step; anything else stops (Q-155-7). Not taken: "Reference only"; "Admitted against reference".
99a (Q-155-56). "Against the manifest (Recommended)": each B-1 probe is read against its hashed expected answer as MATCH or DIFF; a DIFF stops the step; a move that matches the manifest is recorded, not judged by the list (carry-forward 25). Not taken: "Every move a stop"; "Admitted when predicted".
~~~~~

[inference, deciding nothing] For the redo's 3a: 74a, 76a and 77a bind by their words (88a); 75a and 78a/78b are
[LOST] and not applied (88a), so a step-d stop at 3a comes to the owner as Q-155-7 and step c follows 90a; window 1 (y04,
w06, y03, w15, the K14 family, the 59 toward files) is not taken at step d (89a); 3a's D1/D2 snippets run at each step d
and a snippet the design moves stops that step (94a); a move against commit 2 needs an allow row admitted against the
reference and predicted by the reviewed design before the first gated step (98a) (the lost 3a carried 132 such
NOTEs against commit 2 at step d); the K14-shaped B-1 probes carry node v22's answers and are expected not to move
(95a, 99a; see section 15).

[DRAFT b1-replan-draft.md L43, excerpt] (the rebuild's re-plan draft; decides nothing)

~~~~~text
| 3a (c3a2 → c3a3 → c3a4) | efc1ecee | RB-6 | 74a (route), 76a (revise and retake), 77a (patch 03, residuals), 78's line 428, y04's text; the readings at rules lines 399, 402, 410 |
~~~~~

[DRAFT b1-replan-draft.md L62, excerpt] (the rebuild's re-plan draft; decides nothing)

~~~~~text
| 3a | 74a's route in words; 76a/77a in words; patch 03's effect in words; residual names (R-3 (d)/(e), X3-K, X3-N, F5, X4; F9-R retired); design-3a-74a.md and fix-plan A1, A2', A3 by name only |
~~~~~

## 13. The base the redo's 3a builds on (rb2a drafts; not facts of the lost 3a)

[DRAFT rb2a/design-2.md L169-L170] (a draft of this redo, not a record; decides nothing; commit 2's per-function facts map)

~~~~~text
The callers change only in the argument (`rootFunction` for `rootFunction.Params`, and so on). **A collision throws**
(review item 2-4's proposal; 74a's rule for 3a's map) [S]; *not taken:* keeping the first.
~~~~~

[DRAFT rb2a/design-1-1c.md L302, excerpt] (a draft of this redo, not a record; decides nothing; commit 1's direct-eval map)

~~~~~text
**A second entry at one offset throws** (as 74a requires of 3a's offset map;
~~~~~

[DRAFT rb2a/design-2.md L150, excerpt] (a draft of this redo, not a record; decides nothing; K14's sites in the base's lowering)

~~~~~text
(`HasSimpleParameterList`, K14's arrow `arguments`/`eval` block function and Annex B copy-out guard), `:792`
~~~~~

[DRAFT rb2a/dated-2026-12-11-window1-lost.md L188, excerpt] (a draft of this redo, not a record; decides nothing; the 89a dated-text draft; y04)

~~~~~text
text is not taken at step d, as a window-1 probe or as a new B-1 probe. This reading is of step d only: it decides
~~~~~

[DRAFT rb2a/dated-2026-12-11-window1-lost.md L189, excerpt] (a draft of this redo, not a record; decides nothing)

~~~~~text
nothing about the development checks' snippets (the redo's D1/D2 checks), which belong to the 3a design. The new
~~~~~

### 13.1 Code anchors the 3a records name, at the base 783e5759 [checked 2026-12-11]

| Path | Line | Text at that line | Named by |
|---|---|---|---|
| `Broiler.ECMAScript/Broiler.ECMAScript.Frontend/SemanticModel.cs` | L502 | `public Resolution Resolve(Identifier reference)` | 74a's `SemanticModel.Resolve(Identifier)` |
| `Broiler.ECMAScript/Broiler.ECMAScript.Frontend/SemanticModel.cs` | L1158 | `SloppyDirectEval = 1,` | 74a's Dynamic/SloppyDirectEval |
| `Broiler.ECMAScript/Broiler.ECMAScript.Frontend/SemanticModel.cs` | L1167 | `BlockFunction = 2,` | 74a's Dynamic/BlockFunction |
| `Broiler.ECMAScript/Broiler.ECMAScript.Frontend/DeclarationsWalk.cs` | L910 | `private Scope? AnnexBVarScope(Scope scope, Declaration function)` | 59b's internal walk |
| `Broiler.JS/Broiler.JavaScript.Compiler/Expressions/FastCompiler.VisitIdentifier.cs` | L22 | `private bool TryResolveEvalShadow(in StringSpan name, out FastFunctionScope.VariableScope shadow)` | the eval-shadow lowering (present at the base) |
| `Broiler.JS/Broiler.JavaScript.Engine/JSContext.cs` | L699 | `internal bool TryResolveDirectEvalBinding(in KeyString name, out JSVariable variable, bool includeUninitializedShadows = false)` | the engine frame walk suspected at c3a2 (L1024) |
| `Broiler.JS/Broiler.JavaScript.Engine/JSContext.cs` | L189 | `private sealed class DirectEvalScope : IDisposable` | the y04 trace's engine angle (L1038) |
| `Broiler.JS/Broiler.JavaScript.Compiler/FastCompiler.cs` | L868 | `private FastFunctionScope.VariableScope GetAnnexBOuterBinding(in StringSpan name, FastFunctionScope.VariableScope currentBinding)` | the Annex B copy-out (B-1c2s) |

`Broiler.JS/Broiler.JavaScript.Engine/CallFrames.cs` exists at the base (the frame-pop path 77a's patch 03 concerns is in
the compiler's lowering of a script-host tail call; which code that was is [LOST]).
`Syntax/FastCompiler.ModelFacts.cs` does not exist at the base; [inference] commit 1 or 2 of the lost branch made it.

## 14. What of 3a is LOST

- **Code and objects:** 3a's tree, diff and commit message (efc1ecee); the candidates of B-1c1, c3a3 and c3a4; dev
  object `0f22f5c0`'s contents; `s155/b1/c3a/src` and its sums (`c1da3e4e`); patches 01, 02 and 03 (`2faa974b`).
- **Designs:** design-3a-74a.md (`915e2baa`), fix-plan.md (`464e071a`; section 9 A1, A2', A3), fix-plan-03.md (A4),
  r5-rev2-table.md, y04-cause.md, the brief `brief-b1c1-2.md` (`bc4ba016...`) and the c3a3 and c3a4 briefs.
- **Records:** Q-155-28 as asked; the questions answered by 75a, 76a, 77a and 78 as asked; 75a, 78a, 78b; the
  2026-12-09 dated row (w15); the headers of the blocks holding rules lines 399, 402, 410; 59b's cut-over record if made.
- **Outputs:** every 3a step folder (`b1/c3a4/*` and the c3a3 folder), the dev checks `b1/dev/c3a2-dev1..3`, the diag
  sources and outputs, the reports of B-1c1, B-1c1-2, B-1c1-3 (`bec44d5a`) and B-1c1b, 3a's label map file.
- **Snippets:** c3a2-01..18 (with c3a2-16..18 for R-3 (e), X3-K, X3-N), c3a3-01..13 (c3a3-07, -10..13 named), the D2
  set except d2-18's answer, and every residual's snippet answers ("the three-answer residual table").

## 15. Points for the session, and one owner point drafted (nothing asked)

1. **Session [S], for the 3a design:** the y04 edition answer in the records (`function:function`) is not node v22's
   (`undefined:function`, section 5.3). The design should give each K14-shaped expected answer from the cited clause and
   the model's documented reading, record node's answer beside it as a known V8 deviation where they differ, and not
   take y04's text as a D1/D2 snippet without saying so (89a's draft leaves D1/D2 to the 3a design). *Not taken:*
   node's answer as the expected edition answer for these shapes.
2. **Session [S]:** the lost run's 3a moved 132 answers against commit 2 ("allowed") and had 59 window-1 "toward"
   files (RR L155; toward against what is not said); under 98a every such move in the redo needs an allow row admitted against the reference and predicted by the
   reviewed design, written before 3a's first gated step. Which admissions exist for them in the merged records is not
   established here [inference: 78a/78b and the 2026-12-09 list, which admitted some of them, are lost].
3. **Owner point, drafted:**

   `Q-155-58` (renumbered at fix round 2; superseded by `design-3a.md` section 10). "SJL-15.5 (Q-155-58, commit 3a): the surviving words of 74a, 76a and 77a
   design 3a to move the block-function `arguments` family (K14) toward the edition: y04 was undefined:function at commit 2
   and its design and edition answer is function:function; the lost 3a also carried 132 allowed moves against commit 2 at
   step d. In the redo, 94a stops step d on any snippet 3a is designed to move (Q-155-7), 98a allows a move against commit
   2 only when admitted against the reference and predicted, in an allow file written before 3a's first gated step, and
   95a's K14-shaped B-1 probes hold node v22's answers, expected not to move; node v22 gives y04 undefined:function, commit
   2's answer, so such a probe would DIFF at 3a (99a). The admissions 3a ran under (78a/78b, the 2026-12-09 list) are lost.
   How should 3a's designed toward moves be read in the redo?"
   Options: (1) **"Admit by row before 3a (Recommended)"**: once 3a's reviewed design names its predicted moves (rows,
   snippets and probes, each at its edition answer with the clause, node's answer beside it where V8 deviates), a dated
   text and allow file written before 3a's first gated step admit exactly those, as 79a did for 3b; they read as NOTEs;
   any other move, or one of them at another answer, stops at Q-155-7. (2) "Ask at the stop": 3a runs; its designed
   moves stop step d and come to you as Q-155-7 with the real answers (the session reading R-4 at rules line 399);
   then a dated text and a retake. (3) "Keep designed moves off step d": step d's snippets and B-1 probes pin only
   shapes 3a leaves unmoved; its designed moves are checked in the development checks only.
   *Seen before writing:* 74a, 76a, 77a, 79a, 94a, 95a, 98a, 99a; transcript L1024 (y04's text and answers); the
   recovered B-1c2r report's correction C (the 132 NOTEs); node v22's answer for y04 (`undefined:function`); the base's
   `DynamicReason.BlockFunction` text. *Blocks:* 3a's gated stage (RB-6), not its paper design. It is asked only
   after the 3a design's predictions are reviewed, since option 1 names them [inference: whether RB-1b's B-1 probe set
   holds a shape 3a moves is not known here].

