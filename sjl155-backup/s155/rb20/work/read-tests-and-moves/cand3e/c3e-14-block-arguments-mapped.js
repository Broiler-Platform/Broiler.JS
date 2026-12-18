// RB-20 reader tests-and-moves, candidate DRAFT for commit 3e (paper; not a step input): K14 with a mapped parameter: the copy-out overwrites the binding, not the parameter
function f(a) { { function arguments() {} } a = 7; return typeof arguments + "|" + a; }
function g(a) { var t = arguments[0]; { function arguments() {} } return t + "|" + typeof arguments; }
print("c3e-14-block-arguments-mapped => " + f(1) + ":" + g(6));
