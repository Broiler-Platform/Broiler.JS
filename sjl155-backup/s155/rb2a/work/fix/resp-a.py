import re
QJ = open('/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb2a/work/fix/questions.json', encoding='utf-8').read().rstrip('\n')
E = [
("""**Written 2026-12-11, paper only, after the lost B-1 runs were seen; a draft, not accepted.** It proposes the session
decisions RB-2a's package needs, each with its recommendation and the alternatives not taken, and drafts the owner
questions it raises in full. It records nothing and asks nothing; the session accepts, amends or rejects each item.
Nothing was built, run or edited in either repository; the population scans ran under `rb2a/work/` only. No model
identifier and no e-mail address appear outside the commit-message trailers the designs carry (decision 13).""",
"""**Written 2026-12-11, paper only, after the lost B-1 runs were seen; a draft, not accepted; revised the same day by
the RB-2a fixer after three review lenses** (records fidelity, design soundness, dated text and questions; the outcome
of every finding is in the last section; pre-fix copies under `rb2a/work/pre-fix/`). It proposes the session decisions
RB-2a's package needs, each with its recommendation and the alternatives not taken, and drafts the owner questions it
raises in full. It records nothing and asks nothing; the session accepts, amends or rejects each item. Nothing was
built, run or edited in either repository; the population scans ran under `rb2a/work/` only. No model identifier and no
e-mail address appear in any file of the package: the message drafts carry a placeholder where the two trailers go
(decision 13)."""),
("""| `rb2a/work/scripts/` | `escan.js`, `escan2.js` (step e's populations and their reach), `cscan.js` (the parse corpus's reach of commit 2's deleted check), `oracle1.js` (the edition's answers), `fillq.py` (the mechanical quote cutter), `extract.py` |
| `rb2a/work/escan-out/`, `rb2a/work/corpus/dup-param-reach.tsv` | the scans' outputs |""",
"""| `rb2a/work/scripts/` | `escan.js`, `escan2.js` (step e's populations and their reach), `cscan.js` (the parse corpus's reach of commit 2's deleted check), `wide-check.py` (the fixer's widening: python3 -I pattern checks over every sloppy Script row, the 720 e-subset files acorn refused, and an eval in a heritage or computed key over all three subsets), `oracle1.js` (the edition's answers), `fillq.py` (the mechanical quote cutter), `extract.py` |
| `rb2a/work/escan-out/`, `rb2a/work/corpus/dup-param-reach.tsv` | the scans' outputs (`wide-check.out`, and `acorn-refused-e.txt`, the 720 files' list the records-fidelity review produced by re-parsing with node v22's acorn, matching `summary.json`'s 0 + 12 + 708) |
| `rb2a/work/fix/` | the fixer's edit scripts (exact replacements, each asserted to occur once) and the questions' JSON builder |"""),
("""2. **Numbering.** NEXT_Q = Q-155-48 (records, "Records after the loss"). This package drafts **Q-155-48** (commit 1's
   step c and 48d's "follow-up") and **Q-155-49** (whether the redo re-makes the recorded defects). Another RB-2a writer
   works in the same folder; if its questions are asked first, the session renumbers these in asking order and NEXT_Q
   after them moves on. Q-155-7, -8, -9, -10 and Q-155-39 (DEVSTOP_Q) keep their numbers when they fire. *Not taken:*
   numbering these after the other writer's by folder order.""",
"""2. **Numbering.** NEXT_Q = Q-155-48 (records, "Records after the loss"). RB-1's spec (`s155/v13/spec-v13.md` section
   9) already drafts **Q-155-48** (how v13 reads a move against the previous commit, `PREV_RULE`) and **Q-155-49**
   (PR-155-20 in the redo), and carries Q-155-48 into its scripts (`config-v13.sh`, `scripts/README.md`). This package
   therefore drafts **Q-155-50** (commit 1's step c and 48d's "follow-up") and **Q-155-51** (whether the redo re-makes
   the recorded defects, with reading (i)'s condition and the paths outside the compiler folder). The four go **in one
   call** (four is the per-call maximum), RB-1's first; NEXT_Q after them is Q-155-52, and RB-1's conditional questions
   take the next free number only when they fire. Q-155-7, -8, -9, -10 and Q-155-39 (DEVSTOP_Q) keep their numbers.
   *Not taken:* one renumbering of all four as 48-51 in asking order with RB-2a's first, which would change numbers
   RB-1's scripts already carry (this package may not edit `s155/v13/`)."""),
("""   move to `Broiler.JavaScript.Parser/SharedSyntax/` (internal, outside `Bridge/`), the bridge forwarding to them, and
   the compiler's parse entry and model maps live in `Broiler.JavaScript.Compiler/Syntax/` (`FastCompiler.Parse.cs`,
   `FastCompiler.ModelFacts.cs`, the path the 3b records name). One message table serves both. *Not taken:* (a) the
   compiler folder for the moved pieces (`code-map-1-2.md` D-1), which needs a second message table for the bridge's
   remaining callers; (b) leaving them in `Bridge/` (PR-155-5's own not-taken option).""",
"""   move to `Broiler.JavaScript.Parser/SharedSyntax/` (internal, outside `Bridge/`), the bridge forwarding to them, and
   the compiler's parse entry and model maps live in `Broiler.JavaScript.Compiler/Syntax/` (`FastCompiler.Parse.cs`,
   `FastCompiler.ModelFacts.cs`, the path the 3b records name). One message table serves both. **PR-155-6's facade
   half lands at commit 1**: `BridgeRequest` gains a per-request model flag that `FastParser.ParseProgram` and
   `ParseModule` (configuration P) set, not `RequestFor` (the token chains read it) and not `FirstStatementFrom`;
   `FreeNameScan`'s facade at commit 10 (FC1). Every path outside the compiler folder is listed with its record basis
   (`design-1-1c.md` section 3.1); those with none (the `SharedSyntax/` home, the engine seam of decision 5) are put to
   the owner in Q-155-51's question text, since the re-plan (section 7) makes a fix outside the compiler folder the
   owner's. *Not taken:* (a) the compiler folder for the moved pieces (`code-map-1-2.md` D-1), which needs a second
   message table for the bridge's remaining callers; (b) leaving them in `Bridge/` (PR-155-5's own not-taken option);
   (c) the facade model-off at commit 1 (the first draft: it leaves P nothing to move, against PR-155-6, 48a and EE1/LB1
   field 5)."""),
("""   (from the innermost non-arrow function's `FactsOf(...).Kind`, a field initialiser found by offset over
   `SemanticModel.Functions`), and the visible private names (`PrivateEnvironmentOf`, an empty list where no class
   holds the call).""",
"""   (from the innermost non-arrow function whose own code, parameters to end, or a field's `Value`, holds the call,
   found by offset over `SemanticModel.Functions`, so a computed key is in the surrounding context), and the visible
   private names (`PrivateEnvironmentOf`, skipping a class's own environment for a call in its heritage; an empty list
   where no class holds the call). The key is the offset of the `eval` Identifier after unwrapping every
   `ParenthesizedExpression` on the model's side, so `(eval)(s)` (row `T053160`) keys alike on both sides;
   `inheritedContext` carries a "described" bit (16), so a top-level call (all four flags false) is not read as "not
   described"."""),
("""6. **Offset maps throw on a collision or a miss**, the direct-eval map (commit 1) and the per-function facts map
   (commit 2) alike, as 74a requires of 3a's map and the A-5 review's item 2-4 proposed for commit 2's. *Not taken:*
   keeping the first entry (the lost `MapFunctionFacts`' behaviour).""",
"""6. **Offset maps throw on a collision or a miss**, the direct-eval map (commit 1) and the per-function facts map
   (commit 2) alike, as 74a requires of 3a's map and the A-5 review's item 2-4 proposed for commit 2's; the direct-eval
   map's miss is judged after decision 5's key rule, which makes every `AstIdentifier "eval"` callee outside an optional
   chain a model candidate. *Not taken:* keeping the first entry (the lost `MapFunctionFacts`' behaviour); a miss falling
   back to "not described" (it would hide a key fault)."""),
("""8. **Commit 2's shape.** FF2 by the per-function facts map, the three helpers re-homed as instance reads of
   `FunctionFacts` (as the lost candidate `27d7db41` did, review items 2-4 and 2-5);""",
"""8. **Commit 2's shape.** FF2 by the per-function facts map, the three helpers re-homed as instance reads of
   `FunctionFacts` (as the lost candidate `27d7db41` did, review items 2-4 and 2-5). **This departs from FF2's field 5,
   which places the `FunctionFacts` reads at 3**: the design reads them at 2 because deleting the helpers at 2 (field
   5's own "2") leaves the lowering nothing else to read, on the merged record of the lost candidate (item 2-5), and no
   recorded session reading changes (`design-2.md` section 2.3);"""),
("""   taken:* (a) keeping the static helpers until commit 3 (departs from field 5's "deleted" at 2); (b) reading
   `FunctionFacts.IsStrict` at 2 (pulls FF1 forward); (c) deleting the other `Visit*` throws (not on the list).""",
"""   taken:* (a) keeping the static helpers until commit 3 (keeps field 5's "3", departs from its "deleted" at 2, and
   leaves a walk the deletion list deletes); (b) reading `FunctionFacts.IsStrict` at 2 (FF1's field 5 is "3", and unlike
   FF2 nothing at 2 forces it: `HasUseStrictDirective` is not deleted at 2); (c) deleting the other `Visit*` throws (not
   on the list). The `Module.cs` export throw becomes an internal-invariant guard, not a bare deletion."""),
("""   sloppy function's parameter initialiser (K13's shape); (b) FF6: `arguments`, `super`, `new.target` by an eval in a
   field initialiser, in an arrow inside one, in a static block, in a derived and a base constructor (the e-class
   reach's shapes), each by a direct and an indirect eval; (c) PN1: a private name by an eval where no class holds the
   call, and inside a nested class; (d) review item 2-5: a destructured, a defaulted and a rest parameter shadowing a
   body name; (e) K14's rows as the predeclared list and answers 32-34 describe them (a block function named
   `arguments` in a non-arrow function, in an arrow with non-simple parameters, and its copy-out), written from those
   merged words, not from the window-1 programs' names; (f) the three new texts (EA0007, EE0171) as messages. *Not
   taken:* the bundle's probes alone (K14's and FF6's shapes would then go unchecked at step d).""",
"""   sloppy function's parameter initialiser (K13's shape), and a parenthesised direct eval `(eval)("...")` reading a
   caller's binding; (b) FF6: `arguments`, `super`, `new.target` by an eval in a field initialiser, in an arrow inside
   one, in a static block, in a derived and a base constructor (the e-class reach's shapes), each by a direct and an
   indirect eval, and by an eval in a computed key (a method's key, a field's key, a static field's key: the
   surrounding context's answer); (c) PN1: a private name by an eval where no class holds the call, inside a nested
   class, and in a class's heritage (`class C extends (eval("(o) => #x in o"), Object) { #x }`: refused by the
   specification, whose answer is recorded from its text, since node v22 accepts it); (d) review item 2-5: a
   destructured, a defaulted and a rest parameter shadowing a body name; (e) K14's rows as the predeclared list and
   answers 32-34 describe them (a block function named `arguments` in a non-arrow function, in an arrow with non-simple
   parameters, and its copy-out), written from those merged words, not from the window-1 programs' names; **whether
   new probes of K14's shapes stay clear of 89a's not-taken "Re-write the sets on paper" is named in the dated text as
   a point the owner may overturn**; (f) the three new texts (EA0007, EE0171) as messages. 89a's "written and hashed
   before any run" means the 3a and 3b designs' new probes exist before RB-4 too. *Not taken:* the bundle's probes alone
   (K14's and FF6's shapes would then go unchecked at step d)."""),
("""13. **Commit-message drafts and backup hygiene.** The designs' message drafts carry the two trailers exactly, last. At
    RB-2's acceptance each message block is copied into its own file (`message-1.txt`, `message-1a.txt`,
    `message-2.txt`, `message-r1.txt`, checked by the message check), and in the design texts the block is replaced by
    the file's name and SHA-256, so that the backup's hygiene check ("no model identifier outside the two trailers")
    reads only message files with trailers. *Not taken:* exempting fenced blocks in records from the hygiene check.""",
"""13. **Commit-message drafts and the trailers.** The designs' message drafts end with a placeholder line where the two
    trailers go, so that no design text carries a model identifier (this stage's rule: none in any file). At RB-2's
    acceptance each message block is copied into its own file (`message-1.txt`, `message-1a.txt`, `message-2.txt`,
    `message-merge.txt`, `message-r1.txt`), the placeholder replaced by the two trailers exactly, last, from
    `$TRAILERS_FILE`; the message check (`msgcheck-v13.sh`) runs on every one, the merge's included; in the design texts
    the block then names the file and its SHA-256. (v13's backup hygiene alone would pass exact trailer lines, since
    `backup-v13.sh` filters them before its model and e-mail checks; the reason here is the stage's rule.) *Not taken:*
    the exact trailers in the design texts (breaks the stage's rule); exempting fenced blocks from the hygiene check."""),
("""15. **Left open, recorded.** The e-annexb-neg negative count (15 negative files by metadata against 18 negative rows
    the verifiers counted) is not reconciled on paper; RB-4's reference run reads the counts afresh. The offset key of
    the per-function map against the bridged tree (design-2 section 2.3, risk 1) is a review item, with D1 snippets per
    function kind.""",
"""15. **Left open, recorded.** The negative counts of **all three** e-subsets: the verifiers' "6/18/706" (transcript
    L1698) does not record its unit; by metadata the subsets hold 3, 15 and 706 negative files; at two rows per file
    [inference] only e-eval-neg agrees, and at "a parse-phase negative once, another twice" [inference] e-annexb-neg
    still does not (23 against 18). RB-4's reference run reads all three afresh. The e-annexb exclusion set (35 files) is
    inferred from the recorded count, not identified. The offset key of the per-function map against the bridged tree
    (design-2 section 2.3, risk 1) is a review item, with D1 snippets per function kind."""),
("""16. **No rule change, no admission, no fix outside what the designs declare** is made or proposed here; the only new
    admission is the one Q-155-48's first option would file.""",
"""16. **No rule change, no admission, no fix outside what the designs declare** is made or proposed here; the only new
    admission is the one Q-155-50's first option would file.

17. **The allow files of a move against the previous commit.** If RB-1's Q-155-48 is answered "Admitted and predicted",
    each redone commit's moves against the commit before (1a's revised test, failed at 1 and passing; commit 2's
    `J000072`, `J001979`, `ee0097`, `ee0111`, `ee0147` and the two revised tests against 1) are written as rows of that
    commit's allow file before its first gated step, from the designs' predictions; RB-2 writes them at acceptance.
    *Not taken:* writing them now, before RB-1's question is answered."""),
("""| Q-155-49 | Q-155-48 | Commits | Commit 1's step c |""", """| Q-155-51 | Q-155-50 | Commits | Commit 1's step c |"""),
("""| Recorded order, defects not re-made | Stop and ask at the run | 1, 1a, 2 | a stop to the owner |""",
 """| Recorded order, defects not re-made | Stop and ask at the run | 1, 1a, 2 | a stop to the owner (both takings failing, 90a) |"""),
("""| Re-create each as recorded | any | 1, 1a, 1b, 1c, 2 | as Q-155-48 |""", """| Re-create each as recorded | any | 1, 1a, 1b, 1c, 2 | as Q-155-50 |"""),
("""Both go in one call. **Blocks:** Q-155-48 blocks RB-5a's commit 1 step c and the dated texts to be logged before RB-4;
Q-155-49 blocks the acceptance of `design-1-1c.md` and the commit list of RB-5a's brief. Neither blocks RB-1 (scripts
v13) or the review of `design-2.md`.""",
"""Both go in one call with RB-1's Q-155-48 and Q-155-49 (decision 2). **Blocks:** Q-155-50 blocks RB-5a's commit 1 step
c and the dated texts to be logged before RB-4, and, under its first option, **RB-1 and RB-3**: v13's
`mk-admit-v13.py` and `check-step-v13.py` must read the one-row step-c list (`design-1-1c.md` section 9.1), reviewed
and self-tested before RB-4. Q-155-51 blocks the acceptance of `design-1-1c.md`, the commit list of RB-5a's brief and
the paths outside the compiler folder. Neither blocks the review of `design-2.md`. **With RB-1's questions:** RB-1's
Q-155-48 decides whether each commit's predicted moves against the commit before need allow-file rows (decision 17);
RB-1's Q-155-49 does not touch these two."""),
]
