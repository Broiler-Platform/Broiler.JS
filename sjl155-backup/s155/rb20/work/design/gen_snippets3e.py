# RB-20 (SJL-15.5 B-1 redo), the designer of commit 3e, paper only: writes the 3e draft snippets (rb20/snippets-3e/),
# their devcheck-form expected file, the full prediction table and the MANIFEST. Each draft is a Script printing one
# line "<name> => <value>" (devcheck-v13.py's form). 3e-01..3e-16 are the tests reader's drafts
# (work/read-tests-and-moves/cand3e, node answers cand3e-node.tsv 21bb5a30) renamed under this header; 3e-17..3e-23 are
# the designer's; 3e-24..3e-29 the fixer's (revision 2, the review's shapes: design-3e section 14). Run with python3 -I -B from rb20/work/design:  python3 -I -B gen_snippets3e.py <node-answers.tsv>
# With a node answers file (run-node.js's output over ../../snippets-3e) it checks that node's answer equals the
# "node expected" column on every row and exits 1 otherwise. Nothing here is a step input.
import hashlib, os, sys

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.normpath(os.path.join(HERE, "..", "..", "snippets-3e"))
HDR = ("// SJL-15.5 B-1 redo, commit 3e (stage RB-20, paper): a DRAFT snippet of design-3e.md section 7, not a step input.\n"
       "// Row(s): {rows}. {what}\n")

# name, kind, rows, what, body (print prefix is the name), node expected, predicted o3d (3d), o3d basis,
# predicted $REF, predicted 3e (recommended answers: Q-155-107 option 1, Q-155-108 option 1),
# predicted 3e (keep answers: Q-155-107 option 2, Q-155-108 option 2), edition note, mechanism
S = []
def add(*a):
    S.append(a)

add("3e-01-arrow-param-block-fn", "DECISIVE", "AB1 (K1 an arrow's parameter), 137a",
    "A block function named like an arrow's parameter: no Annex B alias (B.3.2.1), so no body binding.",
    'var g1 = (a) => { var b = a; { function a() {} } return b + "," + typeof a; };\n'
    'var g2 = (a, c = 2) => { var b = a; { function a() {} } return b + "," + typeof a; };\n'
    'print("{N} => " + g1(1) + ":" + g2(1));\n',
    "1,number:1,number", "undefined,undefined:undefined,undefined",
    "RECORDED by analogy: s12-function-kinds fk-arrow-simple, fk-arrow-non-simple 'undefined,undefined' at 3d (b1/c3d-g/d/snippets)",
    "= 3d", "1,number:1,number", "= 3d", "-", "the entry list from AnnexBAlias (none for a parameter's name); the copy-out blocked by the parameter's binding as for non-arrows")
add("3e-02-script-arguments", "DECISIVE", "FF3 (R-3a-5, CI-7), 122a",
    "A Script has no arguments binding: a top-level read is a Global reference.",
    'var r = (() => typeof arguments)();\n'
    'var s; try { s = String(arguments); } catch (e) { s = e.name; }\n'
    'print("{N} => " + r + "|" + typeof arguments + "|" + s);\n',
    "undefined|undefined|ReferenceError", "undefined|object|[object Arguments]",
    "inference, medium: the arrow is compiled before any top-level read (VisitIdentifier L503-520 -> run-time lookup); the two top-level reads reach MaterializeArgumentsBinding at the program root (L548; R-3a-5, 3a-10/3a-21 field 2 RECORDED 'object')",
    "= 3d", "undefined|undefined|ReferenceError", "= 3d", "-", "Q-155-108 option 1: the arguments branch leaves a program root (Function null) to the ordinary resolution")
