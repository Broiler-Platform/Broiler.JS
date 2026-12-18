# The one source of the questions' texts: QUESTIONS.md's question blocks and the AskUserQuestion JSON are both
# generated from this file by build.py, so the two cannot drift apart.

Q = []

def q(num, title, question, options, blocks, extra=None):
    Q.append(dict(num=num, title=title, question=question, options=options, blocks=blocks, extra=extra or []))

q(48, "PR-155-20's lock in the redo",
  "SJL-15.5 (Q-155-48): decision PR-155-20 runs SJL-15.5's gated scratch steps 'only in window 2's idle gaps ... one "
  "at a time through the machine's one lock and launched by window 2's orchestrator'. Window 2's gate script and its "
  "lock lived in the lost scratch, and window 2's work is merged, so no idle gap, orchestrator or push-pending flag "
  "exists. The redo's scripts v13 have their own lock and idle gate (load and process checks, in window 2's form), and "
  "a stage file lists every gated stage. The first gated item is RB-3's dotnet smoke (after the self-test), then "
  "the reference run RB-4. Seen before writing: PR-155-20 and its 2026-12-08 note, answer 59c, Broiler.VM's committed "
  "gate logs, spec-v13.md 4.2 and 7.1. How should PR-155-20 read in the redo?",
  [("v13 lock is the one lock (Recommended)",
    "Every gated run on the machine, of any repository, goes through v13's lock and gate while SJL-15.5 runs; nothing "
    "else runs gated beside it. The decision's window-2 clauses are recorded as spent with window 2."),
   ("Ask again on another window",
    "As above for now; if another bundle's gated work starts while SJL-15.5 runs, a new question comes to you before "
    "either runs."),
   ("Keep PR-155-20 literal",
    "No gated step until a window-2-style orchestrator exists: RB-3's smoke, RB-4 and the rest of B-1 cannot proceed.")],
  "RB-3's dotnet smoke (the first gated item, spec-v13.md 7.1; the self-test itself is not gated), RB-4 and every "
  "later gated step.",
  ["Was RB-1's Q-155-49 (spec-v13.md section 9). Reworded from RB-1's draft: the number, the sentence on RB-3's "
   "smoke and RB-4, the spec sections in the seen line and the stage file's description in the question; the first "
   "option now says 'nothing else runs gated beside it', the second and third say when a new question comes and what "
   "cannot proceed, and the labels are shorter. The Blocks line now names RB-3's smoke, which the v13 fixer made a "
   "gated item.",
   "v13 until answered: its own lock and gate (spec 4.2, N-2); nothing gated runs."])

