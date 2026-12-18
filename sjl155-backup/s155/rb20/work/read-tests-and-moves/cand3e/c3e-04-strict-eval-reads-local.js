// RB-20 reader tests-and-moves, candidate DRAFT for commit 3e (paper; not a step input): DX2: a strict function's direct eval reads its local and its arguments
function f(a) { "use strict"; var v = a; return eval("v + arguments.length"); }
print("c3e-04-strict-eval-reads-local => " + f(1, 2));
