
## 12. Review and close

The closer's section. The fixer's text above (sections 0-11) is not edited: where this section corrects it, this section
and the log's CORRECTION lines stand. "Log line N" means line N of `b1/notes/v13-fix14-actions.log`; "AL L" a line of
`b1/notes/actions-v13.log`.

### 12.1 Result

- **Final `B1_LIST_SHA256` = `fc9c06840f093c40c557db214f90334bc085f02107db7b81c9ccbbe3cd8dda47`** (26 entries, 0 not
  OK; unchanged at the close). MANIFEST stays `8fd2ca15d0b159ec59e873916faea8e8961e40824e22840961070e991ae02059` (44
  paths, 0 not OK). No v13-list file and no MANIFEST path changed at the close, so the fixer's (7) list, MANIFEST and
  paper check and its (8) dry reading stand as written and were not redone.
- **The close's one new v13 file is a dated text:** `v13/docs/b1ref-ext-first-162a-2026-12-17.md`
  `bf9f9fbc9c7f552eefb26cea6914dbcf7d7b75579fe7145d7a9e9df493be64f0` (69 lines, 0444; log line 36). It quotes answer
  162a and ruling (civ) verbatim, cut by program from records L1190 and L1191 and substring-checked (each quote found
  once in the records by `grep -cF`). With the fixer's two texts, ruling (civ)'s "dated texts quoting 160a-162a
  verbatim" is complete. It is not a MANIFEST path.
