# RB-2a fixer: apply exact old->new replacements (each old must occur exactly once). python3 -I ed.py <file> <pairs.py>
import sys
p, pairs = sys.argv[1], sys.argv[2]
ns = {}
exec(open(pairs, encoding='utf-8').read(), ns)
s = open(p, encoding='utf-8').read()
for i, (o, n) in enumerate(ns['E']):
    c = s.count(o)
    if c != 1:
        sys.exit('edit %d: %d occurrences of %r' % (i, c, o[:80]))
    s = s.replace(o, n)
open(p, 'w', encoding='utf-8').write(s)
print('applied', len(ns['E']))
