// RB-20 reader tests-and-moves, candidate DRAFT for commit 3e (paper; not a step input): DX1: a direct eval only in a nested arrow writes the function's local and parameter
function f() { var x = 1; (() => eval("x = 2"))(); return x; }
function g(a) { (() => eval("a = 5"))(); return a + ":" + arguments[0]; }
print("c3e-03-arrow-eval-writes-local => " + f() + "|" + g(1));
