#!/usr/bin/env python3
"""Part B of decision-rule.md: normalization, casing and identifier scanning of this engine before and after they moved
onto Broiler.Unicode, on a controlled lane, into measurement-<lane>/. The void run in measurement/ is not touched.

    python -X utf8 docs/evidence/sjl-7-001/collect-lane.py --lane win-x64-r7-5800x --base-tree <arm B's checkout> \
        --after-tree <arm A's checkout> --scratch <a scratch folder> [--check-only]

The protocol, what it refuses and what it writes are lanes/benchmark_lane.py's.

Arm B is the rule's commit. Arm A is the merge that moved this engine onto Broiler.Unicode 0.1.0-preview.5, the first
code after the owner made its algorithms faster, and not the cut-over the void run measured. There the workloads,
Program.cs and BenchmarkConfiguration.cs are still the rule commit's, as the rule asks of arm A.
"""

import os
import sys
from pathlib import Path

sys.dont_write_bytecode = True
sys.path.insert(0, str(Path(__file__).resolve().parents[1] / "lanes"))
import benchmark_lane as lane  # noqa: E402

PROGRAM = lane.BENCH + "/Program.cs"

# The rule has the host's own globalization data loaded: under invariant globalization arm B's locale casing throws.
os.environ.pop("DOTNET_SYSTEM_GLOBALIZATION_INVARIANT", None)


def check(run: lane.Lane) -> list[tuple[str, bool]]:
    return [
        ("arm A descends from arm B", run.git("A", "merge-base", run.part.base, "HEAD") == run.part.base),
        ("Program.cs is one file at both arms", run.blob("A", PROGRAM) == run.blob("B", PROGRAM)),
    ]


sys.exit(lane.main(lane.Part(
    bundle="sjl-7-001",
    base="3916bd2b13f672239ae7a0e1498f98aff0c2f10d",
    after="6563786ed18ee0f86f8c2ca94f969ccbc11387f0",
    benchmarks="UnicodeBenchmarks",
    answers="--unicode-answers",
    measured=("Normalize", "Casing", "Identifiers"),
    check=check,
    configuration=lambda found: [
        ("globalization is not invariant", found.get("globalizationInvariantVariable") == ""),
        ("the host's globalization data answers", (found.get("hostTurkicUpperOfI"), found.get("hostNfcLengthOfDecomposedE")) == ("0130", "1"))])))
