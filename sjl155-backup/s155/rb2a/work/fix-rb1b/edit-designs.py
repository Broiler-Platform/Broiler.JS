#!/usr/bin/env python3
"""edit-designs.py (python3 -I): RB-1b's updates of design-1-1c.md and design-2.md to the owner's answers 92a, 93a, 96a,
97a, 98a and 99a (with 94a and 95a for step d), 2026-12-11. Exact replacements, each asserted to occur exactly once;
quotes of the records file are cut from it by line. Pre-edit copies: rb2a/work/pre-rb1b/."""
import hashlib, os, sys

HERE = os.path.dirname(os.path.abspath(__file__))
RB2A = os.path.dirname(os.path.dirname(HERE))
SJL = os.path.dirname(os.path.dirname(RB2A))
RECORDS = os.path.join(SJL, "common-rules-1118-reconstructed.md")
rec = open(RECORDS, encoding="utf-8").read().split("\n")
REC_SHA = hashlib.sha256(open(RECORDS, "rb").read()).hexdigest()
for n, pre in ((932, "92a (Q-155-49)"), (933, "93a (Q-155-50)"), (936, "94a (Q-155-51)"), (937, "95a (Q-155-52)"),
               (938, "96a (Q-155-53)"), (939, "97a (Q-155-54)"), (940, "98a (Q-155-55)"), (941, "99a (Q-155-56)")):
    assert rec[n - 1].startswith(pre), n
STEPC = os.path.join(RB2A, "dated-2026-12-11-commit1-stepc")
SUMS = dict((l.split("  ")[1], l.split("  ")[0]) for l in open(os.path.join(STEPC, "SHA256SUMS")).read().split("\n") if l)
B1 = os.path.join(os.path.dirname(RB2A), "b1probes")
NPROBES = sum(1 for l in open(os.path.join(B1, "probes", "expected.tsv")) if l.strip() and not l.startswith("id\t"))
NHELD = sum(1 for l in open(os.path.join(B1, "held-q155-57", "expected-held.tsv")) if l.strip() and not l.startswith("id\t"))
NSNIP = sum(1 for f in os.listdir(os.path.join(B1, "snippets-1-2")) if f.endswith(".js"))
KEY = "c|Broiler.JavaScript.Compiler.Tests|Broiler.JavaScript.Compiler.Tests.PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype"


def rq(a, b):
    return "[RECORDS sjl-rest2/common-rules-1118-reconstructed.md L%d-%d] (SHA-256 `%s`; its section \"Records after the loss\")\n\n~~~~~text\n%s\n~~~~~\n" % (
        a, b, REC_SHA[:8], "\n".join(rec[a - 1:b]))


def edit(path, pairs):
    s = open(path, encoding="utf-8").read()
    for old, new in pairs:
        c = s.count(old)
        if c != 1:
            sys.exit("%s: %d occurrences of %r" % (os.path.basename(path), c, old[:80]))
        s = s.replace(old, new)
    open(path, "w", encoding="utf-8", newline="\n").write(s)


D1 = os.path.join(RB2A, "design-1-1c.md")
D2 = os.path.join(RB2A, "design-2.md")

