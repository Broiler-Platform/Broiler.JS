#!/usr/bin/env bash
# merge-v13.sh <commit-2 folder> <message file> [--plan] [--no-backup] [--resume]
# Spec 5.8; answer 97a ("Base 783e5759, merge after 2"): the redo's one merge, main (docs only) into $BRANCH after commit
# 2, R1 on top. MERGE_RULE=after-commit-2 only. Between runs only, like commit-candidate-v13.sh ($LOGS/gate.lock taken
# with flock -n for the whole run, gated.txt "none", live() empty); it launches nothing and takes no gated step: the merge
# changes $MERGE_PREFIX alone, so it builds and compares nothing (97a: "main (docs only) is merged after commit 2").
# Its folder is $MERGE_DIR (confined, spec 1.2 item 10); it writes merge.txt, merge-paths.txt, merge-deleted.txt,
# merge-tree.txt, merge-id.txt and, last, hashes.txt.
# Checks, in order (any failure: "REFUSED ...", rc 1, nothing moved):
#  1. commit 2 is closed and is the branch head: <commit-2 folder>/commit-id.txt at HASHCHECK OK, id MERGE_AFTER_ID,
#     naming C2; its label-map.txt checking at label-map.sha256 and HASHCHECK OK; HEAD = C2 on $BRANCH; the worktree
#     clean (status --porcelain --ignored); GIT_INDEX_FILE unset;
#  2. main has not moved: $MERGE_MAIN_REF in $REPO is MERGE_MAIN (read-only; otherwise conditional NEXT_Q (main moved));
#     the merge base of C2 and MERGE_MAIN is WORK_BASE = REF_BASE; MERGE_MAIN is not already in C2;
#  3. main changed $MERGE_PREFIX alone against WORK_BASE (`git diff --quiet WORK_BASE MERGE_MAIN -- . ':(exclude)docs'`,
#     and every root entry but docs equal); the branch changed nothing under $MERGE_PREFIX (C2:docs = WORK_BASE:docs);
#  4. the tree, index-free: C2's root tree with its docs entry replaced by MERGE_MAIN's (git ls-tree / git mktree; no
#     index file read or written, no worktree write); checked to be the union where docs only differ:
#     `git diff --quiet C2 <tree> -- . ':(exclude)docs'`, `git diff --quiet MERGE_MAIN <tree> -- docs`, and
#     the name-status of C2..<tree> equal to that of WORK_BASE..MERGE_MAIN;
#  5. the message: msgcheck-v13.sh passing on <message file> (subject "SJL-15: ", the two trailers exact);
#  6. the object: `git commit-tree <tree> -p C2 -p MERGE_MAIN -F <message file>`; its parents in that order, its tree,
#     its message cmp-equal to the file;
#  7. the path guard limited to main's paths under $MERGE_PREFIX: pathguard-v13.sh C2 <merge> with the declared list
#     and deleted.txt taken from WORK_BASE..MERGE_MAIN, --folder docs/ --allow-prefix docs/ (each changed path is one of
#     main's, every one under docs/, deletions only as main's); the frozen blobs at the merge (freeze_at: the 12-08 file
#     required from here) and the Frontend freeze;
#  8. unless --no-backup, $MERGE_DIR/backup-message.txt present and its hygiene passing (backup-v13.sh --no-push).
# --plan stops here (the object exists, nothing moved: "MERGE-PLAN OK <merge40>"). Otherwise merge-id.txt is written
# ("merge TAB <merge40>"; the session lists it in the cont list before the next gated step, which reads it through
# docs_hops), then `git -C $WT merge --ff-only <merge40>` (the merge object IS the checked object, like a commit,
# spec 5.4), HEAD checked, the bundle remade and verified (PR-155-16), backup-v13.sh called (86a) unless --no-backup.
# --resume: when HEAD is already the merge merge-id.txt names, only the bundle and the backup are taken.
# The greps of spec 5.6 are not run: they read the redo's own added lines, and the merge adds main's merged text only.
# Every v13 script it calls is V13CHECKed first (v13run).
set -euo pipefail
HERE=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd -P)
# shellcheck source=lib-v13.sh
. "$HERE/lib-v13.sh"

