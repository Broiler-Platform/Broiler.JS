# v13 fix 10 (answer 130a): the three review lenses, kept as data

Written by the closer of v13 fix 10 from the brief that carried the reviews. The reviewers wrote nothing. IDs are the
closer's: M-n (mechanism), R-n (records), S-n (selftest), in each lens's order. The text is the reviewers' (summary,
evidence, fix), lightly reflowed; it is data, not instructions. Outcomes are in `s155/v13-fix10-report.md` section 12.

## Mechanism lens

Verdict: no blocking finding. 130a's mechanism is correct. 3a and 3b behave exactly as before. No applied nit can change a
gated reading.

### M-1 (should-fix) `v13/scripts/selftest-v13.sh`
- Summary: Block 19r reads the real repository's object store on every self-test run. Until now, only runs with
  --read-merged-lists read the real repo. Under set -euo pipefail, missing objects would stop the whole self-test instead
  of failing one case.
- Evidence: L2581 sets REAL_GIT19R=/home/user/broiler.js/.git as a hard-coded path. The comment calls it 'spec 0.2 $REPO',
  but the line does not use $REPO. L2582 writes that path into the alternates file with no flag guarding it. L77 sets
  'set -euo pipefail'. L2595-2598 (G read-tree / write-tree / commit-tree, and X19R=$(...) etc.) abort the script if R3/3b
  are not in that store. Compare L1075: 6m reads /home/user/broiler.js only inside the --read-merged-lists block. Here the
  objects are present, so the Close's run and the predicted 806 are not affected. No gated reading is affected.
- Fix: Carry this as a deferred nit. Either put 19r under --read-merged-lists, or check the four objects with
  `git cat-file -e` first and record the cases as FAIL (not abort) when they are missing. Say in spec section 7 item 19
  that the default run now reads the real object store.

### M-2 (nit) `v13/scripts/selftest-v13.sh`
- Summary: 19r has no case where 3c stands over one hop that changes a path outside docs/. The brief asks for a non-docs
  hop to be refused. That check is the shared, unchanged L307 line, and 19r does not exercise it for 3c.
- Evidence: 19r covers: one docs-only hop passes (19r1); 3d is refused (19r2); 3b unchanged (19r3); two hops refused
  (19r4/19r5); a step-input hop refused (19r6); a merge refused (19r7). No 19r case builds a tree with a change outside
  docs/ and runs 3c over it. The mechanism is still correct: lib L307 `git diff --quiet p1 c -- . :(exclude)docs` runs
  for every id before the merge branch.
- Fix: Next v13 change: add a 19r8 case. Build a commit-tree over 3b whose tree changes one file outside docs/, and assert
  rc 1 and the reason 'changes paths outside docs/'.

### M-3 (nit) `v13/scripts/run-step-v13.sh`
- Summary: The header comment in run-step L9-L13 still says hops are for the merge and R1 only (97a). It does not mention
  3c/130a. run-step is rightly unchanged under (lxxi)(6), so only the comment is out of date.
- Evidence: L9 says '(docs_hops: the merge and R1, 97a)'. L13 says '(DOCS_HOP_IDS, STEP_INPUT_PATHS; 87a, 97a)'.
  run-step-v13.sh is byte-identical to work/pre-fix-10 (sum 128f03b2, in both lists).
- Fix: Do not change it in this fix (that would be wider scope). Carry it as a wording nit to the next change that
  touches run-step.

### Mechanism notes (the reviewer's own checks, summarised)
- cmp -s of each v13 file against `v13/work/pre-fix-10`: only README.md, admit-v13.tsv, lib-v13.sh, mk-admit-v13.py and
  selftest-v13.sh changed among the scripts; spec-v13.md, MANIFEST.sha256 and scripts-sha256-v13.txt changed too; every
  other script byte-identical; config-v13.sh b80deee2 in the old and the new list; the new list d2705d11, 26 entries,
  -c passes, MANIFEST b246c5f0 -c passes.
