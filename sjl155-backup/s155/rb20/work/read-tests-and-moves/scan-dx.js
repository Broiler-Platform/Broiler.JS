// RB-20 reader, paper only: (~) where the compiler's own direct-eval scans (o3d VisitIdentifier.cs ParameterDirectEvalDetector:
// any direct `eval(` callee identifier, descending into arrows' bodies and parameter initialisers, not into non-arrow
// functions or classes) and the model's facts (DirectEvalInParameters/DirectEvalInBody: non-strict candidates in own
// code, arrows excluded; ArgumentsNeeded: candidates of any strictness in own code, arrows within, nested class heritage,
// computed keys) can differ. Classes per non-arrow function (sites; files once per class):
//   DX1  sloppy; a direct eval only inside a nested arrow (own params/body hold none): compiler true, model DirectEvalIn* false
//   DX2  strict; a direct eval in own code or arrows within: compiler true, model DirectEvalIn* false (ArgumentsNeeded true)
//   DX3  a direct eval only in a nested class's heritage or computed key: compiler false, model ArgumentsNeeded true
//   DX5  an optional call eval?.(...) in own code: compiler (~ callee identifier) may count it, the model never
//   DXA  an arrow (any strictness) with a direct eval in own code (an arrow's own facts; the compiler scans arrows only via
//        the enclosing function)
// Run: node --expose-internals scan-dx.js <mode> <label-prefix> args (modes as scan3e.js: t262 root pop=list.., corpus root manifest jv, files f.., probes f, vectors f)
'use strict';
const fs = require('fs'); const path = require('path');
const acorn = require('internal/deps/acorn/acorn/dist/acorn');
const parse = (c, m) => { try { return acorn.parse(c, { ecmaVersion: 'latest', sourceType: m ? 'module' : 'script', allowHashBang: true }); } catch (e) { return null; } };
const isFn = (n) => n && /^(FunctionDeclaration|FunctionExpression|ArrowFunctionExpression)$/.test(n.type);
const kids = (n) => { const o = []; for (const k of Object.keys(n)) { const v = n[k]; if (Array.isArray(v)) v.forEach((x) => x && typeof x.type === 'string' && o.push(x)); else if (v && typeof v.type === 'string') o.push(v); } return o; };
const dstrict = (b) => { for (const s of b) { if (s.type !== 'ExpressionStatement' || !s.directive) break; if (s.directive === 'use strict') return true; } return false; };
const isEval = (n) => n.type === 'CallExpression' && n.callee.type === 'Identifier' && n.callee.name === 'eval';
// find in own code: mode 'own' (no fns, no classes), 'arrows' (into arrows only), 'classkeys' (heritage/computed keys of classes, not into fns)
function has(root, pred, intoArrows, intoClassKeys) {
  let f = false;
  const v = (n, top) => {
    if (!n || f || typeof n.type !== 'string') return;
    if (!top && isFn(n) && !(intoArrows && n.type === 'ArrowFunctionExpression')) return;
    if (/^Class(Declaration|Expression)$/.test(n.type)) { if (!intoClassKeys) return; v(n.superClass, false); for (const m of n.body.body) if (m.computed) v(m.key, false); return; }
    if (pred(n)) { f = true; return; }
    for (const c of kids(n)) v(c, false);
  };
  v(root, true); return f;
}
function analyse(t, isModule, add) {
  const visit = (n, strict) => {
    if (!n || typeof n.type !== 'string') return;
    if (n.type === 'Program') strict = strict || isModule || dstrict(n.body);
    if (/^Class/.test(n.type)) strict = true;
    if (isFn(n)) {
      const s = strict || (n.body.type === 'BlockStatement' && dstrict(n.body.body));
      const parts = [...n.params, n.body];
      const own = parts.some((p) => has(p, isEval, false, false));
      const thru = parts.some((p) => has(p, isEval, true, false));
      const keys = parts.some((p) => has(p, isEval, true, true));
      if (n.type === 'ArrowFunctionExpression') { if (own) add('DXA'); }
      else {
        if (!s && !own && thru) add('DX1');
        if (s && thru) add('DX2');
        if (!thru && keys) add('DX3');
      }
      if (parts.some((p) => has(p, (x) => x.type === 'CallExpression' && x.optional && x.callee.type === 'Identifier' && x.callee.name === 'eval', false, false))) add('DX5');
      for (const c of kids(n)) visit(c, s); return;
    }
    for (const c of kids(n)) visit(c, strict);
  };
  visit(t, false);
}
const sum = { inputs: 0, parsed: 0, files: {}, sites: {} }; const hits = [];
const one = (label, code, isModule) => {
  sum.inputs++; const t = parse(code, isModule); if (!t) return; sum.parsed++;
  const c = {}; analyse(t, isModule, (k) => { c[k] = (c[k] || 0) + 1; });
  for (const k of Object.keys(c)) { sum.files[k] = (sum.files[k] || 0) + 1; sum.sites[k] = (sum.sites[k] || 0) + c[k]; hits.push(label + '\t' + k + '\t' + c[k]); }
};
const meta = (s) => { const m = /\/\*---([\s\S]*?)---\*\//.exec(s); const b = m ? m[1] : ''; const fl = /^flags:\s*\[([^\]]*)\]/m.exec(b); return { flags: fl ? fl[1].split(',').map((x) => x.trim()) : [], neg: /^negative:/m.test(b) }; };
const [mode, out, ...a] = process.argv.slice(2);
if (mode === 't262') { const [root, ...pops] = a; for (const sp of pops) { const [pop, list] = sp.split('='); for (const rel of fs.readFileSync(list, 'utf8').split('\n').filter(Boolean)) { const s = fs.readFileSync(path.join(root, rel), 'utf8'); const md = meta(s); if (md.neg) continue; one(pop + '|' + rel, md.flags.includes('onlyStrict') && !md.flags.includes('raw') ? '"use strict";\n' + s : s, md.flags.includes('module')); } } }
else if (mode === 'corpus') { const [root, man, jv] = a; for (const l of fs.readFileSync(man, 'utf8').split('\n')) { if (!l || l[0] === '#' || l.startsWith('id\t')) continue; const [id, origin, rel, , goal, , neg] = l.split('\t'); if (goal === 'raw' || goal === 'json' || (neg && neg !== '-')) continue; one(id + '|' + rel, fs.readFileSync(path.join(origin === 'test262' ? root : jv, rel), 'utf8'), goal === 'module'); } }
else if (mode === 'files') { for (const f of a) one(path.basename(f), fs.readFileSync(f, 'utf8'), false); }
else if (mode === 'probes') { const t = parse(fs.readFileSync(a[0], 'utf8'), false); for (const st of t.body) { const e = st.type === 'ExpressionStatement' ? st.expression : null; if (e && e.type === 'CallExpression' && e.callee.name === 'tt') one(e.arguments[0].value, e.arguments[1].value, false); } }
else if (mode === 'vectors') { for (const l of fs.readFileSync(a[0], 'utf8').split('\n').slice(1)) { if (!l) continue; const [p, id, s] = l.split('\t'); one(p + '|' + id, s, false); } }
fs.writeFileSync(out + '-dx-hits.tsv', hits.join('\n') + '\n');
console.log(JSON.stringify(sum));
