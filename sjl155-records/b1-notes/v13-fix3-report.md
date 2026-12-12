######## fix
Fix 3 is in. The new **B1_LIST_SHA256 is `62c97c318e0088aad4c7bdff81ceb53318b3dbf3a155014b858c5fbe9207986d`** (26 entries, same paths). It replaces 24ef011f. I ran a confined copy of the self-test, which passed 531 of 531, including all 24 new cases. That run is my own check, not the self-test pass 87a requires. Nothing gated ran, and no real dotnet, npm, node or network was used.

**Changes**
1. **`lib-v13.sh`** has a new `clean_env <folder|-> [NAME=VALUE...] <command...>`. It is `dotnet_env`'s `env -i` without the dotnet settings, the proxy or the CA files.
   - It passes only these, by name and only if set: HOME, USER, LOGNAME and SHELL (in `CLEAN_PASS_NAMES`).
   - It sets PATH to `/usr/local/bin:/usr/bin:/bin` and TZ to UTC.
   - With a folder, it sets TMPDIR, TMP and TEMP to that folder. The folder must lie strictly under `$BUILD`, as for `dotnet_env`, or it returns rc 2. With `-`, none of the three is set.
   - By hand: `bash lib-v13.sh clean-env <label|-> <command...>`.
   - `listed_by`'s inline `python3 -c`, `live()` and the machine record's process line now run under `clean_env -`.
2. **`run-step-v13.sh`**: a new `pyclean()` (`clean_env "$DTMP"`) sits next to DTMP. All 12 direct python3 calls now go through it:
   - `compare_parse_corpus.py` from the candidate tree;
   - the pinned `$TREE/.partc/classify_c.py`;
   - both inline `python3 -c` calls;
   - all seven `check-step-v13.py` calls.
   `run_test262.py` stays in `clean --node`. Only git still runs outside both; it runs no code from a tree.
3. **Other scripts:**
   - `prestart-v13.sh`: the gate scan and both `check-step-v13.py` calls run under `clean_env -`.
   - `run-v13.sh`: both gate scans run under `clean_env -`.
   - `wrap-v13.sh`: the process-tree snapshot runs under `clean_env -`.
   - **The one exception is `run-v13.sh`'s `procs-v13.py measure`.** It starts the step itself, so it has to pass the step's environment through (spec 1.3). A comment in the script says so, and every python call inside the step is cleared on its own.
   - No variable had to be passed by name. I checked by name only: there is no `os.environ`, `getenv` or `tempfile` use in `check-step-v13.py`, in `procs-v13.py`'s scans, or in the real `compare_parse_corpus.py` and `classify_c.py` at 18345e2b (read with `git show`).
4. **`selftest-v13.sh`** (21 cases more than before, plus three changed lines in 20a):
   - The fake `compare_parse_corpus.py` and `classify_c.py` find the run folder from their own path. Each call adds one line to `fake/planted.log` saying only whether FAKE_TEST_TOKEN is set. A `--control` option gives a by-hand control call.
   - **2l (x11):** `clean_env` by hand with a recorder that writes only allowlisted values, the token flag and a count of other names. It also covers `-`, a control call outside `clean_env`, and the three refusals.
   - **18o (x6):** step a's compare call and step b's two classify calls record "absent". The by-hand control calls record "present".
   - **20a:** now also counts compare and classify calls, and leaves out every control kind.
   - **New section 21 (x4):** a static read of the scripts finds 23 python3 calls and none outside `clean_env`, `pyclean` or `clean --node`, except measure. A control copy with a planted bare call gives exactly one finding.
5. **Spec and README:**
   - Spec: a revision note for fix 3; 1.2 item 4 has a new "python environment" paragraph, and the old sentence saying the python tools run outside the cleared environment is removed. Items 2, 18 and 20 are extended, and there is a new item 21.
   - README: a new fix-3 section, the step-5 list note, and updated table rows.
6. **Records:**
   - The old list is kept at `v13/work/list-24ef011f.txt`. Pre-fix copies are in `v13/work/pre-fix-env3/`.
   - The edit scripts are in `v13/work/fix3-edit/`. The harness's `mk.sh`, `harness.out` and `README.txt` are in `v13/work/fix3-harness/`; I deleted the run folder after the scan.
   - `MANIFEST.sha256` was rebuilt with the same 44 paths, and `sha256sum -c` is OK. Eight entries changed: README, lib, prestart, run-step, run, selftest, wrap and the spec.

