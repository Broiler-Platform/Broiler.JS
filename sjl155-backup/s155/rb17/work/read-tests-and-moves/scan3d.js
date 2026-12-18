// RB-17 (SJL-15.5 B-1 redo), reader tests-and-moves, paper only: which gated inputs hold the shapes commit 3d's
// change (declarations and scopes: DE1, DE2, SC1, SC2) reads, with node v22's bundled acorn. A restatement of
// ECMA-262's declaration rules (VarScopedDeclarations, LexicallyScopedDeclarations, B.3.3, B.3.5), not the library's
// model: it decides nothing. Approximate where marked (~).
// Run: node --expose-internals scan3d.js <mode> <out-prefix> ...
//   t262 <out-prefix> <suite-root> <pop>=<file-list> ...   (rows' paths; onlyStrict as a prologue; module flag)
//   files <out-prefix> <file.js>...                          each a Script
//   probes <out-prefix> <probes.js>                          tt(id, source) lines, each source a Script
//   vectors <out-prefix> <scripts.tsv>                       path, id, script
//   corpus <out-prefix> <suite-root> <manifest.tsv>          T rows only (test262 paths), each variant's goal
// Classes (sites counted; an input counts once per class in files_by_class):
//   VDUP  a var scope (program, function, static block) declaring one var-scoped name twice or more (Declarations
//         lists each; the bridge's list keeps the first, each once)
//   VFN   a var and a top-level function of one name in one var scope
//   FDUP  two top-level function declarations of one name in one var scope (the last initialises)
//   BFN   a function declaration directly in a block, a case clause or as an if clause, in sloppy code (B.3.3)
//   BFNS  the same in strict code (block-scoped only)
//   BFNX  BFN that B.3.3 skips: its name is a parameter's, or `arguments` in a non-arrow function, or (~) a lexical
//         name of an enclosing block up to the var scope
//   IFFN  a function declaration that is a whole if clause (implicit block)
//   SWFN  a function declaration in a case clause; SWLEX a let/const/class there
//   BLEX  a let/const/class directly in a block statement that is not a function body
//   CATP  a catch with an identifier parameter; CATD with a pattern; CATV (B.3.5) a var in the catch block of the
//         parameter's name (identifier parameter)
//   FORL  for(let/const ;;); FORIO for-in/of with let/const; FORLC either with a function, arrow or class in head or
//         body; FORLB either whose body block declares a lexical name or a function
//   TDZ   (~) a reference to a let/const/class of an enclosing block-like scope before its declaration in source
//         order, outside nested functions; TDZC (~) the same inside a nested function (a closure that may run early)
//   CDECL a class declaration; CBLK one in a block or case; CINNER (~) a class whose body names its own name
//   NFE   (~) a named function expression whose body names its own name
//   STBV  a class static block declaring a var or a function
//   LABFN a labelled function declaration
//   EVD   a direct eval with a string literal declaring a var, function or lexical name
//   PSV   (R-3c-8a) a non-arrow function without parameter expressions whose body var or top-level function has a
//         parameter's name (one environment: no own binding)
//   PEV   a non-arrow function with parameter expressions and such a name (3c's composition)
//   ASV   (R-3c-1) an arrow without parameter expressions with such a name
//   APEV  an arrow with parameter expressions and such a name
//   GLEX  a Script's top-level let/const/class; ESCR a $262.evalScript call
//   MIMP  a module's import declaration; MEXD an export default
//   PLEX  a let/const/class at a function body's top level of a parameter's name (an early error)
'use strict';
const fs = require('fs');
const path = require('path');
const acorn = require('internal/deps/acorn/acorn/dist/acorn');

const CLASSES = ['VDUP', 'VFN', 'FDUP', 'BFN', 'BFNS', 'BFNX', 'IFFN', 'SWFN', 'SWLEX', 'BLEX', 'CATP', 'CATD', 'CATV',
  'FORL', 'FORIO', 'FORLC', 'FORLB', 'TDZ', 'TDZC', 'CDECL', 'CBLK', 'CINNER', 'NFE', 'STBV', 'LABFN', 'EVD', 'PSV',
  'PEV', 'ASV', 'APEV', 'GLEX', 'ESCR', 'MIMP', 'MEXD', 'PLEX'];

