// RB-2c, paper only: which of RB-2b's 3a snippets and RB-1b's snippets-1-2 hold a shape 3b's mechanisms reach:
// an Identifier `undefined` or a non-callee `eval` reference, a `with` statement holding a direct eval, a Script-level
// block function (a Script alias candidate), a Function constructor with parameters.
'use strict';
const fs = require('fs'), path = require('path');
const acorn = require('internal/deps/acorn/acorn/dist/acorn');
for (const dir of process.argv.slice(2)) for (const f of fs.readdirSync(dir).filter((n) => n.endsWith('.js')).sort()) {
  const src = fs.readFileSync(path.join(dir, f), 'utf8');
  let t; try { t = acorn.parse(src, { ecmaVersion: 'latest', sourceType: 'script' }); } catch (e) { console.log(f, 'REFUSED'); continue; }
  const hits = new Set();
  (function w(n, parent, key, inWith, depth) {
    if (!n || typeof n.type !== 'string') return;
    if (n.type === 'Identifier' && !(parent && parent.type === 'MemberExpression' && key === 'property' && !parent.computed) && !(parent && parent.type === 'Property' && key === 'key' && !parent.computed)) {
      if (n.name === 'undefined') hits.add('undefined-ref');
      if (n.name === 'eval' && !(parent && parent.type === 'CallExpression' && key === 'callee')) hits.add('eval-nonCallee');
    }
    if (n.type === 'CallExpression' && n.callee.type === 'Identifier' && n.callee.name === 'eval' && inWith) hits.add('eval-under-with');
    if ((n.type === 'NewExpression' || n.type === 'CallExpression') && n.callee.type === 'Identifier' && n.callee.name === 'Function' && n.arguments.length >= 2) hits.add('Function-params');
    if (n.type === 'FunctionDeclaration' && depth === 0 && parent && parent.type !== 'Program') hits.add('script-block-function');
    const fn = /Function/.test(n.type) && n.type !== 'FunctionDeclaration' || n.type === 'FunctionDeclaration';
    for (const k of Object.keys(n)) { if (k === 'type' || k === 'start' || k === 'end') continue; const v = n[k];
      const nd = depth + ((/Function/.test(n.type)) ? 1 : 0);
      const nw = inWith || n.type === 'WithStatement' && k === 'body';
      if (Array.isArray(v)) v.forEach((x) => w(x, n, k, nw, nd)); else if (v && typeof v.type === 'string') w(v, n, k, nw, nd); }
  })(t, null, null, false, 0);
  if (hits.size) console.log(f + '\t' + [...hits].join(','));
}
