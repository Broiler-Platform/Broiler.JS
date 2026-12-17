# SJL-15.5 B-1 redo, stage RB-29: the paper design of commit 3g (rows RS1's TryResolveBinding half and FC1), fixer's and closer's report

Paper only, 2026-12-17. No build, run, gated step, launch, mk-tree, commit or branch move; no dotnet; node and
`python3 -I -B` only under `s155/rb29/work` (the fixer ran only `qlen.py` and the name scan); no v13 script but
lib-v13.sh's functions (V13CHECK, HASHCHECK, live, cont-check, dep) and backup-v13.sh; no fetch (ls-remote only);
config-v13.sh never read by hand (hashed only, by the v13 list's `sha256sum -c`). Paths are relative to `sjl-rest2/s155/`
unless they start with `/`. "Log line N" is a line of `b1/notes/RB-29-actions.log`; "AL Ln" a line of
`b1/notes/actions-v13.log`.

## 0. Result

- **Design (fixed):** `rb29/design-3g.md`, 995 lines,
  `1226563bfebce44d84919754236294b1c1a573e74412a68ad82b2ffd0fc08670`. The designer's text `a056deff` is kept as
  `rb29/work/pre-fix-rb29/design-3g.md`. Section 14 holds the 27 review findings and their outcomes.
- **Package MANIFEST:** `rb29/MANIFEST.sha256`
  `ad410897f745f7e6d86b1af64df743033a81b8c671ac640fa6dc7183900da949`, 37 entries (every file under rb29 but itself),
  `sha256sum -c` clean. SESSION-RESPONSE `e3100776`; allow draft unchanged `f79cd780` (header only); `qlen.txt`
  `f80c14d7`.
- **Findings:** 3 blocking, 11 should-fix and 13 nits from four lenses; all blocking and should-fix findings hold and
  are fixed, recorded or drafted as an owner question; every nit is answered (design 14).
- **Predictions after the fixes:** unchanged. No move against 3f at any gated step (a `f3242ad8`, b `11ca1730`, c
  `94df923a`, d `8537cb72` with note 197, e-eval-neg `5321421e`, e-annexb-neg `b4c9c12e`, e-class-neg `da520194`); the 29
  instrument rows Passed (SyntheticBindingsAreExcluded's Outer now traced as Over -> Exact, an unasserted count).
- **Owner questions:** Q-155-124 to Q-155-128 drafted (Q-155-128 new at review); nothing asked. NEXT_Q **Q-155-129**;
  Q-155-106 reserved.
- **v13 changes needed before 3g's gated steps:** none under the recommended answers.
- **Budgets for 3g's candidate stage** (ruling (xcviii)): compile <=6, development <=3, diag 0 (one only if Q-155-126 is
  granted), modules 0.

## 1. Re-entry, S-7, late departures and the first cont batch (log lines 12-18)

- Log line 12 START 2026-12-17T15:30:14Z; line 13 RE-ENTRY: every brief value matched (running-stages `ba3eaa74` none
  14:15:08Z; gated.txt none 14:08:23Z; launch-events 377; actions-v13.log 41977; cont list `a2c636ec` 10248; v13 list
  `a325089e`, MANIFEST `a14f1e78`, lib `b2ef6fe9`; o3f HEAD clean; backup tip `dd123aa5`; bundle `939bcd17`).
- Line 14: the S-7 copy `b1/notes/RB-29-running-stages-ba3eaa74.txt` and the dated plan copy
  `b1/notes/RB-29-notes-plan-2a259551.md` (0444, cmp-equal).
- Line 15: **late DEPARTUREs by lib dep before the first batch**, AL L41983-L42009 (18 V13CHECK, 9 DEPARTURE): L41985 the
  RB-28 gated verifier's slips (rb28-wf-output.md gverify.problems; the part A verifier's five are already at AL L41440,
  not repeated); L41988 the RB-29 designer (its stage-log lines 3, 4, 10 and two transcript finds); L41991, L41994,
  L41997 the three readers; L42000, L42003, L42006, L42009 the four lenses.
