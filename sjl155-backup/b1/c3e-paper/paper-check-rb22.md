# RB-22 part B paper check: commit 3e's seven gated steps on o3e, and the commit (ruling (xlv))

Read only. No build, run, launch, dotnet, node or v13 script was run, and no lib function was called. This file and its
folder `s155/b1/c3e-paper` are the only things written. `b1/c3e-g` stays absent. config-v13.sh was not read. Every figure
below comes from a file read in this check, cited as file:line. Hashes are the first 8 hex digits of the SHA-256.

Inputs at the time of reading:
- v13 list `v13/scripts-sha256-v13.txt` ce7bddb5 (26 entries).
- run-step-v13.sh 9509052a, check-step-v13.py 5b17a0b7, commit-candidate-v13.sh c1c79aa3, lib-v13.sh 96862b7c,
  pathguard-v13.sh 0c2b9c36, greps-v13.sh b58c3817, launch-v13.sh a451d755, prestart-v13.sh defe91dc, run-v13.sh
  dd8e828c, admit-v13.tsv 57368f73 (2342 lines).
- Cont list `b1/scripts/scripts-sha256-cont.txt` 98c38a2c (5404 lines).
- Addendum c1 `rb22/design-3e-addendum-2026-12-16-c1.md` 74f7eac1 (cont L5397). design-3e dbd571f5.

## 0. Verdict

**stop_needed: no.**
- Every predicted move has the rows it needs:
  - the 7 step-d snippet moves have the 7 allow rows, and the 6 admit rows where the admit table requires one;
  - 3b-17 is ref_ok, needing no admit row;
  - the ff2 probe needs no row and gives INFO lines only.
- No other step has a predicted move.
- Both of the addendum's answers (145a, 146a) reach no gated input (addendum c1 D, L303-334).
- commit-candidate-v13.sh accepts `--allow-prefix scripts/performance/tests/` with no `--folder`.
- Two brief wordings are worth correcting before launch (section 9). Neither is a stop.

## 1. Key forms judged per step (check-step-v13.py)

- **a:** key `a|<entry>|<id>|<variant>`, answer `outcome|type|message` (L370-375).
- **b:**
  - dump rows of slot 1, `b|dump|<id>|<variant>` = `parse|parser-sha256|pass|pass-sha256` (L376-383);
  - test rows `b|test|<project>|<test>` = sorted outcome list (L253-267, L384);
  - from classify_c: `b|unclassified|<entry>|<id>|<variant>` (L959) and the part-C limits `b|partc|...` (L498);
  - every b test must be all-Passed (L934-939).
- **c:** `c|<project>|<test>` = sorted outcome list (L386-387). The timing test is read by `timing` (L1121-1138).
  stepc-class reads check-stops.tsv (L1032-1042).
- **d:**
  - `d|vec|<id>` = `verdict|rendered` (L285-310);
  - `d|probe|<id>` (bundle answers.tsv) and `d|b1probe|<id>` (L390-391);
  - `d|snippet|<name>` = `sha256:` of the normalised out text (L392-394).
  - Under b1probe-rule manifest the b1probe rows are left out of both comparisons (L860-861, L980-981) and read from
    probes-b1.txt (L885-933), with the B1REF list's row per probe (L894-913).
- **e-*:** `e|<path>|<variant>` = status only. A message move is an INFO line (L342-351, L883-884).
- **Allow rows:** `(step, key, prev, now)` (L574-602). They are used only in prev_judge under admitted-and-predicted,
  and only when ref_ok (L1009-1016).
- **Admit rows:** `(kind, key glob, ref cell, now cell)` (L519-571).

How run-step feeds check: `check()` (run-step L508-520) passes `--ref $REF/<step>`, `--prev <A3_PREV>/<label map row>`
(step_prev_dir, L161-168), `--allow ${A3_ALLOW}`, `--prev-rule`, `--b1probe-rule`, `--snippets-rule`, the stepc-admit args
(L487-498) and, at d, the B1REF args (L104-125).

## 2. Per-step decision (against $REF and against b1/c3d-g, identity map ec12c563)

