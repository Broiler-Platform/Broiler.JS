# RB-30 part B paper check: commit 3g's seven gated steps on o3g, and the commit (ruling (xlv))

Read only. Nothing was built, run or launched. No dotnet, node or v13 script was run, and no lib function was called.
The only things written are this file and its folder `s155/b1/c3g-paper`. `b1/c3g-g` stays absent: the ls of `s155/b1`
lists no such folder, and the cont list holds 0 lines naming `/b1/c3g-g/`. config-v13.sh was not read. Every figure
comes from a file read in this check, cited as file:line. Hashes are the first 8 hex digits of the SHA-256. `<abs>`
means /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2.

Inputs at the time of reading (sums taken in this check):
- **v13 files.** MANIFEST a14f1e78. Each script's sum equals its MANIFEST row:
  - run-step-v13.sh 9509052a (642 lines)
  - check-step-v13.py 5b17a0b7 (1193)
  - commit-candidate-v13.sh 840fcbe3 (188)
  - lib-v13.sh b2ef6fe9 (511)
  - prestart-v13.sh defe91dc
  - launch-v13.sh a451d755, pathguard-v13.sh 0c2b9c36 and greps-v13.sh b58c3817 (MANIFEST rows)
  - admit-v13.tsv 57368f73 (2342 lines)

  These are the same sums RB-28's paper check read, so no v13 file has moved since 3f.
- **Cont list.** `b1/scripts/scripts-sha256-cont.txt` is 2a24b0b6 (10635 lines, 10370 entries), as part A left it.
- **Design.** design-3g is 1226563b (frozen). The allow draft `rb29/allow-prev-3g.draft.tsv` is f79cd780 (cont
  L10513) and holds 5 comment lines and 0 data rows (`grep -vc '^#'` gives 0).
- **The previous commit's folder** `b1/c3f-g`:
  - label-map.txt is ec12c563 (cont L10484) and `sha256sum -c label-map.sha256` gives OK;
  - commit-id.txt is 685661bc (cont L10454): `3f<TAB>f95342dc...`.
- **Part A records:**
  - c3g-dev1-devcheck.txt a1d9bd63: `Result: CLEAN`, `exception lines: 0`, `build warnings: 0`.
  - c3g-dev1-devcmp-c3f-dev1.txt e3b0f46b: 90 lines with EQUAL (89 file lines plus `DEVCMP EQUAL`); every other line
    is a comment or header.
  - c3g/diag-1-reading.md: 52 of 52 rows equal to `b1/c3f-g/c/rows.tsv` 94df923a, all `['Passed']`.
  - c3g/b1ref-ext-check-3g.txt a65c2735 (cont L10614): `b1ref-ext OK commit 3g`.
- **Time.** date -u read 2026-12-17T17:12:24Z before writing.

## 0. Verdict

**stop_needed: no.**
- No move against 3f is predicted at any step (design-3g 9 L700-L717). With A3_ALLOW unset, any move against 3f stops
  in check-step itself (section 1.2). So no step needs an allow row and none has one.
- The NOTE lines against $REF are 3f's own, and admit rows cover them (admit-v13.tsv 57368f73, unchanged). 3f's seven
  folders show stop=0 at every step against $REF and against c3e-g.
- Two inputs are byte-equal to 3f's, and each supports the prediction:
  - **Step d.** c3g-dev1's step-d inputs are byte-equal to `b1/c3f-g/d`'s (section 2.4).
  - **Steps b and c.** c3g-diag-1's 52 instrument rows equal 3f's step-c rows (section 2.3).
- **The previous commit's folders verify on paper** (section 3):
  - every archive.txt of `c3f-g` names f95342dc and every $REF archive.txt names 783e5759;
  - `sha256sum -c --quiet hashes.txt` gives 0 failure lines in all 7 `c3f-g` and all 7 $REF folders;
  - the label map is identity (c -> c), and `c3f-g/c-35c` does not exist.
- **The candidate.** commit-candidate 840fcbe3 accepts o3g on paper (section 4). It takes the final message, the 4
  declared paths with no `--allow-prefix`, an empty deleted list and parent o3f directly, with no docs hop. There is no
  list carry and no stepc_owner route.
- **Step c's timing test.** This is the one live risk. It is not a gap in the rules: a timing-only fail-then-pass, or
  both takings failing, stops the stage under 90a's end ((lxxxviii)). It is answered by the pre-drafted Q-155-127 (section 5).
- **Owner questions.** None is needed now, and NEXT_Q stays Q-155-129. A contingent Q-155-129 is drafted in section 7,
  for an unpredicted move at any step.

## 1. Key forms each step judges, and A3_ALLOW unset

### 1.1 Key forms (check-step-v13.py 5b17a0b7; how run-step 9509052a feeds them)

