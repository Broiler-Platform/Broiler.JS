#!/usr/bin/env bash
# v13-fix4 harness builder: a PART of scripts/selftest-v13.sh pointed at the real scripts and the real (rebuilt) v13 list,
# its run root under <h> (inside $V13/selftest/), its transcript copied to <h>/harness.out. It keeps only: the setup (to
# section 1's header), the helpers xl, CS and hashf, section 16's trx fixtures and prelude (to idfile), section 18's
# prelude with 18a, 18b and 18c (the reference folders a and b section 22's step b reads; 18c for 20a's runner line), section 22 (v13 fix 4), section
# 20 (no planted value) and the end. It leaves out every section that calls launch-v13.sh or run-v13.sh (1h, 2, 5j, 17a
# among them): the fix's brief forbade any launch or run-v13 call. Fake dotnet, no network. Not the self-test pass 87a
# requires: the whole self-test is taken again for the new list by the session.
set -euo pipefail
v13=$1; h=$2
python3 -I -B - "$v13" "$h" <<'PYEOF'
import sys
v13, h = sys.argv[1], sys.argv[2]
s = open(v13 + "/scripts/selftest-v13.sh", encoding="utf-8").read()
def cut(a, b, incl_b=False):
    i = s.index(a); j = s.index(b, i)
    if incl_b:
        j = s.index("\n", j) + 1
    return s[i:j]
def line(prefix):
    i = s.index("\n" + prefix) + 1; return s[i:s.index("\n", i) + 1]
head = s[:s.index('echo "== 1. lists and hashes"')]
head = head.replace('HERE=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd -P)', 'HERE=%s/scripts  # fix4 harness: the real scripts' % v13, 1)
head = head.replace('ROOT=$V13DIR/selftest/run-$(date -u +%Y%m%dT%H%M%SZ)-$$', 'ROOT=%s/run-$(date -u +%%Y%%m%%dT%%H%%M%%SZ)-$$' % h, 1)
assert "fix4 harness" in head and h in head
helpers = line("xl() {") + line('CS="python3 -I $HERE/check-step-v13.py"') + line("hashf() {")
s16 = cut('python3 -I - "$ROOT/fake/trx" "Broiler.JavaScript.Compiler.Tests.DeclarationDenseSourceTests', 'idfile() {', True)
s18 = cut('echo "== 18. steps a, b and e', 'X6=$(git -C', False)
s22 = cut('echo "== 22. v13 fix 4', 'echo "== 19. the merge', False)
s20 = cut('echo "== 20. no planted secret', 'echo "== 21. every python3', False)
tail = s[s.index("if list_check && "):]
old = 'mkdir -p "$V13DIR/selftest"; cp "$ROOT/selftest-v13.out" "$V13DIR/selftest/selftest-v13.out"'
assert tail.count(old) == 1
tail = tail.replace(old, 'cp "$ROOT/selftest-v13.out" "%s/harness.out"' % h)
body = head + helpers + 'echo "== 16 (prelude only: trx fixtures, WR, the step-c list, idfile)"\n' + s16 + s18 + \
       'unset SELFTEST_STOP_AFTER_HEAD_ENV SELFTEST_STEPS_ALL_ENV\n' + s22 + s20 + tail
for bad in ('launch-v13.sh" ', 'run-v13.sh" ', '"$HERE/run-v13.sh"', '"$HERE/launch-v13.sh"'):
    assert bad not in body.replace('"$HERE/run-step-v13.sh"', ''), bad
open(h + "/harness-selftest.sh", "w", encoding="utf-8").write(body)
PYEOF
bash -n "$h/harness-selftest.sh"
echo "built $h/harness-selftest.sh"
