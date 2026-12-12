######## fix
The stop-servers fix is in, and the new **B1_LIST_SHA256 is `1a4c754b0aa559984faec7520883858103dc79085fa9b3a686cae5ad4ef4e2c5`** (26 entries). It supersedes f47884eb. A confined copy of the self-test passed 490 of 490, including all 21 new cases. That run is my check, not RB-3's pass. Nothing gated ran, and no real dotnet, npm, node or network was used.

**Changes**
1. **One dotnet environment** (`lib-v13.sh`): a new function `dotnet_env <folder>` runs every dotnet call with:
   - `PATH` and `DOTNET_ROOT` pointing to `DOTNET_ROOT_DIR`
   - `DOTNET_CLI_TELEMETRY_OPTOUT=1`, `DOTNET_NOLOGO=1`, `DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1`
   - `MSBUILDDISABLENODEREUSE=1`, `DOTNET_CLI_USE_MSBUILD_SERVER=0`, `UseSharedCompilation=false`
   - `TMPDIR=<folder>`, `NUGET_SCRATCH=<folder>/NuGetScratch`, `TZ=UTC`
   - `LANG`, `LANGUAGE`, every `LC_*` and `BROILER_*` unset

   The folder is `$BUILD/.tmp-<label>` (from `dotnet_tmp <label>`). A folder outside `$BUILD`, or one with a `.` or `..` part, is refused with rc 2. For by-hand gated commands such as a retaken smoke, `bash lib-v13.sh dotnet-env <label> <cmd...>` gives the same environment.
2. **Callers:**
   - `run-v13.sh`: stop-servers now runs `dotnet_env "$(dotnet_tmp "$label")" "$DOTNET_BIN" build-server shutdown`, so it uses the same folder as run-step's dotnet for that label.
   - `run-step-v13.sh`: `clean()` is now `dotnet_env "$DTMP"`. Every build, `dotnet test`, tool, vectors, `run_probes.sh`, snippet and `run_test262.py` call goes through it.
   - **Behaviour change:** builds and tests now also get `TZ=UTC` and the locale unset.
   - `machine_record` now takes the folder too. Before, its `dotnet --version` for machine-before ran in the session's environment, which was a second leak.
3. **Audit of the other scripts:**
   - No script runs npm.
   - node runs only inside `run_test262.py`. That is under `clean()` with `--suite-root`, so its download code is never reached.
   - git only reads the repositories, writes objects and refs in `$REPO`/`$WT` and the bundle under `$S/b1`, and reaches the network only in `backup-v13.sh` (ls-remote, fetch, push; spec 5.5). Nothing else needed changing.
