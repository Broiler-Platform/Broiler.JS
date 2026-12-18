import sys
p = sys.argv[1]
s = open(p).read()


def rep(old, new, cnt=1):
    global s
    assert s.count(old) == cnt, (s.count(old), old[:90])
    s = s.replace(old, new)


# overrides: the merge pins (section 19) and the late frozen file (only when section 19 asks for it)
rep('''FROZEN=("docs/evidence/frozen.md:$FROZENBLOB")
FROZEN_ABSENT_AT_REF=none
''', '''FROZEN=("docs/evidence/frozen.md:$FROZENBLOB")
FROZEN_ABSENT_AT_REF=none
MERGE_RULE=\\${SELFTEST_MERGE_RULE_ENV:-after-commit-2}
MERGE_MAIN=\\${SELFTEST_MERGE_MAIN_ENV:-0000000000000000000000000000000000000000}
MERGE_MAIN_REF=refs/heads/selftest-main
if [ -n "\\${SELFTEST_LATE_BLOB_ENV:-}" ]; then FROZEN+=("docs/evidence/late.md:\\$SELFTEST_LATE_BLOB_ENV"); FROZEN_ABSENT_AT_REF=docs/evidence/late.md; fi
''')

# 6f: the rule's answered name (98a), the reason, the allow file's form
rep('''for rule in strict reference-only admitted admitted-predicted; do
  rm -f "$F6/a-eq/rows.tsv"
  r=$(rc_of $CS check --step a --dir "$F6/a-eq" --ref "$F6/ref-a" --prev "$F6/prev-a" --admit "$F6/admit.tsv" --prev-rule "$rule")
  case $rule in strict|admitted-predicted) want=10 ;; *) want=0 ;; esac
  t "6f previous-commit difference under PREV_RULE $rule" "$want" "$r"
done
printf 'a\\ta|P|J3|sloppy\\trefused|X|m\\taccepted|-|-\\tdesign 9.9\\n' > "$F6/allow.tsv"
t "6f admitted-predicted with the allow file row" 0 "$(rc_of $CS check --step a --dir "$F6/a-eq" --ref "$F6/ref-a" --prev "$F6/prev-a" --admit "$F6/admit.tsv" --allow "$F6/allow.tsv" --prev-rule admitted-predicted)"
''', '''for rule in strict reference-only admitted admitted-and-predicted; do
  rm -f "$F6/a-eq/rows.tsv"
  r=$(rc_of $CS check --step a --dir "$F6/a-eq" --ref "$F6/ref-a" --prev "$F6/prev-a" --admit "$F6/admit.tsv" --prev-rule "$rule")
  case $rule in strict|admitted-and-predicted) want=10 ;; *) want=0 ;; esac
  t "6f previous-commit difference under PREV_RULE $rule" "$want" "$r"
done
t "6f under admitted-and-predicted (98a) the STOP names the missing allow row" yes "$(has '^STOP a a\\|P\\|J3\\|sloppy prev=refused\\|X\\|m now=accepted\\|-\\|- \\(against the previous commit, not allowed; PREV_RULE admitted-and-predicted; no allow-file row names it with both answers\\)$' "$F6/a-eq/check-step.txt")"
t "6f the old value name admitted-predicted is refused (2)" 2 "$(rc_of $CS check --step a --dir "$F6/a-eq" --ref "$F6/ref-a" --prev "$F6/prev-a" --admit "$F6/admit.tsv" --prev-rule admitted-predicted)"
printf 'a\\ta|P|J3|sloppy\\trefused|X|m\\taccepted|-|-\\tdesign 9.9\\n' > "$F6/allow.tsv"
t "6f admitted-and-predicted with the allow file row" 0 "$(rc_of $CS check --step a --dir "$F6/a-eq" --ref "$F6/ref-a" --prev "$F6/prev-a" --admit "$F6/admit.tsv" --allow "$F6/allow.tsv" --prev-rule admitted-and-predicted)"
''')
rep('''t "6f the allowed NOTE line" yes "$(has 'NOTE a a\\|P\\|J3\\|sloppy prev=refused\\|X\\|m now=accepted\\|-\\|- \\(against the previous commit, allowed \\(.*allow.tsv:1\\)\\)$' "$F6/a-eq/check-step.txt")"
''', '''t "6f the allowed NOTE line" yes "$(has 'NOTE a a\\|P\\|J3\\|sloppy prev=refused\\|X\\|m now=accepted\\|-\\|- \\(against the previous commit, allowed \\(.*allow.tsv:1\\)\\)$' "$F6/a-eq/check-step.txt")"
printf 'a\\ta|P|J3|sloppy\\taccepted|-|-\\trefused|X|m\\tdesign 9.9\\n' > "$F6/allow-a.tsv"
t "6f admitted-and-predicted: an allowed row whose new answer is not admitted against the reference is a STOP" 10 "$(rc_of $CS check --step a --dir "$F6/a-unlisted" --ref "$F6/ref-a" --prev "$F6/ref-a" --admit "$F6/admit.tsv" --allow "$F6/allow-a.tsv" --prev-rule admitted-and-predicted)"
t "6f its reason" yes "$(has 'PREV_RULE admitted-and-predicted; the new answer is not admitted against the reference\\)$' "$F6/a-unlisted/check-step.txt")"
printf 'a\\ta|P|J9|sloppy\\taccepted|-|-\\trefused|X|m\\tdesign 9.8\\n' >> "$F6/allow.tsv"
t "6f2 allow-check: a good allow file (98a's form)" 0 "$(rc_of $CS allow-check --allow "$F6/allow.tsv")"
t "6f2 its ALLOW OK line" yes "$(has '^ALLOW OK .*allow.tsv rows=2 sha256=[0-9a-f]{64}$')"
t "6f2 an allow row not used at the step is an INFO line" yes "$($CS check --step a --dir "$F6/a-eq" --ref "$F6/ref-a" --prev "$F6/prev-a" --admit "$F6/admit.tsv" --allow "$F6/allow.tsv" --prev-rule admitted-and-predicted > /dev/null; has '^INFO a allow row .*allow.tsv:2 not used at this step' "$F6/a-eq/check-step.txt")"
for bad in "a\\ta|P|J3|sloppy\\trefused|X|m\\taccepted|-|-" "x\\ta|P|J3|sloppy\\trefused|X|m\\taccepted|-|-\\td" "a\\tc|P|J3\\trefused\\taccepted\\td" \\
           "a\\ta|P|J3|sloppy\\tsame\\tsame\\td" "a\\ta|P|J3|sloppy\\trefused|X|m\\taccepted|-|-\\t " "dup"; do
  if [ "$bad" = dup ]; then cat "$F6/allow.tsv" "$F6/allow.tsv" > "$F6/allow-bad.tsv"; else printf "$bad\\n" > "$F6/allow-bad.tsv"; fi
  t "6f2 allow-check refuses a malformed allow file (2): $(printf "$bad" | tr '\\t' ' ' | cut -c1-40)" 2 "$(rc_of $CS allow-check --allow "$F6/allow-bad.tsv")"
done
t "6f2 check-step refuses to compare with a malformed allow file (2)" 2 "$(rc_of $CS check --step a --dir "$F6/a-eq" --ref "$F6/ref-a" --prev "$F6/prev-a" --admit "$F6/admit.tsv" --allow "$F6/allow-bad.tsv" --prev-rule admitted-and-predicted)"
''')

