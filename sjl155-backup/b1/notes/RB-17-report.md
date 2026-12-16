# SJL-15.5 B-1 redo, stage RB-17: the paper design of commit 3d (declarations and scopes), fixer's and closer's report

Paper only, 2026-12-16. No build, run, gated step, launch, mk-tree, commit or branch move; no dotnet; node v22.23.5 and
`python3 -I -B` (3.13.18) only under `s155/rb17/work`; no v13 script but lib-v13.sh's functions (V13CHECK, HASHCHECK,
live, cont-check, dep) and backup-v13.sh; no fetch (ls-remote only); config-v13.sh never read by hand. Paths are relative
to `sjl-rest2/s155/` unless they start with `/`. "Log line N" is a line of `b1/notes/RB-17-actions.log`; "AL Ln" a line
of `b1/notes/actions-v13.log`.

## 0. Result

- **Design (final):** `rb17/design-3d.md`, 1006 lines,
  `bc7601afdfa05de4dbbc41221c4b31364f32f2ab0646ebe13c93afe1776c5df4`. The designer's text (`30ff2e0f`) is kept unchanged
  under `rb17/work/pre-fix-rb17/` with the rest of the pre-fix package (40 files). Section 14 of the design lists every
  finding and its outcome.
- **Package manifest:** `rb17/MANIFEST.sha256`, 2683 files,
  `04dc413fedb1969de3f96b408cc36f5ee4fdc24cf0bc241d0d63a474ff412ec8` (every file under `rb17` but itself and the test262
  extraction `work/t262/`, whose 56,560 sums are in `work/bulk-sums.sha256` `cb041019`, unchanged and still checking).
- **Other package texts:** `rb17/SESSION-RESPONSE-rb17-draft.md` `561a694b`; `rb17/allow-prev-3d.draft.tsv` `c33adf9d`
  (comment lines only, no row under either option; 3d launches with `A3_ALLOW` unset); `rb17/snippets-3d/` 31 drafts
  (MANIFEST `70ef0f8a`, expected.tsv `97551c39`, expected-rows.tsv `4235281f`), node's answers
  (`work/design/node-answers-r2.tsv` `f84fea79`) equal to the node-expected column on all 31.
- **Findings:** the one blocking finding and all eight should-fix findings are fixed; all 15 nits are answered (section
  2). Nothing owner-reserved was decided: Q-155-105 and Q-155-106 are new drafts, Q-155-102 to Q-155-104 were redrafted
  (section 4). NEXT_Q stays Q-155-102.
- **Declared files: 13** (amended from 14: `Statements/FastCompiler.VisitVariableDeclaration.cs` dropped, because SC2's
  eval kind moved to 3g).
- **Records of this stage:** S-7 copy and the first cont batch ((lxxviii) fix SI-4, SP-4) made; the verifiers' slips
  recorded late by lib dep ((lxxviii)); this stage's own slips recorded late in the log. The later batch, the scan, the
  backup and the final state are in the log after this report's listing (this report is listed in that batch, so it
  does not carry the batch's sum or the backup tip).

## 1. Re-entry, S-7 and the first cont batch (log lines 11-16)

- State at re-entry matched the brief (01:24:44Z-01:24:48Z): v13 list `512ac15c`; gated.txt `none 2026-12-15T23:43:26Z`;
  live empty; cont-check OK `7ea768f7` (1769); worktree [sjl-15-5] = o3c `d34e5279`, clean; broiler.js `18345e2b` and
  Broiler.VM `731c0afc`, porcelain 0; no dotnet or node; ls-remote: backup `3c508bfe`, main `18345e2b`, no sjl-15 ref;
  running-stages `none 2026-12-16T00:02:34Z` (`76eda853`).
- Pre-fix copies: `rb17/work/pre-fix-rb17/`, 40 files, each cmp-equal.
- **S-7** `b1/notes/RB-17-running-stages-76eda853.txt` (0444, cmp-equal) and a dated plan copy
  `b1/notes/RB-17-notes-plan-96ca1f19.md`, then the **first cont batch** at 2026-12-16T01:25:41Z: 18 entries, none listed
  before: RB-16b-actions.log `cc981c46` (79 lines), RB-16b-report.md `7fcb5662` (398 lines), the plan copy, the S-7 copy,
  `rb16b-wf-output.md` `cb6fc5cf`, and the 13 older `s155/*-wf-output*.md` of 12-13/12-14 by name (rb5-2a, rb5-2a2,
  rb5-2a3, rb5-2b, rb5-2c, rb5-3, rb5-3 `-2`, rb5a-1a, rb5a-1t, rb6a, rb6a2, rb6a3, v13-fix7), all out of backups.
  HASHCHECK before (4 relied-on files) and after (18 of 18), each after its pair lib+lib (AL L12652-L12724: 51 V13CHECK,
  22 HASHCHECK, 0 FAIL or REFUSED). Cont list after: `cfbcbfe7` (1787).
