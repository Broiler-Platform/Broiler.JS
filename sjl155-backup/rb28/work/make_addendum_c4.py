# RB-28 (SJL-15.5 B-1 redo, commit 3f), the addendum c4 writer: makes rb26/design-3f-addendum-2026-12-17-c4.md from
# the c3 text (read only, its sum asserted) by asserted replacements (each old text found exactly once), under the
# owner's answers 154a and 155a. Output open mode x. Run: env -C <rb28/work> python3 -I -B make_addendum_c4.py <c3> <c4>
import hashlib
import sys

c3_path, c4_path = sys.argv[1], sys.argv[2]
C3_SUM = "ef0ac6168cead86526e0f0c48b00526e9b95f7302654fa2ae534f29aeb0a1bb8"
raw = open(c3_path, "rb").read()
assert hashlib.sha256(raw).hexdigest() == C3_SUM, "c3 sum"
text = raw.decode("ascii")


def rep(old, new):
    global text
    assert text.count(old) == 1, ("not once", old[:80])
    text = text.replace(old, new)


def rep_between(start, end, new):
    global text
    assert text.count(start) == 1, ("start not once", start[:80])
    i = text.index(start)
    j = text.index(end, i)
    assert text.count(end, i) >= 1
    text = text[:i] + new + text[j + len(end):]


# 1. The Revision c4 note, after c3's own "What c3 changes" paragraph.
rep(
    "declared path, no predictions cell, no gated move, no allow or admit change.\n\nFiles this addendum goes with",
    r"""declared path, no predictions cell, no gated move, no allow or admit change.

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

Files this addendum goes with""")

# 2. The files the addendum goes with: the -c3 message and design check.
rep(
    "`b1/c3f/design-check-o3f-c2.md` (RB-27; it replaces\n`design-check-o3f-c1.md` 269b5043, not edited), "
    "`b1/c3f/rescan-o3f-c1.md`, `b1/c3f/comment-rule-o3f-c1.md`,\n`b1/c3f/keyform-o3f-c1.md`, "
    "`b1/c3f/message-3f-c2.txt` (RB-27; it replaces `message-3f-c1.txt` 2014fff8, not edited).",
    "`b1/c3f/design-check-o3f-c3.md` (RB-28; it replaces\n`design-check-o3f-c2.md` 3af81771, not edited), "
    "`b1/c3f/rescan-o3f-c1.md`, `b1/c3f/comment-rule-o3f-c1.md`,\n`b1/c3f/keyform-o3f-c1.md`, "
    "`b1/c3f/message-3f-c3.txt` (RB-28; it replaces `message-3f-c2.txt` e934c263, not edited).")

# 3. B.2: the new line L9.
rep(
    "The message lists L8 (section C.4).\n\n## C. A1, L3 and L4 restated; the message items",
    r"""The message lists L8 (section C.4).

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

## C. A1, L3 and L4 restated; the message items""")

# 4. C.3's heading and its 154a sentence.
rep("### C.3 A1 restated under 153a (Q-155-121 answered)",
    "### C.3 A1 restated under 153a and 154a (Q-155-121 and Q-155-122 answered)")
rep(
    "**153a**, \"List both under A1 (Recommended)\": no code change (src-c1 7d3f1b88 stands), and A1 lists both.\n",
    "**153a**, \"List both under A1 (Recommended)\": no code change (src-c1 7d3f1b88 stands), and A1 lists both.\n"
    "The owner then answered **154a**, \"List them, no code (Recommended)\" (the Revision c4 note): no code change, and\n"
    "A1 is restated below for a read-only binding, the test's whole predicate and \"at least once more\" (c3's 153a\n"
    "wording stays in c3, ef0ac616, not edited).\n")

