# RB-11 report: commit 3b's seven gated steps retaken under answer 129a, and commit 3b

Stage RB-11 (B1_STAGE=RB-11), SJL-15.5 B-1 redo. Written by the implementer, sections 0-7 before the
closing backup push; sections 8-9 after it. Stage log: `b1/notes/RB-11-actions.log` (cited below as
"log Ln"). Every figure below is read from a named file; sums are SHA-256 (first 8 hex unless given whole).

## 0. Result

- **COMMIT 3b MADE.** `sjl-15-5` was fast-forwarded by `commit-candidate-v13.sh` from R2
  `524251153003ded79b3bb84b2d83f20ff719e410` to o3b-r2 `541ebb420a0f28a27d2f58e04be6d204b8badc87`
  (tree `a67ab82c4b9ded58e5c05298dad423107e80d178`, one parent R2; the gated object itself, never amended;
  6 files changed, 856 insertions, 30 deletions). It is not pushed. Record: `b1/c3b-r/commit-candidate.txt`
  1030ad17 (log L46).
- All seven gated steps were taken in the new commit folder `b1/c3b-r` (labels `c3b-r-<step>`) under list
  `91cb181a`, A3_PREV `b1/c3a-r` and A3_ALLOW `b1/c3b-r/allow-prev.txt` (85aa484b, 4 rows). Each run ended
  rc 0 with check-step.rc 0, **exactly as predicted**. No stop, no owner question drafted.
- Label map `b1/c3b-r/label-map.txt` ec12c563 (identity; step c passed at its first taking, so no c-35c).
- Bundle `b1/bundle/sjl-15-5.bundle` d5511774fcac0a3a787a28f84dc82b691ba581a3794693701f817f578c1abec5
  (498029060 bytes), head 541ebb42, made by commit-candidate's own create-beside / verify / mv -f step and
  logged in commit-candidate.txt.
- No compile, development, diag or modules check spent (3b budget unchanged: compile 4, development 1,
  diag 0, modules 0).

| step | run (runs.tsv) | SUMMARY (check-step.txt) | rows.tsv | reading |
|---|---|---|---|---|
| a | rc=0 wall=292.2s | `SUMMARY a stop=0 note=1374 rows=213926 rc=0` | f3242ad8 = c3a-r/a = c3b-g/a | readings/a-reading.txt dec53223 |
| b | rc=0 wall=307.2s | `SUMMARY b stop=0 note=700 rows=107196 rc=0` | 11ca1730 = c3a-r/b = c3b-g/b | readings/b-reading.txt 76e443c1 |
| c | rc=0 wall=223.8s | `SUMMARY c stop=0 note=0 rows=7552 rc=0` | 94df923a = c3a-r/c-35c = c3b-g/c = $REF/c | readings/c-reading.txt 5a23828f |
| d | rc=0 wall=2753.6s | `SUMMARY d stop=0 note=191 rows=111716 rc=0` | a768671a = c3b-g/d; vs c3a-r/d 4 lines | readings/d-reading.txt 3f8940e9 |
| e-eval-neg | rc=0 wall=523.8s | `SUMMARY e-eval-neg stop=0 note=0 rows=694 rc=0` | 5321421e = c3a-r = $REF | readings/e-eval-neg-reading.txt 1f9204e3 |
| e-annexb-neg | rc=0 wall=1593.6s | `SUMMARY e-annexb-neg stop=0 note=0 rows=2102 rc=0` | b4c9c12e = c3a-r = $REF | readings/e-annexb-neg-reading.txt ef055f7f |
| e-class-neg | rc=0 wall=4076.6s | `SUMMARY e-class-neg stop=0 note=0 rows=5924 rc=0` | da520194 = c3a-r = $REF | readings/e-class-neg-reading.txt 022bd864 |

## 1. Re-entry (log L2)

