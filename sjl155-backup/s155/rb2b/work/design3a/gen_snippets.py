# RB-2b (SJL-15.5 B-1 redo), paper only, 2026-12-11: writes commit 3a's D1/D2 snippets [S] into rb2b/snippets-3a/.
# Run: python3 -I gen_snippets.py <transcript-extract.txt> <out-dir>
# y04's program text is cut mechanically from transcript line 1024 ("(text: " ... " f();) answers") and asserted;
# every other snippet is a new text of this stage, written from the merged words, the model's documented readings and
# this design's mechanisms (design-3a.md section 5), never from a window-1 probe's name or text.
# Revised by RB-2b's fixer (2026-12-11, after the three-lens review; [S]): 3a-01's wording of its source; 3a-18 catches its
# read; 3a-24 holds by the holder clause alone; 3a-26's indirect eval is not in tail position; 3a-33 to 3a-38 are new.
# 3a-01 to 3a-08 (y04's text or edits of it) are CONDITIONAL on Q-155-59 (RB-2b's #2): rows3a.py hashes
# them into MANIFEST-y04-conditional.sha256, apart from MANIFEST.sha256.
# Fix round 2 (2026-12-11): the session numbered RB-2b's three questions Q-155-58 to Q-155-60 (NEXT_Q Q-155-57 is RB-1b's);
# only 3a-01's comment changes.
# Fix round 3 (2026-12-11, after the second review, [S]): 3a-39 to 3a-51 are new (group M: the shapes the second review
# found untraced: clause 2's existing-declaration controls, a holder under an arrow's eval boundary, `with`, an arrow with
# parameter expressions meeting its own parameter, eval code's top level, an eval boundary inside a holder); no earlier
# snippet changes.
# RB-2 close-out (2026-12-11, [S]): answer 102a (Q-155-59, "Yes, as named") puts 3a-01 to 3a-08 in the step-d snippet
# set before RB-4; 3a-01's comment cites 102a instead of "CONDITIONAL on Q-155-59"; only 3a-01's comment changes.
import hashlib, os, sys

tx, out = sys.argv[1], sys.argv[2]
with open(tx, encoding='utf-8') as fh:
    lines = fh.read().split('\n')
l1024 = lines[1023]
i = l1024.index('(text: ') + len('(text: ')
j = l1024.index(' f();) answers') + len(' f();')
Y04 = l1024[i:j]
assert Y04 == ('function f() { return (() => { var h = () => { var g = () => eval("typeof arguments"); var b = g(); '
               '{ function arguments() {} } return b + ":" + g(); }; { function arguments() {} } return h(); })(); } f();')
assert hashlib.sha256(Y04.encode()).hexdigest()  # recorded in design-3a.md 5.2

HDR = '// SJL-15.5 B-1 redo, commit 3a snippet {name} [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.\n'


def js_str(s):
    return '"' + s.replace('\\', '\\\\').replace('"', '\\"') + '"'


S = {}
# --- Y: y04 and the diagnostics the y04-trace workflow describes (transcript L1024; their texts other than y04's are LOST,
#     so these are re-derived from the one-line descriptions) ---
S['3a-01-y04'] = ('// y04-eval-read-nested-gated.js\'s program text as transcript L1024 quotes it (byte-equality with the lost file cannot\n'
                  '// be proven), run as a Script; then print. In the step-d snippet set by answer 102a (Q-155-59).\n'
                  + Y04 + '\nprint(f());\n')
S['3a-02-y04-indirect'] = ('// diag-11\'s description ("indirect eval of y04"): y04\'s text as global code of an indirect eval.\n'
                           'var src = ' + js_str(Y04) + ';\nprint((0, eval)(src));\n')
S['3a-03-y04-direct-top'] = ('// diag-18\'s description ("y04 as direct eval at a Script\'s top level").\n'
                             'var src = ' + js_str(Y04) + ';\nprint(eval(src));\n')
S['3a-04-y04-args'] = ('// diag-16\'s description ("f(7,8)"; c3a2 answered object2:function): the first read shows which binding it reached.\n'
                       'function f() { return (() => { var h = () => { var g = () => eval("typeof arguments === \'object\' ? \'object\' + arguments.length : typeof arguments"); '
                       'var b = g(); { function arguments() {} } return b + ":" + g(); }; { function arguments() {} } return h(); })(); }\nprint(f(7, 8));\n')
S['3a-05-y04-outer-reads'] = ('// diag-01/12\'s description ("outer arrow also reads typeof arguments itself"), the read before its block.\n'
                              'function f() { return (() => { var own = typeof arguments; var h = () => { var g = () => eval("typeof arguments"); var b = g(); '
                              '{ function arguments() {} } return b + ":" + g(); }; { function arguments() {} } return own + "|" + h(); })(); }\nprint(f());\n')
