// RB-20 reader tests-and-moves, candidate DRAFT for commit 3e (paper; not a step input): EVDA: eval code declaring arguments in a function, an arrow and a function with parameter expressions
function f(a) { eval("var arguments = 9"); return arguments; }
function g() { return (() => { eval("var arguments = 3"); return arguments; })(); }
function h(a = 0) { eval("var arguments = 4"); return arguments; }
print("c3e-11-eval-declares-arguments => " + f(1) + ":" + g() + ":" + h());
