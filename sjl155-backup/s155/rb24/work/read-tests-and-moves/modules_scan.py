"""RB-24 reader: step-e tests with the module flag or an `export default`, and step-e tests whose body has an
anonymous class with a static computed member or a parenthesised destructuring target (K7's forms).
Usage: modules_scan.py <tar> <ref root>"""
import re, sys, tarfile
tar_path, ref_root = sys.argv[1:3]
paths = {}
for s in ("e-eval-neg", "e-annexb-neg", "e-class-neg"):
    for line in open(f"{ref_root}/{s}/rows.tsv", encoding="utf-8"):
        k = line.split("\t")[0].split("|")
        paths.setdefault(k[1], s)
k7a = re.compile(r"(=|\(|,|return)\s*class\s*(extends\s+[\w.]+\s*)?\{[^{}]*static\s*\[")
k7b = re.compile(r"[\[,{:]\s*\(\s*[A-Za-z_$][\w$]*\s*\)\s*=\s*(function|class|async|\(|[A-Za-z_$][\w$]*\s*=>)")
with tarfile.open(tar_path, "r:gz") as tf:
    for m in tf:
        if not m.isfile():
            continue
        i = m.name.find("test/")
        rel = m.name[i:] if i >= 0 else ""
        if rel not in paths:
            continue
        b = tf.extractfile(m).read().decode("utf-8", "replace")
        fl = re.search(r"flags:\s*\[([^\]]*)\]", b)
        tags = []
        if fl and "module" in fl.group(1):
            tags.append("module")
        if "export default" in b:
            tags.append("export-default")
        if k7a.search(b):
            tags.append("anon-class-static-computed")
        if k7b.search(b):
            tags.append("paren-target-default")
        if tags:
            print(paths[rel], rel, ",".join(tags), sep="\t")