function parse(code, module) {
  try { return acorn.parse(code, { ecmaVersion: 'latest', sourceType: module ? 'module' : 'script', allowHashBang: true }); }
  catch (e) { return null; }
}
const isFn = (n) => n && (n.type === 'FunctionDeclaration' || n.type === 'FunctionExpression' || n.type === 'ArrowFunctionExpression');
function children(n) {
  const out = [];
  for (const k of Object.keys(n)) {
    if (k === 'type' || k === 'start' || k === 'end') continue;
    const v = n[k];
    if (Array.isArray(v)) { for (const x of v) if (x && typeof x.type === 'string') out.push(x); }
    else if (v && typeof v.type === 'string') out.push(v);
  }
  return out;
}
function boundNames(p, out) {
  if (!p) return out;
  switch (p.type) {
    case 'Identifier': out.push(p.name); break;
    case 'ObjectPattern': for (const q of p.properties) boundNames(q.type === 'RestElement' ? q.argument : q.value, out); break;
    case 'ArrayPattern': for (const q of p.elements) if (q) boundNames(q, out); break;
    case 'RestElement': boundNames(p.argument, out); break;
    case 'AssignmentPattern': boundNames(p.left, out); break;
  }
  return out;
}
function hasExpr(params) {
  let found = false;
  const visit = (n) => {
    if (!n || found) return;
    if (n.type === 'AssignmentPattern') { found = true; return; }
    if (n.type === 'Property' && n.computed) { found = true; return; }
    for (const c of children(n)) visit(c);
  };
  for (const p of params) visit(p);
  return found;
}
function directiveStrict(body) {
  for (const s of body) {
    if (s.type !== 'ExpressionStatement' || !s.directive) break;
    if (s.directive === 'use strict') return true;
  }
  return false;
}
// Var-scoped names of a statement list down to the next function boundary: [{name, kind:'var'|'fn', node}].
function varScoped(stmts, top) {
  const out = [];
  const visit = (n, isTop) => {
    if (!n) return;
    switch (n.type) {
      case 'VariableDeclaration':
        if (n.kind === 'var') for (const d of n.declarations) for (const nm of boundNames(d.id, [])) out.push({ name: nm, kind: 'var', node: d });
        for (const d of n.declarations) visitExpr(d.init);
        return;
      case 'FunctionDeclaration': if (isTop && n.id) out.push({ name: n.id.name, kind: 'fn', node: n }); return;
      case 'ClassDeclaration': case 'ClassExpression': return;
      case 'ForStatement': visit(n.init, false); visit(n.body, false); return;
      case 'ForInStatement': case 'ForOfStatement': visit(n.left, false); visit(n.body, false); return;
      case 'LabeledStatement': visit(n.body, isTop && n.body.type === 'FunctionDeclaration'); return;
      case 'ExportNamedDeclaration': case 'ExportDefaultDeclaration': if (n.declaration) visit(n.declaration, isTop); return;
      default:
        if (isFn(n) || n.type === 'StaticBlock') return;
        for (const c of children(n)) if (isStatementish(c)) visit(c, false);
    }
  };
  const visitExpr = () => {};
  for (const s of stmts) visit(s, top);
  return out;
}
function isStatementish(n) {
  return /Statement$|Declaration$|^SwitchCase$|^CatchClause$/.test(n.type);
}
// Lexical declarations directly in a statement list: [{name, kind, node}]; function declarations counted as lexical
// only when fnLexical (blocks and case clauses).
function lexical(stmts, fnLexical) {
  const out = [];
  for (const s0 of stmts) {
    let s = s0;
    if (s.type === 'ExportNamedDeclaration' || s.type === 'ExportDefaultDeclaration') s = s.declaration || s;
    if (s.type === 'VariableDeclaration' && s.kind !== 'var') for (const d of s.declarations) for (const nm of boundNames(d.id, [])) out.push({ name: nm, kind: s.kind, node: d });
    else if (s.type === 'ClassDeclaration' && s.id) out.push({ name: s.id.name, kind: 'class', node: s });
    else if (s.type === 'FunctionDeclaration' && s.id && fnLexical) out.push({ name: s.id.name, kind: 'fn', node: s });
  }
  return out;
}
// References (identifier reads/writes) in n, outside nested functions unless intoFns; calls f(id, inFn).
function refs(n, f, inFn) {
  if (!n) return;
  const visit = (x, parent, key, nested) => {
    if (!x || typeof x.type !== 'string') return;
    if (x.type === 'Identifier') {
      if (parent) {
        if ((parent.type === 'MemberExpression' && key === 'property' && !parent.computed)) return;
        if ((parent.type === 'Property' || parent.type === 'MethodDefinition' || parent.type === 'PropertyDefinition') && key === 'key' && !parent.computed) return;
        if (parent.type === 'LabeledStatement' || parent.type === 'BreakStatement' || parent.type === 'ContinueStatement') return;
        if ((isFn(parent) || parent.type === 'ClassDeclaration' || parent.type === 'ClassExpression') && key === 'id') return;
        if (parent.type === 'VariableDeclarator' && key === 'id') return;
        if (parent.type === 'MetaProperty') return;
      }
      f(x, nested);
      return;
    }
    if (x.type === 'VariableDeclarator') { visitPattern(x.id, nested); visit(x.init, x, 'init', nested); return; }
    const nn = nested || isFn(x);
    for (const k of Object.keys(x)) {
      if (k === 'type' || k === 'start' || k === 'end') continue;
      const v = x[k];
      if (isFn(x) && k === 'params') { for (const p of v) visitPattern(p, nn); continue; }
      if (Array.isArray(v)) { for (const c of v) if (c && typeof c.type === 'string') visit(c, x, k, nn); }
      else if (v && typeof v.type === 'string') visit(v, x, k, nn);
    }
  };
  const visitPattern = (p, nested) => {
    if (!p) return;
    if (p.type === 'AssignmentPattern') { visitPattern(p.left, nested); visit(p.right, p, 'right', nested); return; }
    if (p.type === 'ObjectPattern') { for (const q of p.properties) { if (q.type === 'RestElement') visitPattern(q.argument, nested); else { if (q.computed) visit(q.key, q, 'key', nested); visitPattern(q.value, nested); } } return; }
    if (p.type === 'ArrayPattern') { for (const q of p.elements) visitPattern(q, nested); return; }
    if (p.type === 'RestElement') { visitPattern(p.argument, nested); return; }
    if (p.type === 'Identifier') return; // a binding
    visit(p, null, null, nested); // a member expression target
  };
  visit(n, null, null, inFn);
}

