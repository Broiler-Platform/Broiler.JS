# RB-17 (SJL-15.5 B-1 redo), designer, paper only: writes the DRAFT snippets of commit 3d (rb17/snippets-3d/), each a
# Script printing one line "<name> => <value>" (devcheck-v13.py's form, as rb14/work/design/gen_snippets3c.py), with
# expected.tsv (devcheck-v13.py's form: the predicted 3d answer, which design-3d predicts equal to 3c's), expected-rows.tsv
# (the full table) and MANIFEST.sha256 (the .js files). Sources 3d-01..3d-24 are the RB-17 tests reader's drafts
# (rb17/work/read-tests-and-moves/cand3d, MANIFEST c921cdd9), renamed, with this header; 3d-25..3d-29 are the designer's.
# The node v22 column is filled from node-answers.tsv (run-node.js over the written files); a snippet whose node answer
# differs from the "node expected" column written here stops the generator (exit 3).
# These are DRAFTS: no file is written into s155/b1/inputs, s155/b1probes or v13; running them (a diag run) or adding
# them to step d is the owner's (design-3d.md 7, the drafted question on the drafts; 89a, 94a, 128a/135a's form).
# Revision 2 (RB-17 fixer, 2026-12-16): adds 3d-30 (a function rebuilt by AstReduce in a const for-head's test, the
# model-soundness lens's draft; design-3d.md 3.1.5, R-3d-8) and 3d-31 (the for-loop pass's copy-back and nested-body
# paths and a static block's nested block); adds the column '$REF basis' after 'predicted $REF' (predictions lens:
# no predicted $REF cell is a run; each names its basis), and tags 3d-05's and 3d-25's $REF labels [inference].
# Run: python3 -I -B gen_snippets3d.py <out-dir> [<node-answers.tsv>]
import hashlib
import os
import sys

HEAD = ('// SJL-15.5 B-1 redo, commit 3d snippet {name} [S], written 2026-12-16 at RB-17 (paper), a DRAFT:\n'
        '// not in s155/b1/inputs; a diag run or a v13 list change only by an owner answer (design-3d.md 7).\n')

