# RB-28 (SJL-15.5 B-1 redo, commit 3f), addendum c4 writer: a text recount (regex, an upper bound; every hit is printed
# for reading) of the forms L9 and the widened A1 reach, over the gated populations' sources. Read only but for its
# own output file (open mode x). Run: env -C <rb28/work> python3 -I -B recount_reach_c4.py <s155> <out>
import os
import re
import sys

s155, out_path = sys.argv[1], sys.argv[2]
DEF = r"\(*\s*(?:async\b\s*)?(?:function\b|class\b|\([^()]*\)\s*=>|[A-Za-z_$][\w$]*\s*=>)"
PATTERNS = {
    # a logical assignment whose right side starts with a definition (any target)
    "LOGDEF": re.compile(r"(?:&&=|\|\|=|\?\?=)\s*" + DEF),
    # a plain assignment to `arguments` of a definition (the arguments route's write)
    "ARGSDEF": re.compile(r"\barguments\s*=(?!=)\s*" + DEF),
    # a static element keyed name, quoted or computed (any computed static key counted), or a static block's
    # defineProperty of this.name
    "STATICNAME_WIDE": re.compile(r"\bstatic\s+(?:async\s+|get\s+|set\s+|\*\s*)?(?:name\b|['\"]name['\"]|\[)"
                                  r"|defineProperty\(\s*this\s*,\s*['\"]name['\"]"),
    # the placeholder string itself, quoted
    "NATIVE_STR": re.compile(r"['\"]native['\"]"),
}


def read(p):
    with open(p, encoding="utf-8", errors="replace") as f:
        return f.read()


def pops():
    t262 = os.path.join(s155, "rb24/work/t262/test262-ccaac100ff49d81e9ff47a75ff4c60e0bd3f262e")
    for name in ("e-eval-neg", "e-annexb-neg", "e-class-neg"):
        lst = os.path.join(s155, "rb24/work/design/lists", name + "-files.txt")
        yield name, [os.path.join(t262, l.strip()) for l in read(lst).splitlines() if l.strip()]
    sd = os.path.join(s155, "b1/inputs/snippets-d-82")
    yield "snippets-d-82", [os.path.join(sd, f) for f in sorted(os.listdir(sd)) if f.endswith(".js")]
    yield "b1probes-86", [os.path.join(s155, "b1/inputs/b1probes-86/probes-b1.js")]
    yield "bundle", [os.path.join(s155, "rb24/work/review-model-soundness/bundle-program.js")]
    vd = os.path.join(s155, "rb24/work/design/vec")
    yield "vectors", [os.path.join(vd, f) for f in sorted(os.listdir(vd)) if f.endswith(".vectors")]


with open(out_path, "x", encoding="utf-8") as out:
    for pop, files in pops():
        counts = {k: 0 for k in PATTERNS}
        hits = []
        missing = 0
        for p in files:
            if not os.path.isfile(p):
                missing += 1
                continue
            text = read(p)
            for k, rx in PATTERNS.items():
                for m in rx.finditer(text):
                    counts[k] += 1
                    line = text.count("\n", 0, m.start()) + 1
                    src = text.splitlines()[line - 1].strip()[:160]
                    hits.append(f"  {k}\t{os.path.relpath(p, s155)}:{line}\t{src}")
        out.write(f"{pop}\tfiles {len(files)}\tmissing {missing}\t" + "\t".join(f"{k} {v}" for k, v in counts.items()) + "\n")
        for h in hits:
            out.write(h + "\n")
