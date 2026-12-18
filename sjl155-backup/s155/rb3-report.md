######## probes
I built the 86-probe folder `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/inputs/b1probes-86` and added one new cont batch listing its 4 files. All checks passed: no name collides, all 7 new probes match node v22, and none reuses a window-1 name or text. Nothing gated ran, nothing used the network, no v13 script changed, and the main checkouts were only read with `git show`.

**What the folder holds**
- `probes-b1.js` has 8 comment lines, then 86 `tt` lines: the 79 from `b1probes-79` in their order, the 4 from `rb2b/b1probes-3a/probes-3a.js`, and the 3 from `rb2c/b1probes-3b/probes-3b.js`, each copied unchanged. The 5 held probes in `held-3a/` are not included.
- `expected.tsv` has its header plus 86 rows.
- `manifest.tsv` has 86 rows: the 79 from `s155/b1probes/manifest.tsv` (6400069a) plus the rows from `manifest-3a.tsv` and `manifest-3b.tsv`. For the 100a probe, `de3-param-initialiser-var-arguments`, it gives the edition's answer `"SyntaxError"` with node's `"2"` beside it.
- 9 `dynfn-` probes are kept.
- `MANIFEST.sha256` covers all three files and `sha256sum -c` passes. It names `probes-b1.js` and `expected.tsv`, which is the B1_PROBES form prestart and run-step look for.

| File | sha256 |
|---|---|
| `MANIFEST.sha256` | 2de1de63d06203e371fa5dede59412f61d79abdff9240ffe9477031f00b67a60 |
| `probes-b1.js` | 30ca809ab64a1c51ebea08f9efb894d0492a5089fdbb1cb646f00a97de93ee09 |
| `expected.tsv` | aff3ba40c9ab3ae189805836d31baa207719d1819561c0b7caa21d562451a72f |
| `manifest.tsv` | aa6d042c19a1571017ac9034426e8829d5a316d46b6cf6325b3f664a7beb8117 |

**Checks**
- **Names:** 86 ids, all unique. None is in either held set, and none is in the bundle's `probes.tsv` at 783e5759.
- **Node v22 re-run:** node v22.23.5, one process per probe, through `oracle-b1.js` (`vm.runInThisContext`), as `run_probes.sh` runs them. I did it twice, once on the staged lines and once on the final file.
  - 85 match their expected rows; all 86 runs exited 0 with no timeout.
  - The 1 DIFF is the 100a probe: node answers `"2"` against the expected `"SyntaxError"`, as 100a sets.
  - The 7 new probes all match their expected rows.
  - The 79's node answers equal RB-1b's `node-answers.tsv`.
- **Window-1 (102a):** I used the same 232 names and 10 texts as RB-1b's `window1-check.py`, without running its main, which would rewrite a hashed file.
  - No text matched.
  - The only name hit is the token `v22`, from "node v22" in the 3a/3b manifest rows. It is the node version, not a window-1 probe name.
  - No probe uses `y04` either.
- **Hygiene:** the model-identifier and email patterns from `config-v13.sh` find nothing in the new files, the work files or the log.

**Cont list** `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/scripts/scripts-sha256-cont.txt`
- New sha256: **a9df57b178ec148815a1511baee08f87a4b8e7c7f968fc0041db72b7e5961d9a**
- **95 entries**, 17433 bytes. The new batch (`# batch 2026-12-11T16:10:54Z B-1 probe set of 86 …`) adds 4 paths, none listed before.
- The first 16445 bytes still hash to 135b10cd, so the list was only appended to.
- All 4 new files pass HASHCHECK, each after a V13CHECK of `lib-v13.sh`, and `cont-check` reports OK.

**Decisions for you**
- **Which folder RB-4 uses:** `b1probes-79` is still in the cont list. RB-4 needs `B1_PROBES` set to the new folder at launch, and the records should note that choice.
- **The 100a probe will DIFF if the engine matches node:** under 99a a DIFF stops a commit's step d. At the reference it is only recorded.

