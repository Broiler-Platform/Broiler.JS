# SESSION-RESPONSE (DRAFT), stage RB-2a of the SJL-15.5 B-1 redo: commits 1 to 1c and 2, and the dated text under 89a

**Written 2026-12-11, paper only, after the lost B-1 runs were seen; a draft, not accepted.** It proposes the session
decisions RB-2a's package needs, each with its recommendation and the alternatives not taken, and drafts the owner
questions it raises in full. It records nothing and asks nothing; the session accepts, amends or rejects each item.
Nothing was built, run or edited in either repository; the population scans ran under `rb2a/work/` only. No model
identifier and no e-mail address appear outside the commit-message trailers the designs carry (decision 13).

## The package

| File | What it is |
|---|---|
| `rb2a/design-1-1c.md` | the re-derived design of commits 1, 1a (1b and 1c recorded as not made under Q-155-49's first option): files, mechanism, diff sketches, messages, predictions per step, admissions |
| `rb2a/design-2.md` | the re-derived design of commit 2, its merge and R1, with the same parts |
| `rb2a/dated-2026-12-11-window1-lost.md` | the draft dated text under 89a, in the merged dated files' house form |
| `rb2a/facts-1-2.md`, `rb2a/code-map-1-2.md` | the two readings the designs rest on (written earlier in RB-2a) |
| `rb2a/work/scripts/` | `escan.js`, `escan2.js` (step e's populations and their reach), `cscan.js` (the parse corpus's reach of commit 2's deleted check), `oracle1.js` (the edition's answers), `fillq.py` (the mechanical quote cutter), `extract.py` |
| `rb2a/work/escan-out/`, `rb2a/work/corpus/dup-param-reach.tsv` | the scans' outputs |

## Session decisions [S] (recommended first; alternatives not taken recorded)

1. **Labelling.** Each design is a new text dated 2026-12-11 that says it was written after the lost B-1 runs were seen
   and re-derives a lost design from the surviving records; none is presented as the lost design. *Not taken:*
   presenting them as the lost designs (re-plan section 10, point 2's [S] half).

2. **Numbering.** NEXT_Q = Q-155-48 (records, "Records after the loss"). This package drafts **Q-155-48** (commit 1's
   step c and 48d's "follow-up") and **Q-155-49** (whether the redo re-makes the recorded defects). Another RB-2a writer
   works in the same folder; if its questions are asked first, the session renumbers these in asking order and NEXT_Q
   after them moves on. Q-155-7, -8, -9, -10 and Q-155-39 (DEVSTOP_Q) keep their numbers when they fire. *Not taken:*
   numbering these after the other writer's by folder order.

3. **Review before any candidate (87a).** `design-1-1c.md` and `design-2.md` go through RB-2's review (three read-only
   lenses, a fixer, an independent verifier) before any candidate is written; the step predictions they give are
   re-derived from the real populations as reading (viii) requires, with the scans kept under `rb2a/work/`. *Not
   taken:* writing a candidate first and reviewing it after (87a's not-taken "Retake from the summaries").

4. **PR-155-5's home.** The request builder, regular-expression validator, message table, parse-thread hop and refusal
   move to `Broiler.JavaScript.Parser/SharedSyntax/` (internal, outside `Bridge/`), the bridge forwarding to them, and
   the compiler's parse entry and model maps live in `Broiler.JavaScript.Compiler/Syntax/` (`FastCompiler.Parse.cs`,
   `FastCompiler.ModelFacts.cs`, the path the 3b records name). One message table serves both. *Not taken:* (a) the
   compiler folder for the moved pieces (`code-map-1-2.md` D-1), which needs a second message table for the bridge's
   remaining callers; (b) leaving them in `Bridge/` (PR-155-5's own not-taken option).

5. **Eval code's request.** At the caller's compile, `MapDirectEvalCalls` reads once from the caller's model, per
   direct-eval candidate keyed by the callee's offset: the caller's records (`CallerScopesOf`), the four inherited flags
   (from the innermost non-arrow function's `FactsOf(...).Kind`, a field initialiser found by offset over
   `SemanticModel.Functions`), and the visible private names (`PrivateEnvironmentOf`, an empty list where no class
   holds the call). A new `DirectEvalSupport.Execute` overload carries `string[] callerScopes` and `int
   inheritedContext` before `tailCall` (reading (p)'s overload); both eval requests are built by one builder (F-4);
   `CompileDirectEvalCodeAt` holds the records and flags around the compile alone; the indirect eval takes an empty list
   for both requests, held around its compile alone through a new internal `JSContext.EvaluateIndirectEvalCode` that
   shares `Eval`'s body (no second `Eval` overload). The existing flags keep their run-time uses; only the request reads
   the model's. *Not taken:* (a) deriving the run-time flags from the model too (moves run-time plumbing with the
   parse decision); (b) a one-shot list consumed by the first compile (a code-cache hit would leak it into the run);
   (c) holding the indirect eval's list through evaluation (1a's lost extent, which reading (n) narrowed).

6. **Offset maps throw on a collision or a miss**, the direct-eval map (commit 1) and the per-function facts map
   (commit 2) alike, as 74a requires of 3a's map and the A-5 review's item 2-4 proposed for commit 2's. *Not taken:*
   keeping the first entry (the lost `MapFunctionFacts`' behaviour).

7. **The three missing message texts** go into the moved table at commit 1: `eval.var.lexical-collision` "Identifier
   '{0}' has already been declared" (the engine's run-time text and the edition's), `module.export.undeclared` "Export
   '{0}' is not defined in module" (the compiler's text today, so K's message does not move), `template.too-many-strings`
   "Too many strings in a template literal" (no source reaches it); each moved message listed as class M with both texts.
   *Not taken:* the fallback "Unexpected token {0}".

8. **Commit 2's shape.** FF2 by the per-function facts map, the three helpers re-homed as instance reads of
   `FunctionFacts` (as the lost candidate `27d7db41` did, review items 2-4 and 2-5); `IsUseStrictDirectiveLiteral`
   moved beside `HasUseStrictDirective` (F-2); `Validate` replaced by a parse-only `ParseEvalCode`; the `Visit*` throws
   deleted at exactly the four sites the stage table assigns to `semantics` rows (all 31 such rows name one of them,
   checked against `Broiler.ECMAScript/docs/frontend/stages.tsv` at `18345e2b`), every other `Visit*` throw kept. *Not
   taken:* (a) keeping the static helpers until commit 3 (departs from field 5's "deleted" at 2); (b) reading
   `FunctionFacts.IsStrict` at 2 (pulls FF1 forward); (c) deleting the other `Visit*` throws (not on the list).

9. **New B-1 probes and snippets for step d (89a)**, written on paper and hashed before the reference run, each with the
   edition's answer from node v22, none re-written from a window-1 name or text: (a) eval-code DE3 shapes beyond the
   bundle's V046/V047: a `var` against a simple `catch` parameter (accepted, Annex B.3.4), against a destructured one
   (K4's flagged difference: node v22 refuses it, and the model, whose `CallerScope.IsCatch` holds "whatever its form",
   may not; recorded with both answers, a move there read under K4's entry), against a block's `let` inside an indirect eval's code, and a `var arguments` by an eval in a
   sloppy function's parameter initialiser (K13's shape); (b) FF6: `arguments`, `super`, `new.target` by an eval in a
   field initialiser, in an arrow inside one, in a static block, in a derived and a base constructor (the e-class
   reach's shapes), each by a direct and an indirect eval; (c) PN1: a private name by an eval where no class holds the
   call, and inside a nested class; (d) review item 2-5: a destructured, a defaulted and a rest parameter shadowing a
   body name; (e) K14's rows as the predeclared list and answers 32-34 describe them (a block function named
   `arguments` in a non-arrow function, in an arrow with non-simple parameters, and its copy-out), written from those
   merged words, not from the window-1 programs' names; (f) the three new texts (EA0007, EE0171) as messages. *Not
   taken:* the bundle's probes alone (K14's and FF6's shapes would then go unchecked at step d).

10. **The dated text under 89a** (`rb2a/dated-2026-12-11-window1-lost.md`) is reviewed with the designs, then fixed
    and its SHA-256 logged with the time before RB-4, committed to the backup branch at once (86a), and filed
    byte-identical by R1. It is not a revision of the rule, so it does not quote the rule whole. *Not taken:* filing it
    as the rule's tenth revision, quoting the rule whole (nothing in it changes the rule).

11. **Branch shape.** `sjl-15-5` starts at `783e5759`; commits 1 and 1a; commit 2; then `main` (`18345e2b`) is merged in
    (docs only; checked tree-equal outside `docs/`, no gated step for it); then R1 (docs only: reading (p)'s public-api
    row, the redo's dated texts, a README note). A backup push follows every commit (86a). *Not taken:* branching at
    `18345e2b` without a merge (tree-equal, but departs from 87a's "commit 2 with merge and R1": the owner's).

12. **Step c.** No development timing measurement is taken as an input to step c; the designs keep every per-function
    and per-call read O(1) through maps built once, and 90a reads the gated takings. *Not taken:* a development timing
    check before the gated step, which would resemble 90a's not-taken "Measure first, then as 81a".

13. **Commit-message drafts and backup hygiene.** The designs' message drafts carry the two trailers exactly, last. At
    RB-2's acceptance each message block is copied into its own file (`message-1.txt`, `message-1a.txt`,
    `message-2.txt`, `message-r1.txt`, checked by the message check), and in the design texts the block is replaced by
    the file's name and SHA-256, so that the backup's hygiene check ("no model identifier outside the two trailers")
    reads only message files with trailers. *Not taken:* exempting fenced blocks in records from the hygiene check.

14. **Carry-forwards touched.** Reading (p)'s row goes to R1; review items 2-4 and 2-5 are taken (decisions 6, 9(d));
    the code map's F-1 to F-10 are each answered in the designs; reading (viii) is met for commits 1 to 2. Carry-forward
    44 (R-3b-12) and the others stay as the reconstruction's section 14 indexes them. *Not taken:* bulk marking.

15. **Left open, recorded.** The e-annexb-neg negative count (15 negative files by metadata against 18 negative rows
    the verifiers counted) is not reconciled on paper; RB-4's reference run reads the counts afresh. The offset key of
    the per-function map against the bridged tree (design-2 section 2.3, risk 1) is a review item, with D1 snippets per
    function kind.

16. **No rule change, no admission, no fix outside what the designs declare** is made or proposed here; the only new
    admission is the one Q-155-48's first option would file.

## How the answers combine

| Q-155-49 | Q-155-48 | Commits | Commit 1's step c |
|---|---|---|---|
| Recorded order, defects not re-made (rec.) | Admit it at commit 1, revise at 1a (rec.) | 1, 1a, 2 | one admitted failure |
| Recorded order, defects not re-made | Revise it in commit 1 | 1, 2 (1a not made) | none |
| Recorded order, defects not re-made | Stop and ask at the run | 1, 1a, 2 | a stop to the owner |
| Re-create each as recorded | any | 1, 1a, 1b, 1c, 2 | as Q-155-48 |
| One commit 1, then 2 | moot | 1, 2 | none |

## Owner questions (drafted in full; not sent)

Both go in one call. **Blocks:** Q-155-48 blocks RB-5a's commit 1 step c and the dated texts to be logged before RB-4;
Q-155-49 blocks the acceptance of `design-1-1c.md` and the commit list of RB-5a's brief. Neither blocks RB-1 (scripts
v13) or the review of `design-2.md`.

```json
{
  "questions": [
    {
      "header": "Q-155-48",
      "multiSelect": false,
      "question": "SJL-15.5 (Q-155-48): at A-3, commit 1 was made first and gated after. Its step c failed one compiler test, PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype, whose program writes super.x inside a plain function-valued property (run: function () {...}), which the specification, and now the shared library, refuses at the parse. Your answer 48d revised the test 'in commit 1's follow-up' (commit 1a). The redo gates each candidate before committing it, so the redone commit 1, which by 48d's words does not carry the revision, would stop at step c on that test: 35c's 'rerun once, then ask' governs it, since 90a reads only timing. Seen before writing: the merged 2026-12-04b dated file (48d and its item 5), the redo's paper design of commits 1 to 1c (s155/rb2a/design-1-1c.md), and the test at Broiler.JS 18345e2b. How should the redone commit 1's step c treat that test?",
      "options": [
        {
          "label": "Admit it at commit 1, revise at 1a (Recommended)",
          "description": "A dated text with a one-row list, written and hashed before the redo's reference run, admits at the redone commit 1's step c exactly that test failing with a SyntaxError at the parse. Commit 1a then revises it as 48d says. Any other step-c failure still stops, and so does that test failing at 1a or later. Keeps 48d's words; commit 1 carries one known failing test, as A-3's did."
        },
        {
          "label": "Revise it in commit 1",
          "description": "Commit 1 carries the revision itself, so its step c has no known failure, and commit 1a has nothing left and is not made (with Q-155-49's first option). Departs from 48d's 'in commit 1's follow-up'."
        },
        {
          "label": "Stop and ask at the run",
          "description": "Nothing is filed now. The redone commit 1 stops at step c as predicted, and after its one rerun the case comes to you."
        }
      ]
    },
    {
      "header": "Q-155-49",
      "multiSelect": false,
      "question": "SJL-15.5 (Q-155-49): A-3's commits 1a to 1c each fixed what the commit before had got wrong or left, as the session's readings recorded them. 1a fixed V046, the indirect eval's missing caller records (reading (h)), and cut the retained parse to a map (reading (i)). 1b narrowed 1a's empty caller list, held through evaluation, to the compile alone (reading (n)), and so brought four ambiguous crefs (CS0419). 1c qualified those crefs (reading (o), which also made any new build warning a stop from then on). Under your 87a the redo re-derives commits 1 to 1c on paper. Its design (s155/rb2a/design-1-1c.md) can write commit 1 without those defects: V046's empty list held around the indirect eval's compile only, the map as the only retention, and no second Eval overload, so no ambiguous cref. A reading changed after runs were seen is yours. Seen before writing: the merged 2026-12-04b and 2026-12-05 dated files (readings (h), (i), (n), (o), (p)), the redo's facts and code map (s155/rb2a/facts-1-2.md, code-map-1-2.md) and the code at Broiler.JS 18345e2b. Should the redo write the known defects again, so that each commit re-earns its recorded answers?",
      "options": [
        {
          "label": "Recorded order, defects not re-made (Recommended)",
          "description": "The redone commits keep the recorded order and purposes, but none writes a defect a later commit is known to fix. Commit 1 carries V046's fix, the map and the compile-only extent from the start; 1a carries 48d's revision; 1b and 1c, left with nothing to change, are recorded as not made, with their reasons, never made empty. Reading (o)'s warning stop applies from commit 1. V046 is then predicted to move at commit 1, as the list allows. Departs from 87a's 'commits 1 to 1c' (two not made)."
        },
        {
          "label": "Re-create each as recorded",
          "description": "Commit 1 with V046's defect and the whole parse retained; 1a with V046 fixed, its list held through evaluation, the map and 48d's test; 1b narrowing the list's extent through a second Eval overload, with its four warnings; 1c qualifying the crefs. Every recorded answer is re-earned; two commits knowingly carry defects."
        },
        {
          "label": "One commit 1, then 2",
          "description": "Commits 1a to 1c, and 48d's revision, fold into one commit 1, which then has no known step-c failure, so Q-155-48 is moot. Departs from 87a's 'commits 1 to 1c' and from 48d's 'in commit 1's follow-up'."
        }
      ]
    }
  ]
}
```

**What each answer does.** Q-155-48's first option makes RB-2 write one more dated text and one-row list (outlined in
`design-1-1c.md` section 9.1), logged before RB-4 with the text under 89a; its second moves the test revision into
commit 1; its third leaves the stop to the run. Q-155-49's first option is the plan `design-1-1c.md` details; its second
switches to that file's section 6.2 and 8.3; its third folds every change into commit 1.

## Not done here

- No candidate, patch, brief, script or run; the briefs and scripts v13 are RB-1's and RB-5a's.
- The 3a and 3b designs (RB-2's other parts); the consequences of 89a for them are named in the dated text.
- The reference counts of steps a, b and d, which no surviving text holds; RB-4 takes them afresh.
