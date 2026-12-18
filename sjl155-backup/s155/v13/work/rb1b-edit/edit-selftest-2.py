import sys
p = sys.argv[1]
s = open(p).read()
old = 'echo "== 15. syntax"\n'
assert s.count(old) == 1
new = r'''echo "== 19. the merge after commit 2, the 12-08 file, docs-only commits before a step (answer 97a; spec 5.8, 1.2 items 5, 8)"
# main: a docs-only child of the base C1 (a late frozen file, as the 12-08 file is to 783e5759), at refs/heads/selftest-main;
# MAIN19B adds a path outside docs/. The fixture repository's own branch main is left at C1.
G -C "$R" checkout -q --detach "$C1"
echo "late frozen text" > "$R/docs/evidence/late.md"; echo "main's records" > "$R/docs/main-only.md"
G -C "$R" add -A; G -C "$R" commit -qm "main19"; MAIN19=$(git -C "$R" rev-parse HEAD)
echo "outside" > "$R/outside19.txt"; G -C "$R" add -A; G -C "$R" commit -qm "main19b"; MAIN19B=$(git -C "$R" rev-parse HEAD)
G -C "$R" checkout -q main
G -C "$R" branch -f selftest-main "$MAIN19"
LATE=$(git -C "$R" rev-parse "$MAIN19:docs/evidence/late.md")
export SELFTEST_MERGE_MAIN_ENV=$MAIN19 SELFTEST_LATE_BLOB_ENV=$LATE
FZ() { rc_of bash -c '. "$1"; freeze_at "$2" "$3" "$4"' x "$L" "$R" "$@"; }
t "19a freeze: commit 1 before the merge, the late file absent (97a)" 0 "$(FZ "$CAND" 1)"
t "19a the absent-before-the-merge line" yes "$(has '^frozen absent-before-the-merge docs/evidence/late.md \(commit 1 contains ')"
t "19a freeze: commit 3a without the merge, the file absent: FAIL" 1 "$(FZ "$CAND" 3a)"
t "19a freeze: the reference, absent-at-reference" 0 "$(FZ "$C1" -)"
t "19a freeze: main holds the file at its blob" 0 "$(FZ "$MAIN19" -)"
AM=$(git -C "$WT" commit-tree "$CAND^{tree}" -p "$MAIN19" -m "am19")
t "19a freeze: after the merge the file is required (absent: FAIL)" 1 "$(FZ "$AM" -)"
t "19a freeze: under MERGE_RULE=refuse commit 1's absence is a FAIL" 1 "$(SELFTEST_MERGE_RULE_ENV=refuse FZ "$CAND" 1)"
# commit 2 (the branch head CAND, closed: its id file, its label map) and the merge's messages
C19=$S/b1/c19; idfile c19 2 "$CAND"
printf 'a\ta\nb\tb\nc\tc\n' > "$C19/label-map.txt"; sha256sum "$C19/label-map.txt" > "$C19/label-map.sha256"
mkdir -p "$C19/c"; echo "commit $CAND" > "$C19/c/archive.txt"; hashf "$C19/c"
{ echo "# batch $(utcnow) selftest c19 label map"; sha256sum "$C19/label-map.txt"; } >> "$CONT"
good "merge main into the branch after commit 2" "Docs only." > "$ROOT/msg19.txt"
mkdir -p "$S/b1/merge"; good "backup after the merge" "Body." > "$S/b1/merge/backup-message.txt"
MG=(bash "$HERE/merge-v13.sh" "$C19" "$ROOT/msg19.txt")
t "19b HEAD is commit 2 and clean" "$CAND" "$(git -C "$WT" rev-parse HEAD)"
G -C "$R" branch -f selftest-main "$MAIN19B"
t "19b main moved: refused (1)" 1 "$(rc_of "${MG[@]}" --no-backup)"
t "19b its reason (conditional NEXT_Q, main moved)" yes "$(has '^REFUSED refs/heads/selftest-main is [0-9a-f]{40}, not [0-9a-f]{40}: main moved')"
t "19c main changing a path outside docs/: refused (1)" 1 "$(SELFTEST_MERGE_MAIN_ENV=$MAIN19B rc_of "${MG[@]}" --no-backup)"
t "19c its reason" yes "$(has '^REFUSED main changes paths outside docs/')"
G -C "$R" branch -f selftest-main "$MAIN19"
t "19d a commit folder whose id is not 2: refused (1)" 1 "$(rc_of bash "$HERE/merge-v13.sh" "$S/b1/x1" "$ROOT/msg19.txt" --no-backup)"
t "19d its reason" yes "$(has '^REFUSED .*names commit 1, not 2')"
printf 'Merge branch main\n' > "$ROOT/msg19b.txt"
t "19e a default merge message: refused by msgcheck (1)" 1 "$(rc_of bash "$HERE/merge-v13.sh" "$C19" "$ROOT/msg19b.txt" --no-backup)"
( flock "$LG/gate.lock" sleep 3 ) & lk=$!; sleep 1
t "19f while the gate lock is held: refused (1)" 1 "$(rc_of "${MG[@]}" --no-backup)"
wait "$lk" || true
t "19g MERGE_RULE=refuse: no merge (1)" 1 "$(SELFTEST_MERGE_RULE_ENV=refuse rc_of "${MG[@]}" --no-backup)"
t "19h --plan: the object made and checked, nothing moved (0)" 0 "$(rc_of "${MG[@]}" --plan)"
t "19h the MERGE-PLAN line" yes "$(has '^MERGE-PLAN OK [0-9a-f]{40} \(nothing moved\)$')"
t "19h HEAD unchanged" "$CAND" "$(git -C "$WT" rev-parse HEAD)"
tipb=$(git -C "$ROOT/backup-remote.git" rev-parse refs/heads/claude/busy-lamport-m3yprr-sjl155-backup)
t "19i the merge: rc 0" 0 "$(rc_of "${MG[@]}")"
M19=$(awk -F'\t' '$1=="merge"{print $2}' "$S/b1/merge/merge-id.txt")
t "19i HEAD is the merge (a fast-forward to the checked object)" "$M19" "$(git -C "$WT" rev-parse HEAD)"
t "19i its parents: commit 2, then main" "$M19 $CAND $MAIN19" "$(git -C "$WT" rev-list --parents -n1 "$M19")"
t "19i outside docs/ its tree is commit 2's" 0 "$(rc_of git -C "$WT" diff --quiet "$CAND" "$M19" -- . ':(exclude)docs')"
t "19i its docs/ is main's" "$(git -C "$WT" rev-parse "$MAIN19:docs")" "$(git -C "$WT" rev-parse "$M19:docs")"
t "19i the path guard read main's paths only" yes "$(has '^pathguard [0-9a-f]{40}\.\.[0-9a-f]{40}: 2 changed, 2 declared \(incl\. 0 deleted\)$' "$S/b1/merge/merge.txt")"
t "19i the 12-08-like file required and present at the merge" yes "$(has '^frozen OK docs/evidence/late.md ' "$S/b1/merge/merge.txt")"
t "19i the bundle verifies" 0 "$(rc_of git -C "$WT" bundle verify "$S/b1/bundle/sjl-15-5.bundle")"
t "19i the backup after: parents the previous tip, then the merge" "$tipb $M19" "$(git -C "$R" rev-list --parents -n1 "$(git -C "$ROOT/backup-remote.git" rev-parse refs/heads/claude/busy-lamport-m3yprr-sjl155-backup)" | cut -d' ' -f2-)"
t "19i the merge folder checks at its hashes.txt" 0 "$(cd "$S/b1/merge" && rc_of sha256sum -c --quiet hashes.txt)"
t "19i no gated step: nothing launched (launch-events.log names no merge label)" no "$(has 'merge' "$LG/launch-events.log")"
t "19j --resume takes the bundle and the backup only (0)" 0 "$(rc_of "${MG[@]}" --resume --no-backup)"
t "19j a second merge is refused (HEAD is no longer commit 2)" 1 "$(rc_of "${MG[@]}" --no-backup)"
{ echo "# batch $(utcnow) selftest merge id"; sha256sum "$S/b1/merge/merge-id.txt"; } >> "$CONT"
# a step after the merge and R1 (docs only), compared with commit 2's folders (spec 1.2 item 8; the head only)
export GIT_INDEX_FILE=$ROOT/index19
git -C "$WT" read-tree "$M19"; git -C "$WT" update-index --add --cacheinfo "100644,$(echo r1 | git -C "$WT" hash-object -w --stdin),docs/r1.md"; T19=$(git -C "$WT" write-tree)
git -C "$WT" read-tree "$M19"; git -C "$WT" update-index --add --cacheinfo "100644,$(echo n | git -C "$WT" hash-object -w --stdin),Broiler.JS/Broiler.JavaScript.Compiler/N19.cs"; T19B=$(git -C "$WT" write-tree)
unset GIT_INDEX_FILE
R119=$(git -C "$WT" commit-tree "$T19" -p "$M19" -m "r1"); X3A=$(git -C "$WT" commit-tree "$T19" -p "$R119" -m "x3a"); idfile x19a 3a "$X3A"
bash "$HERE/cleanup-v13.sh" > /dev/null
t "19k 3a over R1 over the merge, A3_PREV commit 2's folder: the head passes (0)" 0 "$(A3_PREV=b1/c19 rc_of bash "$HERE/run-step-v13.sh" x19a-c c "$X3A" "$S/b1/x19a/c")"
t "19k env.txt records both docs-only commits" yes "$([ "$(has "^docs-only hop $R119 docs-only " "$S/b1/x19a/c/env.txt")" = yes ] && [ "$(has "^docs-only hop $M19 merge " "$S/b1/x19a/c/env.txt")" = yes ] && echo yes || echo no)"
t "19k the late file at its blob at 3a" yes "$(has '^frozen OK docs/evidence/late.md ' "$S/b1/x19a/c/freeze.txt")"
bash "$HERE/cleanup-v13.sh" > /dev/null
N19=$(git -C "$WT" commit-tree "$T19B" -p "$M19" -m "n19"); X3B=$(git -C "$WT" commit-tree "$T19B" -p "$N19" -m "x3b"); idfile x19b 3b "$X3B"
t "19l a commit between that changes a path outside docs/: refused (2)" 2 "$(A3_PREV=b1/c19 rc_of bash "$HERE/run-step-v13.sh" x19b-c c "$X3B" "$S/b1/x19b/c")"
t "19l its reason" yes "$(has 'changes paths outside docs/ against its first parent' "$S/b1/x19b/c/logs/run-step.log")"
bash "$HERE/cleanup-v13.sh" > /dev/null
X3C=$(git -C "$WT" commit-tree "$CAND^{tree}" -p "$CAND" -m "x3c"); idfile x19c 3a "$X3C"
t "19m 3a without the merge: the late file absent after commit 2 is refused (91)" 91 "$(A3_PREV=b1/c19 rc_of bash "$HERE/run-step-v13.sh" x19c-c c "$X3C" "$S/b1/x19c/c")"
t "19m its freeze line" yes "$(has '^frozen FAIL docs/evidence/late.md want [0-9a-f]{40} found absent \(commit 3a\)$' "$S/b1/x19c/c/freeze.txt")"
bash "$HERE/cleanup-v13.sh" > /dev/null
X1L=$(git -C "$WT" commit-tree "$CAND^{tree}" -p "$C1" -m "x1l"); idfile x19d 1 "$X1L"
t "19n commit 1 before the merge, the late file absent: the head passes (0)" 0 "$(A3_PREV=ref rc_of bash "$HERE/run-step-v13.sh" x19d-c c "$X1L" "$S/b1/x19d/c")"
bash "$HERE/cleanup-v13.sh" > /dev/null
echo "# edited" >> "$S/b1/merge/merge-id.txt"
t "19o merge-id.txt not at its listed sum: the hop is refused (2)" 2 "$(A3_PREV=b1/c19 rc_of bash "$HERE/run-step-v13.sh" x19e-c c "$X3A" "$S/b1/x19a/c2")"
t "19o its reason" yes "$(has 'merge-id.txt: HASHCHECK FAIL' "$S/b1/x19a/c2/logs/run-step.log")"
sed -i '$d' "$S/b1/merge/merge-id.txt"
bash "$HERE/cleanup-v13.sh" > /dev/null
unset SELFTEST_MERGE_MAIN_ENV SELFTEST_LATE_BLOB_ENV

echo "== 15. syntax"
'''
s = s.replace(old, new)
# the header: the sections
old2 = '''# check-ref-v13.py facts on fixtures. Section 17 checks the output confinement; section 14 the backup's hygiene on real'''
assert s.count(old2) == 1
s = s.replace(old2, '''# check-ref-v13.py facts on fixtures. Section 19 takes merge-v13.sh (answer 97a) in the throwaway repository: its
# refusals, a merge to its end with the backup after, the 12-08 rule (freeze_at) and docs-only commits before a step.
# Section 17 checks the output confinement; section 14 the backup's hygiene on real''')
open(p, "w").write(s)
print("edited")
