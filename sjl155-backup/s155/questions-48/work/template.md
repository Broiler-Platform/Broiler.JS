# SJL-15.5 B-1 redo: the owner questions Q-155-48 to Q-155-56 (one set; drafted 2026-12-11, not sent)

Written 2026-12-11 by the questions writer of the RB-1/RB-2a reconciliation, on paper: nothing was built, run, asked
or decided, and both repositories were read with read-only git only. It replaces the two packages' separate drafts
(RB-1's `s155/v13/OWNER-QUESTIONS-v13.md` with `spec-v13.md` section 9, and RB-2a's
`s155/rb2a/SESSION-RESPONSE-rb2a-draft.md` "Owner questions") with **one consistent set of unconditional questions**,
numbered from NEXT_Q = **Q-155-48** (records, "Records after the loss", session record of 2026-12-11T07:06:07Z) in the
order they block work. After the set, **NEXT_Q = Q-155-57**; each conditional question (section 6) takes the next free
number only when its case arises, so no number is spent on a question never asked. Q-155-7, Q-155-8, Q-155-9,
Q-155-10 and Q-155-39 keep their numbers when they fire. Every question is the owner's; the recommended option is
first. No text here names a model identifier or an e-mail address.

Inputs read: both packages as their fixers left them (`v13/MANIFEST.sha256` `1e4d0b97...`, `rb2a/MANIFEST.sha256`
`042c694c...`), both fixers' results, `rb1-report.md` and `rb2a-report.md` (the verifiers' problems), the records file
(answers 87a-90a at its end) and `b1-replan-draft.md` (sections 7 and 9: the stage order and the question form).

## 1. Order, and what blocks what

The stages are the re-plan's (section 7): RB-2 (the designs' review and acceptance, paper), RB-3 (the v13 self-test,
then the gated dotnet smoke of `spec-v13.md` 7.1), RB-4 (the reference runs at `783e5759`), RB-5a (commits 1 to 1c),
RB-5 (commit 2, its merge, R1). All three calls go together, before RB-3.

| # | Matter | Blocks (first) | Also blocks | Strict setting until answered | Call |
|---|---|---|---|---|---|
| Q-155-48 | PR-155-20's lock in the redo | **RB-3**'s gated smoke | RB-4 and every later gated step | nothing gated runs | 1 |
| Q-155-49 | the recorded defects of commits 1 to 1c | RB-2's acceptance of `design-1-1c.md` | RB-5a's commit list; RB-3 only through Q-155-50 (its third option makes Q-155-50 moot) | design written for its first option, others drafted | 1 |
| Q-155-50 | commit 1's step-c test (48d) | **RB-3** (first option: v13's step-c reading) | the dated text logged before RB-4; RB-5a's commit 1 step c | v13 admits no step-c test (commit 1 would stop) | 1 |
| Q-155-51 | 89a's snippets at step d | **RB-4**'s step d | every later step d | `SNIPPETS_RULE=dev-and-d` | 1 |
| Q-155-52 | new probes of K14's shapes and of dynamic functions | **RB-4** (the B-1 probe manifest is hashed before its first locked step) | RB-2a decision 9(e) | no B-1 probe manifest is hashed until answered (the session's hold; nothing in v13 enforces it); v13's `dynfn-` requirement stands meanwhile | 2 |
| Q-155-53 | paths outside the compiler folder | RB-2's acceptance of `design-1-1c.md` | RB-5a's commit 1 (path-guard list) | design written for its first option | 2 |
| Q-155-54 | the branch's base and commit 2's merge | **RB-5a**'s first gated step | commit 2's close (RB-5) | `WORK_BASE_RULE=pending`, `MERGE_RULE=refuse` | 2 |
| Q-155-55 | a move against the previous commit | **RB-5a** (every gated step) | the allow files RB-2 writes at acceptance | `PREV_RULE=strict` | 3 |
| Q-155-56 | how step d reads the new B-1 probes | **RB-5a** (every step d) | - | `B1PROBE_RULE=strict` | 3 |

**On 87a's order.** 87a has the designs "re-derived on paper and reviewed ... before any gated run". The review can
close on the designs as drafted, since each writes out the form of every option (`design-1-1c.md` sections 2, 3.1a,
6.2, 8.3; `design-2.md` 3.0); Q-155-49 and Q-155-53 therefore hold RB-2's acceptance and RB-5a, not RB-3's or RB-4's
runs. If the session reads 87a as requiring the accepted form before any gated run, both move into the RB-3 group,
and the order of the numbers is unchanged.

