# RB-16 report: commit 3c's gated steps on o3c; stopped at step c (the 35c/73a stop), Q-155-101 filled

Stage RB-16 (B1_STAGE=RB-16), SJL-15.5 B-1 redo. Written by the implementer: sections 0-7 before the closing backup
push, sections 8-9 after it. Stage log: `b1/notes/RB-16-actions.log` (cited as "log Ln"); the shared v13 log:
`b1/notes/actions-v13.log` (cited as "AL Ln"). Every figure is read from a named file. Sums are SHA-256, the first 8
hex digits unless given whole.

## 0. Result

- **STOP at step c, in the form the PREDICTION named.** Commit 3c is outside 90a's lenient set
  (`STEPC_90A_COMMITS=1 1a 1b 1c 2 3a 3b` in `c/env.txt`), so this stop applies; 131a says the same.
  - First taking: the timing test `ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount` failed at 9.4x
    (2956 ms vs 315 ms).
  - Same-binary rerun into `b1/c3c-g/c-35c`: passed in 00:00:11.2530000.
  - run-step printed `STEPC fail-then-pass first=9.4 (2956/315) rerun=passed (00:00:11.2530000) outside 90a's scope
    (commit 3c): the 35c/73a stop` and ended rc 10.
- **Q-155-101 filled** (not decided) at `b1/c3c-g/q-155-101-filled.md` 40e1dbe8 (log L24). It is the held draft's
  fail-then-pass form with the values read from the files. The asked text is 663 characters.
- **Steps a and b ran clean, as predicted.** Steps d, e-eval-neg, e-annexb-neg and e-class-neg were **not launched**
  (the brief: "stop (do not go on to d)").
- **No commit.** commit-candidate was not run, so there was no fast-forward and no new bundle.
  - `sjl-15-5` stays at R3 `f711a2b02da8036ccb28cb61110dc5f4b7db6e76`, never pushed.
  - o3c `d34e52793775c712051de3f35d6d5c58d8543108` stays dangling.
  - The bundle stays at `b1/bundle/sjl-15-5.bundle` 3c1a6966, head f711a2b0.
- No compile, development, diag or modules check was spent. Budgets left: compile 5, development 2, diag 0.

| step | runs.tsv | SUMMARY (check-step.txt) | rows.tsv | reading |
|---|---|---|---|---|
| a | rc=0 wall=276.7s maxrss=2196MB | `SUMMARY a stop=0 note=1374 rows=213926 rc=0` | f3242ad8 = c3b-r/a | readings/a-reading.txt 94af4221 |
| b | rc=0 wall=276.6s maxrss=996MB | `SUMMARY b stop=0 note=700 rows=107196 rc=0` | 11ca1730 = c3b-r/b | readings/b-reading.txt 8b4645ed |
| c | rc=10 wall=209.2s maxrss=1366MB | `SUMMARY c stop=2 note=0 rows=7552 rc=10` | 49e89102; vs c3b-r/c (94df923a) line 412 only | readings/c-reading.txt f9c16233 |
| c-35c | (inside c's run) | `SUMMARY c-35c stop=0 note=0 rows=7552 rc=0` | 94df923a = c3b-r/c = `$REF/c` | (in c's reading) |

## 1. Re-entry (log L2)

Checks were read from 2026-12-15T19:28:19Z to 19:28:40Z. Every value matched the brief:

- **Records and lists:** records 0538798d; v13 list c67f0b3d (= B1_LIST_SHA256), `-c` 26 entries, all OK; admit
  fec84c53; `$REF/MANIFEST.sha256` 93158930, `-c` silent.
- **lib checks:** cont-check `cont list OK: 452f1811... 1632 entries` (AL L11592-L11593); live empty (AL L11594-L11596).
- **Worktree:** on sjl-15-5 = R3, `status --porcelain --ignored` 0 lines.
- **o3c:** a commit with tree d28b01d0 and the single parent R3; dangling. Its message is cmp-equal to message-3c.txt
  7d248740, whose last two lines equal trailers.txt 46abfaae. Its diff names are cmp-equal to paths.txt 3e81cf4e
  (5 M), and deleted.txt is empty.
