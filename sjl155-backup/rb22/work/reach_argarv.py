# RB-22 addendum writer (part A, paper only; read only over the populations): a textual reach count for answer 146a's
# family (an arrow nested in a non-arrow function whose own body declares `var arguments`, no block function named
# `arguments`), the re-run the brief asks for beside RB-20's AST class ARGARV (rb20/work/fix/scan-fix.js L13).
# Two text conditions per input, each a superset of the shape, never the shape itself:
#   S0 (sound superset): the source holds '=>', the word 'var' and the word 'arguments' (or an identifier escape '\u',
#      counted apart as ESC so an escaped spelling cannot hide an input);
#   S1 (narrower, the declared name): '=>' and 'arguments' written as a declared name of a 'var': 'var arguments', or
#      after ',', '{', '[' or ':' inside a 'var' list (before the next ';') and followed by ',', ';', '=', '}', ']' or a
#      line end (destructuring included, which ARGARV's Identifier test leaves out); an initialiser holding a ';' in a
#      function body before the name can hide it, so S1 may miss what S0 keeps; an object literal or array in an
#      initialiser can add an input that declares nothing (S1 over-counts there).
# Every input the shape could hold is in S0 (or ESC); S1 is printed for reading. Writes nothing but stdout.
# Run: python3 -I -B reach_argarv.py <sjl-rest2 s155 path> <worktree path>   (cwd s155/rb22/work)
import hashlib, os, re, sys

S155, WT = sys.argv[1], sys.argv[2]
T262 = os.path.join(S155, 'rb20/work/t262/test262-ccaac100ff49d81e9ff47a75ff4c60e0bd3f262e')
ARROW = re.compile(r'=>')
VAR = re.compile(r'\bvar\b')
ARGS = re.compile(r'\barguments\b')
ESC = re.compile(r'\\u')
S1RE = re.compile(r'\bvar\s+arguments\b|\bvar\b[^;]*?[,{\[:]\s*arguments\s*(?=[,;=}\]\n]|$)')


def classify(text):
    a = bool(ARROW.search(text))
    v = bool(VAR.search(text))
    g = bool(ARGS.search(text))
    s0 = a and v and g
    esc = a and v and not g and bool(ESC.search(text))
    s1 = a and bool(S1RE.search(text))
    return s0, esc, s1


def run(pop, path, units):
    n = s0 = esc = s1 = 0
    names = []
    for name, text in units:
        n += 1
        a, e, b = classify(text)
        s0 += a
        esc += e
        s1 += b
        if b:
            names.append(name)
    shown = ','.join(names) if len(names) <= 40 else ','.join(names[:40]) + ',...'
    print('\t'.join([pop, path, str(n), str(s0), str(esc), str(s1), shown or '-']))


def read(p):
    with open(p, 'rb') as f:
        return f.read()


def files_in(d, ext):
    for f in sorted(os.listdir(d)):
        if f.endswith(ext):
            yield f, read(os.path.join(d, f)).decode('utf-8', 'replace')


print('\t'.join(['population', 'path', 'inputs', 'S0', 'ESC', 'S1', 'S1 inputs']))

# snippets-d-82 (step d's snippet set)
d = os.path.join(S155, 'b1/inputs/snippets-d-82')
run('snippets-d-82', d, files_in(d, '.js'))

# b1probes-86 (one tt line per probe)
p = os.path.join(S155, 'b1/inputs/b1probes-86/probes-b1.js')
tt = re.compile(r'^tt\("([^"]+)",')
run('b1probes-86', p, [(m.group(1), l) for l in read(p).decode('utf-8').split('\n') for m in [tt.match(l)] if m])

# the bundle (sjl-15-001's probes.tsv at the worktree, o3d: one row per probe, its program column)
p = os.path.join(WT, 'docs/evidence/sjl-15-001/probes/probes.tsv')
rows = read(p).decode('utf-8').split('\n')
hdr = rows[0].split('\t')
pc = hdr.index('program')
run('bundle', p, [(r.split('\t')[0], r.split('\t')[pc]) for r in rows[1:] if r])

# the vectors (conformance/vectors/**/*.vectors at the worktree, o3d: one record per 'id:' line, its in:/script: lines)
d = os.path.join(WT, 'conformance/vectors')
units = []
for root, _, fs in os.walk(d):
    for f in sorted(fs):
        if not f.endswith('.vectors'):
            continue
        cur, src = None, []
        for l in read(os.path.join(root, f)).decode('utf-8', 'replace').split('\n'):
            if l.startswith('id: '):
                if cur is not None:
                    units.append((cur, '\n'.join(src)))
                cur, src = l[4:], []
            elif cur is not None and (l.startswith('in: ') or l.startswith('script: ')):
                src.append(l)
        if cur is not None:
            units.append((cur, '\n'.join(src)))
units.sort()
run('vectors', d, units)

# the corpus (steps a and b: conformance/parse/corpus.manifest at the worktree; test262 rows from RB-20's extract of the
# pinned tar, the others under conformance/parse); each input's sha256 checked against the manifest
man = os.path.join(WT, 'conformance/parse/corpus.manifest')
units, bad, missing = [], 0, 0
for l in read(man).decode('utf-8').split('\n'):
    if not l or l.startswith('#') or l.startswith('id\t'):
        continue
    f = l.split('\t')
    fp = os.path.join(T262, f[2]) if f[1] == 'test262' else os.path.join(WT, 'conformance/parse', f[2])
    if not os.path.isfile(fp):
        missing += 1
        continue
    b = read(fp)
    if hashlib.sha256(b).hexdigest() != f[3]:
        bad += 1
    units.append((f[0], b.decode('utf-8', 'replace')))
run('corpus', man, units)
print('corpus-check\t' + man + '\tmissing ' + str(missing) + '\tsha256 differs ' + str(bad))

# the e populations (RB-20's file lists over the same extract)
for pop in ('e-eval-neg', 'e-annexb-neg', 'e-class-neg'):
    lst = os.path.join(S155, 'rb20/work/read-tests-and-moves', pop + '-files.txt')
    rels = sorted(set(x for x in read(lst).decode('utf-8').split('\n') if x))
    run(pop, lst, [(r, read(os.path.join(T262, r)).decode('utf-8', 'replace')) for r in rels if os.path.isfile(os.path.join(T262, r))])

# the 29 drafts (not a gated input; printed for reading beside 146a's two shapes)
d = os.path.join(S155, 'rb20/snippets-3e')
run('snippets-3e (drafts, not gated)', d, files_in(d, '.js'))
