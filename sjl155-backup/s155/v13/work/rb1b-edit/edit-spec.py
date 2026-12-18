import sys
p = sys.argv[1]
s = open(p).read()


def rep(old, new, cnt=1):
    global s
    assert s.count(old) == cnt, (s.count(old), old[:100])
    s = s.replace(old, new)


# --- header ---------------------------------------------------------------------------------------------------------
rep('''## 0. Conventions
''', '''*Set to the owner's answers 91a and 93a to 99a the same day by RB-1b (the v13 updater), on paper with the confined
self-test only; pre-edit text `work/pre-rb1b/spec-v13.md`. Changed: 0.3's work branch base (`WORK_BASE_RULE=ref-783e5759`,
97a); 1.2 items 5 and 8 (the 12-08 file absent only before the merge; docs-only commits between a step and its previous
commit); 2.1 and 2.2 (`PREV_RULE=admitted-and-predicted`, 98a, with the allow file's form checked); 2.5 item 6 (93a's
step-c admission, new); 2.6 (`B1PROBE_RULE=manifest`, 99a; `SNIPPETS_RULE=dev-and-d`, 94a; the probes of 95a); 4.2
(91a); 5.4 and 5.8 (`MERGE_RULE=after-commit-2`, 97a: `merge-v13.sh`, new); 7 (items 6, 16 and the new 19); 8; 9 (every
question answered); 10. Each answer's own words are in RECORDS "Records after the loss", answers 91 to 99.*

## 0. Conventions
''')

# --- 0.3 ------------------------------------------------------------------------------------------------------------
rep('''| Work branch base | **not fixed by v13** (owner-reserved; see 5.8): `WORK_BASE_RULE=pending` (the strict default) sets none, and every step with `A3_PREV=ref` is refused (rc 2) until the session sets the rule from the owner's answer; values `main-18345e2b` (main `18345e2b1dfc08a4d6ed91c8bd1c130a15fc783d`, which differs from 783e5759 only under `docs/`) or `ref-783e5759` | main is `18345e2b`: [REPLAN §1 L15]; no surviving text states where the redo's branch starts (the RB-1 verifier: [REPLAN §1, §2] does not say it); RB-2a's first draft of `design-2.md` §3 took `783e5759` with a merge after commit 2; its 3.0 now describes both routes and chooses neither [NEW v13: left to the owner, Q-155-54] |''',
    '''| Work branch base | `783e57592d09ac4410a169de6300fb8b7c9e7400` (`WORK_BASE_RULE=ref-783e5759`): the first commit after the reference (`A3_PREV=ref`) must have it as its parent; main `18345e2b1dfc08a4d6ed91c8bd1c130a15fc783d` (`MERGE_MAIN`, docs only against 783e5759) is merged after commit 2 by 5.8's procedure, R1 on top | [RECORDS "Records after the loss", 97a (Q-155-54): "the redo's branch starts at 783e5759; main (docs only) is merged after commit 2, R1 on top"]; main is `18345e2b`: [REPLAN §1 L15; checked 2026-12-11 by read-only git, `refs/heads/main`] |''')

# --- 1.2 item 5 -------------------------------------------------------------------------------------------------------
rep('''5. **Freeze re-read**: the five frozen blobs and the Frontend freeze of 0.3 at the commit under test; any change is
   exit 91 and a stop [RECOVERED report L22-24, L163]. The 12-08 dated file is absent at `783e5759` (filed later), so
   at the reference alone it is read as "absent at the reference" [NEW v13: checked 2026-12-11 by `git ls-tree`].''',
    '''5. **Freeze re-read**: the five frozen blobs and the Frontend freeze of 0.3 at the commit under test; any change is
   exit 91 and a stop [RECOVERED report L22-24, L163]. The 12-08 dated file is absent at `783e5759` (filed later), so
   at the reference it is read as "absent at the reference" [NEW v13: checked 2026-12-11 by `git ls-tree`]; and, by
   answer 97a ("allows the 2026-12-08 frozen file to be absent before the merge"), at a commit **before the merge**: one
   that contains `REF_BASE`, does not contain `MERGE_MAIN`, and whose id (its folder's `commit-id.txt`) is one of
   `MERGE_BEFORE_IDS` (`1 1a 1b 1c 2`; a development object, which has no id, by ancestry alone), while
   `MERGE_RULE=after-commit-2` and `WORK_BASE` = `REF_BASE`. At the merge and at every commit after it the file is
   **required** at its blob like the other four (a 3a made without the merge lacks it and stops, 91). One function,
   `lib-v13.sh` `freeze_at <repo> <commit> <id>`, is read by run-step, commit-candidate and the merge (5.8); its lines are
   `frozen OK`, `frozen absent-at-reference`, `frozen absent-before-the-merge` and `frozen FAIL`. [97a; the id rule is
   NEW v13: ancestry alone would let a 3a made without the merge pass, which 97a's "required after" does not allow.]''')

