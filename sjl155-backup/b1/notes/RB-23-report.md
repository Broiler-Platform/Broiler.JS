# RB-23 report: commit 3e continued from step d under answer 147a; commit 3e made

Stage RB-23 (B1_STAGE=RB-23), SJL-15.5 B-1 redo. Written by the implementer: sections 0-7 before the closing backup
push, sections 8-9 after it. Stage log: `b1/notes/RB-23-actions.log` (cited as "log Ln"); the shared v13 log:
`b1/notes/actions-v13.log` (cited as "AL Ln"). Paths are relative to `sjl-rest2/s155/` unless they start with `/`.
Every figure is read from a named file. Sums are SHA-256, the first 8 hex digits unless given whole.

## 0. Result

- **COMMIT 3e MADE.** `commit-candidate-v13.sh` fast-forwarded `sjl-15-5` from o3d
  `34e40da4a6091e5935650fb0a2aa585e0d5e4225` to o3e `9c7a5ddaacead9d2ae993404b62abda1e0d6ac7a`. The tree is
  `92225fbd`, with one parent o3d. This is the gated object itself, never amended: 14 files changed, 344 insertions and
  288 deletions. It is not pushed. Record: `b1/c3e-g/commit-candidate.txt` 7b1ad5fe (log L38).
- **The 147a owner record was filed, listed and checked before step d's launch.**
  - `b1/c3e-g/stepc-owner.txt` 2022be47d1a71b91f3132522c4dedff5bada413dceb922ffa1d0d10b92393cdf is a new file, a cp of
    `v13/work/fix13-dry/stepc-owner-expect-c3e-g.txt`, cmp-equal to it and to the fix13-close/dry copy (log L6).
  - It was listed in batch 2026-12-16T19:29:48Z (cont L5523) and cont-recorded by hand at 2026-12-16T19:30:03Z (log L7-L8).
  - `lib-v13.sh stepc-owner <abs>/b1/c3e-g 3e` printed `stepc-owner OK` at 19:30:15Z
    (`b1/notes/RB-23-stepc-owner-check.txt` 7aef486e; log L10).
  - c3e-d started at 2026-12-16T19:32:02Z.
- **All four gated steps ran under list a325089e and came out exactly as predicted.** No stop occurred and no owner
  question was drafted (Q-155-115 stays unused).
- **commit-candidate's own checks:**
  - It kept a, b and c as taken under ce7bddb5, through 3e's row of the per-commit table: three carry lines naming
    fix 13, 147a and (lxxxviii).
  - It accepted the owner route at c: `listed by 2026-12-16T19:30:03Z (limit 2026-12-16T19:32:02Z); label c -> c-35c`.
  - It wrote the label map `b1/c3e-g/label-map.txt` c9f5ff20 (a=a b=b **c=c-35c** d=d, each e step to itself) and its
    sum a1bc433c before `git merge --ff-only`.
- **Bundle:** `b1/bundle/sjl-15-5.bundle` 54963ace205fa532d0a8323689baa5a242ab876cd3dac07aa1b565c02c271357
  (498056426 bytes), head 9c7a5dda, by commit-candidate's own create-beside, verify and mv -f step.
- No compile, development, diag or modules check was spent. Budgets left: compile 5, development 2, diag 0, modules 0.

| step | runs.tsv | SUMMARY (check-step.txt) | rows.tsv | vs b1/c3d-g | reading |
|---|---|---|---|---|---|
| d | rc=0 wall=3252.4s maxrss=792MB | `SUMMARY d stop=0 note=201 rows=111716 rc=0` (24257037) | 820d8011 | the 8 predicted lines | readings/d-reading.txt cbdb1d3a |
| e-eval-neg | rc=0 wall=675.1s | `SUMMARY e-eval-neg stop=0 note=0 rows=694 rc=0` (92ab5b72) | 5321421e | equal; = `$REF` | readings/e-eval-neg-reading.txt 9493fc82 |
| e-annexb-neg | rc=0 wall=1811.8s | `SUMMARY e-annexb-neg stop=0 note=0 rows=2102 rc=0` (b2f09610) | b4c9c12e | equal; = `$REF` | readings/e-annexb-neg-reading.txt 2ce9e30b |
| e-class-neg | rc=0 wall=4873.2s | `SUMMARY e-class-neg stop=0 note=0 rows=5924 rc=0` (4f124614) | da520194 | equal; = `$REF` | readings/e-class-neg-reading.txt ea72073c |

