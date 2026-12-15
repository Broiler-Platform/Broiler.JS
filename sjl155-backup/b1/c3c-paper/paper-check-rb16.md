# RB-16 paper check: commit 3c gated steps on o3c (d34e5279) under 134a, (xlv) key-form check

Written 2026-12-15 by the paper checker (ruling (xlv)). The first `date -u` taken in this check read 2026-12-15T19:23:38Z
(taken after the reads had begun; no earlier stamp was taken), and this file was written at 2026-12-15T19:25:57Z (`date -u`
in the same shell call as the write). Paper only: nothing was built, run, launched, committed, fetched or pushed; no v13
script, dotnet or node was called; config-v13.sh was neither read nor sourced (its sum was checked only, inside the v13
list). Git was read-only (`GIT_OPTIONAL_LOCKS=0`: rev-parse, rev-list --parents, cat-file, show, diff --quiet/--name-only/
--name-status/--stat, git grep, ls-tree, merge-base --is-ancestor, branch --contains, status --porcelain --ignored, bundle
list-heads). The only writes are the folder `b1/c3c-paper` and this file. `b1/c3c-g` (and `b1/c3c-r`) are absent, as
checked just before the write.

**RESULT: stop_needed = false.** On paper every key that moves at o3c against `$REF` or against `b1/c3b-r` is covered:
against `$REF` by an admit-v13.tsv (fec84c53) row, against 3b by one of the two allow rows. No predicted move lacks a row.
The brief's predictions (rb16_facts) hold as written. The one open point is the one already recorded: the vector
`ff4/0002`'s new answer is printed only by step d; it is now pinned down further by the vector runner's own code
(section 3.4), so the allow row is in the exact form step d will print **if** 3c's engine answers "2,1" for that
vector (as it does for the identical-source probe V010 at c3c-dev1). If it does not, step d stops (Q-155-102 route,
section 9). Filing, folder name, commit-id.txt, commit-candidate arguments, the docs hop and the label map all check on
paper (sections 2, 6, 7).

## 0. Inputs read (sums verified at this check)

- Records `common-rules-1118-reconstructed.md` 0538798d (1128 lines): 90a L927, 98a L940, 99a L941, 105a L975, 129a
  L1106, 130a L1111, 131a L1119, (lxxiv) L1124, 134a L1125, 135a L1126, RB-15 record L1127, (lxxv) L1128 (read
  verbatim). Note: rb16_facts' "records 601126b6" is the pre-(lxxv) sum; the current file is 0538798d (as the brief says).
- `sjl-rest2/plan.md` 7736b01e; `b1/notes/plan.md` f3f05443; running-stages.txt c8d92fdb ('none 2026-12-15T19:11:31Z').
- `s155/rb15-wf-output.md` 5a66ab2a, its `result.verify.rb16_facts` read in full; `b1/notes/RB-15-report.md` f2292dd2;
  `b1/notes/RB-15-actions.log` 83771281 (104 lines).
