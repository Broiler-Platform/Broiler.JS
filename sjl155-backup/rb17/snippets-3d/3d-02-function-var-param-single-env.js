// SJL-15.5 B-1 redo, commit 3d snippet 3d-02-function-var-param-single-env [S], written 2026-12-16 at RB-17 (paper), a DRAFT:
// not in s155/b1/inputs; a diag run or a v13 list change only by an owner answer (design-3d.md 7).
// a non-arrow function without parameter expressions: the body var is the parameter binding (no own binding)
function f(a) { var a; return a; }
function g({ a }) { var a; return a; }
function r(...a) { var a; return a.length; }
var o = { m([a]) { var a; return a; }, set s(v) { var v; this.w = v; } };
o.s = 8;
class C { constructor({ p }) { var p; this.p = p; } }
print("3d-02-function-var-param-single-env => " + [f(1), g({ a: 2 }), r(1, 2, 3), o.m([4]), o.w, new C({ p: 9 }).p].join(","));
