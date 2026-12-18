const vm=require('vm'),fs=require('fs');
const src=fs.readFileSync(process.argv[2],'utf8');
const out=[]; const ctx=vm.createContext({print:(x)=>out.push(String(x))});
vm.runInContext(src,ctx); console.log(out.join('\n'));
