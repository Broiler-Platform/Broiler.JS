// verifier's own host (independent of oracle-b1.js): one Script in this context, global print, like --script-host
'use strict';
const vm = require('vm'), fs = require('fs');
globalThis.print = (s) => { process.stdout.write(String(s) + '\n'); };
try { vm.runInThisContext(fs.readFileSync(process.argv[2], 'utf8'), { filename: 'one.js' }); }
catch (e) { process.stdout.write('# uncaught ' + ((e && e.constructor && e.constructor.name) || typeof e) + '\n'); process.exitCode = 1; }
