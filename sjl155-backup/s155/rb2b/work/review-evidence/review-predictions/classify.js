// Reviewer's classifier for one program text (reuses myscan's rules); prints reach classes.
'use strict';
const acorn = require('internal/deps/acorn/acorn/dist/acorn');
const kids = (n) => Object.keys(n).filter((k) => !['type', 'start', 'end'].includes(k)).flatMap((k) => Array.isArray(n[k]) ? n[k].filter((x) => x && typeof x.type === 'string') : (n[k] && typeof n[k].type === 'string' ? [n[k]] : []));
const isFn = (n) => /^(FunctionDeclaration|FunctionExpression|ArrowFunctionExpression)$/.test(n.type);
const lit = (a) => !a ? null : a.type === 'Literal' && typeof a.value === 'string' ? a.value : a.type === 'TemplateLiteral' && !a.expressions.length ? a.quasis[0].value.cooked : a.type === 'BinaryExpression' && a.operator === '+' ? ((l, r) => l != null && r != null ? l + r : null)(lit(a.left), lit(a.right)) : null;
function classify(code, strictTop = false, tag = '') {
  const R = new Set();
  let ast; try { ast = acorn.parse(code, { ecmaVersion: 'latest', sourceType: 'script', allowReturnOutsideFunction: true }); } catch (e) { R.add(tag + 'UNPARSED'); return R; }
  const fns = [];
  function rec(n, c) {
    if (isFn(n)) {
      const own = n.body.type === 'BlockStatement' && n.body.body.some((s, i) => s.directive === 'use strict' && n.body.body.slice(0, i).every((t) => t.directive));
      const st = c.strict || own;
      const fi = { arrow: n.type === 'ArrowFunctionExpression', simple: n.params.every((p) => p.type === 'Identifier'), strict: st, parent: c.fi, ownEval: 0, paramEval: 0, tail: 0, indirect: 0, bfa: 0, argRef: 0, withIn: 0 };
      fns.push(fi);
      if (n.type === 'FunctionDeclaration' && c.blockDepth > 0 && n.id && n.id.name === 'arguments' && !st && !n.async && !n.generator) { if (c.fi) c.fi.bfa++; R.add(tag + 'BFA:' + (c.fi ? (c.fi.arrow ? 'arrow' : 'fn') + (c.fi.simple ? '-simple' : '-nonsimple') : 'program')); }
      n.params.forEach((p) => rec(p, { fi, strict: st, blockDepth: 0, inParams: true }));
      const bc = { fi, strict: st, blockDepth: 0, inParams: false };
      if (n.body.type === 'BlockStatement') n.body.body.forEach((s) => rec(s, bc)); else { tail(n.body, fi); rec(n.body, bc); }
      return;
    }
    if (/^(ClassDeclaration|ClassExpression)$/.test(n.type)) { kids(n).forEach((k) => rec(k, Object.assign({}, c, { strict: true }))); return; }
    if (n.type === 'ReturnStatement' && n.argument && c.fi) tail(n.argument, c.fi);
    if (n.type === 'WithStatement') { let p = c.fi; while (p) { p.withIn++; p = p.parent; } }
    if (n.type === 'Identifier' && n.name === 'arguments' && c.fi) c.fi.argRef++;
    if (n.type === 'CallExpression' && n.callee.type === 'Identifier' && n.callee.name === 'eval' && !n.optional) {
      if (!c.strict) { if (c.fi) { c.fi.ownEval++; if (c.inParams) c.fi.paramEval++; } }
      const t = lit(n.arguments[0]); if (t != null) classify(t, c.strict, tag + 'inEval:').forEach((x) => R.add(x));
    } else if ((n.type === 'CallExpression' || n.type === 'NewExpression') && ((n.callee.type === 'SequenceExpression' && n.callee.expressions.at(-1).name === 'eval') || (n.callee.type === 'MemberExpression' && !n.callee.computed && n.callee.property.name === 'eval') || (n.callee.type === 'Identifier' && n.callee.name === 'Function') || (n.optional && n.callee.name === 'eval'))) {
      if (c.fi) c.fi.indirect++;
      const t = n.callee.name === 'Function' ? lit(n.arguments.at(-1)) : lit(n.arguments[0]);
      if (t != null) classify(n.callee.name === 'Function' ? '(function(){' + t + '\n})' : t, false, tag + 'inIndirect:').forEach((x) => R.add(x));
    }
    const nb = /^(BlockStatement|SwitchCase|IfStatement|LabeledStatement|ForStatement|ForInStatement|ForOfStatement|WhileStatement|DoWhileStatement|TryStatement|CatchClause|WithStatement)$/.test(n.type);
    kids(n).forEach((k) => rec(k, nb ? Object.assign({}, c, { blockDepth: c.blockDepth + 1 }) : c));
  }
  function tail(e, fi) { if (e.type === 'CallExpression') fi.tail++; else if (e.type === 'ConditionalExpression') { tail(e.consequent, fi); tail(e.alternate, fi); } else if (e.type === 'LogicalExpression') tail(e.right, fi); else if (e.type === 'SequenceExpression') tail(e.expressions.at(-1), fi); }
  const s0 = strictTop || ast.body.some((s, i) => s.directive === 'use strict' && ast.body.slice(0, i).every((t) => t.directive));
  ast.body.forEach((s) => rec(s, { fi: null, strict: s0, blockDepth: 0, inParams: false }));
  for (const f of fns) {
    if (f.strict) continue;
    if (f.arrow && f.ownEval) R.add(tag + 'EVA' + (f.paramEval ? ':params' : '') + (f.ownEval > f.paramEval ? ':body' : ''));
    if (f.arrow && f.ownEval && f.argRef) R.add(tag + 'EVA-ARGREF');
    if (!f.arrow && f.ownEval && f.argRef) R.add(tag + 'FNEVAL-ARGREF' + (f.simple ? '' : ':nonsimple'));
    if (!f.arrow && !f.ownEval && fns.some((g) => g.arrow && g.ownEval && !g.strict && (() => { let p = g.parent; while (p) { if (p === f) return true; if (!p.arrow) return false; p = p.parent; } return false; })())) R.add(tag + 'EVN');
    const holder = f.ownEval > 0 || (f.bfa > 0 && (f.arrow || !f.simple));
    if (holder && f.tail) R.add(tag + 'HOLDER-TAIL');
    if (holder && f.indirect) R.add(tag + 'HOLDER-INDIRECT');
  }
  return R;
}
module.exports = classify;
if (require.main === module) {
  // input: TSV lines "id<TAB>source" on stdin
  const lines = require('fs').readFileSync(0, 'utf8').split('\n').filter(Boolean);
  for (const l of lines) { const i = l.indexOf('\t'); const id = l.slice(0, i); const src = l.slice(i + 1); const r = [...classify(src)]; if (r.length) console.log(id + '\t' + r.join(' ')); }
}
