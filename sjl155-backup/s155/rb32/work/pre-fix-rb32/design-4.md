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
  steps). Scope and budgets: ruling (cv) (records L1193): "Next stage RB-32 = commit 4 paper design (expressions) at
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
  `forms-4-node.tsv` `1be1b294`); `[spec]`; `[inference]`; `[open]`; `[LOST]`; `[S]` a session point with its alternative
  not taken.
- **Status.** The designer's draft, for review by read-only lenses, a fixer and a verifier (section 14 is left for the
  fixer). Nothing was built. **What ran** [RECORDED, `b1/notes/RB-32-actions.log`]: node v22.23.5 once in the design
  stage (`forms-4.js`, cwd `rb32/work/design`, 23:20:29Z); the tests-and-moves reader's node and `python3 -I -B` runs under
  `rb32/work/read-tests-and-moves` (late-logged at the log's line 2); `python3 -I -B` for `qlen.py` (cwd `rb32/work/design`,
  logged). Owner-reserved points are drafted in section 12 from **Q-155-134** (Q-155-134 to Q-155-137; Q-155-106 stays
  reserved); nothing is asked, admitted or decided. **No snippet and no B-1 probe is drafted** (7, 8). The allow draft
  `allow-prev-4.draft.tsv` is header only (10). No model identifier and no e-mail address appears in this package; the
  message draft carries a placeholder for its trailers.
- **The one large fact** [inference, sized in 3.0]: under the literal reading of the table (the expression visitors
  lower the library's nodes) commit 4 is the largest change of the redo: about 30 files inside the compiler folder and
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
  are L7 and L19; FF2, FF4, RS4, PN1 and SL4 matched on their ids or on `HasParameterExpressions`]. NE1 (L27) is at 3 and
  **6**, MR1/MR2 at 3 and **7**, FC1 at 3 and **10**; DE3, FF6, LB1, PN1, EE1, EE2 at 1-2; RS4 (L22) and SL1-SL5 "none";
  the rest 3 only.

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
both commits ... A-3 holds any node map outside bridged nodes' fields"; design-1-1c L603 (step b: "every map is keyed by
offset outside the nodes"); 83a (no fix outside the compiler folder: the bridge `B/`, the Ast library `A/` and the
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
   (VisitCallExpression L827). Identifiers meet the model's answers by offset plus an ordinal name check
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
| **5** statements and for-loop lowering | every statement visitor; **every expression in a `for` head** (init, test, update) and every node the for-loop pass makes or rebuilds (finding 4); the destructuring engine `CreateAssignment` (VisitAssignmentExpression L718-1180) for declaration targets; 3d's collectors and pushes (5.1) | the pass's nodes have no library counterpart, and the head patterns are mutated in place |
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
| 1 | `C/Syntax/SharedJoin.cs` | 4a | the join (3.1): the library side's order, the bridged side's order, the pairing, the partner maps, and the off-by-default pairing check `SharedJoin.Checking` (7.3); `internal sealed class SharedJoin` |
| 2 | `C/Syntax/FastCompiler.SharedLowering.cs` | 4a | `TryLowerShared`, the dispatcher `LowerShared` with its own stack guard, `PartnerOf`, the family boundary test `SharedLowers` (3.2) |
| 3 | `C/Expressions/Shared/FastCompiler.LowerIdentifier.cs` | 4a | identifiers, `this`, `super` as an object, the eval shadow, the arguments route, the alias test, the undefined fold (3.3) |
| 4 | `C/Expressions/Shared/FastCompiler.LowerLiteral.cs` | 4a | null, boolean, numeric (number, BigInt, decimal), string, regular expression, untagged templates, `new.target` (3.3) |
| 5 | `C/Expressions/Shared/FastCompiler.LowerUnary.cs` | 4b | unary (`typeof`, `delete` with CI-11, `void`, `!`, `-`, `+`, `~`), update through a library-form core of `InternalVisitUpdateExpression` (3.4) |
| 6 | `C/Expressions/Shared/FastCompiler.LowerOperators.cs` | 4b | binary, logical, private-in, conditional, sequence, await, yield (3.4) |
| 7 | `C/Expressions/Shared/FastCompiler.LowerAssignment.cs` | 4b | assignment to a name or a member, compound and logical, the eval shadow's assignment, NE1's naming as today (3.4) |
| 8 | `C/Expressions/Shared/FastCompiler.LowerMember.cs` | 4c | member access (dot, computed, private, `super.x`), a library form of `CreateMemberExpression`, the `AccessCode` mirror (3.5) |
| 9 | `C/Expressions/Shared/FastCompiler.LowerCall.cs` | 4c | calls (not the eval branch, not super calls), arguments and spread, `new`, optional chains, tagged templates (3.5) |
| 10 | `C/Expressions/Shared/FastCompiler.LowerLiterals2.cs` | 4d | array and object literals (methods, getters and setters to the bridged `CreateFunction` by partner; computed keys; `__proto__`; spread) (3.6) |

Changed files:

| # | File | Part | Change |
|---|---|---|---|
| 11 | `C/Syntax/FastCompiler.Parse.cs` | 4a | `ParseProgram` returns a fourth element, the library side's ordered node list (3.1), made on the parse thread when `mapResolutions` is true; null otherwise (the validating parse) |
| 12 | `C/FastCompiler.cs` | 4a-4d | a field `sharedJoin`; the constructor pairs the join **before** L267's `PrepareRecording` (3.1); the comments at L91-105 restated (the library's expression nodes stay reachable through the join, finding 5); entry lines in `VisitSuper` L1235, `VisitSpreadElement` L1237 (as a child only), `VisitYieldExpression` L1241 by part |
| 13 | `C/Expressions/FastCompiler.Visit<Kind>.cs`, 16 files | by part | **one entry line** at the head of each protected override of a ported kind: `if (TryLowerShared(node, out var shared)) return shared;` (3.2); the bodies unchanged |
| 14 | `C/Expressions/FastCompiler.VisitIdentifier.cs` | 4a | besides the entry line: `TryGetStaticIdentifierVariable`, `TryGetStorageByKind`, `GlobalAnswerHasStorage` and `TryResolveEvalShadow` gain an `(int offset, StringSpan name)` core; each `AstIdentifier` signature becomes a one-line shim over it (same code, both paths) |
| 15 | `C/Syntax/FastCompiler.Resolutions.cs` | 4a | `NameReferenceOf`, `TryGetReferenceFacts`, `TryGetArgumentsRoute` gain the same `(offset, name)` core with `AstIdentifier` shims |
| 16 | `C/Syntax/FastCompiler.ModelFacts.cs` | 4a | `DirectEvalEntryFor` and `IsScriptAnnexBAliasName` (which has a `StringSpan` form since 3g) gain offset/name cores where absent |

