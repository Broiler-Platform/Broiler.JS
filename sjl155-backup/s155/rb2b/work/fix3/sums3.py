# sums3.py (python3 -I), RB-2b fix round 3, 2026-12-11, paper only: rewrites the session response's sums block (the
# stage's files and work scripts) and then MANIFEST.sha256 at the stage root (every file outside work/ and verify/,
# MANIFEST.sha256 itself excepted). Run from rb2b/ after every other edit.
import hashlib, os, re
def h(p): return hashlib.sha256(open(p, "rb").read()).hexdigest()
L = ["design-3a.md", "facts-3a.md", "allow-prev-3a.draft.tsv", "snippets-3a/SHA256SUMS", "snippets-3a/MANIFEST.sha256",
     "snippets-3a/MANIFEST-y04-conditional.sha256", "snippets-3a/expected.tsv", "snippets-3a/expected-rows.tsv",
     "b1probes-3a/probes-3a.js", "b1probes-3a/expected-3a.tsv", "b1probes-3a/manifest-3a.tsv",
     "b1probes-3a/held-3a/probes-held-3a.js", "b1probes-3a/held-3a/expected-held-3a.tsv", "b1probes-3a/held-3a/manifest-held-3a.tsv",
     "work/design3a/scan3a.js", "work/design3a/scan-out/reach3a.tsv", "work/design3a/scan-out/reach3a-summary.json",
     "work/design3a/scan-out/refused-check.txt", "work/design3a/gen_snippets.py", "work/design3a/run-node.js",
     "work/design3a/node-answers.tsv", "work/design3a/rows3a.py", "work/design3a/gen_probes3a.py", "work/facts3a/gen_facts3a.py",
     "work/fix/corpusscan-all.js", "work/fix/corpus-reach-all.txt", "work/pre-fix/PRE-FIX.sha256",
     "work/fix2/trace-reasons.js", "work/fix2/run-traces.sh", "work/fix2/shapes.txt", "work/fix2/snippets-trace.txt",
     "work/fix2/shapes-trace.txt", "work/fix2/t262-all.txt", "work/fix2/t262-all-summary.txt", "work/fix2/corpus-summary.txt",
     "work/fix2/b1-summary.txt", "work/fix2/vectors-probes-summary.txt", "work/fix2/reasons_tsv.py", "work/fix2/snippet-reasons.tsv",
     "work/fix2/questions.py", "work/fix2/questions-rb2b.json", "work/fix2/sec-questions.md", "work/fix2/DeclarationsWalk-783e5759.cs",
     "work/pre-fix-2/PRE-FIX.sha256",
     "work/fix3/trace3.js", "work/fix3/run-traces3.sh", "work/fix3/shapes3.txt", "work/fix3/snippets-trace3.txt",
     "work/fix3/shapes3-trace.txt", "work/fix3/shapes2-trace3.txt", "work/fix3/t262-all-summary3.txt", "work/fix3/corpus-summary3.txt",
     "work/fix3/b1-summary3.txt", "work/fix3/vectors-probes-summary3.txt", "work/fix3/reasons_tsv3.py", "work/fix3/snippet-reasons3.tsv",
     "work/fix3/questions.py", "work/fix3/questions-rb2b.json", "work/fix3/sec-questions.md", "work/fix3/edit_design_1.py",
     "work/fix3/edit_design_2.py", "work/fix3/edit_design_3.py", "work/fix3/edit_sr.py", "work/fix3/sums3.py",
     "work/pre-fix-3/PRE-FIX.sha256"]
p = "SESSION-RESPONSE-rb2b-draft.md"
s = open(p, encoding="utf-8").read()
i0 = s.index("## Sums (sha256)")
block = "\n".join("%s  %s" % (h(f), f) for f in L)
tail = """## Sums (sha256)

Written or revised by this stage (computed after the last edit of fix round 3, by `work/fix3/sums3.py`; `MANIFEST.sha256`
at the stage root holds the same for every file outside `work/` and `verify/`; the verifier re-computes them):

```text
%s
```

The snippets' own sums are the lines of `snippets-3a/SHA256SUMS`; `snippets-3a/` checks with `sha256sum -c` against
`SHA256SUMS`, `MANIFEST.sha256` and `MANIFEST-y04-conditional.sha256` [checked 2026-12-11, after fix round 3]. Inputs
read: `facts-3a.md` `30583f5b...` (relabelled at fix round 2, now as above), `code-map-3a.md` `b58c84ea...`, the records file `50d2412b...`, the transcript extract `5a3b4c3a...`, the
re-plan draft `2bdb3038...`, the pinned tar `f58ce791...`, RB-1b's `s12-blockargs.js` `6d33e3f1...`; at fix round 2,
`rb2a/dated-2026-12-11-window1-lost.md` `5dded9db...`, rb2a's suite copy (`rb2a/work/corpus/corpus.manifest`,
`rb2a/work/t262/`) for the corpus trace, and `F/DeclarationsWalk.cs`, `F/DeclarationTables.cs`, `F/SemanticModel.cs`,
`F/PublicAPI.txt` at `783e5759` by `git show`; at fix round 3, the second review's findings and scratch, and by `git show`
at `783e5759` `Broiler.ECMAScript.Frontend.Tests/SemanticModelTests.cs`, `C/Expressions/FastCompiler.VisitIdentifier.cs`,
`C/Declarations/FastCompiler.CreateFunction.cs`, `C/FastCompiler.cs`, `E/JSContext.cs`,
`Issue828WithClosureUnscopablesTests.cs` and `Issue859Tests.cs`; node v22.23.5 for the 13 new snippets.
""" % block
s = s[:i0] + tail
open(p, "w", encoding="utf-8").write(s)
files = []
for root, dirs, fs in os.walk("."):
    rel = os.path.relpath(root, ".")
    if rel.split(os.sep)[0] in ("work", "verify"):
        continue
    for f in fs:
        q = os.path.normpath(os.path.join(rel, f))
        if q != "MANIFEST.sha256":
            files.append(q)
open("MANIFEST.sha256", "w", encoding="utf-8").write("".join("%s  %s\n" % (h(f), f) for f in sorted(files)))
print(len(L), "sums;", len(files), "manifest lines")
