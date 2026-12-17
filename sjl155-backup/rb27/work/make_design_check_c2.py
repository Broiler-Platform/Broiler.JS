"""Make design-check-o3f-c2.md from design-check-o3f-c1.md (269b5043) with only section 7's A1 row and O-4 rewritten
under 153a (addendum c3 C.3), by exact, asserted replacements. The -c1 file is read only; the -c2 file is written new
(open mode x). Run with python3 -I -B, argv: -c1 path, -c2 path."""
import hashlib
import sys

src, dst = sys.argv[1], sys.argv[2]
data = open(src, "rb").read()
assert hashlib.sha256(data).hexdigest().startswith("269b5043"), "design-check -c1 sum"
text = data.decode("ascii")


def rep(old, new):
    global text
    n = text.count(old)
    assert n == 1, (n, old[:80])
    text = text.replace(old, new)


rep("""| **A1** (restated, logical arms only) | an anonymous class whose static `name` field holds `""`, at a logical arm whose store does not itself name it; an object-valued static `name` field's `toString` called once more at a logical arm | VA L321-L335, L592-L597 (JV's `HasPlaceholderName`, read only, decides); **not** VD (L93: no wrapper for a class) | "One away from it, at a logical assignment only: ..." |
""", """| **A1** (restated under 153a, addendum c3 C.3) | at the logical arms (L2-L5, L7, L8) and at L7's `=` write (the eval shadow's and the arguments route's writes in ShadowAssign): an anonymous class whose static `name` field holds `""` is renamed where the store does not itself name it, and a class's object-valued static `name` field has its `toString` called once more than at o3e (Script code included), so a throwing `toString` throws where the store names nothing; a declarator adds no call | VA L321-L335 (the static-slot logical arm: L2, L3, L4, L8), L592-L597 used at L610 and L619 (AssignIdentifier's logical arm: L5), L455-L466 (ShadowAssign's logical arm: L7), L421-L426 (ShadowAssign's `=` write: L7); JV's `HasPlaceholderName` (L24-L45, read only) decides; **not** VD (L93: no wrapper for a class) | "One away from it, at a logical assignment and at an eval shadow's or an arguments write by plain assignment, not at a declarator: ..." (`message-3f-c2.txt`) |
""")

rep("""- O-4 (new): at a logical arm (A1 restated), the wrapper's `HasPlaceholderName` call runs a class's object-valued static
  `name` field's user `toString`; a throwing `toString` therefore throws there where the store infers nothing at o3e
  (an eval code's root variable, a plain local, a with object's property). 152a restates A1 as the logical arms only
  after Q-155-120 named this mechanism for declarators; reach 0 (STATICNAME 0 on every gated population). Recorded
  for the addendum lenses (addendum C.3).
""", """- O-4 (rewritten at -c2 under 153a, "List both under A1 (Recommended)"; addendum c3 C.3): at the logical arms (VA
  L321-L335, L455-L466, and AssignIdentifier's `NamedRight` L592-L597 at L610 and L619) and at ShadowAssign's `=`
  write (VA L421-L426), the wrapper's `HasPlaceholderName` call (JV L24-L45, read only) runs a class's object-valued
  static `name` field's user `toString` once more than o3e, so a throwing `toString` throws where the store names
  nothing at o3e (an eval code's root variable, a plain local or parameter, a with object's or the global object's
  property, an eval shadow's or arguments write whose forwarded target is not a `JSVariable`); at a `JSVariable` store
  o3e's setter makes the same call, so only the count moves there. A class whose static `name` field holds `""` is
  renamed at the same sites where the store does not itself name it. 153a lists both under A1 with no code change; a
  declarator adds no call (VD L93, 152a). Reach 0 (STATICNAME 0 and SHADOW_ASG 0 on every gated population; addendum
  c3 C.3.2). This -c2 file differs from `design-check-o3f-c1.md` (269b5043, not edited) only in section 7's A1 row and
  this O-4; the candidate's message is `message-3f-c2.txt`.
""")

assert "@" not in text
with open(dst, "x", encoding="ascii", newline="") as f:
    f.write(text)
print(hashlib.sha256(text.encode("ascii")).hexdigest(), text.count("\n"))
