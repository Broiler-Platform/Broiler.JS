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

