# v13 scripts: SJL-15.5 B-1 redo (stage RB-1, written on paper)

These scripts implement `../spec-v13.md` (sha256 `2a4026a1a2500a3951b692c2e02b55e6d0449532efda43e967ee44e0ceaec773`, after the reconciliation
fixer's changes; the questions writer's text was `9368183648341dc7ba1557fea980ad818ae9d45c5eeb593c855aabe98d2ef79c`;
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

Nothing here is hashed into a list. The session does that.

## Before RB-3 (the session's steps; none is taken by this stage)

1. **Admission table.** Run
   `python3 -I mk-admit-v13.py --repo /home/user/broiler.js --commit 18345e2b1dfc08a4d6ed91c8bd1c130a15fc783d --out <this folder>/admit-v13.tsv`.
   It reads only through `git show` and checks each source against its logged SHA-256.
2. **Terser (N-9).** Install Terser once from 783e5759's `package-lock.json` with `npm ci` into `$S/tools/terser`. Write
   its tree digest to `terser-digest-v13.txt` as one 64-hex line, using the same digest that `launch-v13.sh` computes:
   `find . -type f -print0 | sort -z | xargs -0 sha256sum | sha256sum`.
3. **Trailers.** Write `$S/b1/notes/trailers.txt`, holding the two commit trailers exactly as carried. The scripts never
   contain trailer text; the self-test copies this file at run time for its item 14 (and fails that item while the
   file is missing).
4. **Owner answers into constants.** Set `PREV_RULE` (Q-155-55), `B1PROBE_RULE` (Q-155-56),
   `SNIPPETS_RULE` (Q-155-51, 89a's snippets: `dev-and-d`, the strict default, or `dev-only`) and `WORK_BASE_RULE`
   (Q-155-54, the branch's base: `pending`, the strict default, `main-18345e2b` or `ref-783e5759`) in `config-v13.sh`
   from the answers. The questions are `../../questions-48/QUESTIONS.md` (Q-155-48 to Q-155-56); Q-155-50's first
   option, Q-155-52's second and Q-155-54's first also need v13 changes, reviewed and self-tested before their use. `MERGE_RULE` has one value, `refuse`; an
   answer that needs a merge object needs a reviewed merge script first (spec 5.8).
5. **v13 list.** Build `$V13/scripts-sha256-v13.txt` with `sha256sum` over the absolute paths of every file in this
   folder, `admit-v13.tsv` and `terser-digest-v13.txt` included, and nothing else. Its sha256 is `B1_LIST_SHA256`.
   Record it in the records and the backup.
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
- **Step d under `SNIPPETS_RULE=dev-and-d`** needs `B1_SNIPPETS` (a snippet folder with its `MANIFEST.sha256`, listed
  before RB-4's first HELD), at the reference too.
- **Backup message files** that may carry the exact trailers are the backup's `<message file>`, `$TRAILERS_FILE`, and
  under `$BACKUP_SRC` only `message-<name>.txt`, `backup-message.txt` or `trailers.txt` (spec 5.5); a trailer line in
  any other record fails the hygiene check.

## Files

| File | What it does |
|---|---|
| `config-v13.sh` | The single configuration file, sourced by every shell script: all paths (spec 0.2), pins (0.3), floors and constants (4.5-4.7, 2.1, 2.5). It also has self-test mode: only with `V13_SELFTEST=1` and a root under `$V13/selftest/` are paths rebased and fake `df`/loadavg/`/proc` honoured. |
| `lib-v13.sh` | `v13c`, `hc`, `dep`, `cont_record`, `cont_check`, `live`, `confine`, `machine_record`, `archsize_line`, `stepc_decide`. Each can also be run directly (`bash lib-v13.sh v13c <path>` and so on). |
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
| 1.2.4 build, its environment, 35c second build, exit 5, `build-warnings.txt` | `run-step-v13.sh` `build_once` and the following block |
| 1.2.5 freeze re-read (91) | `run-step-v13.sh` `freeze_check` (also in `commit-candidate-v13.sh`) |
| 1.2.6 machine record | `lib-v13.sh` `machine_record`; `logs/machine-before.txt`, `machine-after.txt` |
| 1.2 items 7-9 commit id, previous folders (`WORK_BASE_RULE`), folders that must not exist | `run-step-v13.sh` head (`commit-id.txt`, `verify_folder`, `step_prev_dir` with the label map; `A3_PREV=ref` refused while `WORK_BASE` is unset); `launch-v13.sh`, `prestart-v13.sh`, `wrap-v13.sh` |
| 1.2 item 10 output confinement | `config-v13.sh` `CONFINE_ROOTS`; `lib-v13.sh` `confine` (launch, wrap, run-step, commit-candidate); `confine()` in `check-step-v13.py`, `check-ref-v13.py`, `devcheck-v13.py`, `devcmp-v13.py`, `mk-admit-v13.py` |
| 1.3 environment interface | `run-step-v13.sh` (`env.txt`); `launch-v13.sh` start line. `B1_COMMIT_ID` is optional and must equal the folder's `commit-id.txt`. |
| 1.4 step folder contents, `hashes.txt` written last | `wrap-v13.sh` writes `hashes.txt` after its last write (`lib-v13.sh` `hash_folder`); `run-step-v13.sh` `seal35` for a 35c folder. Logs are named `logs/<label>.{out,err,exit}.txt`. |
| 1.5 / 4.7 return codes | `run-step-v13.sh` header (2, 3, 4, 5, 6, 10, 88, 90, 91); `wrap-v13.sh` (2, 7, 87, 90); `prestart-v13.sh` (88, 90, 91) |
| 2.1 comparison, NOTE/STOP/INFO forms, SUMMARY, rc | `check-step-v13.py` `cmd_check`, `prev_judge`, `finish` |
| 2.1 hashed list | `mk-admit-v13.py` → `admit-v13.tsv`; read by `check-step-v13.py` `load_admit`/`admitted` |
| 2.1 not read (89a) | `mk-admit-v13.py` writes 12-04b's probe-w1 rows as comments only; no `d-w1` key exists |
| 2.1 previous commit, `PREV_RULE` (Q-155-55) | `config-v13.sh` `PREV_RULE=strict`; `check-step-v13.py` `prev_judge`, with the four rule values |
| 2.1 list stop ≠ run failure | `check-step-v13.py` rc 10 vs rc 20; `run-step-v13.sh` `rerun35c` only on a run failure |
| 2.2 allow file, label map, commit id | `check-step-v13.py` `load_allow`; `prestart-v13.sh` and `run-step-v13.sh` HASHCHECK and `listed_by`; `commit-candidate-v13.sh` writes `label-map.txt` before the fast-forward; `run-step-v13.sh` `step_prev_dir` reads it; `c-35c/rows.tsv` overlaid (`check-step-v13.py --overlay-base`) |
| 2.3 step a | `run-step-v13.sh` `run_a`; `check-step-v13.py` `extract("a")`; `mk-admit-v13.py` (admissions by key for strict, sloppy, module); `compare_parse_corpus.py acceptance` cross-check written beside it |
| 2.4 step b (dump, codes aid, classify_c per entry, closure classes + PR-155-15's class, part C's rows) | `run-step-v13.sh` `run_b`, `classify`, `records_root`; `check-step-v13.py` b rows, `--classify-ref/-ref-k/-prev/-prev-k`, `partc_rows_check` over `differences.tsv.gz` with `mk-admit-v13.py`'s `partc-row` lines, the part D "every test passes" STOP, the K6 annotation |
| 2.5 step c and the timing rule items 1-5 | `run-step-v13.sh` `run_c`, `rerun_tests` and the "step c's timing rule" block; `lib-v13.sh` `stepc_decide` (with `stop-rerun-incomplete`); `check-step-v13.py` `stepc-class`, `timing`, `--rerun-keys-only --overlay-base --expect-keys`. There is no third taking (item 5). |
| 2.6 step d (vectors, bundle probes, B-1 probes, snippets), prestart condition (91), dynamic functions | `run-step-v13.sh` `run_d`, `run_b1_probes`, `b1_probes_check`, `snippets_check`, `run_snippets`, `before_rb4`; `check-step-v13.py --b1probe-rule`, `--snippets-rule` (`d|snippet` rows) |
| 2.7 e steps, subsets, status only, runner failure → 35c | `config-v13.sh` `E_SUBSET_*`; `run-step-v13.sh` `run_e`; `check-step-v13.py` `e_rows` (incomplete or `infrastructure` → rc 20; a message move → INFO) |
| 2.7 population check | `config-v13.sh` `E_POP_*`; `check-ref-v13.py facts --pop` |
| 3 reference runs, reference mode, labels, a test failing at the reference | `run-step-v13.sh` (A3_PREV unset and commit = REF_BASE → reference mode; REFSTOP → 35c rerun into `<step>-35c`, rc 10); `check-step-v13.py --reference`. RB-4 labels must be `ref-<step>` (the 89a check reads `lock ref-* HELD`). |
| 3 checks against merged facts | `check-ref-v13.py facts` (the 89 probes are INFO only) |
| 3 hashing, `MANIFEST.sha256` | Session (`sha256sum`); checked by `launch-v13.sh --pin-check` |
| 3 retake (N-13) | `check-ref-v13.py retake` (labels `refv-<step>` into `$REF-verify`) |
| 4.1 launcher | `launch-v13.sh` |
| 4.2 lock, gate (STALL, SCAN-ERROR), stop-servers, commands.log, runs.tsv | `run-v13.sh`; `procs-v13.py gate`, `measure` |
| 4.3 gated.txt | `run-v13.sh` (written after HELD+PASS, `none` after exit). `running-stages.txt` is read only (`prestart-v13.sh`). |
| 4.4 prestart, live() (ix) | `prestart-v13.sh`; `lib-v13.sh` `live` → `procs-v13.py live` |
| 4.5 wrap, clobber guard, sampler, watchdog (descendant tree, unreadable figures), watchdog.txt, flag, hashes last | `wrap-v13.sh`; `procs-v13.py tree` |
| 4.6 projection, CONSUMPTION_MIB, keep rule, recovery order | `prestart-v13.sh`, `run-step-v13.sh` (`disk-plan.txt`); `cleanup-v13.sh --plan` prints the order. The keep rule (8192 + archsize + 300) is the session's decision, using `archsize-v13.sh`'s output. |
| 4.8 archsize, cleanup (lock, live, literal paths) | `archsize-v13.sh`, `cleanup-v13.sh` |
| 5.1 development check | `run-step-v13.sh` step `dev` (`run_dev`); `devcheck-v13.py` |
| 5.2 devcmp with exactly the named substitutions | `devcmp-v13.py` (`SUBSTITUTIONS` constant) |
| 5.3 mk-tree | `mk-tree-v13.py` |
| 5.4 commit-candidate (N-15), 5.8 base and merge (`WORK_BASE_RULE`, `MERGE_RULE=refuse`) | `commit-candidate-v13.sh` (refuses a multi-parent object); `run-step-v13.sh` (the base) |
| 5.5 backup (86a), the hygiene rule | `backup-v13.sh` (`scan`; temporary index under `V13_TMP`); `config-v13.sh` `MODEL_RE`, `EMAIL_RE`, `BACKUP_MSG_RE`; `msgcheck-v13.sh` and `greps-v13.sh` read `MODEL_RE` |
| 5.6 path guard, greps | `pathguard-v13.sh`, `greps-v13.sh` |
| 5.7 msgcheck | `msgcheck-v13.sh` |
| 6.1 v13 list | Session; checked by `launch-v13.sh --pin-check` and `wrap-v13.sh` |
| 6.2 V13CHECK, the hc() fix | `lib-v13.sh` `v13c` (one FAIL form), `v13run`, `hc` (HASHCHECK-REFUSED, rc 2, for a v13-list path by any spelling or a relative path); `config-v13.sh` refuses a copy |
| 6.3 cont list, HASHCHECK, append-only, listed once, listed before | `lib-v13.sh` `hc`, `cont_record`, `cont_check`, `listed_by` |
| 6.4 DEPARTURE, refusing backdated lines | `lib-v13.sh` `dep` |
| 7 self-test items 1-18 | `selftest-v13.sh` sections "== 1." to "== 18." (item 6 also has `6l`/`6m` for `mk-admit` and `6s` for step d's snippet rows; 16 and 18 run run-step to its end with a fake dotnet; 17 the confinement); an EXIT/INT/TERM trap removes section 14's trailer copies and section 17's probe path on any exit |
| 7.1 dotnet smoke | not a script of this folder: launched by hand through `run-v13.sh` and `wrap-v13.sh` at RB-3 |
| 8 N-1 … N-21 | N-2 `config-v13.sh` / `run-v13.sh`; N-3 4.7 codes; N-4 `run_b`; N-6 `CONSUMPTION_MIB`; N-7 label `d`; N-8 e runner failure vs list STOP, warnings recorded only; N-9 terser; N-11/N-12 step c block; N-13 `check-ref-v13.py retake`; N-14 no 73b code; N-15 `commit-candidate-v13.sh`; N-16 `run_b` `classify` per entry; N-17 `cleanup-v13.sh --plan`; N-18 `BUILD-35C`; N-19 `commit-id.txt`; N-20 `WORK_BASE_RULE`/`MERGE_RULE`; N-21 e messages INFO; N-22 `confine` |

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
- **R-18.** `B1PROBE_RULE=strict` until the B-1 probe question (Q-155-56) is answered: every B-1 probe move is a STOP.
- **R-19 (revised).** Snippet sets (`B1_DEV_SNIPPETS`, and `B1_SNIPPETS` at step d under `SNIPPETS_RULE=dev-and-d`) must
  be in a cont list recorded before RB-4's first HELD (89a's words) until the snippets question (Q-155-51) is answered.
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
