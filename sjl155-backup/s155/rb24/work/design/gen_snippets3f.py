# RB-24 (SJL-15.5 B-1 redo), the designer of commit 3f, paper only: writes the 3f DRAFT snippets (rb24/snippets-3f/),
# their prediction table (rb24/work/design/predictions-3f.tsv) and the drafts' MANIFEST. Each draft is a Script printing one
# line "<name> => <value>" (devcheck-v13.py's form). Nothing here is a step input: the drafts are for the diag runs
# Q-155-118 drafts (diag budget 0 at RB-24), and every o3e column is the design's inference from code, not a run.
# Run (cwd rb24/work/design):  python3 -I -B gen_snippets3f.py [<node-answers.tsv>]
# With a node answers file (run-node.js's output over ../../snippets-3f) it checks that node's answer equals the
# "node expected" column on every row and exits 1 otherwise.
import hashlib, os, sys

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.normpath(os.path.join(HERE, "..", "..", "snippets-3f"))
HDR = ("// SJL-15.5 B-1 redo, commit 3f (stage RB-24, paper): a DRAFT snippet of design-3f.md section 7, not a step input.\n"
       "// Row: NE1. {what}\n")

# name, class, what, body ({N} is the name), node expected, predicted o3e, o3e basis, predicted 3f, direction
S = []
def add(*a):
    S.append(a)

add("3f-01-indirect-var-kinds", "DECISIVE",
    "Indirect-eval global code: var declarators of an anonymous function, arrow, async function and generator (V039's arm).",
    'var r = (0, eval)("var f1 = function () {}; var g1 = () => 1; var h1 = async function () {}; var i1 = function* () {}; [f1.name, g1.name, h1.name, i1.name].join()");\n'
    'print("{N} => " + r);\n',
    "f1,g1,h1,i1", ",,,", "inference, high: the root variable's Expression is a property index (VisitProgram L457-463), no JSVariable setter runs; VisitVariableDeclaration L80-81 clears nothing for a definition and names nothing; RECORDED analogue V039 '' (c3e-g/d/rows.tsv L242)",
    "f1,g1,h1,i1", "toward")
add("3f-02-indirect-logical", "DECISIVE",
    "Indirect-eval global code: ||=, &&= and ??= of a function, an arrow and a class to a root var (V041's arm).",
    'var r = (0, eval)("var b1 = 0; b1 ||= function () {}; var c1 = 1; c1 &&= () => 1; var d1; d1 ??= class {}; [b1.name, c1.name, d1.name].join()");\n'
    'print("{N} => " + r);\n',
    "b1,c1,d1", ",,", "inference, high: VisitAssignmentExpression L309 Assign(variable.Expression, right, op) over the root variable's property index, no naming call; RECORDED analogue V041 '' (L244)",
    "b1,c1,d1", "toward")
add("3f-03-with-var", "DECISIVE",
    "A var declarator inside with, whose object holds the name: the store goes to the object (VisitVariableDeclaration L121-148).",
    'var o3 = { f3: 1 };\nwith (o3) { var f3 = function () {}; }\n'
    'print("{N} => " + o3.f3.name + "|" + typeof f3);\n',
    "f3|undefined", "|undefined", "inference, medium: AssignWithObjectIdentifier stores on o3 (no setter); f3 itself stays undefined",
    "f3|undefined", "toward")
add("3f-04-dynamic-logical", "DECISIVE",
    "??= to a with-object property and to an undeclared global property: AssignIdentifier's compound arm (L557-587).",
    'var o4 = { a4: null };\nwith (o4) { a4 ??= function () {}; }\nglobalThis.u4 = null;\nu4 ??= () => 1;\n'
    'print("{N} => " + o4.a4.name + "|" + u4.name);\n',
    "a4|u4", "|", "inference, medium: no static slot (TryGetStaticIdentifierVariable false), the compound arm has no naming call",
    "a4|u4", "toward")
add("3f-05-eval-shadow", "DIAG",
    "= and ??= of a function to an outer name from a function with a direct eval in its parameters (ShadowAssign).",
    "var h5, h6;\n(function (p = eval('1')) { h5 = function () {}; h6 ??= function () {}; })();\n"
    'print("{N} => " + h5.name + "|" + h6.name);\n',
    "h5|h6", "h5|h6 (medium; the base run decides)", "inference, medium: the shadow forwards the write to the Script's var, whose store infers; no RECORDED analogue (review fix: class EXPECT -> DIAG)",
    "h5|h6", "unchanged, or toward if o3e's forwarded write does not infer (medium)")
