// SJL-15.5 B-1 redo, commit 3c snippet 3c-27-ctorless-instance-field-arguments-mapping [S], written 2026-12-15 at RB-14 (paper), a DRAFT step input:
// not in s155/b1/inputs; a v13 list change only by an owner answer (design-3c.md 7, Q-155-100).
// a function in a constructor-less class's instance field has an unmapped arguments object (strict)
class C { f = function (a) { arguments[0] = 9; return a; }; }
print("3c-27-ctorless-instance-field-arguments-mapping => " + new C().f(1));
