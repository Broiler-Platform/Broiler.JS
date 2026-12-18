// RB-17 reader (tests-and-moves) candidate for commit 3d, a DRAFT (not a step input; paper only, 2026-12-16).
// R-3c-8(a): a non-arrow function without parameter expressions: the body var is the parameter (no own binding)
function f(a) { var a; return a; }
function g({ a }) { var a; return a; }
function r(...a) { var a; return a.length; }
var o = { m([a]) { var a; return a; }, set s(v) { var v; this.w = v; } };
o.s = 8;
class C { constructor({ p }) { var p; this.p = p; } }
print("td-02-function-var-param-single-env => " + [f(1), g({ a: 2 }), r(1, 2, 3), o.m([4]), o.w, new C({ p: 9 }).p].join(","));
