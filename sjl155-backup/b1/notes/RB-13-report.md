# SJL-15.5 B-1 redo, stage RB-13: the B-1c2b re-plan (3c-3g), closer's report

Paper only, 2026-12-15. No build, run, gated step, launch, mk-tree, commit or branch move; no dotnet or node; no v13
script but lib-v13.sh's functions (V13CHECK, HASHCHECK, live, cont-check) and backup-v13.sh; no fetch (ls-remote
only); config-v13.sh never read by hand. Paths are relative to `sjl-rest2/s155/` unless they start with `/`. "Log line
N" is a line of `b1/notes/RB-13-actions.log`; "actions L" a line of `b1/notes/actions-v13.log`.

## 0. Result

- **Re-plan (final):** `rb13/replan-b1c2b-2026-12-15.md`, 808 lines,
  `c1169db4fcc05bbfd896f4f5e93026920e23357ccfbdf2096ac359bd33ffe8ca`. The drafter's text is kept unchanged as
  `rb13/replan-b1c2b-2026-12-15.drafter-1012cbae.md` (0444, `1012cbae`). Section 10 of the re-plan lists what changed.
- **Every finding held** and is closed: evidence 9 should-fix and 4 nits, feasibility 5 should-fix and 2 nits,
  questions 9 should-fix and 4 nits; no blocking finding (section 2).
