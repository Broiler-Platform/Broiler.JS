#!/usr/bin/env bash
# launch-v13.sh (spec 4.1)
#   launch-v13.sh --pin-check
#       B1_LIST_SHA256 = sha256 of the v13 list; sha256sum -c of the list (every entry OK); the pinned test262 tar's
#       sum in Broiler.VM's object store; the Terser lock at REF_BASE and, once recorded, the installed Terser tree's
#       digest; after RB-4, $REF/MANIFEST.sha256 and every $REF/*/hashes.txt. rc 0 or 91; launches nothing.
#   B1_STAGE=<stage> launch-v13.sh <label> <step> <commit40> <out>
#       Refuses a short commit id, an <out> outside the configured roots (confine, spec 1.2 item 10), and an <out> that exists and is not an empty folder (or <out>-35c, or at step c
#       <out>/../c-35c); V13CHECKs prestart, run, wrap and run-step; runs prestart-v13.sh; records the cont list; then
#       starts, detached in its own
#       session, run-v13.sh <label> -- wrap-v13.sh <label> <out> run-step-v13.sh <label> <step> <commit40> <out>, and
#       returns. launch-events.log gets the start line (with the environment interface of spec 1.3), run-v13.sh the
#       "gate passed" line, and the detached launcher the exit line.
set -euo pipefail
HERE=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd -P)
# shellcheck source=lib-v13.sh
. "$HERE/lib-v13.sh"

terser_digest() { ( cd "$1" && find . -type f -print0 | LC_ALL=C sort -z | xargs -0 sha256sum | sha256sum | cut -d' ' -f1 ); }

