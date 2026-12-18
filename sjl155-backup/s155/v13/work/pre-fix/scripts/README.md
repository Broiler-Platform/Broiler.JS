# v13 scripts: SJL-15.5 B-1 redo (stage RB-1, written on paper)

These scripts implement `../spec-v13.md` (sha256 `2c992dde67b1ee110b4900de294e3245140d0366c76a15b109f59201e6689bb1`).
They were written on 2026-12-11 and have **not been run**. The only checks so far are `bash -n` on every `.sh` file and
`python3 -I -m py_compile` on copies of the `.py` files under `../work/pyc/`. The self-test (`selftest-v13.sh`) is RB-3's.
Under answer 87a it runs only after the owner's answers and this file set's review.

Nothing here is hashed into a list. The session does that.

## Before RB-3 (the session's steps; none is taken by this stage)

1. **Admission table.** Run
   `python3 -I mk-admit-v13.py --repo /home/user/broiler.js --commit 18345e2b1dfc08a4d6ed91c8bd1c130a15fc783d --out <this folder>/admit-v13.tsv`.
   It reads only through `git show` and checks each source against its logged SHA-256.
2. **Terser (N-9).** Install Terser once from 783e5759's `package-lock.json` with `npm ci` into `$S/tools/terser`. Write
   its tree digest to `terser-digest-v13.txt` as one 64-hex line, using the same digest that `launch-v13.sh` computes:
   `find . -type f -print0 | sort -z | xargs -0 sha256sum | sha256sum`.
3. **Trailers.** Write `$S/b1/notes/trailers.txt`, holding the two commit trailers exactly as carried. The scripts never
   contain trailer text.
4. **v13 list.** Build `$V13/scripts-sha256-v13.txt` with `sha256sum` over the absolute paths of every file in this
   folder, `admit-v13.tsv` and `terser-digest-v13.txt` included. Its sha256 is `B1_LIST_SHA256`. Record it in the
   records and the backup.
5. **Self-test.** Run `bash selftest-v13.sh`, after the owner's answers. Its transcript is
   `$V13/selftest/selftest-v13.out`; hash it into the cont list and the backup.

## Files

