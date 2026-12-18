// trace3.js, RB-2b fix round 3 (2026-12-11, paper only): work/fix2/trace-reasons.js extended for the second review's
// shapes (design-3a.md 12.3). Unchanged from it: the restated model rules and the OLD/NEW reason derivations. Added:
//   - the alias kind of each block function `arguments` whose variable scope is a function's or an arrow's (AnnexBExisting,
//     DeclarationsWalk.cs L968-981: an existing var or top-level function declaration first, then the Arguments binding where
//     the VariableEnvironment is the parameters'; otherwise a created BlockFunctionAlias, L878-887), and the holders by
//     clause 2 as the pre-fix-3 text wrote it (alias non-null and not Arguments) against the fixed text (BlockFunctionAlias);
//   - clause 1 (a derived BlockFunction entry) checked to be contained in the fixed clause 2;
//   - per Dynamic answer, the entry mixes 3.3 and 3.5 now route: a BlockFunction entry followed by a SloppyDirectEval one
//     (MS-2), the reverse (P-2), a With entry before 3a's entries (MS-3) or between them, a SloppyDirectEval entry of the
//     function whose Parameters scope binds the name (MS-4), a With entry before an arrow's SloppyDirectEval entry for another name (W3);
//   - per holder, an arrow eval boundary outward of it before the first non-arrow function (MS-2), its own parameter eval
//     (P5), and a holder whose chain reaches program scope or an eval text's top level (R-3a-3, MS-5).
// Original header (fix round 2) follows.
// trace-reasons.js, RB-2b fix round 2 (2026-12-11, paper only). A re-statement in JavaScript, over node v22's bundled
// acorn, of the semantic model's dynamic-entry rules at Broiler.JS 783e5759, so that design-3a.md 3.2's per-entry reason
// derivation can be traced on named shapes. It is NOT the library and decides nothing: it restates
//   DeclarationsWalk.cs L611-L646 (inParameters/inBody per facts node, the `gaining` set: a body eval adds the Function
//     scope where HasSeparateVariableEnvironment, else the Parameters scope; a parameter eval adds the Parameters scope),
//   DeclarationsWalk.cs L846-L892, L913-L981 (Annex B aliases; `argumentsGains` for a created `arguments` alias: the
//     Function scope where separate, else the Parameters scope; AnnexBExisting),
//   DeclarationsWalk.cs L1079-L1112 (the lookup: With, then Binding, then gaining -> SloppyDirectEval, else
//     argumentsGains for `arguments` -> BlockFunction; Reason = the innermost entry's),
//   DeclarationsWalk.cs L2066-L2077 (every function and arrow gets a Parameters scope), DeclarationTables.cs L439.
// Approximations (stated): class code is treated as strict and not walked for references; labels, property keys and
// member names are not references; a var declarator's id with an initialiser is looked up as a reference.
// For each Dynamic answer it gives the model's per-entry reasons and the two derivations:
//   OLD (design-3a.md 3.2 before fix round 2): Function -> SDE iff DirectEvalInBody; Parameters -> SDE iff
//       DirectEvalInParameters; else BlockFunction.
//   NEW (fix round 2): Function -> SDE iff DirectEvalInBody; Parameters -> SDE iff DirectEvalInParameters or
//       (DirectEvalInBody and not HasParameterExpressions); else BlockFunction (which must name `arguments`).
// Usage: node trace-reasons.js --files <f.js>... | --list <file of paths> [--summary] [--root <dir>]
'use strict';
const fs = require('fs');
const path = require('path');
const acorn = require('internal/deps/acorn/acorn/dist/acorn');

function parse(src) {
  return acorn.parse(src, { ecmaVersion: 'latest', sourceType: 'script', allowHashBang: true, locations: false });
}

let scopeId = 0;
class Scope {
  constructor(kind, node, parent, unit) { this.kind = kind; this.node = node; this.parent = parent; this.decls = new Set(); this.lex = new Set(); this.id = ++scopeId; this.unit = unit; }
}

const isFn = (n) => n && (n.type === 'FunctionDeclaration' || n.type === 'FunctionExpression' || n.type === 'ArrowFunctionExpression');

