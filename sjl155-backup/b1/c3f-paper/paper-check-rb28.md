# RB-28 part B paper check: commit 3f's seven gated steps on o3f, and the commit (ruling (xlv))

Read only. No build, run, launch, dotnet, node or v13 script was run, and no lib function was called. This file and its
folder `s155/b1/c3f-paper` are the only things written; `b1/c3f-g` stays absent (ls read at 2026-12-17T10:40Z: No such
file or directory). config-v13.sh was not read. Every figure comes from a file read in this check, cited as file:line.
Hashes are the first 8 hex digits of the SHA-256. `<abs>` is /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2.

Inputs at the time of reading (sums taken in this check):
- v13 MANIFEST a14f1e78; run-step-v13.sh 9509052a (642 lines), check-step-v13.py 5b17a0b7 (1193),
  commit-candidate-v13.sh 840fcbe3 (188), lib-v13.sh b2ef6fe9 (511), launch-v13.sh a451d755, prestart-v13.sh defe91dc,
  pathguard-v13.sh 0c2b9c36, greps-v13.sh b58c3817, admit-v13.tsv 57368f73 (2342 lines). These are the sums RB-22 and
  RB-23's paper checks read; no v13 file has moved since.
- Cont list `b1/scripts/scripts-sha256-cont.txt` 5a45bbfd (10452 lines), as part A's verifier left it.
- design-3f f05dd7a5 (frozen); addendum c6 `rb26/design-3f-addendum-2026-12-17-c6.md` bfa7a81c (cont L10437);
  predictions-3f-c1.tsv 8f8cb7fe; allow draft `rb24/allow-prev-3f.draft.tsv` f728a177 (data rows d32ceeb7, cont L5576).
- 140a list `v13/docs/b1probe-ref-2026-12-16-140a.tsv` d4a690f4 (cont L5204); `b1/c3f/b1ref-ext-check-3f.txt` 2278f8bc
  (cont L10410).
- Part A records: devcheck 9462cbed (`Result: CLEAN`, L157), devcmp 78ecc3bb (DIFFERENT L9 probes-bundle/answers.tsv,
  L11 probes-bundle/transcript.txt, 87 EQUAL, L94 `DEVCMP DIFFERENT`), c3f-dev1 hashes 04fe0fc7, diag-2 hashes 303b8018,
  diag-2 reading ed0fd7f1, compile-1 hashes 4686abbe.

## 0. Verdict

**stop_needed: no.**
- Every predicted move has its rows: the 3 step-d probe moves (V039, V041, V042) each have an admit row
  (admit-v13.tsv L2260-L2262) and an allow row (draft data rows 1-3). No other step has a predicted move.
- The allow file's filing form (a new file `b1/c3f-g/allow-prev.txt`, cont-listed before c3f-a) is what run-step,
  prestart and commit-candidate accept.
- The previous commit's folders (`b1/c3e-g`, label map c9f5ff20, c -> c-35c) and $REF all verify on paper (archive
  commit and `sha256sum -c` of each hashes.txt, 0 failure lines, section 4).
- commit-candidate 840fcbe3 accepts o3f with the final message, the 5 declared paths and no `--allow-prefix`; no carry and
  no stepc_owner route apply to 3f.
- No v13 change, no allow or admit change and no owner question are needed. Q-155-124 is not used; Q-155-115 stays held
  in its on-stop form (section 6).
- Points for the stage (section 8) are procedure points, not stops.

## 1. Key forms each step judges (check-step-v13.py; how run-step feeds them)

run-step's `check()` (run-step-v13.sh L508-L520) passes `--ref $REF/<step>`, `--prev <A3_PREV>/<label map row>`
(`step_prev_dir`, L161-L168; `MAPLAB`, L133), `--allow ${A3_ALLOW}`, `--prev-rule`, `--b1probe-rule`, `--snippets-rule`,
the step-c admit args (L487-L498) and, at d, the B1REF args (L104-L125). $REF is `<abs>/s155/ref`
(`b1/c3e-g/d/check-step.txt` L2).

- **a:** `a|<entry>|<id>|<variant>` = `outcome|type|message` (check-step L370-L375).
- **b:** `b|dump|<id>|<variant>` = `parse|parser-sha256|pass|pass-sha256` (slot 1 only, L376-L383); `b|test|<project>|<test>`
  = the sorted outcome list (L253-L267, L384); `b|unclassified|<entry>|<id>|<variant>` from classify_c (L959) and the
  part-C limits (L498-L514); every b test all-Passed (L934-L939). run-step adds `--classify-ref*` and `--classify-prev*`
  (L562-L563).
