"""Make design-3f-addendum-2026-12-17-c2.md from the c0 text (57562bbf) by exact, asserted replacements.
The c0 file is read only; the c2 file is written new (open mode x). Run with python3 -I -B, argv: c0 path, c2 path."""
import hashlib
import sys

src, dst = sys.argv[1], sys.argv[2]
data = open(src, "rb").read()
assert hashlib.sha256(data).hexdigest().startswith("57562bbf"), "c0 sum"
text = data.decode("utf-8")

def rep(old, new):
    global text
    n = text.count(old)
    assert n == 1, (n, old[:80])
    text = text.replace(old, new)

# 1. the revision note, before the list of files the addendum goes with
rep("Files this addendum goes with: `s155/rb26/predictions-3f-c1.tsv`",
    "**Revision c2** (RB-26 addendum fixer, 2026-12-17; the c0 text `design-3f-addendum-2026-12-17.md` 57562bbf is not\n"
    "edited). It takes the RB-26 addendum lenses' findings as checked against the files (`b1/notes/RB-26-actions.log`):\n"
    "(1) **A1 is held** (C.3): src-c1 also adds the explicit naming call, and so A1's effects, at L7 (the eval shadow's\n"
    "and the arguments route's `=` write and logical arm), which the c0 restatement left out, and the c0 text recorded a\n"
    "thrown error at a logical arm as covered by 152a, a reading the session cannot make; both are put to the owner as\n"
    "Q-155-121 (`b1/c3f/q-155-121-draft.md`), and the stage stops before mk-tree; (2) A.4 says how 152a's \"classes at\n"
    "declarators move nowhere from o3e\" reads (the wrapper's removal; the L6 const head still moves by the hint);\n"
    "(3) section D names the authority for the rows 151a does not name; (4) two code quotes made exact (A.1 steps 3\n"
    "and 5). Nothing else changes; `predictions-3f-c1.tsv` (8f8cb7fe) and `b1/c3f/src-c1` (7d3f1b88) stand.\n\n"
    "Files this addendum goes with: `s155/rb26/predictions-3f-c1.tsv`")

# 2. exact quote, VisitProgram L446-L453
rep("(VisitProgram L446-L453: \"var\n   existing = ... top.GetVariable(name); if (existing != null) { existing.IsDeletable = true; return existing; }\").",
    "(VisitProgram L446-L453: \"var\n   existing = isLexicalDirectEvalBinding ? top.TryGetOwnVariable(name, out var ownVariable) ? ownVariable : null :\n"
    "   top.GetVariable(name); if (existing != null) { existing.IsDeletable = true; return existing; }\").")

# 3. exact quote, VisitAssignmentExpression L323
rep("reaches `Assign(variable.Expression, right, op)`\n   (`C/Expressions/FastCompiler.VisitAssignmentExpression.cs` L320-L323) on the same index store.",
    "reaches \"return\n   Assign(variable.Expression, right, assignmentOperator,"
    " NumberBoxingConversionSite.GuardedTreeRootIntoLocal, MissFor(identifier.Name.Value));\"\n"
    "   (`C/Expressions/FastCompiler.VisitAssignmentExpression.cs` L323) on the same index store.")

# 4. A.4: how 152a's sentence reads
rep("`C15` at the `const` head; the wrapper was a no-op on a named class) unchanged from src.",
    "`C15` at the `const` head; the wrapper was a no-op on a named class) unchanged from src. **152a's predicted \"classes\n"
    "  at declarators move nowhere from o3e\"** describes the wrapper's removal only: the `const` C-style head's class\n"
    "  (3f-14, L6) still moves from o3e's temporary name to the model's name by the hint (src and src-c1 VD L68-L69), as\n"
    "  at src; that move is design 3.9 L6's, predicted in column 6, and no unpredicted class move. `b1/c3f/remake-c1.md`\n"
    "  section 3's row \"named by the hint (unchanged from o3e and src)\" reads \"(unchanged from o3e except L6's for-head\n"
    "  temporaries, where the hint now takes the model's name)\" (remake-c1.md not edited).")

