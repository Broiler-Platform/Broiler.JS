#!/usr/bin/env bash
# run-step-v13.sh <label> <step> <commit40> <out>: one gated step of one commit (spec 1.2-1.5, 2.3-2.7, 3, 5.1), run by
# wrap-v13.sh inside run-v13.sh's lock. Steps: a, b, c, d, e-eval-neg, e-annexb-neg, e-class-neg, dev. Step folders are
# <commit folder>/<step> (spec 1.4); a 35c rerun goes to the sibling <out>-35c (for step c: <commit folder>/c-35c).
# Environment interface (spec 1.3): B1_LIST_SHA256 (required), A3_PREV, A3_PREV_LABEL, A3_A_LABEL, A3_ALLOW, B1_LABEL,
# B1_DEV_SNIPPETS, B1_SNIPPETS (step d under SNIPPETS_RULE=dev-and-d), B1_PROBES, B1_COMMIT_ID (optional: if set it must equal the id in the commit folder's commit-id.txt,
# which alone gives answer 90a's scope). Answers 91a-99a (spec 9): the freeze reads lib-v13.sh freeze_at (the 12-08 file
# absent only before the merge, 97a); the previous commit is its folder's commit-id.txt, reached through docs-only
# commits only (docs_hops: the merge and R1 before 3a, R2 before 3b, 97a; R3 before 3c, one hop, 130a, v13 fix 10); at
# step c the dated one-row list STEPC_ADMIT_LIST (93a) is required at
# commit STEPC_ADMIT_COMMIT and passed to check-step; PREV_RULE (98a) and B1PROBE_RULE (99a) are passed as configured;
# outside the reference a build warning the reference's same step lacks is a stop from commit 1 (reading (o), 92a); a
# commit-id.txt naming 1b or 1c (NOT_MADE_IDS, 92a) is refused; docs-only hops only for 3a and 3b (DOCS_HOP_IDS, at most
# DOCS_HOPS_MAX; 87a, 97a) and for 3c over one docs-only commit that is not a merge (lib-v13.sh DOCS_HOP_ONE_IDS; 130a,
# v13 fix 10), none touching a step input (STEP_INPUT_PATHS). At a commit's step d answer 105a's companion list B1REF_LIST is
# required (HASHCHECK OK, of its form, listed by the first launch of a commit; the id in B1REF_COMMIT_ORDER) and passed to
# check-step (v13 fix 5; spec 2.6 item 3, N-33); from 3e on answer 140a's list (lib-v13.sh) is passed in its place under
# its own proof (v13 fix 12). This script reads nothing of its own commit folder's step c, so steps d
# and e launch after a step-c stop as after a pass; commit-candidate-v13.sh alone decides step c's label (90a's
# fail-then-pass, or the owner record of lib-v13.sh stepc_owner: v13 fix 11, answer 136a).
# Exit codes: 0 clean; 10 check-step STOP (incl. step c's stops and a reference step with a non-passing test); 2 usage
# or a refused input; 3 a folder that must not exist exists, or the archive failed; 4 check-step could not compare; 5
# build failed twice; 6 run failure after its one 35c rerun, or a build that passed only at its 35c second build (a stop
# to the owner either way); 87/88/90/91 as spec 4.7 (87 comes from wrap-v13.sh's watchdog). The folder's hashes.txt is
# written by wrap-v13.sh after this script exits (spec 1.4: by the folder's last writer).
set -euo pipefail
HERE=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd -P)
# shellcheck source=lib-v13.sh
. "$HERE/lib-v13.sh"

[ $# -eq 4 ] || die "usage: run-step-v13.sh <label> <step> <commit40> <out>"
LABEL=$1; STEP=$2; COMMIT=$3; OUT=$4
confine "$OUT" "<out>" || exit 2   # spec 1.2 item 10, before the first write
L=$OUT/logs
mkdir -p "$L"
ST=$L/run-step.log
note() { echo "$(utc) $*" >> "$ST"; }
stopx() { local rc=$1; shift; note "END rc=$rc: $*"; echo "$*" >&2; exit "$rc"; }

# ---- 1.2 item 1: the environment interface --------------------------------------------------------------------------
[ -n "${B1_LIST_SHA256:-}" ] || stopx 91 "B1_LIST_SHA256 unset"
[ -f "$V13_LIST" ] && [ "$(sha "$V13_LIST")" = "$B1_LIST_SHA256" ] || stopx 91 "the v13 list is not B1_LIST_SHA256"
is_hex40 "$COMMIT" || stopx 2 "commit $COMMIT is not 40 hex"
git -C "$REPO" cat-file -e "$COMMIT^{commit}" 2>/dev/null || stopx 2 "commit $COMMIT not in $REPO"
case " $STEPS_ALL dev " in *" $STEP "*) ;; *) stopx 2 "unknown step $STEP" ;; esac
[ -z "$(find "$OUT" -mindepth 1 -maxdepth 1 ! -name logs -print -quit)" ] || stopx 2 "$OUT is not empty"
C35=${OUT}-35c
[ ! -e "$C35" ] || stopx 3 "$C35 exists (a 35c folder of an earlier taking)"
CD=$(dirname "$OUT")
REFMODE=0
if [ "$STEP" = dev ]; then PREVDIR=-   # a development check compares nothing here (devcheck/devcmp read it)
elif [ -z "${A3_PREV:-}" ]; then
  [ "$COMMIT" = "$REF_BASE" ] || stopx 2 "A3_PREV unset outside the reference run (the commit is not $REF_BASE)"
  REFMODE=1; PREVDIR=-