- `rb14/design-3c.md` a7e2a1fa: sections 6 (L517-542), 8 (L645-655), 9 (L657-675), 10 (L677-687), 12's Q-155-101 (L795-814).
- RB-11 model: `b1/notes/RB-11-report.md` 51c222e2, `s155/rb11-wf-output.md` 8c0abfac, `b1/c3b-r-paper/paper-check-rb11.md`,
  RB-11-actions.log L45-46 (commit-candidate's exact text, `--no-backup` route); RB-10-report.md 6e29ac21.
- RB-15 records under `b1/c3c`: commit-id-o3c.txt b156f034, message-3c.txt 7d248740, paths.txt 3e81cf4e, deleted.txt
  e3b0c442 (empty), keyform-o3c.md a20f86ca, q-155-101-draft.md 15b14399, pathguard-o3c.txt, greps-o3c.txt,
  msgcheck-o3c.txt (rc=0), diag-1-reading.md; `b1/dev/c3c-dev1-devcheck.txt` 736cb8fc (Result: CLEAN, build warnings 0),
  `b1/dev/c3c-dev1-devcmp-c3b-dev2.txt` 8189e2df.
- v13 list `v13/scripts-sha256-v13.txt` = c67f0b3d (= B1_LIST_SHA256), 26 entries, `sha256sum -c` all OK. Against the
  list RB-11 used (91cb181a, `v13/work/fix9-close/list-91cb181a.txt`): check-step-v13.py 5b17a0b7, run-step-v13.sh
  128f03b2, commit-candidate-v13.sh 374d92a7 and config-v13.sh b80deee2 are unchanged; lib-v13.sh is now e8e4b48b (fix
  10: DOCS_HOP_ONE_IDS) and admit-v13.tsv fec84c53. check-step was read in full; run-step in full; commit-candidate in full;
  lib L1-30, L100-140, L180-347.
- admit-v13.tsv fec84c53: row kinds a 716, b 705, d 198, partc-row 706; no c and no e row. L2148 `d d|vec|semantics/scopes/ff4/0002
  glob:classified-divergence|* glob:match (divergence no longer holds)|*`; L2258 `d d|probe|V010-FF4 * exact:"2,1"`.
- Cont list `b1/scripts/scripts-sha256-cont.txt` 452f1811, 1632 entries. Listed at their current sums: b1/c3c/
  commit-id-o3c.txt (L1751), message-3c.txt (L1730), paths.txt (L1728), deleted.txt (L1729), q-155-101-draft.md (L1738),
  keyform-o3c.md/txt (L1736-1737), rb14/allow-prev-3c.draft.tsv aaad611f (L1413), b1/c3b-r/commit-id.txt c780f42c
  (L1236), b1/c3b-r/label-map.txt ec12c563 and .sha256 (L1241-1242), trailers.txt 46abfaae (L268), b1probe-ref-2026-12-12.tsv
  adc48e87 (L116). Not listed yet (first batch): RB-15-actions.log 83771281, RB-15-report.md f2292dd2, no b1/c3c-g path,
  no c3c-paper path.
- `$REF` MANIFEST.sha256 93158930, `sha256sum -c` silent (OK); each `$REF/<step>/hashes.txt` and each
  `b1/c3b-r/<step>/hashes.txt` checks (no output); archive.txt: `$REF` 783e5759, c3b-r 541ebb42 for all seven;
  `b1/c3b-r/label-map.sha256` checks.
- State: worktree /home/user/js-sjl155 on sjl-15-5 = HEAD = R3 f711a2b0, `status --porcelain --ignored` 0 lines;
  o3c d34e5279 tree d28b01d06aba7a8d4b50a0251f81e4eda8b4493a, parents exactly R3 (rev-list --parents), R3 an ancestor,
  0 branches contain it; R3's single parent 541ebb42 (3b). gated.txt 'none 2026-12-15T18:49:44Z'. launch-events.log 275
  lines: no `c3c-g` string at all; the only c3c start line is `dev-c3c-dev1` (out=b1/dev/c3c-dev1); c3c-compile-1 and
  c3c-diag-1 have gate lines only. No `$LOGS/c3c-<step>.launcher.txt` for any gated step label; /home/user/js-sjl155-build
  holds nothing. Bundle b1/bundle/sjl-15-5.bundle 3c1a6966, list-heads `f711a2b0 refs/heads/sjl-15-5`.

## 1. Common judgement (check-step-v13.py, run-step-v13.sh)

- run-step builds check-step's arguments at L492-504: `--ref $REF/<step> --prev <A3_PREV>/<label-map row> --admit $ADMIT
  --allow $A3_ALLOW --prev-rule $PREV_RULE (admitted-and-predicted) --b1probe-rule manifest --snippets-rule dev-and-d`
  and `--norm <OUT>/<TREE>/<BUILD>/<SUITE>`, plus step c's STEPC_ARGS (L471-482) and step d's B1REF_ARGS (L97-109).
- Reference loop check-step L864-884: a move is a NOTE when `admitted()` (L565-571; pair_ok L548-562, cell_ok
  L538-545) finds an admit row of the step's kind whose key glob and answer pair match; else a STOP; ref_ok set.
- Previous loop L976-990 -> prev_judge L1000-1018: under admitted-and-predicted a move is a NOTE only if ref_ok and
  `allow[(step, key, prev, now)]` exists (exact strings as rows.tsv writes them, esc() L142-143); else a STOP.
- Allow rows of the step that no move used: INFO only (L991-994; `st == step`). Both allow rows are step `d`.
- Allow file form (load_allow L574-602; allow-check L1066-1073): 5 fields, step in STEP_LABELS (L102), key of that
  step's kind, prev != now, non-empty design reference, (step, key, prev) once; `#` lines skipped.
- A build warning the reference's step lacks stops the step (run-step L558-569; check-step warnings L1089-1118). Every
  `$REF/<step>/build-warnings.txt` and c3b-r's are empty; c3c-compile-1 and c3c-dev1 built with 0 warnings. Predicted:
  `WARNINGS <step> now=0 ref=0 new=0 gone=0 rc=0` at all seven.

## 2. Key forms per step and the moves decided on paper

Baselines: c3b-r's SUMMARY lines are a `stop=0 note=1374 rows=213926`, b `stop=0 note=700 rows=107196` (tests.rc all
four rc=0), c `stop=0 note=0 rows=7552`, d `stop=0 note=191 rows=111716`, e-eval-neg `694`, e-annexb-neg `2102`,
e-class-neg `5924`, each `stop=0 note=0` for e; c3b-r/c and the three e rows.tsv are cmp-equal to `$REF`'s.

