# edit-spec.py: v13 fix 5's edits to spec-v13.md (answer 105a). Each old text must occur exactly once.
import sys
p = sys.argv[1]
s = open(p, encoding="utf-8").read()
def rep(old, new):
    global s
    n = s.count(old)
    if n != 1:
        sys.exit("edit-spec: %d occurrences of %r" % (n, old[:80]))
    s = s.replace(old, new)

# 1. revision note after fix 4's
rep("""under it is retaken under the new one (`b1/notes/RB-4-retake-plan.md`).*
""", """under it is retaken under the new one (`b1/notes/RB-4-retake-plan.md`).*

*Fixed again on 2026-12-12 by v13 fix 5 (the owner's answer 105a to Q-155-62, "Read against the reference"), between
runs, before RB-4's retake; pre-fix text `work/pre-fix-5/spec-v13.md`. RB-4's first taking recorded 11 B-1 probes that DIFF
from their manifest at the reference (`REFDIFF`, `FLAG`; N-28); commit 1's design moves nine of them, but
`ff2-arrow-destructured` (reference `undefined`, manifest `5`) is moved by no design, and `blockargs-arrow-non-simple-after`
(reference `THROWS TypeError: undefined is not a function`, manifest `"function|fn"`) only by 3a's; under 99a each would stop
commit 1's step d, the first every later one. 105a: "a dated text written before commit 1 reads ff2-arrow-destructured
against the reference's answer at every commit, and blockargs-arrow-non-simple-after against the reference's answer until
3a and against its manifest from 3a; any other move stops ... Departs from 99a for these two probes only." Changed: the
dated text `b1/notes/dated/dated-2026-12-12-b1probes-reference.md` and its companion list `B1REF_LIST`
(`b1/notes/dated/b1probe-ref-2026-12-12.tsv`) with the constants `B1REF_PROBES` and `B1REF_COMMIT_ORDER`; check-step's
per-probe reading at a commit's step d (2.6 item 3), `b1ref-check`; prestart refusing a commit's launch (4.4) and run-step a
commit's step d without the list; self-test item 23 (7); N-33 (8); the 9 row of Q-155-56. A new v13 list follows (6.1);
the list `0e8f4607` is superseded (`work/list-0e8f4607.txt`). The first taking's `ref` and `ref-verify` trees are kept as
records under `$S/ref-list62c97c31-20261212` and `$S/ref-verify-list62c97c31-20261212` (session reading (xxii)); no script
reads them.*
""")

# 2. spec 2.6 item 3: 105a's per-probe reading
rep("""     redo design moves). At a commit's step d every DIFF stops (99a). The designs' probes of V046's kind, built to
     DIFF at the reference and MATCH from commit 1 (`rb2a/design-1-1c.md` 8.1 step d), rest on this reading.
""", """     redo design moves). At a commit's step d every DIFF stops (99a). The designs' probes of V046's kind, built to
     DIFF at the reference and MATCH from commit 1 (`rb2a/design-1-1c.md` 8.1 step d), rest on this reading.
     **Answer 105a, for two probes only** [RECORDS "Records after the loss", 105a; v13 fix 5]: "a dated text written
     before commit 1 reads ff2-arrow-destructured against the reference's answer at every commit, and
     blockargs-arrow-non-simple-after against the reference's answer until 3a and against its manifest from 3a; any other
     move stops; ff2-arrow-destructured is recorded as a base-engine residual (a failed design prediction of the commit 1
     and 2 designs) for later work. Departs from 99a for these two probes only." The dated text is
     `b1/notes/dated/dated-2026-12-12-b1probes-reference.md`; its companion list is `B1REF_LIST`
     (`b1/notes/dated/b1probe-ref-2026-12-12.tsv`): comment lines, the header `probe TAB from-commit TAB to-commit TAB
     read-against`, and one row per probe and range, `read-against` `reference` or `manifest`, the commit ids read in the
     order `B1REF_COMMIT_ORDER` (`1 1a 1b 1c 2 3a 3b 3c 3d 3e 3f 3g`; `to-commit` `*` is its last id) [S: 87a's order with
     92a's 1b and 1c and B-1c2b's 3c-3g]; a `reference` row only for a probe `B1REF_PROBES` names (105a's two), no two rows
     of one probe overlapping, at least one `reference` row (`check-step-v13.py b1ref-check`; any other form refused, 2).
     Its three rows: `ff2-arrow-destructured 1 * reference`, `blockargs-arrow-non-simple-after 1 2 reference`,
     `blockargs-arrow-non-simple-after 3a * manifest`. **At a commit's step d** `run-step-v13.sh` requires the commit's id
     (its `commit-id.txt`) in `B1REF_COMMIT_ORDER` (2 otherwise: the list cannot place it) and the list at HASHCHECK OK, of
     its form, and in a cont list recorded (`cont-recorded.txt`) by the first launch of any commit other than the
     reference's (`launch-events.log`'s first `start` line whose `commit=` is not `REF_BASE`; this run's time if none)
     [NEW v13: 105a's "written before commit 1", proved from the recorded list] (91 otherwise), and passes
     `--b1ref-list`, `--b1ref-order`, `--b1ref-probes` and `--commit-id` to check-step. There, for a listed probe at a
     commit inside one of its `reference` rows, the `probes-b1.txt` reading is not judged against the manifest: the
     probe's answer is compared with the reference's answer in the reference folder this step is compared on (its
     `rows.tsv`, checked at its `hashes.txt`: `d|b1probe|<id>`), equal an `INFO ... read against the reference (105a)`
     line naming the row, a move a STOP naming the row (whatever the manifest reads: 105a's "any other move stops"; stops
     row side `reference-105a`), the reference folder holding no answer for it a STOP, and the probe with no row and no
     reading a STOP. Outside every `reference` row the manifest rule (99a) applies as above, its lines naming a `manifest`
     row when one covers the commit. A probe the list does not name is read as 99a reads it. **The reference run itself**
     is read as before (`REFDIFF`, `REFERENCE-B1PROBES`, `FLAG`): run-step passes no list there, and check-step given one in
     reference mode notes it in the head as not read. `prestart-v13.sh` refuses (91) every commit's launch (commit not
     `REF_BASE`: the reference's steps, their retakes and the smokes take `REF_BASE`) while the list is missing, not at
     HASHCHECK OK or not of its form (4.4) (N-33).
""")

