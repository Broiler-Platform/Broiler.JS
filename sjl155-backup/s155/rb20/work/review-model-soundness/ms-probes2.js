var out = [];
function p(n, f) { var r; try { r = f(); } catch (e) { r = e.name; } out.push(n + " => " + r); }
p("arrow-var-arguments-blockfn", function () { function g(a) { var h = () => { var r = typeof arguments; var arguments; { function arguments() {} } return r + "|" + typeof arguments; }; return h() + "|" + typeof arguments + "|" + a; } return g(1); });
p("arrow-var-arguments-only", function () { function g(a) { return (() => { var arguments; return typeof arguments; })(); } return g(1); });
console.log(out.join("\n"));
