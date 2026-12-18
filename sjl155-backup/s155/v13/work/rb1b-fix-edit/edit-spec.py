import sys
p = sys.argv[1]; s = open(p).read()
def rep(old, new):
    global s
    assert s.count(old) == 1, (s.count(old), old[:100]); s = s.replace(old, new)

rep('''(Those questions are now answered, 91a to 99a, and set in v13 by RB-1b; NEXT_Q = Q-155-57.)''',
'''(Those questions are now answered, 91a to 99a, and set in v13 by RB-1b. RB-1b also drafted Q-155-57, on the B-1 probes
where node v22 departs from the edition, in `rb2a/SESSION-RESPONSE-rb2a-draft.md`, not asked; so NEXT_Q = Q-155-58, and
the conditional questions of section 9 take numbers from Q-155-58 when they fire. RB-1b's fixer set the review findings
of RB-1b on 2026-12-11; its pre-fix text is `work/pre-fix-rb1b/spec-v13.md`.)''')

rep('''   and a stop to the owner [VM-REF lib-w2.sh L117-122; MERGED VM@731c0afc README L1350-1355 (35c)]. The build's
   warning lines are kept as `build-warnings.txt` (sorted, folder-normalised) [VM-REF lib-w2.sh L124].''',
'''   and a stop to the owner [VM-REF lib-w2.sh L117-122; MERGED VM@731c0afc README L1350-1355 (35c)]. The build's
   warning lines are kept as `build-warnings.txt` (sorted, folder-normalised) [VM-REF lib-w2.sh L124]. **Reading (o)'s
   warning stop, from commit 1** [RECORDS "Records after the loss", 92a: "reading (o)'s warning stop applies from commit
   1"; reading (o), `rb2a/design-1-1c.md` L94: "every A-3 step also fails on any new build warning against the
   reference"]: outside the reference, after the step's own check, `check-step-v13.py warnings` compares the step's
   `build-warnings.txt` with the reference's same step (`$REF/<step>`, at its `hashes.txt`), each line keyed with its
   `(line,col)` positions removed (a warning on a moved line is the same warning [NEW v13]); a warning the reference
   does not have is a `WARNSTOP` line, appended to `check-step.txt` with a last `SUMMARY ... rc=10` and `check-step.rc`
   10, and the step ends rc 10 (a stop, Q-155-7's family; before step c's timing rule, so 90a does not continue over
   it); one the reference has and the step lacks is an INFO line; `warnings-check.txt` records the comparison; a
   reference file missing or off its hashes is rc 4. At every step label of every commit, 1 onwards; the reference
   records and compares nothing; the development checks keep devcheck's "build warnings 0" (5.1).''')

rep('''   `MERGE_BEFORE_IDS` (`1 1a 1b 1c 2`; a development object, which has no id, by ancestry alone), while''',
'''   `MERGE_BEFORE_IDS` (`1 1a 2`: 1b and 1c are recorded as not made by 92a; a development object, which has no id, by
   ancestry alone), while''')

rep('''   must equal it (a free variable left from an earlier launch can no longer widen 90a). Refused: rc 2 or 91.''',
'''   must equal it (a free variable left from an earlier launch can no longer widen 90a). An id in `NOT_MADE_IDS`
   (`1b 1c`: 92a, "1b and 1c recorded as not made") is refused (rc 2) [RB-1b fixer]. Refused: rc 2 or 91.''')

rep('''   previous commit, or reach it along first parents through **docs-only commits** only (`lib-v13.sh` `docs_hops`: each
   changes nothing outside `docs/` against its first parent; a two-parent one must be the recorded merge, second parent
   `MERGE_MAIN`, `$MERGE_DIR/merge-id.txt` at HASHCHECK OK naming it; at most `DOCS_HOPS_MAX` = 3), each hop written to
   `env.txt` as a `docs-only hop` line; anything else is refused (rc 2, or 91 for a merge id not at its listed sum)''',
'''   previous commit, or reach it along first parents through **docs-only commits** only (`lib-v13.sh` `docs_hops`:
   only for a commit whose id is in `DOCS_HOP_IDS` (`3a 3b`: 87a's "commit 2 with merge and R1, 3a, R2, 3b" puts the
   merge and R1 before 3a and R2 before 3b; any other commit's parent must be its previous gated commit) [RB-1b fixer];
   each hop changes nothing outside `docs/` against its first parent and none of `STEP_INPUT_PATHS` (what a step reads
   from its tree under `docs/`: the step-a tool's folder, the probe harness `docs/evidence/sjl-15-001/probes`, the
   corrections tables and `inputs/closure-suites.txt`; main's `18345e2b` changes none of them, read-only `git diff` of
   2026-12-11) [RB-1b fixer]; a two-parent one must be the recorded merge, second parent `MERGE_MAIN`,
   `$MERGE_DIR/merge-id.txt` at HASHCHECK OK naming it; at most `DOCS_HOPS_MAX` = 3), each hop written to `env.txt` as a
   `docs-only hop` line; anything else is refused (rc 2, or 91 for a merge id not at its listed sum: `docs_hops` returns 2
   for it and run-step maps that to 91, as for the other hash refusals)''')

