# RB-15 report: commit 3c's candidate o3c (SJL-15.5 B-1 redo)

Stage RB-15 (B1_STAGE=RB-15). Its first step was the source writer (log lines 1-20), followed by a review that held.
This report covers the implementer step, log line 21 on. Every figure comes from a file named here. Paths are relative
to `s155/` (= `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155`) unless they are given in full. The step log is
`b1/notes/RB-15-actions.log`. Its own lines are cited as "log line n", and `b1/notes/actions-v13.log` lines as "AL Ln".

## 0. Result

**No stop. No owner question. Nothing committed.**

- **Candidate:** `o3c = d34e52793775c712051de3f35d6d5c58d8543108`.
  - Tree `d28b01d06aba7a8d4b50a0251f81e4eda8b4493a`.
  - One parent: R3 `f711a2b02da8036ccb28cb61110dc5f4b7db6e76`.
  - It is in no branch (dangling). Its id is in `b1/c3c/commit-id-o3c.txt` (`b156f034`).
- **The three checks, each as predicted:**
  - `c3c-compile-1`: 0 warnings, 0 errors.
  - `c3c-dev1`: CLEAN, every row as at c3b-dev2. The one bundle-probe move is the designed V010-FF4 `"2,2"` -> `"2,1"`.
  - `c3c-diag-1` (135a): all 25 DECISIVE and EXPECT rows give node's answer. The 5 DIAG rows were recorded at the
    design's predicted answers.
- **Not done:** no gated step a-e, no allow file filed, no commit, no branch move. `sjl-15-5` = R3, never pushed.
- **Budgets for 3c (spent / allowed):** compile 1 of 6, development 1 of 3, diag 1 of 1, modules 0 of 0.

## 1. Re-entry and the stage's frame

- **Re-entry** (log line 22; read 2026-12-15T18:34:49Z-18:34:51Z): every input was at the sum the brief states. The
  sums are listed in that log line.
  - Lists: v13 list `c67f0b3d` (= B1_LIST_SHA256), `-c` 0 not OK. Cont list `fd2d549e`, 1576 entries, cont-check OK
    (AL L11106-L11107).
  - Machine: gated.txt `none 2026-12-15T13:11:49Z`; live empty (AL L11103-L11105).
  - Repositories: worktree `sjl-15-5` = R3 `f711a2b0`, status 0 lines. broiler.js `18345e2b` and Broiler.VM `731c0afc`
    clean.
  - Backup branch `03bb0abf` (ls-remote, no fetch).
- **running-stages.txt:**
  - The source writer's RB-15 row (`94327c41`) was copied as the S-7 copy
    `b1/c3c/read/RB-15-impl-running-stages-94327c41.txt`. That copy is cont-listed in the 18:35:32Z batch (log line 24).
  - The file was then rewritten in table form with first column RB-15, naming this step (`f13827fa`, log line 27). The
    READING line came first (log line 25).
- **B1_STAGE = RB-15:** the source writer's READING (log line 3) applies. RB-15 is a stage of its own, as RB-9 was for
  3b's candidate. prestart accepted it at the dev launch.

## 2. The source (made by the source writer, reviewed; unchanged here)

- **The five declared paths** (design 3.0, option 1), at `b1/c3c/src`, with `src-sums-o3c.txt` (`ce3d0870`, `-c` 5 OK):
  - `Declarations/FastCompiler.CreateFunction.cs` `39468fa9`
  - `FastCompiler.cs` `028dce04`
  - `Statements/FastCompiler.VisitBlock.cs` `4defa928`
  - `Syntax/FastCompiler.ModelFacts.cs` `ce8f092c`
  - `Syntax/FastCompiler.Resolutions.cs` `25094aef`
