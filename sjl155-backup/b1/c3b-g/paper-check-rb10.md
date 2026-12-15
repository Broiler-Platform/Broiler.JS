# RB-10 paper check: commit 3b's gated steps on o3b-r2 ((xlv) key-form check)

Written 2026-12-15 (opened 07:27:57Z by `date -u`), paper only. Nothing was built, run, launched or committed. No v13
script, dotnet or node was called, and config-v13.sh was not read. Git was used read-only (`GIT_OPTIONAL_LOCKS=0`:
diff, rev-parse, branch --contains). The only write is this file, in the new folder `b1/c3b-g`.

**RESULT: no stop is needed before launch.** On paper, every key that moves at o3b-r2 541ebb42 is in the brief's
prediction. No allow row is needed, and no needed row is unwritable. The allow file is filed with **0 data rows**,
as a byte copy of `rb8/allow-prev-3b.tsv` bf149aa4. `commit-id.txt` is filed as a byte copy of
`b1/c3b/commit-id-o3b-r2.txt` c780f42c. Step d's stop is the expected stage close (Q-155-86). One procedural point
for the executor is in section 5.3: 3b-17's row answer cannot be compared with c3b-dev2's raw sum.

## 0. Inputs read (sums verified now)

- Records: `common-rules-1118-reconstructed.md` 6fa6cb1a. Answers verbatim: 90a (L927), 98a (L940), 101a (L949),
  125a (L1070), 126a (L1094), 127a (L1095), 128a (L1098). Rulings (lvi) (L1076) and (lxiv)/(lxv) (L1099-L1101).
- `s155/rb9c-wf-output.md` e1f96b17: the verifier's `rb10_facts` and `session_items`.
- Design and predictions:
  - `rb8/predictions-vs-commit3a.md` 9d49c788, sections 3-7.
  - `rb8/allow-prev-3b.tsv` bf149aa4.
  - Correction-1, section 5 (allow draft unchanged; counts stand).
  - rb8b corrections 2-4: C2 L414-L427, C3 L231-L249, C4 L326-L327. Counts are `d stop=6 note=183`, and the allow
    draft is unchanged.
  - 126a adds 3b-17: stop=8.
  - Remake text `rb9c/design-3b-remake-r2-2026-12-15.md` sections 2.4 and 3.5: no designed row and none of the 25
    plan sites moves. L431: stop=8.
- Candidate as built:
  - o3b-r2 541ebb420a0f28a27d2f58e04be6d204b8badc87, tree a67ab82c, parent R2 52425115. 0 branches contain it.
    sjl-15-5 = HEAD = R2, porcelain 0.
  - `b1/c3b/design-check-o3b-r2.md` efba9018 (L63-66 on commit-id.txt).
  - c3b-dev2: `b1/dev/c3b-dev2/`, with `c3b-dev2-devcmp-c3a-dev3.txt` (a5b49f5a): DIFFERENT in exactly 3b-02, 3b-08,
    3b-14 and 3b-17. All 82 snippets, probes-bundle and probes-b1 are otherwise EQUAL.
- v13 (list 4fc1838b): `check-step-v13.py` and `run-step-v13.sh` read in full. `lib-v13.sh` L250-L258 (stepc_decide)
  and L287-L322 (docs_hops). `commit-candidate-v13.sh` L68-L106. README L175-L183 and L545; spec L280-L290 and L1101.
- Previous commit A3_PREV = `b1/c3a-r`:
  - commit-id e0cb9676 `3a<TAB>5f29310f…`; label map c9f5ff20 (`c -> c-35c`, the rest identity); label-map.sha256
    checks OK; allow 71e25913.
  - Every step folder (a, b, c, c-35c, d and the three e steps) and every `$REF` step folder passes
    `sha256sum -c hashes.txt` with 0 bad lines. Their archive.txt files name 5f29310f and 783e5759.
- Cont list `b1/scripts/scripts-sha256-cont.txt`: 6968e62d, 1117 lines, 999 entries. It lists:
  - c3a-r/commit-id.txt e0cb9676, label-map.txt c9f5ff20 and allow-prev.txt 71e25913;
  - b1/c3b/commit-id-o3b-r2.txt c780f42c and rb8/allow-prev-3b.tsv bf149aa4.
  - It does not list RB-9c-actions.log 58bb4374 or RB-9c-report.md 3701f17e. Both sums were verified now, and both
    files belong in the first cont batch.