run-step's `check()` (L508-L520) passes these arguments to check-step:
- `--ref $REF/<step>`;
- `--prev <A3_PREV>/<label map row>` (step_prev_dir L161-L168, MAPLAB L133);
- `--allow ${A3_ALLOW:--}` (L512);
- `--prev-rule`, `--b1probe-rule` and `--snippets-rule`;
- at step b, `--classify-ref*` and `--classify-prev*` (L562-L563);
- at step c, the 93a args (L487-L498);
- at step d, the B1REF args (L104-L125).

$REF is `<abs>/s155/ref`, as `b1/c3f-g/d/check-step.txt` L2 shows.

The keys each step judges:
- **a:** `a|<entry>|<id>|<variant>` = `outcome|type|message` (L374).
- **b:**
  - `b|dump|<id>|<variant>` = `parse|parser-sha256|pass|pass-sha256` (L383);
  - `b|test|<project>|<test>` = the sorted outcome list (L384, trx_rows);
  - `b|unclassified|<entry>|<id>|<variant>` from classify_c (L959). Against $REF these are judged by the admit list
    (L962-L970); against the previous commit, by prev_judge (L971-L974).
  - Every `b|test` key must be all-Passed (L934-L939).
- **c:** `c|<project>|<test>` = the sorted outcome list (L154 and L386-L387). Two more inputs:
  - the timing class from check-stops.tsv (stepc-class, L1032-L1042);
  - 93a's list, passed because it exists (run-step L488). It names commit 1 only, so it admits nothing at 3g:
    `b1/c3f-g/c/env.txt` L17 records it at 3f.
- **d:**
  - `d|vec|<id>` = `verdict|rendered` (L307);
  - `d|probe|<id>` from probes-bundle/answers.tsv (L390);
  - `d|b1probe|<id>` from probes-b1/answers.tsv (L391);
  - `d|snippet|<name>` = `sha256:` of the normalised out text (L394).

  Under B1PROBE_RULE manifest (c3f-g d/env.txt L13), the b1probe keys are left out of both list comparisons
  (L860-L861, L980-L981). They are read from probes-b1.txt instead (L885-L933), with the B1REF list's row per probe
  (L894-L913), and their moves give INFO lines only (L926-L933).
- **e-\*:** `e|<path>|<variant>` = status (L345). A message move is an INFO line only (L883-L884).

The previous commit's three-way judgement is prev_judge (L1000-L1018). PREV_RULE is `admitted-and-predicted`
(c3f-g/d/env.txt L13; c3d-g/a/env.txt L12).

### 1.2 A3_ALLOW unset is accepted, and any move against 3f then stops

Each script that reads A3_ALLOW accepts it unset:
- **run-step L62:** `[ -z "${A3_ALLOW:-}" ] || ...`, so unset passes.
- **run-step L70:** env.txt writes `A3_ALLOW=unset`.
- **run-step L71:** no `A3_ALLOW sha256` line is written.
- **run-step L178-L185:** the whole hashcheck, allow-check and listed_by block is skipped.
- **run-step L512:** check-step gets `--allow -`.
- **check-step L790-L792:** the head reads `# allow=- -`.
- **check-step load_allow, L580-L581:** `if not path or path == "-": return out`, so the allow dict is empty.
- **prestart L69-L77:** `else note "A3_ALLOW unset (no allow file)"`. Nothing is refused.
- **commit-candidate L110:** `al=${al:-none}` for every step, so all seven agree on `none` (L111).
- **commit-candidate L150-L153:** the frozen-file check runs only when `allow_seen != none`, so it is skipped.

What follows at each step:
- **Any move stops.** For any key whose answer differs from c3f-g's, prev_judge (L1009-L1016) finds no row in the
  empty dict and falls to L1017-L1018: `STOP <step> <key> prev=<a> now=<b> (against the previous commit, not allowed;
  PREV_RULE admitted-and-predicted; no allow-file row names it with both answers)`. A key that moved against $REF but
  is not admitted gives `ref_ok` False, which also stops (L1017, first branch).
- **No unused-row INFO line.** L991-L994 iterate an empty dict, so 3g's INFO counts are 3f's minus nothing on that
  account. 3f's own allow rows were `d` rows that were all used (c3f-g/d/check-step.txt L300-L302), so it had no
  unused-row INFO either.

**Precedent.** 3d ran with `A3_ALLOW=unset` (c3d-g/a/env.txt L6), and its commit-candidate ended `COMMIT-CANDIDATE OK`
(c3d-g/commit-candidate.txt L56). Design-3g 10 L765-L780 recommends this form for 3g, and spec-v13.md L413 states that
unset means "no allow file". The header-only draft admits nothing either way. It stays a record and is not filed.

## 2. Per step: what moves against $REF and against b1/c3f-g

### 2.0 3f's observed outputs

These are the last SUMMARY line of each `b1/c3f-g/<step>/check-step.txt` and its check-step.rc:

