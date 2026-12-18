// RB-17 reader (tests-and-moves) candidate for commit 3d, a DRAFT (not a step input; paper only, 2026-12-16).
// SC2: the class inner name is immutable and local; the outer binding is a mutable let; block classes are local
var r = [];
class K { static m() { try { K = 1; } catch (e) { return e.name; } } }
r.push(K.m());
var E = class Inner { static n() { return typeof Inner; } };
r.push(E.n(), typeof Inner);
{ class B {} }
r.push(typeof B);
class K2 {} K2 = 5; r.push(typeof K2);
print("td-14-class-scopes => " + r.join(","));