add("3f-06-unchanged-sites", "EXPECT",
    "Forms whose answers 3f keeps: a parenthesised ??= target, a let in indirect-eval code, a plain = to a root var, a named function, a comma.",
    'var r = (0, eval)("var a7; (a7) ??= function () {}; let l7 = function () {}; var e7; e7 = function () {}; var z7 = function w7() {}; var y7 = (0, function () {}); [a7.name, l7.name, e7.name, z7.name, y7.name].join()");\n'
    'print("{N} => " + r);\n',
    ",l7,e7,w7,", ",l7,e7,w7,", "code: the paren arm clears (L292-312); a lexical JSVariable infers; L285-288 names; own name; the comma clears (L80-81)",
    ",l7,e7,w7,", "unchanged")
add("3f-07-k7-paren-destructuring", "EXPECT",
    "K7's second form: a parenthesised destructuring target with an anonymous default (no row; kept at 3f, R-3f-1).",
    "var a8, t8;\n[(a8) = function () {}] = [];\n({ k: (t8) = function () {} } = {});\n"
    'print("{N} => " + a8.name + "|" + t8.name);\n',
    "|", "a8|t8", "inference, medium: PrepareDestructuringInitializer (L1216-1227) tests only 'target is AstIdentifier'; the bridge keeps (a8) as the identifier with WasParenthesized; or the Script var's setter infers",
    "a8|t8", "unchanged (away from node, kept)")
add("3f-08-k7-jsc238", "EXPECT",
    "K7's first form (JSC-238): an anonymous class with a static computed member, by declarator and by assignment.",
    "var k9 = 'q', n9 = 'name';\nvar C9 = class { static [k9]() {} };\nvar D9; D9 = class { static [k9]() {} };\nvar E9 = class { static [n9]() {} };\n"
    'print("{N} => " + C9.name + "|" + D9.name + "|" + typeof E9.name);\n',
    "C9|D9|function", "C9|D9|function", "code: the declarator hint (VisitVariableDeclaration L63-64, CreateClass L696); the store renames the pending '' (JSVariable L22-45); a static name method overrides",
    "C9|D9|function", "unchanged")
add("3f-09-class-name-before-statics", "EXPECT",
    "An anonymous class whose static field reads this.name, at an assignment, an object value, a computed key and a declarator (R-3f-2).",
    "var C10; C10 = class { static n = this.name };\nvar o10 = { k: class { static n = this.name }, ['k' + 1]: class { static n = this.name } };\nvar D10 = class { static n = this.name };\n"
    'print("{N} => " + C10.n + "|" + o10.k.n + "|" + o10.k1.n + "|" + D10.n);\n',
    "C10|k|k1|D10", "|||D10", "code: CreateClass L696 takes the hint only from a declarator; other sites name after the statics ran",
    "|||D10", "unchanged (away from node, kept: NE1's 6 half)")
add("3f-10-store-inference", "DIAG",
    "Stores outside every named-evaluation site that o3e's binding setter may name (the model says nothing; 3f adds no clear).",
    "var r11; try { throw function () {}; } catch (e) { r11 = e.name; }\nvar arr11 = [function () {}]; var a11; a11 ??= arr11[0];\nvar v11; for (v11 of [function () {}]);\n"
    'print("{N} => " + r11 + "|" + a11.name + "|" + v11.name);\n',
    "||", "[open]", "open: a pending anonymous function reaching a JSVariable store is named by it (JSVariable L128-139); whether these stores are JSVariables is not read",
    "= o3e", "unchanged")
