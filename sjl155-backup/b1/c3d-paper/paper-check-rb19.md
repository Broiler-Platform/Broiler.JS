# RB-19 paper check (ruling (xlv)): commit 3d's seven gated steps on o3d, then the commit

Written 2026-12-16 (clock read 2026-12-16T07:12:32Z by date -u before writing). Paper only: no build, run, launch,
dotnet, node or v13 call; nothing written but this file (and its folder b1/c3d-paper). git reads with
GIT_OPTIONAL_LOCKS=0. config-v13.sh was not read (hashed only, by the v13 list's sha256sum -c).

## 0. Inputs read (sums at the read)

- v13 list `v13/scripts-sha256-v13.txt` 512ac15c (sha256sum -c of every entry OK; config-v13.sh b80deee2 listed).
  run-step-v13.sh b0fd9318, check-step-v13.py 5b17a0b7, commit-candidate-v13.sh c1c79aa3, lib-v13.sh 8c2c336f,
  launch-v13.sh a451d755, pathguard-v13.sh 0c2b9c36, spec-v13.md 4abc22d5, admit-v13.tsv fec84c53 (2336 lines).
- Records ba67472e (answers 90a, 98a, 99a, 105a, 129a-139a; rulings to (lxxxi)); rb18-wf-output.md 5f813f63
  (rb19_facts); RB-18-report.md ad701e22 (section 9); design-3d.md bc7601af (sections 6, 9, 10, 12, L864-883);
  RB-16b-report.md (section 4: commit-candidate's call form).
- Cont list b1/scripts/scripts-sha256-cont.txt bef890ab, 4565 entries.
- $REF: every step's hashes.txt checks; SUMMARYs a 213926, b 107196, c 7552, d 111716, e-eval-neg 694, e-annexb-neg
  2102, e-class-neg 5924 rows, all stop=0 note=0.
- b1/c3c-g: every step folder's hashes.txt checks (a, b, c, c-35c, d, e-eval-neg, e-annexb-neg, e-class-neg), each
  archive.txt `commit d34e5279...`; label-map.sha256 checks; label-map.txt c9f5ff20 (`c<TAB>c-35c`, the rest to
  themselves); commit-id.txt b156f034 `3c<TAB>d34e5279...`.

## 1. Verdict

**stop_needed: false.** Every predicted SUMMARY follows on paper from the code and from 3c's observed folders; every
move against $REF is the move 3c already made, each NOTE carried by an admit-v13.tsv row that 3c's check-step.txt
cites; against 3c (b1/c3c-g through its label map) no row moves, so no admit or allow row is needed and A3_ALLOW unset
is accepted. Step c's stop behaviour for 3d is confirmed in the code (no 90a, no owner route). No owner question is
drafted; Q-155-107 stays unused.

## 2. Previous-commit resolution (A3_PREV = b1/c3c-g)

- run-step L56-59: A3_PREV absolute (or relative to $S) realpath'd, must be a folder under $S.
- L123 PARENT = `o3d^` = d34e5279 (read: `rev-list --parents -n1 34e40da4` gives one parent, d34e5279).
- L131-135: PREVC from b1/c3c-g/commit-id.txt (HASHCHECK must be OK: listed b156f034 = file now) = d34e5279.
- L136 `docs_hops REPO PARENT PREVC 3d`: lib L300 `if [ "$c" != "$to" ]` is false (parent == previous commit), the
  while loop L305 does not run, rc 0 with no output. So 3d needs no docs hop, DOCS_HOP_IDS / DOCS_HOP_ONE_IDS="3c"
  (lib L290) are never consulted, and env.txt gets no `docs-only` line.
- L140-142: label-map.txt and label-map.sha256 present; `sha256sum -c` OK; label-map.txt HASHCHECK (listed c9f5ff20 =
  file now).
- L143: A3_PREV_LABEL, if set at step c, must equal MAPLAB c = `c-35c`; L144 A3_A_LABEL, if set, must be `a`. Unset (as
  3c's env.txt shows) passes.
- **Step c's previous folder**: L149-156 `step_prev_dir c` -> MAPLAB c (L121, awk on label-map.txt) = `c-35c` ->
  `b1/c3c-g/c-35c`. L159 verify_folder: c-35c/archive.txt names d34e5279 (seal35 L513 copied it) and its hashes.txt
  checks (read: OK). L499 check() passes `--prev b1/c3c-g/c-35c`; check-step L847 load_rows reads c-35c/rows.tsv
  (94df923a, 7552 lines) against its hashes.txt (L427-439). That rows.tsv is the overlay (run-step L597-600;
  check-step L778-782): 3c's population with the rerun's timing row; it is **cmp-equal to $REF/c/rows.tsv** (read).
  Nothing refuses or stops: this is the label-map form the code reads. Precedent: b1/c3b-r/c/check-step.txt L2 reads
  `prev=.../b1/c3a-r/c-35c` through c3a-r's map (c -> c-35c), SUMMARY c stop=0 rows=7552.
- Every other step: MAPLAB <step> = <step> -> b1/c3c-g/<step>; step b also verify_folders b1/c3c-g/a (L160-162) and
  run_b's classify-prev reads b1/c3c-g/a and b (L367-371) with records_root at PREVC o3c.
- 3c's steps a, b, c were taken under list c67f0b3d (c3c-g/c/env.txt); run-step does not check a previous folder's
  list (verify_folder L117-120 reads only archive.txt and hashes.txt), so this is no refusal.

## 3. Key forms judged and the predicted moves, per step (A3_ALLOW unset, list 512ac15c)

Common to every step: the freeze (run-step L79-81, lib freeze_at) at o3d with id 3d; the commit id (L84-95); build
warnings against $REF/<step> (L566-573, check-step L1076-1118, WARNSTOP keyed by the line with (line,col) removed);
step a and b the manifest digest (L197-201). Against $REF every key is `admitted()` or STOP (check-step L864-880);
against b1/c3c-g every moved key goes to prev_judge (L976-990, L1000-1018) under PREV_RULE admitted-and-predicted with
an empty allow map (L574-581: `--allow -` gives {}), so **any** previous-commit move is a STOP ("no allow-file row
names it").

Freeze on paper at o3d (read): the five frozen blobs at o3d are 0ea0ace2, e97aa70b, 8a8cf6c7, fc382297, ba2023f7, as
commit-candidate recorded at o3c (b1/c3c-g/commit-candidate.txt); `git diff --quiet 159fd811 o3d --
'Broiler.ECMAScript/Broiler.ECMAScript.Frontend*'` OK; o3c..o3d touches nothing under docs, .github, scripts,
conformance or Broiler.ECMAScript (13 M paths, +430/-93, all under Broiler.JS/Broiler.JavaScript.Compiler/). Build:
c3d-compile-1 0 warnings, c3d-dev1 build warnings 0 (RB-18 report sections 4-5).

| Step | Keys judged (check-step) | vs $REF (prediction) | vs b1/c3c-g (map) | Admit/allow rows needed | Evidence |
|---|---|---|---|---|---|
| a | `a\|<entry>\|<id>\|<variant>`, answer `outcome\|type\|message` (L370-375) | 1374 NOTE, as 3c: `SUMMARY a stop=0 note=1374 rows=213926 rc=0` | a -> a: 0 moves | none new; 3c's 1374 NOTEs cite 706 distinct admit rows (admit-v13.tsv L3..L2136), all of them | c3c-g/a SUMMARY; c3c-g a rows equal c3b-r (records RB-16); c3d-dev1 CLEAN, diag equal; design 9 row a |
| b | `b\|dump\|<id>\|<variant>` slot 1, `parse\|parser-sha256\|pass\|pass-sha256` (L376-383); `b\|test\|<project>\|<test>` outcome list, part D (L934-939); `b\|partc\|...` vs ref (L489-515); `b\|unclassified\|<entry>\|<id>\|<variant>` vs ref and prev (L949-974) | 700 NOTE, as 3c: `SUMMARY b stop=0 note=700 rows=107196 rc=0` | b -> b; classify-prev (o3c records, c3c-g a/b) gives no difference: 0 moves | none new; 700 NOTEs cite 700 admit rows (L4..L2137); prepared hash unchanged under 139a (no `b\|dump` pass-sha256 move) | c3c-g/b SUMMARY; design 9 row b; 139a |
| c | `c\|<project>\|<test>` outcome list (L386-387); the timing key `c\|Broiler.JavaScript.Compiler.Tests\|...DeclarationDenseSourceTests.ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount`; 93a's list passed (it exists, run-step L476) with commit 1 only (stepc-admit-2026-12-11.tsv: key PropertyStoreCacheTests.ASuperAssignment...) | `SUMMARY c stop=0 note=0 rows=7552 rc=0` if the timing test passes its first taking | c -> **c-35c** (section 2): 0 moves, since c-35c/rows.tsv = $REF/c/rows.tsv | none | c3c-g/c-35c SUMMARY stop=0; cmp c-35c/rows.tsv $REF/c/rows.tsv equal |
| d | `d\|vec\|<id>` `verdict\|rendered` (L285-310); `d\|probe\|<id>` (bundle); `d\|snippet\|<name>` sha256 (L392-394); `d\|b1probe\|<id>` left out of both comparisons (L850, L860-861, L980-981) and read from probes-b1.txt (manifest; DIFF a STOP, L909-913) and 105a's list (L894-907) | 189 NOTE: `SUMMARY d stop=0 note=189 rows=111716 rc=0` | d -> d: 0 moves (V010-FF4 and ff4/0002 now equal to 3c) | none new; 189 NOTEs cite 189 admit rows (L2138..L2336) as at 3c; 0 allow rows | c3c-g/d: 191 NOTEs = 189 ref NOTEs + 2 prev NOTEs (`NOTE d d\|probe\|V010-FF4 prev="2,2" now="2,1" ... allow-prev.txt:1`, `NOTE d d\|vec\|semantics/scopes/ff4/0002 ... allow-prev.txt:2`) |
| e-eval-neg | `e\|<path>\|<variant>` status only; message INFO (L328-354, L883-884) | `stop=0 note=0 rows=694 rc=0` | equal | none | c3c-g/e-eval-neg/rows.tsv cmp-equal $REF |
| e-annexb-neg | as e-eval-neg | `stop=0 note=0 rows=2102 rc=0`; 4 failed rows as at $REF and 3c | equal | none | rows.tsv cmp-equal $REF (4 failed, 1999 passed, 99 skipped) |
| e-class-neg | as e-eval-neg | `stop=0 note=0 rows=5924 rc=0`; 33 failed rows as at 3c (and as at $REF: cmp-equal) | equal | none | rows.tsv cmp-equal $REF (33 failed, 5144 passed, 747 skipped) |

Step d details:
- **The two allow-prev NOTEs drop.** At 3c they were prev_judge NOTEs against c3b-r (check-step L1009-1016) with
  A3_ALLOW c3c-g/allow-prev.txt fc2d2240. At 3d the previous folder is c3c-g/d, whose V010-FF4 is `"2,1"` and ff4/0002
  `match (divergence no longer holds)|value: str:"2,1"`; equal answers make no line at all (L987: only `a[0] != b[0]`
  is judged). 191 - 2 = 189. With no allow file the "allow row not used" INFO (L991-994) has nothing to print.
- **105a.** run-step L102-113: 3d is in B1REF_COMMIT_ORDER (spec-v13.md L725: `1 1a 1b 1c 2 3a 3b 3c 3d 3e 3f 3g`); the
  list b1probe-ref-2026-12-12.tsv adc48e87 is cont-listed at its sum and was in a recorded cont list by the first
  commit launch (3c's d/env.txt: recorded 2026-12-12T10:51:51Z, first commit launch 2026-12-12T17:45:32Z; this proof
  does not depend on 3d). Rows: `ff2-arrow-destructured 1 * reference` -> at 3d read against $REF/d: under 137a
  "Keep" ref=undefined now=undefined, an INFO line "read against the reference (105a)" (L901-903), as at 3c
  (c3c-g/d/check-step.txt L246); `blockargs-arrow-non-simple-after 3a * manifest` -> MATCH, INFO (L908-913).
- **99a.** The 85 other B-1 probes MATCH (c3d-dev1: 85 MATCH, 1 EQUAL to the reference); B-1 probe moves against
  $REF or 3c are INFO lines (L926-933), never NOTE or STOP.
- Step d's inputs as at 3c: B1_SNIPPETS b1/inputs/snippets-d-82, B1_PROBES b1/inputs/b1probes-86 (run-step L419,
  L488 require them; 3c's env.txt shows both).

## 4. No allow file

- spec-v13.md L487-488: "A commit with no predicted previous-commit move needs no allow file (every such move then
  stops)"; design-3d 10; keyform-o3d.md 32869715 (cont-listed).
- run-step L61: A3_ALLOW unset passes; L70 writes no `A3_ALLOW sha256` line; L166-173 skipped (so the A3_ALLOW
  `out=<commit folder>/` first-launch rule at L169 is not used); check() L500 passes `--allow -`.
- prestart: allow checks only "A3_ALLOW (if set)" (prestart header L9-10).
- commit-candidate L104-105: `al` reads empty -> `none` at every step; one value at every step; L144-147 skipped. So
  every one of the seven launches must leave A3_ALLOW unset (one set at any step would refuse at L105).

## 5. Commit folder, commit-id.txt and the out= rules

- **Folder** b1/c3d-g (absent now, read). launch L66-67 and wrap L19 `confine`: under $S/b1, no symbolic link; label
  `c3d-<step>` matches `^[A-Za-z0-9._-]+$` (launch L68, run L17, lib dotnet_tmp L48).
- **out=**: run-step CD = dirname(OUT) (L48) is the commit folder that must hold commit-id.txt (L86-87), and
  commit-candidate reads `<commit folder>/<step>` for each of STEPS_ALL (L91-93). So OUT must be exactly
  `<abs>/s155/b1/c3d-g/<step>` for step in a, b, c, d, e-eval-neg, e-annexb-neg, e-class-neg, with no trailing slash
  (with one, C35=${OUT}-35c L46 would be `.../c/-35c`). OUT empty but logs (L45); `${OUT}-35c` absent (L47; launch
  L71-72 also refuses `<folder>/c-35c` at step c). The `out=`-prefix reading of launch-events (run-step L169) is
  A3_ALLOW's only and unused here; commit-candidate's `out=` reading of d's first launch (L127-133) is in the owner
  branch only, never reached for 3d (section 7).
- **commit-id.txt** = byte copy of b1/c3d/commit-id-o3d.txt (6a025b03, read: `3d<TAB>34e40da4a6091e5935650fb0a2aa585e0d5e4225<LF>`,
  one line). run-step L80 FID = 3d; L88 HASHCHECK OK needed, so the new path b1/c3d-g/commit-id.txt must be
  cont-listed (new path, listed once) before c3d-a's launch; L89-90 one non-empty line naming the commit; L91
  B1_COMMIT_ID=3d equal; L92 FID = CID; L93 3d not in NOT_MADE_IDS (1b 1c). commit-candidate L76-79: HASHCHECK OK and
  field 2 = the candidate.

## 6. Step c for 3d: no 90a, no owner route, a stop either way

- run-step L588: c at check-step rc 0 finishes 0; no c-35c folder is made; the label map later reads c -> c.
- On a stop (rc 10) L591-630: stepc-class (check-step L1032-1042) gives `timing-only` only if every stop row is the
  timing key, side ref/prev, now `['Failed']`; at 3d a timing failure stops on both sides (ref ['Passed'], prev
  c-35c ['Passed']), as 3c's two stop rows. The 35c rerun runs **inside the same c3d-c run** on the same binaries
  into b1/c3d-g/c-35c (rerun_tests L526-536, timing L596, `check c-35c ... --overlay-base --expect-keys` L600): it is
  not a launch; the brief's "label c3d-c-35c" can only name this folder/check (check-step's step label is `c-35c`).
  A by-hand launch into c-35c would be refused (launch L71-72, run-step L47).
- lib stepc_decide L251-259 with id 3d: STEPC_90A_COMMITS is `1 1a 1b 1c 2 3a 3b` (as run-step wrote it into
  c3c-g/d/env.txt under list 512ac15c; config not read), so in90a=0 and `continue-90a` cannot arise. Outcomes:
  timing-only + rerun rc 0 -> `stop-outside-90a`, line `STEPC fail-then-pass first=<r> (<wide>/<base>) rerun=passed
  (<dur>) outside 90a's scope (commit 3d): the 35c/73a stop`, c/STEPC.txt `stop`, finish 10; timing-only + rerun rc 10
  -> `stop-both-failed`, finish 10; rerun rc other -> `stop-rerun-incomplete`, finish 6; other keys -> `stop-other`,
  finish 10.
- run-step reads nothing of its own folder's c (L17-19): d would launch after c's stop; the stop is the stage's rule,
  not a tool refusal.
- commit-candidate (if ever called with c stopped): L83-86 carry stays empty (3d not in STEPC_OWNER_IDS "3c", lib
  L335), so a, b, c must name 512ac15c; L116 the 90a branch needs `fail-then-pass-90a c -> c-35c`, which run-step
  writes only for continue-90a; L121-138 the owner branch calls stepc_owner, which refuses at its first test (lib
  L366-367: "commit 3d is not in STEPC_OWNER_IDS ... 90a's end, the 35c/73a stop"); rc 6 refuses at L110-111. So
  for 3d no route exists; design 6's statement holds.

## 7. commit-candidate for o3d (RB-16b's form)

Call (pair lib + commit-candidate first; B1_LIST_SHA256 exported):
`commit-candidate-v13.sh <abs>/s155/b1/c3d-g 34e40da4a6091e5935650fb0a2aa585e0d5e4225 d34e52793775c712051de3f35d6d5c58d8543108
c88c150bb11c6c28c4760e966231369f84d4684d <abs>/s155/b1/c3d/message-3d.txt <abs>/s155/b1/c3d/paths.txt
<abs>/s155/b1/c3d/deleted.txt --no-backup`, then backup-v13.sh separately (RB-16b report section 4; actions L71-72).

- Arguments: is_hex40 for all three ids (L45). commit-candidate does not look for message/paths/deleted inside the
  commit folder: the originals (cont-listed 2917f8f8, afe5a1bf, e3b0c442, equal now) serve; copies are not needed
  (RB-16b used the originals). With --no-backup no backup-message.txt is needed (L168-171, L66); without it,
  b1/c3d-g/backup-message.txt would be required.
- Steps (L91-143): each folder's hashes, archive.txt naming o3d, env.txt `label=... step=<s> commit=o3d`,
  `B1_LIST_SHA256=512ac15c...` (no carry for 3d), `commit id 3d from`, one A3_PREV string at all seven steps (L103
  compares env.txt's raw `A3_PREV=` text: spell it identically, absolute as 3c did), one allow value `none`, the last
  launch-events `exit c3d-<s> rc=0`, check-step.rc 0 equal to the last SUMMARY's rc. c rc 0 -> LABEL[c]=c.
- Object (L150-160, read now): HEAD = sjl-15-5 = d34e5279; o3d^ = d34e5279, one parent; tree c88c150b; the message
  `cat-file commit | sed '1,/^$/d'` is cmp-equal to message-3d.txt; worktree on sjl-15-5, `status --porcelain
  --ignored` 0 lines. msgcheck (RB-18 msgcheck-o3d.txt rc 0), pathguard (`13 changed, 13 declared (incl. 0 deleted)`
  rc 0, pathguard-o3d.txt), greps rc 0 (greps-o3d.txt), freeze_at o3d (section 3) are re-run by the tool.
- Label map for 3d (L174-177), predicted: `a a / b b / c c / d d / e-eval-neg e-eval-neg / e-annexb-neg e-annexb-neg /
  e-class-neg e-class-neg` (tab-separated, c -> c because 3d's c passes or the stage never reaches the commit), hashed
  into label-map.sha256, written before `git merge --ff-only o3d` (L179): o3c -> o3d fast-forward.
- The tool's own transient files ($CD/.candidate-message L155-157, $BUNDLE_PATH.new L62-64) are commit-candidate's,
  as at RB-16b; its bundle is the bundle anew ((lxxviii) SP-3); expect `head 34e40da4...`.

## 8. If step c stops: Q-155-104's fill map (on-stop form held; nothing asked here)

Sources after a timing-only stop: c/check-step.txt STEPC line, c/timing.txt (line 1 `timing ... outcome=Failed
duration=<d1>`, line 2 `times wide=2000 wideMs=<wide> baselineMs=<base> baseline=500 ratio=<ratio>`),
c-35c/timing.txt line 1 (`outcome=Passed duration=<duration>` or Failed with line 2 times), c-35c/check-step.txt
SUMMARY, c/check-stops.tsv (only the timing key on sides ref and prev for "Every other step-c test passed as at 3c").

- **Fail-then-pass** (STEPC `... rerun=passed (<duration>) outside 90a's scope (commit 3d)`): design-3d L872-881
  verbatim with `<ratio>`, `<wide>`, `<base>` from c/timing.txt line 2 and `<duration>` from c-35c/timing.txt line 1;
  options 1 "Host timing, continue (Recommended)", 2 "Host timing, 3d to 3g", 3 "Measure first". Blocks 3d's step d.
  Cost of 1: a v13 fix stage of RB-16's size (per-id owner route: answer, text and prior list per id; record form
  naming 3d's answer; selftests 9n, 9w and new cases; new B1_LIST_SHA256; carry of 3d's a, b, c; a filed
  b1/c3d-g/stepc-owner.txt listed before d), design 6 L583-590 and 10 L759-761.
- **Both failed** (STEPC `both-failed first=<r1> (<w1>/<b1>) rerun=<r2> (<w2>/<b2>) (<dur>)`), drafted from L883 for
  the stage to fill:
  > Q-155-104 (SJL-15.5, commit 3d, step c). The timing test (2,000 vs 500 top-level functions, bound 8.0x) failed at
  > 3d's step c twice on the same binaries: <r1>x (<w1> ms vs <b1> ms), then <r2>x (<w2> ms vs <b2> ms) in its 35c
  > rerun. Your answers 90a and 136a stop the stage when both takings fail. 3d adds one linear pass per compile and no
  > per-declaration lookup beyond the bridge's. History: 4 of 12 first takings of the commits and the reference failed
  > (8.1x to 9.4x), each passing its rerun; none failed twice. Every other step-c test passed as at 3c. How should 3d
  > go on?
  1. "Measure first (Recommended)": a locked measurement (72a's form) of the timing test on o3c's and o3d's builds
     before any reading; no step retaken yet.
  2. "Retake step c once": a new commit folder retakes 3d's steps (a, b, c at least) under the current list; a pass
     continues only under 90a's end (a fail-then-pass would stop again).
  3. "Hold 3d": 3d stays a dangling candidate; the session redesigns or the owner reads the timing bound.
  Blocks 3d's step d and the commit.
- Any other stop (rerun incomplete rc 6, stop-other, a WARNSTOP, any unpredicted row at any step): a new question from
  Q-155-107 in full (seen, question, options Recommended first, costs, blocks); never an allow row after a run is seen.

## 9. Cautions for the stage (no stop; recorded for the implementer)

1. A3_PREV spelled identically at all seven launches (commit-candidate L103); A3_ALLOW unset at all seven (L105).
2. A3_PREV_LABEL unset or `c-35c` at step c; A3_A_LABEL unset or `a` (run-step L143-144).
3. b1/c3d-g/commit-id.txt filed (byte copy of 6a025b03) and cont-listed before c3d-a's launch (run-step L88); 3c's
   label-map.txt c9f5ff20 and commit-id.txt b156f034 are already cont-listed at their sums (read).
4. OUT `<abs>/s155/b1/c3d-g/<step>` without trailing slash; the 35c rerun is inside c3d-c's run, never a launch.
5. The tools do not refuse d after a c stop (run-step L17-19); the stage must stop by its own rule.
6. The prediction "e-class-neg 33 failing rows as at 3c" is also "as at $REF" (c3c-g rows.tsv cmp-equal to $REF's).

## 10. This checker's own read-only slips (for a late lib dep by the stage; nothing written by them)

- One read used a process substitution (`cmp -s - <(cut -f1,2 $REF/<step>/rows.tsv)`) while comparing 3c's rows with
  $REF; its result was superseded by plain `cmp -s` file compares. The harness spilled that call's long output to
  /root/.claude/projects/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/tool-results/bltkwasvo.txt (not written by
  hand).
- One `ls -d <b1>/c3d-g <b1>/c3d-paper 2>&1` used `2>&1` not into a pipe (a filler).
