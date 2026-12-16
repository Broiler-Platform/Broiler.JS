# SJL-15.5 B-1 redo, stage RB-20: the paper design of commit 3e (arguments and Annex B aliases), fixer's and closer's report

Paper only, 2026-12-16. No build, run, gated step, launch, mk-tree, commit or branch move; no dotnet; node v22.23.5 and
`python3 -I -B` (3.13.18) only under `s155/rb20/work`; no v13 script but lib-v13.sh's functions (V13CHECK, HASHCHECK,
live, cont-check, dep) and backup-v13.sh; no fetch (ls-remote only); config-v13.sh never read by hand. Paths are relative
to `sjl-rest2/s155/` unless they start with `/`. "Log line N" is a line of `b1/notes/RB-20-actions.log`; "AL Ln" a line
of `b1/notes/actions-v13.log`.

## 0. Result

- **Design (final):** `rb20/design-3e.md`, 1106 lines,
  `dbd571f5f97c614f94f5b102727d1b17a5f39d508b85c50928328b4b9d15b432`. The designer's text (`8e4daeb7`) is kept as
  `rb20/work/pre-fix-rb20/design-3e.md`; section 14 lists every finding and its outcome.
- **Package:** `rb20/MANIFEST.sha256` `5f49d3f79a565021b63f3a06dac0d8f5b95171f2cf9df0207b23e994676f1a2f` (374 files,
  every file under rb20 but itself and `work/t262`; `sha256sum -c` 0 not OK); `work/bulk-sums.sha256` `953214de`
  (53,488 t262 files, unchanged, checks).
- **Others:** `SESSION-RESPONSE-rb20-draft.md` `d8e7df6c` (decisions 1-24); `allow-prev-3e.draft.tsv` `5e844697`
  (7 rows; fields 1-4 unchanged); `expected-snippets-3e-dev.draft.tsv` `0a21cabf` (header restated; body unchanged);
  `snippets-3e/MANIFEST.sha256` `0c51ca18` (29 drafts; node `work/design/node-answers-r2.tsv` `de8bfbd0`, 0 differ).
- **Outcomes:** 3 blocking fixed (one by drafting an owner question), 19 should-fix fixed (two by owner questions),
  12 nits answered. The most consequential: the model-soundness lens's blocking shape (an arrow's `var arguments` with
  a block function `arguments`) **is a step-d input**, `3a-39-arrow-var-arguments`, which the draft would have moved
  away and stopped; the feasibility lens's blocking row (`ScalarParameterTests` L72) would have stopped step c. Both are
  fixed in the design and now predicted unchanged.
- **Predictions under the recommended answers unchanged in substance**: step d `stop=0 note=201 rows=111716` with 7
  allowed snippet moves and 1 B-1 probe INFO move; every other step equal to 3d row for row; step c Passed on every row
  if the timing test passes its first taking. A table now gives step d for every answer combination (201, 201, 193, 193,
  197, 189).
- **Owner questions drafted (none asked):** Q-155-107 to Q-155-112 (Q-155-110 contingent). NEXT_Q after them
  Q-155-113; Q-155-106 reserved.
- **State:** worktree `/home/user/js-sjl155` HEAD = `refs/heads/sjl-15-5` = o3d `34e40da4`, clean; nothing gated.

## 1. Re-entry, S-7, departures and the first cont batch (log lines 7-13)

- Re-entry read only (log line 8): v13 list `512ac15c`, -c 0 lines; live rc 0 empty; cont-check OK `afc2c328` 4617
  (AL L22113-L22117); gated.txt `none 2026-12-16T10:57:51Z`; launch-events.log 323 lines; running-stages `5f312600`;
  backup `e0323722`; worktree clean at o3d; broiler.js `18345e2b` and Broiler.VM `731c0afc` clean.
- S-7 (log line 9): `b1/notes/RB-20-running-stages-5f312600.txt` and the dated plan copy
  `b1/notes/RB-20-notes-plan-0d638fb5.md`, both 0444, cmp-equal.
