#!/usr/bin/env bash
# run.sh <part> <base|after|control> <output folder>: one local run of bundle sjl-15-001's rule (../../judged-runs.md).
#
#   REPOSITORY  a clone that holds both commits and this bundle (default: the one this script is in)
#   TEST262     a checkout of test262 at ccaac100ff49d81e9ff47a75ff4c60e0bd3f262e (parts C and H)
#   AFTER       the after commit, in full, as judged-runs.md names it (default: the first one, eaf3b12e)
#   WORK        a scratch folder outside every working tree; the archive of the commit is made and deleted in it
#
# The commit is taken by `git archive`, built in Release, and run with TZ=UTC and no LANG, LC_* or BROILER_* variable. The output folder must not
# exist. It judges nothing: ../../judged-runs.md says what reads the files.
set -euo pipefail
part=$1; side=$2; out=$(realpath -m "$3")
here=$(cd "$(dirname "$0")" && pwd)
REPOSITORY=$(cd "${REPOSITORY:-$here/../../../../..}" && pwd)
bundle=docs/evidence/sjl-15-001
base=18345e2b1dfc08a4d6ed91c8bd1c130a15fc783d
after=${AFTER:-eaf3b12e60d3f448b0d7e8e9d8a41a59abf26ee2}
case $side in base) commit=$base ;; after|control) commit=$after ;; *) echo "base, after or control" >&2; exit 2 ;; esac
case $part-$side in C-base|C-after|D-base|D-after|E-base|E-after|E-control|H-after|H-control|I-after|I-control|TRY-*) ;; *) echo "part $part has no $side run" >&2; exit 2 ;; esac
[ ! -e "$out" ] || { echo "$out exists: keep it and name another" >&2; exit 2; }
mkdir -p "$out"
tree=$(mktemp -d "${WORK:?a scratch folder}/judged-XXXXXX")
trap 'rm -rf "$tree"' EXIT

clean=(env -i "PATH=$PATH" "HOME=$HOME" "DOTNET_ROOT=${DOTNET_ROOT:-}" TZ=UTC DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1)
step() { # step <label> <command...>: runs it, keeps its output, its time and its exit code
  local label=$1 code=0 started; shift; started=$(date -u +%FT%TZ)
  printf '%s\t%s\n' "$label" "$*" >> "$out/commands.tsv"
  "$@" > "$out/$label.log" 2>&1 || code=$?
  printf '%s\texit %s\t%s\t%s\n' "$label" "$code" "$started" "$(date -u +%FT%TZ)" >> "$out/steps.tsv"
  return $code
}
build() { step "build-$(basename "$1" .csproj)" dotnet build "$1" -c Release -nologo; }

git -C "$REPOSITORY" archive "$commit" | tar -x -C "$tree"
{
  echo "part $part, $side: commit $commit, tree $(git -C "$REPOSITORY" rev-parse "$commit^{tree}")"
  echo "bundle at $(git -C "$REPOSITORY" rev-parse HEAD), changed files: $(git -C "$REPOSITORY" status --porcelain -- "$bundle" | wc -l)"
  echo "sdk $(dotnet --version); $(uname -srm); $(nproc) processors; $(. /etc/os-release; echo "$PRETTY_NAME")"
  if [ -n "${TEST262:-}" ]; then echo "test262: $(git -C "$TEST262" rev-parse HEAD)"; fi
} > "$out/run.txt"
cd "$tree"

suites() { grep -v '^#' "$REPOSITORY/$bundle/inputs/closure-suites.txt" | grep .; }
tests() { # tests <project> <filter>
  build "Broiler.JS/$1/$1.csproj"
  step "test-$1" "${clean[@]}" dotnet test "Broiler.JS/$1/$1.csproj" -c Release --no-build --nologo --filter "$2" --logger "trx;LogFileName=$out/$1.trx" || true
}

