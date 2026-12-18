# RB-17 reviewer, paper: check every manifest row's file sha256 (test262 rows under the t262 extraction, others under the
# readers' corpus-jv copy). Usage: python3 -I -B verify_corpus.py <manifest> <t262-root> <jv-root>
import sys, hashlib, os
man, troot, jroot = sys.argv[1:4]
ok = bad = 0
for l in open(man, encoding='utf-8'):
    if not l.strip() or l.startswith('#') or l.startswith('id\t'): continue
    f = l.rstrip('\n').split('\t')
    p = os.path.join(troot if f[1] == 'test262' else jroot, f[2])
    h = hashlib.sha256(open(p, 'rb').read()).hexdigest()
    if h == f[3]: ok += 1
    else:
        bad += 1
        if bad < 5: print('BAD', f[0], f[2])
print('ok', ok, 'bad', bad)