| Step | 3f's last SUMMARY | Line in check-step.txt | check-step.rc | Exit line in launch-events.log |
|---|---|---|---|---|
| a | `stop=0 note=1374 rows=213926 rc=0` | L1379 | 0 | L359 `exit c3f-a rc=0` |
| b | `stop=0 note=700 rows=107196 rc=0` | L707 | 0 | L362 |
| c | `stop=0 note=0 rows=7552 rc=0` | L6 | 0 | L365 |
| d | `stop=0 note=200 rows=111716 rc=0` | L303 | 0 | L368 |
| e-eval-neg | `stop=0 note=0 rows=694 rc=0` | L5 | 0 | L371 |
| e-annexb-neg | `stop=0 note=0 rows=2102 rc=0` | L5 | 0 | L374 |
| e-class-neg | `stop=0 note=0 rows=5924 rc=0` | L5 | 0 | L377 |

- **Rows files.** The sums are a f3242ad8, b 11ca1730, c 94df923a, d 8537cb72, e-eval-neg 5321421e, e-annexb-neg
  b4c9c12e and e-class-neg da520194. The line counts equal the SUMMARY rows. Each sum is the `./rows.tsv` row of its
  folder's hashes.txt.
- **prev= lines.** At a, b, c and the three e steps, 3f's check-step.txt holds no `prev=` judgement line. The only
  match per file is the L2 header. So 3f's NOTE lines at those steps are all against $REF.

### 2.1 a, b, e-eval-neg, e-annexb-neg, e-class-neg

- **Prev folders.** The label map ec12c563 is identity (`cat -A`: `a<TAB>a` ... `e-class-neg<TAB>e-class-neg`). So the
  prev folders are `c3f-g/a`, `c3f-g/b` and `c3f-g/e-*`. At step b, run-step also verifies `c3f-g/a` (L172-L174).
- **Prediction** (design-3g 9 L706-L716):
  - every row equal to 3f's, row for row: a f3242ad8, b 11ca1730, e 5321421e / b4c9c12e / da520194;
  - so there is no prev judgement and no allow row is needed;
  - the NOTE lines against $REF stay 3f's.
- **SUMMARY predictions:**

  | Step | Predicted SUMMARY | Status counts |
  |---|---|---|
  | a | `stop=0 note=1374 rows=213926 rc=0` | — |
  | b | `stop=0 note=700 rows=107196 rc=0` | — |
  | e-eval-neg | `stop=0 note=0 rows=694 rc=0` | 660 passed / 34 skipped |
  | e-annexb-neg | `stop=0 note=0 rows=2102 rc=0` | 4 failed / 1999 passed / 99 skipped |
  | e-class-neg | `stop=0 note=0 rows=5924 rc=0` | 33 failed / 5144 passed / 747 skipped |

  The status counts are cut -f2 of rows.tsv, read now. They are equal at 3f and $REF for each e step.
- **e-class-neg.** `class-name-static-initializer-default-export.js|original` reads `failed` at 3f (rows.tsv L905).
  Design 9 L716 predicts it unchanged (R-3f-2), and CreateClass.cs is unchanged at o3g (section 4).
- **Step b's part C.**
  - 3f's classify-prev and classify-prev-k unclassified.tsv each hold only a header (1 non-empty line). So 3f had no
    `b|unclassified` move against 3e.
  - Its classify-ref and classify-ref-k each hold 2 data rows (3 non-empty lines). They give the 2 admitted
    `b|unclassified` NOTE lines among the 700 (`grep -c unclassified` = 2), and the part C counts are 699 and 673
    (check-step.txt L703-L704).
  - At 3g the classify-prev pair compares against c3f-g's a and b, which are predicted equal, so it should hold only a
    header again. classify-ref should be 3f's.
- **The instrument rows at b.**
  - c3f-g/b/rows.tsv holds `b|test` CaptureLayoutTests 11 and FreeNameScanTests 23, all `['Passed']`, and
    DeferralPopulationTests 0. The last runs at step c only, as design 9.1 says.
  - c3g-diag-1 ran exactly these 34 on o3g's build: all `['Passed']` (diag-1-reading.md rows 19-52).
  - The step-b trx comes from the same test project, so the same test bodies run. The prediction that these 34 keys
    do not move rests on that run.
- **Allow file.** There is none, so a, b and e write no allow line and no unused-row INFO line.

### 2.2 c

- **Prev folder.** It is `c3f-g/c`, by label map L3 `c<TAB>c`. `c3f-g/c-35c` does not exist (`ls c3f-g | grep -c 35c`
  gives 0).
- **$REF and 3f agree.** Their key and answer columns are identical: `cut -f1,2` of `ref/c/rows.tsv` and of
  `c3f-g/c/rows.tsv` both hash to 75b19360. The timing key (`c3f-g/c/rows.tsv` L412,
  `...DeclarationDenseSourceTests.ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount`) reads `['Passed']` at both
  $REF and 3f.