[ $# -ge 2 ] || die "usage: merge-v13.sh <commit-2 folder> <message file> [--plan] [--no-backup] [--resume]"
C2D=$1; MSG=$2; shift 2
plan=0; backup=1; resume=0
while [ $# -gt 0 ]; do
  case "$1" in --plan) plan=1; shift ;; --no-backup) backup=0; shift ;; --resume) resume=1; shift ;; *) die "unknown option $1" ;; esac
done
MD=$MERGE_DIR
confine "$MD" "\$MERGE_DIR" || exit 2   # spec 1.2 item 10, before the first write
[ -n "${B1_LIST_SHA256:-}" ] || die "B1_LIST_SHA256 unset"
[ -f "$MSG" ] || die "message $MSG missing"
mkdir -p "$MD"
LOGM=$MD/merge.txt
say() { echo "$*" | tee -a "$LOGM"; }
no() { say "REFUSED $*"; exit 1; }
say "=== merge-v13 at $(utc)$( [ "$plan" = 1 ] && echo ' (plan)')$( [ "$resume" = 1 ] && echo ' (resume)')"
[ "$MERGE_RULE" = after-commit-2 ] || no "MERGE_RULE=$MERGE_RULE: no merge object is made (spec 5.8)"
[ -n "${WORK_BASE:-}" ] && [ "$WORK_BASE" = "$REF_BASE" ] || no "WORK_BASE_RULE=$WORK_BASE_RULE: the merge after commit 2 needs the branch based at REF_BASE (answer 97a)"
[ -z "${GIT_INDEX_FILE:-}" ] || no "GIT_INDEX_FILE is set (the merge is made without an index)"

# between runs only: the lock, gated.txt, live()
mkdir -p "$LOGS"
exec 8>>"$LOGS/gate.lock"
flock -n 8 || no "the gate lock is held (a gated run is waiting or running)"
case "$(cat "$LOGS/gated.txt" 2>/dev/null || echo none)" in none*) ;; *) no "gated.txt is not none" ;; esac
hits=$(live $$) || no "live(): $(echo "$hits" | tr '\n' ';')"

bundle_and_backup() {
  mkdir -p "$(dirname "$BUNDLE_PATH")"
  git -C "$WT" bundle create "$BUNDLE_PATH.new" "$BRANCH" >> "$LOGM" 2>&1 || no "bundle create failed"
  git -C "$WT" bundle verify "$BUNDLE_PATH.new" >> "$LOGM" 2>&1 || no "bundle verify failed"
  mv -f "$BUNDLE_PATH.new" "$BUNDLE_PATH"
  say "bundle $BUNDLE_PATH $(sha "$BUNDLE_PATH") head $(git -C "$WT" rev-parse "$BRANCH")"
  if [ "$backup" = 1 ]; then v13run "$HERE/backup-v13.sh" "$MD/backup-message.txt" | tee -a "$LOGM"; else say "backup: not called (--no-backup)"; fi
  say "MERGE OK"
  hash_folder "$MD"   # last: hashes.txt covers merge.txt and the ids
}
if [ "$resume" = 1 ]; then
  m=$(awk -F'\t' '$1=="merge"{print $2}' "$MD/$MERGE_ID_FILE" 2>/dev/null || true)
  is_hex40 "$m" || no "--resume: $MD/$MERGE_ID_FILE names no merge"
  [ "$(git -C "$WT" rev-parse HEAD)" = "$m" ] || no "--resume: HEAD is not the merge $m"
  bundle_and_backup; exit 0
fi

