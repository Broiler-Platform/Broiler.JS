"""rep.py <file> <edits.py>: applies the (old, new) pairs EDITS of <edits.py> to <file>; each old must occur once."""
import sys

path, edits = sys.argv[1], sys.argv[2]
ns = {}
exec(open(edits, encoding="utf-8").read(), ns)
s = open(path, encoding="utf-8").read()
for i, (a, b) in enumerate(ns["EDITS"]):
    n = s.count(a)
    if n != 1:
        sys.exit("%s: edit %d occurs %d times: %r" % (path, i, n, a[:80]))
    s = s.replace(a, b)
open(path, "w", encoding="utf-8", newline="\n").write(s)
print("%s: %d edits" % (path, len(ns["EDITS"])))
