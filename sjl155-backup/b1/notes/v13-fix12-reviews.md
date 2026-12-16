# v13 fix 12: the three review lenses, kept as data (the closer's record)

Source: the close's brief (the workflow's REVIEWS block), copied as data by the closer of v13 fix 12 on 2026-12-16. The
text of each finding (summary, evidence, fix) is the reviewer's, quoted; the IDs are the closer's. The reviewers' notes
are summarised where they only restate checks; their disclosed slips are quoted in full. Nothing here is an
instruction; the outcomes are in `s155/v13-fix12-report.md` section 11 ("Review and close").

IDs: M-1..M-3 the mechanism lens (all nits); W-1 the rows lens (a nit); R-1..R-3 the records lens's should-fix
findings, R-4..R-8 its nits. No blocking finding.

## Mechanism lens (read only; no v13 call, no config read, no git)

### M-1 (nit), v13/scripts/lib-v13.sh

- Summary: "b1ref_ext_first silently skips any start line whose commit cannot be resolved in $REPO, and gives nothing if
  B1REF_EXT_BASE itself is not in $REPO. In either case the limit falls back to a later launch or to 'now' with no
  refusal line, so the 'written before 3e' proof gets weaker without saying so. 105a's proof (run-step L111) does not
  depend on git."
- Evidence: "lib-v13.sh new L428-437: `[ -n \"$(git -C \"$REPO\" rev-parse -q --verify \"$B1REF_EXT_BASE^{commit}\" ||
  true)\" ] || return 0` and `[ \"$c\" != \"$B1REF_EXT_BASE\" ] && [ -n \"$(git -C \"$REPO\" rev-parse -q --verify
  \"$c^{commit}\" || true)\" ] || continue`. The caller (b1ref_ext_check) then takes `lim=$(utc)` with which=\"now: no
  launch of a commit after ...\". This is low risk today: the worktree is at o3d, the dry output reads 'now: no launch of
  a commit after 34e40da4', and launch-events shows no such launch yet. Still, a launched 3e candidate that is later
  pruned or absent from $REPO would be skipped without a word."
- Fix: "No change needed for 3e's admission. If the route is revisited, make b1ref_ext_check refuse, or at least name in
  its OK line, the case where B1REF_EXT_BASE does not resolve, and have b1ref_ext_first report a start line whose commit
  does not resolve instead of skipping it."

### M-2 (nit), v13/scripts/README.md

- Summary: "From 3e, devcheck must be passed answer 140a's list. Only README and spec N-34 state this as a manual duty;
  devcheck itself does not check which list it was given for the commit id. If it fails, it fails safe: config's list
  at 3e reads ff2 against the reference, so a moved ff2 stops (a false stop, never a false pass)."
- Evidence: "devcheck-v13.py is unchanged (cmp-equal to pre-fix-12). README new text: `--b1ref-list \"$(bash lib-v13.sh
  b1ref-list-for 3e)\"` after `b1ref-ext-check <id>` gives its OK line. No script calls devcheck with the list
  automatically: grep of run-step, commit-candidate, prestart, launch, run and wrap finds no devcheck call."
- Fix: "None required. When the session runs c3e-dev<k>'s devcheck, follow README's duty and keep the b1ref-ext-check OK
  line in the log."

### M-3 (nit), v13/scripts/run-step-v13.sh

- Summary: "The two lists leave different audit trails. Config's list has its b1ref-check output appended to run-step.log
  ($ST). For 140a's list, b1ref_ext_check keeps check-step's 'B1REF OK ... rows=4 ...' line in a local variable and
  drops it, so only the b1ref-ext OK line (path and pinned sum) reaches env.txt. Also, prestart does not check the new
  list, so an unlisted or broken list is first refused at step d (91), after steps a-c have run. That is a recorded
  alternative not taken."
