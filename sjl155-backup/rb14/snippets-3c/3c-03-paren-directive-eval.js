// SJL-15.5 B-1 redo, commit 3c snippet 3c-03-paren-directive-eval [S], written 2026-12-15 at RB-14 (paper), a DRAFT step input:
// not in s155/b1/inputs; a v13 list change only by an owner answer (design-3c.md 7, Q-155-100).
// eval code: its own directive makes it strict (its var stays inside); a parenthesised one does not (its var lands in f)
function f() {
  var r = eval("'use strict'; var v3c03 = 1; typeof v3c03");
  eval("('use strict'); var w3c03 = 2;");
  return r + ":" + typeof v3c03 + ":" + typeof w3c03;
}
print("3c-03-paren-directive-eval => " + f());
