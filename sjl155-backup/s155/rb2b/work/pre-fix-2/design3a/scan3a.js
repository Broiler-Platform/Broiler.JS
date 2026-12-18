// RB-2b (SJL-15.5 B-1 redo), paper only: reach scan of commit 3a's mechanisms over the three e-step populations of
// the pinned test262 (ccaac100, tar sha256 f58ce791...), with node v22's bundled acorn. Written 2026-12-11.
// Run: node --expose-internals scan3a.js <suite-root> <out-dir>
// Reach classes (design-3a.md section 7.5):
//   BFA  a block-level plain FunctionDeclaration named `arguments` (sloppy), by its var scope's holder kind:
//        arrow-simple, arrow-nonsimple, fn-nonsimple (the model's Dynamic/BlockFunction holders, M4),
//        fn-simple, script (unchanged lowering: Static / Global);
//   EVA  a sloppy direct eval `eval(...)` whose nearest enclosing function is an arrow, in its body or its parameters
//        (M2/M3: the arrow is the eval's var scope; V015's shape);
//   EVN  a sloppy non-arrow function whose own code holds no direct eval but a nested arrow does (the base made it an
//        eval-shadow boundary through ParameterDirectEvalDetector's descent into arrows; the model does not, M2);
//   TCH  a tail-position call (return f(..), a concise arrow body f(..)) in the own code of a holder that registers frame
//        bindings (a sloppy function or arrow with a direct eval in its own code, or a BFA holder) (M5's hold);
//   IEH  an indirect eval ((0, eval)(..), x.eval(..)) or Function(..) call in the own code of such a holder (the
//        program-scope walk residual);
//   BFA-EVAL  a string literal passed to a direct or indirect eval that itself parses with a BFA.
'use strict';
const fs = require('fs');
const path = require('path');
const acorn = require('internal/deps/acorn/acorn/dist/acorn');

const [suiteRoot, outDir] = process.argv.slice(2);
fs.mkdirSync(outDir, { recursive: true });
const POPS = {
  'e-eval-neg': ['test/language/eval-code'],
  'e-annexb-neg': ['test/annexB'],
  'e-class-neg': ['test/language/statements/class/elements', 'test/language/expressions/class/elements'],
};
const EXCLUDE_CAP = /\$262\s*\.\s*(agent|IsHTMLDDA|AbstractModuleSource)\b/; // rb2a escan.js L18's rule, for the counts

function listJs(dir) {
  const out = [];
  for (const e of fs.readdirSync(dir, { withFileTypes: true })) {
    const p = path.join(dir, e.name);
    if (e.isDirectory()) out.push(...listJs(p));
    else if (e.isFile() && e.name.endsWith('.js') && !e.name.endsWith('_FIXTURE.js')) out.push(p);
  }
  return out.sort();
}
function meta(src) {
  const m = /\/\*---([\s\S]*?)---\*\//.exec(src);
  const b = m ? m[1] : '';
  const fl = /^flags:\s*\[([^\]]*)\]/m.exec(b);
  const flags = fl ? fl[1].split(',').map((s) => s.trim()) : [];
  return { flags, negative: /^negative:/m.test(b), negParse: /^negative:[\s\S]*?phase:\s*parse/m.test(b) };
}
function parse(code, module) {
  try { return acorn.parse(code, { ecmaVersion: 'latest', sourceType: module ? 'module' : 'script', allowHashBang: true, allowReturnOutsideFunction: false }); }
  catch (e) { return null; }
}
const isFn = (n) => n && (n.type === 'FunctionDeclaration' || n.type === 'FunctionExpression' || n.type === 'ArrowFunctionExpression');
const simpleParams = (fn) => fn.params.every((p) => p.type === 'Identifier');
const hasUseStrict = (body) => body && body.type === 'BlockStatement' && body.body.some((s, i) => s.directive === 'use strict' && body.body.slice(0, i).every((t) => t.directive));
function isDirectEval(n) { return n.type === 'CallExpression' && !n.optional && n.callee.type === 'Identifier' && n.callee.name === 'eval'; }
function isIndirectEvalOrFunction(n) {
  if (n.type !== 'CallExpression' && n.type !== 'NewExpression') return false;
  const c = n.callee;
  if (c.type === 'SequenceExpression') { const l = c.expressions[c.expressions.length - 1]; return l.type === 'Identifier' && l.name === 'eval'; }
  if (c.type === 'MemberExpression' && !c.computed && c.property.name === 'eval') return true;
  if (c.type === 'Identifier' && c.name === 'Function') return true;
  return n.type === 'CallExpression' && n.optional && c.type === 'Identifier' && c.name === 'eval';
}
function strArg(n) {
  const a = n.arguments && n.arguments[0];
  if (!a) return null;
  if (a.type === 'Literal' && typeof a.value === 'string') return a.value;
  if (a.type === 'TemplateLiteral' && a.expressions.length === 0) return a.quasis[0].value.cooked;
  return null;
}
// Generic child walk over acorn's ESTree.
function children(n) {
  const out = [];
  for (const k of Object.keys(n)) {
    if (k === 'type' || k === 'start' || k === 'end' || k === 'loc' || k === 'range') continue;
    const v = n[k];
    if (Array.isArray(v)) { for (const x of v) if (x && typeof x.type === 'string') out.push(x); }
    else if (v && typeof v.type === 'string') out.push(v);
  }
  return out;
}

