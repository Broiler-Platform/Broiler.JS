# RB-20 reader: per-line comparison of a multi-line snippet (node vs $REF vs 3d). Run: python3 -I -B cmp-lines.py node.tsv refdir 3ddir name...
import sys, os
node = {}
for l in open(sys.argv[1]):
    n, _, v = l.rstrip('\n').partition('\t')
    node[n] = v.split('\\n')
def lines(p):
    return [x for x in open(p, encoding='utf-8', errors='replace').read().split('\n') if ' => ' in x]
for n in sys.argv[4:]:
    N = [x for x in node[n] if ' => ' in x]
    R = lines(os.path.join(sys.argv[2], n + '.out.txt')); D = lines(os.path.join(sys.argv[3], n + '.out.txt'))
    def kv(L): return dict((x.split(' => ', 1)[0], x.split(' => ', 1)[1]) for x in L)
    kn, kr, kd = kv(N), kv(R), kv(D)
    for k in kn:
        if not (kn[k] == kr.get(k) == kd.get(k)):
            print(n + '\t' + k + '\tnode=' + kn[k] + '\tref=' + str(kr.get(k)) + '\t3d=' + str(kd.get(k)))
