// RB-14 (SJL-15.5 B-1 redo), designer, paper only: reach of commit 3c's designed change over the gated inputs, with
// node v22's bundled acorn. A restatement of ECMA-262's rules (class code is strict, FunctionDeclarationInstantiation
// steps 27-28, ContainsExpression), not the library: it decides nothing. It adds to the readers' scan3c.js (e79cda47)
// the classes the design needs and the approximate CI-11..CI-14 shapes ((lxxiii)(7)).
// Run: node --expose-internals scan3c-design.js <mode> ...
//   t262 <suite-root> <out-prefix>        the three e-step trees (rb2a escan.js's exclusion rule; onlyStrict as a prologue)
//   files <out-prefix> <file.js>...        each file a Script (snippets)
//   probes <out-prefix> <probes.js>...     tt(id, source) lines: each source a Script
//   vectors <out-prefix> <scripts.tsv>     dump_vectors.py's TSV: each script a Script
// Classes, per function, arrow, method or accessor (an eval string literal parsed as a Script and scanned too, prefix eval:):
//   SFF   a function or arrow inside a static field's initialiser of a class written in sloppy code
//   SFFN  SFF, a non-arrow function
//   CKA   a function or arrow inside a class element's computed key, the class written in sloppy code
//   CKFN  CKA, a non-arrow function
//   SCO   SFF or CKA whose code (own body, arrows within) has a strictness-observable construct by this heuristic: `this`
//         in a non-arrow function, `arguments`, an assignment or update to an identifier the file never declares,
//         `delete` of an identifier, a direct `eval` call, `.callee` or `.caller`
//   MOV   (revision 2) a function or arrow whose strictness 3c's FF1 swap changes: class code (strict by the model) that R3
//         compiles under the surrounding sloppy IsStrictMode, tracked with two flags (the model's and R3's): R3 sets its
//         flag for the heritage, methods and accessors (forceStrictMode), constructors and, in a class with an explicit
//         constructor, instance fields (createClass), static blocks, and a function's own directive; not for computed
//         keys, static field initialisers or a constructor-less class's instance field initialisers (revision 3), nor
//         what they hold (nested classes' keys and fields included)
//   MOVN  MOV, a non-arrow function
//   MOVO  MOV with SCO's heuristic true
//   MOVE  (revision 3) MOV holding a direct eval in its own code (through arrows): its eval route follows the flag
//   MOVB  (revision 3) MOV whose body holds a function declaration in a nested block or case (Annex B copy-out)
//   FPEV  a non-arrow function with parameter expressions and a body var-scoped name (var, or top-level function)
//         equal to a parameter name: 3c's composition is non-empty (the V010 family)
//   FPEVF FPEV where the shared name is a top-level function declaration
//   APEV  an arrow with parameter expressions and such a shared name (3c seeds the body binding; R3 starts it undefined)
//   APEVR APEV where the shared name is read in the body before any assignment to it (an observable seed) [approximate:
//         first occurrence in source order is a read]
//   ASV   an arrow without parameter expressions with such a shared name (R-3c-1: R3 gives the body a fresh binding)
//   CI11  `delete arguments` whose nearest enclosing non-arrow function is none (program or eval top level, inside arrows)
//   CI12  a block-level or switch-case `function arguments` with no enclosing function, in sloppy code
//   CI13A a sloppy function or arrow with a direct eval in its body (outside nested functions) and none in its parameters,
//         whose parameters hold a function or arrow (RB-6c's C2all, approximate)
//   CI13  CI13A where the function is an arrow (C2, approximate)
//   CI14  a sloppy arrow holding a direct eval in its body, nested (through arrows only) in an arrow or function that also
//         holds a direct eval, `arguments` named in either (SI-3, approximate)
'use strict';
const fs = require('fs');
const path = require('path');
const acorn = require('internal/deps/acorn/acorn/dist/acorn');

const CLASSES = ['SFF', 'SFFN', 'CKA', 'CKFN', 'SCO', 'MOV', 'MOVN', 'MOVO', 'MOVE', 'MOVB', 'FPEV', 'FPEVF', 'APEV', 'APEVR', 'ASV', 'CI11', 'CI12', 'CI13A', 'CI13'];

