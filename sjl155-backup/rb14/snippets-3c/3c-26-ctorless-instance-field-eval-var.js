// SJL-15.5 B-1 redo, commit 3c snippet 3c-26-ctorless-instance-field-eval-var [S], written 2026-12-15 at RB-14 (paper), a DRAFT step input:
// not in s155/b1/inputs; a v13 list change only by an owner answer (design-3c.md 7, Q-155-100).
// a direct eval in an arrow in a constructor-less class's instance field is strict eval code: its var stays inside
class C { f = () => { eval("var v3c26 = 1;"); return typeof v3c26; }; }
var r = new C().f();
print("3c-26-ctorless-instance-field-eval-var => " + r + ":" + typeof v3c26);
