EDITS = [
(r'''They were written on 2026-12-11 and have **not been run**. The only checks so far are `bash -n` on every `.sh` file and
`python3 -I -m py_compile` on copies of the `.py` files under `../work/pyc/`. The self-test (`selftest-v13.sh`) is RB-3's.
Under answer 87a it runs only after the owner's answers and this file set's review.''',
 r'''They were written on 2026-12-11, reviewed by three lenses and fixed the same day by RB-1's fixer (pre-fix copies under
`../work/pre-fix/`), and have **not been run**. The only checks are `bash -n` on every `.sh` file and
`python3 -I -m py_compile` on copies of the `.py` files under `../work/`. The self-test (`selftest-v13.sh`) is RB-3's.
Under answer 87a it runs only after the owner's answers (`../OWNER-QUESTIONS-v13.md`) and this file set's review.'''),
(r'''3. **Trailers.** Write `$S/b1/notes/trailers.txt`, holding the two commit trailers exactly as carried. The scripts never
   contain trailer text.
4. **v13 list.** Build `$V13/scripts-sha256-v13.txt` with `sha256sum` over the absolute paths of every file in this
   folder, `admit-v13.tsv` and `terser-digest-v13.txt` included. Its sha256 is `B1_LIST_SHA256`. Record it in the
   records and the backup.
5. **Self-test.** Run `bash selftest-v13.sh`, after the owner's answers. Its transcript is
   `$V13/selftest/selftest-v13.out`; hash it into the cont list and the backup.''',
 r'''3. **Trailers.** Write `$S/b1/notes/trailers.txt`, holding the two commit trailers exactly as carried. The scripts never
   contain trailer text.
4. **Owner answers into constants.** Set `PREV_RULE` (Q-155-48) and `B1PROBE_RULE` (Q-155-50) in `config-v13.sh` from
   the answers; a Q-155-51 answer other than its recommended option needs a reviewed change of `run-step-v13.sh`'s
   `run_dev` and `before_rb4`.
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
- **Never** a copy of these scripts elsewhere: `config-v13.sh` refuses to run from any folder but `$V13/scripts`.'''),
(r'''| 1.3 environment interface | `run-step-v13.sh` (`env.txt`); `launch-v13.sh` start line. Adds `B1_COMMIT_ID` for 90a's scope ("set per launch from the brief, logged"). |
| 1.4 step folder contents, `hashes.txt` written last | `run-step-v13.sh` `hash_folder`/`finish`. Logs are named `logs/<label>.{out,err,exit}.txt` (wrap knows the label, not the step). |
| 1.5 / 4.7 return codes | `run-step-v13.sh` header; `wrap-v13.sh` (7, 87, 90); `prestart-v13.sh` (88, 91) |''',
 r'''| 1.2 items 7-9 commit id, previous folders, folders that must not exist | `run-step-v13.sh` head (`commit-id.txt`, `verify_folder`, `step_prev_dir` with the label map); `launch-v13.sh`, `prestart-v13.sh`, `wrap-v13.sh` |
| 1.3 environment interface | `run-step-v13.sh` (`env.txt`); `launch-v13.sh` start line. `B1_COMMIT_ID` is optional and must equal the folder's `commit-id.txt`. |
| 1.4 step folder contents, `hashes.txt` written last | `wrap-v13.sh` writes `hashes.txt` after its last write (`lib-v13.sh` `hash_folder`); `run-step-v13.sh` `seal35` for a 35c folder. Logs are named `logs/<label>.{out,err,exit}.txt`. |
| 1.5 / 4.7 return codes | `run-step-v13.sh` header (2, 3, 4, 5, 6, 10, 88, 90, 91); `wrap-v13.sh` (2, 7, 87, 90); `prestart-v13.sh` (88, 90, 91) |'''),
(r'''| 2.1 comparison, NOTE/STOP forms, SUMMARY, rc | `check-step-v13.py` `cmd_check`, `prev_judge`, `finish` |''',
 r'''| 2.1 comparison, NOTE/STOP/INFO forms, SUMMARY, rc | `check-step-v13.py` `cmd_check`, `prev_judge`, `finish` |'''),
(r'''| 2.2 allow file, label map | `check-step-v13.py` `load_allow`; `commit-candidate-v13.sh` writes `label-map.txt`; `run-step-v13.sh` `step_prev_dir` reads it |
| 2.3 step a | `run-step-v13.sh` `run_a`; `check-step-v13.py` `extract("a")`; `compare_parse_corpus.py acceptance` cross-check written beside it |
| 2.4 step b (dump, codes aid, classify_c twice, closure classes + PR-155-15's class) | `run-step-v13.sh` `run_b`, `records_root`; `check-step-v13.py` b rows, `--classify-ref/--classify-prev`, the part D "every test passes" STOP, the K6 annotation |
| 2.5 step c and the timing rule items 1-5 | `run-step-v13.sh` `run_c` and the "step c's timing rule" block; `lib-v13.sh` `stepc_decide`; `check-step-v13.py` `stepc-class`, `timing`. There is no third taking (item 5). |
| 2.6 step d (vectors, bundle probes, B-1 probes), prestart condition (91) | `run-step-v13.sh` `run_d`, `run_b1_probes`, `b1_probes_check` |
| 2.7 e steps, subsets, runner failure → 35c | `config-v13.sh` `E_SUBSET_*`; `run-step-v13.sh` `run_e`; `check-step-v13.py` `e_rows` (incomplete → rc 20) |''',
 r'''| 2.2 allow file, label map, commit id | `check-step-v13.py` `load_allow`; `prestart-v13.sh` and `run-step-v13.sh` HASHCHECK and `listed_by`; `commit-candidate-v13.sh` writes `label-map.txt` before the fast-forward; `run-step-v13.sh` `step_prev_dir` reads it; `c-35c/rows.tsv` overlaid (`check-step-v13.py --overlay-base`) |
| 2.3 step a | `run-step-v13.sh` `run_a`; `check-step-v13.py` `extract("a")`; `mk-admit-v13.py` (admissions by key for strict, sloppy, module); `compare_parse_corpus.py acceptance` cross-check written beside it |
| 2.4 step b (dump, codes aid, classify_c per entry, closure classes + PR-155-15's class, part C's rows) | `run-step-v13.sh` `run_b`, `classify`, `records_root`; `check-step-v13.py` b rows, `--classify-ref/-ref-k/-prev/-prev-k`, `partc_rows_check` over `differences.tsv.gz` with `mk-admit-v13.py`'s `partc-row` lines, the part D "every test passes" STOP, the K6 annotation |
| 2.5 step c and the timing rule items 1-5 | `run-step-v13.sh` `run_c`, `rerun_tests` and the "step c's timing rule" block; `lib-v13.sh` `stepc_decide` (with `stop-rerun-incomplete`); `check-step-v13.py` `stepc-class`, `timing`, `--rerun-keys-only --overlay-base --expect-keys`. There is no third taking (item 5). |
| 2.6 step d (vectors, bundle probes, B-1 probes), prestart condition (91), dynamic functions | `run-step-v13.sh` `run_d`, `run_b1_probes`, `b1_probes_check`, `before_rb4`; `check-step-v13.py --b1probe-rule` (Q-155-50) |
| 2.7 e steps, subsets, status only, runner failure → 35c | `config-v13.sh` `E_SUBSET_*`; `run-step-v13.sh` `run_e`; `check-step-v13.py` `e_rows` (incomplete or `infrastructure` → rc 20; a message move → INFO) |'''),
(r'''| 3 reference runs, reference mode, labels | `run-step-v13.sh` (A3_PREV unset and commit = REF_BASE → reference mode); `check-step-v13.py --reference`. RB-4 labels must be `ref-<step>` (the 89a check reads `lock ref-* HELD`). |
| 3 checks against merged facts | `check-ref-v13.py facts` |''',
 r'''| 3 reference runs, reference mode, labels, a test failing at the reference | `run-step-v13.sh` (A3_PREV unset and commit = REF_BASE → reference mode; REFSTOP → 35c rerun into `<step>-35c`, rc 10); `check-step-v13.py --reference`. RB-4 labels must be `ref-<step>` (the 89a check reads `lock ref-* HELD`). |
| 3 checks against merged facts | `check-ref-v13.py facts` (the 89 probes are INFO only) |'''),
(r'''| 4.2 lock, gate, stop-servers, commands.log, runs.tsv | `run-v13.sh`; `procs-v13.py gate`, `measure` |''',
 r'''| 4.2 lock, gate (STALL, SCAN-ERROR), stop-servers, commands.log, runs.tsv | `run-v13.sh`; `procs-v13.py gate`, `measure` |'''),
(r'''| 4.5 wrap, sampler, watchdog, watchdog.txt, flag | `wrap-v13.sh` |
| 4.6 projection, CONSUMPTION_MIB, keep rule | `prestart-v13.sh`, `run-step-v13.sh` (`disk-plan.txt`). The keep rule (8192 + archsize + 300) is the session's decision, using `archsize-v13.sh`'s output. |
| 4.8 archsize, cleanup | `archsize-v13.sh`, `cleanup-v13.sh` |''',
 r'''| 4.5 wrap, clobber guard, sampler, watchdog (descendant tree, unreadable figures), watchdog.txt, flag, hashes last | `wrap-v13.sh`; `procs-v13.py tree` |
| 4.6 projection, CONSUMPTION_MIB, keep rule, recovery order | `prestart-v13.sh`, `run-step-v13.sh` (`disk-plan.txt`); `cleanup-v13.sh --plan` prints the order. The keep rule (8192 + archsize + 300) is the session's decision, using `archsize-v13.sh`'s output. |
| 4.8 archsize, cleanup (lock, live, literal paths) | `archsize-v13.sh`, `cleanup-v13.sh` |'''),
(r'''| 5.4 commit-candidate (N-15) | `commit-candidate-v13.sh` |''',
 r'''| 5.4 commit-candidate (N-15), 5.8 the merge (none made) | `commit-candidate-v13.sh` (refuses a multi-parent object) |'''),
(r'''| 6.2 V13CHECK, the hc() fix | `lib-v13.sh` `v13c`, `hc` (HASHCHECK-REFUSED, rc 2) |
| 6.3 cont list, HASHCHECK, append-only | `lib-v13.sh` `hc`, `cont_record`, `cont_check` |''',
 r'''| 6.2 V13CHECK, the hc() fix | `lib-v13.sh` `v13c` (one FAIL form), `v13run`, `hc` (HASHCHECK-REFUSED, rc 2, for a v13-list path by any spelling or a relative path); `config-v13.sh` refuses a copy |
| 6.3 cont list, HASHCHECK, append-only, listed once, listed before | `lib-v13.sh` `hc`, `cont_record`, `cont_check`, `listed_by` |'''),
(r'''| 7 self-test items 1-15 | `selftest-v13.sh` sections "== 1." to "== 15." (item 6 also has `6l`/`6m` for `mk-admit`) |
| 8 N-1 … N-15 | N-2 `config-v13.sh` / `run-v13.sh`; N-3 4.7 codes; N-4 `run_b`; N-6 `CONSUMPTION_MIB`; N-7 label `d`; N-8 e runner failure vs list STOP, warnings recorded only; N-9 terser; N-11/N-12 step c block; N-13 `check-ref-v13.py retake`; N-14 no 73b code; N-15 `commit-candidate-v13.sh` |''',
 r'''| 7 self-test items 1-16 | `selftest-v13.sh` sections "== 1." to "== 16." (item 6 also has `6l`/`6m` for `mk-admit`; 16 runs run-step to its end with a fake dotnet) |
| 8 N-1 … N-21 | N-2 `config-v13.sh` / `run-v13.sh`; N-3 4.7 codes; N-4 `run_b`; N-6 `CONSUMPTION_MIB`; N-7 label `d`; N-8 e runner failure vs list STOP, warnings recorded only; N-9 terser; N-11/N-12 step c block; N-13 `check-ref-v13.py retake`; N-14 no 73b code; N-15 `commit-candidate-v13.sh`; N-16 `run_b` `classify` per entry; N-17 `cleanup-v13.sh --plan`; N-18 `BUILD-35C`; N-19 `commit-id.txt`; N-20 no merge; N-21 e messages INFO |'''),
(r'''- **Exit codes.** These are added to spec 1.5:
  - 2: usage, or a refused input.
  - 3: the archive was refused because the tree folder exists or the archive command failed. The floors give 88, per
    1.2 and 4.7. The VM meaning of 3 in spec 1.5 is the floor; 4.7 moves the floor to 88.
  - 6: a run failure after its one 35c rerun, which is a stop to the owner.
  - 20: `check-step-v13.py`'s "outputs incomplete", which `run-step-v13.sh` turns into the 35c path.''',
 r'''- **Exit codes** (now in spec 1.5):
  - 2: usage, or a refused input.
  - 3: a folder that must not exist exists (`$BUILD/<label>`, `$SUITE`, `<out>-35c`), or the archive command failed.
    The floors give 88, per 1.2 and 4.7.
  - 4: `check-step-v13.py` could not compare (a usage or unreadable-folder error after a full run).
  - 6: a run failure after its one 35c rerun, a 35c rerun that did not answer every stopped test, or a build that
    passed only at its 35c second build: a stop to the owner.
  - 20: `check-step-v13.py`'s "outputs incomplete", which `run-step-v13.sh` turns into the 35c path.'''),
(r'''- **R-1.** At the e steps, a failure-message move with an unchanged status is a STOP by default (`E_MESSAGE_RULE=stop`,
  the strict reading of 2.1). 2.7 speaks of "status change".
- **R-2.** Step a admits K moves by class, and M at any entry. Its source column says the class is read at step b, where
  every row of `classify_c.py`'s `unclassified.tsv` is a STOP unless admitted by row (the 12-05/12-08 J rows). v12's
  split between steps a and b is lost.
- **R-3.** 12-04b's EE0162 rows are admitted at P with the row's type and message as a glob, `refused|<type>|*<message>*`.
- **R-4.** `PREV_RULE` also governs `classify_c.py`'s previous-commit run (its unclassified lines).
- **R-5.** `check-ref-v13.py` compares the 89 listed probes with `probes/answers.tsv`'s `broiler_js` column, as spec 3
  says. That column was recorded at 6fda6ca4, so a mismatch at 783e5759 may be expected.
- **R-6.** `classify_c.py --codes` takes one file. The codes aid writes K and P, which are equal except for module
  variants. `CODES_ENTRY=P` is used.''',
 r'''- **R-1 (resolved by the fixer).** Step e compares the status only; a failure-message move is an INFO line (spec 2.7,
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
  read from its own run (spec 2.4, N-16). `CODES_ENTRY` is gone.'''),
(r'''- **R-10.** At the reference, step c takes no 35c rerun, because reference mode compares nothing. A failing timing test
  at RB-4 is recorded as rows.''',
 r'''- **R-10 (resolved).** At the reference, a step-b or step-c test that does not pass is a REFSTOP: one 35c rerun into
  `$REF/<step>-35c`, then RB-4 stops to the owner (spec 3; conditional NEXT_Q in `../OWNER-QUESTIONS-v13.md`).'''),
(r'''- **R-17.** Step b's classes are filtered with `FullyQualifiedName~<class>.` per project. The trailing dot stops prefix
  collisions.''',
 r'''- **R-17.** Step b's classes are filtered with `FullyQualifiedName~<class>.` per project. The trailing dot stops prefix
  collisions.
- **R-18.** `B1PROBE_RULE=strict` until Q-155-50 is answered: every B-1 probe move is a STOP (the strictest form).
- **R-19.** Development snippets must be in a cont list recorded before RB-4's first HELD (89a's words) until Q-155-51 is
  answered; a set written later cannot run.
- **R-20.** The watchdog reads `/proc` directly (never the self-test's fake) to find the run's descendants, and signals
  only process groups led by a process of the run's own tree.'''),
]