**Unchanged** [S]: the bridge (`B/`), the Ast library (`A/`), the Frontend (74a); `ForLoopPreparation.cs` (139a; 5);
`CreateFunction`, `CreateClass` (6); `VisitMeta`'s `import.meta` and `VisitImportCall` (7; no entry line); the eval branch
of `VisitCallExpression` (8); `NumericSpeculation.cs`, `NumericLocalAnalysis.cs` (9); every statement visitor (5); the
tests (83a); `SharedTreeWalk.cs` (the join's library order is its own walk, 3.1; *alternative*: a callback in
SharedTreeWalk; not taken because its order is source order, not the bridge's build order).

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

1. **Library side** (file 11, on the parse thread, inside `ParseProgram` after the bridge's `Build`, beside
   `MapResolutions`): `SharedJoin.LibraryOrder(result.Tree)` lists, in the **bridge's build order**, every library node
   the bridge turns into a bridged expression, pattern or name node, each with its **bridged class** (a `FastNodeType`
   computed by finding 3's table: `ThisExpression` -> Identifier; `Logical`/`PrivateIn`/`Assignment` -> BinaryExpression
   (a `PrivateIn`'s name -> Identifier first); `Update` -> UnaryExpression; `Chain` -> OptionalChain; `MetaProperty` ->
   Meta, then its two names -> Identifier; a `ParenthesizedExpression` lists nothing of its own unless its inner node is a
   sequence (then the sequence is listed with the parentheses' span); template pieces -> Literal; `IdentifierName`,
   `PrivateIdentifier`, `BindingIdentifier` -> Identifier). It walks statements, functions, classes and modules only to
   reach them, in the bridge's child order (BridgeTreeBuilder.cs, .Functions.cs, .Modules.cs, .Expressions.cs: one table
   in the file names each node type's child order, and the static constructor checks it covers every `SyntaxKind`, as
   SharedTreeWalk L49-58 does).
2. **Bridged side** (file 12, in the constructor, **before** `ForLoopPreparation.PrepareRecording`): a read-only
   pre-order walk of the `AstProgram` (an `AstReduce` subclass whose every override returns its input, the form of
   `ScopeNodeCollector`, ForLoopPreparation.cs L1257-1287) lists every bridged expression, pattern and name node with its
   `FastNodeType`, children in the same order as the table of step 1.
3. **Pairing**: the two lists are zipped. Each pair must have equal classes, and every leaf pair is anchored: an
   identifier's token offset and name equal the library node's span offset and name; a literal's token offset equals the
   span offset. **On the first difference of length, class or anchor, the join is dropped for the whole compile**
   (`sharedJoin = null`): every expression then takes today's bridged path. The join never throws, except under the
   off-by-default pairing check (7.3), which no gated step turns on.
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
  callee is `super`; `ImportCall`; a `MetaProperty` other than `new.target`; function, arrow and class expressions).
  Because it is pure, a library parent that meets such a child calls `Visit(PartnerOf(child))`, the override's entry
  line answers false for it, and the bridged body runs: **no loop**.
- **`LowerShared(node, parenthesized)`**: a switch over the library node's type, each case a port (3.3-3.6). A
  `ParenthesizedExpression` child is lowered as its inner node with `parenthesized: true` (the bridge's
  `WasParenthesized`); a parenthesised sequence as a sequence.
- **Its stack guard** [S + risk 4]: `LowerShared` begins as `AstMapVisitor.Visit` does (A/AstMapVisitor.cs L33-50) over a
  `[ThreadStatic] static StackSegment sharedSegment` (public struct, `StackSegment.cs` L51): anchored at the outermost
  library entry on each thread, released there, `Continue` on a fresh stack when `ShouldSegment`. Thread-static because a
  bridged segment may continue on another thread between two library entries, and a segment's anchor must never span
  two stacks. *Alternative not taken*: one shared guard for both paths (the bridged one is private in `A/`, 83a).
- **`PartnerOf(node)`** reads `bridgedOf`; it is used only for (i) the boundary children above, (ii) the frontier
  (function, arrow, class expressions; object-literal methods, getters and setters; a `CoverPattern` target), (iii) the
  AST-keyed facts that stay with 9 (`NumericSpeculation`'s trees by `AstExpression` identity) and (iv) the debug name
  `AccessCode` needs nowhere (3.5 mirrors it on spans). Each use is a **residual bridged read** listed in R-4-2.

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
`TemplateElement.Cooked` as the bridge's token does (B/ L390-391). An untagged template's invalid escape is an early error
(the library refuses it), so `PartiallyCooked` is unreachable on this path [inference; risk 7].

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
  of a const throws `TypeError` at run time [oracle F08 `TypeError`].
- **Binary** (`VisitBinaryExpression` L14-502): the operator from `Lib.BinaryOperator` by the bridge's table (B/ `Binary`);
  `TryCreateSpeculativeNumericTree` (L39) is asked with the **bridged partner** (its trees are keyed by `AstExpression`
  identity, 9's family; R-4-2).
- **Logical** (`TokenTypes.BooleanAnd`/`BooleanOr`/`Coalesce`, B/ L119-125), **private-in** (`#p in o`, B/ L129-134),
  **conditional** (L11-96), **sequence** (L9-21), **await** (L8-13), **yield** (FastCompiler.cs L1241-1245:
  `BExpression.Yield(target, delegate)`; the 32 e-class `yield*` failures are kept, 9).
- **Assignment** (`VisitAssignmentExpression` L1-717, the target a name or a member; FastParseException at L115 and L369
  kept in place): plain, compound and logical; the with and dynamic branches; the eval shadow's assignment
  (`ShadowAssign`, L405-467) **including its parenthesised logical target that adds no clear** (kept, 5.1); NE1's naming
  as today (`NamedEvaluationNameOf`, `IsNamedEvaluation`; the parenthesised target test at L192 reads the library
  parenthesis, F02); **the right side of a logical assignment to a name compiled twice** (NamedRight L594-619) kept, so
  the off-by-default deferral count is unchanged (5.1). A `CoverPattern` target: `CreateAssignment(PartnerOf(target),
  value)` (bridged, section 2).

### 3.5 Part 4c: members, calls, `new`, optional chains, tagged templates (files 8, 9) [code + S]

- **Member** (`VisitMemberExpression` L12-211, `CreateMemberExpression` L197-273): dot, computed, private and `super.x`;
  the computed-key speculation storage (L153, 9's) asked with the partner. **`AccessCode` mirrored on spans**
  (`A/AstExpressionExtensions.cs` L161-200): a computed access declines; a spine through a parenthesised base declines
  (`(a || b).c`); otherwise the text from the spine's leftmost start (through `new` and tagged templates as `LeftmostToken`
  walks) to the member's end. The nullish-access message texts depend on it (step c, 9) [risk 6].
- **Call** (`VisitCallExpression` L21-994 less the eval branch L92-330 and super calls L544): the callee's `this`
  (member, parenthesised member `(o.f)()` keeps it, comma loses it [oracle F15 `true|false`]), the with-callee `this`
  (L600-603; [oracle F10 `true`]), arguments and spread (`VisitArguments` L51), optional calls. **`(eval)(src)`** is still
  a direct-eval candidate (the parenthesised callee is the identifier, [oracle F03 `number`]) and goes to the bridged
  eval branch; **`eval?.(src)`** is not (the optional flag; [oracle F04 `outer`]) and is lowered as an ordinary call, as
  today.
- **New** (`VisitNewExpression` L9-16), **optional chains** (`ChainExpression`; the bridge's `inOptional` and
  `IsOptional` recomputed from the library chain as `Link` does, B/ L316-360; [oracle F17 `TypeError`]), **tagged
  templates** (`VisitTaggedTemplateExpression` L46-307; the strings object's identity per site; cooked from `Cooked`, raw
  from `Raw`, an invalid piece's cooked `undefined` from `Cooked == null` [oracle F06 `true|\unicode`]).

### 3.6 Part 4d: array and object literals (file 10) [code + S]

`VisitArrayExpression` L27-155 (holes, spread) and `VisitObjectLiteral` L125-562 (FastParseException at L159, L195, L348
kept in place): data properties, shorthand, computed keys, `__proto__`, spread; **methods, getters and setters** go to
`CreateFunction` with the bridged partner of their function node (6's frontier) and their keys' names as today [oracle F18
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
| 132a (u) | field 5 governs | SC1's and RS1's "4-9" shares only (1, 2) |
| 87a | a reviewed paper design with predictions first | this text; section 14 for the fixer |
| 90a, 136a, 147a, (civ) | `STEPC_OWNER_IDS` `3c 3e` | no step-c leniency at 4; **Q-155-137** pre-drafted (6) |
| 98a | an allow file against 3g | header only, `A3_ALLOW` unset (10) |
| 89a, 94a | new step inputs are the owner's | none drafted as an input; the forms and a filtered test run are **Q-155-136** |
| 105a, 161a | the B1REF route | `b1ref-list-for 4` = 140a's list `d4a690f4`; `b1ref-order` the lib's (8, 9) |
| 118a, 156a | the goal | 4 reads no goal (5.4) |
| 159a | R-3e-9 with 4-9, "that commit's design decides" | placed at 6 (5.1), in **Q-155-135** |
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
| **R-3e-9 and the arrow `var arguments` family** (R4 L1755-1762, L1897-1898; 159a) | **to 6**, its design decides (159a) | the site VisitBlock L108-137 tests `scope.RootScope.Function` (an arrow's is its enclosing function); a fix reads `FunctionFactsOf(arrow).IsArrow`/`DeclaresVarArguments` (ModelFacts L301, L309) at function-body instantiation: the functions family. A fix is a toward move (o3g 1, spec TypeError), a listed move under 131a, asked at 6. Commit 4's identifier and assignment ports re-host `TryGetArgumentsRoute` (VisitIdentifier L323, VisitAssignmentExpression L206, L762) and keep the family's answers [oracle F11 `2`; snippet 3a-39 equal to node at 3g, reader 3]. *Alternative*: 5 (VisitBlock is a statement visitor) |
| **3f's open items in the assignment visitor** (R4 L1818-1826, L1901-1903: "placed by the re-plan"; 164a placed none) | **ported unchanged at 4; their fixes placed**: the right side compiled twice (NamedRight L594-619) **to 9** (only the deferral count sees it); the eval shadow's parenthesised logical target without a clear (L442-467, reach 0, SHADOW_ASG 0) **to 8** (a listed move if fixed); the 107-character comment (L248) and the NE1 comments without an answer number (VisitAssignmentExpression L243, L292, L424, L455, L585; VisitObjectLiteral L235, L284, L383, L433) **to 120a's comment-only cleanup** (their bridged files are deleted at 10 in any case; the ports' own comments carry answer numbers) | **Q-155-135** (placing them is a reading of R4's "placed by the re-plan"). *Alternative*: fix the double compile and the comments at 4 (no answer moves; Q-155-135 option 2) |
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
| **R-4-4** [S + open] | a dropped join is silent with the check off: answers stay today's, but the move is hollow for that compile | measured only by **Q-155-136** option 1's run with `SharedJoin.Checking` on (7.3); at 10 the fallback is deleted, so a drop must be shown impossible there |
| **R-4-5** [S] | Rule H: every expression in a `for` head stays bridged | 5 |
| **R-4-6** [code + S] | two stack guards (the bridged base's, the library dispatcher's thread-static one) | until 10; risk 4 |
| **R-4-7** [code + S] | `AccessCode` mirrored on spans, its declines kept | until the nullish messages are re-derived (10 or later) |
| **R-4-8** [open] | the untraced `eval("var undefined = 5; undefined")` in a function [oracle F12 `5`; spec 5]: VisitIdentifier L288-298 keeps the base fold for an Inherited or missing answer; o3g's answer is not run (diag 0); commit 4 ports the fold unchanged, so it moves nothing either way | recorded; 8's design traces it |

### 5.3 What commit 5, 6-11 and the next records commit inherit [RECORDED + S]

- **The next records commit** (after commit 4, or after 4d under Q-155-134 option 1): RB-31 SI-1's README corrections in
  place ((ciii), (cv): "a second docs commit over R4 before 4 would make 4 refuse"); R-4-1..R-4-8 with their reach; the
  answers to Q-155-134..Q-155-136 (and Q-155-137 if asked); the placements of 5.1. Whether commit 5 may stand over that
  records commit is settled at commit 5's planning (160a is commit 4's alone; (cv)).
- **Commit 5** inherits R-4-5 (Rule H), `CreateAssignment`'s declaration callers, 3d's collectors and pushes, the copy-out
  test, the "No label found" fallbacks, 3d-06; **6** the frontier (R-4-2), R-3e-9, the class-kind parameters, 149a's
  items, super calls; **7** `import()`/`import.meta`; **8** the eval branch, Execute's lists, 3e-09, the shadow's missing
  clear, R-4-8; **9** speculation, the instruments' cell lookup, the double compile's count; **10** R-4-1, R-4-3, R-4-4's
  proof, R-4-6, the join, the bundle of 5.1; **11** tests and records.
- **A keep bundle before any ref-writing stage** ((cv)): the four start-line commits on no ref (`6c3c48ac`, `b0717087`,
  `c51323ad`, `f1460ed0`) stay reachable; no gc, no prune in `/home/user/broiler.js`.
- **The first cont batch of this stage** (fix 14 next_facts; (cv)): the fix-14 verifier's read-only-role write
  `v13/work/fix14-verify-q1.txt` (`e2e0a44c`) and its slips, `v13-fix14-actions.log` (`5caa883a`), the `v13-fix14-backup/`
  files, a dated copy of `b1/notes/plan.md` `321b3c0d`, `fix14-wf-output.md` (out of backups): the stage's fixer/closer's
  (this designer writes no cont list).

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
has none). Linear; constant per function a few dictionary operations. **No leniency**: `STEPC_OWNER_IDS` is `3c 3e`
(fix 14 next_facts; ruling (civ)), so a timing-only fail-then-pass at 4 stops after the 35c rerun (90a), as does a
both-failed taking.

**The other step-c risks** [code + RECORDED]: `DeeplyNestedSourceTests` (6 rows; the 1 MiB chain 2.717 s at 3g) runs
the library dispatcher's guard (risk 4); the wall-clock-bounded tests have wide margins at 3g
(`Issue966InertEvalTimingTests` 3.653 s of 60, `Issue966PropertyEscapeShapeTests` 2.154 s of 30,
`M6_PerformanceBaseline_EvalOverhead` 0.676 s of 5; reader 3 from `b1/c3g-g/c/trx`). **History** [RECORDED, the 13
`timing.txt` files of the redo; re-read for c3a-r, c3c-g, c3e-g, c3f-g, c3g-g and `ref/c`]: 4 of 13 first takings over 10
commits failed (8.1x, 8.3x, 9.4x, 9.2x) and passed the 35c rerun; 3f passed first (17.673 s), 3g passed first (14.779 s);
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
`forms-4-candidates-node.tsv` `887da782`) are evidence too. These are the programs' answers by the specification;
**commit 4 must give o3g's answer at each** (field 7), whatever o3g's is; o3g is not run (diag 0), and whether o3g equals
node is not commit 4's question (F12 is R-4-8's [open]).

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
  filtered to the expression-sensitive classes (`DeeplyNestedSourceTests` 6, `NullishAccessMessageTests` 20,
  `UndefinedPropertyReadMessageTests` 25, `IndexedNullishReadTests` 20, `ArithmeticOperandCensusTests` 14,
  `UpdateTargetCensusTests` 11, `UnaryOperandAfterBinaryOperatorTests` 25, `ExponentiationPrecedenceTests` 37,
  `TaggedTemplateMemberTagTests` 24, `ChainBoundaryCallTests` 16, `ComputedKeyCallReceiverTests` 13,
  `CoverParenthesizedExpressionTests` 59, `CompilerTests` 283; reader 3's counts from `b1/c3g-g/c/rows.tsv`) with a trx
  logger, read key by key against `b1/c3g-g/c/rows.tsv` (`94df923a`); any missing, extra or non-Passed row is a design
  revision before any gated step. **And one pairing check**: file 1 carries an off-by-default switch,
  `SharedJoin.Checking` (static, read once from the environment variable `BROILER_JS_SHARED_JOIN_CHECK`, the form of
  `DeferrableFunctions.Counting`, `C/DeferrableFunctions.cs` L86, L96), under which a dropped pairing throws
  `InvalidOperationException` naming the first differing pair in place of falling back; off (every gated step: no step's
  `env.txt` and no v13 script sets a `BROILER_*` name, design-3g finding 1), it changes nothing. The diag run sets it for
  the filtered test run and for one run of the D1 programs and the 25 forms; any exception is a dropped pairing and a
  design revision. *Alternative not taken* [S]: no switch, no check (R-4-4 then stays unmeasured until 10).
- **D2, D3** only after a revision; not clean after the third is DEVSTOP_Q, numbered from NEXT_Q then.

## 8. B-1 probes

**None proposed** [S]. **The 86 probes are predicted at their 3g readings** (86 MATCH). **The B1REF route for 4**
[RECORDED, fix 14 next_facts]: the lib sets `B1REF_COMMIT_ORDER` to `1 1a 1b 1c 2 3a 3b 3c 3d 3e 3f 3g 4 5 6 7 8 9 10 11`
(161a); `b1ref_ext_governs(4)` = 0, so `b1ref-list-for 4` prints 140a's list (`v13/docs/b1probe-ref-2026-12-16-140a.tsv`
`d4a690f4`; L10 `ff2-arrow-destructured 3e * manifest`, L12 `blockargs-arrow-non-simple-after 3a * manifest`), both read
against the manifest at 4 as at 3g; `b1ref-ext-check 4` (pin `d4a690f4`, base `34e40da4`, `B1REF_EXT_FROM` 3e) is OK by
the first launch after the base, 2026-12-16T15:46:57Z. **Under Q-155-134 option 1** the ids 4a-4d are outside that order
(rc 2), so a v13 fix must extend it first (the question says so).

## 9. Predictions per step

Against 3g (A3_PREV `b1/c3g-g`, label map `ec12c563`, identity) and against `$REF`; PREV_RULE admitted-and-predicted.
**No move against 3g is predicted at any step; any move against 3g stops** (98a: no allow row; 131a). Under Q-155-134
option 1 the same table holds for each of 4a-4d against the commit before it (4a against 3g). The e populations' terser
rows follow the original rows' reach (design-3e L735's premise, carried) [inference].

| Step | Against 3g | Against `$REF` (SUMMARY) | Why |
|---|---|---|---|
| **a** (P, K) | equal row for row (`f3242ad8`) | `stop=0 note=1374 rows=213926` | P: no parser change. K compiles every accepted input (96,702 script variants, 520 module, 8 raw, 9 json at 3g; reader 3): the join never throws (3.1 step 3), the dispatcher has a case or a bridged partner for every node (3.2). The 277 P-accepts/K-not rows at 3g are all module variants: 269 module-goal refusals (7's family) and **8 K crashes** (`import.meta` "ReferenceError: import.meta is not available", `VisitMeta` L66: T036092, T037823-T037825, T037827, T037834, T037835, T053035) [scan: reader 3's `a_pk.py` `6e36198e`]; `import.meta` stays bridged, so they stay crashed |
| **b** | equal row for row (`11ca1730`); `parser-sha256` and the for-loop pass hash unchanged | `stop=0 note=700 rows=107196` | the bridge and the pass are untouched and the join is outside every node (predeclared 3.4); the dump reads the bridged tree through the parser facade and the pass by reflection, not the constructor [RECORDED, parse-corpus README L50-69 via reader 3]. 233 test rows in 20 classes (SC1's 19 and `DirectEvalStrictnessAndHeritageTests`; RS1's three among them, 11 + 24 + 23 = 58 rows; the Portable row `BytecodeClosureIsEmitFreeTests`), all Passed [scan: reader 3 over `b1/c3g-g/b/rows.tsv`] |
| **c** | equal to 3g's c row for row (`94df923a`, 7552) | `stop=0 note=0 rows=7552` if the timing test passes its first taking | the expression-sensitive classes (7.3's list, about 270 rows plus `CompilerTests` 283) Passed: the nullish messages through the `AccessCode` mirror (risk 6), the censuses through the same lowering shapes, the deep chains through the guard (risk 4); timing: 6 (fail-then-pass about 1 in 3, stops) |
| **d** | **0 moves** (`8537cb72`) | `stop=0 note=197 rows=111716` | INFO **97** (86 MATCH; 11 reference moves; none against 3g). The 23 snippets that differ from node at 3g (reader 3: `cmp_snippets.py`, `snippets-node-v22.23.5.tsv` `28d5642c`; the y04 eight, 3a-11, 3a-13, 3a-15, 3a-18, 3a-25..27, 3a-33, 3a-42..44, 3a-48, 3a-49, 3a-51, c3b3-09, es-parameter-against-var) keep their 3g outputs exactly; the 59 equal to node stay equal. The bundle's 171 probes at the specification's answer (reader 3: `probe_vs_spec.py`, same=171); the vectors' syntax/expressions 59 and semantics/expressions 11 `match` |
| **e-eval-neg** | equal row for row (`5321421e`) | `stop=0 note=0 rows=694` (660 passed, 34 skipped) | the eval branch stays bridged; the rest ported equal; direct-eval call shapes in 287 of 347 files (reader 3's approximate tar scan, `scan_e_expr.py` `90d43adc`) |
| **e-annexb-neg** | equal row for row (`b4c9c12e`) | `stop=0 note=0 rows=2102` (4 failed as at 3g: block-decl-func-skip-arguments, script-decl-lex-collision under K1) | Annex B paths are statement paths (5); the expression ports equal |
| **e-class-neg** | equal row for row (`da520194`) | `stop=0 note=0 rows=5924` (33 failed as at 3g) | 32 of the 33 are `yield*` over a sync iterator in async-generator private methods (16 files x 2), lowered by `BExpression.Yield(target, delegate)`, ported unchanged: **a fix there would be a stop**, not a gain; the 33rd, `class-name-static-initializer-default-export|original`, R-3f-2, with 6 |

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
admit row, no snippet, no probe). **Under option 1**: a fix in fix 14's form (the lib-held order and hop list gain
4a-4d / 4a; self-test cases; a new list and MANIFEST). **Contingent**: Q-155-137 (a stepc_owner row; drafted, never
decided).