rep('''       `1 TAB c TAB <STEPC_ADMIT_KEY> TAB exact:['Passed'] TAB exact:['Failed'] TAB glob:<a pattern naming SyntaxError>
       TAB <the dated text and 93a>`, where `STEPC_ADMIT_KEY` is''',
'''       `1 TAB c TAB <STEPC_ADMIT_KEY> TAB exact:['Passed'] TAB exact:['Failed'] TAB <STEPC_ADMIT_MSG> TAB <the dated text
       and 93a>`, where `STEPC_ADMIT_MSG` is `glob:*'super' keyword unexpected here*` and `STEPC_ADMIT_KEY` is''')
rep('''       `STEPC_ADMIT_COMMIT` = `1` (both constants of `config-v13.sh`). Design 9.1's five columns gain the commit
       column, since the admission is commit 1's alone, and the message column, since it is a SyntaxError's alone.''',
'''       `STEPC_ADMIT_COMMIT` = `1` (constants of `config-v13.sh`). Design 9.1's five columns gain the commit
       column, since the admission is commit 1's alone, and the message column, since it is a SyntaxError's alone.
       **The message pattern** [RB-1b fixer; the session's reading of 93a's "that SyntaxError failure", read from code
       at `783e5759` by `git show`, not run]: the failure message step c reads is the trx's `ErrorInfo/Message`. The
       test calls `context.Eval(source)`; `JSContext.Eval` compiles through `CoreScript.Compile`, whose `catch
       (FastParseException)` throws `JSEngine.NewSyntaxError(ex.Message, ...)` (`CoreScript.cs` L109-111,
       `CoreScriptCoreExtensions.cs` L21-22), a `JSException` whose `Message` is the error object's `message` property
       alone (`JSException.cs` L54-69), so the CLR type's name and that text are what the test runner prints
       (`Broiler.JavaScript.Runtime.JSException : <text>` [inference: xunit's form]) and **the word "SyntaxError"
       is in neither**; the bridge renders EE0075's refusal (`super.property.outside-method`, the row the revision of
       2026-12-04b reads for this test) as `'super' keyword unexpected here` (`BridgeMessages.cs` L94-96), a text no
       other code of the engine renders. The pattern is that text, so it matches the SyntaxError 93a names and no
       other failure of the test; RB-1b's `glob:*SyntaxError*` would have matched no trx message, and the admission
       would never have applied. `stepc-admit-check` and `check` take `--stepc-admit-msg <STEPC_ADMIT_MSG>` and
       require the list's message field to be exactly it.''')

rep('''     INFO line naming its manifest reading ("recorded, not judged by the list"). `strict` stays for the self-test.''',
'''     INFO line naming its manifest reading ("recorded, not judged by the list"). `strict` stays for the self-test.
     **At the reference run (RB-4)** [RB-1b fixer; the session's reading of 99a, which the owner may overturn]: the
     reference is the basis every commit is compared on, not a step judged against the list, so a B-1 probe DIFF there
     is **recorded, not a STOP**: `check-step --reference` at step d reads `probes-b1.txt` and writes an INFO line per
     MATCH, a `REFDIFF` line per DIFF and per probe row with no reading, one `REFERENCE-B1PROBES d match=<m> diff=<n>
     noread=<k>` line, and a `FLAG` line when any DIFF or unread row is found; the session brings each flagged probe to
     the owner before RB-5 (the conditional question drafted in `rb2a/SESSION-RESPONSE-rb2a-draft.md` for a probe no
     redo design moves). At a commit's step d every DIFF stops (99a). The designs' probes of V046's kind, built to
     DIFF at the reference and MATCH from commit 1 (`rb2a/design-1-1c.md` 8.1 step d), rest on this reading.''')

