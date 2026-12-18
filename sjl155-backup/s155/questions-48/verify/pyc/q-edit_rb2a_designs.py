# Exact replacements in rb2a/design-1-1c.md and rb2a/design-2.md (each old text exactly once, then counted token
# renames whose every occurrence was checked to mean RB-2a's defects question).
import sys
R = '/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb2a/'

def edit(path, pairs, renames=()):
    s = open(R + path, encoding='utf-8').read()
    for old, new in pairs:
        n = s.count(old)
        if n != 1:
            sys.exit(f'{path}: {n} occurrences of {old[:80]!r}')
        s = s.replace(old, new)
    for old, new, count in renames:
        n = s.count(old)
        if n != count:
            sys.exit(f'{path}: {n} (expected {count}) of {old!r}')
        s = s.replace(old, new)
    open(R + path, 'w', encoding='utf-8').write(s)

QW = "`s155/questions-48/QUESTIONS.md`"

edit('design-1-1c.md', [
    ("**Owner-reserved points are drafted as questions** (section 9),\n"
     "  numbered after RB-1's two (Q-155-48 and Q-155-49, `s155/v13/spec-v13.md` section 9) as **Q-155-50** and\n"
     "  **Q-155-51**; nothing here is asked, admitted or decided.",
     "**Owner-reserved points are drafted as questions** (section 9),\n"
     f"  numbered in the one set of {QW} (Q-155-48 to Q-155-56): this text's are **Q-155-49** (the\n"
     "  recorded defects), **Q-155-50** (commit 1's step c) and **Q-155-53** (the paths outside the compiler folder);\n"
     "  nothing here is asked, admitted or decided."),
    ("for the owner's choice. The question numbers below are this package's; the reconciliation of RB-1's and RB-2a's\n"
     "  numbers (RB-2a verifier's problem 1) is the questions writer's (`s155/questions-48/`), and this text does not settle\n"
     "  it. No candidate exists.",
     "for the owner's choice. The question numbers are the final ones of the questions writer's one set\n"
     f"  ({QW}, 2026-12-11; RB-2a verifier's problem 1; pre-edit copy\n"
     "  `rb2a/work/pre-q/design-1-1c.md`): this package's former Q-155-5@1 is Q-155-49, its Q-155-50 keeps its number, and\n"
     "  RB-1's former Q-155-48 and Q-155-49 are Q-155-55 and Q-155-48. No candidate exists."),
    ("**What the owner could be offered** (a session proposal for the questions writer, stage `s155/questions-48/`; no\n"
     "number, no recommendation from this text):",
     f"**What the owner is offered: Q-155-53** ({QW}; the recommendation there is the questions\n"
     "writer's, none is made in this text). The question's three options are the route as drafted; the in-folder routes\n"
     "that keep every reading ((1) with (ii), the holder of (2a), and (e1)); and the in-folder routes with only recorded\n"
     "paths outside ((1) with (i), the holder, and (e2)); (e3) is not offered (a known leak). The routes it draws on:"),
    ("## 9. Owner-reserved points (drafted questions; the full texts are in `rb2a/SESSION-RESPONSE-rb2a-draft.md`)\n\n"
     "Numbered after RB-1's two unconditional questions (Q-155-48, the rule for a move against the previous commit; Q-155-49,\n"
     "PR-155-20 in the redo; `s155/v13/spec-v13.md` section 9 and its scripts), so that the four go in one call:\n\n"
     "- **Q-155-50** (commit 1's step c and 48d's \"follow-up\"): recommended \"Admit it at commit 1, revise at 1a\".\n"
     "- **Q-155-51** (whether the redo re-makes the recorded defects, where readings (h), (i), (n), (o) land, how reading\n"
     "  (i)'s condition is read, and the paths commit 1 changes outside the compiler folder, section 3.1): recommended\n"
     "  \"Recorded order, defects not re-made\".\n"
     "- **Proposals for the questions writer, not numbered here** (reconciliation fixer, 2026-12-11): (1) the routes per\n"
     "  path outside the compiler folder (section 3.1a), offered as a choice of their own, so that the owner can decline the\n"
     "  `SharedSyntax/` home or the engine seam (Q-155-51's options as drafted do not offer that); (2) new B-1 probes of\n"
     "  K14's shapes at step d (`design-2.md` section 6.1); (3) the branch's base and the merge (`design-2.md` sections 3.0\n"
     "  and 6.2).",
     f"## 9. Owner-reserved points (drafted questions; the full texts are in {QW})\n\n"
     "One set of nine unconditional questions for RB-1 and RB-2a, numbered by the questions writer in the order they block\n"
     "work (2026-12-11); those this design raises or depends on:\n\n"
     "- **Q-155-49** (whether the redo re-makes the recorded defects, where readings (h), (i), (n), (o) land and how reading\n"
     "  (i)'s condition is read; was this package's Q-155-5@1): recommended \"Recorded order, defects not re-made\".\n"
     "- **Q-155-50** (commit 1's step c and 48d's \"follow-up\"; number unchanged): recommended \"Admit it at commit 1,\n"
     "  revise at 1a\".\n"
     "- **Q-155-53** (the routes per path outside the compiler folder, section 3.1a; was a proposal with no number, taken\n"
     "  out of the former Q-155-5@1's text so that the owner can decline the `SharedSyntax/` home or the engine seam).\n"
     "- **Q-155-52** (new B-1 probes of K14's shapes and of dynamic functions, `design-2.md` section 6.1) and **Q-155-54**\n"
     "  (the branch's base and the merge, `design-2.md` sections 3.0 and 6.2).\n"
     "- RB-1's **Q-155-48** (PR-155-20 in the redo), **Q-155-55** (a move against the previous commit; was RB-1's\n"
     "  Q-155-48) and **Q-155-56** (how step d reads the new B-1 probes)."),
], renames=[("Q-155-51", "Q-155-49", 11), ("Q-155-5@1", "Q-155-51", 3)])

