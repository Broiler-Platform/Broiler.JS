# SJL-15.5 B-1 redo, RB-9c: the dated remake text for commit 3b's o3b-r2. Dated 2026-12-15

Written 2026-12-15 (paper; started 06:02:58Z by `date -u`) under session rulings (lxii) and (lxiii) and owner answers
126a and 127a (records `common-rules-1118-reconstructed.md` 7b2000e0, L1090-L1096 read verbatim). **Paper only.**
Nothing was built, run, launched or committed: no dotnet, node, v13 call, mk-tree or check; `config-v13.sh` was not
read; git was used read-only with `GIT_OPTIONAL_LOCKS=0` (`git show`, `git grep`, `git diff --stat`, `git rev-parse`,
`git status --porcelain`, `git log -1`, `git cat-file -t`, `git ls-tree`). Writes: only under `s155/rb9c` and the stage
log `b1/notes/RB-9c-actions.log`.

**Standing.** This text governs over correction-1 (0b6ca328) to correction-4 (62aa75db) where it differs; design-3b
(b78c9cae) and its amendment (65d67383) are not edited. It changes no design requirement beyond (lxii) and (lxiii).

**Result in one line.** Items 1-3 (SI-1, (lxiii), SI-5/SI-9/SI-10) fit the six declared paths and move no designed row
and none of the 25 gated plan sites [inference, not run]; o3b-r2's three changed files are drafted byte for byte in
`rb9c/draft-src`. **Item 4 cannot run as (lxii) ruled it:** the v13 development check refuses any snippet folder whose
manifest was not listed by RB-4's first HELD (`run-step-v13.sh` L405-413, L459-466; answer 89a), so the four new
DIAG rows cannot reach c3b-dev2 under B1_LIST_SHA256 4fc1838b. That is outside the six paths: **stop**, with
**Q-155-93** drafted in section 10. It blocks c3b-dev2's form (and so RB-10), not o3b-r2's code, its mk-tree,
c3b-compile-2 or c3b-modules-1.

Tags: [code] read in the files named; [records] read in a record; [inference] not shown by code or record; [S] this
text's choice inside the ruling.

## 1. Inputs read (all read-only)

| Item | Where | sha256 (8) |
|---|---|---|
| Records ((xl)-(lxiii), RB-9/RB-9b records, 126a, 127a; answers 74a, 79a, 82a, 83a, 90a, 94a, 98a, 101a, 114a, 118a-125a) | `common-rules-1118-reconstructed.md` | 7b2000e0 |
| Plan | `plan.md` | efa552d7 |
| design-3b; amendment; correction-1 | `rb2c/design-3b.md`; `rb8/` | b78c9cae; 65d67383; 0b6ca328 |
| corrections 2, 3, 4 | `rb8b/` | c3ce5699, 3480d9ca, 62aa75db |
| RB-9 report (10.2 SI-1..SI-11) and log | `b1/notes/RB-9-report.md`, `RB-9-actions.log` | d5a8386d, 86977d11 |
| RB-9b diagnosis (SI-3, SI-8's routes) | `rb9b/diagnosis-3b17-2026-12-15.md` | 8a17c8e4 |
| Review texts | `rb9-wf-output.md`, `rb9b-wf-output.md` | d352ad83, 814a498a |
| o3b records | `b1/c3b/` (src-sums-o3b, design-check-o3b.md 08d58a53, o3b.diff a7236d5a, message-3b.txt 7e558367, compile-1-command.txt, expected-snippets-3b-dev.tsv 43e835d5) | as named |
| c3b-dev1 | `b1/dev/c3b-dev1-devcheck.txt` 3bb3dcf1, `-devcmp-c3a-dev3.txt` 23af720e, `c3b-dev1/snippets/3b-17-*.out.txt` | as named |
| SP-25 scan | `rb8b/scan-sp25/scan-output.txt` (HITS 25) | b630456b |
| v13 tools (read, not run) | `v13/scripts/devcheck-v13.py`, `devcmp-v13.py`, `run-step-v13.sh` L220-253, L405-466, `prestart-v13.sh` L100-116, `greps-v13.sh` L18-25, `spec-v13.md` L684-704 | in the v13 list |
| o3b's six blobs, R2's four engine/compiler files (copies made here, 0444) | `rb9c/read/` with `SHA256SUMS` | see MANIFEST |
| Worktree | `/home/user/js-sjl155` HEAD 52425115 (= R2), `status --porcelain` 0 lines | |
| o3b | commit 6c3c48ac (parent R2, tree 4b3d419f; `git diff --stat` R2..o3b: the six paths, +777/-28) | |

`rb9c/read/o3b-*.cs` equal `b1/c3b/src-sums-o3b.txt` in all six sums [code]. Line numbers below are o3b's unless
marked R2 (the engine and compiler files outside the six paths are equal at R2 and o3b).

## 2. Item 1 (SI-1): the plan store's order in bodies with a state machine

### 2.1 The design text it implements

- Correction-1 1.2 item 1: "the store follows every argument's evaluation, and the `Call` node, and the IL generator's
  tail-call re-emit of it ... keep their shape."
- Ruling (lxii): "SI-1 taken as a fix inside correction-1 1.2 item 1 (spill code-running operands to temps ahead of the
  store where scope.Top.Generator != null)".
- RB-9 report 10.2 SI-1, as recommended: "every operand that can run code before the store (paramArray, and evalCallee
  where it is not the probe's temp) is assigned, in its present order, to a temp of one Block ahead of the Call. The
  Call's operands are then the temps and the store stays the last argument's Block ... Bodies with no state machine
  keep o3b's form unchanged."

### 2.2 Verified against R2 and o3b [code]

