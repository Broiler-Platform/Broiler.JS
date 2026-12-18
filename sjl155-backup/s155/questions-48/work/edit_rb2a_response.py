# Exact replacements in rb2a/SESSION-RESPONSE-rb2a-draft.md (each old text exactly once). The review-findings table
# keeps the numbers of its time (a mapping sentence is added above it); every live cross-reference uses the new set.
import sys
P = '/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb2a/SESSION-RESPONSE-rb2a-draft.md'
s = open(P, encoding='utf-8').read()
QW = "`s155/questions-48/QUESTIONS.md`"

def rep(old, new):
    global s
    n = s.count(old)
    if n != 1:
        sys.exit(f'{n} occurrences of {old[:90]!r}')
    s = s.replace(old, new)

rep("e-mail address appear in any file of the package: the message drafts carry a placeholder where the two trailers go\n(decision 13).",
    "e-mail address appear in any file of the package: the message drafts carry a placeholder where the two trailers go\n(decision 13). "
    f"**Question numbers renumbered the same day by the questions writer** ({QW}, one set\nQ-155-48 to Q-155-56 for RB-1 and RB-2a; "
    "pre-edit copies under `rb2a/work/pre-q/`); see the last section.")
rep("(1b and 1c recorded as not made under Q-155-51's first option)",
    "(1b and 1c recorded as not made under Q-155-49's first option)")
rep("| `rb2a/facts-1-2.md`, `rb2a/code-map-1-2.md` | the two readings the designs rest on (written earlier in RB-2a) |",
    "| `rb2a/facts-1-2.md`, `rb2a/code-map-1-2.md` | the two readings the designs rest on (written earlier in RB-2a; kept as written: the \"Q-155-48\" and \"Q-155-49\" of `facts-1-2.md` section 13 are RB-2a's first numbering of what are now Q-155-50 and Q-155-49, superseded by "
    f"{QW}) |")
rep("""2. **Numbering.** NEXT_Q was Q-155-48 (records, "Records after the loss"). RB-1's spec (`s155/v13/spec-v13.md` section
   9) already drafts **Q-155-48** (how v13 reads a move against the previous commit, `PREV_RULE`) and **Q-155-49**
   (PR-155-20 in the redo), and carries Q-155-48 into its scripts (`config-v13.sh`, `scripts/README.md`). This package
   therefore drafts **Q-155-50** (commit 1's step c and 48d's "follow-up") and **Q-155-51** (whether the redo re-makes
   the recorded defects, with reading (i)'s condition and the paths outside the compiler folder). The four go **in one
   call** (four is the per-call maximum), RB-1's first; NEXT_Q after them is Q-155-52, and RB-1's conditional questions
   take the next free number only when they fire. Q-155-7, -8, -9, -10 and Q-155-39 (DEVSTOP_Q) keep their numbers.
   *Not taken:* one renumbering of all four as 48-51 in asking order with RB-2a's first, which would change numbers
   RB-1's scripts already carry (this package may not edit `s155/v13/`).""",
    f"""2. **Numbering** (rewritten by the questions writer, 2026-12-11). NEXT_Q was Q-155-48 (records, "Records after the
   loss"). The questions writer ({QW}) numbered RB-1's and RB-2a's unconditional questions as one
   set, in the order they block work: **Q-155-48** PR-155-20 in the redo (RB-1's former Q-155-49); **Q-155-49** whether
   the redo re-makes the recorded defects (this package's former Q-155-51, without the paths); **Q-155-50** commit 1's
   step c and 48d's "follow-up" (number unchanged); **Q-155-51** 89a's snippets at step d; **Q-155-52** new B-1 probes
   of K14's shapes and of dynamic functions (`design-2.md` 6.1 with v13's dynamic-function probe); **Q-155-53** the paths
   outside the compiler folder (`design-1-1c.md` 3.1a); **Q-155-54** the branch's base and the merge (`design-2.md` 3.0,
   6.2); **Q-155-55** a move against the previous commit (RB-1's former Q-155-48, `PREV_RULE`); **Q-155-56** how step d
   reads the new B-1 probes (RB-1's provisional Q-155-50). They go in three calls (four per call at most); NEXT_Q after
   them is Q-155-57, and the conditional questions take the next free number only when they fire. Q-155-7, -8, -9, -10
   and Q-155-39 (DEVSTOP_Q) keep their numbers. *Not taken:* this package's earlier numbering (RB-1's 48 and 49 first,
   this package's as 50 and 51), which clashed with RB-1's provisional Q-155-50 and left three matters unnumbered.""")
