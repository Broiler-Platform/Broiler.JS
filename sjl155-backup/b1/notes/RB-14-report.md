# SJL-15.5 B-1 redo, stage RB-14: the paper design of commit 3c (function facts), fixer's and closer's report

Paper only, 2026-12-15. No build, run, gated step, launch, mk-tree, commit or branch move; no dotnet; node v22.23.5 and
`python3 -I -B` (3.13.18) only under `s155/rb14/work`; no v13 script but lib-v13.sh's functions (V13CHECK, HASHCHECK,
live, cont-check) and backup-v13.sh; no fetch (ls-remote only); config-v13.sh never read by hand. Paths are relative to
`sjl-rest2/s155/` unless they start with `/`. "Log line N" is a line of `b1/notes/RB-14-actions.log`.

## 0. Result

- **Design (final):** `rb14/design-3c.md`, 885 lines,
  `a7e2a1fa4b689facd7ae8d8bcefeeebf479cb47f2540d10c636ca836b9bba496`. The designer's text (`ef4790bb`) is kept unchanged
  under `rb14/work/pre-fix-rb14/` with the rest of the pre-fix package (35 files). Section 14 of the design lists every
  change.
- **Package manifest:** `rb14/MANIFEST.sha256`, 291 files,
  `c8f95bf9fde5055d54bffa078a08f411d39f3c213e47ad87ac498abfe7b9b612` (every file under `rb14` but itself, the test262
  extraction `work/t262/` and two bulk dumps whose sums are in `work/bulk-sums.sha256`).
- **Other package texts:** `rb14/SESSION-RESPONSE-rb14-draft.md` `022be4f9`; `rb14/allow-prev-3c.draft.tsv` `aaad611f`
  (two rows, unchanged but for the design reference); `rb14/snippets-3c/` 30 drafts (MANIFEST `c31092f5`), node's answers
  equal to the edition column on all 30.
- **Findings:** the blocking finding (two lenses, one defect) and all 13 should-fix findings are fixed; every nit is
  answered (section 2). Nothing owner-reserved was decided; the three owner questions are redrafted (section 4).
- **Batch, scan, backup and final state:** recorded in the log from the line after this report's listing (this report
  is listed in the batch, so it does not carry the batch's sum or the backup tip).

## 1. Re-entry and S-7 (log lines 16-20)

- State at re-entry matched the brief (17:32:14Z-17:32:24Z): v13 list `c67f0b3d`; gated.txt `none
  2026-12-15T13:11:49Z`; live empty; cont-check OK `45e9d393` (1257); worktree [sjl-15-5] = R3 `f711a2b0`, clean;
  broiler.js `18345e2b` and Broiler.VM `731c0afc`, porcelain 0; no dotnet or node; ls-remote: backup `f9975e7b`, main
  `18345e2b`, no sjl-15 ref.
- S-7: `running-stages.txt` read `none 2026-12-15T16:07:58Z` (`74a776a1`), cmp-equal to the designer's copy
  `b1/notes/RB-14-running-stages-74a776a1.txt`, which stands as this stage's S-7 copy (now 0444); then rewritten in
  place with one row, first column `RB-14` (`bfb775a2`).
- One slip of the closer before its first record (a read-only `2>&1`, 17:29:49Z-17:30:30Z) is logged as a late
  DEPARTURE (log line 20).

## 2. Findings and outcomes

Each finding was checked against the files it names (read only, at R3 by `git show`/`git grep`, and in the package)
before any edit. Full rows in design-3c.md section 14.

### 2.1 Model soundness

| # | Severity | Outcome |
|---|---|---|
| M-1 | blocking: a constructor-less class's instance fields are R3-sloppy | Fixed: verified (CreateClass L698-737, InitMembers CreateFunction L882-935, `IsStrictMode` writers); 3.1 item 2; scanner revision 3 rerun everywhere (counts equal the reviewers'); every new hit read by hand; drafts 3c-24..3c-26; R-3c-5 extended; Q-155-100, message, risk 4 |
| M-2 | should-fix: the mechanisms that follow the flag | Fixed: 3.1 item 3 (both directions); route changes of the gated direct-eval MOV inputs argued; drafts 3c-27 (arguments mapping), 3c-28 (Annex B) |
| M-3 | nit: the skip before `var arguments` | Answered: 3.2.2 (tested first); draft 3c-29 (DIAG) |
| M-4 | nit: the non-simple-list early error | Answered: 3.1 paragraph; draft 3c-30 |

