# The B-1 probe definitions of the SJL-15.5 B-1 redo (stage RB-1b, written 2026-12-11, paper; node 22 answers).
# One tuple per probe: (id, source, purpose, basis, expected_from, held). expected_from is "node" (node 22's answer)
# or "edition:<answer>" (the edition's answer, from the pinned test262 or the specification's text, where node 22
# departs from it). held=True: not in the run set; held for Q-155-57 (drafted, not decided), with the edition's answer
# and node 22's beside it. Every probe of the run set takes node 22's answer.
# [S] 2026-12-11 (RB-2c, after answer 100a to Q-155-57, "Add the pinned one"): every run-set probe takes node 22's
# answer except the ids in IN_SET_EDITION; de3-param-initialiser-var-arguments
# joins the run set at the edition's answer "SyntaxError" (pinned test262@ccaac100), node 22's answer beside it in
# manifest.tsv, read MATCH/DIFF under 99a; the other five stay held (100a). Pre-change copies: work/pre-rb2c-100a/.

# Run-set probes taking the edition's answer, each by a named owner answer.
IN_SET_EDITION = {"de3-param-initialiser-var-arguments": "100a"}
# Every source is run as bundle sjl-15-001's probes are: prelude.js + one tt(id, source) line + epilogue.js, the
# source compiled by an indirect eval (global code), its first statement setting __reached.
# No id or source is a window-1 probe's name or text: they are written from the designs, the correspondence rows, the
# predeclared list (sections 6 and 7), the 2026-12-04b dated file's item 4 and the specification (work/window1-check.py
# records the check).

P = []
# "expected from" for a held probe (RB-1b's fixer, on the probes review): where the edition's answer comes from.
FROM = {
    "de3-catch-destructured-in-function": "read from the specification's text only (B.3.4); no test262@ccaac100 file asserts it",
    "de3-param-initialiser-var-arguments": "pinned: test262@ccaac100 test/language/eval-code/direct/func-expr-no-pre-existing-arguments-bindings-are-present-declare-arguments.js",
    "ff6-static-block-arguments": "read from the specification's text only (PerformEval with ClassStaticBlockDefinitionEvaluation); no test262@ccaac100 file asserts it",
    "pn1-heritage-own-name": "read from the specification's text only (ClassDefinitionEvaluation); test262@ccaac100 pins only the static form, which node 22 refuses too, not this direct-eval form",
    "blockargs-arrow-non-simple": "from answer 32's merged words and B.3.2.1; the reference likely answers node's (BridgeScopes.cs L29 at 783e5759 skips arguments only in a non-arrow function) [inference]",
    "blockargs-arrow-simple": "from answer 32's merged words and B.3.2.1; the reference likely answers node's (BridgeScopes.cs L29 at 783e5759 skips arguments only in a non-arrow function) [inference]",
}


def p(i, src, purpose, basis, exp="node", held=False):
    P.append((i, src, purpose, basis, exp, held))


# ---- DE3: eval code's caller records, the indirect eval's empty list (V046), parenthesised and optional callees ----
p("de3-indirect-block-let",
  "__reached = true; var r = 'none'; { let a; try { eval('var a;'); } catch (e) { r = e.name; } } r",
  "V046 kind: a direct eval in an indirect eval's code (global code, caller list empty, not none) declares a var past a block's let of that code: EA0007",
  "design-1-1c 3.3 (V046; readings (h), (n)); decision 9(a); 8.1 step d (predicted to the edition's answer from commit 1)")
p("de3-indirect-nested-direct",
  "__reached = true; let b; var r = 'none'; try { eval(\"eval('var b;')\"); } catch (e) { r = e.name; } r",
  "V046 kind through a constant nested direct eval (TryGetNestedDirectEvalText passes the outer call's records): EA0007",
  "design-1-1c 3.3 (TryGetNestedDirectEvalText; V046); decision 9(a)")
p("de3-indirect-no-conflict",
  "__reached = true; let c; eval('var d = 4;'); typeof d",
  "the empty caller list refuses nothing that does not conflict: a direct eval's var in an indirect eval's code reaches the global variable environment",
  "design-1-1c 3.3 (empty list, not null); decision 9(a)")
