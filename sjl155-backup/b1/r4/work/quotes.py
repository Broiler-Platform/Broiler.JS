# Prints each owner answer's quotable segment (from the opening quote mark of the chosen label to the end of
# that answer's text) from the records file, read only; prints line number, answer id, length, sha256-8, text.
import re, sys, hashlib
recs = open(sys.argv[1], encoding="utf-8").read().split("\n")
want = {1119: ["131a"], 1120: ["132a"], 1121: ["133a"], 1125: ["134a"], 1126: ["135a"], 1131: ["136a"],
        1137: ["137a"], 1138: ["138a"], 1139: ["139a"], 1150: ["140a", "141a", "142a", "143a", "144a"],
        1154: ["145a", "146a"], 1158: ["147a"], 1164: ["148a", "149a", "150a"], 1168: ["151a", "152a"],
        1172: ["153a"], 1176: ["154a", "155a"], 1182: ["156a", "157a", "158a", "159a"]}
for ln, ids in want.items():
    line = recs[ln - 1]
    starts = []
    for a in ids:
        m = re.search(r'(?:^|[ (])' + a + r' ', line)
        assert m, (ln, a)
        starts.append(m.start())
    starts.append(len(line))
    for i, a in enumerate(ids):
        seg = line[starts[i]:starts[i + 1]]
        q = seg.index('"')
        txt = seg[q:]
        if i + 1 < len(ids):
            txt = txt.rstrip()
        # a segment followed by another answer on the same line ends before that answer's number
        assert line.count(txt) == 1, (ln, a)
        h = hashlib.sha256(txt.encode()).hexdigest()[:8]
        print(f"L{ln}\t{a}\t{len(txt)}\t{h}\t{txt}")
