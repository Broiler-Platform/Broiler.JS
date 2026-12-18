EDITS = [
(r'''        - a: J000916 and J001961 (strict, sloppy) accepted at P (12-04b items 1-2, EE0162);''',
 r'''        - a: J000916 and J001961 (strict, sloppy) accepted at P (12-04b item 2, EE0162);'''),
(r'''        - d: the 89 probes of the list's probes.tsv answer as probes/answers.tsv (blob 8df1d114 at <ref-base>) records
          in its broiler_js column;''',
 r'''        - d, for information only (INFO MATCH/DIFF, never a MISMATCH): the 89 probes of the list's probes.tsv against
          probes/answers.tsv's broiler_js column (blob 8df1d114), which records their answers at 6fda6ca4, not at
          783e5759 (predeclared.md section 6), so a difference there is no reason to stop RB-4;'''),
(r'''  check-ref-v13.py retake --ref <REF> --verify <REF-verify> --out <file>
      The verifier's retake (N-13): every label's rows.tsv equal between the two (timing.txt, logs and times are not
      rows). rc 0 if all equal, 10 otherwise.
"""''',
 r'''  check-ref-v13.py retake --ref <REF> --verify <REF-verify> --out <file>
      The verifier's retake (N-13): every label's rows.tsv equal between the two (timing.txt, logs and times are not
      rows). rc 0 if all equal, 10 otherwise.
Every rows.tsv is read only after its folder's hashes.txt lists it at its sum (rc 2 otherwise).
"""'''),
(r'''def rows(folder):
    out = {}
    p = os.path.join(folder, "rows.tsv")
    for line in open(p, encoding="utf-8"):''',
 r'''def rows(folder):
    out = {}
    p = os.path.join(folder, "rows.tsv")
    want = None
    hp = os.path.join(folder, "hashes.txt")
    if os.path.isfile(hp):
        for line in open(hp, encoding="utf-8"):
            s, _, q = line.rstrip("\n").partition("  ")
            if q in ("./rows.tsv", "rows.tsv"):
                want = s
    if want is None or want != hashlib.sha256(open(p, "rb").read()).hexdigest():
        sys.stderr.write("check-ref-v13.py: %s is not at the sum its hashes.txt lists\n" % p)
        sys.exit(2)
    for line in open(p, encoding="utf-8"):'''),
(r'''import json, os, subprocess, sys''', r'''import hashlib, json, os, subprocess, sys'''),
(r'''    say(not bad and len(ids) == 89, "the %d listed probes answer as probes/answers.tsv records (%d differ)%s" % (
        len(ids), len(bad), "".join("\n           " + b for b in bad[:40])))''',
 r'''    # information only: answers.tsv records 6fda6ca4's answers (predeclared.md L159), not 783e5759's [NEW v13]
    out.append("INFO     the %d listed probes against probes/answers.tsv (6fda6ca4's record): %d MATCH, %d DIFF%s" % (
        len(ids), len(ids) - len(bad), len(bad), "".join("\n           DIFF " + b for b in bad[:40])))
    say(len(ids) == 89, "the list's probes.tsv names %d probes (predeclared.md 6: 89)" % len(ids))'''),
]
