# SESSION-RESPONSE (DRAFT), stage RB-17 of the SJL-15.5 B-1 redo: commit 3d (declarations and scopes)

**Written 2026-12-16 by the designer (the RB-17 log's stamps from 2026-12-16T00:34:38Z, date -u), paper only, after
SJL-15.5's 3a, 3b and 3c runs were seen; a draft, not accepted** (RB-17's review lenses, fixer and verifier follow). It
proposes the session decisions RB-17's design package needs, each with its recommendation and the alternative not
taken, points to the owner questions the design drafts (Q-155-102, Q-155-103; Q-155-104 contingent, two forms), and
reports what bears on other stages. It records nothing and asks nothing. Nothing was built; no dotnet, `run.sh`, gated
script, launch, commit or branch move; no repository working file was changed (read-only `git show`, `git grep`,
`git ls-files`, `git rev-parse` and `git status` with `GIT_OPTIONAL_LOCKS=0`, at o3c `d34e5279` and Broiler.JS
`18345e2b`); node v22.23.5 and `python3 -I -B` (3.13.18) ran under `rb17/work/` (one `python3` call ran from another
working directory and wrote nothing: DEPARTURE line in `b1/notes/RB-17-actions.log`). Nothing was written into
`s155/b1/inputs`, `s155/b1probes` or `s155/v13`. Outside `rb17/` the designer wrote only its log lines in
`s155/b1/notes/RB-17-actions.log`. No model identifier and no e-mail address appears in any package file; the message
draft carries a placeholder where the trailers go.

## The package

All paths under `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb17/` (sums in `MANIFEST.sha256`).

