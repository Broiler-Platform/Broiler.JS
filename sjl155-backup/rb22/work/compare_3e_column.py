# RB-22 addendum writer (part A, paper only; read only over the run folders): the 29-row 3e column restated under 145a
# compared with c3e-diag-2's out files, row by row, by the sha256 of the out file each restated answer implies.
# Restated column = design-3e's expected.tsv (rb20/snippets-3e/expected.tsv c058dc61, the predicted 3e answer under the
# recommended answers) with the two values 145a restates: 3e-08 'function|fe:object|function' (its second field object,
# the edition's answer) and 3e-09 '1,2|number,3' (number, a non-node row at 3d and 3e). An out file is two lines,
# '<name> => <value>' and '# exit=0' (diag-1-reading.md L11, diag-2-reading.md L9).
# Columns: row (expected.tsv line), name, class, node (node-answers-r2.tsv line: value), design inferred o3d
# (expected-rows.tsv column 5), diag-1 observed (o3d), design 3e (expected.tsv), restated 3e (145a), diag-2 observed
# (o3e), implied out sum, diag-2 hashes.txt line and listed sum, actual diag-2 out sum, equal (implied = listed = actual),
# diag-1 out sum.  Writes nothing but stdout.
# Run: python3 -I -B compare_3e_column.py <s155 path>   (cwd s155/rb22/work)
import hashlib, os, sys

S155 = sys.argv[1]
RB20 = os.path.join(S155, 'rb20')
EXP = os.path.join(RB20, 'snippets-3e/expected.tsv')
ROWS = os.path.join(RB20, 'snippets-3e/expected-rows.tsv')
NODE = os.path.join(RB20, 'work/design/node-answers-r2.tsv')
D1 = os.path.join(S155, 'b1/c3e/diag-1')
D2 = os.path.join(S155, 'b1/c3e/diag-2')
RESTATE = {'3e-08-nonsimple-arrow-eval-named': 'function|fe:object|function', '3e-09-param-eval-vs-body': '1,2|number,3'}


def sha(b):
    return hashlib.sha256(b).hexdigest()


def lines(p):
    with open(p, encoding='utf-8') as f:
        return f.read().split('\n')


def hashes(d):
    out = {}
    for i, l in enumerate(lines(os.path.join(d, 'hashes.txt')), 1):
        if l.startswith('#') or len(l) < 67:
            continue
        s, p = l[:64], l[66:]
        if p.startswith('./snippets/') and p.endswith('.out.txt'):
            out[p[len('./snippets/'):-len('.out.txt')]] = (i, s)
    return out


def observed(d, name):
    b = open(os.path.join(d, 'snippets', name + '.out.txt'), 'rb').read()
    first = b.decode('utf-8').split('\n')[0]
    return first.split(' => ', 1)[1], sha(b)


node = {}
for i, l in enumerate(lines(NODE), 1):
    if l:
        n, v = l.split('\t')
        node[n] = (i, v.split(' => ', 1)[1])
inferred = {}
for i, l in enumerate(lines(ROWS), 1):
    if l and not l.startswith('name\t'):
        f = l.split('\t')
        inferred[f[0]] = (i, f[4])
h1, h2 = hashes(D1), hashes(D2)
print('\t'.join(['exp line', 'name', 'class', 'node (line: value)', 'design inferred o3d (rows line: value)', 'diag-1 o3d',
                 'design 3e (expected.tsv)', 'restated 3e (145a)', 'diag-2 o3e', 'implied out sum',
                 'diag-2 hashes line: listed sum', 'diag-2 out sum', 'equal', 'diag-1 out sum (hashes line)']))
eq = rows = 0
for i, l in enumerate(lines(EXP), 1):
    if not l or l.startswith('#'):
        continue
    name, cls, design = l.split('\t')
    restated = RESTATE.get(name, design)
    implied = sha((name + ' => ' + restated + '\n# exit=0\n').encode('utf-8'))
    v1, s1 = observed(D1, name)
    v2, s2 = observed(D2, name)
    hl, hs = h2[name]
    ok = implied == hs == s2
    rows += 1
    eq += ok
    print('\t'.join([str(i), name, cls, '%d: %s' % node[name], '%d: %s' % inferred[name], v1, design, restated, v2,
                     implied[:8], '%d: %s' % (hl, hs[:8]), s2[:8], 'yes' if ok else 'NO',
                     '%s (%d)' % (s1[:8], h1[name][0])]))
print('RESULT restated 3e column vs c3e-diag-2: %d of %d rows equal by out file sum' % (eq, rows))
