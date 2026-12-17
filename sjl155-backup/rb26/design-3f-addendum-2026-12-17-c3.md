# Addendum to design-3f (commit 3f, NamedEvaluation names), dated 2026-12-17

**Stage RB-26** (SJL-15.5 B-1 redo, B1_STAGE=RB-26), part A0, the addendum writer and source remaker; paper only (no
build, no run; node not used). This text adds to `s155/rb24/design-3f.md`
(`f05dd7a56031cec7e74f45209d262ce97d75ba0a409664969bc3115e110573f9`, accepted under ruling (xc); **frozen, not
edited**) under the owner's answers (verbatim labels):

- **151a** (Q-155-119 r2, `b1/c3f/q-155-119-draft-r2.md` 4bbda7b0): "Trace, then addendum (Recommended)": a reviewed
  paper step traces 3f-13 and 3f-17 and writes a dated addendum that lists "a direct eval at the Script's top level: a
  `var` new to the Script, and logical assignments to it" as a 3f change toward the specification (a new L-line),
  re-reads the reach of vectors `ne1/0019`-`0021` and `syntax/lexical/asi/0005` and predicts their step-d rows,
  restates 3f-13 as o3e `|`, 3f `f14|a14` (moved), restates 3f-17 from the trace under 152a and says which of A1's text
  or column 6 holds, names a class static block's plain `var` under L4, and rewords the message's L3, L4 and A1 items.
- **152a** (Q-155-120, `b1/c3f/q-155-120-draft.md` e8de3c24): "Functions only at declarators (Recommended)": in
  VisitVariableDeclaration.cs the explicit wrapper is applied only where the initializer is not a class expression;
  A1 restated as the logical arms only; 3f-17 as `["a18",""]|2|object`.

