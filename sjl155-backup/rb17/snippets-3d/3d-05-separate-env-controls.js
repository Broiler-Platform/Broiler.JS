// SJL-15.5 B-1 redo, commit 3d snippet 3d-05-separate-env-controls [S], written 2026-12-16 at RB-17 (paper), a DRAFT:
// not in s155/b1/inputs; a diag run or a v13 list change only by an owner answer (design-3d.md 7).
// functions and an arrow with parameter expressions keep 3c composition (the V010 family)
function f(a, b = () => a) { var a = 2; return a + "," + b(); }
function g(a, h = () => a) { function a() {} return typeof a + "," + h(); }
var k = (a, b = () => a) => { var a = 2; return a + "," + b(); };
print("3d-05-separate-env-controls => " + f(1) + "|" + g(1) + "|" + k(1));
