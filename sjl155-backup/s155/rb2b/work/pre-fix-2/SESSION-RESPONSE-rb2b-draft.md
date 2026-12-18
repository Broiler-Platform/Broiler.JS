# SESSION-RESPONSE (DRAFT), stage RB-2b of the SJL-15.5 B-1 redo: commit 3a

**Written 2026-12-11, paper only, after the lost B-1 runs were seen; a draft, not accepted. Revised the same day by
RB-2b's fixer after the three-lens review** (records fidelity, design soundness, predictions; 29 findings, 28 fixed and
one recorded, `design-3a.md` section 12; the pre-fix files are in `rb2b/work/pre-fix/`). It proposes the session
decisions RB-2b's design package needs, each with its recommendation and the alternative not taken, drafts in full the
owner questions the design raises, and reports what this stage found that bears on other stages. It records nothing and
asks nothing; the session accepts, amends or rejects each item. Nothing was built, no dotnet, `run.sh`, gated script or
gate lock ran, and neither repository was changed (read-only `git show`/`git grep` at Broiler.JS `783e5759` and
`18345e2b`); node v22.23.5 and `python3 -I` ran only under `rb2b/work/`. No model identifier and no e-mail address
appears in any file of the package: the message draft carries a placeholder where the two trailers go.

## The package

All paths under `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb2b/` (sums in `MANIFEST.sha256` and the last
section).

