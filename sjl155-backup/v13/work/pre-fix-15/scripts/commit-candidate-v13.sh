#!/usr/bin/env bash
# commit-candidate-v13.sh <commit folder> <candidate40> <parent40> <tree40> <message file> <declared list> <deleted.txt>
#     [--folder <path prefix/>] [--allow-prefix <prefix/>]... [--records <records file> --quoted <quoted lines>]
#     [--no-backup] [--resume]
# Spec 5.4 (N-15). <commit folder> must lie under the configured roots (confine, spec 1.2 item 10). Between runs only: it takes $LOGS/gate.lock with flock -n for its whole run, and refuses while
# gated.txt is not "none" or live() finds a launcher, run, wrap, run-step, dotnet or run_test262.py. Checks, in order:
# the commit folder's commit-id.txt (HASHCHECK OK, naming <candidate40>); every gated step of the candidate in
# <commit folder>/<step> at rc 0 (check-step.rc, its last SUMMARY line agreeing), its hashes.txt checking, its
# archive.txt naming the candidate, its env.txt naming the candidate and the current B1_LIST_SHA256, every step under
# the same A3_PREV and the same A3_ALLOW sum (the frozen file's current sum), and launch-events.log's last
# "exit <label> rc=0"; step c either rc 0 or answer 90a's fail-then-pass (c/STEPC.txt), whose c-35c is then rc 0 at
# its hashes, or (v13 fix 11, answer 136a) run-step's timing-only stop outside 90a (c/STEPC.txt 'stop', its run's exit
# rc 10, check-step.rc 10) of a commit in lib-v13.sh STEPC_OWNER_IDS whose folder holds the owner record stepc-owner.txt,
# listed by step d's first launch there (the earliest launch-events start line naming <commit folder>/d by out= in any
# spelling or by d's label; a folder holding d with no such line is refused; close of fix 11) (lib-v13.sh stepc_owner;
# its steps a, b and c may then name STEPC_OWNER_PRIOR_LIST, the list fix
# 11 superseded, in place of the current one; v13 fix 13, 2026-12-16, answer 147a: per commit, the commit's own row of
# lib's owner table names its answer, dated text and prior list, 3c 136a c67f0b3d and 3e 147a ce7bddb5), c -> c-35c
# either way; the candidate's parent = HEAD = <parent40>,
# one parent, its tree = <tree40>, its message cmp-equal to
# <message file> and passing msgcheck-v13.sh; the worktree on $BRANCH with `git status --porcelain --ignored` empty;
# the second path guard and greps; the frozen blobs and the Frontend freeze at the candidate (lib-v13.sh freeze_at: the
# 12-08 file absent only before the merge, answer 97a); one parent (a merge is merge-v13.sh's); unless --no-backup, the
# backup message present and its hygiene passing (backup-v13.sh --no-push). Then label-map.txt is written (and hashed
# into label-map.sha256) BEFORE `git merge --ff-only <candidate40>`, so the committed object IS the gated object (never
# amended, no new commit made here); HEAD = candidate checked; the bundle remade and verified (PR-155-16);
# backup-v13.sh called (86a) unless --no-backup. Every v13 script it calls is V13CHECKed first (v13run).
# --resume: when HEAD is already the candidate and the label map checks, only the bundle and the backup are taken.
set -euo pipefail
HERE=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd -P)
# shellcheck source=lib-v13.sh
. "$HERE/lib-v13.sh"

[ $# -ge 7 ] || die "usage: commit-candidate-v13.sh <commit folder> <candidate40> <parent40> <tree40> <message> <declared> <deleted> [options]"
CD=$1; CAND=$2; PAR=$3; TREE40=$4; MSG=$5; DECL=$6; DEL=$7; shift 7
confine "$CD" "<commit folder>" || exit 2   # spec 1.2 item 10, before the first write
guard_args=(); backup=1; resume=0; mc_args=()
while [ $# -gt 0 ]; do
  case "$1" in
    --folder|--allow-prefix) guard_args+=("$1" "${2:?}"); shift 2 ;;
    --records|--quoted) mc_args+=("$1" "${2:?}"); shift 2 ;;
    --no-backup) backup=0; shift ;;
    --resume) resume=1; shift ;;
    *) die "unknown option $1" ;;
  esac
done
for x in "$CAND" "$PAR" "$TREE40"; do is_hex40 "$x" || die "$x is not a full 40-hex id"; done
[ -n "${B1_LIST_SHA256:-}" ] || die "B1_LIST_SHA256 unset"
LOGC=$CD/commit-candidate.txt
say() { echo "$*" | tee -a "$LOGC"; }
no() { say "REFUSED $*"; exit 1; }
mkdir -p "$CD"
say "=== commit-candidate $CAND at $(utc)$( [ "$resume" = 1 ] && echo ' (resume)')"

