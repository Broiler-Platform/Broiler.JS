// RB-24 (SJL-15.5 B-1 redo), designer, paper only: node's answers (the reference oracle; ECMA-262 where node and the
// edition agree) for the NE1 forms design-3f names, beside the design's predictions for o3e and for 3f. The predictions
// are the design's [inference] from code at o3e (design-3f 3 and 9), not runs: no Broiler.JS binary was built or run.
// Each form runs in a fresh vm context: 'script' as a Script, 'indirect' as indirect-eval code ((0, eval)(src)) in that
// context, 'module' as a SourceTextModule (needs --experimental-vm-modules) whose default export's 'n' or 'name' is read.
// Run (cwd rb24/work): node --experimental-vm-modules design/ne-forms.js > design/ne-forms-node.tsv
'use strict';
const vm = require('vm');

// id, group, mode, source, o3e predicted, 3f predicted, basis
const F = [
  ['V039', 'P', 'indirect', 'var f = function () {}; f.name', '""', '"f"', 'probe; rows.tsv L242 at 3e; 3.1, 3.2'],
  ['V040', 'P', 'indirect', 'var o = {}; o.q = function () {}; o.q.name', '""', '""', 'probe; no site'],
  ['V041', 'P', 'indirect', 'var a; a ??= function () {}; a.name', '""', '"a"', 'probe; rows.tsv L244; 3.3'],
  ['V042', 'P', 'indirect', 'var x = (function () {}); x.name', '""', '"x"', 'probe; rows.tsv L245; 3.1, 3.2'],
  ['V043', 'P', 'indirect', 'var y = (0, function () {}); y.name', '""', '""', 'probe; comma: no name, clear kept'],
  ['V044', 'P', 'indirect', 'class C { static #m = function () {}; static n() { return C.#m.name; } } C.n()', '"#m"', '"#m"', 'probe; field gate 3.4'],
  ['V045', 'P', 'indirect', 'var [k = function () {}] = []; k.name', '"k"', '"k"', 'probe; destructuring family left (R-3f-1)'],
  ['A01', 'A', 'indirect', 'var g = () => 1; g.name', '""', '"g"', 'root var, arrow; 3.1'],
  ['A02', 'A', 'indirect', 'var h = async function () {}; h.name', '""', '"h"', 'root var, async; 3.1'],
  ['A03', 'A', 'indirect', 'var i = function* () {}; i.name', '""', '"i"', 'root var, generator; 3.1'],
  ['A04', 'A', 'indirect', 'var b = 0; b ||= function () {}; b.name', '""', '"b"', 'root var, ||=; 3.3'],
  ['A05', 'A', 'indirect', 'var c = 1; c &&= () => 1; c.name', '""', '"c"', 'root var, &&=; 3.3'],
  ['A06', 'A', 'indirect', 'var C = class {}; C.name', '"C"', '"C"', 'declarator class: the hint names it at o3e; unchanged'],
  ['A07', 'A', 'indirect', 'var D; D ??= class {}; D.name', '""', '"D"', 'root var, ??= class (named after creation); 3.3'],
  ['A08', 'A', 'script', 'var o = { f: 1 }; with (o) { var f = function () {}; } o.f.name', '""', '"f"', 'with-object store; 3.1'],
  ['A09', 'A', 'script', 'var o = { a: null }; with (o) { a ??= function () {}; } o.a.name', '""', '"a"', 'no static slot, with; 3.3'],
  ['A10', 'A', 'script', 'globalThis.u = null; u ??= () => 1; u.name', '""', '"u"', 'no static slot, global property; 3.3'],
  ['A11', 'A', 'script', "var h; (function (p = eval('1')) { h = function () {}; })(); h.name", '"h"', '"h"', 'eval shadow, =; store infers [inference, medium]; 3.3'],
  ['A12', 'A', 'script', "var h2; (function (p = eval('1')) { h2 ??= function () {}; })(); h2.name", '"h2"', '"h2"', 'eval shadow, ??=; store infers [inference, medium]; 3.3'],
  ['A13', 'A', 'indirect', 'var a; (a) ??= function () {}; a.name', '""', '""', 'parenthesised target: clear kept'],
  ['A14', 'A', 'indirect', 'let l = function () {}; l.name', '"l"', '"l"', 'lexical binding infers at o3e; unchanged'],
  ['A15', 'A', 'script', "eval('var f = function () {}; f.name')", '"f"', '"f"', 'direct eval at global (vector ne1/0019 match at 3e)'],
  ['A16', 'A', 'script', 'var e1; e1 = function () {}; e1.name', '"e1"', '"e1"', 'plain = names explicitly at o3e already'],
  ['A17', 'A', 'indirect', 'var z = function w() {}; z.name', '"w"', '"w"', 'own name; no site'],
  ['K01', 'K', 'script', 'var a; [(a) = function () {}] = []; a.name', '"a"', '"a"', 'K7 second form: destructuring family left (R-3f-1); away from node, kept'],
  ['K02', 'K', 'script', 'var t; ({ k: (t) = function () {} } = {}); t.name', '"t"', '"t"', 'K7 second form, object; kept'],
  ['K03', 'K', 'indirect', 'var a; [(a) = function () {}] = []; a.name', '""', '""', 'K7 in indirect-eval code: the store does not infer; kept'],
  ['K04', 'K', 'script', "var k = 'q'; var C = class { static [k]() {} }; C.name", '"C"', '"C"', 'K7 first form (JSC-238): declarator hint; kept'],
  ['K05', 'K', 'script', "var k = 'q'; var C; C = class { static [k]() {} }; C.name", '"C"', '"C"', 'JSC-238 by assignment; named after creation; kept'],
  ['K06', 'K', 'script', "var k = 'name'; var C = class { static [k]() {} }; typeof C.name", '"function"', '"function"', 'JSC-238: a static name method overrides'],
  ['N01', 'N', 'script', 'var C; C = class { static n = this.name }; C.n', '""', '""', 'name before statics at an assignment: NE1 6 half (R-3f-2)'],
  ['N02', 'N', 'script', 'var o = { k: class { static n = this.name } }; o.k.n', '""', '""', 'object value: R-3f-2'],
  ['N03', 'N', 'script', "var o = { ['k' + 1]: class { static n = this.name } }; o.k1.n", '""', '""', 'computed key: R-3f-2'],
  ['N04', 'N', 'script', 'var C = class { static n = this.name }; C.n', '"C"', '"C"', 'declarator: the hint; unchanged'],
  ['N05', 'N', 'module', 'export default class { static n = this.name }', '""', '""', 'export default: Module.cs unchanged (e-class-neg row stays failed)'],
  ['S01', 'S', 'script', 'var r; try { throw function () {}; } catch (e) { r = e.name; } r', '[open]', '[open] = o3e', 'store-time inference outside the model; 3f adds no clear'],
  ['S02', 'S', 'script', 'var arr = [function () {}]; var a2; a2 ??= arr[0]; a2.name', '[open]', '[open] = o3e', 'a pending function reaching a store; 3f adds no clear'],
  ['S03', 'S', 'script', 'var v; for (v of [function () {}]); v.name', '[open]', '[open] = o3e', 'for-of store; 3f adds no clear'],
  ['O01', 'O', 'script', '({ m: function () {} }).m.name', '"m"', '"m"', 'data entry; gate from the model, name from the key'],
  ['O02', 'O', 'script', '({ m() {} }).m.name', '"m"', '"m"', 'method: own predicate kept'],
  ['O03', 'O', 'script', "({ ['x' + 1]: () => 1 }).x1.name", '"x1"', '"x1"', 'computed key: Key answer gates the spill'],
  ['O04', 'O', 'script', "var s = Symbol('d'); ({ [s]: function () {} })[s].name", '"[d]"', '"[d]"', 'symbol key'],
  ['O05', 'O', 'script', 'class C { 1e3 = function () {} } new C()[1000].name', '[open]', '[open] = o3e', 'literal key format: the compiler keeps its own string (3.4)'],
  ['O06', 'O', 'script', 'Object.getPrototypeOf({ __proto__: function () {} }).name', '""', '""', 'proto setter: no site (both)'],
  ['O07', 'O', 'script', "Object.getOwnPropertyDescriptor({ ['__proto__']: function () {} }, '__proto__').value.name", '"__proto__"', '"__proto__"', 'computed __proto__ names'],
  ['O08', 'O', 'script', 'class C { __proto__ = function () {} } new C().__proto__.name', '"__proto__"', '"__proto__"', 'field __proto__ names'],
  ['O09', 'O', 'script', '({ get g() {} }, Object.getOwnPropertyDescriptor({ get g() {} }, "g").get.name)', '"get g"', '"get g"', 'accessor: own predicate'],
  ['O10', 'O', 'script', 'function f(g = function () {}) { return g.name; } f()', '"g"', '"g"', 'parameter default: destructuring family left'],
];

async function run(mode, src) {
  const ctx = vm.createContext({});
  try {
    if (mode === 'script') return JSON.stringify(vm.runInContext(src, ctx));
    if (mode === 'indirect') return JSON.stringify(vm.runInContext('(0, eval)(' + JSON.stringify(src) + ')', ctx));
    const m = new vm.SourceTextModule(src, { context: ctx });
    await m.link(() => { throw new Error('no imports'); });
    await m.evaluate();
    return JSON.stringify(m.namespace.default.n);
  } catch (e) {
    return 'THROWS ' + (e && e.name) + ': ' + (e && e.message);
  }
}
(async () => {
  console.log('# node ' + process.version + '; design-3f forms; fields: id group mode node o3e-predicted 3f-predicted direction basis source');
  for (const [id, g, mode, src, o3e, p3f, basis] of F) {
    const node = await run(mode, src);
    const dir = o3e === p3f ? 'unchanged' : (p3f === node ? 'toward' : (o3e === node ? 'away' : 'other'));
    console.log([id, g, mode, node, o3e, p3f, dir, basis, src].join('\t'));
  }
})();