add("3e-03-arrow-eval-writes-local", "EXPECT", "FF5 (scalar gate), FF3",
    "A direct eval only in a nested arrow writes a local and a mapped parameter.",
    'function f() { var x = 1; (() => eval("x = 2"))(); return x; }\n'
    'function g(a) { (() => eval("a = 5"))(); return a + ":" + arguments[0]; }\n'
    'print("{N} => " + f() + "|" + g(1));\n',
    "2|5:5", "2|5:5", "inference, high: the AST scan descends into arrows (VisitIdentifier L246-266), so no scalar locals; g's object is mapped",
    "= 3d", "2|5:5", "2|5:5", "-", "DirectEvalOrWithWithin refuses scalar locals; ArgumentsNeeded counts the arrow's eval (ArgumentsOwner walks past arrows)")
add("3e-04-strict-eval-reads-local", "DECISIVE", "FF5 (scalar gate)",
    "A strict direct eval reads a local and arguments: the gate must not use the sloppy-only DirectEvalIn* facts.",
    'function f(a) { "use strict"; var v = a; return eval("v + arguments.length"); }\n'
    'print("{N} => " + f(1, 2));\n',
    "3", "3", "inference, high: the scan counts strict calls; key-in-strict-function RECORDED 'strict' at 3d",
    "= 3d", "3", "3", "-", "DirectEvalOrWithWithin counts candidates of any strictness")
add("3e-05-class-key-eval", "DECISIVE", "FF5 (scalar gate), FF3 (eager)",
    "A direct eval in a class's computed key and heritage reads the function's locals and arguments.",
    'function f(a) { var k = "k"; var r; class C { static [r = eval("k + arguments[0]")] = 1; } return r; }\n'
    'function g() { var B = class { static t() { return "h"; } }; class C extends eval("B") {} return C.t(); }\n'
    'var s; try { s = g(); } catch (e) { s = e.name; }\n'
    'var t; try { t = f("x"); } catch (e) { t = e.name; }\n'
    'print("{N} => " + t + "|" + s);\n',
    "kx|h", "ReferenceError|ReferenceError",
    "inference, medium: the scan stops at classes (VisitIdentifier L268-269), so k and B are scalar locals; key-in-heritage RECORDED 'THROWS ReferenceError' at 3d",
    "= 3d", "kx|h", "= 3d", "-", "DirectEvalOrWithWithin counts the class's candidates (strict); ArgumentsNeeded counts a nested class's keys and heritage")
add("3e-06-if-switch-param", "EXPECT", "AB1 (IsIfClauseFunction, switch)",
    "If-clause and case functions named like a non-arrow's parameter: no alias.",
    'function f(g) { if (true) function g() {} return typeof g; }\n'
    'function h(g) { switch (1) { case 1: function g() {} } return typeof g; }\n'
    'function k() { if (true) function g() {} return typeof g; }\n'
    'print("{N} => " + f(1) + ":" + h(1) + ":" + k());\n',
    "number:number:function", "number:number:function", "inference, high: the bridge screens non-arrow parameters; 3d-27 RECORDED number,0,number",
    "= 3d", "number:number:function", "number:number:function", "-", "control: equal lists")
add("3e-07-later-lexical", "EXPECT", "AB1 (K1 a later lexical declaration)",
    "A later let in an enclosing block withholds the alias; read by typeof, so unobservable.",
    'function f() { { { function g() { return 1; } } let g; } return typeof g; }\n'
    'var r1 = f();\n'
    'var r2 = eval("{ { function h() {} } let h; } typeof h");\n'
    'print("{N} => " + r1 + ":" + r2);\n',
    "undefined:undefined", "undefined:undefined", "inference, high: the bridge's entry binding reads undefined; eval code reads no list",
    "= 3d", "undefined:undefined", "undefined:undefined", "-", "control (typeof)")
