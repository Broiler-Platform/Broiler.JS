// verifier's own runner: each snippet in a fresh node process, as a Script via vm.runInThisContext
const { spawnSync } = require('child_process'); const fs = require('fs'); const path = require('path');
const dir = process.argv[2];
const child = "globalThis.print=(s)=>process.stdout.write(String(s)+'\\n');const vm=require('vm');const src=require('fs').readFileSync(process.argv[1],'utf8');try{vm.runInThisContext(src,{filename:process.argv[1]})}catch(e){process.stdout.write('UNCAUGHT '+e.name+': '+e.message+'\\n')}";
for (const f of fs.readdirSync(dir).filter(n=>n.endsWith('.js')).sort()) {
  const r = spawnSync(process.execPath, ['-e', child, path.join(dir,f)], {encoding:'utf8'});
  process.stdout.write(f.replace(/\.js$/,'') + '\t' + r.stdout.trimEnd().replace(/\n/g,'\\n') + '\t' + r.status + '\n');
}