q(49, "The recorded defects of commits 1 to 1c",
  "SJL-15.5 (Q-155-49): A-3's commits 1a to 1c each fixed what the commit before had got wrong or left. 1a fixed V046, "
  "the indirect eval's missing caller records (reading (h)), and cut the retained parse to a map (reading (i), 'if "
  "commit 1a's comparison shows no move from it'); 1b narrowed 1a's caller list, held through evaluation, to the "
  "compile alone (reading (n)), which brought four ambiguous crefs (CS0419); 1c qualified them (reading (o), which "
  "also made any new build warning a stop). Under your 87a the redo re-derives commits 1 to 1c on paper, and its "
  "design can write commit 1 without those defects. A reading changed after runs were seen is yours, and so is how "
  "reading (i)'s condition reads with no 1a comparison. Seen before writing: the merged 2026-12-04b and 2026-12-05 "
  "dated files (readings (h), (i), (n), (o)), s155/rb2a/design-1-1c.md, facts-1-2.md and code-map-1-2.md, the code "
  "at Broiler.JS 18345e2b. Should the redo write the known defects again, so that each commit re-earns its recorded "
  "answers?",
  [("Recorded order, defects not re-made (Recommended)",
    "Order and purposes kept, but no commit writes a defect a later one is known to fix: commit 1 carries V046's fix, "
    "the map, the compile-only extent and no second Eval overload; 1a carries 48d's test revision; 1b and 1c are "
    "recorded as not made, with reasons, never made empty. Reading (i)'s condition is read at commit 1's own "
    "comparison with the reference; reading (o)'s warning stop applies from commit 1. Departs from 87a's 'commits 1 "
    "to 1c'."),
   ("Re-create each as recorded",
    "Commit 1 with V046's defect and the whole parse retained; 1a fixes V046 with the list held through evaluation, "
    "adds the map and 48d's test (unless Q-155-50 moves it into commit 1); 1b narrows the extent by a second Eval "
    "overload in JSContext.cs (as the four crefs suggest), with four warnings; 1c qualifies the crefs. Every recorded answer is re-earned; two commits knowingly "
    "carry defects."),
   ("One commit 1, then 2",
    "Commits 1a to 1c and 48d's revision fold into one commit 1, which then has no known step-c failure, so Q-155-50 "
    "is moot. Departs from 87a's 'commits 1 to 1c' and from 48d's 'in commit 1's follow-up'.")],
  "RB-2's acceptance of design-1-1c.md and the commit list of RB-5a's brief; RB-3 only through Q-155-50 (this "
  "question's third option makes Q-155-50 moot, so v13 then needs no step-c admission reading). Not RB-4's runs.",
  ["Was RB-2a's Q-155-51. The paths outside the compiler folder, which its text also carried, are now Q-155-53, a "
   "question of their own (RB-2a verifier's problem 4: these options gave no way to decline them).",
   "Under the first option, if commit 1's comparison shows a move the map explains, the stage stops (Q-155-7) and "
   "reading (i)'s alternative ('keep the retention and measure it at part J') comes to the owner "
   "(design-1-1c.md 3.4)."])

q(50, "Commit 1's step-c test (48d)",
  "SJL-15.5 (Q-155-50): at A-3, commit 1 was made first and gated after. Its step c failed one compiler test, "
  "PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype, whose program writes super.x inside a "
  "plain function-valued property (run: function () {...}), which the specification, and now the shared library, "
  "refuses at the parse. Your 48d revised the test 'in commit 1's follow-up' (commit 1a). The redo gates each "
  "candidate before committing it, so a redone commit 1 without the revision fails that test at both takings of step "
  "c, which 90a sends to you as a stop (a fail-then-pass would be read as host timing). Scripts v13 admit no step-c "
  "test today. Moot if commits 1 to 1c fold into one commit 1 (Q-155-49's third option). Seen before writing: the "
  "merged 2026-12-04b dated file (48d, item 5), s155/rb2a/design-1-1c.md, scripts v13's admission list, the test at "
  "Broiler.JS 18345e2b. How should the redone commit 1's step c treat that test?",
  [("Admit at 1, revise at 1a (Recommended)",
    "A dated text with a one-row list, hashed before the reference run, admits at commit 1's step c exactly that test "
    "failing with a SyntaxError at the parse; 1a revises it as 48d says. Other step-c results read as 90a reads them; "
    "that test failing at 1a or later stops. v13 gains a step-c admission reading, reviewed and self-tested at RB-3, "
    "before RB-4. Keeps 48d's words."),
   ("Revise it in commit 1",
    "Commit 1 carries the revision, so its step c has no known failure; 1a then holds nothing and is not made (with "
    "Q-155-49's first option). No v13 change. Departs from 48d's 'in commit 1's follow-up'."),
   ("Stop and ask at the run",
    "Nothing is filed now. Commit 1 fails that test at both takings, as predicted; RB-5a stops there and the case "
    "comes to you.")],
  "Under its first option: RB-3 (v13's `mk-admit-v13.py` and `check-step-v13.py` gain the step-c reading, reviewed and "
  "self-tested before RB-4) and the dated text and one-row list logged before RB-4 (design-1-1c.md 9.1). Under every "
  "option: RB-5a's commit 1 step c. Moot under Q-155-49's third option.",
  ["Was RB-2a's Q-155-50 (same number and options; the text is shortened, names v13's missing step-c admission "
   "and says when it is moot; the first label is shortened)."])

