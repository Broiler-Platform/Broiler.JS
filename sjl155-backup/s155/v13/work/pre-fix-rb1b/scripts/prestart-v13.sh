#!/usr/bin/env bash
# prestart-v13.sh <stage> <label> <commit40> [<step>]: the checks before every launch (spec 4.4), one block appended to
# $NOTES/notes/<stage>-prestart.log. rc 0 only if all hold; 88 for a disk projection under the floor (spec 4.6, 4.7);
# 91 for a list or pin refusal; 1 for any other refusal. Nothing is launched by this script.
#  - running-stages.txt has exactly one non-comment row, and its first column is <stage>;
#  - gated.txt reads "none ...";
#  - live(): no launcher, run-v13.sh, dotnet or run_test262.py outside the caller's own process tree (reading (ix));
#  - launch-v13.sh --pin-check rc 0; the cont list's sha256sum -c and append-only check;
#  - A3_ALLOW (if set) in full with its sha256, a HASHCHECK OK (cont list) and check-step-v13.py allow-check OK
#    (98a's form; 91 otherwise);
#  - the gate's own scan (noted: what the gate would wait on now);
#  - with <step>: neither $BUILD/<label> nor $SUITE exists (run-step would refuse them only after the archive), and for
#    steps a, b and e /dev/shm free >= SHM_SUITE_NEED_MIB (90);
#  - free disk and /dev/shm; the projected low >= FLOOR_LOW.
set -euo pipefail
HERE=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd -P)
# shellcheck source=lib-v13.sh
. "$HERE/lib-v13.sh"

stage=${1:?stage}; label=${2:?label}; commit=${3:?commit40}; step=${4:-}
[[ "$stage" =~ ^[A-Za-z0-9._-]+$ ]] || die "stage: letters, digits, . _ - only"
mkdir -p "$NOTES/notes"
PL=$NOTES/notes/$stage-prestart.log
fail=0; code=1
note() { echo "$*" >> "$PL"; }
bad() { note "REFUSED $*"; fail=1; }

note "=== prestart $stage $label $commit at $(utc) (pid $$)"
is_hex40 "$commit" || bad "commit $commit is not 40 hex"

# running-stages.txt
if [ -f "$RS" ]; then
  rows=$(grep -vE '^[[:space:]]*(#|$)' "$RS" || true)
  nrows=$(printf '%s' "$rows" | grep -c . || true)
  first=$(printf '%s\n' "$rows" | head -1 | awk -F'|' '{gsub(/^[ \t]+|[ \t]+$/, "", $1); print $1}')
  if [ "$nrows" = 1 ] && [ "$first" = "$stage" ]; then note "running-stages: one row, naming $stage: OK"
  else bad "running-stages: $nrows non-comment row(s), first column '${first}', expected exactly one naming $stage"; fi
else bad "running-stages: $RS missing"; fi

# gated.txt
g=$(cat "$LOGS/gated.txt" 2>/dev/null || echo "none (no gated.txt yet)")
case "$g" in none*) note "gated.txt: $g: OK" ;; *) bad "gated.txt reads '$g'" ;; esac

# live()
if hits=$(live $$); then note "live(): none outside this process tree: OK"
else bad "live(): $(echo "$hits" | tr '\n' ';')"; fi

# the v13 list and pins
if pc=$(bash "$HERE/launch-v13.sh" --pin-check 2>&1); then note "pin-check: OK $(echo "$pc" | tail -1) list ${B1_LIST_SHA256:-unset}"
else bad "pin-check: $(echo "$pc" | tail -3 | tr '\n' ';')"; code=91; fi

# the gate's own scan, noted (the gate has no ceiling; a process it would wait on is worth seeing now)
gs=$(python3 -I "$HERE/procs-v13.py" gate --root-pid $$ --scripts "$HERE" --proc "$PROC_ROOT" 2>&1 || true)
note "gate scan now: ${gs:-?} (load1 $(load1))"

# the cont list
if cc=$(cont_check); then note "$cc"; else bad "$cc"; code=91; fi

# A3_ALLOW
if [ -n "${A3_ALLOW:-}" ]; then
  if [[ "$A3_ALLOW" == /* ]] && [ -f "$A3_ALLOW" ]; then
    note "A3_ALLOW=$A3_ALLOW sha256 $(sha "$A3_ALLOW")"
    if hc "$A3_ALLOW" 2>/dev/null; then note "A3_ALLOW HASHCHECK OK (cont list)"
    else bad "A3_ALLOW HASHCHECK FAIL (not in the cont list at its sum; spec 2.2, 6.3)"; code=91; fi
    if ac=$(python3 -I "$V13_SCRIPTS/check-step-v13.py" allow-check --allow "$A3_ALLOW" 2>&1); then note "$ac"
    else bad "A3_ALLOW is not of the allow file's form (answer 98a; spec 2.2): $ac"; code=91; fi
  else bad "A3_ALLOW=$A3_ALLOW is not an absolute path to a file"; fi
else note "A3_ALLOW unset (no allow file)"; fi

# disk
fh=$(free_mib "$HOME_FS"); fs=$(free_mib "$SHM_FS")
note "free: home=$fh MiB shm=$fs MiB"
if [ -n "$step" ]; then
  [ ! -e "$BUILD/$label" ] || bad "$BUILD/$label exists (a kept build: cleanup-v13.sh --plan, then --kept $label)"
  [ ! -e "$SUITE" ] || bad "$SUITE exists (cleanup-v13.sh)"
  case "$step" in a|b|e-*)
    if ! [[ "$fs" =~ ^[0-9]+$ ]] || [ "$fs" -lt "$SHM_SUITE_NEED_MIB" ]; then bad "/dev/shm free $fs under $SHM_SUITE_NEED_MIB for the suite"; code=90; fi ;;
  esac
fi
if is_hex40 "$commit" && git -C "$REPO" cat-file -e "$commit^{commit}" 2>/dev/null; then
  as=$(archsize_line "$REPO" "$commit"); amib=${as%% *}
  pl=$((fh - amib - CONSUMPTION_MIB - KEEP_MARGIN))
  note "archsize $as; projected-low = $fh - $amib - $CONSUMPTION_MIB - $KEEP_MARGIN = $pl (floor $FLOOR_LOW)"
  if [ "$pl" -lt "$FLOOR_LOW" ]; then bad "projected low $pl under $FLOOR_LOW"; code=88; fi
  if [ "$fh" -lt $((FLOOR_ARCHIVE + amib)) ]; then bad "free $fh under $FLOOR_ARCHIVE + $amib before the archive"; code=88; fi
else bad "commit $commit not in $REPO"; fi

if [ "$fail" = 0 ]; then note "PRESTART OK"; exit 0; fi
note "PRESTART REFUSED rc=$code"
exit "$code"
