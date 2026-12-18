// RB-17 reader (tests-and-moves) candidate for commit 3d, a DRAFT (not a step input; paper only, 2026-12-16).
// SC: the funcEnv of a named function expression (immutable; sloppy write ignored, strict TypeError)
var f = function z() { z = 1; return typeof z; };
var g = function z2() { "use strict"; try { z2 = 1; } catch (e) { return e.name; } };
var h = function z3() { var z3 = 4; return z3; };
print("td-15-named-function-expression => " + f() + "," + g() + "," + h() + "," + typeof z);
