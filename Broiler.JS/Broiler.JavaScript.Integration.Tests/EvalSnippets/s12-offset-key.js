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
/* =>
key-plain => local|key-paren => local|key-paren-twice => local|key-two-on-one-line => 3|key-in-eval-code => outerinner|key-in-eval-code-paren => innerouter|key-template-source => 6|key-in-arrow => arrow|key-in-method => method|key-in-field => field|key-in-static-block => static|key-in-computed-key => key|key-in-default-parameter => 7|key-in-catch => caught|key-in-strict-function => strict|key-in-generator => gen|key-comma-is-indirect => undefined|key-member-is-indirect => undefined|key-optional-is-indirect => undefined|key-in-heritage => heritage
*/
