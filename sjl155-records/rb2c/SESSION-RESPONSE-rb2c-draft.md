# SESSION-RESPONSE (DRAFT), stage RB-2c of the SJL-15.5 B-1 redo: commit 3b

**Written 2026-12-11 between about 13:50Z and 14:05Z (container clock), paper only, after the lost B-1 runs were seen;
revised [S] by the RB-2 review's fixer between about 14:28Z and 14:55Z (container clock) after three read-only lenses
(model soundness, predictions, records and updates); a draft, not accepted** (the independent verifier follows). It proposes
the session decisions RB-2c's design package needs, each with its recommendation and the alternative not taken, drafts
in full the owner question the design raises (Q-155-61), and reports what bears on other stages. It records nothing and
asks nothing. Nothing was built; no dotnet, `run.sh`, gated script or gate lock ran; neither repository was changed
(read-only `git show`/`git grep`/`git rev-parse`/`git ls-tree` at Broiler.JS `783e5759` and Broiler.VM `731c0afc`);
node v22.23.5 and `python3 -I` ran only under `rb2c/work/` (RB-1b's oracle, prelude and epilogue and RB-2b's node
runner were read, not changed). Nothing was written outside `rb2c/` by the build; the review's fixer also changed
`s155/b1probes/` and `s155/rb2a/` (findings below; pre-fix copies under each folder's `work/pre-fix-rb2c/`). No model identifier and no e-mail address appears in
any file; the message draft carries a placeholder where the two trailers go. **Corrected** [S] at the RB-2 close-out
(2026-12-11) on the verifier's problems: decision 8's e-annexb `undefined` count (design 9.5, 14); F-1's open steps
(i) and (ii) are done for `rb2b/snippets-3a/` by that round (the `rb2b/design-3a.md` wording is not); pre-edit copy
`work/pre-closeout/SESSION-RESPONSE-rb2c-draft.md`.

## The package

All paths under `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb2c/` (sums in `MANIFEST.sha256` and the last
section).

| File | What it is |
|---|---|
| `design-3b.md` | 3b's design over the redone 3a: rows, change, section 17's rulings carried, the B-1c2s fix, residuals, step-c reading, snippets, probes, predictions a-e, allow draft, message draft, Q-155-61, risks |
| `snippets-3b/` | 27 snippets (10 c3b3 by name, 13 counterparts by role, 4 from the review's shapes), `expected.tsv`, `expected-rows.tsv`, `MANIFEST.sha256` (the 27 `.js`), `SHA256SUMS` (30 files) |
| `b1probes-3b/` | three proposed B-1 probes (`probes-3b.js`, `expected-3b.tsv`, `manifest-3b.tsv`) |
| `allow-prev-3b.draft.tsv` | the allow draft under 98a against 3a: no row filed; three CONDITIONAL rows (bare sums) |
| `work/` | `scan3b.js` and `scan-out/` (the e-step reach scan), `gen_snippets3b.py`, `run-node.js` (byte-equal to RB-2b's), `node-answers.tsv`, `rows3b.py`, `gen_probes3b.py`, `check3a-snips.js` and its output, `t262/pin.tar.gz` (the pinned tar as read; its extraction is outside the manifest); `pre-fix-rb2c/` (the review fixer's pre-fix copies, outside the manifest) |

## Session decisions [S] (recommended first; alternatives not taken recorded)

1. **Labelling.** `design-3b.md` is a new text dated 2026-12-11, written after the lost runs were seen, re-deriving 3b
   from the surviving words; it is not `design-3b.md` `a38f2d1f`, `design-3b-rev.md` `bcd71132` or
   `design-3b-rev2.md` `bfdce6cd`, whose texts are lost. *Not taken:* presenting it as a reconstruction of them.
2. **3b's rows**: RS1's `GetVariable` half (the dispatch on every reference's answer, storage the walk's), the rest of
   RS2 (the `With` entries), RS3 (Global answers to the run-time lookup, except host argument names and a Script's Annex
   B aliases). RS1's `TryResolveBinding` half to 3g (carry-forward 33). *Not taken:* RS1 whole at 3b.
3. **Section 17's rulings carried as accepted at the B-1c2r launch** (rules line 468): M1, M5, M7 RESTORE; M2, M3, M4,
   M6, M8 REVISE; each "governing text" is the redo's own (design 4), the lost texts not applied. The session re-adopts
   its line-468 rulings [S] in this re-derivation under 87a (line 468 is a session decision, not an owner answer that
   88a names), and the review may re-rule any of them (it narrowed M3/M7's gate, decision 17). *Not taken:* re-ruling
   any M wholesale (no new evidence against the rulings themselves).
4. **The B-1c2s fix carried through this fresh paper pass under 83a**: `IsScriptAnnexBAliasName` and
   `GlobalAnswerHasStorage` at sites (a) `TryGetStorageByKind`'s Global case, (b) `TryResolveEvalShadow`'s outer-binding
   guard, (c) the `undefined` fold; no `IsStrictMode` gate; `programAnnexBAliasNames` filled from the model in the
   constructor (59b's walk; the redone 3a has no such field); the sketch's first comment rewritten (a list taken from
   the model, design 3.5). *Not taken:* trace 2's 16th-path variant; the bridge's `AnnexBFunctionNames`; every Global
   read to `ResolveGlobalVarRead`.
5. **R-3b-12 recorded open** (the fixer's wording: the second cell's origin, compiler or engine, not established; not
   fixed); `c3b3-09` is its DIAG discriminator. *Not taken:* any fix (an outside fix would come back under 83a).
6. **The latent update/delete shape recorded** under R-3b-8 (kept at 3a's lowering; DIAG snippet `3b-10`; no population
   reaches it). *Not taken:* restricting site (a) to `Kind == Global` (needs its own review); leaving it without a
   snippet (the B-1c2s reason, the union bound at 46 files, does not bind the redo).
7. **R-3b-4's performance revision not taken; carried to B-1c2b.** 3b keeps the lost candidate's sorted map and binary
   search. Step c's reading (design 6): the timing test's sources hold no identifier reference, so 3b's per-reference work
   is nil there; in general O(r log r + r·a) (the alias list scan per Global answer; a hash set goes with R-3b-4 to
   B-1c2b), so 17.8's "no term worse than n log n" is corrected; 90a governs a fail-then-pass taking.
8. **E-step predictions re-derived from the real populations** (reading (viii), 83a; `scan3b.js` over the pinned tar
   `f58ce791`): e-eval 694, e-annexb 2102, e-class 5924, each equal row for row to 3a's; **the 16 e-annexb rows predicted
   passed, as at the reference (unmoved)**; the scan's exact alias reach is 64 files, equal to the recorded exact reach;
   e-eval's `global-env-rec-with.js` builds an inherited-arguments plan (unmoved; M7's miss a named risk); eval code's
   `undefined` (32 e-annexb files, 64 rows, name it as an identifier in eval code; 96 hold it in the eval string;
   recounted at the RB-2 close-out, design 9.5) keeps the base's fold (decision 15).
9. **Snippets (94a)**: the 27 of `snippets-3b/` join the one step-d snippet folder before RB-4, beside RB-1b's, 3a's and
   y04's (102a). **Designed moves against 3a: 3** (`3b-02`, `3b-08`, `3b-14`, all toward; `3b-14`'s 3a answer an
   inference, medium); `3b-17` (DIAG) unpredicted at 3b; under 94a and 101a's form a move stops 3b's step d and comes to
   the owner as Q-155-7 with its observed answers. *Not taken:* drafting a
   pre-admission question for them (101a answered that form for 3a; 94a's rule is general).
10. **The lost 36**: counterparts written only where a role survives (7.2): 3b-02, 3b-04 (as `3b-03`), 3b-08 (as
    `3b-05`), 3b-15/16 and 3b-17/18 (as `3b-06`, `3b-07`), 3b-21 (as `3b-01`), d2-18 (as `3b-14`; `3b-04` became a
    control); the rest [LOST]; `3b-02`'s coincidence with w15's 79a answer disclosed (design 7.2, Q-155-61);
    3a's residual snippets stand for `c3a2-*`/`c3a3-*`. *Not taken:* new shapes under lost numbers.
11. **No counterpart of 79a's window-1 rows** (89a dated text; Q-155-61 asks). *Not taken:* writing them now (a reversal
    of the dated text only the owner can make, as 102a did for y04).
12. **B-1 probes (95a, 99a)**: three proposed (`rs1-function-ctor-params-static`, renamed from
    `rs3-host-argument-names` as a Static-parameter control, `rs2-with-closure-reads-with-object`,
    `rs1-eval-own-var-nested-reader`), each twinning a snippet, each high. *Not taken:* a probe of the Script-alias
    shape (probes run as indirect eval code, which the fix's check does not reach).
13. **The allow file (98a)**: none filed for 3b's step d; three CONDITIONAL rows drafted (`3b-02`, `3b-08`, `3b-14`),
    fields 3 and 4 bare `sha256:<hex>` as v13's `load_allow` compares them, readable answers in field 5; 79a's four rows
    not read (89a).
14. **The message**: drafted without a 79a line (79a's rows not read); subject `SJL-15: `; trailers by placeholder.
15. **Eval code's Inherited `undefined` keeps the base's fold** (design 3.2) [S, review]: only the Dynamic case
    (`3b-08`) changes. *Not taken:* no fold for Inherited answers (moves toward the edition no snippet was designed for:
    a caller's parameter or a with property named `undefined` read by eval code; every `undefined` in eval code a
    run-time lookup).
16. **R-3b-13 recorded** (design 3.5, 5): a Script block function the bridge gives an alias and the model does not
    keeps VisitProgram's binding but, at 3b, its Global answers take the run-time lookup (`globalVars` first); DIAG
    `3b-17`, no population reach. *Not taken* (a session point against 53b): making `GlobalAnswerHasStorage` true for
    any program-scope binding VisitProgram made for an Annex B name (3a's read for every name the compiler holds; it
    reads the bridge's list and departs from the judge's sketch).
17. **M3/M7's gate narrowed** (design 3.4 item 3): a plan only where a `With` entry precedes the owner function's scope,
    consulting only those with objects; no plan where no function owns the call. *Not taken:* "the callee's answer has a
    `With` entry" (it reads an outer with object's `arguments`, away: control `3b-15`).
18. **Host argument names re-attributed** (design 3.1): the CommonJS and ES module wrappers' parameters
    (`JSModuleContext`), not the Function constructor, whose parameters are Static; `argsList` kept as a field; no gated
    step reaches a CommonJS wrapper, so 3b's development checks run `Broiler.JavaScript.Modules.Tests` once [S,
    proposed]. *Not taken:* leaving the host-argument half unchecked until a later stage.
19. **The 89a dated text's pre-amendment version** (`5dded9db`, already committed at backup `972566af`,
    2026-12-11T13:47:29Z): superseded in place by the 102a amendment before any redo run, the text now saying so
    (`rb2a/dated-2026-12-11-window1-lost.md`). *Not taken:* restoring `5dded9db` and filing the amendment as a separate
    dated addendum (the session may still choose it before the reference run).

## Owner questions (drafted in full; nothing asked)

NEXT_Q `Q-155-61`. If asked, NEXT_Q becomes `Q-155-62`. Q-155-7 keeps its number for any step stop; Q-155-39 stays
DEVSTOP_Q.

### Q-155-61: 79a's window-1 shapes and 3b's step-d snippets

**Blocks:** the step-d snippet set's hash (before RB-4).

```json
{
  "questions": [
    {
      "header": "Q-155-61",
      "multiSelect": false,
      "question": "Q-155-61 (SJL-15.5 B-1 redo, commit 3b). 79a admitted four window-1 rows that the lost 3b moved toward the edition: w06-with-eval-before-after and y03-eval-read-with-around-gated (two sets), number:number to number:function, and w15-eval-call-with, false:false to true:fn. 89a records window 1 lost and its admitted rows not read; the 89a dated text forbids new snippets re-written from a window-1 program's name or text, and 102a reversed that for y04 alone. The redone 3b design writes no counterpart of w06, y03 or w15; its own with-and-eval snippets (an eval method a with object supplies; eval code's arguments under with) come from the section-17 mechanisms and the edition. One coincidence: snippet 3b-02's output was chosen to equal the lost 3b-02's recorded true:fn, which is also w15's 79a answer (its 3a answer, false:undefined, differs from w15's false:false). Should counterparts of w06, y03 and w15 be written for 3b's step d?",
      "options": [
        {"label": "Leave them out (Recommended)", "description": "No counterpart; 89a and its dated text stand; 3b's with-and-eval mechanisms are covered by snippets 3b-02 to 3b-05 and 3b-12 to 3b-16. Departs from nothing."},
        {"label": "Re-derive from 79a's words", "description": "Write counterparts of w06, y03 and w15 from 79a's names and answers, without their texts, hashed before RB-4; reads 79a's four rows, which 89a records as not read, and takes 89a's not-taken \"Re-write the sets on paper\" for these three; reverses the dated text for them, as 102a did for y04."},
        {"label": "Development checks only", "description": "Write them for 3b's D1/D2 only, hashed after RB-4, never run at step d; keeps 89a; departs from 94a."}
      ]
    }
  ]
}
```

Seen before drafting: 79a (rules line 447), 89a, 94a, 102a; `rb2a/dated-2026-12-11-window1-lost.md`. What each answer
does: option 1 changes nothing; option 2 adds about three designed step-d moves (each a stop under 94a) and a dated-text
amendment before RB-4; option 3 adds a development-only set hashed after RB-4.

## Findings for the session and other stages

- **F-1 (RB-2c's launch scope: done, with open steps).** The plan log's RB-2c line names "the 100a probe added and the
  89a dated text amended for 102a before anything is hashed". RB-2c's update did both: `s155/b1probes/` holds 79 run-set
  probes, `de3-param-initialiser-var-arguments` at the edition's "SyntaxError" (MANIFEST `218c3116` after the update);
  the dated text was amended (`a45d1359`; rb2a MANIFEST `8847cfa8`). The review's fixer then changed both folders
  (b1probes: the held file's and `defs.py`'s original header lines restored beside their [S] lines, MANIFEST now
  `d7d0bf7f`; the dated text's fixing sentence and records tag corrected and "seven edits" made exact, now `e2cfb0d2`,
  rb2a MANIFEST now `43a887de`). **Still open before RB-4** (the session's): (i) merging
  `rb2b/snippets-3a/MANIFEST-y04-conditional.sha256` into the step-d snippet manifest (102a); (ii) removing the stale
  "CONDITIONAL on Q-155-59" wording in `rb2b/snippets-3a/3a-01-y04.js`'s comment and `rb2b/design-3a.md` 5.1/5.2, then
  re-hashing (outside the folders this fixer may change); (iii) a dated records correction: records L948's "MANIFEST
  34b73721" is `rb2b/work/pre-fix-3/MANIFEST.sha256`, while `rb2b/MANIFEST.sha256` (and the copy at backup `972566af`)
  is `0a244a9e`.
- **F-2 (`dynfn-*` probes).** RB-1b's `dynfn-valid-params-body`, `dynfn-default-parameter` and
  `dynfn-generator-constructor` do not reach `IsHostArgumentName`: `JSFunction.CreateDynamicFunction` compiles a whole
  function expression with no `argsList`, so their parameters are Static (design 3.1, 8): predicted MATCH at 3b, high.
- **F-3 (3a's snippets at 3b).** `check3a-snips.out`: the 3a and RB-1b snippets 3b reaches (`3a-22`, `3a-02`, `3a-25` to
  `-27`, `s12-offset-key`) are predicted unmoved (design 7.3).
- **F-4 (the scan's counts).** e-annexb's 14 acorn refusals (12 at RB-2b's scan) come from this scan's onlyStrict
  prefix; the 1,051 population and the 64-file reach are unaffected.
- **F-5 (`S-3b-1`, R-3b-11, R-3b-2, F5, X4).** Names only survive; carried by name.
- **F-6 (the B-1 probe set to hash).** RB-1b's 79 (`s155/b1probes/probes/`), RB-2b's 4 (`rb2b/b1probes-3a/`) and
  RB-2c's 3 (`rb2c/b1probes-3b/`): **86 probes** once the session merges the 7 into `s155/b1probes/`, regenerates its
  manifest and expected files and re-hashes, before RB-4.
- **F-7 (the 100a probe's reference reading).** Predicted **MATCH at the reference and at every commit** [inference:
  `DirectEvalSupport.cs` L736-748 at `783e5759` refuses a `var arguments` from a direct eval in a non-arrow function's
  parameter initialiser; e-eval-neg, which holds its test262 twin, has no failed row at the lost reference]. The
  update's note that it would "probably DIFF at the reference" is withdrawn; a REFDIFF there would be unexpected and
  goes to the owner. Now stated in `rb2a/design-1-1c.md` 8.1 step d (79 probes) and `rb2a/design-2.md` step d;
  `rb2b/design-3a.md`'s step-d row (outside the folders this fixer may change) should say the same.
- **F-8 (backup).** The pre-amendment dated text (`5dded9db`) and the 78-probe set are already pushed at backup
  `972566af` (2026-12-11T13:47:29Z), not merely staged; the next backup carries the amended text and the 79-probe set
  as superseding them (decision 19).

## Carry-forwards touching 3b (proposed; the governing list is the session's)

28 (3b uncommitted) stays open; 32 (R-3b-8) rewritten by design 5; 33 (`TryResolveBinding` with `RecordDeferrability`
and `PredictCaptures` to 3g) kept; 38 (17's texts; R-3b-11 with R-3b-2; R-3b-4 for B-1c2b) kept, 17's texts now design 4;
41 ("not reached: no 3b commit and no label map"; `A3_PREV` for 3c) kept, not reached: `A3_PREV` for 3c names the
redo's 3b folder once 3b commits; the B-1c2s draft's 44 (R-3b-12) proposed afresh as in force, with R-3b-13 beside it;
46 (`A3_PREV` for 3c is `b1/c3b3`) drafted at B-1c2s and never accepted: not in force, moot (c3b3 never ran); 47 (a lost
trace's process note) moot.

## What comes next

The RB-2 review's independent verifier, then the session's acceptance (decisions 15 to 19 among them), Q-155-61 if the
session puts it, F-1's open steps, the merge of the 7 proposed probes (F-6), and the hashing of the B-1 probe and step-d
snippet sets before RB-4.

## Sums (sha256)

See `MANIFEST.sha256` (this file's own sum is recorded there by the session's re-hash after acceptance; the manifest
written with this draft covers it as written; regenerated by the review's fixer, `work/pre-fix-rb2c/` outside it).
