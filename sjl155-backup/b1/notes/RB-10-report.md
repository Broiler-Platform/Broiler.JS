# SJL-15.5 B-1 redo, stage RB-10 (B1_STAGE=RB-10): commit 3b's gated steps a-d on o3b-r2, stopped at step d as predicted

Report of the RB-10 implementer, resumed under ruling (lxvi). The stage log is `b1/notes/RB-10-actions.log`; its log
lines are cited as "log line N". Sections 0-7 were written before the closing backup and section 8 after it. Every
sum is the first 8 hex digits of a sha256 unless given in full, and paths are relative to
`/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155`.

## 0. Result

The stage ran as predicted and stopped at step d, which closes it.

| Step | Label | check-step SUMMARY | rc | Prediction | Reading |
|---|---|---|---|---|---|
| a | c3b-a | `stop=0 note=1374 rows=213926` | 0 | same | rows.tsv f3242ad8 cmp-equal to b1/c3a-r/a |
| b | c3b-b | `stop=0 note=700 rows=107196` | 0 | same | rows.tsv 11ca1730 cmp-equal to b1/c3a-r/b; tests.rc 0 x4 |
| c | c3b-c | `stop=0 note=0 rows=7552` | 0 | form 1 (clean) | rows.tsv 94df923a = c3a-r/c-35c = $REF/c; timing test passed first time, 15.988 s |
| d | c3b-d | `stop=8 note=183 rows=111716` | 10 | same | the STOP rows are exactly 3b-02, 3b-08, 3b-14 and 3b-17, each against ref and prev |

- **The step-d stop** is the expected one. The four keys moved to exactly c3b-dev2's answers:
  - 3b-02 `true:fn`, 3b-08 `number` and 3b-14 `number`, toward the edition;
  - 3b-17 `Uncaught TypeError: undefined is not a function`, exit 1, 126a's known wrong answer, at the normalised sum
    a7787e43.
- **Nothing else moved.** 125a's 29 snippet rows stayed reference NOTEs at 3a's outputs, so 3a-24 and 3a-37 did not
  drift and Q-155-89 is not drafted. 3b-10 and c3b3-09 are unmoved, and no vec, probe or B-1 probe moved against 3a.
- **Not taken:** the e steps (e-eval-neg, e-annexb-neg, e-class-neg) and commit-candidate.
- **Q-155-86** is redrafted with the observed answers in a dated correction,
  `b1/c3b-g/q-155-86-correction-2026-12-15.md` 20891d0a (section 5). It is not asked and not decided.
- **Repository:** sjl-15-5 = R2 52425115, unchanged and never pushed. o3b-r2 541ebb42 is still dangling.
- **Checks:** no compile, development, diag or modules check was spent. Budget left for 3b: compile 4, development 1,
  diag 0, modules 0.

## 1. Re-entry (log line 2)

All re-entry checks were made between 07:37:53Z and 07:38:10Z.

- **Git:**
  - broiler.js main 18345e2b, porcelain 0, 2 worktrees.
  - Worktree `/home/user/js-sjl155` [sjl-15-5] = R2 524251153003ded79b3bb84b2d83f20ff719e410, `status --porcelain
    --ignored` 0 lines.
  - o3b-r2 541ebb420a0f28a27d2f58e04be6d204b8badc87: a commit with tree a67ab82c and one parent, R2. It is contained in
    no branch. Its message is cmp-equal to b1/c3b/message-3b.txt 7e558367, and its paths cmp-equal to b1/c3b/paths.txt.
  - Broiler.VM 731c0afc, porcelain 0. GIT_INDEX_FILE unset; stash list 0.
- **Lists:**
  - v13 list 4fc1838b = B1_LIST_SHA256: 26 OK.
  - v13 MANIFEST 193e2cba: 44 OK.
  - $REF MANIFEST 93158930: 14 OK.
  - Cont list 6968e62d: 999 entries, `cont-check` OK (actions-v13.log L8174-L8175).
