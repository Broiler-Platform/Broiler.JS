# SJL-15.5 B-1 redo: v13 fix 11 (answer 136a, ruling (lxxvii)), fixer's report

This fix is on paper only:
- No gated run, build, launch, mk-tree or commit-candidate was run, and no dotnet or node was run by hand.
- No commit, branch move, push or fetch was made.
- `config-v13.sh` was never read by hand. It was hashed only, and the `bash -n` loops left it out.
- Nothing was written under `b1/c3c-g`, `b1/c3c`, `b1/c3b-r`, `$REF` or the worktree.

Paths are relative to `sjl-rest2/s155/` unless they start with `/`. "Log line T" means the line of
`b1/notes/v13-fix11-actions.log` stamped T; "actions L" means a line of `b1/notes/actions-v13.log`.

## 0. Result

- **New `B1_LIST_SHA256` = `3c875fddac70e06237b17a5870a35f623186bca3c1fbb46ab23697c2dc3f9a19`.**
  - It has 26 entries, and `-c` gives 0 not OK.
  - MANIFEST is `6c7894a967c80480b5b0bb6b42a4a64ad89e68d5be6f08b15aaffb7745de1eeb` (44 paths, 0 not OK).
  - The old list c67f0b3d is kept at `v13/work/list-c67f0b3d.txt`.
- **136a's change is made in `lib-v13.sh` and `commit-candidate-v13.sh`.** `run-step-v13.sh` got comments only.
  - `STEPC_OWNER_IDS="3c"` sits beside `DOCS_HOP_ONE_IDS`, with the dated text
    `v13/docs/stepc-owner-136a-2026-12-15.md` (280cdf1f) pinned by its sum.
  - `stepc_owner_expect` prints the owner record that a folder's figures give, and `stepc_owner` checks it.
  - commit-candidate maps c -> c-35c, as for 90a's fail-then-pass, only when `stepc_owner` accepts the folder.
- **No STOP and no owner question was needed.** `config-v13.sh` (b80deee2), `check-step-v13.py`, `admit-v13.tsv`
  (fec84c53) and the reference are unchanged.
- **One finding beyond the brief, carried narrowly and put to the session (section 2.4, session item 1).**
  - commit-candidate requires every step's `env.txt` to name the current list.
  - b1/c3c-g's a, b and c name c67f0b3d. Without a carry, 136a's route would stop again at commit-candidate.
  - Fix 11 therefore accepts that one named list (`STEPC_OWNER_PRIOR_LIST`) for steps a-c only, and only on the
    owner route.
- **Self-test:** new cases 9g-9s in section 9, commit-candidate's section, where the label map is tested (9e).
  - With the 9g-9p cases, the self-test text gave 56 PASS / 12 FAIL on the old lib and commit-candidate. It gave
    68 PASS / 0 FAIL on the first new pair.
  - The final text (9g-9s) under the final list gave 76 PASS / 0 FAIL.
  - The full self-test was not run (the Close runs it). Its predicted result is 841 passed, 0 failed.
