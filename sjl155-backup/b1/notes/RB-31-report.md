# RB-31 report: R4, the docs-only records commit over commit 3g (SJL-15.5 B-1 redo, B1_STAGE=RB-31)

Report of record of the RB-31 implementer. Every figure is backed by a file named beside it; paths are relative to
`sjl-rest2/s155/` unless absolute. Stage log `b1/notes/RB-31-actions.log` (cited as "log line n"); v13 action lines in
`b1/notes/actions-v13.log` (cited as "AL Ln"). `WT` is `/home/user/js-sjl155`; o3g is
`0d4460883911a0fed2708ecb2187071aa5168d23`.

## 0. Result

**R4 MADE: `4234139bc75864900745949abe419917fef956fa`** (tree `78a371aa6cd858bdfb8c42597858336a2570dc63`, one parent
o3g), docs only, 2 M: `docs/evidence/sjl-15-001/README.md` (sha256 `8803583487c995fa1edbd91a79b0b4a92fa0246f658b6a837deed58668a19f92`,
1929 lines) and `docs/public-api.md` (sha256 `2a7b787b763ca70decbb6ffab7ef426b5601972f2c17aea8df493b72673ba0f7`, 952
lines), each equal to the paper check's predicted sum. `sjl-15-5` fast-forwarded o3g -> R4 (never pushed); bundle
`b1/bundle/sjl-15-5.bundle` `a97c6497a13bab2e70264aeeec2cf76eb08b89a19680487aa7f0f9b0724d5dfd` (head 4234139b). Every
guard as predicted; `docs_hops` for commit 4 over R4 refused (rc 1) as predicted, recorded as evidence only. No stop,
no owner question asked. The 3x family (3a-3g) and its records commits are closed. Nothing built, run or launched;
budgets unspent.

## 1. Ruling recorded, start and re-entry (log lines 1-3)

- The session ruling on the paper check's open points was recorded before acting on it (log line 2): OP-1 to OP-13,
  OP-15, OP-16 as recommended, each alternative recorded as not taken; OP-14 (the next v13 change) owner-reserved in
  form, carried to the session as drafted items, not decided; no owner answer was needed.
- Re-entry (log line 3, calls 2026-12-17T21:11:10Z-21:12:00Z): v13 list `a325089e` (-c 0 lines), MANIFEST `a14f1e78`
  (-c under `env -C v13` 0 lines), lib `b2ef6fe9`, admit `57368f73`; live 0 bytes (AL L43383-L43385); cont-check OK
  `aa6d29c3` 10445 (AL L43386-L43387); gated.txt `none 2026-12-17T20:21:40Z`; launch-events 405; running-stages
  `4f2fb731`; WT on sjl-15-5 = o3g (tree 788173ac), porcelain --ignored 0, stash 0; broiler.js main 18345e2b porcelain 0;
  Broiler.VM 731c0afc porcelain 0; ls-remote backup `b1b2c5385a0e819b85edd3194f5896ba9c69ae9d` (local: commit), main
  18345e2b, 0 sjl-15 refs; no dotnet/MSBuild/VBCSCompiler/node/flock/tail process; `/dev/shm` only `rclone-vfscache`
  (the restart's, not a stage's; (cii) SI-5); actions-v13.log 43382 lines. All equal to the brief.

## 2. Late departures, S-7 and the first cont batch (log lines 4-7)

