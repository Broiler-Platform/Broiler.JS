# RB-22 report: part A (the dated addendum to design-3e) and part B (commit 3e's gated steps; stopped at step c)

Stage RB-22 (B1_STAGE=RB-22), SJL-15.5 B-1 redo. Part A was written and closed by the addendum writer and the part-A
fixer and verified by the part-A verifier. Part B was run by the part-B implementer, who wrote this report: sections 0-7
before the closing backup push, sections 8-9 after it. Stage log: `b1/notes/RB-22-actions.log` (cited as "log Ln"; part
A is log L1-L24, part B log L25 on). The shared v13 log: `b1/notes/actions-v13.log` (cited as "AL Ln"). Paths are
relative to `sjl-rest2/s155/` unless they start with `/`. Every figure is read from a named file. Sums are SHA-256, the
first 8 hex digits unless given whole.

## 0. Result

- **Part A ACCEPTED** under ruling (lxxxvi). The addendum of record is version c1,
  `rb22/design-3e-addendum-2026-12-16-c1.md` 74f7eac1632a3fb4b9006a2b9362d4edb0b29a6d6968158588e8da6a2b84524b
  (375 lines, 0444, cont L5397). The part-A verifier passed it and raised no owner question. Part A's backup is
  4bf1f8bfd0dfa06064558d85bcd7bc0c2d7bda55 (log L22). The acceptance READING is log L27.
- **Part B STOPPED at step c, as the prediction's form 2 allowed.** The timing test failed its first taking at 9.2x
  (5068 ms for 2000 against 554 ms for 500; bound 8.0x). Its same-binary 35c rerun, inside the c3e-c run, passed in
  00:00:17.5100000. 3e has no leniency (STEPC_OWNER_IDS="3c"), so run-step wrote `c/STEPC.txt` `stop` and ended rc 10,
  and the stage stopped after c, as the brief and design-3e 6 require.
- **Steps a and b came out exactly as predicted**, equal row for row to 3d. Step c is equal to 3d on every row but the
  timing key, and c-35c is equal to 3d and `$REF` on all 7552 rows.
- **Q-155-110 is FILLED in its on-stop fail-then-pass form** (`b1/c3e-g/q-155-110-filled.md` ec7ccda5). It is not
  decided or asked here. It blocks 3e's step d. Its options, recommended first: "Host timing, continue (Recommended)",
  "Host timing, 3e to 3g", "Measure first".
- **No commit.** Steps d, e-eval-neg, e-annexb-neg and e-class-neg were not taken, and commit-candidate was not called.
  sjl-15-5 stays o3d 34e40da4a6091e5935650fb0a2aa585e0d5e4225. o3e 9c7a5dda stays dangling. The bundle stays 7b40d73a
  (head 34e40da4).
- No compile, development, diag or modules check was spent. Budgets left: compile 5, development 2, diag 0, modules 0.

| step | runs.tsv | SUMMARY (check-step.txt) | rows.tsv | vs b1/c3d-g | reading |
|---|---|---|---|---|---|
| a | rc=0 wall=341.4s maxrss=1604MB | `SUMMARY a stop=0 note=1374 rows=213926 rc=0` | f3242ad8 | equal (a) | readings/a-reading.txt |
| b | rc=0 wall=399.2s maxrss=792MB | `SUMMARY b stop=0 note=700 rows=107196 rc=0` | 11ca1730 | equal (b) | readings/b-reading.txt |
| c | rc=10 wall=320.1s maxrss=1380MB | `SUMMARY c stop=2 note=0 rows=7552 rc=10` | a44c6413 | line 412 only (the timing key) | readings/c-reading.txt |
| c-35c (in the c3e-c run) | (rerun) | `SUMMARY c-35c stop=0 note=0 rows=7552 rc=0` | 94df923a | equal (c), = `$REF/c` | readings/c-reading.txt |

## 1. Part A (log L1-L24; the brief's verifier record)

