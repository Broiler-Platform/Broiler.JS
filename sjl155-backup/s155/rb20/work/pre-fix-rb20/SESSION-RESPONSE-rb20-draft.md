# SESSION-RESPONSE (DRAFT), stage RB-20 of the SJL-15.5 B-1 redo: commit 3e (`arguments` and Annex B aliases)

**Written 2026-12-16 by the designer (the RB-20 log's stamps from 2026-12-16T11:49:29Z, date -u); paper only, after
SJL-15.5's 3a to 3d runs were seen; a draft before review, not accepted.** It proposes the session decisions RB-20's
design package needs, each with its recommendation and the alternative not taken, points to the owner questions the
design drafts (Q-155-107, Q-155-108, Q-155-109; Q-155-110 contingent), and reports what bears on later stages. It records
nothing and asks nothing. Nothing was built; no dotnet, `run.sh`, gated script, launch, commit or branch move; no
repository working file was changed (read-only `git show`, `git grep`, `git rev-parse`, `git status`, at o3d `34e40da4`
and Broiler.JS `18345e2b`, `GIT_OPTIONAL_LOCKS=0`); node v22.23.5 and `python3 -I -B` (3.13.18) ran only under
`rb20/work/`. Nothing was written into `s155/b1/inputs`, `s155/b1probes` or `s155/v13`. No model identifier and no
e-mail address appears in any package file; the message draft carries a placeholder where the trailers go.

## The package

All paths under `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb20/` (sums in `MANIFEST.sha256`).

| File | What it is |
|---|---|
| `design-3e.md` | 3e's design in design-3d's section form (0-14; 14 left for the fixer) |
| `snippets-3e/` | 23 DRAFT snippets (no step input), `expected.tsv`, `expected-rows.tsv`, `MANIFEST.sha256` (the 23 `.js`) |
| `allow-prev-3e.draft.tsv` | the allow draft under 98a against 3d: 7 rows in three option groups (3b-17's under every option) |
| `expected-snippets-3e-dev.draft.tsv` | D1's expected file under the recommended answers (43e835d5 with four EXPECT rows changed) |
| `work/design/` | `gen_snippets3e.py`, `run-node.js` (byte-equal to rb17's `25545466`), `node-answers.tsv`, `predict_gated.py`, `predicted-outputs/`, `allow-rows.tsv`, `gen_dev_expected.py`, `scan3e.js` (the tests reader's), `scan-out-3e/`, `cross_ci_3e.py`, `qlen.py` (rb17's) |
| `work/read-*` | the three readers' scratch (as they left it) |
| `work/t262/` | the pinned test262 tree extracted by the readers (test/ only) |

## Decisions proposed (each [S]; recommendation first, the alternative not taken after it)

1. **One commit 3e** (design 3.0). *Not taken:* a split question of its own; the split is offered only as Q-155-108's
   third option.
2. **FF5's scalar gate reads `DirectEvalOrWithWithin`** (design 3.2), a session reading that a storage gate may read
   FC1's per-function fact at 3e. *Not taken:* `DirectEvalInParameters || DirectEvalInBody` word for word (an away move
   on `key-in-strict-function`); keeping the AST scan (Q-155-108 option 2).
3. **FF3's eager rule is `ArgumentsNeeded && DirectEvalOrWithWithin`** (3.1 item 2). *Not taken:* `ArgumentsNeeded`
   alone (more compiled-code change for equal answers).
4. **`MentionsArguments` replaced by `ArgumentsMapped` (scalar parameters) and `ArgumentsNeeded` (tiering)**; the public
   property deleted, with an R4 public-api row (3d's precedent). *Not taken:* keeping the property fed by a fact.
5. **R-3a-7 closed by the copy-out's alias route, not by VisitBlock L129's flag** (3.3 (a)): the flag also feeds the
   direct-eval conflict and reuse sets. *Not taken:* CI-9's one-flag fix.
6. **The copy-out keeps its own blocking test for names other than `arguments`** (R-3e-3, placed at commits 4-9).
   *Not taken:* `None -> no copy-out` for every name at 3e (it would move the o21 family, away from node, on no gated
   input).
7. **ForLoopPreparation unchanged** (139a supersedes re-plan 3.3's "ForLoopPreparation" item; step b's dump holds the
   copy). *Not taken:* none (139a).
8. **R-3c-6's Kind part taken for 28 reads**; the two AST walkers' reads and CreateClass's two parameters placed (R-3e-5:
   FreeNameScan with FC1 at 3g, the eval-argument write scan with R-3d-4 at 3g, the class parameters to commit 6).
   *Not taken:* mapping `createClass` to the model's constructor kinds now.
9. **R-3c-7's first site (L733-736) placed with R-3d-4 at 3g** (it is reached only under the eval flag); its Kind read
   taken. *Not taken:* changing it under Q-155-107.
10. **CI-13 closed for the series at 3e** as a scan shape (3e changes neither boundary nor name test). *Not taken:*
    carrying it on to 3g.
11. **R-3a-4 (i)/(ii), R-3b-14 and CI-14's coverage limit recorded open** (R-3e-8): no FF3 or AB1 fact changes them,
    and their evidence would need a new step input. *Not taken:* taking R-3a-4 (i) by a change to 3a's chain.
12. **Execute's parameterBindings not taken at 3e** (no `Execute` signature change; the placement passes to 3g's
    design, re-plan 3.6).
13. **IsIfClauseFunction read at VisitIfStatement** under Q-155-108 option 1 (its one lowering use; a 0-reach move).
    *Not taken:* reading it nowhere (the cell names it).
14. **No new B-1 probe** (design 8).
15. **Step c: Q-155-110's on-stop form** (design 6). *Alternative (weighed, not recommended):* the up-front form, folding
    the per-commit owner route into the admission stage 3e needs anyway.
16. **Budgets** as (lxxxii): compile <=6, development <=3, diag 0 unless Q-155-109 grants, modules 0.
17. **Reading (u)** is cited as 132a's session reading (records L1122), with the 12-06 text's reading of the same label
    named as a different thing (design 0).
18. **The readers' departures** (cited in the log by the designer: two `; echo` separators and three `2>&1 | head` in
    the rows-and-model reader's commands; the tests reader's overwritten one-realm bundle run; the rows reader's
    node-answers-3.tsv written twice) are recorded late as DEPARTUREs, no retake (they wrote only under `rb20/work`); and
    the designer's own (RB-20-actions.log, the DEPARTURE line stamped 2026-12-16T12:12:38Z: one `2>/dev/null`, one `2>&1`
    inside `$(...)`, echo separators, python3 with a cwd outside `rb20/work` four times), no retake.