- Evidence: "lib-v13.sh: `br=$(clean_env - python3 -I \"$V13_SCRIPTS/check-step-v13.py\" b1ref-check --b1ref-list
  \"$B1REF_EXT_LIST\" ...) || { echo \"b1ref-ext REFUSED: ... $br\"; return 1; }`. On success $br is not printed. run-step
  L106: `pyclean python3 -I ... b1ref-check --b1ref-list \"$B1REF_LIST\" ... >> \"$ST\" 2>&1`. prestart-v13.sh is
  unchanged (L82-87, config's list only)."
- Fix: "Optional: put $br in b1ref_ext_check's OK line. Before c3e-a, run b1ref-ext-check 3e by hand once the first 3e
  launch has recorded the cont list, so a refusal shows up before steps a-c run."

### Mechanism notes (summary) and the reviewer's disclosed slips (quoted)

No blocking or should-fix issue. Checked: every changed file's sum; the unchanged files cmp-equal to pre-fix-12; the
admit diff (header and L2337-2342 only), each row `exact:<ref> -> exact:<node>`, left sides equal to `$S/ref/d/rows.tsv`
and `b1/c3d-g/d/rows.tsv`; 3b-17 `ref_ok`; `dated_140a()` in fix 8/9's form; the B1REF route (governs rc 0/1/2,
run-step's 7 added and 1 removed non-comment lines, b1ref_ext_check's branch order, the limit, launch-v13 L89's
cont_record before the start line); the new list's only data change the ff2 split; the D1 file's 4 EXPECT rows; the cont
list e104a2c2; the 3c carry; section 28's titles (every ext-check branch but a HASHCHECK fail at the pin and a base not in
`$REPO`). Disclosed slips, quoted: "1. I used separator echoes as fillers: `&& echo ----`, `echo ---- &&`, `echo ===` and
`; echo ====` across several reads. 2. I used `cmp -s ... && echo oldlist-kept-equal`, which has the banned `&& echo
<word>` form. 3. I ran `ls c3e 2>&1` without a pipe after it, against the '2>&1 only into a real pipe' rule. 4. I cited
lib-v13.sh's new line numbers (L428-437) from the diff without a numbered read." "No /dev/null, process substitution,
git, v13 or lib call, mkdir, config read (only sha256sum, plus a path grep in the cont list and the scripts list), or
environment access."

## Rows lens (read only)

### W-1 (nit), v13/work/fix12-allow/allow-prev-3e-140a-141a.tsv

- Summary: "The allow file is staged and cont-listed, but not filed under b1/c3e-g. Ruling (lxxxiv) says the 7-row allow
  file is 'filed for 3e's launch'; the fixer chose to copy it byte for byte to b1/c3e-g/allow-prev.txt at 3e's gated
  stage. That adds a step at RB-21 (copy, then list, before c3e-a) which the staged file does not need."
- Evidence: "run-step-v13.sh L62 and L177-184 need only an absolute, HASHCHECK-OK path that passes allow-check and is
  listed_by the first launch. The staged file is already in the cont list (L5206, 26912362). Its header says 'Filed by
  byte copy as b1/c3e-g/allow-prev.txt before c3e-a', and the report says 'It is not filed now'."
- Fix: "No change to the rows. RB-21's brief should name one route. Either set A3_ALLOW to the listed staged path, or
  copy it to b1/c3e-g/allow-prev.txt, check it with cmp -s, and cont-list the copy before c3e-a. Record whichever route
  is taken as the filing under (lxxxiv)."

### Rows notes (summary) and the reviewer's disclosed slips (quoted)

Nothing blocking or should-fix. Every admit row, allow row, D1 EXPECT value and B1REF list row checked against
design-3e (dbd571f5) sections 7, 9, 10 and 12, node's recorded answers, `$REF/d` and `b1/c3d-g/d`; the new hashes
re-derived from `rb20/work/read-tests-and-moves/snip82-node.tsv` in gated form; line-by-line moves as granted; the
allow file's fields 1-4 equal to the draft; the (xlv) key form; the D1 file (26 DECISIVE and 106 EXPECT rows equal to the
predicted 3e answers); the new list's only data change the ff2 split; the dated text's quotes and rulings citations;
the cont list L5203-5208. Disclosed slips, quoted: "In three commands I used 'echo ----' or 'echo ====' as output
separators chained with && or ;, and once 'echo \"rc=$?\"' after a diff. These may count as the banned '&& echo <word>'
fillers." "I wrote nothing, made no directory, and ran no v13 script or lib function. I did not run node, dotnet, git
writes or any fetch, and did not read config-v13.sh." "My '2>&1' uses went only into a real pipe to head, whose output I
read." "One large output was saved by the harness under /root/.claude/projects/.../tool-results; I did not write it."
"No /dev/null and no process substitution."

## Records lens (read only)

### R-1 (should-fix), the fixer's transcript (agent-a14d95b333a03c9d1.jsonl)

- Summary: "The fixer broke the filler rules in several calls that have no DEPARTURE line. The same forms are recorded
  for later calls (L23420), so the record is inconsistent."
