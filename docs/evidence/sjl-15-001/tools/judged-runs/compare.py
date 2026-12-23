#!/usr/bin/env python3
"""Compares two local runs of run.sh for parts D and E of bundle sjl-15-001's rule. Written on 2026-12-23, before any judged run. It lists
every difference, decides no class and declares nothing met.

    python3 -I docs/evidence/sjl-15-001/tools/judged-runs/compare.py D <base folder> <after folder> <out.tsv>
    python3 -I docs/evidence/sjl-15-001/tools/judged-runs/compare.py E <base folder> <after folder> <out.tsv> [<control folder>]

D reads the .trx files: per test (class, method and arguments), the outcome at each commit. A test only one commit has is listed as
"gone" or "new". E reads the vectors' reports: per vector of the semantics area, the verdict at each commit, and every vector that is neither
"match" nor "classified-divergence" after. With a control folder, the vector the control turned round must be a "difference" there.
"""

import gzip
import sys
import xml.etree.ElementTree as ET
from pathlib import Path

CONTROL = "semantics/named-evaluation/ne1/0001"


def tests(folder: Path) -> dict[str, str]:
    space = {"t": "http://microsoft.com/schemas/VisualStudio/TeamTest/2010"}
    found: dict[str, str] = {}
    for report in sorted(folder.glob("*.trx")):
        root = ET.parse(report).getroot()
        for result in root.iterfind(".//t:UnitTestResult", space):
            name = result.get("testName", "")
            # Two cases of one theory may print the same arguments.
            number = 1 + sum(key == name or key.startswith(name + " #") for key in found)
            found[name if number == 1 else f"{name} #{number}"] = result.get("outcome", "")
    return found


def vectors(folder: Path) -> dict[str, str]:
    with gzip.open(folder / "vectors.tsv.gz", "rt", encoding="utf-8") as stream:
        lines = [line.rstrip("\n").split("\t") for line in stream if not line.startswith("#")]
    names = lines[0]
    rows = (dict(zip(names, line)) for line in lines[1:])
    return {row["id"]: row["verdict"] for row in rows if row["id"].startswith("semantics/")}


def main() -> int:
    part, base, after, out = sys.argv[1], Path(sys.argv[2]), Path(sys.argv[3]), Path(sys.argv[4])
    read = {"D": tests, "E": vectors}[part]
    before, now = read(base), read(after)
    good = {"Passed"} if part == "D" else {"match", "classified-divergence"}
    lines = []
    for name in sorted(before.keys() | now.keys()):
        old, new = before.get(name, "-"), now.get(name, "-")
        kind = "gone" if new == "-" else "new" if old == "-" else "changed" if old != new else ""
        if kind or old not in good or new not in good:
            lines.append(f"{kind or 'the same'}\t{name}\t{old}\t{new}")
    out.write_text("kind\tname\tbase\tafter\n" + "".join(line + "\n" for line in lines), encoding="utf-8", newline="\n")
    print(f"part {part}: {len(before)} at the base, {len(now)} after; not good at the base {sum(v not in good for v in before.values())}, "
          f"after {sum(v not in good for v in now.values())}; {len(lines)} line(s) listed")
    if not before or not now:
        print("a run is empty")
        return 2
    if part == "E" and len(sys.argv) > 5:
        reported = vectors(Path(sys.argv[5])).get(CONTROL) == "difference"
        print(f"the control is reported: {reported}")
        return 0 if reported else 1
    return 0


if __name__ == "__main__":
    sys.exit(main())