add("3f-11-object-and-fields", "EXPECT",
    "Object-literal values, methods, computed and symbol keys, __proto__ forms, class fields and accessors: gate from the model, name as today.",
    "var s12 = Symbol('d');\nvar o12 = { m: function () {}, n() {}, ['x' + 1]: () => 1, [s12]: function () {}, get g() { return 1; } };\n"
    "var p12 = Object.getPrototypeOf({ __proto__: function () {} });\nvar q12 = Object.getOwnPropertyDescriptor({ ['__proto__']: function () {} }, '__proto__').value;\n"
    "class C12 { static #m = function () {}; f = () => 1; __proto__ = function () {}; static pm() { return C12.#m.name; } }\nvar c12 = new C12();\n"
    'print("{N} => " + [o12.m.name, o12.n.name, o12.x1.name, o12[s12].name, Object.getOwnPropertyDescriptor(o12, "g").get.name, p12.name, q12.name, C12.pm(), c12.f.name, c12.__proto__.name].join());\n',
    "m,n,x1,[d],get g,,__proto__,#m,f,__proto__", "m,n,x1,[d],get g,,__proto__,#m,f,__proto__",
    "code: VisitObjectLiteral L56-69, L81-102, L227-231, L274-278, L411-423; CreateClass L574; RECORDED analogues: vectors ne1/0004, 0014, 0015, 0017, 0018 match at 3e",
    "m,n,x1,[d],get g,,__proto__,#m,f,__proto__", "unchanged")
add("3f-12-literal-keys", "DIAG",
    "Numeric and BigInt literal keys of object values and class fields: 3f keeps the compiler's own key strings (R-3f-3).",
    "var o13 = { 1e3: function () {}, 0x10: () => 1, .5: function () {} };\nclass C13 { 1e3 = function () {}; 1_0 = () => 1; 0x10n = function () {} }\nvar c13 = new C13();\n"
    'print("{N} => " + [o13[1000].name, o13[16].name, o13[0.5].name, c13[1000].name, c13[10].name, c13[16].name].join());\n',
    "1000,16,0.5,1000,10,16", "[open]", "open: GetLiteralPropertyKey and FormatLiteralPropertyName not read against the model's KeyName",
    "= o3e", "unchanged")
add("3f-13-direct-eval-global", "EXPECT",
    "A direct eval at the Script's top level: var and ??= (vectors ne1/0019-0021's arm).",
    "var r14 = eval('var f14 = function () {}; var a14; a14 ??= () => 1; f14.name + \"|\" + a14.name');\n"
    'print("{N} => " + r14);\n',
    "f14|a14", "f14|a14", "RECORDED analogue: vectors ne1/0019 and 0020 match at 3e (b1/c3e-g/d/rows.tsv)",
    "f14|a14", "unchanged")
# Added by the RB-24 fixer (design-3f 3.9, section 14): the model-soundness and predictions lenses' forms.
add("3f-14-for-head-temps", "DIAG",
    "A const C-style for head's declarator and a class assigned in a let head's update: the for-loop pass stores them through temporaries (design-3f 3.9 L6).",
    "var r15a, r15b, r15c;\nfor (const f15 = function () {}; ;) { r15a = f15.name; break; }\n"
    "for (const C15 = class { static n = this.name }; ;) { r15b = C15.name + '/' + C15.n; break; }\n"
    "for (let D15, i15 = 0; i15 < 2; D15 = class {}, i15++) { if (i15 === 1) r15c = D15.name; }\n"
    'print("{N} => " + r15a + "|" + r15b + "|" + r15c);\n',
    "f15|C15/C15|D15", "[open: a loop temporary's name]", "inference, medium-high (model-soundness lens): ForLoopPreparation L917-923 / L912-915 store the initialiser into a temporary named '<d>:<n>' (TemporaryName L178), whose JSVariable setter (or the hint, VisitVariableDeclaration L63-64) names it by that name; a let head's update is renamed (L1050) unless a function expression is detected, and its '=' arm names by identifier.Name.Value",
    "f15|C15/C15|D15", "toward (o3e: a temporary's name)")
