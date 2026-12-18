#!/usr/bin/env bash
# scan-new.sh <paths file (one absolute path a line)>: backup-v13.sh's three hygiene patterns over the listed files
# (MODEL_RE, EMAIL_RE and BACKUP_MSG_RE from config-v13.sh by source, never printed; SECRET as backup-v13.sh L37). A file
# whose path relative to sjl-rest2 matches BACKUP_MSG_RE has its two exact trailer lines exempt, as in scan(). Prints
# "<kind>\t<path>" per hit and a count; never the matched text. FINAL-SAVE.
set -euo pipefail
R=/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2
. $R/s155/v13/scripts/config-v13.sh
SECRET='(gh[pousr]_[A-Za-z0-9]{20,}|github_pat_[A-Za-z0-9_]{20,}|sk-[A-Za-z0-9_-]{20,}|AKIA[0-9A-Z]{16}|-----BEGIN [A-Z ]*PRIVATE KEY-----|xox[abp]-[A-Za-z0-9-]{10,})'
mapfile -t TR < <(grep . "$TRAILERS_FILE")
n=0
while IFS= read -r f; do
  rel=${f#"$R"/}
  if grep -qE -- "$SECRET" "$f"; then printf 'secret\t%s\n' "$f"; n=$((n+1)); fi
  if [[ "$rel" =~ $BACKUP_MSG_RE ]]; then body=$(grep -vxF -e "${TR[0]}" -e "${TR[1]}" "$f" || true); else body=$(cat "$f"); fi
  if printf '%s\n' "$body" | grep -qE -- "$EMAIL_RE"; then printf 'email\t%s\n' "$f"; n=$((n+1)); fi
  if printf '%s\n' "$body" | grep -qE -- "$MODEL_RE"; then printf 'model\t%s\n' "$f"; n=$((n+1)); fi
done < "${1:?paths}"
echo "hits $n"
