# RB-28 (SJL-15.5 B-1 redo, commit 3f), addendum fixer: s155/rb26/design-3f-addendum-2026-12-17-c5.md from the c4 text
# (c3e56458, read only) under 155a: the Revision c5 note, asserted exact replacements (each found once) and a new
# section I. New lines at most 120 columns. Read only but for its own output (open mode x).
# Run: env -C <rb28/work> python3 -I -B make_addendum_c5.py <c4> <message-3f-c4.txt> <design-check-o3f-c4.md> <out>
import hashlib
import sys
import textwrap

c4, msg, dchk, out = sys.argv[1:5]
data = open(c4, "rb").read()
assert hashlib.sha256(data).hexdigest().startswith("c3e56458"), "c4 is not c3e56458"
msha = hashlib.sha256(open(msg, "rb").read()).hexdigest()[:8]
dsha = hashlib.sha256(open(dchk, "rb").read()).hexdigest()[:8]
text = data.decode("ascii")
new_lines = []


def wrap(par, first="", rest=""):
    return textwrap.fill(par, width=120, initial_indent=first, subsequent_indent=rest,
                         break_on_hyphens=False, break_long_words=False)


def rep(old, new):
    global text
    assert text.count(old) == 1, old[:80]
    text = text.replace(old, new)
    new_lines.extend(new.splitlines())


