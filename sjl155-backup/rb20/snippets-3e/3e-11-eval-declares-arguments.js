// SJL-15.5 B-1 redo, commit 3e (stage RB-20, paper): a DRAFT snippet of design-3e.md section 7, not a step input.
// Row(s): FF3 (eager), FF5. A direct eval declares var arguments in a function, an arrow and a non-simple function.
function f(a) { eval("var arguments = 9"); return arguments; }
function g() { return (() => { eval("var arguments = 3"); return arguments; })(); }
function h(a = 0) { eval("var arguments = 4"); return arguments; }
print("3e-11-eval-declares-arguments => " + f(1) + ":" + g() + ":" + h());
