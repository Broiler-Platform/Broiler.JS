function f() { { let z = 2; eval("var w = z"); } return w; }
function g() { eval("function ef() { return 3; }"); return ef(); }
function h() { "use strict"; eval("var sv = 1"); return typeof sv; }
print("3d-18-eval-var-into-function => " + f() + "," + g() + "," + h());
/* =>
3d-18-eval-var-into-function => 2,3,undefined
*/
