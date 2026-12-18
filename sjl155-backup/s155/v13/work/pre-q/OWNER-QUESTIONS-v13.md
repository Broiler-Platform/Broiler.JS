# SJL-15.5 B-1 redo, v13: owner questions drafted (not sent)

Written 2026-12-11 by RB-1's fixer, on paper; revised the same day by the v13 fixer after RB-1's and RB-2a's verifiers.
Nothing here is asked yet, and nothing here is decided: each question is the owner's, with the recommended option
first. Numbers follow the records: NEXT_Q = Q-155-48 (RECORDS, "Records after the loss", session record of 07:06:07Z).
Q-155-48 and Q-155-49 are carried from spec-v13.md section 9 unchanged.

**Numbers 50 and up are provisional.** RB-2a's package (`s155/rb2a/SESSION-RESPONSE-rb2a-draft.md`) also drafted a
Q-155-50 and a Q-155-51, so the numbers clash. The questions writer (`s155/questions-48/`) numbers every unconditional
question of both packages in one call; no v13 script carries these numbers (the constants are named instead). A
conditional question takes the next free number only when its case arises. Q-155-7, Q-155-8, Q-155-9 and Q-155-39 keep
their numbers when they fire.

Until each is answered, v13 runs the strict form of each owner-reserved constant (a hashed constant of the v13 list;
the session changes it from the owner's answer, makes a new list and takes the self-test again, 87a, before the step it
governs): `PREV_RULE=strict` (Q-155-48), `B1PROBE_RULE=strict` (the B-1 probe question below), `SNIPPETS_RULE=dev-and-d`
(89a's sentence read literally: snippets also at step d; see "Left to the questions writer"), `WORK_BASE_RULE=pending`
(no redone commit is gated until the base is answered) and `MERGE_RULE=refuse`.

## Unconditional

**Q-155-48 (blocks RB-5a, not RB-3 or RB-4).** As spec-v13.md section 9 drafts it: how v13 reads a move against the
previous commit. Options: **"Admitted and predicted (Recommended)"**; "Reference only"; "Admitted against the
reference". Blocks: every redone commit's gated steps (RB-5a onward).

**Q-155-49 (blocks RB-4).** As spec-v13.md section 9 drafts it: how PR-155-20 ("the machine's one lock", window 2's
orchestrator) reads in the redo. Options: **"v13's lock is the machine's one lock (Recommended)"**; "Ask again when
another window opens"; "Keep PR-155-20 literal". Blocks: RB-4 and every later gated step.

**Q-155-50, provisional number (blocks RB-5a, not RB-3 or RB-4).** "SJL-15.5 (Q-155-50): under your 89a, step d runs new B-1 probes
written and hashed before any run, each with the answer the commit's design expects. In the lost B-1, those probes'
moves were read against their expectations as MATCH/DIFF, 'toward, outside the list check' (carry-forward 25, kept and
applied at B-1c2r), so a designed move toward the specification never stopped a step. The redo's v13 drafted them as
rows like any other, so every designed move would be a STOP and come to you as Q-155-7; v13 keeps that strict form
until you answer. The predeclared list names no B-1 probe. Seen before writing: the reconstruction's carry-forward 25,
the recovered B-1c2r run report (its 'b1 probes: 12 MATCH' and o01-o04 lines), 89a, the predeclared list's section 6.
How should step d read the new B-1 probes?"
- **"Against their manifest, outside the list (Recommended)"**: each B-1 probe is read against the answer its manifest
  (hashed before RB-4) gives it, as MATCH or DIFF; a DIFF stops the step (a stop to you); a move against the reference
  or the previous commit that matches the manifest is recorded, not judged by the list (v12's form, carry-forward 25).
  v13: `B1PROBE_RULE=manifest`.
- "Every move a stop": a B-1 probe move against the reference or the previous commit stops the step whatever the
  manifest says; each designed move comes to you as Q-155-7. v13: `B1PROBE_RULE=strict` (the form v13 runs now).
- "Admitted when predicted": a move is admitted only when the commit's allow file names it (Q-155-48's form) and it
  matches the manifest; anything else stops.
Blocks: every redone commit's step d (RB-5a onward).

## Left to the questions writer (not drafted here; RB-1's verify, problems 3 and 4)

These two are owner-reserved and v13 does not decide them; the questions writer drafts them with RB-2a's questions.
What v13 does until the answer, and what each answer changes in v13:

- **How 89a's "snippets" reads.** 89a keeps at step d "the engine vectors, the bundle's probes and new B-1 probes and
  snippets written and hashed before any run"; the lost B-1 ran its snippets in the development checks only (the
  B-1c2r report's dev-check lines, RECOVERED report L111-127). The earlier draft of Q-155-51 is withdrawn: its default
  (development checks only) compared less, so it was not "the strictest form", and since it claimed not to block RB-4
  the reference step d would have been taken under the session's reading. v13 now: `SNIPPETS_RULE=dev-and-d` by default
  (step d requires `B1_SNIPPETS`, hashed before RB-4's first HELD, and compares each snippet's output as a row), so
  RB-4's step d is taken with the snippets and either answer applies afterwards without retaking it; `dev-only` is
  ready (step d runs and compares no snippets). The question should block RB-4's step d if the owner wants the
  reference taken under another reading; otherwise it blocks RB-5a.
- **The work branch's base and commit 2's merge.** 87a orders "commit 2 with merge and R1". The reviewed v13 read the
  base as main 18345e2b with no merge [S]; RB-2a's `design-2.md` section 3 reads that as "a departure from 87a's words,
  so the owner's" and plans a base at 783e5759 with a merge after commit 2. v13 now: `WORK_BASE_RULE=pending` (no
  `WORK_BASE`; every step with `A3_PREV=ref` is refused), values `main-18345e2b` and `ref-783e5759` ready;
  `MERGE_RULE=refuse` (no multi-parent object is committed; a merge, under either answer that needs one, needs its own
  reviewed script, gating and path guard before commit 2's close). Blocks: RB-5a's first gated step (the base); commit
  2's close (the merge). The earlier conditional "NEXT_Q, merge" below is folded into this question.

## Conditional (a number only when the case arises)

**NEXT_Q, e-step populations.** As spec-v13.md section 9 drafts it (fires if RB-4's e-step populations or statuses
differ from the recorded counts).

**NEXT_Q, reference.** As spec-v13.md section 9 drafts it (fires if RB-4 does not reproduce an answer a merged dated
file states at 783e5759: the EE0162 variants, the J000072/J001979 rows, the three syntax vectors, the e-step counts;
the 89 probes against probes/answers.tsv are information only, since that file records 6fda6ca4's answers).

**NEXT_Q, reference step b or c (new; fires if a step-b or step-c test does not pass at RB-4).** "SJL-15.5 (NEXT_Q):
at the redo's reference run (783e5759), <test> gave <outcome> at step <b|c>, and its one 35c rerun on the same binaries
gave <outcome> (<times and ratio for the timing test>). Every later commit is compared with this reference, so a
failing reference answer would read every passing commit as a move. Your 90a covers fail-then-pass takings of the
redo's commits 1 to 1c, 2, 3a and 3b, not the reference; 88a sends such a case to you under the merged 35c. Seen before
writing: <ref/<step> and its -35c folder>. How should the reference read this test?"
- **"Retake the reference step once more, then decide (Recommended)"**: RB-4's step is taken again in a fresh locked
  run; if the test passes, that taking is the reference and both earlier takings are reported; if it fails again, it
  comes back to you.
- "Take the rerun's answer as the reference" (the 35c rerun's rows, which v13 writes overlaid in <step>-35c).
- "Hold B-1".
Blocks: every commit's step b or c.

**NEXT_Q, dynamic functions (new; fires if the B-1 probe manifest cannot cover SharedSyntaxBridge.CheckDynamicFunction
before RB-4).** "SJL-15.5 (NEXT_Q): the 2026-12-04b dated file's item 4 makes 'dynamic functions unmoved' a check,
measured at B-1 by window 1's k04-dynfn probes, which your 89a drops. v13 requires the new B-1 probes to carry at least
one dynamic-function probe (Function(...) forms like k04's items 8 and 22) written and hashed before RB-4; <why it could
not>. How should the check be measured?" Options: **"Write the dynamic-function probes before RB-4 (Recommended)"**;
"Record the check as unmeasured under 89a"; "Hold B-1". Blocks: every commit's step d.

**NEXT_Q, merge.** Withdrawn: folded into the base-and-merge matter left to the questions writer (above).

## Considered and not asked (the reviews named them; the fix follows a merged or recorded text)

- **Step e's failure messages.** v13 compares the status only, as spec-v13.md 2.7 states and the lost B-1's counts
  show (status moves only: "32 STOP lines" at e-annexb, RECOVERED report L155-157); a message move with an unchanged
  status is an INFO line. Comparing messages would be the new matter, and nobody asks for it.
- **Part C's rows.** v13 now holds each classified part C move to the rows the merged list names (predeclared.md 3.1:
  "a first diagnostic outside the line's candidates, is a stop"; 3.3's named rows; 3.5's raw and json variants;
  12-04b item 2's EE0162). That is the merged list's own text; reading the classes alone would have compared less.