Read 2026-12-15T10:18:37Z-10:18:58Z. broiler.js main 18345e2b porcelain 0; worktree `/home/user/js-sjl155`
on `sjl-15-5` = R2, `status --porcelain --ignored` 0 lines; o3b-r2 a commit, tree a67ab82c, one parent R2,
dangling (`branch -a --contains` 0); its message cmp-equal (pipe) to `b1/c3b/message-3b.txt` 7e558367,
whose last two lines equal `trailers.txt` 46abfaae; `diff --name-only R2..o3b-r2` cmp-equal to
`b1/c3b/paths.txt` b84cd60f (6 M); deleted.txt empty. v13 list 91cb181a -c 26 OK; v13 MANIFEST e014fa8d
-c 44 OK; `$REF/MANIFEST.sha256` 93158930 -c 14 OK; cont list OK cd2aa9a8 (1094); live empty;
pin-check rc 0 (`b1/notes/RB-11-pin-check-20261215.txt` 7f4b3f5b; differs from RB-10's only in the list
line). gated.txt `none 2026-12-15T08:41:58Z`; no c3b-r line in launch-events.log; build tree, suite and
staging absent; ls-remote backup tip 338472207847acdfc0ab71173533e707b181e879 (as expected).

## 2. Records and filing before the first launch (log L3-L6)

- S-7: running-stages.txt as found (50c5acee, `none 2026-12-15T09:57:04Z`) copied to
  `b1/c3b-r/read/RB-11-running-stages-50c5acee.txt` (0444) before its rewrite.
- Dated copies: `b1/notes/RB-11-notes-plan-c949cbe2.md`, `RB-11-plan-c69badea.md`,
  `RB-11-records-ffd4e7e9.md`.
- `b1/c3b-r/commit-id.txt` c780f42c: byte copy of `b1/c3b/commit-id-o3b-r2.txt` (one line
  `3b<TAB>541ebb42...`, LF; also equal to c3b-g's). Not `b1/c3b/commit-id.txt` (names o3b).
- `b1/c3b-r/allow-prev.txt` 85aa484b: byte copy of `v13/work/fix9-close/allow-prev-3b-retake-draft-2.txt`
  ((lxviii)(3)). No message, paths or deleted copies were made (commit-candidate took the listed originals).
- allow-check (`clean-env - python3 -I -B check-step-v13.py allow-check`, after lib, lib, check-step
  V13CHECKs): `ALLOW OK ... rows=4 sha256=85aa484b...` -> `b1/c3b-r/allow-check-1.txt` 38b796be.
- Row check (shell and awk over pipes) -> `b1/c3b-r/allow-rows-check.txt` 37aab663: RESULT OK 4 of 4.
  Each prev equals `$REF/d` and `b1/c3a-r/d` at rows.tsv L310, L316, L322, L325; each new equals
  `b1/c3b-g/d` there; each admitted by admit-v13.tsv:2333..:2336; fields 1-4 (1b94454b) equal admit
  L2333-2336 with `exact:` stripped (1b94454b).
- First cont batch 2026-12-15T10:21:06Z, BEFORE the first launch (log L5): 17 files (v13-fix9-actions.log
  45bfadcd; the five v13-fix9-backup records 883c0bba, b9070eb7, 5dd69ab0, afdf42a9, 15b4980e; the three
  dated copies; the S-7 copy; v13fix9-wf-output.md 7579e62a; the pin-check; the paper check 2423d010;
  commit-id, allow file and its two checks); cont list afdf6d6f (1111); HASHCHECK 17 of 17 OK.
- running-stages.txt rewritten in table row form, first column RB-11 (b8bc27de, log L6).
- Cleanup before a: `b1/c3b-r/cleanup-before-a.txt` 32f42bde (both absent).

## 3. The seven steps (log L7-L43)

Each step: a PREDICTION line in an earlier second than its launch call's first V13CHECK (naming that
actions-v13.log line); a RUN FORM line holding the exact command (`bash -c "$CMD"`, no script file); the
pair lib+launch-v13.sh; launch-v13.sh's own stdout line logged; a foreground wait by
`timeout 590 tail --pid=<launcher> -f /dev/null` (one tail of launch-events.log per wait call); an end line;
a reading file; the pair lib+cleanup-v13.sh and cleanup. Launch form (step a; the others differ only in
label, step and out): `env -u A3_PREV_LABEL -u A3_A_LABEL -u B1_LABEL -u B1_DEV_SNIPPETS
B1_LIST_SHA256=91cb181a... B1_STAGE=RB-11 A3_PREV=$S/b1/c3a-r A3_ALLOW=$S/b1/c3b-r/allow-prev.txt
B1_COMMIT_ID=3b B1_PROBES=$S/b1/inputs/b1probes-86 B1_SNIPPETS=$S/b1/inputs/snippets-d-82 bash
$V/launch-v13.sh c3b-r-a a 541ebb42... $S/b1/c3b-r/a` (log L9).

