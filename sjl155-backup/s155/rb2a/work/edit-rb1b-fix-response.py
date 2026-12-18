import sys
p = sys.argv[1]; s = open(p).read()
def rep(old, new):
    global s
    assert s.count(old) == 1, (s.count(old), old[:100]); s = s.replace(old, new)

rep('''Q-155-48 to Q-155-56 for RB-1 and RB-2a; pre-edit copies under `rb2a/work/pre-q/`); see the last section.''',
'''Q-155-48 to Q-155-56 for RB-1 and RB-2a; pre-edit copies under `rb2a/work/pre-q/`); see the last section. **Fixed the
same day by RB-1b's fixer** on RB-1b's three reviews (pre-fix copies under `rb2a/work/pre-fix-rb1b/`; the edits are
listed in the section "RB-1b's fixer" at the end).''')

# decision 9 departures
rep('''   functions are not B-1 probes (under 99a they would DIFF at commits 1 and 1a; step a and the vectors read them).''',
'''   functions are not B-1 probes (under 99a they would DIFF at commits 1 and 1a; step a and the vectors read them);
   (b)'s "each by a direct and an indirect eval" is met for three shapes only (`ff6-field-indirect-arguments`,
   `ff6-derived-ctor-indirect-super-call`, `ff6-method-indirect-super-property`): the static block's, the base
   constructor's and the field's `new.target` and `super` forms have a direct form alone, since an indirect eval's code is
   global code wherever it is called, so its twin of each would read the global code's answer again, which the three
   twins already read [recorded by RB-1b's fixer, on the probes review]. The snippet set holds 71 rows: RB-1b's fixer
   dropped `fk-closure-in-default` (FF4's shape, V010's; Broiler.JS answers otherwise until commit 3 corrects it, so it
   would fail the development checks of commits 1 and 2 and its snippet would move at 3a's or 3b's step d). **One set
   for RB-4** [RB-1b's fixer, on the answers-fidelity review]: v13 reads one `B1_PROBES` and one `B1_SNIPPETS` at every
   step d, and 94a, 95a and 89a require every snippet and B-1 probe hashed before RB-4; so the probes and snippets
   RB-2b's (3a) and RB-2c's (3b) designs call for are merged into `s155/b1probes/` (with their expected answers, the
   manifest and the sums regenerated) before the set is hashed for RB-4, or the session records that 3a and 3b add
   none; the set as written covers commits 1 and 2.''')

