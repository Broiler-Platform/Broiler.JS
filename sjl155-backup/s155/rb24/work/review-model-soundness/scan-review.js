// RB-24 model-soundness reviewer, paper only: two shapes design-3f.md's scanner has no class for.
//   FORCONST  a C-style `for (const x = <anonymous definition>; ...)` head (o3e: ForLoopPreparation renames the
//             declarator to a temporary, so the JSVariable store and the class hint read the temporary's name)
//   STATICNAME an anonymous class with a static element keyed `name` at any named-evaluation site
//   NAMEREAD  the text holds `.name` or a quoted 'name'
// Run (cwd rb24/work): node --expose-internals review-model-soundness/scan-review.js <mode> <args...>
'use strict';
const fs = require('fs');
const path = require('path');
const acorn = require('internal/deps/acorn/acorn/dist/acorn');
const parse = (code, module) => { try { return acorn.parse(code, { ecmaVersion: 'latest', sourceType: module ? 'module' : 'script', allowHashBang: true, preserveParens: true }); } catch (e) { return null; } };
const unparen = (n) => { while (n && n.type === 'ParenthesizedExpression') n = n.expression; return n; };
const isAnonDef = (e) => { const n = unparen(e); if (!n) return false; if (n.type === 'ArrowFunctionExpression') return true; if (n.type === 'FunctionExpression' || n.type === 'ClassExpression') return !n.id; return false; };
const staticName = (e) => { const n = unparen(e); return n && n.type === 'ClassExpression' && !n.id && n.body.body.some((m) => m.static && !m.computed && m.key && (m.key.name === 'name' || m.key.value === 'name')); };
function walk(n, f) { if (!n || typeof n.type !== 'string') return; f(n); for (const k of Object.keys(n)) { const v = n[k]; if (Array.isArray(v)) v.forEach((c) => walk(c, f)); else if (v && typeof v.type === 'string') walk(v, f); } }
const out = [];
const counts = {};
function one(label, code, module) {
  const t = parse(code, module);
  counts.inputs = (counts.inputs || 0) + 1;
  if (!t) { counts.unparsed = (counts.unparsed || 0) + 1; return; }
  const nameRead = /\.name\b|['"]name['"]/.test(code);
  walk(t, (n) => {
    if (n.type === 'ForStatement' && n.init && n.init.type === 'VariableDeclaration' && n.init.kind === 'const') {
      for (const d of n.init.declarations) if (d.id.type === 'Identifier' && isAnonDef(d.init)) { out.push(label + '\tFORCONST\t' + d.start + '\t' + (nameRead ? 'NAMEREAD' : '')); counts.FORCONST = (counts.FORCONST || 0) + 1; }
    }
    // FORHEAD: a let/const C-style head's test or update assigns an anonymous definition to a head name (o3e renames
    // the head's names there to temporaries unless the expression holds a function, ClosureDetector).
    if (n.type === 'ForStatement' && n.init && n.init.type === 'VariableDeclaration' && (n.init.kind === 'let' || n.init.kind === 'const')) {
      const names = new Set(n.init.declarations.filter((d) => d.id.type === 'Identifier').map((d) => d.id.name));
      for (const part of [n.test, n.update]) walk(part, (m) => {
        if (m.type === 'AssignmentExpression' && m.left.type === 'Identifier' && names.has(m.left.name) && isAnonDef(m.right)) { out.push(label + '\tFORHEAD\t' + m.start + '\t' + m.operator + (nameRead ? ' NAMEREAD' : '')); counts.FORHEAD = (counts.FORHEAD || 0) + 1; }
      });
    }
    const sites = [];
    if (n.type === 'VariableDeclarator') sites.push(n.init);
    if (n.type === 'AssignmentExpression') sites.push(n.right);
    if (n.type === 'Property' || n.type === 'PropertyDefinition') sites.push(n.value);
    if (n.type === 'AssignmentPattern') sites.push(n.right);
    if (n.type === 'ExportDefaultDeclaration') sites.push(n.declaration);
    for (const s of sites) if (staticName(s)) { out.push(label + '\tSTATICNAME\t' + n.start + '\t' + n.type + (n.operator ? n.operator : '') + (nameRead ? ' NAMEREAD' : '')); counts.STATICNAME = (counts.STATICNAME || 0) + 1; }
  });
}
const [mode, ...args] = process.argv.slice(2);
if (mode === 't262') {
  const [root, list] = args;
  for (const rel of fs.readFileSync(list, 'utf8').split('\n').filter(Boolean)) {
    const text = fs.readFileSync(path.join(root, rel), 'utf8');
    const flags = (/flags:\s*\[([^\]]*)\]/.exec(text) || [, ''])[1];
    const code = /onlyStrict/.test(flags) && !/raw/.test(flags) ? '"use strict";\n' + text : text;
    one(rel, code, /module/.test(flags));
  }
} else {
  for (const f of args) {
    const text = fs.readFileSync(f, 'utf8');
    if (mode === 'files') one(path.basename(f), text, false);
    else if (mode === 'probes') {
      const t = parse(text, false); if (!t) continue;
      for (const st of t.body) { const e = st.type === 'ExpressionStatement' ? st.expression : null; if (e && e.type === 'CallExpression' && e.callee.name === 'tt' && e.arguments.length >= 2) one(path.basename(f) + '|' + e.arguments[0].value, e.arguments[1].value, false); }
    } else if (mode === 'vectors') {
      let id = null;
      for (const l of text.split('\n')) { if (l.startsWith('id: ')) id = l.slice(4); else if (l.startsWith('script: ')) one(path.basename(f) + '|' + id, l.slice(8), false); }
    }
  }
}
console.log(JSON.stringify(counts));
for (const l of out) console.log(l);
