import sys
p = sys.argv[1]
t = open(p, encoding="utf-8").read()
def rep(old, new):
    global t
    assert t.count(old) == 1, old[:90]
    t = t.replace(old, new)

rep('''(`../work/list-0e8f4607.txt`). Before RB-4's retake the session lists the dated text and `B1REF_LIST` in the cont list.
''', '''(`../work/list-0e8f4607.txt`). Before RB-4's retake the session lists the dated text and `B1REF_LIST` in the cont list.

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
cont list (with the new self-test's transcript), after `bash lib-v13.sh v13c` of `check-ref-v13.py` and a `facts`-form
check of the recorded file is not possible before `$REF/d` exists: its form is checked by self-test 24n.
''')
rep('''   `../work/list-62c97c31.txt`. Rebuilt again by v13 fix 5; `0e8f4607` is superseded and kept as
   `../work/list-0e8f4607.txt`.)''', '''   `../work/list-62c97c31.txt`. Rebuilt again by v13 fix 5; `0e8f4607` is superseded and kept as
   `../work/list-0e8f4607.txt`. Rebuilt again by v13 fix 6; `b35620e6` is superseded and kept as
   `../work/list-b35620e6.txt`.)''')
rep('''- **Step d under `SNIPPETS_RULE=dev-and-d`** (94a)''', '''- **Answer 105a beyond step d (v13 fix 6)**: `B1REF_RECORDED` and the corrected dated text listed in the cont list
  before RB-4's retake; `check-ref-v13.py facts` given `--ref "$REF" --b1ref-recorded "$B1REF_RECORDED" --b1ref-probes
  "$B1REF_PROBES"` (and `retake` `--ref "$REF" --verify "$REF-verify"`), after `hc "$B1REF_RECORDED"`; a `REF105A-DIFF`
  stops RB-4 to the session. At every development check from commit 1, `devcheck-v13.py` given `--b1ref-list
  "$B1REF_LIST" --b1ref-order "$B1REF_COMMIT_ORDER" --b1ref-probes "$B1REF_PROBES" --commit-id <id> --ref "$REF/d"`
  (without them every B-1 probe must MATCH, and 105a's two are NOT CLEAN).
- **Step d under `SNIPPETS_RULE=dev-and-d`** (94a)''')
rep('''| `check-ref-v13.py` | RB-4's checks against merged facts (`facts`), and the verifier's retake comparison (`retake`). |
''', '''| `check-ref-v13.py` | RB-4's checks against merged facts (`facts`; with answer 105a's REF105A check of the retaken reference's two answers against `B1REF_RECORDED`, v13 fix 6), and the verifier's retake comparison (`retake`); both read only the real `$S/ref`/`$S/ref-verify` or a self-test folder. |
''')
rep('''| `devcheck-v13.py`, `devcmp-v13.py` | Development checks (5.1, 5.2). |''',
    '''| `devcheck-v13.py`, `devcmp-v13.py` | Development checks (5.1, 5.2); devcheck reads answer 105a's list as check-step does at step d (`--b1ref-list ... --commit-id --ref "$REF/d"`; v13 fix 6). |''')
rep('''| 3 checks against merged facts | `check-ref-v13.py facts` (the 89 probes are INFO only) |''',
    '''| 3 checks against merged facts | `check-ref-v13.py facts` (the 89 probes are INFO only; answer 105a's two probes against `B1REF_RECORDED`, `REF105A-DIFF` rc 10, `read_recorded`; `ref_path_ok`: v13 fix 6) |''')
rep('''| 5.1 development check | `run-step-v13.sh` step `dev` (`run_dev`); `devcheck-v13.py` |''',
    '''| 5.1 development check | `run-step-v13.sh` step `dev` (`run_dev`); `devcheck-v13.py` (answer 105a: `read_b1ref_list`, `b1ref_row` as check-step's, `ref_d_ok`, `ref_rows`; v13 fix 6) |''')
rep('''| 7 self-test items 1-23 | `selftest-v13.sh` sections "== 1." to "== 23." (23:''',
    '''| 7 self-test items 1-24 | `selftest-v13.sh` sections "== 1." to "== 24." (24: devcheck's reading of 105a's list, check-ref's REF105A check and path refusals, the real recorded file and corrected dated text, v13 fix 6; 23:''')
rep('''N-33 `B1REF_LIST`, `check-step-v13.py` `--b1ref-list`/`b1ref-check`, prestart's and run-step's B1REF blocks |''',
    '''N-33 `B1REF_LIST`, `check-step-v13.py` `--b1ref-list`/`b1ref-check`, prestart's and run-step's B1REF blocks; N-34 `devcheck-v13.py --b1ref-list`, `check-ref-v13.py facts --b1ref-recorded`, `B1REF_RECORDED` |''')
rep('''  are read against the reference folder each step is compared on (the retaken `$REF/d`), not against the first taking's
  answers that the dated text records; a retaken reference answering either probe otherwise is the session's to bring to
  the owner before commit 1 (the scripts would compare with the new answer).''', '''  are read against the reference folder each step is compared on (the retaken `$REF/d`), not against the first taking's
  answers that the dated text records; a retaken reference answering either probe otherwise is the session's to bring to
  the owner before commit 1 (the scripts would compare with the new answer; since v13 fix 6 `check-ref-v13.py facts`
  writes `REF105A-DIFF` and rc 10 for it, R-32).''')
t = t.rstrip("\n") + '''
- **R-32 (v13 fix 6).** devcheck's 105a reading compares the dev answer, escaped but not path-normalised, with the
  reference's normalised `rows.tsv` answer: an answer holding a build or tree path would read as a move (NOT CLEAN, the
  safe side); 105a's two answers hold none. devcheck copies check-step's two list functions rather than importing
  check-step (whose V13CHECK a by-hand devcheck call would not cover); self-test 24i2 holds them equal. The REF105A check
  sits in `check-ref-v13.py facts`, which RB-4 runs after the last `ref-*` step and before any `refv-*`: a difference
  stops RB-4 there, before the retake set, and every commit (prestart, run-step) still reads the retaken `$REF/d`. The
  recorded file is a separate small file at a new path rather than a `recorded` column in `B1REF_LIST`, so the listed
  list (adc48e87), check-step's reader and fix 5's self-test stand unchanged. `--ref`/`--verify` are held to the real
  `$S/ref`/`$S/ref-verify` (or the self-test's root), so the first taking's kept trees cannot be passed by mistake.
'''
open(p, "w", encoding="utf-8").write(t)
