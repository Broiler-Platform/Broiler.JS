// RB-24 predictions reviewer, paper only: node's answers for NE1 forms design-3f does not name (the oracle only; the
// o3e/3f columns are the reviewer's inference from code at o3e, not runs).
'use strict';
const vm = require('vm');
const F = [
  ['R01 scalar var fn', 'script', '(function () { var f = function () {}; return f.name; })()'],
  ['R02 scalar var arrow', 'script', '(function () { var g = () => 1; return g.name; })()'],
  ['R03 scalar ??=', 'script', '(function () { var a; a ??= function () {}; return a.name; })()'],
  ['R04 scalar ||= param', 'script', '(function (b) { b ||= () => 1; return b.name; })(0)'],
  ['R05 captured var fn (JSVariable)', 'script', '(function () { var f = function () {}; return (function () { return f.name; })(); })()'],
  ['R06 scalar = (explicit at o3e)', 'script', '(function () { var e; e = function () {}; return e.name; })()'],
  ['R07 direct eval in function, var', 'script', "(function () { eval('var f = function () {}'); return f.name; })()"],
  ['R08 direct eval in function, ??=', 'script', "(function () { var a; eval('a ??= function () {}'); return a.name; })()"],
  ['R09 strict indirect eval var', 'script', "(0, eval)('\"use strict\"; var f = function () {}; f.name')"],
];
for (const [id, mode, src] of F) {
  let out;
  try { out = JSON.stringify(vm.runInContext(src, vm.createContext({}))); } catch (e) { out = 'THROWS ' + e.name; }
  console.log(id + '\t' + out + '\t' + src);
}