## Owner questions drafted (design 12; nothing asked)

| Question | Ask | Recommended |
|---|---|---|
| Q-155-107 (the arrow corrections together, 137a) | now | "Correct all at 3e" |
| Q-155-108 (3e's other answer changes, 131a) | now | "List all" |
| Q-155-109 (diag runs for the 23 drafts) | before the candidate stage | "Diag runs on both" |
| Q-155-110 (timing-only step-c stop) | on the stop (up-front form drafted, not recommended) | "Host timing, continue" |

NEXT_Q after these: Q-155-111. Q-155-106 stays reserved ((lxxxi)).

## What bears on later stages

- **A v13 admission stage is needed before 3e's D1** under the recommended answers: one dated text, six admit rows,
  the B1REF list rows for `ff2-arrow-destructured`, the "written before commit 1" proof's change (owner-reserved), a new
  B1_LIST_SHA256 and self-test cases (design 10). Under the keep options only the allow file (3b-17's row) is needed.
- 3e is launched **with `A3_ALLOW` set** under every option (3b-17).
- 3g's design inherits: FreeNameScan's and the eval-argument write scan's Kind reads, R-3c-7's first site, the eval
  kind (R-3d-4), Execute's parameterBindings placement, CI-1/CI-2.
- Commits 4-9 inherit R-3e-3 (the copy-out's own test) and, under the keep options, R-3e-1/2/4/7.
