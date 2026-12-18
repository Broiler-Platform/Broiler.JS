import glob, os, re, sys

# evfn_superset.py <s155 dir>: a text superset for the predictions lens's should-fix 2 (design-3f 3.9 family L3): units
# (a snippet file; a probe's tt(...) line; a vectors 'script:' line) that hold a direct eval call (an 'eval(' not written
# '(0, eval)') AND a function or arrow AND a '.name' read other than an error's ('e.name', 'err.name',
# 'constructor.name'). Read only; prints the counts and each hit's unit.
S = sys.argv[1]
DIRECT = re.compile(r"(?<![\w.])eval\s*\(")
INDIRECT = re.compile(r"\(\s*0\s*,\s*eval\s*\)")
FN = re.compile(r"\bfunction\b|=>")
NAME = re.compile(r"\.name\b")
ERRNAME = re.compile(r"\b(e|err|ex|error)\.name\b|constructor\.name\b")


def hit(text):
    t = INDIRECT.sub("", text)
    if not DIRECT.search(t) or not FN.search(t):
        return False
    rest = ERRNAME.sub("", t)
    return bool(NAME.search(rest))


pops = {}
units = []
for f in sorted(glob.glob(os.path.join(S, "b1/inputs/snippets-d-82/*.js"))):
    units.append(("snippets-d-82", os.path.basename(f), open(f, encoding="utf-8").read()))
for name, path in (("b1probes-86", "b1/inputs/b1probes-86/probes-b1.js"), ("bundle", "b1/c3e-g/d/probes-bundle/program.js")):
    for i, line in enumerate(open(os.path.join(S, path), encoding="utf-8"), 1):
        if line.startswith("tt("):
            units.append((name, "L%d" % i, line))
for f in sorted(glob.glob(os.path.join(S, "rb24/work/design/vec/*.vectors"))):
    for i, line in enumerate(open(f, encoding="utf-8"), 1):
        if line.startswith("script:"):
            units.append(("vectors", "%s:L%d" % (os.path.basename(f), i), line))
for pop, unit, text in units:
    n, h = pops.get(pop, (0, 0))
    k = hit(text)
    pops[pop] = (n + 1, h + (1 if k else 0))
    if k:
        print("HIT\t%s\t%s\t%s" % (pop, unit, text.strip().replace("\t", " ")[:200]))
for pop, (n, h) in sorted(pops.items()):
    print("%s\tunits %d\thits %d" % (pop, n, h))
