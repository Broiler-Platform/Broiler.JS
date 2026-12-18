// RB-17 reviewer (predictions lens), paper only: an independent count of the declaration shapes design-3d.md 9 cites,
// written from ECMA-262's rules without reading the readers' scanner body. Approximate; decides nothing.
// Run: node --expose-internals scanrev.js t262 <out-prefix> <suite-root> <pop>=<rows.tsv> ...
//      node --expose-internals scanrev.js corpus <out-prefix> <suite-root> <manifest> <jv-root>
'use strict';
const fs = require('fs'); const path = require('path');
const acorn = require('internal/deps/acorn/acorn/dist/acorn');
function parse(code, module) {
  try { return acorn.parse(code, { ecmaVersion: 'latest', sourceType: module ? 'module' : 'script', allowHashBang: true }); }
  catch (e) { return null; }
}
const FN = new Set(['FunctionDeclaration', 'FunctionExpression', 'ArrowFunctionExpression']);
function kids(n) { const o = []; for (const k in n) { if (k === 'type' || k === 'start' || k === 'end' || k === 'loc') continue; const v = n[k];
  if (Array.isArray(v)) { for (const x of v) if (x && typeof x.type === 'string') o.push(x); } else if (v && typeof v.type === 'string') o.push(v); } return o; }
function bound(p, out) { if (!p) return out; switch (p.type) {
  case 'Identifier': out.push(p.name); break; case 'AssignmentPattern': bound(p.left, out); break;
  case 'RestElement': bound(p.argument, out); break; case 'ArrayPattern': for (const e of p.elements) bound(e, out); break;
  case 'ObjectPattern': for (const q of p.properties) bound(q.type === 'RestElement' ? q.argument : q.value, out); break; } return out; }
function hasExpr(p) { if (!p) return false; switch (p.type) {
  case 'AssignmentPattern': return true; case 'RestElement': return hasExpr(p.argument);
  case 'ArrayPattern': return p.elements.some(hasExpr);
  case 'ObjectPattern': return p.properties.some((q) => q.type === 'RestElement' ? hasExpr(q.argument) : (q.computed || hasExpr(q.value))); }
  return false; }
// var names declared in a var scope's statements (not entering functions or class bodies' methods; static blocks are their own)
function varNames(stmts, out) { const walk = (n) => { if (!n || FN.has(n.type) || n.type === 'StaticBlock' || n.type === 'ClassBody' && false) return;
  if (n.type === 'ClassDeclaration' || n.type === 'ClassExpression') { if (n.superClass) walk(n.superClass); for (const m of n.body.body) { if (m.computed) walk(m.key); if (m.type === 'PropertyDefinition' && false) walk(m.value); } return; }
  if (n.type === 'VariableDeclaration' && n.kind === 'var') for (const d of n.declarations) bound(d.id, out);
  for (const c of kids(n)) walk(c); }; for (const s of stmts) walk(s); return out; }
