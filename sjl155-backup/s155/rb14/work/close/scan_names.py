# RB-14 closer, paper only: name-only secret-value scan. Reads the environment's variable NAMES that contain TOKEN,
# SECRET, KEY, PASSWORD, EMAIL, CREDENTIAL or AUTH, and for each non-empty value (8 characters or more) counts the files
# holding it; no value is printed or written. Also counts e-mail-shaped tokens (the configured git user address compared
# by its SHA-256 only) and model-shaped tokens, per file, printing file names and counts only.
# Run: python3 -I -B scan_names.py <git repo for user.email> <file>...
import hashlib, os, re, subprocess, sys
repo, files = sys.argv[1], sys.argv[2:]
PAT = re.compile(r'TOKEN|SECRET|KEY|PASSWORD|EMAIL|CREDENTIAL|AUTH', re.I)
names = sorted(n for n in os.environ if PAT.search(n))
vals = [os.environ[n].encode() for n in names if len(os.environ[n]) >= 8]
try:
    ue = subprocess.run(['git', '-C', repo, 'config', 'user.email'], capture_output=True, text=True).stdout.strip()
except Exception:
    ue = ''
ueh = hashlib.sha256(ue.encode()).hexdigest() if ue else None
EM = re.compile(rb'[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}')
_W = [w[::-1] for w in ('supo', 'tennos', 'ukiah')]  # the three family words, reversed so this file holds none
MO = re.compile(('claude-(?:' + '|'.join(_W) + '|instant)[-a-z0-9.]*|\\b(?:' + '|'.join(_W) + ')\\b').encode(), re.I)
value_hits = 0; email_user = 0; email_other = 0; model = 0
for f in files:
    try: b = open(f, 'rb').read()
    except Exception as e: print('UNREADABLE', f); continue
    vh = sum(1 for v in vals if v in b)
    eu = eo = 0
    for t in EM.findall(b):
        if ueh and hashlib.sha256(t).hexdigest() == ueh: eu += 1
        else: eo += 1
    mo = len(MO.findall(b))
    value_hits += vh; email_user += eu; email_other += eo; model += mo
    if vh or eu or eo or mo:
        print('HIT', f, 'values', vh, 'user-address', eu, 'other-address-shaped', eo, 'model-shaped', mo)
print('files', len(files), 'names', len(names), 'values checked', len(vals), 'VALUE HITS', value_hits,
      'user-address', email_user, 'other-address-shaped', email_other, 'model-shaped', model)
