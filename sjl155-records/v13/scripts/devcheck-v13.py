#!/usr/bin/env python3
"""devcheck-v13.py --dev <dev folder> --expected <expected.tsv> --out <c>-dev<k>-devcheck.txt
                   --b1-probes <B1_PROBES folder>|none
                   [--b1ref-list <list> --b1ref-order '<ids>' --b1ref-probes '<ids>' --commit-id <id> --ref <$REF/d>]
                   (python3 -I)

The reading of one development check (spec 5.1; RECOVERED report L115-119). The full argument list is the file's
first line (B-1c2 did not log it; departure 6). Reads the dev folder that run-step-v13.sh dev wrote: snippets/*.out.txt
(answers are lines "<id> => <value>"), probes-b1.txt (the B-1 probes' MATCH/DIFF), build-warnings.txt.

expected.tsv: "<id> TAB <kind> TAB <expected value> [TAB <snippet name>]" per row, kind DECISIVE (a decisive control,
read first), EXPECT (an expected row) or DIAG (recorded, never deciding); '#' lines are comments. The optional fourth
column names the snippet that answers the row (devcmp-v13.py's substitution 3 needs it for a snippet listed as new).

The dev folder is read only after its hashes.txt checks (rc 2 otherwise). --b1-probes names the B1_PROBES folder the
check ran with (spec 5.1: "B-1 probes MATCH"): probes-b1.txt must exist, with every probe of that folder's expected.tsv
MATCH and none DIFF; "none" says the check ran no B-1 probes (a missing probes-b1.txt is then expected).

Answer 105a (v13 fix 6; spec 5.1, 2.6 item 3, N-33): the five --b1ref-* options, --commit-id and --ref go together (all
or none; config B1REF_LIST, B1REF_COMMIT_ORDER, B1REF_PROBES, the candidate's commit id, and the retaken reference's step
d folder $REF/d). The list is read exactly as check-step-v13.py reads it at a commit's step d (read_b1ref_list and
b1ref_row are the same code; self-test 24i compares their text): its form checked (B1REF-REFUSED, rc 2, otherwise), the
commit id in the order (rc 2 otherwise). A probe of probes-b1.txt at a commit inside one of its `reference` rows is not
read against its manifest: its answer (escaped as rows.tsv writes it; no path normalisation, so a path in an answer reads
as a move) is compared with the reference's d|b1probe answer in --ref's rows.tsv (checked at its hashes.txt, rc 2
otherwise): equal, EQUAL and counted toward "b1 probes required" in place of a MATCH; any other answer, the reference
holding none, or the probe with no reading at all, NOT CLEAN (105a's "any other move stops", whatever the manifest
reads). Outside every `reference` row the manifest rule above applies, its DIFF line naming a `manifest` row when one
covers the commit. --ref must be the real $S/ref/d (no symbolic link), or a folder named d under $V13/selftest (the
self-test's fixtures); any other (the first taking's kept trees among them) is refused (B1REF-REF-REFUSED, rc 2). The list
needs --b1-probes with a folder (rc 2 with none). Without the options every B-1 probe must MATCH, as before (stricter).

Writes: the decisive controls first, each EQUAL or NOT EQUAL; every EXPECT row EQUAL or NOT EQUAL; the DIAG rows as
read; "b1 probes: <n> MATCH, <m> DIFF" (with the list: and the probes read against the reference); "exception lines:
<n>" (lines naming an unhandled exception in the snippet outputs); "build warnings: <n>"; then "Result: CLEAN" (every
DECISIVE and EXPECT row EQUAL, no DIFF, no move from the reference, no exception line, no build warning) or "Result: NOT
CLEAN". No window-1 rows (answer 89a). rc 0 for CLEAN, 1 for NOT CLEAN, 2 for usage or a refused input.
"""
import glob, hashlib, os, re, sys

EXC = re.compile(r"(Unhandled exception|Unhandled Exception|System\.[A-Za-z.]*Exception:)")
BASE_ARGS = {"--dev", "--expected", "--out", "--b1-probes"}
B1REF_ARGS = {"--b1ref-list", "--b1ref-order", "--b1ref-probes", "--commit-id", "--ref"}
# answer 105a's companion list, read as check-step-v13.py reads it (the same header, Usage, read_b1ref_list, b1ref_row)
B1REF_HEADER = ["probe", "from-commit", "to-commit", "read-against"]


class Usage(Exception):
    pass