Still binding: 148a ("List all (Recommended)"), 149a ("With NE1's commit 6 (Recommended)"), 150a ("Diag runs on both
(Recommended)"), 131a, 98a, 90a ((lxxxviii)), rulings (xc)-(xciii). Inputs read: `b1/c3f/diag-1-reading.md` c52829e5
(c3f-diag-1 on o3e, `b1/c3f/diag-1` hashes def95419), `s155/rb25-wf-output.md` 95df2c84 L34-L125 (the three RB-25
review lenses, the start of this trace), `rb24/work/design/predictions-3f.tsv` 8b6c8004, code at o3e
`9c7a5ddaacead9d2ae993404b62abda1e0d6ac7a` (git show / git grep, GIT_OPTIONAL_LOCKS=0) and `b1/c3f/src` (RB-25,
dbe14724) and `b1/c3f/src-c1` (this stage, 7d3f1b88). Paths below: `C/` = `Broiler.JS/Broiler.JavaScript.Compiler/`,
`R/` = `Broiler.JS/Broiler.JavaScript.Runtime/`, `E/` = `Broiler.JS/Broiler.JavaScript.Engine/`; line numbers are
o3e's unless marked src or src-c1. Code quotes are exact but for line breaks, each wrapped code line joined to the next
with one space, and "..." marking an omitted argument list. Records of this stage: `b1/notes/RB-26-actions.log`.

**Revision c2** (RB-26 addendum fixer, 2026-12-17; the c0 text `design-3f-addendum-2026-12-17.md` 57562bbf is not
edited). It takes the RB-26 addendum lenses' findings as checked against the files (`b1/notes/RB-26-actions.log`):
(1) **A1 is held** (C.3): src-c1 also adds the explicit naming call, and so A1's effects, at L7 (the eval shadow's
and the arguments route's `=` write and logical arm), which the c0 restatement left out, and the c0 text recorded a
thrown error at a logical arm as covered by 152a, a reading the session cannot make; both are put to the owner as
Q-155-121 (`b1/c3f/q-155-121-draft.md`), and the stage stops before mk-tree; (2) A.4 says how 152a's "classes at
declarators move nowhere from o3e" reads (the wrapper's removal; the L6 const head still moves by the hint);
(3) section D names the authority for the rows 151a does not name; (4) two code quotes made exact (A.1 steps 3
and 5). Nothing else changes; `predictions-3f-c1.tsv` (8f8cb7fe) and `b1/c3f/src-c1` (7d3f1b88) stand.

**Revision c3** (stage RB-27, B1_STAGE=RB-27, the addendum c3 writer, 2026-12-17; records `b1/notes/RB-27-actions.log`).
This text is `s155/rb26/design-3f-addendum-2026-12-17-c3.md`. It adds to design-3f (f05dd7a5, frozen, not edited) and
carries the c2 text `design-3f-addendum-2026-12-17-c2.md` (745d4bb6) whole; neither c2 nor the c0 text
`design-3f-addendum-2026-12-17.md` (57562bbf) is edited. It resolves c2's held C.3 and C.4 under the owner's answer
(verbatim label), with 151a ("Trace, then addendum (Recommended)") and 152a ("Functions only at declarators
(Recommended)") still binding as above:

- **153a** (Q-155-121, `b1/c3f/q-155-121-draft.md` 9e8f7f3b): "List both under A1 (Recommended)": no code change,
  src-c1 (7d3f1b88) stands; a dated addendum restates A1 (away from the specification) for the logical arms (L2-L5,
  L7, L8) and L7's `=` write (the eval shadow's and the arguments route's writes in ShadowAssign): a class with a
  static name of `""` is renamed where the store does not name it, and an object-valued static name's `toString` is
  called once more there, so a throwing `toString` throws; a declarator adds no call; the message and design check
  get -c2 rewrites; predictions (`predictions-3f-c1.tsv` 8f8cb7fe) unchanged; then mk-tree and c3f-diag-2.

What c3 changes against c2 (the whole diff is `rb27/work/addendum-c2-to-c3.diff`): this note; the files the addendum
goes with (the -c2 message and design check); A.3's last sentence; C.3 (A1 restated under 153a, with every src-c1 site
that adds a naming call o3e did not make in C.3.1, the gated reach with each count's source in C.3.2 and the 17 drafts
in C.3.3); C.4's held sentence; three items of G. Every other line is byte-equal to c2. No code change, no new
declared path, no predictions cell, no gated move, no allow or admit change.

Files this addendum goes with: `s155/rb26/predictions-3f-c1.tsv` (8f8cb7fe, section D), `b1/c3f/remake-c1.md`
(c0aa06f1), `b1/c3f/src-c1` (sums `src-sums-o3f-c1.txt` 7d3f1b88), `b1/c3f/design-check-o3f-c2.md` (RB-27; it replaces
`design-check-o3f-c1.md` 269b5043, not edited), `b1/c3f/rescan-o3f-c1.md`, `b1/c3f/comment-rule-o3f-c1.md`,
`b1/c3f/keyform-o3f-c1.md`, `b1/c3f/message-3f-c2.txt` (RB-27; it replaces `message-3f-c1.txt` 2014fff8, not edited).

## A. The trace (code reading only)

### A.1 3f-13: `var f14 = function () {}; var a14; a14 ??= () => 1` in a direct eval at the Script's top level

The draft (`rb24/snippets-3f/3f-13-direct-eval-global.js`) is a Script that declares `r14` and calls
`eval('var f14 = function () {}; var a14; a14 ??= () => 1; f14.name + "|" + a14.name')`.

**o3e's route, step by step.**

1. The call site: the direct eval passes the caller's visible bindings, `CaptureDirectEvalBindings`
   (`C/Expressions/FastCompiler.VisitCallExpression.cs` L856-L863: "foreach (var variable in
   scope.Top.GetVisibleVariables())"), which yields every `JSVariable`-captured binding of the scope chain but `this`,
   new.target, temporaries and eval shadows (`C/Scope/FastFunctionScope.cs` L677-L705). For 3f-13 that is `[r14]`.
2. The run: `DirectEvalSupport.Execute` pushes a direct-eval scope only for a non-empty capture
   (`C/DirectEvalSupport.cs` L309-L311: "using var _ = capturedBindings?.Length > 0 ? context.PushDirectEvalScope(...)
   : null;"), and the scope raises the context's eval depth (`E/JSContext.cs` L237: "context.directEvalDepth++;", and
   L227 for the empty case inside the constructor, which this path never reaches). The eval code is compiled at
   `DirectEvalSupport.cs` L357 with a transient code cache.
3. The eval program hoists `f14` and `a14` as the global var environment's bindings: `C/Statements/FastCompiler.VisitProgram.cs`
   L240-L256 (for a non-lexical name, "vs.Expression = isFunctionDeclaration ? JSVariable.ValueExpression(vs.Variable) :
   JSContextBuilder.Index(KeyOfName(v));" and "vs.ReadExpression = JSContextBuilder.ResolveGlobalVarRead(KeyOfName(v));").
   At the declarator, `C/Statements/FastCompiler.VisitVariableDeclaration.cs` L43-L44 takes
   `GetOrCreateDirectEvalRootVariable(id.Name)`, which returns that hoisted binding (VisitProgram L446-L453: "var
   existing = isLexicalDirectEvalBinding ? top.TryGetOwnVariable(name, out var ownVariable) ? ownVariable : null :
   top.GetVariable(name); if (existing != null) { existing.IsDeletable = true; return existing; }").
   VisitVariableDeclaration L80-L81 clears only a non-definition, so the value is stored as is.
4. The store is the context's indexer (`E/JSContext.cs` L1431-L1442): "if (TryResolveDirectEvalBinding(name, out var
   directEvalBinding)) { directEvalBinding.SetValue(value); return; } base[name] = value; if
   (globalVars.TryGetValue(name.Key, out var jsv)) jsv.Value = value;". A name the caller does not hold is not a
   direct-eval binding; it names a function only if `globalVars` holds a `JSVariable` for it, whose `Value` setter
   infers (`R/JSVariable.cs` L217-L222: "_value = InferAnonymousFunctionName(value);").
5. Whether `globalVars` holds it: the eval program registers its bindings (`C/FastCompiler.cs` L418-L435:
   "sList.Add(JSContextBuilder.Register(lScope, v.Variable));"), and `JSContext.Register` (`E/JSContext.cs`
   L1146-L1202) adds a **new** name to `globalVars` only outside a direct-eval depth: L1198-L1200 "if ((directEvalDepth
   <= 0 || hadExistingVariable) && (!hadExistingVariable || ReferenceEquals(existingVariable, variable)))
   globalVars.Put(name.Key) = variable;". With `r14` captured the depth is 1, so `f14` and `a14` get a global property
   but no `globalVars` entry, and no setter infers. `a14 ??= () => 1` reaches "return
   Assign(variable.Expression, right, assignmentOperator, NumberBoxingConversionSite.GuardedTreeRootIntoLocal, MissFor(identifier.Name.Value));"
   (`C/Expressions/FastCompiler.VisitAssignmentExpression.cs` L323) on the same index store.

