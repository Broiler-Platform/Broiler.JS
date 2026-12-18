// verifier's own, independent reach scan (subset of classes): WE, WA, IA per population; ALE for annexB.
'use strict';
const fs=require('fs'),path=require('path');
const acorn=require('internal/deps/acorn/acorn/dist/acorn');
const walk=require('internal/deps/acorn/acorn-walk/dist/walk');
const root=process.argv[2];
const POPS={'e-eval-neg':['test/language/eval-code'],'e-annexb-neg':['test/annexB'],'e-class-neg':['test/language/statements/class/elements','test/language/expressions/class/elements']};
function ls(d){let o=[];for(const e of fs.readdirSync(d,{withFileTypes:true})){const p=path.join(d,e.name);if(e.isDirectory())o=o.concat(ls(p));else if(e.name.endsWith('.js')&&!e.name.endsWith('_FIXTURE.js'))o.push(p);}return o;}
const EX=/\$262\s*\.\s*(agent|IsHTMLDDA|AbstractModuleSource)\b/;
function strOf(a){ if(!a) return null; if(a.type==='Literal'&&typeof a.value==='string')return a.value; if(a.type==='TemplateLiteral')return a.quasis.map(q=>q.value.cooked).join(''); if(a.type==='BinaryExpression'&&a.operator==='+'){const l=strOf(a.left),r=strOf(a.right);return (l??'')+(r??'');} return null;}
const res={};
for(const [pop,dirs] of Object.entries(POPS)){
  let files=[];for(const d of dirs)files=files.concat(ls(path.join(root,d)));
  files=files.filter(f=>!EX.test(fs.readFileSync(f,'utf8')));
  const r={files:files.length,parsed:0,WE:[],WA:[],IA:[],ALE:[]};
  for(const f of files){
    const src=fs.readFileSync(f,'utf8');
    const mod=/flags:\s*\[[^\]]*\bmodule\b/.test(src);
    const strict=/flags:\s*\[[^\]]*\bonlyStrict\b/.test(src);
    let ast; try{ast=acorn.parse((strict?'"use strict";\n':'')+src,{ecmaVersion:'latest',sourceType:mod?'module':'script'});}catch(e){continue;}
    r.parsed++;
    let we=false,wa=false,ia=false;
    walk.fullAncestor(ast,(n,st,anc)=>{
      if(n.type==='CallExpression'&&n.callee.type==='Identifier'&&n.callee.name==='eval'&&!n.optional){
        const s=strOf(n.arguments[0]); const names=s!=null&&/\barguments\b/.test(s);
        if(names) ia=true;
        if(anc.some(a=>a.type==='WithStatement')){we=true; if(names)wa=true;}
      }
    });
    if(we)r.WE.push(path.relative(root,f)); if(wa)r.WA.push(path.relative(root,f)); if(ia)r.IA.push(path.relative(root,f));
    if(pop==='e-annexb-neg'&&!mod){
      // ALE: Script-level block function (not in a function), no Script-level var/function/let/const/class of the name,
      // no enclosing block declaring the name lexically, a Script-level reference to the name and a Script-level direct eval.
      const top=new Set(); for(const s of ast.body){ if(s.type==='FunctionDeclaration')top.add(s.id.name); if(s.type==='VariableDeclaration')for(const d of s.declarations)if(d.id.type==='Identifier')top.add(d.id.name); if(s.type==='ClassDeclaration')top.add(s.id.name);}
      const aliases=new Set(); let scriptEval=false; const refs=new Set();
      walk.fullAncestor(ast,(n,st,anc)=>{
        const inFn=anc.slice(0,-1).some(a=>/Function/.test(a.type)||a.type==='ClassBody');
        if(n.type==='FunctionDeclaration'&&!n.generator&&!n.async&&!inFn&&anc.length>2){
          const blocked=anc.slice(0,-1).some(a=>(a.type==='BlockStatement'||a.type==='SwitchStatement'||a.type==='ForStatement'||a.type==='ForInStatement'||a.type==='ForOfStatement'||a.type==='CatchClause')&&lexNames(a).has(n.id.name)&&a!==anc[anc.length-2]) || (lexNamesTop(ast).has(n.id.name));
          if(!blocked) aliases.add(n.id.name);
        }
        if(!inFn&&n.type==='CallExpression'&&n.callee.type==='Identifier'&&n.callee.name==='eval')scriptEval=true;
        if(!inFn&&n.type==='Identifier'){const p=anc[anc.length-2]; if(p&&!(p.type==='FunctionDeclaration'&&p.id===n)&&!(p.type==='MemberExpression'&&p.property===n&&!p.computed)&&!(p.type==='Property'&&p.key===n&&!p.computed))refs.add(n.name);}
      });
      if(scriptEval&&[...aliases].some(a=>!top.has(a)&&refs.has(a)))r.ALE.push(path.relative(root,f));
    }
  }
  r.nWE=r.WE.length;r.nWA=r.WA.length;r.nIA=r.IA.length;r.nALE=r.ALE.length; res[pop]=r;
}
function lexNamesTop(ast){const s=new Set();for(const st of ast.body){if(st.type==='VariableDeclaration'&&st.kind!=='var')for(const d of st.declarations)if(d.id.type==='Identifier')s.add(d.id.name);if(st.type==='ClassDeclaration')s.add(st.id.name);}return s;}
function lexNames(b){const s=new Set();const body=b.type==='BlockStatement'?b.body:b.type==='SwitchStatement'?b.cases.flatMap(c=>c.consequent):[];for(const st of body){if(st.type==='VariableDeclaration'&&st.kind!=='var')for(const d of st.declarations)if(d.id.type==='Identifier')s.add(d.id.name);if(st.type==='ClassDeclaration')s.add(st.id.name);if(st.type==='FunctionDeclaration')s.add(st.id.name);}
 if(b.type==='CatchClause'&&b.param&&b.param.type!=='Identifier'){const o=[];(function pn(p){if(!p)return;if(p.type==='Identifier')o.push(p.name);else if(p.type==='ObjectPattern')p.properties.forEach(q=>pn(q.type==='RestElement'?q.argument:q.value));else if(p.type==='ArrayPattern')p.elements.forEach(pn);else if(p.type==='AssignmentPattern')pn(p.left);})(b.param);o.forEach(x=>s.add(x));}
 return s;}
for(const [k,r] of Object.entries(res)) console.log(k, JSON.stringify({files:r.files,parsed:r.parsed,WE:r.nWE,WA:r.nWA,IA:r.nIA,ALE:r.nALE}));
console.log('WE e-eval:',res['e-eval-neg'].WE); console.log('ALE:',res['e-annexb-neg'].ALE.join('\n'));
