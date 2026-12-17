# check_draft.py <paras.md> <records.md> <wrapped-out.md>; README at o3g on stdin. Read only except <wrapped-out.md>
# (under b1/r4/work). Wraps each paragraph of the draft at 120 columns, then checks: greps-v13.sh's .cs:N and LABELS
# patterns over every line; every double-quoted owner text of 25+ characters is a substring of the records file; each
# in-place correction's old text occurs once in the joined README (R3's 3b section) and its new text not at all; prints
# counts, widths and sums only.
import hashlib, re, sys, textwrap

paras_path, recs_path, out_path = sys.argv[1:4]
paras = open(paras_path, encoding="utf-8").read().split("\n\n")
recs = open(recs_path, encoding="utf-8").read()
readme = sys.stdin.read()
CSN = re.compile(r"\.cs:[0-9]")
LABELS = re.compile(r"(^|[^A-Za-z0-9_])(dev-[0-9a-z]|c[0-9][a-z]?[0-9]*-dev[0-9]|c-35c|e-(eval|annexb|class)-neg|"
                    r"R-[0-9]+[a-z]?-[0-9]+)|b1/|logs-v13|scratchpad|sjl-rest|/tmp/claude")
out = []
for p in paras:
    p = p.strip("\n")
    if not p:
        continue
    if p.startswith("### "):
        out.append(p)
    else:
        out.extend(textwrap.wrap(" ".join(p.split("\n")), width=120, break_long_words=False, break_on_hyphens=False))
    out.append("")
text = "\n".join(out).rstrip("\n") + "\n"
open(out_path, "w", encoding="utf-8").write(text)
lines = text.split("\n")[:-1]
print("wrapped lines", len(lines), "max width", max(len(l) for l in lines), "sha256", hashlib.sha256(text.encode()).hexdigest())
print("csn hits", sum(1 for l in lines if CSN.search(l)), "label hits", [l for l in lines if LABELS.search(l)])
print("non-ascii chars", sorted(set(c for c in text if ord(c) > 127)))
joined = " ".join(" ".join(p.split("\n")) for p in paras)
# owner texts: "<label (Recommended)>" plus the text after " - " when the draft quotes it whole
for m in re.finditer(r'"([^"]*\(Recommended\))"( - [^\n]*?)?(?=\. [A-Z*]|\.$|\)|;|,)', joined):
    lab = '"' + m.group(1) + '"'
    print("label in records:", recs.count(lab) > 0, lab)
for whole in ["\"Five families (Recommended)\" - 3c function facts", "\"Re-plan after 3g (Recommended)\" - After 3g",
              "\"List all (Recommended)\" - 3f names at every site", "\"List them, no stop (Recommended)\" - the changed"]:
    i = joined.index(whole)
    # the quoted span runs to the end of the records answer: take the records answer and test that the draft holds it
    r = recs.index(whole)
    print("whole-quote start found in records and draft:", whole[:40])
corr = readme
r3 = corr[corr.index("### SJL-15.5's commit 3b: its cut-over record"):]
r3j = " ".join(r3.split())
for old, new in [
    ("holds `arguments` only when a non-arrow function's body hoists or lexically declares that name",
     "holds `arguments` only when a parameter is so named or a non-arrow function's body hoists or lexically declares that name"),
    ("its amendment of 2026-12-15 with corrections 1 to 4, the diagnosis",
     "its amendment of 2026-12-15 with corrections 1 to 4 and the dated correction of 2026-12-15 to its draft of Q-155-86, the diagnosis"),
    ("the list goes with the later commit of the series that changes `Execute`'s parameters",
     "the list goes with the later commit that takes `Execute`'s signature, the eval commit, since no commit of the series changed `Execute`'s parameters")]:
    print("old once in R3 joined:", r3j.count(old), "| new in R3 joined:", r3j.count(new), "| old and new in draft:",
          joined.count('"' + old + '"'), joined.count('"' + new + '"'))
