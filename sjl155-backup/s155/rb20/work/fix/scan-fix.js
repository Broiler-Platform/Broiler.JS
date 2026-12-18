// RB-20 fixer, paper only (approximate restatements of the spec and of o3d's scans, not of the model): the reach of the
// shapes the review found, over the gated populations. Classes (files once per class; sites summed):
//   DX4    a non-arrow function whose own code (arrows within) holds no direct eval the compiler's scans count (they stop
//          at classes), but a direct eval in a class field initialiser of a class nested in that code (through arrows,
//          class heritage, computed keys and field initialisers, not into methods or static blocks)
//   DX3F   the same with the eval anywhere in a nested class's heritage, computed keys or field initialisers (DX3 + DX4)
//   MAPS   a sloppy non-arrow function with a simple parameter list whose own code holds an `arguments` reference inside a
//          forced-strict window: a nested arrow whose body has a 'use strict' directive, or a nested class's heritage or
//          computed key (the strictness L626 tests at o3d)
//   MAPS1  MAPS with no `arguments` reference outside such a window (the window's reference is then the first one)
//   ARGARR an arrow nested in a non-arrow function whose own body declares `var arguments` and whose own code holds a
//          block-level `function arguments` (in a nested block); ARGARRN the same for an arrow with non-simple parameters
//   ARGARV an arrow nested in a non-arrow function whose own body declares `var arguments` (with or without a block function)
//   ARGNULLEV a non-arrow function with a simple parameter list (no parameter expressions), a top-level `function arguments`
//          or a top-level lexical `arguments`, and a direct eval in its own code (arrows within): the model's Arguments null
//   SVAE   a Script with a top-level `var arguments` and a program-level arrow whose own code holds a direct eval
// Run: node --expose-internals scan-fix.js <mode> <out-prefix> args (modes as the tests reader's scan-dx.js)
'use strict';
const fs = require('fs'); const path = require('path');
const acorn = require('internal/deps/acorn/acorn/dist/acorn');
const parse = (c, m) => { try { return acorn.parse(c, { ecmaVersion: 'latest', sourceType: m ? 'module' : 'script', allowHashBang: true }); } catch (e) { return null; } };
const isArrow = (n) => n && n.type === 'ArrowFunctionExpression';
const isFn = (n) => n && /^(FunctionDeclaration|FunctionExpression|ArrowFunctionExpression)$/.test(n.type);
const isClass = (n) => n && /^Class(Declaration|Expression)$/.test(n.type);
const SKIPKEY = (n, k) => (k === 'key' && !n.computed && /^(Property|MethodDefinition|PropertyDefinition)$/.test(n.type))
  || (k === 'property' && n.type === 'MemberExpression' && !n.computed) || (k === 'label');
