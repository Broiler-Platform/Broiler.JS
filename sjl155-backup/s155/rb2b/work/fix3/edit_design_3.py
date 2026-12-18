# edit_design_3.py (python3 -I), RB-2b fix round 3, 2026-12-11, paper only: design-3a.md sections 4, 5, 7, 8, 9, 10 and 11.
# Run once from rb2b/ after edit_design_2.py; section 10 is spliced from work/fix3/sec-questions.md (questions.py).
p = "design-3a.md"
s = open(p, encoding="utf-8").read()


def rep(a, b, n=1):
    global s
    c = s.count(a)
    assert c == n, (a[:100], c)
    s = s.replace(a, b)


# --- section 4: R-3a-3 extended, R-3a-4 new
i0 = s.index("| **R-3a-3** [S] | none (this design's; review of 2026-12-11) |")
i1 = s.index("\n", i0)
s = s[:i0] + (
    "| **R-3a-3** [S] | none (this design's; review of 2026-12-11; extended at fix round 3, second review MS-5) | a holder "
    "arrow at program scope or at eval code's top level, where no compile-time binding lies outward: before its block a "
    "write to `arguments` is dropped, and a read gives `undefined` where the edition reaches a global property or the "
    "caller's binding (3.3, 3.5 item 2) | `3a-50-eval-code-holder` (eval code's top level, the read form); none for "
    "program scope | `function\\|undefined` (program, the write form); `undefined\\|function` (`3a-50`) | as node for both "
    "| `function\\|undefined` [inference]; `undefined\\|function` [inference, medium] | none predicted for either; the "
    "edition (`function\\|number`; `object\\|function`) not reached |\n"
    "| **R-3a-4** [S] | none (this design's; fix round 3, second review MS-2 and MS-3) | the limits of the `arguments` chain "
    "(3.3, 3.5): (i) a `With` entry between two of 3a's entries (a holder or an eval boundary inside a `with` that is inside "
    "another holder or boundary): the forwarding skips that `with` object (RS2's `With` part, 3b's); (ii) a holder whose "
    "parameters hold a direct eval: a parameter closure that runs eval code after the body has begun finds the cell (one "
    "frame registration per name, 3.5 item 1) where the edition reads the calleeEnv binding | none (known differences; no "
    "row of any population reaches either [simulation, fix round 3]) | - | - | - | none predicted |") + s[i1:]

# --- 5.1
rep("""`rb2b/snippets-3a/`: 38 snippets (32 first drafted, 6 added and 4 revised by the fixer after the review of 2026-12-11:
`3a-33` to `3a-38`; `3a-01`'s wording of its source, `3a-18`'s caught read, `3a-24`'s holder-clause-only form,
`3a-26`'s non-tail call), each a Script""", """`rb2b/snippets-3a/`: 51 snippets (32 first drafted, 6 added and 4 revised by the fixer after the review of 2026-12-11:
`3a-33` to `3a-38`; `3a-01`'s wording of its source, `3a-18`'s caught read, `3a-24`'s holder-clause-only form,
`3a-26`'s non-tail call; 13 added at fix round 3 after the second review: `3a-39` to `3a-51`, group M), each a Script""")
rep("""sha256 of the output text v13 hashes for step d's row, `"<name> => <value>\\n# exit=0\\n"`, `check-step-v13.py` L337-339,
and, since fix round 2, a last column with each snippet's Dynamic answers and their derived reasons, 3.2);
`SHA256SUMS` (the 38 files and both expected files), `MANIFEST.sha256` (the 30 unconditional `.js` files, `3a-09` to
`3a-38`, in the form""", """sha256 of the output text v13 hashes for step d's row, `"<name> => <value>\\n# exit=0\\n"`, `check-step-v13.py` L337-339,
and, since fix round 2, a last column with each snippet's Dynamic answers and their derived reasons, 3.2, which fix round
3 extends with the entry mixes and holder facts of 3.3 and 3.5);
`SHA256SUMS` (the 51 files and both expected files), `MANIFEST.sha256` (the 43 unconditional `.js` files, `3a-09` to
`3a-51`, in the form""")
rep("""| W: the walk and the map |""", """| M: added at fix round 3 [S] | `-39` to `-41` an existing `var arguments` or top-level `function arguments` (alias kind `Var` or `Function`; no holder; unmoved controls), `-42` a holder under an arrow's eval boundary, `-43` that arrow reading past the holder, `-44` a holder with its own parameter eval, `-45` an arrow's eval `arguments` read under `with`, `-46` a holder read under `with`, `-47` an arrow's eval `var` read under `with`, `-48` an arrow with parameter expressions whose body eval meets its own parameter, `-49` the same in a function (DIAG), `-50` a holder at eval code's top level, `-51` an eval boundary inside a holder | the second review of 2026-12-11; B.3.2.1; FunctionDeclarationInstantiation steps 19 and 28 |
| W: the walk and the map |""")
rep("""**DIAG** (recorded, never deciding): `3a-24` and `3a-37`
(a resource limit; a process crash would show as no answer), `3a-26` (the base's own answer is the reading).""",
    """**DIAG** (recorded, never deciding): `3a-24` and `3a-37`
(a resource limit; a process crash would show as no answer), `3a-26` and `3a-49` (the base's own answer is the reading).""")