NOTE = [
    "**Revision c5** (stage RB-28, B1_STAGE=RB-28, the addendum fixer, 2026-12-17; records `b1/notes/RB-28-actions.log`). "
    "This text is `s155/rb26/design-3f-addendum-2026-12-17-c5.md`. It carries the c4 text "
    "`design-3f-addendum-2026-12-17-c4.md` (c3e56458) whole; c4, c3 (ef0ac616), c2 (745d4bb6), the c0 text (57562bbf) "
    "and design-3f (f05dd7a5) are not edited. 151a-154a stay binding as above. Under 155a (\"List reach-0, no stop "
    "(Recommended)\") it lists the effects and corrections that the three RB-28 addendum lenses (sites-and-reach, texts, "
    "procedure-and-records) found by code reading and that hold against the files: each changes no gated input (reach "
    "0, each count with its source, I.6) and needs no code change, no new path and no prediction change, so the stage "
    "goes on (section I). The 154a text after its verbatim label in the Revision c4 note is a gloss of the brief's "
    "wording, which reads \"(incl. a Symbol with no, empty or \"native\" description, an object whose string is one of "
    "them)\"; the records (common-rules L1176) read \"(incl. a Symbol with no, empty or native description)\"; the label "
    "\"List them, no code (Recommended)\" is verbatim.",
    "What c5 changes against c4 (the whole diff is `rb28/work/addendum-c4-to-c5.diff`): this note; the files list (the "
    "-c4 message and design check); C.2's last sentence (L4's plain local, I.5); C.3's test predicate (the runtime "
    "string through `ToString` overrides, I.2), its rename bullet (an own `name` data property a static block defines, "
    "I.3), its extra-call and throw bullets (I.1, I.2, I.4) and design 3.9's A1 row; C.3.2's L9 bullet (the recount "
    "called approximate, I.6); a C.4 paragraph on the -c4 message; H.2's runtime string and last sentence; H.4 (2)'s "
    "last sentence and H.4 (3) (I.4); and a new section I. Every other line is byte-equal to c4. No code change, no new "
    "declared path, no predictions cell, no gated move, no allow or admit change.",
]
rep(
    "steps, allow and admit confirmed). Every other line is byte-equal to c3. No code change, no new declared path, no\n"
    "predictions cell, no gated move, no allow or admit change.\n",
    "steps, allow and admit confirmed). Every other line is byte-equal to c3. No code change, no new declared path, no\n"
    "predictions cell, no gated move, no allow or admit change.\n\n" + "\n\n".join(wrap(p) for p in NOTE) + "\n",
)
rep(
    "(c0aa06f1), `b1/c3f/src-c1` (sums `src-sums-o3f-c1.txt` 7d3f1b88), `b1/c3f/design-check-o3f-c3.md` (RB-28; it replaces\n"
    "`design-check-o3f-c2.md` 3af81771, not edited), `b1/c3f/rescan-o3f-c1.md`, `b1/c3f/comment-rule-o3f-c1.md`,\n"
    "`b1/c3f/keyform-o3f-c1.md`, `b1/c3f/message-3f-c3.txt` (RB-28; it replaces `message-3f-c2.txt` e934c263, not edited).\n",
    "(c0aa06f1), `b1/c3f/src-c1` (sums `src-sums-o3f-c1.txt` 7d3f1b88), `b1/c3f/design-check-o3f-c4.md` (RB-28\nfixer, "
    + dsha + "; it replaces `design-check-o3f-c3.md` 37a5149b, not edited), `b1/c3f/rescan-o3f-c1.md`,\n"
    "`b1/c3f/comment-rule-o3f-c1.md`, `b1/c3f/keyform-o3f-c1.md`, `b1/c3f/message-3f-c4.txt` (RB-28 fixer, " + msha
    + "; it\nreplaces `message-3f-c3.txt` 72221cc1, not edited).\n",
)
rep(
    "(the RB-25 pre-build review's nit, `RB-25-actions.log` line 20). o3e `\"\"`, 3f the name, node the name. Reach 0 (A.4).\n",
    "(the RB-25 pre-build review's nit, `RB-25-actions.log` line 20). o3e `\"\"`, 3f the name, node the name. Reach 0 (A.4).\n"
    "**c5 (155a, I.5):** the plain local is any non-captured, non-lexical var-scoped binding that VisitBlock gives a\n"
    "`JSValue` local (`C/Statements/FastCompiler.VisitBlock.cs` L181, L237-L238): a `var`, a parameter, a function\n"
    "declaration's binding in function code, a class static block's plain `var`; a function declaration's binding moves\n"
    "by a logical assignment (S2) only.\n",
)
rep(
    "L29-L31), takes its value's runtime string (L33: a string as it is; a Symbol its description, or `\"\"` where it has\n"
    "none, `Broiler.JS/Broiler.JavaScript.BuiltIns/Symbol/JSSymbol.cs` L91; an object, a function or an array included,\n"
    "the result of its `toString` method, `R/JSObject.DynamicDispatch.cs` L32-L51, which runs user code), and answers true\n",
    "L29-L31), takes its value's runtime string (L33, the value's `ToString`: a string as it is; a Symbol its description,\n"
    "or `\"\"` where it has none, `Broiler.JS/Broiler.JavaScript.BuiltIns/Symbol/JSSymbol.cs` L91; an ordinary object or a\n"
    "function the result of its `toString` method, `R/JSObject.DynamicDispatch.cs` L32-L51, which runs user code; an\n"
    "object whose runtime class overrides `ToString`, that override: an array its elements' strings, an error the\n"
    "builtin error string, a regexp, a generator or a typed array no user call; c5 I.2), and answers true\n",
)
rep(
    "  target is not a `JSVariable`, and **a read-only binding** of any kind, L9), a class whose static `name` element's\n"
    "  value has the runtime string `\"\"` or `\"native\"` (the string `\"\"` or `\"native\"`; a Symbol with no, an empty or a\n",
    "  target is not a `JSVariable`, and **a read-only binding** of any kind, L9), a class whose own `name` data property\n"
    "  (a static `name` element's value, or one a static block defines, c5 I.3) has the runtime string `\"\"` or\n"
    "  `\"native\"` (the string `\"\"` or `\"native\"`; a Symbol with no, an empty or a\n",
)
rep(
    "- **the extra call**: a class's object-valued static `name` (a function included) has its `toString` called **at\n"
    "  least once more** than at o3e at every such arm and write that passes a name, Script code included (one call per\n"
    "  test, more where the method returns another object, whose string is then taken in turn, or is reached through a\n"
    "  getter; H.4 (3) names the forms with no user call). At a read-only binding o3e made no call (its setter tests\n"
    "  nothing there), so the count goes from 0 to at least 1;\n",
    "- **the extra call** (restated in c5, I.1, I.2 and I.4): where the store names nothing (a read-only binding\n"
    "  included), o3e converts the class's own `name` value to a string 0 times and 3f at least once at every such arm\n"
    "  and write that passes a name, Script code included; for an object the conversion runs user code (its `toString`,\n"
    "  more where it returns another object or is reached through a getter; an array's elements; an error's `name` and\n"
    "  `message`), so the user-call count goes from 0 to at least 1, but for the forms with no user call (I.2, I.4). At a\n"
    "  writable `JSVariable` named after the source binding it is o3e's count plus one where 3f's test answers false, and\n"
    "  equal to o3e's where the test matches or throws (I.1);\n",
)
rep(
    "  `toString` threw there at o3e too and only the count moves;\n",
    "  `toString` threw there at o3e too and nothing moves (one call and the same throw at both, c5 I.1). An object whose\n"
    "  conversion threw once is converted afterwards with no call and no throw (the re-entry flag, I.4). Where the store\n"
    "  names nothing, a cyclic array or two `toString` methods returning each other's object now recurse without bound\n"
    "  (I.2);\n",
)
rep(
    "Design 3.9's A1 row reads accordingly: form \"an anonymous class whose static `name` element's value has the\n",
    "Design 3.9's A1 row reads accordingly: form \"an anonymous class whose own `name` data property (a static element's\n"
    "value or one a static block defines, c5 I.3) has the\n",
)
rep(
    "the store names nothing; at least one more call at each such arm or write; a throwing `toString` throws there\"; spec /\n",
    "the store names nothing; at least one more conversion to a string at each such arm or write, its user calls as c5\n"
    "I.1-I.4 count them; a throwing `toString` throws there\"; spec /\n",
)
rep(
    "  `rb28/work/recount-reach-c4.txt`; a regex upper bound, every hit printed) finds a logical assignment whose right\n",
    "  `rb28/work/recount-reach-c4.txt`; an approximate count, every hit printed, bounded in c5 I.6 by an operator-only\n"
    "  recount) finds a logical assignment whose right\n",
)
rep(
    "toString called at least once more there, so a toString that throws now throws.\" Every other line stays as -c2.\n",
    "toString called at least once more there, so a toString that throws now throws.\" Every other line stays as -c2.\n\n"
    + wrap("**Under 155a** (c5, I.7) `b1/c3f/message-3f-c4.txt` (the RB-28 addendum fixer; `message-3f-c3.txt` 72221cc1 "
           "not edited; the -c3 -> -c4 diff is `rb28/work/message-c3-to-c4.diff`) names I.5's L4 and L6 forms and "
           "rewrites the A1 sentence for I.2-I.4; its wording is quoted in I.7. Every other line stays as -c3.") + "\n",
)
rep(
    "(a function's or an array's included) `toString` result (`R/JSObject.DynamicDispatch.cs` L32-L51, user code, and the\n"
    "string of a returned object in turn); it answers true for `\"native\"` with no pending test (L36-L37), and for `\"\"` only\n",
    "(a function's included) `toString` result (`R/JSObject.DynamicDispatch.cs` L32-L51, user code, and the string of a\n"
    "returned object in turn), or a runtime class's own `ToString` override (an array's elements, an error; c5 I.2); it\n"
    "answers true for `\"native\"` with no pending test (L36-L37), and for `\"\"` only\n",
)
rep(
    "a placeholder, and an object-valued one has its `toString` run. 3f adds no call at a declarator (152a) and at least one\n"
    "per logical arm and per L7 `=` write that passes a name (153a), a read-only binding included (154a), where o3e's store\n"
    "made none (a store that names nothing) or one (a writable `JSVariable`).\n",
    "a placeholder, and an object-valued one is converted (its `toString` run, or its class's override, c5 I.2). 3f adds\n"
    "no call at a declarator (152a); at a logical arm or an L7 `=` write that passes a name (153a), a read-only binding\n"
    "included (154a), it adds at least one conversion where o3e's store made none (a store that names nothing), and at\n"
    "a writable `JSVariable` one where its test answers false and none where it matches or throws (c5, I.1).\n",
)
rep(
    "   3.9 L6, 7.3), and LOGDEF as in C.3.2.\n",
    "   3.9 L6, 7.3), and LOGDEF as in C.3.2. Its forms by the code, a `const` head's test and update included: c5 I.5.\n",
)
rep(
    "3. **\"At least once more\" has forms with no user call** (neither toward nor away: the count does not move). Where an\n"
    "   object's `toString` returns the object itself, `JSObject.ToString` (`R/JSObject.DynamicDispatch.cs` L37-L45) answers\n"
    "   `\"[object Object]\"` and leaves its re-entry flag set, so every later test of that object answers `\"Stack overflow\"`\n"
    "   with no user call: one user call in all at o3e and at 3f. An object with no `toString` method (L34-L35, L50) runs no\n"
    "   user code at either. A1's extra call is \"at least once more\" for every other object-valued static `name`. Reach 0\n"
    "   (STATICNAME 0, C.3.2).\n",
    "3. **\"At least once more\" and the runtime's re-entry flag** (restated in c5, I.4). Where an object's `toString`\n"
    "   returns the object itself, `JSObject.ToString` (`R/JSObject.DynamicDispatch.cs` L37-L46) answers\n"
    "   `\"[object Object]\"` and leaves its re-entry flag set (reset only at L45, for a different returned value), so every\n"
    "   later test of that object answers `\"Stack overflow\"` with no user call: one user call at o3e and at 3f where o3e\n"
    "   itself tests the object (a writable `JSVariable` store), and 0 -> 1 where the store names nothing (A1's own move).\n"
    "   Where the method throws (L42), the flag is never reset: every later test of that object makes no call and does not\n"
    "   throw. An object with no `toString` method (L34-L35, L50) runs no user code at either. Reach 0 (STATICNAME 0,\n"
    "   C.3.2; c5 I.6).\n",
)

