# SJL-15.5 B-1 redo, stage RB-5-2a (B1_STAGE=RB-5), commit 2's candidate: implementer's report (2026-12-14)

**Result: STOP after the first development check (spec 5.2; rulings (xxxii)/(xxxiii)).** Candidate o2
`b0717087a6af0a3124cad6d7f59825695991bf35` (tree `e6817bca`, parent commit 1a `153e42e8`) carries design-2 2.1-2.6.
Its compile check c2-compile-1 is clean (0 errors, 0 warnings). Its development check c2-dev1 reads **devcheck
`Result: CLEAN`** but **`DEVCMP DIFFERENT`** against c1a-dev1: four bundle probes run as indirect eval code
(T112, T113, T114, T117, all EE0167 / PN1) move from a SyntaxError to acceptance. Design-2 section 4 predicts the bundle
probes equal to commit 1. The cause is found (section 6.3). The only fix inside the declared paths is a behaviour
design-2 does not state, so it is drafted as **Q-155-70** (section 7) and not decided. NEXT_Q after it: **Q-155-71**.

- No gated step a-e, no allow file, no commit-candidate. `sjl-15-5` stays at 153e42e8. o2 is a dangling object.
- One of up to six compile checks and one of three development checks were spent. No second development check was
  taken: spec 5.2 makes a devcmp difference "a stop to the session (not a reason for another check)".
- No development snippets were written (section 5): under the list 424423fb, `run-step-v13.sh` refuses any
  `B1_DEV_SNIPPETS` folder whose manifest was not listed by RB-4's first HELD.

Every figure below comes from the file named beside it. Paths are relative to `s155/` unless absolute. The stage log is
`b1/notes/RB-5-2a-actions.log`. V13CHECK, HASHCHECK and launch records are in `b1/notes/actions-v13.log` (from line
2801) and `b1/logs-v13/`.

## 1. Re-entry and running-stages (log 01:52:47Z-01:53:43Z)

| Check | Result |
|---|---|
| broiler.js | main 18345e2b, porcelain 0, worktrees 2 |
| Worktree `/home/user/js-sjl155` | [sjl-15-5] 153e42e8 (commit 1a), `status --porcelain --ignored` 0 lines |
| 153e42e8 | a commit, tree d4c20efe, parent b5e6096c |
| Broiler.VM | 731c0afc, porcelain 0 |
| v13 list | 424423fb, `-c` OK, 26 entries; v13 MANIFEST 4dcf46da `-c` OK |
| (xxxv) pairs | lib+lib, lib+config, lib+procs-v13.py, lib+launch: rc 0 |
| pin-check | rc 0, 12 PIN OK; `b1/notes/RB-5-2a-pin-check-20261214.txt` 8c2971c0, byte-equal to RB-5a-1a's |
| `$REF/MANIFEST.sha256` | 93158930, `-c` OK |
| cont-check | OK, 4bdcc409 (205 entries), as the brief gives it |
| live (lib, procs-v13.py, lib) / gated.txt / running-stages | `''` / `none 2026-12-14T01:32:13Z` / `none 2026-12-14T01:36:43Z` (file 61796f79, as recorded) |
| Load, disk | load1 0.00; /home/user 49749 MiB, /dev/shm 16088 MiB; build tree and suite absent |
| HASHCHECK (each after lib+lib) | OK: c1a label map ec12c563, c1a commit-id, 110a expected file 12922642, B1REF_LIST, b1probes-86 and snippets-d-82 manifests, c1a-dev1 hashes 34e9e5f9, c1-compile-1 command file b44ea888 |
| trailers.txt | 46abfaae, the sum the RB-3prep record names. HASHCHECK reads `listed none`: the file was never in the cont list (section 9) |

No by-hand dotnet was run ((xl)(3)). The SDK, 10.0.405, is read from `b1/dev/c2-dev1/logs/machine-before.txt`.

**A first attempt** ran the six (xxxv) first-checks at 01:53:00Z with `B1_LIST_SHA256` not exported. That wrote six
`V13CHECK ... FAIL ... B1_LIST_SHA256-unset` lines (actions-v13.log L2801-2806). Each was the first command of an `&&`
chain, so nothing ran after a FAIL: no second check, no pin-check, no cont-check and no live. The checks were repeated
with the variable set. Since line 2807, actions-v13.log has 0 FAIL, 0 REFUSED and 0 DEPARTURE lines, and lib-v13.sh read
e241fd1c at every check.

