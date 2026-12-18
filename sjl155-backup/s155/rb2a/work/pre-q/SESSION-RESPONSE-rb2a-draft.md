# SESSION-RESPONSE (DRAFT), stage RB-2a of the SJL-15.5 B-1 redo: commits 1 to 1c and 2, and the dated text under 89a

**Written 2026-12-11, paper only, after the lost B-1 runs were seen; a draft, not accepted; revised the same day by
the RB-2a fixer after three review lenses** (records fidelity, design soundness, dated text and questions; the outcome
of every finding is in the last section; pre-fix copies under `rb2a/work/pre-fix/`). It proposes the session decisions
RB-2a's package needs, each with its recommendation and the alternatives not taken, and drafts the owner questions it
raises in full. It records nothing and asks nothing; the session accepts, amends or rejects each item. Nothing was
built, run or edited in either repository; the population scans ran under `rb2a/work/` only. No model identifier and no
e-mail address appear in any file of the package: the message drafts carry a placeholder where the two trailers go
(decision 13).

## The package

| File | What it is |
|---|---|
| `rb2a/design-1-1c.md` | the re-derived design of commits 1, 1a (1b and 1c recorded as not made under Q-155-51's first option): files, mechanism, diff sketches, messages, predictions per step, admissions |
| `rb2a/design-2.md` | the re-derived design of commit 2, its merge and R1, with the same parts |
| `rb2a/dated-2026-12-11-window1-lost.md` | the draft dated text under 89a, in the merged dated files' house form |
| `rb2a/facts-1-2.md`, `rb2a/code-map-1-2.md` | the two readings the designs rest on (written earlier in RB-2a) |
| `rb2a/work/scripts/` | `escan.js`, `escan2.js` (step e's populations and their reach), `cscan.js` (the parse corpus's reach of commit 2's deleted check), `wide-check.py` (the fixer's widening: python3 -I pattern checks over every sloppy Script row, the 720 e-subset files acorn refused, and an eval in a heritage or computed key over all three subsets), `oracle1.js` (the edition's answers), `fillq.py` (the mechanical quote cutter), `extract.py` |
| `rb2a/work/escan-out/`, `rb2a/work/corpus/dup-param-reach.tsv` | the scans' outputs (`wide-check.out`, and `acorn-refused-e.txt`, the 720 files' list the records-fidelity review produced by re-parsing with node v22's acorn, matching `summary.json`'s 0 + 12 + 708) |
| `rb2a/work/fix/` | the fixer's edit scripts (exact replacements, each asserted to occur once) and the questions' JSON builder |

## Session decisions [S] (recommended first; alternatives not taken recorded)

1. **Labelling.** Each design is a new text dated 2026-12-11 that says it was written after the lost B-1 runs were seen
   and re-derives a lost design from the surviving records; none is presented as the lost design. *Not taken:*
   presenting them as the lost designs (re-plan section 10, point 2's [S] half).

2. **Numbering.** NEXT_Q was Q-155-48 (records, "Records after the loss"). RB-1's spec (`s155/v13/spec-v13.md` section
   9) already drafts **Q-155-48** (how v13 reads a move against the previous commit, `PREV_RULE`) and **Q-155-49**
   (PR-155-20 in the redo), and carries Q-155-48 into its scripts (`config-v13.sh`, `scripts/README.md`). This package
   therefore drafts **Q-155-50** (commit 1's step c and 48d's "follow-up") and **Q-155-51** (whether the redo re-makes
   the recorded defects, with reading (i)'s condition and the paths outside the compiler folder). The four go **in one
   call** (four is the per-call maximum), RB-1's first; NEXT_Q after them is Q-155-52, and RB-1's conditional questions
   take the next free number only when they fire. Q-155-7, -8, -9, -10 and Q-155-39 (DEVSTOP_Q) keep their numbers.
   *Not taken:* one renumbering of all four as 48-51 in asking order with RB-2a's first, which would change numbers
   RB-1's scripts already carry (this package may not edit `s155/v13/`).

3. **Review before any candidate (87a).** `design-1-1c.md` and `design-2.md` go through RB-2's review (three read-only
   lenses, a fixer, an independent verifier) before any candidate is written; the step predictions they give are
   re-derived from the real populations as reading (viii) requires, with the scans kept under `rb2a/work/`. *Not
   taken:* writing a candidate first and reviewing it after (87a's not-taken "Retake from the summaries").

4. **PR-155-5's home.** The request builder, regular-expression validator, message table, parse-thread hop and refusal
   move to `Broiler.JavaScript.Parser/SharedSyntax/` (internal, outside `Bridge/`), the bridge forwarding to them, and
   the compiler's parse entry and model maps live in `Broiler.JavaScript.Compiler/Syntax/` (`FastCompiler.Parse.cs`,
   `FastCompiler.ModelFacts.cs`, the path the 3b records name). One message table serves both. **PR-155-6's facade
   half lands at commit 1**: `BridgeRequest` gains a per-request model flag that `FastParser.ParseProgram` and
   `ParseModule` (configuration P) set, not `RequestFor` (the token chains read it) and not `FirstStatementFrom`;
   `FreeNameScan`'s facade at commit 10 (FC1). Every path outside the compiler folder is listed with its record basis
   (`design-1-1c.md` section 3.1); for those with none (the `SharedSyntax/` home, the engine seam of decision 5,
   `JSGlobal.cs`), `design-1-1c.md` section 3.1a writes out the route inside the compiler folder each has, or that none
   fully has, with its cost, and proposes them to the questions writer as a choice of the owner's, since the re-plan
   (section 7) makes a fix outside the compiler folder the owner's (reconciliation fixer, 2026-12-11). The home is
   therefore drafted, not taken: (a) the compiler folder for the moved pieces (`code-map-1-2.md` D-1), which needs a
   second copy of the pieces for the bridge's remaining callers, is offered beside it, not set aside. *Not taken:* (b)
   leaving them in `Bridge/` (PR-155-5's own not-taken option);
   (c) the facade model-off at commit 1 (the first draft: it leaves P nothing to move, against PR-155-6, 48a and EE1/LB1
   field 5).

5. **Eval code's request.** At the caller's compile, `MapDirectEvalCalls` reads once from the caller's model, per
   direct-eval candidate keyed by the callee's offset: the caller's records (`CallerScopesOf`), the four inherited flags
   (from the innermost non-arrow function whose own code, parameters to end, or a field's `Value`, holds the call,
   found by offset over `SemanticModel.Functions`, so a computed key is in the surrounding context), and the visible
   private names (`PrivateEnvironmentOf`, skipping a class's own environment for a call in its heritage; an empty list
   where no class holds the call). The key is the offset of the `eval` Identifier after unwrapping every
   `ParenthesizedExpression` on the model's side, so `(eval)(s)` (row `T053160`) keys alike on both sides;
   `inheritedContext` carries a "described" bit (16), so a top-level call (all four flags false) is not read as "not
   described". A new `DirectEvalSupport.Execute` overload carries `string[] callerScopes` and `int
   inheritedContext` before `tailCall` (reading (p)'s overload); both eval requests are built by one builder (F-4);
   `CompileDirectEvalCodeAt` holds the records and flags around the compile alone; the indirect eval takes an empty list
   for both requests, held around its compile alone through a new internal `JSContext.EvaluateIndirectEvalCode` that
   shares `Eval`'s body (no second `Eval` overload). The existing flags keep their run-time uses; only the request reads
   the model's. *Not taken:* (a) deriving the run-time flags from the model too (moves run-time plumbing with the
   parse decision); (b) a one-shot list consumed by the first compile (a code-cache hit would leak it into the run);
   (c) holding the indirect eval's list through evaluation (1a's lost extent, which reading (n) narrowed).

6. **Offset maps throw on a collision or a miss**, the direct-eval map (commit 1) and the per-function facts map
   (commit 2) alike, as 74a requires of 3a's map and the A-5 review's item 2-4 proposed for commit 2's; the direct-eval
   map's miss is judged after decision 5's key rule, which makes every `AstIdentifier "eval"` callee outside an optional
   chain a model candidate. *Not taken:* keeping the first entry (the lost `MapFunctionFacts`' behaviour); a miss falling
   back to "not described" (it would hide a key fault).

7. **The three missing message texts** go into the moved table at commit 1: `eval.var.lexical-collision` "Identifier
   '{0}' has already been declared" (the engine's run-time text and the edition's), `module.export.undeclared` "Export
   '{0}' is not defined in module" (the compiler's text today, so K's message does not move), `template.too-many-strings`
   "Too many strings in a template literal" (no source reaches it); each moved message listed as class M with both texts.
   *Not taken:* the fallback "Unexpected token {0}".

8. **Commit 2's shape.** FF2 by the per-function facts map, the three helpers re-homed as instance reads of
   `FunctionFacts` (as the lost candidate `27d7db41` did, review items 2-4 and 2-5). **This departs from FF2's field 5,
   which places the `FunctionFacts` reads at 3**: the design reads them at 2 because deleting the helpers at 2 (field
   5's own "2") leaves the lowering nothing else to read, on the merged record of the lost candidate (item 2-5), and no
   recorded session reading changes (`design-2.md` section 2.3); `IsUseStrictDirectiveLiteral`
   moved beside `HasUseStrictDirective` (F-2); `Validate` replaced by a parse-only `ParseEvalCode`; the `Visit*` throws
   deleted at exactly the four sites the stage table assigns to `semantics` rows (all 31 such rows name one of them,
   checked against `Broiler.ECMAScript/docs/frontend/stages.tsv` at `18345e2b`), every other `Visit*` throw kept. *Not
   taken:* (a) keeping the static helpers until commit 3 (keeps field 5's "3", departs from its "deleted" at 2, and
   leaves a walk the deletion list deletes); (b) reading `FunctionFacts.IsStrict` at 2 (FF1's field 5 is "3", and unlike
   FF2 nothing at 2 forces it: `HasUseStrictDirective` is not deleted at 2); (c) deleting the other `Visit*` throws (not
   on the list). The `Module.cs` export throw becomes an internal-invariant guard, not a bare deletion.

9. **New B-1 probes and snippets for step d (89a)**, written on paper and hashed before the reference run, each with the
   edition's answer from node v22, none re-written from a window-1 name or text: (a) eval-code DE3 shapes beyond the
   bundle's V046/V047: a `var` against a simple `catch` parameter (accepted, Annex B.3.4), against a destructured one
   (K4's flagged difference: node v22 refuses it, and the model, whose `CallerScope.IsCatch` holds "whatever its form",
   may not; recorded with both answers, a move there read under K4's entry), against a block's `let` inside an indirect eval's code, and a `var arguments` by an eval in a
   sloppy function's parameter initialiser (K13's shape), and a parenthesised direct eval `(eval)("...")` reading a
   caller's binding; (b) FF6: `arguments`, `super`, `new.target` by an eval in a field initialiser, in an arrow inside
   one, in a static block, in a derived and a base constructor (the e-class reach's shapes), each by a direct and an
   indirect eval, and by an eval in a computed key (a method's key, a field's key, a static field's key: the
   surrounding context's answer); (c) PN1: a private name by an eval where no class holds the call, inside a nested
   class, and in a class's heritage (`class C extends (eval("(o) => #x in o"), Object) { #x }`: refused by the
   specification, whose answer is recorded from its text, since node v22 accepts it); (d) review item 2-5: a
   destructured, a defaulted and a rest parameter shadowing a body name; (e) K14's rows as the predeclared list and
   answers 32-34 describe them (a block function named `arguments` in a non-arrow function, in an arrow with non-simple
   parameters, and its copy-out), written from those merged words, not from the window-1 programs' names, **only if
   the owner takes the proposal of `design-2.md` section 6.1** (whether new probes of K14's shapes stay clear of 89a's
   not-taken "Re-write the sets on paper" is drafted there for the questions writer; the dated text under 89a no
   longer speaks of it); (f) the three new texts (EA0007, EE0171) as messages. 89a's "written and hashed
   before any run" means the 3a and 3b designs' new probes exist before RB-4 too. *Not taken:* the bundle's probes alone
   (K14's and FF6's shapes would then go unchecked at step d).

10. **The dated text under 89a** (`rb2a/dated-2026-12-11-window1-lost.md`) is reviewed with the designs, then fixed
    and its SHA-256 logged with the time before RB-4, committed to the backup branch at once (86a), and filed
    byte-identical by R1. It is not a revision of the rule, so it does not quote the rule whole. *Not taken:* filing it
    as the rule's tenth revision, quoting the rule whole (nothing in it changes the rule).

11. **Branch shape: two routes, not chosen** (reconciliation fixer, 2026-12-11; this decision first took (A), while
    RB-1's v13 is written for (B)). (A) `sjl-15-5` starts at `783e5759`; commits 1 and 1a; commit 2; then `main`
    (`18345e2b`) is merged in (docs only; tree-equal outside `docs/`, no gated step for it); then R1. (B) `sjl-15-5`
    starts at `18345e2b`; commits 1 and 1a; commit 2; no merge (contained); then R1. R1 is docs only under both
    (reading (p)'s public-api row, the redo's dated texts, a README note). A backup push follows every commit (86a).
    `design-2.md` section 3.0 gives each route's consequences for v13 (`WORK_BASE`, the 12-08 file's absent-at-reference
    allowance in the freeze re-read, `commit-candidate-v13.sh`'s single-parent rule and a merge procedure) and for the
    reference comparison; section 6.2 drafts the point for the questions writer. Nothing is decided here.

12. **Step c.** No development timing measurement is taken as an input to step c; the designs keep every per-function
    and per-call read O(1) through maps built once, and 90a reads the gated takings. *Not taken:* a development timing
    check before the gated step, which would resemble 90a's not-taken "Measure first, then as 81a".

13. **Commit-message drafts and the trailers.** The designs' message drafts end with a placeholder line where the two
    trailers go, so that no design text carries a model identifier (this stage's rule: none in any file). At RB-2's
    acceptance each message block is copied into its own file (`message-1.txt`, `message-1a.txt`, `message-2.txt`,
    `message-merge.txt`, `message-r1.txt`), the placeholder replaced by the two trailers exactly, last, from
    `$TRAILERS_FILE`; the message check (`msgcheck-v13.sh`) runs on every one, the merge's included; in the design texts
    the block then names the file and its SHA-256. (v13's backup hygiene alone would pass exact trailer lines, since
    `backup-v13.sh` filters them before its model and e-mail checks; the reason here is the stage's rule.) *Not taken:*
    the exact trailers in the design texts (breaks the stage's rule); exempting fenced blocks from the hygiene check.

14. **Carry-forwards touched.** Reading (p)'s row goes to R1; review items 2-4 and 2-5 are taken (decisions 6, 9(d));
    the code map's F-1 to F-10 are each answered in the designs; reading (viii) is met for commits 1 to 2. Carry-forward
    44 (R-3b-12) and the others stay as the reconstruction's section 14 indexes them. *Not taken:* bulk marking.

15. **Left open, recorded.** The negative counts of **all three** e-subsets: the verifiers' "6/18/706" (transcript
    L1698) does not record its unit; by metadata the subsets hold 3, 15 and 706 negative files; at two rows per file
    [inference] only e-eval-neg agrees, and at "a parse-phase negative once, another twice" [inference] e-annexb-neg
    still does not (23 against 18). RB-4's reference run reads all three afresh. The e-annexb exclusion set (35 files) is
    inferred from the recorded count, not identified. The offset key of the per-function map against the bridged tree
    (design-2 section 2.3, risk 1) is a review item, with D1 snippets per function kind.

16. **No rule change, no admission, no fix outside what the designs declare** is made or proposed here; the only new
    admission is the one Q-155-50's first option would file.

17. **The allow files of a move against the previous commit.** If RB-1's Q-155-48 is answered "Admitted and predicted",
    each redone commit's moves against the commit before (1a's revised test, failed at 1 and passing; commit 2's
    `J000072`, `J001979`, `ee0097`, `ee0111`, `ee0147` and the two revised tests against 1) are written as rows of that
    commit's allow file before its first gated step, from the designs' predictions; RB-2 writes them at acceptance.
    *Not taken:* writing them now, before RB-1's question is answered.

## How the answers combine

| Q-155-51 | Q-155-50 | Commits | Commit 1's step c |
|---|---|---|---|
| Recorded order, defects not re-made (rec.) | Admit it at commit 1, revise at 1a (rec.) | 1, 1a, 2 | one admitted failure |
| Recorded order, defects not re-made | Revise it in commit 1 | 1, 2 (1a not made) | none |
| Recorded order, defects not re-made | Stop and ask at the run | 1, 1a, 2 | a stop to the owner (both takings failing, 90a) |
| Re-create each as recorded | any | 1, 1a, 1b, 1c, 2 | as Q-155-50 |
| One commit 1, then 2 | moot | 1, 2 | none |

## Owner questions (drafted in full; not sent)

Both go in one call with RB-1's Q-155-48 and Q-155-49 (decision 2). **Blocks:** Q-155-50 blocks RB-5a's commit 1 step
c and the dated texts to be logged before RB-4, and, under its first option, **RB-1 and RB-3**: v13's
`mk-admit-v13.py` and `check-step-v13.py` must read the one-row step-c list (`design-1-1c.md` section 9.1), reviewed
and self-tested before RB-4. Q-155-51 blocks the acceptance of `design-1-1c.md`, the commit list of RB-5a's brief and
the paths outside the compiler folder. Neither blocks the review of `design-2.md`. **With RB-1's questions:** RB-1's
Q-155-48 decides whether each commit's predicted moves against the commit before need allow-file rows (decision 17);
RB-1's Q-155-49 does not touch these two.

```json
{
  "questions": [
    {
      "header": "Q-155-50",
      "multiSelect": false,
      "question": "SJL-15.5 (Q-155-50): at A-3, commit 1 was made first and gated after. Its step c failed one compiler test, PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype, whose program writes super.x inside a plain function-valued property (run: function () {...}), which the specification, and now the shared library, refuses at the parse. Your answer 48d revised the test 'in commit 1's follow-up' (commit 1a). The redo gates each candidate before committing it, so the redone commit 1, which by 48d's words does not carry the revision, would fail that test at both takings of step c, which 90a sends to you as a stop (a fail-then-pass taking would be read as host timing). Seen before writing: the merged 2026-12-04b dated file (48d and its item 5), the redo's paper design of commits 1 to 1c (s155/rb2a/design-1-1c.md), scripts v13's admission list (s155/v13) and the test at Broiler.JS 18345e2b. How should the redone commit 1's step c treat that test?",
      "options": [
        {
          "label": "Admit it at commit 1, revise at 1a (Recommended)",
          "description": "A dated text with a one-row list, written and hashed before the redo's reference run, admits at the redone commit 1's step c exactly that test failing with a SyntaxError at the parse. Commit 1a then revises it as 48d says. Any other step-c result is read as 90a reads it (a fail-then-pass is host timing; both takings failing stops); that test failing at 1a or later stops. Scripts v13 admit no step-c test today, so they gain that reading, reviewed and self-tested before the reference run. Keeps 48d's words; commit 1 carries one known failing test, as A-3's did."
        },
        {
          "label": "Revise it in commit 1",
          "description": "Commit 1 carries the revision itself, so its step c has no known failure, and commit 1a has nothing left and is not made (with Q-155-51's first option). Departs from 48d's 'in commit 1's follow-up'."
        },
        {
          "label": "Stop and ask at the run",
          "description": "Nothing is filed now. The redone commit 1 fails that test at both takings of step c, as predicted, and the case comes to you then."
        }
      ]
    },
    {
      "header": "Q-155-51",
      "multiSelect": false,
      "question": "SJL-15.5 (Q-155-51): A-3's commits 1a to 1c each fixed what the commit before had got wrong or left, as the session's readings recorded them. 1a fixed V046, the indirect eval's missing caller records (reading (h)), and cut the retained parse to a map (reading (i), 'if commit 1a's comparison shows no move from it'). 1b narrowed 1a's empty caller list, held through evaluation, to the compile alone (reading (n)), and so brought four ambiguous crefs (CS0419). 1c qualified those crefs (reading (o), which also made any new build warning a stop from then on). Under your 87a the redo re-derives commits 1 to 1c on paper. Its design (s155/rb2a/design-1-1c.md) can write commit 1 without those defects: V046's empty list held around the indirect eval's compile only, the map as the only retention, and no second Eval overload, so no ambiguous cref. A reading changed after runs were seen is yours, and so is how reading (i)'s condition is read when there is no 1a comparison. So is a change outside the compiler folder: commit 1 changes, with a record behind them, the parser facade's per-request model flag (PR-155-6, 48a) and the bridge's pieces moving out of Bridge/ (PR-155-5); and, with none, their new home Broiler.JavaScript.Parser/SharedSyntax/ (the compiler folder was the alternative) and, under the first and third options, an engine seam for the indirect eval's compile-only extent (a new internal JSContext.EvaluateIndirectEvalCode, CompileDirectEvalCodeAt carrying the records, and JSGlobal's eval calling it). Seen before writing: the merged 2026-12-04b and 2026-12-05 dated files (readings (h), (i), (n), (o), (p)), the redo's facts and code map (s155/rb2a/facts-1-2.md, code-map-1-2.md) and the code at Broiler.JS 18345e2b. Should the redo write the known defects again, so that each commit re-earns its recorded answers?",
      "options": [
        {
          "label": "Recorded order, defects not re-made (Recommended)",
          "description": "The redone commits keep the recorded order and purposes, but none writes a defect a later commit is known to fix. Commit 1 carries V046's fix, the map and the compile-only extent from the start; 1a carries 48d's revision; 1b and 1c, left with nothing to change, are recorded as not made, with their reasons, never made empty. Reading (i)'s condition is read at commit 1's own comparison against the reference: a move the map explains stops, and keeping the retention for part J comes to you. Reading (o)'s warning stop applies from commit 1. The paths outside the compiler folder are as the design lists them. V046 is then predicted to move at commit 1, as the list allows. Departs from 87a's 'commits 1 to 1c' (two not made)."
        },
        {
          "label": "Re-create each as recorded",
          "description": "Commit 1 with V046's defect and the whole parse retained; 1a with V046 fixed, its list held through evaluation, the map and 48d's test (unless Q-155-50 moves the test into commit 1); 1b narrowing the list's extent (by a second Eval overload, as the four ambiguous crefs suggest), with its four warnings; 1c qualifying the crefs. Every recorded answer is re-earned; two commits knowingly carry defects."
        },
        {
          "label": "One commit 1, then 2",
          "description": "Commits 1a to 1c, and 48d's revision, fold into one commit 1, which then has no known step-c failure, so Q-155-50 is moot. Departs from 87a's 'commits 1 to 1c' and from 48d's 'in commit 1's follow-up'."
        }
      ]
    }
  ]
}
```

**What each answer does.** Q-155-50's first option makes RB-2 write one more dated text and one-row list (outlined in
`design-1-1c.md` section 9.1), logged before RB-4 with the text under 89a, and RB-1 add v13's step-c reading; its
second moves the test revision into
commit 1; its third leaves the stop to the run. Q-155-51's first option is the plan `design-1-1c.md` details; its second
switches to that file's section 6.2 and 8.3; its third folds every change into commit 1.

## Not done here

- No candidate, patch, brief, script or run; the briefs and scripts v13 are RB-1's and RB-5a's.
- The 3a and 3b designs (RB-2's other parts); the consequences of 89a for them are named in the dated text.
- The reference counts of steps a, b and d, which no surviving text holds; RB-4 takes them afresh.
- `s155/v13/` is not edited here: its section 9 and scripts keep RB-1's Q-155-48 and Q-155-49, which this package's
  numbering leaves valid; the session puts the four in one call.
- The backup commit and paths the dated text's `<BACKUP>`, `<P-RULES>`, `<P-INV>` and `<P-REPLAN>` name: the commit
  that holds the records file's lines L923-L928 is not in the local clone and may not be fetched in this stage, so they
  are filled at fixing (the dated text's status paragraph says how).

## Review findings and their outcomes (the RB-2a fixer, 2026-12-11)

Three read-only lenses reviewed the package: records fidelity (RF), design soundness (DS), dated text and questions
(DQ). Each finding was checked against its source before it was acted on. Their scratch folders were removed after the
fix; what this package still uses from them is copied under `rb2a/work/` with its origin named (`acorn-refused-e.txt`).

| # | Finding | Outcome |
|---|---|---|
| RF1, DS1 | PR-155-6 misquoted; the facade (P) stayed model-off, so step a's P prediction could not hold | **fixed**: PR-155-6 and predeclared.md L68-70 quoted (`design-1-1c.md` section 1); `BridgeRequest` gains a per-request model flag set by `FastParser.ParseProgram`/`ParseModule` only (not `RequestFor`, which the token chains read; not `FirstStatementFrom` [S]); `FastParser.cs` declared with its record basis; `FreeNameScan`'s facade left at commit 10 (FC1) [S]; files table, not-touched list, message, step a and step c (parser tests, with their basis) re-derived. `code-map-1-2.md` L78, where the omission began, is left as written (an earlier reading of this stage, not a design); the designs carry the correction |
| RF2 | model identifier and e-mail in the message drafts | **fixed**: all five message blocks (1, 1a, 2, merge, R1) end with a placeholder; the trailers go only into the message files at commit time (decision 13) |
| RF3, DQ7 | Q-155-48 (now Q-155-50) narrowed 90a | **fixed**: "would fail that test at both takings of step c, which 90a sends to you as a stop (a fail-then-pass taking would be read as host timing)"; option 1 reads other step-c results as 90a does; 35c attribution removed |
| RF4, DS6 | commit 2 reads `FunctionFacts` that FF2's field 5 places at 3, unstated | **fixed**: field 5 quoted whole; the departure stated with its basis (VM item 2-5) and why it is not the owner's; alternative (b) with its cost; decision 8(b) made consistent (FF1: nothing at 2 forces `IsStrict`) |
| RF5, DS8 (counts) | negative counts: only annexB called open; unit unstated | **fixed**: unit not recorded; both readings [inference] given; all three left open for RB-4; the exclusion set labelled inferred from the count. DS8's own annexB re-count (6 parse, 9 runtime) differs from `escan`'s 7 and 8; the design cites `escan`'s and leaves both open |
| RF6 | e-step reach claims rest on an acorn scan that refused 720 files | **fixed**: `wide-check.py` part 2 checked the 720 by pattern (711 negative, 9 positive; no duplicate simple parameter in any function; no `eval` outside metadata); each e row says so |
| RF7 | Q-155-49 (now 51) did not put reading (i)'s condition | **fixed**: section 3.4 says the condition is read at commit 1's own comparison against the reference; Q-155-51's question and first option say so |
| RF8, DQ6 | scratch-path citations in a text to be filed; DRAFT status hashed | **fixed in form**: citations name `<BACKUP>:<path>` placeholders filled at fixing (the commit holding L923-L928 is not readable here, and B0 is not assumed to hold them); the status paragraph says it is deleted before hashing and the fixing step fails on any placeholder left |
| RF9 | (1) "as the README reads 'eight'"; (2) "every later dated file repeats" | (1) **not held**: `README.md` L1332-1334 at `18345e2b` reads "the eight are seven probe items and one changed message ... Read 'eight' so"; the line cite was added. (2) **fixed**: "defines SJL-15.5's scratch steps (A-3's, taken again at B-1) and the revisions of 2026-12-05 and 2026-12-06 repeat" |
| RF10 | figures beyond the source; tag not in the legend | **fixed**: "660/34" quoted, the 0 marked arithmetic, "row for row" replaced by the source's words, `[VERBATIM transcript Ln]` added to the legend as a lost run's result seen before writing |
| RF11, DS8 (rows) | 53,474 | **fixed**: 53,481 (manifest `1c534210`, origin column) |
| RF12 | an inference stated as fact in Q-155-49's option 2 | **fixed** in the option and in `design-1-1c.md` 6.2 |
| RF13 | `cscan.js`'s fallback regex narrower than its claim | **fixed by citation**: the claim names what `cscan.js` covers and cites `wide-check.py` part 1 (all 53,893 sloppy Script rows, any position, generator, async and async-generator): exactly `J000072` and `J001979`. `cscan.js` is left as it ran |
| RF14 | K14's new probes vs 89a's not-taken option, not named to the owner | **fixed**: named in the dated text's "Consequences named, not decided" as a point the owner may overturn, and in decision 9(e). No option-level note was added to a question (the call is at its four-question limit and no drafted question is about step d). **Superseded by the reconciliation fixer (below, V3)** |
| DS2 | `(eval)(s)` misses the map's key; `T053160` would crash K | **fixed**: the model side is keyed by the Identifier after unwrapping every `ParenthesizedExpression`; `T053160` (strict, sloppy) predicted "no move"; a miss throws only after that rule, with the shapes that reach the branch named; a parenthesised direct-eval probe added (9(a)) |
| DS3 | FF6 by node-span containment gives computed keys method/field flags | **fixed**: containment in a function's parameters-to-end span, or a field's `Value` span; computed-key probes added (9(b)); e-populations: no such eval [scan] |
| DS4 | PN1 gives a heritage eval the class's own private names | **fixed**: a call in a class's heritage skips that class's environment; heritage probe added (9(c)), answered from the specification (node v22 accepts it, re-run by the fixer) |
| DS5 | paths outside the compiler folder taken as [S] without record basis or question | **fixed**: a table gives each path's record basis; those with none (the `SharedSyntax/` home, `JSGlobal.cs`, the engine seam) are put to the owner in Q-155-51's question text; the compiler-folder route for the compile-only extent is weighed and not taken, with its reason. The home itself stays `SharedSyntax/` [S]. **Superseded by the reconciliation fixer (below, V4)** |
| DS7 | `inheritedContext` 0 means both "not described" and all-false | **fixed**: bit 4 (16) is "described"; a top-level call encodes 16 |
| DS9 | step a's K clause pointed to the wrong section; "the four" unnamed | **fixed**: section 3.5's rows and the predeclared candidates; the four EE0162 variants named |
| DS10 | `Module.cs` null dereference; 50a comments quote the program, not the line | **fixed**: an internal-invariant guard in place of the throw; each dated comment quotes the old `Assert` line |
| DQ1 | Q-155-48/49 clash with RB-1's | **fixed within this package**: renumbered Q-155-50 and Q-155-51 (RB-1's keep 48 and 49, already in its scripts); decision 2 names RB-1's spec; Blocks rewritten. The reviewer's renumbering of all four as 48-51 with v13's texts edited is **not done**: this stage may not write `s155/v13/`, and RB-1's numbers stay valid as they are |
| DQ2 | option 1 needs a v13 change | **fixed**: Blocks names RB-1 and RB-3; option 1 says so; `design-1-1c.md` 9.1 names the row's form as `mk-admit-v13.py` writes its list |
| DQ3 | "Whose decision" not in the merged form | **fixed**: times asked and answered; "not one taken under the owner's direction of 2026-10-18"; which text decides (the records' answer line); the drafted question and chosen description quoted, cut mechanically, as not proven byte-equal (the question as asked is held by no surviving record); "It changes no rule of Broiler.VM's or of any other bundle" |
| DQ4 | 89a limited to "through 3b" | **fixed**: B-1's step d at every stage, 3c and later included; no end point added |
| DQ5 | y04 clause went past step d | **fixed**: limited to step d; the D1/D2 snippets are left to the 3a design |
| DQ8 | commit 2's message said no move against commit 1 | **fixed**: "but the duplicate-parameter check's, below" |
| DQ9 | the merge had no message draft | **fixed**: `message-merge.txt` drafted (subject `SJL-15: `), passed by `-F`, message check run on it |
| DQ10 | Q-155-49's option 2 vs Q-155-48's option 2 | **fixed**: "48d's test (unless Q-155-50 moves the test into commit 1)" |
| DQ11 | quote and citation form of the dated text | **fixed**: tags in the reconstruction's order (`[MERGED Broiler.JS@18345e2b:<path> L..]`), records by backup commit and path, L925-L926 placed in "Records after the loss", the allow file in `SCRATCH/sjl-rest/s155/...` form. The designs (not filed) keep their own legend |
| DQ12 | "this text makes moot"; K14's list; filed name | **fixed**: "89a makes moot"; K14's list copied exactly; filed as `docs/evidence/sjl-15-001/dated-2026-12-11-window1-lost.md` [S] |
| DQ13 | commit 1's message silent on the failing test; decision 13's reason | **fixed**: a sentence for Q-155-50's first option; decision 13's reason restated as the stage's rule (v13's hygiene alone would pass exact trailers) |
| DQ note | allow-file rows if RB-1's Q-155-48 is "Admitted and predicted"; 3a/3b probes before RB-4 | **taken**: decision 17 and decision 9's last sentence |

## Reconciliation fixes after RB-2a's verifier (the RB-1/RB-2a reconciliation fixer, 2026-12-11)

RB-2a's verifier returned four problems. Pre-fix copies of the four edited files are in `rb2a/work/pre-fix2/`; the
inserted texts are also in `rb2a/work/fix/recon-d2-sec3.txt` and `recon-d11-31a.txt`. Nothing was built or run, and
nothing was written outside `rb2a/`.

| # | Problem | Outcome |
|---|---|---|
| V1 | question numbers clash with RB-1's live scripts (v13's `config-v13.sh` already uses Q-155-50 for the B-1 probe rule) | **left to the questions writer** (`s155/questions-48/`): not this fixer's task. The designs keep this package's numbers and say so; the three new points below carry no number |
| V2 | dated text, "They" after the DQ5 sentence read as the D1/D2 snippets | **fixed**: "The new B-1 probes and snippets are listed ..." |
| V3 | dated text, the K14 probe plan says more than 89a | **fixed**: the plan is removed from the dated text, whose "Consequences named, not decided" now ends "This text says nothing of how their rows are checked otherwise; any move a gated step shows outside the list is still Q-155-7"; the plan is in `design-2.md` section 6.1 as a session proposal with three options for the questions writer; decision 9(e) is made conditional on it |
| V4 | paths outside the compiler folder with no record basis not offered as a choice | **fixed**: `design-1-1c.md` section 3.1a writes out, per path, the in-folder route and its cost: the `Compiler/Syntax/` home (D-1; two copies of the pieces, and the three texts in one or both); a compiler-held holder for a direct eval's records (no engine change); for the indirect eval's compile-only extent no route leaves both `JSContext.cs` and `JSGlobal.cs` unchanged without giving up reading (n) (route e2) or accepting a code-cache leak (route e3), and route e1 keeps the engine unchanged but still changes `JSGlobal.cs`. It is offered to the questions writer as a choice; decision 4 no longer sets the compiler folder aside |
| V4b | `design-2.md`'s branch base and merge | **made neutral**: section 3.0 describes (A) branch at `783e5759`, merge after commit 2, and (B) branch at `18345e2b`, no merge, with the consequences of each for v13 and for the reference comparison; decision 11 rewritten; section 6.2 drafts the point. Not chosen |