add("3e-08-nonsimple-arrow-eval-named", "DIAG", "AB1 (R-3c-7), 137a",
    "Block functions named eval and arguments in an arrow with parameter expressions.",
    'function outer() { var g = (a = 1) => { { function eval() { return "fe"; } } var t; try { t = typeof eval + "|" + eval(); } catch (e) { t = e.name; } return t; }; return g(); }\n'
    'function outer2() { var g = (a = 1) => { var t = typeof arguments; { function arguments() { return "fa"; } } return t + "|" + typeof arguments; }; return g(); }\n'
    'print("{N} => " + outer() + ":" + outer2(5));\n',
    "function|fe:undefined|function", "undefined|TypeError:undefined|function",
    "inference, low: the bridge lists eval for the arrow (an undefined body binding) and FastCompiler.cs L843-848 skips the copy-out; outer2 as s12-blockargs' holder family (at node's answer at 3d)",
    "= 3d", "function|fe:undefined|function", "= 3d",
    "node is not the edition in outer2's first field (V8 hoists a var arguments; B.3.2.1 'F is not arguments' and the model's Dynamic(BlockFunction): 'object')",
    "Q-155-107 option 1: L843-848 deleted, the eval alias copied out as the model's bound BlockFunctionAlias")
add("3e-09-param-eval-vs-body", "EXPECT", "FF5, FF4",
    "Parameter eval vs body eval in a function with parameter expressions.",
    'function f(a = eval("var z = 1"), b = () => z) { var z = 2; return b() + "," + z; }\n'
    'function g(a = 1, b = () => typeof y) { eval("var y = 3"); return b() + "," + y; }\n'
    'print("{N} => " + f() + "|" + g());\n',
    "1,2|undefined,3", "1,2|undefined,3", "inference, medium: FF4's separation (3c) and 3a's eval boundary",
    "1,1|undefined,3 (inference, low; FF4 moved at 3c)", "1,2|undefined,3", "1,2|undefined,3", "-", "control: the boundary (CI-13) is unchanged")
add("3e-10-delete-arguments-holder", "EXPECT", "CI-11",
    "delete arguments in arrows at program scope with a direct eval.",
    'var r = (() => { eval(""); return delete arguments; })();\n'
    'var s = (() => { eval("var arguments = 1"); return delete arguments; })();\n'
    'print("{N} => " + r + ":" + s);\n',
    "true:true", "true:true", "inference, medium: VisitUnaryExpression L68 folds only for a non-arrow root; L82 -> DeleteIdentifier",
    "= 3d", "true:true", "true:true", "-", "CI-11's site reads the model's kind, equal by construction")
add("3e-11-eval-declares-arguments", "EXPECT", "FF3 (eager), FF5",
    "A direct eval declares var arguments in a function, an arrow and a non-simple function.",
    'function f(a) { eval("var arguments = 9"); return arguments; }\n'
    'function g() { return (() => { eval("var arguments = 3"); return arguments; })(); }\n'
    'function h(a = 0) { eval("var arguments = 4"); return arguments; }\n'
    'print("{N} => " + f(1) + ":" + g() + ":" + h());\n',
    "9:3:4", "9:3:4", "inference, medium: the eager binding (containsEval) is the eval's target; 3d-24 RECORDED 1,function for a related shape",
    "= 3d", "9:3:4", "9:3:4", "-", "eager creation keyed on ArgumentsNeeded && DirectEvalOrWithWithin")
add("3e-12-paren-eval-arrow", "EXPECT", "FF5 (K5)",
    "(eval)(...) is a direct call, in a function and in an arrow.",
    'function f() { var x = 1; (eval)("var x = 2"); return x; }\n'
    'function g() { var x = 1; (() => (eval)("var x = 2"))(); return x; }\n'
    'function h() { var x = 1; ((eval))("x = 3"); return x; }\n'
    'print("{N} => " + f() + ":" + g() + ":" + h());\n',
    "2:1:3", "2:1:3", "inference, high: the bridge drops parentheses (WasParenthesized); de3-paren-* MATCH at 3d",
    "= 3d", "2:1:3", "2:1:3", "-", "K5: the model strips parentheses as the scan did")
add("3e-13-mapped-unmapped", "EXPECT", "FF3 (ArgumentsMapped)",
    "Mapped and unmapped objects: an arrow write, an eval write, a rest list, strict.",
    'function f(a) { (() => { arguments[0] = 2; })(); return a; }\n'
    'function g(a) { eval("arguments[0] = 3"); return a; }\n'
    'function h(a, ...r) { arguments[0] = 4; return a; }\n'
    'function k(a) { "use strict"; arguments[0] = 5; return a; }\n'
    'print("{N} => " + f(1) + ":" + g(1) + ":" + h(1) + ":" + k(1));\n',
    "2:3:1:1", "2:3:1:1", "inference, high: V001-V008 at node's answers at 3d",
    "= 3d", "2:3:1:1", "2:3:1:1", "-", "ArgumentsMapped = needed && sloppy && simple, the owner's facts")
