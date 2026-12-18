#!/usr/bin/env bash
# run-step-v13.sh <label> <step> <commit40> <out>: one gated step of one commit (spec 1.2-1.5, 2.3-2.7, 3, 5.1), run by
# wrap-v13.sh inside run-v13.sh's lock. Steps: a, b, c, d, e-eval-neg, e-annexb-neg, e-class-neg, dev.
# Environment interface (spec 1.3): B1_LIST_SHA256 (required), A3_PREV, A3_PREV_LABEL, A3_A_LABEL, A3_ALLOW, B1_LABEL,
# B1_DEV_SNIPPETS, B1_PROBES, B1_COMMIT_ID (the brief's commit name, for answer 90a's scope).
# Exit codes: 0 clean; 10 check-step STOP (incl. step c's stops); 2 usage; 3 archive refused (tree folder exists or the
# archive failed); 5 build failed twice; 6 run failure after its one 35c rerun (a stop to the owner); 87/88/90/91 as
# spec 4.7 (87 comes from wrap-v13.sh's watchdog).
set -euo pipefail
HERE=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd -P)
# shellcheck source=lib-v13.sh
. "$HERE/lib-v13.sh"

[ $# -eq 4 ] || die "usage: run-step-v13.sh <label> <step> <commit40> <out>"
LABEL=$1; STEP=$2; COMMIT=$3; OUT=$4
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
REFMODE=0
if [ "$STEP" = dev ]; then PREVDIR=-   # a development check compares nothing here (devcheck/devcmp read it)
elif [ -z "${A3_PREV:-}" ]; then
  [ "$COMMIT" = "$REF_BASE" ] || stopx 2 "A3_PREV unset outside the reference run (the commit is not $REF_BASE)"
  REFMODE=1; PREVDIR=-
elif [ "$A3_PREV" = ref ]; then PREVDIR=$REF
else
  case "$A3_PREV" in /*) PREVDIR=$A3_PREV ;; *) PREVDIR=$S/$A3_PREV ;; esac
  case "$PREVDIR" in "$S"/*) ;; *) stopx 2 "A3_PREV $A3_PREV resolves outside $S" ;; esac
  [ -d "$PREVDIR" ] || stopx 2 "A3_PREV folder $PREVDIR missing"
fi
[ -z "${A3_ALLOW:-}" ] || { [[ "$A3_ALLOW" == /* ]] && [ -f "$A3_ALLOW" ]; } || stopx 2 "A3_ALLOW must be an absolute path to a file"
TREE=$BUILD/$LABEL
[ "$STEP" != dev ] || { [[ "${B1_LABEL:-}" =~ ^c[0-9a-z]+-dev[1-9]$ ]] && [ "$LABEL" = "dev-$B1_LABEL" ]; } || stopx 2 "a development check needs B1_LABEL=c<id>-dev<k> and the label dev-<B1_LABEL>"
{
  echo "label=$LABEL step=$STEP commit=$COMMIT out=$OUT tree=$TREE reference-mode=$REFMODE"
  for v in B1_LIST_SHA256 A3_PREV A3_PREV_LABEL A3_A_LABEL A3_ALLOW B1_LABEL B1_DEV_SNIPPETS B1_PROBES B1_COMMIT_ID; do echo "$v=${!v:-unset}"; done
  [ -n "${A3_ALLOW:-}" ] && echo "A3_ALLOW sha256 $(sha "$A3_ALLOW")"
  echo "PREV_RULE=$PREV_RULE E_MESSAGE_RULE=$E_MESSAGE_RULE CONSUMPTION_MIB=$CONSUMPTION_MIB STEPC_90A_COMMITS=$STEPC_90A_COMMITS"
} > "$OUT/env.txt"
note "start $LABEL $STEP $COMMIT"

# the previous commit's folder for this step (labels from its label map, spec 2.2)
step_prev_dir() { # step_prev_dir <step>: prints the folder, or - in reference mode
  local s=$1 lab
  [ "$REFMODE" = 0 ] || { echo -; return; }
  if [ "$PREVDIR" = "$REF" ]; then echo "$REF/$s"; return; fi
  if [ "$s" = c ] && [ -n "${A3_PREV_LABEL:-}" ]; then lab=$A3_PREV_LABEL
  elif [ -f "$PREVDIR/label-map.txt" ]; then lab=$(awk -F'\t' -v s="$s" '$1==s{print $2}' "$PREVDIR/label-map.txt")
  else lab=$s; fi
  echo "$PREVDIR/${lab:-$s}"
}

# ---- 1.2 item 5: the freeze re-read (before anything is written under BUILD) ----------------------------------------
freeze_check() {
  local e p b got rc=0
  for e in "${FROZEN[@]}"; do
    p=${e%%:*}; b=${e##*:}
    got=$(git -C "$REPO" rev-parse -q --verify "$COMMIT:$p" 2>/dev/null || echo absent)
    if [ "$got" = "$b" ]; then echo "frozen OK $p $b"
    elif [ "$got" = absent ] && [ "$COMMIT" = "$REF_BASE" ] && [ "$p" = "$FROZEN_ABSENT_AT_REF" ]; then echo "frozen absent-at-reference $p (filed after $REF_BASE)"
    else echo "frozen FAIL $p want $b found $got"; rc=1; fi
  done
  if git -C "$REPO" diff --quiet "$FREEZE_BASE" "$COMMIT" -- "$FREEZE_PATHSPEC"; then echo "frontend freeze OK (git diff --quiet $FREEZE_BASE $COMMIT -- $FREEZE_PATHSPEC)"
  else echo "frontend freeze FAIL"; rc=1; fi
  return $rc
}
freeze_check > "$OUT/freeze.txt" 2>&1 || stopx 91 "frozen blob or Frontend freeze changed (freeze.txt)"

# ---- 1.2 item 2: disk projection and the archive (spec 4.6, 4.8) ----------------------------------------------------
AS=$(archsize_line "$REPO" "$COMMIT"); AMIB=${AS%% *}
FB=$(free_mib "$HOME_FS")
PLOW=$((FB - AMIB - CONSUMPTION_MIB - KEEP_MARGIN))
echo "free-before=$FB archive=$AMIB projected-low=$PLOW" > "$L/disk-plan.txt"
note "archsize $AS; free $FB; projected low $PLOW"
[ "$PLOW" -ge "$FLOOR_LOW" ] || stopx 88 "projected low $PLOW under $FLOOR_LOW"
[ "$FB" -ge $((FLOOR_ARCHIVE + AMIB)) ] || stopx 88 "free $FB under $FLOOR_ARCHIVE + $AMIB before the archive"
[ ! -e "$TREE" ] || stopx 3 "$TREE exists"
mkdir -p "$TREE"
machine_record "$LABEL before" > "$L/machine-before.txt" 2>&1 || true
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

# ---- 1.2 item 3: the suite (a, b, e) --------------------------------------------------------------------------------
SUITE_ROOT=""
case "$STEP" in a|b|e-*)
  fs=$(free_mib "$SHM_FS")
  [ "$fs" -ge "$SHM_SUITE_NEED_MIB" ] || stopx 90 "/dev/shm free $fs under $SHM_SUITE_NEED_MIB before extraction"
  [ ! -e "$SUITE" ] || stopx 3 "$SUITE exists"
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
  note "self-test: stopped after the common head"; machine_record "$LABEL after" > "$L/machine-after.txt" 2>&1 || true; exit 0
fi

# ---- dotnet, the clean environment, the build (1.2 item 4) ----------------------------------------------------------
export PATH=$DOTNET_ROOT_DIR:$PATH DOTNET_ROOT=$DOTNET_ROOT_DIR DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1 \
  MSBUILDDISABLENODEREUSE=1 DOTNET_CLI_USE_MSBUILD_SERVER=0 UseSharedCompilation=false
export TMPDIR=$BUILD/.tmp-$LABEL; mkdir -p "$TMPDIR"
clean() { # TZ=UTC, LANG, LANGUAGE, every LC_* and BROILER_* unset (run_probes.sh's clean(); the tool's refusal)
  local u=() v
  for v in $(compgen -e); do case $v in LANG|LANGUAGE|LC_*|BROILER_*) u+=(-u "$v") ;; esac; done
  env ${u[@]+"${u[@]}"} TZ=UTC "$@"
}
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
      TOOL) (cd "$TREE" && dotnet build -c Release -nologo --disable-build-servers --artifacts-path "$TREE/.art" docs/evidence/sjl-12-001/tools/parse-corpus/parse-corpus.csproj) >> "$1" 2>&1 || rc=1 ;;
      AID) (cd "$TREE" && dotnet build -c Release -nologo --disable-build-servers --artifacts-path "$TREE/.art" "$TREE/.partc/codes-aid/codes-aid.csproj") >> "$1" 2>&1 || rc=1 ;;
      *) (cd "$TREE" && dotnet build "$p" -c Release -nologo --disable-build-servers) >> "$1" 2>&1 || rc=1 ;;
    esac
  done
  return $rc
}
# part C's pinned tools: classify_c.py and codes-aid/ from PARTC_COMMIT (filed there; not the commit's own copy)
if [ "$STEP" = b ]; then
  mkdir -p "$TREE/.partc"
  git -C "$REPO" show "$PARTC_COMMIT:docs/evidence/sjl-15-001/tools/part-c/classify_c.py" > "$TREE/.partc/classify_c.py"
  [ "$(sha "$TREE/.partc/classify_c.py")" = "$CLASSIFY_SHA256" ] || stopx 91 "classify_c.py at $PARTC_COMMIT is not $CLASSIFY_SHA256"
  git -C "$REPO" archive --format=tar "$PARTC_COMMIT" docs/evidence/sjl-15-001/tools/part-c/codes-aid | tar -xf - -C "$TREE/.partc" --strip-components=5
  git -C "$REPO" show "$PARTC_COMMIT:$REV_PASS_ABSENT_PATH" > "$TREE/.partc/rev-pass-absent.md"
  [ "$(sha "$TREE/.partc/rev-pass-absent.md")" = "$REV_PASS_ABSENT_SHA256" ] || stopx 91 "41c's dated file is not $REV_PASS_ABSENT_SHA256"
fi
note "build"
if ! build_once "$L/build.out.txt"; then
  note "build failed: answer 35c, built once more in the same tree"
  if ! build_once "$L/build-rerun.out.txt"; then stopx 5 "the build failed twice (35c)"; fi
  BLOG=$L/build-rerun.out.txt
else BLOG=$L/build.out.txt; fi
grep -E 'warning [A-Z]+[0-9]+' "$BLOG" | sed "s|$TREE/||g; s/^ *//" | LC_ALL=C sort -u > "$OUT/build-warnings.txt" || true
gzip -9n -c "$BLOG" > "$OUT/build.log.gz"

# ---- the steps' own runs ---------------------------------------------------------------------------------------------
# Each run_<step> <out folder> returns 0 for an answer (the tool's by-design exit), 1 for a run failure.
TOOL=$TREE/.art/bin/parse-corpus/release/parse-corpus.dll
AIDDLL=$TREE/.art/bin/codes-aid/release/codes-aid.dll
test_proj() { # test_proj <out> <project dir> [filter]: trx into <out>/trx/<project>.trx; rc 0/1 is an answer
  local o=$1 p=$2 f=${3:-} n rc=0
  n=$(basename "$p"); mkdir -p "$o/trx"
  if [ -n "$f" ]; then (cd "$TREE" && dotnet test "$p" -c Release --no-build --nologo --filter "$f" --results-directory "$o/trx" --logger "trx;LogFileName=$n.trx") > "$o/test-$n.out.txt" 2>&1 || rc=$?
  else (cd "$TREE" && dotnet test "$p" -c Release --no-build --nologo --results-directory "$o/trx" --logger "trx;LogFileName=$n.trx") > "$o/test-$n.out.txt" 2>&1 || rc=$?; fi
  echo "$n rc=$rc" >> "$o/tests.rc"
  [ -f "$o/trx/$n.trx" ] && { [ "$rc" = 0 ] || [ "$rc" = 1 ]; }
}
run_a() {
  local o=$1
  (cd "$TREE" && clean dotnet "$TOOL" --manifest "$MANIFEST_PATH" --test262 "$SUITE_ROOT" --out "$o/parse-corpus-c.tsv.gz") > "$o/a.tool.txt" 2>&1 || return 1
  if [ "$REFMODE" = 0 ]; then # PR-155-25's cross-check, written beside, deciding nothing
    (cd "$TREE" && python3 -I scripts/compliance/compare_parse_corpus.py acceptance --base "$REF/a/parse-corpus-c.tsv.gz" --after "$o/parse-corpus-c.tsv.gz" \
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
run_b() {
  local o=$1 A pa pb pc ids grp
  (cd "$TREE" && clean dotnet "$TOOL" --dump --order manifest --manifest "$MANIFEST_PATH" --test262 "$SUITE_ROOT" --out "$o/parse-corpus-d1.tsv.gz") > "$o/b.dump.txt" 2>&1 || return 1
  # the closure-sensitive classes (closure-suites.txt, blob-checked by the freeze) and PR-155-15's class, by project
  grp=$(awk -F'\t' '!/^#/ && NF>=2 {split($1,a,"/"); print a[1] "\t" $2}' "$TREE/docs/evidence/sjl-15-001/inputs/closure-suites.txt"
        printf 'Broiler.JavaScript.Integration.Tests\tBroiler.JavaScript.Integration.Tests.DirectEvalStrictnessAndHeritageTests\n')
  for pc in $(echo "$grp" | cut -f1 | LC_ALL=C sort -u); do
    f=$(echo "$grp" | awk -F'\t' -v p="$pc" '$1==p{printf "%sFullyQualifiedName~%s.", (n++?"|":""), $2}')
    test_proj "$o" "Broiler.JS/$pc" "$f" || return 1
  done
  [ "$REFMODE" = 0 ] || return 0
  A=$(dirname "$o")/a
  [ -f "$A/parse-corpus-c.tsv.gz" ] && (cd "$A" && sha256sum -c --quiet hashes.txt) || { echo "this commit's step a ($A) is missing or not at its hashes"; return 1; }
  ids=$o/codes-ids.tsv
  python3 -I - "$A/parse-corpus-c.tsv.gz" > "$ids" <<'PY' || return 1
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
PY
  (cd "$TREE" && clean dotnet "$AIDDLL" "$TREE" "$MANIFEST_PATH" "$SUITE_ROOT" "$ids" "$o/codes-K.tsv" "$o/codes-P.tsv") > "$o/codes-aid.txt" 2>&1 || return 1
  records_root "$REF_BASE" "$TREE/.records-ref" || return 1
  (cd "$TREE" && python3 -I "$TREE/.partc/classify_c.py" "$TREE/.records-ref" "$MANIFEST_PATH" "$REF/a/parse-corpus-c.tsv.gz" "$A/parse-corpus-c.tsv.gz" \
     "$REF/b/parse-corpus-d1.tsv.gz" "$o/parse-corpus-d1.tsv.gz" "$o/classify-ref" --codes "$o/codes-$CODES_ENTRY.tsv" \
     --rev-pass-absent "$TREE/.partc/rev-pass-absent.md" "$REV_PASS_ABSENT_SHA256") > "$o/classify-ref.txt" 2>&1 || return 1
  if [ "$PREVDIR" != "$REF" ]; then
    pa=$(step_prev_dir a); pb=$(step_prev_dir b)
    [ -n "${A3_A_LABEL:-}" ] && pa=$PREVDIR/$A3_A_LABEL
    pcm=$(sed -n 's/^commit //p' "$pa/archive.txt")
    is_hex40 "$pcm" || { echo "no commit in $pa/archive.txt"; return 1; }
    records_root "$pcm" "$TREE/.records-prev" || return 1
    (cd "$TREE" && python3 -I "$TREE/.partc/classify_c.py" "$TREE/.records-prev" "$MANIFEST_PATH" "$pa/parse-corpus-c.tsv.gz" "$A/parse-corpus-c.tsv.gz" \
       "$pb/parse-corpus-d1.tsv.gz" "$o/parse-corpus-d1.tsv.gz" "$o/classify-prev" --codes "$o/codes-$CODES_ENTRY.tsv" \
       --rev-pass-absent "$TREE/.partc/rev-pass-absent.md" "$REV_PASS_ABSENT_SHA256") > "$o/classify-prev.txt" 2>&1 || return 1
  fi
}
run_c() {
  local o=$1 p
  for p in Broiler.JS/Broiler.JavaScript.Compiler.Tests Broiler.JS/Broiler.JavaScript.Parser.Tests Broiler.JS/Broiler.JavaScript.Integration.Tests; do
    test_proj "$o" "$p" || return 1
  done
  python3 -I "$HERE/check-step-v13.py" timing --dir "$o" --project "$TIMING_PROJECT" --fqn "$TIMING_FQN"
}
run_b1_probes() { # run_b1_probes <out folder>: B1_PROBES through run_probes.sh with PROGRAM= (89a's new probes)
  local o=$1 st=$TREE/.b1probes
  mkdir -p "$st"
  cp "$TREE/docs/evidence/sjl-15-001/probes/run_probes.sh" "$TREE/docs/evidence/sjl-15-001/probes/prelude.js" "$TREE/docs/evidence/sjl-15-001/probes/epilogue.js" "$st/" || return 1
  cp "$B1_PROBES/probes-b1.js" "$st/probes-b1.js" || return 1
  { printf 'id\texpected\n'; awk -F'\t' '!/^#/ && $1!="id" && NF>=2 {print $1 "\t" $2}' "$B1_PROBES/expected.tsv"; } > "$st/probes.tsv"
  PROGRAM=probes-b1.js PROBE_SECONDS=$PROBE_SECONDS bash "$st/run_probes.sh" js "$DLL" "$o/probes-b1" > "$o/probes-b1.run.txt" 2>&1 || return 1
  python3 -I - "$o/probes-b1/answers.tsv" "$B1_PROBES/expected.tsv" "$st" > "$o/probes-b1.txt" <<'PY'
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
PY
}
b1_probes_check() { # 89a: the manifest checked, and listed in the cont list before RB-4's first HELD line (else 91)
  [ -n "${B1_PROBES:-}" ] && [ -f "$B1_PROBES/MANIFEST.sha256" ] || stopx 91 "B1_PROBES with its MANIFEST.sha256 is required at step $STEP (89a)"
  (cd "$B1_PROBES" && sha256sum -c --quiet MANIFEST.sha256) || stopx 91 "B1_PROBES manifest check failed"
  local rec bt first
  rec=$(cont_lookup "$B1_PROBES/MANIFEST.sha256" || true); bt=${rec#* }
  [ -n "$rec" ] && [ "${rec%% *}" = "$(sha "$B1_PROBES/MANIFEST.sha256")" ] || stopx 91 "B1_PROBES manifest not in the cont list at its sum"
  first=$(grep -m1 -E '^[0-9TZ:-]+ lock ref-[^ ]+ HELD$' "$LOGS/gate.log" | cut -d' ' -f1 || true)
  [ -n "$first" ] || stopx 91 "no RB-4 'lock ref-* HELD' line in $LOGS/gate.log"
  [[ "$bt" < "$first" ]] || stopx 91 "B1_PROBES manifest listed at $bt, not before RB-4's first HELD $first"
  echo "B1_PROBES $B1_PROBES manifest $(sha "$B1_PROBES/MANIFEST.sha256") listed $bt, before $first" >> "$OUT/env.txt"
}
run_d() {
  local o=$1 u=() v rc=0
  for v in $(compgen -e); do case $v in LANG|LANGUAGE|LC_*|BROILER_*) u+=(-u "$v") ;; esac; done
  mkdir -p "$o/trx"
  (cd "$TREE" && env ${u[@]+"${u[@]}"} TZ=UTC BROILER_VECTORS_REPORT="$o/engine-vectors.tsv" dotnet test Broiler.JS/Broiler.JavaScript.Vectors.Tests -c Release --no-build --nologo \
     --filter Category=EngineCorpus --results-directory "$o/trx" --logger "trx;LogFileName=vectors.trx") > "$o/vectors.out.txt" 2>&1 || rc=$?
  echo "vectors rc=$rc (the report decides; a missing or incomplete report is a run failure)" >> "$o/tests.rc"
  mv "$o/trx" "$o/vectors-trx" || return 1
  [ -f "$o/engine-vectors.tsv" ] || return 1
  PROBE_SECONDS=$PROBE_SECONDS bash "$TREE/docs/evidence/sjl-15-001/probes/run_probes.sh" js "$DLL" "$o/probes-bundle" > "$o/probes-bundle.run.txt" 2>&1 || return 1
  run_b1_probes "$o" || return 1
}
run_e() {
  local o=$1 sub rc=0
  case "$STEP" in e-eval-neg*) sub=$E_SUBSET_eval ;; e-annexb-neg*) sub=$E_SUBSET_annexb ;; e-class-neg*) sub=$E_SUBSET_class ;; esac
  (cd "$TREE" && clean python3 -I scripts/compliance/run_test262.py --all-script-host-verifiable --subset "$sub" --include-negative \
     --suite-ref "$TEST262_REF" --suite-root "$SUITE_ROOT" --broiler-dll "$DLL" --minifier terser --terser-module "$TERSER_DIR/node_modules/terser" \
     --output "$o/test262.json" --no-summary-stdout) > "$o/run_test262.out.txt" 2>&1 || rc=$?
  echo "run_test262 rc=$rc (0 all passed, 1 failures among the verdicts; anything else a runner failure)" > "$o/run_test262.rc"
  [ "$rc" = 0 ] || [ "$rc" = 1 ]
}
run_dev() {
  local o=$1 f n
  [ -n "${B1_DEV_SNIPPETS:-}" ] && (cd "$B1_DEV_SNIPPETS" && sha256sum -c --quiet MANIFEST.sha256) || stopx 91 "B1_DEV_SNIPPETS with a checking MANIFEST.sha256 is required"
  mkdir -p "$o/snippets"
  for f in "$B1_DEV_SNIPPETS"/*.js; do
    n=$(basename "$f" .js); cp "$f" "$TREE/.snip-$n.js"
    (cd "$TREE" && clean timeout "$SNIPPET_SECONDS" dotnet "$DLL" --script-host ".snip-$n.js" > "$o/snippets/$n.out.txt" 2>&1; echo "# exit=$?" >> "$o/snippets/$n.out.txt") || true
  done
  PROBE_SECONDS=$PROBE_SECONDS bash "$TREE/docs/evidence/sjl-15-001/probes/run_probes.sh" js "$DLL" "$o/probes-bundle" > "$o/probes-bundle.run.txt" 2>&1 || return 1
  if [ -n "${B1_PROBES:-}" ]; then run_b1_probes "$o" || return 1; fi
}
kind=$STEP; case "$STEP" in e-*) kind=e ;; esac
[ "$kind" != d ] || b1_probes_check
if [ "$kind" = e ]; then
  [ -f "$TERSER_DIGEST_FILE" ] && grep -qE '^[0-9a-f]{64}$' "$TERSER_DIGEST_FILE" || stopx 91 "Terser's tree digest is not recorded (N-9)"
  [ "$( cd "$TERSER_DIR" && find . -type f -print0 | LC_ALL=C sort -z | xargs -0 sha256sum | sha256sum | cut -d' ' -f1)" = "$(cat "$TERSER_DIGEST_FILE")" ] || stopx 91 "Terser's tree is not at its digest"
fi

check() { # check <step label> <folder> [extra args]: rows, comparison, check-step.txt; returns check-step's rc
  local s=$1 o=$2; shift 2
  local base=${s%-35c} refd prevd args=()
  refd=$REF/$base; prevd=$(step_prev_dir "$base")
  args=(--step "$s" --dir "$o" --admit "$ADMIT" --allow "${A3_ALLOW:--}" --prev-rule "$PREV_RULE" --e-message-rule "$E_MESSAGE_RULE"
        --norm "<OUT>=$o" --norm "<TREE>=$TREE" --norm "<BUILD>=$BUILD" --norm "<SUITE>=$SUITE")
  if [ "$REFMODE" = 1 ]; then args+=(--reference)
  else args+=(--ref "$refd" --prev "$prevd"); [ "$PREVDIR" != "$REF" ] || args+=(--prev-is-ref); fi
  local rc=0
  python3 -I "$HERE/check-step-v13.py" check "${args[@]}" "$@" >> "$ST" 2>&1 || rc=$?
  return $rc
}
hash_folder() { ( cd "$1" && find . -type f ! -name hashes.txt -print0 | LC_ALL=C sort -z | xargs -0 sha256sum > hashes.txt ); }
finish() { # finish <rc>
  machine_record "$LABEL after" > "$L/machine-after.txt" 2>&1 || true
  note "END rc=$1"; hash_folder "$OUT"; exit "$1"
}
rerun35c() { # rerun35c <reason>: the one 35c rerun on the same binaries into <out>-35c, then a stop (rc 6)
  local o=${OUT}-35c
  note "RUN FAILURE at $STEP: $1; answer 35c, one rerun on the same binaries into $o"
  mkdir -p "$o"
  local r=0
  "run_$kind" "$o" || r=$?
  [ "$r" != 0 ] || check "$STEP-35c" "$o" || true
  echo "35c rerun of $STEP: first taking failed ($1), rerun returned $r; a stop to the owner" > "$o/35c.txt"
  hash_folder "$o"
  echo "RUNFAILURE $STEP: $1; 35c rerun in $o (rerun rc $r); stop to the owner" >> "$OUT/check-step.txt"
  [ -f "$OUT/check-step.rc" ] || echo 20 > "$OUT/check-step.rc"
  finish 6
}

# ---- run, check, the 35c paths ---------------------------------------------------------------------------------------
note "run $STEP"
r=0; "run_$kind" "$OUT" || r=$?
[ "$r" = 0 ] || rerun35c "the run returned $r"
if [ "$STEP" = dev ]; then
  { echo "DEV $B1_LABEL outputs written; read by devcheck-v13.py and devcmp-v13.py"; echo "SUMMARY dev stop=0 note=0 rows=0 rc=0"; } > "$OUT/check-step.txt"
  echo 0 > "$OUT/check-step.rc"; finish 0
fi
crc=0
case "$kind" in
  b) xa=(); [ "$REFMODE" = 1 ] || { xa+=(--classify-ref "$OUT/classify-ref"); [ "$PREVDIR" = "$REF" ] || xa+=(--classify-prev "$OUT/classify-prev"); }
     check "$STEP" "$OUT" ${xa[@]+"${xa[@]}"} || crc=$? ;;
  *) check "$STEP" "$OUT" || crc=$? ;;
esac
[ "$crc" != 20 ] || rerun35c "check-step found the outputs incomplete"
[ "$crc" = 0 ] || [ "$crc" = 10 ] || { note "check-step rc $crc"; finish 2; }
if [ "$kind" != c ] || [ "$crc" = 0 ] || [ "$REFMODE" = 1 ]; then finish "$crc"; fi

# ---- step c's timing rule (spec 2.5; answer 90a; 35c) ----------------------------------------------------------------
TKEY="c|$TIMING_PROJECT|$TIMING_FQN"
cls=$(python3 -I "$HERE/check-step-v13.py" stepc-class --stops "$OUT/check-stops.tsv" --timing-key "$TKEY")
C35=$(dirname "$OUT")/c-35c
[ ! -e "$C35" ] || { note "$C35 exists"; finish 2; }
mkdir -p "$C35"
if [ "$cls" = timing-only ]; then filter="FullyQualifiedName=$TIMING_FQN"; projs=(Broiler.JS/$TIMING_PROJECT)
else
  # every failing test, by its fully qualified name (arguments cut), in its own project
  mapfile -t fails < <(cut -f1 "$OUT/check-stops.tsv" | sort -u)
  projs=(); filter=""
  for k in "${fails[@]}"; do
    p=$(echo "$k" | cut -d'|' -f2); t=$(echo "$k" | cut -d'|' -f3-); t=${t%%(*}
    case " ${projs[*]:-} " in *" Broiler.JS/$p "*) ;; *) projs+=("Broiler.JS/$p") ;; esac
    filter="$filter${filter:+|}FullyQualifiedName=$t"
  done
fi
note "step c: $cls; rerun on the same binaries into $C35 ($filter)"
for p in "${projs[@]}"; do test_proj "$C35" "$p" "$filter" || note "35c rerun: $p gave no complete trx"; done
python3 -I "$HERE/check-step-v13.py" timing --dir "$C35" --project "$TIMING_PROJECT" --fqn "$TIMING_FQN" || true
c2=0; check c-35c "$C35" --rerun-keys-only || c2=$?
first=$(sed -n 's/^times wide=.* wideMs=\([0-9]*\) baselineMs=\([0-9]*\) .* ratio=\([0-9.]*\)$/\3 (\1\/\2)/p' "$OUT/timing.txt" | head -1)
second=$(sed -n 's/^timing .* outcome=\([A-Za-z]*\) duration=\(.*\)$/\1 \2/p' "$C35/timing.txt" | head -1)
dur=${second#* }
act=$(stepc_decide "$cls" "$c2" "${B1_COMMIT_ID:-}")
case "$act" in
  continue-90a)
    line="STEPC fail-then-pass first=${first:-?} rerun=passed ($dur)"
    echo "$line" >> "$OUT/check-step.txt"; echo "fail-then-pass-90a c -> c-35c" > "$OUT/STEPC.txt"
    echo "$line (answer 90a, commit ${B1_COMMIT_ID}; label map c -> c-35c)" > "$C35/STEPC.txt"; hash_folder "$C35"
    note "$line: the stage continues (90a)"; finish 0 ;;
  stop-outside-90a)
    line="STEPC fail-then-pass first=${first:-?} rerun=passed ($dur) outside 90a's scope (commit ${B1_COMMIT_ID:-unset}): the 35c/73a stop" ;;
  stop-both-failed)
    line="STEPC both-failed first=${first:-?} rerun=$(sed -n 's/^times wide=.* wideMs=\([0-9]*\) baselineMs=\([0-9]*\) .* ratio=\([0-9.]*\)$/\3 (\1\/\2)/p' "$C35/timing.txt" | head -1) ($dur): a stop to the owner at NEXT_Q" ;;
  *)
    line="STEPC other-failure: rerun once on the same binaries (35c), rerun check rc=$c2; a stop to the owner" ;;
esac
echo "$line" >> "$OUT/check-step.txt"; echo "$line" > "$C35/STEPC.txt"; echo "stop" > "$OUT/STEPC.txt"; hash_folder "$C35"
note "$line"; finish 10
