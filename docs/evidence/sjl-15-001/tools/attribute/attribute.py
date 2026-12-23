#!/usr/bin/env python3
"""Finds, for each row whose answer differs between two commits, the merge that changed it (items 4 and 5 of
decision-rule-revised-2026-12-23.md). Written on 2026-12-23, before any judged run. It reads no class and judges nothing.

    python3 -I docs/evidence/sjl-15-001/tools/attribute/attribute.py --kind test262|corpus --rows <rows.tsv> \
        --repository <a clone with the commits> --test262 <a checkout at the pinned revision> --work <a scratch folder> \
        --out <attribution.tsv> [--base <commit>] [--after <commit>] [--terser-module <folder>] [--workers 4]

THE ROWS, one a line, tab-separated, with no header:
  test262   path, variant (original or terser)
  corpus    id, variant, entry (P or K)

HOW IT FINDS A MERGE. The merges are the first-parent merges after the base, up to the after commit. A row's answer is first taken
at both ends, here and by this tool, so that one machine gives every answer. A row that has one answer at both ends is written as
"same here" and not looked for. For the others the tool halves the range: at the merge in the middle, an answer that is the range's first
one moves the range's start there, and any other its end. The range that is left is a merge and its first parent, with one answer at
each, which is what item 4 asks for. If the answer after that merge is not yet the after commit's, the search goes on from that merge, so a
row that changed twice has two merges.

An answer is test262's status, or the corpus tool's outcome, exception type and message. A test262 row that times out is run again
alone with one worker, and that answer is kept.

THE BUILDS. Each commit is built in Release from a `git archive`, when a row first needs it, and only its output is kept under --work, so the tool
can be stopped and started again. A commit that does not build is written to the log, and the search takes the next commit towards the
range's start, or else towards its end; if no commit between builds, the row's line names the range. The answers are kept too, in --work/answers.tsv.

THE OUTPUT: the row; its answers at the base and at the after commit; then for each change the merge, the answer before and
the answer after it, and the merge's subject.
"""

from __future__ import annotations

import argparse
import csv
import gzip
import json
import os
import shutil
import subprocess
import sys
from collections import defaultdict
from pathlib import Path

BASE = "18345e2b1dfc08a4d6ed91c8bd1c130a15fc783d"
AFTER = "eaf3b12e60d3f448b0d7e8e9d8a41a59abf26ee2"
SHELL = "Broiler.JS/Broiler.JavaScript"
CORPUS = "docs/evidence/sjl-12-001/tools/parse-corpus"
Row = tuple[str, ...]


def environment() -> dict[str, str]:
    kept = {name: value for name, value in os.environ.items() if name in ("PATH", "HOME", "DOTNET_ROOT", "TMPDIR", "SSL_CERT_FILE") or name.lower().endswith("_proxy")}
    return kept | {"TZ": "UTC", "DOTNET_CLI_TELEMETRY_OPTOUT": "1", "DOTNET_NOLOGO": "1"}