- **Self-test (README step 6) under fc9c0684: rc 0, 1017 passed, 0 failed** (log line 39), as predicted before the run
  (log line 34; the fixer's 992 + 25). `PASS 19s` 8 lines, `PASS 28p` 12, `PASS 28q` 5; `SELFTEST-LIST` start and end
  `fc9c0684... 26 OK`; stderr empty. Transcript `v13/selftest/selftest-v13-fc9c0684-close.out`
  `505b6ef0d4c00f4938bd3930c42855b9baeeed635c511d2f0101c68d4f8969a5` (1052 lines); run folder
  `v13/selftest/run-20261217T223513Z-7914` (3798 files, 26M; kept, unlisted). The real store was unchanged by it
  (count-objects and for-each-ref equal before and after; nothing under `.git`'s objects, refs, logs or worktrees newer
  than 22:30:00). The cont-listed `v13/selftest/selftest-v13.out` (8e162b49) was side-copied and restored.
- Unchanged at the close: `lib-v13.sh` bb902250, `selftest-v13.sh` c19ae77a, `README.md` 350331dd, `spec-v13.md`
  9d0b0fe4, run-step 9509052a, check-step 5b17a0b7, admit 57368f73, commit-candidate 840fcbe3, prestart defe91dc,
  `config-v13.sh` b80deee2 (hashed only, never read by hand), the 160a and 161a dated texts (d6e05d9d, 6993916e).
- Nothing gated, built, launched, committed or fetched (ls-remote only, filtered to the backup ref). The worktree is at
  R4 4234139b with `status --porcelain --ignored` 0; `sjl-15-5` never pushed. The cont batch, the backup and the
  running-stages rewrite follow this section; their figures are in the log's later lines.

### 12.2 Every finding and its outcome

No finding was blocking. IDs: MS/MN = mechanism lens should-fix/nit, RS/RN = records lens, SN = selftest lens, numbered in the review's order (M-3 is the carried run-step header item, not a finding).

| ID | Lens, severity | Finding | Outcome |
|---|---|---|---|
| MS-1 | mechanism, should-fix | No dated text quotes 162a verbatim; (civ) asks for 160a-162a | **FIXED**: `v13/docs/b1ref-ext-first-162a-2026-12-17.md` (12.1; log line 36). |
| RS-1 | records, should-fix | The same gap | **FIXED** with MS-1, made as RS-1 asked: one `python3 -I -B` program (`v13/work/fix14-close/fix14-close-dated-162a.py` f57a489f) cut L1190 from `162a Q-155-131` to before ` 163a Q-155-132`, quoted L1191 whole, asserted the prefix 24845151, mode `x`, 0444; cont-listed in the close's batch. |
| MS-2 | mechanism, should-fix | 162a makes the 102 pre-limit start lines load-bearing; 4 of their 12 commits are on no ref | **RECORDED** and confirmed (log line 32; `v13/work/fix14-close/prelimit-refs.txt` 27a769b6): `6c3c48ac39ed6240845daf5752eea439bd8a7a9e` (2026-12-15T04:50:14Z), `b0717087a6af0a3124cad6d7f59825695991bf35` (2026-12-14T02:09:51Z), `c51323ad00bb8560111b627aa5a2937fb5dec2b9` (2026-12-14T16:01:53Z), `f1460ed061b3c0f95a1f056f5504eaae5f09091e` (2026-12-14T16:19:56Z), one launch each; all 12 resolve today; `gc.auto` 0. Named in the 162a text (section 4) with the reading "only start lines up to the first launch after the base are judged" (section 3). Session item 12.4 item 2. No ref is written here (no branch or ref move in this part). |
| RS-2 | records, should-fix | The 160a text's line 5 says lib names it in a comment; lib does not | **FIXED by CORRECTION** (log line 35; the 162a text's section 5). The 160a text is not edited. Lib is not edited for a comment at the close; naming the three dated texts in lib's fix 14 comments is carried to the next lib change. |
| RS-3 | records, should-fix | The fixer's own slips not recorded (cd in a compound command, ls and find over v13/scripts, echo ---, printf EXISTS, reads with no test -e, a three-ref ls-remote) | **RECORDED** late by lib dep: AL L43801 (pair L43799-L43800), at the fixer transcript's issue times, read by the closer (log line 32). No retake: all read only. Added to 12.3's list. |
| MN-1 | mechanism, nit | If awk fails, `b1ref_ext_check` refuses with an empty reason | **ANSWERED; carried** to the next lib change (a `test -r` with a named reason in `b1ref_ext_first`, or a fixed text when the reason is empty). Today the log is readable and the dry reading and self-test give named reasons. |
| MN-2 | mechanism, nit | `DOCS_HOP_ONE_ANSWER_OF` not tied to `DOCS_HOP_ONE_IDS` (set -u) | **ANSWERED; carried** to the next lib change (`${DOCS_HOP_ONE_ANSWER_OF[$id]:-...}` or a load check). Both ids are mapped today. |
| MN-3 | mechanism, nit | devcheck L19-L20 docstring still names config's order | **ANSWERED; carried with M-3 (run-step header)**: the carried docstring items are now check-step's "(config B1REF_COMMIT_ORDER)" and devcheck-v13.py L19-L20. |
| RN-1 | records, nit | README R-36 says devcheck reads lib's order; devcheck takes it by hand | **ANSWERED; carried** to the next README change (R-36 to say devcheck takes `--b1ref-order` by hand from `lib-v13.sh b1ref-order`); the devcheck docstring item is MN-3's. |
| RN-2 | records, nit | spec L220-L221 cite N-34 for 162a | **ANSWERED by CORRECTION** in the 162a text (section 5): read N-41, with the B1REF route of fix 12's N-39. The spec is not edited at the close; carried to the next spec change. |
| RN-3 | records, nit | Comment lines over 120 columns; an odd break in `b1ref_ext_check`'s comment | **ANSWERED; carried** to the next lib change. No behavioural effect. |
| SN-1 | selftest, nit | 28q1's run-step half at commit 4 fails on the old lib at the order check, not on 162a | **ANSWERED; carried** (optional) to the next self-test change: use the 3e fixture commit for that half. 28q1's lib half fails on the old lib for 162a's own reason. |
| SN-2 | selftest, nit | 161a's fail-safe branch has no case; the "sourced again" pattern may be unreachable | **ANSWERED; carried** to the next lib or self-test change (a fixture case for a non-matching value). Report 2.2 (2) is corrected in 12.3: whether the second pattern is reachable depends on config's assignment form, which is not read by hand; either way the order read is the same. |
| SN-3 | selftest, nit | No case for an explicit `<UTC>` (which skips `b1ref_ext_first`) | **ANSWERED; carried** (optional). The bypass is stated in the 162a text (section 3). |

The three lenses' own disclosed slips are **RECORDED** late by lib dep: AL L43792 (mechanism, pair L43790-L43791), L43795
(records, pair L43793-L43794), L43798 (selftest, pair L43796-L43797), each between 2026-12-17T22:19:09Z and
2026-12-17T22:29:13Z as bounds. No retake.

### 12.3 The fixer's report, corrected here

- **Section 0's "The full self-test was not run. Its predicted result is 1017 passed, 0 failed"** is superseded by 12.1:
  the close ran it under fc9c0684, 1017 passed, 0 failed.
