# v13 scripts: SJL-15.5 B-1 redo (stage RB-1, written on paper)

These scripts implement `../spec-v13.md` (sha256 `91ccd1c5f6979be2ecf52e94c13f3e8a88c0d7860e734a6f15609f8e35c786be`, after the v13 fixer that followed RB-3's smoke; RB-1b's fixer's text was `2369037e76df8713df1dfe3f9b07618891631251f06422bc8c2290113f1a757a`; RB-1b's text, after its update to answers 91a-99a, was `eb0d9188c6acefd6a6e3be3a7720f813b074d2918b7f96f8c143fef3cdebc2f5`; the reconciliation
fixer's text was `2a4026a1a2500a3951b692c2e02b55e6d0449532efda43e967ee44e0ceaec773`; the questions writer's text was `9368183648341dc7ba1557fea980ad818ae9d45c5eeb593c855aabe98d2ef79c`;
the v13 fixer's text was
`3113ed6a4068afcdec25e7e672feead292360aef5e657bb3f9891a632a2c0b44`; RB-1's fixed text was
`d9334d900fd76a4d1ec8b81d77e1f31b62b1e16c8b1f3d11843d5e01ad587fab`, the reviewed draft
`2c992dde67b1ee110b4900de294e3245140d0366c76a15b109f59201e6689bb1`).
They were written on 2026-12-11, reviewed by three lenses and fixed the same day by RB-1's fixer (pre-fix copies under
`../work/pre-fix/`), then fixed again by the v13 fixer on RB-1's verify problems, reconciled with RB-2a (pre-fix copies
under `../work/pre-fix-rb1v2/`). Nothing gated has run: no dotnet, no build. `bash -n` passes on every `.sh` file and
`python3 -I -m py_compile` on copies of the `.py` files under `../work/`. The v13 fixer also ran the self-test's
fixture parts once, confined to `../selftest/fixer-harness/`, kept after the run under `../work/fixer-harness/` (a copy of `selftest-v13.sh` pointed at these scripts and a
harness list; fake dotnet, no network); that run is a fixer's check, not RB-3's pass. The reconciliation fixer then
fixed what two reviews found (pre-fix copies under `../work/pre-fix-recon/`) and ran the fixture parts once more the
same way, confined to `../selftest/recon-harness/` with `TMPDIR` under it and run-time fake-shaped trailers (337
passed, 0 failed), kept after the run under `../work/recon-harness/`. The self-test proper is RB-3's.
Under answer 87a it runs only after the owner's answers (`../OWNER-QUESTIONS-v13.md`) and this file set's review.

**RB-1b (the v13 updater, 2026-12-11, after answers 91a-99a).** The constants are set to the answers
(`WORK_BASE_RULE=ref-783e5759`, `MERGE_RULE=after-commit-2`, `PREV_RULE=admitted-and-predicted`, `B1PROBE_RULE=manifest`,
`SNIPPETS_RULE=dev-and-d`), and the readings the answers need are added: `merge-v13.sh` (97a's merge after commit 2,
spec 5.8), `lib-v13.sh` `freeze_at` (the 12-08 file absent only before the merge) and `docs_hops` (the merge and R1
between 3a and commit 2), the step-c admission of 93a (`check-step-v13.py` `--stepc-admit` and `stepc-admit-check`;
`run-step-v13.sh` requires the list at commit 1), the allow file's form (98a; `allow-check`), and 99a's recorded
moves. Pre-edit copies under `../work/pre-rb1b/`; edit scripts under `../work/rb1b-edit/`. The confined self-test was
taken the same way as before, under `../selftest/rb1b-harness/` (harness builder `../work/rb1b-harness/mk.sh`, run-time
fake-shaped trailers removed after the run), transcript kept as `../work/rb1b-harness/harness.out`; that run is the
updater's check, not RB-3's pass.

