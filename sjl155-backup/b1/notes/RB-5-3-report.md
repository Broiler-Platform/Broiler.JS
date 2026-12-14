# SJL-15.5 B-1 redo, stage RB-5-3 (B1_STAGE=RB-5): the merge of main after commit 2, and R1, the records commit

Implementer's report, 2026-12-14 (stage 12:12:03Z-). Every figure below is backed by a file named beside it; paths are
relative to `sjl-rest2/s155/` unless absolute. The stage log is `b1/notes/RB-5-3-actions.log`.

## 0. Result

- **No stop.** Main unmoved at every read (local and `git ls-remote`: `18345e2b`). Q-155-74 not needed; **NEXT_Q stays
  Q-155-74**.
- **The merge is made** by `merge-v13.sh` (answer 97a; spec 5.8): `09a1ed65847d0083a66f70ce0f004bca5bde78b1`, parents
  commit 2 `5999dca4` and main `18345e2b`, tree `47ed6320`, docs only, no gated step (`b1/merge/merge.txt` ac9dfde1,
  `merge-id.txt` d25d3e75).
- **First backup push** (after the merge): `9492a06e4082e158918da66bab70ba853761c032`, a fast-forward from `40c1d37b`
  (`b1/notes/RB-5-3-backup-merge/backup-push.txt` acbe1911).
- **R1 is made** over the merge, index-free: `c18743475f697970f1c541e594e15f14213eb58b`, tree `c7ad3fc6`, parent
  `09a1ed65`, 7 docs paths (5 A, 2 M) (`b1/r1/mk-tree-r1.txt` a8f18122, `readonly-checks-r1.txt` 785d028e).
  `sjl-15-5` fast-forwarded to it (`b1/r1/ff-bundle-r1.txt` 9fc2372c); bundle `5312a254`.
- **Second backup push** (after R1): section 6.
- sjl-15-5 is not pushed; no PR; no CI; no fetch of any kind; no dotnet; no launch.

## 1. Re-entry (log line 2)

v13 list `424423fb` = B1_LIST_SHA256, `sha256sum -c` OK (26); cont-check OK `0f3d4922` (376) after lib, lib; live empty
(lib, procs-v13.py, lib); gated.txt `none 2026-12-14T11:41:07Z`; worktree on `sjl-15-5` at `5999dca4` (parent
`153e42e8`), `status --porcelain --ignored` 0 lines; broiler.js HEAD = main = origin/main = `18345e2b`, porcelain 0;
Broiler.VM `731c0afc`, porcelain 0; no dotnet/node/v13 process; `git ls-remote` (12:12:27Z): main `18345e2b`, backup
branch `40c1d37b` (present locally); `pack-a57d9be0` in place ((xlvi)(1)).

## 2. S-7 and the first cont batch (log lines 3-5)

- `running-stages.txt` as found (`none 2026-12-14T11:44:56Z`, 4a22b98e) copied by `cp -p` to
  `b1/notes/RB-5-3-running-stages-4a22b98e.txt` and listed in the first batch, then rewritten (first column RB-5, text
  naming RB-5-3; af008c08).
- First batch `2026-12-14T12:13:19Z` (8 files): `RB-5-2c-actions.log` 5b5c014a, `RB-5-2c-report.md` 2ad6e60d,
  `RB-5-3-plan-aeed3673.md` (copy of `sjl-rest2/plan.md`), the running-stages copy, `RB-5-3-records-b7dfac5c.md` (copy of
  the records file through ruling (xlvii), 1037 lines), `b1/merge/paper-check-rb5-3.md` f6305a13,
  `b1/merge/message-merge.txt` 88a08135 and its msgcheck output e1302130. Cont list after: `4605f939` (384).
- `message-merge.txt`: design-2.md L347-352 byte for byte (diff empty), then `trailers.txt`'s two lines (cmp equal);
  8 lines, LF. msgcheck rc 0.

## 3. The merge (log lines 6-9)

Ruling (xlvii)(6), RB-5-2c's form: `--no-push` hygiene on the first staging (10 files; `hygiene-no-push-1.txt` afdf42a9,
rc 0), then:

| Call | ls-remote main just before | Result |
|---|---|---|
| `merge-v13.sh b1/c2r b1/merge/message-merge.txt --plan --no-backup` (12:15:40Z) | `18345e2b` (12:15:40Z) | rc 0, `MERGE-PLAN OK 5518799b` (nothing moved; that object is dangling) |
| `merge-v13.sh b1/c2r b1/merge/message-merge.txt --no-backup` (12:15:56Z-12:16:27Z) | `18345e2b` (12:15:56Z) | rc 0, `MERGE OK`, merge `09a1ed65` |