- Current sums: `b1/notes/plan.md` 167ac8cc (needs a dated copy); `sjl-rest2/plan.md` 6215660e.

## 1. Set-up checks (run-step head; commit-candidate)

| Check | Code | At 3b | Holds |
|---|---|---|---|
| commit-id.txt form: one non-empty line `<id> TAB <commit40>`, commit = the launched commit, FID = CID | run-step L76, L82-L88 | `3b<TAB>541ebb420a0f28a27d2f58e04be6d204b8badc87` (c780f42c; `cat -A` shows one line with LF). It has the same form as c3a-r's `3a<TAB>5f29310f…` | yes |
| HASHCHECK of `$CD/commit-id.txt` | run-step L84 | The new path `b1/c3b-g/commit-id.txt` must be in the first cont batch (same bytes, so c780f42c) | at listing |
| not NOT_MADE_IDS (1b 1c) | run-step L89; README L270 | 3b | yes |
| commit id in B1REF_COMMIT_ORDER at step d | run-step L99 | `1 1a 1b 1c 2 3a 3b ...` (README L181) | yes |
| docs-only hop R2 -> 5f29310f for id 3b | run-step L127-L135; lib L287-L322 | DOCS_HOP_IDS `3a 3b` (spec L1101). R2 changes only docs/evidence/sjl-15-001/README.md and docs/public-api.md (git diff now). `git diff --quiet 5f29310f o3b-r2 --` the probe harness, corrections, inputs, sjl-12-001 tools and stages.tsv is quiet. RB-7 recorded `docs_hops R2 5f29310f 3b rc 0` (records L1080) | yes |
| freeze at the candidate | run-step L77; lib freeze_at | The five frozen blobs at o3b-r2 equal the ones c3a-r/d/freeze.txt lists (rev-parse now). The Frontend freeze `git diff --quiet 159fd811 o3b-r2 -- Broiler.ECMAScript/Broiler.ECMAScript.Frontend*` is quiet | yes |
| previous folders: label map, verify_folder ref and prev (b also checks a) | run-step L136-L158 | label map c9f5ff20 checks; all hashes OK; archive commits match | yes |
| A3_PREV_LABEL / A3_A_LABEL | run-step L139-L140 | Leave them unset, as at c3a-r (env.txt `A3_PREV_LABEL=unset`, `A3_A_LABEL=unset`). If set, they must be `c-35c` and `a` | yes |
| A3_ALLOW: HASHCHECK, allow-check, listed by the commit's first launch | run-step L162-L168; check-step L574-L602 | bf149aa4 has 25 lines, every one a `#` line, so load_allow gives `ALLOW OK rows=0`. `first` is taken from launch-events `out=<CD>/`; no c3b-g launch exists yet, so the check uses its own time. The file must be in a recorded cont batch before c3b-a | at listing |
| 90a scope | lib L250-L258; README L545 | STEPC_90A_COMMITS includes 3b | yes |
| commit-candidate (not reached in RB-10) | commit-candidate L68-L72 | It needs the same file form and HEAD = R2 = parent. Step d's rc 10 means commit-candidate is not run | n/a |

## 2. Step a (`a|P|<id>|<variant>`, `a|K|<id>|<variant>`; answer `outcome|type|message`)

- **Key forms:** check-step L370-L375 extracts the rows. It compares them against `$REF/a` (L864-L880, through
  `admitted`, L565) and against `c3a-r/a` (L976-L990, prev_judge L1000-L1018).
- **At 3a:** `c3a-r/a` gives `SUMMARY a stop=0 note=1374 rows=213926`. All 1374 NOTEs are against the reference
  (675 a|K, 699 a|P), with none against the previous commit.
- **o3b-r2 as built:** it adds these compile-time throws (`git diff R2..o3b-r2`):
  - the reflection lookups `?? throw InvalidOperationException("DirectEvalSupport.* not found")` (diff L348, L352,
    L463, L649, L653). These are static lookups; c3b-dev2 CLEAN and c3b-modules-1 193/0 show they resolve;
  - the unknown resolution kind (L1013);
  - two answers at one offset (L1025, D-04).
- None of these is predicted to fire on the corpus [inference: D-04, D-32]. Any firing would be an a|K
  `accepted|...` -> `refused|InvalidOperationException|...` move against both sides. No admit or allow row can meet
  it, so it would be a **stop outside the prediction**.
- No run covers the 106963 corpus inputs at o3b-r2. This rests on paper.
- **Predicted: `a stop=0 note=1374 rows=213926 rc=0`. Allow rows: none.**

