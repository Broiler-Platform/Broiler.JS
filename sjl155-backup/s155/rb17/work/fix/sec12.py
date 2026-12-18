# RB-17 fixer: writes design-3d.md section 12 (owner questions) anew; checks each question's length and labels.
import sys
p = sys.argv[1]
Q = {}
Q['102'] = ("Q-155-102 (SJL-15.5, commit 3d). Commit 3c placed R-3c-1 at 3d: an arrow without parameter expressions whose body "
 "declares a var or function of a parameter's name keeps a fresh body binding (3c-19 gave undefined:undefined, node 5:6; "
 "B-1 probe ff2-arrow-destructured gives undefined, node 5). Q-155-100 told you it stays 'until 3d (105a)'. 3d reads the "
 "model's declarations; it can keep the bridge's rule (screen non-arrow functions only: no move) or apply the model's "
 "rule to every single-environment function, which corrects it and moves that probe. Your answer 105a reads the probe "
 "against the reference at every commit, 'any other move stops', and DE2's row expects no move. How should 3d treat it?")
Q['103'] = ("Q-155-103 (SJL-15.5, commit 3d). 3d is designed to change no answer: it rebuilds the bridge's hoisting lists from the "
 "model's declarations. 31 draft snippets exercise the shapes where the two could differ (duplicate names, escaped names, "
 "for-let blocks, parameter-named vars, the Function constructor, eval-declared arguments, functions rebuilt in a loop "
 "head); three shapes reach no gated input. Node's answers are known; 3c's rest on records (in part or by analogy) for 7 "
 "and on inference for 24. The decisive property is that 3d answers exactly as 3c. Diag budget is 0 ((lxxiii)(4)). How "
 "should the drafts be run?")
Q['104s'] = ("Q-155-104 (SJL-15.5, commit 3d, step c). The timing test (2,000 vs 500 top-level functions, bound 8.0x) failed at 3d's "
 "step c, <ratio>x (<wide> ms vs <base> ms); its same-binary 35c rerun passed in <duration>. Your answer 136a was for 3c "
 "only: '3d-3g keep 90a's end (no leniency)', so the stage stopped. 3d adds one linear pass per compile and no "
 "per-declaration lookup beyond the bridge's. History: 4 of 12 first takings of the commits and the reference failed "
 "(8.1x to 9.4x) and passed their rerun, 3c's among them. Every other step-c test passed as at 3c. How should this taking "
 "be read?")
Q['104u'] = ("Q-155-104 (SJL-15.5, commit 3d, before its gated steps). Your answer 136a kept 90a's end for 3d-3g. 4 of 12 recorded "
 "first takings of step c's timing test failed just above the 8.0x bound and passed their same-binary rerun; 3d adds "
 "only linear work. A fail-then-pass at 3d will stop the stage; continuing then needs your answer and a v13 fix stage "
 "(the owner route made per commit, and a carry of steps a-c). Should a timing-only fail-then-pass at 3d be read now, "
 "before the steps?")
Q['105'] = ("Q-155-105 (SJL-15.5, commit 3d). Your answer 134a says '3d still moves every hoisting-list read'. 3d moves every "
 "read the compiler's lowering makes: it reads the model's declarations. One read in the compiler folder is not the "
 "lowering's: the for-loop pass copies a loop body's bridge list into the tree it prepares, and step b hashes that tree. "
 "3d can keep that copy, so step b moves nothing, and drop it when the bridge goes (commit 10, outside commit 3's "
 "series); or stop the copy at 3d, which moves step b's prepared hashes for loops whose body declares names (count not "
 "yet known) and needs admitted and allowed rows. How should 3d treat the copy?")
Q['106'] = ("Q-155-106 (SJL-15.5, commit 3d). In a for loop's head the compiler rebuilds a function or block that names the loop's "
 "const or let binding, and the rebuilt copy loses its declaration list, so a var declared in that function is not "
 "hoisted (3c's answer; node gives the standard's). No gated input holds the shape (0 in test262, the corpora, the step "
 "inputs and the sources). 3d can keep 3c's answer by recording the rebuilt nodes (the design's recommendation, no "
 "change), or read the model's lists for them, which corrects the answer. Your answer 131a says any unlisted answer "
 "change stops to you. Should 3d correct it?")
for k, v in Q.items():
    assert len(v) <= 1000, (k, len(v))
