# RB-20 reader tests-and-moves: writes the candidate DRAFT snippets for commit 3e (paper; not step inputs) into cand3e/.
# Run: python3 -I -B gen-cand3e.py <out-dir>
import sys, os
H = "// RB-20 reader tests-and-moves, candidate DRAFT for commit 3e (paper; not a step input): "
C = [
("c3e-01-arrow-param-block-fn", "R-3a-6 / fk-arrow: an arrow's parameter blocks its block function's alias (simple, non-simple)",
 'var g1 = (a) => { var b = a; { function a() {} } return b + "," + typeof a; };\nvar g2 = (a, c = 2) => { var b = a; { function a() {} } return b + "," + typeof a; };\nprint("c3e-01-arrow-param-block-fn => " + g1(1) + ":" + g2(1));'),
("c3e-02-script-arguments", "R-3a-5: a Script has no arguments binding; an arrow at its top level reads none",
 'var r = (() => typeof arguments)();\nvar s; try { s = String(arguments); } catch (e) { s = e.name; }\nprint("c3e-02-script-arguments => " + r + "|" + typeof arguments + "|" + s);'),
("c3e-03-arrow-eval-writes-local", "DX1: a direct eval only in a nested arrow writes the function's local and parameter",
 'function f() { var x = 1; (() => eval("x = 2"))(); return x; }\nfunction g(a) { (() => eval("a = 5"))(); return a + ":" + arguments[0]; }\nprint("c3e-03-arrow-eval-writes-local => " + f() + "|" + g(1));'),
("c3e-04-strict-eval-reads-local", "DX2: a strict function's direct eval reads its local and its arguments",
 'function f(a) { "use strict"; var v = a; return eval("v + arguments.length"); }\nprint("c3e-04-strict-eval-reads-local => " + f(1, 2));'),
("c3e-05-class-key-eval", "DX3: a direct eval in a nested class's computed key and heritage reads the function's local and arguments",
 'function f(a) { var k = "k"; var r; class C { static [r = eval("k + arguments[0]")] = 1; } return r; }\nfunction g() { var B = class { static t() { return "h"; } }; class C extends eval("B") {} return C.t(); }\nvar s; try { s = g(); } catch (e) { s = e.name; }\nprint("c3e-05-class-key-eval => " + f("x") + "|" + s);'),
("c3e-06-if-switch-param", "AB1: an if-clause and a case-clause function named as a parameter: no alias; without the parameter: an alias",
 'function f(g) { if (true) function g() {} return typeof g; }\nfunction h(g) { switch (1) { case 1: function g() {} } return typeof g; }\nfunction k() { if (true) function g() {} return typeof g; }\nprint("c3e-06-if-switch-param => " + f(1) + ":" + h(1) + ":" + k());'),
("c3e-07-later-lexical", "K1 (a later lexical declaration): an enclosing block's later let withholds the alias, in a function and in eval code",
 'function f() { { { function g() { return 1; } } let g; } return typeof g; }\nvar r1 = f();\nvar r2 = eval("{ { function h() {} } let h; } typeof h");\nprint("c3e-07-later-lexical => " + r1 + ":" + r2);'),
("c3e-08-nonsimple-arrow-eval-named", "R-3c-7: a non-simple arrow's block function named eval or arguments",
 'function outer() { var g = (a = 1) => { { function eval() { return "fe"; } } return typeof eval + "|" + eval(); }; return g(); }\nfunction outer2() { var g = (a = 1) => { var t = typeof arguments; { function arguments() { return "fa"; } } return t + "|" + typeof arguments; }; return g(); }\nprint("c3e-08-nonsimple-arrow-eval-named => " + outer() + ":" + outer2(5));'),
("c3e-09-param-eval-vs-body", "FF5: a direct eval in the parameters against one in the body (separate environments)",
 'function f(a = eval("var z = 1"), b = () => z) { var z = 2; return b() + "," + z; }\nfunction g(a = 1, b = () => typeof y) { eval("var y = 3"); return b() + "," + y; }\nprint("c3e-09-param-eval-vs-body => " + f() + "|" + g());'),
("c3e-10-delete-arguments-holder", "CI-11: delete arguments in a holder arrow at a Script's top level",
 'var r = (() => { eval(""); return delete arguments; })();\nvar s = (() => { eval("var arguments = 1"); return delete arguments; })();\nprint("c3e-10-delete-arguments-holder => " + r + ":" + s);'),
("c3e-11-eval-declares-arguments", "EVDA: eval code declaring arguments in a function, an arrow and a function with parameter expressions",
 'function f(a) { eval("var arguments = 9"); return arguments; }\nfunction g() { return (() => { eval("var arguments = 3"); return arguments; })(); }\nfunction h(a = 0) { eval("var arguments = 4"); return arguments; }\nprint("c3e-11-eval-declares-arguments => " + f(1) + ":" + g() + ":" + h());'),
("c3e-12-paren-eval-arrow", "K5: (eval)(...) in a function and in an arrow inside it",
 'function f() { var x = 1; (eval)("var x = 2"); return x; }\nfunction g() { var x = 1; (() => (eval)("var x = 2"))(); return x; }\nfunction h() { var x = 1; ((eval))("x = 3"); return x; }\nprint("c3e-12-paren-eval-arrow => " + f() + ":" + g() + ":" + h());'),
("c3e-13-mapped-unmapped", "FF3: mapped and unmapped objects, through an arrow and an eval",
 'function f(a) { (() => { arguments[0] = 2; })(); return a; }\nfunction g(a) { eval("arguments[0] = 3"); return a; }\nfunction h(a, ...r) { arguments[0] = 4; return a; }\nfunction k(a) { "use strict"; arguments[0] = 5; return a; }\nprint("c3e-13-mapped-unmapped => " + f(1) + ":" + g(1) + ":" + h(1) + ":" + k(1));'),
("c3e-14-block-arguments-mapped", "K14 with a mapped parameter: the copy-out overwrites the binding, not the parameter",
 'function f(a) { { function arguments() {} } a = 7; return typeof arguments + "|" + a; }\nfunction g(a) { var t = arguments[0]; { function arguments() {} } return t + "|" + typeof arguments; }\nprint("c3e-14-block-arguments-mapped => " + f(1) + ":" + g(6));'),
("c3e-15-global-eval-alias", "3b-17 / R-3b-13 kin: a Script block function the model refuses, then a global eval alias",
 '{ { function q() { return 1; } } let q; }\nvar t1 = typeof q;\neval("{ function q() { return 2; } }");\nprint("c3e-15-global-eval-alias => " + t1 + ":" + typeof q + ":" + q());'),
("c3e-16-arrow-var-param", "R-3d-1: an arrow's body var or function of a parameter's name (one environment)",
 'var h = (a) => { var a; return a; };\nvar k = ({ a }) => { var a; return a; };\nvar m = (a) => { function a() {} return typeof a; };\nvar n = (a) => { var a = a + 1; return a; };\nprint("c3e-16-arrow-var-param => " + h(5) + ":" + k({ a: 6 }) + ":" + m(1) + ":" + n(7));'),
]
d = sys.argv[1]
for name, why, body in C:
    with open(os.path.join(d, name + ".js"), "w", encoding="utf-8", newline="\n") as f:
        f.write(H + why + "\n" + body + "\n")
print(len(C))
