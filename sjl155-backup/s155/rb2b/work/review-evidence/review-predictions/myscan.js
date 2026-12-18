// Reviewer's independent reach scan (RB-2b review, predictions lens, 2026-12-11). Paper only.
// node --expose-internals myscan.js <suite-root>
'use strict';
const fs = require('fs'), path = require('path');
const acorn = require('internal/deps/acorn/acorn/dist/acorn');
const root = process.argv[2];
const POPS = { 'e-eval-neg': ['test/language/eval-code'], 'e-annexb-neg': ['test/annexB'],
  'e-class-neg': ['test/language/statements/class/elements', 'test/language/expressions/class/elements'] };
const EXCL = /\$262\s*\.\s*(agent|IsHTMLDDA|AbstractModuleSource)\b/;
const ls = (d) => fs.readdirSync(d, { withFileTypes: true }).flatMap((e) => e.isDirectory() ? ls(path.join(d, e.name)) : (e.name.endsWith('.js') && !e.name.endsWith('_FIXTURE.js') ? [path.join(d, e.name)] : []));
const kids = (n) => Object.keys(n).filter((k) => !['type', 'start', 'end'].includes(k)).flatMap((k) => Array.isArray(n[k]) ? n[k].filter((x) => x && typeof x.type === 'string') : (n[k] && typeof n[k].type === 'string' ? [n[k]] : []));
const isFn = (n) => /^(FunctionDeclaration|FunctionExpression|ArrowFunctionExpression)$/.test(n.type);
const lit = (a) => !a ? null : a.type === 'Literal' && typeof a.value === 'string' ? a.value : a.type === 'TemplateLiteral' && !a.expressions.length ? a.quasis[0].value.cooked : a.type === 'BinaryExpression' && a.operator === '+' ? ((l, r) => l != null && r != null ? l + r : null)(lit(a.left), lit(a.right)) : null;
function scan(code, strictTop, module, out, depth, isFnBody) {
  let ast; try { ast = acorn.parse(isFnBody ? '(function(){' + code + '\n})' : code, { ecmaVersion: 'latest', sourceType: module ? 'module' : 'script', allowHashBang: true }); } catch (e) { out.unparsed = (out.unparsed || 0) + (depth ? 0 : 1); if (depth) out.subUnparsed = (out.subUnparsed||0)+1; return; }
  const fns = [];
  // ctx: fn = innermost function node or 'P'; strict; blockDepth (0 = directly in fn body); inParams; tail (expression in tail position)
  function rec(n, c) {
    if (isFn(n)) {
      const own = n.body.type === 'BlockStatement' && (() => { for (const s of n.body.body) { if (s.type !== 'ExpressionStatement' || !s.directive) break; if (s.directive === 'use strict') return true; } return false; })();
      const st = c.strict || own;
      const info = { n, arrow: n.type === 'ArrowFunctionExpression', simple: n.params.every((p) => p.type === 'Identifier'), strict: st, parent: c.fi, ownEval: 0, paramEval: 0, tail: 0, tailCallees: [], indirect: 0, bfa: 0, argRef: 0, argWrite: 0, async: n.async, gen: n.generator };
      fns.push(info);
      if (n.type === 'FunctionDeclaration' && c.blockDepth > 0 && n.id && n.id.name === 'arguments' && !st && !n.async && !n.generator) { const h = c.fi; if (h) h.bfa++; else out.bfaProgram = (out.bfaProgram || 0) + 1; out.bfaKinds = out.bfaKinds || []; out.bfaKinds.push(h ? (h.arrow ? 'arrow' : 'fn') + (h.simple ? '-simple' : '-nonsimple') + (h.async ? '-async' : '') : 'program'); }
      const nc = { fi: info, strict: st, blockDepth: 0, inParams: true };
      for (const p of n.params) rec(p, nc);
      const bc = { fi: info, strict: st, blockDepth: 0, inParams: false };
      if (n.body.type === 'BlockStatement') n.body.body.forEach((s) => rec(s, bc)); else { markTail(n.body, info); rec(n.body, bc); }
      return;
    }
    if (n.type === 'ClassDeclaration' || n.type === 'ClassExpression') { kids(n).forEach((k) => rec(k, Object.assign({}, c, { strict: true, fi: c.fi }))); return; }
    if (n.type === 'PropertyDefinition' || n.type === 'StaticBlock') { // class field initialisers / static blocks: own function-like scope, strict
      kids(n).forEach((k) => rec(k, Object.assign({}, c, { strict: true }))); return; }
    if (n.type === 'ReturnStatement' && n.argument && c.fi) markTail(n.argument, c.fi);
    const nb = /^(BlockStatement|SwitchCase|IfStatement|LabeledStatement|ForStatement|ForInStatement|ForOfStatement|WhileStatement|DoWhileStatement|TryStatement|CatchClause|WithStatement)$/.test(n.type);
    if (n.type === 'FunctionDeclaration') {} // handled by isFn
    if (n.type === 'Identifier' && n.name === 'arguments' && c.fi) c.fi.argRef++;
    if (n.type === 'AssignmentExpression' && n.left.type === 'Identifier' && n.left.name === 'arguments' && c.fi) c.fi.argWrite++;
    if (n.type === 'CallExpression' && n.callee.type === 'Identifier' && n.callee.name === 'eval' && !n.optional) {
      if (!c.strict) { if (c.fi) { c.fi.ownEval++; if (c.inParams) c.fi.paramEval++; } else out.programEval = (out.programEval || 0) + 1; }
      const t = lit(n.arguments[0]); if (t != null && depth < 4) scan(t, c.strict, false, out.sub || (out.sub = {}), depth + 1);
    } else if ((n.type === 'CallExpression' || n.type === 'NewExpression') && (
        (n.callee.type === 'SequenceExpression' && n.callee.expressions.at(-1).type === 'Identifier' && n.callee.expressions.at(-1).name === 'eval') ||
        (n.callee.type === 'MemberExpression' && !n.callee.computed && n.callee.property.name === 'eval') ||
        (n.callee.type === 'Identifier' && /^(Function|indirectEval|geval)$/.test(n.callee.name)) || (n.optional && n.callee.type==='Identifier' && n.callee.name==='eval'))) {
      if (c.fi) c.fi.indirect++; else out.programIndirect = (out.programIndirect || 0) + 1;
      const t = n.callee.type === 'Identifier' && n.callee.name === 'Function' ? lit(n.arguments.at(-1)) : lit(n.arguments[0]);
      if (t != null && depth < 4) scan(t, false, false, out.sub || (out.sub = {}), depth + 1, n.callee.type === 'Identifier' && n.callee.name === 'Function');
    }
    kids(n).forEach((k) => rec(k, nb ? Object.assign({}, c, { blockDepth: c.blockDepth + 1 }) : c));
  }
  function markTail(e, fi) {
    if (e.type === 'CallExpression') { fi.tail++; fi.tailCallees.push(e.callee.type === 'Identifier' ? e.callee.name : e.callee.type); }
    else if (e.type === 'ConditionalExpression') { markTail(e.consequent, fi); markTail(e.alternate, fi); }
    else if (e.type === 'LogicalExpression') markTail(e.right, fi);
    else if (e.type === 'SequenceExpression') markTail(e.expressions.at(-1), fi);
    else if (e.type === 'ParenthesizedExpression') markTail(e.expression, fi);
  }
  const strict0 = strictTop || ast.body.some((s, i) => s.directive === 'use strict' && ast.body.slice(0, i).every((t) => t.directive));
  ast.body.forEach((s) => rec(s, { fi: null, strict: strict0, blockDepth: 0, inParams: false }));
  for (const f of fns) {
    if (f.strict) continue;
    const add = (k, v = 1) => { out[k] = (out[k] || 0) + v; };
    if (f.arrow && f.ownEval) { add('arrowEval'); if (f.paramEval) add('arrowParamEval'); if (f.ownEval > f.paramEval) add('arrowBodyEval'); if (f.argRef) add('arrowEvalArgRef'); }
    if (!f.arrow && f.ownEval && f.argRef) add('fnEvalArgRef' + (f.simple ? '-simple' : '-nonsimple'));
    if (!f.arrow && !f.ownEval) { // eval only through nested arrows
      if (fns.some((g) => g.arrow && g.ownEval && !g.strict && (() => { let p = g.parent; while (p) { if (p === f) return true; if (!p.arrow) return false; p = p.parent; } return false; })())) add('fnEvalOnlyInNestedArrow');
    }
    const holder = f.ownEval > 0 || (f.bfa > 0 && (f.arrow || !f.simple));
    if (holder && f.tail) { add('holderTail', f.tail); out.tailCallees = (out.tailCallees || []).concat(f.tailCallees); }
    if (holder && f.indirect) add('holderIndirect', f.indirect);
    if (f.bfa && (f.arrow || !f.simple)) add('bfaHolder');
    if (f.bfa && !f.arrow && f.simple) add('bfaSimpleFn');
    if (f.arrow && f.ownEval && f.argWrite) add('arrowEvalArgWrite');
  }
}
const res = {};
for (const [pop, dirs] of Object.entries(POPS)) {
  const S = res[pop] = { files: 0, excluded: 0, unparsed: 0, reach: {}, list: {} };
  for (const d of dirs) for (const f of ls(path.join(root, d)).sort()) {
    const src = fs.readFileSync(f, 'utf8');
    if (pop === 'e-annexb-neg' && EXCL.test(src)) { S.excluded++; continue; }
    S.files++;
    const fl = (/^flags:\s*\[([^\]]*)\]/m.exec(src) || [, ''])[1].split(',').map((s) => s.trim());
    const out = {};
    scan(src, fl.includes('onlyStrict'), fl.includes('module'), out, 0);
    if (out.unparsed) { S.unparsed++; continue; }
    const flat = Object.assign({}, out); const sub = out.sub || {}; delete flat.sub;
    for (const [k, v] of Object.entries(sub)) if (typeof v === 'number') flat['inEval:' + k] = v; else if (Array.isArray(v)) flat['inEval:' + k] = v;
    for (const [k, v] of Object.entries(flat)) {
      if (k === 'tailCallees' || k === 'bfaKinds' || k.endsWith('tailCallees') || k.endsWith('bfaKinds')) continue;
      S.reach[k] = (S.reach[k] || 0) + 1; (S.list[k] = S.list[k] || []).push(path.relative(root, f) + (flat[k.replace(/[^:]*$/, '') + 'tailCallees'] && k.endsWith('holderTail') ? ' callees=' + flat[k.replace(/[^:]*$/, '') + 'tailCallees'].join('|') : '') + (k.endsWith('bfaProgram') || k.endsWith('bfaHolder') || k.endsWith('bfaSimpleFn') ? ' kinds=' + (flat[k.replace(/[^:]*$/, '') + 'bfaKinds'] || []).join('|') : ''));
    }
  }
}
fs.writeFileSync('myscan-out.json', JSON.stringify(res, null, 1));
for (const [p, S] of Object.entries(res)) { console.log(p, 'files', S.files, 'excluded', S.excluded, 'unparsed', S.unparsed); for (const [k, v] of Object.entries(S.reach).sort()) console.log('  ', k, v); }
