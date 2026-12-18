# SJL-15.5 B-1 redo, v13: owner questions drafted (not sent)

Written 2026-12-11 by RB-1's fixer, on paper. Nothing here is asked yet, and nothing here is decided: each question is
the owner's, with the recommended option first. Numbers follow the records: NEXT_Q = Q-155-48 (RECORDS, "Records after
the loss", session record of 07:06:07Z). Q-155-48 and Q-155-49 are carried from spec-v13.md section 9 unchanged; Q-155-50
and Q-155-51 are new, from RB-1's reviews. The four unconditional questions go in one call before RB-3; NEXT_Q after
them is Q-155-52. A conditional question takes the next free number only when its case arises, so no number is spent
on a question never asked. Q-155-7, Q-155-8, Q-155-9 and Q-155-39 keep their numbers when they fire.

Until each is answered, v13 runs the strictest form, which cannot admit a move the owner might not:
`PREV_RULE=strict` (Q-155-48), `B1PROBE_RULE=strict` (Q-155-50), development snippets hashed before RB-4's first HELD
(Q-155-51). Each is a hashed constant or check of the v13 list; the session changes it from the owner's answer, makes
a new list and takes the self-test again (87a) before the step it governs.

## Unconditional

**Q-155-48 (blocks RB-5a, not RB-3 or RB-4).** As spec-v13.md section 9 drafts it: how v13 reads a move against the
previous commit. Options: **"Admitted and predicted (Recommended)"**; "Reference only"; "Admitted against the
reference". Blocks: every redone commit's gated steps (RB-5a onward).

**Q-155-49 (blocks RB-4).** As spec-v13.md section 9 drafts it: how PR-155-20 ("the machine's one lock", window 2's
orchestrator) reads in the redo. Options: **"v13's lock is the machine's one lock (Recommended)"**; "Ask again when
another window opens"; "Keep PR-155-20 literal". Blocks: RB-4 and every later gated step.

**Q-155-50 (blocks RB-5a, not RB-3 or RB-4).** "SJL-15.5 (Q-155-50): under your 89a, step d runs new B-1 probes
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

**Q-155-51 (blocks RB-5a, not RB-3 or RB-4).** "SJL-15.5 (Q-155-51): your 89a keeps at step d 'the engine vectors,
the bundle's probes and new B-1 probes and snippets written and hashed before any run'. The lost B-1 ran its snippets
only in the development checks (up to three per commit; the B-1c2r report's dev-check lines), never at step d, and a
later development check could carry snippets 'a brief lists as new' (devcmp's third substitution). v13 runs snippets in
the development checks only, and refuses any snippet set not in a cont list recorded before RB-4's first locked run, so
a snippet set written after RB-4 cannot run until you answer. Seen before writing: 89a's words, the recovered B-1c2r
report (its development checks) and the B-1c2s draft's decision 7, spec-v13.md sections 2.6 and 5.1-5.2. How should
the redo read 89a's 'snippets'?"
- **"Development checks only, hashed before RB-4 (Recommended)"**: snippets run in the development checks, as in the
  lost B-1, not at step d; every snippet set is written and hashed before RB-4 (89a's words, as 87a's paper designs
  allow); a set written later comes to you. v13 as it runs now.
- "Development checks only, each hashed before its first check": as above, but a set may be written after RB-4 if it
  is hashed before the development check that first runs it (re-checks after a fix can add snippets).
- "Also at step d": every snippet set, hashed before RB-4, also runs at each commit's step d and is compared there like
  the B-1 probes (Q-155-50's reading).
Blocks: every redone commit's development checks and step d (RB-5a onward).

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

**NEXT_Q, merge (new; fires only if Broiler.JS main has moved past 18345e2b when RB-5 reaches commit 2).** "SJL-15.5
(NEXT_Q): your 87a orders 'commit 2 with merge and R1'. The lost branch's merge 0c54e7f2 joined main (with B-0's
records) into a branch based at 783e5759; its parents are lost. The redo's branch starts at main 18345e2b, so while
main stays there no merge is needed (the session's reading). Main has now moved to <id> (<paths>). v13 commits only
single-parent gated objects. Seen before writing: <git log 18345e2b..main>. How should the redo take the merge?"
- **"A reviewed merge script, gated like a commit (Recommended)"**: the merge object is built index-free from the two
  parents, its tree checked against main's and the branch's, gated with every step (90a not applying: it names
  commits only), its path guard limited to main's paths, then fast-forwarded like a commit.
- "Re-base the redo on the new main before RB-5a" (every earlier redone commit re-taken).
- "No merge until B-3".
Blocks: commit 2's close (RB-5).

## Considered and not asked (the reviews named them; the fix follows a merged or recorded text)

- **Step e's failure messages.** v13 compares the status only, as spec-v13.md 2.7 states and the lost B-1's counts
  show (status moves only: "32 STOP lines" at e-annexb, RECOVERED report L155-157); a message move with an unchanged
  status is an INFO line. Comparing messages would be the new matter, and nobody asks for it.
- **Part C's rows.** v13 now holds each classified part C move to the rows the merged list names (predeclared.md 3.1:
  "a first diagnostic outside the line's candidates, is a stop"; 3.3's named rows; 3.5's raw and json variants;
  12-04b item 2's EE0162). That is the merged list's own text; reading the classes alone would have compared less.
