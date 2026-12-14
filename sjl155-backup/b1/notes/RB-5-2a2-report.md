# SJL-15.5 B-1 redo, stage RB-5-2a2 (B1_STAGE=RB-5), commit 2's candidate under answer 113a: stop drafter's report (2026-12-14)

**Result: STOP under answer 113a ("anything more found comes back to the owner").** The 113a paper sweep found four
items beyond the indirect-eval case 113a covers: M1, M2 and M4 share one cause (compiles started while eval code runs),
and M3 is a separate, unpredicted move. Two owner questions are drafted, **Q-155-71** (M1, M2, M4) and **Q-155-72**
(M3), in sections 5 and 6. Neither was asked or decided here. NEXT_Q after them: **Q-155-73**.

- Nothing was written of 113a's amendment. No code changed, no remake, no mk-tree, no compile, development or gated
  check (left for commit 2: compile 5, development 2). o2 `b0717087a6af0a3124cad6d7f59825695991bf35` (tree `e6817bca`,
  parent 153e42e8) is kept dangling, `b1/c2/src` -c OK against `src-sums-o2.txt`. `sjl-15-5` stays at 153e42e8 and was
  not pushed.
- The stage log is `b1/notes/RB-5-2a2-actions.log`; V13CHECK and HASHCHECK lines are in `b1/notes/actions-v13.log` from
  line 3092. Paths are relative to `s155/` unless absolute. Line numbers are 153e42e8's unless marked o2.

## 1. Re-entry and running-stages (log 05:56:47Z-05:57:44Z)

- broiler.js `main` 18345e2b, porcelain 0, worktrees 2. Worktree `/home/user/js-sjl155` [sjl-15-5] at 153e42e8, `status
  --porcelain --ignored` 0 lines. o2 is a commit in no branch.
- v13 list 424423fb -c OK (26 entries); MANIFEST 4dcf46da -c OK. (xxxv) pair lib+lib, then cont-check OK 8abd2889
  (234). `live` written lib, procs-v13.py, lib: rc 0, empty. gated.txt `none 2026-12-14T02:14:44Z`. No dotnet, MSBuild,
  node or v13 process; build tree and suite absent. No pin-check: this stage launches nothing.
- **S-7.** running-stages.txt as found: `none 2026-12-14T02:38:05Z`, sha256 b3aaaa80 (RB-5-2a log line 41). A `cp -p`
  copy, `b1/notes/RB-5-2a2-running-stages-b3aaaa80.txt`, was listed in the first cont batch **before** the file was
  rewritten. The rewrite (05:57:44Z) has first column `RB-5` and names RB-5-2a2 (stop drafter; no gate, no check).

## 2. First cont batch (05:57:30Z; S-6)

Before: cont-check OK 8abd2889 (234). After: cont list OK
`72ffe983c5c7d60509c6577fdb55c5fc8738ceaea25a260f34714c885d9b19c4`, 242 entries. HASHCHECK OK 8 of 8, each after its
pair lib+lib.

| File | sha256 |
|---|---|
| `b1/notes/trailers.txt` (S-6; its HASHCHECK now passes) | 46abfaae |
| `b1/notes/RB-5-2a-report.md` (final, = backed up at 5d603ed5) | de88c9f7 |
| `b1/notes/RB-5-2a-actions.log` (final, 42 lines) | 9c9c9618 |
| `b1/c2/sweep-113a/from-library.md` | 77746f37 |
| `b1/c2/sweep-113a/from-deletions.md` | 1379e920 |
| `b1/c2/sweep-113a/sweep-113a.md` (adjudicated merge) | f78abf8a |
| `b1/notes/RB-5-2a2-running-stages-b3aaaa80.txt` (S-7) | b3aaaa80 |
| `b1/notes/RB-5-2a2-stray-scratch-files.txt` (section 7) | c788242f |

## 3. The sweep's result (from `b1/c2/sweep-113a/sweep-113a.md`; re-read in part here)

The sweep ran read only between about 05:36Z and 05:54Z. Two sweepers worked in opposite directions: from-library
started at each library check left to the engine on a null context member, and from-deletions started at each check
commit 2 deletes. An adjudicator then merged them. It records 21 items:

- 2 are **covered by 113a**: indirect eval's own validating parse (V-I) and its compile (C-I).
- 4 are **MORE, owner**: M1, M2, M3 and M4.
- 10 are **still checked elsewhere**: direct eval's lists, nested evals, DirectEvalEarlyErrorValidator, strict
  bindings, the rest of SyntaxValidation for scripts and eval code, EarlyErrors, the four Visit* throws, dynamic-function
  goals outside a run, and others.
