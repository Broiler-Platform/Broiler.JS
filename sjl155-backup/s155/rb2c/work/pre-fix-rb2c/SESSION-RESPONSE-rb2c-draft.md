# SESSION-RESPONSE (DRAFT), stage RB-2c of the SJL-15.5 B-1 redo: commit 3b

**Written 2026-12-11 (from about 16:10Z), paper only, after the lost B-1 runs were seen; a draft, not accepted, and not
yet reviewed** (the RB-2 review under 87a, read-only lenses, a fixer and an independent verifier, follows). It proposes
the session decisions RB-2c's design package needs, each with its recommendation and the alternative not taken, drafts
in full the owner question the design raises (Q-155-61), and reports what bears on other stages. It records nothing and
asks nothing. Nothing was built; no dotnet, `run.sh`, gated script or gate lock ran; neither repository was changed
(read-only `git show`/`git grep`/`git rev-parse`/`git ls-tree` at Broiler.JS `783e5759` and Broiler.VM `731c0afc`);
node v22.23.5 and `python3 -I` ran only under `rb2c/work/` (RB-1b's oracle, prelude and epilogue and RB-2b's node
runner were read, not changed). Nothing was written outside `rb2c/`. No model identifier and no e-mail address appears in
any file; the message draft carries a placeholder where the two trailers go.

## The package

All paths under `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb2c/` (sums in `MANIFEST.sha256` and the last
section).

