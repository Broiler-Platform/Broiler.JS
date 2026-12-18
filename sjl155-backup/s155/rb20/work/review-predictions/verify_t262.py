import tarfile, hashlib, os, sys
tar, root, out = sys.argv[1], sys.argv[2], sys.argv[3]
pfx = ('test/language/eval-code/', 'test/annexB/', 'test/language/statements/class/elements/', 'test/language/expressions/class/elements/')
n = bad = 0
with tarfile.open(tar, 'r:gz') as t, open(out, 'w') as o:
    for m in t:
        if not m.isfile(): continue
        rel = m.name.split('/', 1)[1]
        if not rel.endswith('.js') or not rel.startswith(pfx): continue
        data = t.extractfile(m).read()
        p = os.path.join(root, m.name)
        ok = os.path.isfile(p) and open(p, 'rb').read() == data
        n += 1
        if not ok: bad += 1
        o.write(rel + '\n')
print('files', n, 'mismatch', bad)
