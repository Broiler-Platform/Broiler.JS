
## 12. Review and close

The closer's section. The fixer's text above (sections 0-11) is not edited: where this section corrects it, this section
and the log's CORRECTION lines stand. "Log line T" means the line of `b1/notes/v13-fix11-actions.log` stamped T.

### 12.1 Result

- **Final `B1_LIST_SHA256` = `512ac15c11c51de3851fc58411e5f4a4af03ed4ca09e617908823f8f335c8111`** (26 entries, 0 not
  OK). MANIFEST `43a6fef011623c0a0d2b10e22bf8bc2dbae167c695e7bbe2b0a37999c066a39c` (44 paths, 0 not OK).
  - Against the fixer's `3c875fdd` (kept as `v13/work/list-3c875fdd.txt`): README.md 9cb069a5 -> 2d7c5f7d,
    commit-candidate-v13.sh 79dbdc83 -> c1c79aa3, selftest-v13.sh ac4e5ecd -> 7a456f38; MANIFEST also spec-v13.md
    47f9c5f0 -> 4abc22d5.
  - Unchanged: `lib-v13.sh` 8c2c336f, `run-step-v13.sh` b0fd9318, `config-v13.sh` b80deee2, `check-step-v13.py`
    5b17a0b7, `admit-v13.tsv` fec84c53, the dated text `v13/docs/stepc-owner-136a-2026-12-15.md` 280cdf1f.
- **Self-test (README step 6) under 512ac15c: rc 0, 876 passed, 0 failed** (log line 2026-12-15T21:08:06Z). Transcript `v13/selftest/selftest-v13-512ac15c-close.out` 14faceb8 (910 lines). The 35 new
  t lines all PASS by name; the fixer's 9g-9s 32 PASS. The real object store unchanged by it (count-objects and
  for-each-ref equal before and after).
- **Dry reading redone** under 512ac15c: byte-equal to the fixer's (refusal "stepc-owner.txt missing" 4a81c40a;
  expected record 0dc57a39). The record to file for `b1/c3c-g` is unchanged:
  `v13/work/fix11-dry/stepc-owner-expect-c3c-g-final.txt` (0dc57a39) = `v13/work/fix11-close/stepc-owner-expect-c3c-g-close.txt`.
- Nothing gated, built, launched, committed or fetched (ls-remote only); `b1/c3c-g`, `b1/c3c`, `b1/c3b-r`, `$REF` and
  the worktree were not written; `sjl-15-5` = R3 f711a2b0, o3c d34e5279 dangling. The cont batch, the backup and the
  running-stages rewrite follow this section; their figures are in the log's later lines.

### 12.2 Every finding and its outcome

IDs as in `b1/notes/v13-fix11-reviews.md` (the lenses kept as data).

