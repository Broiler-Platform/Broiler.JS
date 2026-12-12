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
#  - for a reference launch (label ref-*, RB-4: the label rb4_first_held() reads), before the lock: B1_PROBES and
#    B1_SNIPPETS (and B1_DEV_SNIPPETS if set) each a folder whose MANIFEST.sha256 is at HASHCHECK OK (cont list) and
#    checks, B1_PROBES listing probes-b1.js and expected.tsv with at least one DYNFN_PREFIX probe, the snippet folders
#    naming every .js they hold; and STEPC_ADMIT_LIST at HASHCHECK OK and of 93a's form (stepc-admit-check). launch then
#    records the cont list (cont-recorded.txt) before the lock, so each is in a recorded list by RB-4's first HELD and
#    the later checks (step d, the development checks, commit 1's step c) cannot fail on it; 91 otherwise (89a, 93a,
#    94a; spec 4.4);
#  - for a commit's launch (commit not REF_BASE), answer 105a's companion list B1REF_LIST at HASHCHECK OK (cont list) and
#    of its form (check-step-v13.py b1ref-check); 91 otherwise (v13 fix 5; spec 2.6 item 3, N-33);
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
gs=$(clean_env - python3 -I "$HERE/procs-v13.py" gate --root-pid $$ --scripts "$HERE" --proc "$PROC_ROOT" 2>&1 || true)
note "gate scan now: ${gs:-?} (load1 $(load1))"

# the cont list
if cc=$(cont_check); then note "$cc"; else bad "$cc"; code=91; fi