- running-stages.txt rewritten with one row, first column RB-17 (`9a1f90b7`).

## 2. Findings and outcomes (full rows in design-3d.md 14)

| Lens | # | Severity | Outcome |
|---|---|---|---|
| Model soundness | 1 | should-fix: AstReduce's rebuilt nodes in a for-loop head would read the model's lists | **Fixed**: the rebuilt-node record keeps o3c's answer (identity) [S]; R-3d-8; draft `3d-30`; the alternative (correct at 3d) is the owner's under 131a, drafted as Q-155-106 (contingent) |
| Model soundness | 2, 3 | nits: node guards; copy-back and nestBody shapes | Answered: 3.1.1 guards; 3.1.6 and draft `3d-31` |
| Predictions | 1 | should-fix: option 2 needs no admit or allow row | **Fixed**: 3.1.4(c), 9, 10, Q-155-102, allow draft (no row either way), SESSION-RESPONSE |
| Predictions | 2 | should-fix: `$REF` cells untagged | **Fixed**: [inference] with bases in 7.2 and the totals; `$REF basis` column in expected-rows.tsv |
| Predictions | 3-6 | nits | Answered: ASV scan cited (one bridge-only string); step b wording; step e classes; spec L725 and the "4 of 12" basis |
| Records | 1 | **blocking**: R-3d-5 keeps the for-loop pass's tree copy past 3d against 134a's "every" | **Fixed**: 134a cited; **Q-155-105** drafted (keep to commit 10 recommended); the candidate waits for it |
| Records | 2 | should-fix: eleven more slips unrecorded | **Fixed**: late DEPARTURE lines (log), SESSION-RESPONSE decision 18 |
| Records | 3 | should-fix: SI-3 edits CI-13's boundary block; wrong lines | **Fixed**: L353-358 at o3c; [S] reading, CI-13 stays at 3e |
| Records | 4-7 | nits | Answered: CORRECTION of log lines 2-3; spec L725 and the SC1/SC2 label; [scan] tags; (lxxviii)'s late recording done |
| Feasibility | 1 | should-fix: SC2's eval kind may be "reading the goal" (118a) | **Fixed**: all eight tests placed at 3g with R-3d-4 [S]; 3d reads no goal; 13 files |
| Feasibility | 2 | should-fix: Q-155-104's v13 change understated | **Fixed**: per-id route, record form, selftests 9n/9w, new list; the carry on the on-stop route only |
| Feasibility | 3 | should-fix: option 2 needs the "written before commit 1" rule changed, before D1 | **Fixed**: owner-reserved, in Q-155-102 option 2 and 10 |
| Feasibility | 4-8 | nits | Answered: `A3_ALLOW` unset; the comments rule (greps); staging in `src` only; size range and the declared-list rule; program-scope throw |

## 3. Session points (recommendation first; alternative not taken)

1. Lists equal by construction (H1-H4). Not taken: the raw `Declarations` (moves R-3c-8(a) shapes; a stop).
2. Per-kind (kind, offset) maps, B8's empty-scope rule; a second scope at one key, a missing program scope and a
   Function scope on a non-FunctionNode throw. Not taken: index every scope; keep the first silently.
