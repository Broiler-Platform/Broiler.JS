# Bundle SJL-15-001's decision rule (Broiler.JS), revised on 2026-12-05, after SJL-15.5's commits 1a and 1b, their scratch steps and the first scratch step of commit 2's candidate were seen and before commit 1c and any run of part I: two sloppy parse-corpus variants admitted by row beside the predeclared list with two compiler tests' revision named, the rows of the window-1 probe items of 2026-12-04b confirmed, and answer 46a's two literals held to one file, as the owner's answers 50a to 50c of 2026-12-05 name, and nothing wider

**Written:** 2026-12-05, at milestone SJL-15 (work package SJL-15.5), read at Broiler.JS
`783e57592d09ac4410a169de6300fb8b7c9e7400` (Broiler-Platform/Broiler.JS#1156, corpus revision 45; `origin/main`, fetched
the same day, unmoved) and at SJL-15.5's local branch `sjl-15-5`, whose commits are `9b31b903` ("commit 1"),
`a7c25740ec2eff784eda6bd42e40d2991e9c86f8` ("commit 1a", made 2026-12-05T00:32:56Z) and
`503df57ac9b000f05b5d4d1610b8326c08f8204a` ("commit 1b", made 02:03:29Z), nothing pushed. It is written **after commits
1a and 1b and their gated scratch steps a to e were seen, and after the gated scratch step a of commit 2's candidate was
seen**: commit 1a's steps from 2026-12-04T23:23:04Z to 2026-12-05T00:31:48Z, on its candidate `7aad16d4`; commit 2's
candidate `e44f57f71435e11a904d6f9a258c41a26a0ee2e9` (a dangling object over commit 1a, never committed), its step a from
00:33:21Z to 00:38:00Z, which stopped the stage; commit 1b's steps from 00:55Z to 02:03Z, on its candidate `4ebb3055`;
and a verifier's steps a to e at commit 1b from 02:06Z to 03:12Z, which found the same answers. Each was taken in
scratch, outside this bundle, from a clean `git archive` of the commit, one at a time, and compared with A-2's reference
at `783e5759` and with the commit before it, in the steps the revision of 2026-12-04b names (step a, the parse-corpus
tool of bundle `sjl-12-001` at the configurations P and K; step b, its `--dump`, the codes reading aid, part C's
comparison by the draft classifier and the test classes [`inputs/closure-suites.txt`](inputs/closure-suites.txt) names;
step c, the compiler, parser and integration test projects; step d, the engine-level vectors, this bundle's probes and
window 1's probe sets; step e, three subsets of test262 with negative tests, in both variants). It is written **before
commit 1c** (the next commit, which the session's reading (o) below names) **and before any run of part I**. None of
these is a run of this rule: the rule reads "**No run is taken before the base it names exists**: an output taken at
another commit, a "before" output at the rule commit among them, is not a run of this rule and decides nothing."
(`decision-rule.md:81-83`), and SJL-15.5's base commit does not exist. Seen before it was written, besides those runs:
the revisions of 2026-12-03, 2026-12-03b, 2026-12-03c, 2026-12-04 and 2026-12-04b and what each says it saw; SJL-15.5's
predeclared list of expected differences with its addendum of 2026-12-04b (scratch, hashed before the runs it bounds);
the stop record of commit 2's candidate and its addendum, and the reviews of commit 1a; and readings of this repository's
tree at `783e5759`, `a7c25740` and `503df57a` by `git show`. **Owner:** the Broiler.JS maintainer. **Reviewer:** none;
every role is one person (the programme's EX-30), and this revision does not claim that anyone independent has read it.

**When it was fixed, and when it is filed.** This text was fixed, and its SHA-256 logged with the time, before commit
1c was made, built or compared, and before any run of part I; its companion list (item 1 below) was logged with it. It
is filed byte-identical to the text so logged, with the revisions of 2026-12-03c, 2026-12-04 and 2026-12-04b, on a
records branch that merges before the base commit exists, so that the logged SHA-256 shows that nothing in it was
changed after any SJL-15.5 scratch run or comparison taken between its logging and its filing; those runs and
comparisons are seen as they are taken.

**Whose decision.** This revision is filed by the owner's answers 50a, 50b and 50c of 2026-12-05, answers of the owner's
own, not ones taken under the owner's direction of 2026-10-18, given after commits 1a and 1b, their steps a to e and
commit 2's candidate's step a were seen. Each is quoted below exactly as the session's record of the owner's answers
holds it: the question, the chosen option's label and text, and the labels of the options not taken. The three session
readings (n), (o) and (p) recorded with them are quoted in the same way and are **the session's**, taken under the
owner's direction of 2026-10-18, which the owner may overturn. Everything this file says beyond those words, namely the
rows of the companion list, the citation of the specification, the places of the deleted check and of the two tests,
and where in the earlier revisions each item stands, is the session's reading of the chosen options, labelled where it
stands, and the owner may overturn it.

50a (2026-12-05, after A-3 part 2's commits a7c25740 (1a) and 503df57a (1b), their gated steps a-e and commit 2's candidate e44f57f7 step a were seen; Q-155-21, duplicate parameters in sloppy async and generator functions): Asked: "SJL-15.5's commit 2 deletes Broiler.JS's own early-error checks. Its candidate moves two sloppy-mode inputs at K from refused to accepted: J000072 `async function f(a, a) {}` and J001979 `function* g(a, a) {}`. The base refused them through its duplicate-parameter check. The spec requires unique parameters for these functions only in strict code (ECMA-262 15.5.1, 15.8.1), so the library accepts them, and their strict variants stay refused. The hashed list allows no K move from refused to accepted except under K4, so the stage stopped. Two compiler tests assert a throw for exactly these cases. How should this be handled?" Chosen: "Admit + tests to strict (Recommended)" — "A dated text admits the two sloppy variants by row (refused to accepted, the deleted check). CompilerTests.Duplicate_Params_Rejected_In_Generators and ..._In_Async_Functions put their program under "use strict", with a dated comment, so they still check a rejection the spec requires." Not taken: "Admit + tests expect accept"; "Keep them regressions".

50b (2026-12-05, same time; Q-155-22, 48b's rows): Asked: "Your answer 48b admitted window 1's moved probes "each with its row (EE0162, EE0131/EE0138's kind)". That wording was mine, written loosely in the question. Reading the library's source, the stage gave each item its own row: EE0075, EE0076, EE0138, EE0130, EE0121, EE0015 and EA0009. For example, `arguments` in a field initialiser is EE0130, not EE0131. These rows come from reading the source, not from a run. Which rows stand?" Chosen: "The rows read from source (Recommended)" — "A dated note says 48b's parenthetical named the kinds loosely, and the addendum's per-item rows (EE0075, EE0076, EE0138, EE0130, EE0121, EE0015, EA0009) stand as the rows. The items and answers admitted do not change." Not taken: "Only the rows 48b named".

50c (2026-12-05, same time, before any part I run; Q-155-23, 46a and two files): Asked: "Your answer 46a admits 44a's two exception messages "wherever those exact two literals stand in CreateClass.cs at the after commit (or the file the commit moves them to, named in the records)". If the port moved the two literals to two different files, does 46a still admit them? The session reads it narrowly for now: both in one file." Chosen: "One file only (Recommended)" — "Both literals must stand in CreateClass.cs or in one file the commit moves them to, named in the records. If they are split across two files, they are not admitted." Not taken: "Each in its own file".

Session readings under the 2026-10-18 direction at the same time (alternatives recorded): (n) commit 1b's narrowing stands: an indirect eval's empty list of caller records is held around its own compile only, so compiles started while its code runs get none (alternative: 1a's extent, held through evaluation); (o) commit 1b's four new CS0419 warnings (ambiguous `<see cref="Eval"/>` at JSContext.cs:2290, :2785, :2786, :2789) are fixed by a new commit 1c qualifying the crefs, gated a-e, before commit 2 (alternative: fold into commit 2); from here every A-3 step also fails on any new build warning against the reference; (p) the owed `docs/public-api.md` row for the `DirectEvalSupport.Execute(..., string[] callerScopes, ...)` overload goes in A-3's records commit (alternative: in commit 1c).

Answers 50a to 50c are carried here as the session's record of them says ("carried in one dated text
s155/a0/texts/decision-rule-revised-2026-12-05.md with a second addendum, quoting them verbatim, written after these
runs were seen and before commit 1c"). It changes no rule of Broiler.VM's or of any other bundle.

**The rule revised** is [`decision-rule.md`](decision-rule.md) as blob `0ea0ace2a2f2a180bbf037cdc84c35a4b4c9b77e`
(SHA-256 `61f73147e40ca4c8e59a3508239e92562449a95b2ce0efec08c7b6439adb0f12`), as revised on 2026-11-17 by
[`decision-rule-revised-2026-11-17.md`](decision-rule-revised-2026-11-17.md), blob
`e97aa70b71cd030b74905a5fd64601aa5b7de1be` (SHA-256 `28921ea017580b8d0aa93e13db0cdaff110b0920700b1330437b97afbbb27110`),
on 2026-12-03 by [`decision-rule-revised-2026-12-03.md`](decision-rule-revised-2026-12-03.md) (SHA-256
`fc6eb39f1c15592de6df5cb52bcf215813e23ed882c01ffafc9fd88f141d1d33`),
[`decision-rule-revised-2026-12-03b.md`](decision-rule-revised-2026-12-03b.md) (SHA-256
`5daa66329699310644630cf727e660203b1f4cb27543dbcfe6cf6c1e2cbd4922`) and
[`decision-rule-revised-2026-12-03c.md`](decision-rule-revised-2026-12-03c.md) (SHA-256
`c9321be1e0b87ad26f9c9440736e3e2e0c77886518205a07e19d9249035a2fd4`), and on 2026-12-04 by
[`decision-rule-revised-2026-12-04.md`](decision-rule-revised-2026-12-04.md) (SHA-256
`e1ef476967e4ce9913b2ac128a1fcbb8b2aa307996ae62441655631e68e31215`, logged 2026-12-04T11:27:19Z) and
[`decision-rule-revised-2026-12-04b.md`](decision-rule-revised-2026-12-04b.md) (the owner's answers 46a and 48a to 48d;
SHA-256 `4fa6af5b06cd9ffd64691f34a94ef3c66957ca99049f4dd2cf5756299e67e0f5`, logged 2026-12-04T23:18:07Z, before commit
1a). **This is the rule's seventh revision.** It revises the revision of 2026-12-04b only where answers 50a to 50c say
(items 1 to 3 below); the revisions of 2026-12-03, 2026-12-03b, 2026-12-03c, 2026-12-04 and 2026-12-04b stand
otherwise. The rule is quoted whole at the end of this file, as the revision of 2026-11-17 quotes it, and no earlier file
is edited, as the rule's section "Revisions" requires. **Its name** is the rule's file name with `-revised-` and the
date; the name decides nothing.

**The rule commit is unchanged.** The revision of 2026-11-17 reads the rule commit as "the last commit on this branch
that changes `decision-rule.md` or this file, with the merge that brings it into the default branch" (its matter 3).
This file changes neither, so the rule commit stays `98f2590db19457972d3b2d6f58c26fbf78b991fb`, brought into the
default branch by `e4e45d3878f4af6ebf4d3bad287abbd1792e1254` (Broiler-Platform/Broiler.JS#1120), as the revisions of
2026-12-03c, 2026-12-04 and 2026-12-04b say.

**When it was written, and what that makes it.** The rule's section "Revisions" reads, whole: "A rule revised after any
run it judges has been seen is a new dated file in this directory. It quotes this one whole and says it was written
afterwards, and its decision is then weaker evidence. A revision written before any run it judges, as the population of
part D may need, is a new dated file of the same kind, which says so." (`decision-rule.md:225-227`). No run of this rule
has been taken, so this file is written before any run it judges; but it is written after scratch runs were seen,
commits 1a and 1b's steps and commit 2's candidate's step a, none of them a run of this rule, and the section names no
such run. As the revisions of 2026-12-04 and 2026-12-04b did, this file states when it was written, and **whether its
decision is weaker evidence because it was written after those scratch runs were seen is left to the owner**.

## Why it is written

SJL-15.5's commit 2 (the compiler's own early-error checks deleted, the library reporting them at the parse with the
model on) was drafted over commit 1a as a candidate, `e44f57f7`, and its step a was compared in scratch with A-2's
reference and with commit 1a. Two parse-corpus variants moved at the configuration K from refused to accepted, which
the hashed predeclared list (`SCRATCH/sjl-rest/s155/a0/list/predeclared.md`, SHA-256
`0cde59d397a0ff77c2e0d1ab9fa742fce4d6bae82c1cc2595097d6210965740f`, with its addendum of 2026-12-04b) does not hold:
its section 3.3 reads "**No K move from refused to accepted**, but under K4's reading (section 7)", and K4 is DE3/EA0007,
not a duplicate parameter. The stage stopped before commit 2 (answer 50a). The review of commit 1a and of the revision
of 2026-12-04b found two loose places in that revision: the rows of the window-1 probe items its companion list gives
are not the ones answer 48b's parenthetical names (answer 50b), and its reading of answer 46a let the two literals stand
in two files (answer 50c).

## What changed

1. **Two sloppy parse-corpus variants admitted by row, refused to accepted at K** (answer 50a). Like items 2 and 3 of
   the revision of 2026-12-04b, this item admits entries beside SJL-15.5's predeclared list, not a class of this rule:
   they are written in the companion list `SCRATCH/sjl-rest/s155/a0/list/predeclared-addendum-2026-12-05.tsv` (SHA-256
   `b5b5ea498f3a34b6cc12e08158a1abed70b6281dd62185f8c01edc76cc9f4857`, logged with this text), and from its logging on "the hashed predeclared list" is `predeclared.md` with
   the addendum of 2026-12-04b and this second addendum; neither earlier file is edited.

   - **The variants**, as commit 2's candidate's step a gives them against A-2's reference (`ref/a`) and against commit
     1a, each at the configuration K refused at `783e5759` (and at commits 1, 1a and 1b) with
     `Broiler.JavaScript.Runtime.JSException:SyntaxError`, `Duplicate parameter name not allowed in this context`, and
     accepted at commit 2's candidate; at P each is accepted at both:
     - `J000072` sloppy, `async function f(a, a) {}` (the program of the test
       `CompilerTests.Duplicate_Params_Rejected_In_Async_Functions`);
     - `J001979` sloppy, `function* g(a, a) {}` (the program of the test
       `CompilerTests.Duplicate_Params_Rejected_In_Generators`).
   - **The cause** is the check commit 2 deletes with `SyntaxValidation`: at `783e5759`,
     `Broiler.JS/Broiler.JavaScript.Compiler/SyntaxValidation.cs:768` throws that message wherever a function is strict
     or is an arrow, a generator, an async function, a method or has non-simple parameters, and has a duplicate
     parameter name (`:761-768`). The library, which reports the early errors once the check is gone, accepts both
     programs.
   - **The specification** (the session's reading, which the owner may overturn): ECMA-262 15.5.1 (generator function
     definitions) and 15.8.1 (async function definitions) apply the early errors of UniqueFormalParameters to the
     function's FormalParameters only where "the source text matched by FormalParameters is strict mode code"; both
     parameter lists are simple, so in sloppy code a duplicate name is no early error and both programs are valid. The
     move is toward the specification. No row of `corrections.tsv`, `class-t.tsv` or `class-e.tsv` names an
     acceptance, so the two are admitted by row, as answer 50a says, and not by a class.
   - **Their strict variants stay refused**, at P and at K, at the base and at commit 2's candidate, the library
     refusing them with `scope.parameter.duplicate` (`JSE1580` for `J000072`, `JSE1530` for `J001979`, as the codes
     reading aid gives them at the base and at commit 1b). A strict variant that moves is not admitted.
   - **The two tests' revision, named.** At `783e5759`, `CompilerTests.Duplicate_Params_Rejected_In_Generators`
     (`Broiler.JS/Broiler.JavaScript.Compiler.Tests/CompilerTests.cs:2895-2899`) asserts that `function* g(a, a) {}`
     throws, and `CompilerTests.Duplicate_Params_Rejected_In_Async_Functions` (`:2902-2906`) that
     `async function f(a, a) {}` throws. They are revised **in commit 2**: each puts its program under `"use strict"`,
     with a dated comment quoting the old line, and nothing else in them changes; they still check a rejection the
     specification requires. The tests are not among the closure-sensitive suites part D reads
     (`inputs/closure-suites.txt`), so `decision-rule.md:136`'s listing of revised tests does not reach them; they are
     named here as answer 50a's chosen text says.
   - **How part C reads them.** The draft classifier gives a K move from refused to accepted no class ("refused at the
     base, accepted after: no class admits it"); answer 50a admits these two to the list by row, and changes no class.
   - **Nothing else widens**: no other K move from refused to accepted, no other variant of these inputs, no move of
     their strict variants, and no other test.

2. **The rows of the window-1 probe items of 2026-12-04b stand as its companion list gives them** (answer 50b). Item 3
   of the revision of 2026-12-04b admits seven items and one message of window 1's probe set `s07/rv-corr/probes`, each
   with a row its companion list (`predeclared-addendum-2026-12-04b.tsv`, SHA-256
   `d7e5d019030cf42613b16ee75b864fdb07dba94d849f8ed2d43253f05670fb8d`) gives as the session's reading of the library's
   source: `k04-dynfn.js` item 8 EE0075 and item 22 EE0076; `k06-early.js` items 26 EE0075, 45 EE0138, 46 EE0130, 60
   EE0121 and 61 EE0015; `k09-gate-forms.js`'s message EA0009. Answer 48b's chosen text named the rows by kind, "(EE0162,
   EE0131/EE0138's kind)". *As it now reads* (answer 50b's chosen text): that parenthetical named the kinds loosely, and
   the companion list's per-item rows stand as the rows; the items and answers admitted do not change. The rows are read
   from the source, not from a run, as that list says. *The session's reading*, which the owner may overturn: the words
   "eight window-1 probe items" in the revision of 2026-12-04b's title and in its sections "What it does not admit" and
   "What it decides" count the seven items and `k09-gate-forms.js`'s message, which is the whole program's uncaught
   error, not an item.

3. **Answer 46a's two literals stand in one file** (answer 50c). Item 1 of the revision of 2026-12-04b admits, by answer
   46a, the two string literals `"JSClassStaticPropertyValidator.Validate(KeyString) not found"` and
   `"JSClassStaticPropertyValidator.Validate(JSValue) not found"` wherever they stand in
   `Broiler.JS/Broiler.JavaScript.Compiler/Declarations/FastCompiler.CreateClass.cs` at the after commit, or in the file
   the commit moves them to.
   - **What it read, as the session's** (its lines 135-137 in the body): "the file the commit moves them to" "is read of
     each literal alone, so the two may stand in different files if the records name both".
   - **As it now reads** (answer 50c's chosen text: "Both literals must stand in CreateClass.cs or in one file the
     commit moves them to, named in the records. If they are split across two files, they are not admitted."): both
     literals are admitted only where both stand in `FastCompiler.CreateClass.cs`, or both in one other file the after
     commit moves them to, which the records of SJL-15.5 name with its path and lines. *The session's reading*, which
     the owner may overturn: where the two stand in two files, neither is admitted. Item 1's other readings (each
     literal admitted once, so that another occurrence of the same text is "a third copy"; "a changed text" is any
     difference in the literal's characters) stand.
   - **Where they stand now.** At commit 1b (`503df57a`), which does not change that file, both stand where they stood
     at `783e5759`, at its lines 104 and 107.

4. **Nothing else changes**: parts A to J; every line of the revisions of 2026-12-03, 2026-12-03b, 2026-12-03c,
   2026-12-04 and 2026-12-04b but where items 1 to 3 say; the header, the classes E, T, C1 and M and their tables; the
   commits the rule names; `predeclared.md` and the addendum of 2026-12-04b, which stay as hashed. The session's
   readings (n), (o) and (p) are no class or row of this rule; they are quoted because they were recorded with answers
   50a to 50c, and (o) names commit 1c, the commit before which this file is fixed.

## What it does not admit

- Any K move from refused to accepted other than the two variants item 1 lists, or any other move of `J000072` or
  `J001979`, their strict variants among them.
- Any other revised test, or any other change to the two revised ones.
- Any other row for the window-1 probe items, or any other window-1 probe move.
- Either of answer 44a's literals in a file the records do not name, the two in two files, a third copy or a changed
  text.

## How it reads

- **By row, and nothing wider.** Answer 50a admits two listed variants by row and names two tests' revision; answer 50b
  confirms listed rows; answer 50c narrows a reading. None admits a kind.
- **It is written after scratch runs were seen.** Commits 1a and 1b's steps and commit 2's candidate's step a were seen
  before it was written; it says so, and leaves to the owner whether that makes its decision weaker evidence.

## What it decides, and what it does not

- **It decides** that the two sloppy variants of item 1 are admitted by row beside the predeclared list, and names the
  revision of the two compiler tests made in commit 2; that the rows of the companion list of 2026-12-04b stand; and
  that answer 44a's two literals are admitted only in one file.
- **It does not change** any class, table, tolerance or bound of the rule or of its earlier revisions, and adds no row
  to the corrections.
- **It is written before any run of part I and before commit 1c**: in the words of the rule's section "Revisions", "a
  new dated file of the same kind, which says so".
- **It does not decide** whether its decision is weaker evidence; that is the owner's. The session's readings it labels
  are the owner's to overturn.
- **It takes no reading** of any part and declares nothing met.
- **The alternatives not taken** in answers 50a to 50c are the owner's, quoted above.

## The rule, quoted whole as it stood when this revision was written

````markdown
# Bundle SJL-15-001's decision rule: Broiler.JS on the shared semantic model, judged by test262 per path, by the model merges' identity, by the parse corpus across the cut-over, by the closure-sensitive suites, by the `semantics` vectors, by the home's three clauses, by fuzzing, by the deletion search and by this engine's compile measurement

**Written:** 2026-11-17, at milestone SJL-15 (work package SJL-15.1, Broiler.JS's half) of the shared JavaScript
libraries programme, with this repository's `docs/roadmap/SharedLibraries.md` sections "Static semantics (SJL-15.1)" and
"Shared static semantics (SJL-15)" and Broiler.VM's JSD-0088, before any change it judges exists: no semantic model
beyond the declarations walk SJL-13.2 began, no model merge, no cut-over of this engine's compiler and no deletion.
Committed in the same change: [`corrections.md`](corrections.md) with its tables (the classes E and T and the corrections,
each by row, before any run), [`inputs/closure-suites.txt`](inputs/closure-suites.txt) (part D's suites), and this
engine's column of the correspondence, [`correspondence-broiler-js.md`](correspondence-broiler-js.md), with its probes.
**Milestone judged:** SJL-15, `Broiler.VM/docs/javascript-shared-libraries/milestones/sjl-15-static-semantics.md`: its
home clauses 1 ("The semantic model is implemented under the contract."), 2 ("Every catalogue row is covered.") and 3
("Rule SL9 and the Native AOT probe pass."), and its Broiler.JS clauses 10 ("Its scope analysis and its scattered early
errors are gone, and the compiler reads no bridged tree.", as revised at SJL-14.1 by decision D41) and 11 ("test262 per
path meets the rule. Every correction is listed."); and SJL-15.6's items for this engine: its closure-sensitive suites,
fuzzing and its own measurement. **Owner:** the Broiler.JS maintainer. **Reviewer:** none. Every role this rule names
is held by one person (the programme records this as Broiler.VM's exception EX-30), and this rule does not claim that
anyone independent has read it.

**What this file is.** Ten predeclared decisions, one per part, each of one evidence class. Part A is template T2, part E
template T3 and part J template T5; part B is an identity, part C the parse corpus across the cut-over with bundle
`sjl-12-001`'s tool, part D the closure-sensitive suites, part F the home's clauses 1 and 2, part G the home's clause 3,
part H fuzzing (layer L9) and part I the deletion search. Each part decides alone, and no part reads another's verdict.
It holds no figure: where a count matters, it names the file that fixes it. The bundle has a `manifest.json` at its
evidence step (decision D56).

**SJL-13's and SJL-14's rules, applied to the semantic half.** The milestone's SJL-15.1 says "The rules are those of
SJL-13 and SJL-14, applied to the semantic half". This rule reads that so: bundle `sjl-14-001`'s parts A (test262 per
path), B (identity), D (the parse corpus across the cut-over), J (fuzzing), K (the deletion search) and I (the
measurement) are applied to SJL-15.5's cut-over, each named below where it applies, with its classes; bundle
`sjl-13-001`'s parts B (the vectors at library level), C (determinism), D (the Native AOT probe), E (the rules) and H
(the contract's checklist) are applied to the model at the library commit for the home's clauses. **Decision D52 binds
SJL-15.2's model merges**: before this engine's SJL-14 cut-over (window W2 of bundle `sjl-14-001`), each is a dark
window of SJL-14, judged by part B of bundle `sjl-14-001`'s rule, not by this one.

**The correspondence this rule classifies by** is Broiler.VM's `docs/evidence/sjl-15-001/correspondence.md`, its rows
named by their letters (SC, DE, AB, FF, RS, LB, PN, MR, NE, FC, EE, SL), with this engine's column as
[`correspondence-broiler-js.md`](correspondence-broiler-js.md) gives it (decision D-js-column).

**The classes** (decisions D45 and D64, its second half, as decision D-js-timing lists them), named before any run with
their rows in [`corrections.md`](corrections.md):
- **E, early-error stage** - an input this engine accepts at entry point P (the parse alone, through the bridge or, after
  SJL-15.5, the library) at the base and refuses at P after, refusing it at K (the whole compile) at both, with a
  SyntaxError whose shared code is a `semantics` row of the stage table that this engine checks in a compiler stage
  ([`corrections/class-e.tsv`](corrections/class-e.tsv)). The model reports at the parse what this engine checked only
  in its compiler.
- **T, timing** - an input or test262 row whose SyntaxError, of a row of
  [`corrections/class-t.tsv`](corrections/class-t.tsv), this engine raised at the base after other code had run, or not
  at all, and raises after before any of the program runs: the rows whose site is `FastCompiler.EarlyErrors`, a `Visit*`
  method or `DirectEvalSupport`, which run as a function body is compiled or when eval runs, and the rows this bundle's
  probes show raised late or not at all.
- **C1, correction** - a difference where the model follows the pinned text and this engine did not, by a row of
  [`corrections/corrections.tsv`](corrections/corrections.tsv): the `semantics` rows this engine checks nowhere, the
  rows its probes show answered with another error than a SyntaxError, and the rows of this engine's column whose class
  is a correction of Broiler.JS; each listed with its row and in `Broiler.JS/CHANGELOG.md` at the cut-over (decision
  SJL-D-16 (a)). A C1 difference that no row explains is a finding against the correspondence and a regression.
- **M, message** - a refusal with the same exception type at the same entry point whose message differs, each listed in
  a generated message table with both texts (decision D46).

**The product paths** (decision D42): `Broiler.JS/` except `Broiler.JS/benchmarks/` and `Broiler.JS/CHANGELOG.md`,
`Broiler.ECMAScript/` outside `Broiler.ECMAScript/docs/`, and the root's `Directory.Packages.props`,
`Directory.Build.props`, `Directory.Build.targets`, `global.json` and `NuGet.config`.

**The commits, named before they exist.**
- **The rule commit** carries this file.
- **A model commit** is a default-branch merge of SJL-15.2 that changes `Broiler.ECMAScript/Broiler.ECMAScript.Frontend*/`.
  It descends from the rule commit, from Broiler.VM's SJL-15.1 rule (merged in Broiler-Platform/Broiler.VM#214) and from
  the corpus revision that adds the `semantics` vectors. Before W2 it is a dark commit of bundle `sjl-14-001`, judged
  there; after W2 it is judged by part B here, against its first parent. None lands while SJL-11.5's bases are held
  (bundle `sjl-11-001`'s README, decision D16).
- **The library commit** is the last model commit before the base commit, at which the home's clauses are judged
  (parts F and G), as bundle `sjl-13-001` judged the syntax half at its library commit.
- **The after commit** is the default-branch merge that lands SJL-15.5, one merge: the compiler on the shared tree and
  the model, and the deletion list of [`dispositions.md`](dispositions.md) deleted. **The base commit** is its first
  parent, which descends from the rule commit, from W2 of bundle `sjl-14-001` and from the library commit; the after
  commit is the only first-parent commit that carries any part of SJL-15.5.
- If SJL-15.5 had to land in more than one merge, each is named in this bundle, its base is the first one's first
  parent, and its after runs are taken at the last one.
- Hosted runs are dispatched at any time after their commits exist; local runs are taken from a clean `git archive` of
  each commit they name.

A part whose base was taken at any other commit, or whose commits fail those conditions, is void. **No run is taken
before the base it names exists**: an output taken at another commit, a "before" output at the rule commit among them,
is not a run of this rule and decides nothing.

## Part A - test262 parity per path, in UTC, with negative tests (template T2; clause 11)

```rule
evidence class: conformance parity (not a measurement)
population, configuration, comparison and timeouts: bundle sjl-14-001's part A's, at the base commit and the after commit of this rule
admitted difference classes:
  C1 correction - a row failing at the base that passes after, explained by a row of corrections/corrections.tsv; listed with its path, its variant and its row, and in the changelog; a C1 row that none explains is a finding against the correspondence and is a regression
  T timing (decision D64, its second half) - a negative row failing at the base that passes after because the SyntaxError of a row of corrections/class-t.tsv, which this engine raised late or not at all, is raised before evaluation; listed with its path, its variant and its row
no C3 and no C5: no limit moves at SJL-15.5, and no data, pin or policy
every other difference is a regression, including a row that passes at the base and fails, times out or is skipped after
MET if and only if both runs are complete (every expected shard reported, one suite revision, one shell, every shard in the zone, includeNegative true in both), the two runs' host-zone records read alike, the script finds them comparable, and every changed verdict is in C1 or T and is listed.
NOT MET otherwise; and if the two runs' host-zone records differ, the part is not judged until the base is taken again at the same commit in the after run's zone record.
```

## Part B - a model commit's identity after W2

```rule
evidence class: identity (not a measurement)
population: every input and variant of conformance/parse/corpus.manifest
configuration: bundle sjl-12-001's tool, byte-unchanged and built as bundle sjl-14-001's rule says, in Release against each commit's projects, on one thread with a 256 MB stack, no LANG and TZ=UTC: entry points P and K, and the --dump mode, at each model commit after W2 and at its first parent; and every test project of Broiler.JS.slnx at the model commit by its CI run
comparison: per input, variant and entry point, the outcome, the exception type and the message; per input, the dumps' hashes
admitted difference classes: none
MET if and only if, at every model commit after W2, both runs are complete and identical in every field, and the commit's CI run of every test project passed.
NOT MET otherwise.
```

**How it is read.** Until SJL-15.5 this engine's compiler reads none of the model, so a model merge after W2 that moves
any of its outcomes has moved the parse it reads, and is not a model merge but a change of the syntax half.

## Part C - the parse corpus across the cut-over

```rule
evidence class: conformance parity (not a measurement)
population: part B's
configuration: bundle sjl-12-001's tool, as part B builds it, at the base commit and at the after commit, entry points P and K, and the --dump mode
completeness: every input and variant at both entry points at both commits; the manifest's digest equal
controls: a copy of the base report with one outcome flipped and one message changed, which the comparison must report as two differences; retained
comparison: scripts/compliance/compare_parse_corpus.py, per input, variant and entry point: outcome, exception type and message; per input, the dump hashes
admitted difference classes: C1, E, T and M, each by the rows corrections.md lists
every other difference is a regression
MET if and only if both runs are complete, the control is reported, and every difference is in C1, E, T or M and is listed.
NOT MET otherwise.
```

## Part D - the closure-sensitive suites (SJL-15.1's "Broiler.JS's closure-sensitive suites")

```rule
evidence class: conformance (not a measurement)
population: every test of the test classes inputs/closure-suites.txt names, as the base commit holds them
configuration: dotnet test of each named test project in Release, filtered to the named classes, from a clean git archive of the base commit and of the after commit, TZ=UTC with no LANG
comparison: per test, its result at the base against the after commit
admitted difference classes: a test the after merge revises is listed with its diff, and must assert at the after commit what it asserted at the base, but where its assertion is of an outcome a row of corrections.md moves (C1, E, T or M), each such test listed with the class and the row
every other difference is a regression, a test that fails or is skipped at the after commit among them
MET if and only if every test passes at both commits, every revised test is listed and asserts what it did but for a listed class, and no test of the named classes is deleted.
NOT MET otherwise.
```

**How it is read.** The milestone names "Broiler.JS's closure-sensitive suites" without listing them. `inputs/closure-suites.txt`
names them, from a search of the test file names at `6fda6ca4` for "closure", "captur" and "scope", completed by reading
each test class whose subject is a fact the model moves into the compiler: `arguments`, a separate variable environment,
direct `eval`, `with`, labels and private names. A test class added later is not in the population unless a dated
revision of this rule, written before the base commit exists, adds it.

## Part E - the `semantics` vectors at engine level (template T3, decision D61)

```rule
evidence class: conformance (not a measurement)
population: every vector of the semantics area at the corpus revision the base commit holds
configuration: Broiler.JS/Broiler.JavaScript.Vectors.Tests's engine-level run, TZ=UTC with no LANG, at the base commit and the after commit, from a clean git archive of each
controls: a copy of one semantics vector's expected outcome changed to this engine's opposite answer; the run must report it as a difference; retained
comparison: per vector, the verdict at the base against the verdict after
admitted difference classes: C1 - a vector whose verdict is classified-divergence at the base and match after, listed with its row of the correspondence; a divergence field that no longer holds is retired by the next corpus revision (decision D61, the route the syntax vectors took)
every other change is a regression, including a vector that matches at the base and does not after
MET if and only if every vector's verdict after is match or classified-divergence, every change is in C1 and is listed, and the control is reported.
NOT MET otherwise.
```

## Part F - the model under the contract, and every catalogue row covered (home clauses 1 and 2)

```rule
evidence class: code fact and library-level conformance (not a measurement)
population: the model's public surface at the library commit; every row of Broiler.ECMAScript/docs/frontend/stages.tsv whose stage is semantics; the semantics vectors at the corpus revision the library commit holds
configuration: at the library commit, from a clean git archive: the contract's checklist as bundle sjl-13-001's part H reads it, applied to the facts the milestone lists (scopes and their kinds, declarations and conflicts, Annex B.3.3 aliases, per-function flags, reference resolution with dynamic markers, labels and jump targets, private-name environments, module records, named-evaluation names, free names and captures, and every early error); a listing, per semantics row, of the library's site that reports it, read from the library's code and its stage table; and Broiler.ECMAScript.Conformance.Tests' library-level run, whose adapter answers a semantics vector's refusal or acceptance where the model decides it
controls: a scratch copy of the library commit in which the model reports no diagnostic for one semantics row the vectors refuse; the library-level run must report that row's vectors as differences; reverted
comparison: per fact, the public member that answers it; per row, its site; per vector the adapter answers, its verdict
MET if and only if every fact has a public member and no public type names an engine type, every semantics row has a site in the library or is named, with its reason, as no row the model can report (the stage table's rows that only a run reaches, EA0006 to EA0008), every vector the adapter answers matches, and the control is reported.
NOT MET otherwise.
```

## Part G - rule SL9 and the Native AOT probe (home clause 3)

```rule
evidence class: rule runs and publish (not a measurement)
population and configuration: bundle sjl-13-001's parts C (determinism, by rule SL9 and three runs of the parse corpus in two orders and on two threads) and D (the Native AOT probe) at the library commit, the model's side tables included in what the determinism runs compare
MET if and only if both are MET as bundle sjl-13-001's rule defines them, read at the library commit.
NOT MET otherwise.
```

## Part H - fuzzing (layer L9)

```rule
evidence class: robustness (not a measurement)
population: the seeds of bundle sjl-14-001's inputs/fuzz-seeds.txt, each with its goal, its count of mutants and the time bound per compile, and the semantics vectors' scripts as seeds of their own, with the same count and bound
configuration: bundle sjl-14-001's part J's session, at the after commit in Release
reading: each mutant is accepted, or refused with a SyntaxError; a finding is any other exception type, a lost process or a compile past the bound
controls: a scratch copy in which the compiler throws on one model fact the seeds reach; the session must report a finding; reverted
MET if and only if no finding is reported and the control is reported.
NOT MET otherwise.
```

## Part I - the deletion search (clause 10)

```rule
evidence class: code fact (not a comparison)
population: SJL-15.5's deletion list member by member as dispositions.md lists it, and "the compiler reads no bridged tree": no reference from Broiler.JS/Broiler.JavaScript.Compiler/ to the bridge (Broiler.JavaScript.Parser/Bridge/) or to a type the bridge builds
configuration: the deletion search script, committed to the bundle with the after commit's change, as bundle sjl-14-001's part K runs its search: at the after commit, over Broiler.JS/ and Broiler.ECMAScript/ outside docs/, each listed member's declarations and references, and the compiler project's references to the bridge, every hit listed with its file and line
controls: a scratch copy of the after commit in which one deleted member is declared again and one compiler file calls the bridge; the search must report both; reverted, and the revert checked
MET if and only if no listed implementation is found, every hit is a member dispositions.md keeps as an obsolete facade over the model, the compiler reads no bridged tree, and both controls are reported.
NOT MET otherwise.
```

## Part J - this engine's compile measurement (template T5; decision D-measure)

```rule
evidence class: measurement
population: the workloads of bundle sjl-14-001's inputs/workloads, as committed with that rule; quantity: the time from source text to the compiled delegate, measured on the calling thread
arms: B the base commit's build; A the after commit's; A-again, the A/A lane
configuration: the harness Broiler.JS/docs/roadmap/Measurement.md names, on the lane the bundle names with its effective configuration; interleaved arms; repetitions and warm-up as Measurement.md fixes them; each lane's condition, that every workload compiles to the outcome the base gives, checked before and after
quantity, noise floor and comparison: Q the median per workload and arm; N = |Q(A) - Q(A-again)|; D = Q(A) - Q(B) against N
lane: the part is judged only on a controlled lane as Measurement.md requires; on a lane that is not controlled the part is void - neither MET nor NOT MET - and its runs are retained and recorded as void
MET if and only if the lane is controlled, every condition passes, and for every workload D <= N.
NOT MET if and only if the lane is controlled and a condition fails or some workload has D > N.
```

**What part J decides.** No gate clause: SJL-15's exit gate has no measurement clause and none is added (decision
D-measure). The part is a rule part, as bundle `sjl-14-001`'s part I is, and on a lane that is not controlled it is void.
No speed claim.

## Revisions

A rule revised after any run it judges has been seen is a new dated file in this directory. It quotes this one whole
and says it was written afterwards, and its decision is then weaker evidence. A revision written before any run it
judges, as the population of part D may need, is a new dated file of the same kind, which says so.

## What this file does not decide

- **Clause 10's code fact beyond part I**, read from the tree at the after commit, which the bundle retains.
- **Broiler.VM's clauses 4 to 9**, which Broiler.VM's bundle `sjl-15-001` judges.
- **The model's design in detail**, SJL-15.2's under JSD-0080's contract.
- **Each publication of the shared stream**, the owner's (JSD-0083's decision D30).
- **A speed claim of any kind.**
````
