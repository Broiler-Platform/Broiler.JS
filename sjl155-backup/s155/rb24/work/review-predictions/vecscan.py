# RB-24 predictions reviewer (paper only): a text superset scan of the vector scripts (each 'script:' line) for the
# forms 3f can move: a function, arrow or class definition together with eval, with, or a logical assignment, and a
# name read. Prints counts and the hits (id, classes) to the named output file.
import os, re, sys, json
vecdir, outp = sys.argv[1], sys.argv[2]
DEF = re.compile(r"\bfunction\b|=>|\bclass\b")
R = {"EVAL": re.compile(r"\beval\b"), "WITH": re.compile(r"\bwith\s*\("), "LOGIC": re.compile(r"&&=|\|\|=|\?\?=")}
NAME = re.compile(r"\bname\b")
hits, n = [], 0
for fn in sorted(os.listdir(vecdir)):
    if not fn.endswith(".vectors"):
        continue
    cur = None
    for line in open(os.path.join(vecdir, fn), encoding="utf-8"):
        if line.startswith("id: "):
            cur = line[4:].strip()
        elif line.startswith("script: "):
            n += 1
            s = line[8:]
            if not DEF.search(s):
                continue
            cls = [k for k, r in R.items() if r.search(s)]
            if cls:
                hits.append("%s\t%s\t%s\t%s" % (fn, cur, ",".join(cls), "NAME" if NAME.search(s) else "-"))
with open(outp, "w", encoding="utf-8") as w:
    w.write("".join(h + "\n" for h in hits))
print(json.dumps({"scripts": n, "def_and_eval_with_logic": len(hits), "with_name": sum(1 for h in hits if h.endswith("NAME"))}))
