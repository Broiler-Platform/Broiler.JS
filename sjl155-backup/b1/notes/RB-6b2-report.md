# SJL-15.5 B-1 redo, stage RB-6b2 (B1_STAGE=RB-6): one remake of commit 3a's candidate — implementer's report

Written 2026-12-14 (UTC times from `date -u`). Every figure below is backed by the file named beside it (paths under
`s155/`). The stage log is `b1/notes/RB-6b2-actions.log`, cited as L<n>. Lines 1-10 are the paper writer's; this
implementer's start at L11. No gated step a-e ran. There was no allow file, no commit-candidate and no branch move;
sjl-15-5 stays R1 `c1874347`.

## 0. Outcome

- **THE CANDIDATE: o3a-r4 = `5f29310febd6af69c74d0ea2c8cd5879475a066f`**
  - tree `f469f444b3ae88fa1ce5445724cd71c1b1f8afc3`;
  - one parent, R1 `c18743475f697970f1c541e594e15f14213eb58b`;
  - dangling, in no branch;
  - records: `b1/c3a/mk-tree-o3a-r4.txt` f67e0d07; `b1/c3a/commit-id.txt` e0cb9676, filed for RB-6c and byte-equal to
    `commit-id-o3a-r4.txt`.
- **Paths and guards:** the twelve declared paths, 12 changed (10 M, 2 A), +1239/-72.
  - `o3a-r4.diff` bcaab6e0; `pathguard-o3a-r4.txt` 5ff7680f.
  - Against o3a-r3: three files, +111/-21 (`o3a-r3-to-o3a-r4.diff` eb45c055).
  - greps all none (`greps-o3a-r4.txt` d37857b3); msgcheck rc 0 (`msgcheck-o3a-r4.txt` e1302130); line ends OK
    (`line-ends-o3a-r4.txt` 057a1808).
- **c3a-compile-3: 0 warnings, 0 errors, as predicted** (`b1/c3a/compile-3/hashes.txt` fe8d70df; L18-L22).
- **c3a-dev3, the last development check: CLEAN, exactly as predicted** (`b1/dev/c3a-dev3-devcheck.txt` a7dbf825; L23-L28).
  - 18 DECISIVE and 90 EXPECT rows EQUAL; 14 DIAG.
  - B-1 probes: 85 MATCH, 0 DIFF, 1 EQUAL to the reference.
  - 0 exception lines, 0 warnings.
  - Read by hand (V-1): **3a-24 and 3a-37 answer `RangeError` with `# exit=0`**, and no snippet aborts.
  - devcmp against c3a-dev2 is DIFFERENT in exactly those two snippets (`c3a-dev3-devcmp.txt` 7f19f26e).
- **Budget for 3a:** compile checks 3 of 6 spent (3 left); development checks 3 of 3 spent (none left).
- **No stop.** No owner question drafted; DEVSTOP_Q Q-155-39 not needed. NEXT_Q stays **Q-155-84** (Q-155-78 and
  Q-155-81 drafted, unasked).

## 1. Re-entry (L11-L12)

All checked at 18:07:31Z-18:07:39Z (L12):

