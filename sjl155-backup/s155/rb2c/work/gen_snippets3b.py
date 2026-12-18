# RB-2c (SJL-15.5 B-1 redo), paper only: writes commit 3b's development and step-d snippets (design-3b.md section 7)
# into ../snippets-3b/. Each is a Script printing one line "<name> => <value>" (devcheck-v13.py's answer form), as
# RB-2b's snippets-3a/ do. Written 2026-12-11 [S]; every text is this stage's, re-derived from the surviving words
# named in its header comment, never a lost snippet's text (the lost b1/c3b/snippets and snippets-c3b3 texts are
# [LOST]); c3b3-09's program is the one the B-1c2s cause-soundness review quotes (transcript L1493, which is its report
# line 261, b1c2s partial L235), put into the v13 answer form.
# Revised 2026-12-11 by RB-2c's review fixer [S]: 3b-04 re-labelled a control (the base already reads the with
# object, VisitIdentifier.cs L374-377 -> JSContext.ResolveIdentifier); 3b-09 renamed 3b-09-function-ctor-params-static
# (the Function constructor passes no argsList: its parameters are Static); 3b-14 (the captured-with shape, d2-18's
# inferred role), 3b-15 (the M3/M7 gate's outer-with control), 3b-16 (eval code's this under with) and 3b-17 (DIAG, a
# Script alias the bridge admits and the model refuses) added from the review's shapes (rb2c/review-* s4, s8, s3 and
# the predictions lens's ctl.js). Pre-fix copy: rb2c/work/pre-fix-rb2c/work/gen_snippets3b.py.
# Citations corrected 2026-12-11 at the RB-2 close-out [S] (RB-2c verifier's problem 4); no generated text changed.
# Pre-edit copy: rb2c/work/pre-closeout/work/gen_snippets3b.py.
# Run: python3 -I gen_snippets3b.py <out-dir>   (refuses an existing file)
import os
import sys

HEAD = "// SJL-15.5 B-1 redo, commit 3b snippet {name} [S], written 2026-12-11 at RB-2c (paper), after the lost runs were seen.\n"

S = []


def add(name, why, body, expr):
    S.append((name, why, body, expr))


# Group C: the ten c3b3 snippets of the B-1c2s model read, by name; texts re-derived from their recorded one-line
# descriptions and expected rows (b1c2s partial L120-131, report lines 146-157; fixer CS3, verifier check 3).
add("c3b3-01-alias-direct-block",
    "The failing shape (B-1c2r's 16 e-annexb rows): a Script's block function f, a global-level direct eval of a block\n"
    "// function f, then the Script reads f (typeof, call) and the global property.",
    "{ function f() { return 1; } }\neval('{ function f() { return 2; } }');",
    "typeof f + ':' + f() + ':' + globalThis.f()")
add("c3b3-02-alias-indirect-block",
    "Indirect-eval control of c3b3-01: no direct-eval overlay.",
    "{ function f() { return 1; } }\n(0, eval)('{ function f() { return 2; } }');",
    "typeof f + ':' + f() + ':' + globalThis.f()")
add("c3b3-03-alias-no-eval-control",
    "No-eval control: a second Script block function f replaces the first through the alias.",
    "{ function f() { return 1; } }\n{ function f() { return 2; } }",
    "typeof f + ':' + f() + ':' + globalThis.f()")
add("c3b3-04-alias-direct-if-switch",
    "The if-clause and switch shapes of the failing family, one alias each.",
    "{ function f() { return 1; } }\neval('if (true) function f() { return 2; }');\n"
    "{ function g() { return 1; } }\neval('switch (0) { case 0: function g() { return 2; } }');",
    "f() + ':' + g()")
add("c3b3-05-alias-read-in-function",
    "The alias read from a sloppy function, a strict function and an arrow after the direct eval (no strictness gate).",
    "{ function f() { return 1; } }\neval('{ function f() { return 2; } }');\n"
    "function s() { return f(); }\nfunction t() { 'use strict'; return f(); }\nvar a = () => typeof f + f();",
    "s() + ':' + t() + ':' + a()")
add("c3b3-06-alias-under-function-eval",
    "Pins change (b): a function whose own direct eval declares var f reads the eval's f, not the alias; a function\n"
    "// without eval reads the alias; an arrow inside a function with eval reads that function's f; the Script reads the alias.",
    "{ function f() { return 1; } }\n"
    "function g() { eval('var f = function () { return 3; }'); return f(); }\n"
    "function k() { return f(); }\n"
    "function m() { eval('var f = function () { return 4; }'); return (() => f())(); }",
    "g() + ':' + k() + ':' + m() + ':' + f()")
