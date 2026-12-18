// RB-20 reader, paper only: (~) inputs where a for/for-in/for-of loop with a let/const head has a block body that directly
// declares a plain function in sloppy code: the shape where ForLoopPreparation copies the body's AnnexBFunctionNames
// onto its rebuilt per-iteration block (o3d L1097-1098), which step b's canonical dump of the prepared tree reads.
// Run: node --expose-internals scan-forbfn.js <suite-root> <manifest> <jv-root>
'use strict';
const fs = require('fs'); const path = require('path');
const acorn = require('internal/deps/acorn/acorn/dist/acorn');
const [root, manifest, jv] = process.argv.slice(2);
const isFn = (n) => n && /Function/.test(n.type);
function strictOf(body) { for (const s of body) { if (s.type !== 'ExpressionStatement' || !s.directive) break; if (s.directive === 'use strict') return true; } return false; }
let n = 0, hit = 0; const ids = [];
for (const l of fs.readFileSync(manifest, 'utf8').split('\n')) {
  if (!l || l[0] === '#' || l.startsWith('id\t')) continue;
  const [id, origin, rel, , goal, , negative] = l.split('\t');
  if (goal !== 'script' || (negative && negative !== '-')) continue;
  let t; try { t = acorn.parse(fs.readFileSync(path.join(origin === 'test262' ? root : jv, rel), 'utf8'), { ecmaVersion: 'latest', allowHashBang: true }); } catch (e) { continue; }
  n++;
  let found = false;
  const visit = (x, strict) => {
    if (!x || found || typeof x.type !== 'string') return;
    if (x.type === 'Program' || (isFn(x) && x.body.type === 'BlockStatement')) strict = strict || strictOf(x.type === 'Program' ? x.body : x.body.body);
    if (/^Class/.test(x.type)) strict = true;
    if (!strict && /^For/.test(x.type)) {
      const h = x.type === 'ForStatement' ? x.init : x.left;
      if (h && h.type === 'VariableDeclaration' && h.kind !== 'var' && x.body.type === 'BlockStatement' && x.body.body.some((s) => s.type === 'FunctionDeclaration' && !s.async && !s.generator)) { found = true; return; }
    }
    for (const k of Object.keys(x)) { const v = x[k]; if (Array.isArray(v)) v.forEach((c) => c && visit(c, strict)); else if (v && typeof v.type === 'string') visit(v, strict); }
  };
  visit(t, false);
  if (found) { hit++; ids.push(id); }
}
console.log(JSON.stringify({ scripts_parsed: n, inputs_with_shape: hit, ids: ids.slice(0, 40) }));