elif [ "$A3_PREV" = ref ]; then PREVDIR=$REF
else
  case "$A3_PREV" in /*) PREVDIR=$A3_PREV ;; *) PREVDIR=$S/$A3_PREV ;; esac
  PREVDIR=$(realpath -m -- "$PREVDIR")
  case "$PREVDIR" in "$(realpath -m -- "$S")"/*) ;; *) stopx 2 "A3_PREV $A3_PREV resolves outside $S" ;; esac
  [ -d "$PREVDIR" ] || stopx 2 "A3_PREV folder $PREVDIR missing"
fi
[ -z "${A3_ALLOW:-}" ] || { [[ "$A3_ALLOW" == /* ]] && [ -f "$A3_ALLOW" ]; } || stopx 2 "A3_ALLOW must be an absolute path to a file"
case "$SNIPPETS_RULE" in dev-and-d|dev-only) ;; *) stopx 2 "SNIPPETS_RULE=$SNIPPETS_RULE: dev-and-d or dev-only" ;; esac
TREE=$BUILD/$LABEL
DTMP=$(dotnet_tmp "$LABEL") || stopx 2 "label $LABEL: letters, digits, . _ - only"   # every dotnet invocation's TMPDIR (lib-v13.sh dotnet_env)
pyclean() { clean_env "$DTMP" "$@"; }   # every python3 call of this script: lib-v13.sh clean_env (spec 1.2 item 4; v13 fix 3)
[ "$STEP" != dev ] || { [[ "${B1_LABEL:-}" =~ ^c[0-9a-z]+-dev[1-9]$ ]] && [ "$LABEL" = "dev-$B1_LABEL" ]; } || stopx 2 "a development check needs B1_LABEL=c<id>-dev<k> and the label dev-<B1_LABEL>"
{
  echo "label=$LABEL step=$STEP commit=$COMMIT out=$OUT tree=$TREE reference-mode=$REFMODE"
  for v in B1_LIST_SHA256 A3_PREV A3_PREV_LABEL A3_A_LABEL A3_ALLOW B1_LABEL B1_DEV_SNIPPETS B1_SNIPPETS B1_PROBES B1_COMMIT_ID; do echo "$v=${!v:-unset}"; done
  [ -n "${A3_ALLOW:-}" ] && echo "A3_ALLOW sha256 $(sha "$A3_ALLOW")"
  echo "PREV_RULE=$PREV_RULE B1PROBE_RULE=$B1PROBE_RULE SNIPPETS_RULE=$SNIPPETS_RULE WORK_BASE_RULE=$WORK_BASE_RULE MERGE_RULE=$MERGE_RULE CONSUMPTION_MIB=$CONSUMPTION_MIB STEPC_90A_COMMITS=$STEPC_90A_COMMITS"
} > "$OUT/env.txt"
note "start $LABEL $STEP $COMMIT"

# ---- 1.2 item 5: the freeze re-read (before anything is written under BUILD); the 12-08 file by answer 97a ------------
# freeze_at reads the commit's id for the 12-08 rule (absent allowed before the merge at MERGE_BEFORE_IDS only); the id
# is taken here as the folder's commit-id.txt states it and is verified (HASHCHECK, the commit) just below, before
# anything is built; with no file it is "-" (ancestry alone), and the step is then refused below (rc 2).
FID=-
if [ "$STEP" != dev ] && [ "$REFMODE" = 0 ] && [ -f "$CD/$COMMIT_ID_FILE" ]; then FID=$(awk -F'\t' 'NF==2{print $1; exit}' "$CD/$COMMIT_ID_FILE"); FID=${FID:--}; fi
freeze_at "$REPO" "$COMMIT" "$FID" > "$OUT/freeze.txt" 2>&1 || stopx 91 "frozen blob or Frontend freeze changed (freeze.txt)"

# ---- the commit's id (answer 90a's scope) from its folder's hashed commit-id.txt -----------------------------------
CID=-
if [ "$STEP" != dev ] && [ "$REFMODE" = 0 ]; then
  f=$CD/$COMMIT_ID_FILE
  [ -f "$f" ] || stopx 2 "$f missing (one line '<brief id> TAB <commit40>', written and cont-listed before the commit's first step)"
  hc "$f" 2>/dev/null || stopx 91 "$f: HASHCHECK FAIL (not in the cont list at its sum)"
  CID=$(awk -F'\t' 'NF==2{print $1}' "$f" | head -1); fc=$(awk -F'\t' 'NF==2{print $2}' "$f" | head -1)
  [ "$(grep -c . "$f")" = 1 ] && [ -n "$CID" ] && [ "$fc" = "$COMMIT" ] || stopx 2 "$f does not name $COMMIT (it reads '$(head -1 "$f")')"
  [ -z "${B1_COMMIT_ID:-}" ] || [ "$B1_COMMIT_ID" = "$CID" ] || stopx 2 "B1_COMMIT_ID=$B1_COMMIT_ID but $f names $CID"
  [ "$FID" = "$CID" ] || stopx 2 "the freeze read commit id $FID, $f gives $CID"
  case " $NOT_MADE_IDS " in *" $CID "*) stopx 2 "$f names commit $CID, which answer 92a records as not made (NOT_MADE_IDS)" ;; esac
  echo "commit id $CID from $f ($(sha "$f"))" >> "$OUT/env.txt"
fi

# ---- answer 105a's companion list at a commit's step d (v13 fix 5; spec 2.6 item 3, N-33) ----------------------------
# Required at every commit's step d: the commit's id in B1REF_COMMIT_ORDER (else the list cannot place it, rc 2), the list
# at HASHCHECK OK and of its form (91), and in a recorded cont list by the first launch of any commit other than the
# reference's (launch-events.log; this run's own time if none: 105a, "a dated text written before commit 1"). The proof
# is per list (answer 140a, v13 fix 12): from commit 3e on, answer 140a's list (lib-v13.sh B1REF_EXT_LIST) is passed in
# place of config's, under its own proof (b1ref_ext_check: written before the first launch of a commit after 3d).
B1REF_ARGS=()
if [ "$REFMODE" = 0 ] && [ "$STEP" = d ]; then
  case " $B1REF_COMMIT_ORDER " in *" $CID "*) ;; *) stopx 2 "commit $CID is not in B1REF_COMMIT_ORDER ($B1REF_COMMIT_ORDER): answer 105a's list cannot place it" ;; esac
  [ -f "$B1REF_LIST" ] || stopx 91 "commit $CID's step d needs answer 105a's list $B1REF_LIST (v13 fix 5)"
  hc "$B1REF_LIST" 2>/dev/null || stopx 91 "$B1REF_LIST: HASHCHECK FAIL (not in the cont list at its sum; answer 105a)"
  pyclean python3 -I "$HERE/check-step-v13.py" b1ref-check --b1ref-list "$B1REF_LIST" --b1ref-order "$B1REF_COMMIT_ORDER" --b1ref-probes "$B1REF_PROBES" >> "$ST" 2>&1 \
    || stopx 91 "$B1REF_LIST is not of answer 105a's list's form (see run-step.log)"
  bfirst=$(awk -v rb="$REF_BASE" '$2=="start" { for (i=3;i<=NF;i++) if (index($i, "commit=") == 1 && $i != "commit=" rb) { print $1; exit } }' "$LOGS/launch-events.log" 2>/dev/null || true)
  bfirst=${bfirst:-$(utc)}
  bwhen=$(listed_by "$B1REF_LIST" "$bfirst") || stopx 91 "$B1REF_LIST was not in a recorded cont list by the first launch of a commit ($bfirst; 105a: written before commit 1)"
  echo "B1REF $B1REF_LIST $(sha "$B1REF_LIST") in the cont list recorded at $bwhen, by the first launch of a commit $bfirst; commit $CID" >> "$OUT/env.txt"
  BLIST=$B1REF_LIST
  # Answer 140a (v13 fix 12): from B1REF_EXT_FROM (3e) on, lib's pinned list is read in place of config's, which keeps the
  # checks above; its own proof is lib-v13.sh b1ref_ext_check's (pin, HASHCHECK, form, in a recorded cont list by the first
  # launch of a commit after B1REF_EXT_BASE, commit 3d), each branch a refusal (91).
  if b1ref_ext_governs "$CID"; then
    bext=$(b1ref_ext_check "$CID") || stopx 91 "$bext"
    echo "B1REF-140A $bext" >> "$OUT/env.txt"
    BLIST=$B1REF_EXT_LIST
  fi
  B1REF_ARGS=(--b1ref-list "$BLIST" --b1ref-order "$B1REF_COMMIT_ORDER" --b1ref-probes "$B1REF_PROBES" --commit-id "$CID")
fi


# ---- the previous commit's folders: label map, commit and hashes (spec 2.2) ----------------------------------------
verify_folder() { # verify_folder <dir> <commit40>: taken at that commit, and at its hashes
  [ -f "$1/archive.txt" ] && [ "$(sed -n 's/^commit //p' "$1/archive.txt")" = "$2" ] || stopx 2 "$1 was not taken at $2 (archive.txt)"
  (cd "$1" && sha256sum -c --quiet hashes.txt) > /dev/null 2>&1 || stopx 2 "$1/hashes.txt does not check"
}
MAPLAB() { awk -F'\t' -v s="$1" '$1==s{print $2}' "$PREVDIR/label-map.txt"; }
if [ "$REFMODE" = 0 ] && [ "$STEP" != dev ]; then
  PARENT=$(git -C "$REPO" rev-parse "$COMMIT^" 2>/dev/null || echo none)
  if [ "$PREVDIR" = "$REF" ]; then
    [ -n "$WORK_BASE" ] || stopx 2 "A3_PREV=ref, but WORK_BASE_RULE=$WORK_BASE_RULE gives no work branch base (spec 0.3, 1.2 item 8; answer 97a sets ref-783e5759)"
    [ "$PARENT" = "$WORK_BASE" ] || stopx 2 "A3_PREV=ref, but $COMMIT's parent is $PARENT, not the work branch base $WORK_BASE ($WORK_BASE_RULE)"
    PREVC=$REF_BASE
  else
    # the previous gated commit is its folder's commit-id.txt; between it and this commit's parent only docs-only
    # commits may stand (the merge after commit 2 and R1, answer 97a; spec 1.2 item 8)
    pf=$PREVDIR/$COMMIT_ID_FILE
    [ -f "$pf" ] || stopx 2 "$pf missing (the previous commit's id)"
    hc "$pf" 2>/dev/null || stopx 91 "$pf: HASHCHECK FAIL (not in the cont list at its sum)"
    PREVC=$(awk -F'\t' 'NF==2{print $2}' "$pf" | head -1)
    is_hex40 "$PREVC" || stopx 2 "$pf names no 40-hex commit"
    hrc=0; hops=$(docs_hops "$REPO" "$PARENT" "$PREVC" "$CID") || hrc=$?
    [ "$hrc" != 2 ] || stopx 91 "the previous commit $PREVC: a docs-only hop's record is not at its listed sum: $(echo "$hops" | tail -1)"
    [ "$hrc" = 0 ] || stopx 2 "the previous commit $PREVC is not reached from the parent $PARENT through docs-only commits: $(echo "$hops" | tail -1)"
    [ -z "$hops" ] || echo "$hops" | sed 's/^/docs-only /' >> "$OUT/env.txt"
    [ -f "$PREVDIR/label-map.txt" ] && [ -f "$PREVDIR/label-map.sha256" ] || stopx 2 "$PREVDIR has no label map (the previous commit is not committed)"
    sha256sum -c --quiet "$PREVDIR/label-map.sha256" > /dev/null 2>&1 || stopx 2 "$PREVDIR/label-map.sha256 does not check"
    hc "$PREVDIR/label-map.txt" 2>/dev/null || stopx 91 "$PREVDIR/label-map.txt: HASHCHECK FAIL (not in the cont list at its sum)"
    [ -z "${A3_PREV_LABEL:-}" ] || [ "$STEP" != c ] || [ "$A3_PREV_LABEL" = "$(MAPLAB c)" ] || stopx 2 "A3_PREV_LABEL=$A3_PREV_LABEL, but the label map gives c -> $(MAPLAB c)"
    [ -z "${A3_A_LABEL:-}" ] || [ "$A3_A_LABEL" = "$(MAPLAB a)" ] || stopx 2 "A3_A_LABEL=$A3_A_LABEL, but the label map gives a -> $(MAPLAB a)"
  fi
  echo "parent $PARENT; previous folders taken at $PREVC" >> "$OUT/env.txt"
fi
# the previous commit's folder for a step (labels from its label map only, spec 2.2)
step_prev_dir() { # step_prev_dir <step>: prints the folder, or - in reference mode
  local s=$1 lab
  [ "$REFMODE" = 0 ] || { echo -; return; }
  if [ "$PREVDIR" = "$REF" ]; then echo "$REF/$s"; return; fi
  lab=$(MAPLAB "$s")
  [ -n "$lab" ] || stopx 2 "the label map in $PREVDIR has no row for $s"
  echo "$PREVDIR/$lab"
}
if [ "$REFMODE" = 0 ] && [ "$STEP" != dev ]; then
  base=$STEP
  verify_folder "$REF/$base" "$REF_BASE"; verify_folder "$(step_prev_dir "$base")" "$PREVC"
  if [ "$STEP" = b ]; then
    verify_folder "$REF/a" "$REF_BASE"; verify_folder "$(step_prev_dir a)" "$PREVC"
  fi
fi

# ---- A3_ALLOW: hashed before the commit's first gated step (spec 2.2), proved from cont-recorded.txt --------------
if [ -n "${A3_ALLOW:-}" ]; then
  hc "$A3_ALLOW" 2>/dev/null || stopx 91 "A3_ALLOW $A3_ALLOW: HASHCHECK FAIL"
  pyclean python3 -I "$HERE/check-step-v13.py" allow-check --allow "$A3_ALLOW" >> "$ST" 2>&1 || stopx 91 "A3_ALLOW $A3_ALLOW is not of the allow file's form (answer 98a; spec 2.2; see run-step.log)"
  first=$(awk -v cd="$CD/" '$2=="start" { for (i=3;i<=NF;i++) if (index($i, "out=" cd) == 1) { print $1; exit } }' "$LOGS/launch-events.log" 2>/dev/null || true)
  first=${first:-$(utc)}
  when=$(listed_by "$A3_ALLOW" "$first") || stopx 91 "A3_ALLOW $A3_ALLOW was not in a recorded cont list by the commit's first launch ($first)"
  echo "A3_ALLOW listed by $when (cont-recorded), the commit's first launch $first" >> "$OUT/env.txt"
fi

# ---- 1.2 item 2: disk projection and the archive (spec 4.6, 4.8) ----------------------------------------------------
case "$STEP" in a|b|e-*) [ ! -e "$SUITE" ] || stopx 3 "$SUITE exists" ;; esac   # before any work (prestart checks it too)
AS=$(archsize_line "$REPO" "$COMMIT"); AMIB=${AS%% *}
FB=$(free_mib "$HOME_FS")
PLOW=$((FB - AMIB - CONSUMPTION_MIB - KEEP_MARGIN))
echo "free-before=$FB archive=$AMIB projected-low=$PLOW" > "$L/disk-plan.txt"
note "archsize $AS; free $FB; projected low $PLOW"
[ "$PLOW" -ge "$FLOOR_LOW" ] || stopx 88 "projected low $PLOW under $FLOOR_LOW"
[ "$FB" -ge $((FLOOR_ARCHIVE + AMIB)) ] || stopx 88 "free $FB under $FLOOR_ARCHIVE + $AMIB before the archive"
[ ! -e "$TREE" ] || stopx 3 "$TREE exists"
mkdir -p "$TREE"
machine_record "$LABEL before" "$DTMP" > "$L/machine-before.txt" 2>&1 || true
git -C "$REPO" archive --format=tar "$COMMIT" | tar -xf - -C "$TREE" || stopx 3 "the archive failed"
FA=$(free_mib "$HOME_FS")
{
  echo "commit $COMMIT"; echo "tree $(git -C "$REPO" rev-parse "$COMMIT^{tree}")"
  echo "mode full (git archive of the whole commit, docs/ included)"; echo "made $(utc)"
  echo "command git -C $REPO archive --format=tar $COMMIT | tar -xf - -C $TREE"
  echo "archsize $AS (MiB files bytes)"; echo "du-mib $(du -sm "$TREE" | cut -f1)"
  echo "free-before $FB free-after-archive $FA"
} > "$OUT/archive.txt"
[ "$FA" -ge "$FLOOR_ARCHIVE" ] || stopx 88 "free $FA under $FLOOR_ARCHIVE after the archive"
case "$STEP" in a|b) # the manifest digest is unmoved (predeclared.md 3.5; spec 0.3)
  m=$(sha "$TREE/$MANIFEST_PATH" 2>/dev/null || echo missing)
  echo "manifest $MANIFEST_PATH sha256 $m (pinned $MANIFEST_SHA256)" >> "$OUT/archive.txt"
  [ "$m" = "$MANIFEST_SHA256" ] || stopx 91 "$MANIFEST_PATH is $m, not $MANIFEST_SHA256" ;;
esac

# ---- 1.2 item 3: the suite (a, b, e) --------------------------------------------------------------------------------
SUITE_ROOT=""
case "$STEP" in a|b|e-*)
  fs=$(free_mib "$SHM_FS")
  [ "$fs" -ge "$SHM_SUITE_NEED_MIB" ] || stopx 90 "/dev/shm free $fs under $SHM_SUITE_NEED_MIB before extraction"
  mkdir -p "$BUILD/.pin-$LABEL" "$SUITE"
  git -C "$VM" cat-file blob "$VM_COMMIT:$TEST262_TAR_PATH" > "$BUILD/.pin-$LABEL/test262.tar.gz" || stopx 91 "the test262 tar blob cannot be read"
  got=$(sha "$BUILD/.pin-$LABEL/test262.tar.gz")
  { echo "expected $TEST262_TAR_SHA256"; echo "found $got"; } > "$OUT/suite.log"
  [ "$got" = "$TEST262_TAR_SHA256" ] || stopx 91 "the test262 tar's sum is $got"
  tar -xzf "$BUILD/.pin-$LABEL/test262.tar.gz" -C "$SUITE" || stopx 90 "the suite's extraction failed"
  SUITE_ROOT=$SUITE/$TEST262_TOP; [ -d "$SUITE_ROOT/test" ] || SUITE_ROOT=$SUITE
  echo "extracted to $SUITE_ROOT: $(find "$SUITE" -type f | wc -l) files, $(du -sm "$SUITE" | cut -f1) MiB" >> "$OUT/suite.log"
  rm -f "$BUILD/.pin-$LABEL/test262.tar.gz" ;;
esac

if [ "${V13_SELFTEST_ACTIVE:-0}" = 1 ] && [ "${SELFTEST_STOP_AFTER_HEAD:-0}" = 1 ]; then
  note "self-test: stopped after the common head"; machine_record "$LABEL after" "$DTMP" > "$L/machine-after.txt" 2>&1 || true; exit 0
fi

# ---- dotnet, the clean environment, the build (1.2 item 4) ----------------------------------------------------------
# Every dotnet invocation below, direct or through a tool (run_probes.sh, run_test262.py), runs through clean(), which is
# lib-v13.sh dotnet_env with this label's folder: 'env -i' with an allowlist (HOME, USER, LOGNAME, SHELL, the proxy and
# CA variables when set), PATH rebuilt ($DOTNET_ROOT_DIR, /usr/local/bin:/usr/bin:/bin; node's folder for step e's
# run_test262.py only, 'clean --node'), DOTNET_ROOT=$DOTNET_ROOT_DIR, DOTNET_CLI_TELEMETRY_OPTOUT=1, DOTNET_NOLOGO=1,
# DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1, MSBUILDDISABLENODEREUSE=1, DOTNET_CLI_USE_MSBUILD_SERVER=0,
# UseSharedCompilation=false, TMPDIR, TMP and TEMP = $BUILD/.tmp-<label>, NUGET_SCRATCH=<TMPDIR>/NuGetScratch, TZ=UTC;
# nothing else (no LANG, LANGUAGE, LC_* or BROILER_* but a NAME=VALUE the call names; no token or credential).
# run_probes.sh needs bash, timeout, env, python3 and dotnet; run_test262.py python3, dotnet and node: all on that PATH.
# run-v13.sh's stop-servers runs in the same environment for the same label.
# Every python3 call of this script runs through pyclean() (v13 fix 3, defined at DTMP above), lib-v13.sh clean_env:
# 'env -i' with HOME, USER, LOGNAME and SHELL when set, PATH=/usr/local/bin:/usr/bin:/bin, TZ=UTC, and TMPDIR, TMP and
# TEMP = $BUILD/.tmp-<label>; no dotnet setting, proxy, CA file, token or credential. So the code of a repository tree
# (step a's compare_parse_corpus.py from the candidate tree, step b's pinned classify_c.py) and v13's own
# (check-step-v13.py, the two inline python3 -c) see none of the session's environment; all they read is their
# arguments (spec 1.2 item 4). git runs outside both (it runs no code of a tree) with the exported folder below.
export TMPDIR=$DTMP TMP=$DTMP TEMP=$DTMP NUGET_SCRATCH=$DTMP/NuGetScratch; mkdir -p "$NUGET_SCRATCH"
clean() { dotnet_env "$DTMP" "$@"; }
DLL=$TREE/Broiler.JS/Broiler.JavaScript/bin/Release/$TFM/BroilerJS.dll
build_list() { # the projects each step needs
  case "$STEP" in
    a) echo "TOOL" ;;
    b) echo "TOOL AID Broiler.JS/Broiler.JavaScript.Compiler.Tests Broiler.JS/Broiler.JavaScript.Integration.Tests Broiler.JS/Broiler.JavaScript.Modules.Tests Broiler.JS/Broiler.JavaScript.Portable.Tests" ;;
    c) echo "Broiler.JS/Broiler.JavaScript.Compiler.Tests Broiler.JS/Broiler.JavaScript.Parser.Tests Broiler.JS/Broiler.JavaScript.Integration.Tests" ;;
    d) echo "Broiler.JS/Broiler.JavaScript.Vectors.Tests Broiler.JS/Broiler.JavaScript" ;;
    e-*|dev) echo "Broiler.JS/Broiler.JavaScript" ;;
  esac
}
build_once() { # build_once <log>
  local p rc=0
  for p in $(build_list); do
    case "$p" in
      TOOL) (cd "$TREE" && clean dotnet build -c Release -nologo --disable-build-servers --artifacts-path "$TREE/.art" docs/evidence/sjl-12-001/tools/parse-corpus/parse-corpus.csproj) >> "$1" 2>&1 || rc=1 ;;
      AID) (cd "$AID" && clean dotnet build -c Release -nologo --disable-build-servers --artifacts-path "$AIDROOT/.art" "$AID/codes-aid.csproj") >> "$1" 2>&1 || rc=1 ;;
      *) (cd "$TREE" && clean dotnet build "$p" -c Release -nologo --disable-build-servers) >> "$1" 2>&1 || rc=1 ;;
    esac
  done
  return $rc
}
# part C's pinned tools: classify_c.py and codes-aid/ from PARTC_COMMIT (filed there; not the commit's own copy).
# v13 fix 4: the codes aid is built OUTSIDE the archived tree, in $BUILD/.aid-<label>/codes-aid, as its own header says
# ("scratch, outside any repository tree"; codes-aid.csproj at PARTC_COMMIT). Inside the tree (v13 up to fix 3:
# $TREE/.partc/codes-aid) MSBuild imported the tree's root Directory.Build.props, whose version-less
# '<PackageReference Include="Microsoft.Net.Compilers.Toolset" PrivateAssets="all" />' (783e5759 L169; the version is set
# centrally, Directory.Packages.props) met the aid's ManagePackageVersionsCentrally=false: NU1015 at restore, both builds,
# RB-4's ref-b rc 5. No folder from the aid's folder up to / may hold a file MSBuild, NuGet or the SDK resolver reads
# from a parent folder (AID_PARENT_FILES); one there is refused before the build (rc 2).
AIDROOT=$BUILD/.aid-$LABEL; AID=$AIDROOT/codes-aid
AID_PARENT_FILES="Directory.Build.props Directory.Build.targets Directory.Build.rsp Directory.Packages.props global.json NuGet.config"
if [ "$STEP" = b ]; then
  mkdir -p "$TREE/.partc"
  git -C "$REPO" show "$PARTC_COMMIT:docs/evidence/sjl-15-001/tools/part-c/classify_c.py" > "$TREE/.partc/classify_c.py"
  [ "$(sha "$TREE/.partc/classify_c.py")" = "$CLASSIFY_SHA256" ] || stopx 91 "classify_c.py at $PARTC_COMMIT is not $CLASSIFY_SHA256"
  [ ! -e "$AIDROOT" ] || stopx 3 "$AIDROOT exists (the codes aid's folder of an earlier taking)"
  mkdir -p "$AIDROOT"
  git -C "$REPO" archive --format=tar "$PARTC_COMMIT" docs/evidence/sjl-15-001/tools/part-c/codes-aid | tar -xf - -C "$AIDROOT" --strip-components=5
  [ -f "$AID/codes-aid.csproj" ] || stopx 91 "the codes aid at $PARTC_COMMIT was not extracted to $AID"
  ad=$AID
  while :; do
    for n in $AID_PARENT_FILES; do
      hit=$(find "$ad" -mindepth 1 -maxdepth 1 -iname "$n" -print -quit 2>/dev/null || true)
      [ -z "$hit" ] || stopx 2 "the codes aid would not be built outside any repository tree: $hit (MSBuild, NuGet or the SDK reads it from a parent folder; codes-aid.csproj's header, v13 fix 4)"
    done
    [ "$ad" != / ] || break
    ad=$(dirname "$ad")
  done
  echo "codes aid $AID (outside the archived tree; none of $AID_PARENT_FILES from it up to /)" >> "$OUT/env.txt"
  git -C "$REPO" show "$PARTC_COMMIT:$REV_PASS_ABSENT_PATH" > "$TREE/.partc/rev-pass-absent.md"
  [ "$(sha "$TREE/.partc/rev-pass-absent.md")" = "$REV_PASS_ABSENT_SHA256" ] || stopx 91 "41c's dated file is not $REV_PASS_ABSENT_SHA256"
fi
note "build"
BUILD35C=0
if ! build_once "$L/build.out.txt"; then
  note "build failed: answer 35c, built once more in the same tree"
  if ! build_once "$L/build-rerun.out.txt"; then stopx 5 "the build failed twice (35c)"; fi
  BLOG=$L/build-rerun.out.txt; BUILD35C=1
else BLOG=$L/build.out.txt; fi
grep -E 'warning [A-Z]+[0-9]+' "$BLOG" | sed "s|$AIDROOT/|.aid/|g; s|$TREE/||g; s/^ *//" | LC_ALL=C sort -u > "$OUT/build-warnings.txt" || true
gzip -9n -c "$BLOG" > "$OUT/build.log.gz"

