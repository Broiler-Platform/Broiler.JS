# SJL-15.5 B-1 redo, RB-5-3: paper check before the merge of main after commit 2 and R1 (answer 97a)

Written 2026-12-14 (about 12:05-12:40Z) by the stage's paper checker. Read only: no build, run, launch, commit, fetch,
dotnet or v13 script call; read-only git only (rev-parse, for-each-ref, verify-pack, show-index, cat-file, rev-list,
merge-base, diff, ls-tree, show, log, status) and one `git ls-remote origin` of the two refs below. Nothing written
but this file. Paths are relative to `sjl-rest2/` unless absolute.

**Result: stop_needed false.** Main has not moved (section 1). The merge's checks all hold on paper (section 2). R1's
contents and procedure are listed (sections 3, 4); the open points (section 5) are session points, none owner-reserved.

## 1. Main

| Read | Value |
|---|---|
| `/home/user/broiler.js` `refs/heads/main` | `18345e2b1dfc08a4d6ed91c8bd1c130a15fc783d` |
| `refs/remotes/origin/main` | `18345e2b1dfc08a4d6ed91c8bd1c130a15fc783d` |
| main checkout `HEAD` | `18345e2b...` |
| `git ls-remote origin refs/heads/main` (12:1xZ) | `18345e2b1dfc08a4d6ed91c8bd1c130a15fc783d` |
| `git ls-remote origin refs/heads/claude/busy-lamport-m3yprr-sjl155-backup` | `40c1d37b99a3846e56379b6e386caba382a62390` (as expected) |
| `FETCH_HEAD` | names `59095ece...` of the backup branch (an earlier stage's; not the 11:53Z dry run's) |

