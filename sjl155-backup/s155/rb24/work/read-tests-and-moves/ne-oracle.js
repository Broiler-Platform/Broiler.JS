// RB-24 reader (tests-and-moves): node's answers for the NE1 probes, K7's forms and candidate 3f forms.
// Each form runs three ways where it is a Script: by an indirect eval (the probes' tt), by a direct eval inside a
// function-free Script position, and as a Script through vm.runInThisContext. Modules run by dynamic import of a
// data: URL. Usage: node ne-oracle.js
'use strict';
const vm = require('vm');
function show(v) {
  if (v === null) return 'null';
  if (v === undefined) return 'undefined';
  if (typeof v === 'string') return JSON.stringify(v);
  if (typeof v === 'number' || typeof v === 'boolean') return String(v);
  return typeof v;
}
function run(how, src) {
  try {
    if (how === 'indirect') return show((0, eval)(src));
    if (how === 'direct') return show(vm.runInNewContext('eval(src)', { src }));
    return show(vm.runInNewContext(src, {}));
  } catch (e) {
    return 'THROWS ' + ((e && e.constructor && e.constructor.name) || typeof e) + ': ' + String(e && e.message);
  }
}
const forms = [
  ['V039-NE1', 'var f = function () {}; f.name'],
  ['V040-NE1', 'var o = {}; o.q = function () {}; o.q.name'],
  ['V041-NE1', 'var a; a ??= function () {}; a.name'],
  ['V042-NE1', 'var x = (function () {}); x.name'],
  ['V043-NE1', 'var y = (0, function () {}); y.name'],
  ['V044-NE1', 'class C { static #m = function () {}; static n() { return C.#m.name; } } C.n()'],
  ['V045-NE1', 'var [k = function () {}] = []; k.name'],
  ['K7-paren-dstr', 'var a; [(a) = function () {}] = []; a.name'],
  ['K7-paren-dstr-obj', 'var a; ({ q: (a) = function () {} } = {}); a.name'],
  ['K7-jsc238-static-computed-method', "var k = 'm'; var C = class { static [k]() {} }; C.name"],
  ['K7-jsc238-static-computed-field', "var k = 'm'; var C = class { static [k] = 1 }; C.name"],
  ['K7-jsc238-static-computed-name-method', "var k = 'name'; var C = class { static [k]() {} }; typeof C.name"],
  ['K7-jsc238-static-computed-name-field', "var k = 'name'; var C = class { static [k] = 'q' }; C.name"],
  ['K7-jsc238-static-literal-name-field', "var C = class { static name = 'q' }; C.name"],
  ['K7-jsc238-static-literal-name-method', 'var C = class { static name() {} }; typeof C.name'],
  ['K7-jsc238-static-block-sees-name', 'var r; var C = class { static { r = this.name; } }; r'],
  ['K7-jsc238-static-field-sees-name', 'var r; var C = class { static f = (r = this.name) }; r'],
  ['K7-jsc238-computed-static-sees-name', "var r; var k = 'f'; var C = class { static [k] = (r = this.name) }; r"],
  ['let-class', 'let c = class {}; c.name'],
  ['const-arrow', 'const g = () => 1; g.name'],
  ['obj-value', 'var o = { m: function () {} }; o.m.name'],
  ['obj-value-class', 'var o = { m: class {} }; o.m.name'],
  ['obj-proto', 'var o = { __proto__: function () {} }; Object.getPrototypeOf(o).name'],
  ['obj-proto-computed', "var o = { ['__proto__']: function () {} }; o.__proto__.name"],
  ['assign-id', 'var h; h = function () {}; h.name'],
  ['assign-paren-target', 'var h; (h) = function () {}; h.name'],
  ['assign-paren-value', 'var h; h = (function () {}); h.name'],
  ['assign-comma', 'var h; h = (0, function () {}); h.name'],
  ['logical-or', 'var b = 0; b ||= () => 1; b.name'],
  ['logical-and', 'var b = 1; b &&= function () {}; b.name'],
  ['logical-nullish-paren-target', 'var b; (b) ??= function () {}; b.name'],
  ['compound', "var b = ''; b += function () {}; typeof b"],
  ['named-fe', 'var z = function w() {}; z.name'],
  ['dstr-obj-var', 'var { p = () => 0 } = {}; p.name'],
  ['dstr-obj-var-renamed', 'var { q: p = () => 0 } = {}; p.name'],
  ['dstr-assign-arr', 'var a; [a = function () {}] = []; a.name'],
  ['dstr-assign-obj-short', 'var a; ({ a = function () {} } = {}); a.name'],
  ['dstr-assign-obj-prop', 'var a; ({ q: a = function () {} } = {}); a.name'],
  ['dstr-assign-member', 'var o = {}; [o.a = function () {}] = []; o.a.name'],
  ['computed-key', "var o = { ['c' + 1]: function () {} }; o.c1.name"],
  ['symbol-key', "var s = Symbol('d'); var o = { [s]: function () {} }; o[s].name"],
  ['symbol-key-nodesc', 'var s = Symbol(); var o = { [s]: function () {} }; o[s].name'],
  ['numeric-key', 'var o = { 1: function () {} }; o[1].name'],
  ['string-key', "var o = { 'a b': function () {} }; o['a b'].name"],
  ['param-default', 'function f(g = function () {}) { return g.name; } f()'],
  ['field', 'class C { x = function () {}; } new C().x.name'],
  ['field-computed', "var k = 'y'; class C { [k] = function () {}; } new C().y.name"],
  ['field-symbol', "var s = Symbol('t'); class C { [s] = () => 0; } new C()[s].name"],
  ['field-private', 'class C { #p = () => 0; g() { return this.#p.name; } } new C().g()'],
  ['field-static-class', 'class C { static D = class {}; } C.D.name'],
  ['field-anon-class-static-name', "class C { static D = class { static name = 'z' }; } C.D.name"],
  ['getter', "var o = { get x() { return 1; } }; Object.getOwnPropertyDescriptor(o, 'x').get.name"],
  ['setter-computed', "var k = 'y'; var o = { set [k](v) {} }; Object.getOwnPropertyDescriptor(o, 'y').set.name"],
  ['method', 'var o = { m() {} }; o.m.name'],
  ['method-computed-symbol', "var s = Symbol('q'); var o = { [s]() {} }; o[s].name"],
  ['private-method', 'class C { #m() {} g() { return this.#m.name; } } new C().g()'],
  ['private-getter', "class C { get #m() { return 1; } static g() { return 1; } } 'n/a'"],
  ['async-fn', 'var f = async function () {}; f.name'],
  ['gen-fn', 'var f = function* () {}; f.name'],
  ['async-gen-fn', 'var f = async function* () {}; f.name'],
  ['async-arrow', 'var f = async () => 0; f.name'],
  ['class-extends', 'var C = class extends Object {}; C.name'],
  ['class-static-name-getter', "var C = class { static get name() { return 'g'; } }; C.name"],
  ['annexb-for-in', 'for (var f = function () {} in {}) ; f.name'],
  ['catch-dstr', 'var r; try { throw []; } catch ([e = function () {}]) { r = e.name; } r'],
  ['for-of-dstr', 'var r; for (var [e = () => 0] of [[]]) r = e.name; r'],
  ['let-in-block', '{ let q = function () {}; q.name; }'],
  ['arrow-in-arrow', 'var f = () => () => 0; f().name'],
  ['user-name-getter-not-observed', "var r = 0; Object.defineProperty(Function.prototype, 'nameX', { get() { r++; } }); var f = function () {}; f.name + r"],
];
const out = [];
for (const [id, src] of forms) {
  for (const how of ['indirect', 'direct', 'script']) out.push([id, how, run(how, src), src].join('\t'));
}
const mods = [
  ['default-class-static-field', 'var r; export default class { static f = (r = this.name); } export { r };', 'r'],
  ['default-class', 'export default class {}', 'default.name'],
  ['default-fn', 'export default function () {}', 'default.name'],
  ['default-arrow', 'export default () => 0;', 'default.name'],
  ['default-paren-fn', 'export default (function () {});', 'default.name'],
  ['default-class-static-name', "export default class { static name = 'q' }", 'default.name'],
];
(async () => {
  for (const [id, src, what] of mods) {
    let r;
    try {
      const m = await import('data:text/javascript,' + encodeURIComponent(src));
      r = show(what === 'r' ? m.r : m.default.name);
    } catch (e) { r = 'THROWS ' + (e && e.constructor && e.constructor.name) + ': ' + (e && e.message); }
    out.push([id, 'module', r, src].join('\t'));
  }
  process.stdout.write('# node ' + process.version + '\n' + out.join('\n') + '\n');
})();
