# RB-17 reader: which admitted step-d moves are not yet taken at c3c-g (their answer still the reference's).
import sys, fnmatch
admit, ref, cur = sys.argv[1:4]
def load(p):
    d = {}
    for l in open(p, encoding='utf-8'):
        k, _, v = l.rstrip('\n').partition('\t')
        d[k] = v.split('\t')[0]
    return d
R = load(ref); C = load(cur)
for n, l in enumerate(open(admit, encoding='utf-8'), 1):
    if l.startswith('#'): continue
    f = l.rstrip('\n').split('\t')
    if f[0] != 'd': continue
    key, ra, aa, src = f[1], f[2], f[3], f[4]
    keys = [k for k in R if fnmatch.fnmatchcase(k, key)] if '*' in key else [key]
    for k in keys:
        r, c = R.get(k), C.get(k)
        state = 'taken' if c == aa or (aa.startswith('glob:') and fnmatch.fnmatchcase(c or '', aa[5:])) else ('untaken' if c == r else 'other')
        print(f'L{n}\t{state}\t{k}\tref={r}\tc3c={c}\tadmit={aa}\t{src[:90]}')