# Q-155-57 rewrite
rep('''**Blocks:** the B-1 probe manifest, hashed before RB-4's first locked step (so RB-4). Under its first or second option
the held probes are added to `s155/b1probes/probes/` (with their expected answers, the manifest and the sums
regenerated) before the set is hashed; under its third the set stays as written.''',
'''**Blocks:** the B-1 probe manifest, hashed before RB-4's first locked step (so RB-4). Under its first, second or third
option the probes it names are added to `s155/b1probes/probes/` (with their expected answers, the manifest and the sums
regenerated) before the set is hashed; under its fourth the set stays as written. *Revised by RB-1b's fixer* on the
probes and answers-fidelity reviews: the heritage probe's source was misstated (test262 pins only a static form, which
node also refuses), so it moves to the probes read from the specification's text alone; the recommended option now
keeps 95a; the arrow probes' likely DIFF at the reference and at every commit is stated.''')
rep('''> SJL-15.5 (Q-155-57): your 95a and 99a read each new B-1 probe against its hashed expected answer, and 95a writes the K14 and dynamic-function probes 'with node v22's answers'. For six shapes the designs call for, node v22 departs from the edition the redo's commits are held to. With a pinned source: a private name used in a class's own heritage (node accepts it; test262 at ccaac100 refuses it at the parse), a var arguments declared by an eval in a parameter initialiser (node accepts; test262 asserts a SyntaxError), and an arguments read in an arrow before its block function named arguments (two probes; node gives undefined, the edition the outer arguments object, as your answer 32's merged words say). Read from the specification's text only: arguments in an eval in a static block (node refuses), and an eval's var naming a destructured catch parameter (node refuses). Hashed with node's answer, each would DIFF, and stop step d, at every commit that gives the edition's answer, so the set written holds none of them (78 probes); the six are held with both answers. Seen before writing: 95a, 99a, the designs' decision 9, the test262 files named, node v22's answers, s155/b1probes/held-q155-57/. How should these six shapes be read?''',
'''> SJL-15.5 (Q-155-57): your 95a and 99a read each new B-1 probe against its hashed expected answer, and 95a writes the K14 and dynamic-function probes 'with node v22's answers'. For six shapes the designs call for, node v22 departs from the edition the redo's commits are held to. Pinned by a test262 file at ccaac100: a var arguments declared by an eval in a parameter initialiser (node accepts; test262 asserts a SyntaxError). From your answer 32's merged words: an arguments read in an arrow before its block function named arguments (two probes, K14's shape; node gives undefined, the edition the outer arguments object). Read from the specification's text only: a private name used by an eval in a class's own heritage (node accepts it; test262 pins only a static form, which node refuses too), arguments in an eval in a static block (node refuses), and an eval's var naming a destructured catch parameter (node refuses). Hashed with node's answer, each would DIFF, and stop step d, at every commit that gives the edition's answer, so the set written holds none of them (78 probes); the six are held with both answers. Seen before writing: 95a, 99a, the designs' decision 9, the test262 files named, node v22's answers, Broiler.JS's BridgeScopes.cs at 783e5759, s155/b1probes/held-q155-57/. How should these six shapes be read?''')
rep('''- **"Add the four with a pinned source (Recommended)"**: The heritage, parameter-initialiser and two arrow probes join the set with the edition's answer (node's beside it in the manifest), hashed before RB-4; each is read MATCH/DIFF as 99a says. For the two arrow probes this departs from 95a's "with node v22's answers". The two read from the specification's text alone stay out.
- "Add all six": As the first, with the static-block and destructured-catch probes too, whose edition answer rests on a paper reading of the specification with no pinned test.
- "Leave them out": The set stays at node's answers only; these shapes go unchecked at step d (the heritage and parameter-initialiser shapes are reached by test262 at step e; an arrow's read before its block function, K14's, by no step [inference]).''',
'''- **"Add the pinned one (Recommended)"**: The parameter-initialiser probe (K13's shape, not a K14 or dynamic-function probe, so 95a's "with node v22's answers" does not reach it) joins the set with the edition's answer, `"SyntaxError"`, node's beside it in the manifest, hashed before RB-4; it is read MATCH/DIFF as 99a says. The reference most likely already refuses it [inference: K13's restricted-declaration check], so it would MATCH. The other five stay out; K14's arrow read before its block function is then checked at step d by no probe.
- "Add it and the two arrow probes": As the first, with the two K14 arrow probes at the edition's answer `"object|function"` from answer 32's merged words. This departs from 95a's "with node v22's answers". The reference most likely answers node's `"undefined|function"` [inference: BridgeScopes.cs L29 at 783e5759 skips the Annex B hoisting of arguments only in a non-arrow function], and no redo design moves K14 ("no row; expected no move"), so under 99a both would DIFF at the reference and at every commit: commit 1's step d would stop on them (or the conditional question on a reference DIFF would fire) unless a design moves them.
- "Add all six": As the second, with the heritage, static-block and destructured-catch probes too, whose edition answer rests on a paper reading of the specification with no pinned test (test262 pins only the heritage's static form, which node refuses too).
- "Leave them out": The set stays at node's answers only; these shapes go unchecked at step d (the parameter-initialiser shape is reached by test262 at step e; an arrow's read before its block function, K14's, by no step [inference]).''')
rep('''| `pn1-heritage-own-name` | "SyntaxError" | the edition (node 22 answers "ok") | a direct eval in a class's heritage does not see that class's own private names (ClassDefinitionEvaluation evaluates ClassHeritage with outerPrivateEnvironment) |''',
'''| `pn1-heritage-own-name` | "SyntaxError" | the edition (node 22 answers "ok"; read from ClassDefinitionEvaluation's text only: test262@ccaac100 pins only the static form `class C extends class { x = this.#foo; } { #foo; }`, which node 22 refuses too) | a direct eval in a class's heritage does not see that class's own private names (ClassDefinitionEvaluation evaluates ClassHeritage with outerPrivateEnvironment) |''')
rep('''| `de3-param-initialiser-var-arguments` | "SyntaxError" | the edition (node 22 answers "2") |''',
'''| `de3-param-initialiser-var-arguments` | "SyntaxError" | the edition (node 22 answers "2"; pinned by test262@ccaac100 `test/language/eval-code/direct/func-expr-no-pre-existing-arguments-bindings-are-present-declare-arguments.js`) |''')
rep('''| `blockargs-arrow-non-simple` | "object\\|function" | the edition (node 22 answers "undefined\\|function") |''',
'''| `blockargs-arrow-non-simple` | "object\\|function" | the edition (node 22 answers "undefined\\|function"; answer 32's merged words; the reference likely node's [inference]) |''')
rep('''| `blockargs-arrow-simple` | "object\\|function" | the edition (node 22 answers "undefined\\|function") |''',
'''| `blockargs-arrow-simple` | "object\\|function" | the edition (node 22 answers "undefined\\|function"; as above) |''')
rep('''- NEXT_Q after it: Q-155-58. Q-155-7, -8, -9, -10 and Q-155-39 keep their numbers.''',
'''- NEXT_Q after it: Q-155-58 (v13's `OWNER-QUESTIONS-v13.md` and spec section 9 read the same since RB-1b's fixer; the
  conditional questions of both packages take numbers from Q-155-58 when they fire). Q-155-7, -8, -9, -10 and Q-155-39
  keep their numbers. `held-q155-57/manifest-held.tsv`'s "expected from" column names each probe's source as above.''')