- **c:** `c|<project>|<test>` = the sorted outcome list (L386-L387); the timing class from check-stops.tsv (stepc-class,
  L1032-L1042); the 93a list's reading (stepc_reading, L712-L720).
- **d:** `d|vec|<id>` = `verdict|rendered` (L285-L310); `d|probe|<id>` from probes-bundle/answers.tsv and
  `d|b1probe|<id>` from probes-b1/answers.tsv (L270-L282, L390-L391); `d|snippet|<name>` = `sha256:` of the normalised
  out text (L392-L394). Under B1PROBE_RULE manifest the b1probe keys are left out of both comparisons (L860-L861,
  L980-L981) and read from probes-b1.txt (L885-L933), with the B1REF list's row per probe (L894-L913).
- **e-*:** `e|<path>|<variant>` = status; a message move is an INFO line only (L342-L351, L883-L884).
- **Admit rows** `(step kind, key glob, ref cell, now cell)` (L519-L571); **allow rows** `(step label, key, prev, now)`
  (L574-L602), used only in prev_judge under admitted-and-predicted and only when ref_ok (L1009-L1016). An allow row of
  the step's own label that no move used gives one INFO line (L991-L994).

## 2. Per step: what moves against $REF and against b1/c3e-g

3e's observed outputs (`b1/c3e-g/<step>/check-step.txt`, last SUMMARY; check-step.rc):
a `stop=0 note=1374 rows=213926 rc=0`; b `stop=0 note=700 rows=107196 rc=0`; c `stop=2 note=0 rows=7552 rc=10`;
c-35c `stop=0 note=0 rows=7552 rc=0`; d `stop=0 note=201 rows=111716 rc=0` (INFO 98); e-eval-neg `stop=0 note=0 rows=694
rc=0`; e-annexb-neg `stop=0 note=0 rows=2102 rc=0`; e-class-neg `stop=0 note=0 rows=5924 rc=0`.

### 2.1 a, b, e-eval-neg, e-annexb-neg, e-class-neg

- **Prev folders** (label map c9f5ff20, rows a/b/e identity): `c3e-g/a`, `c3e-g/b`, `c3e-g/e-*`.
- **Predicted** (design-3f 9 L612-L630, restated "confirmed" by addendum c6 E L537-L547 and J.6 L963-L970): equal row
  for row against 3e, so no prev judgement and no allow or admit row is needed. The NOTE lines against $REF are 3e's
  own, from admit rows L1-L2259 and L2263-L2342 (unchanged, 57368f73).
- **SUMMARY predictions:** a `stop=0 note=1374 rows=213926 rc=0`; b `stop=0 note=700 rows=107196 rc=0` (prepared hash
  unchanged); e-eval-neg `stop=0 note=0 rows=694 rc=0` (660 passed, 34 skipped); e-annexb-neg `stop=0 note=0 rows=2102
  rc=0` (4 failed); e-class-neg `stop=0 note=0 rows=5924 rc=0` (33 failed).
- **Status counts read now** (cut -f2 of rows.tsv): e-eval-neg 660 passed / 34 skipped, e-annexb-neg 4 failed / 1999
  passed / 99 skipped, e-class-neg 33 failed / 5144 passed / 747 skipped; each equal at $REF and 3e. So every e row
  equals $REF's status at 3e, and note=0 follows if 3f moves none.
- **e-class-neg**: `class-name-static-initializer-default-export.js|original` reads `failed` at 3e (rows.tsv L905)
  and at $REF (L905); `-anonymous`, `-decl`, `-expr` read `passed` (L901-L904, L907-L908). Design 9 and c6 E predict
  them unchanged (CreateClass.cs and Module.cs unchanged, 149a).
- The allow file has only `d` rows, so a, b and e write no allow line and no unused-row INFO (L993: rows of the
  step's own label only).

### 2.2 c

- **Prev folder** `c3e-g/c-35c` (label map L3 `c<TAB>c-35c`). Its key and answer columns equal $REF/c's (`cut -f1,2`
  sums both 75b19360). It differs from `c3e-g/c/rows.tsv` only at L412, the timing test: c `['Failed']`, c-35c
  `['Passed']`.
