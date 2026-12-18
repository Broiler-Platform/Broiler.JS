# SESSION-RESPONSE (DRAFT), stage RB-2b of the SJL-15.5 B-1 redo: commit 3a

**Written 2026-12-11, paper only, after the lost B-1 runs were seen; a draft, not accepted.** It proposes the session
decisions RB-2b's design package needs, each with its recommendation and the alternative not taken, drafts in full the
owner questions the design raises, and reports what this stage found that bears on other stages. It records nothing and
asks nothing; the session accepts, amends or rejects each item. Nothing was built, no dotnet, `run.sh`, gated script or
gate lock ran, and neither repository was changed (read-only `git show`/`git grep` at Broiler.JS `783e5759` and
`18345e2b`); node v22.23.5 and `python3 -I` ran only under `rb2b/work/design3a/`. No model identifier and no e-mail
address appears in any file of the package: the message draft carries a placeholder where the two trailers go.

## The package

All paths under `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb2b/` (sums in the last section).

| File | What it is |
|---|---|
| `design-3a.md` | the re-derived design of commit 3a [S]: what binds it, its rows, the change (files, members, mechanisms M1-M5, diff sketches), the residual table, the snippets, the B-1 probes it needs, predictions per step a-e against the reference and commit 2 (e steps from the real populations), the allow-file rows under 98a, the commit message draft, three owner points drafted, risks |
| `snippets-3a/` | 32 snippets (`3a-01-y04` ... `3a-32-arrow-eval-shadowed`), `expected.tsv` (devcheck form), `expected-rows.tsv` (the full table), `SHA256SUMS` (all), `MANIFEST.sha256` (the `.js` files, the form v13's run-step reads) |
| `b1probes-3a/` | nine proposed B-1 probes (`probes-3a.js`, `expected-3a.tsv`, `manifest-3a.tsv`), node v22's answers taken with RB-1b's own harness (read only) |
| `allow-prev-3a.draft.tsv` | the draft allow file against commit 2 (two rows admitted by the hashed list; 16 snippet rows conditional on owner point #1) |
| `work/design3a/` | `scan3a.js` (the e-step reach scan) and `scan-out/` (`reach3a.tsv`, `reach3a-summary.json`, `refused-check.txt`); `gen_snippets.py`, `run-node.js`, `node-answers.tsv`; `rows3a.py`; `gen_probes3a.py`; `t262/` (the three populations and `harness/`, extracted from the pinned tar `f58ce791...`) |
| `facts-3a.md`, `code-map-3a.md` | the two readings the design rests on (written earlier in RB-2b; unchanged) |

## Session decisions [S] (recommended first; alternatives not taken recorded)

1. **Labelling.** `design-3a.md` is a new text dated 2026-12-11, written after the lost runs were seen, re-deriving
   3a's design from the surviving records; where it reaches patch 03's mechanism it cites 77a's words, not the lost
   patch. *Not taken:* presenting it, or any snippet, as the lost design or the lost c3a2/c3a3 snippets.
2. **Numbering.** The three owner points are labelled `Q-155-57+ (RB-2b, provisional number) #1` to `#3`; RB-1b has
   drafted its own `Q-155-57` (`s155/b1probes/held-q155-57/`), so the session numbers both sets when it asks. *Not
   taken:* claiming Q-155-57 to Q-155-59 here.
3. **3a's rows (D-3a-1).** RS2's Dynamic answers with reasons SloppyDirectEval and BlockFunction; FF5's arrow part
   (V015 and vector `ff5/0004`, listed C1 moves); AB1 for the `arguments` alias only (53b's test, 59b's walk); K14's
   family moved by the new lowering (owner point #1). Left: RS1's `GetVariable` half, RS2's `With`, RS3 (3b, as R2's
   records gave them), FF3's materialisation, NE1, AB1's other aliases. *Not taken:* RS2 whole at 3a; NE1's map at 3a.
4. **The typed walk and map (74a).** A `switch` over the 83 public node types with a static exhaustiveness check
   against `SyntaxKind` (a gap throws at the first compile, so no new step-c test is needed); two offset maps
   (references, bindings) holding only Dynamic answers in compact form (no model object retained), a collision
   throwing and a name check on lookup (H-1 to H-3); holder facts carried in commit 2's per-function map. *Not taken:*
   a map of every identifier with a throwing miss (the lowering's synthesised identifiers would refuse programs commit
   2 runs); keeping `Resolution` objects (retention, H-4).
5. **The created binding (M4).** An `EvalShadowVariable` per holder (an arrow, or a function with parameter
   expressions, that the model marks), registered on the holder's frame with the eval shadows and kept out of the
   compile-time overlay; its outer binding is what commit 2 reads at the holder's position, so nothing outside a holder
   moves. *Not taken:* putting it in the overlay (the overlay's read takes a variable's own value, so an uninitialised
   cell would read `undefined`); the global property as the outer binding at program scope.
6. **The tail-call hold (M5), by 77a's words.** A holder that registers frame bindings and whose
   `EnvironmentFacts.DirectEvalOrWithWithin` is true gets a rethrowing catch on its frame-pop try, which blocks tail
   calls there (D-3a-3: the model fact, not a detector). *Not taken:* a narrower predicate (nested functions only);
   closure capture of frame bindings (77a's not-taken escape fix; owner point #3).
7. **Rule (b) (M3).** An arrow's sloppy direct eval, in its parameters or body, declares into the arrow's frame (the
   activation-owner route the base already uses for parameter initialisers). *Not taken:* leaving arrow bodies to the
   enclosing function (V015's `2`, the listed FF5 move's opposite).
8. **The edition column (D-3a-2).** Each K14-shaped expected answer is the clause's trace (B.3.2.1, 9.1.1.1.5, 10.2.11
   step 28) with node v22's answer beside it; node departs on 9 of the 32 snippets, all arrow shapes where V8 hoists a
   `var arguments`. *Not taken:* node's answer as the edition's for those shapes.
9. **Snippets (94a).** 32, hashed before RB-4 into the one step-d snippet folder with RB-1b's `snippets-1-2/` (merged by
   the session, one `MANIFEST.sha256`); `expected.tsv`/`expected-rows.tsv` kept outside that manifest so that a
   reviewed revision of a predicted answer re-hashes no snippet. *Not taken:* putting the expected files under the
   pre-RB-4 hash.
10. **B-1 probes (95a, 99a).** Only shapes where node, the edition and commit 2 agree and 3a must not move them; the
    nine proposed are added to `s155/b1probes/` by the session before the set is hashed, each with the confidence the
    design gives that commit 2 equals node (two "medium"; the session may hold those for the reference's reading).
    *Not taken:* 3a's designed moves as probes (they would DIFF at the reference and at commits 1 to 2, 99a).
11. **The allow file (98a).** Written by the session at RB-6 before 3a's first gated step, each previous answer copied
    from commit 2's `b1/c2/d` rows; a row whose observed previous answer differs from the design's goes back to review.
    *Not taken:* filing the draft's inferred previous answers.
12. **59b's record** goes into R2's README note when R2 is made (59b: "recorded in its cut-over record when that commit
    is made"). *Not taken:* a code comment alone.
13. **The engine fixes written down (77a).** E-1 (global code ends the frame walk), E-2 (a lexically filtered capture
    for closures a holder creates), E-3 (a frame-binding hand-over to the trampoline) are recorded in `design-3a.md`
    section 4 for 3b or later engine work; proposed as a new carry-forward (next free number) once accepted. *Not
    taken:* making any of them in 3a without the owner (77a; owner point #3).

## Owner questions (drafted in full; nothing asked)

### `Q-155-57+ (RB-2b, provisional number) #1`: 3a's designed moves at step d

"SJL-15.5 (commit 3a): 74a designs 3a to move the block-function `arguments` family (K14, 'no row; expected no move')
toward the edition, and FF5's arrow eval with it. The redone design predicts 16 moves of its step-d snippets against
commit 2: 12 toward the edition (y04 `undefined:function` -> `function:function`, as 76a recorded the design and edition
answer; node v22 answers like commit 2 there, since V8 hoists a `var arguments` into such an arrow), and 4 known wrong
answers 77a asked to record (an escaping closure, an indirect eval over a holder's frame twice, deep tail recursion).
94a stops step d on a snippet a commit is designed to move, and 98a allows a move against commit 2 only when admitted
against the reference and predicted, in an allow file written before 3a's first gated step. The admissions 3a ran under
at B-1 (78a/78b, the 2026-12-09 list) are lost. How should these moves be read?"

1. "Admit all by row before 3a (Recommended)": after the design's review, a dated text and companion list written
   before 3a's first gated step admit exactly the 16 rows at their predicted answers, the 12 as the edition's (with the
   clause and node's answer beside each), the 4 as known wrong answers for 3b or later engine work (77a, rules line
   428), as 79a did for 3b; the allow file names them; any other move, or one of them at another answer, stops at
   Q-155-7.
2. "Admit the toward moves only": the 12 are admitted as in option 1; the 4 residual snippets stop step d and come to
   you as Q-155-7 with their answers, as 77a's words say.
3. "Ask at the stop": nothing is admitted before; 3a runs and stops at step d; Q-155-7 then carries the real answers
   (the session's reading R-4 at rules line 399); a dated text and a retake follow.
4. "Leave K14 unmoved at 3a": 3a makes the eval changes only (rows FF5 and RS2's SloppyDirectEval, with V015 and
   `ff5/0004`, which the list admits); the block-function `arguments` lowering and its snippets wait for a later commit.
   Departs from 74a's "a new lowering for the block-function `arguments` binding".

Seen before drafting: 74a, 76a, 77a, 79a, 94a, 95a, 98a, 99a; rules lines 399, 402, 410, 428; transcript L1024; the
recovered report's correction C; node v22's answers; the base's bridge rule. Blocks: 3a's allow file and first gated step
(RB-6); asked after the design's review.

### `Q-155-57+ (RB-2b, provisional number) #2`: y04's surviving text in a snippet that runs at step d

"SJL-15.5 (commit 3a): 3a's development snippets re-take y04's program text (window-1 probe
y04-eval-read-nested-gated.js, surviving byte-exact in the session transcript) and seven diagnostics built on it. Under
94a every snippet hashed before RB-4 also runs at each step d, the reference's included. 89a's dated text (drafted at
RB-2a) says y04's text 'is not taken at step d, as a window-1 probe or as a new B-1 probe' and leaves the development
snippets to the 3a design, and 95a writes K14's B-1 probes 'from the merged words alone (no window-1 name or text)'. May
y04's text run at step d as a 3a snippet?"

1. "Yes, as a named 3a snippet (Recommended)": `3a-01-y04` keeps the text byte-exact and says where it comes from; it is
   a snippet, neither a window-1 probe nor a B-1 probe; it pins the shape 76a and 77a turn on.
2. "Re-derive from the answers' words": the y04 family is rewritten from 76a's and 77a's words alone; the transcript
   text is not used.
3. "Development checks only": the y04 family runs in D1/D2 and not at step d (hashed after RB-4 as a separate
   development set); departs from 94a's "At step d as well".

Seen: 89a, 94a, 95a; the 89a dated-text draft (`rb2a/dated-2026-12-11-window1-lost.md` L188-L189); transcript L1024.
Blocks: the snippet set's hash before RB-4; asked with RB-1b's questions.

### `Q-155-57+ (RB-2b, provisional number) #3`: the residuals' fixes in the redo's 3a

"SJL-15.5 (commit 3a): 77a took patch 03 (in the compiler folder) and recorded three away shapes, writing the engine
fixes down for 3b or later engine work, with 'no change outside the compiler folder now'; not taken were 'Add escape
fix, then retake' and 'Allow an engine fix'. The redone design keeps 77a's choice and predicts the same kinds of wrong
answers (an escaping closure; an indirect eval over a holder's frame, one of them made by the tail-call hold; deep tail
recursion in a holder). Should the redo's 3a fix any of them?"

1. "No, as 77a (Recommended)": 3a stays in the compiler folder with the tail-call hold; E-1 to E-3 are written down for
   3b or later engine work.
2. "The escape fix in the compiler folder": closures a holder creates carry its frame bindings (the compiled code calls
   the engine's existing capture); fixes `3a-15`; the capture takes every frame on the stack, so the review must show no
   closure then reads a caller's eval binding.
3. "The engine fix outside the compiler folder": E-1 in `E/JSContext.cs`; fixes `3a-25` and `3a-27`; a path outside the
   compiler folder in 3a (76a: "it comes back to the owner").
4. "Both 2 and 3".

Seen: 76a, 77a, rules line 428, `code-map-3a.md` 5.3-5.4. Blocks: the candidate's code (RB-6), not the snippet set.

## Findings for the session and other stages

- **F-1 (corrects a reading of RB-2b's own facts).** `facts-3a.md` 5.3 and `code-map-3a.md` section 7 read node's
  `undefined:function` for y04 as a V8 deviation that happens to equal commit 2's recorded answer. The base explains
  the equality: the bridge's Annex B names leave out `arguments` only in a non-arrow function
  (`Broiler.JS/Broiler.JavaScript.Parser/Bridge/BridgeScopes.cs` L27-33, L205 at `783e5759`), so the compiler hoists a
  `var arguments` into such an arrow exactly as V8 does [code; inference on the consequence]. So commit 2's answers on
  K14's arrow shapes are predicted to equal node's (`design-3a.md` 3.5, 5.2).
- **F-2 (RB-1b's B-1 probes).** By the same reading, `blockargs-arrow-non-simple-after` (manifest `"function|fn"`) is
  predicted to throw at the reference and commits 1 to 2 (the base skips the copy-out for a non-simple arrow,
  `C/FastCompiler.cs` L769-774, and the hoisted var stays `undefined`) [inference, medium]: a DIFF at commit 1's step d
  under 99a. It MATCHes at 3a. RB-1b's held `blockargs-arrow-simple`/`-non-simple` (edition answers) would DIFF at the
  reference and commits 1 to 2 and MATCH at 3a. Reported, not changed (RB-1b's files).
- **F-3 (rb2a's sums).** `rb2a/design-2.md` and `rb2a/design-1-1c.md` now hash `97585647...` and `15304225...`, not the
  `31bb930d...`/`7817f294...` of `rb2a/MANIFEST.sha256`: RB-1b updated them to answers 92a-99a after that manifest
  (their own headers say so). This design read the updated texts.
- **F-4 (the step-d snippet folder).** v13 runs one `B1_SNIPPETS` folder with one `MANIFEST.sha256`; RB-1b's
  `snippets-1-2/` is empty today. The session merges RB-1b's, 3a's (and 3b's, from RB-2c) into that folder before it is
  hashed; 3a's snippets then run at the reference and commits 1, 1a and 2 too, predicted unmoved there.
- **F-5 (shared work folder).** Another stage wrote `rb2b/work/y04.js`, `rs2a.js`, `v8dev.js`, `PublicAPI-783e5759.txt` and
  `rb2b/work/facts3a/`; this stage wrote only under `rb2b/work/design3a/`, `rb2b/snippets-3a/`, `rb2b/b1probes-3a/`,
  and the three top-level files named above, and changed no file it did not write.

## Carry-forwards touching 3a

3 (the b1 probes' 12 MATCH at B-1c1b: its evidence is lost; the redo's B-1 probes are new and read under 99a), 25 (o01-o04
toward, outside the list check: lost with window 1; 99a now reads every B-1 probe against its manifest), 30 (B-1c1b's
departures: of a lost stage, not repeated), 41 (`A3_PREV` for 3c: open), 43 (stays discharged); new, proposed: the
engine fixes E-1 to E-3 under 77a (decision 13).

## What comes next

RB-2's review of `design-3a.md` (three read-only lenses, a fixer, an independent verifier) with the snippet and probe
files; owner point #2 asked with RB-1b's questions before RB-4 (it decides what is hashed); the B-1 probe proposals
merged by the session before the probe set is hashed; owner points #1 and #3 after the review, before RB-6.

## Sums (sha256)

Written by this stage (computed after the last edit; the verifier re-computes them):

```text
be6fbc567600216ea062b814c2d9d9461a2b8b1295a78e82e8803a7024657bf7  design-3a.md
6fa021b01d63aa01b83dd9c41a9f45ce183916c7bee51d94cb824b0f94e5f079  allow-prev-3a.draft.tsv
8faabebe94bb22517f8ac333d93923881c8a3c6e31859b7d33bc675e3f9b1e26  snippets-3a/SHA256SUMS
ff94214730a2a98cb5acae13cf5fdd380438aa5852596a98b5b1fffc16c6b86b  snippets-3a/MANIFEST.sha256
5c2dd8e6d3cb18c989006e5b37c2830a8d21e169f51e2f8b206e83e3f595b1e6  snippets-3a/expected.tsv
40b8374d1fbbfcecdda51ddb8bb9c82ef86c77964d51fe2719ee5eff2c1efbde  snippets-3a/expected-rows.tsv
438ba2c9277bbb6d59de9aeb8387a87dc3d720482169b5f51b8de57d13219b0c  b1probes-3a/probes-3a.js
ee4165051ef7f612484e0049afb467e781bdcd2bdd52e25e7c4ce056567bcce4  b1probes-3a/expected-3a.tsv
0d17e4602e9864630288fe4663d056b523fd4c9ce4157e61e0cf8ffd0311ba9e  b1probes-3a/manifest-3a.tsv
f3548372bf23ad5c768b4b082da6c4cd607f067a71586ed7d16d56644a20ebf7  work/design3a/scan3a.js
d0b626a1bab8f14d08d04598a5b2afe474f0f8f758b4b2c8f65ed65b40d458e7  work/design3a/scan-out/reach3a.tsv
e1a5b494e94b91677a46f0fa8526dd05af6bc9eea761d91f048c79bb3707d7fb  work/design3a/scan-out/reach3a-summary.json
5d4a20c22b036c0b2d49f87292ccfe83a782015d32da4a5195de3db5061792b8  work/design3a/scan-out/refused-check.txt
37c86e4282c0c553873eb208f5ef50823392d2dc446488983e38ddf0af5d4c8c  work/design3a/gen_snippets.py
25545466e433de4d47922e8591fc3c5f329dbbe57048898e59235c9061c44e6c  work/design3a/run-node.js
79ac0876615a30532bd45f5be0a40e1ec025bbc71c786e44fe9fe5df7480d62e  work/design3a/node-answers.tsv
a320d355d54a27c1da0eb5bc8dc4f2fee4055796c9784771e0e662487c24f6bd  work/design3a/rows3a.py
ccdb8366b10ddd65786b7a90c1d9a545273c7467f2d42fc292225bc6efe02718  work/design3a/gen_probes3a.py
```

The 32 snippets' own sums are the lines of `snippets-3a/SHA256SUMS`; `snippets-3a/` checks with `sha256sum -c` against both
`SHA256SUMS` and `MANIFEST.sha256` [checked 2026-12-11]. Inputs read: `facts-3a.md` `30583f5b...`, `code-map-3a.md`
`b58c84ea...`, the records file `50d2412b...`, the transcript extract `5a3b4c3a...`, the re-plan draft `2bdb3038...`, the
pinned tar `f58ce791...`.

