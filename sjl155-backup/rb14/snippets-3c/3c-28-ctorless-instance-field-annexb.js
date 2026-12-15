// SJL-15.5 B-1 redo, commit 3c snippet 3c-28-ctorless-instance-field-annexb [S], written 2026-12-15 at RB-14 (paper), a DRAFT step input:
// not in s155/b1/inputs; a v13 list change only by an owner answer (design-3c.md 7, Q-155-100).
// a block function in a function in a constructor-less class's instance field is not copied out (strict)
class C { f = function () { { function g3c28() {} } return typeof g3c28; }; }
print("3c-28-ctorless-instance-field-annexb => " + new C().f());