rep('''  before the first `lock ref-* HELD` line of RB-4 in `gate.log` [NEW v13: makes 89a's "written and hashed before any
  run" mechanically checkable; proved from the recorded list, not from a batch header's text].''',
'''  before the first `lock ref-* HELD` line of RB-4 in `gate.log` [NEW v13: makes 89a's "written and hashed before any
  run" mechanically checkable; proved from the recorded list, not from a batch header's text]. Since that HELD line
  never changes once written, a set listed too late could never be mended; so `prestart-v13.sh` also refuses (91)
  every reference launch (label `ref-*`) **before the lock** unless `B1_PROBES` and `B1_SNIPPETS` (and
  `B1_DEV_SNIPPETS` when set) are folders whose `MANIFEST.sha256` is at HASHCHECK OK and checks (B1_PROBES listing
  `probes-b1.js` and `expected.tsv` with at least one `dynfn-` probe, each snippet folder naming every `.js` it holds),
  and 93a's step-c list is at HASHCHECK OK and of its form; launch then records the cont list before the lock, so each
  is in a list recorded by RB-4's first HELD (4.4) [RB-1b fixer].''')

rep('''  check-step runs in "reference mode": no comparison, only the row extraction and the population counts (2.7), written
  as `check-step.txt` with `REFERENCE <step> rows=<n> ...` and rc 0.''',
'''  check-step runs in "reference mode": no comparison, only the row extraction and the population counts (2.7), written
  as `check-step.txt` with `REFERENCE <step> rows=<n> ...` and rc 0. At step d it also reads the B-1 probes against
  their manifest and records each DIFF (`REFDIFF`, `REFERENCE-B1PROBES`, `FLAG`; 2.6 item 3, the session's reading of
  99a at the reference), which the session brings to the owner before RB-5. Each reference step also keeps its
  `build-warnings.txt`, the basis of reading (o)'s warning stop (1.2 item 4).''')

rep('''own scan, noted; with the step, `$BUILD/<label>` and `$SUITE` absent and (a, b, e) `/dev/shm` free at least the suite
floor (90) [NEW v13]; free disk and `/dev/shm`; the disk projection (4.6). Any failure: no launch.''',
'''own scan, noted; for a reference launch (label `ref-*`), RB-4's inputs hashed before the reference run: `B1_PROBES`,
`B1_SNIPPETS` (and `B1_DEV_SNIPPETS` when set) at HASHCHECK OK and checking, and 93a's step-c list at HASHCHECK OK and
of its form (91; 2.6 [RB-1b fixer]); with the step, `$BUILD/<label>` and `$SUITE` absent and (a, b, e) `/dev/shm` free
at least the suite floor (90) [NEW v13]; free disk and `/dev/shm`; the disk projection (4.6). Any failure: no launch.''')

rep('''hashed after RB-4's first HELD or not of its form, the 12-08 file absent at or after the merge |''',
'''hashed after RB-4's first HELD or not of its form, the 12-08 file absent at or after the merge, a docs-only hop's `merge-id.txt` not at its listed sum, RB-4's inputs not hashed or not of their form at a reference launch (prestart) |''')

rep('''and 1a's passing test against commit 1 stopped without and allowed with 98a's
   allow row (6t, 6t2, 6t3).''',
'''and 1a's passing test against commit 1 stopped without and allowed with 98a's
   allow row (6t, 6t2, 6t3). [RB-1b fixer:] the list's message is `STEPC_ADMIT_MSG` and the fixture trx message the
   form 2.5 item 6 reads from code (`JSException : 'super' keyword unexpected here`, no "SyntaxError"); the earlier
   `glob:*SyntaxError*` and a wildcard-only configured pattern refused (6t2); at the reference, a B-1 probe DIFF and an
   unread probe row recorded (rc 0, `REFDIFF`, the count line, `FLAG`), an all-MATCH reference with no `FLAG` (6u);
   `warnings`: a new warning a STOP (rc 10, `WARNSTOP`, a last `SUMMARY ... rc=10`, `check-step.rc` 10), the same
   warning on a moved line and a warning only the reference has passing (0), a reference file off its hashes refused
   (2) (6v).''')

rep('''    and commit 1's step c without the list or with the list off its listed sum (91) (16b, 16p-16r).''',
'''    and commit 1's step c without the list or with the list off its listed sum (91) (16b, 16p-16r). [RB-1b fixer:]
    `B1_SNIPPETS` listed after RB-4's first HELD (91, 16t); prestart at a reference launch refusing (91) without
    `B1_PROBES`, without `B1_SNIPPETS`, with a snippet manifest not in the cont list, with no `dynfn-` probe and
    without the step-c list, passing with all of them, and not asking them of a launch that is not the reference's
    (16s); a step-c list listed after RB-4's first HELD (91, 16u); a build warning the reference's step c lacks at
    commit 1's step c (10, the `WARNSTOP` line, the last `SUMMARY` rc 10, `warnings-check.txt` hashed; the reference
    compares none) (16v); a `commit-id.txt` naming 1b (2, 16x).''')

