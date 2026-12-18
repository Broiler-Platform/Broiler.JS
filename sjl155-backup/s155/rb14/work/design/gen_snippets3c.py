# RB-14 (SJL-15.5 B-1 redo), designer, paper only: writes the DRAFT snippets of commit 3c (rb14/snippets-3c/), each a
# Script printing one line "<name> => <value>" (devcheck-v13.py's form, as rb2c/work/gen_snippets3b.py), with
# expected.tsv (devcheck-v13.py's form), expected-rows.tsv (the full table) and MANIFEST.sha256 (the .js files,
# run-step-v13.sh's form). The node v22 column is filled from node-answers.tsv (run-node.js over the written files);
# a snippet whose node answer differs from the edition column written here stops the generator.
# These are DRAFTS: no file is written into s155/b1/inputs, s155/b1probes or v13; adding them to step d is a v13 list
# change that only an owner answer allows (design-3c.md 7, Q-155-100). Revision 2 (RB-14 fixer, after review): the
# header cites Q-155-100 (was Q-155-99, a wrong citation); 3c-24..3c-30 added (constructor-less instance fields,
# the mechanisms that follow strictness, a parameter named arguments, a non-simple list's parenthesised directive).
# Run: python3 -I -B gen_snippets3c.py <out-dir> [<node-answers.tsv>]
import hashlib
import os
import sys

HEAD = ('// SJL-15.5 B-1 redo, commit 3c snippet {name} [S], written 2026-12-15 at RB-14 (paper), a DRAFT step input:\n'
        '// not in s155/b1/inputs; a v13 list change only by an owner answer (design-3c.md 7, Q-155-100).\n')

