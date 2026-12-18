// RB-20 (SJL-15.5 B-1 redo), reader tests-and-moves, paper only: which gated inputs hold the shapes commit 3e's change
// (`arguments` and Annex B aliases: FF3, FF5's rest, AB1's rest) reads, with node v22's bundled acorn. A restatement of
// ECMA-262's rules (FunctionDeclarationInstantiation steps 15-22 and 32, B.3.2 / B.3.3, PerformEval), not the library's
// model: it decides nothing. Approximate where marked (~). The CI classes restate scan3c-design.js's (rb14, revision 3).
// Run: node --expose-internals scan3e.js <mode> <out-prefix> ...
//   t262 <out-prefix> <suite-root> <pop>=<file-list> ...   (onlyStrict as a prologue; module flag; negatives counted only)
//   corpus <out-prefix> <suite-root> <manifest> [<jv-root>] T rows (and J/V rows with a jv root), each goal
//   files <out-prefix> <file.js>...                          each a Script
//   probes <out-prefix> <probes.js>...                       tt(id, source) lines, each source a Script
//   vectors <out-prefix> <scripts.tsv>                       path, id, script
// Classes (sites; an input counts once per class in files_by_class):
//   ARGM   a non-arrow function whose own code (params and body, through arrows) reads `arguments` and that gets a
//          mapped arguments object (sloppy, simple parameter list, no parameter/lexical/function named arguments)
//   ARGU   the same, unmapped (strict or non-simple)
//   ARGMW  ARGM where the code also assigns or updates a parameter or an `arguments[...]` element (the mapping observable)
//   ARGA   an `arguments` read inside an arrow (lexical): the arrow's enclosing non-arrow function supplies it
//   ARGAT  an `arguments` read inside an arrow with no enclosing non-arrow function (Script or eval top level; R-3a-5's
//          spread, CI-5/CI-10)
//   ARGS   an `arguments` read at a Script's (or global eval code's) own top level, outside every function (R-3a-5)
//   ARGP   `arguments` read in a non-arrow function's parameter expressions; ARGPA in an arrow's
//   ARGPN  a parameter named `arguments`
//   ARGV   a body `var arguments` in a non-arrow function; ARGFN a top-level `function arguments`; ARGLX a lexical one
//   ARGDEL `delete arguments` anywhere
//   EVDA   a direct eval whose literal source declares `arguments` (var or function) ; EVDAP in parameter expressions
//   EVB    a sloppy non-arrow function with a direct eval in its body (own code, through arrows) ; EVP in its params
//   EVBA   the same for an arrow ; EVPA in an arrow's params
//   EVBP   a function holding direct evals in both its parameters and its body
//   PEV1   `(eval)(...)` / `((eval))(...)`: a parenthesised direct eval callee (K5) ; PEVS the same in strict code
//   IEV    an indirect form: `(0, eval)(...)`, `x = eval; x(...)` not counted (~ only the comma form)
//   BFN    a sloppy, plain block or case function declaration (B.3.3 candidate) ; by var scope: BFNP (Script), BFNF
//          (function), BFNA (arrow), BFNE (eval code), BFNS (static block)
//   IFFN   an if-clause function declaration (sloppy) ; SWFN a case-clause one (sloppy)
//   BFXP   a BFN skipped for a parameter of the name (non-arrow) ; BFXA skipped for an arrow parameter (K1)
//   BFXL   a BFN skipped for a lexical declaration of the name in an enclosing block or the var scope's top level (K1 ~)
//   BFXLL  BFXL where the lexical declaration follows the function in source order (K1 "a later lexical declaration" ~)
//   BFARG  a BFN named `arguments` in a function (K14) ; BFARGA in an arrow (R-3c-7) ; BFARGT at Script/eval top (CI12)
//   BFNNS  a BFN in a non-arrow function with a non-simple parameter list ; BFNAN in an arrow with non-simple params (K1)
//   CI11   `delete arguments` whose nearest non-arrow function is none, inside an arrow
//   CI12   a block-level or switch-case `function arguments` with no enclosing function, in sloppy code
//   CI13A  a sloppy function or arrow with a direct eval in its body and none in its params, whose params hold a function
//   CI13   CI13A where the function is an arrow
//   CI14   a sloppy arrow with a direct eval in its body, nested (through arrows) in an arrow or function whose body holds
//          a direct eval, `arguments` named in either
'use strict';
const fs = require('fs');
const path = require('path');
const acorn = require('internal/deps/acorn/acorn/dist/acorn');

