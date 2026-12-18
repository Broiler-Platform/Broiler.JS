T = "<the two attribution trailers, exact, last: inserted only into the message file written at commit time ($TRAILERS_FILE), which the message check reads>"
E = [
("(a candidate's callee is such an Identifier \"through any number\nof ParenthesizedExpressions\", `SemanticModel.cs` L1378-1382 [code];",
 "(a candidate's callee is such an Identifier \"through any number\nof ParenthesizedExpressions\", `SemanticModel.cs` L1379-1381 [code];"),
# section 2 stop wording
("""[inference]. So the redone commit 1, carrying no test revision, would stop at step c on 48d's test (Q-155-48).""",
 """[inference]. So the redone commit 1, carrying no test revision, would fail 48d's test at both takings of step c, which
90a sends to the owner as a stop (a fail-then-pass taking would be read as host timing) (Q-155-50)."""),
# 3.4 reading (i) condition
("""this is commit 1's form from the start, and reading (i)'s condition ("if commit 1a's comparison shows no move from it")
has no comparison to read; that is one of the points the question puts.""",
"""this is commit 1's form from the start, and reading (i)'s condition ("if commit 1a's comparison shows no move from it")
is then read at **commit 1's own comparison against the reference**: no move outside section 8.1's predictions that the
map (in place of the whole retained result) explains. If one shows, the stage stops (Q-155-7) and reading (i)'s
alternative ("keep the retention and measure it at part J") is the owner's. Q-155-51's first option puts exactly this
reading of the condition to the owner, since it changes a recorded reading after runs were seen (SharedLibraries.md
L5040)."""),
# commit 1 message
("""The request builder, the regular-expression validator, the message table with the three
texts it lacked, the parse-thread hop and the refusal move out of the parser's Bridge
folder into SharedSyntax, which the bridge's remaining callers use too (PR-155-5). The
compiler references the Frontend directly (PR-155-12). Dynamic functions' check, module
analysis and the token chains are unmoved (PR-155-6, PR-155-10, answer 48c).

The compiler's own early-error checks stay until commit 2.

<trailer line 1 removed by the RB-2a fixer, 2026-12-11: no model identifier in any file>
Claude-Session: https://claude.ai/code/session_01EvynDJNoDfZb8zqpgEWykW""",
"""The request builder, the regular-expression validator, the message table with the three
texts it lacked, the parse-thread hop and the refusal move out of the parser's Bridge
folder into SharedSyntax, which the bridge's remaining callers use too (PR-155-5). The
bridge request gains a per-request model flag, which the obsolete parser facade sets for
its whole-text parses, so they too report the model's early errors (PR-155-6). The
compiler references the Frontend directly (PR-155-12). Dynamic functions' check, module
analysis and the token chains are unmoved (PR-155-6, PR-155-10, answer 48c).

The compiler's own early-error checks stay until commit 2.
[Only under Q-155-50's first option:] PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype
fails at this commit: its program writes super.x in a plain function's body, which the
library now refuses at the parse; commit 1a revises it as the owner's answer 48d says.

""" + T),
("""super assignment targets the home object's prototype through the property cache.

<trailer line 1 removed by the RB-2a fixer, 2026-12-11: no model identifier in any file>
Claude-Session: https://claude.ai/code/session_01EvynDJNoDfZb8zqpgEWykW""",
"""super assignment targets the home object's prototype through the property cache.

""" + T),
("""- **1b**: the extent narrowed to the compile through a second `JSContext.Eval` overload, which makes the four crefs
  ambiguous (CS0419) [inference: `code-map-1-2.md` section 4].""",
"""- **1b**: the extent narrowed to the compile (by a second `JSContext.Eval` overload, as the four ambiguous crefs
  suggest [inference: `code-map-1-2.md` section 4]; reading (o) records only the four CS0419 crefs), which makes the
  four crefs ambiguous."""),
# admissions row
("""| **new: commit 1's step c, exactly `PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype` failing with a SyntaxError at the parse** | Q-155-48 (drafted) | a new dated text and companion list, written and hashed before the redo's reference run (with the text of 89a) | **needed only if Q-155-48 is answered "Admit it at commit 1, revise at 1a"**; drafted in outline in section 9.1 |""",
"""| **new: commit 1's step c, exactly `PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype` failing with a SyntaxError at the parse** | Q-155-50 (drafted) | a new dated text and companion list, written and hashed before the redo's reference run (with the text of 89a) | **needed only if Q-155-50 is answered "Admit it at commit 1, revise at 1a"**; drafted in outline in section 9.1; v13 must read it (section 9.1) |"""),
# population facts
("""Population facts used [scan]: the parse corpus at `18345e2b` (manifest `1c534210`, 55,751 rows: 53,474 test262, 2,204
Broiler.JS, 66 Broiler.VM);""",
"""Population facts used [scan]: the parse corpus at `18345e2b` (manifest `1c534210`, 55,751 rows: 53,481 test262, 2,204
Broiler.JS, 66 Broiler.VM);"""),
("""verifiers read them and as re-derived here: **e-eval-neg** = `test/language/eval-code` (347 files, 286 direct and 61
indirect; 694 rows), **e-annexb-neg** = `test/annexB` less the 35 files that need a `$262` hook the host lacks (1,051
files; 2,102 rows), **e-class-neg** = `test/language/{statements,expressions}/class/elements` (1,534 + 1,428 = 2,962
files; 5,924 rows). Reference outcomes (passed/skipped/failed): **660/34/0, 1999/99/4, 5144/747/33**
([VERBATIM transcript L1698], as `facts-1-2.md` section 2 quotes it). Negative files by metadata: 3, 15, 706 [scan]
(the verifiers counted 6, 18 and 706 negative rows; the annexB difference is not reconciled here [open]).""",
"""verifiers read them and as re-derived here: **e-eval-neg** = `test/language/eval-code` (347 files, 286 direct and 61
indirect; 694 rows), **e-annexb-neg** = `test/annexB` less 35 files (1,051 files; 2,102 rows; the 35 are the files
`escan.js` L18 excludes by `$262.agent|IsHTMLDDA|AbstractModuleSource`, a set **inferred from the recorded count**, which
it matches by count only, not identified from any record), **e-class-neg** =
`test/language/{statements,expressions}/class/elements` (1,534 + 1,428 = 2,962 files; 5,924 rows). Reference outcomes
(passed/skipped/failed), as the lost B-1c2s verifier recomputed them: "660/34, 1999/99/4 and 5144/747/33" ([VERBATIM
transcript L1698], as `facts-1-2.md` section 2 quotes it; e-eval-neg's failed count 0 is arithmetic, 694 - 660 - 34).
**Negative counts** [open, all three]: by metadata, 3, 15 (7 parse-phase, 8 other) and 706 (all parse-phase) negative
files [scan: `escan-out/summary.json`]; the verifiers' "Negative counts: 6/18/706" (transcript L1698) does not record its
unit. Read as rows at two rows per file [inference], only e-eval-neg agrees (6); e-annexb-neg (30 against 18) and
e-class-neg (1,412 against 706) do not. Read as a parse-phase negative counting once and another twice [inference],
e-eval-neg (6) and e-class-neg (706) agree and e-annexb-neg gives 23 against 18. None is reconciled on paper; RB-4's
reference run reads all three afresh. **acorn's coverage** [scan]: node v22's acorn refused 0, 12 and 708 of the three
subsets' files (720: 711 negative, 9 positive: 7 `annexB/.../assignmenttargettype/callexpression*.js` and 2
`grammar-field-accessor.js`); `rb2a/work/scripts/wide-check.py` (python3 -I) checked those 720 by pattern: none has a
duplicate simple parameter in any function, and none has `eval` outside its metadata block (so no direct eval, no eval in
an indirect eval's text, a heritage or a computed key) [scan: `rb2a/work/escan-out/wide-check.out`]."""),
]