I = []
I.append("## I. Revision c5 under 155a: the RB-28 addendum lenses' findings, checked against the files")
I.append(wrap(
    "Read against o3e (`git show 9c7a5dda`, GIT_OPTIONAL_LOCKS=0) and src-c1 (7d3f1b88, unchanged); line numbers are "
    "o3e's unless marked src-c1. Each item gives what holds, its direction, its gated reach with each count's source "
    "(I.6) and where c5 changes the text. None needs a code change, a new path or a changed prediction (I.8), so under "
    "155a none is a stop or an owner question."))
I.append("### I.1 The count at a writable `JSVariable` (K1): a correction, nothing moves (sites-and-reach finding 1)")
I.append(wrap(
    "At a writable `JSVariable` named after the source binding, 3f's wrapper (src-c1 VA L328-L329, L426, L464-L465, "
    "L596-L597) tests first (`PrepareAnonymousFunctionName`, `R/JSVariable.cs` L62-L73) and, where the test matches, "
    "replaces the own `name` with a string (L70); the setter's later test (`InferAnonymousFunctionName` L128-L139, from "
    "the `Value` setter L221 or `GlobalValue` L378) then reads a string at L33 and calls no user code. So the user-call "
    "count is o3e's plus one only where 3f's test answers false (a string other than `\"\"` or `\"native\"`, as 3f-17's "
    "`C18`), equal (1 and 1) where it matches, and equal where the conversion throws: 3f throws at its own call before "
    "the store, o3e at the setter's call before it writes the binding (`_value` is set after L221 and L378), so nothing "
    "observable moves there. Example: `a ??= class { static name = { toString() { n++; return '' } } }` at a Script "
    "`var` makes 1 call at o3e and 1 at 3f. C.3's extra-call and throw bullets and H.2's last sentence are restated so; "
    "c4's \"only the count moves\" is struck (in the throw case nothing moves). The message's \"at least once more "
    "there\" stands: its \"there\" is \"where the store does not itself name it\". No direction: a correction of the "
    "count; reach 0 (I.6)."))
