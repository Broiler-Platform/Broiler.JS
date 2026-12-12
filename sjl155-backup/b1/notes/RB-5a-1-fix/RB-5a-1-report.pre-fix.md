# SJL-15.5 B-1 redo, stage RB-5a, commit 1: implementer's report (2026-12-12)

**Result: STOP at Q-155-39 (spec 5.1): the development check of commit 1 is NOT CLEAN after the third check.**
The cause is four expected rows of the development checks' expected file. All 82 snippet outputs are byte-equal to the
reference's, so these four rows give the same answers at the reference (783e5759).

What was and was not done:
- Commit 1 is implemented and compiles with 0 warnings. All 86 B-1 probes pass (84 MATCH and 2 EQUAL under 105a).
- No `commit-id.txt` was written, and no gated step a to e was launched.
- No commit was made, and `sjl-15-5` is still at `783e5759`. There was no commit-candidate, no bundle and no backup push.
- `running-stages.txt` reads `none`.
- The question is drafted below as **Q-155-66**.

Every figure below is taken from the file named beside it. The log is `b1/notes/RB-5a-1-actions.log`; all paths are relative to `s155/` unless they are absolute.

## 1. Re-entry checks (log, 17:23:27Z)
| Item | Value |
|---|---|
| broiler.js | HEAD 18345e2b, branch main, porcelain 0, one worktree. 783e5759 is present. |
| Broiler.VM | 731c0afc, porcelain 0 |
| v13 list | sha256 8c9058dd (= B1_LIST_SHA256), `-c` OK, 26 entries |
| V13CHECK | lib, config, launch, procs: rc 0 |
| pin-check | rc 0. The $REF MANIFEST and all seven hashes.txt are PIN OK. |
| $REF/MANIFEST.sha256 | sha256 93158930…, `-c` OK |
| cont list | cont-check OK at db073dc1 (123 entries) |
| gate and processes | `live` empty; gated.txt `none 16:05:11Z`; running-stages `none`; load 0.00 |
| disk | /home/user 51997 MiB free; /dev/shm 16088 MiB free |

The stage row was then written to running-stages:
- 17:23:44Z, first form.
- Its first column was corrected to `RB-5a`, the stage name prestart matches.

## 2. Worktree and branch
`git -C /home/user/broiler.js worktree add -b sjl-15-5 /home/user/js-sjl155 783e5759…` (97a).
- HEAD 783e5759, porcelain 0.
- The main checkout is unchanged: 18345e2b, porcelain 0.
- The worktree is kept, clean (`status --porcelain --ignored` gives 0 lines), for the resumed stage.

## 3. Commit 1 as implemented (design-1-1c 3.1 to 3.7)
The source folder is `b1/c1/src`.
- Declared paths: `b1/c1/paths.txt`, 18 paths, exactly 3.1's table. `deleted.txt` is empty.
- Diff: `b1/c1/o1.diff` (f5fb0258), 18 files, 1047 insertions and 324 deletions.

