// RB-17 reader (tests-and-moves) candidate for commit 3d, a DRAFT (not a step input; paper only, 2026-12-16).
// R-3c-8(a) at FastCompiler L308-321: a Function constructor body var or function of a parameter name (one environment)
var f = Function("a", "var a; return a;");
var g = Function("a", "function a() {} return typeof a;");
var h = Function("a = 1", "var a; return a;");
var k = Function("a", "b", "var b = a + 1; return b;");
print("td-23-dynamic-function-var-param => " + [f(5), g(1), h(), k(1, 9)].join(","));