- **Predicted:** `SUMMARY c stop=0 note=0 rows=7552 rc=0` if the timing test passes its first taking (design 9 L615;
  c6 E L543). The timing test at `['Passed']` then equals both $REF/c L412 and c-35c L412.
- **The prev rule matters here.** If the prev folder were `c3e-g/c`, a passing 3f taking would be a move (`['Failed']`
  -> `['Passed']`) needing an allow row. Through the label map it is `c-35c`, so no row is needed.
- The 93a list is passed because it exists (run-step L488). It names commit 1 only (`b1/c3e-g/c-35c/check-step.txt`
  L5), so it admits nothing at 3f.
- Step c's stop behaviour is in section 6.

### 2.3 d

Facts read in this check:
1. **$REF and 3e agree on the three keys.** `ref/d/rows.tsv` L242, L244, L245 and `b1/c3e-g/d/rows.tsv` L242, L244,
   L245 read `d|probe|V039-NE1 ""`, `d|probe|V041-NE1 ""`, `d|probe|V042-NE1 ""`. V040 `""` (L243), V043 `""` (L246),
   V044 `"#m"` (L247) and V045 `"k"` (L248 at $REF) are the same in both.
2. **c3f-dev1's step-d inputs** (python3 -I -B pipe over `b1/dev/c3f-dev1`: probes-bundle/answers.tsv 171 rows,
   probes-b1/answers.tsv 86, snippets 82 out sums) **differ from `b1/c3e-g/d/rows.tsv` on exactly 3 keys**:
   `d|probe|V039-NE1` `""` -> `"f"`, `d|probe|V041-NE1` `""` -> `"a"`, `d|probe|V042-NE1` `""` -> `"x"`
   (c3f-dev1 answers.tsv L157, L159, L160).
   - Every snippet sum and every b1probe answer equals 3e's.
   - Every 3e probe and snippet key is present.
   - `probes-b1.txt` differs from `c3e-g/d/probes-b1.txt` only in its `# folder` line (`# MATCH 86` in both).
3. **Vectors** are not run by dev. `ne1/0019`, `0020`, `0021` read `match|value: str:"f"`, `"a"`, `"x"` and
   `syntax/lexical/asi/0005` reads `match|value: f64:0x4000000000000000` at both $REF (L38145-L38147, L38476) and 3e (the
   same lines). The addendum (c6 A.2 L181-L206, E L544) predicts them match at 3f, so no vector row moves.
4. **Row count:** 3e's d rows are vec 111377 + probe 171 + b1probe 86 + snippet 82 = 111716, and no key is added or
   removed.

| key | 3e (c3e-g/d/rows.tsv) | 3f (c3f-dev1) | $REF | admit row (ref cell -> now cell) | allow row (prev -> now) |
|---|---|---|---|---|---|
| d\|probe\|V039-NE1 | `""` (L242) | `"f"` | `""` (L242) | L2260 `*` -> `exact:"f"`: match | draft data row 1 `""` -> `"f"`: match |
| d\|probe\|V041-NE1 | `""` (L244) | `"a"` | `""` (L244) | L2261 `*` -> `exact:"a"`: match | draft data row 2 `""` -> `"a"`: match |
| d\|probe\|V042-NE1 | `""` (L245) | `"x"` | `""` (L245) | L2262 `*` -> `exact:"x"`: match | draft data row 3 `""` -> `"x"`: match |

**How each move is judged:**
- **Against $REF:** `a[0] != b[0]`, so the admit check runs (check-step L868-L873). `cell_ok('*', '""')` is true and
  `cell_ok('exact:"f"', '"f"')` is true (L538-L545). That gives a NOTE and ref_ok True.
- **Against 3e:** prev_judge under admitted-and-predicted with ref_ok (L1009-L1016) looks up
  `allow[("d", "d|probe|V039-NE1", '""', '"f"')]`. That is the draft row's fields 1-4, so it gives a NOTE prev line
  and marks the row used.
- **Key form (xlv):** the previous answer is `b1/c3e-g/d/rows.tsv`'s `""` (the quotes are part of the answer, as rows.tsv
  writes it), and the new answer is node's (design-3f 10 L643-L645; node-answers) = $REF's admitted `exact:` value.

**NOTE arithmetic:**
- 3e's 201 = probe 119 + snippet 45 + vec 37 (grep of `b1/c3e-g/d/check-step.txt`), of which 7 are prev lines (the
  3d -> 3e snippet moves). Against $REF that is 194.
