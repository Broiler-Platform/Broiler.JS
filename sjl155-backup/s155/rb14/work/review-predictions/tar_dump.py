# RB-14 reviewer (lens predictions), paper only: read the pinned test262 tar from stdin (git show of Broiler.VM 731c0afc's
# pin, never extracted), and write one JSON line per needed member (path relative to the test262 root, source text).
# Needed: the e-step lists, the step-a K rows' T paths (by the corpus manifest), and harness/*.js.
# Run: git show <pin> | python3 -I -B tar_dump.py <manifest.tsv> <a-K.tsv> <out.jsonl> <list>...
import hashlib, io, json, sys, tarfile

manifest, aK, out = sys.argv[1], sys.argv[2], sys.argv[3]
lists = sys.argv[4:]
want = set()
for l in lists:
    with open(l, encoding='utf-8') as h:
        want.update(x.strip() for x in h if x.strip())
tpath = {}
with open(manifest, encoding='utf-8') as h:
    for line in h:
        if line.startswith('#'):
            continue
        f = line.rstrip('\n').split('\t')
        if len(f) > 3 and f[1] == 'test262':
            tpath[f[0]] = f[2]
with open(aK, encoding='utf-8') as h:
    for line in h:
        i, v, r = line.rstrip('\n').split('\t')
        if i.startswith('T') and i in tpath:
            want.add(tpath[i])
data = sys.stdin.buffer.read()
print('tar sha256', hashlib.sha256(data).hexdigest())
n = 0
found = set()
with tarfile.open(fileobj=io.BytesIO(data), mode='r:gz') as t, open(out, 'w', encoding='utf-8') as o:
    for m in t:
        if not m.isfile():
            continue
        p = m.name.split('/', 1)[1] if '/' in m.name else m.name
        if p in want or (p.startswith('harness/') and p.endswith('.js')):
            src = t.extractfile(m).read().decode('utf-8', errors='surrogatepass')
            o.write(json.dumps({'path': p, 'src': src}) + '\n')
            found.add(p)
            n += 1
print('written', n, 'wanted', len(want), 'missing', len(want - found))
for p in sorted(want - found)[:10]:
    print('missing', p)