**running-stages.txt** was rewritten at 01:53:43Z. Its first column is `RB-5` (= `B1_STAGE`) and its text names
RB-5-2a. The row is quoted whole in the log with its sha256, cd48dce9.

## 2. First cont batch, per (xl)(5) (log 01:54Z)

The batch at 01:54:00Z lists:
- `b1/notes/RB-5a-1a-report.md` 4750ae8e (344 lines);
- `b1/notes/RB-5a-1a-actions.log` 260190f1 (53 lines);
- `b1/notes/RB-5-2a-running-stages-61796f79.txt` 61796f79.

The live `running-stages.txt` had already been rewritten with this stage's row at 01:53:43Z (an order slip: the row came
before the batch). No other recorded copy of state 61796f79 exists. A copy was therefore written from its two lines:
the unchanged header, and `none 2026-12-14T01:36:43Z`, as read at 01:53Z. Its sha256 is exactly
61796f791cbcafa8c803e84019d29476339093d6f45754b00d7f3ebe6ec04438, so it is that state byte for byte. The reading is
recorded in the log line.

Before the batch, cont-check was OK at 4bdcc409 (205). After it, cont-check was OK at **2da3aca7** (208), and HASHCHECK
OK 3 of 3. The backup carries all three files (section 10).

## 3. Candidate o2 (log 01:54Z-02:05Z)

### 3.1 Source

`b1/c2/read` holds a read-only `git archive` of the parent 153e42e8 (139 files): the compiler, the parser,
CompilerTests.cs and the Frontend. `b1/c2/src` was seeded per declared file with `git show 153e42e8:<path>`; each blob id
is equal to the parent's. It was then edited by inline `python3 -I` heredocs (no script file), and each old block was
found exactly once. No worktree file was written.

