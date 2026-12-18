"""Read-only scan of the e populations' test262 files straight from the pinned tar (no extraction).

Usage: python3 -I -B scan_e.py <tar.gz> <c3f-g dir> <out tsv>
Counts, per e population, the original files that hold shapes the 3g reading names: a with statement, a
direct-eval-shaped call, an optional eval call, a debugger statement, `arguments`, a class, a nested function
(more than one function/arrow), and a named function expression referencing itself (rough).
"""
import re
import sys
import tarfile

tar_path, g_dir, out_path = sys.argv[1], sys.argv[2], sys.argv[3]
pops = ["e-eval-neg", "e-annexb-neg", "e-class-neg"]
files = {}
for p in pops:
    with open(f"{g_dir}/{p}/rows.tsv", encoding="utf-8") as f:
        for line in f:
            key = line.split("\t", 1)[0]
            parts = key.split("|")
            if len(parts) == 3 and parts[2] == "original":
                files.setdefault(parts[1], set()).add(p)

shapes = {
    "with": re.compile(r"\bwith\s*\("),
    "eval_call": re.compile(r"(?<![.\w$])\(?\s*eval\s*\)?\s*\("),
    "eval_optional": re.compile(r"\beval\s*\?\.\s*\("),
    "debugger": re.compile(r"\bdebugger\b"),
    "arguments": re.compile(r"\barguments\b"),
    "class": re.compile(r"\bclass\b"),
    "nested_fn": None,
}
fn_re = re.compile(r"\bfunction\b|=>")
counts = {p: {k: 0 for k in list(shapes) + ["files"]} for p in pops}
rows = []
prefix = "test262-ccaac100ff49d81e9ff47a75ff4c60e0bd3f262e/"
with tarfile.open(tar_path, "r:gz") as tar:
    for member in tar:
        if not member.isfile() or not member.name.startswith(prefix):
            continue
        rel = member.name[len(prefix):]
        if rel not in files:
            continue
        text = tar.extractfile(member).read().decode("utf-8", "replace")
        body = text.split("---*/", 1)[-1]
        hit = []
        for k, rx in shapes.items():
            if k == "nested_fn":
                if len(fn_re.findall(body)) >= 2:
                    hit.append(k)
            elif rx.search(body):
                hit.append(k)
        for p in files[rel]:
            counts[p]["files"] += 1
            for k in hit:
                counts[p][k] += 1
        rows.append((rel, ",".join(sorted(files[rel])), ",".join(hit)))

with open(out_path, "w", encoding="utf-8") as out:
    out.write("population\t" + "\t".join(["files"] + list(shapes)) + "\n")
    for p in pops:
        out.write(p + "\t" + "\t".join(str(counts[p][k]) for k in ["files"] + list(shapes)) + "\n")
    for r in sorted(rows):
        out.write("#\t" + "\t".join(r) + "\n")
for p in pops:
    print(p, counts[p])
