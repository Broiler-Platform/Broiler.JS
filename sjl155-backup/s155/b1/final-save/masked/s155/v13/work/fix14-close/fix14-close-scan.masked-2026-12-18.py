import os, re, sys
# fix14-close-scan.py <since epoch> <folder>... -- <file>...: counts, paths and variable names only; no value printed,
# no environment variable read.
since = float(sys.argv[1])
args = sys.argv[2:]
cut = args.index("--")
folders, files = args[:cut], args[cut + 1:]
paths = []
for d in folders:
    for root, dirs, names in os.walk(d):
        dirs.sort()
        for n in sorted(names):
            p = os.path.join(root, n)
            if os.path.isfile(p) and not os.path.islink(p) and os.stat(p).st_mtime >= since:
                paths.append(p)
for p in files:
    if os.path.isfile(p):
        paths.append(p)
paths = sorted(set(paths))
SECRET = re.compile(rb"(gh[pousr]_[A-Za-z0-9]{20,}|github_pat_[A-Za-z0-9_]{20,}|sk-[A-Za-z0-9_-]{20,}|AKIA[0-9A-Z]{16}|-----BEGIN [A-Z ]*PRIVATE KEY-----|xox[abp]-[A-Za-z0-9-]{10,})")
NAME = re.compile(rb"\b([A-Za-z_][A-Za-z0-9_]*(?:TOKEN|SECRET|KEY|PASSWORD|EMAIL|CREDENTIAL|AUTH)[A-Za-z0-9_]*)\s*=", re.I)
ADDR = re.compile(rb"[A-Za-z0-9._%+-]+\x40[A-Za-z0-9.-]+\.[A-Za-z]{2,}")
MODEL = re.compile(rb"\bclaude-(?<model<model>model<model>instant|[0-9]+[-.][0-9])|\b(?<model<model>model<model>[- ]?[0-9]", re.I)
val, names, addr, model = [], set(), [], []
for p in paths:
    b = open(p, "rb").read()
    if SECRET.search(b):
        val.append(p)
    for m in NAME.finditer(b):
        names.add(m.group(1).decode("ascii", "replace"))
    if ADDR.search(b):
        addr.append(p)
    if MODEL.search(b):
        model.append(p)
print("files", len(paths))
print("secret-shaped values", len(val))
for p in val:
    print("  value-file", p)
print("secret-shaped names", len(names), " ".join(sorted(names)))
print("address-shaped files", len(addr))
for p in addr:
    print("  address-file", p)
print("model-shaped files", len(model))
for p in model:
    print("  model-file", p)