function parse(code, module) {
  try { return acorn.parse(code, { ecmaVersion: 'latest', sourceType: module ? 'module' : 'script', allowHashBang: true }); }
  catch (e) { return null; }
}
const isFn = (n) => n && (n.type === 'FunctionDeclaration' || n.type === 'FunctionExpression' || n.type === 'ArrowFunctionExpression');
const isArrow = (n) => n && n.type === 'ArrowFunctionExpression';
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
const simpleParams = (params) => params.every((p) => p.type === 'Identifier');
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
const isDirectEval = (n) => n.type === 'CallExpression' && n.callee.type === 'Identifier' && n.callee.name === 'eval';
const isParenEval = (n, src) => n.type === 'CallExpression' && n.callee.type === 'Identifier' && n.callee.name === 'eval' && src && src[n.callee.start - 1] === '(' ;
// Own code of a function (through arrows, not into non-arrow functions or class bodies' methods): does it hold f(x)?
function ownHas(root, pred, throughArrows) {
  let found = false;
  const visit = (n, top) => {
    if (!n || found || typeof n.type !== 'string') return;
    if (!top && isFn(n) && !(throughArrows && isArrow(n))) return;
    if (!top && (n.type === 'ClassBody')) return;
    if (pred(n)) { found = true; return; }
    for (const c of children(n)) visit(c, false);
  };
  visit(root, true);
  return found;
}
const readsArguments = (n) => n.type === 'Identifier' && n.name === 'arguments';
// Top-level var/function names of a body (to the next function boundary), and lexical names at the top level.
function bodyDecls(stmts) {
  const vars = new Set(); const fns = new Set(); const lex = new Set();
  const visit = (n, isTop) => {
    if (!n) return;
    switch (n.type) {
      case 'VariableDeclaration':
        if (n.kind === 'var') for (const d of n.declarations) for (const nm of boundNames(d.id, [])) vars.add(nm);
        else if (isTop) for (const d of n.declarations) for (const nm of boundNames(d.id, [])) lex.add(nm);
        return;
      case 'FunctionDeclaration': if (isTop && n.id) fns.add(n.id.name); return;
      case 'ClassDeclaration': if (isTop && n.id) lex.add(n.id.name); return;
      case 'ForStatement': visit(n.init, false); visit(n.body, false); return;
      case 'ForInStatement': case 'ForOfStatement': visit(n.left, false); visit(n.body, false); return;
      case 'LabeledStatement': visit(n.body, isTop); return;
      default:
        if (isFn(n) || n.type === 'StaticBlock' || n.type === 'ClassExpression') return;
        for (const c of children(n)) if (/Statement$|Declaration$|^SwitchCase$|^CatchClause$/.test(c.type)) visit(c, false);
    }
  };
  for (const s of stmts) visit(s, true);
  return { vars, fns, lex };
}
function lexicalOf(stmts) {
  const out = [];
  for (const s of stmts) {
    if (s.type === 'VariableDeclaration' && s.kind !== 'var') for (const d of s.declarations) for (const nm of boundNames(d.id, [])) out.push({ name: nm, at: s.start });
    else if (s.type === 'ClassDeclaration' && s.id) out.push({ name: s.id.name, at: s.start });
  }
  return out;
}

