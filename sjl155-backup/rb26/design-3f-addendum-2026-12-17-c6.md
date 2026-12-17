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

**Revision c4** (stage RB-28, B1_STAGE=RB-28, the addendum c4 writer, 2026-12-17; records `b1/notes/RB-28-actions.log`).
This text is `s155/rb26/design-3f-addendum-2026-12-17-c4.md`. It adds to design-3f (f05dd7a5, frozen, not edited) and
carries the c3 text `design-3f-addendum-2026-12-17-c3.md` (ef0ac616) whole; c3, c2 (745d4bb6) and the c0 text
(57562bbf) are not edited. 151a ("Trace, then addendum (Recommended)"), 152a ("Functions only at declarators
(Recommended)") and 153a ("List both under A1 (Recommended)") stay binding as above. It carries out the owner's
answers (verbatim labels):

- **154a** (Q-155-122, `b1/c3f/q-155-122-draft.md` d3a88d05): "List them, no code (Recommended)": no code change;
  src-c1 (7d3f1b88) stands; a dated addendum c4 (c3 unedited) adds a toward line L9: a logical arm or an L7 `=` write
  (sites S2-S5) to a read-only binding (a sloppy named function expression's own name, a `const`, a class's inner
  name; o3e's setter names nothing there, 3f names the value first, so a function there now takes the name); it
  restates A1: the carve-out applies only to a writable `JSVariable`, and a read-only binding counts as a store that
  names nothing; the rename covers a static name of `""` or `"native"`, or any value whose runtime string is one of
  them (a Symbol with no, an empty or a `"native"` description, an object whose string is one of them); the extra
  `toString` call is "at least once more"; c4 corrects design 5.1 R-3f-7's reading of `HasPlaceholderName` and
  declares c3's A.3 and G edits; the message and design check get -c3 rewrites; predictions unchanged; then mk-tree
  and c3f-diag-2.
- **155a** (Q-155-123): "List reach-0, no stop (Recommended)": for the rest of 3f only, an effect found by code
  reading that changes no gated input (reach 0, each count with its source) and needs no code change is listed in a
  dated addendum (toward or away from the specification, reviewed) and the stage goes on; anything with gated reach,
  a code change, a new file or a changed prediction still stops and goes to the owner.

What c4 changes against c3 (the whole diff is `rb28/work/addendum-c3-to-c4.diff`): this note; the files the addendum
goes with (the -c3 message and design check); a new B.2 (the line L9); C.3 (its heading, a 154a sentence, A1 restated
under 154a and design 3.9's A1 row); C.3.1 (the S1-S5 rows and the closing paragraph: L9, and L6 at S2 under 155a);
C.3.2 (L9's and the widened A1's gated reach, each count with its source); C.3.3's lead sentence; a C.4 paragraph on
the -c3 message; G's first, second and fourth items; and a new section H (H.1 every binding kind each added call
reaches; H.2 R-3f-7's reading corrected; H.3 c3's A.3 and G edits declared; H.4 the 155a listings; H.5 predictions,
steps, allow and admit confirmed). Every other line is byte-equal to c3. No code change, no new declared path, no
predictions cell, no gated move, no allow or admit change.

**Revision c5** (stage RB-28, B1_STAGE=RB-28, the addendum fixer, 2026-12-17; records `b1/notes/RB-28-actions.log`).
This text is `s155/rb26/design-3f-addendum-2026-12-17-c5.md`. It carries the c4 text
`design-3f-addendum-2026-12-17-c4.md` (c3e56458) whole; c4, c3 (ef0ac616), c2 (745d4bb6), the c0 text (57562bbf) and
design-3f (f05dd7a5) are not edited. 151a-154a stay binding as above. Under 155a ("List reach-0, no stop (Recommended)")
it lists the effects and corrections that the three RB-28 addendum lenses (sites-and-reach, texts,
procedure-and-records) found by code reading and that hold against the files: each changes no gated input (reach 0, each
count with its source, I.6) and needs no code change, no new path and no prediction change, so the stage goes on
(section I). The 154a text after its verbatim label in the Revision c4 note is a gloss of the brief's wording, which
reads "(incl. a Symbol with no, empty or "native" description, an object whose string is one of them)"; the records
(common-rules L1176) read "(incl. a Symbol with no, empty or native description)"; the label "List them, no code
(Recommended)" is verbatim.

What c5 changes against c4 (the whole diff is `rb28/work/addendum-c4-to-c5.diff`): this note; the files list (the -c4
message and design check); C.2's last sentence (L4's plain local, I.5); C.3's test predicate (the runtime string through
`ToString` overrides, I.2), its rename bullet (an own `name` data property a static block defines, I.3), its extra-call
and throw bullets (I.1, I.2, I.4) and design 3.9's A1 row; C.3.2's L9 bullet (the recount called approximate, I.6); a
C.4 paragraph on the -c4 message; H.2's runtime string and last sentence; H.4 (2)'s last sentence and H.4 (3) (I.4); and
a new section I. Every other line is byte-equal to c4. No code change, no new declared path, no predictions cell, no
gated move, no allow or admit change.

**Revision c6** (stage RB-28, B1_STAGE=RB-28, the review fixer of part A, 2026-12-17; records
`b1/notes/RB-28-actions.log`). This text is `s155/rb26/design-3f-addendum-2026-12-17-c6.md`. It carries the c5 text
`design-3f-addendum-2026-12-17-c5.md` (4ee94516) whole; c5, c4 (c3e56458), c3 (ef0ac616), c2 (745d4bb6), the c0 text
(57562bbf) and design-3f (f05dd7a5) are not edited. 151a-154a stay binding as above. Under 155a ("List reach-0, no stop
(Recommended)") it lists the three reach-0 items the part A0 verifier carried for a dated c6 (`b1/notes/RB-28-report.md`
section 6 item 1) and the part A review's code-reading notes and record slips, as checked against the files: each
changes no gated input (reach 0, each count with its source, J.1-J.3, J.6) and needs no code change, no new path and no
prediction change, so the stage goes on (section J). Part A ran before this text: o3f f95342dc (tree f739ad6e) was made
from src-c1 with `message-3f-c4.txt`, and c3f-compile-1, c3f-dev1 and c3f-diag-2 came out as predicted.