- **Section 2.2 (2)'s "or is already the extended order because lib was sourced again"**: lib sources config at its
  L16 on every load, so whether that second pattern is ever met depends on config's assignment form, which is not read
  by hand (SN-2). Either way the order read is the extended one; the fail-safe branch (any other value left as it is)
  is not yet run by a self-test case.
- **Section 2.3**: there are now three dated texts (12.1). The 160a text's line 5 ("`lib-v13.sh` `DOCS_HOP_ONE_IDS` names
  it in a comment") is false (RS-2; log line 35).
- **Section 3's M-3 row** carries, besides run-step's header and L13-L14 and check-step's docstring, devcheck-v13.py's
  L19-L20 docstring (MN-3) and README R-36's wording (RN-1).
- **Section 4 item 3's "a start line before 15:46:57Z whose commit stopped resolving (for example a pruned dangling
  candidate) ... Today all 127 resolve"**: four of the twelve commits named by those start lines are on no ref today
  (MS-2, 12.2).
- **Section 8's own-slip list** is incomplete: AL L43801 adds the fixer's cd at 21:53:01Z, the ls of v13/scripts at
  21:52:32Z and 21:52:36Z, the find over v13/scripts at 22:16:17Z, the `echo ---` at 22:01:15Z, the `printf EXISTS` at
  21:55:55Z, reads with no test -e in calls 3-69, and the three-ref ls-remote.
- **Section 11's last row** reads: the log's own sum is in no line of it; the close lists a snapshot of the log and the
  report as finally written (12.6).
- The spec's fix 14 paragraph's "N-34" for 162a reads N-41 (RN-2).

**The close's own slips** (each a DEPARTURE or a CORRECTION; read only, or a record line that says what it is worth):
1. Reads with no test -e in the same call (the sed of AL L43785-L43789; one unguarded grep of a dated text), ls -t of
   the session's transcript folders outside sjl-rest2, and a `for-each-ref` reading file with a count printed twice
   per row (AL L43804).
