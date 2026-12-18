// Runs one snippet as a classic Script in this realm (vm.runInThisContext), with print() writing one line.
'use strict';
const fs = require('fs'), vm = require('vm');
globalThis.print = (...a) => process.stdout.write(a.map(String).join(' ') + '\n');
const f = process.argv[2];
try { vm.runInThisContext(fs.readFileSync(f, 'utf8'), { filename: f }); }
catch (e) { process.stdout.write('UNCAUGHT ' + (e && e.name) + ': ' + (e && e.message) + '\n'); }