I.append("### I.2 The runtime string is the value's `ToString`, overrides included (sites-and-reach finding 2; away, under A1)")
I.append(wrap(
    "L33 takes `(nameProperty.value as JSValue)?.ToString()`: the runtime class's override where it has one, not always "
    "the `toString` method. `JSObject.ToString` (`R/JSObject.DynamicDispatch.cs` L32-L51) calls the `toString` method "
    "of an ordinary object or a function; an array (`Broiler.JS/Broiler.JavaScript.BuiltIns/Array/JSArray.cs` "
    "L100-L112) joins its elements' strings with no `toString` lookup and no cycle guard, so its own `toString` is never "
    "called but its elements' conversions run; an error (`BuiltIns/Error/JSError.cs` L96) runs the builtin error string, "
    "whose `name` and `message` reads can run getters; a regexp (`BuiltIns/RegExp/JSRegExp.cs` L451), a generator "
    "(`BuiltIns/Generator/JSGenerator.cs` L59) and a typed array (`BuiltIns/Array/Typed/JSTypedArray.cs` L893) make no "
    "user call; a boxed primitive takes its own overrides (`R/JSPrimitiveObject.cs` L19). `JSObject.ToString` resets "
    "its re-entry flag before converting a returned object (L43-L46), so two objects whose `toString` methods return "
    "each other, or a cyclic array (`a.push(a)`), recurse without bound in the runtime (a host stack overflow)."))