add("3e-14-block-arguments-mapped", "EXPECT", "AB1 / FF3 (K14)",
    "A block function named arguments overwrites the mapped object (K14).",
    'function f(a) { { function arguments() {} } a = 7; return typeof arguments + "|" + a; }\n'
    'function g(a) { var t = arguments[0]; { function arguments() {} } return t + "|" + typeof arguments; }\n'
    'print("{N} => " + f(1) + ":" + g(6));\n',
    "function|7:6|function", "function|7:6|function", "inference, high: Issue971Tests, V028 'function' at 3d",
    "= 3d", "function|7:6|function", "function|7:6|function", "-", "K14 control: the alias is the Arguments binding")
add("3e-15-global-eval-alias", "DECISIVE", "AB1 (K1 later lexical; 3b-17's kin, 126a)",
    "A Script block function withheld by a later let, then a global direct eval declares it.",
    '{ { function q() { return 1; } } let q; }\n'
    'var t1 = typeof q;\n'
    'eval("{ function q() { return 2; } }");\n'
    'var t2; try { t2 = typeof q + ":" + q(); } catch (e) { t2 = e.name; }\n'
    'print("{N} => " + t1 + ":" + t2);\n',
    "undefined:function:2", "undefined:TypeError",
    "inference, medium: the bridge admits q, VisitProgram L285-300 makes the compile-time global binding, and 3b-17's mechanism (126a) reads it",
    "undefined:function:2 (inference, medium: 3b-17 RECORDED function:2 at $REF)", "undefined:function:2", "undefined:function:2", "-",
    "VisitProgram reads the model's Script aliases (no binding for q)")
add("3e-16-arrow-var-param", "DECISIVE", "R-3d-1 (= R-3c-1), 137a",
    "An arrow's body var or function of a parameter's name, single environment.",
    'var h = (a) => { var a; return a; };\n'
    'var k = ({ a }) => { var a; return a; };\n'
    'var m = (a) => { function a() {} return typeof a; };\n'
    'var n = (a) => { var a = a + 1; return a; };\n'
    'print("{N} => " + h(5) + ":" + k({ a: 6 }) + ":" + m(1) + ":" + n(7));\n',
    "5:6:function:8", "undefined:undefined:function:NaN",
    "RECORDED in part: 3d-01 'undefined:undefined:function' at o3d (c3d-diag-2); the fourth by the same fresh binding (inference, high)",
    "= 3d", "5:6:function:8", "= 3d", "-", "Q-155-107 option 1: ModelFacts' screen for every single-environment function")
add("3e-17-mapped-first-in-strict-arrow", "DIAG", "FF3 (ArgumentsMapped)",
    "A sloppy function whose first arguments reference sits in a strict arrow: mapped by the owner's facts.",
    'function p(a) { var g = () => { "use strict"; return arguments; }; var o = g(); a = 9; return String(o[0]); }\n'
    'print("{N} => " + p(1));\n',
    "9", "1", "inference, medium: MaterializeArgumentsBinding tests the compiling arrow's IsStrictMode (VisitIdentifier L626)",
    "= 3d", "9", "= 3d", "-", "Q-155-108 option 1: ArgumentsMapped (the owner's facts) decides; no gated input holds the shape")
add("3e-18-write-only-and-copy-out-arguments", "DECISIVE", "FF3 (MentionsArguments)",
    "A write-only arguments and a copy-out-only arguments over parameters that may now be scalar.",
    'function w(a) { arguments = 5; return a + ":" + typeof globalThis.arguments; }\n'
    'function x(a) { { function arguments() {} } return a + typeof a; }\n'
    'print("{N} => " + w(1) + "|" + x(1));\n',
    "1:undefined|1number", "1:undefined|1number", "inference, high: MentionsArguments (any spelling) refuses scalar parameters",
    "= 3d", "1:undefined|1number", "1:undefined|1number", "-",
    "neither needs the object: parameters may be scalar and the object is built unmapped (no cell read); guards the mapped-over-scalar hazard")
