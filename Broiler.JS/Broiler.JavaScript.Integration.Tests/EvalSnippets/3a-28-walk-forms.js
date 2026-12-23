var out = [];
class A { #p = 1; static s = 2; static { out.push(A.s); } get p() { return this.#p; } *gen() { yield 3; } async am() { return 4; } }
var a = new A(); out.push(a.p, [...a.gen()][0]);
var o = { k: { m: 5 } }; out.push(o?.k?.m, o?.z?.m);
lbl: for (var i of [6, 7]) { for (var j in { u: 1 }) { out.push(i); continue lbl; } }
var { p: [q, ...rest] = [8, 9] } = {}; out.push(q, rest.length);
function T(s, ...v) { return s.raw[0] + v.length; } out.push(T`x${1}y`);
switch (out.length) { case 0: break; default: out.push(/a+/g.test("aa")); }
try { null.f; } catch ({ name }) { out.push(name); } finally { out.push("fin"); }
function N() { return new.target === N; } out.push(new N() instanceof N);
var arrow = async (z = 1) => z; out.push(typeof arrow);
print("3a-28-walk-forms => " + out.join(","));
/* =>
3a-28-walk-forms => 2,1,3,5,,6,7,8,1,x1,true,TypeError,fin,true,function
*/
