# RB-20 fixer, paper only: applies the review revision to rb20/design-3e.md. Whole sections are replaced from
# work/fix/sections/*.md by their headings; the other edits are exact replacements, each asserted to occur once.
# Run with python3 -I -B from rb20/work/fix.
import os
H = os.path.dirname(os.path.abspath(__file__))
P = os.path.normpath(os.path.join(H, "..", "..", "design-3e.md"))
s = open(P, encoding="utf-8").read()

def rep(a, b):
    global s
    assert s.count(a) == 1, ("count", s.count(a), a[:70])
    s = s.replace(a, b)

def section(start, end, name):
    global s
    i = s.index(start)
    j = s.index(end, i + len(start)) if end else len(s)
    assert s.count(start) == 1, start
    new = open(os.path.join(H, "sections", name), encoding="utf-8").read()
    s = s[:i] + new + s[j:]

# --- section 0 ---
rep("seen** (3a to 3d's gated steps). Section 14 is left for the fixer.",
    "seen** (3a to 3d's gated steps). Section 14 records the review's changes.")
rep("- **Status.** The designer's draft, before review. No candidate exists;",
    "- **Status.** The designer's draft, **revised by the fixer** after four review lenses (model-soundness, predictions,\n  records, feasibility; section 14 lists every finding and its outcome). No candidate exists;")
rep("(Q-155-107 to Q-155-110); nothing is asked, admitted or decided.",
    "(Q-155-107 to Q-155-112); nothing is asked, admitted or decided.")
# --- section 1 ---
rep("""2. **AB1's lists from the model change exactly K1's shapes** [code: `P/Bridge/BridgeScopes.cs` L188-226 against
   `F/DeclarationsWalk.cs` L825-981]: the bridge admits a block function named like an **arrow's parameter** (arrow
   parameters are never `Declare`d) and one withheld by a **later** lexical declaration (its test covers only names
   already passed, L209-215); the model refuses both. Everything else agrees (generators/async, strict code, static
   blocks, catch parameters, parameters of non-arrows, `arguments` in non-arrows, switch and if clauses).""",
"""2. **AB1's lists from the model differ from the bridge's in three ways, and only K1's shapes move** [code:
   `P/Bridge/BridgeScopes.cs` L188-226 against `F/DeclarationsWalk.cs` L825-981; corrected after the model-soundness
   lens]: (i) the bridge admits a block function named like an **arrow's parameter** (arrow parameters are never
   `Declare`d) and one withheld by a **later** lexical declaration (its test covers only names already passed,
   L209-215); the model refuses both; (ii) the bridge lists a name the variable scope already declares as a var or
   function, the model gives that existing declaration (harmless: the hoisting loop makes the same binding); (iii) the
   bridge lists `arguments` for arrows, which 3e keeps where the model's alias is an existing var of the arrow
   (`3a-39`, a step-d input). Elsewhere they agree (3.3).""")
rep("""3. **The FF3 facts are narrower than the compiler's mentions**, and the mapping is decided today by the strictness of
   the code where the first reference is compiled (`VisitIdentifier.cs` L626), not by the owner's facts.""",
"""3. **The FF3 facts are narrower than the compiler's mentions**, and the mapping is decided today by the strictness of
   the code where the first reference is compiled (`VisitIdentifier.cs` L626: a strict arrow, a class heritage), not by
   the owner's facts.
4. **The storage refusal must keep the counter tests** [code + RECORDED; the feasibility lens]:
   `ScalarParameterTests.AReachableParameterKeepsItsCell` (exact counters) holds `(function (a, b) { var arguments;
   return a + b; })` at 0 scalar locals (L72); `ArgumentsMapped` is false there, so 3.1 item 4 also refuses a `var
   arguments`.
5. **Some of 3e's reach is in step-d inputs the readers' classes did not name** [scan: `work/fix/scan-fix.js`]:
   `3a-39-arrow-var-arguments` (finding 2 (iii)), the class field initialisers of `s12-offset-key` and
   `s12-eval-scopes`, and the indirect-eval reads of `3a-25`/`3a-27`; each is traced unchanged (3.1-3.3).""")
