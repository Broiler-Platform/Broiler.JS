# SJL-15.5 B-1 redo, stage RB-9 (B1_STAGE=RB-9): commit 3b's candidate, implementer's report

Written 2026-12-15 (UTC times from `date -u`). Every figure is backed by the file named beside it; paths are under
`s155/` unless absolute. The stage log is `b1/notes/RB-9-actions.log` (cited as L<n>). The paper phase of this stage
is logged in `rb8b/RB-9-paper-actions.log` (dfaa6414), `rb8b/RB-9-paper-c3-actions.log` (1699b3e1) and
`rb8b/RB-9-paper-c4-actions.log` (45ecafb5), cited from L4. No gated step a-e ran: there is no allow file, no
commit-candidate and no branch move. sjl-15-5 stays R2 `524251153003ded79b3bb84b2d83f20ff719e410`, which was never
pushed.

## 0. Outcome

- **The candidate is o3b = `6c3c48ac39ed6240845daf5752eea439bd8a7a9e`.**
  - Tree `4b3d419fa6df1574f9bb68b54eaf6e0b85496a9d`, one parent R2, dangling, in no branch.
  - Records: `b1/c3b/mk-tree-o3b.txt` 2835b623, `b1/c3b/commit-id.txt` aa899686.
  - It changes the six declared paths (6 M), +777/-28 (`b1/c3b/o3b.diff` a7236d5a).
  - Guards: pathguard "6 changed, 6 declared" (`pathguard-o3b.txt` 1949c602); greps all none (`greps-o3b.txt`
    d37857b3); msgcheck rc 0 (`msgcheck-o3b.txt` e1302130); line ends OK (`line-ends-o3b.txt`).
- **Design check: no design deviation.** `b1/c3b/design-check-o3b.md` (08d58a53) was written after the source's final
  bytes and listed before mk-tree. It maps every design item to code file:line. It confirms the plan store as the last
  argument and the take at Execute's first statement, and that correction-1 2.2's members are reachable from the
  compiler assembly. It covers the design-check lines of corrections 2 and 4, and records readings r1-r7.
- **Compile check c3b-compile-1: 0 warnings, 0 errors**, at the first taking (`b1/c3b/compile-1/hashes.txt`
  8f7133f4; L17-L20). This also confirms correction-1 2.2's engine members reachable: no 83a stop.
- **Development check c3b-dev1: Result CLEAN** (`b1/dev/c3b-dev1-devcheck.txt` 3bb3dcf1):
  - 26 DECISIVE and 106 EXPECT rows EQUAL. c3b3-01 reads function:2:2 and c3b3-04 reads 2:2. The three designed
    moves read as designed: 3b-02 true:fn, 3b-08 number, 3b-14 number.
  - 17 DIAG rows recorded.
  - B-1 probes: 85 MATCH, 0 DIFF, and 1 EQUAL to the reference (105a).
  - 0 exception lines, 0 build warnings.
  - devcmp against c3a-dev3 (`b1/dev/c3b-dev1-devcmp-c3a-dev3.txt` 23af720e): DIFFERENT in exactly 3b-02, 3b-08,
    3b-14 **and 3b-17**. Everything else is EQUAL, 125a's 29 snippets, probes-b1 and the probes bundle included.
- **3b-17 departs from correction-3's closed trace.** Its DIAG row, read by hand (V-1), prints
  `Uncaught TypeError: undefined is not a function`, from the print line's `f()`, and exits 1. The trace predicted
  `function:2`, as at $REF, c2r, c3a-r, node and the edition. It is a JavaScript exception, not a process abort. By
  SP-32 as (lx) ruled it (the backstop), **Q-155-87 together with Q-155-90 go to the owner before RB-10's launch**, with
  this output in their Seen. They are drafted in section 7; nothing is decided here. No remake was made: the observed
  route is the design's, and any change is owner-reserved.
- **Budget spent for 3b:** compile checks 1 of 6 (5 left), development checks 1 of 3 (2 left).
- **NEXT_Q stays Q-155-86.** Q-155-87 and Q-155-90 are drafted numbers, now to be asked. Q-155-91 is unused.

## 1. Re-entry, S-7 and the first batch (L1-L5)

- **Re-entry (L2, 04:25:00Z-04:25:17Z).** Every value read equals the brief's:
  - broiler.js main 18345e2b, porcelain 0.
  - Worktree [sjl-15-5] = R2 52425115, status 0 lines. Broiler.VM 731c0afc, porcelain 0.
  - v13 list 4fc1838b, -c OK 26. MANIFESTs all OK: v13 193e2cba (44), $REF 93158930 (14), rb2c dfc86489 (53),
    rb8 0f79a933 (49), rb8b 33b4b4a5 / -c3 3d0a6e7a / -c4 7cdca7a3.
  - cont-check OK 0a4ef66c (764). live empty. gated.txt none. Nothing running.
  - ls-remote: backup branch eaa06da4.
- **S-7 (L3).** These were copied into `b1/c3b/read/`, mode 0444, before running-stages.txt was rewritten:
  running-stages.txt as found (`none 2026-12-15T01:59:28Z`, c5e43c89), plan.md aa7bd0fb, records f68c913d and
  b1/notes/plan.md 8e8e31a3. Then running-stages.txt was written with first column RB-9 (11cd3b56).
