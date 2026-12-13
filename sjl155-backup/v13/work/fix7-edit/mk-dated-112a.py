#!/usr/bin/env python3
"""mk-dated-112a.py: writes the 112a amendment to design-1-1c 8.1 a (v13 fix 7). The answer is quoted byte-exact from
the records file's line 1003; refuses to overwrite an existing file."""
import os, sys
S = "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2"
rec = open(S + "/common-rules-1118-reconstructed.md", encoding="utf-8").read().split("\n")
q = rec[1002]
assert q.startswith('112a (Q-155-69). "Admit it as predeclared.md 3.2 predicts'), q[:60]
out = S + "/s155/b1/notes/dated/design-1-1c-amendment-2026-12-13-112a.md"
if os.path.exists(out):
    sys.exit("exists: " + out)
text = """# Amendment to `rb2a/design-1-1c.md` (section 8.1 a), dated 2026-12-13, by the owner's answer 112a: commit 1's step a predicts the one P message move of `T041624` (module)

**Written:** 2026-12-13 (machine clock about 18:10Z), at milestone SJL-15 (work package SJL-15.5, the B-1 redo), stage
RB-5a commit 1 resumed (RB-5a-1r), by v13 fix 7. It is written **after RB-5a-1r's stop was seen**: commit 1's first
taking of steps a, b, c, c-35c and d under the v13 list `8c9058dd` (`b1/c1/{a,b,c,c-35c,d}`, kept as records), the
stage report `b1/notes/RB-5a-1r-report.md` (`c5885726`; sections 3.1 and 4, drafted questions Q-155-68 and Q-155-69)
and the owner's answers 111a and 112a. It is written **before any retake of commit 1's step a**, as 112a requires; the
session lists it in the cont list before that retake (112a: "written and listed"). **Seen before writing:**
`rb2a/design-1-1c.md` (`6f9cd11a`) section 8.1 (row a) and section 3.5; the 109a amendment
`b1/notes/dated/design-1-1c-amendment-2026-12-12-109a.md` (`8d08d4e4`, whose form this text follows);
`b1/c1/a/check-step.txt` (`e342a584`) L994 (the P move) and L318 (its K twin); `b1/c1/readings/a-reading.txt`
(`1fe93f38`) L17 and `b1/c1/readings/b-reading.txt` (`e5002470`) L26 and L39 (step b's classes: P message M, 1);
`rb2a/work/merged/cut__a0__list__predeclared.md` (`0cde59d3`, predeclared.md merged from `18345e2b`) L93-95 (section
3.2) and L201 (part C's table, "1 P message move (T041624 module)"); `rb2a/facts-1-2.md` (`c24cc5fc`) L327 (correspondence
row MR1); `v13/scripts/admit-v13.tsv` (`34820515`) L2099; at o1 (`b5e6096c`, read with `git show`)
`Broiler.JS/Broiler.JavaScript.Compiler/SyntaxValidation.cs` L343 and
`Broiler.JS/Broiler.JavaScript.Parser/SharedSyntax/SyntaxMessages.cs` L121 (`Duplicate export name '{0}'`); the records
file's answers 111a and 112a.

**Whose decision.** The owner's answer 112a to Q-155-69, quoted whole from the records file
(`sjl-rest2/common-rules-1118-reconstructed.md`, line 1003, byte-exact):

~~~~~text
""" + q + """
~~~~~

`design-1-1c.md` itself is not edited (it is a hashed record of RB-2a); this text is read with it and with the 109a
amendment. Where they differ, this text governs for commit 1's step a from its writing on. Nothing else in the design
changes.

## 1. The move this amendment records

One P input variant moves **refused -> refused with another message** at commit 1's step a:

```text
a|P|T041624|module
  reference (783e5759): refused|Broiler.JavaScript.Ast.Misc.FastParseException|Identifier 'f' has already been declared
  commit 1 (o1):        refused|Broiler.JavaScript.Ast.Misc.FastParseException|Duplicate export name 'f'
```

(`b1/c1/a/check-step.txt` L994, a NOTE by the hashed list's class-M row `admit-v13.tsv:2099`; the input is
`test/language/module-code/early-dup-export-decl.js`, T041624, module variant.) Its first diagnostic moves from
**EE0168** (`scope.lexical.duplicate`) to **EE0170** (`module.export.duplicate`): the facade now parses with the model
on (section 3.1 of the design), and the model's MR1 diagnostic is reported first [inference, consistent with
predeclared.md 3.2]. Step b classes it as P message M (one line; `b1/c1/readings/b-reading.txt` L26 and L39). Its K twin
(`a|K|T041624|module`, the same two messages, `b1/c1/a/check-step.txt` L318) is already inside 8.1 a's K M moves.

This is exactly the move predeclared.md 3.2 names ("**T041624 module**: check 3b's one refused-both line whose digest
moved, first diagnostic EE0168 (`scope.lexical.duplicate`) member off and EE0170 (`module.export.duplicate`) member on
... Class **M** at P", `rb2a/work/merged/cut__a0__list__predeclared.md` L93-95), and correspondence row MR1 ("M for
T041624 module at P (first diagnostic EE0168 -> EE0170)", `rb2a/facts-1-2.md` L327). 8.1 a cites neither; that is the
omission 112a records.

## 2. Section 8.1, row a, amended

The **P** prediction ("accepted-to-refused moves only among the 698 lines of `part-c-p-moves.tsv`, ... no P move from
refused to accepted") now reads, for commit 1: accepted-to-refused moves only among the 698 lines of
`part-c-p-moves.tsv` (as written), **and one P move refused-at-both with a moved message (M): `T041624` (module),
`Identifier 'f' has already been declared` -> `Duplicate export name 'f'`, first diagnostic EE0168 -> EE0170
(predeclared.md 3.2, MR1; answer 112a)**; no P move from refused to accepted; no other P message move. The Basis cell
gains: "predeclared.md 3.2; correspondence row MR1; answer 112a (an omission of the design's text)". The closing
"Any other move stops (Q-155-7)" stands, and now reads past this one move.

Step b's row is unchanged in words: part C's classifier classes this difference M, as it did at the first taking
(P: E 683, C1 13, T 2, M 1).

## 3. What this amendment does not do

- It admits nothing new and changes no admission: the hashed list admitted the move by class M before this text
  (`admit-v13.tsv` L2099, a row v13 fix 7 does not change), and "the c1-a move stands as admitted" (112a).
- It adds no other P or K move to 8.1 a, changes no other row of 8.1 (b, c, d and the e steps stand, d as the 109a
  amendment reads it), no declared path, no allow file (commit 1 has none: section 8.4, `A3_PREV=ref`), no v13 script.
- It does not change o1, the worktree or `b1/c1/commit-id.txt`; the retake of commit 1's steps is answer 111a's.
"""
with open(out, "w", encoding="utf-8", newline="\n") as w:
    w.write(text)
print(out)
