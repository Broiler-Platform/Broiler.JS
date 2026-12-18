#!/usr/bin/env bash
# RB-1b verifier harness builder (copy approach, as work/rb1b-harness/mk.sh): a copy of selftest-v13.sh pointed at the
# real scripts, a harness list in $h, the run root under $r (a folder under $V13/selftest/, as config-v13.sh requires),
# run-time fake-shaped trailers in $h (removed after the run); confined, no network, no dotnet.
set -euo pipefail
v13=$1; h=$2; r=$3
python3 -I - "$v13" "$h" "$r" <<'PYEOF'
import sys
v13, h, r = sys.argv[1], sys.argv[2], sys.argv[3]
s = open(v13 + "/scripts/selftest-v13.sh").read()
def rep(s, old, new):
    assert s.count(old) == 1, old; return s.replace(old, new)
s = rep(s, 'HERE=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd -P)', 'HERE=%s/scripts  # verifier harness: the real scripts' % v13)
s = rep(s, 'REAL_TRAILERS=$(dirname "$V13DIR")/b1/notes/trailers.txt', 'REAL_TRAILERS=%s/trailers.txt  # verifier harness: run-time fake-shaped trailers' % h)
s = rep(s, 'REAL_LIST=$V13DIR/scripts-sha256-v13.txt', 'REAL_LIST=%s/list.txt  # verifier harness list' % h)
s = rep(s, 'ROOT=$V13DIR/selftest/run-$(date -u +%Y%m%dT%H%M%SZ)-$$', 'ROOT=%s/run-$(date -u +%%Y%%m%%dT%%H%%M%%SZ)-$$' % r)
s = rep(s, 'mkdir -p "$V13DIR/selftest"; cp "$ROOT/selftest-v13.out" "$V13DIR/selftest/selftest-v13.out"', 'cp "$ROOT/selftest-v13.out" "%s/harness.out"' % h)
open(h + "/harness-selftest.sh", "w").write(s)
PYEOF
for f in "$v13"/scripts/*; do [ -f "$f" ] && sha256sum "$f"; done > "$h/list.txt"
bash -n "$h/harness-selftest.sh"
