# RB-14 reviewer (lens predictions), paper only: build one JSONL of scan records {pop, id, goal, src} for review_scan.js.
# Populations: e-eval-neg, e-annexb-neg, e-class-neg (test262 originals; module by flags, a strict prologue for onlyStrict),
# step a's K-accepted rows (T from the tar dump, J and V by git cat-file at R3; one record per accepted row variant),
# snippets-d-82, the 23 drafts, b1probes-86 and the bundle probes (whole files: the scanner takes their tt sources),
# the engine vectors' script lines (git grep at R3), and harness/*.js. Read-only on every source.
# Run: python3 -I -B build_records.py <W> <S> <worktree> <out.jsonl>
import json, os, re, subprocess, sys

W, S, WT, out = sys.argv[1:5]
recs = []
t262 = {}
with open(os.path.join(W, 'pop/t262.jsonl'), encoding='utf-8') as h:
    for line in h:
        r = json.loads(line)
        t262[r['path']] = r['src']

def flags(src):
    m = re.search(r'/\*---(.*?)---\*/', src, re.S)
    if not m:
        return set()
    f = re.search(r'^\s*flags:\s*\[(.*?)\]', m.group(1), re.M)
    return set(x.strip() for x in f.group(1).split(',')) if f else set()

for step in ('e-eval-neg', 'e-annexb-neg', 'e-class-neg'):
    with open(os.path.join(W, 'pop', step + '.list'), encoding='utf-8') as h:
        for p in (x.strip() for x in h if x.strip()):
            src = t262[p]
            fl = flags(src)
            goal = 'module' if 'module' in fl else ('strict' if 'onlyStrict' in fl else 'sloppy')
            recs.append({'pop': step, 'id': p, 'goal': goal, 'src': ('"use strict";\n' + src) if goal == 'strict' else src})
for p, src in t262.items():
    if p.startswith('harness/'):
        recs.append({'pop': 'harness', 'id': p, 'goal': 'sloppy', 'src': src})

manifest = {}
with open(os.path.join(W, '../read-tests-and-moves/corpus-manifest-R3.tsv'), encoding='utf-8') as h:
    for line in h:
        if line.startswith('#'):
            continue
        f = line.rstrip('\n').split('\t')
        if len(f) > 3:
            manifest[f[0]] = f
jv = {}
need = []
with open(os.path.join(W, 'pop/a-K.tsv'), encoding='utf-8') as h:
    rows = [l.rstrip('\n').split('\t') for l in h]
for i, v, r in rows:
    if r == 'accepted' and i[0] in 'JV' and manifest[i][2] not in jv:
        jv[manifest[i][2]] = None
        need.append(manifest[i][2])
proc = subprocess.run(['git', '-C', WT, 'cat-file', '--batch'], input=''.join('HEAD:conformance/parse/' + p + '\n' for p in need).encode(),
                      capture_output=True, check=True)
buf = proc.stdout
pos = 0
for p in need:
    nl = buf.index(b'\n', pos)
    hdr = buf[pos:nl].split()
    size = int(hdr[2])
    jv[p] = buf[nl + 1:nl + 1 + size].decode('utf-8', errors='surrogatepass')
    pos = nl + 1 + size + 1
for i, v, r in rows:
    if r != 'accepted' or v not in ('sloppy', 'strict', 'module'):
        continue
    path = manifest[i][2]
    src = t262[path] if i[0] == 'T' else jv[path]
    recs.append({'pop': 'a-K', 'id': i + '|' + v + '|' + path, 'goal': v,
                 'src': ('"use strict";\n' + src) if v == 'strict' else src})

for d, pop in ((os.path.join(S, 'b1/inputs/snippets-d-82'), 'snippets-d-82'), (os.path.join(S, 'rb14/snippets-3c'), 'drafts-3c')):
    for f in sorted(os.listdir(d)):
        if f.endswith('.js'):
            with open(os.path.join(d, f), encoding='utf-8') as h:
                recs.append({'pop': pop, 'id': f, 'goal': 'sloppy', 'src': h.read()})
with open(os.path.join(S, 'b1/inputs/b1probes-86/probes-b1.js'), encoding='utf-8') as h:
    recs.append({'pop': 'b1probes-86', 'id': 'probes-b1.js', 'goal': 'probes', 'src': h.read()})
bp = subprocess.run(['git', '-C', WT, 'show', 'HEAD:docs/evidence/sjl-15-001/probes/probes.js'], capture_output=True, check=True).stdout.decode()
recs.append({'pop': 'bundle-probes', 'id': 'probes.js', 'goal': 'probes', 'src': bp})
vg = subprocess.run(['git', '-C', WT, 'grep', '-n', '-e', '^script: ', '-e', '^id: ', 'HEAD', '--', 'conformance/vectors'],
                    capture_output=True, check=True).stdout.decode('utf-8', errors='surrogatepass')
vid = None
nv = 0
for line in vg.split('\n'):
    if not line:
        continue
    m = re.match(r'^HEAD:([^:]+):(\d+):(id|script): (.*)$', line)
    if m.group(3) == 'id':
        vid = m.group(4).strip()
    else:
        nv += 1
        recs.append({'pop': 'vectors', 'id': vid, 'goal': 'sloppy', 'src': m.group(4)})
with open(out, 'w', encoding='utf-8') as o:
    for r in recs:
        o.write(json.dumps(r) + '\n')
from collections import Counter
print(Counter(r['pop'] for r in recs), 'vector scripts', nv)