// Function-level facts: for each function (and the program), its own direct evals, nested-arrow evals, tail calls,
// indirect evals, BFA declarations it holds as var scope.
function analyse(ast, strictTop) {
  const facts = { bfa: [], eva: 0, evaParams: 0, evn: 0, tch: 0, ieh: 0, evalTexts: [] };
  const fnInfo = new Map(); // node -> info
  function info(fn) {
    if (!fnInfo.has(fn)) fnInfo.set(fn, { fn, directEval: false, nestedArrowEval: false, bfaHolder: false, tail: 0, indirect: 0, strict: false });
    return fnInfo.get(fn);
  }
  // walk(node, ctx): ctx = { fn (nearest function or Program), varFn (nearest non-arrow function or Program for var),
  //   strict, inBlock (block nesting below the function body), inParams }
  function walk(n, ctx) {
    if (!n) return;
    if (isFn(n)) {
      const strict = ctx.strict || hasUseStrict(n.body);
      const nctx = { fn: n, strict, inBlock: false, inParams: true, parentFn: ctx.fn };
      info(n).strict = strict;
      info(n).parentFn = ctx.fn;
      for (const p of n.params) walk(p, nctx);
      const bctx = Object.assign({}, nctx, { inParams: false });
      if (n.body.type === 'BlockStatement') { for (const s of n.body.body) walk(s, bctx); }
      else {
        // concise body: a call there is in tail position
        if (n.body.type === 'CallExpression') info(n).tail++;
        walk(n.body, bctx);
      }
      return;
    }
    if (n.type === 'ClassBody' || n.type === 'ClassDeclaration' || n.type === 'ClassExpression') {
      for (const c of children(n)) walk(c, Object.assign({}, ctx, { strict: true }));
      return;
    }
    if (n.type === 'FunctionDeclaration') return; // unreachable (isFn)
    if (n.type === 'BlockStatement' || n.type === 'SwitchCase' || n.type === 'IfStatement') {
      const inner = Object.assign({}, ctx, { inBlock: true });
      if (n.type === 'IfStatement') {
        walk(n.test, ctx);
        for (const c of [n.consequent, n.alternate]) {
          if (!c) continue;
          if (c.type === 'FunctionDeclaration') noteDecl(c, inner);
          walk(c, inner);
        }
        return;
      }
      const list = n.type === 'BlockStatement' ? n.body : n.consequent;
      if (n.type === 'SwitchCase' && n.test) walk(n.test, ctx);
      for (const s of list) { if (s.type === 'FunctionDeclaration') noteDecl(s, inner); walk(s, inner); }
      return;
    }
    if (n.type === 'ReturnStatement' && n.argument && n.argument.type === 'CallExpression') info(ctx.fn).tail++;
    if (n.type === 'CallExpression' || n.type === 'NewExpression') {
      if (isDirectEval(n) && !ctx.strict) {
        const i = info(ctx.fn);
        i.directEval = true;
        if (ctx.fn.type === 'ArrowFunctionExpression') { facts.eva++; if (ctx.inParams) facts.evaParams++; }
        const s = strArg(n); if (s !== null) facts.evalTexts.push({ text: s, direct: true, strict: ctx.strict });
      } else if (isIndirectEvalOrFunction(n)) {
        info(ctx.fn).indirect++;
        const s = strArg(n); if (s !== null && n.callee.type !== 'Identifier') facts.evalTexts.push({ text: s, direct: false, strict: false });
      }
    }
    for (const c of children(n)) walk(c, ctx);
  }
  function noteDecl(d, ctx) {
    if (!d.id || d.id.name !== 'arguments' || d.generator || d.async || ctx.strict) return;
    const holder = ctx.fn;
    let kind;
    if (holder.type === 'Program') kind = 'script';
    else if (holder.type === 'ArrowFunctionExpression') kind = simpleParams(holder) ? 'arrow-simple' : 'arrow-nonsimple';
    else kind = simpleParams(holder) ? 'fn-simple' : 'fn-nonsimple';
    facts.bfa.push(kind);
    if (kind === 'arrow-simple' || kind === 'arrow-nonsimple' || kind === 'fn-nonsimple') info(holder).bfaHolder = true;
  }
  info(ast).strict = strictTop;
  walk(Object.assign({}, ast, { type: 'BlockStatement' }), { fn: ast, strict: strictTop, inBlock: false, inParams: false });
  // the program's own top-level function declarations are not block functions: the walk above treated the Program as
  // a block; undo that by filtering 'script' entries made by top-level declarations
  facts.bfa = facts.bfa.filter((k, i) => true);
  for (const [fn, i] of fnInfo) {
    if (fn.type === 'Program') continue;
    // EVN: a sloppy non-arrow function with no own direct eval, but a nested arrow (only arrows between) with one
    if (fn.type !== 'ArrowFunctionExpression' && !i.directEval && !i.strict) {
      for (const [g, j] of fnInfo) {
        if (g.type !== 'ArrowFunctionExpression' || !j.directEval) continue;
        let p = j.parentFn; let ok = false;
        while (p) { if (p === fn) { ok = true; break; } if (p.type !== 'ArrowFunctionExpression') break; p = fnInfo.get(p) && fnInfo.get(p).parentFn; }
        if (ok) { facts.evn++; break; }
      }
    }
    const holder = (i.directEval && !i.strict) || i.bfaHolder;
    if (holder) { facts.tch += i.tail; facts.ieh += i.indirect; }
  }
  return facts;
}
// The Program-level walk above treats top-level FunctionDeclarations of a script as block functions; correct that by
// scanning the program body for top-level declarations named arguments first.
function topLevelArgumentsDecls(ast) { return ast.body.filter((s) => s.type === 'FunctionDeclaration' && s.id && s.id.name === 'arguments').length; }