O = {
 '102': [("Keep; correct at 3e (Recommended)", "3d keeps the bridge's rule: no move, no v13 change. The residual (R-3d-1) goes to 3e, whose design asks you once about the arrow corrections together (R-3c-7's Annex B arrow sites and the fk-arrow rows)."),
         ("Correct at 3d", "3d screens every single-environment function. ff2-arrow-destructured is then read against its manifest (5) from 3d. That needs a dated text, a B1REF list change and a change to the 'written before commit 1' rule for that list, before 3d's development checks; no admit or allow row."),
         ("Keep as 105a's residual", "No placement in the series; recorded for later work as 105a says.")],
 '103': [("Diag runs on both (Recommended)", "Two separate runs in 128a's form (budget two): the 31 drafts on o3c's build and on 3d's candidate, compared row by row. Any difference is a design revision before any gated step. Node's answers label the rows. Step d's inputs stay as they are."),
         ("Diag on 3d only", "One run on the candidate (budget one, 135a's form), read against the predicted 3c answers. Rows whose 3c answer is only inferred cannot decide."),
         ("Record only", "No run. The shapes are named in the design and in R4.")],
 '104s': [("Host timing, continue (Recommended)", "For 3d only: both takings are reported and c maps to c-35c. Before d, a v13 fix stage makes the owner route per commit (answer, text, prior list), carries 3d's a-c and changes its self-tests. Then d, the e steps and the commit. Both failing still stops."),
          ("Host timing, 3d to 3g", "The same for the rest of the series. This reads 90a and 136a wider, with one v13 change."),
          ("Measure first", "A locked measurement (72a's form) before reading the taking.")],
 '104u': [("Ask on the stop (Recommended)", "Keep 136a; ask only if it happens (about 1 in 3)."),
          ("Host timing for 3d", "Before step a, a v13 fix stage makes the owner route per commit and adds 3d with a dated text; no carry is needed. A fail-then-pass then continues under a filed record; both failing stops."),
          ("Host timing, 3d to 3g", "The same for 3d to 3g, with one v13 change.")],
 '105': [("Keep to commit 10 (Recommended)", "The pass keeps copying the list into its tree until the bridge goes at commit 10; the lowering reads only the model. No step moves; no v13 change."),
         ("Stop the copy at 3d", "The tree holds no list from 3d. Step b's prepared hashes move for those loops: a dated text, admit rows, allow rows and a new v13 list before 3d's gated steps."),
         ("Count the moves first", "A paper count of the step-b rows the stop would move, then this question again with the count.")],
 '106': [("Keep 3c's answer (Recommended)", "3d records the rebuilt nodes and gives them no list, as at 3c. The residual (R-3d-8) goes with the lists at commit 10, or by a later answer."),
         ("Correct it at 3d", "Listed as 3d's one answer change, toward the standard; reach 0 on every gated input; draft 3d-30 shows it. No v13 change."),
         ("Fix the rebuild instead", "The AST's rebuild copies the lists: outside the compiler folder (83a), a separate change you would place.")],
}
for k, opts in O.items():
    for lab, d in opts:
        assert len(lab.replace(' (Recommended)', '').split()) <= 5, lab
H = 'Q-155-104'
assert len(H) <= 12
def block(k):
    return '\n'.join('> ' + l for l in wrap(Q[k]))
def wrap(s, w=116):
    out, cur = [], ''
    for word in s.split(' '):
        if cur and len(cur) + 1 + len(word) > w:
            out.append(cur); cur = word
        else:
            cur = (cur + ' ' + word) if cur else word
    out.append(cur); return out
def opts(k):
    return '\n'.join('%d. **"%s"**: %s' % (i + 1, l, d) for i, (l, d) in enumerate(O[k]))
