# RB-19 report: commit 3d's seven gated steps on o3d; commit 3d made

Stage RB-19 (B1_STAGE=RB-19), SJL-15.5 B-1 redo. Written by the implementer: sections 0-7 before the closing backup
push, sections 8-9 after it. Stage log: `b1/notes/RB-19-actions.log` (cited as "log Ln"); the shared v13 log:
`b1/notes/actions-v13.log` (cited as "AL Ln"). Paths are relative to `sjl-rest2/s155/` unless they start with `/`.
Every figure is read from a named file. Sums are SHA-256, the first 8 hex digits unless given whole.

## 0. Result

- **COMMIT 3d MADE.** `commit-candidate-v13.sh` fast-forwarded `sjl-15-5` from o3c
  `d34e52793775c712051de3f35d6d5c58d8543108` to o3d `34e40da4a6091e5935650fb0a2aa585e0d5e4225`. The tree is
  `c88c150bb11c6c28c4760e966231369f84d4684d`, with one parent o3c. This is the gated object itself, never amended: 13
  files changed, 430 insertions and 93 deletions. It is not pushed. Record: `b1/c3d-g/commit-candidate.txt` 58ca01be
  (log L47).
- **All seven gated steps ran under list 512ac15c and came out exactly as predicted.** Against 3c (b1/c3c-g through its
  label map, c read from c-35c) every step is equal row for row. No stop occurred and no owner question was drafted.
- **Step c's timing test passed its first taking** (`outcome=Passed duration=00:00:18.5560000`, c/timing.txt). No
  c-35c folder and no STEPC.txt were made, so Q-155-104 was not needed and was not filled.
- **Label map** `b1/c3d-g/label-map.txt` ec12c563 (a=a b=b c=c d=d, each e step to itself; the identity map) and
  `label-map.sha256` 5af3ce7c, written before `git merge --ff-only`.
- **Bundle:** `b1/bundle/sjl-15-5.bundle` 7b40d73a5f49deaffbd439fd43149e81660668239677e2abe7ebd22555c97c70
  (498047246 bytes), list-heads `34e40da4a6091e5935650fb0a2aa585e0d5e4225 refs/heads/sjl-15-5`. It was made by
  commit-candidate's own create-beside, verify and mv -f step (`.new is okay`, commit-candidate.txt L49), which counts as
  the bundle anew ((lxxviii) SP-3).
- No compile, development, diag or modules check was spent. Budgets left: compile 5, development 2, diag 0.

| step | runs.tsv | SUMMARY (check-step.txt) | rows.tsv | vs b1/c3c-g | reading |
|---|---|---|---|---|---|
| a | rc=0 wall=365.6s maxrss=1559MB | `SUMMARY a stop=0 note=1374 rows=213926 rc=0` | f3242ad8 | cmp-equal (a) | readings/a-reading.txt 8708be03 |
| b | rc=0 wall=368.9s maxrss=791MB | `SUMMARY b stop=0 note=700 rows=107196 rc=0` | 11ca1730 | cmp-equal (b) | readings/b-reading.txt f4460c43 |
| c | rc=0 wall=254.9s maxrss=1459MB | `SUMMARY c stop=0 note=0 rows=7552 rc=0` | 94df923a | cmp-equal (c-35c) and = `$REF/c` | readings/c-reading.txt aab0177e |
| d | rc=0 wall=3487.7s maxrss=791MB | `SUMMARY d stop=0 note=189 rows=111716 rc=0` | 52e1205b | cmp-equal (d) | readings/d-reading.txt 07a32073 |
| e-eval-neg | rc=0 wall=720.5s | `SUMMARY e-eval-neg stop=0 note=0 rows=694 rc=0` | 5321421e | cmp-equal, = `$REF` | readings/e-eval-neg-reading.txt 0947af3c |
| e-annexb-neg | rc=0 wall=2194.4s | `SUMMARY e-annexb-neg stop=0 note=0 rows=2102 rc=0` | b4c9c12e | cmp-equal, = `$REF` | readings/e-annexb-neg-reading.txt 8909280c |
| e-class-neg | rc=0 wall=5304.6s | `SUMMARY e-class-neg stop=0 note=0 rows=5924 rc=0` | da520194 | cmp-equal, = `$REF` | readings/e-class-neg-reading.txt 235d2f58 |

## 1. Re-entry and the late departures (log L1-L3)