const summary = {};
const rows = [];
for (const [pop, dirs] of Object.entries(POPS)) {
  const s = { files: 0, excluded: 0, parsed: 0, unparsed: 0, bfaFiles: 0, bfa: {}, evaFiles: 0, evaParamsFiles: 0, evnFiles: 0, tchFiles: 0, iehFiles: 0, bfaEvalTextFiles: 0, anyReachFiles: 0 };
  for (const d of dirs) {
    for (const f of listJs(path.join(suiteRoot, d))) {
      const rel = path.relative(suiteRoot, f);
      const src = fs.readFileSync(f, 'utf8');
      if (pop === 'e-annexb-neg' && EXCLUDE_CAP.test(src)) { s.excluded++; continue; }
      s.files++;
      const m = meta(src);
      const module = m.flags.includes('module');
      const strictTop = m.flags.includes('onlyStrict') || module;
      const ast = parse(src, module);
      if (!ast) { s.unparsed++; rows.push([pop, rel, 'unparsed', '', '', '', '', '', '', m.negative ? 'negative' : 'positive']); continue; }
      s.parsed++;
      const fx = analyse(ast, strictTop || (ast.body[0] && ast.body[0].directive === 'use strict'));
      const topDecl = topLevelArgumentsDecls(ast);
      let bfa = fx.bfa.slice();
      for (let k = 0; k < topDecl; k++) { const i = bfa.indexOf('script'); if (i >= 0) bfa.splice(i, 1); }
      let bfaEval = 0;
      for (const t of fx.evalTexts) {
        const a = parse(t.text, false);
        if (!a) continue;
        const sub = analyse(a, t.strict);
        let sb = sub.bfa.slice();
        const td = topLevelArgumentsDecls(a);
        for (let k = 0; k < td; k++) { const i = sb.indexOf('script'); if (i >= 0) sb.splice(i, 1); }
        if (sb.length) bfaEval++;
      }
      for (const k of bfa) s.bfa[k] = (s.bfa[k] || 0) + 1;
      const reach = [];
      if (bfa.length) { s.bfaFiles++; reach.push('BFA:' + bfa.join('+')); }
      if (fx.eva) { s.evaFiles++; reach.push('EVA:' + fx.eva); }
      if (fx.evaParams) s.evaParamsFiles++;
      if (fx.evn) { s.evnFiles++; reach.push('EVN:' + fx.evn); }
      if (fx.tch) { s.tchFiles++; reach.push('TCH:' + fx.tch); }
      if (fx.ieh) { s.iehFiles++; reach.push('IEH:' + fx.ieh); }
      if (bfaEval) { s.bfaEvalTextFiles++; reach.push('BFA-EVAL:' + bfaEval); }
      if (reach.length) s.anyReachFiles++;
      if (reach.length) rows.push([pop, rel, reach.join(' '), m.negative ? (m.negParse ? 'negative-parse' : 'negative-other') : 'positive', m.flags.join(',')]);
    }
  }
  summary[pop] = s;
}
fs.writeFileSync(path.join(outDir, 'reach3a.tsv'), 'population\tpath\treach\tkind\tflags\n' + rows.map((r) => r.join('\t')).join('\n') + '\n');
fs.writeFileSync(path.join(outDir, 'reach3a-summary.json'), JSON.stringify(summary, null, 1) + '\n');
console.log(JSON.stringify(summary, null, 1));
