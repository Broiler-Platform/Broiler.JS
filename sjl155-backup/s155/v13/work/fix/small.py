GREPS = [
(r'''#   are not in a tree). Each prints "none" or its hits. rc 0 if all are none, else 1.''',
 r'''#   are not in a tree). Each prints "none" or its hits. rc 0 if all are none, 1 if any hit, 2 if a git command fails
#   (a wrong repository or an id it does not hold never reads as "none").'''),
(r'''[ "${1:-}" != --folder ] || folder=${2:?prefix}
for x in "$par" "$cand"; do [[ "$x" =~ ^[0-9a-f]{40}$ ]] || { echo "$x is not 40 hex" >&2; exit 2; }; done''',
 r'''[ "${1:-}" != --folder ] || folder=${2:?prefix}
case "$folder" in ?*/) ;; *) echo "--folder must be non-empty and end in /" >&2; exit 2 ;; esac
for x in "$par" "$cand"; do [[ "$x" =~ ^[0-9a-f]{40}$ ]] || { echo "$x is not 40 hex" >&2; exit 2; }; done
for x in "$par" "$cand"; do git -C "$repo" cat-file -e "$x^{commit}" 2>/dev/null || { echo "$x is not a commit in $repo" >&2; exit 2; }; done'''),
(r'''added=$(git -C "$repo" diff -U0 "$par" "$cand" | grep -E '^\+' | grep -vE '^\+\+\+ ' || true)
comments=$(git -C "$repo" grep -h -E '^\s*(//|/\*|\*)' "$cand" -- "$folder*.cs" 2>/dev/null || true)''',
 r'''diffout=$(git -C "$repo" diff -U0 "$par" "$cand") || { echo "git diff failed" >&2; exit 2; }
# added lines: a "+++ " line is a file header only right after a "--- " line; any other "+" line is content
added=$(printf '%s\n' "$diffout" | awk '/^--- / {h=1; next} h && /^\+\+\+ / {h=0; next} {h=0} /^\+/ {print}')
grc=0; comments=$(git -C "$repo" grep -h -E '^\s*(//|/\*|\*)' "$cand" -- "$folder*.cs" 2>&1) || grc=$?
[ "$grc" = 0 ] || [ "$grc" = 1 ] || { echo "git grep failed (rc $grc): $comments" >&2; exit 2; }
[ "$grc" = 0 ] || comments=""'''),
]
PATHGUARD = [
(r'''    --folder) folder=$2; shift 2 ;;''',
 r'''    --folder) folder=${2:-}; [ -n "$folder" ] || { echo "--folder must not be empty" >&2; exit 2; }; shift 2 ;;'''),
(r'''#  - nothing under Broiler.ECMAScript/ (PR-155-3), conformance/, scripts/, docs/ or .github/ unless --allow-prefix
#    names it (the brief declares it);''',
 r'''#  - nothing under Broiler.ECMAScript/ (PR-155-3), conformance/, scripts/, docs/ or .github/ unless --allow-prefix
#    names it (the brief declares it); under Broiler.ECMAScript/ only Broiler.ECMAScript/docs/ can ever be allowed,
#    whatever --allow-prefix says (PR-155-3: no product path outside its docs/);
#  - --folder and every --allow-prefix non-empty and ending in "/" (else rc 2);'''),
(r'''for x in "$par" "$cand"; do [[ "$x" =~ ^[0-9a-f]{40}$ ]] || { echo "$x is not 40 hex" >&2; exit 2; }; done
lst() {''',
 r'''for x in "$par" "$cand"; do [[ "$x" =~ ^[0-9a-f]{40}$ ]] || { echo "$x is not 40 hex" >&2; exit 2; }; done
for x in ${folder:+"$folder"} ${allow[@]+"${allow[@]}"}; do case "$x" in ?*/) ;; *) echo "prefix '$x' must be non-empty and end in /" >&2; exit 2 ;; esac; done
lst() {'''),
(r'''ns=$(git -C "$repo" diff --name-status --no-renames "$par" "$cand")''',
 r'''ns=$(git -C "$repo" diff --name-status --no-renames "$par" "$cand") || { echo "git diff failed" >&2; exit 2; }'''),
(r'''      ok=0; for a in ${allow[@]+"${allow[@]}"}; do case "$p" in "$a"*) ok=1 ;; esac; done''',
 r'''      ok=0; for a in ${allow[@]+"${allow[@]}"}; do case "$p" in "$a"*) ok=1 ;; esac; done
      case "$p" in Broiler.ECMAScript/docs/*) ;; Broiler.ECMAScript/*) ok=0 ;; esac   # PR-155-3, hard-coded'''),
]
MSGCHECK = [
(r'''#   (4) no ".cs:N" and no scratch path or label;''',
 r'''#   (4) no ".cs:N" and no scratch path (b1/, logs-v13, scratchpad, sjl-rest, /tmp/claude); step and development
#       labels (dev-..., c-35c) are reported on an INFO line only, which never changes rc (carry-forward 42);'''),
(r'''LABELS='\.cs:[0-9]|(^|[^A-Za-z0-9_])(dev-[0-9a-z]|c-35c)|b1/|logs-v13|scratchpad|sjl-rest|/tmp/claude'
h=$(printf '%s\n' "$body" | grep -nE -- "$LABELS" || true)
[ -z "$h" ] && ok "(4) no .cs:N, scratch path or label" || ko "(4) $h"''',
 r'''PATHS='\.cs:[0-9]|b1/|logs-v13|scratchpad|sjl-rest|/tmp/claude'
h=$(printf '%s\n' "$body" | grep -nE -- "$PATHS" || true)
[ -z "$h" ] && ok "(4) no .cs:N or scratch path" || ko "(4) $h"
LABELS='(^|[^A-Za-z0-9_])(dev-[0-9a-z]|c-35c)'
h=$(printf '%s\n' "$body" | grep -nE -- "$LABELS" || true)
[ -z "$h" ] && echo "INFO labels: none" || echo "INFO labels (for information only, carry-forward 42): $(echo "$h" | tr '\n' ' ')"'''),
]
