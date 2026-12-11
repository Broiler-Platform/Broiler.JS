#!/usr/bin/env bash
# pathguard-v13.sh <repo> <parent40> <candidate40> <declared list> <deleted.txt> [--folder <prefix>] [--allow-prefix <p>]...
# Spec 5.6 (RECOVERED report L141, L163, L533). `git diff --name-status --no-renames <parent> <candidate>`:
#  - the changed paths equal the declared list plus deleted.txt ("<n> changed, <m> declared");
#  - a deletion (D) only where deleted.txt lists it, and every path deleted.txt lists is a D;
#  - with --folder, every changed path under that prefix (a brief that limits the commit to the compiler folder);
#  - nothing under Broiler.ECMAScript/ (PR-155-3), conformance/, scripts/, docs/ or .github/ unless --allow-prefix
#    names it (the brief declares it); under Broiler.ECMAScript/ only Broiler.ECMAScript/docs/ can ever be allowed,
#    whatever --allow-prefix says (PR-155-3: no product path outside its docs/);
#  - --folder and every --allow-prefix non-empty and ending in "/" (else rc 2);
# Taken before the first gated step and again before the commit. rc 0 or 1.
set -euo pipefail
[ $# -ge 5 ] || { echo "usage: pathguard-v13.sh <repo> <parent40> <candidate40> <declared> <deleted> [--folder <p>] [--allow-prefix <p>]..." >&2; exit 2; }
repo=$1; par=$2; cand=$3; decl=$4; del=$5; shift 5
folder=""; allow=()
while [ $# -gt 0 ]; do
  case "$1" in
    --folder) folder=${2:-}; [ -n "$folder" ] || { echo "--folder must not be empty" >&2; exit 2; }; shift 2 ;;
    --allow-prefix) allow+=("$2"); shift 2 ;;
    *) echo "unknown option $1" >&2; exit 2 ;;
  esac
done
for x in "$par" "$cand"; do [[ "$x" =~ ^[0-9a-f]{40}$ ]] || { echo "$x is not 40 hex" >&2; exit 2; }; done
for x in ${folder:+"$folder"} ${allow[@]+"${allow[@]}"}; do case "$x" in ?*/) ;; *) echo "prefix '$x' must be non-empty and end in /" >&2; exit 2 ;; esac; done
lst() { grep -vE '^(#|$)' "$1" | LC_ALL=C sort -u || true; }
fail=0
ns=$(git -C "$repo" diff --name-status --no-renames "$par" "$cand") || { echo "git diff failed" >&2; exit 2; }
changed=$(echo "$ns" | awk -F'\t' 'NF>=2{print $2}' | LC_ALL=C sort -u)
deleted_now=$(echo "$ns" | awk -F'\t' '$1=="D"{print $2}' | LC_ALL=C sort -u)
declared=$(lst "$decl"); dlist=$(lst "$del")
expect=$(printf '%s\n%s\n' "$declared" "$dlist" | grep -v '^$' | LC_ALL=C sort -u || true)
nc=$(echo "$changed" | grep -c . || true); nd=$(echo "$expect" | grep -c . || true)
echo "pathguard $par..$cand: $nc changed, $nd declared (incl. $(echo "$dlist" | grep -c . || true) deleted)"
if [ "$changed" != "$expect" ]; then
  fail=1
  comm -23 <(echo "$changed") <(echo "$expect") | sed 's/^/  UNDECLARED /'
  comm -13 <(echo "$changed") <(echo "$expect") | sed 's/^/  DECLARED-NOT-CHANGED /'
fi
if [ "$deleted_now" != "$dlist" ]; then
  fail=1
  comm -23 <(echo "$deleted_now") <(echo "$dlist") | sed 's/^/  DELETED-NOT-LISTED /'
  comm -13 <(echo "$deleted_now") <(echo "$dlist") | sed 's/^/  LISTED-NOT-DELETED /'
fi
while IFS= read -r p; do
  [ -n "$p" ] || continue
  if [ -n "$folder" ]; then case "$p" in "$folder"*) ;; *) echo "  OUTSIDE-FOLDER $p (not under $folder)"; fail=1 ;; esac; fi
  for g in Broiler.ECMAScript/ conformance/ scripts/ docs/ .github/; do
    case "$p" in "$g"*)
      ok=0; for a in ${allow[@]+"${allow[@]}"}; do case "$p" in "$a"*) ok=1 ;; esac; done
      case "$p" in Broiler.ECMAScript/docs/*) ;; Broiler.ECMAScript/*) ok=0 ;; esac   # PR-155-3, hard-coded
      [ "$ok" = 1 ] || { echo "  GUARDED $p (under $g, not declared by --allow-prefix)"; fail=1; } ;;
    esac
  done
done <<< "$changed"
echo "pathguard rc=$fail"
exit $fail
