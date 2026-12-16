// SJL-15.5 B-1 redo, commit 3d snippet 3d-23-dynamic-function-var-param [S], written 2026-12-16 at RB-17 (paper), a DRAFT:
// not in s155/b1/inputs; a diag run or a v13 list change only by an owner answer (design-3d.md 7).
// a Function constructor body var or function of a parameter's name (FastCompiler L308-321's host filter); no gated input covers it
var f = Function("a", "var a; return a;");
var g = Function("a", "function a() {} return typeof a;");
var h = Function("a = 1", "var a; return a;");
var k = Function("a", "b", "var b = a + 1; return b;");
print("3d-23-dynamic-function-var-param => " + [f(5), g(1), h(), k(1, 9)].join(","));
