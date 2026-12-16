
## 11. Review and close

The closer's section. The fixer's text above (sections 0-10) is not edited: where this section corrects it, this section
and the log's CORRECTION lines stand. "Log line T" means the line of `b1/notes/v13-fix12-actions.log` stamped T;
"actions L" a line of `b1/notes/actions-v13.log`.

### 11.1 Result

- **Final `B1_LIST_SHA256` = `ce7bddb5eb0c72d02c10631b6e7e4325b0c71aea6d160720e925df9c9f81f1bc`** (26 entries, 0 not
  OK), the fixer's list, unchanged: no file of `v13/scripts` changed at the close, so the fixer's (2) list and (4) dry
  reading were not redone (the brief: only if the list changes).
- **MANIFEST `69a6ef1970b4bdc0417fbc5bf5bfdd9f3b7fccad60f1215766299ef8ff7762c4`** (44 paths, 0 not OK): only
  `spec-v13.md` changed, 73d23035 -> `5c90a14257ca0c15b1246f46c07194e79680b27a550cf8f6f4f4f24ea76f968b` (R-3, R-6 and a
  close note; `v13/work/fix12-close/spec-close.diff` 7e06b235). The fixer's MANIFEST 8b9cfd27 is kept as
  `v13/work/fix12-close/pre/MANIFEST.sha256`.
