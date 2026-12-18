// RB-14 (SJL-15.5 B-1 redo), reader tests-and-moves, paper only: reach scan of commit 3c's rows (FF1 strictness,
// FF4 separate variable environment, FF6 function kinds) over the e-step populations of the pinned test262 (ccaac100,
// tar sha256 f58ce791...), the step-d snippets (snippets-d-82), the B-1 probes (b1probes-86) and the bundle's probes,
// with node v22's bundled acorn. A restatement of ECMA-262's rules (FunctionDeclarationInstantiation, ContainsExpression,
// Directive Prologues, class code is strict code), not the library: it decides nothing.
// Run: node --expose-internals scan3c.js <mode> <args...>
//   mode t262 <suite-root> <out-dir>      (the three e-step trees)
//   mode files <out-tsv> <file.js>...    (snippets: each file a Script)
//   mode probes <out-tsv> <probes.js>... (tt(id, source) lines: each source a Script)
// Classes, per function (a function, arrow, method, accessor; eval string literals parsed as Script and scanned too):
//   PE    the parameters contain an expression (ContainsExpression: a default or a computed key) = model FF4 true
//   PEV   PE, and a body var-scoped name (var or top-level function declaration) equals a parameter name
//   PEVC  PEV, and a function or arrow in the parameters names that shared name (the V010 shape: observable)
//   PEA   PE, and the body declares var `arguments` (VisitBlock L98's branch, proxy and model agree)
//   NSX   non-simple list with no parameter expression (proxy !HasSimpleParameterList true, model FF4 false)
//   NSXA  NSX and the body declares var `arguments` (the proxy site VisitBlock L98 differs from the model's FF4)
//   AFN   an arrow with a non-simple list holding a function declaration named `arguments` or `eval` (L732/L839)
//   AFNX  AFN with no parameter expression (proxy and model differ there)
//   DIRF  a function body with a Use Strict Directive
//   DIRP  a Script with a Use Strict Directive of its own (the e-step onlyStrict prologue counted apart)
//   PDIR  a parenthesised or otherwise non-directive "use strict" string statement at the head of a body or Script
//   PDIRS a non-directive "use strict" statement followed, in the same statement list, by a real directive-shaped string
//   ESCD  a directive whose raw text is "use strict" with an escape (not a Use Strict Directive)
//   CKF   a non-arrow function (own this) written in a class's computed key in sloppy code (R3 compiles the key sloppy)
//   CKA   any function or arrow written in a class's computed key in sloppy code
//   ASY GEN AGN AAR  async function, generator, async generator, async arrow (FF6 kinds)
//   ACC   getter or setter (method kinds)
'use strict';
const fs = require('fs');
const path = require('path');
const acorn = require('internal/deps/acorn/acorn/dist/acorn');

const CLASSES = ['PE', 'PEV', 'PEVC', 'PEA', 'NSX', 'NSXA', 'AFN', 'AFNX', 'DIRF', 'DIRP', 'PDIR', 'PDIRS', 'ESCD', 'CKF', 'CKA', 'ASY', 'GEN', 'AGN', 'AAR', 'ACC'];

