# v13 fix 15 harness 2 (2026-12-18): as harness.sh, from selftest-v13.sh 63ebbd19 (the same line ranges; 2l1-2l4 renamed
# 2m1-2m4), its bash wrapper skipping its own V13CHECK pair when B1_LIST_SHA256 is empty (1b2 tests lib v13c with it
# unset; the pair could only fail there, harness.sh old run). Setup L1-L404 (HERE L137 given), sections 1 and 2
# (L405-L539), 6, 7, 8, 10, 9 (L635-L1288), 16 head through 16a5 and the next cleanup line (L1432-L1495), 26-28
# (L2405-L3114), 19r, 19s, 19t (L3235-L3316); a footer printing the totals on fd 3. python3 always with -B.
python3() { command python3 -B "$@"; }
bash() { case "${1:-}" in "$HERE"/*.sh) if [ -n "${B1_LIST_SHA256:-}" ]; then command bash "$HERE/lib-v13.sh" v13c "$HERE/lib-v13.sh" && command bash "$HERE/lib-v13.sh" v13c "$HERE/lib-v13.sh" && command bash "$HERE/lib-v13.sh" v13c "$1" || return 91; fi ;; esac; command bash "$@"; }
#!/usr/bin/env bash
# selftest-v13.sh [--read-merged-lists]   (RB-3; spec-v13.md section 7, items 1-28; answer 87a)
# Exercises every v13 script on synthetic inputs and a throwaway git repository it creates under
# $V13/selftest/run-<UTC>-<pid>/, with its own lock, gate.log, v13 list, cont list and fake df, loadavg and process
# sources (V13_SELFTEST=1: config-v13.sh rebases every path under that folder). It never writes to the real $REPO (19r,
# and 6m with --read-merged-lists, read its objects only) and never touches the real $WT,
# $VM, $LOGS, running-stages.txt, $BUILD, $SUITE or the real lock, runs no dotnet, no build, no run_test262.py, and
# uses no network. Every check states its expected result; the transcript is <run>/selftest-v13.out, copied to
# $V13/selftest/selftest-v13.out at the end. rc 0 only if every check passes.
# Before anything: it refuses (rc 2) while a real gated run may be on: the real gated.txt not "none", the real
# gate.lock held (flock -n, released at once), or a real live() hit. It needs B1_LIST_SHA256 = the sha256 of the real
# $V13/scripts-sha256-v13.txt, whose entries must check and name exactly the files of scripts/: the transcript's
# SELFTEST-LIST lines (start and end) tie its pass to that list (87a). Section 16 runs run-step-v13.sh to its end under
# wrap-v13.sh with a fake dotnet (fixture trx files), so the hashing after wrap, step c's timing rule (90a, the
# overlaid c-35c, the next commit against it), the reference's 35c and the build's 35c are taken end to end; section
# 18 takes steps a, b and e to their end the same way (the fake dotnet emulates the parse-corpus tool and the codes
# aid; the fixture repository carries fake classify_c.py, compare_parse_corpus.py and run_test262.py) and runs
# check-ref-v13.py facts on fixtures. Section 19 takes merge-v13.sh (answer 97a) in the throwaway repository: its
# refusals, a merge to its end with the backup after, the 12-08 rule (freeze_at) and docs-only commits before a step.
# RB-1b fixer: 6u (the B-1 probes read at the reference, recorded), 6v (reading (o)'s warning stop, 92a), 16s-16x
# (RB-4's inputs checked by prestart before the lock; B1_SNIPPETS and the step-c list listed too late; a new build warning
# stops a commit's step; a commit id recorded as not made), 19o (91) and 19p-19q (docs-only hops: a step input, an id).
# v13 fixer after RB-3's smoke: the fake dotnet records the environment of its last call of each kind; 2h-2j check that
# run-v13.sh's stop-servers runs in lib-v13.sh's dotnet_env (not the caller's environment), 16a2-16a3 that run-step's
# build, stop-servers and the machine record's sdk line share it.
# v13 fix 2: the fake dotnet records an allowlist of names and values only (never the whole environment); a planted
# FAKE_TEST_TOKEN with a fake value is set for the whole run: 2k, 16a4 and 18n check that dotnet_env's 'env -i'
# allowlist keeps it (and every name outside the allowlist) from stop-servers, the build, the tests and step e's runner,
# with TMP and TEMP equal to TMPDIR; 20a that no recorded call saw it; 20b that no file of the run folder holds its value.
# v13 fix 3: every python3 call of the stage scripts runs in lib-v13.sh clean_env ('env -i', HOME, USER, LOGNAME, SHELL,
# PATH=/usr/local/bin:/usr/bin:/bin, TZ=UTC, TMPDIR/TMP/TEMP the label's folder): 2l takes clean_env by hand (a python
# recorder that writes only allowlisted values, whether FAKE_TEST_TOKEN is set and a count of other names), with a
# control call outside it; the fixture's fake compare_parse_corpus.py and classify_c.py add one line per call to
# fake/planted.log (whether FAKE_TEST_TOKEN is set, its name only), and 18o checks that steps a and b ran them without
# it, with a by-hand control call of each outside clean_env that sees it; 21 reads the stage scripts and finds no python3
# call outside clean_env, pyclean or dotnet_env but procs-v13.py measure (with a control copy holding a bare call).
# v13 fix 4 (RB-4's ref-b rc 5 and ref-c's 45 REFSTOP lines), section 22, from the real failing inputs copied as fixtures:
# the fake dotnet's build emulates MSBuild's import of the first Directory.Build.props above a project as far as NU1015
# needs it (a version-less PackageReference there, central versions off in the project); 22a-22e take step b with the
# real codes-aid.csproj and the real Directory.Build.props lines in the archived tree (a control build of the aid inside
# the tree gives ref-b's NU1015; run-step builds it outside, and refuses a parent folder holding such a file); 22f-22m
# take ref-c's copied trx results (theory cases sharing one cut name, keys with a backslash): every result passed reads as
# a pass, outcome lists compare as multisets, keys compare escaped, and a 35c overlay adds no twin key.
# v13 fix 5 (answer 105a), section 23: check-step's per-probe reading at a commit's step d from the dated list (a listed
# probe in a reference range read against the reference folder's answer: equal an INFO, a move a STOP; outside it 99a's
# manifest rule; the reference run records as before; a commit id outside the order, a missing --commit-id or a malformed
# list refused), b1ref-check on the fixture and on the real dated list, and prestart and run-step refusing a commit's
# launch and step d while the list is missing, unlisted, unrecorded by the first launch of a commit, or malformed.
# v13 fix 6, section 24: devcheck-v13.py reading answer 105a's list as check-step does at step d (a listed probe in a
# reference range EQUAL to the reference step d's answer counts in place of a MATCH, a move or no answer NOT CLEAN; outside
# it 99a's manifest rule; its refusals; its two list functions check-step's text for text), check-ref-v13.py facts'
# REF105A check of the retaken reference's two answers against the recorded file (equal OK, a difference REF105A-DIFF and
# rc 10, a malformed file refused) and its refusal of any --ref/--verify but the real $S/ref, $S/ref-verify or a self-test
# folder, and the real recorded file and corrected dated text read against each other and the superseded text.
# v13 fix 7 (answer 111a), section 25: RB-5a-1r's 32 real step-d vector rows (copied, held to their sums) read under the
# pre-fix vector pattern (exactly the 32 real STOP lines) and under the real admit-v13.tsv (32 NOTEs); a plain match|*
# control under a plain-form fixture row (a NOTE, as before); rows the new pattern does not match still STOP.
# v13 fix 8 (answer 125a), section 26: RB-6c's 29 real step-d snippet rows (copied, held to their sums) read under the
# list without 125a's rows (exactly the 58 real STOP lines) and under the real admit-v13.tsv (58 NOTEs with the allow file);
# another output at one of the 29 and a move outside them still STOP; the rows read no commit id; mk-admit's dated_125a().
# v13 fix 9 (answer 129a), section 27: RB-10's 4 real step-d snippet rows (copied, held to their sums) read under the list
# without 129a's rows (exactly the 8 real STOP lines) and under the real admit-v13.tsv (8 NOTEs with the allow file); 3b-17
# at another output and a move outside the 4 and 125a's 29 still STOP; mk-admit's dated_129a(). Section 26 reads 125a's rows by source.
# v13 fix 10 (answer 130a), 19r: docs_hops on the real commits (R3 f711a2b0 over 3b 541ebb42, R2 52425115 over 3a),
# read through a throwaway bare store in the run folder whose alternates file names the real $REPO's object store (read
# only; nothing is written there or to the worktree): 3c over R3 passes with one hop; 3c over two docs-only commits, over
# one that changes a step input or over a merge is refused; 3d is refused; 3b keeps its hops. The deferred v13 nits: 6m
# compares the written list with the real one; 26b ties the pre-fix list to 95a4e21b; 26c names the 6 away keys; 26h runs
# with -B; 26i a reference-side miss; 27a's allow-check rc; 27f's one changed output; 27g's refusal returns nothing; 27h
# the 4 with no allow file; 27i mk-admit's refusal of a key in both dated texts.
# Close of v13 fix 10: 19r reads the real $REPO's object store in every run (read only, through the alternates file; its
# path written out as 6m's is); if R3, 3b, R2 or 3a cannot be read there, 19r1-19r8 each record a FAIL and the script runs
# on; 19r2 also checks the refusal's 130a suffix; 19r8: 3c over one commit that changes a path outside docs/ is refused.
# v13 fix 11 (answer 136a), 9g-9p: commit-candidate's step loop on folders holding a step-c stop outside 90a (c/STEPC.txt
# 'stop', the run's exit rc 10, c-35c passed): commit 3c with its owner record stepc-owner.txt, filed and listed, takes
# c -> c-35c (refused only at HEAD, so nothing moves); the record missing, not listed, naming other figures or listed after
# step d's first launch, both takings failed, another stop key and commit 3d are each refused by their own branch of
# lib-v13.sh stepc_owner; 3b's 90a fail-then-pass needs no record, as before; run-step reads no STEPC.txt; 9q-9s: on the
# owner route steps a-c may name the list fix 11 superseded (STEPC_OWNER_PRIOR_LIST until fix 13; since fix 13
# STEPC_OWNER_PRIOR_LIST_OF[3c]), no other list, and 3b's 90a route
# may not.
# Close of v13 fix 11: 9t-9x, 9p2, 9p3: every reachable stepc_owner branch has its case (2, 3 and 9 by direct calls); a
# record naming another commit, a stop whose only key is another test, an exit rc 10 at check-step.rc 0, 3d under the
# superseded list; under STEPS_ALL a b c d, step d's first launch found by out= in any spelling or by d's label, a step d
# with no start line refused, d never under the superseded list; run-step's STEPC.txt mentions are its writes only, and
# launch, prestart, wrap and run-v13 name none.
# v13 fix 12 (answers 140a and 141a), section 28: commit 3e's six step-d snippet rows (s12-function-kinds and 3a-38 under
# 140a; 3a-10, 3a-21, 3a-41 and s12-offset-key under 141a) from node's outputs and the real rows of $REF/d and b1/c3d-g/d:
# under the list without them the 6 stop on both sides, under the real admit-v13.tsv with an allow file (commit 3e) 13
# NOTEs, with no allow file (as commit 3d ran) 7 STOPs; one at another output still stops; mk-admit's dated_140a(); answer
# 140a's B-1 reference list (lib-v13.sh B1REF_EXT_*, pinned): b1ref-list-for gives it from 3e and config's B1REF_LIST
# before; check-step reads ff2-arrow-destructured against its manifest at 3e and later and against the reference at 3d
# and before; lib's b1ref_ext_check and run-step's 3e step d refuse an id outside the order or before 3e, a missing,
# edited, unlisted or malformed list and one not recorded by the first launch of a commit after B1REF_EXT_BASE, each by
# its own branch, and pass once they hold; a 3d step d reads config's list alone. 26b, 26c, 27c and 27g read 125a's and
# 129a's rows by their sources (the admission table's last lines are now fix 12's).
# v13 fix 13 (2026-12-16, answer 147a, ruling (lxxxviii)), 9y0-9y14: lib-v13.sh's per-commit owner table (3c 136a, 3e
# 147a): 3e's timing-only fail-then-pass with its listed 147a record takes c -> c-35c, and with a-c under its prior list
# ce7bddb5 and d under the current list passes a-d; no record, an unlisted record, other figures, a record naming 136a,
# both takings failed and another stop key are each refused by their own branch; 3d, 3f and 3g with a valid-looking 147a
# record are refused by the id branch; the carry is per commit (3e under 3c's prior list or another list, 3c under 3e's,
# refused at a); 147a's pin; 3c with 147a's record by the answer branch. 9g-9x unchanged but 9t6's override, which now
# names the table's map STEPC_OWNER_TEXT_SHA256_OF[3c]. 28o3 and 28o4 (fix 12 close R-5): the 140a list's proof passes
# by a later launch of a commit after the base, and a launch of a commit not descending from it does not count.
# Close of v13 fix 13 (review S-2, M-3, S-3): 9y15 stepc-owner-expect for an id outside the table (3d) gives rc 2 and
# one line naming the table, nothing else; 9y16 3e's record listed after step d's start line is refused by the listing
# branch (9x3's form for 3e); 9y17 3e's record naming another commit is refused by the figures branch (9u's form for 3e).
# v13 fix 14 (2026-12-17, answers 160a-162a, ruling (civ)): 19s (160a): commit 4 over R4 4234139b to 3g 0d446088 (real
# objects through 19r's store) passes with one hop; 4 over two docs-only commits, over a merge, over a commit changing a
# step input or a path outside docs/ is refused; 5 is refused with a text naming 4's allowance and 3c's last; 3c's merge
# text still names 130a. 28p (161a): lib's B-1 order (config's 12 ids, then 4 to 11; b1ref-order prints it; config's
# constant unchanged); b1ref-list-for over it; 12 refused naming it; b1ref_ext_check 4 and 11 by 3e's route; check-step
# under it reads 140a's '*' rows at 4 and 11 and 105a's '1 * reference' row at 11; run-step's commit-4 step d passes both
# lists' checks. 28q (162a, M-1): b1ref_ext_first refuses an unresolvable base and an unresolvable start line before the
# first launch after the base, each by its own reason, where it skipped them; a resolvable log reads as before.
# v13 fix 15 (2026-12-18, answers 165a, 169a and 170a, ruling (cvii)): 19s (165a moves 160a's hop to 4a): 4a over R4 to
# 3g passes with one hop; 4a over two docs-only commits, a merge, a step input or a path outside docs/ is refused; 4 over
# R4 is now refused, the text naming 169a's and 4a's allowances with 3c's last. 19t (169a): 5 over one docs-only commit
# passes; over two, a merge, a step input or a path outside docs/ refused; 11 passes; 12 refused; 4b over R4 refused, 4b
# on its previous gated commit needs no hop. 9y0, 9y9 and 9y15 read the table's ids 3c 3e 4a 4b 4c 4d. 9z (170a): rows
# 4a-4d; 4a and 4b-4d by a listed 170a record (c -> c-35c); 4a's refusals each by its own branch (no record, unlisted,
# other figures, 147a's answer, both takings failed, another stop key); 4 and 5 with a valid-looking 170a record refused
# by the id branch; 4a's a-c under another list refused at a (prior list '-': no carry). 28p (165a): lib's order is
# config's 12 ids then 4a 4b 4c 4d and 5 to 11; 4a in place of 4 in 28p4, 28p6, 28p7 and 28q1. 28r (165a): 4 and an id
# outside the order (4e) refused by b1ref-list-for, 4 by b1ref_ext_check and by run-step's step d; 4a-4d on 3e's route.
# 2m and 16a5 (ruling (cvii)(4); design-4 7.3): a caller's BROILER_JS_SHARED_JOIN reaches no dotnet call (dotnet_env's
# 'env -i' allowlist) and no python3 call (clean_env), by hand or through run-step's build and dotnet test; only a
# command naming it in its own NAME=VALUE list (a listed diag command file) passes it.
# Section 17 checks the output confinement; section 14 the backup's hygiene on real
# inputs (the exact trailers, copied at run time from the session's $S/b1/notes/trailers.txt, and a real-shaped scratch
# path). No dotnet, no network: the dotnet smoke is not part of this script (spec 7.1, a gated item of RB-3). An
# EXIT/INT/TERM trap removes section 14's copies of the exact trailers and section 17's probe path (a sibling of
# $V13/selftest, written only if a confinement refusal fails) on any exit, a kill or a timeout included.
#   --read-merged-lists  also runs mk-admit-v13.py against the real Broiler.JS object store, read-only (git show), and
#                        writes the admission table under the run folder (not part of section 7; off by default)
set -euo pipefail
HERE=/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/scripts
V13DIR=$(dirname "$HERE")
READ_LISTS=0
for a in "$@"; do case "$a" in --read-merged-lists) READ_LISTS=1 ;; *) echo "unknown option $a" >&2; exit 2 ;; esac; done
# no self-test beside a real gated run (its fake processes and launch-shaped argv would be seen by a real gate)
REAL_LOGS=$(dirname "$V13DIR")/b1/logs-v13
REAL_TRAILERS=$(dirname "$V13DIR")/b1/notes/trailers.txt   # the session's; copied (never printed) for section 14e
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
list_check || { echo "selftest: refused, $REAL_LIST does not check or does not name exactly the files of $HERE" >&2; exit 2; }
ROOT=$V13DIR/selftest/run-$(date -u +%Y%m%dT%H%M%SZ)-$$
mkdir -p "$ROOT"
ROOT=$(cd "$ROOT" && pwd -P)
exec 3>&1 > "$ROOT/selftest-v13.out" 2>&1
export GIT_AUTHOR_NAME=selftest GIT_AUTHOR_EMAIL=<redacted-1> GIT_COMMITTER_NAME=selftest GIT_COMMITTER_EMAIL=<redacted-1>
export GIT_CONFIG_NOSYSTEM=1
echo "# selftest-v13.sh at $(date -u +%FT%TZ), root $ROOT, scripts $HERE"
echo "SELFTEST-LIST start $REAL_LIST $REAL_B1 $(grep -c . "$REAL_LIST") OK"

PASSN=0; FAILN=0
t() { if [ "$2" = "$3" ]; then echo "PASS $1 (expected $2)"; PASSN=$((PASSN + 1)); else echo "FAIL $1 (expected $2, got $3)"; FAILN=$((FAILN + 1)); fi; }
LAST=$ROOT/last.out
rc_of() { local r=0; "$@" > "$LAST" 2>&1 || r=$?; echo "$r"; }
has() { if grep -qE -- "$1" "${2:-$LAST}"; then echo yes; else echo no; fi; }
utcnow() { date -u +%Y-%m-%dT%H:%M:%SZ; }
G() { git -c user.name=selftest -c user.email=<redacted-1> -c init.defaultBranch=main "$@"; }

# ---- the fakes --------------------------------------------------------------------------------------------------------
mkdir -p "$ROOT/fake" "$ROOT/fakeproc" "$ROOT/shm" "$ROOT/fixtures"
cat > "$ROOT/fake/df" <<'EOF'
#!/usr/bin/env bash
p=${*: -1}; d=$(dirname "$0")
case "$p" in */shm|*/shm/*) f=$d/df-shm ;; *) f=$d/df-home ;; esac
echo "Filesystem 1M-blocks Used Available Use% Mounted on"
echo "fake 100000 0 $(cat "$f") 0% $p"
EOF
cat > "$ROOT/fake/dotnet" <<'EOF'
#!/usr/bin/env bash
# the self-test's dotnet: build passes (or fails the next <n> times, fake/build-fails), test copies a fixture trx; the
# parse-corpus tool copies a fixture report (fake/corpus/<fake/corpus-scenario>/), the codes aid writes empty codes
d=$(dirname "$0"); echo "fake dotnet $*" >> "$d/dotnet.log"
# the environment of the last call of each kind (2h-2k, 16a2-16a4: the dotnet environment, spec 1.2 item 4, 4.2), an
# allowlist only, never the whole environment (v13 fix 2): the values of DOTNET_*, MSBUILD*, UseSharedCompilation,
# TMPDIR, TMP, TEMP, NUGET_* and TZ; PATH's first element; the names alone of LANG, LANGUAGE, LC_*, BROILER_* and
# FAKE_TEST_*; the number of other names outside dotnet_env's allowlist (no name, no value). planted.log: one line per
# call, its kind and whether FAKE_TEST_TOKEN is set (its name only). --control: a call outside dotnet_env (2k).
case "${1:-}" in build-server) en=build-server ;; build) en=build ;; test) en=test ;; --version) en=version ;; --control) en=control ;; *) en=other ;; esac
o=0
{ for v in $(compgen -e | LC_ALL=C sort); do
    case $v in
      DOTNET_*|MSBUILD*|UseSharedCompilation|TMPDIR|TMP|TEMP|NUGET_*|TZ) printf '%s=%s\n' "$v" "${!v}" ;;
      LANG|LANGUAGE|LC_*|BROILER_*|FAKE_TEST_*) printf 'name %s\n' "$v" ;;
      PATH|PWD|SHLVL|OLDPWD|_|HOME|USER|LOGNAME|SHELL|HTTPS_PROXY|HTTP_PROXY|NO_PROXY|https_proxy|http_proxy|no_proxy) ;;
      SSL_CERT_FILE|SSL_CERT_DIR|NODE_EXTRA_CA_CERTS|REQUESTS_CA_BUNDLE|CURL_CA_BUNDLE) ;;
      *) o=$((o + 1)) ;;
    esac
  done
  printf 'PATH1=%s\n' "${PATH%%:*}"; printf 'others %s\n' "$o"
} > "$d/env-$en.txt"
printf '%s %s\n' "$en" "$([ -n "${FAKE_TEST_TOKEN+x}" ] && echo present || echo absent)" >> "$d/planted.log"
case "${1:-}" in
  --control) exit 0 ;;
  *.dll) dll=$(basename "$1"); shift
         case "$dll" in
           parse-corpus.dll) out=""; dump=0
             while [ $# -gt 0 ]; do case "$1" in --out) out=$2; shift 2 ;; --dump) dump=1; shift ;; *) shift ;; esac; done
             cs=$(cat "$d/corpus-scenario" 2>/dev/null || echo base); f=parse-corpus-c.tsv.gz; [ "$dump" = 0 ] || f=parse-corpus-d1.tsv.gz
             [ -f "$d/corpus/$cs/$f" ] && [ -n "$out" ] || { echo "fake: no fixture $d/corpus/$cs/$f or no --out"; exit 2; }
             cp "$d/corpus/$cs/$f" "$out"; exit 0 ;;
           codes-aid.dll) [ $# -eq 6 ] || { echo "fake codes-aid: 6 arguments expected"; exit 2; }
             printf 'id\tvariant\tcode\n' > "$5"; printf 'id\tvariant\tcode\n' > "$6"; exit 0 ;;
         esac ;;
  --version) echo 10.0.100-selftest; exit 0 ;;
  build-server) exit 0 ;;
  build) n=$(cat "$d/build-fails" 2>/dev/null || echo 0)
         if [ "$n" -gt 0 ]; then echo $((n - 1)) > "$d/build-fails"; echo "fake: build failed"; exit 1; fi
         # v13 fix 4: MSBuild imports the first Directory.Build.props found from the project's folder up to /; a
         # version-less PackageReference there in a project that turns central versions off is NU1015 at restore
         # (RB-4's ref-b: the codes aid inside the archived tree). Only that much of MSBuild is emulated.
         proj=""; shift
         while [ $# -gt 0 ]; do case "$1" in -c|-o|-f|--artifacts-path|--output|--framework) shift 2 ;; -*) shift ;; *) proj=$1; shift ;; esac; done
         [ -z "$proj" ] || [ ! -d "$proj" ] || proj=$(find "$proj" -maxdepth 1 -name '*.csproj' -print -quit)
         if [ -n "$proj" ] && [ -f "$proj" ] && grep -q '<ManagePackageVersionsCentrally>false</ManagePackageVersionsCentrally>' "$proj"; then
           pd=$(cd "$(dirname "$proj")" && pwd -P); pf=$pd/$(basename "$proj"); dbp=""
           while :; do if [ -f "$pd/Directory.Build.props" ]; then dbp=$pd/Directory.Build.props; break; fi; [ "$pd" != / ] || break; pd=$(dirname "$pd"); done
           nv=""; [ -z "$dbp" ] || nv=$(grep -oE '<PackageReference Include="[^"]+"[^>]*/>' "$dbp" | grep -v 'Version=' | sed -E 's/.*Include="([^"]+)".*/\1/' | head -1)
           if [ -n "$nv" ]; then echo "$pf : error NU1015: The following PackageReference item(s) do not have a version specified: $nv"; echo "fake: Build FAILED"; exit 1; fi
         fi
         [ ! -f "$d/build-warn" ] || cat "$d/build-warn"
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
EOF
chmod +x "$ROOT/fake/df" "$ROOT/fake/dotnet"
echo 20000 > "$ROOT/fake/df-home"; echo 1000 > "$ROOT/fake/df-shm"; echo "0.50 0.50 0.50 1/100 1" > "$ROOT/fake/loadavg"
export V13_SELFTEST=1 V13_SELFTEST_ROOT=$ROOT DF_CMD_OVERRIDE=$ROOT/fake/df LOADAVG_FILE_OVERRIDE=$ROOT/fake/loadavg PROC_ROOT_OVERRIDE=$ROOT/fakeproc
# a planted token-named variable with a fake value, set for the whole run (v13 fix 2): no recorded dotnet or runner call
# may see it (2k, 16a4, 18n, 20a), and no file of the run folder may hold its value (20b). The value is built here at run
# time and never printed.
PLANTED=planted-xyz-$$; export FAKE_TEST_TOKEN=$PLANTED

# ---- the throwaway repositories ---------------------------------------------------------------------------------------
R=$ROOT/repo; mkdir -p "$R"; G init -q "$R"
mkdir -p "$R/docs/evidence" "$R/Broiler.ECMAScript/Broiler.ECMAScript.Frontend" "$R/Broiler.JS/Broiler.JavaScript.Compiler/Sub" "$R/.github/actions/run-test262-shard/terser"
echo "frozen text" > "$R/docs/evidence/frozen.md"
echo "class F {}" > "$R/Broiler.ECMAScript/Broiler.ECMAScript.Frontend/F.cs"
printf '// a compiler file\nclass X {}\n' > "$R/Broiler.JS/Broiler.JavaScript.Compiler/X.cs"
echo "class Y {}" > "$R/Broiler.JS/Broiler.JavaScript.Compiler/Sub/Y.cs"
echo "class Z {}" > "$R/Broiler.JS/Broiler.JavaScript.Compiler/Z.cs"
echo '{"lockfileVersion": 3}' > "$R/.github/actions/run-test262-shard/terser/package-lock.json"
mkdir -p "$R/conformance/parse"; printf '# selftest manifest\nid\tx\tx\tx\tx\tvariants\n' > "$R/conformance/parse/corpus.manifest"
# section 18's fakes in the fixture repository: the tools steps a, b and e run from the archived tree (never the real ones)
E15=$R/docs/evidence/sjl-15-001; PC=$E15/tools/part-c
mkdir -p "$R/docs/evidence/sjl-12-001/tools/parse-corpus" "$E15/inputs" "$PC/codes-aid" "$E15/corrections" "$R/Broiler.ECMAScript/docs/frontend" "$R/scripts/compliance"
echo '<Project />' > "$R/docs/evidence/sjl-12-001/tools/parse-corpus/parse-corpus.csproj"; echo '<Project />' > "$PC/codes-aid/codes-aid.csproj"
printf '# selftest closure classes\nBroiler.JavaScript.Compiler.Tests/C.cs\tN.C\n' > "$E15/inputs/closure-suites.txt"
echo "selftest 41c fixture" > "$E15/decision-rule-revised-2026-12-03.md"
for x in corrections class-e class-t; do printf 'id\tx\n' > "$E15/corrections/$x.tsv"; done; printf 'id\tx\n' > "$R/Broiler.ECMAScript/docs/frontend/stages.tsv"
cat > "$PC/classify_c.py" <<'EOF'
import gzip, os, sys
# the self-test's classify_c.py: <records> <manifest> <base c> <after c> <base d1> <after d1> <out> --codes <f> ...
# v13 fix 3: one line per call in <run>/fake/planted.log (the run folder found from this file's place: the first folder
# above it holding fake/dotnet), "classify absent|present": whether FAKE_TEST_TOKEN is set, its name only, nothing else
# of the environment. --control (18o): a by-hand call outside clean_env, "classify-control ...", and nothing more.
root = os.path.dirname(os.path.abspath(__file__))
while not os.path.isfile(os.path.join(root, "fake", "dotnet")) and root != "/":
    root = os.path.dirname(root)
kind = "classify-control" if "--control" in sys.argv[1:] else "classify"
with open(os.path.join(root, "fake", "planted.log"), "a") as f:
    f.write("%s %s\n" % (kind, "present" if "FAKE_TEST_TOKEN" in os.environ else "absent"))
if kind != "classify":
    sys.exit(0)
a = sys.argv[1:]
for p in a[2:6] + [a[a.index("--codes") + 1]]:
    if not os.path.isfile(p):
        sys.exit("fake classify_c: missing " + p)
os.makedirs(a[6], exist_ok=True)
with gzip.open(os.path.join(a[6], "differences.tsv.gz"), "wt", encoding="utf-8") as f:
    f.write("entry\tid\tvariant\tkind\tbase\tafter\tbase-type\tbase-message\tafter-type\tafter-message\tclass\tbasis\n")
open(os.path.join(a[6], "unclassified.tsv"), "w").write("entry\tid\tvariant\tkind\tbase\tafter\treason\n")
print("fake classify_c: no differences")
EOF
cat > "$R/scripts/compliance/compare_parse_corpus.py" <<'EOF'
import os, sys
# the self-test's compare_parse_corpus.py (code of the candidate tree). v13 fix 3: one line per call in
# <run>/fake/planted.log, "compare absent|present" (whether FAKE_TEST_TOKEN is set, its name only); --control (18o): a
# by-hand call outside clean_env, "compare-control ...", and nothing more.
root = os.path.dirname(os.path.abspath(__file__))
while not os.path.isfile(os.path.join(root, "fake", "dotnet")) and root != "/":
    root = os.path.dirname(root)
kind = "compare-control" if "--control" in sys.argv[1:] else "compare"
with open(os.path.join(root, "fake", "planted.log"), "a") as f:
    f.write("%s %s\n" % (kind, "present" if "FAKE_TEST_TOKEN" in os.environ else "absent"))
if kind != "compare":
    sys.exit(0)
a = sys.argv[1:]
open(a[a.index("--output") + 1], "w").write("{\"selftest\": true}\n")
print("fake compare_parse_corpus: a cross-check that decides nothing")
EOF
cat > "$R/scripts/compliance/run_test262.py" <<'EOF'
import json, os, shutil, sys
# the self-test's run_test262.py: copies fake/e/<fake/e-scenario>/test262.json to --output; rc 1 when a result failed.
# The run folder is read from this file's place in the archived tree (<root>/build/<label>/scripts/compliance/), not
# from the environment: dotnet_env passes no V13_SELFTEST_ROOT (v13 fix 2). fake/env-runner.txt (18n): TMPDIR, TMP,
# TEMP, TZ and PATH's last element (node's folder under 'clean --node'); planted.log: FAKE_TEST_TOKEN set or not (name).
a = sys.argv[1:]
root = os.path.abspath(__file__)
for _ in range(5):
    root = os.path.dirname(root)
with open(os.path.join(root, "fake", "env-runner.txt"), "w") as f:
    for v in ("TMPDIR", "TMP", "TEMP", "TZ"):
        f.write("%s=%s\n" % (v, os.environ.get(v, "unset")))
    f.write("PATHLAST=%s\n" % os.environ.get("PATH", "").split(":")[-1])
with open(os.path.join(root, "fake", "planted.log"), "a") as f:
    f.write("runner %s\n" % ("present" if "FAKE_TEST_TOKEN" in os.environ else "absent"))
sc = open(os.path.join(root, "fake", "e-scenario")).read().strip()
src = os.path.join(root, "fake", "e", sc, "test262.json")
shutil.copyfile(src, a[a.index("--output") + 1])
sys.exit(1 if any(r.get("status") == "failed" for r in json.load(open(src))["results"]) else 0)
EOF
MANSUM=$(sha256sum "$R/conformance/parse/corpus.manifest" | cut -d' ' -f1)
G -C "$R" add -A; G -C "$R" commit -q -m "c0"; C0=$(git -C "$R" rev-parse HEAD)
echo "more" >> "$R/Broiler.JS/Broiler.JavaScript.Compiler/Z.cs"; G -C "$R" commit -qam "c1"; C1=$(git -C "$R" rev-parse HEAD)
G -C "$R" branch sjl-15-5 "$C1"
G -C "$R" worktree add -q "$ROOT/wt" sjl-15-5
WT=$ROOT/wt
V=$ROOT/vm; mkdir -p "$V/pins" "$ROOT/t262src/test262-fake/test" "$ROOT/t262src/test262-fake/harness"; G init -q "$V"
echo "assert(true);" > "$ROOT/t262src/test262-fake/test/x.js"; echo "function assert(){}" > "$ROOT/t262src/test262-fake/harness/assert.js"
tar -czf "$V/pins/test262-fake.tar.gz" -C "$ROOT/t262src" test262-fake
G -C "$V" add -A; G -C "$V" commit -q -m vm; VMC=$(git -C "$V" rev-parse HEAD)
TARSUM=$(sha256sum "$V/pins/test262-fake.tar.gz" | cut -d' ' -f1)
LOCKSUM=$(sha256sum "$R/.github/actions/run-test262-shard/terser/package-lock.json" | cut -d' ' -f1)
FROZENBLOB=$(git -C "$R" rev-parse "$C1:docs/evidence/frozen.md")
CLASSUM=$(sha256sum "$PC/classify_c.py" | cut -d' ' -f1); RPASUM=$(sha256sum "$E15/decision-rule-revised-2026-12-03.md" | cut -d' ' -f1)
cat > "$ROOT/selftest-overrides.sh" <<EOF
REF_BASE=$C1
WORK_BASE_RULE=selftest
WORK_BASE=\${SELFTEST_WORK_BASE_ENV-$C1}
SNIPPETS_RULE=\${SELFTEST_SNIPPETS_RULE_ENV:-dev-and-d}
PARTC_COMMIT=\${SELFTEST_PARTC_ENV:-$C1}
CLASSIFY_SHA256=$CLASSUM
REV_PASS_ABSENT_SHA256=$RPASUM
FREEZE_BASE=$C0
FROZEN=("docs/evidence/frozen.md:$FROZENBLOB")
FROZEN_ABSENT_AT_REF=none
MERGE_RULE=\${SELFTEST_MERGE_RULE_ENV:-after-commit-2}
MERGE_MAIN=\${SELFTEST_MERGE_MAIN_ENV:-0000000000000000000000000000000000000000}
MERGE_MAIN_REF=refs/heads/selftest-main
if [ -n "\${SELFTEST_LATE_BLOB_ENV:-}" ]; then FROZEN+=("docs/evidence/late.md:\$SELFTEST_LATE_BLOB_ENV"); FROZEN_ABSENT_AT_REF=docs/evidence/late.md; fi
VM_COMMIT=$VMC
TEST262_TAR_PATH=pins/test262-fake.tar.gz
TEST262_TAR_SHA256=$TARSUM
TEST262_TOP=test262-fake
TERSER_LOCK_SHA256=$LOCKSUM
MANIFEST_SHA256=$MANSUM
GATE_POLL_S=1
GATE_WAIT_LOG_S=0
SAMPLE_S=1
KILL_GRACE_S=2
SELFTEST_STOP_AFTER_HEAD=\${SELFTEST_STOP_AFTER_HEAD_ENV:-1}
STEPS_ALL="\${SELFTEST_STEPS_ALL_ENV:-a b c}"
if [ -n "\${SELFTEST_STEPC_LIST_ENV:-}" ]; then STEPC_ADMIT_LIST=\$SELFTEST_STEPC_LIST_ENV; fi
if [ -n "\${SELFTEST_B1REF_LIST_ENV:-}" ]; then B1REF_LIST=\$SELFTEST_B1REF_LIST_ENV; fi
EOF
S=$ROOT/s; N=$S/b1; LG=$N/logs-v13; mkdir -p "$N/notes" "$N/scripts" "$LG" "$S/ref"
ACT=$N/notes/actions-v13.log
# An interrupted run (a kill or a timeout) leaves none of the files the rules forbid outside a named message file, and
# no confinement probe outside $V13/selftest: section 14f's copies of the exact trailers are removed and the placeholder
# trailers restored, and section 17's probe path and link are removed, on any exit.
OUTSIDE=""
st_cleanup() {
  rm -f "$S/sjl155-backup/records-trailer.md" "$S/sjl155-backup/messages/message-1.txt" "$ROOT/bm-real.txt" "$S/b1/evil17" 2>/dev/null || true
  if [ -f "$ROOT/trailers-placeholder.txt" ]; then mv -f "$ROOT/trailers-placeholder.txt" "$ROOT/trailers.txt" 2>/dev/null || true; fi
  if [ -n "$OUTSIDE" ]; then rm -rf "$OUTSIDE" 2>/dev/null || true; fi
}
trap st_cleanup EXIT
trap 'exit 130' INT
trap 'exit 143' TERM
echo "Trailer-One: placeholder one" > "$ROOT/trailers.txt"; echo "Trailer-Two: placeholder two" >> "$ROOT/trailers.txt"
printf '# selftest admission table (section 16 compares nothing that needs a row)\n' > "$ROOT/admit-v13.tsv"

# ---- the v13 list of this run (every scripts file, and one fixture) and the cont list ---------------------------------
echo "listed fixture" > "$ROOT/fixtures/listed.txt"
( cat "$REAL_LIST"; sha256sum "$ROOT/fixtures/listed.txt" ) > "$ROOT/scripts-sha256-v13.txt"   # the real list's entries
export B1_LIST_SHA256; B1_LIST_SHA256=$(sha256sum "$ROOT/scripts-sha256-v13.txt" | cut -d' ' -f1)
echo a > "$ROOT/fixtures/cont-a.txt"; echo b > "$ROOT/fixtures/cont-b.txt"
CONT=$N/scripts/scripts-sha256-cont.txt
{ echo "# batch $(date -u -d '-2 min' +%Y-%m-%dT%H:%M:%SZ) selftest fixtures"; sha256sum "$ROOT/fixtures/cont-a.txt" "$ROOT/fixtures/cont-b.txt"; } > "$CONT"
L=$HERE/lib-v13.sh

