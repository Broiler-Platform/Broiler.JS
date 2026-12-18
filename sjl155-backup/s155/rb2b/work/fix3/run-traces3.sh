#!/bin/bash
# run-traces3.sh, RB-2b fix round 3 (2026-12-11, paper only): re-runs every trace3.js output in this folder over the same
# inputs as work/fix2/run-traces.sh (the corpus path list is fix round 2's, work/fix2/corpus-sloppy-paths.txt, reused).
# Run from rb2b/: bash work/fix3/run-traces3.sh   (node v22 with --expose-internals for its bundled acorn; python3 -I)
set -euo pipefail
N="node --expose-internals --stack-size=8000 work/fix3/trace3.js"
$N --files snippets-3a/3a-*.js > work/fix3/snippets-trace3.txt
args=(); while IFS=$'\t' read -r id src; do args+=(--src "$src"); done < work/fix3/shapes3.txt
$N "${args[@]}" > work/fix3/shapes3-trace.txt
args=(); while IFS=$'\t' read -r id src; do args+=(--src "$src"); done < work/fix2/shapes.txt
$N "${args[@]}" > work/fix3/shapes2-trace3.txt
T=work/design3a/t262/test262-ccaac100ff49d81e9ff47a75ff4c60e0bd3f262e
$N --summary --root $T --list work/fix2/t262-all.txt > work/fix3/t262-all-summary3.txt
NOFLAGS=1 $N --summary --list work/fix2/corpus-sloppy-paths.txt > work/fix3/corpus-summary3.txt
(cd .. && node --expose-internals --stack-size=8000 rb2b/work/fix3/trace3.js --summary --files b1probes/probes/*.js b1probes/snippets-1-2/*.js \
  rb2b/b1probes-3a/probes-3a.js rb2b/b1probes-3a/held-3a/probes-held-3a.js b1probes/held-q155-57/*.js) > work/fix3/b1-summary3.txt
R=$(mktemp -d -p work/fix3 rows.XXXX)
python3 -I - "$R" <<'PY'
import os, sys
out = sys.argv[1]
for src, tag in (("work/review-evidence/review-predictions/vectors-scripts.tsv", "vec"), ("work/review-evidence/review-predictions/bundle-probes.tsv", "probe")):
    for l in open(src, encoding="utf-8"):
        p = l.rstrip("\n").split("\t", 1)
        if len(p) == 2:
            open(os.path.join(out, tag + "__" + p[0].replace("/", "__") + ".js"), "w", encoding="utf-8").write(p[1])
PY
ls "$R" > "$R.list"
NOFLAGS=1 $N --summary --root "$R" --list "$R.list" > work/fix3/vectors-probes-summary3.txt
rm -rf "$R" "$R.list"
grep -hE "^SUMMARY|^FLAG|^NEW-THROW" work/fix3/*-summary3.txt | cut -c1-400