| File | What it is |
|---|---|
| `design-3d.md` | 3d's design in design-3c's section form (0-14; 14 left for the fixer) |
| `snippets-3d/` | 29 DRAFT snippets (no step input), `expected.tsv`, `expected-rows.tsv`, `MANIFEST.sha256` (the 29 `.js`) |
| `allow-prev-3d.draft.tsv` | the allow draft under 98a against 3c: comment lines only, no row (option 2's row shown as a comment) |
| `work/design/` | `gen_snippets3d.py`, `run-node.js` (byte-equal to rb14's `25545466`), `node-answers.tsv`, `scan3c-design.js` (byte-equal to rb14's revision 3 `1ed1a824`), `cross_ci_3d.py`, `scan-out-3d/` |
| `work/flp.o3c.cs` | a read-only `git show` copy of `C/ForLoopPreparation.cs` at o3c |
| `work/read-*` | the three readers' scratch, as they wrote it |
| `work/t262/` | the pinned test262 tar's extraction (tests reader); its files' sums in `work/bulk-sums.sha256`, not in the manifest |

## Session decisions (recommended; alternative not taken)

1. **Lists equal by construction** (design 3.1.2): the compiler's lists are `Scope.Declarations` with the bridge's H1-H4
   (imports and `*default*` dropped; the non-arrow parameter screen; one entry per name; the bridge's name rule).
   *Alternative:* the raw `Declarations` (moves R-3c-8(a) shapes and duplicates; a stop).
2. **One pass, (kind, offset) maps, B8's empty-scope rule, a second scope at one key throws** (3.1.1). *Alternative:*
   index every scope (memory), keep the first silently (hides a key fault).
3. **The function body found by reference** (`ReferenceEquals(block, Function.Body)`, the test VisitBlock L192 makes)
   (3.1.5). *Alternative:* a hand-over field from CreateFunction.
4. **ForLoopPreparation keeps its output tree byte-identical** (L1001-1005 unchanged, step b's dump) and records each
   per-iteration block for the lowering through a separately named entry (`PrepareRecording`) (3.1.6). *Alternatives:* stop
   writing the tree's list (a step-b move); leave the lowering reading it (a bridge read left); compose by `ParentOf`.
5. **The AST lexical-name collectors stay** (R-3d-2, commits 4-9) (3.1.8). *Alternative:* replace them with the stated
   mapping at 3d.
6. **SC1 read through the scope map; push decisions stay the lowering's** (R-3d-3, commits 4-9) (3.2). *Alternative:* a
   kind assert or a changed push at each site.
7. **SC2's eval kind** from the program's `Kind == EvalCode` at the six tests in files 3d declares; VisitIdentifier L471
   and Resolutions L607 to 3g (R-3d-4) (3.3). *Alternatives:* all eight at 3d; none.
8. **R-3c-3 taken** (FastFunctionScope's constructor and properties, the three statement visitors, VisitProgram L54,
   NumericLoopPlanner), with an R4 public-api row for the public constructor (3a's precedent) (3.2). *Alternative:* leave
   to commits 4-9.
9. **Fix SI-3 taken** (`ParameterNamesOf` deleted; CreateFunction L354 reuses `facts`; R-3c-2's record extended with the
   traced input, `3d-25`). **CI-16 taken** (3d declares ForLoopPreparation.cs). **(t)'s DE2 part taken** (the loop reads
   the model's list; the lazy second pass folded into the one pass). *Alternatives:* each left to the cleanup.
10. **One commit, 14 files**, staged across the development checks; no split question (3.0). *Alternative:* ask the owner
    to split DE and SC (reads 131a differently; v13 order and ids).
11. **R-3c-1: Q-155-102 asked now, option 1 recommended** (keep the bridge's rule; R-3d-1 placed at 3e). *Alternatives:*
    correct at 3d (option 2); keep as 105a's residual (option 3).
12. **The drafts: Q-155-103 asked before the candidate stage, option 1 recommended** (two diag runs, o3c and the
    candidate, compared row by row). *Alternatives:* one diag run on the candidate; record only.
13. **Step c: Q-155-104 asked on the stop** (recommended form); the up-front form is drafted, not recommended, because
    136a answered the point for 3d-3g (design 6). *Alternative:* the up-front form before 3d's gated steps.
14. **No new B-1 probe** (design 8). *Alternative:* probes for the two uncovered R-3c-8(a) sites (owner's, 89a/94a).
15. **Budgets for 3d's candidate stage**: compile <=6, development <=3, diag 0 (or as Q-155-103 grants), modules 0;
    3c's leftover (compile 5, development 2) closed ((xlix)). *Alternative:* carry 3c's leftover.
16. **RN-code 1.2 recorded as not located** (R-3d-7), not [LOST]. *Alternative:* [LOST].
17. **The readers' slips** (three `2>/dev/null` redirects and several `python3 -I -B` calls with cwd outside
    `rb17/work`, all read-only or writing only under the reader's folder; RB-17 log line 3) and the designer's one
    `python3` cwd slip (nothing written) are late departures, no retake, as (lxxiv)(4)/(lxxviii). *Alternative:* none
    sensible (nothing depends on them).

## Owner questions drafted (design-3d 12; nothing asked)

- **Q-155-102** R-3c-1 at 3d. Ask now. Options: "Keep; correct at 3e (Recommended)", "Correct at 3d", "Keep as 105a's
  residual".
- **Q-155-103** running the 29 drafts. Ask before the candidate stage. Options: "Diag runs on both (Recommended)" (o3c's build
  and the candidate), "Diag on 3d only", "Record only".
- **Q-155-104** (contingent) a timing-only step-c stop at 3d. On-stop form recommended ("Host timing, continue
  (Recommended)", "Host timing, 3d to 3g", "Measure first"); up-front form drafted ("Ask on the stop (Recommended)", "Host
  timing for 3d", "Host timing, 3d to 3g").

NEXT_Q after these are asked: Q-155-104 held (contingent), next new number Q-155-105 (if Q-155-102 and Q-155-103 are
asked); otherwise numbers are taken in the order asked.

## v13 list changes (for a later stage; none drafted into v13)

- **Under the recommended answers: none.** 3d's parent is o3c (no docs hop); 3d is in B1REF_COMMIT_ORDER; the B1REF list
  stays; the allow file has no row; the diag runs are not step inputs.
- Under Q-155-102 option 2: a dated text re-reading 105a for 3d onward, the B1REF list rows for `ff2-arrow-destructured`
  (`1 3c reference`, `3d * manifest`), an admit row for `d|b1probe|ff2-arrow-destructured`, a new list hash, self-test
  cases; then the allow row (design 10).
- Under Q-155-104 (either form, if the owner continues): `STEPC_OWNER_IDS` gains 3d with a dated text naming the answer,
  in fix 11's form, and a filed `b1/c3d-g/stepc-owner.txt` cont-listed before step d.

## What bears on other stages

- **3e's design** inherits R-3d-1 (under option 1), R-3c-6, R-3c-7 and the `fk-arrow-*` family: one arrow correction
  question there.
- **3g's design** inherits R-3d-4 (the eval-kind tests in VisitIdentifier and Resolutions) and CI-1/CI-2.
- **Commits 4-9** inherit R-3d-2 (the AST lexical collectors, with the stated mapping) and R-3d-3 (push decisions).
- **Commit 10** (bridge out) inherits R-3d-5 and R-3d-6.
- **R4** carries a public-api row for `FastFunctionScope`'s constructor and its two properties, and 3d's names of the
  residuals.
- The stage lead's first cont batch for RB-17 per ruling (lxxviii) fix SI-4 and SP-4 (RB-16b-actions.log `cc981c46`,
  RB-16b-report.md `7fcb5662`, a dated copy of `b1/notes/plan.md` `96ca1f19`, its S-7 copy `76eda853`,
  `rb16b-wf-output.md` `cb6fc5cf` and the 13 older `s155/*-wf-output*.md` files) is not the designer's step and was not
  made here.
