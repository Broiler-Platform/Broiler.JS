"""v13 fix 4: scripts/README.md text. Run once: python3 -I edit-readme.py <README.md>."""
import sys

p = sys.argv[1]
s = open(p, encoding="utf-8").read()


def rep(old, new):
    global s
    assert s.count(old) == 1, old[:90]
    s = s.replace(old, new)


rep("""Pre-fix copies under `../work/pre-fix-env3/`; the edit scripts under `../work/fix3-edit/`; the confined harness's
builder, transcript and README under `../work/fix3-harness/` (its run folder deleted after the run). The self-test is
taken again for the new list before RB-4 (87a).
""", """Pre-fix copies under `../work/pre-fix-env3/`; the edit scripts under `../work/fix3-edit/`; the confined harness's
builder, transcript and README under `../work/fix3-harness/` (its run folder deleted after the run). The self-test is
taken again for the new list before RB-4 (87a).

**v13 fix 4 (2026-12-12, on two defects RB-4's reference runs showed under the list `62c97c31`).** RB-4 took ref-a to
ref-e-class-neg, refv-a and refv-c at 783e5759 before a container restart ended refv-d (`../../b1/notes/RB-4-actions.log`,
`RB-4-interim-report.md`). Two of its results were v13's, not the reference's:
- **ref-b, rc 5** (`END rc=5: the build failed twice (35c)`): both builds failed on one project,
  `<tree>/.partc/codes-aid/codes-aid.csproj : error NU1015: ... Microsoft.Net.Compilers.Toolset`. run-step extracted the
  pinned codes aid into the archived tree, so MSBuild imported the tree's root `Directory.Build.props`, whose
  `<PackageReference Include="Microsoft.Net.Compilers.Toolset" PrivateAssets="all" />` (783e5759 L169) has its version
  only in `Directory.Packages.props`; the aid sets `ManagePackageVersionsCentrally=false` (its header: built "outside any
  repository tree"). Every commit's step b would have failed the same way. Set: `run-step-v13.sh` extracts the aid into
  `$BUILD/.aid-<label>/codes-aid` (absent beforehand, rc 3 otherwise) and builds it there (`AIDDLL` under
  `$BUILD/.aid-<label>/.art`); before the build it refuses (rc 2) a `Directory.Build.props`, `Directory.Build.targets`,
  `Directory.Build.rsp`, `Directory.Packages.props`, `global.json` or `NuGet.config` (any case) in any folder from the
  aid's up to `/`; `env.txt` names the aid's folder; its warnings enter `build-warnings.txt` as `.aid/...`. classify_c.py
  and 41c's file stay under `$TREE/.partc` (python and text; no build reads them). The restore of the aid reads its four
  published packages from nuget.org through the user-level NuGet configuration (nuget.org only) and the proxy: the same
  allowed restore as the other builds' (7.1); `Broiler.ECMAScript.Frontend` 0.1.0-preview.13 and `Broiler.Unicode.Generation`
  0.1.0-preview.6 are not in the local package cache (checked by name, 2026-12-12), so ref-b's first build under this
  list downloads them (both listed on nuget.org, checked the same day).
- **ref-c, rc 10, 45 `REFSTOP` lines** although every one of the 7621 results passed (trx counters): xunit cuts a theory
  case's display name and marks it `···`, so 2 to 5 cases share one `testName`, and `check-step-v13.py` read a test as
  passing only when its outcome list was exactly `['Passed']`; and a taking's own keys were compared raw (`now_e`) while
  `rows.tsv` and every earlier folder's keys are escaped (608 of 7552 keys hold a backslash), so the c-35c overlay added
  14 twin keys (7552 -> 7566) and every commit's step c would have stopped on 1216 rows. Set (spec 2.1, 2.4, 2.5 "Rows",
  3; N-31): `trx_rows` writes each key's outcomes as a sorted list (the multiset); `all_passed` (every outcome `Passed`,
  the list not empty) is the reference's REFSTOP test and step b's part D test; `outcomes_canon` reads an earlier
  folder's test list back sorted; `now_e`'s keys are escaped as `rows.tsv` writes them, and `--expect-keys` compares
  escaped keys. A result that changes, appears or disappears still moves the row; only xunit's document order no longer
  does. 93a's step-c row (`exact:['Passed']` -> `exact:['Failed']`, one test) and the timing rule's classes are unchanged.
- `selftest-v13.sh` section 22 (spec 7 item 22) takes both from the real failing inputs, copied verbatim and held to their
  sums: lines 1 and 168-171 of 783e5759's `Directory.Build.props`, `codes-aid.csproj` at 18345e2b, and 14 results of
  ref-c's trx files. The fake dotnet's build now emulates MSBuild's import of the first `Directory.Build.props` above a
  project as far as `NU1015` needs it; the overrides take `PARTC_COMMIT` from `SELFTEST_PARTC_ENV` when set (22's
  fixture commit with the real `codes-aid.csproj`).

Pre-fix copies under `../work/pre-fix-4/`; the edit scripts and the copied trx table under `../work/fix4-edit/`; the
confined harness (setup, sections 16's and 18's preludes, 18a, 18b, 20 and 22 only: no `launch-v13.sh` or `run-v13.sh`
call, as the fix's brief asked) and its demonstration of the pre-fix `check-step-v13.py` on the same fixtures under
`../work/fix4-harness/`. The self-test is taken again, whole, for the new list before RB-4's retakes (87a); the list
`62c97c31` is superseded (`../work/list-62c97c31.txt`).
""")

rep("""Rebuilt again by v13 fix 3; `24ef011f` is superseded and kept as
   `../work/list-24ef011f.txt`.)""", """Rebuilt again by v13 fix 3; `24ef011f` is superseded and kept as
   `../work/list-24ef011f.txt`. Rebuilt again by v13 fix 4; `62c97c31` is superseded and kept as
   `../work/list-62c97c31.txt`.)""")

rep("""| 2.4 step b (dump, codes aid, classify_c per entry, closure classes + PR-155-15's class, part C's rows) | `run-step-v13.sh` `run_b`, `classify`, `records_root`;""",
    """| 2.4 step b (dump, codes aid built outside the archived tree (v13 fix 4: `AIDROOT`, `AID_PARENT_FILES`), classify_c per entry, closure classes + PR-155-15's class, part C's rows) | `run-step-v13.sh` `run_b`, `classify`, `records_root`;""")
rep("""| 2.5 step c and the timing rule items 1-5 | `run-step-v13.sh` `run_c`,""",
    """| 2.5 step c's rows (a key's outcomes as a sorted list, a pass when every result passed, keys compared escaped: v13 fix 4, `trx_rows`, `all_passed`, `outcomes_canon`) and the timing rule items 1-5 | `run-step-v13.sh` `run_c`,""")
rep("""| 7 self-test items 1-21 | `selftest-v13.sh` sections "== 1." to "== 21." (""",
    """| 7 self-test items 1-22 | `selftest-v13.sh` sections "== 1." to "== 22." (22: RB-4's ref-b and ref-c defects from their real inputs, v13 fix 4; """)
rep("""N-29 `STEPC_ADMIT_MSG`; N-30 `prestart-v13.sh`'s `ref-*` block |""",
    """N-29 `STEPC_ADMIT_MSG`; N-30 `prestart-v13.sh`'s `ref-*` block; N-31 `check-step-v13.py` `trx_rows`/`all_passed`; N-32 `run-step-v13.sh` `AIDROOT` |""")
open(p, "w", encoding="utf-8").write(s)
print("README edited")