rep("""compiler folder is the owner's); 94a, 98a""", """compiler folder is the owner's: Q-155-112); 94a, 98a""")
rep("""105a (records L975: `ff2-arrow-destructured` read against the reference "at every
commit ... any other move stops"); 121a (R-3a-6, "the bridge fix stays the owner's"); 122a""",
"""105a (records L975: `ff2-arrow-destructured` read against the reference "at every
commit ... any other move stops"); 121a (R-3a-6: 121a keeps 3a-38's base answer `undefined` as an EXPECT row, records
L1052; the bridge fix is the owner's in the re-plan's and the amendment's words, not 121a's); 122a""")
rep("""e-annexb-neg 2102, e-class-neg 5924 rows, each `stop=0 note=0`.""",
"""e-annexb-neg 2102, e-class-neg 5924 rows, each `stop=0 note=0`. **Facts for the v13 side** [spec + code]: 3e is in
`B1REF_COMMIT_ORDER` (`1 1a 1b 1c 2 3a 3b 3c 3d 3e 3f 3g`, spec-v13.md L725; config not read); 3e deletes no file, so
`deleted.txt` is empty (pathguard-v13.sh); the allow file is a cont-list filing listed by the commit's first launch
(run-step-v13.sh L165-172), not a v13 list change. **The 12-06 text's reading (u)** (L53: window-1 probe moves k01, k02,
k07, w12, "asked there as Q-155-7 if they remain") is not engaged at 3e: none of 3e's predicted moves (7.3, 8) is one of
those probes.""")
# --- section 2 table and Left ---
rep("""| **FF3** | the arguments binding's existence at a program root (none: R-3a-5), its eager creation, its mapping and the scalar-parameter and tiering refusals read the model's facts; `MentionsArguments` deleted | `EnvironmentOf(node).Arguments`, `.ArgumentsNeeded`, `.ArgumentsMapped`, `.DirectEvalOrWithWithin` (copied per function) | VisitIdentifier L424-549 (program root), L617-661 (L626 mapping); CreateFunction L145-149, L437-440, L643, L1080-1115, L1141-1172, L1232-1252; FastFunctionScope L358-365 | moves predicted (section 9; Q-155-108) |""",
"""| **FF3** | the arguments binding's existence at a program root (none: R-3a-5; a host-argument root keeps its object), its eager creation, its mapping and the scalar-parameter and tiering refusals read the model's facts; `MentionsArguments` deleted | `EnvironmentOf(node).Arguments`, `.ArgumentsNeeded`, `.ArgumentsMapped`, `.DirectEvalOrWithWithin` (copied per function); the Function scope's `var arguments` declaration (3d's one pass) | VisitIdentifier L424-549 (program root), L617-661 (L626 mapping); Resolutions L605-612 (the chain's program-root guard); CreateFunction L145-149, L437-440, L643, L1080-1115, L1141-1172, L1232-1252; FastFunctionScope L358-365 | moves predicted (section 9; Q-155-108) |""")
rep("""| **FF5** (rest) | both AST scans deleted: L437 by FF3's eager rule, L1153 by `DirectEvalOrWithWithin` | `DirectEvalOrWithWithin` (any strictness) | CreateFunction L437-440, L1153-1155; VisitIdentifier L158-270 deleted | one predicted move (`key-in-heritage`, Q-155-108); K5 unmoved |""",
"""| **FF5** (rest) | both AST scans deleted: L437 by FF3's eager rule, L1153 by `DirectEvalOrWithWithin` (named to the owner in Q-155-108) | `DirectEvalOrWithWithin` (any strictness; class keys, heritage and field initialisers) | CreateFunction L437-440, L1153-1155; VisitIdentifier L158-270 deleted | one predicted move (`key-in-heritage`, Q-155-108); field initialisers and K5 unmoved on every gated input; the architecture test outside the folder (Q-155-112) |""")
rep("""the copy-out's `arguments` alias read widened to `VarOrFunction` in a separate environment (R-3a-7) |""",
"""the copy-out's `arguments` alias read widened to `VarOrFunction` in a separate environment (R-3a-7); `arguments` in an arrow's list where its alias is an existing var of the arrow |""")
rep("""read; R-3e-3); eval code's Annex B (eval-kind tests at 3g with R-3d-4); R-3a-4 (i)/(ii), R-3b-14 (section 3.6).""",
"""read; R-3e-3); eval code's Annex B (eval-kind tests at 3g with R-3d-4); R-3a-4 (i)/(ii), R-3b-14, CI-14's coverage
limit and R-3e-9 (owner-reserved, Q-155-111; section 3.6).""")
# --- section 3.0 ---
rep("""`IsScriptAnnexBAliasName`'s comment (L630-635) restated, since VisitProgram now reads that list; **under Q-155-107 option 1** L492-493's screen applies to every single-environment function (R-3d-1) |""",
"""`IsScriptAnnexBAliasName`'s comment (L630-635) restated, since VisitProgram now reads that list; `DeclaresVarArguments` (the Function scope's `var arguments`, read as `SeparateVariableNamesOf` reads it) and `ArgumentsVarInCells` (3.1 item 4); **under Q-155-107 option 1** L491-493's screen applies to every function unless `HasSeparateVariableEnvironment` (R-3d-1) |""")
rep("""the if-clause functions' offsets (`IsIfClauseFunction`); Kind reads L617, L660, L680 |""",
"""the if-clause functions' offsets (`IsIfClauseFunction`); `arguments` in an arrow's list where its alias is `VarOrFunction` of the arrow (3.3); **under Q-155-108 option 1** the program-root guard of `ArgumentsChain` (L605-612) deleted (3.1 item 1); Kind reads L617, L660, L680 |""")
rep("""| 3 | `C/Declarations/FastCompiler.CreateFunction.cs` | L413-415 hands over the model's list; L437-440 eager rule; L643 tiering reads `ArgumentsNeeded`; L1095 refuses on `ArgumentsMapped`;""",
"""| 3 | `C/Declarations/FastCompiler.CreateFunction.cs` | L413-415 hands over the model's list; L437-440 eager rule; L643 tiering reads `ArgumentsNeeded`; L1095 refuses on `ArgumentsMapped || ArgumentsVarInCells`;""")
rep("""| 4 | `C/Expressions/FastCompiler.VisitIdentifier.cs` | L158-270 deleted (the scans); the `arguments` branch leaves a program root to the ordinary resolution (Q-155-108 option 1); L626 mapping by the root function's `ArgumentsMapped`; Kind reads L370, L503 |""",
"""| 4 | `C/Expressions/FastCompiler.VisitIdentifier.cs` | L158-270 deleted (the scans); the `arguments` branch leaves a program root to the ordinary resolution (Q-155-108 option 1), except a root with host argument names (the CommonJS wrapper keeps L548); L626 mapping by the root function's `ArgumentsMapped`; Kind reads L370, L503 |""")
rep("""| 13 | `C/Statements/FastCompiler.VisitIfStatement.cs` | the four clause tests (L20, L25, L40, L47) also require the model's `IsIfClauseFunction` for the clause's function (Q-155-108 option 1) |""",
"""| 13 | `C/Statements/FastCompiler.VisitIfStatement.cs` | the four clause tests (L20, L25, L40, L47) also require the model's `IsIfClauseFunction` for the clause's function (Q-155-108 option 1), and throw where the AST's `IsStatement` clause is not in the model's set (3.3) |""")
rep("""the bridge, the AST (`AstBlock.AnnexBFunctionNames` stays), the Frontend, the engine, tests, projects.""",
"""the bridge, the AST (`AstBlock.AnnexBFunctionNames` stays), the Frontend, the engine, tests, projects, and
`scripts/performance/tests/test_phase3_architecture.py` unless Q-155-112 option 1 adds it (outside the folder, 3.2).""")
rep("""fixes the list **before mk-tree** as a design amendment (3d's rule: "N changed, N declared").""",
"""fixes the list **before mk-tree** as a design amendment (3d's rule: "N changed, N declared"); under Q-155-112 option 1
the list gains the architecture test under a declared `--allow-prefix scripts/performance/tests/` (14 files).""")
rep("""**Size** [inference]: about +260 to +380 / -200 to -260 lines in 13 files""",
"""**Size** [inference; revised]: about +290 to +420 / -200 to -265 lines in 13 files""")
rep("""about +40 / -15; comments).""", """about +40 / -15; the review's additions, about +30 / -5; comments).""")
# --- whole sections ---
section("### 3.1 FF3: the arguments binding from the model", "### 3.2 ", "s3_1.md")
section("### 3.2 FF5's rest", "### 3.3 ", "s3_2.md")
section("### 3.3 AB1's rest", "### 3.4 ", "s3_3.md")
section("### 3.4 The arrow corrections", "### 3.5 ", "s3_4.md")
section("### 3.5 R-3c-6's Kind part", "### 3.6 ", "s3_5.md")
section("### 3.6 The carried items", "## 4. Rulings carried", "s3_6.md")
section("## 5. Residuals and records", "## 6. Step c", "s5.md")
section("## 7. The snippets", "## 9. Predictions per step", "s7.md")
section("## 9. Predictions per step", "## 10. The allow file", "s9.md")
section("## 10. The allow file", "## 11. The commit message", "s10.md")
section("## 12. Owner-reserved points", "## 13. Risks", "s12.md")
section("## 14. Changes at review", None, "s14.md")
# --- section 4 ---
rep("""| 83a, 74a | | nothing outside the folder; no Frontend change |""",
"""| 83a, 74a | | nothing outside the folder unless Q-155-112 option 1; no Frontend change |
| 131a ("3a's open leftovers") | | R-3a-4 (i)/(ii), R-3b-14, CI-14's limit and R-3e-9: Q-155-111 |""")
rep("""| 121a, 122a, 125a, 126a, 129a | | moves of 3a-38, 3a-10, 3a-21, 3a-41 (their recorded EXPECT values) and 3b-17 (admitted away) are owner questions (Q-155-107, Q-155-108) |""",
"""| 121a, 122a, 125a, 126a, 129a | | moves of 3a-38, 3a-10, 3a-21, 3a-41 (from their recorded EXPECT values; the D1 file replaces them) and 3b-17 (admitted away) are owner questions (Q-155-107, Q-155-108) |""")
# --- section 11 (message) ---
rep("""  mapped or needed. A Script has no arguments object: a top-level reference resolves as
  any other name.""",
"""  mapped or needed, or a var named arguments shares it. A Script has no arguments
  object: a top-level reference resolves as any other name (a module wrapper given
  argument names keeps its own).""")