What each part does:
- **Parser/SharedSyntax/** (new, 96a):
  - `SyntaxRequests` is the request builder: goal, forced strictness, top-level await, `InheritedContext?`, function kind, RetainTokens and **BuildSemanticModel**.
  - `SyntaxMessages` is the moved table, plus the three texts of 3.6:
    - EA0007/EA0008: `Identifier '{0}' has already been declared`
    - EE0171: `Export '{0}' is not defined in module`
    - EE0021: `Too many strings in a template literal`
    - The library passes the name as the argument for EA0007 and EE0171 (DeclarationsWalk).
  - `SyntaxRegularExpressions` is the validator, its body unchanged.
  - `SyntaxThread` holds the parse-thread hop and the refusal at its place.
- **Bridge/**:
  - `BridgeMessages` and `BridgeRegularExpressions` forward to the moved homes.
  - `SharedSyntaxBridge.Request` keeps its signature and maps onto `SyntaxRequests`.
  - `BridgeRequest` gains `BuildSemanticModel`, off by default.
- **FastParser.cs**:
  - `ParseProgram()` and `ParseModule(…, options)` set the flag.
  - `RequestFor` stays model-off, for the token chains.
  - `FirstStatementFrom` stays model-off.
- **Compiler**:
  - The csproj gains a ProjectReference to the Frontend (PR-155-12).
  - `Syntax/FastCompiler.Parse.cs` holds `ParseProgram`: SyntaxParser.Parse with the model on, on the parse thread, the refusal at its place, and the tree built through BridgeTreeBuilder. It also holds `EvalRequestFor`, the one eval-request builder (F-4).
  - `Syntax/FastCompiler.ModelFacts.cs` holds `MapDirectEvalCalls`:
    - One pass over DirectEvalCalls, with one offset-ordered sweep over Functions.
    - The holders are the code spans of section 3.3, the computed key excluded.
    - Flags come from the innermost non-arrow holder, from eval code's own request, or are top-level.
    - Private names come from ScopeOf/ParentOf ClassBody environments, skipping the class's own heritage, then the request's own names. The list is empty where no class holds the call.
    - Records come from CallerScopesOf.
    - The key is the unwrapped identifier's offset. A duplicate key or a miss throws InvalidOperationException.
  - `Syntax/EvalContextEncoding.cs` holds the encoding:
    - Each record is written `c:`/`b:` followed by its names, comma-joined.
    - Flags: bit 4 means "described", bits 0 to 3 are the four flags, and the top level is 16.
  - `FastCompiler.cs`:
    - The constructor parses itself and keeps only the map; the model is dropped (reading (i)).
    - `BridgeRequestFor` is removed.
  - `DirectEvalSupport.cs`:
    - New public `Execute` overload with `string[] callerScopes, int inheritedContext` before `tailCall`. The older overloads forward with null and 0.
    - `Validate` parses through `FastCompiler.ParseProgram` with the model on.
    - `ValidateIndirectEval` passes an empty list and the top-level context.
    - The records and flags are held around the compile only.
  - `VisitCallExpression.cs`:
    - The reflected method takes the new parameter list.
    - The branch reads the map entry by the callee identifier's offset and emits the records, the flags and the model's private names.
    - `CaptureDirectEvalPrivateNames` is kept but no longer called.
- **Engine/JSContext.cs**:
  - `CompileDirectEvalCodeAt(depth, strict, callerScopes, inheritedContext)` holds the records and flags around the compile.
  - New internal `EvaluateIndirectEvalCode`, which shares `Eval`'s body through a private core and holds the empty list and the top-level flags (16) around its compile alone.
  - No second `Eval` overload.
- **Globals/JSGlobal.cs**: the indirect eval calls `EvaluateIndirectEvalCode`.
- **Message**: `b1/c1/message-1.txt` (44908c7a) is design 5.1's body with trailers.txt's two lines (46abfaae) appended.

**One implementation reading for the session (not in the design's words; drafted, not decided).** In `Validate`, when the call passes a *described* context, the compiler's own eval check of `new.target` reads `rejectNewTarget = !context.InFunction`. That is the request's flag, so the library's check and the compiler's check read one flag. The other three flags passed to that check are unchanged.
- Why: in indirect eval code the compiled call's `rejectNewTarget` comes from context state that does not describe the call. Without this change, the compiler's own check would still refuse the five `ff6-*-newtarget` probes that 108a and design 8.1 expect to MATCH from commit 1.
- Measured: with the change, all nine 108a probes MATCH in each development check.
- Alternative not taken: leave the check on the passed flag. Those five probes would then DIFF at step d, a Q-155-7 stop.
- Section 3.3's "[S] only the request reads the model's flags" is read here as concerning the emitted constants and their run-time uses; the constants are unchanged.

## 4. Departures and procedure points
- **DEPARTURE (actions-v13.log, event 17:43:03Z), written before the launch:** a by-hand compile check `c1-compile-1` of development object o1.
  - It ran through `run-v13.sh` and `wrap-v13.sh` (v13's lock and gate), like smoke-3. Its command file `b1/c1/compile-1-command.txt` (b44ea888) was listed in the cont list (batch 17:42:12Z) and HASHCHECKed OK before use.
  - It built Broiler.JavaScript and the three step-c test projects, in dotnet-env.
  - Result:
    - run rc 0, wall 107.8 s (runs.tsv); gate PASS load1=0.46 (gate.log 17:43:04Z).
    - Each build shows 0 Warning(s) and 0 Error(s), and `diagnostics.txt` is empty.
    - `b1/c1/compile-1/hashes.txt` 7c142cf0, `-c` OK.
    - Cleanup ran after it.
  - Alternative not taken: let development check 1's build find compile errors.
- The development object was made by `mk-tree-v13.py`: V13CHECK OK, sums `b1/c1/src-sums-o1.txt` 18 OK.
  - The result is **o1 = b5e6096cef83e0429d0048ac8281abc8a9d6b62d**, tree d5a9b28d, parent 783e5759.
  - It is dangling; no ref names it.
  - Reading: this writes objects into the shared object store, as v13's mk-tree procedure does. Only the `worktree add` touched the main `.git` refs and admin data.
- Cont batch 17:51Z listed the development checks' expected file `b1probes/snippets-1-2/expected.tsv` (24a74b51, design 8.1 d) before devcheck read it. It was HASHCHECKed OK at each devcheck.
- **Allow file:** none. Design 8.4 says commit 1 has none (A3_PREV=ref). None was needed, because no gated step ran.
- One by-hand detail: a busy-wait of a few seconds before the compile launch, to let the DEPARTURE event time pass. It ran in the session's shell before the lock.

## 5. Development checks (o1; B1_DEV_SNIPPETS snippets-d-82, B1_PROBES b1probes-86)
devcheck ran with 105a's options: `--b1ref-list … --b1ref-order '1 1a 1b 1c 2 3a 3b 3c 3d 3e 3f 3g' --b1ref-probes 'ff2-arrow-destructured blockargs-arrow-non-simple-after' --commit-id 1 --ref $REF/d`, `--expected b1probes/snippets-1-2/expected.tsv`.

| Check | launch / exit (launch-events.log) | run | devcheck | devcmp |
|---|---|---|---|---|
| dev-c1-dev1 | 17:45:32Z / 17:50:59Z rc 0 | build warnings 0 | NOT CLEAN (c1-dev1-devcheck.txt 5d5f998f) | — |
| dev-c1-dev2 | 17:52:41Z / 17:57:09Z rc 0 | same | NOT CLEAN, same rows | EQUAL vs dev1 |
| dev-c1-dev3 | 17:57:45Z / 18:02:01Z rc 0 | same | NOT CLEAN, same rows (c1-dev3-devcheck.txt) | EQUAL vs dev2 |

The same results held in all three checks:
- **B-1 probes:** 84 MATCH, 0 DIFF, and 2 EQUAL to the reference (105a), giving "b1 probes required: 86 … OK". The nine 108a probes all MATCH.
- **Exceptions and warnings:** exception lines 0; build warnings 0.
- **NOT EQUAL rows:**
  - DECISIVE `fk-arrow-non-simple`: expected 1,number, read undefined,undefined
  - EXPECT `fk-arrow-simple`: expected 1,number, read undefined,undefined
  - EXPECT `ba-arrow-non-simple-after`: expected function|fn, read THROWS TypeError
  - EXPECT `es-parameter-against-var`: expected 4, read 1
- **Snippets against the reference (script comparison):** all 82 snippet outputs of dev-c1-dev1 are byte-equal to `$REF/d/snippets/*`, with 0 differing. Each NOT EQUAL row is therefore the reference's own answer: a base-engine answer that commit 1's design does not move. Design 8.1 d says no row besides the dropped `fk-closure-in-default` would fail; these four do.
- **Recorded for step d, not judged:** 113 of the 171 bundle probes differ from `$REF/d`. 107 T probes now read `THROWS (template) SyntaxError …` (57 from a value, 50 from another THROWS). The other six are V036, V046, V047, V050, V052 and V053 (messages; V046 `undefined` → `THROWS SyntaxError: Identifier 'x' has already been declared`). Whether the hashed list admits each of these is step d's check-step; it was not run.

The two later checks used the same object, unchanged. No change inside commit 1's declared paths and design moves these four rows: they are arrow Annex-B block functions, the snippet twin of 105a's `blockargs-arrow-non-simple-after`, and an eval `var` over a simple parameter. I took them only to reach spec 5.1's third check. Each was cleaned up after (logged).

## 6. Question drafted: Q-155-66 (NEXT_Q; Q-155-39's family). Not asked, not decided.

**Seen before writing:**
- Design-1-1c 8.1 d.
- `b1probes/snippets-1-2/expected.tsv` (RB-1b, 24a74b51).
- The three devcheck files and the two devcmp files.
- The byte comparison of all 82 snippet outputs with `$REF/d/snippets`.
- 105a and its list.
- Spec 5.1.

**Question:** RB-5a's commit 1 stopped after three development checks of one object, each NOT CLEAN on the same four expected rows:
- `fk-arrow-non-simple`, which is DECISIVE
- `fk-arrow-simple`
- `ba-arrow-non-simple-after`
- `es-parameter-against-var`

The engine at the reference gives the same answers as the commit, since every snippet output equals the reference's. Everything else is clean:
- All 86 B-1 probes pass, the nine 108a probes MATCH, and 105a's two probes are EQUAL.
- The build has 0 warnings.
- The compile check passed.

The design says no row besides the dropped `fk-closure-in-default` would fail the development checks of commits 1 and 2. How should commit 1 proceed?

**Options:**
1. **"Record them as reference answers (Recommended)".**
   - A dated text, written before the next development check, marks the four rows DIAG (recorded, never deciding) for commits 1 to 2, as RB-1b's fixer did for `fk-closure-in-default`. They are base-engine answers equal to the reference; `ba-arrow-non-simple-after` is the snippet twin of 105a's probe.
   - It comes with a corrected expected file under a new path, listed in the cont list.
   - RB-5a then retakes development check 1 on the same object o1 and, if clean, takes the seven gated steps.
   - No v13 change. The step-d snippet rows still compare with the reference, all equal so far.
2. **"Read them against the reference, as 105a".**
   - A v13 change: devcheck compares these four rows with `$REF/d`'s snippet answers until the commit that moves them.
   - It needs a new list, a self-test and a dated text before the retake. Slower, but mechanical.
3. **"Hold commit 1".**
   - RB-5a stays stopped until the four rows' basis is re-derived on paper (which commit moves each). Then decide.

**Blocks:** commit 1's gated steps and its commit; commit 1a and everything after. o1 and the worktree are kept as they are.

**Also for the session (drafted, not decided):**
- **(a)** The `new.target` reading of section 3.
- **(b)** The compile-check DEPARTURE of section 4.
- **(c)** mk-tree's object writes to the shared object store, against the brief's "only write to the main checkout's .git".
- **(d)** No backup was pushed. No commit was made, and (4) of the brief allows a push only after the seven steps. The stage's new records are not backed up: `b1/c1/*`, `b1/dev/c1-dev*`, this report and the log. The alternative was a records-only backup under 87a's "every stage close".

## 7. Final state (log 18:02:48Z)
| Item | State |
|---|---|
| running-stages.txt | `none 2026-12-12T18:02:48Z` |
| gated.txt | `none 2026-12-12T18:02:01Z` |
| live and processes | `live` empty; no dotnet, MSBuild, node, npm or flock process |
| build and suite | `/home/user/js-sjl155-build` and `/dev/shm/js-sjl155-suite` absent |
| /tmp and telemetry | /tmp NuGet* entries 0; TelemetryStorageService entries 0 |
| disk | /home/user 50567 MiB free |
| main checkout | HEAD 18345e2b, porcelain 0 |
| worktree | `/home/user/js-sjl155` [sjl-15-5] at 783e5759, clean |
| cont list | 125 entries. The two batches of this stage are 17:42:12Z (compile-1-command.txt) and 17:51Z (expected.tsv). |

There was no push, no PR and no CI. No working file of /home/user/broiler.js was edited, and no environment value was printed or written.
