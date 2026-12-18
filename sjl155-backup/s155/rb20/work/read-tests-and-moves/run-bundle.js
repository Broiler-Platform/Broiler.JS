// RB-20 reader tests-and-moves, paper only: node's answers for a tt-probe program, one process per probe line, as the
// bundle's transcript runs them ("once per probe line": prelude + one tt line), print bound to one line.
// Run: node run-bundle.js <program.js>
'use strict';
const { execFileSync } = require('child_process');
const fs = require('fs');
const lines = fs.readFileSync(process.argv[2], 'utf8').split('\n');
const first = lines.findIndex((l) => l.startsWith('tt('));
const prelude = lines.slice(0, first).join('\n');
const child = "globalThis.print = (s) => process.stdout.write(String(s) + '\\n');" +
  "require('vm').runInThisContext(process.argv[1], { filename: 'one.js' });";
for (const l of lines.slice(first)) {
  if (!l.startsWith('tt(')) continue;
  let out;
  try { out = execFileSync(process.execPath, ['-e', child, prelude + '\n' + l + '\n'], { encoding: 'utf8', timeout: 20000 }); }
  catch (e) { out = 'PROCESS ' + (e.status === null ? e.signal : 'exit ' + e.status) + ' ' + String(e.stdout || ''); }
  process.stdout.write(out);
}
