# independent verifier: re-cut every fenced quote after a source tag, all six package files
import re, subprocess, sys, json
SP = '/tmp/claude-0/s/800530948112/scratchpad/'
RULES = SP + 'sjl-rest2/common-rules-1118-reconstructed.md'
REPLAN = SP + 'sjl-rest2/b1-replan-draft.md'
INV = SP + 'sjl-rest2/loss-inventory.md'
TR = SP + 'rebuild/src/transcript-extract.txt'
SEED = SP + 'rebuild/src/session-context-seed.md'
def rd(p): return open(p, encoding='utf-8').read().split('\n')
def git(repo, rev, path):
    return subprocess.run(['git', '-C', repo, 'show', rev + ':' + path], check=True, capture_output=True).stdout.decode('utf-8').split('\n')
JS='/home/user/broiler.js'; VM='/home/user/Broiler.VM'
def rng(s):
    out=[]
    for a,b in re.findall(r'L(\d+)(?:-L?(\d+))?', s):
        out += list(range(int(a), int(b or a)+1))
    return out
def src_of(tag):
    body = tag[1:-1]
    kind, rest = body.split(' ', 1)
    m = re.search(r' (L\d[\d, L-]*)', rest)
    lines_spec = m.group(1).rstrip(', ')
    head = rest[:m.start()]
    tail = rest[m.end():]
    if kind == 'MERGED':
        if head.startswith('Broiler.VM:'): repo=VM; p,r = head[len('Broiler.VM:'):].rsplit('@',1)
        elif head.startswith('Broiler.JS:'): repo=JS; p,r = head[len('Broiler.JS:'):].rsplit('@',1)
        elif head.startswith('Broiler.JS@'): repo=JS; r,p = head[len('Broiler.JS@'):].split(':',1)
        else: repo=JS; p,r = head.rsplit('@',1)
        src = git(repo, r, p)
    elif kind in ('RECORDS','RECORDS-AFTER-LOSS'):
        src = rd(REPLAN if 'REPLAN' in head or 'replan' in head else (INV if 'INV' in head or 'inventory' in head else RULES))
    elif kind == 'VERBATIM': src = rd(TR)
    elif kind == 'SUMMARY': src = rd(SEED)
    else: return None
    return [src[i-1] for i in rng(lines_spec)], tail
res = {'ok':0,'bad':[], 'skipped':[]}
for f in sys.argv[1:]:
    t = rd(f)
    for i,l in enumerate(t):
        m = re.match(r'^(\[(MERGED|RECORDS|RECORDS-AFTER-LOSS|VERBATIM|SUMMARY) [^\]]*\])', l)
        if not m: continue
        tag = m.group(1)
        if not (i+2 < len(t) and t[i+1]=='' and t[i+2].startswith('~~~~~')):
            res['skipped'].append((f.split('/')[-1], i+1, tag)); continue
        j = i+3
        while not t[j].startswith('~~~~~'): j+=1
        got = t[i+3:j]
        try: exp, tail = src_of(tag)
        except Exception as e: res['bad'].append((f.split('/')[-1], i+1, tag, 'ERR '+str(e)[:80])); continue
        mf = re.search(r'field (\d+)', tail)
        if mf:
            k=int(mf.group(1)); exp=[e.split('\t')[k-1] for e in exp]
        if 'excerpt' in tail:
            joined='\n'.join(exp)
            ok = all(g in joined for g in got) or '\n'.join(got) in joined
        else:
            ok = got == exp
        if ok: res['ok']+=1
        else: res['bad'].append((f.split('/')[-1], i+1, tag))
print(json.dumps(res, indent=1))
