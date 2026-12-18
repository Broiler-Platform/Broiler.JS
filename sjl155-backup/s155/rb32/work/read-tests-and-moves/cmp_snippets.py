"""RB-32 reader: compare node's snippet outputs (tsv: name, JSON stdout) with a step-d folder's
snippets/<name>.out.txt (the '# exit=' line dropped). Usage: cmp_snippets.py <node tsv> <step-d snippets dir> [<ref snippets dir>]"""
import json
import os
import sys

node = {}
with open(sys.argv[1], encoding="utf-8") as f:
    for line in f:
        name, js = line.rstrip("\n").split("\t", 1)
        node[name] = json.loads(js)


def read(d, name):
    p = os.path.join(d, name + ".out.txt")
    if not os.path.exists(p):
        return None
    with open(p, encoding="utf-8") as f:
        lines = [l.rstrip("\n") for l in f]
    return "\n".join(l for l in lines if not l.startswith("# exit="))


eq = ne = 0
for name in sorted(node):
    o = read(sys.argv[2], name)
    r = read(sys.argv[3], name) if len(sys.argv) > 3 else None
    if o == node[name]:
        eq += 1
        continue
    ne += 1
    print("DIFF\t%s\n  node: %s\n  o3g : %s%s" % (name, node[name].replace("\n", " / ")[:300], (o or "<none>").replace("\n", " / ")[:300],
          "" if r is None else "\n  ref : " + r.replace("\n", " / ")[:300]))
print("SUMMARY equal=%d differ=%d" % (eq, ne))
