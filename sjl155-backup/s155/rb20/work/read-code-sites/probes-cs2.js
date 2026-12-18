// read-code-sites oracle probes 2: an if clause holding a parenthesised function expression (not a declaration).
var out = [];
if (true) (function f6() {});
out.push("p6 " + typeof f6);
var r7 = (function () { if (true) (function () {}); return "ok"; })();
out.push("p7 " + r7);
console.log(out.join("\n"));