add("c3b3-07-alias-write-after-direct-eval",
    "Write-path control: a Script write to the alias after the direct eval, read back by name and as the property.",
    "{ function f() { return 1; } }\neval('{ function f() { return 2; } }');\nf = 5;",
    "f + ':' + globalThis.f")
add("c3b3-08-var-update-control",
    "Static control (test262's existing-var-update shape): a Script var f makes the model's answer Static.",
    "var f;\n{ function f() { return 1; } }\neval('{ function f() { return 2; } }');",
    "typeof f + ':' + f() + ':' + globalThis.f()")
add("c3b3-09-alias-read-in-later-eval-diag",
    "DIAG (R-3b-12's discriminator): field 1 a control; fields 2 and 3 read the alias from a second direct eval's code\n"
    "// and from indirect eval code, which the fix does not reach: 2:2:2 one cell, 2:2:1 a second registered cell.",
    "{ function f(){return 1} } eval('{ function f(){return 2} }');",
    "f() + ':' + eval('f()') + ':' + (0, eval)('f()')")
add("c3b3-10-alias-typeof-before-and-after",
    "typeof before the block function's evaluation (the undefined GlobalDeclarationInstantiation gives it) and after the eval.",
    "var before = typeof f;\n{ function f() { return 1; } }\neval('{ function f() { return 2; } }');",
    "before + ':' + typeof f + ':' + f()")

# Group R: counterparts, by role, of the lost b1/c3b/snippets whose role the surviving texts name (design-3b.md 7.2).
add("3b-01-script-alias-no-eval",
    "Role of the lost 3b-21 (a Script alias with no eval, recorded 'function:1'): RS3's Global answer with the alias's storage.",
    "{ function f() { return 1; } }",
    "typeof f + ':' + f()")
add("3b-02-eval-call-under-with-this",
    "Role of the lost D1 snippet 3b-02 (recorded 'true:fn' at 3b): eval(...) whose callee the with object supplies is an\n"
    "// ordinary call with the with object as this (EvaluateCall: WithBaseObject); the shape is this stage's.",
    "var o = { tag: 'fn', eval: function () { return (this === o) + ':' + (this && this.tag); } };\n"
    "function f() { with (o) { return eval('x'); } }",
    "f()")
add("3b-03-with-eval-reads-with-object",
    "Role of the lost 3b-04 control ('number:number'): a direct eval inside a with reads the with object's binding.",
    "function f() { var x = 'a'; with ({ x: 1 }) { return typeof x + ':' + typeof eval('x'); } }",
    "f()")
add("3b-04-eval-arguments-under-with",
    "Control (RB-2c review): eval code's Inherited arguments under a with the function's own body opens (not captured)\n"
    "// reads the with object's arguments at the base already (VisitIdentifier -> ResolveIdentifier, with objects first)\n"
    "// and at 3b through the inherited-arguments plan: unmoved. The captured-with shape is 3b-14.",
    "function f() { with ({ arguments: 1 }) { return typeof eval('arguments'); } }",
    "f()")
add("3b-05-eval-arguments-under-empty-with",
    "Control of 3b-04 (role of the lost 3b-08, recorded 'object'): the with object has no arguments property.",
    "function f() { with ({}) { return typeof eval('arguments'); } }",
    "f()")
add("3b-06-eval-own-var-nested-reader",
    "M1 control (role of the lost 3b-15/16, recorded 'e'): a binding the eval boundary function declares itself, read\n"
    "// from a nested function, is Static: no shadow.",
    "var e = 'outer';\nfunction g() { var e = 'e'; eval(''); return (function () { return e; })(); }",
    "g()")
add("3b-07-eval-write-own-var-closure",
    "M1 control (role of the lost 3b-17/18, recorded '5:5'): the eval writes the function's own var; the function and a\n"
    "// closure read it.",
    "function g() { var x = 1; eval('x = 5'); var h = function () { return x; }; return x + ':' + h(); }",
    "g()")
add("3b-08-eval-declares-undefined",
    "The undefined fold read from the model (section 17's M5/M6): a sloppy function's direct eval declares var undefined,\n"
    "// so its reference is Dynamic and is not folded.",
    "function f() { eval('var undefined = 1'); return typeof undefined; }",
    "f()")
