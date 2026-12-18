import sys
p = sys.argv[1]
s = open(p).read()


def rep(old, new, cnt=1):
    global s
    assert s.count(old) == cnt, (s.count(old), old[:100])
    s = s.replace(old, new)


rep('''same way, confined to `../selftest/recon-harness/` with `TMPDIR` under it and run-time fake-shaped trailers (337
passed, 0 failed), kept after the run under `../work/recon-harness/`. The self-test proper is RB-3's.
Under answer 87a it runs only after the owner's answers (`../OWNER-QUESTIONS-v13.md`) and this file set's review.''',
    '''same way, confined to `../selftest/recon-harness/` with `TMPDIR` under it and run-time fake-shaped trailers (337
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
updater's check, not RB-3's pass.''')
rep('''4. **Owner answers into constants.** Set `PREV_RULE` (Q-155-55), `B1PROBE_RULE` (Q-155-56),
   `SNIPPETS_RULE` (Q-155-51, 89a's snippets: `dev-and-d`, the strict default, or `dev-only`) and `WORK_BASE_RULE`
   (Q-155-54, the branch's base: `pending`, the strict default, `main-18345e2b` or `ref-783e5759`) in `config-v13.sh`
   from the answers. The questions are `../../questions-48/QUESTIONS.md` (Q-155-48 to Q-155-56); Q-155-50's first
   option, Q-155-52's second and Q-155-54's first also need v13 changes, reviewed and self-tested before their use. `MERGE_RULE` has one value, `refuse`; an
   answer that needs a merge object needs a reviewed merge script first (spec 5.8).''',
    '''4. **Owner answers into constants: done (RB-1b).** `config-v13.sh` reads 91a-99a: `WORK_BASE_RULE=ref-783e5759` and
   `MERGE_RULE=after-commit-2` (97a), `PREV_RULE=admitted-and-predicted` (98a), `B1PROBE_RULE=manifest` (99a),
   `SNIPPETS_RULE=dev-and-d` (94a), `STEPC_ADMIT_COMMIT=1` with `STEPC_ADMIT_KEY` (93a); 91a is the lock's comment.
   92a, 95a and 96a need no constant (spec 9).
4a. **93a's dated one-row list** (spec 2.5 item 6), written with 93a's dated text at `STEPC_ADMIT_LIST`
   (`$S/b1/notes/dated/stepc-admit-2026-12-11.tsv`): the header `commit<TAB>step<TAB>key<TAB>reference answer<TAB>answer<TAB>message<TAB>source`
   and one row `1<TAB>c<TAB><STEPC_ADMIT_KEY><TAB>exact:['Passed']<TAB>exact:['Failed']<TAB>glob:*SyntaxError*<TAB><the dated text; 93a>`;
   checked with `python3 -I check-step-v13.py stepc-admit-check --stepc-admit <list> --stepc-admit-key '<key>'
   --stepc-admit-commit 1`, then listed in the cont list in a batch recorded **before RB-4's first HELD**.''')
rep('''- **Step d under `SNIPPETS_RULE=dev-and-d`** needs `B1_SNIPPETS` (a snippet folder with its `MANIFEST.sha256`, listed
  before RB-4's first HELD), at the reference too.''',
    '''- **Step d under `SNIPPETS_RULE=dev-and-d`** (94a) needs `B1_SNIPPETS` (a snippet folder with its `MANIFEST.sha256`,
  listed before RB-4's first HELD), at the reference too.
- **Allow files (98a)**: `check-step-v13.py allow-check --allow <file>` passing before the file is listed; the file
  listed before the commit's first gated step, given as `A3_ALLOW` at every step of the commit.
- **The merge after commit 2 (97a)**: `bash lib-v13.sh v13c <abs>/merge-v13.sh`, then `merge-v13.sh <commit-2 folder>
  <message-merge.txt>` (first with `--plan`), between runs, with `$S/b1/merge/backup-message.txt` written; afterwards
  `$S/b1/merge/merge-id.txt` listed in the cont list before the next gated step. No launch for the merge.''')
rep('''| `lib-v13.sh` | `v13c`, `hc`, `dep`, `cont_record`, `cont_check`, `live`, `confine`, `machine_record`, `archsize_line`, `stepc_decide`. Each can also be run directly (`bash lib-v13.sh v13c <path>` and so on). |''',
    '''| `lib-v13.sh` | `v13c`, `hc`, `dep`, `cont_record`, `cont_check`, `live`, `confine`, `machine_record`, `archsize_line`, `stepc_decide`, `freeze_at` (the frozen blobs with 97a's 12-08 rule), `docs_hops` (docs-only commits between a step and its previous commit). Each can also be run directly (`bash lib-v13.sh v13c <path>` and so on). |''')