3d's observed outputs (all rc 0; `b1/c3d-g/<step>/check-step.txt` last line):
- a: stop=0 note=1374 rows=213926
- b: stop=0 note=700 rows=107196
- c: stop=0 note=0 rows=7552
- d: stop=0 note=189 rows=111716
- e-eval-neg: stop=0 note=0 rows=694
- e-annexb-neg: stop=0 note=0 rows=2102
- e-class-neg: stop=0 note=0 rows=5924

### 2.1 Steps a, b, c and the three e steps

- **a, b, e-eval-neg, e-annexb-neg, e-class-neg:** no move against 3d, so no prev judgement, no allow row and no admit
  row are needed. The NOTE lines against $REF are 3d's own: a 1374, b 700, e 0. They come from admit rows L1-L2336,
  which are unchanged:
  - `diff v13/work/admit-fec84c53.tsv v13/scripts/admit-v13.tsv` shows header line 1 and the added L2337-L2342 only;
  - the added rows are kind `d`, exact snippet keys, so they cannot touch a, b or e.
  Predictions (design-3e 9 L740, L741, L744-746; addendum D L305-311):
  - a: `SUMMARY a stop=0 note=1374 rows=213926 rc=0`
  - b: `SUMMARY b stop=0 note=700 rows=107196 rc=0`, prepared hashes unchanged (139a)
  - e-eval-neg: `stop=0 note=0 rows=694 rc=0`
  - e-annexb-neg: `stop=0 note=0 rows=2102 rc=0`, its 4 failing rows as at $REF and 3d (RB-19-report L124-126)
  - e-class-neg: `stop=0 note=0 rows=5924 rc=0`, 33 failing as at 3d
- **c:** `SUMMARY c stop=0 note=0 rows=7552 rc=0` if the timing test passes its first taking.
  - prev = c3d-g/c, because label map c -> c (`b1/c3d-g/label-map.txt` L3).
  - 93a's stepc-admit list is passed because it exists (run-step L488). It names commit 1 only
    (`b1/c3d-g/c/check-step.txt` L5), so it admits nothing at 3e.
  - The allow file has no c row (L4-L10, all step d), so no allow line is written at c, a, b or e. An unused-row INFO
    is written only for rows of the step's own label (check-step L991-994).

### 2.2 Step d

Three facts drive step d:
1. **The seven snippet rows at 3d equal $REF's for six of them.** `b1/c3d-g/d/rows.tsv` and `ref/d/rows.tsv` agree on
   s12-function-kinds L338, 3a-38 L295, 3a-10 L267, 3a-21 L278, 3a-41 L298 and s12-offset-key L339.
2. **3b-17 differs.** c3d-g L325 reads `a7787e43`, while $REF L325 reads `f976bca2`. It was a NOTE at 3d through admit
   L2336 (`b1/c3d-g/d/check-step.txt` L156).
3. **3d's 189 NOTEs** are d|probe 119, d|snippet 33 and d|vec 37. None is against 3c.

Predicted moves, each checked against its rows:

| key | 3d answer (c3d-g/d/rows.tsv) | 3e answer (c3e-dev1 out sum) | $REF | admit row (ref -> now) | allow row (prev -> now) |
|---|---|---|---|---|---|
| s12-function-kinds | 9a59c784 (L338) | 42ca4934 | 9a59c784 | admit L2337 exact/exact: match | allow L4: match |
| 3a-38-param-named-arguments | 770d06a5 (L295) | a4c247b0 | 770d06a5 | L2338: match | L5: match |
| 3a-10-arrow-at-program | 73044121 (L267) | 459260f6 | 73044121 | L2339: match | L6: match |
| 3a-21-arrow-param-eval | 139f8e39 (L278) | 8cecb1e0 | 139f8e39 | L2340: match | L7: match |
| 3a-41-nonsimple-var-arguments | 62e6d259 (L298) | 88af83a2 | 62e6d259 | L2341: match | L8: match |
| s12-offset-key | 5f5ba20a (L339) | 1a08351a | 5f5ba20a | L2342: match | L9: match |
| 3b-17-bridge-only-alias-global-eval | a7787e43 (L325) | f976bca2 | f976bca2 | none needed: equal to $REF, ref_ok (check-step L881-882); L2336 left unused (no INFO for admit rows) | L10: match |

How the table was checked:
- **Allow field 3** is 3d's answer and **field 4** is node's, which is $REF's for 3b-17. Key form (xlv) holds: `sha256:`
  plus 64 hex, as rows.tsv writes it.
