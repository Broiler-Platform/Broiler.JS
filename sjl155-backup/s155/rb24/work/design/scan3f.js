// RB-24 (SJL-15.5 B-1 redo), designer, paper only: which gated inputs hold the shapes commit 3f's change (row NE1:
// the model's NamedEvaluationName/NamedEvaluationKey in place of the compiler's own NamedEvaluation) can reach, with
// node v22's bundled acorn (preserveParens). A restatement of ECMA-262's NamedEvaluation sites (clause 13.15.2,
// 14.3.1.2, IsAnonymousFunctionDefinition, IsIdentifierRef) and of the o3e store paths that do not infer a name, not
// the library's model and not the compiler: it decides nothing. Approximate where marked (~).
// Run (cwd rb24/work): node --expose-internals design/scan3f.js <mode> <out-prefix> ...
//   t262 <out-prefix> <suite-root> <pop>=<file-list> ...  (onlyStrict as a prologue; module flag; parse negatives skipped)
//   files <out-prefix> <file.js>...                         each a Script
//   probes <out-prefix> <probes.js>...                      tt(id, source) lines, each source INDIRECT-EVAL code
//   vectors <out-prefix> <file.vectors>...                  each 'script:' line a Script
// Classes (an input counts once per class in files_by_class):
//   EVI_VAR   a `var` declarator BindingIdentifier = anonymous definition (through parens) at the top level of
//             indirect-eval code (sloppy; blocks included, functions excluded): o3e stores into a property index (no name)
//   EVI_LOG   a logical assignment (&&=, ||=, ??=) Identifier (unparenthesised) = anonymous definition, same place
//   EVDG_VAR, EVDG_LOG  the same at the top level of a direct eval's code whose call is outside every function (~:
//             o3e's store there may infer; the vectors ne1/0019-0021 match at o3e)
//   WITH_VAR, WITH_LOG  the same forms inside a `with` body of the same function (~: o3e names unless the object holds the name)
//   UNDECL_LOG a logical assignment of an anonymous definition to a name no enclosing scope of the input declares (~)
//   SHADOW_ASG an `=` or logical assignment of an anonymous definition to a name a sloppy function with a direct eval in
//             its parameters does not declare (the eval-shadow route, ~)
//   KPAREN    a destructuring-assignment default whose target is a parenthesised identifier and whose initialiser is an
//             anonymous definition (K7's second form)
//   KJSC      an anonymous class expression with a static computed-key element at a named-evaluation site (K7's first)
//   CLSN      an anonymous class expression with a static field or static block at a named-evaluation site other than a
//             var/let/const declarator (name before statics: not 3f's)
//   NAMEREAD  the input's text holds `.name` or a quoted 'name' (~ observability of a function name)
'use strict';
const fs = require('fs');
const path = require('path');
const acorn = require('internal/deps/acorn/acorn/dist/acorn');

function parse(code, module) {
  try { return acorn.parse(code, { ecmaVersion: 'latest', sourceType: module ? 'module' : 'script', allowHashBang: true, preserveParens: true }); }
  catch (e) { return null; }
}
const unparen = (n) => { while (n && n.type === 'ParenthesizedExpression') n = n.expression; return n; };
const isFnNode = (n) => n && (n.type === 'FunctionDeclaration' || n.type === 'FunctionExpression' || n.type === 'ArrowFunctionExpression');
const isAnonDef = (e) => {
  const n = unparen(e);
  if (!n) return false;
  if (n.type === 'ArrowFunctionExpression') return true;
  if (n.type === 'FunctionExpression') return !n.id;
  if (n.type === 'ClassExpression') return !n.id;
  return false;
};
const directiveStrict = (body) => {
  for (const s of body || []) {
    if (s.type !== 'ExpressionStatement' || s.expression.type !== 'Literal' || typeof s.expression.value !== 'string') break;
    if (s.directive === 'use strict') return true;
  }
  return false;
};
const staticElems = (cls) => (cls.body && cls.body.body || []).filter((m) => m.static || m.type === 'StaticBlock');
const hasStaticComputed = (cls) => staticElems(cls).some((m) => m.computed);
const hasStaticInit = (cls) => staticElems(cls).some((m) => m.type === 'StaticBlock' || m.type === 'PropertyDefinition');
const LOGICAL = new Set(['&&=', '||=', '??=']);