S['3a-06-y04-h-plain'] = ('// diag-02/13\'s description ("h has no block function").\n'
                          'function f() { return (() => { var h = () => { var g = () => eval("typeof arguments"); var b = g(); '
                          'return b + ":" + g(); }; { function arguments() {} } return h(); })(); }\nprint(f());\n')
S['3a-07-y04-eval-in-h'] = ('// diag-03/14\'s description ("eval in h").\n'
                            'function f() { return (() => { var h = () => { var b = eval("typeof arguments"); '
                            '{ function arguments() {} } return b + ":" + eval("typeof arguments"); }; { function arguments() {} } return h(); })(); }\nprint(f());\n')
S['3a-08-y04-g-no-eval'] = ('// diag-04/15\'s description ("g reads without eval").\n'
                            'function f() { return (() => { var h = () => { var g = () => typeof arguments; var b = g(); '
                            '{ function arguments() {} } return b + ":" + g(); }; { function arguments() {} } return h(); })(); }\nprint(f());\n')
# --- K: the block-function arguments binding (RS2 Dynamic/BlockFunction; K14's family, from the merged words and the
#     model's DynamicReason.BlockFunction text, F/SemanticModel.cs L1160-1166 at 783e5759) ---
S['3a-09-arrow-keeps-enclosing'] = ('// An arrow\'s block function arguments creates the binding in the arrow\'s own VariableEnvironment (B.3.2.1).\n'
                                    'function f() { var g = () => { { function arguments() {} } return typeof arguments; }; var r = g(); '
                                    'return r + "|" + typeof arguments; }\nprint(f(1));\n')
S['3a-10-arrow-at-program'] = ('// The same arrow at a Script\'s top level: no global arguments is made.\n'
                               'var r = (() => { { function arguments() {} } return typeof arguments; })();\nprint(r + "|" + typeof arguments);\n')
S['3a-11-arrow-write-before'] = ('// Before the block runs, an assignment in the arrow reaches the enclosing function\'s binding.\n'
                                 'function f() { var g = () => { arguments = 5; { function arguments() {} } return typeof arguments; }; var r = g(); '
                                 'return r + "|" + typeof arguments; }\nprint(f());\n')
S['3a-12-nonsimple-param-closure'] = ('// A function with parameter expressions: the block function creates arguments in the separate VariableEnvironment;\n'
                                      '// a parameter closure keeps the parameters\' environment\'s arguments object.\n'
                                      'function f(a = () => typeof arguments) { { function arguments() {} } return a() + "|" + typeof arguments; }\nprint(f());\n')
S['3a-13-arrow-before-after'] = ('// Control: inside the arrow, before its block the enclosing arguments object, after it the function.\n'
                                 'function f() { var g = (a) => { var before = typeof arguments; { function arguments() {} } '
                                 'return before + "|" + typeof arguments; }; return g(1); }\nprint(f());\n')
S['3a-14-function-copy-out'] = ('// Control (Static: the model\'s alias is the Arguments binding, answer 53b): a simple function\'s copy-out.\n'
                                'function f() { var before = typeof arguments; { function arguments() {} } '
                                'return before + "|" + typeof arguments + "|" + eval("typeof arguments"); }\nprint(f());\n')
S['3a-15-escape-closure'] = ('// RS2 escape (77a: c3a3-10/11, predates patch 03), re-derived [S]: a closure that outlives the holder\'s frame.\n'
                             'function f() { var mk = () => { { function arguments() {} } return () => eval("typeof arguments"); }; '
                             'var k = mk(); return k(); }\nprint(f());\n')
# --- F: the arrow's direct eval (FF5's arrow, V015's shape; RS2 Dynamic/SloppyDirectEval; rule (b) registration) ---
S['3a-16-arrow-eval-var-local'] = ('// FF5: a direct eval in an arrow declares its var in the arrow\'s own VariableEnvironment (V015\'s shape:\n'
                                   '// the arrow names x only inside eval code, so no eval shadow is made for it).\n'
                                   'var x = "g"; function f() { var x = 1; var g = () => { eval("var x = 2"); return eval("x"); }; '
                                   'return g() + ":" + x; }\nprint(f());\n')
S['3a-17-arrow-eval-arguments'] = ('// 74a: an arrow\'s arguments under its own sloppy direct eval (Dynamic/SloppyDirectEval).\n'
                                   'function f() { var g = () => { eval("var arguments = 1"); return typeof arguments; }; '
                                   'return g() + ":" + typeof arguments; }\nprint(f(1));\n')