- **a** (log L8-L12): hashes 174c5ff2 (27, 0 bad); STOP 0, NOTE 1374 (a|K 675, a|P 699, all citing
  admit-v13.tsv), INFO 0; 0 allow-file NOTEs; 0 InvalidOperationException rows; NOTE lines equal to
  c3a-r-a's and c3b-a's (fa269b11); env.txt names commit id 3b from b1/c3b-r/commit-id.txt c780f42c and
  `A3_ALLOW listed by 2026-12-15T10:22:02Z (cont-recorded), the commit's first launch 2026-12-15T10:22:02Z`.
- **b** (log L13-L17): hashes d9bc7ece (62); STOP 0, NOTE 700 (698 b|dump, 2 b|unclassified), INFO 0;
  tests.rc 0 for Compiler, Integration, Modules, Portable; 233 b|test rows, none Failed or Skipped; the four
  classify unclassified.tsv files, codes-K/P/aid, classify-ref.txt and classify-prev.txt equal to c3b-g's
  and c3a-r's.
- **c** (log L18-L22): hashes 8c689c8a (30); STOP 0, NOTE 0, INFO 0; tests.rc 0 for Compiler, Parser,
  Integration; previous folder b1/c3a-r/c-35c by label map c9f5ff20.
- **d** (log L23-L28): see section 5.
- **e-eval-neg** (log L29-L33): hashes 61c97ccd (26); 660 passed / 34 skipped; run_test262 rc=0.
- **e-annexb-neg** (log L34-L38): hashes 233ef810 (26); 1999 passed / 99 skipped / 4 failed
  (block-decl-func-skip-arguments.js and script-decl-lex-collision.js, original and terser, as at 3a and
  $REF); 80 rows name existing-block-fn-update, all passed; stop=0, so no recurrence of the lost 3b's rows.
- **e-class-neg** (log L39-L43): hashes 9be8444d (26); 5144 passed / 747 skipped / 33 failed.
- Every step: WARNINGS new=0; frontend freeze OK; watchdog consumption-peak 1615-2035 MiB, FLAG only
  ((xxviii)). The e steps were 3b's first sight of them; each equals 3a's and the reference's rows.

## 4. Step c

The timing test `ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount` passed at its first taking in
14.507 s (`b1/c3b-r/c/timing.txt`): form 1 of the prediction. No c-35c, no STEPC.txt; 90a was not invoked.
Earlier takings, for the record: c3b-g 15.988 s; c3a-r first 18.911 s failed (ratio 8.3), rerun 13.341 s;
c3a 14.965 s.

## 5. Step d by key (log L23-L28; readings/d-reading.txt 3f8940e9)

