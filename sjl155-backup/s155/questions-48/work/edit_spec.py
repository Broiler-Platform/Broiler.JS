# Exact replacements in s155/v13/spec-v13.md (each old text exactly once), and section 9 replaced whole.
import sys
P = '/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/spec-v13.md'
s = open(P, encoding='utf-8').read()

def rep(old, new):
    global s
    n = s.count(old)
    if n != 1:
        sys.exit(f'{n} occurrences of {old[:80]!r}')
    s = s.replace(old, new)

rep("`OWNER-QUESTIONS-v13.md` (Q-155-48 to Q-155-50 and the conditional ones); section 9 points there.*",
    "`OWNER-QUESTIONS-v13.md`; section 9 points there.*")
rep("configurable with the strict default and left to the questions writer: the snippets reading (2.6) and the work\n"
    "branch's base with commit 2's merge (5.8).*",
    "configurable with the strict default and left to the questions writer: the snippets reading (2.6) and the work\n"
    "branch's base with commit 2's merge (5.8).*\n\n"
    "*Cross-references renumbered the same day by the questions writer (`s155/questions-48/QUESTIONS.md`, one set of\n"
    "owner questions Q-155-48 to Q-155-56 for RB-1 and RB-2a); section 9 is now a pointer with the number map, and no\n"
    "rule, step or constant changed. Pre-edit text: `work/pre-q/spec-v13.md`.*")
rep("v13 implements the rule of **Q-155-48's recommended option\n  (section 9)**",
    "v13 implements the rule of **Q-155-55's recommended option\n  (section 9)**")
rep("the rule at all is Q-155-48. Checked [NEW v13]", "the rule at all is Q-155-55. Checked [NEW v13]")
rep("**How a move of\n     theirs is read is the owner's: Q-155-50** (unconditional, blocks RB-5a).",
    "**How a move of\n     theirs is read is the owner's: Q-155-56** (unconditional, blocks RB-5a).")
rep("`B1PROBE_RULE=manifest` (Q-155-50's\n     recommended option)",
    "`B1PROBE_RULE=manifest` (Q-155-56's\n     recommended option)")
rep("owner as conditional NEXT_Q (dynamic functions).",
    "owner as conditional NEXT_Q (dynamic functions). Whether such probes (and K14-shaped ones) are written at all\n"
    "     under 89a is Q-155-52; under its second option this requirement is removed (a v13 change, self-tested before\n"
    "     RB-4), and the conditional with it.")
rep("- **Snippets at step d** [NEW v13: the reading is the owner's and is not decided here; the questions writer drafts it]:",
    "- **Snippets at step d** [NEW v13: the reading is the owner's and is not decided here: Q-155-51]:")
rep("2's gate is gone is the owner's: drafted as Q-155-49 (section 9)",
    "2's gate is gone is the owner's: Q-155-48 (section 9)")
rep("Both choices are configurable, with the strict default, and the question is left to the questions writer:",
    "Both choices are configurable, with the strict default, and the question is Q-155-54 (section 9):")
rep("whether this is \"the machine's one lock\" is Q-155-49 |", "whether this is \"the machine's one lock\" is Q-155-48 |")
rep("left to the owner (the questions writer drafts it) |", "left to the owner (Q-155-54) |")
rep("rule (Q-155-48), the exact e-step subset strings", "rule (Q-155-55), the exact e-step subset strings")
rep("the gate after window 2 (Q-155-49), how step d reads the new B-1\nprobes (Q-155-50), how 89a's \"snippets\" reads (`SNIPPETS_RULE`, strict default `dev-and-d`, 2.6), the work branch's\n"
    "base and commit 2's merge (`WORK_BASE_RULE` and `MERGE_RULE`, strict defaults, 5.8),",
    "the gate after window 2 (Q-155-48), how step d reads the new B-1\nprobes (Q-155-56), how 89a's \"snippets\" reads (Q-155-51; `SNIPPETS_RULE`, strict default `dev-and-d`, 2.6), the work branch's\n"
    "base and commit 2's merge (Q-155-54; `WORK_BASE_RULE` and `MERGE_RULE`, strict defaults, 5.8),")
rep("dynamic functions left unmeasured (NEXT_Q (dynamic functions)), a merge after main moved (NEXT_Q (merge)).",
    "new probes of K14's shapes and of dynamic functions (Q-155-52; NEXT_Q (dynamic functions) if one cannot be written),\n"
    "a main that moved (NEXT_Q (main moved)).")
