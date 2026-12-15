# v13 fix 11 (answer 136a, ruling (lxxvii)): the three review lenses, kept as data

The closer's record of the three lenses' findings, evidence, fixes and notes as the close's brief carried them (the
brief was computed by the workflow script; its text is data). IDs are the closer's: M- mechanism, R- records,
S- selftest. Paths are relative to `sjl-rest2/s155/` unless they start with `/`. Outcomes are in the report's
section 12 ("Review and close") and in `b1/notes/v13-fix11-actions.log`.

## Mechanism lens

### M-1 (should-fix) commit-candidate-v13.sh: the "listed before step d's first launch" limit has a gap

- **Summary.** commit-candidate finds d's first launch only by an exact string match on `out=<CD>/d`, and when nothing
  matches it silently uses the current time. So a record filed and listed after d was launched can still be accepted.
- **Evidence.** L120 `dfirst=$(... awk -v o="out=$CD/d" '$2=="start" { for (i=3;i<=NF;i++) if ($i == o) ...')` and
  L121 `stepc_owner "$CD" "$CID" "${dfirst:-$(utc)}"`. launch-v13.sh writes `out=` exactly as typed (L60-63).
  launch's confine() (lib L104-115, realpath -m -s) accepts a non-canonical spelling of d's out such as
  `.../c3c-g/d/`, `.../c3c-g//d` or `.../c3c-g/./d`. With any of those, dfirst is empty and the limit becomes "now".
  Any record listed and cont-recorded after d's launch (for example at an e-step launch) then passes listed_by. A
  non-canonical CD fails closed at hc (the cont lookup is literal), but a non-canonical d out does not. README R-33
  states this weakness. Neither the fixer's result nor the session items raise it. Self-test 9k covers only an
  exact-spelling start line, and 9g's positive case runs with no d start line (limit = now).
- **Fix.** Find d's first launch by its label (`$CD/d/env.txt` label=..., the same label the exit-line check uses,
  with `awk '$2=="start" && $3==lab'`), or canonicalize both sides with `realpath -m -s`. Refuse ("REFUSED step c: no
  start line for step d") instead of falling back to now whenever `$CD/d` exists. Keep "now" only for the stand-alone
  lib stepc-owner dry call. Add self-test cases: a positive case where a d start line follows the listing, and a d
  start line whose `out=` has a trailing slash with a late record (refused).

### M-2 (nit) run-step-v13.sh: (lxxvii)'s "only under the same record"

- **Summary.** Ruling (lxxvii) says "run-step lets d and e launch in that folder after c's stop only under the same
  record". The fix adds no run-step gate, so d and the e steps launch after any step-c stop, with or without a record;
  acceptance is enforced only at commit-candidate.
- **Evidence.** run-step diff is comments only (header L17-19, L617-618). run-step, launch, prestart and wrap read no
  STEPC.txt or c/check-step.rc of their own folder (run-step L613-629 only write). The fixer cites brief item (1)(a)
  (report L76, L192). Safe (a d or e taken without the record is never committed), but not the ruling's literal words.
- **Fix.** The session confirms that (lxxvii)'s run-step clause is met by commit-candidate's "listed by d's first
  launch" rule; otherwise a fail-early gate in run-step for step d (c/STEPC.txt 'stop' and the id in STEPC_OWNER_IDS:
  require stepc_owner OK).

### M-3 (nit) commit-candidate-v13.sh: the relaxed exit-line check does not need check-step.rc 10

- **Summary.** rc 10 is accepted for step c when c/STEPC.txt reads 'stop' whatever check-step.rc says; exit rc 10,
  STEPC 'stop' and check-step.rc 0 would pass as plain 'c' without stepc_owner.
- **Evidence.** L107; L112 and L117 both need rc 10; L124 refuses only rc != 0. run-step cannot produce it (STEPC is
  written only after crc != 0, L587) and c/hashes.txt protects it: defence in depth only.