- Line 16: **the first cont batch** 2026-12-17T15:31:36Z ((xcviii) SI-1), cont L10504-L10509:
  `b1/notes/RB-28-report-B.md` `07d830e0` and `b1/notes/RB-28-actions.log` `0e80a2c9` (0 at-signs each, so into backups
  as themselves), the dated plan copy, the S-7 copy, and `rb28-wf-output.md` `b92cbc38` (6 at-signs; out of backups);
  after: cont list `ebd17c31` 10253, HASHCHECK 5 of 5 OK (AL L42019-L42031).
- Lines 17-18: running-stages.txt rewritten to the RB-29 row (`efc7adb4`) after a cmp against the listed S-7 copy.

## 2. Findings and outcomes (full rows in design-3g.md 14)

- **Blocking.** (1) R-3b-4 (c) as drafted retyped `programAnnexBAliasNames`, which VisitProgram L285-301 (undeclared)
  walks in source order: fixed with a separate `HashSet<StringSpan>` beside the unchanged array (files stay four).
  (2) `this` is an `AstIdentifier` free to FreeNameScan and no name to the model: listed as I11; the fixer found its arrow
  half moves the deferral count **away** from its safe side; 9.2 corrected. (3) 142a's and 146a's items were sent past
  the 3x series by the session: **Q-155-128** drafted.
- **Should-fix.** Class element keys and inner names (I12); the renamed `const`/`using` loop head (A1, away; R-3g-7);
  the effect column re-tagged as predicted, not run; 17's revised texts recorded lost; R-3e-6 and R-3e-5 (2) grouped with
  R-3d-4 under Q-155-124; Q-155-125 states the field-5 reading and the order; the run inventory corrected; transcript
  slips and the RB-28 verifiers' slips recorded late (AL L41985-L42009); Q-155-126's run form named (a filtered
  `dotnet test`, counted as diag); Q-155-125 option 2 reworded as a design revision.
