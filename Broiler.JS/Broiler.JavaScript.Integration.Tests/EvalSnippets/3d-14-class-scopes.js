var r = [];
class K { static m() { try { K = 1; } catch (e) { return e.name; } } }
r.push(K.m());
var E = class Inner { static n() { return typeof Inner; } };
r.push(E.n(), typeof Inner);
{ class B {} }
r.push(typeof B);
class K2 {} K2 = 5; r.push(typeof K2);
print("3d-14-class-scopes => " + r.join(","));
/* =>
3d-14-class-scopes => TypeError,function,undefined,undefined,number
*/
