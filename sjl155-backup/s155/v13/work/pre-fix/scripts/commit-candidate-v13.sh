#!/usr/bin/env bash
# commit-candidate-v13.sh <commit folder> <candidate40> <parent40> <tree40> <message file> <declared list> <deleted.txt>
#                         [--folder <path prefix>] [--allow-prefix <prefix>]... [--no-backup]
# Spec 5.4 (N-15). Between runs only. Checks, in order: gated.txt "none"; every gated step of the candidate in
# <commit folder>/<step> at rc 0 (check-step.rc), its hashes.txt checking, its archive.txt naming the candidate; step c
# either rc 0 or answer 90a's fail-then-pass (c/STEPC.txt), whose c-35c is then rc 0; the candidate's parent = HEAD =
# <parent40>, its tree = <tree40>, its message cmp-equal to <message file>; the worktree on $BRANCH with
# `git status --porcelain --ignored` empty; the second path guard and greps; the frozen blobs and the Frontend freeze
# at the candidate. Then `git merge --ff-only <candidate40>`, so the committed object IS the gated object (never amended, no new
# commit made here); HEAD = candidate checked; label-map.txt written (and hashed into the folder's label-map.sha256);
# the bundle remade and verified (PR-155-16); backup-v13.sh called (86a) unless --no-backup.
set -euo pipefail
HERE=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd -P)
# shellcheck source=lib-v13.sh
. "$HERE/lib-v13.sh"

[ $# -ge 7 ] || die "usage: commit-candidate-v13.sh <commit folder> <candidate40> <parent40> <tree40> <message> <declared> <deleted> [--folder <p>] [--allow-prefix <p>]... [--no-backup]"
CD=$1; CAND=$2; PAR=$3; TREE40=$4; MSG=$5; DECL=$6; DEL=$7; shift 7
guard_args=(); backup=1
while [ $# -gt 0 ]; do
  case "$1" in
    --folder|--allow-prefix) guard_args+=("$1" "${2:?}"); shift 2 ;;
    --no-backup) backup=0; shift ;;
    *) die "unknown option $1" ;;
  esac
done
for x in "$CAND" "$PAR" "$TREE40"; do is_hex40 "$x" || die "$x is not a full 40-hex id"; done
LOGC=$CD/commit-candidate.txt
say() { echo "$*" | tee -a "$LOGC"; }
no() { say "REFUSED $*"; exit 1; }
mkdir -p "$CD"
say "=== commit-candidate $CAND at $(utc)"

case "$(cat "$LOGS/gated.txt" 2>/dev/null || echo none)" in none*) ;; *) no "a gated run holds the lock" ;; esac

# the gated steps
declare -A LABEL
for s in $STEPS_ALL; do
  d=$CD/$s
  [ -d "$d" ] || no "step folder $d missing"
  (cd "$d" && sha256sum -c --quiet hashes.txt) || no "$d/hashes.txt does not check"
  [ "$(sed -n 's/^commit //p' "$d/archive.txt")" = "$CAND" ] || no "$d was not taken at $CAND"
  rc=$(cat "$d/check-step.rc" 2>/dev/null || echo missing)
  LABEL[$s]=$s
  if [ "$s" = c ] && [ "$rc" = 10 ] && grep -q '^fail-then-pass-90a c -> c-35c$' "$d/STEPC.txt" 2>/dev/null; then
    (cd "$CD/c-35c" && sha256sum -c --quiet hashes.txt) || no "$CD/c-35c/hashes.txt does not check"
    [ "$(cat "$CD/c-35c/check-step.rc")" = 0 ] || no "c-35c is not rc 0"
    LABEL[c]=c-35c; say "step c: answer 90a's fail-then-pass, label c -> c-35c"
  elif [ "$rc" != 0 ]; then no "step $s check-step.rc is $rc"; fi
  say "step $s: ${LABEL[$s]} rc 0, hashes OK"
done

