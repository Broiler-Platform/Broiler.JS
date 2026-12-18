// RB-20 reader tests-and-moves, paper only: node's answer for each snippet, each in its own process, as a Script in the
// main context, print bound to one line (rb17 read-tests-and-moves/run-node.js's form). Output: one line per snippet,
// "<name>\t<lines joined by \n>". An uncaught error prints "UNCAUGHT <name>: <message>".
// Run: node run-node.js <snippet-dir>
'use strict';
const { execFileSync } = require('child_process');
const fs = require('fs');
const path = require('path');
const dir = process.argv[2];
const child = "globalThis.print = (s) => process.stdout.write(String(s) + '\\n');" +
  "const __snippetSource = require('fs').readFileSync(process.argv[1], 'utf8');" +
  "try { require('vm').runInThisContext(__snippetSource, { filename: process.argv[1] }); }" +
  "catch (e) { process.stdout.write('UNCAUGHT ' + (e && e.name) + ': ' + (e && e.message) + '\\n'); }";
for (const f of fs.readdirSync(dir).filter((n) => n.endsWith('.js')).sort()) {
  let out;
  try { out = execFileSync(process.execPath, ['--stack-size=984', '-e', child, path.join(dir, f)], { encoding: 'utf8', timeout: 20000 }); }
  catch (e) { out = 'PROCESS ' + (e.status === null ? e.signal : 'exit ' + e.status) + ' ' + String(e.stdout || ''); }
  console.log(f.replace(/\.js$/, '') + '\t' + out.replace(/\n$/, '').split('\n').join('\\n'));
}
