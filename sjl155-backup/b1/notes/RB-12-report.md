# SJL-15.5 B-1 redo, stage RB-12 (B1_STAGE=RB-12): R3, the docs-only records commit over commit 3b

Implementer's report, 2026-12-15 (stage 13:45Z-). Every figure below is backed by a file named beside it; paths are
relative to `sjl-rest2/s155/` unless absolute. The stage log is `b1/notes/RB-12-actions.log` (cited as "log line N");
v13's log is `b1/notes/actions-v13.log` (cited as "actions L N").

## 0. Result

- **No stop.** No check failed. Every prediction held (the one count slip in the fast-forward prediction was corrected
  before the event, log line 21). Main was read unmoved on the remote (`18345e2b`). No owner question is needed.
  **NEXT_Q: none pending; next new number Q-155-95** (records L1112: Q-155-94 was spent by answer 130a). Q-155-78, -81
  and -84 stay drafted and unasked.
- **The ruling was recorded before it was acted on** (log line 2): session ruling (lxx) (every non-owner-reserved open
  point of the paper check as recommended, alternatives not taken) and owner answer 130a to OP-1 / Q-155-94, verbatim:
  "Add 3c, R3 now (Recommended)".
- **R3 is made** over commit 3b, index-free: `f711a2b02da8036ccb28cb61110dc5f4b7db6e76`, tree
  `31d91a0cb4c2cc72b428d1ec29a1e7c0e7ce95cd`, one parent `541ebb420a0f28a27d2f58e04be6d204b8badc87` (commit 3b), 2 docs
  paths (2 M) (`b1/r3/mk-tree-r3.txt`, `b1/r3/readonly-checks-r3.txt`, `b1/r3/r3-id.txt`).
- **sjl-15-5 fast-forwarded** from `541ebb42` to R3 by hand (`b1/r3/ff-bundle-r3.txt`); bundle
  `b1/bundle/sjl-15-5.bundle` `3c1a69663e2b24eca33e63b9a22d19ca2861d09ef89038d6a52f4ddfeeb426d8` (498032806 bytes, head
  `f711a2b0`), made beside as `sjl-15-5-r3.bundle`, verified, then moved over the old one.
- **docs_hops for 3c refuses, as predicted, recorded as evidence only** (130a; (lxx)): `docs_hops WT f711a2b0 541ebb42
  3c` rc 1, "docs-hops FAIL: commit 3c may not stand over docs-only commits (only 3a 3b: ...)"
  (`b1/r3/docs-hops-r3.txt`). v13 was not changed. Until v13 fix 10 adds 3c to `DOCS_HOP_IDS`, 3c's steps over R3 would
  be refused.
- **Backup push**: section 7.
- sjl-15-5 is not pushed; no PR; no CI; no fetch of any kind (ls-remote only); no dotnet, node, build or launch; no
  gated step; budgets unspent (compile 4, development 1, diag 0, modules 0).
- **Slips**: four DEPARTUREs recorded by `lib dep` when seen (section 8). Each was read-only or was removed before
  listing, and no figure depends on any of them.

## 1. Re-entry (log line 4)

Checks at 13:48:40Z-13:48:41Z: v13 list `91cb181a` = B1_LIST_SHA256, `sha256sum -c` 26 OK; v13 MANIFEST `e014fa8d` -c 44
OK; `$REF` (`s155/ref`) MANIFEST `93158930` -c 14 OK; cont-check OK `05c090a1` (1143) after lib, lib (actions
L9384-L9385); live empty (lib, procs-v13.py, lib; actions L9386-L9388); gated.txt `none 2026-12-15T13:11:49Z` (last
launch event `exit c3b-r-e-class-neg rc=0`); running-stages `none 2026-12-15T13:17:33Z` (`7469613c`); worktree
`/home/user/js-sjl155` on `refs/heads/sjl-15-5` at `541ebb42` (tree `a67ab82c`, parent R2 `52425115`), status
--porcelain --ignored 0, stash 0, GIT_INDEX_FILE unset; broiler.js main `18345e2b`, porcelain 0, worktrees 2;
Broiler.VM `731c0afc`, porcelain 0; no dotnet/node/v13 process; build tree, suite and staging absent; v13/tmp empty;
`git ls-remote` (13:48:41Z): backup `70a532a48cede385ec3e4ee31c70fd3e0d3cdb76` (a commit in the local store), main
`18345e2b`, 0 refs naming sjl-15. All as the brief states. The files the brief names were read at their sums (log line
1): records `1b0a3952` (1112 lines), paper check `e4efb7cc`, rb11-wf-output `8c0abfac`, trailers `46abfaae`, bundle
`d5511774`, RB-11 log `7ffaeb55` and report `51c222e2`, b1/notes/plan.md `0e4f5bc8`. `sjl-rest2/plan.md` was found at
`5988584f` (the paper check read `5361bcb2`; the session appended since).