# 5. A1 restated under 154a.
rep_between(
    "**A1 (away from the specification), as 153a restates it.**",
    "threw there at o3e too and only the count moves.",
    r"""**A1 (away from the specification), as 153a and 154a restate it.** At the **logical arms** (L2-L5, L7, L8, L9: `||=`,
`&&=`, `??=` of an anonymous class to an unparenthesised name) and at **L7's `=` write** (the eval shadow's and the
arguments route's writes in ShadowAssign, L9's included), 3f names an anonymous class explicitly as part of evaluating
the right side, through the runtime's placeholder test (`R/JSVariable.cs` L24-L45, `HasPlaceholderName`, read only and
unchanged). The test reads the class's own `name` data property (an accessor or no property: false, no call,
L29-L31), takes its value's runtime string (L33: a string as it is; a Symbol its description, or `""` where it has
none, `Broiler.JS/Broiler.JavaScript.BuiltIns/Symbol/JSSymbol.cs` L91; an object, a function or an array included,
the result of its `toString` method, `R/JSObject.DynamicDispatch.cs` L32-L51, which runs user code), and answers true
for `"native"` whatever the pending flag (L36-L37) and for `""` while the pending flag is set (L43-L44), which no
static element clears (it is cleared only at L58, L71 and L137). There:

- **the rename**: where the store does not itself name the value (an eval code's root variable, a plain local or
  parameter, a with object's or the global object's property, an eval shadow's or arguments write whose forwarded
  target is not a `JSVariable`, and **a read-only binding** of any kind, L9), a class whose static `name` element's
  value has the runtime string `""` or `"native"` (the string `""` or `"native"`; a Symbol with no, an empty or a
  `"native"` description; an object, an array included, whose string is one of them) is renamed with the assigned
  name, where o3e and the specification keep the value. Only where the store is a **writable** `JSVariable` named
  after the source binding does o3e's own setter already rename it (the same test, `R/JSVariable.cs` L128-L136,
  L217-L224, L376-L378), so the answer does not move there;
- **the extra call**: a class's object-valued static `name` (a function included) has its `toString` called **at
  least once more** than at o3e at every such arm and write that passes a name, Script code included (one call per
  test, more where the method returns another object, whose string is then taken in turn, or is reached through a
  getter; H.4 (3) names the forms with no user call). At a read-only binding o3e made no call (its setter tests
  nothing there), so the count goes from 0 to at least 1;
- **the throw**: so a `toString` that throws now throws where the store names nothing at o3e and node returns; at a
  read-only binding it throws its own error before the write's TypeError, or where the write was ignored. Where the
  store is a writable `JSVariable`, o3e's setter makes the same call before it writes the binding, so a throwing
  `toString` threw there at o3e too and only the count moves;
- **a class that its static block stored somewhere** keeps the name the wrapper gave it even where the write then
  throws a TypeError: the binding's name, toward the specification (L9) for a class with no static `name` element,
  away from it (this A1) for one whose static `name` the test matches.""")

# 6. Design 3.9's A1 row.
rep_between(
    "Design 3.9's A1 row reads accordingly:",
    "draft 3f-17 (DECISIVE); gated reach 0 (C.3.2).",
    r"""Design 3.9's A1 row reads accordingly: form "an anonymous class whose static `name` element's value has the
runtime string `""` or `"native"`, or is an object, at a logical arm (L2-L5, L7, L8, L9) or at an L7 `=` write (L9's
included)"; o3e "the value (= spec) where the store names nothing, a read-only binding included; the setter's calls at
a writable `JSVariable` store (2 at a Script `var`, A.3), none at a read-only binding"; 3f "the binding's name where
the store names nothing; at least one more call at each such arm or write; a throwing `toString` throws there"; spec /
node "the value; 0 calls"; draft 3f-17 (DECISIVE); gated reach 0 (C.3.2).""")

