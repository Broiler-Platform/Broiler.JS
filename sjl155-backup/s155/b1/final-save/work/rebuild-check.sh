#!/usr/bin/env bash
# rebuild-check.sh <blob id> <masked copy> <expected sha256>: pipes the saved blob (git cat-file, read only, in
# /home/user/broiler.js) into rebuild-check.py with MASK_PAT_E from config-v13.sh. FINAL-SAVE. cwd sjl-rest2.
set -euo pipefail
. /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/scripts/config-v13.sh
GIT_OPTIONAL_LOCKS=0 git -C /home/user/broiler.js cat-file blob "$1" | MASK_PAT_E=$EMAIL_RE python3 -I -B /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/final-save/work/rebuild-check.py "$2" "$3"