- **Fix.** Add `[ "$(cat "$d/check-step.rc" ...)" = 10 ]` to the L107 relaxation, or refuse in the rc-0 path when
  c/STEPC.txt reads 'stop'.

### M-4 (nit) selftest-v13.sh: cases missing for several branches

- **Evidence.** 9g-9s (STEPS_ALL 'a b c', selftest L327) have no case for: a record for another commit id or commit40
  in a 3c folder; c-35c/STEPC.txt naming another commit id; a stop whose only stop key is not the timing key; a d or e
  step under the prior list; a positive case with a real d start line before the cont-record.
- **Fix.** Add 9t-9x; use `SELFTEST_STEPS_ALL_ENV='a b c d'` for the d cases, as sections 16 and 22 do.

### M-5 (nit) commit-candidate-v13.sh: the carry's scope

- **Summary.** The list carry is scoped to the id 3c plus c/STEPC.txt 'stop', not to the folder b1/c3c-g that
  (lxxvii) names; it takes effect for a and b before step c's owner check has run.
- **Evidence.** L81-84 set carry before the loop; L95-99 print "kept as taken" for a and b before c is checked. A later
  refusal at c still exits before anything moves, and c67f0b3d can no longer be launched (launch's pin check requires
  the current list).
- **Fix.** Optional: pin the carry to the folder, or accept it as is and record that in the session's ruling.

### Mechanism lens notes (condensed)

- Verified by independent diff against v13/work/pre-fix-11: the six changed files and sums as reported (run-step
  comments only, spec italic notes only); config b80deee2, check-step 5b17a0b7, check-ref e9d7b481, admit fec84c53,
  launch, prestart, wrap, run-v13 and the other scripts unchanged; list 3c875fdd and MANIFEST 6c7894a9; the dated text
  280cdf1f holds records L1131 and L1132 byte-verbatim.
- Branch reading: the accepted and refused paths as the fix describes; 3a/3b's 90a route unchanged; listed_by fails a
  record listed after d's launch provided d's start line is found (M-1); the carry only for c67f0b3d, a-c, id 3c,
  STEPC 'stop'; c-35c's rows handed on the same way on both routes.
- Real folder b1/c3c-g (read only): as the fixer's dry reading; today refused at "record missing"; with the record
  filed and listed before d's launch, OK.
- **The reviewer's own slip, disclosed:** at 2026-12-15T20:46:42Z one read command redirected output into a new file
  `v13/tmp/x` (1546 bytes, a sed copy of common-rules lines 1131-1132), with `2>&1` into that file; removed by rm at
  20:46:50Z; v13/tmp empty again (its directory mtime 20:46). Nothing else written. No log line made (the role writes
  nothing); the session should record it.

## Records lens

### R-1 (should-fix) the fixer read config-v13.sh by hand in four shell calls, unrecorded

- **Evidence.** Fixer transcript agent-af8bfafc09557cf80.jsonl: 20:14:21Z `wc -l scripts/*.sh ...` printed
  '240 scripts/config-v13.sh'; 20:14:34Z `grep -n -i 'spill' v13/scripts/*.sh ...` (no config line matched);
  20:14:57Z `grep -n 'STEPC\|stepc\|c-35c\|35c' *.sh *.py | grep -v '^selftest' | grep -v '^config-v13.sh'`;
  20:34:39Z `grep -n 'B1_LIST_SHA256=\|another v13 list' *.sh *.py | ... | grep -v '^config-v13.sh'`. grep or wc read
  config's contents; only the printed output was filtered. (xlviii)(4) (records L1039): 'NO by-hand read of
  config-v13.sh into a shell in any form'. Log line 1, line 25, line 37 and the report header and section 0 say it
  was never read by hand. No DEPARTURE covers them (actions-v13.log L11928-L12034 has only the three harness ones).
