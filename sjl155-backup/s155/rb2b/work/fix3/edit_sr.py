# edit_sr.py (python3 -I), RB-2b fix round 3, 2026-12-11, paper only: SESSION-RESPONSE-rb2b-draft.md for fix round 3
# (everything but the sums section, which sums3.py writes last). Run once from rb2b/; anchors asserted.
p = "SESSION-RESPONSE-rb2b-draft.md"
s = open(p, encoding="utf-8").read()


def rep(a, b, n=1):
    global s
    c = s.count(a)
    assert c == n, (a[:100], c)
    s = s.replace(a, b)


rep("""reason derivation, `design-3a.md` 3.2, contradicted the model and would have refused every sloppy simple function or
arrow with a body eval) and its two nits are fixed, and the session's numbering is applied: the three questions are
**Q-155-58**, **Q-155-59** and **Q-155-60** (`design-3a.md` section 12.2; pre-round-2 copies in `rb2b/work/pre-fix-2/`). It proposes the session""",
    """reason derivation, `design-3a.md` 3.2, contradicted the model and would have refused every sloppy function or arrow
without parameter expressions that has a body eval) and its two nits are fixed, and the session's numbering is applied:
the three questions are **Q-155-58**, **Q-155-59** and **Q-155-60** (`design-3a.md` section 12.2; pre-round-2 copies in
`rb2b/work/pre-fix-2/`). **Revised a third time the same day at fix round 3**, after the second review (model soundness,
predictions; 11 findings, one blocking, all fixed, one suggestion within MS-1 not taken: `design-3a.md` section 12.3;
pre-round-3 copies in `rb2b/work/pre-fix-3/`): the holder rule is the model's own test (`BlockFunctionAlias`), the
`arguments` route and the holder cell's outer binding follow the model's entries (under `with` too), a function's own
entries for a name it binds keep the base's lowering, and 13 snippets are added. It proposes the session""")
rep("""and the fix record (section 12, with 12.2 for fix round 2) |""",
    """and the fix record (section 12, with 12.2 for fix round 2 and 12.3 for fix round 3) |""")
rep("""| `snippets-3a/` | 38 snippets (`3a-01-y04` ... `3a-38-param-named-arguments`), `expected.tsv` (devcheck form), `expected-rows.tsv` (the full table), `SHA256SUMS` (all), `MANIFEST.sha256` (the 30 unconditional `.js` files, the form v13's run-step reads)""",
    """| `snippets-3a/` | 51 snippets (`3a-01-y04` ... `3a-51-eval-arrow-in-holder`; `3a-39` to `3a-51` added at fix round 3), `expected.tsv` (devcheck form), `expected-rows.tsv` (the full table), `SHA256SUMS` (all), `MANIFEST.sha256` (the 43 unconditional `.js` files, the form v13's run-step reads)""")
rep("""(two rows admitted by the hashed list; 22 snippet rows conditional on Q-155-58, seven of them also on Q-155-59) |""",
    """(two rows admitted by the hashed list; 29 snippet rows conditional on Q-155-58, seven of them also on Q-155-59) |""")
rep("""| `work/fix2/`, `work/pre-fix-2/` |""", """| `work/fix3/`, `work/pre-fix-3/` | fix round 3: `trace3.js` (fix round 2's [simulation] extended with the alias kinds, entry mixes and holder facts of `design-3a.md` 3.2, 3.3, 3.5), `run-traces3.sh`, `shapes3.txt` (the second review's shapes) and the traces and summaries, `reasons_tsv3.py`, `questions.py` and `questions-rb2b.json`, the scripted edits of the design (`edit_design_1.py` to `_3.py`) and of this response (`edit_sr.py`, `sums3.py`); the pre-round-3 copies with `PRE-FIX.sha256`. The second review's scratch is in `work/review-evidence/review2-model-soundness/` and `review2-predictions/` (moved unchanged) |
| `work/fix2/`, `work/pre-fix-2/` |""")
rep("""   patch; residual shapes re-derived from 77a's names, and the design's own residuals R-3a-1 to R-3a-3, are labelled""",
    """   patch; residual shapes re-derived from 77a's names, and the design's own residuals R-3a-1 to R-3a-4, are labelled""")
rep("""   AskUserQuestion as it stands (`work/fix2/questions-rb2b.json`).""",
    """   AskUserQuestion as it stands (`work/fix3/questions-rb2b.json`; fix round 3 changed only Q-155-58's counts and its
   option 1's list).""")
rep("""   `Resolution.Reason`, the walk refusing a disagreement; holder facts in commit 2's per-function map, read
   only after the strict test.""", """   `Resolution.Reason`, the walk refusing a disagreement; holder facts in commit 2's per-function map, read
   only after the strict test; a holder is a function or arrow whose block function `arguments` has the model's
   `BlockFunctionAlias` (fix round 3), the derived BlockFunction entries asserted to name only holders.""")
