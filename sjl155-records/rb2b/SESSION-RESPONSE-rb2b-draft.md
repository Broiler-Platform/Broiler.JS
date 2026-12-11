# SESSION-RESPONSE (DRAFT), stage RB-2b of the SJL-15.5 B-1 redo: commit 3a

**Written 2026-12-11, paper only, after the lost B-1 runs were seen; a draft, not accepted. Revised the same day by
RB-2b's fixer after the three-lens review** (records fidelity, design soundness, predictions; 29 findings, 28 fixed and
one recorded, `design-3a.md` section 12; the pre-fix files are in `rb2b/work/pre-fix/`). **Revised again the same
day at fix round 2**, after the independent verifier (`ok: false`): its blocking problem (the design's per-entry
reason derivation, `design-3a.md` 3.2, contradicted the model and would have refused every sloppy function or arrow
without parameter expressions that has a body eval) and its two nits are fixed, and the session's numbering is applied:
the three questions are **Q-155-58**, **Q-155-59** and **Q-155-60** (`design-3a.md` section 12.2; pre-round-2 copies in
`rb2b/work/pre-fix-2/`). **Revised a third time the same day at fix round 3**, after the second review (model soundness,
predictions; 11 findings, one blocking, all fixed, one suggestion within MS-1 not taken: `design-3a.md` section 12.3;
pre-round-3 copies in `rb2b/work/pre-fix-3/`): the holder rule is the model's own test (`BlockFunctionAlias`), the
`arguments` route and the holder cell's outer binding follow the model's entries (under `with` too), a function's own
entries for a name it binds keep the base's lowering, and 13 snippets are added. It proposes the session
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
| `design-3a.md` | the re-derived design of commit 3a [S]: what binds it, its rows, the change (files, members, mechanisms M1-M5, diff sketches), the residual table, the snippets, the B-1 probes it needs, predictions per step a-e against the reference and commit 2, the allow-file rows under 98a, the commit message draft, three owner questions drafted (Q-155-58 to Q-155-60), risks, and the fix record (section 12, with 12.2 for fix round 2 and 12.3 for fix round 3) |
| `snippets-3a/` | 51 snippets (`3a-01-y04` ... `3a-51-eval-arrow-in-holder`; `3a-39` to `3a-51` added at fix round 3), `expected.tsv` (devcheck form), `expected-rows.tsv` (the full table), `SHA256SUMS` (all), `MANIFEST.sha256` (the 43 unconditional `.js` files, the form v13's run-step reads) and `MANIFEST-y04-conditional.sha256` (`3a-01` to `3a-08`, conditional on Q-155-59) |
| `b1probes-3a/` | four proposed B-1 probes (`probes-3a.js`, `expected-3a.tsv`, `manifest-3a.tsv`) and five held (`held-3a/`), node v22's answers taken with RB-1b's own harness (read only) |
| `allow-prev-3a.draft.tsv` | the draft allow file against commit 2 (two rows admitted by the hashed list; 29 snippet rows conditional on Q-155-58, seven of them also on Q-155-59) |
| `facts-3a.md`, `code-map-3a.md` | the two readings the design rests on (written earlier in RB-2b; `code-map-3a.md` unchanged; `facts-3a.md` changed at fix round 2 only where it labelled its own draft question, now Q-155-58) |
| `work/design3a/` | `scan3a.js` and `scan-out/`; `gen_snippets.py`, `run-node.js`, `node-answers.tsv`; `rows3a.py`; `gen_probes3a.py`; `t262/` (from the pinned tar `f58ce791...`) |
| `work/fix/`, `work/review-evidence/`, `work/pre-fix/` | the fixer's re-run of the review's corpus scan with every row listed (`corpus-reach-all.txt`), the review's scratch and scans (moved from `review-*`), and the pre-fix copies with `PRE-FIX.sha256` (`work/fix/`'s `owner-qs.md`, `sec10.md`, `sr-head.md` are the first fixer's superseded drafts and keep their old labels) |
| `work/fix3/`, `work/pre-fix-3/` | fix round 3: `trace3.js` (fix round 2's [simulation] extended with the alias kinds, entry mixes and holder facts of `design-3a.md` 3.2, 3.3, 3.5), `run-traces3.sh`, `shapes3.txt` (the second review's shapes) and the traces and summaries, `reasons_tsv3.py`, `questions.py` and `questions-rb2b.json`, the scripted edits of the design (`edit_design_1.py` to `_3.py`) and of this response (`edit_sr.py`, `sums3.py`); the pre-round-3 copies with `PRE-FIX.sha256`. The second review's scratch is in `work/review-evidence/review2-model-soundness/` and `review2-predictions/` (moved unchanged) |
| `work/fix2/`, `work/pre-fix-2/` | fix round 2: `trace-reasons.js` (the [simulation] of the model's dynamic-entry rules, 3.2) with its traces and summaries, `reasons_tsv.py`, `questions.py` and `questions-rb2b.json` (the three questions as AskUserQuestion entries), `DeclarationsWalk-783e5759.cs` (`git show` copy); the pre-round-2 copies with `PRE-FIX.sha256` |

## Session decisions [S] (recommended first; alternatives not taken recorded)

1. **Labelling.** `design-3a.md` is a new text dated 2026-12-11, written after the lost runs were seen, re-deriving
   3a's design from the surviving records; where it reaches patch 03's mechanism it cites 77a's words, not the lost
   patch; residual shapes re-derived from 77a's names, and the design's own residuals R-3a-1 to R-3a-4, are labelled
   [S] wherever they appear. *Not taken:* presenting it, or any snippet, as the lost design or the lost c3a2/c3a3
   snippets.
2. **Numbering** (the session's, applied at fix round 2). NEXT_Q `Q-155-57` is RB-1b's (the node-departing B-1 probes,
   `rb2a/SESSION-RESPONSE-rb2a-draft.md`); RB-2b's three are **Q-155-58** (3a's designed moves at step d), **Q-155-59**
   (y04's text at step d) and **Q-155-60** (the residuals' fixes); NEXT_Q after them is Q-155-61. Each is complete for
   AskUserQuestion as it stands (`work/fix3/questions-rb2b.json`; fix round 3 changed only Q-155-58's counts and its
   option 1's list).
3. **3a's rows (D-3a-1).** RS2's Dynamic answers with reasons SloppyDirectEval and BlockFunction; FF5's arrow part
   (V015 and vector `ff5/0004`, listed C1 moves); AB1 for the `arguments` alias only (53b's test, 59b's walk); K14's
   family moved by the new lowering, with K1's "an arrow with non-simple parameters" form for the name `arguments`
   (Q-155-58). Left: RS1's `GetVariable` half, RS2's `With`, RS3 (3b, as R2's records gave them), FF3's
   materialisation, NE1, AB1's other aliases. *Not taken:* RS2 whole at 3a; NE1's map at 3a.
4. **The typed walk and map (74a).** A `switch` over the 83 public node types with a static exhaustiveness check
   against `SyntaxKind`; two offset maps (references, bindings) holding only Dynamic answers in compact form, a
   collision throwing and a name check on lookup (H-1 to H-3); each entry's reason derived from public members by the
   rule the model's construction gives (corrected at fix round 2: a `Parameters` entry is SloppyDirectEval where
   `DirectEvalInParameters`, or where `DirectEvalInBody` and the function has no parameter expressions; a `Function`
   entry where `DirectEvalInBody`; otherwise BlockFunction, for `arguments` only) and checked against
   `Resolution.Reason`, the walk refusing a disagreement; holder facts in commit 2's per-function map, read
   only after the strict test; a holder is a function or arrow whose block function `arguments` has the model's
   `BlockFunctionAlias` (fix round 3), the derived BlockFunction entries asserted to name only holders. *Not taken:* a map of every identifier with a throwing miss; keeping `Resolution`
   objects (retention, H-4); keeping the innermost reason only.
5. **M2: the eval shadow from the model (74a).** `TryResolveEvalShadow` gated by the reference's answer and checked
   against the model's SloppyDirectEval entries; a Dynamic `arguments` routed in the `arguments` branch by the first
   entry 3a lowers (a holder's cell, or an arrow boundary's eval shadow chained by the model's entries), before
   `TryGetBlockScopedArguments` and the base's routes, and under `with` as the with lookup's fallback (fix round 3);
   a function's own SloppyDirectEval entry for a name its parameters bind keeps the base's lowering (FF4's); no shadow
   for an undeclared name (as the base), which leaves residual R-3a-1 [S]. The base's eval-shadow lowering stands in
   for 74a's "dev8's" lowering, whose text is lost [S]. *Not taken:* lifting the `arguments` exclusion alone (the
   branch returns before it); a shadow with no outer binding (every free global would read `undefined`).
6. **M4: the created binding.** An `EvalShadowVariable` per holder (an arrow, or a function with parameter
   expressions, whose block function `arguments` has the model's `BlockFunctionAlias`; fix round 3, the pre-fix-3
   "non-null alias not of kind `Arguments`" also took existing `var`/`function arguments` declarations), made after the
   parameters in the body scope, one per holder (the eval shadow is the cell where the holder is its own boundary),
   registered on the holder's frame after the parameter initialisers and kept out of the compile-time overlay; its
   outer binding is the one the model's next entry names (an enclosing arrow's eval shadow, another holder's cell, the
   holder's own parameter-level shadow, or the enclosing function's binding; fix round 3, which replaced "what commit 2
   reads at the holder's position").
   *Not taken:* the root scope's `arguments` slot (it would replace the parameters' arguments object); putting it in
   the overlay; the global property at program scope (R-3a-3 [S] recorded instead).
7. **M5: the tail-call hold, by 77a's words.** In sloppy code, a holder, or an arrow with a direct eval in its own
   body (the frames rule (b) newly fills), whose `DirectEvalOrWithWithin` is true gets a catch
   `Catch(p, Throw(p, typeof(JSValue)))` on its frame-pop try, which blocks tail calls there. *Not taken:* the first
   draft's "`cs.EvalShadows` non-empty" predicate (it held non-holders such as `ff5/0006`'s function and missed rule
   (b)'s frames); every frame that can receive eval vars, non-arrow functions included; closure capture of frame
   bindings (77a's not-taken escape fix; Q-155-60).
8. **M3: rule (b).** An arrow's sloppy direct eval, in its parameters or body, declares into the arrow's frame, decided
   by the arrow's own facts. *Not taken:* leaving arrow bodies to the enclosing function (V015's `2`); the
   compiler-wide `parameterInitializerDepth` as the selector (`3a-35`).
9. **The edition column (D-3a-2).** Each K14-shaped expected answer is the clause's trace (B.3.2.1, 9.1.1.1.5, 10.2.11
   step 28) with node v22's answer beside it; node departs on 15 of the 51 snippets, all arrow shapes where V8 hoists a
   `var arguments`, and the edition sets no answer on 2 more (`3a-24`, `3a-37`, a resource limit). *Not taken:* node's
   answer as the edition's for those shapes.
10. **Snippets (94a).** 51, hashed before RB-4 into the one step-d snippet folder with RB-1b's `snippets-1-2/`
    (merged by the session, one `MANIFEST.sha256`): the 43 of `MANIFEST.sha256` unconditionally, the eight of
    `MANIFEST-y04-conditional.sha256` only as Q-155-59 decides; `expected.tsv`/`expected-rows.tsv` kept outside
    the manifests. *Not taken:* putting the expected files under the pre-RB-4 hash; hashing the y04 snippets before
    Q-155-59 is answered.
11. **B-1 probes (95a, 99a).** Only shapes where node, the edition and commit 2 agree and 3a must not move them; every
    drafted probe twins a snippet, so only the four whose commit-2 answer is high confidence are proposed for
    `s155/b1probes/` before the set is hashed; five are held (`b1probes-3a/held-3a/`: three of medium or medium-high
    confidence, and `rs2-arrow-eval-shadowed-var` and `rs2-arrow-eval-closure`, whose commit-2 answers most likely
    differ from node's). *Not taken:* 3a's designed moves as probes (they would DIFF at the reference and at commits 1
    to 2, 99a); proposing all nine.
12. **The allow file (98a).** Written by the session at RB-6 before 3a's first gated step only if Q-155-58 admits
    rows, each previous answer copied from commit 2's `b1/c2/d` rows; a row whose observed previous answer differs from
    the design's goes back to review. *Not taken:* filing the draft's inferred previous answers.
13. **59b's record** goes into R2's README note when R2 is made (59b: "recorded in the cut-over record as a
    composition of public answers"). *Not taken:* a code comment alone.
14. **The engine fixes written down (77a).** E-1 (global code ends the frame walk), E-2 (a lexically filtered capture
    for closures a holder creates; it would also reach R-3a-1 [inference]), E-3 (a frame-binding hand-over to the
    trampoline) are recorded in `design-3a.md` section 4 for 3b or later engine work; proposed as a new carry-forward
    (next free number) once accepted. *Not taken:* making any of them in 3a without the owner (77a; Q-155-60).

## Owner questions (drafted in full; nothing asked)

Numbered by the session at fix round 2 (decision 2): **Q-155-58**, **Q-155-59**, **Q-155-60**. The same text is
`design-3a.md` section 10; both are written from `work/fix3/questions.py`. Each is complete as it stands; the
AskUserQuestion entries (one call can carry all three, or each alone when its Blocks line comes due):

```json
[
 {
  "question": "Q-155-58 (SJL-15.5 B-1 redo, commit 3a). The redone 3a design predicts that 29 step-d snippets move against commit 2. 23 move toward the edition: 22 of 3a's own (among them y04, undefined:function -> function:function, the answer 76a recorded as design and edition) and one row of RB-1b's s12-blockargs (K1/K14's non-simple arrow, THROWS TypeError -> function|fn). 6 move away: 3 re-derived under 77a's residual names (RS2 escape; program-scope walk, twice) and 3 the design's own (deep tail recursion, twice; an arrow's eval var read after it returned). The records' rule: 94a 'a snippet a commit is designed to move stops that step and comes to the owner as Q-155-7'; 77a sends the away shapes to Q-155-7 at step d; K1's and K14's 'no row' moves stop; 98a allows a move only if admitted against the reference and predicted, in an allow file written before 3a's first gated step. B-1's own admissions (78a/78b) are lost. How should the 29 moves be read?",
  "header": "Q-155-58",
  "multiSelect": false,
  "options": [
   {
    "label": "Ask at the stop (Recommended)",
    "description": "Nothing is admitted now: 3a runs, stops at step d, and Q-155-7 then carries the observed answers by name, with a dated text and a retake after. Departs from no record; several commit-2 answers here are still paper inferences (3a-18, 3a-32, 3a-34, 3a-43 to 3a-47)."
   },
   {
    "label": "Admit the toward moves",
    "description": "Before 3a's first gated step a dated text admits the 23 toward rows at their edition answers; the 6 away rows still stop as Q-155-7. For those 23 rows it departs from 94a, from 74a ('any remaining move is Q-155-7'), from R-4 (no pre-admission) and from the K1/K14 'no row' stop."
   },
   {
    "label": "Admit all 29 by row",
    "description": "As the second option, and the 6 away rows are admitted as known wrong answers for 3b or later engine work. Also departs from 77a ('Record the three shapes as known wrong answers that go to Q-155-7 at step d')."
   }
  ]
 },
 {
  "question": "Q-155-59 (SJL-15.5 B-1 redo, commit 3a). Eight of 3a's development snippets (3a-01 to 3a-08) carry the lost window-1 probe name y04: 3a-01 is y04-eval-read-nested-gated.js's program as the session transcript quotes it (L1024; byte-equality with the lost file cannot be proven), 3a-02 and 3a-03 embed that text, and 3a-04 to 3a-08 are edits of it from the y04 diagnostics' one-line descriptions. Under 94a every snippet hashed before RB-4 also runs at each step d. 89a chose 'Record lost, drop from d' (not taken: 'Hold for a copy', 'Re-write the sets on paper'); the session's 89a dated text says y04's surviving text 'is not taken at step d' and that a window-1 program that reappears 'is not taken at step d under this text; whether it may be is the owner's'. May these eight snippets, or a re-writing of them, run at step d?",
  "header": "Q-155-59",
  "multiSelect": false,
  "options": [
   {
    "label": "Yes, as named (Recommended)",
    "description": "All eight join the step-d manifest before RB-4. Reverses the dated text's step-d reading and touches 89a's not-taken 'Hold for a copy'. Recommended: y04 is the one surviving program that 76a and 77a turn on, and the rule is narrow (one program, its source named)."
   },
   {
    "label": "Re-derive from the words",
    "description": "Rewritten from 76a's and 77a's words alone, without y04's name or text, and hashed before RB-4. Still a re-writing of a window-1 program: reverses the dated text and touches 89a's not-taken 'Re-write the sets on paper'."
   },
   {
    "label": "Development checks only",
    "description": "Kept as named for the D1/D2 development checks, hashed after RB-4, never run at step d. Keeps 89a and the dated text; departs from 94a, which did not take 'Development checks only'."
   }
  ]
 },
 {
  "question": "Q-155-60 (SJL-15.5 B-1 redo, commit 3a). 77a kept 3a inside the compiler folder with patch 03 (a tail-call hold), recorded three away shapes as known wrong answers for Q-155-7, and wrote the engine fixes down for 3b or later engine work: 'no change outside the compiler folder now' (not taken: 'Add escape fix, then retake', 'Allow an engine fix'). It noted that for the RS2 escape 'an in-CMP option exists that reverses part of patch 01's skip'; patch 01 and that option are lost. The redone design keeps 77a's choice. Its away snippets: 3a-15 (a closure escaping its holder) and 3a-25, 3a-27 (an indirect eval over a holder's frame), re-derived from 77a's names, and its own 3a-18, 3a-24, 3a-37. Should the redo's 3a fix any of them?",
  "header": "Q-155-60",
  "multiSelect": false,
  "options": [
   {
    "label": "No, as 77a (Recommended)",
    "description": "3a stays in the compiler folder with the tail-call hold; the engine fixes E-1 to E-3 are written down for 3b or later engine work. Departs from nothing."
   },
   {
    "label": "Escape fix in the folder",
    "description": "A new compiler-folder fix for the escape, re-derived because the in-CMP option is lost, reviewed with its predictions before 3a: fixes 3a-15 (one candidate also 3a-18). Departs from 77a's not-taken 'Add escape fix, then retake'."
   },
   {
    "label": "Engine fix outside",
    "description": "E-1 in the engine's JSContext.cs (global code ends the frame walk), fixing 3a-25 and 3a-27: a path outside the compiler folder. Departs from 77a's 'no change outside the compiler folder now'."
   }
  ]
 }
]
```

### Q-155-58 (RB-2b's first question): 3a's designed moves at step d

**Blocks:** 3a's allow file and its first gated step (RB-6). Ask after this design's review (options 2 and 3 name its rows) and before RB-6.

**Question (as asked):**

> Q-155-58 (SJL-15.5 B-1 redo, commit 3a). The redone 3a design predicts that 29 step-d snippets move against commit 2. 23 move toward the edition: 22 of 3a's own (among them y04, undefined:function -> function:function, the answer 76a recorded as design and edition) and one row of RB-1b's s12-blockargs (K1/K14's non-simple arrow, THROWS TypeError -> function|fn). 6 move away: 3 re-derived under 77a's residual names (RS2 escape; program-scope walk, twice) and 3 the design's own (deep tail recursion, twice; an arrow's eval var read after it returned). The records' rule: 94a 'a snippet a commit is designed to move stops that step and comes to the owner as Q-155-7'; 77a sends the away shapes to Q-155-7 at step d; K1's and K14's 'no row' moves stop; 98a allows a move only if admitted against the reference and predicted, in an allow file written before 3a's first gated step. B-1's own admissions (78a/78b) are lost. How should the 29 moves be read?

**Options** (recommended first; label, then description as asked):

1. **"Ask at the stop (Recommended)"**: Nothing is admitted now: 3a runs, stops at step d, and Q-155-7 then carries the observed answers by name, with a dated text and a retake after. Departs from no record; several commit-2 answers here are still paper inferences (3a-18, 3a-32, 3a-34, 3a-43 to 3a-47).
2. **"Admit the toward moves"**: Before 3a's first gated step a dated text admits the 23 toward rows at their edition answers; the 6 away rows still stop as Q-155-7. For those 23 rows it departs from 94a, from 74a ('any remaining move is Q-155-7'), from R-4 (no pre-admission) and from the K1/K14 'no row' stop.
3. **"Admit all 29 by row"**: As the second option, and the 6 away rows are admitted as known wrong answers for 3b or later engine work. Also departs from 77a ('Record the three shapes as known wrong answers that go to Q-155-7 at step d').

**Notes** (not part of the question):

- The departures in full. Option 2 departs from 94a ("a snippet a commit is designed to move stops that step and comes to the owner as Q-155-7"), from 74a ("any remaining move is Q-155-7"), from R-4's not-taken ("asking the owner to pre-admit the predicted moves", rules line 399) and, for the moves under K1 and K14, from predeclared.md section 7's "A move under a K marked **no row** stops the step". Option 3 departs as option 2 for all 29 rows and also from 77a for the away rows. 79a is no precedent for option 3: it admitted four rows "at their edition answers" only, never a wrong answer, and 89a records 79a's rows as "not read".
- Why option 1 is recommended: it departs from no surviving word (94a, 74a, 77a, R-4, K1/K14), and the commit-2 answers marked [inference, medium] in section 5.2 (the moves `3a-18`, `3a-32`, `3a-34` and `3a-43` to `3a-47`; `3a-36`, `3a-41`, `3a-48`, `3a-49` and `3a-50` are predicted unmoved and would move only if commit 2's observed answer differs; section 11 risk 7) are read at RB-4/RB-5 first, so an admission written before RB-5 could name wrong previous answers. Q-155-7 then lists every known residual by name with its D2 snippet answers (F9-R, rules line 402).
- Not offered: "Leave K14 unmoved at 3a" (3a makes only the eval changes, FF5 and RS2's SloppyDirectEval with V015 and `ff5/0004`; the block-function `arguments` lowering waits). It changes 3a's route, not the reading of its moves, and departs from 74a's "a new lowering for the block-function `arguments` binding"; the owner can still give it as a free answer.
- Seen before drafting: 74a, 76a, 77a, 79a, 89a, 94a, 95a, 98a, 99a; rules lines 399, 402, 410, 428; predeclared.md section 7 (K1, K14 and the K rule) at `18345e2b`; transcript L1024; the recovered report's correction C (3a's 132 previous-commit NOTEs at B-1); node v22's answers (`rb2b/work/design3a/node-answers.tsv`); the base's bridge rule (`BridgeScopes.cs` L27-33, L205-206). Interplay: Q-155-59 decides whether 7 of the toward rows (the y04 snippets) run at step d at all; RB-1b's Q-155-57 (the held B-1 probes where node departs from the edition) bears on the same family; RB-1b's probe `blockargs-arrow-non-simple-after` would stop commit 1 first (F-2). The allow draft's conditional rows are labelled `Q-155-58` (and `Q-155-59` for the y04 rows).

### Q-155-59 (RB-2b's second question): y04's surviving text in snippets that run at step d

**Blocks:** the step-d snippet set's hash, which must precede RB-4; ask with RB-1b's Q-155-57, before RB-4. Until answered, `3a-01` to `3a-08` stay out of `snippets-3a/MANIFEST.sha256` (they are in `MANIFEST-y04-conditional.sha256`).

**Question (as asked):**

> Q-155-59 (SJL-15.5 B-1 redo, commit 3a). Eight of 3a's development snippets (3a-01 to 3a-08) carry the lost window-1 probe name y04: 3a-01 is y04-eval-read-nested-gated.js's program as the session transcript quotes it (L1024; byte-equality with the lost file cannot be proven), 3a-02 and 3a-03 embed that text, and 3a-04 to 3a-08 are edits of it from the y04 diagnostics' one-line descriptions. Under 94a every snippet hashed before RB-4 also runs at each step d. 89a chose 'Record lost, drop from d' (not taken: 'Hold for a copy', 'Re-write the sets on paper'); the session's 89a dated text says y04's surviving text 'is not taken at step d' and that a window-1 program that reappears 'is not taken at step d under this text; whether it may be is the owner's'. May these eight snippets, or a re-writing of them, run at step d?

**Options** (recommended first; label, then description as asked):

1. **"Yes, as named (Recommended)"**: All eight join the step-d manifest before RB-4. Reverses the dated text's step-d reading and touches 89a's not-taken 'Hold for a copy'. Recommended: y04 is the one surviving program that 76a and 77a turn on, and the rule is narrow (one program, its source named).
2. **"Re-derive from the words"**: Rewritten from 76a's and 77a's words alone, without y04's name or text, and hashed before RB-4. Still a re-writing of a window-1 program: reverses the dated text and touches 89a's not-taken 'Re-write the sets on paper'.
3. **"Development checks only"**: Kept as named for the D1/D2 development checks, hashed after RB-4, never run at step d. Keeps 89a and the dated text; departs from 94a, which did not take 'Development checks only'.

**Notes** (not part of the question):

- The dated text quoted (`rb2a/dated-2026-12-11-window1-lost.md`, sha256 `5dded9db...`, L174-178 and L185-186): "a new B-1 probe or snippet is written from the correspondence rows, the predeclared list and the redo's designs; none is a re-writing of a window-1 program from its surviving name or text (89a's option not taken, "Re-write the sets on paper"), none carries a window-1 probe's name, and `y04-eval-read-nested-gated.js`'s surviving text is not taken at step d, as a window-1 probe or as a new B-1 probe. This reading is of step d only: it decides nothing about the development checks' snippets (the redo's D1/D2 checks), which belong to the 3a design." and "a window-1 program that reappears (a copy, a re-writing) is not taken at step d under this text; whether it may be is the owner's (89a's option not taken, "Hold for a copy")". 95a writes K14's B-1 probes "from the merged words alone (no window-1 name or text)".
- What each option does to the files: option 1 merges `MANIFEST-y04-conditional.sha256` into the step-d manifest before RB-4; option 2 replaces the eight by re-written snippets with no `y04` in their names and no window-1 file name in their comments, hashed before RB-4; option 3 hashes the eight after RB-4 as a separate development set that never enters the step-d manifest.
- Seen: 89a, 94a, 95a; the dated text above; transcript L1024 (the y04 text's sha256 `844df8c1...`).

### Q-155-60 (RB-2b's third question): the residuals' fixes in the redo's 3a

**Blocks:** 3a's candidate code (RB-6), not the snippet set; ask after this design's review and before RB-6.

**Question (as asked):**

> Q-155-60 (SJL-15.5 B-1 redo, commit 3a). 77a kept 3a inside the compiler folder with patch 03 (a tail-call hold), recorded three away shapes as known wrong answers for Q-155-7, and wrote the engine fixes down for 3b or later engine work: 'no change outside the compiler folder now' (not taken: 'Add escape fix, then retake', 'Allow an engine fix'). It noted that for the RS2 escape 'an in-CMP option exists that reverses part of patch 01's skip'; patch 01 and that option are lost. The redone design keeps 77a's choice. Its away snippets: 3a-15 (a closure escaping its holder) and 3a-25, 3a-27 (an indirect eval over a holder's frame), re-derived from 77a's names, and its own 3a-18, 3a-24, 3a-37. Should the redo's 3a fix any of them?

**Options** (recommended first; label, then description as asked):

1. **"No, as 77a (Recommended)"**: 3a stays in the compiler folder with the tail-call hold; the engine fixes E-1 to E-3 are written down for 3b or later engine work. Departs from nothing.
2. **"Escape fix in the folder"**: A new compiler-folder fix for the escape, re-derived because the in-CMP option is lost, reviewed with its predictions before 3a: fixes 3a-15 (one candidate also 3a-18). Departs from 77a's not-taken 'Add escape fix, then retake'.
3. **"Engine fix outside"**: E-1 in the engine's JSContext.cs (global code ends the frame walk), fixing 3a-25 and 3a-27: a path outside the compiler folder. Departs from 77a's 'no change outside the compiler folder now'.

**Notes** (not part of the question):

- Option 2's candidates [S: the redo cannot tell what patch 01's skip was, so neither is 77a's recorded option; the review chooses]: (a) partly reversing M4's exclusion of the created binding from the compile-time overlay, so a closure created in a holder sees the binding through the overlay (the frame walk is consulted first, `E/JSContext.cs` L1635-1639); its cost: the overlay reads a variable's own `Value` (L1639), so before the block runs such a closure would read `undefined`, not the enclosing binding; or (b) the compiled code calling the engine's existing capture (`JSFunction.CaptureDirectEvalBindings`) for closures a holder creates, which takes every frame on the stack (`E/CallFrames.cs` L512-529), so the review must show no closure then reads a caller's eval binding. Either fixes `3a-15`; (b) would also reach R-3a-1 (`3a-18`) [inference].
- Option 3 is 76a's case "If the fix would have to go outside the compiler folder, it comes back to the owner".
- Not offered: "Both 2 and 3" (the owner can give it as a free answer); fixes for R-3a-2 (`3a-24`, `3a-37`), which has no engine fix written beyond E-3.
- Seen: 76a, 77a, rules line 428, `code-map-3a.md` 5.3-5.4, this design's section 4.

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
  conditional allow row, Q-155-58). RB-1b's held probes, by the same path: `blockargs-arrow-non-simple` answers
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
  first draft wrongly called it empty). The session merges RB-1b's, 3a's unconditional 43 (and the eight conditional
  ones only under Q-155-59's option 1) and 3b's, from RB-2c, into that folder before it is hashed; 3a's snippets
  then run at the reference and commits 1, 1a and 2 too, predicted unmoved there.
- **F-5 (shared work folder).** Another stage wrote `rb2b/work/y04.js`, `rs2a.js`, `v8dev.js`, `PublicAPI-783e5759.txt`
  and `rb2b/work/facts3a/`; this stage wrote only under `rb2b/work/design3a/`, `rb2b/work/fix/`,
  `rb2b/work/review-evidence/`, `rb2b/work/pre-fix/`, `rb2b/snippets-3a/`, `rb2b/b1probes-3a/`, and the top-level files
  named above, and changed no file it did not write. The review's `review-*` folders were moved to
  `rb2b/work/review-evidence/` (the design cites its scans). Fix round 2 wrote under `rb2b/work/fix2/` and
  `rb2b/work/pre-fix-2/` and revised this stage's files; in files written earlier (`facts-3a.md` and its generator
  `work/facts3a/gen_facts3a.py`) it changed only the two lines that labelled the facts' own draft question (now
  Q-155-58), as the session's renumbering asked, keeping the originals in `work/pre-fix-2/`. Fix round 3 wrote under
  `rb2b/work/fix3/` and `rb2b/work/pre-fix-3/`, revised this stage's files (the design, this response, the snippet
  generator and rows, the allow draft) and moved the second review's `review2-*` folders unchanged to
  `rb2b/work/review-evidence/`.

- **F-6 (the model's per-entry reasons; for RB-2c and any stage that reads `Resolution.DynamicScopes`).** The model
  gives only the innermost entry's reason. Each entry's own follows from what its scope stands for, and a
  `Parameters` entry is not only a parameter eval's: every function and arrow has a `Parameters` scope
  (`F/DeclarationsWalk.cs` L2077 at `783e5759`), and a sloppy body eval puts that scope, not the `Function` scope, in
  the gaining set whenever the function has no parameter expressions (L636-644; `F/SemanticModel.cs` L1221-1232). So
  a `Parameters` entry is SloppyDirectEval where `DirectEvalInParameters`, or where `DirectEvalInBody` without
  parameter expressions; a `Function` entry where `DirectEvalInBody`; otherwise BlockFunction, for `arguments` alone.
  RB-2b's first fix had this wrong (`design-3a.md` 12.2, V-1); a 3b design that derives entry reasons (RS2's `With`
  entries sit in the same lists) should use the corrected rule. `rb2b/work/fix2/trace-reasons.js` restates the
  model's rules for such traces [simulation; not the library].
- **F-7 (for RB-2c: 3a's reach into `with`).** Fix round 3 makes 3a route an `arguments` read under `with` whose model
  answer has entries 3a lowers: the with-object lookup stays first and 3a's binding (a holder's cell or an arrow
  boundary's eval shadow) replaces `MaterializeArgumentsBinding()` as its compile-time fallback (`design-3a.md` 3.3,
  `3a-45`, `3a-46`). A general name under `with` stays the run-time lookup, which already finds rule (b)'s frame
  bindings (`3a-47`). A `With` entry between two of 3a's entries is not routed (R-3a-4 [S]); RS2's `With` part at 3b
  should start from these. Also for RB-2c: a holder is the model's `BlockFunctionAlias`, not any non-`Arguments` alias
  (`design-3a.md` 3.2; an existing `var` or top-level `function` of the name is an alias the model answers Static).

## Carry-forwards touching 3a

3 (the b1 probes' 12 MATCH at B-1c1b: its evidence is lost; the redo's B-1 probes are new and read under 99a), 25 (o01-o04
toward, outside the list check: lost with window 1; 99a now reads every B-1 probe against its manifest), 30 (B-1c1b's
departures: of a lost stage, not repeated), 41 (`A3_PREV` for 3c: open), 43 (stays discharged); new, proposed: the
engine fixes E-1 to E-3 under 77a (decision 14).

## What comes next

A re-check of fix round 3 (`design-3a.md` 12.3: the holder rule, the `arguments` route and chain, the 13 new
snippets and their predictions, the traces) and of fix round 2 (12.2); Q-155-59 asked with RB-1b's Q-155-57 before RB-4 (it decides what is hashed) and F-2 settled with RB-1b before RB-4 (it would stop commit 1); the
four B-1 probe proposals merged by the session before the probe set is hashed; Q-155-58 and Q-155-60 after the review,
before RB-6.

## Sums (sha256)

Written or revised by this stage (computed after the last edit of fix round 3, by `work/fix3/sums3.py`; `MANIFEST.sha256`
at the stage root holds the same for every file outside `work/` and `verify/`; the verifier re-computes them):

```text
1777c696ead2ebce85f23b7e42572877e76226a313f23363eaf837fab60c7ed5  design-3a.md
008fcaef8c8808c9914b665e5c398a528b558fc029642031acfc7a67ba59c099  facts-3a.md
970634a8f784fe5b03120aab1201ebe9b7919372455a0ad6089af670f6f3ec8f  allow-prev-3a.draft.tsv
3b33b09486d8241e38e44782889b2a8e256fc2386722c83d47ae9dbbf89cab5f  snippets-3a/SHA256SUMS
a8c9c12c3e2dc3df9bd9effc67abe57655de93278f02c47224db804e34aabf8d  snippets-3a/MANIFEST.sha256
17545aa14333c45a3f72b3faa5c658c87530714e6f01a5803532ae419fecf18b  snippets-3a/MANIFEST-y04-conditional.sha256
b7dcf920dc7458e4bceb9025319999b05df9ffa9fd162429ec3c3b6e2a92ba8b  snippets-3a/expected.tsv
0a32f0bcb42292df7b70642be893fad4a891417275a140a27c0700fe79ae9164  snippets-3a/expected-rows.tsv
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
613bc64979c63b070ec142b6fa4c6c414674402dd8bc5202193b0bd5eb83b551  work/design3a/gen_snippets.py
25545466e433de4d47922e8591fc3c5f329dbbe57048898e59235c9061c44e6c  work/design3a/run-node.js
e78a6eab9cedd30dd7272bb745c28a5fd8bdeeb101390405a30bb2c0d26bc5d9  work/design3a/node-answers.tsv
3bd242aebcd361db6f767bd114846324a51f31e68df772c2a00af6dd3158e95d  work/design3a/rows3a.py
a7f48af19d1de2c1f7215241680577080ce17d85bd490e2b7321b6903353da4c  work/design3a/gen_probes3a.py
a6bfbb336f8ef9dfc1c9f3c79ee67566ce1f31f86e5cf274bd9ae39b29b278d6  work/facts3a/gen_facts3a.py
56fb78432bc49b5363c606d8c2ba45e5769cea886d14c972be252372e97e1dce  work/fix/corpusscan-all.js
f17166e729ff51e13b33128edb8cbedcc4e6095ce871c0cf6550b7f65c616367  work/fix/corpus-reach-all.txt
c39e65f88361c8fd876eac95a4be0ac061999866900810650446a977fbf4319a  work/pre-fix/PRE-FIX.sha256
1773c2f24f851f0b28a277a147bd5120bdc011bd36a6e055730621d896b66575  work/fix2/trace-reasons.js
fde7fdd4d6f0731887cfe96ccc71d1bb19f302166109ade01ea63a31544f5448  work/fix2/run-traces.sh
72dadf900aec52146b42f82536c74f07fcc5697b60e703e43dc0c756d408ba5d  work/fix2/shapes.txt
039a6118b3e8aff436d6aeba24a9b1052db12831dbf84234a2e4ae1f4dd57125  work/fix2/snippets-trace.txt
2f134e5b5d353466a39615cac08e9da3424674a5d0aa8486d5fffff8da90f528  work/fix2/shapes-trace.txt
5d923ef1a94ff900df9f434dcda8867e930b68fd0b4bc82e4cdb85434a90985c  work/fix2/t262-all.txt
4a8d5e352fa4868fbf7165be0c5ef069770de2e16d6b1874550d5117224e00ce  work/fix2/t262-all-summary.txt
364f5f553f950f713fe25cd7f7c15511dfb5dd8c834284a94fb00e6fb61e3a20  work/fix2/corpus-summary.txt
fbe8c8e430635c21496d122f4826702786dd61942caf80cff6249153f2f8f9f1  work/fix2/b1-summary.txt
47a9883c6f73cda3d068ca39ab01120711ce431f85e3dd3a7050d91860480590  work/fix2/vectors-probes-summary.txt
dd86a155d55366feb2012f324851d5e24debd92bbec921e24ab9d048b01df50d  work/fix2/reasons_tsv.py
4b3d5c54d634e68434095e9ad71da42adb26f009e0a2c7150aa4b135fa4fdb0b  work/fix2/snippet-reasons.tsv
967797928e4435e003ec80c10ba7d38cf7178f12bb5b1ce128e8791f236afbbb  work/fix2/questions.py
732e81a1959c4252a82d6d6bc0005632ddc7e01dc2cec3dd139000f194c3aeec  work/fix2/questions-rb2b.json
127a22963a477683d0be43e10bf44233e81f3ddcec8e508406bcf30d2ce32cd3  work/fix2/sec-questions.md
0aecfc9d2563261df1f29be771f43d36e957ce15e8c7df971abd6b7857571236  work/fix2/DeclarationsWalk-783e5759.cs
ea8af34e59209a1403f053407cf87676fc4d3c813ecc40af005d79b9064efb90  work/pre-fix-2/PRE-FIX.sha256
6c619f44c79300841c0a787f8f9706633b22e0e8761186a863d2295520b514ef  work/fix3/trace3.js
c142d67cade621a56608a0e0720345808a2cbd60bf1d0b7c96f2d7849d28bae9  work/fix3/run-traces3.sh
d61d6ef0afeddb9d1d8e6cdc50521c184c7f13d3ec2bdb17d005075c01c75b62  work/fix3/shapes3.txt
c04ded5cc7309871129b64f841845258f75f7920ccd1724233d9a7479041a552  work/fix3/snippets-trace3.txt
f5d11e5af1a3cce0110942bf742cb08ba8d30c4731d3f110a0725481bbb7657b  work/fix3/shapes3-trace.txt
578d3903db8b83af6136033794971915188c9813df83ef131000fa16215a8188  work/fix3/shapes2-trace3.txt
ef5b38d39890dc3dfd3184948ab0a97730637511b375f10acc5727b912b9f383  work/fix3/t262-all-summary3.txt
13abfe1b1336f972351766ba4ce957eee46ca4e5b2586bd63fbbc16467e789d0  work/fix3/corpus-summary3.txt
2386c077d25b38f7292c3434286dbd63a0740e1d0e6081fd89c9320a0972d773  work/fix3/b1-summary3.txt
4f458a27399119d0fddd128051dce109651a4661efcf6f96e821659037956cdd  work/fix3/vectors-probes-summary3.txt
e4eb8c42928383fce0de475596bbded14e4ad1034e273fccd0d257b17b327e62  work/fix3/reasons_tsv3.py
df9b19a9c36acccb6c98c5ce9b633138657e8954b30b419079959c599156f1ff  work/fix3/snippet-reasons3.tsv
93d5e2eb4085dd107c7d128d44a657695fb0cff76dfdf2841c09e8bbf26fa27b  work/fix3/questions.py
45ccf67a4851e9a061c613660c7979ed3cea4587215c8183c69bcf53fcc41bc8  work/fix3/questions-rb2b.json
f83474aa3ba03af978b72b0c50996ba91673dd29f602ca2ed35d5bd24c9efdf1  work/fix3/sec-questions.md
1d816133b0e424362512a082e9435aa124e3826bb9a41bd18b2460475247cf82  work/fix3/edit_design_1.py
222ee269e898cdc5e06c773dcfd39fd70990993ff0b7902c78bc868d493276ad  work/fix3/edit_design_2.py
30d565a4e8886d9ce326ec2cdd1f3843a1e50b72f3b13837dd753abd21929e1e  work/fix3/edit_design_3.py
7eff7a1ba0d7e89e69a95fae3fc5eca77f087657e8cd4a5b77a3c569b42dfc04  work/fix3/edit_sr.py
86bcc30cdbfc233ceaaa34cb70e6155ce3f9345d1b735580b504c43d079e5a9f  work/fix3/sums3.py
feeb05fe0d6b00c774b96d1763ded6798e5406db8c5606e81d8240e231ebaf43  work/pre-fix-3/PRE-FIX.sha256
```

The snippets' own sums are the lines of `snippets-3a/SHA256SUMS`; `snippets-3a/` checks with `sha256sum -c` against
`SHA256SUMS`, `MANIFEST.sha256` and `MANIFEST-y04-conditional.sha256` [checked 2026-12-11, after fix round 3]. Inputs
read: `facts-3a.md` `30583f5b...` (relabelled at fix round 2, now as above), `code-map-3a.md` `b58c84ea...`, the records file `50d2412b...`, the transcript extract `5a3b4c3a...`, the
re-plan draft `2bdb3038...`, the pinned tar `f58ce791...`, RB-1b's `s12-blockargs.js` `6d33e3f1...`; at fix round 2,
`rb2a/dated-2026-12-11-window1-lost.md` `5dded9db...`, rb2a's suite copy (`rb2a/work/corpus/corpus.manifest`,
`rb2a/work/t262/`) for the corpus trace, and `F/DeclarationsWalk.cs`, `F/DeclarationTables.cs`, `F/SemanticModel.cs`,
`F/PublicAPI.txt` at `783e5759` by `git show`; at fix round 3, the second review's findings and scratch, and by `git show`
at `783e5759` `Broiler.ECMAScript.Frontend.Tests/SemanticModelTests.cs`, `C/Expressions/FastCompiler.VisitIdentifier.cs`,
`C/Declarations/FastCompiler.CreateFunction.cs`, `C/FastCompiler.cs`, `E/JSContext.cs`,
`Issue828WithClosureUnscopablesTests.cs` and `Issue859Tests.cs`; node v22.23.5 for the 13 new snippets.
