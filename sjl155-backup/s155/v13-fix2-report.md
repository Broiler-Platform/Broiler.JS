######## fix
The allowlist fix is in. The new **B1_LIST_SHA256 is `24ef011ff3ba6ccd31b2fab10e47e86600e76fcce95c2ccd5f1014b06cd3932e`** (26 entries), and it replaces 1a4c754b. A confined copy of the self-test passed 510 of 510, including all 20 new cases. That run is my own check, not the self-test pass 87a requires. Nothing gated ran, and no real dotnet, npm, node or network was used.

**Changes**
1. **`lib-v13.sh` `dotnet_env <folder> [--node]`** now starts the command under `env -i`. Only these get through:
   - From the caller, by name and only if set: HOME, USER, LOGNAME, SHELL; HTTPS_PROXY, HTTP_PROXY and NO_PROXY in both cases; SSL_CERT_FILE, SSL_CERT_DIR, NODE_EXTRA_CA_CERTS, REQUESTS_CA_BUNDLE, CURL_CA_BUNDLE. The names are in `DOTNET_PASS_NAMES`.
   - PATH is rebuilt as `DOTNET_ROOT_DIR:/usr/local/bin:/usr/bin:/bin`. With `--node`, node's folder is added at the end; if node is not found, rc 2.
   - The v13 settings, with TMP and TEMP now set to the folder, the same as TMPDIR.
   - Nothing else passes. LANG, LC_*, BROILER_*, PROGRAM and PROBE_SECONDS only get through when the call names them itself.
2. **`run-step-v13.sh`**:
   - `run_test262.py` now runs as `clean --node`.
   - The step's global export adds TMP and TEMP.
   - I checked what the callers need, by name. `run_probes.sh` needs bash, timeout, env, python3 and dotnet. `run_test262.py` needs python3, dotnet and node. All are on the rebuilt PATH, and python3 is still `/usr/local/bin/python3`.
   - `run_test262.py` only runs git with `--prioritize-fragile`, which is never passed. run-step's own git calls run outside `clean()`.
   - **Behaviour change:** the session's NODE_OPTIONS and NODE_PATH no longer reach node. Node only runs locally here, so this should not matter.
3. **`run-v13.sh`**: only a comment changed.
4. **`selftest-v13.sh`**:
   - The fake dotnet records only allowlisted values: DOTNET_*, MSBUILD*, UseSharedCompilation, TMPDIR, TMP, TEMP, NUGET_* and TZ. It also records PATH's first element, the names only of LANG, LANGUAGE, LC_*, BROILER_* and FAKE_TEST_*, and a count of any other names. It never writes the whole environment.
   - Every call adds one line to `fake/planted.log` saying whether `FAKE_TEST_TOKEN` was set (name only).
   - The fake `run_test262.py` now finds the run folder from its own path. Before, it read `V13_SELFTEST_ROOT`, which `env -i` now blocks.
   - `FAKE_TEST_TOKEN=planted-xyz-$$` is set for the whole run.
   - New cases (my numbering): 2k (x7, including a control call outside `dotnet_env`, the by-hand `dotnet-env` entry and the `--node` refusal), 16a4 (x4), 18n (x4) and section 20 (x5). 20b greps the run folder for the planted value and finds nothing; a control write is found, then removed.
5. **Spec and README**:
   - Spec: a new revision note, 1.2 item 4 rewritten, 7.1's by-hand `dotnet-env` sentence updated, items 2, 16 and 18 extended, and a new item 20.
   - README: a new fix-2 section, step 5, and the table rows. It also fixes the verifier's minor point that the fix1-harness folder no longer exists.
6. **Records**:
   - The old list is copied to `work/list-1a4c754b.txt` and marked superseded. Pre-fix copies are in `work/pre-fix-env2/`.
   - `MANIFEST.sha256` was rebuilt with the same 44 paths, and `sha256sum -c` is OK.

