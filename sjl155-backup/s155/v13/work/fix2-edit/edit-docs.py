"""v13 fix 2: exact-replacement edits of spec-v13.md and scripts/README.md (python3 -I -B edit-docs.py <V13>)."""
import sys

v13 = sys.argv[1]


def rep(s, old, new):
    assert s.count(old) == 1, ("count", s.count(old), old[:80])
    return s.replace(old, new)


# ---------------------------------------------------------------- spec
p = v13 + "/spec-v13.md"
s = open(p, encoding="utf-8").read()

s = rep(s, """`f47884eb` the self-test and the smoke were taken with is superseded.*
""", """`f47884eb` the self-test and the smoke were taken with is superseded.*

*Fixed again on 2026-12-11 by v13 fix 2 (on the verifier's problems in `s155/v13-fix1-report.md`), before RB-4;
pre-fix text `work/pre-fix-env2/spec-v13.md`. The self-test's fake dotnet had written its whole calling environment
into the kept run folder, the session's tokens, a user address variable and other secrets with it (the session
deleted those files), and `dotnet_env` still passed the rest of the session's environment, tokens included, to every
dotnet call, with `TMP` and `TEMP` left at the session's. Changed: `dotnet_env` starts its command under `env -i`
with an explicit allowlist, `TMP` and `TEMP` equal to `TMPDIR`, and node's folder on `PATH` only for step e's runner
(1.2 item 4); the self-test's fake dotnet records an allowlist of names and values only, never the whole environment,
and a planted token-named variable is checked absent from every recorded call and its value from every file of the
run folder (7 items 2, 16, 18 and the new 20). A new v13 list follows (6.1); the list `1a4c754b` is superseded.*
""")

s = rep(s, """   4.2), runs through one function, `lib-v13.sh` `dotnet_env <folder>`, and so in exactly one environment: `PATH` and
   `DOTNET_ROOT` to `DOTNET_ROOT_DIR`, `DOTNET_CLI_TELEMETRY_OPTOUT=1`, `DOTNET_NOLOGO=1`,
   `DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1`, the three above, `TMPDIR=<folder>` and `NUGET_SCRATCH=<folder>/NuGetScratch`
   (NuGet's scratch, else `<TMPDIR>/NuGetScratch<user>`), `TZ=UTC`, and `LANG`, `LANGUAGE`, every `LC_*` and
   `BROILER_*` unset (run_probes.sh's `clean()`; step d's `BROILER_VECTORS_REPORT` is set after). The folder is
   `$BUILD/.tmp-<label>` (`dotnet_tmp <label>`), and `dotnet_env` refuses (rc 2) one not strictly under `$BUILD`; the
   step's other tools get the same `TMPDIR` and `NUGET_SCRATCH`. So dotnet,""", """   4.2), runs through one function, `lib-v13.sh` `dotnet_env <folder> [--node]`, and so in exactly one environment,
   which it starts with `env -i` and an explicit allowlist [v13 fix 2], so nothing else of the session's environment
   (no token, key, credential, address or session variable) reaches a build, a test, node or NuGet:
   - passed from the caller when set, by name: `HOME`, `USER`, `LOGNAME`, `SHELL`, the proxy (`HTTPS_PROXY`,
     `HTTP_PROXY`, `NO_PROXY`, each also in lower case) and the CA files (`SSL_CERT_FILE`, `SSL_CERT_DIR`,
     `NODE_EXTRA_CA_CERTS`, `REQUESTS_CA_BUNDLE`, `CURL_CA_BUNDLE`), which the package restore needs to reach its source;
   - `PATH` rebuilt: `DOTNET_ROOT_DIR`, then `/usr/local/bin:/usr/bin:/bin` (python3, git, bash, timeout, env: what
     `run_probes.sh` and `run_test262.py` call besides dotnet), then, with `--node` only (step e's `run_test262.py`,
     for Terser and the reference engine), the folder of `NODE_BIN` as the caller's `PATH` finds it (rc 2 when it is
     not found);
   - set: `DOTNET_ROOT` to `DOTNET_ROOT_DIR`, `DOTNET_CLI_TELEMETRY_OPTOUT=1`, `DOTNET_NOLOGO=1`,
     `DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1`, the three above, `TMPDIR`, `TMP` and `TEMP` all `<folder>`,
     `NUGET_SCRATCH=<folder>/NuGetScratch` (NuGet's scratch, else `<TMPDIR>/NuGetScratch<user>`), `TZ=UTC`.

   Nothing else passes: `LANG`, `LANGUAGE`, every `LC_*` and `BROILER_*` are absent (run_probes.sh's `clean()`) unless
   the call names one in its own `NAME=VALUE` list (step d's `BROILER_VECTORS_REPORT`, the probes' `PROGRAM` and
   `PROBE_SECONDS`). The folder is `$BUILD/.tmp-<label>` (`dotnet_tmp <label>`), and `dotnet_env` refuses (rc 2) one
   not strictly under `$BUILD`; the step's other tools (git, `check-step-v13.py`, `classify_c.py`,
   `compare_parse_corpus.py`), which run outside it, get the same `TMPDIR`, `TMP`, `TEMP` and `NUGET_SCRATCH`. So dotnet,""")