- **Records:** `paths.txt` `3e81cf4e`, `deleted.txt` (empty), `message-3c.txt` `7d248740`, `design-check-o3c.md`
  `35784161`, `rescan-o3c.md` `032b0d3b` with `rescan-o3c-cross.txt` `39c107f1`, `line-ends-o3c.txt` `8b8674df` (RESULT
  OK), `src-vs-r3.diff` `8456eec5`, `keyform-o3c.md` `a20f86ca` with `.txt` `7f82b2e8`, and `q-155-101-draft.md`
  `15b14399`. All of them, the R3 copies under `read/r3` and the S-7 copy are cont-listed in the batch of
  2026-12-15T18:35:32Z, before mk-tree (log line 24; AL L11108-L11186; cont list `908f048b`, 1600 entries).
- **Count correction** (log line 30): `src-vs-r3.diff` holds **+223/-55**, not the +196/-49 that the source writer's
  log line 13, `design-check-o3c.md` L31, the brief's source summary and this step's mk-tree PREDICTION gave.
  - Per file: CreateFunction +58/-12, FastCompiler +20/-34, VisitBlock +27/-1, ModelFacts +115/-5, Resolutions +3/-3.
  - These are equal to git's numstat of R3..o3c.
  - The bytes are unaffected: every o3c blob equals its reviewed src file.
- **The review's nit:** `ParameterNamesOf` is left in place and is no longer read. This needs no fix at 3c. It is
  recorded for the cleanup, as `design-check-o3c.md` section 5 item 3 says.

## 3. The candidate o3c (log lines 28-30)

- **mk-tree:** run at 2026-12-15T18:36:24Z.
  - The chain was src `-c` 5 OK, then lib, lib, the pair lib+mk-tree-v13.py, lib (AL L11190-L11194), then
    `clean-env - python3 -I -B mk-tree-v13.py`.
  - Its output went by `2>&1 | tee` into `b1/c3c/mk-tree-o3c.txt` (`857234b8`): `mk-tree-v13.py: 5 OK` and
    `d34e5279... d28b01d0...`.
  - The worktree's HEAD and status were unchanged before and after.
- **Object checks:**
  - One parent, R3.
  - `branch -a --contains` gives 0.
  - The message is cmp-equal to `message-3c.txt`.
  - 0 blob mismatches against src. A first try used relative paths that git resolved under the worktree; the retake
    used absolute paths (log line 29).
- **Diff:** `b1/c3c/o3c.diff` (`dc236925`, 534 lines) shows 5 M, all under `Broiler.JS/Broiler.JavaScript.Compiler/`.
- **Old member names:** `git grep` of `HasUseStrictDirective` and `IsUseStrictDirectiveLiteral` in o3c's tree finds 0
  code hits (R3 has 1 + 5). The 2 docs hits are the correspondence rows that name FF1's old member; they are the same
  at R3.
- **Guards** (AL L11195-L11203, every line OK):
  - `pathguard-o3c.txt` `4428718d`, with `--folder Broiler.JS/Broiler.JavaScript.Compiler/`: rc 0, `5 changed, 5
    declared (incl. 0 deleted)`.
  - `greps-o3c.txt` `d37857b3`: rc 0, all five none.
  - `msgcheck-o3c.txt` `e1302130`: rc 0, (1)-(5) OK, labels none. trailers.txt `46abfaae` was HASHCHECKed first.
- **Listed after mk-tree:** the batch of 2026-12-15T18:37:43Z (log line 32; cont list `392487b9`, 1607 entries).

## 4. c3c-compile-1 (log lines 31-38)

- **Command file:** `b1/c3c/compile-1-command.txt` (`cbf431e5`) is c3b's `compile-2-command.txt` with only the commit,
  the out folder and the label changed. 10 of its 44 segments differ. The READING came first (log line 31).
- **PREDICTION** (log line 33): 0 warnings and 0 errors.
- **LAUNCH** (log line 34) ran in the foreground.
  - Gate PASS at 2026-12-15T18:37:59Z.
  - `runs.tsv` rc=0, wall=102.3s.
  - `.out.txt`: `Broiler.JavaScript=0 Compiler.Tests=0 Parser.Tests=0 Integration.Tests=0 shutdown=0 warnings=0
    errors=0`.
  - `diagnostics.txt` has 0 lines. `hashes.txt` is `8ea35d93`.
