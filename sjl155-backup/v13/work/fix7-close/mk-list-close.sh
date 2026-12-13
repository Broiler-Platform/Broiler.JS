#!/usr/bin/env bash
# mk-list-close.sh: v13 fix 7's close: rebuild v13's list (every file of scripts/, absolute paths, sha256sum) and
# MANIFEST.sha256 (the same relative path set as the fixer's MANIFEST, kept in work/pre-fix-7c/, new sums).
set -euo pipefail
V=/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13
( for f in "$V"/scripts/*; do [ -f "$f" ] && echo "$f"; done | LC_ALL=C sort | xargs -d '\n' sha256sum ) > "$V/scripts-sha256-v13.txt.new"
mv "$V/scripts-sha256-v13.txt.new" "$V/scripts-sha256-v13.txt"
( cd "$V" && sed -E 's/^[0-9a-f]{64}  //' "$V/work/pre-fix-7c/MANIFEST.sha256" | xargs -d '\n' sha256sum ) > "$V/MANIFEST.sha256.new"
mv "$V/MANIFEST.sha256.new" "$V/MANIFEST.sha256"
sha256sum "$V/scripts-sha256-v13.txt" "$V/MANIFEST.sha256"