echo "== 1. lists and hashes"
t "1a v13c OK rc" 0 "$(rc_of bash "$L" v13c "$HERE/lib-v13.sh")"
t "1a V13CHECK OK line well-formed" yes "$(has '^V13CHECK [0-9]{4}-[0-9]{2}-[0-9]{2}T[0-9:]{8}Z /[^ ]+ [0-9a-f]{64} /[^ ]+ [0-9a-f]{64} OK$' <(tail -1 "$ACT"))"
echo "changed" > "$ROOT/fixtures/listed.txt"
t "1b v13c FAIL rc" 1 "$(rc_of bash "$L" v13c "$ROOT/fixtures/listed.txt")"
t "1b V13CHECK FAIL line well-formed" yes "$(has '^V13CHECK [0-9TZ:-]+ /[^ ]+ [0-9a-f]{64} /[^ ]+ [0-9a-f]{64} FAIL [0-9a-f]{64} sum-differs$' <(tail -1 "$ACT"))"
echo "listed fixture" > "$ROOT/fixtures/listed.txt"
t "1b2 v13c with B1_LIST_SHA256 unset is a FAIL" 1 "$(B1_LIST_SHA256= rc_of bash "$L" v13c "$HERE/lib-v13.sh")"
t "1b2 its line" yes "$(has '^V13CHECK [0-9TZ:-]+ /[^ ]+ [0-9a-f]{64} /[^ ]+ [0-9a-f]{64} FAIL [0-9a-f]{64} B1_LIST_SHA256-unset$' <(tail -1 "$ACT"))"
t "1b3 v13c of an unlisted file" 1 "$(rc_of bash "$L" v13c "$ROOT/fixtures/cont-a.txt")"
t "1b3 its line" yes "$(has ' unlisted /[^ ]+ [0-9a-f]{64} FAIL [0-9a-f]{64} not-in-the-list$' <(tail -1 "$ACT"))"
t "1c hc OK rc" 0 "$(rc_of bash "$L" hc "$ROOT/fixtures/cont-a.txt")"
t "1c HASHCHECK OK line" yes "$(has '^HASHCHECK [0-9TZ:-]+ /[^ ]+ [0-9a-f]{64} listed [0-9TZ:-]+ OK$' <(tail -1 "$ACT"))"
echo "b2" > "$ROOT/fixtures/cont-b.txt"
t "1d hc FAIL rc" 1 "$(rc_of bash "$L" hc "$ROOT/fixtures/cont-b.txt")"
t "1d HASHCHECK FAIL line" yes "$(has '^HASHCHECK .* FAIL' <(tail -1 "$ACT"))"
echo b > "$ROOT/fixtures/cont-b.txt"
t "1e hc REFUSED for a v13-list path rc" 2 "$(rc_of bash "$L" hc "$HERE/run-v13.sh")"
t "1e HASHCHECK-REFUSED line" yes "$(has '^HASHCHECK-REFUSED /.*run-v13.sh \(in the v13 list; use v13c\)$' <(tail -1 "$ACT"))"
t "1e2 hc refuses a relative path" 2 "$(cd "$ROOT" && rc_of bash "$L" hc fixtures/cont-a.txt)"
t "1e3 hc refuses a non-canonical spelling of a v13-list path" 2 "$(rc_of bash "$L" hc "$HERE/../scripts/run-v13.sh")"
bash "$L" cont-record
{ echo "# batch $(utcnow) appended"; echo "c" > "$ROOT/fixtures/cont-c.txt"; sha256sum "$ROOT/fixtures/cont-c.txt"; } >> "$CONT"
t "1f cont list append-only after an append" 0 "$(rc_of bash "$L" cont-check)"
sed -i '1s/selftest fixtures/selftest fixturez/' "$CONT"
t "1f cont list after an edit of an earlier line" 1 "$(rc_of bash "$L" cont-check)"
sed -i '1s/selftest fixturez/selftest fixtures/' "$CONT"
cp "$CONT" "$ROOT/cont.bak"; { echo "# batch $(utcnow) twice"; sha256sum "$ROOT/fixtures/cont-a.txt"; } >> "$CONT"
t "1f2 a path listed twice fails the cont check" 1 "$(rc_of bash "$L" cont-check)"
cp "$ROOT/cont.bak" "$CONT"
t "1i listed-by: cont-a was in the cont list recorded by now" yes "$(bash "$L" listed-by "$ROOT/fixtures/cont-a.txt" "$(utcnow)" > /dev/null && echo yes || echo no)"
t "1i listed-by: not in a list recorded a minute ago" no "$(bash "$L" listed-by "$ROOT/fixtures/cont-a.txt" "$(date -u -d '-1 min' +%Y-%m-%dT%H:%M:%SZ)" > /dev/null && echo yes || echo no)"
t "1g dep refuses a backdated event" 2 "$(rc_of bash "$L" dep "$(date -u -d '-1 min' +%Y-%m-%dT%H:%M:%SZ)" "an unhashed run" "why" "the alternative")"
t "1g dep writes a future event" 0 "$(rc_of bash "$L" dep "$(date -u -d '+1 min' +%Y-%m-%dT%H:%M:%SZ)" "an unhashed run" "why" "the alternative")"
t "1g DEPARTURE line" yes "$(has '^DEPARTURE [0-9TZ:-]+ an unhashed run \| why \| the alternative$' <(tail -1 "$ACT"))"
t "1h pin-check with the matching B1_LIST_SHA256" 0 "$(rc_of bash "$HERE/launch-v13.sh" --pin-check)"
t "1h pin-check with a mismatching B1_LIST_SHA256" 91 "$(B1_LIST_SHA256=0000000000000000000000000000000000000000000000000000000000000000 rc_of bash "$HERE/launch-v13.sh" --pin-check)"

echo "== 2. lock and gate"
GL=$LG/gate.log
echo "0.50 0.50 0.50 1/100 1" > "$ROOT/fake/loadavg"
bash "$HERE/run-v13.sh" L1 -- sleep 3 > /dev/null 2>&1 & p1=$!
sleep 1
bash "$HERE/run-v13.sh" L2 -- true > /dev/null 2>&1 & p2=$!
wait "$p1" "$p2" || true
ss=$(grep -n 'stop-servers' "$GL" | head -1 | cut -d: -f1); w2=$(grep -n 'lock L2 WAIT' "$GL" | cut -d: -f1); h2=$(grep -n 'lock L2 HELD' "$GL" | cut -d: -f1)
t "2a the second run's WAIT before the first's end" yes "$([ "$w2" -lt "$ss" ] && echo yes || echo no)"
t "2a the second run's HELD only after the first's end" yes "$([ "$h2" -gt "$ss" ] && echo yes || echo no)"
echo "1.50 1.00 1.00 1/100 1" > "$ROOT/fake/loadavg"
bash "$HERE/run-v13.sh" L3 -- true > /dev/null 2>&1 & p3=$!
sleep 3.5; echo "0.90 1.00 1.00 1/100 1" > "$ROOT/fake/loadavg"; wait "$p3" || true
nw=$(grep -c 'gate L3 WAIT load1=1.50 procs=none' "$GL" || true)
t "2b gate WAIT at load1 1.50" yes "$([ "$nw" -ge 2 ] && echo yes || echo no)"
t "2b gate PASS with checks = the WAIT polls" yes "$(has "gate L3 PASS load1=0.90 procs=none checks=$nw\$" "$GL")"
held=$(grep 'lock L3 HELD' "$GL" | cut -d' ' -f1); passed=$(grep 'gate L3 PASS' "$GL" | cut -d' ' -f1)
wait3=$(( $(date -u -d "$passed" +%s) - $(date -u -d "$held" +%s) ))
t "2c the wait counted from gate.log alone (HELD to PASS, >= 3 s)" yes "$([ "$wait3" -ge 3 ] && echo yes || echo no)"
echo "0.50 0.50 0.50 1/100 1" > "$ROOT/fake/loadavg"
mkdir -p "$ROOT/fakeproc/4242"; echo "4242 (node) S 1 4242 4242 0 -1" > "$ROOT/fakeproc/4242/stat"; printf 'node\0x.js\0' > "$ROOT/fakeproc/4242/cmdline"
bash "$HERE/run-v13.sh" L4 -- true > /dev/null 2>&1 & p4=$!
sleep 2.5; rm -rf "$ROOT/fakeproc/4242"; wait "$p4" || true
t "2d a heavy process gives procs=node" yes "$(has 'gate L4 WAIT load1=0.50 procs=node$' "$GL")"
t "2e a stop-servers line per run" 4 "$(grep -c 'stop-servers: done, remaining:' "$GL")"
t "2f gated.txt reads none after the runs" yes "$(has '^none ' "$LG/gated.txt")"
t "2g runs.tsv has four rows" 4 "$(grep -c . "$LG/runs.tsv")"
# stop-servers' dotnet in the dotnet environment (lib-v13.sh dotnet_env), never the caller's: a run started with a
# session-shaped environment (RB-3's smoke-1: telemetry on, TMPDIR=/tmp; here a TMPDIR under the run folder)
mkdir -p "$ROOT/session-tmp"; rm -f "$ROOT/fake/env-build-server.txt"
env LANG=C.UTF-8 LANGUAGE=en LC_ALL=C.UTF-8 LC_CTYPE=C.UTF-8 BROILER_SELFTEST_X=1 TZ=Europe/Berlin TMPDIR="$ROOT/session-tmp" \
  NUGET_SCRATCH="$ROOT/session-tmp/ns" DOTNET_CLI_TELEMETRY_OPTOUT=0 DOTNET_NOLOGO=0 DOTNET_SKIP_FIRST_TIME_EXPERIENCE=0 \
  bash "$HERE/run-v13.sh" L5 -- true > /dev/null 2>&1 || true
E5=$ROOT/env-stop-L5.txt; cp "$ROOT/fake/env-build-server.txt" "$E5" 2>/dev/null || : > "$E5"
xl() { if grep -qxF -- "$1" "$2"; then echo yes; else echo no; fi; }
t "2h stop-servers ran the fake dotnet (its environment recorded)" yes "$([ -s "$E5" ] && echo yes || echo no)"
t "2h stop-servers: DOTNET_CLI_TELEMETRY_OPTOUT=1" yes "$(xl DOTNET_CLI_TELEMETRY_OPTOUT=1 "$E5")"
t "2h stop-servers: DOTNET_NOLOGO=1" yes "$(xl DOTNET_NOLOGO=1 "$E5")"
t "2h stop-servers: DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1" yes "$(xl DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 "$E5")"
t "2h stop-servers: TMPDIR is BUILD/.tmp-<label>" yes "$(xl "TMPDIR=$ROOT/build/.tmp-L5" "$E5")"
t "2h stop-servers: NUGET_SCRATCH under it" yes "$(xl "NUGET_SCRATCH=$ROOT/build/.tmp-L5/NuGetScratch" "$E5")"
t "2h stop-servers: TZ=UTC" yes "$(xl TZ=UTC "$E5")"
t "2h stop-servers: no LANG, LANGUAGE, LC_* or BROILER_* variable" no "$(has '^name (LANG|LANGUAGE|LC_[A-Za-z_]+|BROILER_[A-Za-z0-9_]+)$' "$E5")"
t "2h stop-servers: DOTNET_ROOT and the three build-server settings as run-step's" 4 "$(grep -cxF -e "DOTNET_ROOT=$ROOT/fake" -e MSBUILDDISABLENODEREUSE=1 -e DOTNET_CLI_USE_MSBUILD_SERVER=0 -e UseSharedCompilation=false "$E5")"
t "2h stop-servers: PATH led by the dotnet folder" yes "$(xl "PATH1=$ROOT/fake" "$E5")"
t "2i nothing written in the caller's TMPDIR" 0 "$(find "$ROOT/session-tmp" -mindepth 1 | wc -l)"
t "2i the label's dotnet folder and its NuGet scratch made under BUILD" yes "$([ -d "$ROOT/build/.tmp-L5/NuGetScratch" ] && echo yes || echo no)"
t "2i the run's stop-servers line" yes "$(has 'stop-servers: done, remaining:' <(tail -1 "$GL"))"
t "2j dotnet_env refuses a folder outside BUILD (2)" 2 "$(rc_of bash -c '. "$1"; dotnet_env "$2" true' st "$L" "$ROOT/notbuild")"
t "2j dotnet_env refuses a .. part (2)" 2 "$(rc_of bash -c '. "$1"; dotnet_env "$2" true' st "$L" "$ROOT/build/../notbuild2")"
t "2j neither folder made" no "$([ -e "$ROOT/notbuild" ] || [ -e "$ROOT/notbuild2" ] && echo yes || echo no)"
t "2j lib-v13.sh dotnet-env refuses a label with a / (2)" 2 "$(rc_of bash "$L" dotnet-env a/b true)"
# v13 fix 2: dotnet_env starts its command under 'env -i' with an allowlist; the fake dotnet records allowlisted names
# only. The control call (the fake dotnet outside dotnet_env) shows the recorder sees the planted name when it is set.
t "2k stop-servers: TMP and TEMP equal TMPDIR" 2 "$(grep -cxF -e "TMP=$ROOT/build/.tmp-L5" -e "TEMP=$ROOT/build/.tmp-L5" "$E5")"
t "2k stop-servers: the planted token-named variable is absent (its name)" no "$(has '^name FAKE_TEST_TOKEN$' "$E5")"
t "2k stop-servers: no variable outside dotnet_env's allowlist (count)" yes "$(xl 'others 0' "$E5")"
"$ROOT/fake/dotnet" --control > /dev/null 2>&1 || true
t "2k control: outside dotnet_env the recorder sees the planted name" yes "$(has '^name FAKE_TEST_TOKEN$' "$ROOT/fake/env-control.txt")"
t "2k control: outside dotnet_env other names are counted" yes "$(has '^others [1-9][0-9]*$' "$ROOT/fake/env-control.txt")"
t "2k lib-v13.sh dotnet-env (by hand): the planted name absent, TMP and TEMP the label's folder" yes "$(bash "$L" dotnet-env L6 "$ROOT/fake/dotnet" --version > /dev/null 2>&1 && ! grep -qx 'name FAKE_TEST_TOKEN' "$ROOT/fake/env-version.txt" && grep -qxF "TMP=$ROOT/build/.tmp-L6" "$ROOT/fake/env-version.txt" && grep -qxF "TEMP=$ROOT/build/.tmp-L6" "$ROOT/fake/env-version.txt" && grep -qx 'others 0' "$ROOT/fake/env-version.txt" && echo yes || echo no)"
rm -f "$ROOT/fake/env-version.txt"
t "2k dotnet_env --node refuses when NODE_BIN is not on the PATH (2)" 2 "$(rc_of bash -c '. "$1"; NODE_BIN=no-such-node-selftest; dotnet_env "$2" --node true' st "$L" "$ROOT/build/.tmp-L7")"
# 2m (v13 fix 15, 2026-12-18, ruling (cvii)(4); design-4 7.3): the compiler's switch BROILER_JS_SHARED_JOIN, set by a
# caller, reaches no dotnet call (lib-v13.sh dotnet_env's 'env -i' allowlist) and no python3 call (clean_env); a command
# naming it in its own NAME=VALUE list (a listed diag command file's form) passes it; the recorder sees it outside.
rm -f "$ROOT/fake/env-version.txt"
t "2m1 dotnet-env by hand, the caller's BROILER_JS_SHARED_JOIN=check: absent (its name), no other name outside the allowlist" "0 no yes" "$(BROILER_JS_SHARED_JOIN=check rc_of bash "$L" dotnet-env L8 "$ROOT/fake/dotnet" --version) $(has '^name BROILER_JS_SHARED_JOIN$' "$ROOT/fake/env-version.txt") $(has '^others 0$' "$ROOT/fake/env-version.txt")"
t "2m2 control: the fake dotnet outside dotnet_env sees the caller's BROILER_JS_SHARED_JOIN (its name)" "0 yes" "$(BROILER_JS_SHARED_JOIN=check rc_of "$ROOT/fake/dotnet" --control) $(has '^name BROILER_JS_SHARED_JOIN$' "$ROOT/fake/env-control.txt")"
t "2m3 a command naming it in its own NAME=VALUE list passes it (its name)" "0 yes" "$(rc_of bash "$L" dotnet-env L8 BROILER_JS_SHARED_JOIN=check "$ROOT/fake/dotnet" --version) $(has '^name BROILER_JS_SHARED_JOIN$' "$ROOT/fake/env-version.txt")"
t "2m4 clean-env by hand, the caller's BROILER_JS_SHARED_JOIN=check: absent (printenv rc 1, nothing printed)" "1 0" "$(BROILER_JS_SHARED_JOIN=check rc_of bash "$L" clean-env - printenv BROILER_JS_SHARED_JOIN) $(grep -c . "$LAST" || true)"
rm -f "$ROOT/fake/env-version.txt"
# v13 fix 3: clean_env, the cleared environment of every python3 call. The recorder writes the values of TMPDIR, TMP,
# TEMP, TZ and PATH, whether FAKE_TEST_TOKEN is set (its name only) and the number of names outside clean_env's set
# (HOME, USER, LOGNAME, SHELL, PATH, TZ, TMPDIR, TMP, TEMP, and LC_CTYPE, which python3 sets itself in the C locale);
# never another name or value.
PYREC='import os, sys
k = ("HOME", "USER", "LOGNAME", "SHELL", "PATH", "TZ", "TMPDIR", "TMP", "TEMP", "LC_CTYPE")
with open(sys.argv[1], "w") as f:
    for v in ("TMPDIR", "TMP", "TEMP", "TZ", "PATH"):
        f.write("%s=%s\n" % (v, os.environ.get(v, "unset")))
    f.write("token %s\n" % ("present" if "FAKE_TEST_TOKEN" in os.environ else "absent"))
    f.write("others %d\n" % sum(1 for n in os.environ if n not in k))'
EC=$ROOT/fake/env-clean.txt
t "2l lib-v13.sh clean-env (by hand) runs python3 (rc 0)" 0 "$(rc_of bash "$L" clean-env L8 python3 -I -B -c "$PYREC" "$EC")"
t "2l clean_env: the planted token-named variable is absent (its name)" yes "$(xl 'token absent' "$EC")"
t "2l clean_env: no name outside its set (count)" yes "$(xl 'others 0' "$EC")"
t "2l clean_env: TMPDIR, TMP and TEMP the label's folder" 3 "$(grep -cxF -e "TMPDIR=$ROOT/build/.tmp-L8" -e "TMP=$ROOT/build/.tmp-L8" -e "TEMP=$ROOT/build/.tmp-L8" "$EC" || true)"
t "2l clean_env: TZ=UTC, PATH=/usr/local/bin:/usr/bin:/bin" 2 "$(grep -cxF -e TZ=UTC -e PATH=/usr/local/bin:/usr/bin:/bin "$EC" || true)"
t "2l clean-env - : no TMPDIR, TMP or TEMP, the planted name absent" yes "$(bash "$L" clean-env - python3 -I -B -c "$PYREC" "$EC" > /dev/null 2>&1 && grep -qx 'TMPDIR=unset' "$EC" && grep -qx 'TMP=unset' "$EC" && grep -qx 'TEMP=unset' "$EC" && grep -qx 'token absent' "$EC" && grep -qx 'others 0' "$EC" && echo yes || echo no)"
t "2l control: outside clean_env the recorder sees the planted name and other names" yes "$(python3 -I -B -c "$PYREC" "$EC" > /dev/null 2>&1 && grep -qx 'token present' "$EC" && grep -qE '^others [1-9][0-9]*$' "$EC" && echo yes || echo no)"
rm -f "$EC"
t "2l clean_env refuses a folder outside BUILD (2)" 2 "$(rc_of bash -c '. "$1"; clean_env "$2" true' st "$L" "$ROOT/notbuild3")"
t "2l clean_env refuses a .. part (2)" 2 "$(rc_of bash -c '. "$1"; clean_env "$2" true' st "$L" "$ROOT/build/../notbuild4")"
t "2l clean_env refuses no command (2)" 2 "$(rc_of bash -c '. "$1"; clean_env -' st "$L")"
t "2l neither refused folder made" no "$([ -e "$ROOT/notbuild3" ] || [ -e "$ROOT/notbuild4" ] && echo yes || echo no)"

echo "== 6. check-step on synthetic folders"
F6=$ROOT/f6; mkdir -p "$F6"
python3 -I - "$F6" <<'PY'
import gzip, json, os, sys
r = sys.argv[1]
def corpus(path, cols, rows, extra=()):
    lines = ["#% format\tparse-corpus\t1", "#% rows\t" + str(len(rows))] + list(extra) + ["\t".join(cols)] + ["\t".join(x) for x in rows] + ["#% end\t" + str(len(rows))]
    os.makedirs(os.path.dirname(path), exist_ok=True)
    with gzip.open(path, "wt", encoding="utf-8") as f:
        f.write("\n".join(lines) + "\n")
AC = ["id", "variant", "entry", "outcome", "type", "message"]
base = [["J1", "strict", "P", "accepted", "-", "-"], ["J1", "strict", "K", "accepted", "-", "-"],
        ["J2", "sloppy", "K", "refused", "T", "M1"], ["J3", "sloppy", "P", "accepted", "-", "-"]]
def a(name, changes):
    rows = [list(x) for x in base]
    for i, c in changes.items():
        rows[i] = c
    corpus(os.path.join(r, name, "parse-corpus-c.tsv.gz"), AC, rows)
a("ref-a", {}); a("a-eq", {}); a("a-listed", {0: ["J1", "strict", "P", "refused", "X", "m"]})
a("a-unlisted", {3: ["J3", "sloppy", "P", "refused", "X", "m"]}); a("a-krow", {2: ["J2", "sloppy", "K", "accepted", "-", "-"]})
a("prev-a", {3: ["J3", "sloppy", "P", "refused", "X", "m"]}); a("a-cut", {})
with gzip.open(os.path.join(r, "a-cut", "parse-corpus-c.tsv.gz"), "wt") as f:
    f.write("#% rows\t4\nid\tvariant\tentry\toutcome\ttype\tmessage\nJ1\tstrict\tP\taccepted\t-\t-\n")
def trx(path, results):
    ns = "http://microsoft.com/schemas/VisualStudio/TeamTest/2010"
    body = "".join('<UnitTestResult testName="%s" outcome="%s" duration="%s"><Output><ErrorInfo><Message>%s</Message></ErrorInfo></Output></UnitTestResult>' % x for x in results)
    os.makedirs(os.path.dirname(path), exist_ok=True)
    open(path, "w").write('<?xml version="1.0"?><TestRun xmlns="%s"><Results>%s</Results><ResultSummary><Counters total="%d"/></ResultSummary></TestRun>' % (ns, body, len(results)))
DU = ["id", "variant", "slot", "parse", "parser-sha256", "pass", "pass-sha256"]
H = "a" * 64
for name, rows, outcome in (("ref-b", [["J1", "strict", "1", "accepted", H, "prepared", H]], "Passed"),
                            ("b-now", [["J1", "strict", "1", "accepted", H, "absent", "-"]], "Passed"),
                            ("b-fail", [["J1", "strict", "1", "accepted", H, "prepared", H]], "Failed")):
    corpus(os.path.join(r, name, "parse-corpus-d1.tsv.gz"), DU, rows, ["#% for-loop-pass\tfound: x"])
    trx(os.path.join(r, name, "trx", "Broiler.JavaScript.Integration.Tests.trx"), [("N.C.T1", outcome, "00:00:01", "")])
DH = "entry\tid\tvariant\tkind\tbase\tafter\tbase-type\tbase-message\tafter-type\tafter-message\tclass\tbasis\n"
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
    "entry\tid\tvariant\tkind\tbase\tafter\treason\nK\tJ9\tsloppy\toutcome\trefused T\taccepted -\tno class\nK\tJ8\tsloppy\toutcome\trefused T\taccepted -\tno class\n")
def d(name, vec, probe):
    os.makedirs(os.path.join(r, name, "probes-bundle")); os.makedirs(os.path.join(r, name, "probes-b1"))
    open(os.path.join(r, name, "engine-vectors.tsv"), "w").write("# engine: broiler-js\n# vectors: 2\nid\tclass\texpected\trendered\tverdict\nv/1\tnormative\tvalue: 1\tvalue: 1\tmatch\nv/2\tdivergence\terror: SyntaxError\t%s\n" % vec)
    open(os.path.join(r, name, "probes-bundle", "answers.tsv"), "w").write("id\tanswer\nT004-EE0018-top\t%s\nV010-FF4\t\"2,2\"\n" % probe)
    open(os.path.join(r, name, "probes-b1", "answers.tsv"), "w").write("id\tanswer\nb01\t1\n")
    open(os.path.join(r, name, "probes-b1.txt"), "w").write("# folder x\nid\tanswer\texpected\tread\nb01\t1\t%s\t%s\n# MATCH 0\n" % (("1", "MATCH") if name == "ref-d" else ("2", "DIFF")))
d("ref-d", "value: undefined\tclassified-divergence", "THROWS (template) SyntaxError: old text")
d("d-now", "value: 2\tmatch", "THROWS (template) SyntaxError: new text")
def e(name, statuses, broken=False):
    os.makedirs(os.path.join(r, name))
    res = [{"path": p, "variant": v, "status": statuses.get((p, v), "passed")} for p in ("test/a.js", "test/b.js") for v in ("original", "terser")]
    for x in res:
        if x["status"] == "failed":
            x["stderr"] = "Uncaught Test262Error: Expected SameValue"
    s = {"total": len(res), "expectedVariantCountPerPath": 2, "results": res}
    open(os.path.join(r, name, "test262.json"), "w").write(json.dumps(s)[: (40 if broken else None)])
e("ref-e", {("test/a.js", "original"): "failed"}); e("e-now", {("test/a.js", "original"): "failed", ("test/b.js", "terser"): "failed"}); e("e-broken", {}, broken=True)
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
trx(os.path.join(r, "c-reffail", "trx", "Broiler.JavaScript.Compiler.Tests.trx"), [("N.C.T1", "Failed", "00:00:01", "x")])
open(os.path.join(r, "admit.tsv"), "w").write(
    "a\ta|P|J1|strict\tglob:accepted|*\tglob:refused|*\tfixture list row 1\n"
    "b\tb|dump|*\tglob:accepted|*|prepared|*\t=PASSABSENT\tfixture 41c\n"
    "b\tb|unclassified|K|J9|sloppy\tglob:refused*\tglob:accepted*\tfixture 12-08 by row\n"
    "d\td|vec|v/2\tglob:classified-divergence|*\tglob:match|*\tfixture part E\n"
    "d\td|probe|T004-EE0018-top\tglob:THROWS*\t=MSG\tfixture probe-msgs\n"
    "partc-row\tP|J1|strict\taccepted->refused\trows:EE0001,EE0002\tfixture 3.1\n"
    "partc-row\tK|*|*\taccepted->refused\tC1:EE0021,EE0054;T:*\tfixture 3.3\n"
    "partc-row\t*|*|raw\t*\tnone\tfixture 3.5\n")
PY
CS="python3 -I $HERE/check-step-v13.py"
hashf() { ( cd "$1" && find . -type f ! -name hashes.txt -print0 | LC_ALL=C sort -z | xargs -0 sha256sum > hashes.txt ); }
for x in ref-a prev-a ref-b ref-d ref-e ref-c; do st=${x#*-}; [ "$st" = e ] && st=e-eval-neg; $CS check --step "$st" --dir "$F6/$x" --reference > /dev/null; hashf "$F6/$x"; done
ck() { local st=$1 dir=$2; shift 2; rc_of $CS check --step "$st" --dir "$F6/$dir" --ref "$F6/ref-${st:0:1}" --prev-is-ref --admit "$F6/admit.tsv" "$@"; }
t "6a a: equal" 0 "$(ck a a-eq)"
t "6b a: a listed move against the reference is a NOTE" 0 "$(ck a a-listed)"
t "6b the NOTE line" yes "$(has '^NOTE a a\|P\|J1\|strict ref=accepted\|-\|- now=refused\|X\|m \(admit.tsv:1: fixture list row 1\)$' "$F6/a-listed/check-step.txt")"
t "6c a: an unlisted move is a STOP" 10 "$(ck a a-unlisted)"
t "6c the summary line counts" yes "$(has '^SUMMARY a stop=1 note=0 rows=4 rc=10$' "$F6/a-unlisted/check-step.txt")"
t "6d a: a K move of no row is a STOP" 10 "$(ck a a-krow)"
t "6e a: an incomplete report is a run failure (20)" 20 "$(ck a a-cut)"
for rule in strict reference-only admitted admitted-and-predicted; do
  rm -f "$F6/a-eq/rows.tsv"
  r=$(rc_of $CS check --step a --dir "$F6/a-eq" --ref "$F6/ref-a" --prev "$F6/prev-a" --admit "$F6/admit.tsv" --prev-rule "$rule")
  case $rule in strict|admitted-and-predicted) want=10 ;; *) want=0 ;; esac
  t "6f previous-commit difference under PREV_RULE $rule" "$want" "$r"
done
t "6f under admitted-and-predicted (98a) the STOP names the missing allow row" yes "$(has '^STOP a a\|P\|J3\|sloppy prev=refused\|X\|m now=accepted\|-\|- \(against the previous commit, not allowed; PREV_RULE admitted-and-predicted; no allow-file row names it with both answers\)$' "$F6/a-eq/check-step.txt")"
t "6f the old value name admitted-predicted is refused (2)" 2 "$(rc_of $CS check --step a --dir "$F6/a-eq" --ref "$F6/ref-a" --prev "$F6/prev-a" --admit "$F6/admit.tsv" --prev-rule admitted-predicted)"
printf 'a\ta|P|J3|sloppy\trefused|X|m\taccepted|-|-\tdesign 9.9\n' > "$F6/allow.tsv"
t "6f admitted-and-predicted with the allow file row" 0 "$(rc_of $CS check --step a --dir "$F6/a-eq" --ref "$F6/ref-a" --prev "$F6/prev-a" --admit "$F6/admit.tsv" --allow "$F6/allow.tsv" --prev-rule admitted-and-predicted)"
t "6f the allowed NOTE line" yes "$(has 'NOTE a a\|P\|J3\|sloppy prev=refused\|X\|m now=accepted\|-\|- \(against the previous commit, allowed \(.*allow.tsv:1\)\)$' "$F6/a-eq/check-step.txt")"
printf 'a\ta|P|J3|sloppy\taccepted|-|-\trefused|X|m\tdesign 9.9\n' > "$F6/allow-a.tsv"
t "6f admitted-and-predicted: an allowed row whose new answer is not admitted against the reference is a STOP" 10 "$(rc_of $CS check --step a --dir "$F6/a-unlisted" --ref "$F6/ref-a" --prev "$F6/ref-a" --admit "$F6/admit.tsv" --allow "$F6/allow-a.tsv" --prev-rule admitted-and-predicted)"
t "6f its reason" yes "$(has 'PREV_RULE admitted-and-predicted; the new answer is not admitted against the reference\)$' "$F6/a-unlisted/check-step.txt")"
printf 'a\ta|P|J9|sloppy\taccepted|-|-\trefused|X|m\tdesign 9.8\n' >> "$F6/allow.tsv"
t "6f2 allow-check: a good allow file (98a's form)" 0 "$(rc_of $CS allow-check --allow "$F6/allow.tsv")"
t "6f2 its ALLOW OK line" yes "$(has '^ALLOW OK .*allow.tsv rows=2 sha256=[0-9a-f]{64}$')"
t "6f2 an allow row not used at the step is an INFO line" yes "$($CS check --step a --dir "$F6/a-eq" --ref "$F6/ref-a" --prev "$F6/prev-a" --admit "$F6/admit.tsv" --allow "$F6/allow.tsv" --prev-rule admitted-and-predicted > /dev/null; has '^INFO a allow row .*allow.tsv:2 not used at this step' "$F6/a-eq/check-step.txt")"
for bad in "a\ta|P|J3|sloppy\trefused|X|m\taccepted|-|-" "x\ta|P|J3|sloppy\trefused|X|m\taccepted|-|-\td" "a\tc|P|J3\trefused\taccepted\td" \
           "a\ta|P|J3|sloppy\tsame\tsame\td" "a\ta|P|J3|sloppy\trefused|X|m\taccepted|-|-\t " "dup"; do
  if [ "$bad" = dup ]; then cat "$F6/allow.tsv" "$F6/allow.tsv" > "$F6/allow-bad.tsv"; else printf "$bad\n" > "$F6/allow-bad.tsv"; fi
  t "6f2 allow-check refuses a malformed allow file (2): $(printf "$bad" | tr '\t' ' ' | cut -c1-40)" 2 "$(rc_of $CS allow-check --allow "$F6/allow-bad.tsv")"
done
t "6f2 check-step refuses to compare with a malformed allow file (2)" 2 "$(rc_of $CS check --step a --dir "$F6/a-eq" --ref "$F6/ref-a" --prev "$F6/prev-a" --admit "$F6/admit.tsv" --allow "$F6/allow-bad.tsv" --prev-rule admitted-and-predicted)"
t "6g b: 41c's pass column and the J9 row admitted, J8 unclassified a STOP" 10 "$(ck b b-now --classify-ref "$F6/b-now/classify-ref" --classify-ref-k "$F6/b-now/classify-ref-k")"
t "6g b: the 41c NOTE" yes "$(has '^NOTE b b\|dump\|J1\|strict .*fixture 41c' "$F6/b-now/check-step.txt")"
t "6g b: J9 NOTE, J8 STOP" yes "$( (grep -q '^NOTE b b|unclassified|K|J9|sloppy' "$F6/b-now/check-step.txt" && grep -q '^STOP b b|unclassified|K|J8|sloppy' "$F6/b-now/check-step.txt") && echo yes || echo no)"
t "6g2 part C rows: J1 by a candidate row passes" no "$(has 'b\|partc\|P\|J1\|strict' "$F6/b-now/check-step.txt")"
t "6g2 part C rows: J5 (no line of 3.1) a STOP" yes "$(has '^STOP b b\|partc\|P\|J5\|strict .*no line of the list admits' "$F6/b-now/check-step.txt")"
t "6g2 part C rows: K J6 C1 by EE0076, outside 3.3's four rows, a STOP" yes "$(has '^STOP b b\|partc\|K\|J6\|sloppy .*outside the rows the list names' "$F6/b-now/check-step.txt")"
t "6g2 part C rows: K J4 class T passes" no "$(has 'b\|partc\|K\|J4\|sloppy' "$F6/b-now/check-step.txt")"
t "6g2 part C rows: a raw variant's M move a STOP (3.5)" yes "$(has '^STOP b b\|partc\|P\|J7\|raw .*every raw and json variant unmoved' "$F6/b-now/check-step.txt")"
t "6h b: a failing closure test is a STOP (part D)" yes "$(ck b b-fail > /dev/null; has '\(part D: every test passes at both commits\)' "$F6/b-fail/check-step.txt")"
t "6i d: a listed vector and a probe's message-only move are NOTEs" 0 "$(ck d d-now)"
t "6j e: passed -> failed is a STOP, not a run failure" 10 "$(ck e-eval-neg e-now)"
t "6j the STOP line" yes "$(has "^STOP e-eval-neg e\|test/b.js\|terser ref=passed now=failed \(not in the list\)$" "$F6/e-now/check-step.txt")"
t "6k e: a runner failure (cut summary) is 20, the 35c path" 20 "$(ck e-eval-neg e-broken)"
t "6k2 e: an infrastructure result is a run failure (20), not a verdict" 20 "$(ck e-eval-neg e-infra)"
t "6k3 e: a failure message moved with the status unchanged is rc 0" 0 "$(ck e-eval-neg e-msg)"
t "6k3 its INFO line (status only, spec 2.7)" yes "$(has '^INFO e-eval-neg e\|test/a.js\|original status failed unchanged, failure message moved' "$F6/e-msg/check-step.txt")"
t "6l2 d: under B1PROBE_RULE manifest a b1 probe DIFF is a STOP" yes "$(ck d d-now --b1probe-rule manifest > /dev/null; has '^STOP d d\|b1probe\|b01 .*B1PROBE_RULE manifest' "$F6/d-now/check-step.txt")"
t "6l2 and its move against the reference is not compared" no "$(has '^STOP d d\|b1probe\|b01 ref=' "$F6/d-now/check-step.txt")"
# 6s: step d's snippet rows (d|snippet|<name>, SNIPPETS_RULE, answer 94a; spec 2.6), on fixture snippets/*.out.txt
mkfold() { # mkfold <name>: a step-d folder like ref-d (vectors and probes equal to it), with no rows or hashes yet
  rm -rf "$F6/$1"; cp -a "$F6/ref-d" "$F6/$1"; rm -f "$F6/$1"/{rows.tsv,hashes.txt,check-step.txt,check-stops.tsv,check-step.rc}; mkdir -p "$F6/$1/snippets"
}
mkfold ref-dsn; printf 'one: 1\n' > "$F6/ref-dsn/snippets/s1.out.txt"; printf 'path %s/build/ref-d/x.js ok\n' "$ROOT" > "$F6/ref-dsn/snippets/s2.out.txt"
$CS check --step d --dir "$F6/ref-dsn" --reference --norm "BUILD=$ROOT/build/ref-d" > /dev/null; hashf "$F6/ref-dsn"
t "6s the reference holds the two snippet rows" yes "$([ "$(grep -c '^d|snippet|' "$F6/ref-dsn/rows.tsv")" = 2 ] && echo yes || echo no)"
mkfold dsn-eq; cp "$F6/ref-dsn/snippets/s1.out.txt" "$F6/dsn-eq/snippets/"; printf 'path %s/build/x9-d/x.js ok\n' "$ROOT" > "$F6/dsn-eq/snippets/s2.out.txt"
CKS=(check --step d --ref "$F6/ref-dsn" --prev-is-ref --admit "$F6/admit.tsv")
t "6s equal snippet outputs (one path normalised from another build folder) pass under dev-and-d" 0 "$(rc_of $CS "${CKS[@]}" --dir "$F6/dsn-eq" --snippets-rule dev-and-d --norm "BUILD=$ROOT/build/x9-d")"
t "6s the normalised path gives the reference's SHA-256" yes "$([ "$(grep '^d|snippet|s2' "$F6/dsn-eq/rows.tsv")" = "$(grep '^d|snippet|s2' "$F6/ref-dsn/rows.tsv")" ] && echo yes || echo no)"
t "6s without --norm the same output differs (a STOP)" 10 "$(rc_of $CS "${CKS[@]}" --dir "$F6/dsn-eq" --snippets-rule dev-and-d)"
mkfold dsn-mv; printf 'one: 2\n' > "$F6/dsn-mv/snippets/s1.out.txt"; cp "$F6/dsn-eq/snippets/s2.out.txt" "$F6/dsn-mv/snippets/"
t "6s a changed snippet output is a STOP under dev-and-d" 10 "$(rc_of $CS "${CKS[@]}" --dir "$F6/dsn-mv" --snippets-rule dev-and-d --norm "BUILD=$ROOT/build/x9-d")"
t "6s its STOP line" yes "$(has '^STOP d d\|snippet\|s1 ref=sha256:[0-9a-f]{64} now=sha256:[0-9a-f]{64} \(not in the list\)$' "$F6/dsn-mv/check-step.txt")"
t "6s the same folder under dev-only passes" 0 "$(rc_of $CS "${CKS[@]}" --dir "$F6/dsn-mv" --snippets-rule dev-only --norm "BUILD=$ROOT/build/x9-d")"
t "6s under dev-only no snippet row is compared" no "$(grep -v '^#' "$F6/dsn-mv/check-step.txt" > "$ROOT/6s.txt"; has 'd\|snippet\|' "$ROOT/6s.txt")"
mkfold dsn-new; cp "$F6/ref-dsn/snippets/s1.out.txt" "$F6/dsn-new/snippets/"; cp "$F6/dsn-eq/snippets/s2.out.txt" "$F6/dsn-new/snippets/"; printf 'three\n' > "$F6/dsn-new/snippets/s3.out.txt"
t "6s a snippet the reference lacks is a STOP under dev-and-d" yes "$($CS "${CKS[@]}" --dir "$F6/dsn-new" --norm "BUILD=$ROOT/build/x9-d" > /dev/null 2>&1; has '^STOP d d\|snippet\|s3 ref=<absent> now=sha256:' "$F6/dsn-new/check-step.txt")"
rm -f "$F6/dsn-eq/check-step.txt"
t "6s an unknown --snippets-rule is rc 2" 2 "$(rc_of $CS "${CKS[@]}" --dir "$F6/dsn-eq" --snippets-rule dev-and-later)"
t "6s and it writes no check-step.txt" no "$([ -e "$F6/dsn-eq/check-step.txt" ] && echo yes || echo no)"
# 6l3-6l4: answer 99a, the B-1 probes read against their manifest (B1PROBE_RULE manifest)
mkfold d-b1mv; printf 'id\tanswer\nb01\t2\n' > "$F6/d-b1mv/probes-b1/answers.tsv"; printf '# folder x\nid\tanswer\texpected\tread\nb01\t2\t2\tMATCH\n# MATCH 1\n' > "$F6/d-b1mv/probes-b1.txt"
CKD=(check --step d --ref "$F6/ref-d" --prev-is-ref --admit "$F6/admit.tsv")
t "6l3 manifest: a B-1 probe move that matches its manifest is not a STOP (99a)" 0 "$(rc_of $CS "${CKD[@]}" --dir "$F6/d-b1mv" --b1probe-rule manifest)"
t "6l3 the move is recorded as an INFO line" yes "$(has '^INFO d d\|b1probe\|b01 ref=1 now=2 \(a B-1 probe move, manifest reading MATCH: recorded, not judged by the list; answer 99a' "$F6/d-b1mv/check-step.txt")"
t "6l3 under strict the same move is a STOP" 10 "$(rc_of $CS "${CKD[@]}" --dir "$F6/d-b1mv" --b1probe-rule strict)"
mkfold d-b1nr; printf 'id\tanswer\nb01\t1\nb02\t3\n' > "$F6/d-b1nr/probes-b1/answers.tsv"; printf '# folder x\nid\tanswer\texpected\tread\nb01\t1\t1\tMATCH\n' > "$F6/d-b1nr/probes-b1.txt"
t "6l4 manifest: a B-1 probe row with no MATCH/DIFF reading is a STOP" yes "$($CS "${CKD[@]}" --dir "$F6/d-b1nr" --b1probe-rule manifest > /dev/null 2>&1; has '^STOP d d\|b1probe\|b02 now=3 \(a B-1 probe with no MATCH/DIFF reading' "$F6/d-b1nr/check-step.txt")"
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
SE = "Broiler.JavaScript.Runtime.JSException : &apos;super&apos; keyword unexpected here"
for name, out, msg, other in (("ref-ct", "Passed", "", "Passed"), ("ct-adm", "Failed", SE, "Passed"), ("ct-other", "Failed", "Assert.Equal() Failure: 8", "Passed"),
                              ("ct-two", "Failed", SE, "Failed"), ("ct-pass", "Passed", "", "Passed")):
    trx(os.path.join(r, name, "trx", "Broiler.JavaScript.Compiler.Tests.trx"), [(fq, out, "00:00:01", msg), ("N.C.T1", other, "00:00:01", "x" if other == "Failed" else "")])
