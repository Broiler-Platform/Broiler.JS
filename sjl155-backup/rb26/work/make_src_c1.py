import hashlib, os, sys

# make_src_c1.py <src root> <src-c1 root>: RB-26's remake c1 of o3f's source under answer 152a (remake-c1.md):
# copies the five declared files of b1/c3f/src to b1/c3f/src-c1 (each opened with mode x), changing only
# Statements/FastCompiler.VisitVariableDeclaration.cs (the explicit wrapper skipped for a class expression, its comment
# reworded) and one comment sentence of Expressions/FastCompiler.VisitAssignmentExpression.cs (SI-4(1)). Every old
# text must occur exactly once and hold no carriage return; every new comment line is at most 120 columns.
src, dst = sys.argv[1], sys.argv[2]
P = "Broiler.JS/Broiler.JavaScript.Compiler/"
paths = [
    P + "Expressions/FastCompiler.VisitAssignmentExpression.cs",
    P + "Expressions/FastCompiler.VisitObjectLiteral.cs",
    P + "FastCompiler.cs",
    P + "Statements/FastCompiler.VisitVariableDeclaration.cs",
    P + "Syntax/FastCompiler.ModelFacts.cs",
]
I = " " * 24
VD_OLD = (
    I + "// Row NE1 (commit 3f; answers 131a and 148a): where the model passes no name, a pending\n"
    + I + "// name is cleared as before; where it passes one, the value is named with it explicitly, so\n"
    + I + "// that the name no longer depends on the store below inferring it (an eval code's root\n"
    + I + "// variable, a plain local, a with object's property and a for-loop temporary do not).\n"
    + I + "if (namedEvaluationName == null)\n"
    + I + "    initExpr = BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod, initExpr, BExpression.Constant(\"\"), BExpression.Constant(false));\n"
    + I + "else\n"
    + I + "    initExpr = BExpression.Call(null, PrepareAnonymousFunctionNameForFieldMethod, initExpr, BExpression.Constant(namedEvaluationName, typeof(string)));\n"
)
VD_NEW = (
    I + "// Row NE1 (commit 3f; answers 131a, 148a and 152a): where the model passes no name, a pending\n"
    + I + "// name is cleared as before; where it passes one, a function or arrow is named with it\n"
    + I + "// explicitly, so that the name no longer depends on the store below inferring it (an eval\n"
    + I + "// code's root variable, a plain local, a with object's property and a for-loop temporary do\n"
    + I + "// not). A class is not: the hint above named it when it was created, before its static\n"
    + I + "// elements, and the runtime's placeholder test would only read its name field again.\n"
    + I + "if (namedEvaluationName == null)\n"
    + I + "    initExpr = BExpression.Call(null, PrepareAnonymousFunctionNameForDestructuringMethod, initExpr, BExpression.Constant(\"\"), BExpression.Constant(false));\n"
    + I + "else if (d.Init is not AstClassExpression)\n"
    + I + "    initExpr = BExpression.Call(null, PrepareAnonymousFunctionNameForFieldMethod, initExpr, BExpression.Constant(namedEvaluationName, typeof(string)));\n"
)
J = " " * 20
VA_OLD = (
    J + "// sm/Function/function-name-assignment). For a writable binding this is\n"
    + J + "// equivalent to the setter's own inference (same target name).\n"
)
VA_NEW = (
    J + "// sm/Function/function-name-assignment). For a writable binding named after the source\n"
    + J + "// binding this equals the setter's own inference.\n"
)
edits = {paths[3]: (VD_OLD, VD_NEW), paths[0]: (VA_OLD, VA_NEW)}
for old, new in edits.values():
    assert "\r" not in old and "\r" not in new
    for line in new.split("\n"):
        assert "//" not in line or len(line) <= 120, (len(line), line)
for p in paths:
    data = open(os.path.join(src, p), "rb").read()
    if p in edits:
        old, new = (s.encode("utf-8") for s in edits[p])
        assert data.count(old) == 1, (p, data.count(old))
        data = data.replace(old, new)
    out = os.path.join(dst, p)
    os.makedirs(os.path.dirname(out), exist_ok=True)
    with open(out, "xb") as f:
        f.write(data)
    print(hashlib.sha256(data).hexdigest(), p, "changed" if p in edits else "copied")