function analyse(tree, isModule, label, hits, counts, src, evalCtx) {
  const add = (cls, node, note) => {
    counts[cls] = (counts[cls] || 0) + 1;
    hits.push(label + '\t' + cls + '\t' + (node ? node.start : '-') + (note ? '\t' + note : ''));
  };
  // ctx: {strict, fn (nearest function node), nonArrow (nearest non-arrow function), varScope ('script'|'function'|
  // 'arrow'|'eval'|'static'), varNode, inParams, lexChain:[{names:Map name->start}], evalTop (in eval code with no fn)}
  const visitFn = (n, ctx) => {
    const body = n.body.type === 'BlockStatement' ? n.body.body : null;
    const strict = ctx.strict || (body && directiveStrict(body));
    const arrow = isArrow(n);
    const pnames = n.params.flatMap((p) => boundNames(p, []));
    const simple = simpleParams(n.params);
    const pe = hasExpr(n.params);
    const d = body ? bodyDecls(body) : { vars: new Set(), fns: new Set(), lex: new Set() };
    if (pnames.includes('arguments')) add('ARGPN', n);
    if (!arrow) {
      if (d.vars.has('arguments')) add('ARGV', n);
      if (d.fns.has('arguments')) add('ARGFN', n);
      if (d.lex.has('arguments')) add('ARGLX', n);
      const reads = ownHas(n.body, readsArguments, true) || n.params.some((p) => ownHas(p, readsArguments, true));
      const objectNeeded = !pnames.includes('arguments') && (pe || !(d.fns.has('arguments') || d.lex.has('arguments')));
      if (reads && objectNeeded) {
        if (!strict && simple) {
          add('ARGM', n);
          const writes = ownHas(n.body, (x) => (x.type === 'AssignmentExpression' || x.type === 'UpdateExpression') && (() => {
            const t = x.type === 'AssignmentExpression' ? x.left : x.argument;
            if (t.type === 'Identifier' && pnames.includes(t.name)) return true;
            if (t.type === 'MemberExpression' && t.object.type === 'Identifier' && t.object.name === 'arguments') return true;
            return false;
          })(), true);
          if (writes) add('ARGMW', n);
        } else add('ARGU', n);
      }
      for (const p of n.params) if (hasExpr([p]) && ownHas(p, readsArguments, true)) { add('ARGP', p); break; }
    } else {
      for (const p of n.params) if (hasExpr([p]) && ownHas(p, readsArguments, true)) { add('ARGPA', p); break; }
    }
    if (!strict) {
      const evalInBody = ownHas(n.body, isDirectEval, true);
      const evalInParams = n.params.some((p) => ownHas(p, isDirectEval, true));
      if (evalInBody) add(arrow ? 'EVBA' : 'EVB', n);
      if (evalInParams) add(arrow ? 'EVPA' : 'EVP', n);
      if (evalInBody && evalInParams) add('EVBP', n);
      if (evalInBody && !evalInParams && n.params.some((p) => ownHas(p, (x) => x !== p && isFn(x), false) || isFn(p))) { add('CI13A', n); if (arrow) add('CI13', n); }
      if (arrow && evalInBody && ctx.fn) {
        const outer = ctx.fn;
        if (ownHas(outer.body, isDirectEval, true) && (ownHas(n, readsArguments, true) || ownHas(outer, readsArguments, true))) add('CI14', n);
      }
    }
    const varScope = arrow ? 'arrow' : 'function';
    const c2 = { strict, fn: n, nonArrow: arrow ? ctx.nonArrow : n, varScope, varNode: n, fnInfo: { pnames, simple, arrow, pe },
      inParams: true, lexChain: [], evalTop: false };
    const visitPattern = (p) => {
      if (!p) return;
      if (p.type === 'Identifier') return;
      if (p.type === 'AssignmentPattern') { visitPattern(p.left); visit(p.right, c2, p, 'right'); return; }
      if (p.type === 'ObjectPattern') { for (const q of p.properties) { if (q.type === 'RestElement') visitPattern(q.argument); else { if (q.computed) visit(q.key, c2, q, 'key'); visitPattern(q.value); } } return; }
      if (p.type === 'ArrayPattern') { for (const q of p.elements) visitPattern(q); return; }
      if (p.type === 'RestElement') { visitPattern(p.argument); return; }
      visit(p, c2, null, 'param');
    };
    for (const p of n.params) visitPattern(p);
    const c3 = { ...c2, inParams: false };
    if (body) {
      c3.lexChain = [new Map(lexicalOf(body).map((x) => [x.name, x.at]))];
      for (const s of body) { blockFn(s, c3, 'top'); visit(s, c3); }
    } else visit(n.body, c3);
  };
  const blockFn = (s, ctx, where) => {
    if (where === 'top') return;
    if (s.type !== 'FunctionDeclaration' || !s.id) return;
    if (ctx.strict) return;
    if (s.generator || s.async) return;
    const name = s.id.name;
    add('BFN', s, where + ':' + name);
    add({ script: 'BFNP', function: 'BFNF', arrow: 'BFNA', eval: 'BFNE', static: 'BFNS' }[ctx.varScope] || 'BFN?', s, name);
    if (where === 'if') add('IFFN', s, name);
    if (where === 'case') add('SWFN', s, name);
    const fi = ctx.fnInfo;
    if (fi && ctx.varScope !== 'eval') {
      if (!fi.simple) add(fi.arrow ? 'BFNAN' : 'BFNNS', s, name);
      if (fi.pnames.includes(name)) add(fi.arrow ? 'BFXA' : 'BFXP', s, name);
    }
    let lexAt = null;
    for (const m of ctx.lexChain) if (m.has(name)) lexAt = m.get(name);
    if (lexAt !== null) { add('BFXL', s, name); if (lexAt > s.start) add('BFXLL', s, name); }
    if (name === 'arguments') {
      if (ctx.varScope === 'function') add('BFARG', s);
      else if (ctx.varScope === 'arrow') add('BFARGA', s);
      else if (ctx.varScope === 'script' || (ctx.varScope === 'eval' && ctx.evalTop)) { add('BFARGT', s); add('CI12', s); }
    }
  };
  const visit = (n, ctx, parent, key) => {
    if (!n || typeof n.type !== 'string') return;
    switch (n.type) {
      case 'FunctionDeclaration': case 'FunctionExpression': case 'ArrowFunctionExpression':
        visitFn(n, ctx); return;
      case 'Identifier':
        if (n.name === 'arguments' && parent) {
          if (parent.type === 'MemberExpression' && key === 'property' && !parent.computed) return;
          if ((parent.type === 'Property' || parent.type === 'MethodDefinition' || parent.type === 'PropertyDefinition') && key === 'key' && !parent.computed) return;
          if (parent.type === 'VariableDeclarator' && key === 'id') return;
          if (isFn(parent) && key === 'id') return;
        }
        if (n.name === 'arguments' && key !== 'params') {
          if (!ctx.fn) { if (!ctx.evalFn) add('ARGS', n); }
          else if (isArrow(ctx.fn) && !ctx.nonArrow && !ctx.evalFn) add('ARGAT', n);
          else if (isArrow(ctx.fn)) add('ARGA', n);
        }
        return;
      case 'UnaryExpression':
        if (n.operator === 'delete' && n.argument.type === 'Identifier' && n.argument.name === 'arguments') {
          add('ARGDEL', n);
          if (!ctx.nonArrow && !ctx.evalFn && ctx.fn && isArrow(ctx.fn)) add('CI11', n);
        }
        visit(n.argument, ctx, n, 'argument');
        return;
      case 'BlockStatement': case 'StaticBlock': {
        if (n.type === 'StaticBlock') {
          const c2 = { ...ctx, strict: true, fn: n, nonArrow: n, varScope: 'static', fnInfo: null, lexChain: [new Map(lexicalOf(n.body).map((x) => [x.name, x.at]))] };
          for (const s of n.body) visit(s, c2, n, 'body');
          return;
        }
        const lex = lexicalOf(n.body);
        const c2 = { ...ctx, lexChain: ctx.lexChain.concat([new Map(lex.map((x) => [x.name, x.at]))]) };
        for (const s of n.body) { blockFn(s, c2, 'block'); visit(s, c2, n, 'body'); }
        return;
      }
      case 'SwitchStatement': {
        visit(n.discriminant, ctx, n, 'discriminant');
        const all = n.cases.flatMap((c) => c.consequent);
        const c2 = { ...ctx, lexChain: ctx.lexChain.concat([new Map(lexicalOf(all).map((x) => [x.name, x.at]))]) };
        for (const c of n.cases) { visit(c.test, c2, c, 'test'); for (const s of c.consequent) { blockFn(s, c2, 'case'); visit(s, c2, c, 'consequent'); } }
        return;
      }
      case 'IfStatement': {
        visit(n.test, ctx, n, 'test');
        for (const c of [n.consequent, n.alternate]) {
          if (c && c.type === 'FunctionDeclaration') blockFn(c, ctx, 'if');
          visit(c, ctx, n, 'consequent');
        }
        return;
      }
      case 'ClassDeclaration': case 'ClassExpression': {
        const c2 = { ...ctx, strict: true };
        for (const c of children(n)) visit(c, c2, n, 'class');
        return;
      }
      case 'CallExpression': {
        if (isDirectEval(n)) {
          if (src && /\(\s*$/.test(src.slice(Math.max(0, n.callee.start - 8), n.callee.start)) && /^\s*\)/.test(src.slice(n.callee.end, n.callee.end + 8))) add(ctx.strict ? 'PEVS' : 'PEV1', n);
          const a = n.arguments[0];
          const s = a && a.type === 'Literal' && typeof a.value === 'string' ? a.value : (a && a.type === 'TemplateLiteral' && a.expressions.length === 0 ? a.quasis[0].value.cooked : null);
          if (s != null && (ctx.evalDepth || 0) < 3) {
            const t = parse(s, false);
            if (t) {
              const d = bodyDecls(t.body);
              if (d.vars.has('arguments') || d.fns.has('arguments')) add(ctx.inParams ? 'EVDAP' : 'EVDA', n);
              const estrict = ctx.strict || directiveStrict(t.body);
              const sub = { strict: estrict, fn: ctx.fn, nonArrow: ctx.nonArrow, varScope: estrict ? 'evalstrict' : 'eval', varNode: t,
                fnInfo: ctx.fnInfo, inParams: false, lexChain: [new Map(lexicalOf(t.body).map((x) => [x.name, x.at]))],
                evalTop: !ctx.fn, evalFn: !!ctx.fn, evalDepth: (ctx.evalDepth || 0) + 1 };
              const save = src; src = s;
              for (const st of t.body) visit(st, sub, t, 'body');
              src = save;
            }
          }
        } else if (n.callee.type === 'SequenceExpression' && n.callee.expressions.length === 2 && n.callee.expressions[1].type === 'Identifier' && n.callee.expressions[1].name === 'eval') add('IEV', n);
        for (const c of children(n)) visit(c, ctx, n, c === n.callee ? 'callee' : 'arguments');
        return;
      }
      default:
        for (const k of Object.keys(n)) {
          if (k === 'type' || k === 'start' || k === 'end') continue;
          const v = n[k];
          if (Array.isArray(v)) { for (const c of v) if (c && typeof c.type === 'string') visit(c, ctx, n, k); }
          else if (v && typeof v.type === 'string') visit(v, ctx, n, k);
        }
    }
  };
  const strict = isModule || directiveStrict(tree.body);
  const top = Object.assign({ strict, fn: null, nonArrow: null, varScope: 'script', fnInfo: null, inParams: false,
    lexChain: [new Map(lexicalOf(tree.body).map((x) => [x.name, x.at]))], evalTop: false }, evalCtx || {});
  for (const s of tree.body) visit(s, top, tree, 'body');
}