- **The hazard.** `FlattenBlocks.VisitCall` (R2 L96-149): `HoistOperand` (L110-136) returns an operand that is no Block
  unchanged (L114-115), and lifts a Block's statements into `list` ahead of the call (L117-133); the target, then each
  argument in order (L138-142). o3b's call (L279) has the store as its last argument's Block (L266-271) and
  `paramArray` (L149) inline, so after the rewrite the store runs, then the Call evaluates `paramArray`: an argument
  that runs a direct eval (`eval(g())`) makes g's `Execute` take this call's plan (correction-1 1.1's hazard).
- **Where the rewrite runs.** `GeneratorRewriter.Rewrite` is applied to a generator's body and an async function's body
  (R2 CreateFunction.cs L521-540) and to a module or top-level-await program (R2 FastCompiler.cs L401, L413-415). A
  nested lambda is not entered (`FlattenBlocks.VisitLambda`, R2 L12).
- **The test.** `scope.Top.Generator` is set for a generator or async function (R2 FastFunctionScope.cs L572-585) and
  copied by every block scope (L649); it is the test the member-call branch asks first (o3b L403, remarks L379-402,
  MayHoist L653-683).
- **A finding for the session (R9c-r1).** R2 FastFunctionScope.cs L581 reads `if (fx?.Async ?? true)`: a scope made
  with no function (`fx` null) always gets a `Generator`. So every program root (Script, eval code: o3b FastCompiler.cs
  L233) and a class's implicit-constructor scope (R2 CreateClass.cs L718) answer `scope.Top.Generator != null` too,
  although no generator rewrite runs on a Script or on eval code (only on a module or a top-level-await program). The
  ruled test therefore also takes the new form at eval code's own pass-on sites. There the form keeps the order
  o3b already has (nothing hoists), so no answer changes [inference]; the cost is two locals and a Block around the
  Call, the same shape the probe form (L285-288) already gives. This text keeps the ruled test (as L403 does);
  section 9 SP-R9c-1 states the alternative.
- **Which operands can run code before the store** [code, o3b L149-L279]: `paramArray` (an `ArgumentsBuilder.New`
  whose arguments are user code) and `evalCallee` when it is `ResolveIdentifier("eval")` (L146, a global accessor can
  run code) or the walk's binding (L120). The other operands are constants, parameter or variable reads, `NewArrayInit`s
  of variables or constant names (L150-154, L247-248, L781-890), `scope.Top.ThisExpression` (L232; a TDZ-checked `this`
  only arises in class code, which is strict, so no `with` and no plan there) and `directEvalNewTarget` (L253); none
  runs user code or a direct eval. The probe's temp (L142) is assigned by the probe Block (L285-288), which already runs
  ahead of the Call.
- **Yield and await in the arguments** are already safe: the code-soundness review found that MethodRewriter spills
  every argument in order before FlattenBlocks runs (`rb9-wf-output.md`, the review's notes) [records].

### 2.3 The exact change (o3b VisitCallExpression.cs, `VisitCallExpression(AstExpression, ...)`, eval branch)

Draft bytes: `rb9c/draft-src/.../Expressions/FastCompiler.VisitCallExpression.cs` 75e92b58 (991 lines; CRLF lines 98,
as o3b; every new line LF like its neighbours). Draft line numbers in brackets.

1. **L264-277 [draft L277-294]:** a flag `var handsOverPlan = false;` after `inheritedContextArgument`; each of the two
   branches (store L266-271, pass-on L272-277) sets it to `true` after wrapping the argument. (The pass-on condition
   also changes: item 3, SI-9.)
2. **New, after the pass-on branch [draft L296-321]:** a comment naming correction-1 1.2 item 1 and this text's item 1,
   then:

   ```csharp
   BParameterExpression argumentsLocal = null;
   BParameterExpression calleeLocal = null;
   BExpression spilledArguments = null;
   BExpression spilledCallee = null;
   if (handsOverPlan && scope.Top.Generator != null)
   {
       argumentsLocal = BExpression.Parameter(paramArray.Type, "#evalArgs");
       spilledArguments = BExpression.Assign(argumentsLocal, paramArray);
       paramArray = argumentsLocal;
       if (evalCalleeProbe == null)
       {
           calleeLocal = BExpression.Parameter(evalCallee.Type, "#evalCallee");
           spilledCallee = BExpression.Assign(calleeLocal, evalCallee);
           evalCallee = calleeLocal;
       }
   }
   ```

3. **L279 [draft L323]:** the `BExpression.Call(null, DirectEvalMethod, paramArray, evalCallee, ...)` line is unchanged
   in text; it now reads the locals where the spill applies.
4. **L280-288 [draft L324-357]:** o3b's two returns are kept verbatim inside `if (argumentsLocal == null) { ... }`; after
   it, the spill form: `spillLocals` / `spillBody` (`Sequence<BParameterExpression>` / `Sequence<BExpression>`); with a
   probe, the two temps are disposed and declared and the probe goes first (as at L283-288); then `#evalArgs` and its
   assignment; then `#evalCallee` and its assignment where made; then the Call;
   `return BExpression.Block(spillLocals, spillBody);` (the overload InvokeChainBoundaryCall uses, L650).

Locals, not pooled temps: a local of the call's own Block cannot be handed to a nested call (L379-389, L432-434,
L602-603). `paramArray.Type` is the `Arguments` readonly struct (Runtime Arguments.cs L18); FlattenBlocks itself makes
`Parameter(e.Type)` locals for any hoisted Block operand (R2 L118), so an `Arguments` local in a generator body is a
shape the rewrite already handles [inference; c3b-compile-2 shows only that it compiles].

**Order after the rewrite** [inference from R2 FlattenBlocks L17-18, L35-45, L96-171]: the probe (where made), the
argument list into `#evalArgs`, the callee into `#evalCallee`, then the store (the last argument's Block, lifted by
VisitCall), then the Call reading the locals. In bodies with no state machine nothing changes: the tree is o3b's node
for node, because the spill branch is not entered and o3b's statements run unchanged.

### 2.4 Predicted effect [inference, not run]

- **Designed rows:** none sits in a generator or async body (3b-02 L5, 3b-14 L4, 3b-04/05/13/16 and 3a-22 are plain
  functions or a plain arrow; the snippet texts read), so each keeps o3b's tree: 3b-02 `true:fn`, 3b-08 `number`
  (no `with`, no plan), 3b-14 `number`, 3b-10 `6:function:true:function:function`, 3b-17 at c3b-dev1's TypeError exit 1
  (126a; no plan, no pass-on: RB-9b section 2 step 4), c3b3-01 `function:2:2`, c3b3-04 `2:2`, c3b3-09 `2:2:1` (Script
  level, no `with`; a Script compile has no pass-on, `evalArgumentsPlan` null, o3b FastCompiler.cs L105-107).
- **The 25 gated plan sites** (`scan-output.txt` L5-L29, all `owner=fn`, count 1): in a body with no state machine
  their tree is o3b's. Whether any sits in a generator or async body is not read site by site; if one does, it takes
  the spill form, and since each site's argument is a literal or an identifier (the scan's last column), no direct
  eval runs between the store and the call in either form, so its answer is unmoved.
