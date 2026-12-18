// read-code-sites oracle probes (RB-20 reader, code-sites angle); node is the reference oracle.
var out = [];
// P1: sloppy f, strict arrow inside reads f's arguments first: mapped per f (sloppy, simple list).
function p1(a) { var g = () => { "use strict"; return arguments; }; var o = g(); a = 9; return String(o[0]); }
out.push("p1 " + p1(1));
// P2: write-only arguments in a sloppy function with a simple list: the binding is local, not global.
function p2(a) { arguments = 5; return typeof globalThis.arguments; }
out.push("p2 " + p2(1));
// P3: block function named arguments in a sloppy function, no reference: copy-out overwrites the arguments binding.
function p3(a) { { function arguments() {} } return typeof arguments; }
out.push("p3 " + p3(1));
// P4: (eval)(...) as a direct call in a non-arrow sloppy function: var lands in f.
function p4() { (eval)("var q4 = 4"); return typeof q4; }
out.push("p4 " + p4());
// P5: strict function with a direct eval reading a local by name.
function p5() { "use strict"; var x = 7; return eval("x"); }
out.push("p5 " + p5());
console.log(out.join("\n"));
