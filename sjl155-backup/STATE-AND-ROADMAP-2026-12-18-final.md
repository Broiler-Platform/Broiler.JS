# SJL-15.5 B-1 redo: current state and roadmap

Written 2026-12-18T07:15Z, when the owner asked to stop the work. Nothing is running now.

All paths below are under `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2` unless they start with `/home/user`. `s155` means `sjl-rest2/s155`.

---

## 1. Where the work stopped

**Stage RB-33 (commit 4a) was stopped by the session in its first step, before anything was built or run.**

What RB-33 had done before the stop:
- Started its log `s155/b1/notes/RB-33-actions.log`. Line 10 records the stop.
- Ran its re-entry checks, which all passed.
- Recorded the fix-15 verifier's slips as late DEPARTUREs.
- Made its first cont batch at 06:50:11Z.
- Copied R4's versions of the declared files into `s155/b1/c4a/read/`.
- Began writing 4a's source. This source is **partial and unchecked**:
  - `s155/b1/c4a/src/` holds 6 of the 12 declared paths.
  - `s155/b1/c4a/work/new/` holds the 4 new files (SharedJoin, SharedLowering, LowerIdentifier, LowerLiteral).
  - The generator is `s155/b1/c4a/work/make_src_o4a.py`.

What RB-33 had **not** done:
- sums, paths, message, design check, rescan or comment rule for 4a;
- cont-listing of `b1/c4a`;
- the pre-build review;
- mk-tree, compile, dev, diag or any gated step.

**Clean-up done by the session at the stop:**
- `sjl-rest2/running-stages.txt` was reset to `none 2026-12-18T07:14:49Z`. Its S-7 copy is `s155/b1/notes/RB-33-stop-running-stages-aec75bb7.txt`.
- The stop is recorded in the records file and in `plan.md`.

**Checked at the stop:**
- no launch, run, wrap, run-step, dotnet or node process;
- `gated.txt` reads none;
- no build tree and no /dev/shm suite;
- the worktree is clean at R4.

---

## 2. Current state (exact)

### Branches and objects

| Item | Value |
|---|---|
| Work branch | `sjl-15-5` in worktree `/home/user/js-sjl155` = **R4 `4234139bc75864900745949abe419917fef956fa`** (docs-only records commit; parent o3g `0d446088`). Clean. **Never pushed** (no push until B-3). |
| Chain | … R3 `f711a2b0` → 3c `d34e5279` → 3d `34e40da4` → 3e `9c7a5dda` → 3f `f95342dc` → 3g `0d446088` → R4 `4234139b` |
| Main checkout | `/home/user/broiler.js` main `18345e2b` (read only) |
| Broiler.VM | `/home/user/Broiler.VM` `731c0afc` (read only) |
| Bundle | `s155/b1/bundle/sjl-15-5.bundle` `a97c6497`, head R4 |
| Backup branch | `claude/busy-lamport-m3yprr-sjl155-backup` on broiler.js's origin, tip **`d842636b1ee76545d0907ae4b696b1fa386512bd`**. RB-33's partial records are not in it. |
| Keep reachable | Commits `6c3c48ac`, `b0717087`, `c51323ad`, `f1460ed0` in `/home/user/broiler.js` are on no ref. The reference route's check (162a) needs them, so **do not run git gc or prune there**. Make a keep bundle before any stage that writes refs. |

### v13 test tooling (after fix 15)

| Item | Value |
|---|---|
| List | `B1_LIST_SHA256 = d51c22ab08510e160df612311c9557ac393c728169df6b0865a647c3c80bdb2e` (26 entries) |
| MANIFEST | `67ba3787` |
| Changed by fix 15 | lib-v13.sh `5eacfa62`, selftest `d4969c39`, README `8d2fe45a`, spec `37f848a2` |
| Unchanged | config-v13.sh `b80deee2` (never read by hand), run-step `9509052a`, check-step `5b17a0b7`, admit `57368f73`, commit-candidate `840fcbe3`, prestart `defe91dc`, devcheck `90257396` |
| Commit order (lib-held) | `1 1a 1b 1c 2 3a 3b 3c 3d 3e 3f 3g 4a 4b 4c 4d 5 6 7 8 9 10 11`. A commit named plain `4` is refused. |
| Docs-only hop allowed for | `3c 4a 5 6 7 8 9 10 11` (one docs-only commit, never a merge, no step input, nothing outside docs/) |
| Step-c owner rows (fail-then-pass continues) | `3c` (136a), `3e` (147a), `4a 4b 4c 4d` (170a). Any other commit stops on a timing-only step-c fail (90a). |
| BROILER_JS_SHARED_JOIN | Cannot reach a gated step: dotnet_env starts from an empty environment. It is set only in a listed diag command file. |

