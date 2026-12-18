// Edition oracle (node v22) for the small snippets the RB-2a designs cite.
const vm = require('vm');
function run(label, src) {
  let r;
  try { r = vm.runInNewContext(src); r = typeof r === 'function' ? 'function' : JSON.stringify(r); }
  catch (e) { r = 'THROWS ' + e.constructor.name + ': ' + e.message; }
  console.log(label + '\t' + r);
}
run('48d-old', "var proto = { set x(v) { this.got = v; } };\nvar o = { __proto__: proto, run: function () { for (var i = 0; i <= 9; i++) super.x = i; return this.got; } };\no.run();");
run('48d-new', "var proto = { set x(v) { this.got = v; } };\nvar o = { __proto__: proto, run() { for (var i = 0; i <= 9; i++) super.x = i; return this.got; } };\no.run();");
run('50a-gen-sloppy', "function* g(a, a) {} typeof g");
run('50a-async-sloppy', "async function f(a, a) {} typeof f");
run('50a-gen-strict', "'use strict'; function* g(a, a) {}");
run('50a-async-strict', "'use strict'; async function f(a, a) {}");
run('V046-indirect', "var __reached; (0, eval)(\"__reached = true; let x; eval('var x;')\")");
run('V046-reached', "var __reached = false; try { (0, eval)(\"__reached = true; let x; eval('var x;')\") } catch (e) {} __reached");
run('V047', "var __reached; (0, eval)(\"__reached = true; function f() { let x; { eval('var x;'); } } f()\")");
run('V046-nested-indirect-ok', "(0, eval)(\"let y; (0, eval)('var y;')\"); typeof y");
run('ee0097', "function* g(a, a) { yield a; } g(1, 2).next().value");
run('ee0111', "async function* g(a, a) {} typeof g");
run('ee0147', "async function f(a, a) {} typeof f");
run('J000916', "executed = true; super();");
run('J001961', "(() => super())();");
