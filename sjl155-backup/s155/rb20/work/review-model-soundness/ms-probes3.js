var out = [];
function p(n, f) { var r; try { r = f(); } catch (e) { r = e.name; } out.push(n + " => " + r); }
p("class-heritage-first-arguments", function () { function f(a) { class C extends (arguments[0] = 9, Object) {} return a; } return f(1); });
p("class-key-first-arguments", function () { function f(a) { var o = arguments; class C { [(o = arguments, "k")]() {} } a = 7; return o[0]; } return f(1); });
console.log(out.join("\n"));