| File | What it is |
|---|---|
| `design-3a.md` | the re-derived design of commit 3a [S]: what binds it, its rows, the change (files, members, mechanisms M1-M5, diff sketches), the residual table, the snippets, the B-1 probes it needs, predictions per step a-e against the reference and commit 2, the allow-file rows under 98a, the commit message draft, three owner points drafted, risks, and the fix record (section 12) |
| `snippets-3a/` | 38 snippets (`3a-01-y04` ... `3a-38-param-named-arguments`), `expected.tsv` (devcheck form), `expected-rows.tsv` (the full table), `SHA256SUMS` (all), `MANIFEST.sha256` (the 30 unconditional `.js` files, the form v13's run-step reads) and `MANIFEST-y04-conditional.sha256` (`3a-01` to `3a-08`, conditional on owner point #2) |
| `b1probes-3a/` | four proposed B-1 probes (`probes-3a.js`, `expected-3a.tsv`, `manifest-3a.tsv`) and five held (`held-3a/`), node v22's answers taken with RB-1b's own harness (read only) |
| `allow-prev-3a.draft.tsv` | the draft allow file against commit 2 (two rows admitted by the hashed list; 22 snippet rows conditional on owner point #1, seven of them also on #2) |
| `facts-3a.md`, `code-map-3a.md` | the two readings the design rests on (written earlier in RB-2b; unchanged) |
| `work/design3a/` | `scan3a.js` and `scan-out/`; `gen_snippets.py`, `run-node.js`, `node-answers.tsv`; `rows3a.py`; `gen_probes3a.py`; `t262/` (from the pinned tar `f58ce791...`) |
| `work/fix/`, `work/review-evidence/`, `work/pre-fix/` | the fixer's re-run of the review's corpus scan with every row listed (`corpus-reach-all.txt`), the review's scratch and scans (moved from `review-*`), and the pre-fix copies with `PRE-FIX.sha256` |

## Session decisions [S] (recommended first; alternatives not taken recorded)

1. **Labelling.** `design-3a.md` is a new text dated 2026-12-11, written after the lost runs were seen, re-deriving
   3a's design from the surviving records; where it reaches patch 03's mechanism it cites 77a's words, not the lost
   patch; residual shapes re-derived from 77a's names, and the design's own residuals R-3a-1 to R-3a-3, are labelled
   [S] wherever they appear. *Not taken:* presenting it, or any snippet, as the lost design or the lost c3a2/c3a3
   snippets.
2. **Numbering.** The three owner points are labelled `Q-155-57+ (RB-2b, provisional number) #1` to `#3`; RB-1b has
   drafted its own `Q-155-57` (`s155/b1probes/held-q155-57/`), so the session numbers both sets when it asks. *Not
   taken:* claiming Q-155-57 to Q-155-59 here.
3. **3a's rows (D-3a-1).** RS2's Dynamic answers with reasons SloppyDirectEval and BlockFunction; FF5's arrow part
   (V015 and vector `ff5/0004`, listed C1 moves); AB1 for the `arguments` alias only (53b's test, 59b's walk); K14's
   family moved by the new lowering, with K1's "an arrow with non-simple parameters" form for the name `arguments`
   (owner point #1). Left: RS1's `GetVariable` half, RS2's `With`, RS3 (3b, as R2's records gave them), FF3's
   materialisation, NE1, AB1's other aliases. *Not taken:* RS2 whole at 3a; NE1's map at 3a.
4. **The typed walk and map (74a).** A `switch` over the 83 public node types with a static exhaustiveness check
   against `SyntaxKind`; two offset maps (references, bindings) holding only Dynamic answers in compact form, a
   collision throwing and a name check on lookup (H-1 to H-3); each entry's reason derived from public members by the
   model's documented rule and checked against `Resolution.Reason`; holder facts in commit 2's per-function map, read
   only after the strict test. *Not taken:* a map of every identifier with a throwing miss; keeping `Resolution`
   objects (retention, H-4); keeping the innermost reason only.
5. **M2: the eval shadow from the model (74a).** `TryResolveEvalShadow` gated by the reference's answer; an arrow's
   Dynamic `arguments` routed in the `arguments` branch before the base's static and materialised routes; no shadow
   for an undeclared name (as the base), which leaves residual R-3a-1 [S]. The base's eval-shadow lowering stands in
   for 74a's "dev8's" lowering, whose text is lost [S]. *Not taken:* lifting the `arguments` exclusion alone (the
   branch returns before it); a shadow with no outer binding (every free global would read `undefined`).
6. **M4: the created binding.** An `EvalShadowVariable` per holder (an arrow, or a function with parameter
   expressions, that the model marks; a non-null alias not of kind `Arguments`), made after the parameters in the body
   scope, one per holder (the eval shadow is the cell where the holder is its own boundary), registered on the holder's
   frame and kept out of the compile-time overlay; its outer binding is what commit 2 reads at the holder's position.
   *Not taken:* the root scope's `arguments` slot (it would replace the parameters' arguments object); putting it in
   the overlay; the global property at program scope (R-3a-3 [S] recorded instead).
7. **M5: the tail-call hold, by 77a's words.** In sloppy code, a holder, or an arrow with a direct eval in its own
   body (the frames rule (b) newly fills), whose `DirectEvalOrWithWithin` is true gets a catch
   `Catch(p, Throw(p, typeof(JSValue)))` on its frame-pop try, which blocks tail calls there. *Not taken:* the first
   draft's "`cs.EvalShadows` non-empty" predicate (it held non-holders such as `ff5/0006`'s function and missed rule
   (b)'s frames); every frame that can receive eval vars, non-arrow functions included; closure capture of frame
   bindings (77a's not-taken escape fix; owner point #3).
8. **M3: rule (b).** An arrow's sloppy direct eval, in its parameters or body, declares into the arrow's frame, decided
   by the arrow's own facts. *Not taken:* leaving arrow bodies to the enclosing function (V015's `2`); the
   compiler-wide `parameterInitializerDepth` as the selector (`3a-35`).
9. **The edition column (D-3a-2).** Each K14-shaped expected answer is the clause's trace (B.3.2.1, 9.1.1.1.5, 10.2.11
   step 28) with node v22's answer beside it; node departs on 10 of the 38 snippets, all arrow shapes where V8 hoists a
   `var arguments`, and the edition sets no answer on 2 more (`3a-24`, `3a-37`, a resource limit). *Not taken:* node's
   answer as the edition's for those shapes.
10. **Snippets (94a).** 38, hashed before RB-4 into the one step-d snippet folder with RB-1b's `snippets-1-2/`
    (merged by the session, one `MANIFEST.sha256`): the 30 of `MANIFEST.sha256` unconditionally, the eight of
    `MANIFEST-y04-conditional.sha256` only as owner point #2 decides; `expected.tsv`/`expected-rows.tsv` kept outside
    the manifests. *Not taken:* putting the expected files under the pre-RB-4 hash; hashing the y04 snippets before #2
    is answered.