| Record | sha256 |
|---|---|
| `b1/c2/paths.txt` (10 edited paths) | a119e4cc |
| `b1/c2/deleted.txt` (SyntaxValidation.cs, FastCompiler.EarlyErrors.cs) | 43766a48 |
| `b1/c2/src-sums-o2.txt` (10 entries) | 85337286 |
| `b1/c2/message-2.txt` (25 lines: design-2 lines 254-276, then trailers.txt's two lines by `cat`) | 788e76d9 |
| `b1/c2/design-check-o2.txt` (the check before mk-tree, item by item) | 48c9d8cb |
| `b1/c2/line-ends-o2.txt` (per-file line ends) | f274d6ea |
| `b1/c2/commit-id.txt` (`2<TAB>b0717087...`; written after mk-tree; not listed) | 45c291b2 |

**What the change is** (`b1/c2/o2.diff` c0ed8295, 2431 lines; 12 files, 10 M and 2 D, no mode change; 117 insertions
and 2071 deletions):

- **Deleted whole:** `SyntaxValidation.cs` (1673 lines) and `FastCompiler.EarlyErrors.cs` (139 lines).
- **FastCompiler.cs** (+18 -7):
  - The `ValidateProgram` call and the two comment lines above `forcedStrict` go. 2.2's comment, "Rows EE1, LB1, PN1,
    MR1, DE3 (commit 2)", takes their place, and `forcedStrict` stays.
  - `IsUseStrictDirectiveLiteral` moves beside `HasUseStrictDirective`, with a body byte-equal to SyntaxValidation.cs
    L347-348 (internal becomes private). Its comment names it FF1's read site until commit 3.
  - `functionFactsByOffset` is declared beside `directEvalCalls` and built right after `MapDirectEvalCalls`, from the
    same model.
  - The readers at L679 and L764 (783e5759: L685, L770) change only in the argument. L786's `ParameterNamesContain`
    call is unchanged.
- **Syntax/FastCompiler.ModelFacts.cs** (+60):
  - `MapFunctionFacts(SemanticModel)`: one pass, `TryAdd`; a second function at one offset throws.
  - `FunctionFactsOf(AstFunctionExpression)`: a Dictionary lookup by `function.Start.Span.Offset`; a miss throws.
  - The instance members `HasSimpleParameterList`, `ParameterNamesContain` (ordinal) and `ParameterNamesOf`, with 2.3's
    comment.
- **Declarations/FastCompiler.CreateFunction.cs** (+8 -4):
  - The `ValidateFunctionEarlyErrors` call goes, with a "Row EE1 (commit 2)" comment in its place.
  - L265's parameter names are read from `ParameterNamesOf`.
  - L1024 (L1020 at 783e5759) changes only in the argument.
- **The four Visit\* sites:**
  - VisitIdentifier: the arguments-in-a-field-initialiser throw goes. L489 (L494 at 783e5759) changes only in the
    argument.
  - VisitMemberExpression: the super-property throw goes.
  - VisitCallExpression: the super-call throw goes. The constants and `Capture*` helpers are untouched (2.4).
  - Module.cs: the export throw becomes 2.1's `InvalidOperationException` text, exactly.

  Each deleted throw has a "Row EE1 (commit 2)" comment in its place; Module.cs's reads "Rows EE1 and MR1".
- **VisitBlock.cs L84:** changes only in the argument.
- **DirectEvalSupport.cs** (+12 -221):
  - These go: `Validate`, `ValidateDirectEvalEarlyErrors`, `DirectEvalEarlyErrorValidator`, `IsRestrictedDeclaration`,
    `ContainsRestrictedDeclarator`, the three `ContainsRestrictedBinding` overloads and `IsRestrictedName`.
  - A private `ParseEvalCode` keeps commit 1's request (`EvalRequestFor`, the same arguments), the model-on parse
    (`FastCompiler.ParseProgram`), `ForLoopPreparation.Prepare`, and the catch that turns a FastParseException into a
    SyntaxError. 2.2's comment is above it.
  - `Execute` and `ValidateIndirectEval` call `ParseEvalCode`. The public surface is unchanged.
- **CompilerTests.cs** (+8 -2): design 2.5 exactly, with the date of the candidate read as **2026-12-14** (UTC). Lines
  2894-2912 are `cmp`-equal to design lines 223-243 with the date put in and the diff markers removed
  (`b1/c2/read/design-2.5-new.txt`).

### 3.2 Readings recorded before mk-tree (ruling (xli)(4): a sketch filled in; `design-check-o2.txt`)

No file outside 2.1, no unstated behaviour and no test change beyond 2.5 was found, so the stage did not stop before
mk-tree. These readings are for the code review:

- **R1. What the map holds.** It holds `FunctionNode` and `StaticBlock` facts: the nodes the bridge builds an
  `AstFunctionExpression` of, at `Start(node) = tokens.At(node.Span.Offset)`. `CreateFunction` compiles a class static
  block's function, so a map without it would throw for every static block. The program and field initialisers are left
  out. They have no `AstFunctionExpression`, and the program's offset would collide with a function written first in
  the source.
- **R2. CreateFunction L265.** The strings of `ParameterNamesOf(f)` go into the same `List<StringSpan>` the rest of
  `CreateFunction` reads. `StringSpan` equality and hash are by value.
- **R3. `CollectScalarParameterNames` loses `static`.** It calls the instance `HasSimpleParameterList`. Its signature and
  caller are otherwise unchanged.
- **R4. 109a's `new.target` line** (`if (IsDescribed) rejectNewTarget = !context.InFunction;`) goes with
  `ValidateDirectEvalEarlyErrors`, its only reader. The library's parse reads the request's `InFunction` as before.
- **R5. `ParseEvalCode`'s parameters** are the request's members. The three parameters only the deleted checks read
  (`disallowArgumentsDeclaration`, `lexicalBindings`, `parameterBindings`) are dropped from its two calls.
- **R6. Two comments** name `ParseEvalCode` and the library's parse in place of `Validate`: Execute L192 and
  TryEvaluateInertProgram's parameter doc.
- **Left as found** (their one reader was a deleted call; design-2 names neither): the constructor's
  `var parserOptions = ParserOptions(options);`, `DirectEvalSupport.EvalOptions`, and the constructor comment "before
  validation reads the tree".
- **Retention.** The map holds `FunctionFacts`, as 2.3's sketch types it. Its `Node` keeps the library's function and
  static-block nodes reachable while the compiler lives (deferred bodies). Commit 1's map holds derived values only
  (reading (i); the part J note).

### 3.3 Line ends (`b1/c2/line-ends-o2.txt`)

Every changed line lies in an LF region. Each file's CRLF lines are the same before and after:

| File | CRLF lines |
|---|---|
| FastCompiler.cs | 31 (L55-60, 293-294, 351-364, 580-589 of the parent) |
| CreateFunction.cs | 1 (L153) |
| VisitCallExpression.cs | 98 |
| The other seven | 0 |

The BOMs are kept (FastCompiler.cs, CreateFunction.cs, VisitIdentifier.cs and VisitMemberExpression.cs have one; the
other six do not; the file shows the first three bytes, where `757369` is "usi", no BOM). The final LFs are kept. No
added line carries a CR.

### 3.4 mk-tree and guards (log 02:04:36Z-02:05:33Z)

**The call.** The (xxxv) pairs lib+lib and lib+mk-tree-v13.py came first (and lib again for clean-env). `sha256sum -c`
of `src-sums-o2.txt` gave 10 OK at 02:04:41Z. In the same `&&` chain,
`bash lib-v13.sh clean-env - python3 -I mk-tree-v13.py --repo /home/user/js-sjl155 --parent 153e42e8... --src b1/c2/src --sums b1/c2/src-sums-o2.txt --paths b1/c2/paths.txt --deleted b1/c2/deleted.txt --message b1/c2/message-2.txt`
(absolute paths) returned rc 0 at 02:04:42Z. Output: `b1/c2/mk-tree-o2.txt` e78116a5.

**o2:**
- commit b0717087a6af0a3124cad6d7f59825695991bf35, tree e6817bca893a164faddee41bcb907d462df69a47, one parent
  153e42e8. It is dangling: no branch contains it.
- Its message is `cmp`-equal to `message-2.txt`.
- Each declared blob equals `git hash-object` of its src file.

**Guards.**
- `pathguard-v13.sh` (no `--folder`: the test file is outside the compiler folder, as at 1a): rc 0, "12 changed, 12
  declared (incl. 2 deleted)". Output `pathguard-1.txt` aff8858c.
- `greps-v13.sh` (default folder): rc 0, all five `none`. Output `greps-1.txt` d37857b3.
- `msgcheck-v13.sh`: rc 0, (1)-(5) OK. Output `msgcheck-1.txt` e1302130.

`sjl-15-5` and the worktree stayed at 153e42e8 with 0 lines. Object writes went to the shared store (ruling (xxx)).

## 4. Compile check c2-compile-1 (log 02:05:40Z-02:08Z)

- **The command file.** `b1/c2/compile-1-command.txt` 79aca113 is c1-compile-1's command file with exactly the commit,
  the build folder, the out folder and the label changed (diff in the log). It was listed in the cont batch at 02:05:40Z
  (cont 9f748b9e, 209) and HASHCHECKed OK before use.
- **The run.** After the pairs lib+run-v13.sh and lib+wrap-v13.sh, it ran in the foreground as at c1-compile-1:
  `run-v13.sh c2-compile-1 -- wrap-v13.sh c2-compile-1 b1/c2/compile-1 bash -c "$(cat compile-1-command.txt)"`. The
  exact text is in the LAUNCH line, 02:05:51Z.
- **Gate and run.** gate PASS load1=0.00 at 02:05:51Z; runs.tsv rc=0, wall 115.7 s, maxrss 892 MB.
- **Result:** `c2-compile-1 rcs: Broiler.JavaScript=0 Broiler.JavaScript.Compiler.Tests=0 Broiler.JavaScript.Parser.Tests=0 Broiler.JavaScript.Integration.Tests=0 shutdown=0 warnings=0 errors=0`.
  - Each build output reads 0 Warning(s) and 0 Error(s), and `diagnostics.txt` is empty.
  - `archive.txt`: o2, 14331 files, 1424 MiB.
  - `b1/c2/compile-1/hashes.txt` 3c5435a9, `-c` OK.
  - Watchdog peak 1741 (FLAG, recorded only, (xxviii)).
- Cleanup rc 0 afterwards. The compile check passed at its first taking (1 of up to 6).

## 5. Development snippets: none written (log 02:09:24Z)

The reason is in the v13 scripts. `run-step-v13.sh`'s `run_dev` (L459-466) calls `snippets_check` (L444-450), and its
`before_rb4` (L405-413) stops the run at rc 91 unless the folder's `MANIFEST.sha256` was in a recorded cont list by
RB-4's first `lock ref-* HELD` (89a). `B1_PROBES` is held to the same rule (L465). A folder written now cannot meet it,
so it would end the check at rc 91 and spend a label. Ruling (xli)(2)'s allowance therefore needs a v13 change (section
9).

