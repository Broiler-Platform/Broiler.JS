# SESSION-RESPONSE (DRAFT), stage RB-14 of the SJL-15.5 B-1 redo: commit 3c (function facts)

**Written 2026-12-15 by the designer from 16:40:03Z to 17:04:42Z and revised by RB-14's fixer after the four review
lenses (from 17:32:41Z; the RB-14 log's stamps, date -u), paper only, after SJL-15.5's 3a and 3b runs were seen; a
draft, not accepted** (an independent verifier follows). It proposes the session decisions RB-14's design package needs,
each with its recommendation and the alternative not taken, drafts in full the owner questions the design raises
(Q-155-99, Q-155-100; Q-155-101 contingent), and reports what bears on other stages. It records nothing and asks nothing.
Nothing was built; no dotnet, `run.sh`, gated script or gate lock ran; no repository working file was changed (read-only
`git show`, `git grep`, `git rev-parse`, `git diff --stat`, `git ls-files`, `git ls-tree` at Broiler.JS R3 `f711a2b0`,
`18345e2b`, `159fd811` and the backup history); node v22.23.5 and `python3 -I -B` (3.13.18) ran only under `rb14/work/`.
Nothing was written into `s155/b1/inputs`, `s155/b1probes` or `s155/v13`. Outside `rb14/` this stage wrote its log lines
in `s155/b1/notes/RB-14-actions.log`, the running-stages rows and their copies, the cont batch, the backup records and its
report. No model identifier and no e-mail address appears in any package file; the message draft carries a placeholder
where the trailers go.

## The package

All paths under `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb14/` (sums in `MANIFEST.sha256`).

| File | What it is |
|---|---|
| `design-3c.md` | 3c's design in design-3b's section form: what binds, rows taken and left, the change per row with R3's sites (files per Q-155-99 option), rulings carried, residuals (R-3c-1..8), step c, draft snippets, development checks (7.4), probes, predictions a-e, allow draft, message draft, Q-155-99/-100/-101, risks, changes at review (14) |
| `snippets-3c/` | 30 DRAFT snippets (no step input; 23 by the designer, 7 added after review), `expected.tsv`, `expected-rows.tsv`, `MANIFEST.sha256` (the 30 `.js`) |
| `allow-prev-3c.draft.tsv` | the allow draft under 98a against 3b: two rows (V010-FF4, `ff4/0002`), admitted L2258, L2148; design reference "3.2, 9 (step d) and 10" |
| `work/design/` | `gen_snippets3c.py` (revision 2), `gen_allow3c.py` (revision 2), `run-node.js` (byte-equal to RB-2c's, `25545466`), `node-answers.tsv`, `scan3c-design.js` (revision 3) with `scan-out-r3/` (revision 2's `scan-out/` kept), `dump_vectors.py` and `vectors-R3-scripts.tsv`, `cross_ci.py`; `snippets-3c-run/` (the copy node ran; its `.js` byte-equal to the package's) |
| `work/read-*` | the three readers' scratch (their oracles, scans and copies), kept as they wrote them |
| `work/review-*` | the four review lenses' scratch, kept as they wrote them; `review-predictions/pop/` (two bulk JSONL dumps, 309 MB) is outside the manifest, its sums in `work/bulk-sums.sha256` |
| `work/pre-fix-rb14/` | the designer's texts and generators as they stood before the fix (35 files) |
| `work/t262/` | the pinned test262 tar's extraction (tests reader); outside the manifest |

## Session decisions [S] (recommended first; alternatives not taken recorded)

1. **Labelling.** `design-3c.md` is the first text of 3c [inference: no 3c text is shown ever to have been written,
   re-plan 1.2's INFERENCE row], dated 2026-12-15, written after 3a's and 3b's runs were seen, revised after review
   (section 14). *Not taken:* calling the absence RECORDED.
2. **131a's "separate parameter environment"** is read as FF4 (the separate variable environment), by Q-155-95's own
   option wording. *Not taken:* the parameter environment of FDI steps 19-20 (no row names it). If the session doubts
   the reading, it is an owner answer read differently: ask.
3. **FF6's `Kind` part** is placed in the series as R-3c-6 at 3e (with CI-11's site and 3a's files); 131a's
   "async/generator kind" is not read as narrowing FF6's cell. *Not taken:* narrowing the cell (an owner answer read
   differently: ask); `Kind` at 3c; R-3c-6 at 3d.
4. **FF1** at both sites, the program keeping `isModuleCompilation || forcedStrict ||` ((lxxiii)(2)) and a function its
   inherited term; the program's `IsStrict` taken from the one `ProgramNode` entry in `MapFunctionFacts`;
   `HasUseStrictDirective`, its literal test and CI-25's forward-reference comment deleted. The corrections are those of
   design 3.1: parenthesised directives, and functions in R3's three sloppy class-code places (computed keys, static
   fields, a constructor-less class's instance fields), with every mechanism that follows the flag. *Not taken:*
   `facts.IsStrict` alone at the function site (goal-dependent under 114a-M4); `model.Functions[0]` by position.
5. **FF4's eval-code arm** stays the compiler's `isDirectEvalCompilation && IsStrictMode` (now fed by the model's
   strictness through `isStrictProgram`). *Not taken:* the program's fact (reads the goal; CI-1).
6. **VisitBlock L98** reads `HasSeparateVariableEnvironment`; **L101's lexical flag kept** (R-3a-7 to 3e); the
   composition's skip is tested first in the hoisting loop. *Not taken:* keeping the proxy; fixing the flag (moves
   `3a-41`, a 94a stop).
7. **FastCompiler L731-737, L838-843** (Annex B arrow sites) recorded as R-3c-7 for 3e with AB1's rest. *Not taken:*
   switching them at 3c (no gated input reads the difference; AFNX 0).
8. **FF6** at the sites with the facts in hand (CreateFunction, the four FastCompiler block-function sites,
   `HoldsFrameBindings`, `TryPlanScalarReplacement` through its caller); FastFunctionScope's constructor, the four
   statement visitors and `NumericLoopPlanner` left as R-3c-3 for 3d. *Not taken:* passing the facts to
   FastFunctionScope at 3c (two more files, a constructor signature); R-3c-3 at 3e or "the cleanup".
9. **FF2**: nothing to move; `NumericLocalAnalysis`'s parameter walk recorded as R-3c-4 for the cleanup (no table cell
   names it). *Not taken:* switching it at 3c.
