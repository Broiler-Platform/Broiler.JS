// RB-2c (SJL-15.5 B-1 redo), paper only: reach scan of commit 3b's mechanisms over the three e-step populations of the
// pinned test262 (ccaac100, tar sha256 f58ce791...) and its harness, with node v22's bundled acorn. Written 2026-12-11.
// Run: node --expose-internals scan3b.js <suite-root> <out-dir>
// A restatement of the scoping rules the reach classes need (ECMA-262 scoping, B.3.2.1, B.3.2.2, B.3.5), not the
// library: it decides nothing. Reach classes (design-3b.md section 9.5):
//   AL    a Script Annex B alias (B.3.2.2 with its conflict rule, B.3.5 for catch parameters) that no top-level var or
//         function declaration of the Script binds, so the model answers its references Global (RS3 + the B-1c2s fix);
//   ALR   a reference to such an alias (AL-S at Script level, AL-F inside a function);
//   ALE   ALR with a Script-level direct eval in the file (the failing shape of B-1c2r's 16 rows);
//   ALX   ALR inside a sloppy function (or arrow) that holds its own direct eval, or below one (TryResolveEvalShadow's
//         outer-binding guard, change (b)); ALU the update/delete forms of ALX (the latent shape, R-3b-8);
//   WR    a reference under a `with` (RS2's With entries); WE a direct eval call under a `with`; WA a direct eval under a
//         `with` whose string argument names `arguments` (eval code's Inherited `arguments`);
//   HA    a Function / new Function call with a parameter list (host argument names, IsHostArgumentName);
//   UD    a reference `undefined` or `eval` (not a callee) in a sloppy function holding a direct eval, or under `with`;
//   IA    a direct eval whose string argument names `arguments` (anywhere).
'use strict';
const fs = require('fs');
const path = require('path');
const acorn = require('internal/deps/acorn/acorn/dist/acorn');

const [suiteRoot, outDir] = process.argv.slice(2);
fs.mkdirSync(outDir, { recursive: true });
const POPS = {
  'e-eval-neg': ['test/language/eval-code'],
  'e-annexb-neg': ['test/annexB'],
  'e-class-neg': ['test/language/statements/class/elements', 'test/language/expressions/class/elements'],
};
function listJs(dir) {
  const out = [];
  for (const e of fs.readdirSync(dir, { withFileTypes: true })) {
    const p = path.join(dir, e.name);
    if (e.isDirectory()) out.push(...listJs(p));
    else if (e.isFile() && e.name.endsWith('.js') && !e.name.endsWith('_FIXTURE.js')) out.push(p);
  }
  return out.sort();
}
function meta(src) {
  const m = /\/\*---([\s\S]*?)---\*\//.exec(src);
  const b = m ? m[1] : '';
  const fl = /^flags:\s*\[([^\]]*)\]/m.exec(b);
  const flags = fl ? fl[1].split(',').map((s) => s.trim()) : [];
  const inc = /^includes:\s*\[([^\]]*)\]/m.exec(b);
  return { flags, negative: /^negative:/m.test(b), includes: inc ? inc[1].split(',').map((s) => s.trim()).filter(Boolean) : [] };
}
function parse(code, module) {
  try { return acorn.parse(code, { ecmaVersion: 'latest', sourceType: module ? 'module' : 'script', allowHashBang: true }); }
  catch (e) { return null; }
}
const isFn = (n) => n && (n.type === 'FunctionDeclaration' || n.type === 'FunctionExpression' || n.type === 'ArrowFunctionExpression');
const EXCLUDE_CAP = /\$262\s*\.\s*(agent|IsHTMLDDA|AbstractModuleSource)\b/; // rb2a escan.js's rule, as scan3a.js (the populations' counts)
const isClass = (n) => n && (n.type === 'ClassDeclaration' || n.type === 'ClassExpression');
const hasUseStrict = (body) => body && Array.isArray(body) && body.some((s, i) => s.directive === 'use strict' && body.slice(0, i).every((t) => t.directive));
const isDirectEval = (n) => n.type === 'CallExpression' && !n.optional && n.callee.type === 'Identifier' && n.callee.name === 'eval';
function patternNames(p, out) {
  if (!p) return out;
  switch (p.type) {
    case 'Identifier': out.push(p.name); break;
    case 'ObjectPattern': for (const q of p.properties) patternNames(q.type === 'RestElement' ? q.argument : q.value, out); break;
    case 'ArrayPattern': for (const q of p.elements) patternNames(q, out); break;
    case 'RestElement': patternNames(p.argument, out); break;
    case 'AssignmentPattern': patternNames(p.left, out); break;
  }
  return out;
}
function strArg(n) {
  const a = n.arguments && n.arguments[0];
  if (!a) return null;
  if (a.type === 'Literal' && typeof a.value === 'string') return a.value;
  if (a.type === 'TemplateLiteral' && a.expressions.length === 0) return a.quasis[0].value.cooked;
  return null;
}
function namesArguments(src) {
  const t = parse(src, false);
  if (!t) return /\barguments\b/.test(src);
  let hit = false;
  (function w(n) { if (hit || !n || typeof n.type !== 'string') return; if (n.type === 'Identifier' && n.name === 'arguments') { hit = true; return; } for (const k of Object.keys(n)) { const v = n[k]; if (Array.isArray(v)) v.forEach(w); else if (v && typeof v.type === 'string') w(v); } })(t);
  return hit;
}

