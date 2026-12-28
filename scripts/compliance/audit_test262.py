#!/usr/bin/env python3

from __future__ import annotations

import argparse
import glob
import json
from collections import Counter
from pathlib import Path

from run_test262 import (
    DEFAULT_SUITE_REF,
    KNOWN_INCORRECT_TESTS,
    Test262Repository,
    classify_test,
)

MAX_LARGEST_UNCOVERED_BUCKETS = 10


def load_manifest_paths(manifests: list[str], manifest_globs: list[str]) -> tuple[list[str], list[str]]:
    manifest_files = [Path(path).resolve() for path in manifests]
    for pattern in manifest_globs:
        manifest_files.extend(Path(path).resolve() for path in glob.glob(pattern, recursive=True))

    unique_manifest_files = sorted(dict.fromkeys(manifest_files))
    requested_paths: list[str] = []
    for manifest_file in unique_manifest_files:
        for line in manifest_file.read_text(encoding="utf-8").splitlines():
            line = line.strip()
            if line and not line.startswith("#"):
                requested_paths.append(line)

    return requested_paths, [str(path) for path in unique_manifest_files]


def collect_suite_test_paths(repo: Test262Repository, suite_root: Path | None) -> list[str]:
    if suite_root is not None:
        test_root = suite_root / "test"
        if not test_root.is_dir():
            raise FileNotFoundError(f"Missing test262 test directory: {test_root}")

    return repo.list_paths(prefix="test/", suffix=".js", include_fixtures=False)


def directory_bucket(path: str, depth: int) -> str:
    """Return a slash-separated bucket prefix, or the full path when depth exceeds it."""
    if depth <= 0:
        raise ValueError(f"depth must be at least 1, got {depth}")
    parts = path.split("/")
    return "/".join(parts[: min(depth, len(parts))])


def summarize_buckets(paths: list[str], depth: int, limit: int | None = None) -> list[dict[str, object]]:
    """Group paths by bucket depth, clamping to the full path when depth exceeds it."""
    counts = Counter(directory_bucket(path, depth) for path in paths)
    rows = [
        {"bucket": bucket, "count": count}
        for bucket, count in sorted(counts.items(), key=lambda item: (-item[1], item[0]))
    ]
    return rows[:limit] if limit is not None else rows


