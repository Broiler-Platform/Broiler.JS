"""v13 fix 2: the new step-e runner cases renamed 18l -> 18n (18l and 18m were taken by check-ref cases); python3 -I -B rename-18n.py <V13>."""
import sys
v13 = sys.argv[1]
def fix(p, pairs):
    s = open(p, encoding="utf-8").read()
    for old, new, n in pairs:
        assert s.count(old) == n, (p, old, s.count(old)); s = s.replace(old, new)
    open(p, "w", encoding="utf-8").write(s)
fix(v13 + "/scripts/selftest-v13.sh", [("2k, 16a4 and 18l check", "2k, 16a4 and 18n check", 1), ("(2k, 16a4, 18l, 20a)", "(2k, 16a4, 18n, 20a)", 1),
    ("fake/env-runner.txt (18l)", "fake/env-runner.txt (18n)", 1), ('t "18l step e\'s runner', 't "18n step e\'s runner', 4)])
fix(v13 + "/spec-v13.md", [("no `FAKE_TEST_TOKEN` (18l).", "no `FAKE_TEST_TOKEN` (18n).", 1)])
fix(v13 + "/scripts/README.md", [("cases 2k, 16a4, 18l and section 20", "cases 2k, 16a4, 18n and section 20", 1), ("18l at step e's runner", "18n at step e's runner", 1)])
print("ok")
