function f(a) { var a; arguments[0] = 9; return a; }
function g(a) { var a = 3; return arguments[0]; }
print("3d-04-mapped-arguments-var-param => " + f(1) + "," + g(1));
/* =>
3d-04-mapped-arguments-var-param => 9,3
*/