# ---- the steps' own runs ---------------------------------------------------------------------------------------------
# Each run_<step> <out folder> returns 0 for an answer (the tool's by-design exit), 1 for a run failure.
TOOL=$TREE/.art/bin/parse-corpus/release/parse-corpus.dll
AIDDLL=$AIDROOT/.art/bin/codes-aid/release/codes-aid.dll   # built outside the archived tree (v13 fix 4)
test_proj() { # test_proj <out> <project dir> [filter]: trx into <out>/trx/<project>.trx; rc 0/1 is an answer
  local o=$1 p=$2 f=${3:-} n rc=0
  n=$(basename "$p"); mkdir -p "$o/trx"
  if [ -n "$f" ]; then (cd "$TREE" && clean dotnet test "$p" -c Release --no-build --nologo --filter "$f" --results-directory "$o/trx" --logger "trx;LogFileName=$n.trx") > "$o/test-$n.out.txt" 2>&1 || rc=$?
  else (cd "$TREE" && clean dotnet test "$p" -c Release --no-build --nologo --results-directory "$o/trx" --logger "trx;LogFileName=$n.trx") > "$o/test-$n.out.txt" 2>&1 || rc=$?; fi
  echo "$n rc=$rc" >> "$o/tests.rc"
  [ -f "$o/trx/$n.trx" ] && { [ "$rc" = 0 ] || [ "$rc" = 1 ]; }
}
run_a() {
  local o=$1
  (cd "$TREE" && clean dotnet "$TOOL" --manifest "$MANIFEST_PATH" --test262 "$SUITE_ROOT" --out "$o/parse-corpus-c.tsv.gz") > "$o/a.tool.txt" 2>&1 || return 1
  if [ "$REFMODE" = 0 ]; then # PR-155-25's cross-check, written beside, deciding nothing
    (cd "$TREE" && pyclean python3 -I scripts/compliance/compare_parse_corpus.py acceptance --base "$REF/a/parse-corpus-c.tsv.gz" --after "$o/parse-corpus-c.tsv.gz" \
      --manifest "$MANIFEST_PATH" --output "$o/acceptance-vs-ref.json") > "$o/acceptance-vs-ref.txt" 2>&1 || echo "rc=$? (a cross-check; decides nothing)" >> "$o/acceptance-vs-ref.txt"
  fi
}
records_root() { # records_root <commit> <dir>: the base commit's records classify_c.py reads
  local c=$1 d=$2 p
  for p in docs/evidence/sjl-15-001/corrections/corrections.tsv docs/evidence/sjl-15-001/corrections/class-e.tsv \
           docs/evidence/sjl-15-001/corrections/class-t.tsv Broiler.ECMAScript/docs/frontend/stages.tsv; do
    mkdir -p "$d/$(dirname "$p")"; git -C "$REPO" show "$c:$p" > "$d/$p" || return 1
  done
}
classify() { # classify <records> <base c> <base d1> <out dir> <codes file>: classify_c.py once
  (cd "$TREE" && pyclean python3 -I "$TREE/.partc/classify_c.py" "$1" "$MANIFEST_PATH" "$2" "$A/parse-corpus-c.tsv.gz" \
     "$3" "$o/parse-corpus-d1.tsv.gz" "$4" --codes "$5" --rev-pass-absent "$TREE/.partc/rev-pass-absent.md" "$REV_PASS_ABSENT_SHA256") > "$4.txt" 2>&1
}
run_b() {
  local o=$1 pa pb pc ids grp
  (cd "$TREE" && clean dotnet "$TOOL" --dump --order manifest --manifest "$MANIFEST_PATH" --test262 "$SUITE_ROOT" --out "$o/parse-corpus-d1.tsv.gz") > "$o/b.dump.txt" 2>&1 || return 1
  # the closure-sensitive classes (closure-suites.txt, blob-checked by the freeze) and PR-155-15's class, by project
  grp=$(awk -F'\t' '!/^#/ && NF>=2 {split($1,a,"/"); print a[1] "\t" $2}' "$TREE/docs/evidence/sjl-15-001/inputs/closure-suites.txt"
        printf 'Broiler.JavaScript.Integration.Tests\tBroiler.JavaScript.Integration.Tests.DirectEvalStrictnessAndHeritageTests\n')
  for pc in $(echo "$grp" | cut -f1 | LC_ALL=C sort -u); do
    f=$(echo "$grp" | awk -F'\t' -v p="$pc" '$1==p{printf "%sFullyQualifiedName~%s.", (n++?"|":""), $2}')
    test_proj "$o" "Broiler.JS/$pc" "$f" || return 1
  done
  [ "$REFMODE" = 0 ] || return 0
  A=$CD/a
  [ -f "$A/parse-corpus-c.tsv.gz" ] && (cd "$A" && sha256sum -c --quiet hashes.txt) || { echo "this commit's step a ($A) is missing or not at its hashes"; return 1; }
  [ "$(sed -n 's/^commit //p' "$A/archive.txt")" = "$COMMIT" ] || { echo "this commit's step a ($A) was not taken at $COMMIT"; return 1; }
  ids=$o/codes-ids.tsv
  pyclean python3 -I -c '
import gzip, sys
seen = []
for line in gzip.open(sys.argv[1], "rt", encoding="utf-8"):
    f = line.rstrip("\n").split("\t")
    if line.startswith("#") or len(f) < 6 or f[0] == "id":
        continue
    if f[3] == "refused" and (f[0], f[1]) not in seen:
        seen.append((f[0], f[1]))
for i, v in seen:
    print(i + "\t" + v)
' "$A/parse-corpus-c.tsv.gz" > "$ids" || return 1
  (cd "$TREE" && clean dotnet "$AIDDLL" "$TREE" "$MANIFEST_PATH" "$SUITE_ROOT" "$ids" "$o/codes-K.tsv" "$o/codes-P.tsv") > "$o/codes-aid.txt" 2>&1 || return 1
  # Each entry read by its own request's codes (the aid's K and P requests differ for a module, codes-aid/Program.cs
  # header): classify-ref with codes-P gives the P and dump rows, classify-ref-k with codes-K gives the K rows.
  records_root "$REF_BASE" "$TREE/.records-ref" || return 1
  classify "$TREE/.records-ref" "$REF/a/parse-corpus-c.tsv.gz" "$REF/b/parse-corpus-d1.tsv.gz" "$o/classify-ref" "$o/codes-P.tsv" || return 1
  classify "$TREE/.records-ref" "$REF/a/parse-corpus-c.tsv.gz" "$REF/b/parse-corpus-d1.tsv.gz" "$o/classify-ref-k" "$o/codes-K.tsv" || return 1
  if [ "$PREVDIR" != "$REF" ]; then
    pa=$(step_prev_dir a); pb=$(step_prev_dir b)
    records_root "$PREVC" "$TREE/.records-prev" || return 1
    classify "$TREE/.records-prev" "$pa/parse-corpus-c.tsv.gz" "$pb/parse-corpus-d1.tsv.gz" "$o/classify-prev" "$o/codes-P.tsv" || return 1
    classify "$TREE/.records-prev" "$pa/parse-corpus-c.tsv.gz" "$pb/parse-corpus-d1.tsv.gz" "$o/classify-prev-k" "$o/codes-K.tsv" || return 1
  fi
}
run_c() {
  local o=$1 p
  for p in Broiler.JS/Broiler.JavaScript.Compiler.Tests Broiler.JS/Broiler.JavaScript.Parser.Tests Broiler.JS/Broiler.JavaScript.Integration.Tests; do
    test_proj "$o" "$p" || return 1
  done
  pyclean python3 -I "$HERE/check-step-v13.py" timing --dir "$o" --project "$TIMING_PROJECT" --fqn "$TIMING_FQN"
}
run_b1_probes() { # run_b1_probes <out folder>: B1_PROBES through run_probes.sh with PROGRAM= (89a's new probes)
  local o=$1 st=$TREE/.b1probes
  mkdir -p "$st"
  cp "$TREE/docs/evidence/sjl-15-001/probes/run_probes.sh" "$TREE/docs/evidence/sjl-15-001/probes/prelude.js" "$TREE/docs/evidence/sjl-15-001/probes/epilogue.js" "$st/" || return 1
  cp "$B1_PROBES/probes-b1.js" "$st/probes-b1.js" || return 1
  { printf 'id\texpected\n'; awk -F'\t' '!/^#/ && $1!="id" && NF>=2 {print $1 "\t" $2}' "$B1_PROBES/expected.tsv"; } > "$st/probes.tsv"
  clean PROGRAM=probes-b1.js PROBE_SECONDS=$PROBE_SECONDS bash "$st/run_probes.sh" js "$DLL" "$o/probes-b1" > "$o/probes-b1.run.txt" 2>&1 || return 1
  pyclean python3 -I -c '
import sys
ans = dict(l.rstrip("\n").split("\t", 1) for l in open(sys.argv[1], encoding="utf-8") if "\t" in l)
print("# folder " + sys.argv[3])
print("id\tanswer\texpected\tread")
m = 0
for l in open(sys.argv[2], encoding="utf-8"):
    f = l.rstrip("\n").split("\t")
    if l.startswith("#") or f[0] == "id" or len(f) < 2:
        continue
    a = ans.get(f[0], "NO ANSWER")
    r = "MATCH" if a == f[1] else "DIFF"
    m += r == "MATCH"
    print("\t".join([f[0], a, f[1], r]))
print("# MATCH %d" % m)
' "$o/probes-b1/answers.tsv" "$B1_PROBES/expected.tsv" "$st" > "$o/probes-b1.txt"
}
rb4_first_held() { grep -m1 -E '^[0-9TZ:-]+ lock ref-[^ ]+ HELD$' "$LOGS/gate.log" 2>/dev/null | cut -d' ' -f1 || true; }
manifest_names() { # manifest_names <folder>: the relative paths its MANIFEST.sha256 lists
  sed -E 's/^[0-9a-f]{64}  \*?//; s|^\./||' "$1/MANIFEST.sha256"
}
before_rb4() { # before_rb4 <folder> <what>: its MANIFEST.sha256 checks and was in a recorded cont list by RB-4's first HELD (89a)
  local d=$1 what=$2 first when
  [ -f "$d/MANIFEST.sha256" ] || stopx 91 "$what: $d/MANIFEST.sha256 missing (89a)"
  (cd "$d" && sha256sum -c --quiet MANIFEST.sha256) > /dev/null 2>&1 || stopx 91 "$what: the manifest check failed"
  first=$(rb4_first_held)
  [ -n "$first" ] || stopx 91 "$what: no RB-4 'lock ref-* HELD' line in $LOGS/gate.log"
  when=$(listed_by "$d/MANIFEST.sha256" "$first") || stopx 91 "$what: $d/MANIFEST.sha256 was not in a recorded cont list by RB-4's first HELD $first (89a: written and hashed before any run)"
  echo "$what $d manifest $(sha "$d/MANIFEST.sha256") in the cont list recorded at $when, by RB-4's first HELD $first" >> "$OUT/env.txt"
}
b1_probes_check() { # 89a; 12-04b item 4 (dynamic functions measured by the B-1 probes)
  [ -n "${B1_PROBES:-}" ] || stopx 91 "B1_PROBES is required at step $STEP (89a)"
  before_rb4 "$B1_PROBES" B1_PROBES
  manifest_names "$B1_PROBES" | grep -qx 'probes-b1.js' && manifest_names "$B1_PROBES" | grep -qx 'expected.tsv' || stopx 91 "B1_PROBES manifest does not list probes-b1.js and expected.tsv"
  local nd; nd=$(awk -F'\t' -v p="$DYNFN_PREFIX" '!/^#/ && $1!="id" && index($1, p)==1' "$B1_PROBES/expected.tsv" | grep -c . || true)
  [ "$nd" -ge 1 ] || stopx 91 "B1_PROBES has no probe of SharedSyntaxBridge.CheckDynamicFunction (id prefix $DYNFN_PREFIX; 12-04b item 4): the check would be left unmeasured (conditional NEXT_Q, dynamic functions)"
  echo "B1_PROBES dynamic-function probes: $nd" >> "$OUT/env.txt"
}
run_d() {
  local o=$1 rc=0
  mkdir -p "$o/trx"
  (cd "$TREE" && clean BROILER_VECTORS_REPORT="$o/engine-vectors.tsv" dotnet test Broiler.JS/Broiler.JavaScript.Vectors.Tests -c Release --no-build --nologo \
     --filter Category=EngineCorpus --results-directory "$o/trx" --logger "trx;LogFileName=vectors.trx") > "$o/vectors.out.txt" 2>&1 || rc=$?
  echo "vectors rc=$rc (the report decides; a missing or incomplete report is a run failure)" >> "$o/tests.rc"
  mv "$o/trx" "$o/vectors-trx" || return 1
  [ -f "$o/engine-vectors.tsv" ] || return 1
  clean PROBE_SECONDS=$PROBE_SECONDS bash "$TREE/docs/evidence/sjl-15-001/probes/run_probes.sh" js "$DLL" "$o/probes-bundle" > "$o/probes-bundle.run.txt" 2>&1 || return 1
  run_b1_probes "$o" || return 1
  # SNIPPETS_RULE=dev-and-d (the strict default, 89a's sentence): the snippet set also runs at step d, compared as rows
  [ "$SNIPPETS_RULE" != dev-and-d ] || run_snippets "$B1_SNIPPETS" "$o"
}
run_e() {
  local o=$1 sub rc=0
  case "$STEP" in e-eval-neg*) sub=$E_SUBSET_eval ;; e-annexb-neg*) sub=$E_SUBSET_annexb ;; e-class-neg*) sub=$E_SUBSET_class ;; esac
  (cd "$TREE" && clean --node python3 -I scripts/compliance/run_test262.py --all-script-host-verifiable --subset "$sub" --include-negative \
     --suite-ref "$TEST262_REF" --suite-root "$SUITE_ROOT" --broiler-dll "$DLL" --minifier terser --terser-module "$TERSER_DIR/node_modules/terser" \
     --output "$o/test262.json" --no-summary-stdout) > "$o/run_test262.out.txt" 2>&1 || rc=$?
  echo "run_test262 rc=$rc (0 all passed, 1 failures among the verdicts; anything else a runner failure)" > "$o/run_test262.rc"
  [ "$rc" = 0 ] || [ "$rc" = 1 ]
}
snippets_check() { # snippets_check <folder> <what>: 89a's "hashed before any run"; only the files its manifest names
  local d=$1 what=$2 rel
  before_rb4 "$d" "$what"   # 89a: "new B-1 probes and snippets written and hashed before any run"
  for rel in $(cd "$d" && find . -maxdepth 1 -type f -name '*.js' | sed 's|^\./||' | LC_ALL=C sort); do
    manifest_names "$d" | grep -qxF -- "$rel" || stopx 91 "$what holds $rel, which its manifest does not list"
  done
}
run_snippets() { # run_snippets <folder> <out folder>: each .js its manifest names, <out>/snippets/<name>.out.txt
  local d=$1 o=$2 n rel
  mkdir -p "$o/snippets"
  for rel in $(manifest_names "$d" | grep -E '^[^/]+\.js$' | LC_ALL=C sort); do
    n=$(basename "$rel" .js); cp "$d/$rel" "$TREE/.snip-$n.js"
    (cd "$TREE" && clean timeout "$SNIPPET_SECONDS" dotnet "$DLL" --script-host ".snip-$n.js" > "$o/snippets/$n.out.txt" 2>&1; echo "# exit=$?" >> "$o/snippets/$n.out.txt") || true
  done
}
run_dev() {
  local o=$1
  [ -n "${B1_DEV_SNIPPETS:-}" ] || stopx 91 "B1_DEV_SNIPPETS with a MANIFEST.sha256 is required"
  snippets_check "$B1_DEV_SNIPPETS" B1_DEV_SNIPPETS
  run_snippets "$B1_DEV_SNIPPETS" "$o"
  clean PROBE_SECONDS=$PROBE_SECONDS bash "$TREE/docs/evidence/sjl-15-001/probes/run_probes.sh" js "$DLL" "$o/probes-bundle" > "$o/probes-bundle.run.txt" 2>&1 || return 1
  if [ -n "${B1_PROBES:-}" ]; then before_rb4 "$B1_PROBES" B1_PROBES; run_b1_probes "$o" || return 1; fi
}
kind=$STEP; case "$STEP" in e-*) kind=e ;; esac
[ "$kind" != d ] || b1_probes_check
# answer 93a: the dated one-row step-c list (spec 2.5 item 6). At commit STEPC_ADMIT_COMMIT it is required; at any other
# commit's step c it is passed when it exists, so the same test's failure there names the list in its STOP line.
STEPC_ARGS=()
if [ "$kind" = c ] && [ "$REFMODE" = 0 ] && { [ "$CID" = "$STEPC_ADMIT_COMMIT" ] || [ -e "$STEPC_ADMIT_LIST" ]; }; then
  [ -f "$STEPC_ADMIT_LIST" ] || stopx 91 "commit $CID's step c needs answer 93a's dated one-row list $STEPC_ADMIT_LIST"
  hc "$STEPC_ADMIT_LIST" 2>/dev/null || stopx 91 "$STEPC_ADMIT_LIST: HASHCHECK FAIL (not in the cont list at its sum)"
  sfirst=$(rb4_first_held)
  [ -n "$sfirst" ] || stopx 91 "the step-c list: no RB-4 'lock ref-* HELD' line in $LOGS/gate.log"
  swhen=$(listed_by "$STEPC_ADMIT_LIST" "$sfirst") || stopx 91 "$STEPC_ADMIT_LIST was not in a recorded cont list by RB-4's first HELD $sfirst (93a: hashed before the reference run)"
  pyclean python3 -I "$HERE/check-step-v13.py" stepc-admit-check --stepc-admit "$STEPC_ADMIT_LIST" --stepc-admit-key "$STEPC_ADMIT_KEY" \
    --stepc-admit-commit "$STEPC_ADMIT_COMMIT" --stepc-admit-msg "$STEPC_ADMIT_MSG" >> "$ST" 2>&1 || stopx 91 "$STEPC_ADMIT_LIST is not answer 93a's one row (see run-step.log)"
  echo "STEPC_ADMIT $STEPC_ADMIT_LIST $(sha "$STEPC_ADMIT_LIST") in the cont list recorded at $swhen, by RB-4's first HELD $sfirst; commit $CID" >> "$OUT/env.txt"
  STEPC_ARGS=(--stepc-admit "$STEPC_ADMIT_LIST" --stepc-admit-key "$STEPC_ADMIT_KEY" --stepc-admit-commit "$STEPC_ADMIT_COMMIT" --stepc-admit-msg "$STEPC_ADMIT_MSG" --commit-id "$CID")
