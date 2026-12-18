DEVCHECK = [
(r'''"""devcheck-v13.py --dev <dev folder> --expected <expected.tsv> --out <c>-dev<k>-devcheck.txt   (python3 -I)''',
 r'''"""devcheck-v13.py --dev <dev folder> --expected <expected.tsv> --out <c>-dev<k>-devcheck.txt
                   --b1-probes <B1_PROBES folder>|none   (python3 -I)'''),
(r'''expected.tsv: "<id> TAB <kind> TAB <expected value>" per row, kind DECISIVE (a decisive control, read first), EXPECT
(an expected row) or DIAG (recorded, never deciding); '#' lines are comments.''',
 r'''expected.tsv: "<id> TAB <kind> TAB <expected value> [TAB <snippet name>]" per row, kind DECISIVE (a decisive control,
read first), EXPECT (an expected row) or DIAG (recorded, never deciding); '#' lines are comments. The optional fourth
column names the snippet that answers the row (devcmp-v13.py's substitution 3 needs it for a snippet listed as new).

The dev folder is read only after its hashes.txt checks (rc 2 otherwise). --b1-probes names the B1_PROBES folder the
check ran with (spec 5.1: "B-1 probes MATCH"): probes-b1.txt must exist, with every probe of that folder's expected.tsv
MATCH and none DIFF; "none" says the check ran no B-1 probes (a missing probes-b1.txt is then expected).'''),
(r'''import glob, os, re, sys''', r'''import glob, hashlib, os, re, sys'''),
(r'''    a = dict(zip(sys.argv[1::2], sys.argv[2::2]))
    if set(a) != {"--dev", "--expected", "--out"}:
        sys.exit(__doc__)
    dev = a["--dev"]''',
 r'''    a = dict(zip(sys.argv[1::2], sys.argv[2::2]))
    if set(a) != {"--dev", "--expected", "--out", "--b1-probes"}:
        sys.exit(__doc__)
    dev = a["--dev"]
    bad = hashes_bad(dev)
    if bad:
        sys.stderr.write("devcheck-v13.py: %s: %s\n" % (dev, bad))
        sys.exit(2)'''),
(r'''        if len(f) != 3 or f[1] not in ("DECISIVE", "EXPECT", "DIAG"):''',
 r'''        if len(f) not in (3, 4) or f[1] not in ("DECISIVE", "EXPECT", "DIAG"):'''),
(r'''        rows.append(f)''', r'''        rows.append(f[:3])'''),
(r'''        out.append("b1 probes: %d MATCH, %d DIFF" % (match, diff))
    else:
        out.append("b1 probes: none run (no probes-b1.txt)")
    clean &= diff == 0''',
 r'''        out.append("b1 probes: %d MATCH, %d DIFF" % (match, diff))
    else:
        out.append("b1 probes: none run (no probes-b1.txt)")
    clean &= diff == 0
    if a["--b1-probes"] != "none":
        want = sum(1 for l in open(os.path.join(a["--b1-probes"], "expected.tsv"), encoding="utf-8")
                   if l.strip() and not l.startswith("#") and l.split("\t")[0] != "id")
        ok = os.path.isfile(pb) and match == want and diff == 0
        out.append("b1 probes required: %d in %s, %d MATCH: %s" % (want, a["--b1-probes"], match, "OK" if ok else "NOT CLEAN"))
        clean &= ok'''),
(r'''if __name__ == "__main__":''',
 r'''def hashes_bad(folder):
    hp = os.path.join(folder, "hashes.txt")
    if not os.path.isfile(hp):
        return "no hashes.txt"
    for line in open(hp, encoding="utf-8"):
        s, _, p = line.rstrip("\n").partition("  ")
        q = os.path.join(folder, p)
        if not os.path.isfile(q) or hashlib.sha256(open(q, "rb").read()).hexdigest() != s:
            return "%s is not at the sum its hashes.txt lists" % p
    return None


if __name__ == "__main__":'''),
]
DEVCMP = [
(r'''  (2) probes-b1.txt line 1's folder path ("# folder <path>") read as this check's;
  (3) the snippet outputs a brief lists as new (--new, one name per line) are not compared with <earlier>: each is read
      against its expected rows (--expected, devcheck's form), every row of the snippet EQUAL.''',
 r'''  (2) probes-b1.txt line 1's folder path ("# folder <path>") read as this check's: earlier's line 1, with
      "dev-<earlier label>" read as "dev-<this label>" (the same token as (1)), must equal this check's line 1;
  (3) the snippet outputs a brief lists as new (--new, one name per line) are not compared with <earlier>: each is read
      against its own expected rows (--expected, devcheck's form with the fourth column naming the snippet): every
      DECISIVE and EXPECT row of that snippet answered and EQUAL; DIAG rows are not read (never deciding).
Both folders are read only after their hashes.txt check (rc 2 otherwise).'''),
(r'''import os, re, sys''', r'''import hashlib, os, re, sys'''),
(r'''    "(2) probes-b1.txt line 1: '# folder <path>' -> this check's line 1",
    "(3) snippet outputs listed by --new: read against --expected, not against <earlier>",''',
 r'''    "(2) probes-b1.txt line 1: '# folder <path>' with 'dev-<earlier label>' read as 'dev-<this label>' (nothing else)",
    "(3) snippet outputs listed by --new: read against their own DECISIVE/EXPECT rows of --expected, not against <earlier>",'''),
(r'''    this, earlier = a["--this"], a["--earlier"]
    lt, le = label(this), label(earlier)''',
 r'''    this, earlier = a["--this"], a["--earlier"]
    for d in (this, earlier):
        bad = hashes_bad(d)
        if bad:
            sys.stderr.write("devcmp-v13.py: %s: %s\n" % (d, bad))
            sys.exit(2)
    lt, le = label(this), label(earlier)'''),
(r'''            f = l.rstrip("\n").split("\t")
            if len(f) == 3 and not l.startswith("#"):
                expected[f[0]] = f''',
 r'''            f = l.rstrip("\n").split("\t")
            if len(f) == 4 and not l.startswith("#"):
                expected.setdefault(f[3], []).append(f)'''),
(r'''            rows = [r for r in expected.values() if r[0] in got] or []
            bad = [r[0] for r in rows if got[r[0]] != r[2]]
            if not rows:
                out.append("DIFFERENT %s (new: no expected row is answered in it)" % rel); same = False
            elif bad:''',
 r'''            rows = [r for r in expected.get(name[:-8], []) if r[1] in ("DECISIVE", "EXPECT")]
            bad = [r[0] for r in rows if got.get(r[0], "NO ANSWER") != r[2]]
            if not rows:
                out.append("DIFFERENT %s (new: --expected names no DECISIVE or EXPECT row for snippet %s)" % (rel, name[:-8])); same = False
            elif bad:'''),
(r'''            if len(lt_) == 2 and len(le_) == 2 and lt_[0].startswith(b"# folder ") and le_[0].startswith(b"# folder "):
                be = lt_[0] + b"\n" + le_[1]
                note = " (substitution 2)"
            else:
                out.append("DIFFERENT %s (line 1 is not '# folder <path>' in both)" % rel); same = False; continue''',
 r'''            l1 = le_[0].replace(("dev-" + le).encode(), ("dev-" + lt).encode()) if len(le_) == 2 else b""
            if len(lt_) == 2 and len(le_) == 2 and lt_[0].startswith(b"# folder ") and l1 == lt_[0]:
                be = lt_[0] + b"\n" + le_[1]
                note = " (substitution 2)"
            else:
                out.append("DIFFERENT %s (line 1 is not '# folder <path>' in both, or differs by more than the label)" % rel); same = False; continue'''),
(r'''if __name__ == "__main__":''',
 r'''def hashes_bad(folder):
    hp = os.path.join(folder, "hashes.txt")
    if not os.path.isfile(hp):
        return "no hashes.txt"
    for line in open(hp, encoding="utf-8"):
        s, _, p = line.rstrip("\n").partition("  ")
        q = os.path.join(folder, p)
        if not os.path.isfile(q) or hashlib.sha256(open(q, "rb").read()).hexdigest() != s:
            return "%s is not at the sum its hashes.txt lists" % p
    return None


if __name__ == "__main__":'''),
]
