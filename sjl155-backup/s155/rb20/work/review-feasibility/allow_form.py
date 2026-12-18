"""Replica of check-step-v13.py load_allow's form checks (read only), plus a cross-check of each row's previous
answer against b1/c3d-g/d/rows.tsv and its new answer against the predicted output's sha256 or $REF's answer.
Usage: python3 -I -B allow_form.py <allow file> <3d rows.tsv> <ref rows.tsv> <predicted-outputs dir>"""
import hashlib, os, sys

STEP_LABELS = ("a", "b", "c", "d", "e-eval-neg", "e-annexb-neg", "e-class-neg")


def kind_of(st):
    return st if st in ("a", "b", "c", "d") else "e"


def rows(path):
    out = {}
    for line in open(path, encoding="utf-8"):
        f = line.rstrip("\n").split("\t")
        if len(f) >= 2:
            out[f[0]] = f[1]
    return out


allow, r3d, rref, pred = sys.argv[1:5]
p3d, pref = rows(r3d), rows(rref)
seen = {}
bad = 0
n = 0
for i, line in enumerate(open(allow, encoding="utf-8"), start=1):
    if not line.strip() or line.startswith("#"):
        continue
    f = line.rstrip("\n").split("\t")
    if len(f) != 5:
        print("BAD %d fields=%d" % (i, len(f))); bad += 1; continue
    st, key, pa, na, ref = f
    ok = st in STEP_LABELS and key.startswith(kind_of(st) + "|") and pa != na and ref.strip() and (st, key, pa) not in seen
    seen[(st, key, pa)] = i
    n += 1
    name = key.split("|", 2)[2]
    pf = os.path.join(pred, name + ".3e.out.txt")
    psha = ("sha256:" + hashlib.sha256(open(pf, "rb").read()).hexdigest()) if os.path.isfile(pf) else "-"
    print("L%d form=%s prev==3d:%s now==pred:%s now==ref:%s refnow==prev:%s" % (
        i, "OK" if ok else "BAD", pa == p3d.get(key), na == psha, na == pref.get(key), pref.get(key) == pa))
    bad += 0 if ok else 1
print("rows=%d bad=%d" % (n, bad))