fi
if [ "$kind" = d ] && [ "$SNIPPETS_RULE" = dev-and-d ]; then
  [ -n "${B1_SNIPPETS:-}" ] || stopx 91 "B1_SNIPPETS is required at step d under SNIPPETS_RULE=dev-and-d (89a's snippets; answer 94a)"
  snippets_check "$B1_SNIPPETS" B1_SNIPPETS
fi
if [ "$kind" = e ]; then
  [ -f "$TERSER_DIGEST_FILE" ] && grep -qE '^[0-9a-f]{64}$' "$TERSER_DIGEST_FILE" || stopx 91 "Terser's tree digest is not recorded (N-9)"
  [ "$( cd "$TERSER_DIR" && find . -type f -print0 | LC_ALL=C sort -z | xargs -0 sha256sum | sha256sum | cut -d' ' -f1)" = "$(cat "$TERSER_DIGEST_FILE")" ] || stopx 91 "Terser's tree is not at its digest"
fi

check() { # check <step label> <folder> [extra args]: rows, comparison, check-step.txt; returns check-step's rc
  local s=$1 o=$2; shift 2
  local base=${s%-35c} refd prevd args=()
  refd=$REF/$base; prevd=$(step_prev_dir "$base")
  args=(--step "$s" --dir "$o" --admit "$ADMIT" --allow "${A3_ALLOW:--}" --prev-rule "$PREV_RULE" --b1probe-rule "$B1PROBE_RULE" --snippets-rule "$SNIPPETS_RULE"
        --norm "<OUT>=$o" --norm "<TREE>=$TREE" --norm "<BUILD>=$BUILD" --norm "<SUITE>=$SUITE")
  if [ "$REFMODE" = 1 ]; then args+=(--reference)
  else args+=(--ref "$refd" --prev "$prevd"); [ "$PREVDIR" != "$REF" ] || args+=(--prev-is-ref); fi
  args+=(${STEPC_ARGS[@]+"${STEPC_ARGS[@]}"} ${B1REF_ARGS[@]+"${B1REF_ARGS[@]}"})
  local rc=0
  pyclean python3 -I "$HERE/check-step-v13.py" check "${args[@]}" "$@" >> "$ST" 2>&1 || rc=$?
  return $rc
}
finish() { # finish <rc>: the machine record; wrap-v13.sh writes the folder's hashes.txt after this script exits
  machine_record "$LABEL after" "$DTMP" > "$L/machine-after.txt" 2>&1 || true
  note "END rc=$1"; exit "$1"
}
seal35() { cp "$OUT/archive.txt" "$C35/archive.txt"; hash_folder "$C35"; }   # the rerun's folder: same tree, same commit
rerun35c() { # rerun35c <reason>: the one 35c rerun on the same binaries into <out>-35c, then a stop (rc 6)
  note "RUN FAILURE at $STEP: $1; answer 35c, one rerun on the same binaries into $C35"
  mkdir -p "$C35"
  local r=0
  "run_$kind" "$C35" || r=$?
  [ "$r" != 0 ] || check "$STEP-35c" "$C35" || true
  echo "35c rerun of $STEP: first taking failed ($1), rerun returned $r; a stop to the owner" > "$C35/35c.txt"
  seal35
  echo "RUNFAILURE $STEP: $1; 35c rerun in $C35 (rerun rc $r); stop to the owner" >> "$OUT/check-step.txt"
  [ -f "$OUT/check-step.rc" ] || echo 20 > "$OUT/check-step.rc"
  finish 6
}
rerun_tests() { # rerun_tests <stops file> <key prefix fields>: the failing tests once more, same binaries, into C35
  local stops=$1 skip=$2 k p t projs=() filter=""
  while IFS= read -r k; do
    [ -n "$k" ] || continue
    p=$(echo "$k" | cut -d'|' -f$((skip + 1))); t=$(echo "$k" | cut -d'|' -f$((skip + 2))-); t=${t%%(*}
    case " ${projs[*]:-} " in *" Broiler.JS/$p "*) ;; *) projs+=("Broiler.JS/$p") ;; esac
    filter="$filter${filter:+|}FullyQualifiedName=$t"
  done < <(cut -f1 "$stops" | LC_ALL=C sort -u)
  note "rerun on the same binaries into $C35 ($filter)"
  for p in ${projs[@]+"${projs[@]}"}; do test_proj "$C35" "$p" "$filter" || note "35c rerun: $p gave no complete trx"; done
}

