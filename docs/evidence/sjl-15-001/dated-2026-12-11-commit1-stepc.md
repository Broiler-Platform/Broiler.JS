# Bundle SJL-15-001's B-1 step c (Broiler.JS), dated 2026-12-11, written after SJL-15.5's lost B-1 runs were seen and before the redo's reference run: one compiler test's SyntaxError failure admitted by row at the redone commit 1's step c and revised at commit 1a, as the owner's answer 93a of 2026-12-11 names, and nothing wider

**Written:** 2026-12-11, at milestone SJL-15 (work package SJL-15.5), read at Broiler.JS
`18345e2b1dfc08a4d6ed91c8bd1c130a15fc783d` (`main`, Broiler-Platform/Broiler.JS#1157, which is A-2's base `783e5759` plus
`docs/` only) and at Broiler.VM `731c0afc53060139f3b9ed93d468e3d2427051d6`. SJL-15.5's local branch `sjl-15-5` does not
exist: it was lost with its container (the dated text of the same day on window 1's probe sets says when and what), and
the redo's branch is not yet made; under the owner's answer 97a it starts at `783e5759`. It is written **after
SJL-15.5's lost B-1 runs were seen** (B-1r, B-1c1 to B-1c1b, B-1c2, B-1c2r, and the paper stage B-1c2s), after A-3's
commit 1 (`9b31b903`) and its step c were seen (the revision of 2026-12-04b, which records that step c's one failure),
after the loss and the records rebuild, and after the owner's answers 87a to 99a. It is written **before the redo's
reference run** at `783e5759` and before any gated step of the redo. None of those runs is a run of this bundle's rule:
the rule reads "**No run is taken before the base it names exists**" (`decision-rule.md:81-83`), and SJL-15.5's base
commit does not exist. Seen before it was written, besides those runs: the revisions of 2026-12-03 to 2026-12-08 and
what each says it saw; the records rebuild's reconstruction (the records file, whose last section "Records after the
loss" holds original records, not reconstructed ones); the redo's paper design of commits 1 to 1c (stage RB-2a); the
test at `783e5759` by `git show`. **Owner:** the Broiler.JS maintainer. **Reviewer:** none; every role is one person
(the programme's EX-30), and this text does not claim that anyone independent has read it.

**When it was fixed, and when it is filed.** This text and its companion list (`dated-2026-12-11-commit1-stepc.tsv`, one
row) are fixed, and their SHA-256 logged with the time, before the redo's reference run is started, as answer 93a's
"hashed before the reference run" requires. They are committed at once to the session's backup branch
(`claude/busy-lamport-m3yprr-sjl155-backup`, under the owner's answer 86a), and they are filed byte-identical to the
texts so logged in this bundle by the redo's records commit (R1, after commit 2 and the merge of `main`), so that the
logged SHA-256 shows that nothing in them changed after any redo run taken between their logging and their filing.

**Whose decision.** This text is written by the owner's answer 93a of 2026-12-11 to Q-155-50, an answer of the owner's
own, not one taken under the owner's direction of 2026-10-18 (the standing direction under which the session's readings
are taken), asked with Q-155-48 and Q-155-49 after the reconciled RB-1 and RB-2a packages were seen, and answered at or
before 2026-12-11T10:26:56Z (the records file's heading of answers 91 to 93, `132d34cf:sjl155-records/common-rules-1118-reconstructed.md`
L930; `132d34cf` is Broiler.JS commit `132d34cfae8e9dcf9b3ae55b63d032a1420beb6b` on the session's backup branch
`claude/busy-lamport-m3yprr-sjl155-backup`, whose `sjl155-records/common-rules-1118-reconstructed.md` is the records file
at SHA-256 `50d2412bdc03e4b8acb99f10481c6311c8113f1ef68540fa4350ff9bb38cc66f`, and `132d34cf:<path>` names a file there). The records file holds the answer
line only (the chosen option's label and the session's record of its text, and the labels of the options not taken),
quoted here as it holds it; **that text is this file's decision**:

[RECORDS 132d34cf:sjl155-records/common-rules-1118-reconstructed.md L933] (in its section "Records after the loss", original records)

~~~~~text
93a (Q-155-50). "Admit at 1, revise at 1a (Recommended)": a dated one-row list, hashed before the reference run, admits exactly that SyntaxError failure of PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype at commit 1's step c; 1a revises the test as 48d says; that test failing at 1a or later stops; v13 gains a reviewed step-c admission reading before RB-4. Not taken: "Revise it in commit 1"; "Stop and ask at the run".
~~~~~

It carries out the owner's answer 48d of 2026-12-04, merged in this bundle, whose chosen text names the test's revision
and its commit ("In commit 1's follow-up"):

[MERGED Broiler.JS@18345e2b:docs/evidence/sjl-15-001/decision-rule-revised-2026-12-04b.md L52] (48d)

~~~~~text
48d (2026-12-04, same time; Q-155-20, the compiler test with super in a non-method): Asked: "One Broiler.JS compiler test now fails: PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype. Its program writes `super.x` inside `run: function () {...}`, a plain function-valued property rather than a method. The spec makes that a SyntaxError, so the library now refuses it, while the test expects 9. It is not a closure-sensitive suite (part D) and the list does not name it. What should happen to the test?" Chosen: "Revise it to a method (Recommended)" — "In commit 1's follow-up, the test's property becomes the method `run() {...}`, with a dated comment quoting the old line. It still checks what it was written for: a super assignment targets the home object's prototype through the property cache. The revision is named in the dated text." Not taken: "Expect the SyntaxError"; "Delete the test".
~~~~~

and the revision of 2026-12-04b names that revision (its item 5, which stands):

[MERGED Broiler.JS@18345e2b:docs/evidence/sjl-15-001/decision-rule-revised-2026-12-04b.md L226-235] (item 5)

~~~~~text
5. **The compiler test's revision, named** (answer 48d). The test
   `Broiler.JavaScript.Compiler.Tests.PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype`
   failed at commit 1: its program writes `super.x` inside `run: function () {...}`, a property whose value is a
   function expression, which the library refuses at the parse (a SuperProperty in a function's body, row EE0075 by the
   session's reading, as item 3 reads it), where the test expected `9`. It is revised **in commit 1a**, the commit after
   commit 1 (never amended): the property becomes the method `run() {...}`, with a dated comment quoting the old line,
   and nothing else in the test changes. It still checks what it was written for: a super assignment targets the home
   object's prototype through the property cache. The test is not one of the closure-sensitive suites part D reads
   (`inputs/closure-suites.txt`), so `decision-rule.md:136`'s listing of revised tests does not reach it; it is named
   here as answer 48d's chosen text says ("The revision is named in the dated text").
~~~~~

It is read with the owner's answer 92a, given with it, which puts 48d's revision in commit 1a, and with answer 90a,
which reads every other step-c result:

[RECORDS 132d34cf:sjl155-records/common-rules-1118-reconstructed.md L932] (92a, in its section "Records after the loss")

~~~~~text
92a (Q-155-49). "Recorded order, defects not re-made (Recommended)": commit 1 carries V046's fix, the map and the compile-only extent, no second Eval overload; 1a carries 48d's test revision; 1b and 1c recorded as not made, with reasons; reading (i) read at commit 1's own comparison; reading (o)'s warning stop applies from commit 1. Departs from 87a's "commits 1 to 1c". Not taken: "Re-create each as recorded"; "One commit 1, then 2".
~~~~~

[RECORDS 132d34cf:sjl155-records/common-rules-1118-reconstructed.md L927] (90a, in its section "Records after the loss")

~~~~~text
90a (Q-155-47). "As 81a, for the redo (Recommended)": a fail-then-pass taking of step c is read as host timing (both takings reported with times and ratio, the stage continues, the commit is made if clean, its label map taking the passing rerun), for the redo's commits 1 to 1c, 2, 3a and 3b only; both takings failing still stops to the owner; 3c and later keep the 35c/73a stop. Not taken: "Measure first, then as 81a"; "Keep the stop".
~~~~~

Everything this file says beyond those words (the row's key and answers, the scope of the admission and how it is read)
is the session's reading of 93a, labelled where it stands, and the owner may overturn it. It changes no rule of
Broiler.VM's or of any other bundle.

**What this file is, and is not.** It is not a revision of this bundle's rule: it changes no part, class, row, table or
bound of `decision-rule.md` or of its revisions, so it does not quote the rule whole and does not count among the rule's
revisions. It admits one row of B-1's step c, a scratch step that the revision of 2026-12-04b defines and that is no run
of the rule, beside SJL-15.5's predeclared list, whose section 4 reads of step c that every test passes at both commits.
**Its name** is the date and its subject; it is filed as `docs/evidence/sjl-15-001/dated-2026-12-11-commit1-stepc.md`
with its list as `docs/evidence/sjl-15-001/dated-2026-12-11-commit1-stepc.tsv` (the session's reading); the name decides
nothing.

## Why it is written

At A-3, commit 1 was made first and gated after: its step c failed one compiler test,
`PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype`, whose program writes `super.x` inside a
plain function-valued property, which the specification and, from commit 1, the shared library refuse at the parse; the
owner's answer 48d revised the test in commit 1's follow-up. The redo gates each candidate before it is committed, so
the redone commit 1, which carries no test revision (answer 92a), fails that test at step c by design. Without an
admission that failure would stop the stage at both takings (answer 90a). Answer 93a admits it by row, at commit 1 only.

## What changed

1. **One row admitted at the redone commit 1's step c** (answer 93a). The companion list
   `dated-2026-12-11-commit1-stepc.tsv` holds a header and exactly one row, in the form the stage scripts' step-c
   reading takes (fields: commit, step, key, reference answer, answer, message, source):

   ~~~~~text
commit	step	key	reference answer	answer	message	source
1	c	c|Broiler.JavaScript.Compiler.Tests|Broiler.JavaScript.Compiler.Tests.PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype	exact:['Passed']	exact:['Failed']	glob:*'super' keyword unexpected here*	answer 93a (Q-155-50); text dated-2026-12-11-commit1-stepc.md; the test revised at commit 1a (48d)
   ~~~~~

   *The session's reading*, which the owner may overturn: the row's key is step c's row key for that test in the
   compiler test project (`c|<test project>|<test name>`, the test's fully qualified name as its trx names it, so
   that it names one test); its reference answer is `['Passed']` (the test passes at `783e5759`); its answer is
   `['Failed']`, **and only where the failure is that SyntaxError** (93a: "exactly that SyntaxError failure"), the
   library's refusal at the parse of a SuperProperty in a function's body (row EE0075, as the revision of 2026-12-04b
   reads it). The row's message field states it by the SyntaxError's own text, `glob:*'super' keyword unexpected here*`,
   and not by the word "SyntaxError", which the failure message step c reads never holds: read from the code at
   `783e5759` by `git show` (no record of A-3's failure message survives), the test's `context.Eval` compiles through
   `CoreScript.Compile`, which turns the bridge's `FastParseException` into `JSEngine.NewSyntaxError` (`CoreScript.cs`
   L109-111, `CoreScriptCoreExtensions.cs` L21-22), and the resulting `JSException`'s message is the error's `message`
   property alone (`JSException.cs` L54-69), so the test runner prints the CLR type's name and that text; the bridge
   renders EE0075 as `'super' keyword unexpected here` (`BridgeMessages.cs` L94-96), a text no other code of the
   engine renders. It admits that answer **at commit 1's step c only** (the row's commit field), at its first taking or
   at the rerun 90a allows, and at no other commit and no other step.
2. **The test is revised at commit 1a** (answer 93a: "1a revises the test as 48d says"), as item 5 of the revision of
   2026-12-04b names the revision: the property becomes the method `run() {...}`, with a dated comment quoting the old
   line, and nothing else in the test changes. At commit 1a the test passes, as at the reference; its move against
   commit 1 (`['Failed']` to `['Passed']`) is a move against the previous commit. *The session's reading* of the
   owner's answer 98a ("a move against the previous commit is allowed only when its new answer is admitted against the
   reference and the commit's reviewed design predicted it, in an allow file written before the commit's first gated
   step"): that move is allowed only by a row of commit 1a's allow file naming it, written from the reviewed design
   before 1a's first gated step; its new answer, `['Passed']`, is the reference's.
3. **The stage scripts read it.** Scripts v13 admit no step-c test (the predeclared list's section 4); answer 93a
   requires that "v13 gains a reviewed step-c admission reading before RB-4", which reads this list's row, its commit
   and its message condition, and is self-tested before the redo's reference run. *The session's reading:* until
   that reading is reviewed and self-tested, the row admits nothing.

## What it does not admit

- Any other answer of that test at commit 1 (an error that is not that SyntaxError, a failure whose message does not
  hold `'super' keyword unexpected here`, a crash, a timeout, a pass), or that
  test failing at commit 1a or any later commit, which stops the step (93a: "that test failing at 1a or later stops").
- Any other step-c result: a timing failure is read as answer 90a reads it; any other failing test stops the step.
- Any move at any other step, and any other revised test or any other change to the revised one.
- Any change to the predeclared list, its addenda or the rule.

## How it reads

- **By row, and nothing wider.** One test, one answer, one commit.
- **It is written after runs were seen.** The lost B-1 runs, and A-2's and A-3's before them (commit 1's step c among
  them), were seen before it was written; it says so, and **whether that makes it weaker evidence is left to the
  owner**.

## What it decides, and what it does not

- **It decides** that at the redone commit 1's step c the named test failing with that SyntaxError (its message holding
  EE0075's text) is admitted by row, and
  that the test is revised at commit 1a.
- **It does not change** this bundle's rule, its classes, its tables or its predeclared list, and adds no row to the
  corrections.
- **It does not decide** how the redo's commits are designed, how any other step-c result is read (answer 90a), or how a
  move against the previous commit is read (answer 98a); and it takes no reading of any part and declares nothing met.
- **The alternatives not taken** in answer 93a are the owner's, quoted above.