# --- 1.2 item 8 -------------------------------------------------------------------------------------------------------
rep('''   for step b both `a` folders) must name in `archive.txt` the commit it belongs to (`783e5759` for `$REF`; the commit's
   parent for the previous commit's) and check at its `hashes.txt`. With `A3_PREV=ref` the commit's parent must be the
   work branch base `WORK_BASE`, which `WORK_BASE_RULE` sets (0.3, 5.8); under the default `pending` there is none and
   the step is refused (rc 2) [NEW v13: the base is the owner's]. The previous commit's `label-map.txt` must check at its `label-map.sha256` and HASHCHECK''',
    '''   for step b both `a` folders) must name in `archive.txt` the commit it belongs to (`783e5759` for `$REF`; for the
   previous commit's, the commit its folder's `commit-id.txt` names, at HASHCHECK OK) and check at its `hashes.txt`. With
   `A3_PREV=ref` the commit's parent must be the work branch base `WORK_BASE` (`783e5759`, 97a; 0.3, 5.8; with
   `WORK_BASE_RULE=pending` there is none and the step is refused, rc 2). Otherwise the commit's parent must be that
   previous commit, or reach it along first parents through **docs-only commits** only (`lib-v13.sh` `docs_hops`: each
   changes nothing outside `docs/` against its first parent; a two-parent one must be the recorded merge, second parent
   `MERGE_MAIN`, `$MERGE_DIR/merge-id.txt` at HASHCHECK OK naming it; at most `DOCS_HOPS_MAX` = 3), each hop written to
   `env.txt` as a `docs-only hop` line; anything else is refused (rc 2, or 91 for a merge id not at its listed sum)
   [97a: "merged after commit 2, R1 on top", so 3a's parent is R1 and its previous gated commit is commit 2; the lost
   3a was compared "against commit 2" (RECOVERED report L253); NEW v13 for the mechanism, N-23]. The previous commit's `label-map.txt` must check at its `label-map.sha256` and HASHCHECK''')

# --- 2.1 -------------------------------------------------------------------------------------------------------------
rep('''  no surviving text quotes, [RECOVERED report L253, L413]). v13 implements the rule of **Q-155-55's recommended option
  (section 9)**, switchable only by a hashed constant `PREV_RULE` that the session sets from the owner's answer before
  RB-5a: under the recommended option a previous-commit difference is NOTE only if the current answer is admitted
  against the reference (equal to it, or NOTE above) **and** the row is named, with both answers, in `A3_ALLOW`, a file
  written from the commit's reviewed design predictions before its first gated step (79a's form, [RECORDS §3, 79a]);
  otherwise STOP. Until the owner answers, v13's default is the strictest form (STOP) [NEW v13: the conservative
  default cannot admit a move the owner might not].''',
    '''  no surviving text quotes, [RECOVERED report L253, L413]). The owner answered **98a** (Q-155-55, "Admitted and
  predicted"): "a move against the previous commit is allowed only when its new answer is admitted against the
  reference and the commit's reviewed design predicted it, in an allow file written before the commit's first gated
  step; anything else stops (Q-155-7)" [RECORDS "Records after the loss", 98a]. v13 sets the hashed constant
  `PREV_RULE=admitted-and-predicted`: a previous-commit difference is NOTE only if the current answer is admitted
  against the reference (equal to it, or NOTE above, 93a's step-c NOTE included) **and** the row is named, with both
  answers, in `A3_ALLOW` (2.2; 79a's form, [RECORDS §3, 79a]); otherwise STOP, its line saying which half failed
  ("the new answer is not admitted against the reference" or "no allow-file row names it with both answers"). The other
  values (`strict`, `admitted`, `reference-only`) stay in `check-step-v13.py` for its self-test only; the value name
  `admitted-predicted` of the earlier text is refused (rc 2).''')
rep('''  `NOTE ... against the previous commit, allowed (<source>)` or as STOP [RECOVERED report L153-155, L253]. **How v12''',
    '''  `NOTE ... against the previous commit, allowed (<source>)` or as STOP [RECOVERED report L153-155, L253]. **How v12''')
rep('''- **INFO lines** [NEW v13] record what is read but not judged, never counted as NOTE or STOP: a step-e failure message
  that moved with the status unchanged (2.7), each B-1 probe's MATCH/DIFF (2.6).''',
    '''- **INFO lines** [NEW v13] record what is read but not judged, never counted as NOTE or STOP: a step-e failure message
  that moved with the status unchanged (2.7), each B-1 probe's MATCH reading and each B-1 probe move that matches its
  manifest (2.6, 99a), and an allow-file row of the step that no move used (2.2).''')

# --- 2.2 -------------------------------------------------------------------------------------------------------------
rep('''  "The session writes 3b's allow file with the same four rows against 3a"]. Whether a design-predicted allow file is
  the rule at all is Q-155-55. Checked [NEW v13]: HASHCHECK at prestart and at the step; "written before the commit's
  first gated step" proved from `cont-recorded.txt` (a recorded cont list, at or before the commit's first `start`
  line in `launch-events.log`, covers its listing; 6.3), not from the batch header's text; commit-candidate requires
  every step under the same allow-file sum, and the file still at it.''',
    '''  "The session writes 3b's allow file with the same four rows against 3a"]. The rule is 98a's (2.1): the rows are the
  commit's reviewed design predictions, written at RB-2's acceptance. **Its form, checked** [NEW v13, 98a]: each
  non-comment line exactly five tab-separated fields; the step one of `a b c d e-eval-neg e-annexb-neg e-class-neg`
  (a row of step `c` also answers `c-35c`); the key of that step's kind (`<kind>|...`, the keys of 2.1's row list); the
  two answers as `rows.tsv` writes them (escaped) and different; a design reference that is not empty; each (step, key,
  previous answer) once. `check-step-v13.py allow-check --allow <file>` prints `ALLOW OK <file> rows=<n> sha256=<sum>`
  (rc 0) or `ALLOW-REFUSED <reason>` (rc 2), and `check` refuses to compare with a file of any other form (rc 2, so the
  step ends rc 4 and nothing is read as allowed). The session runs `allow-check` before it lists the file. A row of the
  step that no move used is an INFO line. Checked as before [NEW v13]: HASHCHECK at prestart and at the step; "written
  before the commit's first gated step" proved from `cont-recorded.txt` (a recorded cont list, at or before the
  commit's first `start` line in `launch-events.log`, covers its listing; 6.3), not from the batch header's text;
  commit-candidate requires every step under the same allow-file sum, and the file still at it. A commit with no
  predicted previous-commit move needs no allow file (every such move then stops).''')
