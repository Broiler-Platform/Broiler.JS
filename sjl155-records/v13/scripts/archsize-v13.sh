#!/usr/bin/env bash
# archsize-v13.sh <commit40> [<stage>]: the size of a clean git archive of the commit (spec 4.8; RECOVERED report L291
# "with the command line, the cut list and '629 7052 658657280'"). Prints the command line, the cut list and
# "<MiB> <files> <bytes>"; with <stage>, also saves it at $NOTES/notes/<stage>-archsize-<c8>.txt (before the keep
# decision). MiB is the byte count rounded up. The cut list is what the archive leaves out: nothing (the whole commit,
# docs/ included).
set -euo pipefail
HERE=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd -P)
# shellcheck source=lib-v13.sh
. "$HERE/lib-v13.sh"
c=${1:?commit40}; stage=${2:-}
is_hex40 "$c" || die "commit $c is not 40 hex"
git -C "$REPO" cat-file -e "$c^{commit}" || die "commit $c not in $REPO"
out=$(
  echo "# $(utc) archsize of $c in $REPO"
  echo "command: git -C $REPO archive --format=tar $c | wc -c; git -C $REPO ls-tree -r --name-only $c | wc -l"
  echo "cut list: none (the whole commit, docs/ included)"
  archsize_line "$REPO" "$c"
)
echo "$out"
if [ -n "$stage" ]; then
  mkdir -p "$NOTES/notes"; echo "$out" > "$NOTES/notes/$stage-archsize-${c:0:8}.txt"
fi
