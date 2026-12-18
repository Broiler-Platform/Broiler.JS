#!/usr/bin/env bash
# mask.sh: runs mask.py with MASK_PAT_M/MASK_PAT_E taken from config-v13.sh (sourced, as backup-v13.sh gets MODEL_RE and
# EMAIL_RE; never printed), then checks every masked copy with grep -cE of both patterns and backup-v13.sh's SECRET
# (counts only). FINAL-SAVE. Run with cwd sjl-rest2.
set -euo pipefail
F=/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/final-save
. /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/scripts/config-v13.sh
SECRET='(gh[pousr]_[A-Za-z0-9]{20,}|github_pat_[A-Za-z0-9_]{20,}|sk-[A-Za-z0-9_-]{20,}|AKIA[0-9A-Z]{16}|-----BEGIN [A-Z ]*PRIVATE KEY-----|xox[abp]-[A-Za-z0-9-]{10,})'
MASK_PAT_M=$MODEL_RE MASK_PAT_E=$EMAIL_RE python3 -I -B $F/work/mask.py $F/inventory/to-mask.tsv $F/masked $F/work/masks.tsv
bad=0
while IFS=$'\t' read -r o s l m rest; do
  case "$o" in '#'*) continue ;; esac
  for re in "$MODEL_RE" "$EMAIL_RE" "$SECRET"; do
    c=$(grep -cE -- "$re" "$F/masked/$m" || true)
    [ "$c" = 0 ] || { echo "HIT $c in $m"; bad=1; }
  done
done < $F/work/masks.tsv
echo "check: $([ $bad = 0 ] && echo all clean || echo hits)"
