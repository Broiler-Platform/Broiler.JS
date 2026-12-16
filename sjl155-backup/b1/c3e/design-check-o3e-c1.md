# Design check of o3e's source (commit 3e, stage RB-21), correction-1

Correction-1 (2026-12-16, RB-21, the source writer after the pre-build review): this file is
`design-check-o3e.md` (`b6c86a82`, kept as written) with the three review findings applied: F1 (should-fix) keeps
`ArgumentsChain`'s program-root guard at a root given host argument names (RS L651-L655), the session's reading of
decisions 20 and 21 together; F2 (nit) records the R-3e-9 shape's unmapped object (section 9); F3 (nit) adds one
sentence on the architecture test to the message (`message-3e-c1.txt`). In the source writer's Resolutions
numbering, the lines after L619 move by +1 (the chain's doc) and those from L652 on by +8 in all (L650-L651, the
comment, became L651-L659); every other file and line is as before.

Written 2026-12-16 at RB-21 by the source writer, before any build, mk-tree or run. It maps each requirement of
`s155/rb20/design-3e.md` (`dbd571f5`, frozen; accepted under ruling (lxxxiii) with the cite correction L491-493 ->
L492-494; session decisions of `SESSION-RESPONSE-rb20-draft.md` `d8e7df6c` 1, 3-10, 12-24 taken, 2 and 11 settled by
141a and 142a) as the owner's answers 140a-143a fix it, to the line of `b1/c3e/src` that carries it, and each item the
design does not take to the evidence that it is kept out. Line numbers are src's unless marked "o3d" (the copies under
`b1/c3e/read/o3d`, each equal to blob of `34e40da4`).

| Input | sha256 (8) |
|---|---|
| `b1/c3e/paths.txt` (the 14 declared paths, LC_ALL=C sorted) | 2e269cd7 |
| `b1/c3e/src-sums-o3e-c1.txt` (the 14 src files, correction-1) | 2bf4345e |
| `b1/c3e/src-vs-o3d-c1.diff` (diff -u per file, 1197 lines, +344/-288) | 73b942f9 |
| `b1/c3e/work/make_src_o3e.py` (the 70 edits, each asserted once) | dc548e57 |
| `b1/c3e/work/make_src_o3e_c1.py` (correction-1: 2 edits in RS, each asserted once) | 79ee51e0 |
| `b1/c3e/line-ends-o3e.txt` (CRLF and BOM kept per file, RESULT OK) | 8d90e9e0 |

Abbreviations: MF `Syntax/FastCompiler.ModelFacts.cs`, RS `Syntax/FastCompiler.Resolutions.cs`, CF
`Declarations/FastCompiler.CreateFunction.cs`, VI `Expressions/FastCompiler.VisitIdentifier.cs`, FC `FastCompiler.cs`,
VB `Statements/FastCompiler.VisitBlock.cs`, VP `Statements/FastCompiler.VisitProgram.cs`, VF
`Statements/FastCompiler.VisitIfStatement.cs`, VC `Expressions/FastCompiler.VisitCallExpression.cs`, VA
`Expressions/FastCompiler.VisitAssignmentExpression.cs`, VU `Expressions/FastCompiler.VisitUnaryExpression.cs`, VO
`Expressions/FastCompiler.VisitObjectLiteral.cs`, FS `Scope/FastFunctionScope.cs` (all under
`Broiler.JS/Broiler.JavaScript.Compiler/`), AT `scripts/performance/tests/test_phase3_architecture.py`.

## 1. The declared list (design 3.0 under 143a)

