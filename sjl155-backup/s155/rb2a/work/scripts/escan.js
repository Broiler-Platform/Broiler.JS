// RB-2a e-step population scanner (paper only; reads the extracted pinned test262 suite).
// Run: node --expose-internals escan.js <suite-test-dir> <out-dir>
// Uses the acorn bundled in node v22. Writes per-population TSVs and a summary JSON.
'use strict';
const fs = require('fs');
const path = require('path');
const acorn = require('internal/deps/acorn/acorn/dist/acorn');
const walk = require('internal/deps/acorn/acorn-walk/dist/walk');

const [testDir, outDir] = process.argv.slice(2);
fs.mkdirSync(outDir, { recursive: true });

const POPS = {
  'e-eval-neg': ['language/eval-code'],
  'e-annexb-neg': ['annexB'],
  'e-class-neg': ['language/statements/class/elements', 'language/expressions/class/elements'],
};
const EXCLUDE_CAP = /\$262\s*\.\s*(agent|IsHTMLDDA|AbstractModuleSource)\b/;

function listJs(dir) {
  const out = [];
  for (const e of fs.readdirSync(dir, { withFileTypes: true })) {
    const p = path.join(dir, e.name);
    if (e.isDirectory()) out.push(...listJs(p));
    else if (e.isFile() && e.name.endsWith('.js') && !e.name.endsWith('_FIXTURE.js')) out.push(p);
  }
  return out;
}

function meta(src) {
  const m = /\/\*---([\s\S]*?)---\*\//.exec(src);
  const block = m ? m[1] : '';
  const list = (k) => {
    const r = new RegExp('^' + k + ':\\s*\\[([^\\]]*)\\]', 'm').exec(block);
    return r ? r[1].split(',').map((s) => s.trim()).filter(Boolean) : [];
  };
  const neg = /^negative:\s*\n((?:[ \t]+.*\n?)*)/m.exec(block);
  let negative = null;
  if (neg) {
    const phase = /phase:\s*(\S+)/.exec(neg[1]);
    const type = /type:\s*(\S+)/.exec(neg[1]);
    negative = { phase: phase && phase[1], type: type && type[1] };
  }
  return { flags: list('flags'), features: list('features'), negative };
}

function parse(code, opts) {
  try {
    return acorn.parse(code, Object.assign({ ecmaVersion: 'latest', allowHashBang: true, locations: false }, opts));
  } catch (e) {
    return { error: String(e.message) };
  }
}

function strLit(n) {
  if (!n) return null;
  if (n.type === 'Literal' && typeof n.value === 'string') return n.value;
  if (n.type === 'TemplateLiteral' && n.expressions.length === 0) return n.quasis[0].value.cooked;
  return null;
}

function isIndirectEvalCallee(c) {
  if (!c) return false;
  if (c.type === 'SequenceExpression' && c.expressions.length && c.expressions[c.expressions.length - 1].type === 'Identifier' && c.expressions[c.expressions.length - 1].name === 'eval') return true;
  if (c.type === 'MemberExpression' && !c.computed && c.property.name === 'eval') return true; // globalThis.eval, this.eval
  if (c.type === 'Identifier' && /^(indirectEval|geval|evil|indirect|e)$/.test(c.name)) return 'alias?';
  return false;
}

