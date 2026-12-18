// RB-14 reviewer (lens predictions), paper only: an independent reach scan of commit 3c's designed change, over the
// records build_records.py wrote. node v22's bundled acorn (8.16.0), preserveParens. A restatement of ECMA-262's rules and of
// R3's compile-time strict flag as read in CreateClass/CreateFunction at f711a2b0; it decides nothing.
// Run: node --expose-internals review_scan.js <records.jsonl> <out-prefix>
// Classes (per function, arrow, method, accessor; eval strings and Function-constructor strings recursed):
//   PDIR   a body (program, function, eval code) whose strictness by R3's directive scan (parenthesised string literals
//          kept in the prologue, a parenthesised 'use strict' taken) differs from the model's (prologue ends at a '(')
//   MOV    a function or arrow strict by the model, sloppy by R3's flag. R3's flag: heritage, methods, accessors,
//          constructors, static blocks strict; computed keys, static field initialisers under the surrounding flag;
//          instance field initialisers strict only when the class has an explicit constructor (CreateClass L706 vs the
//          synthetic constructor L713-730: InitMembers Visit()s them under the surrounding flag)
//   MOVD   MOV under the designer's rule (instance fields always strict), for comparison
//   MOVI   MOV and not MOVD (an instance field of a constructor-less class)
//   FPEV   a non-arrow function with parameter expressions and a body var-scoped name equal to a parameter name
//   APEV   the same for an arrow;  ASV  an arrow without parameter expressions with such a name
//   NSXA   a non-arrow function, non-simple list without expressions, a body var-scoped `arguments`
//   PE     a function with parameter expressions;  PEA  PE with a body var-scoped `arguments`
'use strict';
const fs = require('fs');
const readline = require('readline');
const acorn = require('internal/deps/acorn/acorn/dist/acorn');

const [, , recordsPath, outPrefix] = process.argv;
const isFn = (n) => n && (n.type === 'FunctionDeclaration' || n.type === 'FunctionExpression' || n.type === 'ArrowFunctionExpression');
function parse(code, goal) {
  try {
    return acorn.parse(code, { ecmaVersion: 'latest', sourceType: goal === 'module' ? 'module' : 'script', allowHashBang: true,
      preserveParens: true, allowReturnOutsideFunction: false });
  } catch (e) { return null; }
}
function kids(n) {
  const out = [];
  for (const k of Object.keys(n)) {
    if (k === 'type' || k === 'start' || k === 'end') continue;
    const v = n[k];
    if (Array.isArray(v)) { for (const x of v) if (x && typeof x.type === 'string') out.push(x); }
    else if (v && typeof v.type === 'string') out.push(v);
  }
  return out;
}
function unparen(e) { let p = false; while (e && e.type === 'ParenthesizedExpression') { e = e.expression; p = true; } return [e, p]; }
// R3's HasUseStrictDirective: statements while each is an ExpressionStatement whose expression is a string literal
// (parentheses ignored, the bridge marks them only); true at the first whose literal token is exactly "use strict".
function r3Directive(stmts) {
  for (const s of stmts) {
    if (s.type !== 'ExpressionStatement') return false;
    const [e] = unparen(s.expression);
    if (!(e.type === 'Literal' && typeof e.value === 'string')) return false;
    if (e.raw === '"use strict"' || e.raw === "'use strict'") return true;
  }
  return false;
}
// The library's prologue: statements that open with a string token and hold only that literal.
function modelDirective(stmts) {
  for (const s of stmts) {
    if (s.type !== 'ExpressionStatement' || s.expression.type !== 'Literal' || typeof s.expression.value !== 'string') return false;
    if (s.expression.raw === '"use strict"' || s.expression.raw === "'use strict'") return true;
  }
  return false;
}
function patternNames(p, out) {
  if (!p) return;
  switch (p.type) {
    case 'Identifier': out.push(p.name); break;
    case 'AssignmentPattern': patternNames(p.left, out); break;
    case 'RestElement': patternNames(p.argument, out); break;
    case 'ArrayPattern': for (const e of p.elements) patternNames(e, out); break;
    case 'ObjectPattern': for (const q of p.properties) patternNames(q.type === 'RestElement' ? q.argument : q.value, out); break;
    case 'ParenthesizedExpression': patternNames(p.expression, out); break;
  }
}
function containsExpression(p) {
  if (!p) return false;
  switch (p.type) {
    case 'AssignmentPattern': return true;
    case 'RestElement': return containsExpression(p.argument);
    case 'ArrayPattern': return p.elements.some(containsExpression);
    case 'ObjectPattern': return p.properties.some((q) => q.type === 'RestElement' ? containsExpression(q.argument) : (q.computed || containsExpression(q.value)));
    default: return false;
  }
}
// VarScopedDeclarations of a function body: vars anywhere outside nested functions/classes, top-level (labelled) functions.
function varScoped(body) {
  const out = new Map(); // name -> 'var' | 'function'
  const add = (n, k) => { if (k === 'function' || !out.has(n)) out.set(n, k === 'function' ? 'function' : (out.get(n) || 'var')); };
  for (let s of body) {
    let inner = s;
    while (inner.type === 'LabeledStatement') inner = inner.body;
    if (inner.type === 'FunctionDeclaration') { add(inner.id.name, 'function'); continue; }
    collectVars(s, add);
  }
  return out;
}
function collectVars(n, add) {
  if (!n || isFn(n) || n.type === 'ClassDeclaration' || n.type === 'ClassExpression') return;
  if (n.type === 'VariableDeclaration' && n.kind === 'var') {
    for (const d of n.declarations) { const ns = []; patternNames(d.id, ns); for (const x of ns) add(x, 'var'); }
  }
  for (const c of kids(n)) {
    if (c.type === 'FunctionDeclaration') continue;
    if (/Expression$/.test(c.type) && c.type !== 'ExpressionStatement') continue;
    collectVars(c, add);
  }
}
function refsName(n, name) {
  let hit = false;
  (function w(x) { if (hit || !x) return; if (x.type === 'Identifier' && x.name === name) { hit = true; return; } for (const c of kids(x)) w(c); })(n);
  return hit;
}
function hasFnWithin(n) {
  let hit = false;
  (function w(x) { if (hit || !x) return; if (isFn(x) || x.type === 'MethodDefinition') { hit = true; return; } for (const c of kids(x)) w(c); })(n);
  return hit;
}