# 7. C.3.1: the S1-S5 rows and the closing paragraph.
rep_between(
    "| S1 declarator |",
    "| L5; A1 (logical arms) |",
    r"""| S1 declarator | VD L93-L94: `else if (d.Init is not AstClassExpression)` passes the model's name through `PrepareAnonymousFunctionNameForField` | VD L80-L81: a call only to clear a non-definition | functions and arrows only: indirect-eval root `var`s, a direct eval's new `var` in a function or at a Script's top level, plain locals, a `var` in `with`, a `const` head; unchanged at a writable `JSVariable` named after the source binding (design 3.2); never a read-only binding (a `const` is set read-only after its initializer, src-c1 VD L169-L170) | L1, L3, L4, L5, L6, L8; a class: none (152a; A1 "a declarator adds no call") |
| S2 static-slot logical arm | VA L321-L335 (call L328-L329) | VA L320-L323: `Assign(...)` or `ThroughSpeculativeSlot`, no call | functions, arrows and classes on every name with a static slot: root `var`s of indirect-eval or direct-eval code, plain locals and parameters, a for-loop carrier temporary, and `JSVariable` stores: a writable one (a Script `var`, a captured `var`, a lexical binding; unchanged there but for A1's count) and a read-only one (a sloppy named function expression's own name, a `const`, a class's inner name, an import: L9) | L2, L3, L4, L8, L9, and L6 (H.4 (2), 155a); a class with a static `name` element: A1 (logical arms) |
| S3 ShadowAssign `=` write | VA L421-L426 (the `else` at L423-L426) | VA L396-L397: a call only to clear a non-definition | functions, arrows and classes written through the eval shadow or the arguments route; unchanged where the forwarded target is a writable `JSVariable` (its `SetValue`, or `GlobalValue`, which infers) but for A1's count; a read-only forwarded target: L9 | L7, L9; a class with a static `name` element: A1 (L7's `=` write) |
| S4 ShadowAssign logical arm | VA L455-L466 (call L464-L465) | VA L432: `Visit(right)`, no call | as S3, by `\|\|=`, `&&=`, `??=` | L7, L9; A1 (logical arms) |
| S5 AssignIdentifier logical arm | VA L592-L597 (`NamedRight`, call L596-L597), used at L610 (a with object) and L619 (no with object) | VA L568, L577: `Visit(right)`, no call | functions, arrows and classes on a name with no static slot: a with object's property, the global object's property; unchanged where the dynamic store reaches a writable `JSVariable` but for A1's count; a read-only one: L9 | L5, L9; A1 (logical arms) |""")
rep(
    "So every added call is S1-S5, and each is listed: functions and arrows under L1-L8, classes without a\n"
    "static `name` element under the same lines, classes with one under A1 as restated here. No site is left unlisted.",
    "So every added call is S1-S5, and each is listed: functions and arrows under L1-L9 (L6 at S2 and a module's\n"
    "import bindings under L9 by 155a, H.4), classes without a static `name` element under the same lines, classes with\n"
    "one under A1 as restated here (C.3, 154a); the binding kinds each site reaches are in H.1. No site is left unlisted.")

# 8. C.3.2: L9's and the widened A1's gated reach.
rep_between(
    "- So A1's gated reach is **0** under 153a",
    "sections E and F stand.",
    r"""- **L9's forms** (S2-S5 at a read-only binding; c4): this stage's recount (`rb28/work/recount_reach_c4.py`, output
  `rb28/work/recount-reach-c4.txt`; a regex upper bound, every hit printed) finds a logical assignment whose right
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
  L2260-L2262 (57368f73) are unchanged; sections E and F stand.""")

# 9. C.3.3's lead sentence.
rep(
    "No draft holds a class at L7, a class with an object-valued static `name` at a logical arm, or a throwing `toString`,\n"
    "so 153a moves no cell. Row by row (sites as C.3.1):",
    "No draft holds a class at L7, a class with an object-valued static `name` at a logical arm, or a throwing `toString`,\n"
    "so 153a moves no cell; and no draft holds a read-only target (every logical arm and L7 write of the 17 drafts\n"
    "stores to a writable binding, H.5), a static `name` of `\"native\"`, a Symbol, or an object or array whose string\n"
    "is `\"\"` or `\"native\"`, so 154a moves no cell either. Row by row (sites as C.3.1):")

# 10. C.4: the -c3 message.
rep(
    "and the items left (148a: the message names each change).\n\n## D. The diag column restated",
    r"""and the items left (148a: the message names each change).

**Under 154a** (c4) `b1/c3f/message-3f-c3.txt` (RB-28; `message-3f-c2.txt` e934c263 not edited; the -c2 -> -c3 diff
is `rb28/work/message-c2-to-c3.diff`) adds L9 as the last toward item ("and a logical assignment, or such a write, to
a read-only binding (a function expression's own name, a const, a class's inner name or an import), which named
nothing before") and rewrites the A1 sentence: "One away from it, at a logical assignment and at an eval shadow's or
an arguments write by plain assignment, not at a declarator: an anonymous class whose static name field's string is
empty or "native" (a Symbol with no, an empty or a "native" description included) now takes the assigned name where
the store does not itself name it, a read-only binding included, and an object-valued static name field has its
toString called at least once more there, so a toString that throws now throws." Every other line stays as -c2.

## D. The diag column restated""")

