# FINAL-SAVE report: the final save at the owner's stop (ruling (cix))

Written 2026-12-18T07:55Z by the FINAL-SAVE saver. The stage log is `s155/b1/notes/FINAL-SAVE-actions.log`. The inventory step's own log is `s155/b1/final-save/inventory/actions.log`.

The owner's request (2026-12-18), verbatim:

> "Please save and commit all stuff including the state and roadmap. You can leave it on different branches but write down the branches in the state and roadmap doc"

## 1. Result

| Item | Value |
|---|---|
| Backup 1 | `c65802848ea657ffa46d5d46c20e76f3a8447be8`. Parents `d842636b` and R4. 2,322 files, 787,904,221 B staged. |
| Backup 2 | `5ce1b37fc649ce83a20010062ecf05d9a461cb16`. Parents backup 1 and R4. 2,592 files, 721,253,627 B. |
| Backup 3 (last) | `f73801ded8f48c26709c63427c54af84971efcb7`. Parents backup 2 and R4. 146 files, 138,155,089 B. Holds the manifest and the state document. |
| Backup branch tip | `claude/busy-lamport-m3yprr-sjl155-backup` = **`f73801de…`**. Three fast-forwards from `d842636b`; ls-remote equal after each push. |
| Code tip | `sjl-15-5` = R4 `4234139bc75864900745949abe419917fef956fa`. **Not pushed**: ls-remote shows no `sjl-15-5` ref. It is reachable as the second parent of every backup commit. |
| Broiler.VM commit | `936fab6a9af0376fada8a32961926b5855d37c7d` on `claude/busy-lamport-m3yprr`, parent `731c0afc`. Fast-forward on the first push attempt; ls-remote equal. It adds one file, `docs/sjl-15-5-redo/STATE-AND-ROADMAP-2026-12-18.md` (blob `e5bd4bda`). |
| Final document | `sjl-rest2/STATE-AND-ROADMAP-2026-12-18-final.md`, sha256 **`07489ecfa6c49fb599389fe098f5e8c5d7cb28ccd4acca2acd0920e635024799`**, 291 lines. The original (`f846e1a2`) is kept unchanged. |
| Manifest | `FINAL-SAVE-MANIFEST.txt`, sha256 **`644f57eaeda9f4bf646a8736e0b46f103be5af2fe594b6707aaee617989adc11`**. In backup 3 at `sjl155-backup/FINAL-SAVE-MANIFEST.txt`; local copy `s155/b1/final-save/manifest/`. |
| Manifest left-out parts | `-left-out-1` `12d727dd` (205,128 files), `-2` `3818a065` (213,322), `-3` `de265f44` (34,717) |
| Cont list | `5bb1399596d6e08c001c72ff570f699751e353dddf314671223590e4d2b9545c`, 11,047 entries. This stage's 3 batches: 145 + 158 + 37. |
| running-stages | Unchanged at `none 2026-12-18T07:14:49Z` (`caf31070`). No row was set. |

**Local checkout.** `/home/user/Broiler.VM` stays at `731c0afc`: branch, index and working tree are untouched, and only the remote-tracking ref moved with the push. When the owner wants it updated:

```
git -C /home/user/Broiler.VM merge --ff-only 936fab6a9af0376fada8a32961926b5855d37c7d
```

## 2. Manifest classes

These are the counts of files and on-disk bytes from `final-classes-3.tsv`.

| Class | Files | Bytes |
|---|---:|---:|
| SAVED, backup 1 | 2,322 | 788,087,585 (staged: 787,904,221) |
| SAVED, backup 2 | 2,592 | 721,253,627 |
| SAVED, backup 3 | 142 + 4 manifest files | 34,765,750 + manifest |
| ALREADY SAVED (blob reachable from `d842636b`) | 31,043 | 305,336,225 |
| MASKED (original not pushed; its dated masked copy is in backup 1) | 121 (117 originals and 4 dated copies of the masked workflow scripts) | 15,061,907 |
| LEFT OUT | 453,167 | 2,859,786,334 |

**LEFT OUT by reason:**

