Q = open('/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb2a/work/fix/q46-lines.txt', encoding='utf-8').read().rstrip('\n')
E = [
("""**Status of this file: a DRAFT** (stage RB-2a of the B-1 redo, 2026-12-11). It becomes the dated text 89a orders when
the session fixes it and logs its SHA-256 with the time, before the redo's reference run. Until then it is not filed and
decides nothing. Everything below is written as the text will read once fixed.""",
"""**Status of this file: a DRAFT** (stage RB-2a of the B-1 redo, 2026-12-11; revised by the RB-2a fixer the same day).
It becomes the dated text 89a orders when the session fixes it and logs its SHA-256 with the time, before the redo's
reference run. Until then it is not filed and decides nothing. Everything below is written as the text will read once
fixed. **At fixing, before the SHA-256 is logged:** (1) this status paragraph is deleted, so that the hashed file
starts at its title line, a blank line, and the "Written" paragraph; (2) every placeholder in angle brackets is filled:
`<BACKUP>` by the commit on the session's backup branch that first holds the records file with its lines L923-L928
(B0, `75ab7695`, was pushed at 2026-12-11T07:06:07Z, the time the answers 87a to 90a carry, and the session record
after them reports B0's push, so B0 is not assumed to hold them), and `<P-RULES>`, `<P-INV>` and `<P-REPLAN>` by the
paths there of the records file, the loss inventory and the re-plan draft, each read by `git ls-tree`; (3) each
`[RECORDS ...]` quote is re-cut from that commit and checked byte-equal; the fixing step fails if any `<` placeholder
`>` of these four names remains."""),
("""(`sjl-rest2/loss-inventory.md` sections 1 and
2).""", """(the loss inventory, `<BACKUP>:<P-INV>`, sections 1 and
2)."""),
("""the revisions of 2026-12-03 to 2026-12-08 and what each says it saw; SJL-15.5's predeclared list with its addenda of
2026-12-04b, 2026-12-05 and 2026-12-06; the records rebuild's reconstruction (`common-rules-1118-reconstructed.md`, a
labelled reconstruction, with its original section "Records after the loss"), its loss inventory and re-plan; and
readings of both repositories by `git show` and `git grep`.""",
"""the revisions of 2026-12-03 to 2026-12-08 and what each says it saw; SJL-15.5's predeclared list with its addenda of
2026-12-04b, 2026-12-05 and 2026-12-06; the records rebuild's reconstruction (`<BACKUP>:<P-RULES>`, titled a
RECONSTRUCTION, whose last section "Records after the loss" holds original records, not reconstructed ones), its loss
inventory (`<BACKUP>:<P-INV>`) and re-plan (`<BACKUP>:<P-REPLAN>`); and readings of both repositories by `git show` and
`git grep`. `SCRATCH` below names the lost scratchpad, as this bundle's dated files use it."""),
("""**Whose decision.** This text is written by the owner's answer 89a of 2026-12-11, an answer of the owner's own, given
after the lost B-1 runs, the loss and the rebuilt records were seen, quoted as the records file holds it:

[RECORDS sjl-rest2/common-rules-1118-reconstructed.md L926]
""",
"""**Whose decision.** This text is written by the owner's answer 89a of 2026-12-11 to Q-155-46, an answer of the owner's
own, not one taken under the owner's direction of 2026-10-18 (the standing direction under which the session's readings
are taken), asked together with Q-155-44, Q-155-45 and Q-155-47 after the records backup B0 and the rebuild package were
seen, and answered at or before 2026-12-11T07:06:07Z (the records file's heading of answers 87 to 90, L923), after the
lost B-1 runs, the loss and the rebuilt records were seen. The records file holds the answer line only (the chosen
option's label and the session's record of its text, and the labels of the options not taken), quoted here as it holds
it; **that text is this file's decision**:

[RECORDS <BACKUP>:<P-RULES> L926] (in its section "Records after the loss", original records)
"""),
("""It is read with the answer given with it on the lost answers' words (88a), whose sentence on 79a this text makes moot:

[RECORDS sjl-rest2/common-rules-1118-reconstructed.md L925]""",
"""The question as asked is not held by any surviving record: the session's call that asked it is not in the records.
The re-plan draft's text of it, which the session asked from, is quoted for context only, cut mechanically from its
JSON lines (the question and the chosen option's description); **it is not proven byte-equal to what was asked**, and
where it differs from the answer line above (it adds "which makes 79a's re-filing under Q-155-45 moot" and "written on
paper"), the answer line decides:

[RECORDS <BACKUP>:<P-REPLAN> L282, L286] (section 9.2, the drafted call; raw JSON lines)

~~~~~text
""" + Q + """
~~~~~

It is read with the answer given with it on the lost answers' words (88a), whose sentence on 79a 89a makes moot:

[RECORDS <BACKUP>:<P-RULES> L925] (in its section "Records after the loss", original records)"""),
("""not admit) is the session's reading of 89a, labelled where it stands, and the owner may overturn it.""",
"""not admit) is the session's reading of 89a, labelled where it stands, and the owner may overturn it. It changes no rule
of Broiler.VM's or of any other bundle."""),
("""of the rule. **Its name** is the date and its subject; the name decides nothing.""",
"""of the rule. **Its name** is the date and its subject; it is filed as
`docs/evidence/sjl-15-001/dated-2026-12-11-window1-lost.md`; the name decides nothing."""),
("""Step d, as the revision of 2026-12-04b defines B-1's steps and every later dated file repeats, takes window 1's probe
sets:

[MERGED Broiler.JS:docs/evidence/sjl-15-001/decision-rule-revised-2026-12-04b.md@18345e2b L10-13]""",
"""Step d, as the revision of 2026-12-04b defines SJL-15.5's scratch steps (A-3's, taken again at B-1) and the revisions
of 2026-12-05 and 2026-12-06 repeat, takes window 1's probe sets:

[MERGED Broiler.JS@18345e2b:docs/evidence/sjl-15-001/decision-rule-revised-2026-12-04b.md L10-13]"""),
("""[MERGED Broiler.JS:docs/evidence/sjl-15-001/cutover/predeclared/a0/list/predeclared.md@18345e2b L159-171]""",
"""[MERGED Broiler.JS@18345e2b:docs/evidence/sjl-15-001/cutover/predeclared/a0/list/predeclared.md L159-171]"""),
("""in the session's transcript (`sjl-rest2/loss-inventory.md` 2.10).""",
"""in the session's transcript (the loss inventory, `<BACKUP>:<P-INV>`, section 2.10)."""),
("""1. **Window 1's probe sets are recorded as lost and are not taken at B-1's step d** (answer 89a). From this text's
   logging on, step d of every B-1 stage of the redo (the reference run at `783e5759` included, and every commit
   through 3b) takes no window-1 probe set, runs no window-1 program, and compares no window-1 answer.""",
"""1. **Window 1's probe sets are recorded as lost and are not taken at B-1's step d** (answer 89a). From this text's
   logging on, B-1's step d, at every stage (the redo's reference run at `783e5759` and its commits included, and 3c and
   the later B-1 stages), takes no window-1 probe set, runs no window-1 program, and compares no window-1 answer; the
   answer names no end point and this text adds none."""),
("""   - **Answer 48b's eight items** (seven probe items and one changed message, as the README reads "eight"), admitted by""",
"""   - **Answer 48b's eight items** (seven probe items and one changed message, as this bundle's README reads "eight",
     `README.md` L1332-1334 at `18345e2b`), admitted by"""),
("""[MERGED Broiler.JS:docs/evidence/sjl-15-001/decision-rule-revised-2026-12-04b.md@18345e2b L186-202]""",
"""[MERGED Broiler.JS@18345e2b:docs/evidence/sjl-15-001/decision-rule-revised-2026-12-04b.md L186-202]"""),
("""     2026-12-10 are lost (`faad58b8`, `35117dc8`, `b1/c3b/allow-prev.txt` `8d9ab527`); 79a as the records file holds it:

[RECORDS sjl-rest2/common-rules-1118-reconstructed.md L200] (rules line 447, byte-exact from the transcript as the reconstruction section 3 records it)""",
"""     2026-12-10 are lost (`faad58b8`, `35117dc8`, `SCRATCH/sjl-rest/s155/b1/c3b/allow-prev.txt` `8d9ab527`); 79a as the
     records file holds it:

[RECORDS <BACKUP>:<P-RULES> L200] (in its reconstructed section 3: rules line 447, byte-exact from the transcript as that section records it)"""),
("""   "Re-write the sets on paper"), none carries a window-1 probe's name, and `y04-eval-read-nested-gated.js`'s surviving
   text is not used as a probe. They are listed""",
"""   "Re-write the sets on paper"), none carries a window-1 probe's name, and `y04-eval-read-nested-gated.js`'s surviving
   text is not taken at step d, as a window-1 probe or as a new B-1 probe. This reading is of step d only: it decides
   nothing about the development checks' snippets (the redo's D1/D2 checks), which belong to the 3a design. They are listed"""),
("""- **Consequences named, not decided** (*the session's reading*): the session's reading (u) of 2026-12-06 (window-1
  moves seen in development checks, `k01`, `k02`, `k07`, `w12`, "measured at commit 3's gated steps") and K14's
  window-1 probes (`q01` to `z14`) can no longer be measured at step d; the redo's 3a and 3b designs say how their rows
  are checked by new B-1 probes, and any move a gated step shows outside the list is still Q-155-7.""",
"""- **Consequences named, not decided** (*the session's reading*): the session's reading (u) of 2026-12-06 (window-1
  moves seen in development checks, `k01`, `k02`, `k07`, `w12`, "measured at commit 3's gated steps") and K14's
  window-1 probes (the predeclared list's section 7: "q01, q02, q04; x02, x05-x08, y03, y04, y06; z01-z14") can no
  longer be measured at step d; the redo's 3a and 3b designs say how their rows are checked by new B-1 probes, and any
  move a gated step shows outside the list is still Q-155-7. **A point the owner may overturn:** the session checks
  K14's family at step d by new B-1 probes of the same shapes (a block function named `arguments` in a non-arrow
  function, in an arrow with non-simple parameters, and its copy-out), written from the merged words of answers 32-34
  and K14's entry, not from the window-1 programs' names or texts; whether that stays on the right side of 89a's
  option not taken, "Re-write the sets on paper", is the owner's to say."""),
("""- **It decides** step d's population for the redo of B-1: the engine-level vectors, this bundle's probes, and new B-1
  probes and snippets hashed before any run;""",
"""- **It decides** B-1's step d population from its logging on (the redo's stages and every later B-1 stage): the
  engine-level vectors, this bundle's probes, and new B-1 probes and snippets hashed before any run;"""),
]
