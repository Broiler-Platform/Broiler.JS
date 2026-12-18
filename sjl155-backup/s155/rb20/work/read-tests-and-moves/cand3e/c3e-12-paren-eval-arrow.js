// RB-20 reader tests-and-moves, candidate DRAFT for commit 3e (paper; not a step input): K5: (eval)(...) in a function and in an arrow inside it
function f() { var x = 1; (eval)("var x = 2"); return x; }
function g() { var x = 1; (() => (eval)("var x = 2"))(); return x; }
function h() { var x = 1; ((eval))("x = 3"); return x; }
print("c3e-12-paren-eval-arrow => " + f() + ":" + g() + ":" + h());
