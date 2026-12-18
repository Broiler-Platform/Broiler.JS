const fs=require('fs'),path=require('path');const acorn=require('internal/deps/acorn/acorn/dist/acorn');const walk=require('internal/deps/acorn/acorn-walk/dist/walk');
const root=process.argv[2];function ls(d){let o=[];for(const e of fs.readdirSync(d,{withFileTypes:true})){const p=path.join(d,e.name);if(e.isDirectory())o=o.concat(ls(p));else if(e.name.endsWith('.js')&&!e.name.endsWith('_FIXTURE.js'))o.push(p);}return o;}
const EX=/\$262\s*\.\s*(agent|IsHTMLDDA|AbstractModuleSource)\b/;let n=0;const fam={};
function strOf(a){ if(!a) return null; if(a.type==='Literal'&&typeof a.value==='string')return a.value; if(a.type==='TemplateLiteral')return a.quasis.map(q=>q.value.cooked).join(''); if(a.type==='BinaryExpression'&&a.operator==='+'){return (strOf(a.left)??'')+(strOf(a.right)??'');} return null;}
for(const f of ls(path.join(root,'test/annexB'))){const src=fs.readFileSync(f,'utf8');if(EX.test(src))continue;let ast;try{ast=acorn.parse(src,{ecmaVersion:'latest',sourceType:'script'})}catch(e){continue}
 let hit=false;walk.full(ast,nd=>{if(nd.type==='CallExpression'&&nd.callee.type==='Identifier'&&nd.callee.name==='eval'){const s=strOf(nd.arguments[0]);if(s&&/\bundefined\b/.test(s))hit=true;}});
 if(hit){n++;console.error(path.relative(root,f));const k=path.basename(f).replace(/^(func|global)-.*?-eval-(func|global)-/,'$1-*-eval-$2-');fam[k]=(fam[k]||0)+1;}}
console.log(n);console.log(fam);
