#!/usr/bin/env bash
# RB-1b harness builder: a copy of selftest-v13.sh pointed at the real scripts, a harness list, a root under
# $V13/selftest/rb1b-harness/ and run-time fake-shaped trailers there (removed after the run); confined, no network.
set -euo pipefail
v13=$1; h=$2
python3 -I - "$v13" "$h" <<'PYEOF'
import sys
v13, h = sys.argv[1], sys.argv[2]
s = open(v13 + "/scripts/selftest-v13.sh").read()
def rep(s, old, new):
    assert s.count(old) == 1, old; return s.replace(old, new)
s = rep(s, 'HERE=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd -P)', 'HERE=%s/scripts  # rb1b harness: the real scripts' % v13)
s = rep(s, 'REAL_TRAILERS=$(dirname "$V13DIR")/b1/notes/trailers.txt', 'REAL_TRAILERS=%s/trailers.txt  # rb1b harness: run-time fake-shaped trailers, removed after the run' % h)
s = rep(s, 'REAL_LIST=$V13DIR/scripts-sha256-v13.txt', 'REAL_LIST=%s/list.txt  # rb1b harness list' % h)
s = rep(s, 'ROOT=$V13DIR/selftest/run-$(date -u +%Y%m%dT%H%M%SZ)-$$', 'ROOT=%s/run-$(date -u +%%Y%%m%%dT%%H%%M%%SZ)-$$' % h)
s = rep(s, 'mkdir -p "$V13DIR/selftest"; cp "$ROOT/selftest-v13.out" "$V13DIR/selftest/selftest-v13.out"', 'cp "$ROOT/selftest-v13.out" "%s/harness.out"' % h)
open(h + "/harness-selftest.sh", "w").write(s)
PYEOF
for f in "$v13"/scripts/*; do [ -f "$f" ] && sha256sum "$f"; done > "$h/list.txt"
bash -n "$h/harness-selftest.sh"
