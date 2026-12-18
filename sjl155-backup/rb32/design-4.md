# SJL-15.5 B-1 redo, stage RB-32: the design of commit 4, the expressions family lowered on the shared tree (a new text, written 2026-12-17)

## 0. What this text is [S]

- **Written on 2026-12-17** (stage RB-32, paper only; the stage log `b1/notes/RB-32-actions.log` starts
  2026-12-17T23:13:17Z) under the owner's answers 164a (the stage map: "commits 4-11 in the correspondence table order (4
  expressions, 5 statements and for-loop lowering, 6 functions and classes, 7 modules, 8 eval, 9 deferral and tiering =
  B-1c3; 10 bridge out = B-1c4; 11 tests and records = B-1c5), one family each, each in the 3x cycle with its own records
  commit"), 131a (an unlisted answer change stops; in full since ruling (xcviii)), 132a with the session reading **(u)**
  (records L1122: field 5 of the correspondence table governs), 87a (a fresh, reviewed paper design with predictions
  before any gated run), 90a with 136a and 147a for 3c and 3e only (`STEPC_OWNER_IDS` stays `3c 3e`, ruling (civ)), 98a
  (an allow file against the previous gated commit, here 3g), 89a/94a (new step inputs are the owner's), 105a, 118a and
  156a (the goal), 159a (R-3e-9 "with commits 4-9"), 160a (commit 4 stands over R4 by one docs hop), 161a (the B1REF
  order to 11), 162a, and rulings (lxxiii) and (xcviii)-(cv). It was written **after runs were seen** (3a-3g's gated
  steps). **Reading (u)'s scope** [RECORDED, records L1122]: "for commits 3c-3g the correspondence table
  (cutover/predeclared/a0/corr/correspondence.tsv field 5 at 18345e2b) governs which rows commit 3 owes". Its use for
  commit 4 rests on 164a ("commits 4-11 in the correspondence table order ... one family each") and on the RB-32 brief,
  not on (u)'s own text; and this design's literal reading of SC1's and RS1's "4-9" is a reading made after runs were
  seen, which is owner-reserved: the owner confirms it through **Q-155-134** (options 1-2 take it; option 3 reads it
  narrowly) [S, fix R-5]. Scope and budgets: ruling (cv) (records L1193): "Next stage RB-32 = commit 4 paper design (expressions) at
  R4/o3g in RB-29 form; budgets compile <=6, dev <=3, diag 0, modules 0 unless granted".
- **Inputs** [RECORDED; each sum re-read by this stage at 23:14Z]: the records `common-rules-1118-reconstructed.md`
  (`fbf5de14`, 1193 lines; 159a-164a at L1182-L1190, (cv) at L1193); `plan.md` (`77454a00`, 170 lines: fix 14 recorded
  `75899f00`, 168 lines; L169-170 were appended since); the re-plan `rb13/replan-b1c2b-2026-12-15.md` (`c1169db4`; 5.2
  L504-512, 5.3 L514-528, 6 L530-551); the models `rb29/design-3g.md` (`1226563b`) with `SESSION-RESPONSE-rb29-draft.md`
  (`e3100776`), `rb24/design-3f.md` (`f05dd7a5`) with addendum c6 (`bfa7a81c`), design-3e, -3d, -3c; how 3g was carried
  (`rb30-wf-output.md` `17818191`, `b1/c3g`, `b1/c3g-g`, `RB-30-report-B.md` `9b99fa96`); R4 (`rb31-wf-output.md`
  `f156e379`, next_stage_facts L494; the README at R4 read by `git show 4234139b`); v13 fix 14 (`fix14-wf-output.md`
  `15d3f5f2` L233, `v13-fix14-report.md` `20c9d8e9`); the three RB-32 readers (rows-and-model, code-sites-and-carried,
  tests-and-moves; the last wrote scratch under `rb32/work/read-tests-and-moves`), each finding re-verified here before use
  and two reader claims corrected (finding 2); Broiler.JS `18345e2b` (READ ONLY; `correspondence.tsv` blob `f0eeda4e`,
  byte-identical at R4); code at **o3g** `0d446088` as held by **R4** `4234139b` (worktree `/home/user/js-sjl155`, HEAD =
  R4, `git status --porcelain` 0 lines, R4^ = o3g; `git show`/`git grep` with `GIT_OPTIONAL_LOCKS=0`; R4 changes no code:
  only `docs/evidence/sjl-15-001/README.md` and `docs/public-api.md`); the library in-tree at
  `Broiler.ECMAScript/Broiler.ECMAScript.Frontend` (a ProjectReference; no package pin; unchanged since `783e5759`, reader
  1's empty `git diff --stat 783e5759 4234139b` over it); v13 read only (`spec-v13.md`, `scripts/README.md`,
  `lib-v13.sh` `bb902250`); config-v13.sh not read.
- **Tags** as design-3g 0: `[code]` at o3g (`C/` = `Broiler.JS/Broiler.JavaScript.Compiler/`, `F/` = the Frontend, `B/` =
  `Broiler.JS/Broiler.JavaScript.Parser/Bridge/`, `A/` = `Broiler.JS/Broiler.JavaScript.Ast/`, `T/` =
  `Broiler.JS/Broiler.JavaScript.Compiler.Tests/`); `[RECORDED]` a record with file:line; `[scan]` a count over recorded
  rows or inputs; `[oracle]` node v22.23.5 (`/opt/node22/bin/node`; `work/design/forms-4.js` `a5056bd3` ->
  `forms-4-node.tsv` `1be1b294`; at review `work/design/forms-4-review.js` `5e338d48` -> `forms-4-review-node.tsv`
  `e9aefbb9`): **the specification's answer only; o3g's answer at a form is not recorded anywhere** (o3g is not run,
  diag 0), so an `[oracle]` tag never shows what o3g's lowering does (fix P-2); `[spec]`; `[inference]`; `[open]`; `[LOST]`; `[S]` a session point with its alternative
  not taken.
- **Status.** The designer's draft, reviewed by four lenses (model soundness, predictions, records, feasibility) and
  **fixed at review by the stage's fixer and closer (section 14)**, for a verifier. Nothing was built. **What ran**
  [RECORDED, `b1/notes/RB-32-actions.log` and actions-v13.log L43982-L44003]: node v22.23.5 in the design stage
  (`forms-4.js`, cwd `rb32/work/design`, 23:20:29Z); the tests-and-moves reader's node and `python3 -I -B` runs under
  `rb32/work/read-tests-and-moves` (late-logged at the log's line 2), and its `python3 -I -B -c` at 23:02:49Z with cwd
  `/home/user` and no `B1_LIST_SHA256` export (a late DEPARTURE); `python3 -I -B` for `qlen.py` twice (cwd
  `rb32/work/design`, 23:29:14Z and 23:30:33Z); one `python3 -I -B -c` at about 23:30:09Z with cwd outside `rb32/work`
  and no export, which corrected four bridge line citations (a DEPARTURE, log line 11); the lenses' node and
  `python3 -I -B` runs under `rb32/work/review-*`; at review, node v22.23.5 on `work/design/forms-4-review.js` (cwd
  `rb32/work/design`) and `qlen.py` again. Owner-reserved points are drafted in section 12 from **Q-155-134**
  (Q-155-134 to Q-155-137 by the designer, Q-155-138 and Q-155-139 at review; Q-155-106 stays reserved); nothing is
  asked, admitted or decided. **No snippet and no B-1 probe is drafted** (7, 8). The allow draft
  `allow-prev-4.draft.tsv` is header only (10). No model identifier and no e-mail address appears in this package; the
  message draft carries a placeholder for its trailers.
- **The one large fact** [inference, sized in 3.0]: under the literal reading of the table (the expression visitors
  lower the library's nodes) commit 4 is the largest change of the redo: 31 files inside the compiler folder (3.0's declared list) and
  some 5,500-7,000 new lines, about five times 3a (`+1239/-72` in 12 files), with every gated input in reach and field 7
  "no move". The design is written so it can be made as one commit (164a) **or** as four lettered commits 4a-4d with
  the same predictions; which one is owner-reserved (164a's option 2 named only 5 and 6) and drafted as **Q-155-134**,
  asked now, recommended: split.

## 1. What binds commit 4

**The rows** [RECORDED, `correspondence.tsv` at `18345e2b` = R4, fields split by tab; every row's field 5 read under
reading (u), all 29 rows L7-L35]:

- **corr L3**: "4..9 = plan's "4..n" one family each: 4 expressions, 5 statements and for-loop lowering, 6 functions and
  classes, 7 modules, 8 eval, 9 deferral and tiering; 10 = n+1 bridge out; 11 = n+2 tests and records). The numbering
  after 3 is this table's name for plan's "4..n" and may shift; the family named is what binds."
- **SC1** (L7): (3) Scopes and their kinds (4) "Same" (5) "3 (the lowering reads Scopes/ScopeOf/ParentOf/ScopeKind;
  RN-code 1.2), 4-9 (lowering on the shared tree)" (6) "TOOL P/K outcomes and parser-sha256 against the reference; CS
  (all 19 classes)" (7) "no move" (8) "-".
- **RS1** (L19): (3) Static resolution (4) "Engine policy for storage; same for which declaration" (5) "3
  (Resolve(Identifier/BindingIdentifier) replaces GetVariable/TryResolveBinding), 4-9 (storage stays the lowering's)" (6)
  "TOOL K; CS CaptureLayoutTests, CapturedNumericLocalTests, CapturedScopeCallbackTests" (7) "no move" (8) "-".
- **No other row's field 5 reaches commit 4** [scan: field 5 of L7-L35 grepped for `4` and `express`; the only real hits
  are L7 and L19; FF2, FF4, RS4, PN1 and SL4 matched on their ids or on `HasParameterExpressions`]. Field 5 of every row
  [RECORDED, re-read at review by `git show 18345e2b:...correspondence.tsv`, field 5 of L7-L35; fix R-3]: SC1 (L7) 3 and
  **4-9**; RS1 (L19) 3 and **4-9**; NE1 (L27) 3 and **6**; MR1 (L25) 1 and **7**; MR2 (L26) **7** only; FC1 (L28) 3 and
  **10**; FF6 (L18) 1 and 3; FF2 (L14) 2 and 3; DE3 (L11), LB1 (L23), PN1 (L24) and EE1 (L29) 1 and 2; EE2 (L30) 1 only;
  RS4 (L22) and SL1-SL5 (L31-L35) "none"; the other ten (SC2, DE1, DE2, AB1, FF1, FF3, FF4, FF5, RS2, RS3) 3 only.

**So** commit 4 owes **the expressions family's share** of SC1's "4-9 (lowering on the shared tree)" and of RS1's "4-9
(storage stays the lowering's)"; field 7 expects **no move** for both. RS1's share asks nothing new: storage (the
lowering's `FastFunctionScope.VariableScope` cells, found by name) stays as it is (finding 6).

**What "lowering on the shared tree" means** [RECORDED + code]: the compiler lowers the bridged tree at o3g
(`C/FastCompiler.cs` L20 `public partial class FastCompiler : AstMapVisitor<BExpression>`); its parse says the tree is
"built through the bridge's tree builder until the lowering reads the library's tree (commits 4 to 9)"
(`C/Syntax/FastCompiler.Parse.cs` L17-18); `dispositions.md` (R4) L11-13 "the compiler reads no bridged tree" and its
deletion row "The bridged tree"; decision-rule-revised-2026-12-03.md L184-187: FastCompiler "loses its obsolete base
AstMapVisitor<BExpression>" at the after commit. Commit 4's share: **the expression visitors read the library's
`Expression` nodes in place of the bridged `AstExpression` nodes**, family by family, while what 5-9 own stays bridged.

**Constraints** [RECORDED]: predeclared.md 3.4 (L103-106): "`parser-sha256` unchanged for every input accepted at P at
both commits ... A-3 holds any node map outside bridged nodes' fields" (the binding text for the join, which is keyed by
identity, not by offset); design-1-1c L603 ("every map is keyed by offset outside the nodes") is **commit 1's step-b
basis, cited for context only, not a constraint on commit 4** (fix R-11a); 83a (no fix outside the compiler folder: the bridge `B/`, the Ast library `A/` and the
Frontend are outside); 74a (no Frontend change); 131a; 132a (u).

**The step inputs** [RECORDED, `b1/c3g-g/d/env.txt`, fields read by name]: B1_PROBES `b1probes-86`, B1_SNIPPETS
`snippets-d-82`, `$REF` `s155/ref` (MANIFEST `93158930`), admit `57368f73`; **previous gated commit 3g**, A3_PREV
`/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/c3g-g` (label map `ec12c563`, identity; `commit-id.txt`
`3g 0d4460883911a0fed2708ecb2187071aa5168d23`); commit 4's parent is **R4**, one docs hop over it (160a;
`DOCS_HOP_ONE_IDS "3c 4"`). The list is **fc9c0684** (26; MANIFEST `8fd2ca15`). 3g's SUMMARY lines [scan, the last line of
each `b1/c3g-g/<step>/check-step.txt`, re-read 23:16Z]: a `stop=0 note=1374 rows=213926`; b `stop=0 note=700 rows=107196`;
c `stop=0 note=0 rows=7552` (timing passed its first taking, 14.779 s); d `stop=0 note=197 rows=111716` (INFO 97);
e-eval-neg 694, e-annexb-neg 2102, e-class-neg 5924, each `stop=0 note=0`. Row hashes: a `f3242ad8`, b `11ca1730`, c
`94df923a`, d `8537cb72`, e-eval-neg `5321421e`, e-annexb-neg `b4c9c12e`, e-class-neg `da520194` (equal to 3f's).

**Findings that shape the design** [code + oracle]:

1. **No expression visitor reads a library node today.** The bridge builds the `AstProgram` inside `ParseProgram` on the
   parse thread (Parse.cs L54-66); only compact facts keyed by offset leave it (`MapResolutions`, the facts maps). The
   model is a **local** of the constructor (FastCompiler.cs L231-233), dropped when it returns: L93 "read once from the
   semantic model, which is dropped when the constructor returns" and L102 "no node of the library stays reachable from
   the compiler". The only library name in `C/Expressions/` is the `ScopeKind.With` enum compared on a copied entry
   (VisitCallExpression L827) [scan: `git grep -n 'ECMAScript'` over `C/Expressions/` at R4 gives two lines, L827 and a
   comment at VisitCallExpression L360 ("per spec ECMAScript"); fix R-11c]. Identifiers meet the model's answers by offset plus an ordinal name check
   (`NameReferenceOf`, Resolutions L239-253); a miss reads "no answer" and keeps the base walk.
2. **Two reader claims corrected** [code]: (a) reader 2 said "the SemanticModel is kept (FastCompiler.cs L231-233)": it
   is a local, not a field (`git grep 'SemanticModel [a-z]|private .*SemanticModel'` over `C/` finds only static
   parameters); (b) reader 2 counted the library tree at 6a3f591c "at o3g"; reader 1's tree id is 2eabe040; both say it is
   unchanged since `783e5759`, which is what this design relies on; the tree id is not relied on.
3. **The bridge does not map expressions one to one** [code, `B/BridgeTreeBuilder.Expressions.cs` L15-212, L300-360]:
   `ThisExpression` -> `AstIdentifier` named `this` (L21-22); `SuperExpression` -> `AstSuper`; `LogicalExpression`,
   `PrivateInExpression` (with a `#` identifier) and `AssignmentExpression` (a `CoverPattern` target for a pattern) ->
   `AstBinaryExpression` (L116-155); `UpdateExpression` -> `AstUnaryExpression` with the prefix flag (L79-86);
   `ParenthesizedExpression` -> its inner node with `WasParenthesized`, and a parenthesised sequence spans its parentheses
   (L203-212); `ChainExpression` -> `AstOptionalChain` over a linked chain whose links carry `IsOptional` and an
   `inOptional` flag (L48-49, L316-360); `MetaProperty` -> `AstMeta(AstIdentifier, AstIdentifier)` (L64-69); a member's
   `IdentifierName` -> `AstIdentifier`; template pieces -> `AstLiteral` over a token holding `Cooked`, or, where `Cooked`
   is null, `PartiallyCooked(Raw)` with `cookedInvalid` (L363-460); `NewExpression`'s start is the `new` token (L301-306).
4. **The for-loop pass changes the bridged tree before the lowering** (FastCompiler.cs L267 `PrepareRecording`) [code,
   `C/ForLoopPreparation.cs`]: it makes new nodes (`AstIdentifier` temporaries with `InferenceName`, L742, L904-933, L948;
   `AstBinaryExpression` assignments L757, L971-972, L1038; `AstSpreadElement` L761; `AstLiteral` true/false L949, L1041;
   `AstUnaryExpression` `!test` L1013); it rebuilds every node on the path to a renamed identifier in a C-style head's test
   or update (`RenameInHead` L1238-1253 over `AstIdentifierReplacer`, `A/AstVisitor.cs` L14); and it **mutates a head
   pattern's property list in place** (`pat[i] = ...` L780, L784, L796). Every such node lies in a `for` head (its init,
   test or update) or in the statements the pass makes for it.
