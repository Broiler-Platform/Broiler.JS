# RB-14 reader scratch: compare node v22's answer for each step-d snippet with its output at a step-d folder.
import sys, os, re
node = {l.split('\t', 1)[0]: l.rstrip('\n').split('\t', 1)[1] for l in open(sys.argv[1])}
lines = [l.rstrip('\n').split('\t') for l in open(sys.argv[4])]
h = lines[0]
reach = {f[0][:-3]: ' '.join(h[i] + ':' + f[i] for i in range(2, len(f)) if f[i] != '0/0') for f in lines[1:]}
def out(d, n):
    p = os.path.join(d, n + '.out.txt')
    if not os.path.exists(p):
        return None
    t = open(p, encoding='utf-8', errors='replace').read()
    t = re.sub(r'\n?# exit=\d+\n?$', '', t)
    return t.rstrip('\n').replace('\n', '\\n')
same = diff = 0
for n in sorted(node):
    a = out(sys.argv[2], n); r = out(sys.argv[3], n)
    eq = a == node[n]
    same += eq; diff += not eq
    if not eq or reach.get(n):
        print('\t'.join([n, '3b=node' if eq else '3b!=node', 'ref=3b' if r == a else 'ref!=3b', reach.get(n, '-'), 'node=' + node[n][:120], '3b=' + (a or '')[:120]]))
print('SUMMARY same', same, 'differ', diff)
