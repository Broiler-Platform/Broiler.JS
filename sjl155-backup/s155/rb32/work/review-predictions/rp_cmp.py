"""RB-32 predictions reviewer: compare node outputs (tsv name, JSON stdout) with step-d snippet outputs of
3g (b1/c3g-g/d/snippets) and of the reference ($REF/d/snippets), '# exit=' lines dropped.
Usage: rp_cmp.py <node tsv> <3g snippets dir> <ref snippets dir>"""
import json
import os
import sys


def read(d, name):
    p = os.path.join(d, name + ".out.txt")
    if not os.path.exists(p):
        return None
    with open(p, encoding="utf-8") as f:
        return "\n".join(l.rstrip("\n") for l in f if not l.startswith("# exit="))


node = {}
with open(sys.argv[1], encoding="utf-8") as f:
    for line in f:
        n, js = line.rstrip("\n").split("\t", 1)
        node[n] = json.loads(js)
eq = ne = ge = gne = 0
for n in sorted(node):
    g = read(sys.argv[2], n)
    r = read(sys.argv[3], n)
    same_node = g == node[n]
    same_ref = g == r
    eq += same_node
    ne += not same_node
    ge += same_ref
    gne += not same_ref
    print("%s\tnode=%s\tref=%s" % (n, "EQ" if same_node else "NE", "EQ" if same_ref else ("NE" if r is not None else "MISSING")))
print("SUMMARY n=%d node_eq=%d node_ne=%d ref_eq=%d ref_ne=%d" % (len(node), eq, ne, ge, gne))
