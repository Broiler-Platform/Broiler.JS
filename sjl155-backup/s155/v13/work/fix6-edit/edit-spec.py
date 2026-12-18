import sys
p = sys.argv[1]
t = open(p, encoding="utf-8").read()
def rep(old, new):
    global t
    assert t.count(old) == 1, old[:90]
    t = t.replace(old, new)

# revision note
rep('''the list `0e8f4607` is superseded (`work/list-0e8f4607.txt`). The first taking's `ref` and `ref-verify` trees are kept as
records under `$S/ref-list62c97c31-20261212` and `$S/ref-verify-list62c97c31-20261212` (session reading (xxii)); no script
reads them.*
''', '''the list `0e8f4607` is superseded (`work/list-0e8f4607.txt`). The first taking's `ref` and `ref-verify` trees are kept as
records under `$S/ref-list62c97c31-20261212` and `$S/ref-verify-list62c97c31-20261212` (session reading (xxii)); no script
reads them.*

*Fixed again on 2026-12-12 by v13 fix 6 (fix 5's review, should-fix 2, 4 and 5), between runs, before RB-4's retake;
pre-fix text `work/pre-fix-6/spec-v13.md`. (a) `devcheck-v13.py` still needed every B-1 probe to MATCH for `CLEAN`, so
commit 1's development checks would be NOT CLEAN on 105a's two probes, a certain DEVSTOP after the third (Q-155-39): it now
reads 105a's list exactly as check-step does at a commit's step d, against the retaken reference's step d (5.1). (b)
Nothing checked mechanically that the retaken reference answers 105a's two probes as the dated text records:
`check-ref-v13.py facts` now compares them with a recorded-answers file (`B1REF_RECORDED`), a difference a `REF105A-DIFF`
line and rc 10, and refuses any `--ref`/`--verify` but the real `$S/ref`/`$S/ref-verify` (the first taking's kept trees
included) or a self-test folder (3). (c) The dated text's item 4 fence was indented while its rows were not, so Markdown
rendered the rest as code: a corrected copy `b1/notes/dated/dated-2026-12-12-b1probes-reference-r2.md` (the old text kept;
the list `B1REF_LIST` does not move) (2.6 item 3). Self-test item 24 (7); N-34 (8). A new v13 list follows (6.1); the list
`b35620e6` is superseded (`work/list-b35620e6.txt`).*
''')
# 2.6 item 3: the corrected dated text
rep('''move stops; ff2-arrow-destructured is recorded as a base-engine residual (a failed design prediction of the commit 1
     and 2 designs) for later work. Departs from 99a for these two probes only." The dated text is
     `b1/notes/dated/dated-2026-12-12-b1probes-reference.md`; its companion list is `B1REF_LIST`''',
'''move stops; ff2-arrow-destructured is recorded as a base-engine residual (a failed design prediction of the commit 1
     and 2 designs) for later work. Departs from 99a for these two probes only." The dated text is
     `b1/notes/dated/dated-2026-12-12-b1probes-reference-r2.md` (v13 fix 6: a corrected copy, item 4's fence mended, of
     `dated-2026-12-12-b1probes-reference.md`, which is kept); its companion list is `B1REF_LIST`''')