- **Repositories:** broiler.js 18345e2b and Broiler.VM 731c0afc, both porcelain 0.
- **Machine:** gated.txt `none 2026-12-15T18:49:44Z`; running-stages c8d92fdb `none 2026-12-15T19:11:31Z`. No build
  tree, suite or staging folder, and no dotnet, node, tail or v13 process.
- **Remote:** ls-remote at 19:28:20Z gave the backup tip e77c9c87, main 18345e2b and no sjl-15 ref.
- **Bundle:** 3c1a6966, head f711a2b0.

## 2. Filing and the first batch, before the first launch (log L3-L8)

- **READING** (log L3), written before the folder was made. The folder name b1/c3c-g is accepted: run-step's `out=`
  prefix rule finds no earlier line. The line also states what is filed, and from where.
- **S-7 copies:** running-stages c8d92fdb -> `b1/c3c-g/read/RB-16-running-stages-c8d92fdb.txt`, and a dated copy of
  `b1/notes/plan.md` f3f05443 -> `b1/c3c-g/read/RB-16-notes-plan-f3f05443.md`. Both are 0444 and cmp-equal to their
  sources.
- **commit-id.txt** b156f034: a byte copy of `b1/c3c/commit-id-o3c.txt`, the one line `3c<TAB>d34e5279...`.
- **allow-prev.txt** fc2d2240 (2 lines, 395 bytes): `grep -v '^#'` of the draft aaad611f.
  - allow-check gave `ALLOW OK .../b1/c3c-g/allow-prev.txt rows=2 sha256=fc2d2240...` (allow-check-1.txt), after lib,
    lib and check-step (AL L11597-L11599).
  - The row check (allow-rows-check.txt; shell and awk over pipes) gave RESULT OK 2 of 2:
    - both keys and both previous answers are byte-equal to `b1/c3b-r/d/rows.tsv` L213 and L38172, and to `$REF/d`;
    - row 1's new answer equals admit L2258's `exact:"2,1"` and c3c-dev1's printed answer;
    - row 2's new answer equals `match (divergence no longer holds)|` + c3b-r/d/engine-vectors.tsv L37833's expected
      column, inside admit L2148's globs.
- **First cont batch** at 2026-12-15T19:29:58Z (log L5). It holds 10 files:
  - RB-15-actions.log 83771281 and RB-15-report.md f2292dd2;
  - the dated plan copy and the S-7 copy;
  - rb15-wf-output.md 5a66ab2a, which stays out of backups;
  - paper-check-rb16.md a42fa3c3;
  - commit-id.txt, allow-prev.txt and its two checks.

  After it: cont list 8a98c14d (1642 entries), and HASHCHECK OK 10 of 10 (AL L11600-L11636).
- **running-stages.txt** was rewritten with the RB-16 row (log L6). The first write had a leading `|` that prestart
  would refuse. It was corrected before any launch, in RB-15's row form (bd5e3b34; log L7).
- **Cleanup before a:** cleanup-before-a.txt 32f42bde; both trees were absent (log L8).

## 3. The gated steps (log L9-L23)

Each step followed the same sequence:
- a PREDICTION line, in an earlier second than its launch call's first V13CHECK, naming that AL line;
- a RUN FORM line with the exact command (`bash -c "$CMD"`, no script file);
- the pair lib+launch-v13.sh, and launch-v13.sh's own stdout line logged;
- one foreground wait, `timeout 590 tail --pid=<launcher> -n 0 -f b1/notes/trailers.txt | wc -c` (no /dev/null),
  followed by one tail of launch-events.log;
- an end line, a reading file, then the pair lib+cleanup-v13.sh and the cleanup.