# --- 5.2 rows and totals
rep("""| 3a-38-param-named-arguments | `number` | same | same | same | unmoved |
""", """| 3a-38-param-named-arguments | `number` | same | same | same | unmoved |
| 3a-39-arrow-var-arguments | `undefined\\|function` | same | same | same | unmoved |
| 3a-40-arrow-top-function-arguments | `function\\|function` | same | same | same | unmoved |
| 3a-41-nonsimple-var-arguments | `object\\|function` | same | same | same [inference, medium] | unmoved |
| 3a-42-holder-under-arrow-eval | `number\\|function` | `undefined\\|function` | `number\\|function` | `undefined\\|function` | toward |
| 3a-43-arrow-eval-reads-past-holder | `number\\|number` | `undefined\\|number` | `number\\|number` | `undefined\\|number` [inference, medium] | toward |
| 3a-44-holder-param-eval | `number\\|function` | `undefined\\|function` | `number\\|function` | `undefined\\|function` [inference, medium] | toward |
| 3a-45-arrow-eval-arguments-with | `number\\|object` | `number\\|object` | `number\\|object` | `number\\|number` [inference, medium] | toward |
| 3a-46-holder-with-read | `function` | `function` | `function` | `object` [inference, medium] | toward |
| 3a-47-arrow-eval-var-with | `1\\|0` | `1\\|0` | `1\\|0` | `1\\|1` [inference, medium] | toward |
| 3a-48-arrow-param-expr-own-param | `2:2` | `2:1` | `2:1` | `2:2` [inference, medium] | unmoved (a base answer; FF4's) |
| 3a-49-function-param-expr-own-param (DIAG) | `2:2` | `2:1` | `2:1` | `2:2` [inference, medium] | unmoved (a base answer) |
| 3a-50-eval-code-holder | `undefined\\|function` | `undefined\\|function` | `object\\|function` | `undefined\\|function` [inference, medium] | unmoved (R-3a-3 [S]) |
| 3a-51-eval-arrow-in-holder | `object\\|function` | `undefined\\|function` | `object\\|function` | `undefined\\|function` | toward |
""")
rep("""**Totals** (38): 15 toward (01-05, 07, 08, 11, 12, 13, 16, 17, 32, 33, 34), 6 away residuals (15, 25, 27 under 77a's
names with shapes re-derived [S]; 18, 24, 37 this design's R-3a-1 and R-3a-2 [S]), 17 unmoved; of the moves, seven
(01-05, 07, 08) are conditional on Q-155-59. **Where node v22 departs from the edition**: 10 rows (01-05, 07,
08, 11, 13, 33), plus `3a-24` and `3a-37`, where the edition sets no answer:""", """**Totals** (51): 22 toward (01-05, 07, 08, 11, 12, 13, 16, 17, 32, 33, 34, 42-47, 51), 6 away residuals (15, 25, 27
under 77a's names with shapes re-derived [S]; 18, 24, 37 this design's R-3a-1 and R-3a-2 [S]), 23 unmoved (among them
26, 48, 49 and 50, where 3a keeps an answer that is not the edition's); of the moves, seven (01-05, 07, 08) are
conditional on Q-155-59. **Where node v22 departs from the edition**: 15 rows (01-05, 07, 08, 11, 13, 33, 42-44, 50,
51), plus `3a-24` and `3a-37`, where the edition sets no answer:""")

