# RB-28 (SJL-15.5 B-1 redo, commit 3f), addendum fixer: an operator-only text recount for addendum c5 (the texts lens
# nit on recount_reach_c4.py's DEF pattern). It counts every logical-assignment operator and every plain write to
# `arguments`, whatever the right side, over the same gated populations as recount_reach_c4.py, and prints every hit
# for reading. A form A1 or L9 reaches needs one of them (or an eval shadow's plain write, SHADOW_ASG, counted by
# scan3f), so these counts bound the forms with no right-side pattern to miss. Read only but for its own output file
# (open mode x). Run: env -C <rb28/work> python3 -I -B recount_reach_c5.py <s155> <out>
import os
import re
import sys

s155, out_path = sys.argv[1], sys.argv[2]
PATTERNS = {
    # any logical assignment operator, any target, any right side
    "LOGOP": re.compile(r"&&=|\|\|=|\?\?="),
    # any plain write to `arguments` (not ==, not ===), any right side
    "ARGSW": re.compile(r"\barguments\s*=(?!=)"),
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
            lines = text.splitlines()
            for k, rx in PATTERNS.items():
                for m in rx.finditer(text):
                    counts[k] += 1
                    line = text.count("\n", 0, m.start()) + 1
                    hits.append(f"  {k}\t{os.path.relpath(p, s155)}:{line}\t{lines[line - 1].strip()[:160]}")
        out.write(f"{pop}\tfiles {len(files)}\tmissing {missing}\t" + "\t".join(f"{k} {v}" for k, v in counts.items()) + "\n")
        for h in hits:
            out.write(h + "\n")
