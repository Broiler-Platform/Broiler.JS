// RB-2b, paper only: node v22's answer for each 3a snippet, each in its own process, as a Script in the main context,
// with print bound to write one line (Broiler.JS's shell has print). Microtasks and timers are drained before exit.
// Run: node run-node.js <snippet-dir>   (prints "<name>\t<output, lines joined by \\n>")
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