**o3e's answer: `|`** (both names `""`), as c3f-diag-1 observed. **3f's answer** (src and src-c1 alike): the model answers
`f14` for the declarator and `a14` for the logical assignment (design 1 finding 3), so src-c1 VD L93-L94 (an arrow or
function: `PrepareAnonymousFunctionNameForFieldMethod`) names `f14`, and src-c1 VA L321-L335 (the static-slot logical
arm: `a14` is the eval program's hoisted binding, found by `TryGetStaticIdentifierVariable`) names `a14`:
**`f14|a14`**, node's. The row moves toward the specification by design 3.2 (b)'s own mechanism; the move is the new line
L8 (section B).

### A.2 Why vectors `ne1/0019`-`0021` match at 3e, and `syntax/lexical/asi/0005`

The vectors (`rb24/work/design/vec/semantics__named-evaluation.vectors` L207-L240; `syntax__lexical.vectors`
L2795-L2804) are Scripts that consist of the eval call alone:

| Vector | `script:` | out |
|---|---|---|
| `semantics/named-evaluation/ne1/0019` | `eval('var f = function () {}; f.name')` | `value: str:"f"` |
| `semantics/named-evaluation/ne1/0020` | `eval('var a; a ??= function () {}; a.name')` | `value: str:"a"` |
| `semantics/named-evaluation/ne1/0021` | `eval('var x = (function () {}); x.name')` | `value: str:"x"` |
| `syntax/lexical/asi/0005` | `eval("var f = function () { return 2; }\u000avar a = f\u000a(1)\u000aa")` | `value: f64:0x4000000000000000` (2) |

Each runs in a fresh realm (`Broiler.JS/Broiler.JavaScript.Vectors.Tests/Runners/BroilerJsRealm.cs` L33-L51: the doc
comment "in one fresh realm, and renders the outcome." (L33) and "using var context = new JSContext(experimentalFeatures:
Features);" (L39)), so no
binding of an earlier vector exists: the RB-25 lenses' candidate (a name already bound in the harness's realm) does
**not** hold. What differs from 3f-13 is step 1-2 of A.1: these Scripts declare nothing, so the capture is empty, no
direct-eval scope is pushed, the depth stays 0, and `Register` puts the eval's new `var` into `globalVars`; the index
store then reaches the registered `JSVariable`'s `Value` setter, which infers `f`, `a`, `x`. **o3e (= 3e) names them:
match**, as `b1/c3e-g/d/rows.tsv` L38145-L38147 and L38476 record. At 3f each is named explicitly as well (the
declarator for `f` and `x`, the model's name passing the parentheses of `0021`; the static-slot logical arm for `a`;
the setter then sees no pending name): **unchanged, match**. `asi/0005`'s `var a = f\n(1)` is a call (the model answers
none; the clear as at o3e), `a` is 2: **unchanged, match**. So the gated reach of L8 is these 4 inputs with **0 answer
changes**; design 7.3's "match at 3e and named there already" holds for them, and its basis (an existing binding) is
replaced by this one.

### A.3 3f-17: the toString calls

`var C18 = class { static name = { toString() { n18++; return 'x'; } } };` is a Script `var`. Its store is
`JSVariableBuilder.Property(vs.Variable)` (VisitProgram L261), the `GlobalValue` property
(`Broiler.JS/Broiler.JavaScript.LinqExpressions/LinqExpressions/JSVariableBuilder.cs` L51).

- **o3e: 2 calls.** (1) `GlobalValue`'s setter runs "value = InferAnonymousFunctionName(value);" (`R/JSVariable.cs`
  L376-L378), whose `HasPlaceholderName` reads the own `name` data property and calls "(nameProperty.value as
  JSValue)?.ToString()" (L33) before the pending test (L43-L44). (2) The setter then writes the global object: "var old
  = ctx[key]; if (old != value) ctx[key] = value;" (L400-L402); the context indexer (`E/JSContext.cs` L1439-L1441)
  assigns the registered `JSVariable`'s `Value` (L217-L222), which infers again: L33 a second time. c3f-diag-1 observed
  2; the design's column 4 (`["",""]|1|object`, "the Script var's setter calls ToString once") missed the second.
- **src (RB-25): 3 calls**: the declarator's explicit wrapper (src VD L89-L92) adds one before the store (the RB-25
  code-soundness lens's reading).
- **src-c1 (152a): 2 calls**: a class at a declarator gets no wrapper (src-c1 VD L93: "else if (d.Init is not
  AstClassExpression)"); the hint names C18 at creation (VD L68-L69, CreateClass L251-L252, L696, unchanged).