Risks 1 and 2 were read through the hashed inputs listed before RB-4:
- **s12-function-kinds.js** (27 rows):
  - declarations and expressions;
  - destructured parameters; arrows, simple and non-simple;
  - object methods, rest included; a computed-key method; a getter; setters, simple and destructured;
  - generator and async object methods; a generator declaration; a generator expression with a default;
  - an async declaration; an async arrow;
  - a class constructor; a derived constructor; a class method; a static method with rest; class accessors; a class
    generator method;
  - a field arrow; a default constructor with a field; a nested same-shape function.
- **s12-offset-key.js:** a static block, a field, a computed key, heritage, a generator, a method, a strict function and
  eval code.
- **s12-blockargs.js**, and the 3a, 3b and c3b3 snippets.
- **B-1 probes:**
  - `ff2-*` (12): destructured, default and rest parameters shadowing a body name;
  - `dup-*` (6): among them a duplicate in a sloppy plain function;
  - `blockargs-*` (9): the K14 readers.

## 6. Development check c2-dev1 (log 02:09:35Z-02:17:32Z)

### 6.1 Prediction (written at 02:09:35Z, before the launch)

The prediction followed design-2 section 4:
- devcheck CLEAN: 13 DECISIVE and 47 EXPECT rows EQUAL; the same 11 DIAG answers; B-1 probes 84 MATCH, 0 DIFF and 2
  EQUAL (105a);