- **Nits:** M-3 (run-step's header comment) is applied as comments only. The spill-gate comment is carried with its
  reason (section 3).
- **Dry reading on b1/c3c-g as it stands:** `stepc_owner` refuses with "stepc-owner.txt missing", rc 1. The record the
  session should file is `v13/work/fix11-dry/stepc-owner-expect-c3c-g-final.txt` (0dc57a39).
- **Cont list:** e6a61807 (1692 entries), after two batches. The backup is unchanged at ad3a6ea0, and nothing was
  pushed.

## 1. Re-entry and the first cont batch

- **State at re-entry** (log line 2026-12-15T20:20:59Z) was as the brief states:
  - main 18345e2b and Broiler.VM 731c0afc, both with porcelain 0;
  - `sjl-15-5` = R3 f711a2b0, clean; o3c d34e5279 dangling;
  - the backup ad3a6ea0 (ls-remote); gated `none 2026-12-15T19:45:27Z`; running-stages 13f385c3;
  - list c67f0b3d (26 OK); MANIFEST 525163c4 (44 OK); cont 6851d360 (1672); live empty.
- **S-7 and dated copies** (log 2026-12-15T20:21:31Z). Each is 0444 and cmp-equal to its source:
  - `b1/notes/v13-fix11-running-stages-13f385c3.txt`, made before the rewrite, with its two lines listed;
  - `v13-fix11-notes-plan-0b108579.md`;
  - `v13-fix11-plan-200962b9.md`;
  - `v13-fix11-records-230c12cc.md`.
  - **READING:** my first hash of `plan.md` (taken before the start line) printed baabc68c with 123 lines. At the copy it
    was 200962b9 with 124 lines, with stat mtime 2026-12-15 20:13:51.74. The copy is named by its own sum. Which bytes
    differ is not known.
- **running-stages.txt** was rewritten as the header plus a `v13-fix11` row, text `v13 fix 11 (136a)` (b974e0a6). It is
  left in-stage for the Close.
- **First batch** (2026-12-15T20:21:52Z; (lxxvi) SP-3/fix SI-4) listed seven entries:
  - `RB-16-actions.log` 26f8f00c and `RB-16-report.md` fde8a450;
  - the notes-plan copy and the S-7 copy;
  - `rb16-wf-output.md` 3e27be99 (out of backups);
  - the plan and records copies.
  - The cont list went 6851d360 -> 8fc91ad0 (1679). HASHCHECK was OK 7 of 7, at actions L11942, L11945, L11948,
    L11951, L11954, L11957 and L11960, each after its pair (L11933-L11960).

## 2. 136a's change (item 1)

### 2.1 What v13 checked before (log 2026-12-15T20:23:11Z, confirmed 20:23:29Z)

- **run-step-v13.sh reads nothing of its own commit folder's step c before d.**
  - Its head checks only the commit's commit-id.txt, 105a's list at d, the previous commit's folders, label map and
    hops, A3_ALLOW, and the disk, archive and suite.
  - `grep STEPC` over it gives only its writes (L609, L610, L618, L623) and the env line L67.
  - launch, prestart, wrap and run-v13 name no STEPC.txt.
  - So under (1)(a), d and the e steps already launch after c's stop, and **run-step was not changed in code.**
- **The c -> c-35c decision is commit-candidate L95-L100 only.** It acts on `fail-then-pass-90a` in `c/STEPC.txt`, which
  run-step writes only for 90a's commits.
- **b1/c3c-g today** fails commit-candidate twice over:
  - at L90: launch-events.log L284 reads `exit c3c-c rc=10`, which is not rc=0;
  - then at L100: step c's check-step.rc is 10.

### 2.2 The mechanism (diffs `v13/work/fix11-edit/lib-2.diff`, `commit-candidate-2.diff`, `run-step.diff`)

**`lib-v13.sh`** (e8e4b48b -> 8c2c336f, 347 -> 411 lines) gains a section after `docs_hops`:
- `STEPC_OWNER_IDS="3c"`, `STEPC_OWNER_ANSWER=136a`;
- `STEPC_OWNER_TEXT`: lib's folder `/../docs/stepc-owner-136a-2026-12-15.md`;
- `STEPC_OWNER_TEXT_SHA256=280cdf1f…`;
- `STEPC_OWNER_FILE=stepc-owner.txt`;
- `STEPC_OWNER_PRIOR_LIST=c67f0b3d…` (section 2.4).

`stepc_owner <commit folder> <id> [<UTC>]` prints one `stepc-owner OK` line with rc 0, or one `stepc-owner REFUSED:
<reason>` line with rc 1. Its branches run in this order, and each has its own text:
1. the id is not in `STEPC_OWNER_IDS` (3d-3g: "90a's end, the 35c/73a stop");
2. `c/STEPC.txt` does not read `stop`;
3. `c/check-step.rc` is not 10;
4. `c/check-stops.tsv` holds a stop key other than `c|TIMING_PROJECT|TIMING_FQN`, or none;
5. `c/timing.txt` does not hold the failed taking with its times;
6. `c-35c/hashes.txt` does not check;
7. the 35c rerun did not pass (c-35c check-step.rc not 0, or its timing outcome not Passed): "both takings failed";
8. `c-35c/STEPC.txt` is not run-step's stop-outside-90a line for the id;
9. the dated text is not at its pin;
10. the record is missing;
11. the record is not byte-equal to `stepc_owner_expect` (other figures);
12. the record is not at HASHCHECK OK (unlisted);
13. the record is not in a recorded cont list by `<UTC>` (`listed_by`).

The dispatch gains `stepc-owner` and `stepc-owner-expect`.

**`commit-candidate-v13.sh`** (374d92a7 -> 79dbdc83, 141 -> 165 lines):
- L90's exit-line check accepts `rc=10` for step c only when `c/STEPC.txt` reads `stop`. Its grep text is unchanged;
  the line carries the old `2>/dev/null` there, moved, not new.
- A new branch after 90a's handles step c at rc 10 with STEPC `stop`:
  - `dfirst` is the first `start` line of launch-events.log whose field is exactly `out=<commit folder>/d`, else now;
  - `stepc_owner "$CD" "$CID" "$dfirst"` runs, and its line is said;
  - then `LABEL[c]=c-35c` and `step c: answer 136a's owner record (commit <id>), label c -> c-35c`;
  - on refusal, `REFUSED step c: <its line>`.
- The list carry is described in section 2.4.

**`run-step-v13.sh`** (128f03b2 -> b0fd9318) changed in comments only (non-comment changed lines: 0):
- M-3 (section 3);
- a header note that it reads nothing of its own folder's step c;
- two comment lines at the `stop-outside-90a` case.

### 2.3 The record's exact form (`<commit folder>/stepc-owner.txt`)

The record is exactly 4 lines, TAB-separated, each ended by LF. `bash lib-v13.sh stepc-owner-expect <folder> <id>`
prints it:

```
commit	<id>	<commit40 = commit-id.txt field 2>
answer	136a	<abs path of v13/docs/stepc-owner-136a-2026-12-15.md>	<its sha256, the pin>
first	c	outcome=<c/timing.txt l.1>	duration=<l.1>	wideMs=<l.2>	baselineMs=<l.2>	ratio=<l.2>
rerun	c-35c	outcome=<c-35c/timing.txt l.1>	duration=<l.1>	check-step.rc=<c-35c/check-step.rc>
```

The session files it, lists it in a cont batch, and has a launch record the cont list before step d's first launch in
the folder.

For b1/c3c-g the record is `v13/work/fix11-dry/stepc-owner-expect-c3c-g-final.txt` (0dc57a39):
- `commit 3c d34e5279…`;
- `answer 136a <…>/s155/v13/docs/stepc-owner-136a-2026-12-15.md 280cdf1f…`;
- `first c outcome=Failed duration=00:00:15.5980000 wideMs=2956 baselineMs=315 ratio=9.4`;
- `rerun c-35c outcome=Passed duration=00:00:11.2530000 check-step.rc=0`.

These are the same figures as `b1/c3c-g/c/timing.txt` (99f2dd05), `c-35c/timing.txt` (e86664ea) and
`c-35c/check-step.rc`.

The dated text `v13/docs/stepc-owner-136a-2026-12-15.md` (280cdf1f, 63 lines) holds:
- records L1131 (136a) and L1132 ((lxxvii)), cut mechanically and each grep -cxF-equal;
- the scope: 3c only; 90a unchanged; timing-only fail-then-pass; nothing taken changed;
- the record's form;
- what reads it.

### 2.4 Finding: the list check, and the narrow carry (log 2026-12-15T20:35:43Z)

**The finding.**
- commit-candidate L87 (pre-fix L84) refuses any step whose `env.txt` does not name the current `B1_LIST_SHA256`. No
  other v13 script compares an earlier step's list (grep at 2026-12-15T20:34:39Z).
- `b1/c3c-g/{a,b,c}/env.txt` name c67f0b3d.
- Any v13 change makes a new list. So after fix 11, b1/c3c-g would be refused at step a whatever the record says.
- (lxxvii)'s "3c continues in b1/c3c-g from step d (a, b, c and c-35c kept as taken)" could then not reach the commit
  that 136a names ("the stage goes on to d and the three e steps and the commit").
- No config, check-step, admission or reference change is needed, so it is not a STOP.

**The carry.**
- `STEPC_OWNER_PRIOR_LIST` is c67f0b3d, pinned, not "any earlier list".
- commit-candidate computes `carry` before the loop. It is set only when `c/STEPC.txt` reads `stop` and the id is in
  `STEPC_OWNER_IDS`.
- A step whose env.txt does not name the current list is accepted only if it is a, b or c and names the carry list. It
  is then logged as `step <s>: taken under the v13 list c67f0b3d…, which v13 fix 11 superseded; kept as taken (answer
  136a, ruling (lxxvii))`. Anything else keeps the old refusal.
- d and the e steps must name the current list.
- Between c67f0b3d and 3c875fdd, the code that a, b and c ran differs only in run-step's comments and lib's added
  section.

**Not taken:**
- leaving L87 as it is (136a's route would stop at commit-candidate);
- a retake folder (ruled out by (lxxvii));
- a general carry (any superseded list, any commit).

This is **session item 1**.

### 2.5 Alternatives not taken (the brief's)

- **A retake folder `b1/c3c-r`.** All seven steps would be taken again under the changed v13. A new timing taking could
  fail again, and a, b and c would be paid for again. (lxxvii) rules it out.
- **Widening `STEPC_90A_COMMITS` to 3c.**
  - It lives in `config-v13.sh`: a config edit, the STOP, and an owner question.
  - 136a does not widen 90a ("3d-3g keep 90a's end"), and 90a's scope is commits 1 to 3b.
  - It would also let run-step continue at c with no filed owner record.
- **A run-step gate holding d until the record is filed.** v13 never held d after c (2.1), and (1)(a) says change
  nothing there. The record is enforced at commit-candidate by "listed by step d's first launch".
- **Checking the record by its listing alone.** A record naming other figures would then pass, so its bytes are also
  checked.

## 3. Nits (item 2)

| Nit | Outcome |
|---|---|
| M-3 (fix 10 close, carried by (lxxii)(7)): run-step's header comment named only the merge and R1 for hops | **Applied, comment only.** Header L9 now reads "the merge and R1 before 3a, R2 before 3b, 97a; R3 before 3c, one hop, 130a, v13 fix 10". L13-L15 name `DOCS_HOP_IDS`/`DOCS_HOPS_MAX` for 3a/3b and `lib-v13.sh DOCS_HOP_ONE_IDS` for 3c, none touching `STEP_INPUT_PATHS`. Diff `run-step.diff` cbdf829c: 10 added, 4 removed, all comments. |
| The spill-gate comment rewording (RB-9c SI-3; ruling (lxv): "the spill-gate comment wording folds into any later remake only") | **Carried, not applied.** It is a comment in the compiler source, `FastCompiler.VisitCallExpression.cs` (committed in 3b, 541ebb42; RB-9c report L289, L331-L338). It is not in any v13 file. Changing it needs a source edit and a remake, and o3c's a, b and c are already taken. This part may not edit the worktree or commit, and (lxv) ties it to a remake. It goes to the next remake of a compiler commit (3d's candidate at the earliest). |

## 4. New v13 list and MANIFEST (item 3)

**Intermediate lists.** Both are kept and cont-listed:
- `535fce34` (log 2026-12-15T20:28:26Z): only selftest changed. It served the old-code harness.
- `c24b6808` (log 2026-12-15T20:33:14Z): before the list carry. It served the first new harness and the first dry
  reading. Its builds were renamed `list-intermediate-2-build.txt` and `MANIFEST-intermediate-2-build.sha256`.

**Final list `3c875fdd`** (log 2026-12-15T20:38:00Z). Against c67f0b3d, five sums differ:
- README.md 97f997e0 -> 9cb069a5
- commit-candidate-v13.sh 374d92a7 -> 79dbdc83
- lib-v13.sh e8e4b48b -> 8c2c336f
- run-step-v13.sh 128f03b2 -> b0fd9318
- selftest-v13.sh cb39e80d -> ac4e5ecd

**MANIFEST** went 525163c4 -> 6c7894a9: those five, plus spec-v13.md 7638a510 -> 47f9c5f0. MANIFEST keeps fix 10's 44
paths. The dated text is not a MANIFEST path: lib pins its sum and the cont list holds it.

**Unchanged:** `config-v13.sh` b80deee2, admit-v13.tsv fec84c53, check-step-v13.py, mk-admit-v13.py 9deef5bb and every
other file.

## 5. Self-test (item 4)

### 5.1 Where the cases sit

The new cases are in **section 9** (commit-candidate, which writes the label map; 9e tests 90a's c -> c-35c). Block
9g-9s comes after 9f. Section 7 (`stepc_decide`, 7d-7h) is unchanged, so 3a's continue-90a and 3c's stop-outside-90a
decisions keep their cases.

### 5.2 Fixtures

- `mk9o <name> <id> <timing|other> <passed|failed> [<a-c list>]` builds a, b, c and c-35c as run-step leaves a step-c
  stop outside 90a. The run's exit lines are a rc=0, b rc=0 and c rc=10.
- `rec9o` writes the record with the fixture's literal figures and the real dated text's path and sum.
- `list9o` lists the record and runs `cont-record`.
- `CC9` calls commit-candidate with the parent $C0. So a folder that passes the step loop is refused only at HEAD, and
  nothing moves in the throwaway worktree.

### 5.3 Cases (32 t calls; 752 -> 784)

| Case | Expectation |
|---|---|
| 9g | 3c, listed record: step loop passes; `step c: answer 136a's owner record (commit 3c), label c -> c-35c`; `step c: c-35c rc 0 …`; stepc_owner's OK line; the record cmp-equal to `stepc-owner-expect` (6) |
| 9h-9n | each rc 1 and its own branch's text: no record (missing), unlisted (HASHCHECK FAIL), ratio 9.4 (figures), listed after a `start … out=<folder>/d` line at now-1min (listing), both takings failed (both-failed), another stop key (stop-key), id 3d (id) (14) |
| 9o | 3b with 90a's `fail-then-pass-90a`, no record: maps through 90a as before (3) |
| 9p | run-step has no non-comment line that reads STEPC.txt: (a) "lets d launch" (1) |
| 9q | 3c on the owner route with a-c under c67f0b3d: passes with the carry lines (4) |
| 9r | the same with a-c under another list: refused by the list check (2) |
| 9s | 3b's 90a route with a-c under c67f0b3d: refused (2) |

### 5.4 Harnesses

Each harness ran the self-test's own text, not the full self-test:
- the setup (lines 1 to `L=$HERE/lib-v13.sh`, with the HERE line given as the real scripts folder);
- `CS` and `hashf`;
- sections 7, 8, 10 and 9.

It ran by sed into `bash -c`, in fake mode, with `python3 -B` and a `bash` function V13CHECKing lib, lib and the script
before each v13 script call. A DEPARTURE was written by `lib dep` before each run.

| Harness | Code | List | Result | Output |
|---|---|---|---|---|
| OLD (log 2026-12-15T20:28:26Z) | lib e8e4b48b, commit-candidate 374d92a7 | 535fce34 | **56 PASS, 12 FAIL**: 9g 1/5, 9h-9n reasons 0/7. Every owner folder was refused at L90's exit line. | `harness-old.out` f8329ca4, transcript b15f88c2 |
| NEW (log 2026-12-15T20:33:54Z) | lib 9252dea7, cc 0602941f | c24b6808 | **68 PASS, 0 FAIL** | `harness-new.out` 13df5d9e, transcript 1011ab8f |
| FINAL (log 2026-12-15T20:38:36Z) | lib 8c2c336f, cc 79dbdc83 | 3c875fdd | **76 PASS, 0 FAIL** (9q-9s included) | `harness-final.out` 20bb0725, transcript 5d0edc45 |

**9q-9s were not run on the old code.**
- lib and commit-candidate were already changed in place, and the harness needs the scripts folder itself.
- By reading pre-fix L84 (the list check comes before the exit line), 9q would give 1 PASS and 3 FAIL there. 9r and 9s
  would pass on the old code as well, since they test refusals that are unchanged.

**Predicted full self-test:** 841 passed, 0 failed (809 + 32). The run folders `v13/selftest/run-20261215T202758Z-1980`,
`-203324Z-7223` and `-203812Z-13246` are kept and unlisted.

## 6. Dry reading (item 5; `v13/work/fix11-dry/`)

| Call (record, not a check) | List | Result |
|---|---|---|
| `lib stepc-owner <abs>/b1/c3c-g 3c <now>` | c24b6808, then 3c875fdd | `stepc-owner REFUSED: <…>/b1/c3c-g/stepc-owner.txt missing (…)`, rc 1 (4a81c40a; equal under both lists). Every earlier branch passed. |
| `lib stepc-owner-expect <abs>/b1/c3c-g 3c` | both | the record in 2.3 (0dc57a39) |

Nothing was written under b1/c3c-g: `find -newermt` found 0 files, and `stepc-owner.txt` is absent. No HASHCHECK ran,
because the refusal comes first.

`paper-reading-c3c-g.md` (38067d4d) gives the paper reading.

**commit-candidate today** would:
- accept a, b and c through the carry (their env.txt name c67f0b3d; A3_PREV is b1/c3b-r and the allow sum fc2d2240 for
  all three);
- accept c's exit rc 10;
- refuse at step c: `stepc-owner.txt missing`.

**run-step at d** is not held back. Its own checks are those RB-16's steps passed, under the exported list 3c875fdd.

**Once the record is filed** byte-equal to 0dc57a39, listed, and cont-recorded before d's first launch:
- `stepc_owner` gives OK;
- when d and the three e steps are rc 0 under 3c875fdd, commit-candidate maps c -> c-35c and writes the label map
  `a a, b b, c c-35c, d d, e-* e-*`;
- a record listed after d's launch, other figures, or a later step under c67f0b3d is still refused.

## 7. Cont batches and scan

**Batch 2** (2026-12-15T20:39:45Z) listed 13 entries:
- the dated text;
- the lists c67f0b3d, 535fce34 and c24b6808;
- the file lists of pre-fix-11 (dcbcf148), fix11-edit (b5186dd6, 17), fix11-harness (4eefeafe, 30) and fix11-dry
  (32d75a27, 5);
- the final list and MANIFEST builds;
- the two final dry outputs and the paper reading.

The cont list went 8fc91ad0 -> **e6a61807 (1692)**. HASHCHECK was OK 13 of 13 (actions L11984-L12029: 33 V13CHECK, 13
HASHCHECK, 0 FAIL).

**Not listed** (left for the Close):
- this report and the log;
- the changed v13 files (v13-list paths; spec by copy, as fix 10's Close did);
- the three harness run folders.

**Scan** (log 2026-12-15T20:40:29Z) over 1576 files newer than 20:20:00:
- **Model-shaped tokens:** 0. A first pass matched the scratchpad path's own `-0/` and was corrected.
- **Address-shaped:** only selftest-v13.sh's 6 pre-existing fixtures, equal to the pre-fix copy, and the harness run
  folders' fixture identity (example.invalid, example.com).
- **Secret values:** no environment scan was made, under (lxxiv)(4)(e). No command printed or wrote any variable's value.

## 8. Departures, slips and corrections (all in the log)

- **Planned DEPARTUREs** were written by `lib dep` at the time, one for each of the three by-hand harnesses (actions
  L11963, L11968, L11977). Each names the self-test's own `2>&1` and `2>/dev/null` forms inside its text.
- **Late DEPARTURE** (log 2026-12-15T20:38:41Z): a stray read-only `cmp -s <(true) <(true)` loop, nine process
  substitutions. It wrote nothing.
- **Late DEPARTURE** (log 2026-12-15T20:43:26Z): this report's one-word count fix (648 -> 643) was made with
  `sed -i.unused`, against the rules.
  - It left a transient backup `s155/v13-fix11-report.md.unused` (0273eba0), which differed only in that line.
  - The backup was recorded and then removed.
  - Only this report, then unlisted, was touched.
- **CORRECTIONs:**
  - the plan line's "no new /dev/null" (the moved L90 grep; log 2026-12-15T20:31:15Z);
  - a typed `20:35:5xZ` stamp (log 2026-12-15T20:36:59Z);
  - the plan.md copy renamed to its true sum (log 2026-12-15T20:21:31Z).
- **Stated differences from the predictions:**
  - the OLD harness's own rc was 0, not the predicted 1, because its POST text ended with the echo (log
    2026-12-15T20:28:26Z);
  - the paper-reading file was recorded after it was written (RECORDED line).

## 9. For the session (recommendation first)

1. **The list carry (2.4).**
   - Recommended: rule that `STEPC_OWNER_PRIOR_LIST` (c67f0b3d, a-c only, owner route only) carries out (lxxvii)'s "a,
     b, c and c-35c kept as taken" and 136a's "and the commit".
   - Not taken: (i) no carry, which ends at a commit-candidate refusal; (ii) the retake folder; (iii) asking the owner
     first (draft below).
2. **The lib-held id set and text pin** (`STEPC_OWNER_IDS="3c"`, like `DOCS_HOP_ONE_IDS`).
   - Recommended: record that they carry out (lxxvii) as worded.
   - Not taken: the config route.
3. **"Listed before step d's launch" is proved against the first `start … out=<folder>/d` line, else now** (README
   R-33).
   - Recommended: the session lists the record, then launches d, in that order, under 3c875fdd. That way the stronger
     form applies.
4. **Filing for RB-16b:**
   - write `b1/c3c-g/stepc-owner.txt` cmp-equal to `v13/work/fix11-dry/stepc-owner-expect-c3c-g-final.txt` (a new file
     at a new path in the folder; nothing hashed is edited);
   - list it in a cont batch, with HASHCHECK before and after;
   - launch d with `B1_LIST_SHA256=3c875fdd…`.
5. **The slips** (section 8): accept them as late departures, with no retake.
6. **The Close:**
   - run README step 6 under 3c875fdd (predicted 841/0);
   - list this report, the log and the changed v13 files by copy;
   - keep the three harness run folders out of the cont list and the backup (as fix10-st was);
   - set running-stages to none after its S-7.

## 10. Owner question drafts

None is needed for fix 11 as made. Q-155-102 is a contingent draft, to be asked **only if the session declines item 1**
(not asked; asked text 643 characters):

> Q-155-102 (SJL-15.5, commit 3c, before step d). Your answer 136a continues 3c from step d and makes the commit.
> v13's commit check requires every step to be taken under the current script list. 3c's steps a, b and c (and the
> 35c rerun) were taken under the list that the fix for 136a replaced. How should the commit read them? Options:
> "Accept a-c as taken (Recommended)": the one replaced list is named and accepted for a-c of 3c only; nothing is
> rerun. "Retake 3c fresh": all seven steps in a new folder under the new list; the timing test may fail
> again. "Retake a-c only": a, b and c again in a new folder under the new list, then d and e.

## 11. Every file of this round, with sha256

| File | sha256 |
|---|---|
| v13/scripts/lib-v13.sh (411 lines) | 8c2c336f3fd2668aa7e6ff36a2b21df05985b3fc7a0fe59f7b0e80680806e236 |
| v13/scripts/commit-candidate-v13.sh (165) | 79dbdc8383d4dbe1d00043bebb560a441f05ffea4c9cd75fb7492157a14124db |
| v13/scripts/run-step-v13.sh (630) | b0fd9318ca8878580ddcc0af21392976fa5325b29fdf46e09f93dfbe6edeab91 |
| v13/scripts/selftest-v13.sh (2770) | ac4e5ecdd5f646cca84af50e82da3879135bab2034e4dd5f15d03a95a71485ca |
| v13/scripts/README.md (627) | 9cb069a542d8b45aa1153a186786a9d12b4323e88523a5b9f884236325e300cd |
| v13/spec-v13.md (1704) | 47f9c5f0bb37ebc4a68a1ea372d1bc4245cc7b14a2fdca64e8eda5184ca17716 |
| v13/docs/stepc-owner-136a-2026-12-15.md (63) | 280cdf1f503492e1fd7dd0841a2ba6f022be383f4a65a43c61571e432ad3cd4c |
| v13/scripts-sha256-v13.txt = fix11-edit/list-final-build.txt | 3c875fddac70e06237b17a5870a35f623186bca3c1fbb46ab23697c2dc3f9a19 |
| v13/MANIFEST.sha256 = fix11-edit/MANIFEST-final-build.sha256 | 6c7894a967c80480b5b0bb6b42a4a64ad89e68d5be6f08b15aaffb7745de1eeb |
| v13/work/list-c67f0b3d.txt | c67f0b3d9b035e58a1a049848e50bb39ac560633858021096143fa33d2d90407 |
| v13/work/list-535fce34.txt = fix11-edit/list-intermediate-1-build.txt | 535fce34bcc9e40bebe11c31ce27bce6c81f600ea91c4321575ed8bcc7c931bb |
| v13/work/list-c24b6808.txt = fix11-edit/list-intermediate-2-build.txt | c24b6808dda2e6cf6b29b265f2d5fddaa03f9cc21c79f1f83a876692db8cce6f |
| v13/work/fix11-edit/MANIFEST-intermediate-2-build.sha256 | 39321b070849f53aed280ee76e893519751fd1a66bfa0a93191b6d68c8c73993 |
| v13/work/pre-fix-11-files.sha256 (29) | dcbcf14816fcf0884f68355f5cccb4e320daa885d9c6239a04791d8d0800ad71 |
| v13/work/fix11-edit-files.sha256 (17) | b5186dd69ab2827047631419385c9d65d2609a4795557d8336d8f6216b4dd36f |
| v13/work/fix11-harness-files.sha256 (30) | 4eefeafed978f0939f725dd9e86c438052e27abfc0b86ea5780ced1b86ce5012 |
| v13/work/fix11-dry-files.sha256 (5) | 32d75a2749d8ac8d3d4dca46050a534a713d005b8572b5e264dd37c28595f4c5 |
| fix11-edit/selftest.diff, selftest-2.diff | 166b53de…, 00cb12a9ec0449d4a317572045b83f5d6b4a018eaa8d2920f6a2c81601bbab85 |
| fix11-edit/lib.diff, lib-2.diff | fe4e310e…, 1bb881611ae589445ae17021e6f8dc8d7d7fcba28b2333171ae04ff2fa504a80 |
| fix11-edit/commit-candidate.diff, commit-candidate-2.diff | bf802464…, aa95a7ae854961a3062293bb675486b0c537f7dbf747e89df24c3cb2484eef96 |
| fix11-edit/run-step.diff | cbdf829c1755cb08a12402fe947abd78efa6c5df0903c0ea2f3aaa3440843151 |
| fix11-edit/README.diff, README-2.diff, README-3.diff | df5fb162…, 26abd26b…, 5096f0d6f8191c6bdcfeca9de33377161dfa00cace36a8328aabae7a5478d39d |
| fix11-edit/spec-v13.diff, spec-v13-2.diff | c917aa50…, 5d450084f2c1e463bcc217cedd286d0f102159e76ebbf4daf7bbae9e8d178386 |
| fix11-harness/harness-old.out, -transcript.out | f8329ca4…, b15f88c298ec1300f02324930faa1aea9c2e5ea00d0b9f68ce27fdc64fc4209b |
| fix11-harness/harness-new.out, -transcript.out | 13df5d9e…, 1011ab8f1da4982c9c7d467544c162a81069a2106cea81a3a81d0fa8141d34e7 |
| fix11-harness/harness-final.out, -transcript.out | 20bb0725…, 5d0edc455b8486578e650e83b036264f08c0916d4d995ebd9d2001196d162a9b |
| fix11-dry/stepc-owner-c3c-g.txt = -final.txt | 4a81c40acdfd5a0f4298fd2f20e9bb34bedf58dd911c7f749963e1ecdc939884 |
| fix11-dry/stepc-owner-expect-c3c-g.txt = -final.txt | 0dc57a39ee1c041c9fdfbb70533206e4ac0c400f0c799b2776d75acc76c03e86 |
| fix11-dry/paper-reading-c3c-g.md | 38067d4de7ff55b3c6e57b120336fb506b418674c7d86ac0e601e6c9d5d3b3c1 |
| b1/notes/v13-fix11-running-stages-13f385c3.txt (S-7) | 13f385c3f7af6da88a17b7b6d7cc95a937a1c0a577f0459ee027c9139c8eda4f |
| b1/notes/v13-fix11-notes-plan-0b108579.md | 0b1085792f0ed78a98ef92199e580c4151fc032a09f0bbda453b41a5a9bf799c |
| b1/notes/v13-fix11-plan-200962b9.md | 200962b908f52cf8b7e549c4fe5f4f14076761968e4c1554b22e27af2da6f954 |
| b1/notes/v13-fix11-records-230c12cc.md | 230c12cc5c8480aaca00090d2478cf80d772c64fc36b8b37605e495d9bdf93f8 |
| sjl-rest2/running-stages.txt (in-stage) | b974e0a6a28813f38d1122f46f81abc0d734530b87952f015b0131b0bb9acc8f |
| b1/scripts/scripts-sha256-cont.txt (1692) | e6a61807ba0116e0f46f0f146a027da4933b948d0410231fb5bc7bc9a16ae920 |
| b1/notes/v13-fix11-actions.log, this report | in the log's last line |

`v13/work/pre-fix-11/` holds the pre-fix copies: 25 scripts (config excluded), spec, OWNER-QUESTIONS, MANIFEST and the
list. `v13/work/fix11-harness/cc-{new,final}-c9o-*.txt` hold the harnesses' commit-candidate.txt files; their sums are
in fix11-harness-files.sha256.

## 12. Review and close

The closer's section. The fixer's text above (sections 0-11) is not edited: where this section corrects it, this section
and the log's CORRECTION lines stand. "Log line T" means the line of `b1/notes/v13-fix11-actions.log` stamped T.

### 12.1 Result

- **Final `B1_LIST_SHA256` = `512ac15c11c51de3851fc58411e5f4a4af03ed4ca09e617908823f8f335c8111`** (26 entries, 0 not
  OK). MANIFEST `43a6fef011623c0a0d2b10e22bf8bc2dbae167c695e7bbe2b0a37999c066a39c` (44 paths, 0 not OK).
  - Against the fixer's `3c875fdd` (kept as `v13/work/list-3c875fdd.txt`): README.md 9cb069a5 -> 2d7c5f7d,
    commit-candidate-v13.sh 79dbdc83 -> c1c79aa3, selftest-v13.sh ac4e5ecd -> 7a456f38; MANIFEST also spec-v13.md
    47f9c5f0 -> 4abc22d5.
  - Unchanged: `lib-v13.sh` 8c2c336f, `run-step-v13.sh` b0fd9318, `config-v13.sh` b80deee2, `check-step-v13.py`
    5b17a0b7, `admit-v13.tsv` fec84c53, the dated text `v13/docs/stepc-owner-136a-2026-12-15.md` 280cdf1f.
- **Self-test (README step 6) under 512ac15c: rc 0, 876 passed, 0 failed** (log line 2026-12-15T21:08:06Z). Transcript `v13/selftest/selftest-v13-512ac15c-close.out` 14faceb8 (910 lines). The 35 new
  t lines all PASS by name; the fixer's 9g-9s 32 PASS. The real object store unchanged by it (count-objects and
  for-each-ref equal before and after).
- **Dry reading redone** under 512ac15c: byte-equal to the fixer's (refusal "stepc-owner.txt missing" 4a81c40a;
  expected record 0dc57a39). The record to file for `b1/c3c-g` is unchanged:
  `v13/work/fix11-dry/stepc-owner-expect-c3c-g-final.txt` (0dc57a39) = `v13/work/fix11-close/stepc-owner-expect-c3c-g-close.txt`.
