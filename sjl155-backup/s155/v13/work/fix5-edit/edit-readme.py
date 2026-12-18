# edit-readme.py: v13 fix 5's edits to scripts/README.md (answer 105a). Each old text must occur exactly once.
import sys
p = sys.argv[1]
s = open(p, encoding="utf-8").read()
def rep(old, new):
    global s
    n = s.count(old)
    if n != 1:
        sys.exit("edit-readme: %d occurrences of %r" % (n, old[:80]))
    s = s.replace(old, new)

rep("""`62c97c31` is superseded (`../work/list-62c97c31.txt`).

Nothing here is hashed into a list. The session does that.
""", """`62c97c31` is superseded (`../work/list-62c97c31.txt`).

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

Nothing here is hashed into a list. The session does that.
""")
rep("""`../work/list-24ef011f.txt`. Rebuilt again by v13 fix 4; `62c97c31` is superseded and kept as
   `../work/list-62c97c31.txt`.)""", """`../work/list-24ef011f.txt`. Rebuilt again by v13 fix 4; `62c97c31` is superseded and kept as
   `../work/list-62c97c31.txt`. Rebuilt again by v13 fix 5; `0e8f4607` is superseded and kept as
   `../work/list-0e8f4607.txt`.)""")
rep("""- **Step d under `SNIPPETS_RULE=dev-and-d`** (94a)""", """- **Answer 105a's list** (`B1REF_LIST`, with its dated text): listed in the cont list before RB-4's retake, and in
  any case before the first launch of a commit (prestart refuses a commit's launch, and run-step a commit's step d,
  without it); `bash lib-v13.sh v13c <abs>/check-step-v13.py`, then `python3 -I check-step-v13.py b1ref-check --b1ref-list
  <list> --b1ref-order "$B1REF_COMMIT_ORDER" --b1ref-probes "$B1REF_PROBES"` before it is listed.
- **Step d under `SNIPPETS_RULE=dev-and-d`** (94a)""")
rep("""| `check-step-v13.py` | Row extraction and comparison (2.1-2.7), reference mode (3; at step d the B-1 probes recorded, `REFDIFF`), `stepc-class`, `timing`, `stepc-admit-check` (93a's list), `allow-check` (98a's allow file), `warnings` (92a's warning stop, 1.2 item 4). |""",
"""| `check-step-v13.py` | Row extraction and comparison (2.1-2.7), reference mode (3; at step d the B-1 probes recorded, `REFDIFF`), `stepc-class`, `timing`, `stepc-admit-check` (93a's list), `allow-check` (98a's allow file), `warnings` (92a's warning stop, 1.2 item 4), `b1ref-check` and `--b1ref-list` (105a's list and its per-probe reading at a commit's step d; v13 fix 5). |""")
rep("""| 2.6 step d (vectors, bundle probes, B-1 probes under 99a, snippets under 94a), prestart condition (91), dynamic functions (95a) | `run-step-v13.sh` `run_d`,""",
"""| 2.6 item 3, answer 105a (two probes read against the reference in the dated list's ranges; v13 fix 5) | `config-v13.sh` `B1REF_LIST`, `B1REF_PROBES`, `B1REF_COMMIT_ORDER`; `run-step-v13.sh` the "answer 105a's companion list" block (`B1REF_ARGS`) and `check`; `check-step-v13.py` `read_b1ref_list`, `b1ref_row`, the step-d block of `cmd_check`, `b1ref-check`; `prestart-v13.sh` the B1REF block |
| 2.6 step d (vectors, bundle probes, B-1 probes under 99a, snippets under 94a), prestart condition (91), dynamic functions (95a) | `run-step-v13.sh` `run_d`,""")
rep("""| 4.4 prestart, live() (ix), RB-4's inputs (label `ref-*`) | `prestart-v13.sh` (`manifest_ok`, `snippets_named`, `stepc-admit-check`);""",
"""| 4.4 prestart, live() (ix), RB-4's inputs (label `ref-*`), 105a's list at a commit's launch (v13 fix 5) | `prestart-v13.sh` (`manifest_ok`, `snippets_named`, `stepc-admit-check`, `b1ref-check`);""")
rep("""| 7 self-test items 1-22 | `selftest-v13.sh` sections "== 1." to "== 22." (22: RB-4's ref-b and ref-c defects from their real inputs, v13 fix 4;""",
"""| 7 self-test items 1-23 | `selftest-v13.sh` sections "== 1." to "== 23." (23: answer 105a's per-probe reading, its list's form, prestart's and run-step's refusals, v13 fix 5; 22: RB-4's ref-b and ref-c defects from their real inputs, v13 fix 4;""")
rep("""N-31 `check-step-v13.py` `trx_rows`/`all_passed`; N-32 `run-step-v13.sh` `AIDROOT` |""",
"""N-31 `check-step-v13.py` `trx_rows`/`all_passed`; N-32 `run-step-v13.sh` `AIDROOT`; N-33 `B1REF_LIST`, `check-step-v13.py` `--b1ref-list`/`b1ref-check`, prestart's and run-step's B1REF blocks |""")
rep("""  a reference launch under another label would neither be checked there nor count as RB-4's first HELD.
""", """  a reference launch under another label would neither be checked there nor count as RB-4's first HELD.
- **R-31 (v13 fix 5).** "A commit's launch" is a launch whose commit is not `REF_BASE` (a development check of a
  candidate included, which is stricter than 105a's "before commit 1"); "written before commit 1" is proved at step d as
  "in a cont list recorded by the first `start` line in `launch-events.log` whose commit is not `REF_BASE`". The probes
  are read against the reference folder each step is compared on (the retaken `$REF/d`), not against the first taking's
  answers that the dated text records; a retaken reference answering either probe otherwise is the session's to bring to
  the owner before commit 1 (the scripts would compare with the new answer). A commit id outside `B1REF_COMMIT_ORDER`
  (a commit after 3g, or an id not planned) stops step d (2) until the order is extended in a new list.
""")
open(p, "w", encoding="utf-8").write(s)
print("edit-readme: done")
