# rebuild-check.py <masked copy> <expected sha256>: stdin is an older saved blob with the same e-mail token set. Its
# distinct EMAIL_RE tokens (MASK_PAT_E from the environment, never printed), sorted, replace <redacted-N> in the masked
# copy (N 1-based); prints only whether the result's sha256 equals the expected sum. FINAL-SAVE.
import hashlib, os, re, sys
pe = re.compile(os.environ["MASK_PAT_E"].encode())
toks = sorted(set(m.group(0) for m in pe.finditer(sys.stdin.buffer.read())))
d = open(sys.argv[1], "rb").read()
r = re.sub(rb"<redacted-([0-9]+)>", lambda m: toks[int(m.group(1)) - 1], d)
print("rebuild", "OK" if hashlib.sha256(r).hexdigest() == sys.argv[2] else "FAIL", "tokens", len(toks))
