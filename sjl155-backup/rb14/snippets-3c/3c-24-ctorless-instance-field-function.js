// SJL-15.5 B-1 redo, commit 3c snippet 3c-24-ctorless-instance-field-function [S], written 2026-12-15 at RB-14 (paper), a DRAFT step input:
// not in s155/b1/inputs; a v13 list change only by an owner answer (design-3c.md 7, Q-155-100).
// a function in an instance field of a class with no explicit constructor is class code, strict; the same with a constructor (control)
class C { f = function () { return this === undefined; }; }
class D { constructor() {} f = function () { return this === undefined; }; }
var g = new C().f, h = new D().f;
print("3c-24-ctorless-instance-field-function => " + g() + ":" + h());
