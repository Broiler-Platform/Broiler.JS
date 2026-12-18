"""RB-32 reader (tests-and-moves): scan the three step-e populations in the pinned test262 tar, read in memory
(nothing extracted), for expression shapes (approximate regexes over the file text, frontmatter included; a
file counts once per shape). Usage: scan_e_expr.py <tar.gz>"""
import collections
import re
import sys
import tarfile

POPS = {
    "e-eval-neg": ["test/language/eval-code/"],
    "e-annexb-neg": ["test/annexB/"],
    "e-class-neg": ["test/language/statements/class/elements/", "test/language/expressions/class/elements/"],
}
SHAPES = {
    "optional-chain ?.": re.compile(r"\?\.(?!\d)"),
    "nullish ??": re.compile(r"\?\?(?!=)"),
    "logical-assign &&= ||= ??=": re.compile(r"(&&=|\|\|=|\?\?=)"),
    "exponent **": re.compile(r"\*\*(?!=)"),
    "template `": re.compile(r"`"),
    "tagged template": re.compile(r"[\w\)\]]`"),
    "spread ...": re.compile(r"\.\.\.[\w\[\{(]"),
    "typeof": re.compile(r"\btypeof\b"),
    "delete": re.compile(r"\bdelete\b"),
    "void": re.compile(r"\bvoid\b"),
    "new.target": re.compile(r"\bnew\.target\b"),
    "import.meta": re.compile(r"\bimport\.meta\b"),
    "super property": re.compile(r"\bsuper\s*[\.\[]"),
    "super call": re.compile(r"\bsuper\s*\("),
    "yield*": re.compile(r"\byield\s*\*"),
    "await": re.compile(r"\bawait\b"),
    "private in": re.compile(r"#\w+\s+in\b"),
    "update ++/--": re.compile(r"(\+\+|--)(?!>)"),
    "compound assign": re.compile(r"(?<![=!<>])([+\-*/%&|^]|<<|>>>?|\*\*)=(?!=)"),
    "direct eval call": re.compile(r"(?<![\w.])eval\s*\("),
    "bigint literal": re.compile(r"\b\d+n\b"),
    "regex literal": re.compile(r"[=(,:]\s*/[^/*\s][^/\n]*/[dgimsuyv]*"),
    "class expression": re.compile(r"(=|\()\s*class\b"),
    "arrow =>": re.compile(r"=>"),
    "conditional ?:": re.compile(r"\?[^.?\n]*:"),
}

counts = {p: collections.Counter() for p in POPS}
files = collections.Counter()
neg = collections.Counter()
with tarfile.open(sys.argv[1], "r:gz") as tf:
    for m in tf:
        if not m.isfile() or not m.name.endswith(".js") or "_FIXTURE" in m.name:
            continue
        name = m.name.split("/", 1)[1] if not m.name.startswith("test/") else m.name
        for pop, prefixes in POPS.items():
            if any(name.startswith(p) or ("/" + p) in m.name for p in prefixes):
                text = tf.extractfile(m).read().decode("utf-8", "replace")
                files[pop] += 1
                if "negative:" in text:
                    neg[pop] += 1
                for s, rx in SHAPES.items():
                    if rx.search(text):
                        counts[pop][s] += 1
for pop in POPS:
    print("%s files=%d negative=%d" % (pop, files[pop], neg[pop]))
    for s in SHAPES:
        print("  %-28s %d" % (s, counts[pop][s]))
