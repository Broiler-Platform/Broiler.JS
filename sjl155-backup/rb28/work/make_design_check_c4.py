# RB-28 (SJL-15.5 B-1 redo, commit 3f), addendum fixer: b1/c3f/design-check-o3f-c4.md from design-check-o3f-c3.md
# (37a5149b, read only) under 155a (addendum c5 I.1-I.5, I.7): ONLY section 7's header, its L4, L6 and A1 rows and O-4
# are replaced, each asserted found once. Read only but for its own output (open mode x).
# Run: env -C <rb28/work> python3 -I -B make_design_check_c4.py <design-check-o3f-c3.md> <message-3f-c4.txt> <out>
import hashlib
import sys
import textwrap

src, msg, out = sys.argv[1:4]
data = open(src, "rb").read()
assert hashlib.sha256(data).hexdigest().startswith("37a5149b"), "design-check-o3f-c3.md is not 37a5149b"
msha = hashlib.sha256(open(msg, "rb").read()).hexdigest()
text = data.decode("ascii")

R = []
R.append((
    "| Line | Form | The src-c1 that names it | Message (message-3f-c1.txt) |",
    "| Line | Form | The src-c1 that names it | Message (`message-3f-c4.txt`, " + msha[:8]
    + "; a row reading \"as RB-25\" keeps the -c1 wording, carried unchanged) |",
))
R.append((
    "| L4 (restated) | a function's non-captured `var` or parameter held as a plain local, and a class static block's "
    "plain `var`; declarators and logical assignments | VD L93-L94; VA L321-L335 | \"a function's plain local var or "
    "parameter, or a class static block's plain var, by a declarator or a logical assignment\" |",
    "| L4 (restated; addendum c5 I.5) | a function's non-captured, var-scoped binding held as a plain `JSValue` local (a "
    "`var`, a parameter, a function declaration's binding; o3e VisitBlock L181, L237-L238), and a class static block's "
    "plain `var`; declarators and logical assignments (a function declaration's binding: a logical assignment only) | "
    "VD L93-L94; VA L321-L335 | \"a function's plain local var, parameter or function declaration's binding, or a class "
    "static block's plain var, by a declarator or a logical assignment\" (`message-3f-c4.txt`) |",
))
R.append((
    "| L6 | a `const` for-loop head's declarator; a class in a `let` head's test or update | VD L64, L68-L69 (the class's "
    "hint), L93-L94 (a function's wrapper); VA L250, L295, L588 | as RB-25 |",
    "| L6 (addendum c4 H.4 (2), c5 I.5) | a `const` for-loop head's declarator; a function, arrow or class assigned or "
    "logically assigned to a head name in a `const` head's test or update; a class so assigned in a `let` head's update "
    "where the update holds no function or arrow expression (o3e FL L943, L1023, L1050; a `let` head's test keeps the "
    "source binding, FL L1002-L1019) | VD L64, L68-L69 (the class's hint), L93-L94 (a function's wrapper); VA L250, L295, "
    "L588 (the `=` arms), L321-L335 (S2, the logical arms) | \"a const for-loop head's binding, a function, arrow or class "
    "assigned or logically assigned to it in the head's test or update, and a class so assigned in a let head's update, "
    "which took a temporary's name or none\" (`message-3f-c4.txt`) |",
))
A1_OLD_START = "| **A1** (restated under 153a and 154a, addendum c4 C.3) |"
i = text.index(A1_OLD_START)
assert text.count(A1_OLD_START) == 1
j = text.index("\n", i)
R.append((
    text[i:j],
    "| **A1** (restated under 153a and 154a, addendum c4 C.3; c5 I.1-I.4) | at the logical arms (L2-L5, L7, L8, L9) and "
    "at L7's `=` write (L9's included): an anonymous class whose own `name` data property (a static `name` element's "
    "value, or one a static block defines) has the runtime string `\"\"` or `\"native\"` (a string; a Symbol with no, an "
    "empty or a `\"native\"` description; an object whose runtime string is one of them) is renamed where the store does "
    "not itself name it, a read-only binding included; an object held there is converted to a string at least once "
    "there (o3e: none), which runs user code by the object's `ToString` (an ordinary object's or a function's "
    "`toString`, an array's elements, an error's `name` and `message`), so a throwing conversion throws and a cyclic one "
    "recurses without bound there; at a writable `JSVariable` the carve-out holds (the setter's own test) and the count "
    "is o3e's plus one only where 3f's test answers false, equal where it matches or throws; the runtime's re-entry flag "
    "gives the forms with no user call (c5 I.4); a declarator adds no call | VA L321-L335 (the static-slot logical arm: "
    "L2, L3, L4, L6, L8, L9), L592-L597 used at L610 and L619 (AssignIdentifier's logical arm: L5, L9), L455-L466 "
    "(ShadowAssign's logical arm: L7, L9), L421-L426 (ShadowAssign's `=` write: L7, L9); JV's `HasPlaceholderName` "
    "(L24-L45, read only: L29-L31 a data property only, L33 the runtime string, L36-L37 `\"native\"`, L43-L44 `\"\"` "
    "while pending), JSSymbol.ToString (L91) and the runtime's `ToString` overrides (JSObject.DynamicDispatch L32-L51, "
    "JSArray L100-L112, JSError L96) decide; **not** VD (L93: no wrapper for a class) | \"One away from it, at a logical "
    "assignment and at an eval shadow's or an arguments write by plain assignment, not at a declarator: an anonymous "
    "class whose own name property, set by a static element or a static block, has the string empty or \"native\" ...\" "
    "(`message-3f-c4.txt`) |",
))
O4_START = "- O-4 (rewritten at -c3 under 154a"
k = text.index(O4_START)
assert text.count(O4_START) == 1
assert text.endswith("`message-3f-c3.txt`.\n")
O4_NEW = (
    "O-4 (rewritten at -c4 under 155a, \"List reach-0, no stop (Recommended)\", addendum c5 I.1-I.4; the -c3 text under "
    "154a stays in `design-check-o3f-c3.md`): at the logical arms (VA L321-L335, L455-L466, and AssignIdentifier's "
    "`NamedRight` L592-L597 at L610 and L619) and at ShadowAssign's `=` write (VA L421-L426), the wrapper's "
    "`HasPlaceholderName` call (JV L24-L45, read only) reads a class's own `name` data property, whether a static "
    "element or a static block made it, and takes its runtime string through the value's `ToString` (L33: a Symbol's "
    "description or `\"\"`, JSSymbol L91; an ordinary object's or a function's user `toString`; an array's elements and "
    "an error's `name` and `message` through their overrides; c5 I.2). Where the store names nothing at o3e (an eval "
    "code's root variable, a plain local or parameter, a with object's or the global object's property, an eval "
    "shadow's or arguments write whose forwarded target is not a `JSVariable`, and a read-only binding: a sloppy named "
    "function expression's own name, a `const`, a class's inner name, an import; JV L217-L229), o3e converts nothing "
    "and 3f at least once, so a throwing conversion throws there (before a read-only write's TypeError) and a cyclic "
    "array or two `toString` methods returning each other's object recurse without bound there; the re-entry flag "
    "(JSObject.DynamicDispatch L37-L46) makes every later test of a self-returning or once-thrown object call nothing "
    "(c5 I.4). At a writable `JSVariable` o3e's setter tests the same way: the count is o3e's plus one only where 3f's "
    "test answers false, and nothing moves where it matches or throws (c5 I.1). A class whose own `name` has the "
    "string `\"\"` while pending (L43-L44) or `\"native\"` (L36-L37) is renamed at the same sites where the store does "
    "not itself name it. At a read-only binding a function, arrow or class whose own `name` is the creation default now "
    "takes the name (L9, toward). 153a, 154a and 155a list these under A1 and L9 (and c5 I.2-I.4) with no code change; "
    "a declarator adds no call (VD L93, 152a). Reach 0 (addendum c5 I.6: LOGOP and ARGSW over every gated population "
    "and the step-c sources, no class on a right side and no read-only target; STATICNAME 0 and SHADOW_ASG 0, c4 "
    "C.3.2). This -c4 file differs from `design-check-o3f-c3.md` (37a5149b, not edited) only in section 7's header, "
    "its L4, L6 and A1 rows and this O-4; -c3 differed from `design-check-o3f-c2.md` in section 7's L9 and A1 rows and "
    "O-4. The candidate's message is `message-3f-c4.txt`."
)
o4 = textwrap.fill(O4_NEW, width=120, initial_indent="- ", subsequent_indent="  ",
                   break_on_hyphens=False, break_long_words=False) + "\n"
for old, new in R:
    assert text.count(old) == 1, old[:60]
    text = text.replace(old, new)
k = text.index(O4_START)
text = text[:k] + o4
for l in o4.splitlines():
    assert len(l) <= 120, len(l)
assert "@" not in text
text.encode("ascii")
with open(out, "x", encoding="ascii") as f:
    f.write(text)
print("lines", text.count("\n"), "sha256", hashlib.sha256(text.encode()).hexdigest(), "message", msha)
