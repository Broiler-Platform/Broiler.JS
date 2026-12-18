// RB-24 predictions reviewer, paper only: a superset scan for named-evaluation sites whose binding o3e may hold in a
// scalar-replaced JSValue local (CreateFunction TryPlanScalarReplacement; VisitBlock useScalarLocal), where no JSVariable
// setter runs. Classes: SC_VAR (a var declarator `x = <anonymous definition>` in a non-async, non-generator function
// with no eval/with/debugger in its subtree, x not mentioned by any nested function, not arguments/eval), SC_LOG (a
// logical assignment of an anonymous definition to an unparenthesised identifier that is such a var or a parameter of
// that function). NAMEREAD as the designer's (~). Approximate (~): block-level let shadowing and parameter scalar
// conditions are not modelled (a superset).
// Run (cwd rb24/work/review-predictions): node --expose-internals scalarscan.js <out-prefix> <kind>=<path> ...
//   kind t262list=<root>::<list>  vectors=<file>  files=<file>  probes=<file>
'use strict';
const fs = require('fs');
const path = require('path');
const acorn = require('internal/deps/acorn/acorn/dist/acorn');
const parse = (code, module) => { try { return acorn.parse(code, { ecmaVersion: 'latest', sourceType: module ? 'module' : 'script', allowHashBang: true, preserveParens: true }); } catch (e) { return null; } };
const unparen = (n) => { while (n && n.type === 'ParenthesizedExpression') n = n.expression; return n; };
const isAnonDef = (e) => { const n = unparen(e); if (!n) return false; if (n.type === 'ArrowFunctionExpression') return true; if (n.type === 'FunctionExpression' || n.type === 'ClassExpression') return !n.id; return false; };
const isFn = (n) => n && (n.type === 'FunctionDeclaration' || n.type === 'FunctionExpression' || n.type === 'ArrowFunctionExpression');
const LOGICAL = new Set(['&&=', '||=', '??=']);
function children(n, f) { for (const k of Object.keys(n)) { if (k === 'type' || k === 'start' || k === 'end') continue; const v = n[k]; if (Array.isArray(v)) { for (const c of v) if (c && typeof c.type === 'string') f(c); } else if (v && typeof v.type === 'string') f(v); } }
function hazard(fn) { let h = false; const walk = (n) => { if (h) return; if (n.type === 'WithStatement' || n.type === 'DebuggerStatement') { h = true; return; } if (n.type === 'CallExpression' && n.callee.type === 'Identifier' && n.callee.name === 'eval') { h = true; return; } children(n, walk); }; children(fn, walk); return h; }
function mentionsInNested(fn) { const s = new Set(); const walkIn = (n) => { if (n.type === 'Identifier' || n.type === 'PrivateIdentifier') s.add(n.name); children(n, walkIn); }; const walk = (n) => { if (isFn(n) || n.type === 'ClassExpression' || n.type === 'ClassDeclaration') { walkIn(n); return; } children(n, walk); }; children(fn.body, walk); return s; }
function varNames(fn) { const s = new Set(); const pat = (p) => { if (!p) return; if (p.type === 'Identifier') s.add(p.name); else if (p.type === 'AssignmentPattern') pat(p.left); else if (p.type === 'ArrayPattern') p.elements.forEach(pat); else if (p.type === 'ObjectPattern') p.properties.forEach((q) => pat(q.type === 'RestElement' ? q.argument : q.value)); else if (p.type === 'RestElement') pat(p.argument); }; const walk = (n) => { if (isFn(n) || n.type === 'ClassExpression' || n.type === 'ClassDeclaration') return; if (n.type === 'VariableDeclaration' && n.kind === 'var') n.declarations.forEach((d) => pat(d.id)); children(n, walk); }; children(fn.body, walk); return s; }
function paramNames(fn) { const s = new Set(); for (const p of fn.params) if (p.type === 'Identifier') s.add(p.name); else if (p.type === 'AssignmentPattern' && p.left.type === 'Identifier') s.add(p.left.name); return s; }
function analyse(tree, label, hits, counts, text) {
  const fns = [];
  const collect = (n) => { if (isFn(n) && n.body && n.body.type === 'BlockStatement') fns.push(n); children(n, collect); };
  collect(tree);
  for (const fn of fns) {
    if (fn.async || fn.generator || hazard(fn)) continue;
    const captured = mentionsInNested(fn);
    const vars = varNames(fn);
    const params = paramNames(fn);
    const scal = (x) => x !== 'arguments' && x !== 'eval' && !captured.has(x);
    const walk = (n) => {
      if (isFn(n) || n.type === 'ClassExpression' || n.type === 'ClassDeclaration') return;
      if (n.type === 'VariableDeclaration' && n.kind === 'var') for (const d of n.declarations) if (d.id.type === 'Identifier' && d.init && isAnonDef(d.init) && unparen(d.init).type !== 'ClassExpression' && scal(d.id.name)) { counts.SC_VAR = (counts.SC_VAR || 0) + 1; hits.push(label + '\tSC_VAR\t' + d.start + '\t' + d.id.name); }
      if (n.type === 'AssignmentExpression' && LOGICAL.has(n.operator) && n.left.type === 'Identifier' && isAnonDef(n.right) && (vars.has(n.left.name) || params.has(n.left.name)) && scal(n.left.name)) { counts.SC_LOG = (counts.SC_LOG || 0) + 1; hits.push(label + '\tSC_LOG\t' + n.start + '\t' + n.left.name); }
      children(n, walk);
    };
    children(fn.body, walk);
  }
  if (/\.name\b|['"]name['"]/.test(text)) counts.NAMEREAD = 1;
}
const [prefix, ...specs] = process.argv.slice(2);
const summary = {}; const hits = [];
const one = (pop, label, code, module) => {
  const s = summary[pop] || (summary[pop] = { inputs: 0, parsed: 0, unparsed: 0, SC: 0, SC_and_NAMEREAD: 0 });
  s.inputs++;
  const t = parse(code, module);
  if (!t) { s.unparsed++; return; }
  s.parsed++;
  const counts = {};
  analyse(t, pop + '|' + label, hits, counts, code);
  if (counts.SC_VAR || counts.SC_LOG) { s.SC++; if (counts.NAMEREAD) { s.SC_and_NAMEREAD++; hits.push(pop + '|' + label + '\tSC+NAMEREAD\t-\t'); } }
};
for (const spec of specs) {
  const i = spec.indexOf('='); const kind = spec.slice(0, i); const arg = spec.slice(i + 1);
  if (kind === 't262list') {
    const [root, list] = arg.split('::');
    const pop = path.basename(list).replace(/-files\.txt$/, '');
    for (const rel of fs.readFileSync(list, 'utf8').split('\n').filter(Boolean)) {
      const text = fs.readFileSync(path.join(root, rel), 'utf8');
      const fl = /^flags:\s*\[([^\]]*)\]/m.exec(text); const flags = fl ? fl[1].split(',').map((x) => x.trim()) : [];
      const code = flags.includes('onlyStrict') && !flags.includes('raw') ? '"use strict";\n' + text : text;
      one(pop, rel, code, flags.includes('module'));
    }
  } else if (kind === 'vectors') {
    let id = null;
    for (const l of fs.readFileSync(arg, 'utf8').split('\n')) { if (l.startsWith('id: ')) id = l.slice(4); else if (l.startsWith('script: ')) one('vectors', id, l.slice(8), false); }
  } else if (kind === 'files') {
    one('files', path.basename(arg), fs.readFileSync(arg, 'utf8'), false);
  } else if (kind === 'probes') {
    const t = parse(fs.readFileSync(arg, 'utf8'), false);
    if (!t) continue;
    for (const st of t.body) {
      const e = st.type === 'ExpressionStatement' ? st.expression : null;
      if (!e || e.type !== 'CallExpression' || !e.callee || e.callee.name !== 'tt' || e.arguments.length < 2) continue;
      const a = e.arguments[1];
      const src = a.type === 'Literal' ? a.value : (a.type === 'TemplateLiteral' && a.expressions.length === 0 ? a.quasis[0].value.cooked : null);
      if (src == null) { (summary['probes:' + path.basename(arg)] || (summary['probes:' + path.basename(arg)] = { inputs: 0, parsed: 0, unparsed: 0, SC: 0, SC_and_NAMEREAD: 0 })).unparsed++; continue; }
      one('probes:' + path.basename(path.dirname(arg)), e.arguments[0].value, src, false);
    }
  }
}
fs.writeFileSync(prefix + '-hits.tsv', hits.join('\n') + '\n');
fs.writeFileSync(prefix + '-summary.json', JSON.stringify(summary, null, 1) + '\n');
console.log(JSON.stringify(summary));
