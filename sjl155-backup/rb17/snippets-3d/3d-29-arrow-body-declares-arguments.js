// SJL-15.5 B-1 redo, commit 3d snippet 3d-29-arrow-body-declares-arguments [S], written 2026-12-16 at RB-17 (paper), a DRAFT:
// not in s155/b1/inputs; a diag run or a v13 list change only by an owner answer (design-3d.md 7).
// an arrow whose body declares arguments, with a direct eval (VisitCallExpression L806's list test), and one that does not
function f(a) { var g = () => { var arguments = 5; return eval("arguments"); }; return g(); }
function h(a) { var k = () => eval("arguments[0]"); return k(); }
print("3d-29-arrow-body-declares-arguments => " + f(1) + "," + h(7));