rep("`B1PROBE_RULE`\n(Q-155-50), `GATE_STALL_S`", "`B1PROBE_RULE`\n(Q-155-56), `GATE_STALL_S`")

# section 9, whole
a = s.index("## 9. Owner questions drafted (not sent; NEXT_Q = Q-155-48)")
b = s.index("## 10. The v13 file set")
new9 = """## 9. Owner questions (not sent): one set, Q-155-48 to Q-155-56

The questions writer (`s155/questions-48/QUESTIONS.md`, 2026-12-11) drafted one consistent set for RB-1 and RB-2a,
numbered from NEXT_Q = Q-155-48 [RECORDS "Records after the loss", session record of 07:06:07Z] in the order they block
work; NEXT_Q after it is Q-155-57. That file holds every question in full (text, options with consequences, Blocks
line), the conditional questions and the three AskUserQuestion calls; this section keeps only what v13 reads from each.
The drafts this section held before (RB-1's Q-155-48 and Q-155-49, the two conditionals) are in
`work/pre-q/spec-v13.md` and are carried into that file with the new numbers.

| Q | Matter | v13 until answered (strict) | What an answer changes in v13 | Blocks (first) |
|---|---|---|---|---|
| Q-155-48 | PR-155-20's lock in the redo (was RB-1's Q-155-49) | its own lock and gate (4.2, N-2); nothing gated runs | nothing, unless "Keep PR-155-20 literal" (no gated step) | RB-3's dotnet smoke (7.1) |
| Q-155-49 | the recorded defects of commits 1 to 1c (RB-2a) | - | the commit list in RB-5a's brief; `STEPC_90A_COMMITS` keeps its names | RB-2's acceptance of the design |
| Q-155-50 | commit 1's step-c test (RB-2a, 48d) | no step-c admission: commit 1 would stop at step c | first option: `mk-admit-v13.py` and `check-step-v13.py` gain a step-c admission reading (one row, `design-1-1c.md` 9.1), reviewed and self-tested before RB-4 | RB-3 |
| Q-155-51 | 89a's snippets at step d | `SNIPPETS_RULE=dev-and-d` (2.6) | second option: `dev-only` | RB-4's step d |
| Q-155-52 | new probes of K14's shapes and of dynamic functions | the `dynfn-` requirement (2.6 item 4) | second option: the requirement removed, self-tested before RB-4 | RB-4 (the B-1 probe manifest) |
| Q-155-53 | paths outside the compiler folder (RB-2a) | - | none (the path guard reads each commit's declared list) | RB-2's acceptance of the design |
| Q-155-54 | the branch's base and commit 2's merge (5.8) | `WORK_BASE_RULE=pending`, `MERGE_RULE=refuse` | first option: `ref-783e5759`, the 12-08 frozen file allowed absent before the merge, and a merge procedure, each reviewed and self-tested before use; second: `main-18345e2b` | RB-5a's first gated step |
| Q-155-55 | a move against the previous commit (was RB-1's Q-155-48; 2.1, 2.2) | `PREV_RULE=strict` | `admitted-predicted`, `reference-only` or `admitted` | RB-5a |
| Q-155-56 | how step d reads the new B-1 probes (was RB-1's provisional Q-155-50; 2.6) | `B1PROBE_RULE=strict` | first option: `manifest`; third: not implemented, written and self-tested before RB-5a | RB-5a |

Conditional questions (no number until they fire; each then takes NEXT_Q; full texts in `QUESTIONS.md` section 6):
NEXT_Q (e-step populations), NEXT_Q (reference), NEXT_Q (reference step b or c), NEXT_Q (dynamic functions, narrowed
by Q-155-52), NEXT_Q (main moved; replaces the withdrawn NEXT_Q (merge)), NEXT_Q (step c both failing, 90a).
Conditional questions carried unchanged by number: Q-155-7 (a move outside the list), Q-155-8 (K6), Q-155-9 (a row the
published model cannot answer), Q-155-39 (DEVSTOP_Q) [REPLAN §1; RECORDS 90a].

"""
s = s[:a] + new9 + s[b:]
open(P, 'w', encoding='utf-8').write(s)
print('spec edited')
