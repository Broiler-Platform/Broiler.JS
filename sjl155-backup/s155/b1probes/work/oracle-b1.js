// Edition oracle for the SJL-15.5 B-1 redo's new probes and snippets (node v22; RB-1b, 2026-12-11).
// Usage: node oracle-b1.js <program file>
// Runs the file as one Script in this process's own context (vm.runInThisContext), with a global print() so that the
// bundle's prelude.js takes its shell branch (__host true), exactly as Broiler.JS's `--script-host` runs it: one
// process per program, as run_probes.sh runs one shell process per probe line. Prints what the program prints.
'use strict';
const vm = require('vm');
const fs = require('fs');
globalThis.print = function (s) { process.stdout.write(String(s) + '\n'); };
const file = process.argv[2];
const src = fs.readFileSync(file, 'utf8');
try {
  vm.runInThisContext(src, { filename: 'one.js' });
} catch (e) {
  process.stdout.write('# uncaught ' + ((e && e.constructor && e.constructor.name) || typeof e) + '\n');
  process.exitCode = 1;
}