rep('''| `check-step-v13.py` | Row extraction and comparison (2.1-2.7), reference mode (3), `stepc-class`, `timing`. |''',
    '''| `check-step-v13.py` | Row extraction and comparison (2.1-2.7), reference mode (3), `stepc-class`, `timing`, `stepc-admit-check` (93a's list), `allow-check` (98a's allow file). |''')
rep('''| `commit-candidate-v13.sh` | Fast-forward to the gated object, label map, bundle, backup (5.4). |''',
    '''| `commit-candidate-v13.sh` | Fast-forward to the gated object, label map, bundle, backup (5.4). |
| `merge-v13.sh` | 97a's merge of main after commit 2 (5.8): index-free union tree, docs-only checks, path guard over main's paths, msgcheck, no gated step, fast-forward, bundle, backup after. |''')
rep('''| 1.2.5 freeze re-read (91) | `run-step-v13.sh` `freeze_check` (also in `commit-candidate-v13.sh`) |''',
    '''| 1.2.5 freeze re-read (91), the 12-08 file before the merge (97a) | `lib-v13.sh` `freeze_at`, read by `run-step-v13.sh`, `commit-candidate-v13.sh` and `merge-v13.sh` |''')
rep('''| 1.2 items 7-9 commit id, previous folders (`WORK_BASE_RULE`), folders that must not exist | `run-step-v13.sh` head (`commit-id.txt`, `verify_folder`, `step_prev_dir` with the label map; `A3_PREV=ref` refused while `WORK_BASE` is unset); `launch-v13.sh`, `prestart-v13.sh`, `wrap-v13.sh` |''',
    '''| 1.2 items 7-9 commit id, previous folders (`WORK_BASE_RULE`, docs-only commits), folders that must not exist | `run-step-v13.sh` head (`commit-id.txt`, the previous folder's `commit-id.txt` and `lib-v13.sh` `docs_hops`, `verify_folder`, `step_prev_dir` with the label map; `A3_PREV=ref` needs the parent `WORK_BASE`); `launch-v13.sh`, `prestart-v13.sh`, `wrap-v13.sh` |''')
rep('''| 2.1 previous commit, `PREV_RULE` (Q-155-55) | `config-v13.sh` `PREV_RULE=strict`; `check-step-v13.py` `prev_judge`, with the four rule values |''',
    '''| 2.1 previous commit, `PREV_RULE` (98a) | `config-v13.sh` `PREV_RULE=admitted-and-predicted`; `check-step-v13.py` `prev_judge` (its two STOP reasons), with the four rule values |''')
rep('''| 2.2 allow file, label map, commit id | `check-step-v13.py` `load_allow`;''',
    '''| 2.2 allow file (its form, 98a), label map, commit id | `check-step-v13.py` `load_allow`, `allow-check`;''')
rep('''| 2.5 step c and the timing rule items 1-5 |''', '''| 2.5 item 6, 93a's step-c admission | `config-v13.sh` `STEPC_ADMIT_LIST`, `STEPC_ADMIT_COMMIT`, `STEPC_ADMIT_KEY`; `run-step-v13.sh` (the list required at commit 1, HASHCHECK, `listed_by` before RB-4's first HELD, `STEPC_ARGS`); `check-step-v13.py` `read_stepc_list`, `stepc_reading`, `stepc-admit-check`; trx rows keep the failure message beside the outcome |
| 2.5 step c and the timing rule items 1-5 |''')
rep('''| 2.6 step d (vectors, bundle probes, B-1 probes, snippets), prestart condition (91), dynamic functions | `run-step-v13.sh` `run_d`, `run_b1_probes`, `b1_probes_check`, `snippets_check`, `run_snippets`, `before_rb4`; `check-step-v13.py --b1probe-rule`, `--snippets-rule` (`d|snippet` rows) |''',
    '''| 2.6 step d (vectors, bundle probes, B-1 probes under 99a, snippets under 94a), prestart condition (91), dynamic functions (95a) | `run-step-v13.sh` `run_d`, `run_b1_probes`, `b1_probes_check`, `snippets_check`, `run_snippets`, `before_rb4`; `check-step-v13.py --b1probe-rule manifest` (DIFF a STOP, no reading a STOP, a matching move INFO), `--snippets-rule` (`d|snippet` rows) |''')
