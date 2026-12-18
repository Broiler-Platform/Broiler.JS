EDITS = [
(r'''# git ls-remote must equal the local tip, logged in $BACKUP_PLAN. --no-push stops after the hygiene check.''',
 r'''# git ls-remote must equal the local tip, logged in $BACKUP_PLAN. --no-push stops after the hygiene check (nothing is
# written to any object store; commit-candidate-v13.sh uses it before its fast-forward). msgcheck-v13.sh is V13CHECKed
# before it runs.'''),
(r'''bash "$HERE/msgcheck-v13.sh" "$msg" "$TRAILERS_FILE" > /dev/null || hy "the message does not pass msgcheck-v13.sh"''',
 r'''v13run "$HERE/msgcheck-v13.sh" "$msg" "$TRAILERS_FILE" > /dev/null || hy "the message does not pass msgcheck-v13.sh (or its V13CHECK failed)"'''),
(r'''[ "$fail" = 0 ] || { echo "backup: hygiene failed; nothing made or pushed"; exit 1; }
echo "hygiene OK"''',
 r'''[ "$fail" = 0 ] || { echo "backup: hygiene failed; nothing made or pushed"; exit 1; }
echo "hygiene OK"
[ "$push" = 1 ] || { echo "backup: --no-push; hygiene only, nothing made or pushed"; exit 0; }'''),
(r'''echo "backup commit $tip tree $tree parents ${prev:-none} $head"
[ "$push" = 1 ] || { echo "backup: --no-push; not pushed"; exit 0; }''',
 r'''echo "backup commit $tip tree $tree parents ${prev:-none} $head"'''),
]