11. **B-1 probes (95a, 99a).** Only shapes where node, the edition and commit 2 agree and 3a must not move them; every
    drafted probe twins a snippet, so only the four whose commit-2 answer is high confidence are proposed for
    `s155/b1probes/` before the set is hashed; five are held (`b1probes-3a/held-3a/`: three of medium or medium-high
    confidence, and `rs2-arrow-eval-shadowed-var` and `rs2-arrow-eval-closure`, whose commit-2 answers most likely
    differ from node's). *Not taken:* 3a's designed moves as probes (they would DIFF at the reference and at commits 1
    to 2, 99a); proposing all nine.
12. **The allow file (98a).** Written by the session at RB-6 before 3a's first gated step only if owner point #1 admits
    rows, each previous answer copied from commit 2's `b1/c2/d` rows; a row whose observed previous answer differs from
    the design's goes back to review. *Not taken:* filing the draft's inferred previous answers.
13. **59b's record** goes into R2's README note when R2 is made (59b: "recorded in the cut-over record as a
    composition of public answers"). *Not taken:* a code comment alone.
14. **The engine fixes written down (77a).** E-1 (global code ends the frame walk), E-2 (a lexically filtered capture
    for closures a holder creates; it would also reach R-3a-1 [inference]), E-3 (a frame-binding hand-over to the
    trampoline) are recorded in `design-3a.md` section 4 for 3b or later engine work; proposed as a new carry-forward
    (next free number) once accepted. *Not taken:* making any of them in 3a without the owner (77a; owner point #3).

## Owner questions (drafted in full; nothing asked)

### `Q-155-57+ (RB-2b, provisional number) #1`: 3a's designed moves at step d

> "SJL-15.5 (commit 3a): 74a's route gives 3a 'a new lowering for the block-function `arguments` binding' and says
> 'any remaining move is Q-155-7'. The redone design predicts 22 moves of step-d snippets against commit 2. 16 move
> toward the edition: 15 of 3a's own, among them y04 `undefined:function` -> `function:function`, as 76a recorded the
> design and edition answer (node v22 answers like commit 2 there, since V8 hoists a `var arguments` into such an arrow),
> and one row of RB-1b's `s12-blockargs`, the non-simple arrow form of K1 and K14 (`THROWS TypeError` ->
> `function|fn`). 6 move away: 3 under 77a's residual names, with shapes the redo re-derived (the RS2 escape; the
> program-scope walk twice), and 3 that are the redo design's own (deep tail recursion in a held frame, twice; an
> arrow's eval var read by a closure after the arrow returned). The records give the rule for them: 94a 'a snippet a
> commit is designed to move stops that step and comes to the owner as Q-155-7 (the list names no snippet)'; 77a 'Record
> the three shapes as known wrong answers that go to Q-155-7 at step d'; the session's reading R-4 'Not taken: asking the
> owner to pre-admit the predicted moves'; and K1's and K14's 'no row' entries, 'A move under a K marked no row stops
> the step'. 98a allows a move against commit 2 only when admitted against the reference and predicted, in an allow
> file written before 3a's first gated step. The admissions 3a ran under at B-1 (78a/78b, the 2026-12-09 list) are
> lost. How should these moves be read?"

1. **"Ask at the stop (Recommended)"**: the records' present rule. Nothing is admitted before; 3a runs and stops at
   step d; Q-155-7 then carries the real answers by name (R-4, rules line 399; F9-R's "every known residual by name,
   with its D2 snippet answers", rules line 402); a dated text and a retake follow. Recommended because it departs from
   no surviving word (94a, 74a, 77a, R-4, K1/K14), and because several commit-2 answers here are paper inferences of
   medium confidence (`3a-18`, `3a-32`, `3a-34`, `3a-36`; section 11 risk 7), so an admission written before RB-5
   observes them could name wrong previous answers.
2. **"Admit the toward moves only"**: after the design's review, a dated text and companion list admit the 16 toward
   rows at their predicted (edition) answers, with the clause and node's answer beside each; the 6 away rows stop step
   d and come as Q-155-7 with their answers, as 77a's words say. **Departs** from 94a ("a snippet a commit is designed
   to move stops that step and comes to the owner as Q-155-7"), from 74a ("any remaining move is Q-155-7"), from R-4's
   not-taken ("asking the owner to pre-admit the predicted moves") and, for the moves under K1 and K14, from the list's
   "A move under a K marked **no row** stops the step", for those 16 rows.
3. **"Admit all by row before 3a"**: as option 2, and the 6 away rows admitted as known wrong answers for 3b or later
   engine work. **Departs** as option 2 for all 22 rows, and **also from 77a** for the away rows ("Record the three
   shapes as known wrong answers that go to Q-155-7 at step d"). 79a is no precedent for this: it admitted four rows
   "at their edition answers" only, never a wrong answer, and 89a records 79a's rows as "not read".
4. **"Leave K14 unmoved at 3a"**: 3a makes the eval changes only (rows FF5 and RS2's SloppyDirectEval, with V015 and
   `ff5/0004`, which the list admits); the block-function `arguments` lowering, its snippets and the K1/K14 moves wait
   for a later commit. **Departs** from 74a's "a new lowering for the block-function `arguments` binding".

*Seen before drafting*: 74a, 76a, 77a, 79a, 89a, 94a, 95a, 98a, 99a; rules lines 399, 402, 410, 428; predeclared.md
section 7 (K1, K14 and the K rule) at `18345e2b`; transcript L1024; the recovered report's correction C (3a's 132
previous-commit NOTEs at B-1); node v22's answers (`rb2b/work/design3a/node-answers.tsv`); the base's bridge rule
(`BridgeScopes.cs` L27-33, L205-206). *Blocks*: 3a's allow file and first gated step (RB-6); asked after this design's
review, since options 2 and 3 name its rows. *Interplay*: owner point #2 decides whether 7 of the toward rows (the y04
snippets) run at step d at all; RB-1b's drafted `Q-155-57` (the held B-1 probes where node departs from the edition)
bears on the same family; RB-1b's probe `blockargs-arrow-non-simple-after` would stop commit 1 first (F-2).

### `Q-155-57+ (RB-2b, provisional number) #2`: y04's surviving text in snippets that run at step d

> "SJL-15.5 (commit 3a): eight of 3a's development snippets (`3a-01` to `3a-08`) carry the window-1 probe name `y04`.
> `3a-01` is y04-eval-read-nested-gated.js's program text as the session transcript quotes it at L1024 (byte-equality
> with the lost probe file cannot be proven), and its comment names that file; `3a-02` and `3a-03` embed the same text
> as a string; `3a-04` to `3a-08` are edits of it written from the y04-trace diagnostics' one-line descriptions. Under
> 94a every snippet hashed before RB-4 also runs at each step d, the reference's included. 89a's answer was 'Record lost,
> drop from d' (not taken: 'Hold for a copy'; 'Re-write the sets on paper'). The session's dated text for 89a, drafted
> at RB-2a, reads: 'a new B-1 probe or snippet is written from the correspondence rows, the predeclared list and the
> redo's designs; none is a re-writing of a window-1 program from its surviving name or text (89a's option not taken,
> "Re-write the sets on paper"), none carries a window-1 probe's name, and `y04-eval-read-nested-gated.js`'s surviving
> text is not taken at step d, as a window-1 probe or as a new B-1 probe. This reading is of step d only: it decides
> nothing about the development checks' snippets (the redo's D1/D2 checks), which belong to the 3a design.' It adds: 'a
> window-1 program that reappears (a copy, a re-writing) is not taken at step d under this text; whether it may be is
> the owner's (89a's option not taken, "Hold for a copy")'. 95a writes K14's B-1 probes 'from the merged words alone (no
> window-1 name or text)'. May these eight snippets, or a re-writing of them, run at step d?"

