#!/usr/bin/env bash
# hygiene-scan.sh <scan-list.txt (NUL-separated absolute paths)> <out tsv>   (FINAL-SAVE inventory; read only but <out>)
# Applies backup-v13.sh's three hygiene patterns the way its scan() does: MODEL_RE and EMAIL_RE as backup-v13.sh gets
# them (sourced from config-v13.sh through the same file, never printed), SECRET copied verbatim from backup-v13.sh.
# A file whose staged name matches BACKUP_MSG_RE is a message file: its two exact trailer lines ($TRAILERS_FILE) are
# exempt from the e-mail and model checks, as in scan(). Output lines: "<kind>\t<abs path>", kind in model, email,
# secret. Matched text is never printed.
set -euo pipefail
list=${1:?list}; out=${2:?out}
case "$out" in /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/final-save/inventory/*) ;; *) echo "out outside inventory" >&2; exit 2 ;; esac
. /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/scripts/config-v13.sh
SECRET='(gh[pousr]_[A-Za-z0-9]{20,}|github_pat_[A-Za-z0-9_]{20,}|sk-[A-Za-z0-9_-]{20,}|AKIA[0-9A-Z]{16}|-----BEGIN [A-Z ]*PRIVATE KEY-----|xox[abp]-[A-Za-z0-9-]{10,})'
[ -f "$TRAILERS_FILE" ] && [ "$(grep -c . "$TRAILERS_FILE")" = 2 ] || { echo "trailers file must hold two lines" >&2; exit 2; }
mapfile -t TR <<< "$(grep . "$TRAILERS_FILE")"
tmp=$out.tmp; : > "$tmp"
for kind in model email secret; do
  case $kind in model) re=$MODEL_RE ;; email) re=$EMAIL_RE ;; secret) re=$SECRET ;; esac
  rc=0; xargs -0 -n 200 grep -lE -- "$re" < "$list" > "$tmp.$kind" || rc=$?
  [ "$rc" = 0 ] || [ "$rc" = 123 ] || { echo "grep for $kind failed rc $rc" >&2; exit 2; }
done
{
  echo "# hygiene hits $(date -u +%Y-%m-%dT%H:%M:%SZ); patterns: MODEL_RE, EMAIL_RE (config-v13.sh via source), SECRET (backup-v13.sh)"
  while IFS= read -r f; do echo -e "secret\t$f"; done < "$tmp.secret"
  for kind in model email; do
    case $kind in model) re=$MODEL_RE ;; email) re=$EMAIL_RE ;; esac
    while IFS= read -r f; do
      case "$f" in
        /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/*) rel=${f#/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/} ;;
        /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/*) rel=records/${f#/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/} ;;
        *) rel=workflow-scripts/${f#/root/.claude/projects/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/workflows/scripts/} ;;
      esac
      if [[ "$rel" =~ $BACKUP_MSG_RE ]] || [ "$(realpath -m -- "$f")" = "$(realpath -m -- "$TRAILERS_FILE")" ]; then
        body=$(grep -vxF -e "${TR[0]}" -e "${TR[1]}" "$f" || true)
        if printf '%s\n' "$body" | grep -qE -- "$re"; then echo -e "$kind\t$f"; fi
      else
        echo -e "$kind\t$f"
      fi
    done < "$tmp.$kind"
  done
} > "$out"
rm -f "$tmp" "$tmp.model" "$tmp.email" "$tmp.secret"
echo "hits: $(grep -vc '^#' "$out")"
cut -f1 "$out" | grep -v '^#' | sort | uniq -c