Steps a, b, c and c-35c (RB-22, under ce7bddb5) were not re-run or edited. Their hashes.txt still check, 0 lines each
(log L2).

## 1. Re-entry (log L1-L2)

Read 2026-12-16T19:27:41Z to 19:28:00Z. Every value matched the brief.

- **Lists and records:** records d51fdeb8; plan.md dffc0f34; v13 list a325089e (= B1_LIST_SHA256), 26 entries, `-c`
  0 lines; MANIFEST a14f1e78 (`-c` 0 lines); admit 57368f73; `$REF/MANIFEST.sha256` 93158930 and its seven hashes.txt
  (0 lines each); b1/c3e-g a, b, c, c-35c and b1/c3d-g d and the e steps' hashes.txt (0 lines each).
- **cont-check** `cont list OK: 7658e14b… 5289 entries` (pair AL L25393-L25394); live empty (AL L25395-L25397).
- **Worktree:** on sjl-15-5 = HEAD = o3d, `status --porcelain --ignored` 0 lines. o3e is a commit with tree 92225fbd,
  one parent o3d, on no branch. Its raw message equals message-3e-c1.txt a103d0bd and its diff names equal paths.txt
  2e269cd7 (diff 0 lines each).
- **Machine:** gated.txt `none 2026-12-16T17:48:17Z`; launch-events.log 338 lines, 0 naming c3e-d or an e label; no
  build tree or suite; v13/tmp empty; no dotnet, node, tail or v13 process; b1/c3e-g held no stepc-owner.txt and no d.
- **Remote and bundle:** ls-remote (`b1/notes/RB-23-lsremote-reentry.txt` 42381662) gave the backup tip
  4acc17528a2851d50a00b10d782b0c2298806780 (= the brief), main 18345e2b, 0 sjl-15 refs. Bundle 7b40d73a, head
  34e40da4. cont-recorded.txt's last line was 2026-12-16T17:42:56Z (5204 entries).

## 2. The owner record, its listing and check, before step d (log L3-L14)

1. **Late DEPARTURE** (log L3): the fix 13 verifier's denied read call (its problems item 1), AL L25400, after the pair
   AL L25398-L25399. Nothing was written by that call.
2. **READING** (log L4) before anything was filed: the source, the path spelling, why a by-hand cont-record is needed,
   and the batch contents.
3. **S-7 and dated copies** under b1/notes: `RB-23-running-stages-9ec0bc9a.txt` and `RB-23-notes-plan-f3e509ab.md`,
   both 0444 and cmp-equal (log L5).
4. **HASHCHECK before the batch**, each after its pair lib+lib, 6 of 6 OK (AL L25401-L25418): both expect files
   2022be47, the 147a text 164c6e92, commit-id.txt 92910c1c, allow-prev.txt 26912362, v13-fix13-report.md 4c469f9a.
5. **Filed** at 19:29:17Z (log L6): 378 bytes, 4 lines, fields 3 4 7 5 TAB-separated, 0 CR, mode 0644; cmp -s equal to
   both expect files; `lib-v13.sh stepc-owner-expect <abs>/b1/c3e-g 3e | cmp -s - <record>` rc 0 (pair AL
   L25419-L25420). Output: `b1/notes/RB-23-stepc-owner-cmp-check.txt` 1112cb43 (with cat -A of the record).
6. **First cont batch** at 2026-12-16T19:29:48Z (log L7), 20 files: v13-fix13-actions.log 0afddce6 (56 lines, as it
   stands), the plan and S-7 copies, paper-check-rb23.md 7b01554b, the re-entry ls-remote, the thirteen
   `b1/notes/v13-fix13-backup` records, the record and its cmp-check. Before: live empty, cont-check OK 7658e14b.
   After: cont list 7a1aa2cf (5309). HASHCHECK OK 20 of 20 (AL L25428-L25487).
