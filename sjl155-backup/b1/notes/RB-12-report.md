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

## 7. The push

(Written after the push.)