- cont list fd03862e (525), as the paper writer left it;
- live empty; gated.txt none; nothing running;
- main 18345e2b, porcelain 0; worktree [sjl-15-5] = R1, 0 lines;
- o3a-r3 f1460ed0 dangling;
- ls-remote: backup 720c654c (= the brief's), main 18345e2b.

running-stages.txt was 767cd9eb (RB-6 / RB-6b2, the paper writer's in-stage row), kept while the stage ran.

## 2. Step 0: the paper review settled (L13-L14)

The reading line (L13) checked each finding against the files before the correction was written. All four hold. None
shows 124a unmeetable inside CreateFunction.cs or SI-2 unmeetable inside the declared paths, so there was no stop.

The corrections are in **`rb6a/design-3a-corrections-2026-12-14-rb6b2.md`** (50358184, 90 lines). The three hashed texts
were not rewritten (`MANIFEST-rb6b2.sha256` -c OK). The file's own list is `rb6a/MANIFEST-rb6b2-corrections.sha256`
(048e5cf6). Both were cont-listed at 18:09:05Z.

- **C-1 (the should-fix).** The SI-2 check is made at BlockFunction-first references only, as SI-2's wording, (lii) and
  the brief give it. This is now stated as a [mapping] reading, with 3a-33 and 3a-51 as the SDE-first shapes.
  - Not taken: also comparing where M2's walk ends Partial at a holder's cell.
- **C-2.** The step-a prediction now names the one shape that would throw, for both checks: a holder in the parameter
  expressions of an arrow whose direct eval is in its body only.
  - It is a possible K refusal at RB-6c's step a, and is added to the step-e scan list.
  - No c3a-dev3 throw was predicted, and none occurred.
- **C-3.** The frame push is inside the frame-pop try and, under 124a, inside the inner try as well. The conclusion is
  unchanged.
- **C-4.** The [records] evidence is cited: Phase-0.status.md L124/L134, Roadmap.status.md L361/L629, and JSContext.cs
  L2027.

rb6a/MANIFEST.sha256 was not appended (still 8c572a2e).

## 3. src-r4, its design check and the candidate (L15-L17)

**The reading came first.** The READING line (L15, 18:10:09Z) stated every change before src-r4 existed. src-r4 is
`cp -a` of src-r3 (18:10:46Z), then exact-once byte edits in three files. src-r3 was not touched (-c OK).

| File | Change | For |
|---|---|---|
| `Declarations/FastCompiler.CreateFunction.cs` (5205bb55) | `#holdFrame` and the rethrowing `Catch` removed. The held body is now `TryFinally(TryFinally(bodyExpression, BExpression.Empty), Pop)`; a non-held function keeps R1's `TryFinally(bodyExpression, Pop)` (L474-475, L496-508) | 124a |
| `Scope/FastFunctionScope.cs` (3ae5de66) | internal enum `ArgumentsChainEnd { None, Partial, Complete }` and two internal members beside `CreatedArguments`: `CreatedArgumentsCrossed` and `CreatedArgumentsChainEnd` (L1081-1104) | SI-2 |
| `Syntax/FastCompiler.Resolutions.cs` (adc96316) | `ArgumentsChain` gains a five-parameter form that also hands back crossed and ending (M2's call text unchanged). `CreateHolderArguments` records both on the body scope. `TryGetArgumentsRoute`'s BlockFunction branch calls the new `CheckHolderChain`. `CheckCrossedBoundaries`' comment points to it | SI-2 |

`CheckHolderChain` works as follows:

- **Expected set:** the SloppyDirectEval entries after the first BlockFunction entry, up to the next one. With entries
  are skipped, and the binding function's own is left out.
- **Half 1:** every recorded offset must be in the expected set.
- **Complete:** the counts must also be equal.
- **Partial:** half 1 only.
- **None:** not compared.
- **On a mismatch:** an InvalidOperationException, worded as CheckCrossedBoundaries words it.

**Records written before mk-tree, all listed in the 18:12:49Z batch (L16):**

- `src-sums-o3a-r4.txt` 3ad69466 (12, -c OK; three sums differ from src-r3's).
- `line-ends-o3a-r4.txt` 057a1808 (RESULT OK).
- **`design-check-o3a-r4.md` df69f106** (111 lines), written after src-r4's final bytes. It maps to src-r4 file:line:
  - 124a's amendment 2.1-2.5;
  - 123a's four facts (FastFunctionScope.cs L723-732, unchanged);
  - the SI-2 mapping with C-1/C-2, which is the corrected mapping of design-3a 3.5 item 2;
  - everything else, by reference to design-check-o3a(-r2,-r3).md.

  Its RESULT is no stop.
- The batch also listed the twelve src-r4 files, and HASHCHECKed paths.txt, deleted.txt, message-3a.txt and trailers.txt.

**The message:** `message-3a.txt` (e124644c) is **unchanged**. design-3a section 9 is mechanism-neutral for the hold, and
no amendment, record or mapping changes it.

**The candidate (L17).** mk-tree ran at 18:13:11Z, index-free, with the worktree at 0 lines before and after:

- `12 OK`; message cmp-equal; 0 blob mismatches against src-r4.
- pathguard: '12 changed, 12 declared'. greps: all none. msgcheck: rc 0.
- Listed at 18:13:47Z with `compile-3-command.txt` (baff4ead). That file is compile-2's with only the commit, build
  folder, out folder and label changed.

## 4. c3a-compile-3 (L18-L22)

- **Prediction:** L15 (18:10:09Z): 0/0.
- **Launch:** LAUNCH L18 (18:14:11Z), run in the foreground under the lock and gate. run-v13.sh rc 0; wall 146.2s.
- **Result:** `c3a-compile-3 rcs: … warnings=0 errors=0`; each build reported `0 Warning(s) 0 Error(s)`; diagnostics
  empty; hashes fe8d70df -c OK.
- **Cleanup:** removed the build (1745 MiB).
- **Listed:** hashes and cleanup at 18:17:03Z.

## 5. c3a-dev3, the last development check (L23-L28)

- **Prediction** (L23, 18:17:12Z, before the launch): CLEAN, equal to c3a-dev2 except 3a-24 and 3a-37, which answer
  `RangeError` with exit 0.
- **Launch:** LAUNCH L24 (18:17:22Z); launch-v13.sh's own line gave detached pid 9296.
- **Wait:** one foreground `timeout 590 tail --pid=9296`, then one tail of launch-events.log. The exit line read rc=0
  at 18:23:52Z; wall 332.9s.
- **Folder:** hashes 6651d690 -c OK; check-step rc 0; 0 build warnings.
- **devcheck** (c3a-dev2's command with dev3, `c3a-dev3-devcheck.txt` a7dbf825): **Result: CLEAN**.
  - Its body differs from c3a-dev2's only in the two DIAG lines, which went from `NO ANSWER` to `RangeError`.
- **devcmp** against c3a-dev2 (`c3a-dev3-devcmp.txt` 7f19f26e): DIFFERENT in exactly `snippets/3a-24-tail-depth.out.txt`
  and `snippets/3a-37-arrow-tail-depth.out.txt`. 87 files are EQUAL, probes-bundle and probes-b1 among them.
- **By hand (V-1):**
  - The two outputs are exactly `<id> => RangeError` and `# exit=0`.
  - All 82 snippet outputs carry `# exit=0`, and none holds `Stack overflow`, `Aborted` or a `System.*Exception` line.
- **SI-2's check threw for no input.**
- **After:** cleanup removed the build (1615 MiB). `b1/c3a/commit-id.txt` was filed for o3a-r4, and the batch was
  listed at 18:24:53Z (cont list d7ee3b67, 557).

## 6. Session points (recommendation first, then the alternative not taken)

- **SP-C1. RB-6c's step-e scan list gains C-2's shape**, beside SI-4's and SI-6's: a holder (or an SDE-first eval arrow)
  inside the parameter expressions of an arrow whose direct eval is in its body only. Both checks would throw there, a K
  refusal at step a.
  - Recommended: scan for it before RB-6c's step a.
  - Alternative not taken: wait for step a to show it, at a gated step's cost.
- **SP-C2. The C-1 narrowing stands as coded.**
  - Recommended: keep it.
  - Alternative not taken: also compare at M2's Partial end at a holder's cell. That would need a further remake, and no
    development check is left for 3a.
- **SP-C3. o3a-r4 replaces o3a-r3 as 3a's candidate for RB-6c.**
  - Recommended: RB-6c takes `b1/c3a/commit-id.txt` (5f29310f) and the development expected file as listed.
  - Alternative not taken: none; o3a-r3's two rows aborted.

## 7. Departures and record slips

- No DEPARTURE line was needed; actions-v13.log from L5138 has no FAIL or REFUSED line.
- No by-hand dotnet or node; no fetch (ls-remote only); no background loop or poll.
- Nothing was written outside sjl-rest2 by hand. mk-tree's objects went to the shared store, under ruling (xxx).
- **Re-run guard outputs.** The first pathguard and msgcheck outputs (18:13:23Z) carried one extra `rc=` line added by
  my own echo. Both were re-run in the scripts' own form before listing (L17).
- **Unchanged-file listings.** src-r4's twelve files were all listed, the nine unchanged ones included, because their
  path is new. The previous remakes listed only their changed files.
- **config-v13.sh read as text.** Two lines of config-v13.sh were read as text with grep to stdout, to keep the new
  comments clear of LABELS and MODEL_RE. Nothing was sourced. This is recorded at L14 as a reading, since the brief bars
  any by-hand read of config-v13.sh into a shell.
- **A sibling file during the backup.** Rewriting the backup's files.txt went through a sibling `files.txt.new` and
  `mv`, inside `b1/notes/RB-6b2-backup` (L33). This was not a .tmp file and was not outside sjl-rest2.

## 8. Files (sums in the cont list; this stage's batches at 18:09:05Z, 18:12:49Z, 18:13:47Z, 18:17:03Z, 18:24:53Z and the close)

- **`rb6a/`:** `design-3a-corrections-2026-12-14-rb6b2.md` 50358184, `MANIFEST-rb6b2-corrections.sha256` 048e5cf6.
- **`b1/c3a/`:**
  - `src-r4/` (12 files), `src-sums-o3a-r4.txt` 3ad69466, `line-ends-o3a-r4.txt` 057a1808,
    `design-check-o3a-r4.md` df69f106;
  - `mk-tree-o3a-r4.txt` f67e0d07, `o3a-r4.diff` bcaab6e0, `o3a-r3-to-o3a-r4.diff` eb45c055;
  - `pathguard-o3a-r4.txt` 5ff7680f, `greps-o3a-r4.txt` d37857b3, `msgcheck-o3a-r4.txt` e1302130;
  - `commit-id-o3a-r4.txt` e0cb9676, `commit-id.txt` e0cb9676;
  - `compile-3-command.txt` baff4ead, `compile-3/` (hashes fe8d70df);
  - `cleanup-after-compile-3.txt`, `cleanup-after-dev3.txt` 80b0dbc4.
- **`b1/dev/`:** `c3a-dev3/` (hashes 6651d690), `c3a-dev3-devcheck.txt` a7dbf825, `c3a-dev3-devcmp.txt` 7f19f26e.

## 9. Backup and final state (after the push; L31-L36)

- **Backup commit** `6df6f7ce2d00bc696a25dd6c6524230fde0d506d`:
  - tree `15d45a39`; parents 720c654c (the previous tip, read by ls-remote) and R1 c1874347;
  - pushed by backup-v13.sh as a fast-forward 720c654c..6df6f7ce; ls-remote after is equal;
  - 145 files, all under sjl155-backup/, each blob equal to `b1/notes/RB-6b2-backup/staged-sha256.txt` (f750f665);
  - push output `backup-push.txt` cfbcb45c.
- **The first hygiene check failed.** `hygiene-no-push-1.txt` read "HYGIENE FAIL rb6b-wf-output.md: a model identifier".
  - That workflow output file was dropped from the backup; it stays cont-listed at bcbb21af.
  - The second check was OK (`hygiene-no-push-2.txt`), and nothing was pushed in between.
- **What the backup holds.** The backed-up log is lines 1-32 (L34 corrects L33's '1-34'). The backed-up report is
  sections 0-8 (bfb9e229).
- **The close batch** (18:28:01Z) listed the backup records and the in-stage running-stages copy (767cd9eb). The cont
  list is now `22f8f098…` (564 entries). running-stages.txt reads `none 2026-12-14T18:28:02Z` (fe3fc3e3). This log and
  this report are not listed; the next stage lists them.
- **Final state:**
  - main 18345e2b, porcelain 0; worktree [sjl-15-5] = R1 c1874347, 0 lines;
  - o3a-r4 and the superseded f1460ed0, c51323ad and 06f3935a are dangling;
  - gated.txt none; nothing running; build tree, suite and staging absent;
  - actions-v13.log L5138-L5426: 241 V13CHECK, 48 HASHCHECK, 0 FAIL/REFUSED/DEPARTURE.
- **Next:** RB-6c (the allow file and gated steps a-e on o3a-r4), with SP-C1's scan if the session takes it. NEXT_Q
  Q-155-84.

## 10. Review fixer (appended 2026-12-14; sections 0-9 above are unchanged; the log's lines 37-59 on are the fixer's)

Three review lenses on o3a-r4 5f29310f: design-fidelity (2 nits), marked-points (1 nit) and checks-and-procedure
(1 should-fix, 2 nits). Each finding was checked against the files, read only. No build, launch, mk-tree, compile,
development or gated check was run, and no output, hash or object changed. **o3a-r4 stays
`5f29310febd6af69c74d0ea2c8cd5879475a066f`** (tree f469f444). `b1/c3a/commit-id.txt` (e0cb9676) stands. Checks left for
3a: compile c3a-compile-4..6; development none.

| Finding | Holds? | Record | Drafted |
|---|---|---|---|
| Two Resolutions.cs comments (L288-292, L364-365) say a holder's chain is always compared. The code compares it only at BlockFunction-first references (design-fidelity nit 1) | yes [code] | CORRECTION 1 | RB-6b2 SI-1: no remake; fold into a later remake made for another cause |
| design-check-o3a-r4.md section 4 cites RES L512-519 for CreateHolderArguments, which starts at L508 (design-fidelity nit 2) | yes (precision) | CORRECTION 2 | RB-6b2 SI-2 |
| A chain ending Partial at an existing arrow eval shadow leaves the ending boundary uncompared (marked-points nit) | yes [code]; effect inference | CORRECTION 3 | RB-6b2 SI-3; Q-155-84 conditional |
| rb6b-wf-output.md dropped from the backup with no session point (checks should-fix) | yes for the missing point. (xlvi)(3) names the previous stage's log and report, which the backup carried | CORRECTION 4 | RB-6b2 SI-4 (= SP-C4) |
| The 18:11:01Z edit to FastFunctionScope.cs had no reading line before it (checks nit 1) | yes | CORRECTION 5 | RB-6b2 SI-5 |
| The grep of config-v13.sh was recorded as a reading, not ruled (checks nit 2) | yes, as a point to rule | CORRECTION 6 | RB-6b2 SI-6 |

**More on CORRECTION 3.** An eval shadow of `arguments` is made only by ArgumentsChain (Resolutions.cs L491). The base's
TryResolveEvalShadow excludes `arguments` (VisitIdentifier.cs L37). So the boundary that ends a chain was compared when
the earlier walk made its shadow, against that walk's own reference. The exception is a holder walk whose holder has no
BlockFunction-first reference (C-1). The limit is inherited from design-3a 3.3's check (M2, `complete: false`). No
development input reaches it.

**Corrections to this report's text** (lines 1-203 are not rewritten):

- Section 3: in the table row "`CheckCrossedBoundaries`' comment points to it", that comment and CheckHolderChain's
  overstate the coverage, as CORRECTION 1 states. "Partial: half 1 only" carries CORRECTION 3's limit.
- Section 6 gains **SP-C4**, the workflow output file and the backups. This is RB-6b2 SI-4.
  - Recommended: leave `s155/*-wf-output*.md` out of the backups, as every earlier backup did. Keep them cont-listed in
    the scratchpad.
  - Alternative not taken: carry a masked copy under a new dated name in the next stage's backup.
- Section 7 gains two slips:
  - The 18:11:01Z doc-comment edit was read and made in the same step. No reading line came before it.
  - The compile end line (L20) and the cleanup record's birth share the second 18:16:53Z.
  
  Its "config-v13.sh read as text" bullet is for the session to rule (RB-6b2 SI-6).
- Section 9: the drop of rb6b-wf-output.md is SP-C4 above.

**Proposed sequence (the session's):**

1. Rule SI-3. Ask Q-155-84 only if the session does not take SI-3's recommendation.
2. Rule SI-4 and SI-6.
3. Record SI-1, SI-2 and SI-5.
4. Go to RB-6c on `b1/c3a/commit-id.txt` (o3a-r4). Put SP-C1's and SI-3's shapes in the step-e scan.

NEXT_Q: Q-155-84 is drafted, conditional and unasked. Q-155-78 and Q-155-81 stay drafted and unasked. The next new
number after Q-155-84 is Q-155-85.
