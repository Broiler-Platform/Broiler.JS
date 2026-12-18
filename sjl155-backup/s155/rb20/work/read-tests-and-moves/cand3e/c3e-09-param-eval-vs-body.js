// RB-20 reader tests-and-moves, candidate DRAFT for commit 3e (paper; not a step input): FF5: a direct eval in the parameters against one in the body (separate environments)
function f(a = eval("var z = 1"), b = () => z) { var z = 2; return b() + "," + z; }
function g(a = 1, b = () => typeof y) { eval("var y = 3"); return b() + "," + y; }
print("c3e-09-param-eval-vs-body => " + f() + "|" + g());
