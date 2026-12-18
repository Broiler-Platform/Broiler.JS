"""RB-24 reader (tests-and-moves): which step-e test262 rows exercise function names.

Reads the pinned test262 tar by streaming (nothing extracted) and the step-e rows of $REF and of 3e.
Usage: python3 -I -B name_tests.py <tar> <ref root> <c3e-g root> <out tsv>
"""
import re
import sys
import tarfile

tar_path, ref_root, c3e_root, out_path = sys.argv[1:5]
steps = ["e-eval-neg", "e-annexb-neg", "e-class-neg"]

def rows(root, step):
    d = {}
    with open(f"{root}/{step}/rows.tsv", encoding="utf-8") as fh:
        for line in fh:
            f = line.rstrip("\n").split("\t")
            key = f[0]
            _, path, variant = key.split("|")
            d[(path, variant)] = (f[1], f[2] if len(f) > 2 else "")
    return d

ref = {s: rows(ref_root, s) for s in steps}
c3e = {s: rows(c3e_root, s) for s in steps}
paths = {}
for s in steps:
    for (p, v) in ref[s]:
        paths.setdefault(p, s)

# name-sensitive markers in a test body
pats = {
    "verifyProperty-name": re.compile(r"verifyProperty\([^,]+,\s*['\"]name['\"]"),
    "dot-name-assert": re.compile(r"\.name\s*,\s*['\"]"),
    "dot-name": re.compile(r"\.name\b"),
    "fn-name-file": None,
}

found = {}
with tarfile.open(tar_path, "r:gz") as tf:
    for m in tf:
        if not m.isfile():
            continue
        name = m.name
        i = name.find("test/")
        if i < 0:
            continue
        rel = name[i:]
        if rel not in paths:
            continue
        body = tf.extractfile(m).read().decode("utf-8", "replace")
        tags = []
        if "fn-name" in rel:
            tags.append("fn-name-file")
        for k, rx in pats.items():
            if rx is not None and rx.search(body):
                tags.append(k)
        if tags:
            flags = re.search(r"flags:\s*\[([^\]]*)\]", body)
            found[rel] = (",".join(tags), flags.group(1).strip() if flags else "")

with open(out_path, "w", encoding="utf-8") as out:
    for rel in sorted(found):
        s = paths[rel]
        for v in ("original", "terser"):
            r = ref[s].get((rel, v))
            c = c3e[s].get((rel, v))
            if r is None and c is None:
                continue
            out.write("\t".join([s, rel, v, found[rel][0], found[rel][1],
                                 r[0] if r else "-", c[0] if c else "-",
                                 (r[1] if r else "")[:160]]) + "\n")
print("tests matched", len(found), "of", len(paths))