## 2. S-7, dated copies and the first cont batch (log lines 5-7)

- S-7 copy first: `b1/r3/read/RB-12-running-stages-7469613c.txt` (0444, cmp-equal), at 13:49:14Z.
- Dated copies (0444, cmp-equal), under b1/notes: `RB-12-notes-plan-0e4f5bc8.md`, `RB-12-plan-5988584f.md`,
  `RB-12-records-1b0a3952.md`, and `RB-12-actions-v13-a097f915.log`. The last is actions-v13.log's first 9380 lines, sha256
  `a097f915` (rb11 next_facts' file, holding the late DEPARTURE lines L9375-L9380). It was cut by `head -n 9380`,
  because this stage's first DEPARTURE had already appended to the file (log line 3).
- First batch, 13:49:28Z ((lxix)(2)), 10 files: RB-11-actions.log `7ffaeb55`, RB-11-report.md `51c222e2`, the four dated
  copies, the S-7 copy, `rb11-wf-output.md` `8c0abfac` and `rb12-wf-output-paper.md` `bba692b1` (both out of backups;
  the second as RB-7's fixer listed rb7-wf-output-paper.md), and the paper check `e4efb7cc`. Cont list OK `8c754196`
  (1153); HASHCHECK OK 10 of 10 (actions L9392-L9428).
- running-stages.txt then rewritten in place (header and one RB-12 row; log line 7).

## 3. R3's contents (log lines 8-11; `b1/r3/source-checks-r3.txt`)

Sources built by `python3 -I -B` from stdin over the 0444 read copies `b1/r3/read/README-sjl-15-001-541ebb42.md`
(`2d7c352b`, blob `a380ae70`, 1554 lines) and `b1/r3/read/public-api-541ebb42.md` (`1f2e6ec3`, blob `f05085ab`, 934
lines). Every assertion ran before any write. Two earlier builds refused on their own over-strict quote assertions and
wrote nothing (log lines 8-9). The third build wrote:

- `b1/r3/src/docs/evidence/sjl-15-001/README.md` `d3b316e3d378715b06983de39364a93408facd7567d98e8c42ffda5165845f2a`
  (1640 lines):
  - L1-1522 unchanged.
  - (lviii) SI-5: one sentence appended to R2's "What 3a takes", naming R2's 2026-12-15 `FastFunctionScope` row
    (`CreatedArguments` and `CreateCreatedArguments`). Old L1523 becomes 3 lines.
  - (lviii) SI-2: "admitted all 29 at their observed outputs; its admission of the 6 away is the first admission of
    known wrong answers". Old L1540-1542 become 4 lines.
  - (lviii) SI-1: "(under the session's ruling of 2026-12-14 and answers 117a to 124a, with its development expected
    file, and the session's SI-2 mapping and paper corrections)" and "the dated text of 2026-12-14 under answer 125a,
    with its correction," (the closing comma, OP-3). Old L1544-1547 become 5 lines.
  - Each re-wrap equals the paper check's lines. R2's section has 8 paragraphs; 3 changed, each joined equal to the old
    with exactly these changes. R2's own "Corrected in place" paragraph is untouched.
  - A blank line, then R3's section L1560-L1640, "### SJL-15.5's commit 3b: its cut-over record (noted 2026-12-15)".
    This is the paper check's 1(a) draft (L103-L184) without its indent and its one dagger mark (OP-2: the "How it was
    made" paragraph kept), each paragraph re-wrapped greedily at 120 columns with a code span kept on one line. Joined,
    it equals the draft paragraph by paragraph; max 120 columns.
  - The note quotes 126a (records L1094) and 129a (L1106) whole, each found once. It names only verified code members
    (OP-6), cites `CollectDirectEvalParameterBindings` "lines 965 to 994" and `TryGetNestedDirectEvalText` "lines 589 to
    592" (OP-5), records carry-forward 7's parameterBindings reading ("A gap read again"; OP-9), names 3b's texts as
    staying on the backup branch, files none (OP-8), and records the three corrections in its "Corrected in place by
    this commit" paragraph.
- `b1/r3/src/docs/public-api.md` `d1dde4275cff1e73c103c46386b2b77cae5f11ffc57e9394e1b798d13ccd6fe1` (940 lines): a new
  6-line section "## Public API changes, 2026-12-15 (commit 3b's direct-eval members, ...)" with one row (the paper
  check's L343) inserted before old L102, newest-first ahead of 3a's 2026-12-15 section (OP-4). Headings now: L102 3b
  2026-12-15, L108 3a 2026-12-15, L114 2026-12-14, L127 2026-11-19. 3a's row (old L106, new L112) byte-equal (SI-3).
- Code facts read at 541ebb42 before the build (log line 10): `git grep -w` counts (BuildInheritedArgumentsPlan 0);
  `CreateFunction.cs` unchanged by 3b (`git diff --quiet` rc 0), L965-994; `DirectEvalSupport.cs` L574 and L589-592; the
  added `public` lines in 3b's diff are exactly the 6 members the row names; 0 removed lines hold `public`.
- `paths.txt` (2), `deleted.txt` (empty), `src-sums.txt` (2), `message-r3-body.txt` (13 lines: the paper check's section
  2 subject and body, then a blank line), and `message-r3.txt` `82e026c788c67cff734540a4e8423c03aab2b38b69925d8ec3953a2e3d0069dc`
  (15 lines). The message is the body followed by trailers.txt by `cat`, after HASHCHECK trailers OK (actions
  L9429-L9431); its last two lines are cmp-equal to trailers.txt (OP-7, OP-4's sentence kept).
- greps-v13.sh's LABELS literal and `\.cs:[0-9]`: 0 hits on the added or changed lines of either file and on the message.
- Listed before mk-tree: batch 13:54:02Z, 10 files, cont list OK `85c3c10c` (1163), HASHCHECK 10 of 10 (actions
  L9432-L9468).

## 4. R3 made and checked (log lines 13-17)

| Check | Result | File |
| --- | --- | --- |
| PREDICTION | log line 13, 13:54:21Z, before the mk-tree call (13:54:29Z) | log |
| `sha256sum -c src-sums.txt` | 2 OK | log line 14 |
| lib, lib, lib, mk-tree (actions L9469-L9472), `clean-env - python3 -I -B mk-tree-v13.py ...` | rc 0, "mk-tree-v13.py: 2 OK", `f711a2b0... 31d91a0c...`; one parent 541ebb42; message cmp-equal; identity equal to 3b's (hash compare); HEAD unmoved, status 0 | `b1/r3/mk-tree-r3.txt` 93e1174c |
| pathguard `--folder docs/ --allow-prefix docs/` (pair L9473-L9474) | rc 0, "2 changed, 2 declared (incl. 0 deleted)" | `pathguard-r3.txt` c50a0bf5 |
| msgcheck (pair L9475-L9476) | rc 0, (1)-(5) OK, INFO labels none | `msgcheck-r3.txt` 62b9508b |
| greps (pair L9477-L9478) | rc 0, all five none | `greps-r3.txt` 15eb4bd2 |
| freeze_at WT R3 R3 (lib, lib L9479-L9480) | rc 0, frozen OK x5, frontend freeze OK | `freeze-r3.txt` 3dad71b1 |
| read-only checks | outside docs rc 0; 4 step inputs unchanged; 2 M; blobs = src-sums and cmp-equal to the sources; L1-1522 equal; hunks README @@ -1523 +1523,3 @@, @@ -1541,2 +1543,3 @@, @@ -1544,4 +1547,5 @@, @@ -1554,0 +1559,82 @@ and public-api @@ -101,0 +102,6 @@; headings in order; SI-3 byte-equal; owner quotes and (lviii) strings once each | `readonly-checks-r3.txt` 75d0b957 |
| docs_hops WT R3 541ebb42 3c (lib, lib L9484-L9485) | rc 1, "docs-hops FAIL: commit 3c may not stand over docs-only commits (only 3a 3b: ...)", the evidence under 130a | `docs-hops-r3.txt` 977f6837 |
| r3-id.txt | "R3 TAB f711a2b0... LF" (a record only) | `r3-id.txt` 3317cded |

Batch 13:56:17Z, 8 files, cont list OK `4772f7bc` (1171), HASHCHECK 8 of 8 (actions L9486-L9516). No gated step and no
label map for R3. 3c's A3_PREV stays `b1/c3b-r` (label map `ec12c563`).

## 5. Fast-forward and bundle (log lines 20-22)

The prediction (log line 20, corrected at log line 21 before the event) was followed by
`git -C /home/user/js-sjl155 merge --ff-only f711a2b0` at 13:57:37Z. It ran rc 0, 2 files changed, 99 insertions and
7 deletions; HEAD = sjl-15-5 = R3, status 0. Then `git bundle create b1/bundle/sjl-15-5-r3.bundle sjl-15-5` rc 0,
`bundle verify` rc 0 ("is okay", ref f711a2b0), and `mv -f` onto `b1/bundle/sjl-15-5.bundle`. The result is
`3c1a6966...` (498032806 bytes); the old bundle was `d5511774` (498029060 bytes). No .new file.
(`b1/r3/ff-bundle-r3.txt` a9aee579, `ff-bundle-r3-stderr.txt` 898d9ba9.)

## 6. Backup, first staging (log line 19)

- Close order: lib, lib, HASHCHECK trailers OK (actions L9517-L9519), then the message
  `b1/notes/RB-12-backup/backup-message.txt` `7559a905` (18 lines; trailers by cat, cmp-equal).
- `files.txt` `d0d69429`: 28 paths, 0 wf-output.
- Staged into `s155/sjl155-backup`, 28 files, each cmp-equal; `staged-sha256-1.txt` `9d3142b2`.
- `backup-v13.sh --no-push` rc 0 "hygiene OK" (pair L9523-L9524, msgcheck L9525; `hygiene-no-push-1.txt` `56fdd50e`).
- Batch 13:57:59Z, 6 files (these four and the two ff-bundle files), cont list OK `949c9151` (1177), HASHCHECK 6 of 6
  (actions L9526-L9550).

## 7. The push (log lines 24-26)

- Staging part 2, 13:59:13Z, used `files-2.txt` `00ccc16b` (8 files): staged-sha256-1, hygiene-no-push-1, the two
  ff-bundle files, files-2 itself, this report as it stood (`00d37e0b`), the cont list (`949c9151`) and this log
  (lines 1-24, `093ea4a7`).
- 36 staged files, each cmp-equal; `staged-sha256.txt` `1fa1ba83`. `--no-push` rc 0 "hygiene OK" (actions
  L9551-L9553; `hygiene-no-push-2.txt` `56fdd50e`).
- ls-remote before: backup `70a532a4`, as expected.
- `backup-v13.sh <message>` (pair L9554-L9555, msgcheck L9556) rc 0: backup commit
  `01cd84e107bcd1defebf293986115c96799d6f57`, tree `328e21d6`, parents `70a532a4` and `f711a2b0` (R3).
- It was pushed `70a532a4..01cd84e1`, a fast-forward. ls-remote after equals it; main `18345e2b`; 0 refs naming sjl-15.
- Tree: 36 files, all under `sjl155-backup/`, 0 wf-output, each blob equal to staged-sha256.txt. The raw message is
  cmp-equal to backup-message.txt.
- (`b1/notes/RB-12-backup/backup-push.txt` `e20eb865`, `backup-push-stderr.txt` `2eea7d06`.)
- backup-v13.sh appended its line to `b1/notes/plan.md`, now `f249b695`.
- The staging folder was removed.
- Close batch 14:00:07Z, 6 files: the push records and the in-stage running-stages copy
  `b1/r3/read/RB-12-running-stages-6d7d0837.txt`. Cont list OK `cb62b204` (1183); HASHCHECK 6 of 6 (actions
  L9557-L9581).
- running-stages: `none 2026-12-15T14:00:07Z` (`109b036f`).

## 8. Final state (log line 29) and slips

**Final state.** main `18345e2b`, porcelain 0. Worktree on sjl-15-5 = R3 `f711a2b0`, status 0, never pushed.
Broiler.VM `731c0afc`, porcelain 0. gated.txt `none 2026-12-15T13:11:49Z`; running-stages
`none 2026-12-15T14:00:07Z`; live empty. Cont list `cb62b204f90084e6f7f95664395cc7848231b3e5f3428489a81eea4c88c35650`
(1183). No dotnet, node or v13 process. Bundle `3c1a6966` is the only file in b1/bundle. Backup branch `01cd84e1`.
actions-v13.log L9381-L9586: 160 V13CHECK, 42 HASHCHECK, 4 DEPARTURE, 0 FAIL/REFUSED.

**Slips (each recorded by `lib dep` when it was seen; none changed a listed file, R3 or the backup):**

1. actions L9383 (13:48:06Z): three read-only calls made before the log existed held a stray `2>&1`.
2. actions L9391 (13:48:48Z): one read-only `ls -d ... 2>&1 | head`.
3. actions L9483 (13:55:23Z): the first write of `readonly-checks-r3.txt` ended with a leftover read-only line holding a
   process substitution and `2>/dev/null`, which echoed "placeholder-skip" into the unlisted file. The file was
   rewritten whole by pipes before it was listed (log line 16).
4. actions L9522 (13:57:03Z): the first staging call compared lists with a process substitution (read-only). In the
   same call, cp refused its first copy because the target folder was absent; the fallback made the folder. The
   comparison was retaken by pipes (log line 19).

**Refused write attempts, logged when they happened:** two source builds refused on their own assertions and wrote
nothing (log lines 8-9). The fast-forward prediction's count slip was corrected before the event (log line 21).

## 9. Points for the session (none a stop; none owner-reserved)

- **SI-1 (records reading, OP-5 as ruled):** the amendment's and brief's anchor "DirectEvalSupport.cs L467-470 at
  541ebb42" is R2's line number. At 541ebb42 the text is L589-L592 (in `TryGetNestedDirectEvalText`, L574). R3's note
  cites lines 589 to 592.
- **SI-2 (OP-1 under 130a):** `docs_hops WT R3 541ebb42 3c` gives rc 1 (`b1/r3/docs-hops-r3.txt`). 3c's gated steps
  over R3 are refused until v13 fix 10 is made and listed. That stage is next.
- **SI-3 (first batch):** `rb12-wf-output-paper.md` `bba692b1` was cont-listed (out of backups), as RB-7's fixer listed
  rb7-wf-output-paper.md. A dated copy of actions-v13.log at `a097f915` (its first 9380 lines) was listed and backed up,
  per rb11 next_facts.
- **SI-4 (form):** R3's README section was re-wrapped greedily at 120 columns with code spans kept whole. The paper
  check's own draft wrap differs in line breaks only; joined, the text is equal. The corrected paragraphs of R2's note
  equal the paper check's exact lines.
- **SI-5 (slips):** the four DEPARTUREs of section 8, for the session's acceptance as late departures. None needs a
  retake.
- Carry-forwards: only 7's parameterBindings part is discharged (OP-9). All others stay open as the paper check's 1(c)
  lists.

## 10. Figures

| Figure | Value | Backed by |
| --- | --- | --- |
| R3 | `f711a2b02da8036ccb28cb61110dc5f4b7db6e76`, tree `31d91a0c...`, parent `541ebb42...` | `b1/r3/mk-tree-r3.txt`, `r3-id.txt`, `readonly-checks-r3.txt` |
| README source | `d3b316e3...`, 1640 lines | `b1/r3/src-sums.txt`, `source-checks-r3.txt` |
| public-api source | `d1dde427...`, 940 lines | `b1/r3/src-sums.txt`, `source-checks-r3.txt` |
| message | `82e026c7...`, 15 lines | `b1/r3/message-r3.txt`, `msgcheck-r3.txt` |
| guards | pathguard, msgcheck, greps rc 0; freeze_at rc 0 | `b1/r3/{pathguard,msgcheck,greps,freeze}-r3.txt` |
| docs_hops 3c | rc 1 (evidence, 130a) | `b1/r3/docs-hops-r3.txt` |
| bundle | `3c1a6966...`, 498032806 bytes, head f711a2b0 | `b1/r3/ff-bundle-r3.txt` |
| backup | `01cd84e107bcd1defebf293986115c96799d6f57`, ff from `70a532a4`, 36 files | `b1/notes/RB-12-backup/backup-push.txt`, `staged-sha256.txt` |
| cont list | `cb62b204...`, 1183 entries | close batch, log line 27 |
| running-stages | `none 2026-12-15T14:00:07Z` (`109b036f`) | log line 28 |
| NEXT_Q | none pending; next new number Q-155-95 | records L1112 |

## 11. Review fixer (appended 2026-12-15; log lines 31-50)

Three review lenses read RB-12: r3-content (2 should-fix, 1 nit), procedure (1 should-fix, 3 nits),
records-and-hygiene (none). Each finding was checked against the files, git at 541ebb42 and f711a2b0, and the
implementer transcript, read only. **R3 `f711a2b0` stands as made and is not amended**; no run, build, commit or branch
change; no output or hash changed. Sections 0-10 above are not rewritten; this section corrects them.

| Finding | Checked | Record | Session item |
| --- | --- | --- | --- |
| r3-content should-fix 1: "A gap read again" (README L1613-L1623) says the list holds `arguments` only when a non-arrow body hoists or declares it; `CreateFunction.cs` L967-L969 add every parameter name first, so a parameter named `arguments` (arrows too) is in the list | holds (the paper check's 1(c) reading was right; its 1(a) draft and CI-26 carry the omission; no figure depends on it: the list is read only for `eval`) | log lines 34, 42 | SI-1 |
| r3-content should-fix 2: "The texts behind it" (L1625-L1629) leaves out `b1/c3b-g/q-155-86-correction-2026-12-15.md` (`20891d0a`), which supersedes the amendment's section 9 | holds; the text is cont-listed and on the backup branch at `6bab3700` | log lines 35, 42 | SI-2 |
| r3-content nit: "What 3b takes" (L1567-L1585) gives three host argument names of eight and no `arguments` exception | holds as wording; faithful to 3b's message | log lines 36, 43 | SI-3 |
| procedure should-fix: DEPARTURE L9383 says three calls and "about 13:47Z"; L9391 "about 13:48:2xZ" | holds: two calls, 13:45:32Z and 13:45:57Z; the third call was at 13:48:17Z | log line 37 | SI-4 |
| procedure nit 2: log lines 13-14 name five checks for four actions lines; one lib check fewer before `clean-env` than R2's chain | holds; late DEPARTURE actions L9596-L9598 | log line 38 | SI-4 |
| procedure nit 3: records `1b0a3952` against the brief's `1c7514c4` not read as a change | holds; `head -n 1110` = `1c7514c4` | log line 39 | none |
| procedure nit 4: absence statements do not name their reads | holds as form; the reads exist and are named | log line 40 | SI-4 |

**Corrections to the sections above.**

- Section 3: the note's "A gap read again" omits the parameter-name case (SI-1), and "The texts behind it" omits the
  Q-155-86 correction (SI-2). The claim "names only verified code members (OP-6)" stands; two wordings in "What 3b
  takes" are narrower than the code (SI-3).
- Section 4: the table row "lib, lib, lib, mk-tree (actions L9469-L9472)" is right; log lines 13-14 are corrected.
  The chain has one lib check fewer before `clean-env` than R2's chain.
- Section 8, slips 1 and 2: slip 1 reads "two read-only calls (13:45:32Z, 13:45:57Z) held a stray `2>&1`". The second
  call also held a plain `tail` of a wrong path. Slip 2's call was at 13:48:17Z.
- Section 8, final state: the absences are backed by implementer call 91 at 14:00:28Z (`ls -A`, `find -newermt`) and
  by `ff-bundle-r3.txt`'s last line (log line 40).

**Departures recorded late by `lib dep`** (each after its pair lib+lib):

- actions L9590-L9592: the fixer's own read-only `2>&1`, at 14:10:40Z.
- actions L9593-L9595: the reviewers' self-reported read-only stray forms.
- actions L9596-L9598: R3's mk-tree chain form.

The fixer also typed one running-stages stamp (log line 41).

**Session items** (log lines 45-50; recommendation first, the alternative not taken after it):

- **SI-1.** Recommended: a records reading now. The next records commit then makes a quoted in-place correction:
  "holds `arguments` only when a parameter is so named or a non-arrow function's body hoists or lexically declares that
  name, never for the function's own `arguments` object". Under 130a, 3c may stand over only the one docs-only commit
  R3, so that records commit is the one after 3c. Not taken: a records reading only.
- **SI-2.** Recommended: rule the Q-155-86 correction one of 3b's texts, and correct the note in place in the same
  records commit: "... with corrections 1 to 4 and the dated correction of 2026-12-15 to its draft of Q-155-86 ...".
  Not taken: a records-only ruling that it is a question draft, superseded by 129a.
- **SI-3.** Recommended: no change now, with the later wordings given in log line 48. Not taken: an in-place correction
  now.
- **SI-4.** Recommended: accept every slip and form as a late departure, with no retake. Later briefs: a DEPARTURE
  gives exact times; an absence names its read; a changed record is a READING; the next R-route stage copies R2's
  chain exactly. Not taken: rule the chain form no departure.

**No owner question.** NEXT_Q: none pending. The next new number is Q-155-95, because the brief's "Q-155-94" was spent
by 130a. Q-155-78, -81 and -84 stay drafted and unasked.

The closing backup and final state follow in log lines 51 onward.
