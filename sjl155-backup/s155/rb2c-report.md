######## built
RB-2c update (paper only, no gated step). Both tasks are done and every hash list checks OK. There is no `s155/b1` folder, so no cont list exists, and the dated text was amended in place rather than given a new addendum.

**(1) The probe added under 100a** (all paths under `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1probes/`)
- `de3-param-initialiser-var-arguments` is now in the run set at the edition's answer `"SyntaxError"`. The source is test262@ccaac100 `func-expr-no-pre-existing-arguments-bindings-are-present-declare-arguments.js`, which does `assert.throws(SyntaxError, f)`; I read it in `rb2a/work/t262`. Node v22.23.5 answers `"2"`, and `manifest.tsv` shows that answer beside the edition's.
- The set is now 79 probes. The other five held probes stay in `held-q155-57/`, and its three files were regenerated with that one row removed and a header line citing 100a.
- **Script changes:**
  - `work/defs.py`: the probe's held flag is now False, a new `IN_SET_EDITION = {"de3-param-initialiser-var-arguments": "100a"}` names it, and its basis cites 100a.
  - `work/gen.py`: a probe in the run set may take the edition's answer only if `IN_SET_EDITION` names it. Header lines in `probes-b1.js` and the held file are marked [S].
- I regenerated with `python3 -I work/gen.py`. `node-answers.tsv` came out unchanged.
- **Format check** (new, `work/sim-rb2c-100a/`): the same harness copy with node standing in for the engine gives MATCH 78, DIFF 1. The one DIFF is the new probe (node `"2"` against `"SyntaxError"`), which is the departure 100a records. acorn 8.18.0 parses the program and the probe's eval source. `work/sim/NOTE.txt` gained an [S] note that it still records the old 78-probe check.
- Copies of every file before the change are in `work/pre-rb2c-100a/`. `MANIFEST.sha256` leaves that folder out, as it already leaves out `pre-fix-rb1b`.

| File | Old SHA-256 | New SHA-256 |
|---|---|---|
| `probes/probes-b1.js` | 8ee621cc… | 2ba9fd9ff6ecbe2846ecf483577cdd8f8795a9e60ae7af71544c414a9673f711 |
| `probes/expected.tsv` | 2d284333… | 159407fc4aec76eeaf091fae018f4044062b9a1d86fd380be51844dac8b0dae3 |
| `probes/MANIFEST.sha256` | 56d44888… | 5f89a27d22d1ed2bf95de641e9e7514216af1cc17633a82145b706d585beea43 |
| `manifest.tsv` | a5ef81c0… | 6400069acb1ff1ce09b0c5fda84595811b29926c8d02f45fad6c16e749a02e56 |
| `held-q155-57/probes-held.js` | 40ac8c98… | f8d35ff58df746f4202b111da0e716583fce986cd732185bd5f260bcdda7400d |
| `held-q155-57/expected-held.tsv` | bedbfd4c… | ee5f53fa8e1ef9259b46da0bd99b7574e4a09d355fa97ec79e5343957c112ab7 |
| `held-q155-57/manifest-held.tsv` | 382e7f25… | 5adef4672ce16743a7c92c6a0dd23baac08958de22a155a6f78fb445fa171e31 |
| `work/defs.py` | d5bd2318… | bb1d5a01abade4fbf25ac37f50a23ab174d2fcc54056afc99d8df5b1bafa2b88 |
| `work/gen.py` | 3c0d0b23… | d1d3c143f7ffac1b7a0afcfd8cf0f2c0851458bc82e8127a7e9ab978f33628da |
| `SHA256SUMS` | 5c83905d… | 3d465f1f5483ba310d1b66bcacfde83194c7219197b6889dd74104694a55534b |
| `MANIFEST.sha256` (was 41 entries, now 52) | b194cf21… | 218c3116494404b896b1ecd0154648f9c7c7f12d727cfec0be2bc7cbd43fa532 |

**(2) The dated text amended for 102a**
- The file is `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb2a/dated-2026-12-11-window1-lost.md`. Its SHA-256 went from 5dded9db… to a45d13598a4c2e02b744dda594d7a072447b0c066d4160adc8a180681537ad4e.
- **New section** "The amendment for answer 102a [S]":
  - It quotes 102a verbatim from records L950. The records file's SHA-256 is 0f15d926…, the same as the copy staged for backup.
  - It names y04's surviving text: transcript L1024, text SHA-256 844df8c1…, which I re-cut and re-hashed from `rebuild/src/transcript-extract.txt` (5a3b4c3a…).
  - It names the seven edits, and lists `3a-01` to `3a-08` by file name with the SHA-256 values from `rb2b/snippets-3a/MANIFEST-y04-conditional.sha256`.
  - It says the amendment admits no move: seven of the eight are predicted to move, and under 101a none of those moves is admitted.
