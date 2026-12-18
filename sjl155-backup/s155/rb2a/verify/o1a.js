const old = `var proto = { set x(v) { this.got = v; } };
var o = { __proto__: proto, run: function () { for (var i = 0; i <= 9; i++) super.x = i; return this.got; } };
o.run();`;
const neu = `var proto = { set x(v) { this.got = v; } };
var o = { __proto__: proto, run() { for (var i = 0; i <= 9; i++) super.x = i; return this.got; } };
o.run();`;
for (const [n,s] of [['old',old],['new',neu]]) { try { console.log(n, String((0,eval)(s))); } catch (e) { console.log(n, e.name+': '+e.message); } }
for (const s of ['function* g(a, a) {}','async function f(a, a) {}','"use strict"; function* g(a, a) {}','"use strict"; async function f(a, a) {}']) { try { (0,eval)(s); console.log('ok', s);} catch(e){console.log(e.name+': '+e.message, '|', s);} }
