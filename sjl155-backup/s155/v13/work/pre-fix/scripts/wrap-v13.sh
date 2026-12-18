#!/usr/bin/env bash
# wrap-v13.sh <label> <out> <command...>: inside the lock (spec 4.5; VM-REF wrap-w2.sh): (1) every file of the v13 list
# checked by a V13CHECK line into <out>/logs/script-check.txt, any FAIL exit 7 and nothing runs; (2) the disk sampler,
# every SAMPLE_S, "<UTC> home=<MiB> shm=<MiB>" into logs/disk.log, development checks too; (3) the watchdog in the same
# loop: home under FLOOR_LOW stops the command's own process group (TERM, KILL after KILL_GRACE_S; never by name) and
# exits 87; /dev/shm under SHM_FLOOR likewise, exit 90; (4) logs/watchdog.txt with the figures and the near-constant
# flag line (reading (v)).
set -euo pipefail
HERE=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd -P)
# shellcheck source=lib-v13.sh
. "$HERE/lib-v13.sh"

label=${1:?label}; out=${2:?out}; shift 2
[ $# -gt 0 ] || die "no command"
[[ "$out" == /* ]] || die "out must be absolute"
L=$out/logs
mkdir -p "$L"

# (1) the script check
{
  echo "# $label $(utc): every file of $V13_LIST (sha256 $(sha "$V13_LIST" 2>/dev/null || echo missing))"
  fails=0; n=0
  if [ ! -f "$V13_LIST" ]; then echo "FAIL the v13 list is missing"; fails=1; else
    while IFS= read -r line; do
      [ -n "$line" ] || continue
      p=${line#*  }; p=${p#\*}; n=$((n + 1))
      if v13c "$p"; then echo "OK $p"; else echo "FAIL $p"; fails=$((fails + 1)); fi
    done < "$V13_LIST"
  fi
  echo "checked $n, failed $fails"
  echo "rc $([ "$fails" = 0 ] && echo 0 || echo 7)"
} > "$L/script-check.txt" 2>&1
grep -q '^rc 0$' "$L/script-check.txt" || { echo "$label: script check failed (exit 7)" >&2; exit 7; }

# (2)-(3) the command in its own process group, the sampler and watchdog beside it
home0=$(free_mib "$HOME_FS"); shm0=$(free_mib "$SHM_FS")
echo "# $label: free MiB on $HOME_FS (home) and $SHM_FS (shm), every ${SAMPLE_S} s, from $(utc)" > "$L/disk.log"
echo "$(utc) home=$home0 shm=$shm0" >> "$L/disk.log"
rm -f "$L/watchdog.fired"
set -m
"$@" > "$L/$label.out.txt" 2> "$L/$label.err.txt" < /dev/null &
cpid=$!
set +m
(
  while kill -0 "$cpid" 2>/dev/null; do
    sleep "$SAMPLE_S"
    h=$(free_mib "$HOME_FS" || echo 0); s=$(free_mib "$SHM_FS" || echo 0)
    echo "$(utc) home=$h shm=$s" >> "$L/disk.log"
    code=""
    if [ "$h" -lt "$FLOOR_LOW" ]; then code=87; why="home=$h under FLOOR_LOW=$FLOOR_LOW"
    elif [ "$s" -lt "$SHM_FLOOR" ]; then code=90; why="shm=$s under SHM_FLOOR=$SHM_FLOOR"; fi
    if [ -n "$code" ]; then
      echo "$code $(utc) $why: kill -TERM -$cpid" > "$L/watchdog.fired"
      kill -TERM -- "-$cpid" 2>/dev/null || true
      for _ in $(seq 1 "$KILL_GRACE_S"); do kill -0 -- "-$cpid" 2>/dev/null || break; sleep 1; done
      if kill -0 -- "-$cpid" 2>/dev/null; then echo "$(utc) kill -KILL -$cpid" >> "$L/watchdog.fired"; kill -KILL -- "-$cpid" 2>/dev/null || true; fi
      break
    fi
  done
) &
spid=$!
set +e
wait "$cpid"; rc=$?
set -e
kill "$spid" 2>/dev/null || true; wait "$spid" 2>/dev/null || true
echo "$(utc) home=$(free_mib "$HOME_FS") shm=$(free_mib "$SHM_FS")" >> "$L/disk.log"
if [ -s "$L/watchdog.fired" ]; then rc=$(head -c 2 "$L/watchdog.fired"); fi

# (4) watchdog.txt
fb=$home0; arch=-; pl=-
if [ -f "$L/disk-plan.txt" ]; then
  fb=$(sed -n 's/.*free-before=\([0-9]*\).*/\1/p' "$L/disk-plan.txt"); fb=${fb:-$home0}
  arch=$(sed -n 's/.*archive=\([0-9]*\).*/\1/p' "$L/disk-plan.txt"); arch=${arch:--}
  pl=$(sed -n 's/.*projected-low=\(-\{0,1\}[0-9]*\).*/\1/p' "$L/disk-plan.txt"); pl=${pl:--}
fi
lowest=$(grep -v '^#' "$L/disk.log" | sed -n 's/.* home=\([0-9]*\) .*/\1/p' | sort -n | head -1)
shmlow=$(grep -v '^#' "$L/disk.log" | sed -n 's/.* shm=\([0-9]*\)$/\1/p' | sort -n | head -1)
peak=$((fb - lowest)); shmpeak=$((shm0 - shmlow))
{
  echo "free-before=$fb archive=$arch projected-low=$pl lowest=$lowest consumption-peak=$peak shm-peak=$shmpeak floor=$FLOOR_LOW rc=$rc"
  if [ "$peak" -ge $((CONSUMPTION_MIB - NEAR_CONSTANT_MIB)) ]; then echo "FLAG near-constant peak=$peak constant=$CONSUMPTION_MIB"; fi
  if [ -s "$L/watchdog.fired" ]; then sed 's/^/WATCHDOG /' "$L/watchdog.fired"; fi
} > "$L/watchdog.txt"
echo "$rc" > "$L/$label.exit.txt"
exit "$rc"
