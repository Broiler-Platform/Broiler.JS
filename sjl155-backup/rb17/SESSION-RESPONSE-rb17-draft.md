# SESSION-RESPONSE (DRAFT), stage RB-17 of the SJL-15.5 B-1 redo: commit 3d (declarations and scopes)

**Written 2026-12-16 by the designer (the RB-17 log's stamps from 2026-12-16T00:34:38Z, date -u) and revised by RB-17's
fixer and closer (from 2026-12-16T01:24:44Z) after four review lenses; paper only, after SJL-15.5's 3a, 3b and 3c runs
were seen; a draft, not accepted.** It proposes the session decisions RB-17's design package needs, each with its
recommendation and the alternative not taken, points to the owner questions the design drafts (Q-155-102, Q-155-103,
Q-155-105; Q-155-104 and Q-155-106 contingent), and reports what bears on other stages. It records nothing and asks
nothing. Nothing was built; no dotnet, `run.sh`, gated script, launch, commit or branch move; no repository working file
was changed (read-only `git show`, `git grep`, `git ls-files`, `git rev-parse` and `git status`, at o3c `d34e5279` and
Broiler.JS `18345e2b`); node v22.23.5 and `python3 -I -B` (3.13.18) ran under `rb17/work/` (the slips of this stage are
listed in decision 18). Nothing was written into `s155/b1/inputs`, `s155/b1probes` or `s155/v13`. No model identifier and
no e-mail address appears in any package file; the message draft carries a placeholder where the trailers go.

## The package

All paths under `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb17/` (sums in `MANIFEST.sha256`).

| File | What it is |
|---|---|
| `design-3d.md` | 3d's design in design-3c's section form (0-14; 14 lists the fixer's changes) |
| `snippets-3d/` | 31 DRAFT snippets (no step input), `expected.tsv`, `expected-rows.tsv` (with a `$REF basis` column), `MANIFEST.sha256` (the 31 `.js`) |
| `allow-prev-3d.draft.tsv` | the allow draft under 98a against 3c: comment lines only, no row under either option; 3d launches with `A3_ALLOW` unset |
| `work/design/` | `gen_snippets3d.py` (revision 2), `run-node.js` (byte-equal to rb14's `25545466`), `node-answers.tsv` (29), `node-answers-r2.tsv` (31), `scan3c-design.js` (rb14's revision 3 `1ed1a824`), `cross_ci_3d.py`, `scan-out-3d/`, `snippets-3d-run/` |
| `work/fix/` | the fixer's `sec12.py` (writes design 12, checks lengths) |
| `work/pre-fix-rb17/` | the designer's package as it stood before the fix (40 files) |
| `work/flp.o3c.cs`, `work/read-*`, `work/review-*` | a read-only copy of ForLoopPreparation.cs at o3c; the readers' and the lenses' scratch, as written |
| `work/t262/` | the pinned test262 tar's extraction (tests reader); its sums in `work/bulk-sums.sha256`, not in the manifest |

## Session decisions (recommended; alternative not taken)

1. **Lists equal by construction** (design 3.1.2): `Scope.Declarations` with the bridge's H1-H4. *Alternative:* the raw
   `Declarations` (moves R-3c-8(a) shapes and duplicates; a stop).
2. **One pass, (kind, offset) maps, B8's empty-scope rule; a second scope at one key, a missing program scope and a
   `Function` scope on a non-`FunctionNode` throw** (3.1.1). *Alternative:* index every scope; keep the first silently.
3. **The function body found by reference** (VisitBlock L192's test) (3.1.5). *Alternative:* a hand-over field.
4. **ForLoopPreparation keeps its output tree byte-identical** and records each per-iteration block for the lowering
   through `PrepareRecording` (3.1.6). Whether the tree's copy may stay to commit 10 is the owner's under 134a:
   **Q-155-105**, asked now, option 1 recommended; the candidate waits for it. *Alternatives:* stop writing the tree's
   list (a step-b move, Q-155-105 option 2); a session reading that the copy is no "read" (owner's).
5. **The loop head's rebuilt nodes keep o3c's answer** through a rebuilt-node record (3.1.5; R-3d-8; draft `3d-30`).
   *Alternative:* correct them at 3d (an unlisted answer change on 0-reach shapes: the owner's under 131a, Q-155-106,
   asked only if the session prefers it).
6. **The AST lexical-name collectors stay** (R-3d-2, commits 4-9). *Alternative:* the stated mapping at 3d.
7. **SC1 through the scope map; push decisions stay the lowering's** (R-3d-3, commits 4-9). The corr SC1 cell governs
   over the re-plan's "SC2" label (132a/(u)). *Alternative:* a kind assert or changed push.
8. **SC2's eval kind placed at 3g, all eight tests** (R-3d-4; 3d reads no goal and sets none; 3g's design answers 118a)
   (3.3). *Alternatives:* the six tests at 3d under a session ruling that reading the program's `EvalCode` kind is not
   "reading the goal"; the owner question now.
9. **R-3c-3 taken**, the new constructor arguments passed by name, with an R4 public-api row (3.2). *Alternative:* leave
   to commits 4-9.
10. **Fix SI-3, CI-16, (t)'s DE2 part taken**; CI-13 stays at 3e by the [S] reading that L354's reuse is value-identical
    (3.4, 5.4). *Alternatives:* each left to the cleanup; CI-13 rescanned and placed at 3d.
11. **One commit, 13 files** (VisitVariableDeclaration.cs no longer declared); any later change to the list is a design
    amendment before mk-tree; staging only in `src`, D1 on the full candidate; new comments carry no residual label,
    step label, `b1/` path or file:line (greps) (3.0). *Alternative:* a split question to the owner.
12. **R-3c-1: Q-155-102 asked now, option 1 recommended.** *Alternatives:* option 2 (v13 changes before D1 including a
    frozen rule's change; no admit or allow row); option 3.
13. **The drafts: Q-155-103 before the candidate stage, option 1 recommended** (two diag runs). *Alternatives:* one run;
    record only.
14. **Step c: Q-155-104 asked on the stop** (recommended), with the v13 fix's real shape stated (a per-id owner route,
    selftests 9n/9w, a new list, and a carry of a-c on this route). *Alternative:* the up-front form (no carry; reads
    136a as open).
15. **No new B-1 probe** (design 8). *Alternative:* probes for the uncovered shapes (owner's, 89a/94a).
16. **Budgets for 3d's candidate stage**: compile <=6, development <=3, diag 0 (or as Q-155-103 grants), modules 0;
    3c's leftover closed ((xlix)). *Alternative:* carry 3c's leftover.
17. **RN-code 1.2 recorded as not located** (R-3d-7). *Alternative:* [LOST].
18. **This stage's slips are late departures, no retake**: the readers' (three `2>/dev/null` and `python3` cwd slips of
    the tests-and-moves reader; six `2>/dev/null` of the code-sites reader; one `2>&1` into a file of the rows-and-model
    reader; one `node --version` with cwd `/home/user`), the designer's (one `python3` cwd run that wrote nothing; three
    `2>/dev/null`; one `2>&1` filler not into a pipe; one borderline `2>&1 | head -1`), the lenses' (two `2>/dev/null`
    users and process substitutions in the predictions lenses, self-logged; one `2>/dev/null` and an incidental printed
    comment line of config-v13.sh in the records lens; `2>&1` forms in the model-soundness lens's transcripts, not read
    further) and the fixer's (one `2>&1 | head -0` filler, AL L12651; one stray `cmp` with `/dev/null` as an operand). All
    read-only or writing only under `rb17/work`; recorded in `b1/notes/RB-17-actions.log`. *Alternative:* none sensible.
19. **The verifiers' slips under (lxxviii)** were recorded late by lib dep (actions-v13.log L12727, L12730, L12733,
    L12736, L12739); the fix 11 verifier's three repeat AL L12592's events as (lxxviii)'s record. *Alternative:* none.

## Owner questions drafted (design-3d 12; nothing asked)

- **Q-155-102** R-3c-1 at 3d. Ask now. "Keep; correct at 3e (Recommended)", "Correct at 3d", "Keep as 105a's residual".
- **Q-155-103** running the 31 drafts. Ask before the candidate stage. "Diag runs on both (Recommended)", "Diag on 3d
  only", "Record only".
- **Q-155-104** (contingent) a timing-only step-c stop. On-stop form recommended ("Host timing, continue (Recommended)",
  "Host timing, 3d to 3g", "Measure first"); up-front form drafted ("Ask on the stop (Recommended)", "Host timing for
  3d", "Host timing, 3d to 3g").
- **Q-155-105** the for-loop pass's copy (134a's "every"). Ask now. "Keep to commit 10 (Recommended)", "Stop the copy at
  3d", "Count the moves first".
- **Q-155-106** (contingent: only if the session prefers correcting at 3d) the rebuilt nodes. "Keep 3c's answer
  (Recommended)", "Correct it at 3d", "Fix the rebuild instead".

NEXT_Q stays Q-155-102 until asked; numbers are taken in the order asked (the drafted numbers assume Q-155-102, Q-155-103
and Q-155-105 asked in that order, Q-155-104 and Q-155-106 held).

## v13 list changes (for a later stage; none drafted into v13)

- **Under the recommended answers: none.** 3d's parent is o3c (no docs hop); 3d is in B1REF_COMMIT_ORDER (spec L725);
  the B1REF list and admit `fec84c53` stay; `A3_ALLOW` unset; the diag runs are not step inputs.
- **Q-155-102 option 2**, before D1: a dated text re-reading 105a from 3d; the B1REF rows `1 3c reference` and `3d *
  manifest` for `ff2-arrow-destructured`; a change to the "written before commit 1" proof (run-step L108-110, prestart,
  devcheck; a frozen rule, owner-reserved); a new list sum and self-test cases. No admit row, no allow row.
- **Q-155-105 option 2**: admit rows for the moved step-b prepared hashes with a dated text, allow rows, new sums.
- **Q-155-104** (either form, if the owner continues): a per-id owner route (answer, text, prior list), the record form,
  selftests 9n/9w and new cases, a new list; a filed `b1/c3d-g/stepc-owner.txt` listed before d; the a-c carry on the
  on-stop route only.

## What bears on other stages

- **3e's design** inherits R-3d-1 (under Q-155-102 option 1) with the B1REF rule change if it corrects it, R-3c-6,
  R-3c-7, the `fk-arrow-*` family, and the `PerIterationBlock` record's shape for `AnnexBFunctionNames` (L1007-1008, in
  step b's dump); CI-13 stays there.
- **3g's design** inherits R-3d-4 (all eight eval-kind tests), 118a's goal question and CI-1/CI-2.
- **Commits 4-9** inherit R-3d-2 and R-3d-3. **Commit 10** inherits R-3d-5 (per Q-155-105), R-3d-6 and R-3d-8.
- **R4** carries a public-api row for `FastFunctionScope`'s constructor and its two properties.
- **This stage's cont batches**: the first ((lxxviii) fix SI-4 and SP-4) was made by the closer at 2026-12-16T01:25:41Z;
  the package, the RB-17 log and report follow in a later batch (b1/notes/RB-17-report.md).
