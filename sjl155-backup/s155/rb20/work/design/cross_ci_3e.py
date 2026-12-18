# RB-20 (SJL-15.5 B-1 redo), the designer of commit 3e, paper only: ruling (lxxiii)(7)'s rescan of the four scan shapes
# CI-11..CI-14 over the gated populations, read from the tests reader's scan3e.js outputs (its CI classes restate
# scan3c-design.js's, approximately) and this stage's scan of snippets-3e, and the overlap of each CI input with the
# classes where 3e's change is not the identity (BFXA, BFXLL, ARGS, ARGAT, DX3 and the BFARG+BFNNS 'var arguments'
# shape). Writes scan-out-3e/cross-ci-3e.txt. Run with python3 -I -B from rb20/work/design.
import collections, os

H = os.path.dirname(os.path.abspath(__file__))
R = os.path.join(H, "..", "read-tests-and-moves")
POPS = [("snippets-d-82", os.path.join(R, "out-snip82-hits.tsv"), os.path.join(R, "snip82-dx-hits.tsv")),
        ("b1probes-86", os.path.join(R, "out-b1p86-hits.tsv"), os.path.join(R, "b1p86-dx-hits.tsv")),
        ("bundle", os.path.join(R, "out-bundle-hits.tsv"), os.path.join(R, "bundle-dx-hits.tsv")),
        ("vectors", os.path.join(R, "out-vec-hits.tsv"), os.path.join(R, "vec-dx-hits.tsv")),
        ("e (three populations)", os.path.join(R, "out-e-hits.tsv"), os.path.join(R, "e-dx-hits.tsv")),
        ("corpus (steps a, b)", os.path.join(R, "out-corpus-hits.tsv"), os.path.join(R, "corpus-dx-hits.tsv")),
        ("snippets-3e (drafts)", os.path.join(H, "scan-out-3e", "snippets3e-hits.tsv"), None)]
CI = ["CI11", "CI12", "CI13", "CI13A", "CI14"]
MOVE = ["BFXA", "BFXLL", "ARGS", "ARGAT", "DX3"]

def load(path):
    d = collections.defaultdict(set)
    if path and os.path.exists(path):
        for line in open(path, encoding="utf-8"):
            p = line.rstrip("\n").split("\t")
            if len(p) >= 2 and p[0] != "input":
                d[p[0]].add(p[1])
    return d

out = []
for name, hits, dx in POPS:
    d = load(hits)
    for k, v in load(dx).items():
        d[k] |= v
    cnt = {c: sorted(k for k, v in d.items() if c in v) for c in CI}
    out.append("%s: %s" % (name, ", ".join("%s %d" % (c, len(cnt[c])) for c in CI)))
    for c in CI:
        for k in cnt[c]:
            ov = sorted(set(MOVE) & d[k])
            out.append("  %s %s%s" % (c, k, (" overlaps " + " ".join(ov)) if ov else ""))
text = "\n".join(out) + "\n"
open(os.path.join(H, "scan-out-3e", "cross-ci-3e.txt"), "w", encoding="utf-8", newline="\n").write(text)
print(text)
