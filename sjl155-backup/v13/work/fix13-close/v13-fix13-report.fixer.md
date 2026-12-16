# SJL-15.5 B-1 redo: v13 fix 13 (answer 147a, ruling (lxxxviii)), fixer's report

This fix is on paper and in fake mode only:
- No gated run, build, launch, run-step, mk-tree or commit-candidate was run, and no dotnet or node was run by hand. The
  self-test's own fake-mode text ran in part, through a harness (reading (xix)).
- No commit, branch move, push or fetch was made (ls-remote only).
- `config-v13.sh` (b80deee2) was never read by hand: it was hashed only. Every list was built over named paths, never by
  a glob over `v13/scripts`.
- Nothing was written under `b1/c3e-g`, `b1/c3e`, `b1/c3d-g`, `b1/c3c-g`, `$REF` or the worktree. `find -newermt` gave 0
  files before and after the dry reading, and the worktree is at HEAD 34e40da4 with `status --porcelain --ignored` 0.

Paths are relative to `sjl-rest2/s155/` unless they start with `/`. "Log line N" means line N of
`b1/notes/v13-fix13-actions.log`; "AL L" means a line of `b1/notes/actions-v13.log`.

## 0. Result

- **New `B1_LIST_SHA256` = `1872833003e1331fd4a92f3aa3c07cecfbe258f59187a7d1178ba906daac7096`.**
  - It has 26 entries, and `-c` gives 0 not OK.
  - MANIFEST is `ad9b0b95e0f9c56b0f55627dc863eed551ab5dc98c0141e904986c930547f1cf` (44 paths, 0 not OK).
  - The old list ce7bddb5 is kept at `v13/work/list-ce7bddb5.txt`.
- **147a's change is a per-commit owner table in `lib-v13.sh`**, read by `stepc_owner`, `stepc_owner_expect` and
  `commit-candidate-v13.sh`.
  - 3c's row holds fix 11's values, so 3c is unchanged in effect.
  - 3e's row is 147a's: its dated text `v13/docs/stepc-owner-147a-2026-12-16.md` (164c6e92) and its prior list ce7bddb5.
  - `run-step-v13.sh`, `config-v13.sh`, `check-step-v13.py`, `admit-v13.tsv` and the reference are unchanged.
- **No STOP and no owner question.** Q-155-115 is not used.
- **Self-test:** 9y0-9y14 (41 t calls) in section 9, plus 28o3 and 28o4 (2) in section 28. 9t6's override is renamed
  (the old constant's name only).
  - The harness of sections 6, 7, 8, 10, 9, 26, 27 and 28 gave **377 PASS, 23 FAIL on the old lib and commit-candidate**
    and **400 PASS, 0 FAIL on the new**, both exactly as predicted.
  - The full self-test was not run. Its predicted result is **985 passed, 0 failed** (942 + 43).
- **Carried items:** 28o3/28o4 and README step 1's fix 12 note were applied. M-1's lib refusal is carried (section 3).
- **Dry reading of `b1/c3e-g` as it stands:** `stepc_owner` refuses with "stepc-owner.txt missing (answer 147a's owner
  record ...)", rc 1. The record to file is `v13/work/fix13-dry/stepc-owner-expect-c3e-g.txt` (2022be47).
- **Cont list:** `5770511bc516eaa780924a9903cf640e8967c2792e62161a76f55ef8eaf74e34` (5253 entries), after two batches.
  The backup is unchanged at 1ff4b459, and nothing was pushed. `running-stages.txt` is left in-stage (`v13-fix13` row,
  0bb966bb) for the Close.

## 1. Re-entry, the late departures and the first cont batch (log lines 1-8)

**State at re-entry** (log line 2) was as the brief states:
- ls-remote first: the backup is 1ff4b459, main 18345e2b, and there is no sjl-15 ref;
- `sjl-15-5` = HEAD = o3d 34e40da4, clean (porcelain --ignored 0, stash 0); o3e 9c7a5dda is dangling (contained in no
  branch; parent 34e40da4);
- gated `none 2026-12-16T17:48:17Z`; running-stages e788ecf9 (`none 2026-12-16T18:07:41Z`);
- list ce7bddb5 (26 OK); MANIFEST 69a6ef19 (44 OK); lib 96862b7c; admit 57368f73; config b80deee2;
- cont 027fb6df (5234); live empty; no dotnet or node process.

**Late DEPARTUREs under (lxxxvii)(2)** (log line 3), each by `lib dep` after its own pair:

