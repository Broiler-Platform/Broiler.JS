# SJL-15.5 B-1 redo: v13 fix 14 (answers 160a-162a, ruling (civ)), fixer's report

This fix is on paper and in fake mode only:
- No gated run, build, launch, run-step, mk-tree or commit-candidate was run, and no dotnet or node was run by hand. The
  self-test's own fake-mode text ran in part, through a harness file (reading (xix)).
- No commit, branch move, push or fetch was made (ls-remote only, filtered to named refs).
- `config-v13.sh` (b80deee2) was never read by hand: it was hashed only. Every list was built over named paths, never by
  a glob over `v13/scripts`.
- Nothing was written under `b1/c3g-g`, `b1/r4`, `$REF` or the worktree. `find -newermt '2026-12-17 21:55:00'` of
  `b1/c3g-g` and `b1/r4` gave 0 before and after the dry reading; the worktree is at HEAD = `sjl-15-5` = R4 4234139b with
  `status --porcelain --ignored` 0.

Paths are relative to `sjl-rest2/s155/` unless they start with `/`. "Log line N" means line N of
`b1/notes/v13-fix14-actions.log`; "AL L" means a line of `b1/notes/actions-v13.log`.

## 0. Result

- **New `B1_LIST_SHA256` = `fc9c06840f093c40c557db214f90334bc085f02107db7b81c9ccbbe3cd8dda47`.**
  - It has 26 entries, and `-c` gives 0 not OK.
  - MANIFEST is `8fd2ca15d0b159ec59e873916faea8e8961e40824e22840961070e991ae02059` (44 paths, 0 not OK).
  - The old list a325089e is kept at `v13/work/list-a325089e.txt`.
- **All three answers are made in `lib-v13.sh` only** (b2ef6fe9 -> bb902250):
  - 160a: `DOCS_HOP_ONE_IDS="3c 4"`. Commit 4 may stand over one docs-only commit (R4), never a merge, touching no step
    input.
  - 161a: a lib-held B-1 order, `1 1a 1b 1c 2 3a 3b 3c 3d 3e 3f 3g 4 5 6 7 8 9 10 11`, set over config's unchanged
    constant when lib loads. `bash lib-v13.sh b1ref-order` prints it.
  - 162a (M-1): `b1ref_ext_first` refuses an unresolvable base or start line by a named reason. It no longer skips them.
  - `config-v13.sh`, `run-step-v13.sh`, `check-step-v13.py`, `prestart-v13.sh`, `devcheck-v13.py`,
    `commit-candidate-v13.sh`, `admit-v13.tsv` and the reference are unchanged.
- **No STOP and no owner question.** No config edit was needed, and Q-155-134 is not used.
- **Self-test:** 25 new t calls. Section 19 gains 19s (8). Section 28 gains 28p (12) and 28q (5).
  - The harness covered sections 6, 7, 8, 10, 9, 26, 27, 28 and blocks 19r and 19s. It gave **429 PASS, 20 FAIL on
    the old lib** and **449 PASS, 0 FAIL on the new lib**. Both match the prediction in log line 12.
  - A first old-lib try gave 428/21. The extra failure was a test error in 28p2's expectation. It was fixed and the
    try was run again (section 5).
  - The full self-test was not run. Its predicted result is **1017 passed, 0 failed** (992 + 25).
- **Dry reading under fc9c0684:**
  - `docs_hops WT R4 o3g 4` gives rc 0 and one hop.
  - `docs_hops WT R4 o3g 5` gives rc 1.
  - `b1ref-list-for 4` gives 140a's list.
  - `b1ref-ext-check 4` and `b1ref-ext-check 3g` are OK by 2026-12-16T15:46:57Z.
- **Cont list:** `cee7503de5b0b2e34eccb65d973f66f4d30c7f38d6adb09dd7b4d48b9c095387` (10514 entries), after two batches.
  - The backup is unchanged at fc7b46fb, and nothing was pushed.
  - `running-stages.txt` is left in-stage for the Close (the `v13-fix14` row, 9a566d91).

## 1. Re-entry, the late departures and the first cont batch (log lines 1-9)

**State at re-entry** (log line 2) was as the brief states:
- The ls-remote, filtered to its refs, ran first. The backup is fc7b46fb, main is 18345e2b, and there is no `sjl-15-5`
  ref on origin.
- `sjl-15-5` = HEAD = R4 4234139b (parent o3g 0d446088). The worktree is clean (porcelain --ignored 0, stash 0).
- gated.txt reads `none 2026-12-17T20:21:40Z`. running-stages reads `none 2026-12-17T21:24:08Z` (5ce2f57b).
- list a325089e (26 entries), MANIFEST a14f1e78, lib b2ef6fe9, admit 57368f73, config b80deee2.
- cont list f8902828 (10498 entries; cont-check OK). live was empty. actions-v13.log had 43680 lines.

