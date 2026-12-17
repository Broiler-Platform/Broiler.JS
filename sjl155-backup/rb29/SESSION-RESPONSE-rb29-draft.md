# SESSION-RESPONSE (DRAFT), stage RB-29 of the SJL-15.5 B-1 redo: commit 3g (rows RS1's TryResolveBinding half and FC1)

**Written 2026-12-17 by the designer (the RB-29 log `b1/notes/RB-29-actions.log` from 2026-12-17T14:53:27Z, its first
line) and revised by the RB-29 fixer after four read-only lenses (design-3g section 14); paper only, after SJL-15.5's 3a
to 3f runs were seen; reviewed, not accepted.** It proposes the session decisions RB-29's design package needs, each with
its recommendation first and the alternative not taken, points to the owner questions the design drafts (Q-155-124 to
Q-155-128), and reports what bears on later stages. It records nothing and asks nothing. Nothing was built; no dotnet,
`run.sh`, gated script, launch, commit or branch move; no repository working file was changed (read-only `git show`,
`git grep`, `git diff --stat`, `git log`, `git ls-tree`, `git rev-parse`, `git status` at o3f `f95342dc`, Broiler.JS
`18345e2b`, with `GIT_OPTIONAL_LOCKS=0`). **What ran** (corrected at review): node v22.23.5 twice in the design stage
(the tests-and-moves reader's `fixtures-node.js` under `rb29/work/read-tests-and-moves`, no version printed, so the
version is an inference from the PATH node; the designer's `forms-3g.js` under `rb29/work/design`); `python3 -I -B`
three times (the reader's `scan_e.py` under `rb29/work/read-tests-and-moves`; the designer's literal line-reference edit
of `design-3g.md` without the `rb29/work` cwd, a DEPARTURE; the designer's `qlen.py` under `rb29/work/design`); the
predictions lens re-ran node and its `pop_scan.py` under `rb29/work/review-predictions`, the records lens its
`scan_tx.py`/`scan_tx2.py` under `rb29/work/review-records`, and the fixer `qlen.py` under `rb29/work/design`. Nothing
was written into `s155/b1/inputs`, `s155/b1probes` or `s155/v13`. config-v13.sh was neither read nor hashed by hand. The
pinned test262 tar was not extracted (the reader and the predictions lens streamed it). No model identifier and no
e-mail address appears in any package file. The message draft carries a placeholder where the trailers go.

## The package

All paths are under `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb29/`. Their sums are in `MANIFEST.sha256`.

| File | What it is |
|---|---|
| `design-3g.md` | 3g's design in design-3f's section form (0-14; 14 the fixer's table of the 27 review findings) |
| `allow-prev-3g.draft.tsv` | the allow draft under 98a against 3f: header only (no predicted move), not filed |
| `SESSION-RESPONSE-rb29-draft.md` | this text |
| `work/design/` | `forms-3g.js` and `forms-3g-node.tsv` (11 forms where the model and FreeNameScan differ, node's answers: the program answers 3g must not change); `qlen.py` and `qlen.txt` (the owner-question limits, re-run by the fixer) |
| `work/o3f-src/` | `git show` copies of the 15 o3f files the design cites by line |
| `work/read-tests-and-moves/` | the tests-and-moves reader's scratch (as it left it: `scan_e.py`, `e-shapes.tsv`, `fixtures-node.js`, `ref-c-instr.txt`) |
| `work/review-predictions/`, `work/review-records/` | two lenses' scan scripts (`pop_scan.py`; `scan_tx.py`, `scan_tx2.py`), as they left them |
| `work/pre-fix-rb29/` | the fixer's pre-fix copies (design `a056deff`, this text `3cb00314`, the allow draft, MANIFEST `1f5d0325`, `work/design`) |

No `snippets-3g/` (design 7.1: no snippet is needed or drafted).

## Session decisions (recommendation first; alternative not taken)

1. **Scope** (design 2, 3.0): RS1's `TryResolveBinding` half and FC1's commit-3 cell in the two instruments
   (`RecordDeferrability`, `PredictCaptures`, the Dynamic exclusion), plus R-3b-4's (a) and (c) by ruling (lxxiii)(3); one
   commit, four files inside the compiler folder. *Alternative:* R-3b-4 as its own commit (an id outside
   `B1REF_COMMIT_ORDER`, a v13 change).
2. **How RS1 field 5 is read** (design 1, 3.2): the model decides **which** free names this compile holds a binding for
   (by its resolution kinds, mirroring 3b's `TryGetStorageByKind`). The **binding** (cell, owner, `Variable`) stays the
   lowering's side-effect-free lookup by name, `TryResolveBinding`, called only where the model's kind says a binding
   is held. This follows the row's "4-9 (storage stays the lowering's)" and 3b's precedent for the `GetVariable` half.
   *Alternative:* a declaration-to-`VariableScope` map that drops `TryResolveBinding`. It would touch the lowering's
   `CreateVariable` sites, which is 4-9's storage, and would risk a Missed site at the per-iteration and catch fixtures.
   The reading is stated to the owner inside Q-155-125's text (added at review).
3. **"Resolve(BindingIdentifier)" read as the free names' Resolve(Identifier) answers** (design finding 6): 3g's sites
   hold no `BindingIdentifier`. A per-declaration answer names a different binding for a `var` in a `catch` or a
   `with`, for duplicates and for aliases, and never names `Arguments`. *Alternative:* the literal reading. It has no
   site to apply to.
4. **The copy is unconditional and never throws** (design 3.1). *Alternative:* copy only while a switch is on at
   construction. A deferred body's compile reuses the compiler later, and the switches are public static setters, so
   this needs a "no copy" path at both read sites. *Alternative:* throw on a captured name outside `FreeNames`' order,
   as other maps do. A throw would refuse every compile at step a for an instrument-only fact.
5. **Global versus Inherited from the model's answers** (design 3.1): a name is Inherited when some reference of it is
   answered Inherited. This is collected in 3b's walk, and no goal is read. *Alternative:* the eval flag, which walks
   Global names in compiles started under eval code (114a). *Alternative:* the program's `FunctionKind.EvalCode`, which
   is R-3d-4's question.
6. **R-3b-4** (design 3.5): (a) the offset dictionary, keeping the name check and the duplicate refusal; (b) a statement
   only, because the skip is already 3a's gate at `TryResolveEvalShadow`; (c) the alias `HashSet<StringSpan>` as a
   **separate field beside the unchanged `string[]`**, which VisitProgram L285-301 keeps walking in source order to make
   the Script's alias bindings (fixed at review: the draft changed the array's type, which would not build and would touch
   an undeclared file). *Alternative:* record R-3b-4 without code. This would go against (lxxiii)(3), and reach at a-d
   would be 0 instead of broad but equal. *Alternative:* declare VisitProgram.cs as a fifth file and iterate the set
   (hash order, a code-generation change).
7. **The carried items** (design 5.1):
   - Carry-forward 33 is taken.
   - Carry-forward 38 is taken as decision 6.
   - S-3b-1, R-3b-11, R-3b-2 and 17's revised texts (`design-3b-rev.md` `bcd71132`; added at review) are recorded as
     lost and not applied ((lxxiii)(9), 88a).
   - Item B: the closing statement is drafted (citing design-3c to 3f's e rows), and the gated stage's closer writes it.
   - R-3e-8's R-3a-4 (i)/(ii), R-3b-14 and CI-14's limit, and R-3e-9 with the arrow `var arguments` family: no code at
     3g; where they go after 3g is **Q-155-128** (changed at review: recording them at R4 was a reading of 142a/146a).
   - Recorded for R4, with no code: 3e-09 (on R4's non-node list beside 3d-06), R-3e-5 (3) with the traced default
     constructor, SI-4 (2) and (3) in c6's labels and the VA L248 width nit, and c6 J.1-J.5.
   - R-3e-5 (1): its compile-path callers are removed at 3g; the L210 read goes with FreeNameScan's facade at commit 10.
   - R-3d-4 with its eval-code group (3a-50, R-3e-6, R-3e-5 (2)) goes with Q-155-124 (grouped at review).

   *Alternative:* take R-3e-9's arrow fix at 3g (Q-155-128 option 2).
8. **CI-1/CI-2** (design 5.4): 3g reads no goal. Under the recorded reading no 3x commit did. **Ask Q-155-124 now**
   (re-plan 7 point 4; (lxxiii)(2)). *Alternative:* hold it to 3g's close. Re-plan 7 point 4 says "before 3g's close",
   and asking now lets 3g's candidate proceed without it.
9. **131a and the instrument counts** (design 3.6): ask Q-155-125 before the candidate. The recommended answer lists
   them with no stop. The review widened the list (`this`, class member keys and inner names, the free-name order) and
   found two changes in the unsafe direction (an arrow's `this`, a renamed `const`/`using` loop head), recorded as
   R-3g-7; the effect column is a prediction from code, not run. *Alternative:* the session reads instrument counts as
   outside 131a's "answer change" without asking. That reading of an owner answer is the owner's.
10. **A run of the instrument tests** (design 7.3, 9): ask Q-155-126 before the candidate, recommending one diag run
    (52 rows on the candidate) in a named form: a filtered `dotnet test` in the c3b modules-1 command form, its trx read
    against 3f's 52 step-c rows, counted as the one diag run and not against modules. *Alternative:* no run, so the first
    evidence comes at gated step b or c.
11. **Step c** (design 6): no leniency, and Q-155-127 is pre-drafted in Q-155-115's form. The **on-stop form** is
    recommended; a 3g owner route would need a new stepc_owner row, which is a v13 change and is drafted, never
    decided. *Alternative:* the up-front form (a v13 change before 3g's step a). The other three timed step-c tests are
    predicted Passed with large margins.
12. **The allow file** (design 10): `A3_ALLOW` unset, following 3d's precedent, the one earlier commit with no predicted
    move (3c, 3e and 3f filed theirs with 2, 7 and 3 data rows); the header-only draft stays a record. *Alternative:*
    file the header-only copy, as 3c, 3e and 3f filed theirs.
13. **No snippet, no B-1 probe, no v13 change** (design 7, 8, 10). D1 reuses `b1/c3e/expected-snippets-3e-dev.tsv`
    (`d35b286c`) unchanged, as 3f did. devcmp against `c3f-dev1` is predicted all EQUAL. *Alternative:* C# fixtures for
    3.6's lines, which would change what step c compares and add a test file outside the folder (Q-155-125 option 3).
14. **Budgets for 3g's candidate stage** (ruling (xcviii)): compile <=6, development <=3, diag 0, modules 0. A diag run
    is granted only by the owner (Q-155-126). *Alternative:* none offered. A budget beyond the ruling's is the owner's.
15. **Left unchanged inside the folder** (design 3.0, R-3g-5): `FreeNameScan.cs`, `DeferredBody.cs` L40-43's comment
    (commit 10) and `FastCompiler.VisitProgram.cs` (the ordered alias loop). The test comment at
    `DeferralPopulationTests.cs` L391 is outside the folder and still true. *Alternative:* reword DeferredBody's comment
    now (a fifth file, comment only).
16. **Departures** (stage log and actions-v13.log): the designer's own three (a `2>&1` inside `$(...)`, a glob listing of
    `v13/scripts`, one python call without the `rb29/work` cwd) were written at the time in the stage log only; the
    three readers' self-reported slips and the tests-and-moves reader's writes were recorded late by the designer at
    2026-12-17T15:02:21Z in the stage log. The records lens found further transcript slips (the designer's bare `echo`
    filler and a node `--version` outside `rb29/work`; a reader's `git rev-parse` without `GIT_OPTIONAL_LOCKS=0`; a
    reader's unchecked grep path; a reader's node run without a version print; the lenses' separators and status
    prints). The fixer recorded all of them, and each lens's own slips, late by lib dep before the stage's first cont
    batch (actions-v13.log L41988-L42009, one DEPARTURE per agent), with the RB-28 gated verifier's slips (L41985; the
    part A verifier's were already at L41440). *Alternative:* a retake of the readers or lenses. This is not needed:
    their reads were read-only, their few writes are kept as cited records, and every finding used was re-verified.
17. **The next v13 change** (re-plan 5.3): `B1REF_COMMIT_ORDER` for commits 4.., and the one-hop allowance over R4 (both
    owner-reserved in form). Both are after 3g and **not decided here**. M-1's lib refusal rides on them. Its design
    should also note three mechanical points (design 5.3): the 140a list's `*` rows extend to commits 4.. on their own;
    commit 4's A3_PREV `b1/c3g-g` and its label map (by Q-155-127's outcome); `STEPC_OWNER_IDS` under Q-155-127 option 1.
18. **142a's and 146a's items after 3g** (added at review; design 5.1, 12): **ask Q-155-128 now**, with Q-155-124,
    recommending "Named later home" (R4 records them open, each with a named later code home). *Alternative:* the session records them for R4 itself (the draft's reading),
    which re-reads 142a/146a and is the owner's.

## Owner questions drafted (design 12)

| Id | Header | Ask when | Recommended |
|---|---|---|---|
| Q-155-124 | Goal fix | now | "After 3x, recorded (Recommended)" |
| Q-155-125 | 3g counts | before candidate | "List them, no stop (Recommended)" |
| Q-155-126 | 3g diag | before candidate | "Grant one test run (Recommended)" |
| Q-155-127 | 3g step c | on stop (contingent) | "Host timing, continue (Recommended)" |
| Q-155-128 | 3e leftovers | now (with Q-155-124) | "Named later home (Recommended)" |

NEXT_Q after these: **Q-155-129** (Q-155-106 stays reserved).

## What bears on later stages

- R4 names R-3g-1..R-3g-7 and the 5.1 rows recorded for it, as well as Q-155-124's, Q-155-125's and Q-155-128's answers.
- Commits 4-9 inherit RS1's storage half and R-3g-2 (and, under Q-155-128 option 1, R-3e-9's family).
- Commit 10 inherits FC1's facade and K6, R-3e-5 (1), R-3g-1, R-3g-5, R-3g-7 and, under Q-155-124's recommended answer,
  R-3d-4's eval-code group (and, under Q-155-128 option 1, the eval-chain items).
- After 3g, the re-plan's 5.3 v13 change is needed before any commit 4 step (with design 5.3's three mechanical points).
- The verifier should test design 13's risks, the fixes of section 14, and in particular risk 1 (the kind rule mirrors
  3b), risk 7 (the alias set beside the ordered array) and risk 8 (the 29 instrument rows, with SyntheticBindingsAreExcluded
  now traced as differing in an unasserted count).