### 2.2 Predictions

| # | Severity | Outcome |
|---|---|---|
| P-1 | blocking (same defect as M-1) | Fixed with M-1; reach restated in 3.1, 7.3, 8, 9 per input |
| P-2 | should-fix: Q-155-100's "no gated input holds" | Fixed: "observes", with held counts (26, 11, 115) |
| P-3 | should-fix: step a's `[open]` | Fixed: the reviewer's K records (MOV 115, FPEV 1 file, APEV/NSXA/PDIR 0; J and V included) |
| P-4 | should-fix: C# reach of steps b and c | Fixed: CompilerTests L3833-3850, Issue725 L228/L234, Issue749 L153, TaggedTemplateMemberTagTests L73-74, ClassFieldInitializerEvalSuperTests L52 and L61, each read |
| P-5 | nits (a)-(g) | Answered: citation, 60/4, 111,377 rows and 4,864 unparsed, the 14 refused, terser rows [inference], the reference's three takings, 7.2's `$REF` column [inference] |

### 2.3 Records

| # | Severity | Outcome |
|---|---|---|
| R-1 | should-fix: departures under-reported | Fixed: late DEPARTURE lines (log), SESSION-RESPONSE decision 15 names every slip, the lenses' own included |
| R-2 | should-fix: missing code-sites log trail, late starts, work before S-7 | Fixed: late line, CORRECTION, late DEPARTURE (log) |
| R-3 | should-fix: an absence tagged RECORDED | Fixed: [inference], citing re-plan 1.2 and records L1114, L1116 (the lens cited L1112) |
| R-4 | should-fix: Q-155-100's wording | Fixed with P-2 |
| R-5 | should-fix: FF6's `Kind` part; R-3c-3's "or the cleanup" | Fixed: R-3c-6 at 3e; R-3c-3 at 3d; [S] reading of the cell with its alternative |
| R-6..R-11 | nits | Answered: R-3c-1 cites 105a and is in Q-155-100's text; citations corrected; allow reference fixed; option notes; log form CORRECTION; step a scanned |

### 2.4 Feasibility

| # | Severity | Outcome |
|---|---|---|
| F-1 | should-fix: option 2 is no "list change" | Fixed: option 2 names the rule change, the extra runs, admit rows, list hash, self-test |
| F-2 | should-fix: no development-check plan | Fixed: design 7.4 |
| F-3 | should-fix: 3d's obligations | Fixed: 3.2.3, R-3c-8, SESSION-RESPONSE |
| F-4 | should-fix: Annex B arrow sites unnamed | Fixed: R-3c-7 |
| F-5 | should-fix: files per option | Fixed: 3.0, 11 |
| F-6..F-9 | nits | Answered: allow reference (F-6, with R-8), HasUseStrictDirective hits (F-7, with P-5(a)), DIAG wording in option 1 (F-8), 131a quoted in Q-155-101 (F-9) |

The fixer also corrected the drafts' header (it cited Q-155-99 for their step-d addition; now Q-155-100), shortened two
option labels to five words, and gave Q-155-101 a header within 12 characters.

## 3. Session points (recommendation first; alternative not taken)

1. 131a's "separate parameter environment" read as FF4. Not taken: FDI 19-20's parameter environment (if doubted, an
   owner answer read differently: ask).
2. FF6's `Kind` part placed as R-3c-6 at 3e; the cell not narrowed. Not taken: narrowing (owner's), `Kind` at 3c, 3d.
3. FF1 at both sites with the kept terms; the program's `IsStrict` from the one `ProgramNode` entry; the helper deleted.
   Not taken: `facts.IsStrict` alone; `model.Functions[0]`.