q(51, "89a's snippets at step d",
  "SJL-15.5 (Q-155-51): your 89a keeps at step d 'the engine vectors, the bundle's probes and new B-1 probes and "
  "snippets written and hashed before any run'. The lost B-1 ran its snippets only in its development checks (the "
  "recovered B-1c2r report's dev-check lines), never at step d. Scripts v13 read 89a's words literally until you "
  "answer: the snippet set, hashed before RB-4's first locked step, runs at every step d, the reference run's (RB-4) "
  "included, and each snippet's output is a row compared like any other (a move outside the list stops). Unless you "
  "answer before RB-4, its step d is taken that way; a later 'development checks only' answer drops those rows from "
  "every comparison without retaking it. Seen before writing: 89a, the recovered B-1c2r run report (L111-127), "
  "spec-v13.md 2.6 and 5.1. How should 89a's 'snippets' read?",
  [("At step d as well (Recommended)",
    "Every snippet set hashed before RB-4 runs in the development checks and at each step d, the reference's "
    "included; each output is compared like any row, so a move outside the list stops: a snippet a commit is designed "
    "to move stops that step and comes to you as Q-155-7, since the list names no snippet. Compares more than the "
    "lost B-1 did. v13's current setting."),
   ("Development checks only",
    "As the lost B-1: snippets run only in the ungated development checks and step d compares none. Compares less: a "
    "snippet's move shows only in a development check, never as a gated row a stop rests on.")],
  "RB-4's step d (taken under the first option unless answered before it; the second, if answered after RB-4, drops "
  "the snippet rows from the comparisons without retaking it) and every later step d.",
  ["New: neither package numbered it. RB-1's withdrawn draft (development checks only as the default, said not to "
   "block RB-4) compared less and would have taken RB-4's step d under the session's reading; RB-1's verifier, "
   "checks 5/6.",
   "v13: `SNIPPETS_RULE=dev-and-d` (first option) until answered; `dev-only` ready (second option)."])

q(52, "New probes of K14's shapes and of dynamic functions",
  "SJL-15.5 (Q-155-52): your 89a drops window 1's probe sets from step d, keeps 'new B-1 probes and snippets written "
  "and hashed before any run', and did not take 'Re-write the sets on paper'. Two checks were measured at B-1 only by "
  "window 1's sets: K14's family (a block function named arguments in a non-arrow function, in an arrow with "
  "non-simple parameters, and its copy-out; 'no row', expected no move) and 2026-12-04b item 4's 'dynamic functions "
  "unmoved' (SharedSyntaxBridge.CheckDynamicFunction; window 1's k04-dynfn). The session proposes new probes of "
  "those shapes written from the merged words alone, with no window-1 name or text, each expected not to move. They "
  "check what the lost sets checked, so they may read as near the option not taken. Seen before writing: the "
  "predeclared list's sections 6 and 7, answers 32-34 and 48c, the 2026-12-04b dated file's item 4, "
  "s155/rb2a/design-2.md 6.1, spec-v13.md 2.6. How should step d cover these two checks?",
  [("New probes, merged words only (Recommended)",
    "The session writes K14-shaped and dynamic-function probes from the merged words alone, with node v22's answers, "
    "hashed with the other new B-1 probes before RB-4; each is expected not to move at any redo commit. v13's "
    "requirement of at least one dynamic-function probe stands."),
   ("No such probes at step d",
    "Step d reaches these checks only through the vectors and the bundle's probes; 'dynamic functions unmoved' is "
    "recorded as unmeasured at step d under 89a, and v13's dynamic-function-probe requirement is removed (reviewed "
    "and self-tested before RB-4). Compares less."),
   ("Write them; you read first",
    "As the first, but you read the probe list before it is hashed, and RB-4 waits for your reading.")],
  "The B-1 probe manifest, hashed before RB-4's first locked step (so RB-4); under the second option a v13 change "
  "self-tested before RB-4; RB-2a's decision 9(e) and design-2.md section 4's step d.",
  ["Merges two drafts: design-2.md 6.1's K14 proposal (RB-2a's reconciliation fixer, no number) and the dynamic-"
   "function probe that spec-v13.md 2.6 item 4 requires (v13's conditional NEXT_Q, dynamic functions). The same "
   "reading of 89a's not-taken option governs both, so one answer settles both; the conditional stays only for the "
   "case that a probe cannot be written (section 6 below).",
   "K14's window-1 probes are 'q01, q02, q04; x02, x05-x08, y03, y04, y06; z01-z14' (predeclared list section 7); "
   "none of their names is used, and no surviving text of one is read. spec-v13.md 2.6 item 4 once cited k04's items "
   "8 and 22 as examples of the dynamic-function forms; it now says the dynfn- probes are written from 12-04b item "
   "4's merged words alone, never from window 1's k04 items, their names or their texts (reconciliation fixer)."])

