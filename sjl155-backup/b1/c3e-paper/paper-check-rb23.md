# RB-23 paper check: commit 3e's step d and three e steps under list a325089e, the 147a owner record, and the commit

Read only. No build, run, launch, dotnet, node, v13 script or lib function was run. config-v13.sh was not read. Only
this file was written. Hashes are the first 8 hex digits of the SHA-256. Lines are cited as file:line.

Inputs read (sums taken in this check):
- v13 list `v13/scripts-sha256-v13.txt` a325089e; MANIFEST a14f1e78.
- lib-v13.sh b2ef6fe9 (511 lines), commit-candidate-v13.sh 840fcbe3 (188), run-step-v13.sh 9509052a (642),
  check-step-v13.py 5b17a0b7, launch-v13.sh a451d755, prestart-v13.sh defe91dc, pathguard-v13.sh 0c2b9c36,
  admit-v13.tsv 57368f73 (2342 lines).
- Cont list `b1/scripts/scripts-sha256-cont.txt` 7658e14b (5503 lines). `grep -c c3e-g/stepc-owner` gives 0.
- 147a text `v13/docs/stepc-owner-147a-2026-12-16.md` 164c6e92. Dry expect `v13/work/fix13-dry/stepc-owner-expect-c3e-g.txt`
  2022be47. Close self-test `v13/selftest/selftest-v13-a325089e-close.out` dcc8c149 (992 passed, 0 failed).
- `b1/c3e-g/stepc-owner.txt` is absent now (ls: No such file or directory).

## 0. Verdict

**stop_needed: no.**
- The record form fix 13 defines matches the figures in `b1/c3e-g/c` and `c-35c` field for field (section 1).
- run-step reads nothing of 3e's own a, b or c. Under list a325089e it will launch d and the e steps (section 2).
- At d, the allow file, the B1REF-140A route and the admit table are unchanged in effect from RB-22's check (section 3).
- commit-candidate 840fcbe3 accepts the following (section 4):
  - a, b and c under ce7bddb5 through 3e's row carry. This is self-test 9y2;
  - c's rc 10 exit on the owner route;
  - the label map c -> c-35c;
  - the path guard `--allow-prefix scripts/performance/tests/` with no `--folder`.
- No v13 or config change is needed, so no Q-155-115 draft is needed.
- One procedure point matters for the brief (section 5): the record's own check before d's launch needs a recorded cont
  list. RB-16b took a by-hand `lib-v13.sh cont_record` for this. Without one, the check refuses at the listing branch.

## 1. The record against the folder's figures

`stepc_owner_expect` (lib:369-381) prints four lines. Each is read here from its source:

| line | field source | value read | expect file 2022be47 |
|---|---|---|---|
| commit | `c3e-g/commit-id.txt` field 2 (92910c1c, `3e<TAB>9c7a5dda...`) | 9c7a5ddaacead9d2ae993404b62abda1e0d6ac7a | equal |
| answer | 3e's row (lib:362-363): answer, text under v13/docs, pinned sum | 147a, .../v13/docs/stepc-owner-147a-2026-12-16.md, 164c6e92ffe2... | equal |
| first | `c/timing.txt` L1 `outcome=Failed duration=00:00:24.0340000`; L2 `times wide=2000 wideMs=5068 baselineMs=554 baseline=500 ratio=9.2` | outcome=Failed, duration=00:00:24.0340000, wideMs=5068, baselineMs=554, ratio=9.2 | equal |
| rerun | `c-35c/timing.txt` L1 `outcome=Passed duration=00:00:17.5100000`; `c-35c/check-step.rc` 0 | outcome=Passed, duration=00:00:17.5100000, check-step.rc=0 | equal |

- **Form:** `cat -A` of the expect file shows 4 lines, each ending `$`, fields separated by `^I`, with no CR. The field
  counts are 3, 4, 7 and 5.
- **Regexes:** both timing.txt lines fit stepc_owner_expect's sed regexes (lib:376, L379) and stepc_owner's re1 and re2
  (lib:401-402). So the record is non-empty in every field.