4. FF4's eval-code arm stays the compiler's. Not taken: the program's fact (reads the goal).
5. VisitBlock L98 reads the model's fact; L101's flag kept; the composition's skip tested first. Not taken: the proxy;
   fixing L101 (moves 3a-41).
6. Annex B arrow sites as R-3c-7 to 3e. Not taken: switching them at 3c.
7. FF6 where the facts are in hand; R-3c-3 to 3d. Not taken: facts into FastFunctionScope at 3c; 3e or the cleanup.
8. FF2: nothing to move; R-3c-4 to the cleanup. Not taken: switching NumericLocalAnalysis at 3c.
9. Files: five (options 1, 2), four (option 3). Not taken: FastFunctionScope.cs and the visitors; L98 at 3c under 3.
10. R-3c-1 kept, placed at 3d (105a). Not taken: correcting it at 3c.
11. No new B-1 probe. Not taken: twins of 3c-08/3c-10.
12. The allow draft's two rows, filed after the (xlv) check. Not taken: none (empty under options 2, 3).
13. Budgets: compile <=6, development <=3 (7.4), diag 0 unless Q-155-100 option 1, modules 0. Not taken: 3b's leftover.
14. The stage's slips accepted as late departures, no retake. Not taken: retaking the readers' or designer's work.
15. Scan shapes: rescanned, repeated at the gated paper check. Not taken: none.
16. Next stage's first cont batch: this log as it finally stands, the files of `b1/notes/RB-14-backup`, a dated copy of
    `b1/notes/plan.md` (after backup-v13.sh's line), the S-7 copy of the final running-stages.txt, and
    `s155/rb14-wf-output.md` if written (out of backups). Not taken: listing them now (they change after the batch).

## 4. Owner questions (texts in design-3c.md 12)

- **Q-155-99** (header `Q-155-99`; 712 characters; blocks 3c's candidate): "Model's declarations at 3c (Recommended)";
  "Arrows now, functions at 3d"; "FF4 wholly to 3d".
- **Q-155-100** (header `Q-155-100`; 871 characters; blocks the development checks): "Own diag run (Recommended)";
  "Make them step-d inputs"; "Record only".
- **Q-155-101** (header `Q-155-101`; 666 characters with placeholders; contingent, only at a timing-only step-c stop):
  "Host timing, continue (Recommended)"; "Host timing, 3c to 3g"; "Measure first"; the both-failed form with "Measure
  first (Recommended)", "Retake step c once", "Hold 3c".
- NEXT_Q stays Q-155-99 until asked; after them the next new number is Q-155-102.

## 5. v13 changes needed before 3c's gated steps

None under the recommended answers (3c over R3 by one docs-only hop; 3c in B1REF_COMMIT_ORDER; A3_PREV `b1/c3b-r`; the
allow file is a per-commit input). Q-155-100 option 2 would need a rule change (89a/94a and the RB-4-HELD check), a
reference run and a 3b step-d run for the drafts, admit rows with a dated text, a new list hash and a self-test. Nothing
was written into `b1/inputs`, `b1probes` or `v13`.

## 6. Files written by this stage's closer

- `rb14/design-3c.md`, `rb14/SESSION-RESPONSE-rb14-draft.md`, `rb14/allow-prev-3c.draft.tsv`, `rb14/snippets-3c/` (30
  drafts), `rb14/MANIFEST.sha256`, `rb14/work/bulk-sums.sha256`, `rb14/work/pre-fix-rb14/`, and under `rb14/work/design/`
  `scan3c-design.js` (revision 3), `scan-out-r3/`, `gen_snippets3c.py` and `gen_allow3c.py` (revision 2),
  `snippets-3c-run/`, `node-answers.tsv`.
- `b1/notes/RB-14-actions.log` (the closer's lines from line 16); this report; at the close a log snapshot, the in-stage
  running-stages copy, a dated copy of `b1/notes/plan.md`, and `b1/notes/RB-14-backup/` (message, file list, staged
  sums, hygiene and push records); `running-stages.txt` (the RB-14 row, then none).
