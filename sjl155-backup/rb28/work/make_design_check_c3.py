# RB-28 (SJL-15.5 B-1 redo, commit 3f), the addendum c4 writer: b1/c3f/design-check-o3f-c3.md from
# design-check-o3f-c2.md (read only, its sum asserted) with section 7's L9 row added after L7, the A1 row rewritten and
# O-4 rewritten under 154a (addendum c4), by asserted replacements. Output open mode x.
# Run: env -C <rb28/work> python3 -I -B make_design_check_c3.py <c2> <c3>
import hashlib
import sys

c2_path, c3_path = sys.argv[1:3]
raw = open(c2_path, "rb").read()
assert hashlib.sha256(raw).hexdigest() == "3af817719366e1909879a7cf7e136d880e173dbbd08acff64ebc61a98f3a9bdd"
lines = raw.decode("ascii").split("\n")

l7 = [i for i, l in enumerate(lines) if l.startswith("| L7 |")]
a1 = [i for i, l in enumerate(lines) if l.startswith("| **A1** (restated under 153a, addendum c3 C.3) |")]
o4 = [i for i, l in enumerate(lines) if l.startswith("- O-4 (rewritten at -c2 under 153a")]
assert len(l7) == 1 and len(a1) == 1 and len(o4) == 1 and a1[0] == l7[0] + 1
assert lines[-1] == "" and lines[-2].endswith("the candidate's message is `message-3f-c2.txt`.")

L9 = (r"| **L9** (addendum c4 B.2, 154a) | a logical assignment, or an L7 `=` write, of an anonymous function, arrow or "
      r"class to a read-only binding (a sloppy named function expression's own name, a `const`, a class's inner name; a "
      r"module's import bindings, c4 H.4 (1)): o3e's setter names nothing there (JV L217-L229), 3f names the value "
      r"before the write | VA L321-L335 (S2), L421-L426 (S3), L455-L466 (S4), L592-L597 used at L610 and L619 (S5) | "
      r"\"and a logical assignment, or such a write, to a read-only binding (a function expression's own name, a "
      r"const, a class's inner name or an import), which named nothing before\" (`message-3f-c3.txt`) |")
L9 = L9.replace('\\"', '"')
A1 = (r"| **A1** (restated under 153a and 154a, addendum c4 C.3) | at the logical arms (L2-L5, L7, L8, L9) and at L7's "
      r"`=` write (L9's included): an anonymous class whose static `name` element's runtime string is `\"\"` or "
      r"`\"native\"` (a string; a Symbol with no, an empty or a `\"native\"` description; an object or array whose "
      r"string is one of them) is renamed where the store does not itself name it, a read-only binding included, and "
      r"an object-valued static `name` has its `toString` called at least once more than at o3e (Script code "
      r"included), so a throwing `toString` throws where the store names nothing (at a read-only binding, before the "
      r"write's TypeError); the carve-out is a writable `JSVariable` only; a declarator adds no call | VA L321-L335 "
      r"(the static-slot logical arm: L2, L3, L4, L8, L9), L592-L597 used at L610 and L619 (AssignIdentifier's logical "
      r"arm: L5, L9), L455-L466 (ShadowAssign's logical arm: L7, L9), L421-L426 (ShadowAssign's `=` write: L7, L9); "
      r"JV's `HasPlaceholderName` (L24-L45, read only: L29-L31 a data property only, L33 the runtime string, L36-L37 "
      r"`\"native\"`, L43-L44 `\"\"` while pending) and JSSymbol.ToString (L91) decide; **not** VD (L93: no wrapper for "
      r"a class) | \"One away from it, at a logical assignment and at an eval shadow's or an arguments write by plain "
      r"assignment, not at a declarator: an anonymous class whose static name field's string is empty or \"native\" "
      r"...\" (`message-3f-c3.txt`) |")
A1 = A1.replace('\\"', '"')
O4 = r"""- O-4 (rewritten at -c3 under 154a, "List them, no code (Recommended)"; addendum c4 C.3, H.1, H.2): at the logical
  arms (VA L321-L335, L455-L466, and AssignIdentifier's `NamedRight` L592-L597 at L610 and L619) and at ShadowAssign's
  `=` write (VA L421-L426), the wrapper's `HasPlaceholderName` call (JV L24-L45, read only) reads a class's own `name`
  data property and takes its runtime string (L33: a Symbol's description or `""`, JSSymbol L91; an object's user
  `toString`), so an object-valued static `name`'s `toString` runs at least once more than at o3e, and a throwing one
  throws where the store names nothing at o3e: an eval code's root variable, a plain local or parameter, a with
  object's or the global object's property, an eval shadow's or arguments write whose forwarded target is not a
  `JSVariable`, and a read-only binding (a sloppy named function expression's own name, a `const`, a class's inner
  name, an import), where o3e's setter names nothing and makes no call (JV L217-L229), so the throw comes before the
  write's TypeError. Only at a writable `JSVariable` does o3e's setter make the same call, so only the count moves
  there. A class whose static `name` has the string `""` while pending (L43-L44) or `"native"` (L36-L37) is renamed at
  the same sites where the store does not itself name it. At a read-only binding a function, arrow or class with no
  static `name` element now takes the name (L9, toward). 153a and 154a list these under A1 and L9 with no code change;
  a declarator adds no call (VD L93, 152a). Reach 0 (LOGDEF and ARGSDEF 0 at read-only targets, STATICNAME 0 and
  SHADOW_ASG 0 on every gated population; addendum c4 C.3.2). This -c3 file differs from `design-check-o3f-c2.md`
  (3af81771, not edited) only in section 7's L9 and A1 rows and this O-4; the candidate's message is
  `message-3f-c3.txt`."""

new = lines[: l7[0] + 1] + [L9, A1] + lines[a1[0] + 1: o4[0]] + O4.split("\n") + [""]
text = "\n".join(new)
assert "@" not in text
out = text.encode("ascii")
with open(c3_path, "xb") as f:
    f.write(out)
wide = [i + 1 for i, l in enumerate(new) if len(l) > 120 and not l.startswith("|")]
print(hashlib.sha256(out).hexdigest(), text.count("\n"), "lines; wide non-table", wide)
