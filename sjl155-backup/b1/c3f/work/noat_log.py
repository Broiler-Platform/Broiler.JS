import hashlib, os, sys

# noat_log.py <source log> <target> <line number>: the RB-24 closer's dated copy of its own stage log for the backup,
# in ruling (lxxxix)(3)'s form: the one code token quoted on <line number> written without its at-sign, every other
# byte equal. Refuses an existing target, a source that holds the token other than once or more than that one
# e-mail-shaped token, or the token not on that line. Prints the two sums. The token is built from parts, so this file
# does not hold it.
src, dst, ln = sys.argv[1], sys.argv[2], int(sys.argv[3])
data = open(src, "rb").read()
if os.path.exists(dst):
    sys.exit("target exists")
at = b"\x40"
tok_with = b"'..." + at + b"mk-admit-v13.py'"
tok_without = b"'...mk-admit-v13.py'"
import re
email = re.compile(rb"[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}")
if data.count(tok_with) != 1 or len(email.findall(data)) != 1:
    sys.exit("source holds the token %d times and %d e-mail-shaped tokens, not 1 and 1"
             % (data.count(tok_with), len(email.findall(data))))
lines = data.split(b"\n")
if lines[ln - 1].count(tok_with) != 1:
    sys.exit("line %d does not hold the token" % ln)
lines[ln - 1] = lines[ln - 1].replace(tok_with, tok_without)
out = b"\n".join(lines)
if len(out) != len(data) - 1 or email.findall(out):
    sys.exit("check failed")
with open(dst, "xb") as f:
    f.write(out)
print(hashlib.sha256(data).hexdigest(), src)
print(hashlib.sha256(out).hexdigest(), dst)