const totals = {}; const files = {}; const hits = [];
function bump(pop, cls, id) {
  totals[pop] = totals[pop] || {}; files[pop] = files[pop] || {};
  totals[pop][cls] = (totals[pop][cls] || 0) + 1;
  (files[pop][cls] = files[pop][cls] || new Set()).add(id);
}

function scanSource(pop, id, src, goal, ctx, where) {
  const ast = parse(src, goal);
  if (!ast) { bump(pop, where ? 'UNPARSED-' + where : 'UNPARSED', id); hits.push([pop, id, where ? 'UNPARSED-' + where : 'UNPARSED', '', '']); return; }
  const isModule = goal === 'module';
  const m0 = isModule || ctx.model || modelDirective(ast.body);
  const r0 = isModule || ctx.r3 || r3Directive(ast.body);
  if (!isModule && modelDirective(ast.body) !== r3Directive(ast.body)) { bump(pop, 'PDIR', id); hits.push([pop, id, 'PDIR', where || 'program', '']); }
  const declared = new Set();
  (function d(x) { if (!x) return; if (x.type === 'VariableDeclarator') patternNames(x.id, [].concat()) ; for (const c of kids(x)) d(c); })(ast);
  walk(ast, { model: m0, r3: r0, r3d: r0 }, pop, id, src);
}

function walk(n, ctx, pop, id, src) {
  if (!n) return;
  if (isFn(n)) return visitFn(n, ctx, ctx.forced || false, pop, id, src);
  if (n.type === 'ClassDeclaration' || n.type === 'ClassExpression') return visitClass(n, ctx, pop, id, src);
  if ((n.type === 'CallExpression' || n.type === 'NewExpression') && n.arguments.length) {
    const [callee] = unparen(n.callee);
    const lits = n.arguments.map((a) => (a.type === 'Literal' && typeof a.value === 'string') ? a.value : null);
    if (n.type === 'CallExpression' && callee.type === 'Identifier' && callee.name === 'eval' && lits[0] != null) {
      scanSource(pop, id, lits[0], 'sloppy', { model: ctx.r3, r3: ctx.r3 }, 'eval'); // eval code: one runtime flag on both sides (the call site's compile-time flag); a MOV caller carries 'eval'
    } else if (callee.type === 'Identifier' && callee.name === 'Function' && lits.every((x) => x != null)) {
      const body = lits[lits.length - 1]; const ps = lits.slice(0, -1).join(',');
      scanSource(pop, id, '(function anonymous(' + ps + '\n) {\n' + body + '\n})', 'sloppy', { model: false, r3: false }, 'Function');
    }
  }
  for (const c of kids(n)) walk(c, { model: ctx.model, r3: ctx.r3, r3d: ctx.r3d }, pop, id, src);
}

