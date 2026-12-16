# RB-16b report: commit 3c continued from step d under answer 136a; commit 3c made

Stage RB-16b (B1_STAGE=RB-16), SJL-15.5 B-1 redo. Written by the implementer: sections 0-7 before the closing backup
push, sections 8-9 after it. Stage log: `b1/notes/RB-16b-actions.log` (cited as "log Ln"); the shared v13 log:
`b1/notes/actions-v13.log` (cited as "AL Ln"). Paths are relative to `sjl-rest2/s155/` unless they start with `/`.
Every figure is read from a named file. Sums are SHA-256, the first 8 hex digits unless given whole.

## 0. Result

- **COMMIT 3c MADE.** `commit-candidate-v13.sh` fast-forwarded `sjl-15-5` from R3
  `f711a2b02da8036ccb28cb61110dc5f4b7db6e76` to o3c `d34e52793775c712051de3f35d6d5c58d8543108`. The tree is
  `d28b01d0`, with one parent R3. This is the gated object itself, never amended: 5 files changed, 223 insertions and
  55 deletions. It is not pushed. Record: `b1/c3c-g/commit-candidate.txt` dcf561ab (log L35).
- **The owner record was filed, listed and checked before step d's launch.**
  - `b1/c3c-g/stepc-owner.txt` 0dc57a39ee1c041c9fdfbb70533206e4ac0c400f0c799b2776d75acc76c03e86 is cmp-equal to fix
    11's expect files. It was listed in batch 21:28:59Z and cont-recorded at 2026-12-15T21:28:59Z.
  - `lib-v13.sh stepc-owner` printed `stepc-owner OK` (b1/notes/RB-16b-stepc-owner-check.txt 1ccc7606) at 21:29:25Z.
  - c3c-d started at 21:30:26Z.
- **All four gated steps ran under list 512ac15c and came out exactly as predicted.** No stop occurred and no owner
  question was drafted.
- **commit-candidate's own checks:**
  - It kept a, b and c as taken under c67f0b3d, through the coded carry.
  - It accepted the owner route at c: `listed by 2026-12-15T21:28:59Z (limit 2026-12-15T21:30:26Z)`.
  - It wrote the label map `b1/c3c-g/label-map.txt` c9f5ff20, which reads a=a b=b **c=c-35c** d=d and maps each e step
    to itself. It wrote this before `git merge --ff-only`.
- **Bundle:** `b1/bundle/sjl-15-5.bundle` 86aa19d3403c32c42dae6e6b31c941b6051798a0e16ca78276f6973e7b81baf2
  (498038280 bytes), head d34e5279. It was made by commit-candidate's own create-beside, verify and mv -f step, which
  is RB-7's form.
- No compile, development, diag or modules check was spent. Budgets left: compile 5, development 2, diag 0.

| step | runs.tsv | SUMMARY (check-step.txt) | rows.tsv | reading |
|---|---|---|---|---|
| d | rc=0 wall=2341.0s maxrss=821MB | `SUMMARY d stop=0 note=191 rows=111716 rc=0` | 52e1205b; vs c3b-r/d L213 and L38172 only | readings/d-reading.txt 9534b90d |
| e-eval-neg | rc=0 wall=453.2s | `SUMMARY e-eval-neg stop=0 note=0 rows=694 rc=0` | 5321421e = c3b-r = `$REF` | readings/e-eval-neg-reading.txt 50418b52 |
| e-annexb-neg | rc=0 wall=1320.6s | `SUMMARY e-annexb-neg stop=0 note=0 rows=2102 rc=0` | b4c9c12e = c3b-r = `$REF` | readings/e-annexb-neg-reading.txt fe59a8b5 |
| e-class-neg | rc=0 wall=3625.3s maxrss=911MB | `SUMMARY e-class-neg stop=0 note=0 rows=5924 rc=0` | da520194 = c3b-r = `$REF` | readings/e-class-neg-reading.txt 68d30972 |

