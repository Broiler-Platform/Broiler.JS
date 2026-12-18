# SJL-15.5 B-1 redo: v13 fix 15 (answers 165a, 169a, 170a; ruling (cvii)), fixer's report

This fix is on paper and in fake mode only:
- No gated run, build, launch, run-step, mk-tree or commit-candidate was run by hand, and no dotnet or node was run by
  hand. The self-test's own fake-mode text ran in part, through two harness files (reading (xix)).
- No commit, branch move, push or fetch was made (ls-remote only, filtered to named refs).
- `config-v13.sh` (b80deee2) was never read by hand: it was hashed only, and the SharedJoin grep named the 25 other
  list paths. Every list was built over named paths, never by a glob over `v13/scripts`.
- Nothing was written under `b1/c3g-g`, `b1/r4`, `rb32`, `$REF` or the worktree. `find -newermt '2026-12-18 05:45:00'`
  of `b1/c3g-g` and `b1/r4` gave 0 before and after the dry reading. The worktree is at HEAD = `sjl-15-5` = R4
  4234139b with `status --porcelain --ignored` 0.

Paths are relative to `sjl-rest2/s155/` unless they start with `/`. "Log line N" means line N of
`b1/notes/v13-fix15-actions.log`; "AL L" means a line of `b1/notes/actions-v13.log`.

## 0. Result

- **New `B1_LIST_SHA256` = `8a59813ef7f61655146f28d708a3ebf587c84375e371c3967c85d74075b7f313`.**
  - It has 26 entries, and `-c` gives 0 not OK.
  - MANIFEST is `6903039e70460f7902baca575e65693ab4c2531225bd3f6b03fa46681046a15f` (44 paths, 0 not OK).
  - The old list fc9c0684 is kept at `v13/work/list-fc9c0684.txt`.