rep("and proposes them to the questions writer as a choice of the owner's, since the re-plan\n   (section 7) makes a fix outside the compiler folder the owner's (reconciliation fixer, 2026-12-11).",
    "and they are put to the owner as Q-155-53 (questions writer), since the re-plan\n   (section 7) makes a fix outside the compiler folder the owner's (reconciliation fixer, 2026-12-11).")
rep("""**only if
   the owner takes the proposal of `design-2.md` section 6.1** (whether new probes of K14's shapes stay clear of 89a's
   not-taken "Re-write the sets on paper" is drafted there for the questions writer; the dated text under 89a no
   longer speaks of it);""",
    """**only if
   Q-155-52 is answered with its first or third option** (drafted from `design-2.md` section 6.1: whether new probes of
   K14's shapes, and of dynamic functions, stay clear of 89a's not-taken "Re-write the sets on paper"; the dated text
   under 89a no longer speaks of it);""")
rep("reference comparison; section 6.2 drafts the point for the questions writer. Nothing is decided here.",
    "reference comparison; the point is Q-155-54 (section 6.2). Nothing is decided here.")
rep("only new\n    admission is the one Q-155-50's first option would file.",
    "only new\n    admission is the one Q-155-50's first option would file.")
rep("""17. **The allow files of a move against the previous commit.** If RB-1's Q-155-48 is answered "Admitted and predicted",""",
    """17. **The allow files of a move against the previous commit.** If Q-155-55 (RB-1's former Q-155-48) is answered
    "Admitted and predicted",""")
rep("*Not taken:* writing them now, before RB-1's question is answered.",
    "*Not taken:* writing them now, before Q-155-55 is answered.")
rep("| Q-155-51 | Q-155-50 | Commits | Commit 1's step c |", "| Q-155-49 | Q-155-50 | Commits | Commit 1's step c |")

# The owner-questions section: replaced by a pointer; the JSON that stood here is in work/pre-q/.
a = s.index("## Owner questions (drafted in full; not sent)")
b = s.index("## Not done here")
s = s[:a] + f"""## Owner questions (drafted in full; not sent)

**Superseded by {QW}** (the questions writer, 2026-12-11), which holds one set of nine
unconditional questions for RB-1 and RB-2a, each in full with its Blocks line, the conditional questions and the
AskUserQuestion calls. This package's two drafts are there as **Q-155-49** (the recorded defects; was Q-155-51, its text
now without the paths outside the compiler folder, which are **Q-155-53**) and **Q-155-50** (commit 1's step c; number
and text kept but for cross-references). The JSON block that stood here is kept in
`rb2a/work/pre-q/SESSION-RESPONSE-rb2a-draft.md`.

**Blocks** (as that file gives them): Q-155-50 blocks, under its first option, RB-3 (v13's `mk-admit-v13.py` and
`check-step-v13.py` must read the one-row step-c list, `design-1-1c.md` section 9.1, reviewed and self-tested before
RB-4) and the dated texts logged before RB-4; under every option, RB-5a's commit 1 step c. Q-155-49 and Q-155-53 block
the acceptance of `design-1-1c.md` and the commit list and path-guard list of RB-5a's brief. Q-155-52 blocks the B-1
probe manifest hashed before RB-4; Q-155-54 blocks RB-5a's first gated step and commit 2's merge. Q-155-55 decides
whether each commit's predicted moves against the commit before need allow-file rows (decision 17).

**What each answer does.** Q-155-50's first option makes RB-2 write one more dated text and one-row list (outlined in
`design-1-1c.md` section 9.1), logged before RB-4 with the text under 89a, and RB-1 add v13's step-c reading; its
second moves the test revision into commit 1; its third leaves the stop to the run. Q-155-49's first option is the plan
`design-1-1c.md` details; its second switches to that file's sections 6.2 and 8.3; its third folds every change into
commit 1. Q-155-53's options re-cut `design-1-1c.md` sections 3.1, 3.3 and 10 to the routes chosen (section 3.1a).

""" + s[b:]

