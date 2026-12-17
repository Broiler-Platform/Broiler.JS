# Owner answers' quotable segments, read only: each from the opening quote mark of its chosen label to the end of its
# text (the next answer's "<n>a Q-155-" marker, a "; NEXT_Q"/". NEXT_Q" tail, or the line end). For each: the greps
# LABELS hits (greps-v13.sh's regex), the quoted label alone, and sums.
import re, sys, hashlib
recs = open(sys.argv[1], encoding="utf-8").read().split("\n")
LABELS = re.compile(r'(^|[^A-Za-z0-9_])(dev-[0-9a-z]|c[0-9][a-z]?[0-9]*-dev[0-9]|c-35c|e-(eval|annexb|class)-neg|R-[0-9]+[a-z]?-[0-9]+)|b1/|logs-v13|scratchpad|sjl-rest|/tmp/claude')
want = {1119: ["131a"], 1120: ["132a"], 1121: ["133a"], 1125: ["134a"], 1126: ["135a"], 1131: ["136a"],
        1137: ["137a"], 1138: ["138a"], 1139: ["139a"], 1150: ["140a", "141a", "142a", "143a", "144a"],
        1154: ["145a", "146a"], 1158: ["147a"], 1164: ["148a", "149a", "150a"], 1168: ["151a", "152a"],
        1172: ["153a"], 1176: ["154a", "155a"], 1182: ["156a", "157a", "158a", "159a"]}
for ln, ids in want.items():
    line = recs[ln - 1]
    starts = []
    if len(ids) == 1:
        starts.append(line.index(ids[0]))
    else:
        for a in ids:
            m = re.search(r'(?:^|[ (:])' + a + r' Q-155-[0-9]+( r2)? \(', line)
            assert m, (ln, a)
            starts.append(m.start())
    starts.append(len(line))
    for i, a in enumerate(ids):
        seg = line[starts[i]:starts[i + 1]]
        txt = seg[seg.index('"'):]
        for tail in (" NEXT_Q", " Recorded as a session reading"):
            pass
        m = re.search(r'\s+NEXT_Q', txt)
        if m:
            txt = txt[:m.start()]
        txt = txt.rstrip()
        assert line.count(txt) == 1, (ln, a)
        lab = re.match(r'"[^"]*"', txt).group(0)
        hits = sorted(set(m.group(0).strip(" (") for m in LABELS.finditer(txt)))
        h = hashlib.sha256(txt.encode()).hexdigest()[:8]
        print(f"L{ln}\t{a}\t{len(txt)}\t{h}\tlabel={lab}\tgreps-hits={hits if hits else 'none'}")
