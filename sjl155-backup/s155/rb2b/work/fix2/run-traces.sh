#!/bin/bash
# run-traces.sh, RB-2b fix round 2 (2026-12-11, paper only): re-runs every trace-reasons.js output in this folder.
# Run from rb2b/: bash work/fix2/run-traces.sh   (node v22 with --expose-internals for its bundled acorn; python3 -I)
set -euo pipefail
N="node --expose-internals --stack-size=8000 work/fix2/trace-reasons.js"
$N --files snippets-3a/3a-*.js > work/fix2/snippets-trace.txt
args=(); while IFS=$'\t' read -r id src; do args+=(--src "$src"); done < work/fix2/shapes.txt
$N "${args[@]}" > work/fix2/shapes-trace.txt
T=work/design3a/t262/test262-ccaac100ff49d81e9ff47a75ff4c60e0bd3f262e
$N --summary --root $T --list work/fix2/t262-all.txt > work/fix2/t262-all-summary.txt
# The corpus's sloppy Script rows (rb2a's suite copy, read only), as the review's corpusscan.js selects them.
python3 -I - "$(cd .. && pwd)/rb2a/work" > work/fix2/corpus-sloppy-paths.txt <<'PY'
import os, sys
R = sys.argv[1]
for l in open(os.path.join(R, "corpus/corpus.manifest"), encoding="utf-8"):
    if l[:1] not in "TJV" or not l[1:2].isdigit(): continue
    f = l.rstrip("\n").split("\t")
    if f[4] != "script" or "sloppy" not in f[5]: continue
    base = os.path.join(R, "t262/test262-ccaac100ff49d81e9ff47a75ff4c60e0bd3f262e") if f[1] == "test262" else os.path.join(R, "corpus/conformance/parse")
    print(os.path.join(base, f[2]))
PY
NOFLAGS=1 $N --summary --list work/fix2/corpus-sloppy-paths.txt > work/fix2/corpus-summary.txt
(cd .. && node --expose-internals rb2b/work/fix2/trace-reasons.js --summary --files b1probes/probes/*.js b1probes/snippets-1-2/*.js \
  rb2b/b1probes-3a/probes-3a.js rb2b/b1probes-3a/held-3a/probes-held-3a.js b1probes/held-q155-57/*.js) > work/fix2/b1-summary.txt
R=$(mktemp -d -p work/fix2 rows.XXXX)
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
NOFLAGS=1 $N --summary --root "$R" --list "$R.list" > work/fix2/vectors-probes-summary.txt
rm -rf "$R" "$R.list"
python3 -I work/fix2/reasons_tsv.py > /dev/null
tail -qn 3 work/fix2/*-summary.txt | grep -E "^SUMMARY|^NEW-THROW" | cut -c1-200
