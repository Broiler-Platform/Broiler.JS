#!/usr/bin/env python3
"""check-ref-v13.py: the reference run's checks (RB-4; spec 3, 2.7). Run with python3 -I.

  check-ref-v13.py facts --ref <REF> --repo <Broiler.JS> --partc-commit <40-hex> --ref-base <40-hex>
        --pop "<label>=<files> <rows> <negatives> <passed>:<x>:<y>" ... --b1ref-recorded <file> --b1ref-probes '<ids>'
        --out <file> [--pa-blob <40-hex>]
      --pa-blob is for the self-test's fixture repository only (RB-4 passes none, so the pinned blob 8df1d114 is
      required); the blob used and whether it is the pinned one are written on an INFO line. It is refused (one
      PA-BLOB-REFUSED line, rc 2, nothing written) unless both --ref and --out resolve strictly under $V13/selftest,
      the self-test's root (derived, as confine() derives it, from this script's own folder), so a real run cannot
      replace the pinned blob.
      Confirms answers the merged dated files state "at 783e5759" (spec 3):
        - a: J000916 and J001961 (strict, sloppy) accepted at P (12-04b item 2, EE0162);
        - a: J000072 and J001979 (sloppy) refused at K, type Broiler.JavaScript.Runtime.JSException:SyntaxError,
          message "Duplicate parameter name not allowed in this context" (12-05 item 1; 12-08);
        - d: syntax/functions-and-classes/ee0097/0001, ee0111/0001, ee0147/0001 classified-divergence with the rendered
          value "error: SyntaxError" (12-06 item 1);
        - d, for information only (INFO MATCH/DIFF, never a MISMATCH): the 89 probes of the list's probes.tsv against
          probes/answers.tsv's broiler_js column (blob 8df1d114), which records their answers at 6fda6ca4, not at
          783e5759 (predeclared.md section 6), so a difference there is no reason to stop RB-4;
        - e: each subset's files, rows and negative results as --pop gives them; passed equal, and the other two status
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
  check-ref-v13.py retake --ref <REF> --verify <REF-verify> --out <file>
      The verifier's retake (N-13): every label's rows.tsv equal between the two (timing.txt, logs and times are not
      rows). rc 0 if all equal, 10 otherwise.
Every rows.tsv is read only after its folder's hashes.txt lists it at its sum (rc 2 otherwise).
--ref must be the real $S/ref and --verify the real $S/ref-verify (no symbolic link), or both lie strictly under
$V13/selftest (the self-test's fixtures); any other folder, the first taking's kept trees included, is refused (one
REF-PATH-REFUSED line, rc 2, nothing written) (v13 fix 6).
"""
import hashlib, json, os, re, subprocess, sys

PROBES_LIST = "docs/evidence/sjl-15-001/cutover/predeclared/a0/list/probes.tsv"
PA = "docs/evidence/sjl-15-001/probes/answers.tsv"
PA_BLOB = "8df1d114a7d70182c043e00cae8e5c13c2a5da2e"


def confine(path, what, exact=()):
    """Spec 1.2 item 10: an output path must resolve strictly under $S/b1, $REF, $REF-verify or $V13/selftest (the four
    roots of config-v13.sh, derived here from this script's own folder, $V13/scripts), with no symbolic link below the
    root, or equal one of `exact`; otherwise one CONFINE-REFUSED line and rc 2, before anything is written."""
    v13 = os.path.dirname(os.path.dirname(os.path.realpath(__file__)))
    s = os.path.dirname(v13)
    roots = [os.path.join(s, "b1"), os.path.join(s, "ref"), os.path.join(s, "ref-verify"), os.path.join(v13, "selftest")]
    if not os.path.isabs(path):
        sys.stderr.write("CONFINE-REFUSED %s '%s': not an absolute path\n" % (what, path))
        sys.exit(2)
    lex, res = os.path.normpath(path), os.path.realpath(path)
    for e in exact:
        if lex == os.path.normpath(e) and res == os.path.realpath(e):
            return path
    for r in roots:
        rl, rr = os.path.normpath(r), os.path.realpath(r)
        if lex.startswith(rl + os.sep) and len(lex) > len(rl) + 1:
            if res == os.path.join(rr, lex[len(rl) + 1:]):
                return path
            sys.stderr.write("CONFINE-REFUSED %s '%s': a symbolic link below %s (resolves to %s)\n" % (what, path, r, res))
            sys.exit(2)
    sys.stderr.write("CONFINE-REFUSED %s '%s': not under %s\n" % (what, path, " ".join(roots)))
    sys.exit(2)


