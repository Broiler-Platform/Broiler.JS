# RB-2a fixer: re-cuts every fenced quote after a [MERGED ...] or [RECORDS ...] tag and checks it byte for byte.
import re, subprocess, sys
RULES = '/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/common-rules-1118-reconstructed.md'
REPLAN = '/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/b1-replan-draft.md'
def git(repo, rev, path):
    return subprocess.run(['git', '-C', repo, 'show', rev + ':' + path], check=True, capture_output=True).stdout.decode().replace('\r\n', '\n').split('\n')
def lines(tag):
    m = re.match(r'\[MERGED Broiler\.(JS|VM)(?::(\S+)@(\w+)|@(\w+):(\S+)) (L[\d, L-]+)\]', tag)
    if m:
        kind, p1, r1, r2, p2, rng = m.groups()
        repo = '/home/user/broiler.js' if kind == 'JS' else '/home/user/Broiler.VM'
        src = git(repo, r1 or r2, p1 or p2)
    else:
        m = re.match(r'\[RECORDS (\S+) (L[\d, L-]+)\]', tag)
        if not m: return None
        src = open(REPLAN if 'P-REPLAN' in m.group(1) else RULES, encoding='utf-8').read().split('\n')
        rng = m.group(2)
    out = []
    for part in re.findall(r'L(\d+)(?:-(\d+))?', rng):
        a = int(part[0]); b = int(part[1] or a)
        out += src[a-1:b]
    return out
bad = n = 0
for f in sys.argv[1:]:
    t = open(f, encoding='utf-8').read().split('\n')
    for i, l in enumerate(t):
        if l.startswith('[MERGED ') or l.startswith('[RECORDS '):
            tag = l.split(']')[0] + ']'
            exp = lines(tag)
            if exp is None: print('UNPARSED', f, i+1, tag); bad += 1; continue
            assert t[i+1] == '' and t[i+2].startswith('~~~~~'), (f, i)
            j = t.index('~~~~~', i+3)
            got = t[i+3:j]; n += 1
            if got != exp: bad += 1; print('MISMATCH', f, i+1, tag)
print('quotes', n, 'bad', bad)
