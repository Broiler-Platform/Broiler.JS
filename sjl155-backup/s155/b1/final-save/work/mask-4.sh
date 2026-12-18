#!/usr/bin/env bash
# mask-4.sh: backup 4 (ruling (cx)) form of mask.sh: runs mask.py over work/to-mask-4.tsv (one row: s155/final-save-wf-output.md)
# into the masked root, out work/masks-4.tsv, with MASK_PAT_M/MASK_PAT_E taken from config-v13.sh (sourced; never
# printed); then grep -cE of MODEL_RE, EMAIL_RE and backup-v13.sh's SECRET over the copy (counts only). Run with cwd
# sjl-rest2, after a V13CHECK pair lib+config-v13.sh.
set -euo pipefail
F=/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/final-save
. /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/scripts/config-v13.sh
SECRET='(gh[pousr]_[A-Za-z0-9]{20,}|github_pat_[A-Za-z0-9_]{20,}|sk-[A-Za-z0-9_-]{20,}|AKIA[0-9A-Z]{16}|-----BEGIN [A-Z ]*PRIVATE KEY-----|xox[abp]-[A-Za-z0-9-]{10,})'
MASK_PAT_M=$MODEL_RE MASK_PAT_E=$EMAIL_RE python3 -I -B $F/work/mask.py $F/work/to-mask-4.tsv $F/masked $F/work/masks-4.tsv
while IFS=$'\t' read -r o s l m rest; do
  case "$o" in '#'*) continue ;; esac
  printf 'check %s model %s email %s secret %s\n' "$m" "$(grep -cE -- "$MODEL_RE" "$F/masked/$m" || true)" \
    "$(grep -cE -- "$EMAIL_RE" "$F/masked/$m" || true)" "$(grep -cE -- "$SECRET" "$F/masked/$m" || true)"
done < $F/work/masks-4.tsv
