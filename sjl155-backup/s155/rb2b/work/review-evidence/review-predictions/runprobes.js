// reviewer's probe runner: fresh vm context per probe; prelude + tt line + epilogue, print-shell branch.
const vm = require('vm'), fs = require('fs');
const [pre, epi, ...files] = process.argv.slice(2);
const P = fs.readFileSync(pre, 'utf8'), E = fs.readFileSync(epi, 'utf8');
for (const f of files) for (const line of fs.readFileSync(f, 'utf8').split('\n').filter((l) => l.startsWith('tt('))) {
  const out = []; const ctx = vm.createContext({ print: (s) => out.push(String(s)) });
  try { vm.runInContext(P + '\n' + line + '\n' + E, ctx); } catch (e) { out.push('# uncaught ' + e.name); }
  console.log(out.join(' // '));
}
