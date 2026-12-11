// SJL-15.5 B-1 redo, snippet for commits 1 and 2 (written 2026-12-11, stage RB-1b, paper; answer 94a): the direct-eval
// map's offset key (design-1-1c.md 3.3 and section 10 risk 3). Each direct eval below must find its entry in the
// caller's map by the offset of its eval Identifier; a miss throws an internal error (a key fault shows as a crash).
// Run as a Script by `--script-host`; one line per row, "<id> => <value>", an exception as its constructor's name.
function row(id, fn) {
  var r;
  try { r = String(fn()); } catch (e) { r = 'THROWS ' + ((e && e.constructor && e.constructor.name) || typeof e); }
  print(id + ' => ' + r);
}
row('key-plain', function () { var v = 'local'; return eval('v'); });
row('key-paren', function () { var v = 'local'; return (eval)('v'); });
row('key-paren-twice', function () { var v = 'local'; return ((eval))('v'); });
row('key-two-on-one-line', function () { var v = 1; return eval('v') + eval('v + 1'); });
row('key-in-eval-code', function () { var v = 'outer'; return eval("var w = 'inner'; eval('v + w')"); });
row('key-in-eval-code-paren', function () { var v = 'outer'; return eval("var w = 'inner'; (eval)('w + v')"); });
row('key-template-source', function () { var v = 3; return eval(`v * ${2}`); });
row('key-in-arrow', function () { var v = 'arrow'; return (() => eval('v'))(); });
row('key-in-method', function () { var o = { m() { var v = 'method'; return eval('v'); } }; return o.m(); });
row('key-in-field', function () { class C { v = 'field'; f = eval('this.v'); } return new C().f; });
row('key-in-static-block', function () { var got; class C { static { var v = 'static'; got = eval('v'); } } return got; });
row('key-in-computed-key', function () { var v = 'key'; var o = { [eval('v')]: 1 }; return Object.keys(o)[0]; });
row('key-in-default-parameter', function () { function f(b, a = eval('b')) { return a; } return f(7); });
row('key-in-catch', function () { try { throw 'caught'; } catch (x) { return eval('x'); } });
row('key-in-strict-function', function () { 'use strict'; var v = 'strict'; return eval('v'); });
row('key-in-generator', function () { function* g() { var v = 'gen'; yield eval('v'); } return g().next().value; });
row('key-comma-is-indirect', function () { var v = 'local'; return (0, eval)('typeof v'); });
row('key-member-is-indirect', function () { var v = 'local'; return globalThis.eval('typeof v'); });
row('key-optional-is-indirect', function () { var v = 'local'; return eval?.('typeof v'); });
row('key-in-heritage', function () { var B = class { static t() { return 'heritage'; } }; class C extends eval('B') {} return C.t(); });
