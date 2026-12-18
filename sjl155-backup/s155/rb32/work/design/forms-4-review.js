// RB-32 fixer: forms added at review (design-4 section 14). The model-soundness lens's M1-M7 (copied from
// rb32/work/review-model-soundness, ms-forms.js a9327421, ms-forms-2.js e4eb6899, ms-forms-3.js 0d59c6cd) and the
// fixer's R1-R4 at the pairing's hard shapes. Run as a Script under node (the reference oracle); each line prints
// "<id> => <answer>". These are the specification's answers as node gives them; o3g's answers are not run (diag 0).
// M1 is a place where o3g's answer differs from the specification's (o3g strips every leading "}" from a template
// piece's raw text; traced from code, not run): commit 4 must keep o3g's answer there (design 3.5).
function t(id, fn) { var r; try { r = String(fn()); } catch (e) { r = "THROWS " + e.name; } console.log(id + " => " + r); }
// M1 raw of a piece whose text begins with "}"
t("M1-raw-leading-brace-first", function () { return JSON.stringify(String.raw`}a`); });
t("M1b-raw-leading-brace-tail", function () { return JSON.stringify(String.raw`${0}}b`); });
t("M1c-raw-leading-braces-middle", function () { return JSON.stringify(String.raw`${0}}}c${1}d`); });
// M2 two tagged-template sites that start at one offset (the strings object's key is the first piece's offset)
t("M2-nested-tag-sites", function () { function f(s) { f.last = s; return function (s2) { return s2 === f.last; }; } return (f`x`)`x`; });
t("M2b-unparenthesised", function () { function f(s) { f.last = s; return function (s2) { return s2 === f.last; }; } return f`x``x`; });
// M3 shorthand forms (the bridge shares one node for key and value)
t("M3-shorthand", function () { var a = 1, b = 2; var o = { a, b }; var { a: x, b: y = 5 } = o; var p, q; ({ p, q = 3 } = o); return [o.a, o.b, x, y, p, q].join("|"); });
// M4 default parameters and elisions (library nodes with no bridged counterpart and the reverse)
t("M4-defaults-elisions", function () { function g(a, b = a + 1, [, c] = [0, 9]) { return a + b + c; } var [, , z] = [1, 2, 3]; return g(1) + "|" + z; });
// M5 a parenthesised anonymous function or class is still named
t("M5-paren-anon-value-named", function () { var f; f = (function () {}); var h; h ||= ((() => 1)); var o = { a: (function () {}), [("k")]: (class {}) }; return f.name + "|" + h.name + "|" + o.a.name + "|" + o.k.name; });
// M6 this as an argument and as an operand
t("M6-this-typeof-arg", function () { function g(x) { return typeof x; } return (function () { "use strict"; return typeof this + "|" + g(this); })(); });
// M7 parenthesised operands of typeof, delete and unary minus
t("M7-paren-operands", function () { var o = { p: 1 }; globalThis.gq7 = 1; return typeof (undeclared7) + "|" + delete (gq7) + "|" + (o.p, delete (o.p)) + "|" + -(5) + "|" + typeof -(5n); });
// R1 an object-binding rest (the bridge's ObjectProperty(spread, spread))
t("R1-object-binding-rest", function () { var { a, ...r } = { a: 1, b: 2, c: 3 }; var s; ({ ...s } = { d: 4 }); return a + "|" + Object.keys(r).join(",") + "|" + s.d; });
// R2 a static block (the bridge synthesises a function expression for it)
t("R2-static-block", function () { class C { static x = 1; static { C.x = C.x + 2; } } return C.x; });
// R3 a class with a computed key, a getter and a shorthand method beside a default parameter
t("R3-class-members", function () { var k = "m"; class C { [k](a = 2) { return a; } get g() { return 5; } } var c = new C(); return c.m() + "|" + c.g; });
// R4 a deep chain whose middle holds a function expression (the library path and the frontier on one deep walk)
t("R4-deep-chain-function", function () { return Function("var a = 1" + "+1".repeat(1000) + "+(function () { return 1; })()" + "+1".repeat(1000) + "; return a;")(); });
