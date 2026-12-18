#!/usr/bin/env python3
"""devcheck-v13.py --dev <dev folder> --expected <expected.tsv> --out <c>-dev<k>-devcheck.txt   (python3 -I)

The reading of one development check (spec 5.1; RECOVERED report L115-119). The full argument list is the file's
first line (B-1c2 did not log it; departure 6). Reads the dev folder that run-step-v13.sh dev wrote: snippets/*.out.txt
(answers are lines "<id> => <value>"), probes-b1.txt (the B-1 probes' MATCH/DIFF), build-warnings.txt.

expected.tsv: "<id> TAB <kind> TAB <expected value>" per row, kind DECISIVE (a decisive control, read first), EXPECT
(an expected row) or DIAG (recorded, never deciding); '#' lines are comments.

Writes: the decisive controls first, each EQUAL or NOT EQUAL; every EXPECT row EQUAL or NOT EQUAL; the DIAG rows as
read; "b1 probes: <n> MATCH, <m> DIFF"; "exception lines: <n>" (lines naming an unhandled exception in the snippet
outputs); "build warnings: <n>"; then "Result: CLEAN" (every DECISIVE and EXPECT row EQUAL, no DIFF, no exception line,
no build warning) or "Result: NOT CLEAN". No window-1 rows (answer 89a). rc 0 for CLEAN, 1 for NOT CLEAN, 2 for usage.
"""
import glob, os, re, sys

EXC = re.compile(r"(Unhandled exception|Unhandled Exception|System\.[A-Za-z.]*Exception:)")


def main():
    a = dict(zip(sys.argv[1::2], sys.argv[2::2]))
    if set(a) != {"--dev", "--expected", "--out"}:
        sys.exit(__doc__)
    dev = a["--dev"]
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
        if len(f) != 3 or f[1] not in ("DECISIVE", "EXPECT", "DIAG"):
            sys.exit("devcheck-v13.py: bad expected row %r" % line)
        rows.append(f)
    out = ["# devcheck-v13.py " + " ".join(sys.argv[1:]), "# dev folder %s" % dev]
    clean = True
    for kind in ("DECISIVE", "EXPECT"):
        for i, k, e in [r for r in rows if r[1] == kind]:
            got = answers.get(i, "NO ANSWER")
            eq = got == e
            clean &= eq
            out.append("%s %s %s (expected %s, read %s)" % (kind, i, "EQUAL" if eq else "NOT EQUAL", e, got))
    for i, k, e in [r for r in rows if r[1] == "DIAG"]:
        out.append("DIAG %s read %s (design's reading %s; recorded, not deciding)" % (i, answers.get(i, "NO ANSWER"), e))
    match = diff = 0
    pb = os.path.join(dev, "probes-b1.txt")
    if os.path.isfile(pb):
        for line in open(pb, encoding="utf-8"):
            f = line.rstrip("\n").split("\t")
            if len(f) == 4 and f[3] in ("MATCH", "DIFF"):
                match += f[3] == "MATCH"
                diff += f[3] == "DIFF"
                if f[3] == "DIFF":
                    out.append("b1 probe %s DIFF (read %s, expected %s)" % (f[0], f[1], f[2]))
        out.append("b1 probes: %d MATCH, %d DIFF" % (match, diff))
    else:
        out.append("b1 probes: none run (no probes-b1.txt)")
    clean &= diff == 0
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


if __name__ == "__main__":
    main()