**Checks**
- **V13CHECK:** lib and config passed against 24ef011f before any edit. All 26 files passed against 62c97c31 before the harness ran, and config passed again before the hygiene scan.
- **Harness:** `planted.log` shows every dotnet, runner, compare and classify call as "absent", and the three control calls as "present". The listed `selftest-v13.out` was not touched.
- **Secret scan:** `scan-secrets.py` (I read it before running it; it holds values in memory and prints names and counts only) found no hits in the harness folder, in v13 or in b1.
- **Machine state:** `/root/.cache/deviceid` keeps its 16:19:05Z time, and there is no `/tmp/NuGetScratch*`.
- **Hygiene:** none of the files I wrote matches the model, address or trailer patterns. The self-test's five address lines are the old placeholder addresses (owner@, selftest@, someone@) and were already there.
- **Environment:** I read it by name only, never dumped it, and never printed or wrote any secret-named value.

**Sums**

| File | sha256 |
|---|---|
| `v13/scripts-sha256-v13.txt` | 62c97c318e0088aad4c7bdff81ceb53318b3dbf3a155014b858c5fbe9207986d |
| `v13/MANIFEST.sha256` | 85d348b71df61f477db4ad57e4c84595e3e463091484e1d9eb1499e359bd8ee6 |
| `v13/spec-v13.md` | d1ae11f39a7d9249e589e3c64bee1eb40649b80f0e5b880558f0d502a49036ef |
| `scripts/README.md` | 7c9aaec1533f142b8c6a71becabbb93ea4cc8c68c574da3b11481a23c6e122e1 |
| `scripts/lib-v13.sh` | e241fd1c889787265bbac2be756befbc804a6c6b5519a75f508c24d4782ddfbb |
| `scripts/run-step-v13.sh` | 5d8b24bfa64e7ce507195dcbe0871c09224d19325af2b04902f1d76ef4c203b6 |
| `scripts/run-v13.sh` | dd8e828c42b267da762ee5bf35256227182708e1e85189b695da9829accf1ec4 |
| `scripts/wrap-v13.sh` | 4d62face3287264610de4880525c76d3f62de966f4ee26cc749fff3a826c0270 |
| `scripts/prestart-v13.sh` | 0acf46d48e99f08a55d7130e87e9343477cdf397b536de9a091f6824d3cc6eb4 |
| `scripts/selftest-v13.sh` | 609938c50f3ce54c69bc1d1a6f72f5f1cd6de0513a1082f2dad8522d7ae39e85 |
| `work/list-24ef011f.txt` | 24ef011ff3ba6ccd31b2fab10e47e86600e76fcce95c2ccd5f1014b06cd3932e |
| `work/fix3-harness/harness.out` | d62a51cd4aeedd1ac27bb08cefc4c4ed23058a71097f40a4caa78fc8e038bb42 |
| `work/fix3-harness/mk.sh` | ff96b4c810a774b1cd88d712909c6f01bc86971d3b91ac4882a2711427fcb224 |
| `work/fix3-harness/README.txt` | 95bc3b6d1afca36782d3ba8f4703e8d509713614aa25e07b5a301b75ca279740 |
| `work/fix3-edit/edit-selftest.py` | 3515e7044ff5aedb09f293b38ad869281709a5d14b5325498e6201ebcb6d82b2 |
| `work/fix3-edit/edit-docs.py` | d8335a911da3de96f9eefd1eb0ea4ac638df4ff17732282b88bc0c0b366131d1 |
| `work/fix3-edit/edit-spec-items.py` | 320d6c3f8e8386cc4e105f21d108f6a64ef9527ca2440b39c96fdf1e35498331 |
| `b1/notes/v13-fix3-actions.log` | 87f2e819ca344f4bb13bda1b9d60a32d2d43f635b1e5ad78b52e308545798eef |
| `b1/notes/actions-v13.log` | 677d146e402c105ace92842849901e68120d0b971f8a926bb2dacceac46a91f5 |

These were not touched: the cont list (2beb8dc9), `selftest-v13.out` (8e162b49), `running-stages.txt` and `gated.txt` (still `none 2026-12-11T16:19:05Z`). No process is left running.

