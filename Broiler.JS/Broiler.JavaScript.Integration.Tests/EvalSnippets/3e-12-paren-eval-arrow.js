function f() { var x = 1; (eval)("var x = 2"); return x; }
function g() { var x = 1; (() => (eval)("var x = 2"))(); return x; }
function h() { var x = 1; ((eval))("x = 3"); return x; }
print("3e-12-paren-eval-arrow => " + f() + ":" + g() + ":" + h());
/* =>
3e-12-paren-eval-arrow => 2:1:3
*/
