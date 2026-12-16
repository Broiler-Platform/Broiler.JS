// SJL-15.5 B-1 redo, commit 3e (stage RB-20, paper): a DRAFT snippet of design-3e.md section 7, not a step input.
// Row(s): FF5 (scalar gate). eval?.() is indirect (no local), a strict direct eval reads a local.
function f() { var v = "l"; return eval?.("typeof v"); }
function g() { "use strict"; var v = "s"; return eval("v"); }
print("3e-19-optional-and-strict-eval => " + f() + "|" + g());
