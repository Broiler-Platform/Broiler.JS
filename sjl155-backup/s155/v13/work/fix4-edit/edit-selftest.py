"""v13 fix 4: inserts section 22 into selftest-v13.sh, before section 19, from section22.sh.in with its three fixtures
copied verbatim from the real failing inputs (read-only): lines 1 and 168-171 of Directory.Build.props at 783e5759,
codes-aid.csproj at 18345e2b (git show), and fix4-fixture-trx.tsv (14 results of $S/ref/c/trx, copied beside this
script). Run once: python3 -I edit-selftest.py <selftest-v13.sh>."""
import hashlib, os, subprocess, sys

here = os.path.dirname(os.path.abspath(__file__))
st = sys.argv[1]
repo = "/home/user/broiler.js"


def show(spec):
    return subprocess.run(["git", "-C", repo, "show", spec], check=True, capture_output=True).stdout.decode("utf-8")


dbp_all = show("783e57592d09ac4410a169de6300fb8b7c9e7400:Directory.Build.props").split("\n")
dbp = "\n".join([dbp_all[0]] + dbp_all[167:171]) + "\n"
aidp = show("18345e2b1dfc08a4d6ed91c8bd1c130a15fc783d:docs/evidence/sjl-15-001/tools/part-c/codes-aid/codes-aid.csproj")
trx = open(os.path.join(here, "fix4-fixture-trx.tsv"), encoding="utf-8").read()
for name, text in (("DBP", dbp), ("AIDP", aidp), ("TRX", trx)):
    assert text.endswith("\n") and name + "22\n" not in text
sums = {k: hashlib.sha256(v.encode("utf-8")).hexdigest() for k, v in (("DBP", dbp), ("AIDP", aidp), ("TRX", trx))}
assert sums["DBP"] == "93bf8737b3aebb2c8b6d6fbe8d2b72217a51ce808fda136f12f57326494d2d2f", sums["DBP"]
assert sums["AIDP"] == "c28efe7fc5f554082bdf525babe8fd0ecccd51f8be338cfca3453e5415fb4dc1", sums["AIDP"]
sec = open(os.path.join(here, "section22.sh.in"), encoding="utf-8").read()
for k in ("DBP", "AIDP", "TRX"):
    sec = sec.replace("@@%sSUM@@" % k, sums[k])
sec = sec.replace("@@DBP@@", dbp).replace("@@AIDP@@", aidp).replace("@@TRX@@", trx)
assert "@@" not in sec
s = open(st, encoding="utf-8").read()
anchor = 'echo "== 19. the merge after commit 2,'
assert s.count(anchor) == 1 and "== 22." not in s
s = s.replace(anchor, sec + anchor)
open(st, "w", encoding="utf-8").write(s)
print("section 22 inserted; sums DBP %s AIDP %s TRX %s" % (sums["DBP"], sums["AIDP"], sums["TRX"]))