add("3f-15-function-locals", "DECISIVE",
    "Ordinary function code: a non-captured var and a parameter held as plain JSValue locals (scalar replacement), declarator and logical arms; '=' and a captured var as guards (design-3f 3.9 L4).",
    "var r16a = (function () { var f16 = function () {}; var g16 = () => 1; var a16; a16 ??= function () {}; return [f16.name, g16.name, a16.name].join(); })();\n"
    "var r16b = (function (b16) { b16 ||= () => 1; return b16.name; })(0);\n"
    "var r16c = (function () { var e16; e16 = function () {}; return e16.name; })();\n"
    "var r16d = (function () { var c16 = function () {}; return (function () { return c16.name; })(); })();\n"
    'print("{N} => " + r16a + "|" + r16b + "|" + r16c + "|" + r16d);\n',
    "f16,g16,a16|b16|e16|c16", ",,||e16|c16", "inference, high (predictions lens): VisitBlock L160-238 makes a non-captured var a JSValue local whose Expression is the bare parameter (FastFunctionScope L918-960); VisitVariableDeclaration L121-148 then assigns with no naming call, and the logical arm L320-323 likewise; the '=' arm names explicitly (L282-288); a captured var is a JSVariable",
    "f16,g16,a16|b16|e16|c16", "toward")
add("3f-16-direct-eval-in-function", "DIAG",
    "Direct eval inside a sloppy function: a var new to the function and a ??= to the function's own var (design-3f 3.9 L3).",
    "var r17a = (function () { eval('var f17 = function () {}'); return f17.name; })();\n"
    "var r17b = (function () { var a17; eval('a17 ??= function () {}'); return a17.name; })();\n"
    'print("{N} => " + r17a + "|" + r17b);\n',
    "f17|a17", "[open]", "inference, medium: an eval var takes the root-variable route (VisitVariableDeclaration L43-45) unless the eval uses the function's local var environment (DirectEvalSupport L308, L342); the route's Expression is a context index for a name new to the function (VisitProgram L455-468) and the function's JSVariable for a name it holds (L446-453): r17a '' or 'f17', r17b 'a17'",
    "f17|a17", "toward where o3e gives ''")
add("3f-17-static-name-field", "DECISIVE",
    "An anonymous class whose static name field is '' or an object: the explicit name's HasPlaceholderName test (design-3f R-3f-7; the one listed move away).",
    "var r18 = (0, eval)(\"var a18; a18 ??= class { static name = '' }; var b18 = class { static name = '' }; JSON.stringify([a18.name, b18.name])\");\n"
    "var n18 = 0;\nvar C18 = class { static name = { toString() { n18++; return 'x'; } } };\n"
    'print("{N} => " + r18 + "|" + n18 + "|" + typeof C18.name);\n',
    '["",""]|0|object', '["",""]|1|object', "inference, medium (model-soundness lens): HasPlaceholderName (R/JSVariable.cs L24-45) reads the own name and calls its ToString before the pending test; a class made with className '' is pending (JSFunction L540/L573); the static field's '' looks like a placeholder; the Script var's setter calls ToString once",
    '["a18",""]|2|object', "away (R-3f-7): a18 named against the specification; one more ToString call per declarator or logical arm")

def main():
    node = {}
    if len(sys.argv) > 1:
        for line in open(sys.argv[1], encoding="utf-8"):
            name, _, out = line.rstrip("\n").partition("\t")
            node[name] = out
    os.makedirs(OUT, exist_ok=True)
    rows = ["name\tclass\tnode expected\tpredicted o3e\to3e basis\tpredicted 3f\tdirection (3f against o3e, read against node)\tnode run"]
    sums = []
    bad = 0
    for name, cls, what, body, nexp, po3e, basis, p3f, direction in S:
        text = HDR.format(what=what) + body.replace("{N}", name)
        path = os.path.join(OUT, name + ".js")
        with open(path, "w", encoding="utf-8", newline="\n") as f:
            f.write(text)
        sums.append(hashlib.sha256(text.encode("utf-8")).hexdigest() + "  " + name + ".js")
        got = node.get(name)
        mark = "-"
        if got is not None:
            want = name + " => " + nexp
            mark = "equal" if got == want else "DIFFERS: " + got
            if got != want:
                bad += 1
        rows.append("\t".join([name, cls, nexp, po3e, basis, p3f, direction, mark]))
    with open(os.path.join(OUT, "MANIFEST.sha256"), "w", encoding="utf-8", newline="\n") as f:
        f.write("\n".join(sums) + "\n")
    with open(os.path.join(HERE, "predictions-3f.tsv"), "w", encoding="utf-8", newline="\n") as f:
        f.write("\n".join(rows) + "\n")
    print("drafts %d, node rows %d, differ %d" % (len(S), len(node), bad))
    return 1 if bad else 0

sys.exit(main())
