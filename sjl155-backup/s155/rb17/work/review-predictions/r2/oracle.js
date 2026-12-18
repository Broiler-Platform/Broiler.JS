'use strict';
// Reviewer's independent node oracle: each snippet in a fresh process, run as a classic Script via vm.Script in the main context.
const { spawnSync } = require('child_process');
const fs = require('fs'), path = require('path');
const dir = process.argv[2];
const child = [
  "globalThis.print = function (s) { process.stdout.write(String(s) + '\\n'); };",
  "const src = require('fs').readFileSync(process.argv[1], 'utf8');",
  "try { new (require('vm').Script)(src, { filename: process.argv[1] }).runInThisContext(); }",
  "catch (e) { process.stdout.write('UNCAUGHT ' + (e && e.name) + ': ' + (e && e.message) + '\\n'); }"
].join('\n');
for (const f of fs.readdirSync(dir).filter(n => n.endsWith('.js')).sort()) {
  const r = spawnSync(process.execPath, ['-e', child, path.join(dir, f)], { encoding: 'utf8', timeout: 20000 });
  const out = (r.status === 0 ? '' : 'STATUS ' + r.status + ' ') + String(r.stdout).replace(/\n$/, '').split('\n').join('\\n');
  console.log(f.replace(/\.js$/, '') + '\t' + out);
}
