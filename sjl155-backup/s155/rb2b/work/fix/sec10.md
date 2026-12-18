## 10. Owner-reserved points (drafted questions; nothing asked)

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