- **As predicted.** Cleanup: `cleanup-after-compile-1.txt` `e1ac2b4f`. Batch: 2026-12-15T18:40:14Z.

## 5. c3c-dev1 (log lines 39-48)

- **Form:** as design 7.4 sets it.
  - `B1_DEV_SNIPPETS` = snippets-d-82, with `b1/c3b/expected-snippets-3b-dev.tsv` (`43e835d5`) unchanged.
  - B-1 probes b1probes-86, with 105a's five options and `--commit-id 3c`.
  - The launch label was `dev-c3c-dev1`, with B1_STAGE=RB-15.
- **PREDICTION:** log line 39.
- **Run:**
  - Launched at 2026-12-15T18:41:03Z by the detached launcher, pid 22762.
  - Gate WAIT 10 s, then PASS at 18:41:13Z. Exit rc=0 at 18:45:35Z. `runs.tsv` wall=260.8s.
  - `hashes.txt` `9181b5ee`; check-step.rc 0; build warnings 0.
- **Wait form** (log lines 42-43): one foreground `timeout 590 tail --pid=22762 -n 0 -f b1/notes/trailers.txt | wc -c`
  call, rc 0. No /dev/null, no loop.
- **devcheck** (AL L11333-L11336) gave **Result: CLEAN**, written to `b1/dev/c3c-dev1-devcheck.txt` (`736cb8fc`).
  - 26 DECISIVE and 106 EXPECT rows are EQUAL, and 17 DIAG rows are recorded.
  - B-1 probes: 85 MATCH, 0 DIFF, and 1 EQUAL to the reference (ff2-arrow-destructured, read `undefined`, commit 3c).
  - Exception lines 0, build warnings 0.
  - Its 155 non-comment lines equal c3b-dev2's, except that the b1-probe line reads "commit 3c".
- **V-1:** every snippet output reads `# exit=0`, except 3b-17. That one is the admitted TypeError, exit 1, under 126a:
  a JS exception, not an abort. No output holds a Stack overflow, Aborted or System.*Exception line.
- **devcmp** against c3b-dev2 (AL L11337-L11340): `b1/dev/c3c-dev1-devcmp-c3b-dev2.txt` (`8189e2df`), **DEVCMP
  DIFFERENT** in exactly two places:
  - `probes-bundle/answers.tsv` L128 and `probes-bundle/transcript.txt` L254, each V010-FF4 `"2,2"` -> `"2,1"`.
  - This is FF4's designed move: design 3.2 and section 9 step d, allow-draft row 1.
  - The other 87 files are EQUAL.
- **As predicted** in every row. Cleanup: `cleanup-after-dev1.txt` `e7e29024`. Batch: 2026-12-15T18:47:18Z.

## 6. c3c-diag-1 (135a; log lines 49-56)

- **Command file:** `b1/c3c/diag-1-command.txt` (`1f967e44`) is c3b's `diag-1-command.txt` (128a's form, (lxiv)) with
  these changes: the commit, the label, the out folder, `N=rb14/snippets-3c` checked by its own MANIFEST, the 30 names,
  and `ns = 30`. 14 of 50 segments differ. The READING came first (log line 49).
- **PREDICTION** (log line 51) names each row's predicted answer.
- **Run:**
  - Gate PASS at 2026-12-15T18:48:09Z; `runs.tsv` rc=0, wall=94.7s.
  - `.out.txt`: `c3c-diag-1 build=0 snippets=30 shutdown=0 warnings=0 errors=0`.
  - `snippets-sha256-check.txt` 30 OK. `hashes.txt` `b130684c`.
- **Reading:** `b1/c3c/diag-1-reading.md` (`42ce7004`), row by row against node's answers (`75a867ed`):
  - All 25 DECISIVE and EXPECT rows are **EQUAL** to node's answer.
  - The DIAG rows 3c-06, 3c-14, 3c-25 and 3c-29 give node's answer.
  - The DIAG row 3c-19 gives `undefined:undefined` where node gives `5:6`. This is R-3c-1, the kept wrong answer the
    design predicts; it goes to 3d.
  - Each of the 30 out files hashes equal to `expected-rows.tsv`'s predicted-3c v13-row sum. Exactly the 9 unmoved
    rows equal the predicted-3b sum.