10. **Files declared**: five under Q-155-99 options 1 and 2; four under option 3 (VisitBlock's L98 goes with FF4 to 3d).
    *Not taken:* FastFunctionScope.cs and the statement visitors (decision 8); keeping L98 at 3c under option 3.
11. **R-3c-1** (an arrow with one environment keeps R3's fresh body binding; `ff2-arrow-destructured` stays `undefined`,
    read against the reference by 105a, recorded as "a base-engine residual ... for later work", records L975) placed at
    3d. *Not taken:* correcting it at 3c (a 105a stop and a DE2 change).
12. **No new B-1 probe** (design 8). *Not taken:* twins of `3c-08`/`3c-10` (each DIFFs at the reference).
13. **The allow draft**: two rows; empty under Q-155-99's options 2 or 3. Filed by the gated stage after its (xlv)
    key-form check, without the comment lines, as `b1/c3a-r/allow-prev.txt` was.
14. **Budgets** ((lxxiii)(4)): compile up to six, development up to three (D1/D2 as design 7.4: `snippets-d-82` with
    3b's expected file `43e835d5` unchanged, `b1probes-86` with 105a's five options and `--commit-id 3c`), diag 0 unless
    Q-155-100 option 1 grants one run, modules 0. *Not taken:* carrying 3b's leftover ((xlix) precedent).
15. **Departures of this stage**, all read-only, none writing anything a result depends on, each logged in the RB-14 log
    (late lines where they were found by review): the rows-and-model reader's 13 `/dev/null` and 6 `2>&1` forms
    (16:17:02Z-16:23:49Z); the code-sites reader's 7 `/dev/null` forms (16:17:18Z-16:25:39Z), its unlogged work and its
    `nul.txt` (a `/dev/null` stand-in written and removed under its scratch folder); the tests-and-moves reader's 3
    `/dev/null`, 7 `2>&1` and one process substitution at 16:31:24Z (16:25:43Z-16:34:14Z); the designer's 3 `/dev/null`
    forms (16:40:46Z, 16:46:46Z, 16:48:54Z) and its process substitution at 16:53:57Z (logged at once); the readers'
    work before the S-7 copy (running-stages read 'none' throughout); the late 'start' stamps of two readers; the lenses' own
    disclosed slips (the predictions lens: one read-only process substitution `<(true)`, logged in its
    `work/review-predictions/review-actions.log`; the feasibility lens: several read-only `2>&1` forms and one `python3 -I
    -B -c` run with its working directory `rb14/` instead of `rb14/work/`); the closer's one `2>&1`
    (17:29:49Z-17:30:30Z). Recommended: accept them as late departures, no retake, as (lxix)(4), (lxxi)(4)
    and (lxxii)(4) did. *Not taken:* retaking the readers' or the designer's work.
16. **Scan shapes** ((lxxiii)(7)): the design-stage rescan (design 5.4, revision 3) finds no input holding a CI shape and
    a 3c class; the gated stage's paper check repeats it against the candidate's diff.

## Owner questions drafted (from NEXT_Q Q-155-99; texts in design-3c.md 12)

- **Q-155-99** (header `Q-155-99`; blocks the candidate): how 3c builds reading (t)'s names, since the bridge's hoisting
  list omits them for non-arrow functions. Options: "Model's declarations at 3c (Recommended)"; "Arrows now, functions
  at 3d"; "FF4 wholly to 3d" (the split 131a did not choose, re-offered because the premise changed).
- **Q-155-100** (header `Q-155-100`; blocks the development checks): FF1's and FF4's predicted corrections that no gated
  input observes, though gated inputs hold such functions. Options: "Own diag run (Recommended)" (one run of the 30
  drafts on the candidate in 128a's form); "Make them step-d inputs" (a rule change against 89a/94a and the RB-4-HELD
  check, extra reference and 3b runs, admit rows, a list hash and a self-test); "Record only".
- **Q-155-101** (header `Q-155-101`; contingent, asked only at a timing-only step-c stop): "Host timing, continue
  (Recommended)", "Host timing, 3c to 3g", "Measure first"; the both-failed form separately.

After these, the next new number is Q-155-102.

## v13 changes needed before 3c's gated steps

None under the recommended answers: 3c stands over R3 by one docs-only hop (`DOCS_HOP_ONE_IDS="3c"`); 3c is in
B1REF_COMMIT_ORDER; A3_PREV is `b1/c3b-r`; the allow file is a per-commit input under 98a, not a list change. Under
Q-155-99 options 2 or 3 the allow file is empty (no v13 change). Q-155-100 option 1 needs no list change, only an
owner-granted diag run in 128a's form. Q-155-100 option 2 is **not** a list change alone: it departs from 89a/94a's
"hashed before RB-4" and from the step-start check (spec L723-743, N-30 L1611; RB-4's first HELD,
`b1/logs-v13/gate.log` L10), and needs a reference run and a 3b step-d run for the drafts, admit rows through mk-admit
with a dated text, a new list hash and a self-test. No B-1 probe change is proposed.

## What bears on other stages

- **3d**: R-3c-1 (arrows' one environment; 105a's stop on `ff2-arrow-destructured`); R-3c-3 (FF6 at FastFunctionScope,
  the statement visitors and NumericLoopPlanner); under Q-155-99 option 1, **R-3c-8**: once 3d reads `Scope.Declarations`
  in place of `HoistingScope`, the bridge's parameter-name filter no longer screens the list, so 3d must reproduce "no
  binding of its own" for single-environment non-arrow functions, keep skipping for non-arrow functions the names 3c's
  composition makes, and settle R-3c-1 under 105a; under options 2 or 3, FF4's non-arrow part with V010 and `ff4/0002`.
- **3e**: R-3a-7 (L101's lexical flag, `3a-41`); R-3c-7 (the Annex B arrow sites); R-3c-6 (FF6's `Kind` part with
  CI-11's site); `3a-48`/`3a-49` (a body eval's `var` under parameter expressions, `1:1` against node's `2:1`, FF5/RS2's
  matter).
- **3g**: CI-1/CI-2 still carried (no 3x commit reads the goal so far).
- **The records commit R4**: name FF1's corrections (parenthesised directives; the three class-code places and the
  mechanisms that follow the flag) and FF4's corrections at keys other than V010's in 3c's cut-over note.
- **Re-plan corrections** (c1169db4, 3.1 and 3.3): the bridge's parameter-name filter (BridgeScopes L237-248)
  contradicts "DE2's names ... where the lowering reads them"; FF2's "nothing left" misses NumericLocalAnalysis L356,
  L573-582 (a policy); 3.1's "`HasSeparateVariableEnvironment` in place of the proxy" leaves the Annex B arrow sites to
  3e as R-3c-7, which 3.3's 3e scope does not list; the nearest snippets include `3a-48`, `3a-49`, `3a-41` (all
  predicted unmoved).
