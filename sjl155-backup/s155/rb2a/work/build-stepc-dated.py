#!/usr/bin/env python3
"""build-stepc-dated.py (python3 -I): writes the dated text and one-row list that the owner's answer 93a orders
(stage RB-1b of the SJL-15.5 B-1 redo, 2026-12-11), into rb2a/dated-2026-12-11-commit1-stepc/. Every quote is cut
mechanically from its source (the records file by line; the merged 12-04b dated file by `git show` and line), and
checked byte-equal after writing. No quote is retyped."""
import hashlib, os, subprocess

HERE = os.path.dirname(os.path.abspath(__file__))
RB2A = os.path.dirname(HERE)
SJL = os.path.dirname(os.path.dirname(RB2A))
RECORDS = os.path.join(SJL, "common-rules-1118-reconstructed.md")
OUT = os.path.join(RB2A, "dated-2026-12-11-commit1-stepc")
JS = "/home/user/broiler.js"
F1204B = "docs/evidence/sjl-15-001/decision-rule-revised-2026-12-04b.md"

rec = open(RECORDS, encoding="utf-8").read().split("\n")
rec_sha = hashlib.sha256(open(RECORDS, "rb").read()).hexdigest()
m1204b = subprocess.run(["git", "-C", JS, "show", "18345e2b:" + F1204B], capture_output=True, text=True, check=True).stdout.split("\n")


def R(n):
    return rec[n - 1]


def M(a, b=None):
    return "\n".join(m1204b[a - 1:(b or a)])


assert R(933).startswith('93a (Q-155-50). "Admit at 1, revise at 1a (Recommended)"')
assert R(932).startswith('92a (Q-155-49). "Recorded order, defects not re-made (Recommended)"')
assert R(927).startswith('90a (Q-155-47). "As 81a, for the redo (Recommended)"')
assert R(940).startswith('98a (Q-155-55). "Admitted and predicted (Recommended)"')
assert R(930).startswith("Answers 91 to 93 (Q-155-48 to Q-155-50")
assert M(52).startswith("48d (2026-12-04, same time; Q-155-20")
assert M(226).startswith("5. **The compiler test's revision, named** (answer 48d).")

KEY = "c|Broiler.JavaScript.Compiler.Tests|Broiler.JavaScript.Compiler.Tests.PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype"
HEADER = "\t".join(["commit", "step", "key", "reference answer", "answer", "message", "source"])
ROW = "\t".join(["1", "c", KEY, "exact:['Passed']", "exact:['Failed']", "glob:*SyntaxError*",
                 "answer 93a (Q-155-50); text dated-2026-12-11-commit1-stepc.md; the test revised at commit 1a (48d)"])

TSV = """# SJL-15.5's B-1 redo, step c: the one-row admission list of 2026-12-11 under the owner's answer 93a (Q-155-50), beside
# list/predeclared.md and its three addenda (none edited). Written 2026-12-11 at stage RB-1b, after the lost B-1 runs
# were seen and before the redo's reference run; carried by dated-2026-12-11-commit1-stepc.md. A header and exactly one
# row of seven fields, in the form scripts v13's step-c reading takes (answer 93a: "v13 gains a reviewed step-c
# admission reading before RB-4"): the commit whose step c it admits, the step, the test's step-c row key
# (c|<test project>|<test name in the trx>), the reference answer and the answer as rows.tsv writes outcome lists, a
# pattern the failure's message must match, and the source. Nothing else widens: any other step-c result is read as
# answer 90a reads it, and this test failing at any other commit stops.
""" + HEADER + "\n" + ROW + "\n"


def q(tag, text):
    return "%s\n\n~~~~~text\n%s\n~~~~~\n" % (tag, text)