rep('''- **Commit id** (`b1/<c>/commit-id.txt`, 1.2 item 7) [NEW v13].''',
    '''- **Commit id** (`b1/<c>/commit-id.txt`, 1.2 item 7) [NEW v13].
- **The dated one-row step-c list** (93a; 2.5 item 6): `$S/b1/notes/dated/stepc-admit-2026-12-11.tsv`
  (`STEPC_ADMIT_LIST`), hashed before the reference run.''')

# --- 2.5 -------------------------------------------------------------------------------------------------------------
rep('''- **Rows**: (project, test fully qualified name) → trx outcome list; plus `timing.txt`: the timing test's outcome,''',
    '''- **Rows**: (project, test fully qualified name) → trx outcome list, with the first non-passing result's message
  (normalised, at most 300 characters) kept beside it in `rows.tsv`'s third column and never compared [NEW v13, for
  item 6's "with a SyntaxError"]; plus `timing.txt`: the timing test's outcome,''')
rep('''  5. A third taking (commit 2's `c-3` after 72a's measurement, [RECOVERED c2s-draft L211]) is never taken by v13 on
     its own; only an owner answer can order one [RECORDS §2 72a lost; 88a].''',
    '''  5. A third taking (commit 2's `c-3` after 72a's measurement, [RECOVERED c2s-draft L211]) is never taken by v13 on
     its own; only an owner answer can order one [RECORDS §2 72a lost; 88a].
  6. **Answer 93a's step-c admission** [RECORDS "Records after the loss", 93a (Q-155-50, "Admit at 1, revise at 1a"):
     "a dated one-row list, hashed before the reference run, admits exactly that SyntaxError failure of
     PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype at commit 1's step c; 1a revises the
     test as 48d says; that test failing at 1a or later stops; v13 gains a reviewed step-c admission reading before
     RB-4"; `design-1-1c.md` 9.1 for the list's outline]. The reading:
     - **The list** (`STEPC_ADMIT_LIST`, written by the session with 93a's dated text): `#` comment lines, the header
       `commit TAB step TAB key TAB reference answer TAB answer TAB message TAB source`, and **exactly one** data row
       `1 TAB c TAB <STEPC_ADMIT_KEY> TAB exact:['Passed'] TAB exact:['Failed'] TAB glob:<a pattern naming SyntaxError>
       TAB <the dated text and 93a>`, where `STEPC_ADMIT_KEY` is
       `c|Broiler.JavaScript.Compiler.Tests|Broiler.JavaScript.Compiler.Tests.PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype`
       (the test's key as step c's rows name it; namespace checked 2026-12-11 at 783e5759 by `git show`) and
       `STEPC_ADMIT_COMMIT` = `1` (both constants of `config-v13.sh`). Design 9.1's five columns gain the commit
       column, since the admission is commit 1's alone, and the message column, since it is a SyntaxError's alone.
       `check-step-v13.py stepc-admit-check` checks every field exactly (`STEPC-ADMIT OK`, rc 0; `STEPC-ADMIT-REFUSED`,
       rc 2). It is not in `admit-v13.tsv`: `mk-admit-v13.py` translates merged files only, and this list is a dated
       text of the redo, filed at R1 [NEW v13].
     - **Hashed before the reference run**: at commit `1`'s step c, `run-step-v13.sh` requires the list (absent: 91), at
       HASHCHECK OK (91), proved in a cont list recorded at or before RB-4's first `lock ref-* HELD` (`listed_by`, as
       2.6's probes; 91), and of the form above (91); `env.txt` records a `STEPC_ADMIT` line. At any other commit's step
       c the list is checked the same way whenever it exists, and passed for the STOP line's reason.
     - **At commit 1**: that one test moving `['Passed'] -> ['Failed']` against the reference, its failure message
       matching the row's pattern, is a NOTE `(<list>:<line>: <source>; answer 93a: commit 1's step c only;
       message=...)`; any other answer of it, a message that does not match, or any other test is a STOP as before.
       The NOTE is not a STOP, so step c's timing rule (items 1-4) reads the other stops alone (90a unchanged).
     - **At 1a or later**: the same failure is a STOP whose line names the list ("answer 93a's step-c admission ... is
       commit 1's alone; at commit <id> this test's failure stops"), and goes to item 4 (35c rerun, then the owner).
       1a's revision makes the test pass again: against commit 1 that is a previous-commit move, allowed only by 1a's
       allow file (2.1, 98a; `design-1-1c.md` 8.2 predicts it).''')