### Records and logs

| Item | Value |
|---|---|
| Records file | `common-rules-1118-reconstructed.md` sha `4760baa7`, append-only. The last ruling is **(cviii)**, then the stop record. |
| Session log | `plan.md` |
| Cont list | `s155/b1/scripts/scripts-sha256-cont.txt` `3a070aed`, 10707 entries, append-only |
| actions-v13.log | `s155/b1/notes/actions-v13.log`, 44683 lines |
| launch-events.log | 405 lines |
| gated.txt | `none 2026-12-17T20:21:40Z` |
| running-stages.txt | `none 2026-12-18T07:14:49Z` |
| Next owner question | **Q-155-140**. Q-155-106 is reserved. |

### Not yet cont-listed (the next stage's first batch should list them)

- `s155/b1/notes/RB-33-actions.log` (10 lines)
- `s155/b1/notes/RB-33-stop-running-stages-aec75bb7.txt`
- a dated copy of `s155/b1/notes/plan.md`
- the partial `s155/b1/c4a/` folder. Alternatively, the next stage rules to set it aside, recorded either way. Recommended: keep it as a record and **write 4a's source fresh**, as it was never checked.
- the `s155/*-wf-output.md` files written since the last batch (out of backups). `rb33` has none, because it was stopped.

---

## 3. What is done

| Phase | Result |
|---|---|
| Commit 3 family, 3a-3g | Done; each made through its paper design, build checks and seven gated steps. 3f and 3g are the latest: 3f moved only V039/V041/V042 (allowed); 3g moved nothing. |
| R4, docs-only records commit after 3g | Done (`4234139b`): README notes for 3c-3g, corrections of R3's note, public-api rows for 3d/3e. |
| v13 fix 14 | Done: hop for commit 4, commit order to 11, M-1 refusal |
| Stage map for B-1c3..B-10 | Approved (**164a**) |
| Commit 4 design (`s155/rb32/design-4.md` `150eebb9`) | Accepted; **split into 4a-4d** (165a) |
| v13 fix 15 | Done: order with 4a-4d, hops 4a and 5-11, step-c owner rows 4a-4d |
| Commit 4a | **Stopped at its start** (section 1) |

### Owner answers that govern what is next

| Answer | Question | Decision |
|---|---|---|
| 164a | Q-155-133 | Stage map approved: commits 4-11 in the correspondence table's order, one family each, each in the full cycle with its own records commit. B-2..B-10 are planned in detail when B-1c5 closes. |
| 165a | Q-155-134 | Commit 4 split into 4a (pairing, names, literals, templates), 4b (operators, assignment), 4c (members, calls, new, chains, tagged templates), 4d (array and object literals). Each part: compile ≤6, dev ≤3. One records commit after 4d. |
| 166a | Q-155-135 | The leftover 4-9 items placed as drafted. Their homes are written into the records commit after 4d. |
| 167a | Q-155-136 | One diag run per lettered commit, before step a: the filtered step-c tests with SharedJoin `check`, plus the snippets, probes and 58 forms run `off` then `check`, compared line by line. |
| 168a | Q-155-138 | The template raw-text divergence (a leading `}` is dropped) is kept and recorded at the records commit after 4d. |
| 169a | Q-155-139 | Commits 5-11 may each sit on one docs-only commit. |
| 170a | Q-155-137 | Step-c fail-then-pass continues for 4a-4d with a filed record; both takings failing still stops. |
| 160a-163a | | Hop for commit 4 (moved to 4a by 165a); library-held order; M-1 refuses; no merge rules for now (a merge question is drafted if main moves). |
| 156a, 157a, 159a | | Placements recorded at R4 (goal, instrument counts, the later homes of open items). |

The full verbatim answers and every ruling are in the records file.

---

## 4. Roadmap