p("de3-function-indirect-inner-ok",
  "__reached = true; function f() { let g; return (0, eval)(\"let h; var r = 'ok'; try { eval('var g;'); } catch (e) { r = e.name; } r\"); } f()",
  "an indirect eval called in a function: its code's direct eval sees the indirect code's records only, not the function's let",
  "design-1-1c 3.3 (V046: the indirect eval's own records, then none); decision 9(a)")
p("de3-function-indirect-inner-conflict",
  "__reached = true; function f() { let g; return (0, eval)(\"let h; var r = 'ok'; try { eval('var h;'); } catch (e) { r = e.name; } r\"); } f()",
  "the same, the direct eval's var against the indirect code's own let: EA0007",
  "design-1-1c 3.3 (V046); decision 9(a)")
p("de3-catch-simple-in-function",
  "__reached = true; function f() { try { throw 1; } catch (x) { eval('var x = 3;'); return x; } } f()",
  "a var of eval code may name a simple catch parameter (B.3.4), in a function body",
  "decision 9(a) (catch parameter, simple: accepted, Annex B.3.4); row DE3")
p("de3-catch-destructured-in-function",
  "__reached = true; function f() { try { throw [1]; } catch ([x]) { try { eval('var x = 3;'); } catch (e) { return e.name; } return x; } } f()",
  "a var of eval code naming a destructured catch parameter (K4's flagged difference)",
  "decision 9(a) (destructured catch: 'recorded with both answers, a move there read under K4's entry'); K4 (predeclared list section 7); edition: B.3.4's replacement of EvalDeclarationInstantiation step 3.d.i.2.a.i (a Catch clause's environment, whatever the parameter's form), read on paper; no test262@ccaac100 file asserts it; node 22 refuses it",
  "edition:3", True)
p("de3-param-initialiser-var-arguments",
  "__reached = true; var r; try { r = String((function (a = eval('var arguments; 2')) { return a; })()); } catch (e) { r = e.name; } r",
  "K13's shape: a var arguments by a direct eval in a sloppy function's parameter initialiser (EvalDeclarationInstantiation meets the parameters' environment)",
  "decision 9(a) (K13's shape); design-2 2.2 (K13, PR-155-21: EA0007's; no move predicted); edition: test262@ccaac100 test/language/eval-code/direct/func-expr-no-pre-existing-arguments-bindings-are-present-declare-arguments.js (assert.throws SyntaxError); answer 100a (Q-155-57): in the run set at the edition's answer, read MATCH/DIFF under 99a",
  "edition:\"SyntaxError\"", False)
p("de3-paren-eval-reads-local",
  "__reached = true; function f() { var x = 'local'; return (eval)('x'); } f()",
  "a parenthesised callee is a direct eval and reads the caller's binding (the map's key rule: the Identifier inside the parentheses)",
  "design-1-1c 3.3 (key rule; T053160's shape); decision 9(a); K5 (no row beyond FF5's arrow)")
p("de3-paren-paren-eval-declares",
  "__reached = true; function f() { ((eval))('var y = 2;'); return typeof y; } f()",
  "two pairs of parentheses: still a direct eval, its var in the function's variable environment",
  "design-1-1c 3.3 (every ParenthesizedExpression unwrapped); decision 9(a)")
p("de3-paren-eval-strict",
  "__reached = true; function f() { 'use strict'; (eval)('var z = 3;'); return typeof z; } f()",
  "a parenthesised direct eval in strict code keeps its var in its own environment",
  "design-1-1c 3.3 (key rule); decision 9(a)")
p("de3-optional-eval-is-indirect",
  "__reached = true; function f() { var w = 'local'; return eval?.('typeof w'); } f()",
  "an optional call of eval is never a direct eval (the compiler's coalesce guard is the model's 'not optional')",
  "design-1-1c 3.3 (shapes that do not reach the direct-eval branch)")

# ---- FF6: the four inherited flags from the caller's model (parse decisions only: 'if (0)' never runs the construct) ----
p("ff6-field-direct-arguments",
  "__reached = true; var r; class C { f = eval('if (0) arguments; \"ok\"'); } try { r = new C().f; } catch (e) { r = e.name; } r",
  "a direct eval in a field initialiser may not contain arguments (PerformEval, inClassFieldInitializer)",
  "design-1-1c 3.3 FF6 (InClassFieldInitializer); decision 9(b); 8.1 e-class reach")