# --- 2.6 -------------------------------------------------------------------------------------------------------------
rep('''     information [RECOVERED report L119 "b1 probes: 12 MATCH"]. They are **not** in the hashed list. **How a move of
     theirs is read is the owner's: Q-155-56** (unconditional, blocks RB-5a). In v12 they were read against their
     expectations, "toward, outside the list check" [RECOVERED report L155; RECORDS §14 carry-forward 25, "kept,
     applied"]. Until the answer, v13 runs the strict form [NEW v13]: `B1PROBE_RULE=strict`, a move against the
     reference or the previous commit is a STOP like any other (each designed move then comes to the owner as Q-155-7),
     and MATCH/DIFF are INFO lines. *Alternative ready, not taken until answered:* `B1PROBE_RULE=manifest` (Q-155-56's
     recommended option), the B-1 probe rows left out of both comparisons and a DIFF against the manifest a STOP.''',
    '''     information [RECOVERED report L119 "b1 probes: 12 MATCH"]. They are **not** in the hashed list. The owner
     answered **99a** (Q-155-56, "Against the manifest"): "each B-1 probe is read against its hashed expected answer as
     MATCH or DIFF; a DIFF stops the step; a move that matches the manifest is recorded, not judged by the list
     (carry-forward 25)" [RECORDS "Records after the loss", 99a]. v13 sets `B1PROBE_RULE=manifest`: the `d|b1probe`
     rows are left out of both comparisons; each `probes-b1.txt` line is read: DIFF a STOP, MATCH an INFO line; a
     `d|b1probe` row with no MATCH/DIFF reading is a STOP [NEW v13: a probe the manifest does not answer is not
     "read against its hashed expected answer"]; and each move against the reference or the previous commit is an
     INFO line naming its manifest reading ("recorded, not judged by the list"). `strict` stays for the self-test.''')
rep('''     B-1 measured it by window 1's `k04-dynfn` probes, which 89a drops. The B-1 probe manifest must therefore carry at
     least one dynamic-function probe (probe ids beginning `dynfn-`), written from the 12-04b dated file's item 4 alone and
     never from window 1's `k04-dynfn` items, their names or their texts (Q-155-52's first option), and hashed before
     RB-4 like the rest; without one, step d refuses (91) and the case goes to the
     owner as conditional NEXT_Q (dynamic functions). Whether such probes (and K14-shaped ones) are written at all
     under 89a is Q-155-52; under its second option this requirement is removed (a v13 change, self-tested before
     RB-4), and the conditional with it.''',
    '''     B-1 measured it by window 1's `k04-dynfn` probes, which 89a drops. The owner answered **95a** (Q-155-52, "New
     probes, merged words only"): the session writes K14-shaped and dynamic-function probes "from the merged words
     alone (no window-1 name or text), with node v22's answers, hashed with the other B-1 probes before RB-4; each
     expected not to move; v13 keeps its at-least-one dynamic-function probe rule" [RECORDS "Records after the loss",
     95a]. So the B-1 probe manifest must carry at least one dynamic-function probe (ids beginning `dynfn-`), and
     without one step d refuses (91) and the case goes to the owner as conditional NEXT_Q (dynamic functions). Each
     such probe's expected answer is its unmoved answer, so under 99a a move of one is a DIFF and stops.''')
rep('''- **Snippets at step d** [NEW v13: the reading is the owner's and is not decided here: Q-155-51]:
  89a's sentence lists "new B-1 probes and snippets written and hashed before any run" with step d's population, while
  the lost B-1 ran its snippets only in the development checks [RECOVERED report L111-127]. `SNIPPETS_RULE` carries the
  reading. **Strict default `dev-and-d`** (89a's words read literally, so the reference step d at RB-4 is taken with
  the snippets and either answer can be applied later without retaking it): step d requires `B1_SNIPPETS` (rc 91''',
    '''- **Snippets at step d**: the owner answered **94a** (Q-155-51, "At step d as well"): "snippets hashed before RB-4
  run in the development checks and at each step d, the reference's included; each output compared like any row; a
  snippet a commit is designed to move stops that step and comes to the owner as Q-155-7 (the list names no snippet)"
  [RECORDS "Records after the loss", 94a]. `SNIPPETS_RULE=dev-and-d` (v13's earlier strict default, now the answer):
  step d requires `B1_SNIPPETS` (rc 91''')
rep('''  and `check-step --snippets-rule dev-only` leaves every `d|snippet` row out of both comparisons. The development checks
  (5.1) run `B1_DEV_SNIPPETS` under either value. *Not taken:* the earlier draft's `dev-only` as the default (it
  compares less, and it would have taken the reference step d under one reading before the owner answered).''',
    '''  and `check-step --snippets-rule dev-only` leaves every `d|snippet` row out of both comparisons (94a's option not
  taken; kept for the self-test). The development checks (5.1) run `B1_DEV_SNIPPETS` under either value.''')

# --- 4.2 -------------------------------------------------------------------------------------------------------------
rep('''- **One gated run at a time** follows from the one lock; the machine rule (nothing else on the machine) from the gate
  and the session's practice [TRANSCRIPT L70]. Whether this lock is "the machine's one lock" of PR-155-20 now that window
  2's gate is gone is the owner's: Q-155-48 (section 9) [MERGED JS@18345e2b SharedLibraries.md L5063,
  L5077].''',
    '''- **One gated run at a time** follows from the one lock; the machine rule (nothing else on the machine) from the gate
  and the session's practice [TRANSCRIPT L70]. **The machine's one lock (answer 91a)**: "every gated run on the
  machine, of any repository, goes through v13's lock and gate while SJL-15.5 runs, nothing else gated beside it;
  PR-155-20's window-2 clauses are recorded as spent with window 2" [RECORDS "Records after the loss", 91a (Q-155-48);
  MERGED JS@18345e2b SharedLibraries.md L5063, L5077 for PR-155-20]. So `$LOGS/gate.lock` with this gate is the
  machine's only gated lock: a gated run of another repository while SJL-15.5 runs is launched through
  `launch-v13.sh`/`run-v13.sh` too (its own label, its own out folder under the confinement roots), never beside them;
  PR-155-20's "window 2's idle gaps", "window 2's orchestrator" and its push-pending flag are spent and read nowhere.
  The between-runs scripts (`cleanup-v13.sh`, `commit-candidate-v13.sh`, `merge-v13.sh`) take the same lock with
  `flock -n`.''')