- devcmp EQUAL against c1a-dev1 over the same 89 files, with substitutions 1 and 2 only.

### 6.2 Run and readings

- **Launch.** After its pair, `dev-c2-dev1` was launched as c1a-dev1 was: `B1_LABEL=c2-dev1`, `B1_STAGE=RB-5`,
  snippets-d-82, b1probes-86, out `b1/dev/c2-dev1`. The exact text is in the log's LAUNCH line, 02:09:51Z.
  launch-v13.sh's own stdout line was `launched dev-c2-dev1 (detached launcher pid 30199)`.
- **Wait.** One foreground call, `timeout 590 tail --pid=30199 -f /dev/null`, returned rc 0 at 02:14:47Z, then one tail
  of launch-events.log.
- **Run.** gate PASS load1=0.86 at 02:09:51Z; exit rc=0 at 02:14:44Z. runs.tsv: wall 292.9 s, maxrss 818 MB.
  `b1/dev/c2-dev1/hashes.txt` 8c9d8b07 `-c` OK. Build warnings 0; SUMMARY dev stop=0. Watchdog peak 1612 (FLAG,
  recorded).
- **devcheck** (c1a-dev1's exact command with `--commit-id 2`): rc 0, **`Result: CLEAN`**
  (`b1/dev/c2-dev1-devcheck.txt` 795bd3f6).
  - 13 DECISIVE and 47 EXPECT EQUAL; 11 DIAG with c1a's answers.
  - B-1 probes 84 MATCH, 0 DIFF and 2 EQUAL; exception lines 0.
  - Its body equals c1a-dev1's, apart from the head and the two 105a lines' commit id.
- **devcmp** `--this b1/dev/c2-dev1 --earlier b1/dev/c1a-dev1`: rc 1, **`DEVCMP DIFFERENT`**
  (`b1/dev/c2-dev1-devcmp.txt` c168a165).
  - 87 files are EQUAL (substitutions 1 and 2).
  - 2 are DIFFERENT: `probes-bundle/answers.tsv` and `probes-bundle/transcript.txt`.

| Bundle probe (indirect eval code) | c1a-dev1 = `$REF/d` | c2-dev1 |
|---|---|---|
| T112-EE0167-top `__reached = true; class C { m() { return this.#y; } }` | THROWS (template) SyntaxError: Private name is not declared in an enclosing class | true |
| T113-EE0167-nested | the same | function |
| T114-EE0167-called | the same | undefined |
| T117-EE0167-top `__reached = true; this.#x;` | the same | THROWS TypeError: Cannot read private member #x from an object whose class did not declare it |

Nothing else moved: no other bundle probe, no B-1 probe and no snippet. `admit-v13.tsv` admits these four at step d by
message only (`d|probe|<id> glob:THROWS* =MSG`, probe-msgs.tsv:29-31, 34), so each would be a STOP at step d.

### 6.3 Cause (`b1/c2/c2-dev1-reading.txt` 90d85c4d; read-only code)

1. Indirect eval code's validating parse, `DirectEvalSupport.ValidateIndirectEval` (o2 L618-620; 153e42e8 L715-717),
   passes `privateNamesInScope` null. So the request's `InheritedContext.VisiblePrivateNames` is null.
2. The library reads a null list as "the engine keeps the check": `DeclarationsWalk.cs` L275-281
   (`ParseGoal.Eval => request.Context!.VisiblePrivateNames is null ? null : SemanticRows.EA0009`) and
   `InheritedContext.cs` L101-108.
3. Until o2 the engine's check was SyntaxValidation's (153e42e8 L1169-1172 and L1205-1208, the message "Private name is
   not declared in an enclosing class"). `Validate` ran it with the same null list. Commit 2 deletes it (design-2 2.1;
   dispositions row 5).
4. The compile's own request for indirect eval code is null too: `JSGlobal.cs` L132-149 calls
   `PushDirectEvalCompilation()` with no private names, read through `CompileEvalRequestFor` in `FastCompiler.Parse.cs`.
   Both files lie outside 2.1.
5. Two paths do not move. Direct eval code takes the caller model's list (commit 1's map: an empty list where no class
   holds the call). A script or a module checks EE0167 and EE0177 itself.