# --- 7.1
rep("""changes no early error. The new code runs at every K compile (the walk and the map): a walk gap throws at the first
input (3.2), a key collision throws, M2's consistency check (crossed boundaries against the model's entries) throws,""",
    """changes no early error. The new code runs at every K compile (the walk and the map): a walk gap throws at the first
input (3.2), a key collision throws, M2's consistency check (crossed boundaries against the model's SloppyDirectEval
entries, the binding function's own left out; for `arguments`, a holder cell's chain against its references' 3a
entries, 3.3, 3.5 item 2) throws, clause 1 outside clause 2 throws (3.2),""")
rep("""corrected derivation equals the model's membership on every entry and never throws, where the pre-fix-2 derivation
would have refused 467 rows (every sloppy simple function or arrow with a body eval, as `ff5/0004`'s arrow).""",
    """corrected derivation equals the model's membership on every entry and never throws, where the pre-fix-2 derivation
would have refused 467 rows (every sloppy function or arrow without parameter expressions that has a body eval, as
`ff5/0004`'s arrow). Fix round 3's trace of the same rows [simulation, `rb2b/work/fix3/corpus-summary3.txt`]: clause 1
lies in clause 2 everywhere; no row has a BlockFunction/SloppyDirectEval entry mix, a `With` entry before or between 3a's
entries, a holder under an arrow eval boundary, a holder's own parameter eval, a holder at program scope or an eval
text's top level, or a holder the pre-fix-3 clause-2 text alone would make; one row (`T052239`, a non-arrow function
with parameter expressions whose body eval meets its own parameters) has the binding function's own entry, which keeps
the base's lowering (3.3).""")

# --- 7.3
rep("""every sloppy body eval in a simple function or arrow gives a `Parameters` entry derived SloppyDirectEval, equal to the
model's, so the walk accepts them and no holder is made;""", """every sloppy body eval in a function or arrow without parameter expressions gives a `Parameters` entry derived
SloppyDirectEval, equal to the model's, so the walk accepts them and no holder is made;""")
rep("""(class code, `Issue814...`'s arrows among it, is strict and has no Dynamic answer).""",
    """(class code, `Issue814...`'s arrows among it, is strict and has no Dynamic answer). Fix round 3's trace of the same
programs [simulation, `rb2b/work/fix3/shapes2-trace3.txt`] finds none of the entry mixes 3.3 and 3.5 now route; its three
program-scope holders (`Issue912P3Char`'s arrow, `Issue971Tests`' arrow row, RB-1b's non-simple arrow) read
`arguments` only after their blocks, so R-3a-3 is not reached. Also reached (second review): `Issue828WithClosureUnscopablesTests`
L46 (`function make_adder_with_eval() { with (env) return eval('y => eval("x + y")'); }`, asserting `"510"`): the arrow
is eval code's and has a body eval, so the reason check, rule (b) and M5's clause (ii) reach it; unmoved [inference]:
rule (b) changes only the frame the eval code's declarations are registered on (`E/JSContext.cs` L1133-1135, L1256,
L1325), `x + y` declares nothing, and a direct eval in tail position runs inline. `Issue859Tests` L366
(`(()=>eval('super()'))()`) is class code, strict: not reached.""")

