import sys, re, json, os
S = sys.argv[1]; V = sys.argv[2]
B = S + '/b1/inputs/b1probes-86'
probs = []
def P(*a): print(*a)
def fail(m): probs.append(m); P('PROBLEM', m)
def tts(path):
    return [l for l in open(path, encoding='utf-8').read().split('\n') if l.startswith('tt(')]
def rows(path, hdr):
    ls = [l for l in open(path, encoding='utf-8').read().split('\n') if l != '']
    assert ls[0].split('\t')[0] == hdr, (path, ls[0])
    return ls[0], ls[1:]
def tid(l):
    m = re.match(r'^tt\("([^"]+)", (".*")\);$', l)
    return m.group(1), json.loads(m.group(2))
# probes-b1.js form
lines = open(B + '/probes-b1.js', encoding='utf-8').read().split('\n')
if lines[-1] == '': lines = lines[:-1]
else: fail('probes-b1.js lacks final newline')
other = [l for l in lines if not (l.startswith('//') or l.startswith('tt('))]
if other: fail('probes-b1.js has lines neither // nor tt(: %r' % other[:3])
ncom = sum(l.startswith('//') for l in lines)
T = [l for l in lines if l.startswith('tt(')]
P('comment lines', ncom, 'tt lines', len(T))
src79 = tts(S + '/b1/inputs/b1probes-79/probes-b1.js')
src3a = tts(S + '/rb2b/b1probes-3a/probes-3a.js')
src3b = tts(S + '/rb2c/b1probes-3b/probes-3b.js')
P('sources', len(src79), len(src3a), len(src3b))
if (len(src79), len(src3a), len(src3b)) != (79, 4, 3): fail('source counts')
if T != src79 + src3a + src3b: fail('tt lines are not 79+3a+3b byte for byte in order')
# tt lines only after all comment lines?
first_tt = next(i for i, l in enumerate(lines) if l.startswith('tt('))
if any(l.startswith('//') for l in lines[first_tt:]): P('note: comment line after first tt')
ids = []
for l in T:
    i, src = tid(l); ids.append(i)
    if not src.startswith('__reached = true; '): fail('source form ' + i)
if len(set(ids)) != len(ids): fail('duplicate ids %r' % [i for i in ids if ids.count(i) > 1])
P('ids', len(ids), 'unique', len(set(ids)))
# expected.tsv
h, E = rows(B + '/expected.tsv', 'id')
if h != 'id\texpected': fail('expected header %r' % h)
_, e79 = rows(S + '/b1/inputs/b1probes-79/expected.tsv', 'id')
_, e3a = rows(S + '/rb2b/b1probes-3a/expected-3a.tsv', 'id')
_, e3b = rows(S + '/rb2c/b1probes-3b/expected-3b.tsv', 'id')
if E != e79 + e3a + e3b: fail('expected.tsv rows are not 79+3a+3b')
eids = [r.split('\t')[0] for r in E]
if eids != ids: fail('expected ids != tt ids in order')
exp = {r.split('\t')[0]: r.split('\t')[1] for r in E}
if any(len(r.split('\t')) != 2 for r in E): fail('expected rows not 2 columns')
# manifest.tsv
mh, M = rows(B + '/manifest.tsv', 'name')
oh, m79 = rows(S + '/b1probes/manifest.tsv', 'name')
_, m3a = rows(S + '/rb2b/b1probes-3a/manifest-3a.tsv', 'name')
_, m3b = rows(S + '/rb2c/b1probes-3b/manifest-3b.tsv', 'name')
if mh != oh: fail('manifest header differs from b1probes/manifest.tsv')
if M != m79 + m3a + m3b: fail('manifest rows are not b1probes 79 + 3a + 3b')
mids = [r.split('\t')[0] for r in M]
if mids != ids: fail('manifest names != tt ids in order')
hcols = mh.split('\t'); ei = hcols.index('expected'); fi = hcols.index('expected from')
for r in M:
    f = r.split('\t')
    if f[ei] != exp[f[0]]: fail('manifest expected != expected.tsv for ' + f[0])
pa = 'de3-param-initialiser-var-arguments'
if pa not in ids: fail('100a probe missing')
else:
    r = [x for x in M if x.split('\t')[0] == pa][0].split('\t')
    P('100a expected.tsv', exp[pa], '| manifest expected', r[ei], '| from', r[fi])
    if exp[pa] != '"SyntaxError"': fail('100a probe not at "SyntaxError"')
    if '"2"' not in r[fi] and '"2"' not in '\t'.join(r): fail("100a manifest row lacks node's \"2\"")
nd = sum(i.startswith('dynfn-') for i in ids); P('dynfn', nd)
if nd < 1: fail('no dynfn probe')
# held sets and bundle
held = set()
for p in [S + '/b1probes/held-q155-57/expected-held.tsv', S + '/rb2b/b1probes-3a/held-3a/expected-held.tsv']:
    if os.path.exists(p):
        held |= {l.split('\t')[0] for l in open(p, encoding='utf-8').read().split('\n')[1:] if l}
    else: P('note: no', p)
for d in [S + '/rb2b/b1probes-3a/held-3a']:
    for f in os.listdir(d):
        if f.endswith('.js'): held |= {tid(l)[0] for l in tts(d + '/' + f)}
held |= {tid(l)[0] for l in tts(S + '/b1probes/held-q155-57/probes-held.js')}
P('held ids', len(held), 'overlap', sorted(held & set(ids)))
if held & set(ids): fail('held probe included')
bund = {l.split('\t')[0] for l in open(V + '/probes.tsv', encoding='utf-8').read().split('\n')[1:] if l}
P('bundle probes', len(bund), 'overlap', sorted(bund & set(ids)))
if bund & set(ids): fail('collides with bundle probe id')
# own node run: run_probes.sh's answers parse
text = open(V + '/run/transcript.txt', encoding='utf-8', errors='replace').read()
got = {}
for line in text.split('\n'):
    mm = re.match(r'(\S+) => (.*)$', line)
    if mm and mm.group(1) in ids and mm.group(1) not in got: got[mm.group(1)] = mm.group(2)
out = open(V + '/node-v22-own.tsv', 'w', encoding='utf-8')
out.write('id\tnode\texpected\tread\n')
diffs = []
for i in ids:
    a = got.get(i, 'NO ANSWER'); r = 'MATCH' if a == exp[i] else 'DIFF'
    out.write('\t'.join([i, a, exp[i], r]) + '\n')
    if r == 'DIFF': diffs.append((i, a, exp[i]))
out.close()
P('MATCH', len(ids) - len(diffs), 'DIFF', diffs)
if [d[0] for d in diffs] != [pa]: fail('DIFF set is not exactly the 100a probe: %r' % diffs)
elif diffs[0][1] != '"2"': fail('100a node answer not "2"')
# compare with assembler's and RB-1b's
na = {l.split('\t')[0]: l.split('\t')[1] for l in open(S + '/b1probes/work/node-answers.tsv', encoding='utf-8').read().split('\n')[1:] if l}
mism = [i for i in ids[:79] if na.get(i) != got.get(i)]
P("RB-1b node-answers.tsv vs own (79):", len(ids[:79]) - len(mism), 'equal; differ', mism)
print('PROBLEMS', len(probs))