[inference, not run] At step e the eight test262 `privatename-not-valid-eval-earlyerr-*` files use direct eval (read
from the pinned tar), so they are not reached by this cause. No count was made of indirect-eval private-name files.

## 7. Q-155-70 (drafted; neither asked nor decided)

**Seen before writing:**
- `b1/c2/o2.diff` (c0ed8295); `b1/dev/c2-dev1-devcheck.txt` (795bd3f6) and `c2-dev1-devcmp.txt` (c168a165);
  `b1/c2/c2-dev1-reading.txt`.
- `$REF/d/probes-bundle/answers.tsv` and `b1/dev/c1a-dev1/probes-bundle/answers.tsv`.
- `admit-v13.tsv`'s four `=MSG` rows; the bundle's `probes.tsv` L113-115 and L118.
- At 153e42e8: `DeclarationsWalk.cs` L275-281, `InheritedContext.cs` L101-108 and L153-160, SyntaxValidation.cs
  L1169-1208, `DirectEvalSupport.cs` L715-775, `JSGlobal.cs` L120-150, `JSContext.cs` L2749-2790, and
  `SyntaxMessages.cs` L118 (`class.private-name.undeclared` => "Private field '{0}' must be declared in an enclosing
  class").
- design-2 2.1, 2.2, 4 and 4.1; code-map-1-2.md F-5 and D-5; spec-v13.md 5.2; rulings (xxxii), (xxxiii) and (xli).

**Question.** Commit 2's candidate deletes SyntaxValidation. In indirect eval code, an undeclared private name
(`this.#x`) was refused only by that check: both of indirect eval's requests give the library a null list of visible
private names, which the library reads as "the engine keeps the check" (EA0009). So four bundle probes (T112, T113,
T114, T117) now accept code the specification refuses (AllPrivateIdentifiersValid with an empty list). Design-2 predicts
them unmoved, and the hashed list admits a message move only. How should commit 2 proceed?

**Options:**

1. **"Amend design-2: indirect eval code passes the empty list (Recommended)".**
   - **The amendment.** A dated amendment to design-2 (2.1's DirectEvalSupport row, 4 step d, 4.1), written before the
     next development check, says that `ValidateIndirectEval` passes the empty list of visible private names. Indirect
     eval code is global code that no class holds: PN1's "an empty list where no class holds the call", as commit 1 gave
     its caller records (V046). The library then refuses EA0009 at the validating parse, before the compile.
   - **The code.** One argument in one declared file. No file outside 2.1. The compile's null list (JSGlobal.cs,
     JSContext.cs) is not reached for these inputs and stays as it is.
   - **The predicted answers** [inference from SyntaxMessages.cs L118; not run]: `THROWS (template) SyntaxError:
     Private field '#y' must be declared in an enclosing class` (T117: `'#x'`).
     - Against the reference this is a message move, admitted by the four `=MSG` rows.
     - Against commit 1a it is a move, which 98a allows only with an allow-file row. So the amendment adds four
       `d|probe|<id>` rows to 4.1, each from the compiler's message to the library's.
   - **The next development check.** The amendment also names how c2-dev2's devcmp is read: different from c1a-dev1 in
     exactly these four answers (answers.tsv and transcript.txt), as predicted. Any other difference stops.
   - **The work.** The review's fixer remakes the object under new paths, then takes c2-compile-2 and c2-dev2 (2 of 3
     development checks are left).
   - **Cost:** one dated text and four allow rows; about 2 + 5 minutes of locked runs. These four answers' messages
     move against the reference (admitted).