# name, kind, rows, what it pins, source,
# predicted 3c, 3c basis, predicted $REF, node expected, edition note,
# 3d vs 3c under option 1 (keep R-3c-1), 3d vs 3c under option 2 (correct R-3c-1), 3d (option 1) vs $REF, mechanism at 3d
S = [
    ('3d-01-arrow-var-param-single-env', 'DIAG', 'DE2, R-3c-1',
     'an arrow without parameter expressions whose body declares a var or a function of a parameter name (R-3c-1)',
     'var h = (a) => { var a; return a; };\n'
     'var k = ({ a }) => { var a; return a; };\n'
     'var m = (a) => { function a() {} return typeof a; };\n'
     'print("3d-01-arrow-var-param-single-env => " + h(5) + ":" + k({ a: 6 }) + ":" + m(1));\n',
     'undefined:undefined:function', 'RECORDED for the first two (c3c-diag-1, 3c-19 undefined:undefined); the third by code: the bridge screens no arrow, VisitBlock makes a fresh body binding the function declaration initialises (inference, high)',
     'undefined:undefined:function', '5:6:function', 'node = edition (FDI step 27: one environment, the var is the parameter binding)',
     'unchanged (a kept wrong answer, 105a)', 'toward (5:6:function)', 'unchanged',
     'the parameter-name screen (3.1.4): option 1 screens non-arrow functions only, as the bridge; option 2 screens every single-environment function'),
    ('3d-02-function-var-param-single-env', 'EXPECT', 'DE2, R-3c-8(a)',
     'a non-arrow function without parameter expressions: the body var is the parameter binding (no own binding)',
     'function f(a) { var a; return a; }\n'
     'function g({ a }) { var a; return a; }\n'
     'function r(...a) { var a; return a.length; }\n'
     'var o = { m([a]) { var a; return a; }, set s(v) { var v; this.w = v; } };\n'
     'o.s = 8;\n'
     'class C { constructor({ p }) { var p; this.p = p; } }\n'
     'print("3d-02-function-var-param-single-env => " + [f(1), g({ a: 2 }), r(1, 2, 3), o.m([4]), o.w, new C({ p: 9 }).p].join(","));\n',
     '1,2,3,4,8,9', 'RECORDED by analogy: B-1 probes ff2-destructured-shadow-var 4, ff2-method-destructured 2, ff2-rest-shadow-var 3, ff2-setter-destructured 8, ff2-class-ctor-destructured 3 MATCH at 3c (b1/c3c-g/d/probes-b1.txt); vector ff4/0004 3',
     '1,2,3,4,8,9', '1,2,3,4,8,9', 'node = edition',
     'unchanged', 'unchanged', 'unchanged',
     'the non-arrow screen (H2) kept on the model list: the name is not in the body list, so no fresh binding'),
    ('3d-03-function-decl-param-single-env', 'EXPECT', 'DE2, R-3c-8(a)',
     'a top-level function declaration of a parameter name initialises the parameter binding itself',
     'function f(a) { var before = typeof a; function a() {} return before + "," + typeof a; }\n'
     'function g([a]) { function a() {} return typeof a; }\n'
     'print("3d-03-function-decl-param-single-env => " + f(1) + "," + g([1]));\n',
     'function,function,function', 'RECORDED by analogy: probe ff2-destructured-shadow-function "function" MATCH at 3c',
     'function,function,function', 'function,function,function', 'node = edition',
     'unchanged', 'unchanged', 'unchanged', 'H2 kept (as 3d-02)'),
    ('3d-04-mapped-arguments-var-param', 'EXPECT', 'DE2, R-3c-8(a)',
     'the body var is the mapped parameter binding (sloppy, simple list); no gated input covers it',
     'function f(a) { var a; arguments[0] = 9; return a; }\n'
     'function g(a) { var a = 3; return arguments[0]; }\n'
     'print("3d-04-mapped-arguments-var-param => " + f(1) + "," + g(1));\n',
     '9,3', 'inference, medium: H2 drops the var, so a resolves to the parameter, whose cell the mapped arguments object aliases',
     '9,3', '9,3', 'node = edition', 'unchanged', 'unchanged', 'unchanged', 'H2 kept'),
    ('3d-05-separate-env-controls', 'EXPECT', 'DE2, FF4, R-3c-8(b)',
     'functions and an arrow with parameter expressions keep 3c composition (the V010 family)',
     'function f(a, b = () => a) { var a = 2; return a + "," + b(); }\n'
     'function g(a, h = () => a) { function a() {} return typeof a + "," + h(); }\n'
     'var k = (a, b = () => a) => { var a = 2; return a + "," + b(); };\n'
     'print("3d-05-separate-env-controls => " + f(1) + "|" + g(1) + "|" + k(1));\n',
     '2,1|function,1|2,1', 'RECORDED by analogy: V010-FF4 "2,1" (b1/c3c-g/d), 3c-10 function,number and 3c-22 2,1 equal node at c3c-diag-1',
     '2,2|function,function|2,1', '2,1|function,1|2,1', 'node = edition',
     'unchanged', 'unchanged', 'toward [inference] (moved at 3c, not at 3d)',
     'the 3c skip stays first in the hoisting loop; the composition read from the shared index'),
    ('3d-06-global-creation-order', 'DIAG', 'DE2',
     'the order the Script creates its global var and function bindings in (source order of the list)',
     'var td06b; function td06a() {} var td06c; let td06d = 1;\n'
     'print("3d-06-global-creation-order => " + Object.keys(globalThis).filter(function (k) { return /^td06/.test(k); }).join(","));\n',
     'td06b,td06a,td06c', 'inference, medium: VisitProgram creates globals in the list order, which is source order (Merge by offset)',
     'td06b,td06a,td06c', 'td06b,td06a,td06c', 'edition: td06a,td06b,td06c (GlobalDeclarationInstantiation creates functions first); node is not the edition here',
     'unchanged', 'unchanged', 'unchanged', 'the projection keeps the source order (H3 first occurrence)'),
    ('3d-07-duplicate-functions-last-wins', 'EXPECT', 'DE2',
     'duplicate var and function names: the last function declaration initialises; one binding per name',
     'var t1 = typeof td07f;\n'
     'function td07f() { return 1; }\n'
     'function td07f() { return 2; }\n'
     'var td07v = td07g; var td07g = 0; function td07g() {}\n'
     'function inner() { var s = typeof q; function q() { return "a"; } var q; function q() { return "b"; } return s + ":" + q(); }\n'
     'print("3d-07-duplicate-functions-last-wins => " + t1 + "," + td07f() + "," + typeof td07v + "," + typeof td07g + "," + inner());\n',
     'function,2,function,number,function:b', 'inference, medium: the list holds each name once (bridge H3); every declaration PostInits the one binding in order',
     'function,2,function,number,function:b', 'function,2,function,number,function:b', 'node = edition',
     'unchanged', 'unchanged', 'unchanged', 'H3 (deduplication) re-applied: without it CreateVariable runs twice per name'),
    ('3d-08-block-duplicate-functions', 'EXPECT', 'DE1',
     'a sloppy block declaring one function twice (B.3.2): the last initialises the block binding',
     'var r;\n'
     '{ function bd() { return 1; } function bd() { return 2; } r = bd(); }\n'
     'print("3d-08-block-duplicate-functions => " + r + "," + bd());\n',
     '2,2', 'inference, medium (no gated row read)', '2,2', '2,2', 'node = edition', 'unchanged', 'unchanged', 'unchanged',
     'H3 on a Block scope list (two lexical entries of one name)'),
    ('3d-09-tdz-block-switch-class', 'EXPECT', 'DE1',
     'let, const and class in a block or case block are uninitialised until their declaration',
     'var out = [];\n'
     '{ try { x; } catch (e) { out.push(e.name); } let x = 1; out.push(x); }\n'
     'switch (1) { case 0: let y = 1; case 1: try { y; } catch (e) { out.push(e.name); } }\n'
     '{ try { new K(); } catch (e) { out.push(e.name); } class K {} }\n'
     '{ let read = function () { return z; }; try { read(); } catch (e) { out.push(e.name); } const z = 7; out.push(read()); }\n'
     'print("3d-09-tdz-block-switch-class => " + out.join(","));\n',
     'ReferenceError,1,ReferenceError,ReferenceError,ReferenceError,7', 'inference, medium: the lexical flag comes from the AST collectors, which 3d keeps (3.1.6)',
     'ReferenceError,1,ReferenceError,ReferenceError,ReferenceError,7', 'ReferenceError,1,ReferenceError,ReferenceError,ReferenceError,7', 'node = edition',
     'unchanged', 'unchanged', 'unchanged', 'list from the Block/Switch scope; isLexical still from CollectTopLevelLexicalBindings/CollectSwitchLexicalBindings'),
    ('3d-10-block-shadowing-closures', 'EXPECT', 'DE1, SC1',
     'a block lexical shadows the outer one; closures keep their own block scope',
     'let x = "o"; var f;\n'
     '{ let x = "i"; f = function () { return x; }; }\n'
     'var g; { const x = "c"; { let x = "n"; g = () => x; } }\n'
     'print("3d-10-block-shadowing-closures => " + x + "," + f() + "," + g());\n',
     'o,i,n', 'inference, high (the block push and the list are the same objects)', 'o,i,n', 'o,i,n', 'node = edition',
     'unchanged', 'unchanged', 'unchanged', 'Block scope lists keyed by the block offset'),
    ('3d-11-switch-scope', 'EXPECT', 'DE1',
     'one scope for the whole case block; a case function is var-like for Annex B in sloppy code',
     'var r = [];\n'
     'switch (2) { case 1: let a = 1; case 2: function sf() { return typeof a; } r.push(typeof sf); }\n'
     'var after = typeof sf;\n'
     'try { r.push(sf()); } catch (e) { r.push(e.name); }\n'
     'print("3d-11-switch-scope => " + r.join(",") + "," + after);\n',
     'function,ReferenceError,function', 'inference, medium', 'function,ReferenceError,function', 'function,ReferenceError,function', 'node = edition',
     'unchanged', 'unchanged', 'unchanged', 'Switch scope list keyed by the switch offset'),
    ('3d-12-catch-scopes', 'EXPECT', 'SC1, SC2',
     'the catch parameter scope; a B.3.5 var of the parameter name; a pattern parameter',
     'var r = [];\n'
     'function f() { try { throw 1; } catch (e) { var e = 2; r.push(e); } return typeof e; }\n'
     'r.push(f());\n'
     'try { throw { m: 3 }; } catch ({ m }) { r.push(m); }\n'
     'var e = "outer"; try { throw "in"; } catch (e) { r.push(e); } r.push(e);\n'
     'try { throw 4; } catch (q) { (function () { r.push(q); })(); }\n'
     'print("3d-12-catch-scopes => " + r.join(","));\n',
     '2,undefined,3,in,outer,4', 'RECORDED in part: vector eg0006/0001 (B.3.5) 2 at 3c; the rest inference, medium',
     '2,undefined,3,in,outer,4', '2,undefined,3,in,outer,4', 'node = edition', 'unchanged', 'unchanged', 'unchanged',
     'no Catch-scope list is read (the bridge gives none); the catch block list from its Block scope'),
    ('3d-13-for-let-per-iteration', 'EXPECT', 'DE1, SC1',
     "the for-loop pass's per-iteration block: head bindings, a spliced body's function (Issue721), for-in and for-of",
     'var fs = [];\n'
     'for (let i = 0; i < 3; i++) fs.push(() => i);\n'
     'var gs = [];\n'
     'for (let j = 0; j < 2; j++) { function q() { return j; } gs.push(q); }\n'
     'var hs = [];\n'
     'for (const k of ["a", "b"]) { let m = k + k; hs.push(() => m); }\n'
     'for (let p in { u: 1, v: 2 }) hs.push(() => p);\n'
     'print("3d-13-for-let-per-iteration => " + fs.map((f) => f()).join("") + "," + gs.map((g) => g()).join("") + "," + hs.map((h) => h()).join(""));\n',
     '012,01,aabbuv', 'inference, high: Issue721Tests and Issue944ForLetPerIterationCopyTests pass at 3c (b1/c3c-g/c-35c)',
     '012,01,aabbuv', '012,01,aabbuv', 'node = edition', 'unchanged', 'unchanged', 'unchanged',
     'the per-iteration record (3.1.5): loop names, then the spliced body Block scope list, CombineHoisting'),
    ('3d-14-class-scopes', 'EXPECT', 'SC2',
     'the class inner name is immutable and local; the outer binding is mutable; a block class is local',
     'var r = [];\n'
     'class K { static m() { try { K = 1; } catch (e) { return e.name; } } }\n'
     'r.push(K.m());\n'
     'var E = class Inner { static n() { return typeof Inner; } };\n'
     'r.push(E.n(), typeof Inner);\n'
     '{ class B {} }\n'
     'r.push(typeof B);\n'
     'class K2 {} K2 = 5; r.push(typeof K2);\n'
     'print("3d-14-class-scopes => " + r.join(","));\n',
     'TypeError,function,undefined,undefined,number', 'inference, medium', 'TypeError,function,undefined,undefined,number',
     'TypeError,function,undefined,undefined,number', 'node = edition', 'unchanged', 'unchanged', 'unchanged',
     'class names from the Script and Block lists; ClassBody kind already read (PN1), not taken again'),
    ('3d-15-named-function-expression', 'EXPECT', 'SC1',
     "a named function expression's own name scope (immutable; a sloppy write is ignored, a strict one throws)",
     'var f = function z() { z = 1; return typeof z; };\n'
     'var g = function z2() { "use strict"; try { z2 = 1; } catch (e) { return e.name; } };\n'
     'var h = function z3() { var z3 = 4; return z3; };\n'
     'print("3d-15-named-function-expression => " + f() + "," + g() + "," + h() + "," + typeof z);\n',
     'function,TypeError,4,undefined', 'inference, medium (CreateFunction binds the name by AddExternalVariable, not from a list)',
     'function,TypeError,4,undefined', 'function,TypeError,4,undefined', 'node = edition', 'unchanged', 'unchanged', 'unchanged',
     'FunctionName scope not read at 3d (R-3d-3); the body list from the Function scope'),
    ('3d-16-static-block-var', 'EXPECT', 'DE2, SC1',
     "a var in a class static block is the block's own",
     'var outer = "o";\n'
     'class S { static { var outer = "i"; var td16 = 1; } }\n'
     'print("3d-16-static-block-var => " + outer + "," + ("td16" in globalThis) + "," + typeof td16);\n',
     'o,false,undefined', 'inference, medium', 'o,false,undefined', 'o,false,undefined', 'node = edition', 'unchanged', 'unchanged', 'unchanged',
     'the StaticBlock scope list, keyed by the static block function offset'),
    ('3d-17-global-bindings-kinds', 'EXPECT', 'DE2',
     'var and function become non-configurable global properties; let and class do not; an eval var is deletable',
     'var td17v = 1; function td17f() {} let td17l = 1; class td17c {}\n'
     'var d = Object.getOwnPropertyDescriptor(globalThis, "td17v");\n'
     'eval("var td17e = 1");\n'
     'print("3d-17-global-bindings-kinds => " + ("td17v" in globalThis) + "," + ("td17f" in globalThis) + "," + ("td17l" in globalThis) + "," + ("td17c" in globalThis) + "," + d.configurable + "," + delete td17e + "," + typeof td17e);\n',
     'true,true,false,false,false,true,undefined', 'inference, medium', 'true,true,false,false,false,true,undefined',
     'true,true,false,false,false,true,undefined', 'node = edition', 'unchanged', 'unchanged', 'unchanged',
     'the Script list; the eval program list (programIsEvalCode, SC2)'),
    ('3d-18-eval-var-into-function', 'EXPECT', 'SC2, DE2',
     "a direct eval's var lands in the calling function's var scope; a strict eval's var stays in the eval",
     'function f() { { let z = 2; eval("var w = z"); } return w; }\n'
     'function g() { eval("function ef() { return 3; }"); return ef(); }\n'
     'function h() { "use strict"; eval("var sv = 1"); return typeof sv; }\n'
     'print("3d-18-eval-var-into-function => " + f() + "," + g() + "," + h());\n',
     '2,3,undefined', 'inference, medium', '2,3,undefined', '2,3,undefined', 'node = edition', 'unchanged', 'unchanged', 'unchanged',
     'the eval program list; the eval scope tests read programIsEvalCode (SC2, 3.4)'),
    ('3d-19-if-clause-and-labelled-functions', 'EXPECT', 'DE1',
     'a function as a whole if clause (implicit block) and a labelled function, sloppy',
     'var r = [];\n'
     'if (true) function ic() { return 1; }\n'
     'r.push(ic());\n'
     'if (false) ; else function ie() { return 2; }\n'
     'r.push(ie());\n'
     'lbl: function lf() { return 3; }\n'
     'r.push(lf());\n'
     'print("3d-19-if-clause-and-labelled-functions => " + r.join(","));\n',
     '1,2,3', 'RECORDED by analogy: vector eg0005 (if clause) and eg0003 (labelled) match at 3c', '1,2,3', '1,2,3', 'node = edition',
     'unchanged', 'unchanged', 'unchanged', 'the if-clause Block scope is read only where the bridge made a block (3d-27)'),
    ('3d-20-block-function-arguments', 'DIAG', 'DE1, AB1 (3e)',
     'a block function named arguments (a kept wrong answer: V028-AB1, ab1/0005, test262 block-decl-func-skip-arguments)',
     'function f() { { function arguments() {} } return typeof arguments; }\n'
     'function g() { var before = typeof arguments; { function arguments() {} } return before; }\n'
     'print("3d-20-block-function-arguments => " + f() + "," + g());\n',
     'function,object', 'RECORDED by analogy: e-annexb-neg block-decl-func-skip-arguments fails at $REF and 3c with "function arguments() {}"',
     'function,object', 'function,object', 'edition: object,object (B.3.3 skips a function named arguments); node is not the edition here',
     'unchanged (kept wrong)', 'unchanged (kept wrong)', 'unchanged', 'AnnexBFunctionNames path, not the list (AB1, 3e)'),
    ('3d-21-hoisting-order-in-body', 'EXPECT', 'DE1, DE2',
     'functions are initialised before the body runs, a nested block function at block entry',
     'function f() { var r = [typeof a, typeof b]; function a() {} { r.push(typeof c); function c() {} } var b = 1; return r.join(""); }\n'
     'print("3d-21-hoisting-order-in-body => " + f());\n',
     'functionundefinedfunction', 'inference, medium', 'functionundefinedfunction', 'functionundefinedfunction', 'node = edition',
     'unchanged', 'unchanged', 'unchanged', 'Function scope list, then Block scope list'),
    ('3d-22-function-lexical-collisions', 'EXPECT', 'DE1',
     'a closure made before a body let reads it after its initialisation; a block let does not touch the parameter',
     'function f() { var g = () => v; let v = 5; return g(); }\n'
     'function h(p) { { let p = 2; } return p; }\n'
     'print("3d-22-function-lexical-collisions => " + f() + "," + h(1));\n',
     '5,1', 'inference, high', '5,1', '5,1', 'node = edition', 'unchanged', 'unchanged', 'unchanged', 'Function and Block lists'),
    ('3d-23-dynamic-function-var-param', 'DIAG', 'DE2, R-3c-8(a)',
     "a Function constructor body var or function of a parameter's name (FastCompiler L308-321's host filter); no gated input covers it",
     'var f = Function("a", "var a; return a;");\n'
     'var g = Function("a", "function a() {} return typeof a;");\n'
     'var h = Function("a = 1", "var a; return a;");\n'
     'var k = Function("a", "b", "var b = a + 1; return b;");\n'
     'print("3d-23-dynamic-function-var-param => " + [f(5), g(1), h(), k(1, 9)].join(","));\n',
     '5,function,1,2', 'open: the host filter path is not traced to its runtime answer (diag 0)', '5,function,1,2', '5,function,1,2', 'node = edition',
     'unchanged', 'unchanged', 'unchanged', 'the host-argument filter kept on the compiler program list (3.1.3)'),
    ('3d-24-eval-declares-arguments', 'DIAG', 'DE2, RS2',
     "an eval program declaring arguments in a sloppy function (EvalArgumentsWriteScan's list test)",
     'function f() { eval("var arguments = 1"); return arguments; }\n'
     'function g() { eval("function arguments() { return 2; }"); return typeof arguments; }\n'
     'print("3d-24-eval-declares-arguments => " + f() + "," + g());\n',
     '1,function', 'open (diag 0)', '1,function', '1,function', 'node = edition', 'unchanged', 'unchanged', 'unchanged',
     "EvalArgumentsWriteScan.Finds reads the compiler's program list (before the host filter, as today)"),
    ('3d-25-generator-separate-seed', 'DIAG', 'FF4 (R-3c-2, carried record)',
     "R-3c-2's traced input: a generator's separate binding is seeded at the first next(), not at the call",
     'var leak; function* g(a = 1, b = (leak = () => { a = 9; })) { var a; yield a; }\n'
     'var it = g(); leak(); var first = it.next().value;\n'
     'var leak2; function* g2(a = 1, b = (leak2 = () => { a = 9; })) { var a; yield a; yield a; }\n'
     'var it2 = g2(); var x1 = it2.next().value; leak2(); var x2 = it2.next().value;\n'
     'print("3d-25-generator-separate-seed => " + first + "|" + x1 + "," + x2);\n',
     '9|1,1', "the RB-15 reviewer's code reading (rb15-wf-output.md L66-68: 3c 9 and 1,1), not run",
     '9|1,9', '1|1,1', 'node = edition (FDI step 28: the var is seeded at the call)',
     'unchanged (R-3c-2 open)', 'unchanged (R-3c-2 open)', 'unchanged since 3c [inference] (the second part moved at 3c, toward, by the R3 reading)',
     '3d leaves the generator hand-over as 3c made it'),
    ('3d-26-escaped-declaration-names', 'EXPECT', 'DE1, DE2',
     "declared names written with escapes: the list holds the cooked name where the source does not spell it (the bridge's NameSpan rule)",
     'var \\u0061b = 1;\n'
     'function f() { var c\\u0064 = 2; return cd; }\n'
     'var r; { let \\u0065e = 3; r = ee; }\n'
     'function \\u0067h() { return 4; }\n'
     'print("3d-26-escaped-declaration-names => " + [ab, f(), r, gh()].join(","));\n',
     '1,2,3,4', 'inference, medium: the cooked name keys the binding at R3 already (NameSpan)', '1,2,3,4', '1,2,3,4', 'node = edition',
     'unchanged', 'unchanged', 'unchanged', 'the name rule of 3.1.2 (source span where the source spells the name, else the cooked name)'),
    ('3d-27-if-clause-function-named-as-parameter', 'EXPECT', 'DE1',
     "the bridge's synthetic if-clause block (a function whose name shadows a parameter): the block's list from the model's implicit Block scope",
     'function f(g) { if (true) function g() { return 2; } return typeof g; }\n'
     'function h(g) { var r = 0; if (true) function g() { return 3; } return r + "," + typeof g; }\n'
     'print("3d-27-if-clause-function-named-as-parameter => " + f(1) + "," + h(1));\n',
     'number,0,number', 'inference, medium (B.3.3 skips a parameter name; the implicit block binding is local)', 'number,0,number', 'number,0,number', 'node = edition',
     'unchanged', 'unchanged', 'unchanged', 'Block scope keyed by the FunctionDeclaration offset (3.1.2)'),
    ('3d-28-block-var-registered-twice', 'EXPECT', 'DE2',
     'a var declared in several blocks of one function (one binding), with the numeric tier in reach',
     'function f() { var x = 1; { var x = 2; } { var x; } return x; }\n'
     'function g() { var n = 0; for (var i = 0; i < 3; i++) { var n = n + i; } return n; }\n'
     'function k() { var s = 0; { var t = 5; } { s = t + 1; } return s; }\n'
     'print("3d-28-block-var-registered-twice => " + f() + "," + g() + "," + k());\n',
     '2,3,6', 'inference, high: DeclarationDenseSourceTests semantics and NumericLocalWriteVisibilityTests pass at 3c', '2,3,6', '2,3,6',
     'node = edition', 'unchanged', 'unchanged', 'unchanged', 'H3 on the Function list (VDUP)'),
    ('3d-29-arrow-body-declares-arguments', 'EXPECT', 'DE2, RS2',
     "an arrow whose body declares arguments, with a direct eval (VisitCallExpression L806's list test), and one that does not",
     'function f(a) { var g = () => { var arguments = 5; return eval("arguments"); }; return g(); }\n'
     'function h(a) { var k = () => eval("arguments[0]"); return k(); }\n'
     'print("3d-29-arrow-body-declares-arguments => " + f(1) + "," + h(7));\n',
     '5,7', 'inference, medium (3b M3/M7)', '5,7', '5,7', 'node = edition', 'unchanged', 'unchanged', 'unchanged',
     "InheritedArgumentsPlanWithCount reads the arrow's body list from the index"),
    ('3d-30-for-const-test-rebuilt-function', 'DIAG', 'DE2 (R-3d-8)',
     "a function in a const C-style head's test that names the head binding: AstReduce rebuilds its body without a list (ForLoopPreparation L933)",
     'var seen = [];\n'
     'for (const i = 0; (function () { seen.push(typeof t); var t = 1; { let u = 2; seen.push(u); } return i < 0; })(); ) {}\n'
     'print("3d-30-for-const-test-rebuilt-function => " + seen.join(",") + "," + typeof t);\n',
     'undefined,2,number', "inference, low (open): the rebuilt body hoists nothing at o3c (HoistingScope null), so the var's assignment may reach the global object (the model-soundness lens's reading); the inner block is not on the path and keeps its list",
     'undefined,2,number', 'undefined,2,undefined', 'node = edition (FDI: t is the function\'s own var)',
     'unchanged (identity by the rebuilt-node record; Q-155-106 option 1)', 'unchanged', 'unchanged',
     'the rebuilt-node record (3.1.5): a rebuilt body reads the empty list, as today; under Q-155-106 option 2 (not recommended) it would read the model list and move toward node'),
    ('3d-31-for-copy-back-nested-static', 'EXPECT', 'DE1, DE2',
     "the for-loop pass's other per-iteration shapes: the copy-back try/finally (a continue; a closure in the update), the nested body that shadows a head name, and a static block's nested block and var",
     'var fs = [];\n'
     'for (let i = 0; i < 3; i++) { if (i === 1) continue; function q() { return i; } fs.push(q); }\n'
     'var gs = [];\n'
     'for (let j = 0; j < 2; j++, gs.push(function () { return j; })) { }\n'
     'var r = [];\n'
     'for (const x of [1]) { const x = 5; { function w() {} } r.push(typeof w, x); }\n'
     'class S { static { var sv = 1; { var sn = sv + 1; let sl = 3; S.out = sn + sl; } } }\n'
     'print("3d-31-for-copy-back-nested-static => " + fs.map(function (f) { return f(); }).join("") + "," + gs.map(function (g) { return g(); }).join("") + "," + r.join(":") + "," + S.out);\n',
     'NODE', 'inference, medium: the copy-back bodies and the nested body read as today (3.1.6); the static block lists from the StaticBlock and Block maps',
     'NODE', 'NODE', 'node = edition',
     'unchanged', 'unchanged', 'unchanged',
     'the per-iteration record (copy-back bodies empty by reference, nestBody keyed by its own {), the StaticBlock map'),
]