- **Eval code's pass-on sites** (any gated eval program that calls `eval` at its top level with no With entry): the
  spill form by R9c-r1, order unchanged, answers unmoved.
- **SI-1(b)'s shape** (`3bd-01`, section 5): `object` (the edition's) where o3b gives `number` (RB-9 report 10.2).

## 3. Item 2 ((lxiii)): the owner's `arguments` binding where a plan is built

### 3.1 The design text it implements

- design-3b 3.4 item 3: the plan's run-time half consults "only those with objects ..., then the function's `arguments`
  binding".
- Ruling (lxiii), verbatim: "in VisitCallExpression.cs, the plan count is computed before the captured bindings and
  MaterializeArgumentsBinding() is called on the owner where it is above 0, covering all three routes, with eval code's
  reads and writes of arguments in those shapes reaching the owner's binding (toward the edition); predicted: no
  designed row and none of the 25 gated plan sites moves".

### 3.2 Verified against o3b [code]

- **Order at o3b.** `capturedBindings` is built at L151 (`CaptureDirectEvalBindings`, L781-788, `GetVisibleVariables`),
  the count at L265: a binding made after L151 is not in the overlay.
- **MaterializeArgumentsBinding** (VisitIdentifier.cs L612-661): works on `scope.Top.RootScope` (L619); returns the
  binding where `TryGetOwnVariable("arguments")` finds one (L621-623); otherwise makes it with `CreateVariable` (L660):
  mapped only for sloppy code with a simple parameter list (L626-657), else `JSArgumentsBuilder.New` of the root's
  Arguments (L625).
- **`scope.Top.RootScope` is the owner's root where the count is above 0.** InheritedArgumentsPlanWithCount walks from
  `scope.Top` while `s != s.RootScope` (L729-746) and takes the owner from the scope at the walk's end (L748). Block
  scopes copy their parent's `RootScope` (R2 FastFunctionScope.cs L641); an arrow's scope takes the enclosing root
  (CreateFunction.cs L117, L124; FastFunctionScope.cs L562); a non-arrow function is its own root (L562). So the walk
  ends at `scope.Top.RootScope`, and the count is above 0 only where that root has a non-null `Function` (L748-749).
