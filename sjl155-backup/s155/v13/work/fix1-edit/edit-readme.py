# v13-fix1 (after RB-3's smoke): scripts/README.md edits, exact replacements only. argv: README path, new spec sha256.
import sys
p, spec = sys.argv[1], sys.argv[2]
s = open(p, encoding="utf-8").read()
def rep(old, new, n=1):
    global s
    assert s.count(old) == n, (old[:80], s.count(old)); s = s.replace(old, new)

rep("""These scripts implement `../spec-v13.md` (sha256 `2369037e76df8713df1dfe3f9b07618891631251f06422bc8c2290113f1a757a`, after RB-1b's fixer; RB-1b's text""",
    """These scripts implement `../spec-v13.md` (sha256 `%s`, after the v13 fixer that followed RB-3's smoke; RB-1b's fixer's text was `2369037e76df8713df1dfe3f9b07618891631251f06422bc8c2290113f1a757a`; RB-1b's text""" % spec)

rep("""Nothing here is hashed into a list. The session does that.
""", """**The v13 fixer after RB-3's smoke (2026-12-11, on the smoke verifier's problems).** RB-3 took the self-test and the
dotnet smoke with the v13 list `f47884eb66786f30b02b959c7240fbfc3b3d691112a53907c757f02929f9c576` (kept as
`../work/list-f47884eb.txt`; superseded). `run-v13.sh`'s stop-servers line had run `dotnet build-server shutdown` in the
session's own environment (telemetry on, `TMPDIR=/tmp`): it queued telemetry files for `dc.services.visualstudio.com`
under `/root/.dotnet`, wrote `/root/.cache/deviceid` and the MachineId caches, and made `/tmp/NuGetScratchroot`. Set:
one function, `lib-v13.sh` `dotnet_env <folder>` (with `dotnet_tmp <label>` = `$BUILD/.tmp-<label>`), gives every dotnet
invocation the one environment of spec 1.2 item 4: `PATH`/`DOTNET_ROOT` to `DOTNET_ROOT_DIR`,
`DOTNET_CLI_TELEMETRY_OPTOUT=1`, `DOTNET_NOLOGO=1`, `DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1`, `MSBUILDDISABLENODEREUSE=1`,
`DOTNET_CLI_USE_MSBUILD_SERVER=0`, `UseSharedCompilation=false`, `TMPDIR=<folder>`, `NUGET_SCRATCH=<folder>/NuGetScratch`,
`TZ=UTC`, and `LANG`, `LANGUAGE`, `LC_*`, `BROILER_*` unset; a folder not under `$BUILD` is refused. It is used by
`run-v13.sh`'s stop-servers (the run's label, so the folder run-step's dotnet used), by every dotnet call of
`run-step-v13.sh` (`clean()` is now `dotnet_env "$DTMP"`: the builds and `dotnet test` gain `TZ=UTC`, the locale unset,
`DOTNET_SKIP_FIRST_TIME_EXPERIENCE` and `NUGET_SCRATCH`; the tools, `run_probes.sh`, the snippets and `run_test262.py`
gain the last two), and by the machine record's sdk line (`machine_record <title> <folder>`; before, it ran in the
session's environment ahead of run-step's exports). `bash lib-v13.sh dotnet-env <label> <command...>` gives a by-hand
gated command (a retaken smoke) the same environment. The audit of every other dotnet, npm, node and git call found no
other one outside it: no script runs npm (Terser was installed once by hand, step 2); node runs only inside
`run_test262.py` (already under `clean()`, now with the dotnet environment and `--suite-root`, so its download paths
are never taken); git calls read the repositories, write only `$REPO`/`$WT` objects and refs and the bundle under
`$S/b1`, and reach the network only in `backup-v13.sh`'s `ls-remote`, `fetch` and `push` of the backup branch (86a, spec
5.5, between runs). Self-test cases 2h-2j (a session-shaped caller; the fake dotnet records stop-servers' environment)
and 16a2-16a3 (run-step's build, stop-servers and the sdk line in one environment). Pre-fix copies under
`../work/pre-fix-stopservers/`; edit scripts under `../work/fix1-edit/`. The confined self-test was taken the same way as
before, under `../selftest/fix1-harness/`, transcript kept as `../work/fix1-harness/harness.out`: the fixer's check, not
RB-3's pass. Under 87a the self-test is taken again for the new list before RB-4; whether smoke-1 stands is the
session's decision (spec 7.1).

Nothing here is hashed into a list. The session does that.
""")

rep("""| `lib-v13.sh` | `v13c`, `hc`, `dep`, `cont_record`, `cont_check`, `live`, `confine`, `machine_record`,""",
    """| `lib-v13.sh` | `v13c`, `hc`, `dep`, `cont_record`, `cont_check`, `live`, `confine`, `dotnet_env` and `dotnet_tmp` (the one dotnet environment, spec 1.2 item 4), `machine_record`,""")
rep("""| `run-v13.sh` | The lock, idle gate, `gate.log`, `gated.txt`, `commands.log`, `runs.tsv` and `stop-servers`. |""",
    """| `run-v13.sh` | The lock, idle gate, `gate.log`, `gated.txt`, `commands.log`, `runs.tsv` and `stop-servers` (its dotnet in `dotnet_env` with the run's label). |""")
rep("""| 1.2.4 build, its environment, 35c second build,""", """| 1.2.4 build, its environment (`lib-v13.sh` `dotnet_env`, every dotnet call), 35c second build,""")
rep("""| 1.2.6 machine record | `lib-v13.sh` `machine_record`;""", """| 1.2.6 machine record | `lib-v13.sh` `machine_record` (the sdk line in `dotnet_env`);""")
rep("""| 4.2 lock, gate (STALL, SCAN-ERROR), stop-servers, commands.log, runs.tsv; the machine's only gated lock (91a) | `run-v13.sh`;""",
    """| 4.2 lock, gate (STALL, SCAN-ERROR), stop-servers (in the dotnet environment), commands.log, runs.tsv; the machine's only gated lock (91a) | `run-v13.sh`; `lib-v13.sh` `dotnet_env`, `dotnet_tmp`;""")
rep("""16 and 18 run run-step to its end with a fake dotnet,""", """2h-2j stop-servers' dotnet environment and `dotnet_env`'s refusals; 16 and 18 run run-step to its end with a fake dotnet (16a2-16a3 its build, stop-servers and the sdk line in one environment),""")
rep("""| 7.1 dotnet smoke | not a script of this folder: launched by hand through `run-v13.sh` and `wrap-v13.sh` at RB-3 |""",
    """| 7.1 dotnet smoke | not a script of this folder: launched by hand through `run-v13.sh` and `wrap-v13.sh` at RB-3; a retaken smoke runs its dotnet commands through `bash lib-v13.sh dotnet-env <label> ...` |""")
rep("""   folder, `admit-v13.tsv` and `terser-digest-v13.txt` included, and nothing else. Its sha256 is `B1_LIST_SHA256`.
   Record it in the records and the backup.""", """   folder, `admit-v13.tsv` and `terser-digest-v13.txt` included, and nothing else. Its sha256 is `B1_LIST_SHA256`.
   Record it in the records and the backup. (Rebuilt by the v13 fixer after RB-3's smoke; the earlier list `f47884eb`
   is superseded and kept as `../work/list-f47884eb.txt`.)""")
open(p, "w", encoding="utf-8").write(s)
print("readme edited")