- docs_hops (lib L286-334) traced branch by branch for 3a/3b (unchanged), 3c (one hop; a merge refused before any
  merge-record handling, so rc 2 cannot occur for 3c; a second hop fails at n=2 > 1), other ids (refused rc 1; 19q still
  matches), an empty hop list (rc 0 for any id, as before); DOCS_HOP_ONE_IDS is assigned unconditionally after config is
  sourced, so the environment cannot widen it.
- The real commits read with read-only git: R3 f711a2b0 has one parent 541ebb42 and changes only
  docs/evidence/sjl-15-001/README.md and docs/public-api.md; R2 52425115 has one parent 5f29310f; worktree HEAD f711a2b0,
  porcelain empty.
- admit-v13.tsv: only line 1 (a '#' header) changed; 2336 lines; every reader skips '#' lines; the only visible effect is
  check-step's '# admit=<path> <sum>' head line, which nothing parses.
- Reviewer's disclosure (departure for the orchestrator to log): three grep commands used a `*.sh` glob in `v13/scripts`,
  so grep read `config-v13.sh`, at a time the reviewer gave only as 'about 14:3x UTC' (no date -u variable). The commands:
  `grep -n 'admit-v13\|ADMIT' ...` (listed files only, not config); `grep -n 'mk-admit' *.sh *.py`, which printed one
  config line (L36, the assignment of the admission table's path); `grep -n "admit=" *.py *.sh` and
  `grep -n 'check-step.txt' *.py *.sh`, which printed no config line. An earlier `grep -rn ... .` also scanned config,
  its output filtered with `grep -v '^./config'`. Nothing was written, and no finding relies on that config line.

## Records lens

### R-1 (should-fix) `v13/scripts/lib-v13.sh`
- Summary: Ruling (lxx) says the change is 'DOCS_HOP_IDS gains 3c allowing at most one docs-only hop touching no step
  input'. The fixer did not do that. Instead it added a lib-held DOCS_HOP_ONE_IDS="3c" (L287-289) and left DOCS_HOP_IDS
  ('3a 3b', in config-v13.sh) unchanged, so the brief's STOP/Q-155-95 never fired. The report does raise this as section
  9 item 1. But the dated notes in README (fix 10 paragraph, R-26 note, 1.2 items 7-9 row) and spec (header, 1.2 item 8,
  5.8, N-23) state the lib form as settled and cite '(lxx)', as if it carried out the ruling. They do not say it still
  needs a session ruling.
- Evidence: common-rules L1112 (lxx): 'v13 fix 10: DOCS_HOP_IDS gains 3c allowing at most one docs-only hop touching no
  step input'. lib-v13.sh L287-289 comment and DOCS_HOP_ONE_IDS="3c". README L285 fix 10 paragraph: 'Set: lib-v13.sh
  DOCS_HOP_ONE_IDS="3c" ... (not in config-v13.sh, which is unchanged)'. Fixer log line 8 says option (a) 'would follow
  (lxx)'s words ... to the letter'. Report section 9 item 1 asks the session to rule. The brief: 'if 130a's change would
  need config-v13.sh edited, STOP and draft Q-155-95'.
- Fix: The Close should not run until the session rules on report section 9 item 1. If the lib form is accepted, record
  a ruling that DOCS_HOP_ONE_IDS in lib-v13.sh carries out (lxx)'s 'DOCS_HOP_IDS gains 3c', and cite that ruling in the
  Close's records. If it is not accepted, this is the brief's STOP: draft Q-155-95, which needs a named exception for the
  config-v13.sh edit.

### R-2 (should-fix) `b1/notes/v13-fix10-actions.log`
- Summary: Three harness shell calls used '2>&1', and neither the log nor the report discloses it. The fixer restated the
  self-test's rc_of helper inline as `"$@" > "$LAST" 2>&1` in the 19r old-lib harness, the 19r new-lib harness and the
  nit harness. Report section 8 and the handback say only two stray forms broke the shell rules (log lines 33 and 39).
  Fix 9 disclosed this same form (fix 9 report section 8 item 8). (lxx) and (lxxi)(4) treat 2>&1 uses as departures.
- Evidence: fixer transcript agent-ab37decd997f0bfcb.jsonl tool uses #76 (2026-12-15T14:40:44Z), #144 (14:47:59Z, run
  14:48:00Z) and #152 (14:49:22Z). Each holds 'rc_of() { local r=0; "$@" > "$LAST" 2>&1 || r=$?; echo "$r"; }' with
  LAST=$ROOT/last.out under sjl-rest2. Log lines 15, 32 and 35 say only 'helpers ... restated inline as it defines them'.
