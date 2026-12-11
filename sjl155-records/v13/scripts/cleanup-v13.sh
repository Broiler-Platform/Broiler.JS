#!/usr/bin/env bash
# cleanup-v13.sh (spec 4.8): between steps only.
#   cleanup-v13.sh --plan [--kept <label>]   prints what it would remove, and the recovery order of spec 4.6 (PR-155-27,
#                                            "a recovery order needing no owner"); removes nothing
#   cleanup-v13.sh                           removes $BUILD and $SUITE (after each step)
#   cleanup-v13.sh --kept <label>            removes $BUILD/<label>, a build kept after a stop, and nothing else
# Removing needs: gated.txt "none", $LOGS/gate.lock free (taken with flock -n and held until the removal ends, so a
# launch waiting at the gate cannot start its archive meanwhile), and live() finding nothing. It removes only $BUILD,
# $SUITE or a folder directly under $BUILD, each given by its literal configured path with no symbolic link in it (the
# resolved path must equal the literal one); it refuses anything else, and never touches $WT, $REPO, $VM, $S or $REF.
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

safe() { # safe <literal path>: no symbolic link in it, resolved = literal, and one of the allowed targets
  local p r q
  p=${1%/}; r=$(realpath -m -- "$p")
  case "$r" in /|/home|/home/user|/dev/shm|/tmp|"") echo "REFUSED $p (resolves to $r)"; return 1 ;; esac
  [ "$r" = "$p" ] || { echo "REFUSED $p (resolves to $r: a symbolic link or a relative part in it)"; return 1; }
  q=$p; while [ "$q" != / ] && [ -n "$q" ]; do [ ! -L "$q" ] || { echo "REFUSED $p ($q is a symbolic link)"; return 1; }; q=$(dirname "$q"); done
  for f in "$WT" "$REPO" "$VM" "$S" "$REF"; do
    local rf; rf=$(realpath -m -- "$f")
    case "$r/" in "$rf"/*) echo "REFUSED $p (inside $f)"; return 1 ;; esac
    case "$rf/" in "$r"/*) echo "REFUSED $p (contains $f)"; return 1 ;; esac
  done
  if [ "$r" = "${BUILD%/}" ] || [ "$r" = "${SUITE%/}" ] || [ "$(dirname "$r")" = "${BUILD%/}" ]; then echo "$r"; return 0; fi
  echo "REFUSED $p (not $BUILD, $SUITE or a folder directly under $BUILD)"; return 1
}

if [ -n "$kept" ]; then targets=("$BUILD/$kept"); else targets=("$BUILD" "$SUITE"); fi
if [ "$plan" = 0 ]; then
  g=$(cat "$LOGS/gated.txt" 2>/dev/null || echo none)
  case "$g" in none*) ;; *) die "refused: a gated run holds the lock (gated.txt: $g)" ;; esac
  mkdir -p "$LOGS"; exec 8>>"$LOGS/gate.lock"
  flock -n 8 || die "refused: the gate lock is held (a launched run waits at the gate or runs)"
  hits=$(live $$) || die "refused: live() finds $(echo "$hits" | tr '\n' ';')"
fi
rc=0
for t in "${targets[@]}"; do
  if r=$(safe "$t"); then
    if [ -e "$r" ]; then sz=$(du -sm "$r" | cut -f1); else sz=0; fi
    if [ "$plan" = 1 ]; then echo "would remove $r ($sz MiB)"
    elif [ -e "$r" ]; then rm -rf --one-file-system -- "$r"; echo "removed $r ($sz MiB); free now $(free_mib "$HOME_FS") MiB"
    else echo "absent $r"; fi
  else echo "$r"; rc=1; fi
done
if [ "$plan" = 1 ]; then
  echo "plan only: nothing removed"
  echo "recovery order (spec 4.6; PR-155-27), each step only between runs, each re-measured before the next:"
  echo "  1. cleanup-v13.sh: \$BUILD and \$SUITE ($BUILD, $SUITE)"
  for k in $( [ -d "$BUILD" ] && find "$BUILD" -mindepth 1 -maxdepth 1 -type d -printf '%f\n' 2>/dev/null | LC_ALL=C sort ); do
    echo "  2. cleanup-v13.sh --plan --kept $k, then cleanup-v13.sh --kept $k ($(du -sm "$BUILD/$k" 2>/dev/null | cut -f1) MiB)"
  done
  echo "  3. completed step folders compressed (PR-W2-15's 'compressed next'): only folders of commits older than the next"
  echo "     launch's A3_PREV, never \$REF; each after its hashes.txt checks: tar -czf <folder>.tar.gz, its sha256 into the"
  echo "     cont list, the folder removed only after the tar lists every file of its hashes.txt"
  echo "  4. still under the floor: a stop to the session (exit 88 at the next launch), nothing else removed"
fi
exit $rc