def esc(s):
    return s.replace("\\", "\\\\").replace("\t", "\\t").replace("\n", "\\n").replace("\r", "\\r")


def refuse(text):
    sys.stderr.write(text + "\n")
    sys.exit(2)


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


def ref_d_ok(path):
    """--ref (answer 105a): the real $S/ref/d, with no symbolic link, or a folder named d strictly under $V13/selftest
    with no symbolic link below it (both derived from this script's own folder, as confine() derives its roots)."""
    v13 = os.path.dirname(os.path.dirname(os.path.realpath(__file__)))
    s = os.path.dirname(v13)
    if not os.path.isabs(path):
        return False
    lex, res = os.path.normpath(path), os.path.realpath(path)
    real_d = os.path.join(s, "ref", "d")
    if lex == os.path.normpath(real_d) and res == lex:  # s is a real path, so res == lex means no symbolic link below it
        return True
    st = os.path.join(v13, "selftest")
    rl, rr = os.path.normpath(st), os.path.realpath(st)
    return (lex.startswith(rl + os.sep) and len(lex) > len(rl) + 1 and res == os.path.join(rr, lex[len(rl) + 1:])
            and os.path.basename(lex) == "d")


def read_b1ref_list(path, order, probes):
    """Answer 105a's companion list (spec 2.6 item 3, N-33), its form checked exactly; any other form is refused (Usage).
    Returns {probe: [(from index, to index, read-against, where), ...]} over the commit order <order>."""
    ids = order.split()
    if not ids or len(set(ids)) != len(ids) or "*" in ids:
        raise Usage("the commit order %r is empty, repeats an id or holds '*'" % order)
    allowed = set(probes.split())
    if not allowed:
        raise Usage("no probe may take a reference row (--b1ref-probes is empty)")
    rows, header, out = [], None, {}
    for n, line in enumerate(open(path, encoding="utf-8"), start=1):
        line = line.rstrip("\n")
        if not line.strip() or line.startswith("#"):
            continue
        f = line.split("\t")
        if header is None:
            if f != B1REF_HEADER:
                raise Usage("%s:%d: the header is not %s" % (path, n, "<TAB>".join(B1REF_HEADER)))
            header = f
            continue
        rows.append((n, f))
    if header is None or not rows:
        raise Usage("%s: no header or no data row (answer 105a's list names its two probes)" % path)
    nref = 0
    for n, f in rows:
        where = "%s:%d" % (os.path.basename(path), n)
        if len(f) != 4:
            raise Usage("%s: %d fields, 4 expected" % (where, len(f)))
        p, fr, to, rd = f
        bad = []
        if not re.match(r"^[A-Za-z0-9][A-Za-z0-9._-]*$", p):
            bad.append("probe %r is not a probe id" % p)
        if fr not in ids:
            bad.append("from-commit %r is not in the commit order (%s)" % (fr, order))
        if to != "*" and to not in ids:
            bad.append("to-commit %r is neither '*' nor in the commit order (%s)" % (to, order))
        if rd not in ("reference", "manifest"):
            bad.append("read-against %r is not reference or manifest" % rd)
        if rd == "reference" and p not in allowed:
            bad.append("probe %r may not be read against the reference (answer 105a names %s only)" % (p, " and ".join(sorted(allowed))))
        if not bad:
            a, b = ids.index(fr), (len(ids) - 1 if to == "*" else ids.index(to))
            if a > b:
                bad.append("from-commit %s comes after to-commit %s" % (fr, to))
            for a0, b0, _, w0 in out.get(p, []):
                if a <= b0 and a0 <= b:
                    bad.append("its range %s..%s overlaps the row at %s" % (fr, to, w0))
        if bad:
            raise Usage("%s: %s" % (where, "; ".join(bad)))
        out.setdefault(p, []).append((a, b, rd, where))
        nref += rd == "reference"
    if not nref:
        raise Usage("%s: no row reads a probe against the reference (answer 105a's list has at least one)" % path)
    return out


def b1ref_row(b1ref, ids, probe, cid):
    """The list row whose range holds commit <cid> for <probe>, or None."""
    i = ids.index(cid)
    for a, b, rd, where in b1ref.get(probe, []):
        if a <= i <= b:
            return rd, where
    return None


