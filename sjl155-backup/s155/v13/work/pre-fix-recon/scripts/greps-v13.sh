#!/usr/bin/env bash
# greps-v13.sh <repo> <parent40> <candidate40> [--folder <prefix>]   (spec 5.6; RECOVERED report L141, L339, L533)
# Over the added lines of `git diff -U0 <parent> <candidate>` ("+++" headers excluded) and over the comment lines of
# the .cs files under --folder at the candidate (default Broiler.JS/Broiler.JavaScript.Compiler/):
#   (1) "\.cs:[0-9]"   (2) scratch labels   (3) model identifiers (anywhere in the tree's added lines; commit trailers
#   are not in a tree). Each prints "none" or its hits. rc 0 if all are none, 1 if any hit, 2 if a git command fails
#   (a wrong repository or an id it does not hold never reads as "none").
set -euo pipefail
[ $# -ge 3 ] || { echo "usage: greps-v13.sh <repo> <parent40> <candidate40> [--folder <prefix>]" >&2; exit 2; }
repo=$1; par=$2; cand=$3; shift 3
folder=Broiler.JS/Broiler.JavaScript.Compiler/
[ "${1:-}" != --folder ] || folder=${2:?prefix}
case "$folder" in ?*/) ;; *) echo "--folder must be non-empty and end in /" >&2; exit 2 ;; esac
for x in "$par" "$cand"; do [[ "$x" =~ ^[0-9a-f]{40}$ ]] || { echo "$x is not 40 hex" >&2; exit 2; }; done
for x in "$par" "$cand"; do git -C "$repo" cat-file -e "$x^{commit}" 2>/dev/null || { echo "$x is not a commit in $repo" >&2; exit 2; }; done
CSN='\.cs:[0-9]'
# step and folder labels, development and review labels, scratch paths (the brief may add its own with GREPS_EXTRA_RE)
LABELS='(^|[^A-Za-z0-9_])(dev-[0-9a-z]|c[0-9][a-z]?[0-9]*-dev[0-9]|c-35c|e-(eval|annexb|class)-neg|R-[0-9]+[a-z]?-[0-9]+)|b1/|logs-v13|scratchpad|sjl-rest|/tmp/claude'
[ -z "${GREPS_EXTRA_RE:-}" ] || LABELS="$LABELS|$GREPS_EXTRA_RE"
# MODEL_RE from config-v13.sh (anchored on model-name tokens; the pattern names no identifier itself)
# shellcheck source=config-v13.sh
. "$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd -P)/config-v13.sh"
MODEL=$MODEL_RE
diffout=$(git -C "$repo" diff -U0 "$par" "$cand") || { echo "git diff failed" >&2; exit 2; }
# added lines: a "+++ " line is a file header only right after a "--- " line; any other "+" line is content
added=$(printf '%s\n' "$diffout" | awk '/^--- / {h=1; next} h && /^\+\+\+ / {h=0; next} {h=0} /^\+/ {print}')
grc=0; comments=$(git -C "$repo" grep -h -E '^\s*(//|/\*|\*)' "$cand" -- "$folder*.cs" 2>&1) || grc=$?
[ "$grc" = 0 ] || [ "$grc" = 1 ] || { echo "git grep failed (rc $grc): $comments" >&2; exit 2; }
[ "$grc" = 0 ] || comments=""
rc=0
one() { # one <name> <regex> <text> [count-only]: a model-identifier hit is counted with its line numbers, never printed
  local hits; hits=$(printf '%s\n' "$3" | grep -nE -- "$2" || true)
  if [ -z "$hits" ]; then echo "$1: none"; return 0; fi
  echo "$1: $(printf '%s\n' "$hits" | grep -c .) hit(s)"; rc=1
  if [ -n "${4:-}" ]; then echo "  at line(s) $(printf '%s\n' "$hits" | cut -d: -f1 | head -50 | tr '\n' ' ')"
  else printf '%s\n' "$hits" | cut -d: -f2- | sed 's/^/  /' | head -50; fi
}
one "added lines .cs:N" "$CSN" "$added"
one "added lines labels" "$LABELS" "$added"
one "added lines model identifiers" "$MODEL" "$added" count-only
one "comment lines under $folder .cs:N" "$CSN" "$comments"
one "comment lines under $folder labels" "$LABELS" "$comments"
echo "greps rc=$rc"
exit $rc