function meta(s) {
  const m = /\/\*---([\s\S]*?)---\*\//.exec(s);
  const b = m ? m[1] : '';
  const fl = /^flags:\s*\[([^\]]*)\]/m.exec(b);
  const neg = /^negative:\s*\n\s*phase:\s*(\w+)\s*\n\s*type:\s*(\w+)/m.exec(b) || /^negative:\s*\n\s*type:\s*(\w+)\s*\n\s*phase:\s*(\w+)/m.exec(b);
  return { flags: fl ? fl[1].split(',').map((x) => x.trim()) : [], negative: neg ? neg[0].replace(/\s+/g, ' ') : null };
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
      if (md.negative) { s.negative++; continue; }
      const isModule = md.flags.includes('module');
      const code = md.flags.includes('onlyStrict') && !md.flags.includes('raw') ? '"use strict";\n' + text : text;
      const t = parse(code, isModule);
      if (!t) { s.unparsed++; hits.push(pop + '|' + rel + '\tUNPARSED\t-'); continue; }
      s.parsed++;
      const counts = {};
      analyse(t, isModule, pop + '|' + rel, hits, counts, code);
      countFiles(s, counts);
    }
    summary[pop] = sortSummary(s);
  }
  finish(prefix, summary, hits);
} else if (mode === 'corpus') {
  const [root, manifest, jvroot] = args;
  const s = newSummary(); const hits = [];
  for (const l of fs.readFileSync(manifest, 'utf8').split('\n')) {
    if (!l || l[0] === '#' || l.startsWith('id\t')) continue;
    const [id, origin, rel, , goal, , negative] = l.split('\t');
    if (origin !== 'test262' && !jvroot) continue;
    if (goal === 'raw' || goal === 'json') continue;
    s.inputs++;
    if (negative && negative !== '-') { s.negative++; continue; }
    const text = fs.readFileSync(path.join(origin === 'test262' ? root : jvroot, rel), 'utf8');
    const isModule = goal === 'module';
    const t = parse(text, isModule);
    if (!t) { s.unparsed++; continue; }
    s.parsed++;
    const counts = {};
    analyse(t, isModule, id + '|' + rel, hits, counts, text);
    countFiles(s, counts);
  }
  finish(prefix, sortSummary(s), hits);
} else {
  const s = newSummary(); const hits = [];
  const one = (label, code) => {
    s.inputs++;
    const t = parse(code, false);
    if (!t) { s.unparsed++; hits.push(label + '\tUNPARSED\t-'); return; }
    s.parsed++;
    const counts = {};
    analyse(t, false, label, hits, counts, code);
    countFiles(s, counts);
  };
  for (const f of args) {
    const text = fs.readFileSync(f, 'utf8');
    if (mode === 'files') one(path.basename(f), text);
    else if (mode === 'probes') {
      const t = parse(text, false);
      if (!t) continue;
      for (const st of t.body) {
        const e = st.type === 'ExpressionStatement' ? st.expression : null;
        if (!e || e.type !== 'CallExpression' || e.callee.name !== 'tt' || e.arguments.length < 2) continue;
        one(e.arguments[0].value, e.arguments[1].value);
      }
    } else if (mode === 'vectors') {
      for (const l of text.split('\n').slice(1)) { if (!l) continue; const [p, id, script] = l.split('\t'); one(p + '|' + id, script); }
    }
  }
  finish(prefix, sortSummary(s), hits);
}
