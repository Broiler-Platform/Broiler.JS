// SJL-15.5 B-1 redo, commit 3e (stage RB-20, paper): a DRAFT snippet of design-3e.md section 7, not a step input.
// Row(s): FF3 (Arguments null; eager rule). Without parameter expressions a top-level function or let named arguments leaves no arguments object; a direct eval reads the body binding.
function f() { function arguments() { return 1; } return eval("typeof arguments"); }
function g() { let arguments = 7; return eval("arguments"); }
print("3e-28-arguments-null-eval => " + f() + "|" + g());