Read 2026-12-16T07:16:17Z to 07:16:53Z (log L2). Every value matched the brief.

- **Lists and records:** records ba67472e; plan.md 5bee7db4; v13 list 512ac15c (26 entries, `-c` 0 lines); v13
  MANIFEST 43a6fef0; admit fec84c53; `$REF/MANIFEST.sha256` 93158930 and $REF's seven hashes.txt (0 lines each);
  cont-check `cont list OK: bef890ab… 4565 entries` (pair AL L21546-L21547); live empty (AL L21548-L21550).
- **Worktree:** sjl-15-5 = o3c, `status --porcelain --ignored` 0 lines. o3d a commit, tree c88c150b, one parent o3c,
  dangling; message cmp-equal to message-3d.txt 2917f8f8 (its last two lines = trailers.txt 46abfaae); diff names
  cmp-equal to paths.txt afe5a1bf (13 M); deleted.txt 0 bytes; commit-id-o3d.txt 6a025b03.
- **Repositories:** broiler.js 18345e2b and Broiler.VM 731c0afc, porcelain 0 each.
- **Machine:** gated.txt `none 2026-12-16T06:33:33Z`; running-stages 421200c4; no build tree, suite, staging folder,
  b1/c3d-g; no dotnet, node, tail or v13 process.
- **Remote and bundle:** ls-remote at 07:16:53Z (b1/notes/RB-19-lsremote-reentry.txt 3d0164dc): backup tip
  c4af79b1b4efde6fc0fef9b6899c78af033aebfc, main 18345e2b, 0 sjl-15 refs. Bundle 86aa19d3, head d34e5279.
- **b1/c3c-g:** all eight step folders' hashes.txt check (0 bad), each archive.txt names d34e5279; label-map.sha256
  checks; label-map.txt c9f5ff20 (c -> c-35c); c-35c/rows.tsv 94df923a cmp-equal to `$REF/c/rows.tsv`.

**Late departures by lib dep** (log L3; AL L21551-L21559, each after its pair lib+lib, stamped 2026-12-16T07:17:23Z):
L21553 the RB-18 verifier's `sed -n … > /proc/self/fd/1 2>&1 | head -0` slip (ruling (lxxxi); text from
rb18-wf-output.md L235); L21556 and L21559 the paper checker's two read-only slips that paper-check-rb19.md section 10
names (one process substitution in a cmp read with the harness spill tool-results/bltkwasvo.txt; one `ls -d … 2>&1`).

## 2. The commit folder and the first cont batch (log L4-L9)

1. **READING** (log L4) before anything was filed: the folder name b1/c3d-g; run-step's out= prefix rule (L169) is read
   only inside the A3_ALLOW block, which A3_ALLOW unset skips; launch-events.log held 0 lines naming c3d-g; OUT is
   `<abs>/s155/b1/c3d-g/<step>` with no trailing slash; commit-id.txt a byte copy of commit-id-o3d.txt; no allow file;
   no copies of message, paths or deleted (commit-candidate takes the originals).
2. **Filed** at 07:17:55Z (log L5), after pair lib+lib and HASHCHECK OK of b1/c3d/commit-id-o3d.txt (AL L21560-L21562):
   b1/c3d-g/commit-id.txt 6a025b03 (`3d^I34e40da4…$`, one line, cmp-equal). The S-7 copy
   b1/c3d-g/read/RB-19-running-stages-421200c4.txt and the dated plan copy b1/c3d-g/read/RB-19-notes-plan-7cbdfe14.md,
   both 0444 and cmp-equal.
3. **First cont batch** at 2026-12-16T07:18:12Z (log L6), before the first gated launch ((lxxxi) fix SI-6), 8 files:
   RB-18-actions.log a1b720a0, RB-18-report.md ad701e22, the dated plan copy, the S-7 copy, rb18-wf-output.md 5f813f63
   (out of backups), paper-check-rb19.md fa48127f, the re-entry ls-remote output, commit-id.txt. Before: live empty,
   cont-check OK bef890ab. After: cont list 647a7269 (4573). HASHCHECK OK 8 of 8 (AL L21563-L21593, 0 FAIL).
4. **running-stages.txt** rewritten with the one RB-19 row at 07:18:30Z (75a07060; log L7), after the S-7 copy was listed.
5. **Cleanup before a** (log L8): `b1/c3d-g/cleanup-before-a.txt` 32f42bde; both trees absent (AL L21594-L21597).