# --- 7.4
rep("""| Snippets (94a), this design's | **21 of 38 move**: 15 toward (5.2), 6 away residuals (15, 25, 27 under 77a's names, shapes [S]; 18, 24, 37 this design's R-3a-1, R-3a-2 [S]); 17 unmoved; 7 of the toward moves (01-05, 07, 08) only if Q-155-59 keeps the y04 snippets at step d | the same 21 (commits 1 to 2 move none [inference]) | Q-155-58; 77a |""",
    """| Snippets (94a), this design's | **28 of 51 move**: 22 toward (5.2), 6 away residuals (15, 25, 27 under 77a's names, shapes [S]; 18, 24, 37 this design's R-3a-1, R-3a-2 [S]); 23 unmoved; 7 of the toward moves (01-05, 07, 08) only if Q-155-59 keeps the y04 snippets at step d | the same 28 (commits 1 to 2 move none [inference]) | Q-155-58; 77a |""")
rep("""Dynamic answers and derived reasons); no predicted value changes.
""", """Dynamic answers and derived reasons); no predicted value changes.

**The second review's shapes at step d** (fix round 3; each a snippet, 5.2) [inference unless marked]. Under `with`
(3.3): `3a-45` (W1) `number|number` -> `number|object`, `3a-46` (W2) `object` -> `function`, `3a-47` (W3) `1|1` -> `1|0`,
all toward and all at node's and the edition's answers. Under an arrow's eval boundary (3.5 item 2): `3a-42` (N1)
`undefined|function` -> `number|function` and `3a-43` (N2) `undefined|number` -> `number|number`, toward the edition
where node keeps V8's hoisted var; `3a-44` (P5) `undefined|function` -> `number|function`, the same. The binding
function's own entries (3.3): `3a-48` (P4) and `3a-49` (P2) `2:2` unmoved, a base answer (the edition and node `2:1`;
FF4's). Eval code's top level: `3a-50` `undefined|function` unmoved (R-3a-3). An eval boundary inside a holder: `3a-51`
`undefined|function` -> `object|function`, toward. The existing-declaration controls `3a-39` to `3a-41` are unmoved.
None of these mixes occurs in the engine vectors or the bundle probes (106,588 parsed), the proposed B-1 probes or
RB-1b's probes and snippets [simulation, `rb2b/work/fix3/vectors-probes-summary3.txt`, `b1-summary3.txt`]; the held
probe `rs2-arrow-block-arguments-program` is a program-scope holder read after its block (R-3a-3 not reached).
""")
rep("""Under 98a the two listed moves are allowed by allow-file rows (section 8). The 22 snippet moves (21 of this design's,
RB-1b's `s12-blockargs`)""", """Under 98a the two listed moves are allowed by allow-file rows (section 8). The 29 snippet moves (28 of this design's,
RB-1b's `s12-blockargs`)""")

# --- 7.5
rep("""`language/eval-code/direct`, 1 indirect, 4 `language/statements/class` files whose sloppy code outside the class has a
body eval), which would have broken the "equal" predictions above.""", """`language/eval-code/direct`, 1 indirect, 4 `language/statements/class` files whose sloppy code outside the class has a
body eval), which would have broken the "equal" predictions above. Fix round 3's trace of the same files [simulation,
`rb2b/work/fix3/t262-all-summary3.txt`]: none reaches a route fix round 3 adds (3.3, 3.5) or a holder the pre-fix-3
clause-2 text alone would make; the predictions above stand.""")

# --- 8
rep("""| d | `d\\|snippet\\|3a-01-y04` ... `3a-34-arrow-param-closure` (15 toward rows; 01-05, 07, 08 also need Q-155-59's option 1) |""",
    """| d | `d\\|snippet\\|3a-01-y04` ... `3a-51-eval-arrow-in-holder` (22 toward rows; 01-05, 07, 08 also need Q-155-59's option 1) |""")