def ref_rows(folder):
    """{key: answer} of <folder>/rows.tsv, read only at the sum its hashes.txt lists (as check-step's load_rows)."""
    rp, hp = os.path.join(folder, "rows.tsv"), os.path.join(folder, "hashes.txt")
    if not os.path.isfile(rp) or not os.path.isfile(hp):
        refuse("devcheck-v13.py: %s: no rows.tsv or no hashes.txt (--ref, answer 105a)" % folder)
    want = None
    for line in open(hp, encoding="utf-8"):
        s, _, p = line.rstrip("\n").partition("  ")
        if p in ("./rows.tsv", "rows.tsv"):
            want = s
    if want is None or want != hashlib.sha256(open(rp, "rb").read()).hexdigest():
        refuse("devcheck-v13.py: %s/rows.tsv is not at the sum its hashes.txt lists (--ref, answer 105a)" % folder)
    rows = {}
    for line in open(rp, encoding="utf-8"):
        f = line.rstrip("\n").split("\t")
        rows[f[0]] = f[1] if len(f) > 1 else ""
    return rows


def main():
    a = dict(zip(sys.argv[1::2], sys.argv[2::2]))
    if len(sys.argv) % 2 != 1 or len(a) * 2 != len(sys.argv) - 1 or set(a) not in (BASE_ARGS, BASE_ARGS | B1REF_ARGS):
        refuse(__doc__)
    confine(a["--out"], "--out")
    b1ref, ids, cid, refd = None, [], None, None
    if "--b1ref-list" in a:  # answer 105a (v13 fix 6)
        if a["--b1-probes"] == "none":
            refuse("B1REF-REFUSED --b1ref-list reads the B-1 probes, and --b1-probes none runs none")
        try:
            b1ref = read_b1ref_list(a["--b1ref-list"], a["--b1ref-order"], a["--b1ref-probes"])
        except (Usage, OSError, UnicodeDecodeError) as e:
            refuse("B1REF-REFUSED %s" % e)
        ids, cid = a["--b1ref-order"].split(), a["--commit-id"]
        if cid not in ids:
            refuse("B1REF-REFUSED --commit-id %r is not in the commit order (%s): the list cannot place it" % (cid, a["--b1ref-order"]))
        if not ref_d_ok(a["--ref"]):
            refuse("B1REF-REF-REFUSED --ref '%s': answer 105a reads the retaken reference's step d, the real $S/ref/d (or a "
                   "self-test fixture folder named d under $V13/selftest); no other folder, the first taking's kept trees "
                   "included" % a["--ref"])
        refd = ref_rows(a["--ref"])
    dev = a["--dev"]
    bad = hashes_bad(dev)
    if bad:
        refuse("devcheck-v13.py: %s: %s" % (dev, bad))
    answers, exc = {}, []
    for f in sorted(glob.glob(os.path.join(dev, "snippets", "*.out.txt"))):
        for n, line in enumerate(open(f, encoding="utf-8", errors="replace"), start=1):
            line = line.rstrip("\n")
            m = re.match(r"(\S+) => (.*)$", line)
            if m and m.group(1) not in answers:
                answers[m.group(1)] = m.group(2)
            if EXC.search(line):
                exc.append("%s:%d: %s" % (os.path.basename(f), n, line[:200]))
    rows = []
    for line in open(a["--expected"], encoding="utf-8"):
        if not line.strip() or line.startswith("#"):
            continue
        f = line.rstrip("\n").split("\t")
        if len(f) not in (3, 4) or f[1] not in ("DECISIVE", "EXPECT", "DIAG"):
            refuse("devcheck-v13.py: bad expected row %r" % line)
        rows.append(f[:3])
    out = ["# devcheck-v13.py " + " ".join(sys.argv[1:]), "# dev folder %s" % dev]
    if b1ref is not None:
        out.append("# b1ref-list=%s %s probes=%s; ref=%s/rows.tsv %s; commit %s (answer 105a, read as check-step reads it at step d)" % (
            a["--b1ref-list"], hashlib.sha256(open(a["--b1ref-list"], "rb").read()).hexdigest(), ",".join(sorted(b1ref)), a["--ref"],
            hashlib.sha256(open(os.path.join(a["--ref"], "rows.tsv"), "rb").read()).hexdigest(), cid))
    clean = True
    for kind in ("DECISIVE", "EXPECT"):
        for i, k, e in [r for r in rows if r[1] == kind]:
            got = answers.get(i, "NO ANSWER")
            eq = got == e
            clean &= eq
            out.append("%s %s %s (expected %s, read %s)" % (kind, i, "EQUAL" if eq else "NOT EQUAL", e, got))
    for i, k, e in [r for r in rows if r[1] == "DIAG"]:
        out.append("DIAG %s read %s (design's reading %s; recorded, not deciding)" % (i, answers.get(i, "NO ANSWER"), e))
    match = diff = refeq = refbad = 0
    seen = set()
    pb = os.path.join(dev, "probes-b1.txt")
    if os.path.isfile(pb):
        for line in open(pb, encoding="utf-8"):
            f = line.rstrip("\n").split("\t")
            if len(f) == 4 and f[3] in ("MATCH", "DIFF"):
                seen.add(f[0])
                row = b1ref_row(b1ref, ids, f[0], cid) if b1ref is not None else None
                if row and row[0] == "reference":  # answer 105a: read against the retaken reference's answer
                    x0, y0 = refd.get("d|b1probe|%s" % f[0]), esc(f[1])
                    if x0 is None:
                        refbad += 1
                        out.append("b1 probe %s NOT CLEAN: answer 105a reads it against the reference (%s; commit %s), but %s/rows.tsv has no answer for it (read %s)" % (
                            f[0], row[1], cid, a["--ref"], y0))
                    elif x0 == y0:
                        refeq += 1
                        out.append("b1 probe %s EQUAL to the reference (105a; %s; commit %s): read %s, reference %s; manifest %s reads %s" % (
                            f[0], row[1], cid, y0, x0, esc(f[2]), f[3]))
                    else:
                        refbad += 1
                        out.append("b1 probe %s NOT CLEAN: a move from the reference (105a; %s; commit %s): read %s, reference %s; manifest %s reads %s" % (
                            f[0], row[1], cid, y0, x0, esc(f[2]), f[3]))
                    continue
                match += f[3] == "MATCH"
                diff += f[3] == "DIFF"
                if f[3] == "DIFF":
                    via = "; answer 105a's list reads it against the manifest at commit %s (%s)" % (cid, row[1]) if row else ""
                    out.append("b1 probe %s DIFF (read %s, expected %s%s)" % (f[0], f[1], f[2], via))
        if b1ref is not None:
            for p in sorted(b1ref):  # a probe 105a reads against the reference with no reading at all
                row = b1ref_row(b1ref, ids, p, cid)
                if row and row[0] == "reference" and p not in seen:
                    refbad += 1
                    out.append("b1 probe %s NOT CLEAN: answer 105a reads it against the reference (%s; commit %s), but probes-b1.txt gives it no MATCH/DIFF reading" % (
                        p, row[1], cid))
        out.append("b1 probes: %d MATCH, %d DIFF%s" % (match, diff, "" if b1ref is None else
                   "; read against the reference (105a): %d EQUAL, %d not" % (refeq, refbad)))
    else:
        out.append("b1 probes: none run (no probes-b1.txt)")
        if b1ref is not None:
            refbad += 1
            out.append("b1 probes: answer 105a's list given, but no probes-b1.txt: NOT CLEAN")
    clean &= diff == 0 and refbad == 0
    if a["--b1-probes"] != "none":
        want = sum(1 for l in open(os.path.join(a["--b1-probes"], "expected.tsv"), encoding="utf-8")
                   if l.strip() and not l.startswith("#") and l.split("\t")[0] != "id")
        ok = os.path.isfile(pb) and match + refeq == want and diff == 0 and refbad == 0
        out.append("b1 probes required: %d in %s, %d MATCH%s: %s" % (want, a["--b1-probes"], match,
                   "" if b1ref is None else " and %d EQUAL to the reference (105a)" % refeq, "OK" if ok else "NOT CLEAN"))
        clean &= ok
    out.append("exception lines: %d" % len(exc))
    out.extend("  " + e for e in exc)
    clean &= not exc
    bw = os.path.join(dev, "build-warnings.txt")
    nw = sum(1 for l in open(bw, encoding="utf-8") if l.strip()) if os.path.isfile(bw) else -1
    out.append("build warnings: %s" % (nw if nw >= 0 else "no build-warnings.txt"))
    clean &= nw == 0
    out.append("Result: %s" % ("CLEAN" if clean else "NOT CLEAN"))
    with open(a["--out"], "w", encoding="utf-8", newline="\n") as w:
        w.write("\n".join(out) + "\n")
    print(out[-1])
    sys.exit(0 if clean else 1)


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