- 5 are **not reached**: the old Execute overloads, non-eval goals, "Unexpected await", the nested-eval depth, and
  ShadowRealm/debugger [inference].

### 3.1 The cause shared by M1, M2 and M4 (RUN)

- `JSGlobal.cs` L144-149: indirect eval's `using var compilationScope = context.PushDirectEvalCompilation();` stays
  open through `EvaluateIndirectEvalCode`, so it spans the eval code's compile **and its run**. The direct eval's push
  in `DirectEvalSupport.Execute` (L231) has the same shape [sweep, code].
- `JSContext.cs` L942-945: the push adds `privateNamesInScope` (null here) to the private-name stack.
  `IsCompilingDirectEval` (L952) is `directEvalCompilationDepth > 0`. `DirectEvalPrivateNamesInScope` (L1046) is the top
  of the stack, null under an indirect eval's run.
- The FastCompiler constructor (o2 L166, L172, L182-185) parses **any** compile under that flag as
  `ParseGoal.Eval`, with `CompileEvalRequestFor(context, directEvalPrivateNames)`.
- `FastCompiler.Parse.cs` L79-87: that request's caller's records are `context.DirectEvalCallerScopes`.
  `JSContext.cs` L986-992 and L1005-1013 say these are held "around the compile of the eval code alone, not around its
  evaluation, so a compilation that code starts as it runs reads ... null".
- At 1a, `FastCompiler.cs` L188-190 ran `SyntaxValidation.ValidateProgram(jScript, parserOptions, inheritStrictMode:
  isModuleCompilation || forcedStrict, directEvalPrivateNames: directEvalPrivateNames)` on **every** compile, RUN
  compiles among them. Commit 2 deletes it (design-2 2.1; o2 L193-194 carry only the comment).
- The sources of a RUN compile: the Function, GeneratorFunction, AsyncFunction and AsyncGeneratorFunction constructors
  (JSFunction.cs L1377, `CoreScript.Compile(source, loc, codeCache: null, ...)`, then L1378 `CoreScript.Evaluate(...,
  context?.CodeCache)`), the test host's `$262.evalScript` (Program.cs L406-411), a CommonJS `require`, and `import()`
  [inference for the last two].

Re-read in this stage by `git show` (read only): `JSGlobal.cs` L120-152; `JSContext.cs` L915-950, L984-1013, L1040-1050
and L2780-2792; `FastCompiler.Parse.cs` L60-88; FastCompiler.cs at 153e42e8 L183-193 and at o2 L150-200;
DirectEvalSupport.cs at 153e42e8 L710-795 and an o2 grep; JSFunction.cs L1360-1380; design-2 2.1, 2.2's K13 note
(L145-149), 4, 4.1 and 7. The rest of the sweep's line citations were not re-read here.

### 3.2 The four items

