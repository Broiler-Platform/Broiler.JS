// SJL-15.5 B-1 redo, commit 3c snippet 3c-05-static-field-function [S], written 2026-12-15 at RB-14 (paper), a DRAFT step input:
// not in s155/b1/inputs; a v13 list change only by an owner answer (design-3c.md 7, Q-155-100).
// a function written in a static field's initialiser is class code, strict
class C { static f = function () { return this === undefined; }; }
var g = C.f;
print("3c-05-static-field-function => " + g());