S['3a-18-arrow-eval-closure'] = ('// An arrow\'s eval-declared var read by a closure after the arrow returned; not visible outside the arrow.\n'
                                 '// At 3a: residual R-3a-1 [S] of this design (the name is declared nowhere outside, so no shadow keeps it).\n'
                                 'function f() { var g = () => { eval("var y = 3"); return () => y; }; var k = g(); var a; '
                                 'try { a = k(); } catch (e) { a = e.name; } return a + ":" + typeof y; }\nprint(f());\n')
# --- C: controls whose answer 3a must not move ---
S['3a-19-function-eval-var'] = ('// Control (V012\'s shape): a function\'s direct eval declares its var in the function.\n'
                                'var x = "outer"; function f() { eval(\'var x = "inner"\'); return x; }\nprint(f() + "|" + x);\n')
S['3a-20-strict-arrow-eval'] = ('// Control: strict eval code keeps its own variable environment.\n'
                                'function f() { "use strict"; var g = () => { eval("var z = 1"); return typeof z; }; return g(); }\nprint(f());\n')
S['3a-21-arrow-param-eval'] = ('// Control (test262 eval-code/direct/arrow-fn-* shape): an arrow\'s parameter eval declares arguments.\n'
                               'const f = (p = eval("var arguments = \'param\'"), q = () => arguments) => arguments;\nprint(f() + "|" + typeof arguments);\n')
S['3a-22-with-eval'] = ('// Control (V018\'s shape through an eval): with stays the run-time lookup at 3a.\n'
                        'var o = { x: "o" }; function f() { var x = "f"; with (o) { return eval("x"); } }\nprint(f());\n')
S['3a-23-eval-shadow-param'] = ('// Control: a parameter eval\'s var (the existing eval-shadow lowering).\n'
                                'var y = "outer"; function f(p = eval("var y = \'param\'"), q = () => y) { return q() + "|" + y; }\nprint(f() + "|" + y);\n')
# --- R: residual shapes re-derived [S] from the surviving names and this design's mechanisms (the lost snippets are LOST) ---
S['3a-24-tail-depth'] = ('// Residual R-3a-2 [S] of this design: deep tail recursion in a frame M5 holds, here by the holder clause alone (g has\n'
                         '// no direct eval of its own; the eval stands in a nested arrow). 77a\'s "X3-K tail form c3a3-07 (made by patch 03)" is\n'
                         '// [LOST]; that this is its kind is an inference.\n'
                         'function run() { var g = (n) => { { function arguments() {} } if (n === 0) return (() => eval("typeof arguments"))(); return g(n - 1); }; '
                         'return g(100000); }\nvar r; try { r = run(); } catch (e) { r = e.name; }\nprint(r);\n')
S['3a-25-program-walk'] = ('// Program-scope walk (77a: c3a3-13, predates patch 03), re-derived [S]: an indirect eval run while a holder\'s frame is live.\n'
                           'function f() { var g = () => { { function arguments() {} } var r = (0, eval)("typeof arguments"); return r; }; return g(); }\nprint(f());\n')
S['3a-26-program-walk-base'] = ('// Control for the same walk at the base: a function\'s eval-declared var and an indirect eval it then calls.\n'
                                '// The indirect eval is not in tail position, so f\'s frame is live when it runs.\n'
                                'function f() { eval("var q = 1"); var r = (0, eval)("typeof q"); return r; }\nprint(f());\n')
S['3a-27-program-walk-tail'] = ('// Program-scope walk (77a: c3a3-12, made by patch 03), re-derived [S]: the indirect eval in tail position of a held holder.\n'
                                'function f() { var g = () => { { function arguments() {} } if (0) eval(""); return (0, eval)("typeof arguments"); }; return g(); }\nprint(f());\n')
S['3a-32-arrow-eval-shadowed'] = ('// Control: the same arrow naming x in its own code (the existing eval-shadow lowering already places the var).\n'
                                   'var x = "g"; function f() { var x = 1; var g = () => { eval("var x = 2"); return x; }; '
                                   'return g() + ":" + x; }\nprint(f());\n')
# --- N: added by RB-2b's fixer [S] (review of 2026-12-11): shapes the review found the first draft missed ---
S['3a-33-holder-own-eval'] = ('// A holder that is also its own sloppy-eval boundary: one arguments binding (the eval shadow is the created cell).\n'
                              'function f() { var g = () => { var b = typeof arguments; eval(""); { function arguments() {} } return b + "|" + typeof arguments; }; '
                              'return g(); }\nprint(f());\n')