- **The 3e answers** are the raw sums of `b1/dev/c3e-dev1/snippets/<name>.out.txt`. Each equals allow field 4, and each
  file holds no tmp, home or js-sjl155 path, so `--norm` changes nothing.
- **devcmp 7388ecca** (`b1/dev/c3e-dev1-devcmp-c3d-dev1.txt`) lists as DIFFERENT exactly these 7 snippet files (L21,
  L32, L49, L52, L79, L92, L93) plus the probes-b1 files (L5, L6, L8). devcheck reads `Result: CLEAN` (L157).
- **Every move is admitted against $REF** (ref_ok True), then allowed against 3d. That gives one NOTE prev line each
  (prev_judge L1009-1016).

**NOTE arithmetic:** 189 - 1 (3b-17 now equal to $REF) + 6 (newly admitted against $REF) + 7 (allowed against 3d) =
**201**. rows = 111716 (no key added or removed). So the prediction is `SUMMARY d stop=0 note=201 rows=111716 rc=0`.
Expected NOTE lines by kind: probe 119, vec 37, snippet 38 against $REF, plus 7 prev lines.

**ff2-arrow-destructured** is read through the 140a list `v13/docs/b1probe-ref-2026-12-16-140a.tsv` d4a690f4:
- Row L10 (`3e * manifest`) governs 3e. Row L9 (`1 3d reference`) governed 3d.
- run-step L119-123 takes this list in place of config's, by `b1ref_ext_governs 3e` (lib L407-413, B1REF_EXT_FROM=3e
  L402). It writes the `B1REF-140A b1ref-ext OK ...` line into d/env.txt.
- The proof is already OK: `b1/c3e/b1ref-ext-check-3e.txt` L1, by the first launch of a commit after o3d,
  launch-events.log L326, 2026-12-16T15:46:57Z.
- check-step reads the probe against its manifest: `b1/inputs/b1probes-86/expected.tsv` L53 gives `5`. c3e-dev1 read
  `5 5 MATCH` (`b1/dev/c3e-dev1/probes-b1.txt` L54).
- That yields one `INFO d d|b1probe|ff2-arrow-destructured MATCH (... answer 105a's list reads it against the manifest at
  commit 3e (b1probe-ref-2026-12-16-140a.tsv:10))` (L908-913). It also yields two move INFO lines, ref `undefined` -> `5`
  and prev `undefined` -> `5` (L926-933). These are not NOTE or STOP.
- 3d read `undefined undefined 5 DIFF` (`b1/c3d-g/d/probes-b1.txt` L54), so the move is as predicted.
- Expected INFO count: 98. That is 3d's 96 (85 MATCH, 1 ff2 105a line and 10 reference moves; 11 lines contain `ref=`,
  0 `prev=`) minus the 105a line, plus 1 ff2 MATCH line and 2 ff2 move lines. INFO is not in SUMMARY. This count is a
  reading aid, not a gated figure.
- **No other b1probe moves:** c3e-dev1 `# MATCH 86` against 3d's `# MATCH 85` (probes-b1.txt L89).

**Other step-d keys:**
- The bundle probes and the remaining 75 snippets are EQUAL at c3e-dev1 (devcmp). 3a-39 reads a065c8a2 at both 3d
  (rows.tsv L296) and c3e-dev1.
- The vectors are not run by dev. Design 9 L743 predicts them as at 3d, and the addendum B.3 plus the part-A verifier's
  full-text recount put 146a's family at 0 in the vectors.
- Any vector move would be an unpredicted STOP (check-step L879), handled by the stage's stop rule.

## 3. The allow file's filing form

Filing steps:
1. `cp -p v13/work/fix12-allow/allow-prev-3e-140a-141a.tsv` (26912362, 0444, 10 lines, 7 data rows of 5 TAB fields,
   0 CR) to `s155/b1/c3e-g/allow-prev.txt`.
2. Check `cmp -s`.
3. List the copy in the cont list as a new path (cont_check refuses only a repeated path, lib L176-177).
4. Check HASHCHECK.
5. Then set A3_ALLOW to the copy's absolute path for all seven launches.

