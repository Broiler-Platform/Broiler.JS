# RB-28 (SJL-15.5 B-1 redo, commit 3f), review fixer: a word recount for addendum c6 (155a). It counts every
# occurrence of the word native (as a binding name, a property name, a string or in a comment) over the same gated
# populations as recount_reach_c5.py, and prints every hit for reading. The name native is the one source name that
# the runtime's placeholder test answers true for whatever the pending flag, so a value that 3f names native stays a
# placeholder (c6 J.1): a form that moves needs a binding named native. Read only but for its own output file (open
# mode x). Run: env -C <rb28/work> python3 -I -B recount_reach_c6.py <s155> <out>
import os
import re
import sys

s155, out_path = sys.argv[1], sys.argv[2]
PATTERNS = {
    # the word native anywhere: a binding, a property, a string, a comment
    "NATIVE_WORD": re.compile(r"\bnative\b"),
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
    sn = os.path.join(s155, "rb24/snippets-3f")
    yield "drafts-3f", [os.path.join(sn, f) for f in sorted(os.listdir(sn)) if f.endswith(".js")]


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
            lines = text.splitlines()
            for k, rx in PATTERNS.items():
                for m in rx.finditer(text):
                    counts[k] += 1
                    line = text.count("\n", 0, m.start()) + 1
                    hits.append(f"  {k}\t{os.path.relpath(p, s155)}:{line}\t{lines[line - 1].strip()[:160]}")
        out.write(f"{pop}\tfiles {len(files)}\tmissing {missing}\t" + "\t".join(f"{k} {v}" for k, v in counts.items()) + "\n")
        for h in hits:
            out.write(h + "\n")
