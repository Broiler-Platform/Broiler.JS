// SJL-15.5 B-1 redo, commit 3e (stage RB-20, paper): a DRAFT snippet of design-3e.md section 7, not a step input.
// Row(s): AB1 (IsIfClauseFunction, switch). If-clause and case functions named like a non-arrow's parameter: no alias.
function f(g) { if (true) function g() {} return typeof g; }
function h(g) { switch (1) { case 1: function g() {} } return typeof g; }
function k() { if (true) function g() {} return typeof g; }
print("3e-06-if-switch-param => " + f(1) + ":" + h(1) + ":" + k());
