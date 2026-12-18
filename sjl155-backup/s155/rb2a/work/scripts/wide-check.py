# RB-2a fixer (2026-12-11), paper only: pattern checks that widen two [scan] claims.
#  (1) corpus: every sloppy Script row, any generator / async / async-generator function whose
#      parameter list is all simple names and binds one twice (any position), by regex over the source;
#  (2) the e-subset files acorn refused (work/escan-out/acorn-refused-e.txt, the list the records-fidelity
#      review produced by re-parsing with node v22's acorn; 12 + 708 = escan's parseFailFile), by pattern.
# Run: python3 -I wide-check.py <rb2a/work>
import os, re, sys
W = sys.argv[1]
T = os.path.join(W, 't262', 'test262-ccaac100ff49d81e9ff47a75ff4c60e0bd3f262e')
fn = re.compile(r'(function\s*\*|async\s+function\s*\*?)\s*[\w$]*\s*\(([^()]*)\)')
anyfn = re.compile(r'function\s*\*?\s*[\w$]*\s*\(([^()]*)\)')
def dups(src, pat, g):
    out = []
    for m in pat.finditer(src):
        names = [x.strip() for x in m.group(g).split(',')]
        if names and all(re.fullmatch(r'[A-Za-z_$][\w$]*', n) for n in names) and len(set(names)) < len(names):
            out.append(m.group(0)[:60])
    return out
# (1)
hits, n = [], 0
man = os.path.join(W, 'corpus', 'corpus.manifest')
for line in open(man, encoding='utf-8'):
    if line.startswith('#') or line.startswith('id\t'): continue
    f = line.rstrip('\n').split('\t')
    if f[4] != 'script' or 'sloppy' not in f[5].split(','): continue
    p = os.path.join(T, f[2]) if f[1] == 'test262' else os.path.join(W, 'corpus', 'conformance', 'parse', f[2])
    if not os.path.exists(p): continue
    n += 1
    for h in dups(open(p, encoding='utf-8', errors='replace').read(), fn, 2):
        hits.append((f[0], f[1], h))
print('corpus sloppy script rows read', n)
for h in hits: print('corpus hit', *h, sep='\t')
# (2)
refused = [l.strip() for l in open(os.path.join(W, 'escan-out', 'acorn-refused-e.txt')) if l.strip()]
c = dict(files=0, negative=0, positive=0, dupGenAsync=0, dupAnyFunction=0, evalMention=0, evalMentionNegative=0,
         evalInStringLiteral=0, evalInHeritageOrKey=0)
pos = []
for rel in refused:
    p = os.path.join(W, rel)
    src = open(p, encoding='utf-8', errors='replace').read()
    meta = re.search(r'/\*---(.*?)---\*/', src, re.S)
    neg = bool(meta and re.search(r'^\s*negative:', meta.group(1), re.M))
    c['files'] += 1; c['negative' if neg else 'positive'] += 1
    if not neg: pos.append(rel.split('/test/', 1)[1])
    body = src[meta.end():] if meta else src
    if dups(body, fn, 2): c['dupGenAsync'] += 1
    if dups(body, anyfn, 1): c['dupAnyFunction'] += 1
    if re.search(r'\beval\b', body):
        c['evalMention'] += 1; c['evalMentionNegative'] += neg
    if re.search(r'''(['"`])[^'"`\n]*\beval\s*\([^'"`\n]*\1''', body): c['evalInStringLiteral'] += 1
    if re.search(r'extends[^{]*\beval\s*\(|\[[^\]\n]*\beval\s*\([^\]\n]*\]\s*(\(|=)', body): c['evalInHeritageOrKey'] += 1
print('acorn-refused e files', c)
for p in pos: print('positive', p, sep='\t')
# (3) every file of the three e-populations (escan-out/e-*-neg.tsv, first column): an eval call in a class heritage or
#     in a computed key (method, accessor or field), by pattern.
for sub in ('e-eval-neg', 'e-annexb-neg', 'e-class-neg'):
    n = h = 0
    for line in open(os.path.join(W, 'escan-out', sub + '.tsv'), encoding='utf-8'):
        rel = line.split('\t')[0]
        if rel == 'file': continue
        src = open(os.path.join(T, rel), encoding='utf-8', errors='replace').read()
        meta = re.search(r'/\*---(.*?)---\*/', src, re.S)
        body = src[meta.end():] if meta else src
        n += 1
        if re.search(r'extends[^{]*\beval\b|\[[^\]\n]*\beval\b[^\]\n]*\]\s*(\(|=|;|\n)', body):
            h += 1; print('heritage-or-key', sub, rel, sep='\t')
    print(sub, 'files', n, 'eval in heritage or computed key', h)