function analyse(tree, isModule, label, hits, counts) {
  const add = (cls, node, note) => {
    counts[cls] = (counts[cls] || 0) + 1;
    hits.push(label + '\t' + cls + '\t' + (node ? node.start : '-') + (note ? '\t' + note : ''));
  };
  // Var scope checks.
  const varScope = (stmts, fn, top) => {
    const vs = varScoped(stmts, top);
    const by = new Map();
    for (const d of vs) { if (!by.has(d.name)) by.set(d.name, []); by.get(d.name).push(d); }
    for (const [nm, ds] of by) {
      if (ds.length > 1) add('VDUP', ds[1].node, nm);
      const nfn = ds.filter((d) => d.kind === 'fn').length;
      if (nfn && nfn < ds.length) add('VFN', ds[0].node, nm);
      if (nfn > 1) add('FDUP', ds[0].node, nm);
    }
    if (fn) {
      const params = new Set(fn.params.flatMap((p) => boundNames(p, [])));
      const ex = hasExpr(fn.params);
      const arrow = fn.type === 'ArrowFunctionExpression';
      for (const nm of by.keys()) if (params.has(nm)) add(arrow ? (ex ? 'APEV' : 'ASV') : (ex ? 'PEV' : 'PSV'), by.get(nm)[0].node, nm);
      for (const d of lexical(stmts, false)) if (params.has(d.name)) add('PLEX', d.node, d.name);
    }
    return vs;
  };
  // Block-like scope: TDZ (~) over its statements.
  const tdz = (stmts, lex) => {
    if (!lex.length) return;
    const decl = new Map();
    for (const d of lex) if (d.kind !== 'fn' && !decl.has(d.name)) decl.set(d.name, d.node.start);
    if (!decl.size) return;
    for (const s of stmts) {
      refs(s, (id, nested) => {
        const at = decl.get(id.name);
        if (at !== undefined && id.start < at) add(nested ? 'TDZC' : 'TDZ', id, id.name);
      }, false);
    }
  };
  const visit = (n, st) => {
    // st: {strict, fn (nearest non-arrow or arrow function node), varFn (nearest function incl. arrows), lexChain}
    if (!n || typeof n.type !== 'string') return;
    switch (n.type) {
      case 'Program': {
        const strict = isModule || directiveStrict(n.body);
        varScope(n.body, null, true);
        const lex = lexical(n.body, false);
        if (!isModule) for (const d of lex) add('GLEX', d.node, d.name);
        tdz(n.body, lex);
        const s2 = { strict, fn: null, lexChain: [new Set(lex.map((d) => d.name))] };
        for (const c of n.body) visit(c, s2);
        return;
      }
      case 'FunctionDeclaration': case 'FunctionExpression': case 'ArrowFunctionExpression': {
        const body = n.body.type === 'BlockStatement' ? n.body.body : null;
        const strict = st.strict || (body && directiveStrict(body));
        if (n.type === 'FunctionExpression' && n.id) {
          let named = false;
          refs(n.body, (id) => { if (id.name === n.id.name) named = true; }, false);
          if (named) add('NFE', n, n.id.name);
        }
        const s2 = { strict, fn: n, lexChain: [] };
        for (const p of n.params) visit(p, s2);
        if (body) {
          varScope(body, n, true);
          const lex = lexical(body, false);
          tdz(body, lex);
          s2.lexChain = [new Set(lex.map((d) => d.name))];
          for (const c of body) visit(c, s2);
        } else visit(n.body, s2);
        return;
      }
      case 'StaticBlock': {
        const vs = varScope(n.body, null, true);
        if (vs.length) add('STBV', n, vs.map((d) => d.name).join(','));
        const lex = lexical(n.body, false);
        tdz(n.body, lex);
        const s2 = { strict: true, fn: n, lexChain: [new Set(lex.map((d) => d.name))] };
        for (const c of n.body) visit(c, s2);
        return;
      }
      case 'BlockStatement': {
        const lex = lexical(n.body, true);
        for (const d of lex) if (d.kind !== 'fn') add('BLEX', d.node, d.name);
        tdz(n.body, lex);
        const s2 = { ...st, lexChain: st.lexChain.concat([new Set(lex.filter((d) => d.kind !== 'fn').map((d) => d.name))]) };
        for (const c of n.body) { blockFn(c, s2, 'block'); visit(c, s2); }
        return;
      }
      case 'SwitchStatement': {
        visit(n.discriminant, st);
        const all = n.cases.flatMap((c) => c.consequent);
        const lex = lexical(all, true);
        for (const d of lex) add(d.kind === 'fn' ? 'SWFN' : 'SWLEX', d.node, d.name);
        tdz(all, lex);
        const s2 = { ...st, lexChain: st.lexChain.concat([new Set(lex.filter((d) => d.kind !== 'fn').map((d) => d.name))]) };
        for (const c of n.cases) { visit(c.test, s2); for (const s of c.consequent) { blockFn(s, s2, 'case'); visit(s, s2); } }
        return;
      }
      case 'IfStatement': {
        visit(n.test, st);
        for (const c of [n.consequent, n.alternate]) {
          if (c && c.type === 'FunctionDeclaration') { add('IFFN', c, c.id.name); blockFn(c, st, 'if'); }
          visit(c, st);
        }
        return;
      }
      case 'TryStatement': {
        visit(n.block, st);
        if (n.handler) {
          const h = n.handler;
          if (h.param) {
            if (h.param.type === 'Identifier') {
              add('CATP', h, h.param.name);
              for (const d of varScoped(h.body.body, false)) if (d.kind === 'var' && d.name === h.param.name) add('CATV', d.node, d.name);
            } else add('CATD', h);
          }
          visit(h.param, st);
          visit(h.body, st);
        }
        visit(n.finalizer, st);
        return;
      }
      case 'ForStatement': case 'ForInStatement': case 'ForOfStatement': {
        const head = n.type === 'ForStatement' ? n.init : n.left;
        if (head && head.type === 'VariableDeclaration' && head.kind !== 'var') {
          add(n.type === 'ForStatement' ? 'FORL' : 'FORIO', n);
          let clo = false;
          const look = (x) => { if (!x || clo) return; if (isFn(x) || x.type === 'ClassExpression' || x.type === 'ClassDeclaration') { clo = true; return; } for (const c of children(x)) look(c); };
          look(n.test); look(n.update); look(n.right); look(n.body); for (const d of head.declarations) look(d.init);
          if (clo) add('FORLC', n);
          if (n.body.type === 'BlockStatement' && lexical(n.body.body, true).length) add('FORLB', n);
        }
        for (const c of children(n)) visit(c, st);
        return;
      }
      case 'ClassDeclaration': case 'ClassExpression': {
        if (n.type === 'ClassDeclaration') add('CDECL', n, n.id && n.id.name);
        if (n.id) {
          let named = false;
          refs(n.body, (id) => { if (id.name === n.id.name) named = true; }, false);
          if (n.superClass) refs(n.superClass, (id) => { if (id.name === n.id.name) named = true; }, false);
          if (named) add('CINNER', n, n.id.name);
        }
        const s2 = { ...st, strict: true };
        for (const c of children(n)) visit(c, s2);
        return;
      }
      case 'LabeledStatement': {
        let b = n.body; while (b.type === 'LabeledStatement') b = b.body;
        if (b.type === 'FunctionDeclaration' && b.id) add('LABFN', b, b.id.name);
        for (const c of children(n)) visit(c, st);
        return;
      }
      case 'ImportDeclaration': add('MIMP', n); return;
      case 'ExportDefaultDeclaration': add('MEXD', n); for (const c of children(n)) visit(c, st); return;
      case 'CallExpression': {
        if (n.callee.type === 'Identifier' && n.callee.name === 'eval' && n.arguments[0] && n.arguments[0].type === 'Literal' && typeof n.arguments[0].value === 'string') {
          const t = parse(n.arguments[0].value, false);
          if (t && (varScoped(t.body, true).length || lexical(t.body, false).length)) add('EVD', n);
          if (t) analyse(t, false, label + '|eval@' + n.start, hits, counts);
        }
        if (n.callee.type === 'MemberExpression' && !n.callee.computed && n.callee.property.name === 'evalScript' && n.callee.object.type === 'Identifier' && n.callee.object.name === '$262') {
          add('ESCR', n);
          if (n.arguments[0] && n.arguments[0].type === 'Literal' && typeof n.arguments[0].value === 'string') {
            const t = parse(n.arguments[0].value, false);
            if (t) analyse(t, false, label + '|evalScript@' + n.start, hits, counts);
          }
        }
        for (const c of children(n)) visit(c, st);
        return;
      }
      default:
        for (const c of children(n)) visit(c, st);
    }
  };
  const blockFn = (s, st, where) => {
    if (s.type !== 'FunctionDeclaration' || !s.id) return;
    if (st.strict) { add('BFNS', s, s.id.name); return; }
    add('BFN', s, where + ':' + s.id.name);
    if (s.generator || s.async) return;
    const fn = st.fn;
    let skip = false;
    if (fn && fn.params) {
      const params = new Set(fn.params.flatMap((p) => boundNames(p, [])));
      if (params.has(s.id.name)) skip = true;
      if (s.id.name === 'arguments' && fn.type !== 'ArrowFunctionExpression') skip = true;
    }
    // ~ an enclosing block's lexical name (the chain's inner sets, not the var scope's own top-level set)
    for (let i = st.lexChain.length - 1; i >= 1; i--) if (st.lexChain[i].has(s.id.name)) skip = true;
    if (st.lexChain[0] && st.lexChain[0].has(s.id.name)) skip = true;
    if (skip) add('BFNX', s, s.id.name);
  };
  visit(tree, { strict: isModule, fn: null, lexChain: [] });
}