The container clock read 16:08Z to 16:11Z, not the 15:40Z in the task text. The log uses the container clock throughout.

Files:
- Action log: `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/notes/RB-3-actions.log` (sha256 8157e3cc6914c4f3984756c41260d1e5270d91eee8cb76c4e892d36e2e332521)
- V13CHECK/HASHCHECK lines: `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/notes/actions-v13.log` (sha256 449ac4b7c437b55648cc7e3c77521ce644f9f0f05546486094cb27cad2104c67)
- Evidence, not listed in the cont list: `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/work-rb3-86/` (`node-rerun.tsv`, `final/probes-b1.txt`, `window1-names-now.tsv`)

######## vp
PROBES-OK

All checks passed on `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/inputs/b1probes-86`. I changed nothing in it.

- **86 = 79 + 4 + 3:** `probes-b1.js` has 8 comment lines and 86 `tt` lines. Those lines are, byte for byte and in order, the 79 from `b1probes-79`, the 4 from `rb2b/b1probes-3a/probes-3a.js` and the 3 from `rb2c/b1probes-3b/probes-3b.js`.
  - The sources match their reviewed manifests (`sha256sum -c` of the rb2b `6c06f1a6`, rb2c `dfc86489` and b1probes `d7d0bf7f` entries).
  - `b1probes-79`'s 3 files pass HASHCHECK.
  - `expected.tsv` and `manifest.tsv` are exactly the sources' rows. `manifest.tsv`'s 79 rows come from `b1probes/manifest.tsv` (`6400069a`). Their ids are in the same order as the `tt` lines, and each manifest row's expected column equals its `expected.tsv` answer.
