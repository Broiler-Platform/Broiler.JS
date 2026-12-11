#!/usr/bin/env bash
# wrap-v13.sh <label> <out> <command...>: inside the lock (spec 4.5; VM-REF wrap-w2.sh): (0) <out> must be under the
# configured roots (confine), absent or an empty folder, and <out>-35c absent, else exit 2 with nothing written; (1) every file of the v13 list checked by a
# V13CHECK line into <out>/logs/script-check.txt, any FAIL exit 7 and nothing runs; this label's lock and gate lines
# copied from gate.log into logs/gate-lines.txt; (2) the disk sampler, every SAMPLE_S, "<UTC> home=<MiB> shm=<MiB>" into
# logs/disk.log, development checks too; (3) the watchdog in the same loop: home under FLOOR_LOW, or an unreadable
# figure, stops the command's own process group and every process group led inside its tree, and each descendant pid
# (TERM, KILL after KILL_GRACE_S; never by name), exit 87; /dev/shm under SHM_FLOOR (or unreadable) likewise, exit 90;
# (4) logs/watchdog.txt with the figures and the near-constant flag line (reading (v)), logs/<label>.exit.txt; (5) last,
# <out>/hashes.txt over every file of <out> (spec 1.4: written last, by the folder's last writer).
set -euo pipefail
HERE=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd -P)
# shellcheck source=lib-v13.sh
. "$HERE/lib-v13.sh"