- **Owner questions:** Q-155-95 (the split), Q-155-96 (reading (s) against field 5) and Q-155-98 (when the later
  stages are planned) are to be asked. Q-155-97 (records commits) is now a **contingent** draft, asked only if the
  session declines records placement A, which is a session point (section 4 of the re-plan). Once asked, the next new
  number is **Q-155-99**. Q-155-78, -81 and -84 stay drafted and unasked; none bears on 3c-3g (each is scoped to 3a,
  which is committed; Q-155-84's subject lives on as CI-14 at 3e).
- **Session items:** section 3, each with its recommendation first and the alternative not taken.
- **Batch, backup and final state:** recorded in the log from the batch line on (this report is listed in that batch,
  so it does not carry the batch's own sum or the backup tip).

## 1. Re-entry and S-7 (log lines 2-5)

- State at re-entry matched the brief (15:58:22Z-15:58:24Z): v13 list `c67f0b3d` (26 OK); gated.txt `none
  2026-12-15T13:11:49Z`; live empty; cont-check OK `ab6f2133` (1241); worktree [sjl-15-5] = R3 `f711a2b0`, clean;
  broiler.js `18345e2b` and Broiler.VM `731c0afc`, porcelain 0; no dotnet or node; ls-remote: backup `1108c01b`, main
  `18345e2b`, no sjl-15 ref.
- S-7 first: `running-stages.txt` `16b1b197` copied to `b1/notes/RB-13-running-stages-16b1b197.txt` (0444,
  cmp-equal) at 15:58:38Z, then rewritten in place in table form with one row, first column `RB-13` (`6645d4b0`).
- (lxxii)(8)'s dated copy: `b1/notes/plan.md` `44470323` to `b1/notes/RB-13-notes-plan-44470323.md` (0444).

## 2. Findings and outcomes

Each finding was checked against the files it names, read only (log line 6). "Fixed" means the re-plan or a drafted
question was changed as the finding asks; the section named is the re-plan's.

### 2.1 Evidence lens

| # | Severity | Finding | Outcome |
|---|---|---|---|
| E-1 | should-fix | Step d reads b1probes-86 (86 probes), not "79 probes" | Fixed: short names, 1.1, 3.1, 5.1 (records L957, L965; c3b-r/d/env.txt L10, L19) |
| E-2 | should-fix | Q-155-97's Seen and section 4 misstate 87a's cadence | Fixed: section 4 states the cadence from the first-parent log (none after 1 or 1a; R1, R2 by 87a; R3 by (lxix)/(lxx)/130a). Re-read as asked: with no recorded cadence for 3c-3g, placement A is a session point, so Q-155-97 became contingent |
| E-3 | should-fix | R-3a-7 cited as tying FF3 to AB1's rest | Fixed: 3.7(a) keeps R-3a-4 alone; 3.1 and Q-155-95 option 1 say the recommended split also splits R-3a-7 (3c states its reach, 3e closes it; INFERENCE) |
| E-4 | should-fix | CI-11, CI-12, CI-13 get no commit | Fixed: 3.3 assigns CI-11 and CI-12 to 3e, CI-13 to the commit that changes the name test or boundary checks (else 3e), and a rescan of all four shapes at each 3x paper check |
| E-5 | should-fix | K5 missing from 3e's expected moves | Fixed: 3.3 adds K5 (corr L17; predeclared.md K5) and the `(eval)(...)` trace |
| E-6 | should-fix | Reading (t)'s FF4/DE2/FF2 composition not addressed | Fixed: 2.1 quotes (t); 3.1 builds the composition at 3c from DE2's names as the lowering reads them then (bridge-filled `HoistingScope`), 3d moves that read; FF4-at-3d offered as Q-155-95 option 3 and 3.7(c) |
| E-7 | should-fix | CI-1/CI-2 at 3c uses the reading of 118a recorded as not taken; `isModuleCompilation` is `options.IsModule` | Fixed: 3.1 applies the recorded narrow reading (CI L50-75): FF1 keeps `isModuleCompilation \|\| forcedStrict \|\|`, names L147 and L205-207, so CI-1/CI-2 stay carried; a wider reading is an owner question; 3.5 drafts one at 3g's design if no 3x commit reads the goal |
| E-8 | should-fix | "B-1c2b texts lost" labelled RECORDED; "drafted" | Fixed: 1.2 row 1 relabelled INFERENCE (a pending task whose condition was not met, extract L176-181, records L855); 1.1 row 1 says "to be drafted (pending)" |
| E-9 | should-fix | CI-25's Execute lists (and jump fallbacks) moved outside the 3x series without saying so | Fixed: 3.3 and 3.6 quote the recorded placements and mark any re-placement outside the series as a new session reading, ruled when the recorded placement fails; shown beside Q-155-96 |
| E-10 | nit | A3_PREV for 3c cited to records L1109 and the index | Fixed: v13fix10-wf-output.md L125, L234; rb12-wf-output.md L143; L1109 kept for 3b's retake |
| E-11 | nit | Nine citation line numbers off | Fixed all nine (extract L180-181 and L184; design-3b L90-93; spec L306-307, L1634; SharedLibraries L5044-L5070; 117a amendment L735; amendment L236; L1116's "Next:" sentence; DeferralPopulationTests.cs L34). The closer also found CI-25's own lines to be L525-533 (FF1's forward reference L527-528; the reviewer's "L532-535" is off too) and K1/K14 at predeclared.md L177/L190, and corrected those |
| E-12 | nit | Lost-text evidence cites the rebuild index | Fixed: loss-inventory.md L73-77 for design-3b-rev.md; (xlix) records L1042 for budgets not carrying; 1.2 notes that the index's "after the loss" column is not a record |
| E-13 | nit | SC2's with/class-body kinds already read; CI-16 quoted in half; (s)'s alternative not offered | Fixed: 3.2 (Resolutions.cs L174, ModelFacts.cs L194-202), CI-16's full placement, 3.7(f) |

### 2.2 Feasibility lens

| # | Severity | Finding | Outcome |
|---|---|---|---|
| F-1 | should-fix | Step-c fail-then-pass rate (2 of 8) not given; owner stops likely | Fixed: 1.1 (READ, the eight check-step lines), 3.1, 3.2, 5.1, open point 13 and Q-155-95's Seen. Chosen: each gated stage's paper check pre-drafts the 35c/73a stop question (session item SI-5); asking now is the alternative not taken |
| F-2 | should-fix | CI-1/CI-2 at 3c reads 118a differently; marked not owner-reserved | Fixed with E-7 |
| F-3 | should-fix | Q-155-95's cost does not match 3a's and 3b's record | Fixed: 5.1 "What a commit cost so far" and Q-155-95 option 1 (two gated stages, about 5 h, one admission fix, 2-4 questions when a stop needs admission); "no v13 change" narrowed to the order and the docs-only allowance |
| F-4 | should-fix | Extending B1REF_COMMIT_ORDER is a config change needing an owner question | Fixed: 5.3 (spec L151-155; (lxxii)(1)), section 4 row A, Q-155-98 option 1 names both owner-reserved v13 changes commit 4 needs |
| F-5 | should-fix | The next stage omits (lxxii)(8)'s first cont batch | Fixed in this close: the batch lists v13-fix10-actions.log `cb57596c`, the seven v13-fix10-backup records, the dated copy of b1/notes/plan.md `44470323`, the S-7 copy `16b1b197` and v13fix10-wf-output.md `22becb07` (out of backups) |
| F-6 | nit | (xlv) key-form check placed at design | Fixed: 5.1 keeps the allow draft at design and runs the (xlv) check against the candidate in the gated stage's paper check |
| F-7 | nit | NOT_MADE_IDS needed for an unused id | Fixed: 3.7(d) (a records note suffices; a NOT_MADE_IDS entry would be optional and a config edit) |

### 2.3 Questions lens

| # | Severity | Finding | Outcome |
|---|---|---|---|
| Q-1 | should-fix | Q-155-97 both asked and ruled | Fixed: one route. The session rules placement A (not owner-reserved: (lxxi) is a session ruling and no record sets 3c-3g's cadence); the owner is told in Q-155-95's Seen; Q-155-97 is kept as a contingent draft for the case where the session declines A |
| Q-2 | should-fix | Q-155-97's Seen overstates the precedent | Fixed (as E-2), in section 4 and in Q-155-97's Seen and option 2 |
| Q-3 | should-fix | Q-155-97 option 1 hides a later owner question; option 3 has no cost | Fixed: option 1 names the allowance over R4 (extends 130a, asked then) and R3's note uncorrected until R4; option 3 gives its cost |
| Q-4 | should-fix | Q-155-96 misstates EE2 and MR1; omits that (s) is the session's reading | Fixed: "DE3, LB1, PN1 and EE1 at 1 and 2; EE2 at 1; MR1 at 1 and 7; MR2 at 7; RS4 none"; (s) stated as the session's reading (12-06 L44-47, L53); 2.1 cites SharedLibraries.md L5040 as the basis |
| Q-5 | should-fix | Q-155-96 may be answered by practice | Answered with route (a): kept, with the practice in its Seen (design-1-1c L124; design-2 L24, L33-36) and "Option 1 confirms that practice"; reason in 2.1: two residue placements read part of (s) and CI-25 differently after runs were seen |
| Q-6 | should-fix | "owner question at any ... designed move" contradicts 98a | Fixed: Q-155-95 option 1 and 5.1 (listed, admitted, predicted moves pass by the allow file) |
| Q-7 | should-fix | Q-155-95 Seen omits FF5's rest; cost omits the retake precedent | Fixed |
| Q-8 | should-fix | Undefined shorthand and file pointers | Fixed: glosses for FF5's rest, 3a's residuals, the two instruments, R-3b-4's speed-up; section pointers replaced by content; "after R4" replaced by "after 3g and its records commit" |
| Q-9 | should-fix | Alternatives described only by drawbacks; five ids framed as fixed | Fixed: each option has a benefit and a cost; the Seen says the session set the five ids from the pending task (spec L691-692) and that more or fewer needs a v13 order change |
| Q-10 | nit | Owner options bundle session items | Fixed: marked "(The session's plan, not part of the question)"; R-3a-6's bridge fix "stays yours (121a)" |
| Q-11 | nit | Q-155-98 does not mention (lxxi)(6) | Answered: a Seen line and section 6 state the departure. The question is kept for the owner (not a session timing ruling), because (lxxi)(6) put this re-plan "with the owner" |
| Q-12 | nit | Q-155-97's question binary; "No v13 change before 3g" overstated | Fixed: "Where should the records commits of 3c to 3g go?"; "no v13 change to the order or the docs-only allowance before 3g" throughout |
| Q-13 | nit | Next number not stated | Fixed: section 8, "the next new number is Q-155-99" |

## 3. Session items (recommendation first; alternative not taken)

- **SI-1 (records placement).** Recommended: rule option A. Re-rule (lxxi)(1)-(2)'s "the records commit after 3c" as
  "the records commit after 3g" (R4), which also carries 3c-3g's cut-over notes, public-api rows and dated-text names.
  No v13 change to the order or the docs-only allowance before 3g; commit 4's allowance over R4 goes to the owner with
  Q-155-98's map. Not taken: asking Q-155-97 now (B and C need the owner; it stays a contingent draft); D (corrections
  at n+2b).
- **SI-2 (CI-1/CI-2, 118a).** Recommended: the recorded narrow reading (CI L50-75) applies. 3c's FF1 keeps
  `isModuleCompilation || forcedStrict ||` (L232; L147 is `options.IsModule`) and replaces only the directive term, so
  3c reads no goal and CI-1/CI-2 stay carried; each 3x design states whether its rows read or set the goal; if none of
  3c-3g does, an owner question is drafted at 3g's design. Not taken: 3c takes 114a-M4 under the "answers depend on the
  goal" reading (owner-reserved; it would need an owner question first).
- **SI-3 (R-3b-4).** Recommended: 3g. Not taken: 3c's start; its own commit.
- **SI-4 (budgets).** Recommended: a ruling per commit of compile up to six, development up to three, diag 0 and
  modules 0 unless the owner grants; 3b's leftover closes with 3b, as (xlix) ruled for commit 2. Not taken: carrying
  3b's leftover into 3c.
- **SI-5 (step c from 3c).** Recommended: each gated stage's paper check pre-drafts the 35c/73a stop question (both
  takings' times and ratio); 90a's stop stands. Not taken: asking the owner now whether 90a extends to 3c-3g.
- **SI-6 (reading (t) at 3c).** Recommended: 3c builds the composition from FF4, FF2 and DE2's names as the lowering
  reads them at 3c; 3d moves DE2's read to the model; 3c's design shows no var name is computed twice. Not taken here:
  FF4 at 3d (offered to the owner as Q-155-95 option 3).
- **SI-7 (scan shapes).** Recommended: CI-11, CI-12, CI-14 at 3e; CI-13 with the commit that changes the name test or
  boundary checks, else 3e; each 3x paper check rescans all four shapes. Not taken: holding them to B-1c2b's close.
- **SI-8 (CI-25 re-placements).** Recommended: keep the recorded placements; a re-placement outside the series (jump
  fallbacks to commit 5; Execute's lists if no 3x commit changes Execute) is a new session reading, ruled when the
  recorded placement fails (for the jump fallbacks, after Q-155-96's answer), with R3's note corrected in R4 if needed.
  Not taken: re-placing them now.
- **SI-9 (lost texts).** Recommended: S-3b-1, R-3b-11, R-3b-2 and 17's revised texts recorded as lost at 3g's design and
  not applied (88a); closed as lost at B-1c2b's close. Not taken: re-confirmation in Q-155-45's form.
- **SI-10 (Q-155-78, -81, -84).** Recommended: stay unasked with their numbers. Not taken: re-asking Q-155-84 at 3e now.
- **SI-11 (next stage's first cont batch).** Recommended: it lists this log as it finally stands, the files of
  `b1/notes/RB-13-backup`, a dated copy of `b1/notes/plan.md` (after backup-v13.sh's line), the S-7 copy of the final
  running-stages.txt, and `s155/rb13-wf-output.md` (out of backups). Not taken: listing them now (they change after the
  batch).

## 4. Owner questions (as drafted in section 8 of the re-plan)

- **Q-155-95** (to ask): may commit 3's rest be made as five commits 3c-3g, each with its own reviewed paper design?
  Options: Five families (Recommended); Declarations first; FF4 with the declarations; Owner sets the split.
- **Q-155-96** (to ask): which governs for 3c-3g, field 5 or reading (s)'s list? Options: Field 5 governs
  (Recommended); The list governs; Hold for a dated reading.
- **Q-155-97** (contingent; only if the session declines SI-1): where do the records commits of 3c-3g go? Options: One
  after 3g (Recommended); One after each commit; After 3c only, as ruled.
- **Q-155-98** (to ask): when and from what are the stages after 3g re-planned? Options: Re-plan after 3g
  (Recommended); Re-plan now; Owner gives the map.

## 5. Batch, scan, backup

Recorded in the log from the line after this report's listing on: the secret-value scan of the new files (names only),
the one cont batch (lib V13CHECK pairs and HASHCHECK before and after, B1_LIST_SHA256 exported), the backup by
backup-v13.sh (fast-forward from `1108c01b`, no `*-wf-output*.md`), running-stages back to `none` in table form (its
in-stage state copied first), and the final state.

## 6. Files written by this stage

- `rb13/replan-b1c2b-2026-12-15.md` (final, `c1169db4`); `rb13/replan-b1c2b-2026-12-15.drafter-1012cbae.md` (0444).
- `b1/notes/RB-13-running-stages-16b1b197.txt` (S-7, 0444); `b1/notes/RB-13-notes-plan-44470323.md` (0444).
- `b1/notes/RB-13-actions.log` (the drafter's two lines, then the closer's); this report.
- At the close: a snapshot of the log up to the batch, the in-stage running-stages copy, and `b1/notes/RB-13-backup/`
  (message, file list, staged sums, hygiene and push records).
