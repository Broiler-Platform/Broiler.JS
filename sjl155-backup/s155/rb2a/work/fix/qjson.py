# RB-2a fixer: builds the two drafted questions' JSON (python3 -I qjson.py > out)
import json
q50 = ("SJL-15.5 (Q-155-50): at A-3, commit 1 was made first and gated after. Its step c failed one compiler test, "
       "PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype, whose program writes super.x inside a "
       "plain function-valued property (run: function () {...}), which the specification, and now the shared library, "
       "refuses at the parse. Your answer 48d revised the test 'in commit 1's follow-up' (commit 1a). The redo gates each "
       "candidate before committing it, so the redone commit 1, which by 48d's words does not carry the revision, would "
       "fail that test at both takings of step c, which 90a sends to you as a stop (a fail-then-pass taking would be read "
       "as host timing). Seen before writing: the merged 2026-12-04b dated file (48d and its item 5), the redo's paper "
       "design of commits 1 to 1c (s155/rb2a/design-1-1c.md), scripts v13's admission list (s155/v13) and the test at "
       "Broiler.JS 18345e2b. How should the redone commit 1's step c treat that test?")
q51 = ("SJL-15.5 (Q-155-51): A-3's commits 1a to 1c each fixed what the commit before had got wrong or left, as the "
       "session's readings recorded them. 1a fixed V046, the indirect eval's missing caller records (reading (h)), and cut "
       "the retained parse to a map (reading (i), 'if commit 1a's comparison shows no move from it'). 1b narrowed 1a's "
       "empty caller list, held through evaluation, to the compile alone (reading (n)), and so brought four ambiguous "
       "crefs (CS0419). 1c qualified those crefs (reading (o), which also made any new build warning a stop from then "
       "on). Under your 87a the redo re-derives commits 1 to 1c on paper. Its design (s155/rb2a/design-1-1c.md) can "
       "write commit 1 without those defects: V046's empty list held around the indirect eval's compile only, the map as "
       "the only retention, and no second Eval overload, so no ambiguous cref. A reading changed after runs were seen is "
       "yours, and so is how reading (i)'s condition is read when there is no 1a comparison. So is a change outside the "
       "compiler folder: commit 1 changes, with a record behind them, the parser facade's per-request model flag "
       "(PR-155-6, 48a) and the bridge's pieces moving out of Bridge/ (PR-155-5); and, with none, their new home "
       "Broiler.JavaScript.Parser/SharedSyntax/ (the compiler folder was the alternative) and, under the first and third "
       "options, an engine seam for the indirect eval's compile-only extent (a new internal "
       "JSContext.EvaluateIndirectEvalCode, CompileDirectEvalCodeAt carrying the records, and JSGlobal's eval calling "
       "it). Seen before writing: the merged 2026-12-04b and 2026-12-05 dated files (readings (h), (i), (n), (o), (p)), "
       "the redo's facts and code map (s155/rb2a/facts-1-2.md, code-map-1-2.md) and the code at Broiler.JS 18345e2b. "
       "Should the redo write the known defects again, so that each commit re-earns its recorded answers?")
doc = {"questions": [
 {"header": "Q-155-50", "multiSelect": False, "question": q50, "options": [
  {"label": "Admit it at commit 1, revise at 1a (Recommended)",
   "description": "A dated text with a one-row list, written and hashed before the redo's reference run, admits at the "
   "redone commit 1's step c exactly that test failing with a SyntaxError at the parse. Commit 1a then revises it as "
   "48d says. Any other step-c result is read as 90a reads it (a fail-then-pass is host timing; both takings failing "
   "stops); that test failing at 1a or later stops. Scripts v13 admit no step-c test today, so they gain that reading, "
   "reviewed and self-tested before the reference run. Keeps 48d's words; commit 1 carries one known failing test, as "
   "A-3's did."},
  {"label": "Revise it in commit 1",
   "description": "Commit 1 carries the revision itself, so its step c has no known failure, and commit 1a has nothing "
   "left and is not made (with Q-155-51's first option). Departs from 48d's 'in commit 1's follow-up'."},
  {"label": "Stop and ask at the run",
   "description": "Nothing is filed now. The redone commit 1 fails that test at both takings of step c, as predicted, "
   "and the case comes to you then."}]},
 {"header": "Q-155-51", "multiSelect": False, "question": q51, "options": [
  {"label": "Recorded order, defects not re-made (Recommended)",
   "description": "The redone commits keep the recorded order and purposes, but none writes a defect a later commit is "
   "known to fix. Commit 1 carries V046's fix, the map and the compile-only extent from the start; 1a carries 48d's "
   "revision; 1b and 1c, left with nothing to change, are recorded as not made, with their reasons, never made empty. "
   "Reading (i)'s condition is read at commit 1's own comparison against the reference: a move the map explains stops, "
   "and keeping the retention for part J comes to you. Reading (o)'s warning stop applies from commit 1. The paths "
   "outside the compiler folder are as the design lists them. V046 is then predicted to move at commit 1, as the list "
   "allows. Departs from 87a's 'commits 1 to 1c' (two not made)."},
  {"label": "Re-create each as recorded",
   "description": "Commit 1 with V046's defect and the whole parse retained; 1a with V046 fixed, its list held through "
   "evaluation, the map and 48d's test (unless Q-155-50 moves the test into commit 1); 1b narrowing the list's extent "
   "(by a second Eval overload, as the four ambiguous crefs suggest), with its four warnings; 1c qualifying the crefs. "
   "Every recorded answer is re-earned; two commits knowingly carry defects."},
  {"label": "One commit 1, then 2",
   "description": "Commits 1a to 1c, and 48d's revision, fold into one commit 1, which then has no known step-c "
   "failure, so Q-155-50 is moot. Departs from 87a's 'commits 1 to 1c' and from 48d's 'in commit 1's follow-up'."}]}]}
s = json.dumps(doc, indent=2, ensure_ascii=False)
json.loads(s)
print(s)