What c6 changes against c5 (the whole diff is `rb28/work/addendum-c5-to-c6.diff`): this note; a note after the files
list (no -c5 message or design check, J.7; the design check's L9 row label, J.5); C.3's and H.2's pending-flag sentences
(J.3); H.4 (2)'s and I.5's source-name sentences (J.1); and a new section J. Every other line is byte-equal to c5. No
code change, no new declared path, no predictions cell, no gated move, no allow or admit change and no message change.

Files this addendum goes with: `s155/rb26/predictions-3f-c1.tsv` (8f8cb7fe, section D), `b1/c3f/remake-c1.md`
(c0aa06f1), `b1/c3f/src-c1` (sums `src-sums-o3f-c1.txt` 7d3f1b88), `b1/c3f/design-check-o3f-c4.md` (RB-28
fixer, 33dc5e9c; it replaces `design-check-o3f-c3.md` 37a5149b, not edited), `b1/c3f/rescan-o3f-c1.md`,
`b1/c3f/comment-rule-o3f-c1.md`, `b1/c3f/keyform-o3f-c1.md`, `b1/c3f/message-3f-c4.txt` (RB-28 fixer, 973117f8; it
replaces `message-3f-c3.txt` 72221cc1, not edited).

c6 makes no -c5 message and no -c5 design check (J.7): `b1/c3f/message-3f-c4.txt` (973117f8) stays the final message,
cmp-equal to o3f's body; in `b1/c3f/design-check-o3f-c4.md` (33dc5e9c, not edited) the L9 row's label
`(message-3f-c3.txt)` reads `(message-3f-c4.txt)`, its quoted wording being byte-present in both (J.5).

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

### B.2 The new line L9 (toward the specification), listed under 148a and 154a (c4)

Added to design 3.9's table, after L8 (o3e line numbers unless marked src-c1):

| Line | Form (sites) | o3e | 3f | spec / node | Draft | Gated reach |
|---|---|---|---|---|---|---|
| **L9** | a logical assignment (`\|\|=`, `&&=`, `??=` to an unparenthesised name: S2 static slot, S4 eval shadow, S5 no static slot) or an L7 `=` write (the eval shadow's or the arguments route's, S3) of an anonymous function, arrow, async function, generator or class to a **read-only binding**: a sloppy named function expression's own name (`C/Declarations/FastCompiler.CreateFunction.cs` L729, `throwOnWrite: isStrictFunction`), a `const` (VD L157; a destructured `const`, VA L712), a class's inner name (`C/Declarations/FastCompiler.CreateClass.cs` L769), and a module's import bindings (H.4 (1)); reached through a static slot (S2), an eval shadow's forwarded `SetValue` (S3, S4: `R/EvalShadowVariable.cs` L48-L53, L89-L99) or the dynamic store (S5: `E/JSContext.cs` L1431-L1442) | `""`: the setter names only a writable binding (`R/JSVariable.cs` L217-L224) and otherwise throws a TypeError or ignores the write (L226-L229), naming nothing | the name, given before the write; the write then throws o3e's TypeError (strict code, a `const`, a class's inner name, an import) or is ignored (a sloppy function expression's own name), and the assignment's value is the named function | the name (NamedEvaluation runs before PutValue) | none | 0 (C.3.2) |

Effects: sloppy `(function g() { return (g &&= function () {}).name; })()` gives `""` at o3e and `"g"` at 3f and in
node (`||=` and `??=` to a function expression's own name never assign: it holds the function). Where the write
throws, the named value is seen only through a class that its static block stored somewhere before the TypeError
(that class keeps the name the wrapper gave it: `"C"` at 3f and in the specification for a class with no static
`name` element, `""` at o3e) and through A1 (C.3: a read-only binding is a store that names nothing). The `=` arms are
not L9: o3e's static-slot `=` arms already name explicitly at a read-only binding (o3e VA L233-L243, L282-L288; src-c1
L237-L251, L289-L295), and a declarator never writes a read-only binding (a `const` is set read-only after its
initializer, src-c1 VD L169-L170). The message lists L9 (section C.4).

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
**c5 (155a, I.5):** the plain local is any non-captured, non-lexical var-scoped binding that VisitBlock gives a
`JSValue` local (`C/Statements/FastCompiler.VisitBlock.cs` L181, L237-L238): a `var`, a parameter, a function
declaration's binding in function code, a class static block's plain `var`; a function declaration's binding moves
by a logical assignment (S2) only.

### C.3 A1 restated under 153a and 154a (Q-155-121 and Q-155-122 answered)

c2 held A1 for Q-155-121: the c0 restatement ("at a **logical assignment** (L2-L5, L8 sites) only") left out L7, whose
`=` write src-c1 also wraps (src-c1 VA L421-L426; o3e VA L396-L397 made no call for a definition), and it recorded a
throwing `toString` at a logical arm as covered by 152a, a reading the session could not make. The owner answered
**153a**, "List both under A1 (Recommended)": no code change (src-c1 7d3f1b88 stands), and A1 lists both.
The owner then answered **154a**, "List them, no code (Recommended)" (the Revision c4 note): no code change, and
A1 is restated below for a read-only binding, the test's whole predicate and "at least once more" (c3's 153a
wording stays in c3, ef0ac616, not edited).

**A1 (away from the specification), as 153a and 154a restate it.** At the **logical arms** (L2-L5, L7, L8, L9: `||=`,
`&&=`, `??=` of an anonymous class to an unparenthesised name) and at **L7's `=` write** (the eval shadow's and the
arguments route's writes in ShadowAssign, L9's included), 3f names an anonymous class explicitly as part of evaluating
the right side, through the runtime's placeholder test (`R/JSVariable.cs` L24-L45, `HasPlaceholderName`, read only and
unchanged). The test reads the class's own `name` data property (an accessor or no property: false, no call,
L29-L31), takes its value's runtime string (L33, the value's `ToString`: a string as it is; a Symbol its description,
or `""` where it has none, `Broiler.JS/Broiler.JavaScript.BuiltIns/Symbol/JSSymbol.cs` L91; an ordinary object or a
function the result of its `toString` method, `R/JSObject.DynamicDispatch.cs` L32-L51, which runs user code; an
object whose runtime class overrides `ToString`, that override: an array its elements' strings, an error the
builtin error string, a regexp, a generator or a typed array no user call; c5 I.2), and answers true
for `"native"` whatever the pending flag (L36-L37) and for `""` while the pending flag is set (L43-L44), which no
static element clears but through its own code (cleared only at L58, L71 and L137; c6 J.3). There:

- **the rename**: where the store does not itself name the value (an eval code's root variable, a plain local or
  parameter, a with object's or the global object's property, an eval shadow's or arguments write whose forwarded
  target is not a `JSVariable`, and **a read-only binding** of any kind, L9), a class whose own `name` data property
  (a static `name` element's value, or one a static block defines, c5 I.3) has the runtime string `""` or
  `"native"` (the string `""` or `"native"`; a Symbol with no, an empty or a
  `"native"` description; an object, an array included, whose string is one of them) is renamed with the assigned
  name, where o3e and the specification keep the value. Only where the store is a **writable** `JSVariable` named
  after the source binding does o3e's own setter already rename it (the same test, `R/JSVariable.cs` L128-L136,
  L217-L224, L376-L378), so the answer does not move there;
- **the extra call** (restated in c5, I.1, I.2 and I.4): where the store names nothing (a read-only binding
  included), o3e converts the class's own `name` value to a string 0 times and 3f at least once at every such arm
  and write that passes a name, Script code included; for an object the conversion runs user code (its `toString`,
  more where it returns another object or is reached through a getter; an array's elements; an error's `name` and
  `message`), so the user-call count goes from 0 to at least 1, but for the forms with no user call (I.2, I.4). At a
  writable `JSVariable` named after the source binding it is o3e's count plus one where 3f's test answers false, and
  equal to o3e's where the test matches or throws (I.1);
- **the throw**: so a `toString` that throws now throws where the store names nothing at o3e and node returns; at a
  read-only binding it throws its own error before the write's TypeError, or where the write was ignored. Where the
  store is a writable `JSVariable`, o3e's setter makes the same call before it writes the binding, so a throwing
  `toString` threw there at o3e too and nothing moves (one call and the same throw at both, c5 I.1). An object whose
  conversion threw once is converted afterwards with no call and no throw (the re-entry flag, I.4). Where the store
  names nothing, a cyclic array or two `toString` methods returning each other's object now recurse without bound
  (I.2);
- **a class that its static block stored somewhere** keeps the name the wrapper gave it even where the write then
  throws a TypeError: the binding's name, toward the specification (L9) for a class with no static `name` element,
  away from it (this A1) for one whose static `name` the test matches.

**A declarator adds no call** (152a; src-c1 VD L93, A.3): a class at a declarator is named by the hint at its creation
and gets no wrapper, at o3e and at 3f alike, so neither the rename, the extra call nor the throw reaches a declarator.
Design 3.9's A1 row reads accordingly: form "an anonymous class whose own `name` data property (a static element's
value or one a static block defines, c5 I.3) has the
runtime string `""` or `"native"`, or is an object, at a logical arm (L2-L5, L7, L8, L9) or at an L7 `=` write (L9's
included)"; o3e "the value (= spec) where the store names nothing, a read-only binding included; the setter's calls at
a writable `JSVariable` store (2 at a Script `var`, A.3), none at a read-only binding"; 3f "the binding's name where
the store names nothing; at least one more conversion to a string at each such arm or write, its user calls as c5
I.1-I.4 count them; a throwing `toString` throws there"; spec /
node "the value; 0 calls"; draft 3f-17 (DECISIVE); gated reach 0 (C.3.2).

#### C.3.1 Every src-c1 site that adds a naming call o3e did not make

