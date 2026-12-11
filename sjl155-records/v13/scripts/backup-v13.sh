#!/usr/bin/env bash
# backup-v13.sh <message file> [--remote <url or name>] [--no-push]    (spec 5.5; answer 86a; REPLAN 5)
# A backup commit of the records: tree = only sjl155-backup/ (the files of $BACKUP_SRC: records and hash lists),
# parents (1) the previous backup tip (the remote branch's, read by git ls-remote; none for the first) and (2) the
# $BRANCH head of $WT; message from <message file>. Built in $REPO's object store with a temporary index file of its
# own under $V13_TMP (never the repository's index, never a worktree write, never ${TMPDIR:-/tmp}). Hygiene before the
# push: no e-mail address (the user's, compared by its SHA-256 only, or any other) and no model identifier (MODEL_RE,
# anchored on model-name tokens, so scratch paths never match) in any line but the two exact trailer lines of a message
# file the rule names; no secret-shaped string anywhere; the trailers exactly as carried ($TRAILERS_FILE) as the
# message's last two lines, the subject "SJL-15: " (msgcheck). No address is printed or stored. Push:
# <tip>:refs/heads/$BACKUP_BRANCH, fast-forward only, never --force; then git ls-remote must equal the local tip, logged in $BACKUP_PLAN. --no-push stops after the hygiene check (nothing is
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

# hygiene (spec 5.5). No address is ever printed or stored: the user's address is held only as its SHA-256, and each
# e-mail-shaped token found is compared by its SHA-256. The two exact trailer lines are exempt from the e-mail and
# model checks only inside a message file the rule names (this <message file>, $TRAILERS_FILE, or a $BACKUP_SRC path
# matching BACKUP_MSG_RE); anywhere else a trailer line is a hit like any other line.
fail=0
hy() { echo "HYGIENE FAIL $*"; fail=1; }
v13run "$HERE/msgcheck-v13.sh" "$msg" "$TRAILERS_FILE" > /dev/null || hy "the message does not pass msgcheck-v13.sh (or its V13CHECK failed)"
[ -f "$TRAILERS_FILE" ] && [ "$(grep -c . "$TRAILERS_FILE")" = 2 ] || die "trailers file $TRAILERS_FILE must hold exactly two lines"
ue_h=$( (git -C "$REPO" config user.email 2>/dev/null || true) | tr -d '\n' | sha256sum | cut -d' ' -f1)
ue_set=$( [ -n "$(git -C "$REPO" config user.email 2>/dev/null || true)" ] && echo 1 || echo 0)
mapfile -t TR < <(grep . "$TRAILERS_FILE")
SECRET='(gh[pousr]_[A-Za-z0-9]{20,}|github_pat_[A-Za-z0-9_]{20,}|sk-[A-Za-z0-9_-]{20,}|AKIA[0-9A-Z]{16}|-----BEGIN [A-Z ]*PRIVATE KEY-----|xox[abp]-[A-Za-z0-9-]{10,})'
scan() { # scan <label> <file> <is message file: 0|1>
  local f=$2 body tok hit=0
  if [ "$3" = 1 ]; then body=$(grep -vxF -e "${TR[0]}" -e "${TR[1]}" "$f" || true); else body=$(cat "$f"); fi
  while IFS= read -r tok; do
    [ -n "$tok" ] || continue
    hit=1
    if [ "$ue_set" = 1 ] && [ "$(printf '%s' "$tok" | sha256sum | cut -d' ' -f1)" = "$ue_h" ]; then hy "$1: the user's e-mail address"; fi
  done < <(printf '%s\n' "$body" | grep -oE -- "$EMAIL_RE" || true)
  [ "$hit" = 0 ] || hy "$1: an e-mail address$( [ "$3" = 1 ] && echo ' outside the two trailer lines')"
  if grep -qE -- "$SECRET" "$f"; then hy "$1: a secret-shaped string"; fi
  if printf '%s\n' "$body" | grep -qE -- "$MODEL_RE"; then hy "$1: a model identifier$( [ "$3" = 1 ] && echo ' outside the two trailer lines')"; fi
  return 0
}
scan message "$msg" 1
while IFS= read -r -d '' f; do
  rel=${f#"$BACKUP_SRC"/}; ism=0
  if [[ "$rel" =~ $BACKUP_MSG_RE ]] || [ "$(realpath -m -- "$f")" = "$(realpath -m -- "$TRAILERS_FILE")" ]; then ism=1; fi
  scan "$rel" "$f" "$ism"
done < <(find "$BACKUP_SRC" -type f -print0 | LC_ALL=C sort -z)
[ "$fail" = 0 ] || { echo "backup: hygiene failed; nothing made or pushed"; exit 1; }
echo "hygiene OK"
[ "$push" = 1 ] || { echo "backup: --no-push; hygiene only, nothing made or pushed"; exit 0; }

# the tree: only sjl155-backup/
mkdir -p "$V13_TMP"; tmpd=$(mktemp -d "$V13_TMP/backup-v13.XXXXXX"); trap 'rm -rf "$tmpd"' EXIT   # never ${TMPDIR:-/tmp}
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
