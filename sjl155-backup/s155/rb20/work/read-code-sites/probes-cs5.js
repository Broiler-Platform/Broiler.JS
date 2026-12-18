// read-code-sites oracle probe 5: snippet 3a-41's shape and a write-only arguments in a sloppy function.
var out = [];
function f41(a = 0) { var r = typeof arguments; var arguments; { function arguments() {} } return r + "|" + typeof arguments; }
out.push("3a-41 " + f41(1));
function w(a) { arguments = 5; a = 2; return "ok"; }
out.push("write-only " + w(1) + "|" + typeof globalThis.arguments);
console.log(out.join("\n"));