add("3b-09-function-ctor-params-static",
    "Static-parameter control (RB-2c review): the Function constructor compiles a whole function expression with no\n"
    "// argsList, so a and undefined are real parameters (Static answers; undefined is not folded); not IsHostArgumentName's reach.",
    "var h = new Function('a', 'undefined', 'return a + \":\" + typeof undefined;');",
    "h(1, 2)")
add("3b-10-alias-update-delete-under-function-eval",
    "DIAG, the latent shape (B-1c2s review CS4; R-3b-8): f++ and delete f of a Script alias in a function whose own direct\n"
    "// eval declares var f take TryGetStaticIdentifierVariable directly, so they reach the alias's storage (3a's lowering).",
    "{ function f() { return 1; } }\n"
    "function g() { eval('var f = 5'); f++; return f; }\n"
    "function h() { eval('var f = 7'); var r = delete f; return r + ':' + typeof f; }",
    "g() + ':' + typeof f + ':' + h() + ':' + typeof f")
add("3b-11-global-read-in-eval-function",
    "M8 control: a Global answer read in a function whose eval declares the name has no compile-time outer binding; the\n"
    "// run-time lookup finds the eval's binding.",
    "function g() { eval('var y = 2'); return typeof Math + ':' + y; }",
    "g()")
add("3b-12-with-closure-reads-with-object",
    "With control (Issue921's closure guard): a closure made in a with reads the with object's binding.",
    "function m(x) { with ({ x: 9000 }) return function (y) { return x + y; }; }",
    "m(3)(10)")
add("3b-13-with-eval-property-is-real-eval",
    "With control: the with object's eval is %eval%, so the call is still a direct eval and reads the with object's a.",
    "function f() { var a = 1; with ({ eval: eval, a: -1 }) { return eval('a'); } }",
    "f()")
# Added by RB-2c's review fixer [S] (review shapes s4, s8, s3; the predictions lens's ctl.js).
add("3b-14-arrow-eval-arguments-captured-with",
    "M3/M7 (role of the lost d2-18, recorded object -> number, inferred): an arrow made under a with reads arguments in its\n"
    "// direct eval; the with is captured, which the base's run-time lookup skips for the overlay's arguments binding.",
    "function f() { with ({ arguments: 1 }) { return (() => typeof eval('arguments'))(); } }",
    "f()")
add("3b-15-outer-with-function-eval-arguments",
    "Control of the M3/M7 gate: the with lies outside the function that owns arguments, so eval code's arguments is that\n"
    "// function's arguments object, never the outer with object's property.",
    "var o = { arguments: 1 };\n"
    "with (o) { var f = function () { return typeof eval('arguments'); }; }\n"
    "function g() { with (o) { return (function () { return typeof eval('arguments'); })(); } }",
    "f() + ':' + g()")
add("3b-16-with-eval-this-unchanged",
    "Control of 3.4 item 2: a direct eval under with keeps the caller's this (the with object supplying %eval%, or no eval\n"
    "// property at all); only an ordinary call's this is the with object.",
    "var o = { eval: eval, tag: 'o' };\n"
    "function f() { with (o) { return (eval('this') === o) + ':' + (eval('this') === globalThis); } }\n"
    "var p = { tag: 'p' };\n"
    "function g() { with (p) { return typeof eval('this.tag'); } }",
    "f() + ':' + g.call({ tag: 1 })")
add("3b-17-bridge-only-alias-global-eval",
    "DIAG (RB-2c review; residual R-3b-13): a block function whose Annex B alias the model refuses (a later let f in an\n"
    "// enclosing block) but the bridge admits, then a global-level direct eval makes the global f: 3a reads VisitProgram's\n"
    "// binding, 3b's Global answer the run-time lookup (globalVars first). 3b unpredicted.",
    "{ { function f() { return 1; } } let f; }\neval('{ function f() { return 2; } }');",
    "typeof f + ':' + f()")


def main(out):
    os.makedirs(out, exist_ok=True)
    for name, why, body, expr in S:
        p = os.path.join(out, name + ".js")
        text = HEAD.format(name=name) + "// " + why + "\n" + body + "\n" + 'print("' + name + ' => " + (' + expr + "));\n"
        with open(p, "x", encoding="utf-8") as fh:
            fh.write(text)
    print(len(S))


if __name__ == "__main__":
    main(sys.argv[1])