- Evidence: "From the fixer transcript (by tool-call timestamp): 13:23:52Z 'for f in design/predicted-outputs/*; do echo
  \"== $f\"; cat \"$f\"; done'; 13:23:56Z 'do echo \"== $f $(sha256sum ...)\"'; 13:23:58Z 'cat rb20/allow-prev-3e.draft.tsv;
  echo ====; cat b1/c3c-g/allow-prev.txt'; 13:26:40Z (the re-entry read in log line 2) 'test -e s155/b1/c3e && echo
  C3E-EXISTS; test -e s155/b1/c3e-g && echo C3EG-EXISTS'. Log line 2 calls that read 'test -e, no line printed', but the
  read used the banned '&& echo <word>' form. Also 13:32:00Z '&& echo EQUAL || echo DIFFER' (the 4 EQUAL read in log
  line 12) and 13:32:39Z '&& echo OK || echo DIFFER' (the (xlv) key-form check in log line 13). actions-v13.log L23389
  records only the live call's '; echo'. L23420 records the identical echo-separator and '&& echo <word>' forms only for
  the 13:33:38Z+ call."
- Fix: "At the Close, after a lib, lib pair, write one late DEPARTURE with lib dep that cites these six calls by their
  bounding stamps: read only, nothing written, no retake. Cite it in the stage log."

### R-2 (should-fix), v13/docs/admit-3e-140a-141a-2026-12-16.md

- Summary: "The dated text was rewritten in place after its first sum was printed, and no DEPARTURE line records it. The
  hard rule says hashed dated texts are not edited and new text goes to a new path."
- Evidence: "Log line 15: first write at 13:33:38Z with sha256 dc700c3e printed; then 'chmod 0644', a python3 replace of
  'key-in-heritage `ReferenceError`' with '`THROWS ReferenceError`', 'chmod 0444', final 7a6378fd (call at
  13:33:45-13:33:58Z). The only DEPARTURE in that window (actions L23420) covers the echo forms, not the rewrite. The
  stage log records it as a READING only. The report calls it 'not yet listed or pinned', which is true: dc700c3e
  appears in no cont list or pin."
- Fix: "Have the session rule on it, or record a late DEPARTURE with lib dep. Name the superseded sum dc700c3e and state
  that it was never listed or pinned, so no consumer read it. No retake is needed: the content is correct and verified
  against b1/c3d-g/d/snippets."

### R-3 (should-fix), v13/spec-v13.md

- Summary: "The spec's fix-12 header cites '(2.1, 2.6, N-39)' for the six new admission rows, but sections 2.1 and 2.6
  ('Snippets at step d') got no fix-12 note. Fix 8 and fix 9 each added one there. Section 2.1 still says the table
  holds only 125a's and 129a's snippet rows."
- Evidence: "spec L444-450 has only the italic notes '(2026-12-14, v13 fix 8, answer 125a ...)' and '(2026-12-15, v13 fix
  9, answer 129a ...)'. L804-806 has the fix 8 and fix 9 notes on the snippet list and nothing for 140a/141a. The diff
  work/pre-fix-12/spec-v13.md -> spec-v13.md touches only the header (L178-189), 2.6 item 3 (L759-770), 5.1 (L1082), 7
  item 28, and N-33, N-34, N-39."
- Fix: "Add the two italic fix-12 notes, in fix 9's wording, at the Close or in a follow-up fix: six d|snippet rows from
  docs/admit-3e-140a-141a-2026-12-16.md, exact on both sides, after 129a's, no commit id, at node's answers. This needs
  a new MANIFEST, or record the gap for the session."

### R-4 (nit), b1/notes/v13-fix12-actions.log

- Summary: "The stage log is incomplete and some of its citations are imprecise."
- Evidence: "(a) The last dep call (actions L23538-L23540, DEPARTURE 13:50:58Z) has no line in the stage log; the report
  mentions it. (b) Line 29 bases its absence statement on 'grep -cF of each path ... total 0' but does not cite DEPARTURE
  L23475, which records that the same read used '<(printf ...)' and a '|| true' loop. (c) Line 23 names its run folder
  'run-20261216T134319Z-*' as a glob; line 26 later gives -31475. (d) The harness and dry-reading DEPARTUREs (L23423,
  L23429, L23438, L23447, L23453) are cited only as 'by lib dep before it', with no line numbers. (e) Report section 10
  says the log's and the report's sums are 'in the log's last line', but line 32 says the log's own sum is in no line of
  it."
- Fix: "At the Close, add one line to the stage log that cites L23475 and L23538-L23540, gives the exact run folder name,
  and lists the planned DEPARTUREs by line. Correct report section 10's wording in the Close's text."

### R-5 (nit), v13/scripts/selftest-v13.sh

- Summary: "Section 28 does not test two behaviours that R-34 and N-33 claim: the proof passing when the limit comes from
  b1ref_ext_first, and a launch of a commit that does not descend from the base being skipped. About 32 of the 66 cases
  also pass on the old scripts. They test fixtures, data or the unchanged check-step; 28i-28k read the new list file
  with the unchanged check-step."
