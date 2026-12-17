# RB-28 (SJL-15.5 B-1 redo, commit 3f), the addendum c4 writer: the body of b1/c3f/message-3f-c3.txt from
# message-3f-c2.txt (read only, its sum asserted), less its blank line and two trailer lines (asserted equal to
# trailers.txt), with L9 added as the last toward item and the A1 sentence rewritten under 154a by one asserted
# replacement. Output open mode x. Run: env -C <rb28/work> python3 -I -B make_message_c3_body.py <c2> <trailers> <out>
import hashlib
import sys

c2_path, trailers_path, out_path = sys.argv[1:4]
raw = open(c2_path, "rb").read()
assert hashlib.sha256(raw).hexdigest() == "e934c26314b7535a56aa1e222e074a046016b3e79c5bb3152f9dce77f1a3585f"
tr = open(trailers_path, "rb").read()
assert hashlib.sha256(tr).hexdigest() == "46abfaaee8ecfca38b788a4da150378f2cba4414454d79ab31e40c5930ff8c93"
text = raw.decode("ascii")
assert text.endswith("\n\n" + tr.decode("ascii"))
body = text[: -len("\n" + tr.decode("ascii"))]
old = (
    "and an eval shadow's write, and a write to arguments through its holder's binding,\n"
    "where the forwarded store does not name. One away from it, at a logical assignment\n"
    "and at an eval shadow's or an arguments write by plain assignment, not at a declarator:\n"
    "an anonymous class whose static name field is an empty string now takes the assigned\n"
    "name where the store does not itself name it, and an object-valued static name field\n"
    "has its toString called once more there, so a toString that throws now throws.\n")
new = (
    "and an eval shadow's write, and a write to arguments through its holder's binding,\n"
    "where the forwarded store does not name; and a logical assignment, or such a write, to\n"
    "a read-only binding (a function expression's own name, a const, a class's inner name\n"
    "or an import), which named nothing before. One away from it, at a logical assignment\n"
    "and at an eval shadow's or an arguments write by plain assignment, not at a declarator:\n"
    "an anonymous class whose static name field's string is empty or \"native\" (a Symbol\n"
    "with no, an empty or a \"native\" description included) now takes the assigned name\n"
    "where the store does not itself name it, a read-only binding included, and an\n"
    "object-valued static name field has its toString called at least once more there, so\n"
    "a toString that throws now throws.\n")
assert body.count(old) == 1
body = body.replace(old, new)
assert max(len(l) for l in body.split("\n")) <= 87
assert "@" not in body
out = body.encode("ascii")
with open(out_path, "xb") as f:
    f.write(out)
print(hashlib.sha256(out).hexdigest(), body.count("\n"), "lines", max(len(l) for l in body.split("\n")), "longest")