**RB-1b's fixer (2026-12-11, on RB-1b's three reviews).** Pre-fix copies under `../work/pre-fix-rb1b/`; edit scripts
under `../work/rb1b-fix-edit/`. Set: 92a's "reading (o)'s warning stop applies from commit 1" (`check-step-v13.py
warnings`, called by `run-step-v13.sh` outside the reference: a build warning the reference's same step lacks, keyed
without its line and column, stops the step, rc 10); 92a's "1b and 1c recorded as not made" (`NOT_MADE_IDS` refused,
`MERGE_BEFORE_IDS="1 1a 2"`); the step-c list's message pattern (`STEPC_ADMIT_MSG`, EE0075's text read from code at
783e5759: the trx message names the CLR type and the error's message, never "SyntaxError"; `--stepc-admit-msg`); the
B-1 probes read at the reference and recorded (`REFDIFF`, `FLAG`; spec 2.6 item 3, the session's reading of 99a);
RB-4's inputs checked by `prestart-v13.sh` before the lock at every `ref-*` launch; `docs_hops` narrowed to 3a and 3b
(`DOCS_HOP_IDS`) with no step input touched (`STEP_INPUT_PATHS`), and a merge id off its listed sum mapped to 91. The
confined self-test was taken the same way, under `../selftest/fixer-rb1b/` (built with `../work/rb1b-harness/mk.sh`,
run-time fake-shaped trailers removed after the run), transcript kept as `../work/rb1b-fix-harness/harness.out`; that
run is the fixer's check, not RB-3's pass.

**The v13 fixer after RB-3's smoke (2026-12-11, on the smoke verifier's problems).** RB-3 took the self-test and the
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
  `compare_parse_corpus.py` calls ran outside `clean()`, unchanged (fix 3 clears the python ones, below).
- `selftest-v13.sh`: the fake dotnet records an allowlist of names and values only (no whole-environment dump); the
  fake `run_test262.py` finds the run folder from its own path; `FAKE_TEST_TOKEN` with a fake value is set for the run;
  cases 2k, 16a4, 18n and section 20 (spec 7 items 2, 16, 18, 20).

Pre-fix copies under `../work/pre-fix-env2/`; the edit script under `../work/fix2-edit/`; the confined harness's builder,
transcript and README under `../work/fix2-harness/` (its run folder deleted after the run). The self-test is taken again
for the new list before RB-4 (87a).

**v13 fix 3 (2026-12-11, on fix 2's verifier's one problem).** Twelve direct python3 calls in `run-step-v13.sh` ran
with the session's whole environment, tokens included: `check-step-v13.py` (seven), two inline `python3 -c`, and the
code of a repository tree, `compare_parse_corpus.py` from the candidate tree and the pinned `classify_c.py` under
`$TREE/.partc`. The list `24ef011ff3ba6ccd31b2fab10e47e86600e76fcce95c2ccd5f1014b06cd3932e` (kept as
`../work/list-24ef011f.txt`) is superseded. Set (spec 1.2 item 4):
- `lib-v13.sh` `clean_env <folder|-> [NAME=VALUE...] <command...>`: `dotnet_env`'s `env -i` without the dotnet
  settings, the proxy or the CA files. It passes `HOME`, `USER`, `LOGNAME` and `SHELL` when set, by name
  (`CLEAN_PASS_NAMES`), sets `PATH=/usr/local/bin:/usr/bin:/bin` and `TZ=UTC`, and with a folder (which must lie
  strictly under `$BUILD`, as for `dotnet_env`; made if missing) `TMPDIR`, `TMP` and `TEMP` all that folder; `-` sets
  none of the three. Nothing else passes. By hand: `bash lib-v13.sh clean-env <label|-> <command...>`.
- `run-step-v13.sh`: `pyclean()` (`clean_env "$DTMP"`, defined beside `DTMP`) runs every python3 call of the step:
  step a's `compare_parse_corpus.py`, step b's `classify_c.py` (four calls), the two inline `python3 -c`, and the seven
  `check-step-v13.py` calls. `run_test262.py` stays in `clean --node`. Only git runs outside both (it runs no code of a
  tree), with the step's exported `TMPDIR`, `TMP`, `TEMP` and `NUGET_SCRATCH`.
- The other v13 scripts' python3 calls run in `clean_env -` too: `lib-v13.sh`'s `listed_by` (an inline `python3 -c`),
  `live` and the machine record's process line; `prestart-v13.sh`'s two `check-step-v13.py` calls and its gate scan;
  `run-v13.sh`'s gate scans; `wrap-v13.sh`'s process-tree snapshot. The one exception is `run-v13.sh`'s
  `procs-v13.py measure`, which starts the step itself (wrap, run-step) and so passes on the step's interface (spec
  1.3); every python call inside the step is cleared on its own. None of these scripts reads a variable: checked by
  name, no `os.environ`, `getenv` or `tempfile` in `check-step-v13.py`, in `procs-v13.py`'s scans, or in
  `compare_parse_corpus.py` and `classify_c.py` at `PARTC_COMMIT` (their imports read with `git show`); everything they
  need is an argument, so no variable had to be passed by name.
- `selftest-v13.sh`: 2l takes `clean_env` by hand with a python recorder (allowlisted values, whether
  `FAKE_TEST_TOKEN` is set, a count of other names; a control call outside it) and its refusals; the fixture's fake
  `compare_parse_corpus.py` and `classify_c.py` add one line per call to `fake/planted.log` (whether `FAKE_TEST_TOKEN`
  is set, its name only) and 18o checks steps a and b ran them without it, with a by-hand control call of each that
  sees it; 20a counts their calls and excludes every control kind; section 21 reads the stage scripts and finds no
  python3 call outside `clean_env`, `pyclean` or `clean --node` but `procs-v13.py measure`, with a control copy that
  holds a bare call (spec 7 items 2, 18, 20 and the new 21).

Pre-fix copies under `../work/pre-fix-env3/`; the edit scripts under `../work/fix3-edit/`; the confined harness's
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

**v13 fix 5 (2026-12-12, the owner's answer 105a to Q-155-62, "Read against the reference").** RB-4's first taking
recorded 11 B-1 probes that DIFF from their manifest at the reference; commit 1's design moves nine. Of the other two,
`ff2-arrow-destructured` (reference `undefined`, manifest `5`) is moved by no design (a failed prediction of the commit 1
and 2 designs, recorded by 105a as a base-engine residual), and `blockargs-arrow-non-simple-after` (reference
`THROWS TypeError: undefined is not a function`, manifest `"function|fn"`) only by 3a's. 105a reads the first against the
reference's answer at every commit and the second against it until 3a and against its manifest from 3a; any other move
stops; 99a stands for every other probe. Set (spec 2.6 item 3, 4.4, N-33):
- `config-v13.sh`: `B1REF_LIST` (`$S/b1/notes/dated/b1probe-ref-2026-12-12.tsv`, the companion list of the dated text
  `dated-2026-12-12-b1probes-reference.md` beside it), `B1REF_PROBES` (105a's two probes, the only ones a `reference` row
  may name) and `B1REF_COMMIT_ORDER` (`1 1a 1b 1c 2 3a 3b 3c 3d 3e 3f 3g`, the order the list's ranges are read in).
- `check-step-v13.py`: `b1ref-check` (the list's form: the header `probe TAB from-commit TAB to-commit TAB read-against`,
  four fields, ids in the order, `to-commit` `*` for its last id, `reference` or `manifest`, no overlapping rows of one
  probe, at least one `reference` row); `check --b1ref-list --b1ref-order --b1ref-probes --commit-id` at a commit's step
  d (under `--b1probe-rule manifest` only, the commit id in the order): a listed probe inside a `reference` row is
  compared with the reference folder's `rows.tsv` answer, equal an `INFO ... read against the reference (105a)` line, a
  move a STOP (stops row side `reference-105a`), no reference answer or no reading a STOP; outside it 99a's manifest rule
  (a `manifest` row named in the line). In reference mode the list is noted in the head and not read; the reference
  records `REFDIFF` and `FLAG` as before.
- `prestart-v13.sh`: a commit's launch (commit not `REF_BASE`) is refused (91) while the list is missing, not at
  HASHCHECK OK, or not of its form; a reference launch, retake or smoke (`REF_BASE`) notes it is not read.
- `run-step-v13.sh`: a commit's step d is refused while the commit id is outside the order (2), or the list is missing,
  not at HASHCHECK OK, not of its form, or not in a cont list recorded by the first launch of a commit other than the
  reference's (91; 105a's "written before commit 1"); it then passes the list to check-step. `env.txt` names the list.
- `selftest-v13.sh` section 23 (spec 7 item 23): check-step's branches on fixture folders with the first taking's answers,
  `b1ref-check` on the fixture and on the real dated list and on eleven malformed lists, and prestart's and run-step's
  refusals end to end; `selftest-overrides.sh` takes `B1REF_LIST` from `SELFTEST_B1REF_LIST_ENV` when set.

The first taking's trees are kept as records, not baselines, under `$S/ref-list62c97c31-20261212` and
`$S/ref-verify-list62c97c31-20261212` (session reading (xxii); moved unchanged under a DEPARTURE line, file lists in
`b1/work-rb4/`); they lie outside `CONFINE_ROOTS` and no script reads them. Pre-fix copies under `../work/pre-fix-5/`; the
edit scripts, section 23's draft and the list builder under `../work/fix5-edit/`. The list `0e8f4607` is superseded
(`../work/list-0e8f4607.txt`). Before RB-4's retake the session lists the dated text and `B1REF_LIST` in the cont list.

**v13 fix 6 (2026-12-12, fix 5's review: should-fix 2, 4 and 5).** Set (spec 5.1, 3, 2.6 item 3, N-34):
- `devcheck-v13.py`: optional, all five together, `--b1ref-list --b1ref-order --b1ref-probes --commit-id --ref` (config
  `B1REF_LIST`, `B1REF_COMMIT_ORDER`, `B1REF_PROBES`, the candidate's id, `"$REF/d"`). The list is read with check-step's own
  `read_b1ref_list` and `b1ref_row`, copied as their exact source text by `../work/fix6-edit/mk-devcheck.py` (self-test
  24i2 compares them): a listed probe at a commit inside a `reference` row is `EQUAL` when its answer (escaped as
  `rows.tsv` writes it) equals the retaken `$REF/d/rows.tsv` answer (read at its `hashes.txt`), counted toward "b1 probes
  required" in place of a MATCH, and NOT CLEAN on a move, on no reference answer or on no reading; outside it 99a's MATCH
  rule (a DIFF line naming a `manifest` row). Refused (2): a commit id outside the order, the options incomplete,
  `--b1-probes none`, a malformed list (`B1REF-REFUSED`), a `--ref` other than the real `$S/ref/d` or a folder named `d`
  under `$V13/selftest` (`B1REF-REF-REFUSED`), a reference `rows.tsv` off its hashes. Usage errors and a bad expected row
  are now rc 2, as the docstring said (they were rc 1, NOT CLEAN's code).
- `check-ref-v13.py facts`: `--b1ref-recorded <file> --b1ref-probes '<ids>'` are required; the retaken `$REF/d`'s answer of
  each probe is compared with the file (config `B1REF_RECORDED`, `$S/b1/notes/dated/b1probe-ref-recorded-2026-12-12.tsv`:
  the header `probe TAB recorded-answer`, the two probes once each): equal `OK ... REF105A`; otherwise `REF105A-DIFF` and
  rc 10 (RB-4 stops to the session, which brings it to the owner before commit 1); a file not of that form
  `REF105A-REFUSED`, rc 2. `facts` and `retake` refuse (`REF-PATH-REFUSED`, 2) any `--ref` but the real `$S/ref` and any
  `--verify` but the real `$S/ref-verify`, unless under `$V13/selftest`.
- `config-v13.sh`: `B1REF_RECORDED` (rebased in self-test mode).
- The dated text: a corrected copy `$S/b1/notes/dated/dated-2026-12-12-b1probes-reference-r2.md` (item 4's four rows
  indented three spaces under their fence, and a one-line note naming the superseded path and why; otherwise
  byte-identical; built by `../work/fix6-edit/mk-dated-r2.py`); the old text is kept, and `B1REF_LIST` does not move.
- `selftest-v13.sh` section 24 (spec 7 item 24); section 18's facts fixtures carry the two probes and a recorded file.

Pre-fix copies under `../work/pre-fix-6/`; the edit scripts under `../work/fix6-edit/`. The list `b35620e6` is superseded
(`../work/list-b35620e6.txt`). Before RB-4's retake the session lists the corrected dated text and `B1REF_RECORDED` in the
cont list, with the new self-test's transcript; the recorded file's form is checked by self-test 24n (facts reads it
only once `$REF/d` exists).

**v13 fix 7 (2026-12-13, answers 111a and 112a, ruling (xxxvii)).** RB-5a-1r's commit-1 step d stopped on 32 engine
vectors that moved exactly as listed: `mk-admit-v13.py` wrote their answer as `glob:match|*`, but `VectorRun.Report` at
783e5759 writes a match of a vector carrying a `divergence.<engine>` field as `match (divergence no longer holds)|<rendered>`
(spec 2.6 item 1, N-35). Set:
- `mk-admit-v13.py`: the 37 vector rows (part-e.tsv's 34 and 12-06's three, 53a) carry `glob:match (divergence no longer
  holds)|*` (constants `VEC_REF`, `VEC_NOW`); `admit-v13.tsv` regenerated by step 1's command (run in `bash lib-v13.sh
  clean-env -`), 34820515 -> 95a4e21b, those 37 answer cells only. Every other `glob:` pattern mk-admit writes was reread
  against the real report forms (ruling (xxxvii)): no other mismatch.
- `selftest-v13.sh` section 25 (spec 7 item 25): RB-5a-1r's 32 real rows, held to their sums; the pre-fix pattern gives
  exactly the 32 real STOP lines, the real list 32 NOTEs; a plain `match|*` control row is still a NOTE; a move to another
  error, to `difference`, or a plain match of a part-E vector still stops.
- 112a's dated text `$S/b1/notes/dated/design-1-1c-amendment-2026-12-13-112a.md` (8.1 a's P prediction gains
  `a|P|T041624|module`, EE0168 -> EE0170); no script reads it; listed in the cont list before any retake of step a.

Pre-fix copies under `../work/pre-fix-7/` (of 8c9058dd) and `../work/pre-fix-7c/` (of the fixer's e93d85b0, before the
close's documentation lines); the edit scripts, fixtures and the dry readings under `../work/fix7-edit/`,
`../work/fix7-harness/` and `../work/fix7-dry/`. The lists `8c9058dd` and `e93d85b0` are superseded
(`../work/list-8c9058dd.txt`, `../work/list-e93d85b0.txt`).

**v13 fix 8 (2026-12-14, answer 125a).** *(Paragraph written at v13 fix 10, one of fix 8's deferred documentation
items.)* Commit 3a's step d stopped on 29 designed snippet moves (Q-155-7, answered 125a). Set: `mk-admit-v13.py`
`dated_125a()` reads the 29-row block `admit-125a` of `$S/rb6a/design-3a-amendment-2026-12-14-125a.md` (pinned
`DATED_125A`, 1b5d3f24) and appends 29 `d|snippet` rows, `exact:` on both sides, after every other line; `admit-v13.tsv`
regenerated by step 1's command inside `bash lib-v13.sh clean-env -`, 95a4e21b -> d38bb7a8, those 29 lines added; self-test
section 26. Pre-fix copies under `../work/pre-fix-8/`; edits, harness and dry readings under `../work/fix8-edit/`,
`../work/fix8-harness/` and `../work/fix8-dry/`. The list `424423fb` is superseded (`../work/list-424423fb.txt`); the
fixer's intermediate `9c445d6e` is kept (`../work/list-9c445d6e.txt`).

**v13 fix 9 (2026-12-15, answer 129a).** *(Paragraph written at v13 fix 10.)* Commit 3b's step d stopped on four snippet
moves (Q-155-86, answered 129a). Set: `dated_129a()` beside `dated_125a()` reads the 4-row block `admit-129a` of
`$S/rb9c/design-3b-amendment-2026-12-15-129a.md` (pinned `DATED_129A`, bae9fbbd); `main()` refuses a key in both texts and
appends the 4 rows after 125a's; `admit-v13.tsv` d38bb7a8 -> 50e926de, those 4 lines added; self-test section 27 (section
26 reads 125a's rows by source). Pre-fix copies under `../work/pre-fix-9/`; edits, harness, dry readings and the close
under `../work/fix9-edit/`, `../work/fix9-harness/`, `../work/fix9-dry/` and `../work/fix9-close/`. The list `4fc1838b` is
superseded (`../work/list-4fc1838b.txt`); the fixer's intermediate `c050c1e9` is kept (`../work/list-c050c1e9.txt`).

**v13 fix 10 (2026-12-15, answer 130a; rulings (lxx), (lxxi)(6)).** R3 f711a2b0, a docs-only records commit, stands on
commit 3b 541ebb42, so 3c's steps reach their previous gated commit through one docs-only commit, which `docs_hops`
refused for every id but 3a and 3b. Set: `lib-v13.sh` `DOCS_HOP_ONE_IDS="3c"` beside `docs_hops` (not in
`config-v13.sh`, which is unchanged): an id in it may stand over at most one first-parent commit, docs only, touching no
`STEP_INPUT_PATHS`, never a merge; the ids of `DOCS_HOP_IDS` (`3a 3b`) keep `DOCS_HOPS_MAX` and the merge rule; any other
id is refused as before. Not taken: `DOCS_HOP_IDS="3a 3b 3c"` with a per-id hop count in `config-v13.sh` (an edit of the
configuration file, which the stage neither reads nor edits by hand). Self-test 19r on the real commits, read through a
throwaway bare store's alternates file. With it, the deferred v13 nits ((lxviii)(2)): `mk-admit-v13.py` says rc 1 where
it said rc 2 (its docstring and the 125a comment) and names the two dated texts in `admit-v13.tsv`'s header line
(regenerated by step 1's command, 50e926de -> fec84c53, line 1 only); self-test 6m, 26b, 26c, 26h, 26i, 27a, 27f, 27g, 27h
and 27i; these three paragraphs, step 5's list history, spec's header paragraphs and N-36/N-37. Pre-fix copies under
`../work/pre-fix-10/`; edits, harness and the throwaway stores under `../work/fix10-edit/`, `../work/fix10-harness/` and
`../work/fix10-st/`; the dry `docs_hops` reading under `../work/fix10-dry/`. The list `91cb181a` is superseded
(`../work/list-91cb181a.txt`); the fixer's intermediates `9b0f97bf` and `b320e1b4` are kept (`../work/list-9b0f97bf.txt`,
`../work/list-b320e1b4.txt`).

**Close of v13 fix 10 (2026-12-15).** *(Read with every fix 10 note in this file: the paragraph above, step 1, step 5, the
1.2 items 7-9 row, the self-test row and R-26.)* That `DOCS_HOP_ONE_IDS`, held in `lib-v13.sh`, carries out ruling
(lxx)'s words "DOCS_HOP_IDS gains 3c" is the fixer's reading; the session's ruling on it is pending (fix 10 report,
section 12.3 item 1), and if it is not taken, the config route needs an owner question and a named exception for
`config-v13.sh`. The allowance is by id and count, as 3a's and 3b's are: 3c may stand over any one docs-only commit
that is not a merge and touches no `STEP_INPUT_PATHS`; R3 is the case it was made for, not an id it checks. Self-test
19r: the default run reads the real repository's object store, read only, through the alternates file; if R3, 3b, R2 or
3a cannot be read there, 19r1-19r8 each record a FAIL and the script runs on; 19r2 checks the refusal's 130a suffix;
19r8, 3c over one commit that changes a path outside `docs/`, is refused. The list `d2705d11` is superseded
(`../work/list-d2705d11.txt`); the close's copies and diffs under `../work/fix10-close/`.

**v13 fix 11 (2026-12-15, answer 136a; ruling (lxxvii)).** Commit 3c's step c stopped on the timing test alone (9.4x,
2956 ms against 315 ms) and its same-binary 35c rerun passed; 3c is outside 90a's `STEPC_90A_COMMITS`, so run-step wrote
the 35c/73a stop (`c/STEPC.txt` 'stop', the run's exit rc 10) and `commit-candidate-v13.sh` refused the folder. 136a reads
that taking as host timing for 3c only: the label map takes c -> c-35c and the stage goes on. Set: `lib-v13.sh` holds
`STEPC_OWNER_IDS="3c"` beside `DOCS_HOP_ONE_IDS` (not in `config-v13.sh`, unchanged), the dated text
`../docs/stepc-owner-136a-2026-12-15.md` pinned by its sum, `stepc_owner_expect` (the record a folder's figures give) and
`stepc_owner` (the check); `commit-candidate-v13.sh` accepts step c's run exit rc 10 and maps c -> c-35c, as for 90a's
fail-then-pass, only when `stepc_owner` accepts the folder: the id listed; `c/STEPC.txt` 'stop' at rc 10; the timing key
the only stop key; c-35c passed at its hashes with run-step's stop-outside-90a line; the record `stepc-owner.txt` byte-equal
to the expected one, at HASHCHECK OK and in a recorded cont list by step d's first launch in the folder. Both takings
failed, another stop key, an id not listed (3d-3g) and a record missing, unlisted, listed late or naming other figures
are each refused by their own branch. On that route steps a, b and c may name `STEPC_OWNER_PRIOR_LIST` (`c67f0b3d`,
the list this fix supersedes, under which RB-16 took them) in place of the current list, which commit-candidate otherwise
requires of every step; d and the e steps name the current list (self-test 9q-9s). `run-step-v13.sh` reads nothing of its own folder's step c, so d and e launch after
c's stop unchanged (its comments only: this note, and fix 10's carried M-3). Not taken: a retake folder `b1/c3c-r`
(all seven steps again; a new timing taking could fail again); widening `STEPC_90A_COMMITS` (a config edit, and 136a
does not widen 90a). Self-test 9g-9s. Pre-fix copies under `../work/pre-fix-11/`; edits and harness under
`../work/fix11-edit/` and `../work/fix11-harness/`; the dry reading on `b1/c3c-g` under `../work/fix11-dry/`. The list
`c67f0b3d` is superseded (`../work/list-c67f0b3d.txt`); the fixer's intermediates `535fce34` and `c24b6808` are kept
(`../work/list-535fce34.txt`, `../work/list-c24b6808.txt`).

**Close of v13 fix 11 (2026-12-15).** Read with the fix 11 paragraph and R-33. `commit-candidate-v13.sh` now finds step
d's first launch in the commit folder as the earliest `launch-events.log` `start` line whose `out=` names
`<commit folder>/d` in any spelling (`realpath -m -s` on both sides, as launch's `confine` reads a path) or whose label is
d's own (`d/env.txt`); a folder holding a step d with no such line is refused at step c, and the call's own time is the
limit only when the folder holds no step d (review M-1: an `out=` spelled `.../d/` or `..././d` no longer falls back to
"now"). Its exit-line relaxation for step c also needs `c/check-step.rc` 10 (M-3). Self-test 9t-9x, 9p2 and 9p3 add a case
for every reachable `stepc_owner` branch, a record naming another commit, a stop whose only key is another test, 3d under
the superseded list, the d-launch rule under `STEPS_ALL` a b c d (a start line spelled otherwise, one found by label
alone, a d with no start line, d never under the carry) and run-step's `STEPC.txt` writes. `lib-v13.sh`, `run-step-v13.sh`
and the dated text are unchanged; the list carry is described here, in R-33 and in spec 5.4 and N-38, not in the dated
text (whose section 5 predates it). The list `3c875fdd` is superseded (`../work/list-3c875fdd.txt`); pre-close copies,
diffs and the dry reading redone under `../work/fix11-close/`.

**v13 fix 12 (2026-12-16, answers 140a and 141a; rulings (lxxxiii), (lxxxiv)).** Commit 3e's admission, before its
candidate. The dated text `../docs/admit-3e-140a-141a-2026-12-16.md` quotes 140a and 141a and holds six step-d snippet
rows (s12-function-kinds and 3a-38 under 140a; 3a-10, 3a-21, 3a-41 and s12-offset-key under 141a), each at the
reference's answer (= 3d's) and node's answer, all toward. `mk-admit-v13.py` reads them with `dated_140a()` (pinned
`DATED_140A`, fix 8/9's form with a fifth field naming the answer), after 129a's rows; `admit-v13.tsv` fec84c53 ->
57368f73 (the header line and L2337-L2342). 3b-17's return to the reference's answer needs no row (`ref_ok`). Answer
140a's B-1 reference list `../docs/b1probe-ref-2026-12-16-140a.tsv` (105a's rows but ff2-arrow-destructured's: `1 3d
reference`, `3e * manifest`) is held in `lib-v13.sh` (`B1REF_EXT_FROM=3e`, `B1REF_EXT_LIST`, its pin
`B1REF_EXT_SHA256`, `B1REF_EXT_BASE` = commit 3d o3d), not in `config-v13.sh`, whose `B1REF_LIST` is unchanged and stays
the list of every commit before 3e (ruling (lxxxiv)'s session decision). `b1ref_list_for <id>` names the list a commit's
step d and development checks read; `b1ref_ext_check <id> [<UTC>]` checks the new list by its own branches (id in the
order, id at or after 3e, present, at its pin, HASHCHECK OK, 105a's form, in a recorded cont list by the first launch of a
commit after 3d), and `run-step-v13.sh`'s step-d block, after config's list's unchanged checks, calls it for an id from 3e
and passes the new list to check-step: 140a's "change to the 'written before commit 1' proof", made per list.
`check-step-v13.py`, `devcheck-v13.py` and `prestart-v13.sh` are unchanged (prestart keeps checking config's list at every
commit's launch). The development expected file for 3e is `$S/b1/c3e/expected-snippets-3e-dev.tsv` (a new path; the 3b-3d
file 43e835d5 is not edited), and 3e's 7-row allow file is staged as `../work/fix12-allow/allow-prev-3e-140a-141a.tsv`,
filed by byte copy as `b1/c3e-g/allow-prev.txt` before 3e's first gated launch. Self-test section 28 (spec 7 item 28;
N-39). Not taken: editing `config-v13.sh`'s `B1REF_LIST` (an owner-reserved rule question); a check-step that reads two
lists; prestart also checking the new list (run-step checks it at the step that reads it). The list `512ac15c` is
superseded (`../work/list-512ac15c.txt`).

**v13 fix 13 (2026-12-16, answer 147a; ruling (lxxxviii)).** Commit 3e's step c stopped on the timing test alone (9.2x,
5068 ms against 554 ms) and its same-binary 35c rerun passed (00:00:17.5100000); 136a is 3c's only, so the stage stopped
(Q-155-110). 147a reads that taking as host timing for 3e only: both takings reported, c -> c-35c, the stage goes on,
both failing still stops. Set: fix 11's single answer becomes a per-commit owner table in `lib-v13.sh` (not
`config-v13.sh`, unchanged): one `stepc_owner_row <id> <answer> <dated text> <its pinned sum> <prior list> <fix>
<ruling>` line per commit, filling `STEPC_OWNER_IDS` and the maps `STEPC_OWNER_ANSWER_OF`, `STEPC_OWNER_TEXT_OF`,
`STEPC_OWNER_TEXT_SHA256_OF`, `STEPC_OWNER_PRIOR_LIST_OF`, `STEPC_OWNER_FIX_OF`, `STEPC_OWNER_RULING_OF`. Rows: 3c (136a,
`../docs/stepc-owner-136a-2026-12-15.md` 280cdf1f, prior list `c67f0b3d`, fix 11, (lxxvii): fix 11's values, unchanged in
effect) and 3e (147a, `../docs/stepc-owner-147a-2026-12-16.md` 164c6e92, prior list `ce7bddb5`, fix 13, (lxxxviii)).
`stepc_owner` keeps its branches, each reading the id's row, and gains one: a record naming another answer than the
id's row (136a in 3e's folder, 147a in 3c's) is refused by its own text, before the byte compare. `commit-candidate-v13.sh`
takes the carry from the commit's own row (3e's a, b and c under `ce7bddb5`, with a line naming fix 13, 147a and
(lxxxviii)) and names the row's answer in step c's line; 3c's lines are byte-equal to fix 11's. Ids outside the table
(3d, 3f, 3g) are still refused by the first branch. `run-step-v13.sh` unchanged. The record for 3e is
`b1/c3e-g/stepc-owner.txt`, the four lines `bash lib-v13.sh stepc-owner-expect <abs>/b1/c3e-g 3e` prints (147a's text
section 4), filed and listed before 3e's step d. Self-test 9y0-9y14 (and 9t6's override, renamed to the table's map);
28o3 and 28o4 (fix 12 close R-5, carried by (lxxxv)). Not taken: a second constant `STEPC_OWNER_IDS_147A` beside the first
(two parallel routes); a retake folder `b1/c3e-r` (all seven steps again; a new timing taking could fail again);
widening to 3f and 3g (147a is 3e only). Carried, not made: fix 12 close M-1's lib refusal in `b1ref_ext_first` (it
would change the B1REF route 3e's step d runs; the OK line names its limit). Pre-fix copies under
`../work/pre-fix-13/`; edits and harness under `../work/fix13-edit/` and `../work/fix13-harness/`; the dry reading on
`b1/c3e-g` under `../work/fix13-dry/`. The list `ce7bddb5` is superseded (`../work/list-ce7bddb5.txt`).
*Close of v13 fix 13 (2026-12-16): self-test 9y15 (`stepc-owner-expect` for an id outside the table: rc 2 and one
stderr line naming the table, review S-2), 9y16 (3e's record listed after step d's start line, refused by the listing
branch) and 9y17 (3e's record naming another commit, refused by the figures branch; review M-3); two comments name
`STEPC_OWNER_PRIOR_LIST_OF[3c]` (review S-3). `lib-v13.sh` and `commit-candidate-v13.sh` unchanged at the close. The
fixer's list `18728330` is superseded (`../work/list-18728330.txt`); close files under `../work/fix13-close/`.*

**v13 fix 14 (2026-12-17, answers 160a, 161a and 162a; ruling (civ)).** After 3g and its records commit R4 (4234139b,
docs only, over o3g 0d446088), three owner answers, each made in `lib-v13.sh` only (`config-v13.sh` unchanged, as in
fixes 10-13): (1) 160a ("One hop for 4"): `DOCS_HOP_ONE_IDS="3c 4"`, so commit 4 may stand over at most one docs-only
commit (R4), never a merge, touching no `STEP_INPUT_PATHS` and nothing outside `docs/`, by id and count as 3c's;
`DOCS_HOP_ONE_ANSWER_OF` names 130a or 160a in the merge refusal; the id refusal's text names 4's allowance, with 3c's
clause still last; 5 and every later id are still refused (dated text `../docs/docs-hop-160a-2026-12-17.md`). (2) 161a
("Library-held order"): `B1REF_COMMIT_ORDER_161A` = config's 12 ids then `4 5 6 7 8 9 10 11`; lib sets
`B1REF_COMMIT_ORDER` to it when config's value is exactly those 12 ids (any other value is left as it is), so run-step,
prestart and lib's B1REF functions read the extended order with no edit of their own; `bash lib-v13.sh b1ref-order`
prints it (devcheck's `--b1ref-order`); `to-commit *` is now commit 11; commits 4 to 11 take 3e's B1REF route (140a's
list, its pin, base and proof unchanged); 1 to 3g read as before (dated text `../docs/b1ref-order-161a-2026-12-17.md`).
(3) 162a ("Refuse unresolved base", fix 12 close M-1): `b1ref_ext_first` refuses, with a named reason, a base that does
not resolve in `$REPO` (the log present) or a start line before the first launch after the base whose commit does not
resolve, where it skipped them; `b1ref_ext_check` refuses with that reason (run-step's 91). 163a: no merge rule;
`STEPC_OWNER_IDS` stays `3c 3e`; M-3 (run-step's header comment, which also does not yet name 4's hop) stays with the
next run-step change. Self-test 19s (160a), 28p (161a), 28q (162a). Not taken: a config edit under a named exception
(161a's option 2); one hop for every later commit (160a's option 2); a warning in place of the refusal (162a's option
2); a second lib order read beside config's at each of six sites (run-step and prestart edits). Pre-fix copies under
`../work/pre-fix-14/`; edits and harness under `../work/fix14-edit/` and `../work/fix14-harness/`; the dry reading under
`../work/fix14-dry/`. The list `a325089e` is superseded (`../work/list-a325089e.txt`).

**v13 fix 15 (2026-12-18, answers 165a, 169a and 170a; ruling (cvii)).** Before commit 4a's candidate stage, three
owner answers, each made in `lib-v13.sh` only (`config-v13.sh`, `run-step-v13.sh`, `check-step-v13.py`,
`prestart-v13.sh`, `devcheck-v13.py`, `commit-candidate-v13.sh` and the admission table unchanged): (1) 165a ("Split
into 4a-4d"): `B1REF_COMMIT_ORDER_165A` = config's 12 ids then `4a 4b 4c 4d 5 6 7 8 9 10 11`, set over config's
constant as 161a's order was (over the exact 12 ids, or over 161a's or 165a's order already set); 4 is not made, so it
is outside the order (`b1ref-list-for 4` rc 2, `b1ref-ext-check 4` refused, run-step's step d of a commit-id 4 rc 2)
and is refused by `docs_hops` over R4; `to-commit *` is still commit 11; 4a to 4d take 3e's B1REF route (140a's list,
pin, base and proof) as 4 did; 1 to 3g read exactly as before (dated text `../docs/split-4-165a-2026-12-18.md`). (2)
169a ("One hop for 5-11") with 165a: `DOCS_HOP_ONE_IDS="3c 4a 5 6 7 8 9 10 11"`, `DOCS_HOP_ONE_ANSWER_OF` 3c 130a, 4a
160a (moved from 4 by 165a), 5 to 11 169a, read with a default text (fix 14 close MN-2); each may stand over at most
one docs-only commit, never a merge, no `STEP_INPUT_PATHS`, nothing outside `docs/`, by id and count; 4b, 4c and 4d
have no hop (each stands on the one before); the id refusal names 169a's and 4a's allowances with 3c's clause last
(dated text `../docs/docs-hop-169a-2026-12-18.md`). (3) 170a ("Add 4a-4d now"): rows 4a, 4b, 4c and 4d in the
per-commit step-c owner table, each 170a with `../docs/stepc-owner-170a-2026-12-18.md` at its pin, prior list `-`
(none: a lettered commit's seven steps run under one list; commit-candidate reads a row's prior list only for a step
taken under another list, and no `env.txt` names `-`), fix 15, ruling (cvii); each needs its listed record before d;
both takings failing, another stop key, a missing, unlisted or other-figures record and another answer are refused,
each by its own branch; 3c's and 3e's rows unchanged. (4) Ruling (cvii)(4), design-4 7.3's switch
`BROILER_JS_SHARED_JOIN` (read once by the compiler under test): no guard is added, because it cannot reach a gated
step's compiler: every dotnet, node and test262-runner process of a step starts under `lib-v13.sh` `dotnet_env`
(`env -i` with `DOTNET_PASS_NAMES`, `PATH`, `DOTNET_ASSIGN` and the call's own NAME=VALUE list only; run-step names
only `BROILER_VECTORS_REPORT`, `PROGRAM` and `PROBE_SECONDS`), every python3 call under `clean_env`, and the compile,
dev and diag command files call `lib-v13.sh dotnet-env`; only a listed command file that names it in its own command
sets it. Self-test 2m (by hand) and 16a5 (run-step's build and dotnet test) prove it. Also taken from fix 14's close:
lib's comments name the six dated texts of fixes 14 and 15 (RS-2); R-36's "devcheck read one order" reads: devcheck
takes `--b1ref-order` by hand from `lib-v13.sh b1ref-order` (RN-1). Self-test 19s and 19t (165a, 169a), 9y0, 9y9,
9y15 and 9z (170a), 28p and 28r (165a), 2m and 16a5 (the switch). Not taken: a lib override of `NOT_MADE_IDS` for 4
(its refusal names 92a); a run-step refusal or a `clean_env` drop of the switch (nothing reaches the compiler to
drop); a prior list naming the superseded list `fc9c0684` (no 4a step can be taken under it); config edits. Carried:
M-3 (run-step's header, which also does not name 4a's or 5-11's hop), check-step's and devcheck's order docstrings,
commit-candidate's L16-L18 comment naming only the 3c and 3e rows, MN-1, RN-3, SN-1 to SN-3. Pre-fix copies under
`../work/pre-fix-15/`; edits and harness under `../work/fix15-edit/` and `../work/fix15-harness/`; the dry reading under
`../work/fix15-dry/`. The list `fc9c0684` is superseded (`../work/list-fc9c0684.txt`).

**Close of v13 fix 15 (2026-12-18, on its three reviews; ruling (cvii)).** `lib-v13.sh`: `stepc_owner_row` holds a
prior list `-` as an empty value (any other value as given), so `commit-candidate-v13.sh`'s carry test is false for
4a-4d and no `env.txt` line, not even `B1_LIST_SHA256=-`, is carried (selftest review should-fix 1; commit-candidate
unchanged; rows 4a-4d still read `-`, as the 170a text says); three comments made exact (fix 14's "every other id is
still refused" marked superseded, the row doc's fix column for a `-` row, `docs_hops`' header reflowed). Self-test:
9z0 reads that field empty; 9z11 (a-c naming `-`) is refused at a; 9z10 is rebased on `fc9c0684` as a control;
19t4-6 to 19t4-11, 19t7-6 to 19t7-10 and 19t9 read 169a's map for every id and its default text; 19t1b and 28r2 are
labelled controls. Dated notes here and in the spec name rows 4a-4d where the owner table is described (records
review should-fix 2). Pre-close copies under `../work/fix15-close/pre/`. The list `8a59813e` is superseded
(`../work/list-8a59813e.txt`).

Nothing here is hashed into a list. The session does that.

## Before RB-3 (the session's steps; none is taken by this stage)

1. **Admission table.** Run
   `python3 -I mk-admit-v13.py --repo /home/user/broiler.js --commit 18345e2b1dfc08a4d6ed91c8bd1c130a15fc783d --out <this folder>/admit-v13.tsv`.
   It reads only through `git show` and checks each source against its logged SHA-256.
   *(2026-12-13, v13 fix 7, answer 111a: the 37 vector rows (part-e.tsv's 34, 12-06's three) now carry the answer pattern `glob:match (divergence no longer holds)|*`, the form `VectorRun.Report` writes at 783e5759 for a vector whose classified divergence no longer holds (it was `glob:match|*`, which no real row can match: RB-5a-1r's 32 step-d STOPs); `admit-v13.tsv` regenerated with this command, run inside `bash lib-v13.sh clean-env -`, 34820515 -> 95a4e21b, those 37 answer cells only; self-test section 25; pre-fix copies under `../work/pre-fix-7/`, the list 8c9058dd kept as `../work/list-8c9058dd.txt`.)*
   *(2026-12-14, v13 fix 8, answer 125a: the same command also reads the 29-row block `admit-125a` of `$S/rb6a/design-3a-amendment-2026-12-14-125a.md`, from the session's records (not git) at the SHA-256 `DATED_125A` pins, and appends 29 `d|snippet` rows after every other line, `exact:` at the reference's answer and at commit 3a's observed output (no glob, no commit id; the allow file stays each commit's scope, 98a); regenerated inside `bash lib-v13.sh clean-env -`, 95a4e21b -> d38bb7a8, those 29 lines added and nothing else; self-test section 26; pre-fix copies under `../work/pre-fix-8/`, the list 424423fb kept as `../work/list-424423fb.txt`.)*
   *(2026-12-15, v13 fix 9, answer 129a: the same command also reads the 4-row block `admit-129a` of `$S/rb9c/design-3b-amendment-2026-12-15-129a.md` (records, not git) at the SHA-256 `DATED_129A` pins, in `dated_129a()` beside `dated_125a()`, and appends 4 `d|snippet` rows after 125a's 29, `exact:` at the reference's answer (= commit 3a's) and at commit 3b's observed output (3b-17's normalised); a key in both texts is refused; regenerated inside `bash lib-v13.sh clean-env -`, d38bb7a8 -> 50e926de, those 4 lines added and nothing else; self-test section 27 (section 26 reads 125a's rows by source); pre-fix copies under `../work/pre-fix-9/`, the list 4fc1838b kept as `../work/list-4fc1838b.txt`.)*
   *(2026-12-15, v13 fix 10, answer 130a's deferred nits: the header line also names the two dated texts as sources (fix 8's R-6); regenerated inside `bash lib-v13.sh clean-env -`, 50e926de -> fec84c53, line 1 only, no row moved; self-test 6m compares the written list with this one byte for byte when `--read-merged-lists` is given; pre-fix copies under `../work/pre-fix-10/`, the list 91cb181a kept as `../work/list-91cb181a.txt`.)*
   *(2026-12-16, v13 fix 12, answers 140a and 141a; this note written at v13 fix 13, carried from fix 12's close: the same command also reads the 6-row block `admit-140a-141a` of `../docs/admit-3e-140a-141a-2026-12-16.md` at the SHA-256 `DATED_140A` pins (7a6378fd), in `dated_140a()` (fix 8/9's reader with a fifth field naming the answer), and appends 6 `d|snippet` rows after 129a's 4, `exact:` at the reference's answer (= commit 3d's) and node's answer, all toward; a key also in 125a's or 129a's text is refused; the header line names the third text; regenerated as `bash lib-v13.sh clean-env - GIT_OPTIONAL_LOCKS=0 python3 -I -B mk-admit-v13.py ...`, fec84c53 -> 57368f73, the header line and L2337-L2342 only; self-test section 28; pre-fix copies under `../work/pre-fix-12/`, the list 512ac15c kept as `../work/list-512ac15c.txt`.)*
2. **Terser (N-9).** Install Terser once from 783e5759's `package-lock.json` with `npm ci` into `$S/tools/terser`. Write
   its tree digest to `terser-digest-v13.txt` as one 64-hex line, using the same digest that `launch-v13.sh` computes:
   `find . -type f -print0 | sort -z | xargs -0 sha256sum | sha256sum`.
3. **Trailers.** Write `$S/b1/notes/trailers.txt`, holding the two commit trailers exactly as carried. The scripts never
   contain trailer text; the self-test copies this file at run time for its item 14 (and fails that item while the
   file is missing).
4. **Owner answers into constants: done (RB-1b).** `config-v13.sh` reads 91a-99a: `WORK_BASE_RULE=ref-783e5759` and
   `MERGE_RULE=after-commit-2` (97a), `PREV_RULE=admitted-and-predicted` (98a), `B1PROBE_RULE=manifest` (99a),
   `SNIPPETS_RULE=dev-and-d` (94a), `STEPC_ADMIT_COMMIT=1` with `STEPC_ADMIT_KEY` and `STEPC_ADMIT_MSG` (93a); 91a is
   the lock's comment; 92a: `NOT_MADE_IDS="1b 1c"`, `MERGE_BEFORE_IDS="1 1a 2"` and the warning stop (no constant: it
   applies at every step outside the reference). 95a and 96a need no constant (spec 9).
4a. **93a's dated one-row list** (spec 2.5 item 6), written with 93a's dated text at `STEPC_ADMIT_LIST`
   (`$S/b1/notes/dated/stepc-admit-2026-12-11.tsv`): the header `commit<TAB>step<TAB>key<TAB>reference answer<TAB>answer<TAB>message<TAB>source`
   and one row `1<TAB>c<TAB><STEPC_ADMIT_KEY><TAB>exact:['Passed']<TAB>exact:['Failed']<TAB><STEPC_ADMIT_MSG><TAB><the dated text; 93a>`,
   where `STEPC_ADMIT_MSG` is `glob:*'super' keyword unexpected here*`; checked with `python3 -I check-step-v13.py
   stepc-admit-check --stepc-admit <list> --stepc-admit-key '<key>' --stepc-admit-commit 1 --stepc-admit-msg
   "glob:*'super' keyword unexpected here*"`, then listed in the cont list in a batch recorded **before RB-4's first
   HELD** (prestart refuses every `ref-*` launch until it, `B1_PROBES` and `B1_SNIPPETS` are listed and of their form).
5. **v13 list.** Build `$V13/scripts-sha256-v13.txt` with `sha256sum` over the absolute paths of every file in this
   folder, `admit-v13.tsv` and `terser-digest-v13.txt` included, and nothing else. Its sha256 is `B1_LIST_SHA256`.
   Record it in the records and the backup. (Rebuilt by the v13 fixer after RB-3's smoke; the earlier list `f47884eb`
   is superseded and kept as `../work/list-f47884eb.txt`. Rebuilt again by v13 fix 2; `1a4c754b` is superseded and
   kept as `../work/list-1a4c754b.txt`. Rebuilt again by v13 fix 3; `24ef011f` is superseded and kept as
   `../work/list-24ef011f.txt`. Rebuilt again by v13 fix 4; `62c97c31` is superseded and kept as
   `../work/list-62c97c31.txt`. Rebuilt again by v13 fix 5; `0e8f4607` is superseded and kept as
   `../work/list-0e8f4607.txt`. Rebuilt again by v13 fix 6; `b35620e6` is superseded and kept as
   `../work/list-b35620e6.txt`. Rebuilt again by v13 fix 7; `8c9058dd` is superseded and kept as
   `../work/list-8c9058dd.txt`; the fixer's `e93d85b0` is superseded at fix 7's close (documentation lines) and kept as
   `../work/list-e93d85b0.txt`; the fixer's intermediates `30c2e7a3` and `a67d0cb6` were never the round's list and are
   not kept. Rebuilt again by v13 fix 8; `424423fb` is superseded and kept as `../work/list-424423fb.txt`, the fixer's
   intermediate `9c445d6e` as `../work/list-9c445d6e.txt`. Rebuilt again by v13 fix 9; `4fc1838b` is superseded and kept
   as `../work/list-4fc1838b.txt`, the fixer's intermediate `c050c1e9` as `../work/list-c050c1e9.txt`. Rebuilt again by
   v13 fix 10 (2026-12-15, answer 130a); `91cb181a` is superseded and kept as `../work/list-91cb181a.txt`, the fixer's
   intermediates `9b0f97bf` and `b320e1b4` as `../work/list-9b0f97bf.txt` and `../work/list-b320e1b4.txt`. Rebuilt again
   at the close of v13 fix 10 (self-test and README lines); `d2705d11` is superseded and kept as
   `../work/list-d2705d11.txt`. Rebuilt again by v13 fix 11 (2026-12-15, answer 136a); `c67f0b3d` is superseded and
   kept as `../work/list-c67f0b3d.txt`, the fixer's intermediates `535fce34` and `c24b6808` as
   `../work/list-535fce34.txt` and `../work/list-c24b6808.txt`. Rebuilt again at the close of v13 fix 11
   (commit-candidate's d-launch rule, self-test and README lines); `3c875fdd` is superseded and kept as
   `../work/list-3c875fdd.txt`. Rebuilt again by v13 fix 12 (2026-12-16, answers 140a and 141a); `512ac15c` is
   superseded and kept as `../work/list-512ac15c.txt`, the fixer's intermediate builds under `../work/fix12-edit/`.
   Rebuilt again by v13 fix 13 (2026-12-16, answer 147a); `ce7bddb5` is superseded and kept as
   `../work/list-ce7bddb5.txt`, the fixer's intermediate `e6826fa3` (selftest only, the old-code harness) as
   `../work/list-e6826fa3.txt`. The list is built over the old list's 26 paths named one by one, not by a glob.
   Rebuilt again at the close of v13 fix 13 (self-test 9y15-9y17 and README lines); `18728330` is superseded and kept
   as `../work/list-18728330.txt`, built the same way. Rebuilt again by v13 fix 14 (2026-12-17, answers 160a-162a);
   `a325089e` is superseded and kept as `../work/list-a325089e.txt`, the fixer's intermediates `7de40f14` and `f0a8420d`
   (selftest only, the old-code harness) as `../work/list-7de40f14.txt` and `../work/list-f0a8420d.txt`, built the same
   way. Rebuilt again by v13 fix 15 (2026-12-18, answers 165a, 169a, 170a); `fc9c0684` is superseded and kept as
   `../work/list-fc9c0684.txt`, the fixer's intermediate `4777bd65` (selftest only, the old-code harness) as
   `../work/list-4777bd65.txt`, built the same way. Rebuilt again at the close of v13 fix 15 (lib's `-` prior list held empty,
   self-test 9z11 and 19t's loops, README and spec notes); `8a59813e` is superseded and kept as
   `../work/list-8a59813e.txt`, built the same way.)
6. **Self-test.** Run `B1_LIST_SHA256=<that sum> bash selftest-v13.sh`, after the owner's answers and with nothing gated
   on the machine (it refuses otherwise). Its transcript is `$V13/selftest/selftest-v13.out`, with `SELFTEST-LIST`
   lines naming the list it passed for; hash it into the cont list and the backup.

## The session's duties the scripts check (between runs)

- **The cont list**: each path is listed **once** (a changed file gets a new path); `launch-v13.sh` records the list
  (`$LOGS/cont-recorded.txt`) before each run, and "hashed before" is proved from those records, not from a batch
  header's time.
- **Before a commit's first gated step**: its folder's `commit-id.txt` (`<brief id> TAB <commit40>`, one line), its allow
  file if any, and the previous commit's `label-map.txt` are each listed in the cont list. `B1_PROBES` and every
  `B1_DEV_SNIPPETS` manifest are listed before RB-4's first launch (89a).
- **RB-4's labels** are `ref-<step>` into `$REF/<step>`, the verifier's `refv-<step>` into `$REF-verify/<step>`.
- **A V13CHECK line before each v13 script called by hand** (`bash lib-v13.sh v13c <abs path>`): mk-tree, devcheck,
  devcmp, check-ref, archsize, cleanup, mk-admit, msgcheck, commit-candidate, backup. Launch, commit-candidate and
  backup V13CHECK the scripts they call themselves; wrap checks the whole list inside the lock.
- **Never** a copy of these scripts elsewhere: `config-v13.sh` refuses to run from any folder but `$V13/scripts`.
- **Every output argument** (`<out>`, `--dir`, `--out`, `<commit folder>`) under `$S/b1`, `$REF`, `$REF-verify` or
  `$V13/selftest`, with no symbolic link below the root (spec 1.2 item 10); `mk-admit-v13.py` also writes exactly
  `$V13/scripts/admit-v13.tsv`. Anything else is refused (rc 2, a `CONFINE-REFUSED` line) before the first write.
- **Answer 105a's list** (`B1REF_LIST`, with its dated text): listed in the cont list before RB-4's retake, and in
  any case before the first launch of a commit (prestart refuses a commit's launch, and run-step a commit's step d,
  without it); `bash lib-v13.sh v13c <abs>/check-step-v13.py`, then `python3 -I check-step-v13.py b1ref-check --b1ref-list
  <list> --b1ref-order "$B1REF_COMMIT_ORDER" --b1ref-probes "$B1REF_PROBES"` before it is listed.
- **Answer 105a beyond step d (v13 fix 6)**: `B1REF_RECORDED` and the corrected dated text listed in the cont list
  before RB-4's retake; `check-ref-v13.py facts` given `--ref "$REF" --b1ref-recorded "$B1REF_RECORDED" --b1ref-probes
  "$B1REF_PROBES"` (and `retake` `--ref "$REF" --verify "$REF-verify"`), after `hc "$B1REF_RECORDED"`; a `REF105A-DIFF`
  stops RB-4 to the session. At every development check from commit 1, `devcheck-v13.py` given `--b1ref-list
  "$B1REF_LIST" --b1ref-order "$B1REF_COMMIT_ORDER" --b1ref-probes "$B1REF_PROBES" --commit-id <id> --ref "$REF/d"`
  (without them every B-1 probe must MATCH, and 105a's two are NOT CLEAN). From commit 3e on (v13 fix 12, answer 140a) the list is the
  one `bash lib-v13.sh b1ref-list-for <id>` prints (answer 140a's), after `bash lib-v13.sh b1ref-ext-check <id>` gives
  its OK line (each after the pair lib, lib; the call runs check-step's b1ref-check in clean_env): `--b1ref-list "$(bash
  lib-v13.sh b1ref-list-for 3e)"`. Answer 140a's list is listed in the cont list before the first launch of a commit
  after 3d (run-step refuses a 3e step d otherwise).
  *(2026-12-17, v13 fix 14, answer 161a: the B-1 order is lib's, config's 12 ids then 4 to 11; every `--b1ref-order`
  given by hand (devcheck, a check-step b1ref-check) is `"$(bash lib-v13.sh b1ref-order)"` after the pair lib, lib, not
  config's constant, or commit 4 and later are refused as outside the order; from 4 the list is 140a's, as from 3e.)*
  *(2026-12-18, v13 fix 15, answer 165a: 4 is replaced by 4a, 4b, 4c and 4d; a lettered commit's devcheck is given
  `--b1ref-list "$(bash lib-v13.sh b1ref-list-for 4a)" --b1ref-order "$(bash lib-v13.sh b1ref-order)" --commit-id
  4a` (4b to 4d likewise); 4 is refused as outside the order.)*
