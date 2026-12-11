# SESSION-RESPONSE (DRAFT), stage RB-2a of the SJL-15.5 B-1 redo: commits 1 to 1c and 2, and the dated text under 89a

**Written 2026-12-11, paper only, after the lost B-1 runs were seen; a draft, not accepted; revised the same day by
the RB-2a fixer after three review lenses** (records fidelity, design soundness, dated text and questions; the outcome
of every finding is in the last section; pre-fix copies under `rb2a/work/pre-fix/`). It proposes the session decisions
RB-2a's package needs, each with its recommendation and the alternatives not taken, and drafts the owner questions it
raises in full. It records nothing and asks nothing; the session accepts, amends or rejects each item. Nothing was
built, run or edited in either repository; the population scans ran under `rb2a/work/` only. No model identifier and no
e-mail address appear in any file of the package: the message drafts carry a placeholder where the two trailers go
(decision 13). **Updated by stage RB-1b on 2026-12-11** to the owner's answers 91a to 99a (pre-edit copy
`rb2a/work/pre-rb1b/`; the last section lists the edits), with one more owner question drafted (Q-155-57) and one
conditional. **Question numbers renumbered the same day by the questions writer** (`s155/questions-48/QUESTIONS.md`, one set
Q-155-48 to Q-155-56 for RB-1 and RB-2a; pre-edit copies under `rb2a/work/pre-q/`); see the last section. **Fixed the
same day by RB-1b's fixer** on RB-1b's three reviews (pre-fix copies under `rb2a/work/pre-fix-rb1b/`; the edits are
listed in the section "RB-1b's fixer" at the end).

## The package