What the scripts accept:
- **prestart L68-77:** an absolute file at HASHCHECK OK, with `allow-check` ALLOW OK.
- **run-step L62:** an absolute path to a file.
- **run-step L178-185:**
  - hc, then allow-check (check-step L1066-1073 via load_allow L574-602). The comment lines L1-3 are skipped. Each row
    has step `d` in STEP_LABELS, a key starting `d|`, prev != now, field 5 non-empty, and (d, key, prev) once.
  - `listed_by` the commit's first launch. That launch is the first launch-events `start` line with an `out=` word
    starting `out=$CD/`, where CD = dirname OUT = `<abs>/s155/b1/c3e-g`.
  - launch-events.log has 0 lines naming c3e-g now, so the first launch is c3e-a's start line.
  - launch-v13.sh records the cont list (`cont_record`, L89) before the detached launcher writes the start line
    (L56-62). So a copy listed before c3e-a's launch is in a recorded list by that time.
- **commit-candidate:**
  - L104-105 requires the same `A3_ALLOW sha256` line in every step's env.txt. run-step writes it at L71.
  - L144-147 requires the file named in a/env.txt to still be at that sum, so the copy must not change.
- **Precedent:** 3c used the same form, `b1/c3c-g/allow-prev.txt`, in a/env.txt L6, L12, L17 and d/env.txt L6, L12, L18.
- **OUT spelling:** OUT must be spelled `<abs>/s155/b1/c3e-g/<step>` with no trailing slash, in one spelling for all
  seven steps, as at 3d. launch-events.log holds 7 `out=<abs>/b1/c3d-g/<step>` lines.

## 4. Previous commit and label map (A3_PREV = <abs>/s155/b1/c3d-g)

- **c3d-g/commit-id.txt** (6a025b03, cont L4754) names 3d and 34e40da4. run-step L143-147 reads PREVC from it.
- **No docs hops.** o3e's single parent is 34e40da4: `git rev-list --parents -n1 9c7a5dda` gives `9c7a5dda 34e40da4`.
  So `docs_hops` (lib L301) skips its id test because c = to (no hop), and DOCS_HOP_ONE_IDS="3c" is not used.
- **The label map is present:**
  - label-map.txt is ec12c563 (cont L4779), the identity map with 7 rows;
  - label-map.sha256 names it by absolute path and checks (run-step L152-154);
  - steps therefore read c3d-g/a, b, c, d and the three e folders (step_prev_dir L161-168).
- **verify_folder** (L129-132) needs each `c3d-g/<step>/archive.txt` to read commit 34e40da4, and hashes.txt to check.
  RB-19-report L52 and the commit-candidate record show that held at 3d's commit. It must be re-verified by the tooling.
- **Step b** also verifies $REF/a and c3d-g/a (L172-174), and classify-prev reads c3d-g/a and c3d-g/b (L379-384).

## 5. commit-id.txt and the commit folder

- **commit-id.txt:** a byte copy of `b1/c3e/commit-id-o3e.txt` 92910c1c (cont L5336). It is 44 bytes, `3e\t9c7a5dda...\n`,
  one line with NF 2 (od). run-step L86-95 needs:
  - HASHCHECK OK, so the copy must be listed as its own path before c3e-a;
  - one line naming the commit;
  - CID = 3e, equal to B1_COMMIT_ID=3e and to the freeze's FID (L80-82);
  - 3e not in NOT_MADE_IDS.
- **The freeze** at 3e: o3e contains the merge, so the 12-08 file is required at its blob. o3e changes only 13 compiler
  files and `scripts/performance/tests/test_phase3_architecture.py` (`b1/c3e/paths.txt` L1-14), so no frozen blob and no
  Frontend path moves.
- **Folder name `c3e-g`:** it lies under `$S/b1`, a CONFINE root (check-step L123, lib confine L106-117).
- **Labels `c3e-<step>`:**
  - each matches `^[A-Za-z0-9._-]+$` (launch-v13 L75);
  - none is in launch-events.log (6 lines name `c3e-`: diag-1, compile-1, dev1, diag-2);
  - `/home/user/js-sjl155-build` is absent, so no `$BUILD/c3e-*` exists (prestart L127).
- **Step c:** `b1/c3e-g/c-35c` must not exist at c's launch (launch-v13 L79-80, run-step L47-48).

## 6. Step c (design-3e 6 L600-628; Q-155-110 L934-948)