7. **cont-record by hand** (pair AL L25488-L25489): `2026-12-16T19:30:03Z 7a1aa2cf… 1177815 5309` (log L8).
8. **READING** (log L9), then the check (log L10): pair AL L25490-L25491, then `lib-v13.sh stepc-owner <abs>/b1/c3e-g 3e`
   rc 0, its HASHCHECK of the record at AL L25492:
   `stepc-owner OK commit 3e: answer 147a (…/v13/docs/stepc-owner-147a-2026-12-16.md 164c6e92…); first taking
   outcome=Failed duration=00:00:24.0340000 wide=2000 wideMs=5068 baselineMs=554 baseline=500 ratio=9.2; 35c rerun
   outcome=Passed duration=00:00:17.5100000, check-step.rc 0; record …/b1/c3e-g/stepc-owner.txt 2022be47… listed by
   2026-12-16T19:30:03Z (limit 2026-12-16T19:30:15Z); label c -> c-35c`. As read before.
9. **Second cont batch** at 19:30:28Z: the check output. Cont list 7d3cecff (5310), HASHCHECK OK at AL L25505 (log L11).
10. **running-stages.txt** rewritten with the one RB-23 row (84eb57ef) after its S-7 copy was listed (log L12-L13).
11. **Cleanup before d** to `b1/notes/RB-23-cleanup-before-d.txt` 32f42bde; both trees absent (log L14).

## 3. The gated steps (log L15-L35)

Each step had a PREDICTION line in an earlier second than its launch call's first V13CHECK, a RUN FORM line with the
exact text (`bash -c "$CMD"`, no script file), the pair lib+launch-v13.sh, launch-v13.sh's own stdout line logged,
one-at-a-time foreground waits of `timeout 590 tail --pid=<launcher> -n 0 -f b1/notes/trailers.txt | wc -c` each with
one tail of launch-events.log, then the end line, a reading under `b1/c3e-g/readings/`, the pair lib+cleanup-v13.sh and
the cleanup.

Launch form (step d; the e steps differ only in label, step and out):
`cd $S && env -u A3_PREV_LABEL -u A3_A_LABEL -u B1_LABEL -u B1_DEV_SNIPPETS
B1_LIST_SHA256=a325089e7e7966b0e2bcd7fcdc468951ad61a3a2ab0550a15457a6a9b3e51ec6 B1_STAGE=RB-23 A3_PREV=$S/b1/c3d-g
A3_ALLOW=$S/b1/c3e-g/allow-prev.txt B1_COMMIT_ID=3e B1_PROBES=$S/b1/inputs/b1probes-86
B1_SNIPPETS=$S/b1/inputs/snippets-d-82 bash $V/launch-v13.sh c3e-d d 9c7a5ddaacead9d2ae993404b62abda1e0d6ac7a
$S/b1/c3e-g/d`.

| step | PREDICTION (log line) | launch pair | pid | start -> exit | hashes.txt | cleanup after |
|---|---|---|---|---|---|---|
| d | 19:31:45Z (L15) | AL L25510-L25511, 19:31:54Z | 8083 | 19:32:02Z -> 20:26:15Z rc 0 | fa69fc69 (117) | 3062c3f3 (1712 MiB; suite absent) |
| e-eval-neg | 20:27:56Z (L20; CORRECTION L21) | AL L25555-L25556, 20:28:07Z | 22425 | 20:28:13Z -> 20:39:29Z rc 0 | 093ac9bc (26) | a1850ca5 (1615 + 238 MiB) |
| e-annexb-neg | 20:40:30Z (L26) | AL L25598-L25599, 20:40:37Z | 31521 | 20:40:44Z -> 21:10:56Z rc 0 | 5c56e75c (26) | 2fb84126 (1615 + 238 MiB) |
| e-class-neg | 21:11:31Z (L31) | AL L25638-L25639, 21:11:38Z | 24469 | 21:11:44Z -> 22:32:58Z rc 0 | 36013457 (26) | b378ecba (1615 + 238 MiB) |