- **147a text section 4:** it gives the same four-line form and the same figures (`5068 ms against 554 ms, ratio 9.2`;
  `Passed in 00:00:17.5100000`, `check-step.rc 0`). The pinned sum 164c6e92 equals the file's sum read now.
- **stepc_owner's earlier branches** (lib:393-408) all pass on the folder as it stands:
  - the id is in the table;
  - `c/STEPC.txt` is exactly `stop` (`cat -A`: `stop$`);
  - `c/check-step.rc` is 10;
  - `c/check-stops.tsv` holds one key (ref and prev rows), the timing FQN `...ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount`;
  - c-35c is rc 0, Passed;
  - `c-35c/STEPC.txt` is `STEPC fail-then-pass first=9.2 (5068/554) rerun=passed (00:00:17.5100000) outside 90a's scope (commit 3e): the 35c/73a stop`;
  - the text is at its pin.
- **The dry reading confirms this:** `v13/work/fix13-dry/stepc-owner-c3e-g.txt` 1153a090, read under a325089e, is refused
  only at the record-missing branch. That is the last branch before the record's own checks (lib:410).
- **Filing:** cp of the dry expect file to `b1/c3e-g/stepc-owner.txt` (new path), then `cmp -s` against 2022be47.

## 2. run-step under the new list: launching d and the e steps in b1/c3e-g

- **List check:** L41-42 requires `sha(v13 list) = B1_LIST_SHA256`. With `B1_LIST_SHA256=a325089e...` exported, this
  passes.
- **3e's own a, b and c are never read.** The header says so (L18-20), and no line reads `$CD/a`, `$CD/b` or `$CD/c`.
  `CD=$(dirname OUT)` is used only for commit-id.txt (L87-95) and the allow proof's first launch (L181). So d and the
  e steps launch after c's stop as after a pass. The record is not read by run-step. Only commit-candidate reads it.
- **What run-step does read at 3e:**
  - commit-id.txt: HASHCHECK, one line, CID 3e equal to B1_COMMIT_ID and to the freeze's FID (L86-95);
  - the previous commit: `c3d-g/commit-id.txt` HASHCHECK; PREVC 34e40da4; docs_hops from parent 34e40da4 to 34e40da4,
    no hop; c3d-g's label map ec12c563 (identity) with its sum and HASHCHECK (L143-154);
  - verify_folder of `$REF/<step>` and `c3d-g/<step>` (L171);
  - the allow file (section 3).
- **Folder guards:**
  - launch-v13 L78-79: `c3e-g/d` and `c3e-g/d-35c` must be absent or empty. Both are absent now.
  - L80 (the c-35c guard) applies to step c only.
  - run-step L46-48: the same checks for OUT and `${OUT}-35c`.
- **Labels:** c3e-d, c3e-e-eval-neg, c3e-e-annexb-neg and c3e-e-class-neg. None is in launch-events.log (338 lines;
  c3e-g lines are only a, b and c, L330-338).
- **prestart:**
  - running-stages has one row, first column RB-23;
  - gated.txt reads `none 2026-12-16T17:48:17Z`;
  - pin-check passes;
  - A3_ALLOW HASHCHECK and allow-check OK (L40-77).
  Nothing in prestart reads step c.

## 3. Step d's checks at 3e (unchanged from RB-22's paper check)

check-step 5b17a0b7, admit 57368f73, run-step 9509052a, launch a451d755 and pathguard 0c2b9c36 are the sums RB-22's paper
check read. The verifier's diff confines lib's change to the owner-record section. The B1REF_EXT block (lib:431-435)
still reads 140a, d4a690f4 and base 34e40da4. So RB-22's sections 2.2 and 3 stand.

- **Allow file** `c3e-g/allow-prev.txt` 26912362: 7 data rows, all step d, against 3d (read in full).
  - run-step L178-184: HASHCHECK, allow-check, and listed_by the commit's first launch. That launch is the first
    launch-events start line with `out=<abs>/b1/c3e-g/`, which is c3e-a at 2026-12-16T17:28:04Z (L330).
  - The proof is already recorded: a/b/c env.txt read `A3_ALLOW listed by 2026-12-16T17:28:04Z (cont-recorded), the
    commit's first launch 2026-12-16T17:28:04Z`.
  - The cont list is append-only (7658e14b, verifier), so that recorded prefix still hashes. d and the e steps get the
    same line.
