echo "== 24. v13 fix 6: devcheck reads answer 105a's list as step d does; check-ref facts' REF105A check; the corrected dated text"
# 24a-24i: devcheck-v13.py --b1ref-list ... --commit-id --ref <a folder named d>, on dev folders whose B-1 probes are 105a's
# two (first-taking answers or moved) and b01 (manifest 1), against a reference step-d fixture holding the first taking's
# two answers; the list is section 23's fixture ($L23, rows at b1ref-list.tsv:3-5).
F24=$ROOT/f24; RD24=$F24/ref/d; mkdir -p "$RD24" "$F24/ref2/d"
printf 'd|b1probe|%s\t%s\t\nd|b1probe|%s\t%s\t\nd|b1probe|b01\t1\t\n' "$P2" "$RA2" "$P1" "$RA1" > "$RD24/rows.tsv"; hashf "$RD24"
printf 'd|b1probe|%s\t%s\t\nd|b1probe|b01\t1\t\n' "$P2" "$RA2" > "$F24/ref2/d/rows.tsv"; hashf "$F24/ref2/d"
mkdir -p "$F24/b1p"; printf 'id\texpected\n%s\t5\n%s\t%s\nb01\t1\n' "$P1" "$P2" "$MA2" > "$F24/b1p/expected.tsv"
dv24() { # dv24 <name> <ff2 answer|-> <blockargs answer|-> <b01 answer>: a hashed dev folder under $S/b1/dev
  local d=$S/b1/dev/$1 r
  rm -rf "$d"; mkdir -p "$d/snippets" "$d/probes-b1"; : > "$d/build-warnings.txt"; printf 'x1 => 1\n' > "$d/snippets/s1.out.txt"
  { printf 'id\tanswer\n'; [ "$2" = - ] || printf '%s\t%s\n' "$P1" "$2"; [ "$3" = - ] || printf '%s\t%s\n' "$P2" "$3"; printf 'b01\t%s\n' "$4"; } > "$d/probes-b1/answers.tsv"
  { printf '# folder x\nid\tanswer\texpected\tread\n'
    [ "$2" = - ] || { r=DIFF; [ "$2" = 5 ] && r=MATCH; printf '%s\t%s\t5\t%s\n' "$P1" "$2" "$r"; }
    [ "$3" = - ] || { r=DIFF; [ "$3" = "$MA2" ] && r=MATCH; printf '%s\t%s\t%s\t%s\n' "$P2" "$3" "$MA2" "$r"; }
    r=DIFF; [ "$4" = 1 ] && r=MATCH; printf 'b01\t%s\t1\t%s\n' "$4" "$r"; } > "$d/probes-b1.txt"
  hashf "$d"
}
DC24() { local dev=$1; shift; rc_of python3 -I "$HERE/devcheck-v13.py" --dev "$S/b1/dev/$dev" --expected "$ROOT/expected11.tsv" --out "$ROOT/dc24.txt" --b1-probes "$F24/b1p" "$@"; }
BRD=(--b1ref-list "$L23" --b1ref-order "$BRO" --b1ref-probes "$BRP" --ref "$RD24")
dv24 c24-eq "$RA1" "$RA2" 1
t "24a devcheck at commit 1, both of 105a's probes at the reference's answers, b01 MATCH: CLEAN (0)" 0 "$(DC24 c24-eq "${BRD[@]}" --commit-id 1)"
t "24a ff2-arrow-destructured EQUAL to the reference, the list's row named" yes "$(has "^b1 probe $P1 EQUAL to the reference \(105a; b1ref-list.tsv:3; commit 1\): read undefined, reference undefined; manifest 5 reads DIFF$" "$ROOT/dc24.txt")"
t "24a blockargs-arrow-non-simple-after EQUAL to the reference until 3a" yes "$(has "^b1 probe $P2 EQUAL to the reference \(105a; b1ref-list.tsv:4; commit 1\)" "$ROOT/dc24.txt")"
t "24a the required line counts the two as EQUAL in place of a MATCH" yes "$(has '^b1 probes required: 3 in .*, 1 MATCH and 2 EQUAL to the reference \(105a\): OK$' "$ROOT/dc24.txt")"
t "24a the head names the list, the reference rows and the commit" yes "$(has '^# b1ref-list=.*b1ref-list.tsv [0-9a-f]{64} probes=.*; ref=.*/f24/ref/d/rows.tsv [0-9a-f]{64}; commit 1 ' "$ROOT/dc24.txt")"
t "24b control: the same folder without the list is NOT CLEAN (two DIFFs; 1)" 1 "$(DC24 c24-eq)"
t "24b2 commit 2 and commit 1a with the list: CLEAN (0 0)" "0 0" "$(DC24 c24-eq "${BRD[@]}" --commit-id 2) $(DC24 c24-eq "${BRD[@]}" --commit-id 1a)"
dv24 c24-mv1 5 "$RA2" 1
t "24c ff2-arrow-destructured moved to its manifest answer: NOT CLEAN (a move from the reference; 1)" 1 "$(DC24 c24-mv1 "${BRD[@]}" --commit-id 1)"
t "24c its line" yes "$(has "^b1 probe $P1 NOT CLEAN: a move from the reference \(105a; b1ref-list.tsv:3; commit 1\): read 5, reference undefined; manifest 5 reads MATCH$" "$ROOT/dc24.txt")"
dv24 c24-mv2 "$RA1" "$MA2" 1
t "24d blockargs-arrow-non-simple-after at its manifest answer at commit 3a: CLEAN (0)" 0 "$(DC24 c24-mv2 "${BRD[@]}" --commit-id 3a)"
t "24d and ff2-arrow-destructured still read against the reference at 3a" yes "$(has "^b1 probe $P1 EQUAL to the reference \(105a; b1ref-list.tsv:3; commit 3a\)" "$ROOT/dc24.txt")"
t "24d the same folder at commit 2: a move before 3a is NOT CLEAN (1)" 1 "$(DC24 c24-mv2 "${BRD[@]}" --commit-id 2)"
t "24e blockargs-arrow-non-simple-after at the reference's answer at 3b: 99a's DIFF, NOT CLEAN (1)" 1 "$(DC24 c24-eq "${BRD[@]}" --commit-id 3b)"
t "24e its DIFF line names the list's manifest row" yes "$(has "^b1 probe $P2 DIFF \(read THROWS TypeError: undefined is not a function, expected \"function\|fn\"; answer 105a's list reads it against the manifest at commit 3b \(b1ref-list.tsv:5\)\)$" "$ROOT/dc24.txt")"
dv24 c24-un "$RA1" "$RA2" 2
t "24f a probe the list does not name (b01) DIFF at commit 1: NOT CLEAN (1)" 1 "$(DC24 c24-un "${BRD[@]}" --commit-id 1)"
dv24 c24-gone - "$RA2" 1
t "24g ff2-arrow-destructured with no reading at commit 1: NOT CLEAN (1)" 1 "$(DC24 c24-gone "${BRD[@]}" --commit-id 1)"
t "24g its line" yes "$(has "^b1 probe $P1 NOT CLEAN: answer 105a reads it against the reference \(b1ref-list.tsv:3; commit 1\), but probes-b1.txt gives it no MATCH/DIFF reading$" "$ROOT/dc24.txt")"
t "24h a reference holding no answer for ff2-arrow-destructured: NOT CLEAN (1)" 1 "$(DC24 c24-eq --b1ref-list "$L23" --b1ref-order "$BRO" --b1ref-probes "$BRP" --ref "$F24/ref2/d" --commit-id 1)"
t "24h its line" yes "$(has "^b1 probe $P1 NOT CLEAN: answer 105a reads it against the reference \(b1ref-list.tsv:3; commit 1\), but .*/f24/ref2/d/rows.tsv has no answer for it" "$ROOT/dc24.txt")"
rm -f "$ROOT/dc24.txt"
t "24i a commit id outside the order is refused (2)" 2 "$(DC24 c24-eq "${BRD[@]}" --commit-id 4z)"
t "24i the list options without --commit-id are refused (2)" 2 "$(DC24 c24-eq "${BRD[@]}")"
t "24i the list with --b1-probes none is refused (2)" 2 "$(rc_of python3 -I "$HERE/devcheck-v13.py" --dev "$S/b1/dev/c24-eq" --expected "$ROOT/expected11.tsv" --out "$ROOT/dc24.txt" --b1-probes none "${BRD[@]}" --commit-id 1)"
t "24i a malformed list is refused (2)" 2 "$(DC24 c24-eq --b1ref-list "$LB" --b1ref-order "$BRO" --b1ref-probes "$BRP" --ref "$RD24" --commit-id 1)"
t "24i its B1REF-REFUSED line" yes "$(has '^B1REF-REFUSED ')"
t "24i --ref a folder not named d is refused (2)" 2 "$(DC24 c24-eq --b1ref-list "$L23" --b1ref-order "$BRO" --b1ref-probes "$BRP" --ref "$F6/r5-ref" --commit-id 1)"
t "24i --ref the first taking's kept tree is refused (2)" 2 "$(DC24 c24-eq --b1ref-list "$L23" --b1ref-order "$BRO" --b1ref-probes "$BRP" --ref "$(dirname "$V13DIR")/ref-list62c97c31-20261212/d" --commit-id 1)"
t "24i its B1REF-REF-REFUSED line" yes "$(has '^B1REF-REF-REFUSED --ref ')"
mkdir -p "$F24/lnk"; ln -s "$RD24" "$F24/lnk/d"
t "24i --ref through a symbolic link is refused (2)" 2 "$(DC24 c24-eq --b1ref-list "$L23" --b1ref-order "$BRO" --b1ref-probes "$BRP" --ref "$F24/lnk/d" --commit-id 1)"
echo "d|b1probe|extra	x	" >> "$RD24/rows.tsv"
t "24i a reference rows.tsv not at its hashes is refused (2)" 2 "$(DC24 c24-eq "${BRD[@]}" --commit-id 1)"
sed -i '$d' "$RD24/rows.tsv"
t "24i nothing written by a refusal" no "$([ -e "$ROOT/dc24.txt" ] && echo yes || echo no)"
t "24i2 devcheck's read_b1ref_list and b1ref_row are check-step's, text for text (and B1REF_HEADER)" same "$(python3 -I - "$HERE/devcheck-v13.py" "$HERE/check-step-v13.py" <<'PY'
import ast, sys
def segs(p):
    s = open(p, encoding="utf-8").read(); tr = ast.parse(s); out = {}
    for n in tr.body:
        if isinstance(n, ast.FunctionDef) and n.name in ("read_b1ref_list", "b1ref_row"):
            out[n.name] = ast.get_source_segment(s, n)
        if isinstance(n, ast.Assign) and any(getattr(x, "id", "") == "B1REF_HEADER" for x in n.targets):
            out["B1REF_HEADER"] = ast.literal_eval(n.value)
    return out
