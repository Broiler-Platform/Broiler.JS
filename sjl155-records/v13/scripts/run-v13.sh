#!/usr/bin/env bash
# run-v13.sh <label> -- <command...>: the lock and the idle gate around one gated command (spec 4.2, 4.3; N-2).
# flock on $LOGS/gate.lock, held from before the gate until the command exits; gate.log lines in the form of
# Broiler.VM's committed gate logs (lock WAIT/HELD, gate WAIT/PASS with load1, procs and checks, stop-servers);
# gated.txt, commands.log, runs.tsv; the "gate passed" line in launch-events.log. Gate waits are counted from gate.log
# alone, HELD to PASS (reading (ix)). Processes are never killed by name (TRANSCRIPT L165). stop-servers' dotnet runs in
# lib-v13.sh's dotnet_env, the environment of run-step's dotnet for the same label.
set -euo pipefail
HERE=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd -P)
# shellcheck source=lib-v13.sh
. "$HERE/lib-v13.sh"

label=${1:?label}; shift
[ "${1:-}" = "--" ] || die "usage: run-v13.sh <label> -- <command...>"
shift
[ $# -gt 0 ] || die "no command"
[[ "$label" =~ ^[A-Za-z0-9._-]+$ ]] || die "label $label: letters, digits, . _ - only"
mkdir -p "$LOGS"
GL=$LOGS/gate.log
glog() { printf '%s %s\n' "$(utc)" "$*" >> "$GL"; }

exec 9>>"$LOGS/gate.lock"
glog "lock $label WAIT"
flock -x 9
glog "lock $label HELD"

# --- the gate: every GATE_POLL_S, load1 <= GATE_LOAD_MAX and no heavy process outside this run's tree ---------------
# No ceiling: a gate that has waited GATE_STALL_S writes one "gate <label> STALL" line for the session (the run is not
# stopped). A scanner that fails (rc other than 0 or 1) writes a "gate <label> SCAN-ERROR" line and counts as a WAIT.
checks=0; last_wait=0; t0=$(date +%s); stalled=0
while :; do
  l1=$(load1)
  prc=0; procs=$(clean_env - python3 -I "$HERE/procs-v13.py" gate --root-pid $$ --scripts "$HERE" --proc "$PROC_ROOT" 2>&1) || prc=$?
  if [ "$prc" != 0 ] && [ "$prc" != 1 ]; then glog "gate $label SCAN-ERROR rc=$prc ${procs//$'\n'/ }"; procs="scan-error"; fi
  if [ "$stalled" = 0 ] && [ $(( $(date +%s) - t0 )) -ge "$GATE_STALL_S" ]; then glog "gate $label STALL waited>=${GATE_STALL_S}s load1=$l1 procs=$procs"; stalled=1; fi
  if awk -v a="$l1" -v b="$GATE_LOAD_MAX" 'BEGIN{exit !(a+0 <= b+0)}' && [ "$procs" = none ]; then
    pass_line="gate $label PASS load1=$l1 procs=none checks=$checks"
    glog "$pass_line"
    break
  fi
  now=$(date +%s)
  if [ "$checks" = 0 ] || [ $((now - last_wait)) -ge "$GATE_WAIT_LOG_S" ]; then
    glog "gate $label WAIT load1=$l1 procs=$procs"; last_wait=$now
  fi
  checks=$((checks + 1))
  sleep "$GATE_POLL_S"
done

started=$(utc)
printf '%s %s %s\n' "$label" "$$" "$started" > "$LOGS/gated.txt"
printf '%s gate passed %s (gate.log: %s)\n' "$started" "$label" "$pass_line" >> "$LOGS/launch-events.log"
printf '%s %s: cd %s && %s\n' "$started" "$label" "$(pwd)" "$*" >> "$LOGS/commands.log"

meas=$(mktemp "$LOGS/.measure-$label.XXXXXX")
set +e
# measure starts the step (wrap-v13.sh, run-step-v13.sh), so it keeps the caller's environment: the step's interface
# (spec 1.3) passes through it, and every python3 call of the step runs in lib-v13.sh clean_env on its own (v13 fix 3).
python3 -I "$HERE/procs-v13.py" measure --out "$meas" -- "$@" 9>&-
rc=$?
set -e
ended=$(utc)
m=$(cat "$meas" 2>/dev/null || echo "rc=$rc wall=? maxrss=?"); rm -f "$meas"
wall=$(echo "$m" | sed -n 's/.*wall=\([^ ]*\).*/\1/p'); maxrss=$(echo "$m" | sed -n 's/.*maxrss=\([^ ]*\).*/\1/p')
printf '%s\trc=%s\twall=%s\tmaxrss=%s\tstarted=%s\tended=%s\n' "$label" "$rc" "$wall" "$maxrss" "$started" "$ended" >> "$LOGS/runs.tsv"

# --- stop-servers: the build servers shut down by their own command; what is left is listed, never killed ----------
# In the dotnet environment run-step uses for this label (lib-v13.sh dotnet_env: 'env -i' with an allowlist, TMPDIR, TMP
# and TEMP $BUILD/.tmp-<label>), never the session's own: no telemetry, no first-run files, no scratch under /tmp, no
# token or credential (spec 4.2; RB-3's smoke-1 finding; v13 fix 2).
if [ -x "$DOTNET_BIN" ]; then dotnet_env "$(dotnet_tmp "$label")" "$DOTNET_BIN" build-server shutdown > /dev/null 2>&1 || true; fi
remaining=$(clean_env - python3 -I "$HERE/procs-v13.py" gate --root-pid $$ --scripts "$HERE" --proc "$PROC_ROOT" || true)
[ "$remaining" = none ] && remaining=""
glog "stop-servers: done, remaining: $remaining"
printf 'none %s\n' "$(utc)" > "$LOGS/gated.txt"
exit "$rc"