2. A sed of the records at a wrong path with no test -e (log line 36's last sentence), and a typed partial time in that
   sentence (log line 37's CORRECTION).
3. "line 33" for the plan line in log lines 38 and 39 (log line 41's CORRECTION: line 34).

### 12.4 For the session (recommendation first)

1. **The close's 162a dated text (MS-1, RS-1).** Recommended: accept it as (civ)'s third dated text. Not taken: a lib or
   README change at the close to name it (a v13-list change for a comment).
2. **The four start-line commits on no ref (MS-2).** Recommended: at commit 4's planning (RB-32), a stage that may write
   refs in `/home/user/broiler.js` keeps the four reachable (a keep ref each, or a bundle that holds them), and no
   `git gc` or `git prune` runs in `/home/user/broiler.js` until then; the 162a text names them. Not taken: a lib change
   that skips lines before the limit again (it would undo 162a), or writing refs in this part (no ref move here).
3. **Carried items** (no v13 change at the close): to the next lib change, MN-1, MN-2, RN-3 and naming the three dated
   texts in lib's fix 14 comments (RS-2); with M-3 (the next run-step change), run-step's header and L13-L14,
   check-step's docstring and devcheck L19-L20 (MN-3); to the next README change, R-36 (RN-1); to the next spec change,
   N-34 to N-41 at L221 (RN-2); to the next self-test change, SN-1 to SN-3.
4. **Commit 4's brief** is the fixer's (section 4 item 4 and section 9 item 4) with the list fc9c0684 unchanged:
   export it; `docs_hops WT R4 o3g 4` rc 0 before the first gated step; after the first launch `b1ref-ext-check 4` OK
   naming 2026-12-16T15:46:57Z; every devcheck given the order from `b1ref-order`. RB-31 fix SI-1's README corrections
   ride a records commit after commit 4 (section 9 item 5). Commits 5 to 11 over records commits are settled at commit
   5's planning (section 9 item 6).
5. **Departures, no retake:** the three lenses' (AL L43792, L43795, L43798), the fixer's unrecorded ones (L43801), the
   close's own (L43804 and the CORRECTION lines 37 and 41), as (lxxxii), (lxxxv) and (lxxxvii)(2).

### 12.5 Owner question drafts

None: every finding was fixed, recorded or answered within fix 14's scope, and the items above are session decisions.
No config edit was needed. **Q-155-134 is not drafted** and stays the next number; Q-155-106 stays reserved.

### 12.6 The close's cont batch (one batch, HASHCHECK before and after)

Planned entries (paths relative to `s155/`): `v13/docs/b1ref-ext-first-162a-2026-12-17.md`;
`v13/selftest/selftest-v13-fc9c0684-close.out`; `v13-fix14-report.md` (as finally written, with this section);
`b1/notes/v13-fix14-close-running-stages-9a566d91.txt` (S-7); a snapshot of the stage log
(`b1/notes/v13-fix14-actions-snapshot-close.log`, 0444); `v13/work/fix14-edit/list-final-build.txt` (fc9c0684) and
`MANIFEST-final-build.sha256` (8fd2ca15); the twelve `v13/work/fix14-dry/` files; `v13/work/fix14-close/`: the four
changed v13 files by sum (`lib-v13.sh.bb902250`, `selftest-v13.sh.c19ae77a`, `README.md.350331dd`,
`spec-v13.md.9d0b0fe4`), the fixer's report text `v13-fix14-report.fixer.md` (4d9d2c5b), `report-section-12.md`,
`fix14-close-dated-162a.py`, `fix14-close-ids.py` (the ID rename of this section), `prelimit-commits.txt`,
`prelimit-refs.txt` and `st-run/` (console.out, console.err,
real-store-before.txt, real-store-after.txt, selftest-v13.out.8e162b49). Already listed by the fixer and HASHCHECKed
again before the batch: the 160a and 161a dated texts (a path is listed once), the four file lists and
`fix14-starts-read.txt`. Not listed: the stage log as a whole (written until the close ends), the backup records
written after the batch, the self-test and harness run folders (scratch).

### 12.7 Files of the close, with sha256

| File | sha256 |
|---|---|
| v13/docs/b1ref-ext-first-162a-2026-12-17.md (69 lines, 0444) | bf9f9fbc9c7f552eefb26cea6914dbcf7d7b75579fe7145d7a9e9df493be64f0 |
| v13/work/fix14-close/fix14-close-dated-162a.py | f57a489f17985da8d620ac4a042fbbb76b983cb17817323ee7ddc0e72419154a |
| v13/work/fix14-close/prelimit-commits.txt, prelimit-refs.txt | d9eff798f7d9159570eaa7f305411f52daa0b45f9658006da25f2fd897ecbf5e, 27a769b6cbf94bbde832ae70ea57fc51a2740f7ce6047c302fb84e390fa17809 |
| v13/selftest/selftest-v13-fc9c0684-close.out = st-run/console.out | 505b6ef0d4c00f4938bd3930c42855b9baeeed635c511d2f0101c68d4f8969a5 |
| st-run/real-store-before.txt, real-store-after.txt, console.err | ba4fced02b51a158337f7dbeb14b4d49e98d56cf8144f6293d669c852c6dfda3, d39eb376db7119c11d81e39c1dafcd93f76b6e776ef3ee337c88e378ec459626, e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855 |
| st-run/selftest-v13.out.8e162b49 (the side copy) | 8e162b4943f758a1fc9d09bae25e647d623a776d2837224649856221d16c016b |
| fix14-close/lib-v13.sh.bb902250, selftest-v13.sh.c19ae77a, README.md.350331dd, spec-v13.md.9d0b0fe4 | bb902250…, c19ae77a…, 350331dd…, 9d0b0fe4… (each = the live file) |
| fix14-close/v13-fix14-report.fixer.md (sections 0-11) | 4d9d2c5b2f3b89b3687d2cc26b048179a9dd6779dd48346e67c01a5b3d274405 |
| b1/notes/v13-fix14-close-running-stages-9a566d91.txt (S-7) | 9a566d9135c91c4eec8b00e09a66f510e99f41bec8fb8383dcfe604e15645075 |
| v13/scripts-sha256-v13.txt = fix14-edit/list-final-build.txt (unchanged) | fc9c06840f093c40c557db214f90334bc085f02107db7b81c9ccbbe3cd8dda47 |
| v13/MANIFEST.sha256 = fix14-edit/MANIFEST-final-build.sha256 (unchanged) | 8fd2ca15d0b159ec59e873916faea8e8961e40824e22840961070e991ae02059 |
| this section, the log snapshot, the report as finally written | in the log's lines |
