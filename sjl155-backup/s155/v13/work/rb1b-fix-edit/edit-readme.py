import sys
p = sys.argv[1]; s = open(p).read()
def rep(old, new):
    global s
    assert s.count(old) == 1, (s.count(old), old[:80]); s = s.replace(old, new)
rep('''updater's check, not RB-3's pass.

Nothing here is hashed into a list.''', '''updater's check, not RB-3's pass.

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

Nothing here is hashed into a list.''')
rep('''   `SNIPPETS_RULE=dev-and-d` (94a), `STEPC_ADMIT_COMMIT=1` with `STEPC_ADMIT_KEY` (93a); 91a is the lock's comment.
   92a, 95a and 96a need no constant (spec 9).''', '''   `SNIPPETS_RULE=dev-and-d` (94a), `STEPC_ADMIT_COMMIT=1` with `STEPC_ADMIT_KEY` and `STEPC_ADMIT_MSG` (93a); 91a is
   the lock's comment; 92a: `NOT_MADE_IDS="1b 1c"`, `MERGE_BEFORE_IDS="1 1a 2"` and the warning stop (no constant: it
   applies at every step outside the reference). 95a and 96a need no constant (spec 9).''')
rep('''   and one row `1<TAB>c<TAB><STEPC_ADMIT_KEY><TAB>exact:['Passed']<TAB>exact:['Failed']<TAB>glob:*SyntaxError*<TAB><the dated text; 93a>`;
   checked with `python3 -I check-step-v13.py stepc-admit-check --stepc-admit <list> --stepc-admit-key '<key>'
   --stepc-admit-commit 1`, then listed in the cont list in a batch recorded **before RB-4's first HELD**.''',
'''   and one row `1<TAB>c<TAB><STEPC_ADMIT_KEY><TAB>exact:['Passed']<TAB>exact:['Failed']<TAB><STEPC_ADMIT_MSG><TAB><the dated text; 93a>`,
   where `STEPC_ADMIT_MSG` is `glob:*'super' keyword unexpected here*`; checked with `python3 -I check-step-v13.py
   stepc-admit-check --stepc-admit <list> --stepc-admit-key '<key>' --stepc-admit-commit 1 --stepc-admit-msg
   "glob:*'super' keyword unexpected here*"`, then listed in the cont list in a batch recorded **before RB-4's first
   HELD** (prestart refuses every `ref-*` launch until it, `B1_PROBES` and `B1_SNIPPETS` are listed and of their form).''')
