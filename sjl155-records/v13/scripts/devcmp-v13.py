#!/usr/bin/env python3
"""devcmp-v13.py --this <b1/dev/<this>> --earlier <b1/dev/<earlier>> --out <file> [--new <new-snippets list>
                 --expected <expected.tsv>]   (python3 -I)

A development check against an earlier one (spec 5.2; reading (vii); RECOVERED report L121-127, L239, L464; c2s-draft
decision 7): a byte comparison of every output file (OUTPUTS below) of <this> against <earlier>, with exactly the
substitutions of SUBSTITUTIONS, a constant of this hashed script and never an argument:
  (1) in the snippet outputs, the build-folder label "dev-<earlier label>" read as "dev-<this label>";
  (2) probes-b1.txt line 1's folder path ("# folder <path>") read as this check's: earlier's line 1, with
      "dev-<earlier label>" read as "dev-<this label>" (the same token as (1)), must equal this check's line 1;
  (3) the snippet outputs a brief lists as new (--new, one name per line) are not compared with <earlier>: each is read
      against its own expected rows (--expected, devcheck's form with the fourth column naming the snippet): every
      DECISIVE and EXPECT row of that snippet answered and EQUAL; DIAG rows are not read (never deciding).
Both folders are read only after their hashes.txt check (rc 2 otherwise).
Any other difference: "DEVCMP DIFFERENT", a stop to the session (not a reason for another check). One line per file.
rc 0 EQUAL, 1 DIFFERENT, 2 usage.
"""
import hashlib, os, re, sys

OUTPUTS = ("snippets", "probes-bundle", "probes-b1", "probes-b1.txt")
SUBSTITUTIONS = (
    "(1) snippets/*.out.txt: 'dev-<earlier label>' -> 'dev-<this label>'",
    "(2) probes-b1.txt line 1: '# folder <path>' with 'dev-<earlier label>' read as 'dev-<this label>' (nothing else)",
    "(3) snippet outputs listed by --new: read against their own DECISIVE/EXPECT rows of --expected, not against <earlier>",
)


def files(root):
    out = set()
    for top in OUTPUTS:
        p = os.path.join(root, top)
        if os.path.isfile(p):
            out.add(top)
        elif os.path.isdir(p):
            for d, _, fs in os.walk(p):
                for f in fs:
                    out.add(os.path.relpath(os.path.join(d, f), root))
    return out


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


def label(root):
    return os.path.basename(os.path.normpath(root))


def main():
    a = dict(zip(sys.argv[1::2], sys.argv[2::2]))
    if not {"--this", "--earlier", "--out"} <= set(a) or set(a) - {"--this", "--earlier", "--out", "--new", "--expected"}:
        sys.exit(__doc__)
    if ("--new" in a) != ("--expected" in a):
        sys.exit("devcmp-v13.py: --new and --expected go together")
    confine(a["--out"], "--out")
    this, earlier = a["--this"], a["--earlier"]
    for d in (this, earlier):
        bad = hashes_bad(d)
        if bad:
            sys.stderr.write("devcmp-v13.py: %s: %s\n" % (d, bad))
            sys.exit(2)
    lt, le = label(this), label(earlier)
    new = set()
    if "--new" in a:
        new = {l.strip() for l in open(a["--new"], encoding="utf-8") if l.strip() and not l.startswith("#")}
    expected = {}
    if "--expected" in a:
        for l in open(a["--expected"], encoding="utf-8"):
            f = l.rstrip("\n").split("\t")
            if len(f) == 4 and not l.startswith("#"):
                expected.setdefault(f[3], []).append(f)
    out = ["# devcmp-v13.py " + " ".join(sys.argv[1:])] + ["# substitution " + s for s in SUBSTITUTIONS]
    same = True
    ft, fe = files(this), files(earlier)
    for rel in sorted(ft | fe):
        name = os.path.basename(rel)
        if rel.startswith("snippets/") and name.endswith(".out.txt") and name[:-8] in new:
            if rel not in ft:
                out.append("DIFFERENT %s (new snippet output missing)" % rel); same = False; continue
            got = {}
            for line in open(os.path.join(this, rel), encoding="utf-8", errors="replace"):
                m = re.match(r"(\S+) => (.*)$", line.rstrip("\n"))
                if m and m.group(1) not in got:
                    got[m.group(1)] = m.group(2)
            rows = [r for r in expected.get(name[:-8], []) if r[1] in ("DECISIVE", "EXPECT")]
            bad = [r[0] for r in rows if got.get(r[0], "NO ANSWER") != r[2]]
            if not rows:
                out.append("DIFFERENT %s (new: --expected names no DECISIVE or EXPECT row for snippet %s)" % (rel, name[:-8])); same = False
            elif bad:
                out.append("DIFFERENT %s (new: not as expected: %s)" % (rel, ",".join(bad))); same = False
            else:
                out.append("EQUAL %s (new: %d expected rows EQUAL; substitution 3)" % (rel, len(rows)))
            continue
        if rel not in ft or rel not in fe:
            out.append("DIFFERENT %s (only in %s)" % (rel, "this" if rel in ft else "earlier")); same = False; continue
        bt = open(os.path.join(this, rel), "rb").read()
        be = open(os.path.join(earlier, rel), "rb").read()
        note = ""
        if rel.startswith("snippets/"):
            be2 = be.replace(("dev-" + le).encode(), ("dev-" + lt).encode())
            note = " (substitution 1)" if be2 != be else ""
            be = be2
        if rel == "probes-b1.txt":
            lt_ = bt.split(b"\n", 1)
            le_ = be.split(b"\n", 1)
            l1 = le_[0].replace(("dev-" + le).encode(), ("dev-" + lt).encode()) if len(le_) == 2 else b""
            if len(lt_) == 2 and len(le_) == 2 and lt_[0].startswith(b"# folder ") and l1 == lt_[0]:
                be = lt_[0] + b"\n" + le_[1]
                note = " (substitution 2)"
            else:
                out.append("DIFFERENT %s (line 1 is not '# folder <path>' in both, or differs by more than the label)" % rel); same = False; continue
        if bt == be:
            out.append("EQUAL %s%s" % (rel, note))
        else:
            out.append("DIFFERENT %s" % rel); same = False
    out.append("DEVCMP %s" % ("EQUAL" if same else "DIFFERENT"))
    with open(a["--out"], "w", encoding="utf-8", newline="\n") as w:
        w.write("\n".join(out) + "\n")
    print(out[-1])
    sys.exit(0 if same else 1)


def hashes_bad(folder):
    hp = os.path.join(folder, "hashes.txt")
    if not os.path.isfile(hp):
        return "no hashes.txt"
    for line in open(hp, encoding="utf-8"):
        s, _, p = line.rstrip("\n").partition("  ")
        q = os.path.join(folder, p)
        if not os.path.isfile(q) or hashlib.sha256(open(q, "rb").read()).hexdigest() != s:
            return "%s is not at the sum its hashes.txt lists" % p
    return None


if __name__ == "__main__":
    main()
