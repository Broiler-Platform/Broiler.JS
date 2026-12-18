# v13-fix1 (after RB-3's smoke): spec-v13.md edits, exact replacements only.
import sys
p = sys.argv[1]; s = open(p, encoding="utf-8").read()
def rep(old, new, n=1):
    global s
    assert s.count(old) == n, (old[:80], s.count(old)); s = s.replace(old, new)

rep("""question answered); 10. Each answer's own words are in RECORDS "Records after the loss", answers 91 to 99.*
""", """question answered); 10. Each answer's own words are in RECORDS "Records after the loss", answers 91 to 99.*

*Fixed on 2026-12-11 by the v13 fixer after RB-3's dotnet smoke (`s155/rb3-report.md`, the smoke verifier's problems),
before RB-4; pre-fix text `work/pre-fix-stopservers/spec-v13.md`. `run-v13.sh`'s stop-servers line had run
`dotnet build-server shutdown` in the session's own environment (telemetry on, `TMPDIR=/tmp`): it wrote
`/root/.cache/deviceid`, three MachineId/IsDockerContainer caches and four queued telemetry files under `/root/.dotnet`
(addressed to `dc.services.visualstudio.com`, not NuGet's host) and `/tmp/NuGetScratchroot`. Changed: one dotnet
environment, `lib-v13.sh` `dotnet_env`, for every dotnet invocation of the scripts (1.2 item 4), stop-servers in it
(4.2), the machine record's sdk line in it (1.2 item 6), 7.1's command environment and NuGet's own writes recorded,
and the self-test's items 2 and 16 (the environment a fake dotnet records). A new v13 list follows (6.1); the list
`f47884eb` the self-test and the smoke were taken with is superseded.*
""")

rep("""4. **Build** [NEW v13; the v12 build command is lost]: `dotnet build -c Release --disable-build-servers -nologo` of the
   projects the step needs, inside `$BUILD`, environment as `run_probes.sh` sets it (`DOTNET_CLI_TELEMETRY_OPTOUT=1`,
   `DOTNET_NOLOGO=1`) plus `MSBUILDDISABLENODEREUSE=1 DOTNET_CLI_USE_MSBUILD_SERVER=0 UseSharedCompilation=false`
   [VM-REF lib-w2.sh L16]. A failed build""", """4. **Build** [NEW v13; the v12 build command is lost]: `dotnet build -c Release --disable-build-servers -nologo` of the
   projects the step needs, inside `$BUILD`, environment as `run_probes.sh` sets it (`DOTNET_CLI_TELEMETRY_OPTOUT=1`,
   `DOTNET_NOLOGO=1`) plus `MSBUILDDISABLENODEREUSE=1 DOTNET_CLI_USE_MSBUILD_SERVER=0 UseSharedCompilation=false`
   [VM-REF lib-w2.sh L16]. **The dotnet environment** [NEW v13, v13 fixer after RB-3's smoke]: every dotnet invocation
   of the scripts, direct or through a tool (the builds, `dotnet test`, the step-a tool, the codes aid, the vectors,
   `run_probes.sh`, the snippets, `run_test262.py`; the machine record's sdk line, item 6; `run-v13.sh`'s stop-servers,
   4.2), runs through one function, `lib-v13.sh` `dotnet_env <folder>`, and so in exactly one environment: `PATH` and
   `DOTNET_ROOT` to `DOTNET_ROOT_DIR`, `DOTNET_CLI_TELEMETRY_OPTOUT=1`, `DOTNET_NOLOGO=1`,
   `DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1`, the three above, `TMPDIR=<folder>` and `NUGET_SCRATCH=<folder>/NuGetScratch`
   (NuGet's scratch, else `<TMPDIR>/NuGetScratch<user>`), `TZ=UTC`, and `LANG`, `LANGUAGE`, every `LC_*` and
   `BROILER_*` unset (run_probes.sh's `clean()`; step d's `BROILER_VECTORS_REPORT` is set after). The folder is
   `$BUILD/.tmp-<label>` (`dotnet_tmp <label>`), and `dotnet_env` refuses (rc 2) one not strictly under `$BUILD`; the
   step's other tools get the same `TMPDIR` and `NUGET_SCRATCH`. So dotnet, MSBuild and NuGet write no scratch under
   `/tmp`, queue no telemetry and write no first-run files; NuGet's restore keeps its own folders (7.1). A failed build""")

rep("""6. **Machine record** before and after the step (`machine-before.txt`, `machine-after.txt`: time, `/proc/loadavg`,
   nproc, sdk version, OS,""", """6. **Machine record** before and after the step (`machine-before.txt`, `machine-after.txt`: time, `/proc/loadavg`,
   nproc, sdk version (read in the dotnet environment of item 4, the step's folder), OS,""")

rep("""- After the command: `<UTC> stop-servers: done, remaining: <list>` (`dotnet build-server shutdown`, then the matching
  processes still alive listed, never killed by name) [VM-REF same gate.log files; TRANSCRIPT L165 "no pkill/killall"].""",
"""- After the command: `<UTC> stop-servers: done, remaining: <list>` (`dotnet build-server shutdown`, then the matching
  processes still alive listed, never killed by name) [VM-REF same gate.log files; TRANSCRIPT L165 "no pkill/killall"].
  The shutdown runs in the dotnet environment of 1.2 item 4 with the run's label (`dotnet_env $BUILD/.tmp-<label>`,
  the folder run-step's dotnet used), never in the session's environment [NEW v13, v13 fixer: RB-3's smoke-1 ran it
  with telemetry on and `TMPDIR=/tmp`, which queued telemetry files under `/root/.dotnet`, wrote
  `/root/.cache/deviceid` and made `/tmp/NuGetScratchroot`].""")

