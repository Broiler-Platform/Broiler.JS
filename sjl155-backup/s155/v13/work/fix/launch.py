EDITS = [
(r'''#       Refuses a short commit id; runs prestart-v13.sh; records the cont list; then starts, detached in its own''',
 r'''#       Refuses a short commit id, and an <out> that exists and is not an empty folder (or <out>-35c, or at step c
#       <out>/../c-35c); V13CHECKs prestart, run, wrap and run-step; runs prestart-v13.sh; records the cont list; then
#       starts, detached in its own'''),
(r'''  printf '%s start %s launcher=%s run=%s B1_LIST_SHA256=%s pin=ok step=%s commit=%s out=%s A3_PREV=%s A3_PREV_LABEL=%s A3_A_LABEL=%s A3_ALLOW=%s B1_LABEL=%s B1_COMMIT_ID=%s B1_PROBES=%s B1_DEV_SNIPPETS=%s PREV_RULE=%s\n' \
    "$(utc)" "$label" "$$" "$rp" "${B1_LIST_SHA256:-}" "$step" "$commit" "$out" "${A3_PREV:-unset}" "${A3_PREV_LABEL:-unset}" \
    "${A3_A_LABEL:-unset}" "$allow" "${B1_LABEL:-unset}" "${B1_COMMIT_ID:-unset}" "${B1_PROBES:-unset}" "${B1_DEV_SNIPPETS:-unset}" "$PREV_RULE" >> "$ev"''',
 r'''  printf '%s start %s launcher=%s run=%s B1_LIST_SHA256=%s pin=%s step=%s commit=%s out=%s A3_PREV=%s A3_PREV_LABEL=%s A3_A_LABEL=%s A3_ALLOW=%s B1_LABEL=%s B1_COMMIT_ID=%s B1_PROBES=%s B1_DEV_SNIPPETS=%s PREV_RULE=%s B1PROBE_RULE=%s\n' \
    "$(utc)" "$label" "$$" "$rp" "${B1_LIST_SHA256:-}" "${B1_PIN_RC:-unknown}" "$step" "$commit" "$out" "${A3_PREV:-unset}" "${A3_PREV_LABEL:-unset}" \
    "${A3_A_LABEL:-unset}" "$allow" "${B1_LABEL:-unset}" "${B1_COMMIT_ID:-unset}" "${B1_PROBES:-unset}" "${B1_DEV_SNIPPETS:-unset}" "$PREV_RULE" "$B1PROBE_RULE" >> "$ev"'''),
(r'''[ -n "${B1_LIST_SHA256:-}" ] || { echo "refused: B1_LIST_SHA256 unset" >&2; exit 91; }

set +e
bash "$HERE/prestart-v13.sh" "$stage" "$label" "$commit"; prc=$?
set -e
[ "$prc" = 0 ] || { echo "prestart refused (rc $prc), see $NOTES/notes/$stage-prestart.log" >&2; exit "$prc"; }
cont_record
mkdir -p "$LOGS"
setsid bash "$HERE/launch-v13.sh" --detached "$label" "$step" "$commit" "$out" > "$LOGS/$label.launcher.txt" 2>&1 < /dev/null &''',
 r'''[ -n "${B1_LIST_SHA256:-}" ] || { echo "refused: B1_LIST_SHA256 unset" >&2; exit 91; }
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
setsid bash "$HERE/launch-v13.sh" --detached "$label" "$step" "$commit" "$out" > "$LOGS/$label.launcher.txt" 2>&1 < /dev/null &'''),
]
