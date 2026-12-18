// RB-2a: row-reach tags over the e-step populations (paper only).
// Run: node --expose-internals escan2.js <suite-test-dir> <out-dir>
// For every direct or indirect eval call (and Function constructor call) with literal text,
// tokenizes the text with node's bundled acorn and tags which compiler-1/2 rows it reaches.
'use strict';
const fs = require('fs');
const path = require('path');
const acorn = require('internal/deps/acorn/acorn/dist/acorn');

const [testDir, outDir] = process.argv.slice(2);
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
function strLit(n) {
  if (!n) return null;
  if (n.type === 'Literal' && typeof n.value === 'string') return n.value;
  if (n.type === 'TemplateLiteral' && n.expressions.length === 0) return n.quasis[0].value.cooked;
  if (n.type === 'BinaryExpression' && n.operator === '+') { const a = strLit(n.left), b = strLit(n.right); return a !== null && b !== null ? a + b : null; }
  return null;
}
function tokens(text) {
  const out = [];
  try { for (const t of acorn.tokenizer(text, { ecmaVersion: 'latest' })) out.push(t); } catch (e) { out.push({ type: { label: 'ERR' }, value: String(e.message) }); }
  return out;
}
function tagText(text, kind, tags) {
  const ts = tokens(text);
  const lab = (t) => t.type.label;
  for (let i = 0; i < ts.length; i++) {
    const t = ts[i];
    if (lab(t) === 'super') tags.add('FF6/EE1:super');
    if (lab(t) === 'new' && ts[i + 1] && lab(ts[i + 1]) === '.' && ts[i + 2] && ts[i + 2].value === 'target') tags.add('FF6/EE1:new.target');
    if (lab(t) === 'name' && t.value === 'arguments') tags.add('FF6/EE1:arguments');
    if (lab(t) === 'privateId') tags.add('PN1:private-name');
    if (lab(t) === 'break' || lab(t) === 'continue') tags.add('LB1:jump');
    if (lab(t) === 'var' || lab(t) === 'function') tags.add('DE3:var-or-function-decl');
    if (lab(t) === 'name' && t.value === 'eval' && ts[i + 1] && lab(ts[i + 1]) === '(' && kind === 'indirect') tags.add('V046:direct-in-indirect');
    if (lab(t) === 'ERR') tags.add('tokenizer-error');
  }
}
const summary = {};
for (const [pop, dirs] of Object.entries(POPS)) {
  const files = [].concat(...dirs.map((d) => listJs(path.join(testDir, d)))).sort();
  const counts = {}; const lines = [];
  for (const f of files) {
    const src = fs.readFileSync(f, 'utf8');
    if (EXCLUDE_CAP.test(src)) continue;
    const rel = path.relative(path.dirname(testDir), f).split(path.sep).join('/');
    const isModule = /flags:\s*\[[^\]]*\bmodule\b/.test(src);
    let ast;
    try { ast = acorn.parse(src, { ecmaVersion: 'latest', sourceType: isModule ? 'module' : 'script', allowHashBang: true }); } catch (e) { continue; }
    const tags = new Set();
    let nonLiteralEval = false;
    const visit = (n) => {
      if (!n || typeof n.type !== 'string') return;
      if (n.type === 'CallExpression' || n.type === 'NewExpression') {
        const c = n.callee;
        const direct = n.type === 'CallExpression' && c.type === 'Identifier' && c.name === 'eval';
        const indirect = n.type === 'CallExpression' && ((c.type === 'SequenceExpression' && c.expressions.at(-1).name === 'eval') || (c.type === 'MemberExpression' && !c.computed && c.property.name === 'eval') || (c.type === 'Identifier' && /^(indirectEval|geval|evil)$/.test(c.name)));
        const dyn = c.type === 'Identifier' && /^(Function|GeneratorFunction|AsyncFunction|AsyncGeneratorFunction)$/.test(c.name);
        if (direct || indirect || dyn) {
          const lits = n.arguments.map(strLit);
          if (lits.length && lits.every((x) => x !== null)) tagText(lits.join('\n'), direct ? 'direct' : indirect ? 'indirect' : 'dyn', tags);
          else if (n.arguments.length) nonLiteralEval = true;
          tags.add(direct ? 'call:direct-eval' : indirect ? 'call:indirect-eval' : 'call:dynamic-function');
        }
      }
      for (const k of Object.keys(n)) { const v = n[k]; if (Array.isArray(v)) v.forEach(visit); else if (v && typeof v.type === 'string') visit(v); }
    };
    visit(ast);
    if (nonLiteralEval) tags.add('call:non-literal-text');
    for (const t of tags) counts[t] = (counts[t] || 0) + 1;
    if ([...tags].some((t) => !t.startsWith('call:'))) lines.push(rel + '\t' + [...tags].sort().join(' '));
  }
  fs.writeFileSync(path.join(outDir, pop + '.reach.tsv'), lines.join('\n') + '\n');
  summary[pop] = counts;
}
fs.writeFileSync(path.join(outDir, 'reach-summary.json'), JSON.stringify(summary, null, 1) + '\n');
console.log(JSON.stringify(summary, null, 1));