# --- 4.7 -------------------------------------------------------------------------------------------------------------
rep('''`B1_PROBES` (or, under `SNIPPETS_RULE=dev-and-d`, `B1_SNIPPETS`) missing at step d |''',
    '''`B1_PROBES` (or, under `SNIPPETS_RULE=dev-and-d`, `B1_SNIPPETS`) missing at step d, 93a's step-c list missing at commit 1, not at its listed sum, hashed after RB-4's first HELD or not of its form, the 12-08 file absent at or after the merge |''')

# --- 5.4 -------------------------------------------------------------------------------------------------------------
rep('''`HEAD` is already the candidate and the label map checks. Every v13 script it calls is V13CHECKed first. [NEW v13: `commit-candidate-v8.sh`'s body is lost (named at RECOVERED report L163); the''',
    '''`HEAD` is already the candidate and the label map checks. Every v13 script it calls is V13CHECKed first. The freeze at
the candidate is `freeze_at` with the commit's id (1.2 item 5: the 12-08 file absent only before the merge); a candidate
with more than one parent is refused under either `MERGE_RULE` (the merge is 5.8's procedure alone). [NEW v13: `commit-candidate-v8.sh`'s body is lost (named at RECOVERED report L163); the''')

# --- 5.8 -------------------------------------------------------------------------------------------------------------
i = s.index("### 5.8 The work branch's base and commit 2's merge")
j = s.index("---\n\n## 6. Hash discipline")
s = s[:i] + '''### 5.8 The work branch's base and commit 2's merge (87a: "commit 2 with merge and R1"; answer 97a)

**The answer** [RECORDS "Records after the loss", 97a (Q-155-54), "Base 783e5759, merge after 2"]: "the redo's branch
starts at 783e5759; main (docs only) is merged after commit 2, R1 on top; v13 first gains, reviewed and self-tested, a
merge procedure and allows the 2026-12-08 frozen file to be absent before the merge". The question's first option
added "(docs only, no gated step)" [s155/questions-48/QUESTIONS.md, Q-155-54]. The lost branch had this shape (merge
`0c54e7f2`, parents lost) [loss-inventory §2 row "Branch sjl-15-5"]. Facts [checked 2026-12-11, read-only git at
Broiler.JS]: `refs/heads/main` is `18345e2b`, a merge whose first parent is `783e5759`; `git ls-tree` of the two roots
differs in the `docs` entry alone; `git diff --name-status 783e5759 18345e2b` is 255 A and 3 M, all under `docs/`; the
12-08 file is absent at `783e5759` and blob `ba2023f7` at `18345e2b`.

v13's constants: `WORK_BASE_RULE=ref-783e5759` (`WORK_BASE` = `REF_BASE`); `MERGE_RULE=after-commit-2`;
`MERGE_MAIN=18345e2b1dfc08a4d6ed91c8bd1c130a15fc783d`, read at `MERGE_MAIN_REF=refs/heads/main` in `$REPO`;
`MERGE_AFTER_ID=2`; `MERGE_BEFORE_IDS="1 1a 1b 1c 2"`; `MERGE_PREFIX=docs/`; `MERGE_DIR=$S/b1/merge`;
`MERGE_ID_FILE=merge-id.txt`; `DOCS_HOPS_MAX=3`. (`refuse` and `main-18345e2b` remain values for the self-test: under
`refuse` the merge script refuses and no 12-08 absence is allowed but at the reference.)

**The procedure, `merge-v13.sh <commit-2 folder> <message file> [--plan] [--no-backup] [--resume]`** [NEW v13 for every
mechanism; each step mirrors commit-candidate's (5.4) or mk-tree's (5.3)]:
1. **Between runs only**, like commit-candidate: `$LOGS/gate.lock` taken with `flock -n` for the whole run, `gated.txt`
   `none`, `live()` empty; `MERGE_RULE=after-commit-2` and `WORK_BASE` = `REF_BASE`, else refused. It launches nothing:
   **no gated step is taken on the merge** (the question's "(docs only, no gated step)"; 90a names no merge; a docs-only
   tree builds and compares nothing a step reads, `design-2.md` 3.0).
2. **Commit 2 closed and the head**: the commit folder's `commit-id.txt` at HASHCHECK OK, one line, id `MERGE_AFTER_ID`;
   its `label-map.txt` checking at `label-map.sha256` and HASHCHECK OK (commit-candidate wrote it, so commit 2's steps
   passed and it was fast-forwarded); `HEAD` = that commit on `$BRANCH`; `git status --porcelain --ignored` empty;
   `GIT_INDEX_FILE` unset.
3. **Main unmoved**: `MERGE_MAIN_REF` in `$REPO` is `MERGE_MAIN` (read-only; another commit there refuses with
   "main moved": the conditional NEXT_Q (main moved), whose recommended option keeps `18345e2b`); the merge base of
   commit 2 and `MERGE_MAIN` is `WORK_BASE`; `MERGE_MAIN` is not already in commit 2.
4. **Docs only on main's side, none on the branch's**: `git diff --quiet WORK_BASE MERGE_MAIN -- . ':(exclude)docs'`
   and every root entry but `docs` equal; commit 2's `docs` tree equal to `WORK_BASE`'s (the redo's commits 1 to 2 change
   no `docs/` path; R1 carries the records after the merge, `design-2.md` 3.0). A main with a product change, or a
   branch that changed `docs/`, is refused: that merge is not this procedure's.
5. **The tree, index-free**: commit 2's root tree (`git ls-tree`) with its `docs` entry replaced by `MERGE_MAIN`'s, made by
   `git mktree` (no index file read or written, no worktree write). **Checked to be the union where docs only differ**:
   `git diff --quiet <commit 2> <tree> -- . ':(exclude)docs'`; `git diff --quiet MERGE_MAIN <tree> -- docs`; the
   name-status of commit 2 → tree equal to that of `WORK_BASE` → `MERGE_MAIN` (main's change exactly); the paths of
   `MERGE_MAIN` → tree equal to those of `WORK_BASE` → commit 2 (the branch's change exactly).
6. **The message**: `msgcheck-v13.sh` on the message file (design-2.md 3.0's draft, written to `message-merge.txt`:
   subject `SJL-15: `, the two trailers exact), so no default "Merge branch ..." subject.
7. **The object**: `git commit-tree <tree> -p <commit 2> -p MERGE_MAIN -F <message>`; its parents in that order, its tree,
   its message `cmp`-equal to the file.
8. **The path guard, limited to main's paths under `docs/`**: `pathguard-v13.sh <commit 2> <merge>` with the declared list
   and `deleted.txt` written from `WORK_BASE..MERGE_MAIN` (`merge-paths.txt`, `merge-deleted.txt`), `--folder docs/
   --allow-prefix docs/`: the merge's changed paths equal main's, all under `docs/`, deletions only as main's. The greps
   of 5.6 are not run: they read the redo's own added lines, and the merge adds main's merged text only. The freeze at
   the merge (`freeze_at`): all five frozen blobs, the 12-08 file **required** from here; the Frontend freeze.
9. **The backup's prerequisites before anything moves** (unless `--no-backup`): `$MERGE_DIR/backup-message.txt` and
   `backup-v13.sh --no-push`. `--plan` stops here ("MERGE-PLAN OK <merge40>", nothing moved).
10. **Fast-forward like a commit**: `merge-id.txt` written (`merge TAB <merge40>`), then `git -C $WT merge --ff-only
    <merge40>`, so the merge object is the checked object (never remade), `HEAD` checked; the bundle remade and
    verified (PR-155-16); **the backup after** (`backup-v13.sh`, 86a: parents the previous backup tip and the merge);
    `hashes.txt` of `$MERGE_DIR` last. `--resume` takes only the bundle and the backup when `HEAD` is the merge
    `merge-id.txt` names.

After the merge the session lists `merge-id.txt` in the cont list before the next gated step; that step (3a, whose
parent is R1) reaches commit 2's folders through `docs_hops` (1.2 item 8). How R1 itself is made and whether it takes
gated steps is RB-2's design and RB-5's brief, not v13's (v13 reads R1 only as a docs-only commit between 3a and
commit 2).

*Not taken:* `git merge --no-ff` in the worktree (it writes the index and the worktree before any check, and makes an
object v13 has not checked); a gated step on the merge (the answer's question said none); deciding R1's gating here.

''' + s[j:]