// Collect facts for one program text in a context.
function scanProgram(code, ctx, depth, facts) {
  const ast = parse(code, { sourceType: ctx.module ? 'module' : 'script', allowReturnOutsideFunction: !!ctx.fnBody });
  if (ast.error) { facts.parseErrors.push({ ctx: ctx.name, depth, msg: ast.error }); return; }
  const strictTop = ctx.strict || (ast.body[0] && ast.body[0].directive === 'use strict');
  // dup params in sloppy generator/async functions with simple params
  const visitFn = (node, strict) => {
    const s = strict || (node.body && node.body.type === 'BlockStatement' && node.body.body[0] && node.body.body[0].directive === 'use strict');
    const simple = node.params.every((p) => p.type === 'Identifier');
    if (simple && (node.generator || node.async) && node.type !== 'ArrowFunctionExpression') {
      const names = node.params.map((p) => p.name);
      if (new Set(names).size !== names.length) facts.dupParams.push({ ctx: ctx.name, depth, strict: !!s, kind: (node.async ? 'async' : '') + (node.generator ? '*' : ''), params: names.join(',') });
    }
    return s;
  };
  const rec = (node, strict, inClass) => {
    if (!node || typeof node.type !== 'string') return;
    let s = strict;
    if (node.type === 'ClassDeclaration' || node.type === 'ClassExpression') { s = true; inClass = true; }
    if (node.type === 'FunctionDeclaration' || node.type === 'FunctionExpression' || node.type === 'ArrowFunctionExpression') s = visitFn(node, strict);
    if (node.type === 'Super') facts.superUse.push({ ctx: ctx.name, depth });
    if (node.type === 'PrivateIdentifier' && ctx.name !== 'file') facts.privInEval.push({ ctx: ctx.name, depth, name: node.name });
    if ((node.type === 'BreakStatement' || node.type === 'ContinueStatement') && node.label && ctx.name !== 'file') facts.labelInEval.push({ ctx: ctx.name, depth });
    if (node.type === 'CallExpression' || node.type === 'NewExpression') {
      const c = node.callee;
      const arg0 = strLit(node.arguments[0]);
      if (node.type === 'CallExpression' && c.type === 'Identifier' && c.name === 'eval') {
        facts.directEval.push({ ctx: ctx.name, depth, strict: !!s, lit: arg0 !== null });
        if (ctx.name.startsWith('eval-indirect')) facts.directInIndirect.push({ depth, strict: !!s, text: arg0 });
        if (arg0 !== null && depth < 3) scanProgram(arg0, { name: 'eval-direct', strict: s, module: false }, depth + 1, facts);
      } else if (node.type === 'CallExpression' && isIndirectEvalCallee(c)) {
        facts.indirectEval.push({ ctx: ctx.name, depth, lit: arg0 !== null, alias: isIndirectEvalCallee(c) === 'alias?' });
        if (arg0 !== null && depth < 3) scanProgram(arg0, { name: 'eval-indirect', strict: false, module: false }, depth + 1, facts);
      } else if (c.type === 'Identifier' && /^(Function|GeneratorFunction|AsyncFunction|AsyncGeneratorFunction)$/.test(c.name)) {
        const lits = node.arguments.map(strLit);
        facts.dynFn.push({ ctx: ctx.name, depth, ctor: c.name, allLit: lits.every((x) => x !== null) });
      }
    }
    for (const k of Object.keys(node)) {
      if (k === 'type' || k === 'start' || k === 'end') continue;
      const v = node[k];
      if (Array.isArray(v)) v.forEach((x) => x && typeof x.type === 'string' && rec(x, s, inClass));
      else if (v && typeof v.type === 'string') rec(v, s, inClass);
    }
  };
  rec(ast, strictTop, false);
  // assert.throws(SyntaxError, ...) whose callback text names eval or Function
  walk.full(ast, (n) => {
    if (n.type === 'CallExpression' && n.callee.type === 'MemberExpression' && n.callee.object.name === 'assert' && n.callee.property.name === 'throws' && n.arguments[0] && n.arguments[0].name === 'SyntaxError') {
      const t = code.slice(n.start, n.end);
      facts.throwsSyntax.push({ ctx: ctx.name, depth, viaEval: /\beval\b/.test(t), viaFunction: /\bFunction\b/.test(t) });
    }
  });
}