REF_DEFAULT = 'inference: the predicted 3c answer; no draft was run at $REF or any commit'
REF_BASIS = {
    '3d-01-arrow-var-param-single-env': "inference: 3c-19's and ff2-arrow-destructured's shape is unmoved since $REF (the probe's undefined RECORDED at $REF and 3c, d/rows.tsv L36); 3d-01 itself not run",
    '3d-05-separate-env-controls': "inference: the first part by analogy with V010-FF4 RECORDED 2,2 at $REF ($REF/d/rows.tsv L213, function(){return a;} for the draft's () => a); the second and third parts from 3c-10's and 3c-22's answers predicted at 3b (rb14 expected-rows), not run",
    '3d-25-generator-separate-seed': "inference: R3 (3b plus docs) by an RB-15 reviewer's code reading (rb15-wf-output.md L66-68), not run at $REF or 3c",
}


def row_sum(name, value):
    return hashlib.sha256((name + ' => ' + value + '\n# exit=0\n').encode('utf-8')).hexdigest()


def main():
    out = sys.argv[1]
    node = {}
    if len(sys.argv) > 2:
        for line in open(sys.argv[2], encoding='utf-8'):
            if '\t' in line:
                n, v = line.rstrip('\n').split('\t', 1)
                node[n] = v
    os.makedirs(out, exist_ok=True)
    man = []
    for s in S:
        name, body = s[0], s[4]
        text = HEAD.format(name=name) + '// ' + s[3] + '\n' + body
        p = os.path.join(out, name + '.js')
        with open(p, 'w', encoding='utf-8') as h:
            h.write(text)
        man.append(hashlib.sha256(text.encode('utf-8')).hexdigest() + '  ' + name + '.js')
    with open(os.path.join(out, 'MANIFEST.sha256'), 'w', encoding='utf-8') as h:
        h.write('\n'.join(sorted(man, key=lambda x: x.split('  ')[1])) + '\n')
    exp = ["# SJL-15.5 B-1 redo, commit 3d's DRAFT snippets (RB-17, 2026-12-16, paper): devcheck-v13.py's form, the design's",
           '# predicted answer at 3d under Q-155-102 option 1, equal to the predicted 3c answer on every row. Not a step input.']
    rows = ['name\tkind\trows\tpredicted 3c\t3c basis\tpredicted $REF\t$REF basis\tpredicted 3d (option 1)\tpredicted 3d (option 2)\tnode v22\t'
            'node expected\tedition note\t3d vs 3c (option 1)\t3d vs 3c (option 2)\t3d vs $REF (option 1)\tmechanism at 3d\t'
            'predicted 3d output sha256 (v13 row)']
    bad = []
    for s in S:
        (name, kind, rowid, _, _, p3c, basis, pref, nexp, ednote, d3c1, d3c2, dref, mech) = s
        if p3c == 'NODE' or nexp == 'NODE' or pref == 'NODE':
            nv0 = node.get(name, '')
            v0 = nv0[len(name) + 4:] if nv0.startswith(name + ' => ') else None
            if v0 is None:
                print('NO NODE ANSWER FOR', name); sys.exit(4)
            p3c = v0 if p3c == 'NODE' else p3c
            pref = v0 if pref == 'NODE' else pref
            nexp = v0 if nexp == 'NODE' else nexp
        p3d1 = p3c
        p3d2 = nexp if d3c2.startswith('toward') else p3c
        nv = node.get(name, '(not run)')
        prefix = name + ' => '
        nval = nv[len(prefix):] if nv.startswith(prefix) else nv
        if node and nval != nexp:
            bad.append((name, nval, nexp))
        exp.append('\t'.join([name, kind, p3d1, name]))
        rows.append('\t'.join([name, kind, rowid, p3c, basis, pref, REF_BASIS.get(name, REF_DEFAULT), p3d1, p3d2, nval, nexp, ednote, d3c1, d3c2, dref, mech,
                               row_sum(name, p3d1)]))
    with open(os.path.join(out, 'expected.tsv'), 'w', encoding='utf-8') as h:
        h.write('\n'.join(exp) + '\n')
    with open(os.path.join(out, 'expected-rows.tsv'), 'w', encoding='utf-8') as h:
        h.write('\n'.join(rows) + '\n')
    print('snippets', len(S), 'node rows', len(node))
    if bad:
        for b in bad:
            print('NODE DIFFERS FROM EXPECTED COLUMN', b)
        sys.exit(3)


if __name__ == '__main__':
    main()