- **Late DEPARTUREs by lib dep before the first batch** (log line 10; ruling (lxxxii)): AL L22120, L22123, L22126,
  L22129, L22132 (the RB-19 verifier's five '2>&1 | ...' slips, one each, cited from `rb19-wf-output.md` b190b469 L273);
  L22135, L22138, L22141, L22144 (the four review lenses' own slips); L22147, L22150, L22153, L22156 (the designer's and
  the three readers' slips the records lens found). 0 FAIL or REFUSED.
- **First cont batch 2026-12-16T12:44:51Z** (log line 11): RB-19-actions.log `3dc9b3a9` (92 lines), RB-19-report.md
  `91a2b987` (296 lines), the dated plan copy `0d638fb5`, the S-7 copy `5f312600`, `rb19-wf-output.md` `b190b469` (out of
  backups); cont list L4803-L4808; after: cont list OK `cbb14338d7abfbb120aa0d827889896f03f578d702253653f384c7e3c54f6e73`
  4622 entries; HASHCHECK OK 5 of 5 (AL L22157-L22178).
- running-stages.txt rewritten to the RB-20 row at 2026-12-16T12:45:22Z (`4a72e0fc`; log line 13).

## 2. Findings and outcomes (full rows in design-3e.md 14)

- **Model-soundness** (1 blocking, 4 should-fix, 4 nits): MS1 `arguments` in an arrow's list (fixed, 3.3; gated reach
  3a-39); MS2 the CommonJS wrapper keeps its object (fixed, 3.1 item 1); MS3 field initialisers under L1153 (fixed, 3.2;
  DX4 scanned: no local read on any gated input); MS4 the L626 move's class is forced strictness (fixed, 3.1 item 3;
  MAPS 0 answer inputs); MS5 the lists' three differences (fixed, 3.3); nits: the ArgumentsChain guard deleted under
  Q-155-108 option 1, Arguments null traced, IsIfClauseFunction throws on a miss, R-3d-1's condition restated.
- **Predictions** (6 should-fix, 3 nits): counts corrected (29 drafts: 12 toward, 2 open, 15 unchanged); 3e-23's
  generator row; the rerouted reads of 3a-25/27, rs2-arrow-param-eval-arguments and e-eval-neg traced; the step-c greps
  and the for-loop scan recorded as files, the allow converter recorded, 3b-17's every-option stop stated; the step-d
  table per combination; the K-flags named; nits answered.
- **Records** (1 blocking, 6 should-fix, 2 nits): R-3a-4 (i)/(ii), CI-14's limit and R-3b-14 owner-reserved
  (Q-155-111); R-3c-7's first site named in Q-155-107; the class-kind parameters placed inside the series at 3g; the
  K-flags and FF5's fact choice in the question texts; "Ask at the stop" not offered with the reason; the EXPECT wording;
  the log's DEPARTUREs completed by lib dep; nits answered.
- **Feasibility** (1 blocking, 3 should-fix, 3 nits): the scalar refusal keeps a `var arguments` refused
  (`ArgumentsMapped || ArgumentsVarInCells`), every counter test predicted Passed; the architecture test outside the
  folder (Q-155-112); the v13 change list restated (a new dated list file and config path, only run-step's proof, the
  stage before mk-tree); nits answered.

## 3. Session points (recommendation first; alternative not taken)

1. One commit 3e, 13 declared files inside the compiler folder (14 under Q-155-112 option 1); *not taken:* a split
   question (offered only as Q-155-108 option 3).
2. FF5's gate reads `DirectEvalOrWithWithin`, named to the owner inside Q-155-108; *not taken:* the cell's
   `DirectEvalIn*` word for word (an away move), or keeping the scan without asking.
3. FF3's eager rule `ArgumentsNeeded && DirectEvalOrWithWithin`; *not taken:* `ArgumentsNeeded` alone.
4. The scalar refusal on `ArgumentsMapped || ArgumentsVarInCells`, tiering on `ArgumentsNeeded`, the public
   `MentionsArguments` deleted with an R4 public-api row; *not taken:* `ArgumentsMapped` alone (step c stops), a test
   edit, one shared fact for mapping and refusal.
