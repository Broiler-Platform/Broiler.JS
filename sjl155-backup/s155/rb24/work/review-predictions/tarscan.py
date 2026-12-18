# RB-24 predictions reviewer (paper only): reads the pinned test262 tar in memory (no extraction), takes each e
# population's file list from b1/c3e-g/<step>/rows.tsv (not the designer's lists), checks each member's bytes against
# the designer's extracted copy under rb24/work/t262, and classes each file by text: NAMEREAD (.name or a quoted name),
# EVAL (eval(), WITH (with (), LOGIC (&&= ||= ??=), CLASSSTATIC (an anonymous class with static), and the crosses.
import hashlib, re, sys, tarfile, os, json
tar_path, c3e, t262 = sys.argv[1], sys.argv[2], sys.argv[3]
pops = {}
for s in ("e-eval-neg", "e-annexb-neg", "e-class-neg"):
    files = []
    for line in open(os.path.join(c3e, s, "rows.tsv"), encoding="utf-8"):
        k = line.split("\t")[0]
        if k.endswith("|original"):
            files.append(k.split("|")[1])
    pops[s] = sorted(set(files))
want = {f for v in pops.values() for f in v}
data = {}
with tarfile.open(tar_path, "r:gz") as t:
    for m in t:
        if not m.isfile():
            continue
        p = m.name.split("/", 1)[1] if "/" in m.name else m.name
        if p in want:
            data[p] = t.extractfile(m).read()
root = os.path.join(t262, "test262-ccaac100ff49d81e9ff47a75ff4c60e0bd3f262e")
missing = sorted(want - set(data))
mism = []
for p, b in data.items():
    q = os.path.join(root, p)
    if not os.path.isfile(q) or open(q, "rb").read() != b:
        mism.append(p)
R = {
    "NAMEREAD": re.compile(r"\.name\b|['\"]name['\"]"),
    "EVAL": re.compile(r"\beval\s*\("),
    "WITH": re.compile(r"\bwith\s*\("),
    "LOGIC": re.compile(r"&&=|\|\|=|\?\?="),
    "CLASSSTATIC": re.compile(r"class\s*(extends\b[^{]*)?\{[^}]*\bstatic\b", re.S),
}
out = {"tar_files_found": len(data), "wanted": len(want), "missing_in_tar": missing, "extract_mismatch": mism, "pops": {}}
hits = []
for s, files in pops.items():
    cnt = {k: 0 for k in R}
    cross = {}
    for p in files:
        txt = data[p].decode("utf-8", "replace")
        cls = [k for k, r in R.items() if r.search(txt)]
        for k in cls:
            cnt[k] += 1
        if "NAMEREAD" in cls:
            for k in ("EVAL", "WITH", "LOGIC", "CLASSSTATIC"):
                if k in cls:
                    cross[k] = cross.get(k, 0) + 1
                    hits.append("%s\t%s\tNAMEREAD+%s" % (s, p, k))
    out["pops"][s] = {"files": len(files), "counts": cnt, "nameread_cross": cross}
json.dump(out, sys.stdout, indent=1)
sys.stdout.write("\n")
with open(sys.argv[4], "w", encoding="utf-8") as w:
    w.write("".join(h + "\n" for h in hits))
