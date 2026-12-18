#!/usr/bin/env python3
"""edit.py (python3 -I) [S] 2026-12-11, RB-2c: amends rb2a/dated-2026-12-11-window1-lost.md for the owner's answer 102a.
Usage: python3 -I edit.py <dated text> <records file> <y04 conditional manifest>
Exact replacements, each asserted to occur once; answer 102a's line is cut from the records file (L950) and asserted."""
import sys, hashlib
P, REC, YMAN = sys.argv[1:4]
s = open(P, encoding="utf-8").read()
assert hashlib.sha256(s.encode()).hexdigest().startswith("5dded9db"), "not the RB-1b text"
rec = open(REC, encoding="utf-8").read().split("\n")
a102 = rec[949]
assert a102.startswith('102a (Q-155-59). "Yes, as named (Recommended)": ') and a102.endswith('"Development checks only".'), a102
ym = [l.split("  ", 1) for l in open(YMAN, encoding="utf-8").read().split("\n") if l]
assert [n for _, n in ym] == ["3a-01-y04.js", "3a-02-y04-indirect.js", "3a-03-y04-direct-top.js", "3a-04-y04-args.js",
                             "3a-05-y04-outer-reads.js", "3a-06-y04-h-plain.js", "3a-07-y04-eval-in-h.js",
                             "3a-08-y04-g-no-eval.js"], ym
what = {
    "3a-01-y04.js": "y04's surviving text, run as a Script",
    "3a-02-y04-indirect.js": "the text as global code of an indirect eval (diag-11's description)",
    "3a-03-y04-direct-top.js": "the text by a direct eval at a Script's top level (diag-18's)",
    "3a-04-y04-args.js": "`f(7, 8)`, the first read naming the binding it reached (diag-16's)",
    "3a-05-y04-outer-reads.js": "the outer arrow reads `typeof arguments` itself before its block (diag-01/12's)",
    "3a-06-y04-h-plain.js": "`h` without its block function (diag-02/13's)",
    "3a-07-y04-eval-in-h.js": "the eval in `h` instead of `g` (diag-03/14's)",
    "3a-08-y04-g-no-eval.js": "`g` reads without eval (diag-04/15's)",
}
rows = "\n".join("| `%s` | %s | `%s` |" % (n, what[n], h) for h, n in ym)

R = []
R.append((" as the owner's answer 89a of 2026-12-11 names, and nothing wider\n",
          " as the owner's answer 89a of 2026-12-11 names, and nothing wider; amended for the owner's answer 102a of 2026-12-11 (3a's eight y04 snippets run at step d; nothing else of window 1 changes)\n"))
R.append(('''"no window-1 name or text" is the reading its item "What step d keeps" already took). It is written''',
          '''"no window-1 name or text" is the reading its item "What step d keeps" already took). It was **amended** [S] on
2026-12-11 at stage RB-2c, after the owner's answers 100a to 103a were given and seen and after RB-2b's 3a design, its
snippets and their predicted answers were seen, for answer 102a only (the section "The amendment for answer 102a";
the sentences it touches in "What changed", "What it does not admit", "How it reads" and "What it decides" say so
where they stand); its text before the amendment (SHA-256 `5dded9db74f00707375f99382465bd9324e4ccab8875cfc3aaa42c1c77ddfc5f`)
stood in package hash lists, the records backup's staging list and Q-155-59's text, in no cont list, so it was never
logged as this text's fixing. It is written'''))
R.append(('''Everything this file says beyond those words (which sets and rows it names, what "not read" means, and what it does
not admit) is the session's reading of 89a,''',
          '''This text is amended by the owner's answer 102a for y04 alone (the section "The amendment for answer 102a", which
quotes it).

Everything this file says beyond those words (which sets and rows it names, what "not read" means, and what it does
not admit) is the session's reading of 89a,'''))
R.append(('''   text is not taken at step d, as a window-1 probe or as a new B-1 probe. This reading is of step d only: it decides''',
          '''   text is not taken at step d, as a window-1 probe or as a new B-1 probe. **Amended for answer 102a:** the owner
   reversed this reading for y04 alone; y04's surviving text and its seven edits run at step d as 3a's snippets
   `3a-01` to `3a-08`, with y04's name, as the section "The amendment for answer 102a" says; for every other window-1
   name and text the reading stands. This reading is of step d only: it decides'''))
R.append(('''  taken at step d under this text; whether it may be is the owner's (89a's option not taken, "Hold for a copy").''',
          '''  taken at step d under this text; whether it may be is the owner's (89a's option not taken, "Hold for a copy").
  **Amended for answer 102a:** the owner has decided it for y04's surviving text alone, as 3a's eight snippets; for
  every other window-1 program it stands.'''))