function visitFn(f, ctx, forced, pop, id, src) {
  const isArrow = f.type === 'ArrowFunctionExpression';
  const block = f.body.type === 'BlockStatement';
  const own = block ? f.body.body : [];
  const fm = ctx.model || forced || (block && modelDirective(own));
  const fr = ctx.r3 || forced || (block && r3Directive(own));
  const frd = ctx.r3d || forced || (block && r3Directive(own));
  if (block && modelDirective(own) !== r3Directive(own)) { bump(pop, 'PDIR', id); hits.push([pop, id, 'PDIR', 'function', src.slice(f.start, Math.min(f.end, f.start + 160))]); }
  if (fm && !fr) {
    bump(pop, 'MOV', id);
    const text = src.slice(f.start, f.end);
    const feats = [];
    if (!isArrow && /\bthis\b/.test(text)) feats.push('this');
    if (/\barguments\b/.test(text)) feats.push('arguments');
    if (/\beval\s*\(/.test(text)) feats.push('eval');
    if (/\bdelete\b/.test(text)) feats.push('delete');
    if (/[^=!<>]=[^=>]|\+\+|--|[+\-*\/%&|^]=/.test(text.slice(text.indexOf('{') + 1))) feats.push('store');
    if (/caller|callee/.test(text)) feats.push('caller');
    hits.push([pop, id, (frd ? 'MOVI' : 'MOVD'), isArrow ? 'arrow' : 'function', feats.join(',') + ' | ' + text.slice(0, 200).replace(/\s+/g, ' ')]);
    bump(pop, frd ? 'MOVI' : 'MOVD', id);
  }
  // FF4 classes
  const pn = []; for (const p of f.params) patternNames(p, pn);
  const simple = f.params.every((p) => p.type === 'Identifier');
  const pe = f.params.some(containsExpression);
  if (block) {
    const vs = varScoped(own);
    const shared = pn.filter((x) => vs.has(x));
    if (pe) { bump(pop, 'PE', id); if (!isArrow && vs.has('arguments')) bump(pop, 'PEA', id); }
    if (shared.length) {
      const cls = pe ? (isArrow ? 'APEV' : 'FPEV') : (isArrow ? 'ASV' : null);
      if (cls) {
        bump(pop, cls, id);
        const closures = f.params.some((p) => hasFnWithin(p) && shared.some((s) => refsName(p, s)));
        const fdecl = shared.some((s) => vs.get(s) === 'function');
        hits.push([pop, id, cls, (closures ? 'paramClosureRefs' : 'noParamClosureRef') + (fdecl ? ',fdecl' : ''), shared.join(',') + ' | ' + src.slice(f.start, Math.min(f.end, f.start + 220)).replace(/\s+/g, ' ')]);
      }
    }
    if (!isArrow && !simple && !pe && vs.has('arguments')) { bump(pop, 'NSXA', id); hits.push([pop, id, 'NSXA', '', src.slice(f.start, Math.min(f.end, f.start + 160))]); }
  }
  const inner = { model: fm, r3: fr, r3d: frd };
  for (const p of f.params) walk(p, inner, pop, id, src);
  walk(f.body, inner, pop, id, src);
}

function visitClass(c, ctx, pop, id, src) {
  if (c.superClass) walk(c.superClass, { model: true, r3: true, r3d: true }, pop, id, src);
  const hasCtor = c.body.body.some((e) => e.type === 'MethodDefinition' && e.kind === 'constructor');
  for (const e of c.body.body) {
    if (e.computed && e.key) walk(e.key, { model: true, r3: ctx.r3, r3d: ctx.r3d }, pop, id, src);
    if (e.type === 'MethodDefinition') visitFn(e.value, { model: true, r3: true, r3d: true }, true, pop, id, src);
    else if (e.type === 'PropertyDefinition' && e.value) {
      if (e.static) walk(e.value, { model: true, r3: ctx.r3, r3d: ctx.r3d }, pop, id, src);
      else walk(e.value, { model: true, r3: hasCtor ? true : ctx.r3, r3d: true }, pop, id, src);
    } else if (e.type === 'StaticBlock') for (const s of e.body) walk(s, { model: true, r3: true, r3d: true }, pop, id, src);
  }
}

function probeSources(src) {
  const ast = parse(src, 'sloppy'); const out = [];
  (function w(x) {
    if (!x) return;
    if (x.type === 'CallExpression' && x.callee.type === 'Identifier' && x.callee.name === 'tt' && x.arguments.length >= 2 && x.arguments[1].type === 'Literal')
      out.push([x.arguments[0].value, x.arguments[1].value]);
    for (const c of kids(x)) w(c);
  })(ast);
  return out;
}

(async () => {
  const rl = readline.createInterface({ input: fs.createReadStream(recordsPath, 'utf8'), crlfDelay: Infinity });
  for await (const line of rl) {
    if (!line) continue;
    const r = JSON.parse(line);
    bump(r.pop, 'records', r.id);
    if (r.goal === 'probes') {
      for (const [pid, psrc] of probeSources(r.src)) { bump(r.pop, 'probes', pid); scanSource(r.pop, pid, psrc, 'sloppy', { model: false, r3: false }, ''); }
      continue;
    }
    scanSource(r.pop, r.id, r.src, r.goal, { model: false, r3: false }, '');
  }
  const summary = {};
  for (const pop of Object.keys(files)) { summary[pop] = {}; for (const cls of Object.keys(files[pop]).sort()) summary[pop][cls] = files[pop][cls].size; }
  fs.writeFileSync(outPrefix + '-summary.json', JSON.stringify(summary, null, 1) + '\n');
  fs.writeFileSync(outPrefix + '-hits.tsv', hits.map((h) => h.map((x) => String(x).replace(/[\t\n\r]/g, ' ')).join('\t')).join('\n') + '\n');
  console.log(JSON.stringify(summary));
})();
