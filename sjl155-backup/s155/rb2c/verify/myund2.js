const fs=require('fs'),path=require('path');const acorn=require('internal/deps/acorn/acorn/dist/acorn');const walk=require('internal/deps/acorn/acorn-walk/dist/walk');
const root=process.argv[2];function ls(d){let o=[];for(const e of fs.readdirSync(d,{withFileTypes:true})){const p=path.join(d,e.name);if(e.isDirectory())o=o.concat(ls(p));else if(e.name.endsWith('.js')&&!e.name.endsWith('_FIXTURE.js'))o.push(p);}return o;}
function strOf(a){ if(!a) return null; if(a.type==='Literal'&&typeof a.value==='string')return a.value; if(a.type==='TemplateLiteral')return a.quasis.map(q=>q.value.cooked).join(''); if(a.type==='BinaryExpression'&&a.operator==='+'){return (strOf(a.left)??'')+(strOf(a.right)??'');} return null;}
let n=0,np=0;const fam={};
for(const f of ls(path.join(root,'test/annexB'))){const src=fs.readFileSync(f,'utf8');let ast;try{ast=acorn.parse(src,{ecmaVersion:'latest',sourceType:'script'})}catch(e){continue}
 let hit=false,unp=false;walk.full(ast,nd=>{if(nd.type==='CallExpression'&&nd.callee.type==='Identifier'&&nd.callee.name==='eval'){const s=strOf(nd.arguments[0]);if(s==null)return;let ea;try{ea=acorn.parse(s,{ecmaVersion:'latest',sourceType:'script'})}catch(e){unp=true;return}
  walk.full(ea,m=>{if(m.type==='Identifier'&&m.name==='undefined')hit=true;});}});
 if(unp)np++; if(hit){n++;const k=path.basename(f).replace(/^(func|global)-.*?-eval-(func|global)-/,'$1-*-eval-$2-');fam[k]=(fam[k]||0)+1;}}
console.log(n,'unparsable-eval-text files',np);console.log(fam);