// Scope objects: {kind: 'script'|'function'|'block'|'catch'|'class'|'with', parent, names:Set, lexical:Set, node,
// strict, isArrow, ownEval, simpleCatch}
function analyse(tree, strictProgram) {
  const res = { AL: new Set(), ALR: 0, ALS: 0, ALF: 0, ALE: 0, ALX: 0, ALU: 0, WR: 0, WE: 0, WA: 0, HA: 0, UD: 0, IA: 0, scriptEval: false, withs: 0 };
  const script = { kind: 'script', parent: null, names: new Set(), lexical: new Set(), strict: strictProgram, node: tree };
  // pass 1: build scopes and declarations
  const scopeOf = new Map();
  const blockFns = []; // [fnNode, declaring scope]
  function declareVar(sc, name) { let s = sc; while (s.kind !== 'function' && s.kind !== 'script') s = s.parent; s.names.add(name); }
  function visit(n, sc) {
    if (!n || typeof n.type !== 'string') return;
    if (isFn(n)) {
      if (n.type === 'FunctionDeclaration' && n.id) {
        const parentKind = sc.kind;
        if (parentKind === 'function' || parentKind === 'script') sc.names.add(n.id.name);
        else { sc.lexical.add(n.id.name); if (!n.async && !n.generator) blockFns.push([n, sc]); }
      }
      const strict = sc.strict || (n.body.type === 'BlockStatement' && hasUseStrict(n.body.body));
      const fsc = { kind: 'function', parent: sc, names: new Set(), lexical: new Set(), node: n, strict, isArrow: n.type === 'ArrowFunctionExpression', ownEval: false, params: [] };
      if (n.type === 'FunctionExpression' && n.id) { const nsc = { kind: 'block', parent: sc, names: new Set(), lexical: new Set([n.id.name]), strict }; fsc.parent = nsc; }
      for (const p of n.params) { patternNames(p, fsc.params); for (const nm of patternNames(p, [])) fsc.names.add(nm); }
      if (!fsc.isArrow) fsc.names.add('arguments');
      scopeOf.set(n, fsc);
      for (const p of n.params) visitPattern(p, fsc);
      if (n.body.type === 'BlockStatement') { scopeOf.set(n.body, fsc); for (const s of n.body.body) visit(s, fsc); }
      else visit(n.body, fsc);
      return;
    }
    if (isClass(n)) {
      const csc = { kind: 'class', parent: sc, names: new Set(), lexical: new Set(n.id ? [n.id.name] : []), strict: true, node: n };
      if (n.type === 'ClassDeclaration' && n.id) sc.lexical.add(n.id.name);
      scopeOf.set(n, csc);
      if (n.superClass) visit(n.superClass, csc);
      for (const m of n.body.body) { if (m.computed && m.key) visit(m.key, csc); if (m.value) visit(m.value, csc); if (m.type === 'StaticBlock') { const ssc = { kind: 'function', parent: csc, names: new Set(), lexical: new Set(), strict: true, node: m, isArrow: false, ownEval: false, params: [] }; scopeOf.set(m, ssc); for (const s of m.body) visit(s, ssc); } }
      return;
    }
    switch (n.type) {
      case 'VariableDeclaration': {
        for (const d of n.declarations) {
          const nm = patternNames(d.id, []);
          if (n.kind === 'var') nm.forEach((x) => declareVar(sc, x)); else nm.forEach((x) => sc.lexical.add(x));
          visitPattern(d.id, sc); if (d.init) visit(d.init, sc);
        }
        return;
      }
      case 'BlockStatement': case 'StaticBlock': {
        const b = { kind: 'block', parent: sc, names: new Set(), lexical: new Set(), strict: sc.strict, node: n };
        scopeOf.set(n, b); for (const s of n.body) visit(s, b); return;
      }
      case 'SwitchStatement': {
        visit(n.discriminant, sc);
        const b = { kind: 'block', parent: sc, names: new Set(), lexical: new Set(), strict: sc.strict, node: n };
        scopeOf.set(n, b); for (const c of n.cases) { if (c.test) visit(c.test, b); for (const s of c.consequent) visit(s, b); } return;
      }
      case 'IfStatement': {
        visit(n.test, sc);
        for (const br of [n.consequent, n.alternate]) {
          if (!br) continue;
          if (br.type === 'FunctionDeclaration') { const b = { kind: 'block', parent: sc, names: new Set(), lexical: new Set(), strict: sc.strict, node: br }; visit(br, b); }
          else visit(br, sc);
        }
        return;
      }
      case 'ForStatement': case 'ForInStatement': case 'ForOfStatement': {
        const b = { kind: 'block', parent: sc, names: new Set(), lexical: new Set(), strict: sc.strict, node: n };
        scopeOf.set(n, b);
        const init = n.type === 'ForStatement' ? n.init : n.left;
        if (init) visit(init, b);
        if (n.test) visit(n.test, b); if (n.update) visit(n.update, b); if (n.right) visit(n.right, b);
        visit(n.body, b); return;
      }
      case 'TryStatement': {
        visit(n.block, sc);
        if (n.handler) {
          const c = { kind: 'catch', parent: sc, names: new Set(), lexical: new Set(), strict: sc.strict, node: n.handler, simpleCatch: !n.handler.param || n.handler.param.type === 'Identifier' };
          if (n.handler.param) { patternNames(n.handler.param, []).forEach((x) => c.lexical.add(x)); visitPattern(n.handler.param, c); }
          scopeOf.set(n.handler, c);
          const b = { kind: 'block', parent: c, names: new Set(), lexical: new Set(), strict: sc.strict, node: n.handler.body };
          scopeOf.set(n.handler.body, b); for (const s of n.handler.body.body) visit(s, b);
        }
        if (n.finalizer) visit(n.finalizer, sc);
        return;
      }
      case 'WithStatement': {
        visit(n.object, sc);
        const w = { kind: 'with', parent: sc, names: new Set(), lexical: new Set(), strict: sc.strict, node: n };
        scopeOf.set(n, w); visit(n.body, w); return;
      }
      case 'LabeledStatement': visit(n.body, sc); return;
      case 'CallExpression': {
        if (isDirectEval(n)) { let s = sc; while (s && s.kind !== 'function' && s.kind !== 'script') s = s.parent; if (s && !sc.strict) { if (s.kind === 'function') s.ownEval = true; else res.scriptEval = true; } }
        break;
      }
    }
    for (const k of Object.keys(n)) {
      if (k === 'type' || k === 'start' || k === 'end') continue;
      const v = n[k];
      if (Array.isArray(v)) v.forEach((x) => visit(x, sc)); else if (v && typeof v.type === 'string') visit(v, sc);
    }
  }
  function visitPattern(p, sc) {
    if (!p) return;
    if (p.type === 'AssignmentPattern') { visitPattern(p.left, sc); visit(p.right, sc); }
    else if (p.type === 'ObjectPattern') for (const q of p.properties) { if (q.type === 'RestElement') visitPattern(q.argument, sc); else { if (q.computed) visit(q.key, sc); visitPattern(q.value, sc); } }
    else if (p.type === 'ArrayPattern') p.elements.forEach((q) => visitPattern(q, sc));
    else if (p.type === 'RestElement') visitPattern(p.argument, sc);
  }
  scopeOf.set(tree, script);
  for (const s of tree.body) visit(s, script);
  // Annex B aliases (B.3.2.1 in functions, B.3.2.2 in a Script), conflict rule restated
  for (const [fn, declSc] of blockFns) {
    if (declSc.strict) continue;
    const name = fn.id.name;
    let s = declSc.parent, ok = true;
    while (s && s.kind !== 'function' && s.kind !== 'script') {
      if (s.lexical.has(name) && !(s.kind === 'catch' && s.simpleCatch)) { ok = false; break; }
      s = s.parent;
    }
    if (!ok || !s) continue;
    if (s.lexical.has(name)) continue;
    if (s.kind === 'function') { if (s.params.includes(name) || name === 'arguments') continue; s.names.add(name); }
    else { if (!s.names.has(name)) res.AL.add(name); s.aliasNames = s.aliasNames || new Set(); s.aliasNames.add(name); }
  }
  // pass 2: references
  function resolve(name, sc) {
    // returns {target: scope|null, crossedEvalFn: bool, underWith: bool}
    let s = sc, crossedEval = false, underWith = false;
    while (s) {
      if (s.kind === 'with') { underWith = true; s = s.parent; continue; }
      if (s.names.has(name) || s.lexical.has(name) || (s.aliasNames && s.aliasNames.has(name))) return { target: s, crossedEval, underWith };
      if (s.kind === 'function' && s.ownEval && !s.strict) crossedEval = true;
      s = s.parent;
    }
    return { target: null, crossedEval, underWith };
  }
  function ref(id, sc, form, isCallee) {
    const r = resolve(id.name, sc);
    if (r.underWith) res.WR++;
    if (r.target === script && res.AL.has(id.name)) {
      res.ALR++;
      let s = sc; while (s && s.kind !== 'function' && s.kind !== 'script') s = s.parent;
      if (s === script) res.ALS++; else res.ALF++;
      if (res.scriptEval) res.ALE++;
      if (r.crossedEval) { res.ALX++; if (form === 'update' || form === 'delete') res.ALU++; }
    }
    if ((id.name === 'undefined' || (id.name === 'eval' && !isCallee)) && (r.crossedEval || r.underWith) && !r.target) res.UD++;
  }
  function walk(n, sc) {
    if (!n || typeof n.type !== 'string') return;
    const own = scopeOf.get(n);
    if (own && own !== sc && n !== tree) {
      if (isFn(n)) { for (const p of n.params) walkPattern(p, own); if (n.body.type === 'BlockStatement') n.body.body.forEach((x) => walk(x, own)); else walk(n.body, own); return; }
      if (isClass(n)) { if (n.superClass) walk(n.superClass, own); for (const m of n.body.body) { if (m.computed && m.key) walk(m.key, own); if (m.value) walk(m.value, own); if (m.type === 'StaticBlock') { const ss = scopeOf.get(m); m.body.forEach((x) => walk(x, ss)); } } return; }
      if (n.type === 'WithStatement') { res.withs++; walk(n.object, sc); walk(n.body, own); return; }
      if (n.type === 'CatchClause') { if (n.param) walkPattern(n.param, own); const bs = scopeOf.get(n.body); n.body.body.forEach((x) => walk(x, bs)); return; }
      sc = own;
    }
    switch (n.type) {
      case 'Identifier': ref(n, sc, 'read', false); return;
      case 'FunctionDeclaration': return;
      case 'MemberExpression': walk(n.object, sc); if (n.computed) walk(n.property, sc); return;
      case 'Property': if (n.computed) walk(n.key, sc); if (n.shorthand && n.value.type === 'Identifier') ref(n.value, sc, 'read', false); else walk(n.value, sc); return;
      case 'PropertyDefinition': case 'MethodDefinition': if (n.computed) walk(n.key, sc); if (n.value) walk(n.value, sc); return;
      case 'LabeledStatement': walk(n.body, sc); return;
      case 'BreakStatement': case 'ContinueStatement': case 'MetaProperty': return;
      case 'VariableDeclaration': for (const d of n.declarations) { walkPattern(d.id, sc); if (d.init) walk(d.init, sc); } return;
      case 'UpdateExpression': if (n.argument.type === 'Identifier') { ref(n.argument, sc, 'update', false); return; } break;
      case 'UnaryExpression': if (n.operator === 'delete' && n.argument.type === 'Identifier') { ref(n.argument, sc, 'delete', false); return; } break;
      case 'AssignmentExpression': if (n.left.type === 'Identifier') { ref(n.left, sc, n.operator === '=' ? 'write' : 'update', false); walk(n.right, sc); return; } walkTarget(n.left, sc); walk(n.right, sc); return;
      case 'ForInStatement': case 'ForOfStatement': { const b = scopeOf.get(n) || sc; if (n.left.type === 'VariableDeclaration') walk(n.left, b); else walkTarget(n.left, b); walk(n.right, b); walk(n.body, b); return; }
      case 'CallExpression': {
        if (isDirectEval(n)) {
          ref(n.callee, sc, 'call', true);
          const r = resolve('eval', sc);
          const src = strArg(n);
          const names = src != null && namesArguments(src);
          if (r.underWith) { res.WE++; if (names) res.WA++; }
          if (names) res.IA++;
          n.arguments.forEach((a) => walk(a, sc));
          return;
        }
        const c = n.callee;
        if ((c.type === 'Identifier' && c.name === 'Function') && n.arguments.length >= 2) res.HA++;
        break;
      }
      case 'NewExpression': { const c = n.callee; if (c.type === 'Identifier' && c.name === 'Function' && n.arguments.length >= 2) res.HA++; break; }
    }
    for (const k of Object.keys(n)) {
      if (k === 'type' || k === 'start' || k === 'end') continue;
      const v = n[k];
      if (Array.isArray(v)) v.forEach((x) => walk(x, sc)); else if (v && typeof v.type === 'string') walk(v, sc);
    }
  }
  function walkPattern(p, sc) {
    if (!p) return;
    if (p.type === 'AssignmentPattern') { walkPattern(p.left, sc); walk(p.right, sc); }
    else if (p.type === 'ObjectPattern') for (const q of p.properties) { if (q.type === 'RestElement') walkPattern(q.argument, sc); else { if (q.computed) walk(q.key, sc); walkPattern(q.value, sc); } }
    else if (p.type === 'ArrayPattern') p.elements.forEach((q) => walkPattern(q, sc));
    else if (p.type === 'RestElement') walkPattern(p.argument, sc);
  }
  function walkTarget(p, sc) {
    if (!p) return;
    if (p.type === 'Identifier') ref(p, sc, 'write', false);
    else if (p.type === 'AssignmentPattern') { walkTarget(p.left, sc); walk(p.right, sc); }
    else if (p.type === 'ObjectPattern') for (const q of p.properties) { if (q.type === 'RestElement') walkTarget(q.argument, sc); else { if (q.computed) walk(q.key, sc); walkTarget(q.value, sc); } }
    else if (p.type === 'ArrayPattern') p.elements.forEach((q) => walkTarget(q, sc));
    else if (p.type === 'RestElement') walkTarget(p.argument, sc);
    else walk(p, sc);
  }
  for (const s of tree.body) walk(s, script);
  res.AL = [...res.AL];
  return res;
}

