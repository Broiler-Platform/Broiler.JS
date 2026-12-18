#!/usr/bin/env bash
# cont-batch.sh <paths file> <batch description>: FINAL-SAVE's cont batch in the form of the earlier stages' batches.
# Before: gated.txt read, every path present and not listed, pair lib+lib then cont-check. The batch: one '# batch <UTC>
# <description>' line, then sha256sum of each absolute path. After: pair lib+lib then cont-check; HASHCHECK of every
# entry, each after its pair lib+lib. B1_LIST_SHA256 must be exported by the caller.
set -euo pipefail
S=/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155; V=$S/v13/scripts; L=$V/lib-v13.sh
C=$S/b1/scripts/scripts-sha256-cont.txt; A=$S/b1/notes/actions-v13.log
paths=${1:?paths}; desc=${2:?description}
grep -qx 'none 2026-12-17T20:21:40Z' $S/b1/logs-v13/gated.txt
while IFS= read -r p; do test -f "$p"; [ "$(awk -v p="$p" '{r=$0; sub(/^[0-9a-f]{64}  \*?/, "", r); if (r==p) c++} END{print c+0}' $C)" = 0 ]; done < "$paths"
a0=$(wc -l < $A)
bash $L v13c $L; bash $L v13c $L; bash $L cont-check
t=$(date -u +%Y-%m-%dT%H:%M:%SZ)
c0=$(wc -l < $C)
{ printf '# batch %s %s\n' "$t" "$desc"; while IFS= read -r p; do sha256sum "$p"; done < "$paths"; } >> $C
c1=$(wc -l < $C)
bash $L v13c $L; bash $L v13c $L; bash $L cont-check
ok=0; n=0
while IFS= read -r p; do n=$((n+1)); bash $L v13c $L; bash $L v13c $L; bash $L hc "$p" && ok=$((ok+1)); done < "$paths"
a1=$(wc -l < $A)
echo "batch $t cont lines $((c0+1))-$c1 HASHCHECK OK $ok of $n actions-v13.log L$((a0+1))-L$a1"
awk -v s=$((a0+1)) 'NR>=s{print $1, $NF}' $A | sort | uniq -c