# --- 7 ----------------------------------------------------------------------------------------------------------------
rep('''   no row under `dev-only`; a snippet the reference lacks is a STOP (`ref=<absent>`); an unknown rule value is rc 2; a
   path normalised through `--norm` gives the same SHA-256 from two build folders [reconciliation fixer].''',
    '''   no row under `dev-only`; a snippet the reference lacks is a STOP (`ref=<absent>`); an unknown rule value is rc 2; a
   path normalised through `--norm` gives the same SHA-256 from two build folders [reconciliation fixer].
   [RB-1b, the answers:] `PREV_RULE=admitted-and-predicted` (98a) with and without its allow row, its two STOP reasons,
   the old value name refused; `allow-check` on a good file and on six malformed ones (rc 2), `check` refusing a
   malformed one, an unused allow row's INFO line (6f, 6f2); under `B1PROBE_RULE=manifest` (99a) a matching move
   recorded as INFO and not a STOP (a STOP under `strict`), a probe row with no reading a STOP (6l3, 6l4); 93a's
   step-c list: the admitted failure at commit 1 a NOTE, the message kept in `rows.tsv`, the same failure at 1a a STOP
   naming the list, another message a STOP, another failing test a STOP beside the NOTE, no list a STOP,
   `stepc-admit-check` passing the one row and refusing two rows, another key, commit, answer or message pattern (rc
   2), `check` refusing a malformed list, and 1a's passing test against commit 1 stopped without and allowed with 98a's
   allow row (6t, 6t2, 6t3).''')
rep('''    set under `dev-only`, and `A3_PREV=ref` refused while `WORK_BASE_RULE` is pending (2).''',
    '''    set under `dev-only`, and `A3_PREV=ref` refused while `WORK_BASE` is unset (2). [RB-1b:] commit 1's step c reading
    93a's list (its `STEPC_ADMIT` line), the admitted failure end to end (rc 0, the NOTE), the same failure at 1a (10),
    and commit 1's step c without the list or with the list off its listed sum (91) (16b, 16p-16r).''')