Steps a, b, c and c-35c (RB-16, under c67f0b3d) were not re-run or edited. Their hashes still check: a 3cb98913,
b 757e7af7, c 74a9aadb, c-35c 14838fab, each with 0 bad (log L2).

## 1. Re-entry (log L2)

Read 2026-12-15T21:27:44Z to 21:27:53Z. Every value matched the brief.

- **Lists and records:**
  - records 230c12cc; plan.md 200962b9;
  - v13 list 512ac15c (= B1_LIST_SHA256): `-c` gives 26 entries, 0 not OK;
  - MANIFEST 43a6fef0 (0 not OK); admit fec84c53;
  - `$REF/MANIFEST.sha256` 93158930 (0 not OK);
  - cont-check `cont list OK: 0172333…ea1bcf 1727 entries` (AL L12202-L12203);
  - live is empty (AL L12204-L12206).
- **Worktree:** on sjl-15-5 = R3, with `status --porcelain --ignored` giving 0 lines.
- **o3c:**
  - a commit with tree d28b01d0 and the single parent R3; dangling;
  - its message is cmp-equal to message-3c.txt 7d248740, whose last two lines equal trailers.txt;
  - its diff names are cmp-equal to paths.txt 3e81cf4e, and deleted.txt is 0 bytes.
- **Repositories:** broiler.js 18345e2b and Broiler.VM 731c0afc, both with porcelain 0.
- **Machine and logs:**
  - gated.txt `none 2026-12-15T19:45:27Z`; launch-events.log has 284 lines, the last `exit c3c-c rc=10`;
  - running-stages 7a4ca138;
  - no build tree, suite or staging folder; no dotnet, node, tail or v13 process.
- **Remote and bundle:**
  - ls-remote at 21:27:46Z (b1/notes/RB-16b-lsremote-reentry.txt) gave the backup tip
    7e9486aff9040fb7822409aab11ab1f3ba412f4f, main 18345e2b and no sjl-15 ref;
  - the bundle was 3c1a6966, head f711a2b0.
- **b1/c3c-g:** stepc-owner.txt and d were absent.

## 2. The owner record, its listing and check, before step d (log L3-L11)

1. **READING** (log L3) came before anything was filed. It named the source, the path spelling and why the
   cont-record was needed.
2. **S-7 and dated copies** went under b1/notes, not b1/c3c-g:
   - `RB-16b-running-stages-7a4ca138.txt` and `RB-16b-notes-plan-427b07ac.md`, both 0444 and cmp-equal (log L4).
3. **HASHCHECK before the batch**, each after its pair lib+lib, 6 of 6 OK (AL L12207-L12224):
   - the two fix 11 expect files and the dated text 280cdf1f;
   - commit-id.txt and allow-prev.txt;
   - v13-fix11-report.md.
4. **Filed** at 21:28:38Z (log L5). `b1/c3c-g/stepc-owner.txt` is a cp of
   `v13/work/fix11-dry/stepc-owner-expect-c3c-g-final.txt`, and it is the only write to b1/c3c-g before d.
   - It is 378 bytes in 4 lines, with 3, 4, 7 and 5 TAB-separated fields, LF-ended and with 0 CR.
   - It is cmp-equal to both expect files.
   - `lib-v13.sh stepc-owner-expect <abs>/b1/c3c-g 3c | cmp -s - <record>` gave rc 0. That reads the figures now
     from `c/timing.txt` (`outcome=Failed duration=00:00:15.5980000`; `wideMs=2956 baselineMs=315 ratio=9.4`), from
     `c-35c/timing.txt` (`outcome=Passed duration=00:00:11.2530000`) and from `c-35c/check-step.rc` (0).
   - Output: `b1/notes/RB-16b-stepc-owner-cmp-check.txt`.
5. **First cont batch** at 2026-12-15T21:28:54Z (log L6), with 7 files:
   - v13-fix11-actions.log 99795710 (as it stands; v13-fix11-report.md was already listed at 026b7679);
   - the plan copy and the S-7 copy;
   - paper-check-rb16b.md 5e6c8a82;
   - the ls-remote output;
   - stepc-owner.txt and its cmp-check.

   Its checks:
   - before: live empty, and cont-check OK 0172333;
   - after: cont list e49f9c86 (1734);
   - HASHCHECK OK 7 of 7, each after its pair (AL L12227-L12254, 0 FAIL).