# name, kind, row(s), what it pins, source body, predicted 3c, predicted 3b (= R3), 3b basis, edition (spec trace),
# direction against 3b, direction against $REF, mechanism
S = [
    ('3c-01-paren-directive-functions', 'DECISIVE', 'FF1',
     'a parenthesised "use strict" is no directive, and a later directive after it is outside the prologue',
     'function f() { ("use strict"); return this === undefined; }\n'
     'function g() { ("x"); "use strict"; return this === undefined; }\n'
     'print("3c-01-paren-directive-functions => " + f() + ":" + g());\n',
     'false:false', 'true:true',
     'code: HasUseStrictDirective (FastCompiler.cs L468-487) takes a parenthesised string literal (IsStringLiteral and the raw token, never WasParenthesized; the bridge keeps the inner literal, BridgeTreeBuilder.Expressions.cs L203-211); inference, high',
     'false:false', 'toward', 'toward', 'FF1 function site: FunctionFacts.IsStrict (the library prologue stops at a non-StringLiteral token, Parser.Statements.cs L104-121)'),
    ('3c-02-paren-directive-script', 'EXPECT', 'FF1',
     'the Script-level form: a parenthesised "use strict" leaves the Script sloppy',
     '("use strict");\n'
     'var r;\n'
     'try { undeclared3c02 = 1; r = "sloppy"; } catch (e) { r = e.name; }\n'
     'print("3c-02-paren-directive-script => " + r);\n',
     'sloppy', 'ReferenceError',
     'code: the program site isStrictProgram = isModuleCompilation || forcedStrict || HasUseStrictDirective(jScript) (FastCompiler.cs L232); inference, high',
     'sloppy', 'toward', 'toward', 'FF1 program site: the directive term replaced by the program facts\' IsStrict, the other two terms kept ((lxxiii)(2))'),
    ('3c-03-paren-directive-eval', 'EXPECT', 'FF1',
     'eval code: its own directive makes it strict (its var stays inside); a parenthesised one does not (its var lands in f)',
     'function f() {\n'
     '  var r = eval("\'use strict\'; var v3c03 = 1; typeof v3c03");\n'
     '  eval("(\'use strict\'); var w3c03 = 2;");\n'
     '  return r + ":" + typeof v3c03 + ":" + typeof w3c03;\n'
     '}\n'
     'print("3c-03-paren-directive-eval => " + f());\n',
     'number:undefined:number', 'number:undefined:undefined',
     'code: the eval compile\'s program site (FastCompiler.cs L230-232) with HasUseStrictDirective; inference, high',
     'number:undefined:number', 'toward', 'toward', 'FF1 program site under the eval flag (forcedStrict kept; the model\'s Eval-goal IsStrict = ForcedStrict || directive)'),
    ('3c-04-class-computed-key-function', 'DECISIVE', 'FF1',
     'a function written in a class element\'s computed key is class code, strict, in a sloppy Script',
     'class C { [(function () { return this === undefined ? "strictKey" : "sloppyKey"; })()]() { return 1; } }\n'
     'print("3c-04-class-computed-key-function => " + Object.getOwnPropertyNames(C.prototype).filter(function (n) { return n !== "constructor"; }).join());\n',
     'strictKey', 'sloppyKey',
     'code: CreateClass compiles a computed key under the surrounding IsStrictMode (only the heritage sets it, CreateClass.cs L288-296; key L455-483, no store so no run-time strict scope, L147-160); CreateFunction L254 inherits it; inference, medium',
     'strictKey', 'toward', 'toward', 'FF1 function site: the model\'s class context is strict (DeclarationsWalk.cs L2429)'),
    ('3c-05-static-field-function', 'EXPECT', 'FF1',
     'a function written in a static field\'s initialiser is class code, strict',
     'class C { static f = function () { return this === undefined; }; }\n'
     'var g = C.f;\n'
     'print("3c-05-static-field-function => " + g());\n',
     'true', 'false',
     'code: a static field initialiser is visited under the surrounding IsStrictMode (CreateClass.cs L548-574); inference, medium',
     'true', 'toward', 'toward', 'FF1 function site (as 3c-04)'),
    ('3c-06-static-field-arrow-store', 'DIAG', 'FF1',
     'an arrow in a static field initialiser: an assignment to an undeclared name throws (strict)',
     'class C { static f = () => { try { undeclared3c06 = 1; return "sloppy"; } catch (e) { return e.name; } }; }\n'
     'print("3c-06-static-field-arrow-store => " + C.f() + ":" + typeof undeclared3c06);\n',
     'ReferenceError:undefined', 'sloppy:number',
     'code: as 3c-05; whether a run-time strict scope covers the arrow\'s store at R3 was not traced: inference, low (DIAG)',
     'ReferenceError:undefined', 'toward', 'toward', 'FF1 function site (arrows read their own facts too)'),
    ('3c-07-directive-controls', 'EXPECT', 'FF1',
     'controls: a directive; a directive after a plain string; an escaped one (no directive); a function in the heritage',
     'function a() { "use strict"; return this === undefined; }\n'
     'function b() { "x"; "use strict"; return this === undefined; }\n'
     'function c() { \'use\\x20strict\'; return this === undefined; }\n'
     'var h;\n'
     'class D extends (function () { h = this === undefined; return Object; })() {}\n'
     'print("3c-07-directive-controls => " + a() + ":" + b() + ":" + c() + ":" + h);\n',
     'true:true:false:true', 'true:true:false:true',
     'code: HasUseStrictDirective reads the raw token (an escape is no match); the heritage is compiled strict (CreateClass.cs L288-296); inference, high',
     'true:true:false:true', 'unmoved', 'unmoved', 'FF1 (the two rules agree)'),
    ('3c-08-function-var-noinit-seeded', 'DECISIVE', 'FF4',
     'V010\'s family: the body\'s var of a parameter\'s name is a binding of its own, initialised from the parameter',
     'function f(a, g = function () { return a; }) { var a; var r = a; a = 2; return r + "," + a + "," + g(); }\n'
     'print("3c-08-function-var-noinit-seeded => " + f(1));\n',
     '1,2,1', '1,2,2',
     'code: the bridge leaves the name out of a non-arrow body\'s HoistingScope (BridgeScopes.cs L238-248), so the var is the parameter; inference, high (V010 recorded "2,2")',
     '1,2,1', 'toward', 'toward', 'FF4 + reading (t): FDI step 28.e.i.4 (separate VariableEnvironment, seeded)'),
    ('3c-09-arrow-var-noinit-seeded', 'DECISIVE', 'FF4',
     'the same in an arrow: the separate binding starts at the parameter\'s value',
     'var h = (a, g = () => a) => { var a; var r = a; a = 2; return r + "," + a + "," + g(); };\n'
     'print("3c-09-arrow-var-noinit-seeded => " + h(1));\n',
     '1,2,1', 'undefined,2,1',
     'code: the bridge keeps an arrow\'s parameter-named var (BridgeScopes.cs L238), VisitBlock makes it a new body binding initialised to undefined (VisitBlock.cs L206-211); inference, high',
     '1,2,1', 'toward', 'toward', 'FF4 + reading (t): the arrow\'s separate binding seeded from the parameter'),
    ('3c-10-function-decl-named-as-parameter', 'DECISIVE', 'FF4',
     'a body function declaration of a parameter\'s name sets the body binding; parameter closures keep the parameter',
     'function f(a, b = () => a) { function a() {} return typeof a + "," + typeof b(); }\n'
     'print("3c-10-function-decl-named-as-parameter => " + f(1));\n',
     'function,number', 'function,function',
     'code: the hoisted declaration\'s PostInit lands on the parameter binding (CreateFunction.cs L94, L211-216, L459; BridgeScopes.cs L238-248); inference, high',
     'function,number', 'toward', 'toward', 'FF4 + reading (t): FDI steps 28.e.i.3 and 36 (undefined, then the function object, in the body\'s binding)'),
    ('3c-11-generator-v010', 'EXPECT', 'FF4',
     'V010\'s shape in a generator (the state-machine rewrite of the new body binding)',
     'function* g(a, b = function () { return a; }) { var a = 2; yield a + "," + b(); }\n'
     'print("3c-11-generator-v010 => " + g(1).next().value);\n',
     '2,1', '2,2', 'code: as 3c-08; inference, high', '2,1', 'toward', 'toward', 'FF4 x FF6 (generator)'),
    ('3c-12-async-v010', 'EXPECT', 'FF4',
     'V010\'s shape in an async function (moves) and an async arrow (already a body binding: unmoved field)',
     'async function f(a, b = function () { return a; }) { var a = 2; await null; return a + "," + b(); }\n'
     'var h = async (a, b = () => a) => { var a = 3; return a + "," + b(); };\n'
     'f(1).then(function (v) { return h(1).then(function (w) { print("3c-12-async-v010 => " + v + "|" + w); }); });\n',
     '2,1|3,1', '2,2|3,1', 'code: as 3c-08 and 3c-09; inference, high', '2,1|3,1', 'toward', 'toward', 'FF4 x FF6 (async)'),
    ('3c-13-methods-v010', 'EXPECT', 'FF4',
     'V010\'s shape in an object method, a class constructor and a class method; a setter control',
     'var o = { m(a, b = () => a) { var a = 2; return a + "," + b(); }, set s(v = () => 0) { var v = 4; this.w = String(v); } };\n'
     'class C { constructor(a, b = () => a) { var a = 5; this.r = a + "," + b(); } k(a, b = () => a) { var a = 6; return a + "," + b(); } }\n'
     'o.s = undefined;\n'
     'print("3c-13-methods-v010 => " + o.m(1) + "|" + new C(1).r + "|" + new C(0).k(1) + "|" + o.w);\n',
     '2,1|5,1|6,1|4', '2,2|5,5|6,6|4', 'code: as 3c-08 (methods are non-arrow FunctionNodes); inference, high', '2,1|5,1|6,1|4',
     'toward', 'toward', 'FF4 x FF6 (method kinds)'),
    ('3c-14-eval-reads-separate-var', 'DIAG', 'FF4',
     'a body direct eval reads the body\'s binding, not the parameter',
     'function f(a, g = () => a) { var a = 2; return eval("a") + "," + g(); }\n'
     'print("3c-14-eval-reads-separate-var => " + f(1));\n',
     '2,1', '2,2',
     'code: as 3c-08; at 3c the eval reads the innermost visible binding (VisitCallExpression.cs L880-887, GetVisibleVariables), inference, medium (DIAG)',
     '2,1', 'toward', 'toward', 'FF4 with a body direct eval (captured bindings)'),
    ('3c-15-strict-outer-v010', 'EXPECT', 'FF4',
     'strictness does not change a function\'s separation (HasParameterExpressions alone)',
     'function outer() { "use strict"; function f(a, b = function () { return a; }) { var a = 2; return a + "," + b(); } return f(1); }\n'
     'print("3c-15-strict-outer-v010 => " + outer());\n',
     '2,1', '2,2', 'code: as 3c-08; inference, high', '2,1', 'toward', 'toward', 'FF4 (DeclarationTables.cs L439)'),
    ('3c-16-body-var-not-parameter-control', 'EXPECT', 'FF4',
     'control (V009\'s shape): a body var that names no parameter is already the body\'s',
     'var x = "outer";\n'
     'function f(a = () => x) { var x = "inner"; return a() + "," + x; }\n'
     'print("3c-16-body-var-not-parameter-control => " + f());\n',
     'outer,inner', 'outer,inner', 'RECORDED: V009 "outer" at the reference and 3b; inference, high', 'outer,inner', 'unmoved', 'unmoved', 'FF4 (composition empty: no parameter of that name)'),
    ('3c-17-nonsimple-noexpr-control', 'EXPECT', 'FF4',
     'control: patterns and rest without expressions keep one environment (the model\'s FF4 false; the proxy would say separate)',
     'function f([a], ...r) { var a; var r; return a + "," + r.length; }\n'
     'var g = function ({ p }) { function p() {} return typeof p; };\n'
     'print("3c-17-nonsimple-noexpr-control => " + f([3], 1, 2) + "|" + g({ p: 1 }));\n',
     '3,2|function', '3,2|function', 'code: the bridge drops the names, the var is the parameter (BridgeScopes.cs L238-248); RECORDED ff2-destructured-shadow-var, ff2-rest-shadow-var at node\'s answer; inference, high',
     '3,2|function', 'unmoved', 'unmoved', 'FF4 false: composition empty'),
    ('3c-18-var-arguments-separate-control', 'EXPECT', 'FF4',
     'control: a body var arguments under parameter expressions is seeded from the arguments object (VisitBlock L98\'s branch)',
     'function f(a = 0, g = () => arguments) { var arguments; return typeof arguments + "," + (g() === arguments); }\n'
     'print("3c-18-var-arguments-separate-control => " + f());\n',
     'object,true', 'object,true', 'code: VisitBlock.cs L98-101 seeds the body binding from the materialised arguments object; inference, high',
     'object,true', 'unmoved', 'unmoved', 'FF4 at VisitBlock L98 (predicate re-sourced, same answer for parameter expressions)'),
    ('3c-19-arrow-var-param-single-env', 'DIAG', 'FF4',
     'R-3c-1 (kept): an arrow without parameter expressions has one environment; R3 gives its body a fresh binding',
     'var h = (a) => { var a; return a; };\n'
     'var k = ({ a }) => { var a; return a; };\n'
     'print("3c-19-arrow-var-param-single-env => " + h(5) + ":" + k({ a: 6 }));\n',
     'undefined:undefined', 'undefined:undefined',
     'RECORDED: ff2-arrow-destructured "undefined" at the reference and 3b (105a); code: BridgeScopes.cs L238 (arrows not filtered), VisitBlock.cs L206-211; inference, high',
     '5:6', 'unmoved', 'unmoved', 'not 3c\'s: DE2\'s names for arrows (3d); a known wrong answer kept'),
    ('3c-20-kinds-annexb-control', 'EXPECT', 'FF6',
     'control: Annex B copies out a plain block function only, not a generator or async one (the replaced Generator/Async reads)',
     'function f() { { function p() {} function* g() {} async function h() {} async function* ag() {} } return [typeof p, typeof g, typeof h, typeof ag].join(); }\n'
     'print("3c-20-kinds-annexb-control => " + f());\n',
     'function,undefined,undefined,undefined', 'function,undefined,undefined,undefined',
     'code: FastCompiler.cs L691, L768, L800 read the AST\'s Generator/Async, equal to the model\'s by construction; inference, high',
     'function,undefined,undefined,undefined', 'unmoved', 'unmoved', 'FF6 (values equal by construction)'),
    ('3c-21-kinds-behaviour-control', 'EXPECT', 'FF6',
     'control: generator, async, async generator and generator method bodies (the suspendable rewrite, if/try in generators)',
     'function* g(x) { if (x) { yield 1; } try { yield 2; } finally { yield 3; } }\n'
     'async function a(x) { try { await null; return x; } finally { } }\n'
     'async function* ag() { yield 1; return 2; }\n'
     'var o = { *m() { yield* [4, 5]; } };\n'
     '(async function () {\n'
     '  var v = await a(7);\n'
     '  var it = ag(); var s1 = await it.next(); var s2 = await it.next();\n'
     '  print("3c-21-kinds-behaviour-control => " + [...g(true)].join("") + ":" + v + ":" + s1.value + s2.value + s2.done + ":" + [...o.m()].join(""));\n'
     '})();\n',
     '123:7:12true:45', '123:7:12true:45', 'code: CreateFunction.cs L461, L502, L521, L536; VisitIfStatement L18, VisitTryStatement L19, VisitReturnStatement L20; inference, high',
     '123:7:12true:45', 'unmoved', 'unmoved', 'FF6 (values equal by construction)'),
    ('3c-22-arrow-v010-control', 'EXPECT', 'FF4',
     'control: V010\'s shape in an arrow, already a body binding at R3',
     'var h = (a, b = () => a) => { var a = 2; return a + "," + b(); };\n'
     'print("3c-22-arrow-v010-control => " + h(1));\n',
     '2,1', '2,1', 'code: as 3c-09 (a fresh body binding, then assigned); inference, high', '2,1', 'unmoved', 'unmoved', 'FF4 (arrows: seeded then assigned)'),
    ('3c-23-dynamic-function-directive-control', 'EXPECT', 'FF1',
     'control: the Function constructor\'s body directive; a directive with non-simple parameters is an early error',
     'var r1 = new Function("\'use strict\'; return this === undefined;")();\n'
     'var r2 = new Function("return this === undefined;")();\n'
     'var r3; try { new Function("a = 1", "\'use strict\';"); r3 = "ok"; } catch (e) { r3 = e.name; }\n'
     'print("3c-23-dynamic-function-directive-control => " + r1 + "," + r2 + "," + r3);\n',
     'true,false,SyntaxError', 'true,false,SyntaxError', 'code: the dynamic function is compiled as a Script holding a function expression (JSFunction.CreateDynamicFunction); the early error is the library\'s; inference, high',
     'true,false,SyntaxError', 'unmoved', 'unmoved', 'FF1 (the two rules agree)'),
    ('3c-24-ctorless-instance-field-function', 'EXPECT', 'FF1',
     'a function in an instance field of a class with no explicit constructor is class code, strict; the same with a constructor (control)',
     'class C { f = function () { return this === undefined; }; }\n'
     'class D { constructor() {} f = function () { return this === undefined; }; }\n'
     'var g = new C().f, h = new D().f;\n'
     'print("3c-24-ctorless-instance-field-function => " + g() + ":" + h());\n',
     'true:true', 'false:true',
     'code: without a constructor CreateClass pushes a bare FastFunctionScope and InitMembers visits the field under the surrounding IsStrictMode (CreateClass.cs L713-737, CreateFunction.cs L882-935); with one, InitMembers runs inside CreateFunction(constructor, ..., createClass: true) (L698-712, CreateFunction L254-260); inference, medium (added after review)',
     'true:true', 'toward', 'toward', 'FF1 function site: the model\'s class context is strict (DeclarationsWalk.cs L2429)'),
    ('3c-25-ctorless-instance-field-arrow-store', 'DIAG', 'FF1',
     'an arrow in a constructor-less class\'s instance field: an assignment to an undeclared name throws (strict)',
     'class C { f = () => { try { undeclared3c25 = 1; return "sloppy"; } catch (e) { return e.name; } }; }\n'
     'var r = new C().f();\n'
     'print("3c-25-ctorless-instance-field-arrow-store => " + r + ":" + typeof undeclared3c25);\n',
     'ReferenceError:undefined', 'sloppy:number',
     'code: as 3c-24; the store is AssignIdentifierWithoutWith(..., IsStrictMode) (VisitAssignmentExpression.cs L578, L607) with the arrow compiled sloppy; whether a live run-time strict flag also gates it was not traced (the synthetic constructor is not EnableStrictMode, CreateClass L730-735): inference, medium (DIAG; added after review)',
     'ReferenceError:undefined', 'toward', 'toward', 'FF1 function site (arrows read their own facts)'),
    ('3c-26-ctorless-instance-field-eval-var', 'EXPECT', 'FF1',
     'a direct eval in an arrow in a constructor-less class\'s instance field is strict eval code: its var stays inside',
     'class C { f = () => { eval("var v3c26 = 1;"); return typeof v3c26; }; }\n'
     'var r = new C().f();\n'
     'print("3c-26-ctorless-instance-field-eval-var => " + r + ":" + typeof v3c26);\n',
     'undefined:undefined', 'number:undefined',
     'code: the direct eval passes the compile-time IsStrictMode as the eval code\'s inherited strictness (VisitCallExpression.cs L323) and useActivationBinding = evalArrow != null && !IsStrictMode (L211): a sloppy arrow\'s eval var lands in the arrow; inference, medium (added after review)',
     'undefined:undefined', 'toward', 'toward', 'FF1 function site: the arrow strict, so its direct eval is strict eval code with its own variable environment'),
    ('3c-27-ctorless-instance-field-arguments-mapping', 'EXPECT', 'FF1',
     'a function in a constructor-less class\'s instance field has an unmapped arguments object (strict)',
     'class C { f = function (a) { arguments[0] = 9; return a; }; }\n'
     'print("3c-27-ctorless-instance-field-arguments-mapping => " + new C().f(1));\n',
     '1', '9',
     'code: a sloppy function with a simple list gets a mapped arguments object (CreateFunction.cs L1040-1043; VisitIdentifier.cs L568, L626 test IsStrictMode); the field function is sloppy at R3 (3c-24); inference, medium (added after review)',
     '1', 'toward', 'toward', 'FF1 function site: strictness decides the arguments mapping'),
    ('3c-28-ctorless-instance-field-annexb', 'EXPECT', 'FF1',
     'a block function in a function in a constructor-less class\'s instance field is not copied out (strict)',
     'class C { f = function () { { function g3c28() {} } return typeof g3c28; }; }\n'
     'print("3c-28-ctorless-instance-field-annexb => " + new C().f());\n',
     'undefined', 'function',
     'code: pendingAnnexBFunctionNames = isStrictFunction ? null : the body\'s AnnexBFunctionNames (CreateFunction.cs L403-405; the bridge leaves strictness to the compiler, BridgeScopes.cs L27-30); sloppy at R3 (3c-24); inference, medium (added after review)',
     'undefined', 'toward', 'toward', 'FF1 function site: strictness decides the Annex B copy-out'),
    ('3c-29-parameter-named-arguments', 'DIAG', 'FF4',
     'a parameter named arguments with a parameter expression: the body var arguments is a binding of its own, seeded from the parameter',
     'function f(arguments = 1, g = () => arguments) { var arguments; var s = arguments; arguments = 2; return [s, g(), arguments].join(); }\n'
     'print("3c-29-parameter-named-arguments => " + f());\n',
     '1,1,2', '1,2,2',
     'code: the bridge drops the body var arguments (a non-arrow function\'s parameter name, BridgeScopes.cs L237-248), so the body writes the parameter; the identifier arguments has its own resolution paths (VisitIdentifier.cs L488, L568, L626; Resolutions ArgumentsChain) not traced for a body binding of that name: inference, medium (DIAG; added after review)',
     '1,1,2', 'toward', 'toward', 'FF4 composition: arguments is a parameter name (FDI steps 15-16: no arguments object), so the composition holds it'),
    ('3c-30-paren-directive-non-simple', 'EXPECT', 'FF1',
     'a parenthesised "use strict" in a function with a non-simple list: no directive, so no early error and sloppy',
     'function f(a = 1) { ("use strict"); return this === undefined; }\n'
     'print("3c-30-paren-directive-non-simple => " + f());\n',
     'false', 'true',
     'code: as 3c-01 (the compiler\'s own non-simple check was deleted at commit 2, so R3 compiles it strict with no error); inference, high (added after review)',
     'false', 'toward', 'toward', 'FF1 function site (the model\'s IsStrict never comes from a directive in a non-simple function: EE0072, DeclarationsWalk.cs L2093-2094)'),
]


