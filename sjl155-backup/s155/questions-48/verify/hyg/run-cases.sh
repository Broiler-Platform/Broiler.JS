#!/usr/bin/env bash
# Hygiene harness: byte copies of backup-v13.sh and msgcheck-v13.sh, run --no-push (nothing made or pushed), on
# throw-away case folders; identifiers and addresses are assembled at run time and every case folder is removed after.
set -uo pipefail
H=/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/questions-48/verify/hyg
R=/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2
AT="@"; V="Cl""aude"; F="Op""us"; ADDR="noreply""@""anthropic"".com"
T1="Co-Authored-By: $V $F 5.5 <$ADDR>"
T2="$V-Session: https://claude.ai/code/session_01EvynDJNoDfZb8zqpgEWykW"
trap 'rm -rf "$H/case"' EXIT
setup() { rm -rf "$H/case"; mkdir -p "$H/case/src/records"; printf '%s\n%s\n' "$T1" "$T2" > "$H/case/trailers.txt"
  cp "$R/common-rules-1118-reconstructed.md" "$R/b1-replan-draft.md" "$R/loss-inventory.md" "$H/case/src/records/"
  printf 'SJL-15: B-1 redo, commit 1 (parse with the model on)\n\nBody line naming the change and the readings (h) and (i).\n\n%s\n%s\n' "$T1" "$T2" > "$H/case/message-real.txt"; }
run() { local name=$1 want=$2 out rc; out=$(HYG_SRC="$H/case/src" bash "$H/bin/backup-v13.sh" "$H/case/message-real.txt" --no-push 2>&1); rc=$?
  local got=pass; [ $rc = 0 ] && grep -q 'hygiene OK' <<<"$out" || got=fail
  if [ "$got" = "$want" ]; then echo "CASE $name expect=$want got=$got rc=$rc OK"; else echo "CASE $name expect=$want got=$got rc=$rc MISMATCH"; fi
  grep -E 'HYGIENE FAIL|hygiene OK|nothing made' <<<"$out" | sed 's/^/    /'; }
setup; grep -c '/tmp/claude-0/' "$H"/case/src/records/* | sed 's/^/  scratch-path lines: /'
run real-message+records-with-scratch-paths pass
setup; printf 'built by %s-%s-5-5 today\n' "${V,,}" "${F,,}" >> "$H/case/src/records/loss-inventory.md"; run planted-model-id-in-records fail
setup; printf 'note: %s 3.7 answered\n' "$V" >> "$H/case/src/records/b1-replan-draft.md"; run planted-vendor-version-in-records fail
setup; printf 'ask someone.else%sexample.org\n' "$AT" >> "$H/case/src/records/b1-replan-draft.md"; run planted-other-email-in-records fail
setup; printf 'mail %s\n' "$ADDR" >> "$H/case/src/records/b1-replan-draft.md"; run planted-user-email-in-records fail
setup; printf '%s\n' "$T1" >> "$H/case/src/records/loss-inventory.md"; run trailer-line-in-non-message-file fail
setup; sed -i "2a Made with $V $F." "$H/case/message-real.txt"; run planted-model-id-in-message-body fail
setup; sed -i "2a Contact x.y$AT""example.net" "$H/case/message-real.txt"; run planted-email-in-message-body fail
setup; mkdir -p "$H/case/src/msgs"; cp "$H/case/message-real.txt" "$H/case/src/msgs/message-commit-1.txt"; run named-message-file-in-src-with-trailers pass
