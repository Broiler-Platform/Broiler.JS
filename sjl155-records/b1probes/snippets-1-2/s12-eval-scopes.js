// SJL-15.5 B-1 redo, snippet for commits 1 and 2 (written 2026-12-11, stage RB-1b, paper; answer 94a): eval code's caller
// records and inherited context read in a Script (design-1-1c.md 3.3, rows DE3, FF6, PN1), where the compiler's answers
// before commit 1 and the model's after are designed to agree (the moves of V046's kind are indirect-eval code's, which
// the B-1 probes read). Only the outcome is printed (a value, or the exception's constructor), never a message, since
// commit 1 moves refusal texts (class M).
// Run as a Script by `--script-host`; one line per row, "<id> => <value>", an exception as its constructor's name.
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