# ---- run, check, the 35c paths ---------------------------------------------------------------------------------------
note "run $STEP"
r=0; "run_$kind" "$OUT" || r=$?
[ "$r" = 0 ] || rerun35c "the run returned $r"
if [ "$STEP" = dev ]; then
  { echo "DEV $B1_LABEL outputs written; read by devcheck-v13.py and devcmp-v13.py"; echo "SUMMARY dev stop=0 note=0 rows=0 rc=0"; } > "$OUT/check-step.txt"
  echo 0 > "$OUT/check-step.rc"
  if [ "$BUILD35C" = 1 ]; then echo "BUILD-35C the first build failed, the second build in the same tree passed; brought to the owner before the reading (35c)" >> "$OUT/check-step.txt"; finish 6; fi
  finish 0
fi
crc=0
case "$kind" in
  b) xa=(); [ "$REFMODE" = 1 ] || { xa+=(--classify-ref "$OUT/classify-ref" --classify-ref-k "$OUT/classify-ref-k")
       [ "$PREVDIR" = "$REF" ] || xa+=(--classify-prev "$OUT/classify-prev" --classify-prev-k "$OUT/classify-prev-k"); }
     check "$STEP" "$OUT" ${xa[@]+"${xa[@]}"} || crc=$? ;;
  *) check "$STEP" "$OUT" || crc=$? ;;