- **Step d under `SNIPPETS_RULE=dev-and-d`** (94a) needs `B1_SNIPPETS` (a snippet folder with its `MANIFEST.sha256`,
  listed before RB-4's first HELD), at the reference too.
- **Allow files (98a)**: `check-step-v13.py allow-check --allow <file>` passing before the file is listed; the file
  listed before the commit's first gated step, given as `A3_ALLOW` at every step of the commit.
- **The merge after commit 2 (97a)**: `bash lib-v13.sh v13c <abs>/merge-v13.sh`, then `merge-v13.sh <commit-2 folder>
  <message-merge.txt>` (first with `--plan`), between runs, with `$S/b1/merge/backup-message.txt` written; afterwards
  `$S/b1/merge/merge-id.txt` listed in the cont list before the next gated step. No launch for the merge.
- **Backup message files** that may carry the exact trailers are the backup's `<message file>`, `$TRAILERS_FILE`, and
  under `$BACKUP_SRC` only `message-<name>.txt`, `backup-message.txt` or `trailers.txt` (spec 5.5); a trailer line in
  any other record fails the hygiene check.

## Files

| File | What it does |
|---|---|
| `config-v13.sh` | The single configuration file, sourced by every shell script: all paths (spec 0.2), pins (0.3), floors and constants (4.5-4.7, 2.1, 2.5). It also has self-test mode: only with `V13_SELFTEST=1` and a root under `$V13/selftest/` are paths rebased and fake `df`/loadavg/`/proc` honoured. |
| `lib-v13.sh` | `v13c`, `hc`, `dep`, `cont_record`, `cont_check`, `live`, `confine`, `dotnet_env` and `dotnet_tmp` (the one dotnet environment, spec 1.2 item 4: `env -i` with an allowlist, `--node` for step e's runner), `clean_env` (the cleared environment of every python3 call but `procs-v13.py measure`: `env -i`, `HOME`/`USER`/`LOGNAME`/`SHELL`, the system `PATH`, `TZ=UTC`, the label's folder or none), `machine_record`, `archsize_line`, `stepc_decide`, `freeze_at` (the frozen blobs with 97a's 12-08 rule), `docs_hops` (docs-only commits between a step and its previous commit: 3a and 3b only, no step input touched; rc 2 for a merge id off its listed sum). Each can also be run directly (`bash lib-v13.sh v13c <path>` and so on). |
| `procs-v13.py` | Process scans for `live()` (prestart) and the gate. Also `measure`, which gives a command's rc, wall time and maxrss for `runs.tsv`. |
| `launch-v13.sh` | `--pin-check`, and the detached launch. |
| `run-v13.sh` | The lock, idle gate, `gate.log`, `gated.txt`, `commands.log`, `runs.tsv` and `stop-servers` (its dotnet in `dotnet_env` with the run's label). |
| `wrap-v13.sh` | The script check (exit 7), disk sampler and watchdog (87/90), and `watchdog.txt` with its flag line. |
| `prestart-v13.sh` | The checks before every launch (4.4). |
| `run-step-v13.sh` | One gated step: the common head (1.2), steps a, b, c, d and e, dev, the 35c paths, and step c's timing rule. |
| `check-step-v13.py` | Row extraction and comparison (2.1-2.7), reference mode (3; at step d the B-1 probes recorded, `REFDIFF`), `stepc-class`, `timing`, `stepc-admit-check` (93a's list), `allow-check` (98a's allow file), `warnings` (92a's warning stop, 1.2 item 4), `b1ref-check` and `--b1ref-list` (105a's list and its per-probe reading at a commit's step d; v13 fix 5). |
| `check-ref-v13.py` | RB-4's checks against merged facts (`facts`; with answer 105a's REF105A check of the retaken reference's two answers against `B1REF_RECORDED`, v13 fix 6), and the verifier's retake comparison (`retake`); both read only the real `$S/ref`/`$S/ref-verify` or a self-test folder. |
| `mk-admit-v13.py` | Translates the merged predeclared list and its addenda into `admit-v13.tsv`, the hashed list check-step reads. |
| `devcheck-v13.py`, `devcmp-v13.py` | Development checks (5.1, 5.2); devcheck reads answer 105a's list as check-step does at step d (`--b1ref-list ... --commit-id --ref "$REF/d"`; v13 fix 6). |
| `mk-tree-v13.py` | Index-free tree and commit object (5.3). |
| `commit-candidate-v13.sh` | Fast-forward to the gated object, label map, bundle, backup (5.4). |
| `merge-v13.sh` | 97a's merge of main after commit 2 (5.8): index-free union tree, docs-only checks, path guard over main's paths, msgcheck, no gated step, fast-forward, bundle, backup after. |
| `backup-v13.sh` | The 86a backup commit and push, with the hygiene check (5.5). |
| `pathguard-v13.sh`, `greps-v13.sh`, `msgcheck-v13.sh` | Path guard, greps and message checks (5.6, 5.7). |
| `archsize-v13.sh`, `cleanup-v13.sh` | Archive size and cleanup (4.8). |
| `selftest-v13.sh` | RB-3 (section 7, items 1-18). `--read-merged-lists` adds a read-only `mk-admit` run. It has no dotnet part: the dotnet smoke is a gated item of RB-3 (spec 7.1), launched by hand through `run-v13.sh` and `wrap-v13.sh`. |

Section 10 of the spec lists the file set. This folder adds three files to it:

- `config-v13.sh`, which the task requires;
- `procs-v13.py`, so that process matching runs on whole argv elements and can be tested;
- `mk-admit-v13.py`, so that 2.1's reading of the hashed list is one mechanical, reviewable translation.

The spec's `selftest/fixtures/` is not a folder of files. The self-test generates its fixtures at run time under its
run folder.

## Spec item to code

| Spec | Code |
|---|---|
| 0.2 paths | `config-v13.sh` (top block) |
| 0.3 pins | `config-v13.sh` (pins block). Frozen blobs are full 40-hex blob ids; 12-08 is allowed absent at 783e5759 only (`FROZEN_ABSENT_AT_REF`). |
| 1.1 one step = one locked run | `launch-v13.sh` → `run-v13.sh` → `wrap-v13.sh` → `run-step-v13.sh` |
| 1.2.1 environment interface, B1_LIST_SHA256 (91) | `run-step-v13.sh` head |
| 1.2.2 archive, floors 8192+tree / 8192 (88), `archive.txt` | `run-step-v13.sh` "disk projection and the archive" |
| 1.2.3 suite: `/dev/shm` ≥ `SHM_SUITE_NEED_MIB` (90), tar sum (91), `suite.log` | `run-step-v13.sh` "the suite" |
| 1.2.4 build, its environment (`lib-v13.sh` `dotnet_env`, every dotnet call; `clean_env`, every python3 call, run-step's `pyclean`), 35c second build, exit 5, `build-warnings.txt`, reading (o)'s warning stop (92a) | `run-step-v13.sh` `build_once` and the following block; the "reading (o)'s warning stop" block after the check; `check-step-v13.py warnings` |
| 1.2.5 freeze re-read (91), the 12-08 file before the merge (97a) | `lib-v13.sh` `freeze_at`, read by `run-step-v13.sh`, `commit-candidate-v13.sh` and `merge-v13.sh` |
| 1.2.6 machine record | `lib-v13.sh` `machine_record` (the sdk line in `dotnet_env`); `logs/machine-before.txt`, `machine-after.txt` |
| 1.2 items 7-9 commit id (`NOT_MADE_IDS`), previous folders (`WORK_BASE_RULE`, docs-only commits: `DOCS_HOP_IDS`, `STEP_INPUT_PATHS`; 130a, v13 fix 10: `DOCS_HOP_ONE_IDS` in `lib-v13.sh`; 160a, v13 fix 14: 4 in it, `DOCS_HOP_ONE_ANSWER_OF`), folders that must not exist | `run-step-v13.sh` head (`commit-id.txt`, the previous folder's `commit-id.txt` and `lib-v13.sh` `docs_hops`, `verify_folder`, `step_prev_dir` with the label map; `A3_PREV=ref` needs the parent `WORK_BASE`); `launch-v13.sh`, `prestart-v13.sh`, `wrap-v13.sh` |
| 1.2 item 10 output confinement | `config-v13.sh` `CONFINE_ROOTS`; `lib-v13.sh` `confine` (launch, wrap, run-step, commit-candidate); `confine()` in `check-step-v13.py`, `check-ref-v13.py`, `devcheck-v13.py`, `devcmp-v13.py`, `mk-admit-v13.py` |
| 1.3 environment interface | `run-step-v13.sh` (`env.txt`); `launch-v13.sh` start line. `B1_COMMIT_ID` is optional and must equal the folder's `commit-id.txt`. |
| 1.4 step folder contents, `hashes.txt` written last | `wrap-v13.sh` writes `hashes.txt` after its last write (`lib-v13.sh` `hash_folder`); `run-step-v13.sh` `seal35` for a 35c folder. Logs are named `logs/<label>.{out,err,exit}.txt`. |
| 1.5 / 4.7 return codes | `run-step-v13.sh` header (2, 3, 4, 5, 6, 10, 88, 90, 91); `wrap-v13.sh` (2, 7, 87, 90); `prestart-v13.sh` (88, 90, 91) |
| 2.1 comparison, NOTE/STOP/INFO forms, SUMMARY, rc | `check-step-v13.py` `cmd_check`, `prev_judge`, `finish` |
| 2.1 hashed list | `mk-admit-v13.py` → `admit-v13.tsv`; read by `check-step-v13.py` `load_admit`/`admitted` |
| 2.1 not read (89a) | `mk-admit-v13.py` writes 12-04b's probe-w1 rows as comments only; no `d-w1` key exists |
| 2.1 previous commit, `PREV_RULE` (98a) | `config-v13.sh` `PREV_RULE=admitted-and-predicted`; `check-step-v13.py` `prev_judge` (its two STOP reasons), with the four rule values |
| 2.1 list stop ≠ run failure | `check-step-v13.py` rc 10 vs rc 20; `run-step-v13.sh` `rerun35c` only on a run failure |
| 2.2 allow file (its form, 98a), label map, commit id | `check-step-v13.py` `load_allow`, `allow-check`; `prestart-v13.sh` and `run-step-v13.sh` HASHCHECK and `listed_by`; `commit-candidate-v13.sh` writes `label-map.txt` before the fast-forward; `run-step-v13.sh` `step_prev_dir` reads it; `c-35c/rows.tsv` overlaid (`check-step-v13.py --overlay-base`); *(2026-12-15, v13 fix 11, answer 136a: `commit-candidate-v13.sh` also maps c -> c-35c for a commit in `lib-v13.sh` `STEPC_OWNER_IDS` whose folder holds the owner record, `stepc_owner`)* *(2026-12-16, v13 fix 13, answer 147a: per commit, `lib-v13.sh`'s owner table `stepc_owner_row`: 3c 136a, 3e 147a)* *(2026-12-18, v13 fix 15 and its close, answer 170a: rows 4a, 4b, 4c and 4d, each 170a, prior list `-` held empty: no carry)* |
| 2.3 step a | `run-step-v13.sh` `run_a`; `check-step-v13.py` `extract("a")`; `mk-admit-v13.py` (admissions by key for strict, sloppy, module); `compare_parse_corpus.py acceptance` cross-check written beside it |
| 2.4 step b (dump, codes aid built outside the archived tree (v13 fix 4: `AIDROOT`, `AID_PARENT_FILES`), classify_c per entry, closure classes + PR-155-15's class, part C's rows) | `run-step-v13.sh` `run_b`, `classify`, `records_root`; `check-step-v13.py` b rows, `--classify-ref/-ref-k/-prev/-prev-k`, `partc_rows_check` over `differences.tsv.gz` with `mk-admit-v13.py`'s `partc-row` lines, the part D "every test passes" STOP, the K6 annotation |
| 2.5 item 6, 93a's step-c admission | `config-v13.sh` `STEPC_ADMIT_LIST`, `STEPC_ADMIT_COMMIT`, `STEPC_ADMIT_KEY`, `STEPC_ADMIT_MSG`; `run-step-v13.sh` (the list required at commit 1, HASHCHECK, `listed_by` before RB-4's first HELD, `STEPC_ARGS`); `check-step-v13.py` `read_stepc_list`, `stepc_reading`, `stepc-admit-check`; trx rows keep the failure message beside the outcome |
| 2.5 step c's rows (a key's outcomes as a sorted list, a pass when every result passed, keys compared escaped: v13 fix 4, `trx_rows`, `all_passed`, `outcomes_canon`) and the timing rule items 1-5 | `run-step-v13.sh` `run_c`, `rerun_tests` and the "step c's timing rule" block; `lib-v13.sh` `stepc_decide` (with `stop-rerun-incomplete`); `check-step-v13.py` `stepc-class`, `timing`, `--rerun-keys-only --overlay-base --expect-keys`. There is no third taking (item 5). *(2026-12-15, v13 fix 11, answer 136a: a timing-only stop outside 90a of a commit in `lib-v13.sh` `STEPC_OWNER_IDS` (3c) is continued by the owner record, `lib-v13.sh` `stepc_owner` and `stepc_owner_expect`, read by `commit-candidate-v13.sh`; `stepc_decide` and run-step's block unchanged.)* *(2026-12-16, v13 fix 13, answer 147a: the ids are the rows of `lib-v13.sh`'s per-commit owner table, `stepc_owner_row` (3c 136a, 3e 147a), each with its answer, dated text, pin and prior list; `stepc_owner_listed`; the answer branch.)* *(2026-12-18, v13 fix 15 and its close, answer 170a, ruling (cvii): rows 4a, 4b, 4c and 4d, each 170a with `../docs/stepc-owner-170a-2026-12-18.md` at its pin (601188f4), prior list `-` held empty by `stepc_owner_row` (no carry: a step taken under another list is refused at that step), fix 15; 4 (not made, 165a) and 5 to 11 are not rows.)* |
| 2.6 item 3, answer 105a (two probes read against the reference in the dated list's ranges; v13 fix 5); answer 140a's list from 3e (v13 fix 12); the B-1 order to commit 11 held in lib (v13 fix 14, 161a); an unresolved base or start line refused (v13 fix 14, 162a) | `config-v13.sh` `B1REF_LIST`, `B1REF_PROBES`, `B1REF_COMMIT_ORDER`; `lib-v13.sh` `B1REF_EXT_*`, `b1ref_ext_governs`, `b1ref_list_for`, `b1ref_ext_first`, `b1ref_ext_check`; `B1REF_COMMIT_ORDER_161A` and `b1ref-order` (v13 fix 14); `run-step-v13.sh` the "answer 105a's companion list" block (`B1REF_ARGS`, `BLIST`, the `B1REF-140A` line) and `check`; `check-step-v13.py` `read_b1ref_list`, `b1ref_row`, the step-d block of `cmd_check`, `b1ref-check`; `prestart-v13.sh` the B1REF block |
| 2.6 step d (vectors, bundle probes, B-1 probes under 99a, snippets under 94a), prestart condition (91), dynamic functions (95a) | `run-step-v13.sh` `run_d`, `run_b1_probes`, `b1_probes_check`, `snippets_check`, `run_snippets`, `before_rb4`; `check-step-v13.py --b1probe-rule manifest` (DIFF a STOP, no reading a STOP, a matching move INFO; at the reference `REFDIFF` and `FLAG`, recorded), `--snippets-rule` (`d|snippet` rows); `prestart-v13.sh` (RB-4's inputs at every `ref-*` launch, before the lock) |
| 2.7 e steps, subsets, status only, runner failure → 35c | `config-v13.sh` `E_SUBSET_*`; `run-step-v13.sh` `run_e`; `check-step-v13.py` `e_rows` (incomplete or `infrastructure` → rc 20; a message move → INFO) |
| 2.7 population check | `config-v13.sh` `E_POP_*`; `check-ref-v13.py facts --pop` |
| 3 reference runs, reference mode, labels, a test failing at the reference | `run-step-v13.sh` (A3_PREV unset and commit = REF_BASE → reference mode; REFSTOP → 35c rerun into `<step>-35c`, rc 10); `check-step-v13.py --reference`. RB-4 labels must be `ref-<step>` (the 89a check reads `lock ref-* HELD`). |
| 3 checks against merged facts | `check-ref-v13.py facts` (the 89 probes are INFO only; answer 105a's two probes against `B1REF_RECORDED`, `REF105A-DIFF` rc 10, `read_recorded`; `ref_path_ok`: v13 fix 6) |
| 3 hashing, `MANIFEST.sha256` | Session (`sha256sum`); checked by `launch-v13.sh --pin-check` |
| 3 retake (N-13) | `check-ref-v13.py retake` (labels `refv-<step>` into `$REF-verify`) |
| 4.1 launcher | `launch-v13.sh` |
| 4.2 lock, gate (STALL, SCAN-ERROR), stop-servers (in the dotnet environment), commands.log, runs.tsv; the machine's only gated lock (91a) | `run-v13.sh`; `lib-v13.sh` `dotnet_env`, `dotnet_tmp`; `procs-v13.py gate`, `measure`; `config-v13.sh` (91a's comment) |
| 4.3 gated.txt | `run-v13.sh` (written after HELD+PASS, `none` after exit). `running-stages.txt` is read only (`prestart-v13.sh`). |
| 4.4 prestart, live() (ix), RB-4's inputs (label `ref-*`), 105a's list at a commit's launch (v13 fix 5) | `prestart-v13.sh` (`manifest_ok`, `snippets_named`, `stepc-admit-check`, `b1ref-check`); `lib-v13.sh` `live` → `procs-v13.py live` |
| 4.5 wrap, clobber guard, sampler, watchdog (descendant tree, unreadable figures), watchdog.txt, flag, hashes last | `wrap-v13.sh`; `procs-v13.py tree` |
| 4.6 projection, CONSUMPTION_MIB, keep rule, recovery order | `prestart-v13.sh`, `run-step-v13.sh` (`disk-plan.txt`); `cleanup-v13.sh --plan` prints the order. The keep rule (8192 + archsize + 300) is the session's decision, using `archsize-v13.sh`'s output. |
| 4.8 archsize, cleanup (lock, live, literal paths) | `archsize-v13.sh`, `cleanup-v13.sh` |
| 5.1 development check | `run-step-v13.sh` step `dev` (`run_dev`); `devcheck-v13.py` (answer 105a: `read_b1ref_list`, `b1ref_row` as check-step's, `ref_d_ok`, `ref_rows`; v13 fix 6) |
| 5.2 devcmp with exactly the named substitutions | `devcmp-v13.py` (`SUBSTITUTIONS` constant) |
| 5.3 mk-tree | `mk-tree-v13.py` |
| 5.4 commit-candidate (N-15) | `commit-candidate-v13.sh` (refuses a multi-parent object; `freeze_at` with the commit's id) |
| 5.8 base and merge (97a: `WORK_BASE_RULE=ref-783e5759`, `MERGE_RULE=after-commit-2`) | `merge-v13.sh`; `run-step-v13.sh` (the base, `docs_hops`); `lib-v13.sh` `freeze_at` |
| 5.5 backup (86a), the hygiene rule | `backup-v13.sh` (`scan`; temporary index under `V13_TMP`); `config-v13.sh` `MODEL_RE`, `EMAIL_RE`, `BACKUP_MSG_RE`; `msgcheck-v13.sh` and `greps-v13.sh` read `MODEL_RE` |
| 5.6 path guard, greps | `pathguard-v13.sh`, `greps-v13.sh` |
| 5.7 msgcheck | `msgcheck-v13.sh` |
| 6.1 v13 list | Session; checked by `launch-v13.sh --pin-check` and `wrap-v13.sh` |
| 6.2 V13CHECK, the hc() fix | `lib-v13.sh` `v13c` (one FAIL form), `v13run`, `hc` (HASHCHECK-REFUSED, rc 2, for a v13-list path by any spelling or a relative path); `config-v13.sh` refuses a copy |
| 6.3 cont list, HASHCHECK, append-only, listed once, listed before | `lib-v13.sh` `hc`, `cont_record`, `cont_check`, `listed_by` |
| 6.4 DEPARTURE, refusing backdated lines | `lib-v13.sh` `dep` |
| 7 self-test items 1-28 | `selftest-v13.sh` sections "== 1." to "== 28." (v13 fix 15, answers 165a, 169a, 170a and ruling (cvii)(4): 19s at 4a and 4 refused, 19t 5 to 11 one hop, 4b none, 12 refused; 9y0, 9y9, 9y15 the table's six ids, 9z rows 4a-4d by 170a's record and 4a's refusals each by its own branch; 28p the order with 4a-4d, 28r 4 and 4e refused, 4a-4d on 3e's route; 2m and 16a5 the switch BROILER_JS_SHARED_JOIN absent from every dotnet and python3 call; (close of v13 fix 15, records review nit: 2m shows `dotnet_env` and `clean_env` drop it by hand and 16a5 that run-step's build and dotnet test records do not hold it; every other process rests on the cited code lines); at the close, 9z11 a-c naming the list `-` refused at a, 9z10 a control under `fc9c0684`, 19t4-6 to 19t4-11 and 19t7-6 to 19t7-10 169a's map for 6 to 11, 19t9 the default text `(no answer mapped)`; v13 fix 14, answers 160a-162a: 19s commit 4 over R4 and its refusals, 28p lib's B-1 order to 11, 28q b1ref_ext_first's refusals; v13 fix 13, answer 147a: 9y0-9y14, the per-commit owner table: 3e's route by 147a's record, its a-c carried under ce7bddb5 with d under the current list, 3e's refusals each by its own branch (a record naming 136a by the answer branch), 3d, 3f and 3g with a 147a record by the id branch, the carry per commit, 147a's pin, 3c with 147a's record; 9t6's override names the table's map; at the close, 9y15 `stepc-owner-expect`'s refusal of an id outside the table (rc 2), 9y16 3e's record listed after d's first launch, 9y17 3e's record naming another commit; 28o3 and 28o4, the 140a list's proof by a later launch after the base and a non-descendant launch not counted; v13 fix 12, answers 140a and 141a: 28, commit 3e's six snippet rows from node's outputs and the real rows of `$REF/d` and `b1/c3d-g/d` (13 NOTEs with an allow file, 7 STOPs without one, as 3d ran; another output still stops; `dated_140a()`), answer 140a's list (`b1ref-list-for`, check-step reading ff2-arrow-destructured against its manifest from 3e and against the reference to 3d, every `b1ref_ext_check` branch, run-step's 3e and 3d step d); 26b, 26c, 27c and 27g read 125a's and 129a's rows by their sources; v13 fix 11, answer 136a: 9g-9p, commit-candidate's step loop on step-c stops outside 90a: 3c with its filed, listed owner record takes c -> c-35c; no record, an unlisted record, other figures, a record listed after d's first launch, both takings failed, another stop key and 3d each refused by their own branch; 3b's 90a route needs no record; run-step reads no `STEPC.txt`; 9q-9s: a-c under the superseded list pass on the owner route, under another list or on 90a's route are refused; at the close, 9t-9x, 9p2, 9p3: every reachable `stepc_owner` branch, a record naming another commit, a stop whose only key is another test, an exit rc 10 at check-step.rc 0, 3d under the superseded list, step d's first launch by `out=` in any spelling or by d's label, a step d with no start line, d never under the carry, run-step's `STEPC.txt` writes only and none in launch, prestart, wrap or run-v13; v13 fix 10, answer 130a: 19r `docs_hops` on the real commits, 3c over R3 with one hop, refusals of two hops, a step input, a merge and 3d, 3b unchanged; at the close, 19r8 a hop outside `docs/` refused, 19r2's 130a suffix, and a FAIL per case rather than a stop when the real objects cannot be read; the deferred nits 6m, 26b, 26c, 26h, 26i, 27a, 27f, 27g, 27h, 27i; 27: answer 129a's 4 step-d snippet rows, from RB-10's real rows and 8 STOP lines, with an allow file, 3b-17 at another output, a move outside the 4 and 125a's 29, and mk-admit's `dated_129a()`, v13 fix 9; 26: answer 125a's 29 step-d snippet rows, from RB-6c's real rows and 58 STOP lines, with an allow file, another output at one of the 29, a move outside them, no allow row, `--prev-is-ref`, and mk-admit's `dated_125a()`, v13 fix 8; 25: the vector rows' answer in the report's form, from RB-5a-1r's 32 real step-d rows with a plain `match|*` control row, v13 fix 7; 24: devcheck's reading of 105a's list, check-ref's REF105A check and path refusals, the real recorded file and corrected dated text, v13 fix 6; 23: answer 105a's per-probe reading, its list's form, prestart's and run-step's refusals, v13 fix 5; 22: RB-4's ref-b and ref-c defects from their real inputs, v13 fix 4; item 6 also has `6l`/`6m` for `mk-admit`, `6s` for step d's snippet rows, `6f2` for 98a's allow file, `6l3`/`6l4` for 99a, `6t` for 93a, `6u` for the B-1 probes at the reference, `6v` for 92a's warning stop; 2h-2k stop-servers' dotnet environment, `dotnet_env`'s refusals and its allowlist (2k: the planted `FAKE_TEST_TOKEN`, a control call); 2l `clean_env` by hand, its refusals and a control call; 16 and 18 run run-step to its end with a fake dotnet (16a2-16a3 its build, stop-servers and the sdk line in one environment; 16a4 the allowlist at the build and the tests; 18n at step e's runner; 18o the candidate tree's `compare_parse_corpus.py` and the pinned `classify_c.py` without the planted name, with control calls), 16p-16r 93a's list, 16s prestart's RB-4 inputs, 16t/16u a set listed too late, 16v the warning stop end to end, 16x a commit id not made; 17 the confinement; 19 the merge, the 12-08 rule and docs-only commits; 20 no planted value in any recorded call or any file of the run folder; 21 no python3 call of the stage scripts outside the cleared environment but `procs-v13.py measure`, with a control copy); an EXIT/INT/TERM trap removes section 14's trailer copies and section 17's probe path on any exit |
| 7.1 dotnet smoke | not a script of this folder: launched by hand through `run-v13.sh` and `wrap-v13.sh` at RB-3; a retaken smoke runs its dotnet commands through `bash lib-v13.sh dotnet-env <label> ...` |
| 8 N-1 … N-21 | N-2 `config-v13.sh` / `run-v13.sh`; N-3 4.7 codes; N-4 `run_b`; N-6 `CONSUMPTION_MIB`; N-7 label `d`; N-8 e runner failure vs list STOP, warnings a stop from commit 1 (92a, N-27); N-9 terser; N-11/N-12 step c block; N-13 `check-ref-v13.py retake`; N-14 no 73b code; N-15 `commit-candidate-v13.sh`; N-16 `run_b` `classify` per entry; N-17 `cleanup-v13.sh --plan`; N-18 `BUILD-35C`; N-19 `commit-id.txt`; N-20 `WORK_BASE_RULE`/`MERGE_RULE`, `merge-v13.sh`; N-21 e messages INFO; N-22 `confine`; N-23 `docs_hops`; N-24 the step-c list's form; N-25 `freeze_at`'s id rule; N-26 a B-1 probe with no reading; N-27 `check-step-v13.py warnings`; N-28 `REFDIFF` at the reference; N-29 `STEPC_ADMIT_MSG`; N-30 `prestart-v13.sh`'s `ref-*` block; N-31 `check-step-v13.py` `trx_rows`/`all_passed`; N-32 `run-step-v13.sh` `AIDROOT`; N-33 `B1REF_LIST`, `check-step-v13.py` `--b1ref-list`/`b1ref-check`, prestart's and run-step's B1REF blocks, from 3e `lib-v13.sh` `b1ref_ext_check`; N-34 `devcheck-v13.py --b1ref-list` (from 3e the list `b1ref-list-for` prints), `check-ref-v13.py facts --b1ref-recorded`, `B1REF_RECORDED`; N-39 `mk-admit-v13.py` `dated_140a()`, `lib-v13.sh` `B1REF_EXT_*` |

## Choices these scripts make that the spec does not state (for review)

These are procedure choices made while writing the scripts. The ones marked **R-** may need a reviewer's eye, or an
owner question if a reviewer finds that one changes what a step compares.

- **Exit codes** (now in spec 1.5):
  - 2: usage, or a refused input.
  - 3: a folder that must not exist exists (`$BUILD/<label>`, `$SUITE`, `<out>-35c`), or the archive command failed.
    The floors give 88, per 1.2 and 4.7.
  - 4: `check-step-v13.py` could not compare (a usage or unreadable-folder error after a full run).
  - 6: a run failure after its one 35c rerun, a 35c rerun that did not answer every stopped test, or a build that
    passed only at its 35c second build: a stop to the owner.
  - 20: `check-step-v13.py`'s "outputs incomplete", which `run-step-v13.sh` turns into the 35c path.
- **Interfaces.**
  - `run-step-v13.sh <label> <step> <commit40> <out>`, where the spec gives `run-step-v13.sh <step>`.
  - `wrap-v13.sh <label> <out> <cmd…>`.
  - `launch-v13.sh` needs `B1_STAGE` (prestart's running-stages row).
  - The build tree is `$BUILD/<label>`, and a dev check's is `$BUILD/dev-<c>-dev<k>`. This is what gives devcmp's
    substitution 1 its meaning.
- **Rows.**
  - `rows.tsv` per step folder, normalised, is the compared form.
  - An earlier folder's `rows.tsv` is used only if its `hashes.txt` lists it at its sum.
  - Test keys use the trx `testName`.
- **R-1 (resolved by the fixer).** Step e compares the status only; a failure-message move is an INFO line (spec 2.7,
  N-21). `E_MESSAGE_RULE` is gone.
- **R-2 (resolved).** Step a admits by key (P lines of `part-c-p-moves.tsv`, K accepted or crashed to refused, M), for
  the strict, sloppy and module variants only; step b holds every classified move to the list's rows
  (`partc_rows_check`, spec 2.4), and every unclassified row stops unless the 12-05/12-08 J rows admit it.
- **R-3.** 12-04b's EE0162 rows are admitted at P with the row's type and message as a glob, `refused|<type>|*<message>*`,
  and their row (EE0162) is held at step b.
- **R-4.** `PREV_RULE` also governs `classify_c.py`'s previous-commit runs (their unclassified lines).
- **R-5 (resolved).** `check-ref-v13.py` reads the 89 listed probes against `probes/answers.tsv` (6fda6ca4's record) as
  INFO lines only.
- **R-6 (resolved).** `classify_c.py` runs once with `codes-P.tsv` and once with `codes-K.tsv` per base; each entry is
  read from its own run (spec 2.4, N-16). `CODES_ENTRY` is gone.
- **R-7.** `greps-v13.sh` reads all comment lines of the compiler folder at the candidate, not only the added ones, as
  5.6 states. A pre-existing `.cs:N` comment would hit.
- **R-8.** The gate's heavy list includes other `launch-v13.sh`/`run-v13.sh` processes, as 4.2 states. Two concurrent
  launches would wait on each other, and prestart's `live()` prevents that case.
- **R-9.** The e-step population counts were read at c3a4 (TRANSCRIPT L1698; report L407). The order of the "99/4" and
  "747/33" pairs is not named, so `facts` checks passed exactly and the other two as an unordered pair.
- **R-10 (resolved).** At the reference, a step-b or step-c test that does not pass is a REFSTOP: one 35c rerun into
  `$REF/<step>-35c`, then RB-4 stops to the owner (spec 3; conditional NEXT_Q in `../OWNER-QUESTIONS-v13.md`).
- **R-11.** The surviving B-1c2r lens text (TRANSCRIPT L47) expected v12's commit "via git commit -F". Spec N-15
  deliberately takes the fast-forward instead.
- **R-12.** `backup-v13.sh` fetches the backup branch into `$REPO`'s object store only if the remote tip is not local.
- **R-13.** "Negative results" counts results with `negative: true`, or with a reason starting "negative test expected".
- **R-14.** `run_test262.py` runs under the clean environment with `TMPDIR` under `$BUILD`, using
  `--terser-module $TERSER_DIR/node_modules/terser`.
- **R-15.** The bundle is made with `git bundle create $BUNDLE_PATH sjl-15-5` and then verified. PR-155-16's exact
  letter was not re-read here.
- **R-16 (revised twice).** The model-identifier pattern `MODEL_RE` is anchored on model-name tokens (a family name
  as a word or right after the vendor word, spelled letter by letter in brackets, or the vendor word with a version,
  space-separated, run together or hyphenated, multi-part included, not inside a path) and names no identifier itself;
  scratch paths `/tmp/claude-0/...` and `/tmp/claude-1/...` never match (spec 5.5; self-test 12d3, 14h2, 14h3).
- **R-17.** Step b's classes are filtered with `FullyQualifiedName~<class>.` per project. The trailing dot stops prefix
  collisions.
- **R-18 (answered, 99a).** `B1PROBE_RULE=manifest`: a B-1 probe DIFF, or a probe row with no MATCH/DIFF reading, is a
  STOP; a move that matches its manifest is an INFO line.
- **R-19 (answered, 94a).** Snippet sets (`B1_DEV_SNIPPETS`, and `B1_SNIPPETS` at step d under `SNIPPETS_RULE=dev-and-d`) must
  be in a cont list recorded before RB-4's first HELD (89a's words; 94a: "hashed before RB-4").
- **R-20 (revised).** The watchdog reads `/proc` directly (never the self-test's fake) to find the run's descendants,
  and signals only process groups led by a process of the run's own tree. It lists the tree before the first signal
  and keeps that listing for the wait and the KILL (a listing taken after the root's group died missed a reparented
  `timeout` grandchild: self-test case 5f, found in the fixer's confined run). Each listed pid carries its start time,
  and a pid or group is waited on or signalled only while it matches (a group: while its leader matches or is gone);
  the root's own group is signalled last, and wrap lets a fire finish before it writes its records (the reconciliation
  fixer's run showed a wrap that stopped the watchdog at the root's death leaving the `timeout` grandchild alive).
- **R-21.** `greps-v13.sh` locates each added-line hit as `<path>:<new line number>` from the diff's headers; a model
  hit is given by location only (spec 5.6; self-test 10g, 10g2).
- **R-22.** `check-ref-v13.py --pa-blob` is honoured only when `--ref` and `--out` both resolve under `$V13/selftest`;
  otherwise `PA-BLOB-REFUSED`, rc 2 (spec 7 item 18; self-test 18m). RB-4 passes no `--pa-blob`.
- **R-23 (RB-1b).** The merge's tree is commit 2's root with main's `docs` entry; the procedure refuses a commit 2 that
  changed `docs/` (the redo's commits 1 to 2 change none) instead of merging two `docs/` trees. The greps are not run on
  the merge (main's text is merged text, not the redo's added lines).
- **R-24 (RB-1b).** 93a's list is read by `check-step-v13.py` and `run-step-v13.sh`, not translated by `mk-admit-v13.py`
  (which reads merged files only); its row adds a commit and a message column to design 9.1's five.
- **R-25 (RB-1b).** "Before the merge" for the 12-08 file is ancestry plus the commit id (`MERGE_BEFORE_IDS`); run-step
  reads the id for the freeze from the folder's `commit-id.txt` before verifying it, and refuses (rc 2) right after if
  the verified id differs; nothing is built in between.
- **R-26 (RB-1b; narrowed by RB-1b's fixer).** `docs_hops` lets a step's commit reach its `A3_PREV` commit through at most
  three docs-only first-parent commits, a merge only the recorded one, and only for a commit whose id is in
  `DOCS_HOP_IDS` (`3a 3b`, 87a's order); no hop may change a path of `STEP_INPUT_PATHS`; whether R1 itself takes gated
  steps is not v13's (RB-2's design, RB-5's brief).
  *(2026-12-15, v13 fix 10, answer 130a: 3c may also stand over docs-only commits, at most one and never a merge (R3
  f711a2b0 over 3b 541ebb42), touching no path of `STEP_INPUT_PATHS`; its id is in `DOCS_HOP_ONE_IDS`, held in
  `lib-v13.sh` beside `docs_hops`, not in `config-v13.sh`, whose `DOCS_HOP_IDS` (`3a 3b`) and `DOCS_HOPS_MAX` are
  unchanged; any other id (3d and later) is still refused; self-test 19r. Not taken: a per-id hop count in
  `config-v13.sh`.)* *(2026-12-15, close of v13 fix 10: the allowance is by id and count, not pinned to R3's id (R3 is
  the case it was made for); that this lib-held list carries out (lxx)'s "DOCS_HOP_IDS gains 3c" awaits the session's
  ruling (fix 10 report 12.3 item 1); self-test 19r8 refuses 3c over one commit that changes a path outside `docs/`.)*
  *(2026-12-17, v13 fix 14, answer 160a: 4 joins `DOCS_HOP_ONE_IDS` (R4 4234139b over o3g 0d446088), one hop, never a
  merge, no step input, nothing outside `docs/`; 5 and later still refused; self-test 19s.)*
  *(2026-12-18, v13 fix 15, answers 165a and 169a: `DOCS_HOP_ONE_IDS="3c 4a 5 6 7 8 9 10 11"`: 160a's hop moved
  from 4 to 4a, and 5 to 11 one hop each in the same form; 4, 4b, 4c, 4d and 12 refused (4b to 4d stand on the
  one before); self-test 19s, 19t.)*
- **R-27 (RB-1b's fixer).** Reading (o)'s warning stop keys a warning without its `(line,col)`; a warning whose text
  moves (for example a renamed variable in the same file) is a new warning and stops. The reference's step must have
  been built with the same project set, which `build_list` gives per step label.
- **R-28 (RB-1b's fixer).** At the reference a B-1 probe DIFF is recorded only (`REFDIFF`, `FLAG`): the session's reading
  of 99a, stated in spec 2.6 item 3 and in the conditional question RB-1b drafted; the owner may overturn it.
- **R-29 (RB-1b's fixer).** `STEPC_ADMIT_MSG` was read from code at 783e5759 (no trx of A-3's commit 1 survives): if the
  run shows another message shape, commit 1's step c stops, which is the safe side; the pattern is not widened at the run.
- **R-30 (RB-1b's fixer).** Prestart's RB-4 block keys on the label `ref-*`, the same prefix `rb4_first_held()` reads;
  a reference launch under another label would neither be checked there nor count as RB-4's first HELD.
- **R-31 (v13 fix 5).** "A commit's launch" is a launch whose commit is not `REF_BASE` (a development check of a
  candidate included, which is stricter than 105a's "before commit 1"); "written before commit 1" is proved at step d as
  "in a cont list recorded by the first `start` line in `launch-events.log` whose commit is not `REF_BASE`". The probes
  are read against the reference folder each step is compared on (the retaken `$REF/d`), not against the first taking's
  answers that the dated text records; a retaken reference answering either probe otherwise is the session's to bring to
  the owner before commit 1 (the scripts would compare with the new answer; since v13 fix 6 `check-ref-v13.py facts`
  writes `REF105A-DIFF` and rc 10 for it, R-32). A commit id outside `B1REF_COMMIT_ORDER`
  (a commit after 3g, or an id not planned) stops step d (2) until the order is extended in a new list.
- **R-32 (v13 fix 6).** devcheck's 105a reading compares the dev answer, escaped but not path-normalised, with the
  reference's normalised `rows.tsv` answer: an answer holding a build or tree path would read as a move (NOT CLEAN, the
  safe side); 105a's two answers hold none. devcheck copies check-step's two list functions rather than importing
  check-step (whose V13CHECK a by-hand devcheck call would not cover); self-test 24i2 holds them equal. The REF105A check
  sits in `check-ref-v13.py facts`, which RB-4 runs after the last `ref-*` step and before any `refv-*`: a difference
  stops RB-4 there, before the retake set, and every commit (prestart, run-step) still reads the retaken `$REF/d`. The
  recorded file is a separate small file at a new path rather than a `recorded` column in `B1REF_LIST`, so the listed
  list (adc48e87), check-step's reader and fix 5's self-test stand unchanged. `--ref`/`--verify` are held to the real
  `$S/ref`/`$S/ref-verify` (or the self-test's root), so the first taking's kept trees cannot be passed by mistake.
- **R-33 (v13 fix 11, answer 136a, 2026-12-15).** The owner record is checked by its bytes (`stepc_owner_expect`'s four
  lines: the commit, the answer with the dated text's path and pinned sum, both takings' figures from `c/timing.txt` and
  `c-35c`), so a record naming other figures is refused, not only an unlisted one. "Listed before step d's launch" is
  proved as `listed_by` against the first `start` line of `launch-events.log` whose `out=` is exactly
  `<commit folder>/d`; with no such line (commit-candidate called before any d, or the folder spelled otherwise than at
  the launch) the limit is the call's own time, which is weaker: the session lists the record before launching d.
  `run-step-v13.sh` holds nothing back after a step-c stop (it never did); only `commit-candidate-v13.sh` reads the
  record, so a d or e taken without it is simply never committed. The id set and the text's pin live in `lib-v13.sh`,
  beside `DOCS_HOP_ONE_IDS`, so `config-v13.sh` and `STEPC_90A_COMMITS` stay unchanged. Because every v13 change makes a
  new list and commit-candidate requires each step's `env.txt` to name the current one, 3c's steps a, b and c, taken under
  `c67f0b3d` before this fix, are accepted under that one named list (`STEPC_OWNER_PRIOR_LIST`) on the owner route only;
  it is pinned, not "any earlier list", and 90a's route and every other commit keep the current-list rule. *(Close of
  v13 fix 11, 2026-12-15: the weaker case is gone. Step d's first launch is the earliest `start` line naming
  `<commit folder>/d` by `out=` in any spelling (`realpath -m -s`) or by d's label; a folder holding a step d with no such
  line is refused; "now" is the limit only when the folder holds no step d. The order stays: file the record, list it,
  then launch d, whose launch records the cont list before its start line.)*
- **R-37 (v13 fix 15, answers 165a, 169a, 170a, 2026-12-18).** 165a's order replaces 161a's id 4 by 4a-4d in the same
  lib override, so no site changes and 4 is refused everywhere the order is read; it is not added to `NOT_MADE_IDS`
  (config, 92a's text), so a step a, b, c or e of a folder naming 4 is refused by `docs_hops` over R4, and its step d
  by the order. 169a's hop is by id and count: a records commit may sit before any of 5 to 11 once, not before 4b,
  4c or 4d. 170a's rows carry prior list `-`: a v13 change between a lettered commit's step c and its step d would
  need its own row change (a new text and list), as fixes 11 and 13 made. The switch `BROILER_JS_SHARED_JOIN` is
  checked by name only (2m, 16a5); config-v13.sh is not read, and whatever it sets, `dotnet_env` passes no name
  outside lib's allowlist. Correction of R-36 (fix 14 close RN-1): devcheck does not read lib's order itself; it
  takes `--b1ref-order` by hand from `lib-v13.sh b1ref-order`.
  *(Close of v13 fix 15, 2026-12-18, mechanism review nit: "refused everywhere the order is read" reads exactly:
  a step a, b, c or e naming 4 is refused by `docs_hops` only when 4 stands over R4 or any other commit; a 4
  standing directly on its previous gated commit passes a, b, c and e with no hop line and is refused at step d by
  the order, so `commit-candidate-v13.sh` never makes it; no folder names 4. 170a's `-` is held empty by
  `stepc_owner_row` (selftest review should-fix 1, self-test 9z11).)*
- **R-36 (v13 fix 14, answers 160a-162a, 2026-12-17).** 161a's order is set over config's constant at lib's load, not
  read beside it at each site, so run-step, prestart, check-step and devcheck read one order and none of them changes;
  lib sets it only when config's value is exactly the 12 ids 161a extends, so a different config value is left as it
  is and 4 to 11 stay refused (fail safe), and `b1ref-order` shows which. 160a's hop is commit 4's alone (5 over a
  records commit is refused), by id and count as 3c's. 162a's refusal covers the base and the start lines up to the
  first launch after it; a later line cannot change the limit and is not judged; a missing log still means now.
- **R-35 (v13 fix 13, answer 147a, 2026-12-16).** The owner route is per commit: a table of rows in `lib-v13.sh`
  (`stepc_owner_row`), not a second set of constants, so each answer keeps its own text, pin and prior list and every
  check is written once. A row's prior list is the one list its commit's a, b and c were taken under (3c: `c67f0b3d`; 3e:
  `ce7bddb5`); another commit's prior list is another list for it, so 3e under `c67f0b3d`, or 3c under `ce7bddb5`, is
  refused at step a. The record's answer is checked by its own branch before the byte compare, so a record naming 136a
  in 3e's folder reads as the wrong answer, not as "other figures". 136a's dated text (pinned, not edited) says "3d, 3e,
  3f and 3g keep 90a's end"; for 3e, 147a's text supersedes that sentence. A row is added only by an owner's answer for
  that commit and a new dated text.
- **R-34 (v13 fix 12, answers 140a and 141a, 2026-12-16).** Answer 140a's list is a whole list (105a's rows with
  ff2-arrow-destructured's split), read in place of config's from 3e, so check-step, devcheck and the list's form stay as
  they are; a list holding only the two ff2 rows would need a reader of two lists. Its pin in `lib-v13.sh` makes an edited
  copy a refusal whatever the cont list says. The proof's limit is the first `start` line whose `commit=` descends from
  commit 3d (o3d, `B1REF_EXT_BASE`) and is not it, found with `git merge-base --is-ancestor` in `$REPO`: a launch of o3d
  itself (3d's own steps, a diag run on o3d's build) does not count, and a dangling candidate of an earlier commit (not a
  descendant of o3d) does not either; with none, the limit is the call's own time, so the session lists the list before
  3e's first launch of any kind that writes a `start` line. The six admission rows carry no commit id (as 125a's and
  129a's, rulings (lv) R-1, (lxviii)(4)); only a commit whose allow file names a row with both answers takes it, so at 3d
  (no allow file) the same moves stop (self-test 28e).