p("ff6-field-direct-newtarget",
  "__reached = true; var r; class C { f = eval('if (0) new.target; \"ok\"'); } try { r = new C().f; } catch (e) { r = e.name; } r",
  "a field initialiser is a function for PerformEval: new.target is allowed in its eval",
  "design-1-1c 3.3 FF6 (InFunction for FieldInitializer); decision 9(b)")
p("ff6-field-direct-super-property",
  "__reached = true; var r; class C { f = eval('if (0) super.x; \"ok\"'); } try { r = new C().f; } catch (e) { r = e.name; } r",
  "a field initialiser is a method for PerformEval: a super property is allowed in its eval",
  "design-1-1c 3.3 FF6 (InMethod for FieldInitializer); decision 9(b)")
p("ff6-field-direct-super-call",
  "__reached = true; var r; class C extends Object { f = eval('if (0) super(); \"ok\"'); } try { r = new C().f; } catch (e) { r = e.name; } r",
  "a field initialiser of a derived class is no constructor: a super call in its eval is refused",
  "design-1-1c 3.3 FF6 (InDerivedConstructor false); decision 9(b)")
p("ff6-field-arrow-arguments",
  "__reached = true; var r; class C { f = () => eval('if (0) arguments; \"ok\"'); } try { r = new C().f(); } catch (e) { r = e.name; } r",
  "an arrow inside a field initialiser takes the initialiser's flags (GetThisEnvironment passes arrows): arguments refused",
  "design-1-1c 3.3 FF6 (innermost non-arrow function); decision 9(b); section 10 risk 1")
p("ff6-field-arrow-newtarget",
  "__reached = true; var r; class C { f = () => eval('if (0) new.target; \"ok\"'); } try { r = new C().f(); } catch (e) { r = e.name; } r",
  "the same arrow: new.target allowed",
  "design-1-1c 3.3 FF6; decision 9(b)")
p("ff6-field-indirect-arguments",
  "__reached = true; var r; class C { f = (0, eval)('if (0) arguments; \"ok\"'); } try { r = new C().f; } catch (e) { r = e.name; } r",
  "an indirect eval in a field initialiser is global code: arguments is an ordinary reference there",
  "design-1-1c 3.3 (indirect: top-level context); decision 9(b) (each by a direct and an indirect eval)")
p("ff6-static-block-arguments",
  "__reached = true; var r; class C { static { try { r = eval('if (0) arguments; \"ok\"'); } catch (e) { r = e.name; } } } r",
  "a direct eval in a static block: the block is a method but not a field initialiser",
  "design-1-1c 3.3 FF6 (StaticBlock: InFunction, InMethod; not InClassFieldInitializer); decision 9(b); edition: PerformEval step 11.b.v-vi with ClassStaticBlockDefinitionEvaluation (no [[ClassFieldInitializerName]]), read on paper; no test262@ccaac100 file asserts it",
  "edition:\"ok\"", True)
p("ff6-static-block-newtarget",
  "__reached = true; var r; class C { static { try { r = eval('if (0) new.target; \"ok\"'); } catch (e) { r = e.name; } } } r",
  "a static block is a function for PerformEval: new.target is allowed in its eval",
  "design-1-1c 3.3 FF6 (StaticBlock: InFunction); decision 9(b)")
p("ff6-static-block-super-property",
  "__reached = true; var r; class C { static { try { r = eval('if (0) super.x; \"ok\"'); } catch (e) { r = e.name; } } } r",
  "a static block is a method: a super property is allowed in its eval",
  "design-1-1c 3.3 FF6; decision 9(b)")
p("ff6-static-block-super-call",
  "__reached = true; var r; class C extends Object { static { try { r = eval('if (0) super(); \"ok\"'); } catch (e) { r = e.name; } } } r",
  "a static block is no constructor: a super call in its eval is refused",
  "design-1-1c 3.3 FF6; decision 9(b)")
p("ff6-derived-ctor-direct-super-call",
  "__reached = true; var r; class B {} class C extends B { constructor() { try { r = eval('if (0) super(); \"ok\"'); } catch (e) { r = e.name; } super(); } } new C(); r",
  "a direct eval in a derived constructor may contain a super call",
  "design-1-1c 3.3 FF6 (InDerivedConstructor); decision 9(b)")