- **Fix.** A late DEPARTURE for the four calls in v13-fix11-actions.log, with a CORRECTION of log lines 1, 25, 37 and
  the report's "never read by hand": only a line count (240) reached the output, no config line was printed, no
  result depends on them; the session rules on them as departures, no retake, as (xlviii) and (lxxvi) did; later
  briefs say globbed reads must leave config-v13.sh out of the file list, not out of the output.

### R-2 (should-fix) the mechanism reviewer broke the hard rules in its read-only part

- **Evidence.** 20:46:38Z: `sed -n 1131,1132p common-rules-1118-reconstructed.md > .../s155/v13/tmp/x 2>&1; ...`;
  the file is gone (`ls -la s155/v13/tmp` shows only . and ..; directory mtime 2026-12-15 20:46:50.5Z). 20:45:45Z:
  `grep B1_LIST a/env.txt b/env.txt c/env.txt c-35c/env.txt 2>&1;` (a '2>&1' not ending in a pipe).
- **Fix.** The session records both as late DEPARTUREs in the mechanism review's record (the transient file v13/tmp/x
  and its removal); nothing read or found depends on either call; no retake.

### R-3 (should-fix) the pinned dated text does not mention the list carry

- **Evidence.** stepc-owner-136a-2026-12-15.md (280cdf1f) section 5 lists commit-candidate's departures as if complete
  ("It also accepts step c's run exit rc 10 in that case only."). Written at 20:24:05Z (log line 11); the carry was
  found at 20:35:43Z (log line 25) and coded at 20:36:18Z (commit-candidate L79-L85, L95-L99; lib
  STEPC_OWNER_PRIOR_LIST). spec (fix-11 header, 5.4, N-38) and README (fix 11 paragraph, R-33) describe it; the dated
  text does not; it is pinned in lib and cannot be edited.
- **Fix.** The session's ruling on session item 1 records that the carry sits outside the dated text (described in
  spec 5.4 and N-38, README R-33 and lib's comments; the text's section 5 incomplete on that one point); or a new
  dated text at a new path, a new pin and a new v13 list.

### R-4 (nit) spec-v13.md: (lxxvii)'s "only under the same record" is carried by commit-candidate, not run-step

- **Evidence.** Records L1132; dated text section 5 and spec 2.5 item 3 ("d and the three e steps therefore launch after
  c's stop as they would after a pass"); README R-33; N-38. Correct under brief (1)(a). The cost: d launched before
  the record is listed spends d and the three e steps, which can never be committed.
- **Fix.** The session's acceptance notes that "only under the same record" is carried by commit-candidate's listed_by
  against d's first start line; RB-16b keeps the order file, cont-list with HASHCHECK, then launch d (d's own launch
  records the cont list, launch-v13.sh L89 cont_record, before its start line, L59, in the detached launcher).

### R-5 (nit) the report's open point on plan.md can be resolved

- **Evidence.** `head -123 plan.md | sha256sum` gives baabc68c; the full file (124 lines) gives 200962b9; plan.md's
  mtime 20:13:51.74; the fixer's transcript starts at 20:13:47.857Z, before the session appended line 124.
- **Fix.** A one-line READING in the Close's records; no change to the dated copy.

### R-6 (nit) the records reviewer's own two departures (read-only calls, nothing written)

- 20:44:54Z: an awk call took /dev/null as its input file; its print-to-file clause (to s155/v13/tmp/NOWRITE) never
  ran; `test -e` printed 'absent'.
- 20:49:16Z: a read-only cont-list check loop used a process substitution `< <(echo)`; it ran once on an empty line
  and wrote nothing; redone through a pipe (23 listed c3c-g files match the cont list; 131 unlisted step files are
  covered by their hashes.txt).
- **Fix.** The session records both as late DEPARTUREs of this review; no finding depends on either.

### Records lens notes (condensed)