1. **"Yes, as named 3a snippets (Recommended)"**: all eight stay as they are (`3a-01` the transcript's text, `3a-02`
   and `3a-03` embedding it, `3a-04` to `3a-08` edits of it, names with `y04`), merged from
   `MANIFEST-y04-conditional.sha256` into the step-d manifest before RB-4. **Reverses** the dated text's step-d
   reading (a copy and re-writings of a window-1 program, carrying its name, taken at step d) and **touches** 89a's
   not-taken "Hold for a copy" (a transcript copy of one window-1 program taken). Recommended because y04 is the one
   surviving program text that 76a's and 77a's answers turn on, and the rule it would set is narrow (one program, its
   source named).
2. **"Re-derive from the answers' words"**: all eight are re-written from 76a's and 77a's words alone (an outer arrow
   holding a block function `arguments` tail-calls an inner arrow whose nested eval reads `arguments` before and after
   the inner arrow's own block), renamed without `y04` and with no window-1 file name in any comment, and hashed before
   RB-4 in their place; the transcript text is not used. Still **a re-writing** of a window-1 program from its
   surviving description: it **reverses** the dated text's reading ("none is a re-writing of a window-1 program") and
   **touches** 89a's not-taken "Re-write the sets on paper".
3. **"Development checks only"**: all eight stay as named but are hashed after RB-4 as a separate development set,
   run in D1/D2 and never at step d. Keeps the dated text and 89a; **departs** from 94a, whose not-taken was
   "Development checks only" ("snippets hashed before RB-4 run in the development checks and at each step d").

*Seen*: 89a, 94a, 95a; the 89a dated-text draft (`rb2a/dated-2026-12-11-window1-lost.md` L171-184, quoted in full
above); transcript L1024 (the y04 text's sha256 `844df8c1...`). *Blocks*: the snippet set's hash, which must precede
RB-4; so it is asked with RB-1b's questions, before RB-4. Until it is answered, `3a-01` to `3a-08` are conditional
(sections 5.1, 5.3, 7.4) and kept out of `MANIFEST.sha256` (in `MANIFEST-y04-conditional.sha256`).

### `Q-155-57+ (RB-2b, provisional number) #3`: the residuals' fixes in the redo's 3a

> "SJL-15.5 (commit 3a): 77a took patch 03 (in the compiler folder) and recorded three away shapes, writing the engine
> fixes down for 3b or later engine work, with 'no change outside the compiler folder now'; not taken were 'Add escape
> fix, then retake' and 'Allow an engine fix'. 77a recorded the RS2 escape as one for which 'an in-CMP option exists
> that reverses part of patch 01's skip'; patch 01 and that option are lost. The redone design keeps 77a's choice. Its
> away shapes are re-derived [S] from 77a's residual names (an escaping closure; an indirect eval over a holder's frame,
> one of them made by the tail-call hold) and its own [S] residuals (deep tail recursion in a held frame; an arrow's
> eval var read by a closure after the arrow returned). Should the redo's 3a fix any of them?"

1. **"No, as 77a (Recommended)"**: 3a stays in the compiler folder with the tail-call hold; E-1 to E-3 (section 4) are
   written down for 3b or later engine work.
2. **"An escape fix in the compiler folder"** [S: the redo cannot tell what patch 01's skip was, so this is not 77a's
   recorded option; two candidates, the review to choose]: (a) partly reversing M4's exclusion of the created binding
   from the compile-time overlay, so a closure created in a holder sees the binding through the overlay (the frame walk
   is consulted before the overlay, `E/JSContext.cs` L1635-1639, so a live frame still answers first); its cost: the
   overlay reads a variable's own `Value` (L1639), so before the block runs such a closure would read `undefined`, not
   the enclosing binding; or (b) the compiled code calling the engine's existing capture for closures a holder creates
   (`JSFunction.CaptureDirectEvalBindings`), which takes every frame on the stack (`E/CallFrames.cs` L512-529), so the
   review must show no closure then reads a caller's eval binding. Either fixes `3a-15`; (b) would also reach R-3a-1
   (`3a-18`) [inference].
3. **"The engine fix outside the compiler folder"**: E-1 in `E/JSContext.cs` (global code ends the frame walk); fixes
   `3a-25` and `3a-27`; a path outside the compiler folder in 3a (76a: 'it comes back to the owner').
4. **"Both 2 and 3"**.

*Seen*: 76a, 77a, rules line 428, `code-map-3a.md` 5.3-5.4. *Blocks*: the candidate's code (RB-6), not the snippet set.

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
a9755937856f162c2564e44d31c4c9d861a4c0531e3a5a3366b530aed9781527  design-3a.md
5d6f0f4d2f9cf6989d9d5dbf610e2a30d3425c046b2424ce37b2adbac5e5e472  allow-prev-3a.draft.tsv
c4cad53495ed9c363907adafffe4d74dfdbd8de45d492c4e101b7e6d5371bbb2  snippets-3a/SHA256SUMS
4e80b098efaec8f9d07caed8b110c7dcc65a709ed1e2f97dd0a100ee68b9db72  snippets-3a/MANIFEST.sha256
64340a1d7ce6500a8ce5cf5fff611a312f7cc2c18c31bdd91cbc2645f92d18c5  snippets-3a/MANIFEST-y04-conditional.sha256
81b23c2acbe0efaf102d4c66098698eb575b11f16ad5ab913037188c7cc2d207  snippets-3a/expected.tsv
762011bd20e09758422f63fa9a34b3964824de16bd98232322468776af8dcbd0  snippets-3a/expected-rows.tsv
0d5074761b3b82269a2d9ea3059485221eb45c8887e07b1d2df6bf8f4edfd967  b1probes-3a/probes-3a.js
d9f64104ab9c06dc5aab3304f9077cfbb8e30b24e7387ea90c73734b1a2fdcdd  b1probes-3a/expected-3a.tsv
825e3192462b51b76fa6c3d12b82c21bed33771b417ac405f587cc5f36d835be  b1probes-3a/manifest-3a.tsv
ce8d73cd45c1d70da426ecc34bf65e2999b0e6d0ddc1947355937247301a048a  b1probes-3a/held-3a/probes-held-3a.js
835aebe0a4d7da0d8f7ddfcc50b5300521783ebc2fdc405fc07aecc4955b152b  b1probes-3a/held-3a/expected-held-3a.tsv
d94eb7cbecbf8b77356a4ce0ead75c0ad89ebe1b7899d0f75898e5784f868a5b  b1probes-3a/held-3a/manifest-held-3a.tsv
f3548372bf23ad5c768b4b082da6c4cd607f067a71586ed7d16d56644a20ebf7  work/design3a/scan3a.js
d0b626a1bab8f14d08d04598a5b2afe474f0f8f758b4b2c8f65ed65b40d458e7  work/design3a/scan-out/reach3a.tsv
e1a5b494e94b91677a46f0fa8526dd05af6bc9eea761d91f048c79bb3707d7fb  work/design3a/scan-out/reach3a-summary.json
5d4a20c22b036c0b2d49f87292ccfe83a782015d32da4a5195de3db5061792b8  work/design3a/scan-out/refused-check.txt
34b9a803333a4d4067e60075925df23b2468e7c2c0ff155f87566cbf61e5e358  work/design3a/gen_snippets.py
25545466e433de4d47922e8591fc3c5f329dbbe57048898e59235c9061c44e6c  work/design3a/run-node.js
1ccab9f5f1c460d36a6f352f3a459536bac5a73c0388d7144aa196c00d717e5a  work/design3a/node-answers.tsv
d1a0e1d44443c87d3e07ea864135b7402e867967be2ebb3c141d2c677c941ef2  work/design3a/rows3a.py
a7f48af19d1de2c1f7215241680577080ce17d85bd490e2b7321b6903353da4c  work/design3a/gen_probes3a.py
56fb78432bc49b5363c606d8c2ba45e5769cea886d14c972be252372e97e1dce  work/fix/corpusscan-all.js
f17166e729ff51e13b33128edb8cbedcc4e6095ce871c0cf6550b7f65c616367  work/fix/corpus-reach-all.txt
c39e65f88361c8fd876eac95a4be0ac061999866900810650446a977fbf4319a  work/pre-fix/PRE-FIX.sha256
```

The snippets' own sums are the lines of `snippets-3a/SHA256SUMS`; `snippets-3a/` checks with `sha256sum -c` against
`SHA256SUMS`, `MANIFEST.sha256` and `MANIFEST-y04-conditional.sha256` [checked 2026-12-11]. Inputs read: `facts-3a.md`
`30583f5b...`, `code-map-3a.md` `b58c84ea...`, the records file `50d2412b...`, the transcript extract `5a3b4c3a...`, the
re-plan draft `2bdb3038...`, the pinned tar `f58ce791...`, RB-1b's `s12-blockargs.js` `6d33e3f1...`.