- `SUMMARY d stop=0 note=191 rows=111716 rc=0` (check-step.txt b3478771); hashes 9c697907 (117, 0 bad).
- NOTE 191 = 118 d|probe + 36 d|vec + 37 d|snippet. 187 cite admit-v13.tsv against `$REF` (125a's 29 at
  L2304-L2332 and 129a's 4 at L2333-L2336, once each); 4 are against 3a, `allowed` by
  `b1/c3b-r/allow-prev.txt:1`..`:4`, each row once. INFO 96 (d|b1probe), the same lines as c3b-d's
  (59cc0984). No `not used` line. check-stops.tsv empty.
- rows.tsv a768671a is cmp-equal to `b1/c3b-g/d/rows.tsv`. Against `b1/c3a-r/d/rows.tsv` (d64562be) it
  differs in exactly 8 diff lines at L310, L316, L322, L325:

| key | 3a (c3a-r) | 3b (c3b-r) | kind |
|---|---|---|---|
| d\|snippet\|3b-02-eval-call-under-with-this | 10d7ff0d | afa2b6db (true:fn) | toward |
| d\|snippet\|3b-08-eval-declares-undefined | 26bc4aa6 | 01e90b26 (number) | toward |
| d\|snippet\|3b-14-arrow-eval-arguments-captured-with | 80ab6190 | 0d996fd7 (number) | toward |
| d\|snippet\|3b-17-bridge-only-alias-global-eval | f976bca2 | a7787e43 (TypeError exit 1, normalised) | away, 126a |

- Controls unmoved: 3a-24 6c83c99a, 3a-37 713cad81, 3b-10 0503eee8, c3b3-09 c86a235d. **No drift**: no
  Q-155-94 drafted.
- Snippet outputs: 81 of 82 cmp-equal to c3b-d's; 3b-17's out file equals c3b-d's after substituting the
  build label c3b-r-d -> c3b-d (its four differing lines name the build folder; JSUndefined.cs line 74 and
  the snippet's line 7 col 1 unchanged).

## 6. commit-candidate, label map, bundle (log L44-L47)

- Before it: the originals `b1/c3b/{message-3b,paths,deleted}.txt` HASHCHECK OK; live empty; gated.txt
  `none 2026-12-15T13:11:49Z`.
- Command (RB-6e's form): `commit-candidate-v13.sh $S/b1/c3b-r 541ebb42... 52425115... a67ab82c...
  $S/b1/c3b/message-3b.txt $S/b1/c3b/paths.txt $S/b1/c3b/deleted.txt --no-backup`, rc 0,
  `COMMIT-CANDIDATE OK` (2026-12-15T13:12:41Z-13:12:44Z).
- It checked every step (rc 0, hashes, env, exit lines; one A3_PREV, one allow sum 85aa484b), msgcheck rc=0,
  pathguard `6 changed, 6 declared (incl. 0 deleted)`, greps rc=0, frozen blobs 5 OK and Frontend freeze OK;
  wrote the label map ec12c563 and its sum 1892a177 BEFORE `git merge --ff-only`; then
  `Updating 52425115..541ebb42 Fast-forward`.
- Bundle: commit-candidate's own step (`bundle create <path>.new`, `bundle verify` "is okay ... complete
  history", `mv -f`, logged): d5511774, head 541ebb42. This is RB-7's form, so no second by-hand bundle was
  made (paper check, executor point 1). No .new file left.
- After it (read 13:12:49Z): worktree on sjl-15-5 = 541ebb42, `status --porcelain --ignored` 0 lines; main
  checkout 18345e2b porcelain 0.
- Cont batch 2026-12-15T13:13:15Z: 25 files (label map and sum, commit-candidate.txt, seven step hashes,
  seven readings, eight cleanup records); cont list 7c130b7e (1136); HASHCHECK 25 of 25 OK (log L47).

## 7. Departures and slips of this stage

Recorded by `lib dep` at the time each was seen (actions-v13.log):

1. L8877-L8879 (DEPARTURE 2026-12-15T10:20:03Z): the first row-check call held a process substitution
   `<(:)` and a `2>&1 | head -0` fragment, and its group output went to a transient file
   `b1/c3b-r/allow-rows-check.txt.draft-stdout-only` (1841 bytes, 489635a6, the same row-check text). It
   was removed at once and the check rewritten (log L3).
2. L8938-L8940 (DEPARTURE 2026-12-15T10:21:14Z): the first cont batch call ended with a stray read-only
   `grep -c ... <(:) 2>&1 | head -0`. The batch and its checks ran before it.
3. L9105-L9107 (DEPARTURE 2026-12-15T11:25:57Z): the second c3b-r-d reading call ended with a stray
   `diff <(:) <(:) 2>&1 | head -0 || true`. Its own text gives an approximate stamp `11:25:5xZ`, corrected in
   log L27 to "after the 11:25:42Z read call, before 11:25:57Z".

Slips recorded in the log, without DEPARTURE lines (none wrote a file or touched a gated input):

- Log L3: the rewritten row-check call still held a dead `cmp -s - <path>.f14-not-a-file` fragment. The
  absence statement about it was written before its read; corrected in log L4.
- Log L48: the file-list call held a dead `comm -23 - <list>.sorted-missing 2>&1 | head -0` fragment.
- The end lines of steps a-d share their UTC second with the cleanup call's V13CHECK pair. In file order
  each end line comes before its cleanup line. From e-eval-neg on, the end line has its own call and an
  earlier second.
- The e-eval-neg reading was first written at 11:35:51Z naming a tests.rc that e steps do not have. It was
  rewritten whole at 11:36:01Z, before listing.
- The e-annexb-neg PREDICTION's "16 existing-block-fn-update rows" named a narrower subset. The run has
  80 such rows, all passed and equal to 3a's and the reference's.

All three process substitutions were read-only and empty commands. No gated result depends on any item
above. No retake is proposed.

Not done, as briefed: no by-hand dotnet or node; no by-hand read of config-v13.sh; no fetch (ls-remote
only); no background loop or poll; no wrapper script file; no PR, no CI; sjl-15-5 never pushed; the main
checkout's working files untouched (commit-candidate's own `merge --ff-only` was the one worktree move).

Owner questions: none pending; none drafted. Q-155-94 stays the next new number; Q-155-78, -81 and -84
remain drafted and unasked.

## 8. Backup (log L48-L56)

- Close order ((liv) SI-2): pair lib+lib, HASHCHECK `trailers.txt` OK 46abfaae (actions-v13.log
  L9330-L9332, 13:13:54Z), then the message `b1/notes/RB-11-backup/backup-message.txt` f5e7f4cc (13:14:00Z;
  its last two lines equal trailers.txt).
- Step-file names were compared with commit 3a's backup list before staging ((liv) SI-3):
  `b1/notes/RB-11-backup/stepfile-compare.txt` 9d09cdbb. Commit 3a had 199 step files, this list 189. The 10
  absent are exactly `c/STEPC.txt` and the nine `c-35c` records of 90a's rerun, which this stage did not
  need. 0 names are here that 3a lacks; snippets 82/82; readings 7/7.
- File list `b1/notes/RB-11-backup/files.txt` e16c72ff (231 paths). Staged into `s155/sjl155-backup`, each
  file cmp-equal to its source; staged sums `staged-sha256.txt` d238b4c4 (231). The first staging call
  copied nothing (the folder was not made), and its closing comparison held a fourth read-only process
  substitution; that is DEPARTURE L9333-L9335 (2026-12-15T13:16:01Z) and log L50. Log L50 first gave that
  DEPARTURE's stamp as a typed '13:16:15Z'; log L51 corrects it to 13:16:01Z (read by sed), and the staged
  log was retaken with L51. The staging folder was removed after the push.
- `backup-v13.sh --no-push`: hygiene OK (`hygiene-no-push-1.txt` afdf42a9). ls-remote before the push:
  33847220 (as expected).
- `backup-v13.sh` push, rc 0 (`backup-push.txt` a541837e): backup commit
  **70a532a48cede385ec3e4ee31c70fd3e0d3cdb76**, tree 1bec9c25, parents 338472207847 (the previous tip) and
  541ebb42 (sjl-15-5). It was a fast-forward 33847220..70a532a4, and ls-remote afterwards was equal.
- The tree holds 231 files, all under `sjl155-backup/`, with 0 wf-output paths. Every blob is equal to
  staged-sha256.txt, and the message is cmp-equal.
- The backed-up log is lines 1-51 of the stage log (e59f49b8; log L54 corrects L52's "1-52"). The
  backed-up report is this file's sections 0-7, lines 1-184 (dd0a5283, the staged sum).
- Close cont batch 2026-12-15T13:17:25Z: the six backup records and the in-stage S-7 copy (b8bc27de); cont
  list **05c090a1694b344d98edcb2d8a01fd63558f361e932b348d234e01a75bc35cd5** (1143 entries); HASHCHECK 7 of 7.
- running-stages.txt reads `none 2026-12-15T13:17:33Z`.
- Not listed, for the next stage's first batch: this report and the stage log as they finally stand, and a
  dated copy of `b1/notes/plan.md` (0e4f5bc8; backup-v13.sh appended its 13:16:47Z line).

## 9. Final state and for the session (log L57)

- sjl-15-5 = **541ebb420a0f28a27d2f58e04be6d204b8badc87** (commit 3b) in `/home/user/js-sjl155`. The
  worktree is clean and the branch has never been pushed. The main checkout is at 18345e2b, porcelain 0.
- Backup branch `claude/busy-lamport-m3yprr-sjl155-backup` = 70a532a4. Bundle
  `b1/bundle/sjl-15-5.bundle` d5511774, head 541ebb42.
- gated.txt `none 2026-12-15T13:11:49Z`. Nothing is live: no build tree, suite, staging or stray file.
- actions-v13.log L8867-L9374 for this stage (run-internal lines included): 406 V13CHECK, 98 HASHCHECK,
  4 DEPARTURE (L8879, L8940, L9107, L9335), 0 FAIL/REFUSED.
- The commit folder `b1/c3b-r` is the commit's record. `b1/c3b-g` (the first taking) was not written. The
  label map ec12c563 is listed, ready for the next commit's A3_PREV `b1/c3b-r`.
- Session points (none owner-reserved):
  - SP-1: the four departures and the slips of section 7 are recorded with their DEPARTURE or CORRECTION
    lines. No retake is proposed, because no gated result depends on them.
  - SP-2: the next stage's first batch should list this report and log as they stand, and a dated copy of
    `b1/notes/plan.md`.
  - SP-3: commit-candidate's own bundle step was taken as RB-7's form (paper check executor point 1), so
    no separate by-hand bundle was made. If the session reads the brief's "then the bundle in RB-7's form" as
    a separate step, it is recorded here as not taken.
- Owner questions: none pending, none drafted. The next new number is Q-155-94. Q-155-78, -81 and -84 remain
  drafted and unasked.

## 10. Review fixer addendum (CORRECTION, 2026-12-15T13:24:36Z)

Appended after the review of RB-11; sections 0-9 above are unchanged (lines 1-236 = c4a7d51e).

- CORRECTION to sections 7 and 9 (gate-procedure lens, finding 1, should-fix: HOLDS). The stage held
  **6 departures, not 4**. Two read-only implementer calls held a stray `2>/dev/null` that no DEPARTURE line
  named (found by a read-only scan of the implementer transcript):
  1. tool call #24, transcript stamp 2026-12-15T10:18:11Z, before the start line (10:18:24Z):
     `cat $R/running-stages.txt 2>/dev/null || find $R -maxdepth 3 -name running-stages.txt`.
  2. tool call #51, the c3b-r-a reading call (its own date -u 2026-12-15T10:27:04Z):
     `tail -1 $S/b1/logs-v13/runs.tsv 2>/dev/null | cut -c1-200`.
  Both wrote nothing. No gated figure depends on them (a's figures equal check-step.txt, hashes.txt -c 0 bad,
  rows f3242ad8). No retake. Recorded late by `lib dep` (pair lib+lib first): actions-v13.log L9375-L9377,
  DEPARTURE 2026-12-15T13:24:04Z. Stage log line 60 (with line 61 correcting its line reference) records it.
  Section 9's count "4 DEPARTURE" stays true as a count of actions-v13.log L8867-L9374; the late line lies
  after that range. SP-1's "four departures" reads "six departures".
- The fixer's own departure: its first transcript-scan call began with a stray `cat > /dev/null </dev/null`
  (a no-op; nothing read or written). Recorded by `lib dep` at actions-v13.log L9378-L9380 (DEPARTURE
  2026-12-15T13:24:09Z, pair lib+lib first).
- Finding 2 (nit: the e-annexb-neg prediction's "16 existing-block-fn-update rows" against the 80 read):
  HOLDS as wording only. It was already recorded in stage log line 37 and in section 7. The SUMMARY matched
  exactly, and the rows are cmp-equal to 3a's and the reference's. No record change.
- Not changed: no gated output, hash, commit, branch, bundle or backup. No push. The backup 70a532a4 carries
  the log's lines 1-51 and this report's lines 1-184. This addendum, log lines 52-61 and actions-v13.log
  L9375-L9380 are for the next stage's first cont batch and backup.