- Fix: The closer appends a late DEPARTURE or disclosure line naming the three calls and their exact times (14:40:44Z,
  14:48:00Z, 14:49:22Z). Each wrote stderr into last.out under the harness ROOT in sjl-rest2 and nowhere else. Report
  section 8's slip count is corrected in the Close's records.

### R-3 (nit) `b1/notes/v13-fix10-actions.log`
- Summary: The fixer ran 'bash -n' over every scripts/*.sh before the list build, and that glob includes config-v13.sh.
  bash -n parses the file. It shows nothing and executes nothing, but it is not hashing, which is the only kind of access
  (lv) rules is not a by-hand read. Log line 31 and the report still say 'config-v13.sh never read by hand (hashing
  only)'. Fixes 8 and 9 did the same and no ruling covers it.
- Evidence: transcript #142 (14:47:40.8Z): 'for f in $V/scripts/*.sh; do bash -n $f || echo "BASHN-FAIL $f"; done'. Log
  line 31: 'bash -n of every scripts/*.sh ... clean'. common-rules L1073 (lv). 'bash -n' appears nowhere in the records.
- Fix: Put this to the session: either rule that a syntax-only bash -n of the listed scripts, which shows and sources
  nothing, falls within (lv)'s reading, or record it as a departure. Later briefs can exclude config-v13.sh from the
  bash -n loop.

### R-4 (nit) `v13/scripts/README.md`
- Summary: 130a lets 3c sit over 'at most that one docs-only commit' (R3). The code lets 3c sit over any single
  non-merge docs-only commit that touches no STEP_INPUT_PATHS; it does not pin R3's id. The texts write '(R3 f711a2b0
  over commit 3b 541ebb42)' as if it were pinned. Report section 9 item 1 says the owner's words 'are met exactly'. This
  matches how 3a and 3b work (R1, R2 and the merge are not pinned either), but the session item overstates it.
- Evidence: lib-v13.sh L301 has no commit-id check. README R-26 note and spec 1.2 item 8 note name R3 in a parenthesis.
- Fix: When the session rules on section 9 item 1, record that the allowance is by id and count, like 3a's and 3b's, and
  not pinned to R3. The parenthesis names the expected case. No code change is needed unless the session wants R3 pinned.

### R-5 (nit) `b1/notes/actions-v13.log`
- Summary: The regeneration chain was lib, lib, lib, mk-admit and then 'lib-v13.sh clean-env -' (L9720-L9723), with no
  lib check after the lib+mk-admit pair. This is not R2's chain form ('lib, lib, the pair lib+script, lib' then
  clean-env), which (lxxi)(4) asks later briefs to copy exactly. It is one check fewer. No DEPARTURE line was written.
  Every other by-hand call checks out.
- Evidence: actions-v13.log L9720-L9723, all at 2026-12-15T14:45:12Z: lib e8e4b48b, lib, lib, mk-admit-v13.py 9deef5bb.
  Transcript #116. common-rules L1114 (lxxi)(4).
- Fix: The closer records this as a late departure (read-only of the listed bytes; every V13CHECK OK) or the session
  rules the form acceptable for a non-mk-tree chain.

### R-6 (nit) `b1/notes/v13-fix10-actions.log`
- Summary: The reading line before the README and spec edits (log line 26) is stamped 14:46:00Z, the same second the
  first README edit completed. The rule asks for a reading line in an earlier second than what it covers. The two late
  DEPARTURE lines (33 and 39) say 'its exact second was not taken', but the transcript has those seconds.
- Evidence: transcript #119 result '2026-12-15T14:46:00Z' at 14:46:00.834Z; README Edit #120 result at 14:46:00.850Z.
  Line 41's CORRECTION re-bounds line 26's window but keeps the same-second overlap. Stray form of line 33: #147, issued
  14:48:19.272Z, result 14:48:21.711Z. Stray form of line 39: #161, issued 14:50:51.625Z, result 14:50:51.828Z.
- Fix: The closer appends a CORRECTION noting line 26 and the first README edit share the second 14:46:00Z (the edits are
  not retaken: wording only). Exact times for lines 33 and 39 can be added from the transcript (14:48:19Z-14:48:21Z;
  14:50:51Z).

### Records notes (summarised)
- List d2705d11 (26 OK) and MANIFEST b246c5f0 (44 OK), cmp-equal to the fix10-edit builds; exactly five sums differ from
  91cb181a; config-v13.sh b80deee2; the four fixer file lists pass -c; 19r equals sec19r.sh.in; 749 t lines (719 before);
  26b's sum 6a542083 equals pre-fix-8's lines 2 on; admit-v13.tsv changes in line 1 only; the dry reading b396205b rc 0;
  b1/r3/docs-hops-r3.txt still 977f6837; harness outputs 9/5, 14/0, 82/0; cont list c7ab3a9b (1349 lines, 1210 entries,
  append-only); rb12-wf-output-paper.md listed once (L1283), rb12-wf-output.md listed (L1336); the log, report and
  fix10-st not listed; dated copies 0444 and cmp-equal; running-stages 7790e7a0 in-stage.
- Nothing written that should not have been (no file under b1/r3, b1/c3b-r, b1/c3b-g, b1/c3a-r, s155/ref, the dated
  rb6a/rb9c texts, OWNER-QUESTIONS or any frozen file newer than 14:31). Scans: 0 secret values across 126 new files; no
  model identifiers; the only address-shaped lines are selftest-v13.sh's 5 pre-existing fixture lines.
- Deferred nits complete against fix 8 report 12.3 item 3 and fix 9 report 12.3 item 3; each has an outcome; the
  history paragraphs' facts checked.
- Fixer transcript (172 tool uses): no read of config-v13.sh by cat, grep, sed, head or source; the bash -n loop parsed
  it (R-3); no fetch, push, commit, branch move, sed -i, pkill, /dev/shm write or .tmp/.new file; process substitution
  and /dev/null only in the disclosed stray at #147; 2>&1 in the disclosed stray at #161 and the three rc_of
  restatements (R-2).
- Reviewer's own disclosure: two read-only commands used '2>&1': a grep over the fix 9 files, and an 'ls ... 2>&1 |
  head' while looking for the $REF folder. Both only printed to the reviewer's console and wrote nothing.

## Selftest lens

### S-1 (should-fix) `b1/notes/v13-fix10-actions.log`
- Summary: Nothing records the real store's refs and objects before and after the 19r harness runs. Log line 10 says
  nothing was written to the real store or its refs, but it names no read that shows this.
- Evidence: Log line 10 records the probe store only. Lines 15, 32 and 42 have no for-each-ref or count-objects of
  /home/user/broiler.js/.git. The reviewer's own read-only reads (GIT_OPTIONAL_LOCKS=0, 2026-12-15T14:57:32Z) find no
  leak: find .git/objects -newermt '2026-12-15 14:31:00' -type f gives 0; refs/ and logs/ nothing newer; for-each-ref 7
  refs; count-objects -v count 2440, in-pack 47361, packs 3, garbage 0; the 19r blobs b540ab7e ('x19r') and a9e5c882
  ('echo changed') absent from the real store (cat-file -e). The three throwaway stores have 0 refs, and their
  alternates name only /home/user/broiler.js/.git/objects.
- Fix: Add a READING line or a CORRECTION to log line 10 that names the reads above. At the Close, record `git -C
  /home/user/broiler.js count-objects -v` and `for-each-ref | sha256sum` immediately before and after the full self-test,
  before backup-v13.sh runs, because backup-v13.sh itself writes objects into $REPO. Also record `cat-file -e` absence
  for b540ab7ee54bf5a4b323cd90264e39411d783f2c and a9e5c882f43669510db9d2740a7a591b9c2c0269.

### S-2 (nit) `v13/scripts/selftest-v13.sh`
- Summary: The 19r harness did not run in the self-test's own environment, so the Close's full run is the only evidence
  for 19r there.
- Evidence: Log lines 15 and 32 restate t, rc_of, has, LAST and G, and set GIT_CONFIG_NOSYSTEM. They do not export
  V13_SELFTEST=1, V13_SELFTEST_ROOT or SELFTEST_MERGE_MAIN_ENV, so config-v13.sh was read in real mode. Low risk: the
  self-test overrides set no DOCS_HOP*, STEP_INPUT_PATHS or MERGE_PREFIX; 19r7 is refused by the new one=1 branch before
  MERGE_MAIN is read.
- Fix: At the Close, check all 14 19r PASS lines by name in the transcript, not only the 806 total.

### S-3 (nit) `v13/scripts/selftest-v13.sh`
- Summary: The new 6m cmp line for fix 8 M-3 runs only under --read-merged-lists, so the Close's default run will not
  exercise it.
- Evidence: L1074-L1078: the new t sits inside `if [ "$READ_LISTS" = 1 ]`. The only evidence that it passes is
  harness-nits.out 0cf23b86 (6m 3 PASS, log line 35).
- Fix: The Close should either run once with --read-merged-lists or record that M-3's coverage rests on the fix 10
  harness and README step 1's by-hand reproduction of fec84c53.

### S-4 (nit) `v13/scripts/selftest-v13.sh`
- Summary: Header line 5 still says the self-test 'never touches the real $REPO', but 19r now reads the real object store
  in every default run. The path is also hard-coded.
- Evidence: L5 is unchanged. L2581 sets REAL_GIT19R=/home/user/broiler.js/.git and runs without any flag. The new header
  lines L63-L68 do say the read is read only. The default self-test now fails unless that store holds R3, 3b, R2 and 3a;
  the readability check L2586 catches this and the result is not vacuous.
- Fix: In the next v13 change, reword L5 to 'never writes to the real $REPO' and name 19r's read-only alternates read.

### S-5 (nit) `v13/scripts/selftest-v13.sh`
- Summary: 19r2 checks only the unchanged prefix of the refusal, and 3c's one hop is not exercised through run-step, the
  real caller.
- Evidence: L2590's pattern matches both the old and the new text, so the new suffix '; and 3c over one docs-only
  commit, R3 before 3c; 130a)' is never asserted. 19r calls `bash $L docs_hops` directly. run-step's mapping of rc 1 to 2
  and its env.txt 'docs-only hop' line are unchanged and are covered for 3a by 19k, 19l and 19q.
- Fix: Optional, in the next v13 change: add a check that 19r2's line ends with '130a)'.

### Selftest notes (summarised)
- 19r (L2576-L2605) cmp-equal to sec19r.sh.in 750cdb4f; the old-lib 9/5 reasoned through and matched; each refusal
  control isolated; every reason check pins the exact message; no variable collisions.
- Section header lines identical to pre-fix-10; +32 t lines and 2 replaced, net +30: 719 -> 749; with fix 9's 777, the
  806 prediction (6m's new line not run); 19q's pattern still matches.
- Each nit's coverage present and non-vacuous (6m opt-in only; 26b's 6a542083 recomputed; 26c; 26i; 26h -B; 27a; 27f;
  27g; 27h; 27i with the module loaded as 'mka' and --out the M27 copy's confine path); mk-admit L9 and L81 say rc 1.
- Repository state: worktree f711a2b0, porcelain 0; the real store has nothing newer than 14:31.
  /home/user/broiler.js/.git/worktrees/js-sjl155/ has mtime 2026-12-15 14:55:24Z, after the fixer's last line (14:53:23Z)
  and before the reviewer's reads, with its index (14:07:05Z), HEAD and logs unchanged; most likely another reader's git
  command run without GIT_OPTIONAL_LOCKS=0; not the fixer's.