rep('''`REF_BASE`: the reference's steps, their retakes and the smokes take `REF_BASE`) while the list is missing, not at
     HASHCHECK OK or not of its form (4.4) (N-33).
''', '''`REF_BASE`: the reference's steps, their retakes and the smokes take `REF_BASE`) while the list is missing, not at
     HASHCHECK OK or not of its form (4.4) (N-33). **The development checks** read the list the same way (5.1; v13 fix
     6), and **`check-ref-v13.py facts`** checks that the retaken reference answers the two probes as the dated text
     records (3; `B1REF_RECORDED`) (N-34).
''')
# 3: facts REF105A
rep('''  `783e5759` ("89 probes whose Broiler.JS answer at `6fda6ca4` differs", [MERGED ... predeclared.md L159]). Every
  `rows.tsv` it reads must be at its folder's `hashes.txt`.
''', '''  `783e5759` ("89 probes whose Broiler.JS answer at `6fda6ca4` differs", [MERGED ... predeclared.md L159]). Every
  `rows.tsv` it reads must be at its folder's `hashes.txt`. **Answer 105a's two probes** [v13 fix 6; the dated text: a
  retaken reference answering either otherwise "is brought to the session before commit 1, and this text is not read as
  admitting the new answer by itself"]: `facts --b1ref-recorded "$B1REF_RECORDED" --b1ref-probes "$B1REF_PROBES"`
  (both required) compares the retaken `$REF/d`'s `d|b1probe|<id>` answer of each probe with the recorded-answers file
  `b1/notes/dated/b1probe-ref-recorded-2026-12-12.tsv` (`#` comments, the header `probe TAB recorded-answer`, each
  probe of `B1REF_PROBES` once and no other, answers as `rows.tsv` writes them: `undefined`; `THROWS TypeError: undefined
  is not a function`, the corrected dated text's table, read from the first taking): equal an `OK ... REF105A` line; a
  difference or no answer a `REF105A-DIFF` line and rc 10, so RB-4 stops to the session, which brings it to the owner
  before commit 1; a file not of that form `REF105A-REFUSED`, rc 2. The file is listed in the cont list before RB-4's
  retake (the session's batch). `facts` and `retake` refuse (`REF-PATH-REFUSED`, rc 2, nothing written) any `--ref` but
  the real `$S/ref` and any `--verify` but the real `$S/ref-verify` (no symbolic link), unless the folder lies under
  `$V13/selftest`: the first taking's kept trees cannot be passed by mistake [v13 fix 6].
''')
# 5.1 devcheck
rep('''  probe of that folder's `expected.tsv` MATCH and none DIFF; `expected.tsv` rows may carry a fourth column naming the
  snippet that answers them (devcmp's substitution 3 needs it).''', '''  probe of that folder's `expected.tsv` MATCH and none DIFF; `expected.tsv` rows may carry a fourth column naming the
  snippet that answers them (devcmp's substitution 3 needs it).
- **Answer 105a in the development checks** [v13 fix 6; 105a reads the two probes "at every commit", and a development
  check precedes each commit's steps]: `devcheck-v13.py ... --b1ref-list "$B1REF_LIST" --b1ref-order "$B1REF_COMMIT_ORDER"
  --b1ref-probes "$B1REF_PROBES" --commit-id <the candidate's id> --ref "$REF/d"` (all five or none; with `--b1-probes
  none`, refused) reads the list with check-step's own `read_b1ref_list` and `b1ref_row` (the same source text; self-test
  24i2): its form checked and the commit id in the order (rc 2 otherwise); a probe of `probes-b1.txt` at a commit inside
  one of its `reference` rows is compared with the retaken reference's `d|b1probe|<id>` answer in `$REF/d/rows.tsv`
  (checked at its `hashes.txt`; the dev answer escaped as `rows.tsv` writes it, no path normalisation): equal, `EQUAL`,
  counted toward "b1 probes required" in place of a MATCH; a move, no reference answer, or no reading, NOT CLEAN; outside
  the `reference` rows the MATCH rule above, a DIFF line naming a `manifest` row when one covers the commit. `--ref` must be
  the real `$S/ref/d` with no symbolic link, or a folder named `d` under `$V13/selftest` (`B1REF-REF-REFUSED`, rc 2).
  Without the options every B-1 probe must MATCH, as before; the session passes them at every development check from
  commit 1 (scripts/README.md). Usage errors and a bad `expected.tsv` row are rc 2, as the docstring always said.''')