class Attribution:
    def __init__(self, args: argparse.Namespace) -> None:
        self.args = args
        self.repository = Path(args.repository).resolve()
        self.work = Path(args.work).resolve()
        self.work.mkdir(parents=True, exist_ok=True)
        merges = self.git("log", "--first-parent", "--reverse", "--format=%H%x09%s", f"{args.base}..{args.after}").splitlines()
        self.commits = [self.git("rev-parse", args.base).strip(), *(line.split("\t")[0] for line in merges)]
        self.subjects = [""] + [line.split("\t", 1)[1] for line in merges]
        self.answers: dict[tuple[str, Row], str] = {}
        self.store = self.work / f"answers-{args.kind}.tsv"
        if self.store.exists():
            with self.store.open(encoding="utf-8", newline="") as stream:
                for commit, answer, *row in csv.reader(stream, delimiter="\t"):
                    self.answers[commit, tuple(row)] = answer
        self.broken: set[int] = set()

    def git(self, *arguments: str) -> str:
        return subprocess.run(["git", "-C", str(self.repository), *arguments], capture_output=True, text=True, check=True).stdout

    def log(self, text: str) -> None:
        print(text, file=sys.stderr, flush=True)
        with (self.work / "attribute.log").open("a", encoding="utf-8") as stream:
            stream.write(text + "\n")

    def build(self, index: int) -> Path | None:
        """The folder of the program at a commit, built when it is missing; None where it does not build."""
        commit = self.commits[index]
        kept = self.work / "bin" / self.args.kind / commit[:12]
        if kept.exists():
            return kept
        if index in self.broken:
            return None
        tree = self.work / "tree"
        shutil.rmtree(tree, ignore_errors=True)
        tree.mkdir(parents=True)
        archive = subprocess.Popen(["git", "-C", str(self.repository), "archive", commit], stdout=subprocess.PIPE)
        subprocess.run(["tar", "-x", "-C", str(tree)], stdin=archive.stdout, check=True)
        archive.wait()
        project = SHELL if self.args.kind == "test262" else CORPUS
        result = subprocess.run(["dotnet", "build", project, "-c", "Release", "-nologo"], cwd=tree, env=environment(), capture_output=True, text=True)
        outputs = sorted(tree.glob(f"{project}/bin/Release/net*"))
        if result.returncode != 0 or not outputs:
            self.broken.add(index)
            self.log(f"{commit[:12]} does not build: " + " | ".join(line.strip() for line in result.stdout.splitlines() if " error " in line)[:400])
            return None
        kept.parent.mkdir(parents=True, exist_ok=True)
        shutil.copytree(outputs[-1], kept.with_suffix(".part"))
        if self.args.kind == "corpus":
            # The tool reads the stored inputs beside its manifest.
            shutil.copytree(tree / "conformance" / "parse", kept.with_suffix(".part") / "parse")
        kept.with_suffix(".part").rename(kept)
        shutil.rmtree(tree, ignore_errors=True)
        self.log(f"{commit[:12]} built")
        return kept

    def take(self, index: int, rows: list[Row]) -> bool:
        """The answers of the rows at a commit, from the store or by a run."""
        commit = self.commits[index]
        missing = [row for row in rows if (commit, row) not in self.answers]
        if not missing:
            return True
        program = self.build(index)
        if program is None:
            return False
        found = self.test262(program, missing, self.args.workers) if self.args.kind == "test262" else self.corpus(program, missing)
        if self.args.kind == "test262":
            slow = [row for row in missing if found.get(row) == "timedOut"]
            if slow:
                found |= self.test262(program, slow, 1)
        with self.store.open("a", encoding="utf-8", newline="") as stream:
            writer = csv.writer(stream, delimiter="\t", lineterminator="\n")
            for row in missing:
                self.answers[commit, row] = found.get(row, "no answer")
                writer.writerow([commit, self.answers[commit, row], *row])
        self.log(f"{commit[:12]} answered {len(missing)} row(s)")
        return True

    def test262(self, program: Path, rows: list[Row], workers: int) -> dict[Row, str]:
        paths, report = self.work / "paths.txt", self.work / "report.json"
        paths.write_text("\n".join(sorted({row[0] for row in rows})) + "\n", encoding="utf-8")
        report.unlink(missing_ok=True)
        command = [sys.executable, str(self.repository / "scripts/compliance/run_test262.py"), "--path-file", str(paths), "--suite-root", str(Path(self.args.test262).resolve()),
                   "--broiler-dll", str(program / "BroilerJS.dll"), "--output", str(report), "--no-summary-stdout", "--include-negative",
                   "--test-timeout-seconds", "30", "--max-workers", str(workers)]
        if any(row[1] != "original" for row in rows):
            if not self.args.terser_module:
                raise SystemExit("a terser row needs --terser-module")
            command += ["--minifier", "terser", "--terser-module", self.args.terser_module]
        else:
            command += ["--no-reference-cross-check"]
        result = subprocess.run(command, cwd=self.repository, env=environment(), capture_output=True, text=True)
        if not report.exists():
            raise SystemExit(f"the test262 runner wrote no report: {result.stderr[-2000:]}")
        return {(row["path"], row["variant"]): row["status"] for row in json.loads(report.read_text(encoding="utf-8"))["results"]}

    def corpus(self, program: Path, rows: list[Row]) -> dict[Row, str]:
        report = self.work / "report.tsv.gz"
        report.unlink(missing_ok=True)
        result = subprocess.run(["dotnet", str(program / "parse-corpus.dll"), "--manifest", str(program / "parse" / "corpus.manifest"), "--test262", str(Path(self.args.test262).resolve()),
                                 "--out", str(report), "--only", ",".join(sorted({row[0] for row in rows}))], cwd=self.work, env=environment(), capture_output=True, text=True)
        if not report.exists():
            raise SystemExit(f"the corpus tool wrote no report: {result.stderr[-2000:]}")
        answers = {}
        with gzip.open(report, "rt", encoding="utf-8") as stream:
            lines = [line.rstrip("\n").split("\t") for line in stream if not line.startswith("#")]
        names = lines[0]
        for line in lines[1:]:
            cells = dict(zip(names, line))
            answers[cells["id"], cells["variant"], cells["entry"]] = " ".join(cells.get(name, "") for name in ("outcome", "type", "message")).strip()
        return answers

    def middle(self, low: int, high: int) -> int | None:
        centre = (low + high) // 2
        for index in [*range(centre, low, -1), *range(centre + 1, high)]:
            if index not in self.broken:
                return index
        return None

    def run(self, rows: list[Row]) -> list[list[str]]:
        last = len(self.commits) - 1
        for end in (0, last):
            if not self.take(end, rows):
                raise SystemExit("an end of the range does not build")
        at = lambda index, row: self.answers[self.commits[index], row]
        changes: dict[Row, list[tuple[int, int]]] = {row: [] for row in rows}
        ranges = {row: (0, last) for row in rows if at(0, row) != at(last, row)}
        while ranges:
            wanted: dict[int, list[Row]] = defaultdict(list)
            for row, (low, high) in list(ranges.items()):
                middle = self.middle(low, high) if high - low > 1 else None
                if middle is not None:
                    wanted[middle].append(row)
                    continue
                changes[row].append((low, high))
                if at(high, row) != at(last, row):
                    ranges[row] = (high, last)
                else:
                    del ranges[row]
            for index, asked in sorted(wanted.items()):
                if not self.take(index, asked):
                    continue
                for row in asked:
                    low, high = ranges[row]
                    ranges[row] = (index, high) if at(index, row) == at(low, row) else (low, index)

        lines = []
        for row in rows:
            line = [*row, at(0, row), at(last, row)]
            if not changes[row]:
                line.append("same here")
            for low, high in changes[row]:
                merges = self.commits[high][:12] if high - low == 1 else f"{self.commits[low][:12]}..{self.commits[high][:12]}"
                line += [merges, at(low, row), at(high, row), self.subjects[high]]
            lines.append(line)
        return lines


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--kind", required=True, choices=["test262", "corpus"])
    parser.add_argument("--rows", required=True)
    parser.add_argument("--repository", default=str(Path(__file__).resolve().parents[5]))
    parser.add_argument("--test262", required=True)
    parser.add_argument("--work", required=True)
    parser.add_argument("--out", required=True)
    parser.add_argument("--base", default=BASE)
    parser.add_argument("--after", default=AFTER)
    parser.add_argument("--terser-module")
    parser.add_argument("--workers", type=int, default=4)
    args = parser.parse_args()
    size = 2 if args.kind == "test262" else 3
    rows = [tuple(line.split("\t")[:size]) for line in Path(args.rows).read_text(encoding="utf-8").splitlines() if line.strip()]
    if any(len(row) != size for row in rows):
        raise SystemExit(f"a {args.kind} row has {size} fields")
    lines = Attribution(args).run(list(dict.fromkeys(rows)))
    Path(args.out).write_text("".join("\t".join(cell.replace("\t", " ").replace("\n", " ") for cell in line) + "\n" for line in lines), encoding="utf-8", newline="\n")
    print(f"{len(lines)} row(s), {sum(line[-1] != 'same here' for line in lines)} with a merge")
    return 0


if __name__ == "__main__":
    sys.exit(main())
