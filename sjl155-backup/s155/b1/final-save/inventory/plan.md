# FINAL-SAVE inventory and batch plan (ruling (cix), step (2) of the stage)

Written 2026-12-18T07:29Z by the inventory role. The role was read only, except for this folder
(`s155/b1/final-save/inventory/`). No v13 script and no lib function was run. `v13c` would append to actions-v13.log,
which is outside this role's write scope. No gated run, build, dotnet or node was used, and no git write, fetch, gc or
push was made. This role's action log is `inventory/actions.log`, not `b1/notes/FINAL-SAVE-actions.log`, because of the
same write limit. The stage should cite it there.

## Method

1. **One find.** It runs read only over two roots: `sjl-rest2` (pruning only this stage's own folder
   `s155/b1/final-save`, where nothing else is written) and the workflow scripts folder. It lists regular files only.
   `mk-all-files.py` hashes each file, recording sha256 and the git blob id (the id `git hash-object --no-filters`
   gives, computed without writing an object), and writes `all-files.tsv` (cb00131e).
2. **Reachability.** `GIT_OPTIONAL_LOCKS=0 git -C /home/user/broiler.js rev-list --objects d842636b` was written to
   `backup-objects.txt` (a1c823e3, 23477 lines). A file is ALREADY SAVED when its blob id is in that listing, under any
   path. That covers the `sjl155-backup/` trees, the older `sjl155-records/` trees and the code chain through R4.
3. **Classification.** `classify.py pre` applies the left-out rules and the `*-wf-output*.md` rule.
   `hygiene-scan.sh` applies backup-v13.sh's three patterns to every candidate:
   - `SECRET`, copied verbatim from backup-v13.sh;
   - `MODEL_RE`, `EMAIL_RE`, `BACKUP_MSG_RE` and `TRAILERS_FILE`, taken by sourcing config-v13.sh (b80deee2) the way
     backup-v13.sh, through lib, and greps-v13.sh get them. Their values were never printed, and the config was not
     read by hand.

   Files whose staged name matches `BACKUP_MSG_RE` have their two trailer lines exempted, as in `scan()`.
   `classify.py final` merges the results into `classes.tsv` (1fed7026).

## Counts per class (bytes as on disk; "unique" = distinct blobs)

| Class | Files | Bytes | Unique blobs | Unique bytes | List |
|---|---:|---:|---:|---:|---|
| ALREADY SAVED | 31,039 | 305,336,091 | 6,443 | 154,359,420 | `already-saved.tsv` (76756df9) |
| TO SAVE | 4,797 | 1,493,979,236 | 3,621 | 733,088,342 | `to-save.tsv` (e65f1c26) |
| TO MASK | 117 | 15,028,997 | 110 | 12,804,260 | `to-mask.tsv` (ffb2bebf) |
| LEFT OUT | 453,161 | 1,581,749,921 | 74,395 | 962,021,654 | `left-out.tsv` (3b2f5f05); by folder `left-out-folders.tsv` (af3d5be6, 179 rows) |
| Total | 489,114 | 3,396,094,245 | | | `all-files.tsv`, `classes.tsv` |

**Totals by root.**
- sjl-rest2 has 489,039 files.
- The workflow scripts folder has 75 files: 71 TO SAVE and 4 TO MASK. They are staged under
  `sjl155-backup/workflow-scripts/`.
- Files at the sjl-rest2 root are staged under `records/`, as in the earlier backups. Files under s155 keep their s155
  path.
- Of the root files, `b1-replan-draft.md` and `loss-inventory.md` are already saved. The rest are TO SAVE: the records
  file, `plan.md`, the state document and `running-stages.txt`.

**Key resume files.**
- Already saved: every v13 list file except `selftest-v13.sh` (see risk 1), `b1/notes/trailers.txt`, and the v13, ref
  and b1probes MANIFESTs.
- TO SAVE: the records file, `plan.md`, `STATE-AND-ROADMAP-2026-12-18.md`, `b1/notes/actions-v13.log`,
  `b1/notes/plan.md`, the cont list `b1/scripts/scripts-sha256-cont.txt`, the partial `b1/c4a`, `$REF` (`ref/`), every
  step folder's rows, and the workflow scripts.