| AL | What (source) |
|---|---|
| L25062 | the part-A writer's ten unrecorded filler calls (`rb22-wf-output.md` result.arev, hygiene finding 1) |
| L25065 | hygiene 4: the writer's worktree `git ls-files` without GIT_OPTIONAL_LOCKS=0 (arev hygiene finding 4) |
| L25070 | `RB-22-actions.log` line 7's typed minute time and its absence not based on a read (arev hygiene finding 2) |
| L25073 | the part-A verifier's six slips (result.averify.problems item 4), first recorded at L24994 and cited |
| L25076 | the part-B verifier's four slips (result.verify.problems item 1) |
| L25079 | this fixer's own pre-start slips (`2>&1 \| cat` twice, a `; echo;`, an `ls` of v13/scripts) and the refused first try below |

- Fix SI-1's AL lines L24790, L24833, L24877, L24934, L24937, L24994, L24997, L25003, L25006 and L25009 are already
  DEPARTURE lines (sed -n of each). They were not written again.
- Hygiene 3's data prints are not fillers under (lxxxvii)(2), so no line was written for them.
- The first try of L25070 (event 18:28:47Z) was refused by dep's guard (now was 18:28:48Z). Nothing was written for it:
  its pair L25066-L25067 has no dep after it. Every later dep waited for the next whole second.

**CORRECTION in `RB-22-actions.log`** (its line 89, log line 4): line 7's "16:43Z" reads **2026-12-16T16:43:51Z**.
- The time comes from `stat -c %w` (birth) of `s155/rb22` and `s155/rb22/work`: both 2026-12-16 16:43:51.948839390
  +0000, read in the writing call.
- The absence read is the writer's 16:37:22Z `ls` of s155, as the hygiene lens cites it.
- The log went e148c3b6 (88 lines) -> 36ed5b64 (89 lines).

**S-7 and the first batch** (log lines 5-7):
- `b1/notes/v13-fix13-running-stages-e788ecf9.txt` (S-7, before the rewrite) and `b1/notes/v13-fix13-notes-plan-cdd82be2.md`
  were made 0444 and are cmp-equal to their sources.
- running-stages.txt was rewritten as the header plus a `v13-fix13` row, text `v13 fix 13 (147a): ...` (0bb966bb).
- The first batch (18:30:00Z) listed five entries: `RB-22-actions.log` 36ed5b64 (89 lines, with the CORRECTION),
  `RB-22-report.md` 02b5ae45, the plan copy cdd82be2, the S-7 copy e788ecf9, and `rb22-wf-output.md` e649459d (out of
  backups). The cont list went 027fb6df -> 08f73814 (5239). HASHCHECK was OK 5 of 5 (L25086-L25098).

**Pre-fix copies** (log line 8): `v13/work/pre-fix-13/` holds lib, commit-candidate, selftest, README, run-step, spec,
MANIFEST and the list (file list 6fc55ab4).

## 2. 147a's change (item 1)

### 2.1 What v13 did before (log line 10, with line 12's correction)

- `lib-v13.sh` 96862b7c held fix 11's single answer as scalars:
  - `STEPC_OWNER_IDS="3c"`, `STEPC_OWNER_ANSWER=136a`;
  - `STEPC_OWNER_TEXT`, `STEPC_OWNER_TEXT_SHA256`;
  - `STEPC_OWNER_PRIOR_LIST=c67f0b3d`.
- commit-candidate read `STEPC_OWNER_IDS` and `STEPC_OWNER_PRIOR_LIST` for the carry, wrote "v13 fix 11" and "(answer
  136a, ruling (lxxvii))" as literal text, and named `STEPC_OWNER_ANSWER` in step c's line.
- run-step read none of them.
- So for 3e, `stepc_owner` refused at its first branch, and the carry was 3c's only. `b1/c3e-g`'s a, b and c (under
  ce7bddb5) would also have been refused at step a under any new list.

### 2.2 The mechanism (diffs `v13/work/fix13-edit/lib.diff`, `commit-candidate.diff`)