**The unreferenced pack** `pack-a57d9be0dccc0251ed5aca6c171851e342265b6b` (.pack 33426175 bytes, .idx, .rev, all
11:53Z): `git verify-pack -v` rc 0; 29098 objects: 3499 commits, 14346 trees, 11236 blobs, 17 tags. The 17 tags are the
old release tags `v0.1.0-preview.3` to `.10` and `ecmascript-v0.1.0-preview.1` to `.9`; the newest commit in the pack is
`9cdb2125` of 2026-11-04T14:47:13Z, older than `18345e2b` (2026-12-08). The local repository is shallow
(`.git/shallow`, 14 lines): the dry run's auto-followed tags brought history the shallow clone lacked. `git rev-list
--children` over all 3499 pack commits plus `18345e2b` gives `18345e2b` **no child**: no pack commit has main in its
ancestry. **Main is unmoved; the conditional "main moved" question (spec 5.8, QUESTIONS.md section 6) does not arise.
NEXT_Q stays Q-155-74.** The pack is left in place (ruling (xlvi)(1)).

Recommended guard: the stage takes `git ls-remote origin refs/heads/main` once immediately before `merge-v13.sh` (its
check 2 reads the local ref only, which no fetch may move) and once before R1; any value but `18345e2b...` stops with
the conditional question (draft in the return's owner-question field).

## 2. Merge readiness: merge-v13.sh's checks against the current state

`merge-v13.sh` (157 lines; v13 list 424423fb; self-test section 19 at 4cd63848, 713/0, all 19a-19p PASS). Call form
(v13 README L324-326): `merge-v13.sh <abs>/s155/b1/c2r <abs>/s155/b1/merge/message-merge.txt` first with `--plan`.

| # | Check (script lines) | Current state | On paper |
|---|---|---|---|
| pre | `MERGE_RULE=after-commit-2`, `WORK_BASE`=`REF_BASE`=`783e5759` (L56-57) | config-v13.sh L62-72 | OK |
| pre | `GIT_INDEX_FILE` unset; `B1_LIST_SHA256` exported (L49, L58) | the stage must export it | to do |
| pre | confine `$MERGE_DIR`=`s155/b1/merge` (L48) | under `CONFINE_ROOTS` `$S/b1` | OK |
| pre | between runs: `gate.lock` flock -n, `gated.txt` none, `live()` empty (L60-65) | gated.txt `none 2026-12-14T11:41:07Z` | OK (re-read at the call) |
| 1 | `b1/c2r/commit-id.txt` HASHCHECK, one line, id 2, 40-hex (L85-90) | `2 TAB 5999dca4...`, a7918f7c, cont L395 | OK |
| 1 | `label-map.txt` at `label-map.sha256` and HASHCHECK (L91-92) | ec12c563 (sha256sum -c OK), cont L400-401 | OK |
| 1 | worktree on `sjl-15-5`, HEAD = C2, `status --porcelain --ignored` empty (L93-95) | sjl-15-5 at `5999dca4`, 0 lines | OK |
| 2 | local `refs/heads/main` = `MERGE_MAIN` (L99-100) | `18345e2b` | OK |
| 2 | merge-base(C2, main) = `783e5759`; main not in C2 (L101-102) | `783e5759`; is-ancestor rc 1 | OK |
| 3 | `git diff --quiet 783e5759 18345e2b -- . ':(exclude)docs'` (L107) | rc 0 | OK |
| 3 | root entries but `docs` equal (L108) | equal | OK |
| 3 | `C2:docs` = `783e5759:docs` (L109-112) | both `9adc156f`; main's `c6f10e5d` | OK |
| 3 | main's name-status (L113-116) | 258: 255 A, 3 M (`docs/evidence/sjl-15-001/README.md`, `docs/roadmap/SharedLibraries.md`, `docs/roadmap/SharedLibraries.status.md`), 0 D; `merge-deleted.txt` empty | OK |
| 4 | tree = C2's root with main's `docs` (mktree), union checks (L119-124) | C2 vs 783e5759: 27 paths, none under docs/ | OK |
| 5 | msgcheck on the message (L129) | message file not yet written | to write |
| 6 | `commit-tree <tree> -p C2 -p 18345e2b -F msg`; parents, tree, message cmp (L132-138) | | OK by construction |
| 7 | pathguard C2..merge, 258 declared, 0 deleted, `--folder docs/ --allow-prefix docs/` (L141) | | OK |
| 7 | `freeze_at` at the merge (L142): five frozen blobs, the 12-08 file required | all five at their blobs in the union tree (docs ones from main, the workflow file from C2); Frontend `git diff --quiet 159fd811 5999dca4 -- 'Broiler.ECMAScript/Broiler.ECMAScript.Frontend*'` rc 0 | OK |
| 8 | unless `--no-backup`: `b1/merge/backup-message.txt` and `backup-v13.sh --no-push` (L146-149) | staging `$S/sjl155-backup` absent now | to write (or `--no-backup`, 5.4) |
| 10 | `merge-id.txt`, `git -C $WT merge --ff-only`, HEAD, bundle `.new` then mv and verify, backup, `hashes.txt` of `b1/merge` last (L152-157, L67-76) | bundle 497799689 bytes; 49080 MiB free | OK |

The step-input guard for 3a (`docs_hops`, lib L287-321): none of main's 258 paths lies under `STEP_INPUT_PATHS`
(`sjl-12-001/tools/parse-corpus`, `sjl-15-001/probes`, `sjl-15-001/corrections`, `inputs/closure-suites.txt`); the
merge hop reads `b1/merge/merge-id.txt` at HASHCHECK.

**What the stage must write or list first (before the merge):**
1. S-7: copy `running-stages.txt` as found (`none 2026-12-14T11:44:56Z`, 4a22b98e) to
   `b1/notes/RB-5-3-running-stages-4a22b98e.txt`, list it, then rewrite with first column `RB-5`, text naming RB-5-3.
2. The first cont batch ((xlvi)(3)): `b1/notes/RB-5-2c-actions.log` 5b5c014a (56 lines) and
   `b1/notes/RB-5-2c-report.md` 2ad6e60d (both unlisted now: 0 cont hits); this paper check; the cont list is 0f3d4922
   (376) now.
3. `b1/merge/message-merge.txt`: design-2.md L347-352 byte for byte (subject `SJL-15: merge main (B-0's records) into
   SJL-15.5's branch after commit 2`, a blank line, the three body lines, a blank line), then the two lines of
   `b1/notes/trailers.txt` 46abfaae; LF; 8 lines. No `b1/`, scratch path, `.cs:N` or model token in L347-351 (read).
   Listed before the call. It matches `BACKUP_MSG_RE`, so its trailer lines are exempt in a later backup.
4. If the merge takes its own backup (README L325): `b1/merge/backup-message.txt` and the staged `$S/sjl155-backup`
   with `backup-v13.sh --no-push` passing first; else `--no-backup` and a separate push (5.4).
5. After the merge: list `merge-id.txt` (and `merge.txt`, `merge-tree.txt`, `main-name-status.txt`, `merge-paths.txt`,
   `merge-deleted.txt`, `hashes.txt`) before R1 and before any later gated step. No label map: the merge takes no step.

Note: `hash_folder` of `b1/merge` (L75) also sums this file and any `b1/merge/read` copies; harmless, recorded.
Note: `--plan` makes a dangling merge object; the real call makes its own (a new committer second gives a new id).

## 3. R1's contents (design-2.md 3.0, 047d7d8d, MANIFEST OK)

| Item | Source | Target | Check |
|---|---|---|---|
| 89a's dated text | `s155/rb2a/dated-2026-12-11-window1-lost.md` = `s155/b1/notes/dated/dated-2026-12-11-window1-lost.md` | `docs/evidence/sjl-15-001/dated-2026-12-11-window1-lost.md` (the name it carries, its L85) | SHA-256 `e2cfb0d2714146fbc58a8b5d033cd5e5a0ca10e743c033df8010530c42f121b7` |
| 93a's dated text | `s155/rb2a/dated-2026-12-11-commit1-stepc/dated-2026-12-11-commit1-stepc.md` (= b1/notes/dated copy) | `docs/evidence/sjl-15-001/dated-2026-12-11-commit1-stepc.md` (its L91) | `b97e8787577c542fbdabee58ce09f085b64a2e268a447456cf08dfa36518759b` |
| 93a's one-row list | `.../dated-2026-12-11-commit1-stepc.tsv` = `b1/notes/dated/stepc-admit-2026-12-11.tsv` | `docs/evidence/sjl-15-001/dated-2026-12-11-commit1-stepc.tsv` (the text's L92) | `2489a7e7acdbe44d8f1e3751f140261dfd0d4cde924e3697281718896b4b673d` |
| reading (p)'s row | to be drafted (no draft exists; 5.1) | `docs/public-api.md` | listed before mk-tree |
| README note | to be drafted (5.2) | `docs/evidence/sjl-15-001/README.md` (main's version, 1457 lines, LF) | listed before mk-tree |

**The log the byte-identity check reads:** the cont list `s155/b1/scripts/scripts-sha256-cont.txt` L89-91 under
`# batch 2026-12-11T15:15:24Z RB-4's inputs before its first HELD (89a, 93a, ...)`, and their HASHCHECK OK lines at
2026-12-11T15:15:33Z in `s155/b1/notes/actions-v13.log` L90-92. The reference runs started later (smoke-2 21:12:44Z,
ref-a 21:15:09Z, `RB-4-actions.log` L16, L24); records line 957 (15:28:40Z) names the same three sums. The files hash
to those sums today (also `rb2a/MANIFEST.sha256` and `SHA256SUMS`). None of the five targets exists at `18345e2b`. All
are LF, no CR. The check at R1: `git cat-file blob <R1>:<target> | sha256sum` equal to the logged sum for each.

Reading (p) (design-1-1c L94, merged 12-05 L52): "the owed `docs/public-api.md` row for the
`DirectEvalSupport.Execute(..., string[] callerScopes, ...)` overload goes in A-3's records commit". The precedent,
`docs/public-api.md:124` at main, in "Public API changes, 2026-11-19 (window W2 ...)": `` | `DirectEvalSupport.Execute(...)`,
a new overload whose parameters are the existing one's with `bool inDerivedConstructor` before `tailCall`, none optional
but `tailCall` | `Compiler` | added | The compiler emits it: ... The existing overload is kept unchanged and forwards ... | ``.
At `5999dca4` the overload is `DirectEvalSupport.cs` L127 (`..., bool inDerivedConstructor, string[] callerScopes, int
inheritedContext, bool tailCall = false`); L105 and L115 forward with `callerScopes: null, inheritedContext: 0`. No other
public member changed in commits 1 to 2 (`SyntaxValidation`, `CompileDirectEvalCodeAt`, the new types are internal or
private; `FastParser.ParseProgram` keeps its signature).

## 4. R1's procedure (no v13 script makes it; spec 5.8 leaves it to the design and this brief; no gated step)

Over the merge, after the merge's backup, between runs:
1. Write `b1/r1/src/<target paths>` (the three dated files by `cp` from the sources above; `public-api.md` and
   `README.md` as main's blobs, copied first to `b1/r1/read/`, plus the listed row and note), `b1/r1/src-sums.txt`,
   `b1/r1/paths.txt` (5 paths, or 7 under 5.3), `b1/r1/deleted.txt` (empty), `b1/r1/message-r1.txt` (design-2 L371-380
   plus the trailers, amended only by a ruling). List all; HASHCHECK.
2. `sha256sum -c` of the sums and `mk-tree-v13.py --repo $WT --parent <merge40> ...` in one shell call after the (xl)
   pair (lib twice, `v13c mk-tree-v13.py`): one-parent object over the merge, index-free.
3. `pathguard-v13.sh $WT <merge> <R1> paths.txt deleted.txt --folder docs/ --allow-prefix docs/`.
4. `msgcheck-v13.sh message-r1.txt`.
5. `greps-v13.sh $WT <merge> <R1>`: hits predicted, all inside the byte-identical texts (89a's text L29, L118, L121,
   L169: `scratchpad`/`sjl-rest`/`b1/`; 105a's r2 L3, L67 if 5.3 is taken); 0 `.cs:N`, 0 model tokens; any hit in the
   row or the note is fixed before mk-tree.
6. lib twice, then `freeze_at $WT <R1> R1`: five blobs OK (the 12-08 file required), Frontend OK.
7. Read-only: `git diff --quiet <merge> <R1> -- . ':(exclude)docs'` and each `STEP_INPUT_PATHS` path (3a's docs_hops
   later requires it); the per-file SHA-256 identity of section 3.
8. Backup hygiene `--no-push` on the staged records; `git -C $WT merge --ff-only <R1>` (as commit-candidate 5.4);
   bundle `.new`, verify, mv; `backup-v13.sh` (the second push, fast-forward). `backup-v13.sh` L74 fetches if the
   remote tip is not in the local store: the tip must be the merge backup made here, else stop.
No label map (no step). An `r1-id.txt` (`R1 TAB <R1>`) listed after it is a record only; v13 does not read it.

## 5. Open points (session points; none owner-reserved)

1. **Reading (p)'s row text.** No draft exists anywhere. Recommended: one row in L124's form, in a new short section
   after the W2 section (SJL-15.5, milestone SJL-15), with the table header of that section, e.g. `` | `DirectEvalSupport.Execute(...)`,
   a new overload whose parameters are the existing one's with `string[] callerScopes` and `int inheritedContext` before
   `tailCall`, none optional but `tailCall` | `Compiler` | added | The compiler emits it: the caller's records and the four
   inherited flags read from the caller's semantic model go into the eval code's request (`inheritedContext` bit 4 says
   "described", bits 0-3 the flags); an indirect eval passes the empty list. The existing overloads are kept and forward
   with "not described", for code compiled against them | ``; written, read against the code, listed before mk-tree.
   Alternatives: insert below L124 in the W2 section; a review before listing.
2. **The README note's text and its citation.** No draft. Recommended: a section after "SJL-15.5's records before its
   base" naming the redo, the loss of 2026-12-10/11 and the records rebuilt, with PR-155-22's table (file, SHA-256,
   logged UTC 2026-12-11T15:15:24Z) for each filed text. The reconstruction is cited by a backup commit: the last one
   holding it is `59095ece` (987 lines, e5f266f0; current file 1035 lines, 394e0881). Recommended: the merge's backup
   stages the current records file, and the note cites that backup commit. Alternatives: cite `59095ece` with its date;
   no hash table (design-2's words only); also file a hash log under `cutover/predeclared/hashes-log/` (precedent
   `b0-hashes.txt`; but the cont list's lines hold scratch paths, which greps would flag).
3. **105a's dated text.** `b1/notes/dated/dated-2026-12-12-b1probes-reference-r2.md` (4ec37f47, superseding 0a3374c5
   by indentation only, record 979) says it is "filed byte-identical ... in this bundle by the redo's records commit" as
   `docs/evidence/sjl-15-001/dated-2026-12-12-b1probes-reference.md` with `b1probe-ref-2026-12-12.tsv` (adc48e87, cont
   L116) as `.../dated-2026-12-12-b1probes-reference.tsv`; design-2 3.0 (written before 105a) does not list it.
   Recommended: a session ruling before R1's mk-tree adds both (r2, logged 2026-12-12T10:00:39Z, before commit 1) and
   extends R1's message by one sentence. Alternatives: R2 files them; only the backup branch.
4. **The later design texts** (design-1-1c amendments 109a 8d08d4e4 and 112a 0cd2f6f8; design-2's amendment 113a
   9d99fb8f, note-2 7a4f5196, note-3 30331b00; 110a's dated text f433c972 and expected file 12922642;
   `b1probe-ref-recorded-2026-12-12.tsv`). None names a filing in the bundle; they are scratch design records (design-2
   itself is not filed). Recommended: not in R1; they stay on the backup branch; the README note may name them.
   Alternative: file them all in R1 (wider than design-2 3.0).
5. **R1's fast-forward and bundle by hand.** No v13 script fast-forwards a commit without gated steps
   (commit-candidate needs steps; merge-v13 needs two parents). Recommended: a ruling that `git -C $WT merge --ff-only
   <R1>` and `git bundle create/verify` by hand, in merge-v13's form, are the procedure (the ff writes R1's docs files
   into the worktree, as every v13 ff does). Alternatives: `update-ref` (leaves the worktree stale); a new v13 script
   (review and self-test first).
6. **The merge's backup.** README L325 runs it inside merge-v13 (staging before the merge, so the merge's own records
   go in R1's backup); RB-5-2c ran commit-candidate `--no-backup`, then `backup-v13.sh`. Recommended: the RB-5-2c form
   (`--no-push` hygiene first, merge `--no-backup`, list the merge records, push), so the first push carries
   `merge-id.txt`. Either is one fast-forward push after the merge.

## 6. Notes

- One read-only `git merge-base --is-ancestor` loop over the 3499 pack commits passed the 120 s limit and was moved to
  the background by the shell; it was stopped by its task id at once. Its question was already answered by the
  `rev-list --children` walk.
- `git status --porcelain --ignored` was run once in the worktree (read-only; git may refresh its index stat cache).