Read against o3e by `git show 9c7a5dda` (GIT_OPTIONAL_LOCKS=0). The naming-call lines (a `PrepareAnonymousFunctionName`
call or an `anonymousClassNameHint` store) of the three naming files are 56 at o3e and 61 in src-c1
(`rb27/work/naming-sites-o3e.txt`, `rb27/work/naming-sites-src-c1.txt`); the 5 added lines are VD L94 and VA L328,
L426, L464, L596, one per site below. Functions, arrows, async functions and generators (and a class with no static
`name` element, whose name is the creation default `""` and pending) move toward the specification under the L-lines;
a class with a static `name` element moves away under A1.

| Site | src-c1 | o3e | What it names, by kind | Listed by |
|---|---|---|---|---|
| S1 declarator | VD L93-L94: `else if (d.Init is not AstClassExpression)` passes the model's name through `PrepareAnonymousFunctionNameForField` | VD L80-L81: a call only to clear a non-definition | functions and arrows only: indirect-eval root `var`s, a direct eval's new `var` in a function or at a Script's top level, plain locals, a `var` in `with`, a `const` head; unchanged at a writable `JSVariable` named after the source binding (design 3.2); never a read-only binding (a `const` is set read-only after its initializer, src-c1 VD L169-L170) | L1, L3, L4, L5, L6, L8; a class: none (152a; A1 "a declarator adds no call") |
| S2 static-slot logical arm | VA L321-L335 (call L328-L329) | VA L320-L323: `Assign(...)` or `ThroughSpeculativeSlot`, no call | functions, arrows and classes on every name with a static slot: root `var`s of indirect-eval or direct-eval code, plain locals and parameters, a for-loop carrier temporary, and `JSVariable` stores: a writable one (a Script `var`, a captured `var`, a lexical binding; unchanged there but for A1's count) and a read-only one (a sloppy named function expression's own name, a `const`, a class's inner name, an import: L9) | L2, L3, L4, L8, L9, and L6 (H.4 (2), 155a); a class with a static `name` element: A1 (logical arms) |
| S3 ShadowAssign `=` write | VA L421-L426 (the `else` at L423-L426) | VA L396-L397: a call only to clear a non-definition | functions, arrows and classes written through the eval shadow or the arguments route; unchanged where the forwarded target is a writable `JSVariable` (its `SetValue`, or `GlobalValue`, which infers) but for A1's count; a read-only forwarded target: L9 | L7, L9; a class with a static `name` element: A1 (L7's `=` write) |
| S4 ShadowAssign logical arm | VA L455-L466 (call L464-L465) | VA L432: `Visit(right)`, no call | as S3, by `\|\|=`, `&&=`, `??=` | L7, L9; A1 (logical arms) |
| S5 AssignIdentifier logical arm | VA L592-L597 (`NamedRight`, call L596-L597), used at L610 (a with object) and L619 (no with object) | VA L568, L577: `Visit(right)`, no call | functions, arrows and classes on a name with no static slot: a with object's property, the global object's property; unchanged where the dynamic store reaches a writable `JSVariable` but for A1's count; a read-only one: L9 | L5, L9; A1 (logical arms) |

Not added (a call at the same place at o3e): VA's `=` arms (src-c1 L228-L231, L240-L250, L289-L295, L586-L588 against
o3e L221-L225, L233-L243, L282-L288, L551-L553), where src-c1 changes the condition (equal for `=`, design 3.3) and the
name string (equal but for L6's temporaries); VD L68-L69's hint (o3e L63-L64; its name only, L6); VO's four arms,
`ApplyFieldFunctionName` and the spill (36 naming lines at o3e and in src-c1; value-equal, design 3.4); MF and FC hold
no naming call. So every added call is S1-S5, and each is listed: functions and arrows under L1-L9 (L6 at S2 and a module's
import bindings under L9 by 155a, H.4), classes without a static `name` element under the same lines, classes with
one under A1 as restated here (C.3, 154a); the binding kinds each site reaches are in H.1. No site is left unlisted.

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
- **L9's forms** (S2-S5 at a read-only binding; c4): this stage's recount (`rb28/work/recount_reach_c4.py`, output
  `rb28/work/recount-reach-c4.txt`; an approximate count, every hit printed, bounded in c5 I.6 by an operator-only
  recount) finds a logical assignment whose right
  side is a definition (LOGDEF, any target): e-eval-neg 0 (347 files), e-annexb-neg 0 (1051), e-class-neg 0 (2962;
  the 4360 extracted files of `rb24/work/design/lists`), snippets-d-82 0 (82), b1probes-86 0, the bundle 1 (V041,
  `var a; a ??= function () {}` in indirect-eval code: a root `var`), the vectors 6 lines holding 3 forms
  (`semantics__named-evaluation.vectors` L78/L82 `var a; a ??= ...`, L89/L93 `var b = 0; b ||= ...`, L221/L225
  ne1/0020's eval form: each a `var`); step c (a git grep at o3e over Compiler.Tests, Parser.Tests and
  Integration.Tests): `Issue763Tests` L142 and L147 (a `var`), `Issue847Tests` L86-L92 (a `let`) and
  `FreeNameScanTests.cs` L44 (C#'s own `??=`, no script): every target writable, 0 read-only. L9's `=` writes are S3
  only: SHADOW_ASG 0 (above) and an `arguments =` write of a definition (ARGSDEF) 0 in every population and in step
  c. So L9's gated reach is **0**.
- **A1 widened under 154a** (`"native"`, a Symbol, an object's or array's string): its sites are A1's (S2-S5 with a
  class carrying a static `name` element), so the counts above bound it: no gated input holds a logical assignment
  or an L7 write of a class (every LOGDEF hit is a function or arrow; SHADOW_ASG and ARGSDEF 0). A static `name`
  element of any value: STATICNAME 0 (above). The recount's wider class (a static element keyed `name`, quoted or
  computed, or a static block's `defineProperty(this, 'name'`): e-class-neg 23 lines, every one a computed key whose
  value is not `name` (`static [x]` with `x` `"prototype"` or `'constructor'`, `static ['constructor']`,
  `static ['prototype']`, `static [i++]`, `static [computed]` with `'h'`, `static [abruptCompletion()]`), snippets-d-82
  1 (a comment line of `3b-09-function-ctor-params-static.js`), b1probes-86 2 (`ff6-key-static-field-*`: the key
  `"k"` on a declared `class C`), 0 elsewhere; the quoted string `"native"`: 0 in every population, and 4 lines in
  step c's sources, each a comment or an Intl list (`Issue751Tests` L35, `Issue753Tests` L273, `Issue847Tests` L137,
  `Issue849Tests` L16). So the widened A1's gated reach is **0**.
- So A1's gated reach is **0** under 153a and 154a, as under 152a, and L9's is **0**; the gated moves stay V039, V041
  and V042; the allow file (`rb24/allow-prev-3f.draft.tsv` f728a177, data rows d32ceeb7) and admit-v13.tsv
  L2260-L2262 (57368f73) are unchanged; sections E and F stand.

#### C.3.3 The 17 drafts: `predictions-3f-c1.tsv` (8f8cb7fe) unchanged

No draft holds a class at L7, a class with an object-valued static `name` at a logical arm, or a throwing `toString`,
so 153a moves no cell; and no draft holds a read-only target (every logical arm and L7 write of the 17 drafts
stores to a writable binding, H.5), a static `name` of `"native"`, a Symbol, or an object or array whose string
is `""` or `"native"`, so 154a moves no cell either. Row by row (sites as C.3.1):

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