rep("""  function declaration where the model says so; a block function named arguments in a
  function with parameter expressions sets the body's var of that name.""",
"""  function declaration where the model says so; a block function named arguments in a
  function with parameter expressions sets the body's var of that name, and in an arrow
  whose body declares that var, the arrow's own.""")
# --- section 13 ---
rep("""   (DeclarationsWalk L910-958) condition by condition: static blocks, strictness, generators/async, catch parameters,
   switch cases, if clauses, `arguments`, earlier lexicals and earlier block functions.""",
"""   (DeclarationsWalk L910-958) condition by condition: static blocks, strictness, generators/async, catch parameters,
   switch cases, if clauses, `arguments`, earlier lexicals and earlier block functions; and the three differences of
   3.3 ((i) K1; (ii) an existing var or function, made by the hoisting loop; (iii) `arguments` in an arrow).""")
rep("""12. **Comments** (3.0): no residual label or file:line in an added line (greps).""",
"""12. **Comments** (3.0): no residual label or file:line in an added line (greps).
13. **`arguments` in an arrow's list** (3.3): the entry exactly where the alias is `VarOrFunction` of the arrow's own
   variable scope; `3a-39` and 3e-24 unchanged; a holder's `BlockFunctionAlias` still skipped (L72); 3e-25 under
   Q-155-107 option 1 only.
14. **The host-argument root** (3.1 item 1): every root with `hostArgumentNames` keeps L548; no other function-less root
   does; the CommonJS wrapper's `typeof arguments` stays `object`.
15. **The scalar refusal** (3.1 item 4): `ArgumentsVarInCells` read from the Function scope's declarations (Kind Var,
   not lexical) for every function whose body declares `var arguments`; each counter test row as predicted.
16. **The chain's program-root guard** (3.1 item 1): deleted only with the root's object (option 1); a Script `var
   arguments` or alias is forwarded to; with none the chain ends at the root.
17. **IsIfClauseFunction's throw** (3.3): never fires on the bridge's trees (every `IsStatement` clause in the set).""")
open(P, "w", encoding="utf-8", newline="\n").write(s)
print("ok", len(s.split("\n")))
