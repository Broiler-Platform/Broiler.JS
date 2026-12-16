// SJL-15.5 B-1 redo, commit 3e (stage RB-20, paper): a DRAFT snippet of design-3e.md section 7, not a step input.
// Row(s): AB1 (R-3c-7), 137a. Block functions named eval and arguments in an arrow with parameter expressions.
function outer() { var g = (a = 1) => { { function eval() { return "fe"; } } var t; try { t = typeof eval + "|" + eval(); } catch (e) { t = e.name; } return t; }; return g(); }
function outer2() { var g = (a = 1) => { var t = typeof arguments; { function arguments() { return "fa"; } } return t + "|" + typeof arguments; }; return g(); }
print("3e-08-nonsimple-arrow-eval-named => " + outer() + ":" + outer2(5));
