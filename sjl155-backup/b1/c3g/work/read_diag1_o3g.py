"""read_diag1_o3g.py <diag-1 folder> <c3f-g c rows.tsv> <out reading .md>

RB-30 (commit 3g), answer 158a: the reading of c3g-diag-1, the one filtered Broiler.JavaScript.Compiler.Tests run over
DeferralPopulationTests, CaptureLayoutTests and FreeNameScanTests on the candidate o3g's build (design-3g 7.3).

Each trx result is read as check-step-v13.py reads a step-c trx (read_trx, trx_rows: the testName attribute, its
outcomes kept as a sorted list, the key 'c|<project>|<testName>'; the ResultSummary counters' total must equal the
number of results). The expected rows are the 52 'c|Broiler.JavaScript.Compiler.Tests|<FQN>' keys of
b1/c3f-g/c/rows.tsv whose FQN is in one of the three classes (18 + 11 + 23, each "['Passed']"). Any missing, extra or
non-Passed row is a design revision before any gated step (158a). The reading is written with open mode 'x'.
Exit 0 when the 52 rows are all present, none extra, every one "['Passed']"; 1 otherwise (the reading is still
written); 2 on a malformed input.
"""
import glob
import hashlib
import os
import sys
import xml.etree.ElementTree as ET

TRX_NS = "{http://microsoft.com/schemas/VisualStudio/TeamTest/2010}"
PROJECT = "Broiler.JavaScript.Compiler.Tests"
CLASSES = (("DeferralPopulationTests", 18), ("CaptureLayoutTests", 11), ("FreeNameScanTests", 23))
ROWS_SHA = "94df923a6f4b35795aa5f7bd189b8d4fa2a994143291a8f79e45e7c47a5ecd8b"
CANDIDATE = "0d4460883911a0fed2708ecb2187071aa5168d23"


def sha(path):
    with open(path, "rb") as f:
        return hashlib.sha256(f.read()).hexdigest()


def class_of(key):
    prefix = "c|%s|%s." % (PROJECT, PROJECT)
    if not key.startswith(prefix):
        return None
    rest = key[len(prefix):]
    for name, _ in CLASSES:
        if rest.startswith(name + "."):
            return name
    return None


def main():
    if len(sys.argv) != 4:
        print(__doc__)
        return 2
    folder, rows_path, out_path = sys.argv[1:4]
    assert sha(rows_path) == ROWS_SHA, "rows.tsv sum"
    archive = open(os.path.join(folder, "archive.txt"), encoding="utf-8").read()
    assert ("commit %s\n" % CANDIDATE) in archive, "archive.txt does not name o3g"

    expected = {}
    with open(rows_path, encoding="utf-8") as f:
        for line in f:
            fields = line.rstrip("\n").split("\t")
            if class_of(fields[0]) is not None:
                expected[fields[0]] = fields[1]
    for name, n in CLASSES:
        got = sum(1 for k in expected if class_of(k) == name)
        assert got == n, (name, got)
    assert len(expected) == 52 and all(v == "['Passed']" for v in expected.values())

    trx_files = sorted(glob.glob(os.path.join(folder, "trx", "*.trx")))
    assert [os.path.basename(p) for p in trx_files] == [PROJECT + ".trx"], trx_files
    trx = trx_files[0]
    root = ET.parse(trx).getroot()
    results = []
    for r in root.iter(TRX_NS + "UnitTestResult"):
        results.append((r.get("testName", ""), r.get("outcome", ""), r.get("duration", "")))
    counters = root.find("%sResultSummary/%sCounters" % (TRX_NS, TRX_NS))
    total = counters.get("total") if counters is not None else None
    assert total is not None and int(total) == len(results), (total, len(results))
    acc, dur = {}, {}
    for name, outcome, duration in results:
        key = "c|%s|%s" % (PROJECT, name)
        acc.setdefault(key, []).append(outcome)
        dur.setdefault(key, []).append(duration)
    found = {k: repr(sorted(v)) for k, v in acc.items()}

    missing = sorted(k for k in expected if k not in found)
    extra = sorted(k for k in found if k not in expected)
    differ = sorted(k for k in expected if k in found and found[k] != expected[k])
    ok = not missing and not extra and not differ

    lines = []
    lines.append("# c3g-diag-1 reading (RB-30, commit 3g, answer 158a; design-3g 7.3)")
    lines.append("")
    lines.append("- candidate: o3g %s (diag-1/archive.txt)" % CANDIDATE)
    lines.append("- trx: diag-1/trx/%s sha256 %s; %d results, counters total %s"
                 % (os.path.basename(trx), sha(trx), len(results), total))
    lines.append("- expected: b1/c3f-g/c/rows.tsv sha256 %s, its %d keys in the three classes (%s)"
                 % (ROWS_SHA, len(expected), ", ".join("%s %d" % c for c in CLASSES)))
    lines.append("- read as check-step-v13.py reads a step-c trx: key 'c|<project>|<testName>', outcomes as a sorted list")
    lines.append("")
    lines.append("| # | class | test (testName after the class) | c3f-g step c | c3g-diag-1 | duration | equal |")
    lines.append("|---|---|---|---|---|---|---|")
    n = 0
    for name, _ in CLASSES:
        for k in sorted(k for k in expected if class_of(k) == name):
            n += 1
            short = k.split("|", 2)[2][len(PROJECT) + 1 + len(name) + 1:].replace("|", "\\|")
            lines.append("| %d | %s | %s | %s | %s | %s | %s |" % (
                n, name, short, expected[k], found.get(k, "missing"), ",".join(dur.get(k, ["-"])),
                "yes" if found.get(k) == expected[k] else "NO"))
    lines.append("")
    lines.append("- missing rows: %d%s" % (len(missing), "".join("\n  - " + k for k in missing)))
    lines.append("- extra rows: %d%s" % (len(extra), "".join("\n  - " + k for k in extra)))
    lines.append("- rows with another outcome list: %d%s"
                 % (len(differ), "".join("\n  - %s %s" % (k, found[k]) for k in differ)))
    lines.append("")
    if ok:
        lines.append("RESULT: AS PREDICTED. 52 of 52 rows present, 0 extra, every one ['Passed'], equal to the 52 "
                     "rows of b1/c3f-g/c/rows.tsv (18 + 11 + 23). No design revision under 158a.")
    else:
        lines.append("RESULT: NOT AS PREDICTED. A missing, extra or non-Passed row is a design revision before any "
                     "gated step (158a); with the diag budget spent this is a STOP.")
    with open(out_path, "x", encoding="utf-8") as f:
        f.write("\n".join(lines) + "\n")
    print("rows expected %d found %d missing %d extra %d differ %d -> %s"
          % (len(expected), len(found), len(missing), len(extra), len(differ), "OK" if ok else "NOT OK"))
    return 0 if ok else 1


if __name__ == "__main__":
    sys.exit(main())
