"""Make the body of message-3f-c2.txt from message-3f-c1.txt (2014fff8): its body (all but the blank line and the two
trailer lines, which are asserted equal to trailers.txt) with only the A1 sentence rewritten under 153a, by one exact,
asserted replacement. Inputs are read only; the body is written new (open mode x).
Run with python3 -I -B, argv: message-3f-c1.txt, trailers.txt, body path."""
import hashlib
import sys

src, trailers, dst = sys.argv[1], sys.argv[2], sys.argv[3]
data = open(src, "rb").read()
assert hashlib.sha256(data).hexdigest().startswith("2014fff8"), "message-3f-c1 sum"
tdata = open(trailers, "rb").read()
assert hashlib.sha256(tdata).hexdigest().startswith("46abfaae"), "trailers sum"
text = data.decode("ascii")
tail = "\n" + tdata.decode("ascii")
assert text.endswith(tail), "message ends with a blank line and the trailers"
body = text[: -len(tail)]

old = """where the forwarded store does not name. One away from it, at a logical assignment
only: an anonymous class whose static name field is an empty string now takes the
assigned name where the store does not itself name it, and an object-valued static
name field is converted to a string once more there.
"""
new = """where the forwarded store does not name. One away from it, at a logical assignment
and at an eval shadow's or an arguments write by plain assignment, not at a declarator:
an anonymous class whose static name field is an empty string now takes the assigned
name where the store does not itself name it, and an object-valued static name field
has its toString called once more there, so a toString that throws now throws.
"""
assert body.count(old) == 1, "A1 sentence found once"
body = body.replace(old, new)
assert "@" not in body
assert max(len(line) for line in body.split("\n")) <= 87, "line widths as -c1"
with open(dst, "x", encoding="ascii", newline="") as f:
    f.write(body)
print(hashlib.sha256(body.encode("ascii")).hexdigest(), body.count("\n"))