## 3. Step b (`b|dump`, `b|test`, `b|unclassified`, `b|partc`)

- **Key forms** (check-step L376-L385, L934-L974):
  - `b|dump|<id>|<variant>` (`parse|parser-sha256|pass|pass-sha256`);
  - `b|test|<project>|<test>`, an outcome multiset plus part D (every result passes, L935-L939);
  - `b|unclassified|<entry>|<id>|<variant>` (L957-L973): admit-judged from classify-ref(-k) and prev_judge-judged
    from classify-prev(-k);
  - `b|partc|...`, against the reference only (partc_rows_check L489-L515).
- **At 3a:** `SUMMARY b stop=0 note=700 rows=107196`. The 700 NOTEs are 698 b|dump plus 2 b|unclassified
  (K J000072 and K J001979, `refused ...SyntaxError -> accepted -`, admit-v13.tsv:2135 and 2137). Part C rows: 699
  (P/dump) and 673 (K). classify-prev and classify-prev-k `unclassified.tsv` are header-only (1 line each), so
  prev_judge is never called for a part C key.
- **At 3b:** o3b-r2 touches no Parser, Frontend or docs step input. The dump is unchanged. The two K rows stay
  `accepted -`, so they remain 2 reference NOTEs, and classify-prev stays header-only. Closure-sensitive tests are
  predicted passing [inference; c3b-modules-1 193/0 covers only the Modules project].
- A K refusal (section 2) would also show here as `b|unclassified` K `accepted - -> refused`, a stop.
- **Predicted: `b stop=0 note=700 rows=107196 rc=0`. Allow rows: none.**

## 4. Step c (`c|<project>|<test>`; previous = c3a-r/c-35c by the label map)

- **Previous rows:** step_prev_dir c gives `c3a-r/c-35c` (run-step L145-L152; label map L3). Its rows.tsv is
  cmp-equal to `$REF/c/rows.tsv`: 7552 keys, every one all-`Passed`.
- **Clean first taking:** `c stop=0 note=0 rows=7552 rc=0`.
- **Fail-then-pass (90a per (lvi)):**
  - The first taking gives `STOP ... ref=['Passed'] now=['Failed'] (not in the list)` (check-step L879). It also
    gives `STOP ... prev=['Passed'] now=['Failed'] (... the new answer is not admitted against the reference)`, from
    prev_judge (L1017-L1018) with ref_ok False. Result: `SUMMARY c stop=2 note=0 rows=7552 rc=10`.
  - stepc-class gives `timing-only` (L1038): both rows are the timing key, sides ref and prev, now `['Failed']`.
  - The c-35c rerun checks the overlaid rows on the timing key only (`c-35c stop=0 note=0 rows=7552 rc=0`).
  - stepc_decide gives `continue-90a` (3b is in STEPC_90A_COMMITS, lib L252-L254), so run-step finishes 0 (L607-L611)
    and the stage continues.
- This matches c3a-r exactly: `SUMMARY c stop=2 note=0 rows=7552 rc=10`, with STEPC fail-then-pass 8.3 (3755/450).
- **Stops:**
  - Both takings failing gives `stop-both-failed`, a stop to the owner.
  - Any other step-c STOP is `stop-other`, a stop.
  - A STOP on the 93a key names the step-c list (run-step L472-L481; it is passed whenever the list exists) and is a
    stop.