- **Machine:**
  - live empty (L8176-L8178).
  - `launch-v13.sh --pin-check` rc 0 (L8179-L8180; b1/notes/RB-10-pin-check-20261215.txt 3e0b87ae, equal by sum to
    RB-6e's).
  - gated.txt 'none 2026-12-15T06:54:43Z'.
  - pgrep finds 0 of each named process.
  - Build tree, suite and staging absent; v13/tmp empty.
- **Remote:** `git ls-remote` at 07:38:10Z, no fetch: the backup branch is 205c4b3a (as expected), and there is no
  sjl-15-5 on the remote.

## 2. Records written and listed before the first launch (log lines 3-7)

- **S-7 and dated copies** (log line 3):
  - running-stages.txt as found ('none 2026-12-15T07:16:27Z', a5768c11) -> b1/c3b-g/read/RB-10-running-stages-a5768c11.txt,
    mode 0444.
  - b1/notes/plan.md 167ac8cc -> b1/notes/RB-10-notes-plan-167ac8cc.md.
  - sjl-rest2/plan.md bb77e71c -> b1/notes/RB-10-plan-bb77e71c.md.
  - The records file a1562367 -> b1/notes/RB-10-records-a1562367.md.
  - All made by cp -p, each cmp-equal to its source.
- **b1/c3b-g/commit-id.txt:** a byte copy of b1/c3b/commit-id-o3b-r2.txt, c780f42c. It is `3b<TAB>541ebb42…<LF>`,
  44 bytes.
- **b1/c3b-g/allow-prev.txt:** a byte copy of rb8/allow-prev-3b.tsv, bf149aa4: 25 '#' lines and 0 data rows.
  - `allow-check` (the subcommand, as RB-6c/RB-6e ran it; L8181-L8183) gives `ALLOW OK rows=0`, recorded in
    allow-check-1.txt 93e6efea.
  - The row check is allow-rows-check.txt ff6939b0: RESULT OK, 0 of 0.
- **Late DEPARTURE** by lib dep (L8184-L8186, ruling (lxvi) SI-3): the paper check's L229-L230 process substitution
  (log line 4).
- **First cont batch** at 2026-12-15T07:39:28Z, before c3b-a (log line 5):
  - 13 files: RB-9c-actions.log 58bb4374, RB-9c-report.md 3701f17e, rb9c-wf-output.md e1f96b17 (out of backups), the
    three dated copies, the S-7 copy, the pin-check, paper-check-rb10.md 1e0be5a5, commit-id.txt, allow-prev.txt and
    its two checks.
  - Cont list afterwards: caf22771, 1012 entries. HASHCHECK OK 13 of 13 (L8187-L8232).
- **running-stages.txt** was then rewritten in table row form at 07:39:39Z, with first column RB-10 (b1120318; log
  line 6).
- **Cleanup before a:** cleanup-before-a.txt 32f42bde, both trees absent (log line 7).

## 3. The four gated steps (log lines 8-30)

Every launch used the same form: `cd s155 && env -u A3_PREV_LABEL -u A3_A_LABEL -u B1_LABEL -u B1_DEV_SNIPPETS
B1_LIST_SHA256=4fc1838b… B1_STAGE=RB-10 A3_PREV=b1/c3a-r A3_ALLOW=b1/c3b-g/allow-prev.txt B1_COMMIT_ID=3b
B1_PROBES=b1/inputs/b1probes-86 B1_SNIPPETS=b1/inputs/snippets-d-82 bash launch-v13.sh c3b-<step> <step> 541ebb42…
b1/c3b-g/<step>`, run as `bash -c "$CMD"` after the (xl) pair. Each PREDICTION line came in an earlier second than the
first V13CHECK of its launch call and named that line:

| Step | PREDICTION (log line, UTC) | First V13CHECK | Launcher pid | Start -> exit | runs.tsv | hashes.txt | Reading | Cleanup after |
|---|---|---|---|---|---|---|---|---|
| a | 8, 07:40:03Z | L8237, 07:40:14Z | 15590 | 07:40:20Z -> 07:44:59Z rc 0 | wall 278.8 s, maxrss 1672 MB | 4ca71839 (27) | a-reading.txt 15458ef7 | 5fc66d30 (1657 MiB + 238 MiB) |
| b | 17, 07:46:15Z | L8283, 07:46:21Z | 18014 | 07:46:27Z -> 07:51:16Z rc 0 | 288.8 s, 791 MB | 228032d2 (62) | b-reading.txt ed632172 | a52179c5 (2013 + 238) |
| c | 22, 07:51:57Z | L8323, 07:52:04Z | 22013 | 07:52:09Z -> 07:55:33Z rc 0 | 203.7 s, 1474 MB | 8034dbf4 (30) | c-reading.txt 410969c1 | 262038ba (1745) |
| d | 27, 07:56:13Z | L8364, 07:56:20Z | 24763 | 07:56:25Z, gate passed 07:57:26Z -> 08:41:58Z rc 10 | 2672.6 s, 791 MB | 42cb31f2 (117) | d-reading.txt 46e49a17 | 116d1b41 (1712) |

Each wait was in the foreground: `timeout 590 tail --pid=<pid> -f /dev/null`, with one tail of launch-events.log per
call. Steps a, b and c needed one call each. Step d needed five: rc 124 four times (08:06:19Z, 08:16:13Z, 08:26:06Z,
08:35:58Z), then rc 0 at 08:42:01Z.

Every step had WARNINGS new=0 and the frontend freeze OK. The watchdog FLAG peaks (1667, 2035, 1771, 1730) are
recorded only, under (xxviii).

- **a:** 1374 NOTEs against the reference (675 a|K, 699 a|P), whose lines equal c3a-r-a's (fa269b11). 0 allow
  NOTEs. 0 InvalidOperationException rows, so the new compile-time throws did not fire on the corpus.
  parse-corpus-c equals c3a-r-a's apart from the assembly lines.
- **b:** NOTE 700 (698 b|dump, 2 b|unclassified), equal to c3a-r-b's (c44646cf). The four classify unclassified.tsv
  files, codes-aid, classify-ref and classify-prev are cmp-equal to 3a's. The 233 b|test rows hold no Failed or
  Skipped.
- **c:** check-step read its previous folder as b1/c3a-r/c-35c, through the label map c9f5ff20. The timing test
  ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount passed at its first taking in 15.988 s. There was no c-35c
  run, and 90a was not invoked. For comparison, c3a-r's first taking failed at 18.911 s (ratio 8.3) and its rerun took
  13.341 s.
- **d:** see section 4.

## 4. Step d by key and answer (`b1/c3b-g/readings/d-reading.txt` 46e49a17)

- **Totals:** check-step.rc 10; `SUMMARY d stop=8 note=183 rows=111716 rc=10` (check-step.txt c668d906); STOP 8,
  NOTE 183, INFO 96; run-step END rc 10 (a list STOP; tests.rc 'vectors rc=0').
- **The STOP rows** (check-stops.tsv d06f9886, key x side) are 3b-02, 3b-08, 3b-14 and 3b-17, each against ref and
  against prev. Nothing else stopped.
- **rows.tsv** a768671a differs from b1/c3a-r/d/rows.tsv d64562be in exactly these four lines. The other 78 snippet
  outputs are byte-equal to c3a-r-d's.

| Key | 3a = $REF | 3b observed | Row now | Equal to c3b-dev2 |
|---|---|---|---|---|
| d\|snippet\|3b-02-eval-call-under-with-this | `false:undefined`, exit 0 (10d7ff0d) | `true:fn`, exit 0 | afa2b6db…27d7 | yes |
| d\|snippet\|3b-08-eval-declares-undefined | `undefined`, exit 0 (26bc4aa6) | `number`, exit 0 | 01e90b26…71da | yes |
| d\|snippet\|3b-14-arrow-eval-arguments-captured-with | `object`, exit 0 (80ab6190) | `number`, exit 0 | 0d996fd7…afc0 | yes |
| d\|snippet\|3b-17-bridge-only-alias-global-eval | `function:2`, exit 0 (f976bca2) | `Uncaught TypeError: undefined is not a function` + stack (JSUndefined.cs:74, snippet line 7), exit 1 | a7787e43…aa0b | yes, after `dev-c3b-dev2` -> `c3b-d` (sed into cmp -s -) |

The NOTE 183 lines are 118 d|probe, 36 d|vec and 29 d|snippet, all against $REF.
- Every NOTE line of c3b-d is also in c3a-r-d's check-step.txt.
- c3a-r-d has 31 more NOTE lines: its allow-file rows against commit 2, which do not apply here.

Unmoved controls:
- 3a-24 (6c83c99a) and 3a-37 (713cad81) are at 125a's sums: no drift.
- 3b-10 `6:function:true:function:function` and c3b3-09 `2:2:1` are unmoved.

probes-b1.txt has 85 MATCH, plus ff2-arrow-destructured DIFF read against $REF (105a, INFO). It is equal to c3a-r-d's
apart from the folder line (d37c2cfb). INFO is 96 here against 97 at c3a-r-d, for two reasons:
- c3a-r-d's blockargs line against commit 2 is not a move against 3a;
- the two 105a lines now name commit 3b.

**Reading:** this is exactly the predicted stop (paper check 1e0be5a5, section 5). The stop closes the stage. No
allow row was added.

## 5. Q-155-86, redrafted (not asked, not decided)

The full text is `b1/c3b-g/q-155-86-correction-2026-12-15.md` 20891d0a. It is a dated correction that supersedes the
rb8 amendment's section 9 draft, correction-1's Seen addition and predictions O-1. Those drafts were stale in three
places: "Admit the three by row now", "6 lines" and "Q-155-7 carries".

- **Seen:**
  - The four moves by name, with their 3a and observed answers and sums: three toward, and 3b-17 away, already
    accepted by 126a as a known wrong answer.
  - Steps a-c are unmoved, 125a's 29 are unmoved, and the e steps are not yet observed at any 3b.
  - The precedents 79a, 89a/104a, 101a and 125a.
- **Question:** how should these four moves be admitted?
- **Options:**
  1. **"Admit the four by row at the observed outputs, retake (Recommended)"**: a dated text, a v13 admit-list change
     in 125a's form (new B1_LIST_SHA256, reviewed self-test, MANIFEST), a new commit folder with its own commit-id.txt
     and a 4-row allow file, all seven steps retaken on o3b-r2, then commit-candidate and a backup.
     - Costs: the list change; about 2.9 h of retake (c3a-r's walls); the e steps first observed at the retake; 3b-17's
       exact row fixes its stack text and line numbers for later commits; the second admission of a known wrong
       answer.
  2. **"Admit only the three toward moves"**.
     - Costs: every later step d stops on 3b-17 again; it departs from 126a; it needs a redesign of R-3b-13's route.
  3. **"Hold 3b"**.
     - Costs: it blocks 3b, 3c-3g, the records commit after 3b, and carry-forwards 7 and 35.
- **Blocks:** commit 3b (its e steps, commit-candidate and fast-forward) and the records commit after it.

## 6. Departures and slips of this stage

1. **The paper check's process substitution** (paper-check-rb10.md L229-L230): recorded late by lib dep at
   07:39:03Z (actions-v13.log L8186), as (lxvi) SI-3 directs. No retake.
2. **A stray process substitution and `2>/dev/null` in the first c3b-a reading call** (07:45:10Z): `grep ^NOTE … |
   cmp -s - <(:) 2>/dev/null`. It was read only, wrote nothing, and its result was discarded. It was recorded by lib dep
   at 07:45:19Z (L8277) when it was seen. The unlisted reading draft was rewritten whole by pipes at 07:45:30Z before it
   was listed.
3. **Two inexact stamps in log lines:**
   - log line 10 gave the PREDICTION stamp as 07:40:00Z; the exact stamp is 07:40:03Z;
   - log line 12 gave '07:45:2xZ'; the exact stamp is 07:45:19Z.
   Each was corrected by an appended CORRECTION line (log lines 11 and 13) and recorded by lib dep (L8278-L8280). That
   DEPARTURE's own text holds a garbled phrase ('…07:40:2xZ-free CORRECTION at log line 11'), corrected in log line 14.
   The order rule held in every case: each PREDICTION line was stamped in an earlier second than its launch call's first
   V13CHECK.
4. **The d reading's probes-b1 tally:** the first greps (' MATCH' / ' DIFF') did not fit the file's TAB form, giving
   1/0. A CORRECTION line in the reading (08:43:00Z) gives 85 MATCH, 1 DIFF, read field by field. The reading was listed
   after the correction.
5. **Lines sharing a second.** These follow the precedent form; no rule is broken:
   - log line 5 (the batch record) and the running-stages rewrite (both 07:39:39Z);
   - each RUN FORM line and its launch call's V13CHECKs (07:40:14Z, 07:46:21Z, 07:52:04Z, 07:56:20Z; the RUN FORM
     lines are stamped 07:40:14Z, 07:46:21Z, 07:52:04Z, 07:56:20Z);
   - the cleanup line and the PREDICTION line of b, c and d (07:46:15Z, 07:51:57Z, 07:56:13Z).

There was no by-hand dotnet or node, no by-hand read of config-v13.sh (it was only hashed, by the list's sha256sum -c and the V13CHECKs, (lv)), no
fetch (ls-remote only), no background process, loop or poll, no wrapper script file, no sed -i, and no PR or CI.
Nothing was written outside sjl-rest2 by hand. actions-v13.log for this stage up to the second batch (L8174-L8450)
holds 222 V13CHECK, 52 HASHCHECK and 3 DEPARTURE lines, with 0 FAIL or REFUSED.

## 7. For the session

- **Q-155-86** is ready to ask as redrafted (section 5). The next new owner number stays Q-155-94. Q-155-78, -81 and
  -84 stay drafted and unasked.
- **If option 1 is taken,** these follow in order:
  - the dated admission text (four rows at the sums in section 4);
  - a v13 paper stage in 125a's form;
  - a retake in a new commit folder, for example `b1/c3b-r`, with commit-id.txt as a byte copy of c780f42c and a 4-row
    allow file whose previous answers are b1/c3a-r/d's rows.
  The e steps will be 3b's first observation of them.
- **Not listed in the cont list:** this log and this report as they finally stand. The next stage lists them, as
  precedent.

## 8. The backup and final state (appended after the push at 2026-12-15T08:48:47Z; sections 0-7 unchanged, = the backed-up 09cb4b8b)

**Backup** (log lines 34-35):
- Staging (log line 34):
  - The S-7 in-stage copy is b1/c3b-g/read/RB-10-running-stages-b1120318.txt, mode 0444.
  - trailers.txt passed HASHCHECK (46abfaae) before the message was built (L8451-L8453).
  - Message: backup-message.txt 2afda572.
  - File list: files.txt 9e1e6f54, 176 files.
  - The step-file comparison with 3a's backup list ((liv) SI-3) is stepfile-compare.txt 8e8812cc. It is missing only
    c/STEPC.txt, which c3b-c never wrote, and has 0 extra.
  - staged-sha256.txt 27acfb62: 176 entries, 0 bad.
- `backup-v13.sh --no-push` gave hygiene OK (hygiene-no-push-1.txt afdf42a9).
- ls-remote before the push read 205c4b3a, as expected.
- The push (backup-push.txt e44c5d77) made backup commit **6bab3700e71cd52e4a5ef994ce571600c872c05e**:
  - tree d9ee7e50;
  - parents 205c4b3a and R2 52425115;
  - pushed 205c4b3a..6bab3700 as a fast-forward.
- Checks after the push:
  - ls-remote after reads 6bab3700;
  - 176 files, all under sjl155-backup/, every blob equal to the staged sums;
  - 0 wf-output paths;
  - the message is cmp-equal;
  - the staging folder has been removed.
- The backed-up log is log lines 1-34. The backed-up report is sections 0-7.

**Close records:**
- The cont batch at 2026-12-15T08:47:49Z listed 8 files: the six RB-10-backup records, the Q-155-86 correction
  20891d0a and the S-7 copy b1120318. Cont list afterwards: **95769760…a246**, 1033 entries, 1154 lines. HASHCHECK OK
  8 of 8 (L8460-L8490).
- running-stages.txt was set to 'none 2026-12-15T08:47:57Z' (d6989050).

**Final state** (log line 38, with the CORRECTION in log line 39):
- **Repository:**
  - main 18345e2b, porcelain 0.
  - sjl-15-5 = R2 52425115, clean and never pushed.
  - o3b-r2 541ebb42 is dangling and not committed.
- **Machine:**
  - gated.txt reads 'none 2026-12-15T08:41:58Z', and live is empty (L8491-L8493).
  - No process remains. The build tree, suite and staging folder are absent.
- **Remote:** backup branch 6bab3700; no sjl-15-5 on the remote.
- **actions-v13.log for the whole stage** (L8174-L8496): 258 V13CHECK, 61 HASHCHECK, 4 DEPARTURE, 0 FAIL or REFUSED.

**Departure 6** (added to section 6): log line 38 wrote the ls-remote time in an approximate form. Log line 39 corrects
it: the read was bracketed by its call's date -u stamps, 08:48:06Z and 08:48:10Z. It was recorded by lib dep at
2026-12-15T08:48:33Z (L8494-L8496).

**Not in the cont list:** this report and the stage log as they finally stand. The next stage lists them and carries
them in its backup.

## 9. Review fixer (appended 2026-12-15T08:57:41Z; sections 0-8 stand as written, corrected by the log's CORRECTION lines)

No gated run, build, launch or check run was made. No gated output, hash, commit or branch changed. The stage's result
stands: steps a-c clean with rows equal to 3a's, and the expected step-d stop (stop=8) on 3b-02, 3b-08, 3b-14 and 3b-17
against ref and prev, at c3b-dev2's answers.

### 9.1 Findings

| Lens | Finding | Checked | Record |
|---|---|---|---|
| moves-and-allow | none | the lens's notes agree with the files | none needed |
| gate-procedure should-fix 1 = records-and-hygiene should-fix 1 | DEPARTURE L8280 cites log line 12 as stamped 07:45:36Z; it is stamped 07:45:37Z | holds | CORRECTION 1 (log line 48); DEPARTURE recorded late at L8518-L8520 |
| gate-procedure nit 1 | the exact-stamp rule was broken again after log line 14 (line 38) | holds | CORRECTION 2 (log line 49): the implementer's stamp slips are five; SI-2 |
| gate-procedure nit 2 | check-step-v13.py's allow-check was run by hand with `python3 -I`, no -B, no DEPARTURE | holds | CORRECTION 3 (log line 50); DEPARTURE recorded late at L8521-L8523; SI-3 |
| gate-procedure nit 3 = records-and-hygiene nit 1 | the records sum differs from the brief's (6fa6cb1a vs a1562367), unstated | holds | CORRECTION 5 (log line 52): 6fa6cb1a is a1562367's first 1101 lines |
| records-and-hygiene should-fix 2 | s155/rb10-wf-output.md aeace04b is not in the cont list | holds | CORRECTION 4 (log line 51); SI-1 |
| records-and-hygiene nit 2 | the close records are neither backed up nor listed | holds (precedent) | CORRECTION 6 (log line 53); carried by this fixer's backup; SI-4 |

The corrected tally for section 6 item 3 and section 8's departure 6 is five stamp slips of the implementer:
- log line 10 ('07:40:00Z', exact 07:40:03Z);
- log line 12 ('07:45:2xZ', exact 07:45:19Z);
- L8280's garbled '07:40:2xZ-free' phrase;
- L8280's '07:45:36Z' citation (exact 07:45:37Z), the one the stage left uncorrected;
- log line 38 ('08:48:1xZ-free'), written after log line 14's commitment.

Section 6 also gains item 7, the by-hand allow-check (CORRECTION 3).

The records-and-hygiene lens also noted that c3b-d's gate first read WAIT at load1=2.65 (07:56:25Z) and passed at
07:57:26Z, and that the records do not name the load's cause. This is not a finding. The gate handled it, and nothing
was changed.

### 9.2 The fixer's own slips

1. The start line (log line 41) gave rb10-wf-output.md's mtime as '07:35Z'. That is an approximate form; stat reads
   2026-12-15T07:35:09Z. It was corrected by log line 42 and recorded by lib dep at the time (L8497-L8499).
2. A read-only call ran a stray `grep -c … <(:) 2>&1 | head -0`, which is a process substitution. It read an empty
   stream, wrote nothing, and its output was discarded. The count was taken by a pipe in the same call. It was recorded
   by lib dep at the time (L8505-L8507; log line 44).

No result depends on either.

### 9.3 Session items (drafted, not decided)

- **RB-10 fix SI-1 (the stopped run's output).**
  - Diagnosis: s155/rb10-wf-output.md aeace04b was never cont-listed. This fixer does not list it, because this
    workflow run's output is written after the fixer returns:
    - a write to the same path after a listing would fail every later cont-check;
    - a write there before the listing would lose aeace04b.
  - Item: the session writes this run's output at a new path (not s155/rb10-wf-output.md). The next stage's first
    batch reads s155/rb10-wf-output.md unchanged at aeace04bc8722de4d8c4f1545333c33b0d9bb26c2dc8f55c4ac21653c0498e3e
    and lists it. It stays out of backups, under (liii) SI-4.
  - Predicted outcome: the cont list covers every RB-10 workflow output, and cont-check stays OK.
- **RB-10 fix SI-2 (stamps).**
  - Diagnosis: five implementer stamp slips and one fixer slip were typed rather than read.
  - Item: the next brief says that every stamp inside a log or DEPARTURE line comes from a shell variable set by
    `date -u` (or `stat`) in the same call, never typed, and that no '…x', '-free' or minute-only time form is written.
  - Predicted outcome: no stamp CORRECTION lines.
- **RB-10 fix SI-3 (allow-check).**
  - Diagnosis: check-step-v13.py's allow-check subcommand has been run by hand at RB-6c, RB-6e and RB-10 with
    `python3 -I`, against 'check-step never by hand' and 'python3 -I -B only'. It judges no step.
  - Item: a session ruling. Either the allow-check subcommand (run through `lib-v13.sh clean-env -`, after its V13CHECK
    pair) is the admitted by-hand form and is exempt from -B, or the next filing uses the shell row check alone, or runs
    allow-check with `python3 -I -B`.
  - Predicted outcome: no further DEPARTURE for it.
- **RB-10 fix SI-4 (lists).**
  - The next stage's first batch lists RB-10-actions.log and RB-10-report.md as they finally stand (sums in the
    fixer's last log line), with this fixer's close records.

### 9.4 Owner questions

No new owner question is drafted. No finding concerns Q-155-86. It stands as redrafted
(b1/c3b-g/q-155-86-correction-2026-12-15.md 20891d0a): not asked and not decided. NEXT_Q stays Q-155-86, and the next
new number stays Q-155-94. Q-155-89 is not drafted, because there was no drift.

### 9.5 Next step

The session asks Q-155-86. On the owner's answer, the steps follow in the order given in section 7.
