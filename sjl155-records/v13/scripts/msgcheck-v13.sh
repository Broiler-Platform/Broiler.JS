#!/usr/bin/env bash
# msgcheck-v13.sh <message file> [<trailers file>] [--records <records file> --quoted <quoted-lines file>]
# Spec 5.7 (RECOVERED report L129-133, L339; TRANSCRIPT L161). Over the commit message:
#   (1) the subject (line 1) starts "SJL-15: ";
#   (2) the two trailers exactly as carried (<trailers file>, default $TRAILERS_FILE: two lines), each once, as the last
#       two lines, after a blank line;
#   (3) no model identifier on any other line;
#   (4) no ".cs:N" and no scratch path (b1/, logs-v13, scratchpad, sjl-rest, /tmp/claude); step and development
#       labels (dev-..., c-35c) are reported on an INFO line only, which never changes rc (carry-forward 42);
#   (5) every line of <quoted-lines file> appears exactly once in the message and is cmp-equal to exactly one line of
#       <records file> (79a's line was checked so in v12).
# Prints one line per check; rc 0 only if all hold.
set -euo pipefail
HERE=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd -P)
# shellcheck source=lib-v13.sh
. "$HERE/lib-v13.sh"
msg=${1:?message file}; shift
tr_file=$TRAILERS_FILE; records=""; quoted=""
if [ $# -gt 0 ] && [ "${1#--}" = "$1" ]; then tr_file=$1; shift; fi
while [ $# -gt 0 ]; do
  case "$1" in --records) records=$2; shift 2 ;; --quoted) quoted=$2; shift 2 ;; *) die "unknown option $1" ;; esac
done
[ -f "$tr_file" ] && [ "$(grep -c . "$tr_file")" = 2 ] || die "trailers file $tr_file must hold exactly two lines"
rc=0
ok() { echo "OK   $*"; }
ko() { echo "FAIL $*"; rc=1; }
mapfile -t M < "$msg"
mapfile -t T < <(grep . "$tr_file")
n=${#M[@]}
[[ "${M[0]:-}" == "SJL-15: "* ]] && ok "(1) subject starts 'SJL-15: '" || ko "(1) subject '${M[0]:-}'"
if [ "$n" -ge 4 ] && [ "${M[n-2]}" = "${T[0]}" ] && [ "${M[n-1]}" = "${T[1]}" ] && [ -z "${M[n-3]}" ] \
   && [ "$(grep -cxF -- "${T[0]}" "$msg")" = 1 ] && [ "$(grep -cxF -- "${T[1]}" "$msg")" = 1 ]; then ok "(2) the two trailers, last, once each, after a blank line"
else ko "(2) the trailers are not the last two lines exactly as carried, once each, after a blank line"; fi
body=$(head -n $((n > 2 ? n - 2 : 0)) "$msg")
# MODEL_RE from config-v13.sh (anchored on model-name tokens); only line numbers are printed, never the text
h=$(printf '%s\n' "$body" | grep -nE -- "$MODEL_RE" | cut -d: -f1 | tr '\n' ' ' || true)
[ -z "$h" ] && ok "(3) no model identifier outside the trailers" || ko "(3) a model identifier on line(s) $h"
PATHS='\.cs:[0-9]|b1/|logs-v13|scratchpad|sjl-rest|/tmp/claude'
h=$(printf '%s\n' "$body" | grep -nE -- "$PATHS" || true)
[ -z "$h" ] && ok "(4) no .cs:N or scratch path" || ko "(4) $h"
LABELS='(^|[^A-Za-z0-9_])(dev-[0-9a-z]|c-35c)'
h=$(printf '%s\n' "$body" | grep -nE -- "$LABELS" || true)
[ -z "$h" ] && echo "INFO labels: none" || echo "INFO labels (for information only, carry-forward 42): $(echo "$h" | tr '\n' ' ')"
if [ -n "$quoted" ]; then
  [ -f "$records" ] || die "--quoted needs --records"
  while IFS= read -r q; do
    [ -n "$q" ] || continue
    a=$(grep -cxF -- "$q" "$msg" || true); b=$(grep -cxF -- "$q" "$records" || true)
    if [ "$a" = 1 ] && [ "$b" = 1 ]; then ok "(5) quoted line once in the message, once in the records: ${q:0:60}..."
    else ko "(5) quoted line in the message $a time(s), in the records $b time(s): ${q:0:60}..."; fi
  done < "$quoted"
else ok "(5) no quoted records line given"; fi
echo "msgcheck rc=$rc"
exit $rc