rep('''    (0), and a `merge-id.txt` off its listed sum (2).''',
'''    (0), and a `merge-id.txt` off its listed sum (91, a hash refusal [RB-1b fixer; it read 2]). [RB-1b fixer:] an R1
    that changes the probe harness under `docs/` (a step input) refused (2, 19p); a 1a over a docs-only commit
    refused (2: hops are 3a's and 3b's only, 19q).''')

rep('''| N-8 | "The e-step 35c warnings reference" (a v13 note whose text is lost, TRANSCRIPT L183) | read as: at the e steps a test verdict move is a list STOP, a runner failure (an `infrastructure` result included) takes the 35c rerun (B-1c2r departure 5, verified correct by its verifier); build warnings are recorded per step (`build-warnings.txt`) and not compared; devcheck counts them | treating warning changes as STOPs, or as NOTE lines (either would change what a step compares: owner's) |''',
'''| N-8 | "The e-step 35c warnings reference" (a v13 note whose text is lost, TRANSCRIPT L183) | read as: at the e steps a test verdict move is a list STOP, a runner failure (an `infrastructure` result included) takes the 35c rerun (B-1c2r departure 5, verified correct by its verifier); build warnings are recorded per step (`build-warnings.txt`); **answered for warnings by 92a** ("reading (o)'s warning stop applies from commit 1"): from commit 1 a warning the reference's same step lacks stops the step (1.2 item 4, N-27); devcheck counts them in the development checks | warning changes as NOTE lines (92a's words make them a stop) |''')
rep('''| N-23 | Docs-only commits between a step's commit and its previous gated commit (97a's merge and R1) | `docs_hops`: first parents, each docs-only, a merge only the recorded one, at most 3, each logged (1.2 item 8) | requiring every commit (the merge, R1) to be gated before 3a can be compared (the merge takes no gated step by 97a's question) |''',
'''| N-23 | Docs-only commits between a step's commit and its previous gated commit (97a's merge and R1) | `docs_hops`: for 3a and 3b only (`DOCS_HOP_IDS`, 87a's order), first parents, each docs-only and touching no step input (`STEP_INPUT_PATHS`), a merge only the recorded one, at most 3, each logged (1.2 item 8) [narrowed by RB-1b's fixer] | requiring every commit (the merge, R1) to be gated before 3a can be compared (the merge takes no gated step by 97a's question); a docs-only commit anywhere in the chain (wider than 87a's merge, R1, R2); a docs-only commit that moves what a step reads from its tree |''')
rep('''| N-24 | 93a's list form and where it is read | a 7-column one-row list (design 9.1's five plus commit and message), checked exactly, read by `check-step-v13.py` and `run-step-v13.sh`, not by `mk-admit-v13.py` (2.5 item 6) | the 5-column row in `admit-v13.tsv` (it cannot say "commit 1 only" or "a SyntaxError") |''',
'''| N-24 | 93a's list form and where it is read | a 7-column one-row list (design 9.1's five plus commit and message), checked exactly, its message exactly `STEPC_ADMIT_MSG` (EE0075's text, the SyntaxError's own; 2.5 item 6), read by `check-step-v13.py` and `run-step-v13.sh`, not by `mk-admit-v13.py` | the 5-column row in `admit-v13.tsv` (it cannot say "commit 1 only" or "a SyntaxError"); `glob:*SyntaxError*` (no trx message holds the word) |''')
rep('''| N-26 | A B-1 probe row with no manifest reading under 99a | a STOP (2.6 item 3) | ignoring it (it would be read against nothing) |''',
'''| N-26 | A B-1 probe row with no manifest reading under 99a | a STOP (2.6 item 3) | ignoring it (it would be read against nothing) |
| N-27 | Reading (o)'s warning stop under 92a [RB-1b fixer] | from commit 1, every step label: a warning the reference's same step lacks, keyed without its line and column, a STOP (rc 10) after the step's check, before step c's timing rule (1.2 item 4) | warnings recorded only (contradicts 92a); keying with the line (a moved line would stop); a required CLEAN devcheck as the only enforcement (procedural, not checked by run-step) |
| N-28 | A B-1 probe DIFF at the reference run [RB-1b fixer; the session's reading of 99a] | recorded (`REFDIFF`, `FLAG`), not a STOP; brought to the owner before RB-5 (2.6 item 3, 3) | a STOP at RB-4 (the probes built to DIFF there, of V046's kind, would stop the reference); reading nothing at the reference (a DIFF first seen at commit 1) |
| N-29 | 93a's message condition [RB-1b fixer] | `STEPC_ADMIT_MSG` = EE0075's text, read from code at 783e5759 (2.5 item 6) | `glob:*SyntaxError*` (the trx message never holds the word, so 93a's admission would never apply); reading the error's name from the stack (not in the trx's message, and the frames below the throw are not in a CLR stack) |
| N-30 | RB-4's inputs checked before the lock [RB-1b fixer] | prestart refuses a reference launch (label `ref-*`) unless `B1_PROBES`, `B1_SNIPPETS` (and `B1_DEV_SNIPPETS`) and 93a's list are hashed and of their form (4.4) | the after-the-fact checks alone (a set listed too late fails only at step d or commit 1's step c, and can never be mended since RB-4's first HELD line stays) |''')