## 11. The commit message (draft)

```text
SJL-15: lower expressions from the shared syntax tree (SJL-15.5 commit 4)

The compiler's expression lowering now reads the shared library's expression nodes (rows
SC1 and RS1, the expressions family of the lowering on the shared tree):

- Each node the parser bridge builds from a shared-tree node is paired with it once per
  compile, in the bridge's order and before the for-loop pass, in maps the compiler holds
  outside the bridged nodes. A compile whose two orders differ anywhere keeps the bridged
  lowering throughout; an off-by-default check makes such a compile throw instead, for
  diagnosis.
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
characters, option labels at most five words, recommended first (`work/design/qlen.txt` records the counts). **Not
drafted as questions** [S]: the join's form (3.1), the dispatcher and fallback (3.2), the library tree kept reachable
(R-4-3; a code comment's statement, not a rule), the public surface unchanged (3.0), no snippet and no probe, the
allow-file filing form (10). NEXT_Q after these: **Q-155-138**.

### Q-155-134: commit 4's form (164a; 131a)

**Header:** `4 form`. **Blocks:** commit 4's candidate (and, under option 1, a v13 fix first). **Ask when:** now.

> Q-155-134 (SJL-15.5, commit 4). Your 164a made commit 4 the expressions family on the shared tree, one commit. The
> design reads SC1's field 5 literally: the expression visitors lower the library's nodes, paired with the bridged tree
> outside its nodes, while statements, functions, classes and the for-loop pass stay bridged; the bridged visitors stay
> as the fallback (loop heads, eval, super calls, import). No move is predicted at any step. Size: about 30 files and
> 5,500-7,000 new lines, five times 3a, the largest of the redo, with every gated input in reach. Commit 3 was made as
> seven lettered commits. A split needs a v13 fix (ids 4a-4d in the order, the R4 hop to 4a). How should 4 be made?

1. **"Split into 4a-4d (Recommended)"**: 4a pairing, names, literals, templates; 4b operators and assignment; 4c members, calls, new, chains, tagged templates; 4d array and object literals. Each gated against the one before; one records commit after 4d; a v13 fix first.
2. **"One commit, as 164a"**: The same design and parts in one candidate and one gated cycle; no v13 change.
3. **"Pairing only at 4"**: Read SC1 narrowly: 4 keeps the bridged visitors and only adds the pairing; the tree move goes later. A revised design and stage map.

### Q-155-135: where the open items go (R4; 159a)

**Header:** `4 placements`. **Blocks:** the next records commit's wording (not the candidate; option 2 adds to 4's
candidate). **Ask when:** now (with Q-155-134).

> Q-155-135 (SJL-15.5, commit 4). R4 sent four items to "commits 4-9" and left others in the expression files to the
> re-plan, which placed none. Commit 4 takes none and keeps each answer. Proposed homes: 3d's collectors, the loop
> pass's lists and the block, catch and for scope pushes to 5, the class and FunctionName pushes to 6; the copy-out's
> blocking test to 5; the instruments' by-name cell lookup to 9; R-3e-9 and the arrow var-arguments family to 6 (159a:
> its design decides); in the assignment visitor, the right side compiled twice to 9, the parenthesised logical
> target's missing clear to 8, the wide comment and the NE1 comments without answer numbers to 120a's cleanup; the
> class-kind parameters to 6; 3d-06 to 5, 3e-09 to 8. Place them so?

1. **"Place as drafted (Recommended)"**: The next records commit names each home; each commit's design decides its fix; a fix that moves an answer is asked then.
2. **"Fix the nits at 4"**: Commit 4 also ends the double compile and fixes the comments (no answer moves; the deferral count changes); the rest as option 1.
3. **"Hold for the owner"**: The records commit lists them unplaced; you place them there.

### Q-155-136: a test run and the pairing check before the gated steps (diag budget 0)

**Header:** `4 diag`. **Blocks:** commit 4's first gated step (option 1). **Ask when:** before the candidate.

> Q-155-136 (SJL-15.5, commit 4). The diag budget is 0. The development check runs snippets and probes only; commit 4's
> decisive tests first run at step c (deep nesting on a 1 MiB thread, nullish-access message texts, the operand
> censuses, optional chains, tagged templates), and K compiles 96,702 scripts at step a. A slip in a port or in the new
> stack guard would first show there. A compile whose pairing fails keeps the old lowering silently, so no step can show
> a hollow move; an off-by-default check makes it throw instead. Your 158a gave 3g one filtered test run. Grant, on the
> candidate's build before step a, one filtered run of about 550 step-c rows read key by key against 3g's, with the
> check on, and one run of the snippets, probes and 25 design forms with the check on?

1. **"Grant run and check (Recommended)"**: One diag run (budget one; under a split, one per lettered commit): the filtered dotnet test (design 7.3) and the forms, the pairing check on; any difference or any dropped pairing is a design revision before any gated step.
2. **"Test run only"**: The filtered test run with the check off.
3. **"Add forms as inputs"**: The 25 forms join the snippet set as a new step input: a v13 change and a new manifest first.
4. **"No extra run"**: Steps a and c are the first run; a miss stops there.

### Q-155-137 (contingent; pre-drafted under (lxxiii)(5)): a timing-only step-c stop at 4

**On-stop form** (recommended; `<...>` from `check-step.txt` and `timing.txt`; under Q-155-134 option 1, `4` reads the
lettered id). **Header:** `4 step c`. **Blocks:** 4's step d. **Ask when:** on stop.

> Q-155-137 (SJL-15.5, commit 4, step c). The timing test (2,000 vs 500 top-level functions, bound 8.0x) failed at
> commit 4's step c, <ratio>x (<wide> ms vs <base> ms); its same-binary 35c rerun passed in <duration>. Your answers 136a
> and 147a were for 3c and 3e only, and STEPC_OWNER_IDS stays 3c 3e (ruling (civ)), so the stage stopped (90a). Commit 4
> adds per function a few map operations (the pairing) and one map read per expression; the test holds one numeric
> literal per function. History: 4 of the redo's 13 first takings (10 commits) failed (8.1x to 9.4x) and passed their
> rerun; 3f and 3g passed first. Every other step-c test passed as at 3g. How should this taking be read?

1. **"Host timing, continue (Recommended)"**: For 4 only: both takings reported, c maps to c-35c. Before d, a v13 fix adds a 4 row to the per-commit owner table (dated text, prior list) and carries 4's a-c. Both failing still stops.
2. **"Measure first"**: A locked measurement (72a's form) before reading the taking.
3. **"Hold commit 4"**: No further step; you decide after a measurement plan.

The both-failed form asks the same facts with "Measure first (Recommended)", "Retake step c once", "Hold commit 4".

**Up-front form** (not recommended for one commit; **recommended to ask with Q-155-134 if its option 1 is taken**, since
four takings make a stop likely, about 4 in 5). **Blocks:** 4a's first gated step.

> Q-155-137 (SJL-15.5, commit 4, before its gated steps). 147a gave 3e an owner route for a timing-only step-c
> fail-then-pass; 4 keeps 90a's end. 4 of the redo's 13 first takings (10 commits) failed just above the 8.0x bound and
> passed their rerun; 3f and 3g passed first. Commit 4 adds only linear work. Made as 4a-4d, four takings make a stop
> likely. Should the v13 fix that admits 4a-4d also add them to the per-commit owner table now?

1. **"Add 4a-4d now (Recommended)"**: The same fix adds their rows with a dated text; no carry; both failing still stops.
2. **"Ask on each stop"**: Keep 90a's end; ask only if it happens.

## 13. Risks the review should test

1. **The pairing's order** (3.1): the library side's table and the bridged walk give the same order for every node type
   the bridge builds (statements, functions, classes, modules, templates, chains, meta, private-in, patterns, object
   keys, `new`); the anchors catch a shift; a drop keeps today's answers. Check the table against `B/BridgeTreeBuilder*.cs`
   type by type, and that `AstReduce`'s base visits neither rebuild nor mutate when no override changes a node (the
   `ScopeNodeCollector` precedent is used on the live tree, ForLoopPreparation.cs L1238-1253).
2. **Rule H is complete** (3.1 step 4): every node the for-loop pass makes, rebuilds or mutates (L742-1103; the in-place
   `pat[i]` of L780-796) lies under a head Rule H skips; F05 (`0`) is such a form; `ForLoopTemporaryEvalTests` and
   `Issue650ForLoopScopeTests` exercise the temporaries.
3. **`SharedLowers` is pure** (3.2): no bridged body calls back into the library path for the same node; the boundary
   tests (eval callee, super callee, import, function/class expressions) are decided on the library node alone and agree
   with what the bridged bodies treat as those cases (`coalesce` for `eval?.()`, `WasParenthesized` for `(eval)()`).
4. **The stack guard** (3.2): the thread-static segment never compares addresses across threads; a 9,000-operator chain on
   a 1 MiB thread and the 200-level parenthesised conditional (one more library level per parenthesis than the bridged
   tree) complete; `DeeplyNestedSourceTests` 6 rows.
5. **Facts keys** (3.3): every offset-keyed read (name references, reference facts, arguments routes, direct-eval
   entries, the alias set) uses the library node's span offset where the bridged token's offset was used; the bridge sets
   one from the other (B/ L19-20) for identifiers; check `this`, `super`, private names and member `IdentifierName`s.
6. **`AccessCode`'s mirror** (3.5): equal text or equal decline for every member access, including `new Foo().bar`, a
   tagged-template base, comments and whitespace inside the span, and an EOF end token; the nullish-access message
   classes (65 rows at c) read it.
7. **Templates** (3.3, 3.5): an untagged template never reaches `PartiallyCooked`; a tagged template's cooked/raw/undefined
   and the strings object's per-site identity equal; check whether any reader of a template piece's token text exists
   besides cooked/raw.
8. **Per-compile cost and step c** (3.8, 6): the pairing is linear; no per-node scan; the dictionary reads are O(1);
   memory of the kept nodes on the 2,000-function program.
9. **The frontier** (R-4-2): `CreateFunction`, `CreateClass` and `CreateAssignment` called with the partner of the
   library node give today's code (named evaluation names come from the same facts maps).
10. **The size** (Q-155-134): whether a reviewable candidate of option 2's size is feasible within compile <=6, dev <=3.
11. **Comments and labels** (3.0): no residual label or file:line in an added line; every new comment names its answer.

## 14. Changes at review

Left for the fixer.