Each call after its (xl) pair (lib, merge-v13.sh), B1_LIST_SHA256 exported, GIT_INDEX_FILE unset; the script took the
gate lock itself. Its checks, from `b1/merge/merge.txt`: commit 2 closed (label map) and the clean head; main =
`18345e2b`, merge base `783e5759`; main's change 258 paths (255 A, 3 M, 0 D), all under `docs/`
(`main-name-status.txt` bdd0307e, `merge-paths.txt` e6cbc19b 258 lines, `merge-deleted.txt` empty); tree `47ed6320` =
commit 2's root with main's `docs` (`c6f10e5d`), union checked (`merge-tree.txt` d508d8ca); msgcheck rc 0; parents in
order and message cmp-equal; pathguard `258 changed, 258 declared (incl. 0 deleted)`; the five frozen blobs OK (the
12-08 file `ba2023f7` required and present) and the Frontend freeze OK; `merge-id.txt` `merge TAB 09a1ed65...`;
`git merge --ff-only`; HEAD = `09a1ed65`; bundle remade and verified (`c61479bf`, then superseded by R1's);
`hashes.txt` 97689262 (9 files, -c OK). Read after: worktree 0 lines; outside `docs` equal to commit 2; `docs` equal
to main's.

Merge records listed in batch `2026-12-14T12:16:54Z` (11 files, with the merge backup's message, file list, first
sums and first hygiene output; cont list `e2fee722`, 395). `docs_hops $WT 09a1ed65 5999dca4 3a` rc 0 (one merge hop).

## 4. The merge's backup, the first push (log lines 10-12)

Staging completed with `files-2.txt` e1e5b3b0 (12 more: the seven merge records, the first sums and hygiene output,
the file list, the cont list `e2fee722` and the stage log as it stood); 22 files (`staged-sha256.txt` 9bc00972), each
cmp-equal to its source. The records file is staged as `records/common-rules-1118-reconstructed.md` (from its listed
copy `b1/notes/RB-5-3-records-b7dfac5c.md`), so that R1's README note can cite it by a path with no scratch label.
`--no-push` hygiene again rc 0 (`hygiene-no-push-2.txt` afdf42a9). ls-remote before: `40c1d37b`, present locally (so
`backup-v13.sh` L74 takes no fetch). `backup-v13.sh` rc 0 (12:17:29Z-12:17:32Z): backup commit
`9492a06e4082e158918da66bab70ba853761c032`, tree `8fc2ed2d`, parents `40c1d37b` and `09a1ed65`; pushed
`40c1d37b..9492a06e`, a fast-forward; ls-remote equal; 22 files, all under `sjl155-backup/`. Staging folder removed.

## 5. R1 (log lines 13-19)

**Sources** (`b1/r1/src/`, `src-sums.txt` 7ef6a5e4, -c OK; `paths.txt` 54e6259e, 7 paths; `deleted.txt` empty):

| Target | Source (logged path) | SHA-256 | Logged (cont batch) |
|---|---|---|---|
| `docs/evidence/sjl-15-001/dated-2026-12-11-window1-lost.md` | `b1/notes/dated/dated-2026-12-11-window1-lost.md` (cont L91) | `e2cfb0d2...` | 2026-12-11T15:15:24Z |
| `docs/evidence/sjl-15-001/dated-2026-12-11-commit1-stepc.md` | `b1/notes/dated/dated-2026-12-11-commit1-stepc.md` (L90) | `b97e8787...` | 2026-12-11T15:15:24Z |
| `docs/evidence/sjl-15-001/dated-2026-12-11-commit1-stepc.tsv` | `b1/notes/dated/stepc-admit-2026-12-11.tsv` (L89) | `2489a7e7...` | 2026-12-11T15:15:24Z |
| `docs/evidence/sjl-15-001/dated-2026-12-12-b1probes-reference.md` | `b1/notes/dated/dated-2026-12-12-b1probes-reference-r2.md` (L119) | `4ec37f47...` | 2026-12-12T10:00:39Z |
| `docs/evidence/sjl-15-001/dated-2026-12-12-b1probes-reference.tsv` | `b1/notes/dated/b1probe-ref-2026-12-12.tsv` (L116) | `adc48e87...` | 2026-12-12T09:25:29Z |
| `docs/evidence/sjl-15-001/README.md` | main's blob `4a121b92` (read copy `b1/r1/read/README-sjl-15-001-09a1ed65.md`, 1457 lines) plus the note | `237bec90...` | 1509 lines |
| `docs/public-api.md` | main's blob `bd1641e8` (read copy `b1/r1/read/public-api-09a1ed65.md`, 915 lines) plus the section | `389d3f69...` | 926 lines |

None of the five dated targets exists at the merge. All seven are LF with no CR.

**The public-api section** ((xlvii)(1)): 11 lines inserted after the W2 section's last paragraph, before the 2026-11-17
heading: heading "Public API changes, 2026-12-14 (direct eval's caller records, milestone SJL-15, work package
SJL-15.5, on branch `sjl-15-5`, not merged)", a 4-line intro, the W2 table's header, and one row worded from the paper
check's draft, read against `DirectEvalSupport.cs` L102-127 at `5999dca4`: L127's parameter list (the W2 overload's
with `string[] callerScopes, int inheritedContext` after `bool inDerivedConstructor` and before `bool tailCall =
false`), the L117-125 comment (bit 4 "described"; bits 0-3 InFunction, InMethod, InDerivedConstructor,
InClassFieldInitializer; null `callerScopes` "no caller's records"; the passed flags keep their run-time uses), L105 and
L115 forwarding with `callerScopes: null, inheritedContext: 0` ("not described"); the compiler's `GetMethod` in
`Expressions/FastCompiler.VisitCallExpression.cs` L16-19 selects the overload ending `string[], int, bool`. One change
from the draft, from that reading: "an indirect eval passes the empty list" is left out (`Execute` is the direct-eval
entry; the comment names the empty array as an indirect eval's list, which this call does not receive).

**The README note** ((xlvii)(2), (4)): a section after "SJL-15.5's records before its base", "SJL-15.5's redo after the
loss of 2026-12-10/11, and its records rebuilt (noted 2026-12-14)": the loss; the redo (87a, 92a, 97a); the records
rebuilt, cited by the merge's backup commit `9492a06e` as `sjl155-backup/records/common-rules-1118-reconstructed.md`
(`b7dfac5c...`); the later design texts named as kept on the backup branch; a table of the five filed texts (file,
SHA-256, logged UTC). main's 1457 lines are its byte prefix.

**R1's message** (`b1/r1/message-r1.txt` c30031b2, 15 lines): design-2.md L371-379 byte for byte, then the one added
sentence of (xlvii)(3) on three lines ("It also files the dated text of 2026-12-12 under answer 105a (two B-1 probes read
against the reference's answers) and its three-row list, byte-identical to the texts logged before the redo's commit
1."), then L380 (blank) and the two trailer lines; subject unchanged.

R1's inputs listed in batch `2026-12-14T12:20:40Z` (17 files, with the merge backup's close records; cont list
`7ca3acca`, 412).

**Made and checked** (12:20:58Z-12:21:21Z), each v13 call after its (xl) pair:

| Check | Result | File |
|---|---|---|
| ls-remote main just before | `18345e2b` (12:20:58Z) | log line 15 |
| `mk-tree-v13.py --parent 09a1ed65` (lib, lib, pair, lib, then `clean-env - python3 -I`; src -c 7 OK) | rc 0, `7 OK`, R1 `c1874347`, tree `c7ad3fc6`; one parent; message cmp-equal; HEAD unmoved | `mk-tree-r1.txt` a8f18122 |
| `pathguard-v13.sh $WT 09a1ed65 c1874347 ... --folder docs/ --allow-prefix docs/` | rc 0, `7 changed, 7 declared (incl. 0 deleted)` | `pathguard-r1.txt` 4e5bf35a |
| `msgcheck-v13.sh message-r1.txt` | rc 0, (1)-(5) OK, INFO labels none | `msgcheck-r1.txt` e1302130 |
| `greps-v13.sh $WT 09a1ed65 c1874347` | rc 1: `.cs:N` none; labels 6 hits, exactly the predicted ones (89a's text L29, L118, L121, L169; 105a's r2 L3, L67), all inside byte-identical texts; none in the note or the row; model identifiers none | `greps-r1.txt` 599641fe |
| `freeze_at $WT c1874347 R1` (lib twice) | rc 0, five frozen blobs OK (12-08 required), Frontend freeze OK | `freeze-r1.txt` 314e4283 |
| read-only: outside docs vs the merge; STEP_INPUT_PATHS; blob sums | rc 0; four step inputs unchanged; 5 A + 2 M as declared; 7 blobs at src sums; 5 filed texts at their logged sums | `readonly-checks-r1.txt` 785d028e |
| `docs_hops $WT c1874347 5999dca4 3a` (lib twice) | rc 0: R1 docs-only hop, merge hop | `docs-hops-r1.txt` 9e807886 |

Listed in batch `2026-12-14T12:21:45Z` (8 files with `r1-id.txt` dce60adc; cont list `111276dd`, 420).

**Fast-forward and bundle** ((xlvii)(5); `b1/r1/ff-bundle-r1.txt` 9fc2372c): R1 backup's first staging (27 files) and
`--no-push` hygiene rc 0 first (`b1/notes/RB-5-3-backup-r1/hygiene-no-push-1.txt`); then `git -C /home/user/js-sjl155
merge --ff-only c1874347` rc 0 (7 files, 697 insertions written into the worktree, as ruled); HEAD = sjl-15-5 =
`c18743475f697970f1c541e594e15f14213eb58b`, status 0 lines; `bundle create .new`, `verify` (okay, complete history),
`mv`: `b1/bundle/sjl-15-5.bundle` `5312a2549a1f93859d892fa8949d533217b9465f30b7b3c93a9697233a0a1d5f`, 497993705 bytes,
head `c1874347`. Listed in batch `2026-12-14T12:22:45Z` (cont list `3cffbccc`, 425).

## 6. R1's backup, the second push

(Written after the push; see below.)