# the object
[ "$(git -C "$WT" rev-parse HEAD)" = "$PAR" ] || no "HEAD is not $PAR"
[ "$(git -C "$WT" rev-parse "$CAND^")" = "$PAR" ] || no "the candidate's parent is not $PAR"
[ "$(git -C "$WT" rev-list --parents -n1 "$CAND" | wc -w)" = 2 ] || no "the candidate has more than one parent"
[ "$(git -C "$WT" rev-parse "$CAND^{tree}")" = "$TREE40" ] || no "the candidate's tree is not $TREE40"
git -C "$WT" cat-file commit "$CAND" | sed '1,/^$/d' > "$CD/.candidate-message"
cmp -s "$CD/.candidate-message" "$MSG" || { rm -f "$CD/.candidate-message"; no "the candidate's message is not cmp-equal to $MSG"; }
rm -f "$CD/.candidate-message"
[ "$(git -C "$WT" symbolic-ref --short HEAD)" = "$BRANCH" ] || no "the worktree is not on $BRANCH"
[ -z "$(git -C "$WT" status --porcelain --ignored)" ] || no "the worktree is not clean (status --porcelain --ignored)"

# the second path guard and greps, the freeze at the candidate
bash "$HERE/pathguard-v13.sh" "$WT" "$PAR" "$CAND" "$DECL" "$DEL" ${guard_args[@]+"${guard_args[@]}"} >> "$LOGC" 2>&1 || no "path guard (see $LOGC)"
gf=(); for ((i = 0; i < ${#guard_args[@]}; i += 2)); do [ "${guard_args[i]}" != --folder ] || gf=(--folder "${guard_args[i+1]}"); done
bash "$HERE/greps-v13.sh" "$WT" "$PAR" "$CAND" ${gf[@]+"${gf[@]}"} >> "$LOGC" 2>&1 || no "greps (see $LOGC)"
for e in "${FROZEN[@]}"; do
  p=${e%%:*}; b=${e##*:}
  [ "$(git -C "$WT" rev-parse -q --verify "$CAND:$p" || echo absent)" = "$b" ] || no "frozen $p is not $b at the candidate"
done
git -C "$WT" diff --quiet "$FREEZE_BASE" "$CAND" -- "$FREEZE_PATHSPEC" || no "the Frontend freeze moved"
say "path guard, greps, frozen blobs and Frontend freeze: OK"

git -C "$WT" merge --ff-only "$CAND" >> "$LOGC" 2>&1 || no "git merge --ff-only failed"
[ "$(git -C "$WT" rev-parse HEAD)" = "$CAND" ] || no "HEAD is not the candidate after the merge"
say "committed: HEAD = $CAND (the gated object), tree $TREE40, parent $PAR"

: > "$CD/label-map.txt"
for s in $STEPS_ALL; do printf '%s\t%s\n' "$s" "${LABEL[$s]}" >> "$CD/label-map.txt"; done
sha256sum "$CD/label-map.txt" > "$CD/label-map.sha256"
say "label map: $(tr '\t\n' '= ' < "$CD/label-map.txt")"

mkdir -p "$(dirname "$BUNDLE_PATH")"
git -C "$WT" bundle create "$BUNDLE_PATH.new" "$BRANCH" >> "$LOGC" 2>&1 || no "bundle create failed"
git -C "$WT" bundle verify "$BUNDLE_PATH.new" >> "$LOGC" 2>&1 || no "bundle verify failed"
mv -f "$BUNDLE_PATH.new" "$BUNDLE_PATH"
say "bundle $BUNDLE_PATH $(sha "$BUNDLE_PATH") head $(git -C "$WT" rev-parse "$BRANCH")"
if [ "$backup" = 1 ]; then bash "$HERE/backup-v13.sh" "$CD/backup-message.txt" | tee -a "$LOGC"; else say "backup: not called (--no-backup)"; fi
say "COMMIT-CANDIDATE OK"