- **The writer** (log L1-L11): re-entry, the late DEPARTUREs of RB-21's verifiers (AL L24548, L24551, L24554, L24557),
  the S-7 copy `b1/notes/RB-22-running-stages-8a3592a7.txt` and a dated plan copy. The first cont batch was at
  2026-12-16T16:40:52Z, and running-stages.txt got the RB-22 row (81c3a020). The writer then wrote the addendum
  642cd921 (314 lines) and its two read-only work scripts with their outputs (`rb22/work/`, cont batch
  2026-12-16T16:50:57Z).
- **The fixer** (log L12-L24): it checked the three review lenses' findings against the files. It wrote the whole
  corrected text as version c1 at a new path, since the cont list lists each path once (DEPARTURE AL L24654). It
  recorded the writer's and lenses' slips late (AL L24621-L24651), listed c1 (cont L5397) and pushed part A's backup
  6332fdc6 -> 4bf1f8bf, a fast-forward. Version 642cd921 stays unchanged and superseded.
- **What the addendum says** (c1, as the verifier checked it):
  - It records 3d's observed answers on 3e-02, 3e-08, 3e-09 and 3e-22, and restates 3e's (145a). 3e-08's second field
    is object, the edition's answer. 3e-09 stays number, a non-node row at 3d and 3e, placed at 3g on R4's list. 3e-22
    has no move.
  - It lists the arrow-with-own-'var arguments'-and-no-block-function move as a 3e answer change: 9 -> 1 and 2 -> 1,
    node TypeError, away to away, gated reach 0. The family goes to 3g with R-3e-9 (146a, under 142a).
  - It carries the ModelFacts cite correction (L492-494 at o3d; L539-543 at o3e), and resolves design L578-579 against
    expected.tsv on 3e-08.
  - Its section D confirms on paper that design-3e 9's step predictions stand, since no answer of 145a/146a reaches a
    gated input.
- **The verifier** (independent, read only): every quote, table cell, reach count and code cite checked, and both
  writer scripts reproduced byte for byte. Its problems change no answer, prediction, admit or allow row, or carried
  item, and need no owner. Part A's backup 4bf1f8bf holds 17 files under `sjl155-backup/`, 0 wf-output, with blobs equal
  to `b1/notes/RB-22-A-backup/staged-sha256.txt`. Cont after part A: 98c38a2c (5198 entries).
- **Part A's DEPARTUREs:** AL L24548-L24557 (4, late, RB-21's verifiers); AL L24596, L24621-L24651 (12, late, the
  writer and the facts lens); AL L24654, L24657, L24679, L24682 (the fixer). Log L24 counts 15 of the writer's and
  fixer's own.

## 2. Part B: re-entry, acceptance and filing (log L25-L33)