# 1. commit 2: closed, the branch head
cf=$C2D/$COMMIT_ID_FILE
hc "$cf" 2>/dev/null || no "$cf: HASHCHECK FAIL"
[ "$(grep -c . "$cf")" = 1 ] || no "$cf is not one line"
CID=$(awk -F'\t' 'NF==2{print $1}' "$cf"); C2=$(awk -F'\t' 'NF==2{print $2}' "$cf")
[ "$CID" = "$MERGE_AFTER_ID" ] || no "$cf names commit $CID, not $MERGE_AFTER_ID (the merge follows commit $MERGE_AFTER_ID)"
is_hex40 "$C2" || no "$cf names no 40-hex commit"
[ -f "$C2D/label-map.txt" ] && sha256sum -c --quiet "$C2D/label-map.sha256" > /dev/null 2>&1 || no "$C2D: the label map does not check (commit $CID is not closed)"
hc "$C2D/label-map.txt" 2>/dev/null || no "$C2D/label-map.txt: HASHCHECK FAIL"
[ "$(git -C "$WT" symbolic-ref --short HEAD)" = "$BRANCH" ] || no "the worktree is not on $BRANCH"
[ "$(git -C "$WT" rev-parse HEAD)" = "$C2" ] || no "HEAD is not commit $CID ($C2)"
[ -z "$(git -C "$WT" status --porcelain --ignored)" ] || no "the worktree is not clean (status --porcelain --ignored)"
say "commit $CID $C2: closed (label map), the head of $BRANCH, clean"

# 2. main
mm=$(git -C "$REPO" rev-parse -q --verify "$MERGE_MAIN_REF^{commit}" 2>/dev/null || echo none)
[ "$mm" = "$MERGE_MAIN" ] || no "$MERGE_MAIN_REF is $mm, not $MERGE_MAIN: main moved (conditional NEXT_Q, main moved); nothing is merged"
[ "$(git -C "$WT" merge-base "$C2" "$MERGE_MAIN")" = "$WORK_BASE" ] || no "the merge base of $C2 and $MERGE_MAIN is not $WORK_BASE"
! git -C "$WT" merge-base --is-ancestor "$MERGE_MAIN" "$C2" || no "$MERGE_MAIN is already in $C2"
say "main $MERGE_MAIN_REF = $MERGE_MAIN; merge base $WORK_BASE"

# 3. docs only on main's side, nothing under docs/ on the branch's
DOCS=${MERGE_PREFIX%/}
git -C "$WT" diff --quiet "$WORK_BASE" "$MERGE_MAIN" -- . ":(exclude)$DOCS" || no "main changes paths outside $MERGE_PREFIX against $WORK_BASE (a merge with a product change is a gated step of its own: conditional NEXT_Q, main moved)"
[ "$(git -C "$WT" ls-tree "$WORK_BASE" | awk -F'\t' -v d="$DOCS" '$2 != d')" = "$(git -C "$WT" ls-tree "$MERGE_MAIN" | awk -F'\t' -v d="$DOCS" '$2 != d')" ] || no "main's root entries other than $DOCS differ from $WORK_BASE's"
bd=$(git -C "$WT" rev-parse -q --verify "$WORK_BASE:$DOCS" || echo none); cd2=$(git -C "$WT" rev-parse -q --verify "$C2:$DOCS" || echo none)
md=$(git -C "$WT" rev-parse -q --verify "$MERGE_MAIN:$DOCS" || echo none)
[ "$bd" != none ] && [ "$md" != none ] || no "$DOCS is not a tree at $WORK_BASE and $MERGE_MAIN"
[ "$cd2" = "$bd" ] || no "the branch changed $MERGE_PREFIX ($C2:$DOCS is $cd2, $WORK_BASE:$DOCS is $bd): not the docs-only union this procedure makes"
git -C "$WT" diff --name-status --no-renames "$WORK_BASE" "$MERGE_MAIN" > "$MD/main-name-status.txt"
awk -F'\t' '$1!="D"{print $2}' "$MD/main-name-status.txt" | LC_ALL=C sort -u > "$MD/merge-paths.txt"
awk -F'\t' '$1=="D"{print $2}' "$MD/main-name-status.txt" | LC_ALL=C sort -u > "$MD/merge-deleted.txt"
say "main's change: $(grep -c . "$MD/main-name-status.txt" || true) paths ($(cut -f1 "$MD/main-name-status.txt" | LC_ALL=C sort | uniq -c | tr -s ' ' | tr '\n' ';')), all under $MERGE_PREFIX"