# 6l3/6l4 (99a) and 6t (93a), after 6s
rep('''t "6n c: equal" 0 "$(ck c c-eq)"''', r'''# 6l3-6l4: answer 99a, the B-1 probes read against their manifest (B1PROBE_RULE manifest)
mkfold d-b1mv; printf 'id\tanswer\nb01\t2\n' > "$F6/d-b1mv/probes-b1/answers.tsv"; printf '# folder x\nid\tanswer\texpected\tread\nb01\t2\t2\tMATCH\n# MATCH 1\n' > "$F6/d-b1mv/probes-b1.txt"
t "6l3 manifest: a B-1 probe move that matches its manifest is not a STOP (99a)" 0 "$(rc_of $CS "${CKS[@]}" --dir "$F6/d-b1mv" --b1probe-rule manifest)"
t "6l3 the move is recorded as an INFO line" yes "$(has '^INFO d d\|b1probe\|b01 ref=1 now=2 \(a B-1 probe move, manifest reading MATCH: recorded, not judged by the list; answer 99a' "$F6/d-b1mv/check-step.txt")"
t "6l3 under strict the same move is a STOP" 10 "$(rc_of $CS "${CKS[@]}" --dir "$F6/d-b1mv" --b1probe-rule strict)"
mkfold d-b1nr; printf 'id\tanswer\nb01\t1\nb02\t3\n' > "$F6/d-b1nr/probes-b1/answers.tsv"; printf '# folder x\nid\tanswer\texpected\tread\nb01\t1\t1\tMATCH\n' > "$F6/d-b1nr/probes-b1.txt"
t "6l4 manifest: a B-1 probe row with no MATCH/DIFF reading is a STOP" yes "$($CS "${CKS[@]}" --dir "$F6/d-b1nr" --b1probe-rule manifest > /dev/null 2>&1; has '^STOP d d\|b1probe\|b02 now=3 \(a B-1 probe with no MATCH/DIFF reading' "$F6/d-b1nr/check-step.txt")"
# 6t: answer 93a, the dated one-row step-c list (commit 1 only, a SyntaxError at the parse), and 98a at commit 1a
SK='c|Broiler.JavaScript.Compiler.Tests|Broiler.JavaScript.Compiler.Tests.PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype'
python3 -I - "$F6" "${SK#c|Broiler.JavaScript.Compiler.Tests|}" <<'PY'
import os, sys
r, fq = sys.argv[1], sys.argv[2]
ns = "http://microsoft.com/schemas/VisualStudio/TeamTest/2010"
def trx(path, results):
    os.makedirs(os.path.dirname(path), exist_ok=True)
    body = "".join('<UnitTestResult testName="%s" outcome="%s" duration="%s"><Output><ErrorInfo><Message>%s</Message></ErrorInfo></Output></UnitTestResult>' % x for x in results)
    open(path, "w").write('<?xml version="1.0"?><TestRun xmlns="%s"><Results>%s</Results><ResultSummary><Counters total="%d"/></ResultSummary></TestRun>' % (ns, body, len(results)))
SE = "Broiler.JavaScript.Runtime.JSException : SyntaxError: &apos;super&apos; keyword unexpected here"
for name, out, msg, other in (("ref-ct", "Passed", "", "Passed"), ("ct-adm", "Failed", SE, "Passed"), ("ct-other", "Failed", "Assert.Equal() Failure: 8", "Passed"),
                              ("ct-two", "Failed", SE, "Failed"), ("ct-pass", "Passed", "", "Passed")):
    trx(os.path.join(r, name, "trx", "Broiler.JavaScript.Compiler.Tests.trx"), [(fq, out, "00:00:01", msg), ("N.C.T1", other, "00:00:01", "x" if other == "Failed" else "")])
PY
$CS check --step c --dir "$F6/ref-ct" --reference > /dev/null; hashf "$F6/ref-ct"
LST=$F6/stepc-admit.tsv
mklst() { printf 'commit\tstep\tkey\treference answer\tanswer\tmessage\tsource\n'; printf '%s\t%s\t%s\t%s\t%s\t%s\t%s\n' "${1:-1}" c "${2:-$SK}" "exact:['Passed']" "${3:-exact:['Failed']}" "${4:-glob:*SyntaxError*}" "dated 2026-12-11, one row (fixture)"; }
mklst > "$LST"
SCA=(--stepc-admit "$LST" --stepc-admit-key "$SK" --stepc-admit-commit 1)
ckc() { local d=$1; shift; rc_of $CS check --step c --dir "$F6/$d" --ref "$F6/ref-ct" --prev-is-ref --admit "$F6/admit.tsv" "$@"; }
t "6t commit 1: exactly that test failing with a SyntaxError is admitted (93a; rc 0)" 0 "$(ckc ct-adm "${SCA[@]}" --commit-id 1)"
t "6t its NOTE line names the list and 93a" yes "$(has "^NOTE c c\|.*PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype ref=\['Passed'\] now=\['Failed'\] \(stepc-admit.tsv:2: dated 2026-12-11, one row \(fixture\); answer 93a: commit 1's step c only; message=.*SyntaxError" "$F6/ct-adm/check-step.txt")"
t "6t the failure message is kept beside the outcome in rows.tsv" yes "$(has "PropertyStoreCacheTests.*	\['Failed'\]	.*SyntaxError" "$F6/ct-adm/rows.tsv")"
t "6t commit 1a: the same failure stops (10)" 10 "$(ckc ct-adm "${SCA[@]}" --commit-id 1a)"
t "6t its STOP line names 93a's commit" yes "$(has "^STOP c .*PropertyStoreCacheTests.* \(not in the list; answer 93a's step-c admission \(stepc-admit.tsv:2\) is commit 1's alone; at commit 1a this test's failure stops\)$" "$F6/ct-adm/check-step.txt")"
t "6t commit 1: another failure message of that test stops (10)" 10 "$(ckc ct-other "${SCA[@]}" --commit-id 1)"
t "6t its reason" yes "$(has 'admits only a failure whose message matches \*SyntaxError\*' "$F6/ct-other/check-step.txt")"
t "6t commit 1: another test failing beside it stops (10), the admitted one still a NOTE" yes "$(ckc ct-two "${SCA[@]}" --commit-id 1 > /dev/null; [ "$(has '^STOP c c\|Broiler.JavaScript.Compiler.Tests\|N.C.T1 ' "$F6/ct-two/check-step.txt")" = yes ] && [ "$(has '^NOTE c .*PropertyStoreCacheTests' "$F6/ct-two/check-step.txt")" = yes ] && echo yes || echo no)"
t "6t commit 1 without the list: a STOP (10)" 10 "$(ckc ct-adm --commit-id 1)"
t "6t stepc-admit-check: the one row" 0 "$(rc_of $CS stepc-admit-check "${SCA[@]}")"
t "6t its STEPC-ADMIT OK line" yes "$(has '^STEPC-ADMIT OK .*commit=1 key=c\|.*message=\*SyntaxError\*$')"
{ mklst; mklst | tail -1; } > "$F6/stepc-bad.tsv"
t "6t2 two data rows are refused (2)" 2 "$(rc_of $CS stepc-admit-check --stepc-admit "$F6/stepc-bad.tsv" --stepc-admit-key "$SK" --stepc-admit-commit 1)"
mklst 1 'c|Broiler.JavaScript.Compiler.Tests|N.C.T1' > "$F6/stepc-bad.tsv"
t "6t2 another key is refused (2)" 2 "$(rc_of $CS stepc-admit-check --stepc-admit "$F6/stepc-bad.tsv" --stepc-admit-key "$SK" --stepc-admit-commit 1)"
mklst 1a > "$F6/stepc-bad.tsv"
t "6t2 another commit is refused (2)" 2 "$(rc_of $CS stepc-admit-check --stepc-admit "$F6/stepc-bad.tsv" --stepc-admit-key "$SK" --stepc-admit-commit 1)"
mklst 1 "$SK" 'glob:*' > "$F6/stepc-bad.tsv"
t "6t2 an answer pattern other than exact:['Failed'] is refused (2)" 2 "$(rc_of $CS stepc-admit-check --stepc-admit "$F6/stepc-bad.tsv" --stepc-admit-key "$SK" --stepc-admit-commit 1)"
mklst 1 "$SK" "exact:['Failed']" 'glob:*' > "$F6/stepc-bad.tsv"
t "6t2 a message pattern not naming SyntaxError is refused (2)" 2 "$(rc_of $CS stepc-admit-check --stepc-admit "$F6/stepc-bad.tsv" --stepc-admit-key "$SK" --stepc-admit-commit 1)"
t "6t2 check-step refuses to compare with a malformed list (2)" 2 "$(ckc ct-adm --stepc-admit "$F6/stepc-bad.tsv" --stepc-admit-key "$SK" --stepc-admit-commit 1 --commit-id 1)"
ckc ct-adm "${SCA[@]}" --commit-id 1 > /dev/null; hashf "$F6/ct-adm"   # commit 1's folder, admitted
t "6t3 commit 1a (98a): the revised test passing again, no allow row: a STOP against commit 1 (10)" 10 "$(rc_of $CS check --step c --dir "$F6/ct-pass" --ref "$F6/ref-ct" --prev "$F6/ct-adm" --admit "$F6/admit.tsv" "${SCA[@]}" --commit-id 1a --prev-rule admitted-and-predicted)"
printf 'c\t%s\t%s\t%s\tdesign-1-1c.md 8.2 (fixture)\n' "$SK" "['Failed']" "['Passed']" > "$F6/allow-c.tsv"
t "6t3 with the design's allow row (written before the step) it is allowed (0)" 0 "$(rc_of $CS check --step c --dir "$F6/ct-pass" --ref "$F6/ref-ct" --prev "$F6/ct-adm" --admit "$F6/admit.tsv" "${SCA[@]}" --commit-id 1a --allow "$F6/allow-c.tsv" --prev-rule admitted-and-predicted)"
t "6t3 the allowed NOTE line" yes "$(has "^NOTE c .*PropertyStoreCacheTests.* prev=\['Failed'\] now=\['Passed'\] \(against the previous commit, allowed \(.*allow-c.tsv:1\)\)$" "$F6/ct-pass/check-step.txt")"
t "6n c: equal" 0 "$(ck c c-eq)"''')

