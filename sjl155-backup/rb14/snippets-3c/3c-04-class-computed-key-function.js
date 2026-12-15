// SJL-15.5 B-1 redo, commit 3c snippet 3c-04-class-computed-key-function [S], written 2026-12-15 at RB-14 (paper), a DRAFT step input:
// not in s155/b1/inputs; a v13 list change only by an owner answer (design-3c.md 7, Q-155-100).
// a function written in a class element's computed key is class code, strict, in a sloppy Script
class C { [(function () { return this === undefined ? "strictKey" : "sloppyKey"; })()]() { return 1; } }
print("3c-04-class-computed-key-function => " + Object.getOwnPropertyNames(C.prototype).filter(function (n) { return n !== "constructor"; }).join());