def build_audit_summary(
    repo: Test262Repository,
    suite_root: Path | None,
    suite_ref: str,
    requested_paths: list[str],
    manifest_files: list[str],
) -> dict[str, object]:
    suite_paths = collect_suite_test_paths(repo, suite_root)
    manifest_expanded_paths = repo.expand_paths(requested_paths)

    unsupported_flag_counts: Counter[str] = Counter()
    unsupported_feature_counts: Counter[str] = Counter()
    blocker_counts: Counter[str] = Counter()
    host_harness_blocker_counts: Counter[str] = Counter()
    host_mode_counts: Counter[str] = Counter()
    unsupported_flagged_tests = 0
    unsupported_featured_tests = 0
    negative_tests = 0
    host_harness_dependent_tests = 0
    async_script_host_verifiable_tests = 0
    no_strict_script_host_verifiable_tests = 0
    script_host_verifiable_tests = 0
    script_host_verifiable_paths: list[str] = []
    excluded_paths: list[str] = []

    manifest_unsupported_tests: list[str] = []
    manifest_negative_tests: list[str] = []
    manifest_host_harness_tests: list[str] = []
    manifest_script_host_verifiable_tests = 0

    manifest_path_set = set(manifest_expanded_paths)
    harness_dependency_cache: dict[str, bool] = {}
    for path in suite_paths:
        # Tests that are spec-incorrect at the pinned ref (fixed upstream) are neither
        # verifiable nor a real gap — exclude them so audit counts match the runner.
        if path in KNOWN_INCORRECT_TESTS:
            excluded_paths.append(path)
            continue

        classification = classify_test(
            repo.read_text(path),
            repo,
            harness_dependency_cache,
        )
        unsupported_flags = classification["unsupportedFlags"]
        unsupported_features = classification["unsupportedFeatures"]
        negative = classification["negative"]
        host_harness_blockers = classification["hostHarnessBlockers"]
        flags = classification["flags"]

        if unsupported_flags:
            unsupported_flagged_tests += 1
            unsupported_flag_counts.update(unsupported_flags)
            blocker_counts.update(unsupported_flags)

        if unsupported_features:
            unsupported_featured_tests += 1
            unsupported_feature_counts.update(unsupported_features)
            blocker_counts.update(unsupported_features)

        if negative is not None:
            negative_tests += 1
            blocker_counts.update(["negative"])

        if host_harness_blockers:
            host_harness_dependent_tests += 1
            blocker_counts.update(["hostHarness"])
            # Also by name, because a host-harness exclusion is only a product-scope
            # decision if it says WHICH hook is missing: `$262.agent` is Worker-agent work
            # and `$262.AbstractModuleSource` is an engine capability, and one "hostHarness" total
            # cannot be read as either.
            host_harness_blocker_counts.update(host_harness_blockers)

        host_mode_counts.update([str(classification["hostMode"])])

        if classification["isScriptHostVerifiable"]:
            script_host_verifiable_tests += 1
            script_host_verifiable_paths.append(path)
            if "async" in flags:
                async_script_host_verifiable_tests += 1
            if "noStrict" in flags:
                no_strict_script_host_verifiable_tests += 1
        else:
            excluded_paths.append(path)

        if path not in manifest_path_set:
            continue

        if unsupported_flags or unsupported_features:
            manifest_unsupported_tests.append(path)
        if negative is not None:
            manifest_negative_tests.append(path)
        if host_harness_blockers:
            manifest_host_harness_tests.append(path)
        if classification["isScriptHostVerifiable"]:
            manifest_script_host_verifiable_tests += 1

    suite_tests_discovered = len(suite_paths)
    manifest_unique_tests = len(manifest_expanded_paths)
    manifest_entries = len(requested_paths)
    uncovered_script_host_verifiable_paths = sorted(
        path for path in script_host_verifiable_paths if path not in manifest_path_set
    )

    return {
        "suiteRef": suite_ref,
        "suiteRoot": str(suite_root) if suite_root is not None else None,
        "suiteTestsDiscovered": suite_tests_discovered,
        "unsupportedFlaggedTests": unsupported_flagged_tests,
        "unsupportedFlagCounts": dict(sorted(unsupported_flag_counts.items())),
        "unsupportedFeaturedTests": unsupported_featured_tests,
        "unsupportedFeatureCounts": dict(sorted(unsupported_feature_counts.items())),
        "scriptHostBlockerCounts": dict(sorted(blocker_counts.items())),
        "hostHarnessBlockerCounts": dict(sorted(host_harness_blocker_counts.items())),
        "hostModeCounts": dict(sorted(host_mode_counts.items())),
        "negativeTests": negative_tests,
        "hostHarnessDependentTests": host_harness_dependent_tests,
        "scriptHostVerifiableTests": script_host_verifiable_tests,
        "scriptHostExcludedTests": suite_tests_discovered - script_host_verifiable_tests,
        "asyncScriptHostVerifiableTests": async_script_host_verifiable_tests,
        "noStrictScriptHostVerifiableTests": no_strict_script_host_verifiable_tests,
        "manifestFiles": manifest_files,
        "manifestEntries": manifest_entries,
        "manifestUniqueTests": manifest_unique_tests,
        "manifestUnsupportedTests": manifest_unsupported_tests,
        "manifestNegativeTests": manifest_negative_tests,
        "manifestHostHarnessTests": manifest_host_harness_tests,
        "manifestScriptHostVerifiableTests": manifest_script_host_verifiable_tests,
        "topLevelCounts": {
            "scriptHostVerifiable": summarize_buckets(script_host_verifiable_paths, depth=2),
            "excluded": summarize_buckets(excluded_paths, depth=2),
            "manifest": summarize_buckets(manifest_expanded_paths, depth=2),
            "uncoveredScriptHostVerifiable": summarize_buckets(
                uncovered_script_host_verifiable_paths,
                depth=2,
            ),
        },
        "largestUncoveredScriptHostVerifiableBuckets": summarize_buckets(
            uncovered_script_host_verifiable_paths,
            depth=3,
            limit=MAX_LARGEST_UNCOVERED_BUCKETS,
        ),
        "manifestCoverageOfSuitePercent": (
            manifest_unique_tests * 100.0 / suite_tests_discovered if suite_tests_discovered else 0.0
        ),
        "manifestCoverageOfScriptHostVerifiablePercent": (
            manifest_script_host_verifiable_tests * 100.0 / script_host_verifiable_tests
            if script_host_verifiable_tests
            else 0.0
        ),
    }


def main() -> int:
    parser = argparse.ArgumentParser(
        description="Audit test262 suite discovery and pinned manifest coverage."
    )
    parser.add_argument(
        "--suite-ref",
        default=DEFAULT_SUITE_REF,
        help="Pinned test262 commit SHA",
    )
    parser.add_argument(
        "--suite-root",
        help="Optional path to a local test262 checkout",
    )
    parser.add_argument(
        "--manifest",
        action="append",
        default=[],
        help="Path to a manifest file containing test262 paths",
    )
    parser.add_argument(
        "--manifest-glob",
        action="append",
        default=[],
        help="Glob pattern for manifest files",
    )
    parser.add_argument(
        "--output",
        help="Optional path for machine-readable JSON output",
    )
    args = parser.parse_args()

    requested_paths, manifest_files = load_manifest_paths(args.manifest, args.manifest_glob)
    suite_root = Path(args.suite_root).resolve() if args.suite_root else None
    repo = Test262Repository(args.suite_ref, str(suite_root) if suite_root is not None else None)
    summary = build_audit_summary(
        repo,
        suite_root,
        args.suite_ref,
        requested_paths,
        manifest_files,
    )

    if args.output:
        output_path = Path(args.output)
        output_path.parent.mkdir(parents=True, exist_ok=True)
        output_path.write_text(json.dumps(summary, indent=2), encoding="utf-8")

    print(json.dumps(summary, indent=2))

    # The current raw script-host runner only produces trustworthy pass/fail totals for
    # manifests whose entries are script-host-verifiable. Failing here prevents CI from
    # silently reporting coverage for unsupported-flag or negative-metadata files that
    # this workflow does not validate correctly yet.
    return 1 if any(
        (
            summary["manifestUnsupportedTests"],
            summary["manifestNegativeTests"],
            summary["manifestHostHarnessTests"],
        )
    ) else 0


if __name__ == "__main__":
    raise SystemExit(main())