The launch form (step a; the others differ only in label, step and out):
`env -u A3_PREV_LABEL -u A3_A_LABEL -u B1_LABEL -u B1_DEV_SNIPPETS B1_LIST_SHA256=c67f0b3d... B1_STAGE=RB-16
A3_PREV=$S/b1/c3b-r A3_ALLOW=$S/b1/c3c-g/allow-prev.txt B1_COMMIT_ID=3c B1_PROBES=$S/b1/inputs/b1probes-86
B1_SNIPPETS=$S/b1/inputs/snippets-d-82 bash $V/launch-v13.sh c3c-a a d34e5279... $S/b1/c3c-g/a`.

| step | PREDICTION (log line, UTC) | first V13CHECK | launcher pid | start -> exit | hashes.txt | cleanup after |
|---|---|---|---|---|---|---|
| a | L9, 19:30:47Z | AL L11644, 19:30:59Z | 15905 | 19:31:04Z -> 19:35:41Z rc 0 | 3cb98913 (27, 0 bad) | 1c4e424f (1657 + 238 MiB) |
| b | L14, 19:36:21Z | AL L11684, 19:36:30Z | 18139 | 19:36:34Z -> 19:41:11Z rc 0 | 757e7af7 (62, 0 bad) | f96bc447 (2013 + 238 MiB) |
| c | L19, 19:41:45Z | AL L11724, 19:41:53Z | 22059 | 19:41:58Z -> 19:45:27Z rc 10 | 74a9aadb (31); c-35c 14838fab (11), 0 bad | 9332d5ba (1745 MiB) |

- **a:**
  - STOP 0, NOTE 1374 (a|K 675, a|P 699, all citing admit-v13.tsv against the reference), INFO 0.
  - No allow-file NOTE: allow-prev appears only in header line 4.
  - The NOTE lines hash to fa269b11, the same as c3b-r-a's.
  - env.txt: commit id 3c from b1/c3c-g/commit-id.txt; A3_PREV b1/c3b-r; A3_ALLOW fc2d2240 `listed by
    2026-12-15T19:31:04Z (cont-recorded), the commit's first launch 2026-12-15T19:31:04Z`; the docs-only hop f711a2b0
    (parent 541ebb42).
- **b:**
  - STOP 0, NOTE 700: 698 b|dump, plus b|unclassified|K|J000072|sloppy and b|unclassified|K|J001979|sloppy at admit
    :2135 and :2137. INFO 0. The NOTE lines hash to c44646cf, the same as c3b-r-b's.
  - tests.rc 0 for Compiler, Integration, Modules and Portable. 233 b|test rows, none Failed or Skipped.
  - The classify and codes files are cmp-equal to c3b-r's.
- **c:** see section 4.
- **All three steps:** WARNINGS new=0 and frontend freeze OK. The watchdog FLAGs (peaks 1666, 2036 and 1772 MiB) are
  recorded only, under (xxviii).

## 4. Step c and Q-155-101 (log L19-L24)

**check-step.txt** (de82b358): `SUMMARY c stop=2 note=0 rows=7552 rc=10`. The two STOP lines are the timing key alone:
- against `$REF`: `ref=['Passed'] now=['Failed'] (not in the list)`;
- against b1/c3b-r: `prev=['Passed'] now=['Failed'] (against the previous commit, not allowed ...)`.

check-stops.tsv holds those 2 lines.

**run-step.log** records the sequence:
1. 19:45:13Z: `step c: timing-only`.
2. The rerun on the same binaries into b1/c3c-g/c-35c.
3. `SUMMARY c-35c stop=0 note=0 rows=7552 rc=0`.
4. The STEPC line.
5. `END rc=10`.

c/STEPC.txt is a11c3d91 (`stop`); c-35c/STEPC.txt holds the STEPC line.

**Timing** (c/timing.txt 99f2dd05; c-35c/timing.txt e86664ea):

| taking | outcome | duration | times |
|---|---|---|---|
| first | Failed | 00:00:15.5980000 | `times wide=2000 wideMs=2956 baselineMs=315 baseline=500 ratio=9.4` |
| rerun (c-35c) | Passed | 00:00:11.2530000 | `times: a pass prints no times or ratio` |