- **Nits.** All answered (R-3g-4's open shape, I6's label, class 8, the timed tests, "12 takings (9 commits)", the
  parallelization basis, R-3e-5 (1)'s wording, c6's SI-4 labels and R-3e-8, 150a, the allow-file reason, the reader
  tags, item B's citation, option 3's 83a part, 5.3's three mechanical points).

## 3. Session points (recommendation first; alternative not taken)

1. Scope: RS1's half and FC1's cell in the two instruments plus R-3b-4 (a), (c), one commit, four files. *Alt:* R-3b-4
   as its own commit (a v13 change).
2. RS1 field 5: the model's kind decides which free names hold a binding; the binding stays `TryResolveBinding` (stated
   in Q-155-125). *Alt:* a declaration-to-cell map (4-9's storage).
3. "Resolve(BindingIdentifier)" read as the free names' Resolve(Identifier) answers. *Alt:* the literal reading.
4. The copy unconditional and never throwing. *Alt:* copy only under a switch, or throw on an order break.
5. Global vs Inherited from the model's answers (InheritedNames). *Alt:* the eval flag or `FunctionKind.EvalCode`.
6. R-3b-4: (a) offset dictionary, (b) a statement, (c) the alias set beside the ordered array. *Alt:* record only; or a
   fifth file iterating the set.
7. Carried items placed (design 5.1): 33 and 38 taken; the lost texts (with 17's revised texts) recorded lost; item B's
   statement drafted; R-3e-8 and R-3e-9's family to Q-155-128; R-3d-4's group to Q-155-124. *Alt:* the R-3e-9 fix at 3g.
8. CI-1/CI-2: ask Q-155-124 now. *Alt:* hold to 3g's close.
9. 131a and the instrument counts: ask Q-155-125 before the candidate. *Alt:* the session reads them as outside 131a.
10. One diag run of the three classes: ask Q-155-126 before the candidate. *Alt:* no run.
11. Step c: no leniency; Q-155-127 in the on-stop form. *Alt:* the up-front form.
12. Allow file: `A3_ALLOW` unset (3d's case). *Alt:* file the header-only copy.
13. Budgets: compile <=6, dev <=3, diag 0, modules 0. *Alt:* none (beyond is the owner's).
14. Files left unchanged: FreeNameScan.cs, DeferredBody.cs L40-43, VisitProgram.cs. *Alt:* reword DeferredBody now.
15. 142a/146a items: ask Q-155-128 now. *Alt:* the session records them for R4 itself.
16. Departures: accept the late and own DEPARTUREs (AL L41985-L42009, L42034) with no retake. *Alt:* a retake.

## 4. Owner questions (texts in design-3g.md 12; nothing asked)

| Id | Header | Ask when | Blocks | Recommended |
|---|---|---|---|---|
| Q-155-124 | Goal fix | now | 3g's close, R4's wording | "After 3x, recorded (Recommended)" |
| Q-155-125 | 3g counts | before candidate | 3g's mk-tree | "List them, no stop (Recommended)" |
| Q-155-126 | 3g diag | before candidate | 3g's first gated step (option 1) | "Grant one test run (Recommended)" |
| Q-155-127 | 3g step c | on stop (contingent) | 3g's step d | "Host timing, continue (Recommended)" |
| Q-155-128 | 3e leftovers | now (with Q-155-124) | 3g's close, R4's wording; option 2 mk-tree | "Named later home (Recommended)" |

Counts by `qlen.py` (`qlen.txt` `f80c14d7`): 742, 972, 651, 660 (up-front 447), 622 characters; headers 8, 9, 7, 9, 12;
every label 5 words or fewer.

## 5. v13 changes needed before 3g's gated steps (drafted; nothing written into v13, b1/inputs or b1probes)

None under the recommended answers: no admit row, no snippet, no B-1 probe, no B1REF change (3g is in
`B1REF_COMMIT_ORDER`; `b1ref-ext-check 3g`), no docs hop, `A3_ALLOW` unset. Contingent and never decided: Q-155-127
options 1-2 (a 3g stepc_owner row by `stepc_owner_row`, a dated text, a new list and MANIFEST, self-test cases, and a
carry of 3g's a-c); Q-155-125 option 3 (a step-c input and a test file outside the folder); Q-155-128 option 2 (a fifth
file, no v13 change by itself unless a probe is added). After 3g: the re-plan 5.3 change (with design 5.3's three
mechanical points).

## 6. Slips and departures

- Recorded late by lib dep (log line 15): the RB-28 gated verifier's, the RB-29 designer's, readers' and lenses' slips.
- Own (AL L42034, pair L42032-L42033): reads without a prior `test -e` (all paths existed), and one print of lib-v13.sh
  L40-L46 (script text naming variables; no value). Nothing written by them. Further own slips after this report, if
  any, are in the log lines after it.

## 7. Files written by this stage's fixer and closer (before this report)

`b1/notes/RB-29-running-stages-ba3eaa74.txt`, `b1/notes/RB-29-notes-plan-2a259551.md`, `rb29/work/pre-fix-rb29/` (8
copies), `rb29/design-3g.md`, `rb29/SESSION-RESPONSE-rb29-draft.md`, `rb29/work/design/qlen.txt`, `rb29/MANIFEST.sha256`,
this report, the log lines 12 on, the cont list's first batch and actions-v13.log's lines L41978 on; and
`sjl-rest2/running-stages.txt` (the RB-29 row). Then, by log lines after this report: a log snapshot, `rb29/work/close/`
(the name scan and the batch list), the close batch, `b1/notes/RB-29-backup/`, the close S-7 copy, the backup push and
running-stages `none`.