rep('''| 4.2 lock, gate (STALL, SCAN-ERROR), stop-servers, commands.log, runs.tsv | `run-v13.sh`; `procs-v13.py gate`, `measure` |''',
    '''| 4.2 lock, gate (STALL, SCAN-ERROR), stop-servers, commands.log, runs.tsv; the machine's only gated lock (91a) | `run-v13.sh`; `procs-v13.py gate`, `measure`; `config-v13.sh` (91a's comment) |''')
rep('''| 5.4 commit-candidate (N-15), 5.8 base and merge (`WORK_BASE_RULE`, `MERGE_RULE=refuse`) | `commit-candidate-v13.sh` (refuses a multi-parent object); `run-step-v13.sh` (the base) |''',
    '''| 5.4 commit-candidate (N-15) | `commit-candidate-v13.sh` (refuses a multi-parent object; `freeze_at` with the commit's id) |
| 5.8 base and merge (97a: `WORK_BASE_RULE=ref-783e5759`, `MERGE_RULE=after-commit-2`) | `merge-v13.sh`; `run-step-v13.sh` (the base, `docs_hops`); `lib-v13.sh` `freeze_at` |''')
rep('''| 7 self-test items 1-18 | `selftest-v13.sh` sections "== 1." to "== 18." (item 6 also has `6l`/`6m` for `mk-admit` and `6s` for step d's snippet rows; 16 and 18 run run-step to its end with a fake dotnet; 17 the confinement); an EXIT/INT/TERM trap removes section 14's trailer copies and section 17's probe path on any exit |''',
    '''| 7 self-test items 1-19 | `selftest-v13.sh` sections "== 1." to "== 19." (item 6 also has `6l`/`6m` for `mk-admit`, `6s` for step d's snippet rows, `6f2` for 98a's allow file, `6l3`/`6l4` for 99a and `6t` for 93a; 16 and 18 run run-step to its end with a fake dotnet, 16p-16r 93a's list; 17 the confinement; 19 the merge, the 12-08 rule and docs-only commits); an EXIT/INT/TERM trap removes section 14's trailer copies and section 17's probe path on any exit |''')
rep('''N-20 `WORK_BASE_RULE`/`MERGE_RULE`; N-21 e messages INFO; N-22 `confine` |''',
    '''N-20 `WORK_BASE_RULE`/`MERGE_RULE`, `merge-v13.sh`; N-21 e messages INFO; N-22 `confine`; N-23 `docs_hops`; N-24 the step-c list's form; N-25 `freeze_at`'s id rule; N-26 a B-1 probe with no reading |''')
rep('''- **R-18.** `B1PROBE_RULE=strict` until the B-1 probe question (Q-155-56) is answered: every B-1 probe move is a STOP.''',
    '''- **R-18 (answered, 99a).** `B1PROBE_RULE=manifest`: a B-1 probe DIFF, or a probe row with no MATCH/DIFF reading, is a
  STOP; a move that matches its manifest is an INFO line.''')
rep('''- **R-19 (revised).** Snippet sets (`B1_DEV_SNIPPETS`, and `B1_SNIPPETS` at step d under `SNIPPETS_RULE=dev-and-d`) must
  be in a cont list recorded before RB-4's first HELD (89a's words) until the snippets question (Q-155-51) is answered.''',
    '''- **R-19 (answered, 94a).** Snippet sets (`B1_DEV_SNIPPETS`, and `B1_SNIPPETS` at step d under `SNIPPETS_RULE=dev-and-d`) must
  be in a cont list recorded before RB-4's first HELD (89a's words; 94a: "hashed before RB-4").''')
s = s.rstrip("\n") + '''
- **R-23 (RB-1b).** The merge's tree is commit 2's root with main's `docs` entry; the procedure refuses a commit 2 that
  changed `docs/` (the redo's commits 1 to 2 change none) instead of merging two `docs/` trees. The greps are not run on
  the merge (main's text is merged text, not the redo's added lines).
- **R-24 (RB-1b).** 93a's list is read by `check-step-v13.py` and `run-step-v13.sh`, not translated by `mk-admit-v13.py`
  (which reads merged files only); its row adds a commit and a message column to design 9.1's five.
- **R-25 (RB-1b).** "Before the merge" for the 12-08 file is ancestry plus the commit id (`MERGE_BEFORE_IDS`); run-step
  reads the id for the freeze from the folder's `commit-id.txt` before verifying it, and refuses (rc 2) right after if
  the verified id differs; nothing is built in between.
- **R-26 (RB-1b).** `docs_hops` lets a step's commit reach its `A3_PREV` commit through at most three docs-only first-parent
  commits, a merge only the recorded one; whether R1 itself takes gated steps is not v13's (RB-2's design, RB-5's brief).
'''
open(p, "w").write(s)
print("edited")
