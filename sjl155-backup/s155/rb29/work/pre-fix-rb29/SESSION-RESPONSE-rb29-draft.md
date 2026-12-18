# SESSION-RESPONSE (DRAFT), stage RB-29 of the SJL-15.5 B-1 redo: commit 3g (rows RS1's TryResolveBinding half and FC1)

**Written 2026-12-17 by the designer (the RB-29 log `b1/notes/RB-29-actions.log` from 2026-12-17T14:53:27Z, its first
line); paper only, after SJL-15.5's 3a to 3f runs were seen; not reviewed, not accepted.** It proposes the session
decisions RB-29's design package needs, each with its recommendation first and the alternative not taken, points to the
owner questions the design drafts (Q-155-124 to Q-155-127), and reports what bears on later stages. It records nothing
and asks nothing. Nothing was built; no dotnet, `run.sh`, gated script, launch, commit or branch move; no repository
working file was changed (read-only `git show`, `git grep`, `git diff --stat`, `git log`, `git ls-tree`, `git
rev-parse`, `git status` at o3f `f95342dc`, Broiler.JS `18345e2b`, with `GIT_OPTIONAL_LOCKS=0`). node v22.23.5 ran
only under `rb29/work/design`. `python3 -I -B` ran under `rb29/work/design` once (`qlen.py`); one earlier python call
(literal line-reference edits of `design-3g.md`) ran without that cwd, which is a DEPARTURE recorded at the time.
Nothing was written into `s155/b1/inputs`, `s155/b1probes` or `s155/v13`. config-v13.sh was neither read nor hashed. The
pinned test262 tar was not extracted (the reader streamed it). No model identifier and no e-mail address appears in any
package file. The message draft carries a placeholder where the trailers go.

## The package

All paths are under `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb29/`. Their sums are in `MANIFEST.sha256`.

