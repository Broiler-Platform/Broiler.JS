// RB-24 reader (row-and-model), paper only: node's answer for each NE1 form, as a Script and as indirect-eval code
// (the probes' mode, prelude.js L45-50), each in a fresh vm context; module forms as vm.SourceTextModule when the
// process has --experimental-vm-modules. Prints "<id>\t<script answer>\t<indirect-eval answer>" (or "<id>\tmodule\t<answer>").
// Run (cwd this folder): node --experimental-vm-modules ne1-oracle.js
'use strict';
const vm = require('vm');
const forms = [
  ['f01-V039', "var f = function () {}; f.name"],
  ['f02-V041', "var a; a ??= function () {}; a.name"],
  ['f03-V042', "var x = (function () {}); x.name"],
  ['f04-V040', "var o = {}; o.q = function () {}; o.q.name"],
  ['f05-V043', "var y = (0, function () {}); y.name"],
  ['f06-V044', "class C { static #m = function () {}; static n() { return C.#m.name; } } C.n()"],
  ['f07-V045', "var [k = function () {}] = []; k.name"],
  ['f08-K7-paren-array-target', "var a; [(a) = function () {}] = []; a.name"],
  ['f09-K7-paren-object-target', "var t; ({ k: (t) = function () {} } = {}); t.name"],
  ['f10-K7-paren-shorthand-ok', "var t; ({ t = function () {} } = {}); t.name"],
  ['f11-paren-assign', "var a; (a) = function () {}; a.name"],
  ['f12-paren-logical', "var a; (a) ??= function () {}; a.name"],
  ['f13-JSC238-var-static-computed-method', "var k = 'm'; var C = class { static [k]() {} }; C.name"],
  ['f14-JSC238-assign-static-computed-field', "var k = 'm'; var C; C = class { static [k] = 1 }; C.name"],
  ['f15-JSC238-static-computed-name-key', "var k = 'name'; var C = class { static [k]() {} }; typeof C.name"],
  ['f16-class-static-this-name-var', "var C = class { static n = this.name }; C.n"],
  ['f17-class-static-this-name-assign', "var C; C = class { static n = this.name }; C.n"],
  ['f18-class-static-this-name-logical', "var C; C ??= class { static n = this.name }; C.n"],
  ['f19-class-static-this-name-objlit', "var o = { C: class { static n = this.name } }; o.C.n"],
  ['f20-class-static-this-name-objlit-computed', "var k = 'K'; var o = { [k]: class { static n = this.name } }; o.K.n"],
  ['f21-class-static-this-name-field', "class D { static C = class { static n = this.name } } D.C.n"],
  ['f22-class-static-this-name-field-computed', "var k = 'K'; class D { static [k] = class { static n = this.name } } D.K.n"],
  ['f23-class-static-this-name-private-field', "class D { static #C = class { static n = this.name }; static g() { return D.#C.n; } } D.g()"],
  ['f24-class-static-this-name-param-default', "function f(C = class { static n = this.name }) { return C.n; } f()"],
  ['f25-class-static-this-name-binding-default', "var [C = class { static n = this.name }] = []; C.n"],
  ['f26-class-static-this-name-assign-default', "var C; [C = class { static n = this.name }] = []; C.n"],
  ['f27-class-static-this-name-paren', "var C = (class { static n = this.name }); C.n"],
  ['f28-class-static-block-this-name-assign', "var C, r; C = class { static { r = this.name; } }; r"],
  ['f29-class-static-name-field-assign', "var C; C = class { static name = 'z' }; C.name"],
  ['f30-class-static-name-order', "var C = class { static n = this.name; static name = 'z' }; C.n + ',' + C.name"],
  ['f31-class-static-name-method-assign', "var C; C = class { static name() {} }; typeof C.name"],
  ['f32-class-own-name', "var C = class D {}; C.name"],
  ['f33-symbol-keys', "var s = Symbol('d'), t = Symbol(), e = Symbol(''); var o = { [s]: function () {}, [t]: function () {}, [e]: () => 0 }; [o[s].name, o[t].name, o[e].name].join('|')"],
  ['f34-accessors', "var q = Symbol('q'); var o = { get g() { return 1; }, set s(v) {}, get [q]() { return 1; }, set [Symbol()](v) {} }; var d = Object.getOwnPropertyDescriptors(o); var ss = Object.getOwnPropertySymbols(o); [d.g.get.name, d.s.set.name, d[ss[0]].get.name, JSON.stringify(d[ss[1]].set.name)].join('|')"],
  ['f35-methods', "var o = { m() {}, ['x' + 1]() {}, *g() {}, async a() {} }; [o.m.name, o.x1.name, o.g.name, o.a.name].join('|')"],
  ['f36-class-accessors-methods', "var k = 'kk'; class C { get g() { return 1; } static set [k](v) {} m() {} static #p() {} static pn() { return C.#p.name; } } [Object.getOwnPropertyDescriptor(C.prototype, 'g').get.name, Object.getOwnPropertyDescriptor(C, 'kk').set.name, C.prototype.m.name, C.pn()].join('|')"],
  ['f37-proto-key', "var o = { __proto__: function () {} }; var p = Object.getPrototypeOf(o); JSON.stringify(p.name) + '|' + Object.prototype.hasOwnProperty.call(o, '__proto__')"],
  ['f38-proto-key-computed', "var o = { ['__proto__']: function () {} }; Object.getOwnPropertyDescriptor(o, '__proto__').value.name"],
  ['f39-proto-key-string', "var o = { '__proto__': function () {} }; JSON.stringify(Object.getPrototypeOf(o).name)"],
  ['f40-proto-shorthand-is-own', "var __proto__ = function () {}; var o = { __proto__ }; Object.getOwnPropertyDescriptor(o, '__proto__').value.name"],
  ['f41-class-field-proto', "class C { __proto__ = function () {} } Object.getOwnPropertyDescriptor(new C(), '__proto__').value.name"],
  ['f42-numeric-keys', "var o = { 1e3: function () {}, 0x10: function () {}, 0.000001: function () {}, 1e21: function () {}, 1n: function () {}, 0x10n: () => 0, .5: () => 0, 1_0: () => 0 }; Object.keys(o).map(function (k) { return k + '=' + o[k].name; }).join('|')"],
  ['f43-class-numeric-keys', "class C { 1e3 = function () {}; 'a b' = function () {}; static 0x10n = () => 0 } var c = new C(); [c[1000].name, c['a b'].name, C[16].name].join('|')"],
  ['f44-chain', "var a, b; a = b = function () {}; a.name + ',' + b.name"],
  ['f45-compound', "var x = 1; x *= function () {}; typeof x"],
  ['f46-forin-var', "for (var x = function () {} in {}); x.name"],
  ['f47-for-let', "for (let i = function () {}; ;) { var r = i.name; break; } r"],
  ['f48-param-passthrough', "function id(p) { return p.name; } JSON.stringify(id(function () {}))"],
  ['f49-store-copy', "var g = function () {}; var f; f = g; f.name"],
  ['f50-undeclared-global', "u1 = function () {}; u1.name"],
  ['f51-with', "var o = { w: 0 }; with (o) { w = function () {}; } o.w.name"],
  ['f52-with-var', "var o = { w: 0 }; with (o) { var w = function () {}; } o.w.name"],
  ['f53-static-block-site', "var r; class C { static { var f = function () {}; r = f.name; } } r"],
  ['f54-catch-default', "var r; try { throw {}; } catch ({ k: p = function () {} }) { r = p.name; } r"],
  ['f55-arrow-async-gen', "var g = function* () {}; var h = async function* () {}; var a = async () => 1; var w = () => 0; [g.name, h.name, a.name, w.name].join('|')"],
  ['f56-nested-parens', "var v = ((() => 0)); v.name"],
  ['f57-let-class', "let c = class {}; c.name"],
  ['f58-cond', "var c = true ? function () {} : 0; JSON.stringify(c.name)"],
  ['f59-shorthand-assign-default', "var x; ({ x = function () {} } = {}); x.name"],
  ['f60-obj-binding-default', "var { k: p = function () {} } = {}; p.name"],
  ['f61-assign-member-default', "var o = {}; [o.p = function () {}] = []; JSON.stringify(o.p.name)"],
  ['f62-nested-pattern-default', "var r = (function () { var a; [{ a } = function () {}] = []; return typeof a; })(); r"],
  ['f63-class-expr-with-name-and-static-name', "var C = class { static n = C; }; typeof C.n"],
  ['f64-anon-class-heritage-name', "var C = class extends (class {}) {}; Object.getPrototypeOf(C).name + '|' + C.name"],
  ['f65-default-ctor-name', "var C; C = class extends Object {}; C.name"],
  ['f66-logical-and-or', "var x = 1, y = 0; x &&= function () {}; y ||= () => 0; x.name + ',' + y.name"],
  ['f67-assign-anon-class-static-computed-key-this', "var k = 'name'; var C; C = class { static [k] = this.name }; JSON.stringify(C.name)"],
  ['f68-var-anon-class-static-computed-key-this', "var k = 'name'; var C = class { static [k] = this.name }; JSON.stringify(C.name)"],
];
function show(v) { return typeof v === 'string' ? JSON.stringify(v) : String(v); }
function run(src, indirect) {
  const ctx = vm.createContext({});
  try {
    if (indirect) { ctx.__src = src; return show(vm.runInContext('(0, eval)(__src)', ctx)); }
    return show(vm.runInContext(src, ctx));
  } catch (e) { return 'THROWS ' + (e && e.name) + ': ' + (e && e.message); }
}
console.log('# node ' + process.version);
for (const [id, src] of forms) console.log(id + '\t' + run(src, false) + '\t' + run(src, true));
async function modules() {
  if (typeof vm.SourceTextModule !== 'function') { console.log('# modules: vm.SourceTextModule unavailable'); return; }
  const cases = [
    ['m01-default-class-static', "export default class { static n = this.name }", (ns) => ns.default.n + '|' + ns.default.name],
    ['m02-default-paren-class-static', "export default (class { static n = this.name });", (ns) => ns.default.n + '|' + ns.default.name],
    ['m03-default-fn', "export default function () {}", (ns) => ns.default.name],
    ['m04-default-arrow', "export default () => 1;", (ns) => ns.default.name],
    ['m05-default-comma', "export default (0, function () {});", (ns) => JSON.stringify(ns.default.name)],
    ['m06-default-comma-class', "export default (0, class {});", (ns) => JSON.stringify(ns.default.name)],
    ['m07-default-gen', "export default function* () {}", (ns) => ns.default.name],
    ['m08-default-named', "export default function f() {}", (ns) => ns.default.name],
  ];
  for (const [id, src, read] of cases) {
    let out;
    try {
      const m = new vm.SourceTextModule(src, { context: vm.createContext({}) });
      await m.link(() => { throw new Error('no imports'); });
      await m.evaluate();
      out = read(m.namespace);
    } catch (e) { out = 'THROWS ' + (e && e.name) + ': ' + (e && e.message); }
    console.log(id + '\tmodule\t' + out);
  }
}
modules();