There is no leniency for 3e in the code.
- **A timing-only failure:**
  - run-step L600-612 runs the same-binary rerun of the stopped keys into `<abs>/b1/c3e-g/c-35c`. This is
    `rerun_tests` plus `check c-35c --rerun-keys-only --overlay-base`, inside the c3e-c run itself.
  - `stepc_decide` (lib L252-260) gives `stop-outside-90a` (rerun passed) or `stop-both-failed`, because 3e is not in
    STEPC_90A_COMMITS. 3d's env.txt L12 records `STEPC_90A_COMMITS=1 1a 1b 1c 2 3a 3b`.
  - Either way run-step writes c/STEPC.txt `stop` and c-35c/STEPC.txt, and ends rc 10 (L629-642). The other-failure
    branch is `STEPC other-failure`, also rc 10.
- **commit-candidate would refuse step c:**
  - L84-86 sets no carry for 3e;
  - L110-111 accepts c's rc 10 exit;
  - L121-138 calls `stepc_owner`, which refuses because 3e is not in STEPC_OWNER_IDS="3c" (lib L336, L367-368).
  - So commit-candidate refuses: `step c: stepc-owner REFUSED: commit 3e is not in STEPC_OWNER_IDS`.
- **The stop is the session's rule, not the tooling's.** run-step itself does not block d after a c stop (run-step
  L18-19). The stage must therefore stop after c/c-35c by its own rule, as the brief says.
- **Inputs for Q-155-110's form:**
  - c/check-step.txt (its STEPC line);
  - c/timing.txt L1-2 (outcome and duration; `times wide= wideMs= baselineMs= ratio=`, check-step L1130-1133);
  - c-35c/timing.txt L1 and c-35c/check-step.rc and STEPC.txt.
- **A stop on any other key** (for example the second timing test, `Issue966InertEvalTimingTests`, gives class `other`)
  is not Q-155-110's case. That one is drafted from Q-155-115.

## 7. commit-candidate-v13.sh for o3e (c1c79aa3)

The call, in RB-19's form (RB-19-report L138-140), with the 3e figures:

`commit-candidate-v13.sh <abs>/s155/b1/c3e-g 9c7a5ddaacead9d2ae993404b62abda1e0d6ac7a 34e40da4a6091e5935650fb0a2aa585e0d5e4225 92225fbdff0ee304d7328689e3f443a1ae07bece <abs>/s155/b1/c3e/message-3e-c1.txt <abs>/s155/b1/c3e/paths.txt <abs>/s155/b1/c3e/deleted.txt --allow-prefix scripts/performance/tests/ --no-backup`

The call is run with `B1_LIST_SHA256=ce7bddb5...`.

- **Arguments:**
  - L32-33 takes 7 positional arguments.
  - L36-44: `--allow-prefix <p>` is taken without `--folder`, pushed into guard_args, and passed to pathguard (L163).
  - greps gets no `--folder` (L164-165, so its comment scan keeps the default compiler folder, greps L13-14).
  - pathguard L18-24 needs only that each prefix ends in `/`, which `scripts/performance/tests/` does. Under
    `scripts/` the path is GUARDED unless an allow-prefix names it (L47-51).
  - RB-21's run of the same form gave `14 changed, 14 declared (incl. 0 deleted)`, `pathguard rc=0`
    (`b1/c3e/pathguard-o3e.txt` L1-2, after message-3e-c1).
  - **The form is accepted. No v13 change is needed.**
- **Message:**
  - git's message body of 9c7a5dda is cmp-equal to `message-3e-c1.txt` a103d0bd. Read now:
    `git cat-file commit | sed '1,/^$/d' | cmp -s - message-3e-c1.txt` gives rc 0. That is L155-156.
  - msgcheck passed it at 15:42:14Z (`b1/c3e/msgcheck-o3e.txt` L1-7; message-3e-c1.txt mtime 15:10:54Z), and
    commit-candidate re-runs msgcheck (L158).
  - message-3e.txt is the superseded draft and must not be passed.
- **Declared and deleted:** paths.txt is 2e269cd7 (cont L5273): 14 paths, the 13 compiler files plus
  `scripts/performance/tests/test_phase3_architecture.py`. deleted.txt is empty (e3b0c442, cont L5264).