rep('''record of 10:27:57Z]. NEXT_Q is Q-155-57. The pre-answer table is in `work/pre-rb1b/spec-v13.md`.''',
'''record of 10:27:57Z]. RB-1b drafted Q-155-57 (B-1 probes where node v22 departs from the edition;
`rb2a/SESSION-RESPONSE-rb2a-draft.md`, not asked), so NEXT_Q is Q-155-58. The pre-answer table is in
`work/pre-rb1b/spec-v13.md`; RB-1b's in `work/pre-fix-rb1b/spec-v13.md`.''')
rep('''| Q-155-49 | 92a "Recorded order, defects not re-made" | no v13 change: commits 1 and 1a are made, 1b and 1c are not (RB-5a's brief); `STEPC_90A_COMMITS` and `MERGE_BEFORE_IDS` keep their names, harmless for commits never made | 2.5 item 2 |''',
'''| Q-155-49 | 92a "Recorded order, defects not re-made" | reading (o)'s warning stop from commit 1: a build warning the reference's same step lacks stops the step (`check-step-v13.py warnings`); 1b and 1c not made: `NOT_MADE_IDS` refused, `MERGE_BEFORE_IDS` `1 1a 2`; `STEPC_90A_COMMITS` keeps 90a's words (1b, 1c refused before it is read) [RB-1b fixer; RB-1b read "no v13 change"] | 1.2 items 4, 5, 7; 2.5 item 2; N-8, N-27 |''')
rep('''| Q-155-50 | 93a "Admit at 1, revise at 1a" | the dated one-row step-c list, commit 1 only | 2.5 item 6, N-24 |''',
'''| Q-155-50 | 93a "Admit at 1, revise at 1a" | the dated one-row step-c list, commit 1 only, its message `STEPC_ADMIT_MSG` (EE0075's text; the session's reading); prestart checks it before RB-4's lock | 2.5 item 6, 4.4, N-24, N-29, N-30 |''')
rep('''| Q-155-54 | 97a "Base 783e5759, merge after 2" | `WORK_BASE_RULE=ref-783e5759`, `MERGE_RULE=after-commit-2`, `merge-v13.sh`, the 12-08 rule, `docs_hops` | 0.3, 1.2 items 5 and 8, 5.8, N-20, N-23, N-25 |''',
'''| Q-155-54 | 97a "Base 783e5759, merge after 2" | `WORK_BASE_RULE=ref-783e5759`, `MERGE_RULE=after-commit-2`, `merge-v13.sh`, the 12-08 rule, `docs_hops` (3a and 3b only, no step input touched; a merge id off its sum 91) | 0.3, 1.2 items 5 and 8, 5.8, N-20, N-23, N-25 |''')
rep('''| Q-155-56 | 99a "Against the manifest" | `B1PROBE_RULE=manifest`, moves recorded as INFO | 2.6 item 3, N-26 |''',
'''| Q-155-56 | 99a "Against the manifest" | `B1PROBE_RULE=manifest`, moves recorded as INFO; at the reference a DIFF recorded (`REFDIFF`, `FLAG`), not a STOP (the session's reading) | 2.6 item 3, 3, N-26, N-28 |''')
rep('''Conditional questions (no number until they fire; each then takes NEXT_Q, from Q-155-57; full texts in''',
'''Conditional questions (no number until they fire; each then takes NEXT_Q, from Q-155-58; full texts in''')
rep('''c both failing, 90a). Carried unchanged by number:''',
'''c both failing, 90a), and RB-1b's NEXT_Q (a B-1 probe that DIFFs at the reference and that no redo design moves;
`rb2a/SESSION-RESPONSE-rb2a-draft.md`). Carried unchanged by number:''')
open(p, "w").write(s)
print("spec edited")