- **Self-test (README step 6) under ce7bddb5: rc 0, 942 passed, 0 failed** (log line 2026-12-16T14:14:21Z), as the
  fixer predicted (876 + 66). Section 28's 66 t lines all PASS; SELFTEST-LIST start and end `ce7bddb5... 26 OK`;
  stderr empty. Transcript `v13/selftest/selftest-v13-ce7bddb5-close.out`
  `ae8c2a2c959ac58a341e742f895d3bbdfe4f9876ef20959af4a54a5b8bd86f9b` (977 lines); run folder
  `v13/selftest/run-20261216T141150Z-7733`. The real store unchanged by it (count-objects and for-each-ref equal before
  and after; nothing under `.git`'s objects, refs, logs or worktrees newer than 14:10:00). The cont-listed
  `v13/selftest/selftest-v13.out` (8e162b49) was side-copied and restored.
- Unchanged at the close: the admission table `admit-v13.tsv` 57368f73, the D1 file
  `b1/c3e/expected-snippets-3e-dev.tsv` d35b286c, the staged allow file
  `v13/work/fix12-allow/allow-prev-3e-140a-141a.tsv` 26912362 (not filed under `b1/c3e-g`; 11.3 item 3), the dated text
  7a6378fd, answer 140a's list d4a690f4, `config-v13.sh` b80deee2 (hashed only, never read by hand).
- Nothing gated, built, launched, committed or fetched (ls-remote only); `b1/c3d-g`, `b1/c3d`, `b1/c3c-g`, `$REF` and
  the worktree were not written; `sjl-15-5` = o3d 34e40da4, never pushed. The cont batch, the backup and the
  running-stages rewrite follow this section; their figures are in the log's later lines.

### 11.2 Every finding and its outcome

IDs as in `b1/notes/v13-fix12-reviews.md` (63913356; the lenses kept as data). No finding was blocking.

| ID | Lens, severity | Finding | Outcome |
|---|---|---|---|
| R-1 | records, should-fix | the fixer's filler calls with no DEPARTURE (13:23:52Z, 13:23:56Z, 13:23:58Z, 13:26:40Z, 13:32:00Z, 13:32:39Z) | **RECORDED.** One late DEPARTURE by `lib dep` after its pair (actions L23548, pair L23546-L23547), citing the six calls by transcript issue stamp and a seventh the close's scan found (13:29:06.455Z, an `\|\| echo "DIFF ..." \| wc -l` count). All read only; their figures are confirmed by later checks. Log line 2026-12-16T14:10:02Z cites it; log line 2's "test -e, no line printed" reads with it (the form was `&& echo C3E-EXISTS`). |
| R-2 | records, should-fix | the dated text rewritten in place after its first sum was printed | **RECORDED and put to the session** (11.3 item 1). Late DEPARTURE L23551 (pair L23549-L23550): first text dc700c3e (call issued 13:33:38.023Z), never in a cont list (grep -c in e104a2c2: 0) or a pin (`DATED_140A` pins 7a6378fd; no file under v13/scripts, v13/docs or b1/c3e names dc700c3e), rewritten once by the call issued 13:33:57.355Z to 7a6378fd; content correct. No retake. |
| R-3 | records, should-fix | spec 2.1 and 2.6 "Snippets at step d" had no fix-12 note | **FIXED** (spec only): a 2.1 note after fix 9's (six `d\|snippet` rows from `docs/admit-3e-140a-141a-2026-12-16.md`, `exact:` at the reference's answer and node's, after 129a's, no commit id, 3e's allow file their scope; 3b-17 no row) and a 2.6 note after fix 9's (3e's six moves, each at node's exact output; every other move, and any other output at those keys, still stops). MANIFEST 69a6ef19. |
| R-4 | records, nit | the stage log incomplete; imprecise citations; report section 10's last row | **FIXED** by log line 2026-12-16T14:10:02Z: (a) the fixer's last dep L23538-L23540; (b) line 29 reads with L23475; (c) the run folder is `run-20261216T134319Z-31475`; (d) the planned DEPARTUREs are L23423, L23429, L23438, L23447, L23453; (e) section 10's last row ("in the log's last line") is wrong: log line 32 says the log's own sum is in no line of it; the close lists a snapshot of the log and the report as finally written (11.5). |
| R-5 | records, nit | section 28 lacks a positive proof case (28o3) and a non-descendant case (28o4); 32 cases pass on the old code | **ANSWERED; carried to the next v13 change (11.3 item 5).** Not added now: a self-test change changes the list after the full self-test's design, for two cases the lens calls optional. Described correctly: on the old code 32 of section 28's 66 cases PASS because they check fixtures and data (28a's rows, the new list file read by the unchanged check-step in 28i-28k) or are rc-10 and refusal controls, not only the four the fixer named "by chance"; the 34 that read fix 12's lib functions, run-step's block, the six rows or `dated_140a()` FAIL on the old code and PASS on the new. |
| R-6 | records, nit | check-step writes "answer 105a's list reads it ..." under 140a's list, undocumented | **FIXED** in spec N-33 (one clause: check-step, unchanged, names answer 105a in its INFO and STOP text for whichever list it is given; the `file:line` it names is the list read). README R-34 not edited, so the list stays. |
| R-7 | records, nit | the allow file staged, not "filed for 3e's launch" as (lxxxiv) words it | **ANSWERED, session item 11.3 item 3** (with W-1). |
| R-8 | records, nit | running-stages row says "dry reading under v13/work"; the D1 header's "121a and 122a" | **ANSWERED** (log line 2026-12-16T14:14:50Z): the row's text reads "under v13/selftest/fix12-dry"; it is kept as written in the S-7 copy `b1/notes/v13-fix12-close-running-stages-6bae0d9b.txt` and replaced by the close's `none` line. The D1 file (listed) is not edited; its header's "replacing the values 121a and 122a recorded" reads "... (and 3a-41's `object\|object`, which neither answer recorded)", as the dated text's L75 says. |
| W-1 | rows, nit | the allow file is staged, not filed under b1/c3e-g; RB-21's brief should name one route | **ANSWERED, session item 11.3 item 3.** |
| M-1 | mechanism, nit | `b1ref_ext_first` skips an unresolvable start line, and gives nothing if the base is not in `$REPO`, so the limit falls to "now" silently | **ANSWERED; session item 11.3 item 2; a lib change carried to the next v13 change.** Today the base resolves in `/home/user/broiler.js` (read 2026-12-16T14:08:36Z). The weakening is visible in the OK line, which names its limit: RB-21 checks that `b1ref-ext-check 3e` names "the first launch of a commit after 34e40da4..." and not "now". Not changed now: a lib change changes the list for a nit the lens says needs no change for 3e. |
| M-2 | mechanism, nit | from 3e devcheck must be given 140a's list by hand; it fails safe | **ANSWERED; session item 11.3 item 2.** No change (devcheck unchanged by the brief's route); RB-21's brief carries the duty and keeps the OK line in its log. |
| M-3 | mechanism, nit | 140a's list leaves only the b1ref-ext OK line in env.txt; prestart does not check it, so a broken list is first refused at step d | **ANSWERED; session item 11.3 item 2.** No change (the OK line names the path and the pinned sum, and the pin makes the dropped `B1REF OK ... rows=4` line's content fixed). RB-21 runs `b1ref-ext-check 3e` by hand after its first 3e launch, before any devcheck and long before c3e-a. |