q(53, "Paths outside the compiler folder",
  "SJL-15.5 (Q-155-53): the re-plan makes a change outside the compiler folder yours. The redone commit 1 changes, "
  "with a record behind them, the parser facade's per-request model flag (PR-155-6, 48a) and moves the bridge's "
  "pieces out of Bridge/ (PR-155-5). With none: their home Broiler.JavaScript.Parser/SharedSyntax/; two internal "
  "engine members in JSContext.cs (CompileDirectEvalCodeAt carrying a direct eval's caller records; "
  "EvaluateIndirectEvalCode holding the indirect eval's empty list around its compile only, reading (n)); and "
  "JSGlobal.cs's eval calling the latter. The in-folder routes' costs are in the options. Under Q-155-49's second "
  "option, 1b's second Eval overload changes JSContext.cs whatever the route; under its first, the third route below "
  "gives up the compile-only extent it names. Seen before "
  "writing: PR-155-5, PR-155-6, 48a, readings (h), (n), (o), s155/rb2a/design-1-1c.md 3.1 and 3.1a, code-map-1-2.md "
  "D-1, the code at Broiler.JS 18345e2b. Which route should commit 1 take?",
  [("As drafted (Recommended)",
    "One home for the pieces in Parser/SharedSyntax/ (one message table; the three new texts reach P and K alike), "
    "the two engine members and JSGlobal.cs's call. Every recorded reading kept and no duplicated code; adds four "
    "unrecorded parser files and new internal engine surface."),
   ("In the folder where readings survive",
    "The pieces copied into Compiler/Syntax/, the bridge keeping its copy and the three texts added to both "
    "(Bridge/BridgeMessages.cs changes); a compiler-held holder for the direct eval's records; a compiler copy of "
    "Eval's body for the indirect eval. Engine unchanged; JSGlobal.cs still changes; two copies to keep equal; keeps "
    "the bridge's copy, which may read as short of PR-155-5's 'out of Bridge/' (a reading, yours)."),
   ("Only recorded paths outside",
    "As the second, but the three texts in the compiler's copy only (P keeps 'Unexpected token {0}' for them) and "
    "the indirect eval's empty list held through evaluation from state the engine already holds: no engine, globals "
    "or new parser file, but reading (n) is given up (1a's extent), and the empty list may reach compiles that eval "
    "code starts while running, such as a Function constructor's body (not traced).")],
  "RB-2's acceptance of design-1-1c.md (sections 3.1, 3.3 and 10 are re-cut to the answer before the review closes) "
  "and RB-5a's commit 1 (its path-guard list).",
  ["New as a question: design-1-1c.md 3.1a (RB-2a's reconciliation fixer) offered it without a number. Before, the "
   "paths sat in RB-2a's Q-155-51 text (now Q-155-49) with no option to decline them.",
   "Under Q-155-49's second option the indirect eval's extent follows the lost 1b's route through JSContext.cs "
   "(a second Eval overload) whatever this answer; this question then governs the pieces' home and the direct "
   "eval's records only.",
   "Route (e3) of design-1-1c.md 3.1a (a one-shot set by ValidateIndirectEval) is not offered: it leaks the list into "
   "a later compile on a code-cache hit, a known fault (RB-2a decision 5(b)). Mixed choices per path remain open to "
   "the owner's own answer ('Other')."])

