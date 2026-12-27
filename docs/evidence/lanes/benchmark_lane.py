"""A BenchmarkDotNet measurement of two commits on a controlled lane. sjl-7-001 and sjl-11-001 each give it their arms.

The protocol is the one bundle sjl-3-001's judged part B was taken with (its collect-lane.py, at 18345e2b), which both
rules state in the same words but for the workloads and the culture:
  * arms B, A and A-again, A-again being A's build under another name; each repetition runs each arm once, in an order
    that rotates by repetition;
  * one run is one launch of the benchmark executable with --filter on the bundle's class, the baseline profile and a
    build timeout of 1,800 s; every repetition is kept;
  * before and after every run the arm prints its answers and its configuration, each set against arm B's first;
  * Q is the median over an arm's runs of BenchmarkDotNet's median; N = |Q(A) - Q(A-again)|; D = Q(A) - Q(B).
It judges nothing. It refuses arms that are not the rule's, deletes nothing under the bundle, and writes the manifest,
read-only, before the first run. --check-only takes every refusal, builds both arms, compares their answers and stops.
"""

from __future__ import annotations

import argparse
import datetime
import gzip
import hashlib
import json
import os
import platform
import shutil
import statistics
import subprocess
import sys
from dataclasses import dataclass, field
from pathlib import Path
from typing import Callable

EVIDENCE = Path(__file__).resolve().parents[1]
BENCH = "Broiler.JS/benchmarks/Broiler.JavaScript.Engine.Benchmarks"
DLL = BENCH + "/bin/Release/net10.0/Broiler.JavaScript.Engine.Benchmarks.dll"
ARMS = ["B", "A", "A-again"]
BUILD_PROCESSES = ("dotnet", "vbcscompiler", "msbuild", "testhost")

# The window snapshot sjl-3-001's collect-lane.py takes on a Windows lane, unchanged. It reads only.
WINDOW = r"""
$ErrorActionPreference = 'Continue'
$a = @{}; foreach ($p in Get-Process) { if ($null -ne $p.CPU) { $a[$p.Id] = $p.CPU } }
Start-Sleep -Seconds 10
$b = Get-Process
"processes: $($b.Count)"
"CPU load % (Win32_Processor.LoadPercentage): $((Get-CimInstance Win32_Processor).LoadPercentage)"
"available memory MiB: $([int]((Get-CimInstance Win32_OperatingSystem).FreePhysicalMemory / 1024))"
"current culture: $((Get-Culture).Name)"
"processes that used more than 1 % of one logical processor over a 10 s sample (CPU seconds):"
foreach ($p in ($b | Sort-Object Name)) {
    if ($null -ne $p.CPU -and $a.ContainsKey($p.Id)) {
        $d = $p.CPU - $a[$p.Id]
        if ($d -gt 0.1) { '  {0,-32} {1,8:N2}' -f $p.Name, $d }
    }
}
".NET build processes (dotnet, VBCSCompiler, MSBuild, testhost):"
$n = 0
foreach ($p in Get-CimInstance Win32_Process) {
    if ($p.Name -match '^(dotnet|VBCSCompiler|MSBuild|testhost)') {
        $c = [string]$p.CommandLine
        "  pid $($p.ProcessId) $($p.Name) $($c.Substring(0, [Math]::Min(200, $c.Length)))"; $n++
    }
}
if ($n -eq 0) { '  none' }
"""


@dataclass
class Part:
    """What a bundle's rule fixes."""

    bundle: str
    base: str
    after: str
    benchmarks: str                                 # the benchmark class, and its file
    answers: str                                    # the argument that prints the answers
    measured: tuple[str, ...]                       # each has a control named <workload>Control
    check: Callable[["Lane"], list[tuple[str, bool]]]        # the arms' identity
    environment: dict[str, str] = field(default_factory=dict)
    configuration: Callable[[dict], list[tuple[str, bool]]] = lambda _: []


def utc() -> str:
    return datetime.datetime.now(datetime.timezone.utc).strftime("%Y-%m-%dT%H:%M:%SZ")


def sha256(path: Path) -> str:
    return hashlib.sha256(path.read_bytes()).hexdigest()


def execute(arguments: list[str], **more) -> subprocess.CompletedProcess:
    # A console that is not UTF-8 must not fail a collection.
    return subprocess.run(arguments, capture_output=True, text=True, encoding="utf-8", errors="backslashreplace", **more)


