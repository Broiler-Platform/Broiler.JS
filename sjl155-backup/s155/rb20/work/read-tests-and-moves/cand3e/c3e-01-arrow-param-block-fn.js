// RB-20 reader tests-and-moves, candidate DRAFT for commit 3e (paper; not a step input): R-3a-6 / fk-arrow: an arrow's parameter blocks its block function's alias (simple, non-simple)
var g1 = (a) => { var b = a; { function a() {} } return b + "," + typeof a; };
var g2 = (a, c = 2) => { var b = a; { function a() {} } return b + "," + typeof a; };
print("c3e-01-arrow-param-block-fn => " + g1(1) + ":" + g2(1));