# section 16: the 93a list before the first commit-1 step c; the admitted test in every scenario
rep('''    trx(os.path.join(d, "Broiler.JavaScript.Compiler.Tests.trx"), [timing, ("N.C.T1", "Passed", "00:00:01", "")])''',
    '''    trx(os.path.join(d, "Broiler.JavaScript.Compiler.Tests.trx"), [timing, ("N.C.T1", "Passed", "00:00:01", ""), adm])''')
rep('''def scenario(name, timing, rerun=None):''', '''ADM = "Broiler.JavaScript.Compiler.Tests.PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype"
def scenario(name, timing, rerun=None, adm=(ADM, "Passed", "00:00:01", "")):''')
rep('''scenario("ref-fail", F, [P])
PY''', '''scenario("ref-fail", F, [P])
scenario("adm", P, adm=(ADM, "Failed", "00:00:01", "Broiler.JavaScript.Runtime.JSException : SyntaxError: &apos;super&apos; keyword unexpected here"))
PY''')
rep('''WR() { local lab=$1 st=$2 c=$3 o=$4; rc_of bash "$HERE/wrap-v13.sh" "$lab" "$o" bash "$HERE/run-step-v13.sh" "$lab" "$st" "$c" "$o"; }''',
    r'''WR() { local lab=$1 st=$2 c=$3 o=$4; rc_of bash "$HERE/wrap-v13.sh" "$lab" "$o" bash "$HERE/run-step-v13.sh" "$lab" "$st" "$c" "$o"; }
# answer 93a's dated one-row list, listed in a cont list recorded before RB-4's first HELD (commit 1's step c needs it)
SL=$S/b1/notes/dated/stepc-admit-2026-12-11.tsv; mkdir -p "$(dirname "$SL")"
{ printf 'commit\tstep\tkey\treference answer\tanswer\tmessage\tsource\n'
  printf '1\tc\t%s\t%s\t%s\t%s\t%s\n' 'c|Broiler.JavaScript.Compiler.Tests|Broiler.JavaScript.Compiler.Tests.PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype' \
    "exact:['Passed']" "exact:['Failed']" 'glob:*SyntaxError*' 'dated 2026-12-11 (fixture), answer 93a'; } > "$SL"
{ echo "# batch $(utcnow) selftest 93a step-c list"; sha256sum "$SL"; } >> "$CONT"
echo "$(date -u -d '-12 min' +%Y-%m-%dT%H:%M:%SZ) $(sha256sum "$CONT" | cut -d' ' -f1) $(stat -c %s "$CONT") 0" >> "$LG/cont-recorded.txt"
echo "$(date -u -d '-10 min' +%Y-%m-%dT%H:%M:%SZ) lock ref-a HELD" >> "$LG/gate.log"''')
rep('''t "16b c-35c/rows.tsv is the whole population (the rerun overlaid)" 4 "$(grep -c . "$S/b1/x1/c-35c/rows.tsv")"''',
    '''t "16b c-35c/rows.tsv is the whole population (the rerun overlaid)" 5 "$(grep -c . "$S/b1/x1/c-35c/rows.tsv")"
t "16b commit 1's step c read answer 93a's list (env.txt)" yes "$(has '^STEPC_ADMIT .*stepc-admit-2026-12-11.tsv [0-9a-f]{64} in the cont list recorded at .*; commit 1$' "$S/b1/x1/c/env.txt")"''')
rep('''t "16o WORK_BASE_RULE pending (no WORK_BASE): A3_PREV=ref is refused (2)" 2 "$(SELFTEST_WORK_BASE_ENV= A3_PREV=ref rc_of bash "$HERE/run-step-v13.sh" x5c-c c "$X5" "$S/b1/x5/c3")"
t "16o the refusal names the owner-reserved base" yes "$(has 'the work branch base is owner-reserved and not set' "$S/b1/x5/c3/logs/run-step.log")"
bash "$HERE/cleanup-v13.sh" > /dev/null''', r'''t "16o no WORK_BASE (WORK_BASE_RULE pending): A3_PREV=ref is refused (2)" 2 "$(SELFTEST_WORK_BASE_ENV= A3_PREV=ref rc_of bash "$HERE/run-step-v13.sh" x5c-c c "$X5" "$S/b1/x5/c3")"
t "16o the refusal names the missing base" yes "$(has 'gives no work branch base' "$S/b1/x5/c3/logs/run-step.log")"
bash "$HERE/cleanup-v13.sh" > /dev/null
export SELFTEST_STOP_AFTER_HEAD_ENV=0
X8=$(git -C "$WT" commit-tree "$CAND^{tree}" -p "$C1" -m "x8"); idfile x8 1 "$X8"; echo adm > "$ROOT/fake/scenario"
t "16p commit 1's step c with exactly that test failing with a SyntaxError (93a) is rc 0" 0 "$(A3_PREV=ref WR x8-c c "$X8" "$S/b1/x8/c")"
t "16p its NOTE line" yes "$(has "^NOTE c .*PropertyStoreCacheTests.* ref=\['Passed'\] now=\['Failed'\] \(stepc-admit-2026-12-11.tsv:2: .*answer 93a: commit 1's step c only" "$S/b1/x8/c/check-step.txt")"
bash "$HERE/cleanup-v13.sh" > /dev/null
X9=$(git -C "$WT" commit-tree "$CAND^{tree}" -p "$C1" -m "x9"); idfile x9 1a "$X9"
t "16q the same failure at commit 1a stops (10)" 10 "$(A3_PREV=ref WR x9-c c "$X9" "$S/b1/x9/c")"
t "16q its STOP line" yes "$(has "^STOP c .*PropertyStoreCacheTests.*is commit 1's alone; at commit 1a this test's failure stops" "$S/b1/x9/c/check-step.txt")"
bash "$HERE/cleanup-v13.sh" > /dev/null
mv "$SL" "$SL.away"; X10=$(git -C "$WT" commit-tree "$CAND^{tree}" -p "$C1" -m "x10"); idfile x10 1 "$X10"
t "16r commit 1's step c without answer 93a's list is refused (91)" 91 "$(A3_PREV=ref rc_of bash "$HERE/run-step-v13.sh" x10-c c "$X10" "$S/b1/x10/c")"
mv "$SL.away" "$SL"; echo "# an edit" >> "$SL"
t "16r a list no longer at its listed sum is refused (91)" 91 "$(A3_PREV=ref rc_of bash "$HERE/run-step-v13.sh" x10b-c c "$X10" "$S/b1/x10/c2")"
sed -i '$d' "$SL"
bash "$HERE/cleanup-v13.sh" > /dev/null; echo pass > "$ROOT/fake/scenario"''')
open(p, "w").write(s)
print("edited")
