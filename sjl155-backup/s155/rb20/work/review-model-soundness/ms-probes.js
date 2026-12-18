var out = [];
function p(n, f) { var r; try { r = f(); } catch (e) { r = e.name; } out.push(n + " => " + r); }
p("cjs-top-arguments", function () { return typeof arguments; });
p("field-init-eval-local", function () { var x = "fi"; class C { y = eval("x"); } return new C().y; });
p("static-block-eval-local", function () { var x = "sb"; var r; class C { static { r = eval("x"); } } return r; });
p("top-fn-arguments-eval", function () { function arguments() { return 1; } return eval("typeof arguments"); });
p("let-arguments-eval", function () { let arguments = 7; return eval("arguments"); });
p("arrow-nonsimple-var-arguments-copyout", function () { return ((a = 1) => { var arguments; { function arguments() {} } return typeof arguments; })(); });
p("arrow-simple-var-arguments", function () { return ((a) => { var r = typeof arguments; var arguments; return r; })(1); });
p("cjs-arguments-length", function () { return "n/a"; });
console.log(out.join("\n"));
console.log("cjs-module-top => " + typeof arguments + ":" + (typeof arguments === "object" ? arguments.length : "-"));
