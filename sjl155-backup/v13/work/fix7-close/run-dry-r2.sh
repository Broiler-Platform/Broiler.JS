#!/usr/bin/env bash
# run-dry-r2.sh (v13 fix 7 close, redo of the fixer's run-dry.sh under the close's list): dry readings (records, not checks) of commit 1's recorded first-taking outputs b1/c1/{a,b,c,
# c-35c,d} under the NEW admit file and list, with check-step-v13.py's arguments as run-step-v13.sh's check() gave them
# (the values of each step's env.txt and config-v13.sh). check-step confines --dir to $S/b1, $REF, $REF-verify or
# $V13/selftest (CONFINE-REFUSED for v13/work, tried first), so each reading runs on copies of the step's inputs in
# $V13/selftest/fix7-dry-run/<step>/ and its outputs are moved to $V13/work/fix7-dry/<step>/; the selftest folder is
# removed after. Nothing is written into b1/c1; $REF is read only (load_rows checks each rows.tsv at its hashes.txt).
set -euo pipefail
S=/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155
V=$S/v13; SC=$V/scripts; C1=$S/b1/c1; REF=$S/ref
RUN=$V/selftest/fix7-dry-run-r2; OUTD=$V/work/fix7-dry-r2
[ ! -e "$RUN" ] || { echo "run-dry: $RUN exists" >&2; exit 2; }
BUILD=/home/user/js-sjl155-build; SUITE=/dev/shm/js-sjl155-suite
STEPC=(--stepc-admit "$S/b1/notes/dated/stepc-admit-2026-12-11.tsv" --stepc-admit-key 'c|Broiler.JavaScript.Compiler.Tests|Broiler.JavaScript.Compiler.Tests.PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype' --stepc-admit-commit 1 --stepc-admit-msg "glob:*'super' keyword unexpected here*" --commit-id 1)
B1REF=(--b1ref-list "$S/b1/notes/dated/b1probe-ref-2026-12-12.tsv" --b1ref-order "1 1a 1b 1c 2 3a 3b 3c 3d 3e 3f 3g" --b1ref-probes "ff2-arrow-destructured blockargs-arrow-non-simple-after" --commit-id 1)
cs() { # cs <label> <dir> <tree label> [extra]: run-step's check() with this taking's values
  local s=$1 o=$2 tl=$3 base=${1%-35c}; shift 3
  local rc=0
  bash "$SC/lib-v13.sh" v13c "$SC/lib-v13.sh" && bash "$SC/lib-v13.sh" v13c "$SC/check-step-v13.py" && bash "$SC/lib-v13.sh" v13c "$SC/admit-v13.tsv" || { echo "$s V13CHECK FAIL: not run"; return 0; }
  bash "$SC/lib-v13.sh" clean-env - python3 -I "$SC/check-step-v13.py" check --step "$s" --dir "$o" --admit "$SC/admit-v13.tsv" --allow - \
    --prev-rule admitted-and-predicted --b1probe-rule manifest --snippets-rule dev-and-d \
    --norm "<OUT>=$o" --norm "<TREE>=$BUILD/$tl" --norm "<BUILD>=$BUILD" --norm "<SUITE>=$SUITE" \
    --ref "$REF/$base" --prev "$REF/$base" --prev-is-ref "$@" || rc=$?
  echo "$s rc=$rc"
}
mkdir -p "$RUN"
for s in a b c c-35c d; do mkdir -p "$RUN/$s"; done
cp -p "$C1/a/parse-corpus-c.tsv.gz" "$RUN/a/"
cp -p "$C1/b/parse-corpus-d1.tsv.gz" "$RUN/b/"; cp -pr "$C1/b/trx" "$C1/b/classify-ref" "$C1/b/classify-ref-k" "$RUN/b/"
cp -pr "$C1/c/trx" "$RUN/c/"
cp -pr "$C1/c-35c/trx" "$RUN/c-35c/"
cp -p "$C1/d/engine-vectors.tsv" "$C1/d/probes-b1.txt" "$RUN/d/"; cp -pr "$C1/d/probes-bundle" "$C1/d/probes-b1" "$C1/d/snippets" "$RUN/d/"
cs a "$RUN/a" c1-a
cs b "$RUN/b" c1-b --classify-ref "$RUN/b/classify-ref" --classify-ref-k "$RUN/b/classify-ref-k"
cs c "$RUN/c" c1-c "${STEPC[@]}"
cs c-35c "$RUN/c-35c" c1-c "${STEPC[@]}" --rerun-keys-only --overlay-base "$RUN/c" --expect-keys "$RUN/c/check-stops.tsv"
cs d "$RUN/d" c1-d "${B1REF[@]}"
# keep the readings' outputs (not the copied inputs) under work/fix7-dry/<step>/, then remove the selftest folder
for s in a b c c-35c d; do
  mkdir -p "$OUTD/$s"
  for f in check-step.txt check-step.rc check-stops.tsv rows.tsv rerun-rows.tsv; do [ ! -f "$RUN/$s/$f" ] || mv "$RUN/$s/$f" "$OUTD/$s/$f"; done
done
rm -rf "$RUN"
