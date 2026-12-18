# questions.py (python3 -I), RB-2b fix round 3, 2026-12-11, paper only (fix round 2's work/fix2/questions.py with Q-155-58's
# counts re-derived for the 13 snippets fix round 3 added, seven of them moves, and its option 1 no longer naming 3a-36,
# which is predicted unmoved; Q-155-59 and Q-155-60 unchanged).
# Fix round 2's header follows.
# questions.py (python3 -I), RB-2b fix round 2, 2026-12-11, paper only. The one source of RB-2b's three owner questions,
# numbered by the session: Q-155-58 (RB-2b's first), Q-155-59 (second), Q-155-60 (third); NEXT_Q Q-155-57 is RB-1b's
# (node-departing B-1 probes, rb2a/SESSION-RESPONSE-rb2a-draft.md). Writes, run from rb2b/:
#   work/fix3/questions-rb2b.json   the three AskUserQuestion entries (question, header, multiSelect, options)
#   work/fix3/sec-questions.md      the markdown section body spliced into design-3a.md section 10 and the session response
# and checks each question is at most 1000 characters, has 3 options, the recommended one first, and a Blocks line.
import json

Q = [
 {
  "id": "Q-155-58", "was": "first", "title": "3a's designed moves at step d",
  "blocks": "3a's allow file and its first gated step (RB-6). Ask after this design's review (options 2 and 3 name its rows) and before RB-6.",
  "question": (
   "Q-155-58 (SJL-15.5 B-1 redo, commit 3a). The redone 3a design predicts that 29 step-d snippets move against commit 2. "
   "23 move toward the edition: 22 of 3a's own (among them y04, undefined:function -> function:function, the answer 76a "
   "recorded as design and edition) and one row of RB-1b's s12-blockargs (K1/K14's non-simple arrow, THROWS TypeError -> "
   "function|fn). 6 move away: 3 re-derived under 77a's residual names (RS2 escape; program-scope walk, twice) and 3 the "
   "design's own (deep tail recursion, twice; an arrow's eval var read after it returned). The records' rule: 94a 'a "
   "snippet a commit is designed to move stops that step and comes to the owner as Q-155-7'; 77a sends the away shapes to "
   "Q-155-7 at step d; K1's and K14's 'no row' moves stop; 98a allows a move only if admitted against the reference and "
   "predicted, in an allow file written before 3a's first gated step. B-1's own admissions (78a/78b) are lost. How should "
   "the 29 moves be read?"),
  "options": [
   ("Ask at the stop (Recommended)",
    "Nothing is admitted now: 3a runs, stops at step d, and Q-155-7 then carries the observed answers by name, with a "
    "dated text and a retake after. Departs from no record; several commit-2 answers here are still paper inferences "
    "(3a-18, 3a-32, 3a-34, 3a-43 to 3a-47)."),
   ("Admit the toward moves",
    "Before 3a's first gated step a dated text admits the 23 toward rows at their edition answers; the 6 away rows still "
    "stop as Q-155-7. For those 23 rows it departs from 94a, from 74a ('any remaining move is Q-155-7'), from R-4 (no "
    "pre-admission) and from the K1/K14 'no row' stop."),
   ("Admit all 29 by row",
    "As the second option, and the 6 away rows are admitted as known wrong answers for 3b or later engine work. Also "
    "departs from 77a ('Record the three shapes as known wrong answers that go to Q-155-7 at step d')."),
  ],
  "notes": [
   "The departures in full. Option 2 departs from 94a (\"a snippet a commit is designed to move stops that step and comes "
   "to the owner as Q-155-7\"), from 74a (\"any remaining move is Q-155-7\"), from R-4's not-taken (\"asking the owner to "
   "pre-admit the predicted moves\", rules line 399) and, for the moves under K1 and K14, from predeclared.md section 7's "
   "\"A move under a K marked **no row** stops the step\". Option 3 departs as option 2 for all 29 rows and also from 77a for "
   "the away rows. 79a is no precedent for option 3: it admitted four rows \"at their edition answers\" only, never a "
   "wrong answer, and 89a records 79a's rows as \"not read\".",
   "Why option 1 is recommended: it departs from no surviving word (94a, 74a, 77a, R-4, K1/K14), and the commit-2 answers "
   "marked [inference, medium] in section 5.2 (the moves `3a-18`, `3a-32`, `3a-34` and `3a-43` to `3a-47`; `3a-36`, `3a-41`, "
   "`3a-48`, `3a-49` and `3a-50` are predicted unmoved and would move only if commit 2's observed answer differs; section 11 risk 7) are read at RB-4/RB-5 "
   "first, so an admission written before RB-5 could name wrong previous answers. Q-155-7 then lists every known residual "
   "by name with its D2 snippet answers (F9-R, rules line 402).",
   "Not offered: \"Leave K14 unmoved at 3a\" (3a makes only the eval changes, FF5 and RS2's SloppyDirectEval with V015 and "
   "`ff5/0004`; the block-function `arguments` lowering waits). It changes 3a's route, not the reading of its moves, and "
   "departs from 74a's \"a new lowering for the block-function `arguments` binding\"; the owner can still give it as a "
   "free answer.",
   "Seen before drafting: 74a, 76a, 77a, 79a, 89a, 94a, 95a, 98a, 99a; rules lines 399, 402, 410, 428; predeclared.md "
   "section 7 (K1, K14 and the K rule) at `18345e2b`; transcript L1024; the recovered report's correction C (3a's 132 "
   "previous-commit NOTEs at B-1); node v22's answers (`rb2b/work/design3a/node-answers.tsv`); the base's bridge rule "
   "(`BridgeScopes.cs` L27-33, L205-206). Interplay: Q-155-59 decides whether 7 of the toward rows (the y04 snippets) run "
   "at step d at all; RB-1b's Q-155-57 (the held B-1 probes where node departs from the edition) bears on the same "
   "family; RB-1b's probe `blockargs-arrow-non-simple-after` would stop commit 1 first (F-2). The allow draft's conditional "
   "rows are labelled `Q-155-58` (and `Q-155-59` for the y04 rows).",
  ],
 },
 {
  "id": "Q-155-59", "was": "second", "title": "y04's surviving text in snippets that run at step d",
  "blocks": "the step-d snippet set's hash, which must precede RB-4; ask with RB-1b's Q-155-57, before RB-4. Until answered, `3a-01` to `3a-08` stay out of `snippets-3a/MANIFEST.sha256` (they are in `MANIFEST-y04-conditional.sha256`).",
  "question": (
   "Q-155-59 (SJL-15.5 B-1 redo, commit 3a). Eight of 3a's development snippets (3a-01 to 3a-08) carry the lost window-1 "
   "probe name y04: 3a-01 is y04-eval-read-nested-gated.js's program as the session transcript quotes it (L1024; "
   "byte-equality with the lost file cannot be proven), 3a-02 and 3a-03 embed that text, and 3a-04 to 3a-08 are edits of "
   "it from the y04 diagnostics' one-line descriptions. Under 94a every snippet hashed before RB-4 also runs at each step "
   "d. 89a chose 'Record lost, drop from d' (not taken: 'Hold for a copy', 'Re-write the sets on paper'); the session's "
   "89a dated text says y04's surviving text 'is not taken at step d' and that a window-1 program that reappears 'is not "
   "taken at step d under this text; whether it may be is the owner's'. May these eight snippets, or a re-writing of them, "
   "run at step d?"),
  "options": [
   ("Yes, as named (Recommended)",
    "All eight join the step-d manifest before RB-4. Reverses the dated text's step-d reading and touches 89a's not-taken "
    "'Hold for a copy'. Recommended: y04 is the one surviving program that 76a and 77a turn on, and the rule is narrow (one "
    "program, its source named)."),
   ("Re-derive from the words",
    "Rewritten from 76a's and 77a's words alone, without y04's name or text, and hashed before RB-4. Still a re-writing of "
    "a window-1 program: reverses the dated text and touches 89a's not-taken 'Re-write the sets on paper'."),
   ("Development checks only",
    "Kept as named for the D1/D2 development checks, hashed after RB-4, never run at step d. Keeps 89a and the dated text; "
    "departs from 94a, which did not take 'Development checks only'."),
  ],
  "notes": [
   "The dated text quoted (`rb2a/dated-2026-12-11-window1-lost.md`, sha256 `5dded9db...`, L174-178 and L185-186): \"a new "
   "B-1 probe or snippet is written from the correspondence rows, the predeclared list and the redo's designs; none is a "
   "re-writing of a window-1 program from its surviving name or text (89a's option not taken, \"Re-write the sets on "
   "paper\"), none carries a window-1 probe's name, and `y04-eval-read-nested-gated.js`'s surviving text is not taken at "
   "step d, as a window-1 probe or as a new B-1 probe. This reading is of step d only: it decides nothing about the "
   "development checks' snippets (the redo's D1/D2 checks), which belong to the 3a design.\" and \"a window-1 program that "
   "reappears (a copy, a re-writing) is not taken at step d under this text; whether it may be is the owner's (89a's "
   "option not taken, \"Hold for a copy\")\". 95a writes K14's B-1 probes \"from the merged words alone (no window-1 name or "
   "text)\".",
   "What each option does to the files: option 1 merges `MANIFEST-y04-conditional.sha256` into the step-d manifest before "
   "RB-4; option 2 replaces the eight by re-written snippets with no `y04` in their names and no window-1 file name in "
   "their comments, hashed before RB-4; option 3 hashes the eight after RB-4 as a separate development set that never "
   "enters the step-d manifest.",
   "Seen: 89a, 94a, 95a; the dated text above; transcript L1024 (the y04 text's sha256 `844df8c1...`).",
  ],
 },
 {
  "id": "Q-155-60", "was": "third", "title": "the residuals' fixes in the redo's 3a",
  "blocks": "3a's candidate code (RB-6), not the snippet set; ask after this design's review and before RB-6.",
  "question": (
   "Q-155-60 (SJL-15.5 B-1 redo, commit 3a). 77a kept 3a inside the compiler folder with patch 03 (a tail-call hold), "
   "recorded three away shapes as known wrong answers for Q-155-7, and wrote the engine fixes down for 3b or later engine "
   "work: 'no change outside the compiler folder now' (not taken: 'Add escape fix, then retake', 'Allow an engine fix'). "
   "It noted that for the RS2 escape 'an in-CMP option exists that reverses part of patch 01's skip'; patch 01 and that "
   "option are lost. The redone design keeps 77a's choice. Its away snippets: 3a-15 (a closure escaping its holder) and "
   "3a-25, 3a-27 (an indirect eval over a holder's frame), re-derived from 77a's names, and its own 3a-18, 3a-24, 3a-37. "
   "Should the redo's 3a fix any of them?"),
  "options": [
   ("No, as 77a (Recommended)",
    "3a stays in the compiler folder with the tail-call hold; the engine fixes E-1 to E-3 are written down for 3b or later "
    "engine work. Departs from nothing."),
   ("Escape fix in the folder",
    "A new compiler-folder fix for the escape, re-derived because the in-CMP option is lost, reviewed with its predictions "
    "before 3a: fixes 3a-15 (one candidate also 3a-18). Departs from 77a's not-taken 'Add escape fix, then retake'."),
   ("Engine fix outside",
    "E-1 in the engine's JSContext.cs (global code ends the frame walk), fixing 3a-25 and 3a-27: a path outside the "
    "compiler folder. Departs from 77a's 'no change outside the compiler folder now'."),
  ],
  "notes": [
   "Option 2's candidates [S: the redo cannot tell what patch 01's skip was, so neither is 77a's recorded option; the "
   "review chooses]: (a) partly reversing M4's exclusion of the created binding from the compile-time overlay, so a "
   "closure created in a holder sees the binding through the overlay (the frame walk is consulted first, `E/JSContext.cs` "
   "L1635-1639); its cost: the overlay reads a variable's own `Value` (L1639), so before the block runs such a closure "
   "would read `undefined`, not the enclosing binding; or (b) the compiled code calling the engine's existing capture "
   "(`JSFunction.CaptureDirectEvalBindings`) for closures a holder creates, which takes every frame on the stack "
   "(`E/CallFrames.cs` L512-529), so the review must show no closure then reads a caller's eval binding. Either fixes "
   "`3a-15`; (b) would also reach R-3a-1 (`3a-18`) [inference].",
   "Option 3 is 76a's case \"If the fix would have to go outside the compiler folder, it comes back to the owner\".",
   "Not offered: \"Both 2 and 3\" (the owner can give it as a free answer); fixes for R-3a-2 (`3a-24`, `3a-37`), which has no "
   "engine fix written beyond E-3.",
   "Seen: 76a, 77a, rules line 428, `code-map-3a.md` 5.3-5.4, this design's section 4.",
  ],
 },
]

