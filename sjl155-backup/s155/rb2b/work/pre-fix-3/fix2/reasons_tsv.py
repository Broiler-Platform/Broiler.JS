# reasons_tsv.py (python3 -I), RB-2b fix round 2, 2026-12-11: condenses work/fix2/snippets-trace.txt (trace-reasons.js over
# the 38 snippets) into one cell per snippet for expected-rows.tsv's last column. Run from rb2b/.
import re
cur, out, order = None, {}, []
for l in open("work/fix2/snippets-trace.txt", encoding="utf-8"):
    m = re.match(r"## snippets-3a/(.+)\.js", l)
    if m:
        cur = m.group(1); order.append(cur); out[cur] = {"refs": [], "h2": "", "old": False}; continue
    if cur is None: continue
    m = re.match(r"\s+holders by clause 2 [^:]*: (.*)", l)
    if m: out[cur]["h2"] = m.group(1).strip(); continue
    m = re.match(r"\s+(ref|binding) (\S+)@\d+( \(eval text\))?: Reason (\w+); entries (.*); OLD (\w+); NEW (\w+)", l)
    if m:
        name, et, reason, entries, old, new = m.group(2), m.group(3), m.group(4), m.group(5), m.group(6), m.group(7)
        ents = ",".join("%s:%s" % (e.split("(")[0], re.search(r"new=(\w+)", e).group(1)) for e in entries.split(" | "))
        out[cur]["refs"].append("%s%s %s [%s]" % (name, " (eval text)" if et else "", reason, ents))
        if old == "THROWS": out[cur]["old"] = True
        assert new == "ok", (cur, l)
with open("work/fix2/snippet-reasons.tsv", "w", encoding="utf-8") as w:
    for n in order:
        o = out[n]
        refs = sorted(set(o["refs"]))
        cell = ("Dynamic: " + "; ".join(refs)) if refs else "no Dynamic answer"
        cell += "; holders: " + ("none" if o["h2"] in ("", "none") else "%d (59b walk)" % len(o["h2"].split(", ")))
        cell += "; pre-fix-2 derivation: " + ("would throw (K refusal)" if o["old"] else "no throw")
        w.write(n + "\t" + cell + "\n")
print(len(order))