function parse(code, module) {
  try { return acorn.parse(code, { ecmaVersion: 'latest', sourceType: module ? 'module' : 'script', allowHashBang: true }); }
  catch (e) { return null; }
}
const isFn = (n) => n && (n.type === 'FunctionDeclaration' || n.type === 'FunctionExpression' || n.type === 'ArrowFunctionExpression');
function children(n) {
  const out = [];
  for (const k of Object.keys(n)) {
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
    case 'AssignmentPattern': return true;
    case 'ObjectPattern': return p.properties.some((q) => q.type === 'RestElement' ? containsExpression(q.argument) : (q.computed || containsExpression(q.value)));
    case 'ArrayPattern': return p.elements.some(containsExpression);
    case 'RestElement': return containsExpression(p.argument);
    default: return false;
  }
}
// VarDeclaredNames of a function body (to the next function boundary) and its top-level function declarations.
function bodyVarNames(body) {
  const vars = new Set(); const fns = new Set();
  if (!body || body.type !== 'BlockStatement') return { vars, fns };
  for (const s of body.body) if (s.type === 'FunctionDeclaration' && s.id) fns.add(s.id.name);
  (function w(n) {
    if (!n || typeof n.type !== 'string' || isFn(n) || n.type === 'ClassDeclaration' || n.type === 'ClassExpression') return;
    if (n.type === 'VariableDeclaration' && n.kind === 'var') for (const d of n.declarations) for (const nm of patternNames(d.id, [])) vars.add(nm);
    for (const c of children(n)) w(c);
  })(body);
  return { vars, fns };
}
function fnsIn(n) {
  const out = [];
  (function w(x) { if (!x || typeof x.type !== 'string') return; if (isFn(x)) out.push(x); for (const c of children(x)) w(c); })(n);
  return out;
}
const isDirectEval = (n) => n.type === 'CallExpression' && n.callee.type === 'Identifier' && n.callee.name === 'eval';
// Whether `n` holds a direct eval outside nested non-arrow functions (arrows: through, when throughArrows).
function holdsEval(n, throughArrows) {
  let hit = false;
  (function w(x, top) {
    if (hit || !x || typeof x.type !== 'string') return;
    if (!top && isFn(x) && !(throughArrows && x.type === 'ArrowFunctionExpression')) return;
    if (isDirectEval(x)) { hit = true; return; }
    for (const c of children(x)) w(c, false);
  })(n, true);
  return hit;
}
// Revision 3: whether a function body holds a function declaration in a nested block or switch case (an Annex B
// candidate), outside nested non-arrow functions.
function holdsBlockFunction(body) {
  let hit = false;
  (function w(x, top) {
    if (hit || !x || typeof x.type !== 'string') return;
    if (!top && isFn(x) && x.type !== 'ArrowFunctionExpression') return;
    if (!top && (x.type === 'BlockStatement' || x.type === 'SwitchCase')) {
      const list = x.type === 'BlockStatement' ? x.body : x.consequent;
      if (list.some((s) => s.type === 'FunctionDeclaration')) { hit = true; return; }
    }
    for (const c of children(x)) w(c, false);
  })(body, true);
  return hit;
}
function namesIdentifier(n, name) {
  let hit = false;
  (function w(x) { if (hit || !x || typeof x.type !== 'string') return; if (x.type === 'Identifier' && x.name === name) { hit = true; return; } if (x.type === 'Literal' && typeof x.value === 'string' && x.value.indexOf(name) >= 0) { hit = true; return; } for (const c of children(x)) w(c); })(n);
  return hit;
}
// Every name the file declares anywhere (var, let, const, function, class, parameter, catch), for the SCO heuristic.
function declaredNames(tree) {
  const s = new Set();
  (function w(x) {
    if (!x || typeof x.type !== 'string') return;
    if (x.type === 'VariableDeclarator') for (const nm of patternNames(x.id, [])) s.add(nm);
    if ((x.type === 'FunctionDeclaration' || x.type === 'FunctionExpression' || x.type === 'ClassDeclaration' || x.type === 'ClassExpression') && x.id) s.add(x.id.name);
    if (isFn(x)) for (const p of x.params) for (const nm of patternNames(p, [])) s.add(nm);
    if (x.type === 'CatchClause' && x.param) for (const nm of patternNames(x.param, [])) s.add(nm);
    for (const c of children(x)) w(c);
  })(tree);
  return s;
}
const HOST = new Set(['print', 'console', 'globalThis', '$262', '$DONE', 'assert', 'Test262Error', 'undefined', 'NaN', 'Infinity']);
function strictObservable(f, declared) {
  let hit = false;
  (function w(x, ownThis) {
    if (hit || !x || typeof x.type !== 'string') return;
    if (x !== f && x.type !== 'ArrowFunctionExpression' && isFn(x)) { w(x.body, true); for (const p of x.params) w(p, true); return; }
    if (x.type === 'ThisExpression' && ownThis) { hit = true; return; }
    if (x.type === 'Identifier' && x.name === 'arguments') { hit = true; return; }
    if (x.type === 'AssignmentExpression' && x.left.type === 'Identifier' && !declared.has(x.left.name) && !HOST.has(x.left.name)) { hit = true; return; }
    if (x.type === 'UpdateExpression' && x.argument.type === 'Identifier' && !declared.has(x.argument.name)) { hit = true; return; }
    if (x.type === 'UnaryExpression' && x.operator === 'delete' && x.argument.type === 'Identifier') { hit = true; return; }
    if (isDirectEval(x)) { hit = true; return; }
    if (x.type === 'MemberExpression' && !x.computed && x.property.type === 'Identifier' && (x.property.name === 'callee' || x.property.name === 'caller')) { hit = true; return; }
    for (const c of children(x)) w(c, ownThis);
  })(f, f.type !== 'ArrowFunctionExpression');
  return hit;
}
function directivePrologue(list) {
  for (const s of list) {
    if (s.type !== 'ExpressionStatement' || typeof s.directive !== 'string') return false;
    if (s.directive === 'use strict') return true;
  }
  return false;
}
// The first occurrence of `name` in the body (source order, not into nested non-arrow functions) is a read.
function firstIsRead(body, name) {
  const occ = [];
  (function w(x, parent, key) {
    if (!x || typeof x.type !== 'string') return;
    if (x !== body && isFn(x) && x.type !== 'ArrowFunctionExpression') return;
    if (x.type === 'Identifier' && x.name === name) {
      const write = (parent && parent.type === 'AssignmentExpression' && key === 'left' && parent.operator === '=')
        || (parent && parent.type === 'VariableDeclarator' && key === 'id' && parent.init);
      const decl = parent && parent.type === 'VariableDeclarator' && key === 'id' && !parent.init;
      const fdecl = parent && parent.type === 'FunctionDeclaration' && key === 'id';
      if (!decl && !fdecl) occ.push({ pos: x.start, write: !!write });
    }
    for (const k of Object.keys(x)) {
      const v = x[k];
      if (Array.isArray(v)) { for (const c of v) if (c && typeof c.type === 'string') w(c, x, k); }
      else if (v && typeof v.type === 'string') w(v, x, k);
    }
  })(body, null, null);
  occ.sort((a, b) => a.pos - b.pos);
  return occ.length > 0 && !occ[0].write;
}

