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

### Q-155-48: PR-155-20's lock in the redo

**Blocks:** RB-3's dotnet smoke (the first gated item, spec-v13.md 7.1; the self-test itself is not gated), RB-4 and every later gated step.

**Question (as asked):**

> SJL-15.5 (Q-155-48): decision PR-155-20 runs SJL-15.5's gated scratch steps 'only in window 2's idle gaps ... one at a time through the machine's one lock and launched by window 2's orchestrator'. Window 2's gate script and its lock lived in the lost scratch, and window 2's work is merged, so no idle gap, orchestrator or push-pending flag exists. The redo's scripts v13 have their own lock and idle gate (load and process checks, in window 2's form), and a stage file lists every gated stage. The first gated item is RB-3's dotnet smoke (after the self-test), then the reference run RB-4. Seen before writing: PR-155-20 and its 2026-12-08 note, answer 59c, Broiler.VM's committed gate logs, spec-v13.md 4.2 and 7.1. How should PR-155-20 read in the redo?

**Options** (recommended first; each with its consequence):

- **"v13 lock is the one lock (Recommended)"**: Every gated run on the machine, of any repository, goes through v13's lock and gate while SJL-15.5 runs; nothing else runs gated beside it. The decision's window-2 clauses are recorded as spent with window 2.
- "Ask again on another window": As above for now; if another bundle's gated work starts while SJL-15.5 runs, a new question comes to you before either runs.
- "Keep PR-155-20 literal": No gated step until a window-2-style orchestrator exists: RB-3's smoke, RB-4 and the rest of B-1 cannot proceed.

**Notes** (not part of the question):

- Was RB-1's Q-155-49 (spec-v13.md section 9). Reworded from RB-1's draft: the number, the sentence on RB-3's smoke and RB-4, the spec sections in the seen line and the stage file's description in the question; the first option now says 'nothing else runs gated beside it', the second and third say when a new question comes and what cannot proceed, and the labels are shorter. The Blocks line now names RB-3's smoke, which the v13 fixer made a gated item.
- v13 until answered: its own lock and gate (spec 4.2, N-2); nothing gated runs.

### Q-155-49: The recorded defects of commits 1 to 1c

**Blocks:** RB-2's acceptance of design-1-1c.md and the commit list of RB-5a's brief; RB-3 only through Q-155-50 (this question's third option makes Q-155-50 moot, so v13 then needs no step-c admission reading). Not RB-4's runs.

**Question (as asked):**

> SJL-15.5 (Q-155-49): A-3's commits 1a to 1c each fixed what the commit before had got wrong or left. 1a fixed V046, the indirect eval's missing caller records (reading (h)), and cut the retained parse to a map (reading (i), 'if commit 1a's comparison shows no move from it'); 1b narrowed 1a's caller list, held through evaluation, to the compile alone (reading (n)), which brought four ambiguous crefs (CS0419); 1c qualified them (reading (o), which also made any new build warning a stop). Under your 87a the redo re-derives commits 1 to 1c on paper, and its design can write commit 1 without those defects. A reading changed after runs were seen is yours, and so is how reading (i)'s condition reads with no 1a comparison. Seen before writing: the merged 2026-12-04b and 2026-12-05 dated files (readings (h), (i), (n), (o)), s155/rb2a/design-1-1c.md, facts-1-2.md and code-map-1-2.md, the code at Broiler.JS 18345e2b. Should the redo write the known defects again, so that each commit re-earns its recorded answers?

**Options** (recommended first; each with its consequence):

- **"Recorded order, defects not re-made (Recommended)"**: Order and purposes kept, but no commit writes a defect a later one is known to fix: commit 1 carries V046's fix, the map, the compile-only extent and no second Eval overload; 1a carries 48d's test revision; 1b and 1c are recorded as not made, with reasons, never made empty. Reading (i)'s condition is read at commit 1's own comparison with the reference; reading (o)'s warning stop applies from commit 1. Departs from 87a's 'commits 1 to 1c'.
- "Re-create each as recorded": Commit 1 with V046's defect and the whole parse retained; 1a fixes V046 with the list held through evaluation, adds the map and 48d's test (unless Q-155-50 moves it into commit 1); 1b narrows the extent by a second Eval overload in JSContext.cs (as the four crefs suggest), with four warnings; 1c qualifies the crefs. Every recorded answer is re-earned; two commits knowingly carry defects.
- "One commit 1, then 2": Commits 1a to 1c and 48d's revision fold into one commit 1, which then has no known step-c failure, so Q-155-50 is moot. Departs from 87a's 'commits 1 to 1c' and from 48d's 'in commit 1's follow-up'.

**Notes** (not part of the question):

- Was RB-2a's Q-155-51. The paths outside the compiler folder, which its text also carried, are now Q-155-53, a question of their own (RB-2a verifier's problem 4: these options gave no way to decline them).
- Under the first option, if commit 1's comparison shows a move the map explains, the stage stops (Q-155-7) and reading (i)'s alternative ('keep the retention and measure it at part J') comes to the owner (design-1-1c.md 3.4).

### Q-155-50: Commit 1's step-c test (48d)

**Blocks:** Under its first option: RB-3 (v13's `mk-admit-v13.py` and `check-step-v13.py` gain the step-c reading, reviewed and self-tested before RB-4) and the dated text and one-row list logged before RB-4 (design-1-1c.md 9.1). Under every option: RB-5a's commit 1 step c. Moot under Q-155-49's third option.

**Question (as asked):**

> SJL-15.5 (Q-155-50): at A-3, commit 1 was made first and gated after. Its step c failed one compiler test, PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype, whose program writes super.x inside a plain function-valued property (run: function () {...}), which the specification, and now the shared library, refuses at the parse. Your 48d revised the test 'in commit 1's follow-up' (commit 1a). The redo gates each candidate before committing it, so a redone commit 1 without the revision fails that test at both takings of step c, which 90a sends to you as a stop (a fail-then-pass would be read as host timing). Scripts v13 admit no step-c test today. Moot if commits 1 to 1c fold into one commit 1 (Q-155-49's third option). Seen before writing: the merged 2026-12-04b dated file (48d, item 5), s155/rb2a/design-1-1c.md, scripts v13's admission list, the test at Broiler.JS 18345e2b. How should the redone commit 1's step c treat that test?

**Options** (recommended first; each with its consequence):

- **"Admit at 1, revise at 1a (Recommended)"**: A dated text with a one-row list, hashed before the reference run, admits at commit 1's step c exactly that test failing with a SyntaxError at the parse; 1a revises it as 48d says. Other step-c results read as 90a reads them; that test failing at 1a or later stops. v13 gains a step-c admission reading, reviewed and self-tested at RB-3, before RB-4. Keeps 48d's words.
- "Revise it in commit 1": Commit 1 carries the revision, so its step c has no known failure; 1a then holds nothing and is not made (with Q-155-49's first option). No v13 change. Departs from 48d's 'in commit 1's follow-up'.
- "Stop and ask at the run": Nothing is filed now. Commit 1 fails that test at both takings, as predicted; RB-5a stops there and the case comes to you.

**Notes** (not part of the question):

- Was RB-2a's Q-155-50 (same number and options; the text is shortened, names v13's missing step-c admission and says when it is moot; the first label is shortened).

### Q-155-51: 89a's snippets at step d

**Blocks:** RB-4's step d (taken under the first option unless answered before it; the second, if answered after RB-4, drops the snippet rows from the comparisons without retaking it) and every later step d.

**Question (as asked):**

> SJL-15.5 (Q-155-51): your 89a keeps at step d 'the engine vectors, the bundle's probes and new B-1 probes and snippets written and hashed before any run'. The lost B-1 ran its snippets only in its development checks (the recovered B-1c2r report's dev-check lines), never at step d. Scripts v13 read 89a's words literally until you answer: the snippet set, hashed before RB-4's first locked step, runs at every step d, the reference run's (RB-4) included, and each snippet's output is a row compared like any other (a move outside the list stops). Unless you answer before RB-4, its step d is taken that way; a later 'development checks only' answer drops those rows from every comparison without retaking it. Seen before writing: 89a, the recovered B-1c2r run report (L111-127), spec-v13.md 2.6 and 5.1. How should 89a's 'snippets' read?

