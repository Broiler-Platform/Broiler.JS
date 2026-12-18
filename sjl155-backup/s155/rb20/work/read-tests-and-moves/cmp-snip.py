# RB-20 reader: compare node's snippet answers with $REF's and 3d's step-d snippet outputs (print lines only; an
# uncaught error is reduced to "UNCAUGHT <Name>"). Run: python3 -I -B cmp-snip.py node.tsv refdir 3ddir
import sys, os, re
node = {}
for l in open(sys.argv[1]):
    n, _, v = l.rstrip('\n').partition('\t')
    node[n] = v.split('\\n')
def norm(lines):
    out = []
    for x in lines:
        if x.startswith('# exit='): continue
        m = re.match(r'^(?:Uncaught |UNCAUGHT )(\w+)', x)
        if m: out.append('UNCAUGHT ' + m.group(1)); break
        if x.startswith('    at ') or x.startswith('at ') or x == '': continue
        out.append(x)
    return out
def rd(d, n):
    p = os.path.join(d, n + '.out.txt')
    return norm(open(p, encoding='utf-8', errors='replace').read().split('\n')) if os.path.exists(p) else None
for n in sorted(node):
    N = norm(node[n]); R = rd(sys.argv[2], n); D = rd(sys.argv[3], n)
    if N == R == D: print('SAME3\t' + n); continue
    print('DIFF\t' + n + '\tnode=' + ' / '.join(N) + '\n\tref=' + ' / '.join(R or ['-']) + '\n\t3d=' + ' / '.join(D or ['-']) + '\n\t' + ('R==D' if R == D else 'R!=D') + ' ' + ('N==D' if N == D else 'N!=D') + ' ' + ('N==R' if N == R else 'N!=R'))
