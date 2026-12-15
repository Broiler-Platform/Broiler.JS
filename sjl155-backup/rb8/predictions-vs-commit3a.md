# SJL-15.5 B-1 redo, stage RB-8 (paper only): commit 3b's predictions and allow file against commit 3a

## 0. What this text is [S]

- **Written 2026-12-15 (date -u read 02:38:23Z before writing)** at stage RB-8, as the predictions and allow-file
  reader. design-3b sections 6, 7, 9.5 and 10 predicted 3b's steps against the lost 3a `efc1ecee` and against the redone
  3a's *design*. Commit 3a is now made (`5f29310f`, o3a-r4; recorded in `b1/c3a-r`), and R2 `52425115` sits on it
  (docs only: outside `docs/` its tree equals 3a's). This text re-derives each step's prediction against `b1/c3a-r` and
  `$REF` under v13's key forms (ruling (xlv)).
- **Paper only.** Nothing was built, launched, run, committed, pushed or fetched. No dotnet, node or v13 script ran.
  - Reads of recorded files under `s155/`, by `sed`, `grep`, `sha256sum` (the v13 list `sha256sum -c`: 26 OK) and
    `python3 -I` heredocs that read and print only. v13's `load_allow` and the prev/ref loops were re-typed inline;
    no v13 script was called. `config-v13.sh` was hashed by the list check only; its content was not read.
  - No git command was needed beyond the sibling readers' copies (`rb8/read/r2/*`, read for `JSContext.cs` L1620-1672).
- **Written:** this file and `rb8/allow-prev-3b.tsv` (the draft). Nothing else; no scratch file.
- **Not edited:** `rb2c/design-3b.md` (`b78c9cae`; `rb2c/MANIFEST.sha256` `dfc86489`, every entry OK).
- **Paths** are relative to `s155/` unless absolute. "c3a-r" means commit 3a's gated records `b1/c3a-r/<step>`.
- **Tags:** [code] read in a script or source; [run] a recorded run's output; [inference] not traced to the end;
  [S] a session point, given with the alternative not taken; **[OWNER]** an owner-reserved point (drafted only; nothing
  here is asked or decided).
- **Sibling texts of this stage, cited and not repeated** (sums when read): `rb8/design-to-code.md` (`8a8995ad`, items
  D-01..D-32), `rb8/lost3a-vs-real3a.md` (`01ea754c`, items L3A-01..L3A-33), `rb8/carried-items.md` (`70fac28f`, items
  CI-1..CI-28). Where their recommendation decides a prediction, the prediction says which one it assumes.

**Files read, with sums (first 8 hex):**

| What | File | Sum |
|---|---|---|
| Records | `../common-rules-1118-reconstructed.md` (74a-83a, 87a-125a; (xl)-(lviii)) | 0e2a4461 |
| Plan | `../plan.md` | 21f97392 |
| Facts | `rb7-wf-output.md` (next_stage_facts) | ff94c300 |
| Design | `rb2c/design-3b.md` (sections 2-10, 12) | b78c9cae |
| 3b's snippet table, expected file, allow draft | `rb2c/snippets-3b/expected-rows.tsv`, `expected.tsv`, `rb2c/allow-prev-3b.draft.tsv` | 6b8fa846, f9762015, 82d74eb0 |
| 3a's design and texts | `rb2b/design-3a.md`; `rb6a/` amendments dddcaf31, 1226fca1, 9a1bf750; 123a record 70d0e25c; SI-2 mapping 4502a5a4; corrections 50358184; 125a 1b5d3f24 with correction-1 03eacc6c; the 3a analogue `rb6a/predictions-vs-commit2.md` | 1777c696; as listed; cedc805a |
| v13 (list 4fc1838b, all 26 OK) | `spec-v13.md` 2.1-2.7; `check-step-v13.py`; `run-step-v13.sh` (allow and label-map lines); `admit-v13.tsv` | 6a5ea3d2; 5b17a0b7; 128f03b2; d38bb7a8 |
| 105a's list | `b1/notes/dated/b1probe-ref-2026-12-12.tsv` | adc48e87 |
| Step-d inputs | `b1/inputs/snippets-d-82/MANIFEST.sha256`, `b1/inputs/b1probes-86/MANIFEST.sha256` | 6810b6f8, 2de1de63 |
| Commit 3a's records | `b1/c3a-r/commit-id.txt`, `label-map.txt`, `allow-prev.txt` | e0cb9676, c9f5ff20, 71e25913 |
| | `a/rows.tsv` | f3242ad8 |
| | `b/rows.tsv`; `b/classify-{ref,ref-k}/unclassified.tsv`; `b/classify-{prev,prev-k}/unclassified.tsv`; `b/codes-{K,P,ids}.tsv` | 11ca1730; ae9c6325; 29f79a37 (header only); 4fdc1c51, ba1161e7, 809f9e24 |
| | `c/rows.tsv` (first taking), `c-35c/rows.tsv` (overlaid; equal to `$REF/c/rows.tsv`) | cea375ca, 94df923a |
| | `d/rows.tsv`, `d/probes-b1.txt`, `d/engine-vectors.tsv` | d64562be, 237a3ab3, 27d489ea |
| | `e-eval-neg/rows.tsv`, `e-annexb-neg/rows.tsv`, `e-class-neg/rows.tsv` (each equal to `$REF`'s) | 5321421e, b4c9c12e, da520194 |
| | each step's `check-step.txt` (counts read: section 7) | a cd4bae1e, b 76234e9b, c af2b786b, c-35c 2e6d58fd, d 57989181, e 5c5f1b1a/ad38c6a9/ad5911f8 |
| The reference | `ref/<step>/rows.tsv` (compared only) | - |

## 1. Result

1. **Allow file (`rb8/allow-prev-3b.tsv`, draft): no data row under the records as they stand.** 3b's only predicted
   moves against 3a are three `d|snippet` rows (`3b-02`, `3b-08`, `3b-14`, all toward, each equal to node and the
   edition). `admit-v13.tsv` admits no 3b snippet (its 29 `d|snippet` rows, L2304-L2332, are 3a's under 125a; it holds
   no 79a row, 89a). So 98a's first half ("admitted against the reference") fails for all three. The three rows are
   kept in the draft as **comments**, previous answers copied from c3a-r/d L310, L316, L322, to be filed only after an
   owner admission (**[OWNER]**, O-1). Steps a, b, c and e: no row.
2. **Step d stops on the three designed moves** (each two STOP lines: against `$REF` "not in the list", then against
   3a "the new answer is not admitted against the reference"): **`d stop=6 note=183 rows=111716 rc=10`**, unless an
   owner admission comes first. Every further snippet move adds 2: `3b-17` (DIAG, R-3b-13, unpredicted at 3b, the paper
   leans to a move, section 4.4.4), a 3a-24/3a-37 drift ((lv) M-2), any of 125a's other 27 rows. A B-1 probe DIFF, or an
   `ff2-arrow-destructured` move against `$REF`, adds 1.
3. **Steps a, b, c, e: no move against 3a or against `$REF` beyond 3a's** [inference]. Predicted SUMMARY lines:
   a `stop=0 note=1374 rows=213926`; b `stop=0 note=700 rows=107196`, tests.rc 0; c `stop=0 note=0 rows=7552`, or on
   90a's fail-then-pass **`c stop=2`** (timing key only, ref and prev; (lvi)) with `c-35c stop=0` and label `c -> c-35c`;
   e-eval-neg 694, e-annexb-neg 2102, e-class-neg 5924 rows, `stop=0 note=0`, each equal row for row to c3a-r and `$REF`.
4. **The lost 3b's e-annexb-neg 16-row STOP** (c3b2, 8 `global-*-eval-global-existing-block-fn-update.js` x 2) **is
   removed by the reconciled design** [inference]: its cause was RS3 sending a Script alias's Global answer to
   `ResolveIdentifier`, which reads the engine's `globalVars` mirror first; design-3b 3.5's fix (sites (a), (b), (c);
   `programAnnexBAliasNames` from the model) keeps the alias's property storage, which is what real 3a reads (no
   dispatch exists at 3a). The 16 rows are `passed` at c3a-r (L775/776 ... L1055/1056) and predicted `passed` at 3b.
   Under v13 a recurrence would read `e-annexb-neg stop=32` (16 against `$REF`, 16 against 3a). The mechanism survives
   at 3b only for R-3b-13's shape (`3b-17`), which no e-step file holds.
5. **Two predictions change from design-3b's text** (119a): `3b-10` is `6:function:true:function:function` at 3a
   (c3a-r L318, `0503eee8`) and predicted unmoved there at 3b; `c3b3-09` is `2:2:1` at 3a (L334, `c86a235d`) and
   predicted unmoved. One prediction now rests on RB-8's amendment: `3b-14`'s move needs the M3/M7 gate restated on
   offsets (D-18); as design-3b words it, 3b-14 stays at `object` and d reads `stop=4`.
6. **Owner-reserved, drafted only:** O-1 the admission of the three moves (no admit row; 94a, 101a/125a's form against
   79a's form); O-2 a `3b-17` move and the R-3b-13 remedy design-3b did not take; O-3 a 3a-24/3a-37 drift ((lv) M-2);
   O-4 reading c3b3-09's observed field 3 as R-3b-12's cause. Everything else is a session point (section 9).

## 2. What changed since design-3b 6, 7, 9.5 and 10 were written (2026-12-11)

| Change | Effect on 3b's predictions and allow file |
|---|---|
| **Commit 3a made** (`5f29310f`; b1/c3a-r, allow 71e25913, label map c9f5ff20 c -> c-35c; (lvi)) | The previous answers are c3a-r's rows, not design-3a's or design-3b's inferences. `A3_PREV=b1/c3a-r`; design-3b 10's "b1/c3a/d" reads `b1/c3a-r/d` (L3A-05). Step c's previous folder is `c-35c` (the overlaid rows). |
| **104a** (Q-155-61 "Leave them out") | No w06/y03/w15 counterpart; design-3b 12's only question is answered as recommended. 79a's four rows stay not read (89a). |
| **117a, 121a, 122a, 123a, 124a** | 3a's own snippets carry 117a's re-derived values; 3a-38 stays `undefined` (121a); 3a-10/3a-21 stand (122a); the `with` fallback overlay is 123a's (L3A-10); the tail-call hold is 124a's try/finally (3a-24/3a-37 `RangeError`). design-3b's "3a's snippets unmoved as 3a's design" reads "unmoved at c3a-r's rows". |
| **125a, (lv) R-1, M-2** | 29 global `d\|snippet` admissions (admit L2304-L2332), each `exact:` at `$REF`'s answer and at 3a's output; checked here: all 29 now-sums equal c3a-r/d's rows and all 29 ref-sums equal `$REF/d`'s. At 3b they stay reference NOTEs and need no allow row while unchanged; a change of one is a STOP; a 3a-24/3a-37 drift is a new owner question (Q-155-86 on). |
| **119a** | design-3b's 3a column for `3b-10` was a failed inference; c3b3-09's fields re-derived (section 4.4.4). |
| **118a** | 3b is not the first 3x commit whose rows read the compile's goal (D-28, CI-1, L3A-15): no P/K or step-e move from the goal is predicted at 3b; 114a-M4 and SI-4 stay carried. |
| **(lvi)** | Step c's 90a count: `stop=1 or 2, the timing key only (ref, and prev where A3_PREV is set)`; A3_PREV is set, so `stop=2`. |
| **R2** | One docs-only hop (docs_hops R2 5f29310f 3b rc 0); no input of any step changes. |
| **The sibling readers' re-derivation of design-3b's mechanisms over real 3a** | Predictions below assume these recommendations of the RB-8 amendment: the map rides 3a's `MapResolutions` (D-02); `arguments` stays out of 3b's dispatch and 3a's routes for it run first (D-06, D-16, CI-5/CI-10); M2 is 3a's `CheckCrossedBoundaries`, no second count throw (D-13); M5 narrowed to `arguments` (D-11); M8's fallback kind from 3b's map (D-14); M3/M7's gate on offsets (D-18), its hand-over set in `DirectEvalSupport.cs` (D-19), its fallback `ResolveIdentifierWithoutWithScopes` (D-20); the alias list from the model in 3a's declaration callback (D-22). Where a prediction would differ under the not-taken alternative it says so. |

## 3. The key forms v13 judges at 3b, against 3a and against `$REF`

**Set-up at 3b** [code: run-step L57, L117-168, L496, L588; check-step L840-1018; spec 2.1-2.7, 2.2]:
- `A3_PREV=b1/c3a-r`; label map `c9f5ff20`: a, b, d and the e steps map to themselves, **c maps to `c-35c`**, so step
  c's previous rows are `b1/c3a-r/c-35c/rows.tsv` (the first taking overlaid by the rerun; equal byte for byte to
  `$REF/c/rows.tsv` [run]). `A3_PREV_LABEL`, if given, must read `c-35c` at step c (run-step L139).
- The previous commit's id is `3a 5f29310f` (commit-id e0cb9676). 3b's own `commit-id.txt` names `3b`, which is in
  STEPC_90A_COMMITS, B1REF_COMMIT_ORDER and DOCS_HOP_IDS (spec 2.5 item 2, 2.6; rb7 facts (1)).
- `PREV_RULE=admitted-and-predicted`, `B1PROBE_RULE=manifest`, `SNIPPETS_RULE=dev-and-d` (spec).
- `A3_ALLOW`: optional (run-step L57, L162); a file, if given, is HASHCHECKed, `allow-check`ed and proved listed before
  3b's first launch (L163-167); commit-candidate requires one sum across all steps.

| Step | Key form | Answer | Against 3a (prev) | Against `$REF` |
|---|---|---|---|---|
| a | `a\|P\|<id>\|<variant>`, `a\|K\|<id>\|<variant>` (106963 each; c3a-r/a L1-L213926) | `outcome\|type\|message` | yes, row by row (prev_judge) | yes; NOTE when the list admits it (1374 at 3a) |
| b | `b\|dump\|<id>\|<variant>` (106963; c3a-r/b L1-L106963) | `parse\|parser-sha256\|pass\|pass-sha256` | yes | yes |
| b | `b\|test\|<project>\|<test>` (233; L106964-L107196) | outcome multiset; part D: every result passes | yes, and part D | yes |
| b | `b\|unclassified\|<entry>\|<id>\|<variant>` from each classify run's `unclassified.tsv` (entries P/dump from the P runs, K from the K runs, L957) | part C's **two-field form** `<outcome> <type>` (e.g. `refused Broiler.JavaScript.Runtime.JSException:SyntaxError`, `accepted -`) | classify-prev and classify-prev-k only (prev_judge, L973; base `$A3_PREV/a`, `$A3_PREV/b`) | classify-ref and classify-ref-k, by the list (L960-969) |
| b | `b\|partc\|<entry>\|<id>\|<variant>` (the classified moves of `differences.tsv.gz`) | the classified move | **not** compared | held to the list's `partc-row` lines (`partc_rows_check`; 699 P/dump, 673 K at 3a) |
| b | `codes-K.tsv`, `codes-P.tsv`, `codes-ids.tsv` (derived from the commit's refused step-a rows) | - | **not compared** | **not compared** |
| c | `c\|<project>\|<test>` (7552; c-35c L1-L7552) | outcome multiset | yes, against `c-35c` | yes; the timing key under 90a/(lvi); the warning check (92a) against `$REF`'s build warnings |
| d | `d\|vec\|<id>` (111377; L340-L111716) | `verdict\|rendered` | yes | yes |
| d | `d\|probe\|<id>` (171; L87-L257) | the answer | yes | yes |
| d | `d\|snippet\|<name>` (82; L258-L339) | `sha256:` of the normalised output | yes (`dev-and-d`) | yes; 125a's 29 rows admitted `exact:` |
| d | `d\|b1probe\|<id>` (86; L1-L86) | the answer | **no** (skipped in both loops, L861, L981); move lines are INFO | **no**; read from `probes-b1.txt`: against the manifest (99a; a DIFF a STOP), or for 105a's list against `$REF`'s answer: `ff2-arrow-destructured 1 *` reference (list L10), `blockargs-arrow-non-simple-after 3a *` manifest (list L12) |
| e-* | `e\|<path>\|<variant>` (694, 2102, 5924) | status only (`passed`, `failed`, `skipped`, `timedOut`); the message is kept beside it, a message-only move an INFO line | yes | yes; no test262 path is listed, so **any** status move either way is a STOP |

Gates no allow row can meet: part D; the B-1 probe readings (99a, 105a); the warning check (92a); the timing rule's
`STEPC both-failed`; a run failure (35c). The `rows=` counts, step e's counts, `timing.txt` and `acceptance-vs-ref.json`
decide nothing.

## 4. Per step: design-3b's prediction, re-derived against commit 3a's records

Which of 3b's designed moves reach which key, in one table first (mechanisms per design-3b 3.1-3.5 as the RB-8 readers
re-derive them over real 3a):

| 3b mechanism | Keys it reaches | Predicted against 3a |
|---|---|---|
| RS1/RS3 dispatch on every `Identifier` reference (`NameReferenceOf`, `TryGetStorageByKind`), with the B-1c2s fix's site (a) | every K compile (a), every run of b, c, d, e | no move: a Global answer the base's walk found nothing for keeps the run-time lookup; a Script alias or host argument keeps its storage; Static and Inherited keep the walk. Exceptions recorded: R-3b-13 (`3b-17`, unpredicted); `arguments` at program scope kept out (D-06; under the not-taken alternative, R-3a-8-type toward moves with no gated reach, scan-sp33 4.4) |
| New compile-time throws: 3b's duplicate-offset throw over every reference (D-04), 3a's throwing name lookup and `CheckCrossedBoundaries` now reached by `eval`/`undefined` (D-11), M7's `FunctionFactsOf` miss (D-32) | a\|K (a throw is a K refusal of an input 3a accepts), and any run | none throws [inference; D-32: M7 throws only where 3a's own calls would] |
| The `undefined` fold from the model (3.2; site (c)) | `d\|snippet\|3b-08`; the 32 e-annexb files naming `undefined` in eval code (Inherited: the base's fold kept) | `3b-08` moves toward; nothing else |
| `TryResolveEvalShadow`: M5 narrowed to `arguments`, M8 with site (b) | `3b-08` (the `undefined` shadow); `c3b3-06`; `3b-06`, `3b-07`, `3b-11` | `3b-08` only |
| RS2: the eval callee with a `With` entry (3.4 item 2) | `d\|snippet\|3b-02`; controls `3b-13`, `3b-16`, `3a-22`; b/c `Issue921EvalWithOrderingTests`; e-eval `direct/global-env-rec-with.js` | `3b-02` moves toward; the rest unmoved (a %eval% callee is still a direct eval with Execute's own `this`) |
| M3/M7 inherited-arguments plan, gate restated on offsets (D-18) | `d\|snippet\|3b-14`; controls `3b-04`, `3b-05`, `3b-15`, `3a-22`; e-eval `global-env-rec-with.js` (plan built, eval code names no `arguments`); Issue921's `g` | `3b-14` moves toward; the rest unmoved. As design-3b words the gate, no plan for `3b-14`: unmoved |
| `programAnnexBAliasNames` (per compile, linear) | step c's timing test (r = 0, a = 0 in its sources) | no work added there beyond the alias pass |
| `IsHostArgumentName` (`argsList` kept as a field) | no gated step (CommonJS wrappers only; `ModuleScopeIsolationTests` loads ES modules) | none |

### 4.1 Step a: no row

- **design-3b 9.1:** no move against 3a; no parser or early-error change. Re-read at 3a: holds. 3b declares no
  Parser or Frontend path (D-01); P is the library's parse.
- **Previous answers judged** (by rows; 3b predicted equal to each): every `a|P|...` and `a|K|...` row of c3a-r/a
  (`f3242ad8`, 213926 rows), among them commit 2's two accepted K inputs, L141 `a|K|J000072|sloppy` `accepted|-|-` and
  L3933 `a|K|J001979|sloppy` `accepted|-|-` (no eval, `with` or `arguments`: 3b's map holds two Static parameter answers
  at distinct offsets).
- **Throws** (section 4 table): predicted none. Any one would be a K refusal against 3a (`accepted|-|-` ->
  `refused|...`), equal to nothing in the list: STOP, no row can meet it.
- **Reference side:** c3a-r-a's 1374 NOTEs are all against `$REF` (none against 2) [run]; at 3b the same 1374.
- **Predicted:** `a stop=0 note=1374 rows=213926 rc=0`.

### 4.2 Step b: no row (part C included)

- **design-3b 9.2:** `parser-sha256` and the pass column unchanged; every closure-sensitive suite passes. Holds.
- **b|dump** (c3a-r/b L1-L106963): unchanged; no Parser path.
- **b|test** (L106964-L107196, all passing [run]); the classes design-3b names, at c3a-r/b:
  `CaptureLayoutTests` L107003-L107013; `CapturedNumericLocalTests` L107014-L107037; `CapturedScopeCallbackTests`
  L107038-L107060; `Issue828WithClosureUnscopablesTests` L107161-L107163; `Issue921EvalWithOrderingTests`
  L107186-L107190 (the with-callee branch and M3/M7's `g` reach it; predicted passing, section 4 table);
  `Issue912LabeledFunctionTests` L107173-L107180; `ModuleScopeIsolationTests` L107191-L107195 (ES modules only: no host
  argument is an `Identifier` reference); also `FreeNameScanTests` L107077-L107099 (K6, conditional Q-155-8),
  `DirectEvalStrictnessAndHeritageTests` L107106-L107118. Predicted equal and passing [inference].
- **b|unclassified** (part C, the (xlv) case):
  - classify-ref / classify-ref-k at 3b compare `$REF` with 3b: the same two K rows as at 3a,
    `K J000072 sloppy` and `K J001979 sloppy`, `refused Broiler.JavaScript.Runtime.JSException:SyntaxError` ->
    `accepted -`, admitted by `admit-v13.tsv:2135` and `:2137`: two reference NOTEs, `ref_ok` set.
  - classify-prev / classify-prev-k compare `b1/c3a-r/a`,`b` with 3b. At c3a-r both were header-only (`29f79a37`);
    **predicted header-only at 3b**, so prev_judge is never called for a part-C key. No allow row.
  - If 3b refused either K input again, classify-prev-k would list `accepted -` -> `refused ...` with no row: STOP
    (with 4.1's STOP).
- **b|partc** (reference only): 699 (P/dump) and 673 (K) at c3a-r [run]; predicted equal.
- **codes-\*** (derived, not compared): c3a-r's `codes-K.tsv` 4fdc1c51, `codes-P.tsv` ba1161e7, `codes-ids.tsv`
  809f9e24, built from the commit's refused step-a rows; with 4.1 they are predicted equal at 3b [inference].
- **Reference side:** 700 NOTEs at c3a-r, all against `$REF` (the two part-C NOTEs among them).
- **Predicted:** `b stop=0 note=700 rows=107196 rc=0`, tests.rc 0.

### 4.3 Step c: no row; 90a's count under (lvi)

- **design-3b 6 and 9.3:** no test moves; the timing test's sources hold no `Identifier` reference (r = 0), so 3b's
  per-reference work there is nil and the alias pass is linear. Holds at R2 (the test's blob is unchanged, D-27).
- **Previous answers judged** at `b1/c3a-r/c-35c/rows.tsv` (94df923a), all `['Passed']` [run]:
  - the timing test `DeclarationDenseSourceTests.ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount`, **L412**
    `['Passed']` (the overlaid rerun's; c3a-r/c L412 holds the first taking's `['Failed']`, 8.3x 3755/450, which 3b is
    **not** compared with);
  - the Script-alias sources design-3b 9.3 names: `Issue634Tests` L1973-L1984, `Issue617Tests` L1874-L1894,
    `Issue667Tests` L2198-L2210, `Issue761Tests` L3436-L3505, `MinifiedSourceTests` L6452-L6508, `CompilerTests`
    L126-L409 (site (a) keeps their storage, 3a's read);
  - `Issue921EvalWithOrderingTests` L6063-L6067; `Issue828WithClosureUnscopablesTests` L5024-L5026;
    `CapturedScopeCallbackTests` L103-L125; `DirectEvalClosureScopeTests` L458-L473; `Issue971Tests` L6310-L6341;
    `Issue912LabeledFunctionTests` L6001-L6008.
- **Predicted:** `c stop=0 note=0 rows=7552 rc=0` at a passing first taking.
- **90a's case, counted from `cmd_stepc_class` (lvi):** a timing-only failure gives exactly two STOP rows, the timing
  key against `$REF` (`ref=['Passed'] now=['Failed']`, "not in the list") and against `c-35c` (`prev=['Passed']`,
  "the new answer is not admitted against the reference"): **`c stop=2 note=0 rows=7552 rc=10`**, `stepc-class`
  `timing-only`, the same-binary rerun into `c-35c` (`c-35c stop=0 note=0`, rc 0), `STEPC fail-then-pass first=<ratio>
  (<wide>/<baseline>) rerun=passed (<duration>)`, the stage continues and 3b's label map takes `c -> c-35c`. Both
  takings failing: `STEPC both-failed`, a stop to the owner. Any other step-c STOP: 35c's rerun, then the owner. No
  allow row can meet any of these. (Not `stop=1`: that is (lvi)'s recorded miscount.)
- **Warnings (92a):** 3b's six paths must add no build warning against `$REF`'s; predicted none.

### 4.4 Step d: no row filed; three designed snippet moves stop (O-1)

#### 4.4.1 d|vec (111377 keys) and d|probe (171 keys): no move

| Key | c3a-r/d L | 3a's answer | 3b |
|---|---|---|---|
| `d\|vec\|semantics/annex-b/ab1/0001` | 38054 | `match\|value: f64:0x3FF0000000000000` | unmoved (no direct eval; site (a) keeps the alias's storage) |
| `d\|vec\|semantics/annex-b/ab1/0006` | 38059 | `match\|value: f64:0x4018000000000000` | unmoved (same) |
| `d\|vec\|syntax/annex-b/eg0004/0001` | 38276 | `match\|value: f64:0x4000000000000000` | unmoved |
| `d\|vec\|syntax/annex-b/eg0005/0001` | 38278 | `match\|value: f64:0x4008000000000000` | unmoved |
| `d\|vec\|semantics/scopes/ff5/0004` | 38178 | `match (divergence no longer holds)\|value: f64:0x3FF0000000000000` (3a's allowed move) | unmoved: a reference NOTE (admit 2149), equal against 3a; **no allow row needed** |
| `d\|probe\|V015-FF5` | 218 | `1` (3a's allowed move) | unmoved: reference NOTE (admit 2259), equal against 3a; no row |
| `d\|probe\|V018-RS2` | 221 | `"o"` | unmoved (`with` read: the dispatch keeps the walk for a `With` entry; the run-time with lookup unchanged) |
| `d\|probe\|V028-AB1` | 231 | `"function"` | unmoved (bundle probes run as indirect eval code: the eval flag is set, no Script alias list, design-3b 8) |
| eval code's `undefined` (probes and `syntax/scripts.vectors`' `new.target === undefined` eval) | - | 3a's rows | unmoved: an Inherited answer keeps the base's fold (3.2) |
| every other vector and probe | - | c3a-r's row | unmoved [inference] |

#### 4.4.2 d|b1probe (86 keys): not judged against 3a; readings

| Probe | rows L / readings L | 3a | 3b reading |
|---|---|---|---|
| `blockargs-arrow-non-simple-after` | 1 / 76 | `"function\|fn"` MATCH (105a list L12: manifest from 3a) | MATCH (INFO); a DIFF is a STOP |
| `ff2-arrow-destructured` | 36 / 54 | `undefined` (manifest `5`, DIFF; read against `$REF` by list L10: INFO) | against `$REF`: `undefined`, INFO; a move a STOP (105a) |
| `rs1-function-ctor-params-static` (3b's) | 81 / 86 | `"1:number"` MATCH | MATCH (Static parameters; `CreateDynamicFunction` passes no `argsList`) |
| `rs2-with-closure-reads-with-object` (3b's) | 85 / 87 | `9010` MATCH | MATCH |
| `rs1-eval-own-var-nested-reader` (3b's) | 80 / 88 | `"e"` MATCH | MATCH (M1: nothing to remove at 3a, D-12) |
| `de3-param-initialiser-var-arguments` (100a) | 17 / 9 | `"SyntaxError"` MATCH (the library's EA0007, 115a) | MATCH |
| `dynfn-*` (9; 95a) | 27-35 | MATCH | MATCH (Static parameters) |
| the other 72 | - | MATCH | MATCH |

c3a-r/d's 97 INFO lines (85 MATCH, 1 ff2 105a line, 10 reference moves, 1 previous move) are not counted. At 3b the
one previous-move INFO (`blockargs-arrow-non-simple-after` against c2r) goes, since 3b equals 3a there.

#### 4.4.3 d|snippet (82 keys): 125a's 29 stay at 3a's answer

- **3a's 51 and RB-1b's 4** (c3a-r/d L258-L308, L336-L339): each predicted equal to its c3a-r row [inference;
  CI-20 (c)]. 3b's routes leave 3a's `arguments` routes first (D-06, D-16), and add no holder or frame (3.6).
- **125a's 29** (`3a-01`..`05`, `07`, `08`, `11`, `12`, `13`, `15`..`18`, `24`, `25`, `27`, `32`..`34`, `37`, `42`..`47`,
  `51`, `s12-blockargs`; admit L2304-L2332): at 3b each is a **reference NOTE** (its `exact:` pair holds) and equal
  against 3a: 29 of the 183 reference NOTEs. No allow row. A change of any one is a STOP against both (the admit row is
  `exact:` at 3a's output; no allow row); a 3a-24/3a-37 drift (L281, L294; `RangeError`, stack-depth dependent) is
  (lv) M-2's new owner question (O-3).
- Spot checks of 3a snippets 3b's routes meet: `3a-22-with-eval` (L279, `o`: the eval callee under `with`, `o` supplies
  no `eval`; the plan is built for `f`, eval code names no `arguments`): unmoved. `3a-45` (L302, `number|object`) and
  `3a-46` (L303, `function`): `arguments` under `with` in an arrow, 3a's route (`WithObjectLookupOr`) before any 3b
  route: unmoved. `3a-47` (L304, `1|0`): `x` under `with`, a `With` entry, the walk as at 3a: unmoved.

#### 4.4.4 3b's 27 (c3a-r/d L309-L335)

Previous answers copied from c3a-r/d/rows.tsv by line; every one equals `$REF/d/rows.tsv`'s same line and c2r's [run].

| Snippet | L | 3a output (sum) | design-3b 3a column held? | Predicted 3b | Against 3a | Against `$REF` |
|---|---|---|---|---|---|---|
| `3b-01-script-alias-no-eval` | 309 | `function:1` (58f94455) | yes | same | unmoved | equal |
| **`3b-02-eval-call-under-with-this`** | 310 | `false:undefined` (10d7ff0d) | yes | **`true:fn`** (afa2b6db) | **toward**: STOP (not admitted) | **STOP** (no admit row) |
| `3b-03-with-eval-reads-with-object` | 311 | `number:number` (b99c1f5d) | yes | same | unmoved | equal |
| `3b-04-eval-arguments-under-with` | 312 | `number` (56dd3774) | yes | same | unmoved (control) | equal |
| `3b-05-eval-arguments-under-empty-with` | 313 | `object` (5c4a8ee1) | yes | same | unmoved | equal |
| `3b-06-eval-own-var-nested-reader` | 314 | `e` (cfd85e64) | yes | same | unmoved | equal |
| `3b-07-eval-write-own-var-closure` | 315 | `5:5` (2f5d84aa) | yes | same | unmoved | equal |
| **`3b-08-eval-declares-undefined`** | 316 | `undefined` (26bc4aa6) | yes | **`number`** (01e90b26) | **toward**: STOP | **STOP** |
| `3b-09-function-ctor-params-static` | 317 | `1:number` (5ef1016a) | yes | same | unmoved | equal |
| `3b-10-alias-update-delete-under-function-eval` (DIAG) | 318 | `6:function:true:function:function` (0503eee8) | **no** (design: `5:number:false:number:number`, 12bb8431; 119a) | `6:function:true:function:function` [inference: `f` in `g`/`h` answers Dynamic with a Global fallback; site (a) finds the Script alias in the model's list and takes the walk, the binding 3a reads; L3A-01, D-24] | unmoved | equal |
| `3b-11-global-read-in-eval-function` | 319 | `object:2` (ac7973b0) | yes | same | unmoved | equal |
| `3b-12-with-closure-reads-with-object` | 320 | `9010` (d3e901f6) | yes | same | unmoved | equal |
| `3b-13-with-eval-property-is-real-eval` | 321 | `-1` (66869a3c) | yes (an inference confirmed) | same | unmoved | equal |
| **`3b-14-arrow-eval-arguments-captured-with`** | 322 | `object` (80ab6190) | yes (medium inference confirmed) | **`number`** (0d996fd7), with D-18's restated gate; `object` as design-3b words it | **toward**: STOP | **STOP** |
| `3b-15-outer-with-function-eval-arguments` | 323 | `object:object` (bc6b7291) | yes | same | unmoved (gate control) | equal |
| `3b-16-with-eval-this-unchanged` | 324 | `false:true:number` (335cf4ea) | yes | same | unmoved | equal |
| `3b-17-bridge-only-alias-global-eval` (DIAG) | 325 | `function:2` (f976bca2) | yes | **unpredicted** (R-3b-13): `f` answers Global and is not in the model's alias list, so 3b takes `ResolveIdentifier`, which reads `globalVars` before the property (JSContext L1632-1672 at R2) | unpredicted; a move is 2 STOPs (O-2) | - |
| `c3b3-01` .. `c3b3-08`, `c3b3-10` | 326-333, 335 | as design-3b 7.3 (`function:2:2`, `function:2:2`, `function:2:2`, `2:2`, `2:2:function2`, `3:1:4:1`, `5:5`, `function:2:2`, `undefined:function:2`) | yes | same | unmoved (the fix's controls) | equal |
| `c3b3-09-alias-read-in-later-eval-diag` (DIAG) | 334 | `2:2:1` (c86a235d) | fields 2-3 were open (119a) | `2:2:1` [inference: field 2 direct eval code's Inherited answer, the base's walk; field 3 indirect eval code's Global answer under the eval flag, no alias list, the run-time lookup as at 3a; D-25, L3A-02] | unmoved | equal |

**Tally:** 3 designed moves (all toward, node = edition), 23 predicted unmoved (`3b-10` and `c3b3-09` now with
predicted values), `3b-17` unpredicted. **`3b-17`, on paper** [inference, low]: `c3b3-09`'s field 3 at 3a shows the
engine's `globalVars` entry for a Script alias can hold an older function after a global-level direct eval (R-3b-12's
"second registered cell", present at `$REF`); `3b-17`'s alias copy-out is blocked (`IsAnnexBHoistingBlocked`), so what
its mirror entry holds is not traced: if it is not the eval's function, `typeof f` and `f()` move (an `undefined` entry
makes `f()` a TypeError), an **away** move. design-3b 3.5's not-taken remedy would keep 3a's read; CI-21 asks a paper
trace before mk-tree. Either way this text predicts no value for it.

**Against `$REF`:** the three moves are also the only 3b moves against the reference; commits 1 to 3a moved none of the
27 [run: all 27 c3a-r rows equal `$REF`'s].

#### 4.4.5 Step d's admissions and count

- **Admitted on the reference side (`admit-v13.tsv` d38bb7a8):**
  - 3a's 183 reference NOTEs carry: 152 commits 1-2 rows (vectors part E/12-06, probes §6 and =MSG), V015-FF5 (2259),
    `ff5/0004` (2149) and 125a's 29 snippets (2304-2332).
  - **79a:** no row. `grep` finds no `w06`, `y03`, `w15`, `d2-18` or `d-w1` key in the list; spec 2.1: "v13 has no
    code path for window-1 keys"; 89a records 79a's four rows as not read. 79a admits nothing at the redo's 3b.
  - **3b's three moves: not admitted.** No `d|snippet` row names `3b-02`, `3b-08` or `3b-14` (the list's only snippet
    rows are 125a's). Under 94a ("a snippet a commit is designed to move stops that step and comes to the owner as
    Q-155-7 (the list names no snippet)") and 98a, each stops. **Owner-reserved (O-1):** whether they are admitted
    before 3b runs (79a's form) or asked at the stop (101a/125a's form). Not decided here.
- **Predicted:** `d stop=6 note=183 rows=111716 rc=10` (the 6 = 3 snippets x (ref "not in the list" + prev "the new
  answer is not admitted against the reference")). With design-3b's literal M3/M7 gate: `stop=4`. Each further move:
  `3b-17` +2; any 125a row +2; a B-1 probe DIFF +1; `ff2-arrow-destructured` against `$REF` +1. After an owner
  admission and a v13 list change, with the three conditional rows filed: `d stop=0 note=189` (183 + 3 ref + 3 prev).

### 4.5 Steps e-eval-neg, e-annexb-neg, e-class-neg: no row

- **Key form:** status only. c3a-r's three rows.tsv are byte-equal to `$REF`'s and c2r's [run]:

  | Step | rows | passed | skipped | failed | c3a-r |
  |---|---|---|---|---|---|
  | e-eval-neg | 694 | 660 | 34 | - | 5321421e |
  | e-annexb-neg | 2102 | 1999 | 99 | 4 | b4c9c12e |
  | e-class-neg | 5924 | 5144 | 747 | 33 | da520194 |

- **e-eval-neg:** no Script alias. `direct/global-env-rec-with.js` (L397 original, L398 terser, both `passed`):
  `testcase` evaluates `eval(...)` under `with (o)` in its own body, `o` has no `eval`, so the callee is %eval% (a
  direct eval with Execute's `this`, unchanged); with D-18's gate a plan is built for `testcase` (its `With` lies inside
  it) and the eval code names no `arguments` (WA 0): unmoved. `indirect/global-env-rec-with.js` (L605/L606): indirect,
  no plan. The 192 `var arguments` parameter-initialiser files are refused by the library (115a), before any 3b path.
  **Predicted 694 rows equal to c3a-r, `stop=0 note=0`.**
- **e-annexb-neg:** the 64 alias-reach files (8 direct, 8 indirect, 48 global-code; design-3b 9.5) read their Script
  alias at Script level; site (a) keeps the property storage (3a's read). The 3 `createdynfn-*-comment-params.js` files
  (L51/52, L55/56, L59/60, `passed`) have Static parameters (no `argsList`). The 32 files whose eval code names
  `undefined` keep the base's fold (Inherited). No `with`. **Predicted 2102 rows equal to c3a-r, `stop=0 note=0`,
  with the 16 rows below `passed`.**
- **e-class-neg:** class code is strict: no alias, no `with`, no Dynamic answer from a sloppy eval; the 12 IA files
  assert early errors; the 4 sloppy direct evals outside class bodies are early errors. **Predicted 5924 rows equal to
  c3a-r, `stop=0 note=0`** [inference; never run at any 3b].
- **3a's step-e scan list** (SI-4, SI-6, C-2, SI-3 shapes; `b1/c3a/paper-check-rb6c.md`) concerns 3a's mechanisms, which
  3b leaves (D-06 keeps `arguments` out of the dispatch): carried unchanged into 3b's paper check (L3A-28).

#### 4.5.1 The lost 3b's e-annexb-neg STOP: its rows, its cause, and the reconciled design

- **What happened** (records L403-L416 (the B-1c2r close, rules lines 469-477), L424 (Q-155-7 as asked), L501-L516
  (the B-1c2s judge), L579-L584 (the writer's re-derived e-step predictions)): c3b2 (`940a72da` over the lost R2 `b5869e9b`, over the lost 3a `efc1ecee`) passed a, b, c, d and e-eval-neg;
  e-annexb-neg stopped on 16 rows, `passed -> failed` against the reference, commit 2 and 3a, an away move outside the
  lists (Q-155-7; 83a). The judge's cause: "RS3's new lowering of a Script-level reference to a Script's Annex B alias.
  When the model answers such a reference Global, c3b2 no longer reads the alias's storage ... It now calls
  `JSContext.ResolveIdentifier`, which reads the engine's `globalVars` mirror before the property", which after the
  global-level direct eval "still holds 'first declaration'". e-class-neg was never run at 3b.
- **The 16 rows at commit 3a** (c3a-r/e-annexb-neg/rows.tsv), all `passed`, equal to `$REF` and c2r:

  | File (`test/annexB/language/eval-code/direct/`) | original L | terser L |
  |---|---|---|
  | `global-block-decl-eval-global-existing-block-fn-update.js` | 775 | 776 |
  | `global-if-decl-else-decl-a-eval-global-existing-block-fn-update.js` | 815 | 816 |
  | `global-if-decl-else-decl-b-eval-global-existing-block-fn-update.js` | 855 | 856 |
  | `global-if-decl-else-stmt-eval-global-existing-block-fn-update.js` | 895 | 896 |
  | `global-if-decl-no-else-eval-global-existing-block-fn-update.js` | 935 | 936 |
  | `global-if-stmt-else-decl-eval-global-existing-block-fn-update.js` | 975 | 976 |
  | `global-switch-case-eval-global-existing-block-fn-update.js` | 1015 | 1016 |
  | `global-switch-dflt-eval-global-existing-block-fn-update.js` | 1055 | 1056 |

  Their indirect twins (L1103/1104 ... L1383/1384) and the `func-*`, `function-code` and `global-code`
  `existing-block-fn-update` rows also read `passed` at 3a, as they did at c3b2.
- **Does the reconciled design remove it? Yes, as far as paper shows** [inference]: at real 3a there is no dispatch,
  so the 8 files' Script-level `f` takes the base's walk to VisitProgram's property-backed binding (VisitProgram L283-296,
  `JSVariableBuilder.Property`, unchanged at R2). 3b's dispatch sends a Global (or Dynamic-with-Global-fallback) answer
  for a name in `programAnnexBAliasNames` to that same walk (site (a)), keeps 3a's forwarding in `TryResolveEvalShadow`
  (site (b)) and the fold (site (c)). The list is filled from the model (Script-scope `BlockFunctionAlias` by 59b's
  walk, D-22), and each of the 8 files' `f` is such an alias with no later lexical declaration (design-3b 9.5's scan; the
  writer's "Exactly 8 have a direct eval between the block function and the read, and they are the 8 failing files").
  The Script's compile is not under the eval flag (the eval runs after it; 114a's span starts at the eval's run), so
  `IsScriptAnnexBAliasName` is not switched off (L3A-14).
- **What would bring it back:** an alias list that misses these names (filled for `arguments` only, or a var-scope test
  that is not `Script`), a site (a) gated on `IsStrictMode`, or a Global answer routed before site (a) is consulted.
  Each is a design deviation the code review checks before mk-tree. Under v13 the recurrence reads `e-annexb-neg
  stop=32` (16 ref + 16 prev), a stop to the owner as Q-155-7 (no e path is listed).
- **What it leaves:** the engine's stale mirror (R-3b-12), live at `$REF` already (c3b3-09 field 3), outside the folder
  (83a); R-3b-13's shape (`3b-17`), which no e-step file holds.

## 5. Reference-side moves: admitted and not admitted

| Move at 3b | Admitted by `admit-v13.tsv`? | Allow row (98a) |
|---|---|---|
| a: 1374, b: 700 (two part-C K rows at 2135, 2137), d: 152 commit 1-2 rows, V015 (2259), `ff5/0004` (2149) | yes, unchanged since 3a | none (equal against 3a) |
| d: 125a's 29 snippets (L2304-L2332) | yes, `exact:` at 3a's output; 3b predicts each unchanged | none while unchanged (lv R-1) |
| 79a's four window-1 rows | **no row exists** (89a; spec 2.1) | moot |
| d: `3b-02`, `3b-08`, `3b-14` | **no** | none can be filed (98a's first half fails): **[OWNER] O-1** |
| d: `3b-17` (if it moves) | no | none (unpredicted: 98a's second half fails too): **[OWNER] O-2** |
| c: the timing key on a fail-then-pass | no (STOP rows counted by (lvi)) | none; 90a governs |
| e: any status move | no (no e path listed) | none |

## 6. The allow file (`rb8/allow-prev-3b.tsv`, draft)

- **Data rows: none.** The file is `#` comments only, so `load_allow` reads 0 rows (re-typed: `ALLOW-FORM OK rows=0`).
  Its three CONDITIONAL rows are `#` lines; with the leading `# ` removed they read 3 rows of the five-field form
  (re-typed check: step `d` in STEP_LABELS, key `d|...`, answers differ, design reference present, `(step, key, prev)`
  unique; no backslash, tab or CR inside an answer, so the stored and looked-up forms are equal).
- **Previous answers**, copied by line: `3b-02` c3a-r/d **L310** `sha256:10d7ff0d2055949fe7a5aefded46b616eb60b649ca019af9053a2a144bce9986`;
  `3b-08` **L316** `sha256:26bc4aa6ddcb0afd86662d767c5b8d6de00ba2fd29dee7e69dfb65fca6caf100`; `3b-14` **L322**
  `sha256:80ab619050d49be19ccfdd1ecc3b40552d418e89f926674eb57b94537ce5d976`. Each equals `$REF/d` L310, L316, L322 and
  the RB-2c draft's previous field byte for byte (the draft's "b1/c3a/d" read as `b1/c3a-r/d`).
- **New answers:** the sha256 of `"<name> => <value>\n# exit=0\n"` at design-3b 7.3's value (computed here; equal to
  the RB-2c draft's): `true:fn` `afa2b6db...`, `number` `01e90b26...`, `number` `0d996fd7...`. (The row form was
  checked against c3a-r: the sha of `3b-02`'s recorded `.out.txt` is its row's sum, so v13's normalisation is the
  identity for these outputs.)
- **What 98a requires, read literally:** an allow row only for a predicted move whose new answer is admitted against
  `$REF`. None exists, so 98a requires no row, and a filed row could never be used (prev_judge looks the file up only
  when `ref_ok`). **Recommendation [S]:** list this 0-row file as `A3_ALLOW` before 3b's first launch, so the stage's
  98a reading and its conditional rows are hashed and every step runs under one sum (commit-candidate). *Not taken:*
  (a) no `A3_ALLOW` at all (allowed by run-step L57; leaves the conditional rows unhashed); (b) filing the three rows
  now (they would be unused, and a row a step cannot use reads as a prediction v13 cannot apply).
- **If the owner admits the three (O-1):** a dated text, a v13 list change (as v13 fix 8 did for 125a), then the three
  rows filed un-commented in a new allow file (the retake's, at a new commit folder if 3b has run: (xlix)'s "a retake
  after Q-155-7 uses a new allow file at a new commit folder"). `3b-14`'s new answer holds only with D-18's gate.

## 7. Predicted SUMMARY lines for 3b's first taking

| Step | Derivation from c3a-r | Predicted |
|---|---|---|
| a | 1374 NOTEs, all against `$REF` [run]; none against 2. | `stop=0 note=1374 rows=213926 rc=0` |
| b | 700 NOTEs, all against `$REF`; classify-prev(-k) header-only. | `stop=0 note=700 rows=107196 rc=0`; tests.rc 0 |
| c | 0/0 against `c-35c` and `$REF` (equal). | `stop=0 note=0 rows=7552 rc=0`; on 90a's fail-then-pass `c stop=2 note=0 rc=10`, `c-35c stop=0 note=0 rc=0`, run-step rc 0, label `c -> c-35c` |
| d | 214 NOTEs at c3a-r = 183 against `$REF` + 31 against 2. At 3b: the 183, none against 3a; 6 STOPs. | `stop=6 note=183 rows=111716 rc=10` (`stop=4` with design-3b's literal gate; +2 per further snippet move; +1 per probe STOP) |
| e-eval-neg, e-annexb-neg, e-class-neg | 0/0, equal to `$REF` | `stop=0 note=0`, rows 694, 2102, 5924, if the brief takes them after d's stop; the first taking ends at d under 94a unless O-1 is answered first |

## 8. design-3b's sections 6, 7, 9.5, 10 against these predictions

| design-3b | Stands | Changes |
|---|---|---|
| 6 (step c) | the test's sources hold no `Identifier` reference; R-3b-4 not taken; O(r log r + r·a) | the count: (lvi)'s `stop=2` on a fail-then-pass; the previous folder is `c-35c` |
| 7.3 (answers) | 25 of 27 3a cells; the three designed moves and their 3b values; `3b-17` unpredicted | `3b-10`'s 3a and 3b column `6:function:true:function:function` (119a); `c3b3-09` `2:2:1` at both; `3b-14`'s move conditional on D-18 |
| 7.3's last paragraph (3a's snippets) | unmoved by 3b | "as 3a's design" reads "at c3a-r's rows", 29 of them admitted by 125a; the stop count is 6, not "3 moves" |
| 9.4 (step d) | vectors, bundle probes, eval code's `undefined` | B-1 probes: 85 MATCH plus `ff2-arrow-destructured` read against `$REF` (105a), not "every probe MATCH"; the 100a probe's refusal is the library's (115a) |
| 9.5 (steps e) | 694, 2102, 5924 equal to 3a's; the 16 passed; no toward move | "equal to 3a's observed rows (RB-6)" now reads c3a-r; e-class-neg's figure is no longer only the lost runs' |
| 10 (allow file) | no row under the present rule; three CONDITIONAL rows; 79a not read | previous answers from c3a-r (L310, L316, L322); the rows are comments in a hashed 0-row file (section 6) |

## 9. Owner-reserved points (drafted only; nothing asked) and session points

**O-1 [OWNER] (a 3b snippet move with no admit row, like 101a/125a; a change of what the list admits).** 3b's three
designed moves (`3b-02` `false:undefined` -> `true:fn`, `3b-08` `undefined` -> `number`, `3b-14` `object` -> `number`;
all toward, node = edition) have no admit row. Two precedents differ: 79a (the lost 3b's four toward moves, "Admit them
by row now", before 3b ran) and 101a/125a (3a: "Ask at the stop", then "Admit all 29, retake"). Drafted as
**Q-155-86** (NEXT_Q; Q-155-78, -81, -84 stay drafted, unasked), to be asked only if the session chooses to ask before
3b's first launch:

> Q-155-86 (SJL-15.5 B-1 redo, commit 3b). 3b's reconciled design moves three step-d snippets, each toward the edition
> and equal to node: 3b-02 (an eval method a with object supplies gets that object as this) false:undefined to true:fn;
> 3b-08 (a function whose own direct eval declares var undefined) undefined to number; 3b-14 (an arrow made under a
> with reads arguments in its direct eval) object to number. Their 3a answers are confirmed by commit 3a's records. No
> list row admits a 3b snippet (94a), so under 98a no allow row can admit them and step d would stop on 6 lines. For
> the lost 3b, 79a admitted its toward moves by row before it ran; for 3a, 101a asked at the stop and 125a admitted 29
> and retook all seven steps. How should 3b's three be handled?

Options (recommended first, as the session would draft them): (1) **"Ask at the stop (Recommended)"**: 3b runs with the
0-row allow file, stops at step d on the three (and on any other move), and Q-155-7 carries the observed answers; a
dated text, a v13 list change and a retake follow, as 125a. It reads observed outputs, not designed ones, and leaves
`3b-14`'s dependence on the amended gate to be shown by the run. (2) "Admit the three by row now": a dated text and a
v13 list change before 3b's first launch admit the three at the designed sums; the allow file carries the three rows;
3b runs once; any other answer, or one of these at another sum, stops (79a's form; departs from 101a's). (3) "Hold 3b
for a redesign". *Session recommendation:* do not ask now; 94a's text already sends the stop to the owner, as 101a did,
and the gate for `3b-14` is not yet written.

**O-2 [OWNER] `3b-17` and R-3b-13.** 3b leaves `3b-17` unpredicted; the paper leans to an away move (4.4.4). A move
stops step d with no admit and no allow row. design-3b 3.5 names the remedy it did not take (`GlobalAnswerHasStorage`
true also where the walk finds VisitProgram's Annex B binding, i.e. the bridge's list), calling it a session point;
CI-21 reads it as the owner's, since it reads 53b ("the model's answer") differently. Under "anything an owner answer
fixes read differently" this text treats it as owner-reserved. *Session recommendation:* trace `3b-17` on paper before
mk-tree (CI-21) and state its 3b answer, or record the STOP risk in 3b's paper check; nothing asked now.

**O-3 [OWNER] a 3a-24/3a-37 drift at 3b** ((lv) M-2): an unpredicted step-d STOP and a new question then, from Q-155-86
(or the next free number). Drafted only if it occurs.

**O-4 [OWNER] reading c3b3-09's observed field 3 (`1`, at `$REF` too) as R-3b-12's cause** (L3A-03): a reading after
runs were seen, bearing on an engine fix outside the folder (83a). *Recommendation:* record the value beside R-3b-12,
no cause decided, nothing proposed.

**Session points [S]:**
- **S-1 (allow file form):** a 0-row file with the three conditional rows as comments, listed before 3b's first launch
  (section 6). *Not taken:* no `A3_ALLOW`; filing the three rows now.
- **S-2 (3b-10 and c3b3-09, 119a):** 3b's development expected file, at a new path (117a's pattern; `snippets-3b/
  expected.tsv` not edited), takes `3b-10` `6:function:true:function:function` and `c3b3-09` `2:2:1`, kinds kept DIAG.
  119a directs the re-derivation, so this is not a new reading after runs. *Not taken:* EXPECT kinds (a kind set from
  values read after runs were seen); leaving c3b3-09's fields open (119a asks for them).
- **S-3 (3b-14):** the prediction assumes D-18's offset gate; the RB-8 amendment states it before mk-tree, with
  `3b-14`'s 3b value `number`. *Not taken:* design-3b's wording (no plan for `3b-14`; `stop=4`; the design's own M3/M7
  move would not happen, an undesigned non-move).
- **S-4 (step c's PREDICTION line):** "c stop=0; on 90a's fail-then-pass stop=2, the timing key only, against `$REF`
  and `b1/c3a-r/c-35c`; c-35c stop=0", stamped before its launch's first V13CHECK ((lvi) SI-3). *Not taken:* `stop=1`.
- **S-5 (step d's PREDICTION line):** "d stop=6 note=183: 3b-02, 3b-08, 3b-14 x (ref, prev); 3b-17 unpredicted (+2 if it
  moves); 125a's 29 as reference NOTEs, equal against 3a". *Not taken:* design-3b's uncounted "3 move toward".
- **S-6 (e steps after d's stop):** the brief decides whether the e steps are taken after step d's predicted STOP; this
  text recommends taking them in the same launch (spec 2.7 leaves it to the brief), so Q-155-7 at d carries the e-step
  answers and the lost 3b's e-annexb risk is read at once. *Not taken:* ending the launch at d, as RB-6c did under
  101a (cheaper by three steps; the e-annexb reading then waits for the retake).