- **3f's first taking.** It passed: `c3f-g/c/timing.txt` reads `outcome=Passed duration=00:00:17.6729999` and `times:
  a pass prints no times or ratio`.
- **Prediction** (design 9 L713): `SUMMARY c stop=0 note=0 rows=7552 rc=0`, if the timing test passes its first taking.
  - The 29 instrument rows are predicted Passed (DeferralPopulationTests 18 and CaptureLayoutTests 11); c3g-diag-1 saw
    them Passed on o3g.
  - The other 23 diag rows are FreeNameScanTests, also Passed.
  - The 7500 other c keys are predicted equal (design 6 L622-L627 for the other wall-clock tests).
- **A timing failure is the only predicted risk.** About 1 in 3, by the history in design 6 L629-L636. Its form:
  - stepc-class gives `timing-only` (check-step L1038-L1039), since the key moves `['Passed']` -> `['Failed']` against
    both $REF and c3f-g, with sides `ref` and `prev`;
  - run-step reruns it into `b1/c3g-g/c-35c` (L603-L612);
  - stepc_decide gives `stop-outside-90a` or `stop-both-failed` (lib L252-L260), because 3g is not in
    STEPC_90A_COMMITS `1 1a 1b 1c 2 3a 3b` (c3f-g/c/env.txt L13);
  - the step ends with rc 10 and c/STEPC.txt `stop` (L628-L642).

  Section 5 covers what follows.

### 2.3 c3g-diag-1 against the step-c keys

`b1/c3g/diag-1-reading.md` compares the trx's 52 results with the 52 `c|Broiler.JavaScript.Compiler.Tests|<FQN>` keys
of `c3f-g/c/rows.tsv` 94df923a: DeferralPopulationTests 18, CaptureLayoutTests 11 and FreeNameScanTests 23, the same
counts as `grep` of 3f's c rows gives now. Every row is `['Passed']` on both sides, with `equal yes`. Part A re-compared
the trx 57509f71: 0 missing, 0 extra and 0 mismatched.

These are the only c keys that 3g's code can reach by design (3.6: instrument counts). So the paper reading of step c
against 3f is "no move", apart from the timing test.

### 2.4 d

Facts read in this check:
1. **c3g-dev1's step-d inputs are byte-equal to 3f's gated step d.**
   - `cmp` of `dev/c3g-dev1/probes-bundle/answers.tsv` with `c3f-g/d/probes-bundle/answers.tsv` gives 0 bytes of
     output. The same holds for `probes-b1/answers.tsv` and for all 82 `snippets/*.out.txt`.
   - `probes-b1.txt` differs only in its L1 `# folder` line (the build path).
   - So the 171 `d|probe`, 86 `d|b1probe` and 82 `d|snippet` keys at 3g are predicted equal to 3f's: no move against
     c3f-g, and against $REF the same answers as 3f.
   - V039 `"f"`, V041 `"a"` and V042 `"x"` stay as they are (design 9 L714).
2. **Vectors.** The 111377 `d|vec` keys are not run by dev, so they rest on design 9 L714 (switches off; R-3b-4 equal).
   Any vector move would stop under section 1.2, so a wrong prediction cannot pass silently.
3. **Row count.** 3f's d rows are vec 111377 + probe 171 + b1probe 86 + snippet 82 = 111716. No key is predicted to be
   added or removed.

**NOTE arithmetic.**
- 3f's 200 NOTE lines are 197 against $REF (`grep -c '^NOTE d .* ref='`) plus 3 prev lines. The prev lines are the
  V039, V041 and V042 moves against 3e, allowed by `c3f-g/allow-prev.txt` rows 4-6 (check-step.txt L300-L302).
- At 3g those 3 prev lines go: 3g's answers equal 3f's. No new move is predicted.
- **197 + 0 = 197.** Prediction: `SUMMARY d stop=0 note=197 rows=111716 rc=0`, as design 9 L714 states.

**INFO arithmetic.**
- 3f's 97 INFO lines (`grep -c '^INFO'`) are 86 MATCH readings plus 11 ref-side b1probe move lines (L289-L299). 3f had
  no prev-side move lines, since c3e-g's b1probes equalled 3f's, and no unused-row INFO line.
- At 3g, the b1probe answers equal 3f's, so there are no prev-side lines and the same 11 ref-side lines. There is no
  allow file, so no unused-row INFO line. That gives **INFO 97**, as design 9 states. INFO is not in SUMMARY.

**The B1REF route for 3g.**
- **Order.** 3g is in B1REF_COMMIT_ORDER `1 1a 1b 1c 2 3a 3b 3c 3d 3e 3f 3g` (spec-v13.md L771), so run-step L106
  passes. Config's list keeps its checks at L107-L114; at 3f these gave d/env.txt L15.
- **The 140a list governs.** `b1ref_ext_governs 3g` holds, since 3g comes after B1REF_EXT_FROM=3e (lib L431, L436-L442).
  So run-step L119-L123 calls `b1ref_ext_check 3g` and passes the 140a list d4a690f4 (lib L433-L434; cont L5204).
- **Its limit.** b1ref_ext_first (lib L453-L462) gives the first start line whose commit descends from 34e40da4 and is
  not it: `dev-c3e-dev1` at 2026-12-16T15:46:57Z. This is unchanged by any 3g line, since earlier lines are read first.
  The recorded dry reading `b1/c3g/b1ref-ext-check-3g.txt` reads OK with that limit.
- **The list's rows for 3g** (140a list, `grep -nv '^#'`):
  - L10 `ff2-arrow-destructured 3e * manifest`;
  - L12 `blockargs-arrow-non-simple-after 3a * manifest`.

  Both are manifest rows, so the `reference-105a` branch (check-step L895-L907) does not apply. Both read MATCH:
  c3g-dev1 `# MATCH 86`, devcheck CLEAN, run with `--commit-id 3g` and this list (part A).

## 3. Previous commit, label map, commit-id.txt, folder name

- **A3_PREV** = `<abs>/s155/b1/c3f-g` (exact, no trailing slash). run-step L56-L60 realpaths it under $S, and the
  folder exists.
- **The previous commit.**
  - `c3f-g/commit-id.txt` (685661bc, cont L10454) reads `3f<TAB>f95342dc1617ad0c111dfcd3beb34be798c9c817` (`cat -A`).
    run-step L143-L147 checks it by HASHCHECK and reads PREVC = f95342dc.
  - o3g's parent is f95342dc (`git rev-list --parents -n1 0d446088` gives `0d446088... f95342dc...`). So docs_hops (lib
    L292-) is called with from = to and finds no hop: no DOCS_HOP id test and no env line.
  - `git diff --name-only f95342dc 0d446088 -- docs` gives 0 lines. So there is no docs hop and no docs change.
- **Label map** `c3f-g/label-map.txt` ec12c563 (cont L10484). It reads `a a / b b / c c / d d / e-eval-neg e-eval-neg /
  e-annexb-neg e-annexb-neg / e-class-neg e-class-neg`.
  - label-map.sha256 checks OK (run-step L152-L154).
  - A3_PREV_LABEL, if set, must be `c` (L155). A3_A_LABEL, if set, must be `a` (L156). 3f left both unset
    (c3f-g/d/env.txt L4-L5); leaving them unset is recommended.
- **verify_folder** (L129-L132, L171-L174):
  - each `c3f-g/{a,b,c,d,e-*}/archive.txt` reads `commit f95342dc...`;
  - each `$REF/{a,b,c,d,e-*}/archive.txt` reads `commit 783e5759...`;
  - `env -C <folder> sha256sum -c --quiet hashes.txt` gave 0 output lines in all 7 c3f-g folders and all 7 $REF
    folders.
- **commit-id.txt.** File `b1/c3g-g/commit-id.txt` as a byte copy of `b1/c3g/commit-id-o3g.txt` 23f031b6 (cont
  L10601). It is `3g<TAB>0d4460883911a0fed2708ecb2187071aa5168d23` plus a newline: 1 line, 2 TAB fields (`cat -A`).
  run-step L86-L95 needs:
  - HASHCHECK OK at its own path. It is not listed yet: the cont list holds 0 lines naming `/b1/c3g-g/`. So it must be
    listed as a new path before c3g-a.
  - CID 3g, equal to B1_COMMIT_ID (set it to 3g) and to the freeze's FID (L80-L82, L93). fc must equal the 40-hex
    commit passed (L91).
  - 3g not in NOT_MADE_IDS (1b 1c; run-step L13).
- **Folder and labels.**
  - `b1/c3g-g` lies under $S/b1, as confine requires (launch L74; run-step L33).
  - Labels c3g-a, c3g-b, c3g-c, c3g-d, c3g-e-eval-neg, c3g-e-annexb-neg and c3g-e-class-neg all match
    `^[A-Za-z0-9._-]+$`.
  - None of them appears in launch-events.log: `grep -cE ' (start|exit|gate passed) c3g-(a|b|c|d|e-...)( |$)'` gives 0
    over the log's 382 lines. Its tail L378-L382 holds the c3g-compile-1 gate, the dev-c3g-dev1 start, gate and exit,
    and the c3g-diag-1 gate.
  - `/home/user/js-sjl155-build` is absent (the ls of /home/user does not list it), so no `$BUILD/c3g-*` exists
    (prestart L127).
  - `b1/c3g-g/c-35c` must not exist at c's launch (run-step L47-L48).
- **The out= prefix rule** (run-step L181, used only when A3_ALLOW is set). With A3_ALLOW unset, L178-L185 are skipped,
  so the rule has no effect on 3g's steps. Still, `grep -c 'out=[^ ]*/b1/c3g-g'` over launch-events.log gives 0, so no
  existing out= value carries the prefix. The dev run's out= is `b1/dev/c3g-dev1` (L379), and the compile and diag runs
  wrote no start line.
  - Spell OUT as `<abs>/s155/b1/c3g-g/<step>`, with one spelling and no trailing slash, as 3f's seven were
    (c3f-g/d/env.txt L1). Then CD = dirname(OUT) = `<abs>/s155/b1/c3g-g`.
  - commit-candidate's step-d search uses realpath on both sides (L133-L139). It matters only on the stepc_owner route,
    which does not apply to 3g.
