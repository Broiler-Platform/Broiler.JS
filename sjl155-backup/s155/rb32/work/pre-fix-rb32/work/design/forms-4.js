// RB-32 designer: forms for commit 4's design (the expressions family on the shared tree). Each form is a place where
// a lowering that reads the library's tree must give the answer today's bridged lowering gives (field 7 "no move"),
// or a place the design names. Run as a Script under node (the reference oracle); each line prints "<id> => <answer>".
// These are the programs' answers by the specification as node gives them; o3g's answers are not run (diag budget 0).
function t(id, fn) { var r; try { r = String(fn()); } catch (e) { r = "THROWS " + e.name; } console.log(id + " => " + r); }

// N1 this (the bridge builds an identifier named this)
t("F01-this-sloppy-strict", function () { return (function () { return typeof this; })() + "|" + (function () { "use strict"; return typeof this; })(); });
// N2 a parenthesised target names nothing (VisitAssignmentExpression's WasParenthesized test)
t("F02-paren-target-no-name", function () { var f; (f) = function () {}; var g; g = function () {}; return JSON.stringify(f.name) + "|" + g.name; });
// N11 (eval)(src) is a direct eval
t("F03-paren-eval-direct", function () { return (function () { (eval)("var q3 = 1"); return typeof q3; })(); });
// N11 eval?.(src) is an indirect eval
t("F04-optional-eval-indirect", function () { globalThis.tag4 = "outer"; return (function () { var tag4 = "inner"; return eval?.("tag4"); })(); });
// mixed tree (c): a const head's closure in the test, renamed by the for-loop pass
t("F05-const-head-closure", function () { var fs = []; for (const i = 0; fs.push(() => i), fs.length < 2; ) {} return fs[0](); });
// N6 a tagged template's invalid escape: cooked undefined, raw kept
t("F06-tagged-invalid-escape", function () { return (function (s) { return (s[0] === undefined) + "|" + s.raw[0]; })`\unicode`; });
// N6 template cooking
t("F07-template-cooked", function () { return `\u{41}\x42\u0043|${1 + 1}|\``; });
// RS4 kept: update of a const
t("F08-const-update", function () { const c = 1; try { c++; } catch (e) { return e.name; } return "none"; });
// CI-11: delete arguments in a non-arrow function
t("F09-delete-arguments", function () { return (function () { return delete arguments; })(); });
// disagreement (3): a with object's this for a call
t("F10-with-call-this", function () { var o = { f() { return this === o; } }; with (o) { return f(); } });
// disagreement (2): arrow arguments
t("F11-arrow-arguments", function () { return (function () { return () => arguments.length; })(1, 2)(); });
// disagreement (5): eval's var undefined in a function (untraced candidate at o3g)
t("F12-eval-var-undefined", function () { return (function () { return eval("var undefined = 5; undefined"); })(); });
// N7 numeric literals
t("F13-numbers", function () { return [0x1F, 1_000, 1e3, 0b101, 0o17, .5, typeof 10n].join("|"); });
// N9 regular expression literal
t("F14-regex", function () { var r = /a\/b/gi; return r.source + "|" + r.flags; });
// a parenthesised member call keeps its this; a comma loses it
t("F15-paren-call-this", function () { var o = { f() { "use strict"; return this === o; } }; return (o.f)() + "|" + (0, o.f)(); });
// NE1 naming by logical assignment to a name
t("F16-logical-assign-name", function () { var h; h ||= function () {}; var k = 0; k ??= 1; return h.name + "|" + k; });
// N5 optional chain broken by parentheses
t("F17-paren-chain", function () { var a = null; try { return (a?.b).c; } catch (e) { return e.name; } });
// object literal: computed key, getter name, method this
t("F18-object-literal", function () { var k = "x"; var o = { [k]: 1, get g() { return 2; }, m() { return this.x; } }; return o.x + "|" + Object.getOwnPropertyDescriptor(o, "g").get.name + "|" + o.m(); });
// update on a member and a name, prefix and postfix
t("F19-update-forms", function () { var n = "1"; var o = { p: "2" }; var a = n++; var b = ++o.p; return typeof a + a + "|" + n + "|" + b; });
// N3 logical, coalesce and private-in operators
t("F20-logical-private-in", function () { class C { #p; static has(o) { return #p in o; } } return (0 || "a") + "|" + (null ?? "b") + "|" + (1 && 2) + "|" + C.has(new C()) + "|" + C.has({}); });
// N13 new.target in a function and an arrow inside it
t("F21-new-target", function () { function F() { return { a: new.target === F, b: (() => new.target === F)() }; } var r = new F(); return r.a + "|" + r.b + "|" + (F() === undefined); });
// typeof of an undeclared name and of a name in its TDZ
t("F22-typeof", function () { var r = typeof notDeclared4; try { typeof tdz4; let tdz4 = 1; } catch (e) { r += "|" + e.name; } return r; });
// spread in an array, a call and new
t("F23-spread", function () { var a = [1, 2]; function f(x, y) { return x + y; } function G(x, y) { this.s = x * y; } return [...a, 3].length + "|" + f(...a) + "|" + new G(...a).s; });
// sequence and conditional
t("F24-sequence-conditional", function () { var x = (1, 2, 3); return (x > 2 ? "y" : "n") + x; });
// a deep left-nested chain (DeeplyNestedSourceTests' shape, small)
t("F25-binary-chain", function () { return Function("var a = 1" + "+1".repeat(2000) + "; return a;")(); });