function topFns(stmts) { const o = []; for (let s of stmts) { while (s && s.type === 'LabeledStatement') s = s.body; if (s && s.type === 'FunctionDeclaration') o.push(s.id.name); } return o; }
function strictBody(stmts) { for (const s of stmts) { if (s.type === 'ExpressionStatement' && s.directive !== undefined) { if (s.directive === 'use strict') return true; } else break; } return false; }
function analyse(ast, module, strict0) {
  const c = {}; const add = (k) => { c[k] = (c[k] || 0) + 1; };
  const varScope = (stmts) => { const vs = varNames(stmts, []); const fs_ = topFns(stmts);
    const cnt = {}; for (const v of vs) cnt[v] = (cnt[v] || 0) + 1; if (Object.values(cnt).some((x) => x > 1)) add('VDUPv');
    const all = {}; for (const v of vs.concat(fs_)) all[v] = (all[v] || 0) + 1; if (Object.values(all).some((x) => x > 1)) add('VDUPvf');
    const fc = {}; for (const f of fs_) fc[f] = (fc[f] || 0) + 1; if (Object.values(fc).some((x) => x > 1)) add('FDUP');
    if (fs_.some((f) => vs.includes(f))) add('VFN'); return vs.concat(fs_); };
  const visit = (n, strict, parent, inFnBody) => {
    if (!n) return;
    if (FN.has(n.type)) {
      const isArrow = n.type === 'ArrowFunctionExpression'; const body = n.body;
      let s = strict; if (body.type === 'BlockStatement' && strictBody(body.body)) s = true;
      const pn = []; for (const p of n.params) bound(p, pn); const pe = n.params.some(hasExpr);
      if (body.type === 'BlockStatement') { const names = varScope(body.body); const hit = names.filter((x) => pn.includes(x)).length;
        if (hit) add(isArrow ? (pe ? 'APEV' : 'ASV') : (pe ? 'PEV' : 'PSV')); }
      for (const p of n.params) visit(p, s, n, false); if (n.id) visit(n.id, s, n, false);
      if (body.type === 'BlockStatement') for (const st of body.body) visit(st, s, body, true); else visit(body, s, n, false);
      return; }
    if (n.type === 'StaticBlock') { const vs = varNames(n.body, []); if (vs.length || topFns(n.body).length) add('STBV'); varScope(n.body);
      for (const st of n.body) visit(st, true, n, true); return; }
    if (n.type === 'ClassDeclaration' || n.type === 'ClassExpression') { if (n.type === 'ClassDeclaration') add('CDECL');
      for (const k of kids(n)) visit(k, true, n, false); return; }
    if (n.type === 'ImportDeclaration') add('MIMP'); if (n.type === 'ExportDefaultDeclaration') add('MEXD');
    if (n.type === 'IfStatement') { for (const cl of [n.consequent, n.alternate]) if (cl && cl.type === 'FunctionDeclaration') { add('IFFN'); if (!strict) add('BFN'); } }
    if (n.type === 'BlockStatement') { for (const st of n.body) { if (st.type === 'FunctionDeclaration') add(strict ? 'BFNS' : 'BFN');
      if ((st.type === 'VariableDeclaration' && st.kind !== 'var') || st.type === 'ClassDeclaration') add('BLEX'); } }
    if (n.type === 'SwitchCase') for (const st of n.consequent) { if (st.type === 'FunctionDeclaration') { add('SWFN'); add(strict ? 'BFNS' : 'BFN'); }
      if ((st.type === 'VariableDeclaration' && st.kind !== 'var') || st.type === 'ClassDeclaration') add('SWLEX'); }
    if (n.type === 'LabeledStatement' && n.body.type === 'FunctionDeclaration') add('LABFN');
    if (n.type === 'ForStatement' || n.type === 'ForInStatement' || n.type === 'ForOfStatement') {
      const h = n.type === 'ForStatement' ? n.init : n.left;
      if (h && h.type === 'VariableDeclaration' && (h.kind === 'let' || h.kind === 'const')) { add(n.type === 'ForStatement' ? 'FORL' : 'FORIO');
        let f = false; const w = (m) => { if (!m || f) return; if (FN.has(m.type) || m.type === 'ClassDeclaration' || m.type === 'ClassExpression') { f = true; return; } for (const k of kids(m)) w(k); }; w(n); if (f) add('FORLC'); } }
    if (n.type === 'CatchClause' && n.param) { if (n.param.type === 'Identifier') { add('CATP'); if (varNames(n.body.body, []).includes(n.param.name)) add('CATV'); } else add('CATD'); }
    if (n.type === 'CallExpression' && n.callee.type === 'Identifier' && n.callee.name === 'eval' && n.arguments[0] && n.arguments[0].type === 'Literal' && typeof n.arguments[0].value === 'string') {
      const t = parse(n.arguments[0].value, false); if (t && JSON.stringify(t).match(/"type":"(VariableDeclaration|FunctionDeclaration|ClassDeclaration)"/)) add('EVD');
      if (t && EVALIN) { const ic = analyse(t, false, strict); for (const k of Object.keys(ic)) if (k !== 'GLEX') add(k); } }
    if (n.type === 'CallExpression' && n.callee.type === 'MemberExpression' && n.callee.object.type === 'Identifier' && n.callee.object.name === '$262' && n.callee.property.name === 'evalScript') add('ESCR');
    if (n.type === 'BlockStatement' && parent && FN.has(parent.type)) {}
    for (const k of kids(n)) visit(k, strict, n, false);
  };
  const s0 = module || strict0 || strictBody(ast.body);
  varScope(ast.body);
  if (!module) for (const st of ast.body) if ((st.type === 'VariableDeclaration' && st.kind !== 'var') || st.type === 'ClassDeclaration') { add('GLEX'); break; }
  for (const st of ast.body) visit(st, s0, ast, true);
  return c;
}
const EVALIN = process.env.SCANREV_EVALIN === '1';
const mode = process.argv[2], prefix = process.argv[3]; const res = {}; const hits = [];
function tally(pop, label, c) { const r = res[pop]; for (const k of Object.keys(c)) { r.files[k] = (r.files[k] || 0) + 1; } for (const k of ['ASV', 'PSV', 'PEV', 'APEV', 'STBV', 'FDUP', 'VFN']) if (c[k]) hits.push(pop + '\t' + k + '\t' + label); }
if (mode === 't262') { const root = process.argv[4];
  for (const a of process.argv.slice(5)) { const [pop, rows] = a.split('='); res[pop] = { inputs: 0, parsed: 0, unparsed: 0, negative: 0, files: {} };
    const files = new Set(); for (const l of fs.readFileSync(rows, 'utf8').split('\n')) { if (!l) continue; const k = l.split('\t')[0].split('|'); files.add(k[1]); }
    for (const rel of [...files].sort()) { const r = res[pop]; r.inputs++; const src = fs.readFileSync(path.join(root, rel), 'utf8');
      const fm = (src.match(/\/\*---([\s\S]*?)---\*\//) || [, ''])[1];
      if (/^\s*negative:/m.test(fm)) { r.negative++; continue; }
      const flags = (fm.match(/flags:\s*\[([^\]]*)\]/) || [, ''])[1];
      const module = /\bmodule\b/.test(flags); const strict = /\bonlyStrict\b/.test(flags);
      const t = parse(src, module); if (!t) { r.unparsed++; continue; } r.parsed++; tally(pop, rel, analyse(t, module, strict)); } } }
else if (mode === 'corpus') { const [root, manifest, jv] = process.argv.slice(4); res.corpus = { inputs: 0, parsed: 0, unparsed: 0, negative: 0, files: {} }; res.J = { inputs: 0, parsed: 0, unparsed: 0, negative: 0, files: {} };
  for (const l of fs.readFileSync(manifest, 'utf8').split('\n')) { if (!l || l[0] === '#' || l.startsWith('id\t')) continue;
    const [id, origin, rel, , goal, , negative] = l.split('\t'); if (goal === 'json' || goal === 'raw') continue;
    const pop = 'corpus'; const r = res[pop]; r.inputs++; if (negative && negative !== '-') { r.negative++; continue; }
    const src = fs.readFileSync(path.join(origin === 'test262' ? root : jv, rel), 'utf8'); const t = parse(src, goal === 'module');
    if (!t) { r.unparsed++; continue; } r.parsed++; const c = analyse(t, goal === 'module', false); tally(pop, id + '|' + rel, c);
    if (id[0] === 'J') { res.J.inputs++; for (const k of Object.keys(c)) res.J.files[k] = (res.J.files[k] || 0) + 1; } } }
fs.writeFileSync(prefix + '-summary.json', JSON.stringify(res, null, 1) + '\n'); fs.writeFileSync(prefix + '-hits.tsv', hits.join('\n') + '\n');
console.log(JSON.stringify(res));