- **prestart** (L40-L77):
  - running-stages must hold exactly one non-comment row whose first column is RB-30. It does now: 6f6a1d22, L2 `RB-30 |
    RB-30 implementer (part A)...`. Part B rewrites it after an S-7 copy.
  - gated.txt must read `none...`. It reads `none 2026-12-17T16:48:41Z`.
  - pin-check and cont_check must pass.
  - A3_ALLOW unset gives the `note` branch (L77).

## 4. commit-candidate-v13.sh (840fcbe3) for o3g

**The call** follows RB-28's 3f form (RB-28-report-B.md L339-L341) with the 3g figures. Export
`B1_LIST_SHA256=a325089e...` and run the pair lib+commit-candidate first:

`commit-candidate-v13.sh <abs>/s155/b1/c3g-g 0d4460883911a0fed2708ecb2187071aa5168d23 f95342dc1617ad0c111dfcd3beb34be798c9c817 788173acf89c6eb3f9dee20442cf55b77a904d2c <abs>/s155/b1/c3g/message-3g.txt <abs>/s155/b1/c3g/paths.txt <abs>/s155/b1/c3g/deleted.txt --folder Broiler.JS/Broiler.JavaScript.Compiler/ --no-backup`

**Arguments.**
- L34-L47: the call has 7 positionals, and the three ids are 40 hex.
- `--folder` is accepted at L40 and goes to pathguard (L169) and greps (L170-L171).
- **No `--allow-prefix`.** All 4 paths in paths.txt fbdd0e69 (cont L10572) lie under
  `Broiler.JS/Broiler.JavaScript.Compiler/`: `Declarations/FastCompiler.CreateFunction.cs`, `FastCompiler.cs`,
  `Syntax/FastCompiler.ModelFacts.cs` and `Syntax/FastCompiler.Resolutions.cs`. None is under Broiler.ECMAScript/,
  conformance/, scripts/, docs/ or .github/.
