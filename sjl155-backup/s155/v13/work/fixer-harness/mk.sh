#!/usr/bin/env bash
# fixer harness builder: a copy of selftest-v13.sh pointed at the real scripts and a harness list (all under selftest/)
set -euo pipefail
v13=$1; h=$2
python3 - "$v13" "$h" <<'PYEOF'
import sys
v13, h = sys.argv[1], sys.argv[2]
s = open(v13 + "/scripts/selftest-v13.sh").read()
def rep(s, old, new):
    assert s.count(old)==1, old; return s.replace(old,new)
s = rep(s, 'HERE=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd -P)', 'HERE=%s/scripts  # fixer harness: the real scripts' % v13)
s = rep(s, 'REAL_LIST=$V13DIR/scripts-sha256-v13.txt', 'REAL_LIST=%s/list.txt  # fixer harness list' % h)
s = rep(s, 'ROOT=$V13DIR/selftest/run-$(date -u +%Y%m%dT%H%M%SZ)-$$', 'ROOT=%s/run-$(date -u +%%Y%%m%%dT%%H%%M%%SZ)-$$' % h)
s = rep(s, 'mkdir -p "$V13DIR/selftest"; cp "$ROOT/selftest-v13.out" "$V13DIR/selftest/selftest-v13.out"', 'cp "$ROOT/selftest-v13.out" "%s/harness.out"' % h)
open(h + "/harness-selftest.sh", "w").write(s)
PYEOF
for f in "$v13"/scripts/*; do [ -f "$f" ] && sha256sum "$f"; done > "$h/list.txt"
bash -n "$h/harness-selftest.sh"