- Evidence: "28o checks only 'a launch of the base does not count' (the limit stays now) and 'a descendant launched
  before recording' (refused). No case reaches 'b1ref-ext OK ... (the first launch of a commit after ...)', and no case
  adds a non-descendant commit= start line. In harness-old.out, 212 PASS / 34 FAIL; every FAIL is in 28b-28o, and 28a,
  28i-28k and most rc-10 controls PASS on the old code. The report names only four of these as passing 'by chance'."
- Fix: "Optionally add 28o3 (a descendant launched after the cont-record gives OK naming the first launch) and 28o4 (a
  non-descendant commit= start line is skipped) in a later fix. In the Close, describe the old-code passes as data and
  control cases, not only four by chance."

### R-6 (nit), v13/scripts/check-step-v13.py

- Summary: "Under 140a's list, the unchanged check-step still writes 'answer 105a's list reads it ...' in its INFO and STOP
  lines while naming 140a's file. Neither the README nor the spec mentions this wording."
- Evidence: "selftest-v13.fix12-dry D3-new-check-step.txt: 'INFO d d|b1probe|ff2-arrow-destructured MATCH (read 5,
  manifest 5; answer 105a's list reads it against the manifest at commit 3e (b1probe-ref-2026-12-16-140a.tsv:10))'. D2
  has the same text in its STOP line, and self-test 28i/28k expect it."
- Fix: "Add one clause to README R-34 or N-33: check-step's text names 105a for whichever list it is given, and the
  file:line names the list. No code change is needed, since check-step must stay unchanged."

### R-7 (nit), v13/work/fix12-allow/allow-prev-3e-140a-141a.tsv

- Summary: "Ruling (lxxxiv) says 'the 7-row allow file filed for 3e's launch'. The fixer staged the file under v13/work
  and left filing to b1/c3e-g/allow-prev.txt for the gated stage. The deviation is documented as an alternative not
  taken, but no ruling covers it yet."
- Evidence: "Records L1151: '... the 7-row allow file filed for 3e's launch'. Report section 2.5 and section 8 item 3
  describe the byte copy before c3e-a."
- Fix: "The session should accept the staged form explicitly in the fix-12 ruling, so RB-21's paper check holds the copy
  step: cmp-equal to 26912362, listed with HASHCHECK pairs before c3e-a."

### R-8 (nit), sjl-rest2/running-stages.txt

- Summary: "Two small text mismatches: the running-stages row and the D1 header."
- Evidence: "The running-stages row (6bae0d9b) says 'dry reading under v13/work', but the dry readings ran under
  v13/selftest/fix12-dry (report section 5). The D1 header in b1/c3e/expected-snippets-3e-dev.tsv says 'replacing the
  values 121a and 122a recorded', but the dated text says '(and 3a-41's)' because 3a-41's old value is from neither
  answer."
- Fix: "Correct the row text at the Close's S-7 rewrite. The D1 file is listed, so leave it unedited and note the
  wording only."

### Records notes (summary) and the reviewer's disclosed slips (quoted)

Verified: every claimed sum; both quotations of 140a and 141a exact substrings of records L1150; the six rows against
three sources; the admit diff; the diffs of mk-admit, lib, run-step, spec and README against work/pre-fix-12; the list
ce7bddb5 (26, 0 not OK) and MANIFEST 8b9cfd27 (44, 0 not OK); the unchanged files; the cont list's prefix (1044653
bytes) still 647a7269 and its 22 new entries -c OK; the dry-reading summaries; section 28's 66 PASS and old-code 34 FAIL;
nothing written under b1/c3d-g, b1/c3d, b1/c3c-g, ref or the worktree since 13:20; V13CHECK pairs before every by-hand
v13 call (L23368-L23539); no by-hand config read; no model identifier or address in new files. Design observations, not
defects: the lib route depends on `$REPO` holding o3d and o3e (broiler.js holds 34e40da4; js-sjl155 shares its .git);
dev launches carry commit= of the candidate, so the proof limit for 3e will be 3e's first compile or dev launch, while
diag-1 on o3d (commit = base) does not count. Disclosed slips, quoted: "1. Two reads used '; echo ===='/'; echo ==='
separators: the call reading the two B1REF lists and the allow file, and the call reading the D1 and draft headers. 2.
One call ended a comparison with '&& printf ...' status text ('D1 rows equal'). 3. One read was piped through '| cat
-A' (meant to show tabs) after a 2>&1 into a pipe. 4. One read ran 'cat ../gated.txt 2>&1 | head -3' against a path
that does not exist. 5. A git cat-file and a git rev-parse --git-common-dir ran with GIT_OPTIONAL_LOCKS=0 against
/home/user/broiler.js and the worktree. Both were reads only." "No v13 script or lib function was called, nothing under
the scratchpad was written, and config-v13.sh was only hashed (sha256sum -c of the list and MANIFEST)."