I.append(wrap(
    "**Listed under A1 (away; 155a).** At a logical arm or an L7 `=` write whose store names nothing (a read-only binding "
    "included), 3f now runs that conversion where o3e and the specification run none: the user code that runs can be an "
    "array's elements' or an error's getters, and an unbounded recursion is new there (at a writable `JSVariable` "
    "o3e's setter already converts, so it is not new there). Example: `x ??= class { static name = ((a) => (a.push(a), "
    "a))([]) }` to an indirect-eval root `var` (K7, S2). C.3's predicate, the extra-call and throw bullets and H.2 are "
    "corrected so; the message -c4 says \"converted to a string at least once more, which can run user code (its "
    "toString, an array's elements, an error's name and message)\" and \"a cyclic one recurses without end\". Reach 0 "
    "(I.6)."))
I.append("### I.3 The test reads any own `name` data property (sites-and-reach finding 3, texts finding 5; away, under A1)")
I.append(wrap(
    "`HasPlaceholderName` reads `GetInternalProperty(name)` and tests `IsValue` (L29-L31), with no link to how the "
    "property was made, and the pending flag is cleared only at L58, L71 and L137. So a class whose static block defines "
    "or redefines `name` as a data property (`Object.defineProperty(this, 'name', { value: 'native' })`, or `\"\"` while "
    "pending, a matching Symbol, or an object) is renamed and converted just as one with a static `name` element. A1's "
    "form reads \"an anonymous class whose own `name` data property, set by a static element or a static block, has the "
    "runtime string `\"\"` or `\"native\"` or is an object\" (C.3's rename bullet and design 3.9's A1 row restated so). "
    "Example: `a ??= class { static { Object.defineProperty(this, 'name', { value: 'native' }) } }` to a root `var`: 3f "
    "`\"a\"`; o3e and the specification `\"native\"`. A static method named `name` is a data property holding a "
    "function, converted through its `toString` (the builtin's source text unless a static block replaces it), so it is "
    "tested as any object; a static accessor named `name` is not a value (L29-L31: false, no call). The message's "
    "\"static name field\" (-c3) is written \"own name property, set by a static element or a static block\" in -c4. "
    "**Listed under A1 (away; 155a).** Reach 0 (I.6; the recount's STATICNAME_WIDE class includes "
    "`defineProperty(this, 'name'` and finds no such hit, `rb28/work/recount-reach-c4.txt`)."))