label=${1:?label}; out=${2:?out}; shift 2
[ $# -gt 0 ] || die "no command"
[[ "$out" == /* ]] || die "out must be absolute"
confine "$out" "<out>" || { echo "$label: <out> refused; nothing written (exit 2)" >&2; exit 2; }   # spec 1.2 item 10
# (0) a finished step's records are never overwritten: refuse before the first write
if [ -e "$out" ] && { [ ! -d "$out" ] || [ -n "$(find "$out" -mindepth 1 -maxdepth 1 -print -quit)" ]; }; then
  echo "$label: $out exists and is not an empty folder; nothing written (exit 2)" >&2; exit 2
fi
[ ! -e "$out-35c" ] || { echo "$label: $out-35c exists; nothing written (exit 2)" >&2; exit 2; }
L=$out/logs
mkdir -p "$L"

# this label's lock and gate lines (the last "lock <label> WAIT" on), so the gate wait is hashed with the step folder
if [ -f "$LOGS/gate.log" ]; then
  awk -v l="$label" '$2=="lock" && $3==l && $4=="WAIT" {n=NR} {a[NR]=$0} END{ if (n) for (i=n; i<=NR; i++) { split(a[i], f, " "); if (f[3]==l && (f[2]=="lock" || f[2]=="gate")) print a[i] } }' \
    "$LOGS/gate.log" > "$L/gate-lines.txt" || true
fi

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
if ! grep -q '^rc 0$' "$L/script-check.txt"; then
  echo 7 > "$L/$label.exit.txt"; hash_folder "$out"
  echo "$label: script check failed (exit 7)" >&2; exit 7
fi

num() { [[ "${1:-}" =~ ^[0-9]+$ ]]; }
# The tree is listed BEFORE any signal: once the root's group is signalled, a dying parent's children are reparented
# and no longer descendants, so a group led inside the tree (a `timeout` grandchild) would escape a listing taken after
# (found by the v13 fixer's confined self-test run, case 5f). The listing is kept and used again for the wait and KILL,
# with each pid's start time (/proc/<pid>/stat field 22) beside it: a pid or a group is signalled, or waited on, only
# while that start time still matches, so a pid recycled during the grace period is never taken for the run's. A
# group is the run's while its leader (pid = pgid) has the start time recorded for it, or is gone: no new process can
# take a pgid that live members of the old group still carry.
snapshot() { clean_env - python3 -I "$HERE/procs-v13.py" tree --root-pid "$1" --proc /proc 2>/dev/null || true; }
stime() { # stime <pid>: the start time of <pid>, empty when no such pid lives
  local s f; { read -r s < "/proc/$1/stat"; } 2>/dev/null || return 0
  read -ra f <<< "${s##*) }"; echo "${f[19]:-}"
}
same_or_gone() { # same_or_gone <pid> <recorded start time>: rc 0 if <pid> has that start time or no longer lives
  local n; n=$(stime "$1"); [ -z "$n" ] || [ "$n" = "$2" ]
}
stamp() { # stamp <listing>: each "<pid> <pgid> <led>" line with the pid's start time appended
  local pid g lead
  while read -r pid g lead; do if [ -n "$pid" ]; then echo "$pid $g $lead $(stime "$pid")"; fi; done <<< "$1"
  return 0
}
tree_now() { # the root's current listing, stamped; none once the root pid is no longer the run's
  if [ "$(stime "$cpid")" = "$cst" ]; then stamp "$(snapshot "$cpid")"; fi
  return 0
}
# kill_set <signal> <stamped listing>: every group led by a process of the listing, each pid of it, and last the root's
# own group (its death ends wrap's wait), each only while its start time matches (a group: its leader's, or gone)
kill_set() {
  local sig=$1 pid g lead st
  local -A t0=(["$cpid"]="$cst")
  while read -r pid g lead st; do if [ -n "$pid" ]; then t0[$pid]=$st; fi; done <<< "$2"
  while read -r pid g lead st; do
    [ -n "$pid" ] || continue
    if [ "$lead" = yes ] && [ "$g" != "$cpid" ] && same_or_gone "$g" "${t0[$g]:-}"; then kill "-$sig" -- "-$g" 2>/dev/null || true; fi
    if [ -n "$st" ] && [ "$(stime "$pid")" = "$st" ]; then kill "-$sig" "$pid" 2>/dev/null || true; fi
  done <<< "$2"
  if same_or_gone "$cpid" "$cst"; then kill "-$sig" -- "-$cpid" 2>/dev/null || true; fi
  return 0
}
alive_set() { # alive_set <stamped listing>: rc 0 if the root's group, a listed pid (not a zombie, same start time) or
  local pid g lead st s0  # a descendant of the root lives
  if same_or_gone "$cpid" "$cst" && kill -0 -- "-$cpid" 2>/dev/null; then return 0; fi
  while read -r pid g lead st; do
    [ -n "$pid" ] && [ -n "$st" ] || continue
    [ "$(stime "$pid")" = "$st" ] || continue
    s0=$(sed 's/.*) //' "/proc/$pid/stat" 2>/dev/null | cut -d' ' -f1 || true)
    [ -z "$s0" ] || [ "$s0" = Z ] || return 0
  done <<< "$1"
  [ -n "$(tree_now)" ]
}

# (2)-(3) the command in its own process group, the sampler and watchdog beside it
home0=$(free_mib "$HOME_FS" || true); shm0=$(free_mib "$SHM_FS" || true)
num "$home0" || home0=0; num "$shm0" || shm0=0
echo "# $label: free MiB on $HOME_FS (home) and $SHM_FS (shm), every ${SAMPLE_S} s, from $(utc)" > "$L/disk.log"
echo "$(utc) home=$home0 shm=$shm0" >> "$L/disk.log"
rm -f "$L/watchdog.fired"
set -m
"$@" > "$L/$label.out.txt" 2> "$L/$label.err.txt" < /dev/null &
cpid=$!
cst=$(stime "$cpid")   # the root's start time, read at once (it is wrap's own child, not reaped before wrap waits)
set +m
(
  while kill -0 "$cpid" 2>/dev/null; do
    sleep "$SAMPLE_S"
    h=$(free_mib "$HOME_FS" 2>/dev/null || true); s=$(free_mib "$SHM_FS" 2>/dev/null || true)
    echo "$(utc) home=${h:-?} shm=${s:-?}" >> "$L/disk.log"
    code=""
    if ! num "$h"; then code=87; why="home unreadable ('${h}') from $DF_CMD"
    elif [ "$h" -lt "$FLOOR_LOW" ]; then code=87; why="home=$h under FLOOR_LOW=$FLOOR_LOW"
    elif ! num "$s"; then code=90; why="shm unreadable ('${s}') from $DF_CMD"
    elif [ "$s" -lt "$SHM_FLOOR" ]; then code=90; why="shm=$s under SHM_FLOOR=$SHM_FLOOR"; fi
    if [ -n "$code" ]; then
      {
        echo "$code $(utc) $why: kill -TERM of group $cpid, of each group led in its tree, and of each descendant"
        snap=$(tree_now); printf '%s\n' "$snap" | grep . | sed 's/^/  tree pid pgid led-in-tree start: /' || true
      } > "$L/watchdog.fired"
      kill_set TERM "$snap"
      for _ in $(seq 1 "$KILL_GRACE_S"); do alive_set "$snap" || break; sleep 1; done
      if alive_set "$snap"; then
        echo "$(utc) kill -KILL (the same listing, each pid and group only at its recorded start time, and any descendant now)" >> "$L/watchdog.fired"
        kill_set KILL "$(printf '%s\n%s\n' "$snap" "$(tree_now)")"
      fi
      break
    fi
  done
) &
spid=$!
set +e
wait "$cpid"; rc=$?
set -e
# a fire in progress is let finish (its TERM to every listed group and pid, the grace wait, the KILL); else the
# sampler is stopped
if [ -e "$L/watchdog.fired" ]; then wait "$spid" 2>/dev/null || true
else kill "$spid" 2>/dev/null || true; wait "$spid" 2>/dev/null || true; fi
echo "$(utc) home=$(free_mib "$HOME_FS" 2>/dev/null || echo '?') shm=$(free_mib "$SHM_FS" 2>/dev/null || echo '?')" >> "$L/disk.log"
if [ -s "$L/watchdog.fired" ]; then rc=$(head -c 2 "$L/watchdog.fired"); fi

# (4) watchdog.txt
fb=$home0; arch=-; pl=-
if [ -f "$L/disk-plan.txt" ]; then
  fb=$(sed -n 's/.*free-before=\([0-9]*\).*/\1/p' "$L/disk-plan.txt"); fb=${fb:-$home0}
  arch=$(sed -n 's/.*archive=\([0-9]*\).*/\1/p' "$L/disk-plan.txt"); arch=${arch:--}
  pl=$(sed -n 's/.*projected-low=\(-\{0,1\}[0-9]*\).*/\1/p' "$L/disk-plan.txt"); pl=${pl:--}
fi
lowest=$(grep -v '^#' "$L/disk.log" | sed -n 's/.* home=\([0-9][0-9]*\) .*/\1/p' | sort -n | head -1); lowest=${lowest:-0}
shmlow=$(grep -v '^#' "$L/disk.log" | sed -n 's/.* shm=\([0-9][0-9]*\)$/\1/p' | sort -n | head -1); shmlow=${shmlow:-0}
peak=$((fb - lowest)); shmpeak=$((shm0 - shmlow))
{
  echo "free-before=$fb archive=$arch projected-low=$pl lowest=$lowest consumption-peak=$peak shm-peak=$shmpeak floor=$FLOOR_LOW rc=$rc"
  if [ "$peak" -ge $((CONSUMPTION_MIB - NEAR_CONSTANT_MIB)) ]; then echo "FLAG near-constant peak=$peak constant=$CONSUMPTION_MIB"; fi
  if [ -s "$L/watchdog.fired" ]; then sed 's/^/WATCHDOG /' "$L/watchdog.fired"; fi
} > "$L/watchdog.txt"
echo "$rc" > "$L/$label.exit.txt"
# (5) the folder's hashes, last: run-step's own files, logs/ with disk.log, watchdog.txt and the exit file
hash_folder "$out"
exit "$rc"
