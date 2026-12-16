// SJL-15.5 B-1 redo, commit 3e (stage RB-20, paper): a DRAFT snippet of design-3e.md section 7, not a step input.
// Row(s): AB1, R-3c-7 (L843-848), 137a. The same in an arrow with parameter expressions: the copy-out sets the arrow's own var.
function g() { var h = (a = 1) => { var arguments; { function arguments() {} } return typeof arguments; };
  return h() + "|" + typeof arguments; }
print("3e-25-nonsimple-arrow-var-arguments-block-fn => " + g());