5. **Deferred bodies are compiled after the constructor returns**, on the thread that calls them (FastCompiler.cs L93-96;
   `StackSegment` remarks, `Broiler.JS/Broiler.JavaScript.Expressions/StackSegment.cs`): a lowering that reads library
   nodes must keep them reachable past the constructor. That reverses L102's statement (finding 1) [code + inference].
6. **RS1's share needs nothing new from the model** [code]: the model has no member for storage, slot or cell
   (`F/PublicAPI.txt` L129-180; reader 1); the lowering routes by the model's kind and keeps the cell found by name
   (`TryGetStaticIdentifierVariable`, `TryGetStorageByKind`, `GlobalAnswerHasStorage`: VisitIdentifier L184-251; 3b), and
   157a took that reading for RS1 (records L1182). Commit 4 keeps it exactly.
7. **The stack guard** [code]: `AstMapVisitor<T>.Visit` (`A/AstMapVisitor.cs` L33-50) segments a deep walk onto a fresh
   stack through a private `StackSegment` field; `DeeplyNestedSourceTests` pins a 9,000-operator chain on a 1 MiB thread
   (`T/DeeplyNestedSourceTests.cs` L36, L169-180). A library-node recursion is not under that guard and needs its own.
8. **The compiler already walks the library tree** (`C/Syntax/SharedTreeWalk.cs`, 387 lines, 3a): a typed switch over
   every node type with an exhaustiveness check against `SyntaxKind` (L22-58). The library's node constructors are all
   internal (reader 1), so the compiler can read, never build, library nodes.

## 2. The rows commit 4 implements, and what it leaves [S]