- **Narrow [S] edits elsewhere**, each marked "amended for answer 102a": the title, the "Written" paragraph (which gives the old SHA-256 and notes the old text was never logged as fixed), item 3's y04 sentence, "What it does not admit", "How it reads" for K14/y04, and "What it decides". Nothing else of window 1 changed.
- The edit script is `rb2a/work/edit-rb2c-102a/edit.py` (3b58303b…). Run on the copy of the old text, it reproduces the new text byte for byte. That copy, and the old MANIFEST, are in `rb2a/work/pre-rb2c-102a/`.
- `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb2a/MANIFEST.sha256` still has 9 entries, and only the dated text's line changed. Its SHA-256 went from 30bb89e4… to 8847cfa8d6d633ac493f3494d7583fd85e9c6a04db5dfe935dc0a7c31f6f98f1.

**Notes for the session**
- **Records slip:** records L948 gives the RB-2b package as "MANIFEST 34b73721". That is the hash of `rb2b/work/pre-fix-3/MANIFEST.sha256`, the list from before fix round 3. The current `rb2b/MANIFEST.sha256` is 0a244a9e…. The hashes of `3a-01` to `3a-08` are the same in both, so the amendment's citations hold either way.
- **Still to do (outside my write scope):** the eight y04 snippets still have to be merged from `MANIFEST-y04-conditional.sha256` into the step-d snippet manifest in `rb2b`. `3a-01`'s comment still reads "CONDITIONAL on Q-155-59".
- **What this means at step d:** under 99a the new probe will probably DIFF at the reference if the reference answers `"2"` as node does. At the reference that is a REFDIFF plus FLAG; at a commit it stops the step.
- Copies of the old texts were staged for backup in `bkstage/sjl155-records` (dated text 5dded9db…, probe files 8ee621cc… and others). The next backup needs the new versions.
- `NEXT_Q` is still Q-155-61; no question was drafted.

I've written the RB-2c package for 3b. Nothing was built and no gated step ran: I used `python3 -I`, node v22.23.5 and read-only git, and wrote only under `rb2c/`. The package has not been reviewed yet.

**What the design says** (`design-3b.md`, written as a new text dated 2026-12-11, not a reconstruction of the lost texts):
- **Rows:** 3b takes RS1's `GetVariable` half, the rest of RS2 (the `With` entries) and RS3. RS1's `TryResolveBinding` half goes to 3g.
- **New code:** the name-reference map (`MapNameReferences` / `NameReferenceOf`), and `TryGetStaticIdentifierVariable` now chooses each reference's route from the model's answer. The `undefined` fold, `TryResolveEvalShadow` and the `With` handling are written to section 17's rulings.
- **Section 17 rulings carried:** M1, M5 and M7 restored; M2, M3, M4, M6 and M8 kept as revisions.
- **B-1c2s fix carried:** `IsScriptAnnexBAliasName`, and `GlobalAnswerHasStorage` at the three sites (the Global case of `TryGetStorageByKind`, the outer-binding guard in `TryResolveEvalShadow`, the `undefined` fold). One addition of mine: the redone 3a has no `programAnnexBAliasNames` field, so 3b fills it from the model in the constructor.
- **Residuals:** R-3b-12 is recorded as open. The latent update/delete shape is recorded under R-3b-8 and kept at 3a's lowering. R-3b-4 is not taken and is carried to B-1c2b.
- **Step c:** the timing test's sources contain no identifier references, so 3b's per-reference work there is nil. No term is worse than n log n, and 90a governs a fail-then-pass taking.

**E-steps**, re-derived from the pinned tar f58ce791 (sha checked):
- **e-eval:** 694 rows, equal to 3a's.
- **e-annexb:** 2102 rows, equal to 3a's. The 16 rows are predicted to stay passed, as at the reference. My scan's alias reach is 64 files, of which 8 have a Script-level direct eval; this matches the recorded exact reach.
- **e-class:** 5924 rows, equal to 3a's.

**Snippets** (`snippets-3b/`): 23 in all. The 10 c3b3 snippets are written by name and node matches every recorded row (c3b3-09 fields 2 and 3 stay unpredicted). The other 13 are counterparts of the lost 36, written only where a role survives; the mapping table is in section 7.2.
- **Designed moves against 3a: 3**, all toward the edition (`3b-02`, `3b-04`, `3b-08`). Under 94a and 101a's form these stop step d and come to you as Q-155-7.
- I wrote no counterparts for 79a's w06, y03 and w15: the 89a dated text forbids re-writing window-1 programs from their names. Q-155-61 asks whether that should change; it is the only question drafted.

