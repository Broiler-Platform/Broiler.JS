# RB-17 reviewer (predictions lens), paper: compare every regular member of the pinned test262 tar with the extraction
# under rb17/work/t262; print counts and mismatches. Usage: python3 -I -B verify_tar.py <tar.gz> <extract-root>
import sys, tarfile, hashlib, os
tar, root = sys.argv[1], sys.argv[2]
n = same = diff = missing = 0
names = set()
with tarfile.open(tar, 'r:gz') as t:
    for m in t:
        if not m.isfile():
            continue
        n += 1
        names.add(m.name)
        p = os.path.join(root, m.name)
        if not os.path.isfile(p):
            missing += 1
            if missing < 5: print('MISSING', m.name)
            continue
        a = hashlib.sha256(t.extractfile(m).read()).hexdigest()
        with open(p, 'rb') as f:
            b = hashlib.sha256(f.read()).hexdigest()
        if a == b: same += 1
        else:
            diff += 1
            if diff < 5: print('DIFF', m.name)
extra = 0
for dp, dn, fn in os.walk(root):
    for x in fn:
        rel = os.path.relpath(os.path.join(dp, x), root)
        if rel not in names: extra += 1
print('members', n, 'same', same, 'diff', diff, 'missing', missing, 'extra_on_disk', extra)
