// RB-20 predictions reviewer, paper only: an independent scan (not the designer's scan3e.js) for the shapes design-3e
// predicts to move. Run: node --expose-internals myscan.js <root> <list-file> <out-prefix>
'use strict';
const fs = require('fs');
const path = require('path');
const acorn = require('internal/deps/acorn/acorn/dist/acorn');
const [root, listFile, outPrefix] = process.argv.slice(2);
const files = fs.readFileSync(listFile, 'utf8').split('\n').filter(Boolean);
const hits = [];
const counts = {};
let parsed = 0, unparsed = 0;
function hit(file, cls, node, note) { hits.push([file, cls, node ? node.start : '', note || ''].join('\t')); (counts[cls] = counts[cls] || new Set()).add(file); }
function boundNames(p, out) {
  if (!p) return out;
  switch (p.type) {
    case 'Identifier': out.push(p.name); break;
    case 'AssignmentPattern': boundNames(p.left, out); break;
    case 'RestElement': boundNames(p.argument, out); break;
    case 'ArrayPattern': for (const e of p.elements) boundNames(e, out); break;
    case 'ObjectPattern': for (const pr of p.properties) boundNames(pr.type === 'RestElement' ? pr.argument : pr.value, out); break;
  }
  return out;
}
function hasExpr(p) {
  if (!p) return false;
  switch (p.type) {
    case 'AssignmentPattern': return true;
    case 'RestElement': return hasExpr(p.argument);
    case 'ArrayPattern': return p.elements.some(hasExpr);
    case 'ObjectPattern': return p.properties.some((pr) => pr.type === 'RestElement' ? hasExpr(pr.argument) : (pr.computed || hasExpr(pr.value)));
    default: return false;
  }
}
function collectVarNames(stmts, out) {
  const visit = (n) => {
    if (!n || typeof n.type !== 'string') return;
    if (/Function|Class/.test(n.type)) return;
    if (n.type === 'VariableDeclaration' && n.kind === 'var') for (const d of n.declarations) boundNames(d.id, out);
    for (const k of Object.keys(n)) { if (k === 'type') continue; const v = n[k]; if (Array.isArray(v)) v.forEach(visit); else if (v && typeof v.type === 'string') visit(v); }
  };
  stmts.forEach(visit);
}
function isSimple(params) { return params.every((p) => p.type === 'Identifier'); }
function hasUseStrict(body) {
  for (const s of body) { if (s.type === 'ExpressionStatement' && s.directive !== undefined) { if (s.directive === 'use strict') return true; } else break; }
  return false;
}
function lexNamesOf(stmts) {
  // let/const/class declarations directly in a statement list (function declarations handled separately)
  const out = [];
  for (const s of stmts) {
    if (s.type === 'VariableDeclaration' && s.kind !== 'var') for (const d of s.declarations) for (const n of boundNames(d.id, [])) out.push([n, s.start]);
    if (s.type === 'ClassDeclaration' && s.id) out.push([s.id.name, s.start]);
  }
  return out;
}
function isDirectEvalCall(n) {
  if (n.type !== 'CallExpression' || n.optional) return false;
  let c = n.callee; while (c.type === 'ParenthesizedExpression') c = c.expression;
  return c.type === 'Identifier' && c.name === 'eval';
}
function scanFile(file, src, isModule, onlyStrict) {
  let ast;
  const opts = { ecmaVersion: 'latest', sourceType: isModule ? 'module' : 'script', preserveParens: true, allowHashBang: true };
  try { ast = acorn.parse((onlyStrict ? '"use strict";\n' : '') + src, opts); } catch (e) { unparsed++; return; }
  parsed++;
  // fn frames: {kind:'script'|'function'|'arrow', strict, params:[names], simple, node, varScopeLex:[[n,pos]]}
  // block frames: {lex:[[n,pos]], catchSimple:name|null}
  function walk(node, ctx) {
    if (!node || typeof node.type !== 'string') return;
    const t = node.type;
    const fn = ctx.fn;
    if (t === 'Identifier' && ctx.ref && node.name === 'arguments') {
      // reference to arguments
      const owner = ctx.fnStack.slice().reverse().find((f) => f.kind === 'function');
      if (!owner && !isModule) hit(file, ctx.fnStack.some((f) => f.kind === 'arrow') ? 'ARGAT' : 'ARGS', node);
      if (owner && !owner.strict && owner.simple && fn.strict && fn !== owner) hit(file, 'ARGSTRICTIN', node, 'sloppy simple owner, strict inner code');
      if (owner && !owner.strict && owner.simple && ctx.strictHere && !fn.strict) hit(file, 'ARGSTRICTIN', node, 'class/strict region');
      return;
    }
    if (t === 'FunctionDeclaration' || t === 'FunctionExpression' || t === 'ArrowFunctionExpression') {
      const kind = t === 'ArrowFunctionExpression' ? 'arrow' : 'function';
      const bodyStmts = node.body.type === 'BlockStatement' ? node.body.body : [];
      const strict = ctx.strictHere || fn.strict || hasUseStrict(bodyStmts);
      const params = []; for (const p of node.params) boundNames(p, params);
      const f = { kind, strict, params, simple: isSimple(node.params), node, varScopeLex: lexNamesOf(bodyStmts) };
      if (kind === 'arrow' && !node.params.some(hasExpr)) { const vn = []; collectVarNames(bodyStmts, vn); for (const n of bodyStmts) if (n.type === 'FunctionDeclaration') vn.push(n.id.name); for (const n of vn) if (params.includes(n)) hit(file, 'ASV', node, n); }
      if (t === 'FunctionDeclaration' && ctx.blockDepth > 0 && !node.generator && !node.async && !fn.strict && !ctx.strictHere) blockFunction(node, ctx);
      if (t === 'FunctionDeclaration' && ctx.ifClause) hit(file, 'IFFN', node);
      const nctx = { fn: f, fnStack: ctx.fnStack.concat([f]), blocks: [], blockDepth: 0, ref: true, strictHere: strict, inClassHead: false };
      for (const p of node.params) walkPattern(p, nctx);
      if (node.body.type === 'BlockStatement') for (const s of node.body.body) walk(s, nctx); else walk(node.body, nctx);
      return;
    }
    if (t === 'ClassDeclaration' || t === 'ClassExpression') {
      const cctx = Object.assign({}, ctx, { strictHere: true, ifClause: false });
      if (node.superClass) walk(node.superClass, Object.assign({}, cctx, { inClassHead: 'heritage' }));
      for (const m of node.body.body) {
        if (m.computed && m.key) walk(m.key, Object.assign({}, cctx, { inClassHead: 'key' }));
        if (m.type === 'MethodDefinition') walk(m.value, cctx);
        else if (m.type === 'PropertyDefinition' && m.value) {
          const f = { kind: 'function', strict: true, params: [], simple: true, node: m, varScopeLex: [] };
          walk(m.value, { fn: f, fnStack: ctx.fnStack.concat([f]), blocks: [], blockDepth: 0, ref: true, strictHere: true });
        } else if (m.type === 'StaticBlock') {
          const f = { kind: 'function', strict: true, params: [], simple: true, node: m, varScopeLex: lexNamesOf(m.body) };
          for (const s of m.body) walk(s, { fn: f, fnStack: ctx.fnStack.concat([f]), blocks: [], blockDepth: 0, ref: true, strictHere: true });
        }
      }
      return;
    }
    if (t === 'CallExpression' && isDirectEvalCall(node)) {
      const owner = ctx.fnStack.slice().reverse().find((f) => f.kind === 'function');
      if (ctx.inClassHead && owner) hit(file, 'EVCLS' + (ctx.inClassHead === 'heritage' ? 'H' : 'K'), node);
      if (ctx.inPatternDefault && owner) hit(file, 'EVPATDEF', node, ctx.inPatternDefault);
      const a = node.arguments[0];
      if (a && a.type === 'Literal' && typeof a.value === 'string' && /\barguments\b/.test(a.value) && !owner) hit(file, 'DEVTOPARGS', node);
    }
    if (t === 'CallExpression' && !isDirectEvalCall(node)) {
      let c = node.callee; while (c.type === 'ParenthesizedExpression') c = c.expression;
      const indirect = (c.type === 'SequenceExpression' && c.expressions[c.expressions.length - 1].type === 'Identifier' && c.expressions[c.expressions.length - 1].name === 'eval')
        || (c.type === 'MemberExpression' && !c.computed && c.property.name === 'eval') || (node.optional && c.type === 'Identifier' && c.name === 'eval');
      const a = node.arguments[0];
      if (indirect && a && ((a.type === 'Literal' && typeof a.value === 'string') || a.type === 'TemplateLiteral')) {
        const text = a.type === 'Literal' ? a.value : a.quasis.map((q) => q.value.cooked).join('');
        if (/\barguments\b/.test(text)) hit(file, 'IEVARGS', node, JSON.stringify(text).slice(0, 80));
      }
    }
    if (t === 'IfStatement') {
      walk(node.test, ctx);
      for (const k of ['consequent', 'alternate']) if (node[k]) {
        const s = node[k];
        if (s.type === 'ExpressionStatement') { let e = s.expression; let par = false; while (e.type === 'ParenthesizedExpression') { e = e.expression; par = true; } if (par && (e.type === 'FunctionExpression' || e.type === 'ArrowFunctionExpression')) hit(file, 'IFPARFN', s); }
        walk(s, Object.assign({}, ctx, { ifClause: true, blockDepth: ctx.blockDepth + (s.type === 'FunctionDeclaration' ? 1 : 0), blocks: s.type === 'FunctionDeclaration' ? ctx.blocks.concat([{ lex: [], own: true }]) : ctx.blocks }));
      }
      return;
    }
    if (t === 'BlockStatement' || t === 'StaticBlock') {
      const fnDecls = node.body.filter((s) => s.type === 'FunctionDeclaration').map((s) => [s.id.name, s.start]);
      const b = { lex: lexNamesOf(node.body).concat(fnDecls), node };
      const nctx = Object.assign({}, ctx, { blocks: ctx.blocks.concat([b]), blockDepth: ctx.blockDepth + 1, ifClause: false });
      for (const s of node.body) walk(s, nctx);
      return;
    }
    if (t === 'SwitchStatement') {
      walk(node.discriminant, ctx);
      const all = [].concat(...node.cases.map((c) => c.consequent));
      const fnDecls = all.filter((s) => s.type === 'FunctionDeclaration').map((s) => [s.id.name, s.start]);
      const b = { lex: lexNamesOf(all).concat(fnDecls), node };
      const nctx = Object.assign({}, ctx, { blocks: ctx.blocks.concat([b]), blockDepth: ctx.blockDepth + 1, ifClause: false });
      for (const c of node.cases) { if (c.test) walk(c.test, nctx); for (const s of c.consequent) walk(s, nctx); }
      return;
    }
    if (t === 'ForStatement' || t === 'ForInStatement' || t === 'ForOfStatement') {
      const head = t === 'ForStatement' ? node.init : node.left;
      const lex = (head && head.type === 'VariableDeclaration' && head.kind !== 'var') ? [].concat(...head.declarations.map((d) => boundNames(d.id, []).map((n) => [n, head.start]))) : [];
      const nctx = Object.assign({}, ctx, { blocks: ctx.blocks.concat([{ lex, node, forHead: true }]), ifClause: false });
      for (const k of ['init', 'test', 'update', 'left', 'right']) if (node[k]) walk(node[k], nctx);
      walk(node.body, nctx);
      return;
    }
    if (t === 'CatchClause') {
      const names = node.param ? boundNames(node.param, []) : [];
      const simple = node.param && node.param.type === 'Identifier';
      const nctx = Object.assign({}, ctx, { blocks: ctx.blocks.concat([{ lex: simple ? [] : names.map((n) => [n, node.start]), catchSimple: simple ? node.param.name : null, node }]) });
      if (node.param) walkPattern(node.param, nctx);
      walk(node.body, nctx);
      return;
    }
    if (t === 'MemberExpression') { walk(node.object, ctx); if (node.computed) walk(node.property, ctx); return; }
    if (t === 'Property') { if (node.computed) walk(node.key, ctx); walk(node.value, ctx); return; }
    if (t === 'MethodDefinition' || t === 'PropertyDefinition') { if (node.computed) walk(node.key, ctx); if (node.value) walk(node.value, ctx); return; }
    if (t === 'LabeledStatement') { walk(node.body, ctx); return; }
    if (t === 'BreakStatement' || t === 'ContinueStatement') return;
    if (t === 'VariableDeclarator') { walkPattern(node.id, ctx); walk(node.init, ctx); return; }
    if (t === 'AssignmentExpression') { walkPattern(node.left, ctx); walk(node.right, ctx); return; }
    if (t === 'MetaProperty') return;
    for (const k of Object.keys(node)) {
      if (k === 'type' || k === 'start' || k === 'end' || k === 'loc') continue;
      const v = node[k];
      if (Array.isArray(v)) { for (const x of v) if (x && typeof x.type === 'string') walk(x, ctx); }
      else if (v && typeof v.type === 'string') walk(v, ctx);
    }
  }
  function walkPattern(p, ctx) {
    if (!p) return;
    switch (p.type) {
      case 'Identifier': if (p.name === 'arguments') walk(p, ctx); return;
      case 'AssignmentPattern': walkPattern(p.left, ctx); walk(p.right, Object.assign({}, ctx, { inPatternDefault: 'default' })); return;
      case 'RestElement': walkPattern(p.argument, ctx); return;
      case 'ArrayPattern': for (const e of p.elements) walkPattern(e, ctx); return;
      case 'ObjectPattern': for (const pr of p.properties) { if (pr.type === 'RestElement') walkPattern(pr.argument, ctx); else { if (pr.computed) walk(pr.key, ctx); walkPattern(pr.value, ctx); } } return;
      default: walk(p, ctx);
    }
  }
  function blockFunction(node, ctx) {
    const name = node.id.name;
    const f = ctx.fn;
    hit(file, 'BFN', node, f.kind + ':' + name);
    if (f.kind === 'arrow' && f.params.includes(name)) hit(file, 'BFXA', node, name);
    if (f.kind === 'function' && f.params.includes(name)) hit(file, 'BFXP', node, name);
    if (f.kind === 'arrow' && !f.simple) hit(file, 'BFNAN', node, name);
    if (name === 'arguments') hit(file, f.kind === 'script' ? 'BFARGT' : f.kind === 'arrow' ? 'BFARGA' : (f.simple ? 'BFARG' : 'BFARGNS'), node);
    // conflicts: enclosing blocks other than the function's own block, plus the var scope's top-level lexicals
    const own = ctx.blocks[ctx.blocks.length - 1];
    const conflicts = [];
    for (const b of ctx.blocks) {
      if (b === own) continue;
      if (b.catchSimple === name) continue;
      for (const [n, pos] of b.lex) if (n === name) conflicts.push(pos);
    }
    for (const [n, pos] of f.varScopeLex) if (n === name) conflicts.push(pos);
    if (conflicts.length) {
      hit(file, 'BFXL', node, name);
      if (conflicts.every((p) => p > node.start)) hit(file, 'BFXLL', node, name);
    }
  }
  const script = { kind: 'script', strict: isModule || onlyStrict || hasUseStrict(ast.body), params: [], simple: true, node: ast, varScopeLex: lexNamesOf(ast.body) };
  for (const s of ast.body) walk(s, { fn: script, fnStack: [script], blocks: [], blockDepth: 0, ref: true, strictHere: script.strict });
}
for (const rel of files) {
  const p = path.join(root, rel);
  const src = fs.readFileSync(p, 'utf8');
  const meta = (src.match(/\/\*---([\s\S]*?)---\*\//) || [, ''])[1];
  const isModule = /flags:\s*\[[^\]]*\bmodule\b/.test(meta);
  const onlyStrict = /flags:\s*\[[^\]]*\bonlyStrict\b/.test(meta);
  const negParse = /negative:[\s\S]*?phase:\s*(parse|early)/.test(meta);
  if (negParse) { hit(rel, 'NEGPARSE', null); continue; }
  scanFile(rel, src, isModule, onlyStrict);
}
const summary = { inputs: files.length, parsed, unparsed, files_by_class: Object.fromEntries(Object.entries(counts).sort().map(([k, v]) => [k, v.size])) };
fs.writeFileSync(outPrefix + '-hits.tsv', hits.join('\n') + '\n');
fs.writeFileSync(outPrefix + '-summary.json', JSON.stringify(summary, null, 1) + '\n');
console.log(JSON.stringify(summary));
