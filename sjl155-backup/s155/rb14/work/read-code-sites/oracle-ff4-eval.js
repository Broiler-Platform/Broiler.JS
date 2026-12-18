// Reader scratch (RB-14, angle code-sites): oracle answers for FF4 shapes that meet 3a's eval-shadow boundary.
'use strict';
const vm = require('vm');
const cases = [
  ['FF4E-body-eval-param-closure', 'var x = "outer"; function f(g = () => x) { eval("var x = \'inner\'"); return g() + "," + x; } f()'],
  ['FF4E-arrow-body-eval-param-closure', 'var x = "outer"; var f = (g = () => x) => { eval("var x = \'inner\'"); return g() + "," + x; }; f()'],
  ['FF4E-param-eval', 'var x = "outer"; function f(a = eval("var x = \'param\'"), g = () => x) { var x = "body"; return g() + "," + x; } f()'],
  ['FF4E-param-eval-noinner', 'var x = "outer"; function f(a = eval("var x = \'param\'"), g = () => x) { return g() + "," + x; } f()'],
  ['FF4E-simple-body-eval', 'var x = "outer"; function f(a) { var g = () => x; eval("var x = \'inner\'"); return g() + "," + x; } f()'],
  ['FF4E-arguments-copy', 'function f(a, g = () => arguments) { var arguments; return (g() === arguments) + "," + typeof arguments; } f(1)'],
  ['FF4E-arguments-write', 'function f(a, g = () => arguments) { var arguments = 5; return typeof g() + "," + arguments; } f(1)'],
  ['FF4E-pattern-noexpr-arguments', 'function f([a]) { var arguments; return typeof arguments; } f([1])'],
];
for (const [id, src] of cases) {
  let out;
  try { out = String(vm.runInNewContext(src, {})); } catch (e) { out = 'throws ' + (e && e.name); }
  console.log(id + '\t' + out);
}