Each commit follows this cycle:
1. paper design, with reviews and a verifier;
2. owner questions;
3. candidate: source, pre-build review, mk-tree, compile, dev check, any granted diag run;
4. paper check;
5. the seven gated steps (a, b, c, d, e-eval-neg, e-annexb-neg, e-class-neg);
6. commit-candidate (fast-forward), bundle, backup.

Anything not predicted stops the stage and goes to the owner. Only one gated run may run on the machine at a time.

### B-1c3: commits 4-9

1. **RB-33 (restart): commit 4a.** Design `s155/rb32/design-4.md` part 4a (sections 3.1-3.3); 12 declared paths (design 3.0's 4a row).
   - **Start:**
     - the first cont batch listed in section 2 above, plus a ruling on the partial `b1/c4a`;
     - re-write the source fresh;
     - `B1_LIST_SHA256=d51c22ab`, kept for all seven steps.
   - **Build checks:**
     - o4a's parent is R4; check `lib-v13.sh docs_hops /home/user/js-sjl155 4234139b o3g 4a` gives rc 0;
     - c4a-compile-1;
     - c4a-dev1 with `--commit-id 4a --b1ref-list "$(bash lib-v13.sh b1ref-list-for 4a)" --b1ref-order "$(bash lib-v13.sh b1ref-order)"`; devcmp against `b1/dev/c3g-dev1` must be all equal;
     - **c4a-diag-1** (167a): 1,175 step-c test rows with SharedJoin `check`, all Passed; the forms `off` and `check` equal.
   - **Gated steps** in `b1/c4a-g`:
     - A3_PREV `b1/c3g-g` (label map `ec12c563`), A3_ALLOW unset;
     - predicted: no move against 3g (a 1374/213926, b 700/107196, c 0/7552, d 197/111716 INFO 97, e 694/2102/5924);
     - after the first launch, `lib b1ref-ext-check 4a` must be OK by 2026-12-16T15:46:57Z;
     - a step-c fail-then-pass continues under 170a with `stepc-owner-expect`.
   - **Then:** commit R4 → o4a, bundle, backup.
   - The ready-made workflow script is `/root/.claude/projects/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/workflows/scripts/sjl155-rb33-commit4a.js`. Its "first cont batch" and "facts" lines need the values in section 2 before it is launched again.
2. **Commit 4b** (design-4 3.4; 11 paths): on o4a with no hop; A3_PREV `b1/c4a-g`; diag run 167a; same cycle.
3. **Commit 4c** (design-4 3.5; 9 paths): on o4b.
4. **Commit 4d** (design-4 3.6; 4 paths): on o4c.
   - No records commit may come between 4a and 4d, because 4b-4d have no hop.
5. **Records commit after 4d** (R5, docs only). It carries:
   - RB-31 SI-1's corrections to R4's README (L1742, L1766, L1819-1822, L1864-1865, L1898, L1906-1907, L1909);
   - 166a's homes for the leftover items;
   - 168a's raw-text divergence;
   - design-4's two citation nits (159a is at records L1182; ForLoopPreparation L796 is `elements[i]`);
   - the 4a-4d notes.
6. **Commit 5** (statements and for-loop lowering): paper design first.
   - It inherits: the loop-pass lists and scope pushes; the copy-out's blocking test; 3d-06; the "No label found" fallbacks; the for-head bridged fallback ("rule H"); CreateAssignment's statement callers.
   - It stands over R5 by one hop (169a).
   - Its design may propose a split (164a's option 2 named 5 and 6).
7. **Commit 6** (functions and classes):
   - the class and FunctionName pushes;
   - R-3e-9 and the arrow `var arguments` family (159a/166a);
   - class-kind parameters (R-3e-5(3));
   - NE1's commit-6 half (149a);
   - super calls.
8. **Commit 7** (modules): MR1/MR2 halves, `import()` / `import.meta`.
9. **Commit 8** (eval):
   - Execute's three lists;
   - the eval-code test group (R-3d-4, 156a);
   - 3e-09;
   - the parenthesised logical target's missing clear;
   - 114a-M4 if this commit changes the parse goal.
10. **Commit 9** (deferral and tiering):
    - the instruments' by-name lookup;
    - the counting blindness;
    - the logical right side compiled twice;
    - numeric speculation.
    - Each of commits 5-9 gets its own records commit after it (164a, 169a).

### B-1c4: commit 10, the bridge out

- FC1's facade and deletion of the bridged tree.
- The commit-10 bundle: the eval chain at With and holder entries; arguments under with; CI-14's limit; R-3a-4 and R-3b-14; the free-name scan; the two unsafe instrument residuals (157a); the parser bridge's lists (139a).

### B-1c5: commit 11, tests and records

- n+2a (carry-forward 7's rest) and n+2b (the admission files and answer texts).
- 120a's comment-only cleanup.

### After B-1c5 (planned in detail then, per 164a)

- **B-2:** local test262 run naming every changed path. Q-155-10 is asked there.
- **B-3:** the **first push of `sjl-15-5` and the PR** (86a).
- **B-4..B-10:** base and after runs, the judgement, the records merge, part J, the cut-over merge.
- The SJL-15.6 exit reading (Broiler.VM `sjl-15-static-semantics.md` L591-606, L634-691) and the Broiler.VM records note (`SharedLibraries.md` L5135).

### v13 changes still carried (not blocking 4a)

- M-3 (run-step header comment);
- check-step and devcheck order docstrings;
- commit-candidate L16-L18 comment;
- MN-1, RN-3, SN-1..SN-3, S15-N4.

Each rides the next change to its file. If main moves before the cut-over, a merge question goes to the owner (163a).

---

## 5. Where everything is saved (branches)

Everything was saved at the owner's request of 2026-12-18, after the stop. The container is temporary, so only what is pushed lasts. The work is spread over three places:

| Branch | Repository | What it holds | Pushed? |
|---|---|---|---|
| `sjl-15-5` | local branch in `/home/user/js-sjl155` (a worktree of `/home/user/broiler.js`) | The code chain R1 … 3g → R4 (`4234139b`). | **Not pushed itself** (86a: its first push is B-3). Every commit of it is reachable on origin as the second parent of the backup branch's commits: the backup tip's parents include R4. |
| `claude/busy-lamport-m3yprr-sjl155-backup` | `Broiler-Platform/broiler.js` (origin of `/home/user/broiler.js`) | Every backup commit of the redo; each tree holds only `sjl155-backup/`. Together they hold the records file, `plan.md`, v13 (scripts, docs, lists, MANIFEST), the designs and their packages, every stage's logs, reports and step records, and this document. The **final save** adds everything not yet saved that is needed to resume; it is listed in `sjl155-backup/FINAL-SAVE-MANIFEST.txt`, which also names what was left out and why. | Yes, fast-forward only, by `backup-v13.sh`. The tip before the final save was `d842636b`; the final tip is in section 5.1. |
| `claude/busy-lamport-m3yprr` | `Broiler-Platform/Broiler.VM` (origin of `/home/user/Broiler.VM`; this session's own branch) | This document, as `docs/sjl-15-5-redo/STATE-AND-ROADMAP-2026-12-18.md`, in one commit over `731c0afc`, so it can be found without the backup branch. | Yes (the final save's last push). |

**Left out on purpose**, with the reasons listed in `FINAL-SAVE-MANIFEST.txt`:
- bulk that can be rebuilt (test262 extractions, build trees, self-test run folders, gzip'd build logs) and the 498 MB bundle, since the commits it holds are reachable from the backup branch;
- any file over 50 MB;
- the raw `*-wf-output*.md` workflow outputs. They name the model, which may not be pushed, so they go in as dated copies with the model names masked.

### 5.1 Final tips after the save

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

## 6. How to resume

1. Read this file, the last entries of `common-rules-1118-reconstructed.md` (from ruling (cv) on), and `plan.md`.
2. Check the state matches section 2:
   - `git -C /home/user/js-sjl155 rev-parse HEAD` gives `4234139b…`;
   - status is clean;
   - `gated.txt` and running-stages read none;
   - `git ls-remote` on the backup ref gives `d842636b`.
3. Make a ruling on the partial `b1/c4a`. Recommended: keep it as a record, list it, and write the source fresh in `b1/c4a/src-r2`.
4. Launch RB-33 again for commit 4a, with its first cont batch updated as in section 2.

**Standing rules** (all in the records):
- never push `sjl-15-5` before B-3;
- pushes only by `backup-v13.sh` fast-forward;
- never read `config-v13.sh` by hand;
- one gated run at a time;
- exact `date -u` stamps;
- no `/dev/null`, process substitution or filler prints;
- owner-reserved points are always asked, never decided.