- **As predicted.** No design revision and no stop. Cleanup: `cleanup-after-diag-1.txt`. Batch: 2026-12-15T18:50:55Z
  (cont list `cce4f009`, 1618 entries).

## 7. Slips of this step (each with its DEPARTURE line, recorded at once)

1. **A transient file and a process substitution** (log line 26; AL L11187-L11189). `running-stages.txt.w` was written
   while drafting the rewrite and removed at once. A read-only cmp over two process substitutions followed. The
   rewrite then went straight to the file.
2. **A stray file and typed figures** (log lines 44-45 and 58; AL L11341-L11348 and L11478-L11480).
   - The read call after devcheck wrote `b1/c3c/x-unused` with `> ... 2>&1`. It was removed at once.
   - The first dep call was refused because its event stamp was one second old (AL L11341-L11342).
   - The second dep text typed two figures that were never read. A third dep corrected them to 155 lines, 12148
     bytes. Log line 44's own stat read gives the mtime, 2026-12-15T18:46:01Z.
   - Log line 44 wrongly says the refused dep was recorded. Log line 58 and a fourth dep (AL L11478-L11480) correct
     it.
   - Comparison retaken by a python read that wrote nothing.
3. **A stray read-only `<(echo)`** (log line 57; AL L11475-L11477). Nothing was written. The FAIL count was retaken by a
   pipe: 0.
4. **Guessed log-line citations in this report's draft:** found by reading the log before the report was listed, and
   corrected after a READING line (log line 59; the fourth dep's item (b)).
5. **Not this step's own slip:** the source writer's diff counts (section 2), corrected at log line 30.

No result depends on any of them. Proposed: accept them as late departures, with no retake, as (lxix)(4), (lxxi)(4)
and (lxxiv)(4) did.

## 8. Session items (drafted; none decided here)

- **RB-15 SI-1:** accept section 7's slips as late departures, with no retake. *Not taken:* retaking any check (no
  output depends on them).
- **RB-15 SI-2:** take log line 30's count correction as the record. `design-check-o3c.md` and log line 13 are
  cont-listed and are not rewritten. *Not taken:* re-hashing the design check.
- **RB-15 SI-3:** RB-16's first cont batch lists:
  - this step's final log and this report;
  - the RB-15 backup records;
  - a dated copy of `b1/notes/plan.md`;
  - the S-7 copy of running-stages taken at the close.
- **NEXT_Q:** Q-155-101 is held (contingent). The next new number is Q-155-102. No question is drafted.

## 9. Facts for the gated stage RB-16