TEXT = """# Bundle SJL-15-001's B-1 step c (Broiler.JS), dated 2026-12-11, written after SJL-15.5's lost B-1 runs were seen and before the redo's reference run: one compiler test's SyntaxError failure admitted by row at the redone commit 1's step c and revised at commit 1a, as the owner's answer 93a of 2026-12-11 names, and nothing wider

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
before 2026-12-11T10:26:56Z (the records file's heading of answers 91 to 93, L930). The records file holds the answer
line only (the chosen option's label and the session's record of its text, and the labels of the options not taken),
quoted here as it holds it; **that text is this file's decision**:

""" + q("[RECORDS the records file, `common-rules-1118-reconstructed.md` at SHA-256 `%s`, L933] (in its section \"Records after the loss\", original records)" % rec_sha, R(933)) + """
It carries out the owner's answer 48d of 2026-12-04, merged in this bundle, whose chosen text names the test's revision
and its commit ("In commit 1's follow-up"):

""" + q("[MERGED Broiler.JS@18345e2b:%s L52] (48d)" % F1204B, M(52)) + """
and the revision of 2026-12-04b names that revision (its item 5, which stands):

""" + q("[MERGED Broiler.JS@18345e2b:%s L226-235] (item 5)" % F1204B, M(226, 235)) + """
It is read with the owner's answer 92a, given with it, which puts 48d's revision in commit 1a, and with answer 90a,
which reads every other step-c result:

""" + q("[RECORDS the records file at SHA-256 `%s` L932] (92a, in its section \"Records after the loss\")" % rec_sha, R(932)) + "\n" + q(
    "[RECORDS the records file at SHA-256 `%s` L927] (90a, in its section \"Records after the loss\")" % rec_sha, R(927)) + """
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
""" + HEADER + "\n" + ROW + """
   ~~~~~

   *The session's reading*, which the owner may overturn: the row's key is step c's row key for that test in the
   compiler test project (`c|<test project>|<test name>`, the test's fully qualified name as its trx names it, so
   that it names one test); its reference answer is `['Passed']` (the test passes at `783e5759`); its answer is
   `['Failed']`, **and only where the failure's message names a SyntaxError** (93a: "exactly that SyntaxError failure"),
   the library's refusal at the parse of a SuperProperty in a function's body (row EE0075, as the revision of 2026-12-04b
   reads it), which the row's message field (`glob:*SyntaxError*`) states. It admits that answer **at commit 1's step
   c only** (the row's commit field), at its first taking or at the rerun 90a allows, and at no other commit and no
   other step.
2. **The test is revised at commit 1a** (answer 93a: "1a revises the test as 48d says"), as item 5 of the revision of
   2026-12-04b names the revision: the property becomes the method `run() {...}`, with a dated comment quoting the old
   line, and nothing else in the test changes. At commit 1a the test passes, as at the reference; its move against
   commit 1 (`['Failed']` to `['Passed']`) is a move against the previous commit, allowed only as the owner's answer
   98a says (a row of commit 1a's allow file, written from the reviewed design before its first gated step).
3. **The stage scripts read it.** Scripts v13 admit no step-c test (the predeclared list's section 4); answer 93a
   requires that "v13 gains a reviewed step-c admission reading before RB-4", which reads this list's row, its commit
   and its message condition, and is self-tested before the redo's reference run. Until that reading is
   reviewed and self-tested, the row admits nothing.

## What it does not admit

- Any other answer of that test at commit 1 (an error that is not a SyntaxError, a crash, a timeout, a pass), or that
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

- **It decides** that at the redone commit 1's step c the named test failing with a SyntaxError is admitted by row, and
  that the test is revised at commit 1a.
- **It does not change** this bundle's rule, its classes, its tables or its predeclared list, and adds no row to the
  corrections.
- **It does not decide** how the redo's commits are designed, how any other step-c result is read (answer 90a), or how a
  move against the previous commit is read (answer 98a); and it takes no reading of any part and declares nothing met.
- **The alternatives not taken** in answer 93a are the owner's, quoted above.
"""


def main():
    os.makedirs(OUT, exist_ok=True)
    tp = os.path.join(OUT, "dated-2026-12-11-commit1-stepc.md")
    lp = os.path.join(OUT, "dated-2026-12-11-commit1-stepc.tsv")
    open(tp, "w", encoding="utf-8", newline="\n").write(TEXT)
    open(lp, "w", encoding="utf-8", newline="\n").write(TSV)
    body = open(tp, encoding="utf-8").read()
    for n in (927, 932, 933):
        assert "\n" + R(n) + "\n" in body, n
    assert "\n" + M(52) + "\n" in body and "\n" + M(226, 235) + "\n" in body
    rows = [l for l in open(lp, encoding="utf-8").read().split("\n") if l and not l.startswith("#")]
    assert rows == [HEADER, ROW] and len(ROW.split("\t")) == 7
    c, st, k, rp, np_, mp, src = ROW.split("\t")
    assert (c, st, k, rp, np_) == ("1", "c", KEY, "exact:['Passed']", "exact:['Failed']")
    assert mp.startswith("glob:") and "SyntaxError" in mp[5:] and src.strip()
    with open(os.path.join(OUT, "SHA256SUMS"), "w", encoding="utf-8", newline="\n") as w:
        for p in (tp, lp):
            w.write("%s  %s\n" % (hashlib.sha256(open(p, "rb").read()).hexdigest(), os.path.basename(p)))
    print(open(os.path.join(OUT, "SHA256SUMS")).read(), end="")


if __name__ == "__main__":
    main()
