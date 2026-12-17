"""Make design-3f-addendum-2026-12-17-c3.md from the c2 text (745d4bb6) by exact, asserted replacements.
The c2 file is read only; the c3 file is written new (open mode x). Run with python3 -I -B, argv: c2 path, c3 path."""
import hashlib
import sys

src, dst = sys.argv[1], sys.argv[2]
data = open(src, "rb").read()
assert hashlib.sha256(data).hexdigest().startswith("745d4bb6"), "c2 sum"
text = data.decode("ascii")


def rep(old, new):
    global text
    n = text.count(old)
    assert n == 1, (n, old[:80])
    text = text.replace(old, new)


# 1. the c3 revision note, after c2's, before the list of files the addendum goes with
rep("""and 5). Nothing else changes; `predictions-3f-c1.tsv` (8f8cb7fe) and `b1/c3f/src-c1` (7d3f1b88) stand.

Files this addendum goes with: `s155/rb26/predictions-3f-c1.tsv` (8f8cb7fe, section D), `b1/c3f/remake-c1.md`
(c0aa06f1), `b1/c3f/src-c1` (sums `src-sums-o3f-c1.txt` 7d3f1b88), `b1/c3f/design-check-o3f-c1.md`,
`b1/c3f/rescan-o3f-c1.md`, `b1/c3f/comment-rule-o3f-c1.md`, `b1/c3f/keyform-o3f-c1.md`, `b1/c3f/message-3f-c1.txt`
(2014fff8).
""", """and 5). Nothing else changes; `predictions-3f-c1.tsv` (8f8cb7fe) and `b1/c3f/src-c1` (7d3f1b88) stand.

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
""")

# 2. A.3's last sentence
rep("""declarator and logical arm" is restated in C.3 as the logical arms only (152a); at a declarator 3f adds no call.
""", """declarator and logical arm" is restated in C.3 under 152a and 153a (the logical arms and L7's `=` write); at a
declarator 3f adds no call.
""")

# 3. C.3, resolved by 153a
i = text.index("### C.3 A1: held for Q-155-121 (the c0 restatement does not stand)\n")
j = text.index("### C.4 The message's items (148a: the message names each change)\n")
old_c3 = text[i:j]
assert old_c3.endswith("`design-check-o3f-c1.md`'s A1 row and O-4 are held with this section.\n\n"), "c2 C.3 end"
rep(old_c3, r"""### C.3 A1 restated under 153a (Q-155-121 answered)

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

""")

# 4. C.4: the message's A1 sentence under 153a
rep("""name it, and an object-valued static name field is converted to a string once more there."). **That A1 sentence is
held with C.3**: it leaves out L7's `=` arm; the message is rewritten as a -c2 record under Q-155-121's answer
(`message-3f-c1.txt` not edited).
""", """name it, and an object-valued static name field is converted to a string once more there."). **Under 153a that
sentence is rewritten** in `b1/c3f/message-3f-c2.txt` (RB-27; `message-3f-c1.txt` not edited; the -c1 -> -c2 diff is
`rb27/work/message-c1-to-c2.diff`), which changes nothing else: "One away from it, at a logical assignment and at an
eval shadow's or an arguments write by plain assignment, not at a declarator: an anonymous class whose static name
field is an empty string now takes the assigned name where the store does not itself name it, and an object-valued
static name field has its toString called once more there, so a toString that throws now throws." Every other item
stays as -c1 writes it: L1, L2, L8, L3 as the function form, L4 with a class static block's plain var, L5, L6, L7,
and the items left (148a: the message names each change).
""")

# 5. G: A1 and R-3f-7, the options not taken, the question
rep("""  read as replaced by L8 for a new `var`; 3.9 L3 and L4 restated, L8 added, A1 restated to the logical arms; 7.2's
  3f-13 and 3f-17 rows and the open rows as `predictions-3f-c1.tsv`; 7.3's basis for `ne1/0019`-`0021` replaced by A.2;
  5.1 R-3f-7's "adds one `toString` call per declarator or logical arm" read as "per logical arm").
""", """  read as replaced by L8 for a new `var`; 3.9 L3 and L4 restated, L8 added, A1 restated under 152a and 153a (C.3: the
  logical arms and L7's `=` write); 7.2's 3f-13 and 3f-17 rows and the open rows as `predictions-3f-c1.tsv`; 7.3's
  basis for `ne1/0019`-`0021` replaced by A.2; 5.1 R-3f-7's "adds one `toString` call per declarator or logical arm"
  read as "per logical arm and per L7 `=` write", with a throwing `toString` throwing where the store names nothing).
""")
rep("""- The 5 declared paths (design 3.0) and `deleted.txt` (empty); CreateClass.cs, Module.cs, JSVariable.cs unchanged (149a,
  152a options 2-3 not taken).
""", """- The 5 declared paths (design 3.0) and `deleted.txt` (empty); CreateClass.cs, Module.cs, JSVariable.cs unchanged (149a,
  152a options 2-3 not taken; Q-155-121's options 2-3 not taken under 153a).
""")
rep("""  code), modules 0. Q-155-115 held for a timing-only step-c stop; Q-155-106 reserved; Q-155-121 drafted (C.3; the
  c0 text's "none drafted" is withdrawn); NEXT_Q Q-155-122.
""", """  code), modules 0. Q-155-115 held for a timing-only step-c stop; Q-155-106 reserved; Q-155-121 answered by 153a
  (C.3); NEXT_Q Q-155-122.
""")

assert "@" not in text
text.encode("ascii")
with open(dst, "x", encoding="ascii", newline="") as f:
    f.write(text)
print(hashlib.sha256(text.encode("ascii")).hexdigest(), text.count("\n"))