**Other outputs:**
- **B-1 probes:** three proposed, each node-answered and each twinning a snippet.
- **Allow draft:** files no row; the three moves appear only as conditional rows, and 79a's four rows are not read (89a).
- **Commit message draft:** subject starts `SJL-15: `, trailers as a placeholder.

**Open items:**
- **Not done in this package:** the plan log's RB-2c line also names adding the 100a probe and amending the 89a dated text for 102a. My task covered the 3b design only, so both are still open for the session before hashing (F-1 in the response).
- **Least certain predictions:**
  - The 3a answer for `3b-04` (`object`) is an inference.
  - The `dynfn-default-parameter` probe depends on how default parameters reach `argsList`. That is listed as review risk 4.

**Sums (sha256):**
- `MANIFEST.sha256` (44 entries, all OK): 23677d00a154db6e7f9a480ff93754a907fbea2cf6c94dc588a40955a5fa5e93
- `design-3b.md`: c70f612244fbaddeeb7cde1efd9e5dcee8a4d53b57730fd5d23a0f571ae5cb2c
- `SESSION-RESPONSE-rb2c-draft.md`: 79f364905358d78a8eb9e764b66016ca41416de9cf6cbc9f995d13763e596cae
- `allow-prev-3b.draft.tsv`: e4009b155769bfed472d691e333340647a6865df52ad2989484e5a305dbc6550
- `snippets-3b/SHA256SUMS` (26 files): ccca0592246b6a1e17000acea73a08b173572e20b52197866ac95631627b9686
- `snippets-3b/MANIFEST.sha256` (23 `.js` files): a6e7dbefe34c56d388d4e3926ad3c221c6c382c33d5e5ef9f6d75f27ae9d5a49
- `snippets-3b/expected-rows.tsv`: c3be6b964823ef0a3466a4910f9d0b562c015e302956f22a30a336f1f5048f50
- `snippets-3b/expected.tsv`: 4989393a5a4447081c03fac49e1352d65a4575ab98695ccfceeb0d1b5930a63a
- `b1probes-3b/probes-3b.js`: ce7863227679dec15a27849dd907d8740bc1d54a4d734d5ef9630bec5d049f7d
- `b1probes-3b/expected-3b.tsv`: 78f93a8794531120082c19cc5a90eda4c31b5b8dd356b04a322ffc179df75c35
- `b1probes-3b/manifest-3b.tsv`: 1a2f7bfc541a4a1dd6245bf170d2ad73dcf5067aea31c5ad9503876b3cc5ef76

Files are in /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb2c:
- design-3b.md
- SESSION-RESPONSE-rb2c-draft.md
- allow-prev-3b.draft.tsv
- MANIFEST.sha256
- snippets-3b/
- b1probes-3b/
- work/

######## fixed
RB-2c review fix: 27 findings fixed, 4 recorded, 1 owner question

All three folders were fixed and their hash lists regenerated; the `review-*` folders are removed. The only owner question is still Q-155-61, now amended, and NEXT_Q stays Q-155-61. No e-step count changed (694 / 2102 / 5924). The snippet set grew from 23 to 27. There are still 3 designed moves against 3a, but now `3b-02`, `3b-08` and `3b-14`.

Only `python3 -I` and node v22.23.5 ran, plus read-only `git show`/`git grep` at 783e5759. One departure: I checked backup commit `972566af` by decoding its git objects with python straight from the scratch clone `bk/.git`, without running any git command there. Pre-fix copies are in each folder's `work/pre-fix-rb2c/`. My edit scripts are in `/tmp/claude-0/s/800530948112/scratchpad/fixer-rb2c/`.

## Model-soundness lens (rb2c)
1. **Alias the bridge admits but the model refuses** — fixed with option (a). Recorded as new residual R-3b-13 with DIAG snippet `3b-17` (`function:2` at 3a [inference]; unpredicted at 3b). The `IsScriptAnnexBAliasName` comment is rewritten and the bridge/model difference is stated in 3.5. Option (b) is not taken and is put to the session (response decision 16, against 53b).
2. **Wrong source for host argument names** — fixed. They are now the CommonJS and ES module wrapper parameters (`JSModuleContext` L66-67, L1216, L1224); the Function constructor passes none. `argsList` is kept as a field in FastCompiler.cs. `3b-09` and its probe are renamed `3b-09-function-ctor-params-static` / `rs1-function-ctor-params-static` as Static-parameter controls. Risk 4 is closed for the Function constructor, and M6 is stated to have no reach.
   - The reach differs from what the review said: no gated step reaches a CommonJS wrapper. Step b's only Modules class, `ModuleScopeIsolationTests`, loads ES modules only, and step c does not build the Modules tests. So I proposed, as a session point, that 3b's development checks run `Broiler.JavaScript.Modules.Tests` once.
