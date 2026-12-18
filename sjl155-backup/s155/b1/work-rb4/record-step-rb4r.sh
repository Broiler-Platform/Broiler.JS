#!/usr/bin/env bash
# record-step-rb4r.sh <label> <out folder> <since UTC>: read-only summary of one finished gated step of RB-4's retake,
# printed to stdout. As record-step-rb4.sh, but every gate.log, launch-events.log and runs.tsv line is taken only at or
# after <since> (the retake's labels repeat the first taking's). Writes nothing.
set -u
lab=$1; o=$2; since=$3; LG=/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/logs-v13
echo "== $lab $o (since $since)"
echo "gate.log: $(awk -v l="$lab" -v s="$since" '$1>=s && $3==l && ($2=="lock" || $2=="gate")' $LG/gate.log | tr '\n' ';')"
echo "stop-servers: $(awk -v l="$lab" -v s="$since" '$1>=s && $3==l && $2=="lock" && $4=="HELD"{f=1} f && $2=="stop-servers:"{print; exit}' $LG/gate.log)"
echo "launch-events: $(awk -v l="$lab" -v s="$since" '$1>=s && (($2=="gate" && $3=="passed" && $4==l) || ($2=="exit" && $3==l) || ($2=="start" && $3==l))' $LG/launch-events.log | cut -c1-200 | tr '\n' ';')"
echo "runs.tsv: $(awk -F'\t' -v l="$lab" -v s="started=$since" '$1==l && $5>=s' $LG/runs.tsv | tr '\t' ' ')"
echo "exit.txt: $(cat $o/logs/$lab.exit.txt 2>/dev/null); check-step.rc: $(cat $o/check-step.rc 2>/dev/null)"
echo "check-step.txt (non-INFO, non-comment): $(grep -vE '^(#|INFO )' $o/check-step.txt 2>/dev/null | head -60 | tr '\n' ';')"
echo "check-step.txt INFO lines: $(grep -c '^INFO ' $o/check-step.txt 2>/dev/null)"
echo "run-step.log END: $(grep 'END rc=' $o/logs/run-step.log 2>/dev/null | tail -1)"
echo "err.txt: $(head -c 400 $o/logs/$lab.err.txt 2>/dev/null | tr '\n' ' ')"
echo "watchdog.txt: $(cat $o/logs/watchdog.txt 2>/dev/null | tr '\n' ';')"
echo "disk-plan.txt: $(cat $o/logs/disk-plan.txt 2>/dev/null)"
echo "disk.log: samples $(grep -c 'home=' $o/logs/disk.log 2>/dev/null) home min $(sed -n 's/.*home=\([0-9]*\).*/\1/p' $o/logs/disk.log 2>/dev/null | sort -n | head -1) max $(sed -n 's/.*home=\([0-9]*\).*/\1/p' $o/logs/disk.log 2>/dev/null | sort -n | tail -1); shm min $(sed -n 's/.*shm=\([0-9]*\).*/\1/p' $o/logs/disk.log 2>/dev/null | sort -n | head -1) max $(sed -n 's/.*shm=\([0-9]*\).*/\1/p' $o/logs/disk.log 2>/dev/null | sort -n | tail -1)"
echo "suite.log: $(cat $o/suite.log 2>/dev/null | tr '\n' ';')"
echo "archive.txt: $(grep -E '^(commit|tree|archsize|du-mib|free-before|manifest)' $o/archive.txt 2>/dev/null | tr '\n' ';')"
echo "build-warnings.txt: $(grep -c . $o/build-warnings.txt 2>/dev/null) lines; build 'Warning(s)' lines: $(zcat $o/build.log.gz 2>/dev/null | grep -E 'Warning\(s\)|Error\(s\)' | sort | uniq -c | tr '\n' ';')"
echo "script-check: $(grep -E '^(checked|rc)' $o/logs/script-check.txt 2>/dev/null | tr '\n' ';')"
echo "rows.tsv: $(grep -c . $o/rows.tsv 2>/dev/null) rows, sha256 $(sha256sum $o/rows.tsv 2>/dev/null | cut -d' ' -f1)"
echo "hashes.txt: sha256 $(sha256sum $o/hashes.txt 2>/dev/null | cut -d' ' -f1), $(grep -c . $o/hashes.txt 2>/dev/null) files; -c: $(cd $o 2>/dev/null && sha256sum -c --quiet hashes.txt >/dev/null 2>&1 && echo OK || echo FAIL)"
[ -e "$o-35c" ] && echo "35c folder: $o-35c present" || echo "35c folder: none"
exit 0
