#!/usr/bin/env bash
# mk.sh (v13 fix 7): the fixer's check of self-test section 25 alone, taken from the real selftest-v13.sh text between
# its "== 25." and "== 19." lines, with the self-test's own helpers (t, has, rc_of, hashf, CS) restated as in sections
# head and 6; ROOT a fresh folder under $V13/selftest (a confinement root), deleted after the run by the caller. Not the
# self-test's pass (the Close phase takes the whole self-test).
set -euo pipefail
V13=/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13
HERE=$V13/scripts
ROOT=$V13/selftest/fix7-harness-$(date -u +%Y%m%dT%H%M%SZ)-$$; mkdir -p "$ROOT"; ROOT=$(cd "$ROOT" && pwd -P)
PASSN=0; FAILN=0
t() { if [ "$2" = "$3" ]; then echo "PASS $1 (expected $2)"; PASSN=$((PASSN + 1)); else echo "FAIL $1 (expected $2, got $3)"; FAILN=$((FAILN + 1)); fi; }
LAST=$ROOT/last.out
rc_of() { local r=0; "$@" > "$LAST" 2>&1 || r=$?; echo "$r"; }
has() { if grep -qE -- "$1" "${2:-$LAST}"; then echo yes; else echo no; fi; }
CS="python3 -I $HERE/check-step-v13.py"
hashf() { ( cd "$1" && find . -type f ! -name hashes.txt -print0 | LC_ALL=C sort -z | xargs -0 sha256sum > hashes.txt ); }
sed -n '/^echo "== 25\. /,/^echo "== 19\. /p' "$HERE/selftest-v13.sh" | sed '$d' > "$ROOT/sec25.sh"
echo "# section 25 text: $(sha256sum "$ROOT/sec25.sh" | cut -d' ' -f1) ($(grep -c . "$ROOT/sec25.sh") lines) from selftest-v13.sh $(sha256sum "$HERE/selftest-v13.sh" | cut -d' ' -f1)"
. "$ROOT/sec25.sh"
echo "$PASSN passed, $FAILN failed"
echo "ROOT $ROOT"
[ "$FAILN" = 0 ]
