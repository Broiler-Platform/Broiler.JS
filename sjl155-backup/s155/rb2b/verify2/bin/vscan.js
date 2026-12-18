// vscan.js: independent verifier's scanner (RB-2b fix round 3 verification, 2026-12-11; paper only).
// Written from DeclarationsWalk.cs at 783e5759 (L606-646 candidates/gaining, L846-892 aliases, L913-981
// AnnexBVarScope/AnnexBExisting, L995-1025 ArgumentsBinding, L1079-1112 Lookup, L1140-1174 Binding, L2066-2116 scopes),
// not from trace3.js. Over node v22's bundled acorn (run with --expose-internals).
// For each unit: finds the sloppy direct-eval owners (functions/arrows), resolves every reference by a restatement of the
// model's Lookup, and for every Dynamic answer compares each entry's model membership reason with design-3a.md 3.2's
// derivation (Function: DEIB; Parameters: DEIP || (DEIB && !HasParameterExpressions); With: With; else refuse; BF only for
// "arguments"; innermost derived == Reason). Also checks clause 1 (derived BF entry) is contained in clause 2 (created
// BlockFunctionAlias for `arguments` whose var scope is a function's or arrow's).
// Usage: node --expose-internals vscan.js [--summary] [--detail] (--files f...) | (--list file [--root dir]) | (--tsv file)
'use strict';
const fs = require('fs');
const path = require('path');
const acorn = require('internal/deps/acorn/acorn/dist/acorn');

const isFn = (n) => n && (n.type === 'FunctionDeclaration' || n.type === 'FunctionExpression' || n.type === 'ArrowFunctionExpression');

function names(p, out = []) {
  if (!p) return out;
  if (p.type === 'Identifier') out.push(p.name);
  else if (p.type === 'AssignmentPattern') names(p.left, out);
  else if (p.type === 'RestElement') names(p.argument, out);
  else if (p.type === 'ArrayPattern') p.elements.forEach((e) => names(e, out));
  else if (p.type === 'ObjectPattern') p.properties.forEach((q) => names(q.type === 'RestElement' ? q.argument : q.value, out));
  return out;
}
function hasExpr(p) {
  if (!p) return false;
  if (p.type === 'AssignmentPattern') return true;
  if (p.type === 'RestElement') return hasExpr(p.argument);
  if (p.type === 'ArrayPattern') return p.elements.some(hasExpr);
  if (p.type === 'ObjectPattern') return p.properties.some((q) => (q.computed) || hasExpr(q.type === 'RestElement' ? q.argument : q.value));
  return false;
}
function useStrict(body) {
  if (!body || !Array.isArray(body)) return false;
  for (const s of body) {
    if (s.type === 'ExpressionStatement' && typeof s.directive === 'string') { if (s.directive === 'use strict') return true; }
    else break;
  }
  return false;
}