- By lib dep, each after its pair lib+lib (AL L43388-L43396; 0 FAIL): L43390 the RB-30 part B gated verifier's six
  read-only slips, exactly as `rb30-wf-output.md` gverify.problems L481 lists them (none was in actions-v13.log: grep
  of `gated verifier`/`gverify`, last hit L41985, RB-28's); L43393 the RB-31 paper check's own slips (its section 6);
  L43396 the implementer's own slips before the log opened.
- S-7: `b1/r4/read/RB-31-running-stages-4f2fb731.txt` (0444) before the rewrite; dated copy
  `b1/notes/RB-31-notes-plan-019a23f7.md` (0444).
- First cont batch 2026-12-17T21:13:10Z ((cii) SI-1; cont L10715-L10729; AL L43397-L43445, 14 HASHCHECK OK):
  RB-30-report-B.md `9b99fa96` and RB-30-actions.log `ac17e86e` (0 at-signs each, so into the backup as themselves),
  the plan copy, the S-7 copy, `s155/rb30-wf-output.md` `17818191` (out of backups), the paper check `22c41059` and its
  eight work files. Cont list then `4b4d1524` (10459).
- running-stages.txt rewritten to the RB-31 row at 2026-12-17T21:13:34Z (`07f1a63a`).

## 3. R4's contents as written (paper check 1(a)-1(h), all as ruled)

- **README** (`b1/r4/src/docs/evidence/sjl-15-001/README.md`): o3g L1-L1616 unchanged; R3's 3b section corrected in
  place by the three replacements of 1(b) ((lxxi)(1) a parameter named `arguments`; (lxxi)(2) the dated correction of
  2026-12-15 to the draft of Q-155-86; CI-25: the list goes with the eval commit since no commit of the series changed
  `Execute`'s parameters), re-wrapped from the first changed line (L1617: 7 -> 8 lines; L1626: 4 -> 5 lines); R3's own
  "Corrected in place" paragraph unchanged; one blank line; the paper check's 1(a) text (286 lines): five sections
  for commits 3c, 3d, 3e, 3f, 3g and one closing section for the series, each "noted 2026-12-17". The closing section
  holds the parse goal (156a), the open items and their homes (159a, 132a), the e step's populations (item B, label
  free), the lost texts closed as lost, the public surface and the "Corrected in place by this commit" paragraph.
- **public-api** (`b1/r4/src/docs/public-api.md`): 12 lines before o3g's L102: commit 3e's section
  (`FastFunctionScope.MentionsArguments` removed) then commit 3d's (`FastFunctionScope.IsGeneratorFunction`,
  `IsAsyncFunction` added; the public constructor's two new optional parameters). Headings L102 3e, L108 3d, L114 3b,
  L120 3a, L126 2026-12-14.
- **No dated text filed** (1(h), OP-9); the 140a/141a admission text goes with carry-forward 35 at n+2b.
- **Message** `b1/r4/message-r4.txt` `c86b410f` (19 lines: the paper check's section 2 body, one blank line, trailers
  by `cat`).
- **Build** (log lines 8-12): `b1/r4/work/build_src.py` (python3 -I -B under `env -C b1/r4/work`), every assertion before
  any write; prints in `b1/r4/source-checks-r4.txt`: the three old strings 1/1/1 and the new 0/0/0 at o3g; both
  re-wraps equal to the paper check's L431-L438 and L442-L446; the draft equal to 1(a); over the 299 added or changed
  lines max 120 columns, 0 `.cs:N`, 0 LABELS hits, ASCII only; the four whole owner quotes (131a, 133a, 148a to "V042.",
  157a to "taken.") once each; 29 quoted labels all in the records. Code reads `b1/r4/code-checks-r4.txt` (log line 11):
  every cited code name present at its commit, the four removed ones 0; `DirectEvalSupport.cs` unchanged
  f711a2b0..o3g; `Execute` overloads L211/L221/L233.
- **Records reading** (log line 11): the paper check 1(a) table gives `DirectEvalOrWithWithin` 10 hits at o3g; the
  compiler folder holds 14 lines (CreateFunction.cs 10, ModelFacts.cs 3, Resolutions.cs 1). The table's point (the
  name verified at its commit) holds; no text depends on the count.
- **Records reading** (paper check 1(g)): design-3c L495's frozen placement of the class-kind parameters (at 3e) is
  superseded; R4 records the placement as it now stands (open, placed by the 133a re-plan); the frozen design is not
  edited.

