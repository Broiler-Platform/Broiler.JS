T = "<the two attribution trailers, exact, last: inserted only into the message file written at commit time ($TRAILERS_FILE), which the message check reads>"
E = [
("""- **Inputs, tags and status** as `rb2a/design-1-1c.md` section 0 says.""",
"""- **Inputs, tags and status** as `rb2a/design-1-1c.md` section 0 says; **revised by the RB-2a fixer on 2026-12-11**
  after the three review lenses (pre-fix copy `rb2a/work/pre-fix/design-2.md`)."""),
("""Rows: FF2 ("2 (FastCompiler.EarlyErrors' HasSimpleParameterList and CollectParameterNames deleted), 3
(FunctionFacts...)"), and DE3, LB1, PN1, EE1, each "no outcome moves against 1" or "no further move" at 2 (field 5,
quoted in `facts-1-2.md` 3.1 and 7.1).""",
"""Rows: FF2, whose field 5 reads whole "2 (FastCompiler.EarlyErrors' HasSimpleParameterList and CollectParameterNames
deleted), 3 (FunctionFacts.HasSimpleParameterList, ParameterNames, HasParameterExpressions)" (`correspondence.tsv` at
`18345e2b` [code]): it places the helpers' deletion at 2 and the `FunctionFacts` reads at 3, which this design departs
from (section 2.3); and DE3, LB1, PN1, EE1, each "no outcome moves against 1" or "no further move" at 2 (field 5,
quoted in `facts-1-2.md` 3.1 and 7.1)."""),
("""| `.../Compiler/Statements/FastCompiler.Module.cs` | the "not defined in module" throw (L147 [code]) goes |""",
"""| `.../Compiler/Statements/FastCompiler.Module.cs` | the "not defined in module" `FastParseException` (L146-147 [code]) becomes an internal-invariant guard, `if (binding == null) throw new InvalidOperationException($"The exported name '{name}' has no declared binding; the library refuses it at the parse (row EE0171).");`, so the next line's `binding.Variable` is never dereferenced on null. It cannot be reached: since commit 1 the model refuses an export of no declared binding at the parse (MR1, EE0171), before the lowering runs |"""),
("""The callers change only in the argument (`rootFunction` for `rootFunction.Params`, and so on). **A collision throws**
(review item 2-4's proposal; 74a's rule for 3a's map) [S]; *not taken:* keeping the first. *Not taken* (F-1 option (b)):
keeping the static helpers in a lowering file until commit 3, which departs from field 5's "deleted" at 2.""",
"""The callers change only in the argument (`rootFunction` for `rootFunction.Params`, and so on). **A collision throws**
(review item 2-4's proposal; 74a's rule for 3a's map) [S]; *not taken:* keeping the first.

**This departs from FF2's field 5**, which places the deletion at 2 and the `FunctionFacts` reads at 3: this design
reads `FunctionFacts.HasSimpleParameterList` and `ParameterNames` at 2, as the lost candidate did (Broiler.VM's merged
review item 2-5: an instance `ParameterNamesContain` "that reads `FunctionFactsOf(function).ParameterNames`"), because
deleting the helpers at 2 leaves the lowering nothing else to read [S]. It is a session point, not the owner's: no
recorded reading is changed (field 5 is a table of the correspondence, not a session reading of 2026-12-04b to
2026-12-08, and the line of 2026-12-08, SharedLibraries.md L5040, makes a *reading* changed after runs were seen the
owner's), and it follows the merged record of what the lost commit 2 did; `HasParameterExpressions` stays commit 3's.
*Not taken:* (b) (F-1 option (b)) keeping the static helpers in a lowering file until commit 3, which keeps field 5's
"3" but departs from its "deleted" at 2, and leaves at commit 2 a walk the deletion list names for deletion (dispositions
row 6); its cost is one more commit-3 change and a step-c time reading for a walk that should be gone. The same test
decides FF1 (decision 8(b) of the response): FF1's field 5 is "3 (FunctionFacts.IsStrict replaces HasUseStrictDirective)",
and `HasUseStrictDirective` is not deleted at 2 (only `IsUseStrictDirectiveLiteral` moves beside it, F-2), so nothing at
2 forces an `IsStrict` read, and it stays at 3."""),
("""+        // Revised <date of the candidate> (SJL-15.5 commit 2, the owner's answer 50a). The program was
+        //     function* g(a, a) {}
+        // which a sloppy generator may write (ECMA-262 15.5.1); under "use strict" the duplicate is an early error.""",
"""+        // Revised <date of the candidate> (SJL-15.5 commit 2, the owner's answer 50a). The line was
+        //     Assert.ThrowsAny<Exception>(() => ctx.Eval("function* g(a, a) {}"));
+        // whose program a sloppy generator may write (ECMA-262 15.5.1); under "use strict" the duplicate is an early error."""),
("""+        // Revised <date of the candidate> (SJL-15.5 commit 2, the owner's answer 50a). The program was
+        //     async function f(a, a) {}
+        // which a sloppy async function may write (ECMA-262 15.8.1); under "use strict" the duplicate is an early error.""",
"""+        // Revised <date of the candidate> (SJL-15.5 commit 2, the owner's answer 50a). The line was
+        //     Assert.ThrowsAny<Exception>(() => ctx.Eval("async function f(a, a) {}"));
+        // whose program a sloppy async function may write (ECMA-262 15.8.1); under "use strict" the duplicate is an early error."""),
("""parse of eval code stays (rows EE1, LB1, PN1, DE3; no outcome moves against commit 1).""",
"""parse of eval code stays (rows EE1, LB1, PN1, DE3; no outcome moves against commit 1 but the
duplicate-parameter check's, below)."""),
("""quoting the old line (50a).

<trailer line 1 removed by the RB-2a fixer, 2026-12-11: no model identifier in any file>
Claude-Session: https://claude.ai/code/session_01EvynDJNoDfZb8zqpgEWykW""",
"""quoting the old line (50a).

""" + T),
("""*Not taken:* branching at `18345e2b` with no merge (tree-equal, but a departure from 87a's words, so the owner's).""",
"""*Not taken:* branching at `18345e2b` with no merge (tree-equal, but a departure from 87a's words, so the owner's).

The merge's message (draft; written to `message-merge.txt` and passed to `git merge --no-ff -F`, so no default
"Merge branch ..." subject is used; the message check runs on it as on every commit of the branch) [S]:

```text
SJL-15: merge main into SJL-15.5's branch after commit 2 (the records merged before its base)

Brings in main's records-only merge that followed the branch's base, so that the records
commit after it is made over them. The merge changes docs only; the product tree equals
commit 2's.

""" + T + """
```

*Not taken:* a default merge message (fails the message check's subject), or no message check on the merge (every
commit the branch carries is checked alike)."""),
("""the redo of B-1 after the container loss of 2026-12-10/11.

<trailer line 1 removed by the RB-2a fixer, 2026-12-11: no model identifier in any file>
Claude-Session: https://claude.ai/code/session_01EvynDJNoDfZb8zqpgEWykW""",
"""the redo of B-1 after the container loss of 2026-12-10/11.

""" + T),
("""**[scan] `cscan.js` over every sloppy Script row of the parse corpus (53,893 rows; 4,578 that acorn refuses checked by a pattern): a generator or async function with a simple list binding a name twice in sloppy code occurs in exactly these two inputs** |""",
"""**[scan] `cscan.js` over every sloppy Script row of the parse corpus (53,893 rows; 4,578 that acorn refuses checked by a pattern, which covers `function*` and `async function` with the duplicate in the first two places only), widened by `wide-check.py` part 1 (python3 -I; every simple list of a generator, async or async-generator function, any position, over all 53,893 rows, acorn or not): a generator or async function with a simple list binding a name twice in sloppy code occurs in exactly these two inputs** (`rb2a/work/escan-out/wide-check.out`) |"""),
("""| e-eval-neg | equal to the reference, row for row: 694 = 660/34/0 | recorded at B-1r: ref equal to commit 2 at every e step, row for row (VERBATIM transcript L1698); [scan] duplicate parameters in sloppy generators or async functions: 0 files;""",
"""| e-eval-neg | equal to the reference: 694 = 660/34 (0 failed, by arithmetic) | the lost B-1c2s verifier's recomputation, "These equal 3a and the reference (ref == c2 == c3a4 at all three steps)" (VERBATIM transcript L1698), a lost run's result seen before writing; [scan] duplicate parameters in sloppy generators or async functions: 0 files (acorn refused none of the 347);"""),
("""| e-annexb-neg | equal: 2102 = 1999/99/4 (the 16 `global-*-eval-global-existing-block-fn-update.js` rows pass at commit 2, VERBATIM transcript L749) | as above; duplicate parameters 0 |""",
"""| e-annexb-neg | equal: 2102 = 1999/99/4 (the 16 `global-*-eval-global-existing-block-fn-update.js` rows pass at commit 2, VERBATIM transcript L749) | as above; duplicate parameters 0 (acorn refused 12 files, 7 positive; checked by pattern, `wide-check.py` part 2: none has a duplicate simple parameter in any function) |"""),
("""The predictions are for the commit made over the redo's 1a; each compares against A-2's reference and against the
commit before it. A move outside them, or one of them at another answer, stops (Q-155-7, or a step-c stop under 90a).""",
"""The predictions are for the commit made over the redo's 1a; each compares against A-2's reference and against the
commit before it. A move outside them, or one of them at another answer, stops (Q-155-7, or a step-c stop under 90a).
If RB-1's Q-155-48 is answered "Admitted and predicted", the moves this section predicts against commit 1 (`J000072`,
`J001979` sloppy at K; `ee0097`, `ee0111`, `ee0147` at d; the two revised tests at c) are written as rows of commit 2's
allow file before its first gated step, and the design of commit 1a names its own (the revised test, failed at 1 and
passing at 1a); this text does not write those files."""),
]