**The fixer's report, corrected here:** section 0's "Self-test ... The full self-test was not run" is superseded by
11.1 (942/0). Section 2.1's READING on the rewrite reads with R-2's DEPARTURE. Section 4.2's "four cases pass by
chance" reads with R-5's outcome (32 pass on the old code: data, fixture and control cases). Section 10's last row reads
with R-4 (e).

**The close's own slips** (each a DEPARTURE or a CORRECTION; read only, or a record that says what it is worth):
1. 14:04:25.813Z a `printf '\n'` separator in a read of the transcript folder's meta files (L23563).
2. 14:07:36.109Z a `; printf reviews-exists-rc=%s $?` status print (L23563; its alternative text "shown again by test !
   -e" is wrong, corrected in log line 2026-12-16T14:10:02Z).
3. A typed "14:06Z to 14:09Z" with a wrong upper bound in log line 2026-12-16T14:10:02Z, corrected by the line after it.
4. L23551's "0.0 min old" reads "20 seconds old" (log line 2026-12-16T14:10:02Z).
5. The self-test call's before-read of the real store by a relative `.git` (its "newer" count measured nothing; four
   console lines), with a `|| true` (L23568; the after-read covers the run).

### 11.3 For the session (recommendation first)

1. **The dated text's in-place rewrite (R-2).** Recommended: rule that `docs/admit-3e-140a-141a-2026-12-16.md` 7a6378fd
   is 140a/141a's dated text, the first text dc700c3e superseded 20 seconds after it was written, never listed, pinned or
   read by any script; late departure, no retake. Not taken: a second dated path (it would leave a wrong text beside the
   right one).