# between runs only: the lock, gated.txt, live()
mkdir -p "$LOGS"
exec 8>>"$LOGS/gate.lock"
flock -n 8 || no "the gate lock is held (a gated run is waiting or running)"
case "$(cat "$LOGS/gated.txt" 2>/dev/null || echo none)" in none*) ;; *) no "gated.txt is not none" ;; esac
hits=$(live $$) || no "live(): $(echo "$hits" | tr '\n' ';')"

bundle_and_backup() {
  mkdir -p "$(dirname "$BUNDLE_PATH")"
  git -C "$WT" bundle create "$BUNDLE_PATH.new" "$BRANCH" >> "$LOGC" 2>&1 || no "bundle create failed"
  git -C "$WT" bundle verify "$BUNDLE_PATH.new" >> "$LOGC" 2>&1 || no "bundle verify failed"
  mv -f "$BUNDLE_PATH.new" "$BUNDLE_PATH"
  say "bundle $BUNDLE_PATH $(sha "$BUNDLE_PATH") head $(git -C "$WT" rev-parse "$BRANCH")"
  if [ "$backup" = 1 ]; then v13run "$HERE/backup-v13.sh" "$CD/backup-message.txt" | tee -a "$LOGC"; else say "backup: not called (--no-backup)"; fi
  say "COMMIT-CANDIDATE OK"
}
if [ "$resume" = 1 ]; then
  [ "$(git -C "$WT" rev-parse HEAD)" = "$CAND" ] || no "--resume: HEAD is not the candidate"
  [ -f "$CD/label-map.sha256" ] && sha256sum -c --quiet "$CD/label-map.sha256" > /dev/null 2>&1 || no "--resume: the label map does not check"
  bundle_and_backup; exit 0
fi

# the commit's id (90a's scope) from its hashed file
cf=$CD/$COMMIT_ID_FILE
hc "$cf" 2>/dev/null || no "$cf: HASHCHECK FAIL"
CID=$(awk -F'\t' 'NF==2{print $1}' "$cf" | head -1)
[ "$(awk -F'\t' 'NF==2{print $2}' "$cf" | head -1)" = "$CAND" ] || no "$cf does not name $CAND"

# v13 fix 11 (answer 136a, ruling (lxxvii)): a commit in lib-v13.sh STEPC_OWNER_IDS whose step c took the owner route
# (c/STEPC.txt 'stop') keeps its steps a, b and c as taken under STEPC_OWNER_PRIOR_LIST, the list fix 11 superseded.
# v13 fix 13 (2026-12-16, answer 147a, ruling (lxxxviii)): per commit, from lib's owner table: the commit's own row's
# prior list (3c: c67f0b3d, fix 11, 136a; 3e: ce7bddb5, fix 13, 147a), its line naming that row's fix, answer and ruling
carry=""; carry_fix=""; carry_ans=""; carry_rul=""
if [ -f "$CD/c/STEPC.txt" ] && [ "$(cat "$CD/c/STEPC.txt")" = stop ]; then
  for x in $STEPC_OWNER_IDS; do
    [ "$CID" != "$x" ] || { carry=${STEPC_OWNER_PRIOR_LIST_OF[$x]}; carry_fix=${STEPC_OWNER_FIX_OF[$x]}; carry_ans=${STEPC_OWNER_ANSWER_OF[$x]}; carry_rul=${STEPC_OWNER_RULING_OF[$x]}; }
  done
fi

