// RB-24 reader: runs a step-d probe program (prelude + probes, as filed) under node with a print host.
// Usage: node run-bundle.js <program.js>
'use strict';
const fs = require('fs');
const vm = require('vm');
globalThis.print = (s) => process.stdout.write(String(s) + '\n');
vm.runInThisContext(fs.readFileSync(process.argv[2], 'utf8'), { filename: 'program.js' });