- **Why the three routes have no binding at the call.** CreateFunction.cs makes the binding at L419-422 only when
  ParametersContainDirectEval (VisitIdentifier.cs L162-178) or BodyContainsDirectEval (L187-195) finds the eval, and
  only after the parameter list is compiled (L354-395, `VisitExpression(v.Init)` at L374):
  - route 1, a catch parameter's pattern default: `AstReduce.VisitTryStatement` never visits `CatchParam` (RB-9b 5.1,
    AstVisitor.cs L515-521);
  - route 2, an arrow parameter's pattern default: the detector's arrow branch visits Body and each parameter's Init,
    and a destructured parameter's default sits in its Identifier pattern (RB-9b 5.1);
  - route 3, an eval in the owner's own parameter defaults (inside an arrow there, since a `with` can only stand in a
    function body): found by the detector, but compiled before L422 (the RB-9b review's should-fix).
  - A computed class key (RB-9b 5.1's untraced third candidate) is covered the same way [inference]: the fix acts at
    the call, whatever the detector saw.

### 3.3 The exact change (o3b VisitCallExpression.cs, eval branch)

- **After L149 [draft L150-160]:** a comment naming design-3b 3.4 item 3 and this text's item 2, then

  ```csharp
  var planWithCount = hasEvalReference && evalReference.HasWithEntry ? InheritedArgumentsPlanWithCount(identifier) : 0;
  if (planWithCount > 0)
      MaterializeArgumentsBinding();
  ```

  ahead of `CaptureDirectEvalLexicalBindings()` (L150 -> draft L161) and `CaptureDirectEvalBindings()` (L151 -> draft
  L162).
- **L265:** the `var planWithCount = ...` line is removed (moved); L266's `if (planWithCount > 0)` reads the moved local.
- No other file changes for this item; MaterializeArgumentsBinding is an internal member of the same partial class
  (VisitIdentifier.cs L617).

### 3.4 What happens per route at o3b-r2 [inference, not run]

- **Routes 1 and 2** (the owner compiles its body): the call makes the owner's binding; `GetVisibleVariables` at the
  call then finds it, so the overlay captures it, as for 3b-05 (whose binding L422 made). Every list built after the
  call (captured, shadowed, lexical names, `evalVarEnvNames`, parameter bindings: L151-154, L247) is built as in a
  function whose detector found the eval. The owner's `InitOnlyList` is read after its body is compiled
  (CreateFunction.cs L436), so the binding is constructed at the owner's entry. Eval code's `typeof arguments` under the
  plan: `{}` lacks `arguments`, and the plan's last step (`ResolveIdentifierWithoutWithScopes`, JSContext.cs L1667)
  finds the overlay's binding: `object`. A non-typeof read and a write (3a's route for a writing program, correction-2
  2.3) reach the same binding.
- **Route 3, the owner still compiling its parameter list.** The eval call is compiled inside an arrow in the owner's
  parameter default, while CreateFunction.cs is in its parameter loop (L354-395) for the owner's scope `cs`. The walk
  ends at `cs` (the arrow's root is `cs`, L124), the owner is the function being compiled, `FunctionFactsOf(owner)` reads
  the per-function map (filled before any lowering), and MaterializeArgumentsBinding makes the binding in `cs` now:
  unmapped, since a parameter list with a default is not simple (L626-628), the same object L422 would make. Then:
  - the overlay at the call captures it (the arrow's visible variables reach `cs`) [inference, as 3b-14's arrow reaches
    its owner's binding];
  - L419-422 later finds the eval (the detector visits the arrow's body) and MaterializeArgumentsBinding returns the
    binding already made (L621-623): one binding, not two;
  - its construction is in `cs.InitOnlyList`, emitted at L436 before the parameter initialisers (`bodyInits`, L455), so
    the binding exists even when the arrow is called inside the parameter list itself;
  - the eval's `typeof arguments`: `object`, as the edition gives (the arguments object exists before parameter
    initialisation).
  - Not traced: a holder owner (3a's K14, `pendingCreatedArgumentsHolder`, L410) whose own binding is made by its body
    block after the parameter list; the parameter-list eval then reads the root's binding (the arguments object), which
    is the edition's reading for a parameter-scope eval [inference].
- **Cost:** an arguments object is allocated on every call of a function whose plan call the detector missed
  (RB-9b 6.3 option 1's cost).

### 3.5 Predicted effect [inference, not run]

- **Designed rows:** 3b-02, 3b-04, 3b-05, 3b-13, 3b-14, 3b-16 and 3a-22 (plan sites in the scan) already hold the
  owner's binding at the call (L422 ran before the body), so the call returns it and changes nothing; 3b-08, 3b-10,
  3b-15 (its with stands outside each owner: the offset test gives 0), 3b-17, c3b3-01, c3b3-04 and c3b3-09 have no plan
  (count 0). Every designed row stays as in section 2.4.
- **The 25 gated plan sites:** each eval stands in the owner's body or an arrow body (RB-9b 5.2 [records]), where the
  detector finds it and L422 made the binding before the body: a no-op at each.
- **The three SI-8 shapes** (`3bd-02` to `3bd-04`): `object` where o3b throws `ReferenceError` (RB-9b 5.1 and its
  review).

## 4. Item 3: SI-5, SI-9, SI-10

### 4.1 SI-5: FunctionFactsOf after the count, only where it is above 0

- Design text: design-3b 3.4 item 3: "The plan is `BuildInheritedArgumentsPlan(FunctionFactsOf(owner))`" and "Where no
  function owns the call ... `FunctionFactsOf` is never asked"; (lxii) "SI-5 ... folded into o3b-r2"; RB-9 report 10.2
  SI-5 "the call only where the count is above 0, after it".
- Code: o3b InheritedArgumentsPlanWithCount L751-753 (comment and `FunctionFactsOf(owner);` before the count) move to
  after the count loop as `if (count > 0) FunctionFactsOf(owner);` with the M7 comment reworded ("where there is a
  plan ... With no plan they are not asked") [draft L820-834].
- Effect: at every plan (count above 0) the call is reached as at o3b, before the plan is used; with count 0 it is
  no longer asked (strict owners included, the review's watch item). The map holds every function 3a compiles, so no
  throw moves [records: M7]. No designed row and none of the 25 sites moves (each has count 1).

### 4.2 SI-9: the pass-on gate excludes the implicit constructor's field-initializer scope

- Design text: correction-1 1.2 item 6 ("a direct eval at eval code's own top level stores `#evalArgumentsPlan`");
  (lxii) "SI-9 ... folded into o3b-r2"; RB-9 report 10.2 SI-9 "for example the eval program's root scope identity, as
  the review proposes".
- Verified: R2 CreateClass.cs L713-721 compiles a class's instance field initializers, when it has no explicit
  constructor, in `new FastFunctionScope(null, null, ..., memberInits: ...)`: `Function` null, its own root (L562).
  o3b's gate (L272) tests `scope.Top.Function == null` only.
- Code [S: the identity form]:
  - FastCompiler.cs, after L107 [draft L109-112]: a commented field `private readonly FastFunctionScope
    evalArgumentsPlanScope;`;
  - FastCompiler.cs, after L288 [draft L294]: `evalArgumentsPlanScope = fx;` inside the same `if
    (isDirectEvalCompilation)` block that makes `#evalArgumentsPlan`;
  - VisitCallExpression.cs L272 [draft L286-288]: `else if (evalArgumentsPlan != null && scope.Top.Function == null &&
    ReferenceEquals(scope.Top.RootScope, evalArgumentsPlanScope) && hasEvalReference && !evalReference.HasWithEntry)`,
    over three lines, with the comment L262-263 widened to say so.
- Effect: eval code's top level and blocks (root `fx`, VisitProgram's block scope copies it) pass on as at o3b; an
  arrow there stays excluded by `Function` (SP-41); the implicit-constructor scope (its own root) no longer passes on.
  Answers: none change (the review: `arguments` is an early error in a field initializer); the constructor no longer
  keeps the plan's with objects. No designed row or gated site is a field initializer of a class made in eval code
  [inference].
- *Not taken:* `scope.Top.RootScope.MemberInits == null` (the review's other form; one file only, but it tests a
  property of the scope rather than "the eval program's own root").

### 4.3 SI-10: the CheckHolderChain comment rewrap

- Design text: (lxii) "SI-10 ... folded into o3b-r2"; RB-9 report 10.2 SI-10 ("the CheckHolderChain comment's rewrap is
  folded into any remake"); KindOf's throw stays on the L3A-29 list in the records (no code).
- Code: Resolutions.cs L515-517 ("... rather than a" / "shadow or ..." / "not compared, ...") become two lines [draft
  L515-516]; the words are unchanged (checked by a normalised comparison).
- Effect: comment only; no tree, row or site changes.

## 5. Item 4: the four development-only DIAG rows (blocked; drafted)

### 5.1 What (lxii) and the brief ask

"SI-1(b)'s dev-only DIAG row in a new snippets folder and new expected file" (lxii); the brief adds the three SI-8
shapes; "c3b-dev1's file plus new dev-only DIAG rows in a NEW snippets folder (the dev snippet set plus these; listed
before c3b-dev2)".

### 5.2 The block [code]

`run-step-v13.sh` `run_dev` (L459-466) requires `B1_DEV_SNIPPETS` and calls `snippets_check` (L444-450), which calls
`before_rb4` (L405-413): the folder's `MANIFEST.sha256` must check and must have been "in a recorded cont list by RB-4's
first HELD" (`stopx 91` otherwise; the comment cites 89a, "new B-1 probes and snippets written and hashed before any
run"; spec-v13.md L684-691 and 94a: "snippets hashed before RB-4 run in the development checks"). A folder written now
cannot meet it. The B-1 probes folder takes the same check (L465), and the probe bundle is in the committed tree
(`docs/evidence`, outside the six paths). So no v13 development check of B1_LIST_SHA256 4fc1838b can run these rows,
and a change to the v13 scripts is outside this stage and the six paths: **stop; Q-155-93 (section 10).**

### 5.3 The rows as drafted (ready for whichever answer runs them)

Drafts: `rb9c/snippets-dev-r2/` (0444, `SHA256SUMS`), each in snippets-d-82's house form (the `row()` helper of
`s12-offset-key.js` L5-9: "<id> => <value>", an exception as its constructor's name, so no output is "NO ANSWER").

| Row (DIAG) | Shape (body) | Edition | o3b (paper) | o3b-r2 predicted | 3a, $REF |
|---|---|---|---|---|---|
| `3bd-01-generator-store-after-arguments` (SI-1(b)) | `var seen; function g() { seen = eval('typeof arguments'); return '0'; } function* f() { with ({ arguments: 1 }) { eval(g()); yield seen; } }` read as `f().next().value` | `object` | `number` (RB-9 10.2) | `object` | not known (not run) |
| `3bd-02-catch-pattern-eval-typeof-arguments` (route 1) | `function f() { with ({}) { try { throw {}; } catch ({ a = eval('typeof arguments') }) { return a; } } }` | `object` | `THROWS ReferenceError` (RB-9b 5.1) | `object` | not known (RB-9b's paper reading of 3a: `undefined`) |
| `3bd-03-arrow-pattern-eval-typeof-arguments` (route 2) | `function f() { with ({}) { return (({ a = eval('typeof arguments') }) => a)({}); } }` | `object` | `THROWS ReferenceError` (RB-9b 5.1) | `object` | not known (paper: `undefined`) |
| `3bd-04-own-parameter-default-eval-typeof-arguments` (route 3) | `function f(a = () => { with ({}) return eval('typeof arguments'); }) { return a(); }` | `object` | `THROWS ReferenceError` (RB-9b review) | `object` | not known (review's paper reading: `undefined`) |

The edition's answers are [inference] (the specification's environments; RB-9b gives `object` for routes 1-3, and
g's own arguments object for 3bd-01). None is a step-d snippet: B1_SNIPPETS stays snippets-d-82 (94a's set).

### 5.4 Under an answer that runs them through the development check (Q-155-93 option 2)

- New folder `b1/inputs/snippets-dev-86`: snippets-d-82's 82 `.js` files byte for byte, plus the four drafts
  (`cmp -s` against `rb9c/snippets-dev-r2/`); a new `MANIFEST.sha256` (86 lines, snippets-d-82's 82 plus 4, `-c` OK)
  and `SOURCES.tsv` (snippets-d-82's rows plus four naming `rb9c/snippets-dev-r2/<name>.js`); listed in a cont batch
  before c3b-dev2.
- New expected file `b1/c3b/expected-snippets-3b-dev-r2.tsv` = `rb9c/expected-snippets-3b-dev-r2.draft.tsv`
  (78f9d816; 171 lines): lines 1-160 are 43e835d5 byte for byte (`head -n 160 | cmp -s`), then a dated comment block
  and the four DIAG rows `object` (149 + 4 = 153 rows: 26 DECISIVE, 106 EXPECT, 21 DIAG). 3b-17's row keeps its old
  reading `function:2` (byte-equal part); its prediction under 126a is stated in the PREDICTION line (section 6.2).

## 6. Item 5: the PREDICTION texts

Each is written in the stage log in an earlier second than the first V13CHECK of its launch call ((lvi) SI-3), names
that actions-v13.log line, and names every design requirement the check covers ((lxii) SI-4).

### 6.1 c3b-compile-2 (compile check 2 of 6; 4 left after)

Command file `b1/c3b/compile-2-command.txt`: `compile-1-command.txt` with exactly the commit (o3b-r2's full id), the
build folder (`/home/user/js-sjl155-build/c3b-compile-2`), the out folder (`b1/c3b/compile-2`) and the label
(`c3b-compile-2`) changed, checked by a diff split at `;` through pipes, listed and HASHCHECKed before use.

> PREDICTION for c3b-compile-2 [inference, not run]: 'c3b-compile-2 rcs: Broiler.JavaScript=0
> Broiler.JavaScript.Compiler.Tests=0 Broiler.JavaScript.Parser.Tests=0 Broiler.JavaScript.Integration.Tests=0
> shutdown=0 warnings=0 errors=0'; each build-*.out.txt '0 Warning(s) 0 Error(s)'; diagnostics.txt 0 lines; archive.txt
> names o3b-r2 and its tree. Requirements covered (compile time only): the remake text's item 1 (the spill branch:
> `BParameterExpression` locals of `paramArray.Type` and `evalCallee.Type`, `Assign`, `Block(Sequence, Sequence)`, the
> `handsOverPlan` flag, o3b's returns kept), item 2 (the count moved ahead of the captures; MaterializeArgumentsBinding
> called from VisitCallExpression.cs), item 3 (FunctionFactsOf after the count; the readonly field
> `evalArgumentsPlanScope` set in the constructor and read in the pass-on gate; the Resolutions.cs comment); and, as at
> c3b-compile-1, correction-1 2.2's engine members reachable from the compiler assembly (no 83a stop). Not covered: any
> run-time order or answer (c3b-dev2, Q-155-93's rows, c3b-modules-1). A compile error inside the six paths is fixed
> inside the design and re-checked within the budget.

### 6.2 c3b-dev2 (development check 2 of 3; 1 left after, DEVSTOP Q-155-39 after the third)

Launch as c3b-dev1 (RB-9 log L24) with `B1_LABEL=c3b-dev2`, launch label `dev-c3b-dev2`, out `b1/dev/c3b-dev2`, the
commit o3b-r2, `B1_STAGE=RB-9`, `B1_PROBES` b1probes-86, and `B1_DEV_SNIPPETS` per Q-155-93's answer (snippets-d-82
under options 1 and 3; snippets-dev-86 under option 2). devcheck as c3b-dev1's first line with the dev folder, the
expected file (43e835d5 under options 1 and 3; expected-snippets-3b-dev-r2.tsv under option 2), the out file and
`--commit-id 3b`, each `--b1ref-*` list one quoted argument.

> PREDICTION for c3b-dev2 [inference, not run], o3b-r2: build warnings 0; devcheck Result: CLEAN: 26 DECISIVE and 106
> EXPECT EQUAL (c3b3-01 function:2:2 and c3b3-04 2:2 first; 3b-02 true:fn, 3b-08 number, 3b-14 number); DIAG recorded
> (17, or 21 under option 2): 3b-17 read NO ANSWER (its out file 'Uncaught TypeError: undefined is not a function' from
> line 7, '# exit=1', as at c3b-dev1, under 126a; the file's design reading stays function:2), 3b-10
> 6:function:true:function:function, c3b3-09 2:2:1, 3a-24 and 3a-37 RangeError, the other twelve as at c3b-dev1; under
> option 2 also 3bd-01, 3bd-02, 3bd-03 and 3bd-04 each 'object'; B-1 probes 85 MATCH 0 DIFF and 1 EQUAL to the
> reference (ff2-arrow-destructured; 105a), required OK; exception lines 0. devcmp --this c3b-dev2 --earlier c3b-dev1
> (no --new: the new rows have no DECISIVE or EXPECT row, which --new reads as DIFFERENT, devcmp-v13.py L107-110):
> EQUAL in every file under options 1 and 3 (3b-17's output by substitution 1); under option 2, DIFFERENT in exactly the
> four 3bd-* outputs ('only in this') and EQUAL in every other file. devcmp --this c3b-dev2 --earlier c3a-dev3: DIFFERENT
> in exactly 3b-02, 3b-08, 3b-14 and 3b-17 (and the four 3bd-* outputs under option 2). Requirements covered: the
> designed moves 3b-02, 3b-08, 3b-14 (amendment 7) and controls 3b-04, 3b-05, 3b-15, 3b-16 under the remake (items
> 1-3 leave plain-function plan sites at o3b's tree, item 2 a no-op where L422 made the binding, item 3's SI-5 still
> reached at count 1); c3b3-01 and c3b3-04 (the e-annexb shape); 3b-17 at its admitted TypeError (126a); 125a's 29
> snippets and the B-1 probes unmoved; under option 2, item 1's order in a generator body (3bd-01) and item 2's
> binding on all three routes (3bd-02 to 3bd-04). Not covered: SI-9's field-initializer scope (no answer changes there;
> no row); the Modules tests (c3b-modules-1). A DIAG row off its prediction is read against the design under (xli)(4)
> before anything else is spent; c3b-dev3 is never spent on a guess.

### 6.3 c3b-modules-1 (its own budget, one run; one retake only on a cause outside the code)

Command file `b1/c3b/modules-1-command.txt`, in the compile-check form (`compile-1-command.txt`'s text with the label
`c3b-modules-1`, the build folder `/home/user/js-sjl155-build/c3b-modules-1`, the out folder `b1/c3b/modules-1`, the
commit o3b-r2, and the build loop replaced by one build and one test of the Modules test project):

```
... T=/home/user/js-sjl155-build/c3b-modules-1; O=.../s155/b1/c3b/modules-1; [archive, archive.txt and dn() exactly as compile-1] ...
dn /root/.dotnet/dotnet build Broiler.JS/Broiler.JavaScript.Modules.Tests -c Release -nologo --disable-build-servers > "$O/build-Broiler.JavaScript.Modules.Tests.out.txt" 2>&1; rb=$?;
dn /root/.dotnet/dotnet test Broiler.JS/Broiler.JavaScript.Modules.Tests -c Release --no-build --nologo > "$O/test-Broiler.JavaScript.Modules.Tests.out.txt" 2>&1; rt=$?;
grep -hE 'warning [A-Z]+[0-9]+|error [A-Z]+[0-9]+' "$O"/build-*.out.txt | sed "s|$T/||g; s/^ *//" | LC_ALL=C sort -u > "$O/diagnostics.txt";
dn /root/.dotnet/dotnet build-server shutdown > "$O/shutdown.out.txt" 2>&1; r3=$?;
echo "c3b-modules-1 build=$rb test=$rt shutdown=$r3 warnings=$(grep -c 'warning [A-Z]' "$O/diagnostics.txt") errors=$(grep -c 'error [A-Z]' "$O/diagnostics.txt") summary=$(grep -hE 'Passed!|Failed!|Total tests' "$O/test-Broiler.JavaScript.Modules.Tests.out.txt" | tr '\n' ' ')";
[ "$rb" = 0 ] && [ "$rt" = 0 ] && [ "$r3" = 0 ]
```

(Its in-file redirects are the compile-check form's, as compile-1-command.txt has them, each to a path under
sjl-rest2; the run's own output goes by `2>&1 | tee` into the launcher file, as for c3b-compile-1. The session may
prefer `dotnet test` without `--no-build`; the form above keeps compile-1's `--disable-build-servers` on the build.)

> PREDICTION for c3b-modules-1 [inference, not run], o3b-r2: build rc 0 with 0 Warning(s) 0 Error(s), diagnostics.txt 0
> lines; dotnet test rc 0, its summary 'Failed: 0', Passed equal to Total, Skipped 0 (no `Skip =` in the project at R2,
> git grep; Total not known on paper: 125 [Fact]/[Theory] attribute lines in 13 files and 88 InlineData lines at R2);
> shutdown 0. Requirements covered: design-3b 3.1's IsHostArgumentName (a CommonJS body's `module`, `exports`,
> `require`, answering Global, keep the walk's binding: TopLevelAwaitCommonJsTests' 'module.exports = 1;' loads as
> 'loaded', where a miss would read 'threw ReferenceError'; JsonModuleTests, ExportClauseTests,
> ImportAttributeEnforcementTests use `require`/`exports` too), design-3b 9.2 with amendment 7 and SP-22 as replaced by
> (lxii) SI-4; an ES module's wrapper names never Identifier references (ModuleScopeIsolationTests and the ES-module
> files); the remake's items reach no module test [inference: module code is strict, so no `with` and no plan; no
> CommonJS test holds a `with` and a direct eval]. A failure whose cause is outside the code (restore, host) allows one
> retake; a test failure inside the code is diagnosed against the design and stops if a fix needs a design change.

## 7. Item 6: what stays recorded (no code)

- **SI-6** (ruled recorded, (lxii)): `StoreInheritedArgumentsPlan`'s silent no-plan fallback (3a's route where the
  running with chain is shorter than N or the engine is no JSContext) is kept; risk 5 and the code review name it. o3b-r2
  leaves DirectEvalSupport.cs byte-equal to o3b.
- **SI-7** (recorded): design-3b's `BuildInheritedArgumentsPlan` is made as `InheritedArgumentsPlanWithCount` with
  `StoreInheritedArgumentsPlan`; `HasInheritedArgumentsPlan`, `ResolveInheritedArgumentsCallee` and
  `TakeInheritedArgumentsThis` are not made; M3's "kept" form is replaced by correction-1 1.2's hand-over. No rename.
- **SI-8's text** (recorded, superseded in part by (lxiii)): under a plan, eval code's `arguments`, typeof included,
  reads `ResolveInheritedArguments`, whose last step `ResolveIdentifierWithoutWithScopes` throws where nothing holds the
  name. After item 2 the owner holds its binding wherever a plan is built, so the three traced routes (and the
  computed-key candidate) read `object`; no remaining reach of the throw is known [inference]. The code fact stays in
  risk 5; Q-155-92 is not asked ((lxiii)); no JSContext member (83a).
- **R-3b-13 under 126a:** 3b-17's TypeError (exit 1) is the designed route's outcome (RB-9b section 2), admitted as a
  second known wrong answer at RB-10's step d (predicted stop=8: 3b-02, 3b-08, 3b-14, 3b-17 x ref, prev; records
  L1096); R-3b-13 is named beside R-3a-6; Q-155-86 is asked at RB-10's stop with 3b-17 beside the three designed
  moves. The message stays design-3b 11's text, `message-3b.txt` 7e558367 unchanged (126a "Keep the design"; SP-44 as
  ruled in (lxii)). R-3b-12's origin stays open (127a).
- **R-3b-14** (amendment A-L236; correction-4 section 5, SP-38): a `var arguments` (or `function arguments(){}`)
  declared at run time by an earlier eval and read by a later eval under the same plan: unchanged by o3b-r2.
- **R-3b-15's open remainder** (correction-4 section 5): writes made under 3a's route that a later read under a plan
  does not see, across eval programs, and the with-aware write past a captured with: unchanged. Item 2 makes writes in
  the three routes reach the owner's binding (toward the edition, (lxiii)); it does not change the cross-program
  remainder.
- **SI-11** (procedure; ruled slips): this text's stage keeps mk-tree's output by `2>&1 | tee`, exact stamps, one cont
  batch per log line, sleeps logged with their call.
- **R9c-r1** (this text, section 2.2): `scope.Top.Generator` is non-null at every program root and in the
  implicit-constructor scope; the spill form is therefore also taken at eval code's pass-on sites, order-equal.

## 8. The remake procedure for o3b-r2 (for the RB-9c executor; nothing of it ran here)

1. Re-entry as the brief's facts (R2 clean, list 4fc1838b, backup 53aa8af8 by ls-remote, NEXT_Q Q-155-86); S-7 copy;
   running-stages first column RB-9.
2. First cont batch, each listed by its own line: `b1/notes/RB-9-report.md` d5a8386d and `RB-9-actions.log` 86977d11;
   `rb9b/MANIFEST.sha256` and its files; `rb9c/MANIFEST.sha256` and its files; `rb9b-wf-output.md` 814a498a (out of
   backups).
3. READING line, then `b1/c3b/src-r2` seeded from `b1/c3b/src` (each file `cmp -s` with `rb9c/read/o3b-*`), the edits
   of sections 2.3, 3.3 and 4 applied (python3 -I -B, anchors found once), each changed file `cmp -s` against
   `rb9c/draft-src`; `src-sums-o3b-r2.txt` (6 entries; equal to `rb9c/draft-src-sums.txt`), `line-ends-o3b-r2.txt`,
   then `design-check-o3b-r2.md` (the table of section 8.1), listed before mk-tree.
4. mk-tree-v13.py `--repo /home/user/js-sjl155 --parent 524251153003ded79b3bb84b2d83f20ff719e410 --src b1/c3b/src-r2
   --sums b1/c3b/src-sums-o3b-r2.txt --paths b1/c3b/paths.txt --deleted b1/c3b/deleted.txt --message
   b1/c3b/message-3b.txt` (absolute paths), `2>&1 | tee b1/c3b/mk-tree-o3b-r2.txt`: predicted '6 OK', one parent R2,
   dangling; `o3b-r2.diff` (R2..o3b-r2, six paths M), `o3b-to-o3b-r2.diff` (three paths, equal in content to
   `rb9c/o3b-to-o3b-r2.draft.diff`'s hunks), `pathguard-o3b-r2.txt` ("6 changed, 6 declared"), `greps-o3b-r2.txt`
   (all none; the added lines hold no `.cs:N`, no label of greps-v13.sh L20, checked here on the drafts),
   `msgcheck-o3b-r2.txt` (rc 0; the message is unchanged), `commit-id-o3b-r2.txt`, then `commit-id.txt`.
5. c3b-compile-2 (6.1). 6. c3b-modules-1 (6.3). 7. c3b-dev2 (6.2) only after Q-155-93's answer. One gated run at a
   time; nothing else on the machine.

### 8.1 Design check table for o3b-r2 (draft line numbers; the executor re-reads them on src-r2)

| Design item | Code (o3b-r2 draft) | o3b |
|---|---|---|
| Item 1 (SI-1; correction-1 1.2 item 1's order) | VisitCallExpression.cs L278, L284, L293 (`handsOverPlan`), L296-321 (spill), L324-335 (o3b's returns kept), L337-357 (spill Block) | L264-288 |
| Item 2 ((lxiii); design-3b 3.4 item 3's last step) | VisitCallExpression.cs L150-160 (count, MaterializeArgumentsBinding) before L161-162 (captures); L279 reads the moved count | L149-151, L265 |
| Item 3, SI-5 (M7 at a plan only) | VisitCallExpression.cs L828-832 | L751-753 |
| Item 3, SI-9 (pass-on at the eval program's root only) | VisitCallExpression.cs L270-276 (comment), L286-288; FastCompiler.cs L109-112 (field), L294 | L259-263, L272; FastCompiler.cs L105-107, L288 |
| Item 3, SI-10 (comment) | Resolutions.cs L515-516 | L515-517 |
| Unchanged | DirectEvalSupport.cs, VisitIdentifier.cs, ModelFacts.cs byte-equal to o3b | |

## 9. Session points (recommendation first; the alternative not taken after it)

- **SP-R9c-1 (R9c-r1).** Keep the ruled test `scope.Top.Generator != null`, as the member-call branch asks it (L403);
  at program roots and the implicit-constructor scope it adds an order-equal spill. *Not taken:* testing whether the
  body is rewritten (a generator or async function, or an async or module program), which is narrower but reads a fact
  the ruling did not name.
- **SP-R9c-2 (SI-9's form).** The root-scope identity (a field in FastCompiler.cs, a declared path). *Not taken:*
  `RootScope.MemberInits == null` (section 4.2).
- **SP-R9c-3 (the spill's locals).** Own `BParameterExpression` locals, as InvokeChainBoundaryCall's. *Not taken:*
  pooled temps (GetTempVariable), which a nested call can be handed (L379-389).
- **SP-R9c-4 (dev rows' form).** The `row()` wrapper, so a throw reads `THROWS <name>` and not NO ANSWER. *Not taken:* a
  bare `print` (3b-17's NO ANSWER form).
- **SP-R9c-5 (devcmp).** Without `--new` (section 6.2). *Not taken:* `--new`, which reads DIAG-only new snippets as
  DIFFERENT with a misleading reason.

## 10. Stop: Q-155-93 drafted (not asked, not decided; NEXT_Q stays Q-155-86; the next new number is Q-155-94)

**Q-155-93: how commit 3b's four development-only rows run, given the development check's "hashed before any run".**

- **Seen.**
  - Ruling (lxii) took SI-1(b) "with ... dev-only DIAG row in a new snippets folder and new expected file"; ruling
    (lxiii) made the three SI-8 shapes part of o3b-r2. The four rows (section 5.3) show the remake's two fixes run: the
    plan stored after the arguments in a generator body, and `typeof arguments` under a plan where the function's
    detector missed the eval or the eval stands in its own parameter list. No gated input reaches either shape (SP-25's
    25 plan sites; RB-9b 5.2).
  - The v13 development check refuses a snippet folder whose manifest was not listed by RB-4's first HELD
    (`run-step-v13.sh` before_rb4, run on B1_DEV_SNIPPETS by run_dev; rc 91), citing 89a ("new B-1 probes and
    snippets written and hashed before any run"); 94a reads "snippets hashed before RB-4 run in the development
    checks". The four were written on 2026-12-15, after the runs.
  - The rows are DIAG: they decide nothing. o3b-r2's code, mk-tree, c3b-compile-2 and c3b-modules-1 do not depend on
    them.
- **Question.** "Commit 3b's remake fixes two shapes that no gated test reaches. Four development-only rows would show
  the fixes run, but the development check refuses snippets hashed after the reference run (answer 89a's 'written and
  hashed before any run'). How should these rows run, if at all?"
- **Options.**
  1. **"One gated run of their own (Recommended)".** A listed command file in the compile-check form, on o3b-r2, as
     c3b-modules-1 is made: archive, build Broiler.JavaScript, run the four snippets with `--script-host` under a
     timeout into `b1/c3b/diag-1/`, outputs read by hand against their DIAG values; budget one (one retake only on a
     cause outside the code), not counted against the compile or development budgets; c3b-dev2 then runs snippets-d-82
     with c3b-dev1's expected file (43e835d5) unchanged. *Costs:* a run outside the development-check form, whose
     outputs no v13 tool reads; it reads 89a and 94a as not reaching development-only DIAG rows run outside the
     development check; one more gated run before RB-10.
  2. **"A v13 fix first".** A v13 paper stage (reviewed, self-tested, a new B1_LIST_SHA256) lets the development check
     accept a B1_DEV_SNIPPETS folder listed before its launch that holds snippets-d-82 byte for byte plus
     development-only snippets (B1_SNIPPETS unchanged); then c3b-dev2 with snippets-dev-86 and the new expected file
     (section 5.4). *Costs:* a v13 stage before c3b-dev2; RB-10 and every later run under a new list; the same reading
     of 89a and 94a.
  3. **"Paper only".** c3b-dev2 runs snippets-d-82 with 43e835d5 unchanged; the four shapes are recorded with their
     predicted answers. *Costs:* (lxii)'s not-taken "no row (the fix rests on paper only)" is taken after all; the two
     fixes reach RB-10 unrun.
- **Blocks.** c3b-dev2's form, and so RB-10. Not o3b-r2's code, its mk-tree, c3b-compile-2 or c3b-modules-1, which the
  session may order before the answer (none of them reads the rows).

## 11. Files of this text (MANIFEST.sha256 lists them)

`design-3b-remake-r2-2026-12-15.md` (this file); `read/` (o3b's six blobs and R2's CreateFunction, CreateClass,
FastFunctionScope and FlattenBlocks, 0444, `read/SHA256SUMS`); `draft-src/` (o3b-r2's six files, three changed, 0444)
with `draft-src-sums.txt` and `o3b-to-o3b-r2.draft.diff`; `snippets-dev-r2/` (four snippets, 0444, `SHA256SUMS`);
`expected-snippets-3b-dev-r2.draft.tsv` (78f9d816). Stage log: `b1/notes/RB-9c-actions.log` (not in the manifest; the
executor lists it).
