// Reader scratch (RB-14, angle code-sites): the oracle's answers for the gated snippets nearest FF4, each run as a
// Script with a print() that collects lines; compared by hand with b1/c3b-r/d/snippets/*.out.txt.
'use strict';
const fs = require('fs');
const vm = require('vm');
const dir = process.argv[2];
const names = process.argv.slice(3);
for (const name of names) {
  const lines = [];
  const sandbox = { print: (s) => lines.push(String(s)) };
  try { vm.runInNewContext(fs.readFileSync(dir + '/' + name + '.js', 'utf8'), sandbox); } catch (e) { lines.push('throws ' + (e && e.name)); }
  for (const line of lines) console.log(name + '\t' + line);
}