| File | What it is |
|---|---|
| `rb2a/design-1-1c.md` | the re-derived design of commits 1, 1a (1b and 1c recorded as not made under Q-155-49's first option): files, mechanism, diff sketches, messages, predictions per step, admissions |
| `rb2a/design-2.md` | the re-derived design of commit 2, its merge and R1, with the same parts |
| `rb2a/dated-2026-12-11-window1-lost.md` | the draft dated text under 89a, in the merged dated files' house form |
| `rb2a/facts-1-2.md`, `rb2a/code-map-1-2.md` | the two readings the designs rest on (written earlier in RB-2a; kept as written: the "Q-155-48" and "Q-155-49" of `facts-1-2.md` section 13 are RB-2a's first numbering of what are now Q-155-50 and Q-155-49, superseded by `s155/questions-48/QUESTIONS.md`) |
| `rb2a/work/scripts/` | `escan.js`, `escan2.js` (step e's populations and their reach), `cscan.js` (the parse corpus's reach of commit 2's deleted check), `wide-check.py` (the fixer's widening: python3 -I pattern checks over every sloppy Script row, the 720 e-subset files acorn refused, and an eval in a heritage or computed key over all three subsets), `oracle1.js` (the edition's answers), `fillq.py` (the mechanical quote cutter), `extract.py` |
| `rb2a/work/escan-out/`, `rb2a/work/corpus/dup-param-reach.tsv` | the scans' outputs (`wide-check.out`, and `acorn-refused-e.txt`, the 720 files' list the records-fidelity review produced by re-parsing with node v22's acorn, matching `summary.json`'s 0 + 12 + 708) |
| `rb2a/work/fix/` | the fixer's edit scripts (exact replacements, each asserted to occur once) and the questions' JSON builder |

## Session decisions [S] (recommended first; alternatives not taken recorded)

1. **Labelling.** Each design is a new text dated 2026-12-11 that says it was written after the lost B-1 runs were seen
   and re-derives a lost design from the surviving records; none is presented as the lost design. *Not taken:*
   presenting them as the lost designs (re-plan section 10, point 2's [S] half).

2. **Numbering** (rewritten by the questions writer, 2026-12-11). NEXT_Q was Q-155-48 (records, "Records after the
   loss"). The questions writer (`s155/questions-48/QUESTIONS.md`) numbered RB-1's and RB-2a's unconditional questions as one
   set, in the order they block work: **Q-155-48** PR-155-20 in the redo (RB-1's former Q-155-49); **Q-155-49** whether
   the redo re-makes the recorded defects (this package's former Q-155-51, without the paths); **Q-155-50** commit 1's
   step c and 48d's "follow-up" (number unchanged); **Q-155-51** 89a's snippets at step d; **Q-155-52** new B-1 probes
   of K14's shapes and of dynamic functions (`design-2.md` 6.1 with v13's dynamic-function probe); **Q-155-53** the paths
   outside the compiler folder (`design-1-1c.md` 3.1a); **Q-155-54** the branch's base and the merge (`design-2.md` 3.0,
   6.2); **Q-155-55** a move against the previous commit (RB-1's former Q-155-48, `PREV_RULE`); **Q-155-56** how step d
   reads the new B-1 probes (RB-1's provisional Q-155-50). They go in three calls (four per call at most); NEXT_Q after
   them is Q-155-57, and the conditional questions take the next free number only when they fire. Q-155-7, -8, -9, -10
   and Q-155-39 (DEVSTOP_Q) keep their numbers. *Not taken:* this package's earlier numbering (RB-1's 48 and 49 first,
   this package's as 50 and 51), which clashed with RB-1's provisional Q-155-50 and left three matters unnumbered.

3. **Review before any candidate (87a).** `design-1-1c.md` and `design-2.md` go through RB-2's review (three read-only
   lenses, a fixer, an independent verifier) before any candidate is written; the step predictions they give are
   re-derived from the real populations as reading (viii) requires, with the scans kept under `rb2a/work/`. *Not
   taken:* writing a candidate first and reviewing it after (87a's not-taken "Retake from the summaries").

4. **PR-155-5's home.** As drafted (taken by the owner's answer 96a to Q-155-53), the request builder, regular-expression validator, message
   table, parse-thread hop and refusal move to `Broiler.JavaScript.Parser/SharedSyntax/` (internal, outside
   `Bridge/`), the bridge forwarding to them, and
   the compiler's parse entry and model maps live in `Broiler.JavaScript.Compiler/Syntax/` (`FastCompiler.Parse.cs`,
   `FastCompiler.ModelFacts.cs`, the path the 3b records name). One message table serves both. **PR-155-6's facade
   half lands at commit 1**: `BridgeRequest` gains a per-request model flag that `FastParser.ParseProgram` and
   `ParseModule` (configuration P) set, not `RequestFor` (the token chains read it) and not `FirstStatementFrom`;
   `FreeNameScan`'s facade at commit 10 (FC1). Every path outside the compiler folder is listed with its record basis
   (`design-1-1c.md` section 3.1); for those with none (the `SharedSyntax/` home, the engine seam of decision 5,
   `JSGlobal.cs`), `design-1-1c.md` section 3.1a writes out the route inside the compiler folder each has, or that none
   fully has, with its cost, and they are put to the owner as Q-155-53 (questions writer), since the re-plan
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
   Q-155-52 is answered with its first or third option** (answered 95a, the first) (drafted from `design-2.md` section 6.1: whether new probes of
   K14's shapes, and of dynamic functions, stay clear of 89a's not-taken "Re-write the sets on paper"; the dated text
   under 89a no longer speaks of it); (f) the three new texts (EA0007, EE0171) as messages. 89a's "written and hashed
   before any run" means the 3a and 3b designs' new probes exist before RB-4 too. *Not taken:* the bundle's probes alone
   (K14's and FF6's shapes would then go unchecked at step d). **Written at RB-1b (2026-12-11)** under 94a, 95a and
   99a: `s155/b1probes/` (78 probes in `probes/` with node v22's answers, `manifest.tsv` with each probe's purpose and
   design basis, `SHA256SUMS`; four snippets with expected rows in `snippets-1-2/`; six probes held for Q-155-57 in
   `held-q155-57/`; the window-1 check, no hit, in `work/window1-check.out`). Departures from this decision's list, each
   with its reason in the manifest or below: (a)'s destructured catch is held (node refuses it; Q-155-57); (b)'s eval in
   a static block naming `arguments` is held (node refuses it; Q-155-57), its `new.target`, `super` forms kept; (c)'s
   heritage probe is held (Q-155-57); (f) EE0171's message is a module's, which v13's step d (`run_probes.sh
   --script-host`) cannot run, so it is left to step a's K message; sloppy duplicate parameters of generators and async
   functions are not B-1 probes (under 99a they would DIFF at commits 1 and 1a; step a and the vectors read them);
   (b)'s "each by a direct and an indirect eval" is met for three shapes only (`ff6-field-indirect-arguments`,
   `ff6-derived-ctor-indirect-super-call`, `ff6-method-indirect-super-property`): the static block's, the base
   constructor's and the field's `new.target` and `super` forms have a direct form alone, since an indirect eval's code is
   global code wherever it is called, so its twin of each would read the global code's answer again, which the three
   twins already read [recorded by RB-1b's fixer, on the probes review]. The snippet set holds 71 rows: RB-1b's fixer
   dropped `fk-closure-in-default` (FF4's shape, V010's; Broiler.JS answers otherwise until commit 3 corrects it, so it
   would fail the development checks of commits 1 and 2 and its snippet would move at 3a's or 3b's step d). **One set
   for RB-4** [RB-1b's fixer, on the answers-fidelity review]: v13 reads one `B1_PROBES` and one `B1_SNIPPETS` at every
   step d, and 94a, 95a and 89a require every snippet and B-1 probe hashed before RB-4; so the probes and snippets
   RB-2b's (3a) and RB-2c's (3b) designs call for are merged into `s155/b1probes/` (with their expected answers, the
   manifest and the sums regenerated) before the set is hashed for RB-4, or the session records that 3a and 3b add
   none; the set as written covers commits 1 and 2.

10. **The dated text under 89a** (`rb2a/dated-2026-12-11-window1-lost.md`) is reviewed with the designs, then fixed
    and its SHA-256 logged with the time before RB-4, committed to the backup branch at once (86a), and filed
    byte-identical by R1. It is not a revision of the rule, so it does not quote the rule whole. *Not taken:* filing it
    as the rule's tenth revision, quoting the rule whole (nothing in it changes the rule).

11. **Branch shape: route (A), taken by the owner's answer 97a** (reconciliation fixer, 2026-12-11; this decision first took (A), while
    RB-1's v13 is written for (B)). (A) `sjl-15-5` starts at `783e5759`; commits 1 and 1a; commit 2; then `main`
    (`18345e2b`) is merged in (docs only; tree-equal outside `docs/`, no gated step for it); then R1. (B) `sjl-15-5`
    starts at `18345e2b`; commits 1 and 1a; commit 2; no merge (contained); then R1. R1 is docs only under both
    (reading (p)'s public-api row, the redo's dated texts, a README note). A backup push follows every commit (86a).
    `design-2.md` section 3.0 gives each route's consequences for v13 (`WORK_BASE`, the 12-08 file's absent-at-reference
    allowance in the freeze re-read, `commit-candidate-v13.sh`'s single-parent rule and a merge procedure) and for the
    reference comparison; the point is Q-155-54 (section 6.2). Nothing is decided here.

12. **Step c.** No development timing measurement is taken as an input to step c; the designs keep every per-function
    and per-call read O(1) through maps built once, and 90a reads the gated takings. *Not taken:* a development timing
    check before the gated step, which would resemble 90a's not-taken "Measure first, then as 81a".

13. **Commit-message drafts and the trailers.** The designs' message drafts end with a placeholder line where the two
    trailers go, so that no design text carries a model identifier (this stage's rule: none in any file). At RB-2's
    acceptance each message block is copied into its own file (`message-1.txt`, `message-1a.txt`, `message-2.txt`,
    `message-merge.txt` (answer 97a), `message-r1.txt`), the placeholder replaced by the two
    trailers exactly, last, from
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

17. **The allow files of a move against the previous commit.** Q-155-55 was answered 98a ("Admitted and predicted"):
    the rows are now written in the designs (`design-1-1c.md` 8.4 for commits 1 and 1a, `design-2.md` 4.1 for commit 2;
    the two revised tests of 50a take no row, since they pass at both commits). As first drafted:
    each redone commit's moves against the commit before (1a's revised test, failed at 1 and passing; commit 2's
    `J000072`, `J001979`, `ee0097`, `ee0111`, `ee0147` and the two revised tests against 1) are written as rows of that
    commit's allow file before its first gated step, from the designs' predictions; RB-2 writes them at acceptance.
    *Not taken:* writing them now, before Q-155-55 is answered.

## How the answers combine

| Q-155-49 | Q-155-50 | Commits | Commit 1's step c |
|---|---|---|---|
| Recorded order, defects not re-made (rec.; **taken, 92a**) | Admit at 1, revise at 1a (rec.; **taken, 93a**) | 1, 1a, 2 | one admitted failure |
| Recorded order, defects not re-made | Revise it in commit 1 | 1, 2 (1a not made) | none |
| Recorded order, defects not re-made | Stop and ask at the run | 1, 1a, 2 | a stop to the owner (both takings failing, 90a) |
| Re-create each as recorded | any | 1, 1a, 1b, 1c, 2 | as Q-155-50 |
| One commit 1, then 2 | moot | 1, 2 | none |

## Owner questions (drafted in full; not sent)

**Superseded by `s155/questions-48/QUESTIONS.md`** (the questions writer, 2026-12-11), which holds one set of nine
unconditional questions for RB-1 and RB-2a, each in full with its Blocks line, the conditional questions and the
AskUserQuestion calls. This package's two drafts are there as **Q-155-49** (the recorded defects; was Q-155-51, its text
now without the paths outside the compiler folder, which are **Q-155-53**) and **Q-155-50** (commit 1's step c; number
and text kept but for cross-references). The JSON block that stood here is kept in
`rb2a/work/pre-q/SESSION-RESPONSE-rb2a-draft.md`.

**Blocks** (as that file gives them): Q-155-50 blocks, under its first option, RB-3 (v13's `mk-admit-v13.py` and
`check-step-v13.py` must read the one-row step-c list, `design-1-1c.md` section 9.1, reviewed and self-tested before
RB-4) and the dated texts logged before RB-4; under every option, RB-5a's commit 1 step c. Q-155-49 and Q-155-53 block
the acceptance of `design-1-1c.md` and the commit list and path-guard list of RB-5a's brief. Q-155-52 blocks the B-1
probe manifest hashed before RB-4; Q-155-54 blocks RB-5a's first gated step and commit 2's merge. Q-155-55 decides
whether each commit's predicted moves against the commit before need allow-file rows (decision 17).

**What each answer does.** Q-155-50's first option makes RB-2 write one more dated text and one-row list (outlined in
`design-1-1c.md` section 9.1), logged before RB-4 with the text under 89a, and RB-1 add v13's step-c reading; its
second moves the test revision into commit 1; its third leaves the stop to the run. Q-155-49's first option is the plan
`design-1-1c.md` details; its second switches to that file's sections 6.2 and 8.3; its third folds every change into
commit 1. Q-155-53's options re-cut `design-1-1c.md` sections 3.1, 3.3 and 10 to the routes chosen (section 3.1a).

### Q-155-57: B-1 probes where node v22 departs from the edition (drafted by RB-1b, 2026-12-11; not asked)

**Blocks:** the B-1 probe manifest, hashed before RB-4's first locked step (so RB-4). Under its first, second or third
option the probes it names are added to `s155/b1probes/probes/` (with their expected answers, the manifest and the sums
regenerated) before the set is hashed; under its fourth the set stays as written. *Revised by RB-1b's fixer* on the
probes and answers-fidelity reviews: the heritage probe's source was misstated (test262 pins only a static form, which
node also refuses), so it moves to the probes read from the specification's text alone; the recommended option now
keeps 95a; the arrow probes' likely DIFF at the reference and at every commit is stated.

**Question (as asked):**

> SJL-15.5 (Q-155-57): your 95a and 99a read each new B-1 probe against its hashed expected answer, and 95a writes the K14 and dynamic-function probes 'with node v22's answers'. For six shapes the designs call for, node v22 departs from the edition the redo's commits are held to. Pinned by a test262 file at ccaac100: a var arguments declared by an eval in a parameter initialiser (node accepts; test262 asserts a SyntaxError). From your answer 32's merged words: an arguments read in an arrow before its block function named arguments (two probes, K14's shape; node gives undefined, the edition the outer arguments object). Read from the specification's text only: a private name used by an eval in a class's own heritage (node accepts it; test262 pins only a static form, which node refuses too), arguments in an eval in a static block (node refuses), and an eval's var naming a destructured catch parameter (node refuses). Hashed with node's answer, each would DIFF, and stop step d, at every commit that gives the edition's answer, so the set written holds none of them (78 probes); the six are held with both answers. Seen before writing: 95a, 99a, the designs' decision 9, the test262 files named, node v22's answers, Broiler.JS's BridgeScopes.cs at 783e5759, s155/b1probes/held-q155-57/. How should these six shapes be read?

**Options** (recommended first; each with its consequence):

- **"Add the pinned one (Recommended)"**: The parameter-initialiser probe (K13's shape, not a K14 or dynamic-function probe, so 95a's "with node v22's answers" does not reach it) joins the set with the edition's answer, `"SyntaxError"`, node's beside it in the manifest, hashed before RB-4; it is read MATCH/DIFF as 99a says. The reference most likely already refuses it [inference: K13's restricted-declaration check], so it would MATCH. The other five stay out; K14's arrow read before its block function is then checked at step d by no probe.
- "Add it and the two arrow probes": As the first, with the two K14 arrow probes at the edition's answer `"object|function"` from answer 32's merged words. This departs from 95a's "with node v22's answers". The reference most likely answers node's `"undefined|function"` [inference: BridgeScopes.cs L29 at 783e5759 skips the Annex B hoisting of arguments only in a non-arrow function], and no redo design moves K14 ("no row; expected no move"), so under 99a both would DIFF at the reference and at every commit: commit 1's step d would stop on them (or the conditional question on a reference DIFF would fire) unless a design moves them.
- "Add all six": As the second, with the heritage, static-block and destructured-catch probes too, whose edition answer rests on a paper reading of the specification with no pinned test (test262 pins only the heritage's static form, which node refuses too).
- "Leave them out": The set stays at node's answers only; these shapes go unchecked at step d (the parameter-initialiser shape is reached by test262 at step e; an arrow's read before its block function, K14's, by no step [inference]).

**Notes** (not part of the question):

- The held probes, with both answers, the edition's source and the design that calls for each:

| Probe | Edition's answer | Expected from | Purpose |
|---|---|---|---|
| `de3-catch-destructured-in-function` | 3 | the edition (node 22 answers "SyntaxError") | a var of eval code naming a destructured catch parameter (K4's flagged difference) |
| `de3-param-initialiser-var-arguments` | "SyntaxError" | the edition (node 22 answers "2"; pinned by test262@ccaac100 `test/language/eval-code/direct/func-expr-no-pre-existing-arguments-bindings-are-present-declare-arguments.js`) | K13's shape: a var arguments by a direct eval in a sloppy function's parameter initialiser (EvalDeclarationInstantiation meets the parameters' environment) |
| `ff6-static-block-arguments` | "ok" | the edition (node 22 answers "SyntaxError") | a direct eval in a static block: the block is a method but not a field initialiser |
| `pn1-heritage-own-name` | "SyntaxError" | the edition (node 22 answers "ok"; read from ClassDefinitionEvaluation's text only: test262@ccaac100 pins only the static form `class C extends class { x = this.#foo; } { #foo; }`, which node 22 refuses too) | a direct eval in a class's heritage does not see that class's own private names (ClassDefinitionEvaluation evaluates ClassHeritage with outerPrivateEnvironment) |
| `blockargs-arrow-non-simple` | "object\|function" | the edition (node 22 answers "undefined\|function"; answer 32's merged words; the reference likely node's [inference]) | in an arrow with non-simple parameters: before the block, arguments is the enclosing function's |
| `blockargs-arrow-simple` | "object\|function" | the edition (node 22 answers "undefined\|function"; as above) | the same arrow with a simple parameter list (the other branch of the reader) |

- Not offered: hashing node's answer for these six (each would stop a commit that gives the edition's answer).
- NEXT_Q after it: Q-155-58 (v13's `OWNER-QUESTIONS-v13.md` and spec section 9 read the same since RB-1b's fixer; the
  conditional questions of both packages take numbers from Q-155-58 when they fire). Q-155-7, -8, -9, -10 and Q-155-39
  keep their numbers. `held-q155-57/manifest-held.tsv`'s "expected from" column names each probe's source as above.

### Conditional (no number until it fires; it then takes NEXT_Q): a B-1 probe that DIFFs at the reference

**Fires** when RB-4's reference run shows, in its step d's `probes-b1.txt`, a B-1 probe that DIFFs against its
manifest (or has no reading) and that commit 1's design does not move to its manifest answer (v13 records it at the
reference as a `REFDIFF` line with a `FLAG`, spec-v13.md 2.6 item 3: *the session's reading* of 99a at the reference,
"recorded, not a STOP", which this question also puts to the owner); under 99a it would stop commit 1's step d. It
covers a probe 3a or 3b alone would move as well as one no design moves. It is asked before RB-5a, with the probe's
reference answer and node's.

**Question (as it would be asked):**

> SJL-15.5 (Q-155-NN): the reference run at 783e5759 answers B-1 probe <id> <reference answer>, where its hashed manifest holds node v22's <expected>; commit 1's design does not move it <and no redo commit is designed to | only commit <3a or 3b> is designed to move it>. The reference run recorded that DIFF without stopping, as the session read your 99a for the reference. Under your 99a a DIFF stops the step, so commit 1's step d would stop on it though commit 1 does not move it. Seen before writing: the reference's probes-b1.txt, the probe's manifest row and design basis. How should it be read?

**Options:**

- **"Stop as 99a reads (Recommended)"**: Nothing changes; commit 1's step d stops on the probe and comes to you as Q-155-7 with its answers.
- "Read it against the reference": For this probe alone, a dated text written before RB-5a reads it at each commit against the reference's answer (a move stops), its DIFF recorded; departs from 99a for that probe.

## Not done here

- No candidate, patch, brief, script or run; the briefs and scripts v13 are RB-1's and RB-5a's.
- The 3a and 3b designs (RB-2's other parts); the consequences of 89a for them are named in the dated text.
- The reference counts of steps a, b and d, which no surviving text holds; RB-4 takes them afresh.
- `s155/v13/` was not edited by RB-2a; the questions writer renumbered its cross-references to the one set (its spec's
  section 9, `OWNER-QUESTIONS-v13.md`, `config-v13.sh` comments and `scripts/README.md`).
- The backup commit and paths the dated text's `<BACKUP>`, `<P-RULES>`, `<P-INV>` and `<P-REPLAN>` named: **filled at
  RB-1b** with Broiler.JS `3beedd4f` (the backup branch's head, which the local scratch clone holds) and
  `sjl155-records/common-rules-1118-reconstructed.md`, `sjl155-records/loss-inventory.md`,
  `sjl155-records/b1-replan-draft.md`; its status paragraph is deleted and every quote re-cut and found byte-equal.

## Review findings and their outcomes (the RB-2a fixer, 2026-12-11)

Three read-only lenses reviewed the package: records fidelity (RF), design soundness (DS), dated text and questions
(DQ). **The question numbers in this table and the next are those of their time** (the questions writer's map: RB-2a's
first draft's Q-155-48 and Q-155-49 are now Q-155-50 and Q-155-49; this package's later Q-155-50 and Q-155-51 are now
Q-155-50 and Q-155-49; RB-1's Q-155-48 and Q-155-49 are now Q-155-55 and Q-155-48; `s155/questions-48/QUESTIONS.md` section 2). Each finding was checked against its source before it was acted on. Their scratch folders were removed after the
fix; what this package still uses from them is copied under `rb2a/work/` with its origin named (`acorn-refused-e.txt`).

| # | Finding | Outcome |
|---|---|---|
| RF1, DS1 | PR-155-6 misquoted; the facade (P) stayed model-off, so step a's P prediction could not hold | **fixed**: PR-155-6 and predeclared.md L68-70 quoted (`design-1-1c.md` section 1); `BridgeRequest` gains a per-request model flag set by `FastParser.ParseProgram`/`ParseModule` only (not `RequestFor`, which the token chains read; not `FirstStatementFrom` [S]); `FastParser.cs` declared with its record basis; `FreeNameScan`'s facade left at commit 10 (FC1) [S]; files table, not-touched list, message, step a and step c (parser tests, with their basis) re-derived. `code-map-1-2.md` L78, where the omission began, is left as written (an earlier reading of this stage, not a design); the designs carry the correction |
| RF2 | model identifier and e-mail in the message drafts | **fixed**: all five message blocks (1, 1a, 2, merge, R1) end with a placeholder; the trailers go only into the message files at commit time (decision 13) |
| RF3, DQ7 | Q-155-48 (now Q-155-50) narrowed 90a | **fixed**: "would fail that test at both takings of step c, which 90a sends to you as a stop (a fail-then-pass taking would be read as host timing)"; option 1 reads other step-c results as 90a does; 35c attribution removed |
| RF4, DS6 | commit 2 reads `FunctionFacts` that FF2's field 5 places at 3, unstated | **fixed**: field 5 quoted whole; the departure stated with its basis (VM item 2-5) and why it is not the owner's; alternative (b) with its cost; decision 8(b) made consistent (FF1: nothing at 2 forces `IsStrict`) |
| RF5, DS8 (counts) | negative counts: only annexB called open; unit unstated | **fixed**: unit not recorded; both readings [inference] given; all three left open for RB-4; the exclusion set labelled inferred from the count. DS8's own annexB re-count (6 parse, 9 runtime) differs from `escan`'s 7 and 8; the design cites `escan`'s and leaves both open |
| RF6 | e-step reach claims rest on an acorn scan that refused 720 files | **fixed**: `wide-check.py` part 2 checked the 720 by pattern (711 negative, 9 positive; no duplicate simple parameter in any function; no `eval` outside metadata); each e row says so |
| RF7 | Q-155-49 (then 51, now Q-155-49) did not put reading (i)'s condition | **fixed**: section 3.4 says the condition is read at commit 1's own comparison against the reference; Q-155-51's question and first option say so |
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
| DQ1 | Q-155-48/49 clash with RB-1's | **fixed within this package**: renumbered Q-155-50 and Q-155-51 (RB-1's keep 48 and 49, already in its scripts); decision 2 names RB-1's spec; Blocks rewritten. The reviewer's renumbering of all four as 48-51 with v13's texts edited is **not done**: this stage may not write `s155/v13/`, and RB-1's numbers stay valid as they are. **Superseded by the questions writer's one set** (Q-155-48 to Q-155-56) |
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
| V1 | question numbers clash with RB-1's live scripts (v13's `config-v13.sh` already uses Q-155-50 for the B-1 probe rule) | **left to the questions writer** (`s155/questions-48/`): not this fixer's task; **done** by the questions writer (last section). The designs keep this package's numbers and say so; the three new points below carry no number |
| V2 | dated text, "They" after the DQ5 sentence read as the D1/D2 snippets | **fixed**: "The new B-1 probes and snippets are listed ..." |
| V3 | dated text, the K14 probe plan says more than 89a | **fixed**: the plan is removed from the dated text, whose "Consequences named, not decided" now ends "This text says nothing of how their rows are checked otherwise; any move a gated step shows outside the list is still Q-155-7"; the plan is in `design-2.md` section 6.1 as a session proposal with three options for the questions writer; decision 9(e) is made conditional on it |
| V4 | paths outside the compiler folder with no record basis not offered as a choice | **fixed**: `design-1-1c.md` section 3.1a writes out, per path, the in-folder route and its cost: the `Compiler/Syntax/` home (D-1; two copies of the pieces, and the three texts in one or both); a compiler-held holder for a direct eval's records (no engine change); for the indirect eval's compile-only extent no route leaves both `JSContext.cs` and `JSGlobal.cs` unchanged without giving up reading (n) (route e2) or accepting a code-cache leak (route e3), and route e1 keeps the engine unchanged but still changes `JSGlobal.cs`. It is offered to the questions writer as a choice; decision 4 no longer sets the compiler folder aside |
| V4b | `design-2.md`'s branch base and merge | **made neutral**: section 3.0 describes (A) branch at `783e5759`, merge after commit 2, and (B) branch at `18345e2b`, no merge, with the consequences of each for v13 and for the reference comparison; decision 11 rewritten; section 6.2 drafts the point. Not chosen |

## Renumbering by the questions writer (2026-12-11)

The questions writer of the RB-1/RB-2a reconciliation wrote `s155/questions-48/QUESTIONS.md`, one set of unconditional owner
questions numbered from NEXT_Q = Q-155-48 in the order they block work, and updated every live cross-reference of
this package to it. Pre-edit copies: `rb2a/work/pre-q/` (`SESSION-RESPONSE-rb2a-draft.md`, `design-1-1c.md`,
`design-2.md`, `MANIFEST.sha256`). Nothing was built or run; `facts-1-2.md`, `code-map-1-2.md` and the dated text are
unchanged (the dated text cites only Q-155-44 to Q-155-47 and Q-155-7).

| New | Matter | Was |
|---|---|---|
| Q-155-48 | PR-155-20 in the redo | RB-1's Q-155-49 |
| Q-155-49 | the recorded defects of commits 1 to 1c | this package's Q-155-51 (the paths taken out) |
| Q-155-50 | commit 1's step c and 48d | this package's Q-155-50 |
| Q-155-51 | 89a's snippets at step d | RB-1, unnumbered |
| Q-155-52 | new probes of K14's shapes and of dynamic functions | `design-2.md` 6.1 proposal and v13's conditional on dynamic functions |
| Q-155-53 | paths outside the compiler folder | `design-1-1c.md` 3.1a proposal |
| Q-155-54 | the branch's base and the merge | `design-2.md` 3.0/6.2 proposal and v13's 5.8 |
| Q-155-55 | a move against the previous commit | RB-1's Q-155-48 |
| Q-155-56 | how step d reads the new B-1 probes | RB-1's provisional Q-155-50 |

Edits: decisions 2, 4, 9(e), 11 and 17, the package table, "How the answers combine", the owner-questions section
(now a pointer), "Not done here", and the mapping notes above the two findings tables; in `design-1-1c.md` sections 0,
2, 3.1a, 3.4, 3.7, 6.1 and 9; in `design-2.md` sections 0, 3.0 (also two stale references to v13, now its
`WORK_BASE_RULE` and the conditional NEXT_Q (main moved)), 4 and 6.

## Reconciliation fixer after the two reviews (2026-12-11)

Two read-only reviews (the v13 fixes; the question set) were checked and the findings that held were fixed, before
anything gated ran; pre-fix copies are in `rb2a/work/pre-fix-recon/`. In this package: decision 4 now opens "As
drafted (not chosen: Q-155-53)"; decision 13 marks `message-merge.txt` as used under Q-155-54's first option only;
"How the answers combine" carries Q-155-50's shortened first label ("Admit at 1, revise at 1a"), and the
Q-155-49 × Q-155-53 combinations are in `s155/questions-48/QUESTIONS.md` section 5; `design-1-1c.md`'s path table no
longer labels the home [S] (it is drafted, Q-155-53), and its sections 2, 7 and 9 carry the shortened label;
`design-2.md` route (B) states the docs-read check (none of the 258 paths is read from a candidate's tree), which the
first text left open. `facts-1-2.md` is unchanged (RB-2a's verifier recorded its sum, `c24cc5fc...`; its section 13
drafts keep their first numbers, mapped in `QUESTIONS.md` section 2). The trailer finding on `rb2a/work/` was checked:
every exact first trailer line there had already been replaced by a marker by the RB-2a fixer
(`rb2a/work/pre-fix/SUMS-before-redaction.txt`); only the session-link trailer line remains in six work files, and it
holds no model identifier and no e-mail address. `s155/rb2a-report.md` line 6 (outside this package) quotes a model
identifier and an address; it is the session's to redact.

## RB-1b updates (2026-12-11, after answers 91a to 99a)

Paper only; nothing built or run but node v22 (the edition oracle) and python3 -I. Pre-edit copies of the four edited
files: `rb2a/work/pre-rb1b/`; edit scripts `rb2a/work/fix-rb1b/edit-designs.py`, `edit-response.py`; builder of the 93a
text `rb2a/work/build-stepc-dated.py`.

| Answer | Where it lands |
|---|---|
| 92a | `design-1-1c.md` sections 0-3.7, 6 and 8.1: commits 1 and 1a, 1b and 1c not made; reading (i) at commit 1's comparison; reading (o)'s warning stop from commit 1 |
| 93a | `rb2a/dated-2026-12-11-commit1-stepc/` (dated text and one-row list in v13's step-c form, `SHA256SUMS`); `design-1-1c.md` sections 7, 8.1 step c, 8.4; `design-2.md` R1 |
| 94a, 95a, 99a | `s155/b1probes/` (probes, held probes, snippets, manifests, window-1 check); `design-1-1c.md` 8.1 step d; `design-2.md` section 4 step d and 6.1; decision 9 |
| 96a | `design-1-1c.md` sections 3.1 and 3.1a: the route as drafted, the other routes recorded as not taken |
| 97a | `design-2.md` section 3.0 (route (A)), R1 and its message; `design-1-1c.md` section 8; decisions 11 and 13 |
| 98a | `design-1-1c.md` section 8.4 (commits 1 and 1a), `design-2.md` section 4.1 (commit 2); decision 17 |
| 89a | `rb2a/dated-2026-12-11-window1-lost.md` fixed: placeholders filled with backup commit `3beedd4f` and its paths, status paragraph deleted |

New owner question: Q-155-57 (above), drafted, not asked; NEXT_Q after it Q-155-58. One conditional question (a B-1
probe that DIFFs at the reference) drafted with no number.

## RB-1b's fixer (2026-12-11, on RB-1b's three reviews: answers fidelity, probes, v13 regressions)

Paper only; nothing built or run but node v22 (the edition oracle, to regenerate the probe and snippet sets) and
python3 -I. Pre-fix copies: `rb2a/work/pre-fix-rb1b/`, `s155/b1probes/work/pre-fix-rb1b/`, `s155/v13/work/pre-fix-rb1b/`;
edit scripts `rb2a/work/edit-rb1b-fix-design.py`, `rb2a/work/edit-rb1b-fix-response.py`.

| Finding | What changed |
|---|---|
| step-c message `glob:*SyntaxError*` would match no trx message | the list's message is `glob:*'super' keyword unexpected here*` (EE0075's text; v13 `STEPC_ADMIT_MSG`), read from code at 783e5759 and stated in the dated text as the session's reading; its sums renewed in `design-1-1c.md` section 7 |
| the step-c dated text's citations and labels | records cited as `132d34cf:sjl155-records/common-rules-1118-reconstructed.md` (the backup commit holding the records at `50d2412b`; checked from its objects); 98a's clause quoted and labelled; item 3's sentence labelled |
| the window-1 text's "Written" paragraph | says it was fixed after answers 91a to 99a were given and seen |
| snippet row `fk-closure-in-default` (FF4's shape) | dropped; snippets regenerated (71 rows); `design-1-1c.md` 8.1 step d and `design-2.md` step d say so; every other row checked against FF4, FF5, NE1, DE3 (V046) and EE1 |
| Q-155-57's heritage source and recommendation | regrouped (one pinned, two from merged words, three from the text); the recommended option keeps 95a; the arrow probes' likely DIFF stated; `manifest-held.tsv`'s "expected from" column mirrors it |
| V046-kind probes named; the conditional's trigger | `design-1-1c.md` 8.1 step d names the three probes and `msg-ea0007-indirect-let`; the trigger is "that commit 1's design does not move" |
| 99a at the reference | stated as the session's reading in spec-v13.md 2.6 item 3 (and implemented: `REFDIFF`, `FLAG`), cited from `design-1-1c.md` and this question |
| question numbering | Q-155-57 drafted here; v13's NEXT_Q set to Q-155-58 to agree |
| decision 9(b)'s indirect twins; one set for RB-4 | the partial coverage recorded as a departure; RB-2b's and RB-2c's probes and snippets merged into the one set before it is hashed for RB-4, or recorded as none |
