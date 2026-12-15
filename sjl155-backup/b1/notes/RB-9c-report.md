# SJL-15.5 B-1 redo, RB-9c (B1_STAGE=RB-9): commit 3b's remake o3b-r2, its checks and the stage close

Report of the RB-9c executor, 2026-12-15. Stage log: `s155/b1/notes/RB-9c-actions.log` (this stage's lines follow the
paper writer's 11). Every figure below names the file it comes from. Paths are under
`/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155` unless they start with `/`.

## 0. Result

- **o3b-r2 = `541ebb420a0f28a27d2f58e04be6d204b8badc87`**, tree `a67ab82c4b9ded58e5c05298dad423107e80d178`, one parent
  R2 `524251153003ded79b3bb84b2d83f20ff719e410`, dangling (`b1/c3b/mk-tree-o3b-r2.txt` 736a2c40; `git branch -a
  --contains` 0). Six declared paths, +856/-30 against R2 (`b1/c3b/o3b-r2.diff` 8a2a5e73). Against o3b: three files,
  +96/-19 (`b1/c3b/o3b-to-o3b-r2.diff` 13e4772c), and every blob equals the reviewed drafts in `rb9c/draft-src`.
- **Design check before mk-tree:** `b1/c3b/design-check-o3b-r2.md` efba9018 found no design deviation.
- **Every check gave its prediction:**
  - **c3b-compile-2:** 0 warnings, 0 errors.
  - **c3b-dev2:** CLEAN. devcmp is EQUAL to c3b-dev1 and DIFFERENT from c3a-dev3 in exactly 3b-02, 3b-08, 3b-14 and
    3b-17. 3b-17 gives the TypeError (exit 1) admitted under 126a.
  - **c3b-diag-1:** all four 3bd-* rows read `object`.
  - **c3b-modules-1:** 193 of 193 tests passed.
- **No stop and no owner question.** NEXT_Q is still Q-155-86, and the next new number is Q-155-94 ((lxiv)).
- **Budget left for 3b:** compile 4 (c3b-compile-3..6) and development 1 (c3b-dev3; DEVSTOP Q-155-39 after it). The
  diag run and the modules run are both spent (1 of 1 each).
- **What was not done:** no gated step a-e, no allow file, no commit and no branch move. sjl-15-5 is still R2 and was
  never pushed.
- **Backup** is in section 7.

## 1. Inputs and re-entry (log lines 06:34:22Z, 06:34:54Z)

- **Records and texts read:** records `common-rules-1118-reconstructed.md` ce068b58 (answers 74a-128a, rulings
  (xl)-(lxiv)); plan.md 937bedd9; the remake text `rb9c/design-3b-remake-r2-2026-12-15.md` 01f9ef09, whole; its draft
  diff, snippets and expected draft; RB-9-actions.log L1-34; RB-6b2-actions.log, for how its remake was made.
- **v13 scripts read:** lib-v13.sh and run-step-v13.sh L215-260 and L400-470, as text.
- **config-v13.sh:** not read. It was hashed only, by the list's `-c`.
- **Re-entry state:**
  - broiler.js `main` 18345e2b, porcelain 0.
  - Worktree HEAD = sjl-15-5 = R2, `status --porcelain --ignored` 0.
  - Broiler.VM 731c0afc, porcelain 0.
  - v13 list 4fc1838b, `-c` 26 OK.
- **MANIFESTs** (each `-c`, 0 not OK):

  | MANIFEST | sha256 (8) | OK lines |
  |---|---|---|
  | v13 | 193e2cba | 44 |
  | $REF | 93158930 | 14 |
  | rb2c | dfc86489 | 53 |
  | rb8 | 0f79a933 | 49 |
  | rb8b | 33b4b4a5 | 3 |
  | rb8b MANIFEST-c3 | 3d0a6e7a | 3 |
  | rb8b MANIFEST-c4 | 7cdca7a3 | 2 |
  | rb9b | 0739889b | 28 (27 distinct and one duplicate line) |
  | rb9c | 07d34eae | 26 |

- **Cont list and machine:** cont list 38d8bbd3 (888 entries, 994 lines); live empty; gated.txt none; running-stages
  `none 2026-12-15T05:25:04Z` (da82a4fc).
- **Backup tip** by ls-remote: 53aa8af8.
- **The paper review's three nits**, as (lxiv) records them:
  - The diff adds 95 lines, not 89; 89 is the non-blank count. git's own diff counts +96/-19 (section 4).
  - The stamps: the 06:22:21Z DEPARTURE line's stat stamp 06:21:56Z governs (the start line, 06:34:22Z).
  - 6.3's dotnet-env label: applied in modules-1-command.txt (section 5.4).

## 2. S-7, departures, the first cont batch

- **S-7 (06:35:04Z).** Four copies were made in `b1/c3b/read`, each 0444 and cmp-equal:
  - `RB-9c-running-stages-da82a4fc.txt`;
  - `RB-9c-plan-937bedd9.md`;
  - `RB-9c-records-ce068b58.md`;
  - `RB-9c-notes-plan-57bbc491.md`.
- **DEPARTUREs written by `lib dep`** (actions-v13.log L7477-L7485): the RB-9 verifier's redirects ((lxii)); RB-9b's
  sed -i and slips ((lxiii)); the RB-9c paper writer's approximate stamp.
- **First cont batch 2026-12-15T06:35:51Z: 65 entries, HASHCHECK 65/65 OK** (L7486-L7687). It holds:
  - RB-9-actions.log 86977d11 and RB-9-report.md d5a8386d;
  - rb9-wf-output.md d352ad83, rb9b-wf-output.md 814a498a and rb9c-wf-output-paper.md f0764773;
  - rb9b's MANIFEST and its 27 files;
  - rb9c's MANIFEST and its 26 files;
  - the four S-7 copies;
  - the batch's own path list, `b1/notes/RB-9c-batch1-paths.txt`.

  The cont list became d397fc06 (953 entries).
- **running-stages rewritten at 06:36:05Z, in the wrong form** (see slip 4 in section 6).

## 3. Source and design check

- **src-r2 (06:36:24Z):** a `cp -a` of `b1/c3b/src` (checked first: `-c` 6 OK, and each file cmp-equal to
  `rb9c/read/o3b-*`). The draft diff's 7 hunks were then applied by inline `python3 -I -B`, each old text found exactly
  once:
  - VisitCallExpression.cs: 4 hunks;
  - FastCompiler.cs: 2 hunks;
  - Resolutions.cs: 1 hunk.
- **Equality with the drafts:** all six files are cmp-equal to `rb9c/draft-src`, and `src-sums-o3b-r2.txt` is
  cmp-equal to `rb9c/draft-src-sums.txt`.
- **Line ends:** `line-ends-o3b-r2.txt` gives CRLF 98/31 as at R2, BOM kept, final LF, RESULT OK.
- **`design-check-o3b-r2.md` efba9018** (73 lines; born 06:37:37Z, edited 06:37:48Z) maps each item to src-r2's lines:

  | Remake item | src-r2 lines |
  |---|---|
  | Item 2 ((lxiii)) | VCE L150-160, ahead of the captures at L161-162 |
  | Item 1 (SI-1) | VCE L278/L284/L293 (flag), L306-321 (spill), L324-335 (o3b's returns), L337-357 (Block) |
  | SI-5 | VCE L828-832 |
  | SI-9 | FC L109-112 and L294; VCE L286-288 |
  | SI-10 | RES L515-516 |

  Result: no deviation.
- **Procedure reading (design check section 5):** `b1/c3b/commit-id.txt` (aa899686, naming o3b) is already in the
  cont list. A cont-listed path is listed once only, so the file is not rewritten. o3b-r2's id is in
  `commit-id-o3b-r2.txt` c780f42c, and RB-10's commit folder files its own.
- **Cont batch before mk-tree:** 2026-12-15T06:38:05Z, 9 entries plus 4 HASHCHECKs (13 OK, L7694-L7739). The cont list
  became ff1a36ec.

## 4. Candidate and guards (06:38:18Z)

- **mk-tree:** `lib, mk-tree-v13.py, lib, lib` (L7740-L7743), then `clean-env - python3 -I -B mk-tree-v13.py ...`, with
  its output by `2>&1 | tee` into `mk-tree-o3b-r2.txt`. Result: rc 0, `6 OK`.
- **Checks on the commit:** its message is cmp-equal to `message-3b.txt` 7e558367 (unchanged under 126a), and 0 blobs
  mismatch.
- **The worktree** was unchanged before and after: HEAD 52425115, status 0.
- **Diff against the draft:** `o3b-to-o3b-r2.diff` differs from `rb9c/o3b-to-o3b-r2.draft.diff` in two ways only:
  - git's function context after each `@@`;
  - one blank line that git pairs as `-`/`+` where the draft keeps it as context.

  So git counts +96/-19 where the draft has +95/-18. The content is the same, since every blob equals the drafts.
- **Guards** (L7744-L7752, each output piped by tee):

  | Guard | Result | Record |
  |---|---|---|
  | pathguard | rc 0, `6 changed, 6 declared (incl. 0 deleted)` | `pathguard-o3b-r2.txt` 38711304 |
  | greps | rc 0, all five none | `greps-o3b-r2.txt` d37857b3, = o3b's bytes |
  | msgcheck | rc 0, (1)-(5) OK, labels none | `msgcheck-o3b-r2.txt` e1302130, = o3b's bytes |

- **Cont batch after mk-tree:** 2026-12-15T06:39:44Z, 8 entries, HASHCHECK 8/8 (L7756-L7786). It includes
  `compile-2-command.txt` 56c7db0c (exactly 10 of 44 `;`-segments changed: commit, build folder, out folder, label).
  The cont list became aff62718.

## 5. The gated runs (one at a time; nothing else on the machine)

### 5.1 c3b-compile-2 (compile check 2 of 6)

- **PREDICTION:** written at 06:39:56Z, naming L7787. The run was in the foreground.
- **Gate:** HELD and PASS at 06:40:07Z (load1 0.24). runs.tsv: rc=0, wall=109.6s.
- **`compile-2/logs/c3b-compile-2.out.txt`:** `c3b-compile-2 rcs: Broiler.JavaScript=0
  Broiler.JavaScript.Compiler.Tests=0 Broiler.JavaScript.Parser.Tests=0 Broiler.JavaScript.Integration.Tests=0
  shutdown=0 warnings=0 errors=0`.
- **Build output:** four `0 Warning(s) 0 Error(s)`; diagnostics 0 lines. hashes a2c0c8fb, `-c` OK.
- **As predicted.** Cleanup is in `cleanup-after-compile-2.txt` e90394c6.

### 5.2 c3b-dev2 (development check 2 of 3)

- **PREDICTION:** written at 06:42:45Z. The first launch call (06:42:55Z) was **refused by prestart** because
  running-stages had the wrong form (`b1/notes/RB-9-prestart.log`). Nothing ran, and the budget was not spent.
- **Relaunch:** running-stages was rewritten in the table form (68e28b20). The PREDICTION was restated at 06:43:53Z,
  and the second launch call followed (launcher pid 20736).
- **Wait:** in the foreground, by `timeout 590 tail --pid=20736`.
- **Run records:** gate PASS 06:44:05Z; exit rc=0 at 06:48:45Z; runs.tsv wall=279.9s; hashes 95aa5ff2, `-c` OK;
  check-step.rc 0; build warnings 0.
- **devcheck** (`b1/dev/c3b-dev2-devcheck.txt` cc76f24e) gives Result: CLEAN:
  - 26 DECISIVE and 106 EXPECT rows EQUAL (c3b3-01 function:2:2, c3b3-04 2:2, 3b-02 true:fn, 3b-08 number, 3b-14
    number);
  - 17 DIAG rows;
  - b1 probes 85 MATCH, 0 DIFF, and 1 EQUAL to the reference (105a); required OK;
  - exception lines 0.

  Its 155 non-comment lines equal c3b-dev1's.
- **V-1, read by hand:** every DIAG output has `# exit=0` except 3b-17. 3b-17 gives `Uncaught TypeError: undefined is
  not a function` from the snippet's line 7, then `# exit=1`. That is the answer admitted under 126a; it is a JS
  exception, not a process abort. No output has a Stack overflow, Aborted or System.*Exception line.
- **devcmp:**
  - against c3b-dev1 (`c3b-dev2-devcmp-c3b-dev1.txt` a5b49f5a): DEVCMP EQUAL;
  - against c3a-dev3 (`c3b-dev2-devcmp-c3a-dev3.txt` 8c81d0c0): DIFFERENT in exactly 3b-02, 3b-08, 3b-14 and 3b-17.
- **As predicted in every row.** Cleanup is in `cleanup-after-dev2.txt` d5948c2e.

### 5.3 c3b-diag-1 (128a's own gated run; budget one)

- **Command file:** `b1/c3b/diag-1-command.txt` f6245942, in the compile-check form. It works in this order:
  1. checks the snippet sums;
  2. archives o3b-r2 and builds Broiler.JavaScript;
  3. runs `rb9c/snippets-dev-r2` 3bd-01..04 as run_snippets does (`timeout 60 dotnet BroilerJS.dll --script-host`).
     The 60 s timeout is this command's own choice, since config-v13.sh is not read.
- **PREDICTION:** written at 06:51:07Z, naming L7963.
- **Gate and run:** PASS at 06:51:14Z; rc 0; wall 70.6s.
- **`.out.txt`:** `c3b-diag-1 build=0 snippets=4 shutdown=0 warnings=0 errors=0`. The snippet sums are 4 OK, and hashes
  caaa4ec6 checks `-c` OK.
- **Read by hand.** Each row's value is the edition's:

  | Row | Output | Exit | o3b's paper answer |
  |---|---|---|---|
  | 3bd-01-generator-store-after-arguments (item 1) | `=> object` | 0 | number |
  | 3bd-02-catch-pattern-eval-typeof-arguments (item 2, route 1) | `=> object` | 0 | ReferenceError |
  | 3bd-03-arrow-pattern-eval-typeof-arguments (route 2) | `=> object` | 0 | ReferenceError |
  | 3bd-04-own-parameter-default-eval-typeof-arguments (route 3) | `=> object` | 0 | ReferenceError |

- **As predicted.** Cleanup is in `cleanup-after-diag-1.txt`.

### 5.4 c3b-modules-1 ((lxii) SI-4; budget one)

- **Command file:** `b1/c3b/modules-1-command.txt` 474553bf, in the compile-check form. Every `c3b-compile-2` became
  `c3b-modules-1`, dn()'s dotnet-env label included (nit 3). It builds and tests
  Broiler.JS/Broiler.JavaScript.Modules.Tests.
- **PREDICTION:** written at 06:53:03Z, naming L8017.
- **Gate:** WAIT, then PASS at 06:53:31Z after 20 s (gate.log; load1 1.25 then 0.90). rc 0; wall 71.5s.
- **`.out.txt`:** `build=0 test=0 shutdown=0 warnings=0 errors=0 summary=Passed!  - Failed: 0, Passed: 193, Skipped: 0,
  Total: 193`. hashes d77ffdc1, `-c` OK.
- **vstest notices** (recorded): VSTEST_ARTIFACTS_DIRECTORY is not passed by dotnet_env, so vstest fell back to a
  user-private temporary folder (TMPDIR under the build tree, removed by the cleanup); the Blame collector wrote no
  sequence file.
- **As predicted.** The Total of 193 was not known on paper. Cleanup is in `cleanup-after-modules-1.txt`.

## 6. Slips of this stage (each logged when found; departures by `lib dep`)

1. A process substitution `<(...)` was used for one comparison at 06:36:41Z. It was redone by a pipe (DEPARTURE
   L7688-L7690).
2. Approximate stamps written by hand:
   - `06:37:2xZ` in the design-check reading line (DEPARTURE L7691-L7693; CORRECTION gives the stat stamps 06:37:37Z
     and 06:37:48Z);
   - `06:39:0xZ` in a dep text (actions-v13.log L7755), and a garbled `06:39:2xZ` phrase in the log line stamped
     06:39:26Z (CORRECTION line at 06:39:32Z);
   - `06:43:1xZ` with a guessed stamp (CORRECTION line at 06:43:48Z);
   - `06:5x` in the READING line stamped 06:56:58Z, and an approximate form in the text of the DEPARTURE at
     actions-v13.log L8070 (CORRECTION lines at 06:57:02Z and 06:57:12Z).
3. In the call that wrote `compile-2-command.txt`, two no-output comparisons went through `<(true)` and `/dev/fd/3`,
   and a transient `b1/c3b/read/x` (1871 bytes, mtime 06:39:09Z) was written by `> ... 2>&1`. x was removed at once
   (DEPARTURE L7753-L7755). The `;`-split comparison was retaken by an inline python read.
4. running-stages.txt was rewritten at 06:36:05Z as a free-text line, not the table row. prestart refused dev-c3b-dev2's
   first launch call (rc 1), and nothing ran. The refused state was S-7 copied (`read/RB-9c-running-stages-51fd2c25.txt`)
   and cont-listed, and the file was rewritten in the table form (DEPARTURE L7859-L7861).
5. A second process substitution, in the first-line comparison after devcheck. Its result was not printed, and it was
   redone by an inline python read (DEPARTURE L7912-L7914).
6. The src-r2 READING line said '5 hunks' and 'VisitCallExpression.cs 3'. A CORRECTION line makes these 7 and 4: SI-5
   is two hunks.
7. Three READING lines share their second with the change they read: 06:37:48Z (the design-check edit), 06:50:23Z
   (diag-1-command.txt) and 06:50:41Z (modules-1-command.txt). Each was written first, in the same call, but not in an
   earlier second as (lii) SI-8 asks (DEPARTURE L8068-L8070).

None of these changed an input, output, hash or object, and no gated result depends on them. No retake is proposed.

## 7. Close: backup and state

The backup and the final state are given in the stage log's last lines, which were written after this report was
staged. The report is not edited after the push; the log carries the push result.

## 8. Session points (recommendation first)

- **SP-R9c-6.** RB-10 gates o3b-r2 541ebb42 in a new commit folder, with its own `commit-id.txt` naming it and its own
  allow file. Step d is predicted stop=8 (3b-02, 3b-08, 3b-14, 3b-17, each against ref and prev; records L1096), and
  Q-155-86 is asked at RB-10's stop with 3b-17 beside the three designed moves.
  - *Not taken:* rewriting `b1/c3b/commit-id.txt`, which the cont list cannot list twice.
- **SP-R9c-7.** Record slips 1-6 as departures of RB-9c, with no retake.
  - *Not taken:* retaking any check (none depends on them).
- **SP-R9c-8.** c3b-diag-1's 60 s snippet timeout is recorded as the command file's own choice.
  - *Not taken:* reading config-v13.sh for SNIPPET_SECONDS ((xlviii)(4)).

## 9. Files of this stage

- **Candidate records under `b1/c3b`:**
  - `src-r2/` (6 files) with `src-sums-o3b-r2.txt` and `line-ends-o3b-r2.txt`;
  - `design-check-o3b-r2.md`;
  - `mk-tree-o3b-r2.txt`, `o3b-r2.diff`, `o3b-to-o3b-r2.diff`;
  - `pathguard-o3b-r2.txt`, `greps-o3b-r2.txt`, `msgcheck-o3b-r2.txt`;
  - `commit-id-o3b-r2.txt`.
- **Run folders and records under `b1/c3b`:**
  - `compile-2-command.txt` with `compile-2/`;
  - `diag-1-command.txt` with `diag-1/`;
  - `modules-1-command.txt` with `modules-1/`;
  - `cleanup-after-{compile-2,dev2,diag-1,modules-1}.txt`;
  - the `read/RB-9c-*` copies.
- **Development check under `b1/dev`:** `c3b-dev2/`, `c3b-dev2-devcheck.txt`, `c3b-dev2-devcmp-c3b-dev1.txt` and
  `c3b-dev2-devcmp-c3a-dev3.txt`.
- **Stage notes under `b1/notes`:** `RB-9c-actions.log`, this report, `RB-9c-batch1-paths.txt`,
  `RB-9c-dev2-launch.txt` (empty: the refused call), `RB-9c-dev2-launch-2.txt` and `RB-9c-backup/`.
