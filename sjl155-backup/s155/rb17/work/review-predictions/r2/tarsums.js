'use strict';
// Reviewer: hash every regular file of the pinned tar in memory and compare with the design's work/bulk-sums.sha256.
const fs = require('fs'), zlib = require('zlib'), crypto = require('crypto');
const [tarPath, sums] = process.argv.slice(2);
const buf = zlib.gunzipSync(fs.readFileSync(tarPath)); const m = new Map(); let off = 0, ln = null;
while (off + 512 <= buf.length) { const h = buf.subarray(off, off + 512); if (h.every((b) => b === 0)) break; const s = (a, b) => h.subarray(a, b).toString('utf8').replace(/\0.*$/s, ''); let name = s(0, 100); const pre = s(345, 500); if (pre) name = pre + '/' + name; const size = parseInt(s(124, 136).trim() || '0', 8); const t = String.fromCharCode(h[156] || 48); const d = buf.subarray(off + 512, off + 512 + size); off += 512 + Math.ceil(size / 512) * 512; if (t === 'x' || t === 'g') { const mm = /\d+ path=([^\n]*)\n/.exec(d.toString('utf8')); if (mm) ln = mm[1]; continue; } if (t === 'L') { ln = d.toString('utf8').replace(/\0.*$/s, ''); continue; } if (ln) { name = ln; ln = null; } if (t === '0' || t === '\0') m.set(name, crypto.createHash('sha256').update(d).digest('hex')); }
let n = 0, eq = 0, miss = 0, ne = 0;
for (const l of fs.readFileSync(sums, 'utf8').split('\n')) { if (!l) continue; const sha = l.slice(0, 64); const p = l.slice(66); const i = p.indexOf('test262-ccaac100'); const rel = i >= 0 ? p.slice(i) : p; n++; const h = m.get(rel); if (h === undefined) miss++; else if (h === sha) eq++; else ne++; }
console.log(JSON.stringify({ tarFiles: m.size, sumLines: n, equal: eq, missingInTar: miss, differ: ne }));
