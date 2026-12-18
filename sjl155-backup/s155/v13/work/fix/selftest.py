EDITS = [
# --- header and refusals at the start
(r'''# uses no network. Every check states its expected result; the transcript is <run>/selftest-v13.out, copied to
# $V13/selftest/selftest-v13.out at the end. rc 0 only if every check passes.''',
 r'''# uses no network. Every check states its expected result; the transcript is <run>/selftest-v13.out, copied to
# $V13/selftest/selftest-v13.out at the end. rc 0 only if every check passes.
# Before anything: it refuses (rc 2) while a real gated run may be on: the real gated.txt not "none", the real
# gate.lock held (flock -n, released at once), or a real live() hit. It needs B1_LIST_SHA256 = the sha256 of the real
# $V13/scripts-sha256-v13.txt, whose entries must check and name exactly the files of scripts/: the transcript's
# SELFTEST-LIST lines (start and end) tie its pass to that list (87a). Section 16 runs run-step-v13.sh to its end under
# wrap-v13.sh with a fake dotnet (fixture trx files), so the hashing after wrap, step c's timing rule (90a, the
# overlaid c-35c, the next commit against it), the reference's 35c and the build's 35c are taken end to end.'''),
(r'''HERE=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd -P)
V13DIR=$(dirname "$HERE")
READ_LISTS=0; SMOKE=0
for a in "$@"; do case "$a" in --read-merged-lists) READ_LISTS=1 ;; --dotnet-smoke) SMOKE=1 ;; *) echo "unknown option $a" >&2; exit 2 ;; esac; done''',
 r'''HERE=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd -P)
V13DIR=$(dirname "$HERE")
READ_LISTS=0; SMOKE=0
for a in "$@"; do case "$a" in --read-merged-lists) READ_LISTS=1 ;; --dotnet-smoke) SMOKE=1 ;; *) echo "unknown option $a" >&2; exit 2 ;; esac; done
# no self-test beside a real gated run (its fake processes and launch-shaped argv would be seen by a real gate)
REAL_LOGS=$(dirname "$V13DIR")/b1/logs-v13
case "$(cat "$REAL_LOGS/gated.txt" 2>/dev/null || echo none)" in none*) ;; *) echo "selftest: refused, the real gated.txt is not none" >&2; exit 2 ;; esac
if [ -e "$REAL_LOGS/gate.lock" ]; then
  ( flock -n 7 || exit 1 ) 7>>"$REAL_LOGS/gate.lock" || { echo "selftest: refused, the real gate lock is held" >&2; exit 2; }
fi
if ! python3 -I "$HERE/procs-v13.py" live --root-pid $$ --scripts "$HERE" --proc /proc > /dev/null; then echo "selftest: refused, a real live() hit" >&2; exit 2; fi
# the real v13 list this self-test is a pass for (87a)
REAL_LIST=$V13DIR/scripts-sha256-v13.txt
REAL_B1=${B1_LIST_SHA256:-}
[ -f "$REAL_LIST" ] && [ -n "$REAL_B1" ] && [ "$(sha256sum "$REAL_LIST" | cut -d' ' -f1)" = "$REAL_B1" ] || { echo "selftest: refused, B1_LIST_SHA256 must be the sha256 of $REAL_LIST" >&2; exit 2; }
list_check() { # the real list's entries check and name exactly the files of scripts/
  sha256sum -c --quiet "$REAL_LIST" > /dev/null 2>&1 || return 1
  [ "$(sed -E 's/^[0-9a-f]{64}  \*?//' "$REAL_LIST" | LC_ALL=C sort)" = "$(for f in "$HERE"/*; do [ -f "$f" ] && echo "$f"; done | LC_ALL=C sort)" ]
}
list_check || { echo "selftest: refused, $REAL_LIST does not check or does not name exactly the files of $HERE" >&2; exit 2; }'''),
(r'''echo "# selftest-v13.sh at $(date -u +%FT%TZ), root $ROOT, scripts $HERE"''',
 r'''echo "# selftest-v13.sh at $(date -u +%FT%TZ), root $ROOT, scripts $HERE"
echo "SELFTEST-LIST start $REAL_LIST $REAL_B1 $(grep -c . "$REAL_LIST") OK"'''),
# --- fakes: dotnet emulation for section 16
(r'''printf '#!/usr/bin/env bash\necho "fake dotnet $*" >> "$(dirname "$0")/dotnet.log"\n' > "$ROOT/fake/dotnet"''',
 r'''cat > "$ROOT/fake/dotnet" <<'EOF'
#!/usr/bin/env bash
# the self-test's dotnet: build passes (or fails the next <n> times, fake/build-fails), test copies a fixture trx
d=$(dirname "$0"); echo "fake dotnet $*" >> "$d/dotnet.log"
case "${1:-}" in
  --version) echo 10.0.100-selftest; exit 0 ;;
  build-server) exit 0 ;;
  build) n=$(cat "$d/build-fails" 2>/dev/null || echo 0)
         if [ "$n" -gt 0 ]; then echo $((n - 1)) > "$d/build-fails"; echo "fake: build failed"; exit 1; fi
         echo "fake: Build succeeded"; exit 0 ;;
  test) res=""; log=""; filt=""; shift 2
        while [ $# -gt 0 ]; do case "$1" in --results-directory) res=$2; shift 2 ;; --logger) log=$2; shift 2 ;; --filter) filt=$2; shift 2 ;; *) shift ;; esac; done
        n=${log#*LogFileName=}; sc=$(cat "$d/scenario"); src=$d/trx/$sc/$n
        [ -z "$filt" ] || [ ! -f "$d/trx/$sc/rerun-$n" ] || src=$d/trx/$sc/rerun-$n
        [ -f "$src" ] || { echo "fake: no fixture $src"; exit 2; }
        mkdir -p "$res"; cp "$src" "$res/$n"
        if grep -q 'outcome="Failed"' "$res/$n"; then exit 1; fi; exit 0 ;;
esac
echo "fake dotnet: not emulated: $*"; exit 3
EOF'''),
# --- the throwaway repository: a manifest at its pinned sum
(r'''echo '{"lockfileVersion": 3}' > "$R/.github/actions/run-test262-shard/terser/package-lock.json"''',
 r'''echo '{"lockfileVersion": 3}' > "$R/.github/actions/run-test262-shard/terser/package-lock.json"
mkdir -p "$R/conformance/parse"; printf '# selftest manifest\nid\tx\tx\tx\tx\tvariants\n' > "$R/conformance/parse/corpus.manifest"
MANSUM=$(sha256sum "$R/conformance/parse/corpus.manifest" | cut -d' ' -f1)'''),
(r'''TERSER_LOCK_SHA256=$LOCKSUM
GATE_POLL_S=1''',
 r'''TERSER_LOCK_SHA256=$LOCKSUM
MANIFEST_SHA256=$MANSUM
GATE_POLL_S=1'''),
(r'''SELFTEST_STOP_AFTER_HEAD=1
STEPS_ALL="a b c"''',
 r'''SELFTEST_STOP_AFTER_HEAD=\${SELFTEST_STOP_AFTER_HEAD_ENV:-1}
STEPS_ALL="a b c"'''),
(r'''echo "Trailer-One: placeholder one" > "$ROOT/trailers.txt"; echo "Trailer-Two: placeholder two" >> "$ROOT/trailers.txt"''',
 r'''echo "Trailer-One: placeholder one" > "$ROOT/trailers.txt"; echo "Trailer-Two: placeholder two" >> "$ROOT/trailers.txt"
printf '# selftest admission table (section 16 compares nothing that needs a row)\n' > "$ROOT/admit-v13.tsv"'''),
# --- this run's own list, from the real list's entries
(r'''( for f in "$HERE"/*; do [ -f "$f" ] && sha256sum "$f"; done; sha256sum "$ROOT/fixtures/listed.txt" ) > "$ROOT/scripts-sha256-v13.txt"''',
 r'''( cat "$REAL_LIST"; sha256sum "$ROOT/fixtures/listed.txt" ) > "$ROOT/scripts-sha256-v13.txt"   # the real list's entries'''),
# --- section 1: FAIL form, unset list, relative path, duplicate listing, listed_by
(r'''t "1b V13CHECK FAIL line well-formed" yes "$(has '^V13CHECK [0-9TZ:-]+ /[^ ]+ [0-9a-f]{64} /[^ ]+ [0-9a-f]{64} FAIL [0-9a-f]{64}$' <(tail -1 "$ACT"))"
echo "listed fixture" > "$ROOT/fixtures/listed.txt"''',
 r'''t "1b V13CHECK FAIL line well-formed" yes "$(has '^V13CHECK [0-9TZ:-]+ /[^ ]+ [0-9a-f]{64} /[^ ]+ [0-9a-f]{64} FAIL [0-9a-f]{64} sum-differs$' <(tail -1 "$ACT"))"
echo "listed fixture" > "$ROOT/fixtures/listed.txt"
t "1b2 v13c with B1_LIST_SHA256 unset is a FAIL" 1 "$(B1_LIST_SHA256= rc_of bash "$L" v13c "$HERE/lib-v13.sh")"
t "1b2 its line" yes "$(has '^V13CHECK [0-9TZ:-]+ /[^ ]+ [0-9a-f]{64} /[^ ]+ [0-9a-f]{64} FAIL [0-9a-f]{64} B1_LIST_SHA256-unset$' <(tail -1 "$ACT"))"
t "1b3 v13c of an unlisted file" 1 "$(rc_of bash "$L" v13c "$ROOT/fixtures/cont-a.txt")"
t "1b3 its line" yes "$(has ' unlisted /[^ ]+ [0-9a-f]{64} FAIL [0-9a-f]{64} not-in-the-list$' <(tail -1 "$ACT"))"'''),
(r'''t "1e HASHCHECK-REFUSED line" yes "$(has '^HASHCHECK-REFUSED /.*run-v13.sh \(in the v13 list; use v13c\)$' <(tail -1 "$ACT"))"''',
 r'''t "1e HASHCHECK-REFUSED line" yes "$(has '^HASHCHECK-REFUSED /.*run-v13.sh \(in the v13 list; use v13c\)$' <(tail -1 "$ACT"))"
t "1e2 hc refuses a relative path" 2 "$(cd "$ROOT" && rc_of bash "$L" hc fixtures/cont-a.txt)"
t "1e3 hc refuses a non-canonical spelling of a v13-list path" 2 "$(rc_of bash "$L" hc "$HERE/../scripts/run-v13.sh")"'''),
(r'''sed -i '1s/selftest fixturez/selftest fixtures/' "$CONT"''',
 r'''sed -i '1s/selftest fixturez/selftest fixtures/' "$CONT"
cp "$CONT" "$ROOT/cont.bak"; { echo "# batch $(utcnow) twice"; sha256sum "$ROOT/fixtures/cont-a.txt"; } >> "$CONT"
t "1f2 a path listed twice fails the cont check" 1 "$(rc_of bash "$L" cont-check)"
cp "$ROOT/cont.bak" "$CONT"
t "1i listed-by: cont-a was in the cont list recorded by now" yes "$(bash "$L" listed-by "$ROOT/fixtures/cont-a.txt" "$(utcnow)" > /dev/null && echo yes || echo no)"
t "1i listed-by: not in a list recorded a minute ago" no "$(bash "$L" listed-by "$ROOT/fixtures/cont-a.txt" "$(date -u -d '-1 min' +%Y-%m-%dT%H:%M:%SZ)" > /dev/null && echo yes || echo no)"'''),
# --- section 4: A3_ALLOW not listed
(r'''echo "L9 123 $(utcnow)" > "$LG/gated.txt"''',
 r'''echo "a\tk\tp\tn\td" > "$ROOT/fixtures/allow-unlisted.tsv"
t "4f an A3_ALLOW not in the cont list is refused (91)" 91 "$(A3_ALLOW=$ROOT/fixtures/allow-unlisted.tsv rc_of bash "$HERE/prestart-v13.sh" st4 lab4 "$C1")"
mkdir -p "$ROOT/build/lab4"
t "4g a leftover build of the label is refused" 1 "$(rc_of bash "$HERE/prestart-v13.sh" st4 lab4 "$C1" c)"
rmdir "$ROOT/build/lab4"
echo "L9 123 $(utcnow)" > "$LG/gated.txt"'''),
# --- section 5: timeout grandchild, unreadable df, the launch's start line, hashes after wrap, clobber guard
(r'''t "5f free under 6144 during a run: the group stopped, 87" 87 "$(rc_of bash "$HERE/wrap-v13.sh" W1 "$S/wd1" bash -c "echo \$\$ > $ROOT/wd1.pid; sleep 30")"
wait || true
t "5f the run's process is gone" no "$(kill -0 "$(cat "$ROOT/wd1.pid")" 2>/dev/null && echo yes || echo no)"''',
 r'''t "5f free under 6144 during a run: the group stopped, 87" 87 "$(rc_of bash "$HERE/wrap-v13.sh" W1 "$S/wd1" bash -c "echo \$\$ > $ROOT/wd1.pid; timeout 30 sleep 30 & echo \$! > $ROOT/wd1t.pid; wait")"
wait || true
t "5f the run's process is gone" no "$(kill -0 "$(cat "$ROOT/wd1.pid")" 2>/dev/null && echo yes || echo no)"
t "5f its timeout grandchild (its own process group) is gone too" no "$(kill -0 "$(cat "$ROOT/wd1t.pid")" 2>/dev/null && echo yes || echo no)"
t "5f the folder's hashes.txt checks after wrap" 0 "$(cd "$S/wd1" && rc_of sha256sum -c --quiet hashes.txt)"
t "5f hashes.txt covers disk.log, watchdog.txt and the exit file" 3 "$(grep -cE '  \./logs/(disk\.log|watchdog\.txt|W1\.exit\.txt)$' "$S/wd1/hashes.txt")"
cp "$S/wd1/logs/disk.log" "$ROOT/wd1-disk.before"
t "5f2 wrap refuses an out folder that holds a finished step (exit 2)" 2 "$(rc_of bash "$HERE/wrap-v13.sh" W1 "$S/wd1" true)"
t "5f2 the finished step's disk.log untouched" yes "$(cmp -s "$S/wd1/logs/disk.log" "$ROOT/wd1-disk.before" && echo yes || echo no)"
echo "x" > "$ROOT/fake/df-home"
t "5f3 an unreadable free figure during a run is a fire (87)" 87 "$(rc_of bash "$HERE/wrap-v13.sh" W5 "$S/wd5" sleep 30)"
t "5f3 the WATCHDOG line names it" yes "$(has '^WATCHDOG 87 .* home unreadable' "$S/wd5/logs/watchdog.txt")"
echo 9000 > "$ROOT/fake/df-home"'''),
(r'''t "5j the start line with the interface" yes "$(has "^[0-9TZ:-]+ start la1 launcher=[0-9]+ run=[0-9]+ B1_LIST_SHA256=$B1_LIST_SHA256 pin=ok step=a commit=$C1 " "$LG/launch-events.log")"''',
 r'''t "5j the start line with the interface" yes "$(has "^[0-9TZ:-]+ start la1 launcher=[0-9]+ run=[0-9]+ B1_LIST_SHA256=$B1_LIST_SHA256 pin=0 step=a commit=$C1 " "$LG/launch-events.log")"
t "5j the step folder's hashes.txt checks (written after wrap's last write)" 0 "$(cd "$S/ref/la1" && rc_of sha256sum -c --quiet hashes.txt)"
t "5j the label's lock and gate lines in the folder" yes "$(has '^[0-9TZ:-]+ gate la1 PASS ' "$S/ref/la1/logs/gate-lines.txt")"
t "5j a second launch into the same out is refused before prestart" 2 "$(B1_STAGE=st4 rc_of bash "$HERE/launch-v13.sh" la1 a "$C1" "$S/ref/la1")"'''),
# --- section 6: fixtures for part C's rows, the K run, e infrastructure, d manifest rule
(r'''os.makedirs(os.path.join(r, "b-now", "classify-ref"))
open(os.path.join(r, "b-now", "classify-ref", "unclassified.tsv"), "w").write(
    "entry\tid\tvariant\tkind\tbase\tafter\tbasis\nK\tJ9\tsloppy\toutcome\trefused T\taccepted -\tno class\nK\tJ8\tsloppy\toutcome\trefused T\taccepted -\tno class\n")''',
 r'''DH = "entry\tid\tvariant\tkind\tbase\tafter\tbase-type\tbase-message\tafter-type\tafter-message\tclass\tbasis\n"
def dl(e, i, v, kind, b, a, cls, basis):
    return "\t".join([e, i, v, kind, b, a, "-", "-", "-", "-", cls, basis]) + "\n"
os.makedirs(os.path.join(r, "b-now", "classify-ref")); os.makedirs(os.path.join(r, "b-now", "classify-ref-k"))
with gzip.open(os.path.join(r, "b-now", "classify-ref", "differences.tsv.gz"), "wt", encoding="utf-8") as f:
    f.write(DH + dl("P", "J1", "strict", "outcome", "accepted", "refused", "E", "row EE0001 by the library's code X")
            + dl("P", "J5", "strict", "outcome", "accepted", "refused", "E", "row EE0099 by the library's code Y")
            + dl("P", "J7", "raw", "message", "refused", "refused", "M", "same type, another text"))
open(os.path.join(r, "b-now", "classify-ref", "unclassified.tsv"), "w").write("entry\tid\tvariant\tkind\tbase\tafter\treason\n")
with gzip.open(os.path.join(r, "b-now", "classify-ref-k", "differences.tsv.gz"), "wt", encoding="utf-8") as f:
    f.write(DH + dl("K", "J6", "sloppy", "outcome", "accepted", "refused", "C1", "row EE0076 (kind) by the library's code Z")
            + dl("K", "J4", "sloppy", "outcome", "accepted", "refused", "T", "row EE0090 by the library's code W"))
open(os.path.join(r, "b-now", "classify-ref-k", "unclassified.tsv"), "w").write(
    "entry\tid\tvariant\tkind\tbase\tafter\treason\nK\tJ9\tsloppy\toutcome\trefused T\taccepted -\tno class\nK\tJ8\tsloppy\toutcome\trefused T\taccepted -\tno class\n")'''),
(r'''    open(os.path.join(r, name, "probes-b1", "answers.tsv"), "w").write("id\tanswer\nb01\t1\n")''',
 r'''    open(os.path.join(r, name, "probes-b1", "answers.tsv"), "w").write("id\tanswer\nb01\t1\n")
    open(os.path.join(r, name, "probes-b1.txt"), "w").write("# folder x\nid\tanswer\texpected\tread\nb01\t1\t%s\t%s\n# MATCH 0\n" % (("1", "MATCH") if name == "ref-d" else ("2", "DIFF")))'''),
(r'''e("ref-e", {}); e("e-now", {("test/b.js", "terser"): "failed"}); e("e-broken", {}, broken=True)''',
 r'''e("ref-e", {("test/a.js", "original"): "failed"}); e("e-now", {("test/a.js", "original"): "failed", ("test/b.js", "terser"): "failed"}); e("e-broken", {}, broken=True)
e("e-infra", {})
s = json.load(open(os.path.join(r, "e-infra", "test262.json")))
s["results"][0].update({"status": "failed", "infrastructure": True, "reason": "infrastructure error (OSError): x"})
open(os.path.join(r, "e-infra", "test262.json"), "w").write(json.dumps(s))
e("e-msg", {("test/a.js", "original"): "failed"})
s = json.load(open(os.path.join(r, "e-msg", "test262.json")))
s["results"][0]["stderr"] = "Uncaught Test262Error: another text"
open(os.path.join(r, "e-msg", "test262.json"), "w").write(json.dumps(s))
for name, out in (("ref-c", "Passed"), ("c-eq", "Passed")):
    trx(os.path.join(r, name, "trx", "Broiler.JavaScript.Compiler.Tests.trx"), [("N.C.T1", out, "00:00:01", "")])
trx(os.path.join(r, "c-reffail", "trx", "Broiler.JavaScript.Compiler.Tests.trx"), [("N.C.T1", "Failed", "00:00:01", "x")])'''),
(r'''    "d\td|probe|T004-EE0018-top\tglob:THROWS*\t=MSG\tfixture probe-msgs\n")''',
 r'''    "d\td|probe|T004-EE0018-top\tglob:THROWS*\t=MSG\tfixture probe-msgs\n"
    "partc-row\tP|J1|strict\taccepted->refused\trows:EE0001,EE0002\tfixture 3.1\n"
    "partc-row\tK|*|*\taccepted->refused\tC1:EE0021,EE0054;T:*\tfixture 3.3\n"
    "partc-row\t*|*|raw\t*\tnone\tfixture 3.5\n")'''),
(r'''for x in ref-a prev-a ref-b ref-d ref-e; do st=${x#*-}; [ "$st" = e ] && st=e-eval-neg; $CS check --step "$st" --dir "$F6/$x" --reference > /dev/null; hashf "$F6/$x"; done''',
 r'''for x in ref-a prev-a ref-b ref-d ref-e ref-c; do st=${x#*-}; [ "$st" = e ] && st=e-eval-neg; $CS check --step "$st" --dir "$F6/$x" --reference > /dev/null; hashf "$F6/$x"; done'''),
(r'''t "6g b: 41c's pass column and the J9 row admitted, J8 unclassified a STOP" 10 "$(ck b b-now --classify-ref "$F6/b-now/classify-ref")"''',
 r'''t "6g b: 41c's pass column and the J9 row admitted, J8 unclassified a STOP" 10 "$(ck b b-now --classify-ref "$F6/b-now/classify-ref" --classify-ref-k "$F6/b-now/classify-ref-k")"'''),
(r'''t "6h b: a failing closure test is a STOP (part D)" yes''',
 r'''t "6g2 part C rows: J1 by a candidate row passes" no "$(has 'b\|partc\|P\|J1\|strict' "$F6/b-now/check-step.txt")"
t "6g2 part C rows: J5 (no line of 3.1) a STOP" yes "$(has '^STOP b b\|partc\|P\|J5\|strict .*no line of the list admits' "$F6/b-now/check-step.txt")"
t "6g2 part C rows: K J6 C1 by EE0076, outside 3.3's four rows, a STOP" yes "$(has '^STOP b b\|partc\|K\|J6\|sloppy .*outside the rows the list names' "$F6/b-now/check-step.txt")"
t "6g2 part C rows: K J4 class T passes" no "$(has 'b\|partc\|K\|J4\|sloppy' "$F6/b-now/check-step.txt")"
t "6g2 part C rows: a raw variant's M move a STOP (3.5)" yes "$(has '^STOP b b\|partc\|P\|J7\|raw .*every raw and json variant unmoved' "$F6/b-now/check-step.txt")"
t "6h b: a failing closure test is a STOP (part D)" yes'''),
(r'''t "6k e: a runner failure (cut summary) is 20, the 35c path" 20 "$(ck e-eval-neg e-broken)"''',
 r'''t "6k e: a runner failure (cut summary) is 20, the 35c path" 20 "$(ck e-eval-neg e-broken)"
t "6k2 e: an infrastructure result is a run failure (20), not a verdict" 20 "$(ck e-eval-neg e-infra)"
t "6k3 e: a failure message moved with the status unchanged is rc 0" 0 "$(ck e-eval-neg e-msg)"
t "6k3 its INFO line (status only, spec 2.7)" yes "$(has '^INFO e-eval-neg e\|test/a.js\|original status failed unchanged, failure message moved' "$F6/e-msg/check-step.txt")"
t "6l2 d: under B1PROBE_RULE manifest a b1 probe DIFF is a STOP" yes "$(ck d d-now --b1probe-rule manifest > /dev/null; has '^STOP d d\|b1probe\|b01 .*B1PROBE_RULE manifest' "$F6/d-now/check-step.txt")"
t "6l2 and its move against the reference is not compared" no "$(has '^STOP d d\|b1probe\|b01 ref=' "$F6/d-now/check-step.txt")"
t "6n c: equal" 0 "$(ck c c-eq)"
t "6o a tampered reference rows.tsv is refused (2)" 2 "$(echo 'x' >> "$F6/ref-c/rows.tsv"; ck c c-eq)"
t "6p reference mode: a failing step-c test stops RB-4 (10)" 10 "$(rc_of $CS check --step c --dir "$F6/c-reffail" --reference)"
t "6p its REFSTOP line" yes "$(has '^REFSTOP c c\|Broiler.JavaScript.Compiler.Tests\|N.C.T1 ' "$F6/c-reffail/check-step.txt")"'''),
# --- section 7: rerun incomplete
(r'''t "7g another failure, rerun passes" stop-other "$(dec other 0 1)"''',
 r'''t "7g another failure, rerun passes" stop-other "$(dec other 0 1)"
t "7h the rerun answers no stopped key (rc 20)" stop-rerun-incomplete "$(dec timing-only 20 1)"'''),
# --- section 9: commit-candidate fixture (commit-id, env, summaries, exit lines)
(r'''CDIR=$S/b1/c9; mkdir -p "$CDIR"
for st in a b c; do
  mkdir -p "$CDIR/$st"; echo "commit $CAND" > "$CDIR/$st/archive.txt"; echo 0 > "$CDIR/$st/check-step.rc"; hashf "$CDIR/$st"
done
echo 10 > "$CDIR/c/check-step.rc"; echo "fail-then-pass-90a c -> c-35c" > "$CDIR/c/STEPC.txt"; hashf "$CDIR/c"
mkdir -p "$CDIR/c-35c"; echo 0 > "$CDIR/c-35c/check-step.rc"; hashf "$CDIR/c-35c"''',
 r'''CDIR=$S/b1/c9; mkdir -p "$CDIR"
printf '1\t%s\n' "$CAND" > "$CDIR/commit-id.txt"
{ echo "# batch $(utcnow) selftest c9"; sha256sum "$CDIR/commit-id.txt"; } >> "$CONT"
for st in a b c; do
  mkdir -p "$CDIR/$st"; echo "commit $CAND" > "$CDIR/$st/archive.txt"; echo 0 > "$CDIR/$st/check-step.rc"
  echo "SUMMARY $st stop=0 note=0 rows=1 rc=0" > "$CDIR/$st/check-step.txt"
  printf 'label=c9-%s step=%s commit=%s out=%s tree=x reference-mode=0\nB1_LIST_SHA256=%s\nA3_PREV=ref\ncommit id 1 from %s\n' \
    "$st" "$st" "$CAND" "$CDIR/$st" "$B1_LIST_SHA256" "$CDIR/commit-id.txt" > "$CDIR/$st/env.txt"
  echo "$(utcnow) exit c9-$st rc=0" >> "$LG/launch-events.log"
  hashf "$CDIR/$st"
done
echo 10 > "$CDIR/c/check-step.rc"; echo "SUMMARY c stop=1 note=0 rows=1 rc=10" > "$CDIR/c/check-step.txt"
echo "fail-then-pass-90a c -> c-35c" > "$CDIR/c/STEPC.txt"; hashf "$CDIR/c"
mkdir -p "$CDIR/c-35c"; echo 0 > "$CDIR/c-35c/check-step.rc"
echo "STEPC fail-then-pass first=9.1 (1830/201) rerun=passed (00:00:02) (answer 90a, commit 1; label map c -> c-35c)" > "$CDIR/c-35c/STEPC.txt"; hashf "$CDIR/c-35c"'''),
(r'''t "9e the bundle verifies" 0 "$(rc_of git -C "$WT" bundle verify "$S/b1/bundle/sjl-15-5.bundle")"''',
 r'''t "9e the bundle verifies" 0 "$(rc_of git -C "$WT" bundle verify "$S/b1/bundle/sjl-15-5.bundle")"
t "9e the label map is written before the fast-forward" yes "$(awk '/^label map: /{l=NR} /^committed: /{c=NR} END{print (l && c && l < c) ? "yes" : "no"}' "$CDIR/commit-candidate.txt")"
t "9f --resume when HEAD is already the candidate" 0 "$(rc_of $CC "$C1" "$TR8" "$ROOT/msg8.txt" "${CCA[@]}" --resume)"'''),
# --- section 10: guarded paths, git failures
(r'''G -C "$WT" checkout -q sjl-15-5''',
 r'''G -C "$WT" checkout -q --detach "$C1"
mkdir -p "$WT/docs" "$WT/Broiler.ECMAScript/Lib"; echo d > "$WT/docs/n.md"; echo e > "$WT/Broiler.ECMAScript/Lib/E.cs"; G -C "$WT" add -A; G -C "$WT" commit -qm "g3"; G3=$(git -C "$WT" rev-parse HEAD)
printf 'docs/n.md\nBroiler.ECMAScript/Lib/E.cs\n' > "$ROOT/paths10g.txt"
t "10h a docs/ path without --allow-prefix is GUARDED" yes "$(bash "$HERE/pathguard-v13.sh" "$WT" "$C1" "$G3" "$ROOT/paths10g.txt" "$ROOT/empty.txt" > "$LAST" 2>&1 || true; has '^  GUARDED docs/n.md')"
t "10h with --allow-prefix docs/ it is allowed" no "$(bash "$HERE/pathguard-v13.sh" "$WT" "$C1" "$G3" "$ROOT/paths10g.txt" "$ROOT/empty.txt" --allow-prefix docs/ > "$LAST" 2>&1 || true; has '^  GUARDED docs/n.md')"
t "10i under Broiler.ECMAScript/ only docs/ can be allowed (PR-155-3)" yes "$(bash "$HERE/pathguard-v13.sh" "$WT" "$C1" "$G3" "$ROOT/paths10g.txt" "$ROOT/empty.txt" --allow-prefix Broiler.ECMAScript/ > "$LAST" 2>&1 || true; has '^  GUARDED Broiler.ECMAScript/Lib/E.cs')"
t "10j a prefix without a trailing slash is refused (2)" 2 "$(rc_of bash "$HERE/pathguard-v13.sh" "$WT" "$C1" "$G3" "$ROOT/paths10g.txt" "$ROOT/empty.txt" --allow-prefix docs)"
t "10k greps on a repository that does not hold the ids is rc 2, never none" 2 "$(rc_of bash "$HERE/greps-v13.sh" "$V" "$C1" "$G3")"
G -C "$WT" checkout -q sjl-15-5'''),
# --- section 11: hashes, devcheck's --b1-probes, the snippet column, substitution 2's token
(r'''printf 'x1\tDECISIVE\t1\n' > "$ROOT/expected11.tsv"
t "11a devcheck CLEAN" 0 "$(rc_of python3 -I "$HERE/devcheck-v13.py" --dev "$D2" --expected "$ROOT/expected11.tsv" --out "$ROOT/dc11.txt")"
t "11b devcmp EQUAL under the two named substitutions" 0 "$(rc_of python3 -I "$HERE/devcmp-v13.py" --this "$D2" --earlier "$D1" --out "$ROOT/dm11.txt")"
sed -i 's/^b01\t1\t1\tMATCH$/b01\t1\t1\tMATCX/' "$D2/probes-b1.txt"
t "11c one byte elsewhere in probes-b1.txt is DIFFERENT" 1 "$(rc_of python3 -I "$HERE/devcmp-v13.py" --this "$D2" --earlier "$D1" --out "$ROOT/dm11.txt")"
sed -i 's/MATCX$/MATCH/' "$D2/probes-b1.txt"; echo "y => 2" >> "$D2/snippets/s1.out.txt"
t "11d a snippet output difference is DIFFERENT" 1 "$(rc_of python3 -I "$HERE/devcmp-v13.py" --this "$D2" --earlier "$D1" --out "$ROOT/dm11.txt")"
echo s1 > "$ROOT/new11.txt"''',
 r'''for d in "$D1" "$D2"; do hashf "$d"; done
printf 'x1\tDECISIVE\t1\ts1\n' > "$ROOT/expected11.tsv"
mkdir -p "$ROOT/b1p11"; printf 'id\texpected\nb01\t1\n' > "$ROOT/b1p11/expected.tsv"
DCM="python3 -I $HERE/devcmp-v13.py --this $D2 --earlier $D1 --out $ROOT/dm11.txt"
t "11a devcheck CLEAN" 0 "$(rc_of python3 -I "$HERE/devcheck-v13.py" --dev "$D2" --expected "$ROOT/expected11.tsv" --out "$ROOT/dc11.txt" --b1-probes "$ROOT/b1p11")"
t "11b devcmp EQUAL under the two named substitutions" 0 "$(rc_of $DCM)"
sed -i 's/^b01\t1\t1\tMATCH$/b01\t1\t1\tMATCX/' "$D2/probes-b1.txt"; hashf "$D2"
t "11c one byte elsewhere in probes-b1.txt is DIFFERENT" 1 "$(rc_of $DCM)"
sed -i 's/MATCX$/MATCH/' "$D2/probes-b1.txt"; sed -i '1s|/home/user/|/home/other/|' "$D2/probes-b1.txt"; hashf "$D2"
t "11c2 line 1 differing by more than the label is DIFFERENT" 1 "$(rc_of $DCM)"
sed -i '1s|/home/other/|/home/user/|' "$D2/probes-b1.txt"; echo "y => 2" >> "$D2/snippets/s1.out.txt"; hashf "$D2"
t "11d a snippet output difference is DIFFERENT" 1 "$(rc_of $DCM)"
echo s1 > "$ROOT/new11.txt"'''),
(r'''t "11e a snippet the brief lists as new is read against its expected rows" 0 "$(rc_of python3 -I "$HERE/devcmp-v13.py" --this "$D2" --earlier "$D1" --out "$ROOT/dm11.txt" --new "$ROOT/new11.txt" --expected "$ROOT/expected11.tsv")"''',
 r'''t "11e a snippet the brief lists as new is read against its expected rows" 0 "$(rc_of $DCM --new "$ROOT/new11.txt" --expected "$ROOT/expected11.tsv")"
printf 'x1\tDECISIVE\t1\ts1\nx9\tEXPECT\t9\ts1\n' > "$ROOT/expected11b.tsv"
t "11e2 an expected row the new snippet does not answer is DIFFERENT" 1 "$(rc_of $DCM --new "$ROOT/new11.txt" --expected "$ROOT/expected11b.tsv")"
rm -f "$D2/probes-b1.txt"; hashf "$D2"
t "11f devcheck: B-1 probes required and none written is NOT CLEAN" 1 "$(rc_of python3 -I "$HERE/devcheck-v13.py" --dev "$D2" --expected "$ROOT/expected11.tsv" --out "$ROOT/dc11.txt" --b1-probes "$ROOT/b1p11")"
echo tamper >> "$D2/build-warnings.txt"
t "11g a dev folder not at its hashes is refused (2)" 2 "$(rc_of python3 -I "$HERE/devcheck-v13.py" --dev "$D2" --expected "$ROOT/expected11.tsv" --out "$ROOT/dc11.txt" --b1-probes none)"'''),
# --- section 12: labels as INFO, scratch paths fail
(r'''good "a subject" "Another line." > "$ROOT/m5.txt"; t "12f (5) a quoted line absent" 1 "$(rc_of $MC "$ROOT/m5.txt" "$ROOT/trailers.txt" --records "$ROOT/rec12.txt" --quoted "$ROOT/q12.txt")"''',
 r'''good "a subject" "Another line." > "$ROOT/m5.txt"; t "12f (5) a quoted line absent" 1 "$(rc_of $MC "$ROOT/m5.txt" "$ROOT/trailers.txt" --records "$ROOT/rec12.txt" --quoted "$ROOT/q12.txt")"
good "a subject" "As c-35c showed at dev-c9." > "$ROOT/m6.txt"; t "12g a label alone is information only (rc 0)" 0 "$(rc_of $MC "$ROOT/m6.txt" "$ROOT/trailers.txt")"
t "12g its INFO line" yes "$(has '^INFO labels \(for information only')"
good "a subject" "See b1/notes for it." > "$ROOT/m7.txt"; t "12h (4) a scratch path fails" 1 "$(rc_of $MC "$ROOT/m7.txt" "$ROOT/trailers.txt")"'''),
# --- section 13: the lock
(r'''t "13d cleanup removes BUILD and SUITE" 0 "$(rc_of bash "$HERE/cleanup-v13.sh")"''',
 r'''( flock "$LG/gate.lock" sleep 3 ) & lk=$!; sleep 1
t "13c2 cleanup refuses while the gate lock is held (a launch waiting at the gate)" 2 "$(rc_of bash "$HERE/cleanup-v13.sh")"
wait "$lk" || true
t "13c3 --plan prints the recovery order" yes "$(bash "$HERE/cleanup-v13.sh" --plan > "$LAST" 2>&1; has '^recovery order')"
t "13d cleanup removes BUILD and SUITE" 0 "$(rc_of bash "$HERE/cleanup-v13.sh")"'''),
# --- section 14: --no-push is hygiene only
(r'''rm -f "$S/sjl155-backup/planted.md"''',
 r'''rm -f "$S/sjl155-backup/planted.md"
t "14d --no-push: hygiene only" 0 "$(rc_of bash "$HERE/backup-v13.sh" "$ROOT/bm2.txt" --no-push)"
t "14d nothing made or pushed" "$tip2" "$(git -C "$ROOT/backup-remote.git" rev-parse refs/heads/claude/busy-lamport-m3yprr-sjl155-backup)"'''),
# --- 6l: a file at another sum
(r'''t "6l mk-admit refuses a list file at another sum, writing nothing" yes "$(python3 -I "$HERE/mk-admit-v13.py" --repo "$R" --commit "$C1" --out "$ROOT/admit-x.tsv" > "$LAST" 2>&1 || true; [ ! -e "$ROOT/admit-x.tsv" ] && echo yes || echo no)"''',
 r'''G -C "$R" checkout -q --detach "$C1"; mkdir -p "$R/docs/evidence/sjl-15-001/cutover/predeclared/a0/list"
echo "not the hashed list" > "$R/docs/evidence/sjl-15-001/cutover/predeclared/a0/list/predeclared.md"; G -C "$R" add -A; G -C "$R" commit -qm "6l"; C6L=$(git -C "$R" rev-parse HEAD)
G -C "$R" checkout -q main
t "6l mk-admit refuses a list file at another sum, writing nothing" yes "$(python3 -I "$HERE/mk-admit-v13.py" --repo "$R" --commit "$C6L" --out "$ROOT/admit-x.tsv" > "$LAST" 2>&1 || true; [ ! -e "$ROOT/admit-x.tsv" ] && echo yes || echo no)"
t "6l the refusal is the sum's" yes "$(has 'list/predeclared.md at [0-9a-f]{40} has sha256 [0-9a-f]{64}, not ')"'''),
# --- section 16, before the syntax section
(r'''echo "== 15. syntax"''',
 r'''echo "== 16. run-step to its end under wrap (fake dotnet, fixture trx)"
python3 -I - "$ROOT/fake/trx" "Broiler.JavaScript.Compiler.Tests.DeclarationDenseSourceTests.ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount" <<'PY'
import os, sys
root, tq = sys.argv[1], sys.argv[2]
ns = "http://microsoft.com/schemas/VisualStudio/TeamTest/2010"
FAILMSG = "Assert.True() Failure: 2000 top-level declarations took 1830 ms against 201 ms for 500 (9.1x for 4x the declarations)"
FAIL2 = "Assert.True() Failure: 2000 top-level declarations took 1790 ms against 201 ms for 500 (8.9x for 4x the declarations)"
def trx(path, results):
    os.makedirs(os.path.dirname(path), exist_ok=True)
    body = "".join('<UnitTestResult testName="%s" outcome="%s" duration="%s"><Output><ErrorInfo><Message>%s</Message></ErrorInfo></Output></UnitTestResult>' % r for r in results)
    open(path, "w").write('<?xml version="1.0"?><TestRun xmlns="%s"><Results>%s</Results><ResultSummary><Counters total="%d"/></ResultSummary></TestRun>' % (ns, body, len(results)))
def scenario(name, timing, rerun=None):
    d = os.path.join(root, name)
    trx(os.path.join(d, "Broiler.JavaScript.Compiler.Tests.trx"), [timing, ("N.C.T1", "Passed", "00:00:01", "")])
    trx(os.path.join(d, "Broiler.JavaScript.Parser.Tests.trx"), [("N.P.T1", "Passed", "00:00:01", "")])
    trx(os.path.join(d, "Broiler.JavaScript.Integration.Tests.trx"), [("N.I.T1", "Passed", "00:00:01", "")])
    if rerun is not None:
        trx(os.path.join(d, "rerun-Broiler.JavaScript.Compiler.Tests.trx"), rerun)
P = (tq, "Passed", "00:00:02.1", "")
F = (tq, "Failed", "00:00:21.5", FAILMSG)
scenario("pass", P)
scenario("ftp", F, [P])
scenario("both", F, [(tq, "Failed", "00:00:20.9", FAIL2)])
scenario("rerun-empty", F, [("N.C.Other", "Passed", "00:00:01", "")])
scenario("ref-fail", F, [P])
PY
export SELFTEST_STOP_AFTER_HEAD_ENV=0
echo 20000 > "$ROOT/fake/df-home"; echo 1000 > "$ROOT/fake/df-shm"; echo 0 > "$ROOT/fake/build-fails"
bash "$HERE/cleanup-v13.sh" > /dev/null
WR() { local lab=$1 st=$2 c=$3 o=$4; rc_of bash "$HERE/wrap-v13.sh" "$lab" "$o" bash "$HERE/run-step-v13.sh" "$lab" "$st" "$c" "$o"; }
idfile() { mkdir -p "$S/b1/$1"; printf '%s\t%s\n' "$2" "$3" > "$S/b1/$1/commit-id.txt"; { echo "# batch $(utcnow) selftest $1"; sha256sum "$S/b1/$1/commit-id.txt"; } >> "$CONT"; }
echo pass > "$ROOT/fake/scenario"
t "16a the reference's step c to its end (rc 0)" 0 "$(WR ref-c c "$C1" "$S/ref/c")"
t "16a its hashes.txt checks after wrap" 0 "$(cd "$S/ref/c" && rc_of sha256sum -c --quiet hashes.txt)"
t "16a hashes.txt covers disk.log, watchdog.txt and the exit file" 3 "$(grep -cE '  \./logs/(disk\.log|watchdog\.txt|ref-c\.exit\.txt)$' "$S/ref/c/hashes.txt")"
bash "$HERE/cleanup-v13.sh" > /dev/null
idfile x1 1 "$CAND"; echo ftp > "$ROOT/fake/scenario"
t "16b commit 1 (90a): timing fail, rerun passes: the stage continues (rc 0)" 0 "$(A3_PREV=ref WR x1-c c "$CAND" "$S/b1/x1/c")"
t "16b STEPC.txt hands c -> c-35c to the label map" yes "$(has '^fail-then-pass-90a c -> c-35c$' "$S/b1/x1/c/STEPC.txt")"
t "16b the STEPC line with the first taking's ratio and times" yes "$(has '^STEPC fail-then-pass first=9.1 \(1830/201\) rerun=passed \(00:00:02.1\)$' "$S/b1/x1/c/check-step.txt")"
t "16b c-35c/rows.tsv is the whole population (the rerun overlaid)" 4 "$(grep -c . "$S/b1/x1/c-35c/rows.tsv")"
t "16b c-35c/rerun-rows.tsv is the rerun alone" 1 "$(grep -c . "$S/b1/x1/c-35c/rerun-rows.tsv")"
t "16b c-35c checks at its hashes" 0 "$(cd "$S/b1/x1/c-35c" && rc_of sha256sum -c --quiet hashes.txt)"
bash "$HERE/cleanup-v13.sh" > /dev/null
printf 'a\ta\nb\tb\nc\tc-35c\n' > "$S/b1/x1/label-map.txt"; sha256sum "$S/b1/x1/label-map.txt" > "$S/b1/x1/label-map.sha256"
{ echo "# batch $(utcnow) selftest x1 label map"; sha256sum "$S/b1/x1/label-map.txt"; } >> "$CONT"
X2=$(git -C "$WT" commit-tree "$CAND^{tree}" -p "$CAND" -m "x2"); idfile x2 1a "$X2"; echo pass > "$ROOT/fake/scenario"
t "16c the next commit's step c against c-35c (the overlaid population) is rc 0" 0 "$(A3_PREV=b1/x1 WR x2-c c "$X2" "$S/b1/x2/c")"
t "16c no previous-commit row read as absent" no "$(has 'prev=<absent>' "$S/b1/x2/c/check-step.txt")"
t "16c2 an A3_PREV_LABEL other than the label map's is refused (2)" 2 "$(A3_PREV=b1/x1 A3_PREV_LABEL=c rc_of bash "$HERE/run-step-v13.sh" x2b-c c "$X2" "$S/b1/x2b/c")"
bash "$HERE/cleanup-v13.sh" > /dev/null
X3=$(git -C "$WT" commit-tree "$CAND^{tree}" -p "$C1" -m "x3"); idfile x3 3c "$X3"; echo ftp > "$ROOT/fake/scenario"
t "16d fail then pass outside 90a's scope (commit 3c) stops (10)" 10 "$(A3_PREV=ref WR x3-c c "$X3" "$S/b1/x3/c")"
t "16d its STEPC line" yes "$(has "^STEPC fail-then-pass .* outside 90a's scope \(commit 3c\)" "$S/b1/x3/c/check-step.txt")"
bash "$HERE/cleanup-v13.sh" > /dev/null
X4=$(git -C "$WT" commit-tree "$CAND^{tree}" -p "$C1" -m "x4"); idfile x4 1 "$X4"; echo both > "$ROOT/fake/scenario"
t "16e both takings fail stops (10)" 10 "$(A3_PREV=ref WR x4-c c "$X4" "$S/b1/x4/c")"
t "16e its STEPC line with both ratios" yes "$(has '^STEPC both-failed first=9.1 \(1830/201\) rerun=8.9 \(1790/201\)' "$S/b1/x4/c/check-step.txt")"
bash "$HERE/cleanup-v13.sh" > /dev/null
X5=$(git -C "$WT" commit-tree "$CAND^{tree}" -p "$C1" -m "x5"); idfile x5 1 "$X5"; echo rerun-empty > "$ROOT/fake/scenario"
t "16f a rerun that does not answer the timing test is a run failure (6), not a pass" 6 "$(A3_PREV=ref WR x5-c c "$X5" "$S/b1/x5/c")"
t "16f its STEPC line" yes "$(has '^STEPC rerun-incomplete' "$S/b1/x5/c/check-step.txt")"
bash "$HERE/cleanup-v13.sh" > /dev/null
t "16g B1_COMMIT_ID other than the folder's commit-id.txt is refused (2)" 2 "$(A3_PREV=ref B1_COMMIT_ID=3a rc_of bash "$HERE/run-step-v13.sh" x5b-c c "$X5" "$S/b1/x5/c2")"
echo ref-fail > "$ROOT/fake/scenario"
t "16h a test failing at the reference stops RB-4 after its 35c rerun (10)" 10 "$(WR refx-c c "$C1" "$ROOT/refx/c")"
t "16h the REFERENCE-35C line" yes "$(has '^REFERENCE-35C c: ' "$ROOT/refx/c/check-step.txt")"
bash "$HERE/cleanup-v13.sh" > /dev/null
echo pass > "$ROOT/fake/scenario"; echo 1 > "$ROOT/fake/build-fails"
t "16i a build that passes only at its 35c second build is a stop (6)" 6 "$(WR refb-c c "$C1" "$ROOT/refb/c")"
t "16i the BUILD-35C line" yes "$(has '^BUILD-35C ' "$ROOT/refb/c/check-step.txt")"
bash "$HERE/cleanup-v13.sh" > /dev/null
t "16j step d without B1_PROBES is refused (91)" 91 "$(rc_of bash "$HERE/run-step-v13.sh" refd-d d "$C1" "$ROOT/refd/d")"
bash "$HERE/cleanup-v13.sh" > /dev/null
echo "$(date -u -d '-10 min' +%Y-%m-%dT%H:%M:%SZ) lock ref-a HELD" >> "$LG/gate.log"
mkdir -p "$ROOT/b1p"; echo "// probes" > "$ROOT/b1p/probes-b1.js"; printf 'id\texpected\nb01\t1\n' > "$ROOT/b1p/expected.tsv"
( cd "$ROOT/b1p" && sha256sum probes-b1.js expected.tsv > MANIFEST.sha256 )
{ echo "# batch $(utcnow) selftest b1 probes"; sha256sum "$ROOT/b1p/MANIFEST.sha256"; } >> "$CONT"; bash "$L" cont-record
t "16k B1_PROBES listed after RB-4's first HELD is refused (91, 89a)" 91 "$(B1_PROBES=$ROOT/b1p rc_of bash "$HERE/run-step-v13.sh" refd-d d "$C1" "$ROOT/refd2/d")"
bash "$HERE/cleanup-v13.sh" > /dev/null
echo "$(date -u -d '-11 min' +%Y-%m-%dT%H:%M:%SZ) $(sha256sum "$CONT" | cut -d' ' -f1) $(stat -c %s "$CONT") 0" >> "$LG/cont-recorded.txt"
t "16l B1_PROBES with no CheckDynamicFunction probe is refused (91, 12-04b item 4)" 91 "$(B1_PROBES=$ROOT/b1p rc_of bash "$HERE/run-step-v13.sh" refd-d d "$C1" "$ROOT/refd3/d")"
t "16l the refusal names it" yes "$(has 'CheckDynamicFunction' "$ROOT/refd3/d/logs/run-step.log")"
bash "$HERE/cleanup-v13.sh" > /dev/null
unset SELFTEST_STOP_AFTER_HEAD_ENV

echo "== 15. syntax"'''),
# --- the end: the real list again
(r'''echo "# selftest-v13.sh: $PASSN passed, $FAILN failed, at $(date -u +%FT%TZ)"''',
 r'''if list_check && [ "$(sha256sum "$REAL_LIST" | cut -d' ' -f1)" = "$REAL_B1" ]; then echo "SELFTEST-LIST end $REAL_LIST $REAL_B1 $(grep -c . "$REAL_LIST") OK"
else echo "SELFTEST-LIST end $REAL_LIST FAIL (the list or a listed file changed during the self-test)"; FAILN=$((FAILN + 1)); fi
echo "# selftest-v13.sh: $PASSN passed, $FAILN failed, at $(date -u +%FT%TZ)"'''),
]