- **Re-entry** (log L26; read 2026-12-16T17:25:30Z-17:25:46Z): every value matched the brief.
  - Lists: records b42afa28; v13 list ce7bddb5 (26 entries, `-c` 0 lines); v13 MANIFEST 69a6ef19; admit 57368f73;
    `$REF/MANIFEST.sha256` 93158930 and $REF's seven hashes.txt (0 lines each).
  - cont-check `cont list OK: 98c38a2c... 5198 entries` (pair AL L24708-L24709); live empty (AL L24710-L24712).
  - Worktree: sjl-15-5 = HEAD = o3d, porcelain --ignored 0 lines. o3e is a commit with tree 92225fbd, one parent o3d,
    on no branch. Its message is cmp-equal to message-3e-c1.txt a103d0bd, and its diff names to paths.txt 2e269cd7.
  - Machine: gated.txt `none 2026-12-16T15:56:17Z`; no build tree, suite or b1/c3e-g; no dotnet, node, tail or v13
    process.
  - Remote: ls-remote at re-entry (`b1/notes/RB-22-B-lsremote-reentry.txt` c3b0e03d): backup tip 4bf1f8bf (= part A's),
    main 18345e2b, 0 sjl-15 refs. Bundle 7b40d73a, head 34e40da4.
- **Acceptance READING** (log L27): (lxxxvi)'s condition met (verifier passed, no owner question). The paper check
  `b1/c3e-paper/paper-check-rb22.md` 3311dd35 reads stop_needed false. Its two wording corrections were taken: no
  copies of message, paths or deleted (RB-19 made none), and no separate launch for the 35c rerun.
- **Folder READING** (log L28). Then the filing (log L29, at 2026-12-16T17:26:38Z), after HASHCHECK OK of
  `b1/c3e/commit-id-o3e.txt` (AL L24715) and of the staged allow file (AL L24718):
  - `b1/c3e-g/commit-id.txt` 92910c1c, a byte copy (`3e^I9c7a5dda...$`, 44 bytes);
  - `b1/c3e-g/allow-prev.txt` 26912362, by cp -p, cmp -s equal (ruling (lxxxv));
  - the S-7 copy `b1/c3e-g/read/RB-22-running-stages-81c3a020.txt` and `b1/c3e-g/read/RB-22-notes-plan-0c2df1c9.md`,
    both 0444.
- **First cont batch** at 2026-12-16T17:26:57Z (log L30), before the first gated launch. It listed those four files,
  the paper check and the re-entry ls-remote output. Cont list 9762bb54 (5204); HASHCHECK OK 6 of 6 (AL L24730-L24745).
- **running-stages.txt:** the RB-22 row (81c3a020) stood. It names part B's gated steps, so it was not rewritten at
  part B's start.
- **Cleanup before a** (log L31): `b1/c3e-g/cleanup-before-a.txt` 32f42bde (both trees absent).

## 3. The gated steps (log L32-L50)

Each step had a PREDICTION line fixing every prior-folder figure it names, stamped in an earlier second than its launch
call's first V13CHECK. It then had a RUN FORM line with the exact text (`bash -c "$CMD"`, no script file), the pair
lib+launch-v13.sh, launch-v13.sh's own stdout line logged, and one foreground wait of
`timeout 590 tail --pid=<launcher> -n 0 -f b1/notes/trailers.txt | wc -c` followed by a tail of launch-events.log. Then
came the end line, a reading under `b1/c3e-g/readings/`, the pair lib+cleanup-v13.sh and the cleanup.

Launch form (step a; b and c differ only in label, step and out):
`cd $S && env -u A3_PREV_LABEL -u A3_A_LABEL -u B1_LABEL -u B1_DEV_SNIPPETS
B1_LIST_SHA256=ce7bddb5eb0c72d02c10631b6e7e4325b0c71aea6d160720e925df9c9f81f1bc B1_STAGE=RB-22 A3_PREV=$S/b1/c3d-g
A3_ALLOW=$S/b1/c3e-g/allow-prev.txt B1_COMMIT_ID=3e B1_PROBES=$S/b1/inputs/b1probes-86
B1_SNIPPETS=$S/b1/inputs/snippets-d-82 bash $V/launch-v13.sh c3e-a a 9c7a5ddaacead9d2ae993404b62abda1e0d6ac7a
$S/b1/c3e-g/a`.

| step | PREDICTION (log line) | launch pair | pid | start -> exit | hashes.txt | cleanup after |
|---|---|---|---|---|---|---|
| a | 17:27:43Z (L32; CORRECTION L33) | AL L24750-L24751, 17:27:55Z | 10003 | 17:28:04Z -> 17:33:46Z rc 0 | 267b8e5c (27) | 2bcdb9c4 (1657 + 238 MiB) |
| b | 17:34:56Z (L39) | AL L24793-L24794, 17:35:03Z | 12548 | 17:35:10Z -> 17:41:50Z rc 0 | 197d964d (62) | e88b1a43 (2013 + 238 MiB) |
| c | 17:42:43Z (L45) | AL L24836-L24837, 17:42:50Z | 16940 | 17:42:56Z -> 17:48:17Z rc 10 | 4e268852 (31); c-35c a3d70154 (11) | f416a378 (1745 MiB) |

**Every step:**
- The check-step.txt header reads prev=`<abs>/b1/c3d-g/<step>`, admit 57368f73 and allow `<abs>/b1/c3e-g/allow-prev.txt`
  26912362.
- env.txt names B1_LIST_SHA256=ce7bddb5, `A3_PREV=<abs>/b1/c3d-g`, `A3_ALLOW=<abs>/b1/c3e-g/allow-prev.txt`,
  `A3_ALLOW sha256 26912362...` and `A3_ALLOW listed by 2026-12-16T17:28:04Z (cont-recorded), the commit's first launch
  2026-12-16T17:28:04Z`.
- It also names commit id 3e from `b1/c3e-g/commit-id.txt` 92910c1c, and `parent 34e40da4...; previous folders taken
  at 34e40da4...` (no docs hop).
- Frozen 5 and Frontend freeze OK; WARNINGS new=0; archive commit 9c7a5dda.

**The steps:**
- **a:** NOTE 1374 (a|K 675, a|P 699), all against the reference. The NOTE lines fa269b11 equal c3d-g/a's, with 0
  against 3d. INFO 0; check-stops empty; 0 InvalidOperationException rows. rows.tsv f3242ad8 equals c3d-g/a's
  (cmp-equal).
- **b:** NOTE 700 (698 b|dump, 2 b|unclassified). The NOTE lines c44646cf equal c3d-g/b's, with 0 against 3d. INFO 0.
  rows.tsv 11ca1730 (233 b|test rows) equals c3d-g/b's, so the prepared hashes are unchanged (139a). tests.rc is 0 for
  Compiler, Integration, Modules and Portable. classify-ref(-k) 05a958f6, classify-prev(-k) d9d1ae81, codes-K 4fdc1c51,
  codes-P ba1161e7, codes-aid d9278f76 and codes-ids 809f9e24 each equal c3d-g/b's.
- **c:** the stop; section 4.

Walls: a 341.4s (3d 365.6s), b 399.2s (3d 368.9s), c 320.1s with the rerun (3d 254.9s). Wall is not a gated figure;
recorded only.

## 4. The step-c stop and Q-155-110 (log L48-L50)

- **check-step:** `c/check-step.txt` 1e1d95a9 reads `SUMMARY c stop=2 note=0 rows=7552 rc=10`. Its two STOP lines are
  the one key `c|Broiler.JavaScript.Compiler.Tests|...DeclarationDenseSourceTests.ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount`:
  - `ref=['Passed'] now=['Failed'] (not in the list)`;
  - `prev=['Passed'] now=['Failed']`.
- **The STEPC line:** `STEPC fail-then-pass first=9.2 (5068/554) rerun=passed (00:00:17.5100000) outside 90a's scope
  (commit 3e): the 35c/73a stop`. `c/STEPC.txt` a11c3d91 reads `stop`; `c-35c/STEPC.txt` f64bd67c holds the STEPC line.
- **The first taking:** `c/timing.txt` 2afa8512 reads `outcome=Failed duration=00:00:24.0340000` and
  `times wide=2000 wideMs=5068 baselineMs=554 baseline=500 ratio=9.2`. tests.rc: Compiler rc=1, Parser rc=0,
  Integration rc=0.
- **The rerun:** run-step.log reads `step c: timing-only`, then `rerun on the same binaries into <abs>/b1/c3e-g/c-35c` at
  2026-12-16T17:47:55Z. `c-35c/check-step.txt` 32afa293 reads `SUMMARY c-35c stop=0 note=0 rows=7552 rc=0`
  (rerun-keys=1, overlay `<abs>/b1/c3e-g/c`). `c-35c/timing.txt` 8346759d reads
  `outcome=Passed duration=00:00:17.5100000`. `c-35c/rows.tsv` 94df923a equals `b1/c3d-g/c/rows.tsv` and
  `$REF/c/rows.tsv`.
- **Every other step-c row as at 3d:** `c/rows.tsv` a44c6413 differs from c3d-g/c's in line 412 only.
  Issue966InertEvalTimingTests passed.
- **History** (re-read from each redo commit folder's c/timing.txt at 2026-12-16T17:48:44Z): before this taking, 3 of
  10 first takings failed (c1-taking1-111a 8.1, c3a-r 8.3, c3c-g 9.4) and passed their rerun. With this taking it is 4
  of 11. The design's 'about 1 in 3' cost of a stop came to pass.
- **The stop rule:** the stage stopped by its own rule (brief; design-3e 6 L616-617). run-step does not block d itself,
  and commit-candidate would refuse c through stepc_owner (paper check section 6). No step d, no e step and no
  commit-candidate were run.
- **Q-155-110 filled** (log L49): `b1/c3e-g/q-155-110-filled.md` ec7ccda5 (80 lines, 0444), from design-3e dbd571f5
  L934-948. The draft's words are kept and only the placeholders replaced: `<ratio>` 9.2, `<wide>` 5068, `<base>` 554,
  `<duration>` 00:00:17.5100000.
  - Options as drafted: "Host timing, continue (Recommended)", "Host timing, 3e to 3g", "Measure first".
  - Blocks 3e's step d.
  - Costs (the session's note): options 1 and 2 need a v13 fix stage (the owner route per commit, self-tests, a new
    list) and a carry of 3e's a-c, as design-3e 6 L619-623 says. Option 3 is a measurement outside 3e's budgets
    (diag 0, modules 0).
  - Not asked, not decided. No question was drafted from Q-155-115.

## 5. Not taken

- Steps d, e-eval-neg, e-annexb-neg and e-class-neg; commit-candidate; the label map; the bundle; any worktree move.
  The allow file's seven step-d rows were not read by any step taken.
- No allow row or admit change; no hashed or frozen file edited; no step retaken; no by-hand launch for the 35c rerun.
- No by-hand dotnet or node; no by-hand read of config-v13.sh; no fetch (ls-remote only); no background loop or poll;
  no wrapper script file; no check-step by hand; no by-hand v13 call during a live gated run.
- No push of sjl-15-5, no PR and no CI.

## 6. Departures and slips of part B

Each was recorded by `lib dep` after the run's exit line and before its cleanup (pair lib+lib first). Each is also
corrected in the stage log.

1. **AL L24790 (DEPARTURE 2026-12-16T17:34:22Z).** Typed times in the stage log around c3e-a's launch:
   - the PREDICTION line (log L32) held a typed placeholder `A3_ALLOW listed by 2026-12-16T17:2x...`, corrected
     before the launch (log L33);
   - the LAUNCH line (log L35) cited the PREDICTION and CORRECTION stamps typed from memory (17:27:36Z, 17:27:4xZ),
     corrected during the run to 17:27:43Z and 17:27:48Z (log L36).
2. **AL L24833 (DEPARTURE 2026-12-16T17:42:10Z).** The LAUNCH c3e-b line (log L41) cited its pair as AL L24812-L24813,
   which a grep took from launch-v13.sh's own in-run V13CHECKs. The pair is AL L24793-L24794, as the PREDICTION gave
   (CORRECTION log L42).
3. **AL L24877 (DEPARTURE 2026-12-16T17:48:51Z).** The RUN FORM c3e-c line (log L46) stated `b1/c3e-g/c-35c` absent
   before the find that showed it (0) ran in the same call.

Also noted in the log, not separately recorded by dep:
- the first re-entry `git bundle list-heads` used a relative path under `git -C` and failed; it was redone with the
  absolute path (log L26);
- the Q-155-110 fill's sentence on Issue966InertEvalTimingTests was written before its read in the closing call,
  which confirmed it (log L49).

No gated result, input, hash or object depends on any of these, and no retake is proposed.

## 7. Session points (none decided here)

- **SP-1:** accept AL L24790, L24833 and L24877, with the CORRECTION lines log L33, L36 and L42, as departures with no
  retake.
- **SP-2:** ask Q-155-110 as filled (`b1/c3e-g/q-155-110-filled.md` ec7ccda5). It blocks 3e's step d. Options 1 and 2
  need a v13 fix stage before d (the per-commit owner route), and option 3 a measurement outside 3e's budgets.
  `b1/c3e-g` holds a, b, c and c-35c, which a continuing stage would carry (RB-16/16b's form).
- **SP-3:** the next stage's first cont batch lists this report and this log as they finally stand, and a dated copy
  of `b1/notes/plan.md` (backup-v13.sh appends to it).
- **NEXT_Q:** Q-155-110 filled, to be asked; Q-155-106 reserved; the next new number is Q-155-115.

## 8. Backup and close (log L52-L57)

- **Close order ((liv) SI-2):** the pair lib+lib, then HASHCHECK of `trailers.txt` OK 46abfaae (AL L24923-L24925,
  2026-12-16T17:52:31Z), then the message `b1/notes/RB-22-B-backup/backup-message.txt` 67c7a72d. It has 16 lines,
  its last two cmp-equal to trailers.txt, and 0 body lines matching msgcheck (4)'s paths, `@` or a label.
- **Step-file names compared with commit 3d's backup list before staging ((liv) SI-3):**
  `b1/notes/RB-22-B-backup/stepfile-compare.txt` 3936a95e.
  - 3d had 211 step-folder files; this list has 72; 58 are in both.
  - 153 are absent here: all of d and the three e steps, their cleanup records and readings, commit-candidate.txt, the
    label map and its sum, and 3d's three read/ copies. No step d or e ran and no commit was made.
  - 14 are here and not in 3d's list: allow-prev.txt, c/STEPC.txt, c-35c's nine records (in 3c's selection),
    q-155-110-filled.md and this stage's two read/ copies.
- **File list:** `files.txt` cd5212bd, 85 paths, 0 wf-output paths. Staged sums: `staged-sha256.txt` de4d3f0b (85).
  Every staged file was cmp-equal to its source, and the staged set equals files.txt.
- **Hygiene and remote check:** `backup-v13.sh --no-push` gave hygiene OK (`hygiene-no-push-1.txt` afdf42a9).
  ls-remote before the push gave 4bf1f8bf, part A's tip (`lsremote-before-push.txt` c3b0e03d).
- **Push:** `backup-v13.sh`, rc 0 (`backup-push.txt` 4811c382; stderr `backup-push-stderr.txt` fd2b92fa, 295 bytes:
  the remote's moved-repository notice and the push line `4bf1f8bf..dc5222fc`).
  - Backup commit **dc5222fc7ef6003754a22bc27251be206e3c73c9**, tree 87de72f8. Its parents are 4bf1f8bf and o3d
    34e40da4 (sjl-15-5's head).
  - A fast-forward 4bf1f8bf..dc5222fc (merge-base --is-ancestor OK); ls-remote afterwards was equal.
  - The tree holds 85 files, all under `sjl155-backup/`, with 0 wf-output paths. Every blob equals
    staged-sha256.txt, and the message is cmp-equal.
  - The staging folder was removed after the checks.
  - backup-v13.sh appended its line (17:53:44Z) to `b1/notes/plan.md`, which now reads afb309e2 (57 lines).
- **What the backup carries:** the stage log's lines 1-53 (staged 65330381); this report's sections 0-7 (staged
  f34e5231); `b1/notes/plan.md` as 0c2df1c9, before backup-v13.sh's append; the commit folder's records; the paper
  check; part A's four post-push backup records; the cont list 25108942.
- **Two more slips at the close,** each recorded by lib dep at the time, between runs:
  - AL L24934: the push call printed `rc 0` with a `printf rc %s "$?"` status print;
  - AL L24937: the post-push check call ended with a stray `| cmp - <(true) 2>&1 | head -0`. It printed and wrote
    nothing, and the blob compare was redone through one pipe (0 lines).
  These add to section 6. No result depends on either.
- **Close cont batch** at 2026-12-16T17:54:26Z: the eight RB-22-B-backup records.
  - Cont list **d737a95194d764f715177b03d3206bae58f3efde94a2d5664fe06fb84eedd9d6** (5224 entries).
  - HASHCHECK OK 8 of 8 (AL L24947-L24968).
- **running-stages.txt** reads `none 2026-12-16T17:54:37Z` (b12e797b). The in-stage state 81c3a020 was cmp-equal to
  its listed S-7 copy (cont L5408) just before.
- **Left for the next stage's first batch:** this report and the stage log as they finally stand, and a dated copy of
  `b1/notes/plan.md` (afb309e2).

## 9. Final state (log L58)

- **sjl-15-5 = 34e40da4a6091e5935650fb0a2aa585e0d5e4225 (commit 3d)** in `/home/user/js-sjl155`. The worktree is
  clean, and the branch has never been pushed. o3e 9c7a5dda is dangling, as made.
- **Main checkout:** 18345e2b, porcelain 0. Broiler.VM: 731c0afc, porcelain 0.
- **Backup branch** `claude/busy-lamport-m3yprr-sjl155-backup` = dc5222fc. Bundle `b1/bundle/sjl-15-5.bundle`
  7b40d73a, head 34e40da4.
- **Machine:** gated.txt `none 2026-12-16T17:48:17Z`; launch-events.log 338 lines. Nothing is live: no build tree,
  suite, staging folder or stray file.
- **actions-v13.log for part B:** L24708-L24973 hold 213 V13CHECK, 48 HASHCHECK and 5 DEPARTURE (L24790, L24833,
  L24877, L24934, L24937), with 0 FAIL or REFUSED.
- **Commit folder `b1/c3e-g`** holds a, b, c, c-35c, commit-id.txt, allow-prev.txt, four cleanup records,
  q-155-110-filled.md, two read/ copies and three readings. It is the carry for 3e's later steps if the owner's answer
  continues 3e.
- **Owner questions:** Q-155-110 filled, to be asked by the session; it blocks 3e's step d. Q-155-106 reserved. The
  next new number is Q-155-115.
- **Session points** (section 7) widened: SP-1 also takes AL L24934 and L24937 as departures with no retake.

## 10. Review fixer (stage log lines 59-79 and on)

Three review lenses read part B: moves (1 nit), gate-procedure (3 should-fix, 3 nits) and commit-and-hygiene (no
finding). Each finding was checked against the files, actions-v13.log, the journal and the agent transcripts. Every
finding holds. None changes a step result, a prediction, an allow row, the stop at step c or Q-155-110. Nothing was
built, run, launched or committed; o3e 9c7a5dda stays dangling and sjl-15-5 = o3d 34e40da4.

- **Late DEPARTUREs** (lib dep, each after its pair lib+lib, stamped 2026-12-16T18:04:16Z; log line 64):
  - AL L24994: the part-A verifier's six read-only slips (its V-3), which part B was to record before its first cont
    batch and did not (CORRECTION 1, log line 66).
  - AL L24997: the paper checker's `wc -l ... v13/scripts/*.sh` at 17:17:34Z, which printed config-v13.sh's line
    count (CORRECTION 2).
  - AL L25000: the gate-procedure lens's own write of a 683-line transcript extract outside sjl-rest2, at
    `/root/.claude/projects/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/tool-results/ignore-not-written.txt`
    (07dbd836; CORRECTION 3).
  - AL L25003: the moves lens's slips (process substitution, `; echo`, `| head -0`, plain cmp; CORRECTION 4).
  - AL L25006: the implementer's plain `cmp` of `b1/c3d-g/a/rows.tsv` with itself at 17:27:25Z (CORRECTION 5).
- **Section 6 and SP-1 widen** to these five. Sections 6, 8 and 9's counts over AL L24708-L24973 stand for that range.
- **Hygiene 3-4 forms in part B** (CORRECTION 6): about 20 stamp-print calls and 13 `--- ` heading lines in
  `b1/c3e-g/readings/c-reading.txt`; left to the session's ruling, not recorded as departures.
- **Q-155-110's history** (moves nit): '3 of 10' is correct as a count of earlier first takings; with this taking it
  is 4 of 11, which the filled file states in its notes only. The filled file is not edited.

Session items (none decided here; log lines 72-79):

- **fix SI-1:** accept AL L24994, L24997, L25003 and L25006 as late departures with no retake, with SP-1's five.
- **fix SI-2:** readers that list or count `v13/scripts` name files explicitly, never a `*.sh` glob.
- **fix SI-3:** accept AL L25000; the session decides whether the harness-side extract file is removed.
- **fix SI-4:** the ruling on hygiene 3-4 names part B's instances and this fixer's one stamp print (log line 63).
- **fix SI-5:** ask Q-155-110 in the filled words; the session may add '(4 of 11 with this taking)' in its own note.
- **fix SI-6** (replaces SP-3): the next stage's first cont batch lists this report and the stage log as they stand at
  this fixer's close, a dated copy of `b1/notes/plan.md`, and its own S-7 copy of running-stages.txt.
- **NEXT_Q:** Q-155-110 filled, to be asked (SP-2; it blocks 3e's step d); Q-155-106 reserved; next new Q-155-115.