4. **Spec** `spec-v13.md` (now 91ccd1c5…):
   - a new revision note at the top
   - 1.2 item 4 (the one environment) and item 6 (the machine record's sdk line)
   - 4.2 (stop-servers' environment)
   - 7 item 2 (cases 2h-2j) and item 16 (16a2-16a3)
   - 7.1: the environment, NuGet's own writes recorded (packages, http-cache, Migrations, NuGet.Config), and a "smoke-1's record" bullet.

   `README.md` has a new section and updated table rows.
5. **Self-test**: the fake dotnet now saves the environment of each call.
   - 2h-2i start a run with a session-like environment (locale and `BROILER_*` set, another `TZ`, telemetry on, its own `TMPDIR`). They check every stop-servers variable and that nothing is written in the caller's `TMPDIR`.
   - 2j checks the refusals.
   - 16a2-16a3 check that run-step's build, stop-servers and the sdk line share one environment, apart from the label's folder.
6. **Records:**
   - The old list is copied at `work/list-f47884eb.txt` and marked superseded.
   - Pre-fix copies are in `work/pre-fix-stopservers/`, the edit scripts in `work/fix1-edit/`, and the harness's `mk.sh`, `harness.out` and `README.txt` in `work/fix1-harness/`.
   - `MANIFEST.sha256` was rebuilt with its earlier scope (44 entries). It now includes `scripts/admit-v13.tsv` and `scripts/terser-digest-v13.txt`, which arrived in `scripts/` after the old manifest.

**Sums**
| File | sha256 |
|---|---|
| `v13/scripts-sha256-v13.txt` | 1a4c754b0aa559984faec7520883858103dc79085fa9b3a686cae5ad4ef4e2c5 |
| `v13/MANIFEST.sha256` | a4924e23be5463fd18c86cf8e8658762221c41987dfba9fccd597dfd69934147 |
| `v13/spec-v13.md` | 91ccd1c5f6979be2ecf52e94c13f3e8a88c0d7860e734a6f15609f8e35c786be |
| `scripts/README.md` | 8a659ce0… |
| `scripts/lib-v13.sh` | efe838c9… |
| `scripts/run-v13.sh` | 7ebb60c2… |
| `scripts/run-step-v13.sh` | 70adec94… |
| `scripts/selftest-v13.sh` | 97fdf370… |
| `b1/notes/v13-fix1-actions.log` | 1e614de87b7c734d285989bd4e85dbb26bad3787a1bbef73c7f315e075419ce3 |
| `b1/notes/actions-v13.log` | 111d81b893b96a3f3b1810540f69d22dae41d8c3c3875757544d33b7aae54701 |
| `work/fix1-harness/harness.out` | 98fafc34fcec83170f89811be470ba9a0f971859450ded48e9ba494c0e255255 |

The cont list is unchanged at 9cc5e521, and `gated.txt` and `running-stages.txt` were not touched.

**Deviations**
- At about 16:32Z I sourced `config-v13.sh` once (unedited) before its V13CHECK. A DEVIATION line in the log records this, and the V13CHECK that followed was OK.
- The container clock read 16:32:57Z at the start, not the 16:40Z in the task text; the log uses the container clock.
- `selftest-v13.sh` keeps its earlier test email addresses at lines 55, 66, 844 and 884-885 (reserved example domains). I added none, and every other file I wrote is clean on both patterns.

**For the session to decide**
- Under 87a the self-test has to be taken again with the new list, and the new list recorded and backed up, before RB-4.
- Whether smoke-1 stands or is taken again. Its own command is unchanged; only stop-servers changed. Its earlier writes are still there: `/root/.cache/deviceid` and the three MachineId caches under `/root/.dotnet`, all dated 16:19:05Z. `/tmp/NuGetScratchroot` is now gone, but I did not remove it.
- I did not add `DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE`. The SDK's background workload-update check would reach nuget.org, but smoke-1 showed no sign of it.

Files:
- /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/scripts/lib-v13.sh
- /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/scripts/run-v13.sh
- /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/scripts/run-step-v13.sh
- /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/scripts/selftest-v13.sh
- /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/scripts/README.md
- /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/spec-v13.md
- /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/scripts-sha256-v13.txt
- /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/MANIFEST.sha256
- /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/work/list-f47884eb.txt
- /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/work/pre-fix-stopservers/
- /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/work/fix1-edit/
- /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/work/fix1-harness/
- /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/notes/v13-fix1-actions.log
- /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/notes/actions-v13.log

######## st
RESULT: the self-test passed with the new list. rc 0, 490 passed, 0 failed.

PRE-CHECK (16:42:07Z): nothing gated was running.
- The real `gated.txt` reads `none 2026-12-11T16:19:05Z`.
- `running-stages.txt` reads `none 2026-12-11T16:20:03Z`.
- No dotnet, launch, run, wrap, run-step, MSBuild or VBCSCompiler process was alive.
- The gate lock was free.
- The v13 list's sha256 was `1a4c754b0aa559984faec7520883858103dc79085fa9b3a686cae5ad4ef4e2c5` (26 entries).

V13CHECK at 16:42:13Z, with B1_LIST_SHA256=1a4c754b: lib-v13.sh OK, selftest-v13.sh OK (97fdf370…).

RUN: `B1_LIST_SHA256=1a4c754b0aa559984faec7520883858103dc79085fa9b3a686cae5ad4ef4e2c5 bash /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/scripts/selftest-v13.sh` ran from 16:42:20Z to 16:43:41Z and returned rc 0.
- Every 2h, 2i, 2j, 16a2 and 16a3 case passed.
- Both `SELFTEST-LIST` lines read `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/scripts-sha256-v13.txt 1a4c754b0aa559984faec7520883858103dc79085fa9b3a686cae5ad4ef4e2c5 26 OK`.
- The summary line is `# selftest-v13.sh: 490 passed, 0 failed, at 2026-12-11T16:43:41Z`.
- The run folder is kept at /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/selftest/run-20261211T164220Z-6696.

TRANSCRIPT: /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/selftest/selftest-v13-1a4c754b.out
- sha256 `547b006f1f786d4c85f002206f8078f08e9bf2e3a1a8c6aaae5b35b7700083c5`, 516 lines, 33220 bytes.
- It has no model-pattern, address-pattern or exact trailer lines.
- The self-test always copies its transcript over `v13/selftest/selftest-v13.out`, which is already listed. So I copied the old file aside before the run. After the run I put the new transcript under the new name above and restored the old bytes at the listed path. The old file is still sha256 `8e162b4943f758a1fc9d09bae25e647d623a776d2837224649856221d16c016b`, and its HASHCHECK is OK. I then removed the side copy.

CONT LIST: /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/scripts/scripts-sha256-cont.txt
- I added one batch, `# batch 2026-12-11T16:44:19Z`, holding one line for the new transcript.
- Its first 17707 bytes still hash to 9cc5e521…, so the earlier entries are unchanged.
- The new sha256 is `65550ad77e33a232d5c6aa681f31cd2e377636631fcdb45a51b1526b3d635fef`, with 97 entries and 18293 bytes.
- HASHCHECK of the new transcript is OK, and `cont-check` is OK. I did not write `cont-recorded.txt`, because the launcher writes that record.

AFTER: `gated.txt` is unchanged and no process from the run is left.
- No scripts were edited, and no real dotnet, npm, node or network was used.
- `/root/.cache/deviceid` and the MachineId caches still have their 16:19:05Z times. TelemetryStorageService is empty, and there is no `/tmp/NuGetScratch*`.

NOTES:
- During the pre-check, at about 16:41Z, I took the real gate lock non-blocking for an instant to see if it was free. It was free and I released it at once; the self-test makes the same check itself. The log records this.
- After the last V13CHECK of `config-v13.sh`, I sourced it read-only once more to scan my own log for model names and addresses. It was unedited, and the log records this too.
- Still for the session to do before RB-4 (87a): record and back up the new list `1a4c754b` and this transcript. It also still has to decide whether smoke-1 stands.

LOGS:
- /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/notes/v13-fix1-actions.log, sha256 98dc942ca752c381a90c8ef68635d938e5fb34b0d61d4145600746abf21ea186
- /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/notes/actions-v13.log, sha256 1319f5e87f24e5c8b82d2a517c5cef37828eddb773e430af837758516d55aa72

######## v
{
 "ok": false,
 "b1_list_sha256": "1a4c754b0aa559984faec7520883858103dc79085fa9b3a686cae5ad4ef4e2c5",
 "cont_sha256": "65550ad77e33a232d5c6aa681f31cd2e377636631fcdb45a51b1526b3d635fef",
 "checks": [
  {
   "name": "diff vs pre-fix-stopservers: only the env fix, its spec/README text and self-test cases",
   "result": "21 of the 26 scripts are byte-identical to work/pre-fix-stopservers/scripts. Five differ: lib-v13.sh, run-v13.sh, run-step-v13.sh, selftest-v13.sh and README.md. lib-v13.sh adds dotnet_tmp, dotnet_assign and dotnet_env, a direct 'dotnet-env' entry, and machine_record's folder argument. run-v13.sh changes only the stop-servers line and its comments. run-step-v13.sh adds DTMP, makes clean() call dotnet_env, routes every dotnet, run_probes.sh and snippet call through clean, and passes DTMP to machine_record; the old global exports are reduced to TMPDIR and NUGET_SCRATCH. selftest-v13.sh adds the fake dotnet's environment dump and cases 2h-2j and 16a2-16a3. The spec diff touches only the revision note, 1.2 items 4 and 6, 4.2, 7 items 2 and 16, and 7.1 (including the smoke-1 record). The README diff is the new section plus table rows. The MANIFEST diff changes only the hashes of the edited files and adds admit-v13.tsv and terser-digest-v13.txt (44 entries, sha256sum -c OK). The old list copy work/list-f47884eb.txt is byte-identical to the pre-fix list (f47884eb).",
   "pass": true
  },
  {
   "name": "every dotnet invocation: telemetry off, TMPDIR confined",
   "result": "I grepped all .sh and .py scripts except selftest for dotnet, DOTNET_BIN, DLL, node, npm, run_test262 and run_probes, and read each hit. Every call goes through dotnet_env: run-step lines 221-223 (builds), 254-255 (dotnet test), 261/280 (tool), 305 (codes aid), 331/378/412 (run_probes.sh), 373 (vectors), 386 (run_test262.py), 404 (snippets); run-v13.sh line 67 (stop-servers); lib-v13.sh line 195 (machine_record sdk line). dotnet_env sets DOTNET_CLI_TELEMETRY_OPTOUT=1, TMPDIR=<folder> and NUGET_SCRATCH, and refuses (rc 2) a folder outside $BUILD or one with a . or .. part. machine_record's only callers (run-step 161, 195, 454) pass $DTMP. No script runs npm, no python script runs dotnet, and NODE_BIN is never used.",
   "pass": true
  },
  {
   "name": "new list covers exactly the folder's files",
   "result": "scripts-sha256-v13.txt sha256 is 1a4c754b0aa559984faec7520883858103dc79085fa9b3a686cae5ad4ef4e2c5. It has 26 entries, and its basenames match 'ls -A scripts' exactly. sha256sum -c is OK for all 26. Compared with f47884eb, only README, lib, run-step, run and selftest changed.",
   "pass": true
  },
  {
   "name": "self-test passed for the new list",
   "result": "selftest/selftest-v13-1a4c754b.out is sha256 547b006f1f786d4c85f002206f8078f08e9bf2e3a1a8c6aaae5b35b7700083c5 (516 lines, 33220 bytes). Both SELFTEST-LIST lines read 1a4c754b, 26 entries, OK. The summary is 490 passed, 0 failed; the earlier pass had 469, which leaves 21 new cases (2h x10, 2i x3, 2j x4, 16a2 x2, 16a3 x2), all PASS. The recorded env-stop-L5.txt and env-build-ref-c.txt in the kept run folder differ only in the label's TMPDIR and NUGET_SCRATCH. selftest-v13.out still has its cont-listed sum 8e162b49.",
   "pass": true
  },
  {
   "name": "cont list appended only",
   "result": "The file is now 65550ad7 (18293 bytes, 97 entries). Its first 17707 bytes hash to 9cc5e521470125d016d7cf10336b6b451d6f8d33b229c3198c7e7326790f66a7, which RB-3-actions.log recorded at 16:17Z. The tail is one batch header plus one line for selftest-v13-1a4c754b.out.",
   "pass": true
  },
  {
   "name": "nothing written outside allowed places (/tmp, TelemetryStorageService, /root/.cache)",
   "result": "/root/.dotnet/TelemetryStorageService is empty. /root/.cache/deviceid and the three /root/.dotnet *.dotnetUserLevelCache files still have the 16:19:05Z times from smoke-1. There is no /tmp/NuGetScratch*. Since 16:30Z nothing new is in /tmp outside /tmp/claude-0 except the host's own logs. Under /root and /home/user, outside /root/.claude, nothing is newer than 16:30Z.",
   "pass": true
  },
  {
   "name": "no gated step ran",
   "result": "gated.txt reads 'none 2026-12-11T16:19:05Z'. Nothing in logs-v13 (gate.log, runs.tsv, commands.log, gate.lock) changed after 16:19:05Z. The real running-stages.txt reads 'none 2026-12-11T16:20:03Z'. No dotnet, MSBuild, VBCSCompiler, run, wrap, run-step, launch or selftest process is alive.",
   "pass": true
  },
  {
   "name": "no model identifier, email or secret in files written",
   "result": "Fails. The new fake-dotnet line in selftest-v13.sh ('env | LC_ALL=C sort > \"$d/env-$en.txt\"') dumps the whole calling environment. The run folder v13/selftest/run-20261211T164220Z-6696 is kept, and 8 files in it now hold the session's full environment: the user's email variable, a GitHub token, a messaging token, and a model identifier. Every future self-test run will repeat this.",
   "pass": false
  }
 ],
 "problems": [
  "selftest-v13.sh has a new fake-dotnet line that dumps the whole calling environment: 'env | LC_ALL=C sort > \"$d/env-$en.txt\"'. The run folder is kept, so the retaken self-test left the session's full environment in 8 files: the user's email variable (CLAUDE_CODE_USER_EMAIL), a GitHub token (GH_TOKEN), CLAUDE_CODE_MESSAGING_TOKEN, and a model identifier (CLAUDE_CODE_MODEL_CAPABILITIES). The files are /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/selftest/run-20261211T164220Z-6696/{env-stop-L5.txt,env-build-ref-c.txt,env-version-ref-c.txt} and .../fake/{env-build-server.txt,env-build.txt,env-test.txt,env-version.txt,env-other.txt}. This breaks the rule of no model identifier or email in any written file, and it writes credentials to disk. The fixer's statement that every other file it wrote was clean did not cover these run-folder files. Fix: have the fake dotnet record only the variables the cases test (the DOTNET_*, MSBUILD*, UseSharedCompilation, NUGET_*, TMPDIR, TZ, PATH, LANG, LANGUAGE, LC_* and BROILER_* names). That changes selftest-v13.sh, which means a new v13 list and another self-test run. The session also decides how to deal with the existing dump files; this read-only pass did not remove them.",
  "Minor: dotnet_env leaves TMP and TEMP set to /tmp and passes the rest of the session environment, tokens included, to dotnet. On Linux .NET and node read TMPDIR first, so the confinement holds, but unsetting TMP and TEMP would make it explicit.",
  "Minor: the README says the fixer's harness was taken under ../selftest/fix1-harness/, which no longer exists. work/fix1-harness/README.txt records that it was deleted."
 ]
}