| Item | What moves at o2 against 1a | Certainty |
|---|---|---|
| **M1** | An undeclared private name in a RUN compile under an **indirect** eval: `(0,eval)("new Function('return this.#x')")`; `(0,eval)("$262.evalScript('this.#x')")`. Refused at 1a (SyntaxValidation, the null list read as empty, SV L664-665, L1203-1208), accepted at o2: DW L281 gives null for the Eval goal with a null list, and the lowering does not throw. | check and reach [code] (sweep); run-time outcome at o2 [inference, not run] |
| **M2** | A block-level `let` against a nested direct eval's `var` at the top level of a RUN program under **any** eval: `eval("$262.evalScript('{ let x; eval(\"var x\"); }')")`. Refused at 1a ("Invalid declaration in direct eval code", the inner call's Validate with the compiler's lexicalBindings), accepted at o2: the RUN compile's caller's records are null, so the inner call's records encode null and EA0007 is skipped (DW L550-558, L1372). | [code] (sweep, settled in the merge); outcome at o2 [inference] |
| **M3** | K13's lexical forms in a sloppy function's parameter-initialiser eval: `function f(a = eval("let arguments")) {} f()`, and the same with `class arguments {}` and `try {} catch (arguments) {}`. Refused at 1a by `IsRestrictedDeclaration` (DirectEvalSupport.cs L755-767, L777-791, re-read here: any `AstVariableDeclaration`, a class, a catch parameter), accepted at o2. The library's EA0007 covers var-declared names only. Not a null member. | [code]; spec reading per the sweep (EvalDeclarationInstantiation reads varNames), not re-derived here |
| **M4** | A **module** body compiled as a RUN compile: `with`, legacy octal, `delete x`, duplicate top-level functions, function against let. At 1a the deleted call's `inheritStrictMode: isModuleCompilation || ...` and ValidateModuleDeclaredNames (SV L45-46, L122-160) refused them. At o2 the parse is Eval goal, sloppy unless `DirectEvalCodeIsStrict`, so they are accepted and compiled strict (o2 L197). | the check [code]; the reach (`import()` from eval code completing synchronously) [inference] |

### 3.3 Readings added in this stage (each marked)

1. **No new B-1 probe or development snippet can be added under list 424423fb.** The sweep's drafts named new probes
   as a cost ("probes are needed for M1 and M2"; "three probes" for M3). RB-5-2a's log line 11 records that
   `run-step-v13.sh` (run_dev L459-466, snippets_check L444-450, before_rb4 L405-413) stops a development check at
   rc 91 unless the folder's MANIFEST was in a cont list recorded by RB-4's first HELD, and that `B1_PROBES` is held to
   the same rule (L465). So new inputs need a v13 change (a list change, self-test and review), or the moves are read
   on paper. The drafts below cost it that way. [record, RB-5-2a line 11; not re-read in run-step here]
2. **c2-dev1 is run evidence that no current development input reaches M1-M4.** Against c1a-dev1, its devcmp
   differed in T112, T113, T114 and T117 only. Any snippet, bundle probe or B-1 probe of an M1-M4 shape would have
   moved refused -> accepted there. So under any option, c2-dev2 is predicted unchanged for these items, and only step
   e (test262) could reach them. That reach was not counted. [run evidence: `b1/dev/c2-dev1-devcmp.txt`]
3. **M4's reach is doubtful.** Were a module body compiled under the eval flag, it would be parsed with the Eval goal at
   1a and at o2 alike. Then any `import` or `export` declaration in it would already be refused at 1a's parse, which
   suggests the reach is rare or absent. [inference: the library's Eval-goal refusal of module declarations was not
   traced]
4. **M2 under the empty-list form.** A RUN program's top-level `let x; eval("var x")` (no block) was refused at 1a by
   the run-time EA0006 check (JSContext.cs L1131-1155, per the sweep). With an empty list of caller's records it would
   be refused by the inner call's EA0007 at its validating parse, also when the inner eval runs. It is a SyntaxError
   either way, but the message may move. The sweep drafted this as "refused at the parse instead of at run time". The
   reading here is that both refusals fall at the inner eval's run. [inference, not run]
5. **`DirectEvalInheritedContext` marks eval code's own compile.** It is non-zero only while `CompileDirectEvalCodeAt`
   is held: around an indirect eval's compile with 16 (JSContext.cs L2790, re-read), and around a direct eval's compile
   with the call's described flags. So FastCompiler.cs can tell eval code's own compile from a RUN compile without a
   file outside 2.1. [code for the indirect path; inference for every direct path: not traced through each Execute
   overload]

## 4. Ruling (xlii)'s open item: "Unexpected await" against the shell retry

**Not reached, even at 153e42e8. Commit 2 changes nothing here.** Both sweeps agree, and the adjudicator checked it
[code]. The check at SyntaxValidation.cs L31-32 throws only for `program.IsAsync && !options.AllowTopLevelAwait`:

- `IsAsync` is the library's `HasTopLevelAwait` (BridgeTreeBuilder.cs L76).
- `NoteAwait` sets it only at function depth 0 (Parser.Statements.cs L865-868), under `inAwait`.
- At the top level, `inAwait` is the request's `TopLevelAwait` (Parser.Statements.cs L44-50).
- That is `goal is Script or Module && topLevelAwait` (SyntaxRequests.cs L60), from the same `options.AllowTopLevelAwait`
  that L189's `ParserOptions(options)` reads, and false for eval (FastCompiler.cs L179).

So the throw was dead at 1a. The shell retry (Program.cs L256-266) matches "Unexpected await" text. The only such texts
are the library's own (SyntaxMessages.cs L64-65, L120), raised at the parse before L189, and commit 2 does not change
them. Proposed for the amendment: one line recording this, with no prediction and no row.

## 5. Q-155-71 (drafted; neither asked nor decided)

**Seen before writing:**
- `b1/c2/sweep-113a/sweep-113a.md` sections 0-3 (items 3, 4 and 6), `from-library.md` and `from-deletions.md`.
- The code re-read in section 3.1, and o2.diff.
- design-2 2.1, 2.2, 4, 4.1 and 7; answer 113a; rulings (xxxii), (xxxiii), (xli) and (xlii).
- RB-5-2a's report 6.3, 7 and 11.3-11.4, and its log line 11; `b1/dev/c2-dev1-devcmp.txt`'s four differences.

**Question.** Commit 2 deletes the compiler's SyntaxValidation call (FastCompiler.cs L189-190). That call ran on every
compile, including any compile that eval code starts while it runs: the Function constructors, `$262.evalScript`, a
required CommonJS module, and an imported module. The engine's "compiling eval" flag spans the eval's run
(JSGlobal.cs L145, DirectEvalSupport.cs L231). So the compiler parses those compiles as eval code. It gives them no
private names under an indirect eval, and no caller's records under any eval.

For these compiles, the deleted call was the only refusal of three things:
- **M1**, an undeclared private name, e.g. `(0,eval)("new Function('return this.#x')")`;
- **M2**, a block-level `let` against a nested direct eval's `var` at an evalScript or CommonJS body's top level;
- **M4**, sloppy-only code and duplicate declarations in a module body (reach [inference], section 3.3 item 3).

At o2 all three are accepted. 113a's empty list covers indirect eval's own text, not these compiles. How should
commit 2 treat compiles started while eval code runs?

**Options:**

1. **"Empty lists for compiles under a running eval (Recommended)"**, 113a's form carried to the RUN compile.
   - **The change.** 113a's dated amendment also states, in `FastCompiler.cs` only (a declared file, no new path):
     - the constructor's private names become `context.DirectEvalPrivateNamesInScope ?? Array.Empty<string>()` under the
       eval flag (o2 L172). Global code that no class holds has the empty list, as 113a reads it for indirect eval.
     - the request's caller's records become `context.DirectEvalCallerScopes ?? Array.Empty<string>()`. V046 gives
       global code the empty list, not none. FastCompiler.cs builds that request through `EvalRequestFor`, the same
       call `CompileEvalRequestFor` makes (FastCompiler.Parse.cs L79-87), so Parse.cs stays undeclared and
       `CompileEvalRequestFor` is left with no reader (dead code under S-3). The other placement is to declare Parse.cs
       in 2.1 and change its L87.
   - **What it restores.** M1's refusal on every RUN source, as the library's EA0009: a message move against 1a
     ("Private field '#x' must be declared in an enclosing class" for 1a's "Private name is not declared in an enclosing
     class"). M2's refusal, as the inner call's EA0007. For a top-level `let x; eval("var x")` with no block, the
     message may move from 1a's run-time EA0006 to EA0007 (section 3.3 item 4) [inference].
   - **What it leaves.** M4, recorded in the amendment as a residual of the same cause for commit 3's design (which
     takes the goal), with section 3.3 item 3's reading that its reach is doubtful. 113a's "anything more comes back"
     is met by this option naming it.
   - **Predictions.** c2-dev2 unchanged for M1, M2 and M4 (section 3.3 item 2). Step d has no probe of these shapes.
     Step e's reach is not counted, so the amendment adds a paper scan of the pinned test262 tar for Function
     constructor, `$262.evalScript` and `import()` calls inside eval code text before c2-dev2. Any file found is
     predicted by row, or comes back.
   - **Checks.** It stays within 113a's one compile check (c2-compile-2) and one development check (c2-dev2), leaving
     4 and 1. No new probe: section 3.3 item 1.
   - **Cost.** Two lines and one comment in FastCompiler.cs, one more paragraph in the amendment, and one paper scan.
2. **"Parse a compile under a running eval with its own goal".**
   - **The change.** The constructor chooses the Eval goal only while eval code's own compile is held
     (`context.DirectEvalInheritedContext != 0`, section 3.3 item 5). Otherwise it takes the Script or Module goal, as
     outside any eval. This is possible in FastCompiler.cs alone.
   - **What it closes.** M1, M2 and M4 at the root: EE0167 for a script's private name, Script records, and the Module
     goal with module strictness and EE rows.
   - **Cost.** It changes more than the parse: `isDirectEvalCompilation` also drives the binding-name lists, the eval
     depth and the Visit* exemptions, so the goal and those must agree. Other RUN behaviour moves and must first be
     predicted. For example, `super` in evalScript code run by a direct eval in a method is accepted now and would be
     refused, which is spec-correct.
   - **Process.** A design of its own (a second dated amendment, or a design-2 revision), with its predictions and a
     reading of each `isDirectEvalCompilation` reader; possibly files outside 2.1 (JSGlobal.cs or JSContext.cs, if the
     flag itself is narrowed to the compile). It probably spends more than 113a's one compile and one development
     check. Section 3.3 item 5 is partly [inference].
3. **"Empty private-name list only".**
   - Option 1's first line alone, in FastCompiler.cs. It closes M1 only.
   - M2 and M4 ship as refused -> accepted moves of code the specification refuses. Each needs an owner admission by
     a dated text, and a v13 row if a gated step reaches it.
4. **"Admit the moves".**
   - No code change beyond 113a. M1, M2 and M4 are admitted as refused -> accepted by a dated text, plus v13 rows if
     step e reaches any (not counted).
   - It ships acceptance of code the specification refuses. Not recommended.
5. **"Keep the engine's check for compiles under a running eval".**
   - A narrow form of SyntaxValidation stays for RUN compiles.
   - It departs from dispositions row 5 ("the type, whole"), as Q-155-70's option 2 did, which 113a did not take.
     Commit 3 or later must delete it again.

**Blocks:** 113a's dated amendment, the remake of o2, c2-compile-2, c2-dev2, RB-5-2a2's review, RB-5-2b (allow file,
seven gated steps, commit 2), RB-5-3 (merge and R1) and everything after. o2, `b1/c2/src` and the worktree are kept as
they are.

## 6. Q-155-72 (drafted; neither asked nor decided)

**Seen before writing:**
- `sweep-113a.md` item 5 (M3) and `from-deletions.md`.
- DirectEvalSupport.cs at 153e42e8 L749-791 (re-read).
- design-2 2.1's DirectEvalSupport row (`IsRestrictedDeclaration`, `ContainsRestrictedDeclarator`, the
  `ContainsRestrictedBinding` overloads and `IsRestrictedName` go), 2.2's K13 note (L145-149), 4's step d (the probe
  `de3-param-initialiser-var-arguments`) and step e-eval-neg ("K13's shape (`var arguments` ...): ... 262, none
  predicted to move").
- Section 3.3 items 1-2.

**Question.** Commit 2 deletes `IsRestrictedDeclaration`, as design-2 2.1 names. That check refused any binding named
`arguments` made by an eval in a sloppy function's parameter initialiser. The library's EA0007 refuses only
var-declared names there, so `var arguments` and `function arguments(){}` stay refused. Three lexical forms move from
refused to accepted:
- `function f(a = eval("let arguments")) {} f()` (and `const`);
- the same with `class arguments {}`;
- the same with `try {} catch (arguments) {}`.

By the sweep's reading the move is spec-correct (EvalDeclarationInstantiation reads varNames). But design-2's K13 note
predicts no move, and step e's scan counted `var` shapes only. Is the move admitted?

**Options:**

1. **"Admit it as a predicted, spec-correct move (Recommended)".**
   - **Texts.** 113a's dated amendment adds the three lexical forms to 2.2's K13 note and to section 4's predictions,
     accepted from commit 2 on.
   - **Before c2-dev2,** a paper scan of the pinned test262 tar's eval-code files for these shapes, and their predicted
     step-e outcome. A file that moves is predicted by row, or it comes back.
   - **No code change.** No new probe (section 3.3 item 1). c2-dev1 shows that no current input reaches the shapes, so
     c2-dev2 is predicted unchanged for M3. The existing probe `de3-param-initialiser-var-arguments` stays MATCH
     (EA0007).
   - **Cost.** One paragraph and one scan. If the scan finds a test262 file whose expected outcome moves, that is a
     step-e row admitted by the amendment, or a stop.
2. **"Keep refusing them".**
   - `IsRestrictedDeclaration` and its helpers, or a narrow lexical walk over the eval's top-level statements in a
     parameter initialiser, stay in DirectEvalSupport.cs.
   - It departs from design-2 2.1 and the dispositions that delete them, and it keeps a non-conformance (refusing
     spec-valid code). It spends no extra check beyond 113a's, but it needs a deletion-list reading, and commit 3 or
     later must delete the check again with its own prediction.
3. **"Defer the move to commit 3".**
   - This is option 2 now, with the deletion and its prediction named in commit 3's design.
   - Its costs are option 2's, and the move is predicted again at commit 3.

**Blocks:** the same as Q-155-71. The two are independent and can be answered together. One dated amendment can carry
113a, Q-155-71's answer, Q-155-72's answer and S-1, S-2, S-3 and S-5.

## 7. Records and session points (not owner points; not decided here)

- **Sweep files outside sjl-rest2.** `/tmp/claude-0/s/800530948112/scratchpad/jsctx-153e42e8.cs` (05:36:40Z) and
  `jsfn-153e42e8.cs` (05:37:14Z) are byte-equal to 153e42e8's JSContext.cs and JSFunction.cs (`git show` copies, read
  only). from-deletions also wrote and then removed `/tmp/claude-0/s/800530948112/scratchpad/jsctx.cs`, by its own
  note; it is absent now. `dw.cs` (02:25:35Z, = 153e42e8's DeclarationsWalk.cs) predates the sweep, from the RB-5-2a
  review round. Sums are in `b1/notes/RB-5-2a2-stray-scratch-files.txt` (c788242f, listed). Nothing was removed. As
  with (xxxviii), the session decides whether these are a departure of RB-5-2a2 and whether to remove them. No
  DEPARTURE line was written: lib `dep` is written at the time, never after.
- **The sweep's own log.** The sweep wrote no stage-log line, because its task allowed one write. Log line 05:57:44Z
  records it as the stage's first entry about it.
- **S-1 to S-5 stand** for the amendment, unchanged by this stop.
- **Correction carried from the merge.** from-library's I-6 ("a message move vs 1a" for a Function constructor under a
  direct eval) is wrong: the library refused with the same non-null list at 1a, so there is no move (merge item 8). The
  class form `class C { #x; m(){ return eval("new Function('return this.#x')") } }` is accepted at both 1a and o2. That
  pre-existing over-acceptance is not commit 2's.
- **Further reaches of M1** [inference], for the amendment to record whichever option is taken:
  - JSCode.cs L49-58 keys the code cache by options, location and text, not goal. So a RUN compile accepted under the
    Eval goal could later be served to the same text outside any eval.
  - The tiering recompile (JSFunction.cs L437-441) is a RUN compile when it fires during an eval's run.
  - Option 2 of Q-155-71 closes both. Option 1 closes the private-name one.

## 8. Backup and final state

See section 9 (written after the push). NEXT_Q: Q-155-71 and Q-155-72 drafted (undecided); next **Q-155-73**.

## 9. Backup and final state (written after the push; sections 0-8 are not rewritten)

- **Backup** (the stage's one push; ruling (xxxi)): message `b1/notes/RB-5-2a2-backup/backup-message.txt`, file list
  `files.txt` (16 files), hygiene `--no-push` OK. ls-remote before: `5d603ed5` (as expected). Backup commit
  `30dd2996eedaa85a521f98386eecf9d0614caf4a` (tree `6839b66d`, parents `5d603ed5` and `153e42e8`) was pushed
  `5d603ed5..30dd2996`, a fast-forward. ls-remote after: equal. The tree holds 16 files under `sjl155-backup/`, each
  blob equal to `staged-sha256.txt` (bad 0). The staging folder was removed. The report carried in it is sections 0-8;
  this section 9 and the log's closing lines follow it, for the next stage's first batch.
- **Record slip:** the staged sums were first written by hand to `v13/tmp/` and moved to
  `b1/notes/RB-5-2a2-backup/staged-sha256.txt` within the minute. v13/tmp is empty, and no v13 file was touched.
- **Cont list:** a close batch at 06:02:28Z lists the backup's five records. Cont list OK `2cebd987` (247 entries).
- **actions-v13.log from line 3092:** 54 V13CHECK and 13 HASHCHECK lines, all OK; 0 FAIL, 0 REFUSED, 0 DEPARTURE.
- **Final state:**
  - broiler.js `main` 18345e2b, porcelain 0. Worktree [sjl-15-5] at 153e42e8, `status --porcelain --ignored` 0 lines;
    `sjl-15-5` = 153e42e8, never pushed.
  - o2 b0717087 is dangling and unchanged; `b1/c2/src` -c OK.
  - gated.txt `none 2026-12-14T02:14:44Z`; running-stages `none 2026-12-14T06:02:34Z` (0d4d70f2); `live` empty.
  - No dotnet, node, v13 or tail process. Build tree, suite and staging absent.
  - Checks left for commit 2: compile 5, development 2.
- **NEXT_Q:** Q-155-71 and Q-155-72 are drafted (undecided). The next number is **Q-155-73**.