## 4. R4 made, guards and evidence (log lines 13-20)

- Sources cont batch 2026-12-17T21:16:11Z (cont L10730-L10742; AL L43449-L43494, 12 HASHCHECK OK, own DEPARTURE L43451).
- mk-tree (log line 16): R2's chain exactly, lib, lib, lib, mk-tree-v13.py, lib (AL L43495-L43499), then
  `clean-env - python3 -I mk-tree-v13.py --repo WT --parent o3g ...`: `b1/r4/mk-tree-r4.txt` `07e4e723`
  (`4234139b... 78a371aa...`), stderr `mk-tree-v13.py: 2 OK` (`b1/r4/mk-tree-r4-stderr.txt` `f6184580`). One parent
  o3g; raw message cmp-equal to message-r4.txt; identity equal to o3g's; index-free, no worktree write. Never amended.
- Guards (log line 17; AL L43500-L43507): pathguard `2 changed, 2 declared (incl. 0 deleted)` (`pathguard-r4.txt`
  `1fd6cf4e`); msgcheck (1)-(5) OK, INFO labels none (`msgcheck-r4.txt` `e1302130`); greps all five none
  (`greps-r4.txt` `d37857b3`); freeze_at frozen OK x5 and frontend freeze OK (`freeze-r4.txt` `aa511a97`).
- **docs_hops evidence** (log line 18; AL L43508-L43509): `docs_hops WT R4 o3g 4` refused:
  `docs-hops FAIL: commit 4 may not stand over docs-only commits (only 3a 3b: the merge and R1 before 3a, R2 before
  3b; 87a, 97a; and 3c over one docs-only commit, R3 before 3c; 130a)` (`b1/r4/docs-hops-r4.txt` `39f173da`). Evidence
  only, not a stop: R4 is no gated commit; the allowance is the next v13 change (section 7).
- Read-only checks (log line 19; `b1/r4/readonly-checks-r4.txt`): nothing outside docs; the four step inputs
  unchanged; 2 M; blob sums equal src-sums.txt (`e2ebbb5c`); README L1-L1616 equal o3g's; L1643 blank; L1644-L1929
  cmp-equal to the draft; R3's own paragraph unchanged; hunks -1617,7 +1617,8 / -1626,4 +1627,5 / -1640,0 +1643,287;
  public-api one hunk -101,0 +102,12, 0 removed; six "noted 2026-12-17" headings; the three new strings once each.
- R4 records cont batch 2026-12-17T21:18:10Z (cont L10743-L10752; AL L43510-L43543, 9 HASHCHECK OK); `b1/r4/r4-id.txt`
  `0922b5b3`. Commit 4's A3_PREV stays `b1/c3g-g` (label map ec12c563).

## 5. Fast-forward and bundle (log lines 24-25)

`git -C WT merge --ff-only 4234139b`: `Updating 0d446088..4234139b`, 2 files, 312 insertions, 11 deletions; HEAD =
sjl-15-5 = R4, porcelain --ignored 0. Bundle created beside as `sjl-15-5-r4.bundle`, verified (`is okay`, ref 4234139b,
complete history), `mv -f` onto `sjl-15-5.bundle` (old `8d8ccfb3`): `a97c6497...`, 498077492 bytes; b1/bundle holds only
it (`b1/r4/ff-bundle-r4.txt`, `ff-bundle-r4-stderr.txt`). The prediction's total was misadded (302 for 312); its hunks
were right (log line 25).

## 6. Item B's closing statement and the coverage statement (OP-7, OP-12)

design-3g 5.1's drafted statement, never written into RB-30's records (paper check 1(e): 0 grep hits), written here
verbatim with its placeholder filled from RB-30-report-B.md section 10.0 (L189-L191):