rep("""- `s155/v13/` is not edited here: its section 9 and scripts keep RB-1's Q-155-48 and Q-155-49, which this package's
  numbering leaves valid; the session puts the four in one call.""",
    """- `s155/v13/` was not edited by RB-2a; the questions writer renumbered its cross-references to the one set (its spec's
  section 9, `OWNER-QUESTIONS-v13.md`, `config-v13.sh` comments and `scripts/README.md`).""")

rep("""Three read-only lenses reviewed the package: records fidelity (RF), design soundness (DS), dated text and questions
(DQ).""",
    """Three read-only lenses reviewed the package: records fidelity (RF), design soundness (DS), dated text and questions
(DQ). **The question numbers in this table and the next are those of their time** (the questions writer's map: RB-2a's
first draft's Q-155-48 and Q-155-49 are now Q-155-50 and Q-155-49; this package's later Q-155-50 and Q-155-51 are now
Q-155-50 and Q-155-49; RB-1's Q-155-48 and Q-155-49 are now Q-155-55 and Q-155-48; {QW} section 2).""".replace("{QW}", QW))
rep("| RF7 | Q-155-49 (now 51) did not put reading (i)'s condition |",
    "| RF7 | Q-155-49 (then 51, now Q-155-49) did not put reading (i)'s condition |")
rep("""The reviewer's renumbering of all four as 48-51 with v13's texts edited is **not done**: this stage may not write `s155/v13/`, and RB-1's numbers stay valid as they are |""",
    """The reviewer's renumbering of all four as 48-51 with v13's texts edited is **not done**: this stage may not write `s155/v13/`, and RB-1's numbers stay valid as they are. **Superseded by the questions writer's one set** (Q-155-48 to Q-155-56) |""")
rep("""| V1 | question numbers clash with RB-1's live scripts (v13's `config-v13.sh` already uses Q-155-50 for the B-1 probe rule) | **left to the questions writer** (`s155/questions-48/`): not this fixer's task.""",
    """| V1 | question numbers clash with RB-1's live scripts (v13's `config-v13.sh` already uses Q-155-50 for the B-1 probe rule) | **left to the questions writer** (`s155/questions-48/`): not this fixer's task; **done** by the questions writer (last section).""")

s = s.rstrip('\n') + f"""

## Renumbering by the questions writer (2026-12-11)

The questions writer of the RB-1/RB-2a reconciliation wrote {QW}, one set of unconditional owner
questions numbered from NEXT_Q = Q-155-48 in the order they block work, and updated every live cross-reference of
this package to it. Pre-edit copies: `rb2a/work/pre-q/` (`SESSION-RESPONSE-rb2a-draft.md`, `design-1-1c.md`,
`design-2.md`, `MANIFEST.sha256`). Nothing was built or run; `facts-1-2.md`, `code-map-1-2.md` and the dated text are
unchanged (the dated text cites only Q-155-44 to Q-155-47 and Q-155-7).

| New | Matter | Was |
|---|---|---|
| Q-155-48 | PR-155-20 in the redo | RB-1's Q-155-49 |
| Q-155-49 | the recorded defects of commits 1 to 1c | this package's Q-155-51 (the paths taken out) |
| Q-155-50 | commit 1's step c and 48d | this package's Q-155-50 |
| Q-155-51 | 89a's snippets at step d | RB-1, unnumbered |
| Q-155-52 | new probes of K14's shapes and of dynamic functions | `design-2.md` 6.1 proposal and v13's conditional on dynamic functions |
| Q-155-53 | paths outside the compiler folder | `design-1-1c.md` 3.1a proposal |
| Q-155-54 | the branch's base and the merge | `design-2.md` 3.0/6.2 proposal and v13's 5.8 |
| Q-155-55 | a move against the previous commit | RB-1's Q-155-48 |
| Q-155-56 | how step d reads the new B-1 probes | RB-1's provisional Q-155-50 |

Edits: decisions 2, 4, 9(e), 11 and 17, the package table, "How the answers combine", the owner-questions section
(now a pointer), "Not done here", and the mapping notes above the two findings tables; in `design-1-1c.md` sections 0,
2, 3.1a, 3.4, 3.7, 6.1 and 9; in `design-2.md` sections 0, 3.0 (also two stale references to v13, now its
`WORK_BASE_RULE` and the conditional NEXT_Q (main moved)), 4 and 6.
"""
open(P, 'w', encoding='utf-8').write(s)
print('response edited')