- **Candidate to gate:** o3c `d34e52793775c712051de3f35d6d5c58d8543108`, tree `d28b01d0`, from
  `b1/c3c/commit-id-o3c.txt` (`b156f034`, `3c<TAB>d34e5279...`).
  - RB-16's commit folder files its own `commit-id.txt` as a byte copy of it. This follows (lxv), RB-10 and RB-11.
  - The message is `b1/c3c/message-3c.txt` (`7d248740`).
  - The paths are `b1/c3c/paths.txt` (5), with `deleted.txt` empty.
  - The parent is R3, a docs-only commit over 3b `541ebb42`. v13 fix 10's `DOCS_HOP_ONE_IDS="3c"` lets 3c stand over
    exactly that one hop: the dry `docs_hops WT f711a2b0 541ebb42 3c` gave rc 0 with one hop
    (`v13/work/fix10-dry/docs-hops-r3-3c.txt` `b396205b`; records L1115).
  - A3_PREV is `b1/c3b-r` (3b's committed gated folder, whose step-d rows are `a768671a`).
- **Allow file (134a: the draft `rb14/allow-prev-3c.draft.tsv` `aaad611f` stands):** two rows, filed as the two data
  rows without the draft's comment lines, as `b1/c3a-r/allow-prev.txt` is. `keyform-o3c.md` (RESULT OK) shows that
  both keys use c3b-r's key form and that the previous answers are byte-equal to c3b-r's rows L213 and L38172.
  - Row 1: `d  d|probe|V010-FF4  "2,2"  "2,1"`. Admitted against the reference at admit-v13.tsv L2258.
    c3c-dev1's bundle probe printed `"2,1"` (section 5).
  - Row 2: `d  d|vec|semantics/scopes/ff4/0002  classified-divergence|value: str:"2,2"  match (divergence no longer
    holds)|value: str:"2,1"`. Admitted at L2148 (glob).
  - **Open:** the vector's exact new string is printed only by step d. The development checks run no vectors.
- **Step predictions** (design 9, under 134a's option 1):
  - Against `$REF`:
    - a: `stop=0 note=1374 rows=213926`
    - b: `stop=0 note=700 rows=107196`
    - c: `stop=0 note=0 rows=7552`
    - d: `stop=0 note=191 rows=111716` (189 against `$REF`: 3b's 187 plus V010 and ff4/0002; 2 against 3b, allowed
      by allow-prev rows 1-2)
    - e-eval-neg: `stop=0 note=0 rows=694`
    - e-annexb-neg: `stop=0 note=0 rows=2102`
    - e-class-neg: `stop=0 note=0 rows=5924` (its 33 failing rows as at 3b)
  - Against 3b, steps a, b, c and e are equal row for row.
  - c3c-dev1 supports d's snippet and probe rows. The 82 snippets and 86 B-1 probes are unmoved against c3b-dev2, and
    the bundle's only move is V010.
  - Any other move, at any step, stops (131a).
- **Step c:** from 3c on there is no leniency (90a's end; 131a). A timing-only fail-then-pass stops after the rerun.
  - The question for that case is `b1/c3c/q-155-101-draft.md` (`15b14399`), both forms with placeholders. It is filled
    from `c/check-step.txt`, `c/timing.txt` and the `c-35c` files. It stays held unless step c stops on timing alone.
  - Design 6's history: 2 of 8 redo takings failed once and then passed.
- **Not yet seen at 3c:** step d's vector string for ff4/0002, and the e populations. The 30 diag drafts are no step
  input (135a: "step d's inputs stay as they are").
- **Budgets left for 3c:** compile 5, development 2, diag 0, modules 0.

## 10. Close

Section 10 is written before the backup. The backup, the close batch, running-stages `none` and the final state are
recorded in the log after it, and section 11 below is appended after the push.

## 11. Backup and close (appended after the push)

- **Backup push** (log lines 61-64; the report's sections 0-10 are in it as they were):
  - Made by `backup-v13.sh`; the hygiene check passed with `--no-push` and again at the push.
  - Backup commit `6ce7428910cfbceeef76f9133f9175eef5c93ffb`, tree `c107cdbf`.
  - Parents: `03bb0abf` (the previous tip) and R3 `f711a2b0`.
  - Pushed `03bb0abf..6ce74289`, a fast-forward. ls-remote after the push gives `6ce74289`.
  - 200 files, all under `sjl155-backup/`, with 0 wf-output paths.
  - Records: `b1/notes/RB-15-backup/` (message `e62cb544`, files `ef56b33d`, staged sums `0f69af59`, hygiene
    `afdf42a9`, push `d57d9ce9`).
- **Close batch** 2026-12-15T18:54:55Z (log line 65): the five backup records and the in-stage running-stages copy
  `b1/c3c/read/RB-15-close-running-stages-f13827fa.txt`. Cont list `32819964`, 1624 entries.
- **running-stages.txt:** `none 2026-12-15T18:55:02Z` (log line 67).
- **A fourth late DEPARTURE** (AL L11515-L11517; log line 68) covers three `sleep 1` calls that were not logged with
  their call. Like section 7's, it is proposed for acceptance with no retake.
- **Final state** (log line 68):
  - Worktree = R3, clean. o3c is dangling.
  - Live empty, gated none.
  - No build tree, staging folder or stray file.
- **Next stage's first batch** (RB-15 SI-3) lists:
  - this log and this report as they stand at the close;
  - a dated copy of `b1/notes/plan.md` (backup-v13.sh appended its push line to it at 2026-12-15T18:54:24Z);
  - the S-7 copy of running-stages `none`.

## 12. Review fixer (appended after the review; log lines 71 on)

The three review lenses found no defect of o3c's behaviour and nothing that stops. o3c `d34e5279` stands as made
(dangling, one parent R3). No output, hash, object, commit or branch was changed, and no check was run.

- **Findings, each checked** (log lines 77 and 85):
  - `ParameterNamesOf` unread (design-fidelity nit, code-soundness nit 1): holds; already in section 2. Carried item.
  - `sloppyFacts` repeats the facts lookup, CreateFunction.cs L354 against L94 (code-soundness nit 2): holds. Carried.
  - R-3c-2 traced (code-soundness nit 3): holds as a code reading (the initial yield at L477-L478 comes before the
    body at L480). Its node and R3 answers are the reviewer's reading, not run. Nothing moves at 3c.
  - Section 8's SI-3 is out of date (should-fix 1): holds. CORRECTION 2; replaced by fix SI-2.
  - The mk-tree PREDICTION's figure and stop clause (should-fix 2): holds. CORRECTION 1; late DEPARTURE AL L11543.
  - The command files' write stamps and the shared batch line (nit): holds. CORRECTION 3; late DEPARTURE AL L11546.
    compile-1-command.txt was written at 2026-12-15T18:37:31Z, diag-1-command.txt at 2026-12-15T18:47:37Z (stat).
  - The admit file to cite (design-fidelity note 5): `v13/scripts/admit-v13.tsv` `fec84c53`. CORRECTION 6.
  - The RB-9c/RB-10/RB-11 wait form with /dev/null: the form their briefs allowed (AL L9377). No DEPARTURE; fix SI-5.
- **Corrections to this report** (the log's CORRECTION lines govern):
  - Section 7 item 5: the miscount is the source writer's, but the PREDICTION's unread repetition of it and the stop
    not taken are this step's own (CORRECTION 1).
  - Section 8 SI-3 and section 11's last item: replaced by fix SI-2 (CORRECTION 2).
  - Section 9: "admit-v13.tsv" is `v13/scripts/admit-v13.tsv` `fec84c53` (CORRECTION 6).
- **Late DEPARTUREs** (AL L11541-L11552, each after its pair lib+lib): L11543 and L11546 (the implementer's, found at
  review); L11549 (the reviewers' `.rv-a` file and one read-only process substitution); L11552 (the fixer's own
  approximate stamp in L11546's text).
- **Session items drafted** (log lines 86-93; none decided here):
  - fix SI-1: accept the PREDICTION and stamp slips as late departures, no retake. A retake would remake the same tree
    and answers and needs a diag budget beyond 135a's one.
  - fix SI-2: RB-16's first batch lists this log and this report as they stand at the fixer's close, a dated copy of
    `b1/notes/plan.md`, RB-16's own S-7 copy of running-stages and any RB-15 wf-output file. Everything else of RB-15
    is listed already and only HASHCHECKed.
  - fix SI-3: three carried items for 3d or the cleanup (delete `ParameterNamesOf`; reuse `facts` at L354; add the
    traced input to R-3c-2's record). No change to o3c.
  - fix SI-4: RB-16 cites `admit-v13.tsv` `fec84c53`.
  - fix SI-5: a records reading on the old wait form, no DEPARTURE.
  - fix SI-6: accept the reviewers' and the fixer's own slips as late departures.
- **NEXT_Q:** no owner question. Q-155-101 is held; the next new number is Q-155-102.
- **Close:** the fixer's closing backup, its close batch, running-stages `none` and the final state are in the log
  after this section.