| Step | Key forms judged (check-step) | vs `$REF` (rows needing a row) | vs `b1/c3b-r` | Predicted SUMMARY |
|---|---|---|---|---|
| a | `a\|P\|<id>\|<variant>`, `a\|K\|<id>\|<variant>`; answer `outcome\|type\|message` (L370-375) | the 1374 NOTEs of 3b (699 P + 675 K), admit `a` rows; no new | none (design 9: no accepted->crashed; risk 2 only) | `SUMMARY a stop=0 note=1374 rows=213926 rc=0` |
| b | `b\|dump\|<id>\|<variant>` (slot 1), `b\|test\|<project>\|<test>` (outcome multiset, L253-267), part D (L934-939), `b\|partc\|<entry>\|<id>\|<variant>` (L489-515), `b\|unclassified\|<entry>\|<id>\|<variant>` (L940-974; classify-prev rows go through prev_judge, L971-974) | 698 dump NOTEs + 2 `b\|unclassified\|K\|J000072\|sloppy`, `...J001979\|sloppy` (admit-v13.tsv:2135, :2137; c3b-r/b check-step L705-706); partc 699 P/dump + 673 K classified moves held to partc-row lines | none: a equal to 3b gives classify-prev/-prev-k header-only (as c3b-r: unclassified.tsv 1 line each) | `SUMMARY b stop=0 note=700 rows=107196 rc=0`, tests.rc all rc=0 |
| c | `c\|<project>\|<test>` (L386-387); answer sorted outcome list; c rows not in any admit row | none (7552 all `['Passed']` at `$REF` and 3b) | none (prev = c3b-r/c by label map `c c`) | `SUMMARY c stop=0 note=0 rows=7552 rc=0` |
| d | `d\|vec\|<id>` = `verdict\|rendered` (vectors_rows L285-310, L307); `d\|probe\|<id>` (answers_rows L270-282); `d\|b1probe\|<id>` (skipped in both loops, read from probes-b1.txt, L885-933); `d\|snippet\|<name>` = sha256 of normalised output (L392-394) | 3b's 187 (118 probe + 36 vec + 33 snippet: 29 by 125a's rows + 4 by 129a's L2333-2336) + **V010-FF4** (admit L2258) + **ff4/0002** (admit L2148) = 189 | **V010-FF4** (allow row 1), **ff4/0002** (allow row 2); nothing else | `SUMMARY d stop=0 note=191 rows=111716 rc=0` |
| e-eval-neg | `e\|<path>\|<variant>`, status only (L328-354); message-only move INFO (L883-884); no `e` admit row, so any status move STOPs on both sides | none | none | `SUMMARY e-eval-neg stop=0 note=0 rows=694 rc=0` |
| e-annexb-neg | as above (rows: 1999 passed, 4 failed, 99 skipped at `$REF` and 3b) | none | none | `SUMMARY e-annexb-neg stop=0 note=0 rows=2102 rc=0` |
| e-class-neg | as above (5144 passed, 33 failed, 747 skipped) | none | none | `SUMMARY e-class-neg stop=0 note=0 rows=5924 rc=0` |