**Late DEPARTUREs** ((ciii) SI-3; log lines 3-4), each by `lib dep` after its own pair:

| AL | What |
|---|---|
| L43690 | The RB-31 verifier's six read-only slips (`rb31-wf-output.md` L376-L383): the `&& printf <label>` status prints; a plain `cmp -` without `-s`; the unchecked glob `v13/README*` and the unchecked reads; an unfiltered ls-remote; a `test -e` of a wrong list path; a read of the scratchpad-root file k2. A grep of actions-v13.log came first: no DEPARTURE after L43672 named them. |
| L43693 | This fixer's own early slips (see section 8). |

The first try of L43690 was refused by dep's guard because the second had turned. Nothing was written for it. Every
later dep waited for the next whole second.

**S-7, running-stages and the first batch** (log lines 5-8):
- The S-7 copy `b1/notes/v13-fix14-running-stages-5ce2f57b.txt` and the plan copy
  `b1/notes/v13-fix14-notes-plan-f32ae69d.md` were made 0444. Each is cmp-equal to its source.
- `running-stages.txt` was then rewritten as the header plus one `v13-fix14` row, text `v13 fix 14 (160a-162a): ...`
  (9a566d91).
- The no-at copy `b1/notes/RB-31-actions-noat-50.log` (18e86d16) was made by `b1/r4/work/noat_stage_log.py` (80524959,
  HASHCHECK OK). It covers lines 1-50, removing 5 at-signs from lines 5 and 13.
- Batch 1 (21:58:09Z) listed six entries:
  - `RB-31-actions.log` 1142f138, out of backups;
  - its no-at copy 18e86d16;
  - `RB-31-report.md` 7d37407f;
  - the plan copy;
  - the S-7 copy;
  - `rb31-wf-output.md` f156e379, out of backups.
- It did not list the RB-31 close S-7 copy, which is already at cont L10772.
- The cont list went f8902828 -> 5ccbc1eb (10504). HASHCHECK was OK 6 of 6 (AL L43701-L43718).

**Pre-fix copies** (log line 9): `v13/work/pre-fix-14/` holds lib, selftest, README, run-step, spec, MANIFEST and the
list. Its file list is `v13/work/pre-fix-14-files.sha256` (7860ab6d).

## 2. The change (items 1-4)

### 2.1 What v13 did before (log line 10)

