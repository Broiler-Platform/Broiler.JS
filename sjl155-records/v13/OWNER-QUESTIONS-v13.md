# SJL-15.5 B-1 redo, v13: owner questions (final numbers; drafted, not sent)

Written 2026-12-11 by RB-1's fixer, on paper; revised the same day by the v13 fixer after RB-1's and RB-2a's
verifiers, and again by the questions writer of the RB-1/RB-2a reconciliation (pre-edit copy
`work/pre-q/OWNER-QUESTIONS-v13.md`). Nothing here is asked yet, and nothing here is decided.

**The questions are now one set for both packages: `s155/questions-48/QUESTIONS.md`**, numbered from NEXT_Q =
Q-155-48 (RECORDS, "Records after the loss", session record of 07:06:07Z) in the order they block work; NEXT_Q after
the set is Q-155-57. That file holds each question in full (text with its seen line, options with consequences,
recommended first, a Blocks line), the conditional questions and the AskUserQuestion calls. The provisional numbers this
file carried before (Q-155-48 to Q-155-50, and "left to the questions writer") are replaced as the table shows. No
v13 script's code carries a question number; `config-v13.sh` and `scripts/README.md` name them in comments and text
only.

## What v13 does until each answer (the strict form; a hashed constant of the v13 list)

The session changes a constant from the owner's answer, makes a new list and takes the self-test again (87a) before the
step it governs.

| Q | Matter | Was | v13 until answered | Other values / v13 change an answer needs | Blocks (first) |
|---|---|---|---|---|---|
| Q-155-48 | PR-155-20's lock in the redo | Q-155-49 | own lock and gate (spec 4.2, N-2) | none; "Keep PR-155-20 literal" stops every gated step | RB-3's dotnet smoke |
| Q-155-49 | the recorded defects of commits 1 to 1c | RB-2a's Q-155-51 | - | the commit list of RB-5a's brief | RB-2's acceptance of `design-1-1c.md` |
| Q-155-50 | commit 1's step-c test (48d) | RB-2a's Q-155-50 | no step-c admission (commit 1 stops at step c) | first option: a step-c admission reading in `mk-admit-v13.py` and `check-step-v13.py`, reviewed and self-tested before RB-4 | RB-3 |
| Q-155-51 | 89a's snippets at step d | "left to the questions writer" | `SNIPPETS_RULE=dev-and-d` | `dev-only` | RB-4's step d |
| Q-155-52 | new probes of K14's shapes and of dynamic functions | conditional "NEXT_Q, dynamic functions" (now narrowed) | B-1 probes must include a `dynfn-` probe (`DYNFN_PREFIX`) | second option: the requirement removed, self-tested before RB-4 | RB-4 (the B-1 probe manifest) |
| Q-155-53 | paths outside the compiler folder | RB-2a proposal | - | none in v13 (the path guard reads each commit's declared list) | RB-2's acceptance of `design-1-1c.md` |
| Q-155-54 | the branch's base and commit 2's merge | "left to the questions writer"; withdrawn "NEXT_Q, merge" | `WORK_BASE_RULE=pending` (every `A3_PREV=ref` step refused), `MERGE_RULE=refuse` | first option: `ref-783e5759`, the 12-08 frozen file allowed absent before the merge, a merge procedure (each reviewed and self-tested before use); second: `main-18345e2b` | RB-5a's first gated step |
| Q-155-55 | a move against the previous commit | Q-155-48 | `PREV_RULE=strict` | `admitted-predicted`, `reference-only`, `admitted` | RB-5a |
| Q-155-56 | how step d reads the new B-1 probes | Q-155-50 (provisional) | `B1PROBE_RULE=strict` | `manifest`; the third option is not implemented (written and self-tested before RB-5a if taken) | RB-5a |

## Conditional (a number only when the case arises; full texts in `QUESTIONS.md` section 6)

- **NEXT_Q, e-step populations** (RB-4's e-step populations or statuses differ from the recorded counts).
- **NEXT_Q, reference** (RB-4 does not reproduce an answer a merged dated file states at 783e5759).
- **NEXT_Q, reference step b or c** (a step-b or step-c test does not pass at RB-4).
- **NEXT_Q, dynamic functions**, narrowed by Q-155-52: fires only if Q-155-52's first or third option is taken and no
  probe reaching `SharedSyntaxBridge.CheckDynamicFunction` can be written and hashed before RB-4 (step d refuses, 91).
- **NEXT_Q, main moved**, replacing the withdrawn "NEXT_Q, merge": fires only if main is no longer 18345e2b when RB-5
  reaches the merge point (Q-155-54's first option) or R1 (its second).
- **NEXT_Q, step c both failing** (90a: the timing test fails at both takings of a commit in its scope).

Q-155-7, Q-155-8, Q-155-9, Q-155-10 and Q-155-39 keep their numbers when they fire.

## Considered and not asked (the reviews named them; the fix follows a merged or recorded text)

- **Step e's failure messages.** v13 compares the status only, as spec-v13.md 2.7 states and the lost B-1's counts
  show (status moves only: "32 STOP lines" at e-annexb, RECOVERED report L155-157); a message move with an unchanged
  status is an INFO line. Comparing messages would be the new matter, and nobody asks for it.
- **Part C's rows.** v13 now holds each classified part C move to the rows the merged list names (predeclared.md 3.1:
  "a first diagnostic outside the line's candidates, is a stop"; 3.3's named rows; 3.5's raw and json variants;
  12-04b item 2's EE0162). That is the merged list's own text; reading the classes alone would have compared less.
