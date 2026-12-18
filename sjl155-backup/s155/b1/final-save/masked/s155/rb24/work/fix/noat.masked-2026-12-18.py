import hashlib, os, sys

# noat.py <source log> <target>: ruling (lxxxix)(3): write a dated copy of the source with exactly the line-49 code
# token's at-sign removed; refuses an existing target, a source not 0afddce6, or a line 49 that does not hold exactly
# one at-sign inside the token "'<redacted-1>'". Prints the two sums.
src, dst = sys.argv[1], sys.argv[2]
data = open(src, "rb").read()
want = "0afddce62fdcbab4"
got = hashlib.sha256(data).hexdigest()
if not got.startswith(want):
    sys.exit("source sum %s is not %s..." % (got, want))
if os.path.exists(dst):
    sys.exit("target exists")
lines = data.split(b"\n")
l49 = lines[48]
tok = b"'<redacted-1>'"
if l49.count(b"@") != 1 or l49.count(tok) != 1:
    sys.exit("line 49 does not hold exactly one at-sign in the token")
lines[48] = l49.replace(tok, b"'...mk-admit-v13.py'")
out = b"\n".join(lines)
if len(out) != len(data) - 1:
    sys.exit("length check failed")
with open(dst, "xb") as f:
    f.write(out)
print(got, src)
print(hashlib.sha256(out).hexdigest(), dst)