# 5. C.3 held
old_c3_start = "### C.3 A1 restated: the logical arms only (152a)\n"
i = text.index(old_c3_start)
j = text.index("### C.4 The message's items")
text = text[:i] + (
    "### C.3 A1: held for Q-155-121 (the c0 restatement does not stand)\n\n"
    "The c0 text restated A1 (away) as \"at a **logical assignment** (L2-L5, L8 sites) only: an anonymous class whose static\n"
    "`name` field holds `\"\"` (or a value whose string is `\"\"`) is renamed with the assigned name where the store does not\n"
    "itself name it; and an object-valued static `name` field's `toString` is called once more at every logical arm that\n"
    "passes a name, Script code included\", and recorded a throwing `toString` as part of A1. Two points keep that from\n"
    "standing:\n\n"
    "- **L7 is left out.** src-c1's ShadowAssign wraps the right side with the model's name at its `=` arm (src-c1 VA\n"
    "  L421-L426) and its logical arm (L455-L466), a class included; o3e's `=` arm added no call for a definition (o3e VA\n"
    "  L396-L397). A class at `=` gets no hint (only a declarator sets one), so at L7's `=` arm 3f adds one `toString`\n"
    "  call of an object-valued static `name` (a throw if it throws) and, where the forwarded target is not a `JSVariable`,\n"
    "  renames a class whose static `name` is `\"\"`. The frozen design's A1 named the rename \"at an L1-L7 site\" but the\n"
    "  extra call only \"at every declarator and logical arm\"; the c0 list drops L7 altogether. Gated reach 0 (SHADOW_ASG\n"
    "  0, STATICNAME 0).\n"
    "- **The throw.** At a logical arm whose store names nothing (a plain local or parameter, an eval root variable) o3e\n"
    "  makes no call and node returns; 3f's call throws if the `toString` throws. Q-155-120's Seen said a throw is outside\n"
    "  what 148a accepted, and 152a's label does not name one; recording it as covered is a reading the session cannot\n"
    "  make.\n\n"
    "Both go to the owner as **Q-155-121** (`b1/c3f/q-155-121-draft.md`; option 1, recommended, lists both under A1 with\n"
    "no code change; option 2 remakes VisitAssignmentExpression.cs so classes skip the new wrappers; option 3 is the\n"
    "runtime test, a sixth path). Until it is answered A1's text is open and the stage stops before mk-tree. What does\n"
    "not depend on the answer: at a **declarator** 3f adds no call and renames no class (A.3, src-c1 VD L93); 3f-17\n"
    "`[\"a18\",\"\"]|2|object` holds under option 1 (option 2 makes field 1 `\"\"`; option 3 moves the count toward node's\n"
    "0); gated reach 0 under every option. `design-check-o3f-c1.md`'s A1 row and O-4 are held with this section.\n\n"
) + text[j:]

# 6. C.4: the message's A1 sentence held
rep("name it, and an object-valued static name field is converted to a string once more there.\").",
    "name it, and an object-valued static name field is converted to a string once more there.\"). **That A1 sentence is\n"
    "held with C.3**: it leaves out L7's `=` arm; the message is rewritten as a -c2 record under Q-155-121's answer\n"
    "(`message-3f-c1.txt` not edited).")

# 7. section D: the authority for the rows 151a does not name
rep("hunks 6c6, 11c11, 13,15c13,15, 17,18c17,18).\n",
    "hunks 6c6, 11c11, 13,15c13,15, 17,18c17,18).\n"
    "The rows 151a names are 3f-13 and 3f-17; the others (3f-05, -10, -12, -14, -16, and 3f-16's direction) are filled\n"
    "under design 7.2's reading rule (\"the base run decides\" for the open and DIAG rows) and 150a (c3f-diag-1 on o3e is\n"
    "the base), from `b1/c3f/diag-1-reading.md` section 3, with no conflict.\n")

# 8. G: NEXT_Q
rep("Q-155-115 held for a timing-only step-c stop; Q-155-106 reserved; NEXT_Q Q-155-121 (none drafted:\n"
    "  the trace raised no question the answers do not cover).",
    "Q-155-115 held for a timing-only step-c stop; Q-155-106 reserved; Q-155-121 drafted (C.3; the\n"
    "  c0 text's \"none drafted\" is withdrawn); NEXT_Q Q-155-122.")

with open(dst, "x", encoding="utf-8", newline="") as f:
    f.write(text)
print(hashlib.sha256(text.encode("utf-8")).hexdigest(), text.count("\n"))