**Options** (recommended first; each with its consequence):

- **"At step d as well (Recommended)"**: Every snippet set hashed before RB-4 runs in the development checks and at each step d, the reference's included; each output is compared like any row, so a move outside the list stops: a snippet a commit is designed to move stops that step and comes to you as Q-155-7, since the list names no snippet. Compares more than the lost B-1 did. v13's current setting.
- "Development checks only": As the lost B-1: snippets run only in the ungated development checks and step d compares none. Compares less: a snippet's move shows only in a development check, never as a gated row a stop rests on.

**Notes** (not part of the question):

- New: neither package numbered it. RB-1's withdrawn draft (development checks only as the default, said not to block RB-4) compared less and would have taken RB-4's step d under the session's reading; RB-1's verifier, checks 5/6.
- v13: `SNIPPETS_RULE=dev-and-d` (first option) until answered; `dev-only` ready (second option).

### Q-155-52: New probes of K14's shapes and of dynamic functions

**Blocks:** The B-1 probe manifest, hashed before RB-4's first locked step (so RB-4); under the second option a v13 change self-tested before RB-4; RB-2a's decision 9(e) and design-2.md section 4's step d.

**Question (as asked):**

> SJL-15.5 (Q-155-52): your 89a drops window 1's probe sets from step d, keeps 'new B-1 probes and snippets written and hashed before any run', and did not take 'Re-write the sets on paper'. Two checks were measured at B-1 only by window 1's sets: K14's family (a block function named arguments in a non-arrow function, in an arrow with non-simple parameters, and its copy-out; 'no row', expected no move) and 2026-12-04b item 4's 'dynamic functions unmoved' (SharedSyntaxBridge.CheckDynamicFunction; window 1's k04-dynfn). The session proposes new probes of those shapes written from the merged words alone, with no window-1 name or text, each expected not to move. They check what the lost sets checked, so they may read as near the option not taken. Seen before writing: the predeclared list's sections 6 and 7, answers 32-34 and 48c, the 2026-12-04b dated file's item 4, s155/rb2a/design-2.md 6.1, spec-v13.md 2.6. How should step d cover these two checks?

**Options** (recommended first; each with its consequence):

- **"New probes, merged words only (Recommended)"**: The session writes K14-shaped and dynamic-function probes from the merged words alone, with node v22's answers, hashed with the other new B-1 probes before RB-4; each is expected not to move at any redo commit. v13's requirement of at least one dynamic-function probe stands.
- "No such probes at step d": Step d reaches these checks only through the vectors and the bundle's probes; 'dynamic functions unmoved' is recorded as unmeasured at step d under 89a, and v13's dynamic-function-probe requirement is removed (reviewed and self-tested before RB-4). Compares less.
- "Write them; you read first": As the first, but you read the probe list before it is hashed, and RB-4 waits for your reading.

**Notes** (not part of the question):

- Merges two drafts: design-2.md 6.1's K14 proposal (RB-2a's reconciliation fixer, no number) and the dynamic-function probe that spec-v13.md 2.6 item 4 requires (v13's conditional NEXT_Q, dynamic functions). The same reading of 89a's not-taken option governs both, so one answer settles both; the conditional stays only for the case that a probe cannot be written (section 6 below).
- K14's window-1 probes are 'q01, q02, q04; x02, x05-x08, y03, y04, y06; z01-z14' (predeclared list section 7); none of their names is used, and no surviving text of one is read. spec-v13.md 2.6 item 4 once cited k04's items 8 and 22 as examples of the dynamic-function forms; it now says the dynfn- probes are written from 12-04b item 4's merged words alone, never from window 1's k04 items, their names or their texts (reconciliation fixer).

### Q-155-53: Paths outside the compiler folder

**Blocks:** RB-2's acceptance of design-1-1c.md (sections 3.1, 3.3 and 10 are re-cut to the answer before the review closes) and RB-5a's commit 1 (its path-guard list).

**Question (as asked):**

> SJL-15.5 (Q-155-53): the re-plan makes a change outside the compiler folder yours. The redone commit 1 changes, with a record behind them, the parser facade's per-request model flag (PR-155-6, 48a) and moves the bridge's pieces out of Bridge/ (PR-155-5). With none: their home Broiler.JavaScript.Parser/SharedSyntax/; two internal engine members in JSContext.cs (CompileDirectEvalCodeAt carrying a direct eval's caller records; EvaluateIndirectEvalCode holding the indirect eval's empty list around its compile only, reading (n)); and JSGlobal.cs's eval calling the latter. The in-folder routes' costs are in the options. Under Q-155-49's second option, 1b's second Eval overload changes JSContext.cs whatever the route; under its first, the third route below gives up the compile-only extent it names. Seen before writing: PR-155-5, PR-155-6, 48a, readings (h), (n), (o), s155/rb2a/design-1-1c.md 3.1 and 3.1a, code-map-1-2.md D-1, the code at Broiler.JS 18345e2b. Which route should commit 1 take?

**Options** (recommended first; each with its consequence):

- **"As drafted (Recommended)"**: One home for the pieces in Parser/SharedSyntax/ (one message table; the three new texts reach P and K alike), the two engine members and JSGlobal.cs's call. Every recorded reading kept and no duplicated code; adds four unrecorded parser files and new internal engine surface.
- "In the folder where readings survive": The pieces copied into Compiler/Syntax/, the bridge keeping its copy and the three texts added to both (Bridge/BridgeMessages.cs changes); a compiler-held holder for the direct eval's records; a compiler copy of Eval's body for the indirect eval. Engine unchanged; JSGlobal.cs still changes; two copies to keep equal; keeps the bridge's copy, which may read as short of PR-155-5's 'out of Bridge/' (a reading, yours).
- "Only recorded paths outside": As the second, but the three texts in the compiler's copy only (P keeps 'Unexpected token {0}' for them) and the indirect eval's empty list held through evaluation from state the engine already holds: no engine, globals or new parser file, but reading (n) is given up (1a's extent), and the empty list may reach compiles that eval code starts while running, such as a Function constructor's body (not traced).

**Notes** (not part of the question):

- New as a question: design-1-1c.md 3.1a (RB-2a's reconciliation fixer) offered it without a number. Before, the paths sat in RB-2a's Q-155-51 text (now Q-155-49) with no option to decline them.
- Under Q-155-49's second option the indirect eval's extent follows the lost 1b's route through JSContext.cs (a second Eval overload) whatever this answer; this question then governs the pieces' home and the direct eval's records only.
- Route (e3) of design-1-1c.md 3.1a (a one-shot set by ValidateIndirectEval) is not offered: it leaks the list into a later compile on a code-cache hit, a known fault (RB-2a decision 5(b)). Mixed choices per path remain open to the owner's own answer ('Other').

### Q-155-54: The branch's base and commit 2's merge

**Blocks:** RB-5a's first gated step (v13's `WORK_BASE_RULE`; under the first option also the frozen-file allowance, self-tested before that step) and commit 2's close in RB-5 (the merge procedure, under the first option).

**Question (as asked):**

> SJL-15.5 (Q-155-54): your 87a orders 'commit 2 with merge and R1'. The lost branch started at A-2's base 783e5759, and main was merged in after commit 2 (merge 0c54e7f2). Main is now 18345e2b, which contains 783e5759 and differs from it only under docs/ (258 paths, B-0's records). The two paper drafts disagree: RB-2a's design took a base at 783e5759 with a merge after commit 2; RB-1's scripts v13 were written for a base at 18345e2b with no merge. v13 now gates no redone commit until this is answered, and makes no merge object. Seen before writing: 87a, the loss inventory's branch row, s155/rb2a/design-2.md 3.0, spec-v13.md 5.8, read-only git at Broiler.JS (783e5759 an ancestor of 18345e2b; the 2026-12-08 frozen file absent at 783e5759). Where should the redo's branch start, and is main merged?

**Options** (recommended first; each with its consequence):

- **"Base 783e5759, merge after 2 (Recommended)"**: As 87a's words and the lost branch: commit 1's parent tree is the reference's, so each comparison with the reference holds the redo's changes alone. Main is merged after commit 2 (docs only, no gated step), R1 over it. v13 first gains, reviewed and self-tested: the 2026-12-08 frozen file allowed absent before the merge, and a merge procedure.
- "18345e2b, no merge": v13 as written: each candidate carries B-0's docs and the 2026-12-08 frozen file; no merge object; 87a's 'with merge' read as met by containment. Each comparison with the reference also spans 258 docs paths, none of which a step reads from the candidate's tree (checked by read-only git: v13 takes the part-C tools and records under docs/ from a pinned commit, and no code outside docs/ reads these paths).

**Notes** (not part of the question):

- New as a question: spec-v13.md 5.8 and design-2.md 6.2 left it to the questions writer. It absorbs v13's withdrawn conditional 'NEXT_Q, merge'; the case of a main that moves is a narrower conditional (section 6).
- The first option is recommended because it follows 87a's words and the recorded branch shape, and keeps commit 1's parent tree equal to the reference's. A docs-read risk is not among its reasons: by read-only git (`git diff --name-status 783e5759 18345e2b`: 255 added, 3 modified, all 258 under docs/), none of the paths v13 reads from a candidate's own tree (the probe runner run_probes.sh with prelude.js and epilogue.js, closure-suites.txt, the parse-corpus tool's folder) is among them; the part-C tools (classify_c.py, codes-aid/), 41c's dated file and the lists, which are among them, v13 takes from PARTC_COMMIT by git show or git archive; and outside docs/ `git grep sjl-15-001 18345e2b` finds the bundle named only in comments, a generator script's text and conformance/vectors' notes, none reading these paths (reconciliation fixer). Its cost is two v13 changes, both on paper and self-tested before they are used.
- Under the second option the merge message (design-2.md 3.0) is not used and MERGE_RULE stays `refuse`.

### Q-155-55: A move against the previous commit (PREV_RULE)

**Blocks:** Every redone commit's gated steps (RB-5a onward); the allow files RB-2 writes at acceptance (RB-2a decision 17).

**Question (as asked):**

> SJL-15.5 (Q-155-55): every gated step compares the commit with the reference at 783e5759 and with the commit before it (the dated files of 2026-12-04b to 2026-12-06). How the lost scripts v12 told an allowed move against the previous commit from a stop is not recorded anywhere that survives: 3a's step d carried 132 'allowed' notes against commit 2 and 3b's carried four from 79a's allow file, but the rule that produced 3a's is lost. Against the reference nothing changes: a move outside the hashed list stops. Seen before writing: the B-1c2r run report (its step-d diff and correction C), the reconstruction's 79a and 82a, the merged predeclared list and dated files, spec-v13.md 2.1 and 2.2. How should v13 read a move against the previous commit?

**Options** (recommended first; each with its consequence):

- **"Admitted and predicted (Recommended)"**: Allowed only when its new answer is admitted against the reference and the commit's reviewed design predicted it, in the commit's allow file written before its first gated step (79a's form); anything else stops (Q-155-7). Strict; 87a requires the predictions, and this option files them as allow rows, written at RB-2's acceptance.
- "Reference only": Moves against the previous commit are recorded as notes and never stop; only the reference comparison decides. Fewer stops, but a commit can undo an earlier commit's admitted move unseen.
- "Admitted against the reference": Allowed whenever the new answer is admitted against the reference, with no allow file. Fewer files, but an unpredicted listed move passes.

**Notes** (not part of the question):

- Was RB-1's Q-155-48 (spec-v13.md section 9). The question is RB-1's but for the number and the seen line; the options are RB-1's, condensed, the first option's last sentence reworded to say how the predictions 87a requires are filed (as allow rows, at RB-2's acceptance).
- v13: `PREV_RULE=strict` until answered (every move against the previous commit a STOP); `admitted-predicted`, `reference-only`, `admitted` ready.

### Q-155-56: How step d reads the new B-1 probes

**Blocks:** Every redone commit's step d (RB-5a onward). Not RB-4's run: the reference only records the B-1 probe rows; how a move is read first arises at the first redone commit's step d.

**Question (as asked):**

> SJL-15.5 (Q-155-56): under your 89a, step d runs new B-1 probes written and hashed before any run, each with its expected answer (the edition's, from node v22) in a hashed manifest. In the lost B-1, those probes' moves were read against their expectations as MATCH/DIFF, 'toward, outside the list check' (carry-forward 25, kept and applied at B-1c2r), so a designed move toward the specification never stopped a step. The predeclared list names no B-1 probe. Scripts v13 read them strictly until you answer: every designed move would stop and come to you as Q-155-7. Seen before writing: the reconstruction's carry-forward 25, the recovered B-1c2r run report (its 'b1 probes: 12 MATCH' and o01-o04 lines), 89a, the predeclared list's section 6, spec-v13.md 2.6. How should step d read the new B-1 probes?

**Options** (recommended first; each with its consequence):

- **"Against the manifest (Recommended)"**: Each B-1 probe is read against its hashed expected answer as MATCH or DIFF; a DIFF stops the step; a move against the reference or the previous commit that matches the manifest is recorded, not judged by the list (v12's form, carry-forward 25).
- "Every move a stop": A B-1 probe move against the reference or the previous commit stops the step whatever the manifest says; each designed move comes to you as Q-155-7. v13's current setting.
- "Admitted when predicted": A move is admitted only when the commit's allow file names it and it matches the manifest; anything else stops. Needs Q-155-55's first option (the allow file); under its other options it reads as 'Every move a stop'.

**Notes** (not part of the question):

- Was RB-1's provisional Q-155-50 (OWNER-QUESTIONS-v13.md). Text tightened: 'each with the answer the commit's design expects' now reads 'its expected answer (the edition's, from node v22) in a hashed manifest', as RB-2a's decision 9 writes the probes.
- v13: `B1PROBE_RULE=strict` (second option) until answered; `manifest` (first option) ready. The third option is not implemented in v13; if taken, it is written, reviewed and self-tested before RB-5a.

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
{
  "questions": [
    {
      "header": "Q-155-48",
      "multiSelect": false,
      "question": "SJL-15.5 (Q-155-48): decision PR-155-20 runs SJL-15.5's gated scratch steps 'only in window 2's idle gaps ... one at a time through the machine's one lock and launched by window 2's orchestrator'. Window 2's gate script and its lock lived in the lost scratch, and window 2's work is merged, so no idle gap, orchestrator or push-pending flag exists. The redo's scripts v13 have their own lock and idle gate (load and process checks, in window 2's form), and a stage file lists every gated stage. The first gated item is RB-3's dotnet smoke (after the self-test), then the reference run RB-4. Seen before writing: PR-155-20 and its 2026-12-08 note, answer 59c, Broiler.VM's committed gate logs, spec-v13.md 4.2 and 7.1. How should PR-155-20 read in the redo?",
      "options": [
        {
          "label": "v13 lock is the one lock (Recommended)",
          "description": "Every gated run on the machine, of any repository, goes through v13's lock and gate while SJL-15.5 runs; nothing else runs gated beside it. The decision's window-2 clauses are recorded as spent with window 2."
        },
        {
          "label": "Ask again on another window",
          "description": "As above for now; if another bundle's gated work starts while SJL-15.5 runs, a new question comes to you before either runs."
        },
        {
          "label": "Keep PR-155-20 literal",
          "description": "No gated step until a window-2-style orchestrator exists: RB-3's smoke, RB-4 and the rest of B-1 cannot proceed."
        }
      ]
    },
    {
      "header": "Q-155-49",
      "multiSelect": false,
      "question": "SJL-15.5 (Q-155-49): A-3's commits 1a to 1c each fixed what the commit before had got wrong or left. 1a fixed V046, the indirect eval's missing caller records (reading (h)), and cut the retained parse to a map (reading (i), 'if commit 1a's comparison shows no move from it'); 1b narrowed 1a's caller list, held through evaluation, to the compile alone (reading (n)), which brought four ambiguous crefs (CS0419); 1c qualified them (reading (o), which also made any new build warning a stop). Under your 87a the redo re-derives commits 1 to 1c on paper, and its design can write commit 1 without those defects. A reading changed after runs were seen is yours, and so is how reading (i)'s condition reads with no 1a comparison. Seen before writing: the merged 2026-12-04b and 2026-12-05 dated files (readings (h), (i), (n), (o)), s155/rb2a/design-1-1c.md, facts-1-2.md and code-map-1-2.md, the code at Broiler.JS 18345e2b. Should the redo write the known defects again, so that each commit re-earns its recorded answers?",
      "options": [
        {
          "label": "Recorded order, defects not re-made (Recommended)",
          "description": "Order and purposes kept, but no commit writes a defect a later one is known to fix: commit 1 carries V046's fix, the map, the compile-only extent and no second Eval overload; 1a carries 48d's test revision; 1b and 1c are recorded as not made, with reasons, never made empty. Reading (i)'s condition is read at commit 1's own comparison with the reference; reading (o)'s warning stop applies from commit 1. Departs from 87a's 'commits 1 to 1c'."
        },
        {
          "label": "Re-create each as recorded",
          "description": "Commit 1 with V046's defect and the whole parse retained; 1a fixes V046 with the list held through evaluation, adds the map and 48d's test (unless Q-155-50 moves it into commit 1); 1b narrows the extent by a second Eval overload in JSContext.cs (as the four crefs suggest), with four warnings; 1c qualifies the crefs. Every recorded answer is re-earned; two commits knowingly carry defects."
        },
        {
          "label": "One commit 1, then 2",
          "description": "Commits 1a to 1c and 48d's revision fold into one commit 1, which then has no known step-c failure, so Q-155-50 is moot. Departs from 87a's 'commits 1 to 1c' and from 48d's 'in commit 1's follow-up'."
        }
      ]
    },
    {
      "header": "Q-155-50",
      "multiSelect": false,
      "question": "SJL-15.5 (Q-155-50): at A-3, commit 1 was made first and gated after. Its step c failed one compiler test, PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype, whose program writes super.x inside a plain function-valued property (run: function () {...}), which the specification, and now the shared library, refuses at the parse. Your 48d revised the test 'in commit 1's follow-up' (commit 1a). The redo gates each candidate before committing it, so a redone commit 1 without the revision fails that test at both takings of step c, which 90a sends to you as a stop (a fail-then-pass would be read as host timing). Scripts v13 admit no step-c test today. Moot if commits 1 to 1c fold into one commit 1 (Q-155-49's third option). Seen before writing: the merged 2026-12-04b dated file (48d, item 5), s155/rb2a/design-1-1c.md, scripts v13's admission list, the test at Broiler.JS 18345e2b. How should the redone commit 1's step c treat that test?",
      "options": [
        {
          "label": "Admit at 1, revise at 1a (Recommended)",
          "description": "A dated text with a one-row list, hashed before the reference run, admits at commit 1's step c exactly that test failing with a SyntaxError at the parse; 1a revises it as 48d says. Other step-c results read as 90a reads them; that test failing at 1a or later stops. v13 gains a step-c admission reading, reviewed and self-tested at RB-3, before RB-4. Keeps 48d's words."
        },
        {
          "label": "Revise it in commit 1",
          "description": "Commit 1 carries the revision, so its step c has no known failure; 1a then holds nothing and is not made (with Q-155-49's first option). No v13 change. Departs from 48d's 'in commit 1's follow-up'."
        },
        {
          "label": "Stop and ask at the run",
          "description": "Nothing is filed now. Commit 1 fails that test at both takings, as predicted; RB-5a stops there and the case comes to you."
        }
      ]
    },
    {
      "header": "Q-155-51",
      "multiSelect": false,
      "question": "SJL-15.5 (Q-155-51): your 89a keeps at step d 'the engine vectors, the bundle's probes and new B-1 probes and snippets written and hashed before any run'. The lost B-1 ran its snippets only in its development checks (the recovered B-1c2r report's dev-check lines), never at step d. Scripts v13 read 89a's words literally until you answer: the snippet set, hashed before RB-4's first locked step, runs at every step d, the reference run's (RB-4) included, and each snippet's output is a row compared like any other (a move outside the list stops). Unless you answer before RB-4, its step d is taken that way; a later 'development checks only' answer drops those rows from every comparison without retaking it. Seen before writing: 89a, the recovered B-1c2r run report (L111-127), spec-v13.md 2.6 and 5.1. How should 89a's 'snippets' read?",
      "options": [
        {
          "label": "At step d as well (Recommended)",
          "description": "Every snippet set hashed before RB-4 runs in the development checks and at each step d, the reference's included; each output is compared like any row, so a move outside the list stops: a snippet a commit is designed to move stops that step and comes to you as Q-155-7, since the list names no snippet. Compares more than the lost B-1 did. v13's current setting."
        },
        {
          "label": "Development checks only",
          "description": "As the lost B-1: snippets run only in the ungated development checks and step d compares none. Compares less: a snippet's move shows only in a development check, never as a gated row a stop rests on."
        }
      ]
    }
  ]
}
```

Call 2 (Q-155-52 to Q-155-54: RB-4's probe manifest, then the commits' shape):

```json
{
  "questions": [
    {
      "header": "Q-155-52",
      "multiSelect": false,
      "question": "SJL-15.5 (Q-155-52): your 89a drops window 1's probe sets from step d, keeps 'new B-1 probes and snippets written and hashed before any run', and did not take 'Re-write the sets on paper'. Two checks were measured at B-1 only by window 1's sets: K14's family (a block function named arguments in a non-arrow function, in an arrow with non-simple parameters, and its copy-out; 'no row', expected no move) and 2026-12-04b item 4's 'dynamic functions unmoved' (SharedSyntaxBridge.CheckDynamicFunction; window 1's k04-dynfn). The session proposes new probes of those shapes written from the merged words alone, with no window-1 name or text, each expected not to move. They check what the lost sets checked, so they may read as near the option not taken. Seen before writing: the predeclared list's sections 6 and 7, answers 32-34 and 48c, the 2026-12-04b dated file's item 4, s155/rb2a/design-2.md 6.1, spec-v13.md 2.6. How should step d cover these two checks?",
      "options": [
        {
          "label": "New probes, merged words only (Recommended)",
          "description": "The session writes K14-shaped and dynamic-function probes from the merged words alone, with node v22's answers, hashed with the other new B-1 probes before RB-4; each is expected not to move at any redo commit. v13's requirement of at least one dynamic-function probe stands."
        },
        {
          "label": "No such probes at step d",
          "description": "Step d reaches these checks only through the vectors and the bundle's probes; 'dynamic functions unmoved' is recorded as unmeasured at step d under 89a, and v13's dynamic-function-probe requirement is removed (reviewed and self-tested before RB-4). Compares less."
        },
        {
          "label": "Write them; you read first",
          "description": "As the first, but you read the probe list before it is hashed, and RB-4 waits for your reading."
        }
      ]
    },
    {
      "header": "Q-155-53",
      "multiSelect": false,
      "question": "SJL-15.5 (Q-155-53): the re-plan makes a change outside the compiler folder yours. The redone commit 1 changes, with a record behind them, the parser facade's per-request model flag (PR-155-6, 48a) and moves the bridge's pieces out of Bridge/ (PR-155-5). With none: their home Broiler.JavaScript.Parser/SharedSyntax/; two internal engine members in JSContext.cs (CompileDirectEvalCodeAt carrying a direct eval's caller records; EvaluateIndirectEvalCode holding the indirect eval's empty list around its compile only, reading (n)); and JSGlobal.cs's eval calling the latter. The in-folder routes' costs are in the options. Under Q-155-49's second option, 1b's second Eval overload changes JSContext.cs whatever the route; under its first, the third route below gives up the compile-only extent it names. Seen before writing: PR-155-5, PR-155-6, 48a, readings (h), (n), (o), s155/rb2a/design-1-1c.md 3.1 and 3.1a, code-map-1-2.md D-1, the code at Broiler.JS 18345e2b. Which route should commit 1 take?",
      "options": [
        {
          "label": "As drafted (Recommended)",
          "description": "One home for the pieces in Parser/SharedSyntax/ (one message table; the three new texts reach P and K alike), the two engine members and JSGlobal.cs's call. Every recorded reading kept and no duplicated code; adds four unrecorded parser files and new internal engine surface."
        },
        {
          "label": "In the folder where readings survive",
          "description": "The pieces copied into Compiler/Syntax/, the bridge keeping its copy and the three texts added to both (Bridge/BridgeMessages.cs changes); a compiler-held holder for the direct eval's records; a compiler copy of Eval's body for the indirect eval. Engine unchanged; JSGlobal.cs still changes; two copies to keep equal; keeps the bridge's copy, which may read as short of PR-155-5's 'out of Bridge/' (a reading, yours)."
        },
        {
          "label": "Only recorded paths outside",
          "description": "As the second, but the three texts in the compiler's copy only (P keeps 'Unexpected token {0}' for them) and the indirect eval's empty list held through evaluation from state the engine already holds: no engine, globals or new parser file, but reading (n) is given up (1a's extent), and the empty list may reach compiles that eval code starts while running, such as a Function constructor's body (not traced)."
        }
      ]
    },
    {
      "header": "Q-155-54",
      "multiSelect": false,
      "question": "SJL-15.5 (Q-155-54): your 87a orders 'commit 2 with merge and R1'. The lost branch started at A-2's base 783e5759, and main was merged in after commit 2 (merge 0c54e7f2). Main is now 18345e2b, which contains 783e5759 and differs from it only under docs/ (258 paths, B-0's records). The two paper drafts disagree: RB-2a's design took a base at 783e5759 with a merge after commit 2; RB-1's scripts v13 were written for a base at 18345e2b with no merge. v13 now gates no redone commit until this is answered, and makes no merge object. Seen before writing: 87a, the loss inventory's branch row, s155/rb2a/design-2.md 3.0, spec-v13.md 5.8, read-only git at Broiler.JS (783e5759 an ancestor of 18345e2b; the 2026-12-08 frozen file absent at 783e5759). Where should the redo's branch start, and is main merged?",
      "options": [
        {
          "label": "Base 783e5759, merge after 2 (Recommended)",
          "description": "As 87a's words and the lost branch: commit 1's parent tree is the reference's, so each comparison with the reference holds the redo's changes alone. Main is merged after commit 2 (docs only, no gated step), R1 over it. v13 first gains, reviewed and self-tested: the 2026-12-08 frozen file allowed absent before the merge, and a merge procedure."
        },
        {
          "label": "18345e2b, no merge",
          "description": "v13 as written: each candidate carries B-0's docs and the 2026-12-08 frozen file; no merge object; 87a's 'with merge' read as met by containment. Each comparison with the reference also spans 258 docs paths, none of which a step reads from the candidate's tree (checked by read-only git: v13 takes the part-C tools and records under docs/ from a pinned commit, and no code outside docs/ reads these paths)."
        }
      ]
    }
  ]
}
```

Call 3 (Q-155-55 and Q-155-56: how moves are read at RB-5a):

```json
{
  "questions": [
    {
      "header": "Q-155-55",
      "multiSelect": false,
      "question": "SJL-15.5 (Q-155-55): every gated step compares the commit with the reference at 783e5759 and with the commit before it (the dated files of 2026-12-04b to 2026-12-06). How the lost scripts v12 told an allowed move against the previous commit from a stop is not recorded anywhere that survives: 3a's step d carried 132 'allowed' notes against commit 2 and 3b's carried four from 79a's allow file, but the rule that produced 3a's is lost. Against the reference nothing changes: a move outside the hashed list stops. Seen before writing: the B-1c2r run report (its step-d diff and correction C), the reconstruction's 79a and 82a, the merged predeclared list and dated files, spec-v13.md 2.1 and 2.2. How should v13 read a move against the previous commit?",
      "options": [
        {
          "label": "Admitted and predicted (Recommended)",
          "description": "Allowed only when its new answer is admitted against the reference and the commit's reviewed design predicted it, in the commit's allow file written before its first gated step (79a's form); anything else stops (Q-155-7). Strict; 87a requires the predictions, and this option files them as allow rows, written at RB-2's acceptance."
        },
        {
          "label": "Reference only",
          "description": "Moves against the previous commit are recorded as notes and never stop; only the reference comparison decides. Fewer stops, but a commit can undo an earlier commit's admitted move unseen."
        },
        {
          "label": "Admitted against the reference",
          "description": "Allowed whenever the new answer is admitted against the reference, with no allow file. Fewer files, but an unpredicted listed move passes."
        }
      ]
    },
    {
      "header": "Q-155-56",
      "multiSelect": false,
      "question": "SJL-15.5 (Q-155-56): under your 89a, step d runs new B-1 probes written and hashed before any run, each with its expected answer (the edition's, from node v22) in a hashed manifest. In the lost B-1, those probes' moves were read against their expectations as MATCH/DIFF, 'toward, outside the list check' (carry-forward 25, kept and applied at B-1c2r), so a designed move toward the specification never stopped a step. The predeclared list names no B-1 probe. Scripts v13 read them strictly until you answer: every designed move would stop and come to you as Q-155-7. Seen before writing: the reconstruction's carry-forward 25, the recovered B-1c2r run report (its 'b1 probes: 12 MATCH' and o01-o04 lines), 89a, the predeclared list's section 6, spec-v13.md 2.6. How should step d read the new B-1 probes?",
      "options": [
        {
          "label": "Against the manifest (Recommended)",
          "description": "Each B-1 probe is read against its hashed expected answer as MATCH or DIFF; a DIFF stops the step; a move against the reference or the previous commit that matches the manifest is recorded, not judged by the list (v12's form, carry-forward 25)."
        },
        {
          "label": "Every move a stop",
          "description": "A B-1 probe move against the reference or the previous commit stops the step whatever the manifest says; each designed move comes to you as Q-155-7. v13's current setting."
        },
        {
          "label": "Admitted when predicted",
          "description": "A move is admitted only when the commit's allow file names it and it matches the manifest; anything else stops. Needs Q-155-55's first option (the allow file); under its other options it reads as 'Every move a stop'."
        }
      ]
    }
  ]
}
```

**Recording.** The session records each answer in the records file with its not-taken options, numbered as the
records' answer sequence continues (87a-90a gave one answer number per question; this set decides no numbering of
answers). It then sets v13's constants from them (`v13/scripts/README.md`, "Before RB-3", item 4), makes any v13 change
an answer calls for (Q-155-50's first option, Q-155-52's second, Q-155-54's first), makes a new v13 list and takes the
self-test (87a).

## 8. Files updated to the new numbers

Pre-edit copies are under each folder's `work/pre-q/`. No script's code changed: in `config-v13.sh` only comment
lines changed (checked by a line diff), and `bash -n` passes on it.

| File | What changed | Before (sha256) | After (sha256) |
|---|---|---|---|
| `s155/v13/OWNER-QUESTIONS-v13.md` | rewritten as a pointer to this file: per question, the v13 constant, its strict setting, what an answer changes, what it blocks; the conditionals by name; "Considered and not asked" kept | `9cd5b51c...` | `a2ee1fa7...` |
| `s155/v13/spec-v13.md` | numbers in 0.3, 2.1, 2.2, 2.6 (with a sentence on Q-155-52), 4.2, 5.8, section 8 and 10; section 9 replaced by a pointer with the number map; a revision note at the head | `3113ed6a...` | `93681836...` |
| `s155/v13/scripts/config-v13.sh` | comments only (lines 55-56, 65, 104-105, 107, 133); `bash -n` passes; with comments stripped the file equals its pre-edit copy | `1299cf35...` | `4c8d9505...` |
| `s155/v13/scripts/README.md` | the spec's new sum; numbers in "Before RB-3" item 4, the 2.1 row, R-18 and R-19 | `472c2e52...` | `def03b3b...` |
| `s155/v13/MANIFEST.sha256` | regenerated over the same 40 files (everything but `work/`); `sha256sum -c` OK | `1e4d0b97...` | `2ec92347...` |
| `s155/rb2a/SESSION-RESPONSE-rb2a-draft.md` | decisions 2, 4, 9(e), 11, 17; package table; "How the answers combine"; owner-questions section now a pointer; "Not done here"; mapping notes above the findings tables; a closing section "Renumbering by the questions writer" | `c47c0592...` | `f63e5c77...` |
| `s155/rb2a/design-1-1c.md` | sections 0, 2, 3.1a (the offer is now Q-155-53), 3.4, 3.7, 6.1 and 9 | `25603ad0...` | `4b573fbd...` |
| `s155/rb2a/design-2.md` | sections 0, 3.0 (also two stale v13 references: the reviewed config's `WORK_BASE`, now `WORK_BASE_RULE`; the withdrawn merge conditional, now NEXT_Q (main moved)), 4 and 6 | `4fde99e4...` | `81345598...` |
| `s155/rb2a/MANIFEST.sha256` | regenerated over the same six files; `sha256sum -c` OK | `042c694c...` | `ddc407d8...` |

Not changed: `rb2a/facts-1-2.md` and `rb2a/code-map-1-2.md` (dated readings; their old numbers are mapped in section 2
and in the session response), `rb2a/dated-2026-12-11-window1-lost.md` (it cites only Q-155-44 to Q-155-47 and
Q-155-7), and every v13 script other than `config-v13.sh`'s comments. RB-2a's verifier's quote checker
(`rb2a/verify/vq.py`, run with `python3 -I`) gives the same result before and after: 142 quotes byte-equal, and the two
CRLF quotes of `facts-1-2.md` that their tags declare. The v13 fixer's confined harness pass (309/0) was taken on the
earlier bytes of `config-v13.sh` and `README.md`; their code is unchanged, and RB-3 takes the self-test on the final
list in any case.

The edit scripts (exact replacements, each asserted to occur once) and the generator of this file are in
`s155/questions-48/work/` (`edit_v13.py`, `edit_spec.py`, `edit_rb2a_designs.py`, `edit_rb2a_response.py`,
`qdata.py`, `build.py`, `template.md`, `files.md`).


## 9. Reconciliation fixer's changes (2026-12-11, after the two reviews of this set and of the v13 fixes)

Pre-fix copies are under each folder's `work/pre-fix-recon/`; the edit scripts are
`s155/questions-48/work/edit_recon_qdata.py`, `edit_recon_template.py` and `edit_recon_rb2a.py`. Nothing gated ran; the
v13 self-test's fixture parts ran once, confined to `s155/v13/selftest/recon-harness/` (337 passed, 0 failed; moved
after the run to `s155/v13/work/recon-harness/`).

**Findings and outcomes.** Lens "v13 fixes" (V1-V9) and lens "questions" (Q1-Q13), in the reviews' order.

| # | Finding (short) | Outcome |
|---|---|---|
| V1 | `MODEL_RE` lost the space-separated and multi-part version forms | **fixed**: the vendor word with a version (space, hyphen or nothing; parts `.<n>`/`-<n>`), and a family word right after the vendor word, restored; `/tmp/<vendor>-0/` and `-1/` paths and the session trailer's key word still never match; the three records have 0 hits; self-test 12d3 (five forms, one path) and 14h2/14h3 added; spec 5.5, README R-16 |
| V2 | no self-test case for step d's snippet rows | **fixed**: section 6 cases `6s` (equal, changed under `dev-and-d` and `dev-only`, a snippet the reference lacks, an unknown rule, `--norm`); spec 7 item 6 |
| V3 | `--pa-blob` honoured in a real run | **fixed**: refused (`PA-BLOB-REFUSED`, rc 2, nothing written) unless `--ref` and `--out` both resolve under `$V13/selftest`; self-test 18m; spec 7 item 18, README R-22 |
| V4 | the smoke's environment leaves out `TMPDIR` | **fixed**: spec 7.1 adds `TMPDIR=$BUILD/smoke-1/.tmp` (made inside the command) and records it in the cont-listed command line |
| V5 | the watchdog reuses an old listing | **fixed**: each listed pid carries its start time; a pid or group is waited on or signalled only while it matches (a group: its leader's, or the leader gone). The confined run then showed a race the old code hid: wrap stopped the watchdog as soon as the root died, leaving the `timeout` grandchild (5f); the root's group is now signalled last and wrap lets a fire finish. Spec 4.5 item 3, README R-20 |
| V6 | interrupted self-test leaves trailer copies and the probe | **fixed**: an EXIT/INT/TERM trap (tested once by a TERM during 14e: every copy removed, placeholders restored); the probe path is now `$V13/selftest-confine-probe-<pid>`, and spec 7 states the one exception |
| V7 | two statements on the confinement roots | **fixed** (wording): `config-v13.sh` comment and spec 1.2 item 10; the optional code change (Python reading `V13_SELFTEST_ROOT`) not made |
| V8 | greps gives model hits by position in the added text | **fixed**: each added-line hit is `<path>:<new line number>` from the diff's headers, a model hit by location only; self-test 10g, 10g2; spec 5.6, README R-21 |
| V9 | trailer lines in `rb2a/work/` | **checked, partly holds**: no exact first trailer line (the one with the model identifier and the address) is in any `rb2a/work/` file (the RB-2a fixer replaced each by a marker, `rb2a/work/pre-fix/SUMS-before-redaction.txt`); six work files keep only the session-link line, which holds neither. `s155/rb2a-report.md` line 6 quotes a model identifier and an address: outside the folders this fixer may write, so it is the session's to redact. None of these is under `$BACKUP_SRC` |
| Q1 | Q-155-54 leans on an unchecked docs-read risk | **fixed**: checked by read-only git (258 paths, all under `docs/`; none read from a candidate's tree; part-C tools and records from `PARTC_COMMIT`); option 2, the note and `design-2.md` route (B) say so, and the recommendation rests on its other grounds |
| Q2 | spec 5.8 "gating" against "no gated step" | **fixed**: spec 5.8 says a docs-only merge takes no gated step (a reviewed procedure: script, docs-only tree check, path guard, message check, backup); a moved main outside `docs/` is the conditional |
| Q3 | Q-155-49 and Q-155-53 can contradict | **fixed**: Q-155-53's question states both combinations; Q-155-49's second option names `JSContext.cs`; section 5 adds the first × third case |
| Q4 | Q-155-53's options leave out two costs | **fixed**: the bridge's copy against PR-155-5's "out of Bridge/" (option 2, so 3), and the empty list reaching compiles eval code starts (option 3, not traced) |
| Q5 | Q-155-51's first option hides its cost | **fixed**: a designed snippet move stops and comes as Q-155-7 |
| Q6 | spec 2.6 item 4 cites k04's items | **fixed**: the `dynfn-` probes are written from 12-04b item 4 alone, never from window 1's items; Q-155-52's note updated |
| Q7 | labels over the 1-5 word guidance | **fixed** where only this set and `rb2a` quote them: Q-155-48 (two), Q-155-50's first, Q-155-52 (two), Q-155-54's first, Q-155-56's first; `design-1-1c.md` sections 2, 7, 9 and the session response follow; `facts-1-2.md` and the verifiers' files keep the old wording as dated texts |
| Q8 | "text unchanged" notes inexact; 87a overstated | **fixed**: Q-155-55's first option "87a requires the predictions, and this option files them as allow rows"; the Q-155-48 and Q-155-55 notes say what changed |
| Q9 | Q-155-49 states an inference as fact | **fixed** with Q3: "(as the four crefs suggest)" |
| Q10 | rb2a labels read as decided | **fixed**: `design-1-1c.md`'s path table ("the home as drafted ... Q-155-53"), decision 4 ("As drafted (not chosen: Q-155-53)"), decision 13 (`message-merge.txt` under Q-155-54's first option only) |
| Q11 | spec's stale descriptions of `design-2.md` | **fixed**: the 0.3 row and 5.8 ("first draft ... 3.0 now chooses neither") |
| Q12 | `facts-1-2.md` section 13's old numbers | **not changed**: RB-2a's verifier recorded the file's sum (`c24cc5fc...`) and line citations into it; the numbers are mapped in section 2 above and in the session response |
| Q13 | "running-stages"; section 1's Q-155-52 hold | **fixed**: "a stage file lists every gated stage"; the row now reads as the session's hold with v13's requirement standing |

**Files changed** (sums: first 8 hex of SHA-256; full sums in each folder's `MANIFEST.sha256`):

| File | Before | After |
|---|---|---|
| `s155/v13/spec-v13.md` | `93681836` | `2a4026a1` |
| `s155/v13/scripts/config-v13.sh` | `4c8d9505` | `31447914` |
| `s155/v13/scripts/check-ref-v13.py` | `dd7e3c27` | `54e08aeb` |
| `s155/v13/scripts/selftest-v13.sh` | `532ea39c` | `0ac48024` |
| `s155/v13/scripts/wrap-v13.sh` | `8042eb65` | `981f3f44` |
| `s155/v13/scripts/greps-v13.sh` | `6c0f14e4` | `b58c3817` |
| `s155/v13/scripts/README.md` | `def03b3b` | `8a62fdf8` |
| `s155/v13/MANIFEST.sha256` (same 40 files; `sha256sum -c` OK) | `2ec92347` | `2303d18b` |
| `s155/rb2a/SESSION-RESPONSE-rb2a-draft.md` | `f63e5c77` | `1d34d722` |
| `s155/rb2a/design-1-1c.md` | `4b573fbd` | `7817f294` |
| `s155/rb2a/design-2.md` | `81345598` | `31bb930d` |
| `s155/rb2a/MANIFEST.sha256` (same six files; `sha256sum -c` OK) | `ddc407d8` | `129177b6` |
| `s155/questions-48/work/qdata.py` | `20847998` | `845a9776` |
| `s155/questions-48/work/template.md` | `c6671dbb` | `80cb8dfa` |
| `s155/questions-48/work/build.py` | `b8e78707` | `c29375ba` |
| `s155/questions-48/QUESTIONS.md` (this file, regenerated) | `26527714` | - |
| `s155/questions-48/MANIFEST.sha256` (regenerated last, over every file of the folder) | `bd10ba86` | - |

Not changed: `OWNER-QUESTIONS-v13.md` and every other v13 script (`bash -n` passes on all 15 `.sh` files and
`py_compile` on copies of the 7 `.py` files under `s155/v13/work/pyc-recon/`), `facts-1-2.md`, `code-map-1-2.md` and the
dated text. RB-2a's quote checker (`rb2a/verify/vq.py`, `python3 -I`) gives the same result as before
(`work/vq-recon.json` equals `work/vq-after.json`). The harness run kept in `s155/v13/work/recon-harness/` was taken on
the final scripts (its `list.txt` names these sums; the copy differs from `selftest-v13.sh` only in the five lines that
point it at the harness folder); RB-3 takes the self-test proper on the final list in any case. A placeholder form
(`<vendor>` followed by a family word) in two of this fixer's own texts first tripped the restored pattern and was
reworded; the pattern now has no hit in any file of `v13/scripts`, the v13 texts, `rb2a` or this folder. The review folders `review-questions/` and `review-v13-fixes/` are removed.