const harnessDir = path.join(suiteRoot, 'harness');
const summary = {};
const rows = [];
for (const [pop, dirs] of Object.entries(POPS)) {
  const files = dirs.flatMap((d) => listJs(path.join(suiteRoot, d))).filter((f) => !EXCLUDE_CAP.test(fs.readFileSync(f, 'utf8')));
  const agg = { files: files.length, parsed: 0, refused: 0, module: 0, raw: 0 };
  const classes = ['AL', 'ALR', 'ALS', 'ALF', 'ALE', 'ALX', 'ALU', 'WR', 'WE', 'WA', 'HA', 'UD', 'IA', 'withs'];
  for (const c of classes) agg['files_' + c] = 0;
  for (const f of files) {
    const src = fs.readFileSync(f, 'utf8');
    const m = meta(src);
    const module = m.flags.includes('module');
    if (module) agg.module++;
    if (m.flags.includes('raw')) agg.raw++;
    const strict = m.flags.includes('onlyStrict');
    const tree = parse((strict ? '"use strict";\n' : '') + src, module);
    if (!tree) { agg.refused++; rows.push([pop, path.relative(suiteRoot, f), 'REFUSED', m.negative ? 'negative' : '-'].join('\t')); continue; }
    agg.parsed++;
    if (module) { rows.push([pop, path.relative(suiteRoot, f), 'MODULE'].join('\t')); continue; }
    const r = analyse(tree, strict || hasUseStrict(tree.body));
    const hit = [];
    for (const c of classes) { const v = Array.isArray(r[c]) ? r[c].length : r[c]; if (v) { agg['files_' + c]++; hit.push(c + '=' + v); } }
    if (hit.length) rows.push([pop, path.relative(suiteRoot, f), hit.join(' '), r.AL.join(','), m.negative ? 'negative' : '-'].join('\t'));
  }
  summary[pop] = agg;
}
// harness
const hfiles = listJs(harnessDir);
const hagg = { files: hfiles.length, withAlias: [], withWith: [], withScriptEval: [], refused: [] };
for (const f of hfiles) {
  const t = parse(fs.readFileSync(f, 'utf8'), false);
  if (!t) { hagg.refused.push(path.relative(suiteRoot, f)); continue; }
  const r = analyse(t, hasUseStrict(t.body));
  if (r.AL.length) hagg.withAlias.push(path.relative(suiteRoot, f) + ':' + r.AL.join(','));
  if (r.withs) hagg.withWith.push(path.relative(suiteRoot, f));
  if (r.scriptEval) hagg.withScriptEval.push(path.relative(suiteRoot, f));
}
summary.harness = hagg;
fs.writeFileSync(path.join(outDir, 'reach3b-rows.tsv'), rows.join('\n') + '\n');
fs.writeFileSync(path.join(outDir, 'reach3b-summary.json'), JSON.stringify(summary, null, 1) + '\n');
console.log(JSON.stringify(summary, null, 1));