I.append("### I.4 The re-entry flag (texts lens finding 1): H.4 (3) restated")
I.append(wrap(
    "For a `toString` returning its own object, the flag is set at L40 and reset only at L45, for a different returned "
    "value, so every later test answers `\"Stack overflow\"` with no call. The user-call count is then 1 at o3e and at 3f "
    "only where o3e itself tests the object (a writable `JSVariable` store); where the store names nothing it goes 0 -> "
    "1, A1's own move, as for any object. If the method throws (L42), the flag is never reset: every later test of that "
    "object makes no call and does not throw, so \"at least once more\" and \"a toString that throws now throws\" hold "
    "for the first test of that object only; an object that threw once is converted afterwards with no call. H.4 (3) "
    "and C.3's throw bullet are restated so; the message's \"at least once more\" and \"throws\" are read with these two "
    "flag exceptions, which are the runtime's at o3e and 3f alike. Reach 0 (I.6)."))
I.append("### I.5 L6 and L4 by the code (texts finding 2, sites-and-reach findings 4 and 5; toward, listed)")
I.append(wrap(
    "**L6's head forms.** The for-loop pass renames a C-style head's name to its carrier temporary "
    "(`C/ForLoopPreparation.cs` RenameInHead L1240-L1254; the name `<d>:<n>`, L178) in a `const` head's test (L1023) "
    "and update (L1050), whatever they hold, and in a `let` head's update (L1050) only where the update holds no "
    "function or arrow expression (`ContainsClosure` L943, `ClosureDetector` in "
    "`Broiler.JS/Broiler.JavaScript.Ast/AstVisitor.cs` L70-L83); a `let` head's test is moved into the body and keeps "
    "the source binding (L1002-L1019), so by this reading it holds no L6 move. Where the head name is renamed, a "
    "definition assigned there to it by `=` (o3e's `=` arm passes the carrier's name: C.3.1, \"the name string ... "
    "equal but for L6's temporaries\") or by `||=`, `&&=`, `??=` (S2: o3e's store infers the carrier's name where the "
    "carrier is a `JSVariable` and names nothing where it is a plain local) takes the source name at 3f, as in the "
    "specification. So L6 covers: a function, arrow or class assigned or logically assigned in a `const` head's test or "
    "update (the specification then throws a TypeError at the write, after naming; o3e's carrier write is unchanged by "
    "3f, which changes only the name given before it), and a class so assigned in a `let` head's update (3f-14's "
    "`D15`). Design 3.9's L6 (\"a `const` C-style head's declarator; a class assigned in a `let` head's test or "
    "update\"), H.4 (2) and the message -c3 did not name the `const` head's test and update forms or the logical "
    "operators in words. **Listed (toward; 155a)**; the message -c4 names them (I.7). Reach 0: FORHEAD (any "
    "assignment operator in a `let` or `const` head's test or update, `rb24/work/review-model-soundness/scan-review.js` "
    "L27-L32) 0 on every gated population and the drafts (design 3.9 L6, 7.3), FORCONST likewise, and I.6's "
    "operator-only counts."))
