import sys
c3d, ref, node, rows3d = sys.argv[1:5]
def tsv(p):
    return {l.split('\t')[0][len('d|probe|'):]: l.rstrip('\n').split('\t')[1] for l in open(p, encoding='utf-8') if l.strip()}
a, r = tsv(c3d), tsv(ref)
r3 = {}
for l in open(rows3d, encoding='utf-8'):
    f = l.rstrip('\n').split('\t')
    if f[0].startswith('d|probe|V0'):
        r3[f[0][len('d|probe|'):]] = f[1]
n = {}
for l in open(node, encoding='utf-8'):
    if ' => ' in l:
        k, v = l.rstrip('\n').split(' => ', 1)
        n[k] = v
for k in sorted(a):
    print(k, 'c3d-V==rows3d' if r3.get(k) == a[k] else 'c3d-V!=rows3d', '3d=ref' if a[k] == r.get(k) else '3d!=ref', 'node=' + repr(n.get(k)), '3d=' + repr(a[k]))
