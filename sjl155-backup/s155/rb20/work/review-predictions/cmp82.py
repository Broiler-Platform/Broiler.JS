import hashlib, sys, os
base = sys.argv[1]
c3d = os.path.join(base, 'b1/c3d-g/d')
ref = os.path.join(base, 'ref/d')
def rows(p):
    d = {}
    for line in open(p, encoding='utf-8'):
        f = line.rstrip('\n').split('\t')
        if f[0].startswith('d|snippet|'):
            d[f[0][10:]] = f[1]
    return d
r3d = rows(os.path.join(c3d, 'rows.tsv')); rref = rows(os.path.join(ref, 'rows.tsv'))
pred = os.path.join(base, 'rb20/work/design/predicted-outputs')
for line in open('node-d82.tsv', encoding='utf-8'):
    name, out = line.rstrip('\n').split('\t', 1)
    text = out.replace('\\n', '\n') + '\n# exit=0\n'
    h = 'sha256:' + hashlib.sha256(text.encode()).hexdigest()
    pf = os.path.join(pred, name + '.3e.out.txt')
    pm = ''
    if os.path.exists(pf):
        pm = 'pred=' + ('node' if open(pf, encoding='utf-8').read() == text else 'DIFF')
    tag = []
    tag.append('3d=node' if r3d.get(name) == h else '3d!=node')
    tag.append('ref=node' if rref.get(name) == h else 'ref!=node')
    tag.append('3d=ref' if r3d.get(name) == rref.get(name) else '3d!=ref')
    print(name, h[7:15], r3d.get(name, '-')[7:15], rref.get(name, '-')[7:15], ' '.join(tag), pm, sep='\t')