# the gated steps
declare -A LABEL
prev_seen=""; allow_seen=""
for s in $STEPS_ALL; do
  d=$CD/$s
  [ -d "$d" ] || no "step folder $d missing"
  (cd "$d" && sha256sum -c --quiet hashes.txt) > /dev/null 2>&1 || no "$d/hashes.txt does not check"
  [ "$(sed -n 's/^commit //p' "$d/archive.txt")" = "$CAND" ] || no "$d was not taken at $CAND"
  grep -q "^label=[^ ]* step=$s commit=$CAND " "$d/env.txt" || no "$d/env.txt does not name step $s at $CAND"
  if ! grep -qx "B1_LIST_SHA256=$B1_LIST_SHA256" "$d/env.txt"; then
    { [ -n "$carry" ] && case "$s" in a|b|c) true ;; *) false ;; esac && grep -qx "B1_LIST_SHA256=$carry" "$d/env.txt"; } \
      || no "$d was taken under another v13 list than $B1_LIST_SHA256"
    say "step $s: taken under the v13 list $carry, which v13 fix $carry_fix superseded; kept as taken (answer $carry_ans, ruling $carry_rul)"
  fi
  grep -q "^commit id $CID from " "$d/env.txt" || no "$d/env.txt does not carry commit id $CID"
  pv=$(sed -n 's/^A3_PREV=//p' "$d/env.txt"); [ -z "$prev_seen" ] || [ "$pv" = "$prev_seen" ] || no "$d was taken with A3_PREV=$pv, another step with $prev_seen"; prev_seen=$pv
  al=$(sed -n 's/^A3_ALLOW sha256 //p' "$d/env.txt"); al=${al:-none}
  [ -z "$allow_seen" ] || [ "$al" = "$allow_seen" ] || no "$d was taken with A3_ALLOW sum $al, another step with $allow_seen"; allow_seen=$al
  lab=$(sed -n 's/^label=\([^ ]*\) .*/\1/p' "$d/env.txt")
  ex=$(grep -E "^[0-9TZ:-]+ exit $lab rc=" "$LOGS/launch-events.log" 2>/dev/null | tail -1 | sed 's/.* rc=//')
  # v13 fix 11 (136a): step c's owner route ends its run at rc 10 (run-step's 35c/73a stop); stepc_owner decides below
  # (close of fix 11: only with c/check-step.rc 10 as well, so that a step c at rc 0 never passes on that exit)
  [ "$ex" = 0 ] || { [ "$s" = c ] && [ "$ex" = 10 ] && [ -f "$d/STEPC.txt" ] && [ "$(cat "$d/STEPC.txt")" = stop ] \
    && [ -f "$d/check-step.rc" ] && [ "$(cat "$d/check-step.rc")" = 10 ]; } || no "launch-events.log's last exit line for $lab is not rc=0"
  rc=$(cat "$d/check-step.rc" 2>/dev/null || echo missing)
  srcl=$(grep -E '^SUMMARY ' "$d/check-step.txt" 2>/dev/null | tail -1 | sed 's/.* rc=//')
  [ "$srcl" = "$rc" ] || no "$d: check-step.txt's last SUMMARY rc ($srcl) is not check-step.rc ($rc)"
  LABEL[$s]=$s
  if [ "$s" = c ] && [ "$rc" = 10 ] && grep -qx 'fail-then-pass-90a c -> c-35c' "$d/STEPC.txt" 2>/dev/null; then
    (cd "$CD/c-35c" && sha256sum -c --quiet hashes.txt) > /dev/null 2>&1 || no "$CD/c-35c/hashes.txt does not check"
    [ "$(cat "$CD/c-35c/check-step.rc")" = 0 ] || no "c-35c is not rc 0"
    grep -q "answer 90a, commit $CID;" "$CD/c-35c/STEPC.txt" || no "c-35c/STEPC.txt does not name commit $CID"
    LABEL[c]=c-35c; say "step c: answer 90a's fail-then-pass (commit $CID), label c -> c-35c"
  elif [ "$s" = c ] && [ "$rc" = 10 ] && [ -f "$d/STEPC.txt" ] && [ "$(cat "$d/STEPC.txt")" = stop ]; then
    # v13 fix 11 (answer 136a, ruling (lxxvii)): the timing-only stop outside 90a, continued by the owner's answer filed
    # in the folder and listed by step d's first launch there; lib-v13.sh stepc_owner checks it all. Close of fix 11
    # (review M-1): step d's first launch is the earliest launch-events 'start' line whose out= names <commit folder>/d
    # in any spelling (realpath -m -s on both sides, as launch's confine reads a path) or whose label is d's own
    # (d/env.txt); a folder holding a step d with no such line is refused; the call's own time only with no step d
    dcan=$(realpath -m -s -- "$CD/d")
    dlab=$( [ ! -f "$CD/d/env.txt" ] || sed -n 's/^label=\([^ ]*\) .*/\1/p' "$CD/d/env.txt" )
    dfirst=$( [ ! -f "$LOGS/launch-events.log" ] \
      || awk '$2=="start" { o=""; for (i=4;i<=NF;i++) if (substr($i,1,4)=="out=") { o=substr($i,5); break }; print $1, $3, o }' "$LOGS/launch-events.log" \
      | while read -r w lb o; do
          if { [ -n "$dlab" ] && [ "$lb" = "$dlab" ]; } || { [ -n "$o" ] && [ "$(realpath -m -s -- "$o")" = "$dcan" ]; }; then echo "$w"; fi
        done | LC_ALL=C sort | sed -n 1p )
    if [ -z "$dfirst" ]; then
      [ ! -e "$CD/d" ] || no "step c: $CD/d exists but launch-events.log holds no start line for it (out= in any spelling, or its label ${dlab:-none}): step d's first launch cannot be read"
      dfirst=$(utc)
    fi
    ow=$(stepc_owner "$CD" "$CID" "$dfirst") || no "step c: $(echo "$ow" | tail -1)"
    say "$ow"
    LABEL[c]=c-35c; say "step c: answer ${STEPC_OWNER_ANSWER_OF[$CID]}'s owner record (commit $CID), label c -> c-35c"
  elif [ "$rc" != 0 ]; then no "step $s check-step.rc is $rc"; fi
  say "step $s: ${LABEL[$s]} rc 0, hashes, env and exit line OK"