**Deviations**
- The container clock read 19:06Z at the start, not the 19:20Z in the task text. The log uses the container clock.
- I also cleared the python calls in prestart, run, wrap and lib (all v13's own scripts), so that the "every python call" check holds as written, with measure as the only exception.

**For the session to decide**
- Under 87a, the self-test has to be taken again with the list 62c97c31. That list and the transcript then need to be recorded and backed up before RB-4.
- Whether smoke-1 stands is still open.

Files are in /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155:
- v13/scripts/lib-v13.sh
- v13/scripts/run-step-v13.sh
- v13/scripts/run-v13.sh
- v13/scripts/wrap-v13.sh
- v13/scripts/prestart-v13.sh
- v13/scripts/selftest-v13.sh
- v13/scripts/README.md
- v13/spec-v13.md
- v13/scripts-sha256-v13.txt
- v13/MANIFEST.sha256
- v13/work/list-24ef011f.txt
- v13/work/pre-fix-env3/
- v13/work/fix3-edit/ (edit-selftest.py, edit-docs.py, edit-spec-items.py)
- v13/work/fix3-harness/ (mk.sh, harness.out, README.txt)
- b1/notes/v13-fix3-actions.log
- b1/notes/actions-v13.log

######## st
The self-test passed with the new list 62c97c31: 531 passed, 0 failed, rc 0. The scan of the scratchpad found no secret values. Nothing gated ran, and no real dotnet, npm, node or network was used. I never dumped the environment, read it by name only, and never printed or wrote any secret value.

**Before the run (19:14Z by the container clock; the task text said 19:20Z)**
- `running-stages.txt` reads `none 2026-12-11T16:20:03Z`, and `b1/logs-v13/gated.txt` reads `none 2026-12-11T16:19:05Z`.
- Nothing in `logs-v13` is newer than 16:19:05Z.
- No dotnet, MSBuild, VBCSCompiler, node, npm, launch, run, wrap, run-step or selftest process was running.
- The v13 list (26 entries, `sha256sum -c` OK), `selftest-v13.sh` 609938c5, `lib-v13.sh` e241fd1c, `selftest-v13.out` 8e162b49 and the cont list 2beb8dc9 all match the fixer's table.
- I read the self-test's environment recorders before running it. They write values only for DOTNET_*, MSBUILD*, NUGET_*, UseSharedCompilation, TMPDIR, TMP, TEMP, TZ and PATH. Of the session's variable names, only TMPDIR, TMP and TEMP match those patterns, and none of the three is secret-named.

**V13CHECK (19:14:43Z, against 62c97c31)**
- `lib-v13.sh`: OK.
- `selftest-v13.sh`: OK.
- `config-v13.sh`: OK, checked later, before I sourced it read-only for the hygiene patterns.

**Run**
- Command: `B1_LIST_SHA256=62c97c318e0088aad4c7bdff81ceb53318b3dbf3a155014b858c5fbe9207986d bash .../v13/scripts/selftest-v13.sh`, from 19:14:48Z to 19:16:06Z.
- The 24 new cases all passed: 2l (11), 18o (6), 20a (3) and 21 (4).
- Both SELFTEST-LIST lines (start and end) read `.../v13/scripts-sha256-v13.txt 62c97c31... 26 OK`.
- `planted.log` records "absent" for every call: build 75, build-server 6, test 45, version 58, other 6, runner 3, compare 2 and classify 2. The three control calls (control, compare-control, classify-control) record "present", as they should.
- The run folder is kept at `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/selftest/run-20261211T191448Z-24915`.

**Transcript**
- It is at `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/selftest/selftest-v13-62c97c31.out`.
- Its sha256 is `487398c4387fd50923f4cde7ed657f2a5b614129f16603ceca9b0e5b840bc6a3` (559 lines, 36847 bytes).
- It has no model-pattern, address-pattern or trailer lines.
- The self-test always writes over the listed `selftest-v13.out`, so I copied that file aside first and put it back afterwards. It is still at 8e162b49, and I removed the copy and the console capture.

**Cont list** (`/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/scripts/scripts-sha256-cont.txt`)
- I added one batch, `# batch 2026-12-11T19:16:35Z`, holding one line for the new transcript.
- Its first 18899 bytes still hash to 2beb8dc9, so the earlier entries are unchanged.
- The new sha256 is `cdb38510437d71dfb71ce58f1dcc39bb394a482c24070dce2faef09b17a80f3e`, with 99 entries and 19543 bytes.
- HASHCHECK of the transcript is OK, and `cont-check` is OK. I did not write `cont-recorded.txt`, because the launcher writes that record.

**Secret scan**
- I wrote my own scanner for this step: `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/work/fix3-st/scan-scratch.py` (sha256 8a93c595...).
- I ran it with `python3 -I -B` over the whole scratchpad except `dl`, without following symbolic links. It held the values in memory only and printed names, counts and paths only.
- It covered 14 items:
  - AWS_ACCESS_KEY_ID and AWS_SECRET_ACCESS_KEY
  - BUN_TLS_EXTRA_DISTRUSTED_KEYS
  - CLAUDE_CODE_MESSAGING_TOKEN and CLAUDE_CODE_USER_EMAIL
  - CLAUDE_SESSION_INGRESS_TOKEN_FILE, plus the content of the file it names
  - CLOUDSDK_AUTH_ACCESS_TOKEN and GH_TOKEN
  - GIT_CONFIG_KEY_0, _1 and _2
  - GIT_CONFIG_VALUE_1 and _2
- Two values are under 8 characters and were not scanned: CCR_AUTO_MODE_USER_ENV_KEYS_FACT and GIT_CONFIG_VALUE_0.
- It read 130814 regular files (798406371 bytes), skipped 2 non-regular entries and had 0 read errors.
- **It found no hits.**

**After the run**
- `gated.txt` and `running-stages.txt` are unchanged, and nothing in `logs-v13` changed.
- No process from the run is left.
- `/root/.cache/deviceid` still has its 16:19:05Z time, and there is no `/tmp/NuGetScratch*`.
- The v13 list is still 62c97c31 and `MANIFEST.sha256 -c` is OK.
- Neither action log, the cont list nor the scanner matches the model, address or trailer pattern.

**Logs**
- `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/notes/v13-fix3-actions.log`, now sha256 `955a61a075e0b923fab4a5e579ee3f4115882eb16e8099693f01ae1cb0bfb631`. My CONT line gives the batch time as 19:16:3xZ, so a NOTE line after it gives the exact time, 19:16:35Z.
- `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/notes/actions-v13.log`, now sha256 `081bcda9a00a7fefbeeebdf2e2357672594106efdb6857b14f93ab155b994b12`. It holds the three V13CHECK lines and the HASHCHECK line.

**Still for the session to do (87a):** record the list 62c97c31 and this transcript, and back them up before RB-4. Whether smoke-1 stands is still open.

######## v
{
 "ok": true,
 "b1_list_sha256": "62c97c318e0088aad4c7bdff81ceb53318b3dbf3a155014b858c5fbe9207986d",
 "cont_sha256": "cdb38510437d71dfb71ce58f1dcc39bb394a482c24070dce2faef09b17a80f3e",
 "checks": [
  {
   "name": "diff vs pre-fix-env3 limited to the stated change",
   "pass": true,
   "result": "The pre-fix-env3 copies match list 24ef011f (sha256sum -c OK), and pre-fix-env3/scripts-sha256-v13.txt equals work/list-24ef011f.txt (24ef011f). The new list has the same 26 paths. Only 7 script hashes changed (README, lib, prestart, run-step, run, selftest, wrap). The MANIFEST adds the spec for 8 changed entries, with the same paths. lib-v13.sh: clean_env and CLEAN_PASS_NAMES are added; listed_by, live() and machine_record's gate line go under clean_env -; the clean-env CLI case and usage text are new. run-step-v13.sh: pyclean() is added at line 59; 12 python3 lines are prefixed with pyclean; one comment block is rewritten. prestart, run and wrap: python3 calls prefixed with clean_env -, plus the comment about measure in run-v13.sh. selftest: 2l (11), 18o (6), 20a (2 t-lines changed), section 21 (4), and the fake compare/classify recorders. spec: revision note, item 1.2.4 python paragraph, items 2, 18 and 20 extended, new item 21. README: fix-3 section, list note, table rows. No unrelated change."
  },
  {
   "name": "every repo-tree-code invocation under the cleared environment",
   "pass": true,
   "result": "Static grep of all stage .sh files (self-test aside) finds 23 python3 calls, which matches section 21's 'calls 23'. run-step-v13.sh: 144, 273 (compare_parse_corpus.py, candidate tree), 285 (pinned .partc/classify_c.py), 303 and 342 (inline -c), 333, 436, 460, 521, 535, 546 and 550 (check-step) all run under pyclean = clean_env $DTMP (env -i; HOME/USER/LOGNAME/SHELL; PATH=/usr/local/bin:/usr/bin:/bin; TZ=UTC; TMPDIR/TMP/TEMP=$BUILD/.tmp-label). Line 396 run_test262.py runs under clean --node = dotnet_env. lib-v13.sh: 190 (listed_by -c), 233 (live) and 246 (machine_record gate) run under clean_env -. prestart-v13.sh: 60, 72 and 104 run under clean_env -. run-v13.sh: 33 and 71 run under clean_env -; line 58 'procs-v13.py measure' runs with the caller's environment. That is the stated, documented exception: it is v13's own code that starts wrap and run-step, not repository code. wrap-v13.sh: 61 runs under clean_env -. dotnet: run-step 231-233, 264-265, 271, 290, 315, 383 and 414 run under clean = dotnet_env $DTMP; run-v13.sh 70 (build-server shutdown) and lib 241 (sdk line) run under dotnet_env. Repository bash scripts: run_probes.sh at run-step 341, 388 and 422 runs under clean (dotnet_env). No node or npm is called directly. dotnet_env's pass list (HOME USER LOGNAME SHELL, proxy, CA files) holds no secret-named variable. The only things outside a cleared environment are git and measure; git runs no tree code. Other .py tools (check-ref, devcheck, devcmp, mk-admit, mk-tree) are not called from any stage script."
  },
  {
   "name": "self-test passed for the new list",
   "pass": true,
   "result": "selftest-v13-62c97c31.out (sha256 487398c4..., 559 lines, 36847 bytes) reads: 531 passed, 0 failed, at 19:16:06Z. Both SELFTEST-LIST start and end lines read 62c97c31... 26 OK. No FAIL lines. All 2l, 18o, 20a and 21 cases PASS. The kept run folder's fake/planted.log shows every call 'absent': build 75, build-server 6, test 45, version 58, other 6, runner 3, compare 2, classify 2. The control, compare-control and classify-control calls are 'present'. pycalls21.txt reads 'calls 23'. selftest-v13.out is still 8e162b49."
  },
  {
   "name": "secret-value scan clean",
   "pass": true,
   "result": "Python ran with -I -B from stdin; no scanner file was written. It held values in memory only and printed names and counts. It scanned for 12 secret-named values, plus the content of the token file the TOKEN_FILE variable names, over all of s155: 130395 regular files, 294 MB, 0 errors, 0 hits. A second pass covered the whole scratchpad except scratchpad/dl and added GIT_CONFIG_VALUE_*: 0 hits outside dl. The only hit anywhere is the downloaded public file scratchpad/dl/dotnet-install.sh, which dl excludes. Three variables there (CLOUDSDK_AUTH_ACCESS_TOKEN, AWS_SECRET_ACCESS_KEY, AWS_ACCESS_KEY_ID) hold the same placeholder word, which appears once in that public script's ordinary comment text. That is not a leak."
  },
  {
   "name": "cont list appended only",
   "pass": true,
   "result": "scripts-sha256-cont.txt is 19543 bytes with 99 entries, sha256 cdb38510. Its first 18899 bytes hash to 2beb8dc9..., the value fix 2's report records. The tail is one '# batch 2026-12-11T19:16:35Z' comment and one entry, 487398c4... for selftest-v13-62c97c31.out. sha256sum -c over all 99 entries is OK."
  },
  {
   "name": "MANIFEST -c OK",
   "pass": true,
   "result": "MANIFEST.sha256 (85d348b7) passes sha256sum -c with every entry OK. scripts-sha256-v13.txt (62c97c31) passes sha256sum -c with all 26 OK. The record files match the fixer's table: fix3-harness, fix3-edit, list-24ef011f, spec d1ae11f3, and the actions logs 955a61a0 and 081bcda9."
  },
  {
   "name": "machine and gate state",
   "pass": true,
   "result": "running-stages.txt reads 'none 2026-12-11T16:20:03Z'; gated.txt reads 'none 2026-12-11T16:19:05Z'. Nothing in b1/logs-v13 is newer than 16:19:06Z. /root/.cache/deviceid keeps 16:19:05Z, and there is no /tmp/NuGetScratch*. No dotnet, MSBuild, VBCSCompiler, node, npm or v13 stage process is running. The environment was read by name only, and no secret value was printed or written."
  }
 ],
 "problems": [
  "Minor, not blocking: the fix report says 'three changed lines in 20a', but the self-test diff shows two changed t-lines in 20a; 20a's third case, about the runner's calls, is unchanged.",
  "Minor, not blocking: README's fix-3 section says 'step b's classify_c.py (four calls)'. There is one call site (run-step line 285), and the fixture run made 2 classify calls; the 'four' presumably counts a real step b run.",
  "Informational: by design, run-v13.sh line 58 'procs-v13.py measure' and the git calls still run with the session's environment. measure is v13's own code that starts the step, and git runs no tree code. Both are documented."
 ]
}