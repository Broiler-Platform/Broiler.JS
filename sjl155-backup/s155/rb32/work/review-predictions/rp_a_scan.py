"""RB-32 predictions reviewer: step a rows (a|<conf>|<id>|<variant> TAB outcome|type|message):
outcome counts per conformance and variant; P-accepted/K-not rows by variant and K outcome/message head;
the list of K-crashed ids. Usage: rp_a_scan.py <a/rows.tsv>"""
import collections
import sys

rows = {}
with open(sys.argv[1], encoding="utf-8") as f:
    for line in f:
        k, v = line.rstrip("\n").split("\t")[:2]
        _, conf, iid, var = k.split("|")
        rows[(conf, iid, var)] = v
out = collections.Counter()
for (conf, iid, var), v in rows.items():
    out[(conf, var, v.split("|")[0])] += 1
for k in sorted(out):
    print("OUTCOME\t%s\t%s\t%s\t%d" % (k[0], k[1], k[2], out[k]))
pk = collections.Counter()
crashed = []
for (conf, iid, var), v in rows.items():
    if conf != "K":
        continue
    p = rows.get(("P", iid, var))
    if p is None or p.split("|")[0] != "accepted":
        continue
    ko = v.split("|")[0]
    if ko == "accepted":
        continue
    parts = v.split("|")
    pk[(var, ko, parts[2][:60] if len(parts) > 2 else "")] += 1
    if ko != "refused":
        crashed.append(iid + "|" + var + "|" + ko)
for k, n in sorted(pk.items()):
    print("PACC_KNOT\t%s\t%s\t%s\t%d" % (k[0], k[1], k[2], n))
print("PACC_KNOT_TOTAL\t%d" % sum(pk.values()))
print("NONREFUSED\t" + " ".join(sorted(crashed)))