q(54, "The branch's base and commit 2's merge",
  "SJL-15.5 (Q-155-54): your 87a orders 'commit 2 with merge and R1'. The lost branch started at A-2's base 783e5759, "
  "and main was merged in after commit 2 (merge 0c54e7f2). Main is now 18345e2b, which contains 783e5759 and differs "
  "from it only under docs/ (258 paths, B-0's records). The two paper drafts disagree: RB-2a's design took a base at "
  "783e5759 with a merge after commit 2; RB-1's scripts v13 were written for a base at 18345e2b with no merge. v13 "
  "now gates no redone commit until this is answered, and makes no merge object. Seen before writing: 87a, the loss "
  "inventory's branch row, s155/rb2a/design-2.md 3.0, spec-v13.md 5.8, read-only git at Broiler.JS (783e5759 an "
  "ancestor of 18345e2b; the 2026-12-08 frozen file absent at 783e5759). Where should the redo's branch start, and is "
  "main merged?",
  [("Base 783e5759, merge after 2 (Recommended)",
    "As 87a's words and the lost branch: commit 1's parent tree is the reference's, so each comparison with the "
    "reference holds the redo's changes alone. Main is merged after commit 2 (docs only, no gated step), R1 over it. "
    "v13 first gains, reviewed and self-tested: the 2026-12-08 frozen file allowed absent before the merge, and a "
    "merge procedure."),
   ("18345e2b, no merge",
    "v13 as written: each candidate carries B-0's docs and the 2026-12-08 frozen file; no merge object; 87a's 'with "
    "merge' read as met by containment. Each comparison with the reference also spans 258 docs paths, none of which "
    "a step reads from the candidate's tree (checked by read-only git: v13 takes the part-C tools and records under "
    "docs/ from a pinned commit, and no code outside docs/ reads these paths).")],
  "RB-5a's first gated step (v13's `WORK_BASE_RULE`; under the first option also the frozen-file allowance, "
  "self-tested before that step) and commit 2's close in RB-5 (the merge procedure, under the first option).",
  ["New as a question: spec-v13.md 5.8 and design-2.md 6.2 left it to the questions writer. It absorbs v13's "
   "withdrawn conditional 'NEXT_Q, merge'; the case of a main that moves is a narrower conditional (section 6).",
   "The first option is recommended because it follows 87a's words and the recorded branch shape, and keeps commit "
   "1's parent tree equal to the reference's. A docs-read risk is not among its reasons: by read-only git (`git diff "
   "--name-status 783e5759 18345e2b`: 255 added, 3 modified, all 258 under docs/), none of the paths v13 reads from "
   "a candidate's own tree (the probe runner run_probes.sh with prelude.js and epilogue.js, closure-suites.txt, the "
   "parse-corpus tool's folder) is among them; the part-C tools (classify_c.py, codes-aid/), 41c's dated file and the "
   "lists, which are among them, v13 takes from PARTC_COMMIT by git show or git archive; and outside docs/ `git grep "
   "sjl-15-001 18345e2b` finds the bundle named only in comments, a generator script's text and conformance/vectors' "
   "notes, none reading these paths (reconciliation fixer). Its cost is two v13 changes, both on paper and "
   "self-tested before they are used.",
   "Under the second option the merge message (design-2.md 3.0) is not used and MERGE_RULE stays `refuse`."])