esac
[ "$crc" != 20 ] || rerun35c "check-step found the outputs incomplete"
[ "$crc" = 0 ] || [ "$crc" = 10 ] || { note "check-step rc $crc: it could not compare"; finish 4; }
if [ "$BUILD35C" = 1 ]; then # 35c (PR-W2-16): "a failing build is kept, rerun once ..., recorded and brought to the owner"
  echo "BUILD-35C the first build failed, the second build in the same tree passed; check-step rc $crc; brought to the owner before judgement (35c)" >> "$OUT/check-step.txt"
  finish 6
fi

# ---- reading (o)'s warning stop, from commit 1 (answer 92a; spec 1.2 item 4) ------------------------------------------
# Outside the reference, a build warning the reference's same step does not have stops the step (rc 10), before step c's
# timing rule: check-step-v13.py warnings writes warnings-check.txt and, on a stop, its WARNSTOP lines and a last SUMMARY
# with rc=10 into check-step.txt and check-step.rc.
if [ "$REFMODE" = 0 ]; then
  wrc=0; pyclean python3 -I "$HERE/check-step-v13.py" warnings --step "$STEP" --dir "$OUT" --ref "$REF/$STEP" >> "$ST" 2>&1 || wrc=$?
  case "$wrc" in
    0) ;;
    10) note "a build warning the reference does not have (reading (o), answer 92a): a stop (warnings-check.txt)"; finish 10 ;;
    *) note "the build warnings could not be compared with the reference's (rc $wrc)"; finish 4 ;;
  esac