**Every step:** the check-step.txt header reads prev=`<abs>/b1/c3d-g/<step>`, admit 57368f73 and allow
`<abs>/b1/c3e-g/allow-prev.txt` 26912362. env.txt names B1_LIST_SHA256=a325089e, `A3_PREV=<abs>/b1/c3d-g` (the exact
string), `A3_ALLOW sha256 26912362…`, `A3_ALLOW listed by 2026-12-16T17:28:04Z (cont-recorded), the commit's first
launch 2026-12-16T17:28:04Z`, commit id 3e from commit-id.txt 92910c1c and `parent 34e40da4…; previous folders taken at
34e40da4…` (no docs hop). Archive commit 9c7a5dda; frozen 5 and Frontend freeze OK; WARNINGS new=0; check-stops empty.

### Step d (readings/d-reading.txt cbdb1d3a)

- **check-step.txt** 24257037: `SUMMARY d stop=0 note=201 rows=111716 rc=0`; STOP 0. Its b1ref-list header names
  `v13/docs/b1probe-ref-2026-12-16-140a.tsv` d4a690f4, and env.txt has the `B1REF-140A b1ref-ext OK commit 3e` line.
- **NOTE 201** = 194 against `$REF` + 7 against 3d.
  - Against `$REF`: 3d's 189 less 3b-17's (admit-v13.tsv:2336; 3b-17 now equals `$REF`'s f976bca2), plus the six of
    admit-v13.tsv L2337-L2342 (s12-function-kinds, 3a-38, 3a-10, 3a-21, 3a-41, s12-offset-key). The other 188 are
    3d's lines unchanged.
  - Against 3d: the seven snippet moves, each `allowed` by its allow row once; 0 unused-allow lines.
- **INFO 98**, all d|b1probe (3d: 96). ff2-arrow-destructured's 105a reference DIFF line became three lines: its
  `ref=undefined now=5` and `prev=undefined now=5` moves and `MATCH (read 5, manifest 5; … b1probe-ref-2026-12-16-140a.tsv:10)`.
  The blockargs MATCH line now cites the 140a list. The prediction fixed the INFO form (d|b1probe only, ff2 read against
  its manifest under 140a's list, no unused-allow INFO), not the count.
- **rows.tsv** 820d8011 (111716 rows) differs from `b1/c3d-g/d/rows.tsv` 52e1205b in exactly the 8 predicted lines:
  L36 `d|b1probe|ff2-arrow-destructured` undefined -> 5, and L267, L278, L295, L298, L325, L338, L339, the seven
  snippets, each to its allow row's field 4 (42ca4934 a4c247b0 459260f6 8cecb1e0 88af83a2 1a08351a f976bca2).
  Against `$REF/d` 205 lines differ (3d: 199).
- 0 InvalidOperationException rows.

### The e steps

Each is rc 0 with STOP 0, NOTE 0 and INFO 0, and its rows.tsv is cmp-equal (diff 0 lines) to b1/c3d-g's and `$REF`'s.

| step | passed | failed | skipped | run_test262 | failed keys |
|---|---|---|---|---|---|
| e-eval-neg | 660 | 0 | 34 | rc=0, as 3d | |
| e-annexb-neg | 1999 | 4 | 99 | rc=1, as 3d | block-decl-func-skip-arguments.js and script-decl-lex-collision.js, original and terser; = 3d |
| e-class-neg | 5144 | 33 | 747 | rc=1, as 3d | key list c611893b = 3d's |

Walls: d 3252.4s (3d 3487.7s), e-eval-neg 675.1s (3d 720.5s), e-annexb-neg 1811.8s
(3d 2194.4s), e-class-neg 4873.2s (3d 5304.6s). Wall is not a gated figure; recorded only.

## 4. commit-candidate, label map, bundle (log L36-L39)

**Before it** (log L36): the originals message-3e-c1.txt a103d0bd, paths.txt 2e269cd7, deleted.txt e3b0c442 and
commit-id.txt, stepc-owner.txt, allow-prev.txt HASHCHECK OK (AL L25678-L25695); live empty (AL L25696-L25698); gated.txt
`none 2026-12-16T22:32:58Z`; each step's last exit line rc=0 (c's rc=10). The PREDICTION line (log L37) came first.

**The call** (RB-19's form with RB-21 SI-3's path guard): `commit-candidate-v13.sh <abs>/b1/c3e-g 9c7a5dda…
34e40da4… 92225fbd… <abs>/b1/c3e/message-3e-c1.txt <abs>/b1/c3e/paths.txt <abs>/b1/c3e/deleted.txt --allow-prefix
scripts/performance/tests/ --no-backup`, with B1_LIST_SHA256=a325089e, after the pair lib+commit-candidate (AL
L25699-L25700). rc 0, `COMMIT-CANDIDATE OK` (22:34:04Z to 22:34:08Z).

- **Steps a, b and c:** `step <s>: taken under the v13 list ce7bddb5eb0c…, which v13 fix 13 superseded; kept as taken
  (answer 147a, ruling (lxxxviii))`, three lines.
- **At c, the owner route:** dfirst is c3e-d's start, 19:32:02Z. `stepc-owner OK … listed by 2026-12-16T19:30:03Z
  (limit 2026-12-16T19:32:02Z); label c -> c-35c`, then `step c: answer 147a's owner record (commit 3e), label c ->
  c-35c` and `step c: c-35c rc 0, hashes, env and exit line OK`.
- **d and the three e steps:** rc 0, with hashes, env and exit line OK, no carry.
- **Object and guards:** msgcheck rc=0; `pathguard 34e40da4..9c7a5dda: 14 changed, 14 declared (incl. 0 deleted)`
  rc=0; greps rc=0; frozen OK 5; Frontend freeze OK.
- **Label map:** `b1/c3e-g/label-map.txt` c9f5ff20 and `label-map.sha256` a1bc433c, written before the merge.
- **The merge:** `Updating 34e40da4..9c7a5dda`, `Fast-forward`, `14 files changed, 344 insertions(+), 288 deletions(-)`.
- **The bundle:** `.new is okay`, then mv -f: 54963ace, head 9c7a5dda (list-heads read again, with a read-only verify).
  b1/bundle holds only that file.

**After it** (22:34:14Z): worktree on sjl-15-5 = 9c7a5dda, `status --porcelain --ignored` 0 lines; main checkout
18345e2b, porcelain 0.

**Cont batch** at 2026-12-16T22:34:42Z (log L39), 16 files: the cleanup record before d; for d and each e step its
hashes.txt, reading and cleanup record; commit-candidate.txt, label-map.txt and label-map.sha256. Cont list b46aacb0
(5326). HASHCHECK OK 16 of 16 (AL L25715-L25760, 0 FAIL). The label map is listed before 3f's first step.

## 5. Not taken

- Steps a, b, c and c-35c were not re-run or edited. No allow row was added or changed; no admit change; no hashed or
  frozen file was edited.
- No by-hand dotnet or node; no by-hand read of config-v13.sh (it was hashed only, by the list's `-c`); no fetch
  (ls-remote only); no background loop or poll; no wrapper script file; no check-step by hand; no by-hand v13 call
  during a live gated run.
- No push of sjl-15-5, no PR and no CI. The only worktree move was commit-candidate's own `git merge --ff-only`.
- Q-155-115 was not needed and was not drafted.

## 6. Departures and slips of this stage

Each was recorded by `lib dep` at the time it was seen, between runs (pair lib+lib first).

1. **AL L25400 (DEPARTURE 2026-12-16T19:28:37Z; log L3).** Late record of the fix 13 verifier's denied read call
   (verifier problems item 1, session item 5). Nothing was written.
2. **AL L25495 (DEPARTURE 2026-12-16T19:30:20Z; log L10).** The stepc-owner check call ended with a status print of the
   exit code (`printf 'rc %s'` of `$?`), the banned `echo rc=$?` form. The check rests on its output file and HASHCHECK.
3. **AL L25552 (DEPARTURE 2026-12-16T20:26:41Z; log L18).** After c3e-d's exit line, a read call wrote a transient file
   `b1/c3e-g/readings/.d-info-3e` (10123 bytes, 98 lines, 1f80bb09; d's INFO lines) with a `2>&1` into it, a `; echo`
   and a status-label print. It was removed by rm -f of its literal path at 20:26:34Z (find: 0), before any listing.
   d's folder was not touched. RB-16b's AL L12312 is the same form.
4. **AL L25595 (DEPARTURE 2026-12-16T20:39:54Z; log L24).** The first write of the e-eval-neg reading (3fe97cdc) held
   one line built with a process substitution `<(true)`, a `2>&1` inside `$(...)` and `| head -0`, and the call ended
   with `; echo`. The reading was rewritten whole before listing (9493fc82) without that line.

Slips recorded in the log without DEPARTURE lines (none wrote a gated file or touched a gated input):
- **Log L21 (CORRECTION):** line 20's PREDICTION held a typed partial time (`20:28Z`), corrected before the launch.
- **Log L20:** a read printf named `b1/c3d-g/<e>/tests.rc`, which the e steps do not have; bash printed "No such file"
  three times and nothing was written. The rc figure was read from run_test262.rc.
- **Log L24:** the call that wrote the first e-eval-neg reading carried a placeholder tool description; no effect.

No gated result depends on any item above, and no retake is proposed.

## 7. Session points (none decided here)

- **SP-1:** accept AL L25400, L25495, L25552 and L25595, with the CORRECTION log L21, as departures with no retake.
- **SP-2:** take commit-candidate's own bundle step as the bundle anew, as (lxxxii) SP-3 did for 3d.
- **SP-3:** the next stage's first batch lists this report and this log as they finally stand, a dated copy of
  `b1/notes/plan.md` (backup-v13.sh appends to it) and its own S-7 copy.
- **SP-4:** `b1/notes/v13-fix13-actions.log` (0afddce6, now cont-listed at L5505) is left out of this backup, as the
  fix 13 verifier's session item 3 (its line 49's code token, which the backup's address check refuses) is not yet
  ruled. The thirteen v13-fix13-backup records are listed; the six not in 4acc1752 are carried by this backup.
- **SP-5:** carried as they stood: M-1's lib refusal in b1ref_ext_first to the next v13 change after 3e (now
  committed); 3f and 3g still stop on a timing-only step-c fail (147a is 3e only); 3g inherits 3e-09 and the arrow
  `var arguments` family (146a).
- **Next:** commit 3f's design and gated steps take `A3_PREV=b1/c3e-g`. Its label map c9f5ff20 maps c -> c-35c, and
  `c-35c/rows.tsv` 94df923a is the whole 7552-row population.
- **NEXT_Q:** none pending; Q-155-115 unused (the next new number); Q-155-106 reserved.

## 8. Backup and close (log L40-L46)

- **Close order ((liv) SI-2):** the pair lib+lib, then HASHCHECK of `trailers.txt` OK 46abfaae (AL L25761-L25763,
  22:36:41Z), then the message `b1/notes/RB-23-backup/backup-message.txt` f0c5915c (17 lines; its last two lines are
  cmp-equal to trailers.txt; 0 body lines matching `b1/`, `@`, `c-35c`, `dev-` or `c3e-`).
- **Step-file names compared with commit 3d's backup list before staging ((liv) SI-3):**
  `b1/notes/RB-23-backup/stepfile-compare.txt` 5de8ceb0.
  - 3d had 211 step-folder files; this list has 226; 208 are in both.
  - 3 are absent here: 3d's three RB-19 read/ copies.
  - 18 are here and not in 3d's list: allow-prev.txt, c/STEPC.txt, the nine c-35c records, q-155-110-filled.md,
    stepc-owner.txt and the five RB-22 read/ copies.
  - Per step the counts equal 3d's (a 14, b 21, d 97, each e step 14, readings 7), except c (16 = 15 + STEPC.txt).
- **File list:** `files.txt` 5534249f, 246 paths, 0 wf-output paths. Staged sums: `staged-sha256.txt` e1fcd2e7 (246).
  Every staged file was cmp-equal to its source, and the staged path list equals files.txt.
- **Hygiene and remote check:** `backup-v13.sh --no-push` gave hygiene OK (`hygiene-no-push-1.txt` afdf42a9).
  ls-remote before the push gave 4acc1752, as expected (`lsremote-before-push.txt` 42381662).
- **Push:** `backup-v13.sh`, rc 0 (`backup-push.txt` d664d396; stderr `backup-push-stderr.txt` 0bfb4cc6, 295 bytes:
  the remote's moved-repository notice and the push line `4acc1752..ec313e1c`).
  - Backup commit **ec313e1ce1465a093dd831ac112c6eb5f8d5f9c3**, tree 0b09d229. Its parents are 4acc1752 and o3e
    9c7a5dda (sjl-15-5's head).
  - A fast-forward 4acc1752..ec313e1c (merge-base --is-ancestor OK); ls-remote afterwards was equal.
  - The tree holds 246 files, all under `sjl155-backup/`, with 0 wf-output paths. Every blob equals
    staged-sha256.txt, and the message is equal (diff 0 lines).
  - The staging folder was removed after the checks.
  - backup-v13.sh appended its line (22:37:55Z) to `b1/notes/plan.md`, which now reads 51f2f0dd (60 lines).
- **What the backup carries:** the stage log's lines 1-41 (staged ec0f56e4); this report's sections 0-7 (staged
  92ec950d); `b1/notes/plan.md` as f3e509ab, before backup-v13.sh's append; the commit folder's records in 3d's
  selection with the c-35c records and the owner record; RB-22-report.md (final); the six fix 13 close records not in
  4acc1752; the paper check; the cont list b46aacb0.
- **Close cont batch** at 2026-12-16T22:38:25Z: the eight RB-23-backup records and the in-stage S-7 copy 84eb57ef.
  - Cont list **4d52d2911aee100a448a286efe3bdd3639cbb9d16d76c379bbfba6b13e4f025f** (5335 entries).
  - HASHCHECK OK 9 of 9 (AL L25779-L25803).
- **running-stages.txt** reads `none 2026-12-16T22:38:37Z` (804cff27).
- **Left for the next stage's first batch:** this report and the stage log as they finally stand, and a dated copy of
  `b1/notes/plan.md` (51f2f0dd).

## 9. Final state (log L47)

- **sjl-15-5 = 9c7a5ddaacead9d2ae993404b62abda1e0d6ac7a (commit 3e)** in `/home/user/js-sjl155`. The worktree is
  clean, and the branch has never been pushed.
- **Main checkout:** 18345e2b, porcelain 0. Broiler.VM: 731c0afc, porcelain 0.
- **Backup branch** `claude/busy-lamport-m3yprr-sjl155-backup` = ec313e1c. Bundle `b1/bundle/sjl-15-5.bundle`
  54963ace, head 9c7a5dda.
- **Machine:** gated.txt `none 2026-12-16T22:32:58Z`; launch-events.log 350 lines. Nothing is live: no build tree,
  suite, staging folder or stray file.
- **actions-v13.log for this stage:** L25393-L25808 hold 319 V13CHECK, 88 HASHCHECK and 4 DEPARTURE (L25400, L25495,
  L25552, L25595), with 0 FAIL or REFUSED.
- **Commit folder `b1/c3e-g`** is the commit's record: all seven steps and c-35c; stepc-owner.txt, commit-candidate.txt
  and the label map c9f5ff20 (listed); seven readings and the cleanup records. It is ready to be commit 3f's A3_PREV.
- **Owner questions:** none pending, none drafted. Q-155-115 is the next new number; Q-155-106 stays reserved.

## 10. Review fixer (appended after the close; sections 0-9 are unchanged)

Written by the RB-23 review fixer, who ran no gated step, build, launch or commit and changed no output, hash, object,
commit or branch. Its log lines are 48 onward in `b1/notes/RB-23-actions.log`; its v13 lines are AL L25809 onward.

**Findings.** Each holds; none changes a step result, a prediction, the commit, the label map, the bundle or the
backup. No re-run, code change or owner question follows (log line 55).

| lens | finding | holds | late DEPARTURE | CORRECTION |
|---|---|---|---|---|
| moves-and-record | should-fix: its own `b1/c3e-paper/.x` (written 22:40:37Z, removed 22:40:43Z) | yes; also its unreported 22:40:29Z `&& echo &&` | AL L25846 | 5 |
| moves-and-record | nit: the 20:27:43Z tests.rc read slip, log only | yes (the note is in log line 20) | AL L25837 | 4 |
| gate-procedure | should-fix 1: six `2>&1` inside `$(...)` by the implementer | yes | AL L25829 | 1 |
| gate-procedure | should-fix 2: the fix 13 verifier's 19:18:52Z `; echo "run-step cmp $?"` | yes | AL L25840 | 2 |
| gate-procedure | should-fix 3: the paper check's separator prints and `2>&1` inside `$(...)` | yes; its self-report is in its returned notes, not in the file | AL L25843 | 3 |
| gate-procedure | nit: the log-only read slips (log lines 20 and 24) | yes | AL L25837 | 4 |
| gate-procedure | its own denied 22:41:09Z call | yes; nothing written | AL L25849 | 5 |
| commit-and-hygiene | nit: its own denied 22:43:03Z call | yes; nothing written; also its unreported 22:42:48Z `echo "== $s"` loop | AL L25852 | 5 |

The fixer's own slips (two `; echo` read calls; a stamp range in its re-entry line, corrected at log line 53) are
AL L25834.

**Corrections to this report** (log lines 56-60; the text above is not edited):

1. Section 6's lead (L191) and SP-1 (L215): the implementer's six `2>&1` inside `$(...)` were not recorded at the time;
   they are recorded late at AL L25829. Section 9's count (L274-L275) stands for L25393-L25808 only. The
   `-c not OK lines 0` figures they fed were re-read without the construct at 2026-12-16T22:48:07Z: 0 in each of 19
   folders.
2. Section 2 item 1 (L62-L63) and section 6 item 1 (L193-L194): the fix 13 verifier also ran an unreported status
   print at 19:18:52Z; recorded late at AL L25840.
3. Section 2 items 1 and 6 (L62-L63, L73-L75): the paper check `paper-check-rb23.md` 7b01554b used banned prints at
   19:22:38Z and 19:24:13Z that its notes denied; recorded late at AL L25843. The file is not edited.
4. Section 6's log-only slips (L205-L209): the two read slips are recorded late at AL L25837.
5. Section 9 (L272-L273): true when read at the close; afterwards the moves-and-record lens wrote and removed
   `b1/c3e-paper/.x`, and two lens write calls were denied. Recorded late at AL L25846, L25849 and L25852.

**Session items** (log lines 61-67; none decided here):

- **fix SI-1** (widens SP-1): accept AL L25829, L25834, L25837, L25840, L25843, L25846, L25849 and L25852 as late
  departures with no retake, with SP-1's four and log line 21.
- **fix SI-2:** one form for a hashes.txt count in readings, `n=$( (cd <d> && sha256sum -c --quiet hashes.txt) | wc -l )`,
  with stderr left to the terminal.
- **fix SI-3:** every read slip gets a lib dep line at the time, even one that wrote nothing.
- **fix SI-4:** every agent scans its own transcript for the banned forms before it hands back.
- **fix SI-5:** rule that `2>&1 | cat` is not a real pipe.
- **fix SI-6** (replaces SP-3; SP-4 stands): the next stage's first cont batch lists this log and this report as they
  stand at the fixer's close, a dated copy of `b1/notes/plan.md` and its own S-7 copy.
- **NEXT_Q:** none pending; Q-155-115 unused; Q-155-106 reserved.

**Backup.** The fixer's records go in a closing `backup-v13.sh` fast-forward from ec313e1c (log lines 69 onward).
