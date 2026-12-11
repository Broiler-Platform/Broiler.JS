# SESSION RESPONSE for B-1c2s: commit 3b retaken again over R2 under answer 83a (draft, for the session to accept, amend or reject)

Drafted 2026-12-10 from about 19:40Z by the B-1c2s writer, paper only: files read, read-only git in
`/home/user/js-sjl155`, `python3 -I` over my own scanner and readers and over the delta's builder, `patch` on scratch
copies, node v22 as the edition oracle; nothing built, tested, probed, run or launched; no gated script or lock touched;
nothing written outside `s155/b1c2s/`. Each decision is the session's [S] under the owner's standing direction of
2026-10-18 and states the alternative not taken. Points only the owner can settle are marked **OWNER-FACT** and are
not decided here; each owner question is drafted in full below, recommended option first.

**Inputs** (sha256 checked before use): `s155/b1c2r-run-report.md` `b4dd1ef92ca7c2ba6dd61eddca170e39031f5fa35b9e3f90cd18f21da5f9680b`
(read whole: implementer, three reviews, fixer's corrections A to G, verifier); `common-rules-1118.md`
`06eba644cb70022b37368c7107a72509b2afb4d379ca97a2b9400be73d081fb6` at this writing (read to its end: the B-1c2r close at
line 470, readings (vi) to (ix) at lines 473 to 476, answer 83 and 83a at lines 479 and 480); `s155/b1c2p/design-3b.md`
`a38f2d1f...`; `s155/b1c2r/design-3b-rev.md` `bcd71132...`; `s155/brief-b1c2r.md`
`526a4843c6049e6ab44a752a748055d81270ec6755d2f6c5ac892cfc6e7f8b48`; `s155/b1c2r/message-3b-r.txt` `fe7432ae...`;
`b1/c3b2/src` (15 OK against `src-at-start.sha256` `3a9ad049a72349fc682baacc81075fdf89e1a7825f3fbd160ef689a5e3cd2fdf`);
the e-step outputs of `ref/`, `b1/c2/`, `b1/c3a4/`, `b1/c3b2/`; `b1/dev/c3b2-dev1/` and `b1/c3b2/d/`; the judge's result
for this task with its files under `s155/b1c2s/work/judge/` and `s155/b1c2s/tools/`.

**Companions (this package, `s155/b1c2s/`, all in `MANIFEST.sha256`):** `annexb-cause.md` (the cause);
`design-3b-rev2.md` (section 18: the model read, the governing text, R-3b-8 rewritten, R-3b-12, 18.5's re-derived e-step
predictions, 18.6's predicted answers); `src-patch/` (`c3b3-over-c3b2-src.diff` `fff8cf66...`, `expected-after.sha256`
`93ef8982...`, `src-after.sha256` `34910471...`, `APPLY.txt` `53d7aec3...`); `snippets-c3b3/` with `snippets-c3b3.sha256`
`fcb6c3dc...` and `snippets-c3b3.expected-rows.tsv` `d8409579...`; `message-3b-s.txt` `df4ac23e...` with
`msgcheck-preview.txt`; `brief-c2s-delta.md` (31 edits over `brief-b1c2r.md`) with `preview/`.

**Binding readings applied:** 83a, `common-rules-1118.md` lines 479 and 480, verbatim (each line byte-equal to the rules
file's, for `grep -F -x`):

```text
Answer 83 (Q-155-7 at 3b's retake c3b2, asked about 2026-12-10T17:58Z and answered 2026-12-10T19:01:03Z, after s155/b1c2r-run-report.md b4dd1ef9 with its three reviews, fixer and verifier were seen; question as the fixer's redraft A summarised it)
83a. "Model read, retake (Recommended)" — a paper model read of the failing shape (the Script-level reference to the block function f after a global-level direct eval, and eval code's Annex B copy-out to the global binding, B.3.3.3), with every e-step prediction re-derived from its real population (e-class-neg included); a fix inside the compiler folder is reviewed and 3b is retaken with every check and gated step fresh; a fix outside the compiler folder comes back to the owner. 79a and 82a carry unchanged. Not taken: "Keep as regressions"; "Admit by row, dated".
```

And the session's readings at B-1c2r's close: (vi) the fixer's corrections A to G govern; (vii) the `probes-b1.txt`
header departure ratified, later briefs naming it among the allowed substitutions; (viii) the e-step "parse-side
negative" premise refuted, predictions re-derived from real populations; (ix) the v13 notes. 79a and 82a carry
unchanged. NEXT_Q = Q-155-43; Q-155-39 stays DEVSTOP_Q.

**Fixer's revision** (the same evening, after three reviews of this package: cause soundness; collateral and
predictions; patch, brief and records; each finding checked against the source; pre-fix texts under
`s155/b1c2s/work/pre-fix/`, the fixer's records under `s155/b1c2s/work/fixer/`): decision 1 and OWNER-FACT 3 no longer
call the stale entry the engine's (its origin is not established; R-3b-12 reworded); decisions 2, 6, 13 and 15 follow;
Q-155-43's history adds commit 2's step-c takings; the delta's Edit 17 allows `not asked`; the delta's head points to
design-3b-rev2.md 18.9 for its builder's and head's sums; `APPLY.txt` refuses an existing destination and any fuzz,
offset or reject report; c3b3-09's fields 2 and 3 are unpredicted. The patch and every prediction are unchanged.
`MANIFEST.sha256` covers this package as written, excluding `work/` (records, with their sums in design-3b-rev2.md 18.9);
the reviewers' scratch folders were removed and are not part of it.

## The order of the session's actions before B-1c2s is sent (launch condition 11 of the delta)

1. Record decisions 1 to 16 below (amended as the session chooses) in `common-rules-1118.md` as the B-1c2s launch
   decisions (11 (a)).
2. Accept `annexb-cause.md` and `design-3b-rev2.md` (decision 1), the patch with its sums (decision 2) and the c3b3
   snippets with their expected rows (decision 6); hash them, the ten snippet files and the records of `work/` the delta
   names into the cont list (11 (b), (e)).
3. Decide decision 10 (recommended: put Q-155-43 to the owner with the AskUserQuestion below before sending); record the
   answer verbatim in `common-rules-1118.md`; fill Q155_43_ANSWER from it and NEXT_Q as `Q-155-44` (or, not asked,
   Q155_43_ANSWER `not asked` and NEXT_Q `Q-155-43`) (11 (c)).
4. Accept `message-3b-s.txt` (decision 8) after re-running its four checks and the 79a `cmp` (11 (d)).
5. Apply the delta to `brief-b1c2r.md` with `apply_delta_n.py` (it must give the preview's sha256,
   `0fddd097886f3cc03feeb36e67c9a631649f536b46eaa191dfcfb5ef4bba0fc1`, before filling), fill the ten placeholders with a
   fill tool in `fill6.py`'s form that the session writes and hashes first, hash the delta, this response as accepted,
   the fill tool and the message into the cont list in one batch; record the cont list's sha256 (11 (e)).
6. Check 11 (f) (`b1/c3b3` and `b1/dev/c3b3-*` absent, `b1/c3b2` and `b1/dev/c3b2-dev1` as B-1c2r left them,
   `running-stages.txt` empty, the disk) and send.

## Decisions drafted

1. **The cause and the model read are accepted as written** [S]: `annexb-cause.md` and `design-3b-rev2.md` section 18
   (18.3's verbatim texts replace design-3b.md 3.1's `Global` rows, 3.2's fold sentence, 3.3's outer-binding sentence,
   section 5's second bullet, 8.3's e-step row and R-3b-8; R-3b-12 added; 17.1(c)'s e-step sentence withdrawn). The
   compiler's RS3 lowering is the trigger; the condition is the run-time lookup's stale `globalVars` entry (present at
   R2 [inference]), whose origin is not established: per the engine source it needs a second cell for the alias, from
   the compiler's construction or capture of the alias or from the engine (annexb-cause.md section 2 item 6, R-3b-12).
   Neither the fix nor the predictions depend on it. *Not taken:* reading the cause as the eval code's copy-out (the property it writes is right, 3a reads
   it, annexb-cause.md 4); reading it as the B-1c2r patch (M1, M5, M7 act only inside functions and under `with`).

2. **The fix is inside the compiler folder, so it is reviewed and 3b is retaken; no owner question for the fix** [S]
   (83a's words). The patch `src-patch/c3b3-over-c3b2-src.diff` changes two of the 15 declared files
   (`Syntax/FastCompiler.ModelFacts.cs`: `IsScriptAnnexBAliasName`; `Expressions/FastCompiler.VisitIdentifier.cs`:
   `GlobalAnswerHasStorage` at the three sites where `IsHostArgumentName` stood), 38 lines in, 10 out, no path added; it
   applies to a copy of `b1/c3b2/src` with no fuzz (`expected-after.sha256` 2 OK, `src-after.sha256` 15 OK). The retake's
   source is `b1/c3b2/src` plus this patch, applied by a hashed helper into `b1/c3b3/src` and pinned before D1.
   *Not taken:* the judge's trace 2 variant (`work/eval-copyout-fix/rs3-alias-storage.diff`, `45944baf`, a 16th path in
   `Statements/FastCompiler.VisitProgram.cs`: a path-guard and brief change); an `IsStrictMode` gate (a difference from
   3a for strict functions in a sloppy Script); lowering every `Global` read to `ResolveGlobalVarRead` (drops the proxy
   probe and the captured-binding last resort); any change for R-3b-12 (its location is not established; it is not
   needed for 3b; a fix found to lie outside the folder would go to the owner, 83a); applying the patch over `b1/c3b/src` with B-1c2r's patch re-applied (the pinned `b1/c3b2/src`
   already is that, at `3a9ad049`).

3. **NEXT_Q and numbering** [S]: Q-155-7 keeps its number (fired at c3b2, answered 83a; any later move is Q-155-7 again);
   Q-155-39 stays DEVSTOP_Q; Q-155-43 (NEXT_Q at B-1c2r's close, unused) is the step-c question of decision 10, put before
   sending; this launch's own new questions take NEXT_Q = `Q-155-44` (or `Q-155-43` where decision 10 is not taken).
   *Not taken:* keeping Q-155-43 for the conditional both-failing step-c question (it would leave the pre-launch question
   a later number than the questions it precedes).

4. **The launch** [S]: B-1c2s = 3b's second retake over R2 only; folder `b1/c3b3`, development checks
   `b1/dev/c3b3-dev1` to `-dev3`, fresh labels `a` to `e-class-neg`; `A3_PREV=b1/c3a4` with 3a's map; `A3_ALLOW` the frozen
   `b1/c3b/allow-prev.txt` (`8d9ab527...`) by absolute path (79a and 82a carry, 83a). *Not taken:* new labels in
   `b1/c3b2` (it holds the stopped retake's source, takings and records); a copy of the allow file (a file written after
   3b's runs were seen, for the same four keys).

5. **Scripts v12 unchanged; this launch's helpers** [S]: `c2s-lib.sh`, `c2s-prestart.sh` (its `live()` excluding the
   caller's own process tree, reading (ix)), `c2s-p0-reentry.sh`, `c3b3/tools/c2s-pathguard.sh` (each from its c2r
   counterpart with the named changes only), and new `c3b3/edits/apply-c3b3.sh` and `c2s-devcmp.py`, each hashed into
   the cont list and HASHCHECKed before its first use, a DEPARTURE line before any unhashed run. *Not taken:* v13 now
   (its notes wait; no change is unavoidable: the folder and labels are arguments, the snippet folder is passed as
   `B1_DEV_SNIPPETS`).

6. **The D1 snippets are the union of `b1/c3b/snippets` (36) and the ten c3b3 snippets** [S], made by the stage as
   `b1/c3b3/snippets/` with a 46-line manifest hashed before D1. The c3b3 snippets are the judge's eight (node v22 agrees
   with the commit 2 / 3a column in each) and two added here: c3b3-09 (DIAG: the alias read at Script level after the
   eval, field 1, a control; then from a second direct eval's code and from indirect eval code, fields 2 and 3, which the
   fix does not reach, unpredicted and recorded as R-3b-12's discriminator: 2:2:2 one cell, 2:2:1 a second registered
   cell [inference]) and c3b3-10 (`typeof` before the block function's evaluation and after
   the eval). *Not taken:* running the c3b3 snippets in a separate development run (one check per object); leaving them
   out (the fix's decisive controls would not run before the gated steps); dropping c3b3-09 (its fields 2 and 3 are
   unpredicted; as DIAG they record and decide nothing, and its field 1 is a control); a snippet for the latent update
   and `delete` shape (design-3b-rev2.md 18.4; the union is bound at 46 files, and the shape is 3a's lowering).

7. **The development comparison is against `b1/dev/c3b2-dev1`, with the predicted differences listed exactly**
   (design-3b-rev2.md 18.6) [S]: two substitutions only (the build-folder label `dev-c3b2-dev1` read as `dev-c3b3-dev<k>`
   in the snippet outputs; `probes-b1.txt` line 1's folder path, the header reading ratified as reading (vii)), the ten
   c3b3 snippet outputs read against their expected rows, nothing else normalised; any other difference is a stop to the
   session. The fix's controls are read first (c3b3-01, -06, -05, -04, -10, then -02, -03, -07, -08 and 3b-21), then
   M1's controls as at B-1c2r. *Not taken:* comparing with `c3b-dev1` (B-1c2r already proved c3b2-dev1 equal to it, and
   c3b2-dev1 is the nearer baseline); normalising more than the two named strings.

8. **The message `message-3b-s.txt` is accepted** [S] (`df4ac23eea94c66e7152b1b2f203f8cd0cbcca1842a5a6688d1fb03895dbc69b`):
   `message-3b-r.txt` (`fe7432ae`) with the RS1, RS2 and RS3 bullets and the "Left as they are" paragraph updated for the
   fix (a script's Annex B alias kept as the global object's property binding, as a host's argument names are; the
   engine record left as it is); four checks rc 0, its 79a line `cmp`-equal to line 447 and present once
   (`msgcheck-preview.txt`). *Not taken:* naming the engine residual by its scratch label (labels stay out of committed
   text); leaving the message unchanged (its RS3 bullet would state the opposite of the code).

9. **All seven gated steps fresh, e-class-neg included; the e-step predictions of design-3b-rev2.md 18.5 bound** [S]:
   e-eval-neg 694 rows, e-annexb-neg 2102 rows (the 16 back to passed) and e-class-neg 5924 rows, each equal row for row
   to 3a's and the reference's, list check rc 0. Any move at an e step is Q-155-7, whatever its direction (decision 12).
   *Not taken:* skipping e-class-neg again (reading (viii) and 83a: re-derived and taken); carrying the "parse-side"
   premise (refuted, reading (viii)).

10. **Step c at c3b3: put Q-155-43 to the owner before sending (Recommended)** [S]. How step c stands now: 75a governed
    3a's retakes (one rerun; both failing a stop; "75a is not extended to later commits", 80a); 80a governs 3b's retake
    ("if step c and its 35c rerun both fail again, it is a stop to the owner again"), read as standing for this retake
    too, since 83a retakes 3b "with every check and gated step fresh" and does not displace it; 81a reads a fail-then-pass
    taking as host timing but "This retake only; 3c and later keep the 35c and 73a stop": it named c3b2 and reaches
    neither c3b3 nor 3c. So for c3b3 the fail-then-pass case falls back to 35c and 73a (a stop to the owner after the
    rerun) unless the owner extends 81a. Only the owner can extend it (an owner's stop kept or dropped). **Recommended:**
    ask Q-155-43 now, as Q-155-41 was asked before B-1c2r, so a host-timing failure does not cost a third stop.
    *Alternatives not taken:* send without asking (the 35c and 73a stop applies to a fail-then-pass taking, at NEXT_Q =
    Q-155-43; cheaper now, costlier if the case occurs: commit 2 failed both takings at B-1 and passed its third after
    72a's measurement, step c failed then passed at B-1c1 and B-1c2, and passed at c3b2's first taking); read 81a as reaching every retake of 3b (the session would drop an owner's stop on words that say "this
    retake only").

11. **Both takings of step c failing at c3b3** [S]: a stop to the owner (80a's form) at NEXT_Q, drafted below with
    "Measure first" recommended, as at B-1c2r. *Not taken:* a session reading (the owner's stop stands).

12. **A move at any step outside the list and the allow file, an e step included, toward ones included, stops at
    Q-155-7** [S] (79a: "Any other 3b answer ... still stops at Q-155-7"; 82a; 83a carries both). None is predicted
    (design-3b-rev2.md 18.5 and 18.6). How a toward move no list admits is handled: it is not admitted by the stage or the
    session; Q-155-7 is drafted in its toward form below (recommended "Admit after the run", 79a's second option: a dated
    file, a new script version and a retake), the owner decides. *Not taken:* writing a dated admission before the run
    for a move not predicted (there is none to name); admitting a toward move at the session (a rule change).

13. **No probe of the dangling c3b2 object before the launch** [S]: running the c3b3 snippets on `e46d5f53` would turn
    their c3b2 column from [inference] into observation and could show whether the alias has one cell or two
    (c3b3-09's fields 2 and 3, R-3b-12), but it is a gated run outside this plan, the fix does not depend on it, and c3b3's D1 runs the same snippets
    on the fixed tree first. *Not taken:* the probe (the session's gated choice; it may still take it, outside B-1c2s,
    before sending).

14. **Process note recorded** [S]: the judge reports that one trace of this task ran `git cat-file -t` in
    `/home/user/broiler.js` and `/home/user/Broiler.VM`, outside the task's permitted read set. Nothing of its output is
    used in this package (the writer read only `/home/user/js-sjl155` and its objects, read-only). Recorded as that
    trace's departure; carry-forward 47. *Not taken:* discarding the trace's findings (its cause and its point about
    change (b) were re-checked against the source and stand on their own).

15. **Carry-forwards** [S]: 43 discharged at B-1c2r's stop (the fixer's correction E); new 44 (R-3b-12, for later work: its
    origin open), 45 (B-1c2r's departures and readings carried by name), 46 (`A3_PREV` for 3c is `b1/c3b3`;
    section 18 joins carry-forward 38's texts for B-1c2b), 47 (decision 14). The rest as the fixer's correction E lists
    them. *Not taken:* bulk marking (the B-1c2r review's finding).

16. **No rule change, no reading of data beyond (vi) to (ix), no fix outside the compiler folder** [S]: none is made or
    proposed here; R-3b-12 is recorded only.

## The predicted outcome (for the session's message to the launch)

D1 clean and DEVCMP EQUAL to `c3b2-dev1` under the two substitutions, the ten c3b3 snippets at their expected rows
(c3b3-01 `function:2:2` first); steps a, b, c (timing the host's) and d as c3b2's (79a's four rows as NOTEs, engine vectors
byte-equal); e-eval-neg, e-annexb-neg and e-class-neg with no move against 3a and the reference (e-annexb's 16 rows back
to passed); so **3b committed** over R2, its label map recorded for B-1c2b with `A3_PREV=b1/c3b3`. Evidence:
design-3b-rev2.md 18.5 and 18.6, `work/scan/predicted-e-steps-c3b3.tsv`.

## OWNER-FACTs (not decided here)

1. **Q-155-43: how a timing-only step-c failure whose 35c rerun passes is read at c3b3** (decision 10). Drafted below;
   the session decides whether to put it before sending (recommended).
2. **Any reading of a retake step or development-check result** after it is seen (Q-155-7, Q-155-39, NEXT_Q).
3. **R-3b-12**: its origin is not established and none is proposed; a fix found to lie outside the compiler folder is
   the owner's (83a).
4. **Whether 81a or 80a extends to 3c and later commits**: their words say they do not; changing that is the owner's.

## Drafted AskUserQuestion (Q-155-43; the one canonical text)

Facts for the session's message before the call: B-1c2r retook 3b as c3b2; its step c passed at the first taking
(18.115 s), and it stopped at step e-annexb-neg on 16 rows (Q-155-7), answered 83a; the paper model read found the
cause (RS3's lowering of a script's Annex B alias to the run-time lookup, which reads a stale `globalVars` entry) and a
two-file fix inside the compiler folder that adds no work to the timing test's source; 3b is to be retaken as c3b3 with
every check and gated step fresh. Seen before writing: `b1c2r-run-report.md` with its reviews, fixer and verifier;
`b1/c3b2/c/check-step.txt`; `b1/c3b/c/check-step.txt` and `b1/c3b/c-35c/check-step.txt` (B-1c2's 9.5x then pass);
`b1/c2/c/check-step.txt`, `b1/c2/c-r2/check-step.txt` and `b1/c2/c-3/check-step.txt` (commit 2 at `27d7db41`: 8.9x, 9.5x,
then a pass after 72a's measurement); `common-rules-1118.md` 72a, 73a, 75a, 80a, 81a, 83a. Evidence files: those, and `s155/b1c2s/design-3b-rev2.md` 18.6.

```json
{
  "questions": [
    {
      "header": "Q-155-43",
      "multiSelect": false,
      "question": "SJL-15.5 (Q-155-43): your answer 83a retakes commit 3b as c3b3 with every check and gated step fresh, after a reviewed two-file fix inside the compiler folder (a script's Annex B alias keeps its global-property binding instead of the run-time lookup; it adds no work to the timing test's source). Your answer 81a read a timing-only failure of ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount whose same-binary 35c rerun passes as host timing, so the retake continued; but it said 'This retake only; 3c and later keep the 35c and 73a stop', and it was given for c3b2. c3b3 is a further retake of 3b, which 81a's words do not reach, so under 35c and 73a such a taking would stop to you after the rerun. Both takings failing stays a stop to you (80a). History: commit 2 (27d7db41) failed at both takings at B-1 (8.9x, then 9.5x at its rerun), was read as host timing after a locked measurement (72a, 73a) and passed at its third taking; step c failed then passed at its rerun at B-1c1 (8.1x) and B-1c2 (9.5x), and passed at the first taking at c3a3, c3a4 and c3b2. Seen before writing: B-1c2r's report and step outputs, B-1c2's step c and rerun, commit 2's three step-c takings at B-1 with 72a and 73a, and the model read; no c3b3 run. How should a fail-then-pass taking of step c be read at c3b3?",
      "options": [
        {
          "label": "Extend 81a to this retake (Recommended)",
          "description": "Read as host timing, as 81a: both takings are reported with their times and ratio, the retake goes on to step d and the e steps, and 3b is committed if they are clean, its label map taking the passing rerun for step c. A failure at both takings still stops to you. This retake (c3b3) only; 3c and later keep the 35c and 73a stop. Cost: 3b may be committed with one failing timing taking on record."
        },
        {
          "label": "Keep the 35c and 73a stop",
          "description": "Any step-c failure at c3b3 stops to you after its one rerun, whatever the rerun shows, as at B-1c2. Cost: a host-timing failure would stop the retake a third time, with a further question and possibly a further retake."
        }
      ]
    }
  ]
}
```

Blocks: this launch's sending, where the session puts it (decision 10). What each answer does to the brief: either is
filled as Q155_43_ANSWER verbatim and NEXT_Q = `Q-155-44`; "Extend 81a" continues to step d on a passing rerun with
`c`->`c-35c` in 3b's label map; "Keep the stop" stops the launch after the rerun with its question at NEXT_Q.

## Conditional owner questions (drafted, not sent; the stage refines each with its evidence)

**NEXT_Q (conditional; both takings of c3b3's step c failing).** "SJL-15.5 (NEXT_Q): commit 3b's second retake c3b3
(candidate <id>, tree <tree>, over R2 b5869e9b; the source b1/c3b2/src with the reviewed fix of the model read your
answer 83a called for; its development checks equal to c3b2-dev1's but the predicted differences) failed
DeclarationDenseSourceTests.ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount at its step c at <ratio> against
the 8.0x bound (<ms> for 2000 declarations against <ms> for 500), and again at its same-binary 35c rerun at <ratio>.
Every other test <unmoved against the reference and 3a / its differences>; steps a and b <as 3a's / their differences>.
Under 80a this is a stop to you again. B-1c2's candidate failed at 9.5x and passed at its rerun; c3b2 passed at its first
taking (18.115 s). Seen before writing: b1/c3b3/c/check-step.txt and b1/c3b3/c-35c/check-step.txt, both takings' trx and
messages, gate.log load1 for both, running-stages.txt. How should step c be read?" Options: **"Measure first
(Recommended)"** (a 72a-form locked measurement of 3a `efc1ecee` against the candidate, this test only, nothing else on
the machine, its rule fixed before); "Host timing, retake step c again" (one more fresh taking of step c, then d and the
e steps); "Revise the bound" (a rule change). Evidence files: the two `check-step.txt`, both trx, `gate.log`. Blocks: 3b
and every later commit.

**NEXT_Q (conditional; a fail-then-pass taking where Q-155-43 was not asked or its answer keeps the stop).** In
Q-155-43's text above with the rerun's pass and both times stated; options **"Host timing, continue (Recommended)"**,
"Stop after the rerun". Evidence: as above. Blocks: 3b and every later commit.

**Q-155-7, away form (conditional; any away or neither move at c3b3 outside the list and the allow file, an e step
included).** "SJL-15.5 (Q-155-7): commit 3b's second retake c3b3 (candidate <id>, tree <tree>, over R2 b5869e9b; the
source b1/c3b2/src with the reviewed fix your answer 83a called for; its development checks equal to c3b2-dev1's but the
predicted differences) moved <n> rows away from the edition at <step>: <rows, by file and variant, each with the
reference's, commit 2's, 3a's and c3b2's status where read, and the failure message>. By direction: away <these>;
neither <none or these>; toward <79a's four rows, admitted; o01-o04 outside the list check; any other>. The model read
(design-3b-rev2.md 18.5) predicted no move at this step from its scan of the population. Seen before writing: <the
step's check-step.txt and test262.json, the same rows at ref/, b1/c2, b1/c3a4 and b1/c3b2 where taken, the test sources
from the pinned suite>. How should 3b proceed?" Options: **"A further model read in this commit, compared again
(Recommended)"**; "Keep them as regressions"; "Admit them by row in a dated rule file saying it was written after
SJL-15.5's scratch steps were seen". Precedent: answers 32, 33, 34 (a code fix each time), 83a. Blocks: 3b and every
later commit.

**Q-155-7, toward form (conditional; a toward move at c3b3 that no list or allow file admits, an e step included; none
predicted).** "SJL-15.5 (Q-155-7): commit 3b's second retake c3b3 (...) moved <n> rows toward the edition at <step>,
outside the hashed list, its dated companion lists and 3b's allow file: <rows, each with the reference's, commit 2's,
3a's, c3b2's (where read) and c3b3's answer, and the edition's>. No other move. The model read predicted none at this
step (design-3b-rev2.md 18.5). Under 79a any other 3b answer stops here. Seen before writing: <as the away form>. How
should these rows be read?" Options: **"Admit after the run (Recommended)"** (79a's second option: a dated text and
companion list stating they were written after SJL-15.5's scratch steps were seen, a new script version, and a retake);
"A further model read in this commit" (if the rows show a gap in the design); "Keep 3b blocked". Blocks: 3b and every
later commit.

**Q-155-39 (conditional; a development check not clean after the third)** keeps its text, read for c3b3
(`c3b3-dev1` to `c3b3-dev3`; "commit 3b" read "commit 3b's second retake c3b3, with the reviewed fix of
design-3b-rev2.md"). Blocks: 3b and every later commit.