- Nothing gated, built, launched, committed or fetched (ls-remote only); `b1/c3c-g`, `b1/c3c`, `b1/c3b-r`, `$REF` and
  the worktree were not written; `sjl-15-5` = R3 f711a2b0, o3c d34e5279 dangling. The cont batch, the backup and the
  running-stages rewrite follow this section; their figures are in the log's later lines.

### 12.2 Every finding and its outcome

IDs as in `b1/notes/v13-fix11-reviews.md` (the lenses kept as data).

| ID | Lens, severity | Finding | Outcome |
|---|---|---|---|
| M-1 | mechanism, should-fix | commit-candidate found d's first launch only by an exact `out=<CD>/d` match, else "now": a record listed after a d launched with `.../d/` or `..././d` would pass | **FIXED** (commit-candidate). d's first launch is the earliest `start` line whose `out=` names `<commit folder>/d` in any spelling (`realpath -m -s` on both sides) or whose label is d's own (`d/env.txt`); a folder holding a step d with no such line is refused at step c ("... exists but launch-events.log holds no start line for it"); "now" only when the folder holds no step d (the step loop then refuses at d wherever STEPS_ALL names d; the stand-alone `lib stepc-owner` dry call keeps its own default). Cases 9x1 (positive, the limit is d's start line), 9x3 (`.../d/` under another label, late: refused), 9x4 (found by label alone, late: refused), 9x5 (d with no start line: refused). README R-33's weaker case is gone (close note). |
| M-2 | mechanism, nit | (lxxvii)'s "run-step lets d and e launch ... only under the same record" has no run-step gate | **ANSWERED, session item 12.3-3.** No run-step gate added: the fixer's brief (1)(a) said change nothing there, and v13 never held d after c. The rule is carried by commit-candidate: a d or e taken without the record listed before d's first launch is never committed (now also when d's `out=` is spelled otherwise). |
| M-3 | mechanism, nit (= S-3) | the exit-line relaxation for step c (exit rc 10 with STEPC 'stop') did not need check-step.rc 10 | **FIXED** (commit-candidate L107-L109): also `c/check-step.rc` 10. Case 9v: exit rc 10, 'stop', check-step.rc 0 is refused at the exit line. |
| M-4 | mechanism, nit | cases missing: a record for another commit, c-35c/STEPC.txt naming another commit, an only-other stop key, d or e under the prior list, a positive case with a d start line | **FIXED** (self-test): 9u (record naming commit 3x), 9t5 (c-35c/STEPC.txt naming 3x), 9u2 (only key another test), 9x2 (d under the prior list), 9x1 (positive with a d start line). A record naming another commit40 is the same byte check as 9u (not a separate case). |
| M-5 | mechanism, nit | the carry is scoped to id 3c and STEPC 'stop', not to the folder b1/c3c-g; it applies to a and b before c's check | **ANSWERED, session item 12.3-1.** Kept as is: the carry needs the exact pinned list c67f0b3d, which launch can no longer start (its pin check needs the current list), id 3c and c/STEPC.txt 'stop'; only b1/c3c-g holds 3c steps under it; any later refusal exits before anything moves. Pinning a folder path would tie a lib constant to one folder and to the self-test's fixtures. The session's ruling on item 1 records this. |
| R-1 | records, should-fix | the fixer read config-v13.sh by hand (globbed wc and grep) four times, unrecorded; the log and report said "never read by hand" | **RECORDED.** Late DEPARTURE for the four calls (20:14:18Z, 20:14:34Z, 20:14:57Z, 20:34:39Z; transcript #13, #17, #22, #123) with a CORRECTION of log lines 1, 25, 37 and the report's header and section 0 (log line 2026-12-15T21:00:07Z). Only config's line count and name reached any output. Session item 12.3-4. |
| R-2 | records, should-fix | the mechanism reviewer wrote and removed `v13/tmp/x` (with `2>&1` into it) and ran a `2>&1` not into a pipe | **RECORDED** as late DEPARTUREs for the reviewers (log line 2026-12-15T21:00:18Z), with the close's own finds: the mechanism reviewer's #5 (20:44:32Z) and the selftest reviewer's #1 (20:49:01Z) and #10 (20:50:09Z) also put config-v13.sh in a file list by glob (output filtered or no config line printed). Session item 12.3-4. |
| R-3 | records, should-fix | the pinned dated text (280cdf1f) does not mention the list carry | **RECORDED and put to the session** (READING, log line 2026-12-15T21:01:51Z; session item 12.3-1). The text is not edited (pinned). The carry is described in spec 5.4, N-38 and the fix-11 header, README's fix 11 paragraph and R-33, and lib's comment; the close's README and spec notes now say so in words. |
| R-4 | records, nit (= M-2) | "only under the same record" carried by commit-candidate, not run-step; d launched before the record is listed spends d and e | **ANSWERED** with M-2; session item 12.3-3 (RB-16b's order: file, cont-list with HASHCHECK, then launch d; d's launch records the cont list before its start line). |
| R-5 | records, nit | the plan.md "which bytes differ is unknown" can be resolved | **FIXED as a READING** (pre-check line): head -123 of plan.md 200962b9 hashes to baabc68c; the difference is line 124, the session's launch line. |
| R-6 | records, nit | the records reviewer's own two slips (awk on /dev/null with a never-run print-to-file; `< <(echo)`) | **RECORDED** in the reviewers' DEPARTURE line. |
| S-1 | selftest, should-fix | branches 5, 6, 8, 9 of stepc_owner (and 2, 3) had no case | **FIXED**: 9t1 (2: c/STEPC.txt not 'stop', direct call), 9t2 (3: check-step.rc not 10, direct), 9t3 (5: c/timing.txt Passed), 9t4 (6: c-35c tampered after its hashes), 9t5 (8: c-35c/STEPC.txt naming 3x), 9t6 (9: a direct call with another pin). Every reachable branch now has its own case. |
| S-2 | selftest, should-fix | the carry's a\|b\|c restriction and its id half were untested | **FIXED**: 9x2 under `SELFTEST_STEPS_ALL_ENV="a b c d"` (d under the prior list refused at d; unset after), 9x1 (d under the current list takes no carry line), 9w (3d with a-c under the prior list refused at step a). |
| S-3 | selftest, nit (= M-3) | no case for the exit-line relaxation | **FIXED** with M-3 (9v). |
| S-4 | selftest, nit | 9p a weak guard; launch, prestart, wrap unguarded | **FIXED**: 9p2 (every STEPC.txt mention outside run-step's comments is one of its write forms: 6 = 6, so a read added on a write line is caught), 9p3 (launch, prestart, wrap and run-v13 name no STEPC.txt). A read through a variable stays outside a grep's reach (stated). |

**The fixer's report, corrected here:** "config-v13.sh was never read by hand" (header, section 0) reads with R-1's
DEPARTURE (four globbed reads; no config line printed). Section 1's plan.md READING reads with R-5. Section 2.4's
statement of the carry's place reads with R-3 (outside the dated text). README R-33's "weaker" case (section 9 item 3) is
removed by M-1's fix.

**The close's own slips** (each a late DEPARTURE or CORRECTION in the log; read only; nothing written by any):
1. 20:55:31Z a `grep ... *.sh *.py` in v13/scripts with config filtered from the output only (R-1's form).
2. A typed "about 21:05Z" in the README/spec edit line, corrected to the transcript's 21:04:05Z.
3. 21:04:46Z a stray `cmp -s <(true) <(true) 2>/dev/null` at the end of the list-build call.
4. 21:07:43Z a stray `diff <(true) <(true) 2>&1 | head -0` at the end of a read call.

### 12.3 For the session (recommendation first)

1. **The list carry (fixer's item 1), with R-3 and M-5.** Recommended: rule that `STEPC_OWNER_PRIOR_LIST` (c67f0b3d,
   steps a-c only, id 3c only, c/STEPC.txt 'stop' only) carries out (lxxvii)'s "a, b, c and c-35c kept as taken" and
   136a's "and the commit"; that it rests on spec 5.4/N-38, README R-33 and lib's comment, not on the pinned dated text
   (whose section 5 predates it); and that it stays scoped by list, id and route, not by folder. Not taken: a new dated
   text at a new path with a new pin and list (it would add nothing the texts above do not say); pinning the folder.
2. **The lib-held id set and pin** (fixer's item 2): as the fixer recommends.
3. **(lxxvii)'s run-step clause, M-2/R-4.** Recommended: record that "run-step lets d and e launch ... only under the
   same record" is carried by commit-candidate's "listed by d's first launch" rule (now found by `out=` in any spelling
   or by label, and refused when d exists without a start line), not by a run-step gate. RB-16b keeps the order: write
   `b1/c3c-g/stepc-owner.txt` cmp-equal to 0dc57a39, list it in a cont batch with HASHCHECK before and after, then
   launch d (label c3c-d) with `B1_LIST_SHA256=512ac15c...`. Not taken: a run-step gate (the fixer's brief (1)(a)).
4. **Departures, no retake.** The fixer's four globbed config reads (R-1) and its recorded slips; the reviewers' slips
   (R-2, R-6 and the close's finds: the mechanism reviewer's #5, the selftest reviewer's #1 and #10); the close's four
   slips. Recommended: late departures, no retake, as (xlviii), (lxxiv)(4) and (lxxvi); later briefs say a globbed read
   must leave config-v13.sh out of the file list (not only out of the output), and that no command carries a trailing
   filler (`cmp`/`diff` of empty streams).
5. **RB-16b's list is 512ac15c**, not 3c875fdd: d and the three e steps must name it; a, b and c stay under c67f0b3d
   through the carry.

### 12.4 Owner question drafts

None needed: every finding was fixed or answered within fix 11's scope, and the session items above are session
decisions. The fixer's contingent **Q-155-102** (section 10) stands unchanged, to be asked only if the session declines
item 1. NEXT_Q: none pending; the next new number is Q-155-102.

### 12.5 The close's cont batch (one batch, HASHCHECK before and after)

Planned entries (paths relative to `s155/`): `v13/selftest/selftest-v13-512ac15c-close.out`; `v13-fix11-report.md` (as
finally written, with this section); `b1/notes/v13-fix11-reviews.md`; `b1/notes/v13-fix11-close-running-stages-b974e0a6.txt`
(S-7); a snapshot of this log (`b1/notes/v13-fix11-actions-snapshot-close.log`, 0444); `v13/work/list-3c875fdd.txt`;
`v13/work/fix11-close/`: `list-close-build.txt` (512ac15c), `MANIFEST-close-build.sha256` (43a6fef0), the six v13
files by sum (`lib-v13.sh.8c2c336f`, `run-step-v13.sh.b0fd9318`, `commit-candidate-v13.sh.c1c79aa3`,
`selftest-v13.sh.7a456f38`, `README.md.2d7c5f7d`, `spec-v13.md.4abc22d5`), the four close diffs, the fixer's report
text `v13-fix11-report.fixer.md` (5cc75491), `report-section-12.md`, the dry reading (`stepc-owner-c3c-g-close.txt`,
`stepc-owner-expect-c3c-g-close.txt`, `paper-reading-c3c-g-close.md`), `st-run/` (console.out, console.err, rc.txt,
real-store-before.txt, real-store-after.txt, selftest-v13.out.8e162b49) and `pre/` (the fixer's commit-candidate,
selftest, README, spec, MANIFEST and list). The dated text 280cdf1f is listed already (the fixer's batch 2). Not listed:
this log as a whole (written until the close ends), `b1/notes/plan.md` (backup-v13.sh appends to it), the self-test run
folder `v13/selftest/run-20261215T210601Z-23998` and the fixer's three harness run folders (scratch).

### 12.6 Files of the close, with sha256

| File | sha256 |
|---|---|
| v13/scripts/commit-candidate-v13.sh (= fix11-close/commit-candidate-v13.sh.c1c79aa3) | c1c79aa3… (the list) |
| v13/scripts/selftest-v13.sh (= fix11-close/selftest-v13.sh.7a456f38; 2852 lines, 819 t calls) | 7a456f38… (the list) |
| v13/scripts/README.md (= fix11-close/README.md.2d7c5f7d) | 2d7c5f7d… (the list) |
| v13/spec-v13.md (= fix11-close/spec-v13.md.4abc22d5) | 4abc22d5… (MANIFEST) |
| v13/scripts-sha256-v13.txt = fix11-close/list-close-build.txt | 512ac15c11c51de3851fc58411e5f4a4af03ed4ca09e617908823f8f335c8111 |
| v13/MANIFEST.sha256 = fix11-close/MANIFEST-close-build.sha256 | 43a6fef011623c0a0d2b10e22bf8bc2dbae167c695e7bbe2b0a37999c066a39c |
| v13/selftest/selftest-v13-512ac15c-close.out = st-run/console.out | 14faceb841efd01c21904e4192b0c59cd731a868d77e68b59599885fa8bc4e4f |
| fix11-close/stepc-owner-c3c-g-close.txt | 4a81c40acdfd5a0f4298fd2f20e9bb34bedf58dd911c7f749963e1ecdc939884 |
| fix11-close/stepc-owner-expect-c3c-g-close.txt | 0dc57a39ee1c041c9fdfbb70533206e4ac0c400f0c799b2776d75acc76c03e86 |
| fix11-close/commit-candidate-close.diff, selftest-close.diff, readme-close.diff, spec-close.diff | in the log's edit lines |
| b1/notes/v13-fix11-reviews.md, the S-7 copy, the paper reading, this section | in the log's lines |
