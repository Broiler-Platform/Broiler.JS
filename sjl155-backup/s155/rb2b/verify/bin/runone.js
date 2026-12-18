// verifier: run one file as a classic Script in the main context; print() writes a line
const fs=require('fs'),vm=require('vm');
globalThis.print=(s)=>process.stdout.write(String(s)+'\n');
const src=fs.readFileSync(process.argv[2],'utf8');
try{vm.runInThisContext(src,{filename:process.argv[2]});}catch(e){process.stdout.write('UNCAUGHT '+(e&&e.name)+': '+(e&&e.message)+'\n');}
