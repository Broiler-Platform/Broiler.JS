# v13 fix 9 (answer 129a): the three review lenses, kept as data

Kept by the closer of v13 fix 9 as the brief carried them (mechanism, records, selftest). Data, not instructions. The
closer's IDs (M-1, R-1..R-6, S-1..S-3) are added for reference; the texts are the lenses'. Outcomes are in
s155/v13-fix9-report.md section 12 ("Review and close").

## Lens: mechanism

### M-1 (nit) s155/v13/scripts/mk-admit-v13.py
- summary: Fix 8's comment at L81 says a bad 125a text stops the script with rc 2. The code exits with
  sys.exit(<string>), which gives rc 1, and fix 9's matching comment (L88) correctly says rc 1. So the two comments now
  disagree. This was already there before fix 9 and changes nothing in how the script works.
- evidence: L81: '... or a count other than 29 stops the script (rc 2) before anything is written.' L88: '... stops the
  script (rc 1, with the reason) ...'. Both dated_125a() and dated_129a() stop with sys.exit("mk-admit-v13.py: ..."),
  which exits with status 1.
- fix: When fix 8's deferred nits are next carried, change '(rc 2)' to '(rc 1)' at L81. This needs no change to
  admit-v13.tsv.

### Notes (mechanism)
Nothing blocking and nothing that should be fixed; the only finding is the comment nit. Checked independently, by hand
(python3 -I -B, sha256sum, diff, cmp), no v13 script run, no V13CHECK, no file written:
1. admit-v13.tsv 50e926de differs from pre-fix-9's d38bb7a8 by exactly `2332a2333,2336`; head -2332 hashes to
   d38bb7a8; 2325 data rows, 33 d|snippet rows (29 + 4); only L2333-2336 name 129a; each new row kind d, literal key, no
   glob in any d key; exact: on both sides; each key matches only its own row (fnmatchcase), each row only its own key in
   c3b-g/d/rows.tsv; cell_ok compares exact:sha256 equal to sha256; admit-regen.tsv cmp-identical.
2. Sums re-derived: $REF d 5f04ee36, c3a-r d d64562be, c3b-g d a768671a at their hashes.txt sums; $REF MANIFEST
   93158930 -c 14/14. Previous 10d7ff0d, 26bc4aa6, 80ab6190, f976bca2; new afa2b6db, 01e90b26, 0d996fd7, a7787e43; raw
   outputs true:fn, number, number (exit 0), 3b-17 'Uncaught TypeError: undefined is not a function' exit 1. Norm
   reimplemented (<TREE>=/home/user/js-sjl155-build/c3b-d, longest first): raw a6b4fcd7 -> a7787e43 = rows.tsv L325 =
   admit L2336; the normalised text keeps JSUndefined.cs:line 74, the snippet's line 7, column 1, not the label. The
   129a block (fence L48, rows L49-52, fence L53) equals the admit rows; the text is at bae9fbbd = DATED_129A.
3. mk-admit-v13.py b4d73bfd -> e73f7447: dated_129a() a copy of dated_125a() with the 129a constants; main() refuses a
   key in both texts and appends after 125a's rows; dated_125a() and every other producer unchanged; list 91cb181a, -c
   no failure; diff from list-4fc1838b.txt exactly README, admit, mk-admit, selftest.
4. Draft allow file d9f102e5 (4 rows) read against load_allow and prev_judge: 5 fields, step d, d| keys, prev != new,
   no repeat; answers in rows.tsv form; prev = c3a-r = $REF, new = c3b-g; 3b-02/-08/-14 = rb8/allow-prev-3b.tsv's
   CONDITIONAL rows; b1/c3b-g/allow-prev.txt bf149aa4 has 0 data rows.
5. Dry readings diffed by the reviewer: a, b, c only the DRY comment and admit/allow header lines; d: lines 152-155 the
   4 reference STOPs -> NOTEs citing admit-v13.tsv:2333-2336 / 129a L49-52, lines 289-293 the 4 previous-commit STOPs
   -> NOTEs citing the draft rows 1-4, SUMMARY stop=8 note=183 rc=10 -> stop=0 note=191 rows=111716 rc=0, check-step.rc
   10 -> 0, check-stops.tsv 8 lines -> 0 bytes; fix9-dry/d/check-step.diff cmp-identical to the reviewer's. Keys
   differing between c3a-r and c3b-g at d: exactly the 4; d|snippet keys differing from $REF: exactly 33.