function bindingNames(p, out) {
  if (!p) return out;
  switch (p.type) {
    case 'Identifier': out.push(p.name); break;
    case 'AssignmentPattern': bindingNames(p.left, out); break;
    case 'RestElement': bindingNames(p.argument, out); break;
    case 'ArrayPattern': for (const e of p.elements) bindingNames(e, out); break;
    case 'ObjectPattern': for (const q of p.properties) bindingNames(q.type === 'RestElement' ? q.argument : q.value, out); break;
  }
  return out;
}
function containsExpression(p) {
  if (!p) return false;
  switch (p.type) {
    case 'Identifier': return false;
    case 'AssignmentPattern': return true;
    case 'RestElement': return containsExpression(p.argument);
    case 'ArrayPattern': return p.elements.some(containsExpression);
    case 'ObjectPattern': return p.properties.some((q) => q.type === 'RestElement' ? containsExpression(q.argument) : (q.computed || containsExpression(q.value)));
  }
  return false;
}
function hasUseStrict(body) {
  for (const s of body) {
    if (s.type === 'ExpressionStatement' && s.directive !== undefined) { if (s.directive === 'use strict') return true; } else break;
  }
  return false;
}
// Var-declared names of a body (not descending into functions or classes), and top-level function declarations.
function varNames(stmts, out, top) {
  const visit = (n, isTop) => {
    if (!n || typeof n.type !== 'string') return;
    if (isFn(n)) { if (n.type === 'FunctionDeclaration' && isTop) out.push(n.id.name); return; }
    if (n.type === 'ClassDeclaration' || n.type === 'ClassExpression') return;
    if (n.type === 'VariableDeclaration' && n.kind === 'var') for (const d of n.declarations) bindingNames(d.id, out);
    for (const k of Object.keys(n)) {
      if (k === 'type' || k === 'start' || k === 'end') continue;
      const v = n[k];
      if (Array.isArray(v)) v.forEach((c) => visit(c, false)); else if (v && typeof v.type === 'string') visit(v, false);
    }
  };
  for (const s of stmts) visit(s, top);
  return out;
}
function lexNames(stmts, out, includeFunctions) {
  for (const s of stmts) {
    if (s.type === 'VariableDeclaration' && s.kind !== 'var') for (const d of s.declarations) bindingNames(d.id, out);
    else if (s.type === 'ClassDeclaration') out.push(s.id.name);
    else if (includeFunctions && s.type === 'FunctionDeclaration') out.push(s.id.name);
  }
  return out;
}