function analyse(tree, counts, depth, strictTop, hits, label) {
  const bump = (k) => { counts[k] = (counts[k] || 0) + 1; if (hits) hits.push(label + '\t' + k); };
  const declared = declaredNames(tree);
  function visit(n, strict, owner, ancestors) {
    if (!n || typeof n.type !== 'string') return;
    if (n.type === 'Program') strict = strict || directivePrologue(n.body);
    if (n.type === 'ClassDeclaration' || n.type === 'ClassExpression') {
      if (n.superClass) visit(n.superClass, true, owner, ancestors);
      for (const m of n.body.body) {
        if (m.computed && m.key) {
          if (!strict) for (const f of fnsIn(m.key)) { bump('CKA'); if (f.type !== 'ArrowFunctionExpression') bump('CKFN'); if (strictObservable(f, declared)) bump('SCO'); }
          visit(m.key, true, owner, ancestors);
        }
        if (m.type === 'PropertyDefinition' && m.static && m.value && !strict)
          for (const f of fnsIn(m.value)) { bump('SFF'); if (f.type !== 'ArrowFunctionExpression') bump('SFFN'); if (strictObservable(f, declared)) bump('SCO'); }
        if (m.value) visit(m.value, true, owner, ancestors);
        if (m.type === 'StaticBlock') for (const s of m.body) visit(s, true, owner, ancestors);
      }
      return;
    }
    if (isFn(n)) {
      const pe = n.params.some(containsExpression);
      const pnames = new Set(); for (const p of n.params) for (const nm of patternNames(p, [])) pnames.add(nm);
      const { vars, fns } = bodyVarNames(n.body);
      const sharedV = [...vars].filter((x) => pnames.has(x));
      const sharedF = [...fns].filter((x) => pnames.has(x));
      const arrow = n.type === 'ArrowFunctionExpression';
      if (pe && (sharedV.length || sharedF.length)) {
        if (arrow) { bump('APEV'); if (sharedV.some((nm) => firstIsRead(n.body, nm))) bump('APEVR'); }
        else { bump('FPEV'); if (sharedF.length) bump('FPEVF'); }
      }
      if (arrow && !pe && (sharedV.length || sharedF.length)) bump('ASV');
      let fstrict = strict;
      if (n.body.type === 'BlockStatement' && directivePrologue(n.body.body)) fstrict = true;
      if (!fstrict) {
        const evalInBody = holdsEval(n.body, false);
        const evalInParams = n.params.some((p) => holdsEval(p, false));
        if (evalInBody && !evalInParams && n.params.some((p) => fnsIn(p).length > 0)) { bump('CI13A'); if (arrow) bump('CI13'); }
        if (arrow && holdsEval(n.body, false)) {
          const outer = ancestors.find((a) => isFn(a));
          if (outer && holdsEval(outer.body, true) && (namesIdentifier(n, 'arguments') || namesIdentifier(outer, 'arguments'))) bump('CI14');
        }
      }
      const nextOwner = arrow ? owner : n;
      for (const p of n.params) visit(p, fstrict, nextOwner, [n, ...ancestors]);
      visit(n.body, fstrict, nextOwner, [n, ...ancestors]);
      return;
    }
    if (n.type === 'UnaryExpression' && n.operator === 'delete' && n.argument.type === 'Identifier' && n.argument.name === 'arguments' && !owner && ancestors.some((a) => a.type === 'ArrowFunctionExpression')) bump('CI11');
    if (!strict && !owner && (n.type === 'BlockStatement' || n.type === 'SwitchCase')) {
      const list = n.type === 'BlockStatement' ? n.body : n.consequent;
      for (const s of list) if (s.type === 'FunctionDeclaration' && s.id && s.id.name === 'arguments' && !s.async && !s.generator) bump('CI12');
    }
    if (isDirectEval(n) && depth < 3) {
      const a = n.arguments[0];
      const src = a && a.type === 'Literal' && typeof a.value === 'string' ? a.value : (a && a.type === 'TemplateLiteral' && a.expressions.length === 0 ? a.quasis[0].value.cooked : null);
      if (src != null) {
        const t = parse(src, false);
        if (t) { const sub = {}; analyse(t, sub, depth + 1, strict, null, label); for (const k of Object.keys(sub)) { counts['eval:' + k] = (counts['eval:' + k] || 0) + sub[k]; if (hits) hits.push(label + '\teval:' + k); } }
      }
    }
    for (const c of children(n)) visit(c, strict, owner, ancestors);
  }
  visit(tree, strictTop, null, []);
  // Revision 2: the two-flag pass (model strictness m, R3 strictness r) for MOV/MOVN/MOVO.
  function mv(n, m, r) {
    if (!n || typeof n.type !== 'string') return;
    if (n.type === 'Program') { const d = directivePrologue(n.body); m = m || d; r = r || d; }
    if (n.type === 'ClassDeclaration' || n.type === 'ClassExpression') {
      if (n.superClass) mv(n.superClass, true, true);
      // Revision 3 (RB-14 fixer, after review): an instance field is R3-strict only when the class has an explicit
      // constructor (its initialisers are compiled inside CreateFunction(constructor, ..., createClass: true));
      // without one, CreateClass L713-737 pushes a bare FastFunctionScope and InitMembers visits them under the
      // surrounding IsStrictMode.
      const hasCtor = n.body.body.some((el) => el.type === 'MethodDefinition' && el.kind === 'constructor');
      for (const el of n.body.body) {
        if (el.computed && el.key) mv(el.key, true, r);
        if (el.type === 'MethodDefinition') mv(el.value, true, true);
        else if (el.type === 'PropertyDefinition' && el.value) mv(el.value, true, el.static ? r : (hasCtor ? true : r));
        else if (el.type === 'StaticBlock') for (const st of el.body) mv(st, true, true);
      }
      return;
    }
    if (isFn(n)) {
      const d = n.body.type === 'BlockStatement' && directivePrologue(n.body.body);
      const fm = m || d; const fr = r || d;
      if (fm && !fr) {
        bump('MOV'); if (n.type !== 'ArrowFunctionExpression') bump('MOVN'); if (strictObservable(n, declared)) bump('MOVO');
        if (holdsEval(n, true)) bump('MOVE');
        if (holdsBlockFunction(n.body)) bump('MOVB');
      }
      for (const p of n.params) mv(p, fm, fr);
      mv(n.body, fm, fr);
      return;
    }
    for (const c of children(n)) mv(c, m, r);
  }
  mv(tree, strictTop, strictTop);
}

