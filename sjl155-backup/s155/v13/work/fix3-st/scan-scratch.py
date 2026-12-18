# scan-scratch.py <root> <excluded dir>: looks for the values of this session's secret-named environment variables
# (names containing TOKEN, SECRET, KEY, PASSWORD, EMAIL, CREDENTIAL or AUTH; values of 8+ characters), the content of
# the file a *_TOKEN_FILE variable names, and GIT_CONFIG_VALUE_* values, in every regular file under <root> except
# <excluded dir>; symbolic links are not followed. Values are held in memory only; it prints names, counts and the
# paths of hits only, never a value.
import os, re, sys
root, excl = os.path.realpath(sys.argv[1]), os.path.realpath(sys.argv[2])
pat = re.compile(r"TOKEN|SECRET|KEY|PASSWORD|EMAIL|CREDENTIAL|AUTH")
needles, short = {}, []
for n, v in os.environ.items():
    if pat.search(n) or n.startswith("GIT_CONFIG_VALUE_"):
        b = v.encode()
        (needles.__setitem__(n, b) if len(b) >= 8 else short.append(n))
        if n.endswith("_TOKEN_FILE") and os.path.isfile(v):
            try:
                c = open(v, "rb").read().strip()
                (needles.__setitem__(n + ":content", c) if len(c) >= 8 else short.append(n + ":content"))
            except OSError:
                short.append(n + ":content-unreadable")
mx = max((len(b) for b in needles.values()), default=1)
files = nbytes = other = errs = 0
hits = {}
for d, dirs, fs in os.walk(root, followlinks=False):
    if os.path.realpath(d) == excl:
        dirs[:] = []; continue
    dirs[:] = [x for x in dirs if os.path.realpath(os.path.join(d, x)) != excl and not os.path.islink(os.path.join(d, x))]
    for f in fs:
        p = os.path.join(d, f)
        if os.path.islink(p) or not os.path.isfile(p):
            other += 1; continue
        try:
            with open(p, "rb") as fh:
                tail = b""
                while True:
                    ch = fh.read(1 << 22)
                    if not ch: break
                    buf = tail + ch
                    for n, b in needles.items():
                        if b in buf: hits.setdefault(n, set()).add(p)
                    tail = buf[-(mx - 1):] if mx > 1 else b""
                    nbytes += len(ch)
            files += 1
        except OSError:
            errs += 1
print("names scanned (%d): %s" % (len(needles), " ".join(sorted(needles))))
print("names not scanned (under 8 characters or unreadable): %s" % (" ".join(sorted(short)) or "none"))
print("regular files %d, bytes %d, other entries skipped %d, read errors %d" % (files, nbytes, other, errs))
if not hits: print("hits none")
for n in sorted(hits):
    for p in sorted(hits[n]): print("HIT %s %s" % (n, p))