# 7 item 24
rep('''    past the list's checks when it is listed and recorded (its `env.txt` line); a reference step d not held to it.
''', '''    past the list's checks when it is listed and recorded (its `env.txt` line); a reference step d not held to it.
24. **Answer 105a in the development checks and the REF105A check** [v13 fix 6]: devcheck on dev folders whose B-1 probes
    are 105a's two and one probe no list names, against a reference step-d fixture with the first taking's answers: both at
    the reference's answers at commits 1, 1a and 2 CLEAN (the required line counting them as EQUAL), and without the list
    NOT CLEAN (the control); ff2 moved to its manifest answer, blockargs at its manifest answer at 2, the unnamed probe's
    DIFF, a listed probe unanswered or absent from the reference, each NOT CLEAN; blockargs at its manifest answer at 3a
    CLEAN and at the reference's answer at 3b NOT CLEAN with the manifest row named; a commit id outside the order, the
    options incomplete, `--b1-probes none`, a malformed list, a `--ref` not named `d`, the kept first-taking tree, a
    symbolic link, and a reference `rows.tsv` off its hashes, each refused (2) with nothing written; devcheck's
    `read_b1ref_list`, `b1ref_row` and `B1REF_HEADER` check-step's text for text. check-ref facts: the recorded answers
    equal (rc 0, two `OK ... REF105A` lines); a recorded answer differing, and a reference with no answer, `REF105A-DIFF`
    and rc 10; no `--b1ref-recorded` and six malformed recorded files refused (2), nothing written; `--ref` or `--verify` the
    kept trees, or a self-test folder through a symbolic link, `REF-PATH-REFUSED` (2). The real files: config's
    `B1REF_RECORDED` read by facts with config's `B1REF_PROBES` (rc 0 on the first-taking fixture); its answers equal the
    corrected dated text's table; the corrected text equal to the superseded one but for its note and item 4's indented
    rows, which equal `B1REF_LIST`'s rows.
''')
# N-33 / N-32 order, and N-34
i33 = t.index("| N-33 | Answer 105a's per-probe reading [v13 fix 5]")
e33 = t.index("\n", i33) + 1
l33 = t[i33:e33]
i32 = t.index("| N-32 | Where the codes aid is built [v13 fix 4]")
e32 = t.index("\n", i32) + 1
l32 = t[i32:e32]
assert e33 == i32
n34 = ("| N-34 | Answer 105a beyond step d [v13 fix 6] | the development checks read `B1REF_LIST` as step d does (devcheck "
       "`--b1ref-list ... --commit-id --ref \"$REF/d\"`, check-step's two functions copied text for text); `check-ref-v13.py facts` "
       "compares the retaken `$REF/d`'s two answers with `B1REF_RECORDED` (`REF105A-DIFF`, rc 10: to the session, then the owner, "
       "before commit 1); `facts`/`retake` refuse any `--ref`/`--verify` but the real `$S/ref`/`$S/ref-verify` or a self-test folder; "
       "the dated text corrected at a new path, the list unmoved (5.1, 3, 2.6 item 3) | devcheck requiring every probe MATCH "
       "(a certain DEVSTOP at commit 1, contradicting 105a's \"at every commit\"); a session reading in place of a script; "
       "devcheck importing check-step at run time (a second script outside its V13CHECK); comparing the retaken answers by "
       "hand only (README R-31's paper guard); a new companion list with a `recorded` column (check-step's reader and the "
       "listed list would change) |\n")
t = t[:i33] + l32 + l33 + n34 + t[e32:]
rep('''(95a), commit 1's step-c test (93a), two B-1 probes read against the reference (105a, N-33).''',
    '''(95a), commit 1's step-c test (93a), two B-1 probes read against the reference (105a, N-33, N-34).''')
rep('''`B1REF_LIST`, `B1REF_PROBES` and `B1REF_COMMIT_ORDER`.''', '''`B1REF_LIST`, `B1REF_PROBES` and `B1REF_COMMIT_ORDER`; by v13 fix 6, `B1REF_RECORDED`.''')
open(p, "w", encoding="utf-8").write(t)