sec = f'''## 12. Owner-reserved points (drafted questions; nothing asked)

Numbered from NEXT_Q `Q-155-102`, each at most 1,000 characters (checked by `rb17/work/fix/sec12.py`), headers at most
12 characters, option labels at most five words, options recommended first. **Not drafted as questions** [S]: the
equal-by-construction projection (3.1); the per-iteration and rebuilt-node records (3.1.5, 3.1.6); R-3d-2..R-3d-4,
R-3d-6..R-3d-8 placements (session readings; R-3d-4 keeps SC2's eval kind inside commit 3's series at 3g, 3.3); R-3c-3,
SI-3, CI-16 and (t)'s part taken; one commit, no split (3.0); the public-surface row for R4 (3.2, 3a's precedent); no new
B-1 probe (8). R-3d-5's placement outside the series is Q-155-105's.

| Question | Header | Ask | Blocks | Characters |
|---|---|---|---|---|
| Q-155-102 | `Q-155-102` | now | 3d's candidate (mk-tree), RB-18 | {len(Q['102'])} |
| Q-155-103 | `Q-155-103` | before the candidate stage | 3d's diag checks; nothing gated | {len(Q['103'])} |
| Q-155-104 (on-stop form, recommended) | `Q-155-104` | only on a timing-only step-c stop | 3d's step d and after | {len(Q['104s'])} with placeholders |
| Q-155-104 (up-front form, not recommended) | `Q-155-104` | now, only if the session takes this form | 3d's first gated step | {len(Q['104u'])} |
| Q-155-105 | `Q-155-105` | now | 3d's candidate (mk-tree) | {len(Q['105'])} |
| Q-155-106 (contingent) | `Q-155-106` | only if the session prefers correcting at 3d (3.1.5); otherwise not asked | 3d's candidate (mk-tree) | {len(Q['106'])} |

### Q-155-102: R-3c-1 at 3d (an arrow's body var of its parameter's name)

**Header:** `Q-155-102`. **Ask:** now (before the candidate: the screen's condition differs). **Blocks:** 3d's
candidate (mk-tree), RB-18.

{block('102')}

{opts('102')}

**Notes:** option 2's code is one condition; its only known gated move is that probe (ASV elsewhere: one bridge-only test
string, `SharedSyntaxBridgeTests` L50, which 3d does not touch; 0 in the vectors, the bundle and the J corpus; code built
at run time not scanned). Its v13 needs (section 10) include a frozen rule's change. Seen: 105a, 131a, 134a, 135a;
design-3d 3.1.4.

### Q-155-103: running 3d's 31 draft snippets

**Header:** `Q-155-103`. **Ask:** before the candidate stage. **Blocks:** 3d's diag checks at the candidate stage;
nothing in the gated steps.

{block('103')}

{opts('103')}

**Notes:** making them step-d inputs is not offered (89a, 94a: hashed before RB-4; a new reference run). The three shapes
with no gated input: the Function constructor's host filter (`3d-23`), mapped arguments with a var of a parameter's name
(`3d-04`), the rebuilt function in a loop head (`3d-30`). Seen: 128a, 135a; design-3d 7.

### Q-155-104 (contingent; pre-drafted under (lxxiii)(5)): a timing-only step-c stop at 3d

**Header:** `Q-155-104`. Two forms; **the session recommends the on-stop form** (section 6, with the v13 fix's real
shape and the carry the on-stop route needs).

**On-stop form** (asked only if 3d's step c stops on the timing key alone; `<...>` filled from `check-step.txt` and
`timing.txt`). **Blocks:** 3d's step d.

{block('104s')}

{opts('104s')}

The both-failed form asks the same facts with "Measure first (Recommended)", "Retake step c once", "Hold 3d".

**Up-front form** (not recommended; asked before 3d's first gated step if the session chooses it). **Blocks:** 3d's
first gated step.

{block('104u')}

{opts('104u')}

### Q-155-105: the for-loop pass's copy of the bridge list (134a's "every")

**Header:** `Q-155-105`. **Ask:** now. **Blocks:** 3d's candidate (mk-tree): option 2 changes ForLoopPreparation's
L1001-1005 and needs v13 and admit work before the gated steps.

{block('105')}

{opts('105')}

**Notes:** drafted because reading 134a's "every" as the lowering's reads only, after runs were seen, is an owner answer
read differently (records lens, blocking). Option 1 places a commit-3 cell's remnant at commit 10, outside the series,
which design-3c's R-3c-4 rule does not allow without you. Seen: 134a, 131a, 132a; design-3d 3.1.6, R-3d-5.

### Q-155-106 (contingent): the nodes the loop head's rename rebuilds

**Header:** `Q-155-106`. **Ask:** only if the session prefers correcting at 3d (3.1.5); the design recommends keeping 3c's
answer, which needs no answer. **Blocks:** 3d's candidate (mk-tree), if asked.

{block('106')}

{opts('106')}

**Notes:** found at review (model-soundness lens); node prints `undefined,2,undefined` for `3d-30`, 3c's answer is an
inference. Seen: 131a, 83a; design-3d 3.1.5, R-3d-8.
'''
t = open(p, encoding='utf-8').read()
s = t.index('## 12. Owner-reserved points')
e = t.index('## 13. Risks the review should test')
t = t[:s] + sec + '\n' + t[e:]
open(p, 'w', encoding='utf-8').write(t)
for k in Q: print(k, len(Q[k]))