| ID | Lens, severity | Finding | Outcome |
|---|---|---|---|
| M-1 | mechanism, should-fix | commit-candidate found d's first launch only by an exact `out=<CD>/d` match, else "now": a record listed after a d launched with `.../d/` or `..././d` would pass | **FIXED** (commit-candidate). d's first launch is the earliest `start` line whose `out=` names `<commit folder>/d` in any spelling (`realpath -m -s` on both sides) or whose label is d's own (`d/env.txt`); a folder holding a step d with no such line is refused at step c ("... exists but launch-events.log holds no start line for it"); "now" only when the folder holds no step d (the step loop then refuses at d wherever STEPS_ALL names d; the stand-alone `lib stepc-owner` dry call keeps its own default). Cases 9x1 (positive, the limit is d's start line), 9x3 (`.../d/` under another label, late: refused), 9x4 (found by label alone, late: refused), 9x5 (d with no start line: refused). README R-33's weaker case is gone (close note). |
| M-2 | mechanism, nit | (lxxvii)'s "run-step lets d and e launch ... only under the same record" has no run-step gate | **ANSWERED, session item 12.3-3.** No run-step gate added: the fixer's brief (1)(a) said change nothing there, and v13 never held d after c. The rule is carried by commit-candidate: a d or e taken without the record listed before d's first launch is never committed (now also when d's `out=` is spelled otherwise). |
| M-3 | mechanism, nit (= S-3) | the exit-line relaxation for step c (exit rc 10 with STEPC 'stop') did not need check-step.rc 10 | **FIXED** (commit-candidate L107-L109): also `c/check-step.rc` 10. Case 9v: exit rc 10, 'stop', check-step.rc 0 is refused at the exit line. |
| M-4 | mechanism, nit | cases missing: a record for another commit, c-35c/STEPC.txt naming another commit, an only-other stop key, d or e under the prior list, a positive case with a d start line | **FIXED** (self-test): 9u (record naming commit 3x), 9t5 (c-35c/STEPC.txt naming 3x), 9u2 (only key another test), 9x2 (d under the prior list), 9x1 (positive with a d start line). A record naming another commit40 is the same byte check as 9u (not a separate case). |
| M-5 | mechanism, nit | the carry is scoped to id 3c and STEPC 'stop', not to the folder b1/c3c-g; it applies to a and b before c's check | **ANSWERED, session item 12.3-1.** Kept as is: the carry needs the exact pinned list c67f0b3d, which launch can no longer start (its pin check needs the current list), id 3c and c/STEPC.txt 'stop'; only b1/c3c-g holds 3c steps under it; any later refusal exits before anything moves. Pinning a folder path would tie a lib constant to one folder and to the self-test's fixtures. The session's ruling on item 1 records this. |
| R-1 | records, should-fix | the fixer read config-v13.sh by hand (globbed wc and grep) four times, unrecorded; the log and report said "never read by hand" | **RECORDED.** Late DEPARTURE for the four calls (20:14:18Z, 20:14:34Z, 20:14:57Z, 20:34:39Z; transcript #13, #17, #22, #123) with a CORRECTION of log lines 1, 25, 37 and the report's header and section 0 (log line 2026-12-15T21:00:07Z). Only config's line count and name reached any output. Session item 12.3-4. |
| R-2 | records, should-fix | the mechanism reviewer wrote and removed `v13/tmp/x` (with `2>&1` into it) and ran a `2>&1` not into a pipe | **RECORDED** as late DEPARTUREs for the reviewers (log line 2026-12-15T21:00:18Z), with the close's own finds: the mechanism reviewer's #5 (20:44:32Z) and the selftest reviewer's #1 (20:49:01Z) and #10 (20:50:09Z) also put config-v13.sh in a file list by glob (output filtered or no config line printed). Session item 12.3-4. |
| R-3 | records, should-fix | the pinned dated text (280cdf1f) does not mention the list carry | **RECORDED and put to the session** (READING, log line 2026-12-15T21:01:51Z; session item 12.3-1). The text is not edited (pinned). The carry is described in spec 5.4, N-38 and the fix-11 header, README's fix 11 paragraph and R-33, and lib's comment; the close's README and spec notes now say so in words. |
| R-4 | records, nit (= M-2) | "only under the same record" carried by commit-candidate, not run-step; d launched before the record is listed spends d and e | **ANSWERED** with M-2; session item 12.3-3 (RB-16b's order: file, cont-list with HASHCHECK, then launch d; d's launch records the cont list before its start line). |
| R-5 | records, nit | the plan.md "which bytes differ is unknown" can be resolved | **FIXED as a READING** (pre-check line): head -123 of plan.md 200962b9 hashes to baabc68c; the difference is line 124, the session's launch line. |
| R-6 | records, nit | the records reviewer's own two slips (awk on /dev/null with a never-run print-to-file; `< <(echo)`) | **RECORDED** in the reviewers' DEPARTURE line. |
| S-1 | selftest, should-fix | branches 5, 6, 8, 9 of stepc_owner (and 2, 3) had no case | **FIXED**: 9t1 (2: c/STEPC.txt not 'stop', direct call), 9t2 (3: check-step.rc not 10, direct), 9t3 (5: c/timing.txt Passed), 9t4 (6: c-35c tampered after its hashes), 9t5 (8: c-35c/STEPC.txt naming 3x), 9t6 (9: a direct call with another pin). Every reachable branch now has its own case. |
| S-2 | selftest, should-fix | the carry's a\|b\|c restriction and its id half were untested | **FIXED**: 9x2 under `SELFTEST_STEPS_ALL_ENV="a b c d"` (d under the prior list refused at d; unset after), 9x1 (d under the current list takes no carry line), 9w (3d with a-c under the prior list refused at step a). |
| S-3 | selftest, nit (= M-3) | no case for the exit-line relaxation | **FIXED** with M-3 (9v). |
| S-4 | selftest, nit | 9p a weak guard; launch, prestart, wrap unguarded | **FIXED**: 9p2 (every STEPC.txt mention outside run-step's comments is one of its write forms: 6 = 6, so a read added on a write line is caught), 9p3 (launch, prestart, wrap and run-v13 name no STEPC.txt). A read through a variable stays outside a grep's reach (stated). |

**The fixer's report, corrected here:** "config-v13.sh was never read by hand" (header, section 0) reads with R-1's
DEPARTURE (four globbed reads; no config line printed). Section 1's plan.md READING reads with R-5. Section 2.4's
statement of the carry's place reads with R-3 (outside the dated text). README R-33's "weaker" case (section 9 item 3) is
removed by M-1's fix.

**The close's own slips** (each a late DEPARTURE or CORRECTION in the log; read only; nothing written by any):
1. 20:55:31Z a `grep ... *.sh *.py` in v13/scripts with config filtered from the output only (R-1's form).
2. A typed "about 21:05Z" in the README/spec edit line, corrected to the transcript's 21:04:05Z.
3. 21:04:46Z a stray `cmp -s <(true) <(true) 2>/dev/null` at the end of the list-build call.
4. 21:07:43Z a stray `diff <(true) <(true) 2>&1 | head -0` at the end of a read call.

### 12.3 For the session (recommendation first)

1. **The list carry (fixer's item 1), with R-3 and M-5.** Recommended: rule that `STEPC_OWNER_PRIOR_LIST` (c67f0b3d,
   steps a-c only, id 3c only, c/STEPC.txt 'stop' only) carries out (lxxvii)'s "a, b, c and c-35c kept as taken" and
   136a's "and the commit"; that it rests on spec 5.4/N-38, README R-33 and lib's comment, not on the pinned dated text
   (whose section 5 predates it); and that it stays scoped by list, id and route, not by folder. Not taken: a new dated
   text at a new path with a new pin and list (it would add nothing the texts above do not say); pinning the folder.
2. **The lib-held id set and pin** (fixer's item 2): as the fixer recommends.
3. **(lxxvii)'s run-step clause, M-2/R-4.** Recommended: record that "run-step lets d and e launch ... only under the
   same record" is carried by commit-candidate's "listed by d's first launch" rule (now found by `out=` in any spelling
   or by label, and refused when d exists without a start line), not by a run-step gate. RB-16b keeps the order: write
   `b1/c3c-g/stepc-owner.txt` cmp-equal to 0dc57a39, list it in a cont batch with HASHCHECK before and after, then
   launch d (label c3c-d) with `B1_LIST_SHA256=512ac15c...`. Not taken: a run-step gate (the fixer's brief (1)(a)).
4. **Departures, no retake.** The fixer's four globbed config reads (R-1) and its recorded slips; the reviewers' slips
   (R-2, R-6 and the close's finds: the mechanism reviewer's #5, the selftest reviewer's #1 and #10); the close's four
   slips. Recommended: late departures, no retake, as (xlviii), (lxxiv)(4) and (lxxvi); later briefs say a globbed read
   must leave config-v13.sh out of the file list (not only out of the output), and that no command carries a trailing
   filler (`cmp`/`diff` of empty streams).
5. **RB-16b's list is 512ac15c**, not 3c875fdd: d and the three e steps must name it; a, b and c stay under c67f0b3d
   through the carry.

### 12.4 Owner question drafts

None needed: every finding was fixed or answered within fix 11's scope, and the session items above are session
decisions. The fixer's contingent **Q-155-102** (section 10) stands unchanged, to be asked only if the session declines
item 1. NEXT_Q: none pending; the next new number is Q-155-102.

### 12.5 The close's cont batch (one batch, HASHCHECK before and after)

Planned entries (paths relative to `s155/`): `v13/selftest/selftest-v13-512ac15c-close.out`; `v13-fix11-report.md` (as
finally written, with this section); `b1/notes/v13-fix11-reviews.md`; `b1/notes/v13-fix11-close-running-stages-b974e0a6.txt`
(S-7); a snapshot of this log (`b1/notes/v13-fix11-actions-snapshot-close.log`, 0444); `v13/work/list-3c875fdd.txt`;
`v13/work/fix11-close/`: `list-close-build.txt` (512ac15c), `MANIFEST-close-build.sha256` (43a6fef0), the six v13
files by sum (`lib-v13.sh.8c2c336f`, `run-step-v13.sh.b0fd9318`, `commit-candidate-v13.sh.c1c79aa3`,
`selftest-v13.sh.7a456f38`, `README.md.2d7c5f7d`, `spec-v13.md.4abc22d5`), the four close diffs, the fixer's report
text `v13-fix11-report.fixer.md` (5cc75491), `report-section-12.md`, the dry reading (`stepc-owner-c3c-g-close.txt`,
`stepc-owner-expect-c3c-g-close.txt`, `paper-reading-c3c-g-close.md`), `st-run/` (console.out, console.err, rc.txt,
real-store-before.txt, real-store-after.txt, selftest-v13.out.8e162b49) and `pre/` (the fixer's commit-candidate,
selftest, README, spec, MANIFEST and list). The dated text 280cdf1f is listed already (the fixer's batch 2). Not listed:
this log as a whole (written until the close ends), `b1/notes/plan.md` (backup-v13.sh appends to it), the self-test run
folder `v13/selftest/run-20261215T210601Z-23998` and the fixer's three harness run folders (scratch).

### 12.6 Files of the close, with sha256

| File | sha256 |
|---|---|
| v13/scripts/commit-candidate-v13.sh (= fix11-close/commit-candidate-v13.sh.c1c79aa3) | c1c79aa3… (the list) |
| v13/scripts/selftest-v13.sh (= fix11-close/selftest-v13.sh.7a456f38; 2852 lines, 819 t calls) | 7a456f38… (the list) |
| v13/scripts/README.md (= fix11-close/README.md.2d7c5f7d) | 2d7c5f7d… (the list) |
| v13/spec-v13.md (= fix11-close/spec-v13.md.4abc22d5) | 4abc22d5… (MANIFEST) |
| v13/scripts-sha256-v13.txt = fix11-close/list-close-build.txt | 512ac15c11c51de3851fc58411e5f4a4af03ed4ca09e617908823f8f335c8111 |
| v13/MANIFEST.sha256 = fix11-close/MANIFEST-close-build.sha256 | 43a6fef011623c0a0d2b10e22bf8bc2dbae167c695e7bbe2b0a37999c066a39c |
| v13/selftest/selftest-v13-512ac15c-close.out = st-run/console.out | 14faceb841efd01c21904e4192b0c59cd731a868d77e68b59599885fa8bc4e4f |
| fix11-close/stepc-owner-c3c-g-close.txt | 4a81c40acdfd5a0f4298fd2f20e9bb34bedf58dd911c7f749963e1ecdc939884 |
| fix11-close/stepc-owner-expect-c3c-g-close.txt | 0dc57a39ee1c041c9fdfbb70533206e4ac0c400f0c799b2776d75acc76c03e86 |
| fix11-close/commit-candidate-close.diff, selftest-close.diff, readme-close.diff, spec-close.diff | in the log's edit lines |
| b1/notes/v13-fix11-reviews.md, the S-7 copy, the paper reading, this section | in the log's lines |