add("3e-19-optional-and-strict-eval", "EXPECT", "FF5 (scalar gate)",
    "eval?.() is indirect (no local), a strict direct eval reads a local.",
    'function f() { var v = "l"; return eval?.("typeof v"); }\n'
    'function g() { "use strict"; var v = "s"; return eval("v"); }\n'
    'print("{N} => " + f() + "|" + g());\n',
    "undefined|s", "undefined|s", "inference, high: key-optional-is-indirect, key-in-strict-function RECORDED at 3d",
    "= 3d", "undefined|s", "undefined|s", "-", "eval?.() no longer refuses scalar locals (unobservable); strict eval still refuses")
add("3e-20-script-block-function-arguments", "EXPECT", "CI-12, AB1",
    "A Script-level block function named arguments: the Script alias, read at top level and in an arrow.",
    '{ function arguments() { return "fa"; } }\n'
    'var r = (() => typeof arguments)();\n'
    'print("{N} => " + typeof arguments + "|" + r + "|" + arguments());\n',
    "function|function|fa", "function|function|fa",
    "inference, medium: both lists hold arguments at a Script (CI-12); the program binding is found by MaterializeArgumentsBinding's own-variable test and by the arrow's static lookup",
    "= 3d", "function|function|fa", "function|function|fa", "-", "CI-12: arguments enters the Script's list from the model as from the bridge")
add("3e-21-top-read-then-arrow-eval", "DIAG", "FF3 (R-3a-8, CI-10)",
    "A top-level read, then a program-scope arrow whose eval declares var arguments.",
    'var t = typeof arguments;\n'
    'var r = (() => { eval("var arguments = 1"); return typeof arguments; })();\n'
    'print("{N} => " + t + "|" + r);\n',
    "undefined|number", "object|object",
    "inference, medium: CI-10 (R-3a-8 case (ii)): the arrow's static lookup finds the root object the earlier top-level read materialised",
    "= 3d", "undefined|number", "= 3d", "-", "Q-155-108 option 1: no program-root object, so the arrow's read takes the run-time lookup (R-3a-3, R-3a-8 close)")
add("3e-22-later-lexical-read", "DIAG", "AB1 (K1 a later lexical declaration)",
    "A later let in an enclosing block withholds the alias; read directly at function level.",
    'function f() { { { function g() {} } let g; } try { return String(g); } catch (e) { return e.name; } }\n'
    'print("{N} => " + f());\n',
    "ReferenceError", "undefined", "inference, high: the bridge's function entry binding (VisitBlock L64-81) reads undefined",
    "= 3d", "ReferenceError", "ReferenceError", "-", "the entry list from AnnexBAlias (inevitable when VisitBlock reads the model); no gated input holds it")
add("3e-23-if-clause-parenthesised-function", "DIAG", "AB1 (IsIfClauseFunction), R-3e-7",
    "A parenthesised function expression as an if clause is no declaration.",
    'var r; try { if (true) (function f6() {}); r = typeof f6; } catch (e) { r = e.name; }\n'
    'print("{N} => " + r);\n',
    "undefined", "open", "open (inference: VisitIfStatement's shape test takes it as a declaration: a leaked binding or a compile-time NullReference)",
    "= 3d", "undefined", "= 3d", "-", "Q-155-108 option 1: VisitIfStatement's four clause tests also require the model's IsIfClauseFunction, so the clause is an expression statement (R-3e-7 closed); under option 2 unchanged")

