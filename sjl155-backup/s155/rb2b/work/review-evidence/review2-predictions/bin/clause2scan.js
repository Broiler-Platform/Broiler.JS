// Independent scan: functions/arrows (sloppy, var scope = their body) holding an admitted-looking block function
// `arguments` (in a nested Block/Switch, not inside a nested function) AND a top-level `var arguments` or a top-level
// function declaration `arguments` in the same var scope (AnnexBExisting returns it: an alias of kind Var/Function).
const fs = require('fs');
const acorn = require('internal/deps/acorn/acorn/dist/acorn');
const list = fs.readFileSync(process.argv[2], 'utf8').split('\n').filter(Boolean);
let hits = 0, parsed = 0;
function isFn(n){ return n && /^(FunctionDeclaration|FunctionExpression|ArrowFunctionExpression)$/.test(n.type); }
function scanFn(fn, path){
  if (fn.body.type !== 'BlockStatement') return;
  const hpe = !fn.params.every(p => p.type === 'Identifier');
  const isArrow = fn.type === 'ArrowFunctionExpression';
  if (fn.params.some(p => p.type==='Identifier' && p.name==='arguments')) return;
  let topVar = false, topFn = false, blockFn = false;
  for (const s of fn.body.body) {
    if (s.type==='FunctionDeclaration' && s.id && s.id.name==='arguments') topFn = true;
  }
  (function walk(n, depth, inBlock){
    if (!n || typeof n.type !== 'string') return;
    if (isFn(n) && n !== fn) return;
    if (n.type==='VariableDeclaration' && n.kind==='var') for (const d of n.declarations) if (d.id.type==='Identifier' && d.id.name==='arguments') topVar = true;
    if (n.type==='FunctionDeclaration' && n !== fn && n.id && n.id.name==='arguments' && inBlock && !n.async && !n.generator) blockFn = true;
    for (const k in n) { if (k==='type'||k==='start'||k==='end') continue; const v = n[k];
      const nb = inBlock || (n !== fn.body && (n.type==='BlockStatement'||n.type==='SwitchCase'));
      if (Array.isArray(v)) v.forEach(c => walk(c, depth+1, nb)); else if (v && typeof v.type==='string') walk(v, depth+1, nb); }
  })(fn.body, 0, false);
  if (blockFn && (topVar || topFn) && (isArrow || hpe)) { hits++; console.log('HIT', path, fn.start, isArrow?'arrow':'hpe-fn', topVar?'var':'', topFn?'fn':''); }
}
for (const p of list) {
  let src; try { src = fs.readFileSync(p, 'utf8'); } catch { continue; }
  if (!/function\s+arguments/.test(src)) continue;
  let ast; try { ast = acorn.parse(src, {ecmaVersion: 'latest', sourceType: 'script', allowHashBang: true}); parsed++; } catch { continue; }
  (function all(n){ if (!n || typeof n.type!=='string') return; if (isFn(n)) scanFn(n, p);
    for (const k in n) { const v=n[k]; if (Array.isArray(v)) v.forEach(all); else if (v && typeof v.type==='string') all(v); } })(ast);
}
console.log('parsed-with-fn-arguments', parsed, 'hits', hits);
