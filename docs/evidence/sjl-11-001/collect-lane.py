#!/usr/bin/env python3
"""Part B of decision-rule.md, as decision-rule-revised-2026-11-19.md revises it: the regular expressions of this engine
before and after SJL-11.5, on a controlled lane, into measurement-<lane>/.

    python -X utf8 docs/evidence/sjl-11-001/collect-lane.py --lane win-x64-r7-5800x --base-tree <arm B's checkout> \
        --after-tree <arm A's checkout> --scratch <a scratch folder> [--check-only]

The protocol, what it refuses and what it writes are lanes/benchmark_lane.py's.

Arm B is the base commit and arm A the merge. The revision's condition on arm A's Program.cs is checked first: it is the
inputs commit's without the --regex-tiering block, and nothing else. "The process's culture invariant" is had by
DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1 for every child, the one way that holds on Windows, and is read back from the
configuration both arms print.
"""

import sys
from pathlib import Path

sys.dont_write_bytecode = True
sys.path.insert(0, str(Path(__file__).resolve().parents[1] / "lanes"))
import benchmark_lane as lane  # noqa: E402

PROGRAM = lane.BENCH + "/Program.cs"
INPUTS = "24fe7cba2dadbadb5917cf20e6c884d1ddabec85"
TIERING = """        if (args.Length == 1 && args[0] == "--regex-tiering")
        {
            RegexTieringMetrics.Write();
            return;
        }

"""


def check(run: lane.Lane) -> list[tuple[str, bool]]:
    inputs = run.show("A", PROGRAM, INPUTS)
    benchmarks = lane.BENCH + "/RegExpBenchmarks.cs"
    return [
        ("arm A's first parent is arm B", run.git("A", "rev-parse", "HEAD^1") == run.git("B", "rev-parse", "HEAD")),
        ("RegExpBenchmarks.cs is the inputs commit's", run.blob("A", benchmarks) == run.blob("A", benchmarks, INPUTS)),
        ("arm B's Program.cs is the inputs commit's", run.blob("B", PROGRAM) == run.blob("A", PROGRAM, INPUTS)),
        ("arm A's Program.cs is the inputs commit's without the --regex-tiering block",
         inputs.count(TIERING) == 1 and run.show("A", PROGRAM) == inputs.replace(TIERING, "")),
    ]


sys.exit(lane.main(lane.Part(
    bundle="sjl-11-001",
    base="5429c4065e8b273e5c7965598b8a2f5490a8ad98",
    after="b2b226cd3158f0b7d990a3f4fecbe75b259b4fa1",
    benchmarks="RegExpBenchmarks",
    answers="--regexp-answers",
    measured=("Scan", "Captures", "Replace", "Split", "Unicode", "Backtrack"),
    check=check,
    environment={"DOTNET_SYSTEM_GLOBALIZATION_INVARIANT": "1"},
    configuration=lambda found: [("the culture is invariant", found.get("currentCulture") == "invariant")])))