rep("""5. **M2: the eval shadow from the model (74a).** `TryResolveEvalShadow` gated by the reference's answer; an arrow's
   Dynamic `arguments` routed in the `arguments` branch before the base's static and materialised routes; no shadow
   for an undeclared name (as the base), which leaves residual R-3a-1 [S].""", """5. **M2: the eval shadow from the model (74a).** `TryResolveEvalShadow` gated by the reference's answer and checked
   against the model's SloppyDirectEval entries; a Dynamic `arguments` routed in the `arguments` branch by the first
   entry 3a lowers (a holder's cell, or an arrow boundary's eval shadow chained by the model's entries), before
   `TryGetBlockScopedArguments` and the base's routes, and under `with` as the with lookup's fallback (fix round 3);
   a function's own SloppyDirectEval entry for a name its parameters bind keeps the base's lowering (FF4's); no shadow
   for an undeclared name (as the base), which leaves residual R-3a-1 [S].""")
rep("""6. **M4: the created binding.** An `EvalShadowVariable` per holder (an arrow, or a function with parameter
   expressions, that the model marks; a non-null alias not of kind `Arguments`), made after the parameters in the body
   scope, one per holder (the eval shadow is the cell where the holder is its own boundary), registered on the holder's
   frame and kept out of the compile-time overlay; its outer binding is what commit 2 reads at the holder's position.""",
    """6. **M4: the created binding.** An `EvalShadowVariable` per holder (an arrow, or a function with parameter
   expressions, whose block function `arguments` has the model's `BlockFunctionAlias`; fix round 3, the pre-fix-3
   "non-null alias not of kind `Arguments`" also took existing `var`/`function arguments` declarations), made after the
   parameters in the body scope, one per holder (the eval shadow is the cell where the holder is its own boundary),
   registered on the holder's frame after the parameter initialisers and kept out of the compile-time overlay; its
   outer binding is the one the model's next entry names (an enclosing arrow's eval shadow, another holder's cell, the
   holder's own parameter-level shadow, or the enclosing function's binding; fix round 3, which replaced "what commit 2
   reads at the holder's position").""")
rep("""   step 28) with node v22's answer beside it; node departs on 10 of the 38 snippets, all arrow shapes where V8 hoists a
   `var arguments`, and the edition sets no answer on 2 more""", """   step 28) with node v22's answer beside it; node departs on 15 of the 51 snippets, all arrow shapes where V8 hoists a
   `var arguments`, and the edition sets no answer on 2 more""")
rep("""10. **Snippets (94a).** 38, hashed before RB-4 into the one step-d snippet folder with RB-1b's `snippets-1-2/`
    (merged by the session, one `MANIFEST.sha256`): the 30 of `MANIFEST.sha256` unconditionally,""",
    """10. **Snippets (94a).** 51, hashed before RB-4 into the one step-d snippet folder with RB-1b's `snippets-1-2/`
    (merged by the session, one `MANIFEST.sha256`): the 43 of `MANIFEST.sha256` unconditionally,""")
# owner questions: JSON and text from work/fix3
rep("""`design-3a.md` section 10; both are written from `work/fix2/questions.py`.""",
    """`design-3a.md` section 10; both are written from `work/fix3/questions.py`.""")
j0 = s.index("```json\n[")
j1 = s.index("## Findings for the session and other stages")
js = open("work/fix3/questions-rb2b.json", encoding="utf-8").read().rstrip("\n")
q = open("work/fix3/sec-questions.md", encoding="utf-8").read().rstrip("\n")
s = s[:j0] + "```json\n" + js + "\n```\n\n" + q + "\n\n" + s[j1:]
# findings
rep("""  `work/facts3a/gen_facts3a.py`) it changed only the two lines that labelled the facts' own draft question (now
  Q-155-58), as the session's renumbering asked, keeping the originals in `work/pre-fix-2/`.""",
    """  `work/facts3a/gen_facts3a.py`) it changed only the two lines that labelled the facts' own draft question (now
  Q-155-58), as the session's renumbering asked, keeping the originals in `work/pre-fix-2/`. Fix round 3 wrote under
  `rb2b/work/fix3/` and `rb2b/work/pre-fix-3/`, revised this stage's files (the design, this response, the snippet
  generator and rows, the allow draft) and moved the second review's `review2-*` folders unchanged to
  `rb2b/work/review-evidence/`.""")
rep("""  model's rules for such traces [simulation; not the library].
""", """  model's rules for such traces [simulation; not the library].
- **F-7 (for RB-2c: 3a's reach into `with`).** Fix round 3 makes 3a route an `arguments` read under `with` whose model
  answer has entries 3a lowers: the with-object lookup stays first and 3a's binding (a holder's cell or an arrow
  boundary's eval shadow) replaces `MaterializeArgumentsBinding()` as its compile-time fallback (`design-3a.md` 3.3,
  `3a-45`, `3a-46`). A general name under `with` stays the run-time lookup, which already finds rule (b)'s frame
  bindings (`3a-47`). A `With` entry between two of 3a's entries is not routed (R-3a-4 [S]); RS2's `With` part at 3b
  should start from these. Also for RB-2c: a holder is the model's `BlockFunctionAlias`, not any non-`Arguments` alias
  (`design-3a.md` 3.2; an existing `var` or top-level `function` of the name is an alias the model answers Static).
""")
rep("""A re-check of fix round 2 (`design-3a.md` 12.2: the corrected reason derivation and its traces, the renumbered
questions);""", """A re-check of fix round 3 (`design-3a.md` 12.3: the holder rule, the `arguments` route and chain, the 13 new
snippets and their predictions, the traces) and of fix round 2 (12.2);""")
open(p, "w", encoding="utf-8").write(s)
print("ok")
