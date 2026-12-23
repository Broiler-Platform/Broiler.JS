function f() { var x = 1; { var x = 2; } { var x; } return x; }
function g() { var n = 0; for (var i = 0; i < 3; i++) { var n = n + i; } return n; }
function k() { var s = 0; { var t = 5; } { s = t + 1; } return s; }
print("3d-28-block-var-registered-twice => " + f() + "," + g() + "," + k());
/* =>
3d-28-block-var-registered-twice => 2,3,6
*/
