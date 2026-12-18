#!/usr/bin/env python3
"""edit-response.py (python3 -I): RB-1b's update of SESSION-RESPONSE-rb2a-draft.md to the owner's answers 92a to 99a,
with owner question Q-155-57 and one conditional question drafted (2026-12-11). Exact replacements, each asserted once."""
import os, sys

HERE = os.path.dirname(os.path.abspath(__file__))
RB2A = os.path.dirname(os.path.dirname(HERE))
P = os.path.join(RB2A, "SESSION-RESPONSE-rb2a-draft.md")
B1 = os.path.join(os.path.dirname(RB2A), "b1probes")
held = [l.rstrip("\n").split("\t") for l in open(os.path.join(B1, "held-q155-57", "manifest-held.tsv"), encoding="utf-8")][1:]
held = [h for h in held if len(h) == 6]
assert len(held) == 6
NPROBES = sum(1 for l in open(os.path.join(B1, "probes", "expected.tsv")) if l.strip() and not l.startswith("id\t"))


def edit(path, pairs):
    s = open(path, encoding="utf-8").read()
    for old, new in pairs:
        c = s.count(old)
        if c != 1:
            sys.exit("%d occurrences of %r" % (c, old[:80]))
        s = s.replace(old, new)
    open(path, "w", encoding="utf-8", newline="\n").write(s)


heldtab = "\n".join("| `%s` | %s | %s | %s |" % (h[0], h[2].replace("|", "\\|"), h[3].replace("|", "\\|"), h[4]) for h in held)

Q57 = """### Q-155-57: B-1 probes where node v22 departs from the edition (drafted by RB-1b, 2026-12-11; not asked)

**Blocks:** the B-1 probe manifest, hashed before RB-4's first locked step (so RB-4). Under its first or second option
the held probes are added to `s155/b1probes/probes/` (with their expected answers, the manifest and the sums
regenerated) before the set is hashed; under its third the set stays as written.

**Question (as asked):**

> SJL-15.5 (Q-155-57): your 95a and 99a read each new B-1 probe against its hashed expected answer, and 95a writes the K14 and dynamic-function probes 'with node v22's answers'. For six shapes the designs call for, node v22 departs from the edition the redo's commits are held to. With a pinned source: a private name used in a class's own heritage (node accepts it; test262 at ccaac100 refuses it at the parse), a var arguments declared by an eval in a parameter initialiser (node accepts; test262 asserts a SyntaxError), and an arguments read in an arrow before its block function named arguments (two probes; node gives undefined, the edition the outer arguments object, as your answer 32's merged words say). Read from the specification's text only: arguments in an eval in a static block (node refuses), and an eval's var naming a destructured catch parameter (node refuses). Hashed with node's answer, each would DIFF, and stop step d, at every commit that gives the edition's answer, so the set written holds none of them (""" + str(NPROBES) + """ probes); the six are held with both answers. Seen before writing: 95a, 99a, the designs' decision 9, the test262 files named, node v22's answers, s155/b1probes/held-q155-57/. How should these six shapes be read?

**Options** (recommended first; each with its consequence):

- **"Add the four with a pinned source (Recommended)"**: The heritage, parameter-initialiser and two arrow probes join the set with the edition's answer (node's beside it in the manifest), hashed before RB-4; each is read MATCH/DIFF as 99a says. For the two arrow probes this departs from 95a's "with node v22's answers". The two read from the specification's text alone stay out.
- "Add all six": As the first, with the static-block and destructured-catch probes too, whose edition answer rests on a paper reading of the specification with no pinned test.
- "Leave them out": The set stays at node's answers only; these shapes go unchecked at step d (the heritage and parameter-initialiser shapes are reached by test262 at step e; an arrow's read before its block function, K14's, by no step [inference]).

**Notes** (not part of the question):

- The held probes, with both answers, the edition's source and the design that calls for each:

| Probe | Edition's answer | Expected from | Purpose |
|---|---|---|---|
""" + heldtab + """

- Not offered: hashing node's answer for these six (each would stop a commit that gives the edition's answer).
- NEXT_Q after it: Q-155-58. Q-155-7, -8, -9, -10 and Q-155-39 keep their numbers.

### Conditional (no number until it fires; it then takes NEXT_Q): a B-1 probe that DIFFs at the reference

**Fires** when RB-4's reference run shows, in its step d's `probes-b1.txt` (recorded, not judged, at the reference), a
B-1 probe that DIFFs against its manifest and that no redo design moves; under 99a it would stop commit 1's step d with
no move made by commit 1. It is asked before RB-5a, with the probe's reference answer and node's.

**Question (as it would be asked):**

> SJL-15.5 (Q-155-NN): the reference run at 783e5759 answers B-1 probe <id> <reference answer>, where its hashed manifest holds node v22's <expected>; no redo commit is designed to move it. Under your 99a a DIFF stops the step, so commit 1's step d would stop on it though commit 1 does not move it. Seen before writing: the reference's probes-b1.txt, the probe's manifest row and design basis. How should it be read?

**Options:**

- **"Stop as 99a reads (Recommended)"**: Nothing changes; commit 1's step d stops on the probe and comes to you as Q-155-7 with its answers.
- "Read it against the reference": For this probe alone, a dated text written before RB-5a reads it at each commit against the reference's answer (a move stops), its DIFF recorded; departs from 99a for that probe.
"""

