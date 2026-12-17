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

Files this addendum goes with: `s155/rb26/predictions-3f-c1.tsv` (8f8cb7fe, section D), `b1/c3f/remake-c1.md`
(c0aa06f1), `b1/c3f/src-c1` (sums `src-sums-o3f-c1.txt` 7d3f1b88), `b1/c3f/design-check-o3f-c1.md`,
`b1/c3f/rescan-o3f-c1.md`, `b1/c3f/comment-rule-o3f-c1.md`, `b1/c3f/keyform-o3f-c1.md`, `b1/c3f/message-3f-c1.txt`
(2014fff8).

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
declarator and logical arm" is restated in C.3 as the logical arms only (152a); at a declarator 3f adds no call.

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

### C.3 A1: held for Q-155-121 (the c0 restatement does not stand)

The c0 text restated A1 (away) as "at a **logical assignment** (L2-L5, L8 sites) only: an anonymous class whose static
`name` field holds `""` (or a value whose string is `""`) is renamed with the assigned name where the store does not
itself name it; and an object-valued static `name` field's `toString` is called once more at every logical arm that
passes a name, Script code included", and recorded a throwing `toString` as part of A1. Two points keep that from
standing:

- **L7 is left out.** src-c1's ShadowAssign wraps the right side with the model's name at its `=` arm (src-c1 VA
  L421-L426) and its logical arm (L455-L466), a class included; o3e's `=` arm added no call for a definition (o3e VA
  L396-L397). A class at `=` gets no hint (only a declarator sets one), so at L7's `=` arm 3f adds one `toString`
  call of an object-valued static `name` (a throw if it throws) and, where the forwarded target is not a `JSVariable`,
  renames a class whose static `name` is `""`. The frozen design's A1 named the rename "at an L1-L7 site" but the
  extra call only "at every declarator and logical arm"; the c0 list drops L7 altogether. Gated reach 0 (SHADOW_ASG
  0, STATICNAME 0).
- **The throw.** At a logical arm whose store names nothing (a plain local or parameter, an eval root variable) o3e
  makes no call and node returns; 3f's call throws if the `toString` throws. Q-155-120's Seen said a throw is outside
  what 148a accepted, and 152a's label does not name one; recording it as covered is a reading the session cannot
  make.

Both go to the owner as **Q-155-121** (`b1/c3f/q-155-121-draft.md`; option 1, recommended, lists both under A1 with
no code change; option 2 remakes VisitAssignmentExpression.cs so classes skip the new wrappers; option 3 is the
runtime test, a sixth path). Until it is answered A1's text is open and the stage stops before mk-tree. What does
not depend on the answer: at a **declarator** 3f adds no call and renames no class (A.3, src-c1 VD L93); 3f-17
`["a18",""]|2|object` holds under option 1 (option 2 makes field 1 `""`; option 3 moves the count toward node's
0); gated reach 0 under every option. `design-check-o3f-c1.md`'s A1 row and O-4 are held with this section.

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
name it, and an object-valued static name field is converted to a string once more there."). **That A1 sentence is
held with C.3**: it leaves out L7's `=` arm; the message is rewritten as a -c2 record under Q-155-121's answer
(`message-3f-c1.txt` not edited).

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
  read as replaced by L8 for a new `var`; 3.9 L3 and L4 restated, L8 added, A1 restated to the logical arms; 7.2's
  3f-13 and 3f-17 rows and the open rows as `predictions-3f-c1.tsv`; 7.3's basis for `ne1/0019`-`0021` replaced by A.2;
  5.1 R-3f-7's "adds one `toString` call per declarator or logical arm" read as "per logical arm").
- The 5 declared paths (design 3.0) and `deleted.txt` (empty); CreateClass.cs, Module.cs, JSVariable.cs unchanged (149a,
  152a options 2-3 not taken).
- 149a's items (K7 destructuring defaults, the class name before statics incl. the e-class-neg default-export row,
  literal-key strings) as at o3e.
- Budgets: compile 0/6 spent, development 0/3, diag 1/2 (c3f-diag-2 only left; one retake only on a cause outside the
  code), modules 0. Q-155-115 held for a timing-only step-c stop; Q-155-106 reserved; Q-155-121 drafted (C.3; the
  c0 text's "none drafted" is withdrawn); NEXT_Q Q-155-122.
- Carried nits (SI-4 (2) and (3)): AssignIdentifier's logical path compiles the right side twice; the eval shadow's
  parenthesised `(x) ??= function(){}` adds no clear. To 3g, unchanged at 3f.
