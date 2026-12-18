EDITS = [
(r'''# --- the gate: every GATE_POLL_S, load1 <= GATE_LOAD_MAX and no heavy process outside this run's tree ---------------
checks=0; last_wait=0
while :; do
  l1=$(load1)
  procs=$(python3 -I "$HERE/procs-v13.py" gate --root-pid $$ --scripts "$HERE" --proc "$PROC_ROOT" || true)
  if awk -v a="$l1" -v b="$GATE_LOAD_MAX" 'BEGIN{exit !(a+0 <= b+0)}' && [ "$procs" = none ]; then''',
 r'''# --- the gate: every GATE_POLL_S, load1 <= GATE_LOAD_MAX and no heavy process outside this run's tree ---------------
# No ceiling: a gate that has waited GATE_STALL_S writes one "gate <label> STALL" line for the session (the run is not
# stopped). A scanner that fails (rc other than 0 or 1) writes a "gate <label> SCAN-ERROR" line and counts as a WAIT.
checks=0; last_wait=0; t0=$(date +%s); stalled=0
while :; do
  l1=$(load1)
  prc=0; procs=$(python3 -I "$HERE/procs-v13.py" gate --root-pid $$ --scripts "$HERE" --proc "$PROC_ROOT" 2>&1) || prc=$?
  if [ "$prc" != 0 ] && [ "$prc" != 1 ]; then glog "gate $label SCAN-ERROR rc=$prc ${procs//$'\n'/ }"; procs="scan-error"; fi
  if [ "$stalled" = 0 ] && [ $(( $(date +%s) - t0 )) -ge "$GATE_STALL_S" ]; then glog "gate $label STALL waited>=${GATE_STALL_S}s load1=$l1 procs=$procs"; stalled=1; fi
  if awk -v a="$l1" -v b="$GATE_LOAD_MAX" 'BEGIN{exit !(a+0 <= b+0)}' && [ "$procs" = none ]; then'''),
]