function meta(src) {
  const m = /\/\*---([\s\S]*?)---\*\//.exec(src);
  const b = m ? m[1] : '';
  const fl = /^flags:\s*\[([^\]]*)\]/m.exec(b);
  return { flags: fl ? fl[1].split(',').map((s) => s.trim()) : [] };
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
function finish(prefix, summary, hits) {
  fs.writeFileSync(prefix + '-summary.json', JSON.stringify(summary, null, 1) + '\n');
  fs.writeFileSync(prefix + '-hits.tsv', ['input\tclass'].concat(hits).join('\n') + '\n');
  console.log(JSON.stringify(summary));
}
function countFiles(s, counts) {
  for (const k of Object.keys(counts)) s.files_by_class[k] = (s.files_by_class[k] || 0) + 1;
}

const [mode, ...args] = process.argv.slice(2);
if (mode === 't262') {
  const [root, prefix] = args;
  const POPS = {
    'e-eval-neg': ['test/language/eval-code'],
    'e-annexb-neg': ['test/annexB'],
    'e-class-neg': ['test/language/statements/class/elements', 'test/language/expressions/class/elements'],
  };
  const summary = {}; const hits = [];
  for (const [pop, dirs] of Object.entries(POPS)) {
    const s = { files: 0, parsed: 0, unparsed: 0, files_by_class: {} };
    for (const d of dirs) for (const f of listJs(path.join(root, d))) {
      const src = fs.readFileSync(f, 'utf8');
      if (/\$262\s*\.\s*(agent|IsHTMLDDA|AbstractModuleSource)\b/.test(src)) continue;
      const md = meta(src);
      s.files++;
      const isModule = md.flags.includes('module');
      const strictPrologue = md.flags.includes('onlyStrict') && !md.flags.includes('raw');
      const text = strictPrologue ? '"use strict";\n' + src : src;
      const t = parse(text, isModule);
      if (!t) { s.unparsed++; continue; }
      s.parsed++;
      const counts = {};
      analyse(t, counts, 0, isModule, hits, pop + '|' + path.relative(root, f));
      countFiles(s, counts);
    }
    summary[pop] = s;
  }
  finish(prefix, summary, hits);
} else if (mode === 'files' || mode === 'probes' || mode === 'vectors') {
  const [prefix, ...inputs] = args;
  const s = { inputs: 0, parsed: 0, unparsed: 0, files_by_class: {} }; const hits = [];
  const one = (label, code) => {
    s.inputs++;
    const t = parse(code, false);
    if (!t) { s.unparsed++; return; }
    s.parsed++;
    const counts = {};
    analyse(t, counts, 0, false, hits, label);
    countFiles(s, counts);
  };
  for (const f of inputs) {
    const src = fs.readFileSync(f, 'utf8');
    if (mode === 'files') one(path.basename(f), src);
    else if (mode === 'probes') {
      const t = parse(src, false);
      if (!t) continue;
      for (const st of t.body) {
        const e = st.type === 'ExpressionStatement' ? st.expression : null;
        if (!e || e.type !== 'CallExpression' || e.callee.name !== 'tt' || e.arguments.length < 2) continue;
        one(e.arguments[0].value, e.arguments[1].value);
      }
    } else {
      for (const l of src.split('\n').slice(1)) { if (!l) continue; const [p, id, script] = l.split('\t'); one(p + '|' + id, script); }
    }
  }
  finish(prefix, s, hits);
}