- **docs_hops** (lib b2ef6fe9 L288-L328):
  - `DOCS_HOP_ONE_IDS="3c"`. Commit 4 was refused at L304 (RB-31's `b1/r4/docs-hops-r4.txt` 39f173da).
  - The refusal's text ended with 3c's clause, which self-test 19r2 checks.
- **The B-1 order:**
  - It was config's `B1REF_COMMIT_ORDER`, 12 ids ending at 3g (spec L771).
  - It is read after lib is sourced by lib's `b1ref_ext_governs`, `b1ref_list_for` and `b1ref_ext_check`, by run-step
    (L106 id check, L109 and L124 check-step's `--b1ref-order`) and by prestart (L84).
  - Every stage script sources lib. greps-v13.sh sources config alone and reads no B1REF name.
  - devcheck takes `--b1ref-order` by hand.
  - No other per-commit id list stops commit 4 (only NOT_MADE_IDS, STEPC_OWNER_IDS, DOCS_HOP_* and MERGE_BEFORE_IDS
    exist).
- **b1ref_ext_first:**
  - It returned nothing for a base it could not resolve, and it skipped a start line it could not resolve.
  - `b1ref_ext_check` took `$(b1ref_ext_first || true)`, so the limit fell to now, or to a later launch, without a
    word.
  - In the real `launch-events.log` (28a700e2, 127 start lines; read into `v13/work/fix14-starts-read.txt`), all 127
    commits resolve in `/home/user/broiler.js`.
  - The first start line after the base 34e40da4 is 2026-12-16T15:46:57Z (o3e).

### 2.2 The mechanism (diff `v13/work/fix14-edit/lib.diff` c9119de9: 53 added, 18 removed)

**(1) 160a, in fix 10's form.**
- `DOCS_HOP_ONE_IDS="3c 4"`.
- `declare -gA DOCS_HOP_ONE_ANSWER_OF=([3c]=130a [4]=160a)` names the answer in the merge refusal. 3c's text is
  unchanged ("(130a)"), and 4's names "(160a)".
- The id refusal now reads `... 87a, 97a; 4 over one docs-only commit, R4 before 4; 160a; and 3c over one docs-only
  commit, R3 before 3c; 130a)`. 3c's clause stays last, so 19r2 is unchanged.
- The hop is checked by the same code as 3c's:
  - at most one first-parent step;
  - never a merge;
  - nothing outside `docs/`;
  - none of `STEP_INPUT_PATHS`.
- The allowance is by id and count, as (lxxii)(2) ruled for 3c, and is not pinned to R4's id.
- 5 and every later id are still refused.

**(2) 161a, in the override form.**
```
B1REF_COMMIT_ORDER_CONFIG_161A="1 1a 1b 1c 2 3a 3b 3c 3d 3e 3f 3g"
B1REF_COMMIT_ORDER_161A="$B1REF_COMMIT_ORDER_CONFIG_161A 4 5 6 7 8 9 10 11"
case "${B1REF_COMMIT_ORDER:-}" in
  "$B1REF_COMMIT_ORDER_CONFIG_161A"|"$B1REF_COMMIT_ORDER_161A") B1REF_COMMIT_ORDER=$B1REF_COMMIT_ORDER_161A ;;
esac
```
- When lib loads, it sets config's constant (unchanged in config) to the extended order. It does so only when the
  constant is exactly the 12 ids 161a extends, or is already the extended order because lib was sourced again.
- Every script that sources lib then reads the extended order, with no edit of its own: run-step, prestart, lib's B1REF
  functions, and the check-step calls they make.
- Any other config value is left as it is (fail safe): 4 to 11 then stay outside the order and are refused.
- The dispatcher gains `b1ref-order`, which devcheck's `--b1ref-order` and by-hand `b1ref-check` calls now use.
- This is the smallest form. The alternative was a second lib list read beside config's at each of six sites, which
  would need run-step and prestart edits.

**(3) 162a (M-1), fix 12's drafted form** (fix 12 report L447 "refuse an unresolvable base"; close 11.3 item 2):
- When the log is present, `b1ref_ext_first` prints one reason and returns rc 1 in either of two cases:
  - `the base B1REF_EXT_BASE <base> cannot be resolved in <repo>, so the first launch of a commit after it cannot be
    found (answer 162a: refused, not skipped)`;
  - `launch-events.log's start line at <t> names commit=<c>, which cannot be resolved in <repo>, so ... (answer 162a:
    refused, not skipped)`, for any start line before the first launch after the base.
- A line after that first launch is not judged, because it cannot change the limit.
- A missing log still gives rc 0 with nothing, so the limit is now, as before.
- The whole of awk's output is read inside one `{ }` group, so awk never writes into a closed pipe. The old early
  `break` had that risk once the log passed about 64 KB of start lines.
- `b1ref_ext_check` now runs `lim=$(b1ref_ext_first) || { echo "b1ref-ext REFUSED: $lim"; return 1; }`, which reaches
  run-step's 91 through its existing branch.
- No step input changes. The base and all 127 start lines resolve today, so 3a-3g read as before. The dry reading of
  `b1ref-ext-check 3g` is the same OK line.

**(4) 163a.**
- No merge rule.
- `STEPC_OWNER_IDS` stays `3c 3e`, and the stepc_owner section is untouched.
- M-3 (run-step's header comment) stays with the next change to run-step. run-step's L13-L14 comment, which does not
  yet name 4's hop, joins M-3.
- check-step's docstring "(config B1REF_COMMIT_ORDER)" is now stale in the same way and is carried with it (a .py
  change was not needed).

### 2.3 Dated texts (log line 19)

Both were written by one `python3 -I -B` call (`fix14-edit/fix14-dated-texts.py` 633b7390). It asserted the records'
sum prefix 24845151, cut 160a's and 161a's segments of records L1190 mechanically, quoted (civ) L1191 whole, and checked
each quote once in its file and as a substring of the records. The files were opened with mode `x` and made 0444.
- `v13/docs/docs-hop-160a-2026-12-17.md` = `d6e05d9d10d2c431a6f6c34f723a60eb5f57134fb433f2283d297c697c086545` (37 lines).
  - Its sections: the answer verbatim; the ruling verbatim; scope (commit 4 only, one hop, by id and count, 5 and later
    not covered, 3c and config unchanged); what reads it.
  - One wording slip is kept, because a dated text is not edited: "an \"docs-only hop\" line".
- `v13/docs/b1ref-order-161a-2026-12-17.md` = `6993916edd8b31ad68178f3befae90fa842269b874468cf3b5b0c866c3cd6f6c` (67
  lines). Its sections: the answer; the ruling; the order; what the `*` rows then cover; the routes for 4 to 11; what
  reads it.

### 2.4 What the `*` rows cover, and the routes for 4 to 11 (161a's text sections 4-5)

`to-commit *` is the order's last id, so it now means **commit 11** (it meant 3g).

| List | `*` rows | Reach now |
|---|---|---|
| 105a's (config's `B1REF_LIST`, adc48e87) | `ff2-arrow-destructured 1 * reference` (L10); `blockargs-arrow-non-simple-after 3a * manifest` (L12) | 1-11; 3a-11 |
| 140a's (`v13/docs/b1probe-ref-2026-12-16-140a.tsv`, d4a690f4) | `ff2-arrow-destructured 3e * manifest` (L10); `blockargs-arrow-non-simple-after 3a * manifest` (L12) | 3e-11; 3a-11 |

- From 3e on, `b1ref_ext_governs` gives 140a's list, so at 4 to 11 both probes are read against their manifests.
- 105a's list is still form-checked (prestart, run-step) under the 20-id order. Its form holds: 28p5 and the dry
  reading's checks, which give rc 0.
- **The routes for 4 to 11** are read from today's code for 3g and are the same:
  - `b1ref-list-for` gives 140a's list.
  - `b1ref-ext-check` runs the same branches: `B1REF_EXT_FROM` 3e, pin d4a690f4, base 34e40da4, and the proof (listed by
    the first launch after the base, 15:46:57Z).
  - run-step's step d is the same except for the id check, which now admits 4 to 11.
- No difference changes what a step compares at 1 to 3g:
  - their places in the order are the same;
  - the list each is given is the same (28p2's control);
  - the rows check-step finds for them are the same.
- So there is no STOP.

### 2.5 Alternatives not taken

- **A config edit under a named exception (161a's option 2).** It is owner-reserved, and 161a chose the library form.
- **One hop for every later commit (160a's option 2).** 160a is commit 4's alone, so 5 over a records commit is refused
  (19s2; dry `docs_hops ... 5`).
- **A warning instead of the refusal (162a's option 2).** It would leave the limit able to fall to now without a stop.
- **A second lib order read beside config's at each site.** It would need run-step and prestart edits.
- **A per-id hop table in config.**
- **Pinning the hop to R4's id.**

## 3. Carried items

| Item | Outcome |
|---|---|
| M-1 (fix 12 close; fix 13 L193, L502) | **Made** under 162a (2.2 (3)). |
| M-3 (run-step header comment) | **Carried** to the next change to run-step ((lxxii)(7), (civ)). run-step's L13-L14 comment (no 4) and check-step's docstring "(config B1REF_COMMIT_ORDER)" join it. |
| Merge rules (163a) | None now. If main moves before the cut-over, a merge question is drafted then. |
| STEPC_OWNER_IDS | Stays `3c 3e`. Commit 4 has no row, so a timing-only step-c stop at 4 keeps 90a's end. |

## 4. New v13 list and MANIFEST, and the paper check (item 7; log lines 20 and 23)

**Lists.** Every list was built over the 26 paths named from the old list's own lines (`fix14-edit/list-paths.txt`, by
`xargs -d '\n'`; no glob).
- Intermediates for the old-code harness:
  - L1 `7de40f14` (selftest f9db43e4), kept at `v13/work/list-7de40f14.txt`;
  - L1b `f0a8420d` (selftest c19ae77a, after the 28p2 fix), kept at `v13/work/list-f0a8420d.txt`.
- Final `fc9c0684`. Against a325089e three sums differ:
  - README.md ac5534c3 -> 350331dd
  - lib-v13.sh b2ef6fe9 -> bb902250
  - selftest-v13.sh bcec61e7 -> c19ae77a
- MANIFEST went a14f1e78 -> 8fd2ca15: those three, plus spec-v13.md 756543ae -> 9d0b0fe4.
- Unchanged: config b80deee2, run-step 9509052a, check-step 5b17a0b7, admit 57368f73, commit-candidate 840fcbe3 and
  every other file.
- The two dated texts are not MANIFEST paths. The cont list holds them.

**What the list change means for commit 4's future gated steps (paper):**
1. **Run-step's env checks** (L41-L42) need `B1_LIST_SHA256` equal to the v13 list's sum. Commit 4's stages export
   fc9c0684, or the Close's list if it changes. Launch's pin check needs the same.
2. **The previous gated commit.**
   - A3_PREV is `b1/c3g-g` (label map ec12c563), whose commit-id.txt names o3g.
   - With o4's parent R4, `docs_hops(REPO, R4, o3g, 4)` gives one hop (dry rc 0), written to env.txt.
   - **If RB-31 fix SI-1's README corrections were made as a second records commit over R4 before commit 4, every step
     of 4 would be refused (two hops).** Those corrections must ride a records commit after commit 4.
3. **Step d.**
   - 4 is now in the order (before this change it got rc 2).
   - 105a's list checks are unchanged.
   - `b1ref_ext_check 4` runs with the unchanged pin, base and cont proof (dry: OK by 15:46:57Z), and the B1REF-140A
     line names commit 4.
   - check-step gets the 20-id order and `--commit-id 4`, and reads rows 10 and 12 of 140a's list.
   - Under 162a, a start line before 15:46:57Z whose commit stopped resolving (for example a pruned dangling candidate)
     would now refuse step d (91) by name. Today all 127 resolve.
4. **What commit 4's first stage must file or check:**
   - its folder's commit-id.txt, listed before the first step;
   - the new list exported;
   - by hand after the pair lib, lib: `lib docs_hops WT R4 o3g 4` rc 0 before the first gated step;
   - after its first launch: `lib b1ref-ext-check 4` OK naming 2026-12-16T15:46:57Z (not "now");
   - every c4-dev<k> devcheck given `--b1ref-list "$(bash lib-v13.sh b1ref-list-for 4)" --b1ref-order "$(bash
     lib-v13.sh b1ref-order)" --commit-id 4`. Config's 12-id order would refuse 4.
   - Nothing new is filed for B1REF: no list, pin or listing. commit-candidate reads no order.

## 5. Self-test (item 6; log lines 12-16, 21)

**Predictions** (log line 12, before any edit, harness run or dry reading, with line 13 correcting a typed time) listed:
- the 25 t calls;
- the baseline of 424 (from fix 13's close transcript dcc8c149: 6:101, 7:8, 8:7, 10:15, 9:129, 26:39, 27:40, 28:68,
  19r:17);
- old 429/20, new 449/0, full 1017/0;
- every dry output.

**Cases** (`selftest-v13.sh` bcec61e7 -> c19ae77a, 3198 -> 3278 lines; diff `fix14-edit/selftest-2.diff` e1f18239):

| Case | Section | Expectation (t calls) | Old lib |
|---|---|---|---|
| 19s | 19 | R4 and 3g readable through 19r's alternates store (1) | pass (fixture) |
| 19s1 | 19 | 4 over R4 to 3g: rc 0, one line, the hop R4 parent 3g (1) | FAIL |
| 19s2 | 19 | 5 over R4: rc 1, the text naming 4's allowance (160a) with 3c's last (1) | FAIL |
| 19s3 | 19 | 4 over two docs-only commits: rc 1, "3g not reached within 1 first-parent steps" (1) | FAIL |
| 19s4 | 19 | 4 over a merge of 3g and R4: rc 1, the merge branch naming (160a) (1) | FAIL |
| 19s5 | 19 | 4 over a commit changing the probe harness: rc 1, the step input named (1) | FAIL |
| 19s6 | 19 | 4 over a commit changing a path outside docs/: rc 1 (1) | FAIL |
| 19s7 | 19 | control: 3c's merge refusal still names (130a) (1) | pass |
| 28p1 | 28 | `b1ref-order` gives the 20 ids, rc 0; config's constant unchanged while a shell that sourced lib reads lib's (2) | FAIL x2 |
| 28p2 | 28 | `b1ref-list-for` over the 20 ids: config's list 9 times, 140a's 11 times, no refusal; control: 1 to 3g as before (2) | FAIL, pass |
| 28p3 | 28 | `b1ref-list-for 12`: rc 2, naming the 20 ids (1) | FAIL |
| 28p4 | 28 | `b1ref_ext_check` 4 and 11 OK by the fixture launch; 12 refused naming the order (2) | FAIL x2 |
| 28p5 | 28 | `b1ref-check` of 140a's and 105a's lists under lib's order: 0 0 (1) | FAIL |
| 28p6 | 28 | check-step at 4 and at 11: rc 0 with MATCH lines naming 140a's rows :10 and :12 at that commit; 105a's list at 11: its `1 * reference` row reaches 11 (STOP, 10) (3) | FAIL x3 |
| 28p7 | 28 | run-step's commit-4 step d (log absent) passes both lists' checks: rc 2 at the fixture's missing reference d, env.txt's B1REF line `; commit 4` and `B1REF-140A b1ref-ext OK commit 4` (1) | FAIL |
| 28q1 | 28 | the real base unresolvable in the fixture repo, log present: `b1ref_ext_check 3e` refused by the base reason; run-step's commit-4 step d refused 91 on it (2) | FAIL x2 |
| 28q2 | 28 | an unresolvable start line (40 d's) before the first launch after the base: refused naming the line (1) | FAIL |
| 28q3 | 28 | control: a resolvable log reads as before (OK by that launch) (1) | pass |
| 28q4 | 28 | control: an unresolvable line after that launch is not judged (OK) (1) | pass |

The existing 19r1-19r8 (3c, 3a, 3b) and 28h-28o4 are unchanged and pass on both libs. Every new case that tests fix 14
fails on the old lib. The five that pass on both are the fixture check and four controls.

**Harness** (`v13/work/fix14-harness/`):
- The harness file `harness.sh` f8beb79b, then `harness-2.sh` 1159acce, holds:
  - a 6-line prelude (python3 with -B; bash of a v13 script after V13CHECKs of lib, lib and the script);
  - selftest L1-L391 with its HERE line given;
  - L613-L1234 (sections 6, 7, 8, 10, 9);
  - L2346-L3039 (26, 27, 28);
  - L3160-L3228 (19r, 19s);
  - a footer printing on fd 3.
- A planned DEPARTURE preceded each run: AL L43721, L43726 and L43731.

| Run | Lib | List | Result | Output |
|---|---|---|---|---|
| OLD try 1 | b2ef6fe9 | 7de40f14 | 428 PASS, 21 FAIL, rc 1. The 21st FAIL was 28p2's control: it expected BLC (config's list as read at 28h), but after 28l's `SELFTEST_B1REF_LIST_ENV` config's list is the fixture's BL28. That is a test error. | `harness-old.out` bf08e0ca, transcript 86a76467 |
| OLD try 2 | b2ef6fe9 | f0a8420d | **429 PASS, 20 FAIL**, rc 1. The 20 FAILs are exactly as predicted. Section 28 71/14, section 19 19/6. | `harness-old-2.out` 422178e1, transcript 29db2c0a |
| NEW | bb902250 | fc9c0684 | **449 PASS, 0 FAIL**, rc 0. Section 28 85/0, section 19 25/0. | `harness-new.out` 4a5b5837, transcript 35cfe6db |

- The run folders `v13/selftest/run-20261217T220731Z-26791`, `-220847Z-19154` and `-221400Z-11634` are kept and
  unlisted. All stderr files are empty.
- **Predicted full self-test** (the Close's run): 1017 passed, 0 failed.

## 6. Dry reading (item 8; `v13/work/fix14-dry/`, log line 22)

All calls were made under list fc9c0684, each after its pair (AL L43734-L43747; 12 V13CHECK and 2 HASHCHECK, all OK).
They are records, not checks.

| Call | Result (file, sha256 prefix) |
|---|---|
| `lib docs_hops /home/user/js-sjl155 R4 o3g 4` | rc 0, `hop 4234139b... docs-only (parent 0d446088...)` (d4afc392) |
| `lib docs_hops WT R4 o3g 5` | rc 1, `docs-hops FAIL: commit 5 may not stand over docs-only commits (only 3a 3b: ...; 4 over one docs-only commit, R4 before 4; 160a; and 3c over one docs-only commit, R3 before 3c; 130a)` (eff99625) |
| `lib b1ref-order` | rc 0, `1 1a 1b 1c 2 3a 3b 3c 3d 3e 3f 3g 4 5 6 7 8 9 10 11` (be9d90c3) |
| `lib b1ref-list-for 4` | rc 0, `<abs>/v13/docs/b1probe-ref-2026-12-16-140a.tsv` (1a858d80) |
| `lib b1ref-ext-check 4` | rc 0, `b1ref-ext OK commit 4: answer 140a's list ... d4a690f4... (pinned) in place of config's B1REF_LIST ... from commit 3e; in the cont list recorded at 2026-12-16T15:46:57Z, by 2026-12-16T15:46:57Z (the first launch of a commit after 34e40da4...)` (50d81bea) |
| `lib b1ref-ext-check 3g` (control) | rc 0, the same line for 3g (a65c2735) |

RB-31's refusal at old lib L304 (`b1/r4/docs-hops-r4.txt` 39f173da) is now an rc 0 with one hop.

## 7. Cont batches

| Batch | Entries | Cont list | HASHCHECK |
|---|---|---|---|
| 1 (21:58:09Z) | the six of section 1 | f8902828 -> 5ccbc1eb (10504) | 6 of 6 OK (AL L43701-L43718) |
| 2 (22:16:07Z) | the two dated texts; lists a325089e, 7de40f14 and f0a8420d; file lists of pre-fix-14 (7860ab6d), fix14-edit (32470ecc, 14), fix14-harness (1bfaeefb, 11) and fix14-dry (8efc59d0, 12); `fix14-starts-read.txt` | 5ccbc1eb -> cee7503d (10514) | 10 of 10 OK (AL L43755-L43784) |

**Not listed** (left for the Close, as in fix 13):
- this report and the log;
- the changed v13-list files (hc refuses them), and spec-v13.md (by copy at the Close);
- the three harness run folders.

## 8. Departures, slips and corrections

- **Planned DEPARTUREs** (one for each harness run): AL L43721, L43726, L43731. Each names the self-test text's own
  forms.
- **Late DEPARTURE**: AL L43690 (the RB-31 verifier).
- **Own slips**, recorded by AL L43693 and L43750 (L43750's typed times corrected by log lines 24 and 28):
  - a `cd` inside a compound command and a `printf live-rc $?` (21:56:02Z);
  - a `printf build-absent` status label;
  - two no-op `| head -0` greps;
  - one `; echo;`;
  - printed exit codes (`R`, `rcs`; the codes the log cites);
  - the refused first dep try;
  - typed partial times in AL L43690 and log lines 3, 10 and 12, corrected by log lines 4, 28 and 13;
  - `v13/work/list-L1-fix14.txt`, renamed to `list-7de40f14.txt` before any listing;
  - the 28p2 test error (section 5).
  - None changes a figure or a result.
- **The 160a dated text's wording slip** (2.3) is kept, not edited.

## 9. For the session (recommendation first)

1. **160a's form** (2.2 (1)). Recommended: rule that `DOCS_HOP_ONE_IDS="3c 4"` carries out 160a, by id and count as
   (lxxii)(2) ruled for 3c. Not taken: pinning R4's id.
2. **161a's override form** (2.2 (2)). Recommended: rule it the lib-held form (lxxii)(1) names, that is "the lib form
   overrides". Config is untouched, the override applies only to config's exact 12 ids, and it is fail safe otherwise.
   Not taken: a second list read at six sites (run-step and prestart edits); a config edit.
3. **162a's refusal** (2.2 (3)). Recommended: accept the two named reasons. A line after the first launch is not judged,
   and a missing log still means now.
4. **Commit 4's brief** (section 4):
   - export fc9c0684;
   - check `docs_hops WT R4 o3g 4` rc 0 before the first gated step;
   - after the first launch, check `b1ref-ext-check 4` OK naming 15:46:57Z;
   - give every devcheck the order from `b1ref-order`.
5. **RB-31 fix SI-1's README corrections** must ride a records commit **after** commit 4. A second records commit over
   R4 before 4 would make every step of 4 refuse.
6. **Commits 5 to 11.** 164a puts "its own records commit" in each 3x-like cycle. If such a commit lies between two
   later commits, the later one stands over it and is refused (160a is commit 4's alone). The session decides at
   commit 5's planning: place each records commit after the next code commit's steps, or ask the owner then. This is
   not a question now.
7. **The Close:**
   - run README step 6 under fc9c0684 (predicted 1017/0);
   - list this report, the log and the changed v13 files by copy;
   - keep the three harness run folders out of the cont list and the backup;
   - `backup-v13.sh --no-push` hygiene, then a fast-forward from fc7b46fb;
   - running-stages none after its S-7.
8. **Departures**, no retake (section 8).

## 10. Owner question drafts

None. Nothing needed a config edit, check-step, admission or reference change, so there was no STOP. NEXT_Q stays
**Q-155-134** (unused). Q-155-106 stays reserved.

## 11. Every file of this part, with sha256

| File | sha256 |
|---|---|
| v13/scripts/lib-v13.sh (546 lines) | bb902250122c832abbbbb064269cf97041de86581edf7b8bc69fae559dee9576 |
| v13/scripts/selftest-v13.sh (3278) | c19ae77af87803b15242c27ce19fdb354bac299a18dfd5294e5ef269e721971c |
| v13/scripts/README.md (760) | 350331dd8152b05688ec30d5ff4f7c8149f710a2d1c9d4090339e2ed32792f77 |
| v13/spec-v13.md (1853) | 9d0b0fe4374926034b2797665d5d169734425f3578451ee474d61d91378f1801 |
| v13/docs/docs-hop-160a-2026-12-17.md (37, 0444) | d6e05d9d10d2c431a6f6c34f723a60eb5f57134fb433f2283d297c697c086545 |
| v13/docs/b1ref-order-161a-2026-12-17.md (67, 0444) | 6993916edd8b31ad68178f3befae90fa842269b874468cf3b5b0c866c3cd6f6c |
| v13/scripts-sha256-v13.txt = fix14-edit/list-final-build.txt | fc9c06840f093c40c557db214f90334bc085f02107db7b81c9ccbbe3cd8dda47 |
| v13/MANIFEST.sha256 = fix14-edit/MANIFEST-final-build.sha256 | 8fd2ca15d0b159ec59e873916faea8e8961e40824e22840961070e991ae02059 |
| v13/work/list-a325089e.txt (old list) | a325089e7e7966b0e2bcd7fcdc468951ad61a3a2ab0550a15457a6a9b3e51ec6 |
| v13/work/list-7de40f14.txt, list-f0a8420d.txt (L1, L1b) | 7de40f146d263b9dbffe5d002822ac7239b1ad6ed98b9485a3971c0a5ca8e78e, f0a8420d50c95b96b586144589b94fb74eb08d495f946e8e17b3e29e864817e6 |
| v13/work/pre-fix-14-files.sha256 (7) | 7860ab6d860bb9dd2fb31cca444dd398360991ff15f102367bef2fe4a4e3acfa |
| v13/work/fix14-edit-files.sha256 (14) | 32470ecc6ae9fd0e02c193233188d09309a456b978cd533f7aa190e25dfb87ba |
| v13/work/fix14-harness-files.sha256 (11) | 1bfaeefb2d15be1982820e832eff560e858dd499120f66bef4d91a709c55ab14 |
| v13/work/fix14-dry-files.sha256 (12) | 8efc59d00a0c0155e4151709c4bcfe4434d454684c25e0c845ae14b518879972 |
| v13/work/fix14-starts-read.txt (127 lines) | ca72582a52b0967541465be6080efa9515747ebd22cd363280cfc7cb7e426f5c |
| fix14-edit/lib.diff, selftest.diff, selftest-2.diff | c9119de99be63e6750272d07d8a440bfc24d884e391b2fb491077dab85fbf501, 4d6ee03e27714f81510165e6aa1cccebdc67556080c53e61700ec75183ed97de, e1f18239068bba28c401d1fa561ee116594f3b831ad899ebd9fcd2f234eb5618 |
| fix14-edit/README.diff, spec-v13.diff | ec9e8b6671a07fcd7a822e6703e85363dd4ea4f4b226e78b66f026db0572f051, a9e30a2b54e98790e45988d8c410260fca6da02cc4ce90cba9b00d094a10e697 |
| fix14-edit/fix14-readme-edit.py, fix14-spec-edit.py, fix14-dated-texts.py | 981684d8582c9b1e4d382a1a30dd7423aa5dbe7067f8fd0cef1ee241d77f8aae, 7d9800bddff86b7cb91cce32de514c45621dd0b27b9b50cf2709cb9bc5a3e066, 633b7390b693a3a63dc97c344f5e3017813693a38afdcb1d9c8684ad3bdb847a |
| fix14-harness/harness.sh, harness-2.sh | f8beb79beaf52032c50c65c85fc6c9fba92de544bc173bee370123f4da12470e, 1159acce4c6438a774f44d77d8e523ba8b5366cff3f048e3392f2e0012556b8d |
| fix14-harness/harness-old.out, -old-2.out, -new.out | bf08e0ca0b4b6280d38af431aa7e27b1a90333c2f2af5ea3003753a664b82922, 422178e100a710df87aef48ddf7e56e79c68c36470730b7fb34e1dd9d00188f7, 4a5b58378c0e23c2718f1f399f625ba016a7f7bc436993995176140a258b05d5 |
| fix14-harness transcripts old, old-2, new | 86a76467ab6b71f3b78b0badbb6e4f79605771b8b730ae5b4a8d3e2b5308d11e, 29db2c0a45639d4d70292f0bb2ba2b56f3751a397873bdd8bb4f8483a2c8f9e7, 35cfe6db4429e569684c3ac5ae316a00de31db137e099332f512d59059f3c928 (the .err files are empty: e3b0c442) |
| fix14-dry/ six outputs | d4afc392... (4), eff99625... (5), be9d90c3... (order), 1a858d80... (list-for 4), 50d81bea... (ext-check 4), a65c2735... (ext-check 3g); full sums are in fix14-dry-files.sha256 |
| b1/notes/RB-31-actions-noat-50.log | 18e86d1691a62620ba311fc3feb44e583e464a8b91b021319598a8e77b564639 |
| b1/notes/v13-fix14-running-stages-5ce2f57b.txt (S-7), v13-fix14-notes-plan-f32ae69d.md | 5ce2f57b..., f32ae69d... (cmp-equal to their sources) |
| sjl-rest2/running-stages.txt (in-stage) | 9a566d9135c91c4eec8b00e09a66f510e99f41bec8fb8383dcfe604e15645075 |
| b1/scripts/scripts-sha256-cont.txt (10514) | cee7503de5b0b2e34eccb65d973f66f4d30c7f38d6adb09dd7b4d48b9c095387 |
| unchanged: config, run-step, check-step, admit, commit-candidate, prestart | b80deee2…, 9509052a…, 5b17a0b7…, 57368f73…, 840fcbe3…, defe91dc… |
| b1/notes/v13-fix14-actions.log, this report | the report's sum is in the log's last line; the log's own sum is in no line of it |
