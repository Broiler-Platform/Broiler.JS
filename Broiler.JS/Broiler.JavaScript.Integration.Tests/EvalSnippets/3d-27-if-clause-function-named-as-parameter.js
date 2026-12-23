function f(g) { if (true) function g() { return 2; } return typeof g; }
function h(g) { var r = 0; if (true) function g() { return 3; } return r + "," + typeof g; }
print("3d-27-if-clause-function-named-as-parameter => " + f(1) + "," + h(1));
/* =>
3d-27-if-clause-function-named-as-parameter => number,0,number
*/