| File | What it does |
|---|---|
| `config-v13.sh` | The single configuration file, sourced by every shell script: all paths (spec 0.2), pins (0.3), floors and constants (4.5-4.7, 2.1, 2.5). It also has self-test mode: only with `V13_SELFTEST=1` and a root under `$V13/selftest/` are paths rebased and fake `df`/loadavg/`/proc` honoured. |
| `lib-v13.sh` | `v13c`, `hc`, `dep`, `cont_record`, `cont_check`, `live`, `machine_record`, `archsize_line`, `stepc_decide`. Each can also be run directly (`bash lib-v13.sh v13c <path>` and so on). |
| `procs-v13.py` | Process scans for `live()` (prestart) and the gate. Also `measure`, which gives a command's rc, wall time and maxrss for `runs.tsv`. |
| `launch-v13.sh` | `--pin-check`, and the detached launch. |
| `run-v13.sh` | The lock, idle gate, `gate.log`, `gated.txt`, `commands.log`, `runs.tsv` and `stop-servers`. |
| `wrap-v13.sh` | The script check (exit 7), disk sampler and watchdog (87/90), and `watchdog.txt` with its flag line. |
| `prestart-v13.sh` | The checks before every launch (4.4). |
| `run-step-v13.sh` | One gated step: the common head (1.2), steps a, b, c, d and e, dev, the 35c paths, and step c's timing rule. |
| `check-step-v13.py` | Row extraction and comparison (2.1-2.7), reference mode (3), `stepc-class`, `timing`. |
| `check-ref-v13.py` | RB-4's checks against merged facts (`facts`), and the verifier's retake comparison (`retake`). |
| `mk-admit-v13.py` | Translates the merged predeclared list and its addenda into `admit-v13.tsv`, the hashed list check-step reads. |
| `devcheck-v13.py`, `devcmp-v13.py` | Development checks (5.1, 5.2). |
| `mk-tree-v13.py` | Index-free tree and commit object (5.3). |
| `commit-candidate-v13.sh` | Fast-forward to the gated object, label map, bundle, backup (5.4). |
| `backup-v13.sh` | The 86a backup commit and push, with the hygiene check (5.5). |
| `pathguard-v13.sh`, `greps-v13.sh`, `msgcheck-v13.sh` | Path guard, greps and message checks (5.6, 5.7). |
| `archsize-v13.sh`, `cleanup-v13.sh` | Archive size and cleanup (4.8). |
| `selftest-v13.sh` | RB-3 (section 7). `--read-merged-lists` adds a read-only `mk-admit` run. `--dotnet-smoke` is a separate part, refused unless `V13_ALLOW_DOTNET_SMOKE=1`, and it falls outside section 7 and RB-3's pass. |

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
| 1.2.4 build, its environment, 35c second build, exit 5, `build-warnings.txt` | `run-step-v13.sh` `build_once` and the following block |
| 1.2.5 freeze re-read (91) | `run-step-v13.sh` `freeze_check` (also in `commit-candidate-v13.sh`) |
| 1.2.6 machine record | `lib-v13.sh` `machine_record`; `logs/machine-before.txt`, `machine-after.txt` |
| 1.3 environment interface | `run-step-v13.sh` (`env.txt`); `launch-v13.sh` start line. Adds `B1_COMMIT_ID` for 90a's scope ("set per launch from the brief, logged"). |
| 1.4 step folder contents, `hashes.txt` written last | `run-step-v13.sh` `hash_folder`/`finish`. Logs are named `logs/<label>.{out,err,exit}.txt` (wrap knows the label, not the step). |
| 1.5 / 4.7 return codes | `run-step-v13.sh` header; `wrap-v13.sh` (7, 87, 90); `prestart-v13.sh` (88, 91) |
| 2.1 comparison, NOTE/STOP forms, SUMMARY, rc | `check-step-v13.py` `cmd_check`, `prev_judge`, `finish` |
| 2.1 hashed list | `mk-admit-v13.py` → `admit-v13.tsv`; read by `check-step-v13.py` `load_admit`/`admitted` |
| 2.1 not read (89a) | `mk-admit-v13.py` writes 12-04b's probe-w1 rows as comments only; no `d-w1` key exists |
| 2.1 previous commit, `PREV_RULE` (Q-155-48) | `config-v13.sh` `PREV_RULE=strict`; `check-step-v13.py` `prev_judge`, with the four rule values |
| 2.1 list stop ≠ run failure | `check-step-v13.py` rc 10 vs rc 20; `run-step-v13.sh` `rerun35c` only on a run failure |
| 2.2 allow file, label map | `check-step-v13.py` `load_allow`; `commit-candidate-v13.sh` writes `label-map.txt`; `run-step-v13.sh` `step_prev_dir` reads it |
| 2.3 step a | `run-step-v13.sh` `run_a`; `check-step-v13.py` `extract("a")`; `compare_parse_corpus.py acceptance` cross-check written beside it |
| 2.4 step b (dump, codes aid, classify_c twice, closure classes + PR-155-15's class) | `run-step-v13.sh` `run_b`, `records_root`; `check-step-v13.py` b rows, `--classify-ref/--classify-prev`, the part D "every test passes" STOP, the K6 annotation |
| 2.5 step c and the timing rule items 1-5 | `run-step-v13.sh` `run_c` and the "step c's timing rule" block; `lib-v13.sh` `stepc_decide`; `check-step-v13.py` `stepc-class`, `timing`. There is no third taking (item 5). |
| 2.6 step d (vectors, bundle probes, B-1 probes), prestart condition (91) | `run-step-v13.sh` `run_d`, `run_b1_probes`, `b1_probes_check` |
| 2.7 e steps, subsets, runner failure → 35c | `config-v13.sh` `E_SUBSET_*`; `run-step-v13.sh` `run_e`; `check-step-v13.py` `e_rows` (incomplete → rc 20) |
| 2.7 population check | `config-v13.sh` `E_POP_*`; `check-ref-v13.py facts --pop` |
| 3 reference runs, reference mode, labels | `run-step-v13.sh` (A3_PREV unset and commit = REF_BASE → reference mode); `check-step-v13.py --reference`. RB-4 labels must be `ref-<step>` (the 89a check reads `lock ref-* HELD`). |
| 3 checks against merged facts | `check-ref-v13.py facts` |
| 3 hashing, `MANIFEST.sha256` | Session (`sha256sum`); checked by `launch-v13.sh --pin-check` |
| 3 retake (N-13) | `check-ref-v13.py retake` (labels `refv-<step>` into `$REF-verify`) |
| 4.1 launcher | `launch-v13.sh` |
| 4.2 lock, gate, stop-servers, commands.log, runs.tsv | `run-v13.sh`; `procs-v13.py gate`, `measure` |
| 4.3 gated.txt | `run-v13.sh` (written after HELD+PASS, `none` after exit). `running-stages.txt` is read only (`prestart-v13.sh`). |
| 4.4 prestart, live() (ix) | `prestart-v13.sh`; `lib-v13.sh` `live` → `procs-v13.py live` |
| 4.5 wrap, sampler, watchdog, watchdog.txt, flag | `wrap-v13.sh` |
| 4.6 projection, CONSUMPTION_MIB, keep rule | `prestart-v13.sh`, `run-step-v13.sh` (`disk-plan.txt`). The keep rule (8192 + archsize + 300) is the session's decision, using `archsize-v13.sh`'s output. |
| 4.8 archsize, cleanup | `archsize-v13.sh`, `cleanup-v13.sh` |
| 5.1 development check | `run-step-v13.sh` step `dev` (`run_dev`); `devcheck-v13.py` |
| 5.2 devcmp with exactly the named substitutions | `devcmp-v13.py` (`SUBSTITUTIONS` constant) |
| 5.3 mk-tree | `mk-tree-v13.py` |
| 5.4 commit-candidate (N-15) | `commit-candidate-v13.sh` |
| 5.5 backup (86a) | `backup-v13.sh` |
| 5.6 path guard, greps | `pathguard-v13.sh`, `greps-v13.sh` |
| 5.7 msgcheck | `msgcheck-v13.sh` |
| 6.1 v13 list | Session; checked by `launch-v13.sh --pin-check` and `wrap-v13.sh` |
| 6.2 V13CHECK, the hc() fix | `lib-v13.sh` `v13c`, `hc` (HASHCHECK-REFUSED, rc 2) |
| 6.3 cont list, HASHCHECK, append-only | `lib-v13.sh` `hc`, `cont_record`, `cont_check` |
| 6.4 DEPARTURE, refusing backdated lines | `lib-v13.sh` `dep` |
| 7 self-test items 1-15 | `selftest-v13.sh` sections "== 1." to "== 15." (item 6 also has `6l`/`6m` for `mk-admit`) |
| 8 N-1 … N-15 | N-2 `config-v13.sh` / `run-v13.sh`; N-3 4.7 codes; N-4 `run_b`; N-6 `CONSUMPTION_MIB`; N-7 label `d`; N-8 e runner failure vs list STOP, warnings recorded only; N-9 terser; N-11/N-12 step c block; N-13 `check-ref-v13.py retake`; N-14 no 73b code; N-15 `commit-candidate-v13.sh` |

## Choices these scripts make that the spec does not state (for review)

These are procedure choices made while writing the scripts. The ones marked **R-** may need a reviewer's eye, or an
owner question if a reviewer finds that one changes what a step compares.

- **Exit codes.** These are added to spec 1.5:
  - 2: usage, or a refused input.
  - 3: the archive was refused because the tree folder exists or the archive command failed. The floors give 88, per
    1.2 and 4.7. The VM meaning of 3 in spec 1.5 is the floor; 4.7 moves the floor to 88.
  - 6: a run failure after its one 35c rerun, which is a stop to the owner.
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
- **R-1.** At the e steps, a failure-message move with an unchanged status is a STOP by default (`E_MESSAGE_RULE=stop`,
  the strict reading of 2.1). 2.7 speaks of "status change".
- **R-2.** Step a admits K moves by class, and M at any entry. Its source column says the class is read at step b, where
  every row of `classify_c.py`'s `unclassified.tsv` is a STOP unless admitted by row (the 12-05/12-08 J rows). v12's
  split between steps a and b is lost.
- **R-3.** 12-04b's EE0162 rows are admitted at P with the row's type and message as a glob, `refused|<type>|*<message>*`.
- **R-4.** `PREV_RULE` also governs `classify_c.py`'s previous-commit run (its unclassified lines).
- **R-5.** `check-ref-v13.py` compares the 89 listed probes with `probes/answers.tsv`'s `broiler_js` column, as spec 3
  says. That column was recorded at 6fda6ca4, so a mismatch at 783e5759 may be expected.
- **R-6.** `classify_c.py --codes` takes one file. The codes aid writes K and P, which are equal except for module
  variants. `CODES_ENTRY=P` is used.
- **R-7.** `greps-v13.sh` reads all comment lines of the compiler folder at the candidate, not only the added ones, as
  5.6 states. A pre-existing `.cs:N` comment would hit.
- **R-8.** The gate's heavy list includes other `launch-v13.sh`/`run-v13.sh` processes, as 4.2 states. Two concurrent
  launches would wait on each other, and prestart's `live()` prevents that case.
- **R-9.** The e-step population counts were read at c3a4 (TRANSCRIPT L1698; report L407). The order of the "99/4" and
  "747/33" pairs is not named, so `facts` checks passed exactly and the other two as an unordered pair.
- **R-10.** At the reference, step c takes no 35c rerun, because reference mode compares nothing. A failing timing test
  at RB-4 is recorded as rows.
- **R-11.** The surviving B-1c2r lens text (TRANSCRIPT L47) expected v12's commit "via git commit -F". Spec N-15
  deliberately takes the fast-forward instead.
- **R-12.** `backup-v13.sh` fetches the backup branch into `$REPO`'s object store only if the remote tip is not local.
- **R-13.** "Negative results" counts results with `negative: true`, or with a reason starting "negative test expected".
- **R-14.** `run_test262.py` runs under the clean environment with `TMPDIR` under `$BUILD`, using
  `--terser-module $TERSER_DIR/node_modules/terser`.
- **R-15.** The bundle is made with `git bundle create $BUNDLE_PATH sjl-15-5` and then verified. PR-155-16's exact
  letter was not re-read here.
- **R-16.** The model-identifier pattern is generic, `[Cc]laude[- ]?(<version>|<tier>)`, and names no identifier itself.
- **R-17.** Step b's classes are filtered with `FullyQualifiedName~<class>.` per project. The trailing dot stops prefix
  collisions.
