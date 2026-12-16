// SJL-15.5 B-1 redo, commit 3e (stage RB-20, paper): a DRAFT snippet of design-3e.md section 7, not a step input.
// Row(s): FF5, FF4. Parameter eval vs body eval in a function with parameter expressions.
function f(a = eval("var z = 1"), b = () => z) { var z = 2; return b() + "," + z; }
function g(a = 1, b = () => typeof y) { eval("var y = 3"); return b() + "," + y; }
print("3e-09-param-eval-vs-body => " + f() + "|" + g());
