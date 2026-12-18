const fs=require('fs'),path=require('path'); const classify=require('./classify.js');
const [man, t262, local] = process.argv.slice(2);
const counts={}, ex={}; let n=0, sloppyRows=0;
for (const l of fs.readFileSync(man,'utf8').split('\n')) {
  if (!/^[TJV]\d/.test(l)) continue; const f=l.split('\t'); const [id,origin,p,,goal,variants]=f;
  if (goal!=='script' || !variants.includes('sloppy')) continue; sloppyRows++;
  const fp = origin==='test262' ? path.join(t262,p) : path.join(local,p);
  let src; try { src=fs.readFileSync(fp,'utf8'); } catch(e) { counts.MISSING=(counts.MISSING||0)+1; continue; }
  const r=classify(src,false);
  for (const k of r) { if (/UNPARSED$/.test(k)) continue; const kk=k.replace(/^(inEval:|inIndirect:)+/,'(in eval text) '); counts[kk]=(counts[kk]||0)+1; (ex[kk]=ex[kk]||[]).length<4 && ex[kk].push(id+' '+p); }
}
console.log('sloppy script rows', sloppyRows); console.log(counts); console.log(JSON.stringify(ex,null,1));