2. **The lib-level B1REF route (the fixer's 8.1 and 8.2), with M-1, M-2 and M-3.** Recommended: as the fixer recommends;
   and RB-21, after its first launch of a commit after o3d (c3e-compile-1 at the earliest; diag-1 on o3d does not count),
   runs `bash lib-v13.sh b1ref-ext-check 3e` after the pair lib, lib (and V13CHECK check-step) and requires its OK line to
   name "the first launch of a commit after 34e40da4..." (not "now"), before the first devcheck; every c3e-dev<k>
   devcheck gets `--b1ref-list "$(bash lib-v13.sh b1ref-list-for 3e)"` and the OK line stays in RB-21's log. Not taken
   now: a lib change that refuses an unresolvable base or names skipped lines (M-1's fix, for the next v13 change).
3. **Filing the allow file (W-1, R-7).** Recommended: rule the fixer's route as the filing (lxxxiv) names: at 3e's gated
   stage, before c3e-a, `cp -p` the staged file to `b1/c3e-g/allow-prev.txt`, check it cmp-equal (26912362), list it in
   a cont batch with HASHCHECK pairs, and give `A3_ALLOW` that copy at every 3e step (RB-11's filing is the precedent).
   Not taken: `A3_ALLOW` naming the staged path (listed already, but outside the commit's folder, unlike every earlier
   commit's allow file).
4. **Departures, no retake:** the fixer's R-1 seven calls and R-2's rewrite; the three reviewers' disclosed slips (L23554,
   L23557, L23560, with one `; echo;` the close's scan found in the records reviewer's transcript); the close's five
   slips (11.2). As (xlviii), (lxxiv)(4), (lxxvi) and (lxxxiii).
5. **The next v13 change** (not now): self-test 28o3 and 28o4 (R-5); M-1's lib refusal; README step 1's dated note for
   fix 12 (the spec's 2.1 note added here; README's fix 12 paragraph already says what step 1 regenerated).
6. **RB-21's list is ce7bddb5**, MANIFEST 69a6ef19; its D1 file is `b1/c3e/expected-snippets-3e-dev.tsv` (d35b286c).

### 11.4 Owner question drafts

None: every finding was fixed, recorded or answered within fix 12's scope, and the items above are session decisions.
No config edit was needed. **Q-155-113 is not drafted** and stays the next number; Q-155-106 stays reserved; Q-155-110
is held on-stop.

### 11.5 The close's cont batch (one batch, HASHCHECK before and after)

Planned entries (paths relative to `s155/`): `v13/selftest/selftest-v13-ce7bddb5-close.out`; `v13-fix12-report.md` (as
finally written, with this section); `b1/notes/v13-fix12-reviews.md`; `b1/notes/v13-fix12-close-running-stages-6bae0d9b.txt`
(S-7); a snapshot of the stage log (`b1/notes/v13-fix12-actions-snapshot-close.log`, 0444); the fixer's unlisted dry
reading `v13/work/fix12-dry-ext-check-3e.txt` (4610e35e); `v13/work/fix12-close/`: the seven v13 files by sum
(`lib-v13.sh.96862b7c`, `run-step-v13.sh.9509052a`, `mk-admit-v13.py.afe91363`, `admit-v13.tsv.57368f73`,
`selftest-v13.sh.8f0caf8f`, `README.md.7b299497`, `spec-v13.md.5c90a142`), `MANIFEST-close-build.sha256` (69a6ef19),
`spec-close.diff`, the fixer's report text `v13-fix12-report.fixer.md` (027db984), `report-section-11.md`,
`pre/spec-v13.md`, `pre/MANIFEST.sha256`, `pre/scripts-sha256-v13.txt` and `st-run/` (console.out, console.err, rc.txt,
real-store-before.txt, real-store-after.txt, selftest-v13.out.8e162b49). Already listed by the fixer's batch 2 and
HASHCHECKed again before the batch: the dated text, answer 140a's list, the D1 file, the staged allow file, the final
list and MANIFEST builds and the four file lists. Not listed: the stage log as a whole (written until the close ends),
the backup records, the self-test run folder and the fixer's harness and dry run folders (scratch).

### 11.6 Files of the close, with sha256

| File | sha256 |
|---|---|
| v13/spec-v13.md (= fix12-close/spec-v13.md.5c90a142; 1772 lines) | 5c90a14257ca0c15b1246f46c07194e79680b27a550cf8f6f4f4f24ea76f968b |
| v13/MANIFEST.sha256 = fix12-close/MANIFEST-close-build.sha256 | 69a6ef1970b4bdc0417fbc5bf5bfdd9f3b7fccad60f1215766299ef8ff7762c4 |
| v13/scripts-sha256-v13.txt (unchanged) | ce7bddb5eb0c72d02c10631b6e7e4325b0c71aea6d160720e925df9c9f81f1bc |
| v13/selftest/selftest-v13-ce7bddb5-close.out = st-run/console.out | ae8c2a2c959ac58a341e742f895d3bbdfe4f9876ef20959af4a54a5b8bd86f9b |
| fix12-close/spec-close.diff | 7e06b2356f36d25362d2e6906c159d874de15bb4f56995a970615809bdb40311 |
| fix12-close/st-run/real-store-before.txt, real-store-after.txt | 26a863b4…, 26b96f51… |
| fix12-close/v13-fix12-report.fixer.md (the fixer's text, sections 0-10) | 027db9840e9f26fe9069ea862b78bbff2b9fcdf71a82f9db6b73d19c9613535f |
| b1/notes/v13-fix12-reviews.md | 63913356a8950c64c864e9dfd8bb4e3314459096c74460b08d7001b97946d2cc |
| b1/notes/v13-fix12-close-running-stages-6bae0d9b.txt (S-7) | 6bae0d9b82731fd68c5320c7fd3e883e92460e61e2989505c8e88234bce7d9e6 |
| this section, the log snapshot, the report as finally written | in the log's lines |
