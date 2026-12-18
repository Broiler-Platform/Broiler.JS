// RB-20 reader tests-and-moves, candidate DRAFT for commit 3e (paper; not a step input): AB1: an if-clause and a case-clause function named as a parameter: no alias; without the parameter: an alias
function f(g) { if (true) function g() {} return typeof g; }
function h(g) { switch (1) { case 1: function g() {} } return typeof g; }
function k() { if (true) function g() {} return typeof g; }
print("c3e-06-if-switch-param => " + f(1) + ":" + h(1) + ":" + k());