q(55, "A move against the previous commit (PREV_RULE)",
  "SJL-15.5 (Q-155-55): every gated step compares the commit with the reference at 783e5759 and with the commit "
  "before it (the dated files of 2026-12-04b to 2026-12-06). How the lost scripts v12 told an allowed move against "
  "the previous commit from a stop is not recorded anywhere that survives: 3a's step d carried 132 'allowed' notes "
  "against commit 2 and 3b's carried four from 79a's allow file, but the rule that produced 3a's is lost. Against the "
  "reference nothing changes: a move outside the hashed list stops. Seen before writing: the B-1c2r run report (its "
  "step-d diff and correction C), the reconstruction's 79a and 82a, the merged predeclared list and dated files, "
  "spec-v13.md 2.1 and 2.2. How should v13 read a move against the previous commit?",
  [("Admitted and predicted (Recommended)",
    "Allowed only when its new answer is admitted against the reference and the commit's reviewed design predicted "
    "it, in the commit's allow file written before its first gated step (79a's form); anything else stops (Q-155-7). "
    "Strict; 87a requires the predictions, and this option files them as allow rows, written at RB-2's acceptance."),
   ("Reference only",
    "Moves against the previous commit are recorded as notes and never stop; only the reference comparison decides. "
    "Fewer stops, but a commit can undo an earlier commit's admitted move unseen."),
   ("Admitted against the reference",
    "Allowed whenever the new answer is admitted against the reference, with no allow file. Fewer files, but an "
    "unpredicted listed move passes.")],
  "Every redone commit's gated steps (RB-5a onward); the allow files RB-2 writes at acceptance (RB-2a decision 17).",
  ["Was RB-1's Q-155-48 (spec-v13.md section 9). The question is RB-1's but for the number and the seen line; the "
   "options are RB-1's, condensed, the first option's last sentence reworded to say how the predictions 87a requires "
   "are filed (as allow rows, at RB-2's acceptance).",
   "v13: `PREV_RULE=strict` until answered (every move against the previous commit a STOP); "
   "`admitted-predicted`, `reference-only`, `admitted` ready."])

q(56, "How step d reads the new B-1 probes",
  "SJL-15.5 (Q-155-56): under your 89a, step d runs new B-1 probes written and hashed before any run, each with its "
  "expected answer (the edition's, from node v22) in a hashed manifest. In the lost B-1, those probes' moves were read "
  "against their expectations as MATCH/DIFF, 'toward, outside the list check' (carry-forward 25, kept and applied at "
  "B-1c2r), so a designed move toward the specification never stopped a step. The predeclared list names no B-1 "
  "probe. Scripts v13 read them strictly until you answer: every designed move would stop and come to you as Q-155-7. "
  "Seen before writing: the reconstruction's carry-forward 25, the recovered B-1c2r run report (its 'b1 probes: 12 "
  "MATCH' and o01-o04 lines), 89a, the predeclared list's section 6, spec-v13.md 2.6. How should step d read the new "
  "B-1 probes?",
  [("Against the manifest (Recommended)",
    "Each B-1 probe is read against its hashed expected answer as MATCH or DIFF; a DIFF stops the step; a move "
    "against the reference or the previous commit that matches the manifest is recorded, not judged by the list "
    "(v12's form, carry-forward 25)."),
   ("Every move a stop",
    "A B-1 probe move against the reference or the previous commit stops the step whatever the manifest says; each "
    "designed move comes to you as Q-155-7. v13's current setting."),
   ("Admitted when predicted",
    "A move is admitted only when the commit's allow file names it and it matches the manifest; anything else stops. "
    "Needs Q-155-55's first option (the allow file); under its other options it reads as 'Every move a stop'.")],
  "Every redone commit's step d (RB-5a onward). Not RB-4's run: the reference only records the B-1 probe rows; how a "
  "move is read first arises at the first redone commit's step d.",
  ["Was RB-1's provisional Q-155-50 (OWNER-QUESTIONS-v13.md). Text tightened: 'each with the answer the commit's "
   "design expects' now reads 'its expected answer (the edition's, from node v22) in a hashed manifest', as RB-2a's "
   "decision 9 writes the probes.",
   "v13: `B1PROBE_RULE=strict` (second option) until answered; `manifest` (first option) ready. The third option "
   "is not implemented in v13; if taken, it is written, reviewed and self-tested before RB-5a."])

CALLS = [[48, 49, 50, 51], [52, 53, 54], [55, 56]]