**Under 154a** (c4) `b1/c3f/message-3f-c3.txt` (RB-28; `message-3f-c2.txt` e934c263 not edited; the -c2 -> -c3 diff
is `rb28/work/message-c2-to-c3.diff`) adds L9 as the last toward item ("and a logical assignment, or such a write, to
a read-only binding (a function expression's own name, a const, a class's inner name or an import), which named
nothing before") and rewrites the A1 sentence: "One away from it, at a logical assignment and at an eval shadow's or
an arguments write by plain assignment, not at a declarator: an anonymous class whose static name field's string is
empty or "native" (a Symbol with no, an empty or a "native" description included) now takes the assigned name where
the store does not itself name it, a read-only binding included, and an object-valued static name field has its
toString called at least once more there, so a toString that throws now throws." Every other line stays as -c2.

**Under 155a** (c5, I.7) `b1/c3f/message-3f-c4.txt` (the RB-28 addendum fixer; `message-3f-c3.txt` 72221cc1 not edited;
the -c3 -> -c4 diff is `rb28/work/message-c3-to-c4.diff`) names I.5's L4 and L6 forms and rewrites the A1 sentence for
I.2-I.4; its wording is quoted in I.7. Every other line stays as -c3.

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
  read as replaced by L8 for a new `var`; 3.9 L3 and L4 restated, L8 and L9 added, A1 restated under 152a, 153a and
  154a (C.3: the logical arms and L7's `=` write, a read-only binding counted as a store that names nothing, the
  test's whole predicate); 7.2's 3f-13 and 3f-17 rows and the open rows as `predictions-3f-c1.tsv`; 7.3's basis for
  `ne1/0019`-`0021` replaced by A.2; 5.1 R-3f-7's reading of `HasPlaceholderName` corrected in H.2, and its "adds
  one `toString` call per declarator or logical arm" read as "at least one more per logical arm and per L7 `=`
  write, a read-only binding included, none at a declarator", with a throwing `toString` throwing where the store
  names nothing).
- The 5 declared paths (design 3.0) and `deleted.txt` (empty); CreateClass.cs, Module.cs, JSVariable.cs unchanged (149a,
  152a options 2-3 not taken; Q-155-121's options 2-3 not taken under 153a; Q-155-122's options 2-3 not taken under
  154a).
- 149a's items (K7 destructuring defaults, the class name before statics incl. the e-class-neg default-export row,
  literal-key strings) as at o3e.
- Budgets: compile 0/6 spent, development 0/3, diag 1/2 (c3f-diag-2 only left; one retake only on a cause outside the
  code), modules 0. Q-155-115 held for a timing-only step-c stop; Q-155-106 reserved; Q-155-121 answered by 153a
  (C.3), Q-155-122 by 154a (B.2, C.3, H) and Q-155-123 by 155a (H.4); NEXT_Q Q-155-124.
- Carried nits (SI-4 (2) and (3)): AssignIdentifier's logical path compiles the right side twice; the eval shadow's
  parenthesised `(x) ??= function(){}` adds no clear. To 3g, unchanged at 3f.

## H. Revision c4 under 154a and 155a: binding kinds, R-3f-7, declared edits, listings

### H.1 Every binding kind each added naming call reaches

Read against o3e (`git show 9c7a5dda`, GIT_OPTIONAL_LOCKS=0) for the five sites of C.3.1 (src-c1 VD L93-L94; VA
L321-L335, L421-L426, L455-L466, L592-L597); line numbers are o3e's unless marked src-c1. "Unchanged" means o3e's store
already names the value with the same name, so only A1's count moves; "names nothing" means o3e's store gives the
value no name, so 3f's explicit name is the listed move there, and A1's rename, call and throw apply.

| Binding kind the store reaches | S1 declarator | S2 static-slot logical arm | S3 ShadowAssign `=` | S4 ShadowAssign logical | S5 AssignIdentifier logical |
|---|---|---|---|---|---|
| K1 a writable `JSVariable` named after the source binding: a Script binding (`Value` setter `R/JSVariable.cs` L217-L224, or `GlobalValue` L376-L403), a captured `var`, a lexical binding, an eval shadow that owns its value (`R/EvalShadowVariable.cs` L95-L96), the arguments holder's own binding | unchanged | unchanged (A1 count) | unchanged (A1 count) | unchanged (A1 count) | unchanged where the dynamic store reaches one (`E/JSContext.cs` L1431-L1442: a direct-eval binding's `SetValue`, a registered global's `Value`) (A1 count) |
| K2 a read-only `JSVariable`: a named function expression's own name (CreateFunction L729), a `const` (VD L157; destructured, VA L712), a class's inner name (CreateClass L769), a module's import bindings (H.4 (1)) | never (a `const` is set read-only after its initializer, src-c1 VD L169-L170) | names nothing: **L9** | names nothing (the forwarded `SetValue`, `R/EvalShadowVariable.cs` L48-L53, reaches the setter's L226-L229): **L9** | as S3: **L9** | names nothing where the dynamic store reaches one: **L9** |
| K3 an eval shadow that forwards: to a `JSVariable` by `SetValue` (writable: K1; read-only: K2), by `GlobalValue` (`R/EvalShadowVariable.cs` L50-L51; the setter infers and tests no read-only flag: K1), or to no binding (`outer == null`, L48-L49: the write is dropped) | not reached | not reached (a shadow is S3, S4) | K1 or K2 as forwarded; no binding: names nothing, **L7** | as S3 | not reached |
| K4 the arguments route (src-c1 VA L205-L208): the holder's own binding (K1, or a slot that is not a `JSVariable`: L7) or an arrow's eval shadow (K3) | not reached | not reached | as its target: K1, **L7** or K3 | as S3 | not reached |
| K5 a with object's property (an ordinary, accessor, non-writable or Proxy-trapped one: the value is passed to the object) | names nothing: **L5** (a `var` in `with`, src-c1 VD L134-L162) | not reached (no static slot under `with`) | not reached | not reached | names nothing: **L5** (src-c1 VA L606-L611) |
| K6 the global object's property with no registered `JSVariable` (an undeclared name, a non-writable property) | not reached | not reached | not reached | not reached | names nothing: **L5** (src-c1 VA L616-L620; UNDECL_LOG) |
| K7 a context index: an indirect-eval code's root `var`, a direct eval's new `var` at depth 1 or in a function on the root-variable route | names nothing: **L1, L3, L8** | names nothing: **L2, L3, L8** | not reached | not reached | not reached |
| K8 a plain `JSValue` local or parameter (a speculative slot included) | names nothing: **L4** | names nothing: **L4** | not reached | not reached | not reached |
| K9 a for-loop carrier temporary `<d>:<n>` (`C/ForLoopPreparation.cs` L178, L1023, L1050) | the carrier's name: **L6** (a `const` head) | the carrier's name, or nothing: **L6** (H.4 (2)) | not reached | not reached | not reached |
| K10 a numeric local | no definition reaches it (src-c1 VA L324-L325; VD L95-L106) | as S1 | not reached | not reached | not reached |

Every cell is listed: K1 by A1's count (C.3), K2 by L9 and A1, K3-K9 by L1-L9 as named, K10 by none. Classes with a
static `name` element follow A1 in every "names nothing" cell (C.3); functions, arrows and classes without one follow
the line named.

### H.2 Design 5.1 R-3f-7's reading of `HasPlaceholderName`, corrected (design-3f stays frozen)

