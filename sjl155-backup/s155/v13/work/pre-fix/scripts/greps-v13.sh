#!/usr/bin/env bash
# greps-v13.sh <repo> <parent40> <candidate40> [--folder <prefix>]   (spec 5.6; RECOVERED report L141, L339, L533)
# Over the added lines of `git diff -U0 <parent> <candidate>` ("+++" headers excluded) and over the comment lines of
# the .cs files under --folder at the candidate (default Broiler.JS/Broiler.JavaScript.Compiler/):
#   (1) "\.cs:[0-9]"   (2) scratch labels   (3) model identifiers (anywhere in the tree's added lines; commit trailers
#   are not in a tree). Each prints "none" or its hits. rc 0 if all are none, else 1.
set -euo pipefail
[ $# -ge 3 ] || { echo "usage: greps-v13.sh <repo> <parent40> <candidate40> [--folder <prefix>]" >&2; exit 2; }
repo=$1; par=$2; cand=$3; shift 3
folder=Broiler.JS/Broiler.JavaScript.Compiler/
[ "${1:-}" != --folder ] || folder=${2:?prefix}
for x in "$par" "$cand"; do [[ "$x" =~ ^[0-9a-f]{40}$ ]] || { echo "$x is not 40 hex" >&2; exit 2; }; done
CSN='\.cs:[0-9]'
# step and folder labels, development and review labels, scratch paths (the brief may add its own with GREPS_EXTRA_RE)
LABELS='(^|[^A-Za-z0-9_])(dev-[0-9a-z]|c[0-9][a-z]?[0-9]*-dev[0-9]|c-35c|e-(eval|annexb|class)-neg|R-[0-9]+[a-z]?-[0-9]+)|b1/|logs-v13|scratchpad|sjl-rest|/tmp/claude'
[ -z "${GREPS_EXTRA_RE:-}" ] || LABELS="$LABELS|$GREPS_EXTRA_RE"
# a model family name followed by a version or tier: the pattern names no identifier itself
MODEL='[Cc]laude[- ]?(([0-9]+([.-][0-9]+)*)|[Oo]pus|[Ss]onnet|[Hh]aiku)'
added=$(git -C "$repo" diff -U0 "$par" "$cand" | grep -E '^\+' | grep -vE '^\+\+\+ ' || true)
comments=$(git -C "$repo" grep -h -E '^\s*(//|/\*|\*)' "$cand" -- "$folder*.cs" 2>/dev/null || true)
rc=0
one() { # one <name> <regex> <text>
  local hits; hits=$(printf '%s\n' "$3" | grep -E -- "$2" || true)
  if [ -z "$hits" ]; then echo "$1: none"; else echo "$1: $(printf '%s\n' "$hits" | grep -c .) hit(s)"; printf '%s\n' "$hits" | sed 's/^/  /' | head -50; rc=1; fi
}
one "added lines .cs:N" "$CSN" "$added"
one "added lines labels" "$LABELS" "$added"
one "added lines model identifiers" "$MODEL" "$added"
one "comment lines under $folder .cs:N" "$CSN" "$comments"
one "comment lines under $folder labels" "$LABELS" "$comments"
echo "greps rc=$rc"
exit $rc