rep('''`freeze_at` (the frozen blobs with 97a's 12-08 rule), `docs_hops` (docs-only commits between a step and its previous commit).''',
'''`freeze_at` (the frozen blobs with 97a's 12-08 rule), `docs_hops` (docs-only commits between a step and its previous commit: 3a and 3b only, no step input touched; rc 2 for a merge id off its listed sum).''')
rep('''| `check-step-v13.py` | Row extraction and comparison (2.1-2.7), reference mode (3), `stepc-class`, `timing`, `stepc-admit-check` (93a's list), `allow-check` (98a's allow file). |''',
'''| `check-step-v13.py` | Row extraction and comparison (2.1-2.7), reference mode (3; at step d the B-1 probes recorded, `REFDIFF`), `stepc-class`, `timing`, `stepc-admit-check` (93a's list), `allow-check` (98a's allow file), `warnings` (92a's warning stop, 1.2 item 4). |''')
rep('''| 1.2.4 build, its environment, 35c second build, exit 5, `build-warnings.txt` | `run-step-v13.sh` `build_once` and the following block |''',
'''| 1.2.4 build, its environment, 35c second build, exit 5, `build-warnings.txt`, reading (o)'s warning stop (92a) | `run-step-v13.sh` `build_once` and the following block; the "reading (o)'s warning stop" block after the check; `check-step-v13.py warnings` |''')
rep('''| 1.2 items 7-9 commit id, previous folders (`WORK_BASE_RULE`, docs-only commits), folders that must not exist | `run-step-v13.sh` head (`commit-id.txt`, the previous folder's''',
'''| 1.2 items 7-9 commit id (`NOT_MADE_IDS`), previous folders (`WORK_BASE_RULE`, docs-only commits: `DOCS_HOP_IDS`, `STEP_INPUT_PATHS`), folders that must not exist | `run-step-v13.sh` head (`commit-id.txt`, the previous folder's''')
rep('''| 2.5 item 6, 93a's step-c admission | `config-v13.sh` `STEPC_ADMIT_LIST`, `STEPC_ADMIT_COMMIT`, `STEPC_ADMIT_KEY`;''',
'''| 2.5 item 6, 93a's step-c admission | `config-v13.sh` `STEPC_ADMIT_LIST`, `STEPC_ADMIT_COMMIT`, `STEPC_ADMIT_KEY`, `STEPC_ADMIT_MSG`;''')
rep('''`check-step-v13.py --b1probe-rule manifest` (DIFF a STOP, no reading a STOP, a matching move INFO), `--snippets-rule` (`d|snippet` rows) |''',
'''`check-step-v13.py --b1probe-rule manifest` (DIFF a STOP, no reading a STOP, a matching move INFO; at the reference `REFDIFF` and `FLAG`, recorded), `--snippets-rule` (`d|snippet` rows); `prestart-v13.sh` (RB-4's inputs at every `ref-*` launch, before the lock) |''')
rep('''| 4.4 prestart, live() (ix) | `prestart-v13.sh`; `lib-v13.sh` `live` → `procs-v13.py live` |''',
'''| 4.4 prestart, live() (ix), RB-4's inputs (label `ref-*`) | `prestart-v13.sh` (`manifest_ok`, `snippets_named`, `stepc-admit-check`); `lib-v13.sh` `live` → `procs-v13.py live` |''')
rep('''`6l3`/`6l4` for 99a and `6t` for 93a; 16 and 18 run run-step to its end with a fake dotnet, 16p-16r 93a's list;''',
'''`6l3`/`6l4` for 99a, `6t` for 93a, `6u` for the B-1 probes at the reference, `6v` for 92a's warning stop; 16 and 18 run run-step to its end with a fake dotnet, 16p-16r 93a's list, 16s prestart's RB-4 inputs, 16t/16u a set listed too late, 16v the warning stop end to end, 16x a commit id not made;''')
rep('''N-8 e runner failure vs list STOP, warnings recorded only;''', '''N-8 e runner failure vs list STOP, warnings a stop from commit 1 (92a, N-27);''')
rep('''N-25 `freeze_at`'s id rule; N-26 a B-1 probe with no reading |''',
'''N-25 `freeze_at`'s id rule; N-26 a B-1 probe with no reading; N-27 `check-step-v13.py warnings`; N-28 `REFDIFF` at the reference; N-29 `STEPC_ADMIT_MSG`; N-30 `prestart-v13.sh`'s `ref-*` block |''')
rep('''- **R-26 (RB-1b).** `docs_hops` lets a step's commit reach its `A3_PREV` commit through at most three docs-only first-parent
  commits, a merge only the recorded one; whether R1 itself takes gated steps is not v13's (RB-2's design, RB-5's brief).''',
'''- **R-26 (RB-1b; narrowed by RB-1b's fixer).** `docs_hops` lets a step's commit reach its `A3_PREV` commit through at most
  three docs-only first-parent commits, a merge only the recorded one, and only for a commit whose id is in
  `DOCS_HOP_IDS` (`3a 3b`, 87a's order); no hop may change a path of `STEP_INPUT_PATHS`; whether R1 itself takes gated
  steps is not v13's (RB-2's design, RB-5's brief).
- **R-27 (RB-1b's fixer).** Reading (o)'s warning stop keys a warning without its `(line,col)`; a warning whose text
  moves (for example a renamed variable in the same file) is a new warning and stops. The reference's step must have
  been built with the same project set, which `build_list` gives per step label.
- **R-28 (RB-1b's fixer).** At the reference a B-1 probe DIFF is recorded only (`REFDIFF`, `FLAG`): the session's reading
  of 99a, stated in spec 2.6 item 3 and in the conditional question RB-1b drafted; the owner may overturn it.
- **R-29 (RB-1b's fixer).** `STEPC_ADMIT_MSG` was read from code at 783e5759 (no trx of A-3's commit 1 survives): if the
  run shows another message shape, commit 1's step c stops, which is the safe side; the pattern is not widened at the run.
- **R-30 (RB-1b's fixer).** Prestart's RB-4 block keys on the label `ref-*`, the same prefix `rb4_first_held()` reads;
  a reference launch under another label would neither be checked there nor count as RB-4's first HELD.''')
open(p, "w").write(s)
print("readme edited")