p("ff6-derived-ctor-indirect-super-call",
  "__reached = true; var r; class B {} class C extends B { constructor() { try { r = (0, eval)('if (0) super(); \"ok\"'); } catch (e) { r = e.name; } super(); } } new C(); r",
  "an indirect eval in a derived constructor is global code: a super call is refused",
  "design-1-1c 3.3; decision 9(b) (direct and indirect)")
p("ff6-derived-ctor-arrow-super-call",
  "__reached = true; var r; class B {} class C extends B { constructor() { (() => { try { r = eval('if (0) super(); \"ok\"'); } catch (e) { r = e.name; } })(); super(); } } new C(); r",
  "an arrow in a derived constructor takes the constructor's flags: a super call is allowed in its eval",
  "design-1-1c 3.3 FF6 (innermost non-arrow function); decision 9(b)")
p("ff6-base-ctor-direct-super-call",
  "__reached = true; var r; class C { constructor() { try { r = eval('if (0) super(); \"ok\"'); } catch (e) { r = e.name; } } } new C(); r",
  "a base class's constructor: a super call in its eval is refused",
  "design-1-1c 3.3 FF6 (ClassConstructor, not DerivedConstructor); decision 9(b)")
p("ff6-base-ctor-direct-super-property",
  "__reached = true; var r; class C { constructor() { try { r = eval('if (0) super.x; \"ok\"'); } catch (e) { r = e.name; } } } new C(); r",
  "a base class's constructor is a method: a super property in its eval is allowed",
  "design-1-1c 3.3 FF6 (InMethod for ClassConstructor); decision 9(b)")
p("ff6-method-indirect-super-property",
  "__reached = true; ({ m() { try { return (0, eval)('if (0) super.x; \"ok\"'); } catch (e) { return e.name; } } }).m()",
  "an indirect eval in a method is global code: a super property is refused",
  "design-1-1c 3.3; decision 9(b) (direct and indirect)")
p("ff6-method-nested-direct-super-property",
  "__reached = true; ({ m() { try { return eval(\"eval('if (0) super.x; \\\"ok\\\"')\"); } catch (e) { return e.name; } } }).m()",
  "a direct eval in eval code inherits the eval code's own request flags (none found in eval code)",
  "design-1-1c 3.3 FF6 ('none found in eval code: the eval code's own request's flags'); section 10 risk 1")
p("ff6-function-direct-newtarget",
  "__reached = true; function f() { try { return eval('if (0) new.target; \"ok\"'); } catch (e) { return e.name; } } f()",
  "a direct eval in a plain function may contain new.target",
  "design-1-1c 3.3 FF6 (InFunction); decision 9(b)")
p("ff6-top-direct-newtarget",
  "__reached = true; var r; try { r = eval('if (0) new.target; \"ok\"'); } catch (e) { r = e.name; } r",
  "a direct eval at the top level of global code: new.target refused",
  "design-1-1c 3.3 FF6 (top level: all false); decision 9(b)")
p("ff6-key-method-in-function-super",
  "__reached = true; function f() { try { class C { [eval('if (0) super.x; \"k\"')]() {} } return 'ok'; } catch (e) { return e.name; } } f()",
  "a class method's computed key is in the surrounding context (a plain function): a super property in its eval is refused",
  "design-1-1c 3.3 FF6 (containment in a function's own code, not its node's span); decision 9(b) (computed key)")
p("ff6-key-method-in-method-super",
  "__reached = true; ({ m() { try { class C { [eval('if (0) super.x; \"k\"')]() {} } return 'ok'; } catch (e) { return e.name; } } }).m()",
  "the same key inside a method's body: the surrounding method allows a super property",
  "design-1-1c 3.3 FF6; decision 9(b) (computed key)")
p("ff6-key-field-in-function-arguments",
  "__reached = true; function f() { try { class C { [eval('if (0) arguments; \"k\"')] = 1; } return 'ok'; } catch (e) { return e.name; } } f()",
  "a field's computed key is no part of its initialiser: arguments allowed in its eval",
  "design-1-1c 3.3 FF6 (a field initialiser's span is FieldDefinition.Value alone); decision 9(b) (field's key)")