function analyze(src) {
  const ast = acorn.parse(src, { ecmaVersion: 'latest', sourceType: 'script', allowHashBang: true });
  let sid = 0;
  const mk = (kind, node, parent) => ({ id: ++sid, kind, node, parent, decls: [] });
  const decl = (s, name, kind, lexical) => s.decls.push({ name, kind, lexical });
  const facts = new Map();
  const refs = [];
  const cands = [];
  const blockFns = [];
  const evalTexts = [];

  function varNames(list, out) {
    const st = (s) => {
      if (!s) return;
      switch (s.type) {
        case 'VariableDeclaration': if (s.kind === 'var') s.declarations.forEach((d) => names(d.id, out)); break;
        case 'BlockStatement': s.body.forEach(st); break;
        case 'IfStatement': st(s.consequent); st(s.alternate); break;
        case 'LabeledStatement': st(s.body); break;
        case 'WhileStatement': case 'DoWhileStatement': st(s.body); break;
        case 'ForStatement': st(s.init); st(s.body); break;
        case 'ForInStatement': case 'ForOfStatement': st(s.left); st(s.body); break;
        case 'TryStatement': st(s.block); if (s.handler) st(s.handler.body); st(s.finalizer); break;
        case 'SwitchStatement': s.cases.forEach((c) => c.consequent.forEach(st)); break;
        case 'WithStatement': st(s.body); break;
      }
    };
    list.forEach(st);
    return out;
  }
  const unlabel = (s) => { while (s && s.type === 'LabeledStatement') s = s.body; return s; };
  function lexicalOf(list, scope, block, ctx) {
    for (const s0 of list) {
      const s = unlabel(s0);
      if (!s) continue;
      if (s.type === 'VariableDeclaration' && s.kind !== 'var') s.declarations.forEach((d) => names(d.id).forEach((n) => decl(scope, n, s.kind, true)));
      else if (s.type === 'ClassDeclaration') decl(scope, s.id.name, 'class', true);
      else if (s.type === 'FunctionDeclaration' && block) {
        decl(scope, s.id.name, 'blockfn', true);
        blockFns.push({ name: s.id.name, scope, node: s, plain: !s.generator && !s.async, strict: ctx.strict });
      }
    }
  }

  // program
  const progStrict = useStrict(ast.body);
  const prog = mk('Script', ast, null);
  facts.set(ast, { kind: 'Script', strict: progStrict, params: [], simple: true, hpe: false, arrow: false, body: prog });
  varNames(ast.body, []).forEach((n) => decl(prog, n, 'var', false));
  ast.body.map(unlabel).filter((s) => s && s.type === 'FunctionDeclaration').forEach((s) => decl(prog, s.id.name, 'Function', false));
  lexicalOf(ast.body, prog, false, { strict: progStrict });
  const pctx = { fn: ast, strict: progStrict, inParams: false };
  ast.body.forEach((s) => visit(s, prog, pctx));

  function fnFacts(fn, scope, ctx, forceStrict) {
    const arrow = fn.type === 'ArrowFunctionExpression';
    const blockBody = fn.body.type === 'BlockStatement';
    const strict = ctx.strict || forceStrict || (blockBody && useStrict(fn.body.body));
    const params = []; fn.params.forEach((p) => names(p, params));
    const simple = fn.params.every((p) => p.type === 'Identifier');
    const hpe = !simple && fn.params.some(hasExpr);
    let outer = scope;
    if (fn.type === 'FunctionExpression' && fn.id) { const ns = mk('FunctionName', fn, scope); decl(ns, fn.id.name, 'FunctionName', false); outer = ns; }
    const ps = mk('Parameters', fn, outer);
    params.forEach((n) => decl(ps, n, 'param', false));
    const bs = mk('Function', fn, ps);
    const vars = blockBody ? varNames(fn.body.body, []) : [];
    const topFns = blockBody ? fn.body.body.map(unlabel).filter((s) => s && s.type === 'FunctionDeclaration').map((s) => s.id.name) : [];
    vars.forEach((n) => decl(bs, n, 'var', false));
    topFns.forEach((n) => decl(bs, n, 'Function', false));
    const f = { kind: arrow ? 'Arrow' : 'Function', strict, params, simple, hpe, arrow, ps, bs, body: bs, gen: fn.generator, async: fn.async };
    facts.set(fn, f);
    const nctx = { fn, strict, inParams: true };
    if (blockBody) lexicalOf(fn.body.body, bs, false, nctx);
    // ArgumentsBinding (L1005-1025): not for arrows
    if (!arrow) {
      let none = params.includes('arguments');
      if (!none && !hpe) {
        if (bs.decls.some((d) => d.lexical && d.name === 'arguments')) none = true;
        if (topFns.includes('arguments')) none = true;
      }
      f.argumentsBinding = none ? null : { name: 'arguments', kind: 'Arguments' };
    }
    fn.params.forEach((p) => pattern(p, ps, nctx, false));
    const bctx = { fn, strict, inParams: false };
    if (blockBody) fn.body.body.forEach((s) => visit(s, bs, bctx));
    else visit(fn.body, bs, bctx);
  }

  function pattern(p, scope, ctx, isRef) {
    if (!p) return;
    switch (p.type) {
      case 'Identifier': if (isRef) refs.push({ name: p.name, scope, node: p, fn: ctx.fn }); break;
      case 'AssignmentPattern': pattern(p.left, scope, ctx, isRef); visit(p.right, scope, ctx); break;
      case 'RestElement': pattern(p.argument, scope, ctx, isRef); break;
      case 'ArrayPattern': p.elements.forEach((e) => pattern(e, scope, ctx, isRef)); break;
      case 'ObjectPattern': p.properties.forEach((q) => { if (q.type === 'RestElement') pattern(q.argument, scope, ctx, isRef); else { if (q.computed) visit(q.key, scope, ctx); pattern(q.value, scope, ctx, isRef); } }); break;
      default: visit(p, scope, ctx); // member expression targets
    }
  }

  function classNode(c, scope, ctx) {
    const sctx = { fn: ctx.fn, strict: true, inParams: ctx.inParams };
    if (c.superClass) visit(c.superClass, scope, sctx);
    const cs = mk('ClassBody', c, scope);
    if (c.id) decl(cs, c.id.name, 'class', true);
    for (const m of c.body.body) {
      if (m.type === 'StaticBlock') {
        const sb = mk('StaticBlock', m, cs);
        facts.set(m, { kind: 'StaticBlock', strict: true, params: [], simple: true, hpe: false, body: sb });
        varNames(m.body, []).forEach((n) => decl(sb, n, 'var', false));
        const bctx = { fn: m, strict: true, inParams: false };
        lexicalOf(m.body, sb, false, bctx);
        m.body.forEach((s) => visit(s, sb, bctx));
        continue;
      }
      if (m.computed) visit(m.key, cs, sctx);
      if (m.type === 'MethodDefinition') fnFacts(m.value, cs, sctx, true);
      else if (m.type === 'PropertyDefinition' && m.value) visit(m.value, cs, { fn: m, strict: true, inParams: false });
    }
  }

  function visit(n, scope, ctx) {
    if (!n || typeof n.type !== 'string') return;
    switch (n.type) {
      case 'FunctionDeclaration': case 'FunctionExpression': case 'ArrowFunctionExpression': return fnFacts(n, scope, ctx, false);
      case 'ClassDeclaration': case 'ClassExpression': return classNode(n, scope, ctx);
      case 'BlockStatement': {
        const b = mk('Block', n, scope);
        lexicalOf(n.body, b, true, ctx);
        n.body.forEach((s) => visit(s, b, ctx));
        return;
      }
      case 'ForStatement': case 'ForInStatement': case 'ForOfStatement': {
        const head = n.type === 'ForStatement' ? n.init : n.left;
        let s = scope;
        if (head && head.type === 'VariableDeclaration' && head.kind !== 'var') {
          s = mk('For', n, scope);
          head.declarations.forEach((d) => names(d.id).forEach((x) => decl(s, x, head.kind, true)));
        }
        if (n.type === 'ForStatement') { visit(n.init, s, ctx); visit(n.test, s, ctx); visit(n.update, s, ctx); }
        else {
          if (head && head.type === 'VariableDeclaration') {
            head.declarations.forEach((d) => { pattern(d.id, s, ctx, head.kind === 'var'); visit(d.init, s, ctx); });
          } else pattern(head, s, ctx, true);
          visit(n.right, s, ctx);
        }
        visit(n.body, s, ctx);
        return;
      }
      case 'SwitchStatement': {
        visit(n.discriminant, scope, ctx);
        const sw = mk('Switch', n, scope);
        const all = []; n.cases.forEach((c) => all.push(...c.consequent));
        lexicalOf(all, sw, true, ctx);
        n.cases.forEach((c) => { visit(c.test, sw, ctx); c.consequent.forEach((s) => visit(s, sw, ctx)); });
        return;
      }
      case 'TryStatement': {
        visit(n.block, scope, ctx);
        if (n.handler) {
          const c = mk('Catch', n.handler, scope);
          c.simpleParam = !n.handler.param || n.handler.param.type === 'Identifier';
          names(n.handler.param).forEach((x) => decl(c, x, 'catch', false));
          pattern(n.handler.param, c, ctx, false);
          visit(n.handler.body, c, ctx);
        }
        visit(n.finalizer, scope, ctx);
        return;
      }
      case 'WithStatement': {
        visit(n.object, scope, ctx);
        const w = mk('With', n, scope);
        visit(n.body, w, ctx);
        return;
      }
      case 'VariableDeclaration':
        n.declarations.forEach((d) => { pattern(d.id, scope, ctx, n.kind === 'var' && !!d.init && d.id.type === 'Identifier'); visit(d.init, scope, ctx); });
        return;
      case 'Identifier': refs.push({ name: n.name, scope, node: n, fn: ctx.fn }); return;
      case 'MemberExpression': visit(n.object, scope, ctx); if (n.computed) visit(n.property, scope, ctx); return;
      case 'Property': if (n.computed) visit(n.key, scope, ctx); if (n.value && isFn(n.value) && (n.method || n.kind !== 'init')) fnFacts(n.value, scope, ctx, false); else visit(n.value, scope, ctx); return;
      case 'LabeledStatement': visit(n.body, scope, ctx); return;
      case 'BreakStatement': case 'ContinueStatement': return;
      case 'MetaProperty': return;
      case 'Literal': if (typeof n.value === 'string' && n.value.length > 6 && /eval|function|=>/.test(n.value)) evalTexts.push({ text: n.value, strict: ctx.strict, lit: true }); return;
      case 'TemplateLiteral': if (n.expressions.length === 0 && /eval|function|=>/.test(n.quasis[0].value.cooked || '')) evalTexts.push({ text: n.quasis[0].value.cooked, strict: ctx.strict, lit: true }); return;
      case 'AssignmentExpression': pattern(n.left, scope, ctx, true); visit(n.right, scope, ctx); return;
      case 'CallExpression': {
        if (!n.optional && n.callee.type === 'Identifier' && n.callee.name === 'eval') cands.push({ owner: ctx.fn, inParams: ctx.inParams, strict: ctx.strict, node: n });

        visit(n.callee, scope, ctx); n.arguments.forEach((a) => visit(a, scope, ctx));
        return;
      }
      default:
        for (const k of Object.keys(n)) {
          if (k === 'type' || k === 'start' || k === 'end' || k === 'loc') continue;
          const v = n[k];
          if (Array.isArray(v)) v.forEach((x) => x && typeof x.type === 'string' && visit(x, scope, ctx));
          else if (v && typeof v.type === 'string') visit(v, scope, ctx);
        }
    }
  }

  // candidates -> inParams/inBody (L610-614)
  const inP = new Set(), inB = new Set();
  for (const c of cands) if (!c.strict) (c.inParams ? inP : inB).add(c.owner);

  // aliases (L846-892), AnnexBVarScope (L913-952), AnnexBExisting (L966-981)
  function varScopeOf(s0, name) {
    for (let o = s0.parent; o; o = o.parent) {
      if (o.kind === 'Function' || o.kind === 'Script' || o.kind === 'StaticBlock') {
        const f = facts.get(o.node);
        if (f.strict) return null;
        if (f.kind !== 'Script' && f.params.includes(name)) return null;
        if (o.decls.some((d) => d.lexical && d.name === name)) return null;
        return o;
      }
      if (o.kind === 'With') continue;
      if (o.kind === 'Catch' && o.simpleParam) continue;
      if (o.decls.some((d) => d.name === name)) return null;
    }
    return null;
  }
  function existingOf(vs, name) {
    const d = vs.decls.find((x) => !x.lexical && x.name === name);
    if (d) return d.kind === 'Function' ? 'Function' : 'Var';
    const f = facts.get(vs.node);
    if (name === 'arguments' && f.kind !== 'Script' && !f.hpe && f.argumentsBinding) return 'Arguments';
    return null;
  }
  const argumentsGains = new Set();
  const bound = new Map();
  const holders2 = new Set();
  const made = new Set();
  const blockFnInfo = [];
  for (const b of blockFns) {
    if (!b.plain || b.strict) continue;
    const vs = varScopeOf(b.scope, b.name);
    if (!vs) { blockFnInfo.push({ name: b.name, alias: null }); continue; }
    const ex = existingOf(vs, b.name);
    const f = facts.get(vs.node);
    blockFnInfo.push({ name: b.name, alias: ex || 'BlockFunctionAlias', vs });
    if (ex) continue;
    const key = vs.id + '\u0000' + b.name;
    if (made.has(key)) continue;
    made.add(key);
    const functionCode = f.kind !== 'Script';
    if (functionCode && b.name === 'arguments') { argumentsGains.add(f.hpe ? vs : f.ps); holders2.add(vs.node); }
    else if (f.kind !== 'Script') bound.set(key, true);
  }

  // gaining (L636-644)
  const gaining = new Set();
  for (const [node, f] of facts) {
    if (!f.ps) continue;
    if (inB.has(node)) gaining.add(f.hpe ? f.bs : f.ps);
    if (inP.has(node)) gaining.add(f.ps);
  }

  function binding(s, name) {
    if (s.decls.some((d) => d.name === name)) return true;
    if (name === 'arguments' && s.kind === 'Parameters' && facts.get(s.node).argumentsBinding) return true;
    if (bound.has(s.id + '\u0000' + name)) return true;
    return false;
  }
  function lookup(start, name) {
    const entries = [];
    let reason = null, bindScope = null;
    for (let s = start; s; s = s.parent) {
      if (s.kind === 'With') { entries.push({ s, r: 'With' }); reason = reason || 'With'; continue; }
      if (binding(s, name)) { bindScope = s; break; }
      if (gaining.has(s)) { entries.push({ s, r: 'SloppyDirectEval' }); reason = reason || 'SloppyDirectEval'; }
      else if (name === 'arguments' && argumentsGains.has(s)) { entries.push({ s, r: 'BlockFunction' }); reason = reason || 'BlockFunction'; }
    }
    return { entries, reason, bindScope };
  }
  // design-3a.md 3.2 EntryReason
  function derive(entry, name) {
    if (entry.s.kind === 'With') return { r: 'With' };
    const f = facts.get(entry.s.node);
    let sde;
    if (entry.s.kind === 'Function') sde = inB.has(entry.s.node);
    else if (entry.s.kind === 'Parameters') sde = inP.has(entry.s.node) || (inB.has(entry.s.node) && !f.hpe);
    else return { r: null, throw: 'kind ' + entry.s.kind };
    const r = sde ? 'SloppyDirectEval' : 'BlockFunction';
    if (r === 'BlockFunction' && name !== 'arguments') return { r, throw: 'BF for ' + name };
    return { r };
  }

  const out = { ownParamEntry: [], dyn: 0, throws: [], mismatch: [], c1notc2: [], sloppyEvalOwners: 0, details: [] };
  for (const [node, f] of facts) if (f.ps && (inB.has(node) || inP.has(node))) out.sloppyEvalOwners++;
  for (const ref of refs) {
    const res = lookup(ref.scope, ref.name);
    if (!res.entries.length) continue;
    out.dyn++;
    const ds = res.entries.map((e) => derive(e, ref.name));
    const thr = ds.find((d) => d.throw);
    if (thr) out.throws.push(ref.name + '@' + ref.node.start + ': ' + thr.throw);
    else if (ds[0].r !== res.reason) out.throws.push(ref.name + '@' + ref.node.start + ': innermost ' + ds[0].r + ' != ' + res.reason);
    res.entries.forEach((e, i) => { if (ds[i].r !== e.r) out.mismatch.push(ref.name + '@' + ref.node.start + ' entry ' + i + ' ' + e.s.kind + ': model ' + e.r + ' derived ' + ds[i].r); });
    res.entries.forEach((e, i) => { if (ds[i].r === 'BlockFunction' && !holders2.has(e.s.node)) out.c1notc2.push(ref.name + '@' + ref.node.start); });
    if (res.bindScope && res.bindScope.kind === 'Parameters' && res.entries.some((e) => e.r === 'SloppyDirectEval' && e.s.node === res.bindScope.node)) out.ownParamEntry.push(ref.name + '@' + ref.node.start);
    const fnLabel = (n) => n.type === 'Program' ? 'program' : (n.id ? n.id.name : n.type === 'ArrowFunctionExpression' ? 'arrow' : 'anon') + '@' + n.start;
    out.details.push(`${ref.name}@${ref.node.start} [${res.entries.map((e, i) => `${e.s.kind}(${fnLabel(e.s.node)}) model=${e.r} derived=${ds[i].r}`).join(', ')}] Reason=${res.reason}`);
  }
  out.holders = [...holders2].map((n) => (n.id ? n.id.name : n.type) + '@' + n.start);
  out.blockFnArgs = blockFnInfo.filter((b) => b.name === 'arguments').map((b) => b.alias + (b.vs ? '/' + b.vs.kind + ':' + facts.get(b.vs.node).kind : ''));
  out.owners = [...facts].filter(([n, f]) => f.ps && (inB.has(n) || inP.has(n))).map(([n, f]) => `${n.id ? n.id.name : n.type}@${n.start}{${f.kind}${f.hpe ? ',hpe' : f.simple ? ',simple' : ',nonsimple-noexpr'}${inB.has(n) ? ',DEIB' : ''}${inP.has(n) ? ',DEIP' : ''}}`);
  out.evalTexts = evalTexts;
  return out;
}

