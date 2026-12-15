# SJL-15.5 B-1 redo, stage RB-7 (B1_STAGE=RB-7): R2, the docs-only records commit over commit 3a

Implementer's report, 2026-12-15 (stage 01:3xZ-). Every figure below is backed by a file named beside it; paths are
relative to `sjl-rest2/s155/` unless absolute. The stage log is `b1/notes/RB-7-actions.log` (cited as "log line N").

## 0. Result

- **No stop.** No check failed. Main was read unmoved on the remote at every read (`18345e2b`). No owner question is
  needed; **NEXT_Q stays Q-155-86** (Q-155-78, -81 and -84 drafted, unasked).
- **R2 is made** over commit 3a, index-free: `524251153003ded79b3bb84b2d83f20ff719e410`, tree
  `a6b0641b3c33b40f2826bbcd6310598ed122a9c3`, one parent `5f29310febd6af69c74d0ea2c8cd5879475a066f` (commit 3a), 2 docs
  paths (2 M) (`b1/r2/mk-tree-r2.txt`, `b1/r2/readonly-checks-r2.txt`, `b1/r2/r2-id.txt`).
- **sjl-15-5 fast-forwarded** from `5f29310f` to R2 by hand (`b1/r2/ff-bundle-r2.txt`); bundle
  `b1/bundle/sjl-15-5.bundle` `41b4f242c5c36161974ee14e9cdd1d33d827bdea85e68e4b046238079af3a1b4` (498016033 bytes, head
  `52425115`).
- **3b's docs-only guard passes over R2** with no v13 change: `docs_hops $WT 52425115 5f29310f 3b` rc 0, one hop
  (`b1/r2/docs-hops-r2.txt`).
- **Backup push**: section 7.
- sjl-15-5 is not pushed; no PR; no CI; no fetch of any kind (ls-remote only); no dotnet, node, build or launch; no
  gated step.

## 1. Re-entry (log line 2)

v13 list `4fc1838b` = B1_LIST_SHA256, `sha256sum -c` OK (26); v13 MANIFEST `193e2cba` -c OK (44); cont-check OK
`e947024c` (721) after lib, lib (actions-v13.log L6655-L6656); live empty (lib, procs-v13.py, lib; L6657-L6659);
gated.txt `none 2026-12-15T00:53:46Z` (launch-events.log L227 `exit c3a-r-e-class-neg rc=0`); running-stages
`none 2026-12-15T01:14:39Z` (0b2b74c5); worktree `/home/user/js-sjl155` on `refs/heads/sjl-15-5` at `5f29310f` (tree
`f469f444`, parent R1 `c1874347`), `status --porcelain --ignored` 0 lines, stash 0; broiler.js main `18345e2b`,
porcelain 0; Broiler.VM `731c0afc`, porcelain 0; no dotnet/node/v13 process; build tree, suite and staging absent;
bundle `ab6e1502` (head 5f29310f); `git ls-remote` (01:36:12Z): backup `04e34907` (present locally), main `18345e2b`,
no `sjl-15*` ref.

## 2. S-7 and the first cont batch (log lines 3-4)

- At 01:36:31Z the running-stages state as found (`0b2b74c5`), `sjl-rest2/plan.md` (`0deb4d25`, 81 lines), the records
  file (`1b679ec3`, 1079 lines, through ruling (lvii)) and `b1/notes/plan.md` (`56a423a2`; listed by a dated copy only,
  (lvi) SI-4) were copied by `cp -p` into the stage's read folder `b1/r2/read/` as `RB-7-running-stages-0b2b74c5.txt`,
  `RB-7-plan-0deb4d25.md`, `RB-7-records-1b679ec3.md`, `RB-7-notes-plan-56a423a2.md`, mode 0444 ((xlviii)(7)).
- First batch `2026-12-15T01:36:44Z` (8 files): `RB-6e-actions.log` f8dad20a (78 lines), `RB-6e-report.md` dee66947
  (375 lines), the four copies, `s155/rb6e-wf-output.md` 3aa2db76 (cont-listed, out of backups), `b1/r2/paper-check-rb7.md`
  220a6b95. Cont list after: `4865532e` (729); HASHCHECK 8 of 8 (L6660-L6690).
- running-stages.txt then rewritten in place (first column RB-7; log line 4).

## 3. R2's contents (log lines 5-6, 15; `b1/r2/source-checks-r2.txt` 1eff273a)

