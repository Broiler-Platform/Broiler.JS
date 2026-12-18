(Filled in by the final save, stage FINAL-SAVE under ruling (cix), 2026-12-18T07:51Z. This copy, with these values, is the one committed to Broiler.VM. The copy in backup 3 is the document as it stood at the stop, with this section empty.)

| Branch | Repository | Final tip | Pushed? |
|---|---|---|---|
| `claude/busy-lamport-m3yprr-sjl155-backup` | `Broiler-Platform/broiler.js` | **`f73801ded8f48c26709c63427c54af84971efcb7`** (final save, backup 3) | Yes, three fast-forwards from `d842636b` by `backup-v13.sh` |
| `sjl-15-5` | local, `/home/user/js-sjl155` | **R4 `4234139bc75864900745949abe419917fef956fa`** (the code tip) | **No** (86a). Each backup commit has R4 as its second parent, so the whole chain is on origin. |
| `claude/busy-lamport-m3yprr` | `Broiler-Platform/Broiler.VM` | **the commit that adds this file** as `docs/sjl-15-5-redo/STATE-AND-ROADMAP-2026-12-18.md` (one commit, parent `731c0afc53060139f3b9ed93d468e3d2427051d6`) | Yes, fast-forward from `731c0afc` |

**The final save's three backup commits.** Each tree holds only `sjl155-backup/`; a file at `sjl-rest2/<p>` is at `sjl155-backup/<p>`, and a workflow script at `sjl155-backup/workflow-scripts/<name>`.

| Backup | Commit | Parents | Files | What it holds |
|---|---|---|---:|---|
| 1 | `c65802848ea657ffa46d5d46c20e76f3a8447be8` | `d842636b`, R4 | 2,322 (787,904,221 B staged) | What a resume needs first: the records file, `plan.md`, running-stages, `b1/notes` (incl. `actions-v13.log`), the cont list, v13 scripts and work, the partial `b1/c4a`, `ref/` ($REF), `b1/inputs`, `b1/r4`, `b1/dev`, the smoke and probe folders, the step folders of commits 1-3b, the pinned `rb2a/work/t262.tar.gz`, the 75 workflow scripts (71 as they are, 4 masked), and the 117 dated masked copies |
| 2 | `5ce1b37fc649ce83a20010062ecf05d9a461cb16` | backup 1, R4 | 2,592 (721,253,627 B) | The step folders of 3c-3g (`b1/c3c-g` … `b1/c3g-g`), the rb14/rb17/rb20/rb24/rb2a work folders, `rb2b`, `rb2c`, the `ref-*` takings and verify folders, `v13/selftest` |
| 3 | `f73801ded8f48c26709c63427c54af84971efcb7` | backup 2, R4 | 146 (138,155,089 B) | `sjl155-backup/FINAL-SAVE-MANIFEST.txt` and its three left-out parts; this document as at the stop; the live records (records file `feb3b821`, `plan.md` `7f27e113`, running-stages, `b1/notes/plan.md`, `actions-v13.log`, the cont list, the FINAL-SAVE log) as they stood at 07:50Z; the final save's own records (`s155/b1/final-save`: inventory, programs, masked-copy list, the records of backups 1 and 2) |

**What was saved, by class** (from `FINAL-SAVE-MANIFEST.txt`): saved now: 5,060 staged files over the three backups (2,322 + 2,592 + 146; the 7 live records are in both 1 and 3); 31,043 already saved before (blob reachable from `d842636b`); 121 masked (the original is not pushed; its dated masked copy is); 453,167 left out.

**Masked copies.** Every `*-wf-output*.md` and every file that names the model or holds an e-mail address is pushed only as a dated copy, `s155/b1/final-save/masked/<original folder>/<stem>.masked-2026-12-18<ext>`. In these copies a model name reads `<model>` and an e-mail token reads `<redacted-N>`. The v13 list file `v13/scripts/selftest-v13.sh` (`d4969c39`) is rebuilt **exactly** from its masked copy: replace `<redacted-N>` with the N-th of the sorted distinct e-mail tokens of blob `9ecf9fc3`, which is already on the backup branch. This was checked by `s155/b1/final-save/work/rebuild-check.py`.

**Left out, and why.** Every left-out file is listed in the manifest's left-out parts.
- 402,672 test262 extraction files (rebuilt from the saved pinned tar);
- 50,024 self-test run-folder files (rebuilt by `selftest-v13.sh`);
- the 498 MB bundle `b1/bundle/sjl-15-5.bundle` (its commits are reachable from the backup branch);
- files over 50 MB: two RB-14 review population files (213 MB and 96 MB), and six large classification tables of the final save itself (local only);
- the npm tree and cache (243 files);
- the fix 10 throwaway stores (89);
- gzip'd build logs (128);
- two compressed step-b records, `b1/c3b-r` and `b1/c3e-g` `b/parse-corpus-d1.tsv.gz`. Their bytes match the e-mail pattern by chance, so a masked copy would be corrupt. Their sha256 values are listed.

**Values that changed since sections 2 and 6 were written.**
- The backup tip is now `f73801de` (sections 2 and 6 say `d842636b`). The resume check in section 6, step 2, should expect `f73801de`.
- The records file is `feb3b821`; its last entry is ruling (cix).
- The cont list grew in the final save's batches; its final sum and count are in `s155/b1/final-save/FINAL-SAVE-report.md`.
- The final save's log is `s155/b1/notes/FINAL-SAVE-actions.log`.
- **Next owner question:** still Q-155-140.

**Local checkouts.** The local Broiler.VM checkout `/home/user/Broiler.VM` was left at `731c0afc`; its branch, index and working tree were not touched. To bring it up to this commit, run `git -C /home/user/Broiler.VM merge --ff-only origin/claude/busy-lamport-m3yprr`, after `git -C /home/user/Broiler.VM fetch origin claude/busy-lamport-m3yprr` if the remote-tracking ref is behind.

**To restore the backups elsewhere.** Run `git fetch origin claude/busy-lamport-m3yprr-sjl155-backup`, then `git cat-file`/`git archive` each backup commit's `sjl155-backup/` tree into the redo folder. Apply backups 1, 2, 3 in that order, over the older backups that hold the ALREADY SAVED files. The manifest gives each file's blob id or backup. `sjl-15-5` is `git branch sjl-15-5 4234139bc75864900745949abe419917fef956fa`, after the fetch.