function parse(code, module) {
  try { return acorn.parse(code, { ecmaVersion: 'latest', sourceType: module ? 'module' : 'script', allowHashBang: true }); }
  catch (e) { return null; }
}
const isFn = (n) => n && (n.type === 'FunctionDeclaration' || n.type === 'FunctionExpression' || n.type === 'ArrowFunctionExpression');
function children(n) {
  const out = [];
  for (const k of Object.keys(n)) {
    if (k === 'parent') continue;
    const v = n[k];
    if (Array.isArray(v)) { for (const x of v) if (x && typeof x.type === 'string') out.push(x); }
    else if (v && typeof v.type === 'string') out.push(v);
  }
  return out;
}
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
function containsExpression(p) {
  if (!p) return false;
  switch (p.type) {
    case 'Identifier': return false;
    case 'AssignmentPattern': return true;
    case 'ObjectPattern': return p.properties.some((q) => q.type === 'RestElement' ? containsExpression(q.argument) : (q.computed || containsExpression(q.value)));
    case 'ArrayPattern': return p.elements.some(containsExpression);
    case 'RestElement': return containsExpression(p.argument);
    default: return false;
  }
}
// VarDeclaredNames of a function body, plus its top-level function declarations (VarScopedDeclarations' functions).
function bodyVarNames(body) {
  const out = new Set();
  if (!body || body.type !== 'BlockStatement') return out;
  for (const s of body.body) if (s.type === 'FunctionDeclaration' && s.id) out.add(s.id.name);
  (function w(n) {
    if (!n || typeof n.type !== 'string' || isFn(n) || n.type === 'ClassDeclaration' || n.type === 'ClassExpression') return;
    if (n.type === 'VariableDeclaration' && n.kind === 'var') for (const d of n.declarations) for (const nm of patternNames(d.id, [])) out.add(nm);
    for (const c of children(n)) w(c);
  })(body);
  return out;
}
function namesIn(n, name) {
  let hit = false;
  (function w(x) { if (hit || !x || typeof x.type !== 'string') return; if (x.type === 'Identifier' && x.name === name) { hit = true; return; } for (const c of children(x)) w(c); })(n);
  return hit;
}
function fnsIn(n) {
  const out = [];
  (function w(x) { if (!x || typeof x.type !== 'string') return; if (isFn(x)) out.push(x); for (const c of children(x)) w(c); })(n);
  return out;
}
const USE_STRICT_RE = /^(['"])use strict\1$/;
// Prologue reading of one statement list: returns {dir, pdir, pdirs, escd}.
function prologue(list, source) {
  const r = { dir: false, pdir: false, pdirs: false, escd: false };
  let inPrologue = true; let sawNonDirective = false;
  for (const s of list) {
    if (s.type !== 'ExpressionStatement') break;
    const e = s.expression;
    const isStr = e.type === 'Literal' && typeof e.value === 'string';
    if (!isStr) break;
    if (typeof s.directive === 'string' && inPrologue) {
      const raw = source.slice(e.start, e.end);
      if (USE_STRICT_RE.test(raw)) { if (sawNonDirective) r.pdirs = true; else r.dir = true; }
      else if (e.value === 'use strict') r.escd = true;
    } else {
      // A string statement that is not a directive: parenthesised (acorn gives no directive for it).
      inPrologue = false; sawNonDirective = true;
      if (e.value === 'use strict') r.pdir = true;
    }
  }
  return r;
}

function analyse(tree, source, counts, depth, strictScript) {
  const bump = (k) => { counts[k] = (counts[k] || 0) + 1; };
  if (tree.type === 'Program') {
    const p = prologue(tree.body, source);
    if (p.dir) bump('DIRP');
    if (p.pdir) bump('PDIR');
    if (p.pdirs) bump('PDIRS');
    if (p.escd) bump('ESCD');
  }
  function visit(n, strict, inClassKey) {
    if (!n || typeof n.type !== 'string') return;
    if (n.type === 'Program') {
      const p = prologue(n.body, source);
      strict = strict || p.dir;
    }
    if (n.type === 'ClassDeclaration' || n.type === 'ClassExpression') {
      if (n.superClass) visit(n.superClass, true, false);
      for (const m of n.body.body) {
        if (m.computed && m.key) {
          if (!strict) for (const f of fnsIn(m.key)) { bump('CKA'); if (f.type !== 'ArrowFunctionExpression') bump('CKF'); }
          visit(m.key, true, true);
        }
        if (m.value) visit(m.value, true, false);
        if (m.type === 'StaticBlock') for (const s of m.body) visit(s, true, false);
        if (m.kind === 'get' || m.kind === 'set') bump('ACC');
      }
      return;
    }
    if (n.type === 'Property' && (n.kind === 'get' || n.kind === 'set')) bump('ACC');
    if (isFn(n)) {
      const simple = n.params.every((p) => p.type === 'Identifier');
      const pe = n.params.some(containsExpression);
      const pnames = new Set(); for (const p of n.params) for (const nm of patternNames(p, [])) pnames.add(nm);
      const vnames = bodyVarNames(n.body);
      const shared = [...vnames].filter((x) => pnames.has(x));
      if (pe) bump('PE');
      if (pe && shared.length) {
        bump('PEV');
        const pfns = []; for (const p of n.params) pfns.push(...fnsIn(p));
        if (pfns.some((f) => shared.some((nm) => namesIn(f, nm)))) bump('PEVC');
      }
      if (pe && vnames.has('arguments')) bump('PEA');
      if (!simple && !pe && shared.length) bump('NSX');
      if (!simple && !pe && vnames.has('arguments')) bump('NSXA');
      if (n.type === 'ArrowFunctionExpression' && !simple && n.body.type === 'BlockStatement') {
        let afn = false;
        (function w(x) { if (!x || typeof x.type !== 'string') return; if (x.type === 'FunctionDeclaration' && x.id && (x.id.name === 'arguments' || x.id.name === 'eval')) afn = true; if (isFn(x) && x.type !== 'FunctionDeclaration') return; if (x.type === 'FunctionDeclaration') return; for (const c of children(x)) w(c); })(n.body);
        if (afn) { bump('AFN'); if (!pe) bump('AFNX'); }
      }
      if (n.async && n.generator) bump('AGN'); else if (n.async && n.type === 'ArrowFunctionExpression') bump('AAR'); else if (n.async) bump('ASY'); else if (n.generator) bump('GEN');
      let fstrict = strict;
      if (n.body.type === 'BlockStatement') {
        const p = prologue(n.body.body, source);
        if (p.dir) { bump('DIRF'); fstrict = true; }
        if (p.pdir) bump('PDIR');
        if (p.pdirs) bump('PDIRS');
        if (p.escd) bump('ESCD');
      }
      for (const p of n.params) visit(p, fstrict, false);
      visit(n.body, fstrict, false);
      return;
    }
    if (n.type === 'CallExpression' && n.callee.type === 'Identifier' && n.callee.name === 'eval' && depth < 3) {
      const a = n.arguments[0];
      const src = a && a.type === 'Literal' && typeof a.value === 'string' ? a.value : (a && a.type === 'TemplateLiteral' && a.expressions.length === 0 ? a.quasis[0].value.cooked : null);
      if (src != null) { const t = parse(src, false); if (t) { const sub = {}; analyse(t, src, sub, depth + 1, strict); for (const k of Object.keys(sub)) counts['eval:' + k] = (counts['eval:' + k] || 0) + sub[k]; } }
    }
    for (const c of children(n)) visit(c, strict, inClassKey);
  }
  visit(tree, strictScript, false);
}

function meta(src) {
  const m = /\/\*---([\s\S]*?)---\*\//.exec(src);
  const b = m ? m[1] : '';
  const fl = /^flags:\s*\[([^\]]*)\]/m.exec(b);
  return { flags: fl ? fl[1].split(',').map((s) => s.trim()) : [], negative: /^negative:/m.test(b) };
}
function listJs(dir) {
  const out = [];
  for (const e of fs.readdirSync(dir, { withFileTypes: true })) {
    const p = path.join(dir, e.name);
    if (e.isDirectory()) out.push(...listJs(p));
    else if (e.isFile() && e.name.endsWith('.js') && !e.name.endsWith('_FIXTURE.js')) out.push(p);
  }
  return out.sort();
}
function row(name, counts, extra) {
  return [name, extra, ...CLASSES.map((k) => (counts[k] || 0) + '/' + (counts['eval:' + k] || 0))].join('\t');
}

const [mode, ...args] = process.argv.slice(2);
if (mode === 't262') {
  const [root, outDir] = args;
  fs.mkdirSync(outDir, { recursive: true });
  const POPS = {
    'e-eval-neg': ['test/language/eval-code'],
    'e-annexb-neg': ['test/annexB'],
    'e-class-neg': ['test/language/statements/class/elements', 'test/language/expressions/class/elements'],
  };
  const lines = ['pop\tpath\tflags\t' + CLASSES.join('\t')];
  const summary = {};
  for (const [pop, dirs] of Object.entries(POPS)) {
    const s = { files: 0, parsed: 0, onlyStrict: 0, module: 0, raw: 0, files_by_class: {} };
    for (const d of dirs) for (const f of listJs(path.join(root, d))) {
      const src = fs.readFileSync(f, 'utf8');
      if (/\$262\s*\.\s*(agent|IsHTMLDDA|AbstractModuleSource)\b/.test(src)) continue; // rb2a escan.js's exclusion rule, as scan3a.js and scan3b.js
      const md = meta(src);
      const rel = path.relative(root, f);
      s.files++;
      const isModule = md.flags.includes('module');
      if (md.flags.includes('onlyStrict')) s.onlyStrict++;
      if (isModule) s.module++;
      if (md.flags.includes('raw')) s.raw++;
      const strictPrologue = md.flags.includes('onlyStrict') && !md.flags.includes('raw');
      const t = parse(strictPrologue ? '"use strict";\n' + src : src, isModule);
      if (!t) { lines.push([pop, rel, md.flags.join(',') + (md.negative ? ',negative' : '') + ',unparsed'].join('\t')); continue; }
      s.parsed++;
      const counts = {};
      analyse(t, strictPrologue ? '"use strict";\n' + src : src, counts, 0, isModule);
      if (strictPrologue && counts.DIRP) counts.DIRP--; // the runner's prologue, not the test's own
      const any = CLASSES.some((k) => counts[k] || counts['eval:' + k]);
      for (const k of CLASSES) if (counts[k] || counts['eval:' + k]) s.files_by_class[k] = (s.files_by_class[k] || 0) + 1;
      if (any) lines.push(pop + '\t' + row(rel, counts, md.flags.join(',') + (md.negative ? ',negative' : '')));
    }
    summary[pop] = s;
  }
  fs.writeFileSync(path.join(outDir, 'reach3c-rows.tsv'), lines.join('\n') + '\n');
  fs.writeFileSync(path.join(outDir, 'reach3c-summary.json'), JSON.stringify(summary, null, 1) + '\n');
  console.log(JSON.stringify(summary));
} else if (mode === 'files' || mode === 'probes') {
  const [out, ...files] = args;
  const lines = ['name\tnote\t' + CLASSES.join('\t')];
  for (const f of files) {
    const src = fs.readFileSync(f, 'utf8');
    if (mode === 'files') {
      const t = parse(src, false);
      const counts = {};
      if (t) analyse(t, src, counts, 0, false);
      lines.push(row(path.basename(f), counts, t ? 'parsed' : 'unparsed'));
    } else {
      const t = parse(src, false);
      if (!t) { lines.push(path.basename(f) + '\tunparsed'); continue; }
      for (const s of t.body) {
        const e = s.type === 'ExpressionStatement' ? s.expression : null;
        if (!e || e.type !== 'CallExpression' || e.callee.name !== 'tt' || e.arguments.length < 2) continue;
        const id = e.arguments[0].value; const code = e.arguments[1].value;
        const pt = parse(code, false);
        const counts = {};
        if (pt) analyse(pt, code, counts, 0, false);
        lines.push(row(id, counts, pt ? 'parsed' : 'unparsed'));
      }
    }
  }
  fs.writeFileSync(out, lines.join('\n') + '\n');
}

// mode corpus <suite-root> <manifest> <a-rows.tsv> <out-tsv>: step a's K population (test262 origin only), each accepted
// K row's input scanned as its variant compiles it (strict: the manifest's prologue; module: Module goal).
if (mode === 'corpus') {
  const [root, manifest, aRows, out] = args;
  const k = new Map();
  for (const l of fs.readFileSync(aRows, 'utf8').split('\n')) {
    const m = /^a\|K\|([^|\t]+)\|([a-z]+)\t([a-z]+)/.exec(l);
    if (m) k.set(m[1] + '|' + m[2], m[3]);
  }
  const files = {}; const rowsBy = {}; let scanned = 0;
  const rare = [];
  for (const l of fs.readFileSync(manifest, 'utf8').split('\n')) {
    if (!l || l[0] === '#' || l.startsWith('id\t')) continue;
    const [id, origin, p, , goal, variants] = l.split('\t');
    if (origin !== 'test262') continue;
    const src = fs.readFileSync(path.join(root, p), 'utf8');
    for (const v of variants.split(',')) {
      const outcome = k.get(id + '|' + v);
      if (outcome !== 'accepted') continue;
      const text = v === 'strict' ? '"use strict";\n' + src : src;
      const t = parse(text, v === 'module');
      if (!t) { rowsBy['unparsed-by-acorn'] = (rowsBy['unparsed-by-acorn'] || 0) + 1; continue; }
      scanned++;
      const counts = {};
      analyse(t, text, counts, 0, v === 'module');
      if (v === 'strict' && counts.DIRP) counts.DIRP--;
      for (const c of CLASSES) if (counts[c] || counts['eval:' + c]) { rowsBy[c + '|' + v] = (rowsBy[c + '|' + v] || 0) + 1; (files[c] = files[c] || new Set()).add(id); }
      for (const c of ['PEV', 'PEVC', 'NSX', 'NSXA', 'AFN', 'AFNX', 'ESCD', 'CKF', 'CKA', 'PDIR', 'PDIRS', 'DIRP']) if (counts[c] || counts['eval:' + c]) rare.push([c, v, id, p].join('\t'));
    }
  }
  const lines = ['class\tvariant\tK-accepted rows'];
  for (const key of Object.keys(rowsBy).sort()) lines.push(key.replace('|', '\t') + '\t' + rowsBy[key]);
  lines.push('# inputs per class: ' + CLASSES.map((c) => c + '=' + (files[c] ? files[c].size : 0)).join(' '));
  lines.push('# K-accepted test262 rows scanned: ' + scanned);
  fs.writeFileSync(out, lines.concat(rare.map((r) => '# rare\t' + r)).join('\n') + '\n');
  console.log(lines.slice(-2).join('\n'));
}
