#!/usr/bin/env bash
# cfg-probe.sh: yes/no only, whether config-v13.sh (sourced through lib-v13.sh as backup-v13.sh does) gives the values
# this stage expects for backup-v13.sh's names; never prints a value. FINAL-SAVE.
set -euo pipefail
. /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/scripts/lib-v13.sh
S=/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155
chk() { if [ "${!1}" = "$2" ]; then echo "$1 = $2: yes"; else echo "$1 = $2: no"; fi; }
chk BACKUP_SRC $S/sjl155-backup
chk REPO /home/user/broiler.js
chk WT /home/user/js-sjl155
chk BRANCH sjl-15-5
chk BACKUP_BRANCH claude/busy-lamport-m3yprr-sjl155-backup
chk BACKUP_REMOTE origin
chk BACKUP_PLAN $S/b1/notes/plan.md
chk TRAILERS_FILE $S/b1/notes/trailers.txt
chk ACTIONS_LOG $S/b1/notes/actions-v13.log
case "$V13_TMP" in $S/*) echo "V13_TMP under s155: yes" ;; /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/*) echo "V13_TMP under sjl-rest2: yes" ;; *) echo "V13_TMP under sjl-rest2: no" ;; esac
