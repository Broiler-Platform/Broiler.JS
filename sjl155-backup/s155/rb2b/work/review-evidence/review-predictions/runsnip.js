// reviewer's own runner: each snippet as a classic Script in a fresh context, print -> stdout
const vm = require('vm'); const fs = require('fs'); const path = require('path');
const dir = process.argv[2];
(async () => {
for (const f of fs.readdirSync(dir).filter(n => n.endsWith('.js')).sort()) {
  const out = [];
  const ctx = vm.createContext({ print: (s) => out.push(String(s)) });
  try { vm.runInContext(fs.readFileSync(path.join(dir, f), 'utf8'), ctx, { filename: f }); }
  catch (e) { out.push('THROW ' + e.name + ': ' + e.message); }
  await new Promise(r => setTimeout(r, 50));
  console.log(f.replace(/\.js$/, '') + '\t' + out.join(' // '));
}
})();
