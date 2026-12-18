// RB-20 reader tests-and-moves, candidate DRAFT for commit 3e (paper; not a step input): R-3c-7: a non-simple arrow's block function named eval or arguments
function outer() { var g = (a = 1) => { { function eval() { return "fe"; } } return typeof eval + "|" + eval(); }; return g(); }
function outer2() { var g = (a = 1) => { var t = typeof arguments; { function arguments() { return "fa"; } } return t + "|" + typeof arguments; }; return g(); }
print("c3e-08-nonsimple-arrow-eval-named => " + outer() + ":" + outer2(5));
