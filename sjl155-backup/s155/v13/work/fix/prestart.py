EDITS = [
(r'''# prestart-v13.sh <stage> <label> <commit40>: the checks before every launch (spec 4.4), one block appended to''',
 r'''# prestart-v13.sh <stage> <label> <commit40> [<step>]: the checks before every launch (spec 4.4), one block appended to'''),
(r'''#  - A3_ALLOW (if set) in full with its sha256; free disk and /dev/shm; the projected low >= FLOOR_LOW.''',
 r'''#  - A3_ALLOW (if set) in full with its sha256 and a HASHCHECK OK (cont list; 91 otherwise);
#  - the gate's own scan (noted: what the gate would wait on now);
#  - with <step>: neither $BUILD/<label> nor $SUITE exists (run-step would refuse them only after the archive), and for
#    steps a, b and e /dev/shm free >= SHM_SUITE_NEED_MIB (90);
#  - free disk and /dev/shm; the projected low >= FLOOR_LOW.'''),
(r'''stage=${1:?stage}; label=${2:?label}; commit=${3:?commit40}''',
 r'''stage=${1:?stage}; label=${2:?label}; commit=${3:?commit40}; step=${4:-}'''),
(r'''if pc=$(bash "$HERE/launch-v13.sh" --pin-check 2>&1); then note "pin-check: OK"
else bad "pin-check: $(echo "$pc" | tail -3 | tr '\n' ';')"; code=91; fi''',
 r'''if pc=$(bash "$HERE/launch-v13.sh" --pin-check 2>&1); then note "pin-check: OK $(echo "$pc" | tail -1) list ${B1_LIST_SHA256:-unset}"
else bad "pin-check: $(echo "$pc" | tail -3 | tr '\n' ';')"; code=91; fi

# the gate's own scan, noted (the gate has no ceiling; a process it would wait on is worth seeing now)
gs=$(python3 -I "$HERE/procs-v13.py" gate --root-pid $$ --scripts "$HERE" --proc "$PROC_ROOT" 2>&1 || true)
note "gate scan now: ${gs:-?} (load1 $(load1))"'''),
(r'''  if [[ "$A3_ALLOW" == /* ]] && [ -f "$A3_ALLOW" ]; then note "A3_ALLOW=$A3_ALLOW sha256 $(sha "$A3_ALLOW")"
  else bad "A3_ALLOW=$A3_ALLOW is not an absolute path to a file"; fi''',
 r'''  if [[ "$A3_ALLOW" == /* ]] && [ -f "$A3_ALLOW" ]; then
    note "A3_ALLOW=$A3_ALLOW sha256 $(sha "$A3_ALLOW")"
    if hc "$A3_ALLOW" 2>/dev/null; then note "A3_ALLOW HASHCHECK OK (cont list)"
    else bad "A3_ALLOW HASHCHECK FAIL (not in the cont list at its sum; spec 2.2, 6.3)"; code=91; fi
  else bad "A3_ALLOW=$A3_ALLOW is not an absolute path to a file"; fi'''),
(r'''# disk
fh=$(free_mib "$HOME_FS"); fs=$(free_mib "$SHM_FS")
note "free: home=$fh MiB shm=$fs MiB"''',
 r'''# disk
fh=$(free_mib "$HOME_FS"); fs=$(free_mib "$SHM_FS")
note "free: home=$fh MiB shm=$fs MiB"
if [ -n "$step" ]; then
  [ ! -e "$BUILD/$label" ] || bad "$BUILD/$label exists (a kept build: cleanup-v13.sh --plan, then --kept $label)"
  [ ! -e "$SUITE" ] || bad "$SUITE exists (cleanup-v13.sh)"
  case "$step" in a|b|e-*)
    if ! [[ "$fs" =~ ^[0-9]+$ ]] || [ "$fs" -lt "$SHM_SUITE_NEED_MIB" ]; then bad "/dev/shm free $fs under $SHM_SUITE_NEED_MIB for the suite"; code=90; fi ;;
  esac
fi'''),
]