| File | What it is |
|---|---|
| `design-3g.md` | 3g's design in design-3f's section form (0-14; 14 left for the fixer) |
| `allow-prev-3g.draft.tsv` | the allow draft under 98a against 3f: header only (no predicted move), not filed |
| `SESSION-RESPONSE-rb29-draft.md` | this text |
| `work/design/` | `forms-3g.js` and `forms-3g-node.tsv` (11 forms where the model and FreeNameScan differ, node's answers: the program answers 3g must not change); `qlen.py` and `qlen.txt` (the owner-question limits) |
| `work/o3f-src/` | `git show` copies of the 15 o3f files the design cites by line |
| `work/read-tests-and-moves/` | the tests-and-moves reader's scratch (as it left it: `scan_e.py`, `e-shapes.tsv`, `fixtures-node.js`, `ref-c-instr.txt`) |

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
   The owner is told inside Q-155-125.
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
   only, because the skip is already 3a's gate at `TryResolveEvalShadow`; (c) the alias `HashSet<StringSpan>`.
   *Alternative:* record R-3b-4 without code. This would go against (lxxiii)(3), and reach at a-d would be 0 instead of
   broad but equal.
7. **The carried items** (design 5.1):
   - Carry-forward 33 is taken.
   - Carry-forward 38 is taken as decision 6.
   - S-3b-1, R-3b-11 and R-3b-2 are recorded as lost and not applied ((lxxiii)(9)).
   - Item B: the closing statement is drafted, and the gated stage's closer writes it.
   - Recorded for R4, with no code: R-3a-4 (i)/(ii), R-3b-14, CI-14's limit, R-3e-9 and the arrow `var arguments`
     family, 3e-09 (on R4's non-node list beside 3d-06), R-3e-5 (2)/(3) with the traced default constructor, R-3e-6,
     SI-4's three nits, and c6 J.1-J.5.
   - R-3e-5 (1) is taken in effect: L210 leaves the compile path with FreeNameScan.
   - R-3d-4 and 3a-50 go with Q-155-124.

   None of these is a new snippet or a listed move, so 142a's "own question" is not drafted. *Alternative:* take R-3e-9's
   arrow fix at 3g with its own listing question (a toward move, gated reach 0).
8. **CI-1/CI-2** (design 5.4): 3g reads no goal. Under the recorded reading no 3x commit did. **Ask Q-155-124 now**
   (re-plan 7 point 4; (lxxiii)(2)). *Alternative:* hold it to 3g's close. Re-plan 7 point 4 says "before 3g's close",
   and asking now lets 3g's candidate proceed without it.
9. **131a and the instrument counts** (design 3.6): ask Q-155-125 before the candidate. The recommended answer lists
   them with no stop. *Alternative:* the session reads instrument counts as outside 131a's "answer change" without
   asking. That reading of an owner answer is the owner's.
10. **A run of the instrument tests** (design 7.3, 9): ask Q-155-126 before the candidate, recommending one diag run
    (52 rows on the candidate). *Alternative:* no run, so the first evidence comes at gated step b or c.
11. **Step c** (design 6): no leniency, and Q-155-127 is pre-drafted in Q-155-115's form. The **on-stop form** is
    recommended; a 3g owner route would need a new stepc_owner row, which is a v13 change and is drafted, never
    decided. *Alternative:* the up-front form (a v13 change before 3g's step a).
12. **The allow file** (design 10): `A3_ALLOW` unset, following 3d's precedent; the header-only draft stays a record.
    *Alternative:* file the header-only copy, as 3c, 3e and 3f filed theirs.
13. **No snippet, no B-1 probe, no v13 change** (design 7, 8, 10). D1 reuses `b1/c3e/expected-snippets-3e-dev.tsv`
    (`d35b286c`) unchanged, as 3f did. devcmp against `c3f-dev1` is predicted all EQUAL. *Alternative:* C# fixtures for
    I1-I8, which would change what step c compares (Q-155-125 option 3).
14. **Budgets for 3g's candidate stage** (ruling (xcviii)): compile <=6, development <=3, diag 0, modules 0. A diag run
    is granted only by the owner (Q-155-126). *Alternative:* none offered. A budget beyond the ruling's is the owner's.
15. **Left unchanged inside the folder** (design 3.0, R-3g-5): `FreeNameScan.cs` and `DeferredBody.cs` L40-43's
    comment (commit 10). The test comment at `DeferralPopulationTests.cs` L391 is outside the folder and still true.
    *Alternative:* reword DeferredBody's comment now (a fifth file, comment only).
16. **Departures** (stage log): the designer's own (a `2>&1` inside `$(...)`, a glob listing of `v13/scripts`, and one
    python call without the `rb29/work` cwd) were recorded at the time. The three readers' self-reported slips and
    the tests-and-moves reader's writes (it created `rb29/` and `rb29/work/`) were recorded late by the designer at
    2026-12-17T15:02:21Z. *Alternative:* a retake of the readers. This is not needed: their reads were read-only, and
    every finding used was re-verified.
17. **The next v13 change** (re-plan 5.3): `B1REF_COMMIT_ORDER` for commits 4.., and the one-hop allowance over R4 (both
    owner-reserved in form). Both are after 3g and **not decided here**. M-1's lib refusal rides on them.

## Owner questions drafted (design 12)

| Id | Header | Ask when | Recommended |
|---|---|---|---|
| Q-155-124 | Goal fix | now | "After 3x, recorded (Recommended)" |
| Q-155-125 | 3g counts | before candidate | "List them, no stop (Recommended)" |
| Q-155-126 | 3g diag | before candidate | "Grant one test run (Recommended)" |
| Q-155-127 | 3g step c | on stop (contingent) | "Host timing, continue (Recommended)" |

NEXT_Q after these: **Q-155-128** (Q-155-106 stays reserved).

## What bears on later stages

- R4 names R-3g-1..R-3g-6 and the 5.1 rows recorded for it, as well as Q-155-124's and Q-155-125's answers.
- Commits 4-9 inherit RS1's storage half and R-3g-2.
- Commit 10 inherits FC1's facade and K6, R-3g-1, R-3g-5 and, under Q-155-124's recommended answer, R-3d-4.
- After 3g, the re-plan's 5.3 v13 change is needed before any commit 4 step.
- The three review lenses should test design 13's eleven risks. Risk 1 (the kind rule mirrors 3b) and risk 8 (the 29
  instrument rows) decide whether the gated predictions stand.
