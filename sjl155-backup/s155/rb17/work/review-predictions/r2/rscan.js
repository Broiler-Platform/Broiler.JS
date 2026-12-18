'use strict';
// Reviewer's own shape scan (predictions lens, RB-17). Reads the pinned test262 tar in memory (no extraction), the
// J inputs from a git-archive tar on stdin-free spawn, and the e populations from 3c's rows.tsv keys.
// Usage: node --expose-internals rscan.js <tar.gz> <corpus.manifest> <broiler.js repo> <rev> <outdir> <pop>=<rows.tsv>...
const fs = require('fs'), zlib = require('zlib'), path = require('path'), crypto = require('crypto');
const { spawnSync } = require('child_process');
const acorn = require('internal/deps/acorn/acorn/dist/acorn');
function untar(buf, prefixStrip) {
  const m = new Map(); let off = 0, longName = null;
  while (off + 512 <= buf.length) {
    const h = buf.subarray(off, off + 512); if (h.every((b) => b === 0)) break;
    const str = (a, b) => h.subarray(a, b).toString('utf8').replace(/\0.*$/s, '');
    let name = str(0, 100); const pre = str(345, 500); if (pre) name = pre + '/' + name;
    const size = parseInt(str(124, 136).trim() || '0', 8); const type = String.fromCharCode(h[156] || 48);
    const data = buf.subarray(off + 512, off + 512 + size); off += 512 + Math.ceil(size / 512) * 512;
    if (type === 'L') { longName = data.toString('utf8').replace(/\0.*$/s, ''); continue; }
    if (type === 'x' || type === 'g') { const mm = /\d+ path=([^\n]*)\n/.exec(data.toString('utf8')); if (mm) longName = mm[1]; continue; }
    if (longName) { name = longName; longName = null; }
    if (type === '0' || type === '\0') m.set(prefixStrip ? name.replace(prefixStrip, '') : name, data);
  }
  return m;
}
const [tarPath, manifestPath, repo, rev, outdir, ...pops] = process.argv.slice(2);
const t262 = untar(zlib.gunzipSync(fs.readFileSync(tarPath)), /^[^/]*\//);
const ja = spawnSync('git', ['-C', repo, 'archive', rev, 'conformance/parse/inputs'], { maxBuffer: 1 << 30, env: Object.assign({}, process.env, { GIT_OPTIONAL_LOCKS: '0' }) });
const jv = untar(ja.stdout, null);
const parse = (src, mod) => { try { return acorn.parse(src, { ecmaVersion: 'latest', sourceType: mod ? 'module' : 'script', allowHashBang: true }); } catch (e) { return null; } };
const FN = new Set(['FunctionDeclaration', 'FunctionExpression', 'ArrowFunctionExpression']);
function kids(n) { const o = []; for (const k in n) { if (k === 'type' || k === 'start' || k === 'end' || k === 'loc') continue; const v = n[k]; if (Array.isArray(v)) { for (const x of v) if (x && typeof x.type === 'string') o.push(x); } else if (v && typeof v.type === 'string') o.push(v); } return o; }
function bound(p, out) { if (!p) return out; switch (p.type) { case 'Identifier': out.push(p.name); break; case 'ObjectPattern': for (const q of p.properties) bound(q.type === 'RestElement' ? q.argument : q.value, out); break; case 'ArrayPattern': for (const q of p.elements) bound(q, out); break; case 'RestElement': bound(p.argument, out); break; case 'AssignmentPattern': bound(p.left, out); break; } return out; }
function hasExpr(p) { if (!p) return false; switch (p.type) { case 'AssignmentPattern': return true; case 'ObjectPattern': return p.properties.some((q) => q.type === 'RestElement' ? hasExpr(q.argument) : (q.computed || hasExpr(q.value))); case 'ArrayPattern': return p.elements.some(hasExpr); case 'RestElement': return hasExpr(p.argument); default: return false; } }
// var-scoped declarations of a statement list at the top of a var scope: [{name, fn:boolean}]
function varScoped(stmts, topFnVar) {
  const out = [];
  const walk = (s, top) => {
    if (!s) return;
    switch (s.type) {
      case 'VariableDeclaration': if (s.kind === 'var') for (const d of s.declarations) for (const nm of bound(d.id, [])) out.push({ name: nm, fn: false }); return;
      case 'FunctionDeclaration': if (top && topFnVar) out.push({ name: s.id.name, fn: true }); return;
      case 'LabeledStatement': walk(s.body, top); return;
      case 'BlockStatement': for (const x of s.body) walk(x, false); return;
      case 'IfStatement': walk(s.consequent, false); walk(s.alternate, false); return;
      case 'ForStatement': walk(s.init, false); walk(s.body, false); return;
      case 'ForInStatement': case 'ForOfStatement': walk(s.left, false); walk(s.body, false); return;
      case 'WhileStatement': case 'DoWhileStatement': case 'WithStatement': walk(s.body, false); return;
      case 'TryStatement': walk(s.block, false); if (s.handler) walk(s.handler.body, false); walk(s.finalizer, false); return;
      case 'SwitchStatement': for (const c of s.cases) for (const x of c.consequent) walk(x, false); return;
      case 'ExportNamedDeclaration': walk(s.declaration, top); return;
      default: return;
    }
  };
  for (const s of stmts) walk(s, true);
  return out;
}
function isStrictList(body) { for (const s of body) { if (s.type === 'ExpressionStatement' && s.directive !== undefined) { if (s.directive === 'use strict') return true; } else break; } return false; }
function analyse(tree, isModule, C0, strict0) {
  const C = C0 || new Set();
  const scopeCheck = (list, topFnVar) => {
    const by = new Map(); for (const d of list) { if (!by.has(d.name)) by.set(d.name, []); by.get(d.name).push(d); }
    for (const ds of by.values()) { const nf = ds.filter((d) => d.fn).length; if (ds.length > 1) C.add('VDUP'); if (nf && nf < ds.length) C.add('VFN'); if (nf > 1) C.add('FDUP'); }
    return by;
  };
  scopeCheck(varScoped(tree.body, !isModule), !isModule);
  if (!isModule) for (const s of tree.body) { if (s.type === 'VariableDeclaration' && s.kind !== 'var') C.add('GLEX'); if (s.type === 'ClassDeclaration') C.add('GLEX'); }
  const visit = (n, strict, parent, inClass) => {
    if (!n || typeof n.type !== 'string') return;
    switch (n.type) {
      case 'ImportDeclaration': C.add('MIMP'); break;
      case 'ExportDefaultDeclaration': C.add('MEXD'); break;
      case 'ClassDeclaration': C.add('CDECL'); break;
      case 'CatchClause': if (n.param && n.param.type === 'Identifier') { C.add('CATP'); const vs = varScoped(n.body.body, false); if (vs.some((d) => d.name === n.param.name)) C.add('CATV'); } else if (n.param) C.add('CATD'); break;
      case 'ForStatement': if (n.init && n.init.type === 'VariableDeclaration' && n.init.kind !== 'var') C.add('FORL'); break;
      case 'ForInStatement': case 'ForOfStatement': if (n.left.type === 'VariableDeclaration' && n.left.kind !== 'var') C.add('FORIO'); break;
      case 'IfStatement': for (const c of [n.consequent, n.alternate]) if (c && c.type === 'FunctionDeclaration') { C.add('IFFN'); C.add(strict ? 'BFNS' : 'BFN'); } break;
      case 'LabeledStatement': if (n.body.type === 'FunctionDeclaration') C.add('LABFN'); break;
      case 'SwitchCase': for (const s of n.consequent) { if (s.type === 'FunctionDeclaration') { C.add('SWFN'); C.add(strict ? 'BFNS' : 'BFN'); } if ((s.type === 'VariableDeclaration' && s.kind !== 'var') || s.type === 'ClassDeclaration') C.add('SWLEX'); } break;
      case 'BlockStatement': if (!(parent && FN.has(parent.type))) for (const s of n.body) { if (s.type === 'FunctionDeclaration') C.add(strict ? 'BFNS' : 'BFN'); if ((s.type === 'VariableDeclaration' && s.kind !== 'var') || s.type === 'ClassDeclaration') C.add('BLEX'); } break;
      case 'StaticBlock': { const vs = varScoped(n.body, true); scopeCheck(vs, true); if (vs.length) C.add('STBV'); break; }
      case 'CallExpression': {
        const a0 = n.arguments[0];
        const lit = a0 && a0.type === 'Literal' && typeof a0.value === 'string';
        if (lit && n.callee.type === 'Identifier' && n.callee.name === 'eval') { const t = parse((strict ? '"use strict";' : '') + a0.value, false); if (t) { C.add('EVSTR'); analyse(t, false, C, strict); } }
        if (lit && n.callee.type === 'MemberExpression' && !n.callee.computed && n.callee.property.name === 'evalScript') { const t = parse(a0.value, false); if (t) analyse(t, false, C, false); }
      }
      if (n.callee.type === 'MemberExpression' && !n.callee.computed && n.callee.property.name === 'evalScript' && n.callee.object.type === 'Identifier' && n.callee.object.name === '$262') C.add('ESCR'); break;
    }
    if (FN.has(n.type)) {
      const arrow = n.type === 'ArrowFunctionExpression';
      const fstrict = strict || (n.body.type === 'BlockStatement' && isStrictList(n.body.body));
      if (n.body.type === 'BlockStatement') {
        const ps = new Set(); for (const p of n.params) bound(p, []).forEach((x) => ps.add(x));
        const ex = n.params.some(hasExpr);
        const by = scopeCheck(varScoped(n.body.body, true), true);
        for (const nm of by.keys()) if (ps.has(nm)) C.add(arrow ? (ex ? 'APEV' : 'ASV') : (ex ? 'PEV' : 'PSV'));
      }
      for (const k of kids(n)) visit(k, fstrict, n, inClass);
      return;
    }
    const cls = n.type === 'ClassBody';
    for (const k of kids(n)) visit(k, strict || cls, n, inClass || cls);
  };
  const top = isModule || !!strict0 || isStrictList(tree.body);
  for (const s of tree.body) visit(s, top, tree, false);
  return C;
}
function meta(src) { const m = /\/\*---([\s\S]*?)---\*\//.exec(src); const y = m ? m[1] : ''; const flags = (/^flags:\s*\[([^\]]*)\]/m.exec(y) || [, ''])[1].split(',').map((s) => s.trim()).filter(Boolean); return { negative: /^negative:/m.test(y), flags }; }
const summaries = {}; const hits = [];
const tally = (s, C, label) => { for (const c of C) { s.files[c] = (s.files[c] || 0) + 1; if (['PSV', 'PEV', 'ASV', 'APEV', 'STBV', 'FDUP'].includes(c)) hits.push(label + '\t' + c); } };
// corpus (step a)
{
  const s = { rows: 0, inputs: 0, negative: 0, parsed: 0, unparsed: 0, shamismatch: 0, missing: 0, files: {}, jfiles: {} };
  for (const l of fs.readFileSync(manifestPath, 'utf8').split('\n')) {
    if (!l || l[0] === '#' || l.startsWith('id\t')) continue;
    const [id, origin, rel, sha, goal, , neg] = l.split('\t'); s.rows++;
    if (goal === 'raw' || goal === 'json') continue;
    s.inputs++;
    const buf = origin === 'test262' ? t262.get(rel) : (jv.get(rel) || jv.get('conformance/parse/' + rel) || null);
    if (!buf) { s.missing++; continue; }
    if (crypto.createHash('sha256').update(buf).digest('hex') !== sha) s.shamismatch++;
    if (neg && neg !== '-') { s.negative++; continue; }
    const t = parse(buf.toString('utf8'), goal === 'module'); if (!t) { s.unparsed++; continue; }
    s.parsed++; const C = analyse(t, goal === 'module'); tally(s, C, 'a|' + id + '|' + rel);
    if (id[0] === 'J') for (const c of C) s.jfiles[c] = (s.jfiles[c] || 0) + 1;
  }
  summaries.a = s;
}
for (const spec of pops) {
  const [pop, rowsFile] = spec.split('=');
  const rels = [...new Set(fs.readFileSync(rowsFile, 'utf8').split('\n').filter(Boolean).map((l) => l.split('\t')[0].split('|')[1]))];
  const s = { files_in_rows: rels.length, negative: 0, parsed: 0, unparsed: 0, missing: 0, files: {} };
  for (const rel of rels) {
    const buf = t262.get(rel); if (!buf) { s.missing++; continue; }
    const src = buf.toString('utf8'); const md = meta(src);
    if (md.negative) { s.negative++; continue; }
    const mod = md.flags.includes('module'); const st = md.flags.includes('onlyStrict') && !md.flags.includes('raw');
    const t = parse(st ? '"use strict";\n' + src : src, mod); if (!t) { s.unparsed++; continue; }
    s.parsed++; tally(s, analyse(t, mod), pop + '|' + rel);
  }
  summaries[pop] = s;
}
fs.writeFileSync(path.join(outdir, 'rscan-summary.json'), JSON.stringify(summaries, null, 1) + '\n');
fs.writeFileSync(path.join(outdir, 'rscan-hits.tsv'), hits.join('\n') + '\n');
console.log('t262 entries', t262.size, 'J entries', jv.size);
