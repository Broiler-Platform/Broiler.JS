import hashlib, os, re, sys

# noat_stage_log.py <source log> <target> <line count> <line numbers, comma-separated>: RB-25's dated copy of its own
# stage log for the backup ((lxxxix)(3), (xc) point 20): the first <line count> lines, with every at-sign removed from
# the named lines only, every other byte equal. Refuses an existing target, an at-sign on any line not named, a named
# line with no at-sign, or any e-mail-shaped token. The at-sign is built from its code, so this file holds none.
src, dst, n, named = sys.argv[1], sys.argv[2], int(sys.argv[3]), {int(x) for x in sys.argv[4].split(",")}
at = b"\x40"
if os.path.exists(dst):
    sys.exit("target exists")
data = open(src, "rb").read()
lines = data.split(b"\n")
assert len(lines) > n and all(lines[:n]), "the source has fewer than %d lines" % n
head = lines[:n]
has = {i + 1 for i, l in enumerate(head) if at in l}
if has != named:
    sys.exit("at-signs on lines %s, named %s" % (sorted(has), sorted(named)))
email = re.compile(rb"[A-Za-z0-9._%+-]+\x40[A-Za-z0-9.-]+\.[A-Za-z]{2,}")
if email.findall(b"\n".join(head)):
    sys.exit("an e-mail-shaped token")
removed = sum(head[i - 1].count(at) for i in named)
for i in named:
    head[i - 1] = head[i - 1].replace(at, b"")
out = b"\n".join(head) + b"\n"
src_head = b"\n".join(lines[:n]) + b"\n"
assert len(out) == len(src_head) - removed and at not in out
with open(dst, "xb") as f:
    f.write(out)
print(hashlib.sha256(src_head).hexdigest(), "source lines 1-%d" % n)
print(hashlib.sha256(out).hexdigest(), dst, "at-signs removed:", removed)
