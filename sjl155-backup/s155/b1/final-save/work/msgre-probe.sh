#!/usr/bin/env bash
# msgre-probe.sh <path>...: prints "<yes|no>\t<path>" for whether each staged-relative path matches BACKUP_MSG_RE
# (sourced from config-v13.sh the way backup-v13.sh gets it; the pattern's value is never printed). FINAL-SAVE.
set -euo pipefail
. /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/scripts/config-v13.sh
for p in "$@"; do if [[ "$p" =~ $BACKUP_MSG_RE ]]; then printf 'yes\t%s\n' "$p"; else printf 'no\t%s\n' "$p"; fi; done
