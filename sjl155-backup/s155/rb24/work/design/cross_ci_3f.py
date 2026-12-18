# RB-24 (SJL-15.5 B-1 redo), the designer of commit 3f, paper only: ruling (lxxiii)(7)'s rescan. Crosses the CI-11..CI-14
# shape inputs (the classes design-3e 5.4 defined; the RB-20 tests reader's and fixer's per-input hit files, read only)
# with the inputs 3f's reach classes name (scan3f.js's hit files under scan-out/), per population, and prints the sum of
# every file read. An input in both lists is an overlap the design must trace. Run (cwd rb24/work/design):
#   python3 -I -B cross_ci_3f.py <rb20 tests-reader dir> <rb20 fix scan dir>
import hashlib, os, sys

HERE = os.path.dirname(os.path.abspath(__file__))
R, FX = sys.argv[1], sys.argv[2]
CI = {"CI11", "CI12", "CI13", "CI13A", "CI14"}
REACH = ("EVI_", "EVDG_", "WITH_", "UNDECL_", "SHADOW_")

def sha(p):
    return hashlib.sha256(open(p, "rb").read()).hexdigest()[:8]

def read_hits(path, key_of):
    out = {}
    for n, line in enumerate(open(path, encoding="utf-8")):
        if n == 0:
            continue
        f = line.rstrip("\n").split("\t")
        if len(f) < 2:
            continue
        out.setdefault(key_of(f[0]), set()).add(f[1])
    return out

def base(label):
    # scan3e labels: '<file>' or '<id>' or '<pop>|<rel>' or '<id>|<rel>'; scan3f labels: '<file>', '<prog>|<id>', '<pop>|<rel>'
    return label.split("|", 1)[1] if "|" in label else label

pops = [
    ("snippets-d-82", [os.path.join(R, "out-snip82-hits.tsv"), os.path.join(FX, "snip82-fix-hits.tsv")], os.path.join(HERE, "scan-out", "snip82-hits.tsv"), lambda s: s),
    ("b1probes-86", [os.path.join(R, "out-b1p86-hits.tsv"), os.path.join(FX, "b1p86-fix-hits.tsv")], os.path.join(HERE, "scan-out", "b1p86-hits.tsv"), base),
    ("bundle", [os.path.join(R, "out-bundle-hits.tsv"), os.path.join(FX, "bundle-fix-hits.tsv")], os.path.join(HERE, "scan-out", "bundle-hits.tsv"), base),
    ("vectors", [os.path.join(R, "out-vec-hits.tsv"), os.path.join(FX, "vec-fix-hits.tsv")], os.path.join(HERE, "scan-out", "vec-hits.tsv"), base),
    ("e", [os.path.join(R, "out-e-hits.tsv"), os.path.join(FX, "e-fix-hits.tsv")], os.path.join(HERE, "scan-out", "e-hits.tsv"), base),
]
total = 0
for pop, ci_files, f3, key in pops:
    ci = {}
    read = []
    for p in ci_files:
        if os.path.exists(p):
            read.append("%s %s" % (os.path.basename(p), sha(p)))
            for k, v in read_hits(p, key).items():
                ci.setdefault(k, set()).update(v & CI)
        else:
            read.append("%s absent" % os.path.basename(p))
    reach = {k: {c for c in v if c.startswith(REACH)} for k, v in read_hits(f3, key).items()}
    reach = {k: v for k, v in reach.items() if v}
    cin = {k: v for k, v in ci.items() if v}
    both = sorted(set(cin) & set(reach))
    total += len(both)
    counts = {}
    for v in cin.values():
        for c in v:
            counts[c] = counts.get(c, 0) + 1
    print("%s: CI inputs %s; 3f reach inputs %d (%s); overlap %d %s | read: %s; %s %s" % (
        pop, " ".join("%s %d" % (c, counts.get(c, 0)) for c in sorted(CI)), len(reach),
        ", ".join("%s %s" % (k, "+".join(sorted(v))) for k, v in sorted(reach.items())), len(both), both,
        "; ".join(read), os.path.basename(f3), sha(f3)))
print("overlap total %d" % total)