- **B1REF route:**
  - Config's 105a list keeps its checks (L105-115). Its proof limit is the first non-reference launch, as at 3d.
  - `b1ref_ext_governs 3e` holds (B1REF_EXT_FROM=3e), so `b1ref_ext_check 3e` runs with no UTC. Its limit is
    b1ref_ext_first, the first start line whose commit descends from 34e40da4 and is not it. That is dev-c3e-dev1 at
    2026-12-16T15:46:57Z (launch-events L326).
  - The pin d4a690f4 equals the list's sum read now.
  - The dry reading under a325089e (`v13/work/fix13-dry/b1ref-ext-check-3e.txt` 48f2355d) is byte-equal to
    `b1/c3e/b1ref-ext-check-3e.txt` 48f2355d: `b1ref-ext OK commit 3e ... recorded at 2026-12-16T15:46:57Z, by
    2026-12-16T15:46:57Z`.
  - So d/env.txt gets a `B1REF-140A b1ref-ext OK ...` line. The 140a list's row L10 `ff2-arrow-destructured 3e * manifest`
    governs.
- **Admit table:**
  - L2336 is 3b-17's row from 3d (ref f976bca2 -> now a7787e43). It is left unused at 3e because 3e's answer equals $REF.
  - L2337-2342 are exact/exact rows for s12-function-kinds, 3a-38, 3a-10, 3a-21, 3a-41 and s12-offset-key. Each
    `ref -> now` is the allow row's `prev -> now`.
- **c3e-dev1 (RB-21) answers:** sha256 of `b1/dev/c3e-dev1/snippets/<name>.out.txt` gives 42ca4934, a4c247b0, 459260f6,
  8cecb1e0, 88af83a2, 1a08351a and f976bca2. These equal allow field 4 of rows 1-7.
  - probes-b1 reads `# MATCH 86` (3d: 85). L54 is `ff2-arrow-destructured 5 5 MATCH`; at 3d it was
    `undefined 5 DIFF` (c3d-g/d/probes-b1.txt L54, columns id/answer/expected/read).
  - Nit only: RB-22's paper check quoted 3d's line as `undefined undefined 5 DIFF`. The file holds three values after
    the id.

## 4. commit-candidate 840fcbe3 for o3e with the record

**The call** (RB-16b and RB-19 form), with `B1_LIST_SHA256=a325089e...` exported and the pair lib+commit-candidate first:

`commit-candidate-v13.sh <abs>/s155/b1/c3e-g 9c7a5ddaacead9d2ae993404b62abda1e0d6ac7a 34e40da4a6091e5935650fb0a2aa585e0d5e4225 92225fbdff0ee304d7328689e3f443a1ae07bece <abs>/s155/b1/c3e/message-3e-c1.txt <abs>/s155/b1/c3e/paths.txt <abs>/s155/b1/c3e/deleted.txt --allow-prefix scripts/performance/tests/ --no-backup`

The originals are message-3e-c1 a103d0bd, paths 2e269cd7 (14 lines) and deleted e3b0c442.

Its checks, in order:
1. **Setup** (L34-60): 7 positionals; `--allow-prefix` goes into guard_args with no `--folder`. Then the gate lock,
   gated.txt `none`, and live() empty.
2. **commit-id.txt** (L78-81): HASHCHECK, CID 3e, names 9c7a5dda.
3. **Carry** (L87-92): `c/STEPC.txt` is `stop`, so CID 3e in `STEPC_OWNER_IDS="3c 3e"` sets carry=ce7bddb5, fix 13,
   147a and (lxxxviii).