2. **"Keep the engine's check for indirect eval code".**
   - A narrow EA0009 check of the compiler's own would stay for indirect eval code. Its message would stay, and nothing
     would move against 1a.
   - It departs from dispositions row 5 ("SyntaxValidation, the type, whole") and keeps an engine early-error check that
     the deletion list removes. A design and deletion-list change.
3. **"Admit the acceptance".**
   - The four moves are admitted by row, refused to accepted.
   - The engine would then accept code the specification refuses: a regression against the edition, the reference and
     node. Not recommended.
4. **"Hold commit 2".**
   - Design-2's eval-code coverage is re-derived on paper first. Every check the library leaves to the engine on a null
     context member (`VisiblePrivateNames`, `CallerScopes`) would be listed against the checks commit 2 deletes before
     any remake.
   - Slower; it may find nothing beyond this case.

**Blocks:** RB-5-2a's code review and fixer, RB-5-2b (allow file, seven gated steps, commit 2), the merge and R1 (RB-5-3),
3a and everything after. o2, `b1/c2/src` and the worktree are kept as they are.

## 8. Cont batches of this stage

| Batch | Contents | cont list after |
|---|---|---|
| 01:54:00Z | (xl)(5)'s three records (section 2) | 2da3aca7 (208) |
| 02:05:40Z | `b1/c2/compile-1-command.txt` 79aca113 | 9f748b9e (209) |
| 02:18:26Z | 14 close records (below) | **97b31f63** (223) |

The 02:18:26Z batch lists:
- c2-compile-1's and c2-dev1's `hashes.txt`;
- devcheck, devcmp and the reading;
- `mk-tree-o2.txt`, `o2.diff` and `src-sums-o2.txt`;
- the three guard outputs;
- `design-check-o2.txt` and `line-ends-o2.txt`;
- this stage's pin-check output.

HASHCHECK was OK for each file, after its own pair lib+lib. Not listed: `b1/c2/src`, `paths.txt`, `deleted.txt`,
`message-2.txt` and `commit-id.txt` (a review fixer may revise them; RB-5-2b lists the final ones), and this log and
report.

## 9. For the session (procedure points, not owner points)

1. **Ruling (xli)(2) cannot be used under the list 424423fb** (section 5): `before_rb4` refuses any development snippet
   folder not listed by RB-4's first HELD. A v13 change is needed if development snippets are wanted later (and for 3a's
   and 3b's development checks).
2. **The six V13CHECK FAIL lines** at 01:53:00Z (`B1_LIST_SHA256` unset; actions-v13.log L2801-2806) ran nothing after
   them. Whether they are a departure of the stage is the session's to decide.
3. **The running-stages row** was written before the first cont batch, and the batch lists a byte-identical copy of
   state 61796f79 (section 2).
4. **trailers.txt** (46abfaae) has never been in the cont list. It was read as at commits 1 and 1a.
5. **The code review** should read readings R1-R6, the dead code left as found, and the retention point of section 3.2.
6. **Log corrections**, appended, with no line rewritten:
   - the end line of c2-compile-1 said its LAUNCH was at "02:05:4xZ"; it was 02:05:51Z;
   - `snippets_check` is L444-450, not L443-449.
7. **No DEPARTURE line was needed or written.** The compile check is ruling (xli)(1)'s; launches, waits and cleanups are
   as (xl)(3) gives them.
