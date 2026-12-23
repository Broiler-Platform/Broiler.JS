function f() { var g = () => v; let v = 5; return g(); }
function h(p) { { let p = 2; } return p; }
print("3d-22-function-lexical-collisions => " + f() + "," + h(1));
/* =>
3d-22-function-lexical-collisions => 5,1
*/
