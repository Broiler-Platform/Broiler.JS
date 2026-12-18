// verifier's own check: a sloppy non-arrow function with no direct eval of its own, but a direct eval inside an arrow nested (through arrows only) in it
const acorn=require('internal/deps/acorn/acorn/dist/acorn');const fs=require('fs');
function walk(n,cb,anc){ if(!n||typeof n.type!=='string')return; cb(n,anc); const a=anc.concat([n]); for(const k in n){ if(k==='type')continue; const v=n[k]; if(Array.isArray(v)) v.forEach(x=>x&&typeof x.type==='string'&&walk(x,cb,a)); else if(v&&typeof v.type==='string') walk(v,cb,a);} }
for(const f of process.argv.slice(2)){ const src=fs.readFileSync(f,'utf8'); if(/flags:\s*\[[^\]]*onlyStrict/.test(src)){console.log('STRICT-ONLY',f);continue;}
 let ast; try{ast=acorn.parse(src,{ecmaVersion:'latest',sourceType:'script',allowReturnOutsideFunction:true});}catch(e){console.log('PARSEFAIL',f,e.message);continue;}
 const hits=[]; walk(ast,(n,anc)=>{ if(n.type==='CallExpression'&&n.callee.type==='Identifier'&&n.callee.name==='eval'){ const fns=anc.filter(x=>/Function/.test(x.type)); const inner=fns[fns.length-1]; if(inner&&inner.type==='ArrowFunctionExpression'){ let i=fns.length-1; while(i>=0&&fns[i].type==='ArrowFunctionExpression') i--; if(i>=0) hits.push(fns[i].type+'@'+fns[i].start);} } },[]);
 console.log(hits.length?'EVN-SHAPE':'NO',f.split('/test/')[1],hits.slice(0,3).join(','));}
