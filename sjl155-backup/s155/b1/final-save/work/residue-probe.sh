#!/usr/bin/env bash
# residue-probe.sh <file> <byte offset>: whether MODEL_RE matches "<model>" itself, and the shape of the text around
# <byte offset> with every letter turned into 'a' and every digit into '9' (no identifier is printed). FINAL-SAVE.
set -euo pipefail
. /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/scripts/config-v13.sh
printf '<model>\n' | grep -cE -- "$MODEL_RE" || true
o=$2; s=$(( o > 30 ? o - 30 : 0 ))
dd if="$1" bs=1 skip=$s count=70 status=none | tr 'A-Za-z' 'a' | tr '0-9' '9' | tr '\n' '~'; echo