add("3e-24-arrow-var-arguments-block-fn", "DECISIVE", "AB1 (`arguments` in an arrow's entry list), 3a-39's kin",
    "An arrow in a function: a body var arguments and a block function arguments; the arrow's own binding, not the outer object.",
    'function g(a) { var h = () => { var r = typeof arguments; var arguments; { function arguments() {} } return r + "|" + typeof arguments; };\n'
    '  return h() + "|" + typeof arguments + "|" + a; }\n'
    'print("{N} => " + g(1));\n',
    "undefined|function|object|1", "undefined|function|object|1",
    "inference, high: 3a-39-arrow-var-arguments RECORDED 'undefined|function' at 3d and $REF (the bridge lists arguments for arrows, BridgeScopes L201-206; VisitBlock's Annex B loop makes the arrow body's binding)",
    "= 3d", "= 3d", "= 3d", "-", "arguments enters an arrow's entry list where the model's alias is an existing var of the arrow's own variable scope (VarOrFunction), as the bridge lists it; without it the outer object would be written (away)")
add("3e-25-nonsimple-arrow-var-arguments-block-fn", "DIAG", "AB1, R-3c-7 (L843-848), 137a",
    "The same in an arrow with parameter expressions: the copy-out sets the arrow's own var.",
    'function g() { var h = (a = 1) => { var arguments; { function arguments() {} } return typeof arguments; };\n'
    '  return h() + "|" + typeof arguments; }\n'
    'print("{N} => " + g());\n',
    "function|object", "undefined|object",
    "inference, medium: FastCompiler.cs L843-848 return before the copy-out for a non-simple arrow's arguments",
    "= 3d", "function|object", "= 3d", "-", "Q-155-107 option 1: L843-848 deleted; the arrow's list holds arguments (VarOrFunction), so the copy-out finds the arrow body's binding")
add("3e-26-class-field-eval-reads-local", "DECISIVE", "FF5 (scalar gate: a field initialiser)",
    "A direct eval in a class field initialiser reads the enclosing function's local.",
    'function f() { var x = "fi"; class C { y = eval("x"); } return new C().y; }\n'
    'var r; try { r = f(); } catch (e) { r = e.name; }\n'
    'print("{N} => " + r);\n',
    "fi", "ReferenceError",
    "inference, medium: the scans stop at classes (VisitIdentifier L268-269) and the hazard detector reads a field's value as a plain expression, so x is a scalar local (key-in-heritage's mechanism)",
    "= 3d", "fi", "= 3d", "-", "Q-155-108 option 1: DirectEvalOrWithWithin counts a nested class's field initialisers (SemanticModel L1468-1471)")
add("3e-27-heritage-arguments-mapped", "DIAG", "FF3 (ArgumentsMapped; forced strictness)",
    "A sloppy function's first arguments reference sits in a class heritage, compiled under forced strictness.",
    'function f(a) { class C extends (arguments[0] = 9, Object) {} return a; }\n'
    'print("{N} => " + f(1));\n',
    "9", "1",
    "inference, medium: CreateClass L283-297 sets IsStrictMode around the heritage and L626 tests it, so the object is built unmapped",
    "= 3d", "9", "= 3d", "-", "Q-155-108 option 1: L626 reads the owner's ArgumentsMapped")
add("3e-28-arguments-null-eval", "EXPECT", "FF3 (Arguments null; eager rule)",
    "Without parameter expressions a top-level function or let named arguments leaves no arguments object; a direct eval reads the body binding.",
    'function f() { function arguments() { return 1; } return eval("typeof arguments"); }\n'
    'function g() { let arguments = 7; return eval("arguments"); }\n'
    'print("{N} => " + f() + "|" + g());\n',
    "function|7", "function|7",
    "inference, high: the extra root object o3d makes (CreateFunction L437-440) is shadowed by the body binding, which eval capture sees first",
    "= 3d", "= 3d", "= 3d", "-", "Arguments null: no eager binding; eval capture resolves the body binding (GetVisibleVariables)")