3. **`3b-04`'s 3a answer** — fixed. It is `number` [code], so `3b-04` is now an unmoved control. The captured-with shape is added as `3b-14` (3a `object` [inference, medium] → 3b `number`), which is the M3/M7 designed move.
4. **M3/M7 gate too wide** — fixed. A plan is built only when a With entry comes before the scope of the function that owns `arguments`, and it consults only those with objects. EXPECT control `3b-15` (`object:object`) added. With no owning function (Script level), no plan is built.
5. **Inherited `undefined`** — fixed by keeping the base's fold for Inherited answers, so only `3b-08`'s Dynamic case changes. The two shapes that stay off the edition are recorded in section 5.
6. **Complexity sentence** — fixed: O(r log r + r·a), with a hash set carried to B-1c2b along with R-3b-4.
7. **`NameReferenceOf` mismatch rule** — fixed: 3b's departure from 3a's throwing mismatch is stated with its reason, and the behaviour on "no answer" is named.
8. **Smaller text issues** — fixed:
   - The full caller list is in 3.0. No caller's file changes, so 6 files are declared.
   - The skipped `GetVariable` side effect is noted.
   - 3.4 item 1 now matches the dispatch.
   - With-wrapped alias reads are added to R-3b-12's reach.
   - The single-probe call pattern is specified.

## Predictions lens
1. **100a probe reading** — fixed in rb2a: `design-1-1c.md` 8.1 now says 79 probes and predicts MATCH at the reference and every commit; `design-2.md` step d names the probe. Recorded for the session (outside my folders): the update report's "probably DIFF" note (response F-7) and `rb2b/design-3a.md`'s step-d row.
2. **Host argument names** — same as model-soundness finding 2.
3. **Allow draft** — fixed: fields 3 and 4 hold bare sums and the readable values are in field 5. The file parses with v13's `load_allow`. Its rows are now `3b-02`, `3b-08` and `3b-14`.
4. **e-eval reason** — fixed: `global-env-rec-with.js` builds a plan and is still unmoved. M7's throwing miss is a named risk at steps a, b, c and e-eval.
5. **`undefined` in eval code** — fixed through finding 5 above: the 72 files / 144 rows, the vector and the probes are now unmoved by construction.
6. **`this` control** — fixed: EXPECT `3b-16` (`false:true:number`). 3.4 item 2 says only the argument list's `this` changes. The optional twin probe is not taken.
7. **Complexity** — same as model-soundness finding 6.
8. **c3b3 relabel** — fixed: c3b3-01 to -08 now read "RECORDED inference", the 16 rows observed passing.
9. **Probe count** — fixed: 86 probes to hash (design 8, response F-6).

## Records-and-updates lens
1. **Dated text's "Written" paragraph** — fixed: it now says `5dded9db` was committed at `972566af` (13:47:29Z) and is superseded in place before any redo run. The quote is retagged `972566af:…L950`. The alternative, restoring `5dded9db` and filing a separate addendum, is response decision 19. The "staged for backup" note is corrected in response F-8.
2. **Q-155-61 option 2** — fixed in both files, which are checked identical: it now names the reading of 79a's four rows and 89a's not-taken option "Re-write the sets on paper".
3. **`3b-02` coincidence with w15** — fixed by disclosure in 7.2, the question text and the Notes. The print form is unchanged.
4. **Line-number base** — fixed: all citations now use the b1c2s partial file's own line numbers, stated once in section 0.
5. **Transcript L114** — fixed: labelled as a session summary, content [inference], quoted byte-exact with " / ", and the hand-over marked [open].
6. **Stale response** — fixed: F-1 is rewritten with the update's and the fixer's hashes. Three open items are left for the session, all outside my folders: merging the y04 manifest, removing the "CONDITIONAL on Q-155-59" wording in rb2b, and the L948 records slip (`34b73721` should be `0a244a9e`).
7. **Transcript citations** — fixed: L962, L940, L942.
8. **Inexact quotes** — fixed: quotes are byte-exact, and R-3b-12 is credited "as the CS2 lens worded it and the fixer applied it".
9. **b1probes header** — fixed: the original lines are restored in the held file, `defs.py` and `gen.py` beside the [S] lines. Rerunning `gen.py` on a copy reproduces every generated file byte for byte.
10. **"Seven edits"** — fixed in three places: now "two runs of it through eval and five edits of it".
11. **Decision 3's reason** — fixed: it is the session's re-adoption [S] under 87a.
12. **Writing time** — fixed: written 13:50Z–14:05Z, revised 14:28Z–14:55Z (container clock).
13. **Records gaps** — fixed: "3a's 43 plus y04's eight"; carry-forward 41 is listed and 46 is marked not in force; the rules line 428 residuals are named in section 5.

