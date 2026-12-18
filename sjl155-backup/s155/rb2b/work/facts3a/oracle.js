const vm=require('vm'),fs=require('fs');
const src=fs.readFileSync(process.argv[2],'utf8');
const ctx=vm.createContext({});
console.log(String(vm.runInContext(src,ctx)));
console.log(String(new vm.Script(src).runInThisContext()));