case $part in
  C)
    tool=docs/evidence/sjl-12-001/tools/parse-corpus
    build $tool/parse-corpus.csproj
    dll=$(ls $tool/bin/Release/net*/parse-corpus.dll)
    step parse-corpus-c "${clean[@]}" dotnet "$dll" --manifest conformance/parse/corpus.manifest --test262 "$TEST262" --out "$out/parse-corpus-c.tsv.gz"
    step parse-corpus-d1 "${clean[@]}" dotnet "$dll" --dump --order manifest --manifest conformance/parse/corpus.manifest --test262 "$TEST262" --out "$out/parse-corpus-d1.tsv.gz"
    if [ "$side" = base ]; then
      step control python3 -I scripts/compliance/compare_parse_corpus.py control --base "$out/parse-corpus-c.tsv.gz" --out "$out/control.tsv.gz" --output "$out/control.json"
    fi ;;
  D)
    for project in $(suites | cut -f1 | cut -d/ -f1 | sort -u); do
      filter=$(suites | awk -F'\t' -v p="$project/" 'index($1, p) == 1 { printf "%sFullyQualifiedName~%s.", sep, $2; sep = "|" }')
      tests "$project" "$filter"
    done
    if [ "$side" = after ]; then
      suites | while IFS=$'\t' read -r file _; do git -C "$REPOSITORY" diff "$base" "$after" -- "Broiler.JS/$file"; done > "$out/revised-tests.diff"
    fi
    mkdir -p $bundle/tools && cp -r "$REPOSITORY/$bundle/tools/part-d" $bundle/tools/
    build $bundle/tools/part-d/part-d.csproj
    step part-d "${clean[@]}" dotnet $bundle/tools/part-d/bin/Release/net10.0/part-d.dll || true ;;
  E)
    if [ "$side" = control ]; then step control-edit patch -p1 --fuzz=0 -i "$REPOSITORY/$bundle/controls-edits/part-e.patch"; fi
    project=Broiler.JS/Broiler.JavaScript.Vectors.Tests/Broiler.JavaScript.Vectors.Tests.csproj
    build $project
    step vectors "${clean[@]}" BROILER_VECTORS_WORKERS=4 "BROILER_VECTORS_REPORT=$out/vectors.tsv" dotnet test $project -c Release --no-build --nologo --filter "Category=EngineCorpus" --logger "console;verbosity=normal" || true
    gzip -n "$out/vectors.tsv" ;;
  H)
    if [ "$side" = control ]; then step control-edit patch -p1 --fuzz=0 -i "$REPOSITORY/$bundle/controls-edits/part-h.patch"; fi
    tool=docs/evidence/sjl-14-001/tools/fuzz
    build $tool/fuzz.csproj
    dll=$(ls $tool/bin/Release/net*/sjl-14-fuzz.dll)
    step fuzz-first "${clean[@]}" dotnet "$dll" --seeds docs/evidence/sjl-14-001/inputs/fuzz-seeds.txt --test262 "$TEST262" --out "$out/first"
    step fuzz-semantics "${clean[@]}" dotnet "$dll" --seeds $bundle/inputs/semantics-seeds.txt --test262 "$TEST262" --out "$out/semantics" ;;
  I)
    if [ "$side" = control ]; then
      step search python3 -I "$REPOSITORY/$bundle/tools/part-i/search.py" --control --tree "$tree" --commit "$commit" --out "$out/control.txt" || true
    else
      step search python3 -I "$REPOSITORY/$bundle/tools/part-i/search.py" --tree "$tree" --commit "$commit" --out "$out/search.txt" || true
    fi ;;
  TRY) # not a part: one test class outside part D's population, to try the test step
    tests Broiler.JavaScript.Modules.Tests "FullyQualifiedName~Broiler.JavaScript.Modules.Tests.JsonModuleTests." ;;
esac
cd "$out" && find . -type f ! -name hashes.txt -print0 | sort -z | xargs -0 sha256sum > hashes.txt
echo "part $part $side: done"; cat steps.tsv