const summary = {};
for (const [pop, dirs] of Object.entries(POPS)) {
  const files = [].concat(...dirs.map((d) => listJs(path.join(testDir, d)))).sort();
  const rows = [];
  const s = { files: 0, excluded: 0, negativeFiles: 0, negParse: 0, negOther: 0, onlyStrict: 0, noStrict: 0, module: 0, raw: 0, sloppyOriginal: 0,
    withDirectEval: 0, withIndirectEval: 0, directInIndirect: 0, dupParamsSloppy: 0, dupParamsStrict: 0, throwsSyntaxViaEval: 0, throwsSyntaxViaFunction: 0,
    dynFn: 0, superInEvalOrFn: 0, privInEval: 0, labelInEval: 0, parseFailFile: 0 };
  for (const f of files) {
    const src = fs.readFileSync(f, 'utf8');
    const rel = path.relative(path.dirname(testDir), f).split(path.sep).join('/');
    if (EXCLUDE_CAP.test(src)) { s.excluded++; continue; }
    s.files++;
    const m = meta(src);
    const strict = m.flags.includes('onlyStrict');
    const mod = m.flags.includes('module');
    if (strict) s.onlyStrict++; if (m.flags.includes('noStrict')) s.noStrict++; if (mod) s.module++; if (m.flags.includes('raw')) s.raw++;
    if (!strict && !mod) s.sloppyOriginal++;
    if (m.negative) { s.negativeFiles++; if (m.negative.phase === 'parse') s.negParse++; else s.negOther++; }
    const facts = { parseErrors: [], dupParams: [], superUse: [], privInEval: [], labelInEval: [], directEval: [], indirectEval: [], directInIndirect: [], dynFn: [], throwsSyntax: [] };
    scanProgram(src, { name: 'file', strict, module: mod }, 0, facts);
    const fileParseFail = facts.parseErrors.some((e) => e.ctx === 'file');
    if (fileParseFail) s.parseFailFile++;
    const tags = [];
    if (facts.directEval.length) { s.withDirectEval++; tags.push('direct-eval'); }
    if (facts.indirectEval.length) { s.withIndirectEval++; tags.push('indirect-eval'); }
    if (facts.directInIndirect.length) { s.directInIndirect++; tags.push('direct-in-indirect'); }
    const dS = facts.dupParams.filter((d) => !d.strict), dT = facts.dupParams.filter((d) => d.strict);
    if (dS.length) { s.dupParamsSloppy++; tags.push('dup-params-sloppy:' + dS.map((d) => d.ctx + '/' + d.kind + '(' + d.params + ')').join(';')); }
    if (dT.length) { s.dupParamsStrict++; tags.push('dup-params-strict'); }
    if (facts.throwsSyntax.some((t) => t.viaEval)) { s.throwsSyntaxViaEval++; tags.push('throws-SyntaxError-via-eval'); }
    if (facts.throwsSyntax.some((t) => t.viaFunction)) { s.throwsSyntaxViaFunction++; tags.push('throws-SyntaxError-via-Function'); }
    if (facts.dynFn.length) { s.dynFn++; tags.push('dynamic-function'); }
    if (facts.superUse.some((u) => u.ctx !== 'file')) { s.superInEvalOrFn++; tags.push('super-in-eval-code'); }
    if (facts.privInEval.length) { s.privInEval++; tags.push('private-name-in-eval-code'); }
    if (facts.labelInEval.length) { s.labelInEval++; tags.push('labelled-jump-in-eval-code'); }
    const evalParseFail = facts.parseErrors.filter((e) => e.ctx !== 'file');
    if (evalParseFail.length) tags.push('eval-text-early-error(acorn):' + evalParseFail.length);
    if (fileParseFail) tags.push('file-early-error(acorn)');
    rows.push([rel, m.flags.join(',') || '-', m.negative ? m.negative.phase + '/' + m.negative.type : '-', tags.join(' ') || '-'].join('\t'));
  }
  fs.writeFileSync(path.join(outDir, pop + '.tsv'), 'file\tflags\tnegative\ttags\n' + rows.join('\n') + '\n');
  summary[pop] = s;
}
fs.writeFileSync(path.join(outDir, 'summary.json'), JSON.stringify(summary, null, 1) + '\n');
console.log(JSON.stringify(summary, null, 1));