Exactly the 14 files: the 13 compiler files of design 3.0's table and AT under `--allow-prefix
scripts/performance/tests/` (143a). Every one changes (the script's per-file edit count is at least 1 for each);
`deleted.txt` is empty (3e deletes no file). No 15th path is needed: every edit the design names lands in these files
(sections 2-6 below). Unchanged, as design 3.0 "Unchanged" says: `ForLoopPreparation.cs` (139a; its copy of the
bridge list into the prepared tree stays), `DirectEvalSupport.cs` (no `Execute` change), `TieringRecompileContract.cs`
(its parameter keeps its type; the caller passes the fact), `FreeNameScan.cs` (its L210 Kind read, 3g),
`CreateClass.cs`, the bridge, the AST (`AstBlock.AnnexBFunctionNames` stays), the Frontend, the engine, every test but
AT, every project: none of them is in `paths.txt`, so the candidate holds o3d's blob for each.

## 2. FF3: the arguments binding from the model (design 3.1, answer 141a)

| Requirement | Where in src |
|---|---|
| `FunctionParameterFacts` gains `HasArgumentsBinding` (`Arguments != null`), `ArgumentsNeeded`, `ArgumentsMapped` (design 3.0 row 1) | MF L243-L246 (the primary constructor; the five new parameters at L246), L283-L289 (the three properties) |
| `DeclaresVarArguments` (the Function scope's `var arguments`, Kind Var, not lexical, read as `SeparateVariableNamesOf` reads that scope) | MF L291-L293 (property); MF L448-L464 (`DeclaresVarArgumentsOf`, over `functionScopes` from 3d's one pass) |
| `ArgumentsVarInCells` = `HasArgumentsBinding && !IsStrict && HasSimpleParameterList && DeclaresVarArguments` (3.1 item 4) | MF L295-L298 |
| `MapFunctionFacts` copies them from the `environment` and `facts` it holds | MF L394-L400 |
| Item 1: a program root without host argument names has no binding; the reference leaves the branch for the ordinary resolution (after 3a's route and the module test) | VI L389-L396 (after the module test VI L382-L387, 3a's route VI L323-L327, the block-scoped test and the eval test before it); the ordinary resolution is `VisitIdentifierByResolution` VI L448-L474 (o3d L551-L571, moved whole), also called at the end of `VisitIdentifier` VI L445 |
| Item 1: a root with host argument names keeps L548's object (decision 20) | VI L395 (`hostArgumentNames == null` in the exit's test), so such a root reaches VI L398-L442 as at o3d; and the chain never takes that object (RS L651-L655, correction-1 F1) |
| Item 1 / decision 21: `ArgumentsChain`'s program-root guard deleted with the root's object | RS L643-L665: o3d L605-L608 replaced by RS L651-L655, the guard kept only where the root's object is kept (`hostArgumentNames != null`, decisions 20 and 21 read together, correction-1 F1); every other function-less root outside eval code forwards its binding, RS L657-L664; the chain's doc restated RS L619-L622 |
| Item 2: eager creation `ArgumentsNeeded && DirectEvalOrWithWithin`, in place of `!IsArrowFunction && (scan || scan)` | CF L433-L442 |
| Item 3: the mapping by the root function's `ArgumentsMapped`, not by `IsStrictMode` and the list | VI L527-L533 |
| Item 4: the scalar-parameter refusal on `ArgumentsMapped || ArgumentsVarInCells` | CF L1094-L1102 |
| Item 4: the tiering gate passes `ArgumentsNeeded` | CF L637-L647 |
| Item 4: `TryPlanScalarReplacement` loses its `mentionsArguments` out; L1150 and L1170 go | CF L1147-L1171 (signature L1147-L1149; o3d L1148-L1150 and L1168-L1170 removed); its one caller CF L145-L150 (o3d L149 `cs.MentionsArguments = ...` removed) |
| Item 4: the detector's `MentionsArguments` (o3d L1238-L1252, with its `VisitIdentifier` override) deleted | CF L1231-L1237 (the class keeps `Found`, `HasNestedFunction`, `Captured` and every other override) |
| `FastFunctionScope.MentionsArguments` (o3d L358-L365) deleted; R4's public-api row (3d's precedent) | FS L355-L358 (the property and its doc gone; `HasNestedFunctions` L356 then `NoCapturedNames`) |
| `HasArgumentsBinding` read by no other lowering site at 3e (3.1 last paragraph) | only in `ArgumentsVarInCells` MF L298 (grep) |

## 3. FF5's rest: the compiler's own direct-eval scans (design 3.2, answer 141a)

| Requirement | Where in src |
|---|---|
| L437-440: FF3's eager rule | CF L441 (section 2) |
| L1153-1155: `isAsyncOrGenerator || directEvalOrWithWithin`, the caller passing `facts.DirectEvalOrWithWithin` (decision 2 as 141a settles it) | CF L1156-L1160; caller CF L147 |
| The detector keeps its own `with` and `debugger` tests and its nested-function scanner | CF L1231 onwards (unchanged but the deleted mention bit) |
| VisitIdentifier L158-270 (`ParametersContainDirectEval`, `BodyContainsDirectEval`, `ParameterDirectEvalDetector`) deleted (no caller) | VI: o3d L158-L271 removed whole; `grep -rn` of the two names in src: 0 in the compiler, AT's assertion changed (below) |
| AT asserts the fact the gate reads (143a) | AT L22 (`"DirectEvalOrWithWithin"` in place of the two names); its other names (`VisitFunctionExpression`, `VisitWithStatement`, `VisitDebuggerStatement`, `VisitVariableDeclarator`, `VisitObjectProperty`, `VisitCase`) still appear in CF (the detector keeps them); the identifiers are not kept alive in comments |

## 4. AB1's rest: the Annex B aliases from the model (design 3.3, answers 140a and 141a)

| Requirement | Where in src |
|---|---|
| `MapArgumentsAlias` and `MapScriptAnnexBAlias` (o3d RS L302-L372) folded into one per-declaration read `MapAnnexBAlias` | RS L315-L401; the walk's callback RS L167 |
| The alias kind of every block function, `AnnexBAliasKinds` by the function's offset (TryAdd throws on a second: risk 3) | RS L122-L123 (map), RS L339-L363 (kinds; reading r3: a kind outside the four reads None for a name other than `arguments`, the 3a throw kept for `arguments`, RS L355-L358) |
| The `arguments` holder facts as today (`ArgumentsAliases` unchanged in meaning; eval-level alias) | RS L381-L392, RS L399-L400 |
| Each `BlockFunctionAlias` name in its variable scope's list, once and in walk order: the Script's (`ScriptAnnexBAliasNames`, as since 3b) or a function's (`FunctionAnnexBAliasNames` by the node's offset) | RS L377-L380 (Script), RS L394-L395 (function or arrow); `AddAnnexBEntryName` RS L403-L416 with the set RS L131 (no linear search) |
| `arguments` in a non-arrow function never in its list | RS L394 (`!isArguments || varScopeKind == Arrow`) |
| `arguments` in an arrow's list where its alias is `VarOrFunction` of the arrow (decision 19) | RS L370-L376 |
| `arguments` in the Script's list (CI-12) | RS L377-L380 (every name, `arguments` included, as `MapScriptAnnexBAlias` did) |
| Eval code's list not kept | RS L381-L385 (only the eval-level `arguments` flag) |
| The if-clause function offsets (`Declaration.IsIfClauseFunction`) | RS L133-L135 (set), RS L336-L337 |
| No new tree walk; one `AnnexBAlias` and one `DeclarationOf` per `FunctionDeclaration` that is a block function; 59b's walk only where the kind needs a variable scope | RS L331, L339, L366-L369 |
| CreateFunction L413-415 hands VisitBlock `AnnexBEntryNamesOf(functionDeclaration)` (strict: none) | CF L414-L418; `AnnexBEntryNamesOf` MF L709-L713, `MapAnnexBEntryNames` MF L715-L729 (`new StringSpan(name)` per name), the constructor's copy FC L242-L245, the fields MF L699-L704 |
| VisitBlock L64-81 unchanged (lexical skip, holder skip at L72) | VB L64-L81 unchanged (diff: only VB L111-L112) |
| VisitProgram L285-300 enumerates `programAnnexBAliasNames` in place of `program.AnnexBFunctionNames`; its tests (strict, eval flag, lexical, own variable) stay | VP L285-L302 |
| `IsScriptAnnexBAliasName`'s comment restated (VisitProgram now reads that list) | MF L680-L684 |
| VisitIfStatement's four clause tests require `IsIfClauseFunction` (decision 13) and throw where the AST's `IsStatement` clause is not in the model's set | VF L21, L26, L41, L48 (o3d L21, L26, L41, L48); `IsIfClauseFunctionDeclaration` VF L65-L87 |
| The copy-out's `VarOrFunction` route for `arguments` in a non-arrow function with a separate environment (R-3a-7's closing route; the flag at VisitBlock L129 not changed) | FC L846-L858 (`GetAnnexBOuterBinding`, then return); the single-environment case keeps the path below |
| The copy-out keeps its own blocking test and target search for every other name (decision 6) | FC L938 onwards `IsAnnexBHoistingBlocked`, `GetAnnexBOuterBinding` unchanged (not in the diff) |

## 5. The arrow corrections under 140a (design 3.4)

| Requirement | Where in src |
|---|---|
| The screen of a body var or top-level function named like a parameter applies to every function unless `HasSeparateVariableEnvironment` (one condition; the condition at ModelFacts L492-494 of o3d, the cite as (lxxxiii) corrects it) | MF L539-L543; the docs MF L494-L496 and MF L580-L582 restated |
| FastCompiler.cs L843-848 (o3d) deleted (the non-simple arrow's `arguments`/`eval` return) | FC L860-L863 (o3d L843-L848 removed; FC L861-L863 the comment in its place) |
| L733-736's Kind read taken, its semantics left with R-3d-4 to 3g | FC L737 (`IsArrowOf(rootFunction)`), the rest of FC L737-L743 as at o3d |
| The fk-arrow rows and 3a-38 from the model's lists (no bridge change) | section 4 (the arrow lists are the model's; an arrow parameter's block function gets `None`, so no entry) |

## 6. R-3c-6's Kind part (design 3.5): 28 reads

27 reads moved to the model through `FunctionParameterFacts.IsArrow` (MF L300-L301; copied MF L400 from
`FunctionFacts.Kind == Arrow`) and `IsArrowOf` (MF L706-L707), and one (o3d FC L843) deleted with its statement:

- CF 10: L103, L108, L129, L203, L277, L601, L611, L641 (`facts.IsArrow`), L998, L1008 (`IsArrowOf`).
- VC 4: L172, L210, L807, L849 (`EnclosedByOrdinaryFunction` made an instance method, VC L843).
- FC 3 + 1 deleted: L737, L879, L1217; o3d L843 deleted (section 5).
- RS 3: L667, L710, L730 (`HoldsFrameBindings` reads `facts.IsArrow` of the facts it is passed, its then unused
  function parameter dropped, RS L725; its one caller CF L496).
- VI 2: L256 (`VisitIdentifierReference`), L398.
- VO 2: L460 (`ObjectLiteralUsesSuper` made an instance method, VO L452), L537 (`SuperUsageDetector` takes the compiler
  as its primary-constructor parameter, VO L479; reading r1 below).
- VB 1: L111-L112. VU 1: L68-L69. VA 1: L213.

Two went with the deleted scans (o3d VI L252, CF L437). Left, as design 3.5 places them at 3g (R-3e-5): FreeNameScan
L210 (undeclared) and `EvalArgumentsWriteScan` FC L1113 (o3d L1098): `grep -rn IsArrowFunction` over src finds FC L1113
only. CreateClass's `createClass`/`forceStrictMode` parameters are not touched (CreateClass.cs undeclared).

## 7. What the design does not take, kept out

| Not taken (design) | Evidence it is kept out |
|---|---|
| ForLoopPreparation's copy (139a) | ForLoopPreparation.cs undeclared; its L1097-1098 copy unchanged in the candidate |
| An `Execute` signature change (decision 12; 3.6) | DirectEvalSupport.cs undeclared; VC L172's `disallowArgumentsDeclaration` reads the kind without a signature change; `CollectDirectEvalParameterBindings` CF L988-L1018 keeps its rule (only its two Kind reads moved) |
| R-3a-4 (i)/(ii), R-3b-14, CI-14's limit, R-3e-9 (142a: to 3g) | `ArgumentsChain`'s `With` handling, `CheckHolderChain`, `CreateHolderArguments` and VisitBlock's arrow branch (o3d VB L108-L136) unchanged but for the Kind reads; no new snippet |
| The word-for-word `DirectEvalInParameters`/`DirectEvalInBody` swap at L1153 | CF L1159 reads `directEvalOrWithWithin` |
| Keeping the program-root guard (decision 21's alternative) | RS L643-L665 keeps it only at a root given host argument names (RS L654), whose object decision 20 keeps; no guard for any other root |
| `ArgumentsMapped` alone for the scalar refusal | CF L1101 reads `ArgumentsMapped || ArgumentsVarInCells` |
| `ArgumentsNeeded` alone for the eager binding (decision 3's alternative) | CF L441 reads both facts |
| CI-9's one-flag fix at VisitBlock L129 (decision 5's alternative) | o3d VB L126-L134 unchanged (diff: only VB L111-L112) |
| `None -> no copy-out` for every name (decision 6's alternative) | FC L865 onwards unchanged for names other than `arguments` |
| Testing the block's own function at VisitBlock L120 (option B, R-3e-9) | o3d VB L108-L136 unchanged but the Kind read |
| Refusing creation where `HasArgumentsBinding` is false | no such test (grep: `HasArgumentsBinding` read only in MF L298) |
| One shared "built and mapped" fact for L626 and L1095 | VI L532 reads `ArgumentsMapped`; CF L1101 reads `ArgumentsMapped || ArgumentsVarInCells` |
| Identifiers kept alive in comments for AT | `grep` of `ParametersContainDirectEval`/`BodyContainsDirectEval` in src: 0 |
| A bridge change for 3a-38 (121a's fix) | the bridge is undeclared |
| Eval-kind tests (R-3d-4, 3g) and R-3a-3's eval form | VI L357-L380 (o3d L471-L494) unchanged; VisitVariableDeclaration.cs undeclared |
| A new B-1 probe (design 8) | no probe file in the declared list |
| A residual label, a step label, a scratch path or a `<file>.cs:<line>` in a comment | greps-v13.sh L18/L20's patterns over the 344 added lines (`added-lines-o3e-c1.txt`) and the 2673 comment lines of the 13 src compiler files (`work/comment-lines-o3e-c1.txt`): 0, 0; model-name tokens 0 |

## 8. Line-number drifts and code readings (recorded in RB-21-actions.log, none a design change)

Drifts at o3d: VI 3a's route L437-L441 (design L438-L442), the own-variable test L622 (design L620-L621); RS
`ArgumentsAliasVarScopeOf` L374-L389 (design L374-L395), `CheckHolderChain` L517-L550 (design L517-L553); CF the
strictness lines L261-L264 (design L262-L266); VB the `var arguments` branch L108-L136 with L126-L134 (design
L120-L138, L128-L133), the separate skip L88-L91 (design L87-L90); MF the screen L492-L494 (design L491-L493;
(lxxxiii)'s cite correction), `MapFunctionFacts` L360-L372 (design L361-L372), `SeparateVariableNamesOf` L381-L418
(design L380-L400); VF the clause tests L21, L26, L41, L48 (design L20, L25, L40, L47; the BOM line 1). FS's
`MentionsArguments` is L358-L365 at o3d, as the design says (the stage log's first READING named L357 and is
corrected there).

Readings, each realizing a design read as written:

- r1: VO L535 (o3d) stands in `SuperUsageDetector`, an AST walker with no compiler instance, and L458 in the static
  `ObjectLiteralUsesSuper`; design 3.5 moves both and names only FreeNameScan's and `EvalArgumentsWriteScan`'s walker
  reads as staying, so the walker takes the compiler; `EnclosedByOrdinaryFunction` (VC) and `ObjectLiteralUsesSuper`
  (VO) become instance methods; `HoldsFrameBindings` (RS) reads the facts it is passed.
- r2: `AnnexBAliasKinds` is kept as the design names it; the lowering reads the kind through the `arguments` facts and
  the entry lists; its TryAdd is the keying guard.
- r3: for a name other than `arguments`, an alias kind outside the four reads None (o3d's Script pass did not throw).
- r4: the program-root exit's place and the tail moved into one method (VI L445, L448-L474).
- r6: the entry-name map and the if-clause offsets are fields of MF, set in the FC constructor.
- r7: `DeclaresVarArguments` reads each function's own `Function` scope once per compile; no scan of `model.Scopes`.

## 9. The pre-build review's findings and the observations (none needs a design change or a 15th path)

- O-1 (r5), review finding F1 (should-fix), fixed by correction-1: with the guard deleted for every root (decision
  21), a root with host argument names (a CommonJS module wrapper) whose top-level `arguments` reached the kept
  object first (decision 20) offered that object to an arrow's eval-shadow chain as a global-object-backed binding
  (`Function == null`, not lexical), so the arrow read the global object's `arguments` (`undefined`, or a
  ReferenceError on a checked read) where node and o3d answer `object`: a move away from node the design does not
  predict. Design 3.1 item 1 deletes the guard "with the root's object", and decision 20 keeps a host root's object
  under every option; read together (the session's reading, recorded in RB-21-actions.log), the guard goes only
  where the root's object goes. RS L651-L655 keeps the break for a function-less root outside eval code with
  `hostArgumentNames != null`, so the chain returns null there and the arrow branch's static lookup (VI L398-L407)
  finds the root's object, o3d's path. Predicted outcome without a run: o3d's answer for such a root (node's
  `object`); reach 0 on gated inputs (no step input is a CommonJS module; modules budget 0); every other root is as
  the source writer wrote it, so no prediction of design 7-9 changes.
- Review finding F2 (nit), recorded, no code change: design 3.1 item 3 says an arguments object built but not needed
  is unobservable once unmapped; the R-3e-9 shape is a counterexample.
  `function f(a){ var g = () => { var arguments; return arguments; }; var x = g(); a = 2; return x[0]; } f(1)`:
  VisitBlock (o3d VB L108-L136, src L108-L137, unchanged but the Kind read) makes f's object for the arrow's
  `var arguments` (RootScope.Function is f); the arrow's read reaches it by the arrow branch's static lookup; the
  model resolves the read to the arrow's own var, so f's `ArgumentsNeeded` and `ArgumentsMapped` are false and
  `MaterializeArgumentsBinding` builds the object unmapped (VI L527-L533). o3d answers 2, 3e answers 1, node throws a
  TypeError (`x` is undefined): both answers away from node, reach 0 (ARGARV reaches only `3a-39`, whose block
  function gives the arrow its own binding). With `ArgumentsVarInCells` false f's `a` may be scalar, and an unmapped
  object reads no cell, so nothing crashes. Placed with R-3e-9 at 3g under 142a.
- O-2, review finding F3 (nit), fixed by correction-1: design 11's message named no change to AT, which 143a adds
  to the commit; `message-3e-c1.txt` adds after the Direct eval bullet's text "The architecture test names the fact
  the storage gate reads." (otherwise section 11's text with its one placeholder filled, as `message-3e.txt`).
- O-3: the diff removes 288 lines against design 3.0's estimate of 200 to 265 (an "about" figure): the fold of the two
  alias reads counts 41 removed lines and the scans 114; the added 344 are inside +290 to +420.
- O-4: the CI-11..CI-14 rescan of this diff is `rescan-o3e-c1.md` (correction-1 of `rescan-o3e.md`).