rep('''    `$V13/selftest` refused (2, a `PA-BLOB-REFUSED` line, nothing written): `check-ref-v13.py` honours `--pa-blob`
    only when both `--ref` and `--out` resolve under `$V13/selftest` [reconciliation fixer].''',
    '''    `$V13/selftest` refused (2, a `PA-BLOB-REFUSED` line, nothing written): `check-ref-v13.py` honours `--pa-blob`
    only when both `--ref` and `--out` resolve under `$V13/selftest` [reconciliation fixer].
19. **The merge after commit 2, the 12-08 file, docs-only commits** [RB-1b; answer 97a; 5.8, 1.2 items 5 and 8]: in the
    throwaway repository a docs-only "main" (a late frozen file standing for the 12-08 file, at
    `refs/heads/selftest-main`) and one with a path outside `docs/`. `freeze_at`: absent before the merge at commit 1
    (0, its `absent-before-the-merge` line), absent at a 3a without the merge (1), absent at the reference (0), present
    at main (0), absent after the merge (1), absent at commit 1 under `MERGE_RULE=refuse` (1). `merge-v13.sh` refused
    (1) when main moved, when main changes a path outside `docs/`, when commit 2 changed `docs/`, for a folder whose id
    is not 2, for a default merge message, while the gate lock is held, under `MERGE_RULE=refuse`; `--plan` makes and
    checks the object and moves nothing; the merge to its end: `HEAD` the merge, parents commit 2 then main, its tree
    commit 2's outside `docs/` and main's `docs/`, the path guard over main's two paths, the late file present, the
    bundle verifying, the backup after (parents: the previous tip, the merge), the folder at its `hashes.txt`, no
    launch; `--resume`; a second merge refused. Then run-step's head: a 3a over R1 over the merge with `A3_PREV` commit
    2's folder (0, both `docs-only hop` lines, the late file at its blob), a commit between that changes a path outside
    `docs/` (2), a 3a without the merge (91, its `frozen FAIL` line), a commit 1 before the merge with the file absent
    (0), and a `merge-id.txt` off its listed sum (2).''')

# --- 8 ----------------------------------------------------------------------------------------------------------------
rep('''| N-2 | Lock path and gate | `$LOGS/gate.lock`, gate as 4.2 (VM-REF's load1 ≤ 1.00, 10-s polls) | `/dev/shm/s2-gate.lock` of window 2's lost `run.sh` (that holder is gone); whether this is "the machine's one lock" is Q-155-48 |''',
    '''| N-2 | Lock path and gate | `$LOGS/gate.lock`, gate as 4.2 (VM-REF's load1 ≤ 1.00, 10-s polls); the machine's only gated lock by answer 91a | `/dev/shm/s2-gate.lock` of window 2's lost `run.sh` (that holder is gone) |''')
rep('''| N-20 | The work branch's base and commit 2's merge | not decided: `WORK_BASE_RULE=pending` and `MERGE_RULE=refuse`, the strict defaults (5.8); left to the owner (Q-155-54) | deciding either as [S] (the reviewed draft's 18345e2b with no merge; RB-2a's 783e5759 with a merge) |''',
    '''| N-20 | The work branch's base and commit 2's merge | answered 97a: `WORK_BASE_RULE=ref-783e5759`, `MERGE_RULE=after-commit-2`, `merge-v13.sh` (5.8): index-free union tree, docs-only checks, path guard over main's paths, no gated step, fast-forward, backup after | `git merge --no-ff` in the worktree; a gated step on the merge |''')
rep('''| N-21 | Step e's failure messages | recorded as INFO, never compared (2.7) | a STOP by default with a session switch (the draft) |''',
    '''| N-21 | Step e's failure messages | recorded as INFO, never compared (2.7) | a STOP by default with a session switch (the draft) |
| N-23 | Docs-only commits between a step's commit and its previous gated commit (97a's merge and R1) | `docs_hops`: first parents, each docs-only, a merge only the recorded one, at most 3, each logged (1.2 item 8) | requiring every commit (the merge, R1) to be gated before 3a can be compared (the merge takes no gated step by 97a's question) |
| N-24 | 93a's list form and where it is read | a 7-column one-row list (design 9.1's five plus commit and message), checked exactly, read by `check-step-v13.py` and `run-step-v13.sh`, not by `mk-admit-v13.py` (2.5 item 6) | the 5-column row in `admit-v13.tsv` (it cannot say "commit 1 only" or "a SyntaxError") |
| N-25 | The 12-08 file "before the merge" | ancestry (not containing `MERGE_MAIN`) and the commit's id among `MERGE_BEFORE_IDS` (1.2 item 5) | ancestry alone (a 3a made without the merge would pass) |
| N-26 | A B-1 probe row with no manifest reading under 99a | a STOP (2.6 item 3) | ignoring it (it would be read against nothing) |''')
rep('''Lost and **not** decided here (they would change what a step compares, so they are the owner's): v12's previous-commit
rule (Q-155-55), the exact e-step subset strings if the counts do not reproduce (NEXT_Q (e-step populations)), a reference that does not
reproduce the merged answers (NEXT_Q (reference)), the gate after window 2 (Q-155-48), how step d reads the new B-1
probes (Q-155-56), how 89a's "snippets" reads (Q-155-51; `SNIPPETS_RULE`, strict default `dev-and-d`, 2.6), the work branch's
base and commit 2's merge (Q-155-54; `WORK_BASE_RULE` and `MERGE_RULE`, strict defaults, 5.8), a test failing at the reference (NEXT_Q (reference step b or
c)), new probes of K14's shapes and of dynamic functions (Q-155-52; NEXT_Q (dynamic functions) if one cannot be written),
a main that moved (NEXT_Q (main moved)).''',
    '''Lost and **not** decided here (they would change what a step compares, so they are the owner's): the exact e-step
subset strings if the counts do not reproduce (NEXT_Q (e-step populations)), a reference that does not reproduce the
merged answers (NEXT_Q (reference)), a test failing at the reference (NEXT_Q (reference step b or c)), a dynamic-function
probe that cannot be written (NEXT_Q (dynamic functions)), a main that moved (NEXT_Q (main moved)). Answered by the owner
and set in v13 (section 9): the previous-commit rule (98a), the gate after window 2 (91a), the B-1 probes' reading
(99a), 89a's snippets (94a), the work branch's base and commit 2's merge (97a), the K14 and dynamic-function probes
(95a), commit 1's step-c test (93a).''')