- **Allow rows: none can apply** (98a's first half fails).

## 5. Step d (`d|vec`, `d|probe`, `d|b1probe`, `d|snippet`)

**Key forms:**
- check-step L388-L395 builds the rows. c3a-r/d has 111716 rows: 111377 d|vec, 171 d|probe, 86 d|b1probe and
  82 d|snippet.
- d|b1probe is skipped in both loops under manifest (L860-L861, L980-L981) and read from probes-b1.txt instead
  (L885-L933):
  - a DIFF is a STOP, except for 105a's reference rows;
  - `ff2-arrow-destructured 1 *` is read against the reference;
  - `blockargs-arrow-non-simple-after 3a *` is read against the manifest (b1probe-ref-2026-12-12.tsv).
- d|snippet's answer is `sha256:` of the normalised out text (L392-L394). `--norm` covers `<OUT>`, `<TREE>`, `<BUILD>`
  and `<SUITE>` (run-step L497).

**At 3a:** `SUMMARY d stop=0 note=214 rows=111716`. The 214 NOTEs are 183 against the reference (118 d|probe,
36 d|vec, 29 d|snippet) and 31 against 2 (the allow file).

### 5.1 Computed from c3b-dev2 (read-only, in memory)

- **d|probe:** c3b-dev2 `probes-bundle/answers.tsv` equals c3a-r/d's 171 rows key for key. It differs from `$REF` in
  118, exactly the 118 reference NOTEs (admit rows unchanged: admit-v13.tsv d38bb7a8 is the 3a header's sum). So
  0 STOP and 118 NOTE, with no move against 3a.
- **d|b1probe:** `probes-b1/answers.tsv` equals c3a-r/d's 86 rows. The probes-b1.txt readings (lines after the folder
  line) equal c3a-r/d's: 85 MATCH, plus `ff2-arrow-destructured undefined 5 DIFF`. That probe is read against `$REF`
  (`undefined` = `undefined`), giving INFO. blockargs reads MATCH against the manifest, giving INFO. Result: 0 STOP,
  INFO only.
- **d|snippet** (82 keys): `c3a-dev3`'s raw sums equal c3a-r/d's rows for all 82, which validates the method. With
  c3b-dev2's outputs:
  - **29** keys move against `$REF` and equal c3a-r (3a-01..05, 07, 08, 11, 12, 13, 15..18, 24, 25, 27, 32..34, 37,
    42..47, 51, s12-blockargs). Each matches one of admit-v13.tsv's 29 `exact:` rows (L2304-L2332), giving 29
    reference NOTEs and no prev line. 3a-24 and 3a-37 (RangeError) are equal, so there is no drift on paper.
  - **4** keys move against both `$REF` and c3a-r (the 3a answer equals the reference for these). None is admitted,
    so each gives a STOP ref (L879) and a STOP prev (prev_judge with ref_ok False, L1017-L1018). That makes **8 STOP
    rows**:

    | key | ref = prev (c3a-r/d) | predicted now | output |
    |---|---|---|---|
    | d\|snippet\|3b-02-eval-call-under-with-this | sha256:10d7ff0d… (`false:undefined`) | sha256:afa2b6db1f4f7eb817e0321b1d241898f8e33c35c3a2b9dad86612b605da27d7 | `true:fn`, exit 0 |
    | d\|snippet\|3b-08-eval-declares-undefined | sha256:26bc4aa6… (`undefined`) | sha256:01e90b26992ad93b07f1d5233f1c13eab438f0f5ffcf747eff423731bf1271da | `number`, exit 0 |
    | d\|snippet\|3b-14-arrow-eval-arguments-captured-with | sha256:80ab6190… (`object`) | sha256:0d996fd7bd37861dc65c1209e26363f9a053cecf771f383c435a629b5a26afc0 | `number`, exit 0 |
    | d\|snippet\|3b-17-bridge-only-alias-global-eval | sha256:f976bca2… (`function:2`) | sha256:a7787e43c40ca9fdd45c644aff71e1c11982bcdea9b99d662153cc494fc0aa0b (normalised; see 5.3) | `Uncaught TypeError: undefined is not a function` + stack, `# exit=1` (126a) |

    The three designed sums equal rb8/allow-prev-3b.tsv's CONDITIONAL rows byte for byte.
  - 3b-10 (`6:function:true:function:function`) and c3b3-09 (`2:2:1`) are unmoved: equal to c3a-r and `$REF`.
  - The other 47 keys are unmoved.
- **d|vec** (111377): not covered by any development or diag run. Unmoved is a paper prediction (rb8 predictions 4.4.1,
  remake 2.4/3.5 [inference]). Its 36 reference NOTEs carry over. Any d|vec move would be a stop outside the
  prediction.

### 5.2 Step d count

`d stop=8 note=183 rows=111716 rc=10`:
- note = 118 probe + 36 vec + 29 snippet, all against the reference; none against 3a.
- 3a's 31 allow rows have no counterpart: 0 rows are filed, and none is needed, because every 3a-moved row stays at
  its 3a answer.
- The 8 STOP rows are exactly 3b-02, 3b-08, 3b-14 and 3b-17, each against ref and prev.
- This equals the brief's prediction and C2/C3's 6+2.

### 5.3 For the executor: how 3b-17's row is compared with c3b-dev2

c3b-dev2's 3b-17 output holds the build tree's path, `/home/user/js-sjl155-build/dev-c3b-dev2/...`, in two stack
lines. At gated step d the path is `<BUILD>/c3b-d/...`, and check-step normalises it to `<TREE>`. So the STOP line's
`now=` sum can never equal the dev file's raw sum (the dev file's raw sum is fb30a647…, which is not the row). The check that "3b-17's answer is
c3b-dev2's" is:
- `now=sha256:a7787e43c40ca9fdd45c644aff71e1c11982bcdea9b99d662153cc494fc0aa0b`, or equivalently
- `c3b-g/d/snippets/3b-17-bridge-only-alias-global-eval.out.txt` equals c3b-dev2's file after `dev-c3b-dev2` ->
  `c3b-d` (devcmp's substitution (1)).

The other three rows have no path, so their sums are the dev raw sums. A different 3b-17 text, such as other frames,
a different line number or another exit, is a predicted row with a different answer: a stop (Q-155-94).

## 6. Steps e-eval-neg, e-annexb-neg, e-class-neg (not taken in RB-10: d's stop closes the stage)

- **Key form:** `e|<path>|<variant>`, status only (L396-L399). A message-only move is INFO (L883-L884); there is no
  admit row for e.
- c3a-r's rows equal `$REF`'s (cmp-equal for all three): 694, 2102 (1999 passed, 99 skipped, 4 failed) and 5924.
- **e-eval-neg L397/L398** (`direct/global-env-rec-with.js`, both passed): the shape is `eval` under `with` with no
  `eval` on the object, a plan built and eval code naming no `arguments`. c3b-dev2 has the same shapes as c3a-dev3:
  3a-22-with-eval, 3b-13 and 3b-16 are EQUAL. Predicted passed.
- **e-annexb-neg's 16 lost-3b rows** (`existing-block-fn-update`, direct global, L775/776 … L1055/1056, all passed at
  c3a-r): their shape (c3b3-01, c3b3-04) is EQUAL at c3b-dev2 to c3a-dev3 (`function:2:2`, `2:2`). Predicted passed.
  A recurrence would read `e-annexb-neg stop=32`, outside the prediction.