6. **cont-record by hand** (pair AL L12255-L12256) gave `2026-12-15T21:28:59Z e49f9c86… 336154 1734` in
   `b1/logs-v13/cont-recorded.txt`.
7. **READING** (log L7), then the check (log L8): pair AL L12257-L12258, then `lib-v13.sh stepc-owner <abs>/b1/c3c-g 3c`
   rc 0, with its own HASHCHECK of the record at AL L12259. The output is `b1/notes/RB-16b-stepc-owner-check.txt`
   1ccc7606:
   `stepc-owner OK commit 3c: answer 136a (…/v13/docs/stepc-owner-136a-2026-12-15.md 280cdf1f…); first taking
   outcome=Failed duration=00:00:15.5980000 wide=2000 wideMs=2956 baselineMs=315 baseline=500 ratio=9.4; 35c rerun
   outcome=Passed duration=00:00:11.2530000, check-step.rc 0; record …/b1/c3c-g/stepc-owner.txt 0dc57a39… listed by
   2026-12-15T21:28:59Z (limit 2026-12-15T21:29:25Z); label c -> c-35c`. This is as read before.
8. **Second cont batch** at 21:29:38Z: the check output. The cont list became ec988ae9 (1735), with HASHCHECK OK at
   AL L12266.
9. **running-stages.txt** was rewritten with the one RB-16 row (efd8421e; log L9), after the S-7 copy was listed.
10. **Cleanup before d** went to `b1/notes/RB-16b-cleanup-before-d.txt` 32f42bde; both trees were absent (log L10).
    Log L11 corrects L10's "--plan rc 0": the plan's output went through `| head -5`, and its status was 141 (SIGPIPE).

## 3. The gated steps (log L12-L33)

Each step followed the same sequence:
- a PREDICTION line, in an earlier second than its launch call's first V13CHECK, naming that AL line;
- a RUN FORM line with the exact text (`bash -c "$CMD"`, no script file);
- the pair lib+launch-v13.sh, and launch-v13.sh's own stdout line logged;
- foreground waits of `timeout 590 tail --pid=<launcher> -n 0 -f b1/notes/trailers.txt | wc -c`, one tail of
  launch-events.log each;
- an end line, a reading file under `b1/c3c-g/readings/`, then the pair lib+cleanup-v13.sh and the cleanup.

The launch form (step d; the e steps differ only in label, step and out):
`cd $S && env -u A3_PREV_LABEL -u A3_A_LABEL -u B1_LABEL -u B1_DEV_SNIPPETS
B1_LIST_SHA256=512ac15c11c51de3851fc58411e5f4a4af03ed4ca09e617908823f8f335c8111 B1_STAGE=RB-16 A3_PREV=$S/b1/c3b-r
A3_ALLOW=$S/b1/c3c-g/allow-prev.txt B1_COMMIT_ID=3c B1_PROBES=$S/b1/inputs/b1probes-86
B1_SNIPPETS=$S/b1/inputs/snippets-d-82 bash $V/launch-v13.sh c3c-d d d34e5279… $S/b1/c3c-g/d`.

| step | PREDICTION (UTC) | first V13CHECK | launcher pid | start -> exit | hashes.txt | cleanup after |
|---|---|---|---|---|---|---|
| d | 21:30:09Z | AL L12271, 21:30:21Z | 11357 | 21:30:26Z -> 22:09:28Z rc 0 | 41f894a1 (117, 0 bad) | 261af046 (1712 MiB; suite absent) |
| e-eval-neg | 22:11:40Z | AL L12315, 22:11:48Z | 24475 | 22:11:53Z -> 22:19:27Z rc 0 | a688baa6 (26, 0 bad) | cdaec588 (1615 + 238 MiB) |
| e-annexb-neg | 22:19:59Z | AL L12355, 22:20:08Z | 615 | 22:20:13Z -> 22:42:14Z rc 0 | 3cc99d3e (26, 0 bad) | 66e78f94 (1615 + 238 MiB) |
| e-class-neg | 22:42:47Z | AL L12395, 22:42:55Z | 25099 | 22:43:01Z -> 23:43:26Z rc 0 | 832205bf (26, 0 bad) | 9c72b178 (1615 + 238 MiB) |