# 11. G: the first, second and fourth items.
rep(
    "read as replaced by L8 for a new `var`; 3.9 L3 and L4 restated, L8 added, A1 restated under 152a and 153a (C.3: the\n"
    "  logical arms and L7's `=` write); 7.2's 3f-13 and 3f-17 rows and the open rows as `predictions-3f-c1.tsv`; 7.3's\n"
    "  basis for `ne1/0019`-`0021` replaced by A.2; 5.1 R-3f-7's \"adds one `toString` call per declarator or logical arm\"\n"
    "  read as \"per logical arm and per L7 `=` write\", with a throwing `toString` throwing where the store names nothing).",
    "read as replaced by L8 for a new `var`; 3.9 L3 and L4 restated, L8 and L9 added, A1 restated under 152a, 153a and\n"
    "  154a (C.3: the logical arms and L7's `=` write, a read-only binding counted as a store that names nothing, the\n"
    "  test's whole predicate); 7.2's 3f-13 and 3f-17 rows and the open rows as `predictions-3f-c1.tsv`; 7.3's basis for\n"
    "  `ne1/0019`-`0021` replaced by A.2; 5.1 R-3f-7's reading of `HasPlaceholderName` corrected in H.2, and its \"adds\n"
    "  one `toString` call per declarator or logical arm\" read as \"at least one more per logical arm and per L7 `=`\n"
    "  write, a read-only binding included, none at a declarator\", with a throwing `toString` throwing where the store\n"
    "  names nothing).")
rep(
    "  152a options 2-3 not taken; Q-155-121's options 2-3 not taken under 153a).",
    "  152a options 2-3 not taken; Q-155-121's options 2-3 not taken under 153a; Q-155-122's options 2-3 not taken under\n"
    "  154a).")
rep(
    "Q-155-121 answered by 153a\n  (C.3); NEXT_Q Q-155-122.",
    "Q-155-121 answered by 153a\n  (C.3), Q-155-122 by 154a (B.2, C.3, H) and Q-155-123 by 155a (H.4); NEXT_Q Q-155-124.")

# 12. Section H, at the end.
assert text.endswith("To 3g, unchanged at 3f.\n")
text += r"""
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
(a function's or an array's included) `toString` result (`R/JSObject.DynamicDispatch.cs` L32-L51, user code, and the
string of a returned object in turn); it answers true for `"native"` with no pending test (L36-L37), and for `""` only
while the pending flag is set (L43-L44), which a static element does not clear (cleared only at L58, L71, L137). So a
class whose static `name` element's string is `""` (the string, a Symbol with no or an empty description, an object or
array whose string is `""`) or `"native"` (the string, a Symbol so described, an object whose string it is) looks like
a placeholder, and an object-valued one has its `toString` run. 3f adds no call at a declarator (152a) and at least one
per logical arm and per L7 `=` write that passes a name (153a), a read-only binding included (154a), where o3e's store
made none (a store that names nothing) or one (a writable `JSVariable`).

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
   plain local; 3f gives the source name; the specification gives the source name. This is L6's "a class assigned in a
   `let` head's test or update" by a logical operator; C.3.1's S2 row did not name it. Reach 0: FORHEAD (any
   assignment operator, `rb24/work/review-model-soundness/scan-review.js` L27-L32) 0 on every gated population (design
   3.9 L6, 7.3), and LOGDEF as in C.3.2.
3. **"At least once more" has forms with no user call** (neither toward nor away: the count does not move). Where an
   object's `toString` returns the object itself, `JSObject.ToString` (`R/JSObject.DynamicDispatch.cs` L37-L45) answers
   `"[object Object]"` and leaves its re-entry flag set, so every later test of that object answers `"Stack overflow"`
   with no user call: one user call in all at o3e and at 3f. An object with no `toString` method (L34-L35, L50) runs no
   user code at either. A1's extra call is "at least once more" for every other object-valued static `name`. Reach 0
   (STATICNAME 0, C.3.2).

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
"""

out = text.encode("ascii")
assert b"@" not in out
with open(c4_path, "xb") as f:
    f.write(out)
lines = text.count("\n")
wide = sum(1 for l in text.split("\n") if len(l) > 120 and not l.startswith("|"))
print(hashlib.sha256(out).hexdigest(), lines, "lines", wide, "wide-non-table")
