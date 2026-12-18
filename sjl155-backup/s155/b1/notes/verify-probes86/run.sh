#!/bin/bash
# verifier's run: run_probes.sh js mode's loop, node v22 in place of dotnet; args <probes file> <out dir>
set -u
V=$(cd "$(dirname "$0")" && pwd); P=$1; OUT=$2; mkdir -p "$OUT"
clean() { local u=() v; for v in $(compgen -e); do case $v in LANG|LANGUAGE|LC_*|BROILER_*) u+=(-u "$v");; esac; done; env ${u[@]+"${u[@]}"} TZ=UTC NODE_DISABLE_COMPILE_CACHE=1 "$@"; }
grep '^tt(' "$P" | while IFS= read -r line; do
  id=$(printf '%s' "$line" | sed -E 's/^tt\("([^"]+)".*/\1/')
  cat "$V/prelude.js" > "$OUT/one.js"; printf '%s\n' "$line" >> "$OUT/one.js"; cat "$V/epilogue.js" >> "$OUT/one.js"
  ( cd "$OUT" && clean timeout 60 /opt/node22/bin/node "$V/host.js" one.js 2>&1 ); rc=$?
  [ "$rc" = 124 ] && printf '%s => TIMEOUT after 60 s\n' "$id"
  printf '# %s exit=%s\n' "$id" "$rc"
done > "$OUT/transcript.txt"; rm -f "$OUT/one.js"
