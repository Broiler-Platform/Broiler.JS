// SJL-15.5 B-1 redo, commit 3e (stage RB-20, paper): a DRAFT snippet of design-3e.md section 7, not a step input.
// Row(s): FF5 (K5). (eval)(...) is a direct call, in a function and in an arrow.
function f() { var x = 1; (eval)("var x = 2"); return x; }
function g() { var x = 1; (() => (eval)("var x = 2"))(); return x; }
function h() { var x = 1; ((eval))("x = 3"); return x; }
print("3e-12-paren-eval-arrow => " + f() + ":" + g() + ":" + h());