"Item B (the prediction premise for the e-class populations, reading (viii)) is discharged at 3g's close: every B-1c2b
design (3c to 3g) read the e populations and predicted them (design-3c, design-3d, design-3e and design-3f section 9's
e rows, each with its gated stage's SUMMARY lines in its report of record); 3g's design read e-eval-neg (347 files),
e-annexb-neg (1,051) and e-class-neg (2,962) from the pinned tar and predicted each step equal row for row to 3f, and
c3g-e-eval-neg, c3g-e-annexb-neg and c3g-e-class-neg read `SUMMARY e-eval-neg stop=0 note=0 rows=694 rc=0`,
`SUMMARY e-annexb-neg stop=0 note=0 rows=2102 rc=0` and `SUMMARY e-class-neg stop=0 note=0 rows=5924 rc=0`, equal to
3f's (`5321421e`, `b4c9c12e`, `da520194`)."

Coverage: the deferral instruments are off by default; c3g-diag-1 (158a) 52 of 52 Passed (18 + 11 + 23;
`b1/c3g/diag-1-reading.md` 73084230); c3g step c 7552 rows equal to 3f (rows.tsv 94df923a). In the README label free.

Carry-forwards (records only, R3's form): 33 discharged by 3g; 38's R-3b-4 part discharged by 3g and its lost-text
parts closed as lost; item B discharged (above); 41 reached at 3c and closed; 35 gains the 140a/141a admission text;
the others stay as R3's paper check 1(c) lists them.

## 7. Drafted for the next stage (owner-reserved in form; NOT asked, NOT decided; OP-14)

The next v13 change: (a) a one-hop allowance for commit 4 over R4 (extends 130a); (b) `B1REF_COMMIT_ORDER` gains
commits 4.. (a config constant; the meaning of `to-commit *` and the 140a list's two `*` rows move with it); (c) M-1's
lib refusal in `b1ref_ext_first`; carried: fix 12 SI-5's self-test 28o3/28o4 and README note, M-3 with the next
run-step change, `STEPC_OWNER_IDS` stays 3c 3e, merge rules only if B-1c3 merges, new step inputs for commits 4-9 the
owner's (89a/94a). Drafted in the paper check section 5 (`b1/r4/paper-check-rb31.md` L791-L809), to be asked with the
133a stage map:

- **Q-155-129** (header `Commit 4 hop`): SJL-15.5: R4, the records commit after 3g (docs only, two files, no test
  input), now sits between commit 3g and commit 4. v13 lets a step's commit stand over a docs-only commit only for 3a,
  3b (87a) and 3c (130a), so commit 4's steps over R4 would be refused. Answer 133a said this change would be asked
  with the stage map. Which way? 1. "Allow one hop for 4 (Recommended)": a reviewed v13 change lets commit 4 stand
  over at most that one docs-only commit, never a merge, touching no test input, held in the test tool's library
  beside 3c's (fix 10's form), with a self-test case and a new list hash. Cost: one v13 change stage, no test run.
  2. "One hop for every later": the same allowance for every commit after 3g over one records commit each; fewer
  later changes, a wider rule. 3. "Hold commit 4": no change now; commit 4 waits for a later decision.
- **Q-155-130** (header `Commit order`): SJL-15.5: the test tool knows the commit order only to 3g, so commit 4 has no
  place in it; its last-commit rows (two reference rows marked "to every later commit") reach further when it grows.
  The order is a constant of the tool's config file. Which way? 1. "Library-held order (Recommended)": extend the
  order to commits 4.. in the tool's library, as fixes 10-13 held their lists, the config file unchanged; the change
  states what the "to every later commit" rows then cover; self-test, new list hash. M-1's refusal rides on it.
  2. "Config edit, named": edit the config file under a named exception, with the same tests. 3. "Decide with the
  map": hold until the stage map is approved.

NEXT_Q: Q-155-129 (Q-155-129/130 drafted, not asked; Q-155-127 unused; Q-155-106 reserved).

## 8. Departures, readings and session items

- DEPARTURE lines of this stage (AL): L43390, L43393, L43396 (late: RB-30 gated verifier; RB-31 paper check; own
  before the log), L43451 (own: a `/dev/null` cmp operand), L43558 (own: a lib path spelling, a malformed comparison
  line in readonly-checks-r4.txt, a cat in a list-joining pipe, an inexact stamp and a misadded total in the log, a
  backup message rewritten before listing). All read only or rewritten before listing; no retake proposed.
- CORRECTIONs in the log: line 15 (the mk-tree chain is five V13CHECK lines), line 22 (line 21's stamp), line 25 (the
  insertion total).
- Session items (drafted, not decided):
  - SI-1 (Recommended): the next stage's first cont batch lists `b1/notes/RB-31-actions.log` and this report as they
    finally stand, a dated copy of `b1/notes/plan.md` (backup-v13.sh appends to it), the close S-7 copy, and
    `s155/rb31-wf-output.md` once written (out of backups). The log holds the at-sign character on lines 5 and 13 (a
    placeholder name and a C# parameter name, written as the character), so its backups carry a dated no-at copy made
    by `noat_stage_log.py` (as RB-25 and RB-30 did); not taken: carrying the log itself.
  - SI-2 (Recommended): `b1/r4/code-checks-r4.txt` (three at-signs of the C# parameter name in the `Execute`
    signatures) and `b1/r4/work/paper-check-rb31.skel.md` (three placeholders) are cont-listed and stay out of backups;
    not taken: rewriting them.
  - SI-3 (OP-13, Recommended): RB-30's forward-dated dep attempt (AL L42702: an event time set ahead of the clock to
    pass the dep guard, denied by the permission system, nothing ran) is named here for the owner to see; not in the
    README (the bundle records the engine's cut-over, not workflow slips).
  - SI-4 (Recommended): the next stage is the next v13 change and the re-plan of B-1c3..B-10 with the owner (133a),
    asking Q-155-129 and Q-155-130 with the stage map; not taken: asking them now.

## 9. Backup (log lines 21-31)

- Staging part 1 (46 files, `b1/notes/RB-31-backup/files.txt` 2258c1c0) and part 2 (4 files, `files-2.txt` c146b1fe):
  the first batch's files (the skeleton left out), the 9 RB-30 part B close records the backup b1b2c538 did not carry,
  R4's sources, checks and records (`code-checks-r4.txt` left out), dated no-at copies of this stage's log
  (`RB-31-actions-noat-21.log` 2b8beb83, `RB-31-actions-noat-27.log` 55536dd9, made by `noat_stage_log.py`), this report
  as of section 8 (55c7677f), the cont list (4010f1fe, 10489), and the backup records. Staged sums
  `staged-sha256.txt` e4e8a038 (50). Hygiene OK twice (`hygiene-no-push-1.txt`, `hygiene-no-push-2.txt` afdf42a9).
- Push (the stage's only push): backup commit `fc7b46fbb43ab789440d163bf9fdca3d745a4ecd` (tree a01c31c3, parents
  b1b2c538 and R4 4234139b), a fast-forward of b1b2c538; ls-remote equal after; tree 50 files, all under
  sjl155-backup/, 0 wf-output; every blob sum equal to the staged sums (`tree-sha256-check.txt` 5633614c); message
  cmp-equal to `backup-message.txt` 00002244. backup-v13.sh appended its line to `b1/notes/plan.md` (now f32ae69d, 74
  lines). Staging folder removed.
- Close batch 2026-12-17T21:23:50Z (cont L10763-L10772): the part-2 and push records, the noat-27 copy, the close S-7
  copy `b1/r4/read/RB-31-close-running-stages-07f1a63a.txt`; cont list `f890282896246d6db8c92d40e659561e034cfbf361eeba2b0ec3737f5c24a56b`
  (10498 entries). running-stages.txt back to `none 2026-12-17T21:24:08Z` (5ce2f57b).

## 10. Final state (log line 34)

sjl-15-5 = HEAD = R4 `4234139bc75864900745949abe419917fef956fa` in `/home/user/js-sjl155` (clean, never pushed);
bundle a97c6497 (head 4234139b); backup branch `fc7b46fbb43ab789440d163bf9fdca3d745a4ecd`; main 18345e2b and Broiler.VM
731c0afc untouched; gated.txt none 2026-12-17T20:21:40Z; nothing running. actions-v13.log L43383-L43640: 195 V13CHECK,
57 HASHCHECK, 6 DEPARTURE, 0 FAIL or REFUSED. No build, run, launch, fetch, PR or CI; v13 unchanged. Not listed in the
cont list: this report and the stage log as they finally stand, and `b1/notes/plan.md` f32ae69d (the next stage lists
them, plan.md by a dated copy, the log by a no-at copy for backups; SI-1). NEXT_Q Q-155-129.

## 11. Review fixer (appended 2026-12-17; log lines 36 on; sections 0-10 above are not edited)

Three lenses reviewed RB-31: r4-content (2 should-fix, 6 nits), procedure (2 should-fix, 3 nits) and
records-and-hygiene (1 nit). Every finding was checked by reading, and every one holds. The fixer made no run, build,
commit, branch change, cont batch or push. R4 `4234139bc75864900745949abe419917fef956fa` stands as made and is not
amended: an R4 error is corrected in place by the next records commit.

- **Corrections to this report** (log lines 41-43):
  - Section 4: the mk-tree call is R2's V13CHECK chain, but its python3 ran `-I` without `-B` and from `/home/user`.
    That is R2's flags, not R3's `clean-env - python3 -I -B`.
  - Section 8: the stage's DEPARTURE lines are L43390, L43393, L43396, L43451, L43558 and L43598. L43598 is the
    stopped 21:22:41Z staging chain. Its pair is L43596-L43597.
  - Section 8, SI-1: the close S-7 copy is already cont-listed (cont L10772), so the next first batch leaves it out.
  - Sections 4 and 9: the batches 21:16:11Z, 21:18:10Z, 21:21:03Z and 21:23:50Z have cont headers one second later
    (21:16:12Z, 21:18:11Z, 21:21:04Z, 21:23:51Z).
- **Late, planned and own departures** (actions-v13.log L43649-L43669: 14 V13CHECK OK, 7 DEPARTURE):
  - L43651: the paper check's echo separators in 13 read calls, and a 2>&1 inside a command substitution.
  - L43654: the implementer's mk-tree python form, an unchecked wc -l of an absent file, and plain cmp in five
    calls.
  - L43657, L43660 and L43663: each review lens's own slips.
  - L43666 (planned): running-stages.txt is kept at none.
  - L43669: the fixer's own slips.
- **R4 wording for the next records commit** (RB-31 fix SI-1, drafted): the step-c sentence (L1864-L1865); the reach of
  149a's items (L1819-L1822); "the lowering commits 4 to 9" (L1766, L1898); "commits 3c to 3g" (L1909); commit 8's
  design "is to take" `Execute`'s signature (L1906-L1907); 141a's label (L1742); the module default export's test set
  apart from 149a's list (L1822); and "adds or changes" in any restatement of R4's message.
- **Session items**: RB-31 fix SI-2 to SI-5 are drafted in log line 44 (the mk-tree form, the next first batch,
  B1_LIST_SHA256 in every python3 call, and brief reminders). No owner question was drafted or asked. NEXT_Q is
  Q-155-129, and Q-155-129 and Q-155-130 stay as section 7 drafts them.

Correction (own, to this section's lines above, which are not edited): "log lines 41-43" reads "log lines 42-44", and
"log line 44" reads "log line 45". The fixer's lines start at log line 36.
