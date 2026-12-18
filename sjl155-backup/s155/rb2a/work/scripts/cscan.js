// RB-2a: parse-corpus reach of commit 2's deleted duplicate-parameter check (paper only).
// Run: node --expose-internals cscan.js <manifest> <corpus-parse-dir> <test262-root-dir> <out.tsv>
// For every manifest row with a sloppy variant, finds a generator / async / async-generator function
// (not an arrow, not a method) with a simple parameter list binding one name twice, in sloppy code.
'use strict';
const fs = require('fs');
const path = require('path');
const acorn = require('internal/deps/acorn/acorn/dist/acorn');
const [manifest, corpusDir, t262Root, outFile] = process.argv.slice(2);
const rows = fs.readFileSync(manifest, 'utf8').split('\n').filter((l) => l && !l.startsWith('#'));
const head = rows.shift().split('\t');
const out = [];
let scanned = 0, unparsed = 0;
for (const line of rows) {
  const f = line.split('\t');
  const r = Object.fromEntries(head.map((h, i) => [h, f[i]]));
  if (!r.variants || !r.variants.split(',').includes('sloppy') || r.goal !== 'script') continue;
  const file = r.origin === 'test262' ? path.join(t262Root, r.path) : path.join(corpusDir, r.path);
  let src;
  try { src = fs.readFileSync(file, 'utf8'); } catch (e) { continue; }
  scanned++;
  let ast;
  try { ast = acorn.parse(src, { ecmaVersion: 'latest', sourceType: 'script', allowHashBang: true, allowReturnOutsideFunction: false }); }
  catch (e) {
    // acorn refuses sloppy duplicate parameters nowhere, but refuses other early errors; retry with a loose tokenizer-based check
    unparsed++;
    if (/(function\s*\*|async\s+function)\s*[\w$]*\s*\(\s*([\w$]+)\s*,\s*\2\s*[,)]/.test(src)) out.push([r.id, r.origin, r.path, 'regex-only (file refused by acorn)'].join('\t'));
    continue;
  }
  const hits = [];
  const rec = (n, strict) => {
    if (!n || typeof n.type !== 'string') return;
    let s = strict;
    if (n.type === 'ClassDeclaration' || n.type === 'ClassExpression') s = true;
    if (n.type === 'Program' && n.body[0] && n.body[0].directive === 'use strict') s = true;
    if (n.type === 'FunctionDeclaration' || n.type === 'FunctionExpression') {
      if (n.body.body[0] && n.body.body[0].directive === 'use strict') s = true;
      if ((n.generator || n.async) && n.params.every((p) => p.type === 'Identifier')) {
        const names = n.params.map((p) => p.name);
        if (new Set(names).size !== names.length && !s) hits.push((n.async ? 'async ' : '') + (n.generator ? 'gen' : 'fn') + '(' + names.join(',') + ')');
      }
    }
    for (const k of Object.keys(n)) { const v = n[k]; if (Array.isArray(v)) v.forEach((x) => rec(x, s)); else if (v && typeof v.type === 'string') rec(v, s); }
  };
  rec(ast, false);
  if (hits.length) out.push([r.id, r.origin, r.path, hits.join(' ')].join('\t'));
}
fs.writeFileSync(outFile, out.join('\n') + '\n');
console.log(JSON.stringify({ sloppyScriptRowsScanned: scanned, refusedByAcorn: unparsed, hits: out.length }));
console.log(out.join('\n'));