# 4. the tree, index-free: C2's root with main's docs entry
TREE=$(git -C "$WT" ls-tree "$C2" | awk -F'\t' -v d="$DOCS" -v m="$md" 'BEGIN{OFS="\t"} { if ($2 == d) { split($1, a, " "); $1 = a[1] " " a[2] " " m; n++ } print } END{ if (n != 1) exit 3 }' | git -C "$WT" mktree) || no "mktree failed"
is_hex40 "$TREE" || no "mktree gave no tree"
git -C "$WT" diff --quiet "$C2" "$TREE" -- . ":(exclude)$DOCS" || no "the tree differs from commit $CID's outside $MERGE_PREFIX"
git -C "$WT" diff --quiet "$MERGE_MAIN" "$TREE" -- "$DOCS" || no "the tree's $MERGE_PREFIX differs from main's"
[ "$(git -C "$WT" diff --name-status --no-renames "$C2" "$TREE")" = "$(cat "$MD/main-name-status.txt")" ] || no "the tree's change against commit $CID is not main's change against $WORK_BASE"
[ "$(git -C "$WT" diff --name-only "$MERGE_MAIN" "$TREE" | LC_ALL=C sort)" = "$(git -C "$WT" diff --name-only "$WORK_BASE" "$C2" | LC_ALL=C sort)" ] || no "the tree's change against main is not the branch's change against $WORK_BASE"
echo "$TREE" > "$MD/merge-tree.txt"
say "tree $TREE: commit $CID's tree with main's $MERGE_PREFIX ($md); the union where docs only differ, checked"

# 5. the message
v13run "$HERE/msgcheck-v13.sh" "$MSG" "$TRAILERS_FILE" >> "$LOGM" 2>&1 || no "msgcheck (see $LOGM)"

# 6. the object (no index, no worktree write)
M=$(git -C "$WT" commit-tree "$TREE" -p "$C2" -p "$MERGE_MAIN" -F "$MSG") || no "commit-tree failed"
[ "$(git -C "$WT" rev-list --parents -n1 "$M")" = "$M $C2 $MERGE_MAIN" ] || no "the merge's parents are not $C2 $MERGE_MAIN"
[ "$(git -C "$WT" rev-parse "$M^{tree}")" = "$TREE" ] || no "the merge's tree is not $TREE"
git -C "$WT" cat-file commit "$M" | sed '1,/^$/d' > "$MD/.merge-message"
cmp -s "$MD/.merge-message" "$MSG" || { rm -f "$MD/.merge-message"; no "the merge's message is not cmp-equal to $MSG"; }
rm -f "$MD/.merge-message"
say "merge object $M (parents $C2 $MERGE_MAIN, tree $TREE)"

# 7. the path guard over main's paths under docs/, the freeze at the merge
v13run "$HERE/pathguard-v13.sh" "$WT" "$C2" "$M" "$MD/merge-paths.txt" "$MD/merge-deleted.txt" --folder "$MERGE_PREFIX" --allow-prefix "$MERGE_PREFIX" >> "$LOGM" 2>&1 || no "path guard (see $LOGM)"
freeze_at "$WT" "$M" merge >> "$LOGM" 2>&1 || no "a frozen blob or the Frontend freeze at the merge (see $LOGM; the 12-08 file is required from the merge on)"
say "path guard (main's paths under $MERGE_PREFIX), frozen blobs and Frontend freeze: OK"

# 8. the backup's prerequisites, before anything moves
if [ "$backup" = 1 ]; then
  [ -f "$MD/backup-message.txt" ] || no "$MD/backup-message.txt missing"
  v13run "$HERE/backup-v13.sh" "$MD/backup-message.txt" --no-push >> "$LOGM" 2>&1 || no "the backup's hygiene check failed (see $LOGM)"
fi
if [ "$plan" = 1 ]; then say "MERGE-PLAN OK $M (nothing moved)"; exit 0; fi

printf 'merge\t%s\n' "$M" > "$MD/$MERGE_ID_FILE"
say "merge id: $MD/$MERGE_ID_FILE (the session lists it in the cont list before the next gated step)"
git -C "$WT" merge --ff-only "$M" >> "$LOGM" 2>&1 || no "git merge --ff-only failed"
[ "$(git -C "$WT" rev-parse HEAD)" = "$M" ] || no "HEAD is not the merge after the fast-forward"
say "merged: HEAD = $M (the checked object), no gated step taken (docs only)"
bundle_and_backup