**Secrets**
- I read the environment by name only. I checked that the proxy values carry no user or password part without printing them.
- `work/fix2-edit/scan-secrets.py` looks for this session's secret-named values in memory and prints only names and counts. It found none in the harness run folder (1704 files), all of v13 or all of b1.
- The old run folders hold no `env-*` files.
- None of the files I wrote match the model or email patterns or contain a trailer line.

**Sums**
| File | sha256 |
|---|---|
| `v13/scripts-sha256-v13.txt` | 24ef011ff3ba6ccd31b2fab10e47e86600e76fcce95c2ccd5f1014b06cd3932e |
| `v13/MANIFEST.sha256` | b44e746a1b9df85450f8b8e91447692b5592e7e02a20b62ffdcff8e89c439834 |
| `v13/spec-v13.md` | 0bdcb80832fb437ca37607f06c3b168637be1273dcebf919d252cfe270814afe |
| `scripts/README.md` | 95294d668311af075bcba97de21ac920fa65775fc9878b26c7ca23ea512b182b |
| `scripts/lib-v13.sh` | 6ea6bd0968603cfe770d63c162a90c000f8255799f9a71d5a8b668d0291e4d95 |
| `scripts/run-v13.sh` | b0228b93f78221769aa3e9631a5d0a5fea3c3d78dcd3c1c32c0be33840f7af52 |
| `scripts/run-step-v13.sh` | 6da4175b0b18519d41b7009b434c6f7d159115deef2f92b7907132f12726b775 |
| `scripts/selftest-v13.sh` | 055bc456c746173201523528a5f7648122ab51fca707b0b28d52d7585bf41e53 |
| `work/fix2-harness/harness.out` | 70ce86fffd582d50f6f7e2b2188c8022cc0139f1ab41204f27ebe5ffdff4177e |
| `b1/notes/v13-fix2-actions.log` | 948feb38960cf7b75b949221d1bec0177218536b4bdda03989d2b41379da5829 |
| `b1/notes/actions-v13.log` | dc67c6be6a61d87edb71b53ff040dfe8ebb5027f866605a8d4138ecb96c3072b |

The cont list (65550ad7), `gated.txt` and `running-stages.txt` were not touched. `selftest/selftest-v13.out` is still at 8e162b49.

**Deviations**
- The container clock read 18:43Z at the start, not the 17:10Z in the task text. The log uses the container clock.
- My first harness run used the label 18l for the new runner cases, but 18l and 18m were already in use. I renamed them 18n with `work/fix2-edit/rename-18n.py`, rebuilt the list and ran the harness again. The interim list 987c4ffb also passed 510 of 510 but was only used by that first run, whose folder I deleted.

**For the session to decide**
- Under 87a, the self-test has to be taken again with the new list (24ef011f). The new list and that transcript then need to be recorded and backed up before RB-4.
- Whether smoke-1 stands is still open.

Files are in /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155:
- v13/scripts/lib-v13.sh
- v13/scripts/run-step-v13.sh
- v13/scripts/run-v13.sh
- v13/scripts/selftest-v13.sh
- v13/scripts/README.md
- v13/spec-v13.md
- v13/scripts-sha256-v13.txt
- v13/MANIFEST.sha256
- v13/work/list-1a4c754b.txt
- v13/work/pre-fix-env2/
- v13/work/fix2-edit/ (edit-docs.py, rename-18n.py, scan-secrets.py)
- v13/work/fix2-harness/ (mk.sh, harness.out, README.txt)
- b1/notes/v13-fix2-actions.log
- b1/notes/actions-v13.log

######## st
The self-test passed with the new list 24ef011f: 510 passed, 0 failed, rc 0. The scan of the scratchpad found no secret values. Nothing gated ran, and no real dotnet, npm, node or network was used. I never dumped the environment and never printed or wrote any secret value.