done
if [ "$allow_seen" != none ]; then
  af=$(sed -n 's/^A3_ALLOW=//p' "$CD/a/env.txt")
  [ "$(sha "$af" 2>/dev/null || echo missing)" = "$allow_seen" ] || no "the allow file $af is no longer at $allow_seen (it is frozen)"
fi

# the object
[ "$(git -C "$WT" rev-parse HEAD)" = "$PAR" ] || no "HEAD is not $PAR"
[ "$(git -C "$WT" rev-parse "$CAND^")" = "$PAR" ] || no "the candidate's parent is not $PAR"
case "$MERGE_RULE" in refuse|after-commit-2) ;; *) no "MERGE_RULE=$MERGE_RULE is not refuse or after-commit-2" ;; esac
[ "$(git -C "$WT" rev-list --parents -n1 "$CAND" | wc -w)" = 2 ] || no "the candidate has more than one parent (a merge is made only by merge-v13.sh; spec 5.8)"
[ "$(git -C "$WT" rev-parse "$CAND^{tree}")" = "$TREE40" ] || no "the candidate's tree is not $TREE40"
git -C "$WT" cat-file commit "$CAND" | sed '1,/^$/d' > "$CD/.candidate-message"
cmp -s "$CD/.candidate-message" "$MSG" || { rm -f "$CD/.candidate-message"; no "the candidate's message is not cmp-equal to $MSG"; }
rm -f "$CD/.candidate-message"
v13run "$HERE/msgcheck-v13.sh" "$MSG" "$TRAILERS_FILE" ${mc_args[@]+"${mc_args[@]}"} >> "$LOGC" 2>&1 || no "msgcheck (see $LOGC)"
[ "$(git -C "$WT" symbolic-ref --short HEAD)" = "$BRANCH" ] || no "the worktree is not on $BRANCH"
[ -z "$(git -C "$WT" status --porcelain --ignored)" ] || no "the worktree is not clean (status --porcelain --ignored)"

# the second path guard and greps, the freeze at the candidate
v13run "$HERE/pathguard-v13.sh" "$WT" "$PAR" "$CAND" "$DECL" "$DEL" ${guard_args[@]+"${guard_args[@]}"} >> "$LOGC" 2>&1 || no "path guard (see $LOGC)"
gf=(); for ((i = 0; i < ${#guard_args[@]}; i += 2)); do [ "${guard_args[i]}" != --folder ] || gf=(--folder "${guard_args[i+1]}"); done
v13run "$HERE/greps-v13.sh" "$WT" "$PAR" "$CAND" ${gf[@]+"${gf[@]}"} >> "$LOGC" 2>&1 || no "greps (see $LOGC)"
freeze_at "$WT" "$CAND" "$CID" >> "$LOGC" 2>&1 || no "a frozen blob or the Frontend freeze at the candidate (see $LOGC; the 12-08 file by answer 97a)"
say "path guard, greps, msgcheck, frozen blobs and Frontend freeze: OK"
if [ "$backup" = 1 ]; then # the backup's prerequisites before anything moves
  [ -f "$CD/backup-message.txt" ] || no "$CD/backup-message.txt missing"
  v13run "$HERE/backup-v13.sh" "$CD/backup-message.txt" --no-push >> "$LOGC" 2>&1 || no "the backup's hygiene check failed (see $LOGC)"
fi

# the label map first, then the fast-forward
: > "$CD/label-map.txt"
for s in $STEPS_ALL; do printf '%s\t%s\n' "$s" "${LABEL[$s]}" >> "$CD/label-map.txt"; done
sha256sum "$CD/label-map.txt" > "$CD/label-map.sha256"
say "label map: $(tr '\t\n' '= ' < "$CD/label-map.txt") (the session lists label-map.txt in the cont list before the next commit's first step)"

git -C "$WT" merge --ff-only "$CAND" >> "$LOGC" 2>&1 || no "git merge --ff-only failed"
[ "$(git -C "$WT" rev-parse HEAD)" = "$CAND" ] || no "HEAD is not the candidate after the merge"
say "committed: HEAD = $CAND (the gated object), tree $TREE40, parent $PAR"
bundle_and_backup