def under_selftest(path):
    """True when `path` is absolute and resolves strictly under $V13/selftest (realpath, no symbolic link below it)."""
    root = os.path.join(os.path.dirname(os.path.dirname(os.path.realpath(__file__))), "selftest")
    if not os.path.isabs(path):
        return False
    lex, res, rr = os.path.normpath(path), os.path.realpath(path), os.path.realpath(root)
    rl = os.path.normpath(root)
    return lex.startswith(rl + os.sep) and len(lex) > len(rl) + 1 and res == os.path.join(rr, lex[len(rl) + 1:])


def ref_path_ok(path, name):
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
        lines = open(path, encoding="utf-8").read().split("\n")
    except (OSError, UnicodeDecodeError) as e:
        lines, bad = [], bad + [str(e)]
    for n, line in enumerate(lines, start=1):
        if not line.strip() or line.startswith("#"):
            continue
        f = line.split("\t")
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
        sys.stderr.write("REF105A-REFUSED %s: %s\n" % (path, "; ".join(bad)))
        sys.exit(2)
    return out


def rows(folder):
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
    for line in open(p, encoding="utf-8"):
        f = line.rstrip("\n").split("\t")
        out[f[0]] = f[1]
    return out


def git(repo, *a):
    return subprocess.run(["git", "-C", repo, *a], check=True, capture_output=True).stdout.decode("utf-8")


def facts(o):
    ref = o["--ref"]
    out, ok = [], True
    if "--b1ref-recorded" not in o or "--b1ref-probes" not in o:
        sys.stderr.write("REF105A-REFUSED facts needs --b1ref-recorded <file> and --b1ref-probes '<ids>' (answer 105a; v13 fix 6)\n")
        sys.exit(2)
    recorded = read_recorded(o["--b1ref-recorded"], o["--b1ref-probes"])

    def say(good, text):
        nonlocal ok
        ok &= good
        out.append(("OK       " if good else "MISMATCH ") + text)

    a = rows(os.path.join(ref, "a"))
    for i in ("J000916", "J001961"):
        for v in ("strict", "sloppy"):
            got = a.get("a|P|%s|%s" % (i, v), "<absent>")
            say(got.startswith("accepted|"), "a P %s %s accepted (12-04b): %s" % (i, v, got))
    want = "refused|Broiler.JavaScript.Runtime.JSException:SyntaxError|Duplicate parameter name not allowed in this context"
    for i in ("J000072", "J001979"):
        got = a.get("a|K|%s|sloppy" % i, "<absent>")
        say(got == want, "a K %s sloppy refused with the stated type and message (12-05, 12-08): %s" % (i, got))
    d = rows(os.path.join(ref, "d"))
    for v in ("ee0097", "ee0111", "ee0147"):
        k = "d|vec|syntax/functions-and-classes/%s/0001" % v
        got = d.get(k, "<absent>")
        say(got == "classified-divergence|error: SyntaxError", "%s classified-divergence, error: SyntaxError (12-06): %s" % (k, got))
    pa_blob = o.get("--pa-blob", PA_BLOB)
    out.append("INFO     probes/answers.tsv blob %s (%s)" % (pa_blob, "the pinned blob" if pa_blob == PA_BLOB else "--pa-blob, a self-test fixture; not RB-4"))
    if git(o["--repo"], "rev-parse", "%s:%s" % (o["--ref-base"], PA)).strip() != pa_blob:
        say(False, "probes/answers.tsv at %s is not blob %s" % (o["--ref-base"], pa_blob))
    pa = {}
    lines = git(o["--repo"], "show", "%s:%s" % (o["--ref-base"], PA)).split("\n")
    cols = lines[0].split("\t")
    for line in lines[1:]:
        if line:
            r = dict(zip(cols, line.split("\t")))
            pa[r["id"]] = r.get("broiler_js", "")
    ids = []
    for line in git(o["--repo"], "show", "%s:%s" % (o["--partc-commit"], PROBES_LIST)).split("\n"):
        if line and not line.startswith("#") and not line.startswith("probe\t"):
            ids.append(line.split("\t")[0])
    bad = []
    for i in ids:
        got = d.get("d|probe|%s" % i, "<absent>")
        if got != pa.get(i):
            bad.append("%s: %s (answers.tsv: %s)" % (i, got, pa.get(i)))
    # information only: answers.tsv records 6fda6ca4's answers (predeclared.md L159), not 783e5759's [NEW v13]
    out.append("INFO     the %d listed probes against probes/answers.tsv (6fda6ca4's record): %d MATCH, %d DIFF%s" % (
        len(ids), len(ids) - len(bad), len(bad), "".join("\n           DIFF " + b for b in bad[:40])))
    say(len(ids) == 89, "the list's probes.tsv names %d probes (predeclared.md 6: 89)" % len(ids))
    for spec in o.get("pop", []):
        lab, _, nums = spec.partition("=")
        files, nrows, neg, st = nums.split()
        passed, x, y = st.split(":")
        p = os.path.join(ref, lab, "test262.json")
        try:
            s = json.load(open(p, encoding="utf-8"))
        except (OSError, ValueError) as e:
            say(False, "%s: %s" % (lab, e)); continue
        res = s.get("results", [])
        f = len({r.get("path") for r in res})
        n = sum(1 for r in res if r.get("negative") is True or str(r.get("reason", "")).startswith("negative test expected"))
        cnt = {}
        for r in res:
            cnt[r.get("status")] = cnt.get(r.get("status"), 0) + 1
        others = sorted([cnt.get("failed", 0), cnt.get("skipped", 0)])
        good = (f, len(res), n, cnt.get("passed", 0)) == (int(files), int(nrows), int(neg), int(passed)) and others == sorted([int(x), int(y)]) \
            and cnt.get("timedOut", 0) == 0
        say(good, "%s: files=%d rows=%d negative=%d statuses=%s (recorded %s %s %s %s)" % (lab, f, len(res), n, cnt, files, nrows, neg, st))
    # answer 105a (v13 fix 6): the retaken reference answers its two probes as the dated text records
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
    open(o["--out"], "w", encoding="utf-8").write("\n".join(out) + "\n")
    print(out[-1])
    return 0 if ok else 10


