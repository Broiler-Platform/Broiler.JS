// SJL-15.1 (Broiler.JS's half): the correspondence probes' shared prelude, bundle sjl-14-001's inherited-context
// prelude (docs/evidence/sjl-14-001/inherited-context/prelude.js) unchanged but for these first lines.
// tt compiles one probe by an indirect eval, so that a probe one engine refuses stops only its own line; a probe sets
// __reached as its first statement, so "THROWS (template)" says the probe was refused before any of it ran.
// Broiler.JS's shell has print; Broiler.VM's test262 realm has none, so there the lines are collected and handed
// back in one uncaught Error the conformance root prints (epilogue.js).
var __lines = [];
var __reached = false;
var __v;
var __host = typeof __vmTest === 'undefined' && typeof print === 'function';
function out(s) { s = String(s); if (__host) print(s); else __lines.push(s); }
// A string is printed quoted, every code unit outside printable ASCII (and " and \) as \uXXXX.
function q(s) {
  var r = '';
  for (var i = 0; i < s.length; i++) {
    var c = s.charCodeAt(i);
    if (c < 0x20 || c > 0x7e || c === 0x22 || c === 0x5c) r += '\\u' + ('0000' + c.toString(16)).slice(-4);
    else r += s.charAt(i);
  }
  return '"' + r + '"';
}
function plain(s) {
  var r = '';
  for (var i = 0; i < s.length; i++) {
    var c = s.charCodeAt(i);
    r += c < 0x20 || c > 0x7e ? '\\u' + ('0000' + c.toString(16)).slice(-4) : s.charAt(i);
  }
  return r;
}
function show(v) {
  if (v === null) return 'null';
  if (v === undefined) return 'undefined';
  if (typeof v === 'string') return q(v);
  if (typeof v === 'number') return Object.is(v, -0) ? '-0' : String(v);
  if (typeof v === 'boolean') return String(v);
  return typeof v;
}
function errName(e) { return (e && e.constructor && e.constructor.name) || typeof e; }
function t(label, fn) {
  var r;
  try { r = show(fn()); }
  catch (e) { r = 'THROWS ' + errName(e) + ': ' + plain(String(e && e.message)); }
  out(label + ' => ' + r);
}
// tt: compiles the probe's program by an indirect eval (global code, sloppy unless the program says otherwise), so
// that a program one engine refuses stops only its own line. The program sets __reached just before its direct eval.
function tt(label, src) {
  var r;
  __reached = false;
  try { r = show((0, eval)(src)); }
  catch (e) { r = (__reached ? 'THROWS ' : 'THROWS (template) ') + errName(e) + ': ' + plain(String(e && e.message)); }
  out(label + ' => ' + r);
}
// SJL-15.5 B-1 redo: the B-1 probe set for RB-4 and every step d (answers 89a, 95a, 99a, 100a; session readings
// (xi) and (xii)), assembled 2026-12-11 at the end of RB-3, paper, before any run. 86 probes: the 79 of
// b1/inputs/b1probes-79 (RB-1b's set with 100a's probe) in their order, then the 4 of rb2b/b1probes-3a (design-3a
// section 6) and the 3 of rb2c/b1probes-3b (design-3b section 8), every tt line byte for byte.
// Run as bundle sjl-15-001's probes are: prelude.js + one tt(id, source) line + epilogue.js per probe, by
// run_probes.sh with PROGRAM=probes-b1.js (the stage scripts' run_b1_probes). Expected answers: expected.tsv.
// de3-param-initialiser-var-arguments is at the edition's answer "SyntaxError" (answer 100a; node 22 answers "2",
// beside it in manifest.tsv). Every other probe's expected answer is node 22's.
tt("de3-indirect-block-let", "__reached = true; var r = 'none'; { let a; try { eval('var a;'); } catch (e) { r = e.name; } } r");
tt("de3-indirect-nested-direct", "__reached = true; let b; var r = 'none'; try { eval(\"eval('var b;')\"); } catch (e) { r = e.name; } r");
tt("de3-indirect-no-conflict", "__reached = true; let c; eval('var d = 4;'); typeof d");
tt("de3-function-indirect-inner-ok", "__reached = true; function f() { let g; return (0, eval)(\"let h; var r = 'ok'; try { eval('var g;'); } catch (e) { r = e.name; } r\"); } f()");
tt("de3-function-indirect-inner-conflict", "__reached = true; function f() { let g; return (0, eval)(\"let h; var r = 'ok'; try { eval('var h;'); } catch (e) { r = e.name; } r\"); } f()");
tt("de3-catch-simple-in-function", "__reached = true; function f() { try { throw 1; } catch (x) { eval('var x = 3;'); return x; } } f()");
tt("de3-param-initialiser-var-arguments", "__reached = true; var r; try { r = String((function (a = eval('var arguments; 2')) { return a; })()); } catch (e) { r = e.name; } r");
tt("de3-paren-eval-reads-local", "__reached = true; function f() { var x = 'local'; return (eval)('x'); } f()");
tt("de3-paren-paren-eval-declares", "__reached = true; function f() { ((eval))('var y = 2;'); return typeof y; } f()");
tt("de3-paren-eval-strict", "__reached = true; function f() { 'use strict'; (eval)('var z = 3;'); return typeof z; } f()");
tt("de3-optional-eval-is-indirect", "__reached = true; function f() { var w = 'local'; return eval?.('typeof w'); } f()");
tt("ff6-field-direct-arguments", "__reached = true; var r; class C { f = eval('if (0) arguments; \"ok\"'); } try { r = new C().f; } catch (e) { r = e.name; } r");
tt("ff6-field-direct-newtarget", "__reached = true; var r; class C { f = eval('if (0) new.target; \"ok\"'); } try { r = new C().f; } catch (e) { r = e.name; } r");
tt("ff6-field-direct-super-property", "__reached = true; var r; class C { f = eval('if (0) super.x; \"ok\"'); } try { r = new C().f; } catch (e) { r = e.name; } r");
tt("ff6-field-direct-super-call", "__reached = true; var r; class C extends Object { f = eval('if (0) super(); \"ok\"'); } try { r = new C().f; } catch (e) { r = e.name; } r");
tt("ff6-field-arrow-arguments", "__reached = true; var r; class C { f = () => eval('if (0) arguments; \"ok\"'); } try { r = new C().f(); } catch (e) { r = e.name; } r");
tt("ff6-field-arrow-newtarget", "__reached = true; var r; class C { f = () => eval('if (0) new.target; \"ok\"'); } try { r = new C().f(); } catch (e) { r = e.name; } r");
tt("ff6-field-indirect-arguments", "__reached = true; var r; class C { f = (0, eval)('if (0) arguments; \"ok\"'); } try { r = new C().f; } catch (e) { r = e.name; } r");
tt("ff6-static-block-newtarget", "__reached = true; var r; class C { static { try { r = eval('if (0) new.target; \"ok\"'); } catch (e) { r = e.name; } } } r");
tt("ff6-static-block-super-property", "__reached = true; var r; class C { static { try { r = eval('if (0) super.x; \"ok\"'); } catch (e) { r = e.name; } } } r");
tt("ff6-static-block-super-call", "__reached = true; var r; class C extends Object { static { try { r = eval('if (0) super(); \"ok\"'); } catch (e) { r = e.name; } } } r");
tt("ff6-derived-ctor-direct-super-call", "__reached = true; var r; class B {} class C extends B { constructor() { try { r = eval('if (0) super(); \"ok\"'); } catch (e) { r = e.name; } super(); } } new C(); r");
tt("ff6-derived-ctor-indirect-super-call", "__reached = true; var r; class B {} class C extends B { constructor() { try { r = (0, eval)('if (0) super(); \"ok\"'); } catch (e) { r = e.name; } super(); } } new C(); r");
tt("ff6-derived-ctor-arrow-super-call", "__reached = true; var r; class B {} class C extends B { constructor() { (() => { try { r = eval('if (0) super(); \"ok\"'); } catch (e) { r = e.name; } })(); super(); } } new C(); r");
tt("ff6-base-ctor-direct-super-call", "__reached = true; var r; class C { constructor() { try { r = eval('if (0) super(); \"ok\"'); } catch (e) { r = e.name; } } } new C(); r");
tt("ff6-base-ctor-direct-super-property", "__reached = true; var r; class C { constructor() { try { r = eval('if (0) super.x; \"ok\"'); } catch (e) { r = e.name; } } } new C(); r");
tt("ff6-method-indirect-super-property", "__reached = true; ({ m() { try { return (0, eval)('if (0) super.x; \"ok\"'); } catch (e) { return e.name; } } }).m()");
tt("ff6-method-nested-direct-super-property", "__reached = true; ({ m() { try { return eval(\"eval('if (0) super.x; \\\"ok\\\"')\"); } catch (e) { return e.name; } } }).m()");
tt("ff6-function-direct-newtarget", "__reached = true; function f() { try { return eval('if (0) new.target; \"ok\"'); } catch (e) { return e.name; } } f()");
tt("ff6-top-direct-newtarget", "__reached = true; var r; try { r = eval('if (0) new.target; \"ok\"'); } catch (e) { r = e.name; } r");
tt("ff6-key-method-in-function-super", "__reached = true; function f() { try { class C { [eval('if (0) super.x; \"k\"')]() {} } return 'ok'; } catch (e) { return e.name; } } f()");
tt("ff6-key-method-in-method-super", "__reached = true; ({ m() { try { class C { [eval('if (0) super.x; \"k\"')]() {} } return 'ok'; } catch (e) { return e.name; } } }).m()");
tt("ff6-key-field-in-function-arguments", "__reached = true; function f() { try { class C { [eval('if (0) arguments; \"k\"')] = 1; } return 'ok'; } catch (e) { return e.name; } } f()");
tt("ff6-key-static-field-top-newtarget", "__reached = true; var r; try { class C { static [eval('if (0) new.target; \"k\"')] = 1; } r = 'ok'; } catch (e) { r = e.name; } r");
tt("ff6-key-static-field-in-function-newtarget", "__reached = true; function f() { try { class C { static [eval('if (0) new.target; \"k\"')] = 1; } return 'ok'; } catch (e) { return e.name; } } f()");
tt("ff6-key-object-method-in-field", "__reached = true; var r; class C { f = { [eval('if (0) arguments; \"k\"')]() {} }; } try { new C(); r = 'ok'; } catch (e) { r = e.name; } r");
tt("pn1-no-class-function", "__reached = true; function f() { try { return eval('if (0) #p in {}; \"ok\"'); } catch (e) { return e.name; } } f()");
tt("pn1-nested-class-both", "__reached = true; class A { #a; m() { class B { #b; n() { try { return eval('if (0) #a in {}; if (0) #b in {}; \"ok\"'); } catch (e) { return e.name; } } } return new B().n(); } } new A().m()");
tt("pn1-heritage-outer-name", "__reached = true; class A { #a; m() { try { class B extends (eval('if (0) #a in {}; Object')) {} return 'ok'; } catch (e) { return e.name; } } } new A().m()");
tt("pn1-field-arrow", "__reached = true; class C { #p = 3; f = () => eval('if (0) this.#p; \"ok\"'); } new C().f()");
tt("pn1-static-block", "__reached = true; var r; class C { static #s = 1; static { r = eval('if (0) C.#s; \"ok\"'); } } r");
tt("ff2-destructured-shadow-var", "__reached = true; function f({ a }) { var a; return a; } f({ a: 4 })");
tt("ff2-default-shadow-var", "__reached = true; function f(a, b = a) { var b; return b; } f(6)");
tt("ff2-rest-shadow-var", "__reached = true; function f(...r) { var r; return r.length; } f(1, 2, 3)");
tt("ff2-destructured-shadow-function", "__reached = true; function f([a]) { function a() {} return typeof a; } f([1])");
tt("ff2-default-unmapped", "__reached = true; function f(a = 0) { arguments[0] = 7; return a; } f(1)");
tt("ff2-rest-unmapped", "__reached = true; function f(a, ...r) { a = 9; return arguments[0]; } f(1)");
tt("ff2-method-destructured", "__reached = true; ({ m({ a }) { var a; return a; } }).m({ a: 2 })");
tt("ff2-setter-destructured", "__reached = true; var o = { set s([v]) { var v; this.w = v; } }; o.s = [8]; o.w");
tt("ff2-class-ctor-destructured", "__reached = true; class C { constructor({ p }) { var p; this.p = p; } } new C({ p: 3 }).p");
tt("ff2-generator-default", "__reached = true; (function* (a = 1) { var a; yield a; })().next().value");
tt("ff2-arrow-destructured", "__reached = true; (({ a }) => { var a; return a; })({ a: 5 })");
tt("ff2-class-method-rest-arguments", "__reached = true; class C { m(...r) { return arguments.length + ':' + r.length; } } new C().m(1, 2)");
tt("dup-sloppy-plain-function", "__reached = true; function f(a, a) { return a; } f(1, 2)");
tt("dup-strict-generator", "__reached = true; var r; try { (0, eval)(\"'use strict'; function* g(a, a) {}\"); r = 'ok'; } catch (e) { r = e.name; } r");
tt("dup-strict-async", "__reached = true; var r; try { (0, eval)(\"'use strict'; async function f(a, a) {}\"); r = 'ok'; } catch (e) { r = e.name; } r");
tt("dup-sloppy-arrow", "__reached = true; var r; try { (0, eval)('(a, a) => 1'); r = 'ok'; } catch (e) { r = e.name; } r");
tt("dup-sloppy-method", "__reached = true; var r; try { (0, eval)('({ m(a, a) {} })'); r = 'ok'; } catch (e) { r = e.name; } r");
tt("dup-sloppy-non-simple", "__reached = true; var r; try { (0, eval)('function f(a, a = 1) {}'); r = 'ok'; } catch (e) { r = e.name; } r");
tt("msg-ea0007-function-block", "__reached = true; function f() { let y; { eval('var y;'); } } f()");
tt("msg-ea0007-indirect-let", "__reached = true; let z; eval('var z;')");
tt("dynfn-valid-params-body", "__reached = true; Function('a', 'b', 'return a * b;')(6, 7)");
tt("dynfn-body-closes-early", "__reached = true; var r; try { Function('}); (function () {'); r = 'ok'; } catch (e) { r = e.name; } r");
tt("dynfn-params-close-early", "__reached = true; var r; try { Function('a) { return 1; }; (function (b', 'return 2;'); r = 'ok'; } catch (e) { r = e.name; } r");
tt("dynfn-params-open-comment", "__reached = true; var r; try { Function('/*', '*/ return 3;'); r = 'ok'; } catch (e) { r = e.name; } r");
tt("dynfn-body-html-comment", "__reached = true; Function('<!-- note\\nreturn 4;')()");
tt("dynfn-generator-constructor", "__reached = true; Object.getPrototypeOf(function* () {}).constructor('a', 'yield a + 1;')(4).next().value");
tt("dynfn-strict-body-duplicate", "__reached = true; var r; try { Function('a', 'a', '\"use strict\";'); r = 'ok'; } catch (e) { r = e.name; } r");
tt("dynfn-default-parameter", "__reached = true; Function('a = 2', 'return a;')()");
tt("dynfn-global-scope", "__reached = true; function f() { var local = 1; return Function('return typeof local;')(); } f()");
tt("blockargs-function-before-after", "__reached = true; function f() { var before = typeof arguments; { function arguments() {} } return before + '|' + typeof arguments; } f()");
tt("blockargs-function-copy-out-call", "__reached = true; function f() { { function arguments() { return 'copied'; } } return arguments(); } f()");
tt("blockargs-function-non-simple", "__reached = true; function f(a = 1) { var before = typeof arguments; { function arguments() {} } return before + '|' + typeof arguments; } f()");
tt("blockargs-arrow-non-simple-after", "__reached = true; function outer() { var g = (a = 1) => { { function arguments() { return 'fn'; } } return typeof arguments + '|' + arguments(); }; return g(); } outer()");
tt("blockargs-arrow-simple-after", "__reached = true; function outer() { var g = (a) => { { function arguments() { return 'fn'; } } return typeof arguments + '|' + arguments(); }; return g(1); } outer()");
tt("blockargs-parameter-named-arguments", "__reached = true; function f(arguments) { { function arguments() {} } return typeof arguments; } f(3)");
tt("blockargs-non-simple-parameter-named-arguments", "__reached = true; function f(arguments = 2) { { function arguments() {} } return typeof arguments; } f()");
tt("blockargs-let-blocks-copy-out", "__reached = true; function f() { let arguments = 1; { function arguments() {} } return typeof arguments; } f()");
tt("blockargs-method", "__reached = true; ({ m() { var before = typeof arguments; { function arguments() {} } return before + '|' + typeof arguments; } }).m()");
tt("rs2-function-block-arguments-eval", "__reached = true; function f() { { function arguments() {} } return typeof arguments + '|' + eval('typeof arguments'); } f()");
tt("rs2-strict-arrow-eval-var", "__reached = true; function f() { 'use strict'; var g = () => { eval('var z = 1'); return typeof z; }; return g(); } f()");
tt("rs2-arrow-param-eval-arguments", "__reached = true; var f = (p = eval(\"var arguments = 'param'\"), q = () => arguments) => arguments; f() + '|' + typeof globalThis.arguments");
tt("rs2-with-direct-eval", "__reached = true; var o = { x: 'o' }; function f() { var x = 'f'; with (o) { return eval('x'); } } f()");
tt("rs1-function-ctor-params-static", "__reached = true; var h = new Function('a', 'undefined', 'return a + \":\" + typeof undefined;'); h(1, 2)");
tt("rs2-with-closure-reads-with-object", "__reached = true; function m(x) { with ({ x: 9000 }) return function (y) { return x + y; }; } m(3)(10)");
tt("rs1-eval-own-var-nested-reader", "__reached = true; var e = 'outer'; function g() { var e = 'e'; eval(''); return (function () { return e; })(); } g()");
if (!__host) throw new Error('OUT<<' + __lines.join('\n') + '>>OUT');
