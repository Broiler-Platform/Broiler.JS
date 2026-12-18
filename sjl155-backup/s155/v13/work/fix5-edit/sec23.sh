echo "== 23. v13 fix 5: answer 105a's per-probe reading at a commit's step d, from its dated list (spec 2.6 item 3, N-33)"
# Fixtures: step-d folders like 6's ref-d (vectors and bundle probes equal), whose B-1 probes are 105a's two, with the
# answers RB-4's first taking gave at 783e5759 (ff2-arrow-destructured undefined, manifest 5; blockargs-arrow-non-simple-after
# THROWS TypeError: undefined is not a function, manifest "function|fn"), and b01 (manifest 1), which no list names.
P1=ff2-arrow-destructured; P2=blockargs-arrow-non-simple-after; RA1=undefined; RA2='THROWS TypeError: undefined is not a function'; MA2='"function|fn"'
BRO="1 1a 1b 1c 2 3a 3b 3c 3d 3e 3f 3g"; BRP="$P1 $P2"
pb23() { # pb23 <folder> <ff2 answer|-> <blockargs answer|-> <b01 answer>: answers.tsv and probes-b1.txt (- leaves the probe out)
  local d=$F6/$1 r
  mkfold "$1"
  { printf 'id\tanswer\n'; [ "$2" = - ] || printf '%s\t%s\n' "$P1" "$2"; [ "$3" = - ] || printf '%s\t%s\n' "$P2" "$3"; printf 'b01\t%s\n' "$4"; } > "$d/probes-b1/answers.tsv"
  { printf '# folder x\nid\tanswer\texpected\tread\n'
    [ "$2" = - ] || { r=DIFF; [ "$2" = 5 ] && r=MATCH; printf '%s\t%s\t5\t%s\n' "$P1" "$2" "$r"; }
    [ "$3" = - ] || { r=DIFF; [ "$3" = "$MA2" ] && r=MATCH; printf '%s\t%s\t%s\t%s\n' "$P2" "$3" "$MA2" "$r"; }
    r=DIFF; [ "$4" = 1 ] && r=MATCH; printf 'b01\t%s\t1\t%s\n' "$4" "$r"; } > "$d/probes-b1.txt"
}
L23=$F6/b1ref-list.tsv
printf '# fixture: answer 105a companion list (v13 fix 5)\nprobe\tfrom-commit\tto-commit\tread-against\n%s\t1\t*\treference\n%s\t1\t2\treference\n%s\t3a\t*\tmanifest\n' "$P1" "$P2" "$P2" > "$L23"
BR=(--b1ref-list "$L23" --b1ref-order "$BRO" --b1ref-probes "$BRP")
pb23 r5-ref "$RA1" "$RA2" 1
t "23a the reference run with the list given: recorded as before, not judged (rc 0)" 0 "$(rc_of $CS check --step d --dir "$F6/r5-ref" --reference "${BR[@]}")"
t "23a its two REFDIFF lines and the FLAG" yes "$([ "$(grep -c '^REFDIFF d d|b1probe|' "$F6/r5-ref/check-step.txt")" = 2 ] && [ "$(has '^FLAG d B-1 probes: 2 DIFF and 0 unread at the reference' "$F6/r5-ref/check-step.txt")" = yes ] && echo yes || echo no)"
t "23a its head names the list as not read at the reference" yes "$(has '^# b1ref-list=.*b1ref-list.tsv [0-9a-f]{64} probes=.*not read at the reference' "$F6/r5-ref/check-step.txt")"
hashf "$F6/r5-ref"
CK5=(check --step d --ref "$F6/r5-ref" --prev-is-ref --admit "$F6/admit.tsv" --b1probe-rule manifest)
pb23 r5-eq "$RA1" "$RA2" 1
t "23b commit 1, both probes at the reference's answers: read against the reference (105a), no STOP (rc 0)" 0 "$(rc_of $CS "${CK5[@]}" --dir "$F6/r5-eq" "${BR[@]}" --commit-id 1)"
t "23b the INFO line for ff2-arrow-destructured" yes "$(has "^INFO d d\|b1probe\|$P1 read against the reference \(105a\) ref=undefined now=undefined manifest 5 reads DIFF \(b1ref-list.tsv:3; commit 1\)$" "$F6/r5-eq/check-step.txt")"
t "23b the INFO line for blockargs-arrow-non-simple-after (until 3a)" yes "$(has "^INFO d d\|b1probe\|$P2 read against the reference \(105a\) ref=THROWS TypeError: undefined is not a function now=THROWS .* reads DIFF \(b1ref-list.tsv:4; commit 1\)$" "$F6/r5-eq/check-step.txt")"
t "23b2 control: without the list both DIFFs stop as 99a reads (10)" 10 "$(rc_of $CS "${CK5[@]}" --dir "$F6/r5-eq")"
t "23b2 the two manifest STOP lines" 2 "$(grep -c '^STOP d d|b1probe|.*B1PROBE_RULE manifest)$' "$F6/r5-eq/check-step.txt" || true)"
t "23b3 commit 2, both at the reference's answers (rc 0)" 0 "$(rc_of $CS "${CK5[@]}" --dir "$F6/r5-eq" "${BR[@]}" --commit-id 2)"
pb23 r5-mv1 5 "$RA2" 1
t "23c commit 1a, ff2-arrow-destructured moved to its manifest answer: a move from the reference stops (10)" 10 "$(rc_of $CS "${CK5[@]}" --dir "$F6/r5-mv1" "${BR[@]}" --commit-id 1a)"
t "23c its STOP line names 105a and the row" yes "$(has "^STOP d d\|b1probe\|$P1 ref=undefined now=5 \(a move from the reference: answer 105a reads it against the reference at commit 1a \(b1ref-list.tsv:3\); manifest 5 reads MATCH\)$" "$F6/r5-mv1/check-step.txt")"
t "23c the probe's stops row (reference-105a)" yes "$(has "^d\|b1probe\|$P1${TB}reference-105a${TB}undefined${TB}5$" "$F6/r5-mv1/check-stops.tsv")"
pb23 r5-mv2 "$RA1" "$MA2" 1
t "23d commit 2, blockargs-arrow-non-simple-after moved to its manifest answer before 3a: stops (10)" 10 "$(rc_of $CS "${CK5[@]}" --dir "$F6/r5-mv2" "${BR[@]}" --commit-id 2)"
t "23d its STOP line" yes "$(has "^STOP d d\|b1probe\|$P2 ref=THROWS TypeError: undefined is not a function now=\"function\|fn\" \(a move from the reference: answer 105a reads it against the reference at commit 2 \(b1ref-list.tsv:4\)" "$F6/r5-mv2/check-step.txt")"
t "23e commit 3a, the same answer (its manifest's): read against the manifest from 3a, a MATCH (rc 0)" 0 "$(rc_of $CS "${CK5[@]}" --dir "$F6/r5-mv2" "${BR[@]}" --commit-id 3a)"
t "23e its INFO MATCH line names the list's manifest row" yes "$(has "^INFO d d\|b1probe\|$P2 MATCH \(read \"function\|fn\", manifest \"function\|fn\"; answer 105a's list reads it against the manifest at commit 3a \(b1ref-list.tsv:5\)\)$" "$F6/r5-mv2/check-step.txt")"
t "23e ff2-arrow-destructured still read against the reference at 3a" yes "$(has "^INFO d d\|b1probe\|$P1 read against the reference \(105a\) .*commit 3a\)$" "$F6/r5-mv2/check-step.txt")"
t "23f commit 3b, blockargs-arrow-non-simple-after still at the reference's answer: a DIFF against the manifest stops (10)" 10 "$(rc_of $CS "${CK5[@]}" --dir "$F6/r5-eq" "${BR[@]}" --commit-id 3b)"
t "23f its STOP line (99a's, the list's manifest row named)" yes "$(has "^STOP d d\|b1probe\|$P2 now=THROWS .* expected=\"function\|fn\" \(a B-1 probe DIFF against its manifest; B1PROBE_RULE manifest; answer 105a's list reads it against the manifest at commit 3b \(b1ref-list.tsv:5\)\)$" "$F6/r5-eq/check-step.txt")"
t "23f and no STOP for ff2-arrow-destructured" no "$(has "^STOP d d\|b1probe\|$P1 " "$F6/r5-eq/check-step.txt")"
pb23 r5-un "$RA1" "$RA2" 2
t "23g a probe the list does not name (b01) DIFF at commit 1: 99a's STOP (10)" 10 "$(rc_of $CS "${CK5[@]}" --dir "$F6/r5-un" "${BR[@]}" --commit-id 1)"
t "23g its STOP line has no list row" yes "$(has '^STOP d d\|b1probe\|b01 now=2 expected=1 \(a B-1 probe DIFF against its manifest; B1PROBE_RULE manifest\)$' "$F6/r5-un/check-step.txt")"
pb23 r5-gone - "$RA2" 1
t "23h commit 1 with ff2-arrow-destructured unanswered (no row, no reading): a STOP (10)" 10 "$(rc_of $CS "${CK5[@]}" --dir "$F6/r5-gone" "${BR[@]}" --commit-id 1)"
t "23h its STOP line" yes "$(has "^STOP d d\|b1probe\|$P1 \(answer 105a reads it against the reference \(b1ref-list.tsv:3\), but probes-b1.txt gives it no MATCH/DIFF reading\)$" "$F6/r5-gone/check-step.txt")"
pb23 r5-ref2 - "$RA2" 1; $CS check --step d --dir "$F6/r5-ref2" --reference > /dev/null; hashf "$F6/r5-ref2"
t "23i a reference folder with no answer for a listed probe: a STOP (10)" 10 "$(rc_of $CS check --step d --ref "$F6/r5-ref2" --prev-is-ref --admit "$F6/admit.tsv" --b1probe-rule manifest --dir "$F6/r5-eq" "${BR[@]}" --commit-id 1)"
t "23i its STOP line" yes "$(has "^STOP d d\|b1probe\|$P1 now=undefined \(answer 105a reads it against the reference \(b1ref-list.tsv:3\), but the reference folder has no answer for it\)$" "$F6/r5-eq/check-step.txt")"
t "23j a commit id the order does not hold is refused (2)" 2 "$(rc_of $CS "${CK5[@]}" --dir "$F6/r5-eq" "${BR[@]}" --commit-id 4z)"
t "23j the list without --commit-id is refused (2)" 2 "$(rc_of $CS "${CK5[@]}" --dir "$F6/r5-eq" "${BR[@]}")"
t "23j the list under --b1probe-rule strict is refused (2)" 2 "$(rc_of $CS check --step d --ref "$F6/r5-ref" --prev-is-ref --admit "$F6/admit.tsv" --b1probe-rule strict --dir "$F6/r5-eq" "${BR[@]}" --commit-id 1)"
t "23j the list at a step other than d is refused (2)" 2 "$(rc_of $CS check --step c --dir "$F6/c-eq" --ref "$F6/ref-c" --prev-is-ref --admit "$F6/admit.tsv" "${BR[@]}" --commit-id 1)"
t "23k b1ref-check: the fixture list (rc 0)" 0 "$(rc_of $CS b1ref-check "${BR[@]}")"
t "23k its B1REF OK line" yes "$(has "^B1REF OK .*b1ref-list.tsv [0-9a-f]{64} rows=3 $P1:reference $P2:reference $P2:manifest$")"
RL23=$(dirname "$V13DIR")/b1/notes/dated/b1probe-ref-2026-12-12.tsv
t "23k b1ref-check: the real dated list with config's order and probes (rc 0)" 0 "$(rc_of $CS b1ref-check --b1ref-list "$RL23" --b1ref-order "$(. "$HERE/config-v13.sh"; echo "$B1REF_COMMIT_ORDER")" --b1ref-probes "$(. "$HERE/config-v13.sh"; echo "$B1REF_PROBES")")"
LB=$F6/b1ref-bad.tsv; H23=$'probe\tfrom-commit\tto-commit\tread-against'
for bad in "probe${TB}from${TB}to${TB}read|$P1${TB}1${TB}*${TB}reference" "$H23|$P1${TB}1${TB}*" "$H23|$P1${TB}1${TB}*${TB}admitted" \
           "$H23|$P1${TB}*${TB}*${TB}reference" "$H23|$P1${TB}4z${TB}*${TB}reference" "$H23|$P1${TB}3a${TB}2${TB}reference" \
           "$H23|$P1${TB}1${TB}3a${TB}reference|$P1${TB}2${TB}*${TB}manifest" "$H23|b01${TB}1${TB}*${TB}reference" "$H23" \
           "$H23|$P2${TB}3a${TB}*${TB}manifest" "$H23|${TB}1${TB}*${TB}reference"; do
  printf '%s\n' "$bad" | tr '|' '\n' > "$LB"
  t "23l b1ref-check refuses a malformed list (2): $(printf '%s' "$bad" | tr '\t|' ' /' | cut -c1-60)" 2 "$(rc_of $CS b1ref-check --b1ref-list "$LB" --b1ref-order "$BRO" --b1ref-probes "$BRP")"
