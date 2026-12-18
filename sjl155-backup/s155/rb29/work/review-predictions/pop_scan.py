"""Review scan (RB-29 predictions lens): count the e-step populations straight from the pinned tar (no extraction),
and compare with the c3f-g rows' original-variant paths. Shapes counted per population over the original files:
optional eval call, debugger, with, direct-eval-shaped call, class, and the 3.6 shapes I1-I8 that a regex can see.
Usage: python3 -I -B pop_scan.py <tar.gz> <c3f-g dir>
"""
import re
import sys
import tarfile

tar_path, g_dir = sys.argv[1], sys.argv[2]
subsets = {
    "e-eval-neg": ["test/language/eval-code/"],
    "e-annexb-neg": ["test/annexB/"],
    "e-class-neg": ["test/language/statements/class/elements/", "test/language/expressions/class/elements/"],
}
rows = {}
for p in subsets:
    keys = set()
    variants = {}
    with open(f"{g_dir}/{p}/rows.tsv", encoding="utf-8") as f:
        for line in f:
            key = line.split("\t", 1)[0]
            parts = key.split("|")
            if len(parts) == 3:
                variants[parts[2]] = variants.get(parts[2], 0) + 1
                if parts[2] == "original":
                    keys.add(parts[1])
    rows[p] = (keys, variants)

shape = {
    "eval_optional": re.compile(r"\beval\s*\?\.\s*\("),
    "debugger": re.compile(r"\bdebugger\b"),
    "with": re.compile(r"\bwith\s*\("),
    "eval_call": re.compile(r"(?<![.\w$])\(?\s*eval\s*\)?\s*\("),
    "class": re.compile(r"\bclass\b"),
    "switch_let": re.compile(r"\bcase\b[^:]*:\s*(let|const|class)\b"),
    "var_pattern_default": re.compile(r"\bvar\s*[\[{][^;=]*="),
}
prefix = "test262-ccaac100ff49d81e9ff47a75ff4c60e0bd3f262e/"
tar_js = {p: set() for p in subsets}
flags = {p: {} for p in subsets}
hits = {p: {k: 0 for k in shape} for p in subsets}
with tarfile.open(tar_path, "r:gz") as tar:
    for member in tar:
        if not member.isfile() or not member.name.startswith(prefix):
            continue
        rel = member.name[len(prefix):]
        if not rel.endswith(".js") or "_FIXTURE" in rel:
            continue
        for p, dirs in subsets.items():
            if any(rel.startswith(d) for d in dirs):
                tar_js[p].add(rel)
                text = tar.extractfile(member).read().decode("utf-8", "replace")
                meta = text.split("---*/", 1)[0] if "---*/" in text else ""
                for fl in ("module", "raw", "async", "onlyStrict", "noStrict", "CanBlockIsFalse", "CanBlockIsTrue"):
                    if re.search(r"flags:.*\b" + fl + r"\b", meta):
                        flags[p][fl] = flags[p].get(fl, 0) + 1
                if "negative:" in meta:
                    flags[p]["negative"] = flags[p].get("negative", 0) + 1
                if rel in rows[p][0]:
                    body = text.split("---*/", 1)[-1]
                    for k, rx in shape.items():
                        if rx.search(body):
                            hits[p][k] += 1
for p in subsets:
    keys, variants = rows[p]
    print(p, "tar_js", len(tar_js[p]), "rows_original", len(keys), "variants", sorted(variants.items()),
          "rows_not_in_tar", len(keys - tar_js[p]), "tar_not_in_rows", len(tar_js[p] - keys))
    print("  flags", sorted(flags[p].items()))
    print("  shapes(original rows)", sorted(hits[p].items()))
