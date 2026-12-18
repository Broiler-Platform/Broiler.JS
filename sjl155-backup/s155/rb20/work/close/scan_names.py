# RB-17 closer: a name-only secret-value scan. Reads environment variables whose NAMES match the rule's words, and checks
# whether any of their VALUES occurs in the given files. Prints counts and file paths only: never a name, never a value.
# Also counts e-mail-shaped tokens (the configured user address compared by its SHA-256 only) and model-shaped tokens
# (the pattern is built from reversed words, so this file holds none). Run: python3 -I -B scan_names.py <list-file> <email-sha>
import hashlib, os, re, sys
words = [w[::-1] for w in ('NEKOT', 'TERCES', 'YEK', 'DROWSSAP', 'LIAME', 'LAITNEDERC', 'HTUA')]
rx = re.compile('|'.join(words), re.I)
vals = [v for k, v in os.environ.items() if rx.search(k) and len(v) >= 6]
names = sum(1 for k in os.environ if rx.search(k))
fams = '|'.join(w[::-1] for w in ('supo', 'tennos', 'ukiah'))
model = re.compile(r'\b(' + 'edualc'[::-1] + r'-(' + fams + r')|(' + fams + r')-[0-9])', re.I)
email = re.compile(rb'[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}')
paths = [l.rstrip('\n') for l in open(sys.argv[1], encoding='utf-8') if l.strip()]
esha = sys.argv[2]
vh = eh = uh = mh = 0
for p in paths:
    b = open(p, 'rb').read()
    for v in vals:
        if v.encode() in b:
            vh += 1; print('VALUE HIT in', p)
    for m in email.findall(b):
        eh += 1
        if hashlib.sha256(m).hexdigest() == esha:
            uh += 1; print('USER ADDRESS in', p)
    n = len(model.findall(b.decode('utf-8', 'replace')))
    if n:
        mh += n; print('MODEL-SHAPED', n, 'in', p)
print('files', len(paths), 'names', names, 'values checked', len(vals), 'VALUE HITS', vh,
      'email-shaped', eh, 'user address', uh, 'model-shaped', mh)
