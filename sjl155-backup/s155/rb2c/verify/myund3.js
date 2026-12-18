const fs=require('fs'),path=require('path');const acorn=require('internal/deps/acorn/acorn/dist/acorn');const walk=require('internal/deps/acorn/acorn-walk/dist/walk');
const root=process.argv[2];function ls(d){let o=[];for(const e of fs.readdirSync(d,{withFileTypes:true})){const p=path.join(d,e.name);if(e.isDirectory())o=o.concat(ls(p));else if(e.name.endsWith('.js'))o.push(p);}return o;}
function strOf(a){ if(!a) return null; if(a.type==='Literal'&&typeof a.value==='string')return a.value; if(a.type==='TemplateLiteral')return a.quasis.map(q=>q.value.cooked).join(''); if(a.type==='BinaryExpression'&&a.operator==='+'){return (strOf(a.left)??'')+(strOf(a.right)??'');} return null;}
const cat={};
for(const f of ls(path.join(root,'test/annexB'))){const src=fs.readFileSync(f,'utf8');let ast;try{ast=acorn.parse(src,{ecmaVersion:'latest',sourceType:'script'})}catch(e){continue}
 let id=false,str=false,raw=false;walk.full(ast,nd=>{if(nd.type==='CallExpression'&&nd.callee.type==='Identifier'&&nd.callee.name==='eval'){const s=strOf(nd.arguments[0]);if(s==null)return;if(/\bundefined\b/.test(s))raw=true;
  for(const t of acorn.tokenizer(s,{ecmaVersion:'latest'})){ if(t.type.label==='name'&&t.value==='undefined')id=true; if((t.type.label==='string'||t.type.label==='template')&&/\bundefined\b/.test(t.value))str=true; }}});
 if(raw){const k=(id?'id':'')+(str?'str':'')||'comment?';cat[k]=(cat[k]||0)+1;}}
console.log(cat);