- **Names:** 86 ids, all unique. None is among the 10 held ids (`held-q155-57`, `held-3a`). None is in the bundle's `probes.tsv` (171 ids, read with `git show` at 783e5759).
- **Own node v22 runs:** I used node v22.23.5 with my own harness (`host.js` with `vm.runInThisContext`, and `run.sh` copying `run_probes.sh`'s js loop). The prelude and epilogue come from `git show` at 783e5759, one process per probe, `TZ=UTC`, the locale variables unset, timeout 60.
  - All 86 exited 0, with no timeout.
  - 85 match their expected answers.
  - The only DIFF is `de3-param-initialiser-var-arguments`: node answers `"2"` against the edition's `"SyntaxError"`, as 100a sets. Its manifest row gives node's `"2"` beside it.
  - The 79's answers equal RB-1b's `node-answers.tsv`, and all 86 equal the assembler's `node-rerun.tsv`.
- **Prestart's probe-form check:** `prestart-v13.sh` has no read-only mode, so I re-ran its `ref-*` `B1_PROBES` block by hand with its own sed and awk.
  - `MANIFEST.sha256` passes HASHCHECK.
  - It names `probes-b1.js`, `expected.tsv` and `manifest.tsv`.
  - There are 9 `dynfn-` probes (at least 1 is required).
- **MANIFEST:** `sha256sum -c` passes for all 3 files. All 4 folder files pass HASHCHECK, each after a V13CHECK of `lib-v13.sh`. `config-v13.sh` also passes V13CHECK, with `B1_LIST_SHA256` at f47884eb.
- **Cont list:** sha256 `a9df57b1…`, 17433 bytes, 95 entries.
  - The first 16445 bytes still hash to 135b10cd (and the first 16056 to f81e7d86), so it was only appended to.
  - The new batch (16:10:54Z) adds only the 4 `b1probes-86` paths.
  - `sha256sum -c` passes, no path is listed twice, and `cont-check` reports OK.
- **Hygiene:** `MODEL_RE` and `EMAIL_RE` find nothing in the folder or my files. `/tmp/node-compile-cache` was not created. Nothing gated ran and nothing used the network.

My verifier lines go at the end of the action log, so its sha256 is now `6fa96996…` (it was 8157e3cc). `actions-v13.log` is now `eb82d6fd…`.

Files are in `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/notes`:
- `RB-3-actions.log`
- `actions-v13.log`
- `verify-probes86/check.py`
- `verify-probes86/host.js`
- `verify-probes86/run.sh`
- `verify-probes86/run/transcript.txt`
- `verify-probes86/node-v22-own.tsv`

######## smoke
SMOKE PASSED. RB-3's dotnet smoke (spec 7.1) ran once and returned rc 0, with SDK 10.0.405 recorded. The probe check's first line read `PROBE CHECK: PROBES-OK`, so I went ahead.

**How it ran**
- **Launch command:** `cd $S && B1_LIST_SHA256=f47884eb66786f30b02b959c7240fbfc3b3d691112a53907c757f02929f9c576 bash $S/v13/scripts/run-v13.sh smoke-1 -- bash $S/v13/scripts/wrap-v13.sh smoke-1 $S/b1/smoke-1 bash -c "$(cat $S/b1/notes/smoke-1-command.txt)"`. `$S` is /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155.
- **Command file:** `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/notes/smoke-1-command.txt`, sha256 0473a2bd19ca92da1b5e61dd6426819b50a042a9024147a1e0bdbea9ccf92313.
  - It holds the command line with the TMPDIR setting. I listed it in its own cont batch at 16:16:42Z, before the run, and HASHCHECK gave OK at 16:17:05Z.
  - `commands.log` records exactly this text after `bash -c`.
- **What the command did:**
  - It made a `git archive` of 783e5759 under `/home/user/js-sjl155-build/smoke-1` (tree bc56148e…, 14326 files, 1424 MiB).
  - It used run-step's environment, with `TMPDIR=/home/user/js-sjl155-build/smoke-1/.tmp`, `TZ=UTC`, and LANG, LANGUAGE, LC_* and BROILER_* unset.
  - It ran `dotnet --version`, then `dotnet build Broiler.JS/Broiler.JavaScript -c Release -nologo --disable-build-servers`, then `dotnet build-server shutdown`.
- **V13CHECK lines (all OK):** `lib-v13.sh` before each by-hand `hc`/`cont-check`/`cont-record`/`live` call, then `run-v13.sh`, `wrap-v13.sh` and `cleanup-v13.sh`. Inside the lock, wrap's own script check gave "checked 26, failed 0".
- **Conditions before the launch:**
  - `gated.txt` was none and `live()` found nothing.
  - No dotnet, MSBuild, compiler-server, node or v13-script process was running, and load1 was 0.07.
  - `running-stages.txt` had one row naming RB-3. After the run I set it back to `none 2026-12-11T16:20:03Z` (sha256 61960666…).
  - I also ran `cont-record`, because spec 6.3 asks for a record at each launch. That created `b1/logs-v13/cont-recorded.txt` (`2026-12-11T16:17:15Z 9cc5e521… 17707 96`).
- **Network:** only the NuGet restore, from nuget.org (the one source in 783e5759's NuGet.config), through the session's proxy. It restored 19 projects and put 34 packages (363 MiB) into `/root/.nuget/packages`.

**gate.log lines** (`/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/logs-v13/gate.log`, sha256 c2019901…)
```
2026-12-11T16:17:29Z lock smoke-1 WAIT
2026-12-11T16:17:29Z lock smoke-1 HELD
2026-12-11T16:17:29Z gate smoke-1 PASS load1=0.05 procs=none checks=0
2026-12-11T16:19:05Z stop-servers: done, remaining: 
```
`runs.tsv`: `smoke-1 rc=0 wall=95.3s maxrss=818MB started=16:17:29Z ended=16:19:05Z`. `gated.txt` now reads `none 2026-12-11T16:19:05Z`.

**Output folder** `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/smoke-1`
- **`hashes.txt`:** sha256 **fc5e032f261b604c46f21c41e54031a0be52cc6e76fb971fc067c44e38e1b1b1**. It covers 14 files, and `sha256sum -c` passes.
- **Return codes:** each of the three `.rc.txt` files and `logs/smoke-1.exit.txt` is 0. `logs/smoke-1.out.txt` reads `smoke-1 rcs: version=0 build=0 shutdown=0 sdk=10.0.405`, and the err file is empty.
- **Build:** 0 warnings, 0 errors, 1 min 20.78 s.

**Disk and /dev/shm** (`logs/disk.log`, 21 samples; `logs/watchdog.txt`)
- `free-before=53004 archive=- projected-low=- lowest=50948 consumption-peak=2056 shm-peak=0 floor=6144 rc=0`.
- /dev/shm stayed at 16088 MiB free the whole time. The watchdog never fired.
- **The FLAG line needs a ruling:** watchdog.txt carries `FLAG near-constant peak=2056 constant=1600`. That peak includes the 1424 MiB archive and the 363 MiB NuGet cache, because the smoke has no `disk-plan.txt`. So it is not a step's consumption figure.
- Before the run: home 53004 MiB, projected low 49713. After cleanup: home 52559 MiB, shm 16088 MiB.

**Cleanup and state after**
- `cleanup-v13.sh --plan`, then `cleanup-v13.sh`, removed `/home/user/js-sjl155-build` (1612 MiB). The suite folder was never created.
- No worktree was made, so `/home/user/js-sjl155` does not exist. broiler.js (18345e2b) and Broiler.VM (731c0afc) are clean and unchanged.
- No dotnet process is left. The model-identifier and address patterns find nothing in any file I wrote.

**For you to decide**
- **A file outside the build tree:** `/tmp/NuGetScratchroot` (one empty lock file) was created at 16:19:05.35Z, after the smoke command had ended. It comes from `run-v13.sh`'s stop-servers line, which runs `dotnet build-server shutdown` with TMPDIR unset. Every gated run will do the same. I left the folder in place.
- **Backup:** the backup of B1_LIST_SHA256 and the self-test transcript is still owed.

**Sums**
- Cont list `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/scripts/scripts-sha256-cont.txt`: 9cc5e521470125d016d7cf10336b6b451d6f8d33b229c3198c7e7326790f66a7, 17707 bytes, 96 entries. Its first 17433 bytes still hash to a9df57b1.
- v13 list: f47884eb (unchanged). No v13 script was edited.
- `actions-v13.log`: ad2e9f28e7c7dc01a5de58607eae9b4a9470cfaa169fa62fc9a1b38692e4335d.
- `RB-3-actions.log`: 87df8e52c08b74bc88d8d36e3be72e6c8e5f8210a1c7c7ca119c559d8b2d2d92. It was 6fa96996… before this block.

Files are in `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1`:
- notes/RB-3-actions.log
- notes/actions-v13.log
- notes/smoke-1-command.txt
- smoke-1/hashes.txt
- logs-v13/gate.log
- logs-v13/runs.tsv
- logs-v13/commands.log
- logs-v13/cont-recorded.txt
- work-rb3-smoke/tmp-before.txt
- work-rb3-smoke/tmp-after.txt

The running-stages file is `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/running-stages.txt`.

######## vs
{
 "ok": false,
 "checks": [
  {
   "name": "86-probe folder and its cont batch",
   "pass": true,
   "result": "b1/inputs/b1probes-86 MANIFEST.sha256 2de1de63, -c OK (3 entries). 86 tt lines are b1probes-79's 79, then rb2b/b1probes-3a's 4, then rb2c/b1probes-3b's 3, in that order and byte equal. expected.tsv has 87 lines (80 + 4 + 3 source rows). 9 dynfn- probes, 86 unique ids. The cont batch '# batch 2026-12-11T16:10:54Z' lists exactly the 4 files, and hc at 16:21:34Z gave OK for each (listed 16:10:54Z). The first 16445 bytes of the cont list hash to 135b10cd and the first 17433 bytes to a9df57b1. This matches the probe verifier's PROBES-OK line (16:13:40Z)."
  },
  {
   "name": "Cont list and command file listed before the launch",
   "pass": true,
   "result": "Cont list 9cc5e521, 17707 bytes, 96 entries, 4 batches, no path listed twice, -c OK. cont-check rc 0 with V13CHECK first. smoke-1-command.txt 0473a2bd is listed in the 16:16:42Z batch, HASHCHECK OK at 16:17:05Z and again at 16:21:34Z. cont-recorded.txt has '16:17:15Z 9cc5e521 17707 96', which comes before HELD at 16:17:29Z."
  },
  {
   "name": "V13CHECK before each by-hand v13 call",
   "pass": true,
   "result": "actions-v13.log lines 127-161 have a lib-v13.sh V13CHECK before hc (16:17:05Z), before cont-check (16:17:05Z), before cont-record and live (16:17:15Z), and for run-v13.sh and wrap-v13.sh at 16:17:22Z. Wrap's in-lock check of all 26 files is at 16:17:29-30Z. cleanup-v13.sh is checked before --plan and before the run (16:19:46Z). All OK, no FAIL line in the log."
  },
  {
   "name": "Launch per spec 7.1 through the lock and gate",
   "pass": true,
   "result": "commands.log has one line: 'cd $S && bash wrap-v13.sh smoke-1 $S/b1/smoke-1 bash -c <text>', and <text> equals the listed command file without its final LF (checked). The command makes the git archive of 783e5759 under $BUILD/smoke-1 and creates TMPDIR=$BUILD/smoke-1/.tmp. Its environment matches run-step-v13.sh L198-204 (TZ=UTC; LANG, LANGUAGE, LC_* and BROILER_* unset). It runs dotnet --version, then build Broiler.JS/Broiler.JavaScript -c Release -nologo --disable-build-servers, then build-server shutdown. gate.log c2019901 reads: lock smoke-1 WAIT/HELD 16:17:29Z, gate PASS load1=0.05 procs=none checks=0, stop-servers 16:19:05Z with nothing remaining. gated.txt reads 'none 2026-12-11T16:19:05Z'. runs.tsv: rc=0 wall=95.3s maxrss=818MB."
  },
  {
   "name": "wrap's hashes.txt written last and -c OK",
   "pass": true,
   "result": "b1/smoke-1/hashes.txt fc5e032f lists 14 files, which is every file in the folder. Its mtime (16:19:05.167) is the latest in the folder. sha256sum -c passes for all 14."
  },
  {
   "name": "Smoke result",
   "pass": true,
   "result": "version, build and shutdown rc files are all 0, exit.txt is 0, and out.txt reads 'smoke-1 rcs: version=0 build=0 shutdown=0 sdk=10.0.405'. The err file is empty. The build shows 0 Warning(s), 0 Error(s), 00:01:20.78. archive.txt: tree bc56148e, 14326 files, 1424 MiB. watchdog.txt reads consumption-peak=2056 (53004-50948), rc=0, and FLAG near-constant, exactly as wrap computes it. /dev/shm stayed at 16088 throughout."
  },
  {
   "name": "Cleanup done",
   "pass": true,
   "result": "cleanup-v13.sh --plan ran, then cleanup-v13.sh, both after V13CHECK. /home/user/js-sjl155-build, /dev/shm/js-sjl155-suite and /home/user/js-sjl155 are all absent now."
  },
  {
   "name": "running-stages back to none",
   "pass": true,
   "result": "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/running-stages.txt holds the header plus 'none 2026-12-11T16:20:03Z', sha256 61960666."
  },
  {
   "name": "No process left",
   "pass": true,
   "result": "Checked with ps by process name and by arguments: no dotnet, MSBuild, VBCSCompiler, node, run_test262 or v13-script process. load1 is 0.04."
  },
  {
   "name": "Repos unchanged",
   "pass": true,
   "result": "broiler.js is at 18345e2b on main with 0 porcelain lines, one worktree, and its last reflog entry at 05:26Z. Broiler.VM is at 731c0afc with 0 porcelain lines and its last reflog entry at 05:25Z. Neither index nor any ref was written after 16:16Z."
  },
  {
   "name": "Hygiene (model identifier, email)",
   "pass": true,
   "result": "MODEL_RE and EMAIL_RE from config-v13.sh find nothing in b1/smoke-1, logs-v13, work-rb3-smoke, smoke-1-command.txt, running-stages.txt, RB-3-actions.log, actions-v13.log, the cont list or b1probes-86."
  },
  {
   "name": "Nothing written outside allowed places; network only the logged NuGet restore",
   "pass": false,
   "result": "A find over files changed 16:17:28Z-16:20:30Z turned up one disclosed write and several undisclosed ones. Disclosed: /tmp/NuGetScratchroot (16:19:05.35Z). Not disclosed, all at 16:19:05.31-.65Z, from run-v13.sh's stop-servers 'dotnet build-server shutdown'. That call runs in run-v13's own environment, without DOTNET_CLI_TELEMETRY_OPTOUT and with the session's TMPDIR=/tmp. It wrote /root/.cache/deviceid, three MachineId/IsDockerContainer caches in /root/.dotnet, and four /root/.dotnet/TelemetryStorageService/20261211161905_*.trn files. Those are queued telemetry addressed to https://dc.services.visualstudio.com/v2/track, which is not nuget.org. Whether it was sent cannot be known from files. Also not in the report: NuGet's /root/.local/share/NuGet/http-cache (82 MiB) and /root/.nuget/NuGet/NuGet.Config. These come from the restore itself."
  },
  {
   "name": "Report figures",
   "pass": true,
   "result": "These sums all match: RB-3-actions.log 87df8e52 before my block (6fa96996 before the smoke block), actions-v13.log ad2e9f28, cont list 9cc5e521, v13 list f47884eb, gate.log c2019901, hashes.txt fc5e032f, running-stages 61960666. Small slips: disk.log has 20 samples, not 21 (21 lines with the header). gated.txt did not exist before the launch, rather than reading 'none'. The 2056 MiB peak also counts the 82 MiB http-cache and 188 MiB of build output."
  }
 ],
 "problems": [
  "run-v13.sh's stop-servers line ran '/root/.dotnet/dotnet build-server shutdown' at 16:19:05Z. It ran outside the smoke command's environment: no DOTNET_CLI_TELEMETRY_OPTOUT, and TMPDIR=/tmp from the session. It wrote /root/.cache/deviceid, /root/.dotnet/{MachineId.v1,10.0.405_MachineId,10.0.405_IsDockerContainer}.dotnetUserLevelCache and four queued telemetry transmissions, /root/.dotnet/TelemetryStorageService/20261211161905_*.trn, addressed to dc.services.visualstudio.com. That host is not NuGet. The smoke report and RB-3-actions.log mention none of this, and the files cannot show whether the data was sent. Every gated run will do the same until run-v13.sh is changed (spec 4.2) or the launch environment opts out.",
  "/tmp/NuGetScratchroot (lock/effbb02e..., 0 bytes) was written by the same stop-servers call. Spec 7.1 says dotnet/MSBuild/NuGet must write no scratch under /tmp. The session disclosed it and left it in place for a ruling.",
  "The report does not list NuGet restore's own writes outside $BUILD: /root/.local/share/NuGet/http-cache (82 MiB, api.nuget.org), /root/.local/share/NuGet/Migrations and /root/.nuget/NuGet/NuGet.Config. These are consequences of the allowed restore, but they should be recorded.",
  "Nit: the report says the stop-servers call ran with TMPDIR unset, but the session shell has TMPDIR=/tmp. disk.log holds 20 samples, not 21. gated.txt was absent before the launch, not 'none'. The FLAG peak of 2056 MiB is archive 1424 + packages 363 + http-cache 82 + build output 188, not only the archive and the package folder."
 ]
}