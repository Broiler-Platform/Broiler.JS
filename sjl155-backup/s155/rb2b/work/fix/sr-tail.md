## Findings for the session and other stages

- **F-1 (corrects a reading of RB-2b's own facts).** `facts-3a.md` 5.3 and `code-map-3a.md` section 7 read node's
  `undefined:function` for y04 as a V8 deviation that happens to equal commit 2's recorded answer. The base explains
  the equality: the bridge's Annex B names leave out `arguments` only in a non-arrow function
  (`Broiler.JS/Broiler.JavaScript.Parser/Bridge/BridgeScopes.cs` L27-33, L205 at `783e5759`), so the compiler hoists a
  `var arguments` into such an arrow exactly as V8 does [code; inference on the consequence]. So commit 2's answers on
  K14's arrow shapes are predicted to equal node's (`design-3a.md` 3.5, 5.2).
- **F-2 (RB-1b's B-1 probes and snippet; high, from code).** RB-1b's probe `blockargs-arrow-non-simple-after`
  (manifest `"function|fn"`) throws a TypeError at the reference and at commits 1, 1a and 2: the bridge leaves
  `arguments` out of the Annex B names only for non-arrows (`P/Bridge/BridgeScopes.cs` L205-206), `CreateFunction.cs`
  L389-391 hands the names to the body, `VisitBlock.cs` L31-49 makes a root var initialised to `undefined`,
  `FastCompiler.cs` L684-690 binds the declaration block-locally and L769-774 skips the copy-out for a non-simple
  arrow, so after the block the var is `undefined` and `arguments()` throws (all at `783e5759`; design-2 2.3 only swaps
  `HasSimpleParameterList` for model facts). A DIFF at commit 1's step d stops it under 99a; it MATCHes at 3a. **The
  same row of RB-1b's snippet `s12-blockargs`** (`ba-arrow-non-simple-after`, expected `function|fn`) is therefore
  wrong as a D1/D2 expectation at commits 1 and 2 (`THROWS TypeError` there), and its step-d output moves at 3a (a
  conditional allow row, owner point #1). RB-1b's held probes, by the same path: `blockargs-arrow-non-simple` answers
  `"undefined|undefined"` at the reference (node `"undefined|function"`, edition `"object|function"`) and
  `blockargs-arrow-simple` node's `"undefined|function"`; both DIFF at the reference and commits 1 to 2 and MATCH at
  3a. Reported, not changed (RB-1b's files).
- **F-3 (withdrawn).** The first draft said `rb2a/MANIFEST.sha256` no longer matched `rb2a/design-1-1c.md` and
  `rb2a/design-2.md`. That was wrong: the live manifest was re-hashed at 10:52Z (and again at 11:35Z, after RB-1b's
  fixer rewrote both texts at 11:32Z, now `76aa7388...` and `9575c0b5...`) and checks clean; the older sums survive only
  in `rb2a/work/pre-rb1b/` and the backup copies under the 3beedd4f push, which a later backup supersedes. This design
  read the 15304225.../97585647... texts; the fixer diffed the 11:32Z rewrite: nothing in it bears on 3a.
- **F-4 (the step-d snippet folder).** v13 runs one `B1_SNIPPETS` folder with one `MANIFEST.sha256`. RB-1b's
  `snippets-1-2/` holds four snippets, `expected.tsv` and `MANIFEST.sha256` (since 10:44Z, rewritten at 11:30Z; the
  first draft wrongly called it empty). The session merges RB-1b's, 3a's unconditional 30 (and the eight conditional
  ones only under owner point #2's option 1) and 3b's, from RB-2c, into that folder before it is hashed; 3a's snippets
  then run at the reference and commits 1, 1a and 2 too, predicted unmoved there.
- **F-5 (shared work folder).** Another stage wrote `rb2b/work/y04.js`, `rs2a.js`, `v8dev.js`, `PublicAPI-783e5759.txt`
  and `rb2b/work/facts3a/`; this stage wrote only under `rb2b/work/design3a/`, `rb2b/work/fix/`,
  `rb2b/work/review-evidence/`, `rb2b/work/pre-fix/`, `rb2b/snippets-3a/`, `rb2b/b1probes-3a/`, and the top-level files
  named above, and changed no file it did not write. The review's `review-*` folders were moved to
  `rb2b/work/review-evidence/` (the design cites its scans).

## Carry-forwards touching 3a

3 (the b1 probes' 12 MATCH at B-1c1b: its evidence is lost; the redo's B-1 probes are new and read under 99a), 25 (o01-o04
toward, outside the list check: lost with window 1; 99a now reads every B-1 probe against its manifest), 30 (B-1c1b's
departures: of a lost stage, not repeated), 41 (`A3_PREV` for 3c: open), 43 (stays discharged); new, proposed: the
engine fixes E-1 to E-3 under 77a (decision 14).

## What comes next

RB-2's independent verifier of `design-3a.md` with the snippet and probe files; owner point #2 asked with RB-1b's
questions before RB-4 (it decides what is hashed) and F-2 settled with RB-1b before RB-4 (it would stop commit 1); the
four B-1 probe proposals merged by the session before the probe set is hashed; owner points #1 and #3 after the review,
before RB-6.

## Sums (sha256)

Written or revised by this stage (computed after the last edit; `MANIFEST.sha256` at the stage root holds the same
for every file outside `work/`; the verifier re-computes them):

```text
@@SUMS@@
```

The snippets' own sums are the lines of `snippets-3a/SHA256SUMS`; `snippets-3a/` checks with `sha256sum -c` against
`SHA256SUMS`, `MANIFEST.sha256` and `MANIFEST-y04-conditional.sha256` [checked 2026-12-11]. Inputs read: `facts-3a.md`
`30583f5b...`, `code-map-3a.md` `b58c84ea...`, the records file `50d2412b...`, the transcript extract `5a3b4c3a...`, the
re-plan draft `2bdb3038...`, the pinned tar `f58ce791...`, RB-1b's `s12-blockargs.js` `6d33e3f1...`.