fi

# ---- the reference (RB-4): a test that does not pass at the reference is not taken silently (spec 3; 88a, 35c) ------
if [ "$REFMODE" = 1 ]; then
  if [ "$crc" = 10 ] && { [ "$kind" = b ] || [ "$kind" = c ]; }; then
    mkdir -p "$C35"
    skip=1; [ "$kind" = b ] && skip=2
    rerun_tests "$OUT/check-stops.tsv" "$skip"
    [ "$kind" != c ] || pyclean python3 -I "$HERE/check-step-v13.py" timing --dir "$C35" --project "$TIMING_PROJECT" --fqn "$TIMING_FQN" || true
    c2=0; check "$STEP-35c" "$C35" --rerun-keys-only --overlay-base "$OUT" --expect-keys "$OUT/check-stops.tsv" || c2=$?
    echo "REFERENCE-35C $STEP: a test does not pass at the reference; rerun once on the same binaries into $C35 (rerun check rc $c2); RB-4 stops to the owner (conditional NEXT_Q, reference step $STEP)" >> "$OUT/check-step.txt"
    seal35; finish 10
  fi
  finish "$crc"
fi
if [ "$kind" != c ] || [ "$crc" = 0 ]; then finish "$crc"; fi

# ---- step c's timing rule (spec 2.5; answer 90a; 35c) ----------------------------------------------------------------
TKEY="c|$TIMING_PROJECT|$TIMING_FQN"
cls=$(pyclean python3 -I "$HERE/check-step-v13.py" stepc-class --stops "$OUT/check-stops.tsv" --timing-key "$TKEY")
mkdir -p "$C35"
note "step c: $cls"
rerun_tests "$OUT/check-stops.tsv" 1
pyclean python3 -I "$HERE/check-step-v13.py" timing --dir "$C35" --project "$TIMING_PROJECT" --fqn "$TIMING_FQN" || true
# the rerun's rows overlaid on the first taking's: c-35c/rows.tsv is the whole population with the rerun's answers
# (what the label map's c -> c-35c hands the next commit), c-35c/rerun-rows.tsv the rerun alone; every stopped key
# must be answered by the rerun, else rc 20 (a run failure of the rerun)
c2=0; check c-35c "$C35" --rerun-keys-only --overlay-base "$OUT" --expect-keys "$OUT/check-stops.tsv" || c2=$?
first=$(sed -n 's/^times wide=.* wideMs=\([0-9]*\) baselineMs=\([0-9]*\) .* ratio=\([0-9.]*\)$/\3 (\1\/\2)/p' "$OUT/timing.txt" | head -1)
second=$(sed -n 's/^timing .* outcome=\([A-Za-z]*\) duration=\(.*\)$/\1 \2/p' "$C35/timing.txt" | head -1)
dur=${second#* }
act=$(stepc_decide "$cls" "$c2" "$CID")
case "$act" in
  continue-90a)
    grep -q "^timing .* outcome=Passed " "$C35/timing.txt" || { act=stop-rerun-incomplete; }
    ;;