add("3e-29-script-var-arguments-arrow-eval", "DIAG", "FF3 (R-3a-5; the ArgumentsChain program-root guard), CI-12",
    "A Script var arguments and a program-level arrow whose direct eval declares and assigns arguments.",
    'var arguments = "top";\n'
    'var h = () => { eval("var arguments = \'e\'"); return arguments; };\n'
    'var k = () => { eval("arguments = \'set\'"); return arguments; };\n'
    'var r1; try { r1 = h(); } catch (e) { r1 = e.name; }\n'
    'var r2 = arguments;\n'
    'var r3; try { r3 = k(); } catch (e) { r3 = e.name; }\n'
    'print("{N} => " + r1 + "|" + r2 + "|" + r3 + "|" + arguments);\n',
    "e|top|set|set", "open",
    "open: the ArgumentsChain guard (Resolutions L605-612) ends the chain at the program root; the base branch's arrow path then reads by a run-time lookup (VisitIdentifier L503-520) [inference, low]",
    "= 3d", "e|top|set|set", "= 3d", "-", "Q-155-108 option 1: the guard is deleted with the root's materialised object, so the arrow's eval-shadow chain forwards to the Script var")

def main():
    os.makedirs(OUT, exist_ok=True)
    names = []
    for (n, kind, rows, what, body, nodex, o3d, basis, ref, rec, keep, ed, mech) in S:
        text = HDR.format(rows=rows, what=what) + body.replace("{N}", n)
        with open(os.path.join(OUT, n + ".js"), "w", encoding="utf-8", newline="\n") as f:
            f.write(text)
        names.append(n)
    def resolve(v, o3d):
        return o3d if v == "= 3d" else v
    with open(os.path.join(OUT, "expected.tsv"), "w", encoding="utf-8", newline="\n") as f:
        f.write("# devcheck form: <name>\t<class>\t<predicted 3e answer under the recommended answers (Q-155-107 and Q-155-108 option 1)>\n")
        for (n, kind, rows, what, body, nodex, o3d, basis, ref, rec, keep, ed, mech) in S:
            f.write("%s\t%s\t%s\n" % (n, kind, resolve(rec, o3d)))
    cols = ["name", "kind", "rows", "node v22 expected", "predicted o3d (3d)", "o3d basis", "predicted $REF",
            "predicted 3e (recommended)", "predicted 3e (keep options)", "3e vs 3d (recommended)", "3e vs $REF (recommended)",
            "3e vs node (recommended)", "edition note", "mechanism"]
    with open(os.path.join(OUT, "expected-rows.tsv"), "w", encoding="utf-8", newline="\n") as f:
        f.write("\t".join(cols) + "\n")
        for (n, kind, rows, what, body, nodex, o3d, basis, ref, rec, keep, ed, mech) in S:
            r3e = resolve(rec, o3d)
            refv = o3d if ref == "= 3d" else ref.split(" (")[0]
            vs3d = "open" if o3d == "open" else ("unchanged" if r3e == o3d else ("toward" if r3e == nodex else "moved"))
            vsref = "open" if refv == "open" else ("unchanged" if r3e == refv else ("toward" if r3e == nodex else "moved"))
            vsnode = "equal" if r3e == nodex else "differs"
            f.write("\t".join([n, kind, rows, nodex, o3d, basis, ref, r3e, resolve(keep, o3d), vs3d, vsref, vsnode, ed, mech]) + "\n")
    with open(os.path.join(OUT, "MANIFEST.sha256"), "w", encoding="utf-8", newline="\n") as f:
        for n in names:
            p = os.path.join(OUT, n + ".js")
            f.write("%s  %s\n" % (hashlib.sha256(open(p, "rb").read()).hexdigest(), n + ".js"))
    if len(sys.argv) > 1:
        got = {}
        for line in open(sys.argv[1], encoding="utf-8"):
            k, _, v = line.rstrip("\n").partition("\t")
            got[k] = v
        bad = 0
        for (n, kind, rows, what, body, nodex, *rest) in S:
            want = "%s => %s" % (n, nodex)
            if got.get(n) != want:
                bad += 1
                print("NODE DIFFERS %s: got %r want %r" % (n, got.get(n), want))
        print("rows %d, node differs %d" % (len(S), bad))
        sys.exit(1 if bad else 0)
    print("rows %d written" % len(S))

main()
