// Reader scratch (RB-14, angle code-sites): oracle answers for shapes the code-site read names.
// Each source runs as a Script through vm.runInNewContext; the answer is String(completion) or the error's name.
'use strict';
const vm = require('vm');
const cases = [
  ['FF1-paren-fn', 'function f(){ ("use strict"); return this === undefined; } f()'],
  ['FF1-paren-then-directive-fn', 'function f(){ ("a"); "use strict"; return this === undefined; } f()'],
  ['FF1-directive-fn', 'function f(){ "a"; "use strict"; return this === undefined; } f()'],
  ['FF1-paren-program', '("use strict"); (function(){ return this === undefined; })()'],
  ['FF1-paren-eval', 'eval(\'("use strict"); var pe = 1;\'); typeof pe'],
  ['FF1-paren-assign', 'function f(){ ("use strict"); undeclared_x = 1; return typeof undeclared_x; } f()'],
  ['FF4-V010', 'function f(a, b = function () { return a; }) { var a = 2; return a + "," + b(); } f(1)'],
  ['FF4-nondefault-var', 'var x = "outer"; function f(a = 0, g = () => x) { var x = "inner"; return g(); } f()'],
  ['FF4-pattern-noexpr', 'function f([a]) { var a = 2; return a; } f([1])'],
  ['FF4-arrow', '((a, b = () => a) => { var a = 2; return a + "," + b(); })(1)'],
  ['FF4-var-noinit', 'function f(a, b = () => a) { var a; return a + "," + b(); } f(1)'],
  ['FF4-fn-decl', 'function f(a, b = () => a) { function a(){} return typeof a + "," + typeof b(); } f(1)'],
  ['FF4-arguments-var', 'function f(a, b = () => arguments) { var arguments = 5; return typeof b() + "," + arguments; } f(1)'],
  ['FF4-strict', '"use strict"; function f(a, b = () => a) { var a = 2; return a + "," + b(); } f(1)'],
];
for (const [id, src] of cases) {
  let out;
  try { out = String(vm.runInNewContext(src, {})); } catch (e) { out = 'throws ' + (e && e.name); }
  console.log(id + '\t' + out);
}
