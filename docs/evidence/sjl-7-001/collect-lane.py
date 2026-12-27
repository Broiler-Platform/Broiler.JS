#!/usr/bin/env python3
"""Part B of decision-rule.md, as decision-rule-revised-2026-12-27.md revises it: normalization, casing and identifier scanning of this engine before and after they moved
onto Broiler.Unicode, on a controlled lane, into measurement-<lane>/. The void run in measurement/ is not touched.

    python -X utf8 docs/evidence/sjl-7-001/collect-lane.py --lane win-x64-r7-5800x --base-tree <arm B's checkout> \
        --after-tree <arm A's checkout> --scratch <a scratch folder> [--check-only]

The protocol, what it refuses and what it writes are lanes/benchmark_lane.py's.

Arm B is the rule's commit. Arm A is the code current on 2026-12-27, by the owner's answer, and not the cut-over the void
run measured. Its workloads and BenchmarkConfiguration.cs are the rule commit's; its Program.cs is its own, and is checked
to differ from the rule commit's by the three edits of SJL-11 the revision names, and nothing else.
"""

import os
import sys
from pathlib import Path

sys.dont_write_bytecode = True
sys.path.insert(0, str(Path(__file__).resolve().parents[1] / "lanes"))
import benchmark_lane as lane  # noqa: E402

PROGRAM = lane.BENCH + "/Program.cs"

TIERING = """        if (args.Length == 1 && args[0] == "--regex-tiering")
        {
            RegexTieringMetrics.Write();
            return;
        }

"""
ENTRY = """        BenchmarkSwitcher
"""
REGEXP_ANSWERS = """        if (args.Length == 1 && args[0] == "--regexp-answers")
        {
            RegExpBenchmarks.WriteAnswers();
            return;
        }

"""
UNICODE_TYPE = """                typeof(UnicodeBenchmarks),
"""
REGEXP_TYPE = """                typeof(RegExpBenchmarks),
"""

# The rule has the host's own globalization data loaded: under invariant globalization arm B's locale casing throws.
os.environ.pop("DOTNET_SYSTEM_GLOBALIZATION_INVARIANT", None)


def check(run: lane.Lane) -> list[tuple[str, bool]]:
    rule = run.show("B", PROGRAM)
    expected = (rule.replace(TIERING, "").replace(ENTRY, REGEXP_ANSWERS + ENTRY)
                .replace(UNICODE_TYPE, UNICODE_TYPE + REGEXP_TYPE))
    return [
        ("arm A descends from arm B", run.git("A", "merge-base", run.part.base, "HEAD") == run.part.base),
        ("arm A's Program.cs is the rule commit's but for the revision's three edits",
         all(rule.count(text) == 1 for text in (TIERING, ENTRY, UNICODE_TYPE)) and run.show("A", PROGRAM) == expected),
    ]


sys.exit(lane.main(lane.Part(
    bundle="sjl-7-001",
    base="3916bd2b13f672239ae7a0e1498f98aff0c2f10d",
    after="4b8e7bcd6d428c6dbf93b53a7cc8b383ae56dc42",
    benchmarks="UnicodeBenchmarks",
    answers="--unicode-answers",
    measured=("Normalize", "Casing", "Identifiers"),
    check=check,
    configuration=lambda found: [
        ("globalization is not invariant", found.get("globalizationInvariantVariable") == ""),
        ("the host's globalization data answers", (found.get("hostTurkicUpperOfI"), found.get("hostNfcLengthOfDecomposedE")) == ("0130", "1"))])))