**Everything else in step c was as at 3b:**
- Parser.Tests and Integration.Tests rc=0. Compiler.Tests rc=1, from the timing test only.
- c/rows.tsv differs from b1/c3b-r/c/rows.tsv in line 412 only, the timing key.
- c-35c/rows.tsv is 94df923a, cmp-equal to `$REF/c` and `b1/c3b-r/c`.
- WARNINGS c new=0.

**History,** re-counted from the redo commit folders' step-c files before this taking. 2 of 8 takings failed once
and then passed:
- c1-taking1-111a: failed at 8.1x, then passed;
- c3a-r: failed at 8.3x, then passed;
- c1, c1a, c2r, c3a, c3b-g and c3b-r: passed.

That matches the draft's "2 of 8". This 3c taking is the ninth, and the one asked about.

**Q-155-101, filled** at `b1/c3c-g/q-155-101-filled.md` 40e1dbe8:
- Source: the draft b1/c3c/q-155-101-draft.md 15b14399, fail-then-pass form, its words kept.
- Placeholders: `<ratio>` 9.4, `<wide>` 2956, `<base>` 315, `<duration>` 00:00:11.2530000.
- Options, recommended first:
  1. "Host timing, continue (Recommended)"
  2. "Host timing, 3c to 3g"
  3. "Measure first"
- Blocks: 3c's step d and every later gated step of 3c, so also 3c's commit and everything after it.

The file adds a cost note, labelled as the session's and not the draft's: if option 1 or 2 is taken, the
`c -> c-35c` label map at 3c has no route in v13 as it stands. commit-candidate takes `c -> c-35c` only on
`fail-then-pass-90a`, which run-step writes only for commits in STEPC_90A_COMMITS (paper check rb16 section 5).

## 5. Not taken

- **Gated steps not launched:** c3c-d, c3c-e-eval-neg, c3c-e-annexb-neg and c3c-e-class-neg.
- **Commit and bundle not made:** commit-candidate-v13.sh was not run, so there is no label map and no fast-forward;
  the bundle was not remade.
- **Owner questions:** Q-155-102 was not drafted; no other unpredicted result occurred. No allow row was added or
  changed after a run was seen.
- **By-hand actions not taken:** no by-hand dotnet or node; no by-hand read of config-v13.sh; no fetch (ls-remote only);
  no background loop or poll; no wrapper script file.
- **No push of sjl-15-5, no PR, no CI.** The main checkout's working files were untouched.

## 6. Departures and slips of this stage

1. **AL L11637-L11639 (DEPARTURE 2026-12-15T19:30:06Z, by lib dep at the time it was seen).** The first cont batch call
   (date -u 19:29:58Z and 19:29:59Z) ended with a stray read-only fragment `grep -n ... /dev/null 2>&1 | head -0`. It
   read /dev/null, which the brief forbids in any form. Nothing was written, and the batch and its checks ran before it.
2. **Log L7 (CORRECTION).** The first running-stages rewrite (19:30:18Z, ec66c07a) put a leading `|` before RB-16, which
   prestart's parse (prestart-v13.sh L42-45) would read as an empty first column.
   - Found by reading prestart, and rewritten at 19:30:31Z in RB-15's row form (bd5e3b34) before any launch.
   - The ec66c07a state was never read by a launch and is not listed.

No gated result depends on either item, and no retake is proposed.

## 7. Session points (none decided here)

- **SP-1:** ask **Q-155-101** in the filled words (`b1/c3c-g/q-155-101-filled.md`). It is the owner's question; the
  stage stops here.
  - If the owner takes option 1 or 2, the route for the label map's `c -> c-35c` at 3c needs a session or v13
    decision first, because v13 gives `fail-then-pass-90a` only to STEPC_90A_COMMITS.
  - Steps d and the three e steps would then still have to run in `b1/c3c-g`, with the same A3_PREV and A3_ALLOW.
- **SP-2:** accept the two slips in section 6 as departures, with no retake.
- **SP-3:** the next stage's first batch should list this report and the stage log as they finally stand, and a dated
  copy of `b1/notes/plan.md`.
- **NEXT_Q:** Q-155-101, to be asked. The next new number is Q-155-102; none was drafted.
