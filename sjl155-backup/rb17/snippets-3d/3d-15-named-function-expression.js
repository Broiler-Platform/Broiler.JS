// SJL-15.5 B-1 redo, commit 3d snippet 3d-15-named-function-expression [S], written 2026-12-16 at RB-17 (paper), a DRAFT:
// not in s155/b1/inputs; a diag run or a v13 list change only by an owner answer (design-3d.md 7).
// a named function expression's own name scope (immutable; a sloppy write is ignored, a strict one throws)
var f = function z() { z = 1; return typeof z; };
var g = function z2() { "use strict"; try { z2 = 1; } catch (e) { return e.name; } };
var h = function z3() { var z3 = 4; return z3; };
print("3d-15-named-function-expression => " + f() + "," + g() + "," + h() + "," + typeof z);