esac
case "$act" in
  continue-90a)
    line="STEPC fail-then-pass first=${first:-?} rerun=passed ($dur)"
    echo "$line" >> "$OUT/check-step.txt"; echo "fail-then-pass-90a c -> c-35c" > "$OUT/STEPC.txt"
    echo "$line (answer 90a, commit $CID; label map c -> c-35c)" > "$C35/STEPC.txt"; seal35
    note "$line: the stage continues (90a)"; finish 0 ;;
  stop-outside-90a)
    # a stop here (rc 10); for an id in lib-v13.sh STEPC_OWNER_IDS the owner's record filed in the commit folder lets
    # commit-candidate take c -> c-35c (v13 fix 11, answer 136a); this line is what lib-v13.sh stepc_owner reads
    line="STEPC fail-then-pass first=${first:-?} rerun=passed ($dur) outside 90a's scope (commit $CID): the 35c/73a stop" ;;
  stop-both-failed)
    line="STEPC both-failed first=${first:-?} rerun=$(sed -n 's/^times wide=.* wideMs=\([0-9]*\) baselineMs=\([0-9]*\) .* ratio=\([0-9.]*\)$/\3 (\1\/\2)/p' "$C35/timing.txt" | head -1) ($dur): a stop to the owner at NEXT_Q" ;;
  stop-rerun-incomplete)
    line="STEPC rerun-incomplete: the 35c rerun gave no passing answer for every stopped test (rerun check rc=$c2); a run failure, a stop to the owner"
    echo "$line" >> "$OUT/check-step.txt"; echo "$line" > "$C35/STEPC.txt"; echo "stop" > "$OUT/STEPC.txt"; seal35
    note "$line"; finish 6 ;;
  *)
    line="STEPC other-failure: rerun once on the same binaries (35c), rerun check rc=$c2; a stop to the owner" ;;
esac
echo "$line" >> "$OUT/check-step.txt"; echo "$line" > "$C35/STEPC.txt"; echo "stop" > "$OUT/STEPC.txt"; seal35
note "$line"; finish 10