- **The object** (read now, GIT_OPTIONAL_LOCKS=0):
  - parent = HEAD = 34e40da4 (L150-151);
  - one parent (L153);
  - tree 92225fbd (L154);
  - worktree on sjl-15-5 (L159);
  - `status --porcelain --ignored`: 0 lines (L160).
- **No docs hop:** commit-candidate does not walk hops at all. It requires the candidate's parent to be PAR directly
  (L151).
- **stepc_owner is not used** for 3e (section 6). **B1_LIST carry:** `carry` is empty for 3e (L83-86), so every step's
  env.txt must read `B1_LIST_SHA256=ce7bddb5...` (L97-101). The v13 list must not change between c3e-a and the commit.
- **Per-step checks** (L91-143):
  - hashes.txt;
  - archive commit = o3e;
  - env label line;
  - `commit id 3e from`;
  - one A3_PREV spelling;
  - one A3_ALLOW sum;
  - the last `exit c3e-<step> rc=0` in launch-events (written by launch-v13's detached launcher, L64);
  - the SUMMARY rc equal to check-step.rc.
- **Label map** (L173-177): for 3e it is the identity form (`a\ta` ... `e-class-neg\te-class-neg`, as c3d-g's
  ec12c563) when c passes its first taking. No other 3e form can reach the commit (section 6). It is written with
  `label-map.sha256` before `git merge --ff-only 9c7a5dda` (L179), the one allowed worktree move.
- **Bundle:** create-beside, verify and mv of `sjl-15-5` (L60-65). The bundle head must read 9c7a5dda afterwards. Under
  `--no-backup` the backup is the stage's own backup-v13.sh call (RB-19 form, (lxxviii) SP-3).

## 8. Cont-list prerequisites (read by grep of the cont list; HASHCHECK is the tooling's)

Listed now:
- c3d-g/label-map.txt L4779
- c3d-g/commit-id.txt L4754
- c3e/commit-id-o3e.txt L5336
- c3e/paths.txt L5273
- c3e/deleted.txt L5264
- c3e/message-3e-c1.txt L5271
- staged allow L5206
- 140a list L5204
- config's 105a list `b1/notes/dated/b1probe-ref-2026-12-12.tsv` L116
- stepc-admit list L89
- snippets-d-82 MANIFEST L5 and b1probes-86 MANIFEST L95, both before RB-4's first HELD (c3d-g/d/env.txt L16, L18)
- addendum c1 L5397

Not yet listed (they do not exist): b1/c3e-g/allow-prev.txt and b1/c3e-g/commit-id.txt. Both must be filed and listed
before c3e-a.

## 9. Brief wordings to correct (not stops)

1. **"copies of message/paths/deleted as RB-19 did":** RB-19 made no copies. "no copies of message, paths or deleted
   (commit-candidate takes the originals)", RB-19-report L64-65, and its call passed the originals, L138-139. The 3e
   model is therefore to pass `b1/c3e/message-3e-c1.txt`, `b1/c3e/paths.txt` and `b1/c3e/deleted.txt` themselves. Byte
   copies would also pass (cmp, pathguard and lst read content only), but are not what RB-19 did.
2. **"the same-binary 35c rerun ... (label c3e-c-35c)":** the tooling has no separate launch or label for it. The rerun
   runs inside the c3e-c run, into `b1/c3e-g/c-35c`, with check-step label `c-35c` (run-step L4, L47, L526-548,
   L600-612). launch-events.log has never held a `-35c` label. No by-hand launch named c3e-c-35c should be made.
   launch-v13 L80 would refuse a later step-c launch once c-35c exists.

## 10. Owner question

None needed. No move lacks a covering row. Q-155-115 stays unused. Q-155-110 is held in its on-stop form (design-3e
L934-948). Q-155-106 is reserved.

## 11. This checker's own read-only slips

Nothing was written by any of these.
- One `tail -1 <two files>` call failed with "option used in invalid context".
- Two calls ended with a grep or ls exit code 1 or 2, which was read as data.
- One loop gave `sha256sum` a missing path with `2>&1` into a real pipe (the absence read of b1/c3e-g's two files).

None used /dev/null, process substitution, a filler echo or a v13 call.

Written by the RB-22 part-B paper checker; closed 2026-12-16T17:22:57Z (date -u in the closing call).