Sources: `b1/r2/read/README-sjl-15-001-5f29310f.md` (blob `98d36765`, sha256 `237bec90` = R1's source, 1509 lines) and
`b1/r2/read/public-api-5f29310f.md` (blob `339d8800`, sha256 `389d3f69` = R1's source, 926 lines), both 0444, LF, no
CR. Written by `python3 -I` from stdin (no script file), outputs only under `b1/r2/src/`:

| Path | SHA-256 | Lines | What changes (ruling) |
|---|---|---|---|
| `docs/evidence/sjl-15-001/README.md` | `2d7c352b381d3bf240cab42ff1d6168f43ddd1d9bd06f881f306bcab4f0d50f4` | 1554 | L1508 split at ", and" (SI-7, OP-3); a blank line and the 44-line note "SJL-15.5's commit 3a: its cut-over record (noted 2026-12-15)" appended (OP-1, OP-2) |
| `docs/public-api.md` | `1f2e6ec3ed9d73ee2b493650d618f4c8a082bbd98030e5fadc7bdc441d5018fb` | 934 | a new 6-line section "Public API changes, 2026-12-15 (commit 3a's compiler scope members, ...)" with one row (OP-5), then the 2026-12-14 section moved ahead of the 2026-11-19 section, its row's "(above)" read "(below)", with one italic "*(Moved 2026-12-15, ...)*" line (SI-8, OP-4) |

- **The note** is the paper check's 1(a) draft (its L86-129), cmp-equal after its two-space indent and its two dagger
  marks are removed. Read against its sources before listing: the 59b Chosen text (README L1392), the old SI-7 sentence
  (L1506-1508 joined), 87a (records L924), 74a (L112) and reading (s) (the merged 12-06 file) are each found once in the
  note, whitespace-joined; 125a's "23 toward, 6 away" and "the first admission of known wrong answers" (L1070) and 77a's
  engine-fix clause (L164) hold in the records; the anchor `DeclarationsWalk.cs` L910 (private `AnnexBVarScope` in the
  internal class at L106; blob `534b6809` at 159fd811, 18345e2b and 5f29310f) and the compiler's walk
  `ArgumentsAliasVarScopeOf` (FastCompiler.Resolutions.cs L226-241; ParentOf, Scope.Kind; its caller's ScopeOf, all
  public) hold; the 3a texts the note names are on the backup branch (blobs equal to the local files: design-3a in
  59095ece and 630156b5, 117a/first amendment/expected file in e06bc2e1, 123a/124a/SI-2/corrections in 6df6f7ce, 125a and
  correction-1 in 9727a811). greps-v13.sh's literal label pattern and `\.cs:[0-9]`: 0 hits on the added lines.
- **The row** is the paper check's L210 draft, read against `FastFunctionScope.cs` L1075-1133 at 5f29310f: L1079
  `public VariableScope CreatedArguments { get; private set; }`, L1114 `public VariableScope
  CreateCreatedArguments(BParameterExpression outerVariable, bool outerIsGlobal)`, L1053 `CreateEvalShadow` public, L132
  `public class FastFunctionScope`; `git grep` at 5f29310f finds both only in `Scope/FastFunctionScope.cs` and
  `Syntax/FastCompiler.Resolutions.cs`. It holds. The section has the heading, the 12-14 table's header and the row, no
  intro paragraph (the paper check drafted none).
- **public-api checks:** headings L102 2026-12-15, L108 2026-12-14, L121 2026-11-19, L174 2026-11-17; the read copy
  without L155-165 equals the source without L102-120; the moved block equals old L155-164 but for "(above)"->"(below)".
- **No 3a dated text filed** (OP-7): R2 changes 2 paths. Carry-forwards 7 (parameterBindings part), 10, 13 and 18 (R2
  parts), 29 and 35 stay open (OP-8); R2 carries none of them.
- **Lists:** `b1/r2/paths.txt` a4a331ef (2), `deleted.txt` e3b0c442 (empty), `src-sums.txt` 31b5508f (-c 2 OK).
- **Message** `b1/r2/message-r2.txt` b8c9784c (16 lines, LF, max 89 columns; OP-6): lines 1-7 byte-equal to the paper
  check's section 2 draft (L270-276); lines 3-13, whitespace-joined, equal the draft L272-280 with the OP-5 sentence
  "docs/public-api.md gains a row for the two public members commit 3a adds to the compiler's FastFunctionScope."
  inserted before "Two passages" (re-wrapped from there); then a blank line and `trailers.txt` by `cat` (cmp-equal).
- Listed in batch `2026-12-15T01:39:49Z` (9 files; cont list `3cdff44b`, 738; log line 7).

## 4. R2 made and checked (log lines 8-11)

Each v13 call after its pair (B1_LIST_SHA256 exported, GIT_INDEX_FILE unset); a PREDICTION line (log line 8,
01:40:00Z) before them.

| Check | Result | File |
|---|---|---|
| ls-remote main just before | `18345e2b` (01:40:08Z) | log line 9 |
| `mk-tree-v13.py --parent 5f29310f` (src -c 2 OK; lib, lib, lib, mk-tree, lib at L6725-L6729; then `clean-env - python3 -I`) | rc 0, `2 OK` (stderr, to the screen), R2 `52425115`, tree `a6b0641b`; one parent; message cmp-equal; HEAD unmoved, 0 lines | `b1/r2/mk-tree-r2.txt` a4a2a844 |
| `pathguard-v13.sh $WT 5f29310f 52425115 ... --folder docs/ --allow-prefix docs/` (L6730-L6731) | rc 0, `2 changed, 2 declared (incl. 0 deleted)` | `pathguard-r2.txt` cb67219b |
| `msgcheck-v13.sh message-r2.txt` (L6732-L6733) | rc 0, (1)-(5) OK, INFO labels none | `msgcheck-r2.txt` 62b9508b |
| `greps-v13.sh $WT 5f29310f 52425115` (L6734-L6735) | rc 0, all five none (as predicted; R1's was rc 1) | `greps-r2.txt` 15eb4bd2 |
| `freeze_at $WT 52425115 R2` (lib twice, L6736-L6737) | rc 0, frozen OK x5 (12-08 required), frontend freeze OK | `freeze-r2.txt` d225ccaf |
| read-only: outside docs vs 3a; STEP_INPUT_PATHS; name-status; blob sums; README diff | rc 0; four step inputs unchanged; 2 M as declared; both blobs at src sums; README against 3a: `1508c1508`, `1509a1510,1554` (hunks `@@ -1508 +1508 @@`, `@@ -1509,0 +1510,45 @@`) | `readonly-checks-r2.txt` 31156890 |
| `docs_hops $WT 52425115 5f29310f 3b` (lib twice, L6738-L6739) | rc 0: `hop 52425115... docs-only (parent 5f29310f...)` | `docs-hops-r2.txt` 1a3d8140 |

`r2-id.txt` `R2 TAB 52425115...` 26fe42f8 (a record only). No gated step and no label map for R2; 3b's `A3_PREV` stays
`b1/c3a-r` (commit-id 5f29310f; label map c9f5ff20, c -> c-35c). Listed in batch `2026-12-15T01:41:15Z` (8 files;
cont list `d5296f3e`, 746). Step-file names ((liv) SI-3): R2 carries no step file; nothing to compare.

## 5. Fast-forward and bundle (log lines 13-14)

Prediction at 01:42:10Z. `git -C /home/user/js-sjl155 merge --ff-only 52425115` rc 0 (`Updating 5f29310f..52425115
Fast-forward`, 2 files, 65 insertions, 12 deletions; R2's two docs files written into the worktree, as ruled); HEAD =
sjl-15-5 = `524251153003ded79b3bb84b2d83f20ff719e410`, status 0 lines. `git bundle create b1/bundle/sjl-15-5-r2.bundle
sjl-15-5` rc 0, `verify` okay (complete history), `mv -f` onto `b1/bundle/sjl-15-5.bundle` (OP-9; no `.new` file):
`41b4f242...`, 498016033 bytes, head `52425115`; the old bundle `ab6e1502` replaced. The docs bundle's `hashes.txt` not
updated (OP-10). Listed in batch `2026-12-15T01:42:49Z` with the backup's first records (cont list `20b0f91c`, 751).

## 6. Backup, first staging (log line 12)

Close order: lib, lib, HASHCHECK `trailers.txt` OK at 01:41:39Z (L6771-L6773), then `b1/notes/RB-7-backup/backup-message.txt`
e3c4a4f8 (21 lines; trailers by `cat`, cmp-equal). `files.txt` 7ea0339a (26 paths, no rename, no wf-output); staged by
`cp -p --parents` into `s155/sjl155-backup` (absent before), each cmp-equal; `staged-sha256-1.txt` 62767a43;
`backup-v13.sh --no-push` rc 0 "hygiene OK" (`hygiene-no-push-1.txt` dd854d45).

## 7. The push

(completed after the push)