rep("""Under the records' present rule (94a; 7.4) no snippet row is filed and the 22 moves stop step d as Q-155-7""",
    """Under the records' present rule (94a; 7.4) no snippet row is filed and the 29 moves stop step d as Q-155-7""")

# --- 9 commit message
rep("""- An arrow, or a function with parameter expressions, whose block function named
  arguments the model marks Dynamic/BlockFunction gets a binding of its own that the
  declaration's evaluation sets and that forwards to the enclosing binding until then. A
  simple function's arguments alias is read from the model (BindingKind.Arguments, answer
  53b), and its variable scope by a walk over the model's public scopes (answer 59b).""",
    """- An arrow, or a function with parameter expressions, whose block function named
  arguments has the model's BlockFunctionAlias gets a binding of its own that the
  declaration's evaluation sets and that until then forwards outward, through the
  bindings the model's dynamic entries name, to the enclosing function's arguments. A
  simple function's arguments alias is read from the model (BindingKind.Arguments, answer
  53b), and its variable scope by a walk over the model's public scopes (answer 59b).""")

# --- 10: splice the regenerated questions
q = open("work/fix3/sec-questions.md", encoding="utf-8").read()
i0 = s.index("### Q-155-58 (RB-2b's first question)")
i1 = s.index("## 11. Risks the review should test")
s = s[:i0] + q.rstrip("\n") + "\n\n" + s[i1:]
rep("""`rb2b/work/fix2/questions-rb2b.json`, written with this section by `rb2b/work/fix2/questions.py`.""",
    """`rb2b/work/fix3/questions-rb2b.json`, written with this section by `rb2b/work/fix3/questions.py` (fix round 3: Q-155-58's
counts and option 1's list re-derived; Q-155-59 and Q-155-60 unchanged).""")

# --- 11 risks
rep("""sloppy Scripts**, named in 7.1 [the review's scan]) the
   walk's crossed boundaries must equal the entries;""", """sloppy Scripts**, named in 7.1 [the review's scan]) the
   walk's crossed boundaries must equal the SloppyDirectEval entries, the binding function's own left out (3.3), and
   each holder cell's chain its references' 3a entries (3.5 item 2);""")
rep("""4. **M4's outer binding and cell**: the "commit 2's read at the holder's position" rule for every holder position
   (arrow in an arrow, in a parameter initialiser, at program scope, R-3a-3, in eval code, in a class field's arrow,
   which is strict); the cell's place (after the parameters, in the body scope) against `TryGetBlockScopedArguments`
   and `MaterializeArgumentsBinding`; one binding per holder that is its own eval boundary (3.5 item 1).""",
    """4. **M4's outer binding and cell**: the chain by the model's entries (3.5 item 2) for every holder position (arrow in
   an arrow, under an arrow's eval boundary, with its own parameter eval, in a parameter initialiser, at program scope
   and at eval code's top level, R-3a-3, in a class field's arrow, which is strict); the cell's place (after the
   parameters, in the body scope) against `MaterializeArgumentsBinding`; its registration after the parameter
   initialisers (3.5 item 1); the route's place before `TryGetBlockScopedArguments` and the direct-eval check, and the
   `with` fallback (3.3); one binding per holder that is its own eval boundary (3.5 item 1); R-3a-4's limits.""")
rep("""   written, the medium ones first (`3a-18`, `3a-32`, `3a-34`, `3a-36`: they rest on the base's eval paths read on
   paper);""", """   written, the medium ones first (`3a-18`, `3a-32`, `3a-34`, `3a-36`, `3a-41`, `3a-43` to `3a-50`: they rest on the
   base's eval, `with` and Annex B paths read on paper);""")
open(p, "w", encoding="utf-8").write(s)
print("ok")