# conditional
rep('''**Fires** when RB-4's reference run shows, in its step d's `probes-b1.txt` (recorded, not judged, at the reference), a
B-1 probe that DIFFs against its manifest and that no redo design moves; under 99a it would stop commit 1's step d with
no move made by commit 1. It is asked before RB-5a, with the probe's reference answer and node's.''',
'''**Fires** when RB-4's reference run shows, in its step d's `probes-b1.txt`, a B-1 probe that DIFFs against its
manifest (or has no reading) and that commit 1's design does not move to its manifest answer (v13 records it at the
reference as a `REFDIFF` line with a `FLAG`, spec-v13.md 2.6 item 3: *the session's reading* of 99a at the reference,
"recorded, not a STOP", which this question also puts to the owner); under 99a it would stop commit 1's step d. It
covers a probe 3a or 3b alone would move as well as one no design moves. It is asked before RB-5a, with the probe's
reference answer and node's.''')
rep('''> SJL-15.5 (Q-155-NN): the reference run at 783e5759 answers B-1 probe <id> <reference answer>, where its hashed manifest holds node v22's <expected>; no redo commit is designed to move it. Under your 99a a DIFF stops the step, so commit 1's step d would stop on it though commit 1 does not move it. Seen before writing: the reference's probes-b1.txt, the probe's manifest row and design basis. How should it be read?''',
'''> SJL-15.5 (Q-155-NN): the reference run at 783e5759 answers B-1 probe <id> <reference answer>, where its hashed manifest holds node v22's <expected>; commit 1's design does not move it <and no redo commit is designed to | only commit <3a or 3b> is designed to move it>. The reference run recorded that DIFF without stopping, as the session read your 99a for the reference. Under your 99a a DIFF stops the step, so commit 1's step d would stop on it though commit 1 does not move it. Seen before writing: the reference's probes-b1.txt, the probe's manifest row and design basis. How should it be read?''')

# final section
rep('''New owner question: Q-155-57 (above), drafted, not asked; NEXT_Q after it Q-155-58. One conditional question (a B-1
probe that DIFFs at the reference) drafted with no number.''',
'''New owner question: Q-155-57 (above), drafted, not asked; NEXT_Q after it Q-155-58. One conditional question (a B-1
probe that DIFFs at the reference) drafted with no number.

## RB-1b's fixer (2026-12-11, on RB-1b's three reviews: answers fidelity, probes, v13 regressions)

Paper only; nothing built or run but node v22 (the edition oracle, to regenerate the probe and snippet sets) and
python3 -I. Pre-fix copies: `rb2a/work/pre-fix-rb1b/`, `s155/b1probes/work/pre-fix-rb1b/`, `s155/v13/work/pre-fix-rb1b/`;
edit scripts `rb2a/work/edit-rb1b-fix-design.py`, `rb2a/work/edit-rb1b-fix-response.py`.

| Finding | What changed |
|---|---|
| step-c message `glob:*SyntaxError*` would match no trx message | the list's message is `glob:*'super' keyword unexpected here*` (EE0075's text; v13 `STEPC_ADMIT_MSG`), read from code at 783e5759 and stated in the dated text as the session's reading; its sums renewed in `design-1-1c.md` section 7 |
| the step-c dated text's citations and labels | records cited as `132d34cf:sjl155-records/common-rules-1118-reconstructed.md` (the backup commit holding the records at `50d2412b`; checked from its objects); 98a's clause quoted and labelled; item 3's sentence labelled |
| the window-1 text's "Written" paragraph | says it was fixed after answers 91a to 99a were given and seen |
| snippet row `fk-closure-in-default` (FF4's shape) | dropped; snippets regenerated (71 rows); `design-1-1c.md` 8.1 step d and `design-2.md` step d say so; every other row checked against FF4, FF5, NE1, DE3 (V046) and EE1 |
| Q-155-57's heritage source and recommendation | regrouped (one pinned, two from merged words, three from the text); the recommended option keeps 95a; the arrow probes' likely DIFF stated; `manifest-held.tsv`'s "expected from" column mirrors it |
| V046-kind probes named; the conditional's trigger | `design-1-1c.md` 8.1 step d names the three probes and `msg-ea0007-indirect-let`; the trigger is "that commit 1's design does not move" |
| 99a at the reference | stated as the session's reading in spec-v13.md 2.6 item 3 (and implemented: `REFDIFF`, `FLAG`), cited from `design-1-1c.md` and this question |
| question numbering | Q-155-57 drafted here; v13's NEXT_Q set to Q-155-58 to agree |
| decision 9(b)'s indirect twins; one set for RB-4 | the partial coverage recorded as a departure; RB-2b's and RB-2c's probes and snippets merged into the one set before it is hashed for RB-4, or recorded as none |''')
open(p, "w").write(s)
print("ok")
