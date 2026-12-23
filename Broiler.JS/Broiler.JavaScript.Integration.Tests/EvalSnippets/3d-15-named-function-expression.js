var f = function z() { z = 1; return typeof z; };
var g = function z2() { "use strict"; try { z2 = 1; } catch (e) { return e.name; } };
var h = function z3() { var z3 = 4; return z3; };
print("3d-15-named-function-expression => " + f() + "," + g() + "," + h() + "," + typeof z);
/* =>
3d-15-named-function-expression => function,TypeError,4,undefined
*/