def row_sum(name, value):
    return 'sha256:' + hashlib.sha256((name + ' => ' + value + '\n# exit=0\n').encode('utf-8')).hexdigest()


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
    exp = ['# SJL-15.5 B-1 redo, commit 3c\'s DRAFT snippets (RB-14, 2026-12-15, paper): devcheck-v13.py\'s form, the design\'s',
           '# predicted answer at 3c (DIAG rows recorded, never deciding); the full table is expected-rows.tsv. Not a step input.']
    rows = ['name\tkind\trow\tpredicted 3c\tpredicted 3b (R3)\t3b basis\tnode v22\tedition (spec trace)\tnode equals edition\t'
            'against 3b\tagainst $REF\tmechanism\tpredicted 3c output sha256 (v13 row)\tpredicted 3b output sha256 (v13 row)']
    bad = []
    for s in S:
        name, kind, rowid, _, _, p3c, p3b, basis, edition, d3b, dref, mech = s
        nv = node.get(name, '(not run)')
        prefix = name + ' => '
        nval = nv[len(prefix):] if nv.startswith(prefix) else nv
        if node and nval != edition:
            bad.append((name, nval, edition))
        exp.append('\t'.join([name, kind, p3c, name]))
        rows.append('\t'.join([name, kind, rowid, p3c, p3b, basis, nval, edition, 'yes' if nval == edition else 'NO', d3b, dref, mech,
                               row_sum(name, p3c), row_sum(name, p3b)]))
    with open(os.path.join(out, 'expected.tsv'), 'w', encoding='utf-8') as h:
        h.write('\n'.join(exp) + '\n')
    with open(os.path.join(out, 'expected-rows.tsv'), 'w', encoding='utf-8') as h:
        h.write('\n'.join(rows) + '\n')
    print('snippets', len(S), 'node rows', len(node))
    if bad:
        for b in bad:
            print('NODE DIFFERS FROM EDITION COLUMN', b)
        sys.exit(3)


if __name__ == '__main__':
    main()