function analyse(src, unitName) {
  const ast = parse(src);
  const facts = new Map();       // fn node -> facts
  const paramsOf = new Map(), bodyOf = new Map();
  const candidates = [];         // {owner, inParams, strict}
  const refs = [];               // {name, scope, node}
  const blockFns = [];           // {decl, blockScope, strict, fnNode}
  const strictProgram = hasUseStrict(ast.body);
  const script = new Scope('Script', ast, null, unitName);
  for (const n of varNames(ast.body, [], true)) script.decls.add(n);
  for (const n of lexNames(ast.body, [], false)) { script.decls.add(n); script.lex.add(n); }
  const programFacts = { node: ast, program: true, strict: strictProgram };
  const strings = [];

  function walk(n, scope, ctx) {
    if (!n || typeof n.type !== 'string') return;
    switch (n.type) {
      case 'Literal': if (typeof n.value === 'string' && n.value.length > 20 && /function|=>/.test(n.value)) strings.push(n.value); return;
      case 'Identifier': refs.push({ name: n.name, scope, node: n, strict: ctx.strict }); return;
      case 'FunctionDeclaration': case 'FunctionExpression': case 'ArrowFunctionExpression': return fn(n, scope, ctx);
      case 'ClassDeclaration': case 'ClassExpression': return; // class code is strict: no SDE, no Annex B alias
      case 'MemberExpression': walk(n.object, scope, ctx); if (n.computed) walk(n.property, scope, ctx); return;
      case 'Property': if (n.computed) walk(n.key, scope, ctx); if (n.shorthand && n.value.type === 'Identifier') walk(n.value, scope, ctx); else walk(n.value, scope, ctx); return;
      case 'LabeledStatement': walk(n.body, scope, ctx); return;
      case 'BreakStatement': case 'ContinueStatement': return;
      case 'MetaProperty': return;
      case 'CallExpression': {
        let c = n.callee; while (c.type === 'ParenthesizedExpression') c = c.expression;
        if (!n.optional && c.type === 'Identifier' && c.name === 'eval') candidates.push({ owner: ctx.fn, inParams: ctx.inParams, strict: ctx.strict });
        walk(n.callee, scope, ctx); n.arguments.forEach((a) => walk(a, scope, ctx)); return;
      }
      case 'VariableDeclaration':
        for (const d of n.declarations) { if (d.init) { for (const id of idsOf(d.id)) refs.push({ name: id.name, scope, node: id, strict: ctx.strict, binding: true }); walkPatternExprs(d.id, scope, ctx); walk(d.init, scope, ctx); } else walkPatternExprs(d.id, scope, ctx); }
        return;
      case 'BlockStatement': {
        const b = new Scope('Block', n, scope, scope.unit);
        for (const x of lexNames(n.body, [], true)) { b.decls.add(x); b.lex.add(x); }
        for (const s of n.body) if (s.type === 'FunctionDeclaration' && !ctx.strict && !s.generator && !s.async) blockFns.push({ name: s.id.name, blockScope: b, fnCtx: ctx });
        n.body.forEach((s) => walk(s, b, ctx)); return;
      }
      case 'SwitchStatement': {
        walk(n.discriminant, scope, ctx);
        const b = new Scope('Switch', n, scope, scope.unit);
        const all = n.cases.flatMap((c) => c.consequent);
        for (const x of lexNames(all, [], true)) { b.decls.add(x); b.lex.add(x); }
        for (const s of all) if (s.type === 'FunctionDeclaration' && !ctx.strict && !s.generator && !s.async) blockFns.push({ name: s.id.name, blockScope: b, fnCtx: ctx });
        for (const c of n.cases) { walk(c.test, b, ctx); c.consequent.forEach((s) => walk(s, b, ctx)); }
        return;
      }
      case 'ForStatement': case 'ForInStatement': case 'ForOfStatement': {
        const init = n.type === 'ForStatement' ? n.init : n.left;
        let s2 = scope;
        if (init && init.type === 'VariableDeclaration' && init.kind !== 'var') { s2 = new Scope('For', n, scope, scope.unit); for (const d of init.declarations) for (const x of bindingNames(d.id, [])) { s2.decls.add(x); s2.lex.add(x); } }
        if (n.type === 'ForStatement') { walk(n.init, s2, ctx); walk(n.test, s2, ctx); walk(n.update, s2, ctx); }
        else { if (init.type === 'VariableDeclaration') { for (const d of init.declarations) for (const id of idsOf(d.id)) refs.push({ name: id.name, scope: s2, node: id, strict: ctx.strict, binding: true }); } else walk(init, s2, ctx); walk(n.right, s2, ctx); }
        walk(n.body, s2, ctx); return;
      }
      case 'CatchClause': {
        const c = new Scope('Catch', n, scope, scope.unit);
        for (const x of bindingNames(n.param, [])) { c.decls.add(x); c.lex.add(x); }
        walk(n.body, c, ctx); return;
      }
      case 'WithStatement': { walk(n.object, scope, ctx); const w = new Scope('With', n, scope, scope.unit); walk(n.body, w, ctx); return; }
    }
    for (const k of Object.keys(n)) {
      if (k === 'type' || k === 'start' || k === 'end') continue;
      const v = n[k];
      if (Array.isArray(v)) v.forEach((c) => walk(c, scope, ctx)); else if (v && typeof v.type === 'string') walk(v, scope, ctx);
    }
  }
  function idsOf(p) { const out = []; (function g(q) { if (!q) return; if (q.type === 'Identifier') out.push(q); else if (q.type === 'AssignmentPattern') g(q.left); else if (q.type === 'RestElement') g(q.argument); else if (q.type === 'ArrayPattern') q.elements.forEach(g); else if (q.type === 'ObjectPattern') q.properties.forEach((r) => g(r.type === 'RestElement' ? r.argument : r.value)); })(p); return out; }
  function walkPatternExprs(p, scope, ctx) {
    if (!p) return;
    if (p.type === 'AssignmentPattern') { walkPatternExprs(p.left, scope, ctx); walk(p.right, scope, ctx); }
    else if (p.type === 'RestElement') walkPatternExprs(p.argument, scope, ctx);
    else if (p.type === 'ArrayPattern') p.elements.forEach((e) => walkPatternExprs(e, scope, ctx));
    else if (p.type === 'ObjectPattern') p.properties.forEach((q) => { if (q.type !== 'RestElement' && q.computed) walk(q.key, scope, ctx); walkPatternExprs(q.type === 'RestElement' ? q.argument : q.value, scope, ctx); });
  }
  function fn(n, outer, ctx) {
    const isArrow = n.type === 'ArrowFunctionExpression';
    const bodyStmts = n.body.type === 'BlockStatement' ? n.body.body : [];
    const strict = ctx.strict || hasUseStrict(bodyStmts);
    const simple = n.params.every((p) => p.type === 'Identifier');
    const hasParamExpr = !simple && n.params.some(containsExpression);
    const paramNames = n.params.flatMap((p) => bindingNames(p, []));
    const topFns = bodyStmts.filter((s) => s.type === 'FunctionDeclaration').map((s) => s.id.name);
    const topLex = lexNames(bodyStmts, [], false);
    let argumentsDecl = !isArrow && !paramNames.includes('arguments') && !(!hasParamExpr && (topFns.includes('arguments') || topLex.includes('arguments')));
    const f = { node: n, isArrow, strict, simple, hasParamExpr, paramNames, argumentsDecl, inParams: false, inBody: false, name: n.id ? n.id.name : (isArrow ? '=>' : 'anon'), start: n.start, parent: ctx.fn };
    facts.set(n, f);
    let s = outer;
    if (n.type === 'FunctionExpression' && n.id) { s = new Scope('FunctionName', n, outer, outer.unit); s.decls.add(n.id.name); }
    const ps = new Scope('Parameters', n, s, outer.unit); for (const x of paramNames) ps.decls.add(x);
    paramsOf.set(n, ps);
    const pctx = { fn: f, inParams: true, strict };
    for (const p of n.params) walkPatternExprs(p, ps, pctx);
    const bs = new Scope('Function', n, ps, outer.unit);
    for (const x of varNames(bodyStmts, [], true)) bs.decls.add(x);
    bs.fnDecls = new Set(topFns);
    for (const x of topLex) { bs.decls.add(x); bs.lex.add(x); }
    bodyOf.set(n, bs);
    const bctx = { fn: f, inParams: false, strict };
    if (n.body.type === 'BlockStatement') n.body.body.forEach((st) => walk(st, bs, bctx)); else walk(n.body, bs, bctx);
  }
  walk({ type: 'Program', body: ast.body }, script, { fn: programFacts, inParams: false, strict: strictProgram });
  // DeclarationsWalk L611-L646
  for (const c of candidates) if (!c.strict && !c.owner.program) (c.inParams ? (c.owner.inParams = true) : (c.owner.inBody = true));
  const gaining = new Set();
  for (const [node, f] of facts) {
    const sep = f.hasParamExpr; // HasSeparateVariableEnvironment for a function or arrow (DeclarationTables L439)
    if (f.inBody) gaining.add(sep ? bodyOf.get(node) : paramsOf.get(node));
    if (f.inParams) gaining.add(paramsOf.get(node));
  }
  // Annex B (L846-L892, L913-L981): only `arguments` matters here; other aliases bind in the Function scope.
  const argumentsGains = new Set();
  const holders2 = new Set();
  const holdersOld = new Set();   // clause 2 as the pre-fix-3 text wrote it
  const aliasKinds = [];
  const made = new Set();
  for (const b of blockFns) {
    let vs = null;
    for (let o = b.blockScope.parent; o; o = o.parent) {
      if (o.kind === 'Function' || o.kind === 'Script') { vs = o; break; }
      if ((o.kind === 'Block' || o.kind === 'Switch' || o.kind === 'For') && o.lex.has(b.name)) { vs = null; break; }
      if (o.kind === 'Catch' && o.lex.has(b.name) && !(o.node.param && o.node.param.type === 'Identifier')) { vs = null; break; }
      if (o.kind === 'Parameters' || o.kind === 'FunctionName') { vs = null; break; }
    }
    if (!vs) continue;
    if (vs.kind === 'Function') {
      const f = facts.get(vs.node);
      if (f.strict || f.paramNames.includes(b.name) || vs.lex.has(b.name)) continue;
      let existing = vs.decls.has(b.name) && !vs.lex.has(b.name);
      if (b.name === 'arguments' && existing) { holdersOld.add(f); aliasKinds.push((vs.fnDecls.has(b.name) ? 'Function' : 'Var') + ':' + f.name + '@' + f.start); }
      if (!existing && b.name === 'arguments' && !f.hasParamExpr && f.argumentsDecl) { existing = true; aliasKinds.push('Arguments:' + f.name + '@' + f.start); }
      if (existing) continue;
      const key = vs.id + ':' + b.name; if (made.has(key)) continue; made.add(key);
      if (b.name === 'arguments') { argumentsGains.add(f.hasParamExpr ? vs : paramsOf.get(vs.node)); holders2.add(f); holdersOld.add(f); }
      else vs.decls.add(b.name);
    } else if (vs.lex.has(b.name)) continue;
  }
  function binds(sc, name) {
    if (sc.decls.has(name)) return true;
    if (sc.kind === 'Parameters' && name === 'arguments' && facts.get(sc.node).argumentsDecl) return true;
    return false;
  }
  const out = [];
  for (const r of refs) {
    const dyn = []; let reason = null; let bindSc = null;
    for (let sc = r.scope; sc; sc = sc.parent) {
      if (sc.kind === 'With') { dyn.push({ sc, actual: 'With' }); reason = reason || 'With'; continue; }
      if (binds(sc, r.name)) { bindSc = sc; break; }
      if (gaining.has(sc)) { dyn.push({ sc, actual: 'SloppyDirectEval' }); reason = reason || 'SloppyDirectEval'; }
      else if (r.name === 'arguments' && argumentsGains.has(sc)) { dyn.push({ sc, actual: 'BlockFunction' }); reason = reason || 'BlockFunction'; }
    }
    if (!dyn.length) continue;
    for (const e of dyn) {
      const f = e.sc.kind === 'With' ? null : facts.get(e.sc.node);
      if (!f) { e.oldR = e.newR = 'With'; continue; }
      if (e.sc.kind === 'Function') { e.oldR = e.newR = f.inBody ? 'SloppyDirectEval' : 'BlockFunction'; }
      else if (e.sc.kind === 'Parameters') {
        e.oldR = f.inParams ? 'SloppyDirectEval' : 'BlockFunction';
        e.newR = (f.inParams || (f.inBody && !f.hasParamExpr)) ? 'SloppyDirectEval' : 'BlockFunction';
      } else { e.oldR = e.newR = 'THROW(kind)'; }
    }
    const oldThrow = dyn[0].oldR !== reason;
    const newThrow = dyn[0].newR !== reason || dyn.some((e) => e.newR === 'BlockFunction' && r.name !== 'arguments') || dyn.some((e) => e.newR.startsWith('THROW'));
    const newExact = dyn.every((e) => e.newR === e.actual);
    const nw = dyn.filter((e) => e.sc.kind !== 'With');
    const flags = [];
    const firstIdx = (k) => nw.findIndex((e) => e.actual === k), lastIdx = (k) => { let i = -1; nw.forEach((e, j) => { if (e.actual === k) i = j; }); return i; };
    if (r.name === 'arguments') {
      if (firstIdx('BlockFunction') >= 0 && lastIdx('SloppyDirectEval') > firstIdx('BlockFunction')) flags.push('bf-then-sde');
      if (firstIdx('SloppyDirectEval') >= 0 && lastIdx('BlockFunction') > firstIdx('SloppyDirectEval')) flags.push('sde-then-bf');
      if (dyn[0].sc.kind === 'With' && nw.length) flags.push('with-first-3a');
    }
    { const iw = dyn.map((e, j) => e.sc.kind === 'With' ? j : -1).filter((j) => j >= 0);
      if (iw.some((j) => dyn.slice(0, j).some((e) => e.sc.kind !== 'With') && dyn.slice(j + 1).some((e) => e.sc.kind !== 'With'))) flags.push('with-between'); }
    if (bindSc && bindSc.kind === 'Parameters' && dyn.some((e) => e.sc.kind === 'Function' && e.sc.node === bindSc.node && e.actual === 'SloppyDirectEval'))
      flags.push(facts.get(bindSc.node).isArrow ? 'binding-fn-entry-arrow' : 'binding-fn-entry-function');
    if (r.name !== 'arguments' && dyn[0].sc.kind === 'With' && nw.some((e) => e.actual === 'SloppyDirectEval' && facts.get(e.sc.node).isArrow)) flags.push('with-then-arrow-sde');
    out.push({ flags, unit: unitName, name: r.name, at: r.node.start, binding: !!r.binding, reason, entries: dyn.map((e) => ({ kind: e.sc.kind, fn: e.sc.kind === 'With' ? 'with' : facts.get(e.sc.node).name + '@' + e.sc.node.start, actual: e.actual, old: e.oldR, new: e.newR })), oldThrow, newThrow, newExact,
      oldHolders: dyn.filter((e) => e.oldR === 'BlockFunction' && e.sc.kind !== 'With').map((e) => facts.get(e.sc.node).name + '@' + e.sc.node.start),
      newHolders: dyn.filter((e) => e.newR === 'BlockFunction' && e.sc.kind !== 'With').map((e) => facts.get(e.sc.node).name + '@' + e.sc.node.start) });
  }
  const holdersClause2 = [...holders2].map((f) => f.name + '@' + f.start);
  const holdersOldText = [...holdersOld].map((f) => f.name + '@' + f.start);
  const holderFlags = [];
  for (const f of holders2) {
    if (f.inParams) holderFlags.push('holder-own-param-eval:' + f.name + '@' + f.start);
    let g = f.isArrow ? f.parent : null, sde = false;
    while (g && !g.program && g.isArrow) { if ((g.inBody || g.inParams) && !g.strict) sde = true; g = g.parent; }
    if (sde) holderFlags.push('holder-outer-arrow-sde:' + f.name + '@' + f.start);
    if (f.isArrow && g && g.program) holderFlags.push((/<eval text>$/.test(unitName) ? 'holder-evaltext-top:' : 'holder-program:') + f.name + '@' + f.start);
  }
  const sub = [];
  for (const s of strings) { try { const r = analyse(s, unitName + '<eval text>'); sub.push(...r.answers); holdersClause2.push(...r.holdersClause2.map((h) => h + '(eval text)')); holdersOldText.push(...r.holdersOldText.map((h) => h + '(eval text)')); holderFlags.push(...r.holderFlags.map((h) => h + '(eval text)')); aliasKinds.push(...r.aliasKinds.map((h) => h + '(eval text)')); } catch (e) { /* not a program */ } }
  return { answers: out.concat(sub), holdersClause2, holdersOldText, holderFlags, aliasKinds };
}

