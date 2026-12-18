"""RB-32 reader: step a rows: list the (id, variant) where P and K differ in outcome (P accepted, K refused or
crashed), with K's type and message, counted by message head. Usage: a_pk.py <a/rows.tsv>"""
import collections
import sys

rows = {}
with open(sys.argv[1], encoding="utf-8") as f:
    for line in f:
        k, v = line.rstrip("\n").split("\t")[:2]
        _, conf, iid, var = k.split("|")
        rows[(conf, iid, var)] = v
c = collections.Counter()
ex = {}
for (conf, iid, var), v in rows.items():
    if conf != "K":
        continue
    p = rows.get(("P", iid, var))
    if p is None:
        continue
    po = p.split("|")[0]
    ko = v.split("|")[0]
    if po == "accepted" and ko != "accepted":
        parts = v.split("|")
        head = ko + "|" + parts[1].split(".")[-1] + "|" + parts[2][:70]
        c[head] += 1
        ex.setdefault(head, iid + "|" + var)
for h, n in c.most_common():
    print("%5d  %s   e.g. %s" % (n, h, ex[h]))
print("TOTAL", sum(c.values()))
