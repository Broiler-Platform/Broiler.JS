#!/usr/bin/env bash
# cleanup-v13.sh (spec 4.8): between steps only (refuses while gated.txt is not "none").
#   cleanup-v13.sh --plan [--kept <label>]   prints what it would remove; removes nothing
#   cleanup-v13.sh                           removes $BUILD and $SUITE (after each step)
#   cleanup-v13.sh --kept <label>            removes $BUILD/<label>, a build kept after a stop, and nothing else
# It removes only $BUILD, $SUITE or a folder directly under $BUILD, after resolving each path; it refuses anything
# else, and never touches $WT, $REPO, $VM, $S or $REF.
set -euo pipefail
HERE=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd -P)
# shellcheck source=lib-v13.sh
. "$HERE/lib-v13.sh"

plan=0; kept=""
while [ $# -gt 0 ]; do
  case "$1" in
    --plan) plan=1; shift ;;
    --kept) kept=${2:?label}; shift 2 ;;
    *) die "usage: cleanup-v13.sh [--plan] [--kept <label>]" ;;
  esac
done
[ -z "$kept" ] || [[ "$kept" =~ ^[A-Za-z0-9._-]+$ ]] || die "label $kept: letters, digits, . _ - only"

safe() { # safe <path>: resolved, and one of the allowed targets
  local p r
  p=$1; r=$(realpath -m -- "$p")
  case "$r" in /|/home|/home/user|/dev/shm|/tmp|"") echo "REFUSED $p (resolves to $r)"; return 1 ;; esac
  for f in "$WT" "$REPO" "$VM" "$S" "$REF"; do
    local rf; rf=$(realpath -m -- "$f")
    case "$r/" in "$rf"/*) echo "REFUSED $p (inside $f)"; return 1 ;; esac
    case "$rf/" in "$r"/*) echo "REFUSED $p (contains $f)"; return 1 ;; esac
  done
  local b s; b=$(realpath -m -- "$BUILD"); s=$(realpath -m -- "$SUITE")
  if [ "$r" = "$b" ] || [ "$r" = "$s" ] || [ "$(dirname "$r")" = "$b" ]; then echo "$r"; return 0; fi
  echo "REFUSED $p (not $BUILD, $SUITE or a folder directly under $BUILD)"; return 1
}

if [ -n "$kept" ]; then targets=("$BUILD/$kept"); else targets=("$BUILD" "$SUITE"); fi
g=$(cat "$LOGS/gated.txt" 2>/dev/null || echo none)
if [ "$plan" = 0 ]; then case "$g" in none*) ;; *) die "refused: a gated run holds the lock (gated.txt: $g)" ;; esac; fi
rc=0
for t in "${targets[@]}"; do
  if r=$(safe "$t"); then
    if [ -e "$r" ]; then sz=$(du -sm "$r" | cut -f1); else sz=0; fi
    if [ "$plan" = 1 ]; then echo "would remove $r ($sz MiB)"
    elif [ -e "$r" ]; then rm -rf --one-file-system -- "$r"; echo "removed $r ($sz MiB); free now $(free_mib "$HOME_FS") MiB"
    else echo "absent $r"; fi
  else echo "$r"; rc=1; fi
done
[ "$plan" = 0 ] || echo "plan only: nothing removed"
exit $rc