p("ff6-key-static-field-top-newtarget",
  "__reached = true; var r; try { class C { static [eval('if (0) new.target; \"k\"')] = 1; } r = 'ok'; } catch (e) { r = e.name; } r",
  "a static field's computed key at the top level of global code: new.target refused",
  "design-1-1c 3.3 FF6; decision 9(b) (static field's key)")
p("ff6-key-static-field-in-function-newtarget",
  "__reached = true; function f() { try { class C { static [eval('if (0) new.target; \"k\"')] = 1; } return 'ok'; } catch (e) { return e.name; } } f()",
  "the same key inside a plain function: new.target allowed",
  "design-1-1c 3.3 FF6; decision 9(b) (static field's key)")
p("ff6-key-object-method-in-field",
  "__reached = true; var r; class C { f = { [eval('if (0) arguments; \"k\"')]() {} }; } try { new C(); r = 'ok'; } catch (e) { r = e.name; } r",
  "an object-literal method's computed key inside a field initialiser is in the initialiser: arguments refused",
  "design-1-1c 3.3 FF6 (the key is in the surrounding context, here the initialiser); section 10 risk 7")

# ---- PN1: the visible private names (parse decisions only) ----
p("pn1-no-class-function",
  "__reached = true; function f() { try { return eval('if (0) #p in {}; \"ok\"'); } catch (e) { return e.name; } } f()",
  "a direct eval where no class holds the call: a private name is undeclared",
  "design-1-1c 3.3 PN1 (an empty list where no class holds the call); decision 9(c)")
p("pn1-nested-class-both",
  "__reached = true; class A { #a; m() { class B { #b; n() { try { return eval('if (0) #a in {}; if (0) #b in {}; \"ok\"'); } catch (e) { return e.name; } } } return new B().n(); } } new A().m()",
  "a direct eval inside a nested class sees the inner and the outer class's private names",
  "design-1-1c 3.3 PN1 (from ScopeOf(call) outward, each ClassBody's names); decision 9(c)")
p("pn1-heritage-own-name",
  "__reached = true; var r; try { class C extends (eval('if (0) #p in {}; Object')) { #p; } r = 'ok'; } catch (e) { r = e.name; } r",
  "a direct eval in a class's heritage does not see that class's own private names (ClassDefinitionEvaluation evaluates ClassHeritage with outerPrivateEnvironment)",
  "design-1-1c 3.3 PN1 (heritage skip); decision 9(c); section 10 risk 7; edition: ClassDefinitionEvaluation's text (ClassHeritage evaluated with outerPrivateEnvironment) and its NOTE, read on paper; test262@ccaac100 test/language/statements/class/elements/syntax/early-errors/grammar-private-environment-on-class-heritage.js pins only the static form (class C extends class { x = this.#foo; } { #foo; }), which node 22 refuses too; no test262@ccaac100 file pins this direct-eval form (corrected by RB-1b's fixer)",
  "edition:\"SyntaxError\"", True)
p("pn1-heritage-outer-name",
  "__reached = true; class A { #a; m() { try { class B extends (eval('if (0) #a in {}; Object')) {} return 'ok'; } catch (e) { return e.name; } } } new A().m()",
  "a direct eval in a nested class's heritage sees the enclosing class's private names (the skip is of the heritage's own class only)",
  "design-1-1c 3.3 PN1 (heritage skip, one class); decision 9(c)")
p("pn1-field-arrow",
  "__reached = true; class C { #p = 3; f = () => eval('if (0) this.#p; \"ok\"'); } new C().f()",
  "a direct eval in an arrow in a field initialiser sees the class's private names",
  "design-1-1c 3.3 PN1; decision 9(c)")
p("pn1-static-block",
  "__reached = true; var r; class C { static #s = 1; static { r = eval('if (0) C.#s; \"ok\"'); } } r",
  "a direct eval in a static block sees the class's private names",
  "design-1-1c 3.3 PN1; decision 9(c)")

# ---- FF2: the per-function facts in place of the deleted helpers (review item 2-5; design-2 2.3) ----
p("ff2-destructured-shadow-var",
  "__reached = true; function f({ a }) { var a; return a; } f({ a: 4 })",
  "a destructured parameter shadowing a body var: the var starts with the parameter's value",
  "design-2 2.3 risk 2 (review item 2-5: a destructured parameter shadowing a body name); decision 9(d)")