- Part A's guard used this `--folder` form (`b1/c3g/pathguard-o3g.txt`: `4 changed, 4 declared (incl. 0 deleted)`,
  `pathguard rc=0`).

**commit-id.txt** (L78-L81): HASHCHECK of `b1/c3g-g/commit-id.txt`, CID 3g, naming 0d446088.

**Carry** (L87-L92): none.
- c/STEPC.txt is written only on run-step's timing path, and L600 finishes at crc 0 before that path is reached.
- 3g is not in STEPC_OWNER_IDS: lib L360-L363 has rows 3c and 3e only.
- So every step's env.txt must read `B1_LIST_SHA256=a325089e...` (L103-L105). The list must not change between c3g-a
  and the commit.

**Per step** (L97-L149). Each step needs:
- hashes.txt checking;
- archive = 0d446088;
- the env label line `label=c3g-<s> step=<s> commit=0d446088... `;
- `commit id 3g from`;
- one A3_PREV spelling;
- A3_ALLOW sum `none` at all seven (section 1.2);
- launch-events' last `exit c3g-<s> rc=0`;
- the SUMMARY rc equal to check-step.rc.

**stepc_owner is not used for 3g.**
- With c at rc 0, neither c branch (L122, L127) is taken, and LABEL[c]=c.
- With c at rc 10 and STEPC.txt `stop`, L127-L146 calls stepc_owner, which refuses at its first branch (lib L393:
  `commit 3g is not in STEPC_OWNER_IDS`).
- The stage never gets there: it stops after c (section 5).

**The object**, read now with GIT_OPTIONAL_LOCKS=0 in `/home/user/js-sjl155`:
- **Type and parent.** `cat-file -t` gives commit. It has one parent, f95342dc, which equals PAR (L157, L159).
- **Tree.** `rev-parse 0d446088^{tree}` is 788173ac..., which equals TREE40 (L160).
- **HEAD and branch.** HEAD and `refs/heads/sjl-15-5` are both f95342dc, so HEAD = PAR (L156). `symbolic-ref --short
  HEAD` is sjl-15-5 (L165). `status --porcelain --ignored` gives 0 lines (L166).
- **Dangling.** `branch -a --contains 0d446088` gives 0 lines. Keep o3g reachable: no gc, prune or ref change before
  the ff-only merge.
- **Message.** The body (`cat-file commit | sed '1,/^$/d'`) compared by `cmp` against message-3g.txt 6adedbf3 (cont
  L10578) gives 0 bytes of output, so they are equal (L161-L163). msgcheck rc 0 (`b1/c3g/msgcheck-o3g.txt`).
- **Paths.** `diff --name-status --no-renames f95342dc 0d446088` gives 4 lines, all M. The name column compared by
  `cmp` against paths.txt gives 0 bytes of output. shortstat is `4 files changed, 210 insertions(+), 81 deletions(-)`.
