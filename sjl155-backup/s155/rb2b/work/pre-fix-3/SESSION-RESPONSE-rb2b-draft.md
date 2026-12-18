# SESSION-RESPONSE (DRAFT), stage RB-2b of the SJL-15.5 B-1 redo: commit 3a

**Written 2026-12-11, paper only, after the lost B-1 runs were seen; a draft, not accepted. Revised the same day by
RB-2b's fixer after the three-lens review** (records fidelity, design soundness, predictions; 29 findings, 28 fixed and
one recorded, `design-3a.md` section 12; the pre-fix files are in `rb2b/work/pre-fix/`). **Revised again the same
day at fix round 2**, after the independent verifier (`ok: false`): its blocking problem (the design's per-entry
reason derivation, `design-3a.md` 3.2, contradicted the model and would have refused every sloppy simple function or
arrow with a body eval) and its two nits are fixed, and the session's numbering is applied: the three questions are
**Q-155-58**, **Q-155-59** and **Q-155-60** (`design-3a.md` section 12.2; pre-round-2 copies in `rb2b/work/pre-fix-2/`). It proposes the session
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
| `design-3a.md` | the re-derived design of commit 3a [S]: what binds it, its rows, the change (files, members, mechanisms M1-M5, diff sketches), the residual table, the snippets, the B-1 probes it needs, predictions per step a-e against the reference and commit 2, the allow-file rows under 98a, the commit message draft, three owner questions drafted (Q-155-58 to Q-155-60), risks, and the fix record (section 12, with 12.2 for fix round 2) |
| `snippets-3a/` | 38 snippets (`3a-01-y04` ... `3a-38-param-named-arguments`), `expected.tsv` (devcheck form), `expected-rows.tsv` (the full table), `SHA256SUMS` (all), `MANIFEST.sha256` (the 30 unconditional `.js` files, the form v13's run-step reads) and `MANIFEST-y04-conditional.sha256` (`3a-01` to `3a-08`, conditional on Q-155-59) |
| `b1probes-3a/` | four proposed B-1 probes (`probes-3a.js`, `expected-3a.tsv`, `manifest-3a.tsv`) and five held (`held-3a/`), node v22's answers taken with RB-1b's own harness (read only) |
| `allow-prev-3a.draft.tsv` | the draft allow file against commit 2 (two rows admitted by the hashed list; 22 snippet rows conditional on Q-155-58, seven of them also on Q-155-59) |
| `facts-3a.md`, `code-map-3a.md` | the two readings the design rests on (written earlier in RB-2b; `code-map-3a.md` unchanged; `facts-3a.md` changed at fix round 2 only where it labelled its own draft question, now Q-155-58) |
| `work/design3a/` | `scan3a.js` and `scan-out/`; `gen_snippets.py`, `run-node.js`, `node-answers.tsv`; `rows3a.py`; `gen_probes3a.py`; `t262/` (from the pinned tar `f58ce791...`) |
| `work/fix/`, `work/review-evidence/`, `work/pre-fix/` | the fixer's re-run of the review's corpus scan with every row listed (`corpus-reach-all.txt`), the review's scratch and scans (moved from `review-*`), and the pre-fix copies with `PRE-FIX.sha256` (`work/fix/`'s `owner-qs.md`, `sec10.md`, `sr-head.md` are the first fixer's superseded drafts and keep their old labels) |
| `work/fix2/`, `work/pre-fix-2/` | fix round 2: `trace-reasons.js` (the [simulation] of the model's dynamic-entry rules, 3.2) with its traces and summaries, `reasons_tsv.py`, `questions.py` and `questions-rb2b.json` (the three questions as AskUserQuestion entries), `DeclarationsWalk-783e5759.cs` (`git show` copy); the pre-round-2 copies with `PRE-FIX.sha256` |

## Session decisions [S] (recommended first; alternatives not taken recorded)

1. **Labelling.** `design-3a.md` is a new text dated 2026-12-11, written after the lost runs were seen, re-deriving
   3a's design from the surviving records; where it reaches patch 03's mechanism it cites 77a's words, not the lost
   patch; residual shapes re-derived from 77a's names, and the design's own residuals R-3a-1 to R-3a-3, are labelled
   [S] wherever they appear. *Not taken:* presenting it, or any snippet, as the lost design or the lost c3a2/c3a3
   snippets.
2. **Numbering** (the session's, applied at fix round 2). NEXT_Q `Q-155-57` is RB-1b's (the node-departing B-1 probes,
   `rb2a/SESSION-RESPONSE-rb2a-draft.md`); RB-2b's three are **Q-155-58** (3a's designed moves at step d), **Q-155-59**
   (y04's text at step d) and **Q-155-60** (the residuals' fixes); NEXT_Q after them is Q-155-61. Each is complete for
   AskUserQuestion as it stands (`work/fix2/questions-rb2b.json`).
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
   bindings (77a's not-taken escape fix; Q-155-60).
8. **M3: rule (b).** An arrow's sloppy direct eval, in its parameters or body, declares into the arrow's frame, decided
   by the arrow's own facts. *Not taken:* leaving arrow bodies to the enclosing function (V015's `2`); the
   compiler-wide `parameterInitializerDepth` as the selector (`3a-35`).
9. **The edition column (D-3a-2).** Each K14-shaped expected answer is the clause's trace (B.3.2.1, 9.1.1.1.5, 10.2.11
   step 28) with node v22's answer beside it; node departs on 10 of the 38 snippets, all arrow shapes where V8 hoists a
   `var arguments`, and the edition sets no answer on 2 more (`3a-24`, `3a-37`, a resource limit). *Not taken:* node's
   answer as the edition's for those shapes.
10. **Snippets (94a).** 38, hashed before RB-4 into the one step-d snippet folder with RB-1b's `snippets-1-2/`
    (merged by the session, one `MANIFEST.sha256`): the 30 of `MANIFEST.sha256` unconditionally, the eight of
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
`design-3a.md` section 10; both are written from `work/fix2/questions.py`. Each is complete as it stands; the
AskUserQuestion entries (one call can carry all three, or each alone when its Blocks line comes due):

```json
[
 {
  "question": "Q-155-58 (SJL-15.5 B-1 redo, commit 3a). The redone 3a design predicts that 22 step-d snippets move against commit 2. 16 move toward the edition: 15 of 3a's own (among them y04, undefined:function -> function:function, the answer 76a recorded as design and edition) and one row of RB-1b's s12-blockargs (K1/K14's non-simple arrow, THROWS TypeError -> function|fn). 6 move away: 3 re-derived under 77a's residual names (RS2 escape; program-scope walk, twice) and 3 the design's own (deep tail recursion, twice; an arrow's eval var read after it returned). The records' rule: 94a 'a snippet a commit is designed to move stops that step and comes to the owner as Q-155-7'; 77a sends the away shapes to Q-155-7 at step d; K1's and K14's 'no row' moves stop; 98a allows a move only if admitted against the reference and predicted, in an allow file written before 3a's first gated step. B-1's own admissions (78a/78b) are lost. How should the 22 moves be read?",
  "header": "Q-155-58",
  "multiSelect": false,
  "options": [
   {
    "label": "Ask at the stop (Recommended)",
    "description": "Nothing is admitted now: 3a runs, stops at step d, and Q-155-7 then carries the observed answers by name, with a dated text and a retake after. Departs from no record; several commit-2 answers here are still paper inferences (3a-18, 3a-32, 3a-34, 3a-36)."
   },
   {
    "label": "Admit the toward moves",
    "description": "Before 3a's first gated step a dated text admits the 16 toward rows at their edition answers; the 6 away rows still stop as Q-155-7. For those 16 rows it departs from 94a, from 74a ('any remaining move is Q-155-7'), from R-4 (no pre-admission) and from the K1/K14 'no row' stop."
   },
   {
    "label": "Admit all 22 by row",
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

> Q-155-58 (SJL-15.5 B-1 redo, commit 3a). The redone 3a design predicts that 22 step-d snippets move against commit 2. 16 move toward the edition: 15 of 3a's own (among them y04, undefined:function -> function:function, the answer 76a recorded as design and edition) and one row of RB-1b's s12-blockargs (K1/K14's non-simple arrow, THROWS TypeError -> function|fn). 6 move away: 3 re-derived under 77a's residual names (RS2 escape; program-scope walk, twice) and 3 the design's own (deep tail recursion, twice; an arrow's eval var read after it returned). The records' rule: 94a 'a snippet a commit is designed to move stops that step and comes to the owner as Q-155-7'; 77a sends the away shapes to Q-155-7 at step d; K1's and K14's 'no row' moves stop; 98a allows a move only if admitted against the reference and predicted, in an allow file written before 3a's first gated step. B-1's own admissions (78a/78b) are lost. How should the 22 moves be read?

**Options** (recommended first; label, then description as asked):

1. **"Ask at the stop (Recommended)"**: Nothing is admitted now: 3a runs, stops at step d, and Q-155-7 then carries the observed answers by name, with a dated text and a retake after. Departs from no record; several commit-2 answers here are still paper inferences (3a-18, 3a-32, 3a-34, 3a-36).
2. **"Admit the toward moves"**: Before 3a's first gated step a dated text admits the 16 toward rows at their edition answers; the 6 away rows still stop as Q-155-7. For those 16 rows it departs from 94a, from 74a ('any remaining move is Q-155-7'), from R-4 (no pre-admission) and from the K1/K14 'no row' stop.
3. **"Admit all 22 by row"**: As the second option, and the 6 away rows are admitted as known wrong answers for 3b or later engine work. Also departs from 77a ('Record the three shapes as known wrong answers that go to Q-155-7 at step d').

**Notes** (not part of the question):

- The departures in full. Option 2 departs from 94a ("a snippet a commit is designed to move stops that step and comes to the owner as Q-155-7"), from 74a ("any remaining move is Q-155-7"), from R-4's not-taken ("asking the owner to pre-admit the predicted moves", rules line 399) and, for the moves under K1 and K14, from predeclared.md section 7's "A move under a K marked **no row** stops the step". Option 3 departs as option 2 for all 22 rows and also from 77a for the away rows. 79a is no precedent for option 3: it admitted four rows "at their edition answers" only, never a wrong answer, and 89a records 79a's rows as "not read".
- Why option 1 is recommended: it departs from no surviving word (94a, 74a, 77a, R-4, K1/K14), and the commit-2 answers marked [inference, medium] in section 5.2 (`3a-18`, `3a-32`, `3a-34`, `3a-36`; section 11 risk 7) are read at RB-4/RB-5 first, so an admission written before RB-5 could name wrong previous answers. Q-155-7 then lists every known residual by name with its D2 snippet answers (F9-R, rules line 402).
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
  first draft wrongly called it empty). The session merges RB-1b's, 3a's unconditional 30 (and the eight conditional
  ones only under Q-155-59's option 1) and 3b's, from RB-2c, into that folder before it is hashed; 3a's snippets
  then run at the reference and commits 1, 1a and 2 too, predicted unmoved there.
- **F-5 (shared work folder).** Another stage wrote `rb2b/work/y04.js`, `rs2a.js`, `v8dev.js`, `PublicAPI-783e5759.txt`
  and `rb2b/work/facts3a/`; this stage wrote only under `rb2b/work/design3a/`, `rb2b/work/fix/`,
  `rb2b/work/review-evidence/`, `rb2b/work/pre-fix/`, `rb2b/snippets-3a/`, `rb2b/b1probes-3a/`, and the top-level files
  named above, and changed no file it did not write. The review's `review-*` folders were moved to
  `rb2b/work/review-evidence/` (the design cites its scans). Fix round 2 wrote under `rb2b/work/fix2/` and
  `rb2b/work/pre-fix-2/` and revised this stage's files; in files written earlier (`facts-3a.md` and its generator
  `work/facts3a/gen_facts3a.py`) it changed only the two lines that labelled the facts' own draft question (now
  Q-155-58), as the session's renumbering asked, keeping the originals in `work/pre-fix-2/`.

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

## Carry-forwards touching 3a

3 (the b1 probes' 12 MATCH at B-1c1b: its evidence is lost; the redo's B-1 probes are new and read under 99a), 25 (o01-o04
toward, outside the list check: lost with window 1; 99a now reads every B-1 probe against its manifest), 30 (B-1c1b's
departures: of a lost stage, not repeated), 41 (`A3_PREV` for 3c: open), 43 (stays discharged); new, proposed: the
engine fixes E-1 to E-3 under 77a (decision 14).

## What comes next

A re-check of fix round 2 (`design-3a.md` 12.2: the corrected reason derivation and its traces, the renumbered
questions); Q-155-59 asked with RB-1b's Q-155-57 before RB-4 (it decides what is hashed) and F-2 settled with RB-1b before RB-4 (it would stop commit 1); the
four B-1 probe proposals merged by the session before the probe set is hashed; Q-155-58 and Q-155-60 after the review,
before RB-6.

## Sums (sha256)

Written or revised by this stage (computed after the last edit of fix round 2; `MANIFEST.sha256` at the stage root
holds the same for every file outside `work/` and `verify/`; the verifier re-computes them):

```text
fe47fb2085b95f75c26996d2964a0b1418ea7a9293ba34967e390f5de888f3a3  design-3a.md
008fcaef8c8808c9914b665e5c398a528b558fc029642031acfc7a67ba59c099  facts-3a.md
a27b3ae8082e82072303c4b923afc297f446506b4a5702da92561e867d435c65  allow-prev-3a.draft.tsv
ee51b7c687c10533ccae0077ce98f45b1f02dac09bc5f1ae41a06f66df18fa7a  snippets-3a/SHA256SUMS
4e80b098efaec8f9d07caed8b110c7dcc65a709ed1e2f97dd0a100ee68b9db72  snippets-3a/MANIFEST.sha256
17545aa14333c45a3f72b3faa5c658c87530714e6f01a5803532ae419fecf18b  snippets-3a/MANIFEST-y04-conditional.sha256
81b23c2acbe0efaf102d4c66098698eb575b11f16ad5ab913037188c7cc2d207  snippets-3a/expected.tsv
b9188e6a2b53dab9d69a11764cb480e0dbff1f5e2a358ba29728a65e17ea06a9  snippets-3a/expected-rows.tsv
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
b353cbef084fc40e75073624d687a2153182a58d5f94d418a8368aa07b266fb2  work/design3a/gen_snippets.py
25545466e433de4d47922e8591fc3c5f329dbbe57048898e59235c9061c44e6c  work/design3a/run-node.js
1ccab9f5f1c460d36a6f352f3a459536bac5a73c0388d7144aa196c00d717e5a  work/design3a/node-answers.tsv
f0dc20e0ba9046ddfe28cf0b4f07777926d93d314819801f695e88547230b47b  work/design3a/rows3a.py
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
```

The snippets' own sums are the lines of `snippets-3a/SHA256SUMS`; `snippets-3a/` checks with `sha256sum -c` against
`SHA256SUMS`, `MANIFEST.sha256` and `MANIFEST-y04-conditional.sha256` [checked 2026-12-11, after fix round 2]. Inputs
read: `facts-3a.md` `30583f5b...` (relabelled at fix round 2, now as above), `code-map-3a.md` `b58c84ea...`, the records file `50d2412b...`, the transcript extract `5a3b4c3a...`, the
re-plan draft `2bdb3038...`, the pinned tar `f58ce791...`, RB-1b's `s12-blockargs.js` `6d33e3f1...`; at fix round 2,
`rb2a/dated-2026-12-11-window1-lost.md` `5dded9db...`, rb2a's suite copy (`rb2a/work/corpus/corpus.manifest`,
`rb2a/work/t262/`) for the corpus trace, and `F/DeclarationsWalk.cs`, `F/DeclarationTables.cs`, `F/SemanticModel.cs`,
`F/PublicAPI.txt` at `783e5759` by `git show`.