**Before the run (18:56Z, container clock; the task text said 17:10Z)**
- `running-stages.txt` reads `none 2026-12-11T16:20:03Z` and `b1/logs-v13/gated.txt` reads `none 2026-12-11T16:19:05Z`.
- Nothing in `logs-v13` changed after 16:19:05Z.
- No dotnet, MSBuild, VBCSCompiler, node, npm, launch, run, wrap, run-step or selftest process was alive.
- The v13 list and every file sum in the fixer's table matched.
- Before running anything, I read the fake dotnet and the fake `run_test262.py` in `selftest-v13.sh`. Neither dumps the environment. Of the session's variable names, the recorded patterns only match TMPDIR, TMP and TEMP, and none of those is secret-named.

**V13CHECK (18:56:42Z, with the list at 24ef011f)**
- `lib-v13.sh`: OK.
- `selftest-v13.sh` (055bc456): OK.

**Run**
- Command: `B1_LIST_SHA256=24ef011ff3ba6ccd31b2fab10e47e86600e76fcce95c2ccd5f1014b06cd3932e bash .../v13/scripts/selftest-v13.sh`, from 18:56:49Z to 18:58:10Z.
- The new cases 2k, 16a4, 18n, 20a and 20b all passed (20 PASS lines).
- Both SELFTEST-LIST lines (start and end) read `.../v13/scripts-sha256-v13.txt 24ef011ff3ba6ccd31b2fab10e47e86600e76fcce95c2ccd5f1014b06cd3932e 26 OK`.
- The run folder is kept at /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/selftest/run-20261211T185649Z-28798.

**Transcript**
- It is at /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/selftest/selftest-v13-24ef011f.out.
- Its sha256 is `eccdae87db3e254213effb9b08b24b7aeb88754e2d885259f81651e23b70cb42` (537 lines, 34982 bytes).
- It has no model-pattern, address-pattern or trailer lines.
- The self-test always writes over the listed `selftest-v13.out`. As in fix 1, I copied that file aside first and put it back afterwards. It is still at 8e162b49, and I removed the copy.

**Cont list** (/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/scripts/scripts-sha256-cont.txt)
- I added one batch, `# batch 2026-12-11T18:59:15Z`, holding one line for the new transcript.
- Its first 18293 bytes still hash to 65550ad7, so the earlier entries are unchanged.
- The new sha256 is `2beb8dc9c53194cf4905607992dc188ac4e05435b53a5ab48bb361631b608fea`, with 98 entries and 18899 bytes.
- HASHCHECK of the transcript is OK, and `cont-check` is OK. I did not write `cont-recorded.txt`, because the launcher writes that record.

**Secret scan**
- I scanned the whole scratchpad except `dl` with `python3 -I -B`, without following symbolic links. The values were held in memory only.
- It covered 11 secret-named variables with values of 8 or more characters:
  - AWS_ACCESS_KEY_ID
  - AWS_SECRET_ACCESS_KEY
  - BUN_TLS_EXTRA_DISTRUSTED_KEYS
  - CLAUDE_CODE_MESSAGING_TOKEN
  - CLAUDE_CODE_USER_EMAIL
  - CLAUDE_SESSION_INGRESS_TOKEN_FILE
  - CLOUDSDK_AUTH_ACCESS_TOKEN
  - GH_TOKEN
  - GIT_CONFIG_KEY_0, GIT_CONFIG_KEY_1 and GIT_CONFIG_KEY_2
- One more secret-named variable, CCR_AUTO_MODE_USER_ENV_KEYS_FACT, has a value under 8 characters, so it was not scanned.
- It read 129071 regular files (795977518 bytes), skipped 2 non-regular entries and had 0 read errors.
- **It found no hits.** There is nothing to report as a problem.

**After the run**
- `gated.txt` and `running-stages.txt` are unchanged, and no process from the run is left.
- `/root/.cache/deviceid` still has its 16:19:05Z time, and there is no `/tmp/NuGetScratch*`.
- The scripts and the v13 list are unchanged.
- Neither action log nor the cont list matches the model or email pattern.