s = rep(s, """   `dotnet_env` refuses a folder outside `$BUILD` (2j).
""", """   `dotnet_env` refuses a folder outside `$BUILD` (2j). [v13 fix 2:] the fake dotnet records an allowlist only, never
   the whole environment: the values of `DOTNET_*`, `MSBUILD*`, `UseSharedCompilation`, `TMPDIR`, `TMP`, `TEMP`,
   `NUGET_*` and `TZ`, `PATH`'s first element, the names alone of `LANG`, `LANGUAGE`, `LC_*`, `BROILER_*` and
   `FAKE_TEST_*`, and a count of the names outside `dotnet_env`'s allowlist; `FAKE_TEST_TOKEN`, with a fake value made
   at run time and never printed, is set for the whole run. Stop-servers' environment has `TMP` and `TEMP` equal to
   `TMPDIR`, no `FAKE_TEST_TOKEN` and no name outside the allowlist, while a control call of the fake outside
   `dotnet_env` sees both; the by-hand `lib-v13.sh dotnet-env` the same; `--node` with `NODE_BIN` not on the `PATH`
   refused (2) (2k).
""")

s = rep(s, """    line is read in it (16a3). [RB-1b:] commit 1's step c reading""", """    line is read in it (16a3). [v13 fix 2:] run-step's build and its `dotnet test` have `TMP` and `TEMP` equal to
    `TMPDIR`, no `FAKE_TEST_TOKEN` and no name outside the allowlist (16a4). [RB-1b:] commit 1's step c reading""")

s = rep(s, """    only when both `--ref` and `--out` resolve under `$V13/selftest` [reconciliation fixer].
""", """    only when both `--ref` and `--out` resolve under `$V13/selftest` [reconciliation fixer]. [v13 fix 2:] the fake
    `run_test262.py` finds the run folder from its own place in the archived tree (no `V13_SELFTEST_ROOT` reaches it
    through `env -i`) and records `TMPDIR`, `TMP`, `TEMP`, `TZ` and `PATH`'s last element: at step e the label's folder
    for all three, `TZ=UTC`, node's folder last (`clean --node`), and no `FAKE_TEST_TOKEN` (18l).
""")

s = rep(s, """    blob `8df1d114`; RB-4's own run is their first exercise, and its verifier's retake (N-13) their check.
""", """    blob `8df1d114`; RB-4's own run is their first exercise, and its verifier's retake (N-13) their check.
20. **No planted secret in a call or a file** [v13 fix 2]: the fake dotnet and the fake runner each add one line per
    call to `fake/planted.log` (the call's kind and whether `FAKE_TEST_TOKEN` was set: its name only): at least 20
    calls, the runner's among them, and none saw it (20a); `grep -rlF` of the planted value over the run folder finds
    no file, and finds the one scratch file it is written to as a control, removed at once (20b).
""")

s = rep(s, """  each dotnet command as `bash $V13/scripts/lib-v13.sh dotnet-env <label> dotnet ...` (the same function, folder""",
        """  each dotnet command as `bash $V13/scripts/lib-v13.sh dotnet-env <label> dotnet ...` (the same function, since v13
  fix 2 also its `env -i` allowlist, so no token or credential of the session reaches the smoke's dotnet; folder""")
open(p, "w", encoding="utf-8").write(s)