- **All four items are made in `lib-v13.sh` only** (bb902250 -> f89baf15):
  - 165a: the lib-held order is `1 1a 1b 1c 2 3a 3b 3c 3d 3e 3f 3g 4a 4b 4c 4d 5 6 7 8 9 10 11`
    (`B1REF_COMMIT_ORDER_165A`). 4 is refused. `to-commit *` is still 11. 4a-4d take 3e's route.
  - 160a moved and 169a: `DOCS_HOP_ONE_IDS="3c 4a 5 6 7 8 9 10 11"`, answers 3c=130a, 4a=160a, 5..11=169a.
  - 170a: owner-table rows 4a, 4b, 4c and 4d, each 170a, with prior list `-` (no carry needed).
  - SharedJoin: **no guard is needed.** `BROILER_JS_SHARED_JOIN` cannot reach a gated step's compiler
    (`dotnet_env`'s `env -i` allowlist). Self-test cases 2m and 16a5 prove it.
  - `config-v13.sh`, `run-step-v13.sh`, `check-step-v13.py`, `prestart-v13.sh`, `devcheck-v13.py`,
    `commit-candidate-v13.sh`, `admit-v13.tsv` and the reference are unchanged.
- **No STOP and no owner question.** No config edit was needed. Q-155-140 is not used.
- **Three dated texts** under `v13/docs/` quote 165a, 169a and 170a verbatim. Each was copied by program and checked as
  a substring of the records.
- **Self-test:** 35 new t calls and 20 changed expectations.
  - The harness gave **517 PASS, 48 FAIL on the old lib**: the 47 predicted, plus one harness-wrapper artifact (1b2).
  - It gave **565 PASS, 0 FAIL on the new lib**, as predicted per section.
  - The full self-test was not run. Its predicted result is **1052 passed, 0 failed** (1017 + 35).
- **Dry reading under 8a59813e:**
  - `docs_hops WT R4 o3g 4a` gives rc 0 and one hop.
  - `docs_hops ... 4` gives rc 1.
  - `b1ref-list-for 4a` gives 140a's list, and `b1ref-ext-check 4a` is OK by 2026-12-16T15:46:57Z.
  - The owner row for 4a is `170a ... - 15 (cvii)`. 4 is not listed.
- **Cont list:** `dd5837fae2955c6c968f9ec88687e8cfd52e9c51e2180f85a1653cd2df66d094` (10640 entries), after two batches.
  - The backup is unchanged at f6fbe29c, and nothing was pushed.
  - `running-stages.txt` is left in-stage for the Close (the `v13-fix15` row, a2cf2eee).

## 1. Re-entry, the late departures and the first cont batch (log lines 1-6)

**State at re-entry** (log line 2) was as the brief states:
- ls-remote, filtered and run first: the backup is f6fbe29c, main is 18345e2b, and there is no `sjl-15-5` ref.
- `sjl-15-5` = HEAD = R4 4234139b (parent o3g 0d446088). The worktree is clean (porcelain --ignored 0, stash 0).
- The four kept commits 6c3c48ac, b0717087, c51323ad and f1460ed0 each read as `commit`. No gc or prune was run.
- gated.txt reads `none 2026-12-17T20:21:40Z`. running-stages reads `none 2026-12-18T00:14:23Z` (5862f19a).
- The list is fc9c0684 (26), MANIFEST 8fd2ca15, lib bb902250, admit 57368f73 and config b80deee2.
- The cont list is f482c006 (10626 entries; cont-check OK). live was empty. actions-v13.log had 44278 lines.
- The bundle is a97c6497.

**Late DEPARTURE** (the brief's first item):
- AL L44288 (pair L44286-L44287) records the RB-32 verifier's four read-only slips from `rb32-wf-output.md` 684b4fb3
  (`result.verify.problems` items 6-9):
  - a `| cat -A`;
  - a `printf '%s '` step label in a loop;
  - three reads without their own test -e;
  - one failed `git cat-file -t` usage.
  Their bounds are 2026-12-18T00:16:17Z to 00:21:00Z.
- A grep of actions-v13.log came first. The last DEPARTURE was L44227 (00:12:33Z, the RB-32 closer), and none named
  these.
- The first try was refused by dep's guard because the second had turned. Nothing was written for it.

**S-7, running-stages and the first batch** (log lines 4-5):
- The S-7 copy `b1/notes/v13-fix15-running-stages-5862f19a.txt` and the plan copy
  `b1/notes/v13-fix15-notes-plan-8eec01df.md` were made 0444. Each is cmp-equal to its source.
- `running-stages.txt` was then rewritten as the header plus one `v13-fix15` row, text
  `v13 fix 15 (165a, 169a, 170a): ...` (a2cf2eee).
- Batch 1 (05:47:10Z) listed five entries:
  - `RB-32-actions.log` 913894f0 (as it finally stands; 41 lines, 0 at-signs);
  - the plan copy;
  - `rb32/work/close/scan-paths-2.txt` eaa12f2b (not listed before);
  - `rb32-wf-output.md` 684b4fb3 (out of backups);
  - the S-7 copy.
- The cont list went f482c006 -> e8fb9be1 (10631). The pairs are AL L44292-L44295, and HASHCHECK was OK 5 of 5
  (AL L44296-L44310).

**Pre-fix copies** (log line 6): `v13/work/pre-fix-15/` holds lib, selftest, README, run-step, commit-candidate, spec,
MANIFEST and the list. Its file list is `v13/work/pre-fix-15-files.sha256` (4167ea2e).

## 2. The change (items 1-4)

### 2.1 What v13 did before (log lines 7, 9)

- **The order.** lib L447-L451 set config's 12 ids to 161a's `... 3g 4 5 6 7 8 9 10 11`.
  - run-step reads the order only at step d (L106: an id outside it gives rc 2).
  - `b1ref_list_for`, `b1ref_ext_governs` and `b1ref_ext_check` read it.
  - commit-candidate reads no order.
- **docs_hops** (L295-L333): `DOCS_HOP_ONE_IDS="3c 4"`. The answer map was read bare at L321 (fix 14 close MN-2).
- **The owner table** (L352-L368): rows 3c (136a, prior c67f0b3d) and 3e (147a, prior ce7bddb5).
  - commit-candidate L87-L91 takes the row's prior list only on the owner route (`c/STEPC.txt` 'stop').
  - L103-L106 read it only for a step whose `env.txt` names a list other than the current `B1_LIST_SHA256`.
  - So for a commit whose a-e run under one list, the carry is never read.
- **`BROILER_JS_SHARED_JOIN`.** It is named in no v13 file except possibly `config-v13.sh`, which was not read (grep of
  the 25 other list paths and the spec: 0). It cannot reach a gated step's compiler:
  - Every dotnet, node and runner process of a step starts under `clean()` = `dotnet_env` (run-step L252):
    - builds L267-L269;
    - tests L322-L323;
    - tools L329, L348 and L373;
    - probes L399, L446 and L480;
    - vectors L441;
    - test262 L454 (`clean --node`);
    - snippets L472.
  - `dotnet_env` runs `env -i` (lib L73) with only these, plus a NAME=VALUE that the call itself names:
    - `DOTNET_PASS_NAMES` (L46: HOME, USER, LOGNAME, SHELL, the proxy and CA names);
    - `PATH`;
    - `DOTNET_ASSIGN` (L53-L55).
  - run-step names only `BROILER_VECTORS_REPORT`, `PROGRAM` and `PROBE_SECONDS`.
  - Every python3 call runs under `clean_env` (L89-L100, `env -i` at L99).
  - run-v13's stop-servers runs under `dotnet_env` (L70).
  - Compile, dev and diag command files call `lib-v13.sh dotnet-env` (e.g. `b1/c3g/compile-1-command.txt`'s `dn()`).
  - The variable can reach only the bash and python of the step's own chain (run-v13.sh L56-L58: `procs-v13.py measure`
    keeps the caller's environment; then wrap and run-step). None of them reads it.
  - README L53 already states `BROILER_*` unset in the dotnet environment.

### 2.2 The mechanism (`v13/work/fix15-edit/lib-final.diff` 3da41035)

**(1) 165a, in 161a's override form.**
```
B1REF_COMMIT_ORDER_165A="$B1REF_COMMIT_ORDER_CONFIG_161A 4a 4b 4c 4d 5 6 7 8 9 10 11"
case "${B1REF_COMMIT_ORDER:-}" in
  "$B1REF_COMMIT_ORDER_CONFIG_161A"|"$B1REF_COMMIT_ORDER_161A"|"$B1REF_COMMIT_ORDER_165A") B1REF_COMMIT_ORDER=$B1REF_COMMIT_ORDER_165A ;;
esac
```
- Every site that sources lib reads the new order with no edit of its own: run-step's step d, prestart, lib's B1REF
  functions, and the check-step calls they make.
- 4 is outside the order, so it is refused:
  - `b1ref-list-for 4` gives rc 2;
  - `b1ref-ext-check 4` is refused;
  - run-step's step d of a folder naming 4 gives rc 2;
  - at every step over R4, `docs_hops` refuses 4.
- `to-commit *` = the last id = 11. 4a-4d sit after 3e, so `b1ref_ext_governs` gives 140a's list (pin d4a690f4, base
  34e40da4, the same proof).
- 1 to 3g keep their places, lists and rows (28p2's control).
- Any other config value is left as it is (fail safe).
- `B1REF_COMMIT_ORDER_161A` is kept as a name.

**(2) 160a moved and 169a.**
- `DOCS_HOP_ONE_IDS="3c 4a 5 6 7 8 9 10 11"`.
- `DOCS_HOP_ONE_ANSWER_OF=([3c]=130a [4a]=160a [5]=169a ... [11]=169a)`. It is read as
  `${...:-no answer mapped}`, which takes fix 14's carried MN-2.
- The id refusal now reads `... 87a, 97a; 5 to 11 over one docs-only commit each; 169a; 4a over one docs-only commit,
  R4 before 4a; 160a, moved from 4 to 4a by 165a; and 3c over one docs-only commit, R3 before 3c; 130a)`. 3c's clause
  stays last, so 19r2 is unchanged.
- Every hop is checked by the existing code:
  - at most one first-parent step;
  - never a merge (refused by its own text, naming the id's answer);
  - nothing outside `docs/`;
  - none of `STEP_INPUT_PATHS`.
- 4b, 4c and 4d have no hop. Each stands on the one before, so `docs_hops` passes with no line when the parent is the
  previous gated commit (19t1b). With one docs-only commit between them it refuses (19t1).
- 12 and every other id are refused.

**(3) 170a.**
```
stepc_owner_row 4a 170a stepc-owner-170a-2026-12-18.md 601188f4…98af - 15 '(cvii)'
(the same for 4b, 4c and 4d)
```
- **The prior list `-`.** 170a comes before 4a's candidate stage, so each lettered commit's a-e run under one list and
  no carry is needed. Fix 13's code reads a row's prior list only for a step whose `env.txt` names another list, and
  only on the owner route. run-step always writes the 64-hex sum there, never `-`. So a 4a step taken under another list
  is refused at that step, as for an id outside the table (9z10).
  - If a v13 change ever fell between a lettered commit's c and d, that change would name the row's prior list (a new
    text and a new list), as fixes 11 and 13 did.
- **The fix column** names the fix that added the row (15). commit-candidate prints it only when a carry is used, which
  never happens with `-`.
- **Each lettered commit needs a listed record before d**, in fix 11/13's four-line form (the 170a text, section 4).
  Each of these is refused by its own existing branch: both takings failed, another stop key, a missing record, an
  unlisted record, a record with other figures, and a record naming another answer (9z3-9z8).
- 3c's and 3e's rows are unchanged (9g-9y17 pass unchanged but 9y0/9y9/9y15, which read the table's ids).
- 4 and 5 to 11 are outside the table (90a's end; 9z9).

**(4) SharedJoin.**
- No code change. The cases are:
  - 2m (section 2, by hand):
    - `dotnet-env` with the caller's `BROILER_JS_SHARED_JOIN=check`: the name is absent, `others 0`;
    - control: the fake dotnet outside `dotnet_env` sees it;
    - a command naming it in its own NAME=VALUE list passes it (the listed diag command file's form);
    - `clean-env - printenv` of it gives rc 1 and prints nothing.
  - 16a5 (section 16): 16a's reference step c runs with the variable exported. run-step's build and dotnet test records
    exist and hold no such name.
- Both pass on the old lib and the new, because there is no lib change to test. They prove the property.

**Comments** (fix 14 close RS-2, carried to this lib change): lib names its six dated texts of fixes 14 and 15.

### 2.3 Dated texts (log line 12)

All three were written by one `python3 -I -B` call (`fix15-edit/fix15-dated-texts.py` 0418e8db):
- It asserted the records' prefix bec2b613 and the starts of L1196 and L1197.
- It cut the opening of L1196 and the 165a, 169a and 170a segments mechanically, and quoted (cvii) L1197 whole.
- It checked each quote as a substring of the records and read it back from its file.
- It opened each file with mode `x`. The files are now 0444.

The three texts:
- `v13/docs/split-4-165a-2026-12-18.md` = `4e87dd2618deef4c648632582d2339541ca93c7eed6c86e2d4ce71f6b408ec4c` (63 lines).
  Sections: the answer, the ruling, the order under 165a (4 refused; `to-commit *` = 11; 4a-4d on 3e's route; 1..3g
  unchanged; commit-id filing), and what reads it.
- `v13/docs/docs-hop-169a-2026-12-18.md` = `071407374db5c01718fd5d63a0da00baa600079e02e208677d2cac188393fdc6` (58 lines).
  Sections: the answer, the ruling, the scope (3c, 4a, 5-11; 4b-4d none; the checks; by id and count; config
  unchanged), and what reads it.
- `v13/docs/stepc-owner-170a-2026-12-18.md` = `601188f41a0b05cf8a7ac92e488fee7797bc1bb4786fd0a1dc9aabeea4fa98af` (79
  lines). Sections: the answer, the ruling, the scope (4a-4d only; each answer for its own commits; both failing stops),
  the record form, the prior list `-` and why, and what reads it.
- One wording slip is kept, because a dated text is not edited: the 170a text's provenance line 7 runs past 120 columns.

### 2.4 Alternatives not taken

- **A lib override of `NOT_MADE_IDS` for 4.** Its refusal text names 92a. Today 4 is refused by the order and by
  docs_hops.
- **A run-step refusal of the switch, or a `clean_env` drop.** Nothing reaches the compiler to drop, and a refusal
  would add a run-step change for no effect.
- **A prior list naming `fc9c0684`.** No 4a step can be taken under it, because that list refuses 4a in both the order
  and docs_hops.
- **Any config edit**, including `NOT_MADE_IDS` and a per-id hop table in config.
- **Pinning the hops to records-commit ids.** They are by id and count, as (lxxii)(2) ruled.

## 3. Carried items

| Item | Outcome |
|---|---|
| MN-2 (fix 14 close: the answer map not tied to the ids) | **Made**: `${DOCS_HOP_ONE_ANSWER_OF[$id]:-no answer mapped}`. |
| RS-2 (name the dated texts in lib's comments) | **Made** for fix 14's three texts and fix 15's three. |
| RN-1 (README R-36: devcheck takes `--b1ref-order` by hand) | **Made** as a correction inside the new R-37. |
| RN-2 (spec "N-34" for 162a reads N-41) | **Made** as a correction inside the fix 15 paragraph. The fix 14 text itself is not edited. |
| M-3 (run-step's header, now also lacking 4a's and 5-11's hop), check-step's and devcheck's order docstrings | **Carried** to the next run-step change. Nothing in run-step changed. |
| commit-candidate L16-L18 comment naming only the 3c and 3e rows | **Carried** with M-3 (a comment only; commit-candidate is not changed). |
| MN-1, RN-3, SN-1-SN-3 | **Carried** to their next changes. |

## 4. New v13 list and MANIFEST; what 4a's first stage must file or check (log lines 14, 19, 22)

**Lists.** Every list was built over the 26 paths named from the old list's own lines (`fix15-edit/list-paths.txt`
1d446b31; `xargs -d '\n'`; no glob):
- Intermediate L1 `4777bd65` (selftest cb9474fb only, for the old-lib harness), kept at `v13/work/list-4777bd65.txt`.
- Final `8a59813e`. Against fc9c0684 three sums differ:
  - README.md 350331dd -> ea652e7c
  - lib-v13.sh bb902250 -> f89baf15
  - selftest-v13.sh c19ae77a -> 63ebbd19
- MANIFEST went 8fd2ca15 -> 6903039e: those three, plus spec-v13.md 9d0b0fe4 -> d438b48b.
- The three dated texts are not MANIFEST paths. The cont list holds them.

**What 4a's first stage must file or check** (log line 22):
- Export `B1_LIST_SHA256=8a59813e` (or the Close's list).
- `commit-id.txt` is one line `4a<TAB><o4a sha>`, cont-listed before the first step. A folder naming 4 is refused.
- After the pair lib, lib, and before the first gated step: `lib docs_hops WT R4 o3g 4a` gives rc 0 with one hop.
  A3_PREV is `b1/c3g-g` (label map ec12c563).
- 4b stands on 4a, 4c on 4b and 4d on 4c, each with no hop. **No records commit may fall between 4a and 4d.** RB-31
  SI-1's corrections and 165a's records ride the records commit after 4d, and 5 may stand over it (169a).
- After the first launch: `lib b1ref-ext-check 4a` OK, naming 2026-12-16T15:46:57Z (not "now").
- The four kept commits must stay resolvable (162a): no gc and no prune.
- Every c4a-dev<k> devcheck is given `--b1ref-list "$(bash lib-v13.sh b1ref-list-for 4a)" --b1ref-order "$(bash
  lib-v13.sh b1ref-order)" --commit-id 4a`. The label `c4a-dev1` fits run-step's `^c[0-9a-z]+-dev[1-9]$`.
- **The owner record, only on a stop.** A timing-only fail-then-pass at step c writes `b1/c4a-g/stepc-owner.txt` =
  `lib stepc-owner-expect <folder> 4a` (170a, the text at 601188f4). It is filed, cont-listed and recorded by a launch
  before d's first launch. Nothing is filed otherwise.
- **SharedJoin.** Nothing is filed. The 167a diag run sets the switch only in its own listed command file, as a
  NAME=VALUE after the label of `lib-v13.sh dotnet-env` (2m3's form).
- Nothing new is filed for B1REF.

## 5. Self-test (item 6; log lines 10, 11, 13-16, 20)

**Predictions** were written in log line 10 before any edit, harness run or dry reading. Line 13 adds the harness
composition: sections 1 and 2 are taken whole, because 16a2 and 16a3 read 2h's E5 and `xl`.

**Cases** (`selftest-v13.sh` c19ae77a -> 63ebbd19, 3278 -> 3366 lines; `fix15-edit/selftest-final.diff` d298f5fa):

| Case | Section | What (t calls) | Old lib |
|---|---|---|---|
| 2m1-2m4 | 2 | the caller's switch absent from `dotnet-env` (by name, others 0); control sees it; a command naming it passes it; `clean-env` printenv rc 1 (4) | pass x4 (no change to test) |
| 16a5 | 16 | 16a's reference step c run with the switch exported: build and test records exist, name absent (1) | pass |
| 9y0, 9y9 x3, 9y15 (changed) | 9 | the table's ids `3c 3e 4a 4b 4c 4d` in the ids line and the id-branch texts (5) | FAIL x5 |
| 9z0 | 9 | rows 4a-4d: 170a, text, pin, `-`, 15, (cvii) (1) | FAIL |
| 9z1 | 9 | 4a by a listed 170a record: refused only at HEAD, c -> c-35c, OK line naming the text at its pin; record = stepc-owner-expect (2) | FAIL x2 |
| 9z2 | 9 | 4b, 4c, 4d likewise (3) | FAIL x3 |
| 9z3-9z8 | 9 | 4a: no record, unlisted, other figures, 147a's answer, both failed (naming 170a), another stop key, each by its own branch (6) | FAIL x6 |
| 9z9 | 9 | 4 and 5 with a valid-looking 170a record: the id branch naming the six ids (2) | FAIL x2 |
| 9z10 | 9 | 4a's a-c under another list: refused at a (no carry) (1) | pass (control) |
| 28p1 (2), 28p2, 28p3, 28p4 (2), 28p6 (4a), 28p7 (4a), 28q1 run-step (4a) (changed) | 28 | the 23-id order; 140a's list 14 times; 4a in place of 4 (9) | FAIL x9 |
| 28r1-28r6 | 28 | 4 refused by `b1ref-list-for` (2) and `b1ref_ext_check` (1), naming the order; 4e refused; 4a-4d 140a's list; 4b-4d ext-check OK; run-step's commit-4 step d rc 2 naming the order (6) | FAIL x5, 28r2 pass (control) |
| 19s1-19s6 (changed) | 19 | 4a over R4 passes; 4 over R4 refused with the new text; 4a over two, a merge (160a), a step input or outside docs/ refused (6) | FAIL x6 |
| 19t1-19t8, 19t1b | 19 | 4b over R4 refused (new text); 4b on its gated parent no hop; 5 over R4 passes; 5 over two, a merge (169a), a step input, outside docs/ refused; 11 passes; 12 refused (9) | FAIL x8, 19t1b pass (control) |

- There are 35 new calls and 20 changed expectations. No `/dev/`, `2>&1` or `<(` appears in an added line.
- The label slip: the new cases were first named 2l1-2l4, which collided with section 2's `2l` clean_env cases. They
  were renamed 2m1-2m4 after the old run. The two diffs differ in those six lines only.

**Harness** (`v13/work/fix15-harness/`):
- `harness.sh` c856085f (from cb9474fb) and `harness-2.sh` 1fc63df6 (from 63ebbd19) use the same line ranges:
  - setup L1-L404, with HERE given;
  - sections 1 and 2 (L405-L539);
  - 6, 7, 8, 10 and 9 (L635-L1288);
  - 16's head through 16a5 and its next cleanup line (L1432-L1495);
  - an `unset SELFTEST_STOP_AFTER_HEAD_ENV`;
  - 26, 27 and 28 (L2405-L3114);
  - 19r, 19s and 19t (L3235-L3316);
  - a footer on fd 3.
- harness-2's bash wrapper skips its own V13CHECK pair when `B1_LIST_SHA256` is empty (1b2).
- A planned DEPARTURE preceded each run: AL L44316 and L44321.

| Run | Lib | List | Result | Output |
|---|---|---|---|---|
| OLD | bb902250 | 4777bd65 | **517 PASS, 48 FAIL**, rc 1. The 47 predicted FAILs are exactly those shown, plus 1b2: the wrapper's own V13CHECK with the list unset returned 91 before lib's v13c ran (a harness artifact; section 1 was not in fix 14's harness; the full self-test has no wrapper). Per section: 1 25/1, 2 48/0, 9 125/19, 28 77/14, 19 20/14, the rest all pass. | `harness-old.out` 6d26bd3d, transcript dd75d1dd |
| NEW | f89baf15 | 8a59813e | **565 PASS, 0 FAIL**, rc 0. Per section: 1 26, 2 48, 6 101, 7 8, 8 7, 10 15, 9 144, 16 12, 26 39, 27 40, 28 91, 19 34, each as predicted. | `harness-new.out` 82fd18d6, transcript 9b355cb4 |

- The run folders `v13/selftest/run-20261218T060042Z-2255` and `-060516Z-5195` are kept and unlisted. Both stderr
  files are empty.
- **Predicted full self-test** (the Close's run): **1052 passed, 0 failed**.

## 6. Dry reading (item 8; `v13/work/fix15-dry/`, log line 21)

All calls were made under list 8a59813e, each after its pair (AL L44324-L44338: 14 V13CHECK and 1 HASHCHECK, all OK).
They are records, not checks. Each call wrote stdout, stderr and rc to files, and every `.err` is empty but list-for 4's.

| Call | rc | Result (file) |
|---|---|---|
| `lib docs_hops /home/user/js-sjl155 R4 o3g 4a` | 0 | `hop 4234139b… docs-only (parent 0d446088…)` (`docs-hops-r4-o3g-4a.txt`) |
| `lib docs_hops … 4` | 1 | `docs-hops FAIL: commit 4 may not stand over docs-only commits (only 3a 3b: …; 5 to 11 over one docs-only commit each; 169a; 4a over one docs-only commit, R4 before 4a; 160a, moved from 4 to 4a by 165a; and 3c …; 130a)` |
| `lib b1ref-order` | 0 | `1 1a 1b 1c 2 3a 3b 3c 3d 3e 3f 3g 4a 4b 4c 4d 5 6 7 8 9 10 11` |
| `lib b1ref-list-for 4a` | 0 | `<abs>/v13/docs/b1probe-ref-2026-12-16-140a.tsv` |
| `lib b1ref-list-for 4` | 2 | stderr: `commit 4 is not in B1REF_COMMIT_ORDER (… 4a 4b 4c 4d …)` |
| `lib b1ref-ext-check 4a` | 0 | `b1ref-ext OK commit 4a: … d4a690f4… (pinned) …; in the cont list recorded at 2026-12-16T15:46:57Z, by 2026-12-16T15:46:57Z (the first launch of a commit after 34e40da4…)` |
| the owner row (lib sourced) | 0 | `4a listed 170a <abs>/v13/docs/stepc-owner-170a-2026-12-18.md 601188f4… - 15 (cvii)`; `4 not-listed (STEPC_OWNER_IDS: 3c 3e 4a 4b 4c 4d)` |

The file list is `v13/work/fix15-dry-files.sha256` e5ab8584 (21 files).

## 7. Cont batches

| Batch | Entries | Cont list | HASHCHECK |
|---|---|---|---|
| 1 (05:47:10Z) | the five of section 1 | f482c006 -> e8fb9be1 (10631) | 5 of 5 OK (AL L44296-L44310) |
| 2 (06:07:52Z) | the three dated texts; lists fc9c0684 and 4777bd65; file lists of pre-fix-15 (4167ea2e), fix15-edit (4ed3f723, 14), fix15-harness (1ea05a40, 8) and fix15-dry (e5ab8584, 21) | e8fb9be1 -> dd5837fa (10640) | 9 of 9 OK (AL L44343-L44369) |

**Not listed** (left for the Close, as in fix 14):
- this report and the log;
- the changed v13-list files (hc refuses them), and spec-v13.md;
- the two harness run folders.

## 8. Departures, slips and corrections

- **Late**: AL L44288 (the RB-32 verifier).
- **Planned** (one per harness run): AL L44316, L44321.
- **Own slips**, recorded at the time by AL L44291, L44313 and L44377:
  - reads with no test -e of their own path in the re-entry call and later (an `ls` of `b1/c3g`, `ls -d` of the run
    folders);
  - a `printf 'rc %s' $?` in a read-only shell check;
  - a `printf ----README` separator;
  - two bare `printf '\n'` line breaks;
  - a harmless `test -e` of a nonexistent name;
  - the refused first dep try;
  - the READING line stating a grep result before the grep (log line 9's CORRECTION);
  - the 2l/2m label collision found after the old run;
  - lib.diff taken before the last comment reflow (lib-final.diff is the full diff).
  - None changes a figure or a result.

## 9. For the session (recommendation first)

1. **165a's form** (2.2 (1)). Recommended: rule that `B1REF_COMMIT_ORDER_165A`, set over config's constant as 161a's
   was, carries out (cvii)(1). 4 is refused by the order and by docs_hops. Not taken: `NOT_MADE_IDS` (a config edit).
2. **169a's form** (2.2 (2)). Recommended: by id and count, one hop each for 4a and for 5-11, 4b-4d none, as (lxxii)(2)
   ruled for 3c.
3. **170a's prior list `-`** (2.2 (3)). Recommended: accept it, with the rule that a v13 change between a lettered
   commit's c and d names that row's prior list in its own change.
4. **SharedJoin** (2.2 (4)). Recommended: rule that no guard is needed, on the cited lines and 2m/16a5. Not taken: a
   run-step refusal.
5. **The Close:**
   - run README step 6 under 8a59813e (predicted 1052/0);
   - list this report, the log and the changed v13 files by copy;
   - keep the two harness run folders out of the cont list and the backup;
   - `backup-v13.sh --no-push` hygiene, then a fast-forward from f6fbe29c;
   - running-stages none after its S-7.
6. **RB-33 (4a)**: the brief items in section 4. No records commit between 4a and 4d.
7. **Departures**, no retake (section 8).

## 10. Owner question drafts

None. Nothing needed a config edit, check-step, admission or reference change, so there was no STOP. NEXT_Q stays
**Q-155-140** (unused). Q-155-106 stays reserved.

## 11. Every file of this part, with sha256

| File | sha256 |
|---|---|
| v13/scripts/lib-v13.sh (576 lines) | f89baf15deeda3aa70832dbc161c3b0cca90c12eb0328f5e8834cb132df49597 |
| v13/scripts/selftest-v13.sh (3366) | 63ebbd19a8d55cd0ec5838a3e4711487f0f11f8d1c76e827da854c512c80fbe5 |
| v13/scripts/README.md (811) | ea652e7c117304a56c4db08174e2ba424a01311d97cdb63da33e46a47c6cf89c |
| v13/spec-v13.md (1887) | d438b48b2c0624a402ae775209de3cad713072da7b5ab0b44d9345fac6e5ab93 |
| v13/docs/split-4-165a-2026-12-18.md (63, 0444) | 4e87dd2618deef4c648632582d2339541ca93c7eed6c86e2d4ce71f6b408ec4c |
| v13/docs/docs-hop-169a-2026-12-18.md (58, 0444) | 071407374db5c01718fd5d63a0da00baa600079e02e208677d2cac188393fdc6 |
| v13/docs/stepc-owner-170a-2026-12-18.md (79, 0444) | 601188f41a0b05cf8a7ac92e488fee7797bc1bb4786fd0a1dc9aabeea4fa98af |
| v13/scripts-sha256-v13.txt = fix15-edit/list-final-build.txt | 8a59813ef7f61655146f28d708a3ebf587c84375e371c3967c85d74075b7f313 |
| v13/MANIFEST.sha256 = fix15-edit/MANIFEST-final-build.sha256 | 6903039e70460f7902baca575e65693ab4c2531225bd3f6b03fa46681046a15f |
| v13/work/list-fc9c0684.txt (old list, 0444) | fc9c06840f093c40c557db214f90334bc085f02107db7b81c9ccbbe3cd8dda47 |
| v13/work/list-4777bd65.txt (L1, 0444) | 4777bd657dde419491bfc2402caee1a6be84737a8178b3dbdc6fe1a9b9a8bc15 |
| v13/work/pre-fix-15-files.sha256 (8) | 4167ea2ecc7728b41e1a5bb52116b7798eddcf4b1d6b7eb00a6e1a4e52343416 |
| v13/work/fix15-edit-files.sha256 (14) | 4ed3f723bf705872b9c39cf763c8098fdd70469efcc3203ad7a28bb48ac35378 |
| v13/work/fix15-harness-files.sha256 (8) | 1ea05a40dc46af97fea70b7ab3ae3831e8691795dd12b0a811c64220bf1c00c9 |
| v13/work/fix15-dry-files.sha256 (21) | e5ab8584a19b360279ca1fe9c686a411a2b7d01b10637a9bdca62416ea7dc983 |
| fix15-edit/fix15-dated-texts.py, fix15-readme-edit.py, fix15-spec-edit.py | 0418e8db0c62f6bc16cd9894026e98081127ca12b1511da3fd8c17878c4982a3, ac3c42f4c5fd1c52a31a5052c6f0bd7ac5ea6302c329c5394edc7619e1aa0e5f, 5f288a2ed57d504766a21b93e9b0319a8cb466946acc9e704591f7c1d584d5d7 |
| fix15-edit/lib-final.diff, lib.diff | 3da41035aacae93df3b3adcf872f4bb797f6fd9d82b156ab9d2fe1730356ad34, d6a00d36e921f28e7ebf7fab9f4ed97fa174759b7e53a3132e394528f00d93ac |
| fix15-edit/selftest-final.diff, selftest.diff | d298f5fa0331c97f4a12b5031f7897bed1b703f1dbbcaea273c08b5390a8d9ff, 71d7aa30cf3cdb389dc247ecac6d0e49112f89864db8ddef48b830f51dc808ec |
| fix15-edit/README.diff, spec-v13.diff | 9307d71eef33e401f74cf885973536e4583d28425645d6cf51a972321bdb89b2, 45ea6191bc421ebe069c2000f36f5dfe90b92357f36610089c51b53c1488e5ce |
| fix15-edit/list-paths.txt, manifest-paths.txt, list-L1-build.txt | 1d446b3190e89585485d95e5e1e1c0dbc8325421815be79cc9555f04564339ca, a1f263a340d6f04d7b55aa654df1c45ad48105e3a730b2413fdc975a00be81b6, 4777bd65… |
| fix15-harness/harness.sh, harness-2.sh | c856085ff4889b868a60b87a62318a62d64330bbc45d016d9d73a56f39538fd6, 1fc63df65a0dbdad6726743e92f6751073691d59ad20ec105291ae899ca1c95e |
| fix15-harness/harness-old.out, harness-new.out (the .err files are empty: e3b0c442) | 6d26bd3da5b5b136194f320ed5225915d940bf68eb7b25d949bf4aeb2e79732e, 82fd18d658b320959270822e28fdd67f3d4194ff62c83f582d97c72786f09f19 |
| fix15-harness transcripts old, new | dd75d1dd768c8c9315f871af6430354450d291720fbcdf1885eafde7582d649a, 9b355cb496d0cad122a4519cc9e938d53ce4bdcb72663ae23b0c50f3d323f646 |
| fix15-dry/ files | full sums in fix15-dry-files.sha256 (e5ab8584) |
| b1/notes/v13-fix15-running-stages-5862f19a.txt (S-7), v13-fix15-notes-plan-8eec01df.md | 5862f19a6429f266887e1451196b7982af3b97eb14a696d7790eba7526d4f6df, 8eec01df136a3de56000f450c62013ecf9498a04902058df5382117426055a9f |
| sjl-rest2/running-stages.txt (in-stage) | a2cf2eee9e94daac0e8eb251c6aa84656c220cf8c3cb6f149fea61467c13d3a9 |
| b1/scripts/scripts-sha256-cont.txt (10640) | dd5837fae2955c6c968f9ec88687e8cfd52e9c51e2180f85a1653cd2df66d094 |
| unchanged: config, run-step, check-step, admit, commit-candidate, prestart | b80deee2…, 9509052a…, 5b17a0b7…, 57368f73…, 840fcbe3…, defe91dc… |
| b1/notes/v13-fix15-actions.log, this report | the report's sum is in the log's last line; the log's own sum is in no line of it |

## 12. Review and close

This is the closer's section. The fixer's text above (sections 0-11) is not edited: where this section corrects it,
this section and the log's CORRECTION lines stand. "Log line N" means line N of `b1/notes/v13-fix15-actions.log`; "AL L"
a line of `b1/notes/actions-v13.log`. Finding IDs carry "15" so that they do not clash with fix 14's close IDs (MN-1,
RN-3, SN-1 to SN-3), which are still carried.

### 12.1 Result

- **Final `B1_LIST_SHA256` = `d51c22ab08510e160df612311c9557ac393c728169df6b0865a647c3c80bdb2e`** (26 entries, 0 not
  OK). MANIFEST is `67ba378776ab3707a9971212a789f43419b528b743e0161c12c16d1f9bdc1195` (44 paths, 0 not OK). The
  fixer's list `8a59813e` is superseded and kept as `v13/work/list-8a59813e.txt` (log line 35).
- **Changed at the close** (pre-close copies under `v13/work/fix15-close/pre/`, file list `pre-files.sha256` b8e1161b):
  - `lib-v13.sh` f89baf15 -> `5eacfa62bb17e852861fed5b26c3c6d9bcfc26c469e0defc1a86d4522128551c` (580 lines):
    `stepc_owner_row` holds a prior list `-` as an empty value, any other value as given (S15-S1); three comments
    made exact (R15-N3). No other line.
  - `selftest-v13.sh` 63ebbd19 -> `d4969c392550900d832ad71c8534036793dcebe1c17ac7541db02700c7642393` (3386 lines):
    9z0 expects that field empty; new 9z11; 9z10 rebased on `fc9c0684` and labelled a control; new 19t4-6 to
    19t4-11, 19t7-6 to 19t7-10 and 19t9; 19t1b and 28r2 labelled controls; comments (16a5 cites 2m2).
  - `README.md` ea652e7c -> `8d2fe45ad6bdd23c434641b7dd27d409ada67f1b1f385634089cb9a8d11a94e2` (829 lines) and
    `spec-v13.md` d438b48b -> `37f848a248eacf7cb699ba57db9c9de3de715d0efb061ca7a80034ed60a836f7` (1919 lines): dated
    notes only, inserted by one program (`v13/work/fix15-close/fix15-close-edit.py` 93d2d54f; R15-S2, R15-N4, M15-N1).
- **Unchanged:** `config-v13.sh` b80deee2 (hashed only, never read by hand), run-step 9509052a, check-step 5b17a0b7,
  admit 57368f73, commit-candidate 840fcbe3, prestart defe91dc, the three dated texts (4e87dd26, 07140737, 601188f4).
  The 170a text's section 5 still holds: rows 4a-4d read `-`; lib now stores that `-` as "none".
- **Self-test (README step 6) under d51c22ab: rc 0, 1065 passed, 0 failed** (log line 40), as predicted before the
  run (log line 31: the fixer's predicted 1052 plus 13 new t calls). `SELFTEST-LIST` start and end `d51c22ab... 26
  OK`; stderr empty. Transcript `v13/selftest/selftest-v13-d51c22ab-close.out`
  `d55bc223c8e0bb52672b39278616f68124f0cd506f0973aba2294b91ade27b44` (1100 lines). Run folder
  `v13/selftest/run-20261218T063005Z-21200` (4184 files, 28M; kept, unlisted). The real store was unchanged by it. The
  cont-listed `v13/selftest/selftest-v13.out` (8e162b49) was side-copied and restored.
- **(7) and (8) redone under d51c22ab** (log lines 36-37): the dry reading under `v13/work/fix15-close/dry/` (21
  files, `dry-files.sha256` ced285af) gives the fixer's results, with the owner row now
  `4a listed 170a <abs>/v13/docs/stepc-owner-170a-2026-12-18.md 601188f4... prior=[] 15 (cvii)` and
  `4 not-listed (STEPC_OWNER_IDS: 3c 3e 4a 4b 4c 4d)`. The paper check's items stand with the new list and one more
  rule: every step of a lettered commit runs under one list (no carry).
- Nothing gated, built, launched, committed or fetched (ls-remote only, filtered to the backup ref). The worktree is
  at R4 4234139b with `status --porcelain --ignored` 0; `sjl-15-5` never pushed. The cont batch, the backup and the
  running-stages rewrite follow this section; their figures are in the log's later lines.

### 12.2 Every finding and its outcome

No finding was blocking. IDs: M15 = mechanism lens, R15 = records lens, S15 = selftest lens; S = should-fix, N = nit;
numbered in each lens's order.

| ID | Lens, severity | Finding | Outcome |
|---|---|---|---|
| R15-S1 | records, should-fix | The fixer's transcript slips not recorded by any DEPARTURE (python3 with cwd /home/user and no list exported, separators, untested reads, the literal `/dev/null` string in the harness anchor checks) | **RECORDED** late by lib dep: AL L44394 (pair L44392-L44393), at transcript times 05:43:57Z-06:10:51Z, each confirmed by the closer's read of the fixer transcript (log lines 28-29). No retake: all read only. |
| R15-S2 | records, should-fix | Rows 4a-4d not named where the spec and README describe the owner table (spec 2.2, 2.5 item 3, the carry note; README row 2.5); notes cited at 7 items 2, 9, 16 but absent | **FIXED** by dated notes, new text only: spec 2.2, 2.5 item 3, the carry note, 7 items 2, 9, 16 and 19, a close paragraph, N-43; README rows 2.2, 2.5 and 7, R-37, step 5's list history, a close paragraph (log line 34). The list and MANIFEST were rebuilt (12.1). |
| S15-S1 | selftest, should-fix | The prior list `-` was held as a literal carry value: commit-candidate would carry a-c whose `env.txt` reads `B1_LIST_SHA256=-`; 9z10 could not tell old lib from new | **FIXED** in lib (ruling (cvii): lib only): `stepc_owner_row` holds `-` as an empty value, so `[ -n "$carry" ]` is false and nothing is carried; commit-candidate unchanged. Self-test 9z0 now reads the field empty and 9z11 (a-c naming `-`) is refused at a; under the fixer's lib f89baf15 both fail by reading (9z0 reads `-`; 9z11's a-c would be carried and the folder refused later, at HEAD), not run on it. 9z10 now names `fc9c0684` and is labelled a control. N-43. |
| M15-N1 | mechanism, nit | R-37 and the report read as if 4 is refused at every step; a 4 directly on its previous gated commit passes a, b, c and e and is refused only at d | **ANSWERED**, no code change ((cvii) asks only that 4 be shown refused): README R-37's close note gives the exact reading; 12.3 corrects the report; session item 12.5 (2): no folder names 4. commit-candidate never makes a 4 (step d stops at rc 2). |
| M15-N2 | mechanism, nit | 9z10 passes under the old lib too; 169a's map is read only for 5 and 11 | **FIXED** with S15-S1 and S15-N1: 9z11 discriminates; 9z10 is a labelled control; 19t4-6 to 19t4-11 read the map's merge text for 6 to 11 and 19t7-6 to 19t7-10 pass 6 to 10 over R4. |
| M15-N3 | mechanism, nit | The owner-row refusal line transcribed inexactly | **ANSWERED**: report section 6 (L327) and log line 21 quote `fix15-dry/stepc-owner-row-4a.txt` exactly (`4 not-listed (STEPC_OWNER_IDS: 3c 3e 4a 4b 4c 4d)`); the short form was in the fixer's handback summary only. The close's redo quotes its file exactly (12.1). |
| R15-N1 | records, nit | Log line 1 misstates the records read routes | **FIXED by CORRECTION**: log line 41. |
| R15-N2 | records, nit | Edit counts in log lines 11 and 17 | **FIXED by CORRECTION**: log line 42 (selftest 17 Edit calls; lib 9, 1 after lib.diff), from the review's count. |
| R15-N3 | records, nit | Three stale lib comments (fix 14's "still refused", the row doc's fix column, a one-phrase line) | **FIXED** in the close's lib change (no behaviour): fix 14's sentence now reads "Under fix 14 ... was refused ... (superseded by fix 15, below)"; the row doc names the fix that added a `-` row; `docs_hops`' header reflowed. |
| R15-N4 | records, nit | README and spec claim 2m and 16a5 show the switch absent from every call | **FIXED** by dated notes: README row 7 and spec item 19's close note read that 2m shows `dotnet_env` and `clean_env` drop it by hand and 16a5 that run-step's build and test records do not hold it; every other process rests on the cited code lines. The self-test header says the same. |
| R15-N5 | records, nit | The in-stage running-stages row names "the BROILER_JS_SHARED_JOIN guard" | **ANSWERED**: the row's "guard" was the plan, not the outcome (no guard was needed or added). The row is copied (S-7, `b1/notes/v13-fix15-close-running-stages-a2cf2eee.txt`) and replaced by `none`. |
| S15-N1 | selftest, nit | Only 3c, 4a and 5 of the answer map read; MN-2's default text has no case | **FIXED**: 19t4-6 to 19t4-11 (each naming 169a) and 19t9 (an id added to `DOCS_HOP_ONE_IDS` with no answer: `(no answer mapped)`). |
| S15-N2 | selftest, nit | 19t1b passes for any id; 2m, 16a5, 28r2, 9z10 pass on the old lib; not all labelled controls | **FIXED**: 19t1b ("for any id"), 28r2 and 9z10 labelled controls; 2m and 16a5 were stated by the fixer as properties with no code change (report 2.2 (4)). |
| S15-N3 | selftest, nit | 16a5 has no positive control in its own chain | **FIXED as a comment**: 16a5 cites 2m2 as its control and notes that WR scrubs no environment. No new case. |
| S15-N4 | selftest, nit | Section 28's names (BRO14, BX14, ORD14 unread) and fix 14 header comments are stale | **CARRIED** (cosmetic) to the next self-test change. |

The three lenses' own disclosed slips are **RECORDED** late by lib dep: AL L44385 (mechanism, pair L44383-L44384,
2026-12-18T06:11:34Z-06:14:54Z), L44388 (records, pair L44386-L44387, 06:11:35Z-06:18:39Z), L44391 (selftest, pair
L44389-L44390, 06:14:54Z-06:19:42Z); bounds from their transcripts' start and last write. No retake.

### 12.3 The fixer's report, corrected here

- **Section 0, 4 and 11's list `8a59813e`** and MANIFEST `6903039e` are superseded by d51c22ab and 67ba3787 (12.1).
  4a's first stage exports d51c22ab.
- **Section 0's "The full self-test was not run. Its predicted result is 1052 passed, 0 failed"** is superseded: the
  close ran it under d51c22ab, 1065 passed, 0 failed (1052 + 13 new t calls).
- **Section 2.2 (3)'s "the prior list `-` ... no carry needed" and "run-step always writes the 64-hex sum there,
  never `-`"**: true for run-step, but lib held `-` as a literal value, which commit-candidate L103-L106 would have
  accepted as a carry for a step whose `env.txt` named it (S15-S1). Lib now holds it empty.
- **Section 2.2 (1) and the handback's "4 is not made, so it is refused ... at every step over R4, `docs_hops`
  refuses 4"** reads exactly: a step a, b, c or e naming 4 is refused by `docs_hops` only when 4 stands over R4 or
  any other commit; a 4 directly on its previous gated commit passes a, b, c and e with no hop line and is refused at
  step d by the order (M15-N1).
- **Section 5's "2m and 16a5 ... prove the property"**: they show what their cases run; every other process rests on
  the cited code lines (R15-N4).
- **Section 8's own-slip list** is incomplete: AL L44394 adds the fixer's slips at 05:43:57Z-06:10:51Z (R15-S1).
- **Log lines 1, 11 and 17** are corrected by log lines 41 and 42.
- **`running-stages.txt`'s in-stage row** names a "guard" that was not made (R15-N5).

**The close's own slips** (each a DEPARTURE or a CORRECTION; read only, or a record line that says what it is worth):
1. A bare printf of a newline between four meta-file reads; Read-tool and Bash reads whose test -e ran in the call
   before (AL L44397).
2. The first run of the edit program was refused by its own assert (nothing written); in that call two diffs after
   the failed && chain ran with an unset folder variable and printed diff's errors.
3. Typed line numbers (log line 29's "L376" and "L100-L102", corrected by log lines 30 and 44), a typed read range
   (log line 37, corrected by log line 38), a typed partial time and a typed bound (log lines 28 and 29, corrected by
   log line 43).
4. A print loop over the dry files whose lines carry the words "rc" and "err" beside their data.
Items 2 and 4 are recorded by the close's last own DEPARTURE (in the log's final lines).

### 12.4 For the session (recommendation first)

1. **170a's `-` held empty (S15-S1, N-43).** Recommended: accept it as 170a's "no carry", in lib as (cvii) asks.
   Not taken: an empty field in the rows (the 170a text says `-`); a form check in commit-candidate (unchanged).
2. **4a's stage plan (RB-33).** The fixer's section 4 and log line 22, with: export
   `B1_LIST_SHA256=d51c22ab08510e160df612311c9557ac393c728169df6b0865a647c3c80bdb2e`; no folder names 4 (a 4 on its
   previous gated commit would pass a-c and e and stop only at d); every step of a lettered commit under one list; no
   records commit between 4a and 4d; `docs_hops WT R4 o3g 4a` rc 0 before the first gated step; after the first
   launch `b1ref-ext-check 4a` OK naming 2026-12-16T15:46:57Z; the four kept commits resolvable.
3. **Carried** (no v13 change here): fix 14's M-3 (run-step's header, also without 4a's and 5-11's hops),
   check-step's and devcheck's order docstrings, commit-candidate's L16-L18 comment (now also: rows 4a-4d), fix 14's
   MN-1, RN-3 and SN-1 to SN-3; S15-N4 to the next self-test change.
4. **Departures, no retake:** the lenses' (AL L44385, L44388, L44391), the fixer's unrecorded ones (L44394), the
   close's own (L44397 and the last one in the log's final lines) and the CORRECTION lines 30, 38, 41, 42, 43 and 44.
5. The fixer's two harness run folders and the close's self-test run folder stay kept and unlisted.

### 12.5 Owner question drafts

None. Every finding was fixed, recorded or answered within fix 15's scope (ruling (cvii): lib only, config
untouched), and nothing needed a config, run-step, check-step, commit-candidate or admission change. **Q-155-140 is
not drafted** and stays the next number; Q-155-106 stays reserved.

### 12.6 The close's cont batch (one batch, HASHCHECK before and after)

Planned entries (paths relative to `s155/`): `v13/selftest/selftest-v13-d51c22ab-close.out`; `v13-fix15-report.md`
(as finally written, with this section); `b1/notes/v13-fix15-close-running-stages-a2cf2eee.txt` (S-7); a snapshot of
the stage log (`b1/notes/v13-fix15-actions-snapshot-close.log`, 0444); `v13/work/list-8a59813e.txt`;
`v13/work/fix15-close/`: `pre-files.sha256` and the six `pre/` files (the fixer's lib, selftest, README, spec, list
and MANIFEST), the four changed v13 files by sum (`lib-v13.sh.5eacfa62`, `selftest-v13.sh.d4969c39`,
`README.md.8d2fe45a`, `spec-v13.md.37f848a2`), `v13-fix15-report.fixer.md` (6d75b694), `report-section-12.md`,
`fix15-close-edit.py`, `list-close-build.txt` (d51c22ab), `MANIFEST-close-build.sha256` (67ba3787), the four diffs,
`dry-files.sha256` and the 21 `dry/` files, and `st-run/` (console.out, console.err, real-store-before.txt,
real-store-after.txt, selftest-v13.out.8e162b49). Already listed by the fixer and HASHCHECKed again before the batch:
the three dated texts, `list-fc9c0684.txt`, `list-4777bd65.txt` and the four file lists. Not listed: the stage log as
a whole (written until the close ends), the backup records written after the batch, the self-test and harness run
folders.

### 12.7 Files of the close, with sha256

| File | sha256 |
|---|---|
| v13/scripts/lib-v13.sh (580 lines) = fix15-close/lib-v13.sh.5eacfa62 | 5eacfa62bb17e852861fed5b26c3c6d9bcfc26c469e0defc1a86d4522128551c |
| v13/scripts/selftest-v13.sh (3386) = fix15-close/selftest-v13.sh.d4969c39 | d4969c392550900d832ad71c8534036793dcebe1c17ac7541db02700c7642393 |
| v13/scripts/README.md (829) = fix15-close/README.md.8d2fe45a | 8d2fe45ad6bdd23c434641b7dd27d409ada67f1b1f385634089cb9a8d11a94e2 |
| v13/spec-v13.md (1919) = fix15-close/spec-v13.md.37f848a2 | 37f848a248eacf7cb699ba57db9c9de3de715d0efb061ca7a80034ed60a836f7 |
| v13/scripts-sha256-v13.txt = fix15-close/list-close-build.txt | d51c22ab08510e160df612311c9557ac393c728169df6b0865a647c3c80bdb2e |
| v13/MANIFEST.sha256 = fix15-close/MANIFEST-close-build.sha256 | 67ba378776ab3707a9971212a789f43419b528b743e0161c12c16d1f9bdc1195 |
| v13/work/list-8a59813e.txt (the fixer's list, 0444) | 8a59813ef7f61655146f28d708a3ebf587c84375e371c3967c85d74075b7f313 |
| fix15-close/pre-files.sha256 (6) | b8e1161bb319580609cd939c65ec481e570a4d8d4ea117d137611648922d05dc |
| fix15-close/fix15-close-edit.py | 93d2d54f54286000e4ba3515bf8fe6313b4bf4d81944cd747cd58ac62335c527 |
| fix15-close/lib.diff, selftest.diff | 531ce0e4799e89a2c835ee9646c2675d2aa12363cc04d63628685a16491b531b, 6a30df491f92857d073617c26c7fba003672e7b9365a7eaf6bd472f31a8c5ed0 |
| fix15-close/README.diff, spec-v13.diff | 3db308241d3ecf7edf9c2da5d4509ce0bedfe9eb317b5eeb1981c08a88bc39f3, b43196ddae17141e14f9141665198f7799b7bc682a3c9344642bd4128c03d907 |
| fix15-close/dry-files.sha256 (21) | ced285af14e59d671beb88d3df28a0d44526dfcd8c1e7671680b3736f0fca713 |
| v13/selftest/selftest-v13-d51c22ab-close.out = st-run/console.out | d55bc223c8e0bb52672b39278616f68124f0cd506f0973aba2294b91ade27b44 |
| st-run/real-store-before.txt, real-store-after.txt, console.err | 303da393f6c8df7cc65bc275e34c7e26950bd8281f2e5e366dfb62336eb1df89, 3e12513df7fa6a27f36af6a9322623c95a8bb6750cb396b09007f2bd6b0a2ee6, e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855 |
| st-run/selftest-v13.out.8e162b49 (the side copy) | 8e162b4943f758a1fc9d09bae25e647d623a776d2837224649856221d16c016b |
| fix15-close/v13-fix15-report.fixer.md (sections 0-11) | 6d75b6942b7de1633476bd0b413ce6011fd6d19709ee881a9313554af065dc83 |
| b1/notes/v13-fix15-close-running-stages-a2cf2eee.txt (S-7) | a2cf2eee9e94daac0e8eb251c6aa84656c220cf8c3cb6f149fea61467c13d3a9 |
| this section, the log snapshot, the report as finally written | in the log's lines |
