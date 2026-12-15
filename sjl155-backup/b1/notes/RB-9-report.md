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