5. R-3a-7 closed by the copy-out's alias route; *not taken:* CI-9's one-flag fix.
6. R-3e-3 (the copy-out's own test for other names) to commits 4-9; *not taken:* a general `None -> no copy-out`.
7. ForLoopPreparation unchanged (139a).
8. R-3c-6's Kind part: 28 reads taken; the walkers' two reads and the class-kind parameters at 3g; *not taken:* commit
   6 (outside the series), mapping `createClass` now.
9. R-3c-7's first site with R-3d-4 at 3g, named in Q-155-107; *not taken:* changing it under Q-155-107.
10. CI-13 closed for the series as a scan shape; *not taken:* carrying it to 3g.
11. R-3a-4 (i)/(ii), R-3b-14, CI-14's limit and R-3e-9 put to the owner (Q-155-111); *not taken:* recording them open.
12. Execute's three binding lists not taken (no signature change), placement to 3g; *not taken:* changing `Execute`.
13. IsIfClauseFunction read at VisitIfStatement under Q-155-108 option 1, with a throw on a miss; *not taken:* reading
    it nowhere.
14. No new B-1 probe; *not taken:* twins of 3e-02/3e-17/3e-22.
15. Step c's question in the on-stop form (Q-155-110); *not taken:* the up-front form.
16. Budgets compile <=6, development <=3, diag 0 unless Q-155-109 grants, modules 0.
17. Reading (u) is 132a's; the 12-06 reading (u) not engaged at 3e.
18. The stage's slips as late DEPARTUREs, no retake; *not taken:* retaking any read.
19. `arguments` in an arrow's list where its alias is an existing var of the arrow; *not taken:* VisitBlock L120's
    block-function test (a further FF3 move, R-3e-9).
20. A root with host argument names keeps its object; *not taken:* listing an away move for the owner.
21. ArgumentsChain's program-root guard deleted under Q-155-108 option 1; *not taken:* keeping it.
22. R-3a-3's eval form with R-3d-4 at 3g.
23. 101a's "Ask at the stop" not offered, the reason stated; *alternative:* the session adds it as a fourth option.
24. The v13 admission stage before mk-tree and compile-1; *not taken:* before D1 only or before step a only.

## 4. Owner questions (texts in design-3e.md 12; nothing asked)

| Id | Header | Ask | Recommended | Other options | Blocks |
|---|---|---|---|---|---|
| Q-155-107 | Q-155-107 | now | "Correct all at 3e (Recommended)" | "Correct Annex B, keep probe"; "Keep all to commit 10" | 3e's mk-tree and the v13 admission stage |
| Q-155-108 | Q-155-108 | now | "List all (Recommended)" | "List only the inevitable"; "Split 3e" | the same |
| Q-155-109 | Q-155-109 | before the candidate stage | "Diag runs on both (Recommended)" | "Diag on 3e only"; "Record only" | 3e's diag checks |
| Q-155-110 | Q-155-110 | on a timing-only step-c stop | "Host timing, continue (Recommended)" | "Host timing, 3e to 3g"; "Measure first" | 3e's step d |
| Q-155-111 | Q-155-111 | now | "Place at 3g (Recommended)" | "Take at 3e with snippets"; "Record open for R4" | 3e's design text and R4 |
| Q-155-112 | Q-155-112 | now | "Update it in 3e (Recommended)" | "Update it at R4"; "Keep the scans" | 3e's declared list |

Question lengths (qlen.py): 914, 878, 597, 530 (on-stop), 459 (up-front, not recommended), 684, 431.

## 5. v13 changes needed before 3e's gated steps (drafted; nothing written into v13, b1/inputs or b1probes)

- **Every option:** the allow file with the 3b-17 row (A3_ALLOW set; a cont-list filing listed by 3e's first launch).
- **Q-155-107 option 1 or 2:** a dated text; admit rows for s12-function-kinds and 3a-38 through mk-admit-v13.py's new
  pinned block (a new admit list); the new D1 expected file at a new path.
- **Q-155-107 option 1:** a new dated B1REF list file (`ff2-arrow-destructured 1 3d reference`, `3e * manifest`), the
  config path `B1REF_LIST`, run-step-v13.sh L110's "written before commit 1" proof changed (owner-reserved), spec 2.6
  item 3 / N-33 / N-34, self-test 23* and 24* cases.
- **Q-155-108 option 1:** admit rows for 3a-10, 3a-21, 3a-41, s12-offset-key; the D1 EXPECT values.
- **Q-155-112 option 1:** a declared `--allow-prefix scripts/performance/tests/`.
- **Any change:** a new B1_LIST_SHA256 and MANIFEST; the stage lands before mk-tree and compile-1.
- **Q-155-110 (if the owner continues):** the per-commit owner route and a carry of 3e's a-c.
- **Unchanged:** DOCS_HOP_ONE_IDS="3c"; 3e already in B1REF_COMMIT_ORDER; deleted.txt empty.

## 6. Slips and departures

- Recorded late by lib dep (log line 10): the RB-19 verifier's five; the four lenses' own; the designer's and readers'
  the records lens found. Recorded as CORRECTION lines: the designer's line 5 (log line 16).
- **This fixer's own:** the FIX and SCANS lines (log lines 17-18) typed an approximate time and a wrong minute; DEPARTURE
  AL L22181 and CORRECTION log line 20. The START line's should-fix count for model-soundness (3, not 4) corrected in log
  line 15. Early read-only calls held `wc -l`/`sed` with an empty variable (read stdin, nothing written) and one
  `grep ... 2>&1 | head -5` into a read pipe. No `/dev/null`, process substitution, `| cat`, echo filler or `sed -i`.
- No config-v13.sh read; no environment value printed; no fetch.

## 7. Files written by this stage's fixer and closer

- `b1/notes/RB-20-running-stages-5f312600.txt`, `b1/notes/RB-20-notes-plan-0d638fb5.md` (0444, listed).
- `rb20/design-3e.md`, `SESSION-RESPONSE-rb20-draft.md`, `allow-prev-3e.draft.tsv`, `expected-snippets-3e-dev.draft.tsv`,
  `snippets-3e/*` (six new drafts and the three generated files), `work/design/gen_snippets3e.py`,
  `gen_dev_expected.py`, `node-answers-r2.tsv`, `work/pre-fix-rb20/*`, `work/fix/*`, `MANIFEST.sha256`.
- `b1/notes/RB-20-actions.log` (lines 7 onward), this report; the close's records follow (log).
- Not written: any repository file, `b1/inputs`, `b1probes`, `v13`, `ref`, `b1/c3d-g`.
