import re, sys
p = sys.argv[1]
t = open(p, encoding="utf-8").read()
m = {"M-1": "MS-1", "M-2": "MS-2", "R-1": "RS-1", "R-2": "RS-2", "R-3": "RS-3", "M-3": "MN-1", "M-4": "MN-2",
     "M-5": "MN-3", "R-4": "RN-1", "R-5": "RN-2", "R-6": "RN-3", "S-1": "SN-1", "S-2": "SN-2", "S-3": "SN-3"}
t = re.sub(r"\b([MRS]-[1-6])\b", lambda x: m.get(x.group(1), x.group(1)), t)
for a, b in (("carried with MN-1 (run-step header)", "carried with M-3 (run-step header)"),
             ("Section 3's MN-1 row", "Section 3's M-3 row"),
             ("with MN-1 (the next run-step change)", "with M-3 (the next run-step change)"),
             ("IDs: M = mechanism lens, R = records lens, S = selftest lens, numbered in the review's order.",
              "IDs: MS/MN = mechanism lens should-fix/nit, RS/RN = records lens, SN = selftest lens, numbered in the "
              "review's order (M-3 is the carried run-step header item, not a finding).")):
    assert t.count(a) == 1, a
    t = t.replace(a, b)
assert "S-7" in t and "MS-1" in t
open(p, "w", encoding="utf-8").write(t)
print(len(re.findall(r"\b(?:MS|MN|RS|RN|SN)-[0-9]\b", t)), t.count("M-3"))
