# RB-20 fixer, paper only: cross_ci_3e.py (the designer's, work/design) re-run with the review's classes added to the
# moving classes (scan-fix.js: DX4, DX3F, MAPS, ARGARV, ARGARR, ARGARRN, ARGNULLEV, SVAE) and the 29 revised drafts
# (scan3e.js and scan-fix.js over rb20/snippets-3e into work/fix/scan/snippets3e-r2-*). Writes scan/cross-ci-3e-r2.txt.
# Run with python3 -I -B from rb20/work/fix.
import collections, os

H = os.path.dirname(os.path.abspath(__file__))
R = os.path.join(H, "..", "read-tests-and-moves")
S = os.path.join(H, "scan")
POPS = [("snippets-d-82", [os.path.join(R, "out-snip82-hits.tsv"), os.path.join(R, "snip82-dx-hits.tsv"), os.path.join(S, "snip82-fix-hits.tsv")]),
        ("b1probes-86", [os.path.join(R, "out-b1p86-hits.tsv"), os.path.join(R, "b1p86-dx-hits.tsv"), os.path.join(S, "b1p86-fix-hits.tsv")]),
        ("bundle", [os.path.join(R, "out-bundle-hits.tsv"), os.path.join(R, "bundle-dx-hits.tsv"), os.path.join(S, "bundle-fix-hits.tsv")]),
        ("vectors", [os.path.join(R, "out-vec-hits.tsv"), os.path.join(R, "vec-dx-hits.tsv"), os.path.join(S, "vec-fix-hits.tsv")]),
        ("e (three populations)", [os.path.join(R, "out-e-hits.tsv"), os.path.join(R, "e-dx-hits.tsv"), os.path.join(S, "e-fix-hits.tsv")]),
        ("corpus (steps a, b)", [os.path.join(R, "out-corpus-hits.tsv"), os.path.join(R, "corpus-dx-hits.tsv"), os.path.join(S, "corpus-fix-hits.tsv")]),
        ("snippets-3e (29 drafts, revision 2)", [os.path.join(S, "snippets3e-r2-hits.tsv"), os.path.join(S, "snippets3e-r2-fix-hits.tsv")])]
CI = ["CI11", "CI12", "CI13", "CI13A", "CI14"]
MOVE = ["BFXA", "BFXLL", "ARGS", "ARGAT", "DX3", "DX4", "DX3F", "MAPS", "ARGARV", "ARGARR", "ARGARRN", "ARGNULLEV", "SVAE"]

def load(path):
    d = collections.defaultdict(set)
    if path and os.path.exists(path):
        for line in open(path, encoding="utf-8"):
            p = line.rstrip("\n").split("\t")
            if len(p) >= 2 and p[0] != "input":
                d[p[0]].add(p[1])
    return d

out = []
for name, files in POPS:
    d = collections.defaultdict(set)
    for f in files:
        for k, v in load(f).items():
            d[k] |= v
    cnt = {c: sorted(k for k, v in d.items() if c in v) for c in CI}
    mv = {m: sorted(k for k, v in d.items() if m in v) for m in MOVE[5:]}
    out.append("%s: %s | review classes: %s" % (name, ", ".join("%s %d" % (c, len(cnt[c])) for c in CI), ", ".join("%s %d" % (m, len(mv[m])) for m in MOVE[5:])))
    for c in CI:
        for k in cnt[c]:
            ov = sorted(set(MOVE) & d[k])
            out.append("  %s %s%s" % (c, k, (" overlaps " + " ".join(ov)) if ov else ""))
    for m in MOVE[5:]:
        for k in mv[m]:
            out.append("  %s %s" % (m, k))
text = "\n".join(out) + "\n"
open(os.path.join(S, "cross-ci-3e-r2.txt"), "w", encoding="utf-8", newline="\n").write(text)
print(text)