I.append(wrap(
    "**L4's plain local.** VisitBlock gives a `JSValue` local to every non-lexical, non-captured declared name where raw "
    "locals are allowed (`C/Statements/FastCompiler.VisitBlock.cs` L181, L237-L238), a function declaration's binding "
    "in function code included. So L4 reads \"ordinary function code or a class static block: a non-captured, "
    "var-scoped binding held as a plain `JSValue` local (a `var`, a parameter, a function declaration's binding, a class "
    "static block's plain `var`); declarators and logical assignments\" (C.2's added sentence). A function "
    "declaration's binding moves by a logical assignment (S2) only: `function o() { function g() {} g &&= function () "
    "{}; return g.name }` gives `\"\"` at o3e and `\"g\"` at 3f and in node. **Listed (toward; 155a)**; the message -c4 "
    "names it (I.7). Reach 0: every LOGOP target in the gated populations is a `var` (I.6), and step c's logical "
    "assignments of a definition are `Issue763Tests` L142, L147 (a Script `var`) and `Issue847Tests` L86-L92 (a Script "
    "`let`)."))
I.append("### I.6 Gated reach, recounted with no right-side pattern (texts lens finding 4)")
I.append(wrap(
    "`rb28/work/recount_reach_c4.py`'s definition pattern misses an arrow whose parameter list holds nested parentheses "
    "(`(a = f()) =>`) and a comment between the operator and the definition, so its LOGDEF and ARGSDEF counts are "
    "approximate (C.3.2 restated so). This fixer's operator-only recount (`rb28/work/recount_reach_c5.py`, output "
    "`rb28/work/recount-reach-c5.txt`; the populations of c4's recount; every hit printed and read) counts every `&&=`, "
    "`||=`, `??=` (LOGOP) and every plain write to `arguments` (ARGSW), whatever the right side: e-eval-neg LOGOP 0, "
    "ARGSW 106 (347 files); e-annexb-neg 0, 0 (1051); e-class-neg 0, 8 (2962); snippets-d-82 0, 15 (82); b1probes-86 "
    "0, 3; the bundle 1, 1; the vectors 19, 4 (94 files). The 20 LOGOP hits are V041's `var a; a ??= function () {}` and, "
    "in the vectors, the three `var` forms c4 C.3.2 names (`semantics__named-evaluation.vectors` L78/L82, L89/L93, "
    "L221/L225) and number, regexp and syntax-error forms (`syntax__expressions.vectors` L491-L506, "
    "`syntax__lexical.vectors` L2544-L2571): every target a `var`, no class on any right side. The 137 ARGSW hits are "
    "parameter defaults and arrow parameters named `arguments` and writes of a string, a number or a parameter "
    "default: no definition. Step c (a git grep of the three operators at o3e over Compiler.Tests, Parser.Tests and "
    "Integration.Tests): 32 lines (Compiler.Tests 18, Integration.Tests 14, Parser.Tests 0), no class on any right "
    "side and no read-only target. With SHADOW_ASG 0 (C.3.2), no gated input holds a logical assignment or an L7 write "
    "of a class, or any such write to a read-only binding: the gated reach of I.2, I.3 and I.4 (all A1) and of L9 is "
    "**0**, and I.5's is 0 by FORHEAD, FORCONST and these counts. The gated moves stay V039, V041 and V042."))
I.append("### I.7 The texts (texts lens findings 2-5)")
I.append(wrap(
    "**The message.** `b1/c3f/message-3f-c4.txt` (" + msha + ") replaces `message-3f-c3.txt` (72221cc1, not edited); "
    "body `rb28/work/message-3f-c4-body.txt` by `rb28/work/make_message_c4_body.py`, diff `rb28/work/message-c3-to-c4.diff`. "
    "Only its lines 23-37 change: L4 reads \"a function's plain local var, parameter or function declaration's binding, "
    "or a class static block's plain var, by a declarator or a logical assignment\"; L6 reads \"a const for-loop head's "
    "binding, a function, arrow or class assigned or logically assigned to it in the head's test or update, and a class "
    "so assigned in a let head's update, which took a temporary's name or none\"; A1 reads \"One away from it, at a "
    "logical assignment and at an eval shadow's or an arguments write by plain assignment, not at a declarator: an "
    "anonymous class whose own name property, set by a static element or a static block, has the string empty or "
    "\"native\" (a Symbol with no, an empty or a \"native\" description, or an object converting to one of them, "
    "included) now takes the assigned name where the store does not itself name it, a read-only binding included, and "
    "an object held there is converted to a string at least once more, which can run user code (its toString, an "
    "array's elements, an error's name and message), so a conversion that throws now throws, and a cyclic one recurses "
    "without end.\" L1-L3, L5, L7, L8, L9 and every other line stay as -c3."))
