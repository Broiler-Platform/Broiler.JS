
## 12. Review and close

The closer's section. The fixer's text above (sections 0-11) is not edited: where this section corrects it, this section
and the log's CORRECTION lines stand. "Log line N" means line N of `b1/notes/v13-fix13-actions.log`; "AL L" a line of
`b1/notes/actions-v13.log`.

### 12.1 Result

- **Final `B1_LIST_SHA256` = `a325089e7e7966b0e2bcd7fcdc468951ad61a3a2ab0550a15457a6a9b3e51ec6`** (26 entries, 0 not
  OK). The fixer's list 18728330 is superseded and kept as `v13/work/list-18728330.txt`. Against it two sums differ:
  `selftest-v13.sh` d33b06be -> `bcec61e7187fbdda1f57e3c504213f3d63a67f780d40967adc95d6a9e100e25b` and `README.md`
  b0b2092e -> `ac5534c3ec0d286de911e5c4ac47e8504c095cb55d23f936f80150c3546904e3`. Built over the 26 paths named from the
  old list's own lines (no glob, no shell loop), as `v13/work/fix13-close/list-close-build.txt` (log line 39).
- **MANIFEST `a14f1e7874d9adfdc2d05c90f17399836e54aa35c2affb48a80178b053bdeb48`** (44 paths, 0 not OK): those two and
  `spec-v13.md` d4a879b2 -> `756543ae3782a6d40a89eab58ee0d930802803cbc4f8943e252bc60de58fd980`.
- Unchanged at the close: `lib-v13.sh` b2ef6fe9, `commit-candidate-v13.sh` 840fcbe3, `run-step-v13.sh` 9509052a,
  `check-step-v13.py` 5b17a0b7, `admit-v13.tsv` 57368f73, the 147a dated text 164c6e92, `config-v13.sh` b80deee2 (hashed
  only, never read by hand).