# A3_ALLOW
if [ -n "${A3_ALLOW:-}" ]; then
  if [[ "$A3_ALLOW" == /* ]] && [ -f "$A3_ALLOW" ]; then
    note "A3_ALLOW=$A3_ALLOW sha256 $(sha "$A3_ALLOW")"
    if hc "$A3_ALLOW" 2>/dev/null; then note "A3_ALLOW HASHCHECK OK (cont list)"
    else bad "A3_ALLOW HASHCHECK FAIL (not in the cont list at its sum; spec 2.2, 6.3)"; code=91; fi
    if ac=$(clean_env - python3 -I "$V13_SCRIPTS/check-step-v13.py" allow-check --allow "$A3_ALLOW" 2>&1); then note "$ac"
    else bad "A3_ALLOW is not of the allow file's form (answer 98a; spec 2.2): $ac"; code=91; fi
  else bad "A3_ALLOW=$A3_ALLOW is not an absolute path to a file"; fi
else note "A3_ALLOW unset (no allow file)"; fi

# answer 105a's companion list (v13 fix 5; spec 2.6 item 3, 4.4, N-33): a commit's launch (any commit but REF_BASE: the
# reference's steps, their retakes and the smokes take REF_BASE) needs it at HASHCHECK OK and of its form, before the lock
if is_hex40 "$commit" && [ "$commit" != "$REF_BASE" ]; then
  if [ ! -f "$B1REF_LIST" ]; then bad "answer 105a's list $B1REF_LIST is missing (a commit's launch needs it; v13 fix 5)"; code=91
  elif ! hc "$B1REF_LIST" 2>/dev/null; then bad "$B1REF_LIST HASHCHECK FAIL (not in the cont list at its sum; answer 105a)"; code=91
  elif br=$(clean_env - python3 -I "$V13_SCRIPTS/check-step-v13.py" b1ref-check --b1ref-list "$B1REF_LIST" --b1ref-order "$B1REF_COMMIT_ORDER" \
            --b1ref-probes "$B1REF_PROBES" 2>&1); then note "$br"
  else bad "answer 105a's list is not of its form: $br"; code=91; fi
else note "B1REF: commit $commit is the reference's (REF_BASE): answer 105a's list is not read at this launch"; fi

# RB-4's inputs, hashed before the reference run (89a, 93a, 94a): checked before the lock, at every reference launch
manifest_ok() { # manifest_ok <what> <folder>: MANIFEST.sha256 at HASHCHECK OK and checking; 0 or 1 (a REFUSED line noted)
  local what=$1 d=$2
  if [ -z "$d" ] || [[ "$d" != /* ]] || [ ! -f "$d/MANIFEST.sha256" ]; then bad "$what='$d': not an absolute folder with a MANIFEST.sha256 (RB-4 needs it hashed before the reference run)"; return 1; fi
  if ! hc "$d/MANIFEST.sha256" 2>/dev/null; then bad "$what: $d/MANIFEST.sha256 HASHCHECK FAIL (not in the cont list at its sum; 89a)"; return 1; fi
  if ! (cd "$d" && sha256sum -c --quiet MANIFEST.sha256) > /dev/null 2>&1; then bad "$what: $d/MANIFEST.sha256 does not check"; return 1; fi
  note "$what $d manifest $(sha "$d/MANIFEST.sha256") HASHCHECK OK and checking"
}
snippets_named() { # snippets_named <what> <folder>: every .js in it named by its manifest
  local what=$1 d=$2 rel
  for rel in $(cd "$d" && find . -maxdepth 1 -type f -name '*.js' | sed 's|^\./||' | LC_ALL=C sort); do
    sed -E 's/^[0-9a-f]{64}  \*?//; s|^\./||' "$d/MANIFEST.sha256" | grep -qxF -- "$rel" || { bad "$what holds $rel, which its manifest does not list"; return 1; }
  done
}
case "$label" in
  ref-*)
    f0=$fail; fail=0
    if manifest_ok B1_PROBES "${B1_PROBES:-}"; then
      names=$(sed -E 's/^[0-9a-f]{64}  \*?//; s|^\./||' "$B1_PROBES/MANIFEST.sha256")
      { echo "$names" | grep -qx 'probes-b1.js' && echo "$names" | grep -qx 'expected.tsv'; } || bad "B1_PROBES manifest does not list probes-b1.js and expected.tsv"
      nd=$(awk -F'\t' -v p="$DYNFN_PREFIX" '!/^#/ && $1!="id" && index($1, p)==1' "$B1_PROBES/expected.tsv" 2>/dev/null | grep -c . || true)
      [ "${nd:-0}" -ge 1 ] || bad "B1_PROBES has no $DYNFN_PREFIX probe (12-04b item 4; 95a)"
    fi
    if [ "$SNIPPETS_RULE" = dev-and-d ] || [ -n "${B1_SNIPPETS:-}" ]; then { manifest_ok B1_SNIPPETS "${B1_SNIPPETS:-}" && snippets_named B1_SNIPPETS "$B1_SNIPPETS"; } || true; fi
    if [ -n "${B1_DEV_SNIPPETS:-}" ]; then { manifest_ok B1_DEV_SNIPPETS "$B1_DEV_SNIPPETS" && snippets_named B1_DEV_SNIPPETS "$B1_DEV_SNIPPETS"; } || true; fi
    if [ ! -f "$STEPC_ADMIT_LIST" ]; then bad "the step-c list $STEPC_ADMIT_LIST is missing (93a: hashed before the reference run)"
    elif ! hc "$STEPC_ADMIT_LIST" 2>/dev/null; then bad "$STEPC_ADMIT_LIST HASHCHECK FAIL (not in the cont list at its sum; 93a)"
    elif sc=$(clean_env - python3 -I "$V13_SCRIPTS/check-step-v13.py" stepc-admit-check --stepc-admit "$STEPC_ADMIT_LIST" --stepc-admit-key "$STEPC_ADMIT_KEY" \
              --stepc-admit-commit "$STEPC_ADMIT_COMMIT" --stepc-admit-msg "$STEPC_ADMIT_MSG" 2>&1); then note "$sc"
    else bad "the step-c list is not answer 93a's one row: $sc"; fi
    [ "$fail" = 0 ] || code=91
    [ "$f0" = 0 ] || fail=1 ;;
esac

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