| Reason | Files | Bytes |
|---|---:|---:|
| test262 extraction (rebuilt from the saved pinned tar `rb2a/work/t262.tar.gz`) | 402,672 | 652,869,883 |
| self-test run folders | 50,024 | 100,589,201 |
| the bundle `b1/bundle/sjl-15-5.bundle`; its commits are reachable from the backup branch | 1 | 498,077,492 |
| over 50 MB: RB-14 `pop/records.jsonl` and `pop/t262.jsonl` | 2 | 309,049,746 |
| over 50 MB, this stage's own tables, local only: the inventory's `all-files.tsv`, `classes-pre.tsv`, `classes.tsv`, `left-out.tsv` and `final-classes-1/2.tsv` | 6 | 1,278,036,413 |
| npm tree and cache | 243 | 5,236,043 |
| fix 10 throwaway stores | 89 | 6,569,282 |
| gzip'd build logs | 128 | 111,648 |
| `parse-corpus-d1.tsv.gz` of `b1/c3b-r` and `b1/c3e-g`. Their compressed bytes match the e-mail pattern by chance, so a masked copy would be corrupt. Their sha256 values are listed. | 2 | 9,246,626 |

Also not in any backup:
- `final-classes-3.tsv` (written after the walk);
- this stage's records written after backup 3 was staged: the backup-3 records, `broiler-vm/`, the final document, the closing snapshots and this report. All but this report are cont-listed.

## 3. Hygiene

Every backup passed `backup-v13.sh --no-push` before its push. Each run returned `hygiene OK`; its stderr held only bash's null-byte warnings for binary files.

**Masked copies.** The 117 copies were made by `work/mask.py` from the inventory's `to-mask.tsv`, using MODEL_RE and EMAIL_RE from `config-v13.sh`, which was sourced and never printed:
- The first run left a MODEL_RE line in 6 copies (the review scan scripts and the outputs that spell the pattern). The cause: one substitution pass leaves a second match.
- The program was changed to repeat the substitution until no match is left. The copies were remade, and `grep -cE` of the three patterns then found 0.

**`selftest-v13.sh` (inventory risk 1) needs no ruling.** The v13 list file `selftest-v13.sh` (`d4969c39`) is rebuilt **exactly** from its masked copy and the 3 distinct tokens of blob `9ecf9fc3`, which is already on the backup branch. This was checked 2026-12-18T07:36:11Z. The method is in manifest section 4.

**Other checks.**
- No file hit SECRET.
- New and changed files were scanned before staging (`scan-new.sh`): 0 hits.
- The Broiler.VM blob and message were scanned (`vm-scan.sh`): 0 hits outside the two trailer lines.

## 4. Departures from the brief, with reasons

- **Three backups, not two.** Backup 3 is small and carries the manifest, the state document and the latest live records, so the manifest could name the ids of backups 1 and 2.
- **Paths relative to sjl-rest2.** Staged paths follow the task (`sjl155-backup/<path relative to sjl-rest2>`), not the inventory's older `records/` form. A probe showed that BACKUP_MSG_RE matches message files with the `s155/` prefix too.
- **Masked-copy names.** Masked copies are named `<stem>.masked-2026-12-18<ext>` under `b1/final-save/masked/<original folder>/`. An e-mail token becomes `<redacted-N>` instead of a bare `<redacted>`, so the token order survives and the selftest can be rebuilt.
- **The pinned test262 tar** moved to backup 1, as the inventory advised.
- **Live records in two backups.** The records file, `plan.md`, running-stages, `b1/notes/plan.md`, `actions-v13.log`, the cont list and the stage log are in backup 1 and again, as they then stood, in backup 3.

## 5. Own slips

These were recorded late by `lib dep` at 2026-12-18T07:53:54Z (actions-v13.log L45626):
- (a) a `cd` joined by `&&` in a compound command;
- (b) one `python3 -I -B` edit run from cwd `/home/user`;
- (c) `cfg-probe.sh` sourced `lib-v13.sh` with no V13CHECK pair first;
- (d) several helper scripts sourced `config-v13.sh` with no V13CHECK of it first, as the inventory's scan did;
- (e) an `&& echo` status word;
- (f) a `printf` of the `--no-push` return code for backup 1;
- (g) three log lines with minute stamps for probe calls that printed no `date -u`;
- (h) a failed `ls` of a relative `.git/hooks` path;
- (i) an incidental `git log` line.

None changed a file outside scope, a pushed byte or a check's outcome.

## 6. Not done, by rule

- No gated run, build, dotnet, node, launch, mk-tree or commit-candidate.
- No working-file edit in broiler.js, js-sjl155 or Broiler.VM.
- No fetch; no `--force`; no gc, prune or repack.
- `sjl-15-5` is not pushed.