edit(D1, [
    ("RB-1's former Q-155-48 and Q-155-49 are Q-155-55 and Q-155-48. No candidate exists. Nothing here was built or run.",
     "RB-1's former Q-155-48 and Q-155-49 are Q-155-55 and Q-155-48. **Updated by stage RB-1b on 2026-12-11** to the\n"
     "  owner's answers 91a to 99a (pre-edit copy `rb2a/work/pre-rb1b/design-1-1c.md`; quoted in section 1): each question\n"
     "  above took its first option (92a, 93a, 96a; 97a and 98a for the branch and the allow files; 94a, 95a and 99a for\n"
     "  step d), so the plan of section 2's first row, the route \"as drafted\" of sections 3.1 and 3.1a, commit 1's step-c\n"
     "  admission (section 7, written as `rb2a/dated-2026-12-11-commit1-stepc/`), the allow-file rows (section 8.4) and\n"
     "  the B-1 probes and snippets (section 8.1, step d; `s155/b1probes/`) are the redo's. No candidate exists. Nothing\n"
     "  here was built or run."),
    ("90a (Q-155-47). \"As 81a, for the redo (Recommended)\"",
     "90a (Q-155-47). \"As 81a, for the redo (Recommended)\""),
    ("~~~~~\n\nThe answers and readings that describe these commits (merged;",
     "~~~~~\n\nThe owner's answers 92a to 99a (asked after the reconciled RB-1 and RB-2a packages were seen; answered at or before\n"
     "2026-12-11T10:27:57Z), which settle this text's drafted questions:\n\n" + rq(932, 933) + "\n" + rq(936, 941) +
     "\nThe answers and readings that describe these commits (merged;"),
    ("reading's object in another commit than the reading names, it is put to the owner (Q-155-49), not assumed.",
     "reading's object in another commit than the reading names, it is put to the owner (Q-155-49), not assumed; answer 92a\n"
     "takes the plan of section 2's first row."),
    ("90a sends to the owner as a stop (a fail-then-pass taking would be read as host timing) (Q-155-50).",
     "90a sends to the owner as a stop (a fail-then-pass taking would be read as host timing) (Q-155-50); answer 93a admits\n"
     "that one failure at commit 1 by a dated one-row list (section 7)."),
    ("| **Q-155-49 \"Recorded order, defects not re-made\" + Q-155-50 \"Admit at 1, revise at 1a\" (both recommended; the plan this text details)** |",
     "| **Answers 92a \"Recorded order, defects not re-made\" and 93a \"Admit at 1, revise at 1a\" (taken 2026-12-11; the plan this text details)** |"),
    ("| Q-155-49 \"Re-create each as recorded\" | 1, 1a, 1b, 1c |", "| Q-155-49 \"Re-create each as recorded\" (not taken) | 1, 1a, 1b, 1c |"),
    ("| Q-155-49 \"One commit 1, then 2\" | 1 |", "| Q-155-49 \"One commit 1, then 2\" (not taken) | 1 |"),
    ("| Q-155-50 \"Revise it in commit 1\" (with Q-155-49's first option) | 1 |",
     "| Q-155-50 \"Revise it in commit 1\" (with Q-155-49's first option; not taken) | 1 |"),
    ("surviving record says where the lost commit 1 put the pieces; `code-map-1-2.md` section 4), so it is not chosen here:\n"
     "section 3.1a sets it beside the compiler-folder route for the owner's choice.",
     "surviving record says where the lost commit 1 put the pieces; `code-map-1-2.md` section 4), so it was not chosen here:\n"
     "section 3.1a set it beside the compiler-folder route for the owner's choice, and **the owner's answer 96a (\"As\n"
     "drafted\") takes it**, with the two engine members and `JSGlobal.cs`'s call."),
    ("| **none** (the home as drafted, above, and not chosen: Q-155-53; `code-map-1-2.md` D-1 recommended the compiler folder) |",
     "| **answer 96a** (\"one home in Broiler.JavaScript.Parser/SharedSyntax/\"); before it none (`code-map-1-2.md` D-1 recommended the compiler folder) |"),
    ("| **inference only**: reading (o)'s four crefs",
     "| **answer 96a** (\"the two internal JSContext.cs members (CompileDirectEvalCodeAt, EvaluateIndirectEvalCode)\"); before it, inference only: reading (o)'s four crefs"),
    ("| **none**: reading (h) names `JSGlobal.cs:144-147` as V046's path, not as a changed file |",
     "| **answer 96a** (\"JSGlobal.cs's call\"); before it none: reading (h) names `JSGlobal.cs:144-147` as V046's path, not as a changed file |"),
    ("### 3.1a Routes inside the compiler folder, path by path (for the owner's choice)\n",
     "### 3.1a Routes inside the compiler folder, path by path (for the owner's choice)\n\n"
     "**Answered 2026-12-11 by 96a, \"As drafted\" (Q-155-53's first option)**: commit 1 takes the route marked \"as drafted\"\n"
     "below for every path; the other routes are recorded as not taken (\"In the folder, readings kept\"; \"Only recorded\n"
     "paths outside\"), and sections 3.1, 3.3 and 10 stand as written for that route. The rest of this section is kept as\n"
     "the reconciliation fixer wrote it (RB-1b, 2026-12-11).\n"),
    ("is then read at **commit 1's own comparison against the reference**",
     "is then read at **commit 1's own comparison against the reference**"),
    ("this is commit 1's form from the start, and reading (i)'s condition",
     "this is commit 1's form from the start (answer 92a), and reading (i)'s condition"),
    ("alternative (\"keep the retention and measure it at part J\") is the owner's. Q-155-49's first option puts exactly this\n"
     "reading of the condition to the owner, since it changes a recorded reading after runs were seen (SharedLibraries.md\n"
     "L5040).",
     "alternative (\"keep the retention and measure it at part J\") is the owner's. Q-155-49's first option put exactly this\n"
     "reading of the condition to the owner, since it changes a recorded reading after runs were seen (SharedLibraries.md\n"
     "L5040), and answer 92a takes it (\"reading (i) read at commit 1's own comparison\")."),
    ("which under Q-155-49's first option applies from commit 1.",
     "which under answer 92a (\"reading (o)'s warning stop applies from commit 1\") applies from commit 1."),
    ("[Only under Q-155-50's first option:] PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype",
     "PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype"),
    ("### 6.1 Under Q-155-49's first option: recorded as not made", "### 6.1 Under answer 92a (Q-155-49's first option): recorded as not made"),
    ("### 6.2 Under \"Re-create each as recorded\" (not recommended)", "### 6.2 Under \"Re-create each as recorded\" (not taken: answer 92a)"),
    ("| Q-155-50 (drafted) | a new dated text and companion list, written and hashed before the redo's reference run (with the text of 89a) | **needed only if Q-155-50 is answered \"Admit at 1, revise at 1a\"**; drafted in outline in section 9.1; v13 must read it (section 9.1) |",
     "| 93a | **written** (RB-1b, 2026-12-11): `rb2a/dated-2026-12-11-commit1-stepc/dated-2026-12-11-commit1-stepc.md` (SHA-256 `%s`) and its one-row list `dated-2026-12-11-commit1-stepc.tsv` (SHA-256 `%s`), logged before the redo's reference run with the text under 89a | the list in the form v13's step-c reading takes (commit `1`, step `c`, the test's key, `exact:['Passed']`, `exact:['Failed']`, `glob:*SyntaxError*`, a source), copied byte-identical to v13's `STEPC_ADMIT_LIST`; filed by R1 |" % (
         SUMS["dated-2026-12-11-commit1-stepc.md"], SUMS["dated-2026-12-11-commit1-stepc.tsv"])),
    ("Population facts used [scan]: the parse corpus at `18345e2b`",
     "Under answer 97a the redo's branch starts at `783e5759`, so commit 1's parent tree is the reference's and every\n"
     "comparison below holds the redo's changes alone (`design-2.md` section 3.0, route (A)). Population facts used [scan]:\n"
     "the parse corpus at `18345e2b`"),
    ("admitted under Q-155-50's first option, otherwise a stop.",
     "admitted by answer 93a's dated one-row list (section 7), at commit 1 only."),
    ("No new build warning (reading (o), under Q-155-49's first option).",
     "No new build warning (reading (o), from commit 1 under answer 92a)."),
    ("**New B-1 probes**: as written and hashed before the reference run (the set `SESSION-RESPONSE-rb2a-draft.md` decision 9 names), each at the edition's answer.",
     "**New B-1 probes** (`s155/b1probes/probes/`: %d probes, `probes-b1.js` with `expected.tsv` holding node v22's answers, each probe's purpose and design basis in `s155/b1probes/manifest.tsv`): each MATCH against its manifest from commit 1 on (answer 99a; a DIFF stops the step; a move against the reference or commit 1a that matches is recorded, not judged); among them those of V046's kind (`de3-indirect-*`, `de3-function-indirect-inner-conflict`, `msg-ea0007-indirect-let`), which DIFF at the reference and MATCH from commit 1, and the two `msg-ea0007-*` probes, which read section 3.6's text with the name; at the reference the MATCH/DIFF reading is recorded only. %d further probes are held for Q-155-57 (`s155/b1probes/held-q155-57/`, not in the set). **Snippets** (`s155/b1probes/snippets-1-2/`, %d files, answer 94a): each output equal to the reference's at every step d (no commit is designed to move one); in the development checks each expected row as `expected.tsv` gives it." % (NPROBES, NHELD, NSNIP)),
    ("Step c: the revised test passes and nothing else moves; the timing test as at commit 1 (90a).",
     "Step c: the revised test passes and nothing else moves; the timing test as at commit 1 (90a). Against commit 1 the\n"
     "revised test moves `['Failed']` to `['Passed']`, the reference's answer: the one row of commit 1a's allow file (section\n"
     "8.4, answer 98a)."),
    ("## 9. Owner-reserved points (drafted questions; the full texts are in `s155/questions-48/QUESTIONS.md`)",
     "### 8.4 Allow files under answer 98a (each commit's predicted moves against the commit before it)\n\n"
     "Answer 98a allows a move against the previous commit only when its new answer is admitted against the reference and\n"
     "this reviewed design predicted it, in an allow file written before the commit's first gated step (v13:\n"
     "`PREV_RULE=admitted-and-predicted`; form `<step label> TAB <key> TAB <previous answer> TAB <now answer> TAB <design\n"
     "reference>`, the answers as `rows.tsv` writes them). The session writes each file at RB-5 from these rows, copying\n"
     "the previous answer from the previous commit's `rows.tsv`; a row whose previous answer is not the one predicted here\n"
     "is not written (the move then stops, Q-155-7).\n\n"
     "| Commit | Rows | Why |\n|---|---|---|\n"
     "| 1 | none | its previous commit is the reference itself (`A3_PREV=ref`); its moves are read against the hashed list and answer 93a's list only |\n"
     "| 1a | `c` TAB `%s` TAB `['Failed']` TAB `['Passed']` TAB `design-1-1c.md 8.2 (48d; 93a)` | 48d's revision; the new answer is the reference's, so admitted against it |\n"
     "| 1a | none at steps a, b, d and e | a test file only (section 8.2); the B-1 probes are read against their manifest (99a), not by this file |\n\n"
     "Commit 2's rows are in `design-2.md` section 4.1.\n\n"
     "## 9. Owner-reserved points (drafted questions; the full texts are in `s155/questions-48/QUESTIONS.md`)" % KEY),
    ("One set of nine unconditional questions for RB-1 and RB-2a, numbered by the questions writer in the order they block\n"
     "work (2026-12-11); those this design raises or depends on:",
     "**All answered 2026-12-11, each with its first option** (section 1): Q-155-48 91a, Q-155-49 92a, Q-155-50 93a,\n"
     "Q-155-51 94a, Q-155-52 95a, Q-155-53 96a, Q-155-54 97a, Q-155-55 98a, Q-155-56 99a. RB-1b drafts one more,\n"
     "**Q-155-57** (B-1 probes where node v22 departs from the edition, `SESSION-RESPONSE-rb2a-draft.md`, \"Owner questions\"),\n"
     "and a conditional one (a B-1 probe that DIFFs at the reference). As first drafted, the questions this design raised:\n\n"
     "One set of nine unconditional questions for RB-1 and RB-2a, numbered by the questions writer in the order they block\n"
     "work (2026-12-11); those this design raises or depends on:"),
    ("### 9.1 Outline of the dated text Q-155-50's first option asks for (written only after the answer)",
     "### 9.1 Outline of the dated text Q-155-50's first option asks for (written at RB-1b under 93a: section 7)"),
    ("   specification refuses, so the edition's answer there is read from the specification, not from V8).\n",
     "   specification refuses, so the edition's answer there is read from the specification, not from V8).\n"
     "8. **B-1 probes at the reference** (RB-1b): under 99a a probe that DIFFs at the reference and that no design moves\n"
     "   would stop commit 1's step d; the reference run's `probes-b1.txt` is read before RB-5a, and such a probe goes to the\n"
     "   owner as the conditional question drafted in `SESSION-RESPONSE-rb2a-draft.md` before commit 1 runs.\n"),
])