| File | What it is |
|---|---|
| `design-3b.md` | 3b's design over the redone 3a: rows, change, section 17's rulings carried, the B-1c2s fix, residuals, step-c reading, snippets, probes, predictions a-e, allow draft, message draft, Q-155-61, risks |
| `snippets-3b/` | 23 snippets (10 c3b3 by name, 13 counterparts by role), `expected.tsv`, `expected-rows.tsv`, `MANIFEST.sha256` (the 23 `.js`), `SHA256SUMS` (26 files) |
| `b1probes-3b/` | three proposed B-1 probes (`probes-3b.js`, `expected-3b.tsv`, `manifest-3b.tsv`) |
| `allow-prev-3b.draft.tsv` | the allow draft under 98a against 3a: no row filed; three CONDITIONAL rows |
| `work/` | `scan3b.js` and `scan-out/` (the e-step reach scan), `gen_snippets3b.py`, `run-node.js` (byte-equal to RB-2b's), `node-answers.tsv`, `rows3b.py`, `gen_probes3b.py`, `check3a-snips.js` and its output, `t262/pin.tar.gz` (the pinned tar as read; its extraction is outside the manifest) |

## Session decisions [S] (recommended first; alternatives not taken recorded)

1. **Labelling.** `design-3b.md` is a new text dated 2026-12-11, written after the lost runs were seen, re-deriving 3b
   from the surviving words; it is not `design-3b.md` `a38f2d1f`, `design-3b-rev.md` `bcd71132` or
   `design-3b-rev2.md` `bfdce6cd`, whose texts are lost. *Not taken:* presenting it as a reconstruction of them.
2. **3b's rows**: RS1's `GetVariable` half (the dispatch on every reference's answer, storage the walk's), the rest of
   RS2 (the `With` entries), RS3 (Global answers to the run-time lookup, except host argument names and a Script's Annex
   B aliases). RS1's `TryResolveBinding` half to 3g (carry-forward 33). *Not taken:* RS1 whole at 3b.
3. **Section 17's rulings carried as accepted at the B-1c2r launch** (rules line 468): M1, M5, M7 RESTORE; M2, M3, M4,
   M6, M8 REVISE; each "governing text" is the redo's own (design 4), the lost texts not applied. *Not taken:* re-ruling
   any M (no new evidence; 88a: words carry as they read).
4. **The B-1c2s fix carried through this fresh paper pass under 83a**: `IsScriptAnnexBAliasName` and
   `GlobalAnswerHasStorage` at sites (a) `TryGetStorageByKind`'s Global case, (b) `TryResolveEvalShadow`'s outer-binding
   guard, (c) the `undefined` fold; no `IsStrictMode` gate; `programAnnexBAliasNames` filled from the model in the
   constructor (59b's walk; the redone 3a has no such field). *Not taken:* trace 2's 16th-path variant; the bridge's
   `AnnexBFunctionNames`; every Global read to `ResolveGlobalVarRead`.
5. **R-3b-12 recorded open** (the fixer's wording: the second cell's origin, compiler or engine, not established; not
   fixed); `c3b3-09` is its DIAG discriminator. *Not taken:* any fix (an outside fix would come back under 83a).
6. **The latent update/delete shape recorded** under R-3b-8 (kept at 3a's lowering; DIAG snippet `3b-10`; no population
   reaches it). *Not taken:* restricting site (a) to `Kind == Global` (needs its own review); leaving it without a
   snippet (the B-1c2s reason, the union bound at 46 files, does not bind the redo).
7. **R-3b-4's performance revision not taken; carried to B-1c2b.** 3b keeps the lost candidate's sorted map and binary
   search. Step c's reading (design 6): the timing test's sources hold no identifier reference, so 3b's per-reference work
   is nil there; no term worse than n log n; 90a governs a fail-then-pass taking.
8. **E-step predictions re-derived from the real populations** (reading (viii), 83a; `scan3b.js` over the pinned tar
   `f58ce791`): e-eval 694, e-annexb 2102, e-class 5924, each equal row for row to 3a's; **the 16 e-annexb rows predicted
   passed, as at the reference (unmoved)**; the scan's exact alias reach is 64 files, equal to the recorded exact reach.
9. **Snippets (94a)**: the 23 of `snippets-3b/` join the one step-d snippet folder before RB-4, beside RB-1b's, 3a's and
   y04's (102a). **Designed moves against 3a: 3** (`3b-02`, `3b-04`, `3b-08`, all toward); under 94a and 101a's form
   they stop 3b's step d and come to the owner as Q-155-7 with their observed answers. *Not taken:* drafting a
   pre-admission question for them (101a answered that form for 3a; 94a's rule is general).
10. **The lost 36**: counterparts written only where a role survives (7.2): 3b-02, 3b-04 (as `3b-03`), 3b-08 (as
    `3b-05`), 3b-15/16 and 3b-17/18 (as `3b-06`, `3b-07`), 3b-21 (as `3b-01`), d2-18 (as `3b-04`); the rest [LOST];
    3a's residual snippets stand for `c3a2-*`/`c3a3-*`. *Not taken:* new shapes under lost numbers.
11. **No counterpart of 79a's window-1 rows** (89a dated text; Q-155-61 asks). *Not taken:* writing them now (a reversal
    of the dated text only the owner can make, as 102a did for y04).
12. **B-1 probes (95a, 99a)**: three proposed (`rs3-host-argument-names`, `rs2-with-closure-reads-with-object`,
    `rs1-eval-own-var-nested-reader`), each twinning a snippet, each high. *Not taken:* a probe of the Script-alias
    shape (probes run as indirect eval code, which the fix's check does not reach).
13. **The allow file (98a)**: none filed for 3b's step d; three CONDITIONAL rows drafted; 79a's four rows not read (89a).
14. **The message**: drafted without a 79a line (79a's rows not read); subject `SJL-15: `; trailers by placeholder.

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
      "question": "Q-155-61 (SJL-15.5 B-1 redo, commit 3b). 79a admitted four window-1 rows that the lost 3b moved toward the edition: w06-with-eval-before-after and y03-eval-read-with-around-gated (two sets), number:number to number:function, and w15-eval-call-with, false:false to true:fn. 89a records window 1 lost and its admitted rows not read; the 89a dated text forbids new snippets re-written from a window-1 program's name or text, and 102a reversed that for y04 alone. The redone 3b design writes no counterpart of w06, y03 or w15; its own with-and-eval snippets (an eval method a with object supplies; eval code's arguments under with) come from the section-17 mechanisms and the edition. Should counterparts of w06, y03 and w15 be written for 3b's step d?",
      "options": [
        {"label": "Leave them out (Recommended)", "description": "No counterpart; 89a and its dated text stand; 3b's with-and-eval mechanisms are covered by snippets 3b-02 to 3b-05 and 3b-12, 3b-13. Departs from nothing."},
        {"label": "Re-derive from 79a's words", "description": "Write counterparts of w06, y03 and w15 from 79a's names and answers, without their texts, hashed before RB-4; reverses the dated text for these three, as 102a did for y04."},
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

- **F-1 (RB-2c's launch scope).** The plan log's RB-2c line names two further items, "the 100a probe added and the 89a
  dated text amended for 102a before anything is hashed". This package does neither (its task named the 3b design
  only); they remain for the session before the probe and snippet sets are hashed.
- **F-2 (`dynfn-*` probes).** RB-1b's `dynfn-valid-params-body`, `dynfn-default-parameter` and
  `dynfn-generator-constructor` reach `IsHostArgumentName` (design 8, risk 4): predicted MATCH at 3b [inference,
  medium for the default-parameter form]; the review traces how such parameters reach `argsList`.
- **F-3 (3a's snippets at 3b).** `check3a-snips.out`: the 3a and RB-1b snippets 3b reaches (`3a-22`, `3a-02`, `3a-25` to
  `-27`, `s12-offset-key`) are predicted unmoved (design 7.3).
- **F-4 (the scan's counts).** e-annexb's 14 acorn refusals (12 at RB-2b's scan) come from this scan's onlyStrict
  prefix; the 1,051 population and the 64-file reach are unaffected.
- **F-5 (`S-3b-1`, R-3b-11, R-3b-2, F5, X4).** Names only survive; carried by name.

## Carry-forwards touching 3b (proposed; the governing list is the session's)

28 (3b uncommitted) stays open; 32 (R-3b-8) rewritten by design 5; 33 (`TryResolveBinding` with `RecordDeferrability`
and `PredictCaptures` to 3g) kept; 38 (17's texts; R-3b-11 with R-3b-2; R-3b-4 for B-1c2b) kept, 17's texts now design 4;
the B-1c2s draft's 44 (R-3b-12) proposed afresh as in force; 46 (`A3_PREV` for 3c) re-read as the redo's 3b folder once
3b commits; 47 (a lost trace's process note) moot.

## What comes next

The RB-2 review of this package (read-only lenses: records fidelity, design soundness, predictions; a fixer; an
independent verifier), then the session's acceptance, Q-155-61 if the session puts it, the 100a probe and 102a
amendment (F-1), and the hashing of the B-1 probe and step-d snippet sets before RB-4.

## Sums (sha256)

See `MANIFEST.sha256` (this file's own sum is recorded there by the session's re-hash after acceptance; the manifest
written with this draft covers it as written).