### LEFT OUT reasons

| Reason | Files | Bytes |
|---|---:|---:|
| test262 extraction (`*/work/t262/`, `*/test262-<40 hex>/`; rebuildable from the pinned tar, which is saved: `rb2a/work/t262.tar.gz`, 9,487,173 B) | 402,672 | 652,869,883 |
| self-test run folder (`v13/**/run-<stamp>-<pid>/`, incl. their `repo/.git` and terser copies) | 50,024 | 100,589,201 |
| the 498 MB bundle `b1/bundle/sjl-15-5.bundle` (its commits are reachable from the backup branch) | 1 | 498,077,492 |
| single file over 50 MB: `rb14/work/review-predictions/pop/records.jsonl` (212,721,281) and `pop/t262.jsonl` (96,328,465) | 2 | 309,049,746 |
| npm install tree and cache (`tools/terser/node_modules`, `tools/npm-cache`; terser pinned by `terser-digest-v13.txt`) | 243 | 5,236,043 |
| `v13/work/fix10-st/` (fix 10 throwaway stores; kept out by the fix 10 close, v13-fix10-report.md L362-364) | 89 | 6,569,282 |
| gzip'd build logs (`*/build.log.gz`) | 128 | 111,648 |
| compressed file whose bytes match `EMAIL_RE` by chance; a masked copy would be corrupt: `b1/c3b-r/b/parse-corpus-d1.tsv.gz`, `b1/c3e-g/b/parse-corpus-d1.tsv.gz` | 2 | 9,246,626 |

### TO MASK (save a dated copy only, never the original)

Each copy is named `<stem>-masked-2026-12-18<ext>` next to the staged path (column 7 of `to-mask.tsv`).
- A `MODEL_RE` match becomes `<model>`.
- An `EMAIL_RE` token becomes `<redacted>`.
- The masked copy must pass `backup-v13.sh --no-push`.

No file hit `SECRET`.

| Kind | Files | Bytes |
|---|---:|---:|
| `*-wf-output*.md`. 55 hit model or e-mail. `rb5a-1t-wf-output.md` hit nothing but is masked by the rule. | 56 | 5,273,084 |
| `selftest-v13.sh` and its pre-fix/close copies and harness scripts (fixture e-mail addresses) | 43 | 9,311,163 |
| actions logs: `RB-24-actions.log`, `RB-24-actions-snapshot-batch.log`, `v13-fix13-actions.log`, `v13-fix13-actions-snapshot-close.log` (e-mail) | 4 | 208,681 |
| workflow scripts: rb12-reconcile, rb2-close-rb3-prep, rb2a-designs-1-2, rb5a-commit1 | 4 | 32,910 |
| other: rb14/rb32 `scan_tx.py`, rb14 `scan-tx-out.txt`, rb24 `scan-designer.txt`, rb24 `fix/noat.py`, `rb3prep-report.md`, `v13-fix8-report.md`, fix14-close `fix14-close-scan.py`, fix7-close and fix8-close `*.fixer.md` | 10 | 203,159 |

## Batch plan

There are new blobs only, deduplicated by blob id, with masked copies counted at their original size. No single file is
over 50 MB. The groups are the first two parts of the staged path. Resume-critical groups go first, so that backup 1
alone is enough to resume.

**Two backups**, both fast-forward by `backup-v13.sh` from `d842636b`. Each runs `--no-push` hygiene first.