function meta(src) {
  const m = /\/\*---([\s\S]*?)---\*\//.exec(src);
  const b = m ? m[1] : '';
  const fl = /^flags:\s*\[([^\]]*)\]/m.exec(b);
  const neg = /^negative:\s*\n\s*phase:\s*(\w+)\s*\n\s*type:\s*(\w+)/m.exec(b) || /^negative:\s*\n\s*type:\s*(\w+)\s*\n\s*phase:\s*(\w+)/m.exec(b);
  return { flags: fl ? fl[1].split(',').map((s) => s.trim()) : [], negative: neg ? neg[0].replace(/\s+/g, ' ') : null };
}
function finish(prefix, summary, hits) {
  fs.writeFileSync(prefix + '-summary.json', JSON.stringify(summary, null, 1) + '\n');
  fs.writeFileSync(prefix + '-hits.tsv', ['input\tclass\tat\tnote'].concat(hits).join('\n') + '\n');
  console.log(JSON.stringify(summary));
}
function countFiles(s, counts) {
  for (const k of Object.keys(counts)) s.files_by_class[k] = (s.files_by_class[k] || 0) + 1;
  for (const k of Object.keys(counts)) s.sites_by_class[k] = (s.sites_by_class[k] || 0) + counts[k];
}
const newSummary = () => ({ inputs: 0, parsed: 0, unparsed: 0, negative: 0, files_by_class: {}, sites_by_class: {} });

