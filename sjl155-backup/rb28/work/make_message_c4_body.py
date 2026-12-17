# RB-28 (SJL-15.5 B-1 redo, commit 3f), addendum fixer: the body of b1/c3f/message-3f-c4.txt under 155a (addendum c5
# I.5, I.7): message-3f-c3.txt less its blank line and two trailer lines, with ONLY its lines 23-37 replaced (the L4,
# L6 and A1 wording). Read only but for its own output (open mode x).
# Run: env -C <rb28/work> python3 -I -B make_message_c4_body.py <message-3f-c3.txt> <trailers.txt> <out body>
import hashlib
import sys

src, trailers, out = sys.argv[1:4]
data = open(src, "rb").read()
assert hashlib.sha256(data).hexdigest().startswith("72221cc1"), "message-3f-c3.txt is not 72221cc1"
tdata = open(trailers, "rb").read()
assert hashlib.sha256(tdata).hexdigest().startswith("46abfaae"), "trailers.txt is not 46abfaae"
lines = data.decode("ascii").split("\n")
assert lines[-1] == "", "no final newline"
lines = lines[:-1]
assert "\n".join(lines[-2:]) + "\n" == tdata.decode("ascii"), "the last two lines are not trailers.txt"
assert lines[-3] == "", "no blank line before the trailers"
body = lines[:-3]
assert len(body) == 41, len(body)

OLD = [
    "in a direct eval's code inside a function, for a var new to the function; a function's",
    "plain local var or parameter, or a class static block's plain var, by a declarator or a",
    "logical assignment; a var inside with stored to the object, and a logical assignment",
    "to a with object's or the global object's property; a const for-loop head's binding,",
    "and a class assigned in a let head's test or update, which took a temporary's name;",
    "and an eval shadow's write, and a write to arguments through its holder's binding,",
    "where the forwarded store does not name; and a logical assignment, or such a write, to",
    "a read-only binding (a function expression's own name, a const, a class's inner name",
    "or an import), which named nothing before. One away from it, at a logical assignment",
    "and at an eval shadow's or an arguments write by plain assignment, not at a declarator:",
    "an anonymous class whose static name field's string is empty or \"native\" (a Symbol",
    "with no, an empty or a \"native\" description included) now takes the assigned name",
    "where the store does not itself name it, a read-only binding included, and an",
    "object-valued static name field has its toString called at least once more there, so",
    "a toString that throws now throws.",
]
NEW = [
    "in a direct eval's code inside a function, for a var new to the function; a function's",
    "plain local var, parameter or function declaration's binding, or a class static",
    "block's plain var, by a declarator or a logical assignment; a var inside with stored",
    "to the object, and a logical assignment to a with object's or the global object's",
    "property; a const for-loop head's binding, a function, arrow or class assigned or",
    "logically assigned to it in the head's test or update, and a class so assigned in a",
    "let head's update, which took a temporary's name or none; and an eval shadow's write,",
    "and a write to arguments through its holder's binding, where the forwarded store does",
    "not name; and a logical assignment, or such a write, to a read-only binding (a",
    "function expression's own name, a const, a class's inner name or an import), which",
    "named nothing before. One away from it, at a logical assignment and at an eval",
    "shadow's or an arguments write by plain assignment, not at a declarator: an anonymous",
    "class whose own name property, set by a static element or a static block, has the",
    "string empty or \"native\" (a Symbol with no, an empty or a \"native\" description, or an",
    "object converting to one of them, included) now takes the assigned name where the",
    "store does not itself name it, a read-only binding included, and an object held there",
    "is converted to a string at least once more, which can run user code (its toString,",
    "an array's elements, an error's name and message), so a conversion that throws now",
    "throws, and a cyclic one recurses without end.",
]
assert body[22:37] == OLD, "lines 23-37 of message-3f-c3.txt differ from the expected text"
new_body = body[:22] + NEW + body[37:]
for l in NEW:
    assert len(l) <= 87, (len(l), l)
    assert "@" not in l
text = "\n".join(new_body) + "\n"
text.encode("ascii")
with open(out, "x", encoding="ascii") as f:
    f.write(text)
print("body lines", len(new_body), "max", max(len(l) for l in new_body), "sha256", hashlib.sha256(text.encode()).hexdigest())
