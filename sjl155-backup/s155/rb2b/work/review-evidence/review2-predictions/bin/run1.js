const vm=require('vm'),fs=require('fs');
globalThis.print=(s)=>process.stdout.write(String(s)+"\n");
const src=fs.readFileSync(process.argv[2],'utf8');
try{ vm.runInThisContext(src,{filename:process.argv[2]}); }catch(e){ print("UNCAUGHT "+e.name); }