# --- 9 ----------------------------------------------------------------------------------------------------------------
i = s.index("## 9. Owner questions (not sent): one set, Q-155-48 to Q-155-56")
j = s.index("## 10. The v13 file set")
s = s[:i] + '''## 9. Owner questions Q-155-48 to Q-155-56: answered (91a to 99a), and what v13 now reads

The questions writer's set (`s155/questions-48/QUESTIONS.md`) was asked and answered, every question by its
recommended option, at or before 2026-12-11T10:27:57Z [RECORDS "Records after the loss", answers 91 to 99, session
record of 10:27:57Z]. NEXT_Q is Q-155-57. The pre-answer table is in `work/pre-rb1b/spec-v13.md`.

| Q | Answer | What v13 reads now | Where |
|---|---|---|---|
| Q-155-48 | 91a "v13's lock is the only lock" | `$LOGS/gate.lock` and the gate are the machine's only gated lock; PR-155-20's window-2 clauses spent | 4.2, N-2 |
| Q-155-49 | 92a "Recorded order, defects not re-made" | no v13 change: commits 1 and 1a are made, 1b and 1c are not (RB-5a's brief); `STEPC_90A_COMMITS` and `MERGE_BEFORE_IDS` keep their names, harmless for commits never made | 2.5 item 2 |
| Q-155-50 | 93a "Admit at 1, revise at 1a" | the dated one-row step-c list, commit 1 only | 2.5 item 6, N-24 |
| Q-155-51 | 94a "At step d as well" | `SNIPPETS_RULE=dev-and-d` | 2.6 |
| Q-155-52 | 95a "New probes, merged words only" | the `dynfn-` requirement kept; the probes are the session's, hashed before RB-4 | 2.6 item 4 |
| Q-155-53 | 96a "As drafted" | no v13 change (the path guard reads each commit's declared list) | 5.6 |
| Q-155-54 | 97a "Base 783e5759, merge after 2" | `WORK_BASE_RULE=ref-783e5759`, `MERGE_RULE=after-commit-2`, `merge-v13.sh`, the 12-08 rule, `docs_hops` | 0.3, 1.2 items 5 and 8, 5.8, N-20, N-23, N-25 |
| Q-155-55 | 98a "Admitted and predicted" | `PREV_RULE=admitted-and-predicted`, the allow file's form checked | 2.1, 2.2 |
| Q-155-56 | 99a "Against the manifest" | `B1PROBE_RULE=manifest`, moves recorded as INFO | 2.6 item 3, N-26 |

Conditional questions (no number until they fire; each then takes NEXT_Q, from Q-155-57; full texts in
`QUESTIONS.md` section 6): NEXT_Q (e-step populations), NEXT_Q (reference), NEXT_Q (reference step b or c), NEXT_Q
(dynamic functions), NEXT_Q (main moved; `merge-v13.sh` refuses when `refs/heads/main` is not `MERGE_MAIN`), NEXT_Q (step
c both failing, 90a). Carried unchanged by number: Q-155-7 (a move outside the list, a snippet move under 94a, a
previous-commit move not allowed under 98a, a B-1 probe DIFF under 99a), Q-155-8 (K6), Q-155-9 (a row the published model
cannot answer), Q-155-39 (DEVSTOP_Q) [REPLAN §1; RECORDS 90a].

''' + s[j:]

# --- 10 ---------------------------------------------------------------------------------------------------------------
rep('''`cleanup-v13.sh`, `selftest-v13.sh` with `selftest/fixtures/`, and `scripts-sha256-v13.txt`. Written with three more:''',
    '''`cleanup-v13.sh`, `merge-v13.sh` (5.8, answer 97a; RB-1b), `selftest-v13.sh` with `selftest/fixtures/`, and `scripts-sha256-v13.txt`. Written with three more:''')
rep('''`CONFINE_ROOTS`, and the variable `B1_SNIPPETS`.''',
    '''`CONFINE_ROOTS`, and the variable `B1_SNIPPETS`; by RB-1b (the answers), `MERGE_MAIN`, `MERGE_MAIN_REF`,
`MERGE_AFTER_ID`, `MERGE_BEFORE_IDS`, `MERGE_PREFIX`, `MERGE_ID_FILE`, `MERGE_DIR`, `DOCS_HOPS_MAX`, `STEPC_ADMIT_LIST`,
`STEPC_ADMIT_COMMIT` and `STEPC_ADMIT_KEY`, with `lib-v13.sh`'s `freeze_at` and `docs_hops`.''')
open(p, "w").write(s)
print("edited")