class Lane:
    def __init__(self, part: Part, args: argparse.Namespace) -> None:
        self.part, self.args = part, args
        self.trees = {"B": Path(args.base_tree).resolve(), "A": Path(args.after_tree).resolve()}
        self.trees["A-again"] = self.trees["A"]
        self.record = EVIDENCE / "lanes" / args.lane
        self.scratch = Path(args.scratch).resolve()
        self.folder = EVIDENCE / part.bundle / f"measurement-{args.lane}{args.suffix}"
        # No build process outlives its build.
        self.env = dict(os.environ, MSBUILDDISABLENODEREUSE="1", DOTNET_CLI_USE_MSBUILD_SERVER="0", UseSharedCompilation="false",
                        DOTNET_CLI_TELEMETRY_OPTOUT="1", DOTNET_NOLOGO="1", **part.environment)
        self.log: list[str] = []

    def git(self, arm: str, *arguments: str) -> str:
        done = execute(["git", "-C", str(self.trees[arm]), *arguments])
        if done.returncode != 0:
            raise SystemExit(f"git {' '.join(arguments)} failed in arm {arm}'s checkout: {done.stderr.strip()}")
        return done.stdout.strip()

    def show(self, arm: str, path: str, commit: str = "HEAD") -> str:
        """A file's text as the commit holds it, whatever the checkout did to its line endings."""
        return self.git(arm, "show", f"{commit}:{path}")

    def blob(self, arm: str, path: str, commit: str = "HEAD") -> str:
        return self.git(arm, "rev-parse", f"{commit}:{path}")

    def write(self, name: str, text: str) -> Path:
        path = self.folder / name
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_text(text, encoding="utf-8", newline="\n")
        return path

    def write_gz(self, name: str, text: str) -> None:
        path = self.folder / name
        path.parent.mkdir(parents=True, exist_ok=True)
        with open(path, "wb") as raw, gzip.GzipFile("", "wb", mtime=0, fileobj=raw) as stream:
            stream.write(text.encode("utf-8"))

    def window(self, name: str, label: str) -> None:
        text = f"{label}: {utc()}\n\n"
        if platform.system() != "Windows":
            self.write(name, text + "(no snapshot: the lane's capture is a Windows script)\n")
            return
        capture = execute(["powershell", "-NoProfile", "-File", str(self.record / "capture.ps1")])
        snapshot = execute(["powershell", "-NoProfile", "-Command", WINDOW])
        self.write(name, text + f"== the lane's capture (capture.ps1), again\n{capture.stdout}{capture.stderr}"
                   + f"\n== the window\n{snapshot.stdout}{snapshot.stderr}")

    @staticmethod
    def build_processes() -> list[str]:
        if platform.system() == "Windows":
            rows = [line.strip().strip('"').split('","') for line in execute(["tasklist", "/FO", "CSV", "/NH"]).stdout.splitlines()]
            found = [(row[0], row[1]) for row in rows if len(row) > 1]
        else:
            rows = [line.split(None, 1) for line in execute(["ps", "-eo", "pid=,comm="]).stdout.splitlines()]
            found = [(row[1], row[0]) for row in rows if len(row) > 1]
        return [f"{name}:{pid}" for name, pid in found if name.lower().removesuffix(".exe") in BUILD_PROCESSES]

    def refuse_unless(self, checks: list[tuple[str, bool]]) -> list[str]:
        failed = [text for text, ok in checks if not ok]
        if failed:
            raise SystemExit("refused, and nothing is measured. What does not hold:\n  " + "\n  ".join(failed))
        return [f"{text}: True" for text, _ in checks]

    def answers(self, arm: str) -> dict:
        dll = self.trees[arm] / DLL
        done = execute(["dotnet", str(dll), self.part.answers], cwd=dll.parent, env=self.env)
        self.log.append(f"# {utc()} {arm} {self.part.answers}: exit {done.returncode}\n")
        if done.returncode != 0 or not done.stdout.strip():
            return {"answers": {"(failed)": f"exit {done.returncode}: {done.stderr.strip()[:400]}"}, "configuration": {}}
        return json.loads(done.stdout.strip().splitlines()[-1])

    def prepare(self) -> tuple[list[str], dict]:
        """Every refusal, both builds and the arms' answers. It writes nothing under the bundle."""
        part = self.part
        machine = self.record / "machine.txt"
        checks = [(f"the lane has a record, docs/evidence/lanes/{self.args.lane}/machine.txt", machine.is_file()),
                  (f"arm B's checkout is {part.base}", self.git("B", "rev-parse", "HEAD") == part.base),
                  (f"arm A's checkout is {part.after}", self.git("A", "rev-parse", "HEAD") == part.after)]
        checks += [(f"arm {arm}'s checkout is clean", self.git(arm, "status", "--porcelain") == "") for arm in ("B", "A")]
        path = f"{BENCH}/{part.benchmarks}.cs"
        configuration = BENCH + "/BenchmarkConfiguration.cs"
        checks += [(f"{part.benchmarks}.cs is one file at both arms", self.blob("B", path) == self.blob("A", path)),
                   ("BenchmarkConfiguration.cs is one file at both arms", self.blob("B", configuration) == self.blob("A", configuration))]
        identity = self.refuse_unless(checks)
        identity += self.refuse_unless(part.check(self))
        alive = self.build_processes()
        identity.append(f"build processes alive before the builds: {' '.join(alive) or 'none'}")

        for arm in ("B", "A"):
            print(f"== building arm {arm}", flush=True)
            done = execute(["dotnet", "build", "-c", "Release", "-nologo", BENCH], cwd=self.trees[arm], env=self.env)
            self.log.append(f"# {utc()} build {arm}: exit {done.returncode}\n{done.stdout}{done.stderr}")
            if done.returncode != 0:
                raise SystemExit(f"arm {arm} does not build:\n{done.stdout[-3000:]}")
        for arm, label in (("B", "B"), ("A", "A and A-again (one build)")):
            identity.append(f"arm {label} binaries:")
            identity += [f"  {sha256(p)}  {p.name}" for p in sorted((self.trees[arm] / DLL).parent.glob("*.dll"))]

        print("== the arms' answers", flush=True)
        first, after = self.answers("B"), self.answers("A")
        workloads = {name for w in part.measured for name in (w, w + "Control")}
        identity += self.refuse_unless([
            (("arm B answers every workload " + first["answers"].get("(failed)", "")).rstrip(), set(first["answers"]) == workloads),
            (f"arm A's answers are arm B's {'' if after['answers'] == first['answers'] else repr(after['answers'])}".rstrip(),
             after["answers"] == first["answers"]),
            ("arm A's configuration is arm B's", after["configuration"] == first["configuration"]),
            *part.configuration(first["configuration"])])
        if any(self.git(arm, "status", "--porcelain") for arm in ("B", "A")):
            raise SystemExit("a build changed a checkout")
        return identity, first

    def collect(self) -> None:
        part, args = self.part, self.args
        if self.folder.exists():
            raise SystemExit(f"{self.folder} exists: keep it, rename it so that its name says it stopped, and start again")
        identity, reference = self.prepare()
        if args.check_only:
            print("\n".join(identity))
            print(json.dumps(reference, indent=1, sort_keys=True))
            print("== checked: every refusal passed, both arms build and answer alike. Nothing was measured or written.")
            return

        facts = dict(line.split(": ", 1) for line in (self.record / "machine.txt").read_text(encoding="utf-8").splitlines() if ": " in line)
        identity = [f"bundle {part.bundle}, part B, on lane {args.lane}", f"written: {utc()}, before the first run",
                    f"machine: {facts.get('model', '?')}, {facts.get('physical cores', '?')} cores, "
                    f"{facts.get('logical processors', '?')} logical processors; RID: {facts.get('RID', '?')}",
                    *[f"  {sha256(p)}  docs/evidence/lanes/{args.lane}/{p.name}" for p in sorted(self.record.iterdir()) if p.is_file()],
                    f"collectors: {sha256(Path(__file__))}  lanes/benchmark_lane.py; {sha256(Path(sys.argv[0]).resolve())}  {Path(sys.argv[0]).name}",
                    f"repetitions: {args.repetitions}{'' if args.repetitions == 7 else ' - A TRIAL: the rule asks for 7, and this run is not judged'}",
                    f"environment set for every child: {json.dumps(part.environment, sort_keys=True)}", *identity]
        self.write("manifest.txt", "\n".join(identity) + "\n").chmod(0o444)
        self.window("window-start.txt", "window start")

        conditions = ["repetition\tarm\twhen\tanswers equal B's first\tconfiguration equal B's first"]
        runs = ["repetition\tarm\tworkload\tmedian_ns\tmean_ns\tallocated_bytes\tgen0\tgen1\tgen2"]
        started_at = ["repetition\tarm\tstarted\texit\tworkloads reported\tbuild processes alive before the run"]
        environments: list[str] = []
        samples: dict[tuple[str, str], list[float]] = {}

        def condition(repetition: int, arm: str, when: str) -> None:
            found = self.answers(arm)
            conditions.append(f"{repetition}\t{arm}\t{when}\t{found['answers'] == reference['answers']}\t"
                              f"{found['configuration'] == reference['configuration']}")

        for repetition in range(args.repetitions):
            for arm in ARMS[repetition % 3:] + ARMS[:repetition % 3]:
                artifacts = self.scratch / part.bundle / f"{utc().replace(':', '')}-r{repetition}-{arm}"
                condition(repetition, arm, "before")
                alive, started = self.build_processes(), utc()
                print(f"   r{repetition} {arm}: started {started}", flush=True)
                dll = self.trees[arm] / DLL
                done = execute(["dotnet", str(dll), "--filter", f"*{part.benchmarks}*", "--buildTimeout", "1800"], cwd=dll.parent,
                               env=dict(self.env, BROILER_BENCHMARK_PROFILE="baseline", BROILER_BENCHMARK_ARTIFACTS=str(artifacts)))
                condition(repetition, arm, "after")
                self.write_gz(f"runs/r{repetition}-{arm}.stdout.txt.gz", done.stdout + done.stderr)
                reported = 0
                for path in sorted((artifacts / "results").glob("*-report-full.json")):
                    report = json.loads(path.read_text(encoding="utf-8"))
                    self.write_gz(f"runs/r{repetition}-{arm}.report-full.json.gz", json.dumps(report, indent=1, sort_keys=True))
                    environments.append(json.dumps({"host": report.get("HostEnvironmentInfo", {}),
                                                    "hardwareIntrinsics": sorted({str(b.get("HardwareIntrinsics")) for b in report["Benchmarks"]})},
                                                   sort_keys=True))
                    for benchmark in report["Benchmarks"]:
                        workload = benchmark["Parameters"].split("=", 1)[1]
                        stats, memory = benchmark.get("Statistics") or {}, benchmark.get("Memory") or {}
                        runs.append("\t".join(str(v) for v in (repetition, arm, workload, stats.get("Median", ""), stats.get("Mean", ""),
                                                               memory.get("BytesAllocatedPerOperation", ""), memory.get("Gen0Collections", ""),
                                                               memory.get("Gen1Collections", ""), memory.get("Gen2Collections", ""))))
                        if "Median" in stats:
                            reported += 1
                            samples.setdefault((arm, workload), []).append(float(stats["Median"]))
                started_at.append(f"{repetition}\t{arm}\t{started}\t{done.returncode}\t{reported} of {2 * len(part.measured)}\t{' '.join(alive) or 'none'}")
                if artifacts.exists():
                    shutil.rmtree(artifacts)
                # Written after every run, so that a stopped collection keeps what it took.
                for name, lines in (("conditions.tsv", conditions), ("runs.tsv", runs), ("window-runs.tsv", started_at)):
                    self.write(name, "\n".join(lines) + "\n")

        self.window("window-end.txt", "window end")
        self.write("answers.json", json.dumps(reference, indent=1, sort_keys=True) + "\n")
        self.write("environments.txt", f"distinct BenchmarkDotNet host environment records: {len(set(environments))}\n" + "\n".join(sorted(set(environments))) + "\n")
        self.write_gz("collect.log.gz", "".join(self.log))
        summary = ["workload\truns B\truns A\truns A-again\tQ(B) ns\tQ(A) ns\tQ(A-again) ns\tN ns\tD ns\tE(B) ns\tE(A) ns"]
        for workload in part.measured:
            series = {(arm, name): samples.get((arm, name), []) for arm in ARMS for name in (workload, workload + "Control")}
            counts = "\t".join(str(len(series[arm, workload])) for arm in ARMS)
            if any(len(values) != args.repetitions for values in series.values()):
                summary.append(f"{workload}\t{counts}\tincomplete")
                continue
            q = {key: statistics.median(values) for key, values in series.items()}
            b, a, again = (q[arm, workload] for arm in ARMS)
            summary.append(f"{workload}\t{counts}\t{b:.1f}\t{a:.1f}\t{again:.1f}\t{abs(a - again):.1f}\t{a - b:.1f}\t"
                           f"{b - q['B', workload + 'Control']:.1f}\t{a - q['A', workload + 'Control']:.1f}")
        self.write("summary.tsv", "\n".join(summary) + "\n")
        self.write("hashes.txt", "\n".join(f"{sha256(p)}  {p.relative_to(self.folder).as_posix()}" for p in sorted(self.folder.rglob("*"))
                                           if p.is_file() and p.name != "hashes.txt") + "\n")
        bad = sum("False" in line for line in conditions[1:])
        print("\n".join(summary))
        print(f"== done {utc()}: {len(conditions) - 1} conditions, {bad} failed; {len(set(environments))} environment record(s). {self.folder}")


def main(part: Part) -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--lane", required=True, help="docs/evidence/lanes/<lane>/ holds its record")
    parser.add_argument("--base-tree", required=True, help=f"a clean checkout of {part.base}")
    parser.add_argument("--after-tree", required=True, help=f"a clean checkout of {part.after}")
    parser.add_argument("--scratch", required=True, help="a folder outside the checkouts, for BenchmarkDotNet's own files")
    parser.add_argument("--check-only", action="store_true", help="take every refusal, build both arms, compare their answers and stop")
    parser.add_argument("--repetitions", type=int, default=7, help="the rule's seven; another number is a trial, which is not judged")
    parser.add_argument("--suffix", default="", help="added to the folder's name, for a trial")
    args = parser.parse_args()
    if (args.repetitions == 7) != (args.suffix == ""):
        parser.error("a trial names both --repetitions and --suffix, and the rule's run neither")
    Lane(part, args).collect()
    return 0
