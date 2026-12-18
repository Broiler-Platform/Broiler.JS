"""v13 fix 2: scan files for the values of this process's secret-named environment variables, in memory only.

python3 -I -B scan-secrets.py <dir>...   Prints, per variable NAME whose name contains TOKEN, SECRET, KEY, PASSWORD,
EMAIL, CREDENTIAL or AUTH (and whose value is at least 8 characters), the number of files under the folders that hold
its value. Never prints, logs or writes a value; prints names and counts only.
"""
import os
import sys

WORDS = ("TOKEN", "SECRET", "KEY", "PASSWORD", "EMAIL", "CREDENTIAL", "AUTH")
vals = {n: os.environ[n].encode() for n in os.environ
        if any(w in n.upper() for w in WORDS) and len(os.environ[n]) >= 8}
hits = {n: 0 for n in vals}
files = 0
for root in sys.argv[1:]:
    for d, _, fs in os.walk(root):
        for f in fs:
            p = os.path.join(d, f)
            if os.path.islink(p) or not os.path.isfile(p):
                continue
            try:
                b = open(p, "rb").read()
            except OSError:
                continue
            files += 1
            for n, v in vals.items():
                if v in b:
                    hits[n] += 1
print("scanned %d files for %d secret-named variables" % (files, len(vals)))
print("hits: " + (" ".join("%s=%d" % (n, c) for n, c in sorted(hits.items()) if c) or "none"))