## 2. The numbers, old and new

| New | Was (RB-1, `s155/v13/`) | Was (RB-2a, `s155/rb2a/`) | Constant in v13 |
|---|---|---|---|
| Q-155-48 | Q-155-49 | Q-155-49 (citing RB-1's) | - (lock and gate, N-2) |
| Q-155-49 | - | Q-155-51 | - |
| Q-155-50 | - | Q-155-50 | - (step-c reading, to be added under its first option) |
| Q-155-51 | "left to the questions writer" (an earlier Q-155-51 draft withdrawn) | - | `SNIPPETS_RULE` |
| Q-155-52 | conditional "NEXT_Q, dynamic functions" (narrowed, section 6) | `design-2.md` 6.1 proposal, no number | `DYNFN_PREFIX` (requirement) |
| Q-155-53 | - | `design-1-1c.md` 3.1a proposal, no number (before: inside Q-155-51's text) | - |
| Q-155-54 | "left to the questions writer"; conditional "NEXT_Q, merge" (withdrawn) | `design-2.md` 3.0 and 6.2 proposal, no number | `WORK_BASE_RULE`, `MERGE_RULE` |
| Q-155-55 | Q-155-48 | Q-155-48 (citing RB-1's) | `PREV_RULE` |
| Q-155-56 | Q-155-50 (provisional) | - | `B1PROBE_RULE` |

The older drafts in `rb2a/facts-1-2.md` section 13 (its "Q-155-48" and "Q-155-49", RB-2a's first numbering of what
are now Q-155-50 and Q-155-49) and the note in `rb2a/code-map-1-2.md` (last line) are dated readings, kept as written;
`SESSION-RESPONSE-rb2a-draft.md` now says they are superseded by this set.

## 3. Merged, dropped and moot (with reasons)

- **Merged: the K14 probe plan and the dynamic-function probe** into Q-155-52. Both are new B-1 probes of a family
  that only window 1's dropped sets measured, and whether such probes stay clear of 89a's not-taken "Re-write the
  sets on paper" is one reading of 89a; one answer settles both. v13's conditional "NEXT_Q, dynamic functions" stays
  only for the case that a probe cannot be written (section 6).
- **Separated: the paths outside the compiler folder** from RB-2a's Q-155-51 (now Q-155-49) into Q-155-53, because
  Q-155-49's options gave the owner no way to decline those paths (RB-2a verifier's problem 4).
- **Absorbed: v13's conditional "NEXT_Q, merge"** (already withdrawn by the v13 fixer) into Q-155-54; the case of a
  main that moves after 18345e2b is kept as a narrower conditional under either route (section 6).
- **Dropped: RB-1's earlier snippets draft** (development checks only as default, said not to block RB-4); replaced by
  Q-155-51, whose recommended option is the stricter one and which blocks RB-4's step d.
- **Kept although it can become moot: Q-155-50.** It is moot only under Q-155-49's third option; under its first two
  options commit 1 still fails 48d's test, and its first option needs v13 work before RB-3, so it cannot wait.
- **Option-level mootness, stated in the options:** Q-155-56's third option needs Q-155-55's first; Q-155-54's second
  option makes the merge message and the merge procedure unused; Q-155-52's second option removes v13's
  dynamic-function-probe requirement and the conditional with it; RB-2a's decision 17 (allow-file rows) applies only
  under Q-155-55's first option.

## 4. The questions (full form)

{{BLOCKS}}

## 5. How the answers combine

**Q-155-49 with Q-155-50** (from `SESSION-RESPONSE-rb2a-draft.md`, numbers updated):

| Q-155-49 | Q-155-50 | Commits | Commit 1's step c |
|---|---|---|---|
| Recorded order, defects not re-made (rec.) | Admit at 1, revise at 1a (rec.) | 1, 1a, 2 | one admitted failure |
| Recorded order, defects not re-made | Revise it in commit 1 | 1, 2 (1a not made) | none |
| Recorded order, defects not re-made | Stop and ask at the run | 1, 1a, 2 | a stop to the owner (both takings failing, 90a) |
| Re-create each as recorded | any | 1, 1a, 1b, 1c, 2 | as Q-155-50 |
| One commit 1, then 2 | moot | 1, 2 | none |

**Q-155-49 with Q-155-53:** under Q-155-49's second option the indirect eval's extent is the lost 1b's
(`JSContext.cs`, a second `Eval` overload) whatever Q-155-53 says; Q-155-53 then governs the pieces' home and the
direct eval's records only, and its second and third options' "Engine unchanged" and "no engine ... file" do not hold
for commit 1b. Under Q-155-49's first option with Q-155-53's third ("Only recorded paths outside"), commit 1 cannot
carry the compile-only extent Q-155-49's first option names: the indirect eval's list is held through evaluation (1a's
extent, reading (n) given up), so the two answers together change a recorded reading, which is the owner's to do;
the design would then write commit 1 with 1a's extent (`design-1-1c.md` 3.1a, route (e2)). Q-155-53's question
states both combinations, and Q-155-49's second option names `JSContext.cs`.

**Q-155-55 with Q-155-56:** Q-155-56's third option uses Q-155-55's allow file; with Q-155-55's second or third option
it reads as "Every move a stop".

**Q-155-51 with Q-155-52:** independent. Snippet rows (Q-155-51) are compared like any row under either answer to
Q-155-56; B-1 probe rows (Q-155-52's probes included) are read as Q-155-56 says.

## 6. Conditional questions (no number until they fire; each then takes NEXT_Q)

**NEXT_Q, e-step populations** (fires only if RB-4's e-step populations or reference statuses differ from 694 rows
(660/34), 2102 (1999/99/4), 5924 (5144/747/33); from `spec-v13.md` section 9 as RB-1 drafted it). "SJL-15.5 (NEXT_Q):
the lost scripts' test262 subset filters for step e are not recorded; v13 took the merged words' trees
(language/eval-code, annexB, the class-elements trees) and checked them against the counts B-1's verifiers read at the
reference. At RB-4 <step> gave <counts>. Seen before writing: RB-4's test262.json files, run_test262.py's selection.
How should step e's population be fixed?"
- **"Filters giving the recorded counts (Recommended)"**: the session finds the filter that reproduces the recorded
  counts at the reference, files it in a dated note before any commit's step e, and takes RB-4's e steps again.
- "Keep the merged words' trees": take the new counts as the population, filed as such.
- "Hold for the owner's filter".
Blocks: every commit's step e.

**NEXT_Q, reference** (fires only if RB-4 does not reproduce an answer a merged dated file states at 783e5759: the
EE0162 variants, the J000072/J001979 rows, the three syntax vectors, the e-step counts; the 89 probes against
probes/answers.tsv are information only, since that file records 6fda6ca4's answers). "SJL-15.5 (NEXT_Q): the redo's
reference run at 783e5759 gives <row, answer> where the dated file of <date> records <answer> at the same commit. Seen
before writing: <step folders, the dated file's lines>. How should the reference be read?"
- **"Find the cause, retake RB-4 (Recommended)"**: an environment or tool difference is found and fixed on paper,
  reviewed, and RB-4 taken again.
- "Take the new answer as the reference" (a reading after a run was seen).
- "Hold B-1".
Blocks: every commit's gated steps.

**NEXT_Q, reference step b or c** (fires if a step-b or step-c test does not pass at RB-4; from
`OWNER-QUESTIONS-v13.md`). "SJL-15.5 (NEXT_Q): at the redo's reference run (783e5759), <test> gave <outcome> at step
<b|c>, and its one 35c rerun on the same binaries gave <outcome> (<times and ratio for the timing test>). Every later
commit is compared with this reference, so a failing reference answer would read every passing commit as a move. Your
90a covers fail-then-pass takings of the redo's commits 1 to 1c, 2, 3a and 3b, not the reference; 88a sends such a
case to you under the merged 35c. Seen before writing: <ref/<step> and its -35c folder>. How should the reference read
this test?"
- **"Retake the reference step once more, then decide (Recommended)"**: RB-4's step is taken again in a fresh locked
  run; if the test passes, that taking is the reference and both earlier takings are reported; if it fails again, it
  comes back to you.
- "Take the rerun's answer as the reference" (the 35c rerun's rows, which v13 writes overlaid in <step>-35c).
- "Hold B-1".
Blocks: every commit's step b or c.

**NEXT_Q, dynamic functions** (narrowed by Q-155-52: fires only if Q-155-52 is answered with its first or third option
and no probe that reaches `SharedSyntaxBridge.CheckDynamicFunction` can be written from the merged words and hashed
before RB-4; v13 then refuses step d, rc 91). "SJL-15.5 (NEXT_Q): under your answer to Q-155-52, the new B-1 probes
were to measure the 2026-12-04b dated file's item 4, 'dynamic functions unmoved' (the check
SharedSyntaxBridge.CheckDynamicFunction), by a probe written from the merged words alone; <why it could not>. Seen
before writing: <the drafted probes and the reason>. How should the check be measured?"
- **"Hold RB-4 for another measure you read first (Recommended)"**: the session drafts another way to reach the check
  (a probe form or a snippet), you read it before it is hashed, and RB-4 waits.
- "Record the check as unmeasured at step d under 89a" (compares less; v13's requirement is removed, self-tested
  before RB-4).
- "Hold B-1".
Blocks: RB-4's step d and every later step d.

**NEXT_Q, main moved** (replaces v13's withdrawn "NEXT_Q, merge"; fires only if Broiler.JS `main` is no longer
`18345e2b` when RB-5 reaches the merge point after commit 2 under Q-155-54's first option, or R1 under its second).
"SJL-15.5 (NEXT_Q): your answer to Q-155-54 placed the redo's branch <at 783e5759 with main merged after commit 2 | at
18345e2b with no merge>. Main has moved to <commit> (<what it adds, and whether outside docs/>). Seen before writing:
read-only git at Broiler.JS, <the diff summary>. What should the branch take?"
- **"Stay with 18345e2b for B-1 (Recommended)"**: under the first route the merge takes 18345e2b exactly (docs only);
  under the second no merge is made; the newer main is taken after B-1 by a question of its own.
- "Merge the newer main after commit 2": by the reviewed merge procedure; a change outside `docs/` makes the merge a
  gated step of its own (its procedure written, reviewed and self-tested first).
- "Hold B-1".
Blocks: commit 2's close and R1 (RB-5).

**NEXT_Q, step c both failing** (fires when, at a commit in 90a's scope, the timing test fails at both takings of step
c: `STEPC both-failed`, spec-v13.md 2.5 item 2; 90a sends it to the owner). "SJL-15.5 (NEXT_Q): at the redo's commit
<c>, ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount failed at both takings of step c (<wideMs>/<baselineMs>,
ratio <r>; rerun <...>). Your 90a sends this to you. Seen before writing: b1/<c>/c and c-35c, the design's step-c
note. How should it be read?"
- **"Find the cause on paper, then retake (Recommended)"**: the session looks for a design cause (a per-declaration
  scan) on paper, reviewed, and the commit's step c is taken again on the fixed candidate.
- "Order a third, measured taking" (72a's measurement procedure is lost; only you can order one, spec-v13.md 2.5
  item 5).
- "Hold B-1".
Blocks: that commit and every later one.

**Carried by number** (they keep their numbers when they fire): Q-155-7 (a move outside the list), Q-155-8 (K6),
Q-155-9 (a row the published model cannot answer), Q-155-10 (a rehearsal stop, as RB-2a's decision 2 lists it),
Q-155-39 (DEVSTOP_Q, after the third development check).

## 7. The AskUserQuestion calls

Three calls, at most four questions each, in number order; each question string is self-contained.

Call 1 (Q-155-48 to Q-155-51: RB-3 and RB-4):

```json
{{CALL1}}
```

Call 2 (Q-155-52 to Q-155-54: RB-4's probe manifest, then the commits' shape):

```json
{{CALL2}}
```

Call 3 (Q-155-55 and Q-155-56: how moves are read at RB-5a):

```json
{{CALL3}}
```

**Recording.** The session records each answer in the records file with its not-taken options, numbered as the
records' answer sequence continues (87a-90a gave one answer number per question; this set decides no numbering of
answers). It then sets v13's constants from them (`v13/scripts/README.md`, "Before RB-3", item 4), makes any v13 change
an answer calls for (Q-155-50's first option, Q-155-52's second, Q-155-54's first), makes a new v13 list and takes the
self-test (87a).

## 8. Files updated to the new numbers

Pre-edit copies are under each folder's `work/pre-q/`. No script's code changed: in `config-v13.sh` only comment
lines changed (checked by a line diff), and `bash -n` passes on it.

{{FILES}}

## 9. Reconciliation fixer's changes (2026-12-11, after the two reviews of this set and of the v13 fixes)

Pre-fix copies are under each folder's `work/pre-fix-recon/`; the edit scripts are
`s155/questions-48/work/edit_recon_qdata.py`, `edit_recon_template.py` and `edit_recon_rb2a.py`. Nothing gated ran; the
v13 self-test's fixture parts ran once, confined to `s155/v13/selftest/recon-harness/` (337 passed, 0 failed; moved
after the run to `s155/v13/work/recon-harness/`).

{{FIXFILES}}