**`lib-v13.sh`** changed 96862b7c -> b2ef6fe9 (482 -> 511 lines; 59 added, 30 removed). Both diff hunks lie inside the
owner-record section. The B1REF section (140a's pin d4a690f4, base 34e40da4) is untouched.

The table has one `stepc_owner_row` line per commit:

```
stepc_owner_row <id> <answer> <dated text under v13/docs> <its pinned sha256> <prior list> <fix> <ruling>
stepc_owner_row 3c 136a stepc-owner-136a-2026-12-15.md 280cdf1f… c67f0b3d… 11 '(lxxvii)'
stepc_owner_row 3e 147a stepc-owner-147a-2026-12-16.md 164c6e92… ce7bddb5… 13 '(lxxxviii)'
```

- It fills `STEPC_OWNER_IDS` (`3c 3e`) and six `declare -gA` maps: `STEPC_OWNER_ANSWER_OF`, `_TEXT_OF`,
  `_TEXT_SHA256_OF`, `_PRIOR_LIST_OF`, `_FIX_OF` and `_RULING_OF`.
- `stepc_owner_listed <id>` gives rc 0 for a row.
- `stepc_owner_expect` reads the id's row. An id that is not a row gets a stderr line and rc 2.
- `stepc_owner` keeps fix 11's branches and their order, each reading the id's row, and gains one. Its branches are:
  1. id not in the table (its text now names the table `(3c 3e; …)`);
  2. c/STEPC.txt not 'stop';
  3. c/check-step.rc not 10;
  4. another stop key;
  5. c/timing.txt without the failed taking;
  6. c-35c hashes;
  7. both takings failed (its text names the row's answer: `(147a: …)` for 3e, `(136a: …)` for 3c as before);
  8. c-35c/STEPC.txt not for the id;
  9. the id's dated text not at its pin;
  10. the record missing;
  11. **new**: the record's answer line names another answer (`<rec> names answer <x>, not answer <y>, the table's for
      commit <id> (each answer is for its own commit)`);
  12. not byte-equal (other figures);
  13. HASHCHECK (unlisted);
  14. `listed_by` (listed late).

**`commit-candidate-v13.sh`** changed c1c79aa3 -> 840fcbe3 (182 -> 188 lines; 12 added, 6 removed):
- the carry takes the commit's own row (`carry`, `carry_fix`, `carry_ans`, `carry_rul`);
- the carry line reads `step <s>: taken under the v13 list <carry>, which v13 fix <fix> superseded; kept as taken
  (answer <ans>, ruling <rul>)`;
- step c's line names `${STEPC_OWNER_ANSWER_OF[$CID]}`;
- for 3c both lines are byte-equal to fix 11's.

**`run-step-v13.sh`** is unchanged (9509052a). Its L629 comment ("an id in lib-v13.sh STEPC_OWNER_IDS") stays true.

**3c unchanged in effect.**
- Every 3c case (9g-9x) passed on both the old and the new code. The one exception is 9t6, whose override is renamed
  `STEPC_OWNER_TEXT_SHA256` -> `STEPC_OWNER_TEXT_SHA256_OF[3c]`: only the name changed, and the case's text, expectation
  and regex did not.
- In the dry reading, `stepc-owner-expect b1/c3c-g 3c` is cmp-equal to the filed record 0dc57a39.
- `stepc_owner b1/c3c-g 3c` at c3c-d's start line gives OK, "listed by 2026-12-15T21:28:59Z", in fix 11's line form.

### 2.3 The dated text and the record's exact form for 3e

**`v13/docs/stepc-owner-147a-2026-12-16.md`** = `164c6e92ffe2f7866a358eb07041cfffe18d2eee4ed3611d784acda5967151d6`
(78 lines, 0444).
- It was written by one `python3 -I -B` call that cut records L1158 (147a) and L1159 ((lxxxviii)) mechanically. The call
  asserted the records' sum prefix d51fdeb8 and checked that each quoted line occurs once in the text and is a records
  line. `grep -cxF -e` of each gives 1.
- Its sections:
  1. the answer verbatim;
  2. the route verbatim;
  3. scope: 3e only; 3c's row unchanged; 3d, 3f and 3g keep 90a's end; 136a's text's "3d, 3e, 3f and 3g keep 90a's end"
     is superseded for 3e and not edited; each answer is for its own commit;
  4. the record's form and 3e's figures;
  5. the carry of a, b and c under ce7bddb5;
  6. what reads it.

**The record** `b1/c3e-g/stepc-owner.txt` is exactly four lines, TAB-separated, each ended by LF. It is byte-equal to
`v13/work/fix13-dry/stepc-owner-expect-c3e-g.txt` (`2022be47d1a71b91f3132522c4dedff5bada413dceb922ffa1d0d10b92393cdf`):

```
commit	3e	9c7a5ddaacead9d2ae993404b62abda1e0d6ac7a
answer	147a	/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/docs/stepc-owner-147a-2026-12-16.md	164c6e92ffe2f7866a358eb07041cfffe18d2eee4ed3611d784acda5967151d6
first	c	outcome=Failed	duration=00:00:24.0340000	wideMs=5068	baselineMs=554	ratio=9.2
rerun	c-35c	outcome=Passed	duration=00:00:17.5100000	check-step.rc=0
```

The figures are those of `b1/c3e-g/c/timing.txt` (2afa8512), `c-35c/timing.txt` (8346759d) and `c-35c/check-step.rc` 0.

### 2.4 Alternatives not taken (log line 11)

- **A second constant `STEPC_OWNER_IDS_147A` beside the first.** It makes two parallel routes, writes every check
  twice, and needs a third copy for any third answer.
- **A retake folder `b1/c3e-r`.** All seven steps would be taken again under the new list, and a new timing taking could
  fail again (first takings: 4 of 11 failed). (lxxxviii) carries a, b and c instead.
- **Widening to 3f and 3g.** 147a is 3e only, and (lxxxviii) says "3f and 3g still stop on a timing-only fail".
- **`STEPC_90A_COMMITS` widened in config.** That is an owner-reserved config edit, and run-step would then continue at
  c with no record.
- **A general carry** of any superseded list or any commit.
- **A wrong answer caught by the byte compare alone.** It would read as "other figures", not by its own branch.

## 3. Carried items (item 2; fix 12 close 11.3 item 5, (lxxxv))

| Item | Outcome |
|---|---|
| self-test 28o3, 28o4 (R-5) | **Applied, test-only.** 28o4: a launch of a root commit (not descending from the base) does not count, so the limit stays now. 28o3: a commit after the base launched after the list was recorded sets the limit, and the list passes by it. Both pass on the old and the new code, because they test fix 12's unchanged b1ref code. |
| README step 1's dated note for fix 12 | **Applied, text-only.** It covers `dated_140a()`, the 6 rows, fec84c53 -> 57368f73, the command form of fix 12's report 2.2, and is marked as written at fix 13. |
| M-1's lib refusal in `b1ref_ext_first` | **Carried.** It would change the B1REF route that run-step runs at 3e's step d, the next gated step. It is neither comment/test-only nor designed: the close named two forms (refuse an unresolvable base, or name skipped lines). It lies outside (lxxxviii)'s scope. The base resolves today, and the OK line names its limit (the dry reading shows "the first launch of a commit after 34e40da4…", 15:46:57Z), which RB-23 can check. |

## 4. New v13 list and MANIFEST, and the paper check (item 3; log lines 23, 28 and 29)

**Lists.** The new list and the intermediate were built over the 26 paths named from the old list's own lines.
- Intermediate L1 `e6826fa3` (selftest only), kept at `v13/work/list-e6826fa3.txt`: it served the OLD harness.
- Final `18728330` (log line 23). Against ce7bddb5, four sums differ:
  - README.md 7b299497 -> b0b2092e
  - commit-candidate-v13.sh c1c79aa3 -> 840fcbe3
  - lib-v13.sh 96862b7c -> b2ef6fe9
  - selftest-v13.sh 8f0caf8f -> d33b06be
- MANIFEST 69a6ef19 -> ad9b0b95: those four, plus spec-v13.md 5c90a142 -> d4a879b2.
- Unchanged: config b80deee2, admit 57368f73, run-step 9509052a, check-step 5b17a0b7 and every other file.
- The dated text is not a MANIFEST path. lib pins it and the cont list holds it.

**What the list change means for 3e's step d.**
- run-step's head needs only `B1_LIST_SHA256` set and equal to the v13 list's sum (L41-L42), so RB-23 exports 18728330,
  or the Close's list if it changes.
- No script but commit-candidate compares an earlier step's list.
- The B1REF-140A route's pin, base and code are unchanged, and its proof is the cont list's (`listed_by`), not the v13
  list. The dry `b1ref-ext-check 3e` gives OK by 15:46:57Z.
- The allow file's checks (HASHCHECK, allow-check, listed by the commit's first launch 17:28:04Z) do not read the v13
  list.
- launch's pin check needs the exported list to be the current one.

**What it means for commit-candidate's carry.**
- a, b and c of `b1/c3e-g` name ce7bddb5, which is 3e's row's prior list. The carry accepts them exactly as fix 11's did
  for 3c, by the same code read per row (9y2), with lines naming fix 13, 147a and (lxxxviii).
- d and the e steps must name the current list.
- 3e under c67f0b3d or another list is refused (9y10, 9y11), and so is 3c under ce7bddb5 (9y12).

## 5. Self-test (item 4; log lines 16-25)

**Where the cases sit.** Section 9 (commit-candidate, where 9e tests 90a's label map and 9g-9x test 136a's route) gains
a block 9y after 9p3. Section 28 gains 28o3 and 28o4 before its launch-events restore.

**Fixtures.**
- `rec9e <name> <id> [<ratio> [<answer> <text> <sum>]]` writes 147a's record by default.
- `PRIOR9E=ce7bddb5…`.
- mk9o, list9o, CC9 and mk9d are fix 11's, unchanged.

| Case | Expectation (t calls) |
|---|---|
| 9y0 | the table's ids `3c 3e`; 3c's row = `136a <136a text> 280cdf1f… c67f0b3d… 11 (lxxvii)` (2) |
| 9y1 | 3e, listed 147a record: step loop passes, refused only at HEAD; `step c: answer 147a's owner record (commit 3e), label c -> c-35c`; c-35c line; the OK line names 147a's text at its pin; the record = `stepc-owner-expect … 3e` (6) |
| 9y2 | STEPS_ALL a b c d: 3e, a-c under ce7bddb5, record listed, then d's start line and d under the current list: passes a-d; the carry line naming fix 13, 147a and (lxxxviii); the limit is d's start line; d with no carry line (5) |
| 9y3-9y8 | 3e with no record, an unlisted record, ratio 9.4, a record naming 136a, both takings failed, another stop key: each rc 1 and its own branch (12) |
| 9y9 | 3d, 3f and 3g, each with a valid-looking listed 147a record: the id branch naming `(3c 3e;` (6) |
| 9y10-9y12 | 3e with a-c under c67f0b3d, 3e with a-c under zeros, 3c with a-c under ce7bddb5: each refused at step a (6) |
| 9y13 | `STEPC_OWNER_TEXT_SHA256_OF[3e]` set to zeros: the pin branch naming 147a's text (2) |
| 9y14 | 3c with a listed 147a record: the answer branch (2) |
| 28o4, 28o3 | as in section 3 (2) |

"Lets d launch" is shown in commit-candidate's terms by 9y2. run-step's not reading its own step c stays covered by 9p,
9p2 and 9p3.

**Harness.**
- The self-test's own text, in fake mode, with no file:
  - setup L1-L379, with the HERE line given;
  - sections 6, 7, 8, 10 and 9 (L601-L1206);
  - sections 26, 27 and 28 (L2318-L2966);
  - then a footer.
- It was passed as three arguments with the positional parameters cleared and run by eval inside bash -c. Shell
  functions gave python3 `-B`, and gave every bash call of a v13 script a lib, lib, <script> V13CHECK.
- A planned DEPARTURE preceded each run (AL L25104, L25109, L25114, L25119).

| Run | Code | List | Result | Output |
|---|---|---|---|---|
| OLD try 1 | old lib, cc | e6826fa3 | refused by exec, "Argument list too long" (one 186 KB argument); nothing ran | `harness-old-try1.err` bee0e80b |
| OLD try 2 | the same | e6826fa3 | the text's option loop read the three arguments as options, "unknown option", rc 2; no run folder made | `harness-old-try2.err` 670e2fee |
| OLD try 3 | lib 96862b7c, cc c1c79aa3 | e6826fa3 | **377 PASS, 23 FAIL**, rc 1. The FAILs are 9t6's branch (the renamed map is undeclared on the old lib) and 22 of 9y; 9y10-9y12, 28o3 and 28o4 pass (controls and unchanged code) | `harness-old.out` 30a88eec, transcript 9c4ea36c |
| NEW | lib b2ef6fe9, cc 840fcbe3 | 18728330 | **400 PASS, 0 FAIL**, rc 0. Section 9: 122/0, section 28: 68/0 | `harness-new.out` 6afd8483, transcript f1ba92c8 |

- Both results equal the PREDICTION (log line 16), written before any edit.
- The run folders `v13/selftest/run-20261216T183858Z-2752` and `run-20261216T184322Z-21401` are kept and unlisted.
- **Predicted full self-test** (the Close's run): 985 passed, 0 failed.

## 6. Dry reading (item 5; `v13/work/fix13-dry/`, log line 27)

Each call ran after its pair (AL L25125-L25137). They are records, not checks.

| Call (list 18728330) | Result |
|---|---|
| `lib stepc-owner <abs>/b1/c3e-g 3e <now>` | rc 1, `stepc-owner REFUSED: …/b1/c3e-g/stepc-owner.txt missing (answer 147a's owner record, …)` (1153a090). Every earlier branch passed. |
| `lib stepc-owner-expect <abs>/b1/c3e-g 3e` | the record of 2.3 (2022be47) |
| `lib stepc-owner-expect <abs>/b1/c3c-g 3c` | 0dc57a39, cmp-equal to the filed `b1/c3c-g/stepc-owner.txt` |
| `lib stepc-owner <abs>/b1/c3c-g 3c 2026-12-15T21:30:26Z` | rc 0, OK, listed by 21:28:59Z (a709d34e) |
| `lib b1ref-ext-check 3e` | rc 0, OK by 2026-12-16T15:46:57Z, "the first launch of a commit after 34e40da4…" (48f2355d) |

The paper reading is `paper-reading-c3e-g.md` (27dbd63b).

**commit-candidate today** would:
- accept a, b and c through 3e's carry, with three carry lines;
- accept c's exit rc 10;
- refuse at step c: `stepc-owner.txt missing`.

**run-step at d** is not held back by anything of fix 13. Its B1REF-140A line is unchanged.

**Once the record is filed** byte-equal to 2022be47, listed in a cont batch with HASHCHECK before and after, and d is
then launched under 18728330:
- `stepc_owner` gives OK at d's start line;
- when d and the three e steps are rc 0 under the same A3_PREV (b1/c3d-g) and A3_ALLOW (26912362), commit-candidate maps
  c -> c-35c and writes the label map `a a, b b, c c-35c, d d, e-* e-*`;
- a record listed late, one naming 136a or other figures, or a d or e step under ce7bddb5 is still refused.

## 7. Cont batches

| Batch | Entries | Cont list | HASHCHECK |
|---|---|---|---|
| 1 (18:30:00Z) | section 1's five | 027fb6df -> 08f73814 (5239) | 5 of 5 OK (L25086-L25098) |
| 2 (18:46:35Z) | the dated text; lists ce7bddb5 and e6826fa3; file lists of pre-fix-13 (6fc55ab4), fix13-edit (eb386940, 9), fix13-harness (de67aa8c, 9) and fix13-dry (0ebffbad, 6); the final list and MANIFEST builds; the dry outputs and paper reading; the staging copy `logline-final-list.txt` | 08f73814 -> 5770511b (5253) | 14 of 14 OK (L25144-L25183, every third line) |

**Not listed** (left for the Close):
- this report and the log;
- the changed v13 files (v13-list paths, which hc refuses; spec and README by copy at the Close, as before);
- the two harness run folders.

## 8. Departures, slips and corrections (all in the log)

- **Planned DEPARTUREs** by `lib dep`, one before each harness try: L25104, L25109, L25114 and L25119. Each names the
  self-test text's own `/dev/null`, `2>/dev/null`, `2>&1`, list_check glob and echo forms.
- **Late DEPARTUREs** (section 1): L25062, L25065, L25070, L25073, L25076 and L25079.
- **Own slips:**
  - **L25101.** A read call ended `; printf '%s\n' "rc $?"`, the 'echo rc=$?' form. It printed the bash probe's result (an
    undeclared array's `X[3c]=` under set -e exits 1), which the 9t6/9y13 prediction used.
  - **L25124.** `v13/work/fix13-edit/logline-final-list.txt` (57cf460e) was written as a staging copy of a log line's
    text. It is kept and listed, not removed.
- **CORRECTIONs** (typed or wrong times and reads):
  - log line 9 corrects AL L25101's typed time;
  - line 12 corrects line 10's read list and its "18:31Z";
  - line 14 corrects line 13's "18:34:3xZ" and its failed grep (a pattern starting with `-`, redone with `-e`);
  - line 15 corrects line 14's typed lower bound;
  - line 25 corrects line 24's "18:44:2x";
  - line 26 corrects L25124's miscounted line numbers;
  - line 29 corrects line 28's read time.
  - None changes a figure or a result.
- **The first try of L25070 was refused by dep's guard.** Nothing was written for it, and it is redone (section 1).
- **Self-test text.** Two of the new 9y0 lines first held `2>&1` inside their `$(...)`. They were removed before any use.

## 9. For the session (recommendation first)

1. **The per-commit table and 3e's carry (2.2, 4).**
   - Recommended: rule that the table rows (3c 136a c67f0b3d fix 11 (lxxvii); 3e 147a ce7bddb5 fix 13 (lxxxviii)) carry
     out (lxxxviii) as worded.
   - Rule that 3e's prior list ce7bddb5 carries a, b, c and c-35c as fix 11's carried 3c's.
   - Not taken: a second constant; a retake folder; widening to 3f and 3g.
2. **The answer branch (2.2, branch 11).**
   - Recommended: accept it as "record answer not the table's: refused by its own branch".
   - For 3c it can only fire on a record naming another answer, which no 3c record does. The filed 0dc57a39 still checks
     OK.
3. **9t6's rename** (`STEPC_OWNER_TEXT_SHA256` -> `STEPC_OWNER_TEXT_SHA256_OF[3c]`): record it as a name-only change of a
   3c case.
4. **M-1 carried** (section 3): to the next v13 change after 3e is committed.
5. **Filing for RB-23:**
   - `cp` `v13/work/fix13-dry/stepc-owner-expect-c3e-g.txt` to `b1/c3e-g/stepc-owner.txt` (a new file in the folder;
     nothing hashed is edited) and check it cmp-equal (2022be47);
   - list it in a cont batch with HASHCHECK before and after;
   - then launch d with `B1_LIST_SHA256=18728330…` (or the Close's list), A3_PREV b1/c3d-g and A3_ALLOW
     b1/c3e-g/allow-prev.txt;
   - check that `stepc_owner` OK and the three carry lines appear at commit-candidate.
6. **The slips** (section 8): accept them as late departures, with no retake (no result depends on them).
7. **The Close:**
   - run README step 6 under 18728330 (predicted 985/0);
   - list this report, the log and the changed v13 files by copy;
   - keep the two harness run folders out of the cont list and the backup;
   - `backup-v13.sh --no-push` hygiene then a fast-forward from 1ff4b459;
   - running-stages none after its S-7.

## 10. Owner question drafts

None is needed. The change needed no config, check-step, admission or reference change, so there was no STOP. NEXT_Q
stays Q-155-115 (unused). Q-155-106 stays reserved.

## 11. Every file of this part, with sha256

| File | sha256 |
|---|---|
| v13/scripts/lib-v13.sh (511 lines) | b2ef6fe91842721e379b909ab88128259541a91127c06a94b018a7272834c504 |
| v13/scripts/commit-candidate-v13.sh (188) | 840fcbe3ff45cfec4f906d2387ff2e2ca324ec4fb126c93a71953a2826acc628 |
| v13/scripts/selftest-v13.sh (3178) | d33b06beb0a1618813626d2d5c0022fb82e0fd6a7140ba20210d50b598d4c713 |
| v13/scripts/README.md (718) | b0b2092e727167f5f9fcc55e1b1bc29a18040e736d97c7de33a662fd85709f4f |
| v13/spec-v13.md (1807) | d4a879b2518a3fb5b83b5dbd13f783449f73843a740e663acd0669d428188eca |
| v13/docs/stepc-owner-147a-2026-12-16.md (78, 0444) | 164c6e92ffe2f7866a358eb07041cfffe18d2eee4ed3611d784acda5967151d6 |
| v13/scripts-sha256-v13.txt = fix13-edit/list-final-build.txt | 1872833003e1331fd4a92f3aa3c07cecfbe258f59187a7d1178ba906daac7096 |
| v13/MANIFEST.sha256 = fix13-edit/MANIFEST-final-build.sha256 | ad9b0b95e0f9c56b0f55627dc863eed551ab5dc98c0141e904986c930547f1cf |
| v13/work/list-ce7bddb5.txt (old list) | ce7bddb5eb0c72d02c10631b6e7e4325b0c71aea6d160720e925df9c9f81f1bc |
| v13/work/list-e6826fa3.txt = fix13-edit/list-L1-build.txt | e6826fa3c03fc7c1aefd5596e5e03eb0acd59b68bee7f6dff02002fdef174b3d |
| v13/work/pre-fix-13-files.sha256 (8) | 6fc55ab4f6a028faea7adfb6fecbd2f4fafce5430b81d846db1354355f6258d6 |
| v13/work/fix13-edit-files.sha256 (9) | eb3869401ef714f93112893e9fe961da5df76faa390bb37f1a655c72c3a3538c |
| v13/work/fix13-harness-files.sha256 (9) | de67aa8c3320b1313c84536cdff5831b8f234b16969a00a1d039df6659ee7cf0 |
| v13/work/fix13-dry-files.sha256 (6) | 0ebffbad0e39f28035c4e040e4901c3cd8aea5c92aad310fb9e4a37b23d19204 |
| fix13-edit/selftest.diff, lib.diff, commit-candidate.diff | 472785c88d908fc74ca2da632b9202827d2f6e99f8a64cca5a2475b606fb8897, 27d0810aa899d790ce488ed029162b398950f17f22b61a9623889ec30a8fe81b, a4e02bcb63960e868762f4d10f6e6fbb5df530c6009d0125776eda3e9533007a |
| fix13-edit/README.diff, spec-v13.diff | 02957e90ccdd4308215ee072adf9b28fd0593b796c6479b89df6f752a0176172, a151fe079ffc6bbe63035c3c0761406668a5428e15013aedfc5dec172f147c55 |
| fix13-edit/logline-final-list.txt | 57cf460e74b523d39cc3d909151fb030087b26076d9a298f89d1eb544a33beab |
| fix13-harness/harness-old.out, harness-old-transcript.out | 30a88eec8976a32e3ef5e7c69b6708189952e42221ef0998ed31394720d9fbda, 9c4ea36c2b740665e142a70ce8161e3804a826cc20ac8db2be590d2e9ea9a5b2 |
| fix13-harness/harness-new.out, harness-new-transcript.out | 6afd8483b8330c48b43ccbcce8bcfbf40eb0e68b317fee0109fdbefc890ea32f, f1ba92c84ce3cf3aafe04dd8985bf8a2e8d91713dd1d6b3d71246eb2cb8aa764 |
| fix13-harness/harness-old-try1.err, -try2.err (-try2.out, .err files empty) | bee0e80b1dd3cc8187a870a1efd18a7561e4300642bef316c74b9f597f9b2874, 670e2feeb1545e300152921f53059db4b8852ad2842c02af51ba3bf984aedf72 (empty: e3b0c442) |
| fix13-dry/stepc-owner-c3e-g.txt | 1153a090003703a6c688bd5f0eef0f89db7c0a07294f5c0350a14021bed56b48 |
| fix13-dry/stepc-owner-expect-c3e-g.txt (the record to file) | 2022be47d1a71b91f3132522c4dedff5bada413dceb922ffa1d0d10b92393cdf |
| fix13-dry/stepc-owner-expect-c3c-g.txt | 0dc57a39ee1c041c9fdfbb70533206e4ac0c400f0c799b2776d75acc76c03e86 |
| fix13-dry/stepc-owner-c3c-g.txt | a709d34efff97acdd23aefd6ec38bd6b7023e893f3ead9f366321574fc6fc25d |
| fix13-dry/b1ref-ext-check-3e.txt | 48f2355dd0299a5f429907d2a8ef1c690874e50688f5a5d59c670723c0d8332a |
| fix13-dry/paper-reading-c3e-g.md | 27dbd63b2e79e3b46926d0c110d64085966600b6b81990fa7ad6bd994d50804b |
| b1/notes/RB-22-actions.log (89, with the CORRECTION) | 36ed5b64a3a025fa20afb91ba7b4a25cec8e4dd02ae655ea1a6c3637dba7fa9a |
| b1/notes/v13-fix13-running-stages-e788ecf9.txt (S-7) | e788ecf90ad812f96ed27f8dbee8926a6f14cf532be0a6e289f0d4c04de48439 |
| b1/notes/v13-fix13-notes-plan-cdd82be2.md | cdd82be2e2a6d1b661dd53edee8ab91574223f1b8d3726bbaa8476e38a2a942d |
| sjl-rest2/running-stages.txt (in-stage) | 0bb966bbcd04f9548eb080eb051da518b333a9b121cf8b9d8381656f602ba25e |
| b1/scripts/scripts-sha256-cont.txt (5253) | 5770511bc516eaa780924a9903cf640e8967c2792e62161a76f55ef8eaf74e34 |
| unchanged: config-v13.sh, run-step-v13.sh, admit-v13.tsv, check-step-v13.py | b80deee2…, 9509052a…, 57368f73…, 5b17a0b7… |
| b1/notes/v13-fix13-actions.log, this report | in the log's last line (the report's sum); the log's own sum is in no line of it |