**Logs**
- /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/notes/v13-fix2-actions.log, now sha256 `e1b87b300fcab59ac7dfed996d260e5b3239ad85045e53717322ec920ecaf3c1`
- /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/notes/actions-v13.log, now sha256 `21bd7bd00a2e7e62fbc2814c28fca79cc7133eb06535a825492b0598cd60d00a`

**Still for the session to do (87a):** record the list 24ef011f and this transcript, and back them up before RB-4. Whether smoke-1 stands is still open.

######## v
{
 "ok": false,
 "b1_list_sha256": "24ef011ff3ba6ccd31b2fab10e47e86600e76fcce95c2ccd5f1014b06cd3932e",
 "cont_sha256": "2beb8dc9c53194cf4905607992dc188ac4e05435b53a5ab48bb361631b608fea",
 "checks": [
  {
   "name": "File sums match the fixer's and runner's tables",
   "pass": true,
   "result": "All match: scripts-sha256-v13.txt 24ef011f (26 entries), MANIFEST b44e746a, spec 0bdcb808, README 95294d66, lib 6ea6bd09, run b0228b93, run-step 6da4175b, selftest 055bc456, harness.out 70ce86ff, v13-fix2-actions.log e1b87b30, actions-v13.log 21bd7bd0, transcript eccdae87, selftest-v13.out 8e162b49 (unchanged), cont list 2beb8dc9."
  },
  {
   "name": "Diff vs pre-fix-env2 limited to the stated changes",
   "pass": true,
   "result": "pre-fix-env2/scripts-sha256-v13.txt and work/list-1a4c754b.txt are both 1a4c754b, and every pre-fix copy matches the old list. Of the 26 scripts, only README, lib-v13.sh, run-step-v13.sh, run-v13.sh (comment only) and selftest-v13.sh changed. The lib diff covers env -i, DOTNET_PASS_NAMES, DOTNET_SYS_PATH, --node, and TMP/TEMP in DOTNET_ASSIGN. The run-step diff covers the comment, the TMP/TEMP export, and clean --node for run_test262.py. The selftest diff covers the allowlist recorder, planted.log, path-based root in the fake runner, FAKE_TEST_TOKEN, and cases 2k, 16a4, 18n and 20. The spec diff covers the revision note, 1.2 item 4, and items 2, 16, 18, 20 and 7.1. The README diff covers the fix-2 section, the list note and the table rows. The MANIFEST has the same 44 paths, and only those 6 lines changed."
  },
  {
   "name": "dotnet_env uses env -i with the allowlist",
   "pass": true,
   "result": "lib-v13.sh line 70: env -i ${keep[@]} PATH=$p ${DOTNET_ASSIGN[@]} \"$@\". keep is built only from DOTNET_PASS_NAMES (HOME USER LOGNAME SHELL, proxy vars in both cases, 5 CA vars). PATH is DOTNET_ROOT_DIR:/usr/local/bin:/usr/bin:/bin, plus node's folder with --node; rc 2 if node is not found."
  },
  {
   "name": "Every dotnet/node call in run-step (and stop-servers, machine_record) goes through dotnet_env",
   "pass": true,
   "result": "Every dotnet build/test/tool/aid/snippet call, both run_probes.sh calls and run_test262.py (clean --node) go through clean() -> dotnet_env. So do run-v13.sh's build-server shutdown and lib machine_record's --version. No other script calls dotnet or node directly."
  },
  {
   "name": "Every python call in run-step goes through dotnet_env (literal reading of the check)",
   "pass": false,
   "result": "FAIL. 12 direct python3 calls in run-step-v13.sh run outside clean() with the session's full environment, tokens included. They are at lines 143, 267, 279, 297, 327, 336, 430, 454, 515, 529, 540 and 544: check-step-v13.py (x7), $TREE/scripts/compliance/compare_parse_corpus.py, $TREE/.partc/classify_c.py and two inline python3 -c. Spec 1.2 item 4 and the README describe this exclusion on purpose. Of these, compare_parse_corpus.py is code from the candidate tree, and it still gets GH_TOKEN and the other secrets."
  },
  {
   "name": "No whole-environment dump in any script",
   "pass": true,
   "result": "I grepped all v13 scripts plus work/fix2-harness/mk.sh and work/fix2-edit/*.py for env, printenv, environ, compgen -e, declare -x and export -p. The only compgen -e is the fake dotnet's allowlist recorder, which prints values only for DOTNET_*, MSBUILD*, UseSharedCompilation, TMPDIR/TMP/TEMP, NUGET_* and TZ. It prints names only for LANG/LC_*/BROILER_*/FAKE_TEST_*, plus a count of the others. Of the session's names, only TMPDIR, TMP and TEMP match the value patterns, and none of the DOTNET_/MSBUILD/NUGET_ names is secret-named. run-step's env.txt is a fixed list of names. The fake runner writes only TMPDIR, TMP, TEMP, TZ and the last PATH element. scan-secrets.py prints only names and counts."
  },
  {
   "name": "Self-test passed for the new list",
   "pass": true,
   "result": "selftest-v13-24ef011f.out (eccdae87, 537 lines, 34982 bytes) has 510 PASS lines and 0 FAIL, ending '510 passed, 0 failed'. Both SELFTEST-LIST lines (start and end) read 24ef011f... 26 OK. There are 20 PASS lines for 2k, 16a4, 18n, 20a and 20b. In the run folder, the env-*.txt records hold allowlisted names only, with 'others 0' for every dotnet_env call. The control call has others 182 and records the name FAKE_TEST_TOKEN. planted.log has 193 absent lines (runner x3) and 1 'control present'. The old run folders hold no env-* files, and nowhere else in the scratchpad has any."
  },
  {
   "name": "Own secret-value scan of the scratchpad (except dl)",
   "pass": true,
   "result": "python3 -I -B, values held in memory only, symlinks not followed. I scanned 14 items: the 11 secret-named variables with values of 8+ characters, the content of the CLAUDE_SESSION_INGRESS_TOKEN_FILE file, and GIT_CONFIG_VALUE_1 and _2. CCR_AUTO_MODE_USER_ENV_KEYS_FACT is under 8 characters and was not scanned. I read 129071 regular files (795980006 bytes), with 2 non-regular entries and 0 read errors. 0 hits. HTTPS_PROXY and https_proxy carry no userinfo."
  },
  {
   "name": "Cont list appended only",
   "pass": true,
   "result": "The first 18293 bytes hash to 65550ad77e33a232d5c6aa681f31cd2e377636631fcdb45a51b1526b3d635fef. The tail adds one '# batch 2026-12-11T18:59:15Z' comment and one entry: eccdae87... for selftest-v13-24ef011f.out, which matches the file. The list now has 98 entries and 18899 bytes, sha256 2beb8dc9."
  },
  {
   "name": "v13 MANIFEST sha256sum -c",
   "pass": true,
   "result": "sha256sum -c --quiet MANIFEST.sha256 is OK for all 44 entries."
  },
  {
   "name": "No leftover processes",
   "pass": true,
   "result": "No dotnet, MSBuild, VBCSCompiler, node, npm, selftest, run-step or launch process is running."
  }
 ],
 "problems": [
  "One check fails as written: not every python call in run-step goes through dotnet_env. 12 direct python3 calls in run-step-v13.sh run outside clean() with the session's full environment, tokens included. They are at lines 143, 267, 279, 297, 327, 336, 430, 454, 515, 529, 540 and 544: check-step-v13.py (x7), compare_parse_corpus.py from the candidate tree ($TREE/scripts/compliance), the pinned $TREE/.partc/classify_c.py and two inline python3 -c. The fix documents this as intentional in spec 1.2 item 4 and the README. compare_parse_corpus.py is code from the candidate tree, and it still receives GH_TOKEN and the other secrets. The session must either accept this exception explicitly or run those calls under env -i too, for example through clean or a token-free wrapper. Every dotnet and node call, run_probes.sh and run_test262.py do go through dotnet_env, and all other checks pass."
 ]
}