I.append(wrap(
    "**The design check.** `b1/c3f/design-check-o3f-c4.md` (" + dsha + ") replaces `design-check-o3f-c3.md` "
    "(37a5149b, not edited); maker `rb28/work/make_design_check_c4.py`, diff `rb28/work/design-check-c3-to-c4.diff`. "
    "It changes only section 7's header (which message each row quotes), its L4, L6 and A1 rows and O-4. The -c3 file's "
    "own changes from -c2 (texts lens finding 4, which c4 named only in its files list) were section 7's L9 row, its "
    "A1 row and O-4. The carried title (\"stage RB-26\") and the input table's message-3f-c1.txt row stay as written at "
    "RB-26 (history); section 7's header now names the -c4 message."))
I.append(wrap(
    "**The 154a gloss** (texts lens finding 3) is stated in the Revision c5 note. **Width:** c4's L344 and L583 (over "
    "120 columns) are carried; c5's new lines are at most 120 columns."))
I.append("### I.8 Predictions, steps, allow and admit: confirmed under c5")
I.append(wrap(
    "No draft holds an array, error, cyclic or self-returning static `name` value, a static block that defines `name`, "
    "a function declaration's binding at a logical arm, or an assignment in a `const` head's test or update (3f-14 "
    "holds two `const` declarators and a class in a `let` head's update, C.3.3; 3f-15's logical arms target a `var` and "
    "a parameter), so `predictions-3f-c1.tsv` (8f8cb7fe) moves no cell and what c3f-diag-2 must show is section D's "
    "list, unchanged. Design 9's step predictions (section E), the 3-row allow file (`rb24/allow-prev-3f.draft.tsv` "
    "f728a177, data rows d32ceeb7), admit-v13.tsv L2260-L2262 (57368f73) and the development prediction (section F) "
    "stand. src-c1 (7d3f1b88) stands: no code change, no 6th path."))
I.append("### I.9 The records findings (procedure-and-records lens)")
I.append(wrap(
    "Finding 1 (the RB-27 verifier's find walk) and finding 2 (the texts lens's `; echo`) are recorded by late "
    "DEPARTUREs at actions-v13.log L40799 and L40802 (no retake, (xcvi) and the brief). Finding 3 (absence tests not "
    "joined to the write): the absence proof is the writer's call that printed the absent paths at "
    "2026-12-17T08:49:59Z, the `mkdir` of `rb28/work` at 2026-12-17T08:50:56Z and every maker's open mode x; this fixer "
    "joins its absence tests to its writes by `&&`. Finding 4 (the RE-ENTRY line's unstamped call): its facts came from "
    "a call bounded by 2026-12-17T08:49:59Z and 2026-12-17T08:50:29Z, and were rechecked by the lens. No log is "
    "rewritten."))
body = text.rstrip("\n") + "\n\n" + "\n\n".join(I) + "\n"
new_lines.extend("\n\n".join(I).splitlines())
for l in new_lines:
    assert len(l) <= 120, (len(l), l[:60])
assert "@" not in body
body.encode("ascii")
with open(out, "x", encoding="ascii") as f:
    f.write(body)
print("lines", body.count("\n"), "sha256", hashlib.sha256(body.encode()).hexdigest(), "message", msha, "design check", dsha)
