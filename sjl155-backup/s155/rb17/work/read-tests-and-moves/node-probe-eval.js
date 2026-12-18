// RB-17 reader: node v22's completion value of selected tt(id, source) probes, each in a fresh context by vm (Script).
'use strict';
const fs = require('fs'); const vm = require('vm');
const [file, ...ids] = process.argv.slice(2);
const want = new Set(ids);
const re = /^tt\("([^"]+)", (".*")\);$/;
for (const l of fs.readFileSync(file, 'utf8').split('\n')) {
  const m = re.exec(l); if (!m || !want.has(m[1])) continue;
  const src = JSON.parse(m[2]);
  let out;
  try { const v = vm.runInNewContext(src, { __reached: false }); out = typeof v === 'string' ? JSON.stringify(v) : String(v); }
  catch (e) { out = 'THROWS ' + (e && e.name) + ': ' + (e && e.message); }
  console.log(m[1] + '\t' + out);
}