edit(P, [
    ("(decision 13). **Question numbers renumbered the same day by the questions writer**",
     "(decision 13). **Updated by stage RB-1b on 2026-12-11** to the owner's answers 91a to 99a (pre-edit copy\n"
     "`rb2a/work/pre-rb1b/`; the last section lists the edits), with one more owner question drafted (Q-155-57) and one\n"
     "conditional. **Question numbers renumbered the same day by the questions writer**"),
    ("4. **PR-155-5's home.** As drafted (not chosen: Q-155-53),",
     "4. **PR-155-5's home.** As drafted (taken by the owner's answer 96a to Q-155-53),"),
    ("**only if\n   Q-155-52 is answered with its first or third option**",
     "**only if\n   Q-155-52 is answered with its first or third option** (answered 95a, the first)"),
    ("before RB-4 too. *Not taken:* the bundle's probes alone\n   (K14's and FF6's shapes would then go unchecked at step d).",
     "before RB-4 too. *Not taken:* the bundle's probes alone\n   (K14's and FF6's shapes would then go unchecked at step d). **Written at RB-1b (2026-12-11)** under 94a, 95a and\n"
     "   99a: `s155/b1probes/` (%d probes in `probes/` with node v22's answers, `manifest.tsv` with each probe's purpose and\n"
     "   design basis, `SHA256SUMS`; four snippets with expected rows in `snippets-1-2/`; six probes held for Q-155-57 in\n"
     "   `held-q155-57/`; the window-1 check, no hit, in `work/window1-check.out`). Departures from this decision's list, each\n"
     "   with its reason in the manifest or below: (a)'s destructured catch is held (node refuses it; Q-155-57); (b)'s eval in\n"
     "   a static block naming `arguments` is held (node refuses it; Q-155-57), its `new.target`, `super` forms kept; (c)'s\n"
     "   heritage probe is held (Q-155-57); (f) EE0171's message is a module's, which v13's step d (`run_probes.sh\n"
     "   --script-host`) cannot run, so it is left to step a's K message; sloppy duplicate parameters of generators and async\n"
     "   functions are not B-1 probes (under 99a they would DIFF at commits 1 and 1a; step a and the vectors read them)." % NPROBES),
    ("11. **Branch shape: two routes, not chosen**", "11. **Branch shape: route (A), taken by the owner's answer 97a**"),
    ("`message-merge.txt` (under Q-155-54's first option only)", "`message-merge.txt` (answer 97a)"),
    ("17. **The allow files of a move against the previous commit.** If Q-155-55 (RB-1's former Q-155-48) is answered\n"
     "    \"Admitted and predicted\",",
     "17. **The allow files of a move against the previous commit.** Q-155-55 was answered 98a (\"Admitted and predicted\"):\n"
     "    the rows are now written in the designs (`design-1-1c.md` 8.4 for commits 1 and 1a, `design-2.md` 4.1 for commit 2;\n"
     "    the two revised tests of 50a take no row, since they pass at both commits). As first drafted:"),
    ("| Recorded order, defects not re-made (rec.) | Admit at 1, revise at 1a (rec.) | 1, 1a, 2 | one admitted failure |",
     "| Recorded order, defects not re-made (rec.; **taken, 92a**) | Admit at 1, revise at 1a (rec.; **taken, 93a**) | 1, 1a, 2 | one admitted failure |"),
    ("## Not done here\n",
     Q57 + "\n## Not done here\n"),
    ("- The backup commit and paths the dated text's `<BACKUP>`, `<P-RULES>`, `<P-INV>` and `<P-REPLAN>` name: the commit\n"
     "  that holds the records file's lines L923-L928 is not in the local clone and may not be fetched in this stage, so they\n"
     "  are filled at fixing (the dated text's status paragraph says how).",
     "- The backup commit and paths the dated text's `<BACKUP>`, `<P-RULES>`, `<P-INV>` and `<P-REPLAN>` named: **filled at\n"
     "  RB-1b** with Broiler.JS `3beedd4f` (the backup branch's head, which the local scratch clone holds) and\n"
     "  `sjl155-records/common-rules-1118-reconstructed.md`, `sjl155-records/loss-inventory.md`,\n"
     "  `sjl155-records/b1-replan-draft.md`; its status paragraph is deleted and every quote re-cut and found byte-equal."),
])

