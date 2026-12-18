# reasons_tsv3.py (python3 -I), RB-2b fix round 3, 2026-12-11: condenses work/fix3/snippets-trace3.txt (trace3.js over the
# 51 snippets) into one cell per snippet for expected-rows.tsv's last column: fix round 2's cell, then the entry mixes and
# holder facts fix round 3 routes (design-3a.md 3.3, 3.5) and the holders the pre-fix-3 clause-2 text would have added.
# Run from rb2b/.
import re
cur, out, order = None, {}, []
for l in open("work/fix3/snippets-trace3.txt", encoding="utf-8"):
    m = re.match(r"## snippets-3a/(.+)\.js", l)
    if m:
        cur = m.group(1); order.append(cur); out[cur] = {"refs": [], "h2": "", "old": False, "flags": set(), "hf": "", "oldtext": ""}; continue
    if cur is None: continue
    m = re.match(r"\s+holders by clause 2 \(59b[^:]*: (.*)", l)
    if m: out[cur]["h2"] = m.group(1).strip(); continue
    m = re.match(r"\s+holders by clause 2 as the pre-fix-3 text wrote it [^:]*\): (.*)", l)
    if m: out[cur]["oldtext"] = m.group(1).strip(); continue
    m = re.match(r"\s+holder facts: (.*)", l)
    if m: out[cur]["hf"] = m.group(1).strip(); continue
    m = re.match(r"\s+(ref|binding) (\S+)@\d+( \(eval text\))?: Reason (\w+); entries (.*?); OLD (\w+); NEW (\w+)(?:; FLAGS (\S+))?", l)
    if m:
        name, et, reason, entries, old, new, fl = m.group(2), m.group(3), m.group(4), m.group(5), m.group(6), m.group(7), m.group(8)
        ents = ",".join("%s:%s" % (e.split("(")[0], re.search(r"new=(\w+)", e).group(1)) for e in entries.split(" | "))
        out[cur]["refs"].append("%s%s %s [%s]" % (name, " (eval text)" if et else "", reason, ents))
        if old == "THROWS": out[cur]["old"] = True
        if fl: out[cur]["flags"].update(fl.split(","))
        assert new == "ok", (cur, l)
with open("work/fix3/snippet-reasons3.tsv", "w", encoding="utf-8") as w:
    for n in order:
        o = out[n]
        refs = sorted(set(o["refs"]))
        cell = ("Dynamic: " + "; ".join(refs)) if refs else "no Dynamic answer"
        cell += "; holders: " + ("none" if o["h2"] in ("", "none") else "%d (59b walk)" % len(o["h2"].split(", ")))
        cell += "; pre-fix-2 derivation: " + ("would throw (K refusal)" if o["old"] else "no throw")
        if o["flags"]: cell += "; entry mixes (fix round 3): " + ",".join(sorted(o["flags"]))
        if o["hf"] not in ("", "none"): cell += "; holder facts: " + ",".join(sorted(set(h.split(":")[0] for h in o["hf"].split(", "))))
        extra = [h for h in o["oldtext"].split(", ") if h and h != "none" and h not in o["h2"].split(", ")]
        if extra: cell += "; pre-fix-3 clause-2 text: %d holder(s) more (existing declaration)" % len(extra)
        w.write(n + "\t" + cell + "\n")
print(len(order))
