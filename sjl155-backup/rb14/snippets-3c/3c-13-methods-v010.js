// SJL-15.5 B-1 redo, commit 3c snippet 3c-13-methods-v010 [S], written 2026-12-15 at RB-14 (paper), a DRAFT step input:
// not in s155/b1/inputs; a v13 list change only by an owner answer (design-3c.md 7, Q-155-100).
// V010's shape in an object method, a class constructor and a class method; a setter control
var o = { m(a, b = () => a) { var a = 2; return a + "," + b(); }, set s(v = () => 0) { var v = 4; this.w = String(v); } };
class C { constructor(a, b = () => a) { var a = 5; this.r = a + "," + b(); } k(a, b = () => a) { var a = 6; return a + "," + b(); } }
o.s = undefined;
print("3c-13-methods-v010 => " + o.m(1) + "|" + new C(1).r + "|" + new C(0).k(1) + "|" + o.w);