S['3a-34-arrow-param-closure'] = ('// K1\'s "arrow with non-simple parameters" and K14: a parameter closure of a holder arrow keeps the enclosing\n'
                                  '// arguments; the body reads the created binding after the block.\n'
                                  'function f() { var g = (a = () => typeof arguments) => { { function arguments() {} } return a() + "|" + typeof arguments; }; '
                                  'return g(); }\nprint(f());\n')
S['3a-35-param-arrow-body-eval'] = ('// Rule (b) by the arrow\'s own position: an eval in the body of an arrow that stands in a parameter initialiser.\n'
                                    'function f(p = () => { eval("var x = 1"); return x; }) { return p() + ":" + typeof x; }\nprint(f());\n')
S['3a-36-tail-frame-eval-var'] = ('// M5\'s rule-(b) clause: an arrow whose eval declared into its frame tail-calls an arrow whose eval reads the var.\n'
                                  'function f() { var g = () => { eval("var x = 2"); var h = () => eval("x"); return h(); }; return g(); }\nprint(f());\n')
S['3a-37-arrow-tail-depth'] = ('// Residual R-3a-2 [S] of this design, by M5\'s rule-(b) clause alone: a sloppy arrow with its own direct eval (no\n'
                               '// block function) in deep tail recursion.\n'
                               'function run() { var g = (n) => { if (n === 0) return eval("n"); return g(n - 1); }; return g(100000); }\n'
                               'var r; try { r = run(); } catch (e) { r = e.name; }\nprint(r);\n')
S['3a-38-param-named-arguments'] = ('// Control: an arrow parameter named arguments; its block function has no alias (B.3.2.1), so the arrow is no holder.\n'
                                    'function f() { var g = (arguments) => { { function arguments() {} } return eval("typeof arguments"); }; return g(5); }\nprint(f());\n')
# --- M: added at fix round 3 [S] (the second review, 2026-12-11): shapes 3.2, 3.3 and 3.5 now trace ---
S['3a-39-arrow-var-arguments'] = ('// Control (no holder): an arrow\'s own var arguments is the block function\'s alias (kind Var, not BlockFunctionAlias).\n'
                                  'function f() { return (() => { var r = typeof arguments; var arguments; { function arguments() {} } '
                                  'return r + "|" + typeof arguments; })(); }\nprint(f(1));\n')
S['3a-40-arrow-top-function-arguments'] = ('// Control (no holder): an arrow\'s top-level function arguments is the block function\'s alias (kind Function).\n'
                                           'function f() { return (() => { var r = typeof arguments; { function arguments() {} } '
                                           'return r + "|" + typeof arguments; function arguments() { return 1; } })(); }\nprint(f(1));\n')
S['3a-41-nonsimple-var-arguments'] = ('// Control (no holder): a function with parameter expressions and a body var arguments (alias kind Var).\n'
                                      'function f(a = 0) { var r = typeof arguments; var arguments; { function arguments() {} } '
                                      'return r + "|" + typeof arguments; }\nprint(f(1));\n')
S['3a-42-holder-under-arrow-eval'] = ('// A holder inside an arrow whose own eval declares arguments: before its block the holder reads that binding.\n'
                                      'function f() { return (() => { eval("var arguments = 1"); return (() => { var r = typeof arguments; '
                                      '{ function arguments() {} } return r + "|" + typeof arguments; })(); })(); }\nprint(f(9));\n')
S['3a-43-arrow-eval-reads-past-holder'] = ('// The same arrow reads arguments itself after a nested holder has run.\n'
                                           'function f() { return (() => { eval("var arguments = 1"); var h = () => { var r = typeof arguments; '
                                           '{ function arguments() {} } return r; }; return h() + "|" + typeof arguments; })(); }\nprint(f(9));\n')
S['3a-44-holder-param-eval'] = ('// A holder arrow whose parameter initialiser\'s eval declares arguments (the calleeEnv binding, FDI step 19).\n'
                                'function f() { return ((a = eval("var arguments = 1")) => { var r = typeof arguments; '
                                '{ function arguments() {} } return r + "|" + typeof arguments; })(); }\nprint(f(9));\n')
S['3a-45-arrow-eval-arguments-with'] = ('// An arrow\'s eval declares arguments; the arrow reads it under a with whose object lacks it.\n'
                                        'function f() { return (() => { eval("var arguments = 1"); with ({}) { return typeof arguments; } })() '
                                        '+ "|" + typeof arguments; }\nprint(f(9));\n')