edit(D2, [
    ("  over the redo's commit 1a (or the last commit of 1 to 1c that the owner's answers to Q-155-49 and Q-155-50 leave\n  made).",
     "  over the redo's commit 1a (or the last commit of 1 to 1c that the owner's answers to Q-155-49 and Q-155-50 leave\n"
     "  made). **Updated by stage RB-1b on 2026-12-11** to the owner's answers 92a to 99a (pre-edit copy\n"
     "  `rb2a/work/pre-rb1b/design-2.md`; quoted in `design-1-1c.md` section 1): commit 2 sits over commit 1a (92a, 93a);\n"
     "  route (A) is taken (97a, section 3.0); commit 2's allow-file rows are section 4.1 (98a); step d reads the new B-1\n"
     "  probes against their manifest (99a) and the snippets as rows (94a); K14's and the dynamic functions' probes are\n"
     "  written (95a, section 6.1)."),
    ("### 3.0 The branch's base and the merge: two routes, not chosen here\n",
     "### 3.0 The branch's base and the merge: route (A), by answer 97a\n\n"
     "**Answered 2026-12-11 by 97a, \"Base 783e5759, merge after 2\"** (Q-155-54's first option): the redo's branch starts at\n"
     "`783e5759`; `main` (docs only) is merged after commit 2, R1 on top; v13 first gains, reviewed and self-tested, a\n"
     "merge procedure and the 2026-12-08 frozen file's absence before the merge (`WORK_BASE_RULE=ref-783e5759`,\n"
     "`MERGE_RULE=after-commit-2` in v13's `config-v13.sh`, RB-1b). Route (B) is not taken. The two routes are kept below as\n"
     "the reconciliation fixer described them.\n"),
    ("**(B) Branch at `18345e2b`; no merge.** The branch starts",
     "**(B) Branch at `18345e2b`; no merge** (not taken: 97a). The branch starts"),
    ("**R1, the records commit** (docs only; over the merge under (A), over commit 2 under (B)), holds [S]:",
     "**R1, the records commit** (docs only; over the merge, answer 97a), holds [S]:"),
    ("2026-12-11 under 89a and, if Q-155-50 is so answered, its dated text and companion list, each byte-identical to the",
     "2026-12-11 under 89a and the dated text and one-row list of 2026-12-11 under 93a (`rb2a/dated-2026-12-11-commit1-stepc/`), each byte-identical to the"),
    ("is [LOST]. The backup push follows each of commit 2, the merge (under (A)) and R1 (86a).",
     "is [LOST]. The backup push follows each of commit 2, the merge and R1 (86a)."),
    ("1's probe sets lost and not taken at B-1's step d; the rows admitted in them not read),\n"
     "byte-identical to the text logged before the redo's reference run, and its README names",
     "1's probe sets lost and not taken at B-1's step d; the rows admitted in them not read) and\n"
     "the dated text and one-row list of 2026-12-11 under answer 93a (commit 1's step-c admission),\n"
     "byte-identical to the texts logged before the redo's reference run, and its README names"),
    ("**New B-1 probes**, among them review item 2-5's destructured and rest parameter shadowing a body name and, if section 6.1's proposal is taken, K14's shapes (the set `SESSION-RESPONSE-rb2a-draft.md` decision 9 names): equal to commit 1 and to the edition.",
     "**New B-1 probes** (`s155/b1probes/probes/`), among them review item 2-5's destructured, defaulted and rest parameters shadowing a body name (`ff2-*`), the duplicate-parameter shapes no redo commit moves (`dup-*`; the sloppy generator and async shapes, which only commit 2 moves, are left to step a's `J000072`/`J001979` and step d's vectors, since under 99a they would DIFF at commits 1 and 1a), and under answer 95a K14's shapes (`blockargs-*`) and the dynamic functions (`dynfn-*`): each MATCH against its manifest (99a), equal to commit 1. **Snippets** (`s155/b1probes/snippets-1-2/`, 94a): equal to commit 1 and to the reference."),
    ("If Q-155-55 (RB-1's former Q-155-48) is answered \"Admitted and predicted\", the moves this section predicts against commit 1 (`J000072`,\n"
     "`J001979` sloppy at K; `ee0097`, `ee0111`, `ee0147` at d; the two revised tests at c) are written as rows of commit 2's\n"
     "allow file before its first gated step, and the design of commit 1a names its own (the revised test, failed at 1 and\n"
     "passing at 1a); this text does not write those files.",
     "Answer 98a (Q-155-55, \"Admitted and predicted\") makes the moves this section predicts against commit 1a the rows of\n"
     "commit 2's allow file, written before its first gated step (section 4.1); commit 1a's own row is in `design-1-1c.md`\n"
     "section 8.4. (The first text also named \"the two revised tests at c\": they pass at commit 1a and at commit 2, so they\n"
     "do not move and take no row; RB-1b's correction.)\n\n"
     "### 4.1 Commit 2's allow file under answer 98a\n\n"
     "Form and writing as `design-1-1c.md` section 8.4: the session writes the file at RB-5 before commit 2's first gated\n"
     "step, each previous answer copied from commit 1a's `rows.tsv`, and leaves out any row whose previous answer is not the\n"
     "one predicted here. Each new answer is admitted against the reference by the hashed list (the addenda of 2026-12-05\n"
     "and 2026-12-06).\n\n"
     "| Step | Key | Previous (commit 1a) | Now (commit 2) | Design reference |\n|---|---|---|---|---|\n"
     "| a | `a|K|J000072|sloppy` | refused, `Duplicate parameter name not allowed in this context` | accepted | section 4 step a; 50a; 59a |\n"
     "| a | `a|K|J001979|sloppy` | refused, the same message | accepted | section 4 step a; 50a; 59a |\n"
     "| d | `d|vec|syntax/functions-and-classes/ee0097/0001` | classified divergence, `error: SyntaxError` | match, the expected value | section 4 step d; 53a |\n"
     "| d | `d|vec|syntax/functions-and-classes/ee0111/0001` | as ee0097 | as ee0097 | section 4 step d; 53a |\n"
     "| d | `d|vec|syntax/functions-and-classes/ee0147/0001` | as ee0097 | as ee0097 | section 4 step d; 53a |\n\n"
     "Step b: part C's reading of the same two K moves (59a, admitted at part C by the 2026-12-08 file) is v13's step-b\n"
     "comparison; if it gives a previous-commit row for them, that row's key and answers are copied into the file with the\n"
     "same design reference [open: the key form is v13's]. Steps c and e: no row (section 4)."),
    ("Commit 2's step c is 90a's and its moves are admitted. Q-155-49 and Q-155-50 (`design-1-1c.md` section 9) decide which\ncommit commit 2 sits over.",
     "Commit 2's step c is 90a's and its moves are admitted. Q-155-49 and Q-155-50 (`design-1-1c.md` section 9) decided which\n"
     "commit commit 2 sits over (answers 92a and 93a: commit 1a). **Both points below are answered** (2026-12-11): 6.1 by\n"
     "95a (its first option), 6.2 by 97a (its first option)."),
    ("**The proposal** [S, drafted, not decided]:", "**The proposal** [S; taken by the owner's answer 95a, and carried out at RB-1b: `s155/b1probes/`, probes `blockargs-*` and `dynfn-*`, with the window-1 check `s155/b1probes/work/window1-check.out`, no hit]:"),
    ("**The point** [drafted, not decided]:", "**The point** [answered by 97a: route (A)]:"),
])
print("edited: design-1-1c.md, design-2.md")
