// extract tt(id, source) calls as id<TAB>source (evaluates only the string literals via JSON-ish parse with acorn)
const acorn = require('internal/deps/acorn/acorn/dist/acorn'); const fs = require('fs');
for (const f of process.argv.slice(2)) { const ast = acorn.parse(fs.readFileSync(f, 'utf8'), { ecmaVersion: 'latest' });
  for (const s of ast.body) { const e = s.expression; if (e && e.type === 'CallExpression' && e.callee.name === 'tt') console.log(e.arguments[0].value + '\t' + e.arguments[1].value.replace(/\n/g, '\\n')); } }