p("ff2-default-shadow-var",
  "__reached = true; function f(a, b = a) { var b; return b; } f(6)",
  "a defaulted parameter shadowing a body var",
  "design-2 2.3 risk 2 (defaulted); decision 9(d)")
p("ff2-rest-shadow-var",
  "__reached = true; function f(...r) { var r; return r.length; } f(1, 2, 3)",
  "a rest parameter shadowing a body var",
  "design-2 2.3 risk 2 (review item 2-5: a rest parameter); decision 9(d)")
p("ff2-destructured-shadow-function",
  "__reached = true; function f([a]) { function a() {} return typeof a; } f([1])",
  "a destructured parameter shadowed by a body function declaration",
  "design-2 2.3 risk 2 (ParameterNames, BoundNames of a pattern); decision 9(d)")
p("ff2-default-unmapped",
  "__reached = true; function f(a = 0) { arguments[0] = 7; return a; } f(1)",
  "a non-simple parameter list gives an unmapped arguments object (HasSimpleParameterList false)",
  "design-2 2.3 (HasSimpleParameterList read from FunctionFacts); row FF2")
p("ff2-rest-unmapped",
  "__reached = true; function f(a, ...r) { a = 9; return arguments[0]; } f(1)",
  "a rest parameter makes the list non-simple: unmapped",
  "design-2 2.3; row FF2")
p("ff2-method-destructured",
  "__reached = true; ({ m({ a }) { var a; return a; } }).m({ a: 2 })",
  "an object-literal method's destructured parameter (the method's node begins at its key: the offset key)",
  "design-2 2.3 risk 1 (offset key per function kind) and risk 2")
p("ff2-setter-destructured",
  "__reached = true; var o = { set s([v]) { var v; this.w = v; } }; o.s = [8]; o.w",
  "a setter's destructured parameter",
  "design-2 2.3 risk 1 (accessors) and risk 2")
p("ff2-class-ctor-destructured",
  "__reached = true; class C { constructor({ p }) { var p; this.p = p; } } new C({ p: 3 }).p",
  "a class constructor's destructured parameter",
  "design-2 2.3 risk 1 (class constructors) and risk 2")
p("ff2-generator-default",
  "__reached = true; (function* (a = 1) { var a; yield a; })().next().value",
  "a generator's defaulted parameter",
  "design-2 2.3 risk 1 (generators) and risk 2")
p("ff2-arrow-destructured",
  "__reached = true; (({ a }) => { var a; return a; })({ a: 5 })",
  "an arrow's destructured parameter",
  "design-2 2.3 risk 1 (arrows) and risk 2")
p("ff2-class-method-rest-arguments",
  "__reached = true; class C { m(...r) { return arguments.length + ':' + r.length; } } new C().m(1, 2)",
  "a class method's rest parameter and its arguments object",
  "design-2 2.3 risk 1 (class methods)")

# ---- Duplicate parameters (design-2 2.5 and 4): only shapes no redo commit moves ----
p("dup-sloppy-plain-function",
  "__reached = true; function f(a, a) { return a; } f(1, 2)",
  "a sloppy plain function with a simple list may bind a name twice (the last wins)",
  "design-2 2.5 (ScalarParameterTests' sloppy function accepted at both commits) and 4 step c")
p("dup-strict-generator",
  "__reached = true; var r; try { (0, eval)(\"'use strict'; function* g(a, a) {}\"); r = 'ok'; } catch (e) { r = e.name; } r",
  "a strict generator may not (50a's strict variant: refused at every commit)",
  "design-2 2.5 and 4 step a (strict variants stay refused); answer 50a")
p("dup-strict-async",
  "__reached = true; var r; try { (0, eval)(\"'use strict'; async function f(a, a) {}\"); r = 'ok'; } catch (e) { r = e.name; } r",
  "a strict async function may not (50a's strict variant)",
  "design-2 2.5 and 4 step a; answer 50a")
p("dup-sloppy-arrow",
  "__reached = true; var r; try { (0, eval)('(a, a) => 1'); r = 'ok'; } catch (e) { r = e.name; } r",
  "an arrow's parameters are UniqueFormalParameters in sloppy code too",
  "design-2 2.5 (the neighbouring test (x, x) => x stays refused)")