edit('design-2.md', [
    ("section 3.0 now describes both\n  branch routes without choosing, and section 6 drafts two proposals for the questions writer. Commit 2 sits over the redo's commit 1a (or the\n"
     "  last commit of 1 to 1c that the owner's answers to Q-155-50 and Q-155-51 leave made).",
     "section 3.0 now describes both\n  branch routes without choosing, and section 6 drafts two proposals, now asked as Q-155-52 and Q-155-54 in the\n"
     f"  questions writer's one set ({QW}; pre-edit copy `rb2a/work/pre-q/design-2.md`). Commit 2 sits\n"
     "  over the redo's commit 1a (or the last commit of 1 to 1c that the owner's answers to Q-155-49 and Q-155-50 leave\n"
     "  made)."),
    ("and `s155/v13/scripts/config-v13.sh` L54, `WORK_BASE=18345e2b...`).",
     "and RB-1's reviewed `config-v13.sh`, `WORK_BASE=18345e2b...`; the v13 fixer has since made the base\n"
     "`WORK_BASE_RULE=pending`, `s155/v13/scripts/config-v13.sh` L55-64)."),
    ("whether it is the session's or the owner's is left with the choice (section 6.2\ndrafts it for the questions writer).",
     "the questions writer puts it to the owner as Q-155-54 (section 6.2)."),
    ("(v13 spec 5.8 records\n`git merge-base --is-ancestor <main> <branch head>` rc 0 when RB-5 reaches commit 2; if `main` moves, v13 makes no\n"
     "merge and the case goes to the owner as v13's conditional question on a merge).",
     "(if `main` has moved when RB-5 reaches R1, v13 makes no\n"
     f"merge and the case goes to the owner as the conditional NEXT_Q (main moved), {QW} section 6)."),
    ("- *For v13:* the scripts as written: `WORK_BASE=18345e2b`,",
     "- *For v13:* the scripts as written, with `WORK_BASE_RULE=main-18345e2b` (`WORK_BASE=18345e2b`),"),
    ("If RB-1's Q-155-48 is answered \"Admitted and predicted\"",
     "If Q-155-55 (RB-1's former Q-155-48) is answered \"Admitted and predicted\""),
    ("Q-155-50 and Q-155-51 (`design-1-1c.md` section 9) decide which\ncommit commit 2 sits over. Two points are drafted below as **session proposals for the questions writer** (stage\n"
     "`s155/questions-48/`), who numbers them with RB-1's questions; neither is asked or decided here, and neither carries a\nquestion number.",
     "Q-155-49 and Q-155-50 (`design-1-1c.md` section 9) decide which\ncommit commit 2 sits over. Two points are drafted below as **session proposals**; the questions writer put them to\n"
     f"the owner as **Q-155-52** (6.1, together with v13's dynamic-function probe) and **Q-155-54** (6.2), {QW};\n"
     "neither is asked or decided here."),
    ("**Options for the questions writer** (the first is the session's proposal):",
     "**Options** (asked as Q-155-52, which adds dynamic-function probes to each; the first is the session's proposal):"),
    ("Whether reading \"with merge\" as met by containment\ndeparts from 87a, and so whether this is the owner's, is for the reconciliation to settle; if it is the owner's, the\n"
     "questions writer drafts it with these two routes as its options and no recommendation from this text.",
     "Reading \"with merge\" as met by containment would be a\nreading of 87a's words, so the questions writer put the point to the owner as **Q-155-54**, with these two routes as\n"
     "its options (the recommendation there is the questions writer's; this text makes none)."),
], renames=())
print('designs edited')