d's count: ref NOTEs 119 probe + 37 vec + 33 snippet = 189; prev NOTEs 2; 189 + 2 = 191. INFO: 96 b1probe lines as at
3b (85 `MATCH (read ...)`, 1 ff2-arrow-destructured `read against the reference (105a)`, 10 `ref=` moves recorded;
c3b-r/d has 0 `prev=` b1probe INFO and 0 STOP), no `allow row ... not used` INFO (both rows used). check-stops.tsv empty.
rows 111716 = 111377 vec + 171 probe + 86 b1probe + 82 snippet (c3b-r/d/rows.tsv by prefix).

## 3. Step d's evidence on paper

### 3.1 Probes (171) and B-1 probes (86)
`diff b1/c3b-r/d/probes-bundle/answers.tsv b1/dev/c3c-dev1/probes-bundle/answers.tsv`: exactly one line, L128
`V010-FF4 "2,2"` -> `"2,1"`. `probes-b1/answers.tsv`: identical; `probes-b1.txt` differs only in its line-1 folder
comment. c3c-dev1-devcheck: 85 MATCH, 0 DIFF, ff2-arrow-destructured EQUAL to the reference (105a list
b1probe-ref-2026-12-12.tsv L10 `ff2-arrow-destructured 1 * reference`; blockargs-arrow-non-simple-after `3a * manifest`,
MATCH `function|fn`). So: one probe move, V010, admitted by L2258 and allowed by row 1; b1probes unmoved.

### 3.2 Snippets (82)
c3c-dev1 ran the same set (`B1_DEV_SNIPPETS=b1/inputs/snippets-d-82`, the `B1_SNIPPETS` of c3b-r/d). Recomputing
check-step's answer for each c3c-dev1 output (the build path `/home/user/js-sjl155-build/dev-c3c-dev1` replaced by
`<TREE>`, as run-step's Norm does for `$BUILD/c3c-d`): **82 of 82 equal** to `b1/c3b-r/d/rows.tsv`'s `d|snippet` answers
(including the 4 path-bearing outputs). No snippet move vs 3b; vs `$REF` the 33 admitted ones as at 3b.

### 3.3 Vectors (111377)
Not run by any development check. Design 9 (scan) predicts only `ff4/0002` (FPEV) moves; `ff4/0001` (`match|value:
str:"outer"`), `ff4/0003` (`match|value: f64:0x3FF0000000000000`) and `ff4/0004` (`match|value: f64:0x4008000000000000`)
unmoved. `ff4/0002`'s script (o3c `conformance/vectors/semantics/scopes.vectors` L20-28) is byte-for-byte V010's source
without `__reached = true;`: `function f(a, b = function () { return a; }) { var a = 2; return a + ',' + b(); } f(1)`,
`out: value: str:"2,1"`, `class: divergence`, with a `divergence.broiler-js` field (row FF4).

### 3.4 (xlv) key-form check against the candidate (allow file, both rows)
Byte comparisons (python3 -I -B, read-only):
- Row 1: key == c3b-r/d/rows.tsv L213 field 1; previous `"2,2"` == L213 field 2 (== `$REF/d/rows.tsv` L213); new `"2,1"` ==
  c3c-dev1's printed answer (probes-bundle/answers.tsv L128) == admit L2258 `exact:"2,1"`.
- Row 2: key == L38172 field 1; previous `classified-divergence|value: str:"2,2"` == L38172 field 2 (== `$REF` L38172);
  new == `"match (divergence no longer holds)|" + <expected column of c3b-r/d/engine-vectors.tsv L37833>`
  (`value: str:"2,1"`): **true**. Admit L2148's globs match both sides (fnmatchcase).
