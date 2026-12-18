// scan-undefined.js: reads {path: source} JSON on stdin (tar2json.py over the pinned test262 tar, test/annexB/) and
// counts the files with a syntactically direct eval (a call whose callee is the identifier eval) whose string argument
// (a string literal, a template without substitutions, or a + of such) contains the word "undefined", split by how
// "undefined" appears in that eval text: as an IdentifierName token of the eval code, or only inside a string or
// template literal of the eval code. acorn 8.18.0 (/opt/node-tools). RB-2 close-out, 2026-12-11, paper.
'use strict';
const acorn = require('/opt/node-tools/node_modules/acorn');
const walk = require('/opt/node-tools/node_modules/acorn-walk');
const src = JSON.parse(require('fs').readFileSync(0, 'utf8'));
function strOf(a) {
  if (!a) return null;
  if (a.type === 'Literal' && typeof a.value === 'string') return a.value;
  if (a.type === 'TemplateLiteral' && a.expressions.length === 0) return a.quasis.map(q => q.value.cooked).join('');
  if (a.type === 'BinaryExpression' && a.operator === '+') { const l = strOf(a.left), r = strOf(a.right); return l == null || r == null ? null : l + r; }
  return null;
}
const files = Object.keys(src).sort();
const rows = [];
let parsed = 0, parseFail = 0, directEvalFiles = 0;
for (const f of files) {
  let ast;
  try { ast = acorn.parse(src[f], { ecmaVersion: 'latest', sourceType: 'script', allowHashBang: true }); parsed++; }
  catch (e) { try { ast = acorn.parse(src[f], { ecmaVersion: 'latest', sourceType: 'module' }); parsed++; } catch (e2) { parseFail++; continue; } }
  let hasDirect = false, inText = false, asId = false, inStr = false, tokFail = false, nonStatic = false;
  walk.full(ast, nd => {
    if (nd.type !== 'CallExpression' || nd.callee.type !== 'Identifier' || nd.callee.name !== 'eval') return;
    hasDirect = true;
    const s = strOf(nd.arguments[0]);
    if (s == null) { nonStatic = true; return; }
    if (!/\bundefined\b/.test(s)) return;
    inText = true;
    try {
      for (const t of acorn.tokenizer(s, { ecmaVersion: 'latest', allowReturnOutsideFunction: true })) {
        if (t.type.label === 'name' && t.value === 'undefined') asId = true;
        if ((t.type.label === 'string' || t.type.label === 'template') && /\bundefined\b/.test(String(t.value))) inStr = true;
      }
    } catch (e) { tokFail = true; }
  });
  if (hasDirect) directEvalFiles++;
  if (inText) rows.push([f, asId ? 'identifier' : 'no-identifier', inStr ? 'in-string' : 'no-string', tokFail ? 'tokenizer-error' : 'tokenized', nonStatic ? 'also-non-static-arg' : '-'].join('\t'));
}
const n = k => rows.filter(r => r.split('\t')[1] === k).length;
const strAny = rows.filter(r => r.split('\t')[2] === 'in-string').length;
const strOnly = rows.filter(r => { const c = r.split('\t'); return c[1] === 'no-identifier' && c[2] === 'in-string'; }).length;
const both = rows.filter(r => { const c = r.split('\t'); return c[1] === 'identifier' && c[2] === 'in-string'; }).length;
const tokErr = rows.filter(r => r.split('\t')[3] === 'tokenizer-error').length;
process.stdout.write(rows.join('\n') + '\n');
process.stderr.write(JSON.stringify({ files: files.length, parsed, parseFail, directEvalFiles,
  evalTextNamesUndefined: rows.length, asIdentifier: n('identifier'), notAsIdentifier: n('no-identifier'),
  inStringLiteral: strAny, inStringOnly: strOnly, identifierAndString: both, tokenizerErrors: tokErr }) + '\n');