## Sums (sha256)
**rb2c** (`MANIFEST.sha256`, 48 entries, all OK):
- `MANIFEST.sha256` b92e341588630666743fca1e09dc60c338b3578ce07ec6c055dcd7bbb4b0e8bf
- `design-3b.md` 1006f46293fb84c032576ee18784bdeb512caa90071fc961dfb8062c8ab59bb8
- `SESSION-RESPONSE-rb2c-draft.md` 174f31aeb0c6d05c063c45ac45d22ca0f20d11f6aaf82f8b265897032d84717e
- `allow-prev-3b.draft.tsv` 82d74eb07f8c13cfda8edd0e36c2c824b54905787822b4f95946644cd4db4f45
- `snippets-3b/MANIFEST.sha256` 2f1783493c5d6e08968c85cc16fb5d0e773734dfa8806eb71fb26725a9a9aa2f
- `snippets-3b/SHA256SUMS` b496533151f035d45f2946726cf425c6350286cccb2ff0d3e9adf9faeef74324
- `b1probes-3b/probes-3b.js` c49c09525f625f8de61704e577b5512ebbb1f5f99cba4ca11c8152000d62ab44
- `b1probes-3b/expected-3b.tsv` d65061049ca3ffb1adc070dcb1bee92c1c45ff4151919cad194c502474562d13
- `b1probes-3b/manifest-3b.tsv` 934669c9a1e60bbb71846094825e2a835d8ca016051e1532778a070802ef7204

**b1probes** (`MANIFEST.sha256`, 52 entries, OK):
- `MANIFEST.sha256` d7d0bf7fbd04de98308c8d1ff48be41dc228e872243ca9e103ed5995654f1b0b
- `SHA256SUMS` 5ba290e70dc7828eff97261e514c0a6da9d6b2b29bce41ed4eb6f8bcfd250bfd
- `held-q155-57/probes-held.js` 45af11cffa11e83675db2eac15edfc333ff70e4420aa394e536b6d72bd7299b1
- `work/defs.py` a968ac9c3ab9fc3fa3e878ee2e6843f9c60317b4494f1034118e0549ba4ec986
- `work/gen.py` 9f8354772513699c05e92108e206255d55dd6d2db36bed5e99eb9a24ba7255d4
- The run-set probe files are unchanged (79 probes).

**rb2a** (`MANIFEST.sha256`, 9 entries, OK):
- `MANIFEST.sha256` 43a887de85ac0099db35f9917494ab4ef852be066f65512c24951f87fc94116f
- `dated-2026-12-11-window1-lost.md` e2cfb0d2714146fbc58a8b5d033cd5e5a0ca10e743c033df8010530c42f121b7
- `design-1-1c.md` 6f9cd11ad5b1f7e1a06b49231e91632faae2202b3acb743b9bbef4bd12342cd4
- `design-2.md` 047d7d8d3a241f3700f0add0e4acbdff1ce0c0b1be764d2af7bffb6771feb30b

## Owner question (AskUserQuestion JSON; question 940 chars)
{"questions":[{"header":"Q-155-61","multiSelect":false,"question":"Q-155-61 (SJL-15.5 B-1 redo, commit 3b). 79a admitted four window-1 rows that the lost 3b moved toward the edition: w06-with-eval-before-after and y03-eval-read-with-around-gated (two sets), number:number to number:function, and w15-eval-call-with, false:false to true:fn. 89a records window 1 lost and its admitted rows not read; the 89a dated text forbids new snippets re-written from a window-1 program's name or text, and 102a reversed that for y04 alone. The redone 3b design writes no counterpart of w06, y03 or w15; its own with-and-eval snippets (an eval method a with object supplies; eval code's arguments under with) come from the section-17 mechanisms and the edition. One coincidence: snippet 3b-02's output was chosen to equal the lost 3b-02's recorded true:fn, which is also w15's 79a answer (its 3a answer, false:undefined, differs from w15's false:false). Should counterparts of w06, y03 and w15 be written for 3b's step d?","options":[{"label":"Leave them out (Recommended)","description":"No counterpart; 89a and its dated text stand; 3b's with-and-eval mechanisms are covered by snippets 3b-02 to 3b-05 and 3b-12 to 3b-16. Departs from nothing."},{"label":"Re-derive from 79a's words","description":"Write counterparts of w06, y03 and w15 from 79a's names and answers, without their texts, hashed before RB-4; reads 79a's four rows, which 89a records as not read, and takes 89a's not-taken \"Re-write the sets on paper\" for these three; reverses the dated text for them, as 102a did for y04."},{"label":"Development checks only","description":"Write them for 3b's D1/D2 only, hashed after RB-4, never run at step d; keeps 89a; departs from 94a."}]}]}

