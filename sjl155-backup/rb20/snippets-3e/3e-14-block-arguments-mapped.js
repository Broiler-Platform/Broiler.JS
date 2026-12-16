// SJL-15.5 B-1 redo, commit 3e (stage RB-20, paper): a DRAFT snippet of design-3e.md section 7, not a step input.
// Row(s): AB1 / FF3 (K14). A block function named arguments overwrites the mapped object (K14).
function f(a) { { function arguments() {} } a = 7; return typeof arguments + "|" + a; }
function g(a) { var t = arguments[0]; { function arguments() {} } return t + "|" + typeof arguments; }
print("3e-14-block-arguments-mapped => " + f(1) + ":" + g(6));
