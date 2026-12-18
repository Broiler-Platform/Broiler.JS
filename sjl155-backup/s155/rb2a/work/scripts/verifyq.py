"""Second check (python3 -I): every [MERGED ...]/[RECORDS ...] header's fenced block equals its source lines."""
import re, subprocess, sys
R = '/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/common-rules-1118-reconstructed.md'
def lines(kind, path):
    if kind == 'JS':
        t = subprocess.run(['git', '-C', '/home/user/broiler.js', 'show', '18345e2b:' + path], check=True, capture_output=True).stdout.decode()
    else:
        t = open(R, encoding='utf-8', newline='').read()
    return t.replace('\r\n', '\n').split('\n')
bad = ok = 0
for f in sys.argv[1:]:
    L = open(f, encoding='utf-8').read().split('\n')
    for i, l in enumerate(L):
        m = re.match(r'^\[MERGED Broiler\.JS:(\S+)@18345e2b L(\d+)(?:-(\d+))?\]', l) or re.match(r'^\[RECORDS (sjl-rest2/common-rules-1118-reconstructed\.md) L(\d+)(?:-(\d+))?\]', l)
        if not m: continue
        kind = 'JS' if l.startswith('[MERGED') else 'R'
        a = int(m.group(2)); b = int(m.group(3) or a)
        assert L[i+1] == '' and L[i+2] == '~~~~~text', (f, i)
        body = L[i+3:i+3+(b-a+1)]
        assert L[i+3+(b-a+1)] == '~~~~~', (f, i)
        src = lines(kind, m.group(1))[a-1:b]
        if body == src: ok += 1
        else: bad += 1; print('MISMATCH', f, i+1)
print('quotes ok', ok, 'bad', bad)