R-3f-7 reads: the runtime's `HasPlaceholderName` "reads a class's own `name` and calls its `ToString` before the pending
test, so a static `name` field holding `""` looks like a placeholder and an object-valued one has its `toString` run",
and 3f "adds one `toString` call per declarator or logical arm". Corrected from o3e `R/JSVariable.cs` L24-L45: the test
reads the own `name` **data** property only (an accessor or no property: false, no call, L29-L31); it takes the value's
runtime string (L33): a string as it is, a Symbol's description or `""` (`JSSymbol.cs` L91, no user code), an object's
(a function's included) `toString` result (`R/JSObject.DynamicDispatch.cs` L32-L51, user code, and the string of a
returned object in turn), or a runtime class's own `ToString` override (an array's elements, an error; c5 I.2); it
answers true for `"native"` with no pending test (L36-L37), and for `""` only
while the pending flag is set (L43-L44), which a static element clears only through its own code (L58, c6 J.3). So a
class whose static `name` element's string is `""` (the string, a Symbol with no or an empty description, an object or
array whose string is `""`) or `"native"` (the string, a Symbol so described, an object whose string it is) looks like
a placeholder, and an object-valued one is converted (its `toString` run, or its class's override, c5 I.2). 3f adds
no call at a declarator (152a); at a logical arm or an L7 `=` write that passes a name (153a), a read-only binding
included (154a), it adds at least one conversion where o3e's store made none (a store that names nothing), and at
a writable `JSVariable` one where its test answers false and none where it matches or throws (c5, I.1).

### H.3 c3's consequential edits, declared under 153a

c3 changed, outside its header, C.3 and C.4: A.3's last sentence (c3 L159-L162, of which c3 rewrote L161-L162: "A1's
text does not hold as written ... is restated in C.3 under 152a and 153a (the logical arms and L7's `=` write); at a
declarator 3f adds no call.")
and three items of G (c3 L407-L410, the 3.9 A1 and R-3f-7 readings under 153a; L412, Q-155-121's options 2-3; L416-L417,
Q-155-121 answered and NEXT_Q). They are consequential edits of 153a, declared by c3's own Revision c3 note ("A.3's
last sentence; ... three items of G") and accepted with c3 under ruling (xcvi). c4 declares them here: A.3 is carried
byte-equal from c3; the three G items are edited again under 154a (the Revision c4 note).

### H.4 Listed under 155a (reach 0, no code change)

Effects found by this stage's code reading that no earlier line names; each changes no gated input and needs no code
change, so each is listed here and the stage goes on (155a):

1. **A module's import bindings are read-only bindings of L9's form** (toward). `JSModuleImportBinding`
   (`R/JSModuleLinkage.cs` L66-L77), a namespace import's binding (`Broiler.JS/Broiler.JavaScript.Modules/JSModuleContext.cs`
   L665-L666) and a synthetic module's export binding (`Broiler.JS/Broiler.JavaScript.Modules/JSModule.Record.cs`
   L346-L357) are `JSVariable`s with `IsReadOnly` and `ThrowOnReadOnlyWrite` set. Module code is strict, so a logical
   assignment that assigns throws a TypeError at o3e and at 3f alike; 3f names the value first, which is seen only
   through a class its static block stored somewhere and through A1. Reach 0: LOGDEF 0 in the e lists (which hold the
   module inputs of the gated populations), and every LOGDEF hit elsewhere is a Script `var` (C.3.2).
2. **L6 at S2** (toward). A logical assignment in a `let` or `const` C-style head's test or update to a head name that
   the for-loop pass renamed to its carrier temporary (`C/ForLoopPreparation.cs` L1023, L1050; the name `<d>:<n>`,
   L178): o3e's store infers the carrier's name where the carrier is a `JSVariable`, and names nothing where it is a
   plain local; 3f gives the source name (but for a head named `native`, c6 J.1); the specification gives the
   source name. This is L6's "a class assigned in a
   `let` head's test or update" by a logical operator; C.3.1's S2 row did not name it. Reach 0: FORHEAD (any
   assignment operator, `rb24/work/review-model-soundness/scan-review.js` L27-L32) 0 on every gated population (design
   3.9 L6, 7.3), and LOGDEF as in C.3.2. Its forms by the code, a `const` head's test and update included: c5 I.5.
3. **"At least once more" and the runtime's re-entry flag** (restated in c5, I.4). Where an object's `toString`
   returns the object itself, `JSObject.ToString` (`R/JSObject.DynamicDispatch.cs` L37-L46) answers
   `"[object Object]"` and leaves its re-entry flag set (reset only at L45, for a different returned value), so every
   later test of that object answers `"Stack overflow"` with no user call: one user call at o3e and at 3f where o3e
   itself tests the object (a writable `JSVariable` store), and 0 -> 1 where the store names nothing (A1's own move).
   Where the method throws (L42), the flag is never reset: every later test of that object makes no call and does not
   throw. An object with no `toString` method (L34-L35, L50) runs no user code at either. Reach 0 (STATICNAME 0,
   C.3.2; c5 I.6).

Read as inside the listed lines, not new: L5's with-object and global-object stores include an accessor's setter, a
non-writable property and a Proxy's `set` trap, which now receive the named function (L5's "the name"); a forwarded
eval-shadow write through `GlobalValue` (K3) names as o3e's setter does, whatever the binding's read-only flag (o3e
behaviour, unchanged).

### H.5 Predictions, steps, allow and admit: confirmed under 154a

`predictions-3f-c1.tsv` (8f8cb7fe) is unchanged row by row (C.3.3's table stands): the logical arms and L7 writes of
the 17 drafts all store to writable bindings (3f-02 `b1`, `c1`, `d1` root `var`s; 3f-04 `a4` a with object's property
and `u4` the global object's; 3f-05 `h5`, `h6` an eval shadow forwarding to Script `var`s; 3f-06 `(a7)` parenthesised;
3f-10 `a11`; 3f-13 `a14` a root `var`; 3f-15 `a16` a local, `b16` a parameter; 3f-16 `a17` the function's `var`; 3f-17
`a18` a root `var`), so L9 moves no cell; the only static `name` values are 3f-17's `''` (a string, pending: A1 as
before) and `C18`'s object (a declarator, no wrapper), and 3f-11's Symbol is a property key (VO), not a static `name`,
so the widened A1 moves no cell. What c3f-diag-2 must show is section D's list, unchanged. Design 9's step predictions
(section E), the 3-row allow file (`rb24/allow-prev-3f.draft.tsv` f728a177, data rows d32ceeb7) and admit-v13.tsv
L2260-L2262 (57368f73) are confirmed unchanged; the development prediction (section F) stands: devcmp against
`b1/dev/c3e-dev1` differs only on V039 `"f"`, V041 `"a"`, V042 `"x"`.

## I. Revision c5 under 155a: the RB-28 addendum lenses' findings, checked against the files

Read against o3e (`git show 9c7a5dda`, GIT_OPTIONAL_LOCKS=0) and src-c1 (7d3f1b88, unchanged); line numbers are o3e's
unless marked src-c1. Each item gives what holds, its direction, its gated reach with each count's source (I.6) and
where c5 changes the text. None needs a code change, a new path or a changed prediction (I.8), so under 155a none is a
stop or an owner question.

### I.1 The count at a writable `JSVariable` (K1): a correction, nothing moves (sites-and-reach finding 1)

At a writable `JSVariable` named after the source binding, 3f's wrapper (src-c1 VA L328-L329, L426, L464-L465,
L596-L597) tests first (`PrepareAnonymousFunctionName`, `R/JSVariable.cs` L62-L73) and, where the test matches, replaces
the own `name` with a string (L70); the setter's later test (`InferAnonymousFunctionName` L128-L139, from the `Value`
setter L221 or `GlobalValue` L378) then reads a string at L33 and calls no user code. So the user-call count is o3e's
plus one only where 3f's test answers false (a string other than `""` or `"native"`, as 3f-17's `C18`), equal (1 and 1)
where it matches, and equal where the conversion throws: 3f throws at its own call before the store, o3e at the setter's
call before it writes the binding (`_value` is set after L221 and L378), so nothing observable moves there. Example: `a
??= class { static name = { toString() { n++; return '' } } }` at a Script `var` makes 1 call at o3e and 1 at 3f. C.3's
extra-call and throw bullets and H.2's last sentence are restated so; c4's "only the count moves" is struck (in the
throw case nothing moves). The message's "at least once more there" stands: its "there" is "where the store does not
itself name it". No direction: a correction of the count; reach 0 (I.6).

### I.2 The runtime string is the value's `ToString`, overrides included (sites-and-reach finding 2; away, under A1)

L33 takes `(nameProperty.value as JSValue)?.ToString()`: the runtime class's override where it has one, not always the
`toString` method. `JSObject.ToString` (`R/JSObject.DynamicDispatch.cs` L32-L51) calls the `toString` method of an
ordinary object or a function; an array (`Broiler.JS/Broiler.JavaScript.BuiltIns/Array/JSArray.cs` L100-L112) joins its
elements' strings with no `toString` lookup and no cycle guard, so its own `toString` is never called but its elements'
conversions run; an error (`BuiltIns/Error/JSError.cs` L96) runs the builtin error string, whose `name` and `message`
reads can run getters; a regexp (`BuiltIns/RegExp/JSRegExp.cs` L451), a generator (`BuiltIns/Generator/JSGenerator.cs`
L59) and a typed array (`BuiltIns/Array/Typed/JSTypedArray.cs` L893) make no user call; a boxed primitive takes its own
overrides (`R/JSPrimitiveObject.cs` L19). `JSObject.ToString` resets its re-entry flag before converting a returned
object (L43-L46), so two objects whose `toString` methods return each other, or a cyclic array (`a.push(a)`), recurse
without bound in the runtime (a host stack overflow).

