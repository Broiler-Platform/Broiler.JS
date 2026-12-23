function row(id, fn) {
  var r;
  try { r = String(fn()); } catch (e) { r = 'THROWS ' + ((e && e.constructor && e.constructor.name) || typeof e); }
  print(id + ' => ' + r);
}
let topLevelLet = 1;
row('es-script-let-outside-function', function () { return eval('var topLevelLet;'); });
row('es-function-block-let', function () { let a; { return eval('var a;'); } });
row('es-function-no-conflict', function () { let a; eval('var b = 2;'); return b; });
row('es-catch-simple', function () { try { throw 1; } catch (x) { eval('var x = 3;'); return x; } });
row('es-parameter-against-var', function () { function f(a) { eval('var a = 4;'); return a; } return f(1); });
row('es-method-super-property', function () { var o = { m() { return eval('if (0) super.x; "ok"'); } }; return o.m(); });
row('es-function-super-property', function () { function f() { return eval('if (0) super.x; "ok"'); } return f(); });
row('es-field-arguments', function () { class C { f = eval('if (0) arguments; "ok"'); } return new C().f; });
row('es-field-new-target', function () { class C { f = eval('if (0) new.target; "ok"'); } return new C().f; });
row('es-derived-constructor-super-call', function () { var r; class B {} class C extends B { constructor() { r = eval('if (0) super(); "ok"'); super(); } } new C(); return r; });
row('es-base-constructor-super-call', function () { class C { constructor() { eval('if (0) super(); "ok"'); } } new C(); return 'accepted'; });
row('es-private-name-visible', function () { class C { #p = 1; m() { return eval('this.#p'); } } return new C().m(); });
row('es-private-name-undeclared', function () { class C { m() { return eval('if (0) this.#q; "ok"'); } } return new C().m(); });
row('es-private-name-nested', function () { class A { #a = 1; m() { class B { #b = 2; n(o) { return eval('o.#a + this.#b'); } } return new B().n(this); } } return new A().m(); });
/* =>
es-script-let-outside-function => undefined|es-function-block-let => THROWS SyntaxError|es-function-no-conflict => 2|es-catch-simple => 3|es-parameter-against-var => 4|es-method-super-property => ok|es-function-super-property => THROWS SyntaxError|es-field-arguments => THROWS SyntaxError|es-field-new-target => ok|es-derived-constructor-super-call => ok|es-base-constructor-super-call => THROWS SyntaxError|es-private-name-visible => 1|es-private-name-undeclared => THROWS SyntaxError|es-private-name-nested => 3
*/
