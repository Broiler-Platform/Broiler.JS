import sys
path, rows3d, rowsref = sys.argv[1:4]
def rows(p):
    d = {}
    for l in open(p, encoding='utf-8'):
        f = l.rstrip('\n').split('\t')
        d[f[0]] = f[1]
    return d
r3, rr = rows(rows3d), rows(rowsref)
n = 0
for i, line in enumerate(open(path, encoding='utf-8'), 1):
    if not line.strip() or line.startswith('#'): continue
    f = line.rstrip('\n').split('\t')
    assert len(f) == 5, (i, len(f))
    st, key, pa, na, ref = f
    assert st == 'd' and key.startswith('d|'), i
    assert pa != na and ref.strip()
    n += 1
    print(i, key, 'prev==3d' if r3.get(key) == pa else 'PREV!=3d', 'now==REF' if rr.get(key) == na else 'now!=REF', 'REF==3d' if rr.get(key) == r3.get(key) else 'REF!=3d')
print('rows', n)