- Field 1 `["a18",""]`: `a18 ??= class { static name = '' }` in indirect-eval code is created with the name `""` and
  stays pending; its static field sets the own `name` to `""`; the static-slot logical arm's wrapper (src-c1 VA
  L321-L335, `PrepareAnonymousFunctionNameForDestructuring(..., "a18", true)`) finds `""` and pending and renames it
  `a18` (o3e: the root variable's index store, no call, `""`). `b18 = class { static name = '' }` is a declarator: the
  hint creates it as `b18`, the static field overwrites `name` with `""`, and no wrapper runs at src-c1 (src's wrapper
  was a no-op: not pending): `""` at o3e, src and src-c1. Field 3 `object`.

**3f-17 at src-c1: `["a18",""]|2|object`.** **Column 6 holds** (predictions-3f.tsv's `["a18",""]|2|object`). **A1's
text does not hold as written**: "an object-valued static `name` field's `toString`, called once more at every
declarator and logical arm" is restated in C.3 under 152a and 153a (the logical arms and L7's `=` write); at a
declarator 3f adds no call.

### A.4 Every other form the remake or the new line can move

- **The remake** (src -> src-c1) changes one behaviour: at a declarator whose initializer is an anonymous class the
  wrapper's `HasPlaceholderName` call is gone. The class is named by the hint either way (never pending after its
  creation), so only the call to an object-valued static `name`'s user `toString` (and a throw from it) changes, back
  to o3e's. Drafts: 3f-17's count only (3 -> 2); 3f-08 (`C9`, `E9`: a static method named `name`, whose
  `Function.prototype.toString` call ran no user code), 3f-09 (`D10`), 3f-14 (`C15`: the hint gives the model's name
  `C15` at the `const` head; the wrapper was a no-op on a named class) unchanged from src. **152a's predicted "classes
  at declarators move nowhere from o3e"** describes the wrapper's removal only: the `const` C-style head's class
  (3f-14, L6) still moves from o3e's temporary name to the model's name by the hint (src and src-c1 VD L68-L69), as
  at src; that move is design 3.9 L6's, predicted in column 6, and no unpredicted class move. `b1/c3f/remake-c1.md`
  section 3's row "named by the hint (unchanged from o3e and src)" reads "(unchanged from o3e except L6's for-head
  temporaries, where the hint now takes the model's name)" (remake-c1.md not edited). Gated: the scan class
  STATICNAME (an anonymous class with a static `name` element) is 0 on every gated population (design 3.9 A1 row), so
  the remake moves no gated row. `rb26/work/rescan-o3f-c1-cross.txt` (e0bc9d8a) is byte-equal to the design's
  cross-ci output.
- **L8's forms** are scan3f.js's EVDG class (L18-L19 of the scan: "the same at the top level of a direct eval's code
  whose call is outside every function"): vectors 4 (A.2), snippets-d-82 0, b1probes-86 0, bundle 0, e populations 0
  (`rb24/work/design/scan-out/cross-ci-3f.txt`). A wider grep of snippets-d-82 for a direct eval and a name read
  finds 5 files (`3a-18-arrow-eval-closure`, `3a-24-tail-depth`, `3a-37-arrow-tail-depth`, `s12-eval-scopes`,
  `s12-offset-key`), each reading a thrown error's `name` only. Step c's three test projects: 38 lines with a direct
  eval and a name read (git grep at o3e over Compiler.Tests, Parser.Tests and Integration.Tests), every one an
  `e.constructor.name`. So L8 reaches no gated answer.
- **L4's static block** (C.2): static blocks in the e lists: 0 files (grep over the 4360 listed test262 files);
  snippets-d-82 2 lines (`3a-28-walk-forms` L5, `s12-offset-key` L20) and b1probes-86 4 (`ff6-static-block-*`,
  `pn1-static-block`), none with a `var` definition whose name is read; vectors 1 (`class C { static { var f = () =>
  arguments; } }`, no name read). Reach 0.

## B. The new line L8 (toward the specification), listed under 148a and 151a

Added to design 3.9's table, after L7:

| Line | Form (sites) | o3e | 3f | spec / node | Draft | Gated reach |
|---|---|---|---|---|---|---|
| **L8** | a direct eval at the Script's top level (sloppy, the call outside every function): a `var` declarator of an anonymous function, arrow, async function or generator new to the Script, and `||=`, `&&=`, `??=` of an anonymous definition (a class included) to such a `var` (3.2 (b), 3.3 static slot) | `""` where the calling Script holds a binding the eval captures (A.1: the eval runs at direct-eval depth 1 and its new `var` is not published); named where the Script holds none, or where the name is already a published global binding (A.2) [code, traced; observed `|` at c3f-diag-1] | the name | the name | 3f-13 (now DECISIVE, section D) | 0 answer changes: 4 vector inputs hold the form (`ne1/0019`-`0021`, `syntax/lexical/asi/0005`), each named at o3e and at 3f (match at both); every other gated population 0 (A.4) |

A class at such a declarator is named by the hint at o3e and 3f alike (A.4); L8 covers it only through a logical
assignment. Design 3.2's sentence "Direct eval at the Script's top level is unchanged" (L241-L244) is read as replaced
by L8 for a `var` new to the Script; its existing-binding route (VisitProgram L446-L453 returning a binding the Script
holds, through the direct-eval binding the indexer forwards to) stays unchanged. Design 1 finding 6's list of stores
that do not infer gains "the root variable a direct eval at the Script's top level gives a new `var` while the Script
holds a captured binding". The message lists L8 (section C.4).

## C. A1, L3 and L4 restated; the message items

### C.1 L3 restated (no change of reach)

L3 stays "a direct eval's code in a sloppy **function**: a `var` new to the function that takes the root-variable route,
and logical assignments to it"; the Script-level form is L8, not L3. c3f-diag-1 showed 3f-16 named at o3e (`f17|a17`):
the eval uses the function's local var environment (`DirectEvalSupport.cs` L308, L342; VD L43's
`!usesDirectEvalLocalVarEnvironment`), so the root-variable route is not taken there; L3's o3e `""` is reached only
where that route is. Gated reach 0 (design 3.9).

### C.2 L4 restated: a class static block's plain `var`

L4 becomes "ordinary function code **or a class static block**: a non-captured `var` or parameter held as a plain
`JSValue` local; declarators and logical assignments". A static block's body is a synthetic function (design 3.5,
"the block's synthetic function is in the function map at its offset"), so its non-captured `var` is such a local
(the RB-25 pre-build review's nit, `RB-25-actions.log` line 20). o3e `""`, 3f the name, node the name. Reach 0 (A.4).

### C.3 A1 restated under 153a (Q-155-121 answered)

c2 held A1 for Q-155-121: the c0 restatement ("at a **logical assignment** (L2-L5, L8 sites) only") left out L7, whose
`=` write src-c1 also wraps (src-c1 VA L421-L426; o3e VA L396-L397 made no call for a definition), and it recorded a
throwing `toString` at a logical arm as covered by 152a, a reading the session could not make. The owner answered
**153a**, "List both under A1 (Recommended)": no code change (src-c1 7d3f1b88 stands), and A1 lists both.

**A1 (away from the specification), as 153a restates it.** At the **logical arms** (L2-L5, L7, L8: `||=`, `&&=`,
`??=` of an anonymous class to an unparenthesised name) and at **L7's `=` write** (the eval shadow's and the arguments
route's writes in ShadowAssign), 3f names an anonymous class explicitly as part of evaluating the right side, through
the runtime's placeholder test (`R/JSVariable.cs` L24-L45, `HasPlaceholderName`, read only and unchanged). There:

- **the rename**: where the store does not itself name the value (an eval code's root variable, a plain local or
  parameter, a with object's or the global object's property, an eval shadow's or arguments write whose forwarded
  target is not a `JSVariable`), a class whose static `name` field holds `""` (or a value whose string is `""`) is
  renamed with the assigned name, where o3e and the specification keep `""`. Where the store is a `JSVariable` named
  after the source binding, o3e's own setter already renames it (its placeholder test, `R/JSVariable.cs` L128-L136,
  L217-L222, L376-L378), so the answer does not move there;
