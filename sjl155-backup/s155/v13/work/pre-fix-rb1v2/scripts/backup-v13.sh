#!/usr/bin/env bash
# backup-v13.sh <message file> [--remote <url or name>] [--no-push]    (spec 5.5; answer 86a; REPLAN 5)
# A backup commit of the records: tree = only sjl155-backup/ (the files of $BACKUP_SRC: records and hash lists),
# parents (1) the previous backup tip (the remote branch's, read by git ls-remote; none for the first) and (2) the
# $BRANCH head of $WT; message from <message file>. Built in $REPO's object store with a temporary index file of its
# own (never the repository's index, never a worktree write). Hygiene before the push: no e-mail address of the user
# (git config user.email) anywhere, no other e-mail address outside the two trailer lines, no secret-shaped string, no
# model identifier outside the two trailers, the trailers exactly as carried ($TRAILERS_FILE) as the message's last two
# lines, the subject "SJL-15: ". Push: <tip>:refs/heads/$BACKUP_BRANCH, fast-forward only, never --force; then
# git ls-remote must equal the local tip, logged in $BACKUP_PLAN. --no-push stops after the hygiene check (nothing is
# written to any object store; commit-candidate-v13.sh uses it before its fast-forward). msgcheck-v13.sh is V13CHECKed
# before it runs.
set -euo pipefail
HERE=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd -P)
# shellcheck source=lib-v13.sh
. "$HERE/lib-v13.sh"
msg=${1:?message file}; shift
remote=$BACKUP_REMOTE; push=1
while [ $# -gt 0 ]; do
  case "$1" in --remote) remote=$2; shift 2 ;; --no-push) push=0; shift ;; *) die "unknown option $1" ;; esac
done
[ -d "$BACKUP_SRC" ] || die "$BACKUP_SRC missing"
[ -f "$msg" ] || die "message $msg missing"

# hygiene
fail=0
hy() { echo "HYGIENE FAIL $*"; fail=1; }
v13run "$HERE/msgcheck-v13.sh" "$msg" "$TRAILERS_FILE" > /dev/null || hy "the message does not pass msgcheck-v13.sh (or its V13CHECK failed)"
ue=$(git -C "$REPO" config user.email || true)
mapfile -t TR < <(grep . "$TRAILERS_FILE")
EMAIL='[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}'
SECRET='(gh[pousr]_[A-Za-z0-9]{20,}|github_pat_[A-Za-z0-9_]{20,}|sk-[A-Za-z0-9_-]{20,}|AKIA[0-9A-Z]{16}|-----BEGIN [A-Z ]*PRIVATE KEY-----|xox[abp]-[A-Za-z0-9-]{10,})'
MODEL='[Cc]laude[- ]?(([0-9]+([.-][0-9]+)*)|[Oo]pus|[Ss]onnet|[Hh]aiku)'
scan() { # scan <label> <file>: the trailer lines are the message's own and are exempt from the e-mail and model checks
  local f=$2 body
  body=$(grep -vxF -e "${TR[0]}" -e "${TR[1]}" "$f" || true)
  if [ -n "$ue" ] && grep -qF -- "$ue" "$f"; then hy "$1: the user's e-mail address"; fi
  if printf '%s\n' "$body" | grep -qE -- "$EMAIL"; then hy "$1: an e-mail address outside the trailers"; fi
  if grep -qE -- "$SECRET" "$f"; then hy "$1: a secret-shaped string"; fi
  if printf '%s\n' "$body" | grep -qE -- "$MODEL"; then hy "$1: a model identifier outside the trailers"; fi
  return 0
}
scan message "$msg"
while IFS= read -r -d '' f; do scan "${f#"$BACKUP_SRC"/}" "$f"; done < <(find "$BACKUP_SRC" -type f -print0 | LC_ALL=C sort -z)
[ "$fail" = 0 ] || { echo "backup: hygiene failed; nothing made or pushed"; exit 1; }
echo "hygiene OK"
[ "$push" = 1 ] || { echo "backup: --no-push; hygiene only, nothing made or pushed"; exit 0; }

# the tree: only sjl155-backup/
tmpd=$(mktemp -d "${TMPDIR:-/tmp}/backup-v13.XXXXXX"); trap 'rm -rf "$tmpd"' EXIT
export GIT_INDEX_FILE=$tmpd/index
git -C "$REPO" read-tree --empty
while IFS= read -r -d '' f; do
  rel=${f#"$BACKUP_SRC"/}
  b=$(git -C "$REPO" hash-object -w --no-filters -- "$f")
  git -C "$REPO" update-index --add --cacheinfo "100644,$b,sjl155-backup/$rel"
done < <(find "$BACKUP_SRC" -type f -print0 | LC_ALL=C sort -z)
tree=$(git -C "$REPO" write-tree)
unset GIT_INDEX_FILE
prev=$(git -C "$REPO" ls-remote "$remote" "refs/heads/$BACKUP_BRANCH" | cut -f1)
head=$(git -C "$WT" rev-parse "$BRANCH")
parents=(); [ -z "$prev" ] || { git -C "$REPO" cat-file -e "$prev^{commit}" 2>/dev/null || git -C "$REPO" fetch -q "$remote" "refs/heads/$BACKUP_BRANCH"; parents+=(-p "$prev"); }
parents+=(-p "$head")
tip=$(git -C "$REPO" commit-tree "$tree" "${parents[@]}" -F "$msg")
echo "backup commit $tip tree $tree parents ${prev:-none} $head"
git -C "$REPO" push "$remote" "$tip:refs/heads/$BACKUP_BRANCH"
got=$(git -C "$REPO" ls-remote "$remote" "refs/heads/$BACKUP_BRANCH" | cut -f1)
[ "$got" = "$tip" ] || { echo "backup: ls-remote reads $got, not $tip"; exit 1; }
mkdir -p "$(dirname "$BACKUP_PLAN")"
echo "$(utc) backup pushed: $BACKUP_BRANCH = $tip (tree $tree; parents ${prev:-none} $head); ls-remote equal" >> "$BACKUP_PLAN"
echo "backup OK $tip"