- **Predicted:** `e-eval-neg stop=0 note=0 rows=694`, `e-annexb-neg stop=0 note=0 rows=2102`,
  `e-class-neg stop=0 note=0 rows=5924`. Allow rows: none.

## 7. Allow file and commit-id.txt to file

- `b1/c3b-g/allow-prev.txt` is a byte copy of `rb8/allow-prev-3b.tsv`, which must read bf149aa4 after the copy. It has
  0 data rows; the three CONDITIONAL rows stay `#` lines. 98a: no 3b move is admitted against `$REF`, so no row could
  be used (prev_judge consults the file only when ref_ok, L1009-L1016). Corrections 1-4 and 126a leave the file
  unchanged. It must be listed in the first cont batch, before c3b-a. No row may be added after a run is seen.
- `b1/c3b-g/commit-id.txt` is a byte copy of `b1/c3b/commit-id-o3b-r2.txt` (must read c780f42c), listed in the same
  batch.
- Do not use `b1/c3b/commit-id.txt` (aa899686), which names o3b 6c3c48ac.

## 8. Moves outside the prediction (each a stop under (xxxii)/(xxxiii); none is predicted on paper)

- a|K or b|unclassified K: an `InvalidOperationException` refusal (section 2).
- b|test: a part D failure.
- c: any STOP other than 90a's timing-only fail-then-pass, or both takings failing.
- d|vec or d|probe: any move.
- d|b1probe: a DIFF, or an ff2 move against `$REF`.
- d|snippet:
  - any of the 29 (a 3a-24/3a-37 drift goes to Q-155-89);
  - 3b-10 or c3b3-09;
  - any other snippet;
  - one of the four at an answer other than 5.1's.
- e: any status move (not taken here).
- Any warning against `$REF`'s same step (92a; check-step `warnings`). c3b-compile-2 had 0 warnings.

## 9. Departures of this paper check

- One read-only comparison used a process substitution (`diff <(tail -n +2 …) <(tail -n +2 …)`) of the two
  probes-b1.txt files (result: equal). It wrote nothing. Recorded as a departure; no effect.
- `mkdir` of `b1/c3b-g`, as the task allows. Nothing else was written.

## 10. Owner question

None is needed before launch. Q-155-86 (rb8 amendment section 9, L443, with the correction texts) is asked at the
step-d stop, carrying 3b-02 `true:fn`, 3b-08 `number`, 3b-14 `number` and 3b-17's TypeError exit 1 by name. The next
new number stays Q-155-94.