a, b = segs(sys.argv[1]), segs(sys.argv[2])
print("same" if len(a) == 3 and a == b else "differ")
PY
)"
# 24j-24l: check-ref-v13.py facts' REF105A check on section 18's fixtures (CRF/d holds the first taking's two answers)
REC24=$ROOT/cr/recorded.tsv
t "24j facts with the recorded answers equal: rc 0 (18i's run)" 0 "$(rc_of python3 -I "$HERE/check-ref-v13.py" "${CRA[@]}" --pa-blob "$PAB")"
t "24j two OK REF105A lines and the INFO line naming the file" yes "$([ "$(grep -c '^OK       REF105A d|b1probe|' "$ROOT/cr/facts.txt")" = 2 ] && [ "$(has '^INFO     REF105A recorded answers .*/cr/recorded.tsv [0-9a-f]{64} ' "$ROOT/cr/facts.txt")" = yes ] && echo yes || echo no)"
printf '# fixture\nprobe\trecorded-answer\n%s\t%s\n%s\t%s\n' "$P1" 5 "$P2" "$RA2" > "$ROOT/cr/rec-diff.tsv"
t "24k a retaken reference answering ff2-arrow-destructured otherwise than recorded: rc 10" 10 "$(rc_of python3 -I "$HERE/check-ref-v13.py" "${CRA[@]}" --pa-blob "$PAB" --b1ref-recorded "$ROOT/cr/rec-diff.tsv")"
t "24k its REF105A-DIFF line" yes "$(has "^REF105A-DIFF d\|b1probe\|$P1 ref=undefined recorded=5 \(the retaken reference answers answer 105a's probe otherwise than the dated text records" "$ROOT/cr/facts.txt")"
t "24k its RESULT line names it" yes "$(has '^RESULT MISMATCH: RB-4 stops \(conditional NEXT_Q; REF105A-DIFF 1: to the owner before commit 1\)$' "$ROOT/cr/facts.txt")"
t "24k and the other probe still OK" yes "$(has "^OK       REF105A d\|b1probe\|$P2 " "$ROOT/cr/facts.txt")"
grep -v "^d|b1probe|$P2	" "$CRF/d/rows.tsv" > "$ROOT/cr/rows-x.tsv"; cp "$CRF/d/rows.tsv" "$ROOT/cr/rows-keep.tsv"; cp "$ROOT/cr/rows-x.tsv" "$CRF/d/rows.tsv"; hashf "$CRF/d"
t "24k a retaken reference with no answer for a probe: rc 10" 10 "$(rc_of python3 -I "$HERE/check-ref-v13.py" "${CRA[@]}" --pa-blob "$PAB")"
t "24k its REF105A-DIFF line (absent)" yes "$(has "^REF105A-DIFF d\|b1probe\|$P2 ref=<absent> recorded=THROWS" "$ROOT/cr/facts.txt")"
cp "$ROOT/cr/rows-keep.tsv" "$CRF/d/rows.tsv"; hashf "$CRF/d"
rm -f "$ROOT/cr/facts4.txt"
CRB=(facts --ref "$CRF" --repo "$CRR" --partc-commit "$CRC" --ref-base "$CRC" --pop "e-eval-neg=2 4 0 3:1:0" --out "$ROOT/cr/facts4.txt" --pa-blob "$PAB")
t "24l facts without --b1ref-recorded is refused (2)" 2 "$(rc_of python3 -I "$HERE/check-ref-v13.py" "${CRB[@]}" --b1ref-probes "$BRP")"
B24=("one probe missing|probe${TB}recorded-answer|$P1${TB}$RA1" "a probe the list does not name|probe${TB}recorded-answer|$P1${TB}$RA1|$P2${TB}$RA2|b01${TB}1" \
     "a probe twice|probe${TB}recorded-answer|$P1${TB}$RA1|$P2${TB}$RA2|$P1${TB}$RA1" "another header|probe${TB}answer|$P1${TB}$RA1|$P2${TB}$RA2" \
     "three fields|probe${TB}recorded-answer|$P1${TB}$RA1${TB}x|$P2${TB}$RA2" "an empty answer|probe${TB}recorded-answer|$P1${TB}|$P2${TB}$RA2")
for bad in "${B24[@]}"; do
  printf '%s\n' "${bad#*|}" | tr '|' '\n' > "$ROOT/cr/rec-bad.tsv"
  t "24l a malformed recorded file is refused (2): ${bad%%|*}" 2 "$(rc_of python3 -I "$HERE/check-ref-v13.py" "${CRB[@]}" --b1ref-recorded "$ROOT/cr/rec-bad.tsv" --b1ref-probes "$BRP")"
done
t "24l its REF105A-REFUSED line, nothing written" yes "$([ "$(has '^REF105A-REFUSED ')" = yes ] && [ ! -e "$ROOT/cr/facts4.txt" ] && echo yes || echo no)"
t "24m facts --ref the first taking's kept tree is refused (2)" 2 "$(rc_of python3 -I "$HERE/check-ref-v13.py" facts --ref "$(dirname "$V13DIR")/ref-list62c97c31-20261212" --repo "$CRR" --partc-commit "$CRC" --ref-base "$CRC" --pop "e-eval-neg=2 4 0 3:1:0" --b1ref-recorded "$REC24" --b1ref-probes "$BRP" --out "$ROOT/cr/facts4.txt")"
t "24m its REF-PATH-REFUSED line, nothing written" yes "$([ "$(has '^REF-PATH-REFUSED --ref ')" = yes ] && [ ! -e "$ROOT/cr/facts4.txt" ] && echo yes || echo no)"
t "24m retake --verify the first taking's kept tree is refused (2)" 2 "$(rc_of python3 -I "$HERE/check-ref-v13.py" retake --ref "$ROOT/rt/ref" --verify "$(dirname "$V13DIR")/ref-verify-list62c97c31-20261212" --out "$ROOT/rt/out24.txt")"
t "24m its REF-PATH-REFUSED line" yes "$(has '^REF-PATH-REFUSED --verify ')"
t "24m retake --ref a self-test folder through a symbolic link is refused (2)" 2 "$(ln -sfn "$ROOT/rt/ref" "$F24/lnk/rtref"; rc_of python3 -I "$HERE/check-ref-v13.py" retake --ref "$F24/lnk/rtref" --verify "$ROOT/rt/verify" --out "$ROOT/rt/out24.txt")"
# 24n-24p: the real files of v13 fix 6 (config's B1REF_RECORDED and B1REF_PROBES; the corrected dated text beside them)
RDT=$(dirname "$V13DIR")/b1/notes/dated
RREC=$(. "$HERE/config-v13.sh"; echo "$B1REF_RECORDED"); RPRB=$(. "$HERE/config-v13.sh"; echo "$B1REF_PROBES")
t "24n config's B1REF_RECORDED is the real dated folder's recorded file" "$RDT/b1probe-ref-recorded-2026-12-12.tsv" "$RREC"
t "24n facts reads the real recorded file with config's probes; the fixture's first-taking answers equal it (0)" 0 "$(rc_of python3 -I "$HERE/check-ref-v13.py" "${CRA[@]}" --pa-blob "$PAB" --b1ref-recorded "$RREC" --b1ref-probes "$RPRB")"
t "24o the real recorded answers are the corrected dated text's (its table, column 4)" same "$(python3 -I - "$RREC" "$RDT/dated-2026-12-12-b1probes-reference-r2.md" <<'PY'
import sys
rec = {}
for l in open(sys.argv[1], encoding="utf-8"):
    if l.strip() and not l.startswith("#") and not l.startswith("probe\t"):
        p, a = l.rstrip("\n").split("\t"); rec[p] = a
tab = {}
for l in open(sys.argv[2], encoding="utf-8"):
    c = [x.strip() for x in l.rstrip("\n").split(" | ")]
    if len(c) == 5 and c[0].startswith("| `") and c[0][3:-1] in rec:
        tab[c[0][3:-1]] = c[2].strip("`")
print("same" if rec and tab == rec else "differ %r %r" % (rec, tab))
PY
)"
t "24p the corrected dated text is the superseded one but for its note (lines 3-4) and item 4's rows indented three spaces" same "$(python3 -I - "$RDT/dated-2026-12-12-b1probes-reference.md" "$RDT/dated-2026-12-12-b1probes-reference-r2.md" "$RL23" <<'PY'
import sys
old = open(sys.argv[1], "rb").read().decode("utf-8").split("\n"); new = open(sys.argv[2], "rb").read().decode("utf-8").split("\n")
rows = [l for l in open(sys.argv[3], encoding="utf-8").read().split("\n") if l and not l.startswith("#")]
note_ok = new[2].startswith("*Corrected copy (2026-12-12, v13 fix 6): it supersedes `b1/notes/dated/dated-2026-12-12-b1probes-reference.md`") and new[3] == ""
body = new[:2] + new[4:]
i = body.index("   ~~~~~text")
block_ok = body[i + 1:i + 5] == ["   " + r for r in rows] and body[i + 5] == "   ~~~~~"
body[i + 1:i + 5] = [r[3:] for r in body[i + 1:i + 5]]
print("same" if note_ok and block_ok and body == old else "differ")
PY
)"
rm -rf "$F24/lnk"