done
t "23l check-step refuses to compare with a malformed list (2)" 2 "$(rc_of $CS "${CK5[@]}" --dir "$F6/r5-eq" --b1ref-list "$LB" --b1ref-order "$BRO" --b1ref-probes "$BRP" --commit-id 1)"
# 23p/23r: prestart and run-step hold a commit's launch and step d to the list (B1REF_LIST; v13 fix 5)
echo 20000 > "$ROOT/fake/df-home"; echo 1000 > "$ROOT/fake/df-shm"; echo "none $(utcnow)" > "$LG/gated.txt"
printf '# stage | repo | gate | holds | trees\nst4 | Broiler.JS | yes | no | -\n' > "$RSF"
export SELFTEST_STEPS_ALL_ENV="a b c d" SELFTEST_STOP_AFTER_HEAD_ENV=0
BL=$S/b1/notes/dated/b1probe-ref-2026-12-12.tsv; mkdir -p "$(dirname "$BL")"; rm -f "$BL"
X23=$(git -C "$WT" commit-tree "$CAND^{tree}" -p "$C1" -m "x23"); idfile x23 1 "$X23"
t "23p a commit's launch without the list is refused (91)" 91 "$(PS c23-d "$X23")"
t "23p its REFUSED line names 105a" yes "$(has "^REFUSED answer 105a's list .*b1probe-ref-2026-12-12.tsv is missing" "$N/notes/st4-prestart.log")"
t "23p a reference launch (REF_BASE) is not held to it (0)" 0 "$(PS refv-x "$C1")"
t "23p its note line" yes "$(has "^B1REF: commit $C1 is the reference's \(REF_BASE\)" "$N/notes/st4-prestart.log")"
t "23r a commit's step d without the list is refused (91)" 91 "$(A3_PREV=ref rc_of bash "$HERE/run-step-v13.sh" x23-d d "$X23" "$S/b1/x23/d1")"
t "23r the refusal names it" yes "$(has "commit 1's step d needs answer 105a's list" "$S/b1/x23/d1/logs/run-step.log")"
cp "$L23" "$BL"
t "23p a list not in the cont list is refused (91)" 91 "$(PS c23-d "$X23")"
t "23p its HASHCHECK FAIL line" yes "$(has '^REFUSED .*b1probe-ref-2026-12-12.tsv HASHCHECK FAIL' "$N/notes/st4-prestart.log")"
t "23r a list not in the cont list is refused at step d (91)" 91 "$(A3_PREV=ref rc_of bash "$HERE/run-step-v13.sh" x23-d d "$X23" "$S/b1/x23/d2")"
{ echo "# batch $(utcnow) selftest 105a list"; sha256sum "$BL"; } >> "$CONT"
t "23p the list listed and of its form: prestart passes (0)" 0 "$(PS c23-d "$X23")"
t "23p its B1REF OK line" yes "$(has '^B1REF OK .*b1probe-ref-2026-12-12.tsv [0-9a-f]{64} rows=3 ' "$N/notes/st4-prestart.log")"
t "23r listed but in no recorded cont list by the first launch of a commit: refused (91)" 91 "$(A3_PREV=ref rc_of bash "$HERE/run-step-v13.sh" x23-d d "$X23" "$S/b1/x23/d3")"
t "23r the refusal names 105a's 'before commit 1'" yes "$(has "was not in a recorded cont list by the first launch of a commit .*105a: written before commit 1" "$S/b1/x23/d3/logs/run-step.log")"
bash "$L" cont-record
r23=$(A3_PREV=ref rc_of bash "$HERE/run-step-v13.sh" x23-d d "$X23" "$S/b1/x23/d4")
t "23r listed and recorded: the step passes the list's checks (its env.txt line)" yes "$(has "^B1REF .*b1probe-ref-2026-12-12.tsv [0-9a-f]{64} in the cont list recorded at [0-9TZ:-]+, by the first launch of a commit [0-9TZ:-]+; commit 1$" "$S/b1/x23/d4/env.txt")"
t "23r and goes on to the next check (here the fixture's missing reference step d, rc 2), not a list refusal" "2 no" "$r23 $(has '105a' "$S/b1/x23/d4/logs/run-step.log")"
B2=$S/b1/notes/dated/b1probe-ref-bad.tsv; printf '%s\n%s\t1\t*\treference\nb01\t1\t*\treference\n' "$H23" "$P1" > "$B2"
{ echo "# batch $(utcnow) selftest a malformed 105a list"; sha256sum "$B2"; } >> "$CONT"; bash "$L" cont-record
t "23p a listed list not of its form is refused (91)" 91 "$(SELFTEST_B1REF_LIST_ENV=$B2 PS c23-d "$X23")"
t "23p its REFUSED line" yes "$(has "^REFUSED answer 105a's list is not of its form: B1REF-REFUSED .*probe 'b01' may not be read against the reference" "$N/notes/st4-prestart.log")"
t "23r a listed list not of its form is refused at step d (91)" 91 "$(SELFTEST_B1REF_LIST_ENV=$B2 A3_PREV=ref rc_of bash "$HERE/run-step-v13.sh" x23-d d "$X23" "$S/b1/x23/d5")"
X24=$(git -C "$WT" commit-tree "$CAND^{tree}" -p "$C1" -m "x24"); idfile x24 4z "$X24"
t "23r a commit id outside B1REF_COMMIT_ORDER is refused at step d (2)" 2 "$(A3_PREV=ref rc_of bash "$HERE/run-step-v13.sh" x24-d d "$X24" "$S/b1/x24/d1")"
t "23r its reason" yes "$(has "commit 4z is not in B1REF_COMMIT_ORDER" "$S/b1/x24/d1/logs/run-step.log")"
t "23r a reference step d is not held to the list (its refusal is 89a's B1_PROBES, not 105a's; 91)" "91 no" "$(rc_of bash "$HERE/run-step-v13.sh" refd23-d d "$C1" "$ROOT/refd23/d") $(has '105a' "$ROOT/refd23/d/logs/run-step.log")"
echo "$(date -u -d '-30 min' +%Y-%m-%dT%H:%M:%SZ) start c23-a launcher=1 run=2 B1_LIST_SHA256=x pin=0 step=a commit=$X23 out=$S/b1/x23/a" >> "$LG/launch-events.log"
t "23r a commit launched before the list was recorded: refused at step d (91; 105a, before commit 1)" 91 "$(A3_PREV=ref rc_of bash "$HERE/run-step-v13.sh" x23-d d "$X23" "$S/b1/x23/d6")"
bash "$HERE/cleanup-v13.sh" > /dev/null; unset SELFTEST_STEPS_ALL_ENV SELFTEST_STOP_AFTER_HEAD_ENV