function main() {
  const a = process.argv.slice(2);
  let files = [], summary = false, root = null;
  for (let i = 0; i < a.length; i++) {
    if (a[i] === '--files') { while (a[i + 1] && !a[i + 1].startsWith('--')) files.push(a[++i]); }
    else if (a[i] === '--list') files.push(...fs.readFileSync(a[++i], 'utf8').split('\n').filter(Boolean));
    else if (a[i] === '--summary') summary = true;
    else if (a[i] === '--root') root = a[++i];
    else if (a[i] === '--src') files.push('SRC:' + a[++i]);
  }
  const tally = { units: 0, parseFail: 0, dynamic: 0, oldThrowUnits: 0, newThrowUnits: 0, notExact: 0, oldWrongHolderUnits: 0, clause1NotInClause2Units: 0, oldTextExtraHolderUnits: 0 };
  const flagUnits = {};
  const note = (flag, name) => { (flagUnits[flag] = flagUnits[flag] || []).push(name); };
  const oldThrowList = [], newThrowList = [];
  for (const f0 of files) {
    let src, name;
    if (f0.startsWith('SRC:')) { src = f0.slice(4); name = 'inline:' + src.slice(0, 60); }
    else { const f = root ? path.join(root, f0) : f0; name = f0; try { src = fs.readFileSync(f, 'utf8'); } catch (e) { continue; } }
    if (!process.env.NOFLAGS && /flags:\s*\[[^\]]*\b(onlyStrict|module)\b/.test(src)) continue;
    let r; try { r = analyse(src, name); } catch (e) { tally.parseFail++; continue; }
    tally.units++;
    const ans = r.answers; tally.dynamic += ans.length;
    const ot = ans.some((x) => x.oldThrow), nt = ans.some((x) => x.newThrow);
    if (ot) { tally.oldThrowUnits++; oldThrowList.push(name); }
    if (nt) { tally.newThrowUnits++; newThrowList.push(name); }
    tally.notExact += ans.filter((x) => !x.newExact).length;
    const c2 = new Set(r.holdersClause2);
    const wrong = new Set(ans.flatMap((x) => x.oldHolders).filter((h) => !c2.has(h)));
    if (wrong.size) tally.oldWrongHolderUnits++;
    const c1new = new Set(ans.flatMap((x) => x.newHolders));
    if ([...c1new].some((h) => !c2.has(h) && !c2.has(h + '(eval text)'))) { tally.clause1NotInClause2Units++; note('clause1-not-in-clause2', name); }
    const extra = r.holdersOldText.filter((h) => !c2.has(h));
    if (extra.length) { tally.oldTextExtraHolderUnits++; note('old-text-extra-holder', name); }
    for (const fl of new Set(ans.flatMap((x) => x.flags))) note(fl, name);
    for (const fl of new Set(r.holderFlags.map((h) => h.split(':')[0]))) note(fl, name);
    if (!summary) {
      console.log('## ' + name);
      console.log('   holders by clause 2 (59b walk, created alias): ' + (r.holdersClause2.join(', ') || 'none'));
      console.log('   holders by clause 1 under OLD (any derived BlockFunction entry): ' + ([...new Set(ans.flatMap((x) => x.oldHolders))].join(', ') || 'none'));
      console.log('   holders by clause 1 under NEW: ' + ([...new Set(ans.flatMap((x) => x.newHolders))].join(', ') || 'none'));
      console.log('   holders by clause 2 as the pre-fix-3 text wrote it (alias non-null, not Arguments): ' + (r.holdersOldText.join(', ') || 'none'));
      console.log('   existing aliases of block functions `arguments`: ' + (r.aliasKinds.join(', ') || 'none'));
      console.log('   holder facts: ' + (r.holderFlags.join(', ') || 'none'));
      for (const x of ans) console.log(`   ${x.binding ? 'binding' : 'ref'} ${x.name}@${x.at}${x.unit !== name ? ' (eval text)' : ''}: Reason ${x.reason}; entries ${x.entries.map((e) => `${e.kind}(${e.fn}) model=${e.actual} old=${e.old} new=${e.new}`).join(' | ')}; OLD ${x.oldThrow ? 'THROWS' : 'ok'}; NEW ${x.newThrow ? 'THROWS' : 'ok'}${x.newExact ? '' : ' NOT-EXACT'}${x.flags.length ? '; FLAGS ' + x.flags.join(',') : ''}`);
    }
  }
  console.log('SUMMARY ' + JSON.stringify(tally));
  for (const k of Object.keys(flagUnits).sort()) console.log('FLAG ' + k + ' ' + flagUnits[k].length + ' ' + flagUnits[k].slice(0, 25).join(' '));
  if (summary) { console.log('OLD-THROW ' + oldThrowList.length + (oldThrowList.length ? ' e.g. ' + oldThrowList.slice(0, 5).join(' ') : '')); console.log('NEW-THROW ' + newThrowList.length + ' ' + newThrowList.slice(0, 20).join(' ')); }
}
main();