### Step d, by key (readings/d-reading.txt 9534b90d)

**check-step.txt** (094f11bd): `SUMMARY d stop=0 note=191 rows=111716 rc=0`. check-stops.tsv is empty.
- **NOTE 191** = d|probe 120 + d|vec 38 + d|snippet 33.
  - 189 cite admit-v13.tsv against `$REF`. These are 3b's 187 (the same lines: 76e28bf1 = c3b-r-d's ref= NOTE lines),
    plus:
    - L117 `V010-FF4 ref="2,2" now="2,1"` (admit-v13.tsv:2258);
    - L165 `ff4/0002 ref=classified-divergence|value: str:"2,2" now=match (divergence no longer holds)|value:
      str:"2,1"` (admit-v13.tsv:2148).
  - 2 are against 3b, `allowed` by `allow-prev.txt:1` (L291, V010-FF4) and `:2` (L292, ff4/0002), each once.
- **INFO 96** d|b1probe. They equal c3b-r-d's 59cc0984 once their two `commit 3b`/`commit 3c` texts are swapped.
- 0 `not used` lines.

**rows.tsv** 52e1205b holds 111716 rows: 111377 vec, 171 probe, 86 b1probe and 82 snippet.
- Against `b1/c3b-r/d/rows.tsv` a768671a it differs in exactly L213 and L38172, the two moves. **The vector's printed
  string is exactly the allow row's**, `match (divergence no longer holds)|value: str:"2,1"`, which settles the open
  point.
- Against `$REF` 199 rows differ (c3b-r: 197).
- The probe answers differ from c3b-r's in L128 (V010) only.
- 81 of 82 snippet outputs are cmp-equal to c3b-r's. 3b-17's is equal once the build label is swapped, c3c-d ->
  c3b-r-d.

**Other checks:**
- 0 InvalidOperationException rows; WARNINGS d new=0; freeze 6 OK.
- env.txt names:
  - B1_LIST_SHA256=512ac15c, and commit id 3c;
  - A3_PREV b1/c3b-r, and A3_ALLOW fc2d2240 `listed by 2026-12-15T19:31:04Z`;
  - B1REF adc48e87 `commit 3c`, and the docs-only hop f711a2b0 (parent 541ebb42).

### The e steps

Each is rc 0 with STOP 0, NOTE 0 and INFO 0, and its rows.tsv is cmp-equal to b1/c3b-r's and `$REF`'s.

| step | passed | failed | skipped | run_test262 | note |
|---|---|---|---|---|---|
| e-eval-neg | 660 | 0 | 34 | rc=0 | |
| e-annexb-neg | 1999 | 4 | 99 | rc=1, as c3b-r | block-decl-func-skip-arguments.js and script-decl-lex-collision.js, original and terser |
| e-class-neg | 5144 | 33 | 747 | rc=1, as c3b-r | failed keys c611893b = c3b-r's |

**Every step:** WARNINGS new=0 and freeze 6 OK. The watchdog FLAGs (consumption peaks 1730, 1615, 1616 and 1619 MiB)
are recorded only, under (xxviii).

## 4. commit-candidate, label map, bundle (log L34-L36)

**Before it** (log L34):
- The originals `b1/c3c/{message-3c,paths,deleted}.txt` and `stepc-owner.txt` passed HASHCHECK (AL L12438-L12449).
- live was empty (AL L12450-L12452), and gated.txt read `none 2026-12-15T23:43:26Z`.
- The PREDICTION line was written before the call.

