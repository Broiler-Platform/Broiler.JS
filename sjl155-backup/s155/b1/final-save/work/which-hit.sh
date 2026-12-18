#!/usr/bin/env bash
# which-hit.sh <file>...: per file, the count of lines grep -E finds for MODEL_RE, EMAIL_RE and SECRET, and for each
# MODEL_RE/EMAIL_RE grep -o match its byte length and whether Python's re (same pattern) matches that text whole
# (fullmatch) - counts and lengths only, never the text. FINAL-SAVE. cwd sjl-rest2.
set -euo pipefail
. /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/scripts/config-v13.sh
SECRET='(gh[pousr]_[A-Za-z0-9]{20,}|github_pat_[A-Za-z0-9_]{20,}|sk-[A-Za-z0-9_-]{20,}|AKIA[0-9A-Z]{16}|-----BEGIN [A-Z ]*PRIVATE KEY-----|xox[abp]-[A-Za-z0-9-]{10,})'
for f in "$@"; do
  printf '%s: model %s email %s secret %s\n' "$(basename "$f")" "$(grep -cE -- "$MODEL_RE" "$f" || true)" "$(grep -cE -- "$EMAIL_RE" "$f" || true)" "$(grep -cE -- "$SECRET" "$f" || true)"
  for n in MODEL_RE EMAIL_RE; do
    (grep -obaE -- "${!n}" "$f" || true) | P="${!n}" python3 -I -B -c '
import os, re, sys
p = re.compile(os.environ["P"].encode())
for l in sys.stdin.buffer:
    off, _, m = l.rstrip(b"\n").partition(b":")
    print("  '"$n"' at byte", off.decode(), "len", len(m), "python fullmatch", bool(p.fullmatch(m)), "python search", bool(p.search(m)))
'
  done
done
