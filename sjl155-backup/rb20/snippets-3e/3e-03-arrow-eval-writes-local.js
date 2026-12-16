// SJL-15.5 B-1 redo, commit 3e (stage RB-20, paper): a DRAFT snippet of design-3e.md section 7, not a step input.
// Row(s): FF5 (scalar gate), FF3. A direct eval only in a nested arrow writes a local and a mapped parameter.
function f() { var x = 1; (() => eval("x = 2"))(); return x; }
function g(a) { (() => eval("a = 5"))(); return a + ":" + arguments[0]; }
print("3e-03-arrow-eval-writes-local => " + f() + "|" + g(1));
