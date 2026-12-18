import sys
p = sys.argv[1]
t = open(p, encoding="utf-8").read()
def rep(old, new):
    global t
    assert t.count(old) == 1, old[:80]
    t = t.replace(old, new)

rep('''  check-ref-v13.py facts --ref <REF> --repo <Broiler.JS> --partc-commit <40-hex> --ref-base <40-hex>
        --pop "<label>=<files> <rows> <negatives> <passed>:<x>:<y>" ... --out <file> [--pa-blob <40-hex>]
''', '''  check-ref-v13.py facts --ref <REF> --repo <Broiler.JS> --partc-commit <40-hex> --ref-base <40-hex>
        --pop "<label>=<files> <rows> <negatives> <passed>:<x>:<y>" ... --b1ref-recorded <file> --b1ref-probes '<ids>'
        --out <file> [--pa-blob <40-hex>]
''')
rep('''        - e: each subset's files, rows and negative results as --pop gives them; passed equal, and the other two status
          counts equal as a pair (the recorded order of 99/4 and 747/33 is not named; review point R-9).
      Each OK or MISMATCH; rc 0 if all OK, 10 otherwise (a stop of RB-4: conditional NEXT_Q (reference) or (e-step
      populations)).
''', '''        - e: each subset's files, rows and negative results as --pop gives them; passed equal, and the other two status
          counts equal as a pair (the recorded order of 99/4 and 747/33 is not named; review point R-9);
        - d, answer 105a (v13 fix 6): the retaken reference's answer of each probe --b1ref-probes names (config
          B1REF_PROBES) equal to the answer answer 105a's dated text records for it, read from --b1ref-recorded (config
          B1REF_RECORDED; '#' comment lines, the header "probe TAB recorded-answer", one row per probe, each probe of
          --b1ref-probes exactly once and no other, answers as rows.tsv writes them; any other form REF105A-REFUSED, rc 2,
          nothing written): equal an "OK ... REF105A" line; a difference, or no answer, a REF105A-DIFF line and rc 10 (RB-4
          stops to the session, which brings it to the owner before commit 1: the dated text does not admit a new answer
          by itself). Both options are required.
      Each OK or MISMATCH; rc 0 if all OK, 10 otherwise (a stop of RB-4: conditional NEXT_Q (reference) or (e-step
      populations), or a REF105A-DIFF).
''')
rep('''Every rows.tsv is read only after its folder's hashes.txt lists it at its sum (rc 2 otherwise).
"""''', '''Every rows.tsv is read only after its folder's hashes.txt lists it at its sum (rc 2 otherwise).
--ref must be the real $S/ref and --verify the real $S/ref-verify (no symbolic link), or both lie strictly under
$V13/selftest (the self-test's fixtures); any other folder, the first taking's kept trees included, is refused (one
REF-PATH-REFUSED line, rc 2, nothing written) (v13 fix 6).
"""''')
rep('''import hashlib, json, os, subprocess, sys
''', '''import hashlib, json, os, re, subprocess, sys
''')
rep('''def rows(folder):''', '''def ref_path_ok(path, name):
    """True when `path` is the real $S/<name> (no symbolic link) or lies strictly under $V13/selftest (v13 fix 6)."""
    v13 = os.path.dirname(os.path.dirname(os.path.realpath(__file__)))
    s = os.path.dirname(v13)
    if not os.path.isabs(path):
        return False
    lex = os.path.normpath(path)
    if lex == os.path.join(s, name) and os.path.realpath(path) == lex:  # s is a real path: no symbolic link below it
        return True
    return under_selftest(path)


def read_recorded(path, probes):
    """Answer 105a's recorded answers (v13 fix 6): {probe: answer}, its form checked; REF105A-REFUSED and rc 2 otherwise."""
    want = probes.split()
    bad, out, header = [], {}, None
    if not want or len(set(want)) != len(want):
        bad.append("--b1ref-probes %r is empty or repeats a probe" % probes)
    try:
        lines = open(path, encoding="utf-8").read().split("\\n")
    except (OSError, UnicodeDecodeError) as e:
        lines, bad = [], bad + [str(e)]
    for n, line in enumerate(lines, start=1):
        if not line.strip() or line.startswith("#"):
            continue
        f = line.split("\\t")
        if header is None:
            header = f
            if f != ["probe", "recorded-answer"]:
                bad.append("L%d: the header is not probe<TAB>recorded-answer" % n)
            continue
        if len(f) != 2 or not re.match(r"^[A-Za-z0-9][A-Za-z0-9._-]*$", f[0]) or not f[1]:
            bad.append("L%d: not a row 'probe TAB recorded-answer'" % n)
        elif f[0] in out:
            bad.append("L%d: probe %s twice" % (n, f[0]))
        else:
            out[f[0]] = f[1]
    if header is None:
        bad.append("no header")
    if not bad and sorted(out) != sorted(want):
        bad.append("its probes (%s) are not --b1ref-probes (%s)" % (" ".join(sorted(out)), " ".join(sorted(want))))
    if bad:
        sys.stderr.write("REF105A-REFUSED %s: %s\\n" % (path, "; ".join(bad)))
        sys.exit(2)
    return out


def rows(folder):''')
rep('''def facts(o):
    ref = o["--ref"]
    out, ok = [], True
''', '''def facts(o):
    ref = o["--ref"]
    out, ok = [], True
    if "--b1ref-recorded" not in o or "--b1ref-probes" not in o:
        sys.stderr.write("REF105A-REFUSED facts needs --b1ref-recorded <file> and --b1ref-probes '<ids>' (answer 105a; v13 fix 6)\\n")
        sys.exit(2)
    recorded = read_recorded(o["--b1ref-recorded"], o["--b1ref-probes"])
''')
rep('''    out.append("RESULT %s" % ("OK" if ok else "MISMATCH: RB-4 stops (conditional NEXT_Q)"))
    open(o["--out"], "w", encoding="utf-8").write("\\n".join(out) + "\\n")
    print(out[-1])
    return 0 if ok else 10


def retake(o):''', '''    # answer 105a (v13 fix 6): the retaken reference answers its two probes as the dated text records
    out.append("INFO     REF105A recorded answers %s %s (answer 105a's dated text; probes %s)" % (
        o["--b1ref-recorded"], hashlib.sha256(open(o["--b1ref-recorded"], "rb").read()).hexdigest(), " ".join(o["--b1ref-probes"].split())))
    ndiff = 0
    for p in o["--b1ref-probes"].split():
        k = "d|b1probe|%s" % p
        got = d.get(k, "<absent>")
        if got == recorded[p]:
            out.append("OK       REF105A %s ref=%s recorded=%s (the retaken reference answers as answer 105a's dated text records)" % (k, got, recorded[p]))
        else:
            ok, ndiff = False, ndiff + 1
            out.append("REF105A-DIFF %s ref=%s recorded=%s (the retaken reference answers answer 105a's probe otherwise than the "
                       "dated text records: RB-4 stops to the session, which brings it to the owner before commit 1)" % (k, got, recorded[p]))
    out.append("RESULT %s" % ("OK" if ok else "MISMATCH: RB-4 stops (conditional NEXT_Q%s)" % (
        "; REF105A-DIFF %d: to the owner before commit 1" % ndiff if ndiff else "")))
    open(o["--out"], "w", encoding="utf-8").write("\\n".join(out) + "\\n")
    print(out[-1])
    return 0 if ok else 10


def retake(o):''')
rep('''        sys.exit(2)
    try:
        if sys.argv[1] == "facts":''', '''        sys.exit(2)
    for opt, name in (("--ref", "ref"), ("--verify", "ref-verify")):
        if opt in o and not ref_path_ok(o[opt], name):
            sys.stderr.write("REF-PATH-REFUSED %s '%s': RB-4 reads the real $S/%s (the retaken reference), or a self-test "
                             "fixture under $V13/selftest; no other folder, the first taking's kept trees included (v13 fix 6)\\n"
                             % (opt, o[opt], name))
            sys.exit(2)
    try:
        if sys.argv[1] == "facts":''')
open(p, "w", encoding="utf-8").write(t)