function declaredNames(fnOrProgram) {
  // the names a function (params and body, var-scoped and top-level lexical, ~) or a program declares
  const names = new Set();
  const addPat = (p) => {
    if (!p) return;
    switch (p.type) {
      case 'Identifier': names.add(p.name); break;
      case 'AssignmentPattern': addPat(p.left); break;
      case 'ArrayPattern': for (const e of p.elements) addPat(e); break;
      case 'ObjectPattern': for (const pr of p.properties) addPat(pr.type === 'RestElement' ? pr.argument : pr.value); break;
      case 'RestElement': addPat(p.argument); break;
      default: break;
    }
  };
  if (fnOrProgram.params) for (const p of fnOrProgram.params) addPat(p);
  if (fnOrProgram.id && fnOrProgram.type === 'FunctionExpression') names.add(fnOrProgram.id.name);
  const walk = (n, top) => {
    if (!n || typeof n.type !== 'string') return;
    if (isFnNode(n)) { if (n.type === 'FunctionDeclaration' && n.id) names.add(n.id.name); return; }
    if (n.type === 'ClassDeclaration' && n.id) names.add(n.id.name);
    if (n.type === 'VariableDeclaration') for (const d of n.declarations) addPat(d.id);
    if (n.type === 'ClassExpression' || n.type === 'ClassDeclaration') return;
    for (const k of Object.keys(n)) {
      if (k === 'type' || k === 'start' || k === 'end') continue;
      const v = n[k];
      if (Array.isArray(v)) { for (const c of v) if (c && typeof c.type === 'string') walk(c, false); }
      else if (v && typeof v.type === 'string') walk(v, false);
    }
  };
  const body = fnOrProgram.type === 'Program' ? fnOrProgram.body : (fnOrProgram.body && fnOrProgram.body.body) || [];
  for (const s of body) walk(s, true);
  return names;
}
const hasDirectEvalIn = (nodes) => {
  let found = false;
  const walk = (n) => {
    if (found || !n || typeof n.type !== 'string') return;
    if (n.type === 'CallExpression' && n.callee.type === 'Identifier' && n.callee.name === 'eval') { found = true; return; }
    if (isFnNode(n)) return;
    for (const k of Object.keys(n)) {
      if (k === 'type' || k === 'start' || k === 'end') continue;
      const v = n[k];
      if (Array.isArray(v)) { for (const c of v) walk(c); } else if (v && typeof v.type === 'string') walk(v);
    }
  };
  for (const x of nodes) walk(x);
  return found;
};