S['3a-46-holder-with-read'] = ('// A holder arrow reads arguments under a with whose object lacks it, after its block.\n'
                               'function f() { var o = {}; return (() => { { function arguments() {} } with (o) { return typeof arguments; } })(); }\n'
                               'print(f(9));\n')
S['3a-47-arrow-eval-var-with'] = ('// An arrow\'s eval var read under a with (resolved at run time); the enclosing var is untouched.\n'
                                  'function f() { var x = 0; return (() => { eval("var x = 1"); with ({}) { return x; } })() + "|" + x; }\nprint(f());\n')
S['3a-48-arrow-param-expr-own-param'] = ('// An arrow with parameter expressions: its body eval\'s var a meets its own parameter (FDI step 28, FF4\'s row).\n'
                                         'var h = (a = 1, g = () => a) => { eval("var a = 2"); return a + ":" + g(); };\nprint(h());\n')
S['3a-49-function-param-expr-own-param'] = ('// Control (a base answer 3a keeps): the same shape in a non-arrow function.\n'
                                            'function f(a = 1, g = () => a) { eval("var a = 2"); return a + ":" + g(); }\nprint(f());\n')
S['3a-50-eval-code-holder'] = ('// A holder arrow at the top level of a direct eval\'s code: its outer is the caller\'s binding, which 3a cannot name.\n'
                               'function f() { return eval("(() => { var r = typeof arguments; { function arguments() {} } return r + \'|\' + typeof arguments; })()"); }\n'
                               'print(f(1));\n')
S['3a-51-eval-arrow-in-holder'] = ('// An eval boundary inside a holder: the inner arrow\'s arguments reaches the holder\'s binding through its own.\n'
                                   'function f() { var h = () => { var g = () => { eval(""); return typeof arguments; }; var b = g(); '
                                   '{ function arguments() {} } return b + "|" + g(); }; return h(); }\nprint(f(1));\n')
# --- W: the walk and the offset map (74a's map, H-1 to H-5) ---
S['3a-28-walk-forms'] = ('// The typed walk over every common form (classes, private names, static blocks, generators, async, templates,\n'
                         '// optional chains, labels, destructuring, spread, for-in/of, switch, try, regexp, new.target, tagged templates).\n'
                         'var out = [];\n'
                         'class A { #p = 1; static s = 2; static { out.push(A.s); } get p() { return this.#p; } *gen() { yield 3; } async am() { return 4; } }\n'
                         'var a = new A(); out.push(a.p, [...a.gen()][0]);\n'
                         'var o = { k: { m: 5 } }; out.push(o?.k?.m, o?.z?.m);\n'
                         'lbl: for (var i of [6, 7]) { for (var j in { u: 1 }) { out.push(i); continue lbl; } }\n'
                         'var { p: [q, ...rest] = [8, 9] } = {}; out.push(q, rest.length);\n'
                         'function T(s, ...v) { return s.raw[0] + v.length; } out.push(T`x${1}y`);\n'
                         'switch (out.length) { case 0: break; default: out.push(/a+/g.test("aa")); }\n'
                         'try { null.f; } catch ({ name }) { out.push(name); } finally { out.push("fin"); }\n'
                         'function N() { return new.target === N; } out.push(new N() instanceof N);\n'
                         'var arrow = async (z = 1) => z; out.push(typeof arrow);\n'
                         'print(out.join(","));\n')
S['3a-29-for-let-eval'] = ('// H-1: the for-loop pass reuses a real token\'s offset for its temporaries; a direct eval reads the per-iteration binding.\n'
                           'var r = []; for (let i = 0; i < 3; i++) { r.push(() => eval("i")); }\nprint(r.map(function (g) { return g(); }).join());\n')
S['3a-30-async-arrow-eval'] = ('// H-5 and F-3a-7: an async arrow (no frame-pop try, a heap frame) with its own direct eval.\n'
                               'var g = async (a) => { eval("var w = a"); return w + ":" + typeof w; };\ng(4).then(function (v) { print(v); });\n')
S['3a-31-async-arrow-holder'] = ('// F-3a-7: an async arrow holding a block function arguments, read through its own eval.\n'
                                 'var h = async () => { { function arguments() {} } return eval("typeof arguments"); };\nh().then((v) => print(v + "|" + typeof arguments));\n')

os.makedirs(out, exist_ok=True)
for name, body in S.items():
    assert body.count('print(') == 1, name
    body = body.replace('print(', 'print("' + name + ' => " + ', 1)
    with open(os.path.join(out, name + '.js'), 'w', encoding='utf-8', newline='\n') as fh:
        fh.write(HDR.format(name=name) + body)
print(len(S), 'snippets; y04 text sha256', hashlib.sha256(Y04.encode()).hexdigest())
