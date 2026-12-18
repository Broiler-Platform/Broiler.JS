E = [
("an eval in a computed key or a class heritage: 0 files;", "an eval in a computed key or a class heritage: 0 files in all three subsets [scan: `wide-check.py` part 3];"),
("""- **Q-155-48** (commit 1's step c and 48d's "follow-up"): recommended "Admit it at commit 1, revise at 1a".
- **Q-155-49** (whether the redo re-makes the recorded defects, and where readings (h), (i), (n), (o) land):
  recommended "Recorded order, defects not re-made".""",
"""Numbered after RB-1's two unconditional questions (Q-155-48, the rule for a move against the previous commit; Q-155-49,
PR-155-20 in the redo; `s155/v13/spec-v13.md` section 9 and its scripts), so that the four go in one call:

- **Q-155-50** (commit 1's step c and 48d's "follow-up"): recommended "Admit it at commit 1, revise at 1a".
- **Q-155-51** (whether the redo re-makes the recorded defects, where readings (h), (i), (n), (o) land, how reading
  (i)'s condition is read, and the paths commit 1 changes outside the compiler folder, section 3.1): recommended
  "Recorded order, defects not re-made"."""),
("""nothing else; commit 1a revises it as 48d says; what it does not admit: any other step-c failure, any other answer of
that test, any failure of it at 1a or later; it changes no class or row of the rule.""",
"""nothing else; commit 1a revises it as 48d says; what it does not admit: any other step-c result than 90a reads (a
fail-then-pass is host timing; both takings failing stops), any other answer of that test, any failure of it at 1a or
later; it changes no class or row of the rule. **Its list is one row in the form v13's hashed list carries**
(`<step kind> TAB <key glob> TAB <reference answer pattern> TAB <answer pattern> TAB <source>`,
`s155/v13/scripts/mk-admit-v13.py`'s docstring), step kind `c`, the key being that test as v13's step-c keys name it,
reference answer `pass`, answer `fail` with a SyntaxError at the parse; v13 admits no step-c test today ("no step c or
closure-suite test", the same docstring), so this option needs RB-1 to add the step-c reading to `mk-admit-v13.py` and
`check-step-v13.py`, reviewed and self-tested (RB-3) before RB-4."""),
("""3. **The offset key**: the compiler's `eval` token offset and the model callee's offset agree for eval code (base offset
   `code.Offset`), for parenthesised callees (K5) and for template-built sources.""",
"""3. **The offset key**: the compiler's `eval` token offset and the unwrapped model callee's offset (section 3.3) agree
   for eval code (base offset `code.Offset`), for parenthesised callees (`T053160`; K5) and for template-built sources;
   a miss throws, so a fault shows as a crash at K.
7. **Context of a key or a heritage**: FF6's containment by a function's own code and PN1's heritage rule (section 3.3)
   against the specification text (node v22 accepts `class C extends (eval("(o) => #x in o"), Object) { #x }`, which the
   specification refuses, so the edition's answer there is read from the specification, not from V8)."""),
]
