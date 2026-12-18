#!/usr/bin/env bash
# v13-fix4: the check-step cases of self-test section 22 (22g-22m), taken on the same copied ref-c results with the
# pre-fix check-step-v13.py (work/pre-fix-4, list 62c97c31) and with the fixed one, side by side. Both copies are placed
# in one scratch folder <d>/v13/scripts/ so that check-step's confinement (roots derived from its own folder) accepts
# outputs under <d>/b1; nothing outside <d> is written. python3 -I only; no dotnet, no network. A fixer's
# demonstration that section 22's cases reproduce the defects, not a self-test pass.
# usage: demo-prefix.sh <v13> <d>
set -euo pipefail
v13=$1; d=$2
[ ! -e "$d" ] || { echo "demo: $d exists" >&2; exit 2; }
mkdir -p "$d/v13/scripts" "$d/b1"
cp "$v13/work/pre-fix-4/scripts/check-step-v13.py" "$d/v13/scripts/check-step-v13-prefix.py"
cp "$v13/scripts/check-step-v13.py" "$d/v13/scripts/check-step-v13-fixed.py"
tab=$v13/work/fix4-edit/fix4-fixture-trx.tsv
# the same generator section 22 writes (taken from it, so the folders are the self-test's)
python3 -I - "$v13/scripts/selftest-v13.sh" "$d/mk22.py" <<'PY'
import sys
s = open(sys.argv[1], encoding="utf-8").read()
a = s.index('cat > "$ROOT/mk22.py" <<\'PY\'\n') ; a = s.index("\n", a) + 1
b = s.index("\nPY\n", a)
open(sys.argv[2], "w", encoding="utf-8").write(s[a:b] + "\n")
PY
hashf() { ( cd "$1" && find . -type f ! -name hashes.txt -print0 | LC_ALL=C sort -z | xargs -0 sha256sum > hashes.txt ); }
for v in prefix fixed; do
  F=$d/b1/$v; CS="python3 -I $d/v13/scripts/check-step-v13-$v.py"
  M22() { python3 -I "$d/mk22.py" "$tab" "$F/$1/trx" "${@:2}"; }
  M22 ref; M22 now; M22 ref-o set:R1:1:Failed; M22 now-o set:R1:2:Failed; M22 rr only:R1,R4; M22 rr-all
  python3 -I - "$F/b" <<'PY'
import gzip, os, sys
d = sys.argv[1]; os.makedirs(d, exist_ok=True)
lines = ["#% format\tparse-corpus\t1", "#% rows\t1", "#% for-loop-pass\tfound: x", "id\tvariant\tslot\tparse\tparser-sha256\tpass\tpass-sha256",
         "\t".join(["J1", "strict", "1", "accepted", "a" * 64, "prepared", "a" * 64]), "#% end\t1"]
with gzip.open(os.path.join(d, "parse-corpus-d1.tsv.gz"), "wt", encoding="utf-8") as f:
    f.write("\n".join(lines) + "\n")
PY
  M22 b only:R5
  r() { local x=0; $CS check --step "$1" --dir "$F/$2" "${@:3}" > /dev/null 2>&1 || x=$?; echo "$x"; }
  echo "== $v ($(sha256sum "$d/v13/scripts/check-step-v13-$v.py" | cut -c1-8))"
  g=$(r c ref --reference); echo "22g reference mode on ref-c's results: rc $g, REFSTOP $(grep -c '^REFSTOP ' "$F/ref/check-step.txt" || true)"
  hashf "$F/ref"
  h=$(r c now --ref "$F/ref" --prev-is-ref); echo "22h the same results at a commit: rc $h, STOP $(grep -c '^STOP ' "$F/now/check-step.txt" || true), rows read absent $(grep -c '<absent>' "$F/now/check-step.txt" || true)"
  i=$(r c ref-o --reference); hashf "$F/ref-o"
  io=$(r c now-o --ref "$F/ref-o" --prev-is-ref); echo "22i one of R1's results failed (ref) vs the other document order (now): ref rc $i, now rc $io, STOP $(grep -c '^STOP ' "$F/now-o/check-step.txt" || true)"
  l=$(r c-35c rr --reference --rerun-keys-only --overlay-base "$F/ref-o" --expect-keys "$F/ref-o/check-stops.tsv"); echo "22l the 35c rerun overlaid: rc $l, rows base $(grep -c . "$F/ref-o/rows.tsv") overlaid $(grep -c . "$F/rr/rows.tsv" 2>/dev/null || echo none)"
  la=$(r c-35c rr-all --reference --rerun-keys-only --overlay-base "$F/ref-o" --expect-keys "$F/ref-o/check-stops.tsv"); echo "22l' a rerun of every result (as ref-c's c-35c reran every stopped method): rc $la, rows base $(grep -c . "$F/ref-o/rows.tsv") overlaid $(grep -c . "$F/rr-all/rows.tsv" 2>/dev/null || echo none)"
  m=$(r b b --reference); echo "22m step b reference mode, R5's two passed results: rc $m, REFSTOP $(grep -c '^REFSTOP ' "$F/b/check-step.txt" || true)"
done
