// RB-17 reader (tests-and-moves) candidate for commit 3d, a DRAFT (not a step input; paper only, 2026-12-16).
// R-3c-8(b) control: non-arrow functions with parameter expressions keep 3c composition (V010 family)
function f(a, b = () => a) { var a = 2; return a + "," + b(); }
function g(a, h = () => a) { function a() {} return typeof a + "," + h(); }
var k = (a, b = () => a) => { var a = 2; return a + "," + b(); };
print("td-05-separate-env-controls => " + f(1) + "|" + g(1) + "|" + k(1));