function analyse(tree, isModule, label, hits, counts, code) {
  const add = (cls, n, note) => { counts[cls] = (counts[cls] || 0) + 1; hits.push(label + '\t' + cls + '\t' + (n ? n.start : '-') + '\t' + (note || '')); };
  if (/\.name\b|['"]name['"]/.test(code)) add('NAMEREAD', null);
  const scopes = [];
  const declaredUp = (name) => scopes.some((s) => s.has(name));
  const site = (value, ctx, n, kind) => {
    const v = unparen(value);
    if (v && v.type === 'ClassExpression' && !v.id) {
      if (hasStaticComputed(v)) add('KJSC', n, kind);
      if (kind !== 'declarator' && hasStaticInit(v)) add('CLSN', n, kind);
    }
  };
  const visit = (n, ctx) => {
    if (!n || typeof n.type !== 'string') return;
    if (isFnNode(n)) {
      const strict = ctx.strict || (n.body && n.body.type === 'BlockStatement' && directiveStrict(n.body.body));
      const paramEval = !strict && hasDirectEvalIn(n.params);
      const own = declaredNames(n);
      scopes.push(own);
      const sub = { strict, inFn: true, evalKind: null, inWith: false, shadowFn: paramEval ? own : null };
      for (const p of n.params) visit(p, sub);
      visit(n.body, sub);
      scopes.pop();
      return;
    }
    switch (n.type) {
      case 'WithStatement':
        visit(n.object, ctx);
        visit(n.body, Object.assign({}, ctx, { inWith: true }));
        return;
      case 'VariableDeclaration':
        for (const d of n.declarations) {
          if (d.init) site(d.init, ctx, d, 'declarator');
          if (n.kind === 'var' && d.id.type === 'Identifier' && d.init && isAnonDef(d.init)) {
            if (!ctx.inFn && !ctx.strict && ctx.evalKind === 'indirect') add('EVI_VAR', d, d.id.name);
            if (!ctx.inFn && !ctx.strict && ctx.evalKind === 'direct-global') add('EVDG_VAR', d, d.id.name);
            if (ctx.inWith) add('WITH_VAR', d, d.id.name);
          }
          visit(d.id, ctx); if (d.init) visit(d.init, ctx);
        }
        return;
      case 'AssignmentExpression': {
        const left = n.left;
        if (n.operator === '=' || LOGICAL.has(n.operator)) {
          if (left.type === 'Identifier') site(n.right, ctx, n, 'assignment');
          if (left.type === 'ObjectPattern' || left.type === 'ArrayPattern') scanPattern(left, ctx);
        }
        if (left.type === 'Identifier' && isAnonDef(n.right)) {
          if (LOGICAL.has(n.operator)) {
            if (!ctx.inFn && !ctx.strict && ctx.evalKind === 'indirect') add('EVI_LOG', n, left.name);
            if (!ctx.inFn && !ctx.strict && ctx.evalKind === 'direct-global') add('EVDG_LOG', n, left.name);
            if (ctx.inWith) add('WITH_LOG', n, left.name);
            if (!declaredUp(left.name)) add('UNDECL_LOG', n, left.name);
          }
          if ((n.operator === '=' || LOGICAL.has(n.operator)) && ctx.shadowFn && !ctx.shadowFn.has(left.name)) add('SHADOW_ASG', n, left.name);
        }
        visit(n.left, ctx); visit(n.right, ctx);
        return;
      }
      case 'Property':
        if (!n.computed || true) { if (n.kind === 'init' && !n.method && !n.shorthand) site(n.value, ctx, n, 'property'); }
        break;
      case 'PropertyDefinition':
        if (n.value) site(n.value, ctx, n, 'field');
        break;
      case 'ExportDefaultDeclaration':
        site(n.declaration, ctx, n, 'export-default');
        break;
      case 'CallExpression': {
        const c = n.callee;
        const isDirect = c.type === 'Identifier' && c.name === 'eval';
        const ce = unparen(c);
        const isIndirect = (ce && ce.type === 'SequenceExpression' && ce.expressions.length === 2 && unparen(ce.expressions[1]).type === 'Identifier' && unparen(ce.expressions[1]).name === 'eval');
        const a0 = n.arguments[0];
        if ((isDirect || isIndirect) && a0 && a0.type === 'Literal' && typeof a0.value === 'string') {
          const t = parse(a0.value, false);
          if (t) {
            const estrict = (isDirect && ctx.strict) || directiveStrict(t.body);
            const kind = isIndirect ? 'indirect' : (ctx.inFn ? 'direct-fn' : 'direct-global');
            scopes.push(declaredNames(t));
            const save = code;
            for (const st of t.body) visit(st, { strict: estrict, inFn: false, evalKind: kind, inWith: false, shadowFn: null });
            scopes.pop();
            code = save;
          }
        }
        break;
      }
      default: break;
    }
    for (const k of Object.keys(n)) {
      if (k === 'type' || k === 'start' || k === 'end') continue;
      const v = n[k];
      if (Array.isArray(v)) { for (const c of v) if (c && typeof c.type === 'string') visit(c, ctx); }
      else if (v && typeof v.type === 'string') visit(v, ctx);
    }
  };
  const scanPattern = (p, ctx) => {
    if (!p) return;
    switch (p.type) {
      case 'AssignmentPattern':
        if (p.left.type === 'ParenthesizedExpression' && unparen(p.left).type === 'Identifier' && isAnonDef(p.right)) add('KPAREN', p, unparen(p.left).name);
        if (p.left.type === 'Identifier') site(p.right, ctx, p, 'dstr-default');
        scanPattern(p.left, ctx);
        return;
      case 'ArrayPattern': for (const e of p.elements) scanPattern(e, ctx); return;
      case 'ObjectPattern': for (const pr of p.properties) scanPattern(pr.type === 'RestElement' ? pr.argument : pr.value, ctx); return;
      case 'RestElement': scanPattern(p.argument, ctx); return;
      default: return;
    }
  };
  const strict = isModule || directiveStrict(tree.body);
  scopes.push(declaredNames(tree));
  for (const s of tree.body) visit(s, { strict, inFn: false, evalKind: ctx0.evalKind, inWith: false, shadowFn: null });
  scopes.pop();
}
let ctx0 = { evalKind: null };

function meta(s) {
  const m = /\/\*---([\s\S]*?)---\*\//.exec(s);
  const b = m ? m[1] : '';
  const fl = /^flags:\s*\[([^\]]*)\]/m.exec(b);
  const neg = /^negative:\s*\n\s*phase:\s*(\w+)/m.exec(b) || /^negative:\s*\n\s*type:\s*\w+\s*\n\s*phase:\s*(\w+)/m.exec(b);
  return { flags: fl ? fl[1].split(',').map((x) => x.trim()) : [], negativePhase: neg ? neg[1] : null };
}
function finish(prefix, summary, hits) {
  fs.writeFileSync(prefix + '-summary.json', JSON.stringify(summary, null, 1) + '\n');
  fs.writeFileSync(prefix + '-hits.tsv', ['input\tclass\tat\tnote'].concat(hits).join('\n') + '\n');
  console.log(JSON.stringify(summary));
}
function countFiles(s, counts) {
  for (const k of Object.keys(counts)) s.files_by_class[k] = (s.files_by_class[k] || 0) + 1;
  for (const k of Object.keys(counts)) s.sites_by_class[k] = (s.sites_by_class[k] || 0) + counts[k];
  const reach = Object.keys(counts).filter((k) => /^(EVI_|EVDG_|WITH_|UNDECL_|SHADOW_)/.test(k));
  if (reach.length && counts.NAMEREAD) s.reach_and_nameread = (s.reach_and_nameread || 0) + 1;
}
const newSummary = () => ({ inputs: 0, parsed: 0, unparsed: 0, skipped_negative: 0, reach_and_nameread: 0, files_by_class: {}, sites_by_class: {} });
const sortSummary = (s) => { for (const k of ['files_by_class', 'sites_by_class']) s[k] = Object.fromEntries(Object.entries(s[k]).sort()); return s; };

const [mode, prefix, ...args] = process.argv.slice(2);
if (mode === 't262') {
  const [root, ...pops] = args;
  const summary = {}; const hits = [];
  for (const spec of pops) {
    const [pop, list] = spec.split('=');
    const s = newSummary();
    for (const rel of fs.readFileSync(list, 'utf8').split('\n').filter(Boolean)) {
      const text = fs.readFileSync(path.join(root, rel), 'utf8');
      const md = meta(text);
      s.inputs++;
      if (md.negativePhase === 'parse' || md.negativePhase === 'early') { s.skipped_negative++; continue; }
      const isModule = md.flags.includes('module');
      const code = md.flags.includes('onlyStrict') && !md.flags.includes('raw') ? '"use strict";\n' + text : text;
      const t = parse(code, isModule);
      if (!t) { s.unparsed++; hits.push(pop + '|' + rel + '\tUNPARSED\t-\t'); continue; }
      s.parsed++;
      const counts = {};
      ctx0 = { evalKind: null };
      analyse(t, isModule, pop + '|' + rel, hits, counts, code);
      countFiles(s, counts);
    }
    summary[pop] = sortSummary(s);
  }
  finish(prefix, summary, hits);
} else {
  const s = newSummary(); const hits = [];
  const one = (label, code, evalKind) => {
    s.inputs++;
    const t = parse(code, false);
    if (!t) { s.unparsed++; hits.push(label + '\tUNPARSED\t-\t'); return; }
    s.parsed++;
    const counts = {};
    ctx0 = { evalKind };
    analyse(t, false, label, hits, counts, code);
    countFiles(s, counts);
  };
  for (const f of args) {
    const text = fs.readFileSync(f, 'utf8');
    if (mode === 'files') one(path.basename(f), text, null);
    else if (mode === 'probes') {
      const t = parse(text, false);
      if (!t) continue;
      for (const st of t.body) {
        const e = st.type === 'ExpressionStatement' ? st.expression : null;
        if (!e || e.type !== 'CallExpression' || e.callee.name !== 'tt' || e.arguments.length < 2) continue;
        one(path.basename(f) + '|' + e.arguments[0].value, e.arguments[1].value, 'indirect');
      }
    } else if (mode === 'vectors') {
      let id = null;
      for (const l of text.split('\n')) {
        if (l.startsWith('id: ')) id = l.slice(4);
        else if (l.startsWith('script: ')) one(path.basename(f) + '|' + id, l.slice(8), null);
      }
    }
  }
  finish(prefix, sortSummary(s), hits);
}