PY
$CS check --step c --dir "$F6/ref-ct" --reference > /dev/null; hashf "$F6/ref-ct"
LST=$F6/stepc-admit.tsv
SM="glob:*'super' keyword unexpected here*"   # config STEPC_ADMIT_MSG (spec 2.5 item 6)
mklst() { printf 'commit\tstep\tkey\treference answer\tanswer\tmessage\tsource\n'; printf '%s\t%s\t%s\t%s\t%s\t%s\t%s\n' "${1:-1}" c "${2:-$SK}" "exact:['Passed']" "${3:-exact:['Failed']}" "${4:-$SM}" "dated 2026-12-11, one row (fixture)"; }
mklst > "$LST"
SCA=(--stepc-admit "$LST" --stepc-admit-key "$SK" --stepc-admit-commit 1 --stepc-admit-msg "$SM")
ckc() { local d=$1; shift; rc_of $CS check --step c --dir "$F6/$d" --ref "$F6/ref-ct" --prev-is-ref --admit "$F6/admit.tsv" "$@"; }
t "6t commit 1: exactly that test failing with a SyntaxError is admitted (93a; rc 0)" 0 "$(ckc ct-adm "${SCA[@]}" --commit-id 1)"
t "6t its NOTE line names the list and 93a" yes "$(has "^NOTE c c\|.*PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype ref=\['Passed'\] now=\['Failed'\] \(stepc-admit.tsv:2: dated 2026-12-11, one row \(fixture\); answer 93a: commit 1's step c only; message=.*JSException : 'super' keyword unexpected here" "$F6/ct-adm/check-step.txt")"
t "6t the failure message is kept beside the outcome in rows.tsv" yes "$(has "PropertyStoreCacheTests.*	\['Failed'\]	.*'super' keyword unexpected here" "$F6/ct-adm/rows.tsv")"
t "6t commit 1a: the same failure stops (10)" 10 "$(ckc ct-adm "${SCA[@]}" --commit-id 1a)"
t "6t its STOP line names 93a's commit" yes "$(has "^STOP c .*PropertyStoreCacheTests.* \(not in the list; answer 93a's step-c admission \(stepc-admit.tsv:2\) is commit 1's alone; at commit 1a this test's failure stops\)$" "$F6/ct-adm/check-step.txt")"
t "6t commit 1: another failure message of that test stops (10)" 10 "$(ckc ct-other "${SCA[@]}" --commit-id 1)"
t "6t its reason" yes "$(has "admits only a failure whose message matches \\*'super' keyword unexpected here\\*" "$F6/ct-other/check-step.txt")"
t "6t commit 1: another test failing beside it stops (10), the admitted one still a NOTE" yes "$(ckc ct-two "${SCA[@]}" --commit-id 1 > /dev/null; [ "$(has '^STOP c c\|Broiler.JavaScript.Compiler.Tests\|N.C.T1 ' "$F6/ct-two/check-step.txt")" = yes ] && [ "$(has '^NOTE c .*PropertyStoreCacheTests' "$F6/ct-two/check-step.txt")" = yes ] && echo yes || echo no)"
t "6t commit 1 without the list: a STOP (10)" 10 "$(ckc ct-adm --commit-id 1)"
t "6t stepc-admit-check: the one row" 0 "$(rc_of $CS stepc-admit-check "${SCA[@]}")"
t "6t its STEPC-ADMIT OK line" yes "$(has "^STEPC-ADMIT OK .*commit=1 key=c\\|.*message=\\*'super' keyword unexpected here\\*$")"
{ mklst; mklst | tail -1; } > "$F6/stepc-bad.tsv"
t "6t2 two data rows are refused (2)" 2 "$(rc_of $CS stepc-admit-check --stepc-admit "$F6/stepc-bad.tsv" --stepc-admit-key "$SK" --stepc-admit-commit 1 --stepc-admit-msg "$SM")"
mklst 1 'c|Broiler.JavaScript.Compiler.Tests|N.C.T1' > "$F6/stepc-bad.tsv"
t "6t2 another key is refused (2)" 2 "$(rc_of $CS stepc-admit-check --stepc-admit "$F6/stepc-bad.tsv" --stepc-admit-key "$SK" --stepc-admit-commit 1 --stepc-admit-msg "$SM")"
mklst 1a > "$F6/stepc-bad.tsv"
t "6t2 another commit is refused (2)" 2 "$(rc_of $CS stepc-admit-check --stepc-admit "$F6/stepc-bad.tsv" --stepc-admit-key "$SK" --stepc-admit-commit 1 --stepc-admit-msg "$SM")"
mklst 1 "$SK" 'glob:*' > "$F6/stepc-bad.tsv"
t "6t2 an answer pattern other than exact:['Failed'] is refused (2)" 2 "$(rc_of $CS stepc-admit-check --stepc-admit "$F6/stepc-bad.tsv" --stepc-admit-key "$SK" --stepc-admit-commit 1 --stepc-admit-msg "$SM")"
mklst 1 "$SK" "exact:['Failed']" 'glob:*' > "$F6/stepc-bad.tsv"
t "6t2 a message pattern other than the configured one is refused (2)" 2 "$(rc_of $CS stepc-admit-check --stepc-admit "$F6/stepc-bad.tsv" --stepc-admit-key "$SK" --stepc-admit-commit 1 --stepc-admit-msg "$SM")"
mklst 1 "$SK" "exact:['Failed']" 'glob:*SyntaxError*' > "$F6/stepc-bad2.tsv"
t "6t2 the earlier pattern glob:*SyntaxError* (which the trx message never holds) is refused (2)" 2 "$(rc_of $CS stepc-admit-check --stepc-admit "$F6/stepc-bad2.tsv" --stepc-admit-key "$SK" --stepc-admit-commit 1 --stepc-admit-msg "$SM")"
t "6t2 its reason names STEPC_ADMIT_MSG" yes "$(has 'STEPC-ADMIT-REFUSED .*is not the configured .*STEPC_ADMIT_MSG')"
t "6t2 a configured pattern of wildcards only is refused (2)" 2 "$(rc_of $CS stepc-admit-check --stepc-admit "$LST" --stepc-admit-key "$SK" --stepc-admit-commit 1 --stepc-admit-msg 'glob:*')"
t "6t2 check-step refuses to compare with a malformed list (2)" 2 "$(ckc ct-adm --stepc-admit "$F6/stepc-bad.tsv" --stepc-admit-key "$SK" --stepc-admit-commit 1 --stepc-admit-msg "$SM" --commit-id 1)"
ckc ct-adm "${SCA[@]}" --commit-id 1 > /dev/null; hashf "$F6/ct-adm"   # commit 1's folder, admitted
t "6t3 commit 1a (98a): the revised test passing again, no allow row: a STOP against commit 1 (10)" 10 "$(rc_of $CS check --step c --dir "$F6/ct-pass" --ref "$F6/ref-ct" --prev "$F6/ct-adm" --admit "$F6/admit.tsv" "${SCA[@]}" --commit-id 1a --prev-rule admitted-and-predicted)"
printf 'c\t%s\t%s\t%s\tdesign-1-1c.md 8.2 (fixture)\n' "$SK" "['Failed']" "['Passed']" > "$F6/allow-c.tsv"
t "6t3 with the design's allow row (written before the step) it is allowed (0)" 0 "$(rc_of $CS check --step c --dir "$F6/ct-pass" --ref "$F6/ref-ct" --prev "$F6/ct-adm" --admit "$F6/admit.tsv" "${SCA[@]}" --commit-id 1a --allow "$F6/allow-c.tsv" --prev-rule admitted-and-predicted)"
t "6t3 the allowed NOTE line" yes "$(has "^NOTE c .*PropertyStoreCacheTests.* prev=\['Failed'\] now=\['Passed'\] \(against the previous commit, allowed \(.*allow-c.tsv:1\)\)$" "$F6/ct-pass/check-step.txt")"
# 6u: the B-1 probes read at the reference (spec 2.6 item 3; the session's reading of 99a at the reference): recorded
mkfold ref-dx; printf 'id\tanswer\nb01\t2\nb02\t5\n' > "$F6/ref-dx/probes-b1/answers.tsv"; printf '# folder x\nid\tanswer\texpected\tread\nb01\t2\t1\tDIFF\n# MATCH 0\n' > "$F6/ref-dx/probes-b1.txt"
t "6u reference mode at step d: a B-1 probe DIFF is recorded, not a STOP (0)" 0 "$(rc_of $CS check --step d --dir "$F6/ref-dx" --reference)"
t "6u its REFDIFF line" yes "$(has '^REFDIFF d d\|b1probe\|b01 now=2 expected=1 \(a B-1 probe DIFF at the reference: recorded, not a STOP' "$F6/ref-dx/check-step.txt")"
t "6u a probe row with no reading is a REFDIFF line too" yes "$(has '^REFDIFF d d\|b1probe\|b02 now=5 \(a B-1 probe row with no MATCH/DIFF reading' "$F6/ref-dx/check-step.txt")"
t "6u the count line and the FLAG" yes "$([ "$(has '^REFERENCE-B1PROBES d match=0 diff=1 noread=1$' "$F6/ref-dx/check-step.txt")" = yes ] && [ "$(has '^FLAG d B-1 probes: 1 DIFF and 1 unread at the reference' "$F6/ref-dx/check-step.txt")" = yes ] && echo yes || echo no)"
t "6u the reference ref-d (all MATCH) has its count line and no FLAG" yes "$([ "$(has '^REFERENCE-B1PROBES d match=1 diff=0 noread=0$' "$F6/ref-d/check-step.txt")" = yes ] && [ "$(has '^FLAG ' "$F6/ref-d/check-step.txt")" = no ] && echo yes || echo no)"
# 6v: reading (o)'s warning stop from commit 1 (answer 92a; spec 1.2 item 4): check-step-v13.py warnings
mkdir -p "$F6/wref" "$F6/wnow" "$F6/wmv" "$F6/wgone"
printf 'src/A.cs(10,5): warning CS0168: The variable '"'"'e'"'"' is declared but never used [p.csproj]\n' > "$F6/wref/build-warnings.txt"; hashf "$F6/wref"
printf 'src/A.cs(10,5): warning CS0168: The variable '"'"'e'"'"' is declared but never used [p.csproj]\nsrc/B.cs(3,1): warning CS0219: The variable '"'"'x'"'"' is assigned but its value is never used [p.csproj]\n' > "$F6/wnow/build-warnings.txt"
printf 'SUMMARY c stop=0 note=0 rows=3 rc=0\n' > "$F6/wnow/check-step.txt"; echo 0 > "$F6/wnow/check-step.rc"
t "6v a build warning the reference does not have stops (10)" 10 "$(rc_of $CS warnings --step c --dir "$F6/wnow" --ref "$F6/wref")"
t "6v its WARNSTOP line names the new warning" yes "$(has '^WARNSTOP c src/B.cs\(3,1\): warning CS0219' "$F6/wnow/warnings-check.txt")"
t "6v check-step.txt ends in a SUMMARY with rc=10, and check-step.rc is 10" yes "$([ "$(tail -1 "$F6/wnow/check-step.txt")" = "SUMMARY c stop=1 note=0 rows=0 rc=10" ] && [ "$(cat "$F6/wnow/check-step.rc")" = 10 ] && echo yes || echo no)"
printf 'src/A.cs(42,9): warning CS0168: The variable '"'"'e'"'"' is declared but never used [p.csproj]\n' > "$F6/wmv/build-warnings.txt"
t "6v the same warning on a moved line passes (0)" 0 "$(rc_of $CS warnings --step c --dir "$F6/wmv" --ref "$F6/wref")"
: > "$F6/wgone/build-warnings.txt"
t "6v a warning the reference has and this step lacks passes (0), as an INFO line" yes "$([ "$(rc_of $CS warnings --step c --dir "$F6/wgone" --ref "$F6/wref")" = 0 ] && [ "$(has '^INFO c warning at the reference, not here: ' "$F6/wgone/warnings-check.txt")" = yes ] && echo yes || echo no)"
echo "x" >> "$F6/wref/build-warnings.txt"
t "6v a reference build-warnings.txt not at its hashes is refused (2)" 2 "$(rc_of $CS warnings --step c --dir "$F6/wmv" --ref "$F6/wref")"
sed -i '$d' "$F6/wref/build-warnings.txt"
t "6n c: equal" 0 "$(ck c c-eq)"
t "6o a tampered reference rows.tsv is refused (2)" 2 "$(echo 'x' >> "$F6/ref-c/rows.tsv"; ck c c-eq)"
t "6p reference mode: a failing step-c test stops RB-4 (10)" 10 "$(rc_of $CS check --step c --dir "$F6/c-reffail" --reference)"
t "6p its REFSTOP line" yes "$(has '^REFSTOP c c\|Broiler.JavaScript.Compiler.Tests\|N.C.T1 ' "$F6/c-reffail/check-step.txt")"
mkdir -p "$ROOT/rt/ref" "$ROOT/rt/verify"; cp -a "$F6/ref-a" "$ROOT/rt/ref/a"; cp -a "$F6/ref-a" "$ROOT/rt/verify/a"
t "6q check-ref retake: equal rows" 0 "$(rc_of python3 -I "$HERE/check-ref-v13.py" retake --ref "$ROOT/rt/ref" --verify "$ROOT/rt/verify" --out "$ROOT/rt/out.txt")"
sed -i '1s/accepted/refused/' "$ROOT/rt/verify/a/rows.tsv"; hashf "$ROOT/rt/verify/a"
t "6q check-ref retake: a differing row" 10 "$(rc_of python3 -I "$HERE/check-ref-v13.py" retake --ref "$ROOT/rt/ref" --verify "$ROOT/rt/verify" --out "$ROOT/rt/out.txt")"
echo x >> "$ROOT/rt/verify/a/rows.tsv"
t "6q check-ref refuses a rows.tsv not at its hashes (2)" 2 "$(rc_of python3 -I "$HERE/check-ref-v13.py" retake --ref "$ROOT/rt/ref" --verify "$ROOT/rt/verify" --out "$ROOT/rt/out.txt")"

echo "== 7. step c's timing rule"
F7=$ROOT/f7; mkdir -p "$F7/c/trx"
TK='c|Broiler.JavaScript.Compiler.Tests|Broiler.JavaScript.Compiler.Tests.DeclarationDenseSourceTests.ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount'
printf '%s\tref\t%s\t%s\n%s\tprev\t%s\t%s\n' "$TK" "['Passed']" "['Failed']" "$TK" "['Passed']" "['Failed']" > "$F7/timing-only.tsv"
printf '%s\tref\t%s\t%s\nc|P|N.C.Other\tref\t%s\t%s\n' "$TK" "['Passed']" "['Failed']" "['Passed']" "['Failed']" > "$F7/other.tsv"
t "7a the timing test alone" timing-only "$($CS stepc-class --stops "$F7/timing-only.tsv" --timing-key "$TK")"
t "7b the timing test with another" other "$($CS stepc-class --stops "$F7/other.tsv" --timing-key "$TK")"
cat > "$F7/c/trx/Broiler.JavaScript.Compiler.Tests.trx" <<'EOF'
<?xml version="1.0"?><TestRun xmlns="http://microsoft.com/schemas/VisualStudio/TeamTest/2010"><Results><UnitTestResult testName="Broiler.JavaScript.Compiler.Tests.DeclarationDenseSourceTests.ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount" outcome="Failed" duration="00:00:21.5"><Output><ErrorInfo><Message>Assert.True() Failure: 2000 top-level declarations took 1830 ms against 201 ms for 500 (9.1x for 4x the declarations); the closure pipeline exceeded the scaling bound</Message></ErrorInfo></Output></UnitTestResult></Results></TestRun>
EOF
$CS timing --dir "$F7/c" --project Broiler.JavaScript.Compiler.Tests --fqn "${TK#c|Broiler.JavaScript.Compiler.Tests|}"
t "7c the times and ratio parsed" yes "$(has '^times wide=2000 wideMs=1830 baselineMs=201 baseline=500 ratio=9.1$' "$F7/c/timing.txt")"
dec() { bash -c '. "$1"; stepc_decide "$2" "$3" "$4"' x "$L" "$@"; }
t "7d timing-only, rerun passes, commit 3a (90a)" continue-90a "$(dec timing-only 0 3a)"
t "7e timing-only, rerun passes, commit 3c (outside 90a)" stop-outside-90a "$(dec timing-only 0 3c)"
t "7f timing-only, both fail" stop-both-failed "$(dec timing-only 10 1)"
t "7g another failure, rerun passes" stop-other "$(dec other 0 1)"
t "7h the rerun answers no stopped key (rc 20)" stop-rerun-incomplete "$(dec timing-only 20 1)"

echo "== 8. mk-tree"
SRC=$ROOT/src8; mkdir -p "$SRC/Broiler.JS/Broiler.JavaScript.Compiler/Sub"
printf '// a compiler file\nclass X { int a; }\n' > "$SRC/Broiler.JS/Broiler.JavaScript.Compiler/X.cs"
echo "class N {}" > "$SRC/Broiler.JS/Broiler.JavaScript.Compiler/Sub/N.cs"
printf 'Broiler.JS/Broiler.JavaScript.Compiler/X.cs\nBroiler.JS/Broiler.JavaScript.Compiler/Sub/N.cs\n' > "$ROOT/paths8.txt"
echo "Broiler.JS/Broiler.JavaScript.Compiler/Sub/Y.cs" > "$ROOT/deleted8.txt"
( cd "$SRC" && sha256sum Broiler.JS/Broiler.JavaScript.Compiler/X.cs Broiler.JS/Broiler.JavaScript.Compiler/Sub/N.cs ) > "$ROOT/sums8.txt"
printf 'SJL-15: a selftest commit\n\nTrailer-One: placeholder one\nTrailer-Two: placeholder two\n' > "$ROOT/msg8.txt"
IDX=$(git -C "$WT" rev-parse --git-path index); case "$IDX" in /*) ;; *) IDX=$WT/$IDX ;; esac
ib=$(sha256sum "$IDX" | cut -d' ' -f1); wb=$(cd "$WT" && find . -path ./.git -prune -o -type f -print0 | LC_ALL=C sort -z | xargs -0 sha256sum | sha256sum)
MK="python3 -I $HERE/mk-tree-v13.py --repo $WT --src $SRC --sums $ROOT/sums8.txt --paths $ROOT/paths8.txt --deleted $ROOT/deleted8.txt --message $ROOT/msg8.txt --parent"
out8=$($MK "$C1"); CAND=${out8%% *}; TR8=${out8##* }
export GIT_INDEX_FILE=$ROOT/index8
git -C "$WT" read-tree "$C1"
for p in Broiler.JS/Broiler.JavaScript.Compiler/X.cs Broiler.JS/Broiler.JavaScript.Compiler/Sub/N.cs; do
  git -C "$WT" update-index --add --cacheinfo "100644,$(git -C "$WT" hash-object -w "$SRC/$p"),$p"
done
git -C "$WT" update-index --force-remove Broiler.JS/Broiler.JavaScript.Compiler/Sub/Y.cs
want8=$(git -C "$WT" write-tree); unset GIT_INDEX_FILE
t "8a the tree equals git write-tree of the same content (separate index)" "$want8" "$TR8"
t "8a the object's parent" "$C1" "$(git -C "$WT" rev-parse "$CAND^")"
t "8b the worktree's index file unchanged" "$ib" "$(sha256sum "$IDX" | cut -d' ' -f1)"
t "8b the worktree's files unchanged" "$wb" "$(cd "$WT" && find . -path ./.git -prune -o -type f -print0 | LC_ALL=C sort -z | xargs -0 sha256sum | sha256sum)"
t "8c a short parent is refused" 2 "$(rc_of $MK "${C1:0:12}")"
t "8d a parent that is not HEAD is refused" 2 "$(rc_of $MK "$C0")"
echo "tampered" >> "$SRC/Broiler.JS/Broiler.JavaScript.Compiler/Sub/N.cs"
t "8e a failing sums file is refused" 2 "$(rc_of $MK "$C1")"
echo "class N {}" > "$SRC/Broiler.JS/Broiler.JavaScript.Compiler/Sub/N.cs"

echo "== 10. path guard and greps"
PG="bash $HERE/pathguard-v13.sh $WT $C1 $CAND"
t "10a a clean candidate passes the path guard" 0 "$(rc_of $PG "$ROOT/paths8.txt" "$ROOT/deleted8.txt" --folder Broiler.JS/Broiler.JavaScript.Compiler/)"
echo "Broiler.JS/Broiler.JavaScript.Compiler/X.cs" > "$ROOT/paths10.txt"
t "10b an undeclared path is caught" 1 "$(rc_of $PG "$ROOT/paths10.txt" "$ROOT/deleted8.txt")"
t "10c a deleted file deleted.txt does not list is caught" 1 "$(: > "$ROOT/empty.txt"; rc_of $PG "$ROOT/paths8.txt" "$ROOT/empty.txt")"
t "10d a path outside the folder is caught" 1 "$(rc_of $PG "$ROOT/paths8.txt" "$ROOT/deleted8.txt" --folder Broiler.JS/Broiler.JavaScript.Compiler/Sub/)"
t "10e greps on the clean candidate" 0 "$(rc_of bash "$HERE/greps-v13.sh" "$WT" "$C1" "$CAND")"
G -C "$WT" checkout -q --detach "$C1"
printf 'class X { int a; } // see Foo.cs:12\n' >> "$WT/Broiler.JS/Broiler.JavaScript.Compiler/Z.cs"; G -C "$WT" commit -qam "g1"; G1=$(git -C "$WT" rev-parse HEAD)
t "10f a .cs:12 in an added line is caught" yes "$(bash "$HERE/greps-v13.sh" "$WT" "$C1" "$G1" > "$LAST" 2>&1 || true; has '^added lines .cs:N: 1 hit')"
G -C "$WT" checkout -q --detach "$C1"
printf '// from c3b2-dev1 in b1/notes\n' >> "$WT/Broiler.JS/Broiler.JavaScript.Compiler/Z.cs"; G -C "$WT" commit -qam "g2"; G2=$(git -C "$WT" rev-parse HEAD)
t "10g a scratch label in an added line is caught" yes "$(bash "$HERE/greps-v13.sh" "$WT" "$C1" "$G2" > "$LAST" 2>&1 || true; has '^added lines labels: 1 hit')"
t "10g the hit names its file and new line number" yes "$(has '^  Broiler.JS/Broiler.JavaScript.Compiler/Z.cs:3: // from c3b2-dev1 in b1/notes$')"
G -C "$WT" checkout -q --detach "$C1"
FID10=$(printf 'Clau%s 3.7' de)   # a model-identifier-shaped text built at run time (no identifier in this file)
printf '// written with %s\n' "$FID10" >> "$WT/Broiler.JS/Broiler.JavaScript.Compiler/Z.cs"; G -C "$WT" commit -qam "g2b"; G2B=$(git -C "$WT" rev-parse HEAD)
t "10g2 a model-identifier-shaped text in an added line is caught" yes "$(bash "$HERE/greps-v13.sh" "$WT" "$C1" "$G2B" > "$LAST" 2>&1 || true; has '^added lines model identifiers: 1 hit')"
t "10g2 located by file and new line number, the text never printed" yes "$([ "$(has '^  at Broiler.JS/Broiler.JavaScript.Compiler/Z.cs:3 $')" = yes ] && ! grep -qF "$FID10" "$LAST" && echo yes || echo no)"
G -C "$WT" checkout -q --detach "$C1"
mkdir -p "$WT/docs" "$WT/Broiler.ECMAScript/Lib"; echo d > "$WT/docs/n.md"; echo e > "$WT/Broiler.ECMAScript/Lib/E.cs"; G -C "$WT" add -A; G -C "$WT" commit -qm "g3"; G3=$(git -C "$WT" rev-parse HEAD)
printf 'docs/n.md\nBroiler.ECMAScript/Lib/E.cs\n' > "$ROOT/paths10g.txt"
t "10h a docs/ path without --allow-prefix is GUARDED" yes "$(bash "$HERE/pathguard-v13.sh" "$WT" "$C1" "$G3" "$ROOT/paths10g.txt" "$ROOT/empty.txt" > "$LAST" 2>&1 || true; has '^  GUARDED docs/n.md')"
t "10h with --allow-prefix docs/ it is allowed" no "$(bash "$HERE/pathguard-v13.sh" "$WT" "$C1" "$G3" "$ROOT/paths10g.txt" "$ROOT/empty.txt" --allow-prefix docs/ > "$LAST" 2>&1 || true; has '^  GUARDED docs/n.md')"
t "10i under Broiler.ECMAScript/ only docs/ can be allowed (PR-155-3)" yes "$(bash "$HERE/pathguard-v13.sh" "$WT" "$C1" "$G3" "$ROOT/paths10g.txt" "$ROOT/empty.txt" --allow-prefix Broiler.ECMAScript/ > "$LAST" 2>&1 || true; has '^  GUARDED Broiler.ECMAScript/Lib/E.cs')"
t "10j a prefix without a trailing slash is refused (2)" 2 "$(rc_of bash "$HERE/pathguard-v13.sh" "$WT" "$C1" "$G3" "$ROOT/paths10g.txt" "$ROOT/empty.txt" --allow-prefix docs)"
t "10k greps on a repository that does not hold the ids is rc 2, never none" 2 "$(rc_of bash "$HERE/greps-v13.sh" "$V" "$C1" "$G3")"
G -C "$WT" checkout -q sjl-15-5

echo "== 9. commit-candidate"
CDIR=$S/b1/c9; mkdir -p "$CDIR"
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
echo "STEPC fail-then-pass first=9.1 (1830/201) rerun=passed (00:00:02) (answer 90a, commit 1; label map c -> c-35c)" > "$CDIR/c-35c/STEPC.txt"; hashf "$CDIR/c-35c"
CC="bash $HERE/commit-candidate-v13.sh $CDIR $CAND"
CCA=("$ROOT/paths8.txt" "$ROOT/deleted8.txt" --folder Broiler.JS/Broiler.JavaScript.Compiler/ --no-backup)
t "9a a wrong parent is refused" 1 "$(rc_of $CC "$C0" "$TR8" "$ROOT/msg8.txt" "${CCA[@]}")"
t "9a the reason" yes "$(has "REFUSED HEAD is not $C0")"
t "9b a tree mismatch is refused" 1 "$(rc_of $CC "$C1" "$C0" "$ROOT/msg8.txt" "${CCA[@]}")"
t "9b the reason" yes "$(has "REFUSED the candidate's tree is not")"
printf 'SJL-15: another message\n' > "$ROOT/msg9.txt"
t "9c a message mismatch is refused" 1 "$(rc_of $CC "$C1" "$TR8" "$ROOT/msg9.txt" "${CCA[@]}")"
t "9c the reason" yes "$(has "REFUSED the candidate's message is not cmp-equal")"
echo dirt > "$WT/untracked.txt"
t "9d a dirty worktree is refused" 1 "$(rc_of $CC "$C1" "$TR8" "$ROOT/msg8.txt" "${CCA[@]}")"
t "9d the reason" yes "$(has "REFUSED the worktree is not clean")"
rm -f "$WT/untracked.txt"
t "9e a correct call fast-forwards" 0 "$(rc_of $CC "$C1" "$TR8" "$ROOT/msg8.txt" "${CCA[@]}")"
t "9e HEAD is the candidate" "$CAND" "$(git -C "$WT" rev-parse HEAD)"
t "9e the label map takes c -> c-35c (90a)" yes "$(has $'^c\tc-35c$' "$CDIR/label-map.txt")"
t "9e the bundle verifies" 0 "$(rc_of git -C "$WT" bundle verify "$S/b1/bundle/sjl-15-5.bundle")"
t "9e the label map is written before the fast-forward" yes "$(awk '/^label map: /{l=NR} /^committed: /{c=NR} END{print (l && c && l < c) ? "yes" : "no"}' "$CDIR/commit-candidate.txt")"
t "9f --resume when HEAD is already the candidate" 0 "$(rc_of $CC "$C1" "$TR8" "$ROOT/msg8.txt" "${CCA[@]}" --resume)"
# v13 fix 11 (answer 136a, ruling (lxxvii)): step c's owner record (lib-v13.sh stepc_owner, read by commit-candidate).
# mk9o makes $S/b1/<name> with a, b, c and c-35c as run-step leaves a step-c stop outside 90a (c/STEPC.txt 'stop',
# check-step.rc 10, the run's exit rc 10); rec9o writes the record with the fixture's figures, list9o lists it and records
# the cont list. CC9 passes the parent $C0, so a folder whose step loop passes is refused at HEAD and nothing moves.
TX9=$V13DIR/docs/stepc-owner-136a-2026-12-15.md; TXS9=$(sha256sum "$TX9" | cut -d' ' -f1)
mk9o() { # mk9o <name> <commit id> <stops: timing|other> <rerun: passed|failed> [<list a-c's env.txt name>]
  local cd=$S/b1/$1 id=$2 st l fqn=${TK##*|} lst=${5:-$B1_LIST_SHA256}
  mkdir -p "$cd"; printf '%s\t%s\n' "$id" "$CAND" > "$cd/commit-id.txt"
  { echo "# batch $(utcnow) selftest $1"; sha256sum "$cd/commit-id.txt"; } >> "$CONT"
  for st in a b c; do
    mkdir -p "$cd/$st"; echo "commit $CAND" > "$cd/$st/archive.txt"; echo 0 > "$cd/$st/check-step.rc"
    echo "SUMMARY $st stop=0 note=0 rows=1 rc=0" > "$cd/$st/check-step.txt"
    printf 'label=%s-%s step=%s commit=%s out=%s tree=x reference-mode=0\nB1_LIST_SHA256=%s\nA3_PREV=ref\ncommit id %s from %s\n' \
      "$1" "$st" "$st" "$CAND" "$cd/$st" "$lst" "$id" "$cd/commit-id.txt" > "$cd/$st/env.txt"
  done
  echo 10 > "$cd/c/check-step.rc"; echo stop > "$cd/c/STEPC.txt"
  printf '%s\tref\t%s\t%s\n%s\tprev\t%s\t%s\n' "$TK" "['Passed']" "['Failed']" "$TK" "['Passed']" "['Failed']" > "$cd/c/check-stops.tsv"
  [ "$3" = timing ] || printf 'c|P|N.C.Other\tref\t%s\t%s\n' "['Passed']" "['Failed']" >> "$cd/c/check-stops.tsv"
  printf 'timing %s outcome=Failed duration=00:00:21.5\ntimes wide=2000 wideMs=1830 baselineMs=201 baseline=500 ratio=9.1\n' "$fqn" > "$cd/c/timing.txt"
  mkdir -p "$cd/c-35c"; cp "$cd/c/archive.txt" "$cd/c-35c/archive.txt"
  if [ "$4" = passed ]; then
    echo 0 > "$cd/c-35c/check-step.rc"; echo "SUMMARY c-35c stop=0 note=0 rows=1 rc=0" > "$cd/c-35c/check-step.txt"
    printf 'timing %s outcome=Passed duration=00:00:02.1\ntimes: a pass prints no times or ratio\n' "$fqn" > "$cd/c-35c/timing.txt"
    l="STEPC fail-then-pass first=9.1 (1830/201) rerun=passed (00:00:02.1) outside 90a's scope (commit $id): the 35c/73a stop"
    [ "$3" = timing ] || l="STEPC other-failure: rerun once on the same binaries (35c), rerun check rc=0; a stop to the owner"
  else
    echo 10 > "$cd/c-35c/check-step.rc"; echo "SUMMARY c-35c stop=1 note=0 rows=1 rc=10" > "$cd/c-35c/check-step.txt"
    printf 'timing %s outcome=Failed duration=00:00:22.0\ntimes wide=2000 wideMs=1870 baselineMs=201 baseline=500 ratio=9.3\n' "$fqn" > "$cd/c-35c/timing.txt"
    l="STEPC both-failed first=9.1 (1830/201) rerun=9.3 (1870/201) (00:00:22.0): a stop to the owner at NEXT_Q"
  fi
  printf 'SUMMARY c stop=2 note=0 rows=1 rc=10\n%s\n' "$l" > "$cd/c/check-step.txt"; echo "$l" > "$cd/c-35c/STEPC.txt"
  for st in a b c c-35c; do hashf "$cd/$st"; done
  printf '%s exit %s-a rc=0\n%s exit %s-b rc=0\n%s exit %s-c rc=10\n' "$(utcnow)" "$1" "$(utcnow)" "$1" "$(utcnow)" "$1" >> "$LG/launch-events.log"
}
rec9o() { # rec9o <name> <commit id> [<ratio>]: the owner record of the fixture's figures (ratio 9.1 unless given)
  printf 'commit\t%s\t%s\nanswer\t136a\t%s\t%s\nfirst\tc\toutcome=Failed\tduration=00:00:21.5\twideMs=1830\tbaselineMs=201\tratio=%s\nrerun\tc-35c\toutcome=Passed\tduration=00:00:02.1\tcheck-step.rc=0\n' \
    "$2" "$CAND" "$TX9" "$TXS9" "${3:-9.1}" > "$S/b1/$1/stepc-owner.txt"
}
list9o() { { echo "# batch $(utcnow) selftest $1 owner record"; sha256sum "$S/b1/$1/stepc-owner.txt"; } >> "$CONT"; bash "$L" cont-record; }
CC9() { bash "$HERE/commit-candidate-v13.sh" "$S/b1/$1" "$CAND" "$C0" "$TR8" "$ROOT/msg8.txt" "${CCA[@]}"; }
mk9o c9o-ok 3c timing passed; rec9o c9o-ok 3c; list9o c9o-ok
t "9g 3c, a timing-only fail-then-pass and its listed record: the step loop passes, refused only at HEAD" 1 "$(rc_of CC9 c9o-ok)"
t "9g the reason is HEAD" yes "$(has "REFUSED HEAD is not $C0")"
t "9g step c by 136a's owner record, label c -> c-35c" yes "$(has '^step c: answer 136a.s owner record \(commit 3c\), label c -> c-35c$')"
t "9g c-35c stands for step c" yes "$(has '^step c: c-35c rc 0, hashes, env and exit line OK$')"
t "9g stepc_owner's OK line in commit-candidate.txt" yes "$(has '^stepc-owner OK commit 3c: ' "$S/b1/c9o-ok/commit-candidate.txt")"
t "9g the record is what lib-v13.sh stepc-owner-expect prints" 0 "$(bash "$L" stepc-owner-expect "$S/b1/c9o-ok" 3c > "$ROOT/expect9g.txt" || true; rc_of cmp -s "$ROOT/expect9g.txt" "$S/b1/c9o-ok/stepc-owner.txt")"
mk9o c9o-none 3c timing passed
t "9h no record: refused" 1 "$(rc_of CC9 c9o-none)"
t "9h by the missing-record branch" yes "$(has 'REFUSED step c: stepc-owner REFUSED: .*/c9o-none/stepc-owner.txt missing')"
mk9o c9o-unl 3c timing passed; rec9o c9o-unl 3c
t "9i a record not in the cont list: refused" 1 "$(rc_of CC9 c9o-unl)"
t "9i by the HASHCHECK branch" yes "$(has 'REFUSED step c: stepc-owner REFUSED: .*/c9o-unl/stepc-owner.txt: HASHCHECK FAIL')"
mk9o c9o-fig 3c timing passed; rec9o c9o-fig 3c 9.4; list9o c9o-fig
t "9j a listed record naming other figures: refused" 1 "$(rc_of CC9 c9o-fig)"
t "9j by the figures branch" yes "$(has 'REFUSED step c: stepc-owner REFUSED: .*/c9o-fig/stepc-owner.txt is not the owner record of this folder.s figures')"
mk9o c9o-late 3c timing passed
echo "$(date -u -d '-1 min' +%Y-%m-%dT%H:%M:%SZ) start c9o-late-d step=d out=$S/b1/c9o-late/d" >> "$LG/launch-events.log"
rec9o c9o-late 3c; list9o c9o-late
t "9k a record listed only after step d's first launch: refused" 1 "$(rc_of CC9 c9o-late)"
t "9k by the listing branch" yes "$(has 'REFUSED step c: stepc-owner REFUSED: .*/c9o-late/stepc-owner.txt was not in a recorded cont list by step d.s first launch')"
mk9o c9o-both 3c timing failed; rec9o c9o-both 3c; list9o c9o-both
t "9l both takings failed, a listed record: refused" 1 "$(rc_of CC9 c9o-both)"
t "9l by the both-failed branch" yes "$(has 'REFUSED step c: stepc-owner REFUSED: the 35c rerun did not pass .*: both takings failed')"
mk9o c9o-oth 3c other passed; rec9o c9o-oth 3c; list9o c9o-oth
t "9m another stop key, a listed record: refused" 1 "$(rc_of CC9 c9o-oth)"
t "9m by the stop-key branch" yes "$(has 'REFUSED step c: stepc-owner REFUSED: c/check-stops.tsv holds a stop key other than the timing test')"
mk9o c9o-3d 3d timing passed; rec9o c9o-3d 3d; list9o c9o-3d
t "9n commit 3d, a listed record: refused" 1 "$(rc_of CC9 c9o-3d)"
t "9n by the id branch (136a is 3c only)" yes "$(has 'REFUSED step c: stepc-owner REFUSED: commit 3d is not in STEPC_OWNER_IDS')"
mk9o c9o-3b 3b timing passed; echo "fail-then-pass-90a c -> c-35c" > "$S/b1/c9o-3b/c/STEPC.txt"; hashf "$S/b1/c9o-3b/c"
echo "STEPC fail-then-pass first=9.1 (1830/201) rerun=passed (00:00:02.1) (answer 90a, commit 3b; label map c -> c-35c)" > "$S/b1/c9o-3b/c-35c/STEPC.txt"; hashf "$S/b1/c9o-3b/c-35c"
echo "$(utcnow) exit c9o-3b-c rc=0" >> "$LG/launch-events.log"
t "9o 3b's 90a fail-then-pass needs no record: the step loop passes, refused only at HEAD" 1 "$(rc_of CC9 c9o-3b)"
t "9o the reason is HEAD" yes "$(has "REFUSED HEAD is not $C0")"
t "9o step c by 90a, as before" yes "$(has '^step c: answer 90a.s fail-then-pass \(commit 3b\), label c -> c-35c$')"
t "9p run-step reads no STEPC.txt (it only writes one): nothing holds d or e back after c's stop (v13 fix 11)" 0 "$(grep -E 'STEPC\.txt' "$HERE/run-step-v13.sh" | grep -vE '^[[:space:]]*#' | grep -cvE '> "\$(OUT|C35)/STEPC\.txt"' || true)"
# 9q-9s: steps a-c taken under the list fix 11 superseded (lib-v13.sh STEPC_OWNER_PRIOR_LIST until fix 13; since fix 13
# STEPC_OWNER_PRIOR_LIST_OF[3c]; written out here)
PRIOR9=c67f0b3d9b035e58a1a049848e50bb39ac560633858021096143fa33d2d90407
mk9o c9o-carry 3c timing passed "$PRIOR9"; rec9o c9o-carry 3c; list9o c9o-carry
t "9q 3c on the owner route, a-c under the superseded list: the step loop passes, refused only at HEAD" 1 "$(rc_of CC9 c9o-carry)"
t "9q the reason is HEAD" yes "$(has "REFUSED HEAD is not $C0")"
t "9q step a kept as taken under the superseded list" yes "$(has "^step a: taken under the v13 list $PRIOR9, which v13 fix 11 superseded")"
t "9q step c by 136a's owner record" yes "$(has '^step c: answer 136a.s owner record \(commit 3c\), label c -> c-35c$')"
mk9o c9o-xlist 3c timing passed 0000000000000000000000000000000000000000000000000000000000000000; rec9o c9o-xlist 3c; list9o c9o-xlist
t "9r 3c on the owner route, a-c under another list: refused" 1 "$(rc_of CC9 c9o-xlist)"
t "9r by the list check" yes "$(has 'REFUSED .*/c9o-xlist/a was taken under another v13 list')"
mk9o c9o-3bx 3b timing passed "$PRIOR9"; echo "fail-then-pass-90a c -> c-35c" > "$S/b1/c9o-3bx/c/STEPC.txt"; hashf "$S/b1/c9o-3bx/c"
echo "STEPC fail-then-pass first=9.1 (1830/201) rerun=passed (00:00:02.1) (answer 90a, commit 3b; label map c -> c-35c)" > "$S/b1/c9o-3bx/c-35c/STEPC.txt"; hashf "$S/b1/c9o-3bx/c-35c"
echo "$(utcnow) exit c9o-3bx-c rc=0" >> "$LG/launch-events.log"
t "9s 3b's 90a route, a-c under the superseded list: refused (the carry is the owner route's only)" 1 "$(rc_of CC9 c9o-3bx)"
t "9s by the list check" yes "$(has 'REFUSED .*/c9o-3bx/a was taken under another v13 list')"
# Close of v13 fix 11 (review M-1, M-3, M-4, S-1, S-2, S-4): 9t-9x, 9p2, 9p3. 9t: stepc_owner's branches no case reached
# before (2 and 3 by direct lib calls, which commit-candidate tests first; 5, 6 and 8 through commit-candidate; 9 by a
# direct call with another pin); 9u: a record naming another commit, a stop whose only key is another test; 9v: an exit
# rc 10 with 'stop' but check-step.rc 0; 9w: the carry is STEPC_OWNER_IDS' only; 9x (STEPS_ALL a b c d): step d's first
# launch found by out= in any spelling or by d's label, a d with no start line refused, d never under the carry.
mk9o c9o-nst 3c timing passed; rec9o c9o-nst 3c; list9o c9o-nst
echo continue > "$S/b1/c9o-nst/c/STEPC.txt"; hashf "$S/b1/c9o-nst/c"
t "9t1 c/STEPC.txt not 'stop': stepc_owner refuses (1)" 1 "$(rc_of bash "$L" stepc-owner "$S/b1/c9o-nst" 3c)"
t "9t1 by its branch" yes "$(has '^stepc-owner REFUSED: .*/c9o-nst/c/STEPC.txt does not read .stop.$')"
mk9o c9o-nrc 3c timing passed; rec9o c9o-nrc 3c; list9o c9o-nrc
echo 0 > "$S/b1/c9o-nrc/c/check-step.rc"; hashf "$S/b1/c9o-nrc/c"
t "9t2 c/check-step.rc not 10: stepc_owner refuses (1)" 1 "$(rc_of bash "$L" stepc-owner "$S/b1/c9o-nrc" 3c)"
t "9t2 by its branch" yes "$(has '^stepc-owner REFUSED: .*/c9o-nrc/c/check-step.rc is not 10$')"
mk9o c9o-tim 3c timing passed; rec9o c9o-tim 3c; list9o c9o-tim
printf 'timing %s outcome=Passed duration=00:00:21.5\ntimes wide=2000 wideMs=1830 baselineMs=201 baseline=500 ratio=9.1\n' "${TK##*|}" > "$S/b1/c9o-tim/c/timing.txt"; hashf "$S/b1/c9o-tim/c"
t "9t3 c/timing.txt without the failed taking, a listed record: refused" 1 "$(rc_of CC9 c9o-tim)"
t "9t3 by the first-taking branch" yes "$(has 'REFUSED step c: stepc-owner REFUSED: c/timing.txt does not hold the first taking')"
mk9o c9o-h35 3c timing passed; rec9o c9o-h35 3c; list9o c9o-h35
echo x >> "$S/b1/c9o-h35/c-35c/timing.txt"
t "9t4 c-35c not at its hashes, a listed record: refused" 1 "$(rc_of CC9 c9o-h35)"
t "9t4 by the c-35c hashes branch" yes "$(has 'REFUSED step c: stepc-owner REFUSED: .*/c9o-h35/c-35c/hashes.txt does not check')"
mk9o c9o-s35 3c timing passed; rec9o c9o-s35 3c; list9o c9o-s35
echo "STEPC fail-then-pass first=9.1 (1830/201) rerun=passed (00:00:02.1) outside 90a's scope (commit 3x): the 35c/73a stop" > "$S/b1/c9o-s35/c-35c/STEPC.txt"; hashf "$S/b1/c9o-s35/c-35c"
t "9t5 c-35c/STEPC.txt naming another commit, a listed record: refused" 1 "$(rc_of CC9 c9o-s35)"
t "9t5 by the c-35c STEPC branch" yes "$(has 'REFUSED step c: stepc-owner REFUSED: .*/c9o-s35/c-35c/STEPC.txt is not run-step.s fail-then-pass stop outside 90a for commit 3c')"
t "9t6 the dated text not at its pin: stepc_owner refuses (1)" 1 "$(rc_of bash -c '. "$1"; STEPC_OWNER_TEXT_SHA256_OF[3c]=0000000000000000000000000000000000000000000000000000000000000000; stepc_owner "$2" 3c' x "$L" "$S/b1/c9o-ok")"
t "9t6 by the pin branch" yes "$(has '^stepc-owner REFUSED: the dated text .* is not at its pinned sum 0{64}$')"
mk9o c9o-oid 3c timing passed; rec9o c9o-oid 3x; list9o c9o-oid
t "9u a listed record naming another commit: refused" 1 "$(rc_of CC9 c9o-oid)"
t "9u by the figures branch" yes "$(has 'REFUSED step c: stepc-owner REFUSED: .*/c9o-oid/stepc-owner.txt is not the owner record of this folder.s figures')"
mk9o c9o-ono 3c timing passed; rec9o c9o-ono 3c; list9o c9o-ono
printf 'c|P|N.C.Other\tref\t%s\t%s\n' "['Passed']" "['Failed']" > "$S/b1/c9o-ono/c/check-stops.tsv"; hashf "$S/b1/c9o-ono/c"
t "9u2 a stop whose only key is another test, a listed record: refused" 1 "$(rc_of CC9 c9o-ono)"
t "9u2 by the stop-key branch" yes "$(has 'REFUSED step c: stepc-owner REFUSED: c/check-stops.tsv holds a stop key other than the timing test')"
mk9o c9o-rc0 3c timing passed; rec9o c9o-rc0 3c; list9o c9o-rc0
echo 0 > "$S/b1/c9o-rc0/c/check-step.rc"; echo "SUMMARY c stop=0 note=0 rows=1 rc=0" > "$S/b1/c9o-rc0/c/check-step.txt"; hashf "$S/b1/c9o-rc0/c"
t "9v step c's run exit rc 10 with 'stop' but check-step.rc 0: refused" 1 "$(rc_of CC9 c9o-rc0)"
t "9v by the exit-line check" yes "$(has 'REFUSED launch-events.log.s last exit line for c9o-rc0-c is not rc=0')"
mk9o c9o-3dx 3d timing passed "$PRIOR9"; rec9o c9o-3dx 3d; list9o c9o-3dx
t "9w commit 3d on the owner route, a-c under the superseded list: refused" 1 "$(rc_of CC9 c9o-3dx)"
t "9w at step a, by the list check (the carry is STEPC_OWNER_IDS' only)" yes "$(has 'REFUSED .*/c9o-3dx/a was taken under another v13 list')"
mk9d() { # mk9d <name> <commit id> <d's list>: a step d at rc 0 in $S/b1/<name> and its exit line (no start line)
  local cd=$S/b1/$1
  mkdir -p "$cd/d"; echo "commit $CAND" > "$cd/d/archive.txt"; echo 0 > "$cd/d/check-step.rc"
  echo "SUMMARY d stop=0 note=0 rows=1 rc=0" > "$cd/d/check-step.txt"
  printf 'label=%s-d step=d commit=%s out=%s tree=x reference-mode=0\nB1_LIST_SHA256=%s\nA3_PREV=ref\ncommit id %s from %s\n' \
    "$1" "$CAND" "$cd/d" "$3" "$2" "$cd/commit-id.txt" > "$cd/d/env.txt"
  hashf "$cd/d"; echo "$(utcnow) exit $1-d rc=0" >> "$LG/launch-events.log"
}
export SELFTEST_STEPS_ALL_ENV="a b c d"   # step d is a known step only when STEPS_ALL names it (9x)
mk9o c9o-dok 3c timing passed; rec9o c9o-dok 3c; list9o c9o-dok
T9X=$(utcnow); echo "$T9X start c9o-dok-d step=d out=$S/b1/c9o-dok/d" >> "$LG/launch-events.log"; mk9d c9o-dok 3c "$B1_LIST_SHA256"
t "9x1 3c, its record listed before step d's start line: the step loop passes a-d, refused only at HEAD" 1 "$(rc_of CC9 c9o-dok)"
t "9x1 the reason is HEAD" yes "$(has "REFUSED HEAD is not $C0")"
t "9x1 stepc_owner's limit is step d's start line" yes "$(has "^stepc-owner OK commit 3c: .* \(limit $T9X\); label c -> c-35c$")"
t "9x1 step d passes under the current list" yes "$(has '^step d: d rc 0, hashes, env and exit line OK$')"
t "9x1 step d takes no carry" no "$(has '^step d: taken under the v13 list')"
mk9o c9o-dpr 3c timing passed "$PRIOR9"; rec9o c9o-dpr 3c; list9o c9o-dpr
echo "$(utcnow) start c9o-dpr-d step=d out=$S/b1/c9o-dpr/d" >> "$LG/launch-events.log"; mk9d c9o-dpr 3c "$PRIOR9"
t "9x2 step d under the superseded list (a-c under it too): refused" 1 "$(rc_of CC9 c9o-dpr)"
t "9x2 at step d, by the list check (the carry is a-c's only)" yes "$(has 'REFUSED .*/c9o-dpr/d was taken under another v13 list')"
mk9o c9o-dsl 3c timing passed
echo "$(date -u -d '-1 min' +%Y-%m-%dT%H:%M:%SZ) start x9-d step=d out=$S/b1/c9o-dsl/d/" >> "$LG/launch-events.log"; mk9d c9o-dsl 3c "$B1_LIST_SHA256"
rec9o c9o-dsl 3c; list9o c9o-dsl
t "9x3 a record listed after a d start line spelled .../d/ under another label: refused" 1 "$(rc_of CC9 c9o-dsl)"
t "9x3 by the listing branch" yes "$(has 'REFUSED step c: stepc-owner REFUSED: .*/c9o-dsl/stepc-owner.txt was not in a recorded cont list by step d.s first launch')"
mk9o c9o-dlb 3c timing passed
echo "$(date -u -d '-1 min' +%Y-%m-%dT%H:%M:%SZ) start c9o-dlb-d step=d out=$S/b1/c9o-dlb-elsewhere/d" >> "$LG/launch-events.log"; mk9d c9o-dlb 3c "$B1_LIST_SHA256"
rec9o c9o-dlb 3c; list9o c9o-dlb
t "9x4 a record listed after a start line found by d's label alone: refused" 1 "$(rc_of CC9 c9o-dlb)"
t "9x4 by the listing branch" yes "$(has 'REFUSED step c: stepc-owner REFUSED: .*/c9o-dlb/stepc-owner.txt was not in a recorded cont list by step d.s first launch')"
mk9o c9o-dns 3c timing passed; rec9o c9o-dns 3c; list9o c9o-dns; mk9d c9o-dns 3c "$B1_LIST_SHA256"
t "9x5 a step d with no start line: refused" 1 "$(rc_of CC9 c9o-dns)"
t "9x5 step d's first launch cannot be read" yes "$(has 'REFUSED step c: .*/c9o-dns/d exists but launch-events.log holds no start line for it')"
unset SELFTEST_STEPS_ALL_ENV
t "9p2 every STEPC.txt mention outside run-step's comments is one of its writes" yes "$([ "$(grep -vE '^[[:space:]]*#' "$HERE/run-step-v13.sh" | grep -oE 'STEPC\.txt' | wc -l)" = "$(grep -vE '^[[:space:]]*#' "$HERE/run-step-v13.sh" | grep -oE '> "\$(OUT|C35)/STEPC\.txt"' | wc -l)" ] && echo yes || echo no)"
t "9p3 launch, prestart, wrap and run-v13 name no STEPC.txt" 0 "$(cat "$HERE/launch-v13.sh" "$HERE/prestart-v13.sh" "$HERE/wrap-v13.sh" "$HERE/run-v13.sh" | grep -c 'STEPC\.txt' || true)"
# v13 fix 13 (2026-12-16, answer 147a, ruling (lxxxviii)): lib-v13.sh's per-commit owner table (stepc_owner_row: 3c 136a,
# 3e 147a). 9y0: the table; 9y1-9y2: 3e's owner route by 147a's record, and its a-c carried under its prior list ce7bddb5
# with d under the current list; 9y3-9y8: 3e's refusals, each by its own branch (an answer other than the table's is its
# own branch); 9y9: 3d, 3f and 3g with a valid-looking 147a record (ids outside the table); 9y10-9y12: the carry is per
# commit (3e under 3c's prior list or another list, 3c under 3e's prior list: refused at a); 9y13: 147a's pin; 9y14: 3c
# with 147a's record. 9g-9x above are 3c's cases, unchanged but 9t6's override, which names the table's map.
TX9E=$V13DIR/docs/stepc-owner-147a-2026-12-16.md; TXS9E=$(sha256sum "$TX9E" | cut -d' ' -f1)
PRIOR9E=ce7bddb5eb0c72d02c10631b6e7e4325b0c71aea6d160720e925df9c9f81f1bc
rec9e() { # rec9e <name> <commit id> [<ratio> [<answer> <text> <sum>]]: the owner record of the fixture's figures, 147a's by default
  printf 'commit\t%s\t%s\nanswer\t%s\t%s\t%s\nfirst\tc\toutcome=Failed\tduration=00:00:21.5\twideMs=1830\tbaselineMs=201\tratio=%s\nrerun\tc-35c\toutcome=Passed\tduration=00:00:02.1\tcheck-step.rc=0\n' \
    "$2" "$CAND" "${4:-147a}" "${5:-$TX9E}" "${6:-$TXS9E}" "${3:-9.1}" > "$S/b1/$1/stepc-owner.txt"
}
t "9y0 the table's ids: 3c and 3e, in that order (then 4a 4b 4c 4d, v13 fix 15, 170a)" "3c 3e 4a 4b 4c 4d" "$(bash -c '. "$1"; printf "%s\n" "$STEPC_OWNER_IDS"' x "$L" || true)"
t "9y0 3c's row is fix 11's (136a, its text and pin, c67f0b3d, fix 11, (lxxvii))" "136a $TX9 $TXS9 $PRIOR9 11 (lxxvii)" "$(bash -c '. "$1"; printf "%s %s %s %s %s %s\n" "${STEPC_OWNER_ANSWER_OF[3c]}" "${STEPC_OWNER_TEXT_OF[3c]}" "${STEPC_OWNER_TEXT_SHA256_OF[3c]}" "${STEPC_OWNER_PRIOR_LIST_OF[3c]}" "${STEPC_OWNER_FIX_OF[3c]}" "${STEPC_OWNER_RULING_OF[3c]}"' x "$L" || true)"
mk9o c9e-ok 3e timing passed; rec9e c9e-ok 3e; list9o c9e-ok
t "9y1 3e, a timing-only fail-then-pass and its listed 147a record: the step loop passes, refused only at HEAD" 1 "$(rc_of CC9 c9e-ok)"
t "9y1 the reason is HEAD" yes "$(has "REFUSED HEAD is not $C0")"
t "9y1 step c by 147a's owner record, label c -> c-35c" yes "$(has '^step c: answer 147a.s owner record \(commit 3e\), label c -> c-35c$')"
t "9y1 c-35c stands for step c" yes "$(has '^step c: c-35c rc 0, hashes, env and exit line OK$')"
t "9y1 stepc_owner's OK line names 147a's text at its pin" yes "$(has "^stepc-owner OK commit 3e: answer 147a \($TX9E $TXS9E\); " "$S/b1/c9e-ok/commit-candidate.txt")"
t "9y1 the record is what lib-v13.sh stepc-owner-expect prints for 3e" 0 "$(bash "$L" stepc-owner-expect "$S/b1/c9e-ok" 3e > "$ROOT/expect9y.txt" || true; rc_of cmp -s "$ROOT/expect9y.txt" "$S/b1/c9e-ok/stepc-owner.txt")"
export SELFTEST_STEPS_ALL_ENV="a b c d"
mk9o c9e-dok 3e timing passed "$PRIOR9E"; rec9e c9e-dok 3e; list9o c9e-dok
T9Y=$(utcnow); echo "$T9Y start c9e-dok-d step=d out=$S/b1/c9e-dok/d" >> "$LG/launch-events.log"; mk9d c9e-dok 3e "$B1_LIST_SHA256"
t "9y2 3e, a-c under its prior list ce7bddb5, the record listed, then d under the current list: the step loop passes a-d, refused only at HEAD" 1 "$(rc_of CC9 c9e-dok)"
t "9y2 the reason is HEAD" yes "$(has "REFUSED HEAD is not $C0")"
t "9y2 step a kept as taken under 3e's prior list (fix 13, 147a, (lxxxviii))" yes "$(has "^step a: taken under the v13 list $PRIOR9E, which v13 fix 13 superseded; kept as taken \(answer 147a, ruling \(lxxxviii\)\)$")"
t "9y2 stepc_owner's limit is step d's start line" yes "$(has "^stepc-owner OK commit 3e: .* \(limit $T9Y\); label c -> c-35c$")"
t "9y2 step d passes under the current list and takes no carry" "yes no" "$(has '^step d: d rc 0, hashes, env and exit line OK$') $(has '^step d: taken under the v13 list')"
unset SELFTEST_STEPS_ALL_ENV
mk9o c9e-none 3e timing passed
t "9y3 3e, no record: refused" 1 "$(rc_of CC9 c9e-none)"
t "9y3 by the missing-record branch, naming 147a" yes "$(has 'REFUSED step c: stepc-owner REFUSED: .*/c9e-none/stepc-owner.txt missing \(answer 147a.s owner record')"
mk9o c9e-unl 3e timing passed; rec9e c9e-unl 3e
t "9y4 3e, a record not in the cont list: refused" 1 "$(rc_of CC9 c9e-unl)"
t "9y4 by the HASHCHECK branch" yes "$(has 'REFUSED step c: stepc-owner REFUSED: .*/c9e-unl/stepc-owner.txt: HASHCHECK FAIL')"
mk9o c9e-fig 3e timing passed; rec9e c9e-fig 3e 9.4; list9o c9e-fig
t "9y5 3e, a listed record naming other figures: refused" 1 "$(rc_of CC9 c9e-fig)"
t "9y5 by the figures branch" yes "$(has 'REFUSED step c: stepc-owner REFUSED: .*/c9e-fig/stepc-owner.txt is not the owner record of this folder.s figures')"
mk9o c9e-136 3e timing passed; rec9e c9e-136 3e 9.1 136a "$TX9" "$TXS9"; list9o c9e-136
t "9y6 3e, a listed record naming answer 136a (3c's) instead of 147a: refused" 1 "$(rc_of CC9 c9e-136)"
t "9y6 by the answer branch" yes "$(has 'REFUSED step c: stepc-owner REFUSED: .*/c9e-136/stepc-owner.txt names answer 136a, not answer 147a, the table.s for commit 3e')"
mk9o c9e-both 3e timing failed; rec9e c9e-both 3e; list9o c9e-both
t "9y7 3e, both takings failed, a listed record: refused" 1 "$(rc_of CC9 c9e-both)"
t "9y7 by the both-failed branch, naming 147a" yes "$(has 'REFUSED step c: stepc-owner REFUSED: the 35c rerun did not pass .*: both takings failed, a stop \(147a: both failing still stops\)')"
mk9o c9e-oth 3e other passed; rec9e c9e-oth 3e; list9o c9e-oth
t "9y8 3e, another stop key, a listed record: refused" 1 "$(rc_of CC9 c9e-oth)"
t "9y8 by the stop-key branch" yes "$(has 'REFUSED step c: stepc-owner REFUSED: c/check-stops.tsv holds a stop key other than the timing test')"
for x9 in 3d 3f 3g; do
  mk9o "c9e-x$x9" "$x9" timing passed; rec9e "c9e-x$x9" "$x9"; list9o "c9e-x$x9"
  t "9y9 commit $x9, a valid-looking listed 147a record: refused" 1 "$(rc_of CC9 "c9e-x$x9")"
  t "9y9 commit $x9 by the id branch, naming the table" yes "$(has "REFUSED step c: stepc-owner REFUSED: commit $x9 is not in STEPC_OWNER_IDS \(3c 3e 4a 4b 4c 4d;")"
done
mk9o c9e-p3c 3e timing passed "$PRIOR9"; rec9e c9e-p3c 3e; list9o c9e-p3c
t "9y10 3e on the owner route, a-c under 3c's prior list c67f0b3d: refused" 1 "$(rc_of CC9 c9e-p3c)"
t "9y10 at step a, by the list check (3e's carry is ce7bddb5 only)" yes "$(has 'REFUSED .*/c9e-p3c/a was taken under another v13 list')"
mk9o c9e-x0 3e timing passed 0000000000000000000000000000000000000000000000000000000000000000; rec9e c9e-x0 3e; list9o c9e-x0
t "9y11 3e on the owner route, a-c under another list: refused" 1 "$(rc_of CC9 c9e-x0)"
t "9y11 at step a, by the list check" yes "$(has 'REFUSED .*/c9e-x0/a was taken under another v13 list')"
mk9o c9o-p3e 3c timing passed "$PRIOR9E"; rec9o c9o-p3e 3c; list9o c9o-p3e
t "9y12 3c on the owner route, a-c under 3e's prior list ce7bddb5: refused" 1 "$(rc_of CC9 c9o-p3e)"
t "9y12 at step a, by the list check (3c's carry is c67f0b3d only)" yes "$(has 'REFUSED .*/c9o-p3e/a was taken under another v13 list')"
t "9y13 3e's dated text not at its pin: stepc_owner refuses (1)" 1 "$(rc_of bash -c '. "$1"; STEPC_OWNER_TEXT_SHA256_OF[3e]=0000000000000000000000000000000000000000000000000000000000000000; stepc_owner "$2" 3e' x "$L" "$S/b1/c9e-ok")"
t "9y13 by the pin branch, naming 147a's text" yes "$(has '^stepc-owner REFUSED: the dated text .*/stepc-owner-147a-2026-12-16\.md is not at its pinned sum 0{64}$')"
mk9o c9o-147 3c timing passed; rec9e c9o-147 3c; list9o c9o-147
t "9y14 3c, a listed record naming answer 147a (3e's): refused" 1 "$(rc_of CC9 c9o-147)"
t "9y14 by the answer branch" yes "$(has 'REFUSED step c: stepc-owner REFUSED: .*/c9o-147/stepc-owner.txt names answer 147a, not answer 136a, the table.s for commit 3c')"
# Close of v13 fix 13 (review S-2, M-3): 9y15 stepc_owner_expect's refusal of an id outside the table; 9y16 and 9y17 3e's
# record listed after step d's start line (9x3's form) and naming another commit (9u's form)
t "9y15 stepc-owner-expect for an id outside the table (3d): rc 2" 2 "$(rc_of bash "$L" stepc-owner-expect "$S/b1/c9e-x3d" 3d)"
t "9y15 by its id line, naming the table" yes "$(has '^stepc-owner-expect: commit 3d is not in STEPC_OWNER_IDS \(3c 3e 4a 4b 4c 4d\)$')"
t "9y15 that line only (no record printed)" 1 "$(grep -c . "$LAST" || true)"
export SELFTEST_STEPS_ALL_ENV="a b c d"
mk9o c9e-dsl 3e timing passed "$PRIOR9E"
echo "$(date -u -d '-1 min' +%Y-%m-%dT%H:%M:%SZ) start c9e-dsl-d step=d out=$S/b1/c9e-dsl/d" >> "$LG/launch-events.log"; mk9d c9e-dsl 3e "$B1_LIST_SHA256"
rec9e c9e-dsl 3e; list9o c9e-dsl
t "9y16 3e, its record listed after step d's start line: refused" 1 "$(rc_of CC9 c9e-dsl)"
t "9y16 by the listing branch" yes "$(has 'REFUSED step c: stepc-owner REFUSED: .*/c9e-dsl/stepc-owner.txt was not in a recorded cont list by step d.s first launch')"
unset SELFTEST_STEPS_ALL_ENV
mk9o c9e-oid 3e timing passed; rec9e c9e-oid 3x; list9o c9e-oid
t "9y17 3e, a listed record naming another commit: refused" 1 "$(rc_of CC9 c9e-oid)"
t "9y17 by the figures branch" yes "$(has 'REFUSED step c: stepc-owner REFUSED: .*/c9e-oid/stepc-owner.txt is not the owner record of this folder.s figures')"
# 9z (v13 fix 15, 2026-12-18, answer 170a, ruling (cvii)): rows 4a, 4b, 4c and 4d of the per-commit owner table, each
# 170a, docs/stepc-owner-170a-2026-12-18.md at its pin, prior list '-' (no carry: a lettered commit's seven steps run
# under one list). 9z0 the rows; 9z1 4a by a listed 170a record (c -> c-35c) and the record stepc-owner-expect prints;
# 9z2 4b, 4c and 4d likewise; 9z3-9z8 4a's refusals, each by its own branch; 9z9 4 (not made, 165a) and 5 with a
# valid-looking 170a record, by the id branch; 9z10 4a's a-c under another list on the owner route, refused at a.
TX9Z=$V13DIR/docs/stepc-owner-170a-2026-12-18.md; TXS9Z=$(sha256sum "$TX9Z" | cut -d' ' -f1)
t "9z0 rows 4a, 4b, 4c and 4d: 170a, its text at its pin, prior list '-', fix 15, (cvii)" "$(for x in 4a 4b 4c 4d; do printf '%s 170a %s %s - 15 (cvii);' "$x" "$TX9Z" "$TXS9Z"; done)" "$(bash -c '. "$1"; for x in 4a 4b 4c 4d; do printf "%s %s %s %s %s %s %s;" "$x" "${STEPC_OWNER_ANSWER_OF[$x]:-}" "${STEPC_OWNER_TEXT_OF[$x]:-}" "${STEPC_OWNER_TEXT_SHA256_OF[$x]:-}" "${STEPC_OWNER_PRIOR_LIST_OF[$x]:-}" "${STEPC_OWNER_FIX_OF[$x]:-}" "${STEPC_OWNER_RULING_OF[$x]:-}"; done' x "$L" || true)"
mk9o c9z-ok 4a timing passed; rec9e c9z-ok 4a 9.1 170a "$TX9Z" "$TXS9Z"; list9o c9z-ok
t "9z1 4a, a timing-only fail-then-pass and its listed 170a record: refused only at HEAD, step c by 170a's record (c -> c-35c), the OK line naming the text at its pin" "1 yes yes yes" "$(rc_of CC9 c9z-ok) $(has "REFUSED HEAD is not $C0") $(has '^step c: answer 170a.s owner record \(commit 4a\), label c -> c-35c$') $(has "^stepc-owner OK commit 4a: answer 170a \($TX9Z $TXS9Z\); " "$S/b1/c9z-ok/commit-candidate.txt")"
t "9z1 the record is what lib-v13.sh stepc-owner-expect prints for 4a" 0 "$(bash "$L" stepc-owner-expect "$S/b1/c9z-ok" 4a > "$ROOT/expect9z.txt" || true; rc_of cmp -s "$ROOT/expect9z.txt" "$S/b1/c9z-ok/stepc-owner.txt")"
for x9 in 4b 4c 4d; do
  mk9o "c9z-$x9" "$x9" timing passed; rec9e "c9z-$x9" "$x9" 9.1 170a "$TX9Z" "$TXS9Z"; list9o "c9z-$x9"
  t "9z2 $x9 likewise by its listed 170a record: refused only at HEAD, label c -> c-35c" "1 yes yes" "$(rc_of CC9 "c9z-$x9") $(has "REFUSED HEAD is not $C0") $(has "^step c: answer 170a.s owner record \(commit $x9\), label c -> c-35c$")"
done
mk9o c9z-none 4a timing passed
t "9z3 4a, no record: refused by the missing-record branch, naming 170a" "1 yes" "$(rc_of CC9 c9z-none) $(has 'REFUSED step c: stepc-owner REFUSED: .*/c9z-none/stepc-owner.txt missing \(answer 170a.s owner record')"
mk9o c9z-unl 4a timing passed; rec9e c9z-unl 4a 9.1 170a "$TX9Z" "$TXS9Z"
t "9z4 4a, a 170a record not in the cont list: refused by the HASHCHECK branch" "1 yes" "$(rc_of CC9 c9z-unl) $(has 'REFUSED step c: stepc-owner REFUSED: .*/c9z-unl/stepc-owner.txt: HASHCHECK FAIL')"
mk9o c9z-fig 4a timing passed; rec9e c9z-fig 4a 9.4 170a "$TX9Z" "$TXS9Z"; list9o c9z-fig
t "9z5 4a, a listed 170a record naming other figures: refused by the figures branch" "1 yes" "$(rc_of CC9 c9z-fig) $(has 'REFUSED step c: stepc-owner REFUSED: .*/c9z-fig/stepc-owner.txt is not the owner record of this folder.s figures')"
mk9o c9z-147 4a timing passed; rec9e c9z-147 4a; list9o c9z-147
t "9z6 4a, a listed record naming answer 147a (3e's): refused by the answer branch" "1 yes" "$(rc_of CC9 c9z-147) $(has 'REFUSED step c: stepc-owner REFUSED: .*/c9z-147/stepc-owner.txt names answer 147a, not answer 170a, the table.s for commit 4a')"
mk9o c9z-both 4a timing failed; rec9e c9z-both 4a 9.1 170a "$TX9Z" "$TXS9Z"; list9o c9z-both
t "9z7 4a, both takings failed, a listed 170a record: refused by the both-failed branch, naming 170a" "1 yes" "$(rc_of CC9 c9z-both) $(has 'REFUSED step c: stepc-owner REFUSED: the 35c rerun did not pass .*: both takings failed, a stop \(170a: both failing still stops\)')"
mk9o c9z-oth 4a other passed; rec9e c9z-oth 4a 9.1 170a "$TX9Z" "$TXS9Z"; list9o c9z-oth
t "9z8 4a, another stop key, a listed 170a record: refused by the stop-key branch" "1 yes" "$(rc_of CC9 c9z-oth) $(has 'REFUSED step c: stepc-owner REFUSED: c/check-stops.tsv holds a stop key other than the timing test')"
for x9 in 4 5; do
  mk9o "c9z-x$x9" "$x9" timing passed; rec9e "c9z-x$x9" "$x9" 9.1 170a "$TX9Z" "$TXS9Z"; list9o "c9z-x$x9"
  t "9z9 commit $x9, a valid-looking listed 170a record: refused by the id branch, naming the table" "1 yes" "$(rc_of CC9 "c9z-x$x9") $(has "REFUSED step c: stepc-owner REFUSED: commit $x9 is not in STEPC_OWNER_IDS \(3c 3e 4a 4b 4c 4d;")"
done
mk9o c9z-pl 4a timing passed 0000000000000000000000000000000000000000000000000000000000000000; rec9e c9z-pl 4a 9.1 170a "$TX9Z" "$TXS9Z"; list9o c9z-pl
t "9z10 4a on the owner route, a-c under another list: refused at step a, by the list check (prior list '-', no carry)" "1 yes" "$(rc_of CC9 c9z-pl) $(has 'REFUSED .*/c9z-pl/a was taken under another v13 list')"

echo "== 16. run-step to its end under wrap (fake dotnet, fixture trx)"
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
ADM = "Broiler.JavaScript.Compiler.Tests.PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype"
def scenario(name, timing, rerun=None, adm=(ADM, "Passed", "00:00:01", "")):
    d = os.path.join(root, name)
    trx(os.path.join(d, "Broiler.JavaScript.Compiler.Tests.trx"), [timing, ("N.C.T1", "Passed", "00:00:01", ""), adm])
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
scenario("adm", P, adm=(ADM, "Failed", "00:00:01", "Broiler.JavaScript.Runtime.JSException : &apos;super&apos; keyword unexpected here"))
PY
export SELFTEST_STOP_AFTER_HEAD_ENV=0
echo 20000 > "$ROOT/fake/df-home"; echo 1000 > "$ROOT/fake/df-shm"; echo 0 > "$ROOT/fake/build-fails"
bash "$HERE/cleanup-v13.sh" > /dev/null
WR() { local lab=$1 st=$2 c=$3 o=$4; rc_of bash "$HERE/wrap-v13.sh" "$lab" "$o" bash "$HERE/run-step-v13.sh" "$lab" "$st" "$c" "$o"; }
# answer 93a's dated one-row list, listed in a cont list recorded before RB-4's first HELD (commit 1's step c needs it)
SL=$S/b1/notes/dated/stepc-admit-2026-12-11.tsv; mkdir -p "$(dirname "$SL")"
{ printf 'commit\tstep\tkey\treference answer\tanswer\tmessage\tsource\n'
  printf '1\tc\t%s\t%s\t%s\t%s\t%s\n' 'c|Broiler.JavaScript.Compiler.Tests|Broiler.JavaScript.Compiler.Tests.PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype' \
    "exact:['Passed']" "exact:['Failed']" "glob:*'super' keyword unexpected here*" 'dated 2026-12-11 (fixture), answer 93a'; } > "$SL"
{ echo "# batch $(utcnow) selftest 93a step-c list"; sha256sum "$SL"; } >> "$CONT"
echo "$(date -u -d '-12 min' +%Y-%m-%dT%H:%M:%SZ) $(sha256sum "$CONT" | cut -d' ' -f1) $(stat -c %s "$CONT") 0" >> "$LG/cont-recorded.txt"
echo "$(date -u -d '-10 min' +%Y-%m-%dT%H:%M:%SZ) lock ref-a HELD" >> "$LG/gate.log"
idfile() { mkdir -p "$S/b1/$1"; printf '%s\t%s\n' "$2" "$3" > "$S/b1/$1/commit-id.txt"; { echo "# batch $(utcnow) selftest $1"; sha256sum "$S/b1/$1/commit-id.txt"; } >> "$CONT"; }
echo pass > "$ROOT/fake/scenario"
# 16a5 (v13 fix 15, ruling (cvii)(4)): the reference's step c below runs with BROILER_JS_SHARED_JOIN=check in the caller's
# environment; run-step's build and dotnet test (lib-v13.sh dotnet_env) must not see it (16a5, after 16a4).
export BROILER_JS_SHARED_JOIN=check
t "16a the reference's step c to its end (rc 0)" 0 "$(WR ref-c c "$C1" "$S/ref/c")"
t "16a its hashes.txt checks after wrap" 0 "$(cd "$S/ref/c" && rc_of sha256sum -c --quiet hashes.txt)"
t "16a hashes.txt covers disk.log, watchdog.txt and the exit file" 3 "$(grep -cE '  \./logs/(disk\.log|watchdog\.txt|ref-c\.exit\.txt)$' "$S/ref/c/hashes.txt")"
# the dotnet environment (spec 1.2 item 4, 4.2): run-step's build, stop-servers (2h, label L5) and the machine record's
# sdk line (the last --version call: ref-c's machine-after) carry the same assignments, the label's folder apart
EB=$ROOT/env-build-ref-c.txt; cp "$ROOT/fake/env-build.txt" "$EB" 2>/dev/null || : > "$EB"
EV=$ROOT/env-version-ref-c.txt; cp "$ROOT/fake/env-version.txt" "$EV" 2>/dev/null || : > "$EV"
dnv() { grep -E '^((DOTNET_[A-Z_]+|MSBUILD[A-Z_]*|UseSharedCompilation|NUGET_[A-Z_]+|TMPDIR|TMP|TEMP|TZ|PATH1)=|name |others )' "$1" | sed "s|/\.tmp-$2|/.tmp-<label>|g" | LC_ALL=C sort; }
t "16a2 run-step's build ran in the dotnet environment of its label" yes "$(xl "TMPDIR=$ROOT/build/.tmp-ref-c" "$EB")"
t "16a2 run-step's build and stop-servers' shutdown: one environment (label apart)" yes "$([ -s "$EB" ] && [ -s "$E5" ] && [ "$(dnv "$EB" ref-c)" = "$(dnv "$E5" L5)" ] && echo yes || echo no)"
t "16a3 the machine record's sdk line read in the same environment" yes "$([ -s "$EV" ] && [ "$(dnv "$EV" ref-c)" = "$(dnv "$E5" L5)" ] && echo yes || echo no)"
t "16a3 machine-before.txt's sdk line" yes "$(has '^sdk: 10\.0\.100-selftest$' "$S/ref/c/logs/machine-before.txt")"
t "16a4 run-step's build: TMP and TEMP equal TMPDIR" 2 "$(grep -cxF -e "TMP=$ROOT/build/.tmp-ref-c" -e "TEMP=$ROOT/build/.tmp-ref-c" "$EB")"
t "16a4 run-step's build: the planted token-named variable is absent (its name)" no "$(has '^name FAKE_TEST_TOKEN$' "$EB")"
t "16a4 run-step's build: no variable outside dotnet_env's allowlist (count)" yes "$(xl 'others 0' "$EB")"
t "16a4 run-step's dotnet test: the planted name absent, TMP and TEMP the label's folder" yes "$(f=$ROOT/fake/env-test.txt; [ -s "$f" ] && ! grep -qx 'name FAKE_TEST_TOKEN' "$f" && grep -qxF "TMP=$ROOT/build/.tmp-ref-c" "$f" && grep -qxF "TEMP=$ROOT/build/.tmp-ref-c" "$f" && grep -qx 'others 0' "$f" && echo yes || echo no)"
t "16a5 the caller's BROILER_JS_SHARED_JOIN=check reached neither run-step's build nor its dotnet test (records present, its name absent)" "yes no no" "$([ -s "$EB" ] && [ -s "$ROOT/fake/env-test.txt" ] && echo yes || echo no) $(has '^name BROILER_JS_SHARED_JOIN$' "$EB") $(has '^name BROILER_JS_SHARED_JOIN$' "$ROOT/fake/env-test.txt")"
unset BROILER_JS_SHARED_JOIN
bash "$HERE/cleanup-v13.sh" > /dev/null
unset SELFTEST_STOP_AFTER_HEAD_ENV   # v13 fix 15 harness: sections 26-28 run without section 16 head export, as in fix 14 harness
echo "== 26. v13 fix 8 (answer 125a): commit 3a's 29 step-d snippet rows admitted against the reference; RB-6c's 58 real STOP lines"
# The real rows, copied as fixtures on 2026-12-14 (v13 fix 8), each held to its recorded sum below:
# - SNIP26: the 30 snippet outputs of b1/c3a/d/snippets (c3a-d, o3a-r4 5f29310f): 125a's 29 and the unmoved control
#   3a-06-y04-h-plain; one line each, the name, a TAB, the output with each line end written as the two characters \n;
# - ROWS26: their 60 rows.tsv lines, verbatim: 30 of $REF/d/rows.tsv (byte-equal to b1/c2r/d/rows.tsv's, commit 2), then
#   30 of b1/c3a/d/rows.tsv;
# - STOP26: the 58 STOP lines of b1/c3a/d/check-step.txt (29 against the reference, 29 against commit 2), verbatim.
# 26a-26b: the fixtures are the real rows; 26b: the list without 125a's rows (the pre-fix list) with an allow file naming
# the 29 gives exactly the 58 real STOP lines (98a: an allow row alone admits nothing); 26c: the real list holds exactly
# 125a's 29 d|snippet rows, exact on both sides (no glob), its last 29 lines, at the real answers; 26d: under the real
# list and that allow file, rc 0 and 58 NOTEs (29 by the 125a rows against the reference, 29 allowed against the previous
# commit), the unmoved control no line; 26e: another output at one of the 29 (3a-24 with an abort's exit) still stops on
# both sides; 26f: a snippet outside the 29 that moves still stops on both sides; 26g: the rows read no commit id: with no
# allow row for them (a commit before 3a, as commit 2's allow file) the 29 still stop against the previous commit, and with
# --prev-is-ref (commit 1's form; commits 1, 1a and 2 are made, none is retaken under this list) they are NOTEs; 26h:
# mk-admit's dated_125a() on a copy of the real dated text gives the real list's last 29 lines, and a text one byte off is
# refused by its sum.
F26=$ROOT/f26; mkdir -p "$F26"
cat > "$F26/snip26.tsv" <<'SNIP26'
3a-01-y04	3a-01-y04 => function:function\n# exit=0\n
3a-02-y04-indirect	3a-02-y04-indirect => function:function\n# exit=0\n
3a-03-y04-direct-top	3a-03-y04-direct-top => function:function\n# exit=0\n
3a-04-y04-args	3a-04-y04-args => function:function\n# exit=0\n
3a-05-y04-outer-reads	3a-05-y04-outer-reads => object|function:function\n# exit=0\n
3a-06-y04-h-plain	3a-06-y04-h-plain => function:function\n# exit=0\n
3a-07-y04-eval-in-h	3a-07-y04-eval-in-h => function:function\n# exit=0\n
3a-08-y04-g-no-eval	3a-08-y04-g-no-eval => function:function\n# exit=0\n
3a-11-arrow-write-before	3a-11-arrow-write-before => function|number\n# exit=0\n
3a-12-nonsimple-param-closure	3a-12-nonsimple-param-closure => object|function\n# exit=0\n
3a-13-arrow-before-after	3a-13-arrow-before-after => object|function\n# exit=0\n
3a-15-escape-closure	3a-15-escape-closure => object\n# exit=0\n
3a-16-arrow-eval-var-local	3a-16-arrow-eval-var-local => 2:1\n# exit=0\n
3a-17-arrow-eval-arguments	3a-17-arrow-eval-arguments => number:object\n# exit=0\n
3a-18-arrow-eval-closure	3a-18-arrow-eval-closure => ReferenceError:undefined\n# exit=0\n
3a-24-tail-depth	3a-24-tail-depth => RangeError\n# exit=0\n
3a-25-program-walk	3a-25-program-walk => function\n# exit=0\n
3a-27-program-walk-tail	3a-27-program-walk-tail => function\n# exit=0\n
3a-32-arrow-eval-shadowed	3a-32-arrow-eval-shadowed => 2:1\n# exit=0\n
3a-33-holder-own-eval	3a-33-holder-own-eval => object|function\n# exit=0\n
3a-34-arrow-param-closure	3a-34-arrow-param-closure => object|function\n# exit=0\n
3a-37-arrow-tail-depth	3a-37-arrow-tail-depth => RangeError\n# exit=0\n
3a-42-holder-under-arrow-eval	3a-42-holder-under-arrow-eval => number|function\n# exit=0\n
3a-43-arrow-eval-reads-past-holder	3a-43-arrow-eval-reads-past-holder => number|number\n# exit=0\n
3a-44-holder-param-eval	3a-44-holder-param-eval => number|function\n# exit=0\n
3a-45-arrow-eval-arguments-with	3a-45-arrow-eval-arguments-with => number|object\n# exit=0\n
3a-46-holder-with-read	3a-46-holder-with-read => function\n# exit=0\n
3a-47-arrow-eval-var-with	3a-47-arrow-eval-var-with => 1|0\n# exit=0\n
3a-51-eval-arrow-in-holder	3a-51-eval-arrow-in-holder => object|function\n# exit=0\n
s12-blockargs	ba-function => object|function\nba-function-non-simple => object|function\nba-function-call-after => copied\nba-arrow-non-simple-after => function|fn\nba-arrow-simple-after => function|fn\nba-parameter-named-arguments => number\nba-default-parameter-named-arguments => number\nba-let-blocks-copy-out => number\nba-method => object|function\nba-generator => object|function\n# exit=0\n
SNIP26
cat > "$F26/rows26.tsv" <<'ROWS26'
d|snippet|3a-01-y04	sha256:787e0b3652ed1f81e8b2138f87f9de58785eabac69c0587809ce26c5b3ab17a5	
d|snippet|3a-02-y04-indirect	sha256:9045c7e57681d242ca89f624348e99a7357c0ae27a81cd4a5683b36a4c83a453	
d|snippet|3a-03-y04-direct-top	sha256:226f66e7858dfd145aa44ef352ef1a87435746f8c9b0891a25732ea37ac399c0	
d|snippet|3a-04-y04-args	sha256:fd8ed2d6e7b20899b4dd80e7e1c71c289ef43edfe732e95240af22c2058bf0cd	
d|snippet|3a-05-y04-outer-reads	sha256:defb07dd374efb942fed341d833ccf5a39a8a714291342fddf4167470e8a06aa	
d|snippet|3a-06-y04-h-plain	sha256:dbf9d99a6b54477ff3ead1a1e809a556d967278c5f712806e2449b7e5eb2323a	
d|snippet|3a-07-y04-eval-in-h	sha256:c130c4d7d58a1f7c1f4c730cc80e694a7b9b7866df74fa4bf534a7c8fab75e08	
d|snippet|3a-08-y04-g-no-eval	sha256:83f0feb46fa4f405bc97f43fa3c7ecdff80af6ee9ddd1f02306843bb3781595a	
d|snippet|3a-11-arrow-write-before	sha256:95fed0b005a64c564011d0ed53ec7e2a6afff2738724d17b66f0f5e8b6c2092b	
d|snippet|3a-12-nonsimple-param-closure	sha256:87303504b4d3437b1d04f4eadb225e3fdce0ef3eb17ee6f2de3fb1ab7cfaa1db	
d|snippet|3a-13-arrow-before-after	sha256:a0037be6acd8429515f10d0ed9426a9fc018fe68145eca07bcff38cb1992e978	
d|snippet|3a-15-escape-closure	sha256:4cab9b7ece1890742aff6ce330259796b0663d55928cf0919bbfd4768381c525	
d|snippet|3a-16-arrow-eval-var-local	sha256:5872b6d2b4306f342236093fe1732e804392422a56b148c80563a065b537187c	
d|snippet|3a-17-arrow-eval-arguments	sha256:3a874c5a7bd7364cd3f95d0e438571bd50b3bd37ce7e5167ce505f61bedb87a4	
d|snippet|3a-18-arrow-eval-closure	sha256:1bf1dc3363b3c30be98457921e9e865019c3c446e8b02d084ff49d03998c8114	
d|snippet|3a-24-tail-depth	sha256:cf0e9e8aaa83581e7e387d80c9adc43cc553389f93419d33b3cf9fef3f4d216c	
d|snippet|3a-25-program-walk	sha256:88cd5616b54901af60f343d79ef324e60b9a44df7afdc6a16480636be7589d13	
d|snippet|3a-27-program-walk-tail	sha256:00ca676569e5c7bc053a1bba858a0e11de2d188b38f624daab0c530260e33f43	
d|snippet|3a-32-arrow-eval-shadowed	sha256:aee86fb75a6d7728f9415f2354cce1d2726c20134ed7b726ebcc3fe371da8266	
d|snippet|3a-33-holder-own-eval	sha256:dfaa7b837aeb61c8887eeaf63cb4db60051d90c727b4ae4b6097a23a76acc40f	
d|snippet|3a-34-arrow-param-closure	sha256:045fd37a02a47a8bb20c11c117e2d57b2dd83c441da30d05c0d05a2461f82d5d	
d|snippet|3a-37-arrow-tail-depth	sha256:fdc6d93f7d9bf697abe804ec2117d9326d753a33b84364ba5486bb8b4ac0e4b1	
d|snippet|3a-42-holder-under-arrow-eval	sha256:cff85eaefcd645775cee886a538f3ac56bf8e17540fa42abef67959886aa9894	
d|snippet|3a-43-arrow-eval-reads-past-holder	sha256:7a6f88f2da151b6dd0974df4b1a9f10b0780ba48cb61b4607a65e77a879adf03	
d|snippet|3a-44-holder-param-eval	sha256:dd93e6f7147fa3ff53a61985bdbc83545c76bb6e440724adcd27051279c1c9fd	
d|snippet|3a-45-arrow-eval-arguments-with	sha256:88688240f8fa099c77199174d19dfa1f49d5de44180510acce258271c82dbe84	
d|snippet|3a-46-holder-with-read	sha256:8b1ff9860159c7380513e9930697f627141f958d0cc02fc224eaf51824481398	
d|snippet|3a-47-arrow-eval-var-with	sha256:ec11b50f853af27c09b28d5cf6adecb1812699c2ac675f3bda9d237c45bcc6cd	
d|snippet|3a-51-eval-arrow-in-holder	sha256:87831fc5d6827b31b77dbfbb35ae5bd351b04fc71abb029fb2fe4bc2d6e41d61	
d|snippet|s12-blockargs	sha256:3ef0e9f6ef5f5967719198d1117f5924bd7d1aaa2a6c815b73c3d5f5ed4dc6b6	
d|snippet|3a-01-y04	sha256:7e59f4226f7699add093537bde16c854a082ef442f1406b0149c0f27246c22fb	
d|snippet|3a-02-y04-indirect	sha256:6ae0bcdffe3763577aaf6739df1a3e48e2163b78da36ef269705ce370e9ac0f9	
d|snippet|3a-03-y04-direct-top	sha256:2fcd4da5475d111a14df539e5241065b09528bacb5199c9e1935b2176ba9dd7a	
d|snippet|3a-04-y04-args	sha256:8beffc1feead430bab55f690e18c50238b0dead10887fc3cf329beda049c2607	
d|snippet|3a-05-y04-outer-reads	sha256:0a7e9dc21f4fe182395df4004b50505784f5a6b808cdb86e2d0273ee8d1ca41b	
d|snippet|3a-06-y04-h-plain	sha256:dbf9d99a6b54477ff3ead1a1e809a556d967278c5f712806e2449b7e5eb2323a	
d|snippet|3a-07-y04-eval-in-h	sha256:441d6da06e882157de13300c8f01787740ba246d7f68923be12cb7f6ccf37f4d	
d|snippet|3a-08-y04-g-no-eval	sha256:1aba5e84d9e2e8ad21ecf2d29f56ed044529a34c31e2aed407c136ef1738c8b6	
d|snippet|3a-11-arrow-write-before	sha256:cf031ff330b01d20885f8a52fcdbd6375663457fc8052633b794efd423ceb2fb	
d|snippet|3a-12-nonsimple-param-closure	sha256:433826fb137f0b697539749184dd942e1f3cb3fe557e764192c70543333f2ff4	
d|snippet|3a-13-arrow-before-after	sha256:b98679e52039c2a0a58a501f10b3012d3864f3f962345139e19d87d6aa684abe	
d|snippet|3a-15-escape-closure	sha256:76872295b0227262db61817f8161ca6f1392221fc709e858f993de9e7a6ec4f4	
d|snippet|3a-16-arrow-eval-var-local	sha256:8ea7143041092d20144f186bdb149216fce0e66e319b52c3a6bff5f3a9faf364	
d|snippet|3a-17-arrow-eval-arguments	sha256:e867cfb54b1408568b1af21550218e6d81a96930f084b3c96740ac9743ac7bcc	
d|snippet|3a-18-arrow-eval-closure	sha256:45013c5018bec6f1f9ea8a8b70b112dc91ce3226bdb87e4b99f254cbf83fdce9	
d|snippet|3a-24-tail-depth	sha256:6c83c99aa857522b6080ae36659ff566f56fd39ea793ebf236daa5fb70be75e3	
d|snippet|3a-25-program-walk	sha256:652e8b6ad5f7e6b5182e9fdd9b1706374405ea6213e784b0757f40f3dcc77ac4	
d|snippet|3a-27-program-walk-tail	sha256:1aaa3bf1a16626d9fd36c29deba33c9d8505d2019b870ae6e4ea889a937bc7ca	
d|snippet|3a-32-arrow-eval-shadowed	sha256:cbb68873d66255441a6928cadd26493c0862e847b7a9aa9c0b55c7d7c5a8b0e9	
d|snippet|3a-33-holder-own-eval	sha256:f68ed3a55df42a597c303595d3713fc0e52ba663f7c7ae66fcfb1bc4b46bcfc1	
d|snippet|3a-34-arrow-param-closure	sha256:f4253b6a04bf15263de34f66fc65b1bacc41683ced42ccd40acb6355c7a18a59	
d|snippet|3a-37-arrow-tail-depth	sha256:713cad8108cb17e688aa9d0f73c27c650972026321090139ed40f8ae72075864	
d|snippet|3a-42-holder-under-arrow-eval	sha256:20c70777ac4fb840a9e86d40c04534a71d0200b2f443515d2b5fcaaf0c0662bf	
d|snippet|3a-43-arrow-eval-reads-past-holder	sha256:b957be9efa5bb25342e34381bfd339ed8d93c8e8526d244f8b99a7f059dbab87	
d|snippet|3a-44-holder-param-eval	sha256:a38ecf4c4174f04593e67f66f43dc22caaa2db2c347a640a382f646a91601847	
d|snippet|3a-45-arrow-eval-arguments-with	sha256:c10162f2dda4521d3e3a2b14abd985464e105d38499fd3240393df0867f6de1c	
d|snippet|3a-46-holder-with-read	sha256:64f95aa28ec731168c17a30547842dcc06abc5f677ce63c494a19edfd021082e	
d|snippet|3a-47-arrow-eval-var-with	sha256:e431650dd76aedac00cfe8fe943bf17f577769b277834ed4b738228d4c73bef1	
d|snippet|3a-51-eval-arrow-in-holder	sha256:074402944cfaa154e3b6068b2118127a37c3f7f7c270be10c9fcd0cb415de929	
d|snippet|s12-blockargs	sha256:972912a8dbaa116e84ec4bc0ccfe579dc6918387fe7de8e266bd74bdd21bedc5	
ROWS26
cat > "$F26/stop26.txt" <<'STOP26'
STOP d d|snippet|3a-01-y04 ref=sha256:787e0b3652ed1f81e8b2138f87f9de58785eabac69c0587809ce26c5b3ab17a5 now=sha256:7e59f4226f7699add093537bde16c854a082ef442f1406b0149c0f27246c22fb (not in the list)
STOP d d|snippet|3a-02-y04-indirect ref=sha256:9045c7e57681d242ca89f624348e99a7357c0ae27a81cd4a5683b36a4c83a453 now=sha256:6ae0bcdffe3763577aaf6739df1a3e48e2163b78da36ef269705ce370e9ac0f9 (not in the list)
STOP d d|snippet|3a-03-y04-direct-top ref=sha256:226f66e7858dfd145aa44ef352ef1a87435746f8c9b0891a25732ea37ac399c0 now=sha256:2fcd4da5475d111a14df539e5241065b09528bacb5199c9e1935b2176ba9dd7a (not in the list)
STOP d d|snippet|3a-04-y04-args ref=sha256:fd8ed2d6e7b20899b4dd80e7e1c71c289ef43edfe732e95240af22c2058bf0cd now=sha256:8beffc1feead430bab55f690e18c50238b0dead10887fc3cf329beda049c2607 (not in the list)
STOP d d|snippet|3a-05-y04-outer-reads ref=sha256:defb07dd374efb942fed341d833ccf5a39a8a714291342fddf4167470e8a06aa now=sha256:0a7e9dc21f4fe182395df4004b50505784f5a6b808cdb86e2d0273ee8d1ca41b (not in the list)
STOP d d|snippet|3a-07-y04-eval-in-h ref=sha256:c130c4d7d58a1f7c1f4c730cc80e694a7b9b7866df74fa4bf534a7c8fab75e08 now=sha256:441d6da06e882157de13300c8f01787740ba246d7f68923be12cb7f6ccf37f4d (not in the list)
STOP d d|snippet|3a-08-y04-g-no-eval ref=sha256:83f0feb46fa4f405bc97f43fa3c7ecdff80af6ee9ddd1f02306843bb3781595a now=sha256:1aba5e84d9e2e8ad21ecf2d29f56ed044529a34c31e2aed407c136ef1738c8b6 (not in the list)
STOP d d|snippet|3a-11-arrow-write-before ref=sha256:95fed0b005a64c564011d0ed53ec7e2a6afff2738724d17b66f0f5e8b6c2092b now=sha256:cf031ff330b01d20885f8a52fcdbd6375663457fc8052633b794efd423ceb2fb (not in the list)
STOP d d|snippet|3a-12-nonsimple-param-closure ref=sha256:87303504b4d3437b1d04f4eadb225e3fdce0ef3eb17ee6f2de3fb1ab7cfaa1db now=sha256:433826fb137f0b697539749184dd942e1f3cb3fe557e764192c70543333f2ff4 (not in the list)
STOP d d|snippet|3a-13-arrow-before-after ref=sha256:a0037be6acd8429515f10d0ed9426a9fc018fe68145eca07bcff38cb1992e978 now=sha256:b98679e52039c2a0a58a501f10b3012d3864f3f962345139e19d87d6aa684abe (not in the list)
STOP d d|snippet|3a-15-escape-closure ref=sha256:4cab9b7ece1890742aff6ce330259796b0663d55928cf0919bbfd4768381c525 now=sha256:76872295b0227262db61817f8161ca6f1392221fc709e858f993de9e7a6ec4f4 (not in the list)
STOP d d|snippet|3a-16-arrow-eval-var-local ref=sha256:5872b6d2b4306f342236093fe1732e804392422a56b148c80563a065b537187c now=sha256:8ea7143041092d20144f186bdb149216fce0e66e319b52c3a6bff5f3a9faf364 (not in the list)
STOP d d|snippet|3a-17-arrow-eval-arguments ref=sha256:3a874c5a7bd7364cd3f95d0e438571bd50b3bd37ce7e5167ce505f61bedb87a4 now=sha256:e867cfb54b1408568b1af21550218e6d81a96930f084b3c96740ac9743ac7bcc (not in the list)
STOP d d|snippet|3a-18-arrow-eval-closure ref=sha256:1bf1dc3363b3c30be98457921e9e865019c3c446e8b02d084ff49d03998c8114 now=sha256:45013c5018bec6f1f9ea8a8b70b112dc91ce3226bdb87e4b99f254cbf83fdce9 (not in the list)
STOP d d|snippet|3a-24-tail-depth ref=sha256:cf0e9e8aaa83581e7e387d80c9adc43cc553389f93419d33b3cf9fef3f4d216c now=sha256:6c83c99aa857522b6080ae36659ff566f56fd39ea793ebf236daa5fb70be75e3 (not in the list)
STOP d d|snippet|3a-25-program-walk ref=sha256:88cd5616b54901af60f343d79ef324e60b9a44df7afdc6a16480636be7589d13 now=sha256:652e8b6ad5f7e6b5182e9fdd9b1706374405ea6213e784b0757f40f3dcc77ac4 (not in the list)
STOP d d|snippet|3a-27-program-walk-tail ref=sha256:00ca676569e5c7bc053a1bba858a0e11de2d188b38f624daab0c530260e33f43 now=sha256:1aaa3bf1a16626d9fd36c29deba33c9d8505d2019b870ae6e4ea889a937bc7ca (not in the list)
STOP d d|snippet|3a-32-arrow-eval-shadowed ref=sha256:aee86fb75a6d7728f9415f2354cce1d2726c20134ed7b726ebcc3fe371da8266 now=sha256:cbb68873d66255441a6928cadd26493c0862e847b7a9aa9c0b55c7d7c5a8b0e9 (not in the list)
STOP d d|snippet|3a-33-holder-own-eval ref=sha256:dfaa7b837aeb61c8887eeaf63cb4db60051d90c727b4ae4b6097a23a76acc40f now=sha256:f68ed3a55df42a597c303595d3713fc0e52ba663f7c7ae66fcfb1bc4b46bcfc1 (not in the list)
STOP d d|snippet|3a-34-arrow-param-closure ref=sha256:045fd37a02a47a8bb20c11c117e2d57b2dd83c441da30d05c0d05a2461f82d5d now=sha256:f4253b6a04bf15263de34f66fc65b1bacc41683ced42ccd40acb6355c7a18a59 (not in the list)
STOP d d|snippet|3a-37-arrow-tail-depth ref=sha256:fdc6d93f7d9bf697abe804ec2117d9326d753a33b84364ba5486bb8b4ac0e4b1 now=sha256:713cad8108cb17e688aa9d0f73c27c650972026321090139ed40f8ae72075864 (not in the list)
STOP d d|snippet|3a-42-holder-under-arrow-eval ref=sha256:cff85eaefcd645775cee886a538f3ac56bf8e17540fa42abef67959886aa9894 now=sha256:20c70777ac4fb840a9e86d40c04534a71d0200b2f443515d2b5fcaaf0c0662bf (not in the list)
STOP d d|snippet|3a-43-arrow-eval-reads-past-holder ref=sha256:7a6f88f2da151b6dd0974df4b1a9f10b0780ba48cb61b4607a65e77a879adf03 now=sha256:b957be9efa5bb25342e34381bfd339ed8d93c8e8526d244f8b99a7f059dbab87 (not in the list)
STOP d d|snippet|3a-44-holder-param-eval ref=sha256:dd93e6f7147fa3ff53a61985bdbc83545c76bb6e440724adcd27051279c1c9fd now=sha256:a38ecf4c4174f04593e67f66f43dc22caaa2db2c347a640a382f646a91601847 (not in the list)
STOP d d|snippet|3a-45-arrow-eval-arguments-with ref=sha256:88688240f8fa099c77199174d19dfa1f49d5de44180510acce258271c82dbe84 now=sha256:c10162f2dda4521d3e3a2b14abd985464e105d38499fd3240393df0867f6de1c (not in the list)
STOP d d|snippet|3a-46-holder-with-read ref=sha256:8b1ff9860159c7380513e9930697f627141f958d0cc02fc224eaf51824481398 now=sha256:64f95aa28ec731168c17a30547842dcc06abc5f677ce63c494a19edfd021082e (not in the list)
STOP d d|snippet|3a-47-arrow-eval-var-with ref=sha256:ec11b50f853af27c09b28d5cf6adecb1812699c2ac675f3bda9d237c45bcc6cd now=sha256:e431650dd76aedac00cfe8fe943bf17f577769b277834ed4b738228d4c73bef1 (not in the list)
STOP d d|snippet|3a-51-eval-arrow-in-holder ref=sha256:87831fc5d6827b31b77dbfbb35ae5bd351b04fc71abb029fb2fe4bc2d6e41d61 now=sha256:074402944cfaa154e3b6068b2118127a37c3f7f7c270be10c9fcd0cb415de929 (not in the list)
STOP d d|snippet|s12-blockargs ref=sha256:3ef0e9f6ef5f5967719198d1117f5924bd7d1aaa2a6c815b73c3d5f5ed4dc6b6 now=sha256:972912a8dbaa116e84ec4bc0ccfe579dc6918387fe7de8e266bd74bdd21bedc5 (not in the list)
STOP d d|snippet|3a-01-y04 prev=sha256:787e0b3652ed1f81e8b2138f87f9de58785eabac69c0587809ce26c5b3ab17a5 now=sha256:7e59f4226f7699add093537bde16c854a082ef442f1406b0149c0f27246c22fb (against the previous commit, not allowed; PREV_RULE admitted-and-predicted; the new answer is not admitted against the reference)
STOP d d|snippet|3a-02-y04-indirect prev=sha256:9045c7e57681d242ca89f624348e99a7357c0ae27a81cd4a5683b36a4c83a453 now=sha256:6ae0bcdffe3763577aaf6739df1a3e48e2163b78da36ef269705ce370e9ac0f9 (against the previous commit, not allowed; PREV_RULE admitted-and-predicted; the new answer is not admitted against the reference)
STOP d d|snippet|3a-03-y04-direct-top prev=sha256:226f66e7858dfd145aa44ef352ef1a87435746f8c9b0891a25732ea37ac399c0 now=sha256:2fcd4da5475d111a14df539e5241065b09528bacb5199c9e1935b2176ba9dd7a (against the previous commit, not allowed; PREV_RULE admitted-and-predicted; the new answer is not admitted against the reference)
STOP d d|snippet|3a-04-y04-args prev=sha256:fd8ed2d6e7b20899b4dd80e7e1c71c289ef43edfe732e95240af22c2058bf0cd now=sha256:8beffc1feead430bab55f690e18c50238b0dead10887fc3cf329beda049c2607 (against the previous commit, not allowed; PREV_RULE admitted-and-predicted; the new answer is not admitted against the reference)
STOP d d|snippet|3a-05-y04-outer-reads prev=sha256:defb07dd374efb942fed341d833ccf5a39a8a714291342fddf4167470e8a06aa now=sha256:0a7e9dc21f4fe182395df4004b50505784f5a6b808cdb86e2d0273ee8d1ca41b (against the previous commit, not allowed; PREV_RULE admitted-and-predicted; the new answer is not admitted against the reference)
STOP d d|snippet|3a-07-y04-eval-in-h prev=sha256:c130c4d7d58a1f7c1f4c730cc80e694a7b9b7866df74fa4bf534a7c8fab75e08 now=sha256:441d6da06e882157de13300c8f01787740ba246d7f68923be12cb7f6ccf37f4d (against the previous commit, not allowed; PREV_RULE admitted-and-predicted; the new answer is not admitted against the reference)
STOP d d|snippet|3a-08-y04-g-no-eval prev=sha256:83f0feb46fa4f405bc97f43fa3c7ecdff80af6ee9ddd1f02306843bb3781595a now=sha256:1aba5e84d9e2e8ad21ecf2d29f56ed044529a34c31e2aed407c136ef1738c8b6 (against the previous commit, not allowed; PREV_RULE admitted-and-predicted; the new answer is not admitted against the reference)
STOP d d|snippet|3a-11-arrow-write-before prev=sha256:95fed0b005a64c564011d0ed53ec7e2a6afff2738724d17b66f0f5e8b6c2092b now=sha256:cf031ff330b01d20885f8a52fcdbd6375663457fc8052633b794efd423ceb2fb (against the previous commit, not allowed; PREV_RULE admitted-and-predicted; the new answer is not admitted against the reference)
STOP d d|snippet|3a-12-nonsimple-param-closure prev=sha256:87303504b4d3437b1d04f4eadb225e3fdce0ef3eb17ee6f2de3fb1ab7cfaa1db now=sha256:433826fb137f0b697539749184dd942e1f3cb3fe557e764192c70543333f2ff4 (against the previous commit, not allowed; PREV_RULE admitted-and-predicted; the new answer is not admitted against the reference)
STOP d d|snippet|3a-13-arrow-before-after prev=sha256:a0037be6acd8429515f10d0ed9426a9fc018fe68145eca07bcff38cb1992e978 now=sha256:b98679e52039c2a0a58a501f10b3012d3864f3f962345139e19d87d6aa684abe (against the previous commit, not allowed; PREV_RULE admitted-and-predicted; the new answer is not admitted against the reference)
STOP d d|snippet|3a-15-escape-closure prev=sha256:4cab9b7ece1890742aff6ce330259796b0663d55928cf0919bbfd4768381c525 now=sha256:76872295b0227262db61817f8161ca6f1392221fc709e858f993de9e7a6ec4f4 (against the previous commit, not allowed; PREV_RULE admitted-and-predicted; the new answer is not admitted against the reference)
STOP d d|snippet|3a-16-arrow-eval-var-local prev=sha256:5872b6d2b4306f342236093fe1732e804392422a56b148c80563a065b537187c now=sha256:8ea7143041092d20144f186bdb149216fce0e66e319b52c3a6bff5f3a9faf364 (against the previous commit, not allowed; PREV_RULE admitted-and-predicted; the new answer is not admitted against the reference)
STOP d d|snippet|3a-17-arrow-eval-arguments prev=sha256:3a874c5a7bd7364cd3f95d0e438571bd50b3bd37ce7e5167ce505f61bedb87a4 now=sha256:e867cfb54b1408568b1af21550218e6d81a96930f084b3c96740ac9743ac7bcc (against the previous commit, not allowed; PREV_RULE admitted-and-predicted; the new answer is not admitted against the reference)
STOP d d|snippet|3a-18-arrow-eval-closure prev=sha256:1bf1dc3363b3c30be98457921e9e865019c3c446e8b02d084ff49d03998c8114 now=sha256:45013c5018bec6f1f9ea8a8b70b112dc91ce3226bdb87e4b99f254cbf83fdce9 (against the previous commit, not allowed; PREV_RULE admitted-and-predicted; the new answer is not admitted against the reference)
STOP d d|snippet|3a-24-tail-depth prev=sha256:cf0e9e8aaa83581e7e387d80c9adc43cc553389f93419d33b3cf9fef3f4d216c now=sha256:6c83c99aa857522b6080ae36659ff566f56fd39ea793ebf236daa5fb70be75e3 (against the previous commit, not allowed; PREV_RULE admitted-and-predicted; the new answer is not admitted against the reference)
STOP d d|snippet|3a-25-program-walk prev=sha256:88cd5616b54901af60f343d79ef324e60b9a44df7afdc6a16480636be7589d13 now=sha256:652e8b6ad5f7e6b5182e9fdd9b1706374405ea6213e784b0757f40f3dcc77ac4 (against the previous commit, not allowed; PREV_RULE admitted-and-predicted; the new answer is not admitted against the reference)
STOP d d|snippet|3a-27-program-walk-tail prev=sha256:00ca676569e5c7bc053a1bba858a0e11de2d188b38f624daab0c530260e33f43 now=sha256:1aaa3bf1a16626d9fd36c29deba33c9d8505d2019b870ae6e4ea889a937bc7ca (against the previous commit, not allowed; PREV_RULE admitted-and-predicted; the new answer is not admitted against the reference)
STOP d d|snippet|3a-32-arrow-eval-shadowed prev=sha256:aee86fb75a6d7728f9415f2354cce1d2726c20134ed7b726ebcc3fe371da8266 now=sha256:cbb68873d66255441a6928cadd26493c0862e847b7a9aa9c0b55c7d7c5a8b0e9 (against the previous commit, not allowed; PREV_RULE admitted-and-predicted; the new answer is not admitted against the reference)
STOP d d|snippet|3a-33-holder-own-eval prev=sha256:dfaa7b837aeb61c8887eeaf63cb4db60051d90c727b4ae4b6097a23a76acc40f now=sha256:f68ed3a55df42a597c303595d3713fc0e52ba663f7c7ae66fcfb1bc4b46bcfc1 (against the previous commit, not allowed; PREV_RULE admitted-and-predicted; the new answer is not admitted against the reference)
STOP d d|snippet|3a-34-arrow-param-closure prev=sha256:045fd37a02a47a8bb20c11c117e2d57b2dd83c441da30d05c0d05a2461f82d5d now=sha256:f4253b6a04bf15263de34f66fc65b1bacc41683ced42ccd40acb6355c7a18a59 (against the previous commit, not allowed; PREV_RULE admitted-and-predicted; the new answer is not admitted against the reference)
STOP d d|snippet|3a-37-arrow-tail-depth prev=sha256:fdc6d93f7d9bf697abe804ec2117d9326d753a33b84364ba5486bb8b4ac0e4b1 now=sha256:713cad8108cb17e688aa9d0f73c27c650972026321090139ed40f8ae72075864 (against the previous commit, not allowed; PREV_RULE admitted-and-predicted; the new answer is not admitted against the reference)
STOP d d|snippet|3a-42-holder-under-arrow-eval prev=sha256:cff85eaefcd645775cee886a538f3ac56bf8e17540fa42abef67959886aa9894 now=sha256:20c70777ac4fb840a9e86d40c04534a71d0200b2f443515d2b5fcaaf0c0662bf (against the previous commit, not allowed; PREV_RULE admitted-and-predicted; the new answer is not admitted against the reference)
STOP d d|snippet|3a-43-arrow-eval-reads-past-holder prev=sha256:7a6f88f2da151b6dd0974df4b1a9f10b0780ba48cb61b4607a65e77a879adf03 now=sha256:b957be9efa5bb25342e34381bfd339ed8d93c8e8526d244f8b99a7f059dbab87 (against the previous commit, not allowed; PREV_RULE admitted-and-predicted; the new answer is not admitted against the reference)
STOP d d|snippet|3a-44-holder-param-eval prev=sha256:dd93e6f7147fa3ff53a61985bdbc83545c76bb6e440724adcd27051279c1c9fd now=sha256:a38ecf4c4174f04593e67f66f43dc22caaa2db2c347a640a382f646a91601847 (against the previous commit, not allowed; PREV_RULE admitted-and-predicted; the new answer is not admitted against the reference)
STOP d d|snippet|3a-45-arrow-eval-arguments-with prev=sha256:88688240f8fa099c77199174d19dfa1f49d5de44180510acce258271c82dbe84 now=sha256:c10162f2dda4521d3e3a2b14abd985464e105d38499fd3240393df0867f6de1c (against the previous commit, not allowed; PREV_RULE admitted-and-predicted; the new answer is not admitted against the reference)
STOP d d|snippet|3a-46-holder-with-read prev=sha256:8b1ff9860159c7380513e9930697f627141f958d0cc02fc224eaf51824481398 now=sha256:64f95aa28ec731168c17a30547842dcc06abc5f677ce63c494a19edfd021082e (against the previous commit, not allowed; PREV_RULE admitted-and-predicted; the new answer is not admitted against the reference)
STOP d d|snippet|3a-47-arrow-eval-var-with prev=sha256:ec11b50f853af27c09b28d5cf6adecb1812699c2ac675f3bda9d237c45bcc6cd now=sha256:e431650dd76aedac00cfe8fe943bf17f577769b277834ed4b738228d4c73bef1 (against the previous commit, not allowed; PREV_RULE admitted-and-predicted; the new answer is not admitted against the reference)
STOP d d|snippet|3a-51-eval-arrow-in-holder prev=sha256:87831fc5d6827b31b77dbfbb35ae5bd351b04fc71abb029fb2fe4bc2d6e41d61 now=sha256:074402944cfaa154e3b6068b2118127a37c3f7f7c270be10c9fcd0cb415de929 (against the previous commit, not allowed; PREV_RULE admitted-and-predicted; the new answer is not admitted against the reference)
STOP d d|snippet|s12-blockargs prev=sha256:3ef0e9f6ef5f5967719198d1117f5924bd7d1aaa2a6c815b73c3d5f5ed4dc6b6 now=sha256:972912a8dbaa116e84ec4bc0ccfe579dc6918387fe7de8e266bd74bdd21bedc5 (against the previous commit, not allowed; PREV_RULE admitted-and-predicted; the new answer is not admitted against the reference)
STOP26
t "26a SNIP26 is b1/c3a/d/snippets' 30 outputs (sum)" 6af2bc02a9ad719ae5aed6bce4b86d059f3d4d3adcee3b53ac49f41eeab8a7c2 "$(sha256sum "$F26/snip26.tsv" | cut -d' ' -f1)"
t "26a ROWS26 is the 60 real rows.tsv lines, verbatim (sum)" b895ca356735984f53f3a0b38a45d7cf1b0335f8403c24a5d9dafb97721ffebb "$(sha256sum "$F26/rows26.tsv" | cut -d' ' -f1)"
t "26a STOP26 is b1/c3a/d/check-step.txt's 58 STOP lines, verbatim (sum)" 5858bc29a51e01ab7f767eaee67c247f8fc33aff2dc0928b3f19b2431a48723e "$(sha256sum "$F26/stop26.txt" | cut -d' ' -f1)"
# mk26 <folder> <snippet fixture>: a step-d folder: an empty vectors report and probe answers, and the fixture's snippets
mk26() {
  mkdir -p "$1/probes-bundle" "$1/probes-b1" "$1/snippets"
  printf '# engine: broiler-js\n# vectors: 0\nid\tclass\texpected\trendered\tverdict\n' > "$1/engine-vectors.tsv"
  printf 'id\tanswer\n' > "$1/probes-bundle/answers.tsv"; printf 'id\tanswer\n' > "$1/probes-b1/answers.tsv"
  python3 -I -c 'import os, sys
for l in open(sys.argv[1], encoding="utf-8"):
    n, _, x = l.rstrip("\n").partition("\t")
    open(os.path.join(sys.argv[2], n + ".out.txt"), "w", encoding="utf-8", newline="\n").write(x.replace("\\n", "\n"))' "$2" "$1/snippets"
}
# alt26 <name> <new output, \n for a line end>: SNIP26 with that one snippet's output replaced, on stdout
alt26() { python3 -I -c 'import sys
for l in open(sys.argv[1], encoding="utf-8"):
    n, _, x = l.rstrip("\n").partition("\t")
    sys.stdout.write("%s\t%s\n" % (n, sys.argv[3] if n == sys.argv[2] else x))' "$F26/snip26.tsv" "$1" "$2"; }
for x in ref prev; do mkdir -p "$F26/$x/d"; head -30 "$F26/rows26.tsv" > "$F26/$x/d/rows.tsv"; hashf "$F26/$x/d"; done
# the allow fixture (125a's 29 rows, previous = the reference's = commit 2's answer, new = 3a's) and the pairs it names
python3 -I -c 'import sys
rows = [l.rstrip("\n").split("\t") for l in open(sys.argv[1], encoding="utf-8")]
ref, now = dict((r[0], r[1]) for r in rows[:30]), dict((r[0], r[1]) for r in rows[30:])
keys = sorted({l.split(" ")[2] for l in open(sys.argv[2], encoding="utf-8")})
open(sys.argv[3], "w").write("".join("d\t%s\t%s\t%s\tfixture: answer 125a row\n" % (k, ref[k], now[k]) for k in keys))
open(sys.argv[4], "w").write("".join("%s\t%s\t%s\n" % (k, ref[k], now[k]) for k in keys))' "$F26/rows26.tsv" "$F26/stop26.txt" "$F26/allow26.txt" "$F26/pairs26.tsv"
t "26a the allow fixture's 29 rows are of check-step's form" yes "$(rc_of $CS allow-check --allow "$F26/allow26.txt" > "$F26/allow26.rc"; has '^ALLOW OK .* rows=29 ')"
# the pre-fix list: the real list without 125a's 29 d|snippet rows, nothing else changed (v13 fix 9: 125a's rows are read
# by their source; 129a's 4 rows stay, and none of their keys is a fixture key)
grep -vP '^d\td\|snippet\|.*\(125a; (toward|away)\)$' "$HERE/admit-v13.tsv" > "$F26/admit-old.tsv" || true
t "26b the pre-fix list is the real list less 29 lines" 29 "$(( $(wc -l < "$HERE/admit-v13.tsv") - $(wc -l < "$F26/admit-old.tsv") ))"
t "26b ... less 129a's 4 rows too, it is fix 8's pre-fix list 95a4e21b from line 2 on (its sum; v13 fix 10)" 6a5420832f26fa1339c457904cf890712e89a555f8daeba3f4d5641d117bd291 "$(grep -vP '\((125a|129a); (toward|away)\)$|\((140a|141a); toward\)$' "$HERE/admit-v13.tsv" | tail -n +2 | sha256sum | cut -d' ' -f1)"
mk26 "$F26/now-old" "$F26/snip26.tsv"
t "26b under the pre-fix list, with the allow file, the real rows stop (rc 10)" 10 "$(rc_of $CS check --step d --dir "$F26/now-old" --ref "$F26/ref/d" --prev "$F26/prev/d" --prev-rule admitted-and-predicted --admit "$F26/admit-old.tsv" --allow "$F26/allow26.txt")"
t "26b ... with exactly RB-6c's 58 STOP lines" same "$(grep '^STOP ' "$F26/now-old/check-step.txt" | cmp -s - "$F26/stop26.txt" && echo same || echo differ)"
tail -30 "$F26/rows26.tsv" > "$F26/rows26-3a.tsv"; LC_ALL=C sort "$F26/pairs26.tsv" > "$F26/pairs26-sorted.tsv"; grep -vP '\(129a; (toward|away)\)$|\((140a|141a); toward\)$' "$HERE/admit-v13.tsv" | tail -29 > "$F26/admit-125a-last29.tsv"
t "26b the fixture's 30 rows equal b1/c3a/d/rows.tsv's lines" same "$(grep '^d|snippet|' "$F26/now-old/rows.tsv" | cmp -s - "$F26/rows26-3a.tsv" && echo same || echo differ)"
t "26c the real list: 29 d|snippet rows by 125a's text, exact on both sides, the last 29 lines before 129a's rows" "29 29 29" "$(grep -cP '^d\td\|snippet\|.*\(125a; (toward|away)\)$' "$HERE/admit-v13.tsv") $(grep -cP '^d\td\|snippet\|[A-Za-z0-9._-]+\texact:sha256:[0-9a-f]{64}\texact:sha256:[0-9a-f]{64}\tdesign-3a-amendment-2026-12-14-125a\.md:[0-9]+ \(125a; (toward|away)\)$' "$HERE/admit-v13.tsv") $(grep -cP '^d\td\|snippet\|.*\(125a; (toward|away)\)$' "$F26/admit-125a-last29.tsv" || true)"
t "26c the rows name exactly the 29 keys at the real reference and 3a answers" same "$(grep -P '^d\td\|snippet\|.*\(125a; (toward|away)\)$' "$HERE/admit-v13.tsv" | awk -F'\t' '{print $2 "\t" substr($3, 7) "\t" substr($4, 7)}' | LC_ALL=C sort | cmp -s - "$F26/pairs26-sorted.tsv" && echo same || echo differ)"
t "26c 23 toward and 6 away" "23 6" "$(grep -cP '^d\td\|snippet\|.*\(125a; toward\)$' "$HERE/admit-v13.tsv") $(grep -cP '^d\td\|snippet\|.*\(125a; away\)$' "$HERE/admit-v13.tsv")"
t "26c the 6 away are 3a-15, 3a-18, 3a-24, 3a-25, 3a-27 and 3a-37 (v13 fix 10)" "d|snippet|3a-15-escape-closure d|snippet|3a-18-arrow-eval-closure d|snippet|3a-24-tail-depth d|snippet|3a-25-program-walk d|snippet|3a-27-program-walk-tail d|snippet|3a-37-arrow-tail-depth" "$(grep -P '^d\td\|snippet\|.*\(125a; away\)$' "$HERE/admit-v13.tsv" | cut -f2 | LC_ALL=C sort | paste -sd' ')"
mk26 "$F26/now-new" "$F26/snip26.tsv"
t "26d under the real list, with the allow file, nothing stops (rc 0)" 0 "$(rc_of $CS check --step d --dir "$F26/now-new" --ref "$F26/ref/d" --prev "$F26/prev/d" --prev-rule admitted-and-predicted --admit "$HERE/admit-v13.tsv" --allow "$F26/allow26.txt")"
t "26d SUMMARY: no STOP, 58 NOTEs" yes "$(has '^SUMMARY d stop=0 note=58 ' "$F26/now-new/check-step.txt")"
t "26d each of the 29 is a NOTE against the reference by its 125a row" 29 "$(grep -cE '^NOTE d d\|snippet\|[^ ]+ ref=sha256:[0-9a-f]{64} now=sha256:[0-9a-f]{64} \(admit-v13\.tsv:[0-9]+: design-3a-amendment-2026-12-14-125a\.md:[0-9]+ \(125a; (toward|away)\)\)$' "$F26/now-new/check-step.txt" || true)"
t "26d ... and allowed against the previous commit by its allow row" 29 "$(grep -cE '^NOTE d d\|snippet\|[^ ]+ prev=sha256:[0-9a-f]{64} now=sha256:[0-9a-f]{64} \(against the previous commit, allowed \(.*/allow26\.txt:[0-9]+\)\)$' "$F26/now-new/check-step.txt" || true)"
awk '{print $3}' "$F26/stop26.txt" > "$F26/stop26-keys.txt"
t "26d the NOTE keys are exactly the 58 STOP keys of the real run" same "$(grep '^NOTE ' "$F26/now-new/check-step.txt" | awk '{print $3}' | cmp -s - "$F26/stop26-keys.txt" && echo same || echo differ)"
t "26d the unmoved control gives no line" no "$(has 'd\|snippet\|3a-06-y04-h-plain' "$F26/now-new/check-step.txt")"
# 26e: another output at one of the 29 (3a-24's RangeError with an abort's exit, a drift 125a sends to Q-155-85)
alt26 3a-24-tail-depth '3a-24-tail-depth => RangeError\n# exit=134\n' > "$F26/snip26-e.tsv"
t "26e one output changed in the fixture" 1 "$(diff "$F26/snip26.tsv" "$F26/snip26-e.tsv" | grep -c '^>' || true)"
mk26 "$F26/now-e" "$F26/snip26-e.tsv"
t "26e under the real list it stops (rc 10)" 10 "$(rc_of $CS check --step d --dir "$F26/now-e" --ref "$F26/ref/d" --prev "$F26/prev/d" --prev-rule admitted-and-predicted --admit "$HERE/admit-v13.tsv" --allow "$F26/allow26.txt")"
t "26e against the reference: not in the list" yes "$(has '^STOP d d\|snippet\|3a-24-tail-depth ref=sha256:cf0e9e8aaa83581e7e387d80c9adc43cc553389f93419d33b3cf9fef3f4d216c now=sha256:[0-9a-f]{64} \(not in the list\)$' "$F26/now-e/check-step.txt")"
t "26e against the previous commit: not admitted against the reference" yes "$(has '^STOP d d\|snippet\|3a-24-tail-depth prev=sha256:cf0e9e8a[0-9a-f]{56} now=sha256:[0-9a-f]{64} \(against the previous commit, not allowed; PREV_RULE admitted-and-predicted; the new answer is not admitted against the reference\)$' "$F26/now-e/check-step.txt")"
t "26e exactly those two stop; the other 28 are NOTEs on both sides" yes "$(has '^SUMMARY d stop=2 note=56 ' "$F26/now-e/check-step.txt")"
# 26f: a snippet outside the 29 that moves (the control)
alt26 3a-06-y04-h-plain '3a-06-y04-h-plain => undefined:function\n# exit=0\n' > "$F26/snip26-f.tsv"
mk26 "$F26/now-f" "$F26/snip26-f.tsv"
t "26f a move outside the 29 stops under the real list (rc 10)" 10 "$(rc_of $CS check --step d --dir "$F26/now-f" --ref "$F26/ref/d" --prev "$F26/prev/d" --prev-rule admitted-and-predicted --admit "$HERE/admit-v13.tsv" --allow "$F26/allow26.txt")"
t "26f against the reference: not in the list" yes "$(has '^STOP d d\|snippet\|3a-06-y04-h-plain ref=sha256:dbf9d99a6b54477ff3ead1a1e809a556d967278c5f712806e2449b7e5eb2323a now=sha256:[0-9a-f]{64} \(not in the list\)$' "$F26/now-f/check-step.txt")"
t "26f ... and against the previous commit; the 29 are NOTEs" yes "$([ "$(has '^STOP d d\|snippet\|3a-06-y04-h-plain prev=sha256:dbf9d99a' "$F26/now-f/check-step.txt")" = yes ] && [ "$(has '^SUMMARY d stop=2 note=58 ' "$F26/now-f/check-step.txt")" = yes ] && echo yes || echo no)"
# 26g: the rows read no commit id; the commit's own allow file is the commit scope (98a)
mk26 "$F26/now-g1" "$F26/snip26.tsv"
t "26g with no allow row for them (a commit before 3a) the 29 stop against the previous commit (rc 10)" 10 "$(rc_of $CS check --step d --dir "$F26/now-g1" --ref "$F26/ref/d" --prev "$F26/prev/d" --prev-rule admitted-and-predicted --admit "$HERE/admit-v13.tsv")"
t "26g ... 29 NOTEs against the reference, 29 STOPs naming the missing allow row" yes "$([ "$(grep -c 'no allow-file row names it with both answers)$' "$F26/now-g1/check-step.txt")" = 29 ] && [ "$(has '^SUMMARY d stop=29 note=29 ' "$F26/now-g1/check-step.txt")" = yes ] && echo yes || echo no)"
mk26 "$F26/now-g2" "$F26/snip26.tsv"
t "26g with --prev-is-ref (commit 1's form) the 29 are admitted by the list alone (rc 0, 29 NOTEs)" yes "$([ "$(rc_of $CS check --step d --dir "$F26/now-g2" --ref "$F26/ref/d" --prev-is-ref --admit "$HERE/admit-v13.tsv")" = 0 ] && [ "$(has '^SUMMARY d stop=0 note=29 ' "$F26/now-g2/check-step.txt")" = yes ] && echo yes || echo no)"
# 26i: a reference-side miss (v13 fix 10): the reference folder holds another answer for one of the 29 (3a-24), commit
# 3a's answer kept; the row's exact reference cell no longer matches, so it stops on both sides
mkdir -p "$F26/ref-i/d"; awk -F'\t' -v OFS='\t' '$1 == "d|snippet|3a-24-tail-depth" { $2 = "sha256:" sprintf("%064d", 0) } { print }' "$F26/ref/d/rows.tsv" > "$F26/ref-i/d/rows.tsv"; hashf "$F26/ref-i/d"
t "26i one reference answer changed in the fixture" 1 "$(diff "$F26/ref/d/rows.tsv" "$F26/ref-i/d/rows.tsv" | grep -c '^>' || true)"
mk26 "$F26/now-i" "$F26/snip26.tsv"
t "26i under the real list it stops (rc 10)" 10 "$(rc_of $CS check --step d --dir "$F26/now-i" --ref "$F26/ref-i/d" --prev "$F26/prev/d" --prev-rule admitted-and-predicted --admit "$HERE/admit-v13.tsv" --allow "$F26/allow26.txt")"
t "26i against the reference: not in the list" yes "$(has '^STOP d d\|snippet\|3a-24-tail-depth ref=sha256:0{64} now=sha256:[0-9a-f]{64} \(not in the list\)$' "$F26/now-i/check-step.txt")"
t "26i against the previous commit: not admitted against the reference" yes "$(has '^STOP d d\|snippet\|3a-24-tail-depth prev=sha256:cf0e9e8a[0-9a-f]{56} now=sha256:[0-9a-f]{64} \(against the previous commit, not allowed; PREV_RULE admitted-and-predicted; the new answer is not admitted against the reference\)$' "$F26/now-i/check-step.txt")"
t "26i exactly those two stop; the other 28 are NOTEs on both sides" yes "$(has '^SUMMARY d stop=2 note=56 ' "$F26/now-i/check-step.txt")"
# 26h: mk-admit's reader of the dated text, on a copy of the real text beside a copy of the script
M26=$ROOT/m26; mkdir -p "$M26/v13/scripts" "$M26/rb6a"
cp "$HERE/mk-admit-v13.py" "$M26/v13/scripts/"; cp "$(dirname "$V13DIR")/rb6a/design-3a-amendment-2026-12-14-125a.md" "$M26/rb6a/"
D125=$M26/rb6a/design-3a-amendment-2026-12-14-125a.md
R125='import importlib.util, sys
sp = importlib.util.spec_from_file_location("mka", sys.argv[1]); m = importlib.util.module_from_spec(sp); sp.loader.exec_module(m)
for n, k, a, b, d in m.dated_125a():
    print("d\t%s\texact:%s\texact:%s\tdesign-3a-amendment-2026-12-14-125a.md:%d (125a; %s)" % (k, a, b, n, d))'
t "26h dated_125a() reads the real text's 29 rows (rc 0)" 0 "$(rc_of python3 -I -B -c "$R125" "$M26/v13/scripts/mk-admit-v13.py")"
t "26h ... equal to the real list's 29 rows by 125a's text" same "$(grep -P '\(125a; (toward|away)\)$' "$HERE/admit-v13.tsv" | cmp -s - "$LAST" && echo same || echo differ)"
printf 'x' >> "$D125"
t "26h a text one byte longer is refused by its sum (rc 1, nothing returned)" 1 "$(rc_of python3 -I -B -c "$R125" "$M26/v13/scripts/mk-admit-v13.py")"
t "26h ... the refusal names the pinned sum" yes "$(has 'design-3a-amendment-2026-12-14-125a\.md has sha256 [0-9a-f]{64}, not 1b5d3f24b495b3e87b53dbfc65b94c930ee21c0be3d4cd331e7e6fa1724d45ae; nothing written$')"
echo "== 27. v13 fix 9 (answer 129a): commit 3b's 4 step-d snippet rows admitted against the reference; RB-10's 8 real STOP lines"
# The real rows, copied as fixtures on 2026-12-15 (v13 fix 9), each held to its recorded sum below:
# - SNIP27: 5 snippet outputs of b1/c3b-g/d/snippets (c3b-d, o3b-r2 541ebb42): 129a's 4 and the unmoved control
#   3b-10-alias-update-delete-under-function-eval (outside the 4 and outside 125a's 29); one line each, the name, a TAB,
#   the output with each line end written as the two characters \n; 3b-17's output keeps its build path, which each check
#   below normalises with run-step's --norm "<TREE>=<that path>" (so its row is the real normalised sum a7787e43);
# - ROWS27: their 15 rows.tsv lines, verbatim: 5 of $REF/d/rows.tsv, 5 of b1/c3a-r/d/rows.tsv (commit 3a; equal to the
#   reference's for these 5), then 5 of b1/c3b-g/d/rows.tsv;
# - STOP27: the 8 STOP lines of b1/c3b-g/d/check-step.txt (4 against the reference, 4 against commit 3a), verbatim.
# 27a-27b: the fixtures are the real rows; 27b: the list without 129a's rows with an allow file naming the 4 gives exactly
# the 8 real STOP lines (98a); 27c: the real list holds exactly 129a's 4 d|snippet rows, exact on both sides, its last 4
# lines, at the real answers, 3 toward and 3b-17 away; 27d: under the real list and that allow file, rc 0 and 8 NOTEs, the
# control no line; 27e: 3b-17 at another output (its stack's line number moved, the drift a later commit would show) still
# stops on both sides; 27f: a snippet outside the 4 and 125a's 29 that moves (the control) still stops on both sides; 27g:
# mk-admit's dated_129a() on a copy of the real dated text gives the real list's last 4 lines, and a text one byte off is
# refused by its sum. Section 27 compares through files and pipes only (no process substitution, no null-device redirect).
F27=$ROOT/f27; mkdir -p "$F27"
N27="<TREE>=/home/user/js-sjl155-build/c3b-d"
cat > "$F27/snip27.tsv" <<'SNIP27'
3b-02-eval-call-under-with-this	3b-02-eval-call-under-with-this => true:fn\n# exit=0\n
3b-08-eval-declares-undefined	3b-08-eval-declares-undefined => number\n# exit=0\n
3b-10-alias-update-delete-under-function-eval	3b-10-alias-update-delete-under-function-eval => 6:function:true:function:function\n# exit=0\n
3b-14-arrow-eval-arguments-captured-with	3b-14-arrow-eval-arguments-captured-with => number\n# exit=0\n
3b-17-bridge-only-alias-global-eval	Uncaught TypeError: undefined is not a function\nat InvokeFunction in /home/user/js-sjl155-build/c3b-d/Broiler.JS/Broiler.JavaScript.Runtime/JSUndefined.cs:line 74\nat native in /home/user/js-sjl155-build/c3b-d/.snip-3b-17-bridge-only-alias-global-eval.js:line 7\n\n    at InvokeFunction:/home/user/js-sjl155-build/c3b-d/Broiler.JS/Broiler.JavaScript.Runtime/JSUndefined.cs:74,1\n    at native:/home/user/js-sjl155-build/c3b-d/.snip-3b-17-bridge-only-alias-global-eval.js:7,1\n\n\n# exit=1\n
SNIP27
cat > "$F27/rows27.tsv" <<'ROWS27'
d|snippet|3b-02-eval-call-under-with-this	sha256:10d7ff0d2055949fe7a5aefded46b616eb60b649ca019af9053a2a144bce9986	
d|snippet|3b-08-eval-declares-undefined	sha256:26bc4aa6ddcb0afd86662d767c5b8d6de00ba2fd29dee7e69dfb65fca6caf100	
d|snippet|3b-10-alias-update-delete-under-function-eval	sha256:0503eee84cb3f61c9ad2b89b82e89b07d8cb296104a936f4ff8c0c3389149f61	
d|snippet|3b-14-arrow-eval-arguments-captured-with	sha256:80ab619050d49be19ccfdd1ecc3b40552d418e89f926674eb57b94537ce5d976	
d|snippet|3b-17-bridge-only-alias-global-eval	sha256:f976bca279720a77c06041b52789be6cb3b0458cdc17d313de7492e83104270f	
d|snippet|3b-02-eval-call-under-with-this	sha256:10d7ff0d2055949fe7a5aefded46b616eb60b649ca019af9053a2a144bce9986	
d|snippet|3b-08-eval-declares-undefined	sha256:26bc4aa6ddcb0afd86662d767c5b8d6de00ba2fd29dee7e69dfb65fca6caf100	
d|snippet|3b-10-alias-update-delete-under-function-eval	sha256:0503eee84cb3f61c9ad2b89b82e89b07d8cb296104a936f4ff8c0c3389149f61	
d|snippet|3b-14-arrow-eval-arguments-captured-with	sha256:80ab619050d49be19ccfdd1ecc3b40552d418e89f926674eb57b94537ce5d976	
d|snippet|3b-17-bridge-only-alias-global-eval	sha256:f976bca279720a77c06041b52789be6cb3b0458cdc17d313de7492e83104270f	
d|snippet|3b-02-eval-call-under-with-this	sha256:afa2b6db1f4f7eb817e0321b1d241898f8e33c35c3a2b9dad86612b605da27d7	
d|snippet|3b-08-eval-declares-undefined	sha256:01e90b26992ad93b07f1d5233f1c13eab438f0f5ffcf747eff423731bf1271da	
d|snippet|3b-10-alias-update-delete-under-function-eval	sha256:0503eee84cb3f61c9ad2b89b82e89b07d8cb296104a936f4ff8c0c3389149f61	
d|snippet|3b-14-arrow-eval-arguments-captured-with	sha256:0d996fd7bd37861dc65c1209e26363f9a053cecf771f383c435a629b5a26afc0	
d|snippet|3b-17-bridge-only-alias-global-eval	sha256:a7787e43c40ca9fdd45c644aff71e1c11982bcdea9b99d662153cc494fc0aa0b	
ROWS27
cat > "$F27/stop27.txt" <<'STOP27'
STOP d d|snippet|3b-02-eval-call-under-with-this ref=sha256:10d7ff0d2055949fe7a5aefded46b616eb60b649ca019af9053a2a144bce9986 now=sha256:afa2b6db1f4f7eb817e0321b1d241898f8e33c35c3a2b9dad86612b605da27d7 (not in the list)
STOP d d|snippet|3b-08-eval-declares-undefined ref=sha256:26bc4aa6ddcb0afd86662d767c5b8d6de00ba2fd29dee7e69dfb65fca6caf100 now=sha256:01e90b26992ad93b07f1d5233f1c13eab438f0f5ffcf747eff423731bf1271da (not in the list)
STOP d d|snippet|3b-14-arrow-eval-arguments-captured-with ref=sha256:80ab619050d49be19ccfdd1ecc3b40552d418e89f926674eb57b94537ce5d976 now=sha256:0d996fd7bd37861dc65c1209e26363f9a053cecf771f383c435a629b5a26afc0 (not in the list)
STOP d d|snippet|3b-17-bridge-only-alias-global-eval ref=sha256:f976bca279720a77c06041b52789be6cb3b0458cdc17d313de7492e83104270f now=sha256:a7787e43c40ca9fdd45c644aff71e1c11982bcdea9b99d662153cc494fc0aa0b (not in the list)
STOP d d|snippet|3b-02-eval-call-under-with-this prev=sha256:10d7ff0d2055949fe7a5aefded46b616eb60b649ca019af9053a2a144bce9986 now=sha256:afa2b6db1f4f7eb817e0321b1d241898f8e33c35c3a2b9dad86612b605da27d7 (against the previous commit, not allowed; PREV_RULE admitted-and-predicted; the new answer is not admitted against the reference)
STOP d d|snippet|3b-08-eval-declares-undefined prev=sha256:26bc4aa6ddcb0afd86662d767c5b8d6de00ba2fd29dee7e69dfb65fca6caf100 now=sha256:01e90b26992ad93b07f1d5233f1c13eab438f0f5ffcf747eff423731bf1271da (against the previous commit, not allowed; PREV_RULE admitted-and-predicted; the new answer is not admitted against the reference)
STOP d d|snippet|3b-14-arrow-eval-arguments-captured-with prev=sha256:80ab619050d49be19ccfdd1ecc3b40552d418e89f926674eb57b94537ce5d976 now=sha256:0d996fd7bd37861dc65c1209e26363f9a053cecf771f383c435a629b5a26afc0 (against the previous commit, not allowed; PREV_RULE admitted-and-predicted; the new answer is not admitted against the reference)
STOP d d|snippet|3b-17-bridge-only-alias-global-eval prev=sha256:f976bca279720a77c06041b52789be6cb3b0458cdc17d313de7492e83104270f now=sha256:a7787e43c40ca9fdd45c644aff71e1c11982bcdea9b99d662153cc494fc0aa0b (against the previous commit, not allowed; PREV_RULE admitted-and-predicted; the new answer is not admitted against the reference)
STOP27
t "27a SNIP27 is 5 of b1/c3b-g/d/snippets' outputs (sum)" b529eab6ba0fefc7565c0c4c66642a74f9cf4cc03325b7420b4e7d2754cb2af7 "$(sha256sum "$F27/snip27.tsv" | cut -d' ' -f1)"
t "27a ROWS27 is the 15 real rows.tsv lines, verbatim (sum)" c84d33ca548390ba222a1f1a561f54bbfb8a53790cc823cdcce47b133557f32a "$(sha256sum "$F27/rows27.tsv" | cut -d' ' -f1)"
t "27a STOP27 is b1/c3b-g/d/check-step.txt's 8 STOP lines, verbatim (sum)" f0b67ab8e14c81a36049e856e1ce2a5c5fe03f17391b3545a3a6e1be0e10bf43 "$(sha256sum "$F27/stop27.txt" | cut -d' ' -f1)"
head -5 "$F27/rows27.tsv" > "$F27/rows27-ref.tsv"; sed -n '6,10p' "$F27/rows27.tsv" > "$F27/rows27-3a.tsv"; tail -5 "$F27/rows27.tsv" > "$F27/rows27-3b.tsv"
t "27a the reference's and commit 3a's lines are equal for the 5" same "$(cmp -s "$F27/rows27-ref.tsv" "$F27/rows27-3a.tsv" && echo same || echo differ)"
# alt27 <name> <old text> <new text>: SNIP27 with <old text> replaced by <new text> in that one output, on stdout
alt27() { python3 -I -B -c 'import sys
for l in open(sys.argv[1], encoding="utf-8"):
    n, _, o = l.rstrip("\n").partition("\t")
    if n == sys.argv[2]:
        assert sys.argv[3] in o
        o = o.replace(sys.argv[3], sys.argv[4])
    sys.stdout.write("%s\t%s\n" % (n, o))' "$F27/snip27.tsv" "$1" "$2" "$3"; }
mkdir -p "$F27/ref/d" "$F27/prev/d"; cp "$F27/rows27-ref.tsv" "$F27/ref/d/rows.tsv"; cp "$F27/rows27-3a.tsv" "$F27/prev/d/rows.tsv"; hashf "$F27/ref/d"; hashf "$F27/prev/d"
# the allow fixture (129a's 4 rows, previous = commit 3a's = the reference's answer, new = 3b's) and the pairs it names
python3 -I -B -c 'import sys
rows = [l.rstrip("\n").split("\t") for l in open(sys.argv[1], encoding="utf-8")]
pre, now = dict((r[0], r[1]) for r in rows[5:10]), dict((r[0], r[1]) for r in rows[10:])
keys = sorted({l.split(" ")[2] for l in open(sys.argv[2], encoding="utf-8")})
open(sys.argv[3], "w").write("".join("d\t%s\t%s\t%s\tfixture: answer 129a row\n" % (k, pre[k], now[k]) for k in keys))
open(sys.argv[4], "w").write("".join("%s\t%s\t%s\n" % (k, pre[k], now[k]) for k in sorted(keys)))' "$F27/rows27.tsv" "$F27/stop27.txt" "$F27/allow27.txt" "$F27/pairs27.tsv"
t "27a the allow fixture's 4 rows are of check-step's form" yes "$(rc_of $CS allow-check --allow "$F27/allow27.txt" > "$F27/allow27.rc"; has '^ALLOW OK .* rows=4 ')"
t "27a ... its allow-check rc (v13 fix 10)" 0 "$(cat "$F27/allow27.rc")"
# the list without 129a's rows: the real list less its 4 "(129a; ...)" lines, nothing else changed
grep -vP '\(129a; (toward|away)\)$' "$HERE/admit-v13.tsv" > "$F27/admit-old.tsv" || true
t "27b the list without 129a's rows is the real list less 4 lines" 4 "$(( $(wc -l < "$HERE/admit-v13.tsv") - $(wc -l < "$F27/admit-old.tsv") ))"
mk26 "$F27/now-old" "$F27/snip27.tsv"
t "27b under it, with the allow file, the real rows stop (rc 10)" 10 "$(rc_of $CS check --step d --dir "$F27/now-old" --ref "$F27/ref/d" --prev "$F27/prev/d" --prev-rule admitted-and-predicted --admit "$F27/admit-old.tsv" --allow "$F27/allow27.txt" --norm "$N27")"
t "27b ... with exactly RB-10's 8 STOP lines" same "$(grep '^STOP ' "$F27/now-old/check-step.txt" | cmp -s - "$F27/stop27.txt" && echo same || echo differ)"
t "27b the fixture's 5 rows equal b1/c3b-g/d/rows.tsv's lines (3b-17 normalised to a7787e43)" same "$(grep '^d|snippet|' "$F27/now-old/rows.tsv" | cmp -s - "$F27/rows27-3b.tsv" && echo same || echo differ)"
t "27c the real list: 4 rows by 129a's text, exact on both sides, its last 4 lines" "4 4 4" "$(grep -cP '\(129a; (toward|away)\)$' "$HERE/admit-v13.tsv") $(grep -cP '^d\td\|snippet\|[A-Za-z0-9._-]+\texact:sha256:[0-9a-f]{64}\texact:sha256:[0-9a-f]{64}\tdesign-3b-amendment-2026-12-15-129a\.md:[0-9]+ \(129a; (toward|away)\)$' "$HERE/admit-v13.tsv") $(grep -vP '\((140a|141a); toward\)$' "$HERE/admit-v13.tsv" | tail -4 | grep -cP '\(129a; (toward|away)\)$' || true)"
grep -P '\(129a; (toward|away)\)$' "$HERE/admit-v13.tsv" | awk -F'\t' '{print $2 "\t" substr($3, 7) "\t" substr($4, 7)}' | LC_ALL=C sort > "$F27/admit-pairs.tsv"
t "27c the rows name exactly the 4 keys at the real reference and 3b answers" same "$(cmp -s "$F27/admit-pairs.tsv" "$F27/pairs27.tsv" && echo same || echo differ)"
t "27c 3 toward and 1 away, the away 3b-17" "3 1 1" "$(grep -cP '\(129a; toward\)$' "$HERE/admit-v13.tsv") $(grep -cP '\(129a; away\)$' "$HERE/admit-v13.tsv") $(grep -cP '^d\td\|snippet\|3b-17-bridge-only-alias-global-eval\t.*\(129a; away\)$' "$HERE/admit-v13.tsv")"
mk26 "$F27/now-new" "$F27/snip27.tsv"
t "27d under the real list, with the allow file, nothing stops (rc 0)" 0 "$(rc_of $CS check --step d --dir "$F27/now-new" --ref "$F27/ref/d" --prev "$F27/prev/d" --prev-rule admitted-and-predicted --admit "$HERE/admit-v13.tsv" --allow "$F27/allow27.txt" --norm "$N27")"
t "27d SUMMARY: no STOP, 8 NOTEs" yes "$(has '^SUMMARY d stop=0 note=8 ' "$F27/now-new/check-step.txt")"
t "27d each of the 4 is a NOTE against the reference by its 129a row" 4 "$(grep -cE '^NOTE d d\|snippet\|[^ ]+ ref=sha256:[0-9a-f]{64} now=sha256:[0-9a-f]{64} \(admit-v13\.tsv:[0-9]+: design-3b-amendment-2026-12-15-129a\.md:[0-9]+ \(129a; (toward|away)\)\)$' "$F27/now-new/check-step.txt" || true)"
t "27d ... and allowed against the previous commit by its allow row" 4 "$(grep -cE '^NOTE d d\|snippet\|[^ ]+ prev=sha256:[0-9a-f]{64} now=sha256:[0-9a-f]{64} \(against the previous commit, allowed \(.*/allow27\.txt:[0-9]+\)\)$' "$F27/now-new/check-step.txt" || true)"
grep '^NOTE ' "$F27/now-new/check-step.txt" | awk '{print $3}' > "$F27/note-keys.txt"; awk '{print $3}' "$F27/stop27.txt" > "$F27/stop-keys.txt"
t "27d the NOTE keys are exactly the 8 STOP keys of the real run" same "$(cmp -s "$F27/note-keys.txt" "$F27/stop-keys.txt" && echo same || echo differ)"
t "27d the unmoved control gives no line" no "$(has 'd\|snippet\|3b-10-alias-update-delete-under-function-eval' "$F27/now-new/check-step.txt")"
# 27e: 3b-17 at another output: its stack's JSUndefined.cs line 74 -> 75 (a drift 129a's text sends to a new owner question)
alt27 3b-17-bridge-only-alias-global-eval 'JSUndefined.cs:line 74' 'JSUndefined.cs:line 75' >"$F27/snip27-e.tsv"
t "27e one output changed in the fixture" 1 "$(diff "$F27/snip27.tsv" "$F27/snip27-e.tsv" | grep -c '^>' || true)"
mk26 "$F27/now-e" "$F27/snip27-e.tsv"
t "27e under the real list it stops (rc 10)" 10 "$(rc_of $CS check --step d --dir "$F27/now-e" --ref "$F27/ref/d" --prev "$F27/prev/d" --prev-rule admitted-and-predicted --admit "$HERE/admit-v13.tsv" --allow "$F27/allow27.txt" --norm "$N27")"
t "27e against the reference: not in the list" yes "$(has '^STOP d d\|snippet\|3b-17-bridge-only-alias-global-eval ref=sha256:f976bca279720a77c06041b52789be6cb3b0458cdc17d313de7492e83104270f now=sha256:[0-9a-f]{64} \(not in the list\)$' "$F27/now-e/check-step.txt")"
t "27e ... the new answer is not 129a's a7787e43" no "$(has 'now=sha256:a7787e43' "$F27/now-e/check-step.txt")"
t "27e against the previous commit: not admitted against the reference" yes "$(has '^STOP d d\|snippet\|3b-17-bridge-only-alias-global-eval prev=sha256:f976bca2[0-9a-f]{56} now=sha256:[0-9a-f]{64} \(against the previous commit, not allowed; PREV_RULE admitted-and-predicted; the new answer is not admitted against the reference\)$' "$F27/now-e/check-step.txt")"
t "27e exactly those two stop; the other 3 are NOTEs on both sides" yes "$(has '^SUMMARY d stop=2 note=6 ' "$F27/now-e/check-step.txt")"
# 27f: a snippet outside the 4 and outside 125a's 29 that moves (the control 3b-10)
alt27 3b-10-alias-update-delete-under-function-eval '=> 6:' '=> 7:' >"$F27/snip27-f.tsv"
t "27f one output changed in the fixture (v13 fix 10)" 1 "$(diff "$F27/snip27.tsv" "$F27/snip27-f.tsv" | grep -c '^>' || true)"
mk26 "$F27/now-f" "$F27/snip27-f.tsv"
t "27f the control is in neither dated text's rows nor the allow file" "0 0" "$(grep -cP '^d\td\|snippet\|3b-10-.*\((125a|129a); ' "$HERE/admit-v13.tsv" || true) $(grep -c '3b-10' "$F27/allow27.txt" || true)"
t "27f a move outside the 4 stops under the real list (rc 10)" 10 "$(rc_of $CS check --step d --dir "$F27/now-f" --ref "$F27/ref/d" --prev "$F27/prev/d" --prev-rule admitted-and-predicted --admit "$HERE/admit-v13.tsv" --allow "$F27/allow27.txt" --norm "$N27")"
t "27f against the reference: not in the list" yes "$(has '^STOP d d\|snippet\|3b-10-alias-update-delete-under-function-eval ref=sha256:0503eee84cb3f61c9ad2b89b82e89b07d8cb296104a936f4ff8c0c3389149f61 now=sha256:[0-9a-f]{64} \(not in the list\)$' "$F27/now-f/check-step.txt")"
t "27f ... and against the previous commit; the 4 are NOTEs" yes "$([ "$(has '^STOP d d\|snippet\|3b-10-alias-update-delete-under-function-eval prev=sha256:0503eee8' "$F27/now-f/check-step.txt")" = yes ] && [ "$(has '^SUMMARY d stop=2 note=8 ' "$F27/now-f/check-step.txt")" = yes ] && echo yes || echo no)"
# 27g: mk-admit's reader of the 129a text, on a copy of the real text beside a copy of the script
M27=$ROOT/m27; mkdir -p "$M27/v13/scripts" "$M27/rb9c"
cp "$HERE/mk-admit-v13.py" "$M27/v13/scripts/"; cp "$(dirname "$V13DIR")/rb9c/design-3b-amendment-2026-12-15-129a.md" "$M27/rb9c/"
D129=$M27/rb9c/design-3b-amendment-2026-12-15-129a.md
R129='import importlib.util, sys
sp = importlib.util.spec_from_file_location("mka", sys.argv[1]); m = importlib.util.module_from_spec(sp); sp.loader.exec_module(m)
for n, k, a, b, d in m.dated_129a():
    print("d\t%s\texact:%s\texact:%s\tdesign-3b-amendment-2026-12-15-129a.md:%d (129a; %s)" % (k, a, b, n, d))'
t "27g dated_129a() reads the real text's 4 rows (rc 0)" 0 "$(rc_of python3 -I -B -c "$R129" "$M27/v13/scripts/mk-admit-v13.py")"
grep -vP '\((140a|141a); toward\)$' "$HERE/admit-v13.tsv" | tail -4 > "$F27/admit-tail4.tsv"
t "27g ... equal to the real list's last 4 lines" same "$(cmp -s "$F27/admit-tail4.tsv" "$LAST" && echo same || echo differ)"
printf 'x' >> "$D129"
t "27g a text one byte longer is refused by its sum (rc 1, nothing returned)" 1 "$(rc_of python3 -I -B -c "$R129" "$M27/v13/scripts/mk-admit-v13.py")"
t "27g ... the refusal names the pinned sum" yes "$(has 'design-3b-amendment-2026-12-15-129a\.md has sha256 [0-9a-f]{64}, not bae9fbbd0b889c9a4f82e96a671f511b14cde4dc200293769d56459cd723ca18; nothing written$')"
t "27g ... and nothing returned: the refusal is the only line, no row (v13 fix 10)" "1 0" "$(grep -c . "$LAST") $(grep -c '^d' "$LAST" || true)"
# 27h (v13 fix 10): with no allow file the 4 are admitted against the reference and stop against the previous commit,
# each naming the missing allow row (26g's form)
mk26 "$F27/now-h" "$F27/snip27.tsv"
t "27h under the real list with no allow file the 4 stop against the previous commit (rc 10)" 10 "$(rc_of $CS check --step d --dir "$F27/now-h" --ref "$F27/ref/d" --prev "$F27/prev/d" --prev-rule admitted-and-predicted --admit "$HERE/admit-v13.tsv" --norm "$N27")"
t "27h ... 4 NOTEs against the reference, 4 STOPs naming the missing allow row" yes "$([ "$(grep -c 'no allow-file row names it with both answers)$' "$F27/now-h/check-step.txt")" = 4 ] && [ "$(has '^SUMMARY d stop=4 note=4 ' "$F27/now-h/check-step.txt")" = yes ] && echo yes || echo no)"
# 27i (v13 fix 10): main()'s refusal of a key in both dated texts, on the copy under $M27, with the merged files' reader
# and both dated readers stubbed to share one key; --out is the copy's own admit-v13.tsv (confine's exact path)
RBOTH='import importlib.util, sys
sp = importlib.util.spec_from_file_location("mka", sys.argv[1]); m = importlib.util.module_from_spec(sp); sp.loader.exec_module(m)
row = (1, "d|snippet|x27i", "sha256:" + "0" * 64, "sha256:" + "1" * 64, "toward")
m.show = lambda *a: ""
m.dated_125a = lambda: [row]
m.dated_129a = lambda: [row]
sys.argv = ["mk-admit-v13.py", "--repo", "x", "--commit", "0" * 40, "--out", sys.argv[2]]
m.main()'
t "27i a key in both dated texts is refused (rc 1)" 1 "$(rc_of python3 -I -B -c "$RBOTH" "$M27/v13/scripts/mk-admit-v13.py" "$M27/v13/scripts/admit-v13.tsv")"
t "27i ... the refusal names both texts" yes "$(has "^mk-admit-v13\.py: a key is in both 125a's and 129a's dated texts; nothing written$")"
t "27i ... and nothing written" no "$([ -e "$M27/v13/scripts/admit-v13.tsv" ] && echo yes || echo no)"

echo "== 28. v13 fix 12 (answers 140a, 141a): commit 3e's six step-d snippet rows admitted against the reference; answer 140a's B-1 reference list from 3e (lib-v13.sh)"
# The fixtures, copied on 2026-12-16 (v13 fix 12), each held to its recorded sum below:
# - SNIP28: 8 snippet outputs, one line each (the name, a TAB, the output with each line end written as the two
#   characters \n): node v22's outputs of the 6 keys answers 140a and 141a admit (rb20/work/design/predicted-outputs,
#   design-3e 7.3), 3b-17-bridge-only-alias-global-eval at $REF/d's output (function:2, the reference's own answer), and
#   the unmoved control 3a-39-arrow-var-arguments at b1/c3d-g/d's output;
# - ROWS28: the 8 keys' rows.tsv lines, verbatim: 8 of $REF/d/rows.tsv, then 8 of b1/c3d-g/d/rows.tsv (commit 3d).
# 28a: the fixtures and the allow fixture (98a; the 7 moved keys, previous = 3d's, new = the SHA-256 form of SNIP28's
# output), whose 6 admitted rows are the dated text's block; 28b: the list without fix 12's rows stops the 6 on both
# sides (3b-17 allowed: its new answer is the reference's); 28c: the real list holds exactly fix 12's 6 rows, exact on
# both sides, its last 6 lines, by the dated text; 28d: under it, with the allow file (commit 3e), rc 0 and 13 NOTEs;
# 28e: the same moves with no allow file (as commit 3d ran, A3_ALLOW unset) stop against the previous commit, so the
# rows, which carry no commit id (rulings (lv) R-1, (lxviii)(4)), admit nothing at 3d; 28f: one of the 6 at another
# output still stops; 28g: mk-admit's dated_140a() on a copy of the real dated text gives the real list's last 6 lines,
# a text one byte off is refused by its sum, and a key in 140a's text and an earlier one is refused.
# 28h-28n: answer 140a's list (v13/docs/b1probe-ref-2026-12-16-140a.tsv, pinned in lib as B1REF_EXT_SHA256): lib's
# b1ref-list-for gives it from 3e and config's B1REF_LIST before; check-step reads ff2-arrow-destructured against its
# manifest at 3e and later and against the reference at 3d and before; lib's b1ref_ext_check refuses an id outside the
# order, an id before 3e, a missing list, an edited list (not at its pin), an unlisted list, a list not of 105a's form and
# a list not recorded by the first launch of a commit after B1REF_EXT_BASE, each by its own branch; run-step refuses a 3e
# step d on the same branches and passes the list once they hold, and reads config's list alone at 3d. Section 28
# compares through files and pipes only (no process substitution, no null-device redirect); it sets the fixture's
# launch-events.log aside while it runs (section 23 leaves a start line 30 minutes back) and puts it back.
F28=$ROOT/f28; mkdir -p "$F28"; T28=$'\t'
EXT28=$V13DIR/docs/b1probe-ref-2026-12-16-140a.tsv; DT28=$V13DIR/docs/admit-3e-140a-141a-2026-12-16.md
RL28=$(dirname "$V13DIR")/b1/notes/dated/b1probe-ref-2026-12-12.tsv
cat > "$F28/snip28.tsv" <<'SNIP28'
s12-function-kinds	fk-declaration-simple => 9,number\nfk-declaration-non-simple => 1,number\nfk-expression-named-simple => 9,number\nfk-expression-destructured => 1,number\nfk-arrow-simple => 1,number\nfk-arrow-non-simple => 1,number\nfk-object-method-simple => 9,number\nfk-object-method-rest => 1,number\nfk-object-computed-method => 9\nfk-object-getter => object,0\nfk-object-setter-simple => 9\nfk-object-setter-destructured => 1\nfk-object-generator-method => 1\nfk-object-async-method => 9\nfk-generator-declaration => 9\nfk-generator-expression-default => 1\nfk-async-declaration => 1\nfk-async-arrow => 1,number\nfk-class-constructor => 1\nfk-derived-constructor => 1\nfk-class-method => 1,number\nfk-class-static-method => 1,2,3\nfk-class-accessors => 0,4\nfk-class-generator-method => 1\nfk-class-field-arrow => 3\nfk-default-constructor-with-field => 1,2\nfk-nested-same-shape => 9,1\n# exit=0\n
3a-38-param-named-arguments	3a-38-param-named-arguments => number\n# exit=0\n
3a-10-arrow-at-program	3a-10-arrow-at-program => function|undefined\n# exit=0\n
3a-21-arrow-param-eval	3a-21-arrow-param-eval => param|undefined\n# exit=0\n
3a-41-nonsimple-var-arguments	3a-41-nonsimple-var-arguments => object|function\n# exit=0\n
s12-offset-key	key-plain => local\nkey-paren => local\nkey-paren-twice => local\nkey-two-on-one-line => 3\nkey-in-eval-code => outerinner\nkey-in-eval-code-paren => innerouter\nkey-template-source => 6\nkey-in-arrow => arrow\nkey-in-method => method\nkey-in-field => field\nkey-in-static-block => static\nkey-in-computed-key => key\nkey-in-default-parameter => 7\nkey-in-catch => caught\nkey-in-strict-function => strict\nkey-in-generator => gen\nkey-comma-is-indirect => undefined\nkey-member-is-indirect => undefined\nkey-optional-is-indirect => undefined\nkey-in-heritage => heritage\n# exit=0\n
3b-17-bridge-only-alias-global-eval	3b-17-bridge-only-alias-global-eval => function:2\n# exit=0\n
3a-39-arrow-var-arguments	3a-39-arrow-var-arguments => undefined|function\n# exit=0\n
SNIP28
cat > "$F28/rows28.tsv" <<'ROWS28'
d|snippet|s12-function-kinds	sha256:9a59c7844bde3dcd71d3300d71233a0a6cb278ba1e784d345a5b29caa4412563	
d|snippet|3a-38-param-named-arguments	sha256:770d06a5fa38893100c8ffef1ff6760bb99d2a5679906a320068fadab80b85cd	
d|snippet|3a-10-arrow-at-program	sha256:73044121e1cd1c159f6009f2c3f592e38668142fc969a7440e6d922dae0b9b0f	
d|snippet|3a-21-arrow-param-eval	sha256:139f8e3959ee54d337988367c6bcffa0d89f25e3299c28c10a17064b0442405c	
d|snippet|3a-41-nonsimple-var-arguments	sha256:62e6d259f5621c6754eaad0625792505979414620bf42e71b72f52f2e02dac32	
d|snippet|s12-offset-key	sha256:5f5ba20ac450a966473f2a0554579d15579b0a7b37b55e4c56636479f7d502dd	
d|snippet|3b-17-bridge-only-alias-global-eval	sha256:f976bca279720a77c06041b52789be6cb3b0458cdc17d313de7492e83104270f	
d|snippet|3a-39-arrow-var-arguments	sha256:a065c8a28992177bbc6c7bfa451907e60057197663b80b07f4a2736ea4eb845a	
d|snippet|s12-function-kinds	sha256:9a59c7844bde3dcd71d3300d71233a0a6cb278ba1e784d345a5b29caa4412563	
d|snippet|3a-38-param-named-arguments	sha256:770d06a5fa38893100c8ffef1ff6760bb99d2a5679906a320068fadab80b85cd	
d|snippet|3a-10-arrow-at-program	sha256:73044121e1cd1c159f6009f2c3f592e38668142fc969a7440e6d922dae0b9b0f	
d|snippet|3a-21-arrow-param-eval	sha256:139f8e3959ee54d337988367c6bcffa0d89f25e3299c28c10a17064b0442405c	
d|snippet|3a-41-nonsimple-var-arguments	sha256:62e6d259f5621c6754eaad0625792505979414620bf42e71b72f52f2e02dac32	
d|snippet|s12-offset-key	sha256:5f5ba20ac450a966473f2a0554579d15579b0a7b37b55e4c56636479f7d502dd	
d|snippet|3b-17-bridge-only-alias-global-eval	sha256:a7787e43c40ca9fdd45c644aff71e1c11982bcdea9b99d662153cc494fc0aa0b	
d|snippet|3a-39-arrow-var-arguments	sha256:a065c8a28992177bbc6c7bfa451907e60057197663b80b07f4a2736ea4eb845a	
ROWS28
t "28a SNIP28: node's 6 outputs, the reference's 3b-17 and 3d's 3a-39 (sum)" df3bc46c9e0a1fc04292f4aa93ed17b77f5d39d970d807b28ed88a2439247fa6 "$(sha256sum "$F28/snip28.tsv" | cut -d' ' -f1)"
t "28a ROWS28: the 8 keys' lines of \$REF/d/rows.tsv, then of b1/c3d-g/d/rows.tsv, verbatim (sum)" 810012fde53dbce9a646720491846cb5db3556241c681928fd6d9abb0a58a6af "$(sha256sum "$F28/rows28.tsv" | cut -d' ' -f1)"
head -8 "$F28/rows28.tsv" > "$F28/rows28-ref.tsv"; tail -8 "$F28/rows28.tsv" > "$F28/rows28-3d.tsv"
mkdir -p "$F28/ref/d" "$F28/prev/d"; cp "$F28/rows28-ref.tsv" "$F28/ref/d/rows.tsv"; cp "$F28/rows28-3d.tsv" "$F28/prev/d/rows.tsv"; hashf "$F28/ref/d"; hashf "$F28/prev/d"
# the allow fixture: each key whose SNIP28 output's SHA-256 form differs from 3d's answer, previous = 3d's, new = that form;
# and the 6 (key, previous, new) whose previous answer is the reference's, beside the dated text's block (key, reference, new)
python3 -I -B -c 'import hashlib, sys
snip = [l.rstrip("\n").split("\t", 1) for l in open(sys.argv[1], encoding="utf-8")]
rows = [l.rstrip("\n").split("\t") for l in open(sys.argv[2], encoding="utf-8")]
ref, d3 = dict((r[0], r[1]) for r in rows[:8]), dict((r[0], r[1]) for r in rows[8:])
out, pairs = [], []
for n, x in snip:
    k = "d|snippet|" + n
    now = "sha256:" + hashlib.sha256(x.replace("\\n", "\n").encode("utf-8")).hexdigest()
    if now != d3[k]:
        out.append("d\t%s\t%s\t%s\tfixture: v13 fix 12 allow row\n" % (k, d3[k], now))
        if d3[k] == ref[k]:
            pairs.append("%s\t%s\t%s\n" % (k, ref[k], now))
open(sys.argv[3], "w").write("".join(out)); open(sys.argv[4], "w").write("".join(sorted(pairs)))
blk, on = [], False
for l in open(sys.argv[5], encoding="utf-8"):
    l = l.rstrip("\n")
    if l == "```admit-140a-141a": on = True; continue
    if on and l == "```": break
    if on: f = l.split("\t"); blk.append("%s\t%s\t%s\n" % (f[0], f[1], f[2]))
open(sys.argv[6], "w").write("".join(sorted(blk)))' "$F28/snip28.tsv" "$F28/rows28.tsv" "$F28/allow28.txt" "$F28/pairs28.tsv" "$DT28" "$F28/block28.tsv"
t "28a the allow fixture's 7 rows are of check-step's form" yes "$(rc_of $CS allow-check --allow "$F28/allow28.txt" > "$F28/allow28.rc"; has '^ALLOW OK .* rows=7 ')"
t "28a ... its allow-check rc" 0 "$(cat "$F28/allow28.rc")"
t "28a its 6 rows from the reference's answer are the dated text's block (key, reference, new), and 3b-17 the seventh" "same 6 yes" "$(cmp -s "$F28/pairs28.tsv" "$F28/block28.tsv" && echo same || echo differ) $(grep -c . "$F28/block28.tsv") $(has "^d${T28}d\|snippet\|3b-17-bridge-only-alias-global-eval${T28}sha256:a7787e43[0-9a-f]{56}${T28}sha256:f976bca2[0-9a-f]{56}${T28}" "$F28/allow28.txt")"
t "28a the allow fixture's fields 1-4 are the rows of the design's allow draft (rb20/allow-prev-3e.draft.tsv)" same "$(python3 -I -B -c 'import sys
a = sorted("\t".join(l.rstrip("\n").split("\t")[:4]) for l in open(sys.argv[1], encoding="utf-8") if l.strip())
b = sorted("\t".join(l.rstrip("\n").split("\t")[:4]) for l in open(sys.argv[2], encoding="utf-8") if l.strip() and not l.startswith("#"))
print("same" if a == b and len(a) == 7 else "differ")' "$F28/allow28.txt" "$(dirname "$V13DIR")/rb20/allow-prev-3e.draft.tsv")"
# 28b: the list without fix 12's rows: the real list less its 6 "(140a; toward)" and "(141a; toward)" lines
grep -vP '\((140a|141a); toward\)$' "$HERE/admit-v13.tsv" > "$F28/admit-old.tsv" || true
t "28b the list without fix 12's rows is the real list less 6 lines" 6 "$(( $(wc -l < "$HERE/admit-v13.tsv") - $(wc -l < "$F28/admit-old.tsv") ))"
mk26 "$F28/now-old" "$F28/snip28.tsv"
t "28b under it, with the allow file, the 6 stop (rc 10)" 10 "$(rc_of $CS check --step d --dir "$F28/now-old" --ref "$F28/ref/d" --prev "$F28/prev/d" --prev-rule admitted-and-predicted --admit "$F28/admit-old.tsv" --allow "$F28/allow28.txt")"
t "28b ... 12 STOPs (6 not in the list, 6 not admitted against the reference) and 3b-17 allowed" "yes 6 6" "$(has '^SUMMARY d stop=12 note=1 ' "$F28/now-old/check-step.txt") $(grep -c ' (not in the list)$' "$F28/now-old/check-step.txt" || true) $(grep -c 'the new answer is not admitted against the reference)$' "$F28/now-old/check-step.txt" || true)"
t "28b the fixture's 8 rows are the dated text's new answers, the reference's 3b-17 and 3d's 3a-39" yes "$(grep '^d|snippet|' "$F28/now-old/rows.tsv" | cut -f1,2 | LC_ALL=C sort > "$F28/now-rows.tsv"; { cut -f1,3 "$F28/block28.tsv"; grep -P '^d\|snippet\|(3b-17|3a-39)' "$F28/rows28-ref.tsv" | cut -f1,2; } | LC_ALL=C sort | cmp -s - "$F28/now-rows.tsv" && echo yes || echo no)"
# 28c: the real list
grep -P '\((140a|141a); toward\)$' "$HERE/admit-v13.tsv" | awk -F'\t' '{print $2 "\t" substr($3, 7) "\t" substr($4, 7)}' | LC_ALL=C sort > "$F28/admit-pairs.tsv" || true
t "28c the real list: 6 rows by fix 12's text, exact on both sides, its last 6 lines" "6 6 6" "$(grep -cP '\((140a|141a); toward\)$' "$HERE/admit-v13.tsv") $(grep -cP '^d\td\|snippet\|[A-Za-z0-9._-]+\texact:sha256:[0-9a-f]{64}\texact:sha256:[0-9a-f]{64}\tadmit-3e-140a-141a-2026-12-16\.md:[0-9]+ \((140a|141a); toward\)$' "$HERE/admit-v13.tsv") $(tail -6 "$HERE/admit-v13.tsv" | grep -cP '\((140a|141a); toward\)$' || true)"
t "28c the rows name exactly the dated text's 6 keys at its reference and new answers" same "$(cmp -s "$F28/admit-pairs.tsv" "$F28/block28.tsv" && echo same || echo differ)"
t "28c 2 rows by 140a (s12-function-kinds, 3a-38) and 4 by 141a" "2 4 2" "$(grep -cP '\(140a; toward\)$' "$HERE/admit-v13.tsv") $(grep -cP '\(141a; toward\)$' "$HERE/admit-v13.tsv") $(grep -cP '^d\td\|snippet\|(s12-function-kinds|3a-38-param-named-arguments)\t.*\(140a; toward\)$' "$HERE/admit-v13.tsv")"
t "28c no admission row for 3b-17's return to the reference's answer (check-step's ref_ok)" 0 "$(grep -cP '^d\td\|snippet\|3b-17-bridge-only-alias-global-eval\texact:sha256:a7787e43' "$HERE/admit-v13.tsv" || true)"
# 28d: commit 3e, under the real list with the allow file
mk26 "$F28/now-new" "$F28/snip28.tsv"
t "28d under the real list, with the allow file, nothing stops (rc 0)" 0 "$(rc_of $CS check --step d --dir "$F28/now-new" --ref "$F28/ref/d" --prev "$F28/prev/d" --prev-rule admitted-and-predicted --admit "$HERE/admit-v13.tsv" --allow "$F28/allow28.txt")"
t "28d SUMMARY: no STOP, 13 NOTEs" yes "$(has '^SUMMARY d stop=0 note=13 ' "$F28/now-new/check-step.txt")"
t "28d each of the 6 is a NOTE against the reference by its fix 12 row" 6 "$(grep -cE '^NOTE d d\|snippet\|[^ ]+ ref=sha256:[0-9a-f]{64} now=sha256:[0-9a-f]{64} \(admit-v13\.tsv:[0-9]+: admit-3e-140a-141a-2026-12-16\.md:[0-9]+ \((140a|141a); toward\)\)$' "$F28/now-new/check-step.txt" || true)"
t "28d ... and the 7 are allowed against the previous commit by their allow rows" 7 "$(grep -cE '^NOTE d d\|snippet\|[^ ]+ prev=sha256:[0-9a-f]{64} now=sha256:[0-9a-f]{64} \(against the previous commit, allowed \(.*/allow28\.txt:[0-9]+\)\)$' "$F28/now-new/check-step.txt" || true)"
t "28d 3b-17 gives no line against the reference, the control none at all" "no no" "$(has '^[A-Z]+ d d\|snippet\|3b-17-bridge-only-alias-global-eval ref=' "$F28/now-new/check-step.txt") $(has 'd\|snippet\|3a-39-arrow-var-arguments' "$F28/now-new/check-step.txt")"
# 28e: the same moves with no allow file, as commit 3d ran (A3_ALLOW unset): each stops against the previous commit
mk26 "$F28/now-3d" "$F28/snip28.tsv"
t "28e the same moves with no allow file stop against the previous commit (rc 10)" 10 "$(rc_of $CS check --step d --dir "$F28/now-3d" --ref "$F28/ref/d" --prev "$F28/prev/d" --prev-rule admitted-and-predicted --admit "$HERE/admit-v13.tsv")"
t "28e ... 6 NOTEs against the reference, 7 STOPs naming the missing allow row" "yes 7" "$(has '^SUMMARY d stop=7 note=6 ' "$F28/now-3d/check-step.txt") $(grep -c 'no allow-file row names it with both answers)$' "$F28/now-3d/check-step.txt" || true)"
# 28f: s12-function-kinds at another output (fk-async-arrow left at 3d's undefined,undefined)
python3 -I -B -c 'import sys
for l in open(sys.argv[1], encoding="utf-8"):
    n, _, x = l.rstrip("\n").partition("\t")
    if n == "s12-function-kinds":
        assert "fk-async-arrow => 1,number" in x
        x = x.replace("fk-async-arrow => 1,number", "fk-async-arrow => undefined,undefined")
    sys.stdout.write("%s\t%s\n" % (n, x))' "$F28/snip28.tsv" > "$F28/snip28-f.tsv"
t "28f one output changed in the fixture" 1 "$(diff "$F28/snip28.tsv" "$F28/snip28-f.tsv" | grep -c '^>' || true)"
mk26 "$F28/now-f" "$F28/snip28-f.tsv"
t "28f under the real list, with the allow file, it stops (rc 10)" 10 "$(rc_of $CS check --step d --dir "$F28/now-f" --ref "$F28/ref/d" --prev "$F28/prev/d" --prev-rule admitted-and-predicted --admit "$HERE/admit-v13.tsv" --allow "$F28/allow28.txt")"
t "28f against the reference: not in the list" yes "$(has '^STOP d d\|snippet\|s12-function-kinds ref=sha256:9a59c7844bde3dcd71d3300d71233a0a6cb278ba1e784d345a5b29caa4412563 now=sha256:[0-9a-f]{64} \(not in the list\)$' "$F28/now-f/check-step.txt")"
t "28f ... and against the previous commit; the other 6 as in 28d" yes "$([ "$(has '^STOP d d\|snippet\|s12-function-kinds prev=sha256:9a59c784' "$F28/now-f/check-step.txt")" = yes ] && [ "$(has '^SUMMARY d stop=2 note=11 ' "$F28/now-f/check-step.txt")" = yes ] && echo yes || echo no)"
# 28g: mk-admit's reader of the dated text, on a copy of the real text beside a copy of the script
M28=$ROOT/m28; mkdir -p "$M28/v13/scripts" "$M28/v13/docs"
cp "$HERE/mk-admit-v13.py" "$M28/v13/scripts/"; cp "$DT28" "$M28/v13/docs/"
D140=$M28/v13/docs/admit-3e-140a-141a-2026-12-16.md
R140='import importlib.util, sys
sp = importlib.util.spec_from_file_location("mka", sys.argv[1]); m = importlib.util.module_from_spec(sp); sp.loader.exec_module(m)
for n, k, a, b, d, ans in m.dated_140a():
    print("d\t%s\texact:%s\texact:%s\tadmit-3e-140a-141a-2026-12-16.md:%d (%s; %s)" % (k, a, b, n, ans, d))'
t "28g dated_140a() reads the real text's 6 rows (rc 0)" 0 "$(rc_of python3 -I -B -c "$R140" "$M28/v13/scripts/mk-admit-v13.py")"
tail -6 "$HERE/admit-v13.tsv" > "$F28/admit-tail6.tsv"
t "28g ... equal to the real list's last 6 lines" same "$(cmp -s "$F28/admit-tail6.tsv" "$LAST" && echo same || echo differ)"
printf 'x' >> "$D140"
t "28g a text one byte longer is refused by its sum (rc 1, nothing returned)" "1 0" "$(rc_of python3 -I -B -c "$R140" "$M28/v13/scripts/mk-admit-v13.py") $(grep -c '^d' "$LAST" || true)"
t "28g ... the refusal names the pinned sum" yes "$(has 'admit-3e-140a-141a-2026-12-16\.md has sha256 [0-9a-f]{64}, not [0-9a-f]{64}; nothing written$')"
RB140='import importlib.util, sys
sp = importlib.util.spec_from_file_location("mka", sys.argv[1]); m = importlib.util.module_from_spec(sp); sp.loader.exec_module(m)
row = (1, "d|snippet|x28g", "sha256:" + "0" * 64, "sha256:" + "1" * 64, "toward")
m.show = lambda *a: ""
m.dated_125a = lambda: [row]
m.dated_129a = lambda: []
m.dated_140a = lambda: [row + ("140a",)]
sys.argv = ["mk-admit-v13.py", "--repo", "x", "--commit", "0" * 40, "--out", sys.argv[2]]
m.main()'
t "28g a key in 140a's text and in an earlier one is refused (rc 1), nothing written" "1 no" "$(rc_of python3 -I -B -c "$RB140" "$M28/v13/scripts/mk-admit-v13.py" "$M28/v13/scripts/admit-v13.tsv") $([ -e "$M28/v13/scripts/admit-v13.tsv" ] && echo yes || echo no)"
t "28g ... the refusal names the texts" yes "$(has "^mk-admit-v13\.py: a key is in 140a/141a's dated text and in 125a's or 129a's; nothing written$")"
# 28h: lib's b1ref-list-for: answer 140a's list from 3e on, config's B1REF_LIST before; an id outside the order refused
BLC=$(. "$HERE/config-v13.sh"; echo "$B1REF_LIST"); BRO28=$(. "$HERE/config-v13.sh"; echo "$B1REF_COMMIT_ORDER"); BRP28=$(. "$HERE/config-v13.sh"; echo "$B1REF_PROBES")
t "28h b1ref-list-for 3e, 3f, 3g: answer 140a's list" "$EXT28 $EXT28 $EXT28" "$(bash "$L" b1ref-list-for 3e) $(bash "$L" b1ref-list-for 3f) $(bash "$L" b1ref-list-for 3g)"
t "28h b1ref-list-for 1, 3a, 3d: config's B1REF_LIST (105a's)" "$BLC $BLC $BLC" "$(bash "$L" b1ref-list-for 1) $(bash "$L" b1ref-list-for 3a) $(bash "$L" b1ref-list-for 3d)"
t "28h b1ref-list-for 4z is refused (2)" 2 "$(rc_of bash "$L" b1ref-list-for 4z)"
t "28h the real list is at lib's pin B1REF_EXT_SHA256, from 3e, over commit 3d's o3d" "$(sha256sum "$EXT28" | cut -d' ' -f1) 3e 34e40da4a6091e5935650fb0a2aa585e0d5e4225" "$(bash -c '. "$1"; echo "$B1REF_EXT_SHA256 $B1REF_EXT_FROM $B1REF_EXT_BASE"' _ "$L")"
t "28h b1ref-check: the real list with config's order and probes (rc 0)" 0 "$(rc_of $CS b1ref-check --b1ref-list "$EXT28" --b1ref-order "$BRO28" --b1ref-probes "$BRP28")"
t "28h its B1REF OK line: the four rows (check-step prints them in the order of their 'file:line' text, so line 9 last)" yes "$(has '^B1REF OK .*b1probe-ref-2026-12-16-140a\.tsv [0-9a-f]{64} rows=4 ff2-arrow-destructured:manifest blockargs-arrow-non-simple-after:reference blockargs-arrow-non-simple-after:manifest ff2-arrow-destructured:reference$')"
t "28h its rows are 105a's list's but ff2-arrow-destructured's" same "$([ "$(grep -v '^#' "$EXT28" | grep -v '^ff2-arrow-destructured' | sha256sum)" = "$(grep -v '^#' "$RL28" | grep -v '^ff2-arrow-destructured' | sha256sum)" ] && echo same || echo differ)"
# 28i-28k: check-step at a commit's step d with the real list (fixtures like 23's: 105a's two probes and b01)
pb28() { # pb28 <folder> <ff2 answer> <blockargs answer>: a step-d folder like ref-d with the three B-1 probes
  local d=$F6/$1 r
  mkfold "$1"
  printf 'id\tanswer\nff2-arrow-destructured\t%s\nblockargs-arrow-non-simple-after\t%s\nb01\t1\n' "$2" "$3" > "$d/probes-b1/answers.tsv"
  { printf '# folder x\nid\tanswer\texpected\tread\n'
    r=DIFF; [ "$2" = 5 ] && r=MATCH; printf 'ff2-arrow-destructured\t%s\t5\t%s\n' "$2" "$r"
    r=DIFF; [ "$3" = '"function|fn"' ] && r=MATCH; printf 'blockargs-arrow-non-simple-after\t%s\t"function|fn"\t%s\n' "$3" "$r"
    printf 'b01\t1\t1\tMATCH\n'; } > "$d/probes-b1.txt"
}
pb28 r28-ref undefined 'THROWS TypeError: undefined is not a function'; $CS check --step d --dir "$F6/r28-ref" --reference > "$F28/r28-ref.out"; hashf "$F6/r28-ref"
CK28=(check --step d --ref "$F6/r28-ref" --prev-is-ref --admit "$F6/admit.tsv" --b1probe-rule manifest)
BX28=(--b1ref-list "$EXT28" --b1ref-order "$BRO28" --b1ref-probes "$BRP28")
pb28 r28-mv 5 '"function|fn"'
t "28i commit 3e, ff2-arrow-destructured at its manifest's 5: read against the manifest, a MATCH (rc 0)" 0 "$(rc_of $CS "${CK28[@]}" --dir "$F6/r28-mv" "${BX28[@]}" --commit-id 3e)"
t "28i its INFO MATCH line names the list's 3e manifest row" yes "$(has "^INFO d d\|b1probe\|ff2-arrow-destructured MATCH \(read 5, manifest 5; answer 105a's list reads it against the manifest at commit 3e \(b1probe-ref-2026-12-16-140a\.tsv:10\)\)$" "$F6/r28-mv/check-step.txt")"
t "28i commit 3g likewise (rc 0)" 0 "$(rc_of $CS "${CK28[@]}" --dir "$F6/r28-mv" "${BX28[@]}" --commit-id 3g)"
t "28j commit 3d, the same answers: read against the reference to 3d, the move stops (10)" 10 "$(rc_of $CS "${CK28[@]}" --dir "$F6/r28-mv" "${BX28[@]}" --commit-id 3d)"
t "28j its STOP line names 105a and the list's row 9" yes "$(has "^STOP d d\|b1probe\|ff2-arrow-destructured ref=undefined now=5 \(a move from the reference: answer 105a reads it against the reference at commit 3d \(b1probe-ref-2026-12-16-140a\.tsv:9\); manifest 5 reads MATCH\)$" "$F6/r28-mv/check-step.txt")"
t "28j commit 3c likewise (10)" 10 "$(rc_of $CS "${CK28[@]}" --dir "$F6/r28-mv" "${BX28[@]}" --commit-id 3c)"
t "28j control: 105a's list at 3e still reads it against the reference: the move stops (10)" 10 "$(rc_of $CS "${CK28[@]}" --dir "$F6/r28-mv" --b1ref-list "$RL28" --b1ref-order "$BRO28" --b1ref-probes "$BRP28" --commit-id 3e)"
pb28 r28-eq undefined '"function|fn"'
t "28k commit 3e, ff2-arrow-destructured still at the reference's undefined: a DIFF against its manifest stops (10)" 10 "$(rc_of $CS "${CK28[@]}" --dir "$F6/r28-eq" "${BX28[@]}" --commit-id 3e)"
t "28k its STOP line (99a's, the list's 3e manifest row named)" yes "$(has "^STOP d d\|b1probe\|ff2-arrow-destructured now=undefined expected=5 \(a B-1 probe DIFF against its manifest; B1PROBE_RULE manifest; answer 105a's list reads it against the manifest at commit 3e \(b1probe-ref-2026-12-16-140a\.tsv:10\)\)$" "$F6/r28-eq/check-step.txt")"
t "28k commit 3d with the same answers: no STOP (rc 0)" 0 "$(rc_of $CS "${CK28[@]}" --dir "$F6/r28-eq" "${BX28[@]}" --commit-id 3d)"
# 28l-28n: lib's b1ref_ext_check by branch, and run-step at a 3e and a 3d step d (fake mode; the fixture repository)
export SELFTEST_STEPS_ALL_ENV="a b c d" SELFTEST_STOP_AFTER_HEAD_ENV=0
[ ! -f "$LG/launch-events.log" ] || mv "$LG/launch-events.log" "$F28/launch-events-before-28.log"
BL28=$S/b1/notes/dated/b1probe-ref-28.tsv; mkdir -p "$(dirname "$BL28")"; cp "$RL28" "$BL28"
{ echo "# batch $(utcnow) selftest 28: 105a's list as config's"; sha256sum "$BL28"; } >> "$CONT"; bash "$L" cont-record
export SELFTEST_B1REF_LIST_ENV=$BL28
idf28() { mkdir -p "$S/b1/$1"; printf '%s\t%s\n' "$2" "$3" > "$S/b1/$1/commit-id.txt"; { echo "# batch $(utcnow) selftest $1"; sha256sum "$S/b1/$1/commit-id.txt"; } >> "$CONT"; }
X3E=$(git -C "$WT" commit-tree "$C1^{tree}" -p "$C1" -m "x28e"); idf28 x28e 3e "$X3E"
X3D=$(git -C "$WT" commit-tree "$C1^{tree}" -p "$C1" -m "x28d"); idf28 x28d 3d "$X3D"
x28() { # x28 '<assignments>' <args>: lib's b1ref_ext_check in a shell that sourced lib, after the assignments
  local pre=$1; shift
  rc_of bash -c '. "$1"; eval "$2"; shift 2; b1ref_ext_check "$@"' _ "$L" "$pre" "$@"
}
RS28() { A3_PREV=ref rc_of bash "$HERE/run-step-v13.sh" "$1" d "$2" "$3"; }
t "28l b1ref_ext_check: an id outside the order (1)" "1 yes" "$(x28 '' 4z) $(has '^b1ref-ext REFUSED: commit 4z is not in B1REF_COMMIT_ORDER')"
t "28l b1ref_ext_check: an id before 3e (1)" "1 yes" "$(x28 '' 3d) $(has "^b1ref-ext REFUSED: commit 3d comes before 3e: config's B1REF_LIST")"
t "28l b1ref_ext_check: the list missing (1)" "1 yes" "$(x28 "B1REF_EXT_LIST=$F28/absent.tsv" 3e) $(has "^b1ref-ext REFUSED: answer 140a's list .*/absent\.tsv is missing")"
cp "$EXT28" "$F28/ext-edited.tsv"; printf '# one more line\n' >> "$F28/ext-edited.tsv"
{ echo "# batch $(utcnow) selftest 28: an edited copy"; sha256sum "$F28/ext-edited.tsv"; } >> "$CONT"
t "28l b1ref_ext_check: an edited list, listed, not at the pin (1)" "1 yes" "$(x28 "B1REF_EXT_LIST=$F28/ext-edited.tsv" 3e) $(has "^b1ref-ext REFUSED: answer 140a's list .*/ext-edited\.tsv is not at its pinned sum [0-9a-f]{64} \(found [0-9a-f]{64}\): an edited list")"
t "28l b1ref_ext_check: the real list, not in the cont list (1)" "1 yes" "$(x28 '' 3e) $(has "^b1ref-ext REFUSED: answer 140a's list .*b1probe-ref-2026-12-16-140a\.tsv: HASHCHECK FAIL")"
t "28m run-step: a 3e step d with the list unlisted is refused (91)" 91 "$(RS28 x28e-d "$X3E" "$S/b1/x28e/d1")"
t "28m ... by the same branch" yes "$(has "b1ref-ext REFUSED: answer 140a's list .*: HASHCHECK FAIL" "$S/b1/x28e/d1/logs/run-step.log")"
printf '%s\n%s\t1\t*\treference\nb01\t1\t*\treference\n' "probe${T28}from-commit${T28}to-commit${T28}read-against" ff2-arrow-destructured > "$F28/ext-bad.tsv"
{ echo "# batch $(utcnow) selftest 28: a malformed list"; sha256sum "$F28/ext-bad.tsv"; } >> "$CONT"
t "28l b1ref_ext_check: a listed list at its pin but not of 105a's form (1)" "1 yes" "$(x28 "B1REF_EXT_LIST=$F28/ext-bad.tsv; B1REF_EXT_SHA256=$(sha256sum "$F28/ext-bad.tsv" | cut -d' ' -f1)" 3e) $(has "^b1ref-ext REFUSED: answer 140a's list .*/ext-bad\.tsv is not of answer 105a's list's form: B1REF-REFUSED .*probe 'b01' may not be read against the reference")"
{ echo "# batch $(utcnow) selftest 28: answer 140a's list"; sha256sum "$EXT28"; } >> "$CONT"
t "28l b1ref_ext_check: listed, but in no recorded cont list yet (1)" "1 yes" "$(x28 '' 3e) $(has "^b1ref-ext REFUSED: answer 140a's list .* was not in a recorded cont list by [0-9TZ:-]+ \(now: no launch of a commit after 34e40da4a6091e5935650fb0a2aa585e0d5e4225; 140a: written before commit 3e\)")"
t "28m run-step: listed, not recorded: refused (91)" "91 yes" "$(RS28 x28e-d "$X3E" "$S/b1/x28e/d2") $(has 'b1ref-ext REFUSED: .* was not in a recorded cont list by' "$S/b1/x28e/d2/logs/run-step.log")"
bash "$L" cont-record
t "28l b1ref_ext_check: listed and recorded (0)" "0 yes" "$(x28 '' 3e) $(has "^b1ref-ext OK commit 3e: answer 140a's list .*b1probe-ref-2026-12-16-140a\.tsv $(sha256sum "$EXT28" | cut -d' ' -f1) \(pinned\) in place of config's B1REF_LIST .*b1probe-ref-28\.tsv from commit 3e; in the cont list recorded at [0-9TZ:-]+, by [0-9TZ:-]+ \(now: no launch of a commit after 34e40da4a6091e5935650fb0a2aa585e0d5e4225\)$")"
t "28l ... and for 3g (0)" 0 "$(x28 '' 3g)"
r28=$(RS28 x28e-d "$X3E" "$S/b1/x28e/d3")
t "28m run-step: a 3e step d passes both lists' checks and goes on (here the fixture's missing reference step d, rc 2)" "2 no" "$r28 $(has 'b1ref-ext REFUSED' "$S/b1/x28e/d3/logs/run-step.log")"
t "28m ... its env.txt names 105a's list and then answer 140a's, in that order" "yes yes" "$(has '^B1REF .*b1probe-ref-28\.tsv [0-9a-f]{64} in the cont list recorded at ' "$S/b1/x28e/d3/env.txt") $(grep -n '^B1REF' "$S/b1/x28e/d3/env.txt" | cut -d: -f2 | cut -d' ' -f1 | tr '\n' ' ' | grep -qx 'B1REF B1REF-140A ' && echo yes || echo no)"
t "28m ... its B1REF-140A line is b1ref_ext_check's OK line" yes "$(has "^B1REF-140A b1ref-ext OK commit 3e: answer 140a's list " "$S/b1/x28e/d3/env.txt")"
r28=$(RS28 x28d-d "$X3D" "$S/b1/x28d/d1")
t "28n run-step: a 3d step d reads config's list alone (rc 2 at the same next check; no B1REF-140A line)" "2 yes no" "$r28 $(has '^B1REF .*b1probe-ref-28\.tsv ' "$S/b1/x28d/d1/env.txt") $(has '^B1REF-140A' "$S/b1/x28d/d1/env.txt")"
# 28o: the proof's limit, the first launch of a commit after B1REF_EXT_BASE (here the fixture's C1 in its place)
X28C=$(git -C "$WT" commit-tree "$C1^{tree}" -p "$C1" -m "x28c")
echo "$(date -u -d '-30 min' +%Y-%m-%dT%H:%M:%SZ) start c28-b launcher=1 run=2 B1_LIST_SHA256=x pin=0 step=a commit=$C1 out=$S/b1/x28b/a" >> "$LG/launch-events.log"
t "28o a launch of B1REF_EXT_BASE itself does not count: the limit stays now (0)" "0 yes" "$(x28 "B1REF_EXT_BASE=$C1" 3e) $(has "\(now: no launch of a commit after $C1\)$")"
echo "$(date -u -d '-20 min' +%Y-%m-%dT%H:%M:%SZ) start c28-c launcher=1 run=2 B1_LIST_SHA256=x pin=0 step=a commit=$X28C out=$S/b1/x28c/a" >> "$LG/launch-events.log"
t "28o a commit after it launched before the list was recorded: refused (1)" "1 yes" "$(x28 "B1REF_EXT_BASE=$C1" 3e) $(has "^b1ref-ext REFUSED: answer 140a's list .* was not in a recorded cont list by [0-9TZ:-]+ \(the first launch of a commit after $C1; 140a: written before commit 3e\)")"
# 28o3, 28o4 (v13 fix 13, 2026-12-16; fix 12 close R-5, carried by ruling (lxxxv)): the proof's positive case and a
# launch that does not count. The fixture log is emptied (it was set aside before 28l and is put back below); a launch
# of a commit not descending from the base (a root commit) leaves the limit at now; a commit after the base launched
# after the list was recorded sets the limit, and the list passes by it.
: > "$LG/launch-events.log"
X28N=$(git -C "$WT" commit-tree "$C1^{tree}" -m "x28n")
echo "$(date -u -d '-20 min' +%Y-%m-%dT%H:%M:%SZ) start c28-n launcher=1 run=2 B1_LIST_SHA256=x pin=0 step=a commit=$X28N out=$S/b1/x28n/a" >> "$LG/launch-events.log"
t "28o4 a launch of a commit not descending from B1REF_EXT_BASE does not count: the limit stays now (0)" "0 yes" "$(x28 "B1REF_EXT_BASE=$C1" 3e) $(has "\(now: no launch of a commit after $C1\)$")"
T28P=$(date -u -d '+1 min' +%Y-%m-%dT%H:%M:%SZ)
echo "$T28P start c28-p launcher=1 run=2 B1_LIST_SHA256=x pin=0 step=a commit=$X28C out=$S/b1/x28p/a" >> "$LG/launch-events.log"
t "28o3 a commit after it launched after the list was recorded: OK, its launch the limit (0)" "0 yes" "$(x28 "B1REF_EXT_BASE=$C1" 3e) $(has "^b1ref-ext OK commit 3e: .* by $T28P \(the first launch of a commit after $C1\)$")"
# 28p (v13 fix 14, 2026-12-17, answer 161a, ruling (civ)): lib-v13.sh holds the B-1 commit order, config's 12 ids
# (B1REF_COMMIT_ORDER, unchanged) then 4 5 6 7 8 9 10 11, and every script that sources lib reads it; b1ref-order prints
# it; b1ref-list-for gives config's list to 3d and 140a's from 3e to 11; 12 is refused naming the order; b1ref_ext_check
# takes 4 and 11 by 3e's route; check-step under lib's order reads 140a's '3e * manifest' and '3a * manifest' rows at 4
# and 11, and 105a's '1 * reference' row reaches 11; both real lists keep their form; run-step's commit-4 step d passes
# both lists' checks (the fixture log removed, as 28m ran with it set aside; the end of section 28 puts it back).
# v13 fix 15 (2026-12-18, answer 165a, ruling (cvii)): lib's order is now config's 12 ids then 4a 4b 4c 4d 5 6 7 8 9 10
# 11 (ORD15; 4 replaced by 4a-4d, so 4 is refused, 28r); 28p1-28p4 read it, and 28p4, 28p6, 28p7 and 28q1 take 4a in
# place of 4. ORD14 (161a's order) is kept as a name only.
ORD14="1 1a 1b 1c 2 3a 3b 3c 3d 3e 3f 3g 4 5 6 7 8 9 10 11"
ORD15="1 1a 1b 1c 2 3a 3b 3c 3d 3e 3f 3g 4a 4b 4c 4d 5 6 7 8 9 10 11"
t "28p1 b1ref-order: config's 12 ids, then 4a 4b 4c 4d and 5 to 11 (161a, 165a; rc 0)" "0 $ORD15" "$(rc_of bash "$L" b1ref-order) $(cat "$LAST")"
t "28p1 config's B1REF_COMMIT_ORDER is unchanged; a shell that sourced lib reads lib's" "1 1a 1b 1c 2 3a 3b 3c 3d 3e 3f 3g|$ORD15" "$BRO28|$(bash -c '. "$1"; echo "$B1REF_COMMIT_ORDER"' _ "$L")"
for x in $ORD15; do bash "$L" b1ref-list-for "$x" >> "$F28/p2.out" 2>> "$F28/p2.err" || true; done
t "28p2 b1ref-list-for over lib's order: config's list (since 28l the fixture's copy BL28) for 1 to 3d (9), 140a's for 3e to 11 (14 under 165a), no refusal" "9 14 0" "$(grep -cxF "$BL28" "$F28/p2.out" || true) $(grep -cxF "$EXT28" "$F28/p2.out" || true) $(grep -c . "$F28/p2.err" || true)"
t "28p2 control: 1 to 3g as before (config's list, BL28, 9 times, then 140a's 3 times)" "$(printf '%s\n' "$BL28" "$BL28" "$BL28" "$BL28" "$BL28" "$BL28" "$BL28" "$BL28" "$BL28" "$EXT28" "$EXT28" "$EXT28" | sha256sum)" "$(head -12 "$F28/p2.out" | sha256sum)"
t "28p3 b1ref-list-for 12, outside lib's order: refused (2), naming the order" "2 yes" "$(rc_of bash "$L" b1ref-list-for 12) $(has "^b1ref-list-for: commit 12 is not in B1REF_COMMIT_ORDER \($ORD15\)$")"
t "28p4 b1ref_ext_check 4a and 11, by 3e's route: OK by the first launch of a commit after the base (0, 0)" "0 yes 0 yes" "$(x28 "B1REF_EXT_BASE=$C1" 4a) $(has "^b1ref-ext OK commit 4a: .* by $T28P \(the first launch of a commit after $C1\)$") $(x28 "B1REF_EXT_BASE=$C1" 11) $(has "^b1ref-ext OK commit 11: .* by $T28P \(the first launch of a commit after $C1\)$")"
t "28p4 b1ref_ext_check 12: refused (1), naming lib's order" "1 yes" "$(x28 "B1REF_EXT_BASE=$C1" 12) $(has "^b1ref-ext REFUSED: commit 12 is not in B1REF_COMMIT_ORDER \($ORD15\)$")"
BRO14=$(bash "$L" b1ref-order 2>> "$F28/p5.err" || true)
BX14=(--b1ref-list "$EXT28" --b1ref-order "$BRO14" --b1ref-probes "$BRP28")
t "28p5 b1ref-check under lib's order: 140a's list and 105a's keep their form (0 0)" "0 0" "$(rc_of $CS b1ref-check "${BX14[@]}") $(rc_of $CS b1ref-check --b1ref-list "$RL28" --b1ref-order "$BRO14" --b1ref-probes "$BRP28")"
t "28p6 commit 4a under lib's order: 140a's '3e * manifest' and '3a * manifest' rows reach it (two MATCH lines, rc 0)" "0 yes yes" "$(rc_of $CS "${CK28[@]}" --dir "$F6/r28-mv" "${BX14[@]}" --commit-id 4a) $(has "^INFO d d\|b1probe\|ff2-arrow-destructured MATCH \(read 5, manifest 5; answer 105a's list reads it against the manifest at commit 4a \(b1probe-ref-2026-12-16-140a\.tsv:10\)\)$" "$F6/r28-mv/check-step.txt") $(has "^INFO d d\|b1probe\|blockargs-arrow-non-simple-after MATCH \(.*; answer 105a's list reads it against the manifest at commit 4a \(b1probe-ref-2026-12-16-140a\.tsv:12\)\)$" "$F6/r28-mv/check-step.txt")"
t "28p6 commit 11 likewise: 'to-commit *' is now 11 (two MATCH lines, rc 0)" "0 yes yes" "$(rc_of $CS "${CK28[@]}" --dir "$F6/r28-mv" "${BX14[@]}" --commit-id 11) $(has "^INFO d d\|b1probe\|ff2-arrow-destructured MATCH \(read 5, manifest 5; answer 105a's list reads it against the manifest at commit 11 \(b1probe-ref-2026-12-16-140a\.tsv:10\)\)$" "$F6/r28-mv/check-step.txt") $(has "^INFO d d\|b1probe\|blockargs-arrow-non-simple-after MATCH \(.*; answer 105a's list reads it against the manifest at commit 11 \(b1probe-ref-2026-12-16-140a\.tsv:12\)\)$" "$F6/r28-mv/check-step.txt")"
t "28p6 105a's list (config's) under lib's order: its '1 * reference' row reaches 11 (the move stops, 10)" "10 yes" "$(rc_of $CS "${CK28[@]}" --dir "$F6/r28-mv" --b1ref-list "$RL28" --b1ref-order "$BRO14" --b1ref-probes "$BRP28" --commit-id 11) $(has "^STOP d d\|b1probe\|ff2-arrow-destructured ref=undefined now=5 \(a move from the reference: answer 105a reads it against the reference at commit 11 \(b1probe-ref-2026-12-12\.tsv:10\); manifest 5 reads MATCH\)$" "$F6/r28-mv/check-step.txt")"
X28F=$(git -C "$WT" commit-tree "$C1^{tree}" -p "$C1" -m "x28f"); idf28 x28f 4a "$X28F"
rm -f "$LG/launch-events.log"
r28=$(RS28 x28f-d "$X28F" "$S/b1/x28f/d1")
t "28p7 run-step: a commit-4a step d passes both lists' checks and goes on (the fixture's missing reference step d, rc 2)" "2 yes yes" "$r28 $(has '^B1REF .*b1probe-ref-28\.tsv [0-9a-f]{64} in the cont list recorded at .*; commit 4a$' "$S/b1/x28f/d1/env.txt") $(has "^B1REF-140A b1ref-ext OK commit 4a: answer 140a's list " "$S/b1/x28f/d1/env.txt")"
# 28q (v13 fix 14, answer 162a; fix 12 close M-1): b1ref_ext_first refuses, each by its own reason, a base it cannot
# resolve (the log present) and a start line before the first launch of a commit after the base whose commit it cannot
# resolve, where it skipped them before (the limit fell to now, or to a later launch); a resolvable log reads as before,
# and a line after that first launch is not judged (it cannot change the limit).
: > "$LG/launch-events.log"
echo "$T28P start c28-p launcher=1 run=2 B1_LIST_SHA256=x pin=0 step=a commit=$X28C out=$S/b1/x28p/a" >> "$LG/launch-events.log"
t "28q1 the base not resolvable in the repository (the real 34e40da4 in the fixture's), the log present: refused (1)" "1 yes" "$(x28 '' 3e) $(has "^b1ref-ext REFUSED: the base B1REF_EXT_BASE 34e40da4a6091e5935650fb0a2aa585e0d5e4225 cannot be resolved in .*, so the first launch of a commit after it cannot be found \(answer 162a: refused, not skipped\)$")"
r28=$(RS28 x28f-d "$X28F" "$S/b1/x28f/d2")
t "28q1 run-step: the commit-4a step d is refused on that branch (91)" "91 yes" "$r28 $(has "b1ref-ext REFUSED: the base B1REF_EXT_BASE 34e40da4a6091e5935650fb0a2aa585e0d5e4225 cannot be resolved in " "$S/b1/x28f/d2/logs/run-step.log")"
X28U=dddddddddddddddddddddddddddddddddddddddd; T28U=$(date -u -d '-10 min' +%Y-%m-%dT%H:%M:%SZ); T28N=$(date -u -d '-20 min' +%Y-%m-%dT%H:%M:%SZ)
: > "$LG/launch-events.log"
echo "$T28U start c28-u launcher=1 run=2 B1_LIST_SHA256=x pin=0 step=a commit=$X28U out=$S/b1/x28u/a" >> "$LG/launch-events.log"
echo "$T28P start c28-p launcher=1 run=2 B1_LIST_SHA256=x pin=0 step=a commit=$X28C out=$S/b1/x28p/a" >> "$LG/launch-events.log"
t "28q2 a start line before the first launch after the base names a commit not resolvable: refused (1), naming the line" "1 yes" "$(x28 "B1REF_EXT_BASE=$C1" 3e) $(has "^b1ref-ext REFUSED: launch-events\.log's start line at $T28U names commit=$X28U, which cannot be resolved in .*, so the first launch of a commit after $C1 cannot be found \(answer 162a: refused, not skipped\)$")"
: > "$LG/launch-events.log"
echo "$T28N start c28-n launcher=1 run=2 B1_LIST_SHA256=x pin=0 step=a commit=$X28N out=$S/b1/x28n/a" >> "$LG/launch-events.log"
echo "$T28P start c28-p launcher=1 run=2 B1_LIST_SHA256=x pin=0 step=a commit=$X28C out=$S/b1/x28p/a" >> "$LG/launch-events.log"
t "28q3 control: a resolvable log (a root commit's launch, then a launch after the base) reads as before: OK by that launch (0)" "0 yes" "$(x28 "B1REF_EXT_BASE=$C1" 3e) $(has "^b1ref-ext OK commit 3e: .* by $T28P \(the first launch of a commit after $C1\)$")"
echo "$(date -u -d '+2 min' +%Y-%m-%dT%H:%M:%SZ) start c28-u launcher=1 run=2 B1_LIST_SHA256=x pin=0 step=a commit=$X28U out=$S/b1/x28u/b" >> "$LG/launch-events.log"
t "28q4 control: an unresolvable start line after that launch is not judged: OK by that launch (0)" "0 yes" "$(x28 "B1REF_EXT_BASE=$C1" 3e) $(has "^b1ref-ext OK commit 3e: .* by $T28P \(the first launch of a commit after $C1\)$")"
# 28r (v13 fix 15, 2026-12-18, answer 165a, ruling (cvii)): 4 is split into 4a-4d and is not made: 4 and an id outside
# the order (4e) are refused by b1ref-list-for (2), 4 by b1ref_ext_check (1) and by run-step's step d (2, naming the
# order); 4a-4d take 3e's route (140a's list; OK by the same launch as 28q4's).
t "28r1 b1ref-list-for 4: refused (2), naming lib's order" "2 yes" "$(rc_of bash "$L" b1ref-list-for 4) $(has "^b1ref-list-for: commit 4 is not in B1REF_COMMIT_ORDER \($ORD15\)$")"
t "28r2 b1ref-list-for 4e, an id outside the order: refused (2)" 2 "$(rc_of bash "$L" b1ref-list-for 4e)"
t "28r3 b1ref_ext_check 4: refused (1), naming lib's order" "1 yes" "$(x28 "B1REF_EXT_BASE=$C1" 4) $(has "^b1ref-ext REFUSED: commit 4 is not in B1REF_COMMIT_ORDER \($ORD15\)$")"
for x in 4a 4b 4c 4d; do bash "$L" b1ref-list-for "$x" >> "$F28/r4.out" 2>> "$F28/r4.err" || true; done
t "28r4 b1ref-list-for 4a, 4b, 4c and 4d: answer 140a's list each, no refusal" "4 0" "$(grep -cxF "$EXT28" "$F28/r4.out" || true) $(grep -c . "$F28/r4.err" || true)"
t "28r5 b1ref_ext_check 4b, 4c and 4d, by 3e's route: OK by the first launch of a commit after the base" "0 yes 0 yes 0 yes" "$(x28 "B1REF_EXT_BASE=$C1" 4b) $(has "^b1ref-ext OK commit 4b: .* by $T28P \(the first launch of a commit after $C1\)$") $(x28 "B1REF_EXT_BASE=$C1" 4c) $(has "^b1ref-ext OK commit 4c: .* by $T28P \(the first launch of a commit after $C1\)$") $(x28 "B1REF_EXT_BASE=$C1" 4d) $(has "^b1ref-ext OK commit 4d: .* by $T28P \(the first launch of a commit after $C1\)$")"
X28G=$(git -C "$WT" commit-tree "$C1^{tree}" -p "$C1" -m "x28g"); idf28 x28g 4 "$X28G"
r28=$(RS28 x28g-d "$X28G" "$S/b1/x28g/d1")
t "28r6 run-step: a commit-4 step d is refused (2), naming lib's order" "2 yes" "$r28 $(has "commit 4 is not in B1REF_COMMIT_ORDER \($ORD15\): answer 105a's list cannot place it" "$S/b1/x28g/d1/logs/run-step.log")"
rm -f "$LG/launch-events.log"; [ ! -f "$F28/launch-events-before-28.log" ] || mv "$F28/launch-events-before-28.log" "$LG/launch-events.log"
unset SELFTEST_STEPS_ALL_ENV SELFTEST_STOP_AFTER_HEAD_ENV SELFTEST_B1REF_LIST_ENV

echo "== 19. (blocks 19r, 19s and 19t alone; v13 fix 15 harness)"
# 19r (v13 fix 10, answer 130a): docs_hops on the real commits, read only. A throwaway bare store in the run folder
# borrows $REPO's object store (which holds the worktree's commits) through objects/info/alternates; nothing is written
# to the real store, its refs or the worktree, and nothing is checked out. R3 f711a2b0 (docs only) stands on 3b 541ebb42,
# R2 52425115 (docs only) on 3a 5f29310f. 3c may stand over at most one docs-only commit that touches no step input
# (lib-v13.sh DOCS_HOP_ONE_IDS); 3a and 3b keep DOCS_HOPS_MAX; any other id is refused.
# Close of v13 fix 10: the path is the real repository of spec 0.2, written out as 6m's is (in self-test mode the
# configured paths are the run folder's). Every default run reads it, read only. If the four real commits cannot be read
# there, each of 19r1-19r8 records a FAIL and the rest of the script runs on: no git call below stops it under set -e.
REAL_GIT19R=/home/user/broiler.js/.git   # the real repository's .git (spec 0.2), read only
ST19=$ROOT/st19r.git; G init -q --bare "$ST19"; echo "$REAL_GIT19R/objects" > "$ST19/objects/info/alternates"
R3R=f711a2b02da8036ccb28cb61110dc5f4b7db6e76; B3R=541ebb420a0f28a27d2f58e04be6d204b8badc87
R2R=524251153003ded79b3bb84b2d83f20ff719e410; A3R=5f29310febd6af69c74d0ea2c8cd5879475a066f
DH19() { rc_of bash "$L" docs_hops "$ST19" "$@"; }
N19R=$(for c in $R3R $B3R $R2R $A3R; do git -C "$ST19" cat-file -e "$c^{commit}" && echo ok; done | grep -c ok || true)
t "19r the real commits R3, 3b, R2 and 3a are read through the store's alternates" 4 "$N19R"
if [ "$N19R" = 4 ]; then
t "19r1 3c over R3 (one docs-only commit) to 3b: passes (0)" 0 "$(DH19 "$R3R" "$B3R" 3c)"
t "19r1 exactly one line, the hop R3, docs only, parent 3b" "1 yes" "$(grep -c . "$LAST") $(has "^hop $R3R docs-only \(parent $B3R\)$")"
t "19r2 3d over R3: refused (1)" 1 "$(DH19 "$R3R" "$B3R" 3d)"
t "19r2 its reason" yes "$(has 'docs-hops FAIL: commit 3d may not stand over docs-only commits')"
t "19r2 the refusal ends with 3c's one-hop allowance (130a; close of v13 fix 10)" yes "$(has '; and 3c over one docs-only commit, R3 before 3c; 130a\)$')"
t "19r3 3b over R2 to 3a, as before: passes (0)" 0 "$(DH19 "$R2R" "$A3R" 3b)"
t "19r3 exactly one line, the hop R2, docs only, parent 3a" "1 yes" "$(grep -c . "$LAST") $(has "^hop $R2R docs-only \(parent $A3R\)$")"
export GIT_INDEX_FILE=$ROOT/index19r
G -C "$ST19" read-tree "$R3R"; G -C "$ST19" update-index --add --cacheinfo "100644,$(echo x19r | G -C "$ST19" hash-object -w --stdin),docs/x19r.md"; T19R=$(G -C "$ST19" write-tree)
G -C "$ST19" read-tree "$R3R"; G -C "$ST19" update-index --add --cacheinfo "100644,$(echo 'echo changed' | G -C "$ST19" hash-object -w --stdin),docs/evidence/sjl-15-001/probes/run_probes.sh"; T19S=$(G -C "$ST19" write-tree)
G -C "$ST19" read-tree "$R3R"; G -C "$ST19" update-index --add --cacheinfo "100644,$(echo x19r8 | G -C "$ST19" hash-object -w --stdin),x19r8.txt"; T19Z=$(G -C "$ST19" write-tree)
unset GIT_INDEX_FILE
X19R=$(G -C "$ST19" commit-tree "$T19R" -p "$R3R" -m "x19r"); Y19R=$(G -C "$ST19" commit-tree "$T19S" -p "$B3R" -m "y19r")
M19R=$(G -C "$ST19" commit-tree "$R3R^{tree}" -p "$B3R" -p "$R3R" -m "m19r"); Z19R=$(G -C "$ST19" commit-tree "$T19Z" -p "$B3R" -m "z19r")
t "19r4 3c over two docs-only commits (one more over R3): refused (1)" 1 "$(DH19 "$X19R" "$B3R" 3c)"
t "19r4 its reason: 3c reaches 3b within one first-parent step only" yes "$(has "docs-hops FAIL: $B3R not reached within 1 first-parent steps")"
t "19r5 3b over the same two docs-only commits passes with two hop lines (3a and 3b keep DOCS_HOPS_MAX)" "0 2" "$(DH19 "$X19R" "$B3R" 3b) $(grep -c '^hop ' "$LAST")"
t "19r6 3c over one commit that changes a step input (the probe harness): refused (1)" 1 "$(DH19 "$Y19R" "$B3R" 3c)"
t "19r6 its reason names the step input" yes "$(has "docs-hops FAIL: $Y19R changes docs/evidence/sjl-15-001/probes, a step input")"
t "19r7 3c over a merge of 3b and R3: refused (1)" 1 "$(DH19 "$M19R" "$B3R" 3c)"
t "19r7 its reason" yes "$(has "docs-hops FAIL: $M19R is a merge; commit 3c may stand over one docs-only commit only")"
t "19r8 3c over one commit that changes a path outside docs/ (close of v13 fix 10): refused (1)" 1 "$(DH19 "$Z19R" "$B3R" 3c)"
t "19r8 its reason" yes "$(has "docs-hops FAIL: $Z19R changes paths outside docs/ against its first parent")"
else
  for n in 19r1 19r2 19r3 19r4 19r5 19r6 19r7 19r8; do t "$n not run: the real commits are not readable through the alternates" 4 "$N19R"; done
fi
# 19s (v13 fix 14, 2026-12-17, answer 160a, ruling (civ)): commit 4 may stand over one docs-only commit (R4 4234139b, docs
# only, over 3g 0d446088, read through 19r's store), never a merge, never one that changes a step input or a path outside
# docs/ (lib-v13.sh DOCS_HOP_ONE_IDS "3c 4"); 5 is refused, its text naming 4's allowance with 3c's still last; 3c's
# merge text still names 130a. 19r1-19r8 (3c, 3a and 3b) are unchanged.
# v13 fix 15 (2026-12-18, answers 165a and 169a, ruling (cvii)): 165a splits 4 into 4a-4d and moves 160a's hop to 4a
# (DOCS_HOP_ONE_IDS "3c 4a 5 6 7 8 9 10 11"): 19s1 and 19s3-19s6 take 4a in place of 4; 19s2 is now 4 over R4, refused,
# the text naming 169a's and 4a's allowances with 3c's still last. 19t (169a): 5 to 11 over one docs-only commit each;
# 12 refused; 4b over R4 refused, 4b on its previous gated commit needs no hop.
R4R=4234139bc75864900745949abe419917fef956fa; G3R=0d4460883911a0fed2708ecb2187071aa5168d23
N19S=$(for c in $R4R $G3R; do git -C "$ST19" cat-file -e "$c^{commit}" && echo ok; done | grep -c ok || true)
t "19s the real commits R4 and 3g are read through the store's alternates" 2 "$N19S"
if [ "$N19S" = 2 ]; then
t "19s1 4a over R4 (one docs-only commit) to 3g: passes (0), one line, the hop R4, docs only, parent 3g" "0 1 yes" "$(DH19 "$R4R" "$G3R" 4a) $(grep -c . "$LAST") $(has "^hop $R4R docs-only \(parent $G3R\)$")"
t "19s2 4 over R4 (4 not made, 165a): refused (1), its text naming 169a's and 4a's allowances with 3c's (130a) still last" "1 yes" "$(DH19 "$R4R" "$G3R" 4) $(has '^docs-hops FAIL: commit 4 may not stand over docs-only commits \(only .*; 5 to 11 over one docs-only commit each; 169a; 4a over one docs-only commit, R4 before 4a; 160a, moved from 4 to 4a by 165a; and 3c over one docs-only commit, R3 before 3c; 130a\)$')"
export GIT_INDEX_FILE=$ROOT/index19s
G -C "$ST19" read-tree "$R4R"; G -C "$ST19" update-index --add --cacheinfo "100644,$(echo x19s | G -C "$ST19" hash-object -w --stdin),docs/x19s.md"; T19SA=$(G -C "$ST19" write-tree)
G -C "$ST19" read-tree "$R4R"; G -C "$ST19" update-index --add --cacheinfo "100644,$(echo 'echo changed' | G -C "$ST19" hash-object -w --stdin),docs/evidence/sjl-15-001/probes/run_probes.sh"; T19SB=$(G -C "$ST19" write-tree)
G -C "$ST19" read-tree "$R4R"; G -C "$ST19" update-index --add --cacheinfo "100644,$(echo x19s6 | G -C "$ST19" hash-object -w --stdin),x19s6.txt"; T19SC=$(G -C "$ST19" write-tree)
unset GIT_INDEX_FILE
X19S=$(G -C "$ST19" commit-tree "$T19SA" -p "$R4R" -m "x19s"); Y19S=$(G -C "$ST19" commit-tree "$T19SB" -p "$G3R" -m "y19s")
M19S=$(G -C "$ST19" commit-tree "$R4R^{tree}" -p "$G3R" -p "$R4R" -m "m19s"); Z19S=$(G -C "$ST19" commit-tree "$T19SC" -p "$G3R" -m "z19s")
t "19s3 4a over two docs-only commits (one more over R4): refused (1), 3g not reached within one first-parent step" "1 yes" "$(DH19 "$X19S" "$G3R" 4a) $(has "^docs-hops FAIL: $G3R not reached within 1 first-parent steps$")"
t "19s4 4a over a merge of 3g and R4: refused (1) by the merge branch, naming 160a" "1 yes" "$(DH19 "$M19S" "$G3R" 4a) $(has "^docs-hops FAIL: $M19S is a merge; commit 4a may stand over one docs-only commit only \(160a\)$")"
t "19s5 4a over one commit that changes a step input (the probe harness): refused (1), naming it" "1 yes" "$(DH19 "$Y19S" "$G3R" 4a) $(has "^docs-hops FAIL: $Y19S changes docs/evidence/sjl-15-001/probes, a step input")"
t "19s6 4a over one commit that changes a path outside docs/: refused (1)" "1 yes" "$(DH19 "$Z19S" "$G3R" 4a) $(has "^docs-hops FAIL: $Z19S changes paths outside docs/ against its first parent$")"
if [ "$N19R" = 4 ]; then
t "19s7 control: 3c's merge refusal still names 130a" "1 yes" "$(DH19 "$M19R" "$B3R" 3c) $(has "^docs-hops FAIL: $M19R is a merge; commit 3c may stand over one docs-only commit only \(130a\)$")"
else t "19s7 not run: 19r's commits are not readable" 4 "$N19R"; fi
t "19t1 4b over R4: refused (1), its text naming 169a's and 4a's allowances with 3c's last" "1 yes" "$(DH19 "$R4R" "$G3R" 4b) $(has '^docs-hops FAIL: commit 4b may not stand over docs-only commits \(only .*; 5 to 11 over one docs-only commit each; 169a; 4a over one docs-only commit, R4 before 4a; 160a, moved from 4 to 4a by 165a; and 3c over one docs-only commit, R3 before 3c; 130a\)$')"
t "19t1b 4b on its previous gated commit (no commit between): passes (0) with no hop line" "0 0" "$(DH19 "$G3R" "$G3R" 4b) $(grep -c . "$LAST" || true)"
t "19t2 5 over R4 (one docs-only commit): passes (0), one line, the hop R4, docs only, parent 3g" "0 1 yes" "$(DH19 "$R4R" "$G3R" 5) $(grep -c . "$LAST") $(has "^hop $R4R docs-only \(parent $G3R\)$")"
t "19t3 5 over two docs-only commits: refused (1), 3g not reached within one first-parent step" "1 yes" "$(DH19 "$X19S" "$G3R" 5) $(has "^docs-hops FAIL: $G3R not reached within 1 first-parent steps$")"
t "19t4 5 over a merge of 3g and R4: refused (1) by the merge branch, naming 169a" "1 yes" "$(DH19 "$M19S" "$G3R" 5) $(has "^docs-hops FAIL: $M19S is a merge; commit 5 may stand over one docs-only commit only \(169a\)$")"
t "19t5 5 over one commit that changes a step input (the probe harness): refused (1), naming it" "1 yes" "$(DH19 "$Y19S" "$G3R" 5) $(has "^docs-hops FAIL: $Y19S changes docs/evidence/sjl-15-001/probes, a step input")"
t "19t6 5 over one commit that changes a path outside docs/: refused (1)" "1 yes" "$(DH19 "$Z19S" "$G3R" 5) $(has "^docs-hops FAIL: $Z19S changes paths outside docs/ against its first parent$")"
t "19t7 11 over R4: passes (0), one hop line" "0 1" "$(DH19 "$R4R" "$G3R" 11) $(grep -c '^hop ' "$LAST")"
t "19t8 12 over R4: refused (1), its text naming 169a's allowance with 3c's last" "1 yes" "$(DH19 "$R4R" "$G3R" 12) $(has '^docs-hops FAIL: commit 12 may not stand over docs-only commits \(only .*; 5 to 11 over one docs-only commit each; 169a; .*; and 3c over one docs-only commit, R3 before 3c; 130a\)$')"
else
  for n in 19s1 19s2 19s3 19s4 19s5 19s6 19s7 19t1 19t1b 19t2 19t3 19t4 19t5 19t6 19t7 19t8; do t "$n not run: the real commits are not readable through the alternates" 2 "$N19S"; done
fi
echo "# harness: $PASSN passed, $FAILN failed, at $(date -u +%FT%TZ)"
echo "HARNESS-RESULT $PASSN passed, $FAILN failed" >&3
[ "$FAILN" = 0 ]