p("dup-sloppy-method",
  "__reached = true; var r; try { (0, eval)('({ m(a, a) {} })'); r = 'ok'; } catch (e) { r = e.name; } r",
  "a method's parameters are UniqueFormalParameters in sloppy code too",
  "design-2 2.5 (the neighbouring test ({ m(a, a) {} }) stays refused)")
p("dup-sloppy-non-simple",
  "__reached = true; var r; try { (0, eval)('function f(a, a = 1) {}'); r = 'ok'; } catch (e) { r = e.name; } r",
  "a sloppy function whose list is not simple may not bind a name twice",
  "design-2 2.3 and 2.5 (the deleted check's other case; the library's early error)")

# ---- Messages: section 3.6's added text (EA0007), read where it is now the edition's ----
p("msg-ea0007-function-block",
  "__reached = true; function f() { let y; { eval('var y;'); } } f()",
  "EA0007's message from the moved table (eval.var.lexical-collision), as section 3.6 chooses it and the edition gives it",
  "design-1-1c 3.6 (the text; checked at review: the first argument is the name); decision 9(f); 8.1 step d (V047's form)")
p("msg-ea0007-indirect-let",
  "__reached = true; let z; eval('var z;')",
  "the same message where V046's defect left it unrefused: a direct eval in an indirect eval's code against that code's let",
  "design-1-1c 3.3 and 3.6 (V046 and the text); decision 9(f)")

# ---- Dynamic functions: 12-04b item 4 ("dynamic functions unmoved" is SharedSyntaxBridge.CheckDynamicFunction) ----
p("dynfn-valid-params-body",
  "__reached = true; Function('a', 'b', 'return a * b;')(6, 7)",
  "a dynamic function the check accepts: parameters and body assembled, compiled and called",
  "12-04b item 4 (the check, then the compile of the assembled source); answer 95a; the scripts spec of version 13, section 2.6 item 4 (at least one dynfn- probe)")
p("dynfn-body-closes-early",
  "__reached = true; var r; try { Function('}); (function () {'); r = 'ok'; } catch (e) { r = e.name; } r",
  "a body that closes the assembled function early is refused (the body is parsed as a FunctionBody alone)",
  "12-04b item 4 (CheckDynamicFunction, model off, unmoved); answer 95a")
p("dynfn-params-close-early",
  "__reached = true; var r; try { Function('a) { return 1; }; (function (b', 'return 2;'); r = 'ok'; } catch (e) { r = e.name; } r",
  "parameters that close the parameter list early are refused (the parameters are parsed as FormalParameters alone)",
  "12-04b item 4; answer 95a")
p("dynfn-params-open-comment",
  "__reached = true; var r; try { Function('/*', '*/ return 3;'); r = 'ok'; } catch (e) { r = e.name; } r",
  "a comment opened in the parameters and closed in the body is refused",
  "12-04b item 4; answer 95a")
p("dynfn-body-html-comment",
  "__reached = true; Function('<!-- note\\nreturn 4;')()",
  "an HTML-like comment in a dynamic function's body (Annex B.1.1, Script goal) is accepted",
  "12-04b item 4; design-1-1c 8.1 e-annexb ('the compile's model adds no row to HTML-comment tokens'); answer 95a")
p("dynfn-generator-constructor",
  "__reached = true; Object.getPrototypeOf(function* () {}).constructor('a', 'yield a + 1;')(4).next().value",
  "the GeneratorFunction constructor, the dynamic function's generator kind",
  "12-04b item 4; answer 95a")
p("dynfn-strict-body-duplicate",
  "__reached = true; var r; try { Function('a', 'a', '\"use strict\";'); r = 'ok'; } catch (e) { r = e.name; } r",
  "a strict body with a parameter bound twice is refused",
  "12-04b item 4; answer 95a")
p("dynfn-default-parameter",
  "__reached = true; Function('a = 2', 'return a;')()",
  "a defaulted parameter in a dynamic function",
  "12-04b item 4; answer 95a")
p("dynfn-global-scope",
  "__reached = true; function f() { var local = 1; return Function('return typeof local;')(); } f()",
  "a dynamic function's scope is the global environment, not its caller's",
  "12-04b item 4; answer 95a")

