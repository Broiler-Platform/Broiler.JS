#!/usr/bin/env bash
# vm-scan.sh <document> <message>: backup-v13.sh's hygiene over the Broiler.VM blob and commit message: no e-mail
# address, no model identifier (MODEL_RE, EMAIL_RE from config-v13.sh by source, never printed) and no secret-shaped
# string (SECRET as backup-v13.sh L37) in the document; the same in the message but for its two exact trailer lines
# (trailers.txt), which must be its last two lines. Counts only. FINAL-SAVE.
set -euo pipefail
. /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/scripts/config-v13.sh
SECRET='(gh[pousr]_[A-Za-z0-9]{20,}|github_pat_[A-Za-z0-9_]{20,}|sk-[A-Za-z0-9_-]{20,}|AKIA[0-9A-Z]{16}|-----BEGIN [A-Z ]*PRIVATE KEY-----|xox[abp]-[A-Za-z0-9-]{10,})'
mapfile -t TR < <(grep . "$TRAILERS_FILE")
doc=$1; msg=$2
printf 'document: email %s model %s secret %s\n' "$(grep -cE -- "$EMAIL_RE" "$doc" || true)" "$(grep -cE -- "$MODEL_RE" "$doc" || true)" "$(grep -cE -- "$SECRET" "$doc" || true)"
body=$(grep -vxF -e "${TR[0]}" -e "${TR[1]}" "$msg" || true)
printf 'message outside the trailers: email %s model %s; secret %s\n' "$(printf '%s\n' "$body" | grep -cE -- "$EMAIL_RE" || true)" "$(printf '%s\n' "$body" | grep -cE -- "$MODEL_RE" || true)" "$(grep -cE -- "$SECRET" "$msg" || true)"
if [ "$(tail -2 "$msg" | head -1)" = "${TR[0]}" ] && [ "$(tail -1 "$msg")" = "${TR[1]}" ] && [ "$(grep -cxF -- "${TR[0]}" "$msg")" = 1 ] && [ "$(grep -cxF -- "${TR[1]}" "$msg")" = 1 ]; then t=last-two-once; else t=NOT-last-two-once; fi
printf 'message trailers: %s\n' "$t"