## 3. The gated steps (log L9-L44)

Each step: a PREDICTION line fixing every prior-folder figure it names, stamped in an earlier second than its launch
call's first V13CHECK; a RUN FORM line with the exact text (`bash -c "$CMD"`, no script file); the pair
lib+launch-v13.sh and launch-v13.sh's own stdout line logged; foreground waits of `timeout 590 tail --pid=<launcher>
-n 0 -f b1/notes/trailers.txt | wc -c`, one at a time, each with one tail of launch-events.log; the end line, a reading
under `b1/c3d-g/readings/`, then the pair lib+cleanup-v13.sh and the cleanup.

Launch form (step a; the others differ only in label, step and out):
`cd $S && env -u A3_PREV_LABEL -u A3_A_LABEL -u A3_ALLOW -u B1_LABEL -u B1_DEV_SNIPPETS
B1_LIST_SHA256=512ac15c11c51de3851fc58411e5f4a4af03ed4ca09e617908823f8f335c8111 B1_STAGE=RB-19 A3_PREV=$S/b1/c3c-g
B1_COMMIT_ID=3d B1_PROBES=$S/b1/inputs/b1probes-86 B1_SNIPPETS=$S/b1/inputs/snippets-d-82 bash $V/launch-v13.sh c3d-a
a 34e40da4a6091e5935650fb0a2aa585e0d5e4225 $S/b1/c3d-g/a`.

| step | PREDICTION | first V13CHECK | pid | start -> exit | hashes.txt | waits | cleanup after |
|---|---|---|---|---|---|---|---|
| a | 07:19:06Z | AL L21598, 07:19:16Z | 12845 | 07:19:22Z -> 07:25:28Z rc 0 | f5478e3b (27) | 1 | e3980e31 (1657 + 238 MiB) |
| b | 07:26:25Z | AL L21639, 07:26:33Z | 15328 | 07:26:39Z -> 07:32:49Z rc 0 | 723d3152 (62) | 1 | 4d87fa92 (2013 + 238 MiB) |
| c | 07:33:36Z | AL L21677, 07:33:44Z | 19479 | 07:33:51Z -> 07:38:06Z rc 0 | 99fb29de (30) | 1 | 3440b889 (1745 MiB) |
| d | 07:38:54Z | AL L21716, 07:39:01Z | 22385 | 07:39:08Z (gate 07:39:58Z, checks=5) -> 08:38:06Z rc 0 | 8ea9857a (117) | 6 | df93d0f7 (1712 MiB) |
| e-eval-neg | 08:39:02Z | AL L21755, 08:39:09Z | 4434 | 08:39:16Z -> 08:51:17Z rc 0 | 54bf6984 (26) | 2 | a809f8d2 |
| e-annexb-neg | 08:51:48Z | AL L21793, 08:51:55Z | 13405 | 08:52:03Z -> 09:28:38Z rc 0 | ab532699 (26) | 4 | 8a0ebaf6 |
| e-class-neg | 09:29:11Z | AL L21831, 09:29:19Z | 6898 | 09:29:26Z -> 10:57:51Z rc 0 | b2c79ead (26) | 9 | 6433fd21 (1615 + 238 MiB) |

**Every step:** check-step.txt's header reads prev=b1/c3c-g/<step> (c: `prev=…/b1/c3c-g/c-35c`, the label map read
as on paper); env.txt names B1_LIST_SHA256=512ac15c, `A3_PREV=<abs>/b1/c3c-g` (one spelling, 7 of 7), `A3_ALLOW=unset`
with no sha line (0 of 7), commit id 3d from b1/c3d-g/commit-id.txt 6a025b03, and `parent d34e5279…; previous folders
taken at d34e5279…` (no docs hop); STOP 0; check-stops.tsv 0 bytes; WARNINGS new=0; freeze 6 OK; one watchdog FLAG line
each (`near-constant peak=1619 constant=1600` at e-class-neg; recorded only, (xxviii)).

- **a:** NOTE 1374 (a|K 675, a|P 699), all against the reference, the NOTE lines fa269b11 = c3c-g/a's; 0 against 3c;
  INFO 0; 0 InvalidOperationException rows.
- **b:** NOTE 700 (698 b|dump, 2 b|unclassified), lines c44646cf = c3c-g/b's; prepared hashes unchanged (139a);
  classify-ref(-k) 05a958f6, classify-prev(-k) d9d1ae81, codes-K 4fdc1c51, codes-P ba1161e7, codes-aid d9278f76,
  codes-ids 809f9e24, each cmp-equal to c3c-g's; tests.rc 0 for Compiler, Integration, Modules, Portable.
- **c:** NOTE 0, INFO 0; tests.rc 0 for Compiler, Parser, Integration; the timing test passed its first taking in
  00:00:18.5560000 (a pass prints no ratio); b1/c3d-g/c-35c and c/STEPC.txt absent; run-step.log STEPC-ADMIT OK (93a's
  list, commit 1 only).
- **d** (readings/d-reading.txt 07a32073): NOTE 189 (d|probe 119, d|snippet 33, d|vec 37), the lines 23ac0294 =
  c3c-g/d's 189 reference lines; 0 NOTE against 3c, so 3c's two allow notes (V010-FF4, ff4/0002) dropped as predicted;
  INFO 96 d|b1probe 01b12980 = c3c-g/d's with `commit 3c` read as `commit 3d` (85 MATCH; `ff2-arrow-destructured read
  against the reference (105a) ref=undefined now=undefined` under 137a; blockargs-arrow-non-simple-after MATCH against
  its manifest); 0 `not used`; rows.tsv 52e1205b = 111377 vec + 171 probe + 86 b1probe + 82 snippet; 199 rows differ
  from `$REF/d`; 81 of 82 snippet outputs cmp-equal to c3c-g/d's, 3b-17's equal after its build label c3d-d -> c3c-d;
  probes-b1.txt equal after its folder header's build label; B1REF adc48e87. The reading's `allowed 7` count is grep's
  match of the engine message text `is not allowed in class field initializer` in 7 reference NOTE lines, not allow
  notes (noted in the reading).
- **e steps:** e-eval-neg 660 passed, 34 skipped, run_test262 rc=0; e-annexb-neg 1999 passed, 4 failed
  (block-decl-func-skip-arguments.js and script-decl-lex-collision.js, original and terser; keys 8fc076d8 as at 3c and
  `$REF`), 99 skipped, run_test262 rc=1 as at c3c-g; e-class-neg 5144 passed, 33 failed (keys c611893b as at 3c and
  `$REF`), 747 skipped, run_test262 rc=1 as at c3c-g. NOTE 0 and INFO 0 each.

**Walls** are longer than 3c's (d 3487.7s vs 2341.0s, e-eval-neg 720.5s vs 453.2s, e-annexb-neg 2194.4s vs 1320.6s,
e-class-neg 5304.6s vs 3625.3s; runs.tsv). Wall is no gated figure and no prediction named it; recorded only.

## 4. commit-candidate, label map, bundle (log L45-L48)

**Before it** (log L45): the originals message-3d.txt, paths.txt, deleted.txt and b1/c3d-g/commit-id.txt HASHCHECK OK
(AL L21869-L21880); live empty (AL L21881-L21883); gated.txt `none 2026-12-16T10:57:51Z`; each step's last exit line
rc=0. The PREDICTION line (log L46) was written before the call.

**The call** (RB-16b's form): `commit-candidate-v13.sh <abs>/b1/c3d-g 34e40da4… d34e5279… c88c150b…
<abs>/b1/c3d/message-3d.txt <abs>/b1/c3d/paths.txt <abs>/b1/c3d/deleted.txt --no-backup`, B1_LIST_SHA256=512ac15c,
after the pair lib+commit-candidate (AL L21884-L21885). rc 0, `COMMIT-CANDIDATE OK` (10:58:56Z to 10:59:00Z).

- No carry line (no c/STEPC.txt; 3d is not in STEPC_OWNER_IDS). `step <s>: <s> rc 0, hashes, env and exit line OK`
  for all seven; c at rc 0, label c.
- msgcheck, pathguard `13 changed, 13 declared (incl. 0 deleted)`, greps, frozen blobs and Frontend freeze OK (its own
  V13CHECKs AL L21887-L21889, HASHCHECK of commit-id.txt AL L21886).
- Label map ec12c563 and sum 5af3ce7c, then `Updating d34e5279..34e40da4 Fast-forward`, `13 files changed, 430
  insertions(+), 93 deletions(-)`; HEAD = o3d.
- Bundle 7b40d73a, head 34e40da4 (read again: list-heads and a read-only verify). b1/bundle holds only that file.

**After it** (10:59:05Z): worktree on sjl-15-5 = 34e40da4, `status --porcelain --ignored` 0 lines; main checkout
18345e2b, porcelain 0.

**Cont batch** at 2026-12-16T10:59:30Z (log L48), 25 files: cleanup-before-a.txt; for each step its hashes.txt, reading
and cleanup record; commit-candidate.txt, label-map.txt, label-map.sha256. Cont list c9955c41 (4598). HASHCHECK OK 25
of 25 (AL L21890-L21971, 0 FAIL). The label map is listed before 3e's first step.

## 5. Not taken

- No allow file and no allow row; no admit change; no hashed or frozen file edited; no step retaken.
- Q-155-104 was not filled or asked (step c passed its first taking); no question from Q-155-107 was drafted.
- No by-hand dotnet or node; no by-hand read of config-v13.sh; no fetch (ls-remote only); no background loop or poll;
  no wrapper script file; no check-step by hand; no by-hand v13 call during a live gated run.
- No push of sjl-15-5, no PR and no CI. The only worktree move was commit-candidate's own `git merge --ff-only`.

## 6. Departures and slips of this stage

Each was recorded by `lib dep` at the time it was seen (pair lib+lib first), none during a live run.

1. **AL L21636 (DEPARTURE 2026-12-16T07:25:50Z; log L11).** The c3d-a reading call (07:25:43Z, after the exit line,
   before cleanup) held a stray `grep ^NOTE a/check-step.txt | cmp -s - <(true)`, one process substitution, inside the
   group that wrote readings/a-reading.txt; cmp -s printed nothing, so the reading holds no line from it.
2. **AL L21977 (DEPARTURE 2026-12-16T11:00:25Z; log L49).** The backup file-list call ended with a stray read-only
   `find b1/c3d-g -type f | sort > /proc/self/fd/1 2>&1 | head -0`; it printed and wrote nothing. Its text gave the
   list's write time as `11:00:2xZ`; log L50 (CORRECTION) reads it as 11:00:15Z by stat.
3. **AL L21980 (log L51).** The first step-file compare call again held a `… | sort > /proc/self/fd/1 | head -0`, and its
   group was not redirected into stepfile-compare.txt, so that file was not written and its two header lines went to
   stdout only. The compare was redone through one pipe (stepfile-compare.txt 02723a55, 11:00:53Z).
4. **AL L21983 (log L53).** The hygiene read call before staging ended with `grep -n MODEL_RE= …/config-v13.sh | wc -l`,
   a by-hand read of config-v13.sh's content (only the count 1 printed), which the brief forbids in any form. Nothing
   was sourced or written.

No gated result, input, hash or object depends on any item above, and no retake is proposed.

## 7. Session points (none decided here)

- **SP-1:** accept AL L21636, L21977, L21980 and L21983, with the CORRECTION at log L50, as departures with no retake; the late
  departures AL L21553, L21556 and L21559 are recorded as ruled ((lxxxi)) and as paper-check-rb19.md section 10 asks.
- **SP-2:** the next stage's first batch lists this report and this log as they finally stand, a dated copy of
  `b1/notes/plan.md` (backup-v13.sh appends to it) and its own S-7 copy.
- **SP-3:** commit-candidate's own bundle step is the bundle anew, as (lxxviii) SP-3 took it for 3c.
- **SP-4:** Q-155-104 is moot for 3d (its step c passed its first taking); it stays drafted in design-3d L864-883 for
  no further use unless a later design re-drafts it. Q-155-106 stays reserved. The next new number is Q-155-107.
- **SP-5:** the gated walls ran about 1.5 times 3c's (section 3); the gate's load reads were low (0.15-0.87). Recorded
  for planning only.
- **Next:** commit 3e's design and gated steps take `A3_PREV=b1/c3d-g`. Its label map ec12c563 is the identity map;
  c/rows.tsv (94df923a) is the whole 7552-row population, cmp-equal to `$REF/c`.

## 8. Backup and close (log L52-L58)

- **Close order ((liv) SI-2):** the pair lib+lib, then HASHCHECK of `trailers.txt` OK 46abfaae (AL L21972-L21974,
  11:00:01Z), then the message `b1/notes/RB-19-backup/backup-message.txt` c6873116 (14 lines; its last two lines are
  cmp-equal to trailers.txt; 0 body lines matching msgcheck (4)'s paths, the label pattern or @).
- **Step-file names compared with commit 3c's backup list before staging ((liv) SI-3):**
  `b1/notes/RB-19-backup/stepfile-compare.txt` 02723a55 (written 11:00:53Z, after the DEPARTURE AL L21980).
  - 3c had 230 step-folder files; this list has 211.
  - 22 are absent here: 3c's allow file and its two checks, c/STEPC.txt and the nine c-35c records,
    q-155-101-filled.md, stepc-owner.txt and 3c's seven read/ copies (none exists for 3d).
  - 3 are here and not in 3c's list: this stage's read/ copies.
  - Per step the counts equal 3c's (a 14, b 21, d 97, each e step 14), except c (15 = 16 less STEPC.txt). Snippets are
    82/82 and readings 7/7.
- **File list:** `files.txt` b5e5b8d5, 222 paths, 0 wf-output paths. Staged sums: `staged-sha256.txt` 99bc988d (222).
  Every staged file was cmp-equal to its source, and the staged path list equals files.txt (set difference 0 through
  one pipe).
- **Hygiene and remote check:** `backup-v13.sh --no-push` gave hygiene OK (`hygiene-no-push-1.txt` afdf42a9).
  ls-remote before the push gave c4af79b1, as expected (`lsremote-before-push.txt` 47999206).
- **Push:** `backup-v13.sh`, rc 0 (`backup-push.txt` 69a641d1; stderr `backup-push-stderr.txt` 653bd843, the remote's
  moved-repository notice and the push line `c4af79b1..f312794e`).
  - Backup commit **f312794e416ee995f2cf5d64df19d2ad0c5601d7**, tree b9c1fac4. Its parents are c4af79b1 and o3d
    34e40da4 (sjl-15-5's head).
  - A fast-forward c4af79b1..f312794e (merge-base --is-ancestor OK); ls-remote afterwards was equal.
  - The tree holds 222 files, all under `sjl155-backup/`, with 0 wf-output paths. Every blob equals
    staged-sha256.txt, and the message is cmp-equal.
  - The staging folder was removed after the checks.
  - backup-v13.sh appended its line (11:03:32Z) to `b1/notes/plan.md`, which now reads 0c06a4a3 (50 lines).
- **What the backup carries:** the stage log's lines 1-54 (staged 30b1b8f7); this report's sections 0-7 with section 6
  item 4 (staged 0a02cbf2, 196 lines); `b1/notes/plan.md` as 7cbdfe14, before backup-v13.sh's append; the commit folder's records in 3c's
  selection; RB-18's final log and report; the paper check; the cont list.
- **Close cont batch** at 2026-12-16T11:04:10Z: the eight RB-19-backup records and the in-stage S-7 copy 75a07060.
  - Cont list **cadf25834f26917dfd1d984696570b49a8c5253ec6c22263adacb0d25f91e942** (4607 entries).
  - HASHCHECK OK 9 of 9 (AL L21990-L22023).
- **running-stages.txt** reads `none 2026-12-16T11:04:19Z` (ba68ac22).
- **Left for the next stage's first batch:** this report and the stage log as they finally stand, and a dated copy of
  `b1/notes/plan.md` (0c06a4a3).

## 9. Final state (log L58)

- **sjl-15-5 = 34e40da4a6091e5935650fb0a2aa585e0d5e4225 (commit 3d)** in `/home/user/js-sjl155`. The worktree is
  clean, and the branch has never been pushed.
- **Main checkout:** 18345e2b, porcelain 0. Broiler.VM: 731c0afc, porcelain 0.
- **Backup branch** `claude/busy-lamport-m3yprr-sjl155-backup` = f312794e. Bundle `b1/bundle/sjl-15-5.bundle`
  7b40d73a, head 34e40da4.
- **Machine:** gated.txt `none 2026-12-16T10:57:51Z`. Nothing is live: no build tree, suite, staging folder or stray
  file.
- **actions-v13.log for this stage:** L21546-L22028 hold 397 V13CHECK, 79 HASHCHECK and 7 DEPARTURE (L21553, L21556,
  L21559 late; L21636, L21977, L21980, L21983 own), with 0 FAIL or REFUSED.
- **Commit folder `b1/c3d-g`** is the commit's record: all seven steps, commit-id.txt, commit-candidate.txt, the label
  map ec12c563 (listed), seven readings, eight cleanup records and three read/ copies. It is ready to be commit 3e's
  A3_PREV.
- **Owner questions:** none pending, none drafted. Q-155-104 not needed; Q-155-106 reserved; the next new number is
  Q-155-107.

## 10. Correction (after the close)

- **CORRECTION to section 5, third bullet:** "no by-hand read of config-v13.sh" should read "one by-hand read of
  config-v13.sh's content, a count only (section 6 item 4, AL L21983)". Sections 0-7 are not edited, because they are
  the backed-up text (0a02cbf2).

## 11. Review fixer (appended after the review; log lines 61 on)

The fixer checked every finding of the three lenses (moves, gate-procedure, commit-and-hygiene) against the files, git
(read only) and the workflow's agent transcripts, including a pattern scan of every Bash call for the forbidden forms.
Every finding holds. None touches a gated result: the seven steps, commit 3d (sjl-15-5 = o3d 34e40da4, never pushed),
the label map, the bundle and the backup f312794e stand as recorded. No re-run, code change or owner question is needed.

- **Findings and where each went** (log line 75):
  - moves: no findings; its own slip is recorded late (L22058).
  - gate-procedure should-fix 1, the minute-precision read times in five PREDICTION lines: CORRECTION 1; L22049.
  - gate-procedure should-fix 2, the '2>&1' into a command substitution in the c3d-c reading call: CORRECTION 3 (a);
    L22052.
  - gate-procedure should-fix 3, the reviewers' slips: L22058, L22061, L22064. The scan found one more, the
    commit-and-hygiene lens's call 15 ending '| head -0'.
  - gate-procedure nit 1, log line 43's count and placing of the reads during c3d-e-class-neg: CORRECTION 2.
  - gate-procedure nit 2, call 125's 'echo dummy' filler and 'comm' header claim: CORRECTION 3 (b); L22055.
  - commit-and-hygiene should-fix 1, the by-hand count read of config-v13.sh: already recorded (L21983, section 10);
    the session decides (fix SI-2).
  - commit-and-hygiene nit 2, the backup lagging the disk records: CORRECTION 4; fix SI-3.
- **Corrections to this report** (the log's CORRECTION lines govern):
  - Section 3: the PREDICTION lines' prior-folder read times are bounds from named stamps, not the typed minutes
    (CORRECTION 1): a after 07:18:47Z; b between 07:26:14Z and 07:26:25Z; c after 07:33:23Z; d 07:38:44Z; e-eval-neg
    after 08:38:53Z, by 08:38:56Z. Each came before its PREDICTION stamp and launch pair.
  - Section 3 (log line 43): during c3d-e-class-neg's live run there were three read-only calls, not two: the sed of
    commit-candidate-v13.sh between the first and second waits, and two reads of RB-16b-backup between the second and
    third (CORRECTION 2). None was a v13 call.
  - Section 6: the stage had three more own slips than the four listed: the '2>&1' into a command substitution
    (L22052), the 'echo dummy' filler and 'comm' claim (L22055), and the typed read times (L22049) (CORRECTION 3).
  - Section 8 and SP-2: this fixer's backup carries this report and the log as they stand at its staging, the dated
    plan copy 0c06a4a3 and RB-19-backup's five post-push records; SP-2 is replaced by fix SI-3 (CORRECTION 4).
- **Late DEPARTUREs** (actions-v13.log L22047-L22067, each after its pair lib+lib; 0 FAIL or REFUSED): L22049,
  L22052, L22055 (the implementer); L22058 (moves); L22061 (commit-and-hygiene); L22064 (gate-procedure); L22067 (the
  fixer's own two records slips, log lines 61 and 65, corrected by lines 62 and 67).
- **Session items (drafted; full text in log lines 77-79; none decided here):**
  - **fix SI-1.** Accept the seven late departures with no retake; later briefs name the read-time and filler forms.
  - **fix SI-2.** Accept L21983 (the config-v13.sh count read) with section 10's correction, no retake.
  - **fix SI-3.** The next stage's first cont batch (replaces SP-2).
- **NEXT_Q.** No owner question is drafted. Q-155-104 was not needed for 3d. Q-155-106 is reserved. The next new
  number is Q-155-107.