- **Self-test (README step 6) under a325089e: rc 0, 992 passed, 0 failed** (log line 45), as predicted before the edit
  (the fixer's 985 + 7). 48 `PASS 9y` lines (9y15 x3, 9y16 x2, 9y17 x2 among them); SELFTEST-LIST start and end
  `a325089e... 26 OK`; stderr empty. Transcript `v13/selftest/selftest-v13-a325089e-close.out`
  `dcc8c149ea1e0c5c65b5c29e845a32e6261ae84ed72e2e7aa4e41e116dc099ae` (1027 lines); run folder
  `v13/selftest/run-20261216T190717Z-13035` (kept, unlisted). The real store was unchanged by it (count-objects and
  for-each-ref equal before and after; nothing under `.git`'s objects, refs, logs or worktrees newer than 19:00:00). The
  cont-listed `v13/selftest/selftest-v13.out` (8e162b49) was side-copied and restored.
- **(3) and (5) redone under a325089e** (log lines 41-42): the five dry outputs in `v13/work/fix13-close/dry/` are each
  byte-equal to the fixer's in `v13/work/fix13-dry/` (stepc-owner on `b1/c3e-g` refused "stepc-owner.txt missing (answer
  147a's owner record ...)" 1153a090; the record to file 2022be47; 3c's expected record 0dc57a39 = the filed one; 3c OK
  listed by 21:28:59Z, a709d34e; `b1ref-ext-check 3e` OK by 15:46:57Z, 48f2355d). The list change touches no code that
  3e's step d or commit-candidate runs; RB-23 exports a325089e.
- Nothing gated, built, launched, committed or fetched (ls-remote only); `b1/c3e-g`, `b1/c3e`, `b1/c3d-g`, `b1/c3c-g`,
  `$REF` and the worktree were not written (find -newermt 18:25:00: 0); `sjl-15-5` = o3d 34e40da4, never pushed. The cont
  batch, the backup and the running-stages rewrite follow this section; their figures are in the log's later lines.

### 12.2 Every finding and its outcome

IDs as in `b1/notes/v13-fix13-reviews.md` (f0ff9343; the lenses kept as data). No finding was blocking.

| ID | Lens, severity | Finding | Outcome |
|---|---|---|---|
| S-1 | selftest, should-fix | the count of new 9y checks that pass on the old code: "nine" in the fixer's result, incomplete at report line 263 | **FIXED here** (12.3). 19 of the 41 pass on the old code; 22 fail; 9t6's message check is the 23rd failure (log line 47's read of 9c4ea36c: 19 `PASS 9y`, 22 `FAIL 9y`, 23 FAIL). |
| M-1 | mechanism, nit | the same count ("9 of 41"; the transcript shows 19) | **FIXED** with S-1. |
| R-3 | records, nit | the same count in the fixer's hand-off | **FIXED** with S-1. The session's records take 19 of 41, as log line 16's prediction and the transcript give. |
| S-2 | selftest, should-fix | `stepc_owner_expect`'s new refusal (an id outside the table, rc 2) has no case | **FIXED** in `selftest-v13.sh`: 9y15, `stepc-owner-expect` for 3d gives rc 2, its one stderr line `stepc-owner-expect: commit 3d is not in STEPC_OWNER_IDS (3c 3e)`, and nothing else (3 t calls). PASS in the close's run. On the old lib (not run) it would fail all three: rc 0 and a 136a record. |
| M-3 | mechanism, nit | 9y has no 3e case for a record listed after d's first launch (9x3/9x4) or naming another commit (9u) | **FIXED** as the lens offered: 9y16 (3e, a-c under ce7bddb5, a d start line one minute back, d under the current list, then the 147a record listed: refused by the listing branch) and 9y17 (3e with a listed record naming commit 3x: refused by the figures branch). PASS in the close's run. |
| S-3 | selftest, nit | two comments name the removed `STEPC_OWNER_PRIOR_LIST` | **FIXED** (comment-only, the self-test being edited anyway): L79 and L1047 now say "until fix 13; since fix 13 `STEPC_OWNER_PRIOR_LIST_OF[3c]`". |
| R-1 | records, should-fix | the mechanism reviewer's unrecorded slips (config-v13.sh grep, /proc/self/fd, head -0) | **RECORDED**: late DEPARTURE AL L25191 (pair L25189-L25190), by transcript issue stamp (18:52:27.168Z, 18:53:46.660Z, 18:50:06.636Z). The hashing loop question goes to the session (12.4 item 4). No retake. |
| R-2 | records, should-fix | the records reviewer's own slips ('\| cat', an rc print, 2>&1 into fillers) | **RECORDED**: AL L25194 (pair L25192-L25193): 18:50:26.925Z, 18:50:33.092Z, 18:50:55.371Z, 18:53:26.803Z. No retake. The selftest reviewer's two disclosed slips (18:57:10.738Z, 18:57:17.011Z) are AL L25197 (pair L25195-L25196). |
| R-4 | records, nit | the harness's V13CHECK wrapper described as covering every bash call of a v13 script | **FIXED** by log line 40 (a CORRECTION): it covered bash calls whose first argument is a v13 script path; the 7 text lines of the form `bash -c '. "$1"; ...' x "$L"` in the harness's ranges (two of them helpers, `dec()` and `x28()`, called by several cases) sourced lib with no pair, under reading (xix). |
| R-5 | records, nit | RB-22-actions.log line 89's ISO time a hand-typed restatement of the stat value | **ANSWERED**: no action (the value is exact and the raw stat values stand in the same line); later restatements are written from the variable (`date -u -d "$B1"`). |
| M-2 | mechanism, nit | RB-23's order gives A3_PREV as 'b1/c3d-g'; commit-candidate compares the string exactly | **ANSWERED; session item 12.4 item 2.** Read at the close (log line 43): a, b and c of `b1/c3e-g` name `A3_PREV=/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/c3d-g` (no trailing slash) and `A3_ALLOW=<abs>/b1/c3e-g/allow-prev.txt` at 269123623f8d...; RB-23 must give those exact strings at d and the e steps. |

### 12.3 The fixer's report, corrected here

- **Section 0's "The full self-test was not run. Its predicted result is 985 passed"** is superseded by 12.1: the close
  ran it under a325089e, 992 passed, 0 failed (the 985 the fixer predicted plus the close's 7 t calls).
- **Section 5, line 263** ("The FAILs are 9t6's branch ... and 22 of 9y; 9y10-9y12, 28o3 and 28o4 pass (controls and
  unchanged code)") reads: **19 of the 41 9y checks pass on the old code**: the 13 rc checks of 9y1, 9y2, 9y3-9y8, 9y9
  (x3), 9y13 and 9y14 (the old lib's id branch, or 3c's carry at step a for 9y2, also gives rc 1) and the 6 checks of
  9y10-9y12 (the carry controls, refused at a on both). Every 9y case but 9y10-9y12 has a branch, OK-line or carry-line
  check that fails on the old code (22 FAIL); 9t6's message check is the 23rd. 28o3 and 28o4 pass on both (unchanged
  B1REF code). The totals 377/23 and 400/0 stand. The fixer's hand-off's "Nine of the 41" is wrong in the same way.
- **Section 5's harness sentence** "gave every bash call of a v13 script a lib, lib, <script> V13CHECK" reads with log line
  40 (R-4).
- **Section 6 and 9 item 5 (RB-23's order)**: the list is a325089e (not 18728330), and A3_PREV and A3_ALLOW are the exact
  absolute strings of 12.2 M-2.
- **Section 11's last row** ("in the log's last line") reads: the log's own sum is in no line of it (log line 31); the
  close lists a snapshot of the log and the report as finally written (12.6).

**The close's own slips** (each a DEPARTURE or a CORRECTION; read only, or a record line that says what it is worth):
1. A `printf '\n'` separator in a read of the five transcript meta files, between 19:01:18Z and 19:01:38Z (AL L25200).
2. AL L25197's "no file in sjl-rest2's root is newer than 18:25:00" written before that find ran (log line 35's
   CORRECTION: the root holds only `running-stages.txt`, the fixer's 18:29:48Z rewrite, and the folder s155).
3. The absence find before the list builds matched the same names in fix10-, fix11- and fix12-close (it printed 5); the
   new files' birth times show they were new (log line 39; AL L25218).
4. Log line 42's A3_PREV/A3_ALLOW values written before the closer's own read (log line 43's CORRECTION), and a typed
   partial time in line 43 (log line 46).

### 12.4 For the session (recommendation first)

1. **The close's self-test additions (S-2, M-3, S-3).** Recommended: accept 9y15-9y17 and the two comment lines as fix
   13's, and the list a325089e as fix 13's final list. Not taken: carrying S-2 to the next v13 change (the self-test was
   changed anyway, and RB-23 uses `stepc-owner-expect`).
2. **RB-23's brief (M-2).** Recommended: file `b1/c3e-g/stepc-owner.txt` as a `cp` of
   `v13/work/fix13-dry/stepc-owner-expect-c3e-g.txt` (or of the close's byte-equal copy in `v13/work/fix13-close/dry/`)
   and check it cmp-equal (2022be47); list it in a cont batch with HASHCHECK before and after; then launch d with
   `B1_LIST_SHA256=a325089e7e7966b0e2bcd7fcdc468951ad61a3a2ab0550a15457a6a9b3e51ec6`,
   `A3_PREV=/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/c3d-g` (exactly, no trailing slash) and
   `A3_ALLOW=/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/c3e-g/allow-prev.txt` (26912362), the same at the
   three e steps; check that `stepc_owner` gives OK at d's start line and that commit-candidate writes three carry lines
   naming fix 13, 147a and (lxxxviii).
3. **Departures, no retake:** the mechanism reviewer's three (R-1, L25191), the records reviewer's four (R-2, L25194),
   the selftest reviewer's two (L25197), the close's own (L25200, L25218 and the CORRECTION lines). As (lxxxii),
   (lxxxv) and (lxxxvii)(2).
4. **R-1's hashing loop.** Recommended: rule that `sha256sum` of `config-v13.sh` among named files, in a list build by
   `xargs` or in a `for` loop over named files, is hashing (allowed), not "a loop that reads it"; the ban keeps any loop
   or glob that reads its content (grep, sed, cat, awk). Not taken: hashing `config-v13.sh` only in a call of its own
   (the list and MANIFEST builds hash it among the named paths, as every fixer has).
5. **M-1's lib refusal in `b1ref_ext_first`** (fix 12 close M-1, carried by the fixer): still carried to the next v13
   change after 3e is committed (unchanged here: it would change the B1REF route 3e's step d runs).
6. **R-5:** later restatements of a stat or date value are written from the variable.

### 12.5 Owner question drafts

None: every finding was fixed, recorded or answered within fix 13's scope, and the items above are session decisions.
No config edit was needed. **Q-155-115 is not drafted** and stays the next number; Q-155-106 stays reserved.

### 12.6 The close's cont batch (one batch, HASHCHECK before and after)

Planned entries (paths relative to `s155/`): `v13/selftest/selftest-v13-a325089e-close.out`; `v13-fix13-report.md`
(as finally written, with this section); `b1/notes/v13-fix13-reviews.md`; `b1/notes/v13-fix13-close-running-stages-0bb966bb.txt`
(S-7); a snapshot of the stage log (`b1/notes/v13-fix13-actions-snapshot-close.log`, 0444); `v13/work/list-18728330.txt`;
the fixer's two dry files not yet listed (`v13/work/fix13-dry/stepc-owner-expect-c3c-g.txt` 0dc57a39,
`stepc-owner-c3c-g.txt` a709d34e); `v13/work/fix13-close/`: the five changed files by sum (`lib-v13.sh.b2ef6fe9`,
`commit-candidate-v13.sh.840fcbe3`, `selftest-v13.sh.bcec61e7`, `README.md.ac5534c3`, `spec-v13.md.756543ae`),
`list-close-build.txt` (a325089e), `MANIFEST-close-build.sha256` (a14f1e78), the three close diffs, the fixer's report
text `v13-fix13-report.fixer.md` (7b4a12f2), `report-section-12.md`, `pre/` (selftest d33b06be, README b0b2092e, spec
d4a879b2, MANIFEST ad9b0b95, list 18728330), the five `dry/` files and `st-run/` (console.out, console.err, rc.txt,
real-store-before.txt, real-store-after.txt, selftest-v13.out.8e162b49). Already listed by the fixer's batch 2 and
HASHCHECKed again before the batch: the 147a dated text 164c6e92 (a path is listed once), the fixer's list and MANIFEST
builds, its four file lists and its dry outputs. Not listed: the stage log as a whole (written until the close ends),
the backup records, the self-test and harness run folders (scratch).

### 12.7 Files of the close, with sha256

| File | sha256 |
|---|---|
| v13/scripts-sha256-v13.txt = fix13-close/list-close-build.txt | a325089e7e7966b0e2bcd7fcdc468951ad61a3a2ab0550a15457a6a9b3e51ec6 |
| v13/MANIFEST.sha256 = fix13-close/MANIFEST-close-build.sha256 | a14f1e7874d9adfdc2d05c90f17399836e54aa35c2affb48a80178b053bdeb48 |
| v13/scripts/selftest-v13.sh (3198 lines) = fix13-close/selftest-v13.sh.bcec61e7 | bcec61e7187fbdda1f57e3c504213f3d63a67f780d40967adc95d6a9e100e25b |
| v13/scripts/README.md (725) = fix13-close/README.md.ac5534c3 | ac5534c3ec0d286de911e5c4ac47e8504c095cb55d23f936f80150c3546904e3 |
| v13/spec-v13.md (1814) = fix13-close/spec-v13.md.756543ae | 756543ae3782a6d40a89eab58ee0d930802803cbc4f8943e252bc60de58fd980 |
| fix13-close/lib-v13.sh.b2ef6fe9, commit-candidate-v13.sh.840fcbe3 (unchanged at the close) | b2ef6fe9…, 840fcbe3… |
| fix13-close/selftest-close.diff, README-close.diff, spec-close.diff | fc8976c8…, 3bc29e97…, 2bdb0371… |
| v13/work/list-18728330.txt (the fixer's list) | 1872833003e1331fd4a92f3aa3c07cecfbe258f59187a7d1178ba906daac7096 |
| v13/selftest/selftest-v13-a325089e-close.out = st-run/console.out | dcc8c149ea1e0c5c65b5c29e845a32e6261ae84ed72e2e7aa4e41e116dc099ae |
| st-run/real-store-before.txt, real-store-after.txt, rc.txt | b776e09f…, 16f59c12…, 9a271f2a… |
| fix13-close/dry/ (five, each = the fixer's) | 1153a090…, 2022be47…, 0dc57a39…, a709d34e…, 48f2355d… |
| fix13-close/v13-fix13-report.fixer.md (sections 0-11) | 7b4a12f2e46f6e6b613a44abf5a13c61f37e1b120b703741295a293b47c42405 |
| b1/notes/v13-fix13-reviews.md | f0ff93434087727849ef7dae43207f287aa9279cbf0fc1bc3a8348b98357c06c |
| b1/notes/v13-fix13-close-running-stages-0bb966bb.txt (S-7) | 0bb966bbcd04f9548eb080eb051da518b333a9b121cf8b9d8381656f602ba25e |
| this section, the log snapshot, the report as finally written | in the log's lines |