The session must also decide response decisions 15 to 19: the Inherited `undefined` fold, R-3b-13's alternative, the M3/M7 gate, running the Modules tests in development checks, and the dated-text supersession.

Files are in /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155:
- rb2c/design-3b.md
- rb2c/SESSION-RESPONSE-rb2c-draft.md
- rb2c/allow-prev-3b.draft.tsv
- rb2c/snippets-3b/
- rb2c/b1probes-3b/
- b1probes/
- rb2a/dated-2026-12-11-window1-lost.md
- rb2a/design-1-1c.md
- rb2a/design-2.md

######## verify
{
 "ok": false,
 "checks": [
  {
   "name": "Lowering per model kind matches the model's source (cited lines)",
   "pass": true,
   "result": "Checked against SemanticModel.cs at 783e5759. Static is L1103-1105 and takes the walk. Dynamic is L1107-1115 and L1350-1367 (DynamicScopes; Fallback never dynamic): any With entry takes the base's walk, and otherwise FallbackKind routes it. Global is L1117-1123 ('ends at the global environment'; only Script, Module and dynamic-function goals answer it) and takes the run-time lookup unless GlobalAnswerHasStorage. A Script alias stays Global at L1199-1201. The bridge/model alias difference matches L593 ('before or after it in the source') against BridgeScopes.cs L30. Inherited is L1125-1135 and keeps the eval-code path and the base fold. The dynamic-function note is L1270-1275. Other code citations hold: FastCompiler.cs L162, L264-295, L287-295; JSModuleContext L66-67, L1216, L1224 (the only argsList passers, by git grep); JSFunction about L1338-1378 (no argsList); VisitIdentifier L312-325, L374-377, L415-429, L434-454; VisitCallExpression L452-457, L466-490; DirectEvalSupport L229, L736-748; JSContext L1598-1622 and L1600-1601; VisitProgram L283-296; FastFunctionScope L983-993; CreateFunction L571-572; JSGlobal L145; VisitUnary L82-86; InternalUpdate L80. The 17-call-site caller list matches git grep exactly. Small line slips are listed under problems."
  },
  {
   "name": "B-1c2s fix present",
   "pass": true,
   "result": "Section 3.5 carries IsScriptAnnexBAliasName and GlobalAnswerHasStorage at exactly sites (a), (b) and (c). It keeps no IsStrictMode gate and no module gate, and fills programAnnexBAliasNames from the model. The quotes are byte-exact against the b1c2s partial file: L4 (cause), L55-95 (sketch), L81-83 (sites), L98 (not-taken) and L229 (R-3b-12 wording). The report line equals the partial line + 26."
  },
  {
   "name": "Section 17 rulings M1-M8 present",
   "pass": true,
   "result": "Section 4's table matches the records line 'M1, M5, M7 RESTORE; M2, M3, M4, M6, M8 REVISE' (reconstruction L393). It also matches run report l.257: 'M1 removed ... M5 narrowed to arguments. M7 is now FunctionFactsOf(s.Function). M2 ..., M3 ..., M6 ... and M8 ... still in the retake source'. Transcript L940, L942, L944, L946, L962 and L1201, and the L114 summary, are quoted byte-exact."
  },
  {
   "name": "Predictions re-derived independently (two per step)",
   "pass": true,
   "result": "Step a: no P move (all six declared files are in the compiler folder); no new throw expected [inference, as the design says]. Step b: parser-sha256 unchanged; no gated reach for IsHostArgumentName (ModuleScopeIsolationTests loads ES modules; closure-suites.txt read at base). Step c: the timing test's sources have no Identifier reference, so r=0 and a=0. For Issue921, g builds a plan whose eval text names no arguments; directWith and w make their function under the with, so no plan. Step d: 3b-02 false:undefined to true:fn and 3b-08 undefined to number, both toward, both re-derived from the base code and EvaluateCall/EvalDeclarationInstantiation; the 3 new probes and the 100a probe MATCH. e-eval 694: my own acorn scan gives WE=1 (global-env-rec-with.js, testcase's own with, so a plan; o has no eval), WA=0, IA=192. e-annexb 2102: my scan gives ALE=8, exactly the 8 global-*-eval-global-existing-block-fn-update.js files. The 3 HA files are Function-constructor Static parameters. e-class 5924: IA=12, WE=0. Rerunning scan3b.js reproduces its outputs byte-identical. The pinned tar matches blob dab6824d, sha f58ce791."
  },
  {
   "name": "16 e-annexb rows predicted passed",
   "pass": true,
   "result": "Confirmed: 8 direct files x 2 variants. The Script-level f answers Global and is in the model's alias list, so site (a) walks to VisitProgram's GlobalValue (the property), as 3a and the reference do. Eval code is unaffected by isDirectEvalCompilation. Design 9.5 and response decision 8 state 'predicted passed, as at the reference (unmoved)'."
  },
  {
   "name": "Snippet answers re-run",
   "pass": true,
   "result": "I ran all 27 snippets with my own node v22.23.5 runner (fresh process each, vm.runInThisContext). Every answer is identical to work/node-answers.tsv and to the node column of expected-rows.tsv. My edition trace agrees with node on every row, so node does not depart from the edition here. expected.tsv equals predicted-3b. The v13 row sums for 3b and 3a are correct on all 27. Totals are 3 toward (3b-02, 3b-08, 3b-14), 23 unmoved and 1 unpredicted (3b-17). Regenerating gen_snippets3b.py, run-node.js, rows3b.py and gen_probes3b.py on copies gives byte-identical snippets-3b/ and b1probes-3b/."
  },
  {
   "name": "Probe set per 100a",
   "pass": true,
   "result": "Against pre-rb2c-100a, the only change is that de3-param-initialiser-var-arguments moves from held to probes/ at the edition's \"SyntaxError\", with node's \"2\" and the pinned test262 file named in manifest.tsv. That gives 79 run-set probes and 5 held, plus the [S] lines. Node answers 2 and the pinned test asserts SyntaxError, so node departs and the edition's answer is used. Rerunning gen.py on a copy reproduces every generated file byte for byte. Total to hash: 79+4+3 = 86. The 3 rb2c probes MATCH through RB-1b's oracle."
  },
  {
   "name": "Dated text per 102a",
   "pass": true,
   "result": "Against pre-rb2c-102a (5dded9db), the amendments are for 102a alone. The quoted 102a text is byte-equal to records L950. The records sha 0f15d926 equals the current file and the copy at 972566af (git objects decoded with python from bk/.git): 972566af is 13:47:29Z and holds rb2a's dated text at 5dded9db, its hash lists and the 78-probe set. All 8 snippet sums equal rb2b/snippets-3a and MANIFEST-y04-conditional. The 'two runs through eval and five edits' wording is exact."
  },
  {
   "name": "Tags sample byte-exact",
   "pass": true,
   "result": "All 27 snippet first lines equal '// SJL-15.5 B-1 redo, commit 3b snippet <name> [S], written 2026-12-11 at RB-2c (paper), after the lost runs were seen.', the exact RB-2b form. probes-3b.js and the allow draft headers follow RB-2b's forms. The design, response and dated amendment carry [S] dated 2026-12-11 and 'after the lost runs were seen'."
  },
  {
   "name": "Allow draft",
   "pass": true,
   "result": "A copy of v13's load_allow parses it: 3 rows, step d, keys d|snippet|3b-02, 3b-08 and 3b-14. Fields 3 and 4 equal sha256('<name> => <value>\\n# exit=0\\n') for the 3a and 3b answers. The rows are marked CONDITIONAL and none is filed, consistent with 94a, 98a and 101a."
  },
  {
   "name": "Questions valid",
   "pass": true,
   "result": "The JSON parses: 1 question, header 'Q-155-61' (8 characters), multiSelect false, question 940 characters, 3 options with the recommended one first. It is identical in the response draft, in the design section 12 text and in the fixer's report. Its facts match 79a (records L200), 89a, 94a and 102a. NEXT_Q stays Q-155-61."
  },
  {
   "name": "MANIFESTs -c OK",
   "pass": true,
   "result": "rb2c 48 OK, rb2c/snippets-3b 27 OK (SHA256SUMS 30 OK), b1probes 52 OK (SHA256SUMS 13 OK), rb2a 9 OK. Every sum the fixer listed matches, including rb2c b92e3415, b1probes d7d0bf7f, rb2a 43a887de and design-3b 1006f462."
  },
  {
   "name": "No model identifier or email",
   "pass": true,
   "result": "Grepping rb2c, b1probes and rb2a (t262 excluded) finds no model name, model ID or email. Trailers are placeholders."
  },
  {
   "name": "Nothing written outside rb2c/, b1probes/, rb2a/",
   "pass": false,
   "result": "Two writes fall outside the three folders. First, /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/scripts/__pycache__/check-step-v13.cpython-313.pyc, created 2026-12-11 14:35:40 by the container clock, inside the fixer's 14:28-14:55 window. It comes from importing check-step-v13.py without -B, is not disclosed, and does not touch v13's MANIFEST, which still checks. Second, the fixer's own scratch folder /tmp/claude-0/s/800530948112/scratchpad/fixer-rb2c/ (born 14:33:26, disclosed). Also present: scratchpad pf3.txt, b1list.txt and b1old.txt at 13:49-13:50, before rb2c existed; not attributable."
  },
  {
   "name": "Repos unchanged",
   "pass": true,
   "result": "broiler.js HEAD 18345e2b and Broiler.VM HEAD 731c0afc. Refs hash, porcelain status (clean) and index/HEAD mtimes are identical before and after this verification."
  }
 ],
 "problems": [
  "A write falls outside the permitted folders: /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/scripts/__pycache__/check-step-v13.cpython-313.pyc was created at 14:35:40Z (container clock), during the RB-2c fix. It comes from importing v13's check-step-v13.py without -B and is not disclosed. The fixer's scratch folder /tmp/claude-0/s/800530948112/scratchpad/fixer-rb2c/ is also outside rb2c/, b1probes/ and rb2a/ (that one is disclosed).",
  "A count is inconsistent with the pinned tar. design-3b.md 3.2 and 9.5 (L230, L675) and response decision 8 say '72 e-annexb files (144 rows) whose direct-eval text names undefined', tagged [RECORDED: RB-2c's predictions review scan]. The families design 9.5 lists add up to 96 files in the pinned tar, and those are exactly the files whose direct-eval string contains 'undefined'. Only 32 files (64 rows) have 'undefined' as an identifier in eval code; 72 is the count of files where it appears only or also inside a string literal. The prediction (unmoved by construction) is unaffected, but the number and its basis need correcting.",
  "Line slips in design-3b.md: TryGetStaticIdentifierVariable is cited as VisitIdentifier.cs L263-285 and its body as 'L265-284', but at 783e5759 the method is L263-288 and the body L265-287. BridgeRequestFor is cited as FastCompiler.cs L125-145 but is L126-146. 'scope.Top.ThisExpression, VisitCallExpression.cs L179-191' should start at L178.",
  "Stale citations in the hashed rb2c/work/gen_snippets3b.py header, which the line-number-base fix missed. 'transcript L1494's report line 235' is wrong: c3b3-09's program is at transcript L1493, which is report line 261 or b1c2s partial L235. 'b1c2s report lines 120-131' is also wrong: those are partial lines, report lines 146-157."
 ],
 "questions_json": "{\"questions\":[{\"header\":\"Q-155-61\",\"multiSelect\":false,\"question\":\"Q-155-61 (SJL-15.5 B-1 redo, commit 3b). 79a admitted four window-1 rows that the lost 3b moved toward the edition: w06-with-eval-before-after and y03-eval-read-with-around-gated (two sets), number:number to number:function, and w15-eval-call-with, false:false to true:fn. 89a records window 1 lost and its admitted rows not read; the 89a dated text forbids new snippets re-written from a window-1 program's name or text, and 102a reversed that for y04 alone. The redone 3b design writes no counterpart of w06, y03 or w15; its own with-and-eval snippets (an eval method a with object supplies; eval code's arguments under with) come from the section-17 mechanisms and the edition. One coincidence: snippet 3b-02's output was chosen to equal the lost 3b-02's recorded true:fn, which is also w15's 79a answer (its 3a answer, false:undefined, differs from w15's false:false). Should counterparts of w06, y03 and w15 be written for 3b's step d?\",\"options\":[{\"label\":\"Leave them out (Recommended)\",\"description\":\"No counterpart; 89a and its dated text stand; 3b's with-and-eval mechanisms are covered by snippets 3b-02 to 3b-05 and 3b-12 to 3b-16. Departs from nothing.\"},{\"label\":\"Re-derive from 79a's words\",\"description\":\"Write counterparts of w06, y03 and w15 from 79a's names and answers, without their texts, hashed before RB-4; reads 79a's four rows, which 89a records as not read, and takes 89a's not-taken \\\"Re-write the sets on paper\\\" for these three; reverses the dated text for them, as 102a did for y04.\"},{\"label\":\"Development checks only\",\"description\":\"Write them for 3b's D1/D2 only, hashed after RB-4, never run at step d; keeps 89a; departs from 94a.\"}]}]}"
}