pin_check() {
  local ok=0 l t
  if [ -z "${B1_LIST_SHA256:-}" ]; then echo "PIN FAIL B1_LIST_SHA256 unset"; ok=1
  elif [ ! -f "$V13_LIST" ] || [ "$(sha "$V13_LIST")" != "$B1_LIST_SHA256" ]; then echo "PIN FAIL $V13_LIST is not B1_LIST_SHA256 $B1_LIST_SHA256"; ok=1
  else
    if l=$(sha256sum -c --quiet "$V13_LIST" 2>&1); then echo "PIN OK v13 list $B1_LIST_SHA256 ($(grep -c . "$V13_LIST") entries)"
    else echo "PIN FAIL v13 list entries: $l"; ok=1; fi
  fi
  t=$( (git -C "$VM" cat-file blob "$VM_COMMIT:$TEST262_TAR_PATH" 2>/dev/null || true) | sha256sum | cut -d' ' -f1)
  if [ "$t" = "$TEST262_TAR_SHA256" ]; then echo "PIN OK test262 tar $t"; else echo "PIN FAIL test262 tar $t"; ok=1; fi
  t=$( (git -C "$REPO" show "$REF_BASE:$TERSER_LOCK_PATH" 2>/dev/null || true) | sha256sum | cut -d' ' -f1)
  if [ "$t" = "$TERSER_LOCK_SHA256" ]; then echo "PIN OK terser lock $t"; else echo "PIN FAIL terser lock $t"; ok=1; fi
  if [ -f "$TERSER_DIGEST_FILE" ] && grep -qE '^[0-9a-f]{64}$' "$TERSER_DIGEST_FILE"; then
    if [ -d "$TERSER_DIR" ] && [ "$(terser_digest "$TERSER_DIR")" = "$(cat "$TERSER_DIGEST_FILE")" ]; then echo "PIN OK terser tree $(cat "$TERSER_DIGEST_FILE")"
    else echo "PIN FAIL terser tree under $TERSER_DIR is not $(cat "$TERSER_DIGEST_FILE")"; ok=1; fi
  else echo "PIN NOTE terser tree digest not recorded yet (an e step refuses until it is)"; fi
  if [ -f "$REF/MANIFEST.sha256" ]; then
    if l=$(cd "$REF" && sha256sum -c --quiet MANIFEST.sha256 2>&1); then echo "PIN OK $REF/MANIFEST.sha256"; else echo "PIN FAIL $REF/MANIFEST.sha256: $l"; ok=1; fi
    for h in "$REF"/*/hashes.txt; do
      [ -f "$h" ] || continue
      if l=$(cd "$(dirname "$h")" && sha256sum -c --quiet hashes.txt 2>&1); then echo "PIN OK $h"; else echo "PIN FAIL $h: $l"; ok=1; fi
    done
  else echo "PIN NOTE no reference manifest yet (before the end of RB-4)"; fi
  if [ "$ok" = 0 ]; then echo "PIN-CHECK rc=0"; return 0; fi
  echo "PIN-CHECK rc=91"; return 91
}

if [ "${1:-}" = "--pin-check" ]; then pin_check; exit $?; fi

if [ "${1:-}" = "--detached" ]; then
  # The detached launcher: its own session (setsid), the run as its child, the start and exit lines.
  shift; label=$1; step=$2; commit=$3; out=$4
  confine "$out" "<out>" || exit 2
  ev=$LOGS/launch-events.log
  set +e
  bash "$HERE/run-v13.sh" "$label" -- bash "$HERE/wrap-v13.sh" "$label" "$out" bash "$HERE/run-step-v13.sh" "$label" "$step" "$commit" "$out" &
  rp=$!
  allow="unset"; [ -n "${A3_ALLOW:-}" ] && allow="$A3_ALLOW $(sha "$A3_ALLOW" 2>/dev/null || echo missing)"
  printf '%s start %s launcher=%s run=%s B1_LIST_SHA256=%s pin=%s step=%s commit=%s out=%s A3_PREV=%s A3_PREV_LABEL=%s A3_A_LABEL=%s A3_ALLOW=%s B1_LABEL=%s B1_COMMIT_ID=%s B1_PROBES=%s B1_DEV_SNIPPETS=%s B1_SNIPPETS=%s PREV_RULE=%s B1PROBE_RULE=%s SNIPPETS_RULE=%s WORK_BASE_RULE=%s MERGE_RULE=%s\n' \
    "$(utc)" "$label" "$$" "$rp" "${B1_LIST_SHA256:-}" "${B1_PIN_RC:-unknown}" "$step" "$commit" "$out" "${A3_PREV:-unset}" "${A3_PREV_LABEL:-unset}" \
    "${A3_A_LABEL:-unset}" "$allow" "${B1_LABEL:-unset}" "${B1_COMMIT_ID:-unset}" "${B1_PROBES:-unset}" "${B1_DEV_SNIPPETS:-unset}" "${B1_SNIPPETS:-unset}" "$PREV_RULE" "$B1PROBE_RULE" \
    "$SNIPPETS_RULE" "$WORK_BASE_RULE" "$MERGE_RULE" >> "$ev"
  wait "$rp"; rc=$?
  printf '%s exit %s rc=%s\n' "$(utc)" "$label" "$rc" >> "$ev"
  exit "$rc"
fi

[ $# -eq 4 ] || die "usage: B1_STAGE=<stage> launch-v13.sh <label> <step> <commit40> <out> | --pin-check"
label=$1; step=$2; commit=$3; out=$4
stage=${B1_STAGE:?B1_STAGE (the stage name in running-stages.txt) must be set}
is_hex40 "$commit" || die "refused: commit '$commit' is not a full 40-hex id"
case " $STEPS_ALL dev " in *" $step "*) ;; *) die "unknown step $step" ;; esac
[[ "$out" == /* ]] || die "out must be absolute"
confine "$out" "<out>" || exit 2   # spec 1.2 item 10: under $S/b1, $REF, $REF-verify or $V13/selftest, no symlink below
[[ "$label" =~ ^[A-Za-z0-9._-]+$ ]] || die "label: letters, digits, . _ - only"
[ -n "${B1_LIST_SHA256:-}" ] || { echo "refused: B1_LIST_SHA256 unset" >&2; exit 91; }
# a finished step's folder is never reused (wrap-v13.sh refuses too, before its first write)
if [ -e "$out" ] && { [ ! -d "$out" ] || [ -n "$(find "$out" -mindepth 1 -maxdepth 1 -print -quit)" ]; }; then die "refused: $out exists and is not an empty folder"; fi
[ ! -e "$out-35c" ] || die "refused: $out-35c exists"
[ "$step" != c ] || [ ! -e "$(dirname "$out")/c-35c" ] || die "refused: $(dirname "$out")/c-35c exists"
for f in prestart-v13.sh run-v13.sh wrap-v13.sh run-step-v13.sh; do v13c "$HERE/$f" || { echo "refused: V13CHECK FAIL for $f" >&2; exit 91; }; done

set +e
bash "$HERE/prestart-v13.sh" "$stage" "$label" "$commit" "$step"; prc=$?
set -e
[ "$prc" = 0 ] || { echo "prestart refused (rc $prc), see $NOTES/notes/$stage-prestart.log" >&2; exit "$prc"; }
B1_PIN_RC=$(sed -n 's/^pin-check: .*PIN-CHECK rc=\([0-9]*\).*/\1/p' "$NOTES/notes/$stage-prestart.log" | tail -1)
export B1_PIN_RC=${B1_PIN_RC:-unknown}
cont_record
mkdir -p "$LOGS"
setsid bash "$HERE/launch-v13.sh" --detached "$label" "$step" "$commit" "$out" > "$LOGS/$label.launcher.txt" 2>&1 < /dev/null &
echo "launched $label (detached launcher pid $!); wait for '<UTC> exit $label rc=<n>' in $LOGS/launch-events.log"