- **First cont batch (04:25:54Z).** 73 files, HASHCHECK OK 73/73. Cont list 6cb18185 (837). It holds:
  - RB-7's final log fe9014d1 and report aac68309;
  - the workflow outputs rb7-wf-output ff94c300, rb8-wf-output 8467e6b9, rb9-wf-output-paper b06a074f and
    rb9-wf-output-c3 507b53cd, cont-listed and kept out of backups;
  - rb2c's MANIFEST and design-3b.md;
  - rb8's MANIFEST and its 49 files;
  - rb8b's three MANIFESTs and their 8 files;
  - the four S-7 copies.
- **Paper logs cited (L4).** The correction-4 review's process nit (its late DEPARTURE line) is recorded by `lib dep`
  (L5).

## 2. The source and the design check (L6-L15)

- **Seeding.** `b1/c3b/src` was seeded with R2's six blobs (hash-object equal to R2's ids). The design's changes were
  then written by inline python3 -I -B heredocs: each anchor found once, BOMs and CRLF lines kept. Read-only copies are
  under `b1/c3b/read/r2/`.
- **What each file gains**, with the design-check table giving file:line:
  - **Resolutions.cs:** NameReferenceKind and NameReference; ParseResolutions' list, array and Script alias names;
    MapResolutions recording every answer (one model.Resolve per reference) and the alias names
    (MapScriptAnnexBAlias); the sort with a duplicate-offset throw; NameReferenceOf (binary search, no throw); and the
    SI-1 comment corrections.
  - **ModelFacts.cs:** programAnnexBAliasNames and IsScriptAnnexBAliasName, with the 114a wording and no residual label
    in the comment.
  - **VisitIdentifier.cs:**
    - the dispatch with `arguments` at its head, TryGetStorageByKind, IsHostArgumentName, GlobalAnswerHasStorage, and
      TryGetStaticByWalk (the base body, unchanged);
    - the fold (3.2); M5 narrowed to `arguments`; M8's guard;
    - the plan read at the eval-code site, for Inherited answers only.
  - **VisitCallExpression.cs:** the eval callee probe with a With entry (only the argument list's `this` changes); the
    plan store as the last argument; the pass-on; InheritedArgumentsPlanWithCount (the A-10 gate on offsets, the walk
    to the owner with correction-4's binding stops, SP-35's no-owner rule, M7's FunctionFactsOf).
  - **DirectEvalSupport.cs:** the plan class; the two [ThreadStatic] slots; Store, PassOn, TakeProgram, ClearProgram
    and ResolveInheritedArguments; the take at Execute's first statement; the hand-over around the run, cleared in a
    finally; EvalOptions deleted (no reader at R2); the "same list" sentence reworded.
  - **FastCompiler.cs:** the hostArgumentNames and evalArgumentsPlan fields; the constructor's copies; the scan
    EvalArgumentsWriteScan (correction-4's form), run after Prepare and before the prologue local; and
    #evalArgumentsPlan, beside #evalNewTarget.
- **One follow-up edit (L10).** FunctionFactsOf(owner) was added for M7 after a re-read. Its READING line was written
  after the edit, in the same call. This is a slip, recorded in L11.
- **Message.** `b1/c3b/message-3b.txt` (7e558367) is design-3b 11 with amendment 3.2's update/delete clause dropped
  and the last paragraph re-wrapped. Trailers were appended by cat after the HASHCHECK of trailers.txt 46abfaae.
- **Batch before mk-tree (04:44:46Z).** 23 files plus trailers.txt, HASHCHECK OK 24/24. Cont list 25da2164 (860).

## 3. The candidate (L16, L22)

- **mk-tree at 04:45:09Z:** "6 OK". The message body is cmp-equal to message-3b.txt, with 0 blob mismatches. The
  worktree had 0 lines before and after, and sjl-15-5 is unchanged.
- **Records batch (04:46:06Z).** HASHCHECK OK 7/7. Cont list 85166cf2 (867).

## 4. c3b-compile-1 (L17-L20)

- **Command file.** `b1/c3b/compile-1-command.txt` is c3a-compile-3's command with only the commit, build folder, out
  folder and label substituted. It was listed and HASHCHECKed before use.
- **Run.** It ran in the foreground, with its output piped by tee (no redirect). Gate PASS; runs.tsv rc=0, 124.7 s.
- **Result.** All four builds rc 0 with 0 Warning(s) and 0 Error(s); diagnostics empty. The watchdog FLAG peak 1744 is
  recorded only ((xxviii)). Cleanup removed the build tree.

## 5. The development expected file and c3b-dev1 (L21-L29)

- **The expected file.** `b1/c3b/expected-snippets-3b-dev.tsv` (43e835d5) is at a new path and was listed before the
  launch. It has 149 rows:
  - c3a's 122 rows, byte for byte;
  - 3b's 27 rows from rb2c/snippets-3b/expected.tsv, with four changes: 3b-08 DECISIVE (amendment 7); 3b-10 DIAG
    6:function:true:function:function and c3b3-09 DIAG 2:2:1 (amendment 3.2, 119a); 3b-17 DIAG function:2
    (correction-3 section 4).
- **The PREDICTION** (04:49:58Z) was stamped in an earlier second than the launch call's first V13CHECK.
- **The run.** LAUNCH dev-c3b-dev1 (detached launcher pid 19591). One foreground `timeout 590 tail --pid` wait. Exit
  rc=0, 269.1 s, hashes 0510b40b -c OK.
- **devcheck refusals.** The first two devcheck attempts passed --b1ref-order and --b1ref-probes as separate words.
  devcheck refused them with its usage (rc 2, no file). It was taken again with each list quoted; its first line
  equals c3a-dev3's with the four substitutions.
- **Results** as in section 0. Every DIAG row read by hand: 81 of 82 snippet outputs exit 0; 3b-17 exits 1 with the
  TypeError above. No Stack overflow, Aborted or System.*Exception line.
- **Against the prediction:** as predicted in every DECISIVE, EXPECT and probe row; not as predicted for DIAG 3b-17.

## 6. Session points (recommendation first; the alternative not taken)

- **SP-39 (the 3b-17 backstop).** Ask Q-155-87 together with Q-155-90 now, before RB-10, with c3b-dev1's output in
  their Seen (SP-32 as ruled). The drafted texts need two minimal changes from this stage's run:
  - Q-155-87's question sentence "at 3b the paper trace predicts <...>" reads "at 3b the development check c3b-dev1
    printed <...>", since the placeholder now holds an observed answer.
  - Q-155-90's option-1 costs return to correction-2 1.3's clause, since the closed trace is contradicted.
  *Not taken:* carrying the move into RB-10, where it would cost a 2-line step-d STOP and a retake that this check
  already foretells.
- **SP-40 (the Modules tests; design-3b 9.2, amendment 7, SP-22).** The development check cannot run
  Broiler.JavaScript.Modules.Tests: run-step's dev step builds only Broiler.JavaScript (run-step-v13.sh L244).
  - *Recommended:* one gated run in the compile-check form before RB-10 (label c3b-modules-1, a listed command file
    that archives o3b and runs `dotnet test` on Broiler.JavaScript.Modules.Tests in dotnet-env), or with any remake
    that Q-155-87 brings.
  - *Not taken:* relying on step b's ModuleScopeIsolationTests, which loads ES modules only, so IsHostArgumentName
    keeps no gated reach.
- **SP-41 (reading r2).** The pass-on is stored only where the call stands outside every function of eval code (its
  top level and blocks). An eval in an arrow of eval code builds its own plan or none; by SP-35, none.
  *Not taken:* passing on from arrows too, which correction-2 4.2 read as no pass-on.
- **SP-42 (risk 5).** In a sloppy generator or async body, FlattenBlocks may lift the last argument's store ahead of
  the call's other arguments (see the MayHoist remarks). No gated input on SP-25's list holds such a shape [inference].
  *Recommended:* name it in risk 5 and the code review. *Not taken:* a different store form now (a design change).
- **SP-43 (correction-4's review nits 1 and 2, for the records only).**
  - Correction-4 2.2's arrow-var bullet: the declarator makes an arrow-local binding when it is compiled
    (VisitVariableDeclaration.cs L43-45; FastFunctionScope.cs L917-928).
  - Section 7's `number` observation is withdrawn as contradicted by that reading.
  - The switch-case, arrow-body Annex B and for-head citations are added.
  - No code or prediction changes.
- **SP-44 (the message).** design-3b 11's text does not name the open remainders of R-3b-14 and R-3b-15.
  *Recommended:* keep the design's text. *Not taken:* a sentence added through a reviewed dated text.
- **Departures and slips of this stage.** No retake for any of them; nothing gated depends on them.
  - Three `lib dep` lines, each written when the slip was found: the paper writer's late DEPARTURE line (L5); a
    `> /dev/stdout | head -0` redirect in one read-only comparison (L9); a stray transient `b1/c3b/read/x` with
    `2>&1` into it, removed in the same call (L15).
  - The READING line written after its edit (L10-L11).
  - Three log times corrected (L13, L28, L30).
  - A one-second `sleep` used to separate two log stamps.

## 7. Owner questions drafted (from the amendment as corrected by corrections 1 to 4; not asked, not decided)

### Q-155-87: snippet 3b-17 and R-3b-13's remedy (to be asked now, with Q-155-90; SP-32)

- **Seen.**
  - This shape prints `function:2` at $REF, c2r and c3a-r (L325, f976bca2), as node and the edition do.
  - At 3b it answers Global and is not in the model's alias list, so it takes
    `ResolveIdentifier`/`ResolveIdentifierOrUndefined`. These read the engine's `globalVars` entry before the property
    (JSContext.cs L1661-1673, L1748-1761).
  - Correction-3's closed trace (section 4, its citations completed by correction-4 section 3) predicts no move: the
    entry is VisitProgram's binding throughout the eval and is synced by its writes.
  - **At c3b-dev1 (o3b 6c3c48ac) the snippet printed `Uncaught TypeError: undefined is not a function` from the print
    line's `f()`, and exited 1. This departs from that trace.**
- **Why it is the owner's.** The remedy reads the bridge's Annex B list through VisitProgram, which reads 53b ("read
  the model's answer") differently.
- **Question.** "Commit 3b sends a global name to the run-time lookup unless the compiler holds its binding; a Script's
  Annex B alias keeps its storage when the semantic model lists it (answer 53b). One shape, an alias the parser bridge
  admits and the model refuses (a later let f in an enclosing block), then a global-level direct eval, prints
  function:2 at 3a and at the edition; at 3b the development check c3b-dev1 printed an uncaught TypeError (undefined is
  not a function) from f(), a move away from the edition that would stop step d. Keeping 3a's read means also keeping
  the binding VisitProgram made from the bridge's list. How should 3b treat this shape?"
- **Options.**
  1. **"Model only; record and admit at the stop (Recommended)".** 3b keeps design-3b's model-only list (53b as read).
     3b-17's move is predicted by row in the PREDICTION line (d stop=8: 3b-02, 3b-08, 3b-14, 3b-17 x ref, prev) and
     stops step d with the three, carried by Q-155-7 as a known wrong answer (125a's form for an away move). R-3b-13 is
     named beside R-3a-6 (session placement). *Costs:* a second admission of a known wrong answer, here an exception
     exit; no gated test reaches the shape.
  2. **"Keep 3a's read for bridge aliases".** GlobalAnswerHasStorage is also true where the walk finds VisitProgram's
     Annex B binding; 3b-17 is predicted unmoved. *Costs:* it reads the bridge's list at Script level, against 53b's
     model-only reading, and departs from the B-1c2s judge's sketch. It needs a reviewed dated text, then a remake
     o3b-r2, a compile check and a development check (5 and 2 left).
  3. **"Fix the bridge first".** The bridge refuses what the model refuses (Parser/Bridge, outside the folder), with
     R-3a-6. *Costs:* a change outside the compiler folder before 3b, and new predictions for the bridge's users.
- **Blocks.** A remake only under option 2; RB-10's PREDICTION line and allow-file planning.

### Q-155-90: reading c3b3-09's field 3 as R-3b-12's cause (asked with Q-155-87)

- **Seen.**
  - c3b3-09 prints `2:2:1` at $REF, c2r, c3a, c3a-r and c3b-dev1 (c86a235d). design-3b's discriminator key reads
    `2:2:1` as "a second registered cell".
  - Correction-3's closed trace of 3b-17 (its citations completed by correction-4 section 3) stated what `globalVars`
    holds for that shape. c3b-dev1's TypeError contradicts it, and the cause asked about here could decide it.
- **Question** (correction-1 4.1). "Snippet c3b3-09 reads 2:2:1 at the reference and every commit to 3a, which
  design-3b's key reads as a second registered cell for a Script alias after a global-level direct eval (R-3b-12, the
  engine's global mirror). Commit 3b's prediction for snippet 3b-17 may turn on what that entry holds. Should it be read
  as R-3b-12's cause?"
- **Options.**
  1. **"Record only (Recommended)".** *Costs* (correction-2 1.3, again in force): none for 3b unless 3b-17's
     prediction leans on the engine's entry; it does, so 3b-17 is predicted from the observed run, not from a traced
     cause.
  2. **"Read it as the cause".** *Costs:* a reading after runs were seen, with no trace behind it.
  3. **"Trace the engine now".** A paper trace of JSContext's mirror. *Costs:* a stage outside 3b's rows.
- **Blocks.** Nothing of 3b's mk-tree. It goes with Q-155-87.

## 8. Files (sums in the cont list; this stage's batches at L3, L14, L22 (two), L29 and the close)

- **`b1/c3b/`:**
  - read/ (S-7 copies and read/r2);
  - src/ (6) with src-sums-o3b.txt, paths.txt, deleted.txt, line-ends-o3b.txt;
  - message-3b.txt, design-check-o3b.md;
  - mk-tree-o3b.txt, o3b.diff, pathguard-o3b.txt, greps-o3b.txt, msgcheck-o3b.txt;
  - commit-id-o3b.txt, commit-id.txt;
  - compile-1-command.txt, compile-1/;
  - expected-snippets-3b-dev.tsv;
  - cleanup-after-compile-1.txt, cleanup-after-dev1.txt.
- **`b1/dev/`:** c3b-dev1/ (hashes 0510b40b), c3b-dev1-devcheck.txt, c3b-dev1-devcmp-c3a-dev3.txt.
- **`b1/notes/`:** RB-9-actions.log and this report.

## 9. Backup and final state (written after the push; L31-L34)

- **The backup.** Backup commit `a9702d1b9c283a1da23f50352db163274f6e663e` (tree 63c165f6) has parents eaa06da4 (the
  previous tip, read by ls-remote) and R2 52425115.
  - backup-v13.sh pushed it as a fast-forward, eaa06da4..a9702d1b. ls-remote after the push gave the same value.
  - Its tree holds 206 files, all under sjl155-backup/. Each blob equals `b1/notes/RB-9-backup/staged-sha256.txt`
    (da38ccc0). Hygiene OK (`hygiene-no-push-1.txt` afdf42a9, `backup-push.txt` 19c64677).
  - It carries rb8, rb8b and the records folder b1/c3b, and no *-wf-output* file.
  - The backed-up copies of this log (its first 31 lines, 244c4e84) and of this report (sections 0-8, 778d9175) are
    the pre-push versions.
- **The close batch (05:00:28Z).** It lists the backup records and the in-stage running-stages copy (11cd3b56). Cont
  list 76aaa9b2 (881 entries). running-stages.txt then reads `none 2026-12-15T05:00:28Z` (f9d3d98f). This log and
  this report are not listed; the next stage lists them.
- **Final state** (L34):
  - broiler.js main 18345e2b, porcelain 0. Broiler.VM porcelain 0.
  - Worktree [sjl-15-5] = R2 52425115, status 0 lines, never pushed.
  - o3b 6c3c48ac is dangling.
  - gated.txt none; live empty; no dotnet, node or v13 process; build tree, suite and staging absent.
  - Backup branch a9702d1b.
- **Next for the session.**
  1. Ask Q-155-87 together with Q-155-90 before RB-10 (SP-32/SP-39), with c3b-dev1's 3b-17 output in their Seen.
  2. Rule SP-40 (the Modules tests) and SP-41 to SP-44.
  3. Then either RB-10 on o3b under Q-155-87 option 1 (d predicted stop=8 with 3b-17), or a remake under option 2:
     o3b-r2 with a reviewed dated text, then a compile check and a development check, with 5 and 2 left.

## 10. Review fixer (appended 2026-12-15T05:23:19Z; sections 0-9 stand as written, corrected by the log's CORRECTION lines)

Three review lenses on this stage were checked against the files, read only. No output, hash, commit or branch
changed; o3b `6c3c48ac39ed6240845daf5752eea439bd8a7a9e` stands as made and dangling; sjl-15-5 = R2, never pushed. The
corrections are appended to the stage log (CORRECTION 1-13 of 13, and two precision lines); nothing earlier is
rewritten, and no hashed record (design-check-o3b.md, mk-tree-o3b.txt, message-3b.txt) is edited.

### 10.1 Findings and what was done

| Finding | Checked | Correction | Item |
|---|---|---|---|
| design-fidelity should-fix 1 and code-soundness should-fix (the plan store runs before the arguments in generator and async bodies) | holds [code, read; not run] | 1 | SI-1, Q-155-91 |
| design-fidelity should-fix 2 (the message's R-3b-13 clause over an observed away move) | holds as wording | 3 | SI-2 |
| design-fidelity should-fix 3 and checks nit 1 (the Modules tests not met; SP-40 departs from the design's form) | holds | 5 | SI-4 |
| design-fidelity nit 4 (silent no-plan fallback in StoreInheritedArgumentsPlan) | holds | 6 | SI-6 |
| design-fidelity nit 5 (FunctionFactsOf(owner) reached beyond plans) | holds | 7 | SI-5 |
| design-fidelity nit 6 (design names renamed or not made, not all recorded) | holds in part (r6 records two of four) | 8 | SI-7 |
| design-fidelity nit 7 (KindOf's throw off the L3A-29 list; a comment wrap) | holds | 9 | SI-10 |
| design-fidelity nit 8 (SP-39's wording of Q-155-87 and Q-155-90) | holds in part | 4 | SI-2 |
| code-soundness nit 2 (typeof arguments under a plan can throw) | holds as a code fact; reach not traced | 10 | SI-8, Q-155-92 |
| code-soundness nit 3 (pass-on in an implicit constructor's field-initializer scope) | holds; no answer changes | 11 | SI-9 |
| checks should-fix (3b-17's cause untraced; a code deviation not excluded) | holds | 2 | SI-2, SI-3 |
| checks nit 3 (mk-tree record thin; the candidate's time) | holds | 12 | SI-11 |
| checks nit 4 (vague or missing log times; the unlogged sleep) | holds | 13 | SI-11 |

The design-fidelity lens's notes (every other design item maps to code; 6 paths changed, 6 declared) and the checks
lens's notes (candidate, compile and development checks, pairs, S-7, backup, hygiene) were taken as read; nothing in
them is corrected.

### 10.2 Session items (the session's to decide; recommendation first, the alternative not taken after it)

- **RB-9 fix SI-1 (CORRECTION 1): the plan store's order in generator and async bodies.**
  - *Diagnosis.* Correction-1 1.2 item 1 puts the store in the last argument's Block "so the store follows every
    argument's evaluation". In a body with a generator state machine (sloppy generators and async functions),
    FlattenBlocks.VisitCall (R2 L96-149) hoists that Block ahead of the call and leaves the arguments, which are not
    blocks, inline: the store runs first. An argument that runs another direct eval (`eval(g())`) then hands g's eval
    the stored plan, and the call's own eval finds the slot empty: correction-1 1.1's hazard.
  - *Recommended:* rule it a fix inside correction-1 1.2 item 1 (its stated order) and the declared paths, and remake
    o3b-r2 in VisitCallExpression.cs only. Where `scope.Top.Generator != null` and the call stores or passes on a plan,
    every operand that can run code before the store (paramArray, and evalCallee where it is not the probe's temp) is
    assigned, in its present order, to a temp of one Block ahead of the Call. The Call's operands are then the temps
    and the store stays the last argument's Block, so FlattenBlocks hoists the temps' assignments, then the store; the
    Call keeps its shape for the tail-call re-emit. Bodies with no state machine keep o3b's form unchanged.
  - *Predicted outcome* [inference, not run]: c3b-compile-2 0 warnings, 0 errors; c3b-dev2 as c3b-dev1 in every row
    (26 DECISIVE and 106 EXPECT EQUAL, 85 MATCH and 1 EQUAL to the reference, devcmp against c3a-dev3 DIFFERENT in
    3b-02, 3b-08, 3b-14 and 3b-17, 3b-17 as at c3b-dev1 unless Q-155-87 option 2 is folded in), since no gated input
    reaches the hazard (the scan's 25 plan sites have literal or identifier arguments). Budget after: compile 4 of 6
    left, development 1 of 3 left.
  - *With it (b), recommended:* one new DIAG row for that development check, a dev-only snippet in a new snippets
    folder (snippets-d-82 plus one, listed before the check) and a new expected file:
    `var seen; function g(){ seen = eval('typeof arguments'); return '0'; } function* f(){ with({arguments:1}) { eval(g()); yield seen; } } print(f().next().value);`
    whose spec answer is `object` (g's own arguments); o3b by reading gives `number`; its $REF and 3a answers are not
    known (not run). *Not taken:* no row (the fix rests on paper only).
  - *Not taken:* (i) risk only (SP-42 as drafted): a known wrong answer and a plan leak between evals stay in sloppy
    generator and async bodies; (ii) no plan where `scope.Top.Generator != null` (narrows RS2: a design change,
    Q-155-91 option 2); (iii) a store that is not a block, a call returning the inherited context after storing (changes
    1.2 item 1's stated form: Q-155-91 option 3).
  - Q-155-91 is asked only if the session rules every fix of this a design change.
- **RB-9 fix SI-2 (CORRECTIONS 2, 3, 4): the texts of Q-155-87 and Q-155-90, replacing SP-39's two changes.**
  *Recommended:* ask them in 10.3's texts (after SI-3's paper if the session rules it). *Not taken:* SP-39 as written,
  which keeps "the observed route is the design's" as an explanation and a Q-155-90 cost clause that no correction holds.
- **RB-9 fix SI-3 (CORRECTION 2): a paper diagnosis of 3b-17 before the owner is asked.** *Recommended:* a read-only
  paper diagnosis of o3b's code path for 3b-17 against the design: VisitProgram's binding from the bridge's list, site
  (a) (TryGetStorageByKind), site (b) (M8's guard), the fold (site (c)) and the eval's frame binding. It is limited to
  whether o3b follows the design for this shape: no run, and no reading of the engine's cause, which stays the owner's
  (Q-155-90). Its result goes into Q-155-87's Seen. A deviation inside the declared paths found there is a fix inside
  the design, remade with SI-1's remake under the stop rules. SI-8's reach trace goes with it. *Predicted outcome:*
  none stated (not traced). *Not taken:* asking Q-155-87 and Q-155-90 now with the cause marked untraced, so that the
  owner weighs option 2's prediction without knowing whether o3b followed the design. The session rules whether this
  paper is a diagnosis against the design ((xli)(4)) or a reading after runs were seen beyond what the answers direct.
- **RB-9 fix SI-4 (CORRECTION 5): the Modules tests (SP-40 restated).** *Recommended:* rule it before RB-10 whichever
  Q-155-87 option is taken, as replacing design-3b 9.2, amendment section 7 and SP-22's "inside one of 3b's development
  checks" (no development check builds the tests: run-step-v13.sh L244). The form: one gated run of its own, label
  c3b-modules-1, a listed command file in the compile-check form that archives the candidate RB-10 will gate (o3b, or
  o3b-r2 after a remake) and runs `dotnet test` on Broiler.JS/Broiler.JavaScript.Modules.Tests in dotnet-env. Its own
  budget is one run (one retake only on a cause outside the code), not counted against the six compile or three
  development checks. PREDICTION [inference]: every test passes (IsHostArgumentName keeps the CommonJS wrapper names on
  the walk's binding, design-3b 3.1). From now on, a brief that orders a check names in its PREDICTION line every design
  requirement the check is meant to cover. *Not taken:* (i) counting it as a compile check (spends that budget on a
  test run); (ii) step b's ModuleScopeIsolationTests (ES modules only; no gated reach, design-3b 9.2).
- **RB-9 fix SI-5 (CORRECTION 7): FunctionFactsOf(owner)'s reach.** *Recommended:* fold into any remake: the call
  only where the count is above 0, after it (design-3b 3.4 item 3's form at a plan); predicted: no row changes. With no
  remake, risk 5 names the wider reach. *Not taken:* leaving code and risk text as they are.
- **RB-9 fix SI-6 (CORRECTION 6): the store's silent no-plan fallback.** *Recommended:* keep it (3a's route where the
  running with chain is shorter than N or the engine is no JSContext) and name it in risk 5 and the code review: a
  run-time throw would turn a failed inference into an exception out of user code where 3a's route answers. *Not
  taken:* a throw in a remake (M2 and M7 throw at compile time, not in user code).
- **RB-9 fix SI-7 (CORRECTION 8): the design's member names.** *Recommended:* record here that
  BuildInheritedArgumentsPlan is made as InheritedArgumentsPlanWithCount with StoreInheritedArgumentsPlan, and that
  HasInheritedArgumentsPlan, ResolveInheritedArgumentsCallee and TakeInheritedArgumentsThis are not made; M3's "kept"
  form is replaced by correction-1 1.2's hand-over. No code change. *Not taken:* renaming in a remake.
- **RB-9 fix SI-8 (CORRECTION 10): typeof arguments under a plan.** *Recommended:* name it as a known divergence in
  risk 5 and the code review, and trace its reach on paper with SI-3; Q-155-92 is asked only if the trace shows a plan
  with a miss reachable. *Not taken:* (i) catching the ReferenceError for typeof inside ResolveInheritedArguments (it
  would also swallow the error typeof owes a binding in its temporal dead zone); (ii) a faithful lookup, which needs a
  JSContext member (83a; Q-155-92 option 2).
- **RB-9 fix SI-9 (CORRECTION 11): the pass-on gate.** *Recommended:* fold into any remake a gate that excludes the
  implicit constructor's field-initializer scope (for example the eval program's root scope identity, as the review
  proposes); predicted: no row changes. With no remake, record it as harmless (no answer changes). *Not taken:* leaving
  it unrecorded.
- **RB-9 fix SI-10 (CORRECTION 9): KindOf's throw and the comment wrap.** *Recommended:* the records' L3A-29 list
  carries KindOf's throw; the CheckHolderChain comment's rewrap is folded into any remake. *Not taken:* a remake for the
  comment alone.
- **RB-9 fix SI-11 (CORRECTIONS 12, 13): procedure.** *Recommended:* rule them slips with no retake (nothing gated
  depends on them). The next brief restates: mk-tree's output by `2>&1 | tee` as o3a-r4's record has it; every log time
  exact (stat or date -u), never "04:2x"; a cont batch logged in its own line at the time; any sleep logged with its
  call; a check's PREDICTION names every requirement it covers. *Not taken:* a retake.

SP-41, SP-43 and SP-44 stand as drafted in section 6. SP-39 is replaced by SI-2, SP-40 by SI-4, SP-42 by SI-1.

### 10.3 Q-155-87 and Q-155-90 as redrafted (SI-2; not asked)

**Q-155-87: snippet 3b-17 and R-3b-13's remedy** (to be asked before RB-10 with Q-155-90, SP-32 as ruled in (lx)).

- **Seen.** This shape prints `function:2` at $REF, c2r and c3a-r (L325, f976bca2), as node and the edition do. At 3b
  it answers Global and is not in the model's alias list, so it takes `ResolveIdentifier`/`ResolveIdentifierOrUndefined`,
  which read the engine's `globalVars` entry before the property (JSContext.cs L1661-1673, L1748-1761). Correction-3's
  closed trace (section 4, its citations completed by correction-4 section 3) followed that route and predicted no
  move. At c3b-dev1 (o3b 6c3c48ac) the snippet printed `Uncaught TypeError: undefined is not a function` from the print
  line's `f()`, and exited 1. That departs from the trace. Why f reads undefined is untraced [inference]; a code
  deviation of o3b for this shape is not excluded. <SI-3's paper result, if the session rules it.>
- **Why it is the owner's.** The remedy reads the bridge's Annex B list through VisitProgram, which reads 53b ("read
  the model's answer") differently.
- **Question.** "Commit 3b sends a global name to the run-time lookup unless the compiler holds its binding; a Script's
  Annex B alias keeps its storage when the semantic model lists it (answer 53b). One shape, an alias the parser bridge
  admits and the model refuses (a later let f in an enclosing block), then a global-level direct eval, prints
  function:2 at 3a and at the edition; at 3b the development check c3b-dev1 printed an uncaught TypeError (undefined is
  not a function) from f(), a move away from the edition that would stop step d. Keeping 3a's read means also keeping
  the binding VisitProgram made from the bridge's list. How should 3b treat this shape?" (The sentence "at 3b the paper
  trace predicts <...>" became "at 3b the development check c3b-dev1 printed <...>": correction-2 3.3's placeholder
  alone would make "the paper trace predicts" govern an answer the trace contradicts.)
- **Options.**
  1. **"Model only; record and admit at the stop (Recommended)".** 3b keeps design-3b's model-only list (53b as read).
     3b-17's move is predicted by row in the PREDICTION line (d stop=8: 3b-02, 3b-08, 3b-14, 3b-17 x ref, prev) and
     stops step d with the three, carried by Q-155-7 as a known wrong answer (125a's form for an away move). R-3b-13 is
     named beside R-3a-6. *Costs:* a second admission of a known wrong answer, here an exception exit; no gated test
     reaches the shape; the design-3b 11 message clause for R-3b-13 ("Left as they are: ... whose global answers now
     take the run-time lookup") would stand over an observed away move, and whether a reviewed message wording follows,
     in a dated text, is left to this answer.
  2. **"Keep 3a's read for bridge aliases".** GlobalAnswerHasStorage is also true where the walk finds VisitProgram's
     Annex B binding; 3b-17 is predicted unmoved, on 3a's observed function:2 (c3a-r, c3a-dev3), not on the contradicted
     trace. *Costs:* it reads the bridge's list at Script level, against 53b's model-only reading, and departs from the
     B-1c2s judge's sketch. It needs a reviewed dated text, then a remake (folded into SI-1's o3b-r2 if that is ruled),
     a compile check and a development check.
  3. **"Fix the bridge first".** The bridge refuses what the model refuses (Parser/Bridge, outside the folder), with
     R-3a-6. *Costs:* a change outside the compiler folder before 3b, and new predictions for the bridge's users.
- **Blocks.** A remake only under option 2; RB-10's PREDICTION line and allow-file planning.

**Q-155-90: reading c3b3-09's field 3 as R-3b-12's cause** (asked with Q-155-87).

- **Seen.** c3b3-09 prints `2:2:1` at $REF, c2r, c3a, c3a-r and c3b-dev1 (c86a235d); design-3b's discriminator key
  reads `2:2:1` as "a second registered cell". Correction-3's closed trace of 3b-17 (citations completed by
  correction-4 section 3) stated what `globalVars` holds for that shape; c3b-dev1's TypeError contradicts it, and the
  cause asked about here could decide it.
- **Question** (correction-1 4.1). "Snippet c3b3-09 reads 2:2:1 at the reference and every commit to 3a, which
  design-3b's key reads as a second registered cell for a Script alias after a global-level direct eval (R-3b-12, the
  engine's global mirror). Commit 3b's prediction for snippet 3b-17 may turn on what that entry holds. Should it be read
  as R-3b-12's cause?"
- **Options.**
  1. **"Record only (Recommended)".** *Costs:* none for 3b's mk-tree; 3b-17 moved at c3b-dev1, a reading only, no
     cause decided, so any prediction for it rests on that observation, not on a traced cause.
  2. **"Read it as the cause".** *Costs:* a reading after runs were seen, with no trace behind it.
  3. **"Trace the engine now".** A paper trace of JSContext's mirror. *Costs:* a stage outside 3b's rows.
- **Blocks.** Nothing of 3b's mk-tree. It goes with Q-155-87.

### 10.4 New owner questions drafted (not asked; NEXT_Q stays Q-155-86; the next new number is Q-155-93)

**Q-155-91: the plan store's order in generator and async bodies** (asked only if the session rules every fix of
SI-1 a design change).

- **Seen.** Correction-1 1.2 item 1 stores the inherited-arguments plan in a direct eval call's last argument so that
  it runs after every argument, which keeps another direct eval run by an argument (`eval(g())`) from taking the plan
  (correction-1 1.1). In sloppy generator and async bodies the generator rewrite (FlattenBlocks) hoists that store
  ahead of the call and leaves the arguments inline, so it runs first. By reading, not run:
  `var seen; function g(){ seen = eval('typeof arguments'); return '0'; } function* f(){ with({arguments:1}) { eval(g()); yield seen; } }`
  yields `number` at o3b where the edition yields `object`, and f's own eval finds no plan. No gated input reaches the
  shape [inference].
- **Question.** "Commit 3b stores the plan for eval code's arguments as a direct eval call's last argument so that it
  runs after every argument. In generator and async functions the compiler's rewrite runs it before the arguments, so
  an argument that runs another direct eval can take the plan. How should 3b treat generator and async functions?"
- **Options.**
  1. **"Spill the arguments first (Recommended)".** In those bodies the arguments that can run code are evaluated into
     temporaries before the store; the design's order holds everywhere. *Costs:* a dated text naming the form, a remake
     o3b-r2, a compile check and a development check (4 and 1 left after).
  2. **"No plan in generator and async bodies".** They keep 3a's route for eval code's arguments under a with. *Costs:*
     3b's RS2 correction does not reach those bodies (3a's wrong answer kept there); a dated text; the same remake.
  3. **"A store that is not a block".** The store becomes a call that returns the inherited context, evaluated in
     argument order. *Costs:* it changes correction-1 1.2 item 1's stated form; a dated text; the same remake.
  4. **"Record only".** *Costs:* a known wrong answer and a plan leak between evals stay, in a shape no gated input
     reaches, in the commit whose purpose is this row.
- **Blocks.** The remake's content (SI-1) and so RB-10 under options 1-3; nothing under option 4.

**Q-155-92: typeof arguments in eval code under a plan** (asked only if SI-3/SI-8's paper shows the miss reachable).

- **Seen.** Under a plan, eval code's `arguments`, typeof included, reads DirectEvalSupport.ResolveInheritedArguments,
  whose last step is JSContext.ResolveIdentifierWithoutWithScopes; it throws "arguments is not defined" when nothing
  holds the name, where 3a's typeof form (ResolveIdentifierOrUndefined) yields undefined. <the traced shape>. A
  faithful typeof form needs an engine lookup without with scopes that yields undefined: JSContext's global mirror and
  captured-binding lookup are private (L136, L745).
- **Question.** "Under commit 3b's plan, typeof arguments in eval code can throw where commit 3a gives undefined, when
  no binding of arguments is found. A faithful fix needs a new engine member in JSContext, which answer 83a reserves to
  you. How should 3b treat it?"
- **Options.**
  1. **"Record as a known divergence (Recommended)".** *Costs:* a typeof that throws in the traced shape.
  2. **"Add the engine member".** A JSContext lookup without with scopes that yields undefined, read by the typeof
     form. *Costs:* a change outside the compiler folder (a new declared path), a dated text, a remake, a compile check
     and a development check.
  3. **"No plan for typeof reads".** typeof keeps 3a's route. *Costs:* under a plan, typeof and a read of arguments may
     disagree (typeof consults the withs outside the owner; the read does not).
- **Blocks.** Nothing of the current candidate under option 1; the remake's content under 2 or 3.

### 10.5 Next for the session (replaces section 9's list)

1. Rule SI-1 (inside the design, or Q-155-91) and SI-3 (the paper diagnosis before asking).
2. If SI-3 is ruled: the read-only paper on 3b-17's path in o3b against the design, with SI-8's reach; its result goes
   into Q-155-87's Seen, and Q-155-92 is drafted further if the reach is shown.
3. Ask Q-155-87 with Q-155-90 in 10.3's texts, with Q-155-91 and Q-155-92 where their conditions hold, before RB-10.
4. One remake o3b-r2 carrying SI-1 and the folds SI-5, SI-9 and SI-10, with Q-155-87 option 2 and any deviation SI-3
   finds if those apply, each under a dated text where the session rules one; then c3b-compile-2 and c3b-dev2, with
   SI-1 (b)'s row if ruled (4 compile and 1 development check left after).
5. SI-4's Modules run on the candidate RB-10 will gate, ruled before RB-10 whichever Q-155-87 option is taken.
6. Rule SP-41, SP-43 and SP-44 as drafted, and SI-6, SI-7 and SI-11.
7. Then RB-10.