3. The body found by reference (VisitBlock L192's test). Not taken: a hand-over field.
4. ForLoopPreparation's tree byte-identical, a `PrepareRecording` record for the lowering; the tree's copy to commit 10
   per Q-155-105. Not taken: stop the copy at 3d (a step-b move); a session reading of 134a.
5. The loop head's rebuilt nodes keep o3c's answer (rebuilt-node record, R-3d-8). Not taken: correcting them at 3d
   (Q-155-106, the owner's).
6. The AST lexical-name collectors stay (R-3d-2, commits 4-9). Not taken: the mapping at 3d.
7. SC1 through the scope map; pushes stay the lowering's (R-3d-3); corr's SC1 cell governs the re-plan's label. Not
   taken: a kind assert or changed push.
8. SC2's eval kind, all eight tests, at 3g (R-3d-4); 3d reads no goal. Not taken: the six at 3d under a session ruling;
   the owner question now.
9. R-3c-3 taken, arguments by name, an R4 public-api row. Not taken: commits 4-9.
10. Fix SI-3, CI-16, (t)'s DE2 part taken; CI-13 stays at 3e ([S] value-identical reading). Not taken: the cleanup; CI-13
    at 3d.
11. One commit, 13 files; list changes are design amendments; staging only in `src`; comments without residual labels or
    file:line. Not taken: a split question.
12. Q-155-102 now, option 1 recommended. Not taken: option 2 (frozen rule's change before D1), option 3.
13. Q-155-103 before the candidate, option 1 (two diag runs). Not taken: one run; record only.
14. Q-155-104 on the stop. Not taken: the up-front form (no carry, but reads 136a as open).
15. No new B-1 probe. Not taken: probes for the uncovered shapes.
16. Budgets: compile <=6, development <=3, diag 0 (or Q-155-103's grant), modules 0; 3c's leftover closed. Not taken:
    carry it.
17. RN-code 1.2 not located (R-3d-7). Not taken: [LOST].
18. This stage's slips (readers, designer, lenses, fixer) late departures, no retake. Not taken: retakes.
19. The verifiers' slips recorded by lib dep under (lxxviii) (AL L12727-L12739). Not taken: none.

## 4. Owner questions (texts in design-3d.md 12; nothing asked)

| Id | Header | Ask | Options (recommended first) | Characters |
|---|---|---|---|---|
| Q-155-102 | `Q-155-102` | now | "Keep; correct at 3e (Recommended)"; "Correct at 3d"; "Keep as 105a's residual" | 701 |
| Q-155-103 | `Q-155-103` | before the candidate stage | "Diag runs on both (Recommended)"; "Diag on 3d only"; "Record only" | 616 |
| Q-155-104 on-stop | `Q-155-104` | only on a timing-only step-c stop | "Host timing, continue (Recommended)"; "Host timing, 3d to 3g"; "Measure first" | 590 with placeholders |
| Q-155-104 up-front | `Q-155-104` | now, only if the session takes this form (not recommended) | "Ask on the stop (Recommended)"; "Host timing for 3d"; "Host timing, 3d to 3g" | 481 |
| Q-155-105 | `Q-155-105` | now | "Keep to commit 10 (Recommended)"; "Stop the copy at 3d"; "Count the moves first" | 652 |
| Q-155-106 | `Q-155-106` | only if the session prefers correcting at 3d | "Keep 3c's answer (Recommended)"; "Correct it at 3d"; "Fix the rebuild instead" | 618 |

Blocks: Q-155-102 and Q-155-105 block 3d's candidate (mk-tree); Q-155-103 its diag checks; Q-155-104 step d (on-stop)
or step a (up-front). NEXT_Q stays Q-155-102.

## 5. v13 changes needed before 3d's gated steps

**None under the recommended answers.** 3d's parent is o3c (no docs hop; `DOCS_HOP_ONE_IDS` stays "3c"); 3d is in
`B1REF_COMMIT_ORDER` (spec L725); the B1REF list and admit `fec84c53` stay; `A3_ALLOW` unset; the diag runs are not step
inputs. Under other answers (design 10): Q-155-102 option 2 needs, before D1, a dated text, two B1REF rows, a change to
the frozen "written before commit 1" proof (owner-reserved), a new list sum and self-tests (no admit or allow row);
Q-155-105 option 2 needs admit and allow rows for step b; Q-155-104 needs a per-id owner route (and the a-c carry on the
on-stop route). Nothing was written into `v13`, `b1/inputs` or `b1probes`.

## 6. Slips and departures

- **Own (fixer and closer):** a `2>&1 | head -0` filler in the re-entry call (lib dep at the time, AL L12651; log line
  13); a stray read-only `cmp` with `/dev/null` as an operand (not a redirect) in the first batch call (log line 15); a
  sloppy date in log line 18, corrected (log line 21); one scanner call without its documented flag failed at require
  and wrote nothing (log line 22).
- **Late, by lib dep under (lxxviii):** the RB-16b verifier's process substitution and harness spill; the fix 11
  verifier's three items (AL L12727, L12730, L12733, L12736, L12739; the fix 11 ones repeat AL L12592's events).
- **Late, in the log (records lens):** the designer's, readers' and lenses' slips (log lines 18-20) and a CORRECTION of
  lines 2-3 (log line 20). None wrote outside `rb17/work`; no result depends on any.

## 7. Files written by this stage's fixer and closer

- `rb17/design-3d.md`, `rb17/SESSION-RESPONSE-rb17-draft.md`, `rb17/allow-prev-3d.draft.tsv`, `rb17/snippets-3d/` (31
  drafts and three tables), `rb17/MANIFEST.sha256`, `rb17/work/pre-fix-rb17/`, `rb17/work/fix/sec12.py`,
  `rb17/work/close/` (the name scan and the batch path list), and under `rb17/work/design/`: `gen_snippets3d.py`
  (revision 2), `snippets-3d-run/`, `node-answers-r2.tsv`, `scan-out-3d/snippets3d-r2-*`.
- `b1/notes/RB-17-actions.log` (the closer's lines from line 11); this report; `b1/notes/RB-17-running-stages-76eda853.txt`
  (S-7), `b1/notes/RB-17-notes-plan-96ca1f19.md`; at the close a log snapshot, the in-stage running-stages copy and
  `b1/notes/RB-17-backup/`; `running-stages.txt` (the RB-17 row, then none); actions-v13.log and the cont list through
  lib functions and batches.
- **Left for the next stage's first batch:** this log as it finally stands, the `RB-17-backup` records not listed at the
  close, and a dated copy of `b1/notes/plan.md` after backup-v13.sh's line.