4. **Per step** (L97-149):
   - a. **Hashes, archive and env label line:** hashes.txt checks; archive commit 9c7a5dda; env label line
     `label=c3e-<s> step=<s> commit=9c7a5dda`.
   - b. **The list:**
     - a, b and c env.txt read `B1_LIST_SHA256=ce7bddb5...` (read now). That is not the current list, but it equals
       the carry for a, b and c only, so each writes one carry line:
       `step a: taken under the v13 list ce7bddb5eb0c..., which v13 fix 13 superseded; kept as taken (answer 147a, ruling (lxxxviii))`.
       There are three such lines (a, b and c). They are the "three carry lines naming fix 13, 147a and (lxxxviii)".
     - d and the e steps must read `B1_LIST_SHA256=a325089e...`. A carry there is refused (case a|b|c only, L104).
   - c. **commit id:** `commit id 3e from` is present in a, b and c (read now). d and e get it at L95.
   - d. **A3_PREV:** compared as an exact string across all seven. a, b and c read
     `A3_PREV=/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/c3d-g` with no trailing slash (env.txt writes
     the raw value, run-step L70). d and the e steps must be launched with that exact string.
   - e. **A3_ALLOW sum:** 26912362 in a, b and c. Then L150-152 checks that a/env.txt's A3_ALLOW file is still at
     26912362 (read now: 269123623f8d...).
   - f. **Exit lines:** d and e need their last `exit c3e-<s> rc=0`. c's last exit is `rc=10` (L338). It is accepted at
     L116-117 because `c/STEPC.txt` is `stop` and `c/check-step.rc` is 10.
   - g. **SUMMARY rc:** c's last SUMMARY line is `SUMMARY c stop=2 note=0 rows=7552 rc=10` (c/check-step.txt L8), which
     equals check-step.rc 10. The STEPC line L9 follows it and is not a SUMMARY.
   - h. **Step c's route:** it is not 90a's (STEPC.txt is not `fail-then-pass-90a c -> c-35c`), so the owner branch
     (L127-146) applies:
     - dfirst is the earliest start line naming label c3e-d (from d/env.txt) or out= realpath `<abs>/b1/c3e-g/d`;
     - `stepc_owner <CD> 3e <dfirst>` must print `stepc-owner OK commit 3e: answer 147a ... listed by <T> (limit <dfirst>); label c -> c-35c`;
     - LABEL[c]=c-35c, with the line `step c: answer 147a's owner record (commit 3e), label c -> c-35c`.
   - i. **c-35c:** it has no env.txt and is not in STEPS_ALL. It is checked by stepc_owner's hashes branch only.
5. **The object** (L156-166):
   - HEAD = 34e40da4 and the candidate's parent = 34e40da4 (`9c7a5dda^`). One parent; tree 92225fbd.
   - message cmp-equal to message-3e-c1, and msgcheck.
   - on sjl-15-5, with porcelain --ignored empty.
   - **No docs hop:** commit-candidate walks none, and the parent is PAR directly.
6. **Guards** (L169-173):
   - pathguard with `--allow-prefix scripts/performance/tests/`. RB-21 gave `14 changed, 14 declared`, rc 0.
   - greps with no `--folder`: gf stays empty because guard_args holds no `--folder`.
   - freeze_at 9c7a5dda 3e.
7. **Label map** (L180-183): `a=a b=b c=c-35c d=d e-eval-neg=e-eval-neg e-annexb-neg=e-annexb-neg e-class-neg=e-class-neg`,
   written with label-map.sha256 before `git merge --ff-only 9c7a5dda` (L185). That is sjl-15-5 o3d -> o3e, HEAD
   checked (L186).
8. **Bundle** (L62-69): create beside, verify, mv -f. Its line must read `head 9c7a5dda...`, then `backup: not called
   (--no-backup)` and `COMMIT-CANDIDATE OK`.

**The prior-list carry is accepted.** The close self-test 9y2 is this exact case: `3e, a-c under its prior list
ce7bddb5, the record listed, then d under the current list: the step loop passes a-d`, with `step a kept as taken under
3e's prior list (fix 13, 147a, (lxxxviii))`, `stepc_owner's limit is step d's start line`, and `step d passes under the
current list and takes no carry`. 9y10 and 9y11 refuse 3e under c67f0b3d or another list. 9y16 refuses a record
listed after d's start line. So no Q-155-115 is needed.

**The list must not change** between d's first launch and the commit. d and the e steps must all read a325089e.

## 5. Listing the record before d: the order RB-23 must keep (the RB-16b model)

