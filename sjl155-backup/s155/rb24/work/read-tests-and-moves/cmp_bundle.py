"""RB-24 reader: node's probe-bundle lines against a step-d rows.tsv's probe rows. Usage: cmp_bundle.py <node.txt> <rows.tsv>"""
import sys
node = {}
for line in open(sys.argv[1], encoding="utf-8"):
    k, _, v = line.rstrip("\n").partition(" => ")
    node[k] = v
same = diff = 0
for line in open(sys.argv[2], encoding="utf-8"):
    f = line.rstrip("\n").split("\t")
    if not f[0].startswith("d|probe|"):
        continue
    k = f[0][len("d|probe|"):]
    if node.get(k) == f[1]:
        same += 1
    else:
        diff += 1
        print("DIFF", k, "o3e=" + f[1][:90], "node=" + str(node.get(k))[:90], sep="\t")
print("same", same, "diff", diff)
