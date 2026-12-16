// SJL-15.5 B-1 redo, commit 3e (stage RB-20, paper): a DRAFT snippet of design-3e.md section 7, not a step input.
// Row(s): AB1 (`arguments` in an arrow's entry list), 3a-39's kin. An arrow in a function: a body var arguments and a block function arguments; the arrow's own binding, not the outer object.
function g(a) { var h = () => { var r = typeof arguments; var arguments; { function arguments() {} } return r + "|" + typeof arguments; };
  return h() + "|" + typeof arguments + "|" + a; }
print("3e-24-arrow-var-arguments-block-fn => " + g(1));