- **Blobs.** `ls-tree` at o3g gives 100644 blobs 18939ca4, f990bf66, f732c507 and b1fe10b5. These are the sums
  src-sums-o3g.txt lists by sha256 (667ad0f7), which part A matched by hash-object.
- **Deleted.** deleted.txt is empty: e3b0c442 (cont L10573).
- **Greps.** greps-o3g.txt is all `none`, rc 0.
- **Freeze.** freeze_at at o3g with id 3g was OK in part A's compile and dev runs (freeze.txt in each).
- **Unchanged files.** The design keeps FreeNameScan.cs, DeferredBody.cs, VisitProgram.cs and CreateClass.cs
  unchanged. None of them is in the 4-line name-status.

**No docs hop.** commit-candidate requires the parent to be PAR directly (L157), and o3g^ = f95342dc.

**Label map** (L180-L183). 3g's own map will be identity, `a=a b=b c=c d=d e-eval-neg=e-eval-neg
e-annexb-neg=e-annexb-neg e-class-neg=e-class-neg`.
- It is written with label-map.sha256 before `git merge --ff-only 0d446088` (L185), the one allowed worktree move,
  o3f -> o3g.
- Then comes the bundle (L62-L69), whose head should then be 0d446088.

**The previous map.** commit-candidate does not read c3f-g's label map. Only run-step reads it, through ec12c563 with
c -> c (section 3).

## 5. Step c's timing test (design-3g 6 L613-L648; Q-155-127 L879-L907)

- **No code leniency for 3g.**
  - STEPC_90A_COMMITS is `1 1a 1b 1c 2 3a 3b` (c3f-g/c/env.txt L13).
  - STEPC_OWNER_IDS is `3c 3e` (lib L348-L363).
  - stepc_owner refuses any other id (lib L393).
- **A timing-only failure.**
  - run-step reruns the stopped key on the same binaries into `b1/c3g-g/c-35c` (L603-L612).
  - stepc_decide gives `stop-outside-90a` if the rerun passed, or `stop-both-failed` (lib L252-L260).
  - run-step writes c/STEPC.txt `stop` and c-35c/STEPC.txt, and ends rc 10 (L628-L642).
- **Other outcomes.** A stop on any other key gives `STEPC other-failure` (rc 10). A rerun that answers no key gives
  rc 6.
- **The stop is the stage's rule.**
  - run-step reads nothing of its own folder's c (L18-L20), so it would launch d after a c stop.
  - The stage must therefore stop after c / c-35c and launch nothing more, under 90a's end and (lxxxviii) (design 6
    L635-L637).
  - commit-candidate would refuse such a c (section 4).
- **The stop question is Q-155-127**, in its on-stop form (design L881-L897):
  - Header `3g step c`. It blocks 3g's step d.
  - <ratio>, <wide> and <base> come from `c3g-g/c/timing.txt` L2 (`times wide= wideMs= baselineMs= baseline=
    ratio=`, the form lib L379 and L400 read). <duration> comes from `c3g-g/c-35c/timing.txt` L1.
  - Options: `Host timing, continue (Recommended)`, `Measure first`, `Hold 3g`.
  - The both-failed form leads with `Measure first (Recommended)`, then `Retake step c once` and `Hold 3g`.
  - Option 1 needs a v13 fix that adds a 3g stepc_owner row. That row is drafted, never decided.
- **Not Q-155-127's case.** A stop on another key is drafted from NEXT_Q Q-155-129 (section 7's contingent form).

## 6. Per-step table (keys judged; predicted moves; covering rule)

| Step | Key forms judged | Prev folder (ec12c563) | Moves vs $REF | Moves vs c3f-g | Covering rule | Predicted SUMMARY |
|---|---|---|---|---|---|---|
| a | `a\|entry\|id\|variant` | c3f-g/a | 3f's 1374 NOTE (admit rows) | none | admit-v13.tsv (unchanged) | stop=0 note=1374 rows=213926 rc=0 |
| b | `b\|dump`, `b\|test`, `b\|unclassified` | c3f-g/b (+ c3f-g/a verified) | 3f's 700 NOTE incl. 2 unclassified | none (classify-prev header-only) | admit rows; part D all-Passed | stop=0 note=700 rows=107196 rc=0 |
| c | `c\|project\|test`; timing class | c3f-g/c | none (keys equal $REF, 75b19360) | none | — (timing: 90a's end, Q-155-127) | stop=0 note=0 rows=7552 rc=0 |
| d | `d\|vec`, `d\|probe`, `d\|snippet`; `d\|b1probe` by manifest | c3f-g/d | 3f's 197 NOTE; 11 b1probe INFO | none (dev inputs byte-equal) | admit rows; 99a/140a manifest reading | stop=0 note=197 rows=111716 rc=0 (INFO 97) |
| e-eval-neg | `e\|path\|variant` = status | c3f-g/e-eval-neg | none | none | — | stop=0 note=0 rows=694 rc=0 |
| e-annexb-neg | same | c3f-g/e-annexb-neg | none (4 failed at both) | none | — | stop=0 note=0 rows=2102 rc=0 |
| e-class-neg | same | c3f-g/e-class-neg | none (33 failed at both) | none | — | stop=0 note=0 rows=5924 rc=0 |

**No move lacks a covering rule.** Any unpredicted move against 3f, at any step, is a STOP in check-step (section 1.2),
and so is a stop to the owner.

## 7. Owner question

**None is needed now.** NEXT_Q stays Q-155-129. Q-155-127 stays held in its on-stop form. Q-155-106 stays reserved.

**Contingent draft (Q-155-129).** It applies only if a step stops on a key other than step c's timing test.

> **Seen.** It fills in <step>, <key>, <prev> and <now> from that step's check-step.txt STOP line and check-stops.tsv.
>
> **Question** (AskUserQuestion-ready; under 1000 characters):
> "Q-155-129 (SJL-15.5, commit 3g, step <step>). 3g's gated step <step> stopped: <key> moved against commit 3f
> (prev=<prev>, now=<now>). Design-3g 9 predicted no move against 3f at any step. 3g ran with no allow file (3d's form),
> so check-step stopped it. Part A's dev check was CLEAN and its devcmp against 3f's ALL EQUAL. The 52 instrument tests
> passed on o3g. 3g changes only instrument counts. A program-answer move here means the design missed a path. 3g's
> later steps and the commit are held. How should it be read?"
>
> **Header:** `3g step <s>` (12 characters or fewer).
>
> **Options:**
> 1. "Design revision first (Recommended)": the session traces the key to its cause in o3g's 4 files and writes a design
>    revision with a predicted outcome. The steps are retaken only after the owner's answer. Cost: one revision stage
>    and a re-run of 3g's gated steps. Blocks: commit 3g and commit 4.
> 2. "Admit with an allow row": file an allow row for exactly this move (98a) and retake the step. This is only
>    available if the move is admitted against $REF. Cost: a dated allow file and a retake. Blocks: nothing after the
>    retake.
> 3. "Hold 3g": stop the series at 3f, and the owner decides after reading the trace. Cost: none now. Blocks: 3g and
>    every later commit.

## 8. Points for the stage (not stops)

1. **List the new files before c3g-a.**
   - File `b1/c3g-g/commit-id.txt` as a byte copy of `b1/c3g/commit-id-o3g.txt` 23f031b6, listed as its own path in a
     cont batch and HASHCHECKed after.
   - With A3_ALLOW unset, no allow file is filed.
   - The cont list now holds 0 lines naming `/b1/c3g-g/`.
2. **Launch all 7 steps with one exact environment:**
   - `A3_PREV=<abs>/s155/b1/c3f-g`, with no trailing slash;
   - **A3_ALLOW unset**, not set to an empty string. run-step L62, L70 (`${!v:-unset}`) and commit-candidate L110
     treat empty and unset alike, and env.txt prints `A3_ALLOW=unset` for both. Keep it unset, as in 3d's
     c3d-g/a/env.txt L6;
   - `B1_COMMIT_ID=3g`;
   - `B1_SNIPPETS=<abs>/s155/b1/inputs/snippets-d-82` and `B1_PROBES=<abs>/s155/b1/inputs/b1probes-86`, as
     c3f-g/d/env.txt L9-L10;
   - A3_PREV_LABEL and A3_A_LABEL unset;
   - `B1_LIST_SHA256=a325089e...`.
3. **After a step-c stop, launch nothing more.** Draft Q-155-127 from c/timing.txt and c-35c/timing.txt.
4. **Keep o3g reachable.** o3g is dangling until commit-candidate's ff-only merge.
5. **List 3g's own label map** (identity) in the cont list after the commit, as 3f's was before 3g. The `--no-backup`
   form is as at 3f, and the backup fast-forward is a separate step.
6. **The stray file `b1/c3g/work/zz`** (part A verifier's slip, SI-V1) is present and unlisted: the cont list gives no
   line for it. It does not touch any input this check read. Handle it by SI-V1 before the first cont batch.

## 9. This checker's own read-only slips

- **One existence check printed nothing.** One call ran `test -e` on `b1/c3g-g` and `b1/c3g-paper` and printed nothing.
  Their absence was read from the ls of `s155/b1` in the same call.
- **One call listed `s155/v13` and an absent `<abs>/v13`.** The `ls` error came through a `2>&1 | head` pipe that was
  read. It was not a listing of v13/scripts; those files were named explicitly.
- **Some status went unprinted.** `cmp -s` (paths) and `git diff --quiet` (docs) were first run with no output and so
  showed no result. They were re-run as `cmp ... | wc -c` and `git diff --name-only ... | wc -l`, and those readings are
  the ones cited.

Nothing was written by any read. None of the calls used /dev/null, process substitution, a cd inside a compound
command, a filler or a v13 call.

Written by the RB-30 part B paper checker. date -u was read at 2026-12-17T17:12:24Z, before writing.