def retake(o):
    out, ok = [], True
    for lab in sorted(os.listdir(o["--ref"])):
        p = os.path.join(o["--ref"], lab)
        if not os.path.isfile(os.path.join(p, "rows.tsv")):
            continue
        q = os.path.join(o["--verify"], lab)
        if not os.path.isfile(os.path.join(q, "rows.tsv")):
            out.append("MISSING %s in the retake" % lab); ok = False; continue
        a, b = rows(p), rows(q)
        diff = sorted(k for k in set(a) | set(b) if a.get(k) != b.get(k))
        ok &= not diff
        out.append("%s %s rows=%d differ=%d%s" % ("EQUAL" if not diff else "DIFFERENT", lab, len(a), len(diff),
                                                   "".join("\n  %s ref=%s retake=%s" % (k, a.get(k), b.get(k)) for k in diff[:40])))
    out.append("RETAKE %s" % ("EQUAL" if ok else "DIFFERENT"))
    open(o["--out"], "w", encoding="utf-8").write("\n".join(out) + "\n")
    print(out[-1])
    return 0 if ok else 10


def main():
    if len(sys.argv) < 2:
        sys.exit(__doc__)
    o, i, args = {"pop": []}, 0, sys.argv[2:]
    while i < len(args):
        if args[i] == "--pop":
            o["pop"].append(args[i + 1])
        else:
            o[args[i]] = args[i + 1]
        i += 2
    if "--out" in o:
        confine(o["--out"], "--out")
    if "--pa-blob" in o and not (under_selftest(o.get("--ref", "")) and under_selftest(o.get("--out", ""))):
        sys.stderr.write("PA-BLOB-REFUSED --pa-blob is a self-test fixture option: --ref '%s' and --out '%s' must both be "
                         "under $V13/selftest (RB-4 passes no --pa-blob; the pinned blob %s is required)\n"
                         % (o.get("--ref", "-"), o.get("--out", "-"), PA_BLOB))
        sys.exit(2)
    for opt, name in (("--ref", "ref"), ("--verify", "ref-verify")):
        if opt in o and not ref_path_ok(o[opt], name):
            sys.stderr.write("REF-PATH-REFUSED %s '%s': RB-4 reads the real $S/%s (the retaken reference), or a self-test "
                             "fixture under $V13/selftest; no other folder, the first taking's kept trees included (v13 fix 6)\n"
                             % (opt, o[opt], name))
            sys.exit(2)
    try:
        if sys.argv[1] == "facts":
            return facts(o)
        if sys.argv[1] == "retake":
            return retake(o)
    except KeyError as e:
        sys.exit("check-ref-v13.py: missing %s" % e)
    sys.exit(__doc__)


if __name__ == "__main__":
    sys.exit(main())