s = open(P, encoding="utf-8").read().rstrip("\n") + "\n"
s += """
## RB-1b updates (2026-12-11, after answers 91a to 99a)

Paper only; nothing built or run but node v22 (the edition oracle) and python3 -I. Pre-edit copies of the four edited
files: `rb2a/work/pre-rb1b/`; edit scripts `rb2a/work/fix-rb1b/edit-designs.py`, `edit-response.py`; builder of the 93a
text `rb2a/work/build-stepc-dated.py`.

| Answer | Where it lands |
|---|---|
| 92a | `design-1-1c.md` sections 0-3.7, 6 and 8.1: commits 1 and 1a, 1b and 1c not made; reading (i) at commit 1's comparison; reading (o)'s warning stop from commit 1 |
| 93a | `rb2a/dated-2026-12-11-commit1-stepc/` (dated text and one-row list in v13's step-c form, `SHA256SUMS`); `design-1-1c.md` sections 7, 8.1 step c, 8.4; `design-2.md` R1 |
| 94a, 95a, 99a | `s155/b1probes/` (probes, held probes, snippets, manifests, window-1 check); `design-1-1c.md` 8.1 step d; `design-2.md` section 4 step d and 6.1; decision 9 |
| 96a | `design-1-1c.md` sections 3.1 and 3.1a: the route as drafted, the other routes recorded as not taken |
| 97a | `design-2.md` section 3.0 (route (A)), R1 and its message; `design-1-1c.md` section 8; decisions 11 and 13 |
| 98a | `design-1-1c.md` section 8.4 (commits 1 and 1a), `design-2.md` section 4.1 (commit 2); decision 17 |
| 89a | `rb2a/dated-2026-12-11-window1-lost.md` fixed: placeholders filled with backup commit `3beedd4f` and its paths, status paragraph deleted |

New owner question: Q-155-57 (above), drafted, not asked; NEXT_Q after it Q-155-58. One conditional question (a B-1
probe that DIFFs at the reference) drafted with no number.
"""
open(P, "w", encoding="utf-8", newline="\n").write(s)
print("edited: SESSION-RESPONSE-rb2a-draft.md")