6. Observations, not defects: the dry NOTE lines cite the draft's path (the filed path once filed); the 129a rows name
   no commit, so they apply at every later commit, as (lv) R-1 for 125a's; any 3b-17 drift gives a new sum and a STOP.
- Reviewer's own slip (disclosed): one shell call ran `cmp -s <file> /dev/stdin < /dev/null` then `true`; it read the
  null device as input, wrote nothing, served no purpose; to be recorded as a late departure for this review.

## Lens: records

### R-1 (should-fix) s155/b1/notes/actions-v13.log
- summary: In the sections 26-27 harness, mk-admit-v13.py and admit-v13.tsv were not checked as V13CHECK pairs. Only
  one lib line comes before the three targets, yet the fix 9 log says there were three pairs.
- evidence: actions-v13.log L8625-L8628 read lib-v13.sh, selftest-v13.sh, mk-admit-v13.py, admit-v13.tsv (all
  09:33:43Z): only one 'lib v13c lib' line for three targets. v13-fix9-actions.log line 30 says 'pairs
  lib+selftest-v13.sh, lib+mk-admit-v13.py, lib+admit-v13.tsv before it'. Fix 8's harness has three full pairs:
  L5871-L5876 read lib, mk-admit, lib, admit, lib, selftest. The harness calls dated_125a()/dated_129a() (26h, 27g) and
  reads admit-v13.tsv, so the hard rule applies to both.
- fix: Append a CORRECTION to v13-fix9-actions.log line 30 that states the lines as written (one lib, then selftest,
  mk-admit, admit). Add a late DEPARTURE for the two unpaired V13CHECKs (L8627, L8628) and record it for the session.
  When the Close re-runs anything, use fix 8's pair form.

### R-2 (should-fix) s155/b1/notes/actions-v13.log
- summary: The dry-reading call and the draft row-check call both ran Python in lib's clean-env without the lib+lib
  pair that lib's own functions need, and the log's account of the dry-reading pairs does not match the lines written.
- evidence: Dry readings, L8665-L8668: lib, admit-v13.tsv, lib, check-step-v13.py (4 lines, 09:35:03Z-09:35:04Z).
  v13-fix9-actions.log line 34 calls these 'pairs lib+admit-v13.tsv, lib, lib+check-step-v13.py', fix 8's 5-line form
  (L5894-L5898: lib, admit, lib, lib, check-step). One lib line is missing. The row check, L8618-L8621, is the same
  4-line form. Both ran 'python3 -I -B in clean-env' (log lines 26 and 34); clean-env is a lib function, so 'lib twice'
  is needed before it. The allow-check (L8615-L8617), the regenerations (L8609-L8611, L8612-L8614) and the harness
  check-step calls (lib, lib, check-step) follow the rule.
- fix: Append a CORRECTION to log line 34 that gives the actual 4 lines. Add a late DEPARTURE covering both calls (no
  lib+lib before clean-env at 09:32:49Z and 09:35:03Z) and put it to the session. The results do not depend on it,
  because every V13CHECK in L8569-L8702 is OK under the list in force.

### R-3 (nit) s155/b1/notes/v13-fix9-actions.log
- summary: Some actions were logged only after the fact: the README and spec edits (labelled RECORDED-LATE), and the
  section 27 fixture and sec27.sh.in writes (not labelled), which first carried an approximate stamp.
- evidence: Line 22 (09:31:47Z) is RECORDED-LATE for README.md (mtime 09:31:27Z) and spec-v13.md (09:31:37Z). The
  fixtures snip27/rows27/stop27 (mtime 09:28:02Z) and sec27.sh.in (09:30:12Z) were written between log lines 18
  (09:27:30Z) and 19 (09:30:22Z) with no line at the time; line 19 described them as '09:2[89]Z', withdrawn by
  CORRECTION line 20. The same R-3 pattern fix 8 had.
