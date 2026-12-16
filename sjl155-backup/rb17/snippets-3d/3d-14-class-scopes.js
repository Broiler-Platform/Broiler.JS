// SJL-15.5 B-1 redo, commit 3d snippet 3d-14-class-scopes [S], written 2026-12-16 at RB-17 (paper), a DRAFT:
// not in s155/b1/inputs; a diag run or a v13 list change only by an owner answer (design-3d.md 7).
// the class inner name is immutable and local; the outer binding is mutable; a block class is local
var r = [];
class K { static m() { try { K = 1; } catch (e) { return e.name; } } }
r.push(K.m());
var E = class Inner { static n() { return typeof Inner; } };
r.push(E.n(), typeof Inner);
{ class B {} }
r.push(typeof B);
class K2 {} K2 = 5; r.push(typeof K2);
print("3d-14-class-scopes => " + r.join(","));