# 3. 4.4 prestart
rep("""of its form (91; 2.6 [RB-1b fixer]); with the step,""", """of its form (91; 2.6 [RB-1b fixer]); for a commit's launch (commit not `REF_BASE`), answer 105a's list `B1REF_LIST` at
HASHCHECK OK and of its form (`b1ref-check`; 91; 2.6 item 3 [v13 fix 5]); with the step,""")

# 4. self-test item 23
rep("""    overlaid `rows.tsv` adds no twin key; and step b's part D key of two passed results reads as a pass.
""", """    overlaid `rows.tsv` adds no twin key; and step b's part D key of two passed results reads as a pass.
23. **Answer 105a's per-probe reading** [v13 fix 5]: step-d folders whose B-1 probes are 105a's two, with the answers RB-4's
    first taking gave, and one probe no list names. Reference mode given the list: rc 0, both `REFDIFF`, the `FLAG`, the
    head naming the list as not read. At a commit: both at the reference's answers at commit 1 and 2, rc 0 with the
    `read against the reference (105a)` INFO lines, and without the list 99a's two STOPs (the control); ff2 moved to its
    manifest answer at 1a, and blockargs to its manifest answer at 2, each a STOP naming the row; blockargs at its
    manifest answer at 3a a MATCH naming the list's manifest row, at the reference's answer at 3b 99a's STOP, ff2 still
    read against the reference there; the unnamed probe's DIFF still a STOP; a listed probe unanswered, or absent from the
    reference folder, a STOP; a commit id outside the order, no `--commit-id`, `--b1probe-rule strict` or a step other
    than d with the list, refused (2); `b1ref-check` on the fixture list and on the real dated list (rc 0), and eleven
    malformed lists refused (2). End to end: prestart refusing a commit's launch while the list is missing, unlisted or
    malformed (91) and passing when it is listed and of its form, a reference launch not held to it; run-step refusing a
    commit's step d while the list is missing, unlisted, listed but unrecorded by the first launch of a commit (also with
    a commit launched before it was recorded), or malformed (91), or the commit id is outside the order (2), and going
    past the list's checks when it is listed and recorded (its `env.txt` line); a reference step d not held to it.
""")

# 5. N-33 in section 8's table (after N-32)
rep("""| N-32 | Where the codes aid is built [v13 fix 4] |""", """| N-33 | Answer 105a's per-probe reading [v13 fix 5] | a dated list (`B1REF_LIST`) of probe, commit range and `reference`/`manifest`, read at a commit's step d by commit id in `B1REF_COMMIT_ORDER`; a listed probe in a `reference` range compared with the reference folder's `rows.tsv` answer, a move a STOP; outside it 99a; the reference run as N-28; prestart refusing a commit's launch and run-step a commit's step d while the list is missing, unlisted, not of its form, or (step d) not recorded by the first launch of a commit; only `B1REF_PROBES` (105a's two) may take a `reference` row (2.6 item 3, 4.4) | comparing with the first taking's answers as written in the dated text (the reference is retaken whole, reading (xxii)); a row per commit id (a later id would need a new list); editing the manifest's expected answers (89a: hashed before any run); reading the list at the reference |
| N-32 | Where the codes aid is built [v13 fix 4] |""")

# 6. section 8's closing: answered list
rep("""(95a), commit 1's step-c test (93a). Also lost and left out entirely:""", """(95a), commit 1's step-c test (93a), two B-1 probes read against the reference (105a, N-33). Also lost and left out entirely:""")

# 7. section 9's 99a row
rep("""| Q-155-56 | 99a "Against the manifest" | `B1PROBE_RULE=manifest`, moves recorded as INFO; at the reference a DIFF recorded (`REFDIFF`, `FLAG`), not a STOP (the session's reading) | 2.6 item 3, 3, N-26, N-28 |""",
"""| Q-155-56 | 99a "Against the manifest" | `B1PROBE_RULE=manifest`, moves recorded as INFO; at the reference a DIFF recorded (`REFDIFF`, `FLAG`), not a STOP (the session's reading); for two probes departed from by 105a (Q-155-62, v13 fix 5): `B1REF_LIST`, `B1REF_PROBES`, `B1REF_COMMIT_ORDER` | 2.6 item 3, 3, 4.4, N-26, N-28, N-33 |""")

# 8. section 10 constants
rep("""`STEPC_ADMIT_COMMIT` and `STEPC_ADMIT_KEY`, with `lib-v13.sh`'s `freeze_at` and `docs_hops`.""",
"""`STEPC_ADMIT_COMMIT` and `STEPC_ADMIT_KEY`, with `lib-v13.sh`'s `freeze_at` and `docs_hops`; by v13 fix 5 (answer 105a),
`B1REF_LIST`, `B1REF_PROBES` and `B1REF_COMMIT_ORDER`.""")
open(p, "w", encoding="utf-8").write(s)
print("edit-spec: done")