- Confirmed: the dated text verbatim; the expected record 0dc57a39 matches b1/c3c-g's figures; code against docs; the
  lists (3c875fdd 26 OK, MANIFEST 6c7894a9 44 OK; exactly the six files changed); protected folders untouched (0 files
  newer than 20:20:00 under b1/c3c-g, b1/c3c, b1/c3b-r; hashes check; worktree clean, o3c dangling); the cont list
  append-only (6851d360, 8fc91ad0 prefixes), both batches with their pairs and HASHCHECKs as cited; self-test counts
  752 -> 784, OLD harness FAILs exactly 9g-9n; the fixer's recorded slips recorded; scans clean outside pre-existing
  fixtures; L90's moved `2>/dev/null` recorded at log line 18.

## Selftest lens

### S-1 (should-fix) four reachable stepc_owner branches have no case

- **Summary.** (5) c/timing.txt without the failed taking and its times, (6) c-35c/hashes.txt not checking, (8)
  c-35c/STEPC.txt not run-step's stop-outside-90a line for this id, (9) the dated text not at its pin. 9h-9n trigger
  7 of the 13 branches. Branches 2 and 3 cannot be reached through commit-candidate.
- **Evidence.** Branch 6 matters most: on the owner route it is the only integrity check on c-35c (90a's branch runs
  its own sha256sum -c; the owner branch relies wholly on stepc_owner).
- **Fix.** Cases after 9s, each a fresh mk9o 3c folder with a listed record, refused with its own branch text: (5)
  c/timing.txt line 1 rewritten to Passed, hashf; (6) append to c-35c/timing.txt after hashf; (8) c-35c/STEPC.txt
  naming commit 3x, hashf; (9) a direct `. $L; STEPC_OWNER_TEXT_SHA256=000...; stepc_owner <folder> 3c`. Optionally
  branches 2 and 3 by direct stepc-owner calls.

### S-2 (should-fix) the carry's step restriction has no test

- **Summary.** Section 9 runs with STEPS_ALL='a b c', so no 9q-9s folder has a d or e step; deleting the `case "$s" in
  a|b|c)` guard (commit-candidate L96) would leave all 32 new checks passing. The id half of the carry's gate is also
  untested on its own (9s covers only the 'stop' half).
- **Fix.** 9t under `SELFTEST_STEPS_ALL_ENV="a b c d"` (as 16j-16n), unset afterwards: an mk9o 3c folder with a-c under
  PRIOR9 plus a d folder; d under PRIOR9 refused ('REFUSED .*/d was taken under another v13 list'); d under the current
  list refused only at HEAD, with no carry line for d. Optionally a 3d case on the owner route with a-c under PRIOR9,
  refused at step a.

### S-3 (nit) commit-candidate L107: = M-3, with no self-test case

- **Fix.** Accept ex=10 only when c/check-step.rc is also 10; one control: exit rc 10, STEPC 'stop', check-step.rc 0
  and SUMMARY rc=0, refused at the exit line.

### S-4 (nit) 9p is a weak guard for item (a)

- **Evidence.** 9p greps only run-step, skips any line with a write form (a read on the same line goes unseen), cannot
  see a read through a variable, and checks none of launch, prestart, wrap (none names STEPC.txt today).
- **Fix.** The same grep over launch-v13.sh, prestart-v13.sh, wrap-v13.sh and run-v13.sh expecting 0; match the write
  form exactly. Optionally a control copy with a planted read.

### Selftest lens notes (condensed)

- Hashes as the fixer's result. Old against new reasoned through the code and matching the OLD harness (56/12): each
  rc-1 check pairs with a branch-text check that fails on the old code; 9o and 9p regression controls; 9r and 9s
  controls against a carry too wide. 9k depends on the dfirst lookup. The mk9o fixtures match run-step's real output
  for b1/c3c-g. Earlier sections still wired (only additions; new launch-events lines carry no commit= field; the new
  cont-record entries do not disturb 16t/16u; HEAD stays at CAND). No refs or objects left in the real repository; the
  three harness run folders use their own throwaway repo/ and wt/. The reviewer stated config-v13.sh was hashed, never
  read (see the close's DEPARTURE for this lens: two glob reads).