out = []
md = []
for q in Q:
    assert len(q["question"]) <= 1000, (q["id"], len(q["question"]))
    assert len(q["options"]) == 3 and q["options"][0][0].endswith("(Recommended)")
    assert all("(Recommended)" not in o[0] for o in q["options"][1:])
    assert q["blocks"]
    for lab, desc in q["options"]:
        assert len(lab) <= 40 and len(desc) <= 400, (lab, len(desc))
    out.append({"question": q["question"], "header": q["id"], "multiSelect": False,
                "options": [{"label": l, "description": d} for l, d in q["options"]]})
    md.append("### %s (RB-2b's %s question): %s\n\n**Blocks:** %s\n\n**Question (as asked):**\n\n> %s\n\n"
              "**Options** (recommended first; label, then description as asked):\n\n%s\n\n**Notes** (not part of the "
              "question):\n\n%s\n" % (q["id"], q["was"], q["title"], q["blocks"], q["question"],
                                      "\n".join("%d. **\"%s\"**: %s" % (i + 1, l, d) for i, (l, d) in enumerate(q["options"])),
                                      "\n".join("- " + n for n in q["notes"])))
json.dump(out, open("work/fix3/questions-rb2b.json", "w", encoding="utf-8"), indent=1, ensure_ascii=False)
open("work/fix3/questions-rb2b.json", "a", encoding="utf-8").write("\n")
open("work/fix3/sec-questions.md", "w", encoding="utf-8").write("\n".join(md))
for q in Q:
    print(q["id"], len(q["question"]), [len(d) for _, d in q["options"]])