rep("""   a fake heavy process gives `procs=<name>`; the waits computed from `gate.log` alone; `stop-servers` line present.""",
"""   a fake heavy process gives `procs=<name>`; the waits computed from `gate.log` alone; `stop-servers` line present.
   [v13 fixer:] a run started with a session-shaped environment (`LANG`, `LANGUAGE`, `LC_*`, `BROILER_*`, another
   `TZ`, telemetry and logo on, `TMPDIR` and `NUGET_SCRATCH` elsewhere): the fake dotnet records stop-servers'
   environment, which has telemetry off, `DOTNET_NOLOGO=1`, `DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1`, `DOTNET_ROOT` and
   the three build-server settings, `TMPDIR=$BUILD/.tmp-<label>` with `NUGET_SCRATCH` under it, `TZ=UTC`, no locale
   or `BROILER_*` variable and `PATH` led by the dotnet folder; nothing is written in the caller's `TMPDIR` (2h, 2i);
   `dotnet_env` refuses a folder outside `$BUILD` (2j).""")

rep("""    set under `dev-only`, and `A3_PREV=ref` refused while `WORK_BASE` is unset (2). [RB-1b:] commit 1's step c reading""",
"""    set under `dev-only`, and `A3_PREV=ref` refused while `WORK_BASE` is unset (2). [v13 fixer:] run-step's build
    and stop-servers' shutdown run in one environment, the label's folder apart (16a2), and the machine record's sdk
    line is read in it (16a3). [RB-1b:] commit 1's step c reading""")

rep("""- **Command**: in a clean `git archive` of `REF_BASE` under `$BUILD/smoke-1` (made inside the command), with run-step's
  environment (`DOTNET_ROOT`, `MSBUILDDISABLENODEREUSE=1`, `DOTNET_CLI_USE_MSBUILD_SERVER=0`, `UseSharedCompilation=false`,
  `TMPDIR=$BUILD/smoke-1/.tmp`, created inside the command as run-step creates its `$BUILD/.tmp-<label>`, so dotnet,
  MSBuild and NuGet write no scratch under `/tmp`, and the clean `TZ=UTC`/`LANG`/`LC_*`/`BROILER_*` environment): `dotnet --version`, then `dotnet build
  Broiler.JS/Broiler.JavaScript -c Release -nologo --disable-build-servers`, then `dotnet build-server shutdown`; package
  restore uses whatever source RB-4's builds use (no new host). Output:""",
"""- **Command**: in a clean `git archive` of `REF_BASE` under `$BUILD/smoke-1` (made inside the command), with run-step's
  environment (`DOTNET_ROOT`, `MSBUILDDISABLENODEREUSE=1`, `DOTNET_CLI_USE_MSBUILD_SERVER=0`, `UseSharedCompilation=false`,
  `TMPDIR=$BUILD/smoke-1/.tmp`, created inside the command as run-step creates its `$BUILD/.tmp-<label>`, so dotnet,
  MSBuild and NuGet write no scratch under `/tmp`, and the clean `TZ=UTC`/`LANG`/`LC_*`/`BROILER_*` environment): `dotnet --version`, then `dotnet build
  Broiler.JS/Broiler.JavaScript -c Release -nologo --disable-build-servers`, then `dotnet build-server shutdown`; package
  restore uses whatever source RB-4's builds use (no new host). [v13 fixer:] run-step's environment is now
  `lib-v13.sh` `dotnet_env` (1.2 item 4), which adds `DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1` and
  `NUGET_SCRATCH=<TMPDIR>/NuGetScratch` and puts `TMPDIR` at `$BUILD/.tmp-<label>`; a smoke taken after this fix runs
  each dotnet command as `bash $V13/scripts/lib-v13.sh dotnet-env <label> dotnet ...` (the same function, folder
  `$BUILD/.tmp-<label>`, the one `run-v13.sh`'s stop-servers then uses), or writes the same assignments out in its
  command line. `run-v13.sh`'s stop-servers after the smoke runs in that environment too (4.2). **Writes outside
  `$BUILD` that the restore itself makes** are recorded, not refused: the package folder `/root/.nuget/packages`, NuGet's
  `http-cache` and `Migrations` under `/root/.local/share/NuGet`, and `/root/.nuget/NuGet/NuGet.Config`; the network
  is the restore's source only (smoke-1: nuget.org through the session's proxy). Output:""")

rep("""  machine fault, not a comparison). It compares nothing and decides no step. Its command line, the `TMPDIR` setting
  included, is written into the stage's notes and cont-listed before it runs.""",
"""  machine fault, not a comparison). It compares nothing and decides no step. Its command line, the `TMPDIR` setting
  included, is written into the stage's notes and cont-listed before it runs.
- **smoke-1's record** [v13 fixer]: smoke-1 (RB-3, 16:17-16:19Z, rc 0, sdk 10.0.405) was taken with the v13 list
  `f47884eb`, whose `run-v13.sh` ran stop-servers in the session's environment; its writes outside `$BUILD`
  (`/root/.cache/deviceid`, `/root/.dotnet/{MachineId.v1,10.0.405_MachineId,10.0.405_IsDockerContainer}.dotnetUserLevelCache`,
  four `/root/.dotnet/TelemetryStorageService/20261211161905_*.trn` files the session deleted, `/tmp/NuGetScratchroot`)
  are the session's to record. Whether smoke-1 stands for the fixed list or is taken again is the session's decision
  (the smoke's own command is unchanged by this fix; its stop-servers is what changed).""")

open(p, "w", encoding="utf-8").write(s)
print("spec edited")