# ---- K14's shapes: a block function named arguments (answers 32-34's family; K14 'no row; expected no move') ----
p("blockargs-function-before-after",
  "__reached = true; function f() { var before = typeof arguments; { function arguments() {} } return before + '|' + typeof arguments; } f()",
  "in a non-arrow function: arguments is the arguments object before the block, the function after its declaration runs (B.3.2.1 evaluation, no var binding)",
  "K14 (predeclared list section 7); design-2 6.1 and 2.3 (FastCompiler.cs:685, :770); answer 95a")
p("blockargs-function-copy-out-call",
  "__reached = true; function f() { { function arguments() { return 'copied'; } } return arguments(); } f()",
  "the Annex B copy-out of a block function named arguments, called after the block",
  "K14; design-2 6.1 (its copy-out); answer 95a")
p("blockargs-function-non-simple",
  "__reached = true; function f(a = 1) { var before = typeof arguments; { function arguments() {} } return before + '|' + typeof arguments; } f()",
  "the same in a non-arrow function whose parameters are not simple (a separate variable environment)",
  "K14; design-2 2.3 (HasSimpleParameterList at :685, :770); answer 95a")
p("blockargs-arrow-non-simple",
  "__reached = true; function outer() { var g = (a = 1) => { var before = typeof arguments; { function arguments() {} } return before + '|' + typeof arguments; }; return g(); } outer()",
  "in an arrow with non-simple parameters: before the block, arguments is the enclosing function's",
  "K14; design-2 6.1 ('in an arrow with non-simple parameters'); edition: B.3.2.1 (no var binding for arguments; the declaration's evaluation sets it), the bundle's V028 reading, and answer 32's merged words ('the spec ... give the arguments object'); node 22 hoists an arrow-local binding (undefined before)",
  "edition:\"object|function\"", True)
p("blockargs-arrow-simple",
  "__reached = true; function outer() { var g = (a) => { var before = typeof arguments; { function arguments() {} } return before + '|' + typeof arguments; }; return g(1); } outer()",
  "the same arrow with a simple parameter list (the other branch of the reader)",
  "K14; design-2 2.3 (:770's HasSimpleParameterList); edition as blockargs-arrow-non-simple",
  "edition:\"object|function\"", True)
p("blockargs-arrow-non-simple-after",
  "__reached = true; function outer() { var g = (a = 1) => { { function arguments() { return 'fn'; } } return typeof arguments + '|' + arguments(); }; return g(); } outer()",
  "in an arrow with non-simple parameters, read after the block: the declaration's evaluation has set arguments to the function",
  "K14; design-2 6.1 ('in an arrow with non-simple parameters', 'its copy-out'); answer 95a")
p("blockargs-arrow-simple-after",
  "__reached = true; function outer() { var g = (a) => { { function arguments() { return 'fn'; } } return typeof arguments + '|' + arguments(); }; return g(1); } outer()",
  "the same arrow with a simple parameter list, read after the block",
  "K14; design-2 2.3 (:770's HasSimpleParameterList, the simple branch); answer 95a")
p("blockargs-parameter-named-arguments",
  "__reached = true; function f(arguments) { { function arguments() {} } return typeof arguments; } f(3)",
  "no copy-out where a parameter is named arguments (B.3.2.1: F not in parameterNames)",
  "K14; design-2 2.3 (ParameterNamesContain at :792, K14's copy-out); answer 95a")
p("blockargs-non-simple-parameter-named-arguments",
  "__reached = true; function f(arguments = 2) { { function arguments() {} } return typeof arguments; } f()",
  "the same with a defaulted parameter named arguments",
  "K14; design-2 2.3 (:792 with a non-simple list); answer 95a")
p("blockargs-let-blocks-copy-out",
  "__reached = true; function f() { let arguments = 1; { function arguments() {} } return typeof arguments; } f()",
  "no copy-out where a var arguments would conflict with a lexical declaration it hoists through",
  "K14; B.3.2.1's early-error condition; answer 95a")
p("blockargs-method",
  "__reached = true; ({ m() { var before = typeof arguments; { function arguments() {} } return before + '|' + typeof arguments; } }).m()",
  "in an object-literal method (sloppy): as in a function",
  "K14; design-2 2.3 risk 1 (function kinds); answer 95a")