// driver
const argv = process.argv.slice(2);
let summary = false, detail = false, root = '';
const units = [];
for (let i = 0; i < argv.length; i++) {
  const a = argv[i];
  if (a === '--summary') summary = true;
  else if (a === '--detail') detail = true;
  else if (a === '--root') root = argv[++i];
  else if (a === '--files') { while (i + 1 < argv.length && !argv[i + 1].startsWith('--')) { const f = argv[++i]; units.push({ id: f, get: () => fs.readFileSync(f, 'utf8') }); } }
  else if (a === '--list') { const L = fs.readFileSync(argv[++i], 'utf8').split('\n').filter(Boolean); for (const f of L) units.push({ id: f, get: () => fs.readFileSync(path.isAbsolute(f) ? f : path.join(root, f), 'utf8') }); }
  else if (a === '--tsv') { const L = fs.readFileSync(argv[++i], 'utf8').split('\n'); for (const l of L) { const t = l.indexOf('\t'); if (t > 0) { const id = l.slice(0, t), s = l.slice(t + 1); units.push({ id, get: () => s }); } } }
}
const tot = { units: 0, parseFail: 0, readFail: 0, withEvalOwners: 0, evalOwners: 0, dyn: 0, throwUnits: 0, mismatchUnits: 0, c1notc2Units: 0, holderUnits: 0 };
const evalUnits = [];
let evalTextUnits = 0, evalTextParseFail = 0;
function expand(list, id, depth) {
  for (const [k, t] of list.entries()) {
    if (depth > 4) return;
    const src = (t.strict ? '"use strict";\n' : '') + t.text;
    units.push({ id: id + ' (eval text ' + k + ')', get: () => src, isEval: true, depth: depth + 1 });
  }
}
for (let ui = 0; ui < units.length; ui++) {
  const u = units[ui];
  if (!u.isEval) tot.units++;
  let src;
  try { src = u.get(); } catch (e) { tot.readFail++; continue; }
  let r;
  try { r = analyze(src); } catch (e) { if (e instanceof RangeError) { tot.deepFail = (tot.deepFail || 0) + 1; console.log("DEEP", u.id); continue; } if (e instanceof SyntaxError) { if (u.isEval) evalTextParseFail++; else tot.parseFail++; continue; } throw new Error(u.id + ': ' + e.stack); }
  if (u.isEval) evalTextUnits++;
  expand(r.evalTexts, u.id, u.depth || 0);
  tot.evalOwners += r.sloppyEvalOwners;
  if (r.sloppyEvalOwners) { tot.withEvalOwners++; evalUnits.push(u.id); }
  tot.dyn += r.dyn;
  if (r.throws.length) { tot.throwUnits++; console.log('THROW', u.id, r.throws.slice(0, 3).join('; ')); }
  if (r.mismatch.length) { tot.mismatchUnits++; console.log('MISMATCH', u.id, r.mismatch.slice(0, 3).join('; ')); }
  if (r.c1notc2.length) { tot.c1notc2Units++; console.log('C1-NOT-C2', u.id, r.c1notc2.slice(0, 3).join('; ')); }
  if (r.holders.length) tot.holderUnits++;
  if (r.ownParamEntry.length) { tot.ownParamEntryUnits = (tot.ownParamEntryUnits || 0) + 1; console.log('OWNPARAM', u.id, r.ownParamEntry.slice(0, 3).join(' ')); }
  if (r.blockFnArgs.length) console.log('BFARGS', u.id, JSON.stringify(r.blockFnArgs));
  if (!summary || detail) {
    console.log('UNIT', u.id, 'owners=' + JSON.stringify(r.owners), 'holders=' + JSON.stringify(r.holders), 'blockFnArguments=' + JSON.stringify(r.blockFnArgs), 'dyn=' + r.dyn);
    if (detail || !summary) r.details.forEach((d) => console.log('  DYN', d));
  }
}
console.log('EVALUNITS', JSON.stringify(evalUnits));
tot.evalTextUnits = evalTextUnits; tot.evalTextParseFail = evalTextParseFail;
console.log('TOTAL', JSON.stringify(tot));
