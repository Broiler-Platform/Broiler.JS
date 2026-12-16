// SJL-15.5 B-1 redo, commit 3e (stage RB-20, paper): a DRAFT snippet of design-3e.md section 7, not a step input.
// Row(s): FF5 (scalar gate: a field initialiser). A direct eval in a class field initialiser reads the enclosing function's local.
function f() { var x = "fi"; class C { y = eval("x"); } return new C().y; }
var r; try { r = f(); } catch (e) { r = e.name; }
print("3e-26-class-field-eval-reads-local => " + r);
