# SJL-15.5 B-1 redo, v13: owner questions (answered)

Written 2026-12-11 by RB-1's fixer, on paper; revised the same day by the v13 fixer after RB-1's and RB-2a's
verifiers, and again by the questions writer of the RB-1/RB-2a reconciliation (pre-edit copy
`work/pre-q/OWNER-QUESTIONS-v13.md`). **Marked answered the same day by RB-1b (the v13 updater)**; the text before
that is `work/pre-rb1b/OWNER-QUESTIONS-v13.md`. Revised by RB-1b's fixer (numbering, 92a's row, 99a's reading at the
reference); its pre-fix copy is `work/pre-fix-rb1b/OWNER-QUESTIONS-v13.md`.

**The set Q-155-48 to Q-155-56 (`s155/questions-48/QUESTIONS.md`) was asked and answered, every question by its
recommended option, at or before 2026-12-11T10:27:57Z** (RECORDS "Records after the loss", answers 91 to 99; session
record of 10:27:57Z). **Q-155-57 is drafted by RB-1b** (B-1 probes where node v22 departs from the edition;
`s155/rb2a/SESSION-RESPONSE-rb2a-draft.md`, section "Owner questions"), **not asked and not decided**; so NEXT_Q is
**Q-155-58**, and the conditional questions below take numbers from Q-155-58 when they fire. v13 now reads the answers
(spec-v13.md section 9); nothing here is open.

## Answered: what v13 reads now

| Q | Matter | Answer (recommended option) | v13 before | v13 now | Where |
|---|---|---|---|---|---|
| Q-155-48 | PR-155-20's lock in the redo | **91a** "v13's lock is the only lock": every gated run on the machine, of any repository, through v13's lock and gate while SJL-15.5 runs; PR-155-20's window-2 clauses spent | own lock and gate | the same lock and gate, now the machine's only gated lock | spec 4.2, N-2; `config-v13.sh` comment |
| Q-155-49 | the recorded defects of commits 1 to 1c | **92a** "Recorded order, defects not re-made": commit 1 carries V046's fix, the map, the compile-only extent; 1a 48d's revision; 1b, 1c not made; reading (o)'s warning stop applies from commit 1 | build warnings recorded, not compared | from commit 1 a build warning the reference's same step lacks stops the step (`check-step-v13.py warnings`, rc 10); a `commit-id.txt` naming 1b or 1c refused; `MERGE_BEFORE_IDS` `1 1a 2` [RB-1b fixer; RB-1b had read "no v13 change"] | spec 1.2 items 4, 5, 7; N-8, N-27 |
| Q-155-50 | commit 1's step-c test (48d) | **93a** "Admit at 1, revise at 1a": a dated one-row list, hashed before the reference run, admits exactly that SyntaxError failure at commit 1's step c; failing at 1a or later stops | no step-c admission | the step-c admission reading (`STEPC_ADMIT_LIST`, commit 1 only, its message `STEPC_ADMIT_MSG`, EE0075's text: the session's reading of "that SyntaxError failure", since the trx message holds no "SyntaxError"), checked by prestart before RB-4's lock, self-tested | spec 2.5 item 6, 4.4, N-24, N-29, N-30 |
| Q-155-51 | 89a's snippets at step d | **94a** "At step d as well" | `SNIPPETS_RULE=dev-and-d` | `SNIPPETS_RULE=dev-and-d` (now the answer) | spec 2.6 |
| Q-155-52 | new probes of K14's shapes and of dynamic functions | **95a** "New probes, merged words only": written by the session from the merged words alone, node v22's answers, hashed before RB-4, each expected not to move | the `dynfn-` requirement | the `dynfn-` requirement kept | spec 2.6 item 4 |
| Q-155-53 | paths outside the compiler folder | **96a** "As drafted" | - | no v13 change (the path guard reads each commit's declared list) | spec 5.6 |
| Q-155-54 | the branch's base and commit 2's merge | **97a** "Base 783e5759, merge after 2": main (docs only) merged after commit 2, R1 on top; the 12-08 file allowed absent before the merge | `WORK_BASE_RULE=pending`, `MERGE_RULE=refuse` | `WORK_BASE_RULE=ref-783e5759`, `MERGE_RULE=after-commit-2`, `merge-v13.sh` (no gated step), `freeze_at`, `docs_hops` (3a and 3b only, no step input touched), self-tested | spec 0.3, 1.2 items 5 and 8, 5.8 |
| Q-155-55 | a move against the previous commit | **98a** "Admitted and predicted" | `PREV_RULE=strict` | `PREV_RULE=admitted-and-predicted`; the allow file's form checked (`allow-check`) | spec 2.1, 2.2 |
| Q-155-56 | how step d reads the new B-1 probes | **99a** "Against the manifest" | `B1PROBE_RULE=strict` | `B1PROBE_RULE=manifest`; a matching move recorded (INFO), a DIFF or a missing reading a STOP; at the reference a DIFF recorded (`REFDIFF`, `FLAG`), not a STOP: the session's reading, brought to the owner before RB-5 | spec 2.6 item 3, N-28 |

## Conditional (a number only when the case arises, from NEXT_Q = Q-155-58; full texts in `QUESTIONS.md` section 6)

- **NEXT_Q, e-step populations** (RB-4's e-step populations or statuses differ from the recorded counts).
- **NEXT_Q, reference** (RB-4 does not reproduce an answer a merged dated file states at 783e5759).
- **NEXT_Q, reference step b or c** (a step-b or step-c test does not pass at RB-4).
- **NEXT_Q, dynamic functions**, narrowed by Q-155-52 (answered 95a, its first option): fires only if no probe reaching
  `SharedSyntaxBridge.CheckDynamicFunction` can be written from the merged words and hashed before RB-4 (step d refuses, 91).
- **NEXT_Q, main moved**, replacing the withdrawn "NEXT_Q, merge": fires only if main is no longer 18345e2b when RB-5
  reaches the merge point after commit 2 (97a); `merge-v13.sh` refuses then ("main moved"), and also when main changes
  a path outside `docs/`.
- **NEXT_Q, step c both failing** (90a: the timing test fails at both takings of a commit in its scope).
- **NEXT_Q, a B-1 probe that DIFFs at the reference** (drafted by RB-1b in `s155/rb2a/SESSION-RESPONSE-rb2a-draft.md`;
  fires when RB-4's step d records a `REFDIFF` for a probe that commit 1's design does not move; asked before RB-5a).

Q-155-7, Q-155-8, Q-155-9, Q-155-10 and Q-155-39 keep their numbers when they fire.

## Considered and not asked (the reviews named them; the fix follows a merged or recorded text)

- **Step e's failure messages.** v13 compares the status only, as spec-v13.md 2.7 states and the lost B-1's counts
  show (status moves only: "32 STOP lines" at e-annexb, RECOVERED report L155-157); a message move with an unchanged
  status is an INFO line. Comparing messages would be the new matter, and nobody asks for it.
- **Part C's rows.** v13 now holds each classified part C move to the rows the merged list names (predeclared.md 3.1:
  "a first diagnostic outside the line's candidates, is a stop"; 3.3's named rows; 3.5's raw and json variants;
  12-04b item 2's EE0162). That is the merged list's own text; reading the classes alone would have compared less.