**Listed under A1 (away; 155a).** At a logical arm or an L7 `=` write whose store names nothing (a read-only binding
included), 3f now runs that conversion where o3e and the specification run none: the user code that runs can be an
array's elements' or an error's getters, and an unbounded recursion is new there (at a writable `JSVariable` o3e's
setter already converts, so it is not new there). Example: `x ??= class { static name = ((a) => (a.push(a), a))([]) }`
to an indirect-eval root `var` (K7, S2). C.3's predicate, the extra-call and throw bullets and H.2 are corrected so; the
message -c4 says "converted to a string at least once more, which can run user code (its toString, an array's elements,
an error's name and message)" and "a cyclic one recurses without end". Reach 0 (I.6).

### I.3 The test reads any own `name` data property (sites-and-reach finding 3, texts finding 5; away, under A1)

`HasPlaceholderName` reads `GetInternalProperty(name)` and tests `IsValue` (L29-L31), with no link to how the property
was made, and the pending flag is cleared only at L58, L71 and L137. So a class whose static block defines or redefines
`name` as a data property (`Object.defineProperty(this, 'name', { value: 'native' })`, or `""` while pending, a matching
Symbol, or an object) is renamed and converted just as one with a static `name` element. A1's form reads "an anonymous
class whose own `name` data property, set by a static element or a static block, has the runtime string `""` or
`"native"` or is an object" (C.3's rename bullet and design 3.9's A1 row restated so). Example: `a ??= class { static {
Object.defineProperty(this, 'name', { value: 'native' }) } }` to a root `var`: 3f `"a"`; o3e and the specification
`"native"`. A static method named `name` is a data property holding a function, converted through its `toString` (the
builtin's source text unless a static block replaces it), so it is tested as any object; a static accessor named `name`
is not a value (L29-L31: false, no call). The message's "static name field" (-c3) is written "own name property, set by
a static element or a static block" in -c4. **Listed under A1 (away; 155a).** Reach 0 (I.6; the recount's
STATICNAME_WIDE class includes `defineProperty(this, 'name'` and finds no such hit, `rb28/work/recount-reach-c4.txt`).

### I.4 The re-entry flag (texts lens finding 1): H.4 (3) restated

For a `toString` returning its own object, the flag is set at L40 and reset only at L45, for a different returned value,
so every later test answers `"Stack overflow"` with no call. The user-call count is then 1 at o3e and at 3f only where
o3e itself tests the object (a writable `JSVariable` store); where the store names nothing it goes 0 -> 1, A1's own
move, as for any object. If the method throws (L42), the flag is never reset: every later test of that object makes no
call and does not throw, so "at least once more" and "a toString that throws now throws" hold for the first test of that
object only; an object that threw once is converted afterwards with no call. H.4 (3) and C.3's throw bullet are restated
so; the message's "at least once more" and "throws" are read with these two flag exceptions, which are the runtime's at
o3e and 3f alike. Reach 0 (I.6).

### I.5 L6 and L4 by the code (texts finding 2, sites-and-reach findings 4 and 5; toward, listed)

**L6's head forms.** The for-loop pass renames a C-style head's name to its carrier temporary (`C/ForLoopPreparation.cs`
RenameInHead L1240-L1254; the name `<d>:<n>`, L178) in a `const` head's test (L1023) and update (L1050), whatever they
hold, and in a `let` head's update (L1050) only where the update holds no function or arrow expression
(`ContainsClosure` L943, `ClosureDetector` in `Broiler.JS/Broiler.JavaScript.Ast/AstVisitor.cs` L70-L83); a `let` head's
test is moved into the body and keeps the source binding (L1002-L1019), so by this reading it holds no L6 move. Where
the head name is renamed, a definition assigned there to it by `=` (o3e's `=` arm passes the carrier's name: C.3.1, "the
name string ... equal but for L6's temporaries") or by `||=`, `&&=`, `??=` (S2: o3e's store infers the carrier's name
where the carrier is a `JSVariable` and names nothing where it is a plain local) takes the source name at 3f (but
for a head named `native`, c6 J.1), as in the
specification. So L6 covers: a function, arrow or class assigned or logically assigned in a `const` head's test or
update (the specification then throws a TypeError at the write, after naming; o3e's carrier write is unchanged by 3f,
which changes only the name given before it), and a class so assigned in a `let` head's update (3f-14's `D15`). Design
3.9's L6 ("a `const` C-style head's declarator; a class assigned in a `let` head's test or update"), H.4 (2) and the
message -c3 did not name the `const` head's test and update forms or the logical operators in words. **Listed (toward;
155a)**; the message -c4 names them (I.7). Reach 0: FORHEAD (any assignment operator in a `let` or `const` head's test
or update, `rb24/work/review-model-soundness/scan-review.js` L27-L32) 0 on every gated population and the drafts (design
3.9 L6, 7.3), FORCONST likewise, and I.6's operator-only counts.

**L4's plain local.** VisitBlock gives a `JSValue` local to every non-lexical, non-captured declared name where raw
locals are allowed (`C/Statements/FastCompiler.VisitBlock.cs` L181, L237-L238), a function declaration's binding in
function code included. So L4 reads "ordinary function code or a class static block: a non-captured, var-scoped binding
held as a plain `JSValue` local (a `var`, a parameter, a function declaration's binding, a class static block's plain
`var`); declarators and logical assignments" (C.2's added sentence). A function declaration's binding moves by a logical
assignment (S2) only: `function o() { function g() {} g &&= function () {}; return g.name }` gives `""` at o3e and `"g"`
at 3f and in node. **Listed (toward; 155a)**; the message -c4 names it (I.7). Reach 0: every LOGOP target in the gated
populations is a `var` (I.6), and step c's logical assignments of a definition are `Issue763Tests` L142, L147 (a Script
`var`) and `Issue847Tests` L86-L92 (a Script `let`).

### I.6 Gated reach, recounted with no right-side pattern (texts lens finding 4)

`rb28/work/recount_reach_c4.py`'s definition pattern misses an arrow whose parameter list holds nested parentheses (`(a
= f()) =>`) and a comment between the operator and the definition, so its LOGDEF and ARGSDEF counts are approximate
(C.3.2 restated so). This fixer's operator-only recount (`rb28/work/recount_reach_c5.py`, output
`rb28/work/recount-reach-c5.txt`; the populations of c4's recount; every hit printed and read) counts every `&&=`,
`||=`, `??=` (LOGOP) and every plain write to `arguments` (ARGSW), whatever the right side: e-eval-neg LOGOP 0, ARGSW
106 (347 files); e-annexb-neg 0, 0 (1051); e-class-neg 0, 8 (2962); snippets-d-82 0, 15 (82); b1probes-86 0, 3; the
bundle 1, 1; the vectors 19, 4 (94 files). The 20 LOGOP hits are V041's `var a; a ??= function () {}` and, in the
vectors, the three `var` forms c4 C.3.2 names (`semantics__named-evaluation.vectors` L78/L82, L89/L93, L221/L225) and
number, regexp and syntax-error forms (`syntax__expressions.vectors` L491-L506, `syntax__lexical.vectors` L2544-L2571):
every target a `var`, no class on any right side. The 137 ARGSW hits are parameter defaults and arrow parameters named
`arguments` and writes of a string, a number or a parameter default: no definition. Step c (a git grep of the three
operators at o3e over Compiler.Tests, Parser.Tests and Integration.Tests): 32 lines (Compiler.Tests 18,
Integration.Tests 14, Parser.Tests 0), no class on any right side and no read-only target. With SHADOW_ASG 0 (C.3.2), no
gated input holds a logical assignment or an L7 write of a class, or any such write to a read-only binding: the gated
reach of I.2, I.3 and I.4 (all A1) and of L9 is **0**, and I.5's is 0 by FORHEAD, FORCONST and these counts. The gated
moves stay V039, V041 and V042.

### I.7 The texts (texts lens findings 2-5)

**The message.** `b1/c3f/message-3f-c4.txt` (973117f8) replaces `message-3f-c3.txt` (72221cc1, not edited); body
`rb28/work/message-3f-c4-body.txt` by `rb28/work/make_message_c4_body.py`, diff `rb28/work/message-c3-to-c4.diff`. Only
its lines 23-37 change: L4 reads "a function's plain local var, parameter or function declaration's binding, or a class
static block's plain var, by a declarator or a logical assignment"; L6 reads "a const for-loop head's binding, a
function, arrow or class assigned or logically assigned to it in the head's test or update, and a class so assigned in a
let head's update, which took a temporary's name or none"; A1 reads "One away from it, at a logical assignment and at an
eval shadow's or an arguments write by plain assignment, not at a declarator: an anonymous class whose own name
property, set by a static element or a static block, has the string empty or "native" (a Symbol with no, an empty or a
"native" description, or an object converting to one of them, included) now takes the assigned name where the store does
not itself name it, a read-only binding included, and an object held there is converted to a string at least once more,
which can run user code (its toString, an array's elements, an error's name and message), so a conversion that throws
now throws, and a cyclic one recurses without end." L1-L3, L5, L7, L8, L9 and every other line stay as -c3.

**The design check.** `b1/c3f/design-check-o3f-c4.md` (33dc5e9c) replaces `design-check-o3f-c3.md` (37a5149b, not
edited); maker `rb28/work/make_design_check_c4.py`, diff `rb28/work/design-check-c3-to-c4.diff`. It changes only section
7's header (which message each row quotes), its L4, L6 and A1 rows and O-4. The -c3 file's own changes from -c2 (texts
lens finding 4, which c4 named only in its files list) were section 7's L9 row, its A1 row and O-4. The carried title
("stage RB-26") and the input table's message-3f-c1.txt row stay as written at RB-26 (history); section 7's header now
names the -c4 message.

**The 154a gloss** (texts lens finding 3) is stated in the Revision c5 note. **Width:** c4's L344 and L583 (over 120
columns) are carried; c5's new lines are at most 120 columns.

### I.8 Predictions, steps, allow and admit: confirmed under c5

No draft holds an array, error, cyclic or self-returning static `name` value, a static block that defines `name`, a
function declaration's binding at a logical arm, or an assignment in a `const` head's test or update (3f-14 holds two
`const` declarators and a class in a `let` head's update, C.3.3; 3f-15's logical arms target a `var` and a parameter),
so `predictions-3f-c1.tsv` (8f8cb7fe) moves no cell and what c3f-diag-2 must show is section D's list, unchanged. Design
9's step predictions (section E), the 3-row allow file (`rb24/allow-prev-3f.draft.tsv` f728a177, data rows d32ceeb7),
admit-v13.tsv L2260-L2262 (57368f73) and the development prediction (section F) stand. src-c1 (7d3f1b88) stands: no code
change, no 6th path.

### I.9 The records findings (procedure-and-records lens)

Finding 1 (the RB-27 verifier's find walk) and finding 2 (the texts lens's `; echo`) are recorded by late DEPARTUREs at
actions-v13.log L40799 and L40802 (no retake, (xcvi) and the brief). Finding 3 (absence tests not joined to the write):
the absence proof is the writer's call that printed the absent paths at 2026-12-17T08:49:59Z, the `mkdir` of `rb28/work`
at 2026-12-17T08:50:56Z and every maker's open mode x; this fixer joins its absence tests to its writes by `&&`. Finding
4 (the RE-ENTRY line's unstamped call): its facts came from a call bounded by 2026-12-17T08:49:59Z and
2026-12-17T08:50:29Z, and were rechecked by the lens. No log is rewritten.

## J. Revision c6 under 155a: the part A0 verifier's three items and the part A review, checked against the files

Read against o3e (`git show 9c7a5dda`, GIT_OPTIONAL_LOCKS=0) and src-c1 (7d3f1b88, unchanged, = o3f's blobs); line
numbers are o3e's unless marked src-c1. Part A's runs stand as predicted: c3f-compile-1 0 warnings and 0 errors,
c3f-dev1 CLEAN with devcmp differing only on V039 `"f"`, V041 `"a"`, V042 `"x"`, c3f-diag-2 17 of 17 at
`predictions-3f-c1.tsv` column 6 (`b1/c3f/diag-2-reading.md` ed0fd7f1). None of J needs a code change, a new path or a
changed prediction (J.6), so under 155a none is a stop or an owner question.

### J.1 A source name `native` (the verifier's item 1, widened; L6 and the L-lines overstated there)

`HasPlaceholderName` answers true for the string `"native"` whatever the pending flag (`R/JSVariable.cs` L36-L37), so a
function, arrow or class that 3f names `native` (its source binding is named `native`) still looks like a placeholder
after 3f's wrapper:

- **A for-loop head named `native`** (the verifier's item). Where the for-loop pass renamed the head name to its carrier
  temporary (`C/ForLoopPreparation.cs` L178, L1023, L1050): at a `const` head's declarator (src-c1 VD L93-L94; a class
  by the hint, src-c1 VD L68-L69), its test and update, and a `let` head's update. Where the carrier is a `JSVariable`,
  its setter tests the value again (`InferAnonymousFunctionName` L128-L139, from the `Value` setter L217-L224) and
  renames it to the carrier's `<d>:<n>`: 3f then equals o3e (the carrier's name), not the source name that I.5, H.1's K9
  row, H.4 (2) and the message -c4's L6 item give. Where the carrier is a plain local nothing tests it again, and 3f
  gives `"native"`, the source name, toward the specification, as I.5 says.

- **Any other store that names nothing** (L1-L5, L7-L9; widened by this fixer). 3f's `"native"` holds only until the
  value meets the next naming test: a declarator or `=` of it as a non-definition clears it to `""` (src-c1 VD L91-L92,
  and the `=` clear of VisitAssignmentExpression), just as it clears o3e's unnamed value (pending `""`), so from then on
  3f's answer equals o3e's (`""`) where the specification keeps `"native"`.

**Listed (155a)**: L6 and the L-lines are overstated for the one source name `native` (no move against o3e at a
`JSVariable` carrier; elsewhere a move toward the specification that the next clear undoes). Reach 0: FORHEAD 0 on every
gated population (design 3.9 L6, 7.3; I.6); the word `native` 0 in the e lists (347, 1051 and 2962 files),
snippets-d-82, b1probes-86, the bundle and the 17 drafts, and 6 in the vectors, all `note:` lines of
`intl__numbers-and-text.vectors` L3763-L3828 about locale numbering systems, no binding
(`rb28/work/recount-reach-c6.txt` ebe52d26 by `rb28/work/recount_reach_c6.py` c2e2c727); step c, a git grep -w of
`native` at o3e over Compiler.Tests, Parser.Tests and Integration.Tests: C# comments, a C# parameter named `native`
(NativeBitwiseOperatorTests), csproj asset lists, expected strings (`[native code]`, `at native in ...`) and two Intl
strings (Issue753Tests L268, L273), no JavaScript binding named `native`.

### J.2 The re-entry flag beyond naming tests (the verifier's item 2; away, under A1)

`toStringCalled` is a per-object field (`R/JSObject.cs` L666). `JSObject.ToString` (`R/JSObject.DynamicDispatch.cs`
L32-L51) sets it at L40 and resets it only at L45, for a returned value other than the object; it stays set where the
method returns the object itself or throws (L42). Every later C#-side `ToString` of that object, anywhere in the
runtime, then answers `"Stack overflow"` with no user call: not only the later naming tests I.4 names but also, for
example, the not-a-function error's message (`R/JSException.cs` L226-L228, `$"{value} is not a function"`). Example: a
class whose static `name` object's `toString` returns the object itself, logically assigned where the store names
nothing (the test answers false, so the object stays its `name`), then `C.name()`: 3f throws "Stack overflow is not a
function" with no `toString` call; o3e calls `toString` once there and throws "[object Object] is not a function".
JavaScript-level conversions go through `ToPrimitive` (`StringValue`, `R/JSObject.cs` L688-L694, `ToPrimitive` from
L774) and are not touched. At a writable `JSVariable` store (K1) o3e's setter already converts first, so nothing is new
there.

**Listed under A1 (away; 155a)**: I.4 and H.4 (3) are read with J.2. Reach 0: STATICNAME 0 (C.3.2), no class on any
LOGOP right side, SHADOW_ASG 0 and no definition among the ARGSW hits (I.6).

### J.3 The pending flag cleared by a static element's own code (the verifier's item 3; a correction)

L58 is `PrepareAnonymousFunctionNameForDestructuring`'s clear (`R/JSVariable.cs` L48-L60), which the compiler emits at a
declarator or an `=` whose value the model does not name (src-c1 VD L91-L92, o3e VD L80-L81; the `=` clear of
VisitAssignmentExpression). User code in a static block or a static field initializer reaches it when it puts the class
itself through such a declarator or `=`: `static { var t = this; }` sets the class's own `name` to `""` and clears its
pending flag. After that `""` is no placeholder, at o3e and 3f alike (the static code runs inside the class's creation,
unchanged by 3f), so at a logical arm or an L7 `=` write 3f's wrapper renames nothing: for a class with no static `name`
element the L-lines' toward move does not happen (3f `""`, o3e `""`, the specification the binding name), and A1's
rename of a pending `""` static `name` does not happen either (3f, o3e and the specification `""`); a static `name` of
`"native"` defined before that code is itself replaced by `""` by the clear, at o3e and 3f alike, while one defined
after it stays a placeholder (the `"native"` test ignores the flag), so A1 holds for it as C.3 says. C.3's and H.2's
sentences "which no static element clears" are restated so in place; I.3's "cleared only at L58, L71 and L137" holds as
written.

**Listed (155a; a correction)**. Reach 0: no class on any LOGOP right side or at an L7 write in any gated input, and
STATICNAME 0 (C.3.2, I.6); at a declarator a class is named by the hint at its creation, before its static elements run
(A.3), so J.3 does not reach it.

### J.4 The part A review's code-reading notes (code-soundness lens; nothing moves)

1. **The spill and naming gates of a computed data key agree by the model's contract.** The key is spilled where
   `IsNamedEvaluation(p.Init, out var byKey) && byKey` (src-c1 VO L89-L91) and the value is named where
   `IsNamedEvaluation(p.Init, out _)` (src-c1 VO L237, L286, L385, L435). For a node the model answers the name or the
   key, never both (`Broiler.ECMAScript/Broiler.ECMAScript.Frontend/SemanticModel.cs` L758), and a key whose value the
   source writes is not folded (L803-L805), so a computed key always answers by key and both gates hold together; a
   uint-literal key is a constant. Were the contract to fold a computed key, its expression would be emitted twice;
   recorded, no code change.

2. **Run-time cost only.** An anonymous function or arrow at a declarator whose store is a writable `JSVariable` now
   meets two placeholder tests (the explicit field helper, then the setter's `InferAnonymousFunctionName`, L128-L139
   from L221, which answers false at L43) where o3e made one; compile cost adds one pass over `model.Scopes` and two
   dictionary reads per function and class. No answer moves; step c's timing test measures the host, and Q-155-115's
   on-stop form covers a fail.

### J.5 The texts and records (design-fidelity and checks-and-procedure lenses)

1. **Comments.** Seven added comment lines in o3f cite "Row NE1 (commit 3f)" with no answer number (`b1/c3f/o3f.diff`
   L133, L143, L253, L266, L279, L292, L533: ShadowAssign's `=` and logical arms, the four VisitObjectLiteral arms,
   ClassNamedEvaluationOf); the other twelve cite 131a, 132a, 148a or 152a, and each of the five files has an added
   comment citing row NE1 with answers 131a and 132a. Design 3.0 (L172) reads "new and reworded comments cite row NE1
   and answers 131a/132a": read as met file by file (every new comment names the row; the answers are cited in each
   file), with the comment rule's prohibitions holding (`b1/c3f/greps-o3f.txt` all five none). A comment change would be
   a code change and a remake; not made, recorded for R4.

2. **The design check's L9 row label.** `b1/c3f/design-check-o3f-c4.md` (33dc5e9c) L106 cites `(message-3f-c3.txt)`
   though its section 7 header names `message-3f-c4.txt`; the L9 wording it quotes is byte-present in -c4 (the -c3 to
   -c4 diff touches only the L4, L6 and A1 lines), so the label reads `message-3f-c4.txt`. Not edited; no -c5 design
   check (J.7).

3. **The diag-2 reading's maker ran twice.** `b1/c3f/diag-2-reading.md` (ed0fd7f1) L3 says its maker ran "once"; it ran
   twice (`b1/notes/RB-28-actions.log` lines 64-65): run 1 at 2026-12-17T10:00:38Z stopped on its totals assertion
   before writing, two Edit calls changed only that assertion (14 to 13 rows at node) and the result text, and run 2 at
   2026-12-17T10:01:03Z wrote the file. No per-row assertion changed; column 6 gives 13 rows at node and 4 away (3f-07,
   -09, -10, -17).

4. **Records.** actions-v13.log L41279 (the implementer's own DEPARTURE) carries a typed time form
   (`2026-12-17T10:04Z-bounds`), read as bounds by RB-28-actions.log line 71 (after 2026-12-17T10:04:04Z, before
   2026-12-17T10:06:30Z); `b1/notes/RB-28-report.md` (e812bd5b) has an empty section 8 heading, its section 9 heading's
   "log lines 69-77" covers the backup (69-76) and the report append (77) but not the close (78-79), and its "log line
   79" for the close batch is line 78. The implementer's five rc prints, its find walk through v13/scripts and the
   reviewers' slips are recorded by late DEPARTUREs (actions-v13.log L41344-L41356). No hashed file is edited.

### J.6 Gated reach, predictions, steps, allow and admit: confirmed under c6

J.1-J.3 have gated reach 0 with the sources named in each; J.4 and J.5 move no answer. No draft holds a binding or head
named `native` (recount: 0 in the 17 drafts), a static block or element that stores the class itself, or a static `name`
object converted later (`predictions-3f-c1.tsv` 8f8cb7fe, C.3.3, I.8), and c3f-diag-2 met column 6 on all 17 rows, so no
cell moves. Design 9's step predictions (section E), the 3-row allow file (`rb24/allow-prev-3f.draft.tsv` f728a177, data
rows d32ceeb7), admit-v13.tsv L2260-L2262 (57368f73) and the development prediction (section F, confirmed by c3f-dev1)
stand. src-c1 (7d3f1b88) stands: no code change, no 6th path.

### J.7 The message: -c4 stands, and o3f with it

c6 changes no message wording. J.1 and J.3 name cases where 3f moves nothing against o3e, through the runtime's own
`"native"` placeholder and pending-flag clear (unchanged by 3f); the message names each change 3f makes (148a), and c5
I.4 already read its "at least once more" and "throws" with the runtime's flag exceptions without rewording them. J.2 is
a consequence, through the runtime's re-entry flag, of the extra conversion the message already names ("converted to a
string at least once more, which can run user code"). J.4 and J.5 move no answer. So `b1/c3f/message-3f-c4.txt`
(973117f8) stays the final message, o3f f95342dc (its body cmp-equal to that file) stays the candidate, and no -c5
message, -c5 design check or remake is made. Should the next verifier or the session read J.1-J.3 as needing words in
the message, the route is a -c5 message and a remake of o3f by mk-tree from src-c1 (tree f739ad6e byte-identical) before
any gated step or commit-candidate, a procedure point drafted to the session by this fixer, not taken here.