# ---------------------------------------------------------------- README
p = v13 + "/scripts/README.md"
s = open(p, encoding="utf-8").read()
s = rep(s, """`../work/pre-fix-stopservers/`; edit scripts under `../work/fix1-edit/`. The confined self-test was taken the same way as
before, under `../selftest/fix1-harness/`, transcript kept as `../work/fix1-harness/harness.out`: the fixer's check, not
RB-3's pass. Under 87a the self-test is taken again for the new list before RB-4; whether smoke-1 stands is the
session's decision (spec 7.1).
""", """`../work/pre-fix-stopservers/`; edit scripts under `../work/fix1-edit/`. The confined self-test was taken the same way as
before, in a run folder under `../selftest/fix1-harness/` that was deleted after the run (its builder `mk.sh`, its
transcript `harness.out` and a `README.txt` are kept in `../work/fix1-harness/`): the fixer's check, not RB-3's pass.
Under 87a the self-test is taken again for the new list before RB-4; whether smoke-1 stands is the session's decision
(spec 7.1).

**v13 fix 2 (2026-12-11, on the verifier's problems after fix 1).** The self-test retaken with the list
`1a4c754b0aa559984faec7520883858103dc79085fa9b3a686cae5ad4ef4e2c5` (kept as `../work/list-1a4c754b.txt`; superseded)
left its fake dotnet's whole-environment dumps in the kept run folder, the session's tokens and a user address variable
among them (the session deleted those files); and `dotnet_env` still handed the rest of the session's environment,
tokens included, to every dotnet call, with `TMP` and `TEMP` left at the session's. Set (spec 1.2 item 4):
- `lib-v13.sh` `dotnet_env <folder> [--node]` starts its command under `env -i` with an allowlist only: `HOME`, `USER`,
  `LOGNAME`, `SHELL`, the proxy (`HTTPS_PROXY`, `HTTP_PROXY`, `NO_PROXY`, each also in lower case) and the CA files
  (`SSL_CERT_FILE`, `SSL_CERT_DIR`, `NODE_EXTRA_CA_CERTS`, `REQUESTS_CA_BUNDLE`, `CURL_CA_BUNDLE`) when set, by name
  (`DOTNET_PASS_NAMES`); `PATH` rebuilt as `DOTNET_ROOT_DIR:/usr/local/bin:/usr/bin:/bin`, plus `NODE_BIN`'s folder with
  `--node`; the v13 settings, now with `TMP` and `TEMP` equal to `TMPDIR`. No token, key, credential, address or
  session variable reaches a build, a test, node or NuGet; `NODE_OPTIONS` and `NODE_PATH` no longer reach node either
  (step e's node runs locally and needs neither).
- `run-step-v13.sh`: step e's `run_test262.py` runs as `clean --node` (Terser and the reference engine); the step's
  global export adds `TMP` and `TEMP`. Checked by name against what the callers run: `run_probes.sh` needs bash,
  timeout, env, python3 and dotnet, and `run_test262.py` python3, dotnet and node (it runs git only with
  `--prioritize-fragile`, which run-step never passes): all on the rebuilt `PATH`; on this machine python3 resolves to
  the same `/usr/local/bin/python3` as before. run-step's own git, `check-step-v13.py`, `classify_c.py` and
  `compare_parse_corpus.py` calls run outside `clean()`, unchanged.
- `selftest-v13.sh`: the fake dotnet records an allowlist of names and values only (no whole-environment dump); the
  fake `run_test262.py` finds the run folder from its own path; `FAKE_TEST_TOKEN` with a fake value is set for the run;
  cases 2k, 16a4, 18l and section 20 (spec 7 items 2, 16, 18, 20).

Pre-fix copies under `../work/pre-fix-env2/`; the edit script under `../work/fix2-edit/`; the confined harness's builder,
transcript and README under `../work/fix2-harness/` (its run folder deleted after the run). The self-test is taken again
for the new list before RB-4 (87a).
""")
s = rep(s, """   Record it in the records and the backup. (Rebuilt by the v13 fixer after RB-3's smoke; the earlier list `f47884eb`
   is superseded and kept as `../work/list-f47884eb.txt`.)""", """   Record it in the records and the backup. (Rebuilt by the v13 fixer after RB-3's smoke; the earlier list `f47884eb`
   is superseded and kept as `../work/list-f47884eb.txt`. Rebuilt again by v13 fix 2; `1a4c754b` is superseded and
   kept as `../work/list-1a4c754b.txt`.)""")
s = rep(s, """`dotnet_env` and `dotnet_tmp` (the one dotnet environment, spec 1.2 item 4)""",
        """`dotnet_env` and `dotnet_tmp` (the one dotnet environment, spec 1.2 item 4: `env -i` with an allowlist, `--node` for step e's runner)""")
s = rep(s, """| 7 self-test items 1-19 | `selftest-v13.sh` sections "== 1." to "== 19." (""", """| 7 self-test items 1-20 | `selftest-v13.sh` sections "== 1." to "== 20." (""")
s = rep(s, """2h-2j stop-servers' dotnet environment and `dotnet_env`'s refusals;""",
        """2h-2k stop-servers' dotnet environment, `dotnet_env`'s refusals and its allowlist (2k: the planted `FAKE_TEST_TOKEN`, a control call);""")
s = rep(s, """(16a2-16a3 its build, stop-servers and the sdk line in one environment),""",
        """(16a2-16a3 its build, stop-servers and the sdk line in one environment; 16a4 the allowlist at the build and the tests; 18l at step e's runner),""")
s = rep(s, """19 the merge, the 12-08 rule and docs-only commits)""", """19 the merge, the 12-08 rule and docs-only commits; 20 no planted value in any recorded call or any file of the run folder)""")
open(p, "w", encoding="utf-8").write(s)
print("ok")