| Row | What 4 takes | Model members read | Lowering sites [code at o3g] | Expected |
|---|---|---|---|---|
| **SC1** ("4-9", expressions' share) | the expression lowering reads library `Expression` nodes (3.1-3.7); the bridged expression visitors stay as the fallback for what 5-9 own | none new: the copied facts maps, keyed by offset, read at the library node's offset (as today at the bridged token's) | `C/Expressions/*` (20 files, 6,051 lines), `C/FastCompiler.InternalUpdateExpression.cs` (453), `C/Declarations/FastCompiler.CreateMemberExpression.cs` (273), `C/FastCompiler.KeyOfName.cs` (66), FastCompiler.cs L606-1246's expression overrides | no move (field 7) |
| **RS1** ("4-9", expressions' share) | every identifier read, write, update, delete and call on the library path keeps today's cell, found by name, with the model's kind only routing (finding 6) | none new | VisitIdentifier L184-251, L273-298; the assignment, update and delete paths that call them | no move (field 7) |

**Left** [S], by corr L3's family rule (the family named binds):

| Left to | What | Why |
|---|---|---|
| **5** statements and for-loop lowering | every statement visitor; **every expression in a `for` head** (init, test, update) and every node the for-loop pass makes or rebuilds (finding 4); the destructuring engine `CreateAssignment` (VisitAssignmentExpression L718-1180) for declaration targets; 3d's collectors and pushes (5.1). The heads leave the bridged path at 5 only if 5 ports the for-loop pass onto library nodes, else at 10 (139a; R-4-5, fix F-5) | the pass's nodes have no library counterpart, and the head patterns are mutated in place |
| **6** functions and classes | `CreateFunction`, `CreateClass`, `VisitFunctionExpression` (FastCompiler.cs L1230), `VisitClassStatement` (L610); super **calls** (VisitCallExpression L544); NE1's "6" (149a's items) | NE1 L27 field 5 "6 (functions and classes lowered on the shared tree)" |
| **7** modules | `import()` (`VisitImportCall`), `import.meta` (`VisitMeta` L12-13, L60-69) | module family; `import.meta`'s compile-time ReferenceError (L66) is what the 8 K crashes of step a read (9) |
| **8** eval | the direct-eval call branch (VisitCallExpression L92-330: the eval identifier callee, `DirectEvalEntryFor` L169, Execute's lists) | eval family; R4 places Execute's lists at 8 (README L1904-1907) |
| **9** deferral and tiering | `NumericSpeculation` (890 lines) and its AST-keyed trees (L249, L854, L875); `NumericLocalAnalysis`; the instruments | tiering family |
| **10** bridge out | the bridge, `AstMapVisitor` base, the bridged expression visitors' deletion, the join (3.1) | FC1 L28; decision-rule 12-03 L184-187 |

A destructuring **assignment** target (`[a, b] = o`, a `CoverPattern`) is lowered by the shared engine
`CreateAssignment` (callers in 4, 5 and 6: reader 2); at 4 its target stays bridged (the engine is called with the
target's bridged partner, 3.4) and its default and computed-key expressions take the library path through the join.
*Alternative not taken* [S]: port the engine at 4; its callers are mostly 5's and 6's.

## 3. The change

### 3.0 Files (declared for the path guard; all inside the compiler folder) [S]

New files (all `partial class FastCompiler` except 1):

| # | File | Part | What |
|---|---|---|---|
| 1 | `C/Syntax/SharedJoin.cs` | 4a | the join (3.1): the library side's order, the bridged side's order, the pairing, the partner maps, and the off-by-default diagnosis switch `SharedJoin.Mode` (7.3: unset in every gated step; `check` makes a dropped pairing throw; `off` never pairs, so every expression takes the bridged bodies); `internal sealed class SharedJoin` |
| 2 | `C/Syntax/FastCompiler.SharedLowering.cs` | 4a (cases added in 4b-4d) | `TryLowerShared`, the dispatcher `LowerShared` (no stack guard of its own: every library child is entered through its partner's override, 3.2), `PartnerOf`, the family boundary test `SharedLowers`, and the class view `BridgedView` (3.2) |
| 3 | `C/Expressions/Shared/FastCompiler.LowerIdentifier.cs` | 4a | identifiers, `this`, `super` as an object, the eval shadow, the arguments route, the alias test, the undefined fold (3.3) |
| 4 | `C/Expressions/Shared/FastCompiler.LowerLiteral.cs` | 4a | null, boolean, numeric (number, BigInt, decimal), string, regular expression, untagged templates, `new.target` (3.3) |
| 5 | `C/Expressions/Shared/FastCompiler.LowerUnary.cs` | 4b | unary (`typeof`, `delete` with CI-11, `void`, `!`, `-`, `+`, `~`), update through a library-form **copy** of `InternalVisitUpdateExpression` held in this file (3.4); `C/FastCompiler.InternalUpdateExpression.cs` itself is unchanged |
| 6 | `C/Expressions/Shared/FastCompiler.LowerOperators.cs` | 4b | binary, logical, private-in, conditional, sequence, await, yield (3.4) |
| 7 | `C/Expressions/Shared/FastCompiler.LowerAssignment.cs` | 4b | assignment to a name or a member, compound and logical, the eval shadow's assignment, NE1's naming as today (3.4) |
| 8 | `C/Expressions/Shared/FastCompiler.LowerMember.cs` | 4c | member access (dot, computed, private, `super.x`), a library-form **copy** of `CreateMemberExpression` held in this file (`C/Declarations/FastCompiler.CreateMemberExpression.cs` itself is unchanged), the `AccessCode` mirror (3.5) |
| 9 | `C/Expressions/Shared/FastCompiler.LowerCall.cs` | 4c | calls (not the eval branch, not super calls), arguments and spread, `new`, optional chains, tagged templates (3.5) |
| 10 | `C/Expressions/Shared/FastCompiler.LowerLiterals2.cs` | 4d | array and object literals (methods, getters and setters to the bridged `CreateFunction` by partner; computed keys; `__proto__`; spread) (3.6) |

Changed files:

| # | File | Part | Change |
|---|---|---|---|
| 11 | `C/Syntax/FastCompiler.Parse.cs` | 4a | `ParseProgram` sets the library side's ordered node list (3.1) on its third element, the `ParseResolutions` record, as a new member `SharedOrder` (file 15), made on the parse thread when `mapResolutions` is true; null otherwise (the validating parse). The tuple keeps its three elements, so `DirectEvalSupport.cs` L755 (which reads `.Program`) is untouched (fix F-1, R-11b) |
| 12 | `C/FastCompiler.cs` | 4a, 4b, 4c | a field `sharedJoin`; the constructor pairs the join **before** L267's `PrepareRecording` (3.1) (4a); the comments at L91-105 restated (the library's expression nodes stay reachable through the join, finding 5) (4a); entry lines in `VisitYieldExpression` L1241 (4b) and `VisitSuper` L1235 (4c). **No entry line in `VisitSpreadElement` L1237** (its body throws `NotImplementedException`; parents lower spread themselves; `SharedLowers(SpreadElement)` is false; fix MS-6) |
| 13 | 16 files under `C/Expressions/`, by exact path (fix R-6, F-1) | by part | **one entry line** at the head of each protected override of a ported kind: `if (TryLowerShared(node, out var shared)) return shared;` (3.2); the bodies unchanged. **4a**: `FastCompiler.VisitLiteral.cs`, `FastCompiler.VisitTemplateExpression.cs`, `FastCompiler.VisitMeta.cs` (the entry line answers only for `new.target`; `import.meta` keeps the bridged body, `SharedLowers` false). **4b**: `FastCompiler.VisitUnaryExpression.cs`, `FastCompiler.VisitBinaryExpression.cs`, `FastCompiler.VisitConditionalExpression.cs`, `FastCompiler.VisitSequenceExpression.cs`, `FastCompiler.VisitAwaitExpression.cs`, `FastCompiler.VisitAssignmentExpression.cs`. **4c**: `FastCompiler.VisitMemberExpression.cs`, `FastCompiler.VisitCallExpression.cs`, `FastCompiler.VisitNewExpression.cs`, `FastCompiler.VisitOptionalChain.cs`, `FastCompiler.VisitTaggedTemplateExpression.cs`. **4d**: `FastCompiler.VisitArrayExpression.cs`, `FastCompiler.VisitObjectLiteral.cs` |
| 14 | `C/Expressions/FastCompiler.VisitIdentifier.cs` | 4a | besides the entry line: `TryGetStaticIdentifierVariable`, `TryGetStorageByKind`, `GlobalAnswerHasStorage` and `TryResolveEvalShadow` gain an `(int offset, StringSpan name)` core; each `AstIdentifier` signature becomes a one-line shim over it (same code, both paths) |
| 15 | `C/Syntax/FastCompiler.Resolutions.cs` | 4a | `NameReferenceOf`, `TryGetReferenceFacts`, `TryGetArgumentsRoute` gain the same `(offset, name)` core with `AstIdentifier` shims; `ParseResolutions` (L102) gains the member `SharedOrder` (file 11). The two stale comments at L114 and L216 ("sorted by offset", 3g's Recorded leftover) are **left unchanged** beside the edited lines (5.1; Q-155-135 option 2 would fix them) |
| 16 | `C/Syntax/FastCompiler.ModelFacts.cs` | 4a | `DirectEvalEntryFor` and `IsScriptAnnexBAliasName` (which has a `StringSpan` form since 3g) gain offset/name cores where absent |

**Unchanged** [S]: the bridge (`B/`), the Ast library (`A/`), the Frontend (74a); `ForLoopPreparation.cs` (139a; 5);
`CreateFunction`, `CreateClass` (6); `VisitMeta`'s `import.meta` branch (its file gains only the entry line, 4a) and
`C/Expressions/FastCompiler.VisitImportCall.cs` (7; no entry line); `C/Expressions/FastCompiler.VisitObjectPattern.cs`
(patterns: 5/6; no entry line); the eval branch of `VisitCallExpression` (8); `C/Expressions/FastCompiler.NumericSpeculation.cs`,
`NumericLocalAnalysis.cs` (9); `C/FastCompiler.InternalUpdateExpression.cs` and
`C/Declarations/FastCompiler.CreateMemberExpression.cs` (the ports hold library-form copies, files 5 and 8; the
originals stay the bridged path's); `C/FastCompiler.KeyOfName.cs` (it takes names, so both paths call it as it is);
`C/DirectEvalSupport.cs`; every statement visitor (5); the tests (83a); `SharedTreeWalk.cs` (the join's library order is
its own walk, 3.1; *alternative*: a callback in SharedTreeWalk; not taken because its order is source order, not the
bridge's build order).

**The path guard's declared lists** [S; `pathguard-v13.sh` L30-41 fails unless the changed paths equal the declared list
plus `deleted.txt`; fix F-1, R-6]. Paths below are under `Broiler.JS/Broiler.JavaScript.Compiler/`; no file is deleted.

| Form | Declared paths |
|---|---|
| **4a** (12) | `Syntax/SharedJoin.cs` (new), `Syntax/FastCompiler.SharedLowering.cs` (new), `Expressions/Shared/FastCompiler.LowerIdentifier.cs` (new), `Expressions/Shared/FastCompiler.LowerLiteral.cs` (new), `Syntax/FastCompiler.Parse.cs`, `FastCompiler.cs`, `Expressions/FastCompiler.VisitLiteral.cs`, `Expressions/FastCompiler.VisitTemplateExpression.cs`, `Expressions/FastCompiler.VisitMeta.cs`, `Expressions/FastCompiler.VisitIdentifier.cs`, `Syntax/FastCompiler.Resolutions.cs`, `Syntax/FastCompiler.ModelFacts.cs` |
| **4b** (11) | `Expressions/Shared/FastCompiler.LowerUnary.cs` (new), `Expressions/Shared/FastCompiler.LowerOperators.cs` (new), `Expressions/Shared/FastCompiler.LowerAssignment.cs` (new), `Syntax/FastCompiler.SharedLowering.cs` (cases), `FastCompiler.cs` (VisitYieldExpression), `Expressions/FastCompiler.VisitUnaryExpression.cs`, `Expressions/FastCompiler.VisitBinaryExpression.cs`, `Expressions/FastCompiler.VisitConditionalExpression.cs`, `Expressions/FastCompiler.VisitSequenceExpression.cs`, `Expressions/FastCompiler.VisitAwaitExpression.cs`, `Expressions/FastCompiler.VisitAssignmentExpression.cs` |
| **4c** (9) | `Expressions/Shared/FastCompiler.LowerMember.cs` (new), `Expressions/Shared/FastCompiler.LowerCall.cs` (new), `Syntax/FastCompiler.SharedLowering.cs` (cases), `FastCompiler.cs` (VisitSuper), `Expressions/FastCompiler.VisitMemberExpression.cs`, `Expressions/FastCompiler.VisitCallExpression.cs`, `Expressions/FastCompiler.VisitNewExpression.cs`, `Expressions/FastCompiler.VisitOptionalChain.cs`, `Expressions/FastCompiler.VisitTaggedTemplateExpression.cs` |
| **4d** (4) | `Expressions/Shared/FastCompiler.LowerLiterals2.cs` (new), `Syntax/FastCompiler.SharedLowering.cs` (cases), `Expressions/FastCompiler.VisitArrayExpression.cs`, `Expressions/FastCompiler.VisitObjectLiteral.cs` |
| **one commit** (31) | the union: the 10 new files, `Syntax/FastCompiler.Parse.cs`, `FastCompiler.cs`, `Syntax/FastCompiler.Resolutions.cs`, `Syntax/FastCompiler.ModelFacts.cs`, `Expressions/FastCompiler.VisitIdentifier.cs` and the 16 files of row 13 |

**Public surface** [code]: none changes. Every protected override keeps its signature (the entry line is inside the
body); the new methods and `SharedJoin` are private or internal; no `Broiler.ECMAScript.Syntax` type appears in a
public or protected signature. **No `docs/public-api.md` row** (3d and 3e added rows only for changed public members).
*Alternative not taken* [S]: retype the protected overrides to library nodes now (a public-API change of a non-sealed
public class, exposing the library's namespace); the base goes at 10.

**Size** [inference, from the files' line counts at o3g]: new files about 5,500-7,000 lines (the ported bodies, less the
eval branch, super calls, `import`, speculation and the destructuring engine, which stay; plus the join, about 600);
changed files about +120/-40. Per part: 4a about 1,600 (join, dispatcher, identifiers, literals, templates); 4b about
2,200 (unary, update, operators, assignment); 4c about 1,700 (members, calls, new, chains, tagged templates); 4d about
800 (array and object literals). No file deleted.

**Comments** [S]: new comments cite rows SC1 and RS1 and answers 132a/164a, never a residual label, a step label, a `b1/`
path or a `<file>.cs:<line>` (`greps-v13.sh` L20, as since 3e).

**One commit or four** [S, owner-reserved]: **Q-155-134** (12). Under its option 1 each part 4a-4d is a commit of its own
with this design's predictions; under option 2 the four parts ride one commit in this order.

### 3.1 The join (file 1; files 11, 12) [code + S]

**What it is.** Two dictionaries held by the compiler, outside every bridged node (predeclared 3.4):
`Dictionary<AstNode, Lib.SyntaxNode> sharedOf` and `Dictionary<Lib.SyntaxNode, AstNode> bridgedOf`, both with
`ReferenceEqualityComparer`, made once per compile from the **pre-pass** tree.

**How it is made** (an ordered pairing, not an offset key: an offset is unique for an identifier token but not for an
expression, e.g. `a.b.c`, `a+b+c`, `f()()` share a start, reader 1):

**Rewritten at review (fix MS-2, blocking).** The draft's walks could not align ordinary programs: `AstReduce`'s base
does not descend into declarators (`VisitVariableDeclarator` returns its input, `A/AstVisitor.cs` L578, used at L392 and
L541), switch cases (L576, L483), object-pattern properties (L579, L450), the catch parameter, `AstMeta`'s names or
labels, and visits `Params` before `Id` where the bridge builds the id first; and the bridge is not one to one by
library type (below). With the draft's walks nearly every program with an initialised declaration, a shorthand or a
default parameter would drop the join, silently, so the move would be hollow. The join is therefore specified as two
walks **in the bridge's own build order, builder by builder** [code, `B/BridgeTreeBuilder*.cs` at o3g]:

1. **Library side** (file 1, called from file 11 on the parse thread, inside `ParseProgram` after the bridge's `Build`,
   beside `MapResolutions`): `SharedJoin.LibraryOrder(result.Tree)` is **context-sensitive**: one routine per bridge
   builder (Expression, Link/Callee, Key, BindingKey, BindingPattern, CoverPattern, Parameters, Arrow parameters,
   Element, Statement, Function, Class, the module parts), each emitting, in the builder's order, exactly the library
   nodes for which that builder makes a bridged node, each with its **bridged class** (a `FastNodeType` by finding 3's
   table: `ThisExpression` -> Identifier; `Logical`/`PrivateIn`/`Assignment` -> BinaryExpression (a `PrivateIn`'s name ->
   Identifier first); `Update` -> UnaryExpression; `Chain` -> OptionalChain; `MetaProperty` -> Meta, then its two names
   -> Identifier; a `ParenthesizedExpression` emits nothing of its own unless its inner node is a sequence (then the
   sequence, with the parentheses' span); template pieces -> Literal; `IdentifierName`, `PrivateIdentifier`,
   `BindingIdentifier` -> Identifier). The builders' many-to-one and one-to-none rules, each mirrored:
   - **shorthand** property, in a literal, a binding pattern or a cover pattern: the bridge uses **one** node for key and
     value (`new AstClassProperty(..., key, computed, key)` Expressions.cs L254; `target = key` Functions.cs L234-236,
     L330): the routine emits the key only; the library value has no partner;
   - **object-binding rest**: `new ObjectProperty(spread, spread, ...)` (Functions.cs L225): the spread once;
   - **AssignmentPattern**: a bridged `AstBinaryExpression` only in **array-pattern element** position (Functions.cs
     L176-180, L293-297); in parameters (L150-152), arrow parameters (L69) and pattern-property values (L231, L245,
     L329-331) it has no node of its own, so only its target and its default are emitted;
   - **elisions**: an `AstEmptyExpression` in binding and cover array patterns (L199-204, L311), nothing in array
     literals (Expressions.cs L219): the library side emits **no elision anywhere** and the bridged side skips every
     `AstEmptyExpression` (no lowering keys on one), which also covers a prologue-held `EmptyStatement` made an
     `AstEmptyExpression` (BridgeTreeBuilder.cs L180);
   - **decorators** are dropped by the bridge (Functions.cs L351-355, L424-425): not emitted;
   - **StaticBlock** becomes a synthesised `AstFunctionExpression` (L403-417): emitted once with class FunctionExpression
     (a frontier pair, never lowered at 4);
   - **module specifier names** are reduced to `StringSpan`s (Modules.cs L17-28, L46-48): not emitted.
   A static check in the class's static constructor names, for every `SyntaxKind`, the routines that emit it or that it
   is never emitted, as SharedTreeWalk L49-58 checks its own switch.
2. **Bridged side** (file 1, called from file 12 in the constructor, **before** `ForLoopPreparation.PrepareRecording`):
   a read-only pre-order walk of the `AstProgram` **written in the form of `ForLoopPreparation.Preparer`'s `Walk`**
   (ForLoopPreparation.cs L224, L271-288: an explicit walk over declarators, case tests and bodies, the catch
   parameter, object-pattern key, value and default, `AstMeta`'s names, labels and every other child, in the bridge's
   build order), **not** on `AstReduce`'s base. A node reached twice (the shorthand and rest shapes above) is listed
   **once**, by reference, as the pass's own walk already does (`if (!ReferenceEquals(property.Init, property.Key))`,
   ForLoopPreparation.cs L590). Every `AstEmptyExpression` is skipped.
3. **Pairing**: the two lists are zipped. Each pair must have equal classes, and every leaf pair is anchored: an
   identifier's token offset and name equal the library node's span offset and name; a literal's token offset equals the
   span offset. Both maps are filled with `TryAdd`, and a bridged node already present is a difference like any other
   (one recorded pair per shared node). **On the first difference of length, class, anchor or key, the join is dropped
   for the whole compile** (`sharedJoin = null`): every expression then takes today's bridged path. The join never
   throws, except under the off-by-default diagnosis switch in its `check` mode (7.3), which no gated step sets.
   Whether the two walks agree on every shape of every gated input cannot be shown from files before a run: it is risk 1
   (13) and R-4-4's measurement (Q-155-136) [open].
4. **Rule H** (the for-loop heads; finding 4): pairs reached through a `for` statement's init, test or update, or a
   `for-in`/`for-of` statement's init, are walked for the alignment but **not recorded**; those expressions stay bridged
   (5's family). Nodes the pass makes or rebuilds are new objects, so they are never in `sharedOf` either.

```csharp
// Row SC1 (commit 4; answers 132a and 164a): the expression lowering reads the shared tree's nodes. Each bridged node
// the bridge made from a shared-tree node is paired with it once, before the for-loop pass, in the bridge's order; a
// compile whose two orders differ anywhere keeps the bridged lowering for every expression.
var order = resolutions?.SharedOrder;                       // made on the parse thread (file 11)
sharedJoin = order == null ? null : SharedJoin.Pair(order, jScript);
jScript = ForLoopPreparation.PrepareRecording(jScript, directEvalDepth, forLoopRecord);   // L267, unchanged
```

**Cost** [inference]: one list built in the parse (linear), one read-only walk of the bridged tree (linear), one zip
with two dictionary inserts per node; nothing per site later but one dictionary read per expression visit (3.2). The
library tree's expression nodes stay reachable through `bridgedOf`/`sharedOf` for the compiler's life (finding 5; the
model itself stays a local and is dropped as today). **Memory** grows by the two dictionaries and the kept nodes [open:
whether a library node holds its parent or the model; the lowering reads neither].

**Why not keyed by span** [S]: the bridged node's start is its first token, which for `(a) + b` is `a`, not `(`; a
span key would need the bridge's start/end rule per type and would pair a rebuilt node with its original by span, which
is exactly the 3g residual A1's mechanism (a renamed head identifier read by its source name). The identity pairing
cannot pair a rebuilt node.

### 3.2 The dispatcher, the entry line and the fallback (file 2; files 12, 13) [code + S]

```csharp
// The entry, first line of each ported override (file 13): a node the join pairs, of a kind this commit lowers on the
// shared tree, is lowered from its shared-tree node; any other keeps the bridged lowering below, unchanged.
private bool TryLowerShared(AstNode node, out BExpression result)
{
    if (sharedJoin != null && sharedJoin.SharedOf(node) is Lib.Expression shared && SharedLowers(shared))
    {
        result = LowerShared(shared, node.WasParenthesized);
        return true;
    }
    result = null;
    return false;
}
```

- **`SharedLowers(node)`** is a pure function of the library node: true for the kinds the part has ported, false for
  the family boundaries of section 2 (a call whose callee is the identifier `eval` and is not optional; a call whose
  callee is `super`; `ImportCall`; a `MetaProperty` other than `new.target`; function, arrow and class expressions; a
  bare `SpreadElement`, which its parent lowers, fix MS-6). Because it is pure, a library parent that meets such a child
  calls `Visit(PartnerOf(child))`, the override's entry line answers false for it, and the bridged body runs: **no
  loop**. **Rules** (fix MS-7): a node-level fallback is decided **only** in `SharedLowers`; no port ever calls
  `Visit(PartnerOf(self))` (the entry line would send it straight back, without end); the library path keeps no
  thread-static or other per-thread state (below), and any state a port holds is released in `try`/`finally`, as
  `AstMapVisitor.Visit` L44-49 does.
- **`LowerShared(node, parenthesized)`**: a switch over the library node's type, each case a port (3.3-3.6), with
  `parenthesized` the bridged node's own `WasParenthesized`. **Every library child a port lowers is entered through its
  partner**: `Visit(PartnerOf(Unwrap(child)))`, where `Unwrap` steps through `ParenthesizedExpression`s (a parenthesised
  sequence is the sequence); the partner's override runs its entry line, which returns to `LowerShared` for that child.
  A port may call another port's core directly only for a leaf (an identifier or a literal, which does not recurse),
  as `typeof name` does today with `VisitIdentifier(id, false)`.
- **The stack guard** (rewritten at review, fix MS-3) [code + S]: the library path has **no guard of its own**. Because
  every child is entered through `Visit(PartnerOf(...))`, every library step passes through the bridged base's
  `AstMapVisitor.Visit` (A/AstMapVisitor.cs L33-50), whose instance guard alone measures depth and segments onto a fresh
  stack (`StackSegment.Continue`, `CompilationStack.RunOnFreshStack`), restoring its anchor around each hop. The draft's
  `[ThreadStatic]` library guard is withdrawn: the bridged base's anchor is a per-instance field (A/AstMapVisitor.cs
  L27), set on the first thread, so a library guard that continued onto a pooled worker would have let a frontier child
  entered there (`Visit(PartnerOf(child))`) compare the first thread's anchor with the worker's stack; the draft's claim
  that "an anchor never spans two stacks" was false. *Alternatives not taken*: one shared guard reached from both
  paths (the bridged one is private in `A/`, 83a); continuing a library segment by calling `Visit(PartnerOf(node))`
  (the same effect with two guards).
- **`BridgedView(child)`** (fix MS-5) [code]: every type, operator or flag test a port makes on a child goes through one
  helper that maps a library expression to (its bridged class, its inner node, whether it was parenthesised):
  parentheses are transparent, and finding 3's class table applies (`this` is an Identifier named `this`; logical,
  private-in and assignment are BinaryExpression; update is UnaryExpression). The bridged visitors test children after
  the bridge has dropped parentheses and merged those classes, so o3g's answers depend on it: `-(5)`, `typeof (x)`,
  `delete (x)`, `delete this` (VisitUnaryExpression L28-39, L50-62); `IsAnonymousFunctionDefinition` and
  `NamedEvaluationNameOf` on `right` (VisitAssignmentExpression L192-198, L1217-1222; ModelFacts L884-913), so
  `f = (function(){})` is still named; `IsNamedEvaluation(p.Init)` in the object literal; `VisitConsumedBy`'s
  `is AstIdentifier` / `is not AstBinaryExpression` (NumericSpeculation L159-185) [oracle: M5 `f|h|a|k`, M7
  `undefined|true|true|-5|bigint`, the specification's answers; o3g's not recorded]. Each such test in the ported files
  is translated through the helper; the lines to translate [scan: `git grep -c -E 'is (not )?Ast[A-Za-z]+|\.Type (==|!=)
  FastNodeType|as Ast[A-Za-z]+'` over `C/Expressions/` at R4, lines per file]: VisitAssignmentExpression 23,
  VisitObjectLiteral 25, VisitCallExpression 14 (the eval branch's among them), VisitUnaryExpression 10,
  VisitTaggedTemplateExpression 9, VisitArrayExpression 4, VisitBinaryExpression 4, VisitMemberExpression 4,
  VisitTemplateExpression 2, VisitConditionalExpression 1, VisitIdentifier 1 (NumericSpeculation 16 stays bridged, 9).
  Under the join the helper's class equals the partner's class by construction (the pairing checks classes).
- **`PartnerOf(node)`** reads `bridgedOf`; it is used for (i) entering every child (above: only the partner's identity
  is read, to reach its override), (ii) the boundary children, (iii) the frontier (function, arrow, class expressions;
  object-literal methods, getters and setters; a `CoverPattern` target), (iv) the AST-keyed facts that stay with 9
  (`NumericSpeculation`'s trees by `AstExpression` identity) and (v) the debug name `AccessCode` needs nowhere (3.5
  mirrors it on spans). Uses (ii)-(iv) are **residual bridged reads** listed in R-4-2.

**Why the bridged bodies stay whole** [S]: they are the path for every node the join does not pair (for-heads, the
pass's nodes, a dropped join, the boundary families) until 5-9, and are deleted with the base at 10. Leaving their
bodies untouched (one entry line each) keeps today's answers on that path by construction. *Alternative not taken*:
rewriting the bridged bodies as shims over the library ports (they would need a library node for nodes that have none).

### 3.3 Part 4a: identifiers, `this`, literals, templates, `new.target` (files 3, 4, 14-16) [code + S]

**Identifier** (`Lib.Identifier`; today `VisitIdentifier(AstIdentifier, true)` L158 -> L273-460): the port keeps every
route in its order, reading `node.Span.Offset` and `node.Name` where today reads `identifier.Start.Span.Offset` and
`identifier.Name` (the bridge sets the token at `identifier.Span.Offset` with the same name, B/ L19-20, so every facts
key is equal by construction):

| Route (o3g) | Port | Equal because |
|---|---|---|
| `TryResolveEvalShadow` L33-156 (CI-13), first at L453 | the `(offset, name)` core (file 14) | same code |
| `arguments`: `TryGetArgumentsRoute` L323 (CI-14 via Resolutions L514, L559-719) | the core (file 15) | same code; ArgumentsChain unchanged |
| kind routing: `TryGetStaticIdentifierVariable` L184-201, `TryGetStorageByKind` L203-215, `GlobalAnswerHasStorage` L222-224 (CI-12 through `IsScriptAnnexBAliasName`) | the cores | same code; storage found by name (RS1) |
| the undefined fold L288-298 | ported as is | same tests on the same answer |
| the eval-flag reads L357 (3a-50's eval form, R-3d-4's group, 156a: commit 10), L384 | ported as is; **not** rewritten as a model `FunctionKind.EvalCode` read | reading that kind "may be" reading the goal (design-3d 3.3); 156a keeps the group for 10 |
| `this` (the bridged `AstIdentifier` named `this`) | `Lib.ThisExpression` lowered by the same code the bridged path runs for the name `this` | same code; the model has no reference for `this` (a miss, as today) |

**`super` as an object** (`VisitSuper` L1235 `scope.Top.ThisExpression`): ported for `super.x` (4c); a super call stays
bridged (6).

**Literals** (`VisitLiteral` L11-56): null and booleans; numbers from `NumericLiteral.Value` (the bridge's token carries
`number.Value`, B/ L184-193), BigInt and decimal from the literal's source text at its span (the bridge's token spans it);
strings from `StringLiteral.Value` (B/ L195-196); regular expressions from `Pattern` and `Flags` (B/ L37-42).

**Untagged templates** (`VisitTemplateExpression` L15-53; FastParseException at L31 kept in place): pieces read
`TemplateElement.Cooked` as the bridge's token does (B/ L390-391; the model-soundness lens checked that the untagged
cooked text equals `Cooked`, `StringValue = CookedText ?? text`). An untagged template's invalid escape is an early error
(the library refuses it), so `PartiallyCooked` is unreachable on this path [inference; risk 7]. No untagged path reads
the raw text.

**`new.target`** (`VisitMeta` L10-58 less `import.meta`; its FastParseException at L25 kept): ported; `import.meta` stays
bridged (7).

### 3.4 Part 4b: unary, update, operators, assignment (files 5-7) [code + S]

- **Unary** (`VisitUnaryExpression` L18-214): `typeof` of a name (the no-throw form, `VisitIdentifier(id, false)`'s
  core), `delete` of a name with **CI-11** (`delete arguments` in a non-arrow function gives false without a with,
  `DeleteIdentifier` under one, L67-85) and the eval-shadow delete (L89-100), `delete` of a member and of `super.x`
  (L121-123), and the rest. The `this` test at L62-65 reads `ThisExpression`.
- **Update** (`Lib.UpdateExpression`; today an `AstUnaryExpression` with the prefix flag into
  `InternalVisitUpdateExpression` L66): a library-form core of the 453-line method, with the speculative-slot branch
  (L168-187) reading the variable's speculation fields as today (the cells are the lowering's, RS1). RS4 kept: an update
  of a const throws `TypeError` at run time [oracle (the specification's answer; o3g's not recorded) F08 `TypeError`].
- **Binary** (`VisitBinaryExpression` L14-502): the operator from `Lib.BinaryOperator` by the bridge's table (B/ `Binary`);
  `TryCreateSpeculativeNumericTree` (L39) is asked with the **bridged partner** (its trees are keyed by `AstExpression`
  identity, 9's family; R-4-2).
- **Logical** (`TokenTypes.BooleanAnd`/`BooleanOr`/`Coalesce`, B/ L119-125), **private-in** (`#p in o`, B/ L129-134),
  **conditional** (L11-96), **sequence** (L9-21), **await** (L8-13), **yield** (FastCompiler.cs L1241-1245:
  `BExpression.Yield(target, delegate)`; the 32 e-class `yield*` failures are kept, 9).
- **Assignment** (`VisitAssignmentExpression` L1-717, the target a name or a member; FastParseException at L115 and L369
  kept in place): plain, compound and logical; the with and dynamic branches; the eval shadow's assignment
  (`ShadowAssign`, L405-467) **including its parenthesised logical target that adds no clear** (kept, 5.1); NE1's naming
  as today (`NamedEvaluationNameOf`, `IsNamedEvaluation`; the parenthesised target test at L192 reads the bridged
  partner's `WasParenthesized`, F02; the right side's anonymous-function tests go through `BridgedView`, so a
  parenthesised anonymous function is still named, M5, 3.2); **the right side of a logical assignment to a name compiled twice** (NamedRight L594-619) kept, so
  the off-by-default deferral count is unchanged (5.1). A `CoverPattern` target: `CreateAssignment(PartnerOf(target),
  value)` (bridged, section 2).

### 3.5 Part 4c: members, calls, `new`, optional chains, tagged templates (files 8, 9) [code + S]

- **Member** (`VisitMemberExpression` L12-211, `CreateMemberExpression` L197-273): dot, computed, private and `super.x`;
  the computed-key speculation storage (L153, 9's) asked with the partner. **`AccessCode` mirrored on spans**
  (`A/AstExpressionExtensions.cs` L161-200): a computed access declines; a spine through a parenthesised base declines
  (`(a || b).c`); otherwise the text from the spine's leftmost start (through `new` and tagged templates as `LeftmostToken`
  walks) to the member's end. The nullish-access message texts depend on it (step c, 9) [risk 6].
- **Call** (`VisitCallExpression` L21-994 less the eval branch L92-330 and super calls L544): the callee's `this`
  (member, parenthesised member `(o.f)()` keeps it, comma loses it [oracle (the specification's answer; o3g's not recorded) F15 `true|false`]), the with-callee `this`
  (L600-603; [oracle (the specification's answer; o3g's not recorded) F10 `true`]), arguments and spread (`VisitArguments` L51), optional calls. **`(eval)(src)`** is still
  a direct-eval candidate (the parenthesised callee is the identifier, [oracle (the specification's answer; o3g's not recorded) F03 `number`]) and goes to the bridged
  eval branch; **`eval?.(src)`** is not (the optional flag; [oracle (the specification's answer; o3g's not recorded) F04 `outer`]) and is lowered as an ordinary call, as
  today.
- **New** (`VisitNewExpression` L9-16), **optional chains** (`ChainExpression`; the bridge's `inOptional` and
  `IsOptional` recomputed from the library chain as `Link` does, B/ L316-360; [oracle (the specification's answer; o3g's not recorded) F17 `TypeError`]), **tagged
  templates** (`VisitTaggedTemplateExpression` L46-307): cooked from `Cooked`, an invalid piece's cooked `undefined`
  from `Cooked == null` [oracle (the specification's answer; o3g's not recorded) F06 `true|\unicode`]. **Raw text** (rewritten at review, fix MS-1, blocking) [code]: o3g
  does not read a library raw value; it takes the bridged token's text (`r = l.Start.Span.Value`, L70), which the
  bridge builds over the library piece's span (B/ L390-391) and which includes the piece's delimiters (the library's
  `ReadTemplate` starts at the `` ` `` or `}` and ends after the `` ` `` or `${`), strips one leading `` ` ``, then
  **every** leading `}` (`r.TrimStart('}')`, L75), then a trailing `${` or `` ` ``, then
  `NormalizeTemplateLineTerminators`. So the port takes the **source text at the template element's span** and applies
  exactly those trims in that order, and folds `rawHash` from that text; it does **not** read `TemplateElement.Raw` (the
  specification's TRV, `"}a"` for `` String.raw`}a` ``). Reading `Raw` would move o3g's answer toward the specification
  on every tagged template whose head, middle or tail text begins with `}` [oracle M1 `"}a"`, M1b `"0}b"`, M1c
  `"0}}c1d"`, the specification's answers; o3g's traced from code, not run: `"a"`, `"0b"`, `"0c1d"`], an unlisted move
  under 131a. o3g's answer there is a known divergence, kept at 4 (R-4-9); whether to fix it is the owner's
  (**Q-155-138**). **The strings object's site key** (fix MS-4) [code]: o3g keys it by `template.Start.Span.Offset`
  (L123), and an `AstTaggedTemplateExpression`'s `Start` is its **first template piece's** token
  (`A/Expressions/AstTaggedTemplateExpression.cs` L9-10, `arguments.FirstOrDefault().Start`), not the tag's; so the port
  keys by **the first template element's span offset** (equal to that token's offset, B/ L390-391) with the same
  `rawHash`, never by the tagged expression's own span start. Keyed by the tag's start, `` f`x``x` `` would give its two
  sites one frozen strings object [oracle M2 `false`, M2b `false`].

### 3.6 Part 4d: array and object literals (file 10) [code + S]

`VisitArrayExpression` L27-155 (holes, spread) and `VisitObjectLiteral` L125-562 (FastParseException at L159, L195, L348
kept in place): data properties, shorthand, computed keys, `__proto__`, spread; **methods, getters and setters** go to
`CreateFunction` with the bridged partner of their function node (6's frontier) and their keys' names as today [oracle (the specification's answer; o3g's not recorded) F18
`1|get g|1`]; NE1's naming as today (149a's items stay with 6). **The dead by-name lookup** at L269-272
(`scope.Top.GetVariable(id.Name).Expression`, unreachable: every computed property leaves by `continue` at L215-258) is
**not ported** (no answer changes; a `GetVariable` on a missing name would throw) [code + inference].

### 3.7 What commit 4 does not read [code + S]

No new model member; no `ScopeOf`, `ParentOf` or `Scopes` read (the lowering's scope stack stays, 5's and 6's pushes);
no goal (5.4); no change to `MapResolutions`' answers, the facts maps or their keys.

### 3.8 Per-compile cost [inference]

Linear additions per compile: the library order (one list), the bridged pre-order walk, the zip; one dictionary read per
bridged expression visit. **Forbidden** [S]: any per-node or per-function scan of either tree (a quadratic scan on the
timing test's 2,000 functions would give about 16x).

## 4. Rulings carried

| Item | Records | Commit 4 |
|---|---|---|
| 164a stage map | records L1190 | expressions only; the families of 5-11 left (2); a split of 4 is **Q-155-134** |
| 131a | any unlisted answer change stops | no move predicted (9); the kept known answers (3d-06, 3e-09, R-3e-9's forms) unchanged |
| 132a (u) | (u), records L1122: "for commits 3c-3g the correspondence table ... field 5 ... governs which rows commit 3 owes" | applied to 4 through 164a and the RB-32 brief, not through (u)'s own text; SC1's and RS1's "4-9" shares only (1, 2); the post-run reading confirmed by the owner through Q-155-134 (0) |
| 87a | a reviewed paper design with predictions first | this text; section 14 for the fixer |
| 90a, 136a, 147a, (civ) | `STEPC_OWNER_IDS` `3c 3e` | no step-c leniency at 4; **Q-155-137** pre-drafted (6) |
| 98a | an allow file against 3g | header only, `A3_ALLOW` unset (10) |
| 89a, 94a | new step inputs are the owner's | none drafted as an input; the forms and a filtered test run are **Q-155-136** |
| 105a, 161a | the B1REF route | `b1ref-list-for 4` = 140a's list `d4a690f4`; `b1ref-order` the lib's (8, 9) |
| 118a, 156a | the goal | 4 reads no goal (5.4) |
| 159a | R-3e-9 with 4-9; the words "that commit's design decides" and "(the arguments binding is storage)" are the chosen option's description, `rb29/design-3g.md` L920, not the recorded answer (records L1188) (fix R-10) | placed at 6 (5.1), in **Q-155-135**; the option tied R-3e-9 to storage, RS1's "4-9", which 6 (functions: where the arguments binding is made) takes |
| 160a | one docs hop over R4 | `docs_hops WT R4 o3g 4` rc 0 before the first gated step (9.1) |
| 162a | refuse an unresolved base | the four start-line commits on no ref stay reachable (no gc, no prune) |
| 163a | no merge rules | none needed |
| (lxxiii)(4), (cv) | budgets | compile <=6, dev <=3, diag 0, modules 0 (diag only under Q-155-136) |
| (lxxiii)(5) | pre-draft the step-c stop | Q-155-137 (6) |
| (lxxiii)(7) | rescan CI-11..CI-14 | 5.5 |
| 83a, 74a | | nothing outside the folder; no Frontend change |
| 139a | the for-loop pass's copy to 10 | ForLoopPreparation unchanged; its heads stay bridged (Rule H) |
| 149a | 3f's naming leftovers with 6 | kept unchanged on both paths |
| (ciii) SI-1, (cv) | R4 wording corrections ride a records commit after 4 | inherited (5.3) |

## 5. Residuals and records

### 5.1 Every carried-in item, placed [RECORDED + code]

| Item (authority) | Placement | How / why |
|---|---|---|
| **3d's leftovers** (R4 README L1713-1716; R-3d-2, R-3d-3) | **not at 4**: the collectors (`CollectTopLevelFunctionDeclarations` VisitProgram L399, `CollectBlockFunctionDeclarationNames` L420, `CollectTopLevelLexicalBindings` L480, `CollectSwitchLexicalBindings` VisitSwitchStatement L442) and the pass's `hoisted`/`HeadTdzNames` (L403-441) **to 5**; the pushes: block, switch, for, catch, program and the if-clause block (VisitBlock L21, VisitSwitch L38, VisitFor L62/L176/L474, VisitTry L71/L95, VisitProgram L106, FastCompiler.cs L804) **to 5**, CreateFunction L123 and CreateClass L271 (the anonymous class, the FunctionName binding without a push) **to 6** | statement-list analyses and scope pushes, none in an expression visitor [code: reader 2's grep, re-read]. *Alternative*: a module's top-level collector use with 7 |
| **The copy-out's blocking test** (R4 L1766-1767; R-3e-3) | **to 5** | `IsAnnexBHoistingBlocked` FastCompiler.cs L954, `GetAnnexBOuterBinding` L973; callers L869, L910, L915, VisitBlock L143, VisitSwitchStatement L67: block and switch function declarations, "for the lowering of statements" (R4's words). The o21 family keeps today's answer until then (R-3e-3). *Alternative*: 6 |
| **The instruments' by-name cell lookup** (R4 L1873-1874; R-3g-2) | **to 9** | `TryResolveFreeName` CreateFunction L908-917, called only by `RecordDeferrability` (L770) and `PredictCaptures` (L829), behind the two off-by-default switches: deferral and tiering. *Alternative*: 6 (CreateFunction's file) |
| **R-3e-9 and the arrow `var arguments` family** (R4 L1755-1762, L1897-1898; 159a) | **to 6**, its design decides (159a) | the site VisitBlock L108-137 tests `scope.RootScope.Function` (an arrow's is its enclosing function); a fix reads `FunctionFactsOf(arrow).IsArrow`/`DeclaresVarArguments` (ModelFacts L301, L309) at function-body instantiation: the functions family. A fix is a toward move (o3g 1, spec TypeError), a listed move under 131a, asked at 6. Commit 4's identifier and assignment ports re-host `TryGetArgumentsRoute` (VisitIdentifier L323, VisitAssignmentExpression L206, L762) and keep the family's answers [oracle (the specification's answer; o3g's not recorded) F11 `2`; snippet 3a-39 equal to node at 3g, reader 3]. *Alternative*: 5 (VisitBlock is a statement visitor) |
| **3f's open items in the assignment visitor** (R4 L1818-1826, L1901-1903: "placed by the re-plan"; 164a placed none) | **ported unchanged at 4; their fixes placed**: the right side compiled twice (NamedRight L594-619) **to 9** (only the deferral count sees it); the eval shadow's parenthesised logical target without a clear (L442-467, reach 0, SHADOW_ASG 0) **to 8** (a listed move if fixed); the 107-character comment (L248) and the NE1 comments without an answer number **to 120a's comment-only cleanup** (their bridged files are deleted at 10 in any case; the ports' own comments carry answer numbers and do not copy these). **The NE1 sites** (fix R-9) [scan: `git grep -n 'NE1'` over `C/` at R4, lines without an answer number]: eleven 3f lines, VisitAssignmentExpression L243, L292, L424, L455, L585; VisitObjectLiteral L235, L284, L383, L433; ModelFacts L401 and L916 (file 16 changes ModelFacts but not those two lines, which stay unchanged). R4 L1827 says "seven" [open: R4's count of seven is not reproduced from the code; every one of the eleven is placed here, so the placement does not depend on which seven R4 meant] | **Q-155-135** (placing them is a reading of R4's "placed by the re-plan"). *Alternative*: fix the double compile and the comments at 4 (no answer moves; Q-155-135 option 2) |
| **3f's two open items outside the compiler folder** (R4 L1822-1826; fix R-1) | **the owner's (83a)**, not a commit of 4-9 | "a name that a binding store gives outside named evaluation (a catch binding, a for-of binding, a pending value from an array), outside the compiler's folder" and "the runtime's placeholder test, outside the compiler's folder, which reads a class's own name and converts it" [RECORDED, R4 README at `4234139b`]. A fix outside the compiler folder is owner-reserved (83a), so neither is placed by this design; Q-155-135 says so in its text, and its option 3 holds every item for the owner |
| **3g's Recorded leftovers** (R4 L1874-1876; fix R-2) | the counting test's blindness to a tiering change **to 9**; the capture prediction's remark "exactly the set" **to 9** (both are the instruments', deferral and tiering); the two comments that still say the answers are sorted by offset (Resolutions.cs L114 and L216, beside L115 and L218 which say they are no longer sorted) **to 120a's comment-only cleanup** | [code at o3g: L114, L216]. Commit 4 edits Resolutions.cs (file 15, the `(offset, name)` cores near L239-253 and the `SharedOrder` member at L102) and **leaves both comments unchanged** beside the lines it edits; fixing them at 4 is a comment-only change, Q-155-135 option 2 |
| **The class-kind parameters** `createClass`/`forceStrictMode` (R4 L1901-1903) | **to 6** | CreateFunction L35-36, L262, L508; CreateClass L610-789: the functions and classes family |
| **3d-06** (Script global binding order; R4 L1708-1711) and **3e-09** (R4 L1755-1757) | 3d-06 **to 5** (the program's declaration instantiation), 3e-09 **to 8** (an eval in a parameter initialiser; the CI-13 boundary CreateFunction L357-363 is 6's file, the shadow lookup 8's family) | known answers that differ from the specification's, on no gated input; unchanged at 4 |
| **The 3.6 residues** (132a; R4 L1904-1907) | the "No label found" fallbacks (FastCompiler.cs L620, VisitBreakStatement L17) to 5; Execute's three lists (DirectEvalSupport L211, L221, L233) to 8; `CaptureDirectEvalPrivateNames` (VisitCallExpression L982, no caller) to the compiler-folder cleanup | as recorded; commit 4 does not port L982 (no caller) and leaves it |
| **149a's items** (R4 L1818-1822) | with 6 | NE1's sites in VisitAssignmentExpression L192-200, L321-335 and VisitObjectLiteral L235, L284, L383, L433 ported unchanged |
| **114a-M4** (156a) | the first later commit that changes the parse goal: **not 4** | 5.4 |
| **The commit-10 bundle** (R4 L1870-1876, L1890-1900; 156a, 159a) | 10 | the eval chain at a With entry and a holder (R-3a-4), arguments under with (R-3b-14), CI-14's limit, R-3d-4's group, the free-name scan, the two unsafe instrument residuals, the bridge's lists; commit 4 re-hosts their entry points unchanged (5.5) |

### 5.2 Commit 4's residuals

| Name | Shape | Status |
|---|---|---|
| **R-4-1** [code + S] | the bridged expression visitors stay whole as the fallback (for-loop heads and the pass's nodes, a dropped join, the boundary families) | removed as 5-9 move their families; deleted with the base at 10 |
| **R-4-2** [code + S] | residual bridged reads on the library path through `PartnerOf`: speculation trees (`TryCreateSpeculativeNumericTree`, `TryGetSpeculativeKeyStorage`), the frontier (`CreateFunction`, `CreateClass` via `VisitFunctionExpression`/`VisitClassStatement`, `CreateAssignment` for a `CoverPattern`), the boundary children | 6 (frontier), 5 (`CreateAssignment`'s declaration callers), 9 (speculation), 7/8 (boundaries) |
| **R-4-3** [code + inference] | the library's expression nodes stay reachable past the constructor through the join (finding 5; FastCompiler.cs L102's statement reversed and restated in the field comment) | until 10 (the join goes with the bridge) |
| **R-4-4** [S + open] | a dropped join is silent with the switch unset: answers stay today's, but the move is hollow for that compile; how often the two walks of 3.1 disagree on the gated inputs is risk 1 (13) | measured only by **Q-155-136** option 1's run with `SharedJoin.Mode` `check` (7.3). **If option 1 is not taken** (fix F-6), the records commit after 4 (or 4d) says that the move's reach is unmeasured until 10, and 10's design must show a drop impossible before the fallback is deleted |
| **R-4-5** [S] | Rule H: every expression in a `for` head stays bridged | **5 if commit 5 ports the for-loop pass onto library nodes, else 10**, since 139a keeps the pass copying the bridged list until the bridge goes at 10 (records L1139) (fix F-5); an input to commit 5's design |
| **R-4-6** [code + S] | one stack guard for both paths: the bridged base's (`AstMapVisitor.Visit`), which the library path passes through by entering every child through its partner (3.2; restated at review, fix MS-3) | until 10, when the base goes and the library path needs a guard of its own; risk 4 |
| **R-4-7** [code + S] | `AccessCode` mirrored on spans, its declines kept | until the nullish messages are re-derived (10 or later) |
| **R-4-8** [open] | the untraced `eval("var undefined = 5; undefined")` in a function [oracle (the specification's answer; o3g's not recorded) F12 `5`; spec 5]: VisitIdentifier L288-298 keeps the base fold for an Inherited or missing answer; o3g's answer is not run (diag 0); commit 4 ports the fold unchanged, so it moves nothing either way | recorded; 8's design traces it |
| **R-4-9** [code + oracle; found at review, fix MS-1] | o3g's raw text of a tagged template piece that begins with `}` drops every leading `}` (`TrimStart('}')`, VisitTaggedTemplateExpression L75): `` String.raw`}a` `` gives `"a"` at o3g (traced, not run) where the specification gives `"}a"` [oracle M1-M1c]; commit 4's port keeps o3g's trims exactly (3.5), so nothing moves | a known divergence kept at 4; its fix is a toward move under 131a, the owner's: **Q-155-138** (recommended: keep at 4 and record it; no commit named). Its reach on the gated inputs is not scanned [open] |

### 5.3 What commit 5, 6-11 and the next records commit inherit [RECORDED + S]

- **The next records commit** (after commit 4, or after 4d under Q-155-134 option 1): RB-31 SI-1's README corrections in
  place ((ciii), (cv): "a second docs commit over R4 before 4 would make 4 refuse"); R-4-1..R-4-9 with their reach; the
  answers to Q-155-134..Q-155-136, Q-155-138 (and Q-155-137 and Q-155-139 if asked); the placements of 5.1. **No records
  commit falls between 4a and 4d** under Q-155-134 option 1 (only 4a has a docs hop, over R4), so any owner answer given
  during 4a-4d waits for the records commit after 4d (fix F-4).
- **Commit 5 over that records commit** (fix F-4) [code, lib-v13.sh L290-296]: lib refuses a docs hop for every id but
  3c and 4 ("160a is commit 4's alone"), and 164a gives every family commit its own records commit, so 5 (and each of
  6-11) will stand over one docs commit. **Commit 5's gated steps therefore need an owner answer and a v13 hop change**.
  Pre-drafted as **Q-155-139** (owner-reserved, not decided): to be asked at commit 5's planning, or with Q-155-134 if
  its option 1 is taken, so that one v13 fix carries 4a's hop and, if the owner agrees, a one-hop rule for 5-11.
- **Commit 5** inherits R-4-5 (Rule H), `CreateAssignment`'s declaration callers, 3d's collectors and pushes, the copy-out
  test, the "No label found" fallbacks, 3d-06; **6** the frontier (R-4-2), R-3e-9, the class-kind parameters, 149a's
  items, super calls; **7** `import()`/`import.meta`; **8** the eval branch, Execute's lists, 3e-09, the shadow's missing
  clear, R-4-8; **9** speculation, the instruments' cell lookup, the double compile's count, 3g's counting-test and
  capture-remark leftovers; **10** R-4-1, R-4-3, R-4-4's proof, R-4-5 unless 5 ports the pass, R-4-6, the join, the
  bundle of 5.1; **11** tests and records. **The owner** (83a): 3f's two items outside the compiler folder; R-4-9
  (Q-155-138).
- **A keep bundle before any ref-writing stage** ((cv)): the four start-line commits on no ref (`6c3c48ac`, `b0717087`,
  `c51323ad`, `f1460ed0`) stay reachable; no gc, no prune in `/home/user/broiler.js`.
- **The first cont batch of this stage** (fix 14 next_facts; (cv)): the fix-14 verifier's read-only-role write
  `v13/work/fix14-verify-q1.txt` (`e2e0a44c`) and its slips, `v13-fix14-actions.log` (`5caa883a`), the `v13-fix14-backup/`
  files, a dated copy of `b1/notes/plan.md` `321b3c0d`, `fix14-wf-output.md` (out of backups): the stage's fixer/closer's
  (this designer writes no cont list). **Done at review** [RECORDED, RB-32-actions.log]: the late DEPARTUREs at
  actions-v13.log L43979-L44003 before it, then the batch 2026-12-17T23:58:31Z (cont L10827-L10848, 21 entries, list
  `fa33bdab`); `fix14-verify-q1.txt` is cont-listed, not removed.

### 5.4 Does commit 4 read the goal? (118a, 156a) [code + RECORDED + inference]

**No.** `ParseProgram`'s goal argument (FastCompiler.cs L231-233) is untouched; file 11 adds an output, not an input. The
flag reads in the ported visitors are eval-flag and module-flag reads (VisitIdentifier L104, L357, L384; VisitCallExpression
L187, L231, L265 are in the bridged eval branch; VisitMeta L24, L36, L62; VisitUnaryExpression L89), ported as they are;
3b's reconciliation recorded such reads as no goal read (design-3g 5.4, citing rb8/carried-items.md L48-71). L357 (3a-50's
eval form, R-3d-4's group, 156a: commit 10) is ported on its base route, not as a model `FunctionKind.EvalCode` read. So
114a-M4's trigger ("the first later commit that changes the parse goal") is not commit 4.

### 5.5 The four scan shapes, rescanned ((lxxiii)(7)) [scan + code]

**Mechanisms** [code at o3g; unchanged since o3f: `git diff --stat f95342dc 0d446088` touches only CreateFunction,
FastCompiler, ModelFacts and Resolutions, none of these lines]: **CI-11** `delete arguments` (VisitUnaryExpression
L67-81, fallback L83-85): **re-hosted by 4b** (ported unchanged). **CI-12** the Script's Annex B alias
(`IsScriptAnnexBAliasName` ModelFacts L820-845, its eval-flag guard L839; VisitProgram L285-301; read from expressions
through `GlobalAnswerHasStorage`, VisitIdentifier L82, L205, L222-223, L290; ArgumentsChain's program-root guard
Resolutions L651-664): **re-hosted by 4a** through the `(offset, name)` cores; the guard and VisitProgram untouched.
**CI-13** the eval-shadow boundary (CreateFunction L357-363, L450: untouched, 6; `TryResolveEvalShadow` VisitIdentifier
L33-156, its name test L41-42): **re-hosted by 4a** (the core). **CI-14** (`ArgumentsChain` Resolutions L624-704,
`CheckHolderChain` L559-594, `CreateHolderArguments` L705-719; VisitBlock L41-43): mechanisms untouched; **entered from
the ports** (VisitIdentifier L323; VisitAssignmentExpression L206, L213, L762, L771).

**Population cross** [RECORDED + inference]: the step inputs are 3g's (= 3f's), so the CI classes are 3f's
(`rb24/work/design/scan-out/cross-ci-3f.txt` `e0bc9d8a`): snippets-d-82 CI14 **9**, other CI 0; b1probes-86, bundle,
vectors, e: CI 0 [reader 3: `delete (arguments` in snippets-d-82 and b1probes-86: 0 files, agreeing with CI11 0].
**Commit 4's reach is every input**, so its overlap with CI inputs is **9 (the CI14 snippets), not 0** as at 3c-3g; each
is predicted unchanged because every CI mechanism is the same code reached with the same keys. The gated stage's paper
check repeats this rescan against the candidate's diff [open].

## 6. Step c: the timing test and 90a's end

[code + RECORDED] `DeclarationDenseSourceTests.ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount` (`T/` L35-104):
500 and 2,000 lines `function f<i>(){return <i>;}`, bound `wide < baseline * 8.0`. **Per function at commit 4**
[inference]: one return argument (a numeric literal: one library node, one pair in the join, one dictionary read at its
visit), the function's binding name (one pair) and its function node (one frontier pair); nothing per reference (the test
has none). Linear; constant per function a few dictionary operations; and the library tree's expression nodes kept alive
for the compile (R-4-3), which on the wide side is a larger live heap for the collector [open: not measured] (fix F-7).
**No leniency**: `STEPC_OWNER_IDS` is `3c 3e`
(fix 14 next_facts; ruling (civ)), so a timing-only fail-then-pass at 4 stops after the 35c rerun (90a), as does a
both-failed taking.

**The other step-c risks** [code + RECORDED]: `DeeplyNestedSourceTests` (6 rows; the 1 MiB chain 2.717 s at 3g) runs
the library path through the bridged base's guard (risk 4); the numeric-speculation, numeric-local, deferral and
allocation-bound classes (621 rows, 7.3) are reached through R-4-2's partner reads (fix P-3); the wall-clock-bounded tests have wide margins at 3g
(`Issue966InertEvalTimingTests` 3.653 s of 60, `Issue966PropertyEscapeShapeTests` 2.154 s of 30,
`M6_PerformanceBaseline_EvalOverhead` 0.676 s of 5; reader 3 from `b1/c3g-g/c/trx`). **History** [RECORDED, the 13
`timing.txt` files of the redo; re-read for c3a-r, c3c-g, c3e-g, c3f-g, c3g-g and `ref/c`]: 4 of the redo's 13 step-c
takings (10 commits; three of the 13 are retakes: c1-taking1-111a then c1, c3a then c3a-r, c3b-g then c3b-r; fix P-7)
failed (8.1x, 8.3x, 9.4x, 9.2x) and passed the 35c rerun; 3f passed first (17.673 s), 3g passed first (14.779 s);
`ref/c` passed (12.004 s). **Prediction**: the timing test passes its first taking with probability about 2 in 3,
independent of a linear commit 4 [inference]; under Q-155-134 option 1 there are four takings (4a-4d), so the chance
that at least one stops is about 1 - (2/3)^4, about 4 in 5 [inference] (a reason Q-155-137 may be asked more than once).

**The stop question, pre-drafted as Q-155-137 in Q-155-127's form** (section 12), **on-stop form recommended**, re-drafted
by the gated stage with its figures. Continuing then needs a v13 fix adding a **4 row** (or the lettered id's) to the
per-commit owner table (`stepc_owner_row`, lib-v13.sh; a dated text; a new list and MANIFEST; self-test cases in fix 13's
form) and a carry of 4's a-c under the list they were taken with. That row is **drafted, never decided**. *Alternative*
[S]: the up-front form (before 4's first gated step), which would add the row before step a; not recommended for a single
commit, **but recommended to be put with Q-155-134 if its option 1 is taken** (four takings), as Q-155-137's up-front
form.

## 7. Snippets, oracle forms and development checks

### 7.1 No snippet [S]

**No step-d snippet is drafted.** Step d is not where commit 4's risk shows (reader 3: optional chains, logical and
compound assignment are nearly absent from snippets-d-82: `?.` in 2 files, `??` 0, compound assignment 0); steps a (K
compiles 96,702 script inputs), c and e carry the expression population. A new snippet or probe set is a new step input
(89a/94a) and also fails the prestart rule (`B1_SNIPPETS` and `B1_PROBES` manifests must be in a cont list recorded by
RB-4's first HELD; re-plan 5.2 L506-508), so it needs an owner answer and a v13 change: **Q-155-136 option 3**, not
recommended.

### 7.2 The oracle forms [oracle]

`work/design/forms-4.js` (`a5056bd3`, 25 forms at the normalisations of finding 3 and the disagreement places reader 1
listed) under node v22.23.5 -> `forms-4-node.tsv` (`1be1b294`): F01 `object|undefined`; F02 `""|g`; F03 `number`; F04
`outer`; F05 `0`; F06 `true|\unicode`; F07 `ABC|2|\``; F08 `TypeError`; F09 `false`; F10 `true`; F11 `2`; F12 `5`; F13
`31|1000|1000|5|15|0.5|bigint`; F14 `a\/b|gi`; F15 `true|false`; F16 `h|0`; F17 `TypeError`; F18 `1|get g|1`; F19
`number1|2|3`; F20 `a|b|2|true|false`; F21 `true|true|false`; F22 `undefined|ReferenceError`; F23 `3|3|2`; F24 `y3`; F25
`2001`. The tests-and-moves reader's 18 forms (`work/read-tests-and-moves/forms-4-candidates.js` `cbae2887` ->
`forms-4-candidates-node.tsv` `887da782`) are evidence too. **Added at review**: `work/design/forms-4-review.js`
(`5e338d48`, 15 forms: the model-soundness lens's M1-M7 and the fixer's R1-R4) -> `forms-4-review-node.tsv`
(`e9aefbb9`): M1 `"}a"`, M1b `"0}b"`, M1c `"0}}c1d"` (o3g differs, traced: R-4-9); M2 `false`; M2b `false`; M3
`1|2|1|2||3`; M4 `12|3`; M5 `f|h|a|k`; M6 `undefined|undefined`; M7 `undefined|true|true|-5|bigint`; R1 `1|b,c|4`; R2
`3`; R3 `2|5`; R4 `2002`. A decorated class and a module with import or export specifiers (3.1's dropped decorators and
`StringSpan` names) have no form here: node v22 has no decorators, and a module form needs module mode [open].

**What the forms can and cannot show** (rewritten at review, fix P-2). These are the programs' answers by the
specification, as node gives them. **o3g's answer at a form is recorded nowhere** (o3g is not run, diag 0), so the forms
**back no step prediction** (9) and cannot by themselves show that commit 4 keeps o3g's answer; **commit 4 must give
o3g's answer at each** (field 7), whatever o3g's is, and whether o3g equals node is not commit 4's question (F12 is
R-4-8's [open]; M1 is R-4-9's, where o3g differs). The comparison that can show it is 7.3's: in the granted diag run
only, the forms run twice on the candidate's one build, once with `SharedJoin.Mode` `off` (every expression takes the
bridged bodies, which are o3g's unchanged: the baseline) and once with `check` (the library path), compared line by line.

### 7.3 The development checks (candidate stage) [S]

- **D1** (`b1/dev/c4-dev1`, development budget <=3): `B1_DEV_SNIPPETS` `snippets-d-82` under the 3e D1 expected file
  `b1/c3e/expected-snippets-3e-dev.tsv` (`d35b286c`), reused unchanged as at 3f and 3g; the step-d probe bundle;
  `b1probes-86` with **`--commit-id 4 --b1ref-list "$(bash lib-v13.sh b1ref-list-for 4)" --b1ref-order "$(bash lib-v13.sh
  b1ref-order)"`** (fix 14: config's 12-id order refuses 4). **CLEAN** needs every DECISIVE and EXPECT row EQUAL, 86
  MATCH, 0 exception lines and 0 build warnings.
- **devcmp** against `b1/dev/c3g-dev1`: **every compared file EQUAL** [inference: commit 4 moves nothing]. Any DIFFERENT
  is a design revision before any gated step.
- **What D1 shows**: the ported paths on the snippets', probes' and bundle's programs (all outside `for` heads take the
  library path when the join holds). It cannot show whether the join held (R-4-4), nor the step-c classes.
- **The run Q-155-136 option 1 asks for** (counted as the one diag run, not modules): on the candidate's archived build,
  in the c3b modules-1 command form (`b1/c3b/modules-1-command.txt`), `dotnet test --no-build` of
  `Broiler.JavaScript.Compiler.Tests`, `Broiler.JavaScript.Integration.Tests` and `Broiler.JavaScript.Parser.Tests`
  filtered to (a) the expression-sensitive classes (`DeeplyNestedSourceTests` 6, `NullishAccessMessageTests` 20,
  `UndefinedPropertyReadMessageTests` 25, `IndexedNullishReadTests` 20, `ArithmeticOperandCensusTests` 14,
  `UpdateTargetCensusTests` 11, `UnaryOperandAfterBinaryOperatorTests` 25, `ExponentiationPrecedenceTests` 37,
  `TaggedTemplateMemberTagTests` 24, `ChainBoundaryCallTests` 16, `ComputedKeyCallReceiverTests` 13,
  `CoverParenthesizedExpressionTests` 59, `CompilerTests` **284**: 270 + 284 = **554** rows; fix P-5) and (b) **the
  numeric-speculation, numeric-local, deferral and allocation-bound classes reached through R-4-2's partner reads**
  (`TryCreateSpeculativeNumericTree`, `TryGetSpeculativeKeyStorage`, whose trees are keyed by `AstExpression` identity;
  fix P-3): `NumericLocalTests` 139, `LexicalNumericLocalTests` 58, `ScalarParameterTests` 57 (it bounds allocation at
  under 100 bytes per call, `T/ScalarParameterTests.cs` L188-220, for a loop body that takes the library path while its
  `for` head stays bridged), `NumericIndexKeyTests` 42, `BlockScopedVarNumericLocalTests` 39,
  `NumericLocalWriteVisibilityTests` 35, `NumericSpeculationTests` 34, `MixedNumericComparisonTests` 33,
  `CapturedNumericLocalTests` 24, `NumericTreeOrderTests` 22, `NumericUpdateReuseTests` 20,
  `SpeculativeNumericReadPathTests` 20, `DeferralPopulationTests` 18, `SpecializingTierTests` 16, `NumericDropCauseTests`
  14, `NumericLocalDefeatTests` 13, `DeferredBodyReentryTests` 11, `DeferredCompilationTests` 10,
  `ImportedOuterNumericPopulationTests` 9, `SpeculativeNumericPopulationTests` 7: **621** rows; in all **1,175** rows [scan:
  `grep -c` per class over `b1/c3g-g/c/rows.tsv`, re-counted at review, every row Passed at 3g]) with a trx logger, read
  key by key against `b1/c3g-g/c/rows.tsv` (`94df923a`); any missing, extra or non-Passed row is a design revision
  before any gated step. **And the diagnosis switch** (rewritten at review, fix P-2): file 1 carries an off-by-default
  switch, `SharedJoin.Mode` (static, read once from the environment variable `BROILER_JS_SHARED_JOIN`, the form of
  `DeferrableFunctions.Counting`, `C/DeferrableFunctions.cs` L86, L96): `check` makes a dropped pairing throw
  `InvalidOperationException` naming the first differing pair in place of falling back; `off` never pairs, so every
  expression takes the bridged bodies (o3g's, unchanged but for the entry line) [inference]; unset (every gated step: no
  step's `env.txt` and no v13 script sets a `BROILER_*` name, design-3g finding 1) it changes nothing. The diag run sets
  `check` for the filtered test run, and runs the D1 programs, the 25 design forms, reader 3's 18 forms and the 15
  review forms **twice on the one candidate build, with `off` and with `check`**, and compares the two outputs line by
  line; any exception (a dropped pairing) or any difference is a design revision. *Alternatives not taken* [S]: no
  switch (R-4-4 then stays unmeasured until 10, and the forms check nothing); a baseline from o3g's own build (it was
  removed at 3g's cleanup, `b1/c3g/cleanup-after-diag-1.txt`; a rebuild is a second build beyond the one diag run).
- **D2, D3** only after a revision; not clean after the third is DEVSTOP_Q, numbered from NEXT_Q then.

## 8. B-1 probes

**None proposed** [S]. **The 86 probes are predicted at their 3g readings** (86 MATCH). **The B1REF route for 4**
[RECORDED, fix 14 next_facts]: the lib sets `B1REF_COMMIT_ORDER` to `1 1a 1b 1c 2 3a 3b 3c 3d 3e 3f 3g 4 5 6 7 8 9 10 11`
(161a); `b1ref_ext_governs(4)` = 0, so `b1ref-list-for 4` prints 140a's list (`v13/docs/b1probe-ref-2026-12-16-140a.tsv`
`d4a690f4`; L10 `ff2-arrow-destructured 3e * manifest`, L12 `blockargs-arrow-non-simple-after 3a * manifest`), both read
against the manifest at 4 as at 3g; `b1ref-ext-check 4` (pin `d4a690f4`, base `34e40da4`, `B1REF_EXT_FROM` 3e) is OK by
the first launch after the base, 2026-12-16T15:46:57Z. **Under Q-155-134 option 1** the ids 4a-4d are outside that order
(rc 2), and `b1ref_list_for` prints nothing for them (lib-v13.sh L457-472) while devcheck refuses an id outside the
order (spec-v13.md L1623), so the v13 fix must come **before 4a's candidate stage** (its D1 devcheck), not only before
its gated steps (fix F-2; section 10 lists the fix's contents).

## 9. Predictions per step

Against 3g (A3_PREV `b1/c3g-g`, label map `ec12c563`, identity) and against `$REF`; PREV_RULE admitted-and-predicted.
**No move against 3g is predicted at any step; any move against 3g stops** (98a: no allow row; 131a). Under Q-155-134
option 1 the same table holds for each of 4a-4d against the commit before it (4a against 3g). The e populations' terser
rows follow the original rows' reach (design-3e L735's premise, carried) [inference].

| Step | Against 3g | Against `$REF` (SUMMARY) | Why |
|---|---|---|---|
| **a** (P, K) | equal row for row (`f3242ad8`) | `stop=0 note=1374 rows=213926` | P: no parser change. K compiles every accepted input (96,702 script variants, 520 module, 8 raw, 9 json at 3g; reader 3, re-derived by the predictions lens as [scan]: 49,489 sloppy + 47,213 strict): the join never throws (3.1 step 3) [inference], the dispatcher has a case or a bridged partner for every node (3.2) [inference]. The 277 P-accepts/K-not rows at 3g are all module variants: 269 module-goal refusals (7's family) and **8 K crashes** (`import.meta` "ReferenceError: import.meta is not available", `VisitMeta` L66: T036092, T037823-T037825, T037827, T037834, T037835, T053035) [scan: reader 3's `a_pk.py` `6e36198e`]; `import.meta` stays bridged, so they stay crashed |
| **b** | equal row for row (`11ca1730`); `parser-sha256` and the for-loop pass hash unchanged | `stop=0 note=700 rows=107196` | the bridge and the pass are untouched and the join is outside every node (predeclared 3.4); the dump reads the bridged tree through the parser facade and the pass by reflection, not the constructor [RECORDED, parse-corpus README L50-69 via reader 3]. 233 test rows in 20 classes (SC1's 19 and `DirectEvalStrictnessAndHeritageTests`; RS1's three among them, 11 + 24 + 23 = 58 rows; the Portable row `BytecodeClosureIsEmitFreeTests`), all Passed [scan: reader 3 over `b1/c3g-g/b/rows.tsv`] |
| **c** | equal to 3g's c row for row (`94df923a`, 7552) | `stop=0 note=0 rows=7552` if the timing test passes its first taking | the expression-sensitive classes (7.3's list (a): 270 rows plus `CompilerTests` 284 = 554) Passed [inference]: the nullish messages through the `AccessCode` mirror (risk 6), the censuses through the same lowering shapes, the deep chains through the bridged base's guard (risk 4). The numeric-speculation, numeric-local, deferral and allocation-bound classes (7.3's list (b), 621 rows, among them `ScalarParameterTests` 57 with its per-call allocation bound) Passed [inference]: they are reached through R-4-2's partner reads, and the speculative tree is built from the same bridged partner by the same code, so its shape and its allocations are today's (fix P-3); timing: 6 (fail-then-pass about 1 in 3, stops) |
| **d** | **0 moves** (`8537cb72`) | `stop=0 note=197 rows=111716` | INFO **97** (86 MATCH; 11 reference moves; none against 3g). The 23 snippets that differ from node at 3g (reader 3: `cmp_snippets.py`, `snippets-node-v22.23.5.tsv` `28d5642c`; re-run by the predictions lens, `snippets-node-rp.tsv` `28d5642c`, compared by `rp_cmp.py` `fe96d01b`: node_eq 59, node_ne 23; list corrected at review, fix P-1): the y04 seven (3a-01..05, 3a-07, 3a-08; 3a-06 equals node), 3a-11, 3a-13, 3a-15, 3a-18, 3a-25..27, 3a-33, 3a-42..44, 3a-48, 3a-49, 3a-51, c3b3-09, s12-eval-scopes (its `es-parameter-against-var` line: node 4, o3g 1, as at `$REF`) keep their 3g outputs exactly [inference]; the 59 equal to node stay equal [inference]. Against `$REF` 38 snippets differ, = 3g's 38 `NOTE d d|snippet` rows, each admitted by an exact-sha row of admit-v13.tsv not tied to a commit [scan, the predictions lens]. The bundle's 171 probes at the specification's answer (reader 3: `probe_vs_spec.py`, same=171); the vectors' expression rows (`syntax/expressions` 59, `semantics/expressions` 11): **70 rows, 61 `match` and 9 `match (divergence no longer holds)`**, each predicted unchanged [scan over `b1/c3g-g/d/rows.tsv`; fix P-6] |
| **e-eval-neg** | equal row for row (`5321421e`) | `stop=0 note=0 rows=694` (660 passed, 34 skipped) | the eval branch stays bridged; the rest ported equal [inference]; direct-eval call shapes in 287 of 347 files (reader 3's approximate tar scan, `scan_e_expr.py` `90d43adc`) |
| **e-annexb-neg** | equal row for row (`b4c9c12e`) | `stop=0 note=0 rows=2102` (4 failed as at 3g: block-decl-func-skip-arguments, script-decl-lex-collision under K1) | Annex B paths are statement paths (5); the expression ports equal [inference] |
| **e-class-neg** | equal row for row (`da520194`) | `stop=0 note=0 rows=5924` (33 failed as at 3g) | 32 of the 33 are `yield*` over a sync iterator in async-generator private methods (16 files x 2), lowered by `BExpression.Yield(target, delegate)`, ported unchanged: **a fix there would be a stop**, not a gain; the 33rd, `class-name-static-initializer-default-export|original`, R-3f-2, with 6 |

**Unchecked from files before a run** (fix P-4): every cell tagged [inference] above (the join holds and never throws,
the dispatcher covers every node, the ported shapes are equal, the classes pass) is first checkable at Q-155-136 option
1's run if it is granted, otherwise at steps a, c and e, where any miss stops (131a). The checkable parts were
re-derived at review [scan, the predictions lens]: a's K population and its 277 P-accepted/K-not module rows (269
refused, 8 crashed at `VisitMeta.cs` L66; `rp_a_scan.py` `10d97dcd`); b's 233 rows in 20 classes, all Passed, RS1's
three 11 + 24 + 23 = 58, and the corpus tool reaching the parser through `FastParser.ParseProgram` and the pass by
reflection (parse-corpus README at R4 L50-95), so the constructor-time join is outside b; e's eval-code files 286
direct + 61 indirect = 347 = 694/2 rows and the 16 yield-star-sync files = 32 rows (`rp_tar_scan.py` `6a18109a`, the
tar read in memory). The forms back no row of this table (7.2).

**Any other move, at any step, stops** (131a; 98a).

### 9.1 The first-stage checks fix 14 names [RECORDED, fix14-wf-output.md L233]

The candidate's and gated stage's first steps: export `B1_LIST_SHA256=fc9c0684...`; file `commit-id.txt` (`4`, o4) before
the first step; after the pair (lib, lib), **`lib docs_hops WT R4 o3g 4`** rc 0 before the first gated step (160a;
`DOCS_HOP_ONE_IDS "3c 4"`); after the first launch, **`lib b1ref-ext-check 4`** OK by 2026-12-16T15:46:57Z; every c4-dev
devcheck with **`--b1ref-list "$(bash lib-v13.sh b1ref-list-for 4)" --b1ref-order "$(bash lib-v13.sh b1ref-order)"
--commit-id 4`**. A3_PREV `b1/c3g-g` (label map `ec12c563`). Under Q-155-134 option 1 each check names the lettered id,
after the v13 fix that admits it (`docs_hops WT R4 o3g 4a`; 4b-4d have no hop).

## 10. The allow file under 98a (against 3g)

**No move is predicted, so the allow file has no data row.** `rb32/allow-prev-4.draft.tsv` is header only. **Filing
(recommended, 3d's and 3g's precedent)** [RECORDED, design-3g 10; `b1/c3g-g/d/env.txt` `A3_ALLOW=unset`]: commit 4's
gated steps run with **`A3_ALLOW` unset**; no `allow-prev.txt` is filed; the draft stays a record. *Alternative* [S]: the
header-only copy filed as `b1/c4-g/allow-prev.txt` and given as `A3_ALLOW`; it admits nothing either way. **Either way any
move against 3g stops.**

**v13 changes commit 4 needs**: **none** under Q-155-134 option 2 (one commit: 4 is in the order, the hop is 4's, no
admit row, no snippet, no probe). **Under option 1** (rewritten at review, fix F-2): a fix in fix 14's form, made
**before 4a's candidate stage** (its D1 devcheck takes `--b1ref-list "$(bash lib-v13.sh b1ref-list-for 4a)"` and
`--commit-id 4a`, which today print nothing and refuse), so before any gated step:
- the lib-held order `B1REF_COMMIT_ORDER_161A` becomes `... 3g 4a 4b 4c 4d 5 6 7 8 9 10 11` (4 replaced by 4a-4d; 4 is
  not made under option 1); `b1ref_ext_governs` then reads 140a's list for each, as for 4;
- `DOCS_HOP_ONE_IDS` changes from `3c 4` to `3c 4a`, with `DOCS_HOP_ONE_ANSWER_OF[4a]=160a` in place of `[4]` (a change to
  160a's scope that the option text names); 4b, 4c and 4d have no hop (each stands on the one before);
- no commit-id filing change (spec-v13.md L372-376 lets brief ids be free but `NOT_MADE_IDS` `1b 1c`);
- self-test cases for the new order and hop; a dated text of the answer; a new list and a new MANIFEST;
- if Q-155-137's up-front form is taken with it, `stepc_owner_row` rows for 4a-4d (each with its dated text);
- if Q-155-139 is answered with it, the hop rule for 5-11.
**Contingent**: Q-155-137 (a stepc_owner row; drafted, never decided); Q-155-138 option 2 (an allow row against 3g and
a probe or snippet for the raw text: a new step input, so also a v13 change); Q-155-139 (the hop for 5 and later).

## 11. The commit message (draft)

```text
SJL-15: lower expressions from the shared syntax tree (SJL-15.5 commit 4)

The compiler's expression lowering now reads the shared library's expression nodes (rows
SC1 and RS1, the expressions family of the lowering on the shared tree):

- Each node the parser bridge builds from a shared-tree node is paired with it once per
  compile, in the bridge's order and before the for-loop pass, in maps the compiler holds
  outside the bridged nodes. A compile whose two orders differ anywhere keeps the bridged
  lowering throughout; an off-by-default switch, for diagnosis only, makes such a compile
  throw instead, or keeps every compile on the bridged lowering.
- Identifiers, this, literals, templates, new.target, unary and update operators, binary,
  logical and conditional operators, sequences, await, yield, assignments, member access,
  calls, new, optional chains, tagged templates, and array and object literals are lowered
  from the shared-tree node. A name's storage stays the lowering's, found by name, with
  the model's answer choosing the route as before.
- Expressions in a for-loop head, the direct-eval call, super calls, import calls and
  import.meta, the destructuring engine, numeric speculation, and function and class
  bodies keep the bridged lowering until their own commits.
- The shared tree's expression nodes stay reachable for the compiler's life, since a
  deferred body is compiled after the constructor returns.

No program's answer changes.

<the two attribution trailers, exact, last: inserted only into the message file written at commit time ($TRAILERS_FILE), which the message check reads>
```

The message names no residual label, step label or file:line. **Answer changes named**: none. Under Q-155-134 option 1
each lettered commit's message keeps the first and last paragraphs and lists only its part's kinds (4a: identifiers,
this, literals, templates, new.target, and the pairing; 4b: unary and update, binary, logical, conditional, sequence,
await, yield, assignment; 4c: member access, calls, new, optional chains, tagged templates; 4d: array and object
literals).

## 12. Owner-reserved points (drafted questions; nothing asked)

Numbered from NEXT_Q `Q-155-134` (Q-155-106 stays reserved); each at most 1,000 characters, headers at most 12
characters, option labels at most five words, recommended first (`work/design/qlen.txt` records the counts, re-run at
review). Q-155-134 to Q-155-137 are the designer's, revised at review (section 14); **Q-155-138 and Q-155-139 were
drafted at review**. **Not drafted as questions** [S]: the join's form (3.1), the dispatcher, its guard and the fallback
(3.2), the library tree kept reachable (R-4-3; a code comment's statement, not a rule), the public surface unchanged
(3.0), no snippet and no probe, the allow-file filing form (10). NEXT_Q after these: **Q-155-140**.

**Ask together now**: Q-155-134, Q-155-135 and Q-155-138; with Q-155-134 option 1 also Q-155-137's up-front form and
Q-155-139. Q-155-136 before the candidate; Q-155-137's on-stop form only on a stop.

### Q-155-134: commit 4's form (164a; 131a; the post-run reading of SC1 and RS1)

**Header:** `4 form`. **Blocks:** commit 4's candidate (under option 1, a v13 fix first, before 4a's candidate stage;
section 10). **Ask when:** now.

> Q-155-134 (SJL-15.5, commit 4). Your 164a made commit 4 the expressions family, one commit; at 164a you did not take
> the split offered for 5 and 6. The design reads SC1's and RS1's field 5 ("4-9") literally, a reading made after runs
> were seen: the expression visitors lower the library's nodes, paired with the bridged tree outside its nodes; the
> bridged visitors stay as the fallback (loop heads, eval, super calls, import). No move is predicted at any step. Size:
> about 31 files and 5,500-7,000 new lines, five times 3a, which used 3 of its 6 compiles and all 3 development checks
> for 1,239 lines. Commit 3 was made as seven lettered commits. How should 4 be made?

1. **"Split into 4a-4d (Recommended)"**: 4a pairing, names, literals, templates; 4b operators, assignment; 4c members, calls, new, chains, tagged templates; 4d array and object literals. This reviewed design serves all four (dated addenda only if a candidate forces one); each part its own candidate and seven gated steps against the one before, with compile <=6 and dev <=3 each; one records commit after 4d; a v13 fix before 4a's candidate.
2. **"One commit, as 164a"**: The same design in one candidate and one gated cycle, with compile <=6 and dev <=3 for all of it (a development-budget stop is likely at this size); no v13 change.
3. **"Pairing only at 4"**: Read SC1 narrowly: 4 keeps the bridged visitors and only adds the pairing; the tree move goes later. A revised design and stage map.

### Q-155-135: where the open items go (R4; 159a)

**Header:** `4 placements`. **Blocks:** the next records commit's wording (not the candidate; option 2 adds to 4's
candidate). **Ask when:** now (with Q-155-134).

> Q-155-135 (SJL-15.5, commit 4). R4 sent four items to "commits 4-9" and left others to the re-plan, which placed
> none. Commit 4 takes none and keeps each answer. Proposed homes: 3d's collectors, the loop pass's lists and the
> block, catch and for scope pushes to 5, the class and FunctionName pushes to 6; the copy-out's blocking test to 5; the
> instruments' by-name cell lookup, the counting test's blindness and the "exactly the set" remark to 9; R-3e-9 and the
> arrow var-arguments family to 6; in the assignment visitor, the right side compiled twice to 9, the parenthesised
> logical target's missing clear to 8; the wide comment, the NE1 comments without answer numbers and two stale "sorted
> by offset" comments to 120a's cleanup; the class-kind parameters to 6; 3d-06 to 5, 3e-09 to 8. Two of 3f's items lie
> outside the compiler folder and stay yours (83a). Place them so?

1. **"Place as drafted (Recommended)"**: The next records commit names each home; each commit's design decides its fix; a fix that moves an answer is asked then.
2. **"Fix the nits at 4"**: Commit 4 also ends the double compile and fixes the comments, the two stale ones included (no answer moves; the deferral count changes); the rest as option 1.
3. **"Hold for the owner"**: The records commit lists them unplaced; you place them there.

### Q-155-136: a test run and the diagnosis switch before the gated steps (diag budget 0)

**Header:** `4 diag`. **Blocks:** commit 4's first gated step (option 1). **Ask when:** before the candidate.

> Q-155-136 (SJL-15.5, commit 4). The diag budget is 0. The development check runs snippets and probes only; commit 4's
> decisive tests first run at step c (deep nesting on a 1 MiB thread, nullish-access messages, operand censuses, tagged
> templates, numeric speculation read through the bridged partner), and K compiles 96,702 scripts at step a. A compile
> whose pairing fails keeps the old lowering silently, so no step can show a hollow move. Your 158a gave 3g one filtered
> test run. Grant, on the candidate's build before step a, one diag run: about 1,175 step-c rows read key by key against
> 3g's with an off-by-default switch making a failed pairing throw, and the snippets, probes and 58 forms run with the
> switch forcing the old lowering and then the new, compared line by line?

1. **"Grant run and switch (Recommended)"**: One diag run (under a split, one per lettered commit): the filtered dotnet test and the forms (design 7.3); any difference or dropped pairing is a design revision before any gated step.
2. **"Test run only"**: The filtered test run with the switch unset; the forms are not run.
3. **"Add forms as inputs"**: The forms join the snippet set as a new step input: a v13 change and a new manifest first.
4. **"No extra run"**: Steps a and c are the first run; a miss stops there; the move's reach stays unmeasured until 10.

### Q-155-137 (contingent; pre-drafted under (lxxiii)(5)): a timing-only step-c stop at 4

**On-stop form** (recommended for one commit; `<...>` from `check-step.txt` and `timing.txt`; under Q-155-134 option 1,
`4` reads the lettered id). **Header:** `4 step c`. **Blocks:** 4's step d. **Ask when:** on stop.

> Q-155-137 (SJL-15.5, commit 4, step c). The timing test (2,000 vs 500 top-level functions, bound 8.0x) failed at
> commit 4's step c, <ratio>x (<wide> ms vs <base> ms); its same-binary 35c rerun passed in <duration>. Your answers 136a
> and 147a were for 3c and 3e only, and STEPC_OWNER_IDS stays 3c 3e (ruling (civ)), so the stage stopped (90a). Commit 4
> adds per function a few map operations (the pairing) and one map read per expression, and keeps the library tree
> alive for the compile; the test holds one numeric literal per function. History: 4 of the redo's 13 step-c takings
> (10 commits) failed (8.1x to 9.4x) and passed their rerun; 3f and 3g passed first. Every other step-c test passed as
> at 3g. How should this taking be read?

1. **"Host timing, continue (Recommended)"**: For 4 only: both takings reported, c maps to c-35c. Before d, a v13 fix adds a 4 row to the per-commit owner table (dated text, prior list) and carries 4's a-c. Both failing still stops.
2. **"Measure first"**: A locked measurement (72a's form) before reading the taking.
3. **"Hold commit 4"**: No further step; you decide after a measurement plan.

The both-failed form asks the same facts with "Measure first (Recommended)", "Retake step c once", "Hold commit 4".

**Up-front form** (not recommended for one commit; **recommended to ask with Q-155-134 if its option 1 is taken**, since
four takings make a stop likely, about 4 in 5). **Header:** `4 step c`. **Blocks:** 4a's first gated step. **Ask
when:** with Q-155-134 (option 1 only).

> Q-155-137 (SJL-15.5, commit 4, before its gated steps). 147a gave 3e an owner route for a timing-only step-c
> fail-then-pass; 4 keeps 90a's end. 4 of the redo's 13 step-c takings (10 commits) failed just above the 8.0x bound and
> passed their rerun; 3f and 3g passed first. Commit 4 adds only linear work and keeps the library tree alive for the
> compile. Made as 4a-4d, four takings make a stop likely. Should the v13 fix that admits 4a-4d also add them to the
> per-commit owner table now?

1. **"Add 4a-4d now (Recommended)"**: The same fix adds their rows with a dated text; no carry; both failing still stops.
2. **"Ask on each stop"**: Keep 90a's end; ask only if it happens.

### Q-155-138 (drafted at review): o3g's raw text after a leading "}" (R-4-9; 131a)

**Header:** `4 raw text`. **Blocks:** the next records commit's wording (under option 2, also 4c's candidate and its
allow row). **Ask when:** now (with Q-155-134).

> Q-155-138 (SJL-15.5, commit 4). Review found that o3g drops every leading "}" from the raw text of a tagged template
> piece: String.raw`}a` gives "a" at o3g (traced from code, not run), where the specification gives "}a". Commit 4's
> design keeps o3g's exact trims, so nothing moves; reading the library's raw value instead would move every such
> answer toward the specification, an unlisted move under 131a. Whether any gated input holds such a piece is not
> scanned. How should it be held?

1. **"Keep and record (Recommended)"**: Commit 4 keeps o3g's raw text; the next records commit lists it as a known divergence; a later commit's design may propose its fix, asked then.
2. **"Fix at 4 as listed"**: The port reads the specification's raw text: a listed toward move, a scan of the gated inputs for its reach, an allow row against 3g for each hit, a probe or snippet for it, and a further review.
3. **"Hold for the owner"**: No placement now; you decide after a reach scan.

### Q-155-139 (drafted at review): the docs hop for commits 5-11 (164a; 160a)

**Header:** `5 docs hop`. **Blocks:** commit 5's first gated step. **Ask when:** with Q-155-134 if its option 1 is taken
(one v13 fix then carries both); otherwise at commit 5's planning.

> Q-155-139 (SJL-15.5, commits 5-11). Your 164a gives each family commit its own records commit, so commit 5, and each
> of 6-11, will stand over one docs-only commit. The v13 lib allows that hop for 3c (130a) and 4 (160a) only; for 5
> every gated step would refuse. Should the v13 fix that admits commit 4's form (or, for one commit 4, a fix before 5)
> also let 5-11 stand over at most one docs-only commit, in 160a's form?

1. **"One hop for 5-11 (Recommended)"**: Each of 5-11 may stand over at most one docs-only commit (never a merge, no step input, nothing outside docs/), by id and count as for 3c and 4; a dated text of the answer.
2. **"Ask at each commit"**: Keep the hop per commit; a question before each of 5-11.
3. **"No records commits between"**: The records ride after 11 only (a change to 164a's map).

## 13. Risks the review should test

1. **The pairing's order** (3.1, rewritten at review): the library side's builder routines and the bridged walk give the
   same order for every shape the bridge builds (declarators, cases, catch parameters, labels, meta names, shorthand and
   rest shapes, default parameters, elisions, decorators, static blocks, module specifiers, templates, chains,
   private-in, object keys, `new`); the anchors catch a shift; a drop keeps today's answers. **R-4-4's open item lives
   here**: how often the two walks disagree on the gated inputs cannot be shown from files; only Q-155-136 option 1's run
   with `check` measures it (the forms M3, M4, R1-R3 and the D1 programs), and a decorated class and a module with
   specifiers have no node form [open].
2. **Rule H is complete** (3.1 step 4): every node the for-loop pass makes, rebuilds or mutates (L742-1103; the in-place
   `pat[i]` of L780-796) lies under a head Rule H skips; F05 (`0`) is such a form; `ForLoopTemporaryEvalTests` and
   `Issue650ForLoopScopeTests` exercise the temporaries. The model-soundness lens checked that `pat[i]` and `elements[i]`
   are head-only and that `Preparer.Walk` throws if an expression is ever replaced.
3. **`SharedLowers` is pure** (3.2): no bridged body calls back into the library path for the same node, and no port
   calls `Visit(PartnerOf(self))`; the boundary tests (eval callee, super callee, import, function/class expressions,
   a bare spread) are decided on the library node alone and agree with what the bridged bodies treat as those cases
   (`coalesce` for `eval?.()`, `WasParenthesized` for `(eval)()`; the lens found the two agree).
4. **The stack guard** (3.2, rewritten at review): the library path has no guard of its own and passes through the
   bridged base's at every child; a 9,000-operator chain on a 1 MiB thread, the 200-level parenthesised conditional,
   and a deep chain whose middle holds a function expression (R4 `2002`, entered on a pooled worker) complete;
   `DeeplyNestedSourceTests` 6 rows.
5. **Facts keys** (3.3): every offset-keyed read (name references, reference facts, arguments routes, direct-eval
   entries, the alias set) uses the library node's span offset where the bridged token's offset was used; the bridge sets
   one from the other (B/ L19-20) for identifiers; `this`, `super`, private names and member `IdentifierName`s were
   checked by the lens.
6. **`AccessCode`'s mirror** (3.5): equal text or equal decline for every member access, including `new Foo().bar`, a
   tagged-template base, comments and whitespace inside the span, and an EOF end token; the nullish-access message
   classes (65 rows at c) read it.
7. **Templates** (3.3, 3.5, rewritten at review): an untagged template never reaches `PartiallyCooked`; a tagged
   template's raw text is the source text with o3g's trims (M1-M1c keep o3g's answer, R-4-9), its cooked and `undefined`
   values as today, and the strings object keyed by the first element's offset (M2, M2b).
8. **Type tests through `BridgedView`** (3.2, added at review): every `is Ast*`, `as Ast*` and `.Type ==` test in the
   ported files reads the child's bridged class with parentheses transparent (M5, M7; the per-file counts of 3.2).
9. **Per-compile cost and step c** (3.8, 6): the pairing is linear; no per-node scan; the dictionary reads are O(1);
   memory of the kept nodes on the 2,000-function program [open].
10. **The frontier** (R-4-2): `CreateFunction`, `CreateClass` and `CreateAssignment` called with the partner of the
    library node give today's code (named evaluation names come from the same facts maps).
11. **The size** (Q-155-134): whether a reviewable candidate of option 2's size is feasible within compile <=6, dev <=3.
12. **Comments and labels** (3.0): no residual label or file:line in an added line; every new comment names its answer.

## 14. Changes at review

Made by the RB-32 fixer and closer on 2026-12-18 (stage log `b1/notes/RB-32-actions.log` from its START line
2026-12-17T23:56:03Z) from the four lenses' findings (model soundness, predictions, records, feasibility): 32 in all,
2 blocking, 18 should-fix, 12 nits. The pre-fix package is kept under `work/pre-fix-rb32/` (`design-4.md` `1a9b8e3c`). Each finding
below has its lens's letter (MS, P, R, F) and its order in that lens's list. Outcome **FIXED** means the package text
changed as named; **ANSWERED** a nit answered in text; **DRAFTED** an owner-reserved point put as a question, not
decided. No finding was rejected.

| Finding | Severity | Outcome | Where |
|---|---|---|---|
| MS-1 tagged-template raw read from `Raw` would move o3g's answer after a leading `}` | blocking | FIXED: raw from the source text at the element's span with o3g's exact trims; `Raw` not read; M1-M1c added; R-4-9 recorded; the toward fix **DRAFTED** as Q-155-138 | 3.5, 3.3, 5.2 R-4-9, 7.2, 13 risk 7, 12 |
| MS-2 the join's walks (type-keyed table, `AstReduce` base) cannot align ordinary programs | blocking | FIXED: 3.1 rewritten: a builder-by-builder, context-sensitive library side; a bridged walk in `Preparer.Walk`'s form; the shorthand, rest, AssignmentPattern, elision, decorator, StaticBlock and specifier rules; `TryAdd` with one pair per shared node; R-4-4's open item moved to risk 1; M3, M4, R1-R3 added | 3.1, 5.2 R-4-4, 7.2, 13 risk 1 |
| MS-3 the thread-static library guard leaves the bridged anchor spanning two stacks | should-fix | FIXED: the library path has no guard of its own and enters every child through its partner, so the bridged base's guard alone segments; the false invariant withdrawn; R-4-6 and risk 4 restated; R4 deep chain with a function expression added | 3.2, 3.0 file 2, 5.2 R-4-6, 6, 13 risk 4 |
| MS-4 tagged-template site key | should-fix | FIXED: keyed by the first template element's span offset, never the tagged expression's start; M2, M2b added | 3.5, 13 risk 7 |
| MS-5 type and flag tests must see through parentheses and the bridge's merged classes | should-fix | FIXED: `BridgedView` helper required for every such test; per-file counts given [scan]; M5, M7 added | 3.2, 3.4, 13 risk 8 |
| MS-6 nit: `VisitSpreadElement`'s body throws | nit | ANSWERED: no entry line there; `SharedLowers(SpreadElement)` false | 3.0 file 12, 3.2 |
| MS-7 nit: no-loop and release rules | nit | ANSWERED: both rules stated (fallback only in `SharedLowers`; no `Visit(PartnerOf(self))`; no per-thread state; `try`/`finally`) | 3.2, 13 risk 3 |
| P-1 section 9 row d names the wrong snippets | should-fix | FIXED: the y04 seven (3a-06 equals node), s12-eval-scopes for its `es-parameter-against-var` line | 9 row d |
| P-2 the forms check no prediction; `[oracle]` tags read as o3g's | should-fix | FIXED: every `[oracle]` tag retagged as the specification's answer, o3g's not recorded; the forms back no step prediction; in the diag run the forms run with the switch `off` (the bridged bodies, o3g's) and `check`, compared line by line; alternative (an o3g rebuild) not taken | 0 tags, 3.4-3.6, 5.1, 5.2, 7.2, 7.3, 9 |
| P-3 the speculation, numeric-local, deferral and allocation-bound classes left out | should-fix | FIXED: 20 classes, 621 rows, named with counts [scan, re-counted]; added to the diag filter (554 + 621 = 1,175); 9 row c gives their reason; Q-155-136's count updated | 6, 7.3, 9 row c, 12 |
| P-4 untagged "why" cells | should-fix | FIXED: [inference] tags; a line under the table on what is first checkable where; the lens's re-derived figures cited [scan] | 9 |
| P-5 nit: `CompilerTests` 284 | nit | FIXED: 284; 554 | 7.3, 9 row c |
| P-6 nit: 61 match and 9 no longer holding | nit | FIXED: "70 rows, 61 match and 9 match (divergence no longer holds)" | 9 row d |
| P-7 nit: "first takings" overcounts | nit | FIXED: "4 of the redo's 13 step-c takings (10 commits)" in 6 and both Q-155-137 forms; the session draft too | 6, 12, session draft |
| R-1 3f's two items outside the compiler folder unplaced | should-fix | FIXED: a 5.1 row (the owner's, 83a); Q-155-135's text says so; qlen re-run | 5.1, 5.3, 12 |
| R-2 3g's Recorded leftovers unplaced (two stale comments in a file 4 edits) | should-fix | FIXED: the counting-test blindness and the capture remark to 9; the two comments (Resolutions L114, L216) to 120a's cleanup, left unchanged at 4 beside the edited lines; in Q-155-135 (option 2 would fix them) | 3.0 file 15, 5.1, 5.3, 12 |
| R-3 section 1's field-5 summary misstated four rows | should-fix | FIXED: rewritten from the table, re-read row by row (29 rows) | 1 |
| R-4 Q-155-134 left out 164a's declined split and the lettered commits' cycle | should-fix | FIXED: the question says 164a did not take the split for 5 and 6; option 1 states the cycle (this design serves all four, dated addenda only if forced; a candidate and seven gated steps per part) | 12 |
| R-5 reading (u) quoted without its scope | should-fix | FIXED: quoted with "for commits 3c-3g"; its use for 4 rests on 164a and the brief; the post-run reading confirmed through Q-155-134 | 0, 4 |
| R-6 the declared files not named; the unchanged list ambiguous | should-fix | FIXED: the 16 files by exact path and part; VisitMeta's entry line; `InternalUpdateExpression.cs`, `CreateMemberExpression.cs`, `KeyOfName.cs`, `VisitObjectPattern.cs`, `VisitImportCall.cs`, `NumericSpeculation.cs`, `DirectEvalSupport.cs` stated unchanged; per-part declared lists | 3.0 |
| R-7 the package's "what ran" and departure lists stale; log lines missing | should-fix | FIXED: section 0's and the session draft's "what ran" and departures brought up to date; the stage log late-logs the two Writes and L8's stamp (log, this stage) | 0, session draft, stage log |
| R-8 reader slips missing from the late DEPARTUREs | should-fix | FIXED: recorded by lib dep, actions-v13.log L43991 (reader tests-and-moves, with the three transcript finds) | actions-v13.log |
| R-9 nit: NE1 comment sites against R4's "seven" | nit | ANSWERED: eleven 3f lines listed (ModelFacts L401, L916 added, unchanged at 4); R4's seven not reproduced [open]; the ports do not copy them | 5.1 |
| R-10 nit: the 159a quote's source | nit | FIXED: cited as the chosen option's description, `rb29/design-3g.md` L920; its storage tie noted | 4 |
| R-11 nit: (a) design-1-1c as a constraint; (b) file 11 against the snippet; (c) finding 1's grep; (d) the narrow alternative's wording | nit | FIXED: (a) marked as commit 1's basis; (b) the carrier is a `ParseResolutions` member `SharedOrder`, the tuple unchanged; (c) the grep named; (d) one wording, "only adds the pairing", in the session draft | 1, 3.0, session draft |
| F-1 the path guard's declared list not exact | should-fix | FIXED: with R-6; the library-form copies live in files 5 and 8; one carrier for the library order | 3.0 |
| F-2 the option-1 v13 fix must come before the candidate's D1 | should-fix | FIXED: section 10, section 8 and the session draft say before 4a's candidate stage; the fix's exact contents listed | 8, 10, session draft |
| F-3 Q-155-134 lacks the budget evidence and per-option budgets | should-fix | FIXED: the 3a precedent (3 of 6 compiles, 3 of 3 development checks, 1,239 lines) and each option's budgets in the question; per-part budgets are ratified by the answer, so they are not decided here | 12 |
| F-4 nit: commit 5 over a records commit | nit | ANSWERED: 5.3 states it; **DRAFTED** as Q-155-139; no records commit between 4a and 4d | 5.3, 10, 12 |
| F-5 nit: Rule H's exit | nit | FIXED: "5 if commit 5 ports the pass onto library nodes, else 10 (139a)", an input to 5's design | 2, 5.2 R-4-5, 5.3 |
| F-6 nit: no evidence of reach without Q-155-136 | nit | FIXED: R-4-4 states what the records commit says then and what 10 must show | 5.2 R-4-4 |
| F-7 nit: Q-155-137's cost sentence | nit | FIXED: "and keeps the library tree alive for the compile" in both forms; 6 too | 6, 12 |

**Corrections not raised by a lens**: section 0's status and run inventory; the switch renamed `SharedJoin.Mode`
(`BROILER_JS_SHARED_JOIN`, `check` or `off`) for P-2's baseline, and the commit message draft's sentence about it; 5.3's
note that this stage's first cont batch was made (21 entries, cont L10827-L10848). **Unchanged**: every prediction of
section 9 (no move at any step, against 3g or `$REF`), the allow draft (header only; `A3_ALLOW` unset), the B1REF route,
the no-snippet and no-probe decisions, and the budgets. The allow draft would gain a row only under Q-155-138 option 2.