const [mode, prefix, ...args] = process.argv.slice(2);
if (mode === 't262') {
  const [root, ...pops] = args;
  const summary = {}; const hits = [];
  for (const spec of pops) {
    const [pop, list] = spec.split('=');
    const s = newSummary();
    for (const rel of fs.readFileSync(list, 'utf8').split('\n').filter(Boolean)) {
      const src = fs.readFileSync(path.join(root, rel), 'utf8');
      const md = meta(src);
      s.inputs++;
      if (md.negative) { s.negative++; hits.push(pop + '|' + rel + '\tNEG\t-\t' + md.negative); continue; }
      const isModule = md.flags.includes('module');
      const strictPrologue = md.flags.includes('onlyStrict') && !md.flags.includes('raw');
      const t = parse(strictPrologue ? '"use strict";\n' + src : src, isModule);
      if (!t) { s.unparsed++; hits.push(pop + '|' + rel + '\tUNPARSED\t-'); continue; }
      s.parsed++;
      const counts = {};
      analyse(t, isModule, pop + '|' + rel, hits, counts);
      countFiles(s, counts);
    }
    summary[pop] = s;
  }
  finish(prefix, summary, hits);
} else if (mode === 'corpus') {
  const [root, manifest, jvroot] = args;
  const s = newSummary(); const hits = [];
  for (const l of fs.readFileSync(manifest, 'utf8').split('\n')) {
    if (!l || l[0] === '#' || l.startsWith('id\t')) continue;
    const [id, origin, rel, , goal, variants, negative] = l.split('\t');
    if (origin !== 'test262' && !jvroot) continue;
    if (goal === 'raw' || goal === 'json') continue;
    s.inputs++;
    if (negative && negative !== '-') { s.negative++; continue; }
    const src = fs.readFileSync(path.join(origin === 'test262' ? root : jvroot, rel), 'utf8');
    const isModule = goal === 'module';
    const t = parse(src, isModule);
    if (!t) { s.unparsed++; continue; }
    s.parsed++;
    const counts = {};
    analyse(t, isModule, id + '|' + rel, hits, counts);
    countFiles(s, counts);
  }
  finish(prefix, s, hits);
} else {
  const s = newSummary(); const hits = [];
  const one = (label, code) => {
    s.inputs++;
    const t = parse(code, false);
    if (!t) { s.unparsed++; hits.push(label + '\tUNPARSED\t-'); return; }
    s.parsed++;
    const counts = {};
    analyse(t, false, label, hits, counts);
    countFiles(s, counts);
  };
  for (const f of args) {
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
    } else if (mode === 'vectors') {
      for (const l of src.split('\n').slice(1)) { if (!l) continue; const [p, id, script] = l.split('\t'); one(p + '|' + id, script); }
    }
  }
  finish(prefix, s, hits);
}