R.append(('''  longer be measured at step d. This text says nothing of how their rows are checked otherwise; any move a gated step''',
          '''  longer be measured at step d (**amended for answer 102a:** y04's surviving text and its seven edits run at step d as
  3a's snippets `3a-01` to `3a-08`; they are 3a's snippets, not the lost probe file, whose bytes are not proven, and
  not a window-1 probe set). This text says nothing of how their rows are checked otherwise; any move a gated step'''))
R.append(('''  engine-level vectors, this bundle's probes, and new B-1 probes and snippets hashed before any run; and that 48b's eight items and 79a's four rows are recorded as not read.''',
          '''  engine-level vectors, this bundle's probes, and new B-1 probes and snippets hashed before any run; and that 48b's eight items and 79a's four rows are recorded as not read.
- **It records** (amended for answer 102a) that 3a's eight y04 snippets `3a-01` to `3a-08` join the step-d snippet set
  before RB-4, as named, and nothing else of window 1 changes.'''))
R.append(('''- **The alternatives not taken** in answer 89a are the owner's, quoted above.''',
          '''- **The alternatives not taken** in answers 89a and 102a are the owner's, quoted above and below.'''))
for a, b in R:
    assert s.count(a) == 1, a[:80]
    s = s.replace(a, b)
assert s.endswith("\n")

sec = '''
## The amendment for answer 102a [S]

**Whose decision.** Answer 102a of 2026-12-11 to Q-155-59, an answer of the owner's own, asked with Q-155-58 and
Q-155-60 after RB-2b's 3a package and its fix round were seen, and answered at or before 2026-12-11T13:46:41Z. The
records file holds the answer line only, quoted here as it holds it; **that text is this amendment's decision**:

[RECORDS sjl155-records/common-rules-1118-reconstructed.md L950] (SHA-256 `0f15d9265fcd9f4a6f659596d7efff2645c3f327056a0de1b5873bd827509436`, as staged for the records backup of answers 100a to 103a; in its section "Records after the loss", original records)

~~~~~text
%s
~~~~~

**What it changes.** y04's surviving text (`y04-eval-read-nested-gated.js`'s program as the session transcript quotes
it at L1024; SHA-256 of the text `844df8c1f2ae6ff5264dd0913873145f213352285f9ba131256afc240783c1c0`; byte-equality with
the lost probe file cannot be proven) and its seven edits run at B-1's step d as 3a's snippets `3a-01` to `3a-08`, by
94a's rule for snippets hashed before RB-4: at each step d, the reference's included, each output compared like any
row. They are the files of RB-2b's `snippets-3a/` that `MANIFEST-y04-conditional.sha256` lists, as named:

| Snippet | What it runs | SHA-256 |
|---|---|---|
%s

`3a-01` is the text itself; `3a-02` and `3a-03` run the same text through an indirect and a direct eval; `3a-04` to
`3a-08` are edits of it written from the y04 diagnostics' one-line descriptions (the diagnostics' own texts are lost).
They carry y04's name. *The session's reading:* this is the owner's reversal, "for y04 alone (one named program, its
source named)", of item 3's reading above ("none carries a window-1 probe's name", y04's text "not taken at step d") and
of "What it does not admit"'s "whether it may be is the owner's"; it is not a window-1 probe set taken back.

**What it does not change.** Nothing else of window 1: no window-1 probe set is taken at step d; no other window-1
program, copy or re-writing runs; the rows recorded as not read (48b's eight items, 79a's four, and the readings named
with them) stay not read; 89a's options not taken ("Hold for a copy", "Re-write the sets on paper") stay not taken for
every other window-1 program; K14's entry stands. It admits no move and no answer: seven of the eight are predicted
to move against commit 2 (`3a-06` unmoved; RB-2b's design-3a.md 5.2), and those seven are among the 29 predicted moves
that answer 101a (Q-155-58, "Ask at the stop") admits none of, so a move of one at a step d is read as 94a, 98a and
101a say. It does not itself hash the eight into the step-d snippet manifest; that is the
session's step on RB-2b's files before RB-4.

**It is written after runs were seen**, as the rest of this text is, and after RB-2b's predictions for these eight
were seen; whether that makes it weaker evidence is left to the owner. The alternatives not taken in answer 102a
("Re-derive from the words"; "Development checks only") are the owner's, quoted above.
''' % (a102, rows)
s = s + sec
open(P, "w", encoding="utf-8").write(s)
print(hashlib.sha256(s.encode()).hexdigest())