- The form check-step prints for a classified divergence that no longer holds: the vector answer is
  `verdict|rendered` (check-step L307). The runner (o3c `Broiler.ECMAScript.Conformance/VectorRun.cs`): `Compare`
  (L107-120) gives Match only when an expected alternative equals `Normalise(rendered)`; `DivergenceNoLongerHolds`
  (L56-57) is `Verdict == Match && Vector["divergence." + engine] is not null`, and L178-180 append
  ` (divergence no longer holds)` to `match`. ff4/0002 carries `divergence.broiler-js`, so a "2,1" answer prints
  verdict `match (divergence no longer holds)`. Precedent: c3a-r/d/rows.tsv L38178 `d|vec|semantics/scopes/ff5/0004
  match (divergence no longer holds)|value: f64:0x3FF0000000000000` with c3a-r/allow-prev.txt row 2 in the same form
  (prev `classified-divergence|value: f64:0x4000000000000000`). In c3b-r's engine-vectors.tsv all 286
  `match (divergence no longer holds)` rows have rendered byte-equal to expected.
- Open (unchanged, the stage's): the rendered string itself is printed only by step d; the str renderer that printed
  `value: str:"2,2"` prints `value: str:"2,1"` for "2,1". A different answer (other value, `difference`, a fault) is a
  STOP at d on both sides (no allow row; the owner's, (xxxii)/(xxxiii), 98a).
- Escaping: no backslash, tab or newline in either row's fields, so esc() leaves them as written.

**Allow file to file:** `grep -v '^#' rb14/allow-prev-3c.draft.tsv` = 2 lines, 395 bytes, sha256
`fc2d22403befc40b7d74441ebe4a16cd3b459551ffd7a05f725c5b5f4d5594dc`; 5 fields each, step `d`, keys `d|`, prev != now,
design references present, distinct (step, key, prev). Same form as b1/c3a-r/allow-prev.txt (71e25913, 32 rows) and
b1/c3b-r/allow-prev.txt (85aa484b, 4 rows): no comment line, LF ends. allow-check is predicted to print
`ALLOW OK <abs>/b1/c3c-g/allow-prev.txt rows=2 sha256=fc2d2240...`.

## 4. Steps a, b, c and e

- a: deterministic compile/parse at the object; K entries compile 3c's code. Design 9's scan (MOV 115 files compiled
  strict, composition at 1 file never called; step a compiles only; no compiler-side strict-only error for a
  library-accepted input) predicts 0 moves vs 3b; the 1374 NOTEs are admit `a` rows unchanged since 3b. A lowering crash
  (risk 2) would be a STOP on both sides with no row.
- b: same; part C's classify-ref(-k) equal to 3b's if a is; classify-prev(-k) header-only; the 2 `b|unclassified|K|...`
  NOTEs stay (admit :2135, :2137). Part D: the FF test classes passed at 3b; design 9 names ClassFieldInitializerEvalSuperTests
  L52/L61 (unchanged answers).
- c: design 9 / 3.1 Reach: no C# test observes a 3c correction; the timing test is section 5 below.
- e: design 9 scan: FPEV/APEV/MOV/PDIR/NSXA 0 in e-eval-neg; composition empty in e-eval-neg (192 parameter-expression
  files) and e-annexb-neg (8); e-class-neg 26 MOV files, none strictness-observable; kinds value-identical. No `e` admit
  row: any status move would STOP (L879, L1017). Predicted equal row for row to 3b (and to `$REF`).

## 5. Step c: no 90a leniency from 3c (design 6, code)

- `STEPC_90A_COMMITS=1 1a 1b 1c 2 3a 3b` as printed by run-step into env.txt (L67) of b1/c3b-r/c/env.txt and of
  b1/dev/c3c-dev1/env.txt (taken under c67f0b3d; config-v13.sh b80deee2 unchanged since): 3c is outside (spec-v13 L586,
  L592-593; 90a L927 "3c and later keep the 35c/73a stop").
- run-step L584-624: a c stop runs `stepc-class` (check-step L1032-1042), the same-binary rerun into `b1/c3c-g/c-35c`
  (rerun_tests L522-532, timing L592), `check c-35c --rerun-keys-only --overlay-base` (L596), then lib `stepc_decide`
  (L250-258): timing-only + rerun clean + id 3c -> `stop-outside-90a` -> `STEPC fail-then-pass first=<ratio> (<wide>/<base>)
  rerun=passed (<dur>) outside 90a's scope (commit 3c): the 35c/73a stop`, c/STEPC.txt `stop`, finish 10; timing-only +
  rerun failing -> `STEPC both-failed ...`, finish 10; other -> `stop-other`, finish 10; incomplete rerun -> finish 6.
- commit-candidate L95-100 takes `c -> c-35c` only with `fail-then-pass-90a c -> c-35c` in c/STEPC.txt, which run-step
  writes only for `continue-90a` (L602-611): unreachable at 3c. So any c stop ends the stage: fill
  `b1/c3c/q-155-101-draft.md` (15b14399) into `b1/c3c-g/q-155-101-filled.md` from c/check-step.txt (STEPC line),
  c/timing.txt (`times wide=... wideMs=... baselineMs=... ratio=...`), c-35c/check-step.txt and c-35c/timing.txt
  (`timing ... outcome=... duration=...`), and stop (no d). The draft's trigger conditions, placeholders and options
  match design 12 L795-814 and the code above.
- Expected `STEPC` placeholders: `<ratio>`, `<wide>`, `<base>` from the STEPC line's `first=` (run-step L597); `<duration>`
  from c-35c/timing.txt (L598-599); both-failed: `<ratio2>`, `<wide2>`, `<base2>` from c-35c/timing.txt's `times` line (L615).

## 6. Set-up checks for b1/c3c-g

| Check | Code | Finding | Holds |
|---|---|---|---|
| Folder name and the `out=` prefix | run-step L165-167: `first` = the first launch-events `start` line with a field beginning `out=$CD/`, CD = dirname(OUT); confine (lib L104-115; run-step L28; launch L74) | OUT = `$S/b1/c3c-g/<step>` (absolute, under `$S/b1`, no symlink); `out=$S/b1/c3c-g/` matches no existing line (0 lines hold `c3c-g`); the trailing `/` keeps `c3c-g-...`/`c3c-paper` and `b1/c3c/` apart; c3c-compile-1/diag-1 wrote no start line. So `first` is c3c-a's own start line, and launch's `cont_record` (launch L87) just before it records the batch that must list allow-prev.txt. The name is accepted; no other form needed. | yes |
| Labels | launch L75 regex; run-step L59-60 (dotnet_tmp), L180 (`$BUILD/<label>` absent) | `c3c-a`, `c3c-b`, `c3c-c`, `c3c-d`, `c3c-e-eval-neg`, `c3c-e-annexb-neg`, `c3c-e-class-neg`: valid, unused (no such launcher.txt, no start/exit line), build root empty | yes |
| 35c siblings | run-step L42-43; launch L80-81 | `b1/c3c-g/c-35c` absent | yes |
| commit-id.txt | run-step L75-91; commit-candidate L70-73 | byte copy of b1/c3c/commit-id-o3c.txt b156f034: `cat -A` = `3c^Id34e52793775c712051de3f35d6d5c58d8543108$`, one line, NF==2; field 2 = the launched commit; CID = FID = 3c; 3c not in NOT_MADE_IDS (1b 1c); 3c in B1REF_COMMIT_ORDER (`1 1a 1b 1c 2 3a 3b 3c 3d 3e 3f 3g`, as c3c-dev1-devcheck's header prints it); B1_COMMIT_ID=3c equal. HASHCHECK needs the new path in the first batch (same bytes b156f034). Not b1/c3c's any other file. | at listing |
| A3_PREV b1/c3b-r | run-step L118-143, L145-159 | PREVC 541ebb42 from c3b-r/commit-id.txt c780f42c (listed L1236); label map a a / b b / c c / d d / e-* e-* (ec12c563, .sha256 checks, listed L1241-1242); every c3b-r and `$REF` step folder: archive.txt names its commit, hashes.txt checks. Use the absolute form, the same string at all seven steps (commit-candidate L86); A3_PREV_LABEL and A3_A_LABEL unset. | yes |
| Docs hop R3 | run-step L132-135; lib docs_hops L290-326, DOCS_HOP_ONE_IDS="3c" L289 | parent R3 f711a2b0 -> 541ebb42: one first-parent hop, 2 parents total (not a merge); `git diff --quiet 541ebb42 f711a2b0 -- . ':(exclude)docs'` true (changes: docs/evidence/sjl-15-001/README.md, docs/public-api.md); unchanged: the parse-corpus tool folder, sjl-15-001/probes, corrections, inputs/closure-suites.txt, Broiler.ECMAScript/docs/frontend/stages.tsv; fix 10's dry record v13/work/fix10-dry/docs-hops-r3-3c.txt b396205b: `hop f711a2b0... docs-only (parent 541ebb42...)`, `docs_hops rc=0`. env.txt will carry `docs-only hop f711a2b0... docs-only (parent 541ebb42...)`. | yes |
| A3_ALLOW | run-step L57, L161-169 | absolute path `$S/b1/c3c-g/allow-prev.txt`; HASHCHECK + allow-check + listed_by(first launch). Must be exported at **all seven** steps (commit-candidate L87-88 refuses a mix of a sum and `none`), and never edited afterwards (L103-106). | at listing |
| Step d inputs | run-step L97-109, L414-421, L444-450, L483-486 | B1_PROBES `b1/inputs/b1probes-86`, B1_SNIPPETS `b1/inputs/snippets-d-82` as at c3b-r/d (env.txt); 105a list adc48e87 listed L116 | yes |
| Step c inputs | run-step L471-482 | STEPC_ADMIT list (93a) present and passed with `--commit-id 3c`; its admission names another commit, so at 3c it admits nothing (check-step stepc_reading L712-720) | yes |
| B1_LIST_SHA256 | run-step L36-37; commit-candidate L84 | c67f0b3d; exported in every shell call that runs a v13 script | yes |

## 7. commit-candidate for o3c, label map, bundle

- Arguments (RB-11's form, L45 of RB-11-actions.log, originals passed, `--no-backup`, no copies needed: msgcheck,
  pathguard and greps hash nothing they are given): `commit-candidate-v13.sh <abs>/b1/c3c-g
  d34e52793775c712051de3f35d6d5c58d8543108 f711a2b02da8036ccb28cb61110dc5f4b7db6e76 d28b01d06aba7a8d4b50a0251f81e4eda8b4493a
  <abs>/b1/c3c/message-3c.txt <abs>/b1/c3c/paths.txt <abs>/b1/c3c/deleted.txt --no-backup`.
- Its checks on paper: commit-id.txt names the candidate (L70-73); seven step folders as in section 6 (L78-102); HEAD =
  R3 = `<parent40>` and the candidate's parent R3, one parent, tree d28b01d0 (L109-113: all read true now); the commit
  message cmp-equal to message-3c.txt (`git cat-file commit | sed '1,/^$/d' | cmp - message-3c.txt`: equal; L114-116);
  msgcheck rc=0 (msgcheck-o3c.txt: subject `SJL-15: `, two trailers last); on sjl-15-5, status clean (L118-119);
  pathguard R3..o3c `5 changed, 5 declared (incl. 0 deleted)` rc=0 and greps rc=0 (pathguard-o3c.txt, greps-o3c.txt;
  `git diff --name-only R3 o3c | cmp - paths.txt` equal; 0 deletions = deleted.txt empty); freeze_at (L125): 541ebb42..o3c
  touches none of the five frozen paths of c3b-r's record (decision-rule*.md x3, closure-suites.txt,
  test262-evidence.yml) and nothing under Broiler.ECMAScript/Broiler.ECMAScript.Frontend*; 3c is not in MERGE_BEFORE_IDS,
  so the 12-08 file is required, and it is present at 3b and untouched since.
- Label map (L133-136): with every step rc 0, `a\ta`, `b\tb`, `c\tc`, `d\td`, `e-eval-neg\te-eval-neg`,
  `e-annexb-neg\te-annexb-neg`, `e-class-neg\te-class-neg`: byte-equal to b1/c3b-r/label-map.txt (predicted sum
  ec12c563). `c -> c-35c` is not reachable at 3c (section 5).
- Then `git merge --ff-only o3c` (L138; the one allowed worktree move) and the bundle (L54-59: `bundle create
  <path>.new sjl-15-5`, `bundle verify`, `mv -f`, logged with its sum and head d34e5279): RB-7's form. Its own
  `.candidate-message` (L114-116) and `<bundle>.new` are the script's, as at RB-11. Backup by hand through
  backup-v13.sh (ls-remote first; a fast-forward from e77c9c87).

## 8. Executor points (procedural; none a stop)

1. File `b1/c3c-g/commit-id.txt` (byte copy, b156f034) and `b1/c3c-g/allow-prev.txt` (the two data rows, fc2d2240)
   and list both, with allow-check's output, this paper check and the first-batch items of (lxxv), in a cont batch
   recorded before c3c-a's launch.
2. Export the same A3_PREV string and A3_ALLOW at every one of the seven launches; B1_COMMIT_ID=3c; B1_PROBES and
   B1_SNIPPETS as at c3b-r.
3. Step d stops if `ff4/0002` prints any string other than `match (divergence no longer holds)|value: str:"2,1"`: that is
   a stop (Q-155-102, section 9), never an allow edit after the run is seen.
4. The pre-drafted Q-155-101's "History: 2 of 8 redo takings" stays right unless a step-c taking is added before it is
   asked; the filler re-counts from the STEPC lines then.

## 9. Owner question

None is needed before launch (stop_needed false). Q-155-101 stays held (contingent). Contingent skeleton, not asked,
for the one open point, numbered from Q-155-102:

> Q-155-102 (SJL-15.5, commit 3c, step d). 3c's step d stopped on one key only: vector semantics/scopes/ff4/0002 printed
> `<now>` where the filed allow row 2 (b1/c3c-g/allow-prev.txt, from draft aaad611f under 134a) names
> `match (divergence no longer holds)|value: str:"2,1"`. The move is admitted against the reference (admit-v13.tsv
> L2148) <or: not admitted>; V010-FF4 moved to "2,1" as allowed; nothing else moved. Under 98a an allow row is not
> added or changed after a run is seen. How should 3c proceed?
> Options: 1. "Retake with corrected row (Recommended)": file the printed string as row 2 in a new folder b1/c3c-r
> (129a's route), retake all seven steps (~2.9 h). 2. "Admit and record only": take the move as recorded for this commit.
> 3. "Hold 3c": diagnose first. Blocks: 3c's commit and everything after. Costs: option 1 one full retake; 2 none but a
> departure from 98a; 3 a diag budget (0 left) by the owner's grant.

## 10. Departures of this paper check (read-only; nothing written but this file and its folder)

- `2>&1` not into a pipe on four read-only listings (`ls` of the absent `b1/c3c-g`/`b1/c3c-r`, `ls c3b-r/c-35c`, `ls
  b1/c3c-paper`, `sha256sum` of `snippets-d-82/MANIFEST.sha256` (6810b6f8)); each only printed a line.
- Process substitution `<(true)` / `<(sed ...)` and redirections to `/dev/stdout` and `/proc/self/fd/1`, each inside a
  `| head -0` no-op of two read-only commands; they wrote nothing and decided nothing (the comparisons were redone by
  pipes and one python3 -I -B read).
- The tool harness saved four large outputs (three of the wf-output JSON, one of the RB-11 paper check) outside
  sjl-rest2; not a by-hand write.
- This file was written by one shell call (stamp above), then corrected by two in-place text edits of section 10 only
  (the editor tool; no sed -i); its final sum is the one returned.
- python3 -I -B was used five times, cwd `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2`, read-only (JSON reads,
  snippet sums, key-form bytes).
- Read-only git in /home/user/broiler.js (cat-file -t, rev-parse --git-common-dir) besides the worktree.