**The call** (RB-11's form): `commit-candidate-v13.sh <abs>/b1/c3c-g d34e5279… f711a2b0… d28b01d0…
<abs>/b1/c3c/message-3c.txt <abs>/b1/c3c/paths.txt <abs>/b1/c3c/deleted.txt --no-backup`, with B1_LIST_SHA256=512ac15c,
after the pair lib+commit-candidate (AL L12453-L12454). It ended rc 0, `COMMIT-CANDIDATE OK`
(23:44:22Z to 23:44:25Z).

What it checked and wrote:
- **Steps a, b and c:** each `taken under the v13 list c67f0b3d…, which v13 fix 11 superseded; kept as taken (answer
  136a, ruling (lxxvii))`.
- **At c, the owner route:**
  - dfirst is c3c-d's start, 21:30:26Z.
  - `stepc-owner OK … listed by 2026-12-15T21:28:59Z (limit 2026-12-15T21:30:26Z); label c -> c-35c`.
  - Then `step c: answer 136a's owner record (commit 3c), label c -> c-35c`.
- **c-35c, d and the three e steps:** rc 0, with hashes, env and exit line OK. There was one A3_PREV and one allow sum,
  fc2d2240.
- **The object and tree checks:** msgcheck rc=0; pathguard `5 changed, 5 declared (incl. 0 deleted)`; greps rc=0; the
  five frozen blobs OK; frontend freeze OK.
- **Label map:** `b1/c3c-g/label-map.txt` c9f5ff20 and `label-map.sha256` 4fa94d1a, written before the merge.
- **The merge:** `Updating f711a2b0..d34e5279 Fast-forward`.
- **The bundle:** `.new is okay`, then mv -f, giving 86aa19d3 with head d34e5279. b1/bundle holds only that file. No
  second by-hand bundle was made, as at RB-11.

**After it** (23:44:31Z):
- The worktree is on sjl-15-5 = d34e5279, and `status --porcelain --ignored` gives 0 lines.
- The main checkout is 18345e2b, with porcelain 0.

**Cont batch** at 2026-12-15T23:44:58Z (log L36), with 16 files:
- the cleanup record before d;
- the four step hashes, four readings and four cleanup records;
- commit-candidate.txt, and the label map and its sum.

The cont list became bbd002fb (1751). HASHCHECK was OK 16 of 16, each after its pair (AL L12460-L12514, 0 FAIL). The
label map is listed before 3d's first step.

## 5. Not taken

- **Re-runs and edits:** steps a, b, c and c-35c were not re-run or edited. No allow row was added or changed, and no
  hashed or frozen file was edited.
- **By-hand actions not taken:**
  - no by-hand dotnet or node;
  - no by-hand read of config-v13.sh;
  - no fetch (ls-remote only);
  - no background loop or poll;
  - no wrapper script file;
  - no check-step by hand.
- **No push of sjl-15-5, no PR and no CI.** The only worktree move was commit-candidate's own `git merge --ff-only`.
- **Owner question:** Q-155-102 was not needed, so it was not drafted. NEXT_Q stays as a new number from Q-155-102.

## 6. Departures and slips of this stage

Each was recorded by `lib dep` at the time it was seen (pair lib+lib first).

1. **AL L12312 (DEPARTURE 2026-12-15T22:10:04Z; log L15).** In the c3c-d reading call (22:09:47Z),
   `grep ^INFO d/check-step.txt > b1/c3c-g/readings/.x 2>&1` wrote a transient file into b1/c3c-g/readings. That
   broke three rules: it was a transient file, its 2>&1 went into a file and not a pipe, and it was a write to
   b1/c3c-g outside the record and readings forms.
   - The file was 9783 bytes and 96 lines (f45c1191, d's INFO lines).
   - It was read and then removed by rm -f of its literal path at 22:09:51Z, before any listing. d's folder was not
     touched.
2. **AL L12435 (DEPARTURE 2026-12-15T22:53:13Z; log L31).** Six identical foreground wait calls for c3c-e-class-neg
   were sent together and ran at the same time. All six ended by timeout at 22:53:02Z. They were read-only tail, timeout
   and wc processes that wrote nothing. From then on, one wait at a time.
3. **AL L12520 (DEPARTURE 2026-12-15T23:48:31Z; log L39).** The backup staging call ended with a stray trailing
   `find <staging> -type f -printf %P | LC_ALL=C sort | cmp -s - <(true)`: one process substitution. It compared
   the staged path list with an empty stream, printed nothing and wrote nothing. The staging, its cmp checks (246
   staged, 0 differing) and staged-sha256.txt ran before it. The set comparison was then redone through one pipe
   (`{ find; cat files.txt; } | sort | uniq -u | wc -l` gave 0). The staged log and report were retaken with this
   item (log L40).

Slips recorded in the log without DEPARTURE lines (none wrote a gated file or touched a gated input):
- **Log L11 (CORRECTION):** the cleanup `--plan` call's status was 141 (SIGPIPE through `| head -5`), not rc 0.
- **The d reading was rewritten whole before listing** (22:11:15Z, 9534b90d). The first write, 04408372, took runs.tsv's
  line by the prefix `c3c-d`, which also caught `c3c-diag-1`.
- **The backup message was rewritten whole before any check or listing** (4f61bcf7). Its first text, 9470eaf9, named
  the folder by a `b1/` path, which msgcheck (4) refuses.

No gated result depends on any item above, and no retake is proposed.

## 7. Session points (none decided here)

- **SP-1:** accept AL L12312, L12435 and L12520 as departures, with no retake.
- **SP-2:** the next stage's first batch should list this report and this log as they finally stand, a dated copy of
  `b1/notes/plan.md` (backup-v13.sh appends to it) and its own S-7 copy.
- **SP-3:** take commit-candidate's own bundle step as the brief's "bundle anew in RB-7's form", as RB-11 SP-3 did.
- **SP-4:** the 13 older `s155/*-wf-output*.md` files that the fix 11 verifier named are still not in the cont list by
  name. This stage did not touch or list them, and they stay out of backups.
- **Next:** commit 3d's design and gated steps take `A3_PREV=b1/c3c-g`. That folder's label map c9f5ff20 maps
  c -> c-35c, and c-35c/rows.tsv (94df923a) is the whole 7552-row population.
- **NEXT_Q:** no question is pending. The next new number is Q-155-102.

## 8. Backup and close (log L37-L43)

- **Close order ((liv) SI-2):**
  1. The pair lib+lib, then HASHCHECK of `trailers.txt` OK 46abfaae (AL L12515-L12517, 23:45:43Z).
  2. Then the message `b1/notes/RB-16b-backup/backup-message.txt` 4f61bcf7 (13 lines; its last two lines are
     cmp-equal to trailers.txt). Its first text, 9470eaf9, named a `b1/` path. It was rewritten whole before any
     check, because msgcheck (4) refuses such a path.
- **Step-file names compared with commit 3b's backup list before staging ((liv) SI-3):**
  `b1/notes/RB-16b-backup/stepfile-compare.txt` 0979afb8.
  - 3b had 213 step-folder files; this list has 230.
  - 2 are absent here: 3b's two RB-11-named read/ copies.
  - 19 are here and not in 3b's list: c/STEPC.txt, the nine c-35c records, q-155-101-filled.md, stepc-owner.txt and
    the seven read/ copies.
  - Per step, the counts equal 3b's (a 14, b 21, d 97, each e step 14), except c (16 = 15 + STEPC.txt). Snippets are
    82/82 and readings 7/7.
- **File list:** `files.txt` 1e74a828, 246 paths, 0 wf-output paths. Staged sums: `staged-sha256.txt` a38ef31e (246).
  Every staged file was cmp-equal to its source, and the staged path list equals files.txt.
- **Hygiene and remote check:** `backup-v13.sh --no-push` gave hygiene OK (`hygiene-no-push-1.txt` afdf42a9).
  ls-remote before the push gave 7e9486af, as expected (`lsremote-before-push.txt` f1876cbb).
- **Push:** `backup-v13.sh`, rc 0 (`backup-push.txt` d6d21b31; stderr `backup-push-stderr.txt` 234c2daf, the remote's
  moved-repository notice and the push line).
  - Backup commit **d8503767fa2dd868d91c79cb9bf1aa37d1727449**, tree 1d966f4c. Its parents are 7e9486af and o3c
    d34e5279 (sjl-15-5's head).
  - A fast-forward 7e9486af..d8503767; ls-remote afterwards was equal.
  - The tree holds 246 files, all under `sjl155-backup/`, with 0 wf-output paths. Every blob equals staged-sha256.txt,
    and the message is cmp-equal.
  - The staging folder was removed after the push.
  - backup-v13.sh appended its line to `b1/notes/plan.md`, which now reads 990ec5a1.
- **What the backup carries:**
  - the stage log's lines 1-40;
  - this report's sections 0-7, as retaken with section 6 item 3;
  - `b1/notes/plan.md` as 427b07ac, before backup-v13.sh's append.
- **Close cont batch** at 2026-12-15T23:49:50Z: the eight RB-16b-backup records and the in-stage S-7 copy efd8421e.
  - Cont list **98d4542172451346c6521b1cfbe2902b7c97113ec0c12e8ddb497f2661589eba** (1760 entries).
  - HASHCHECK OK 9 of 9 (AL L12527-L12560).
- **running-stages.txt** reads `none 2026-12-15T23:50:00Z` (23c64fba).
- **Left for the next stage's first batch:** this report and the stage log as they finally stand, and a dated copy of
  `b1/notes/plan.md` (990ec5a1).

## 9. Final state (log L44)

- **sjl-15-5 = d34e52793775c712051de3f35d6d5c58d8543108 (commit 3c)** in `/home/user/js-sjl155`. The worktree is
  clean, and the branch has never been pushed.
- **Main checkout:** 18345e2b, porcelain 0. Broiler.VM: 731c0afc, porcelain 0.
- **Backup branch** `claude/busy-lamport-m3yprr-sjl155-backup` = d8503767. Bundle `b1/bundle/sjl-15-5.bundle`
  86aa19d3, head d34e5279.
- **Machine:** gated.txt `none 2026-12-15T23:43:26Z`. Nothing is live: no build tree, suite, staging folder or stray
  file.
- **actions-v13.log for this stage:** L12202-L12565 hold 289 V13CHECK, 72 HASHCHECK and 3 DEPARTURE (L12312, L12435,
  L12520), with 0 FAIL or REFUSED.
- **Commit folder `b1/c3c-g`** is the commit's record:
  - all seven steps and c-35c;
  - stepc-owner.txt, commit-candidate.txt, and the label map c9f5ff20 (listed);
  - seven readings and the cleanup records.

  It is ready to be commit 3d's A3_PREV.
- **Owner questions:** none pending, none drafted. The next new number is Q-155-102.

## 10. Correction (after the close)

- **CORRECTION to section 0, second bullet:** "listed in batch 21:28:59Z" should read "listed in batch
  2026-12-15T21:28:54Z". 21:28:59Z is the by-hand cont-record time (section 2 items 5 and 6 and log L6 are right).
  Sections 0-7 are not edited, because they are the backed-up text (c42e0107).

## 11. Review fixer (log L47 onwards)

Three lenses reviewed RB-16b: moves-and-record (2 nits), gate-procedure (3 nits) and commit-and-hygiene (2 nits). All
seven findings hold. None changes a gated output, hash, object, commit or branch, and none needs a retake. No owner
question is needed.

**Late departures** (lib dep, actions-v13.log L12584-L12595, each event stamped at the fixer's call):
- **L12586:** the implementer's own recording call for L12435 (pair L12433-L12434 and the dep, 22:53:13Z) ran by hand
  while c3c-e-class-neg held the gate (22:43:01Z to 23:43:26Z). This breaks the machine rule (gate-procedure nit 1).
- **L12589:** the reviewers' self-reported strays. This covers the moves-and-record reviewer's `c3bref.x`, written and
  removed under sjl-rest2 (sum 21f5a58e), which explains sjl-rest2's directory mtime of 23:51:45Z. It also covers the
  commit-and-hygiene reviewer's harness spill and its cat of a missing path.
- **L12592:** the v13 fix 11 verifier's slips (a)-(c). Its output said they were "to be recorded late", but RB-16b did
  not record them.
- **L12595:** the fixer's own harness spill of one read.

**Corrections** (log lines appended; sections 0-10 of this report unchanged):
1. **Section 6 item 2 and log line 31.** The waits' DEPARTURE was itself recorded by a by-hand call inside the live run
   (L12586). Read section 6 as four items, not three.
2. **Times copied from earlier tool output.** Some times inside log lines 15, 16, 21, 26, 31, 32 and 34, and inside AL
   L12312, L12435 and L12520, were copied by hand from earlier tool output. Some are approximate or truncated, and the
   same applies to section 6 items 1-2. Read them as carried, not exact. Each line's own stamp, the ordering stamps and
   the times read from files are not affected.
3. **The run_test262 rc predictions.** The predictions for e-annexb-neg and e-class-neg did not fix this figure. c3b-r's
   values, read by the fixer, are 1 and 1 (e-eval-neg 0), and c3c-g's are equal. Every gate figure was predicted
   exactly.
4. **sjl-rest2's mtime of 23:51:45Z** comes from the reviewer's c3bref.x, not from an act of the stage.
5. **The running-stages.txt path.** In sections 8 and 9, running-stages.txt is
   `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/running-stages.txt`, not a file under b1/notes.
6. **plan.md and the unlisted log and report.** `b1/notes/plan.md` is now listed by a dated copy,
   RB-16b-fix-notes-plan-990ec5a1.md (batch 2026-12-15T23:57:56Z). This report and the stage log are left to the next
   stage's first batch.

**Fixer records:**
- the S-7 copy RB-16b-fix-running-stages-23c64fba.txt, listed in the same batch;
- running-stages.txt rewritten with the fixer row (6a871e92), and set back to `none` at the fixer close;
- a closing backup-v13.sh fast-forward carrying this report and the stage log as they stand.

**Session items** (drafted, none decided; full text in log L62-L66):
- **fix SI-1:** accept L12586, L12589, L12592 and L12595 as late departures with SP-1's three. No retake.
- **fix SI-2:** the ruling gate-procedure nit 1 asks for. Recommended: the machine rule prevails during a live run.
  A departure seen mid-run is recorded by lib dep right after the exit line and before cleanup.
- **fix SI-3:** a time inside a log line comes from the writing call or a named file. A PREDICTION states every
  prior-folder figure it names as a fixed value, read first.
- **fix SI-4:** the next stage's first batch lists this report and the stage log as they stand at the fixer close,
  plus a dated plan.md copy and its own S-7 copy.

SP-3 and SP-4 stand. NEXT_Q: none pending; the next new number is Q-155-102.

### 11a. Fixer close (after the push)

- **Backup:** `3c508bfe91d6f345401fd78405b428dafa235131`, a fast-forward from d8503767. Its parents are d8503767 and o3c
  d34e5279, and it holds 14 files, all under sjl155-backup/. It carries section 11 as above (4c257f91) and the stage
  log's lines 1-69.
- **Two own slips of the fixer,** each recorded by lib dep at the time. Both were stray trailing process substitutions
  in read-only calls, after the push and after the close batch (AL L12607, L12638). Neither wrote anything, and fix SI-1
  covers them.
- **Close cont batch:** at 2026-12-16T00:02:14Z, for the six RB-16b-fix-backup records and the S-7 copy 6a871e92. The
  cont list is now 7ea768f7 (1769 entries).
- **running-stages.txt:** reads `none 2026-12-16T00:02:34Z` (76eda853).
- **Left for the next stage's first batch (fix SI-4):** this report and the stage log as they now stand, and a dated
  copy of `b1/notes/plan.md` (96ca1f19).