| Backup | New blob bytes | Files | Groups |
|---|---:|---:|---|
| 1 | 395,178,642 | 2,317 | `(top)` (s155 reports and masked wf-outputs), `records`, `workflow-scripts`, `b1/notes`, `b1/scripts`, `b1/c4a`, `b1/inputs`, `b1/r4`, `b1/dev`, `b1/logs-v13`, `b1/smoke-*`, `b1/work-*`, `b1probes/work`, `ref/*` ($REF), `v13/scripts`, `v13/work`, `v13/verify*`, `questions-48/*`, `rb29/work`, `rb32/work`, `rb2a/verify`, `rb6a/*`, then step folders `b1/c1`, `b1/c1-taking1-111a`, `b1/c1a`, `b1/c2`, `b1/c2r`, `b1/c3a`, `b1/c3a-r`, `b1/c3b-g`, `b1/c3b-r` |
| 2 | 350,713,960 | 2,597 | `b1/c3c-g` .. `b1/c3g-g`, `rb14/work`, `rb17/work`, `rb20/work`, `rb24/work`, `rb2a/work` (holds the pinned test262 tar), `rb2b/*`, `rb2c/*`, `ref-c-takings-107a/*`, `ref-list62c97c31-20261212/*`, `ref-verify-list62c97c31-20261212/*`, `ref-verify/*`, `v13/selftest` (the `selftest-*-close.out` files and `fix12-dry`) |

The stage's own records go in backup 2, or a small third backup, together with `sjl155-backup/FINAL-SAVE-MANIFEST.txt`.
Those records are this inventory's small files, the masked copies' list and the FINAL-SAVE log. Recommended: move
`rb2a/work/t262.tar.gz` (9.5 MB, the pinned step-e input) into backup 1, which then holds about 405 MB.

## Risks

1. **`v13/scripts/selftest-v13.sh` (d4969c39, a v13 list file under d51c22ab) fails hygiene.**
   - It holds 6 fixture e-mail tokens on 5 lines, 3 of them distinct.
   - Their sha256 set equals that of blob 9ecf9fc3. That blob, and 3 other older versions, are already on the backup
     branch at `sjl155-records/v13/scripts/selftest-v13.sh`, from before the hygiene rule.
   - A masked copy will not V13CHECK, so the exact file cannot be restored from the push. A resume elsewhere needs a
     session or owner ruling. One option: rebuild it from the masked copy plus the tokens in 9ecf9fc3, and check it
     against the listed sum. Another: name it as not saved.
   - All other list files are already saved.
2. **Two step-b records are left out:** `parse-corpus-d1.tsv.gz` of `b1/c3b-r` and `b1/c3e-g`. Their compressed bytes
   match `EMAIL_RE` by chance, so masking would corrupt them. Their sha256 values are in `classes.tsv`. Saving them
   would need a ruling, for example a re-encoding that passes hygiene.
3. **Two RB-14 review population files are over 50 MB** (`records.jsonl`, `t262.jsonl`) and are left out. Splitting
   them, or gzipping them (which may then hit hygiene by chance), would need a ruling.
4. **The manifest cannot list every LEFT OUT file.**
   - A per-file left-out list is about 94 MB.
   - `all-files.tsv` (130 MB), `classes.tsv` (222 MB) and `left-out.tsv` (207 MB) are each over 50 MB.
   - So FINAL-SAVE-MANIFEST.txt should list ALREADY SAVED, TO SAVE and TO MASK per file, and LEFT OUT per folder from
     `left-out-folders.tsv` (179 rows).
   - The big inventory TSVs stay local (LEFT OUT, over 50 MB).
5. **Files change after this inventory.**
   - These change: the state document (section 5.1 tips), the records file, `plan.md`, `actions-v13.log`, the cont
     list, `running-stages.txt`, the FINAL-SAVE workflow script, and everything under `s155/b1/final-save/` (pruned
     here).
   - The staging step must re-hash every file at copy time and run `--no-push` hygiene on the staged folder.
   - An ALREADY SAVED file that changed since is TO SAVE again.
6. **Masked actions logs.** In non-message files a trailer line counts as a hit, so the masked copies of the four
   actions logs replace it. The originals' sha256 values stay in the manifest.
7. **Coverage of the find.** Only regular files were listed. Symlinks and other non-regular entries were not
   inventoried.
8. **Push sizes.** Backups 1 and 2 hold about 395 MB and 351 MB of uncompressed new blobs, well under GitHub's 2 GB
   push limit. The step rows compress well. If a push is refused for size, split by step folder.