- At 3f the 7 prev lines go away (3e's snippet answers equal 3f's), the 3 probes add 3 NOTE lines against $REF
  (122 probe keys differ from $REF in c3f-dev1, against 3e's 119), and they add 3 prev lines.
- **194 + 3 + 3 = 200.** Prediction: `SUMMARY d stop=0 note=200 rows=111716 rc=0`, as design 9 L616 and c6 E L544
  state.

**INFO arithmetic:**
- 3e's 98 = 86 MATCH lines + 11 ref move lines + 1 prev move line (`ff2-arrow-destructured prev=undefined now=5`).
- At 3f, ff2 reads 5 at both 3e and 3f, so its prev line goes. No other b1probe answer moves.
- All 3 allow rows are used, so there is no unused-row INFO.
- **INFO 97**, as design 9 and c6 E. INFO is not in SUMMARY.

**The B1REF route for 3f:**
- run-step L105-L125: 3f is in B1REF_COMMIT_ORDER (`1 1a 1b 1c 2 3a 3b 3c 3d 3e 3f 3g`, spec-v13.md L771).
- Config's 105a list keeps its checks. bfirst is the first non-reference start line, 2026-12-12T17:45:32Z, as in
  `b1/c3e-g/d/env.txt`.
- `b1ref_ext_governs 3f` holds (lib L436-L442; 3f is after B1REF_EXT_FROM=3e, L431), so `b1ref_ext_check 3f` runs.
  - Its limit is b1ref_ext_first (lib L453-L462): the first start line whose commit descends from 34e40da4 and is not
    it. That is `dev-c3e-dev1` at 2026-12-16T15:46:57Z (launch-events.log L326).
  - The recorded dry reading `b1/c3f/b1ref-ext-check-3f.txt` reads `b1ref-ext OK commit 3f: answer 140a's list ...
    d4a690f4 (pinned) ... in the cont list recorded at 2026-12-16T15:46:57Z, by 2026-12-16T15:46:57Z`.
  - d/env.txt will get a `B1REF-140A b1ref-ext OK commit 3f ...` line.
- **The 140a list rows for 3f** are L10 `ff2-arrow-destructured 3e * manifest` and L12
  `blockargs-arrow-non-simple-after 3a * manifest`. Both are manifest rows, so no `reference-105a` branch
  (check-step L895-L907) applies, and the probes read against their manifest give MATCH (c3f-dev1 `# MATCH 86`,
  devcheck CLEAN).

Everything else at d is unmoved: the 82 snippets, the 86 B-1 probes, V040 / V043 / V044 / V045 and every vector.

## 3. The allow file's filing form

The draft `rb24/allow-prev-3f.draft.tsv` f728a177 (`cat -A`):
- 7 comment lines (no TAB);
- 3 data rows of exactly 5 TAB fields, step `d`, keys `d|probe|V039-NE1`, `d|probe|V041-NE1` and `d|probe|V042-NE1`,
  prev != now, field 5 non-empty;
- no CR. The data rows hash to d32ceeb7.

`load_allow` (L574-L602) accepts this form. `d` is in STEP_LABELS (L102), each key starts `d|`, and each
(step, key, prev) occurs once.

**Filing (fix 12's route, design-3f 10 L647-L655):**
1. Write `<abs>/s155/b1/c3f-g/allow-prev.txt` as a new file (b1/c3f-g is absent now). Its header may name design-3f
   f05dd7a5, addendum c6 bfa7a81c, A3_PREV `b1/c3e-g` and Q-155-116 (148a), as 3e's header did
   (`b1/c3e-g/allow-prev.txt` L1-L3). Its 3 data rows keep fields 1-4 byte-equal to the draft's.
2. Compare the **data rows only** on both sides: `grep -v '^#' <file> | cut -f1-4`, compared by `cmp -s`. A bare
   `cut -f1-4` of the whole files would also compare the comment lines, which pass through cut whole and differ by
   design.
3. List the copy in the cont list as a new path, then HASHCHECK it.
4. Set A3_ALLOW to its absolute path, one spelling, for all seven launches.

**What accepts it:**
- prestart L68-L77: absolute file, HASHCHECK OK, `allow-check` OK.
- run-step L62: an absolute path to a file.
- run-step L178-L184:
  - hc and allow-check;
  - `listed_by` (lib L188-L221) by the commit's first launch. That launch is the first launch-events start line with
    a word beginning `out=<abs>/s155/b1/c3f-g/` (L181). There are 0 such lines now (`grep -cE 'out=[^ ]*/b1/c3f-g'`
    gives 0), so the first launch is c3f-a's own start line.
  - launch-v13.sh records the cont list (`cont_record`, L89) before the detached launcher writes the start line
    (L56-L62). So a copy listed before c3f-a's launch call is in a recorded list by that line.
- commit-candidate:
  - L109-L111 requires one A3_PREV spelling and one `A3_ALLOW sha256` across all 7 env.txt files.
  - L150-L152 requires the file named in a/env.txt to be still at that sum. The copy must not change until the commit.

## 4. Previous commit, label map, commit-id.txt, folder name

- **A3_PREV** = `<abs>/s155/b1/c3e-g` (exact, no trailing slash). run-step L56-L60 realpaths it under $S.
- **c3e-g/commit-id.txt** is 92910c1c (cont L5406): `3e<TAB>9c7a5dda...`. PREVC is 9c7a5dda, which equals o3f's parent
  (`git rev-list --parents -n1 f95342dc` gives `f95342dc 9c7a5dda`). So docs_hops (lib L292-) is called with
  from = to, and there is no hop: no DOCS_HOP id test and no env line.
- **Label map** `c3e-g/label-map.txt` c9f5ff20 (cont L5542): `a a / b b / c c-35c / d d / e-eval-neg e-eval-neg /
  e-annexb-neg e-annexb-neg / e-class-neg e-class-neg`.
  - label-map.sha256 names it at c9f5ff20 (run-step L152-L154 checks both).
  - A3_PREV_LABEL, if set at c, must be `c-35c`, and A3_A_LABEL, if set, `a` (L155-L156). 3e left both unset, and that
    is recommended.
- **verify_folder** (L129-L132; L171-L174, with step b also checking `a`):
  - each `c3e-g/{a,b,c-35c,d,e-*}` archive.txt reads `commit 9c7a5dda...`;
  - each $REF folder reads `commit 783e5759...`;
  - `sha256sum -c --quiet hashes.txt` (run with env -C in each folder) gave 0 failure lines in all 8 c3e-g folders
    (including c) and all 7 $REF folders.
- **commit-id.txt:** file `b1/c3f-g/commit-id.txt` as a byte copy of `b1/c3f/commit-id-o3f.txt` 685661bc (cont L10397).
  It is `3f<TAB>f95342dc1617ad0c111dfcd3beb34be798c9c817` plus a newline: 1 line, 2 fields. run-step L86-L95 needs:
  - HASHCHECK OK, so it must be listed as its own path before c3f-a;
  - CID 3f, equal to B1_COMMIT_ID (set it to 3f) and to the freeze's FID (L80-L82, L93);
  - 3f not in NOT_MADE_IDS (1b, 1c).
  The freeze at f95342dc already read OK (`b1/dev/c3f-dev1/freeze.txt`: 5 frozen blobs OK incl. the 12-08 file, and the
  Frontend freeze OK).
- **Folder and labels:**
  - `b1/c3f-g` is under $S/b1 (confine, launch L74; run-step L33).
  - The labels c3f-a, c3f-b, c3f-c, c3f-d, c3f-e-eval-neg, c3f-e-annexb-neg and c3f-e-class-neg each match
    `^[A-Za-z0-9._-]+$` (launch L75). None is in launch-events.log (0 start or exit lines for them; 356 lines).
  - `/home/user/js-sjl155-build` is absent, so no `$BUILD/c3f-*` exists (prestart L127).
  - `b1/c3f-g/c-35c` must not exist at c's launch (launch L80; run-step L47-L48).
- **The out= prefix rule:**
  - OUT is spelled `<abs>/s155/b1/c3f-g/<step>`, one spelling, no trailing slash, as 3e's seven were.
  - CD = dirname(OUT) = `<abs>/s155/b1/c3f-g`, and run-step L181 matches `out=<abs>/s155/b1/c3f-g/`.
  - No existing out= value carries that prefix: the dev run's is `b1/dev/c3f-dev1`, and the compile and diag runs wrote
    no start line.
- **prestart** (L40-L77):
  - running-stages must hold exactly one row whose first column is RB-28. It does now (RB-28's part A row); part B
    rewrites it after an S-7 copy.
  - gated.txt must read `none...` (it reads `none 2026-12-17T09:59:59Z`).
  - pin-check, cont_check and A3_ALLOW must pass.

## 5. commit-candidate-v13.sh (840fcbe3) for o3f

**The call** (RB-19's 3d form, with the 3f figures), with `B1_LIST_SHA256=a325089e...` exported and the pair
lib+commit-candidate first:

`commit-candidate-v13.sh <abs>/s155/b1/c3f-g f95342dc1617ad0c111dfcd3beb34be798c9c817 9c7a5ddaacead9d2ae993404b62abda1e0d6ac7a f739ad6ef60b8a8cbb6a70aed02a21f7b9acffcb <abs>/s155/b1/c3f/message-3f-c4.txt <abs>/s155/b1/c3f/paths.txt <abs>/s155/b1/c3f/deleted.txt --folder Broiler.JS/Broiler.JavaScript.Compiler/ --no-backup`

**Setup:**
- L34-L46: 7 positionals. `--folder` is accepted (L40) and goes into guard_args for pathguard (L169) and greps (gf,
  L170-L171).
- **No `--allow-prefix`:** all 5 paths are under the compiler folder, none under Broiler.ECMAScript/, conformance/,
  scripts/, docs/ or .github/ (pathguard L47-L53).
- `--folder` is optional. RB-19's 3d call passed none, and greps then uses the same default folder (greps L13). Part
  A's guard used `--folder Broiler.JS/Broiler.JavaScript.Compiler/` (`b1/c3f/pathguard-o3f.txt`: `5 changed, 5 declared
  (incl. 0 deleted)`, `pathguard rc=0`; RB-28-actions.log L43). Either form passes. The `--folder` form is the stricter
  one and is what part A's facts name.

**commit-id.txt** (L78-L81): HASHCHECK, CID 3f, names f95342dc.

**Carry** (L87-L92): none.
- c/STEPC.txt is written only on run-step's timing path (L600 finishes at crc 0 before it), and 3f is not in
  STEPC_OWNER_IDS (lib L348-L362: rows 3c and 3e only).
- So every step's env.txt must read `B1_LIST_SHA256=a325089e...` (L103-L105). The list must not change between c3f-a and
  the commit. No carry line is written.

**Per step** (L97-L149):
- hashes.txt, archive = f95342dc, env label line, `commit id 3f from`, one A3_PREV, one A3_ALLOW sum, and launch-events'
  last `exit c3f-<s> rc=0`.
- The SUMMARY rc must equal check-step.rc.
- **stepc_owner is not used for 3f.** With c at rc 0 neither c branch (L122, L127) is taken, and LABEL[c]=c.

**The object** (L156-L166), read now with GIT_OPTIONAL_LOCKS=0:
- worktree HEAD 9c7a5dda = PAR, on `sjl-15-5`;
- `status --porcelain --ignored` 0 lines;
- `f95342dc^` = 9c7a5dda, one parent, tree f739ad6e;
- the body is cmp-equal to message-3f-c4.txt 973117f8 (cont L10364): `cmp` piped to `wc -c` gives 0;
- msgcheck: `b1/c3f/msgcheck-o3f.txt` rc 0.
- **No docs hop:** commit-candidate requires the parent to be PAR directly (L157).

**Guards:**
- `git diff --name-status --no-renames o3e o3f` is 5 M, and the path column is cmp-equal to paths.txt efa84fd6 (cont
  L10203; 5 lines).
- deleted.txt is empty, e3b0c442 (cont L10197).
- greps-o3f.txt is all `none`, rc 0.
- freeze_at at f95342dc with id 3f is OK (dev freeze.txt).

**Label map** (L180-L183): the identity form, `a=a b=b c=c d=d e-eval-neg=e-eval-neg e-annexb-neg=e-annexb-neg
e-class-neg=e-class-neg`. It is written with label-map.sha256 before `git merge --ff-only f95342dc` (L185), which moves
sjl-15-5 o3e -> o3f (the one allowed worktree move). After the bundle (L62-L69) its head is f95342dc.

**c3e-g's label map is read by run-step only.** Through c9f5ff20, c3e-g's `c -> c-35c` is what 3f's step c is compared
against. commit-candidate does not read the previous map.

## 6. Step c (design-3f 6 L481-L505; Q-155-115 L703-L731)

- **There is no leniency for 3f in the code.** STEPC_90A_COMMITS is `1 1a 1b 1c 2 3a 3b` (`b1/c3e-g/d/env.txt` L13;
  c3f-dev1 env.txt L12), and STEPC_OWNER_IDS is `3c 3e` (lib L360-L362).
- **A timing-only failure** (stepc-class `timing-only`, check-step L1038-L1039):
  - run-step reruns the stopped keys on the same binaries into `b1/c3f-g/c-35c` (L603-L612);
  - stepc_decide (lib L252-L260) gives `stop-outside-90a` (rerun passed) or `stop-both-failed`;
  - run-step writes c/STEPC.txt `stop` and c-35c/STEPC.txt, and ends rc 10 (L628-L642).
- **Other cases:** a stop on any other key gives `STEPC other-failure` (rc 10), and a rerun that answers no key gives
  rc 6.
- **commit-candidate would refuse such a step c.** c/STEPC.txt `stop` takes the owner branch (L127-L146), and
  `stepc_owner` refuses at its first branch: `commit 3f is not in STEPC_OWNER_IDS` (lib L393).
- **The stop is the stage's rule.** run-step reads nothing of its own folder's c (L18-L20), so it would launch d after
  a c stop. The stage must stop after c / c-35c and not launch d, under 90a's end and (lxxxviii) (design 6
  L494-L496).
- **Q-155-115** keeps its number and its pre-drafted on-stop form (design L705-L725):
  - header `3f step c`;
  - <ratio>, <wide>, <base> from c/timing.txt L2 (`times wide= wideMs= baselineMs= ratio=`) and <duration> from
    c-35c/timing.txt L1;
  - options `Host timing, continue (Recommended)`, `Host timing, 3f and 3g`, `Measure first`; the both-failed form
    leads with `Measure first (Recommended)`, `Retake step c once`, `Hold 3f`.
  - A stop on another key is not Q-155-115's case; it is drafted from NEXT_Q Q-155-124.

## 7. Owner question

None is needed. No move lacks a covering row, and no v13, allow or admit change is needed. Q-155-124 stays unused (NEXT_Q
stays Q-155-124), Q-155-115 stays held in its on-stop form, and Q-155-106 stays reserved.

## 8. Points for the stage (not stops)

1. **Compare data rows only.** In the allow copy's check, take `grep -v '^#' | cut -f1-4` on both sides (section 3).
2. **List the new files before c3f-a.** File `b1/c3f-g/allow-prev.txt` and `b1/c3f-g/commit-id.txt` as new paths, list
   them in one cont batch, and HASHCHECK them after. None is listed now (grep of the cont list gives 0 for both).
3. **Launch with one exact environment** for all 7 steps:
   - `A3_PREV=<abs>/s155/b1/c3e-g` (no trailing slash);
   - `A3_ALLOW=<abs>/s155/b1/c3f-g/allow-prev.txt`;
   - `B1_COMMIT_ID=3f`;
   - `B1_SNIPPETS=<abs>/s155/b1/inputs/snippets-d-82` and `B1_PROBES=<abs>/s155/b1/inputs/b1probes-86` (as 3e's
     d/env.txt);
   - A3_PREV_LABEL and A3_A_LABEL unset;
   - `B1_LIST_SHA256=a325089e...`.
4. **After a step-c stop, launch nothing more.** Draft Q-155-115 with c/timing.txt and c-35c/timing.txt.
5. **Keep o3f reachable.** o3f is dangling until commit-candidate: no gc, prune or ref change.
6. **List 3f's label map before 3g.** commit-candidate's own label map for 3f (identity) is listed in the cont list
   before 3g's first step (L183).

## 9. This checker's own read-only slips

Nothing was written by any of these.
- **A large output saved outside sjl-rest2.** One `cat -n run-step-v13.sh | sed -n 200,642p` output was larger than the
  tool's limit, and the harness saved it under /root/.claude/projects/.../tool-results. That copy was not read; the
  file was re-read in parts from its own path.
- **An echo in an existence loop.** The first existence loop printed `ABSENT <path>` by echo in an `||` branch. It
  carries the path read, but it is close to a status print.

None used /dev/null, process substitution, a cd inside a compound command, a filler or a v13 call.

Written by the RB-28 part B paper checker; date -u read at 2026-12-17T10:39:59Z before writing.