const kids = (n) => { const o = []; for (const k of Object.keys(n)) { if (SKIPKEY(n, k)) continue; const v = n[k]; if (Array.isArray(v)) v.forEach((x) => x && typeof x.type === 'string' && o.push(x)); else if (v && typeof v.type === 'string') o.push(v); } return o; };
const dstrict = (b) => { if (!Array.isArray(b)) return false; for (const s of b) { if (s.type !== 'ExpressionStatement' || !s.directive) break; if (s.directive === 'use strict') return true; } return false; };
const isEval = (n) => n.type === 'CallExpression' && !n.optional && n.callee.type === 'Identifier' && n.callee.name === 'eval';
const simple = (f) => f.params.every((p) => p.type === 'Identifier');
// walk a function's own code: into arrows; classes: heritage, computed keys, field initialisers (cb gets ctx)
function own(f, cb) {
  const v = (n, ctx) => {
    if (!n || typeof n.type !== 'string') return;
    if (isFn(n) && n !== f) {
      if (!isArrow(n)) return;
      const s = ctx.win || (n.body.type === 'BlockStatement' && dstrict(n.body.body));
      for (const c of kids(n)) v(c, { ...ctx, arrow: true, win: s, strictArrow: s });
      return;
    }
    if (isClass(n)) {
      if (n.superClass) v(n.superClass, { ...ctx, win: true, cls: 'heritage' });
      for (const m of n.body.body) {
        if (m.computed) v(m.key, { ...ctx, win: true, cls: 'key' });
        if (m.type === 'PropertyDefinition' && m.value) v(m.value, { ...ctx, win: true, cls: 'field' });
      }
      return;
    }
    cb(n, ctx);
    for (const c of kids(n)) v(c, ctx);
  };
  for (const c of [...f.params, f.body]) v(c, { win: false, cls: null, arrow: false });
}
function varDeclares(fnBody, name) { // var declared in the function's own var scope (not into functions)
  let hit = false;
  const v = (n) => { if (!n || hit || typeof n.type !== 'string') return; if (isFn(n) || isClass(n)) return;
    if (n.type === 'VariableDeclaration' && n.kind === 'var' && n.declarations.some((d) => d.id.type === 'Identifier' && d.id.name === name)) { hit = true; return; }
    for (const c of kids(n)) v(c); };
  if (fnBody.type === 'BlockStatement') for (const s of fnBody.body) v(s);
  return hit;
}
function blockFn(fnBody, name) { // a FunctionDeclaration `name` in a nested block of the function's own code
  let hit = false;
  const v = (n, depth) => { if (!n || hit || typeof n.type !== 'string') return; if (isFn(n) && n.type !== 'FunctionDeclaration') return; if (isClass(n)) return;
    if (n.type === 'FunctionDeclaration') { if (depth > 0 && n.id && n.id.name === name) hit = true; return; }
    const d = (n.type === 'BlockStatement' || n.type === 'SwitchCase') ? depth + 1 : depth;
    for (const c of kids(n)) v(c, d); };
  if (fnBody.type === 'BlockStatement') for (const s of fnBody.body) v(s, 0);
  return hit;
}
function analyse(t, isModule, add) {
  const visit = (n, strict, parentFn) => {
    if (!n || typeof n.type !== 'string') return;
    if (n.type === 'Program') {
      strict = strict || isModule || dstrict(n.body);
      if (!isModule && n.body.some((s) => s.type === 'VariableDeclaration' && s.kind === 'var' && s.declarations.some((d) => d.id.type === 'Identifier' && d.id.name === 'arguments'))) {
        let svae = false;
        const w = (x) => { if (!x || svae || typeof x.type !== 'string') return; if (isFn(x) && !isArrow(x)) return;
          if (isArrow(x)) { own(x, (y) => { if (isEval(y)) svae = true; }); return; } for (const c of kids(x)) w(c); };
        for (const s of n.body) w(s);
        if (svae) add('SVAE');
      }
    }
    if (isClass(n)) strict = true;
    if (isFn(n)) {
      const s = strict || (n.body.type === 'BlockStatement' && dstrict(n.body.body));
      if (!isArrow(n)) {
        let scanEval = false, clsEval = false, fieldEval = false, winArgs = 0, outArgs = 0;
        own(n, (x, ctx) => {
          if (isEval(x)) { if (ctx.cls) { clsEval = true; if (ctx.cls === 'field') fieldEval = true; } else scanEval = true; }
          if (x.type === 'Identifier' && x.name === 'arguments') { if (ctx.win) winArgs++; else outArgs++; }
        });
        if (!scanEval && fieldEval) add('DX4');
        if (!scanEval && clsEval) add('DX3F');
        if (!s && simple(n) && winArgs > 0) { add('MAPS', winArgs); if (outArgs === 0) add('MAPS1', winArgs); }
        if (n.body.type === 'BlockStatement' && scanEval && simple(n) && n.body.body.some((st) => (st.type === 'FunctionDeclaration' && st.id && st.id.name === 'arguments')
          || ((st.type === 'VariableDeclaration' && st.kind !== 'var') && st.declarations.some((d) => d.id.type === 'Identifier' && d.id.name === 'arguments'))
          || (st.type === 'ClassDeclaration' && st.id && st.id.name === 'arguments'))) add('ARGNULLEV');
      } else if (parentFn && n.body.type === 'BlockStatement' && varDeclares(n.body, 'arguments')) {
        add('ARGARV');
        if (blockFn(n.body, 'arguments')) add(simple(n) ? 'ARGARR' : 'ARGARRN');
      }
      const pf = isArrow(n) ? parentFn : n;
      for (const c of kids(n)) visit(c, s, pf); return;
    }
    for (const c of kids(n)) visit(c, strict, parentFn);
  };
  visit(t, false, null);
}
const sum = { inputs: 0, parsed: 0, files: {}, sites: {} }; const hits = [];
const one = (label, code, isModule) => {
  sum.inputs++; const t = parse(code, isModule); if (!t) return; sum.parsed++;
  const c = {}; analyse(t, isModule, (k, w) => { c[k] = (c[k] || 0) + (w || 1); });
  for (const k of Object.keys(c)) { sum.files[k] = (sum.files[k] || 0) + 1; sum.sites[k] = (sum.sites[k] || 0) + c[k]; hits.push(label + '\t' + k + '\t' + c[k]); }
};
const meta = (s) => { const m = /\/\*---([\s\S]*?)---\*\//.exec(s); const b = m ? m[1] : ''; const fl = /^flags:\s*\[([^\]]*)\]/m.exec(b); return { flags: fl ? fl[1].split(',').map((x) => x.trim()) : [], neg: /^negative:/m.test(b) }; };
const [mode, out, ...a] = process.argv.slice(2);
if (mode === 't262') { const [root, ...pops] = a; for (const sp of pops) { const [pop, list] = sp.split('='); for (const rel of fs.readFileSync(list, 'utf8').split('\n').filter(Boolean)) { const s = fs.readFileSync(path.join(root, rel), 'utf8'); const md = meta(s); if (md.neg) continue; one(pop + '|' + rel, md.flags.includes('onlyStrict') && !md.flags.includes('raw') ? '"use strict";\n' + s : s, md.flags.includes('module')); } } }
else if (mode === 'corpus') { const [root, man, jv] = a; for (const l of fs.readFileSync(man, 'utf8').split('\n')) { if (!l || l[0] === '#' || l.startsWith('id\t')) continue; const [id, origin, rel, , goal, , neg] = l.split('\t'); if (goal === 'raw' || goal === 'json' || (neg && neg !== '-')) continue; one(id + '|' + rel, fs.readFileSync(path.join(origin === 'test262' ? root : jv, rel), 'utf8'), goal === 'module'); } }
else if (mode === 'files') { for (const f of a) one(path.basename(f), fs.readFileSync(f, 'utf8'), false); }
else if (mode === 'probes') { const t = parse(fs.readFileSync(a[0], 'utf8'), false); for (const st of t.body) { const e = st.type === 'ExpressionStatement' ? st.expression : null; if (e && e.type === 'CallExpression' && e.callee.name === 'tt') one(e.arguments[0].value, e.arguments[1].value, false); } }
else if (mode === 'vectors') { for (const l of fs.readFileSync(a[0], 'utf8').split('\n').slice(1)) { if (!l) continue; const [p, id, s] = l.split('\t'); one(p + '|' + id, s, false); } }
fs.writeFileSync(out + '-fix-hits.tsv', hits.join('\n') + (hits.length ? '\n' : ''));
console.log(JSON.stringify(sum));