- **Why a launch-time record decides it:** listed_by (lib:188-221) accepts a record only if it is covered by a
  `cont-recorded.txt` entry at or before the limit. Entries are written only by cont_record (lib:168-170). launch-v13
  calls it at L89, before the detached launcher writes the start line (L59). So d's own launch records a cont list that
  holds the record, in a second no later than d's start line. That meets commit-candidate's limit.
- **The check before d needs its own record.** The brief asks for the record's own check before d's launch.
  `lib-v13.sh stepc-owner <abs>/b1/c3e-g 3e` with no UTC uses now as the limit. The last cont-recorded entry is
  2026-12-16T17:42:56Z (5204 entries, before the record exists), so that check would REFUSE at the listing branch.
- **RB-16b's order** (report L71-104) was:
  1. READING;
  2. S-7 and dated copies;
  3. HASHCHECK before;
  4. cp and cmp -s, then `stepc-owner-expect | cmp -s - <record>`;
  5. the first cont batch, with HASHCHECK after;
  6. **a by-hand `lib-v13.sh cont_record`** (pair lib+lib; lib:499 dispatches it);
  7. READING, then `lib-v13.sh stepc-owner <CD> 3c`, which was OK `listed by 21:28:59Z (limit 21:29:25Z)`;
  8. a second cont batch for the check output;
  9. running-stages;
  10. d's launch.
- **RB-23 should take the same order:** cp, then cmp -s 2022be47, then `stepc-owner-expect <abs>/b1/c3e-g 3e | cmp -s -
  <record>`, then the first cont batch, then a by-hand cont_record, then READING, then `stepc-owner <abs>/b1/c3e-g 3e`.
  The expected result is OK, `listed by <by-hand record time>`.
- **At commit-candidate**, the limit is d's start line, and listed_by returns the by-hand record time again (the
  earliest at or before the limit).

## 6. Predictions re-checked (design-3e 9 L740-746, addendum c1 D, RB-22 paper check 2.1-2.2, RB-21 c3e-dev1)

- **d:** `SUMMARY d stop=0 note=201 rows=111716 rc=0`.
  - The moves against 3d are exactly the seven snippet moves (s12-function-kinds, 3a-38, 3a-10, 3a-21, 3a-41,
    s12-offset-key and 3b-17, whose new answer is $REF's f976bca2), each matched by its allow row L4-L10.
  - The NOTE count is 189 - 1 + 6 + 7 = 201 (3d: `SUMMARY d stop=0 note=189 rows=111716 rc=0`).
  - ff2-arrow-destructured moves undefined -> 5. It gives INFO lines against its manifest under 140a's list, with a
    `B1REF-140A` line in env.txt.
  - Everything else is unmoved.
- **e-eval-neg:** `stop=0 note=0 rows=694 rc=0`, as 3d.
- **e-annexb-neg:** `stop=0 note=0 rows=2102 rc=0`, as 3d, with its 4 failing rows as at $REF and 3d.
- **e-class-neg:** `stop=0 note=0 rows=5924 rc=0`, as 3d, with 33 failing rows.
- The allow file has no e rows, so the e steps read only an unused-row INFO for their own label (none).
- **Then commit-candidate:** COMMIT-CANDIDATE OK with the label map c -> c-35c, and sjl-15-5 fast-forwards o3d -> o3e.
  The bundle head is 9c7a5dda.
- Any other result stops at once, with the question drafted from Q-155-115.

## 7. Points for the stage (not stops)

1. **The by-hand cont_record** in section 5 belongs between the first cont batch and the record's check, as in RB-16b.
2. **`--no-backup` and the closing backup:** the stage's own backup-v13.sh fast-forward from tip 4acc1752 (ls-remote
   first). Compare its step-file names with 3d's backup list. 3e adds the following, as 3c did:
   - c/STEPC.txt;
   - the c-35c records;
   - q-155-110-filled.md;
   - stepc-owner.txt.
3. **The e steps do not read the record or c.** Their order after d is free under run-step. The brief's order is d,
   then e-eval-neg, e-annexb-neg and e-class-neg.

Written by the RB-23 paper checker; date -u read at 2026-12-16T19:24:22Z before writing.