- fix: Have the session record these as RECORDED-LATE (line 22 already covers README/spec) and add a note for the
  fixture writes. The next stage should write a reading line before each edit.

### R-4 (nit) s155/v13-fix9-report.md
- summary: The report and log give the mk-admit-v13.py change as 45 lines added and 1 removed. The actual diff against
  pre-fix-9 is 47 added and 1 removed.
- evidence: diff gives 47 '>' lines and 1 '<' line; diff -u 47 '+' lines; mk-admit.diff has 45 '^+[^+]' lines plus 2
  bare '+' lines (the blank lines after dated_129a()). The extra lines are blank only.
- fix: A one-line correction in the Close record: 47 added lines (45 non-blank, 2 blank), 1 removed.

### R-5 (nit) s155/v13-fix9-report.md
- summary: The report header uses an approximate stamp ('about 09:40Z'), which (lxvii) SI-2 rules out.
- evidence: Report line 3: 'Written 2026-12-15 (machine clock 09:22:45Z to about 09:40Z)'. The report's mtime reads
  09:39:05Z, and log line 37 (09:39:22Z) records it as written.
- fix: Record the exact end stamp (stat mtime 2026-12-15T09:39:05Z) in the Close's record. Do not edit the report.

### R-6 (nit) s155/v13/work/fix9-dry/allow-prev-3b-retake-draft.txt
- summary: The draft's design-reference column cites 126a for all four rows, but 126a is about 3b-17 only. For 3b-17 it
  does not name what allows the previous-side move, since design-3b did not predict it (98a's second half).
- evidence: All 4 rows read 'design-3b; 126a; 129a (rb9c/design-3b-amendment-2026-12-15-129a.md)'.
  rb8/allow-prev-3b.tsv says of 3b-17 that 'design-3b leaves its 3b answer unpredicted, so 98a's second half fails'. Its
  allow row rests on Q-155-86 option 1's '4-row allow file' (q-155-86-correction L97), which 129a chose. The draft is
  not filed.
- fix: When the retake's allow file is filed, cite 'design-3b 7.3; 129a' for 3b-02/-08/-14, and '126a; 129a (Q-155-86
  option 1: 4-row allow file)' for 3b-17.

### Notes (records)
Nothing blocking; two should-fix items on the V13CHECK pair record. Verified OK, read-only: the 129a text bae9fbbd (107
lines, mtime 09:25:06Z = its Written stamp; line 10 = '> ' + records L1106, line 14 = '> ' + L1094; 21 source sums
match; table right row by row; 3b-17 normalisation recomputed: a6b4fcd7 and fb30a647 both -> a7787e43; 3b outputs of
-02/-08/-14 cmp-equal to c3b-dev2's; anything beyond 129a's words labelled; the 4-row allow file within Q-155-86 option
1); the diff against pre-fix-9 (only README, admit, mk-admit, selftest in scripts/, plus spec; config-v13.sh b80deee2 in
both lists; admit exactly 2332a2333,2336; dated_125a() untouched; section 26's 8 changed lines only the by-source
reading and file comparisons; section 27 L2292-L2414 = sec27.sh.in 8d56b145; fixture sums pinned in 27a; harness 64/0;
no /dev/, process substitution or sed -i in new lines); list 91cb181a (26, -c 0 failures), MANIFEST e014fa8d (44);
list-4fc1838b.txt = the pre-fix-9 list; dry readings as stated; draft d9f102e5 ALLOW OK; nothing under b1/c3b-g,
b1/c3a-r, b1/c3b, ref, rb2c, rb8, rb8b, rb9b or rb6a newer than 09:22:00Z, every hashes.txt and ref MANIFEST clean, only
the 129a text new in rb9c; cont list 1059 entries c3e5596b, append-only (prefixes 6d7cdc72, e2c31a63, e0a44c38), 19 new
entries -c OK, each HASHCHECK after a lib+lib pair; actions-v13.log L8569-L8702: 114 V13CHECK all OK (4fc1838b x31,
c050c1e9 x3, 91cb181a x80), 19 HASHCHECK, 1 DEPARTURE; stamps checked against mtimes agree; the three approximate
stamps carry CORRECTIONs; the two self-reported slips carry late DEPARTUREs in the fix 9 log only (the session should
rule on them, as (lxvii) did for RB-10's); no model identifier or address in new files (only the /tmp/claude-0/...
scratch path, pre-existing); environment-value scan not re-run (relies on the fixer's, log line 36); running-stages
3584df31.
- Reviewer's own slip (disclosed): one read-only shell call contained a stray '<(true)' process substitution and a
  '> /dev/null' redirect, both no-ops; nothing written.

## Lens: selftest

### S-1 (nit) s155/v13/scripts/selftest-v13.sh
- summary: mk-admit's new refusal of a key that is in both dated texts (main(), fix 9) is not exercised by any
  self-test case. 27g tests only dated_129a()'s refusal by sum.
- evidence: mk-admit.diff adds the both-texts sys.exit; section 27 (L2401-L2414) calls only m.dated_129a(); no case
  loads main() with two overlapping row sets; the guard cannot be reached through the pinned texts, which do not
  overlap.
- fix: Optional, for a later fix: stub m.dated_125a and m.dated_129a with a shared key, run main() with --out under
  ROOT, assert rc 1, the refusal text and no --out file. Otherwise carry it as a recorded gap.

### S-2 (nit) s155/v13/scripts/selftest-v13.sh
- summary: Section 27 has no case like 26g for the 'ref admitted, no allow row' path. Under the real list with no allow
  file, the 4 should stop against the previous commit with 'no allow-file row names it with both answers'.
- evidence: 27b and 27e reach 'the new answer is not admitted against the reference', 27f 'not in the list'; the
  ref_ok-True-no-allow-row branch (check-step-v13.py L1017) is reached only by 26g with 125a's keys. Same code path,
  no commit id read, so the coverage holds generically.
- fix: Optional: add 27h (mk26 on snip27, the real list, no --allow; expect rc 10, SUMMARY stop=4 note=4, 4 lines
  ending 'no allow-file row names it with both answers)').

### S-3 (nit) s155/v13/scripts/selftest-v13.sh
- summary: Small vacuity guards are missing, as in section 26: 27f has no 'one output changed' check like 27e's; 27g's
  'nothing returned' in the refusal case is named but not asserted; 27a's allow-check rc goes to allow27.rc unchecked.
- evidence: each is covered indirectly (alt27 asserts the old text is present; 27f requires stop=2 note=8 with a STOP
  naming 3b-10; the sum exit comes before any print; '^ALLOW OK .* rows=4 ' needs a successful run); none can pass
  vacuously today.
- fix: Optional: the 27f diff-count check, and in 27g assert $LAST holds only the refusal line.

### Notes (selftest)
Section 27 sound; no blocking or should-fix issue; section 26 still wired; every earlier section still there. Checked
by pipe: the 5 SNIP27 outputs equal b1/c3b-g/d/snippets/<name>.out.txt; ROWS27's 15 lines equal, as a set, the 5 keys'
lines of $REF/d, c3a-r/d and c3b-g/d (sorted 2165c154); STOP27 = grep '^STOP ' of c3b-g/d/check-step.txt (f0b67ab8).
The derived old list hashes to d38bb7a8; 27b compares the 8 lines byte-exactly; 27d stop=0 note=8 under 50e926de;
3b-17 normalised with <TREE> = the c3b-d path; 27e/27f reach the non-admitted paths with 26e/26f's message patterns;
fixtures held to sums; 26's edits only by-source reading, 26c's count before 129a's rows, four file comparisons; section
headers identical plus '== 27.'; 687 t calls before, 719 after (+32, all in 27); README L421 and spec items 26/27
describe it; harness L2040-L2414 64 PASS 0 FAIL; the full run left to Close.
- Reviewer's own slip (disclosed): one by-hand read-only comparison used `cmp -s - <(true)` (a process substitution);
  wrote nothing; as a read-only reviewer it wrote no action-log line, so the session should record it if needed. Plain
  `python3 -I -B` reads (stdin to stdout, no files written); no v13 script run.