- **the extra call**: a class's object-valued static `name` field has its `toString` called once more than at o3e at
  every such arm and write that passes a name, Script code included (the frozen A1's "Script code included", kept
  for the logical arms by 152a and named for L7's `=` write by 153a);
- **the throw**: so a `toString` that throws now throws where the store names nothing at o3e and node returns. Where
  the store is a `JSVariable`, o3e's setter makes the same call before it writes the binding, so a throwing `toString`
  threw there at o3e too and only the count moves.

**A declarator adds no call** (152a; src-c1 VD L93, A.3): a class at a declarator is named by the hint at its creation
and gets no wrapper, at o3e and at 3f alike, so neither the rename, the extra call nor the throw reaches a declarator.
Design 3.9's A1 row reads accordingly: form "an anonymous class whose static `name` field holds `""`, or is an object,
at a logical arm (L2-L5, L7, L8) or at an L7 `=` write"; o3e "`""` (= spec) where the store names nothing; the
setter's calls at a `JSVariable` store (2 at a Script `var`, A.3)"; 3f "the binding's name where the store names
nothing; one more call at each such arm or write; a throwing `toString` throws there"; spec / node "`""`; 0 calls";
draft 3f-17 (DECISIVE); gated reach 0 (C.3.2).

#### C.3.1 Every src-c1 site that adds a naming call o3e did not make

Read against o3e by `git show 9c7a5dda` (GIT_OPTIONAL_LOCKS=0). The naming-call lines (a `PrepareAnonymousFunctionName`
call or an `anonymousClassNameHint` store) of the three naming files are 56 at o3e and 61 in src-c1
(`rb27/work/naming-sites-o3e.txt`, `rb27/work/naming-sites-src-c1.txt`); the 5 added lines are VD L94 and VA L328,
L426, L464, L596, one per site below. Functions, arrows, async functions and generators (and a class with no static
`name` element, whose name is the creation default `""` and pending) move toward the specification under the L-lines;
a class with a static `name` element moves away under A1.

| Site | src-c1 | o3e | What it names, by kind | Listed by |
|---|---|---|---|---|
| S1 declarator | VD L93-L94: `else if (d.Init is not AstClassExpression)` passes the model's name through `PrepareAnonymousFunctionNameForField` | VD L80-L81: a call only to clear a non-definition | functions and arrows only: indirect-eval root `var`s, a direct eval's new `var` in a function or at a Script's top level, plain locals, a `var` in `with`, a `const` head; unchanged at a `JSVariable` named after the source binding (design 3.2) | L1, L3, L4, L5, L6, L8; a class: none (152a; A1 "a declarator adds no call") |
| S2 static-slot logical arm | VA L321-L335 (call L328-L329) | VA L320-L323: `Assign(...)` or `ThroughSpeculativeSlot`, no call | functions, arrows and classes on every name with a static slot: root `var`s of indirect-eval or direct-eval code, plain locals and parameters, and `JSVariable` stores (a Script `var`, a captured `var`, a lexical binding; unchanged there but for A1's count) | L2, L3, L4, L8; a class with a static `name` element: A1 (logical arms) |
| S3 ShadowAssign `=` write | VA L421-L426 (the `else` at L423-L426) | VA L396-L397: a call only to clear a non-definition | functions, arrows and classes written through the eval shadow or the arguments route; unchanged where the forwarded target is a `JSVariable` but for A1's count | L7; a class with a static `name` element: A1 (L7's `=` write) |
| S4 ShadowAssign logical arm | VA L455-L466 (call L464-L465) | VA L432: `Visit(right)`, no call | as S3, by `||=`, `&&=`, `??=` | L7; A1 (logical arms) |
| S5 AssignIdentifier logical arm | VA L592-L597 (`NamedRight`, call L596-L597), used at L610 (a with object) and L619 (no with object) | VA L568, L577: `Visit(right)`, no call | functions, arrows and classes on a name with no static slot: a with object's property, the global object's property; unchanged where the dynamic store reaches a `JSVariable` but for A1's count | L5; A1 (logical arms) |

Not added (a call at the same place at o3e): VA's `=` arms (src-c1 L228-L231, L240-L250, L289-L295, L586-L588 against
o3e L221-L225, L233-L243, L282-L288, L551-L553), where src-c1 changes the condition (equal for `=`, design 3.3) and the
name string (equal but for L6's temporaries); VD L68-L69's hint (o3e L63-L64; its name only, L6); VO's four arms,
`ApplyFieldFunctionName` and the spill (36 naming lines at o3e and in src-c1; value-equal, design 3.4); MF and FC hold
no naming call. So every added call is S1-S5, and each is listed: functions and arrows under L1-L8, classes without a
static `name` element under the same lines, classes with one under A1 as restated here. No site is left unlisted.

#### C.3.2 Gated reach, with each count's source

- **L7's forms** (S3, S4): SHADOW_ASG 0 on snippets-d-82, b1probes-86, the bundle, the vectors and the three e
  populations: scan3f's per-population summaries `rb24/work/design/scan-out/{snip82,b1p86,bundle,vec,e}-summary.json`
  hold no SHADOW_ASG entry, while the scan's own self-test finds 1 (`selftest-summary.json`); design 3.9 L7 and 5.4
  ("SHADOW_ASG and UNDECL_LOG: 0 on every gated input"). Step c: design 7.3's step-c read holds only `Issue763Tests`
  L142 and `Issue847Tests` L86-L92, neither an eval shadow or arguments write.
- **A1's forms** (S2-S5 with a class carrying a static `name` element; S1 adds none): STATICNAME 0 on every gated
  population (design 3.9's A1 row and 7.3, the review scan `rb24/work/review-model-soundness/scan-review.js`, "an
  anonymous class with a static element keyed `name` at any named-evaluation site"); the e lists: 0 of 4360 extracted
  files with a static `name` element (the RB-26 trace-and-reach lens's grep, `s155/rb26-wf-output.md` d466eeb8);
  step c: a git grep at o3e over Compiler.Tests, Parser.Tests and Integration.Tests for a static `name` element
  (`static name`, quoted or bracketed, then `=` or `(`) finds 4 lines in 1 file (`ForLoopPreparationTests.cs` L109,
  L185, L188, L189), each a C# `static name =>` lambda: 0 classes.
- So A1's gated reach is **0** under 153a, as under 152a; the gated moves stay V039, V041 and V042; the allow file
  (`rb24/allow-prev-3f.draft.tsv` f728a177, data rows d32ceeb7) and admit-v13.tsv L2260-L2262 (57368f73) are
  unchanged; sections E and F stand.

#### C.3.3 The 17 drafts: `predictions-3f-c1.tsv` (8f8cb7fe) unchanged

No draft holds a class at L7, a class with an object-valued static `name` at a logical arm, or a throwing `toString`,
so 153a moves no cell. Row by row (sites as C.3.1):

| Draft | Its naming sites under src-c1 | Why column 6 stands |
|---|---|---|
| 3f-01-indirect-var-kinds | S1 (L1): function, arrow, async function, generator | no class; `f1,g1,h1,i1` |
| 3f-02-indirect-logical | S2 (L2): `b1 \|\|=` function, `c1 &&=` arrow, `d1 ??= class {}` | `d1`'s class has no static `name` element (pending `""`, no user `toString`): L2's toward move, not A1; `b1,c1,d1` |
| 3f-03-with-var | S1 (L5): `var f3` in `with` | function only; `f3\|undefined` |
| 3f-04-dynamic-logical | S5 (L5): `a4 ??=` at L610, `u4 ??=` at L619 | functions only; `a4\|u4` |
| 3f-05-eval-shadow | S3 (`h5 =`), S4 (`h6 ??=`) (L7) | functions only, no class at L7; the forwarded write infers at o3e; `h5\|h6`, byte-equal to c3f-diag-1 |
| 3f-06-unchanged-sites | `(a7) ??=` (no name: the clear), `let l7` (S1 at a lexical `JSVariable`), `e7 =` (an `=` arm, o3e's call), `w7` (own name), `(0, function)` (none) | no class; `,l7,e7,w7,` |
| 3f-07-k7-paren-destructuring | destructuring defaults (no hunk; 149a) | no S1-S5 site; `a8\|t8` |
| 3f-08-k7-jsc238 | `C9`, `E9` declarators (no wrapper for a class, 152a), `D9 =` (a Script `var`'s `=` arm, o3e's call) | no class at a logical arm or L7; `C9\|D9\|function` |
| 3f-09-class-name-before-statics | `C10 =` (o3e's call), object entries (VO, no new call), `D10` declarator (no wrapper) | no class at S2-S5; `\|\|\|D10` |
| 3f-10-store-inference | `a11 ??= arr11[0]` (the model passes no name: no wrapper) | no S1-S5 call; `\|a11\|`, byte-equal to c3f-diag-1 |
| 3f-11-object-and-fields | VO only (no new call) | `m,n,x1,[d],get g,,__proto__,#m,f,__proto__` |
| 3f-12-literal-keys | VO only (no new call) | byte-equal to c3f-diag-1 |
| 3f-13-direct-eval-global | S1 (`f14`), S2 (`a14 ??=`) (L8) | function and arrow only; `f14\|a14` |
| 3f-14-for-head-temps | S1 (`f15`, L6); `C15` at a `const` head (the hint, no wrapper); `D15 =` in a `let` head (an `=` arm, o3e's call, L6's name) | no class at S2-S5; `f15\|C15/C15\|D15` |
| 3f-15-function-locals | S1 (`f16`, `g16`), S2 (`a16 ??=`, `b16 \|\|=`) (L4); `e16 =` (o3e's call) | functions and arrows only; `f16,g16,a16\|b16\|e16\|c16` |
| 3f-16-direct-eval-in-function | S1 (`f17`); `a17 ??=` (a logical arm on the function's own `var`) | functions only; `f17\|a17`, byte-equal to c3f-diag-1 |
| 3f-17-static-name-field | S2 (`a18 ??= class { static name = '' }`, L2: a root `var`, the store names nothing); `b18`, `C18` declarators (no call, 152a) | A1's rename gives field 1 `a18`; `a18`'s static `name` is a string (no user `toString`), and the declarators add no call, so `n18` stays o3e's 2 (both from C18's Script store, A.3); no class at L7 and no throwing `toString`: `["a18",""]\|2\|object` |

`predictions-3f-c1.tsv` stays final and unedited. Its 3f-17 direction text "away at the logical arm only (A1 restated
under 152a)" reads, under 153a, as "away at the logical arms and L7's `=` write (A1, C.3)", with no cell change: the
row holds no L7 form. What c3f-diag-2 must show is section D's list, unchanged.

`b1/c3f/design-check-o3f-c2.md` (RB-27) rewrites `design-check-o3f-c1.md`'s A1 row and O-4 to this section, citing the
src-c1 lines above (the -c1 file is not edited).

### C.4 The message's items (148a: the message names each change)

`b1/c3f/message-3f-c1.txt` (2014fff8) replaces `message-3f.txt` (cf76ffc1, superseded, unedited): the first bullet says a
declarator passes the name to an anonymous function or arrow explicitly and an assignment or logical assignment to a
function, arrow or class, and lists "a top-level var in indirect-eval code or in a direct eval's code"; the third bullet
adds "the declarator adds no second naming call for it"; the listed changes add L8 ("the same declarators and logical
assignments in a direct eval's code at a script's top level, for a var new to the script, where the script declares a
binding of its own"), keep L3 as the function form ("the same in a direct eval's code inside a function, for a var new
to the function"), widen L4 ("a function's plain local var or parameter, or a class static block's plain var"), and
reword A1 by the store kind and to the logical assignment only ("One away from it, at a logical assignment only: an
anonymous class whose static name field is an empty string now takes the assigned name where the store does not itself
name it, and an object-valued static name field is converted to a string once more there."). **Under 153a that
sentence is rewritten** in `b1/c3f/message-3f-c2.txt` (RB-27; `message-3f-c1.txt` not edited; the -c1 -> -c2 diff is
`rb27/work/message-c1-to-c2.diff`), which changes nothing else: "One away from it, at a logical assignment and at an
eval shadow's or an arguments write by plain assignment, not at a declarator: an anonymous class whose static name
field is an empty string now takes the assigned name where the store does not itself name it, and an object-valued
static name field has its toString called once more there, so a toString that throws now throws." Every other item
stays as -c1 writes it: L1, L2, L8, L3 as the function form, L4 with a class static block's plain var, L5, L6, L7,
and the items left (148a: the message names each change).

## D. The diag column restated: `s155/rb26/predictions-3f-c1.tsv`

Same 18 lines and 8 columns as `predictions-3f.tsv` (8b6c8004); 21 cells changed on 7 rows, made by
`rb26/work/make_predictions_c1.py` (a8bfc65a, each old value asserted); `predictions-3f-c1.tsv`
`8f8cb7fe9ec55d9f9cd9d589f61275faeb215ef4208b4003949c7e88cca75aae`; its diff against 8b6c8004 is
`rb26/work/predictions-3f-c1.diff` (088b5bc3: hunks 6c6, 11c11, 13,15c13,15, 17,18c17,18).
The rows 151a names are 3f-13 and 3f-17; the others (3f-05, -10, -12, -14, -16, and 3f-16's direction) are filled
under design 7.2's reading rule ("the base run decides" for the open and DIAG rows) and 150a (c3f-diag-1 on o3e is
the base), from `b1/c3f/diag-1-reading.md` section 3, with no conflict.

| Draft | Cells changed | Old | New |
|---|---|---|---|
| 3f-13-direct-eval-global | class; predicted o3e; basis; direction | `EXPECT`; `f14\|a14`; "RECORDED analogue: vectors ne1/0019 and 0020 match at 3e"; `unchanged` | `DECISIVE`; `\|`; observed + traced (A.1); "toward (moved: addendum L8 ...)" |
| 3f-17-static-name-field | predicted o3e; basis; direction | `["",""]\|1\|object`; "the Script var's setter calls ToString once"; "away (R-3f-7): ... one more ToString call per declarator or logical arm" | `["",""]\|2\|object`; observed + traced (A.3); "away at the logical arm only (A1 restated under 152a) ... the toString count equals o3e's 2" |
| 3f-05-eval-shadow | predicted o3e; basis; direction | `h5\|h6 (medium; the base run decides)`; ...; "unchanged, or toward if ..." | `h5\|h6`; observed; `unchanged` |
| 3f-10-store-inference | predicted o3e; basis; predicted 3f | `[open]`; ...; `= o3e` | `\|a11\|`; observed; `\|a11\|` |
| 3f-12-literal-keys | predicted o3e; basis; predicted 3f | `[open]`; ...; `= o3e` | `1000,16,0.5,1000,10,16` (both) ; observed |
| 3f-14-for-head-temps | predicted o3e; basis | `[open: a loop temporary's name]`; ... | `0:1\|0:2/0:2\|0:3`; observed |
| 3f-16-direct-eval-in-function | predicted o3e; basis; direction | `[open]`; ...; "toward where o3e gives ''" | `f17\|a17`; observed; "unchanged (o3e gives no empty name here ...)" |

The predicted-3f column (column 6) is unchanged on every row but 3f-10 and 3f-12, where "= o3e" is written as its
value. **What c3f-diag-2 must show** (design 7.2's rule, now against this file): 3f-01, -02, -03, -04, -13, -14, -15
at node's answer (moved from c3f-diag-1); 3f-05, -06, -07, -08, -09, -10, -11, -12, -16 byte-equal to c3f-diag-1; 3f-17
`["a18",""]|2|object` (field 1 moved, the count 2 equal to c3f-diag-1). Counts: 7 DECISIVE (01-04, 13, 15 toward; 17
away), 5 EXPECT (06, 07, 08, 09, 11), 5 DIAG (05, 10, 12, 14, 16). Any c3f-diag-2 row different from column 6 is a
design revision under 7.2's rule; with the diag budget then spent, a stop.

## E. Design 9's step predictions, step by step

| Step | design 9 | After this addendum | Why |
|---|---|---|---|
| a | equal row for row; `stop=0 note=1374 rows=213926` | **confirmed** | the remake adds one type test at a declarator; no parser, model or map change from src |
| b | equal row for row; `stop=0 note=700 rows=107196` | **confirmed** | as design 9; no class-at-declarator test reads a static name's toString count |
| c | equal to 3e's c-35c row for row; `stop=0 note=0 rows=7552` if the timing test passes its first taking | **confirmed** | step-c sources: 38 direct-eval lines read only an error's `constructor.name` (A.4); the remake's per-declarator type test is constant time; timing per design 6 (a fail-then-pass stops, Q-155-115 on stop) |
| d | 3 probe moves (V039, V041, V042), each allowed; `stop=0 note=200 rows=111716`; INFO 97; vectors `ne1/0001`-`0021` match; V040 `""`, V043 `""`, V044 `"#m"`, V045 `"k"`; 82 snippets and 86 probes unchanged | **confirmed**: NOTE 200 (194 against `$REF` as at 3e + 3 admitted + 3 against 3e), INFO 97; `ne1/0019`, `0020`, `0021` **match** (`"f"`, `"a"`, `"x"`, now L8 forms named at o3e and 3f, A.2); `syntax/lexical/asi/0005` **match** (value 2); every other vector as at 3e | L8's gated answer reach 0; the remake's 0 |
| e-eval-neg | equal; `stop=0 note=0 rows=694` | **confirmed** | EVDG 0, STATICNAME 0 |
| e-annexb-neg | equal; `stop=0 note=0 rows=2102` | **confirmed** | as above |
| e-class-neg | equal; `stop=0 note=0 rows=5924`; `class-name-static-initializer-default-export.js|original` stays failed | **confirmed** | static blocks 0 files; STATICNAME 0; CreateClass and Module.cs unchanged (149a) |

**The allow file** (`rb24/allow-prev-3f.draft.tsv` f728a177, 3 data rows d32ceeb7: `d|probe|V039-NE1` `""` -> `"f"`,
`d|probe|V041-NE1` `""` -> `"a"`, `d|probe|V042-NE1` `""` -> `"x"`) and **admit-v13.tsv L2260-L2262** (57368f73) are
**confirmed unchanged** (`b1/c3f/keyform-o3f-c1.md`). No new gated move, no allow or admit change, no 6th path, no v13
change.

## F. Design 7.4's development prediction: confirmed

c3f-dev1 (development budget <=3): snippets-d-82 under `b1/c3e/expected-snippets-3e-dev.tsv` (d35b286c) all EQUAL (EVDG
0, STATICNAME 0 in that population); b1probes-86 with 105a's options, `--commit-id 3f` and `--b1ref-list` from
`b1ref-list-for 3f`: 86 MATCH (`rs2-arrow-param-eval-arguments` named `f` at 3f, reads no name); CLEAN needs 86 MATCH,
0 exception lines, 0 build warnings. **devcmp against `b1/dev/c3e-dev1`**: `probes-bundle/answers.tsv` and
`probes-bundle/transcript.txt` differ **only** on V039 `"f"`, V041 `"a"`, V042 `"x"`; every other compared file EQUAL.
Unchanged by the remake (it moves no gated form) and by L8 (no development input holds it).

## G. What stays

- design-3f f05dd7a5 is not edited; its sections 1-12 stand but for the restatements above (3.2's Script-level sentence
  read as replaced by L8 for a new `var`; 3.9 L3 and L4 restated, L8 added, A1 restated under 152a and 153a (C.3: the
  logical arms and L7's `=` write); 7.2's 3f-13 and 3f-17 rows and the open rows as `predictions-3f-c1.tsv`; 7.3's
  basis for `ne1/0019`-`0021` replaced by A.2; 5.1 R-3f-7's "adds one `toString` call per declarator or logical arm"
  read as "per logical arm and per L7 `=` write", with a throwing `toString` throwing where the store names nothing).
- The 5 declared paths (design 3.0) and `deleted.txt` (empty); CreateClass.cs, Module.cs, JSVariable.cs unchanged (149a,
  152a options 2-3 not taken; Q-155-121's options 2-3 not taken under 153a).
- 149a's items (K7 destructuring defaults, the class name before statics incl. the e-class-neg default-export row,
  literal-key strings) as at o3e.
- Budgets: compile 0/6 spent, development 0/3, diag 1/2 (c3f-diag-2 only left; one retake only on a cause outside the
  code), modules 0. Q-155-115 held for a timing-only step-c stop; Q-155-106 reserved; Q-155-121 answered by 153a
  (C.3); NEXT_Q Q-155-122.
- Carried nits (SI-4 (2) and (3)): AssignIdentifier's logical path compiles the right side twice; the eval shadow's
  parenthesised `(x) ??= function(){}` adds no clear. To 3g, unchanged at 3f.
